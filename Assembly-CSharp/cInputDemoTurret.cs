using System;
using UnityEngine;

public class cInputDemoTurret : MonoBehaviour
{
	public GameObject rocketPrefab;

	public Transform shootPoint;

	public Transform target;

	private float damping = 20f;

	private float shootDelay = 3f;

	private float shootTime;

	private void Start()
	{
		this.shootDelay = (float)global::UnityEngine.Random.Range(3, 7);
		this.shootTime = this.shootDelay;
	}

	private void Update()
	{
		if (this.target && base.transform.FindChild("Box10").GetComponent<Renderer>().isVisible)
		{
			Quaternion quaternion = Quaternion.LookRotation(this.target.position - base.transform.position);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, Time.deltaTime * this.damping);
			base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
			if (Time.time > this.shootTime)
			{
				this.Shoot();
				this.shootTime = Time.time + this.shootDelay;
			}
		}
	}

	private void Shoot()
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.rocketPrefab, this.shootPoint.position, Quaternion.identity);
		gameObject.transform.LookAt(this.target);
		gameObject.tag = "Enemy";
	}
}
