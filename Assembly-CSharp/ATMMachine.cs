using System;
using System.Collections;
using UnityEngine;

public class ATMMachine : ObjectReal
{
	public bool destroyingItem;

	public bool didSpitOutMoney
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
		base.damageThreshold = 30;
		base.hackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canExplosiveStimulate = true;
		this.noStrikesIfDestroyed = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.didSpitOutMoney = false;
		this.destroyingItem = false;
		base.GetComponent<Animator>().enabled = false;
		this.objectSprite.transform.Find("RealSprite").transform.localPosition = Vector3.zero;
		this.objectSprite.transform.Find("RealSprite").transform.localScale = Vector3.one;
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.specialInvDatabase = this.tr.Find("SpecialInventory").GetComponent<InvDatabase>();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.specialInvDatabase.RecycleAwake();
		this.specialInvDatabase.RecycleStart();
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(this.FillWhenPossible());
		base.MinimapDisplay();
	}

	private IEnumerator FillWhenPossible()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		yield return null;
		this.specialInvDatabase.FillSpecialInv();
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			base.ShowObjectButtons();
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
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
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if (!this.didSpitOutMoney)
			{
				this.buttons.Add("SpitOutMoney");
			}
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
		else
		{
			bool flag = false;
			if (!this.gc.challenges.Contains("Sandbox") && !this.gc.challenges.Contains("SpeedRun") && !this.gc.challenges.Contains("SpeedRun2"))
			{
				this.buttons.Add("StoreItem");
				this.buttonPrices.Add(0);
				this.buttonsExtra.Add(string.Empty);
				flag = true;
			}
			if (!this.specialInvDatabase.isEmpty() && !this.gc.challenges.Contains("SpeedRun") && !this.gc.challenges.Contains("SpeedRun2"))
			{
				this.buttons.Add("RetrieveStoredItem");
				this.buttonPrices.Add(0);
				this.buttonsExtra.Add(string.Empty);
				this.buttons.Add("DestroyStoredItem");
				this.buttonPrices.Add(0);
				this.buttonsExtra.Add(string.Empty);
				flag = true;
			}
			if (this.interactingAgent.statusEffects.hasStatusEffect("InDebt") || this.interactingAgent.statusEffects.hasStatusEffect("InDebt2") || this.interactingAgent.statusEffects.hasStatusEffect("InDebt3"))
			{
				this.buttons.Add("PayBackDebt");
				this.buttonPrices.Add(this.interactingAgent.CalculateDebt());
				this.buttonsExtra.Add(string.Empty);
				flag = true;
			}
			if (this.interactingAgent.bigQuest == "Hobo" && this.gc.levelTheme != 5)
			{
				this.buttons.Add("PutMoneyTowardHome");
				this.buttonPrices.Add(base.determineMoneyCost("PutMoneyTowardHome"));
				this.buttonsExtra.Add(string.Empty);
				flag = true;
			}
			if (!flag)
			{
				this.interactingAgent.SayDialogue("NoReasonToUse");
			}
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		switch (buttonText)
		{
		case "StoreItem":
			base.ShowUseOn("StoreItem");
			base.Say("ATMInstruction");
			return;
		case "RetrieveStoredItem":
			this.destroyingItem = false;
			base.ShowNPCChest();
			return;
		case "DestroyStoredItem":
			this.destroyingItem = true;
			base.ShowNPCChest();
			return;
		case "PayBackDebt":
			this.PayBackDebt();
			base.StopInteraction();
			return;
		case "WithdrawInvestment":
			this.WithdrawInvestment();
			base.StopInteraction();
			return;
		case "FundResearch":
			this.FundResearch();
			base.StopInteraction();
			return;
		case "PutMoneyTowardHome":
			this.PutMoneyTowardHome();
			base.StopInteraction();
			return;
		case "SpitOutMoney":
			this.gc.audioHandler.Play(this.interactingAgent, "Success");
			this.SpitOutMoney(this.interactingAgent);
			base.StopInteraction();
			return;
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "PayBackDebt2"))
			{
				if (!(myAction == "FundResearch2"))
				{
					if (!(myAction == "PutMoneyTowardHome2"))
					{
						if (myAction == "SpitOutMoney")
						{
							this.SpitOutMoney(causerAgent);
						}
					}
					else
					{
						this.PutMoneyTowardHome2();
					}
				}
				else
				{
					this.FundResearch2();
				}
			}
			else
			{
				this.PayBackDebt2();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void PayBackDebt()
	{
		if (!base.moneySuccess(this.interactingAgent.CalculateDebt()))
		{
			base.StopInteraction();
		}
		else
		{
			this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt");
			this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt2");
			this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt3");
			this.gc.sessionData.debtAmount[this.interactingAgent.isPlayer - 1] = 0;
			base.PlayAnim("MachineOperate", this.interactingAgent);
			this.PayBackDebt2();
		}
	}

	public void PayBackDebt2()
	{
		if (this.interactingAgent.gc.serverPlayer)
		{
			if (this.interactingAgent.gangStalking > 0)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].gang == this.interactingAgent.gangStalking)
					{
						this.gc.agentList[i].statusEffects.Vanish();
					}
				}
			}
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.SayDialogue("PaidDebtSelf");
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("PaidDebtSelf");
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PayBackDebt2");
		}
	}

	public void WithdrawInvestment()
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = "Money";
		invItem.ItemSetup(true);
		invItem.invItemCount = this.gc.FindStockMoney(this.gc.sessionData.investment[this.interactingAgent.isPlayer]);
		if (!this.interactingAgent.inventory.hasEmptySlotForItem(invItem))
		{
			this.interactingAgent.inventory.PlayerFullResponse(this.interactingAgent);
		}
		else
		{
			this.gc.sessionData.investment[this.interactingAgent.isPlayer] = 0;
			this.interactingAgent.inventory.AddItem(invItem);
		}
	}

	public void FundResearch()
	{
		if (!base.moneySuccess(base.determineMoneyCost("FundResearch")))
		{
			base.StopInteraction();
		}
		else
		{
			base.PlayAnim("MachineOperate", this.interactingAgent);
			this.FundResearch2();
		}
	}

	public void FundResearch2()
	{
		if (this.interactingAgent.gc.serverPlayer)
		{
			this.gc.quests.AddBigQuestPoints(this.interactingAgent, "FundResearch");
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.SayDialogue("FundedResearchSelf");
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("FundedResearchSelf");
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "FundResearch2");
		}
	}

	public void PutMoneyTowardHome()
	{
		if (this.interactingAgent.oma.bigQuestObjectCount >= 100 && !this.gc.challenges.Contains("NoLimits"))
		{
			this.interactingAgent.SayDialogue("CantPutMoreMoneyTowardHome");
		}
		else if (!base.moneySuccess(base.determineMoneyCost("PutMoneyTowardHome")))
		{
			base.StopInteraction();
		}
		else
		{
			base.PlayAnim("MachineOperate", this.interactingAgent);
			this.PutMoneyTowardHome2();
		}
	}

	public void PutMoneyTowardHome2()
	{
		if (this.interactingAgent.gc.serverPlayer)
		{
			this.gc.quests.AddBigQuestPoints(this.interactingAgent, "PutMoneyTowardHome");
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.SayDialogue("PutMoneyTowardHomeSelf");
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("PutMoneyTowardHomeSelf");
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PutMoneyTowardHome2");
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.questItem || !(item.invItemName != "Money") || item.itemValue == 0 || item.CantDrop(this.interactingAgent) || !(item.invItemName != "Syringe"))
		{
			return false;
		}
		if (!(combineType == "Combine"))
		{
			return true;
		}
		if (base.moneySuccess(base.determineMoneyCostSelling(item, item.itemValue, "ATMMachine")))
		{
			this.interactingAgent.inventory.DestroyItem(item);
			this.gc.audioHandler.Play(this.interactingAgent, "BuyItem");
			if (this.specialInvDatabase.HasItem(item.invItemName) && item.stackable && !item.isWeapon)
			{
				InvItem invItem = this.specialInvDatabase.FindItem(item.invItemName);
				if (invItem != null)
				{
				}
			}
			if (!this.specialInvDatabase.hasEmptySlotForItem(item))
			{
				int num = global::UnityEngine.Random.Range(0, this.specialInvDatabase.InvItemList.Count);
				if (this.specialInvDatabase.InvItemList[num] != null)
				{
					this.specialInvDatabase.DestroyItem(this.specialInvDatabase.InvItemList[num]);
				}
				else
				{
					this.specialInvDatabase.DestroyItem(this.specialInvDatabase.InvItemList[0]);
				}
			}
			this.specialInvDatabase.AddItem(item);
			for (int i = 0; i < this.specialInvDatabase.InvItemList.Count; i++)
			{
				if (this.specialInvDatabase.InvItemList[i].invItemName == item.invItemName)
				{
					break;
				}
			}
			for (int j = 0; j < this.specialInvDatabase.InvItemList.Count; j++)
			{
				if (j == 0)
				{
					this.gc.sessionDataBig.storedItem = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[j]);
				}
				else if (j == 1)
				{
					this.gc.sessionDataBig.storedItem2 = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[j]);
				}
				else if (j == 2)
				{
					this.gc.sessionDataBig.storedItem3 = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[j]);
				}
				else if (j == 3)
				{
					this.gc.sessionDataBig.storedItem4 = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[j]);
				}
				else if (j == 4)
				{
					this.gc.sessionDataBig.storedItem5 = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[j]);
				}
			}
			this.gc.unlocks.SaveUnlockData(true);
			base.Say("ATMItemStored");
			base.PlayAnim("MachineOperate", this.interactingAgent);
			base.StopInteraction();
			return true;
		}
		return false;
	}

	public void SpitOutMoney(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.hackable = false;
			}
			this.didSpitOutMoney = true;
			InvItem invItem = new InvItem();
			invItem.invItemName = "Money";
			invItem.ItemSetup(false);
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
			invItem.invItemCount = global::UnityEngine.Random.Range(10, 41);
			Vector3 position = this.tr.position;
			string direction = base.direction;
			if (direction != null)
			{
				if (!(direction == "N"))
				{
					if (!(direction == "S"))
					{
						if (!(direction == "E"))
						{
							if (direction == "W")
							{
								position = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y, this.tr.position.z);
							}
						}
						else
						{
							position = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y, this.tr.position.z);
						}
					}
					else
					{
						position = new Vector3(this.tr.position.x, this.tr.position.y - 0.16f, this.tr.position.z);
					}
				}
				else
				{
					position = new Vector3(this.tr.position.x, this.tr.position.y + 0.16f, this.tr.position.z);
				}
			}
			Item item = this.gc.spawnerMain.SpillItem(position, invItem);
			item.startingOwner = 888;
		}
		else
		{
			if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.hackable = false;
			}
			this.didSpitOutMoney = true;
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "SpitOutMoney");
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
		else if (damageAmount >= 5f)
		{
		}
	}
}
