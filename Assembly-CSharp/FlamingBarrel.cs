using System;
using UnityEngine;
using UnityEngine.Networking;

public class FlamingBarrel : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 5;
		base.Networkinteractable = false;
		base.NetworknoLight = true;
		base.NetworkfireProof = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.aimAtObject = true;
		this.canStartFireInObject = true;
		this.ambientAudio = "FlamingBarrelCrackle";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		try
		{
			GameObject gameObject = this.tr.Find("LightTemp2(Clone)").gameObject;
			gameObject.Recycle();
			gameObject.transform.position = new Vector2(-100f, -100f);
		}
		catch
		{
		}
		this.savedDamagerObject = null;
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
		this.StartFireInObject();
	}

	public override void StartFireInObject()
	{
		this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Fire");
		if (this.attachedParticleEffect == null)
		{
			base.StartFireInObject();
			Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y + 0.24f, this.tr.position.z);
			this.attachedParticleEffect = this.gc.spawnerMain.SpawnParticleEffect("FireBarrel", vector, 0f).GetComponent<ParticleEffect>();
			this.attachedParticleEffect.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
			this.myParticleSystem = this.attachedParticleEffect.GetComponent<ParticleSystem>();
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
	}

	public override void StopFireInObject()
	{
		base.StopFireInObject();
		this.gc.audioHandler.Stop(this, "FlamingBarrelCrackle");
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.savedDamagerObject = damagerObject;
		base.DestroyMe(damagerObject);
	}

	public override void DestroyMe3()
	{
		if ((this.gc.serverPlayer || !this.objectBeingThrown) && this.attachedParticleEffect != null)
		{
			this.gc.spawnerMain.SpawnFire(this.tossedBy, this.tr.position);
		}
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
