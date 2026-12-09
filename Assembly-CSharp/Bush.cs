using System;
using UnityEngine;
using UnityEngine.Networking;

public class Bush : ObjectReal
{
	public void SetVars()
	{
		base.Networkinteractable = true;
		this.chestMoneyTier = 1;
		this.bulletsCanPass = true;
		base.NetworkdamageThreshold = 5;
		this.canSpill = false;
		this.pickUppable = false;
		this.simpleObject = true;
		this.mouseable = false;
		this.noDestroyEffects = true;
		this.noDamageSound = true;
		this.specialDestroySound = "BushDestroy";
		this.noDamageNoise = true;
		this.chargeSpecialDestroy = true;
		base.NetworknoLight = true;
		this.lowInteractionPriority = true;
		this.noInterest = true;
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
		this.interactingAgent.statusEffects.BecomeHidden(this);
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
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.objectMultExtra.hidden && Vector2.Distance(this.curPosition, agent.curPosition) < 0.64f)
				{
					agent.statusEffects.BecomeNotHidden();
					break;
				}
			}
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
