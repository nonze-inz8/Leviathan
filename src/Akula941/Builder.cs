using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Mirage;
using NuclearOption.SavedMission;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Akula941;

public static class Builder
{
	public const string Key = "LVT_Leviathan";

	public const float Mass = 26000000f;

	public static GameObject Template;

	public static AircraftDefinition Def;

	public static AircraftDefinition Donor;

	private static readonly HashSet<string> Kill = new HashSet<string>
	{
		"ConstantSpeedProp", "Transmission", "TurbineEngine", "PropStrikeDetector", "LandingGear", "VaporEffect", "GearDoor", "GearPart", "FlareEjector", "PropBlade",
		"ControlSurface"
	};

	public static void Build(Encyclopedia enc)
	{
		if ((Object)(object)enc == (Object)null)
		{
			enc = Encyclopedia.i;
		}
		if ((Object)(object)enc == (Object)null || enc.aircraft == null)
		{
			throw new Exception("Encyclopedia not ready");
		}
		if (enc.aircraft.Any((AircraftDefinition d) => (Object)(object)d != (Object)null && ((UnitDefinition)d).jsonKey == "LVT_Leviathan"))
		{
			return;
		}
		Donor = enc.aircraft.FirstOrDefault((AircraftDefinition d) => (Object)(object)d != (Object)null && ((UnitDefinition)d).jsonKey == "COIN");
		if ((Object)(object)Donor == (Object)null || (Object)(object)((UnitDefinition)Donor).unitPrefab == (Object)null)
		{
			throw new Exception("CI-22 (COIN) donor not found");
		}
		using (Stream stream = typeof(Plugin).Assembly.GetManifestResourceStream("Akula941.akula.bin.gz"))
		{
			if (stream == null)
			{
				throw new Exception("embedded model pack missing");
			}
			Plugin.pack = Pack.Load(stream);
		}
		Pack pack = Plugin.pack;
		GameObject val = new GameObject("Leviathan_TemplateHolder");
		val.SetActive(false);
		Object.DontDestroyOnLoad((Object)(object)val);
		((Object)val).hideFlags = (HideFlags)61;
		GameObject val2 = Object.Instantiate<GameObject>(((UnitDefinition)Donor).unitPrefab, val.transform);
		((Object)val2).name = "Akula941";
		val2.transform.localPosition = Vector3.zero;
		val2.transform.localRotation = Quaternion.identity;
		val2.transform.localScale = Vector3.one;
		Template = val2;
		Aircraft component = val2.GetComponent<Aircraft>();
		Transform transform = val2.transform;
		Strip(val2, component);
		Rigidbody component2 = val2.GetComponent<Rigidbody>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.mass = 26000000f;
			component2.useGravity = false;
			component2.drag = 0f;
			component2.angularDrag = 0.3f;
			component2.interpolation = (RigidbodyInterpolation)1;
		}
		Transform transform2 = new GameObject("akula_model")
		{
			layer = val2.layer
		}.transform;
		transform2.SetParent(transform, false);
		Transform[] array = pack.Build("akula", transform2, val2.layer);
		SubController subController = val2.AddComponent<SubController>();
		SetupAnimated(array, subController, transform);
		Transform val3 = Pack.Find(array, "ControlRoom");
		try
		{
			SetupCamScreen(array, subController, transform2);
		}
		catch (Exception ex)
		{
			Plugin.Warn("weapon cam screen: " + ex.Message);
		}
		try
		{
			subController.cradle = Cradle(transform2, subController);
		}
		catch (Exception ex2)
		{
			Plugin.Warn("cradle: " + ex2.Message);
		}
		if ((Object)(object)val3 != (Object)null)
		{
			string[] array2 = new string[4] { "CAM_pilot", "CAM_copilot", "CAM_conn", "CAM_sonar" };
			foreach (string name in array2)
			{
				Transform val4 = Pack.Find(array, name);
				if ((Object)(object)val4 != (Object)null)
				{
					val4.SetParent(transform2, true);
				}
			}
			try
			{
				Pack.Combine(val3);
			}
			catch (Exception ex3)
			{
				Plugin.Warn("combine control room: " + ex3.Message);
			}
		}
		Pack.Group obj = pack.groups["akula"];
		Plugin.Log.LogInfo((object)$"model: {obj.nodes.Count} nodes, {pack.meshes.Count} meshes, {pack.mats.Count} materials");
		SetupColliders(val2, subController);
		UnitPart rootPart = SetupParts(val2);
		SetupCrew(val2, component, array, subController);
		SetupSensors(val2, component, array);
		Weapons.BuildAll(enc, val.transform);
		ShipSounds(enc);
		int num2 = SetupWeapons(component, array, rootPart, subController, transform2);
		FuelTank[] componentsInChildren = val2.GetComponentsInChildren<FuelTank>(true);
		FuelTank[] array3 = componentsInChildren;
		for (int num = 0; num < array3.Length; num++)
		{
			R.Set(array3[num], "fuelCapacity", 5000f / (float)Math.Max(1, componentsInChildren.Length));
		}
		AircraftParameters val5 = Object.Instantiate<AircraftParameters>(Donor.aircraftParameters);
		((Object)val5).name = "Akula941_parameters";
		val5.aircraftName = "Leviathan";
		val5.rankRequired = 0;
		val5.maxSpeed = 20.6f;
		val5.takeoffSpeed = 1f;
		val5.takeoffDistance = 1f;
		val5.verticalLanding = false;
		val5.groundTurningRadius = 400f;
		val5.DefaultFuelLevel = 1f;
		val5.HUDExtras = null;
		StandardLoadout val6 = new StandardLoadout
		{
			Name = "Empty silos",
			FuelRatio = 1f,
			loadout = new Loadout
			{
				weapons = new List<WeaponMount>()
			}
		};
		StandardLoadout val7 = new StandardLoadout
		{
			Name = "Strike: cruise / anti-ship / SAM + torpedoes",
			FuelRatio = 1f,
			loadout = new Loadout
			{
				weapons = new List<WeaponMount>()
			}
		};
		WeaponMount[] array4 = new WeaponMount[5]
		{
			SM("BR30"),
			SM("MR80"),
			SM("AB48"),
			Weapons.TubeMounts.FirstOrDefault(),
			Weapons.MastMounts.FirstOrDefault()
		};
		foreach (WeaponMount item in array4)
		{
			val7.loadout.weapons.Add(item);
		}
		StandardLoadout valSlbm = new StandardLoadout
		{
			Name = "SSBN: BL-94 MIRV SLBM / Cruise / SAM + torpedoes",
			FuelRatio = 1f,
			loadout = new Loadout
			{
				weapons = new List<WeaponMount>
				{
					SM("BL94"),
					SM("BR30"),
					SM("AB48"),
					Weapons.TubeMounts.FirstOrDefault(),
					Weapons.MastMounts.FirstOrDefault()
				}
			}
		};
		val5.StandardLoadouts = new StandardLoadout[3] { valSlbm, val7, val6 };
		val5.loadouts = new List<Loadout> { valSlbm.loadout, val7.loadout, val6.loadout };
		AircraftDefinition val8 = Object.Instantiate<AircraftDefinition>(Donor);
		((Object)val8).name = "LVT_Leviathan";
		((UnitDefinition)val8).jsonKey = "LVT_Leviathan";
		((UnitDefinition)val8).WorkshopTag = "Leviathan";
		((UnitDefinition)val8).unitName = "Leviathan SSGN";
		((UnitDefinition)val8).code = "LVTN";
		((UnitDefinition)val8).description = "Leviathan-class heavy missile submarine (fictional, double hull). 192 m, 26 000 t, two shrouded screws, 30 deck silos in 3 blocks of 10, 8 bow torpedo tubes (16 reloads), retractable SAM launcher on the sail.\nG up = SURFACED: weapons free. Each trigger press opens one silo door, the round leaves when it is open.\nG down = SUBMERGED: silos safe, torpedoes free, no radar return. Q / E = rise / dive, A / D = rudder, brake = astern.\nSilos reload only alongside your base (within 2.5 km of the spawn point) or a friendly ship, surfaced and stopped.";
		((UnitDefinition)val8).length = 192f;
		((UnitDefinition)val8).width = 23f;
		((UnitDefinition)val8).height = 26f;
		((UnitDefinition)val8).value = 820f;
		((UnitDefinition)val8).radarSize = 40f;
		((UnitDefinition)val8).spawnOffset = Vector3.zero;
		try
		{
			SetSub(val8, "typeIdentity", "surface", 1f);
			SetSub(val8, "typeIdentity", "air", 0f);
		}
		catch
		{
		}
		((UnitDefinition)val8).unitPrefab = val2;
		val8.aircraftParameters = val5;
		val8.aircraftInfo = new AircraftInfo
		{
			emptyWeight = 26000000f,
			maxSpeed = 20.6f,
			stallSpeed = 0f,
			maneuverability = 0.05f,
			maxWeight = 28600000f
		};
		CopyShipIcons(enc, val8);
		Sprite val9 = Plugin.ResSprite("u_sub");
		if ((Object)(object)val9 != (Object)null)
		{
			((UnitDefinition)val8).friendlyIcon = val9;
			((UnitDefinition)val8).hostileIcon = val9;
		}
		Sprite val10 = Plugin.ResSprite("u_map");
		if ((Object)(object)val10 != (Object)null)
		{
			((UnitDefinition)val8).mapIcon = val10;
		}
		((Unit)component).definition = (UnitDefinition)(object)val8;
		NetworkIdentity component3 = val2.GetComponent<NetworkIdentity>();
		component3.PrefabHash = Fnv.Hash("Leviathan/LVT_Leviathan", Plugin.Hashes);
		enc.aircraft.Add(val8);
		try
		{
			((UnitDefinition)val8).CacheMass();
		}
		catch (Exception ex4)
		{
			Plugin.Warn("CacheMass " + ex4.Message);
		}
		Register(enc, (UnitDefinition)(object)val8);
		try
		{
			AccessTools.Field(typeof(Encyclopedia), "aircraftAndVehiclesCache").SetValue(enc, null);
		}
		catch
		{
		}
		try
		{
			enc.SortByValue();
		}
		catch
		{
		}
		Def = val8;
		Plugin.Log.LogInfo((object)$"Leviathan registered: {num2} silo weapon options, hash {component3.PrefabHash}");
		static WeaponMount SM(string id)
		{
			return Weapons.SiloMounts.FirstOrDefault((WeaponMount m) => m.jsonKey.EndsWith(id));
		}
	}

	private static void Register(Encyclopedia enc, UnitDefinition d)
	{
		if (Encyclopedia.Lookup == null)
		{
			Encyclopedia.Lookup = new Dictionary<string, UnitDefinition>();
		}
		Encyclopedia.Lookup[d.jsonKey] = d;
		if (enc.IndexLookup == null)
		{
			enc.IndexLookup = new List<INetworkDefinition>();
		}
		((INetworkDefinition)d).LookupIndex = enc.IndexLookup.Count;
		enc.IndexLookup.Add((INetworkDefinition)(object)d);
	}

	private static void CopyShipIcons(Encyclopedia enc, AircraftDefinition def)
	{
		try
		{
			UnitDefinition val = null;
			FieldInfo[] fields = typeof(Encyclopedia).GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!(fieldInfo.GetValue(enc) is IEnumerable enumerable) || fieldInfo.FieldType == typeof(string))
				{
					continue;
				}
				foreach (object item in enumerable)
				{
					UnitDefinition val2 = (UnitDefinition)((item is UnitDefinition) ? item : null);
					if (val2 != null && (Object)(object)val2.friendlyIcon != (Object)null && (Object)(object)val2.unitPrefab != (Object)null && (Object)(object)val2.unitPrefab.GetComponent<Ship>() != (Object)null)
					{
						val = val2;
						break;
					}
				}
				if ((Object)(object)val != (Object)null)
				{
					break;
				}
			}
			if (!((Object)(object)val == (Object)null))
			{
				((UnitDefinition)def).friendlyIcon = val.friendlyIcon;
				((UnitDefinition)def).hostileIcon = val.hostileIcon;
				((UnitDefinition)def).mapIcon = val.mapIcon;
				((UnitDefinition)def).iconSize = val.iconSize;
				((UnitDefinition)def).mapIconSize = val.mapIconSize;
				Plugin.Log.LogInfo((object)("icons from " + val.jsonKey));
			}
		}
		catch (Exception ex)
		{
			Plugin.Warn("icons " + ex.Message);
		}
	}

	private static void Strip(GameObject tpl, Aircraft ac)
	{
		for (int i = 0; i < 3; i++)
		{
			Component[] componentsInChildren = tpl.GetComponentsInChildren<Component>(true);
			foreach (Component val in componentsInChildren)
			{
				if (!((Object)(object)val == (Object)null) && (Kill.Contains(((object)val).GetType().Name) || val is Collider || val is LODGroup))
				{
					try
					{
						Object.DestroyImmediate((Object)(object)val);
					}
					catch
					{
					}
				}
			}
		}
		Renderer[] componentsInChildren2 = tpl.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val2 in componentsInChildren2)
		{
			if (val2 is MeshRenderer || val2 is SkinnedMeshRenderer)
			{
				val2.enabled = false;
			}
		}
		R.Set(ac, "cockpitRenderers", new Renderer[0]);
		R.Set(ac, "exteriorRenderers", new Renderer[0]);
		foreach (Transform item in tpl.transform)
		{
			Transform val3 = item;
			if (!((Object)val3).name.StartsWith("cockpit") && !((Object)val3).name.StartsWith("akula") && !((Object)(object)((Component)val3).GetComponentInChildren<Pilot>(true) != (Object)null) && !((Object)(object)((Component)val3).GetComponentInChildren<TargetCam>(true) != (Object)null))
			{
				val3.localScale = Vector3.one * 0.01f;
			}
		}
		Light[] componentsInChildren3 = tpl.GetComponentsInChildren<Light>(true);
		foreach (Light obj2 in componentsInChildren3)
		{
			obj2.range = Mathf.Min(obj2.range, 0.5f);
		}
		AudioSource[] componentsInChildren4 = tpl.GetComponentsInChildren<AudioSource>(true);
		for (int j = 0; j < componentsInChildren4.Length; j++)
		{
			componentsInChildren4[j].volume = 0f;
		}
		PowerSupply component = tpl.GetComponent<PowerSupply>();
		if ((Object)(object)component != (Object)null)
		{
			R.Set(component, "powerSources", new GameObject[1] { tpl });
		}
	}

	private static Quaternion Q(string s)
	{
		string[] array = s.Split(',', StringSplitOptions.None);
		return new Quaternion(float.Parse(array[0], CultureInfo.InvariantCulture), float.Parse(array[1], CultureInfo.InvariantCulture), float.Parse(array[2], CultureInfo.InvariantCulture), float.Parse(array[3], CultureInfo.InvariantCulture));
	}

	private static Vector3 V(string s)
	{
		string[] array = s.Split(',', StringSplitOptions.None);
		return new Vector3(float.Parse(array[0], CultureInfo.InvariantCulture), float.Parse(array[1], CultureInfo.InvariantCulture), float.Parse(array[2], CultureInfo.InvariantCulture));
	}

	private static void SetupAnimated(Transform[] vis, SubController sub, Transform root)
	{
		Pack.Group obj = Plugin.pack.groups["akula"];
		List<Transform> list = new List<Transform>();
		List<Quaternion> list2 = new List<Quaternion>();
		List<Quaternion> list3 = new List<Quaternion>();
		List<Transform> tDoors = new List<Transform>();
		List<Quaternion> tBase = new List<Quaternion>();
		List<Quaternion> tOpen = new List<Quaternion>();
		List<Transform> list4 = new List<Transform>();
		List<Vector3> list5 = new List<Vector3>();
		List<Vector3> list6 = new List<Vector3>();
		for (int i = 0; i < obj.nodes.Count; i++)
		{
			Pack.Node node = obj.nodes[i];
			Transform val = vis[i];
			string value2;
			if (node.name.StartsWith("SiloDoor_") && node.name.EndsWith("_hinge") && node.props.TryGetValue("oq", out var value))
			{
				list.Add(val);
				list2.Add(val.localRotation);
				list3.Add(val.localRotation * Q(value));
			}
			else if (node.name.StartsWith("TorpDoor_") && node.name.EndsWith("_hinge") && node.props.TryGetValue("oq", out var tVal))
			{
				tDoors.Add(val);
				tBase.Add(val.localRotation);
				tOpen.Add(val.localRotation * Q(tVal));
			}
			else if (node.name.StartsWith("Mast_") && node.props.TryGetValue("op", out value2))
			{
				list4.Add(val);
				list5.Add(val.localPosition);
				list6.Add(val.localPosition + V(value2));
			}
		}
		sub.doors = list.ToArray();
		sub.doorBase = list2.ToArray();
		sub.doorOpen = list3.ToArray();
		sub.torpDoors = tDoors.ToArray();
		sub.torpDoorBase = tBase.ToArray();
		sub.torpDoorOpen = tOpen.ToArray();
		sub.masts = list4.ToArray();
		sub.mastBase = list5.ToArray();
		sub.mastUp = list6.ToArray();
		sub.screws = F(new string[2] { "Screw_R", "Screw_L" });
		sub.screwBase = sub.screws.Select((Transform x) =>
		{
			return x.localRotation;
		}).ToArray();
		sub.rudders = F(new string[2] { "Rudder_Upper", "Rudder_Lower" });
		sub.rudderBase = sub.rudders.Select((Transform x) =>
		{
			return x.localRotation;
		}).ToArray();
		sub.planes = F(new string[2] { "SternPlane_L", "SternPlane_R" });
		sub.planeBase = sub.planes.Select((Transform x) =>
		{
			return x.localRotation;
		}).ToArray();
		sub.crewExit = Pack.Find(vis, "pt_crew_exit");
		Transform val2 = Pack.Find(vis, "Hull");
		if ((Object)(object)val2 != (Object)null)
		{
			Bounds val3 = Pack.LocalBounds(val2, root);
			sub.deckY = 5.57f;
			sub.keelY = val3.min.y;
			sub.bowZ = val3.max.z;
			sub.sternZ = val3.min.z;
			Plugin.Log.LogInfo((object)$"hull bounds {val3.min} .. {val3.max}");
		}
		Plugin.Log.LogInfo((object)$"animated: {list.Count} silo doors, {tDoors.Count} torp doors, {list4.Count} masts, {sub.screws.Length} screws");
		Transform[] F(string[] names)
		{
			return (from x in names
				select Pack.Find(vis, x) into x
				where (Object)(object)x != (Object)null
				select x).ToArray();
		}
	}

	private static Material ButtonMat(string png)
	{
		Material val = new Material(Shader.Find("Universal Render Pipeline/Lit"))
		{
			name = "LV_" + png
		};
		Sprite val2 = Plugin.ResSprite(png);
		Texture2D val3 = (((Object)(object)val2 != (Object)null) ? val2.texture : null);
		val.SetTexture("_BaseMap", (Texture)(object)val3);
		val.SetTexture("_EmissionMap", (Texture)(object)val3);
		val.SetColor("_BaseColor", Color.white);
		val.EnableKeyword("_EMISSION");
		val.SetColor("_EmissionColor", Color.white * 1.6f);
		val.SetFloat("_Surface", 1f);
		val.SetFloat("_Blend", 0f);
		val.SetOverrideTag("RenderType", "Transparent");
		val.SetInt("_SrcBlend", 5);
		val.SetInt("_DstBlend", 10);
		val.SetInt("_ZWrite", 0);
		val.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
		val.renderQueue = 3050;
		val.SetFloat("_Cull", 0f);
		return val;
	}

	private static Transform Quad(string name, Transform parent, Vector3 c, Vector3 r, Vector3 u, float half, Material mat)
	{
		GameObject val = new GameObject(name)
		{
			layer = ((Component)parent).gameObject.layer
		};
		Transform transform = val.transform;
		transform.SetParent(parent, false);
		transform.position = c;
		transform.rotation = Quaternion.LookRotation(Vector3.Cross(r, u), u);
		Mesh val2 = new Mesh
		{
			name = name
		};
		val2.vertices = new Vector3[4]
		{
			new Vector3(0f - half, 0f - half, 0f),
			new Vector3(half, 0f - half, 0f),
			new Vector3(half, half, 0f),
			new Vector3(0f - half, half, 0f)
		};
		val2.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		val2.triangles = new int[12]
		{
			0, 2, 1, 0, 3, 2, 0, 1, 2, 0,
			2, 3
		};
		val2.RecalculateNormals();
		val2.RecalculateBounds();
		val.AddComponent<MeshFilter>().sharedMesh = val2;
		MeshRenderer val3 = val.AddComponent<MeshRenderer>();
		((Renderer)val3).sharedMaterial = mat;
		((Renderer)val3).shadowCastingMode = (ShadowCastingMode)0;
		return transform;
	}

	private static void SetupCamScreen(Transform[] vis, SubController sub, Transform model)
	{
		Transform val = Pack.Find(vis, "SCP_Mon7");
		Transform val2 = Pack.Find(vis, "CAM_pilot");
		MeshFilter val3 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<MeshFilter>() : null);
		if ((Object)(object)val3 == (Object)null || (Object)(object)val3.sharedMesh == (Object)null || (Object)(object)val2 == (Object)null)
		{
			Plugin.Warn("weapon cam monitor not found");
			return;
		}
		Vector3[] vertices = val3.sharedMesh.vertices;
		Vector3 val4 = val.TransformPoint(vertices[0]);
		Vector3 val5 = Vector3.zero;
		for (int i = 0; i < 4; i++)
		{
			val5 += val.TransformPoint(vertices[i]);
		}
		val5 /= 4f;
		Vector3 val6 = Vector3.zero;
		float num = -1f;
		for (int j = 1; j < 4; j++)
		{
			Vector3 val7 = val.TransformPoint(vertices[j]) - val4;
			float num2 = Mathf.Abs(Vector3.Dot(val7.normalized, Vector3.up));
			if (num2 > num)
			{
				num = num2;
				val6 = val7;
			}
		}
		float magnitude = val6.magnitude;
		val6.Normalize();
		Vector3 val8 = val2.position - val5;
		Vector3 normalized = val8.normalized;
		val8 = Vector3.Cross(val6, -normalized);
		Vector3 normalized2 = val8.normalized;
		_ = magnitude * 4f / 3f;
		Transform transform = new GameObject("lv_camscreen")
		{
			layer = ((Component)model).gameObject.layer
		}.transform;
		transform.SetParent(model, false);
		transform.position = val5;
		transform.rotation = Quaternion.LookRotation(normalized, val6);
		sub.camScreen = transform;
		float half = 0.032f;
		Vector3 val9 = val5 - val6 * (magnitude * 0.5f + 0.045f) + normalized * 0.03f;
		sub.btnLeft = Quad("lv_btn_left", transform, val9 - normalized2 * 0.09f, normalized2, val6, half, ButtonMat("b_left"));
		sub.btnRight = Quad("lv_btn_right", transform, val9 + normalized2 * 0.09f, normalized2, val6, half, ButtonMat("b_right"));
	}

	private static GameObject Cradle(Transform model, SubController sub)
	{
		GameObject val = new GameObject("lv_cradle")
		{
			layer = ((Component)model).gameObject.layer
		};
		val.transform.SetParent(model, false);
		List<Vector3> verts = new List<Vector3>();
		List<int> tris = new List<int>();
		float num = sub.keelY - 3f;
		float[] array = new float[5] { -62f, -28f, 8f, 44f, 78f };
		foreach (float num2 in array)
		{
			float[] array2 = new float[2] { -1f, 1f };
			foreach (float num3 in array2)
			{
				Prism(new Vector3[3]
				{
					new Vector3(num3 * 3f, num, 0f),
					new Vector3(num3 * 13.5f, num, 0f),
					new Vector3(num3 * 11.2f, -6.2f, 0f)
				}, num2 - 1.2f, num2 + 1.2f);
			}
			Prism(new Vector3[3]
			{
				new Vector3(-3.5f, num, 0f),
				new Vector3(3.5f, num, 0f),
				new Vector3(0f, sub.keelY + 0.3f, 0f)
			}, num2 - 1.6f, num2 + 1.6f);
		}
		Mesh val2 = new Mesh
		{
			name = "lv_cradle"
		};
		val2.SetVertices(verts);
		val2.SetTriangles(tris, 0);
		val2.RecalculateNormals();
		val2.RecalculateBounds();
		val.AddComponent<MeshFilter>().sharedMesh = val2;
		Material val3 = new Material(Shader.Find("Universal Render Pipeline/Lit"))
		{
			name = "LV_cradle"
		};
		val3.SetColor("_BaseColor", new Color(0.62f, 0.5f, 0.18f));
		val3.SetFloat("_Smoothness", 0.2f);
		val3.SetFloat("_Cull", 0f);
		((Renderer)val.AddComponent<MeshRenderer>()).sharedMaterial = val3;
		val.SetActive(false);
		return val;
		void Prism(Vector3[] tri, float z0, float z1)
		{
			int count = verts.Count;
			Vector3[] array3 = tri;
			foreach (Vector3 val4 in array3)
			{
				verts.Add(new Vector3(val4.x, val4.y, z0));
			}
			array3 = tri;
			foreach (Vector3 val5 in array3)
			{
				verts.Add(new Vector3(val5.x, val5.y, z1));
			}
			int[] array4 = new int[24]
			{
				0, 1, 2, 5, 4, 3, 0, 3, 4, 0,
				4, 1, 1, 4, 5, 1, 5, 2, 2, 5,
				3, 2, 3, 0
			};
			foreach (int num4 in array4)
			{
				tris.Add(count + num4);
			}
		}
	}

	private static void Box(GameObject go, Vector3 c, Vector3 s)
	{
		BoxCollider val = go.AddComponent<BoxCollider>();
		val.center = c;
		val.size = s;
	}

	private static void SetupColliders(GameObject tpl, SubController sub)
	{
		float sternZ = sub.sternZ;
		float bowZ = sub.bowZ;
		float num = 12.5f;
		float num2 = 77f;
		Box(tpl, new Vector3(0f, -2.4f, (sternZ + 20f + num) / 2f), new Vector3(23f, 16f, num - (sternZ + 20f)));
		Box(tpl, new Vector3(0f, -2.4f, (sternZ + sternZ + 20f) / 2f), new Vector3(14f, 11f, 20f));
		Box(tpl, new Vector3(0f, -7.8f, (num + num2) / 2f), new Vector3(8.4f, 5.6f, num2 - num));
		float[] array = new float[2] { -1f, 1f };
		foreach (float num3 in array)
		{
			Box(tpl, new Vector3(num3 * 7.85f, -2.6f, (num + num2) / 2f), new Vector3(7.3f, 16f, num2 - num));
		}
		float num4 = bowZ - 11.5f;
		Box(tpl, new Vector3(0f, -2.6f, (num2 + num4) / 2f), new Vector3(20f, 15f, num4 - num2));
		Box(tpl, new Vector3(0f, 10.2f, -13f), new Vector3(9f, 9.6f, 38f));
	}

	private static UnitPart SetupParts(GameObject tpl)
	{
		UnitPart root = tpl.GetComponent<UnitPart>();
		HashSet<UnitPart> hashSet = new HashSet<UnitPart>(from p in tpl.GetComponentsInChildren<UnitPart>(true)
			where (Object)(object)p != (Object)null && (Object)(object)p != (Object)(object)root
			select p);
		MonoBehaviour[] componentsInChildren = tpl.GetComponentsInChildren<MonoBehaviour>(true);
		foreach (MonoBehaviour val in componentsInChildren)
		{
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			UnitPart val2 = (UnitPart)(object)((val is UnitPart) ? val : null);
			if (val2 == null || !hashSet.Contains(val2))
			{
				try
				{
					Remap(val, hashSet, root, 0);
				}
				catch (Exception ex)
				{
					Plugin.Warn("remap " + ((object)val).GetType().Name + ": " + ex.Message);
				}
			}
		}
		foreach (UnitPart item in hashSet)
		{
			try
			{
				Object.DestroyImmediate((Object)(object)item);
			}
			catch
			{
			}
		}
		tpl.GetComponent<Unit>().partLookup = new List<UnitPart> { root };
		root.id = 0;
		FieldInfo fieldInfo = R.F(((object)root).GetType(), "joints");
		if (fieldInfo != null)
		{
			try
			{
				fieldInfo.SetValue(root, fieldInfo.FieldType.IsArray ? Array.CreateInstance(fieldInfo.FieldType.GetElementType(), 0) : Activator.CreateInstance(fieldInfo.FieldType));
			}
			catch
			{
			}
		}
		Aircraft component = tpl.GetComponent<Aircraft>();
		FieldInfo fieldInfo2 = R.F(typeof(Aircraft), "controlSurfaces");
		if (fieldInfo2 != null)
		{
			try
			{
				fieldInfo2.SetValue(component, fieldInfo2.FieldType.IsArray ? Array.CreateInstance(fieldInfo2.FieldType.GetElementType(), 0) : Activator.CreateInstance(fieldInfo2.FieldType));
			}
			catch
			{
			}
		}
		root.mass = 26000000f;
		root.hitPoints = 9000f;
		R.Set(root, "criticalPart", true);
		R.Set(root, "structuralThreshold", 0f);
		R.Set(root, "integrityThreshold", -1000000f);
		SetSub(root, "impactDamage", "threshold", 0f);
		SetSub(root, "armorProperties", "pierceArmor", 400f);
		SetSub(root, "armorProperties", "blastArmor", 450f);
		SetSub(root, "armorProperties", "fireArmor", 300f);
		SetSub(root, "armorProperties", "pierceTolerance", 20f);
		SetSub(root, "armorProperties", "blastTolerance", 10f);
		SetSub(root, "armorProperties", "overpressureLimit", 60f);
		UnitPart val3 = root;
		AeroPart val4 = (AeroPart)(object)((val3 is AeroPart) ? val3 : null);
		if (val4 != null)
		{
			R.Set(val4, "wingArea", 0f);
			val4.dragArea = 0f;
			R.Set(val4, "streamlining", 0f);
		}
		return root;
	}

	private static void SetupCrew(GameObject tpl, Aircraft ac, Transform[] vis, SubController sub)
	{
		Transform transform = tpl.transform;
		Transform val = Pack.Find(vis, "CAM_pilot");
		Transform val2 = Pack.Find(vis, "CAM_copilot");
		Transform transform2 = new GameObject("akula_view")
		{
			layer = tpl.layer
		}.transform;
		transform2.SetParent(transform, false);
		transform2.position = (((Object)(object)val != (Object)null) ? val.position : transform.TransformPoint(new Vector3(0.6f, -1.8f, -6.2f)));
		transform2.rotation = transform.rotation;
		sub.viewPoint = transform2;
		((Unit)ac).cockpitViewPoint = transform2;
		Pilot[] componentsInChildren = tpl.GetComponentsInChildren<Pilot>(true);
		Transform[] array = new Transform[2] { val, val2 };
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Transform val3 = ((i < array.Length) ? array[i] : null);
			if ((Object)(object)val3 == (Object)null)
			{
				val3 = val;
			}
			if (!((Object)(object)val3 == (Object)null))
			{
				((Component)componentsInChildren[i]).transform.position = val3.position + transform.TransformDirection(new Vector3(0f, -0.8f, -0.1f));
				((Component)componentsInChildren[i]).transform.rotation = transform.rotation;
			}
		}
	}

	private static void SetupSensors(GameObject tpl, Aircraft ac, Transform[] vis)
	{
		Transform transform = tpl.transform;
		if ((Object)(object)ac.targetCam != (Object)null)
		{
			Transform transform2 = ((Component)ac.targetCam).transform;
			transform2.position = transform.TransformPoint(new Vector3(0f, 19f, -4f));
			transform2.rotation = transform.rotation;
		}
		TargetDetector[] componentsInChildren = tpl.GetComponentsInChildren<TargetDetector>(true);
		foreach (TargetDetector o in componentsInChildren)
		{
			R.Set(o, "visualRange", Mathf.Max(R.Get<float>(o, "visualRange"), 25000f));
		}
	}

	private static int SetupWeapons(Aircraft ac, Transform[] vis, UnitPart rootPart, SubController sub, Transform model)
	{
		WeaponManager weaponManager = ac.weaponManager;
		if ((Object)(object)weaponManager == (Object)null)
		{
			Plugin.Warn("no WeaponManager on donor");
			return 0;
		}
		Type pylonT = AccessTools.Inner(typeof(Hardpoint), "HardpointPylon");
		List<HardpointSet> list = new List<HardpointSet>();
		for (int i = 0; i < 3; i++)
		{
			Transform val = Pack.Find(vis, $"pt_silo_{i * 5 + 1:00}");
			Transform val2 = Pack.Find(vis, $"pt_silo_{i * 5 + 16:00}");
			Vector3 local = (Vector3)(((Object)(object)val != (Object)null && (Object)(object)val2 != (Object)null) ? ((model.InverseTransformPoint(val.position) + model.InverseTransformPoint(val2.position)) * 0.5f) : new Vector3(0f, 4.57f, 72.79f - (float)(i * 5) * 4.0776f));
			list.Add(new HardpointSet
			{
				name = string.Format("Silo block {0} ({1}, 10)", i + 1, i switch
				{
					1 => (object)"mid", 
					0 => "fore", 
					_ => "aft", 
				}),
				weaponOptions = new List<WeaponMount>(Weapons.SiloMounts),
				hardpoints = new List<Hardpoint> { HP($"akula_hp_block{i + 1}", local) },
				precludingHardpointSets = new List<byte>(),
				SymmetryWithPrev = false
			});
		}
		list.Add(new HardpointSet
		{
			name = "Torpedo tubes (8)",
			weaponOptions = new List<WeaponMount>(Weapons.TubeMounts),
			hardpoints = new List<Hardpoint> { HP("akula_hp_tubes", Vector3.zero) },
			precludingHardpointSets = new List<byte>(),
			SymmetryWithPrev = false
		});
		list.Add(new HardpointSet
		{
			name = "Sail SAM launcher (6)",
			weaponOptions = new List<WeaponMount>(Weapons.MastMounts),
			hardpoints = new List<Hardpoint> { HP("akula_hp_mast", new Vector3(0f, sub.sailTopY + 0.4f, -6f)) },
			precludingHardpointSets = new List<byte>(),
			SymmetryWithPrev = false
		});
		weaponManager.hardpointSets = list.ToArray();
		return Weapons.SiloMounts.Count + Weapons.TubeMounts.Count + Weapons.MastMounts.Count;
		Hardpoint HP(string name, Vector3 localPosition)
		{
			Transform transform = new GameObject(name)
			{
				layer = ((Component)model).gameObject.layer
			}.transform;
			transform.SetParent(model, false);
			transform.localPosition = localPosition;
			transform.localRotation = Quaternion.identity;
			Hardpoint val3 = new Hardpoint
			{
				transform = transform,
				part = rootPart,
				bayDoors = new BayDoor[0],
				BuiltInWeapons = new Weapon[0],
				BuiltInTurrets = new Turret[0],
				doorOpenDuration = 0f
			};
			if (pylonT != null)
			{
				R.Set(val3, "pylonOptions", Array.CreateInstance(pylonT, 0));
			}
			return val3;
		}
	}

	private static void ShipSounds(Encyclopedia enc)
	{
		try
		{
			List<AudioClip> list = new List<AudioClip>();
			FieldInfo[] fields = typeof(Encyclopedia).GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!(fieldInfo.GetValue(enc) is IEnumerable enumerable) || fieldInfo.FieldType == typeof(string))
				{
					continue;
				}
				foreach (object item in enumerable)
				{
					UnitDefinition val = (UnitDefinition)((item is UnitDefinition) ? item : null);
					if (val == null || !((Object)(object)val.unitPrefab != (Object)null) || !((Object)(object)val.unitPrefab.GetComponent<Ship>() != (Object)null))
					{
						continue;
					}
					AudioSource[] componentsInChildren = val.unitPrefab.GetComponentsInChildren<AudioSource>(true);
					foreach (AudioSource val2 in componentsInChildren)
					{
						if ((Object)(object)val2.clip != (Object)null && !list.Contains(val2.clip))
						{
							list.Add(val2.clip);
						}
					}
				}
			}
			Plugin.Log.LogInfo((object)("ship clips: " + string.Join(", ", list.Select((AudioClip c) => ((Object)c).name))));
			Plugin.ShipWaterClip = list.FirstOrDefault((AudioClip c) =>
			{
				string text = ((Object)c).name.ToLowerInvariant();
				return text.Contains("water") || text.Contains("wave") || text.Contains("wake") || text.Contains("hull") || text.Contains("sea");
			});
			Plugin.ShipEngineClip = list.FirstOrDefault((AudioClip c) =>
			{
				string text = ((Object)c).name.ToLowerInvariant();
				return (text.Contains("engine") || text.Contains("turbine") || text.Contains("diesel") || text.Contains("ship")) && (Object)(object)c != (Object)(object)Plugin.ShipWaterClip;
			});
		}
		catch (Exception ex)
		{
			Plugin.Warn("ship sounds " + ex.Message);
		}
	}

	private static void SetSub(object o, string field, string sub, object v)
	{
		FieldInfo fieldInfo = R.F(o.GetType(), field);
		if (fieldInfo == null)
		{
			Plugin.Warn("no " + field);
			return;
		}
		object value = fieldInfo.GetValue(o);
		if (value != null)
		{
			FieldInfo fieldInfo2 = R.F(value.GetType(), sub);
			if (fieldInfo2 == null)
			{
				Plugin.Warn("no " + field + "." + sub);
				return;
			}
			fieldInfo2.SetValue(value, v);
			fieldInfo.SetValue(o, value);
		}
	}

	private static bool IsPartType(Type t)
	{
		return typeof(UnitPart).IsAssignableFrom(t);
	}

	private static void Remap(object o, HashSet<UnitPart> dead, UnitPart root, int depth)
	{
		if (o == null || depth > 3)
		{
			return;
		}
		Type type = o.GetType();
		while (type != null && type != typeof(MonoBehaviour) && type != typeof(object))
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				Type fieldType = fieldInfo.FieldType;
				if (IsPartType(fieldType))
				{
					object value = fieldInfo.GetValue(o);
					UnitPart val = (UnitPart)((value is UnitPart) ? value : null);
					if ((Object)(object)val != (Object)null && dead.Contains(val))
					{
						fieldInfo.SetValue(o, fieldType.IsInstanceOfType(root) ? root : null);
					}
				}
				else if (fieldType.IsArray && IsPartType(fieldType.GetElementType()))
				{
					if (!(fieldInfo.GetValue(o) is Array array))
					{
						continue;
					}
					List<object> list = new List<object>();
					foreach (object item in array)
					{
						UnitPart val2 = (UnitPart)((item is UnitPart) ? item : null);
						if ((Object)(object)val2 != (Object)null && dead.Contains(val2))
						{
							if (fieldType.GetElementType().IsInstanceOfType(root) && !list.Contains(root))
							{
								list.Add(root);
							}
						}
						else if ((Object)(object)val2 != (Object)null && !list.Contains(val2))
						{
							list.Add(val2);
						}
					}
					Array array2 = Array.CreateInstance(fieldType.GetElementType(), list.Count);
					for (int j = 0; j < list.Count; j++)
					{
						array2.SetValue(list[j], j);
					}
					fieldInfo.SetValue(o, array2);
				}
				else if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>) && IsPartType(fieldType.GetGenericArguments()[0]))
				{
					if (!(fieldInfo.GetValue(o) is IList list2))
					{
						continue;
					}
					for (int num = list2.Count - 1; num >= 0; num--)
					{
						object obj = list2[num];
						UnitPart val3 = (UnitPart)((obj is UnitPart) ? obj : null);
						if ((Object)(object)val3 == (Object)null || dead.Contains(val3))
						{
							list2.RemoveAt(num);
						}
					}
				}
				else
				{
					if (!fieldType.IsClass || !(fieldType != typeof(string)) || typeof(Object).IsAssignableFrom(fieldType) || typeof(Delegate).IsAssignableFrom(fieldType))
					{
						continue;
					}
					if (fieldType.IsArray)
					{
						Type elementType = fieldType.GetElementType();
						if (!elementType.IsClass || typeof(Object).IsAssignableFrom(elementType) || !(elementType != typeof(string)))
						{
							continue;
						}
						foreach (object item2 in (fieldInfo.GetValue(o) as Array) ?? new object[0])
						{
							Remap(item2, dead, root, depth + 1);
						}
					}
					else if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>))
					{
						Type type2 = fieldType.GetGenericArguments()[0];
						if (!type2.IsClass || typeof(Object).IsAssignableFrom(type2) || !(type2 != typeof(string)))
						{
							continue;
						}
						foreach (object item3 in (fieldInfo.GetValue(o) as IList) ?? new object[0])
						{
							Remap(item3, dead, root, depth + 1);
						}
					}
					else if (fieldType.IsSerializable)
					{
						Remap(fieldInfo.GetValue(o), dead, root, depth + 1);
					}
				}
			}
			type = type.BaseType;
		}
	}
}
