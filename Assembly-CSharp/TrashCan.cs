using System;
using UnityEngine;

public class TrashCan : ObjectReal
{
	private GameObject astar;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.destroyIfBetweenWalls = true;
		this.chestMoneyTier = 1;
		this.chestReal = true;
		base.damageThreshold = 5;
		this.pickUppable = true;
		this.customShadow = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.interactable = false;
		}
		this.itemObjectStatusEffect = "Poisoned";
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

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(base.RemoveIfNextToObject());
		base.AddExtraColliderWallS();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowChest();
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
