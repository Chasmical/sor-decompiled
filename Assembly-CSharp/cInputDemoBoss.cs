using System;
using UnityEngine;

public class cInputDemoBoss : MonoBehaviour
{
	public GameObject bulletPrefab;

	public Renderer renderedMesh;

	public Transform playerTransform;

	private float bulletTimer;

	private void Start()
	{
		if (base.GetComponent<Renderer>())
		{
			this.renderedMesh = base.GetComponent<Renderer>();
		}
	}

	private void Update()
	{
		if (!this.renderedMesh)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		base.transform.Translate(Vector3.forward * 5f * Time.deltaTime);
		if (this.playerTransform && this.renderedMesh.isVisible && Time.time > this.bulletTimer + 1.5f)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.bulletPrefab, base.transform.position, Quaternion.identity);
			gameObject.transform.LookAt(this.playerTransform);
			gameObject.tag = "Enemy";
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.bulletPrefab, base.transform.position, Quaternion.identity);
			Vector3 vector = new Vector3(this.playerTransform.position.x - 10f, this.playerTransform.position.y, this.playerTransform.position.z);
			gameObject.transform.LookAt(vector);
			gameObject.tag = "Enemy";
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.bulletPrefab, base.transform.position, Quaternion.identity);
			vector = new Vector3(this.playerTransform.position.x + 10f, this.playerTransform.position.y, this.playerTransform.position.z);
			gameObject.transform.LookAt(vector);
			gameObject.tag = "Enemy";
			this.bulletTimer = Time.time;
		}
	}
}
