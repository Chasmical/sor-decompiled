using System;
using UnityEngine;

public class ParticleEffect : MonoBehaviour
{
	private ParticleSystem ps;

	private GameController gc;

	private GameObject go;

	private void Awake()
	{
		this.ps = base.GetComponent<ParticleSystem>();
		this.gc = GameController.gameController;
		this.go = base.gameObject;
	}

	private void OnEnable()
	{
		this.gc.particleEffectsList.Add(this);
	}

	private void OnDisable()
	{
		this.gc.particleEffectsList.Remove(this);
	}

	public void UpdateParticleEffect()
	{
		if (this.ps && !this.ps.IsAlive())
		{
			this.go.Recycle();
		}
	}
}
