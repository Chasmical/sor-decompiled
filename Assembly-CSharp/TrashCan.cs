using System;
using UnityEngine;
using UnityEngine.Networking;

public class TrashCan : ObjectReal
{
	private GameObject astar;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.destroyIfBetweenWalls = true;
		this.chestMoneyTier = 1;
		this.chestReal = true;
		base.NetworkdamageThreshold = 5;
		this.pickUppable = true;
		this.customShadow = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.Networkinteractable = false;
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
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowChest();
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
