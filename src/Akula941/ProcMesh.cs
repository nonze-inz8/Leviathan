using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Akula941;

public static class ProcMesh
{
	public enum Style
	{
		Rocket,
		Sam,
		Cruise,
		Shorad,
		Shell,
		Slbm,
		MirvRv
	}

	public class Fin
	{
		public float rootA;

		public float rootB;

		public float tipA;

		public float tipB;

		public float r0;

		public float span;

		public int count = 4;

		public float phase = 0.5f;
	}

	public class Shape
	{
		public List<Vector2> prof = new List<Vector2>();

		public List<int> acc = new List<int>();

		public int accentFrom = 9999;

		public List<Fin> fins = new List<Fin>();

		public float L;

		public float D;

		public bool cleanBody;
	}

	private static Shader lit;

	private static void P(Shape s, float z, float r, bool accent = false)
	{
		s.prof.Add(new Vector2(z, Mathf.Max(0.001f, r)));
		s.acc.Add(accent ? 1 : 0);
	}

	private static void PD(Shape s, float z, float r)
	{
		s.prof.Add(new Vector2(z, Mathf.Max(0.001f, r)));
		s.acc.Add(2);
	}

	private static void Band(Shape s, float z, float r, float w, float h = 0.012f)
	{
		P(s, z, r);
		P(s, z, r * (1f + h), accent: true);
		P(s, z + w, r * (1f + h), accent: true);
		P(s, z + w, r, accent: true);
	}

	public static Shape MakeShape(float L, float D, Style st)
	{
		Shape s = new Shape
		{
			L = L,
			D = D
		};
		float num = D * 0.5f;
		float z0 = (0f - L) * 0.5f;
		float num2 = L * 0.5f;
		PD(s, z0 + 0.03f * L, 0.001f);
		PD(s, z0 + 0.012f * L, num * 0.35f);
		PD(s, z0, num * 0.62f);
		PD(s, z0 + 0.004f * L, num * 0.86f);
		P(s, z0 + 0.012f * L, num * 0.97f, accent: true);
		P(s, z0 + 0.025f * L, num);
		float num3 = num;
		switch (st)
		{
		case Style.Rocket:
		{
			Band(s, z0 + 0.1f * L, num, 0.012f * L);
			Band(s, z0 + 0.42f * L, num, 0.008f * L, 0.008f);
			Band(s, z0 + 0.7f * L, num, 0.008f * L, 0.008f);
			float num6 = num2 - 0.16f * L;
			P(s, num6 - 0.05f * L, num);
			P(s, num6, num, accent: true);
			for (int j = 1; j <= 10; j++)
			{
				float num7 = (float)j / 10f;
				P(s, num6 + num7 * 0.16f * L, num * Mathf.Sqrt(1f - num7 * num7 * 0.985f), j > 7);
			}
			break;
		}
		case Style.Sam:
		{
			Band(s, z0 + 0.16f * L, num, 0.01f * L);
			Band(s, z0 + 0.48f * L, num, 0.006f * L, 0.008f);
			float num11 = num2 - 0.2f * L;
			P(s, num11 - 0.04f * L, num);
			P(s, num11 - 0.03f * L, num * 1.01f, accent: true);
			P(s, num11, num * 1.01f, accent: true);
			P(s, num11, num, accent: true);
			for (int l = 1; l <= 12; l++)
			{
				float num12 = (float)l / 12f;
				P(s, num11 + num12 * 0.2f * L, num * Mathf.Pow(1f - num12 * num12, 0.62f), accent: true);
			}
			break;
		}
		case Style.Cruise:
		{
			Band(s, z0 + 0.13f * L, num, 0.008f * L);
			Band(s, z0 + 0.55f * L, num, 0.006f * L, 0.006f);
			float z1 = num2 - 0.03f * L;
			P(s, num2 - 0.2f * L, num);
			P(s, z1, num * 0.9f);
			P(s, num2, num * 0.86f, accent: true);
			P(s, num2 - 0.005f * L, num * 0.7f, accent: true);
			P(s, num2 - 0.05f * L, num * 0.6f, accent: true);
			P(s, num2 - 0.045f * L, num * 0.42f, accent: true);
			for (int m = 1; m <= 6; m++)
			{
				float num13 = (float)m / 6f;
				P(s, num2 - 0.045f * L + num13 * 0.085f * L, num * 0.42f * (1f - num13), accent: true);
			}
			break;
		}
		case Style.Shorad:
		{
			Band(s, z0 + 0.12f * L, num, 0.012f * L);
			float num8 = z0 + L * 0.58f;
			P(s, num8 - 0.04f, num);
			P(s, num8, num * 0.92f, accent: true);
			P(s, num8 + 0.01f, num * 0.55f, accent: true);
			num *= 0.55f;
			Band(s, num8 + 0.25f * L * 0.5f, num, 0.01f * L);
			float num9 = num2 - 0.12f * L;
			P(s, num9, num);
			for (int k = 1; k <= 8; k++)
			{
				float num10 = (float)k / 8f;
				P(s, num9 + num10 * 0.12f * L, num * (1f - num10 * 0.96f), k > 5);
			}
			break;
		}
		case Style.Slbm:
		{
			// 3-stage submarine-launched ballistic missile with sabot pads & MIRV shroud
			Band(s, z0 + 0.08f * L, num, 0.025f * L, 0.028f);
			Band(s, z0 + 0.36f * L, num, 0.018f * L, -0.022f);
			Band(s, z0 + 0.64f * L, num, 0.018f * L, -0.022f);
			Band(s, z0 + 0.76f * L, num, 0.02f * L, 0.02f);
			float shStart = z0 + 0.78f * L;
			P(s, shStart - 0.01f * L, num);
			P(s, shStart, num * 1.005f, accent: true);
			float shLen = num2 - shStart;
			for (int j = 1; j <= 14; j++)
			{
				float u = (float)j / 14f;
				float r = num * Mathf.Pow(Mathf.Max(0.001f, 1f - Mathf.Pow(u, 2.25f)), 0.52f);
				P(s, shStart + u * shLen, Mathf.Max(0.06f * num, r), j >= 11);
			}
			// Blunt aerospike / nose cap
			P(s, num2 + 0.015f * L, 0.03f * num, accent: true);
			break;
		}
		case Style.MirvRv:
		{
			s.cleanBody = true;
			// Hypersonic conical reentry vehicle (RV)
			P(s, z0 + 0.04f * L, num * 1.04f, accent: true);
			P(s, z0 + 0.09f * L, num);
			Band(s, z0 + 0.14f * L, num * 0.96f, 0.03f * L, 0.015f);
			for (int j = 1; j <= 12; j++)
			{
				float u = (float)j / 12f;
				float z = Mathf.Lerp(z0 + 0.18f * L, num2, u);
				float r = Mathf.Lerp(num * 0.94f, num * 0.08f, Mathf.Pow(u, 0.92f));
				P(s, z, r, j >= 9);
			}
			break;
		}
		default:
		{
			float num4 = num2 - 0.15f * L;
			P(s, num4, num);
			for (int i = 1; i <= 8; i++)
			{
				float num5 = (float)i / 8f;
				P(s, num4 + num5 * 0.15f * L, num * Mathf.Sqrt(1f - num5 * num5 * 0.98f), accent: true);
			}
			break;
		}
		}
		if (s.prof[s.prof.Count - 1].y > 0.002f)
		{
			P(s, s.prof[s.prof.Count - 1].x, 0.001f, accent: true);
		}
		switch (st)
		{
		case Style.Rocket:
			F(0.02f, 0.11f, 0.03f, 0.1f, num3, D * 0.62f);
			F(0.8f, 0.84f, 0.815f, 0.835f, num3 * 0.98f, D * 0.18f, 4, 0f);
			break;
		case Style.Sam:
			F(0.015f, 0.14f, 0.04f, 0.1f, num3, D * 0.55f);
			F(0.02f, 0.1f, 0.05f, 0.09f, num3, D * 0.35f, 4, 0f);
			break;
		case Style.Cruise:
			F(0.015f, 0.12f, 0.04f, 0.1f, num3, D * 0.5f);
			F(0.4f, 0.56f, 0.47f, 0.54f, num3, D * 0.38f);
			break;
		case Style.Shorad:
			F(0.01f, 0.12f, 0.03f, 0.09f, num3, D * 0.75f);
			F(0.62f, 0.7f, 0.64f, 0.68f, num3 * 0.55f, D * 0.42f);
			F(0.86f, 0.89f, 0.87f, 0.885f, num3 * 0.45f, D * 0.16f, 4, 0f);
			break;
		case Style.Slbm:
			// Low-profile launch-tube guide/stabilizer strakes (fit inside silo)
			F(0.02f, 0.10f, 0.03f, 0.09f, num3 * 0.98f, D * 0.09f, 4, 0.5f);
			break;
		case Style.MirvRv:
			// Tiny spin-stabilizer micro-fins at base
			F(0.02f, 0.10f, 0.03f, 0.08f, num3 * 0.96f, D * 0.14f, 4, 0.5f);
			break;
		}
		return s;
		void F(float a, float b, float ta, float tb, float r0, float span, int cnt = 4, float ph = 0.5f)
		{
			s.fins.Add(new Fin
			{
				rootA = z0 + a * L,
				rootB = z0 + b * L,
				tipA = z0 + ta * L,
				tipB = z0 + tb * L,
				r0 = r0,
				span = span,
				count = cnt,
				phase = ph
			});
		}
	}

	public static Mesh Build(string name, Shape s)
	{
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<Vector2> uvs = new List<Vector2>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		List<int> list5 = new List<int>();
		int num = 33;
		float invL = 1f / Mathf.Max(0.01f, s.L);
		Vector3 val3;
		for (int i = 0; i < s.prof.Count; i++)
		{
			Vector2 val;
			if (i != 0)
			{
				val = ((i == s.prof.Count - 1) ? (s.prof[i] - s.prof[i - 1]) : (s.prof[i + 1] - s.prof[i - 1]));
			}
			else
			{
				val = s.prof[1] - s.prof[0];
			}
			Vector2 val2 = new Vector2(0f - val.y, val.x);
			Vector2 normalized = val2.normalized;
			float vCoord = Mathf.Clamp01((s.prof[i].x + s.L * 0.5f) * invL);
			for (int j = 0; j <= 32; j++)
			{
				float num2 = (float)j * (float)Math.PI * 2f / 32f;
				float num3 = Mathf.Cos(num2);
				float num4 = Mathf.Sin(num2);
				list.Add(new Vector3(num3 * s.prof[i].y, num4 * s.prof[i].y, s.prof[i].x));
				val3 = new Vector3(num3 * normalized.y, num4 * normalized.y, normalized.x);
				list2.Add(val3.normalized);
				uvs.Add(new Vector2((float)j / 32f, vCoord));
			}
		}
		for (int k = 0; k < s.prof.Count - 1; k++)
		{
			List<int> list6;
			if (s.acc[k + 1] == 2)
			{
				list6 = list5;
			}
			else
			{
				list6 = ((s.acc[k + 1] == 1) ? list4 : list3);
			}
			for (int l = 0; l < 32; l++)
			{
				int num5 = k * num + l;
				int item = num5 + 1;
				int num6 = num5 + num;
				int item2 = num6 + 1;
				list6.Add(num5);
				list6.Add(item);
				list6.Add(num6);
				list6.Add(item);
				list6.Add(item2);
				list6.Add(num6);
			}
		}
		float num7 = Mathf.Max(0.008f, s.D * 0.035f);
		foreach (Fin fin in s.fins)
		{
			for (int m = 0; m < fin.count; m++)
			{
				float num8 = ((float)m + fin.phase) * (float)Math.PI * 2f / (float)fin.count;
				Vector3 val4 = new Vector3(Mathf.Cos(num8), Mathf.Sin(num8), 0f);
				Vector3 val5 = val4 * fin.r0 + Vector3.forward * fin.rootA;
				Vector3 val6 = val4 * fin.r0 + Vector3.forward * fin.rootB;
				Vector3 val7 = val4 * (fin.r0 + fin.span) + Vector3.forward * fin.tipA;
				Vector3 val8 = val4 * (fin.r0 + fin.span) + Vector3.forward * fin.tipB;
				val3 = Vector3.Cross(Vector3.forward, val4);
				Vector3 val9 = val3.normalized * num7 * 0.5f;
				Vector3 val10 = val9 * 0.45f;
				Quad(list, list2, list3, val5 + val9, val6 + val9, val8 + val10, val7 + val10);
				Quad(list, list2, list3, val5 - val9, val7 - val10, val8 - val10, val6 - val9);
				Quad(list, list2, list3, val7 + val10, val8 + val10, val8 - val10, val7 - val10);
				Quad(list, list2, list3, val6 + val9, val6 - val9, val8 - val10, val8 + val10);
				Quad(list, list2, list3, val5 - val9, val5 + val9, val7 + val10, val7 - val10);
			}
		}
		if (!s.cleanBody)
		{
		float num9 = s.D * 0.5f;
		float num10 = (0f - s.L) * 0.5f + s.L * 0.12f;
		float num11 = s.L * 0.5f - s.L * 0.24f;
		float num12 = Mathf.Max(0.02f, s.D * 0.08f);
		float num13 = Mathf.Max(0.012f, s.D * 0.05f);
		if (num11 > num10)
		{
			Vector3 val11 = new Vector3(0f - num12, num9 * 0.96f, num10);
			Vector3 val12 = new Vector3(num12, num9 * 0.96f, num10);
			Vector3 val13 = new Vector3(0f - num12, num9 * 0.96f, num11);
			Vector3 val14 = new Vector3(num12, num9 * 0.96f, num11);
			Vector3 val15 = new Vector3(0f, num13 + num9 * 0.04f, 0f);
			Quad(list, list2, list4, val11 + val15, val13 + val15, val14 + val15, val12 + val15);
			Quad(list, list2, list4, val11, val13, val13 + val15, val11 + val15);
			Quad(list, list2, list4, val12, val12 + val15, val14 + val15, val14);
			Quad(list, list2, list4, val11, val11 + val15, val12 + val15, val12);
			Quad(list, list2, list4, val13, val14, val14 + val15, val13 + val15);
		}
		float num14 = s.D * 0.5f;
		float[] array = new float[2] { 0.3f, 0.62f };
		foreach (float num15 in array)
		{
			float num16 = (0f - s.L) * 0.5f + s.L * num15;
			float num17 = Mathf.Max(0.02f, s.D * 0.07f);
			float num18 = Mathf.Max(0.02f, s.D * 0.08f);
			float num19 = Mathf.Max(0.05f, s.D * 0.25f);
			Vector3 val16 = new Vector3(0f, num14 * 0.97f, num16);
			Box(list, list2, list4, val16 + new Vector3(0f, num18 * 0.5f, 0f), new Vector3(num17, num18, num19));
		}
		array = new float[2] { 0.45f, 0.72f };
		foreach (float num20 in array)
		{
			float num21 = (0f - s.L) * 0.5f + s.L * num20;
			float num22 = Mathf.Max(0.03f, s.D * 0.14f);
			float num23 = Mathf.Max(0.06f, s.D * 0.3f);
			Vector3 val17 = new Vector3(0f, (0f - num14) * 0.97f, num21 - num23 * 0.5f);
			Vector3 val18 = new Vector3(0f, (0f - num14) * 0.97f, num21 + num23 * 0.3f);
			Vector3 val19 = new Vector3(0f, (0f - num14) * 0.97f - num22, num21 - num23 * 0.3f);
			Vector3 val20 = new Vector3(Mathf.Max(0.004f, s.D * 0.012f), 0f, 0f);
			Quad(list, list2, list4, val17 + val20, val19 + val20, val18 + val20, val18 + val20);
			Quad(list, list2, list4, val17 - val20, val18 - val20, val19 - val20, val19 - val20);
		}
		Box(list, list2, list4, new Vector3(0f, (0f - num14) * 0.96f, (0f - s.L) * 0.5f + s.L * 0.2f), new Vector3(s.D * 0.35f, Mathf.Max(0.01f, s.D * 0.03f), s.D * 0.5f));
		}
		while (uvs.Count < list.Count)
		{
			Vector3 v = list[uvs.Count];
			uvs.Add(new Vector2(0.5f, Mathf.Clamp01((v.z + s.L * 0.5f) * invL)));
		}
		Mesh val21 = new Mesh
		{
			name = name
		};
		if (list.Count > 65000)
		{
			val21.indexFormat = (IndexFormat)1;
		}
		val21.SetVertices(list);
		val21.SetNormals(list2);
		val21.SetUVs(0, uvs);
		val21.subMeshCount = 3;
		val21.SetTriangles(list3, 0);
		val21.SetTriangles(list4, 1);
		val21.SetTriangles(list5, 2);
		val21.RecalculateBounds();
		return val21;
	}

	private static void Box(List<Vector3> v, List<Vector3> n, List<int> t, Vector3 c, Vector3 sz)
	{
		Vector3 val = sz * 0.5f;
		Vector3 val2 = new Vector3(val.x, 0f, 0f);
		Vector3 val3 = new Vector3(0f, val.y, 0f);
		Vector3 val4 = new Vector3(0f, 0f, val.z);
		Quad(v, n, t, c + val3 - val2 - val4, c + val3 - val2 + val4, c + val3 + val2 + val4, c + val3 + val2 - val4);
		Quad(v, n, t, c + val2 - val3 - val4, c + val2 + val3 - val4, c + val2 + val3 + val4, c + val2 - val3 + val4);
		Quad(v, n, t, c - val2 - val3 - val4, c - val2 - val3 + val4, c - val2 + val3 + val4, c - val2 + val3 - val4);
		Quad(v, n, t, c - val4 - val2 - val3, c - val4 - val2 + val3, c - val4 + val2 + val3, c - val4 + val2 - val3);
		Quad(v, n, t, c + val4 - val2 - val3, c + val4 + val2 - val3, c + val4 + val2 + val3, c + val4 - val2 + val3);
	}

	private static void Quad(List<Vector3> v, List<Vector3> n, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
	{
		Vector3 val = Vector3.Cross(b - a, c - a);
		Vector3 normalized = val.normalized;
		int count = v.Count;
		v.Add(a);
		v.Add(b);
		v.Add(c);
		v.Add(d);
		n.Add(normalized);
		n.Add(normalized);
		n.Add(normalized);
		n.Add(normalized);
		t.Add(count);
		t.Add(count + 1);
		t.Add(count + 2);
		t.Add(count);
		t.Add(count + 2);
		t.Add(count + 3);
	}

	public static Mesh Missile(string name, float L, float D, Style st)
	{
		return Build(name, MakeShape(L, D, st));
	}

	public static Material Paint(Color c, float smooth = 0.25f)
	{
		if ((Object)(object)lit == (Object)null)
		{
			lit = Shader.Find("Universal Render Pipeline/Lit");
		}
		Material val = new Material(lit);
		val.SetColor("_BaseColor", c);
		val.SetColor("_Color", c);
		val.SetFloat("_Smoothness", Mathf.Min(smooth, 0.3f));
		val.SetFloat("_Metallic", 0f);
		val.SetFloat("_EnvironmentReflections", 0f);
		val.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
		val.SetFloat("_Cull", 0f);
		return val;
	}

	public static Material PaintTextured(Texture2D tex, float smooth = 0.28f, float metallic = 0.12f)
	{
		if ((Object)(object)lit == (Object)null)
		{
			lit = Shader.Find("Universal Render Pipeline/Lit");
		}
		Material val = new Material(lit);
		val.SetColor("_BaseColor", Color.white);
		val.SetColor("_Color", Color.white);
		val.SetTexture("_BaseMap", (Texture)(object)tex);
		val.SetTexture("_MainTex", (Texture)(object)tex);
		val.SetFloat("_Smoothness", Mathf.Min(smooth, 0.35f));
		val.SetFloat("_Metallic", metallic);
		val.SetFloat("_EnvironmentReflections", 0f);
		val.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
		val.SetFloat("_Cull", 0f);
		return val;
	}

	public static Texture2D SlbmTexture(bool nuclear)
	{
		int w = 256;
		int h = 512;
		Texture2D tex = new Texture2D(w, h, (TextureFormat)4, true)
		{
			name = nuclear ? "LV_BL94N_tex" : "LV_BL94_tex",
			wrapMode = (TextureWrapMode)0,
			filterMode = (FilterMode)1
		};
		Color32[] px = new Color32[w * h];
		Color baseCol = nuclear ? new Color(0.16f, 0.17f, 0.19f) : new Color(0.20f, 0.23f, 0.21f);
		Color stage2Col = nuclear ? new Color(0.19f, 0.20f, 0.22f) : new Color(0.24f, 0.27f, 0.24f);
		Color noseCol = nuclear ? new Color(0.13f, 0.13f, 0.15f) : new Color(0.28f, 0.30f, 0.27f);
		Color ringCol = new Color(0.42f, 0.44f, 0.46f);
		Color seamCol = new Color(0.08f, 0.09f, 0.09f);
		for (int y = 0; y < h; y++)
		{
			float v = (float)y / (float)(h - 1);
			for (int x = 0; x < w; x++)
			{
				float u = (float)x / (float)w;
				Color c = (v < 0.36f) ? baseCol : ((v < 0.78f) ? stage2Col : noseCol);
				// Subtle hull panel weathering
				float grain = (Mathf.PerlinNoise(u * 24f, v * 48f) - 0.5f) * 0.035f;
				c = new Color(Mathf.Clamp01(c.r + grain), Mathf.Clamp01(c.g + grain), Mathf.Clamp01(c.b + grain));
				// Longitudinal panel seams (4 quadrants)
				if (x % 64 == 0 || x % 64 == 1)
				{
					c = Color.Lerp(c, seamCol, 0.55f);
				}
				// Horizontal weld lines
				if (y % 42 == 0)
				{
					c = Color.Lerp(c, seamCol, 0.4f);
				}
				// Interstage metallic separation rings
				if (Mathf.Abs(v - 0.36f) < 0.012f || Mathf.Abs(v - 0.64f) < 0.012f || Mathf.Abs(v - 0.775f) < 0.012f)
				{
					c = ringCol;
				}
				// Sabot shock-absorber pads near tail
				if (v > 0.075f && v < 0.115f)
				{
					c = new Color(0.10f, 0.10f, 0.11f);
				}
				// Telemetry roll pattern on stage 1
				if (v > 0.24f && v < 0.285f)
				{
					bool blk = (((int)(u * 8f) + (int)((v - 0.24f) * 44f)) & 1) == 0;
					c = blk ? new Color(0.84f, 0.85f, 0.82f) : new Color(0.11f, 0.11f, 0.12f);
				}
				// Warhead / MIRV bus hazard markings
				if (nuclear)
				{
					// Yellow/black diagonal hazard band around MIRV bus
					if (v > 0.70f && v < 0.745f)
					{
						float stripe = (u * 12f + v * 18f) % 1f;
						c = (stripe < 0.5f) ? new Color(0.88f, 0.74f, 0.12f) : new Color(0.09f, 0.09f, 0.10f);
					}
					// Crimson strategic warhead ring on nose shroud
					if (v > 0.85f && v < 0.885f)
					{
						c = new Color(0.76f, 0.16f, 0.12f);
					}
				}
				else
				{
					// Conventional high-explosive amber-orange identification band
					if (v > 0.70f && v < 0.735f)
					{
						c = new Color(0.82f, 0.48f, 0.14f);
					}
					// White naval tactical ring on nose shroud
					if (v > 0.85f && v < 0.875f)
					{
						c = new Color(0.78f, 0.80f, 0.76f);
					}
				}
				// Dark carbon nose cap
				if (v > 0.94f)
				{
					c = new Color(0.08f, 0.08f, 0.09f);
				}
				px[y * w + x] = (Color32)c;
			}
		}
		tex.SetPixels32(px);
		tex.Apply(true);
		return tex;
	}

	public static Texture2D MirvTexture(bool nuclear)
	{
		int w = 128;
		int h = 256;
		Texture2D tex = new Texture2D(w, h, (TextureFormat)4, true)
		{
			name = nuclear ? "LV_RVN_tex" : "LV_RVC_tex",
			wrapMode = (TextureWrapMode)0,
			filterMode = (FilterMode)1
		};
		Color32[] px = new Color32[w * h];
		for (int y = 0; y < h; y++)
		{
			float v = (float)y / (float)(h - 1);
			for (int x = 0; x < w; x++)
			{
				float u = (float)x / (float)w;
				// Tungsten-graphite heatshield body
				Color c = Color.Lerp(new Color(0.24f, 0.25f, 0.27f), new Color(0.11f, 0.11f, 0.12f), Mathf.SmoothStep(0.55f, 0.92f, v));
				float tile = (Mathf.PerlinNoise(u * 16f, v * 32f) - 0.5f) * 0.03f;
				c = new Color(Mathf.Clamp01(c.r + tile), Mathf.Clamp01(c.g + tile), Mathf.Clamp01(c.b + tile));
				if (x % 32 == 0)
				{
					c *= 0.82f;
				}
				// Warhead ID ring near base
				if (v > 0.20f && v < 0.29f)
				{
					c = nuclear ? new Color(0.92f, 0.76f, 0.12f) : new Color(0.84f, 0.36f, 0.12f);
				}
				px[y * w + x] = (Color32)c;
			}
		}
		tex.SetPixels32(px);
		tex.Apply(true);
		return tex;
	}

	public static Mesh FairingHalf(string name, float L, float D, bool left)
	{
		List<Vector3> verts = new List<Vector3>();
		List<Vector3> norms = new List<Vector3>();
		List<int> tris = new List<int>();
		int segs = 12;
		int rings = 8;
		float rMax = D * 0.5f;
		float a0 = left ? (float)Math.PI * 0.5f : -(float)Math.PI * 0.5f;
		float a1 = a0 + (float)Math.PI;
		for (int i = 0; i <= rings; i++)
		{
			float u = (float)i / (float)rings;
			float z = (u - 0.5f) * L;
			float r = rMax * Mathf.Pow(Mathf.Max(0.001f, 1f - Mathf.Pow(u, 2.2f)), 0.52f);
			for (int j = 0; j <= segs; j++)
			{
				float a = Mathf.Lerp(a0, a1, (float)j / (float)segs);
				float ca = Mathf.Cos(a);
				float sa = Mathf.Sin(a);
				verts.Add(new Vector3(ca * r, sa * r, z));
				norms.Add(new Vector3(ca, sa, 0.25f).normalized);
			}
		}
		int stride = segs + 1;
		for (int i = 0; i < rings; i++)
		{
			for (int j = 0; j < segs; j++)
			{
				int p0 = i * stride + j;
				int p1 = p0 + 1;
				int p2 = p0 + stride;
				int p3 = p2 + 1;
				tris.Add(p0); tris.Add(p1); tris.Add(p2);
				tris.Add(p1); tris.Add(p3); tris.Add(p2);
			}
		}
		Mesh m = new Mesh { name = name };
		m.SetVertices(verts);
		m.SetNormals(norms);
		m.SetTriangles(tris, 0);
		m.RecalculateBounds();
		return m;
	}

	public static Mesh ShroudHalf(string name, float L, float D, bool left)
	{
		// Curved protective launch-tube sabot/hydrodynamic shroud shell covering the missile body during underwater launch
		List<Vector3> verts = new List<Vector3>();
		List<Vector3> norms = new List<Vector3>();
		List<int> tris = new List<int>();
		int segs = 14;
		int rings = 6;
		float rOut = D * 0.56f;
		float a0 = left ? (float)Math.PI * 0.52f : -(float)Math.PI * 0.48f;
		float a1 = a0 + (float)Math.PI * 0.96f;
		for (int i = 0; i <= rings; i++)
		{
			float u = (float)i / (float)rings;
			float z = (u - 0.5f) * L;
			// Slight hydrodynamic chamfer at nose & tail ends of shroud
			float r = (i == 0 || i == rings) ? (rOut * 0.96f) : rOut;
			for (int j = 0; j <= segs; j++)
			{
				float a = Mathf.Lerp(a0, a1, (float)j / (float)segs);
				float ca = Mathf.Cos(a);
				float sa = Mathf.Sin(a);
				verts.Add(new Vector3(ca * r, sa * r, z));
				norms.Add(new Vector3(ca, sa, 0f));
			}
		}
		int stride = segs + 1;
		for (int i = 0; i < rings; i++)
		{
			for (int j = 0; j < segs; j++)
			{
				int p0 = i * stride + j;
				int p1 = p0 + 1;
				int p2 = p0 + stride;
				int p3 = p2 + 1;
				tris.Add(p0); tris.Add(p1); tris.Add(p2);
				tris.Add(p1); tris.Add(p3); tris.Add(p2);
			}
		}
		Mesh m = new Mesh { name = name };
		m.SetVertices(verts);
		m.SetNormals(norms);
		m.SetTriangles(tris, 0);
		m.RecalculateBounds();
		return m;
	}

	public static Sprite Icon(Shape s, string name)
	{
		int num = 512;
		int num2 = 128;
		float num3 = 0f;
		foreach (Vector2 item in s.prof)
		{
			num3 = Mathf.Max(num3, item.y);
		}
		foreach (Fin fin in s.fins)
		{
			num3 = Mathf.Max(num3, fin.r0 + fin.span);
		}
		float num4 = Mathf.Min((float)(num - 24) / s.L, (float)(num2 - 16) / (2f * num3));
		bool[,] array = new bool[num, num2];
		for (int i = 0; i < num; i++)
		{
			float num5 = ((float)i - (float)num * 0.5f) / num4;
			float num6 = Radius(s, num5);
			for (int j = 0; j < num2; j++)
			{
				float num7 = Mathf.Abs((float)j - (float)num2 * 0.5f) / num4;
				bool flag = num7 <= num6;
				if (!flag)
				{
					foreach (Fin fin2 in s.fins)
					{
						if (!(num7 < fin2.r0) && !(num7 > fin2.r0 + fin2.span))
						{
							float num8 = (num7 - fin2.r0) / fin2.span;
							float num9 = Mathf.Lerp(fin2.rootA, fin2.tipA, num8);
							float num10 = Mathf.Lerp(fin2.rootB, fin2.tipB, num8);
							if (num5 >= num9 && num5 <= num10)
							{
								flag = true;
								break;
							}
						}
					}
				}
				array[i, j] = flag;
			}
		}
		Texture2D val = new Texture2D(num, num2, (TextureFormat)4, false)
		{
			name = name,
			filterMode = (FilterMode)1
		};
		Color32[] array2 = new Color32[num * num2];
		for (int k = 0; k < num2; k++)
		{
			for (int l = 0; l < num; l++)
			{
				byte b = 0;
				if (array[l, k])
				{
					bool flag2 = false;
					for (int m = -3; m <= 3; m++)
					{
						if (flag2)
						{
							break;
						}
						for (int n = -3; n <= 3; n++)
						{
							int num11 = l + n;
							int num12 = k + m;
							if (num11 < 0 || num12 < 0 || num11 >= num || num12 >= num2 || !array[num11, num12])
							{
								flag2 = true;
								break;
							}
						}
					}
					b = (byte)(flag2 ? byte.MaxValue : 40);
				}
				array2[k * num + l] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, b);
			}
		}
		val.SetPixels32(array2);
		val.Apply();
		return Sprite.Create(val, new Rect(0f, 0f, (float)num, (float)num2), new Vector2(0.5f, 0.5f), 100f);
	}

	public static Sprite GunIcon(float L, float r, string name)
	{
		Shape shape = new Shape
		{
			L = L,
			D = r * 2f
		};
		float num = (0f - L) / 2f;
		shape.prof.Add(new Vector2(num, 0.001f));
		shape.prof.Add(new Vector2(num, r * 3.2f));
		shape.prof.Add(new Vector2(num + L * 0.22f, r * 3.2f));
		shape.prof.Add(new Vector2(num + L * 0.22f, r * 1.6f));
		shape.prof.Add(new Vector2(num + L * 0.42f, r * 1.6f));
		shape.prof.Add(new Vector2(num + L * 0.42f, r));
		shape.prof.Add(new Vector2(L / 2f - L * 0.06f, r));
		shape.prof.Add(new Vector2(L / 2f - L * 0.06f, r * 1.8f));
		shape.prof.Add(new Vector2(L / 2f, r * 1.8f));
		shape.prof.Add(new Vector2(L / 2f, 0.001f));
		return Icon(shape, name);
	}

	private static float Radius(Shape s, float z)
	{
		List<Vector2> prof = s.prof;
		float num = -1f;
		for (int i = 0; i < prof.Count - 1; i++)
		{
			float num2 = Mathf.Min(prof[i].x, prof[i + 1].x);
			float num3 = Mathf.Max(prof[i].x, prof[i + 1].x);
			if (!(z < num2) && !(z > num3))
			{
				float num4 = prof[i + 1].x - prof[i].x;
				float num5 = ((Mathf.Abs(num4) < 1E-05f) ? Mathf.Max(prof[i].y, prof[i + 1].y) : Mathf.Lerp(prof[i].y, prof[i + 1].y, (z - prof[i].x) / num4));
				num = Mathf.Max(num, num5);
			}
		}
		return num;
	}
}
