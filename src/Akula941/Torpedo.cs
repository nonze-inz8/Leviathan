using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Akula941;

public class Torpedo : MonoBehaviour
{
	public float speed = 25f;

	public float range = 15000f;

	public float tail = 3.6f;

	public string soundClip = "torpedo_launch";

	public float runDepth = 6f;

	private Rigidbody rb;

	private Missile ms;

	private float t;

	private float run;

	private float v0 = 12f;

	private bool kicked;

	private bool ended;

	private ParticleSystem wake;

	private AudioSource motor;

	private Vector3 avoidDir;

	private float avoidUntil;

	private float nextProbe;

	private float floorY = float.NegativeInfinity;

	private void OnEnable()
	{
		rb = ((Component)this).GetComponent<Rigidbody>();
		ms = ((Component)this).GetComponent<Missile>();
		t = 0f;
		run = 0f;
		kicked = false;
		ended = false;
	}

	private void Start()
	{
		CutDonorFx();
		try
		{
			AudioClip val = Plugin.Clip("sub_engine");
			if ((Object)(object)val != (Object)null)
			{
				motor = ((Component)this).gameObject.AddComponent<AudioSource>();
				Plugin.Route(motor);
				motor.clip = val;
				motor.loop = true;
				motor.pitch = 2.4f;
				motor.volume = 0.5f;
				motor.spatialBlend = 1f;
				motor.minDistance = 15f;
				motor.maxDistance = 900f;
				motor.Play();
			}
			AudioClip val2 = Plugin.Clip(string.IsNullOrEmpty(soundClip) ? "torpedo_launch" : soundClip);
			if ((Object)(object)val2 != (Object)null)
			{
				GameObject sgo = new GameObject("AK_torp_launch");
				sgo.transform.position = ((Component)this).transform.position;
				AudioSource sa = sgo.AddComponent<AudioSource>();
				Plugin.Route(sa);
				sa.clip = val2;
				sa.spatialBlend = 1f;
				sa.minDistance = 40f;
				sa.maxDistance = 2500f;
				sa.volume = 1f;
				sa.Play();
				Object.Destroy((Object)(object)sgo, val2.length + 0.5f);
			}
		}
		catch
		{
		}
		StartWake();
	}

	private void CutDonorFx()
	{
		ParticleSystem[] componentsInChildren = ((Component)this).GetComponentsInChildren<ParticleSystem>(true);
		foreach (ParticleSystem val in componentsInChildren)
		{
			if (!((Object)val).name.StartsWith("AK_"))
			{
				val.Stop(true, (ParticleSystemStopBehavior)0);
			}
		}
		TrailRenderer[] componentsInChildren2 = ((Component)this).GetComponentsInChildren<TrailRenderer>(true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].emitting = false;
		}
		TrailEmitter[] donorTe = ((Component)this).GetComponentsInChildren<TrailEmitter>(true);
		for (int i = 0; i < donorTe.Length; i++)
		{
			donorTe[i].StopTrail();
			donorTe[i].enabled = false;
		}
		Light[] componentsInChildren3 = ((Component)this).GetComponentsInChildren<Light>(true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			((Behaviour)componentsInChildren3[i]).enabled = false;
		}
		AudioSource[] componentsInChildren4 = ((Component)this).GetComponentsInChildren<AudioSource>(true);
		foreach (AudioSource val2 in componentsInChildren4)
		{
			if ((Object)(object)val2 != (Object)(object)motor)
			{
				val2.volume = 0f;
			}
		}
	}

	private void StartWake()
	{
		try
		{
			GameObject val = new GameObject("AK_wake")
			{
				layer = ((Component)this).gameObject.layer
			};
			val.transform.SetParent(((Component)this).transform, false);
			val.transform.localPosition = new Vector3(0f, 0f, 0f - tail);
			wake = val.AddComponent<ParticleSystem>();
			wake.Stop(true, (ParticleSystemStopBehavior)0);
			ParticleSystem.MainModule main = wake.main;
			main.loop = true;
			main.playOnAwake = false;
			main.simulationSpace = (ParticleSystemSimulationSpace)1;
			main.startLifetime = new ParticleSystem.MinMaxCurve(2f, 4f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 1.2f);
			main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.5f);
			main.gravityModifier = new ParticleSystem.MinMaxCurve(-0.05f);
			main.maxParticles = 600;
			main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.9f, 0.95f, 1f, 0.55f), new Color(0.8f, 0.9f, 1f, 0.25f));
			ParticleSystem.EmissionModule emission = wake.emission;
			emission.rateOverTime = new ParticleSystem.MinMaxCurve(90f);
			ParticleSystem.ShapeModule shape = wake.shape;
			shape.enabled = true;
			shape.shapeType = (ParticleSystemShapeType)0;
			shape.radius = 0.3f;
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = wake.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient val2 = new Gradient();
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[2]
			{
				new GradientAlphaKey(0.6f, 0f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val2);
			ParticleSystemRenderer component = val.GetComponent<ParticleSystemRenderer>();
			((Renderer)component).sharedMaterial = AtlasBooster.SmokeMat();
			((Renderer)component).shadowCastingMode = (ShadowCastingMode)0;
			wake.Play();
		}
		catch (Exception ex)
		{
			Plugin.WarnOnce("wake " + ex.Message);
		}
	}

	private Unit TargetUnit()
	{
		try
		{
			return R.Get<Unit>(ms, "target");
		}
		catch
		{
			return null;
		}
	}

	private static bool Static(RaycastHit h)
	{
		if ((Object)(object)h.collider != (Object)null)
		{
			return (Object)(object)h.collider.attachedRigidbody == (Object)null;
		}
		return false;
	}

	private bool Blocked(Vector3 from, Vector3 dir, float dist)
	{
		RaycastHit[] array = Physics.RaycastAll(from, dir, dist, -1, (QueryTriggerInteraction)1);
		for (int i = 0; i < array.Length; i++)
		{
			if (Static(array[i]))
			{
				return true;
			}
		}
		return false;
	}

	private void Probe(Vector3 flat)
	{
		if (Time.time < nextProbe)
		{
			return;
		}
		nextProbe = Time.time + 0.3f;
		Vector3 position = ((Component)this).transform.position;
		floorY = float.NegativeInfinity;
		RaycastHit[] array = Physics.RaycastAll(position + Vector3.up * 2f, Vector3.down, 400f, -1, (QueryTriggerInteraction)1);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit h = array[i];
			if (Static(h))
			{
				floorY = Mathf.Max(floorY, h.point.y);
			}
		}
		if (Time.time < avoidUntil || !Blocked(position, flat, 220f))
		{
			return;
		}
		float[] array2 = new float[6] { 25f, -25f, 50f, -50f, 80f, -80f };
		for (int i = 0; i < array2.Length; i++)
		{
			Vector3 dir = Quaternion.AngleAxis(array2[i], Vector3.up) * flat;
			if (!Blocked(position, dir, 220f))
			{
				avoidDir = dir;
				avoidUntil = Time.time + 2.5f;
				break;
			}
		}
	}

	private void FixedUpdate()
	{
		if ((Object)(object)rb == (Object)null || rb.isKinematic || ended)
		{
			return;
		}
		float fixedDeltaTime = Time.fixedDeltaTime;
		t += fixedDeltaTime;
		rb.useGravity = false;
		rb.angularVelocity = Vector3.zero;
		if (!kicked)
		{
			kicked = true;
			v0 = 12f + Mathf.Max(0f, Vector3.Dot(rb.velocity, ((Component)this).transform.forward));
			rb.velocity = ((Component)this).transform.forward * v0;
		}
		float localSeaY = Datum.LocalSeaY;
		Vector3 val = rb.velocity;
		float magnitude = val.magnitude;
		float num = ((t < 0.8f) ? v0 : Mathf.MoveTowards(magnitude, speed, 6f * fixedDeltaTime));
		val = rb.velocity;
		Vector3 val2;
		if (!(val.sqrMagnitude > 1f))
		{
			val2 = ((Component)this).transform.forward;
		}
		else
		{
			val = rb.velocity;
			val2 = val.normalized;
		}
		Vector3 val3 = Vector3.ProjectOnPlane(val2, Vector3.up);
		if (val3.sqrMagnitude < 0.0001f)
		{
			val3 = Vector3.ProjectOnPlane(((Component)this).transform.forward, Vector3.up);
		}
		val3.Normalize();
		float num2 = localSeaY - runDepth;
		Unit val4 = TargetUnit();
		bool flag = false;
		if (t > 1.2f)
		{
			Probe(val3);
			Vector3 val5 = val3;
			float num3 = 8f;
			if ((Object)(object)val4 != (Object)null && !val4.disabled)
			{
				Vector3 position = ((Component)val4).transform.position;
				Rigidbody component = ((Component)val4).GetComponent<Rigidbody>();
				Vector3 val6 = (((Object)(object)component != (Object)null) ? Vector3.ProjectOnPlane(component.velocity, Vector3.up) : Vector3.zero);
				Vector3 val7 = Vector3.ProjectOnPlane(position - ((Component)this).transform.position, Vector3.up);
				float num4 = val7.magnitude / Mathf.Max(5f, num);
				Vector3 val8 = val7 + val6 * Mathf.Min(num4, 60f);
				if (val8.sqrMagnitude > 4f)
				{
					val5 = val8.normalized;
				}
				if (val7.magnitude < 320f)
				{
					flag = true;
					num3 = 22f;
					num2 = Mathf.Max(localSeaY - 2.2f, Mathf.Min(localSeaY - 1.2f, position.y - 1.5f));
					val = position - ((Component)this).transform.position;
					if (val.magnitude < 14f)
					{
						ended = true;
						SelfDestruct();
						return;
					}
				}
			}
			if (!flag && Time.time < avoidUntil)
			{
				val5 = avoidDir;
				num3 = 25f;
			}
			val3 = Vector3.RotateTowards(val3, val5, num3 * ((float)Math.PI / 180f) * fixedDeltaTime, 0f);
		}
		if (!float.IsNegativeInfinity(floorY))
		{
			num2 = Mathf.Max(num2, floorY + 4f);
		}
		num2 = Mathf.Min(num2, localSeaY - 1f);
		float y = Mathf.Clamp((num2 - ((Component)this).transform.position.y) * (flag ? 1.2f : 0.6f), -4f, 4f);
		Vector3 velocity = val3 * num;
		velocity.y = y;
		rb.velocity = velocity;
		rb.MoveRotation(Quaternion.LookRotation(velocity.normalized));
		run += num * fixedDeltaTime;
		if (run > range && !ended)
		{
			ended = true;
			SelfDestruct();
		}
		if ((Object)(object)wake != (Object)null)
		{
			ParticleSystem.EmissionModule emission = wake.emission;
			emission.rateOverTime = new ParticleSystem.MinMaxCurve((((Component)this).transform.position.y < localSeaY) ? 90f : 0f);
		}
	}

	private void SelfDestruct()
	{
		try
		{
			MethodInfo method = typeof(Missile).GetMethod("Detonate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				ParameterInfo[] parameters = method.GetParameters();
				object[] array = new object[parameters.Length];
				for (int i = 0; i < parameters.Length; i++)
				{
					ref object reference = ref array[i];
					object obj;
					if (parameters[i].ParameterType == typeof(Vector3))
					{
						obj = Vector3.up;
					}
					else
					{
						obj = ((parameters[i].ParameterType == typeof(bool)) ? ((object)false) : null);
					}
					reference = obj;
				}
				method.Invoke(ms, array);
				return;
			}
		}
		catch
		{
		}
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
