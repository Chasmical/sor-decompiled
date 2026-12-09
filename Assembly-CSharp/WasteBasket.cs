using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class WasteBasket : ObjectReal
{
	[SyncVar]
	public bool itemPlanted;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.NetworkdamageThreshold = 15;
		this.plantable = true;
		this.pickUppable = true;
		this.customShadow = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.Networkinteractable = false;
		}
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkitemPlanted = false;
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
		if (this.gc.levelType != "HomeBase")
		{
			base.StartCoroutine(base.RemoveUseObjectIfNoQuest());
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		InvItem invItem = null;
		if (this.useForQuest == null)
		{
			for (int i = 0; i < this.gc.quests.unchangingQuestList.Count; i++)
			{
				if (this.gc.quests.unchangingQuestList[i].questType == "PlantItem")
				{
					invItem = this.interactingAgent.inventory.FindItem(this.gc.quests.unchangingQuestList[i].startingItem1.invItemName);
				}
			}
		}
		else
		{
			invItem = this.interactingAgent.inventory.FindItem(this.useForQuest.startingItem1.invItemName);
		}
		if (invItem != null)
		{
			this.lastHitByAgent = this.interactingAgent;
			this.interactingAgent.inventory.DestroyItem(invItem);
			this.objectInvDatabase.AddItem(invItem);
			this.PlantItem(this.interactingAgent);
			this.gc.OwnCheck(this.interactingAgent, this.go, "Normal", 0);
			base.StopInteraction();
		}
		else
		{
			this.interactingAgent.SayDialogue("CantPlant");
			base.StopInteraction();
		}
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "PlantItem")
			{
				this.PlantItem(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void determineCloserAgent()
	{
		if (this.lastHitByAgent == null)
		{
			float num = 100000f;
			this.lastHitByAgent = this.gc.playerAgent;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				float num2 = Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.tr.position);
				if (num2 < num && !this.gc.playerAgentList[i].ghost && !this.gc.playerAgentList[i].dead)
				{
					num = num2;
					this.lastHitByAgent = this.gc.playerAgentList[i];
				}
			}
		}
	}

	public void PlantItem(Agent causerAgent)
	{
		if (!this.itemPlanted)
		{
			if (this.gc.serverPlayer)
			{
				this.NetworkitemPlanted = true;
				this.determineCloserAgent();
				base.UseObjectForQuest(this.lastHitByAgent);
				base.Networkinteractable = false;
				this.objectSprite.SetHighlight("Off");
			}
			else
			{
				base.Networkinteractable = false;
				this.NetworkitemPlanted = true;
				this.objectSprite.SetHighlight("Off");
				causerAgent.objectMult.ObjectAction(this.objectNetID, "PlantItem");
			}
		}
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

	public bool NetworkitemPlanted
	{
		get
		{
			return this.itemPlanted;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.itemPlanted, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.itemPlanted);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.itemPlanted);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.itemPlanted = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.itemPlanted = reader.ReadBoolean();
		}
	}
}
