using System;

public class CornerCombatHelper : ObjectReal
{
	public void SetVars()
	{
		this.notRealObject = true;
		this.innerHelperObject = true;
		base.interactable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
		this.dontRecycleOrDestroy = true;
		base.objectName = "CornerCombatHelper";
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
