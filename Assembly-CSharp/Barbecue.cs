using System;
using UnityEngine;
using UnityEngine.Networking;

public class Barbecue : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		base.NetworkfireProof = false;
		this.fireDoesntDamage = true;
		this.canStartFireInObject = true;
		this.customShadow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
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

	public override void StartFireInObject()
	{
		if (this.attachedParticleEffect == null)
		{
			base.StartFireInObject();
			Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y + 0.24f, this.tr.position.z);
			this.attachedParticleEffect = this.gc.spawnerMain.SpawnParticleEffect("FireBarrel", vector, 0f).GetComponent<ParticleEffect>();
			this.attachedParticleEffect.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
			this.myParticleSystem = this.attachedParticleEffect.GetComponent<ParticleSystem>();
			this.gc.audioHandler.Play(this, "FlamingBarrelCrackle");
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
