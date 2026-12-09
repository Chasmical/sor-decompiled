using System;

public class Plant : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.noLight = true;
		base.interactable = false;
		base.damageThreshold = 5;
		this.pickUppable = true;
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
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}
}
