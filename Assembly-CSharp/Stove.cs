using System;
using UnityEngine.Networking;

public class Stove : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountN = 0.4f;
		this.shiftAmountEW = 0.2f;
		base.NetworknoLight = true;
		base.Networkinteractable = false;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 30;
		this.customShadow = true;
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

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe3()
	{
		if (this.gc.serverPlayer || !this.objectBeingThrown)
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
