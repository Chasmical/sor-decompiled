using System;
using UnityEngine;

public class FlickerLight : MonoBehaviour
{
	public float flickerAmt = 0.15f;

	public float lightStrength = 0.8f;

	public float flickerSpeed = 0.4f;

	public Color baseLight;

	public SFLight shadowLight;

	private float timeOffset;

	public void Start()
	{
		this.timeOffset = global::UnityEngine.Random.value * 7f;
	}

	private void Update()
	{
		float num = (Time.time + this.timeOffset) * this.flickerSpeed;
		float num2 = Mathf.Sin(num * 7f) * this.flickerAmt + Mathf.Sin(num * 3f) * this.flickerAmt + this.lightStrength;
		this.shadowLight.color = new Color(this.baseLight.r * num2, this.baseLight.g * num2, this.baseLight.b * num2, 1f);
	}
}
