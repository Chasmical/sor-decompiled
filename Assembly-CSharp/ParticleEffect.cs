using System;
using System.Collections;
using UnityEngine;

public class ParticleEffect : MonoBehaviour
{
	private ParticleSystem ps;

	private GameController gc;

	private GameObject go;

	public bool fakeActive;

	public bool setStuff;

	private void Awake()
	{
		this.ps = base.GetComponent<ParticleSystem>();
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.setStuff = true;
	}

	public IEnumerator InitializeStuffLate()
	{
		yield return null;
		base.gameObject.SetActive(true);
		this.ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		yield break;
	}

	private void OnEnable()
	{
		if (!this.setStuff)
		{
			this.ps = base.GetComponent<ParticleSystem>();
			this.gc = GameController.gameController;
			this.go = base.gameObject;
			this.setStuff = true;
		}
		this.gc.particleEffectsList.Add(this);
		this.ps.Play();
	}

	private void OnDisable()
	{
		this.gc.particleEffectsList.Remove(this);
		this.ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
	}

	public void FakeSetActive()
	{
		this.fakeActive = true;
		this.OnEnable();
	}

	public void FakeSetInactive()
	{
		this.fakeActive = false;
		this.OnDisable();
	}

	public void UpdateParticleEffect()
	{
		if (this.ps && !this.ps.IsAlive())
		{
			this.go.Recycle();
		}
	}
}
