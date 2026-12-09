using System;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
	private float spin;

	private RectTransform rt;

	public Vector2 vel;

	public float speed = 3f;

	public void Start()
	{
		this.spin = ((global::UnityEngine.Random.value <= 0.5f) ? 1f : (-1f)) * global::UnityEngine.Random.Range(10f, 20f);
		this.vel = global::UnityEngine.Random.insideUnitCircle.normalized * this.speed;
	}

	public void FixedUpdate()
	{
		base.transform.rotation *= Quaternion.AngleAxis(this.spin * Time.deltaTime, Vector3.forward);
		Vector3 vector = base.transform.position + this.vel * Time.deltaTime;
		if (Mathf.Abs(vector.x) > 10f)
		{
			this.vel.x = -this.vel.x;
		}
		if (Mathf.Abs(vector.y) > 10f)
		{
			this.vel.y = -this.vel.y;
		}
		base.transform.position = vector;
	}
}
