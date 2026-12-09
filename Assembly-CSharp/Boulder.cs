using System;
using UnityEngine.Networking;

public class Boulder : ObjectReal
{
	protected override void Awake()
	{
		base.Awake();
		base.NetworknoLight = true;
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 100;
		base.NetworkdamageAccumulates = false;
		this.pickUppable = false;
		this.customShadow = true;
		base.NetworkfireProof = true;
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
