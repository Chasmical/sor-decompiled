using System;

public class Desk : ObjectReal
{
	public void SetVars()
	{
		base.noLight = true;
		this.bulletsCanPass = true;
		base.interactable = false;
		this.pickUppable = true;
		base.damageThreshold = 30;
		this.customShadow = true;
		this.fourDirection = true;
		this.breakForAthleteQuest = true;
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
