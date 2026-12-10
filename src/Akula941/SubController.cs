using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using Random = UnityEngine.Random;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Akula941;

public class SubController : MonoBehaviour, IEngine
{
	private class Pending
	{
		public MountedMissile mm;

		public object[] args;

		public int door;

		public float launchAt;

		public bool tube;

		public bool mast;

		public bool subLaunch;

		public List<Unit> slbmTargets;

		public Vector3 slbmAim;
	}

	public float deckY = 5.57f;

	public float sailTopY = 14.94f;

	public float keelY = -10.9f;

	public float bowZ = 85f;

	public float sternZ = -88f;

	public Transform viewPoint;

	public Transform crewExit;

	public Transform[] doors;

	public Quaternion[] doorBase;

	public Quaternion[] doorOpen;

	public Transform[] torpDoors;

	public Quaternion[] torpDoorBase;

	public Quaternion[] torpDoorOpen;

	public Transform[] masts;

	public Vector3[] mastBase;

	public Vector3[] mastUp;

	public Transform[] screws;

	public Transform[] rudders;

	public Transform[] planes;

	public GameObject cradle;

	public Transform camScreen;

	public Transform btnLeft;

	public Transform btnRight;

	public Quaternion[] screwBase;

	public Quaternion[] rudderBase;

	public Quaternion[] planeBase;

	public const float SurfaceFreeboard = 1.55f;

	public const float MinDepth = 18f;

	public const float MaxDepth = 320f;

	public const float VmaxSurf = 18.52f;

	public const float VmaxSub = 20.6f;

	public const float VmaxRev = 6.2f;

	public const float DoorTime = 3.2f;

	public const float TorpDoorTime = 2.0f;

	public const int MaxTorpReserve = 16;

	public const int MaxSamReserve = 12;

	public const int MaxSiloReserve = 10;

	[NonSerialized]
	public Aircraft aircraft;

	[NonSerialized]
	public float depth = 30f;

	[NonSerialized]
	public float mastT;

	[NonSerialized]
	public float throttleCmd;

	[NonSerialized]
	public float steerCmd;

	[NonSerialized]
	public float[] doorT;

	[NonSerialized]
	public float[] torpDoorT;

	[NonSerialized]
	public bool obstacleAhead;

	[NonSerialized]
	public float obstacleDist;

	[NonSerialized]
	public float bottomClear = 999f;

	public readonly List<float> depthLog = new List<float>();

	private Rigidbody rb;

	private ControlInputs inputs;

	private float baseRcs = -1f;

	private float spin;

	private float planeAng;

	private float rudderAng;

	private float rpm = 20f;

	private float nextWarn;

	private float startedAt;

	private float nextLog;

	private float nextSteerLog;

	private float nextYawKillLog;

	private bool headingHold;

	private float holdHeading;

	private bool lastGearDeployed;


	private float nextHud;

	private float nextPing;

	private bool spawnSnapped;

	private bool abandoned;

	private bool hudHidden;

	private readonly List<Pending> pending = new List<Pending>();

	private float[] doorCloseAt;

	private bool[] doorSubOpen;

	private float[] torpDoorCloseAt;

	[NonSerialized]
	public List<Unit> NextSlbmTargets;

	[NonSerialized]
	public Vector3 NextSlbmAim;

	private float lastSilo;

	private float lastTube;

	public int torpReserve = 16;

	public int samReserve = 12;

	public int siloReserve = 10;

	[NonSerialized]
	public Vector3 home;

	private bool homeSet;

	private float nextReload;

	private float nextResupply;

	private readonly Dictionary<MountedMissile, float> emptySince = new Dictionary<MountedMissile, float>();

	private readonly List<MountedMissile> mounts = new List<MountedMissile>();

	private float mountsAt;

	public const float TubeReload = 20f;

	public const float MastReload = 10f;

	public const float SiloReload = 25f;

	public const float SlbmReload = 30f;

	private static MethodInfo rearmMi;

	private float shipAt;

	private bool shipNear;

	private static MethodInfo fireMi;

	private AudioSource engineSrc;

	private AudioSource waterSrc;

	private AudioSource interiorSrc;

	private Vector3 bScaleL;

	private Vector3 bScaleR;

	private bool bInit;

	public bool Preview
	{
		get
		{
			try
			{
				return (Object)(object)aircraft != (Object)null && !((Unit)aircraft).networked;
			}
			catch
			{
				return false;
			}
		}
	}

	public bool Submerged
	{
		get
		{
			if ((Object)(object)aircraft != (Object)null)
			{
				return aircraft.gearDeployed;
			}
			return false;
		}
	}

	public float SeaY => Datum.LocalSeaY;

	public float DeckDepth
	{
		get
		{
			return SeaY - (((Component)this).transform.position.y + deckY);
		}
	}

	public float Speed
	{
		get
		{
			if (!((Object)(object)rb != (Object)null))
			{
				return 0f;
			}
			return Vector3.Dot(rb.velocity, ((Component)this).transform.forward);
		}
	}

	public float VertSpeed
	{
		get
		{
			if (!((Object)(object)rb != (Object)null))
			{
				return 0f;
			}
			return rb.velocity.y;
		}
	}

	public float Rpm => rpm;

	public bool FullySurfaced
	{
		get
		{
			if (!Submerged && DeckDepth < 0.6f && !abandoned && (Object)(object)aircraft != (Object)null)
			{
				return !((Unit)aircraft).disabled;
			}
			return false;
		}
	}

	public bool InCockpit { get; private set; }

	public int PendingCount => pending.Count;

	public List<MountedMissile> Mounts
	{
		get
		{
			if (Time.time > mountsAt)
			{
				mountsAt = Time.time + 1f;
				mounts.Clear();
				mounts.AddRange(((Component)this).GetComponentsInChildren<MountedMissile>(true));
			}
			return mounts;
		}
	}

	public bool AtBase { get; private set; }

	[NonSerialized]
	public bool ResupplyLocked;

	[NonSerialized]
	public CargoResupply Cargo;

	Transform IEngine.transform => ((Component)this).transform;

	public event Action OnEngineDisable;

	public event Action OnEngineDamage;

	private void Awake()
	{
		aircraft = ((Component)this).GetComponent<Aircraft>();
		rb = ((Component)this).GetComponent<Rigidbody>();
		doorT = new float[(doors != null) ? doors.Length : 0];
		torpDoorT = new float[(torpDoors != null) ? torpDoors.Length : 0];
		try
		{
			if ((Object)(object)aircraft != (Object)null && aircraft.engines != null && !aircraft.engines.Contains((IEngine)(object)this))
			{
				aircraft.engines.Add((IEngine)(object)this);
			}
		}
		catch
		{
		}
	}

	private void Start()
	{
		startedAt = Time.time;
		if ((Object)(object)rb != (Object)null)
		{
			rb.useGravity = false;
			rb.drag = 0f;
			rb.angularDrag = 0.3f;
			rb.maxAngularVelocity = 1.0f;
		}
		UnregisterAero();
		if (Preview)
		{
			if ((Object)(object)rb != (Object)null)
			{
				rb.isKinematic = true;
			}
			Transform transform = ((Component)this).transform;
			transform.position += Vector3.up * (0f - keelY + 3f);
			if ((Object)(object)rb != (Object)null)
			{
				rb.position = ((Component)this).transform.position;
			}
			if ((Object)(object)cradle != (Object)null)
			{
				cradle.SetActive(true);
			}
		}
		else if ((Object)(object)cradle != (Object)null)
		{
			cradle.SetActive(false);
		}
		if (!Preview)
		{
			SetupAudio();
		}
		Plugin.Log.LogInfo((object)$"Leviathan spawned: mass {(((Object)(object)rb != (Object)null) ? rb.mass : 0f):F0} kg, y {((Component)this).transform.position.y:F1}, sea {SeaY:F1}");
	}

	private void UnregisterAero()
	{
		try
		{
			MethodInfo method = typeof(AeroPart).GetMethod("UnregisterFromJob", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			AeroPart[] componentsInChildren = ((Component)this).GetComponentsInChildren<AeroPart>(true);
			foreach (AeroPart obj in componentsInChildren)
			{
				method?.Invoke(obj, null);
			}
		}
		catch (Exception ex)
		{
			Plugin.WarnOnce("unregister aero: " + ex.Message);
		}
	}

	private bool Authority()
	{
		try
		{
			return (Object)(object)aircraft != (Object)null && ((Unit)aircraft).LocalSim;
		}
		catch
		{
			return false;
		}
	}

	public bool IsLocalPlayer()
	{
		try
		{
			return (Object)(object)aircraft != (Object)null && GameManager.IsLocalAircraft(aircraft);
		}
		catch
		{
			return false;
		}
	}

	private void FixedUpdate()
	{
		if ((Object)(object)rb == (Object)null || (Object)(object)aircraft == (Object)null || Preview || !Authority() || rb.isKinematic)
		{
			return;
		}
		if (inputs == null)
		{
			inputs = aircraft.GetInputs();
		}
		rb.useGravity = false;
		float fixedDeltaTime = Time.fixedDeltaTime;
		bool disabled = ((Unit)aircraft).disabled;
		bool flag = false;
		try
		{
			flag = aircraft.HasEjected();
		}
		catch
		{
		}
		abandoned = disabled & flag;
		bool flag2 = disabled && !flag;
		if (aircraft.gearDeployed != lastGearDeployed)
		{
			lastGearDeployed = aircraft.gearDeployed;
			steerCmd = 0f;
			headingHold = false;
			holdHeading = ((Component)this).transform.eulerAngles.y;
			Vector3 angularVelocityGear = rb.angularVelocity;
			angularVelocityGear.y = 0f;
			rb.angularVelocity = angularVelocityGear;
			Plugin.Log.LogInfo((object)$"[gear] {(lastGearDeployed ? "submerged" : "surfaced")}: rudder reset to neutral, yaw rate cleared");
		}
		if (!spawnSnapped)
		{
			spawnSnapped = true;
			if (Time.time - startedAt < 8f)
			{
				Vector3 position = rb.position;
				position.y = SeaY + SurfaceFreeboard - deckY;
				rb.position = position;
				((Component)this).transform.position = position;
				rb.velocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;
			}
			try
			{
				if (!disabled && aircraft.gearDeployed)
				{
					aircraft.SetGear(false);
				}
			}
			catch
			{
			}
		}
		bool flag3 = IsLocalPlayer();
		bool flag4 = flag3 && (Plugin.KeyHeld(Plugin.DepthUpKey.Value) || Plugin.KeyHeld(Plugin.DepthDownKey.Value));
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (inputs != null && !disabled)
		{
			num = Mathf.Clamp01(inputs.throttle);
			num2 = inputs.roll + (flag4 ? 0f : inputs.yaw);
			num3 = Mathf.Clamp(inputs.pitch, -1f, 1f);
			num4 = Mathf.Clamp01(inputs.brake);
		}
		if (flag3 && !disabled)
		{
			if (Plugin.KeyHeld(Plugin.TurnLeftKey.Value))
			{
				num2--;
			}
			if (Plugin.KeyHeld(Plugin.TurnRightKey.Value))
			{
				num2++;
			}
		}
		num2 = Mathf.Clamp(num2, -1f, 1f);
		if (ResupplyLocked)
		{
			num = 0f;
			num2 = 0f;
			num3 = 0f;
			num4 = 1f;
		}
		throttleCmd = num;
		steerCmd = Mathf.MoveTowards(steerCmd, num2, fixedDeltaTime * 2.8f);
		bool flag5 = Submerged && !abandoned && !ResupplyLocked;
		if (flag5)
		{
			float num5 = 0f;
			if (flag3)
			{
				if (Plugin.KeyHeld(Plugin.DepthUpKey.Value))
				{
					num5--;
				}
				if (Plugin.KeyHeld(Plugin.DepthDownKey.Value))
				{
					num5++;
				}
			}
			if (Plugin.PitchControlsDepth.Value && Mathf.Abs(num3) > 0.08f)
			{
				num5 += 0f - num3;
			}
			depth = Mathf.Clamp(depth + num5 * Plugin.DepthRate.Value * fixedDeltaTime, 18f, 320f);
		}
		float num6 = (flag5 ? (SeaY - depth - deckY) : (SeaY + SurfaceFreeboard - deckY));
		if (flag2)
		{
			num6 = ((Component)this).transform.position.y - 40f;
		}
		if (Bottom(out var floorY))
		{
			bottomClear = ((Component)this).transform.position.y + keelY - floorY;
			float num7 = floorY + 8f - keelY;
			if (!flag2 && num6 < num7)
			{
				num6 = num7;
				if (flag5)
				{
					depth = Mathf.Clamp(SeaY - deckY - num7, 18f, 320f);
				}
			}
		}
		float y = ((Component)this).transform.position.y;
		float y2 = rb.velocity.y;
		float num8 = Mathf.Clamp((num6 - y) * 0.22f, flag2 ? (-1.2f) : (-3.5f), 3.5f);
		float num9 = Mathf.Clamp((num8 - y2) * 0.9f, -1.4f, 1.4f);
		rb.AddForce(Vector3.up * num9, (ForceMode)5);
		Vector3 val = Vector3.ProjectOnPlane(((Component)this).transform.forward, Vector3.up);
		Vector3 normalized = val.normalized;
		Vector3 val2 = Vector3.Cross(Vector3.up, normalized);
		Vector3 val3 = Vector3.ProjectOnPlane(rb.velocity, Vector3.up);
		float num10 = Vector3.Dot(val3, normalized);
		float num11 = Vector3.Dot(val3, val2);
		float num12 = (Submerged ? VmaxSub : VmaxSurf) * Plugin.SpeedScale.Value;
		float num13 = ((num4 > 0.05f) ? ((0f - VmaxRev) * num4) : (num * num12));
		if (abandoned | flag2)
		{
			num13 = 0f;
		}
		float num14 = Mathf.Clamp((num13 - num10) * 0.11f, -0.65f, 0.55f);
		float num15 = (0f - num11) * 0.65f;
		rb.AddForce(normalized * num14 + val2 * num15, (ForceMode)5);
		float num16 = Mathf.Clamp01(Mathf.Abs(num10) / 5f);
		bool flag6 = num10 < -0.3f;
		float num17;
		if (Mathf.Abs(steerCmd) < 0.03f)
		{
			headingHold = true;
			num17 = 0f;
		}
		else
		{
			headingHold = false;
			num17 = steerCmd * (flag6 ? (Mathf.Lerp(1.6f, 3.0f, num16) * -1f) : Mathf.Lerp(2.4f, 6.2f, num16)) * ((float)Math.PI / 180f);
		}
		Vector3 angularVelocity = rb.angularVelocity;
		float num18 = ((Mathf.Abs(steerCmd) < 0.05f) ? 3.2f : 1.8f);
		float num19 = Mathf.Clamp((num17 - angularVelocity.y) * num18, -0.18f, 0.18f);
		float num20 = Mathf.Clamp((0f - num8) * 1.4f, -6f, 6f);
		if (flag2)
		{
			num20 = 12f;
		}
		Vector3 eulerAngles = ((Component)this).transform.eulerAngles;
		float num21 = Mathf.DeltaAngle(0f, eulerAngles.x);
		float num22 = Mathf.DeltaAngle(0f, eulerAngles.z);
		float num23 = Mathf.Clamp(angularVelocity.y * 57.29578f * 0.65f * (Submerged ? (-1f) : 1f), -3f, 3f);
		Vector3 val4 = ((Component)this).transform.InverseTransformDirection(angularVelocity);
		float num24 = (num20 - num21) * ((float)Math.PI / 180f) * 0.15f - val4.x * 0.8f;
		float num25 = (num23 - num22) * ((float)Math.PI / 180f) * 0.15f - val4.z * 0.8f;
		rb.AddTorque(((Component)this).transform.right * num24 + ((Component)this).transform.forward * num25 + Vector3.up * num19, (ForceMode)5);
		if (Mathf.Abs(steerCmd) < 0.03f)
		{
			Vector3 angularVelocityLock = rb.angularVelocity;
			if (Mathf.Abs(angularVelocityLock.y) > 0.004f)
			{
				angularVelocityLock.y = 0f;
				rb.angularVelocity = angularVelocityLock;
				if (Time.time > nextYawKillLog)
				{
					nextYawKillLog = Time.time + 2f;
					Plugin.Log.LogInfo((object)$"[steer] yaw lock: rudder neutral, cleared {angularVelocity.y * 57.29578f:F1} deg/s");
				}
			}
		}
		if (Time.time > nextSteerLog)
		{
			nextSteerLog = Time.time + 1f;
			float numLog = ((inputs != null) ? inputs.roll : 0f);
			if (Mathf.Abs(steerCmd) > 0.05f || Mathf.Abs(angularVelocity.y) > 0.01f || Mathf.Abs(numLog) > 0.05f)
			{
				Plugin.Log.LogInfo((object)$"[steer] cmd={steerCmd:F2} roll={numLog:F2} yaw={((inputs != null) ? inputs.yaw : 0f):F2} wY={angularVelocity.y * 57.29578f:F2}deg/s sub={Submerged} spd={num10:F1}");
			}
		}
		if (Time.time > nextWarn - 3.5f)
		{
			Vector3 val5 = ((Component)this).transform.TransformPoint(new Vector3(0f, (keelY + deckY) * 0.5f, bowZ));
			RaycastHit val6 = default;
			obstacleAhead = flag5 && Mathf.Abs(num10) > 0.5f && Physics.SphereCast(val5, 9f, normalized * Mathf.Sign(num10 + 0.01f), out val6, 600f, -1, (QueryTriggerInteraction)1) && !IsSelf(val6.collider);
			obstacleDist = (obstacleAhead ? val6.distance : 0f);
			if ((obstacleAhead & flag3) && Time.time > nextWarn)
			{
				nextWarn = Time.time + 4f;
				Plugin.Report($"OBSTACLE AHEAD {obstacleDist:F0} m - RISE ({Plugin.DepthUpKey.Value})", 3.5f);
			}
		}
	}

	private bool IsSelf(Collider c)
	{
		if ((Object)(object)c != (Object)null)
		{
			return ((Component)c).transform.IsChildOf(((Component)this).transform);
		}
		return false;
	}

	private bool Bottom(out float floorY)
	{
		floorY = float.NegativeInfinity;
		Vector3 val = ((Component)this).transform.position + Vector3.up * 30f;
		float num = float.NegativeInfinity;
		RaycastHit[] array = Physics.RaycastAll(val, Vector3.down, 2500f, -1, (QueryTriggerInteraction)1);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit val2 = array[i];
			if (!IsSelf(val2.collider) && (Object)(object)val2.collider.attachedRigidbody == (Object)null && val2.point.y > num)
			{
				num = val2.point.y;
			}
		}
		if (num == float.NegativeInfinity)
		{
			return false;
		}
		floorY = num;
		return true;
	}

	public bool DoorBusy(int i)
	{
		if (doorT != null && i >= 0 && i < doorT.Length)
		{
			return doorT[i] > 0.02f;
		}
		return false;
	}

	public bool QueueLaunch(MountedMissile mm, object[] args)
	{
		foreach (Pending item in this.pending)
		{
			if ((Object)(object)item.mm == (Object)(object)mm)
			{
				return true;
			}
		}
		bool flag = ((Object)((Component)mm).gameObject).name.StartsWith("aktube_");
		bool flag2 = ((Object)((Component)mm).gameObject).name.StartsWith("akmast_");
		bool isSlbm = (Object)(object)((Weapon)mm).info != (Object)null && (Object)(object)((Weapon)mm).info.weaponPrefab != (Object)null && (Object)(object)((Weapon)mm).info.weaponPrefab.GetComponent<SlbmMissile>() != (Object)null;
		int num = flag2 ? (-1) : (flag ? NearestTorpDoor(((Component)mm).transform.position) : NearestDoor(((Component)mm).transform.position));
		float time = Time.time;
		Pending pending = new Pending
		{
			mm = mm,
			args = (object[])args.Clone(),
			door = num,
			tube = flag,
			mast = flag2,
			subLaunch = isSlbm
		};
		if (isSlbm)
		{
			if (NextSlbmTargets != null && NextSlbmTargets.Count > 0)
			{
				pending.slbmTargets = new List<Unit>(NextSlbmTargets);
				pending.slbmAim = NextSlbmAim;
				NextSlbmTargets = null;
			}
			else if ((Object)(object)aircraft != (Object)null && (Object)(object)aircraft.weaponManager != (Object)null)
			{
				List<Unit> tl = aircraft.weaponManager.GetTargetList();
				if (tl != null && tl.Count > 0)
				{
					pending.slbmTargets = new List<Unit>(tl);
				}
				pending.slbmAim = ((Component)this).transform.position + ((Component)this).transform.forward * 45000f;
			}
		}
		if (flag2)
		{
			pending.launchAt = time + 0.6f;
		}
		else if (flag)
		{
			pending.launchAt = Mathf.Max(time + TorpDoorTime + 0.35f, lastTube + 1.6f);
			lastTube = pending.launchAt;
			Vector3 sndPos = (num >= 0 && torpDoors != null && num < torpDoors.Length && (Object)(object)torpDoors[num] != (Object)null)
				? torpDoors[num].position
				: ((Component)this).transform.TransformPoint(new Vector3(0f, -3f, bowZ - 6f));
			Sound("hydraulic_pump_loop", sndPos, 0.65f, TorpDoorTime);
		}
		else
		{
			pending.launchAt = Mathf.Max(time + 3.2f + 0.5f, lastSilo + 2.4f);
			lastSilo = pending.launchAt;
			if (num >= 0)
			{
				Sound("hydraulic_pump_loop", doors[num].position, 0.8f, 3.2f);
			}
		}
		this.pending.Add(pending);
		try
		{
			R.Set(mm, "ammo", 0);
		}
		catch
		{
		}
		return true;
	}

	private int NearestTorpDoor(Vector3 p)
	{
		if (torpDoors == null || torpDoors.Length == 0)
		{
			return -1;
		}
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < torpDoors.Length; i++)
		{
			if (!((Object)(object)torpDoors[i] == (Object)null))
			{
				float sqrMagnitude = (torpDoors[i].position - p).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = i;
				}
			}
		}
		return result;
	}

	private int NearestDoor(Vector3 p)
	{
		if (doors == null)
		{
			return -1;
		}
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < doors.Length; i++)
		{
			if (!((Object)(object)doors[i] == (Object)null))
			{
				Vector3 val = doors[i].position - p;
				val.y = 0f;
				float sqrMagnitude = val.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = i;
				}
			}
		}
		return result;
	}

	private void RunLaunches()
	{
		if (this.pending.Count == 0)
		{
			return;
		}
		float time = Time.time;
		for (int num = this.pending.Count - 1; num >= 0; num--)
		{
			Pending pending = this.pending[num];
			if ((Object)(object)pending.mm == (Object)null)
			{
				this.pending.RemoveAt(num);
			}
			else if (!((Object)(object)aircraft != (Object)null) || ((Unit)aircraft).disabled || (!pending.tube && !pending.subLaunch && !FullySurfaced) || (pending.subLaunch && DeckDepth > SlbmMissile.MaxSlbmDepth + 5f))
			{
				try
				{
					R.Set(pending.mm, "ammo", 1);
				}
				catch
				{
				}
				this.pending.RemoveAt(num);
			}
			else if (!(time < pending.launchAt)
				&& (!pending.tube || pending.door < 0 || torpDoorT == null || pending.door >= torpDoorT.Length || !(torpDoorT[pending.door] < 0.96f))
				&& (pending.tube || pending.door < 0 || !(doorT[pending.door] < 0.98f)))
			{
				this.pending.RemoveAt(num);
				try
				{
					R.Set(pending.mm, "ammo", 1);
					ParameterInfo[] parameters = AccessTools_Fire().GetParameters();
					for (int i = 0; i < parameters.Length && i < pending.args.Length; i++)
					{
						if (parameters[i].ParameterType == typeof(Vector3) && (Object)(object)rb != (Object)null)
						{
							pending.args[i] = rb.velocity;
						}
					}
					if (pending.subLaunch)
					{
						SlbmMissile.EnqueueOrder((Unit)(object)aircraft, pending.slbmTargets, pending.slbmAim);
					}
					Plugin.BypassFire = true;
					AccessTools_Fire().Invoke(pending.mm, pending.args);
					ProjectileCam.Expect(this, ((Component)pending.mm).transform.position, pending.tube);
				}
				catch (Exception ex)
				{
					Plugin.Warn("launch: " + ex.Message);
				}
				finally
				{
					Plugin.BypassFire = false;
				}
				if (pending.tube && pending.door >= 0 && torpDoorCloseAt != null && pending.door < torpDoorCloseAt.Length)
				{
					torpDoorCloseAt[pending.door] = time + 4.0f;
				}
				else if (!pending.tube && pending.door >= 0)
				{
					doorCloseAt[pending.door] = time + 6f;
					if (pending.subLaunch && doorSubOpen != null && pending.door < doorSubOpen.Length)
					{
						doorSubOpen[pending.door] = true;
					}
				}
			}
		}
	}

	public float ReloadProgress(MountedMissile m, float dur)
	{
		if (!emptySince.TryGetValue(m, out var value))
		{
			return 0f;
		}
		return Mathf.Clamp01((Time.time - value) / dur);
	}

	private static void Rearm(MountedMissile m)
	{
		if (rearmMi == null)
		{
			rearmMi = AccessTools.Method(typeof(MountedMissile), "Rearm", (Type[])null, (Type[])null);
		}
		ParameterInfo[] parameters = rearmMi.GetParameters();
		object[] array = new object[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			ref object reference = ref array[i];
			object obj;
			if (parameters[i].ParameterType == typeof(WeaponStation))
			{
				obj = R.Get<WeaponStation>(m, "weaponStation");
			}
			else
			{
				obj = (parameters[i].ParameterType.IsValueType ? Activator.CreateInstance(parameters[i].ParameterType) : null);
			}
			reference = obj;
		}
		rearmMi.Invoke(m, array);
	}

	private void Reload()
	{
		if (((Unit)aircraft).disabled || Preview)
		{
			return;
		}
		if (!homeSet && Time.time - startedAt > 3f)
		{
			homeSet = true;
			home = ((Component)this).transform.position;
		}
		float time = Time.time;
		if (time < nextReload)
		{
			return;
		}
		nextReload = time + 0.5f;
		int atBase;
		if (homeSet && FullySurfaced && Mathf.Abs(Speed) < 1.5f)
		{
			Vector3 val = ((Component)this).transform.position - home;
			atBase = ((val.sqrMagnitude < 6250000f) ? 1 : 0);
		}
		else
		{
			atBase = 0;
		}
		bool nearBase = NearFriendlyBase();
		bool nearShip = NearFriendlyShip();
		bool resupHere = FullySurfaced && Mathf.Abs(Speed) < 2.5f && (atBase != 0 || nearBase || nearShip);
		AtBase = resupHere;
		bool flag = resupHere;
		foreach (MountedMissile mount in Mounts)
		{
			if ((Object)(object)mount == (Object)null)
			{
				continue;
			}
			bool flag2 = R.Get<bool>(mount, "fired");
			bool flag3 = false;
			foreach (Pending item in pending)
			{
				if ((Object)(object)item.mm == (Object)(object)mount)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag2 | flag3)
			{
				emptySince.Remove(mount);
				continue;
			}
			if (!emptySince.ContainsKey(mount))
			{
				emptySince[mount] = time;
			}
			string name = ((Object)((Component)mount).gameObject).name;
			bool isTube = name.StartsWith("aktube_");
			bool isMast = name.StartsWith("akmast_");
			bool isSlbm = !isTube && !isMast && (Object)(object)((Weapon)mount).info != (Object)null && (Object)(object)((Weapon)mount).info.weaponPrefab != (Object)null && (Object)(object)((Weapon)mount).info.weaponPrefab.GetComponent<SlbmMissile>() != (Object)null;
			float num = isTube ? TubeReload : (isMast ? MastReload : (isSlbm ? SlbmReload : SiloReload));
			if (time - emptySince[mount] < num)
			{
				continue;
			}
			// Realistic reload rules:
			// - Torpedoes: reload from onboard torpReserve (max 16) anywhere, or unlimited at base/tender
			// - Sail SAMs: reload from onboard samReserve (max 12) anywhere, or at base/tender
			// - Standard deck silos: reload from onboard siloReserve (max 10) when surfaced, or at base/tender
			// - Strategic SLBMs: huge missiles reload ONLY at base or alongside a friendly supply ship while surfaced
			if (isTube && torpReserve <= 0 && !flag)
			{
				continue;
			}
			if (isMast && samReserve <= 0 && !flag)
			{
				continue;
			}
			if (isSlbm && (!flag || !FullySurfaced))
			{
				continue;
			}
			if (!isTube && !isMast && !isSlbm && ((!flag && siloReserve <= 0) || !FullySurfaced))
			{
				continue;
			}
			try
			{
				Rearm(mount);
				if (isTube && !flag)
				{
					torpReserve--;
				}
				else if (isMast && !flag)
				{
					samReserve--;
				}
				else if (!isTube && !isMast && !isSlbm && !flag)
				{
					siloReserve--;
				}
				emptySince.Remove(mount);
				Sound("hydraulic_stop_clunk", ((Component)mount).transform.position, 0.7f, 2f);
			}
			catch (Exception ex)
			{
				Plugin.WarnOnce("rearm " + ex.Message);
			}
		}
		if (flag && time > nextResupply)
		{
			nextResupply = time + 15f;
			if (torpReserve < MaxTorpReserve)
			{
				torpReserve++;
			}
			if (samReserve < MaxSamReserve)
			{
				samReserve++;
			}
			if (siloReserve < MaxSiloReserve)
			{
				siloReserve++;
			}
		}
	}

	private float baseAt;

	private bool baseNear;

	private bool NearFriendlyBase()
	{
		if (Time.time < baseAt)
		{
			return baseNear;
		}
		baseAt = Time.time + 3f;
		baseNear = false;
		try
		{
			Airbase[] all = Object.FindObjectsOfType<Airbase>();
			Vector3 pos = ((Component)this).transform.position;
			FactionHQ myHq = ((Unit)aircraft).NetworkHQ;
			foreach (Airbase ab in all)
			{
				if ((Object)(object)ab != (Object)null && !ab.disabled && ((Object)(object)myHq == (Object)null || (Object)(object)ab.CurrentHQ == (Object)(object)myHq))
				{
					Vector3 d = ((Component)ab).transform.position - pos;
					d.y = 0f;
					if (d.sqrMagnitude < 16000000f) // within 4 km of friendly base
					{
						baseNear = true;
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool NearFriendlyShip()
	{
		if (Time.time < shipAt)
		{
			return shipNear;
		}
		shipAt = Time.time + 5f;
		shipNear = false;
		try
		{
			Ship[] array = Object.FindObjectsOfType<Ship>();
			foreach (Ship val in array)
			{
				if ((Object)(object)val != (Object)null && !((Unit)val).disabled && (Object)(object)((Unit)val).NetworkHQ == (Object)(object)((Unit)aircraft).NetworkHQ)
				{
					Vector3 val2 = ((Component)val).transform.position - ((Component)this).transform.position;
					if (val2.sqrMagnitude < 2250000f && Mathf.Abs(Speed) < 1.5f && FullySurfaced)
					{
						shipNear = true;
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static MethodInfo AccessTools_Fire()
	{
		return fireMi ?? (fireMi = AccessTools.Method(typeof(MountedMissile), "Fire", (Type[])null, (Type[])null));
	}

	private void Sound(string clip, Vector3 at, float vol, float len)
	{
		try
		{
			AudioClip val = Plugin.Clip(clip);
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			GameObject val2 = new GameObject("AK_snd");
			val2.transform.position = at;
			val2.transform.SetParent(((Component)this).transform, true);
			AudioSource val3 = val2.AddComponent<AudioSource>();
			Plugin.Route(val3);
			val3.clip = val;
			val3.spatialBlend = (InCockpit ? 0.6f : 1f);
			val3.volume = vol;
			val3.minDistance = 20f;
			val3.maxDistance = 1500f;
			val3.loop = len > val.length;
			val3.Play();
			Object.Destroy((Object)(object)val2, len);
			if (clip == "hydraulic_pump_loop")
			{
				AudioClip val4 = Plugin.Clip("hydraulic_stop_clunk");
				if ((Object)(object)val4 != (Object)null)
				{
					AudioSource val5 = val2.AddComponent<AudioSource>();
					Plugin.Route(val5);
					val5.clip = val4;
					val5.spatialBlend = val3.spatialBlend;
					val5.volume = vol;
					val5.minDistance = 20f;
					val5.maxDistance = 1500f;
					val5.PlayDelayed(Mathf.Max(0f, len - 0.4f));
				}
			}
		}
		catch
		{
		}
	}

	private AudioSource Loop(AudioClip c, Vector3 local, float minD, float maxD)
	{
		if ((Object)(object)c == (Object)null)
		{
			return null;
		}
		GameObject val = new GameObject("AK_loop_" + ((Object)c).name);
		val.transform.SetParent(((Component)this).transform, false);
		val.transform.localPosition = local;
		AudioSource val2 = val.AddComponent<AudioSource>();
		Plugin.Route(val2);
		val2.clip = c;
		val2.loop = true;
		val2.spatialBlend = 1f;
		val2.minDistance = minD;
		val2.maxDistance = maxD;
		val2.rolloffMode = (AudioRolloffMode)0;
		val2.dopplerLevel = 0.2f;
		val2.volume = 0f;
		val2.time = Random.value * c.length * 0.9f;
		val2.Play();
		return val2;
	}

	private void SetupAudio()
	{
		try
		{
			engineSrc = Loop(Plugin.ShipEngineClip ?? Plugin.Clip("sub_engine"), new Vector3(0f, -2f, sternZ + 20f), 60f, 3000f);
			waterSrc = Loop(Plugin.ShipWaterClip ?? Plugin.Clip("sea_wash"), new Vector3(0f, deckY, bowZ - 25f), 50f, 2500f);
			interiorSrc = Loop(Plugin.Clip("sub_interior"), ((Object)(object)viewPoint != (Object)null) ? ((Component)this).transform.InverseTransformPoint(viewPoint.position) : Vector3.zero, 3f, 40f);
			if ((Object)(object)interiorSrc != (Object)null)
			{
				interiorSrc.spatialBlend = 0f;
			}
		}
		catch (Exception ex)
		{
			Plugin.WarnOnce("audio " + ex.Message);
		}
	}

	private void UpdateAudio(float dt)
	{
		float num = Mathf.Abs(Speed);
		float num2 = Mathf.Clamp01(num / 17f);
		bool disabled = ((Unit)aircraft).disabled;
		if ((Object)(object)engineSrc != (Object)null)
		{
			float num3 = (disabled ? 0f : ((InCockpit ? 0.35f : 0.75f) * (0.35f + 0.65f * Mathf.Max(num2, throttleCmd))));
			engineSrc.volume = Mathf.MoveTowards(engineSrc.volume, num3, dt * 0.5f);
			engineSrc.pitch = 0.75f + 0.45f * num2;
		}
		if ((Object)(object)waterSrc != (Object)null)
		{
			float num4 = (InCockpit ? 0.15f : 0.85f) * Mathf.Clamp01(num / 6f) * ((Submerged && DeckDepth > 2f) ? 0.55f : 1f);
			waterSrc.volume = Mathf.MoveTowards(waterSrc.volume, num4, dt * 0.6f);
			waterSrc.pitch = 0.85f + 0.3f * num2;
		}
		if ((Object)(object)interiorSrc != (Object)null)
		{
			interiorSrc.volume = Mathf.MoveTowards(interiorSrc.volume, (InCockpit && !disabled) ? 0.35f : 0f, dt * 0.8f);
		}
		if (InCockpit && Submerged && DeckDepth > 5f && Time.time > nextPing && !disabled)
		{
			nextPing = Time.time + 25f + Random.value * 15f;
			AudioClip val = Plugin.Clip("sonar_ping");
			if ((Object)(object)val != (Object)null && (Object)(object)interiorSrc != (Object)null)
			{
				interiorSrc.PlayOneShot(val, 0.25f);
			}
		}
	}

	private void Update()
	{
		if ((Object)(object)aircraft == (Object)null)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (doorT == null || doorT.Length != ((doors != null) ? doors.Length : 0))
		{
			doorT = new float[(doors != null) ? doors.Length : 0];
		torpDoorT = new float[(torpDoors != null) ? torpDoors.Length : 0];
		}
		if (doorCloseAt == null || doorCloseAt.Length != doorT.Length)
		{
			doorCloseAt = new float[doorT.Length];
			doorSubOpen = new bool[doorT.Length];
		}
		if (torpDoorT == null || torpDoorT.Length != ((torpDoors != null) ? torpDoors.Length : 0))
		{
			torpDoorT = new float[(torpDoors != null) ? torpDoors.Length : 0];
		}
		if (torpDoorCloseAt == null || torpDoorCloseAt.Length != torpDoorT.Length)
		{
			torpDoorCloseAt = new float[torpDoorT.Length];
		}
		UpdateView();
		RunLaunches();
		Reload();
		float time = Time.time;
		for (int i = 0; i < doorT.Length; i++)
		{
			if (time >= doorCloseAt[i] && doorSubOpen != null && i < doorSubOpen.Length)
			{
				doorSubOpen[i] = false;
			}
			bool allowSub = doorSubOpen != null && i < doorSubOpen.Length && doorSubOpen[i];
			bool flag = time < doorCloseAt[i] && (!aircraft.gearDeployed || allowSub);
			foreach (Pending item in pending)
			{
				if (!item.tube && item.door == i)
				{
					flag = true;
					break;
				}
			}
			doorT[i] = Mathf.MoveTowards(doorT[i], flag ? 1f : 0f, deltaTime / 3.2f);
			if ((Object)(object)doors[i] != (Object)null)
			{
				doors[i].localRotation = Quaternion.Slerp(doorBase[i], doorOpen[i], Mathf.SmoothStep(0f, 1f, doorT[i]));
			}
		}
		for (int i = 0; i < torpDoorT.Length; i++)
		{
			bool tOpen = time < torpDoorCloseAt[i];
			foreach (Pending item in pending)
			{
				if (item.tube && item.door == i)
				{
					tOpen = true;
					break;
				}
			}
			torpDoorT[i] = Mathf.MoveTowards(torpDoorT[i], tOpen ? 1f : 0f, deltaTime / TorpDoorTime);
			if ((Object)(object)torpDoors[i] != (Object)null)
			{
				torpDoors[i].localRotation = Quaternion.Slerp(torpDoorBase[i], torpDoorOpen[i], Mathf.SmoothStep(0f, 1f, torpDoorT[i]));
			}
		}
		bool flag2 = !aircraft.gearDeployed && !((Unit)aircraft).disabled;
		mastT = Mathf.MoveTowards(mastT, ((flag2 || DeckDepth < 22f) && !((Unit)aircraft).disabled) ? 1f : 0f, deltaTime / 6f);
		if (masts != null)
		{
			for (int j = 0; j < masts.Length; j++)
			{
				if ((Object)(object)masts[j] != (Object)null)
				{
					masts[j].localPosition = Vector3.Lerp(mastBase[j], mastUp[j], Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(mastT * 1.5f - (float)j * 0.05f)));
				}
			}
		}
		float speed = Speed;
		rpm = Mathf.Lerp(rpm, 15f + Mathf.Abs(speed) * 7f + throttleCmd * 20f, deltaTime * 0.5f);
		spin += speed * 25f * deltaTime;
		if (screws != null)
		{
			for (int k = 0; k < screws.Length; k++)
			{
				if ((Object)(object)screws[k] != (Object)null)
				{
					screws[k].localRotation = screwBase[k] * Quaternion.AngleAxis((float)((k == 0) ? 1 : (-1)) * spin, Vector3.forward);
				}
			}
		}
		float num = steerCmd;
		float vertSpeed = VertSpeed;
		if (!Authority())
		{
			try
			{
				if (inputs == null)
				{
					inputs = aircraft.GetInputs();
				}
				if (inputs != null)
				{
					num = Mathf.Clamp(inputs.yaw + inputs.roll, -1f, 1f);
				}
			}
			catch
			{
			}
		}
		rudderAng = Mathf.MoveTowards(rudderAng, num * 25f, 15f * deltaTime);
		planeAng = Mathf.MoveTowards(planeAng, Mathf.Clamp((0f - vertSpeed) * 8f, -20f, 20f), 10f * deltaTime);
		if (rudders != null)
		{
			for (int l = 0; l < rudders.Length; l++)
			{
				if ((Object)(object)rudders[l] != (Object)null)
				{
					rudders[l].localRotation = rudderBase[l] * Quaternion.AngleAxis(0f - rudderAng, Vector3.up);
				}
			}
		}
		if (planes != null)
		{
			for (int m = 0; m < planes.Length; m++)
			{
				if ((Object)(object)planes[m] != (Object)null)
				{
					planes[m].localRotation = planeBase[m] * Quaternion.AngleAxis(planeAng, Vector3.right);
				}
			}
		}
		try
		{
			if (baseRcs < 0f && Time.time - startedAt > 2f)
			{
				baseRcs = ((Unit)aircraft).RCS;
			}
			if (baseRcs > 0f)
			{
				ref float rCS = ref ((Unit)aircraft).RCS;
				float num2;
				if (DeckDepth > 4f)
				{
					num2 = baseRcs * 0.0001f;
				}
				else
				{
					num2 = ((DeckDepth > -0.2f) ? (baseRcs * 0.25f) : baseRcs);
				}
				rCS = num2;
			}
		}
		catch
		{
		}
		if (Time.time > nextLog)
		{
			nextLog = Time.time + 10f;
			depthLog.Add(Mathf.Max(0f, DeckDepth));
			if (depthLog.Count > 90)
			{
				depthLog.RemoveAt(0);
			}
		}
		if (!Preview)
		{
			UpdateAudio(deltaTime);
			if (!IsLocalPlayer() || ((Unit)aircraft).disabled)
			{
				RestoreHud();
				return;
			}
			HandleGear();
			UpdateHud();
			LiveScreens.Drive(this);
			ProjectileCam.Drive(this);
			Buttons();
		}
	}

	private void UpdateView()
	{
		bool inCockpit = false;
		try
		{
			Camera main = Camera.main;
			int num;
			if ((Object)(object)main != (Object)null && (Object)(object)viewPoint != (Object)null)
			{
				Vector3 val = ((Component)main).transform.position - viewPoint.position;
				if (val.sqrMagnitude < 64f)
				{
					num = (IsLocalPlayer() ? 1 : 0);
					goto IL_0052;
				}
			}
			num = 0;
			goto IL_0052;
			IL_0052:
			inCockpit = (byte)num != 0;
		}
		catch
		{
		}
		InCockpit = inCockpit;
	}

	private void Buttons()
	{
		if ((Object)(object)btnLeft == (Object)null || (Object)(object)btnRight == (Object)null)
		{
			return;
		}
		if (!bInit)
		{
			bInit = true;
			bScaleL = btnLeft.localScale;
			bScaleR = btnRight.localScale;
		}
		bool flag = false;
		bool flag2 = false;
		if (InCockpit)
		{
			Camera main = Camera.main;
			if ((Object)(object)main != (Object)null)
			{
				Ray ray = (Ray)(Cursor.visible ? main.ScreenPointToRay(UnityInput.Current.mousePosition) : new Ray(((Component)main).transform.position, ((Component)main).transform.forward));
				flag = Hit(ray, btnLeft);
				flag2 = !flag && Hit(ray, btnRight);
				bool flag3 = false;
				try
				{
					flag3 = UnityInput.Current.GetMouseButtonDown(0);
				}
				catch
				{
				}
				if (flag3 & flag)
				{
					ProjectileCam.Cycle(-1);
				}
				if (flag3 & flag2)
				{
					ProjectileCam.Cycle(1);
				}
			}
		}
		btnLeft.localScale = bScaleL * (flag ? 1.3f : 1f);
		btnRight.localScale = bScaleR * (flag2 ? 1.3f : 1f);
	}

	private static bool Hit(Ray ray, Transform b)
	{
		Vector3 forward = b.forward;
		float num = Vector3.Dot(ray.direction, forward);
		if (Mathf.Abs(num) < 0.0001f)
		{
			return false;
		}
		float num2 = Vector3.Dot(b.position - ray.origin, forward) / num;
		if (num2 < 0f || num2 > 6f)
		{
			return false;
		}
		Vector3 val = ray.origin + ray.direction * num2 - b.position;
		float num3 = 0.032f * b.lossyScale.x * 1.8f;
		if (Mathf.Abs(Vector3.Dot(val, b.right)) < num3)
		{
			return Mathf.Abs(Vector3.Dot(val, b.up)) < num3;
		}
		return false;
	}

	private void UpdateHud()
	{
		if (Time.time < nextHud)
		{
			return;
		}
		nextHud = Time.time + 0.25f;
		bool flag = Plugin.ShouldHideFlightHud(this);
		if (flag == hudHidden)
		{
			return;
		}
		if (!flag)
		{
			RestoreHud();
			return;
		}
		Plugin.HideFlightHudElements();
		hudHidden = true;
	}

	private void RestoreHud()
	{
		if (!hudHidden)
		{
			return;
		}
		Plugin.RestoreFlightHudElements();
		hudHidden = false;
	}

	private void OnDisable()
	{
		RestoreHud();
	}

	public void DeliverCargoFraction(int delivered, int total)
	{
		try
		{
			float frac = Mathf.Clamp01((float)delivered / Mathf.Max(1f, (float)total));
			if (delivered >= total)
			{
				torpReserve = MaxTorpReserve;
				samReserve = MaxSamReserve;
				siloReserve = MaxSiloReserve;
			}
			else
			{
				torpReserve = Mathf.Min(MaxTorpReserve, torpReserve + Mathf.CeilToInt((float)(MaxTorpReserve - torpReserve) / Mathf.Max(1f, (float)(total - delivered + 1))));
				samReserve = Mathf.Min(MaxSamReserve, samReserve + Mathf.CeilToInt((float)(MaxSamReserve - samReserve) / Mathf.Max(1f, (float)(total - delivered + 1))));
				siloReserve = Mathf.Min(MaxSiloReserve, siloReserve + Mathf.CeilToInt((float)(MaxSiloReserve - siloReserve) / Mathf.Max(1f, (float)(total - delivered + 1))));
			}
			List<MountedMissile> empty = new List<MountedMissile>();
			foreach (MountedMissile m in Mounts)
			{
				if ((Object)(object)m != (Object)null && R.Get<bool>(m, "fired"))
				{
					empty.Add(m);
				}
			}
			int toRearm = (delivered >= total) ? empty.Count : Mathf.CeilToInt((float)empty.Count / Mathf.Max(1f, (float)(total - delivered + 1)));
			for (int i = 0; i < toRearm && i < empty.Count; i++)
			{
				try
				{
					Rearm(empty[i]);
					emptySince.Remove(empty[i]);
				}
				catch
				{
				}
			}
			Sound("hydraulic_stop_clunk", ((Component)this).transform.TransformPoint(new Vector3(0f, deckY, 32f)), 0.9f, 2f);
		}
		catch (Exception ex)
		{
			Plugin.WarnOnce("deliver cargo: " + ex.Message);
		}
	}

	private void HandleGear()
	{
		if (Plugin.GearPressed())
		{
			if (ResupplyLocked)
			{
				Plugin.Report("RESUPPLY IN PROGRESS - ABORT ON MAP TO DIVE", 3f);
				return;
			}
			bool flag = !aircraft.gearDeployed;
			try
			{
				aircraft.SetGear(flag);
			}
			catch (Exception ex)
			{
				Plugin.Warn("SetGear " + ex.Message);
			}
			Plugin.Report(flag ? $"DIVING - TORPEDOES & SLBM FREE - DEPTH {depth:F0} m ({Plugin.DepthUpKey.Value} up / {Plugin.DepthDownKey.Value} down)" : "SURFACING - ALL WEAPONS FREE", 3f);
		}
	}

	private void LateUpdate()
	{
		try
		{
			if (!((Object)(object)aircraft == (Object)null) && Authority())
			{
				if ((int)aircraft.gearState == 4)
				{
					aircraft.SetGear((LandingGear.GearState)2);
				}
				else if ((int)aircraft.gearState == 3)
				{
					aircraft.SetGear((LandingGear.GearState)1);
				}
			}
		}
		catch
		{
		}
	}

	public Vector3 ExitPoint(int i)
	{
		Vector3 val = (((Object)(object)crewExit != (Object)null) ? crewExit.position : ((Component)this).transform.TransformPoint(new Vector3(0f, sailTopY + 0.2f, -10f)));
		val += ((Component)this).transform.right * ((i % 2 == 0) ? (-1.2f) : 1.2f) + ((Component)this).transform.forward * (0.8f * (float)(i / 2));
		if (val.y < SeaY + 0.5f)
		{
			val.y = SeaY + 0.5f;
		}
		return val;
	}

	public float GetThrust()
	{
		if (!((Object)(object)rb != (Object)null))
		{
			return 0f;
		}
		return rb.mass * 0.2f;
	}

	public float GetMaxThrust()
	{
		if (!((Object)(object)rb != (Object)null))
		{
			return 1f;
		}
		return rb.mass * 0.25f;
	}

	public float GetRPM()
	{
		return rpm;
	}

	public float GetRPMRatio()
	{
		return Mathf.Clamp01(rpm / 160f);
	}

	public void SetInteriorSounds(bool interior)
	{
	}

	private void KeepEvents()
	{
		OnEngineDisable?.Invoke();
		OnEngineDamage?.Invoke();
	}
}
