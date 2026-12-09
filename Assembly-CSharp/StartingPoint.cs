using System;
using UnityEngine.Networking;

public class StartingPoint : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.chestMoneyTier = 3;
		base.interactable = false;
		this.gc.startingPoint = this;
		this.notRealObject = true;
		base.damageAccumulates = false;
		base.damageThreshold = 30;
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
