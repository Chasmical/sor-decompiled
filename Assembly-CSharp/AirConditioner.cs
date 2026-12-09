using System;
using UnityEngine;
using UnityEngine.Networking;

public class AirConditioner : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.destroyIfBetweenWalls = true;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 30;
		this.customShadow = true;
		this.breakForAthleteQuest = true;
		this.ambientAudio = "AirFiltrationAmbience";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.objectSprite.transform.Find("RealSprite").transform.localPosition = Vector3.zero;
		this.objectSprite.transform.Find("RealSprite").transform.localScale = Vector3.one;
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
		base.StartCoroutine(base.WaitToStartAmbientAudio());
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		for (int i = 0; i < this.gc.gasesList.Count; i++)
		{
			Gas gas = this.gc.gasesList[i];
			if (this.startingChunk == gas.startingChunk)
			{
				this.interactingAgent.SayDialogue("AlreadyGassing");
				base.StopInteraction();
				return;
			}
		}
		if (!base.isBroken())
		{
			bool flag = false;
			for (int j = 0; j < this.interactingAgent.inventory.InvItemList.Count; j++)
			{
				if (this.playerHasUsableItem(this.interactingAgent.inventory.InvItemList[j]))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				base.ShowObjectButtons();
			}
			else
			{
				this.interactingAgent.SayDialogue("CantUseAirConditioner");
				base.StopInteraction();
			}
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.buttons.Add("InsertItem");
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "InsertItem")
			{
				base.ShowUseOn("InsertItem");
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = myAction;
			if (extraString != string.Empty && extraString != null)
			{
				invItem.contents.Add(extraString);
			}
			invItem.SetupDetails(true);
			this.CreateGas(invItem);
		}
		this.noMoreObjectActions = false;
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.invItemName == "Syringe" || item.invItemName == "Cocktail" || (item.itemType == "Consumable" && item.Categories.Contains("Drugs")))
		{
			if (combineType == "Combine")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, item, 2f, true, "Polluting"));
			}
			return true;
		}
		return false;
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.invItemName == "Syringe" || myItem.invItemName == "Cocktail" || (myItem.itemType == "Consumable" && myItem.Categories.Contains("Drugs"));
	}

	public override void FinishedOperating()
	{
		this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 1);
		this.CreateGas(this.operatingItem);
		this.operatingAgent.skillPoints.AddPoints("PoisonAirPoints");
		base.StopInteraction();
	}

	public void CreateGas(InvItem item)
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "GasVent" && this.startingChunk == objectReal.startingChunk)
				{
					GasVent gasVent = (GasVent)objectReal;
					if (item.invItemName.Contains("Syringe") || item.invItemName == "Cocktail")
					{
						gasVent.contents.Add(item.contents[0]);
						gasVent.syringe = item;
					}
					else if (item.itemType == "Consumable" && item.Categories.Contains("Drugs"))
					{
						gasVent.contents.Add(item.statusEffect);
					}
				}
			}
			base.SwitchLinkOperate("GasVents", null, this.interactingAgent);
			this.gc.unlocks.DoUnlockProgress("Scientist", "Agent", 1);
		}
		else
		{
			if (item.invItemName.Contains("Syringe") || item.invItemName == "Cocktail")
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, item.invItemName, item.contents[0]);
			}
			else if (item.itemType == "Consumable" && item.Categories.Contains("Drugs"))
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, item.invItemName);
			}
			this.gc.unlocks.DoUnlockProgress("Scientist", "Agent", 1);
		}
		base.PlayAnim("MachineOperate", this.interactingAgent);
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
