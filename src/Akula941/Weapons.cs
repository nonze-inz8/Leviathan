using System;
using System.Collections.Generic;
using System.Linq;
using Mirage;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Akula941;

public static class Weapons
{
	public class MSpec
	{
		public string id;

		public string name;

		public string shortName;

		public string desc;

		public string donorInfo;

		public float L;

		public float D;

		public float blastMul = 1f;

		public float rangeMul = 1f;

		public float cost = 1f;

		public ProcMesh.Style style;

		public Color color;

		public Color accent = new Color(0.12f, 0.13f, 0.12f);

		public bool boost = true;

		public bool torpedo;

		public float boostAccel = 60f;

		public float boostTime = 3f;

		public float v0 = 40f;

		public float turnRate = 60f;

		public float turnDelay = 0.3f;

		public float cruise;

		public float termRange = 4000f;

		public float termTurn = 25f;

		public bool terminal;

		public bool guided;

		public bool natural;

		public bool cold;

		public float smoke;

		public float smokeSize = 2.5f;

		public float ejectTime = 1.1f;

		public float ejectSpeed = 16f;

		public float igniteAccel = 25f;

		public float accelRamp = 3.5f;

		public string launchClip;

		public string igniteClip;

		public string motorClip;

		public string flybyClip = "Munition_Flight";

		public bool cutDonorFx;

		public float rocketSpeed = 380f;

		public float rocketTurn = 14f;

		public float loftMul = 0.22f;

		public float loftMax = 2500f;

		public float rocketAccel;

		public float terrainClear;

		public float releaseAfter;

		public float motorVol = 0.9f;

		public float motorMaxD = 5000f;

		public float torpSpeed = 25f;

		public float torpRange = 15000f;

		public bool slbm;

		public bool nuclear;

		public int siloAmmo = 10;

		public MSpec()
		{
		}
	}

	public static readonly MSpec Cruise = new MSpec
	{
		id = "BR30",
		name = "BR-30 Barracuda cruise missile",
		shortName = "BR-30",
		donorInfo = "info_rocket_MLRS1",
		v0 = 28f,
		guided = true,
		rocketSpeed = 275f,
		rocketAccel = 45f,
		rocketTurn = 20f,
		loftMul = 0f,
		loftMax = 0f,
		terrainClear = 60f,
		cutDonorFx = true,
		smoke = 3f,
		smokeSize = 2.8f,
		rangeMul = 10f,
		blastMul = 9f,
		cost = 1.8f,
		launchClip = "cold_launch_vertical",
		igniteClip = "ignite_rocket_punch",
		motorClip = "CruiseMissileRunning|motor_cruise_jet",
		motorVol = 0.7f,
		desc = "Subsonic land-attack cruise missile, vertical launch from the deck silos, low-level terrain following.",
		L = 6.2f,
		D = 0.53f,
		style = ProcMesh.Style.Cruise,
		color = new Color(0.22f, 0.25f, 0.2f)
	};

	public static readonly MSpec AntiShip = new MSpec
	{
		id = "MR80",
		name = "MR-80 Marlin anti-ship missile",
		shortName = "MR-80",
		donorInfo = "info_AShM1",
		natural = true,
		v0 = 30f,
		boostAccel = 80f,
		boostTime = 3.5f,
		turnRate = 45f,
		turnDelay = 0.35f,
		cruise = 760f,
		releaseAfter = 4f,
		smoke = 10f,
		smokeSize = 4.5f,
		cold = true,
		ejectTime = 1.2f,
		ejectSpeed = 20f,
		igniteAccel = 45f,
		accelRamp = 2.5f,
		blastMul = 7f,
		rangeMul = 1.3f,
		cost = 2.6f,
		launchClip = "cold_launch_vertical",
		igniteClip = "ignite_rocket_punch",
		motorClip = "CruiseMissileRunning|motor_cruise_jet",
		desc = "Supersonic sea-skimming anti-ship missile, cold vertical launch, active radar homing.",
		L = 8f,
		D = 0.72f,
		style = ProcMesh.Style.Cruise,
		color = new Color(0.3f, 0.33f, 0.28f)
	};

	public static readonly MSpec Sam = new MSpec
	{
		id = "AB48",
		name = "AB-48 Albatross long-range SAM",
		shortName = "AB-48",
		donorInfo = "AAM4_info",
		natural = true,
		v0 = 35f,
		boostAccel = 70f,
		boostTime = 2.5f,
		turnRate = 70f,
		turnDelay = 0.6f,
		terminal = true,
		termRange = 60000f,
		termTurn = 28f,
		smoke = 4f,
		smokeSize = 3f,
		cold = true,
		ejectTime = 1f,
		ejectSpeed = 28f,
		igniteAccel = 90f,
		accelRamp = 0.8f,
		blastMul = 5f,
		rangeMul = 1.2f,
		cost = 1.9f,
		launchClip = "cold_launch_vertical",
		igniteClip = "ignite_rocket_punch",
		motorClip = "R9_Motor|motor_rocket_fast",
		desc = "Long-range surface-to-air missile, cold vertical launch, active radar terminal homing.",
		L = 7.4f,
		D = 0.52f,
		style = ProcMesh.Style.Sam,
		color = new Color(0.62f, 0.64f, 0.6f),
		accent = new Color(0.82f, 0.82f, 0.78f)
	};

	public static readonly MSpec Ballistic = new MSpec
	{
		id = "PD39",
		name = "PD-39 Poseidon ballistic missile",
		shortName = "PD-39",
		donorInfo = "info_rocket_MLRS1",
		v0 = 12f,
		guided = true,
		rocketSpeed = 1800f,
		rocketAccel = 70f,
		rocketTurn = 7f,
		loftMul = 0.45f,
		loftMax = 45000f,
		smoke = 10f,
		smokeSize = 5f,
		rangeMul = 12f,
		blastMul = 26f,
		cost = 4.5f,
		launchClip = "rocket_launch_heavy",
		igniteClip = "ignite_rocket_punch",
		motorClip = "motor_rocket_heavy",
		desc = "Heavy submarine-launched ballistic missile with a large conventional warhead.",
		L = 8.6f,
		D = 0.9f,
		style = ProcMesh.Style.Rocket,
		color = new Color(0.2f, 0.22f, 0.21f)
	};

	public static readonly MSpec SlbmConv = new MSpec
	{
		id = "BL94",
		name = "BL-94 Bulava-C MIRV SLBM",
		shortName = "BL-94",
		donorInfo = "info_rocket_MLRS1",
		boost = false,
		slbm = true,
		nuclear = false,
		siloAmmo = 10,
		rangeMul = 16f,
		blastMul = 18f,
		cost = 25f,
		desc = "Submarine-launched ballistic missile (submerged gas-generator cold launch). Separates in the upper atmosphere into 10 heavy conventional MIRV warheads + decoys. 1 target = primary hit + area sweep of closest enemies; 2-10 targets = 1 missile splits across all selected targets.",
		L = 11.4f,
		D = 1.65f,
		style = ProcMesh.Style.Slbm,
		color = new Color(0.20f, 0.23f, 0.21f),
		accent = new Color(0.42f, 0.44f, 0.46f)
	};

	public static readonly MSpec SlbmNuke = new MSpec
	{
		id = "BL94N",
		name = "BL-94N Bulava-N Nuclear MIRV SLBM",
		shortName = "BL-94N",
		donorInfo = "info_rocket_MLRS1",
		boost = false,
		slbm = true,
		nuclear = true,
		siloAmmo = 4,
		rangeMul = 18f,
		blastMul = 1f,
		cost = 65f,
		desc = "Nuclear submarine-launched ballistic missile (submerged gas-generator cold launch). Unlocks with faction nuclear escalation. Separates into 10 tactical nuclear MIRV warheads + decoys. Select 1 target for area strike or 2-10 targets for multi-target MIRV strike.",
		L = 11.4f,
		D = 1.65f,
		style = ProcMesh.Style.Slbm,
		color = new Color(0.16f, 0.17f, 0.19f),
		accent = new Color(0.88f, 0.74f, 0.12f)
	};

	public static readonly MSpec Hyper = new MSpec
	{
		id = "SF22",
		name = "SF-22 Swordfish hypersonic missile",
		shortName = "SF-22",
		donorInfo = "info_AShM1",
		natural = false,
		v0 = 35f,
		boostAccel = 140f,
		boostTime = 4.5f,
		accelRamp = 1.2f,
		guided = true,
		rocketSpeed = 1900f,
		rocketAccel = 135f,
		rocketTurn = 14f,
		loftMul = 0.14f,
		loftMax = 11000f,
		smoke = 8f,
		smokeSize = 3.5f,
		rangeMul = 1.6f,
		blastMul = 12f,
		cost = 5.5f,
		launchClip = "rocket_launch_heavy",
		igniteClip = "ignite_rocket_punch",
		motorClip = "motor_rocket_heavy",
		desc = "Hypersonic anti-ship missile: scramjet dash at Mach 5+, steep terminal dive. Very hard to intercept.",
		L = 7.8f,
		D = 0.62f,
		style = ProcMesh.Style.Sam,
		color = new Color(0.18f, 0.18f, 0.2f),
		accent = new Color(0.6f, 0.6f, 0.58f)
	};

	public static readonly MSpec Swarm = new MSpec
	{
		id = "PR6",
		name = "PR-6 Piranha loitering munition",
		shortName = "PR-6",
		donorInfo = "info_rocket_MLRS1",
		v0 = 30f,
		guided = true,
		rocketSpeed = 85f,
		rocketTurn = 30f,
		loftMul = 0.04f,
		loftMax = 350f,
		terrainClear = 90f,
		cutDonorFx = true,
		smoke = 0f,
		rangeMul = 1.5f,
		blastMul = 3.5f,
		cost = 0.08f,
		launchClip = "sam_launch_fast",
		motorClip = "lancet_motor_loop",
		flybyClip = "",
		motorVol = 0.35f,
		motorMaxD = 450f,
		desc = "Small loitering munition with a pusher prop, launched from a canister. Slow and cheap, hunts ground targets.",
		L = 1.8f,
		D = 0.18f,
		style = ProcMesh.Style.Shorad,
		color = new Color(0.3f, 0.33f, 0.24f)
	};

	public static readonly MSpec Needle = new MSpec
	{
		id = "GL9",
		name = "GL-9 Gull short-range SAM",
		shortName = "GL-9",
		donorInfo = "AAM2_info",
		natural = true,
		v0 = 60f,
		ejectTime = 0.15f,
		ejectSpeed = 55f,
		boostAccel = 150f,
		boostTime = 1.4f,
		accelRamp = 0.4f,
		turnRate = 120f,
		turnDelay = 0.15f,
		terminal = true,
		termRange = 12000f,
		termTurn = 60f,
		smoke = 1.6f,
		smokeSize = 1.2f,
		blastMul = 2.5f,
		rangeMul = 0.6f,
		cost = 0.15f,
		launchClip = "sam_launch_fast",
		igniteClip = "ignite_rocket_punch",
		motorClip = "R9_Motor|motor_rocket_fast",
		desc = "Infrared short-range SAM fired from the retractable launcher on the sail: self-defence against helicopters and patrol aircraft.",
		L = 1.9f,
		D = 0.12f,
		style = ProcMesh.Style.Shorad,
		color = new Color(0.5f, 0.52f, 0.48f)
	};

	public static readonly MSpec TorpFast = new MSpec
	{
		id = "MK53",
		name = "MK-53 Mako torpedo",
		shortName = "MK-53",
		donorInfo = "info_AShM1",
		boost = false,
		torpedo = true,
		torpSpeed = 36f,
		torpRange = 20000f,
		blastMul = 1.4f,
		cost = 0.9f,
		desc = "Fast 533 mm wire-guided torpedo. Runs 6 m under the surface at 70 kn, homes on ships.",
		L = 7.2f,
		D = 0.53f,
		style = ProcMesh.Style.Rocket,
		color = new Color(0.16f, 0.24f, 0.16f)
	};

	public static readonly MSpec TorpHeavy = new MSpec
	{
		id = "OC65",
		name = "OC-65 Orca heavy torpedo",
		shortName = "OC-65",
		donorInfo = "info_AShM1",
		boost = false,
		torpedo = true,
		torpSpeed = 29f,
		torpRange = 40000f,
		blastMul = 2.2f,
		cost = 1.6f,
		desc = "Heavy 650 mm long-range anti-ship torpedo with a very large warhead. 56 kn, long reach.",
		L = 9.2f,
		D = 0.65f,
		style = ProcMesh.Style.Rocket,
		color = new Color(0.18f, 0.18f, 0.2f)
	};

	public static readonly MSpec Sledge = new MSpec
	{
		id = "AK100",
		name = "AK-100 Sledge heavy anti-ship missile",
		shortName = "AK-100",
		donorInfo = "info_AShM1",
		natural = true,
		boostAccel = 90f,
		boostTime = 4f,
		accelRamp = 2f,
		v0 = 30f,
		blastMul = 11f,
		rangeMul = 3.2f,
		cost = 4.2f,
		smoke = 8f,
		smokeSize = 4f,
		launchClip = "launch_ak100",
		igniteClip = "ignite_rocket_punch",
		motorClip = "CruiseMissileRunning|motor_cruise_jet",
		desc = "Heavy supersonic sea-skimming anti-ship missile. Normal missile guidance, flies to the target on its own seeker; a single hit cripples a frigate.",
		L = 9.6f,
		D = 0.86f,
		style = ProcMesh.Style.Cruise,
		color = new Color(0.28f, 0.31f, 0.26f),
		accent = new Color(0.1f, 0.11f, 0.1f)
	};

	public static readonly MSpec Verdict = new MSpec
	{
		id = "VT40",
		name = "VT-40 Verdict long-range SAM",
		shortName = "VT-40",
		donorInfo = "AAM4_info",
		natural = true,
		boostAccel = 90f,
		boostTime = 3f,
		accelRamp = 1.5f,
		v0 = 35f,
		blastMul = 6f,
		rangeMul = 2.1f,
		cost = 2.9f,
		smoke = 3f,
		smokeSize = 2.6f,
		launchClip = "launch_vt40",
		igniteClip = "ignite_rocket_punch",
		motorClip = "R9_Motor|motor_rocket_fast",
		desc = "Very long-range vertical-launch surface-to-air missile. Flies like a standard missile: boost, mid-course, active radar terminal homing.",
		L = 7.6f,
		D = 0.5f,
		style = ProcMesh.Style.Sam,
		color = new Color(0.6f, 0.62f, 0.58f),
		accent = new Color(0.8f, 0.8f, 0.76f)
	};

	public static readonly MSpec Kestrel = new MSpec
	{
		id = "KS15",
		name = "KS-15 Kestrel medium SAM",
		shortName = "KS-15",
		donorInfo = "AAM4_info",
		natural = true,
		ejectTime = 0.25f,
		ejectSpeed = 42f,
		boostAccel = 110f,
		boostTime = 2f,
		accelRamp = 0.6f,
		v0 = 30f,
		blastMul = 3.5f,
		rangeMul = 0.42f,
		cost = 0.75f,
		smoke = 2f,
		smokeSize = 2f,
		launchClip = "launch_ks15",
		igniteClip = "ignite_rocket_punch",
		motorClip = "R9_Motor|motor_rocket_fast",
		desc = "Medium-range SAM for the sail launcher and the deck silos. Cheap, fast, normal homing flight - the workhorse against helicopters and strike aircraft.",
		L = 5.4f,
		D = 0.4f,
		style = ProcMesh.Style.Sam,
		color = new Color(0.66f, 0.68f, 0.64f),
		accent = new Color(0.85f, 0.85f, 0.8f)
	};

	public static readonly MSpec Shkval = new MSpec
	{
		id = "SK70",
		name = "SK-70 Shkval supercavitating torpedo",
		shortName = "SK-70",
		donorInfo = "info_AShM1",
		boost = false,
		torpedo = true,
		torpSpeed = 55f,
		torpRange = 14000f,
		launchClip = "launch_sk70",
		blastMul = 2f,
		cost = 1.5f,
		desc = "Supercavitating rocket torpedo: over 100 kn in a straight dash. Short reach, devastating in a knife fight.",
		L = 8.2f,
		D = 0.53f,
		style = ProcMesh.Style.Rocket,
		color = new Color(0.35f, 0.36f, 0.34f)
	};

	public static readonly MSpec Lancet = new MSpec
	{
		id = "LK20",
		name = "LK-20 Lancet loitering munition",
		shortName = "LK-20",
		donorInfo = "info_rocket_MLRS1",
		v0 = 30f,
		guided = true,
		rocketSpeed = 72f,
		rocketTurn = 34f,
		loftMul = 0.05f,
		loftMax = 400f,
		terrainClear = 80f,
		cutDonorFx = true,
		smoke = 0f,
		rangeMul = 1.2f,
		blastMul = 2.2f,
		cost = 0.05f,
		launchClip = "launch_lk20",
		motorClip = "lancet_motor_loop",
		flybyClip = "",
		motorVol = 0.3f,
		motorMaxD = 400f,
		desc = "Cheap canister-launched loitering munition with a pusher prop. Slow, quiet, hunts ground vehicles and parked aircraft.",
		L = 1.5f,
		D = 0.16f,
		style = ProcMesh.Style.Shorad,
		color = new Color(0.32f, 0.34f, 0.26f)
	};

	public static readonly List<WeaponMount> SiloMounts = new List<WeaponMount>();

	public static readonly List<WeaponMount> TubeMounts = new List<WeaponMount>();

	public static readonly List<WeaponMount> MastMounts = new List<WeaponMount>();

	public static readonly Dictionary<string, WeaponInfo> Infos = new Dictionary<string, WeaponInfo>();

	public const float SiloPitch = 4.0776f;

	private static Encyclopedia enc;

	private static Transform holder;

	private static Dictionary<string, WeaponInfo> allInfos;

	private static GameObject railDonor;

	public const float SiloX = 2.49f;

	public static readonly Vector3[] TubePos = new Vector3[8]
	{
		new Vector3(4.900f, -1.250f, 103.40f),
		new Vector3(-4.900f, -1.250f, 103.40f),
		new Vector3(4.900f, -3.550f, 103.25f),
		new Vector3(-4.900f, -3.550f, 103.25f),
		new Vector3(6.700f, -1.250f, 101.25f),
		new Vector3(-6.700f, -1.250f, 101.25f),
		new Vector3(6.700f, -3.550f, 101.18f),
		new Vector3(-6.700f, -3.550f, 101.18f)
	};

	public static void BuildAll(Encyclopedia e, Transform h)
	{
		enc = e;
		holder = h;
		MSpec[] array = new MSpec[9] { Cruise, AntiShip, Hyper, Ballistic, SlbmConv, SlbmNuke, Swarm, Sledge, Lancet };
		foreach (MSpec mSpec in array)
		{
			try
			{
				WeaponInfo info = MakeMissile(mSpec);
				SiloMounts.Add(SiloMount(mSpec, info));
			}
			catch (Exception ex)
			{
				Plugin.Warn("munition " + mSpec.id + ": " + ex.Message);
			}
		}
		array = new MSpec[4] { Needle, Sam, Verdict, Kestrel };
		foreach (MSpec mSpec in array)
		{
			try
			{
				WeaponInfo info2 = MakeMissile(mSpec);
				MastMounts.Add(MastMount(mSpec, info2));
			}
			catch (Exception ex2)
			{
				Plugin.Warn("sam " + ex2.Message);
			}
		}
		array = new MSpec[3] { TorpFast, TorpHeavy, Shkval };
		foreach (MSpec mSpec2 in array)
		{
			try
			{
				WeaponInfo info3 = MakeMissile(mSpec2);
				TubeMounts.Add(TubeMount(mSpec2, info3));
			}
			catch (Exception ex3)
			{
				Plugin.Warn("torpedo " + mSpec2.id + ": " + ex3.Message);
			}
		}
	}

	public static WeaponInfo FindInfo(string name)
	{
		if (allInfos == null)
		{
			allInfos = new Dictionary<string, WeaponInfo>();
			WeaponInfo[] array = Resources.FindObjectsOfTypeAll<WeaponInfo>();
			foreach (WeaponInfo val in array)
			{
				if ((Object)(object)val != (Object)null && !allInfos.ContainsKey(((Object)val).name))
				{
					allInfos[((Object)val).name] = val;
				}
			}
		}
		allInfos.TryGetValue(name, out var value);
		if ((Object)(object)value == (Object)null)
		{
			Plugin.Warn("weapon info not found: " + name);
		}
		return value;
	}

	private static WeaponMount DonorMount(string key)
	{
		if (Encyclopedia.WeaponLookup != null && Encyclopedia.WeaponLookup.TryGetValue(key, out var value))
		{
			return value;
		}
		return Resources.FindObjectsOfTypeAll<WeaponMount>().FirstOrDefault((WeaponMount w) => (Object)(object)w != (Object)null && (w.jsonKey == key || ((Object)w).name == key || ((Object)(object)w.prefab != (Object)null && ((Object)w.prefab).name == key)));
	}

	public static void Register(UnitDefinition d)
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

	private static void Register(WeaponMount m)
	{
		if (enc.weaponMounts == null)
		{
			enc.weaponMounts = new List<WeaponMount>();
		}
		enc.weaponMounts.Add(m);
		if (Encyclopedia.WeaponLookup == null)
		{
			Encyclopedia.WeaponLookup = new Dictionary<string, WeaponMount>();
		}
		Encyclopedia.WeaponLookup[m.jsonKey] = m;
		if (enc.IndexLookup == null)
		{
			enc.IndexLookup = new List<INetworkDefinition>();
		}
		((INetworkDefinition)m).LookupIndex = enc.IndexLookup.Count;
		enc.IndexLookup.Add((INetworkDefinition)(object)m);
	}

	private static void HideRenderers(GameObject go)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val in componentsInChildren)
		{
			if (val is MeshRenderer || val is SkinnedMeshRenderer)
			{
				val.enabled = false;
			}
		}
		LODGroup[] componentsInChildren2 = go.GetComponentsInChildren<LODGroup>(true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			Object.DestroyImmediate((Object)(object)componentsInChildren2[i]);
		}
	}

	private static WeaponInfo MakeMissile(MSpec s)
	{
		if (Infos.TryGetValue(s.id, out var cachedInfo) && (Object)(object)cachedInfo != (Object)null)
		{
			return cachedInfo;
		}
		WeaponInfo val = FindInfo(s.donorInfo);
		if ((Object)(object)val == (Object)null || (Object)(object)val.weaponPrefab == (Object)null)
		{
			throw new Exception("missile donor " + s.donorInfo + " missing");
		}
		GameObject val2 = Object.Instantiate<GameObject>(val.weaponPrefab, holder);
		((Object)val2).name = "LV_" + s.id;
		HideRenderers(val2);
		Mesh sharedMesh = ProcMesh.Build("LV_" + s.id + "_mesh", ProcMesh.MakeShape(s.L, s.D, s.style));
		Material[] sharedMaterials = s.slbm
			? new Material[3]
			{
				ProcMesh.PaintTextured(ProcMesh.SlbmTexture(s.nuclear), 0.30f, 0.15f),
				ProcMesh.Paint(s.accent, 0.45f),
				ProcMesh.Paint(new Color(0.06f, 0.06f, 0.07f), 0.2f)
			}
			: new Material[3]
			{
				ProcMesh.Paint(s.color),
				ProcMesh.Paint(s.accent, 0.5f),
				ProcMesh.Paint(new Color(0.07f, 0.07f, 0.07f), 0.2f)
			};
		GameObject val3 = new GameObject("ak_body")
		{
			layer = val2.layer
		};
		val3.transform.SetParent(val2.transform, false);
		val3.AddComponent<MeshFilter>().sharedMesh = sharedMesh;
		((Renderer)val3.AddComponent<MeshRenderer>()).sharedMaterials = sharedMaterials;
		if (s.slbm)
		{
			GameObject rvPrefab = MakeMirvWarhead(s);
			// Clone real vanilla rocket exhaust (Tusko-B or heavy ballistic/AShM donor) onto tail, disabled until ignition!
			AttachVanillaExhaust(val2, s.L * 0.5f, 1.35f);
			SlbmMissile slbm = val2.AddComponent<SlbmMissile>();
			slbm.isNuclear = s.nuclear;
			slbm.warheadPrefab = rvPrefab;
			slbm.tailOffset = s.L * 0.5f;
			slbm.missileLen = s.L;
			slbm.missileDiam = s.D;
		}
		else if (s.torpedo)
		{
			Torpedo torpedo = val2.AddComponent<Torpedo>();
			torpedo.speed = s.torpSpeed;
			torpedo.range = s.torpRange;
			torpedo.tail = s.L * 0.5f;
			if (!string.IsNullOrEmpty(s.launchClip))
			{
				torpedo.soundClip = s.launchClip;
			}
		}
		else if (s.boost)
		{
			AtlasBooster atlasBooster = val2.AddComponent<AtlasBooster>();
			atlasBooster.accel = s.boostAccel;
			atlasBooster.burn = s.boostTime;
			atlasBooster.v0 = s.v0;
			atlasBooster.turnRate = s.turnRate;
			atlasBooster.turnDelay = s.turnDelay;
			atlasBooster.cruiseSpeed = s.cruise;
			atlasBooster.terminalAssist = s.terminal;
			atlasBooster.terminalRange = s.termRange;
			atlasBooster.terminalTurn = s.termTurn;
			atlasBooster.launchSound = true;
			atlasBooster.guidedRocket = s.guided;
			atlasBooster.smokeTime = s.smoke;
			atlasBooster.smokeSize = s.smokeSize;
			atlasBooster.tailOffset = s.L * 0.5f;
			atlasBooster.coldLaunch = s.cold;
			atlasBooster.ejectTime = s.ejectTime;
			atlasBooster.ejectSpeed = s.ejectSpeed;
			atlasBooster.igniteAccel = s.igniteAccel;
			atlasBooster.accelRamp = s.accelRamp;
			atlasBooster.launchClip = s.launchClip;
			atlasBooster.igniteClip = s.igniteClip;
			atlasBooster.motorClip = s.motorClip;
			atlasBooster.flybyClip = s.flybyClip;
			atlasBooster.rocketSpeed = s.rocketSpeed;
			atlasBooster.rocketTurn = s.rocketTurn;
			atlasBooster.loftMul = s.loftMul;
			atlasBooster.loftMax = s.loftMax;
			atlasBooster.rocketAccel = s.rocketAccel;
			atlasBooster.terrainClear = s.terrainClear;
			atlasBooster.releaseAfter = s.releaseAfter;
			atlasBooster.motorVol = s.motorVol;
			atlasBooster.motorMaxD = s.motorMaxD;
			atlasBooster.cutDonorFx = s.cutDonorFx;
			atlasBooster.natural = s.natural && Plugin.NaturalFlight.Value;
		}
		CapsuleCollider component = val2.GetComponent<CapsuleCollider>();
		if ((Object)(object)component != (Object)null)
		{
			component.direction = 2;
			component.radius = Mathf.Max(0.08f, s.D * 0.5f);
			component.height = s.L;
			component.center = Vector3.zero;
		}
		WeaponInfo val4 = Object.Instantiate<WeaponInfo>(val);
		((Object)val4).name = "LV_" + s.id + "_info";
		val4.weaponName = s.name;
		val4.shortName = s.shortName;
		val4.description = s.desc;
		val4.weaponPrefab = val2;
		val4.costPerRound = s.cost;
		if (s.slbm)
		{
			val4.nuclear = s.nuclear;
			val4.strategic = false;
			val4.overHorizon = true;
			val4.fireInterval = 1.2f;
		}
		Sprite val5 = Plugin.ResSprite("w_" + s.id);
		if ((Object)(object)val5 != (Object)null)
		{
			val4.weaponIcon = val5;
		}
		TargetRequirements targetRequirements = val4.targetRequirements;
		targetRequirements.maxRange *= (s.torpedo ? (s.torpRange / Mathf.Max(1f, targetRequirements.maxRange)) : s.rangeMul);
		val4.targetRequirements = targetRequirements;
		Missile component2 = val2.GetComponent<Missile>();
		if ((Object)(object)component2 != (Object)null)
		{
			R.Set(component2, "info", val4);
			float num = s.blastMul * (s.torpedo ? Plugin.TorpedoPower.Value : 1f);
			if (num != 1f)
			{
				R.Mul(component2, "blastYield", num);
				try
				{
					R.Mul(component2, "pierceDamage", Mathf.Sqrt(num) * 1.5f);
				}
				catch
				{
				}
			}
			UnitDefinition val6 = Object.Instantiate<UnitDefinition>(((Unit)component2).definition);
			((Object)val6).name = "LV_" + s.id;
			val6.jsonKey = "LV_" + s.id;
			val6.unitName = s.name;
			val6.description = s.desc;
			val6.unitPrefab = val2;
			val6.value = s.cost;
			((Unit)component2).definition = val6;
			MissileDefinition val7 = (MissileDefinition)(object)((val6 is MissileDefinition) ? val6 : null);
			if (val7 != null)
			{
				if (enc.missiles == null)
				{
					enc.missiles = new List<MissileDefinition>();
				}
				enc.missiles.Add(val7);
			}
			Register(val6);
			NetworkIdentity component3 = val2.GetComponent<NetworkIdentity>();
			if ((Object)(object)component3 != (Object)null)
			{
				component3.PrefabHash = Fnv.Hash("Leviathan/" + val6.jsonKey, Plugin.Hashes);
			}
		}
		Infos[s.id] = val4;
		Plugin.Log.LogInfo((object)$"munition {s.id}: '{s.name}' R {val4.targetRequirements.minRange:F0}-{val4.targetRequirements.maxRange:F0} m nuclear={val4.nuclear}");
		return val4;
	}

	private static void AttachVanillaExhaust(GameObject targetPrefab, float tailOffset, float scale)
	{
		try
		{
			// Find Tusko-B (or best heavy ballistic/rocket donor) to clone its real rocket flame & Datum-safe TrailEmitter
			WeaponInfo bestInfo = null;
			WeaponInfo[] all = Resources.FindObjectsOfTypeAll<WeaponInfo>();
			string[] prefs = new string[5] { "tusko", "ballistic", "ashm", "aam4", "mlrs" };
			foreach (string key in prefs)
			{
				foreach (WeaponInfo wi in all)
				{
					if ((Object)(object)wi == (Object)null || (Object)(object)wi.weaponPrefab == (Object)null)
					{
						continue;
					}
					string n = (((Object)wi).name + " " + wi.weaponName).ToLowerInvariant();
					if (n.Contains(key) && (Object)(object)wi.weaponPrefab.GetComponent<Missile>() != (Object)null)
					{
						bestInfo = wi;
						break;
					}
				}
				if ((Object)(object)bestInfo != (Object)null)
				{
					break;
				}
			}
			if ((Object)(object)bestInfo == (Object)null)
			{
				Plugin.Warn("[SLBM] no vanilla exhaust donor found");
				return;
			}
			GameObject donorGo = bestInfo.weaponPrefab;
			GameObject fxRoot = new GameObject("SLBM_vanilla_fx")
			{
				layer = targetPrefab.layer
			};
			fxRoot.transform.SetParent(targetPrefab.transform, false);
			fxRoot.transform.localPosition = new Vector3(0f, 0f, -tailOffset);
			fxRoot.transform.localRotation = Quaternion.identity;
			fxRoot.transform.localScale = Vector3.one * scale;

			int copiedPs = 0;
			int copiedTr = 0;
			// Copy ParticleSystems (flame / exhaust plumes) from donor
			ParticleSystem[] donorPs = donorGo.GetComponentsInChildren<ParticleSystem>(true);
			foreach (ParticleSystem ps in donorPs)
			{
				if ((Object)(object)ps == (Object)null)
				{
					continue;
				}
				// Skip explosion/destruct systems
				string pn = ((Object)ps).name.ToLowerInvariant();
				if (pn.Contains("explo") || pn.Contains("destr") || pn.Contains("splash") || pn.Contains("hit"))
				{
					continue;
				}
				GameObject clone = Object.Instantiate<GameObject>(((Component)ps).gameObject, fxRoot.transform, false);
				((Object)clone).name = "SLBM_fx_" + ((Object)ps).name;
				clone.transform.localPosition = Vector3.zero;
				// Strip any nested TrailEmitters on the cloned child to avoid duplicates (handled below)
				foreach (TrailEmitter te in clone.GetComponentsInChildren<TrailEmitter>(true))
				{
					te.StopTrail();
					te.enabled = false;
				}
				foreach (ParticleSystem cps in clone.GetComponentsInChildren<ParticleSystem>(true))
				{
					ParticleSystem.MainModule mm = cps.main;
					mm.playOnAwake = false;
					cps.Stop(true, (ParticleSystemStopBehavior)0);
				}
				copiedPs++;
			}

			// Copy TrailEmitters (real volumetric Datum-origin smoke trail!)
			TrailEmitter[] donorTe = donorGo.GetComponentsInChildren<TrailEmitter>(true);
			foreach (TrailEmitter te in donorTe)
			{
				if ((Object)(object)te == (Object)null)
				{
					continue;
				}
				GameObject clone = Object.Instantiate<GameObject>(((Component)te).gameObject, fxRoot.transform, false);
				((Object)clone).name = "SLBM_te_" + ((Object)te).name;
				clone.transform.localPosition = Vector3.zero;
				foreach (TrailEmitter cte in clone.GetComponentsInChildren<TrailEmitter>(true))
				{
					cte.StopTrail();
					cte.enabled = false;
				}
				copiedTr++;
			}

			// Keep entire vanilla exhaust container OFF until main stage ignites after water breach!
			fxRoot.SetActive(false);
			Plugin.Log.LogInfo((object)$"[SLBM] cloned vanilla exhaust from '{bestInfo.weaponName}' ({copiedPs} PS, {copiedTr} TrailEmitters)");
		}
		catch (Exception ex)
		{
			Plugin.Warn("[SLBM] attach vanilla exhaust: " + ex.Message);
		}
	}

	private static Missile FindNuclearDonor()
	{
		Missile best = null;
		float bestYield = float.MaxValue;
		try
		{
			WeaponInfo[] all = Resources.FindObjectsOfTypeAll<WeaponInfo>();
			foreach (WeaponInfo wi in all)
			{
				if ((Object)(object)wi == (Object)null || !wi.nuclear || (Object)(object)wi.weaponPrefab == (Object)null)
				{
					continue;
				}
				Missile m = wi.weaponPrefab.GetComponent<Missile>();
				if ((Object)(object)m == (Object)null)
				{
					continue;
				}
				float y = R.Get<float>(m, "blastYield");
				if (y > 200f && y < bestYield)
				{
					bestYield = y;
					best = m;
				}
			}
			if ((Object)(object)best != (Object)null)
			{
				Plugin.Log.LogInfo((object)$"[SLBM] nuclear warhead donor: '{((Object)best).name}' yield={bestYield:F0}");
			}
		}
		catch (Exception ex)
		{
			Plugin.Warn("nuclear donor search: " + ex.Message);
		}
		return best;
	}

	private static GameObject MakeMirvWarhead(MSpec s)
	{
		string rvId = s.id + "_RV";
		WeaponInfo baseDonor = FindInfo(s.donorInfo);
		if ((Object)(object)baseDonor == (Object)null || (Object)(object)baseDonor.weaponPrefab == (Object)null)
		{
			throw new Exception("MIRV donor " + s.donorInfo + " missing");
		}
		GameObject rvGo = Object.Instantiate<GameObject>(baseDonor.weaponPrefab, holder);
		((Object)rvGo).name = "LV_" + rvId;
		HideRenderers(rvGo);

		float rvL = 2.15f;
		float rvD = 0.56f;
		Mesh rvMesh = ProcMesh.Build("LV_" + rvId + "_mesh", ProcMesh.MakeShape(rvL, rvD, ProcMesh.Style.MirvRv));
		Material[] rvMats = new Material[3]
		{
			ProcMesh.PaintTextured(ProcMesh.MirvTexture(s.nuclear), 0.32f, 0.25f),
			ProcMesh.Paint(s.nuclear ? new Color(0.92f, 0.76f, 0.12f) : new Color(0.84f, 0.36f, 0.12f), 0.35f),
			ProcMesh.Paint(new Color(0.06f, 0.06f, 0.07f), 0.2f)
		};
		GameObject body = new GameObject("rv_body")
		{
			layer = rvGo.layer
		};
		body.transform.SetParent(rvGo.transform, false);
		body.AddComponent<MeshFilter>().sharedMesh = rvMesh;
		((Renderer)body.AddComponent<MeshRenderer>()).sharedMaterials = rvMats;

		MirvWarhead rv = rvGo.AddComponent<MirvWarhead>();
		rv.isNuclear = s.nuclear;
		rv.reentrySpeed = s.nuclear ? 1480f : 1380f;

		CapsuleCollider cc = rvGo.GetComponent<CapsuleCollider>();
		if ((Object)(object)cc != (Object)null)
		{
			cc.direction = 2;
			cc.radius = rvD * 0.5f;
			cc.height = rvL;
			cc.center = Vector3.zero;
		}

		WeaponInfo rvInfo = Object.Instantiate<WeaponInfo>(baseDonor);
		((Object)rvInfo).name = "LV_" + rvId + "_info";
		rvInfo.weaponName = s.nuclear ? "BL-94N Nuclear MIRV Warhead" : "BL-94 MIRV Warhead";
		rvInfo.shortName = s.nuclear ? "RV-94N" : "RV-94";
		rvInfo.weaponPrefab = rvGo;
		rvInfo.nuclear = s.nuclear;
		rvInfo.costPerRound = 0f;

		Missile ms = rvGo.GetComponent<Missile>();
		if ((Object)(object)ms != (Object)null)
		{
			R.Set(ms, "info", rvInfo);
			if (s.nuclear)
			{
				Missile nukeDonor = FindNuclearDonor();
				if ((Object)(object)nukeDonor != (Object)null)
				{
					object donorWh = R.Get<object>(nukeDonor, "warhead");
					if (donorWh != null)
					{
						// Shallow-clone the vanilla nuclear Warhead class instance so each RV has its own detonated=false state
						Missile.Warhead newWh = new Missile.Warhead();
						string[] whFields = new string[6] { "airEffect", "armorEffect", "terrainEffect", "waterSurfaceEffect", "underwaterEffect", "fizzleEffect" };
						foreach (string fn in whFields)
						{
							R.Set(newWh, fn, R.Get<GameObject>(donorWh, fn));
						}
						R.Set(ms, "warhead", newWh);
					}
					float dy = R.Get<float>(nukeDonor, "blastYield");
					float clampedYield = Mathf.Clamp(dy, 1500f, 20000f);
					R.Set(ms, "blastYield", clampedYield);
					Plugin.Log.LogInfo((object)$"[SLBM] LV_{rvId} nuclear yield set to {clampedYield:F0} (donor {dy:F0})");
				}
				else
				{
					R.Set(ms, "blastYield", 2500f);
				}
			}
			else
			{
				R.Mul(ms, "blastYield", s.blastMul);
				try
				{
					R.Mul(ms, "pierceDamage", Mathf.Sqrt(s.blastMul) * 1.5f);
				}
				catch
				{
				}
			}

			UnitDefinition def = Object.Instantiate<UnitDefinition>(((Unit)ms).definition);
			((Object)def).name = "LV_" + rvId;
			def.jsonKey = "LV_" + rvId;
			def.unitName = rvInfo.weaponName;
			def.unitPrefab = rvGo;
			((Unit)ms).definition = def;
			MissileDefinition mdef = (MissileDefinition)(object)((def is MissileDefinition) ? def : null);
			if (mdef != null)
			{
				if (enc.missiles == null)
				{
					enc.missiles = new List<MissileDefinition>();
				}
				enc.missiles.Add(mdef);
			}
			Register(def);
			NetworkIdentity ni = rvGo.GetComponent<NetworkIdentity>();
			if ((Object)(object)ni != (Object)null)
			{
				ni.PrefabHash = Fnv.Hash("Leviathan/" + def.jsonKey, Plugin.Hashes);
			}
		}
		return rvGo;
	}

	private static GameObject RailDonor()
	{
		if ((Object)(object)railDonor != (Object)null)
		{
			return railDonor;
		}
		WeaponMount val = DonorMount("Rocket2_4Pod");
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			GameObject prefab = val.prefab;
			obj = ((prefab != null) ? prefab.GetComponentInChildren<MountedMissile>(true) : null);
		}
		MountedMissile val2 = (MountedMissile)obj;
		if ((Object)(object)val2 == (Object)null)
		{
			WeaponMount val3 = DonorMount("AAM2_single");
			object obj2;
			if (val3 == null)
			{
				obj2 = null;
			}
			else
			{
				GameObject prefab2 = val3.prefab;
				obj2 = ((prefab2 != null) ? prefab2.GetComponentInChildren<MountedMissile>(true) : null);
			}
			val2 = (MountedMissile)obj2;
		}
		if ((Object)(object)val2 == (Object)null)
		{
			throw new Exception("no MountedMissile donor");
		}
		railDonor = ((Component)val2).gameObject;
		return railDonor;
	}

	private static MountedMissile Round(Transform parent, string name, WeaponInfo info, Vector3 pos, Quaternion rot)
	{
		GameObject val = Object.Instantiate<GameObject>(RailDonor(), parent, false);
		((Object)val).name = name;
		val.transform.localPosition = pos;
		val.transform.localRotation = rot;
		val.transform.localScale = Vector3.one;
		HideRenderers(val);
		Collider[] componentsInChildren = val.GetComponentsInChildren<Collider>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Object.DestroyImmediate((Object)(object)componentsInChildren[i]);
		}
		MountedMissile component = val.GetComponent<MountedMissile>();
		((Weapon)component).info = info;
		return component;
	}

	private static WeaponMount SiloMount(MSpec s, WeaponInfo info)
	{
		GameObject val = new GameObject("LV_silos_" + s.id);
		val.transform.SetParent(holder, false);
		int count = Mathf.Clamp(s.siloAmmo, 1, 10);
		for (int i = 0; i < count; i++)
		{
			Round(val.transform, "aksilo_" + i, info, new Vector3(((i % 2 == 0) ? (-1f) : 1f) * 2.49f, 0f - (s.L * 0.5f + 0.6f), (float)(-(i / 2)) * 4.0776f), Quaternion.Euler(-90f, 0f, 0f));
		}
		return NewMount("LV_silo" + count + "_" + s.id, s.name, val, info, count, 6000f, 4f);
	}

	private static WeaponMount MastMount(MSpec s, WeaponInfo info)
	{
		GameObject val = new GameObject("LV_mast_" + s.id);
		val.transform.SetParent(holder, false);
		for (int i = 0; i < 6; i++)
		{
			Round(val.transform, "akmast_" + i, info, new Vector3((float)(i % 3 - 1) * 0.35f, 0.3f + (float)(i / 3) * 0.35f, 0f), Quaternion.Euler(-60f, 0f, 0f));
		}
		return NewMount("LV_mast6_" + s.id, s.name, val, info, 6, 900f, 1f);
	}

	private static WeaponMount TubeMount(MSpec s, WeaponInfo info)
	{
		GameObject val = new GameObject("LV_tubes_" + s.id);
		val.transform.SetParent(holder, false);
		for (int i = 0; i < TubePos.Length; i++)
		{
			Round(val.transform, "aktube_" + i, info, TubePos[i], Quaternion.identity);
		}
		return NewMount("LV_tubes8_" + s.id, s.name, val, info, TubePos.Length, 3000f, 2f);
	}

	private static WeaponMount NewMount(string key, string mountName, GameObject prefab, WeaponInfo info, int ammo, float emptyMass, float cost)
	{
		WeaponMount val = ScriptableObject.CreateInstance<WeaponMount>();
		((Object)val).name = key;
		val.jsonKey = key;
		val.prefab = prefab;
		val.info = info;
		val.mountName = "[LEVIATHAN] " + mountName;
		val.ammo = ammo;
		val.turret = false;
		val.GearSafety = false;
		val.GroundSafety = false;
		val.emptyMass = emptyMass;
		val.mass = emptyMass + (((Object)(object)info != (Object)null) ? (info.massPerRound * (float)ammo) : 0f);
		val.drag = 0f;
		val.emptyDrag = 0f;
		val.RCS = 0f;
		val.emptyRCS = 0f;
		val.emptyCost = cost;
		val.colorable = false;
		val.dontAutomaticallyAddToEncyclopedia = true;
		Register(val);
		Plugin.Log.LogInfo((object)$"mount {key}: '{mountName}' ammo {ammo}");
		return val;
	}

	static Weapons()
	{
	}
}
