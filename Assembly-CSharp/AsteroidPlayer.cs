using System;
using UnityEngine;

public class AsteroidPlayer : MonoBehaviour
{
	public GameObject bulletPrefab;

	public float timeToSpawn;

	public float turnSpeed = 90f;

	public float maxSpeed = 5f;

	public float accel = 1f;

	private float hue;

	private Vector2 vel;

	public SFLight headlight;

	public SFLight engineGlow;

	public Color engineBaseGlow;

	private float headlightIntensity;

	private float engineGlowIntensity;

	public float bulletIntensity;

	public SFRenderer sfRenderer;

	private bool headlightOn = true;

	private void Start()
	{
		this.headlightIntensity = this.headlight.intensity;
		if (this.engineGlow != null)
		{
			this.engineGlowIntensity = this.engineGlow.intensity;
		}
	}

	private void Update()
	{
		float axis = Input.GetAxis("Horizontal");
		float axis2 = Input.GetAxis("Vertical");
		base.transform.Rotate(Vector3.back, axis * Time.deltaTime * this.turnSpeed);
		this.vel += Time.deltaTime * axis2 * this.accel * base.transform.up;
		this.vel = Mathf.Min(this.maxSpeed, this.vel.magnitude) * this.vel.normalized;
		base.transform.position += this.vel * Time.deltaTime;
		if (Input.GetKeyDown(KeyCode.Space))
		{
			this.Fire();
		}
		if (Mathf.Abs(base.transform.position.x) > 10f)
		{
			this.vel.x = -this.vel.x;
		}
		if (Mathf.Abs(base.transform.position.y) > 10f)
		{
			this.vel.y = -this.vel.y;
		}
		if (Input.GetKeyDown(KeyCode.G))
		{
			this.sfRenderer.enabled = !this.sfRenderer.enabled;
		}
		if (Input.GetKeyDown(KeyCode.F))
		{
			this.headlightOn = !this.headlightOn;
		}
		this.headlight.intensity = Mathf.Clamp(this.headlight.intensity + ((!this.headlightOn) ? (-1f) : 1f) * 30f * Time.deltaTime, 0f, this.headlightIntensity);
		if (this.engineGlow != null)
		{
			this.engineGlow.intensity = this.engineGlowIntensity * Mathf.Abs(axis2) * (Mathf.PerlinNoise(0f, Time.time * 20f) / 4f + 0.75f);
			this.engineGlow.color = Color.HSVToRGB(0.08f + 0.07f * Mathf.PerlinNoise(Time.time * 5f, 0f), 1f, 1f);
		}
	}

	public void Fire()
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.bulletPrefab, base.transform.position, Quaternion.identity);
		AsteroidBullet component = gameObject.GetComponent<AsteroidBullet>();
		component.vel = this.maxSpeed * 3f * base.transform.up;
		SFLight component2 = gameObject.GetComponent<SFLight>();
		component2.intensity = this.bulletIntensity;
		component2.color = Color.HSVToRGB(this.hue, 1f, 1f);
		component.sr.color = component2.color;
		this.hue = (this.hue + 0.15f) % 1f;
		global::UnityEngine.Object.Destroy(gameObject, 5f);
	}
}
