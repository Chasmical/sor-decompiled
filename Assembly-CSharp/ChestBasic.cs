using System;
using UnityEngine.Networking;

public class ChestBasic : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.chestMoneyTier = 2;
		this.chestReal = true;
		base.NetworkdamageThreshold = 30;
		this.chestType = "Treasure";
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

	protected override void Start()
	{
		base.Start();
		base.MinimapDisplay();
		if (!(this.gc.levelType != "Tutorial") || this.gc.levelType != "HomeBase")
		{
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowChest();
		base.TreasureBonus(this.interactingAgent);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
			base.TreasureBonus(this.lastHitByAgent);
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
