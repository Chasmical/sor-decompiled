using System;
using UnityEngine;

public class PawnShopMachine : ObjectReal
{
	public float moneyEarnedClient;

	public int moneyLimit;

	public int hacked
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public float moneyEarned
	{
		get
		{
			return this.ora.objectFloat1;
		}
		set
		{
			this.ora.NetworkobjectFloat1 = value;
		}
	}

	public bool collectedPart
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 15;
		base.hackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		int num = Mathf.Clamp(this.gc.sessionDataBig.curLevelEndless, 1, 15);
		float num2 = 1f + (float)(num - 1) * 0.05f;
		this.moneyLimit = (int)(240f * num2);
		if (this.gc.challenges.Contains("NoLimits"))
		{
			this.moneyLimit = 999999;
		}
		this.vendingMachine = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.hacked != 0)
		{
			this.hacked = 0;
		}
		if (this.moneyEarned != 0f)
		{
			this.moneyEarned = 0f;
		}
		this.moneyEarnedClient = 0f;
		if (this.collectedPart)
		{
			this.collectedPart = false;
		}
		base.GetComponent<Animator>().enabled = false;
		this.objectSprite.transform.Find("RealSprite").transform.localPosition = Vector3.zero;
		this.objectSprite.transform.Find("RealSprite").transform.localScale = Vector3.one;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.hacked != 0 || !base.hackable || this.moneyEarned != 0f)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.intList[elementPosition] = this.hacked;
		worldData.boolList[elementPosition] = base.hackable;
		worldData.intList2[elementPosition] = (int)this.moneyEarned;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.hacked = worldData.intList[elementPosition];
		base.hackable = worldData.boolList[elementPosition];
		this.moneyEarned = (float)worldData.intList2[elementPosition];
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
		base.AddExtraColliderWallS();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBrokenShowButtons())
		{
			if (this.interactingAgent.bigQuest == "Alien" && this.interactingAgent.oma.bigQuestObjectCount < 3 && !this.interactingAgent.interactionHelper.interactingFar && !this.gc.loadLevel.LevelContainsMayor())
			{
				base.ShowObjectButtons();
				return;
			}
			this.SellItems();
		}
	}

	public void SellItems()
	{
		if (!base.isBroken())
		{
			if (this.moneyEarned >= (float)this.moneyLimit)
			{
				this.interactingAgent.SayDialogue("PawnShopMachineOut");
				this.gc.audioHandler.Play(this, "CantDo");
				base.StopInteraction();
				return;
			}
			this.moneyEarnedClient = this.moneyEarned;
			base.ShowUseOn("SellItem");
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken() && !this.tempNoOperating)
		{
			base.HackObject(agent);
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			base.DestroyLightReal();
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
		base.FinishedOperating();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if (this.hacked == 0)
			{
				this.buttons.Add("IncreasePawnShopMachinePrices");
			}
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else
		{
			this.buttons.Add("SellItems");
			base.ShowCollectAlienPartButton();
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "IncreasePawnShopMachinePrices")
			{
				this.gc.audioHandler.Play(this.interactingAgent, "Success");
				this.IncreasePawnShopMachinePrices(this.interactingAgent);
				base.StopInteraction();
				return;
			}
			if (buttonText == "SellItems")
			{
				this.SellItems();
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "IncreasePawnShopMachinePrices"))
			{
				if (myAction == "SetMoneyEarned")
				{
					this.moneyEarned = extraFloat;
				}
			}
			else
			{
				this.IncreasePawnShopMachinePrices(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void IncreasePawnShopMachinePrices(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.hacked = 1;
			if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.hackable = false;
				return;
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreasePawnShopMachinePrices");
		}
	}

	public override void CollectPart()
	{
		base.CollectPart();
		this.collectedPart = true;
	}

	public override bool CollectedPart()
	{
		return this.collectedPart;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (!item.questItem && item.invItemName != "Money" && item.itemValue != 0 && !item.CantDrop(this.interactingAgent))
		{
			if (combineType == "Combine")
			{
				if ((this.gc.serverPlayer && this.moneyEarned >= (float)this.moneyLimit) || (!this.gc.serverPlayer && this.moneyEarnedClient >= (float)this.moneyLimit))
				{
					this.interactingAgent.SayDialogue("PawnShopMachineOut");
					this.gc.audioHandler.Play(this, "CantDo");
				}
				else
				{
					int num = base.determineMoneyCostSelling(item, item.itemValue, "PawnShopMachine");
					if (this.hacked == 1)
					{
						num = (int)((float)num * 1.5f);
					}
					InvItem invItem = new InvItem();
					invItem.invItemName = "Money";
					invItem.invItemCount = num;
					invItem.ItemSetup(true);
					if (!this.interactingAgent.inventory.hasEmptySlotForItem(invItem))
					{
						this.interactingAgent.inventory.PlayerFullResponse(this.interactingAgent);
					}
					else
					{
						if (item.isArmor || item.isArmorHead || item.hasCharges || (item.isWeapon && item.itemType != "WeaponThrown"))
						{
							this.interactingAgent.inventory.DestroyItem(item);
						}
						else
						{
							this.interactingAgent.inventory.SubtractFromItemCount(item, 1);
						}
						this.interactingAgent.inventory.AddItem(invItem);
						this.gc.audioHandler.Play(this.interactingAgent, "BuyItem");
						this.interactingAgent.SayDialogue("PawnShopMachineItem");
						base.PlayAnim("MachineOperate", this.interactingAgent);
						this.moneyEarned += (float)num;
						this.moneyEarnedClient += (float)num;
						if (!this.gc.serverPlayer)
						{
							this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "SetMoneyEarned", this.moneyEarnedClient);
						}
					}
				}
			}
			return true;
		}
		return false;
	}
}
