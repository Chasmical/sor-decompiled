using System;
using UnityEngine;
using UnityEngine.Networking;

public class Toilet : ObjectReal
{
	public void SetVars()
	{
		base.NetworknoLight = true;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.NetworkdamageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.Networkinteractable = false;
		}
		this.itemObjectStatusEffect = "Poisoned";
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

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		this.interactingAgent.SayDialogue("ToiletWontGo");
		base.StopInteraction();
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (this.gc.serverPlayer)
		{
			Vector3 position = this.tr.position;
			if (this.direction == "S")
			{
				position = new Vector3(this.tr.position.x, this.tr.position.y - 0.08f, this.tr.position.z);
			}
			this.gc.spawnerMain.SpawnExplosion(damagerObject, position, "Water", false, -1, false, base.FindMustSpawnExplosionOnClients(damagerObject));
		}
		base.DestroyMe(damagerObject);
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
