using System;
using UnityEngine;

public class cInputDemoEnemy : MonoBehaviour
{
	public GameObject bulletPrefab;

	public Transform playerTransform;

	private float bulletTimer;

	private Transform _mesh;

	private Transform _turret;

	private void Start()
	{
		this._mesh = base.transform.FindChild("Mesh");
		this._turret = base.transform.FindChild("Turret");
	}

	private void Update()
	{
		if (!this._mesh.GetComponent<Renderer>().isVisible)
		{
			this.bulletTimer = Time.time - 1f;
		}
		base.transform.Translate(Vector3.forward * 5f * Time.deltaTime);
		if (this.playerTransform && this._mesh.GetComponent<Renderer>().isVisible && Time.time > this.bulletTimer + 1.5f)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.bulletPrefab, this._turret.position, Quaternion.identity);
			gameObject.transform.LookAt(this.playerTransform);
			gameObject.tag = "Enemy";
			this.bulletTimer = Time.time;
		}
	}
}
