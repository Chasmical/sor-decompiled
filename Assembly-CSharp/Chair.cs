using System;
using UnityEngine.Networking;

public class Chair : ObjectReal
{
	protected override void Awake()
	{
		base.Awake();
		base.NetworknoLight = true;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.bulletsCanPass = true;
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 30;
		this.pickUppable = true;
		this.customShadow = true;
	}

	protected override void Start()
	{
		base.Start();
		if (base.name.Contains("Chair2"))
		{
			base.NetworkdamageThreshold = 5;
		}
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
