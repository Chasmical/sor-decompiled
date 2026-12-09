using System;
using System.Collections;

public class AmbientObject : ObjectReal
{
	public string ambientAudioForObject
	{
		get
		{
			return this.ora.objectString1;
		}
		set
		{
			this.ora.NetworkobjectString1 = value;
		}
	}

	public void SetVars()
	{
		this.notRealObject = true;
		base.interactable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.ambientAudioForObject != "")
		{
			this.ambientAudioForObject = "";
		}
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		this.ambientAudio = this.ambientAudioForObject;
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.WaitForAmbientAudio());
			return;
		}
		base.StartCoroutine(base.WaitToStartAmbientAudio());
	}

	private IEnumerator WaitForAmbientAudio()
	{
		while (this.ambientAudioForObject == "" || this.ambientAudioForObject == null)
		{
			yield return null;
		}
		this.ambientAudio = this.ambientAudioForObject;
		base.StartCoroutine(base.WaitToStartAmbientAudio());
		yield break;
	}
}
