using System;
using UnityEngine;

public class AsteroidBullet : MonoBehaviour
{
	public Vector2 vel;

	public SpriteRenderer sr;

	public void Update()
	{
		base.transform.position += this.vel * Time.deltaTime;
	}
}
