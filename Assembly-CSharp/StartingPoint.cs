using System;

public class StartingPoint : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.chestMoneyTier = 3;
		base.interactable = false;
		this.gc.startingPoint = this;
		this.notRealObject = true;
		this.innerHelperObject = true;
		base.damageAccumulates = false;
		base.damageThreshold = 30;
		this.dontRecycleOrDestroy = true;
	}

	public override void RevertAllVars()
	{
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
}
