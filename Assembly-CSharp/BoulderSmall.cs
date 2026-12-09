using System;
using UnityEngine;
using UnityEngine.Networking;

public class BoulderSmall : ObjectReal
{
	public void SetVars()
	{
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 100;
		base.NetworkdamageAccumulates = false;
		this.pickUppable = true;
		this.customShadow = true;
		base.NetworkfireProof = true;
		this.lightAlpha = 64;
		this.simpleObject = true;
		base.NetworkcantMakeFollowersAttack = true;
		this.noMetallicSound = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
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
		if (this.gc.percentChance(50))
		{
			this.spr.SetSprite("BoulderSmall2");
		}
		this.objectCollider.size = new Vector2(0.4f, 0.2f);
		this.objectCollider.offset = new Vector2(0f, 0.12f);
		this.objectHitbox.size = new Vector2(0.56f, 0.56f);
		this.objectHitbox.offset = new Vector2(0f, 0f);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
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
