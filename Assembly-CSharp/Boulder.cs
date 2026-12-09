using System;
using UnityEngine;
using UnityEngine.Networking;

public class Boulder : ObjectReal
{
	public void SetVars()
	{
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 100;
		base.NetworkdamageAccumulates = false;
		this.pickUppable = false;
		this.customShadow = true;
		base.NetworkfireProof = true;
		this.lightAlpha = 64;
		this.simpleObject = true;
		this.blocksView = true;
		base.NetworkcantMakeFollowersAttack = true;
		this.alwaysVisibleRogueVision = true;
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
		this.spr.transform.position = new Vector3(this.spr.transform.position.x, this.spr.transform.position.y + 0.16f, this.spr.transform.position.z);
		this.objectCollider.offset = new Vector2(0f, 0.04f);
		this.objectCollider.size = new Vector2(0.96f, 0.32f);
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
		base.DestroyMe(damagerObject);
		this.tr.Find("BoulderWall").gameObject.SetActive(false);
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
