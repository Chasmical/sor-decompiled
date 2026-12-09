using System;
using UnityEngine;

public class cInputDemoRocket : MonoBehaviour
{
	public GameObject explosionPrefab;

	private GameObject target;

	private float _startTime;

	private float _speed;

	private void Start()
	{
		this._startTime = Time.time;
		this.target = GameObject.FindWithTag("Player");
		base.gameObject.name = "Missile";
		global::UnityEngine.Object.Destroy(base.gameObject, 5f);
	}

	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player")
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			global::UnityEngine.Object.Destroy(this.target.gameObject);
			global::UnityEngine.Object.Instantiate<GameObject>(this.explosionPrefab, this.target.transform.position, Quaternion.identity);
		}
	}

	private void Update()
	{
		if (this.target)
		{
			this._speed = Mathf.Clamp(this._speed, Time.time - this._startTime + 6f, 10f);
			base.transform.LookAt(this.target.transform);
			base.transform.Translate(Vector3.forward * this._speed * Time.deltaTime);
			base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
