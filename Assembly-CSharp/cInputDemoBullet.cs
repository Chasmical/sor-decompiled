using System;
using UnityEngine;

public class cInputDemoBullet : MonoBehaviour
{
	public GameObject explosionPrefab;

	public AudioClip pewpew;

	private void Start()
	{
		base.gameObject.name = "Bullet";
		GameObject gameObject;
		if (GameObject.Find("Bullets") == null)
		{
			gameObject = new GameObject();
			gameObject.name = "Bullets";
		}
		else
		{
			gameObject = GameObject.Find("Bullets");
		}
		base.transform.parent = gameObject.transform;
		global::UnityEngine.Object.Destroy(base.gameObject, 3f);
	}

	private void Update()
	{
		base.transform.Translate(Vector3.forward * 20f * Time.deltaTime);
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position, Vector3.forward, out raycastHit, 0.5f))
		{
			string tag = raycastHit.collider.tag;
			if (tag != base.tag)
			{
				if (tag == "Enemy")
				{
					global::UnityEngine.Object.Destroy(base.gameObject);
					string name = raycastHit.transform.name;
					Transform transform;
					if (name != null)
					{
						if (name == "Bullet")
						{
							transform = raycastHit.collider.transform;
							goto IL_0135;
						}
						if (name == "Missile")
						{
							transform = raycastHit.collider.transform;
							goto IL_0135;
						}
						if (name == "anti Air Block")
						{
							transform = raycastHit.collider.transform;
							goto IL_0135;
						}
						if (name == "enemy boss")
						{
							transform = raycastHit.collider.transform;
							goto IL_0135;
						}
					}
					transform = raycastHit.collider.transform.parent;
					IL_0135:
					global::UnityEngine.Object.Destroy(transform.gameObject);
					global::UnityEngine.Object.Instantiate<GameObject>(this.explosionPrefab, transform.position, Quaternion.identity);
				}
				else if (tag == "Player")
				{
					GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
					global::UnityEngine.Object.Destroy(base.gameObject);
					global::UnityEngine.Object.Destroy(gameObject);
					global::UnityEngine.Object.Instantiate<GameObject>(this.explosionPrefab, gameObject.transform.position, Quaternion.identity);
				}
			}
		}
	}

	private void OnBecameInvisible()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
