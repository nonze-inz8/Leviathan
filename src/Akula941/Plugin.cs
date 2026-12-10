using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using NuclearOption.Networking;
using NuclearOption.SavedMission;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Akula941;

[BepInPlugin("ddsd.leviathan", "Leviathan submarine", "1.6.9")]
public class Plugin : BaseUnityPlugin
{
	public const string GUID = "ddsd.leviathan";

	public const string VERSION = "1.6.9";

	public static ManualLogSource Log;

	public static Pack pack;

	public static AudioClip ShipEngineClip;

	public static AudioClip ShipWaterClip;

	public static readonly HashSet<int> Hashes = new HashSet<int>();

	public static ConfigEntry<KeyCode> DepthUpKey;

	public static ConfigEntry<KeyCode> DepthDownKey;

	public static ConfigEntry<KeyCode> GearKeyFallback;

	public static ConfigEntry<KeyCode> TurnLeftKey;

	public static ConfigEntry<KeyCode> TurnRightKey;

	public static ConfigEntry<bool> HideHudInCockpit;

	public static ConfigEntry<bool> HideFlightHud;

	public static ConfigEntry<bool> PitchControlsDepth;

	public static ConfigEntry<float> DepthRate;

	public static ConfigEntry<float> SpeedScale;

	public static ConfigEntry<float> TorpedoPower;

	public static ConfigEntry<bool> NaturalFlight;

	private static readonly HashSet<string> warned = new HashSet<string>();

	private static bool built;

	private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

	private static MethodInfo detMi;

	private static FieldInfo piField;

	private static MethodInfo getBtnDown;

	private static AudioMixerGroup sfxGroup;

	private static bool groupSearched;

	private static AudioClip launchClip;

	private static bool launchSearched;

	private static Dictionary<string, AudioClip> clipMap;

	public static bool BypassFire;

	private static bool aiDeploying;

	public static void Warn(string s)
	{
		ManualLogSource log = Log;
		if (log != null)
		{
			log.LogWarning((object)s);
		}
	}

	public static void WarnOnce(string s)
	{
		if (warned.Add(s))
		{
			ManualLogSource log = Log;
			if (log != null)
			{
				log.LogWarning((object)s);
			}
		}
	}

	public static bool KeyPressed(KeyCode k)
	{
		if ((int)k == 0)
		{
			return false;
		}
		try
		{
			return UnityInput.Current.GetKeyDown(k);
		}
		catch
		{
			return false;
		}
	}

	public static bool KeyHeld(KeyCode k)
	{
		if ((int)k == 0)
		{
			return false;
		}
		try
		{
			return UnityInput.Current.GetKey(k);
		}
		catch
		{
			return false;
		}
	}

	private void Awake()
	{
		Log = this.Logger;
		DepthUpKey = this.Config.Bind<KeyCode>("Keys", "DepthUp2", (KeyCode)113, "Hold to rise (submerged).");
		DepthDownKey = this.Config.Bind<KeyCode>("Keys", "DepthDown2", (KeyCode)101, "Hold to go deeper (submerged).");
		TurnLeftKey = this.Config.Bind<KeyCode>("Keys", "TurnLeft", (KeyCode)97, "Rudder left (in addition to the game's yaw / roll axes).");
		TurnRightKey = this.Config.Bind<KeyCode>("Keys", "TurnRight", (KeyCode)100, "Rudder right (in addition to the game's yaw / roll axes).");
		HideHudInCockpit = this.Config.Bind<bool>("Visual", "HideHudInCockpit", true, "Hide the game's flight HUD while looking from the control room.");
		HideFlightHud = this.Config.Bind<bool>("Visual", "HideFlightHud", true, "Hide the game's flight HUD (throttle, altitude, speed, compass, pitch ladder, HMD) while piloting Leviathan.");
		GearKeyFallback = this.Config.Bind<KeyCode>("Keys", "DiveSurfaceFallback", (KeyCode)0, "Extra dive / surface key (the game's Gear binding, G by default, always works).");
		PitchControlsDepth = this.Config.Bind<bool>("Controls", "PitchControlsDepth", false, "Submerged: the pitch axis changes the ordered depth (stick back = rise).");
		DepthRate = this.Config.Bind<float>("Controls", "DepthRate", 6f, "Ordered depth change speed, m/s.");
		TorpedoPower = this.Config.Bind<float>("Weapons", "TorpedoPower", 1f, "Torpedo warhead multiplier (1 = 2-3 hits sink a corvette, a lucky hit can do it alone). Needs a game restart.");
		NaturalFlight = this.Config.Bind<bool>("Weapons", "NaturalFlight", true, "Guided missiles fly with the game's own guidance (natural flight) instead of the scripted trajectory. Set false to get the old scripted behaviour. Needs a game restart.");
		SpeedScale = this.Config.Bind<float>("Controls", "SpeedScale", 1f, "Top speed multiplier (1 = 36 kn surfaced, 40 kn submerged).");
		Harmony h = new Harmony("ddsd.leviathan");
		HarmonyMethod val = new HarmonyMethod(typeof(Plugin), "EncPostfix", (Type[])null);
		val.priority = 200;
		val.after = new string[2] { "com.nikkorap.blueprinter", "ddsd.atlas8x8" };
		HarmonyMethod val2 = val;
		h.Patch((MethodBase)AccessTools.Method(typeof(Encyclopedia), "AfterLoad", Type.EmptyTypes, (Type[])null), (HarmonyMethod)null, val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Unit), "GetPrefabMass", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "MassPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "mass");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Airbase), "AddHangar", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "HangarPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "hangar");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Hangar), "CanSpawnAircraft", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "HangarCanSpawnPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "hangar canspawn");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Hangar), "SpawnAircraft", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "SpawnPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "spawn");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(FactionHQ), "DeployAIAircraft", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "AIPre", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "AIFin", (Type[])null), (HarmonyMethod)null);
		}, "ai");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Airbase), "CanSpawnAircraft", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "CanSpawnPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "canspawn");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(AeroPart), "CreateRB", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "CreateRBPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "createrb");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Aircraft), "SpawnEjectingPilot", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "EjectPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "eject");
		try
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Aircraft), "FilterInputs", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "NoFilterPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			Log.LogInfo((object)"patch: flight-assist input filter is off for the submarine (rudder returns to neutral)");
		}
		catch (Exception ex)
		{
			Log.LogWarning((object)("patch input filter failed: " + ex.Message));
		}
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(WeaponStation), "SafetyIsOn", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "SafetyPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "safety");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Pilot), "TakeWaterDamage", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "WaterDamagePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "drown");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Pilot), "Pilot_OnAeroInputsApplied", (Type[])null, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "PilotSeaTranspiler", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}, "pilot water");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(PilotPlayerState), "PlayerAxisControls", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "AxisControlsPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "axis controls");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(FlightHud), "EnableCanvas", new Type[1] { typeof(bool) }, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "FlightHudEnablePostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "flighthud enable");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(FlightHud), "Update", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "FlightHudUpdatePostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "flighthud update");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(HeadMountedDisplay), "Update", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "HmdUpdatePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "hmd update");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(HUDAppManager), "Update", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "HudAppsUpdatePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "hudapps update");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(AccessTools.TypeByName("NuclearOption.NetworkTransforms.AircraftNetworkTransform") ?? AccessTools.TypeByName("AircraftNetworkTransform"), "ProcessNextClientAuth", (Type[])null, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "AuthTranspiler", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}, "authority");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(CameraStateManager), "LateUpdate", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "FogPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "fog");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(MountedMissile), "Fire", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "FirePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "fire queue");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(WeaponManager), "Fire", Type.EmptyTypes, (Type[])null), new HarmonyMethod(typeof(Plugin), "WeaponManagerFirePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}, "slbm multi-target");
		Try(() =>
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(Missile), "DetectCollisions", (Type[])null, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "SeaTranspiler", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}, "torpedo sea");
		try
		{
			h.Patch((MethodBase)AccessTools.Method(typeof(StatusDisplay), "Initialize", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "StatusPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			Log.LogInfo((object)"patch: damage panel silhouette -> submarine top view");
		}
		catch (Exception ex)
		{
			Log.LogWarning((object)("patch silhouette failed: " + ex.Message));
		}
		int num = 0;
		foreach (Type item in AccessTools.AllTypes())
		{
			if (item == null || !typeof(MissileSeeker).IsAssignableFrom(item))
			{
				continue;
			}
			MethodInfo method = item.GetMethod("SlowChecks", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(method == null) && !method.IsAbstract)
			{
				try
				{
					h.Patch((MethodBase)method, new HarmonyMethod(typeof(Plugin), "SeekerChecksPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					num++;
				}
				catch
				{
				}
			}
		}
		Log.LogInfo((object)("seeker self-destruct checks patched: " + num));
		(string, string)[] array = new (string, string)[2]
		{
			("AoADisplay", "Refresh"),
			("VRSWarning", "Refresh")
		};
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			var (t, m) = array[num2];
			Try(() =>
			{
				h.Patch((MethodBase)AccessTools.Method(AccessTools.TypeByName(t), m, (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "MuteInstrumentPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}, "mute " + t);
		}
		((Component)this).gameObject.AddComponent<Hud>();
		Log.LogInfo((object)"Leviathan submarine 1.6.7 loaded");
	}

	private static void Try(Action a, string n)
	{
		try
		{
			a();
		}
		catch (Exception ex)
		{
			Log.LogWarning((object)("patch " + n + " failed: " + ex.Message));
		}
	}

	private static void EncPostfix(Encyclopedia __instance)
	{
		if (built)
		{
			return;
		}
		built = true;
		DateTime now = DateTime.Now;
		try
		{
			Builder.Build(__instance);
			Log.LogInfo((object)$"Leviathan built in {(DateTime.Now - now).TotalSeconds:F1} s");
		}
		catch (Exception ex)
		{
			Log.LogError((object)("Leviathan build failed: " + ex));
			try
			{
				if ((Object)(object)Builder.Def != (Object)null)
				{
					__instance.aircraft.Remove(Builder.Def);
				}
			}
			catch
			{
			}
		}
	}

	public static Sprite ResSprite(string name)
	{
		if (sprites.TryGetValue(name, out var value))
		{
			return value;
		}
		try
		{
			using Stream stream = typeof(Plugin).Assembly.GetManifestResourceStream("Akula941." + name + ".png");
			if (stream == null)
			{
				Warn("icon missing " + name);
				return null;
			}
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			Texture2D val = new Texture2D(2, 2, (TextureFormat)4, true)
			{
				name = "LV_" + name
			};
			ImageConversion.LoadImage(val, array);
			((Texture)val).wrapMode = (TextureWrapMode)1;
			value = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f), 100f);
			((Object)value).name = "LV_" + name;
			sprites[name] = value;
			return value;
		}
		catch (Exception ex)
		{
			Warn("icon " + name + ": " + ex.Message);
			return null;
		}
	}

	public static void Detonate(Missile m, bool hitTerrain = false)
	{
		try
		{
			if (!((Object)(object)m == (Object)null) && !((Unit)m).disabled)
			{
				try
				{
					m.Arm();
				}
				catch
				{
				}
				if (detMi == null)
				{
					detMi = typeof(Missile).GetMethod("Detonate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				}
				ParameterInfo[] parameters = detMi.GetParameters();
				object[] array = new object[parameters.Length];
				int boolIdx = 0;
				for (int i = 0; i < parameters.Length; i++)
				{
					ref object reference = ref array[i];
					object obj;
					if (parameters[i].ParameterType == typeof(Vector3))
					{
						obj = hitTerrain ? Vector3.up : (((Object)(object)((Unit)m).rb != (Object)null) ? ((Unit)m).rb.velocity : Vector3.up);
					}
					else if (parameters[i].ParameterType == typeof(bool))
					{
						// Missile.Detonate(Vector3 normal, bool hitArmor, bool hitTerrain)
						obj = (boolIdx == 1) ? (object)hitTerrain : (object)(!hitTerrain);
						boolIdx++;
					}
					else
					{
						obj = null;
					}
					reference = obj;
				}
				detMi.Invoke(m, array);
			}
		}
		catch (Exception ex)
		{
			WarnOnce("detonate " + ex.Message);
		}
	}

	public static bool Ours(Unit u)
	{
		try
		{
			return (Object)(object)u != (Object)null && (Object)(object)u.definition != (Object)null && u.definition.jsonKey == "LVT_Leviathan";
		}
		catch
		{
			return false;
		}
	}

	public static void Report(string text, float t)
	{
		Hud.ShowWarning(text, t);
		try
		{
			SceneSingleton<AircraftActionsReport>.i.ReportText(text, t);
		}
		catch
		{
			WarnOnce("report: " + text);
		}
	}

	public static bool GearPressed()
	{
		try
		{
			if (piField == null)
			{
				piField = typeof(GameManager).GetField("playerInput", BindingFlags.Static | BindingFlags.Public);
			}
			object obj = piField?.GetValue(null);
			if (obj != null)
			{
				if (getBtnDown == null)
				{
					getBtnDown = obj.GetType().GetMethod("GetButtonDown", new Type[1] { typeof(string) });
				}
				if (getBtnDown != null && (bool)getBtnDown.Invoke(obj, new object[1] { "Gear" }))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return KeyPressed(GearKeyFallback.Value);
	}

	public static void Route(AudioSource a)
	{
		if ((Object)(object)a == (Object)null)
		{
			return;
		}
		if (!groupSearched)
		{
			groupSearched = true;
			try
			{
				Dictionary<AudioMixerGroup, int> dictionary = new Dictionary<AudioMixerGroup, int>();
				AudioSource[] array = Resources.FindObjectsOfTypeAll<AudioSource>();
				foreach (AudioSource val in array)
				{
					AudioMixerGroup val2 = (((Object)(object)val != (Object)null) ? val.outputAudioMixerGroup : null);
					if (!((Object)(object)val2 == (Object)null))
					{
						string text = ((Object)val2).name.ToLowerInvariant();
						if (!text.Contains("music") && !text.Contains("ui") && !text.Contains("voice") && !text.Contains("radio"))
						{
							dictionary[val2] = (dictionary.TryGetValue(val2, out var value) ? value : 0) + 1;
						}
					}
				}
				sfxGroup = dictionary.Keys.FirstOrDefault((AudioMixerGroup g) => ((Object)g).name.ToLowerInvariant().Contains("sfx") || ((Object)g).name.ToLowerInvariant().Contains("effect")) ?? (from kv in dictionary
					orderby kv.Value descending
					select kv.Key).FirstOrDefault();
				Log.LogInfo((object)("audio group: " + (((Object)(object)sfxGroup != (Object)null) ? ((Object)sfxGroup).name : "none") + " (" + string.Join(", ", dictionary.Keys.Select((AudioMixerGroup g) => ((Object)g).name).Distinct()) + ")"));
			}
			catch (Exception ex)
			{
				Warn("audio group " + ex.Message);
			}
			if ((Object)(object)sfxGroup == (Object)null)
			{
				groupSearched = false;
			}
		}
		if ((Object)(object)sfxGroup != (Object)null)
		{
			a.outputAudioMixerGroup = sfxGroup;
		}
	}

	public static AudioClip Clip(params string[] names)
	{
		if (clipMap == null)
		{
			clipMap = new Dictionary<string, AudioClip>();
			AudioClip[] array = Resources.FindObjectsOfTypeAll<AudioClip>();
			foreach (AudioClip val in array)
			{
				if ((Object)(object)val != (Object)null && !clipMap.ContainsKey(((Object)val).name))
				{
					clipMap[((Object)val).name] = val;
				}
			}
		}
		foreach (string text in names)
		{
			AudioClip val2 = Sfx.Get(text);
			if ((Object)(object)val2 != (Object)null)
			{
				return val2;
			}
			if (clipMap.TryGetValue(text, out var value) && (Object)(object)value != (Object)null)
			{
				return value;
			}
		}
		clipMap = null;
		return null;
	}

	public static AudioClip LaunchClip()
	{
		if (launchSearched)
		{
			return launchClip;
		}
		launchSearched = true;
		AudioClip[] array = Resources.FindObjectsOfTypeAll<AudioClip>();
		string[][] array2 = new string[5][]
		{
			new string[2] { "missile", "launch" },
			new string[2] { "rocket", "launch" },
			new string[1] { "launch" },
			new string[1] { "missile" },
			new string[1] { "rocket" }
		};
		foreach (string[] source in array2)
		{
			AudioClip[] array3 = array;
			foreach (AudioClip val in array3)
			{
				string n = ((Object)val).name.ToLowerInvariant();
				if (source.All((string x) => n.Contains(x)) && !n.Contains("warning") && !n.Contains("lock") && !n.Contains("alarm"))
				{
					launchClip = val;
					Log.LogInfo((object)("launch sound: " + ((Object)val).name));
					return val;
				}
			}
		}
		Log.LogInfo((object)"no launch sound clip found");
		return null;
	}

	private static void StatusPostfix(StatusDisplay __instance, Aircraft aircraft)
	{
		try
		{
			if ((Object)(object)aircraft == (Object)null || !Ours((Unit)(object)aircraft))
			{
				return;
			}
			Sprite sprite = ResSprite("u_map");
			if ((Object)(object)sprite == (Object)null)
			{
				return;
			}
			Image val = R.Get<Image>(__instance, "aircraftBackground");
			if ((Object)(object)val == (Object)null)
			{
				WarnOnce("damage panel: aircraftBackground not found");
				return;
			}
			RectTransform rectTransform = val.rectTransform;
			string oldSprite = (((Object)(object)val.sprite != (Object)null) ? ((Object)val.sprite).name : "none");
			Vector3 oldAngles = rectTransform.localEulerAngles;
			Vector2 oldSize = rectTransform.sizeDelta;
			val.sprite = sprite;
			val.color = Color.white;
			val.type = Image.Type.Simple;
			val.preserveAspect = true;
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.localRotation = Quaternion.identity;
			rectTransform.localScale = Vector3.one;
			rectTransform.rotation = Quaternion.identity;
			string parentName = (((Object)(object)rectTransform.parent != (Object)null) ? ((Object)rectTransform.parent).name : "none");
			Log.LogInfo((object)$"damage panel: submarine silhouette applied (old sprite '{oldSprite}', old rot {oldAngles}, size {oldSize}, parent '{parentName}')");
		}
		catch (Exception ex)
		{
			WarnOnce("damage silhouette: " + ex.Message);
		}
	}

	private static bool NoFilterPrefix(Aircraft __instance)
	{
		try
		{
			if ((Object)(object)__instance == (Object)null)
			{
				return true;
			}
			if (!Ours((Unit)(object)__instance))
			{
				return true;
			}
			if ((Object)(object)((Component)__instance).GetComponent<SubController>() != (Object)null)
			{
				if (!filterLogged)
				{
					filterLogged = true;
					Log.LogInfo((object)"flight-assist input filter disabled for the submarine (raw rudder input)");
				}
				return false;
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	private static bool filterLogged;

	private static bool MassPrefix(Unit __instance, ref float __result)
	{
		if ((Object)(object)Builder.Template == (Object)null || (Object)(object)__instance == (Object)null || (Object)(object)((Component)__instance).gameObject != (Object)(object)Builder.Template)
		{
			return true;
		}
		__result = 26000000f;
		return false;
	}

	private static void SafetyPostfix(WeaponStation __instance, Aircraft __0, ref bool __result)
	{
		if ((Object)(object)__0 == (Object)null)
		{
			return;
		}
		try
		{
			SubController component = ((Component)__0).GetComponent<SubController>();
			if (!((Object)(object)component == (Object)null))
			{
				GameObject wp = ((Object)(object)__instance.WeaponInfo != (Object)null) ? __instance.WeaponInfo.weaponPrefab : null;
				bool isTorp = (Object)(object)wp != (Object)null && (Object)(object)wp.GetComponent<Torpedo>() != (Object)null;
				bool isSlbm = (Object)(object)wp != (Object)null && (Object)(object)wp.GetComponent<SlbmMissile>() != (Object)null;
				if (isTorp)
				{
					__result = ((Unit)__0).disabled;
				}
				else if (isSlbm)
				{
					__result = ((Unit)__0).disabled || component.DeckDepth > SlbmMissile.MaxSlbmDepth;
				}
				else
				{
					__result = !component.FullySurfaced;
				}
			}
		}
		catch
		{
		}
	}

	private static bool WeaponManagerFirePrefix(WeaponManager __instance)
	{
		try
		{
			if ((Object)(object)__instance == (Object)null || __instance.currentWeaponStation == null)
			{
				return true;
			}
			Aircraft ac = R.Get<Aircraft>(__instance, "aircraft");
			if ((Object)(object)ac == (Object)null || !Ours((Unit)(object)ac))
			{
				return true;
			}
			WeaponStation st = __instance.currentWeaponStation;
			if ((Object)(object)st.WeaponInfo == (Object)null || (Object)(object)st.WeaponInfo.weaponPrefab == (Object)null)
			{
				return true;
			}
			SlbmMissile slbm = st.WeaponInfo.weaponPrefab.GetComponent<SlbmMissile>();
			if ((Object)(object)slbm == (Object)null)
			{
				return true;
			}
			SubController sub = ((Component)ac).GetComponent<SubController>();
			if ((Object)(object)sub != (Object)null && sub.DeckDepth > SlbmMissile.MaxSlbmDepth)
			{
				Report($"SLBM DEPTH LIMIT: MAX {SlbmMissile.MaxSlbmDepth:F0} m (DEPTH {sub.DeckDepth:F0} m) - RISE TO LAUNCH", 3.5f);
				return false;
			}
			List<Unit> targetList = __instance.GetTargetList();
			if (targetList == null || targetList.Count <= 1)
			{
				return true;
			}
			if (st.SafetyIsOn(ac) || ac.remoteSim || !st.Ready() || st.SalvoInProgress)
			{
				return false;
			}
			List<Unit> living = new List<Unit>();
			for (int i = 0; i < targetList.Count; i++)
			{
				if ((Object)(object)targetList[i] != (Object)null && !targetList[i].disabled)
				{
					living.Add(targetList[i]);
				}
			}
			if (living.Count == 0)
			{
				return true;
			}
			// Cluster selected targets by 1500 m radius (3x3 minor map grid squares = 3000 m x 3000 m):
			// - Targets within 3x3 grid squares share 1 SLBM (up to 10 targets per SLBM)
			// - Targets farther apart (>1500 m) automatically launch separate SLBMs!
			const float ClusterRadius = 1500f;
			float r2 = ClusterRadius * ClusterRadius;
			List<List<Unit>> clusters = new List<List<Unit>>();
			for (int i = 0; i < living.Count; i++)
			{
				Unit u = living[i];
				Vector3 upos = ((Component)u).transform.position;
				List<Unit> found = null;
				for (int c = 0; c < clusters.Count; c++)
				{
					if (clusters[c].Count >= SlbmMissile.WarheadCount)
					{
						continue;
					}
					Vector3 anchor = ((Component)clusters[c][0]).transform.position;
					Vector3 diff = upos - anchor;
					diff.y = 0f;
					if (diff.sqrMagnitude <= r2)
					{
						found = clusters[c];
						break;
					}
				}
				if (found != null)
				{
					found.Add(u);
				}
				else
				{
					clusters.Add(new List<Unit> { u });
				}
			}

			int launched = 0;
			int maxLaunch = Mathf.Min(clusters.Count, Mathf.Max(1, st.Ammo));
			GlobalPosition defaultAim = ((Unit)ac).GlobalPosition() + ((Component)ac).transform.forward * 50000f;
			for (int c = 0; c < maxLaunch; c++)
			{
				if (st.Ammo <= 0)
				{
					break;
				}
				List<Unit> group = clusters[c];
				if ((Object)(object)sub != (Object)null)
				{
					sub.NextSlbmTargets = group;
					sub.NextSlbmAim = ((Component)group[0]).transform.position;
				}
				st.LaunchMount((Unit)(object)ac, group[0], defaultAim);
				launched++;
			}
			if (launched > 0)
			{
				Report(launched == 1
					? $"{st.WeaponInfo.shortName} LAUNCHED - 1 SLBM -> {clusters[0].Count} TARGETS (10 MIRV)"
					: $"{st.WeaponInfo.shortName} LAUNCHED - {launched} SLBM -> {launched} ZONES ({living.Count} TARGETS)", 3.5f);
			}
			return false;
		}
		catch (Exception ex)
		{
			WarnOnce("slbm fire prefix: " + ex.Message);
			return true;
		}
	}

	private static bool FirePrefix(MountedMissile __instance, object[] __args)
	{
		if (BypassFire || (Object)(object)__instance == (Object)null)
		{
			return true;
		}
		try
		{
			string name = ((Object)((Component)__instance).gameObject).name;
			if (!name.StartsWith("aksilo_") && !name.StartsWith("aktube_"))
			{
				return true;
			}
			SubController componentInParent = ((Component)__instance).GetComponentInParent<SubController>();
			if ((Object)(object)componentInParent == (Object)null)
			{
				return true;
			}
			if (R.Get<bool>(__instance, "fired"))
			{
				return false;
			}
			return !componentInParent.QueueLaunch(__instance, __args);
		}
		catch (Exception ex)
		{
			WarnOnce("fire " + ex.Message);
			return true;
		}
	}

	private static IEnumerable<CodeInstruction> SeaTranspiler(IEnumerable<CodeInstruction> ins)
	{
		MethodInfo seaGet = AccessTools.PropertyGetter(typeof(Datum), "LocalSeaY");
		bool done = false;
		foreach (CodeInstruction @in in ins)
		{
			if (!done && seaGet != null && (@in.opcode == OpCodes.Call || @in.opcode == OpCodes.Callvirt) && @in.operand is MethodInfo methodInfo && methodInfo == seaGet)
			{
				done = true;
				yield return new CodeInstruction(OpCodes.Ldarg_0, (object)null)
				{
					labels = @in.labels,
					blocks = @in.blocks
				};
				yield return new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(Plugin), "SeaFor", (Type[])null, (Type[])null));
			}
			else
			{
				yield return @in;
			}
		}
		if (!done)
		{
			Warn("torpedo sea transpiler: sea check not found");
		}
	}

	private static bool SeekerChecksPrefix(MissileSeeker __instance)
	{
		try
		{
			Missile val = R.Get<Missile>(__instance, "missile");
			if ((Object)(object)val != (Object)null && ((Object)(object)((Component)val).GetComponent<Torpedo>() != (Object)null || (Object)(object)((Component)val).GetComponent<SlbmMissile>() != (Object)null || (Object)(object)((Component)val).GetComponent<MirvWarhead>() != (Object)null))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	public static float SeaFor(Missile m)
	{
		try
		{
			if ((Object)(object)m != (Object)null)
			{
				if ((Object)(object)((Component)m).GetComponent<Torpedo>() != (Object)null)
				{
					return -100000f;
				}
				SlbmMissile slbm = ((Component)m).GetComponent<SlbmMissile>();
				if ((Object)(object)slbm != (Object)null && (!slbm.HasBreached || slbm.Age < 2.5f))
				{
					return -100000f;
				}
				AtlasBooster component = ((Component)m).GetComponent<AtlasBooster>();
				if ((Object)(object)component != (Object)null && component.Age < 3f)
				{
					return -100000f;
				}
			}
		}
		catch
		{
		}
		return Datum.LocalSeaY;
	}

	private static void EjectPrefix(Aircraft __instance, int __0)
	{
		try
		{
			SubController component = ((Component)__instance).GetComponent<SubController>();
			if (!((Object)(object)component == (Object)null))
			{
				Pilot[] pilots = __instance.pilots;
				if (pilots != null && __0 >= 0 && __0 < pilots.Length && !((Object)(object)pilots[__0] == (Object)null))
				{
					((Component)pilots[__0]).transform.position = component.ExitPoint(__0);
					((Component)pilots[__0]).transform.rotation = Quaternion.LookRotation(((Component)__instance).transform.forward, Vector3.up);
				}
			}
		}
		catch (Exception ex)
		{
			WarnOnce("eject " + ex.Message);
		}
	}

	private static bool WaterDamagePrefix(Pilot __instance)
	{
		try
		{
			Aircraft aircraft = __instance.aircraft;
			if ((Object)(object)aircraft != (Object)null && Ours((Unit)(object)aircraft) && !aircraft.HasEjected())
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private static IEnumerable<CodeInstruction> PilotSeaTranspiler(IEnumerable<CodeInstruction> ins)
	{
		MethodInfo seaGet = AccessTools.PropertyGetter(typeof(Datum), "LocalSeaY");
		bool done = false;
		foreach (CodeInstruction @in in ins)
		{
			if (!done && seaGet != null && (@in.opcode == OpCodes.Call || @in.opcode == OpCodes.Callvirt) && @in.operand is MethodInfo methodInfo && methodInfo == seaGet)
			{
				done = true;
				yield return new CodeInstruction(OpCodes.Ldarg_0, (object)null)
				{
					labels = @in.labels,
					blocks = @in.blocks
				};
				yield return new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(Plugin), "PilotSeaFloor", (Type[])null, (Type[])null));
			}
			else
			{
				yield return @in;
			}
		}
		if (!done)
		{
			Warn("pilot water transpiler: sea check not found");
		}
	}

	public static float PilotSeaFloor(Pilot p)
	{
		try
		{
			if ((Object)(object)p != (Object)null && (Object)(object)p.aircraft != (Object)null && Ours((Unit)(object)p.aircraft) && !p.aircraft.HasEjected())
			{
				return -100000f;
			}
		}
		catch
		{
		}
		return Datum.LocalSeaY;
	}

	private static readonly FieldInfo psPilotFi = AccessTools.Field(typeof(PilotPlayerState), "pilot");

	private static readonly FieldInfo psPlayerFi = AccessTools.Field(typeof(PilotPlayerState), "player");

	private static void AxisControlsPostfix(PilotPlayerState __instance)
	{
		try
		{
			Pilot pilot = psPilotFi?.GetValue(__instance) as Pilot;
			if ((Object)(object)pilot == (Object)null || (Object)(object)pilot.aircraft == (Object)null || !Ours((Unit)(object)pilot.aircraft))
			{
				return;
			}
			FlightHud fh = SceneSingleton<FlightHud>.i;
			if ((Object)(object)fh != (Object)null && (Object)(object)fh.virtualJoystickPos != (Object)null)
			{
				fh.virtualJoystickPos.transform.localPosition = Vector3.zero;
				if (fh.virtualJoystickPos.gameObject.activeSelf)
				{
					fh.virtualJoystickPos.gameObject.SetActive(false);
				}
			}
			ControlInputs ci = pilot.aircraft.GetInputs();
			Rewired.Player rp = psPlayerFi?.GetValue(__instance) as Rewired.Player;
			if (ci == null || rp == null)
			{
				return;
			}
			if (DynamicMap.mapMaximized || RadialMenuMain.IsInUse() || NuclearOption.UI.LeaderboardMenu.IsOpen())
			{
				__instance.pitchInput = 0f;
				__instance.rollInput = 0f;
				__instance.yawInput = 0f;
			}
			else
			{
				__instance.pitchInput = Mathf.Clamp(rp.GetAxis("Pitch"), -1f, 1f);
				__instance.rollInput = Mathf.Clamp(rp.GetAxis("Roll"), -1f, 1f);
				__instance.yawInput = Mathf.Clamp(rp.GetAxis("Yaw"), -1f, 1f);
			}
			ci.pitch = __instance.pitchInput;
			ci.roll = __instance.rollInput;
			ci.yaw = __instance.yawInput;
		}
		catch (Exception ex)
		{
			WarnOnce("axis controls: " + ex.Message);
		}
	}

	private static readonly HashSet<GameObject> hiddenHudObjects = new HashSet<GameObject>();

	private static readonly List<GameObject> cachedHudObjs = new List<GameObject>();

	private static FlightHud cachedFh;

	private static HeadMountedDisplay cachedHmd;

	private static HUDAppManager cachedMgr;

	private static Aircraft cachedLocalAc;

	private static SubController cachedLocalSub;

	private static bool cachedLocalIsOurs;

	private static bool hudApplied;

	public static bool IsLocalLeviathan(out SubController sub)
	{
		sub = null;
		try
		{
			if (!GameManager.GetLocalAircraft(out var ac))
			{
				cachedLocalAc = null;
				cachedLocalSub = null;
				cachedLocalIsOurs = false;
				return false;
			}
			if ((Object)(object)ac != (Object)(object)cachedLocalAc)
			{
				cachedLocalAc = ac;
				cachedLocalIsOurs = Ours((Unit)(object)ac);
				cachedLocalSub = (cachedLocalIsOurs ? ((Component)ac).GetComponent<SubController>() : null);
			}
			if (!cachedLocalIsOurs || (Object)(object)cachedLocalSub == (Object)null)
			{
				return false;
			}
			sub = cachedLocalSub;
			return !((Unit)ac).disabled;
		}
		catch
		{
			return false;
		}
	}

	public static bool ShouldHideFlightHud(SubController sub)
	{
		if (HideFlightHud != null && HideFlightHud.Value)
		{
			return true;
		}
		return (Object)(object)sub != (Object)null && sub.InCockpit && HideHudInCockpit != null && HideHudInCockpit.Value;
	}

	private static void AddHudCache(GameObject go)
	{
		if ((Object)(object)go != (Object)null && !cachedHudObjs.Contains(go))
		{
			cachedHudObjs.Add(go);
		}
	}

	private static void RefreshHudCache()
	{
		FlightHud fh = SceneSingleton<FlightHud>.i;
		HeadMountedDisplay hmd = SceneSingleton<HeadMountedDisplay>.i;
		HUDAppManager mgr = SceneSingleton<HUDAppManager>.i;
		if ((Object)(object)fh == (Object)(object)cachedFh && (Object)(object)hmd == (Object)(object)cachedHmd && (Object)(object)mgr == (Object)(object)cachedMgr)
		{
			return;
		}
		cachedFh = fh;
		cachedHmd = hmd;
		cachedMgr = mgr;
		cachedHudObjs.Clear();
		if ((Object)(object)fh != (Object)null)
		{
			RawImage compass = R.Get<RawImage>(fh, "compass");
			if ((Object)(object)compass != (Object)null)
			{
				AddHudCache(((Component)compass).gameObject);
			}
			AddHudCache(R.Get<GameObject>(fh, "pitchCompassCenter"));
			RawImage pitchCompass = R.Get<RawImage>(fh, "pitchCompass");
			if ((Object)(object)pitchCompass != (Object)null)
			{
				AddHudCache(((Component)pitchCompass).gameObject);
			}
			if ((Object)(object)fh.waterline != (Object)null)
			{
				AddHudCache(((Component)fh.waterline).gameObject);
			}
			if ((Object)(object)fh.velocityVector != (Object)null)
			{
				AddHudCache(((Component)fh.velocityVector).gameObject);
			}
			if ((Object)(object)fh.virtualJoystickPos != (Object)null)
			{
				AddHudCache(((Component)fh.virtualJoystickPos).gameObject);
			}
			Image vjVec = R.Get<Image>(fh, "virtualJoystickVector");
			if ((Object)(object)vjVec != (Object)null)
			{
				AddHudCache(((Component)vjVec).gameObject);
			}
		}
		if ((Object)(object)hmd != (Object)null)
		{
			Image bearingImg = R.Get<Image>(hmd, "bearing_img");
			if ((Object)(object)bearingImg != (Object)null)
			{
				AddHudCache(((Component)bearingImg).gameObject);
			}
			string[] hmdFields = new string[4] { "horizon", "altitude", "speed", "bearing" };
			foreach (string f in hmdFields)
			{
				HUDApp app = R.Get<HUDApp>(hmd, f);
				if ((Object)(object)app != (Object)null)
				{
					AddHudCache(((Component)app).gameObject);
				}
			}
		}
		if ((Object)(object)mgr != (Object)null)
		{
			HUDApp[] apps = R.Get<HUDApp[]>(mgr, "apps");
			if (apps != null)
			{
				foreach (HUDApp app in apps)
				{
					if ((Object)(object)app != (Object)null)
					{
						AddHudCache(((Component)app).gameObject);
					}
				}
			}
		}
	}

	private static void HideHudObj(GameObject go)
	{
		if ((Object)(object)go != (Object)null && go.activeSelf)
		{
			go.SetActive(false);
			hiddenHudObjects.Add(go);
		}
	}

	public static void HideFlightHudElements()
	{
		try
		{
			RefreshHudCache();
			for (int i = 0; i < cachedHudObjs.Count; i++)
			{
				HideHudObj(cachedHudObjs[i]);
			}
			FlightHud fh = cachedFh;
			if ((Object)(object)fh != (Object)null && (Object)(object)fh.waterline != (Object)null && fh.waterline.enabled)
			{
				fh.waterline.enabled = false;
			}
			hudApplied = true;
		}
		catch (Exception ex)
		{
			WarnOnce("hide flight hud: " + ex.Message);
		}
	}

	public static void RestoreFlightHudElements()
	{
		hudApplied = false;
		if (hiddenHudObjects.Count == 0)
		{
			return;
		}
		foreach (GameObject go in hiddenHudObjects)
		{
			if ((Object)(object)go != (Object)null)
			{
				go.SetActive(true);
			}
		}
		hiddenHudObjects.Clear();
		try
		{
			FlightHud fh = SceneSingleton<FlightHud>.i;
			if ((Object)(object)fh != (Object)null && (Object)(object)fh.waterline != (Object)null)
			{
				fh.waterline.enabled = true;
			}
		}
		catch
		{
		}
	}

	private static void FlightHudEnablePostfix(bool enable)
	{
		if (!enable)
		{
			return;
		}
		if (IsLocalLeviathan(out var sub) && ShouldHideFlightHud(sub))
		{
			HideFlightHudElements();
		}
		else if (hudApplied)
		{
			RestoreFlightHudElements();
		}
	}

	private static bool NeedHudRefresh()
	{
		return !hudApplied
			|| (Object)(object)SceneSingleton<FlightHud>.i != (Object)(object)cachedFh
			|| (Object)(object)SceneSingleton<HeadMountedDisplay>.i != (Object)(object)cachedHmd
			|| (Object)(object)SceneSingleton<HUDAppManager>.i != (Object)(object)cachedMgr;
	}

	private static void FlightHudUpdatePostfix(FlightHud __instance)
	{
		if (IsLocalLeviathan(out var sub) && ShouldHideFlightHud(sub))
		{
			if (NeedHudRefresh())
			{
				HideFlightHudElements();
			}
			if ((Object)(object)__instance.waterline != (Object)null && __instance.waterline.enabled)
			{
				__instance.waterline.enabled = false;
			}
			if ((Object)(object)__instance.velocityVector != (Object)null && __instance.velocityVector.gameObject.activeSelf)
			{
				__instance.velocityVector.gameObject.SetActive(false);
			}
		}
		else if (hudApplied)
		{
			RestoreFlightHudElements();
		}
	}

	private static bool HmdUpdatePrefix()
	{
		if (IsLocalLeviathan(out var sub) && ShouldHideFlightHud(sub))
		{
			if (NeedHudRefresh())
			{
				HideFlightHudElements();
			}
			return false;
		}
		if (hudApplied)
		{
			RestoreFlightHudElements();
		}
		return true;
	}

	private static bool HudAppsUpdatePrefix()
	{
		if (IsLocalLeviathan(out var sub) && ShouldHideFlightHud(sub))
		{
			if (NeedHudRefresh())
			{
				HideFlightHudElements();
			}
			return false;
		}
		if (hudApplied)
		{
			RestoreFlightHudElements();
		}
		return true;
	}

	private static IEnumerable<CodeInstruction> AuthTranspiler(IEnumerable<CodeInstruction> ins)
	{
		int n = 0;
		foreach (CodeInstruction @in in ins)
		{
			if (@in.opcode == OpCodes.Ldc_R4 && @in.operand is float num && Mathf.Approximately(num, -10f))
			{
				n++;
				yield return new CodeInstruction(OpCodes.Ldarg_0, (object)null)
				{
					labels = @in.labels,
					blocks = @in.blocks
				};
				yield return new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(Plugin), "AuthFloor", (Type[])null, (Type[])null));
			}
			else
			{
				yield return @in;
			}
		}
		if (n == 0)
		{
			Warn("authority transpiler: -10 m check not found");
		}
	}

	public static float AuthFloor(Component nt)
	{
		try
		{
			if ((Object)(object)nt != (Object)null && (Object)(object)nt.GetComponent<SubController>() != (Object)null)
			{
				return -100000f;
			}
		}
		catch
		{
		}
		return -10f;
	}

	private static void FogPostfix(CameraStateManager __instance)
	{
		try
		{
			Aircraft val = default;
			if (!R.Get<bool>(__instance, "underwater") || !GameManager.GetLocalAircraft(out val) || !Ours((Unit)(object)val))
			{
				return;
			}
			SubController component = ((Component)val).GetComponent<SubController>();
			if ((Object)(object)component == (Object)null)
			{
				return;
			}
			float fogDensity;
			if ((Object)(object)component.viewPoint != (Object)null)
			{
				Vector3 val2 = ((Component)__instance).transform.position - component.viewPoint.position;
				if (val2.sqrMagnitude < 400f)
				{
					fogDensity = 0.0004f;
					goto IL_007d;
				}
			}
			fogDensity = 0.006f;
			goto IL_007d;
			IL_007d:
			RenderSettings.fogDensity = fogDensity;
		}
		catch
		{
		}
	}

	private static bool MuteInstrumentPrefix(MonoBehaviour __instance)
	{
		try
		{
			Aircraft componentInParent = ((Component)__instance).GetComponentInParent<Aircraft>();
			if ((Object)(object)componentInParent == (Object)null)
			{
				GameManager.GetLocalAircraft(out componentInParent);
			}
			return !Ours((Unit)(object)componentInParent);
		}
		catch
		{
			return true;
		}
	}

	private static bool CreateRBPrefix(AeroPart __instance)
	{
		return !Ours(((Object)(object)__instance != (Object)null) ? ((UnitPart)__instance).parentUnit : null);
	}

	private static void AIPre()
	{
		aiDeploying = true;
	}

	private static Exception AIFin(Exception __exception)
	{
		aiDeploying = false;
		return __exception;
	}

	private static bool CanSpawnPrefix(AircraftDefinition __0, ref bool __result)
	{
		if (aiDeploying && (Object)(object)__0 != (Object)null && (Object)(object)__0 == (Object)(object)Builder.Def)
		{
			__result = false;
			return false;
		}
		return true;
	}

	private static void HangarPrefix(Airbase __instance, Hangar __0)
	{
		try
		{
			if (!((Object)(object)Builder.Def == (Object)null) && !((Object)(object)__0 == (Object)null))
			{
				FieldInfo fieldInfo = AccessTools.Field(typeof(Hangar), "availableAircraft");
				if (fieldInfo.GetValue(__0) is AircraftDefinition[] array && !array.Contains(Builder.Def) && !(__0.attachedUnit is Aircraft))
				{
					fieldInfo.SetValue(__0, HarmonyLib.CollectionExtensions.AddToArray<AircraftDefinition>(array, Builder.Def));
				}
			}
		}
		catch (Exception ex)
		{
			WarnOnce("hangar: " + ex.Message);
		}
	}

	private static bool HangarCanSpawnPrefix(Hangar __instance, AircraftDefinition __0, ref bool __result)
	{
		if ((Object)(object)__0 == (Object)null || (Object)(object)__0 != (Object)(object)Builder.Def)
		{
			return true;
		}
		try
		{
			if (!Spawn.Usable(__instance))
			{
				__result = false;
				return false;
			}
		}
		catch
		{
			__result = false;
			return false;
		}
		return true;
	}

	private static bool SpawnPrefix(Hangar __instance, Player player, AircraftDefinition definition, Loadout loadout, float fuelLevel, LiveryKey livery)
	{
		if ((Object)(object)definition == (Object)null || (Object)(object)definition != (Object)(object)Builder.Def)
		{
			return true;
		}
		try
		{
			return !Spawn.Do(__instance, player, definition, loadout, fuelLevel, livery);
		}
		catch (Exception ex)
		{
			Warn("spawn: " + ex);
			return true;
		}
	}
}
