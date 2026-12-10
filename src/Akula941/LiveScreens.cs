using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Akula941;

public static class LiveScreens
{
	private class Cv
	{
		public int w;

		public int h;

		public Color32[] px;

		public Texture2D tex;

		public Cv(int W, int H)
		{
			w = W;
			h = H;
			px = new Color32[W * H];
			tex = new Texture2D(W, H, (TextureFormat)4, false)
			{
				name = "AK_live",
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1
			};
		}

		public void Clear(Color32 c)
		{
			for (int i = 0; i < px.Length; i++)
			{
				px[i] = c;
			}
		}

		public void P(int x, int y, Color32 c)
		{
			if (x >= 0 && y >= 0 && x < w && y < h)
			{
				px[(h - 1 - y) * w + x] = c;
			}
		}

		public void Fill(int x, int y, int W, int H, Color32 c)
		{
			for (int i = Math.Max(0, y); i < Math.Min(h, y + H); i++)
			{
				for (int j = Math.Max(0, x); j < Math.Min(w, x + W); j++)
				{
					px[(h - 1 - i) * w + j] = c;
				}
			}
		}

		public void Rect(int x, int y, int W, int H, Color32 c, int t = 1)
		{
			Fill(x, y, W, t, c);
			Fill(x, y + H - t, W, t, c);
			Fill(x, y, t, H, c);
			Fill(x + W - t, y, t, H, c);
		}

		public void Line(float x0, float y0, float x1, float y1, Color32 c, int t = 1)
		{
			int num = (int)Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) + 1;
			for (int i = 0; i <= num; i++)
			{
				float num2 = (float)i / (float)num;
				int num3 = (int)Mathf.Lerp(x0, x1, num2);
				int num4 = (int)Mathf.Lerp(y0, y1, num2);
				if (t == 1)
				{
					P(num3, num4, c);
				}
				else
				{
					Fill(num3 - t / 2, num4 - t / 2, t, t, c);
				}
			}
		}

		public void Ring(float cx, float cy, float r, Color32 c)
		{
			int num = Mathf.Max(24, (int)(r * 4f));
			float x = cx + r;
			float y = cy;
			for (int i = 1; i <= num; i++)
			{
				float num2 = (float)i * (float)Math.PI * 2f / (float)num;
				float num3 = cx + Mathf.Cos(num2) * r;
				float num4 = cy + Mathf.Sin(num2) * r;
				Line(x, y, num3, num4, c);
				x = num3;
				y = num4;
			}
		}

		public void Text(int x, int y, string s, Color32 c, int sc = 1)
		{
			if (s == null || Font == null)
			{
				return;
			}
			int num = x;
			for (int i = 0; i < s.Length; i++)
			{
				int num2 = s[i] - 32;
				if (num2 < 0 || num2 >= 95)
				{
					num2 = 31;
				}
				for (int j = 0; j < 14; j++)
				{
					byte b = Font[num2 * 14 + j];
					if (b == 0)
					{
						continue;
					}
					for (int k = 0; k < 8; k++)
					{
						if ((b & (1 << k)) != 0)
						{
							if (sc == 1)
							{
								P(num + k, y + j, c);
							}
							else
							{
								Fill(num + k * sc, y + j * sc, sc, sc, c);
							}
						}
					}
				}
				num += 8 * sc;
			}
		}

		public void Apply()
		{
			tex.SetPixels32(px);
			tex.Apply(false);
		}
	}

	private class Page
	{
		public string name;

		public Cv cv;

		public Action<Cv, SubController> draw;
	}

	private struct Ev
	{
		public string t;

		public string msg;

		public Color32 c;
	}

	private static byte[] Font;

	private static readonly Color32 BG = new Color32((byte)3, (byte)12, (byte)11, byte.MaxValue);

	private static readonly Color32 G = new Color32((byte)90, byte.MaxValue, (byte)160, byte.MaxValue);

	private static readonly Color32 G2 = new Color32((byte)34, (byte)120, (byte)80, byte.MaxValue);

	private static readonly Color32 G3 = new Color32((byte)14, (byte)46, (byte)34, byte.MaxValue);

	private static readonly Color32 AMB = new Color32(byte.MaxValue, (byte)186, (byte)60, byte.MaxValue);

	private static readonly Color32 RED = new Color32(byte.MaxValue, (byte)72, (byte)60, byte.MaxValue);

	private static readonly Color32 CY = new Color32((byte)100, (byte)220, byte.MaxValue, byte.MaxValue);

	private static readonly Color32 WH = new Color32((byte)225, (byte)240, (byte)235, byte.MaxValue);

	private static readonly Color32 BL = new Color32((byte)40, (byte)110, (byte)230, byte.MaxValue);

	private static readonly Color32 LEDBG = new Color32((byte)8, (byte)6, (byte)4, byte.MaxValue);

	private static readonly Color32 LED = new Color32(byte.MaxValue, (byte)150, (byte)30, byte.MaxValue);

	private static readonly Color32 LEDD = new Color32((byte)160, (byte)110, (byte)50, byte.MaxValue);

	private static readonly List<Page> pages = new List<Page>();

	private static bool inited;

	private static int cursor;

	private static SubController last;

	private static readonly List<Ev> events = new List<Ev>();

	private static bool wasSub;

	private static bool wasObst;

	private static bool wasDead;

	private static int lastAmmo = -1;

	private static float lastHp = -1f;

	private static readonly Dictionary<SubController, float> maxHp = new Dictionary<SubController, float>();

	private static readonly List<MountedMissile> mmCache = new List<MountedMissile>();

	private static float mmAt;

	private static readonly List<Unit> units = new List<Unit>();

	private static float unitsAt;

	private static readonly List<Vector3> track = new List<Vector3>();

	private static float trackAt;

	private static void Init()
	{
		inited = true;
		try
		{
			using Stream stream = typeof(Plugin).Assembly.GetManifestResourceStream("Akula941.font8x14.bin");
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			Font = array;
		}
		catch (Exception ex)
		{
			Plugin.Warn("font " + ex.Message);
		}
		Add("scp_attitude", 512, 384, DrawShip);
		Add("scp_depth", 512, 384, DrawDepth);
		Add("eng_propulsion", 512, 384, DrawProp);
		Add("eng_gauges", 512, 384, DrawGauges);
		Add("sys_status", 512, 384, DrawSys);
		Add("pay_Akula", 512, 384, DrawPayload);
		Add("tac_plot", 512, 384, DrawTac);
		Add("nav_chart", 512, 384, DrawNav);
		Add("bal_hull", 512, 384, DrawBallast);
		string[] array2 = new string[7] { "led_depth", "led_ordep", "led_speed", "led_course", "led_rpm", "led_pitch", "led_time" };
		foreach (string text in array2)
		{
			string n = text;
			Add(n, 256, 80, (Cv c, SubController s) =>
			{
				DrawLed(c, s, n);
			});
		}
		Plugin.Log.LogInfo((object)$"live displays: {pages.Count} pages bound");
	}

	private static void Add(string page, int w, int h, Action<Cv, SubController> draw)
	{
		Pack pack = Plugin.pack;
		if (pack == null)
		{
			return;
		}
		Cv cv = new Cv(w, h);
		int num = 0;
		for (int i = 0; i < pack.mats.Count; i++)
		{
			if (!(pack.mats[i].name != "HC8_" + page))
			{
				Material mat = pack.GetMat(i);
				mat.SetTexture("_BaseMap", (Texture)(object)cv.tex);
				mat.SetTexture("_MainTex", (Texture)(object)cv.tex);
				mat.SetTexture("_EmissionMap", (Texture)(object)cv.tex);
				num++;
			}
		}
		if (num != 0)
		{
			pages.Add(new Page
			{
				name = page,
				cv = cv,
				draw = draw
			});
		}
	}

	public static void Drive(SubController s)
	{
		if (!inited)
		{
			Init();
		}
		if (pages.Count == 0 || (Object)(object)s == (Object)null)
		{
			return;
		}
		if ((Object)(object)s != (Object)(object)last)
		{
			last = s;
			track.Clear();
			events.Clear();
			Event("SYSTEMS ONLINE", G);
		}
		Watch(s);
		Page page = pages[cursor % pages.Count];
		cursor++;
		try
		{
			page.draw(page.cv, s);
			page.cv.Apply();
		}
		catch (Exception ex)
		{
			Plugin.WarnOnce("display " + page.name + ": " + ex.Message);
		}
	}

	private static void Event(string msg, Color32 c)
	{
		events.Insert(0, new Ev
		{
			t = DateTime.Now.ToString("HH:mm:ss"),
			msg = msg,
			c = c
		});
		if (events.Count > 9)
		{
			events.RemoveAt(events.Count - 1);
		}
	}

	private static void Watch(SubController s)
	{
		if (s.Submerged != wasSub)
		{
			Event(s.Submerged ? "DIVE - ALL SILO HATCHES SHUT" : "SURFACE - WEAPONS FREE", s.Submerged ? CY : G);
			wasSub = s.Submerged;
		}
		if (s.obstacleAhead != wasObst)
		{
			if (s.obstacleAhead)
			{
				Event($"OBSTACLE AHEAD {s.obstacleDist:F0} m", RED);
			}
			wasObst = s.obstacleAhead;
		}
		bool disabled = ((Unit)s.aircraft).disabled;
		if (disabled != wasDead)
		{
			if (disabled)
			{
				Event("ABANDON SHIP", RED);
			}
			wasDead = disabled;
		}
		int num = CountRounds(s, out var _, out var _);
		if (lastAmmo >= 0 && num < lastAmmo)
		{
			Event("WEAPON AWAY", AMB);
		}
		lastAmmo = num;
		float num2 = Hp(s);
		if (lastHp >= 0f && num2 < lastHp - 0.5f)
		{
			Event($"HULL DAMAGE - {num2:F0} %", RED);
		}
		lastHp = num2;
	}

	private static float Hp(SubController s)
	{
		try
		{
			UnitPart component = ((Component)s).GetComponent<UnitPart>();
			if ((Object)(object)component == (Object)null)
			{
				return 100f;
			}
			if (!maxHp.TryGetValue(s, out var value) || component.hitPoints > value)
			{
				value = Mathf.Max(1f, component.hitPoints);
				maxHp[s] = value;
			}
			return Mathf.Clamp(component.hitPoints / value * 100f, 0f, 100f);
		}
		catch
		{
			return 100f;
		}
	}

	private static int CountRounds(SubController s, out int silos, out int tubes)
	{
		if (Time.time > mmAt)
		{
			mmAt = Time.time + 1f;
			mmCache.Clear();
			mmCache.AddRange(((Component)s).GetComponentsInChildren<MountedMissile>(true));
		}
		silos = 0;
		tubes = 0;
		foreach (MountedMissile item in mmCache)
		{
			if (!((Object)(object)item == (Object)null) && !R.Get<bool>(item, "fired"))
			{
				if (((Object)item).name.StartsWith("aksilo_"))
				{
					silos++;
				}
				else if (((Object)item).name.StartsWith("aktube_") || ((Object)item).name.StartsWith("akmast_"))
				{
					tubes++;
				}
			}
		}
		return silos + tubes;
	}

	private static void Frame(Cv c, string title, Color32 col)
	{
		c.Clear(BG);
		c.Fill(0, 0, c.w, 20, new Color32((byte)8, (byte)34, (byte)28, byte.MaxValue));
		c.Text(6, 3, title, col);
		c.Text(c.w - 72, 3, DateTime.Now.ToString("HH:mm:ss"), G2);
		c.Rect(0, 0, c.w, c.h, G2);
	}

	private static void Bar(Cv c, int x, int y, int w, int h, float v, Color32 col, string label, string val)
	{
		c.Text(x, y + (h - 14) / 2, label, WH);
		int num = x + 110;
		c.Rect(num, y, w, h, G2);
		c.Fill(num + 2, y + 2, (int)((float)(w - 4) * Mathf.Clamp01(v)), h - 4, col);
		c.Text(num + w + 6, y + (h - 14) / 2, val, col);
	}

	private static void Gauge(Cv c, float cx, float cy, float r, float v, string label, string val, Color32 col)
	{
		for (int i = 0; i <= 30; i++)
		{
			float num = (float)Math.PI / 180f * (225f - (float)i * 9f);
			c.P((int)(cx + Mathf.Cos(num) * r), (int)(cy - Mathf.Sin(num) * r), G2);
			if (i % 3 == 0)
			{
				c.Line(cx + Mathf.Cos(num) * r * 0.85f, cy - Mathf.Sin(num) * r * 0.85f, cx + Mathf.Cos(num) * r, cy - Mathf.Sin(num) * r, G2);
			}
		}
		float num2 = (float)Math.PI / 180f * (225f - Mathf.Clamp01(v) * 270f);
		c.Line(cx, cy, cx + Mathf.Cos(num2) * r * 0.8f, cy - Mathf.Sin(num2) * r * 0.8f, col, 3);
		c.Fill((int)cx - 3, (int)cy - 3, 6, 6, col);
		c.Text((int)(cx - (float)(label.Length * 4)), (int)(cy + r * 0.35f), label, WH);
		c.Text((int)(cx - (float)(val.Length * 4)), (int)(cy + r * 0.35f + 15f), val, col);
	}

	private static float Heading(SubController s)
	{
		Vector3 forward = ((Component)s).transform.forward;
		return (Mathf.Atan2(forward.x, forward.z) * 57.29578f + 360f) % 360f;
	}

	private static float Pitch(SubController s)
	{
		return 0f - Mathf.DeltaAngle(0f, ((Component)s).transform.eulerAngles.x);
	}

	private static float Roll(SubController s)
	{
		return Mathf.DeltaAngle(0f, ((Component)s).transform.eulerAngles.z);
	}

	private static string Mode(SubController s)
	{
		if (!((Unit)s.aircraft).disabled)
		{
			if (!s.Submerged)
			{
				if (!s.FullySurfaced)
				{
					return "SURFACING";
				}
				return "SURFACED";
			}
			return "SUBMERGED";
		}
		return "ABANDONED";
	}

	private static void DrawShip(Cv c, SubController s)
	{
		Frame(c, "SHIP CONTROL  -  ATTITUDE / DEPTH", G);
		float num = Heading(s);
		float num2 = Pitch(s);
		float num3 = Roll(s);
		float num4 = 150f;
		float num5 = 170f;
		float num6 = 110f;
		for (int i = (int)(num5 - num6); (float)i <= num5 + num6; i++)
		{
			for (int j = (int)(num4 - num6); (float)j <= num4 + num6; j++)
			{
				float num7 = (float)j - num4;
				float num8 = (float)i - num5;
				if (!(num7 * num7 + num8 * num8 > num6 * num6))
				{
					float num9 = num3 * ((float)Math.PI / 180f);
					float num10 = (0f - num7) * Mathf.Sin(num9) + num8 * Mathf.Cos(num9) - num2 * 4f;
					c.P(j, i, (num10 < 0f) ? new Color32((byte)10, (byte)50, (byte)80, byte.MaxValue) : new Color32((byte)45, (byte)32, (byte)14, byte.MaxValue));
				}
			}
		}
		c.Ring(num4, num5, num6, G);
		for (int k = -20; k <= 20; k += 5)
		{
			float num11 = num5 + ((float)k + num2) * 4f;
			int num12 = ((k % 10 == 0) ? 40 : 20);
			if (Mathf.Abs(num11 - num5) < num6 - 10f)
			{
				c.Line(num4 - (float)num12, num11, num4 + (float)num12, num11, WH);
			}
		}
		c.Line(num4 - 70f, num5, num4 - 25f, num5, AMB, 3);
		c.Line(num4 + 25f, num5, num4 + 70f, num5, AMB, 3);
		c.Fill((int)num4 - 3, (int)num5 - 3, 6, 6, AMB);
		c.Text(40, 290, $"PITCH {num2:+0.0;-0.0}  ROLL {num3:+0.0;-0.0}", G);
		c.Rect(20, 318, 270, 26, G2);
		for (int l = -60; l <= 60; l += 5)
		{
			_ = (num + (float)l + 360f) % 360f;
			float num13 = 155f + ((float)l - (num - Mathf.Floor(num / 5f) * 5f)) * 2.1f;
			if (!(num13 < 22f) && !(num13 > 288f))
			{
				Mathf.Round(num / 5f);
				c.Line(num13, 318f, num13, 326f, G);
			}
		}
		c.Fill(153, 312, 4, 8, AMB);
		c.Text(118, 330, $"HDG {num:000.0}", AMB);
		float num14 = Mathf.Max(0f, s.DeckDepth);
		int num15 = 300;
		c.Rect(num15, 28, 70, 316, G2);
		for (int m = -6; m <= 6; m++)
		{
			float num16 = Mathf.Round(num14 / 10f) * 10f + (float)m * 10f;
			if (!(num16 < 0f))
			{
				float num17 = 186f + (num16 - num14) * 2.4f;
				if (!(num17 < 32f) && !(num17 > 340f))
				{
					c.Line(num15, num17, num15 + 10, num17, G);
					c.Text(num15 + 14, (int)num17 - 7, ((int)num16).ToString().PadLeft(4), G);
				}
			}
		}
		if (s.Submerged)
		{
			float num18 = 186f + (s.depth - num14) * 2.4f;
			if (num18 > 32f && num18 < 340f)
			{
				c.Line(num15 - 6, num18, num15 + 70, num18, CY, 2);
				c.Text(num15 - 4, (int)num18 + 3, "ORD", CY);
			}
		}
		c.Fill(num15 + 2, 176, 66, 20, BG);
		c.Rect(num15 + 2, 176, 66, 20, AMB, 2);
		c.Text(num15 + 8, 179, $"{num14:F0} m", AMB);
		int num19 = 380;
		c.Rect(num19, 28, 126, 316, G2);
		string[,] array = new string[9, 2]
		{
			{
				"MODE",
				Mode(s)
			},
			{
				"SPEED",
				$"{s.Speed * 1.944f:F1} kn"
			},
			{
				"THROT",
				$"{s.throttleCmd * 100f:F0} %"
			},
			{
				"RUDDER",
				string.Format("{0} {1:F0}", (s.steerCmd < 0f) ? "L" : "R", Mathf.Abs(s.steerCmd * 25f))
			},
			{
				"V/S",
				$"{s.VertSpeed:+0.0;-0.0} m/s"
			},
			{
				"ORD DP",
				s.Submerged ? $"{s.depth:F0} m" : "--"
			},
			{
				"KEEL",
				(s.bottomClear < 900f) ? $"{s.bottomClear:F0} m" : "DEEP"
			},
			{
				"SHAFT",
				$"{s.Rpm:F0} RPM"
			},
			{ "TEST DP", "320 m" }
		};
		for (int n = 0; n < array.GetLength(0); n++)
		{
			c.Text(num19 + 6, 36 + n * 34, array[n, 0], WH);
			c.Text(num19 + 6, 52 + n * 34, array[n, 1], n switch
			{
				8 => RED, 
				0 => s.Submerged ? CY : G, 
				_ => G, 
			});
		}
		c.Text(20, 356, s.obstacleAhead ? $"!! OBSTACLE AHEAD {s.obstacleDist:F0} m - RISE !!" : "DEPTH Q/E   RUDDER A/D   G DIVE/SURFACE", s.obstacleAhead ? RED : G2);
	}

	private static void DrawDepth(Cv c, SubController s)
	{
		Frame(c, "DEPTH / TRIM  HISTORY  (15 min)", CY);
		int num = 14;
		int num2 = 30;
		int num3 = 340;
		int num4 = 240;
		c.Rect(num, num2, num3, num4, G2);
		float num5 = 60f;
		foreach (float item in s.depthLog)
		{
			num5 = Mathf.Max(num5, item + 20f);
		}
		num5 = Mathf.Max(num5, s.depth + 20f);
		num5 = Mathf.Ceil(num5 / 50f) * 50f;
		for (int i = 0; i <= 5; i++)
		{
			int num6 = num2 + i * num4 / 5;
			c.Line(num, num6, num + num3, num6, G3);
			c.Text(num + 2, num6 + 1, $"{num5 * (float)i / 5f:F0}", G2);
		}
		List<float> depthLog = s.depthLog;
		float num7 = -1f;
		float y = -1f;
		for (int j = 0; j < depthLog.Count; j++)
		{
			float num8 = (float)(num + num3) - (float)(depthLog.Count - 1 - j) * ((float)num3 / 90f);
			float num9 = (float)num2 + depthLog[j] / num5 * (float)num4;
			if (num7 >= 0f)
			{
				c.Line(num7, y, num8, num9, G, 2);
			}
			num7 = num8;
			y = num9;
		}
		if (s.Submerged)
		{
			float num10 = (float)num2 + s.depth / num5 * (float)num4;
			c.Line(num, num10, num + num3, num10, CY);
			c.Text(num + num3 - 90, (int)num10 - 15, $"ORD {s.depth:F0}", CY);
		}
		float num11 = Mathf.Clamp01((s.DeckDepth + 0.5f) / 12f);
		c.Rect(366, 30, 136, 240, G2);
		c.Text(372, 34, "MAIN BALLAST", WH);
		for (int k = 0; k < 4; k++)
		{
			int num12 = 372 + k * 32;
			c.Rect(num12, 56, 26, 180, G2);
			int num13 = (int)(176f * num11);
			c.Fill(num12 + 2, 234 - num13, 22, num13, BL);
			c.Text(num12 + 1, 240, $"{k + 1}", WH);
		}
		c.Text(14, 284, $"DEPTH {Mathf.Max(0f, s.DeckDepth):F1} m    V/S {s.VertSpeed:+0.0;-0.0} m/s", G);
		c.Text(14, 304, "KEEL CLEARANCE " + ((s.bottomClear < 900f) ? (s.bottomClear.ToString("F0") + " m") : "DEEP WATER"), (s.bottomClear < 15f) ? RED : G);
		c.Text(14, 324, $"HP AIR {(s.Submerged ? 238 : 245)} bar    TRIM {Pitch(s):+0.0;-0.0} deg", WH);
		c.Text(14, 350, s.Submerged ? "AUTO DEPTH HOLD ENGAGED" : "SURFACED - BALLAST BLOWN", s.Submerged ? CY : G);
	}

	private static void DrawProp(Cv c, SubController s)
	{
		Frame(c, "PROPULSION PLANT", AMB);
		float num = Mathf.Clamp01(Mathf.Abs(s.Speed) / 17f);
		float throttleCmd = s.throttleCmd;
		float num2 = 0.18f + 0.82f * Mathf.Max(num, throttleCmd);
		string[] array = new string[10] { "REACTOR 1", "REACTOR 2", "STEAM", "TURBINE 1", "TURBINE 2", "SHAFT L", "SHAFT R", "T-HOT", "COOLANT", "BATTERY" };
		float[] array2 = new float[10]
		{
			num2,
			num2 * 0.98f,
			num2 * 0.95f,
			num2 * 0.9f,
			num2 * 0.9f,
			s.Rpm / 160f,
			s.Rpm / 160f * 0.99f,
			0.55f + num2 * 0.25f,
			0.35f + num2 * 0.15f,
			0.88f
		};
		string[] array3 = new string[10]
		{
			$"{num2 * 100f:F0} %",
			$"{num2 * 98f:F0} %",
			$"{num2 * 64f:F0} bar",
			$"{num2 * 4800f:F0} rpm",
			$"{num2 * 4790f:F0} rpm",
			$"{s.Rpm:F0} rpm",
			$"{s.Rpm * 0.99f:F0} rpm",
			$"{290f + num2 * 30f:F0} C",
			$"{11f + num2 * 9f:F0} C",
			"88 %"
		};
		for (int i = 0; i < array.Length; i++)
		{
			Bar(c, 12, 30 + i * 30, 270, 20, array2[i], (i >= 7) ? CY : ((array2[i] > 0.92f) ? AMB : G), array[i], array3[i]);
		}
		Cv cv = c;
		string text;
		if (throttleCmd > 0.95f)
		{
			text = "FLANK";
		}
		else if (throttleCmd > 0.6f)
		{
			text = "FULL";
		}
		else if (throttleCmd > 0.3f)
		{
			text = "HALF";
		}
		else
		{
			text = ((throttleCmd > 0.02f) ? "SLOW" : "STOP");
		}
		Cv cv2 = cv;
		string arg = text;
		object arg2 = s.Speed * 1.944f;
		string arg3;
		if (num > 0.6f)
		{
			arg3 = "HIGH";
		}
		else
		{
			arg3 = ((num > 0.3f) ? "MED" : "LOW");
		}
		cv2.Text(12, 340, $"ORDER {arg}   SPEED {arg2:F1} kn   NOISE {arg3}", WH);
	}

	private static void DrawGauges(Cv c, SubController s)
	{
		Frame(c, "MAIN ENGINES  -  GAUGES", AMB);
		float num = Mathf.Clamp01(Mathf.Abs(s.Speed) / 17f);
		float num2 = 0.18f + 0.82f * Mathf.Max(num, s.throttleCmd);
		Gauge(c, 90f, 110f, 70f, s.Rpm / 160f, "SHAFT L", $"{s.Rpm:F0}", G);
		Gauge(c, 256f, 110f, 70f, s.Rpm / 160f, "SHAFT R", $"{s.Rpm:F0}", G);
		Gauge(c, 422f, 110f, 70f, Mathf.Abs(s.Speed) / 20f, "SPEED kn", $"{Mathf.Abs(s.Speed) * 1.944f:F1}", CY);
		Gauge(c, 90f, 280f, 70f, num2, "REACTOR %", $"{num2 * 100f:F0}", (num2 > 0.92f) ? AMB : G);
		Gauge(c, 256f, 280f, 70f, Mathf.Max(0f, s.DeckDepth) / 320f, "DEPTH m", $"{Mathf.Max(0f, s.DeckDepth):F0}", CY);
		Gauge(c, 422f, 280f, 70f, 0.5f + s.VertSpeed / 8f, "V/S m/s", $"{s.VertSpeed:+0.0;-0.0}", G);
	}

	private static void DrawSys(Cv c, SubController s)
	{
		Frame(c, "SYSTEMS STATUS  /  ALARMS", WH);
		CountRounds(s, out var silos, out var tubes);
		float num = Hp(s);
		(string, string, Color32)[] array = new (string, string, Color32)[12]
		{
			("HULL", $"{num:F0} %", (num > 70f) ? G : ((num > 35f) ? AMB : RED)),
			("REACTORS", "ONLINE", G),
			("DIVING", s.Submerged ? "SUBMERGED" : "SURFACED", s.Submerged ? CY : G),
			("SILOS", $"{silos}/30", (silos > 0) ? G : AMB),
			("TUBES", $"{tubes}/8 +{s.torpReserve}", (tubes > 0) ? G : AMB),
			("SILO SAFETY", s.FullySurfaced ? "FREE" : "SAFE", s.FullySurfaced ? AMB : CY),
			("MASTS", (s.mastT > 0.9f) ? "UP" : ((s.mastT < 0.1f) ? "DOWN" : "MOVING"), (s.mastT > 0.9f) ? G : CY),
			("RADAR SIG", (s.DeckDepth > 4f) ? "NONE" : "HIGH", (s.DeckDepth > 4f) ? G : AMB),
			("SONAR", "ACTIVE", G),
			("NAV", "INS OK", G),
			("SEA BED", (s.bottomClear < 900f) ? $"{s.bottomClear:F0} m" : "DEEP", (s.bottomClear < 15f) ? RED : G),
			("AHEAD", s.obstacleAhead ? $"{s.obstacleDist:F0} m" : "CLEAR", s.obstacleAhead ? RED : G)
		};
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = 8 + i % 4 * 126;
			int num3 = 26 + i / 4 * 52;
			(string, string, Color32) tuple = array[i];
			c.Fill(num2, num3, 120, 46, new Color32((byte)(tuple.Item3.r / 9), (byte)(tuple.Item3.g / 9), (byte)(tuple.Item3.b / 9), byte.MaxValue));
			c.Rect(num2, num3, 120, 46, tuple.Item3, 2);
			c.Text(num2 + 6, num3 + 5, tuple.Item1, WH);
			c.Text(num2 + 6, num3 + 24, tuple.Item2, tuple.Item3);
		}
		c.Rect(8, 186, 496, 190, G2);
		c.Text(14, 190, "EVENTS", CY);
		for (int j = 0; j < events.Count && j < 9; j++)
		{
			c.Text(14, 208 + j * 18, events[j].t, G2);
			c.Text(90, 208 + j * 18, events[j].msg, events[j].c);
		}
	}

	private static void DrawPayload(Cv c, SubController s)
	{
		Frame(c, "SILOS / TUBES / SAIL SAM", CY);
		MountedMissile[] array = new MountedMissile[30];
		MountedMissile[] array2 = new MountedMissile[8];
		int num = 0;
		int num2 = 0;
		foreach (MountedMissile mount in s.Mounts)
		{
			if ((Object)(object)mount == (Object)null)
			{
				continue;
			}
			string name = ((Object)mount).name;
			if (name.StartsWith("aktube_"))
			{
				if (int.TryParse(name.Substring(7), out var result) && result < 8)
				{
					array2[result] = mount;
				}
			}
			else if (name.StartsWith("akmast_"))
			{
				num2++;
				if (!R.Get<bool>(mount, "fired"))
				{
					num++;
				}
			}
			else if (name.StartsWith("aksilo_"))
			{
				int num3 = NearestDoorIndex(s, ((Component)mount).transform.position);
				if (num3 >= 0 && num3 < 30)
				{
					array[num3] = mount;
				}
			}
		}
		for (int i = 0; i < 30; i++)
		{
			int num4 = i % 15;
			int num5 = i / 15;
			int num6 = 8 + num4 * 33;
			int num7 = 40 + num5 * 62;
			MountedMissile val = array[i];
			bool flag = (Object)(object)val != (Object)null && !R.Get<bool>(val, "fired");
			float num8 = ((s.doorT != null && i < s.doorT.Length) ? s.doorT[i] : 0f);
			float num9 = (((Object)(object)val != (Object)null && !flag) ? s.ReloadProgress(val, 12f) : 0f);
			Color32 val2;
			if (num8 > 0.02f)
			{
				val2 = AMB;
			}
			else if (flag)
			{
				val2 = G;
			}
			else
			{
				val2 = (((Object)(object)val == (Object)null) ? G3 : G2);
			}
			c.Fill(num6, num7, 29, 56, new Color32((byte)(val2.r / 10), (byte)(val2.g / 10), (byte)(val2.b / 10), byte.MaxValue));
			c.Rect(num6, num7, 29, 56, val2, 2);
			c.Text(num6 + 3, num7 + 4, $"{num4 + 1 + num5 * 15:00}", WH);
			Cv cv = c;
			int x = num6 + 3;
			int y = num7 + 22;
			string s2;
			if (num8 > 0.97f)
			{
				s2 = "OP";
			}
			else if (num8 > 0.02f)
			{
				s2 = "DR";
			}
			else if (flag)
			{
				s2 = (((Object)(object)((Weapon)val).info != (Object)null && ((Weapon)val).info.shortName.Length >= 2) ? ((Weapon)val).info.shortName.Substring(0, 2) : "RD");
			}
			else
			{
				s2 = (((Object)(object)val == (Object)null) ? "--" : "--");
			}
			cv.Text(x, y, s2, val2);
			if (num8 > 0.02f)
			{
				c.Fill(num6 + 3, num7 + 44, (int)(23f * num8), 6, AMB);
			}
			else if (num9 > 0f && s.AtBase)
			{
				c.Fill(num6 + 3, num7 + 44, (int)(23f * num9), 6, CY);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			c.Rect(5 + j * 165, 26, 165, 140, CY);
			c.Text(9 + j * 165, 27, $"BLOCK {j + 1}", CY);
		}
		for (int k = 0; k < 8; k++)
		{
			int num10 = 8 + k % 4 * 124;
			int num11 = 176 + k / 4 * 50;
			MountedMissile val3 = array2[k];
			bool flag2 = (Object)(object)val3 != (Object)null && !R.Get<bool>(val3, "fired");
			float num12 = (((Object)(object)val3 != (Object)null && !flag2) ? s.ReloadProgress(val3, 20f) : 0f);
			Color32 c2 = (flag2 ? CY : G2);
			c.Rect(num10, num11, 116, 44, c2, 2);
			c.Text(num10 + 6, num11 + 4, $"TUBE {k + 1}", WH);
			Cv cv2 = c;
			int x2 = num10 + 6;
			int y2 = num11 + 22;
			string s3;
			if ((Object)(object)val3 == (Object)null)
			{
				s3 = "--";
			}
			else if (flag2)
			{
				s3 = (((Object)(object)((Weapon)val3).info != (Object)null) ? ((Weapon)val3).info.shortName : "LOADED");
			}
			else
			{
				s3 = ((s.torpReserve > 0 || s.AtBase) ? "RELOAD" : "EMPTY");
			}
			cv2.Text(x2, y2, s3, c2);
			if (num12 > 0f)
			{
				c.Fill(num10 + 60, num11 + 26, (int)(50f * num12), 8, CY);
			}
		}
		c.Text(8, 284, $"TORPEDO RESERVE {s.torpReserve}   SAIL SAM {num}/{num2} (+{s.samReserve})", WH);
		c.Text(8, 304, s.FullySurfaced ? "SILOS: WEAPONS FREE - ONE DOOR PER TRIGGER" : "SILOS: SAFE (SURFACE WITH G)", s.FullySurfaced ? AMB : CY);
		c.Text(8, 324, $"QUEUED LAUNCHES {s.PendingCount}", WH);
		c.Text(8, 344, s.AtBase ? "ALONGSIDE BASE - RELOADING" : "SILO RELOAD: AT BASE / FRIENDLY SHIP", s.AtBase ? CY : G2);
	}

	private static int NearestDoorIndex(SubController s, Vector3 p)
	{
		if (s.doors == null)
		{
			return -1;
		}
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < s.doors.Length; i++)
		{
			if (!((Object)(object)s.doors[i] == (Object)null))
			{
				Vector3 val = s.doors[i].position - p;
				val.y = 0f;
				if (val.sqrMagnitude < num)
				{
					num = val.sqrMagnitude;
					result = i;
				}
			}
		}
		return result;
	}

	private static void DrawTac(Cv c, SubController s)
	{
		Frame(c, "TACTICAL PLOT  -  20 km", CY);
		if (Time.time > unitsAt)
		{
			unitsAt = Time.time + 3f;
			units.Clear();
			try
			{
				units.AddRange(Object.FindObjectsOfType<Unit>());
			}
			catch
			{
			}
		}
		float num = 200f;
		float num2 = 200f;
		float num3 = 170f;
		float num4 = num3 / 20000f;
		float[] array = new float[3] { 0.25f, 0.5f, 1f };
		foreach (float num5 in array)
		{
			c.Ring(num, num2, num3 * num5, G3);
		}
		c.Line(num, num2 - num3, num, num2 + num3, G3);
		c.Line(num - num3, num2, num + num3, num2, G3);
		c.Text((int)num + 4, (int)(num2 - num3 * 0.5f) - 14, "10", G2);
		c.Text((int)num + 4, (int)(num2 - num3) - 2, "20", G2);
		float num6 = Heading(s) * ((float)Math.PI / 180f);
		int num7 = 0;
		int num8 = 0;
		List<(float, string, Color32)> list = new List<(float, string, Color32)>();
		foreach (Unit unit in units)
		{
			if ((Object)(object)unit == (Object)null || (Object)(object)unit == (Object)(object)s.aircraft || unit.disabled || unit is Missile)
			{
				continue;
			}
			Vector3 val = ((Component)unit).transform.position - ((Component)s).transform.position;
			Vector2 val2 = new Vector2(val.x, val.z);
			float magnitude = val2.magnitude;
			if (!(magnitude > 20000f))
			{
				float num9 = val.x * Mathf.Cos(num6) - val.z * Mathf.Sin(num6);
				float num10 = val.x * Mathf.Sin(num6) + val.z * Mathf.Cos(num6);
				bool flag = false;
				try
				{
					flag = (Object)(object)unit.NetworkHQ != (Object)null && (Object)(object)unit.NetworkHQ == (Object)(object)((Unit)s.aircraft).NetworkHQ;
				}
				catch
				{
				}
				Color32 val3 = (flag ? CY : RED);
				if (flag)
				{
					num7++;
				}
				else
				{
					num8++;
				}
				int num11 = (int)(num + num9 * num4);
				int num12 = (int)(num2 - num10 * num4);
				if (unit is Aircraft)
				{
					c.Line(num11 - 4, num12 + 3, num11, num12 - 4, val3);
					c.Line(num11, num12 - 4, num11 + 4, num12 + 3, val3);
				}
				else if (unit is Ship)
				{
					c.Rect(num11 - 4, num12 - 3, 9, 7, val3, 2);
				}
				else
				{
					c.Fill(num11 - 2, num12 - 2, 5, 5, val3);
				}
				string item = "?";
				try
				{
					item = (((Object)(object)unit.definition != (Object)null) ? (unit.definition.code ?? unit.unitName) : unit.unitName);
				}
				catch
				{
				}
				list.Add((magnitude, item, val3));
			}
		}
		c.Fill((int)num - 3, (int)num2 - 6, 6, 12, AMB);
		c.Line(num, num2 - 6f, num, num2 - 18f, AMB);
		list.Sort(((float d, string n, Color32 col) a, (float d, string n, Color32 col) b) => a.d.CompareTo(b.d));
		c.Rect(384, 26, 122, 352, G2);
		c.Text(390, 30, "CONTACTS", WH);
		for (int num13 = 0; num13 < list.Count && num13 < 18; num13++)
		{
			(float, string, Color32) tuple = list[num13];
			string text = tuple.Item2 ?? "?";
			if (text.Length > 7)
			{
				text = text.Substring(0, 7);
			}
			c.Text(390, 48 + num13 * 18, $"{text,-7} {tuple.Item1 / 1000f:F1}", tuple.Item3);
		}
		c.Text(10, 360, $"FRIENDLY {num7}   HOSTILE {num8}   HDG {Heading(s):000}", WH);
	}

	private static void DrawNav(Cv c, SubController s)
	{
		Frame(c, "NAVIGATION", CY);
		Vector3 position = ((Component)s).transform.position;
		GlobalPosition val = default;
		try
		{
			val = GlobalPositionExtensions.ToGlobalPosition(position);
		}
		catch
		{
		}
		if (Time.time > trackAt)
		{
			trackAt = Time.time + 5f;
			track.Add(new Vector3(val.x, 0f, val.z));
			if (track.Count > 240)
			{
				track.RemoveAt(0);
			}
		}
		int num = 10;
		int num2 = 28;
		int num3 = 330;
		int num4 = 330;
		c.Rect(num, num2, num3, num4, G2);
		for (int i = 1; i < 6; i++)
		{
			c.Line(num + i * num3 / 6, num2, num + i * num3 / 6, num2 + num4, G3);
			c.Line(num, num2 + i * num4 / 6, num + num3, num2 + i * num4 / 6, G3);
		}
		float num5 = (float)num3 / 12000f;
		Vector3 val2 = new Vector3(val.x, 0f, val.z);
		Vector3 val3 = Vector3.zero;
		bool flag = false;
		foreach (Vector3 item in track)
		{
			Vector3 val4 = item - val2;
			Vector3 val5 = new Vector3((float)(num + num3 / 2) + val4.x * num5, 0f, (float)(num2 + num4 / 2) - val4.z * num5);
			if (flag)
			{
				c.Line(val3.x, val3.z, val5.x, val5.z, AMB, 2);
			}
			val3 = val5;
			flag = true;
		}
		float num6 = Heading(s) * ((float)Math.PI / 180f);
		float num7 = num + num3 / 2;
		float num8 = num2 + num4 / 2;
		c.Line(num7, num8, num7 + Mathf.Sin(num6) * 30f, num8 - Mathf.Cos(num6) * 30f, CY, 2);
		c.Fill((int)num7 - 3, (int)num8 - 3, 7, 7, CY);
		c.Text(num + 4, num2 + num4 - 16, "GRID 2 km   N UP", G2);
		int x = 348;
		string[,] array = new string[8, 2]
		{
			{
				"POS X",
				$"{val.x / 1000f:F2} km"
			},
			{
				"POS Z",
				$"{val.z / 1000f:F2} km"
			},
			{
				"COURSE",
				$"{Heading(s):000.0}"
			},
			{
				"SPEED",
				$"{s.Speed * 1.944f:F1} kn"
			},
			{
				"DEPTH",
				$"{Mathf.Max(0f, s.DeckDepth):F0} m"
			},
			{
				"KEEL",
				(s.bottomClear < 900f) ? $"{s.bottomClear:F0} m" : "DEEP"
			},
			{
				"TRACK",
				$"{track.Count * 5 / 60} min"
			},
			{
				"CLOCK",
				DateTime.Now.ToString("HH:mm")
			}
		};
		for (int j = 0; j < array.GetLength(0); j++)
		{
			c.Text(x, 32 + j * 40, array[j, 0], WH);
			c.Text(x, 48 + j * 40, array[j, 1], CY);
		}
	}

	private static void DrawBallast(Cv c, SubController s)
	{
		Frame(c, "BALLAST & HULL  -  COMPARTMENTS", AMB);
		float num = Mathf.Clamp01((s.DeckDepth + 0.5f) / 12f);
		float num2 = Hp(s);
		c.Rect(20, 60, 472, 120, G, 2);
		string[] array = new string[7] { "TORP", "CTRL", "SILO F", "SILO A", "REACT", "ENG", "AUX" };
		for (int i = 0; i < array.Length; i++)
		{
			int num3 = 26 + i * 66;
			c.Line(num3 + 64, 62f, num3 + 64, 178f, G2);
			c.Text(num3 + 2, 100, array[i], WH);
			Cv cv = c;
			int x = num3 + 2;
			string s2;
			if (num2 > 60f)
			{
				s2 = "DRY";
			}
			else
			{
				s2 = ((i % 3 == 0) ? "LEAK" : "DRY");
			}
			cv.Text(x, 120, s2, (num2 > 60f || i % 3 != 0) ? G : RED);
		}
		for (int j = 0; j < 4; j++)
		{
			int num4 = 20 + j * 124;
			c.Rect(num4, 192, 100, 60, G2);
			int num5 = (int)(56f * num);
			c.Fill(num4 + 2, 250 - num5, 96, num5, BL);
			c.Text(num4 + 4, 256, $"MBT {j + 1} {num * 100f:F0}%", WH);
		}
		c.Text(20, 286, string.Format("VENTS {0}    BLOW {1}    HP AIR {2} bar", s.Submerged ? "OPEN" : "SHUT", s.Submerged ? "READY" : "DONE", s.Submerged ? 238 : 245), WH);
		c.Text(20, 306, $"HULL INTEGRITY {num2:F0} %", (num2 > 70f) ? G : ((num2 > 35f) ? AMB : RED));
		c.Text(20, 326, $"DEPTH {Mathf.Max(0f, s.DeckDepth):F1} m   PRESSURE {1f + Mathf.Max(0f, s.DeckDepth) / 10f:F1} bar", CY);
	}

	private static void DrawLed(Cv c, SubController s, string n)
	{
		c.Clear(LEDBG);
		string s2;
		string s3;
		switch (n)
		{
		case "led_depth":
			s2 = "DEPTH m";
			s3 = $"{Mathf.Max(0f, s.DeckDepth):0000}";
			break;
		case "led_ordep":
			s2 = "ORD DEPTH";
			s3 = (s.Submerged ? $"{s.depth:0000}" : "----");
			break;
		case "led_speed":
			s2 = "SPEED kn";
			s3 = $"{Mathf.Abs(s.Speed) * 1.944f:00.0}";
			break;
		case "led_course":
			s2 = "COURSE";
			s3 = $"{Heading(s):000}";
			break;
		case "led_rpm":
			s2 = "SHAFT RPM";
			s3 = $"{s.Rpm:000}";
			break;
		case "led_pitch":
			s2 = "PITCH";
			s3 = $"{Pitch(s):+0.0;-0.0}";
			break;
		default:
			s2 = "TIME";
			s3 = DateTime.Now.ToString("HHmm");
			break;
		}
		c.Text(8, 4, s2, LEDD);
		c.Text(14, 22, s3, LED, 3);
	}

	static LiveScreens()
	{
	}
}
