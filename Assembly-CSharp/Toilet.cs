using System;
using UnityEngine;
using UnityEngine.Networking;

public class Toilet : ObjectReal
{
	protected override void Awake()
	{
		base.Awake();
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
			bool flag = false;
			if (damagerObject != null && damagerObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)damagerObject;
				if (agent.isPlayer > 0 && !agent.localPlayer)
				{
					flag = true;
				}
			}
			Vector3 position = this.tr.position;
			if (this.direction == "S")
			{
				position = new Vector3(this.tr.position.x, this.tr.position.y - 0.08f, this.tr.position.z);
			}
			this.gc.spawnerMain.SpawnExplosion(damagerObject, position, "Water", false, -1, false, flag);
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
