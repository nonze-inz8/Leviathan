using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Akula941;

public class AtlasBooster : MonoBehaviour
{
	public float v0 = 40f;

	public float accel = 60f;

	public float burn = 3f;

	public float turnRate = 60f;

	public float turnDelay = 0.25f;

	public float cruiseSpeed;

	public float cruiseAccel = 40f;

	public bool terminalAssist;

	public bool launchSound;

	public bool guidedRocket;

	public float terminalRange = 4000f;

	public float terminalTurn = 25f;

	public float rocketSpeed = 380f;

	public float rocketTurn = 14f;

	public float loftMul = 0.22f;

	public float loftMax = 2500f;

	public float rocketAccel;

	public float terrainClear;

	public float releaseAfter;

	public bool cutDonorFx;

	public bool natural;

	public float pitchOverTime = 2.5f;

	private float nextNatLog;

	private float nextAvoid;

	private bool avoidHit;

	private Vector3 avoidPoint;

	private Vector3 avoidNormal;

	public float motorVol = 0.9f;

	public float motorMaxD = 5000f;

	public float smokeTime;

	public float smokeSize = 2.5f;

	public float tailOffset = 4f;

	public bool coldLaunch;

	public float ejectTime = 1.1f;

	public float ejectSpeed = 16f;

	public float igniteAccel = 22f;

	public float accelRamp = 3.5f;

	public string launchClip;

	public string igniteClip;

	public string motorClip;

	public string flybyClip;

	private AudioSource motorSrc;

	private AudioSource flybySrc;

	private bool ignited;

	private float t;

	private Rigidbody rb;

	private Missile ms;

	private bool kicked;

	private Vector3 vInh;

	private ParticleSystem smoke;

	private Transform smokeT;

	private float gs = -1f;

	private float igniteT;

	private ParticleSystem flame;

	private Light glow;

	private static Material flameMat;

	private bool donorCut;

	private float groundY = float.NaN;

	private float nextGround;

	private static Material smokeMat;

	public float Age => t;

	private float FlameTime => Mathf.Max(smokeTime, (guidedRocket || coldLaunch) ? smokeTime : burn);

	private void OnEnable()
	{
		t = 0f;
		gs = -1f;
		donorCut = false;
		kicked = false;
		ignited = false;
		rb = ((Component)this).GetComponent<Rigidbody>();
		ms = ((Component)this).GetComponent<Missile>();
	}

	private AudioSource Snd(string clip, bool loop, float vol, float minD, float maxD)
	{
		AudioClip val = (string.IsNullOrEmpty(clip) ? null : Plugin.Clip(clip.Split('|', StringSplitOptions.None)));
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		AudioSource val2 = ((Component)this).gameObject.AddComponent<AudioSource>();
		Plugin.Route(val2);
		val2.clip = val;
		val2.loop = loop;
		val2.spatialBlend = 1f;
		val2.minDistance = minD;
		val2.maxDistance = maxD;
		val2.volume = vol;
		val2.dopplerLevel = (loop ? 1f : 0.3f);
		val2.rolloffMode = (AudioRolloffMode)0;
		val2.Play();
		return val2;
	}

	private void Ignite()
	{
		ignited = true;
		igniteT = t;
		Snd(igniteClip, loop: false, 1f, 60f, 6000f);
		motorSrc = Snd(motorClip, loop: true, motorVol, Mathf.Min(40f, motorMaxD * 0.1f), motorMaxD);
		if (smokeTime > 0f)
		{
			StartSmoke();
		}
		StartFlame();
	}

	private static Material FlameMat()
	{
		if ((Object)(object)flameMat != (Object)null)
		{
			return flameMat;
		}
		flameMat = new Material(SmokeMat())
		{
			name = "ATL_flame"
		};
		flameMat.SetFloat("_Blend", 2f);
		flameMat.SetInt("_SrcBlend", 5);
		flameMat.SetInt("_DstBlend", 1);
		flameMat.renderQueue = 3110;
		return flameMat;
	}

	private void StartFlame()
	{
		try
		{
			GameObject val = new GameObject("ATL_flame")
			{
				layer = ((Component)this).gameObject.layer
			};
			val.transform.SetParent(((Component)this).transform, false);
			val.transform.localPosition = new Vector3(0f, 0f, 0f - tailOffset);
			val.transform.localRotation = Quaternion.LookRotation(Vector3.back);
			flame = val.AddComponent<ParticleSystem>();
			flame.Stop(true, (ParticleSystemStopBehavior)0);
			float num = Mathf.Clamp(smokeSize * 0.45f, 0.5f, 2.2f);
			ParticleSystem.MainModule main = flame.main;
			main.loop = true;
			main.playOnAwake = false;
			main.startLifetime = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(25f, 45f);
			main.startSize = new ParticleSystem.MinMaxCurve(num * 0.7f, num * 1.2f);
			main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.92f, 0.65f, 1f), new Color(1f, 0.65f, 0.3f, 0.9f));
			main.simulationSpace = (ParticleSystemSimulationSpace)0;
			main.maxParticles = 400;
			ParticleSystem.EmissionModule emission = flame.emission;
			emission.rateOverTime = new ParticleSystem.MinMaxCurve(160f);
			ParticleSystem.ShapeModule shape = flame.shape;
			shape.enabled = true;
			shape.shapeType = (ParticleSystemShapeType)4;
			shape.angle = 4f;
			shape.radius = num * 0.15f;
			ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = flame.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe[2]
			{
				new Keyframe(0f, 1f),
				new Keyframe(1f, 0.3f)
			}));
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = flame.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient val2 = new Gradient();
			val2.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(new Color(1f, 0.95f, 0.8f), 0f),
				new GradientColorKey(new Color(1f, 0.55f, 0.15f), 0.5f),
				new GradientColorKey(new Color(0.8f, 0.25f, 0.05f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(0.7f, 0.5f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val2);
			ParticleSystemRenderer component = val.GetComponent<ParticleSystemRenderer>();
			((Renderer)component).sharedMaterial = FlameMat();
			component.renderMode = (ParticleSystemRenderMode)0;
			((Renderer)component).shadowCastingMode = (ShadowCastingMode)0;
			((Renderer)component).receiveShadows = false;
			flame.Play();
			GameObject val3 = new GameObject("ATL_glow");
			val3.transform.SetParent(val.transform, false);
			val3.transform.localPosition = new Vector3(0f, 0f, num);
			glow = val3.AddComponent<Light>();
			glow.type = (LightType)2;
			glow.color = new Color(1f, 0.62f, 0.28f);
			glow.range = 18f + num * 14f;
			glow.intensity = 3f;
			glow.shadows = (LightShadows)0;
		}
		catch (Exception ex)
		{
			Plugin.WarnOnce("flame " + ex.Message);
		}
	}

	private void CutDonorFx()
	{
		if (!cutDonorFx || donorCut || t < Mathf.Max(smokeTime, 1.5f))
		{
			return;
		}
		donorCut = true;
		ParticleSystem[] componentsInChildren = ((Component)this).GetComponentsInChildren<ParticleSystem>(true);
		foreach (ParticleSystem val in componentsInChildren)
		{
			if (!((Object)val).name.StartsWith("ATL_"))
			{
				val.Stop(true, (ParticleSystemStopBehavior)1);
			}
		}
		TrailRenderer[] componentsInChildren2 = ((Component)this).GetComponentsInChildren<TrailRenderer>(true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].emitting = false;
		}
		Light[] componentsInChildren3 = ((Component)this).GetComponentsInChildren<Light>(true);
		foreach (Light val2 in componentsInChildren3)
		{
			if (!((Object)val2).name.StartsWith("ATL_"))
			{
				((Behaviour)val2).enabled = false;
			}
		}
		MeshRenderer[] componentsInChildren4 = ((Component)this).GetComponentsInChildren<MeshRenderer>(true);
		foreach (MeshRenderer val3 in componentsInChildren4)
		{
			if (((Object)val3).name.ToLowerInvariant().Contains("flame") || ((Object)val3).name.ToLowerInvariant().Contains("exhaust"))
			{
				((Renderer)val3).enabled = false;
			}
		}
	}

	private void UpdateFlame()
	{
		CutDonorFx();
		if ((Object)(object)flame == (Object)null)
		{
			return;
		}
		float num = t - igniteT;
		bool flag = num < FlameTime;
		if (!flag && flame.isEmitting)
		{
			flame.Stop(false, (ParticleSystemStopBehavior)1);
		}
		if ((Object)(object)glow != (Object)null)
		{
			glow.intensity = (flag ? (Mathf.Lerp(2.2f, 4f, Mathf.PerlinNoise(Time.time * 18f, 0.3f)) * Mathf.Clamp01(num / 0.15f)) : Mathf.MoveTowards(glow.intensity, 0f, Time.deltaTime * 12f));
			if (!flag && glow.intensity <= 0f)
			{
				Object.Destroy((Object)(object)((Component)glow).gameObject);
				glow = null;
			}
		}
	}

	private Vector3? TargetPos()
	{
		try
		{
			Unit val = R.Get<Unit>(ms, "target");
			if ((Object)(object)val != (Object)null)
			{
				return ((Component)val).transform.position;
			}
		}
		catch
		{
		}
		return null;
	}

	private Vector3? AimPos()
	{
		try
		{
			if ((Object)(object)ms == (Object)null)
			{
				return null;
			}
			FieldInfo fieldInfo = R.F(((object)ms).GetType(), "aimPoint");
			if (fieldInfo == null)
			{
				return null;
			}
			object obj = fieldInfo.GetValue(ms);
			if (obj == null)
			{
				return null;
			}
			MethodInfo method = obj.GetType().GetMethod("ToLocalPosition", Type.EmptyTypes);
			if (method == null)
			{
				return null;
			}
			return (Vector3)method.Invoke(obj, null);
		}
		catch
		{
			return null;
		}
	}

	private void Steer(Vector3 want, float rate, float dt)
	{
		if (!(want.sqrMagnitude < 1f))
		{
			Vector3 velocity = rb.velocity;
			if (!(velocity.sqrMagnitude < 1f))
			{
				Quaternion val = Quaternion.RotateTowards(Quaternion.LookRotation(rb.velocity), Quaternion.LookRotation(want.normalized), rate * dt);
				Rigidbody val2 = rb;
				Vector3 val3 = val * Vector3.forward;
				velocity = rb.velocity;
				val2.velocity = val3 * velocity.magnitude;
				rb.MoveRotation(val);
				rb.angularVelocity = Vector3.zero;
			}
		}
	}

	private void FixedUpdate()
	{
		if ((Object)(object)rb == (Object)null || rb.isKinematic)
		{
			return;
		}
		float fixedDeltaTime = Time.fixedDeltaTime;
		t += fixedDeltaTime;
		if (natural)
		{
			if (!kicked)
			{
				kicked = true;
				vInh = Vector3.ProjectOnPlane(rb.velocity, Vector3.up);
				rb.velocity = ((Component)this).transform.forward * ejectSpeed + vInh;
				rb.angularVelocity = Vector3.zero;
				Snd(launchClip, loop: false, 1f, 40f, 3000f);
				Puff();
			}
			if (t < ejectTime)
			{
				float numKick = Mathf.Max(4f, ejectSpeed - 9.81f * t * 0.6f);
				rb.velocity = ((Component)this).transform.forward * numKick + vInh;
				rb.angularVelocity = Vector3.zero;
				return;
			}
			float numNat = t - ejectTime;
			if (!ignited)
			{
				Ignite();
			}
			if (numNat < burn)
			{
				rb.AddForce(((Component)this).transform.forward * accel * Mathf.Clamp01(numNat / Mathf.Max(0.1f, accelRamp)), (ForceMode)5);
			}
			Vector3? tpn = TargetPos();
			if (!tpn.HasValue)
			{
				tpn = AimPos();
			}
			if (numNat < pitchOverTime && tpn.HasValue)
			{
				Vector3 want = tpn.Value - ((Component)this).transform.position;
				want.y = Mathf.Max(0f, want.y);
				Steer(want, 22f, fixedDeltaTime);
			}
			AvoidObstacle(tpn, fixedDeltaTime);
			if (Time.time > nextNatLog)
			{
				nextNatLog = Time.time + 1f;
				bool flagEngine = false;
				try
				{
					flagEngine = ((Object)(object)ms != (Object)null) && ms.EngineOn();
				}
				catch
				{
				}
				Plugin.Log.LogInfo((object)$"[natural] {((Object)this).name} t={t:F1} spd={rb.velocity.magnitude:F0} y={((Component)this).transform.position.y:F0} dest={tpn.HasValue} engine={flagEngine}");
			}
			return;
		}
		if (!kicked)
		{
			kicked = true;
			vInh = Vector3.ProjectOnPlane(rb.velocity, Vector3.up);
			if (coldLaunch)
			{
				rb.velocity = ((Component)this).transform.forward * ejectSpeed + vInh;
				Snd(launchClip, loop: false, 1f, 40f, 3000f);
				Puff();
			}
			else
			{
				Rigidbody val = rb;
				val.velocity += ((Component)this).transform.forward * v0;
				BackBlast();
				if (launchClip != null)
				{
					Snd(launchClip, loop: false, 1f, 40f, 4000f);
				}
				else if (launchSound)
				{
					try
					{
						AudioClip val2 = Plugin.LaunchClip();
						if ((Object)(object)val2 != (Object)null)
						{
							AudioSource val3 = ((Component)this).gameObject.AddComponent<AudioSource>();
							Plugin.Route(val3);
							val3.clip = val2;
							val3.spatialBlend = 1f;
							val3.minDistance = 40f;
							val3.maxDistance = 4000f;
							val3.volume = 1f;
							val3.dopplerLevel = 0.3f;
							val3.Play();
						}
					}
					catch
					{
					}
				}
				Ignite();
			}
			flybySrc = Snd(flybyClip, loop: true, 0f, 30f, 1500f);
		}
		Vector3? tp = TargetPos();
		Vector3 val5;
		if ((Object)(object)flybySrc != (Object)null)
		{
			Camera main = Camera.main;
			if ((Object)(object)main != (Object)null)
			{
				float num = Vector3.Distance(((Component)main).transform.position, ((Component)this).transform.position);
				AudioSource val4 = flybySrc;
				float num2 = Mathf.Clamp01(1f - num / 1500f);
				val5 = rb.velocity;
				val4.volume = num2 * Mathf.Clamp01(val5.magnitude / 300f) * ((t > 3f) ? 1f : 0f);
			}
		}
		if ((Object)(object)motorSrc != (Object)null && t > burn + 25f)
		{
			motorSrc.volume = Mathf.MoveTowards(motorSrc.volume, 0.5f, fixedDeltaTime * 0.1f);
		}
		if (t > 1.5f && Terminal(fixedDeltaTime))
		{
			return;
		}
		if (coldLaunch)
		{
			if (t < ejectTime)
			{
				float num3 = Mathf.Max(2f, ejectSpeed - 9.81f * t * 0.8f);
				rb.velocity = ((Component)this).transform.forward * num3 + vInh;
				rb.angularVelocity = Vector3.zero;
				return;
			}
			if (!ignited)
			{
				Ignite();
			}
			float num4 = t - ejectTime;
			if (releaseAfter > 0f && num4 > releaseAfter)
			{
				if (cruiseSpeed > 0f)
				{
					float num5 = Vector3.Dot(rb.velocity, ((Component)this).transform.forward);
					if (num5 < cruiseSpeed)
					{
						rb.AddForce(((Component)this).transform.forward * Mathf.Min(cruiseAccel, (cruiseSpeed - num5) / fixedDeltaTime), (ForceMode)5);
					}
				}
				return;
			}
			float num6 = Mathf.Max(30f, ejectSpeed * 0.4f + igniteAccel * num4 * Mathf.Clamp01(num4 / accelRamp) * 1f);
			val5 = rb.velocity;
			if (val5.magnitude > num6)
			{
				Rigidbody val6 = rb;
				val5 = rb.velocity;
				val6.velocity = val5.normalized * num6;
			}
			if (num4 < 1f)
			{
				rb.AddForce(-Physics.gravity * 0.9f, (ForceMode)5);
			}
			if (tp.HasValue && num4 > 0.15f)
			{
				Vector3 val7 = tp.Value - ((Component)this).transform.position;
				float num7 = ((num4 < 2.5f) ? 0.25f : 0f);
				Vector3 val8 = val7;
				val8.y = 0f;
				Vector3 normalized = val7.normalized;
				if (normalized.y < num7)
				{
					val5 = val8.normalized + Vector3.up * num7;
					normalized = val5.normalized;
				}
				Steer(normalized, Mathf.Lerp(20f, turnRate, Mathf.Clamp01(num4 / 1.5f)), fixedDeltaTime);
			}
			rb.AddForce(((Component)this).transform.forward * igniteAccel * Mathf.Clamp01(num4 / accelRamp), (ForceMode)5);
			if (cruiseSpeed > 0f && num4 > accelRamp)
			{
				float num8 = Vector3.Dot(rb.velocity, ((Component)this).transform.forward);
				if (num8 < cruiseSpeed)
				{
					rb.AddForce(((Component)this).transform.forward * Mathf.Min(cruiseAccel, (cruiseSpeed - num8) / fixedDeltaTime), (ForceMode)5);
				}
			}
			if (terminalAssist && tp.HasValue && num4 > accelRamp + 1f)
			{
				Vector3 want = tp.Value - ((Component)this).transform.position;
				if (want.magnitude < terminalRange)
				{
					Steer(want, terminalTurn, fixedDeltaTime);
				}
			}
			TerrainGuard(tp, fixedDeltaTime);
			AvoidObstacle(tp, fixedDeltaTime);
			return;
		}
		if (guidedRocket)
		{
			rb.AddForce(-Physics.gravity, (ForceMode)5);
			val5 = rb.velocity;
			float magnitude = val5.magnitude;
			if (gs < 0f)
			{
				gs = Mathf.Min(magnitude, v0 + 5f);
			}
			gs = Mathf.MoveTowards(gs, rocketSpeed, ((rocketAccel > 0f) ? (rocketAccel * Mathf.Lerp(1f, 2f, Mathf.Clamp01(t / 20f))) : Mathf.Max(90f, rocketSpeed * 0.12f)) * fixedDeltaTime);
			rb.velocity = ((magnitude > 1f) ? (rb.velocity / magnitude) : ((Component)this).transform.forward) * gs;
			if (tp.HasValue)
			{
				Vector3 val9 = tp.Value - ((Component)this).transform.position;
				val9.y = 0f;
				float magnitude2 = val9.magnitude;
				float num9 = Mathf.Min(magnitude2 * loftMul, loftMax) * Mathf.Clamp01((magnitude2 - 1200f) / 5000f);
				Vector3 want2 = tp.Value + Vector3.up * num9 - ((Component)this).transform.position;
				if (terrainClear > 0f && magnitude2 > 2200f)
				{
					float num10 = GroundAhead();
					float y = (float.IsNaN(num10) ? tp.Value.y : num10) + terrainClear;
					Vector3 position = ((Component)this).transform.position;
					Vector3 val10 = position + val9.normalized * Mathf.Min(magnitude2, 1200f);
					val10.y = y;
					want2 = val10 - position;
				}
				float rate = ((magnitude2 < 2500f) ? (rocketTurn * 2.2f) : rocketTurn);
				Steer(want2, rate, fixedDeltaTime);
			}
			else
			{
				val5 = rb.velocity;
				if (val5.sqrMagnitude > 1f)
				{
					rb.MoveRotation(Quaternion.LookRotation(rb.velocity));
				}
			}
			TerrainGuard(tp, fixedDeltaTime);
			AvoidObstacle(tp, fixedDeltaTime);
			return;
		}
		if (t <= burn)
		{
			float num11 = ((t < 0.2f) ? (t / 0.2f) : 1f);
			rb.AddForce(((Component)this).transform.forward * accel * num11, (ForceMode)5);
			rb.AddForce(-Physics.gravity * 0.9f, (ForceMode)5);
			if (tp.HasValue && t > turnDelay)
			{
				Vector3 val11 = tp.Value - ((Component)this).transform.position;
				val11 += Vector3.up * Mathf.Min(val11.magnitude * 0.08f, 1500f);
				Steer(val11, turnRate, fixedDeltaTime);
			}
		}
		if (cruiseSpeed > 0f)
		{
			float num12 = Vector3.Dot(rb.velocity, ((Component)this).transform.forward);
			if (num12 < cruiseSpeed)
			{
				rb.AddForce(((Component)this).transform.forward * Mathf.Min(cruiseAccel, (cruiseSpeed - num12) / fixedDeltaTime), (ForceMode)5);
			}
		}
		if (terminalAssist && tp.HasValue && t > burn)
		{
			Vector3 want3 = tp.Value - ((Component)this).transform.position;
			if (want3.magnitude < terminalRange)
			{
				Steer(want3, terminalTurn, fixedDeltaTime);
			}
		}
	}

	private bool Terminal(float dt)
	{
		Unit val = null;
		try
		{
			val = R.Get<Unit>(ms, "target");
		}
		catch
		{
		}
		if ((Object)(object)val == (Object)null || val.disabled)
		{
			return false;
		}
		Vector3 position = ((Component)val).transform.position;
		Vector3 position2 = ((Component)this).transform.position;
		Vector3 val2 = rb.velocity;
		float magnitude = val2.magnitude;
		if (magnitude < 20f)
		{
			return false;
		}
		float num = Vector3.Distance(position, position2);
		if (num > Mathf.Max(450f, magnitude * 1.2f))
		{
			return false;
		}
		Rigidbody component = ((Component)val).GetComponent<Rigidbody>();
		Vector3 val3 = (((Object)(object)component != (Object)null) ? component.velocity : Vector3.zero);
		Vector3 val4 = position + val3 * (num / magnitude);
		val2 = val4 - position2;
		Vector3 normalized = val2.normalized;
		rb.velocity = normalized * magnitude;
		rb.MoveRotation(Quaternion.LookRotation(normalized));
		rb.angularVelocity = Vector3.zero;
		if (num < Mathf.Max(14f, magnitude * dt * 1.5f))
		{
			rb.position = val4 - normalized * 3f;
			((Component)this).transform.position = rb.position;
			Plugin.Detonate(ms);
		}
		return true;
	}

	private void AvoidObstacle(Vector3? tp, float dt)
	{
		if (t < 1f)
		{
			return;
		}
		Vector3 val = rb.velocity;
		if (val.sqrMagnitude < 400f)
		{
			return;
		}
		if (Time.time >= nextAvoid)
		{
			nextAvoid = Time.time + 0.12f;
			avoidHit = false;
			Vector3 position = ((Component)this).transform.position;
			float num = val.magnitude;
			float maxDistance = Mathf.Clamp(num * 2.2f, 400f, 3000f);
			float radius = 2f;
			CapsuleCollider component = ((Component)this).GetComponent<CapsuleCollider>();
			if ((Object)(object)component != (Object)null)
			{
				radius = Mathf.Max(1.5f, component.radius);
			}
			RaycastHit val2 = default;
			if (Physics.SphereCast(position, radius, val.normalized, out val2, maxDistance, -1, (QueryTriggerInteraction)1) && !val2.collider.transform.IsChildOf(((Component)this).transform))
			{
				Vector3 point = val2.point;
				bool flag = false;
				if (tp.HasValue && Vector3.Distance(point, tp.Value) < 70f)
				{
					flag = true;
				}
				if (!flag)
				{
					Unit val3 = val2.collider.GetComponentInParent<Unit>();
					if ((Object)(object)val3 != (Object)null && tp.HasValue && Vector3.Distance(((Component)val3).transform.position, tp.Value) < 90f)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					avoidHit = true;
					avoidPoint = point;
					avoidNormal = val2.normal;
				}
			}
		}
		if (!avoidHit)
		{
			return;
		}
		Vector3 position2 = ((Component)this).transform.position;
		float num2 = Vector3.Distance(position2, avoidPoint);
		Vector3 val4 = position2 + val.normalized * Mathf.Min(num2 + 120f, 1500f);
		val4.y = Mathf.Max(avoidPoint.y + 45f + avoidNormal.y * 30f, position2.y + 25f);
		Vector3 want = val4 - position2;
		if (tp.HasValue)
		{
			want += (tp.Value - position2).normalized * 60f;
		}
		Steer(want, 45f, dt);
	}

	private void TerrainGuard(Vector3? tp, float dt)
	{
		if (t < 1.2f)
		{
			return;
		}
		Vector3 val = rb.velocity;
		if (val.sqrMagnitude < 100f)
		{
			return;
		}
		if (tp.HasValue)
		{
			val = tp.Value - ((Component)this).transform.position;
			if (val.magnitude < 1800f)
			{
				return;
			}
		}
		float num = GroundAhead();
		if (float.IsNaN(num))
		{
			return;
		}
		float num2 = ((Component)this).transform.position.y - num;
		if (!(num2 > 30f))
		{
			Vector3 val2 = rb.velocity;
			val2.y = 0f;
			if (val2.sqrMagnitude < 1f)
			{
				val2 = ((Component)this).transform.forward;
			}
			val = val2.normalized + Vector3.up * Mathf.Lerp(0.9f, 0.25f, num2 / 30f);
			Vector3 normalized = val.normalized;
			Steer(normalized, 45f, dt);
		}
	}

	private float GroundAhead()
	{
		if (Time.time < nextGround)
		{
			return groundY;
		}
		nextGround = Time.time + 0.2f;
		float num = float.NegativeInfinity;
		Vector3 velocity = rb.velocity;
		velocity.y = 0f;
		for (int i = 0; i <= 4; i++)
		{
			RaycastHit[] array = Physics.RaycastAll(((Component)this).transform.position + velocity * ((float)i * 1.5f) + Vector3.up * 3000f, Vector3.down, 6000f, -1, (QueryTriggerInteraction)1);
			for (int j = 0; j < array.Length; j++)
			{
				RaycastHit val = array[j];
				if (!((Object)(object)val.collider == (Object)null) && !((Object)(object)val.collider.attachedRigidbody != (Object)null) && val.point.y > num)
				{
					num = val.point.y;
				}
			}
		}
		num = Mathf.Max(num, Datum.LocalSeaY);
		groundY = num;
		return groundY;
	}

	public static Material SmokeMat()
	{
		if ((Object)(object)smokeMat != (Object)null)
		{
			return smokeMat;
		}
		int num = 64;
		Texture2D val = new Texture2D(num, num, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1
		};
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				float num2 = Vector2.Distance(new Vector2((float)j + 0.5f, (float)i + 0.5f), new Vector2((float)num / 2f, (float)num / 2f)) / ((float)num / 2f);
				float num3 = Mathf.Clamp01(1f - num2);
				num3 = num3 * num3 * (3f - 2f * num3);
				val.SetPixel(j, i, new Color(1f, 1f, 1f, num3));
			}
		}
		val.Apply();
		smokeMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Sprites/Default"))
		{
			name = "ATL_smoke"
		};
		smokeMat.SetTexture("_BaseMap", (Texture)(object)val);
		smokeMat.SetTexture("_MainTex", (Texture)(object)val);
		smokeMat.SetColor("_BaseColor", Color.white);
		smokeMat.SetColor("_Color", Color.white);
		smokeMat.SetFloat("_Surface", 1f);
		smokeMat.SetFloat("_Blend", 0f);
		smokeMat.SetInt("_SrcBlend", 5);
		smokeMat.SetInt("_DstBlend", 10);
		smokeMat.SetInt("_ZWrite", 0);
		smokeMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
		smokeMat.renderQueue = 3100;
		return smokeMat;
	}

	private void StartSmoke()
	{
		try
		{
			GameObject val = new GameObject("ATL_smoke_trail");
			smokeT = val.transform;
			smokeT.position = ((Component)this).transform.position - ((Component)this).transform.forward * tailOffset;
			smoke = val.AddComponent<ParticleSystem>();
			smoke.Stop(true, (ParticleSystemStopBehavior)0);
			ParticleSystem.MainModule main = smoke.main;
			main.duration = smokeTime;
			main.loop = false;
			main.playOnAwake = false;
			main.startLifetime = new ParticleSystem.MinMaxCurve(8f, 13f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 1.5f);
			main.startSize = new ParticleSystem.MinMaxCurve(smokeSize * 0.8f, smokeSize * 1.3f);
			main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
			main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.86f, 0.85f, 0.82f, 0.75f), new Color(0.72f, 0.71f, 0.68f, 0.6f));
			main.simulationSpace = (ParticleSystemSimulationSpace)1;
			main.maxParticles = 9000;
			main.gravityModifier = new ParticleSystem.MinMaxCurve(-0.01f);
			ParticleSystem.EmissionModule emission = smoke.emission;
			emission.rateOverTime = new ParticleSystem.MinMaxCurve(45f);
			emission.rateOverDistance = new ParticleSystem.MinMaxCurve(1.4f);
			ParticleSystem.ShapeModule shape = smoke.shape;
			shape.enabled = true;
			shape.shapeType = (ParticleSystemShapeType)0;
			shape.radius = 0.3f;
			ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = smoke.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe[3]
			{
				new Keyframe(0f, 0.5f),
				new Keyframe(0.3f, 1.6f),
				new Keyframe(1f, 3.2f)
			}));
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = smoke.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient val2 = new Gradient();
			val2.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(new Color(1f, 0.85f, 0.6f), 0f),
				new GradientColorKey(Color.white, 0.05f),
				new GradientColorKey(new Color(0.8f, 0.8f, 0.8f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0.9f, 0f),
				new GradientAlphaKey(0.55f, 0.25f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val2);
			ParticleSystem.NoiseModule noise = smoke.noise;
			noise.enabled = true;
			noise.strength = new ParticleSystem.MinMaxCurve(0.6f);
			noise.frequency = 0.25f;
			noise.scrollSpeed = new ParticleSystem.MinMaxCurve(0.2f);
			noise.damping = true;
			ParticleSystemRenderer component = val.GetComponent<ParticleSystemRenderer>();
			((Renderer)component).sharedMaterial = SmokeMat();
			component.renderMode = (ParticleSystemRenderMode)0;
			((Renderer)component).shadowCastingMode = (ShadowCastingMode)0;
			((Renderer)component).receiveShadows = false;
			smoke.Play();
			Object.Destroy((Object)(object)val, smokeTime + 15f);
		}
		catch (Exception ex)
		{
			Plugin.WarnOnce("smoke " + ex.Message);
		}
	}

	private void Puff()
	{
		try
		{
			GameObject val = new GameObject("ATL_launch_puff");
			val.transform.position = ((Component)this).transform.position;
			ParticleSystem val2 = val.AddComponent<ParticleSystem>();
			val2.Stop(true, (ParticleSystemStopBehavior)0);
			ParticleSystem.MainModule main = val2.main;
			main.duration = 1f;
			main.loop = false;
			main.playOnAwake = false;
			main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 10f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 9f);
			main.startSize = new ParticleSystem.MinMaxCurve(4f, 8f);
			main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
			main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.9f, 0.9f, 0.88f, 0.8f), new Color(0.75f, 0.74f, 0.7f, 0.7f));
			main.simulationSpace = (ParticleSystemSimulationSpace)1;
			main.gravityModifier = new ParticleSystem.MinMaxCurve(-0.02f);
			main.maxParticles = 300;
			ParticleSystem.EmissionModule emission = val2.emission;
			emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);
			emission.SetBursts(new ParticleSystem.Burst[2]
			{
				new ParticleSystem.Burst(0f, (short)70),
				new ParticleSystem.Burst(0.25f, (short)40)
			});
			ParticleSystem.ShapeModule shape = val2.shape;
			shape.enabled = true;
			shape.shapeType = (ParticleSystemShapeType)2;
			shape.radius = 1.5f;
			ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = val2.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe[2]
			{
				new Keyframe(0f, 0.6f),
				new Keyframe(1f, 2.6f)
			}));
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = val2.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient val3 = new Gradient();
			val3.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(new Color(0.8f, 0.8f, 0.8f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0.85f, 0f),
				new GradientAlphaKey(0.5f, 0.4f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val3);
			ParticleSystemRenderer component = val.GetComponent<ParticleSystemRenderer>();
			((Renderer)component).sharedMaterial = SmokeMat();
			((Renderer)component).shadowCastingMode = (ShadowCastingMode)0;
			val2.Play();
			Object.Destroy((Object)(object)val, 12f);
		}
		catch
		{
		}
	}

	private void BackBlast()
	{
		try
		{
			GameObject val = new GameObject("ATL_backblast");
			val.transform.position = ((Component)this).transform.position - ((Component)this).transform.forward * (tailOffset + 1f);
			val.transform.rotation = Quaternion.LookRotation(-((Component)this).transform.forward);
			ParticleSystem val2 = val.AddComponent<ParticleSystem>();
			val2.Stop(true, (ParticleSystemStopBehavior)0);
			float num = Mathf.Clamp(smokeSize / 2.5f, 0.5f, 1.6f);
			ParticleSystem.MainModule main = val2.main;
			main.duration = 0.6f;
			main.loop = false;
			main.playOnAwake = false;
			main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 7f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(6f * num, 22f * num);
			main.startSize = new ParticleSystem.MinMaxCurve(2f * num, 5f * num);
			main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
			main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.78f, 0.74f, 0.66f, 0.75f), new Color(0.6f, 0.56f, 0.5f, 0.6f));
			main.simulationSpace = (ParticleSystemSimulationSpace)1;
			main.gravityModifier = new ParticleSystem.MinMaxCurve(0.02f);
			main.maxParticles = 250;
			ParticleSystem.EmissionModule emission = val2.emission;
			emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);
			emission.SetBursts(new ParticleSystem.Burst[2]
			{
				new ParticleSystem.Burst(0f, (short)(40f * num)),
				new ParticleSystem.Burst(0.15f, (short)(25f * num))
			});
			ParticleSystem.ShapeModule shape = val2.shape;
			shape.enabled = true;
			shape.shapeType = (ParticleSystemShapeType)4;
			shape.angle = 35f;
			shape.radius = 0.6f * num;
			ParticleSystem.LimitVelocityOverLifetimeModule limitVelocityOverLifetime = val2.limitVelocityOverLifetime;
			limitVelocityOverLifetime.enabled = true;
			limitVelocityOverLifetime.limit = new ParticleSystem.MinMaxCurve(2f);
			limitVelocityOverLifetime.dampen = 0.15f;
			ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = val2.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe[2]
			{
				new Keyframe(0f, 0.5f),
				new Keyframe(1f, 2.8f)
			}));
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = val2.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient val3 = new Gradient();
			val3.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(new Color(1f, 0.8f, 0.55f), 0f),
				new GradientColorKey(new Color(0.85f, 0.82f, 0.76f), 0.08f),
				new GradientColorKey(new Color(0.75f, 0.73f, 0.7f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0.85f, 0f),
				new GradientAlphaKey(0.45f, 0.4f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val3);
			ParticleSystemRenderer component = val.GetComponent<ParticleSystemRenderer>();
			((Renderer)component).sharedMaterial = SmokeMat();
			((Renderer)component).shadowCastingMode = (ShadowCastingMode)0;
			val2.Play();
			Object.Destroy((Object)(object)val, 9f);
			GameObject val4 = new GameObject("ATL_flash");
			val4.transform.position = val.transform.position;
			Light val5 = val4.AddComponent<Light>();
			val5.type = (LightType)2;
			val5.color = new Color(1f, 0.7f, 0.35f);
			val5.range = 40f * num;
			val5.intensity = 6f;
			val5.shadows = (LightShadows)0;
			Object.Destroy((Object)val4, 0.12f);
		}
		catch
		{
		}
	}

	private void LateUpdate()
	{
		UpdateFlame();
		if (!((Object)(object)smokeT == (Object)null))
		{
			if (t < smokeTime + (coldLaunch ? ejectTime : 0f))
			{
				smokeT.position = ((Component)this).transform.position - ((Component)this).transform.forward * tailOffset;
			}
			else if ((Object)(object)smoke != (Object)null && smoke.isEmitting)
			{
				smoke.Stop(false, (ParticleSystemStopBehavior)1);
			}
		}
	}

	private void OnDisable()
	{
		if ((Object)(object)smoke != (Object)null && smoke.isEmitting)
		{
			smoke.Stop(false, (ParticleSystemStopBehavior)1);
		}
		smoke = null;
		smokeT = null;
		if ((Object)(object)flame != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)flame).gameObject);
		}
		flame = null;
		glow = null;
	}
}
