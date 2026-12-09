using System;

public class Bench : ObjectReal
{
	public void SetVars()
	{
		base.noLight = true;
		this.bulletsCanPass = true;
		base.interactable = false;
		base.damageThreshold = 30;
		this.pickUppable = true;
		this.customShadow = true;
		this.breakForAthleteQuest = true;
		this.chargeSpecialDestroy = true;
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
