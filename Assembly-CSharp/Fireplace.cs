using System;
using UnityEngine;
using UnityEngine.Networking;

public class Fireplace : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 30;
		base.NetworkdamageAccumulates = false;
		base.Networkinteractable = false;
		this.canStartFireInObject = true;
		this.pickUppable = false;
		this.customShadow = true;
		this.faceAwayFromWalls = true;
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

	protected override void Start()
	{
		base.Start();
		if (this.direction != "S")
		{
			base.RemoveMe();
		}
		else
		{
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.4f, base.transform.position.z);
			this.objectCollider.size = new Vector2(0.64f, 0.24f);
			this.objectCollider.offset = new Vector2(0f, 0.04f);
		}
	}

	public override void StartFireInObject()
	{
		if (this.attachedParticleEffect == null)
		{
			base.StartFireInObject();
			Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y - 0.32f, this.tr.position.z);
			this.attachedParticleEffect = this.gc.spawnerMain.SpawnParticleEffect("FireBarrel", vector, 0f).GetComponent<ParticleEffect>();
			this.attachedParticleEffect.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
			this.myParticleSystem = this.attachedParticleEffect.GetComponent<ParticleSystem>();
		}
	}

	public override void StopFireInObject()
	{
		base.StopFireInObject();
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
