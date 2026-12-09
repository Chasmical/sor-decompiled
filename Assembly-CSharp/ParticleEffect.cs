using System;
using UnityEngine;

public class ParticleEffect : MonoBehaviour
{
	private ParticleSystem ps;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
		this.ps = base.GetComponent<ParticleSystem>();
	}

	private void Update()
	{
		if (this.ps && !this.ps.IsAlive())
		{
			base.gameObject.Recycle();
		}
	}
}
