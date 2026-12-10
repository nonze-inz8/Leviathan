using System.Collections.Generic;
using NuclearOption.Networking;
using NuclearOption.SavedMission;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Akula941;

public static class Spawn
{
	private static readonly Dictionary<Hangar, float> failed = new Dictionary<Hangar, float>();

	private static readonly Dictionary<Hangar, (Vector3 pos, float yaw)> cache = new Dictionary<Hangar, (Vector3, float)>();

	public static bool Usable(Hangar hg)
	{
		if ((Object)(object)hg != (Object)null)
		{
			Vector3 pos;
			float yaw;
			if (!(hg.attachedUnit is Ship))
			{
				return FindWater(hg, out pos, out yaw);
			}
			return true;
		}
		return false;
	}

	private static Transform ST(Hangar h)
	{
		return R.Get<Transform>(h, "spawnTransform");
	}

	private static bool Deep(Vector3 p, float minDepth)
	{
		Vector3 val = new Vector3(p.x, Datum.LocalSeaY + 3000f, p.z);
		bool result = false;
		RaycastHit[] array = Physics.RaycastAll(val, Vector3.down, 12000f, -1, (QueryTriggerInteraction)1);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit val2 = array[i];
			if (!((Object)(object)val2.collider.attachedRigidbody != (Object)null))
			{
				result = true;
				if (val2.point.y > Datum.LocalSeaY - minDepth)
				{
					return false;
				}
			}
		}
		return result;
	}

	public static bool FindWater(Hangar hg, out Vector3 pos, out float yaw)
	{
		pos = Vector3.zero;
		yaw = 0f;
		if ((Object)(object)hg == (Object)null || (Object)(object)ST(hg) == (Object)null)
		{
			return false;
		}
		if (cache.TryGetValue(hg, out (Vector3, float) value))
		{
			(pos, yaw) = value;
			return true;
		}
		if (failed.TryGetValue(hg, out var value2) && Time.realtimeSinceStartup < value2)
		{
			return false;
		}
		Vector3 position = ST(hg).position;
		for (float num = 500f; num <= 9000f; num += 500f)
		{
			for (int i = 0; i < 24; i++)
			{
				float num2 = (float)i * 15f;
				Vector3 val = Quaternion.Euler(0f, num2, 0f) * Vector3.forward;
				Vector3 val2 = position + val * num;
				if (Deep(val2, 35f) && Deep(val2 + val * 150f, 35f) && Deep(val2 - val * 100f, 30f) && Deep(val2 + val * 400f, 35f))
				{
					pos = new Vector3(val2.x, Datum.LocalSeaY, val2.z);
					yaw = num2;
					cache[hg] = (pos, yaw);
					return true;
				}
			}
		}
		failed[hg] = Time.realtimeSinceStartup + 20f;
		return false;
	}

	public static bool Do(Hangar hg, Player player, AircraftDefinition def, Loadout loadout, float fuel, LiveryKey livery)
	{
		Transform val = ST(hg);
		Vector3 pos;
		float yaw;
		if (hg.attachedUnit is Ship || hg.attachedUnit is Aircraft)
		{
			Vector3 val2 = Vector3.ProjectOnPlane(-val.forward, Vector3.up);
			Vector3 normalized = val2.normalized;
			pos = val.position + normalized * 600f;
			pos.y = Datum.LocalSeaY;
			Quaternion val3 = Quaternion.LookRotation(-normalized);
			yaw = val3.eulerAngles.y;
		}
		else if (!FindWater(hg, out pos, out yaw))
		{
			Plugin.Warn("no deep water near " + ((Object)hg).name);
			return false;
		}
		SubController component = ((UnitDefinition)def).unitPrefab.GetComponent<SubController>();
		pos.y = Datum.LocalSeaY + 1.2f - (((Object)(object)component != (Object)null) ? component.deckY : 5.6f);
		Quaternion val4 = Quaternion.Euler(0f, yaw, 0f);
		Spawner i = NetworkSceneSingleton<Spawner>.i;
		GameObject unitPrefab = ((UnitDefinition)def).unitPrefab;
		GlobalPosition val5 = GlobalPositionExtensions.ToGlobalPosition(pos);
		Vector3 zero = Vector3.zero;
		Unit attachedUnit = hg.attachedUnit;
		Aircraft val6 = i.SpawnAircraft(player, unitPrefab, loadout, fuel, livery, val5, val4, zero, hg, (attachedUnit != null) ? attachedUnit.NetworkHQ : null, (string)null, 1f, 0.5f);
		if ((Object)(object)val6 == (Object)null)
		{
			return false;
		}
		if (loadout == null)
		{
			try
			{
				val6.Networkloadout = val6.weaponManager.SelectAIAircraftWeapons(hg.parentAirbase);
			}
			catch
			{
			}
		}
		R.Set(hg, "spawnedObject", ((Component)val6).gameObject);
		Plugin.Log.LogInfo((object)$"Leviathan spawned on the water at {pos} yaw {yaw:F0}");
		return true;
	}
}
