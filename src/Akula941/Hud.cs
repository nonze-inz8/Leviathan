using UnityEngine;
using Object = UnityEngine.Object;

namespace Akula941;

public class Hud : MonoBehaviour
{
	private GUIStyle stMain;

	private GUIStyle stSub;

	private GUIStyle stKeys;

	private GUIStyle stToast;

	private GUIStyle stMapTitle;

	private GUIStyle stMapBtn;

	private static Texture2D px;

	private static string warnText;

	private static float warnUntil;

	public static void ShowWarning(string text, float duration)
	{
		if (!string.IsNullOrEmpty(text))
		{
			warnText = text;
			warnUntil = Time.time + Mathf.Max(1.5f, duration);
		}
	}

	private static Texture2D Px()
	{
		if ((Object)(object)px == (Object)null)
		{
			px = new Texture2D(1, 1, (TextureFormat)4, false);
			px.SetPixel(0, 0, Color.white);
			px.Apply();
		}
		return px;
	}

	private static void Box(Rect r, Color fill, Color border)
	{
		Color prev = GUI.color;
		Texture2D t = Px();
		GUI.color = fill;
		GUI.DrawTexture(r, (Texture)(object)t);
		GUI.color = border;
		GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), (Texture)(object)t);
		GUI.DrawTexture(new Rect(r.x, r.y + r.height - 1f, r.width, 1f), (Texture)(object)t);
		GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), (Texture)(object)t);
		GUI.DrawTexture(new Rect(r.x + r.width - 1f, r.y, 1f, r.height), (Texture)(object)t);
		GUI.color = prev;
	}

	private static bool IsPauseOrMenuOpen()
	{
		try
		{
			if (Time.timeScale == 0f || GameplayUI.GameIsPaused)
			{
				return true;
			}
			GameplayUI gui = SceneSingleton<GameplayUI>.i;
			// Note: AircraftSelectionMenu leaves menuCanvas.enabled = true after spawning!
			// Check gameplayCanvas.enabled == false instead (SetActiveCanvas(ActiveCanvas.Menu) disables gameplayCanvas).
			if ((Object)(object)gui != (Object)null && (Object)(object)gui.gameplayCanvas != (Object)null && !gui.gameplayCanvas.enabled)
			{
				return true;
			}
			if (RadialMenuMain.IsInUse() || NuclearOption.UI.LeaderboardMenu.IsOpen())
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void EnsureStyles()
	{
		if (stMain != null)
		{
			return;
		}
		stMain = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = (FontStyle)1, alignment = (TextAnchor)4 };
		stSub = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = (FontStyle)1, alignment = (TextAnchor)4 };
		stKeys = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = (FontStyle)0, alignment = (TextAnchor)4 };
		stToast = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = (FontStyle)1, alignment = (TextAnchor)4 };
		stMapTitle = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = (FontStyle)1, alignment = (TextAnchor)4 };
		stMapBtn = new GUIStyle(GUI.skin.button) { fontSize = 12, fontStyle = (FontStyle)1, alignment = (TextAnchor)4 };
	}

	private void OnGUI()
	{
		SubController sub = null;
		try
		{
			Aircraft ac = default;
			if (!GameManager.GetLocalAircraft(out ac) || !Plugin.Ours((Unit)(object)ac))
			{
				return;
			}
			sub = ((Component)ac).GetComponent<SubController>();
		}
		catch
		{
			return;
		}
		if ((Object)(object)sub == (Object)null || (Object)(object)sub.aircraft == (Object)null)
		{
			return;
		}
		// Hide permanently if ejected, disabled, or spectating a missile / another unit!
		if (((Unit)sub.aircraft).disabled)
		{
			return;
		}
		try
		{
			if (sub.aircraft.HasEjected())
			{
				return;
			}
			CameraStateManager csm = SceneSingleton<CameraStateManager>.i;
			if ((Object)(object)csm != (Object)null && (Object)(object)csm.followingUnit != (Object)null && (Object)(object)csm.followingUnit != (Object)(object)sub.aircraft)
			{
				return;
			}
		}
		catch
		{
		}

		// Hide completely when Tactical Map, Pause, Settings, or Menus are open!
		if (IsPauseOrMenuOpen() || DynamicMap.mapMaximized)
		{
			return;
		}

		EnsureStyles();

		float cx = (float)Screen.width * 0.5f;
		float panelW = 410f;
		float panelH = 60f;
		float panelY = (float)Screen.height - 74f;

		// Brief toast notification above console (e.g. SLBM depth limit on attempt, cargo delivered, obstacle)
		if (!string.IsNullOrEmpty(warnText) && Time.time < warnUntil)
		{
			string up = warnText.ToUpperInvariant();
			bool alert = up.Contains("LIMIT") || up.Contains("OBSTACLE") || up.Contains("WARNING") || up.Contains("ABORT");
			float tw = Mathf.Clamp((float)warnText.Length * 8.0f + 28f, 250f, 580f);
			Rect tr = new Rect(cx - tw * 0.5f, panelY - 28f, tw, 24f);
			Color bCol = alert ? new Color(0.95f, 0.38f, 0.22f, 0.85f) : new Color(0.32f, 0.88f, 0.72f, 0.78f);
			Box(tr, new Color(0.03f, 0.06f, 0.08f, 0.84f), bCol);
			stToast.normal.textColor = alert ? new Color(1f, 0.52f, 0.34f) : new Color(0.62f, 0.96f, 0.82f);
			GUI.Label(tr, warnText, stToast);
		}

		bool dead = ((Unit)sub.aircraft).disabled;
		bool resup = sub.AtBase && !dead;
		float kn = sub.Speed * 1.944f;

		Color borderCol = dead
			? new Color(0.80f, 0.32f, 0.32f, 0.80f)
			: (resup ? new Color(0.42f, 0.92f, 0.56f, 0.85f)
			: (sub.Submerged ? new Color(0.28f, 0.78f, 0.92f, 0.78f) : new Color(0.42f, 0.88f, 0.62f, 0.78f)));

		Rect pr = new Rect(cx - panelW * 0.5f, panelY, panelW, panelH);
		Box(pr, new Color(0.02f, 0.05f, 0.07f, 0.76f), borderCol);

		string topLine;
		if (dead)
		{
			topLine = "ABANDONED";
		}
		else if (resup)
		{
			topLine = $"SURFACED   |   RESUPPLYING AT BASE   |   {kn:F1} kn";
		}
		else if (sub.Submerged)
		{
			topLine = $"SUBMERGED   |   DEPTH {Mathf.Max(0f, sub.DeckDepth):F0}m -> {sub.depth:F0}m   |   {kn:F1} kn";
		}
		else
		{
			topLine = (sub.FullySurfaced ? "SURFACED" : "SURFACING") + $"   |   SPEED {kn:F1} kn";
		}

		stMain.normal.textColor = dead
			? new Color(0.92f, 0.45f, 0.45f)
			: (resup ? new Color(0.55f, 1f, 0.68f)
			: (sub.Submerged ? new Color(0.50f, 0.92f, 1f) : new Color(0.62f, 0.96f, 0.76f)));
		GUI.Label(new Rect(pr.x, pr.y + 3f, pr.width, 19f), topLine, stMain);

		if (!dead)
		{
			string res = $"RESERVES:   TORP {sub.torpReserve}/{SubController.MaxTorpReserve}    SAM {sub.samReserve}/{SubController.MaxSamReserve}    SILO {sub.siloReserve}/{SubController.MaxSiloReserve}";
			stSub.normal.textColor = new Color(0.74f, 0.86f, 0.90f);
			GUI.Label(new Rect(pr.x, pr.y + 22f, pr.width, 17f), res, stSub);

			string keys = $"[G] Dive/Surf     [{Plugin.DepthUpKey.Value}/{Plugin.DepthDownKey.Value}] Depth     [{Plugin.TurnLeftKey.Value}/{Plugin.TurnRightKey.Value}] Rudder";
			stKeys.normal.textColor = new Color(0.52f, 0.66f, 0.72f);
			GUI.Label(new Rect(pr.x, pr.y + 40f, pr.width, 16f), keys, stKeys);
		}
	}

	private void DrawMapCargoPanel(SubController sub)
	{
		CargoResupply cargo = sub.Cargo;
		if ((Object)(object)cargo == (Object)null)
		{
			return;
		}
		cargo.RefreshBase();
		int sorties = cargo.ComputeRequiredSorties(out int miss, out int tot);
		bool canStart = cargo.CanStart(out string reason, out _);

		float w = 248f;
		float h = 152f;
		float x = (float)Screen.width - w - 22f;
		float y = (float)Screen.height * 0.5f - h * 0.5f;
		Rect r = new Rect(x, y, w, h);

		Color border = cargo.Active ? new Color(0.95f, 0.74f, 0.24f, 0.9f) : new Color(0.28f, 0.82f, 0.56f, 0.85f);
		Box(r, new Color(0.02f, 0.06f, 0.05f, 0.88f), border);

		stMapTitle.normal.textColor = new Color(0.55f, 0.96f, 0.72f);
		GUI.Label(new Rect(r.x, r.y + 8f, r.width, 20f), "LEVIATHAN CARGO RESUPPLY", stMapTitle);

		string baseDist = (cargo.NearestBaseDist < 999999f) ? $"{cargo.NearestBaseDist / 1000f:F1} km" : "--";
		stSub.normal.textColor = new Color(0.78f, 0.90f, 0.84f);
		GUI.Label(new Rect(r.x + 8f, r.y + 32f, r.width - 16f, 18f), $"BASE: {cargo.NearestBaseName} ({baseDist})", stSub);

		string statusLine = cargo.Active
			? $"UH-90 DELIVERED: {cargo.DeliveredSorties} / {cargo.TotalSorties}"
			: ((sorties > 0) ? $"MISSING: {miss}/{tot}  ->  {sorties} UH-90" : "AMMO & RESERVES: 100% FULL");
		stSub.normal.textColor = cargo.Active ? new Color(1f, 0.85f, 0.35f) : new Color(0.72f, 0.86f, 0.82f);
		GUI.Label(new Rect(r.x + 8f, r.y + 52f, r.width - 16f, 18f), statusLine, stSub);

		Rect btnR = new Rect(r.x + 16f, r.y + 82f, r.width - 32f, 36f);
		Color prevBg = GUI.backgroundColor;
		if (cargo.Active)
		{
			GUI.backgroundColor = new Color(0.85f, 0.22f, 0.18f);
			if (GUI.Button(btnR, "ABORT RESUPPLY (RTB)", stMapBtn))
			{
				cargo.AbortResupply();
			}
		}
		else
		{
			GUI.enabled = canStart;
			GUI.backgroundColor = canStart ? new Color(0.20f, 0.72f, 0.42f) : new Color(0.32f, 0.36f, 0.34f);
			string label = canStart ? $"CARGO RESUPPLY ({sorties} UH-90)" : reason;
			if (GUI.Button(btnR, label, stMapBtn) && canStart)
			{
				cargo.StartResupply();
			}
			GUI.enabled = true;
		}
		GUI.backgroundColor = prevBg;

		stKeys.normal.textColor = new Color(0.55f, 0.70f, 0.64f);
		GUI.Label(new Rect(r.x + 6f, r.y + 124f, r.width - 12f, 18f), "Surfaced & <12 km from friendly base", stKeys);
	}
}
