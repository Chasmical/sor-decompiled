using System;
using UnityEngine;

public class SimpleAnimation : MonoBehaviour
{
	public float width = 8f;

	public float speed = 1f;

	private Vector3 pos;

	private void Start()
	{
		this.pos = base.transform.position;
	}

	private void Update()
	{
		base.transform.position = this.pos + Vector3.right * Mathf.Sin(Time.time * this.speed) * this.width;
	}
}
