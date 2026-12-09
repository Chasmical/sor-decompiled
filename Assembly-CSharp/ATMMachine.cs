using System;
using System.Collections;
using System.Collections.Generic;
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

	public bool readyForDelivery
	{
		get
		{
			return this.ora.bool2;
		}
		set
		{
			this.ora.bool2 = value;
		}
	}

	public bool collectedPart
	{
		get
		{
			return this.ora.bool3;
		}
		set
		{
			this.ora.bool3 = value;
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
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.noStrikesIfDestroyed = true;
		this.vendingMachine = true;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || !base.hackable || this.didSpitOutMoney || this.readyForDelivery || this.collectedPart)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = base.hackable;
		worldData.boolList2[elementPosition] = this.didSpitOutMoney;
		worldData.boolList3[elementPosition] = this.readyForDelivery;
		worldData.boolList4[elementPosition] = this.collectedPart;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		base.hackable = worldData.boolList[elementPosition];
		this.didSpitOutMoney = worldData.boolList2[elementPosition];
		this.readyForDelivery = worldData.boolList3[elementPosition];
		this.collectedPart = worldData.boolList4[elementPosition];
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.didSpitOutMoney)
		{
			this.didSpitOutMoney = false;
		}
		if (this.readyForDelivery)
		{
			this.readyForDelivery = false;
		}
		this.destroyingItem = false;
		if (this.collectedPart)
		{
			this.collectedPart = false;
		}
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
		base.AddExtraColliderWallS();
	}

	private IEnumerator FillWhenPossible()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		yield return null;
		this.specialInvDatabase.FillSpecialInv();
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBrokenShowButtons())
		{
			base.ShowObjectButtons();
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
			if (!this.didSpitOutMoney)
			{
				this.buttons.Add("SpitOutMoney");
			}
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else
		{
			bool flag = false;
			if (this.readyForDelivery && (this.interactingAgent.inventory.HasItem("CourierPackage") || this.interactingAgent.inventory.HasItem("CourierPackageBroken")))
			{
				this.buttons.Add("DeliverPackage");
				this.buttonPrices.Add(0);
				this.buttonsExtra.Add("");
			}
			if (!this.gc.challenges.Contains("Sandbox") && !this.gc.challenges.Contains("SpeedRun") && !this.gc.challenges.Contains("SpeedRun2") && !this.gc.customCampaign && !this.gc.wasLevelEditing)
			{
				this.buttons.Add("StoreItem");
				this.buttonPrices.Add(0);
				this.buttonsExtra.Add("");
				flag = true;
			}
			if (!this.specialInvDatabase.isEmpty() && !this.gc.challenges.Contains("SpeedRun") && !this.gc.challenges.Contains("SpeedRun2") && !this.gc.customCampaign && !this.gc.wasLevelEditing)
			{
				this.buttons.Add("RetrieveStoredItem");
				this.buttonPrices.Add(0);
				this.buttonsExtra.Add("");
				this.buttons.Add("DestroyItem");
				this.buttonPrices.Add(0);
				this.buttonsExtra.Add("");
				flag = true;
			}
			if (this.interactingAgent.statusEffects.hasStatusEffect("InDebt") || this.interactingAgent.statusEffects.hasStatusEffect("InDebt2") || this.interactingAgent.statusEffects.hasStatusEffect("InDebt3"))
			{
				this.buttons.Add("PayBackDebt");
				this.buttonPrices.Add(this.interactingAgent.CalculateDebt());
				this.buttonsExtra.Add("");
				flag = true;
			}
			if (this.interactingAgent.statusEffects.hasStatusEffect("OweCops1") || this.interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
			{
				this.buttons.Add("PayCops");
				if (this.interactingAgent.statusEffects.hasStatusEffect("OweCops1"))
				{
					this.buttonPrices.Add(base.determineMoneyCost("PayCops1"));
				}
				else if (this.interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
				{
					this.buttonPrices.Add(base.determineMoneyCost("PayCops2"));
				}
				this.buttonsExtra.Add("");
				flag = true;
			}
			if (this.interactingAgent.bigQuest == "Hobo" && !this.gc.loadLevel.LevelContainsMayor())
			{
				this.buttons.Add("PutMoneyTowardHome");
				this.buttonPrices.Add(base.determineMoneyCost("PutMoneyTowardHome"));
				this.buttonsExtra.Add("");
				flag = true;
			}
			base.ShowCollectAlienPartButton();
			if (base.CanCollectAlienPart())
			{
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
		if (buttonText != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(buttonText);
			if (num <= 703927803U)
			{
				if (num <= 151015598U)
				{
					if (num != 76147087U)
					{
						if (num == 151015598U)
						{
							if (buttonText == "PayCops")
							{
								this.PayCops();
								base.StopInteraction();
								return;
							}
						}
					}
					else if (buttonText == "PayBackDebt")
					{
						this.PayBackDebt();
						base.StopInteraction();
						return;
					}
				}
				else if (num != 679550631U)
				{
					if (num != 696556238U)
					{
						if (num == 703927803U)
						{
							if (buttonText == "FundResearch")
							{
								this.FundResearch();
								base.StopInteraction();
								return;
							}
						}
					}
					else if (buttonText == "DeliverPackage")
					{
						this.DeliverPackage(this.interactingAgent, false, false, 0);
						base.StopInteraction();
						return;
					}
				}
				else if (buttonText == "SpitOutMoney")
				{
					this.gc.audioHandler.Play(this.interactingAgent, "Success");
					this.SpitOutMoney(this.interactingAgent);
					base.StopInteraction();
					return;
				}
			}
			else if (num <= 2364254950U)
			{
				if (num != 2146114034U)
				{
					if (num == 2364254950U)
					{
						if (buttonText == "DestroyItem")
						{
							this.destroyingItem = true;
							base.ShowNPCChest();
							return;
						}
					}
				}
				else if (buttonText == "PutMoneyTowardHome")
				{
					this.PutMoneyTowardHome();
					base.StopInteraction();
					return;
				}
			}
			else if (num != 2375140201U)
			{
				if (num != 3668633549U)
				{
					if (num == 3758163014U)
					{
						if (buttonText == "WithdrawInvestment")
						{
							this.WithdrawInvestment();
							base.StopInteraction();
							return;
						}
					}
				}
				else if (buttonText == "StoreItem")
				{
					base.ShowUseOn("StoreItem");
					base.Say("ATMInstruction");
					return;
				}
			}
			else if (buttonText == "RetrieveStoredItem")
			{
				this.destroyingItem = false;
				base.ShowNPCChest();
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
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myAction);
			if (num <= 793595758U)
			{
				if (num <= 388861671U)
				{
					if (num != 360236071U)
					{
						if (num == 388861671U)
						{
							if (myAction == "FindDeliveryAgent")
							{
								this.FindDeliveryAgent(causerAgent, true, false);
							}
						}
					}
					else if (myAction == "DidPayCops")
					{
						this.DidPayCops(causerAgent);
					}
				}
				else if (num != 521767232U)
				{
					if (num != 679550631U)
					{
						if (num == 793595758U)
						{
							if (myAction == "FindDeliveryAgentBroken")
							{
								this.FindDeliveryAgent(causerAgent, true, true);
							}
						}
					}
					else if (myAction == "SpitOutMoney")
					{
						this.SpitOutMoney(causerAgent);
					}
				}
				else if (myAction == "PutMoneyTowardHome2")
				{
					this.PutMoneyTowardHome2();
				}
			}
			else if (num <= 2262819945U)
			{
				if (num != 1645705452U)
				{
					if (num == 2262819945U)
					{
						if (myAction == "DeliverPackageSuccess")
						{
							this.DeliverPackage(causerAgent, true, true, (int)extraFloat);
						}
					}
				}
				else if (myAction == "DeliverPackageSuccessBroken")
				{
					this.DeliverPackage(causerAgent, true, false, (int)extraFloat);
				}
			}
			else if (num != 2347574786U)
			{
				if (num != 3587263339U)
				{
					if (num == 3793417351U)
					{
						if (myAction == "PayBackDebt2")
						{
							this.PayBackDebt2();
						}
					}
				}
				else if (myAction == "FundResearch2")
				{
					this.FundResearch2();
				}
			}
			else if (myAction == "EndDelivery")
			{
				this.EndDelivery(true);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void PayBackDebt()
	{
		if (!base.moneySuccess(this.interactingAgent.CalculateDebt()))
		{
			base.StopInteraction();
			return;
		}
		this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt");
		this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt2");
		this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt3");
		this.gc.sessionData.debtAmount[this.interactingAgent.isPlayer - 1] = 0;
		base.PlayAnim("MachineOperate", this.interactingAgent);
		this.PayBackDebt2();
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
				return;
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("PaidDebtSelf");
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PayBackDebt2");
		}
	}

	public void PayCops()
	{
		if (this.interactingAgent.statusEffects.hasStatusEffect("OweCops1") || this.interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
		{
			bool flag = false;
			if (this.interactingAgent.statusEffects.hasStatusEffect("OweCops1"))
			{
				if (!base.moneySuccess(base.determineMoneyCost("PayCops1")))
				{
					base.StopInteraction();
				}
				else
				{
					flag = true;
				}
			}
			else if (this.interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
			{
				if (!base.moneySuccess(base.determineMoneyCost("PayCops2")))
				{
					base.StopInteraction();
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.DidPayCops(this.interactingAgent);
			}
		}
	}

	public void DidPayCops(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			if (causerAgent.statusEffects.hasStatusEffect("OweCops1"))
			{
				causerAgent.statusEffects.RemoveStatusEffect("OweCops1", true, false);
			}
			else if (causerAgent.statusEffects.hasStatusEffect("OweCops2"))
			{
				causerAgent.statusEffects.RemoveStatusEffect("OweCops2", true, false);
			}
			base.PlayAnim("MachineOperate", causerAgent);
			causerAgent.SayDialogue("PaidDebtSelf");
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if ((agent.isPlayer > 0 || (agent.employer != null && agent.employer != this.gc.dummyAgent)) && causerAgent.relationships.GetRel(agent) != "Hateful")
				{
					agent.statusEffects.AddStatusEffect("AboveTheLaw", true, true);
				}
			}
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				if (this.gc.playerAgentList[j] != causerAgent && this.gc.playerAgentList[j].statusEffects.hasTrait("MustPayCops"))
				{
					if (!this.gc.playerAgentList[j].statusEffects.hasStatusEffect("AboveTheLaw"))
					{
						this.gc.playerAgentList[j].statusEffects.AddStatusEffect("AboveTheLaw", true, true);
					}
					if (this.gc.playerAgentList[j].statusEffects.hasStatusEffect("OweCops1"))
					{
						this.gc.playerAgentList[j].statusEffects.RemoveStatusEffect("OweCops1", true, false);
					}
					else if (this.gc.playerAgentList[j].statusEffects.hasStatusEffect("OweCops2"))
					{
						this.gc.playerAgentList[j].statusEffects.RemoveStatusEffect("OweCops2", true, false);
					}
				}
			}
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "DidPayCops");
		causerAgent.SayDialogue("PaidDebtSelf");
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
			return;
		}
		this.gc.sessionData.investment[this.interactingAgent.isPlayer] = 0;
		this.interactingAgent.inventory.AddItem(invItem);
	}

	public void FundResearch()
	{
		if (!base.moneySuccess(base.determineMoneyCost("FundResearch")))
		{
			base.StopInteraction();
			return;
		}
		base.PlayAnim("MachineOperate", this.interactingAgent);
		this.FundResearch2();
	}

	public void FundResearch2()
	{
		if (this.interactingAgent.gc.serverPlayer)
		{
			this.gc.quests.AddBigQuestPoints(this.interactingAgent, "FundResearch");
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.SayDialogue("FundedResearchSelf");
				return;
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
			return;
		}
		if (!base.moneySuccess(base.determineMoneyCost("PutMoneyTowardHome")))
		{
			base.StopInteraction();
			return;
		}
		base.PlayAnim("MachineOperate", this.interactingAgent);
		this.PutMoneyTowardHome2();
	}

	public void PutMoneyTowardHome2()
	{
		if (this.interactingAgent.gc.serverPlayer)
		{
			this.gc.quests.AddBigQuestPoints(this.interactingAgent, "PutMoneyTowardHome");
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.SayDialogue("PutMoneyTowardHomeSelf");
				return;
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
		if (item.questItem || !(item.invItemName != "Money") || item.itemValue == 0 || item.CantDrop(this.interactingAgent) || item.cantStoreInATMMachine)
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
				this.specialInvDatabase.FindItem(item.invItemName);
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
			if (item.rechargeAmount != 0)
			{
				item.invItemCount = 1;
			}
			if (item.rechargeAmountInverse != 0)
			{
				item.invItemCount = item.rechargeAmountInverse;
			}
			this.specialInvDatabase.AddItem(item);
			int num2 = 0;
			while (num2 < this.specialInvDatabase.InvItemList.Count && !(this.specialInvDatabase.InvItemList[num2].invItemName == item.invItemName))
			{
				num2++;
			}
			for (int i = 0; i < this.specialInvDatabase.InvItemList.Count; i++)
			{
				if (i == 0)
				{
					this.gc.sessionDataBig.storedItem = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[i]);
				}
				else if (i == 1)
				{
					this.gc.sessionDataBig.storedItem2 = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[i]);
				}
				else if (i == 2)
				{
					this.gc.sessionDataBig.storedItem3 = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[i]);
				}
				else if (i == 3)
				{
					this.gc.sessionDataBig.storedItem4 = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[i]);
				}
				else if (i == 4)
				{
					this.gc.sessionDataBig.storedItem5 = this.gc.saveGame.GetItemLight(this.specialInvDatabase.InvItemList[i]);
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
			if (this.gc.streamingWorld)
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
			}
			else
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
			}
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
			this.gc.spawnerMain.SpillItem(position, invItem).startingOwner = 888;
			return;
		}
		if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
		{
			base.hackable = false;
		}
		this.didSpitOutMoney = true;
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "SpitOutMoney");
	}

	public Agent FindDeliveryAgent(Agent myPlayer, bool doTalk, bool brokenPackage)
	{
		int num = 6;
		if (myPlayer.statusEffects.hasTrait("MoreDeliveries") || (myPlayer.oma.superSpecialAbility && myPlayer.agentName == "Courier"))
		{
			num = 10;
		}
		if (myPlayer.deliveriesMade >= num)
		{
			myPlayer.SayDialogue("DeliveriesDone");
			if (doTalk)
			{
				this.gc.audioHandler.Play(myPlayer, "CantDo");
			}
			return null;
		}
		List<Agent> list = new List<Agent>();
		bool flag = false;
		if (!this.gc.loadLevel.LevelContainsMayor())
		{
			int num2 = 3;
			if (myPlayer.deliveriesMade == 0)
			{
				num2 = 4;
			}
			for (int i = 0; i < num2; i++)
			{
				int num3 = 25;
				if (i == 1)
				{
					num3 = 20;
				}
				else if (i == 2)
				{
					num3 = 15;
				}
				else if (i == 3)
				{
					num3 = 0;
				}
				if (list.Count == 0)
				{
					for (int j = 0; j < this.gc.agentList.Count; j++)
					{
						Agent agent = this.gc.agentList[j];
						bool flag2 = false;
						if (agent.hasStartingChunkReal && (agent.startingChunkReal.description == "Apartments" || agent.startingChunkReal.description == "House" || agent.startingChunkReal.description == "OfficeBuilding" || agent.startingChunkReal.description == "HouseUptown" || agent.startingChunkReal.description == "Cabin" || agent.startingChunkReal.description == "MilitaryOutpost" || agent.startingChunkReal.description == "Farm" || agent.startingChunkReal.description == "Cave"))
						{
							flag2 = true;
						}
						if (agent.oma.hasCourierPackage)
						{
							flag = true;
							break;
						}
						if ((agent.agentName == "Shopkeeper" || agent.agentName == "DrugDealer" || agent.agentName == "Clerk" || agent.agentName == "Bartender" || flag2) && (agent.hasStartingChunkReal || agent.ownerID != 0) && agent.startingChunkRealDescription != "DeportationCenter" && agent.startingChunkRealDescription != "ConfiscationCenter" && agent.defaultGoalCode != goalType.WanderFar)
						{
							relStatus relCode = agent.relationships.GetRelCode(myPlayer);
							bool flag3 = true;
							if (myPlayer.deliveriesMade == 0)
							{
								flag3 = Vector2.Distance(agent.tr.position, myPlayer.tr.position) > (float)num3;
							}
							bool flag4 = Vector2.Distance(agent.tr.position, this.tr.position) > (float)num3;
							if ((agent.startingChunk != 0 || agent.ownerID != 0) && agent.oma.modProtectsProperty != 1 && agent.prisoner == 0 && !agent.isBigQuestObject && !agent.dead && relCode != relStatus.Hostile && relCode != relStatus.Annoyed && flag4 && flag3 && !agent.oma.previouslyHadCourierPackage && !agent.statusEffects.hasTrait("CantSpeakEnglish") && !agent.QuestInvolvementFull())
							{
								list.Add(agent);
							}
						}
					}
				}
			}
		}
		if (flag)
		{
			if (myPlayer.localPlayer)
			{
				this.gc.audioHandler.Play(myPlayer, "CantDo");
				if (!myPlayer.statusEffects.hasStatusEffect("DeliverPackage"))
				{
					myPlayer.SayDialogue("OtherPlayerDelivering");
				}
				else
				{
					myPlayer.SayDialogue("SomeoneHasPackage");
				}
			}
		}
		else
		{
			if (list.Count > 0)
			{
				Agent agent2;
				if (!this.gc.serverPlayer)
				{
					if (brokenPackage)
					{
						this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "FindDeliveryAgentBroken");
					}
					else
					{
						this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "FindDeliveryAgent");
					}
					agent2 = list[global::UnityEngine.Random.Range(0, list.Count)];
				}
				else
				{
					agent2 = list[global::UnityEngine.Random.Range(0, list.Count)];
					string text = "Chose Delivery Agent: ";
					Agent agent3 = agent2;
					Debug.Log(text + ((agent3 != null) ? agent3.ToString() : null));
					agent2.oma.hasCourierPackage = true;
					agent2.SpawnNewMapMarker();
					myPlayer.oma.NetworkbigQuestTarget1 = "x";
					if (this.gc.multiplayerMode)
					{
						this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent2.objectNetID, "Courier", false);
					}
					agent2.agentInteractions.BecomeFriendlyWithAlliesAllInChunk(agent2, myPlayer);
				}
				if (myPlayer.localPlayer)
				{
					if (!brokenPackage)
					{
						this.gc.audioHandler.Play(myPlayer, "UseDeliveryApp");
					}
				}
				return agent2;
			}
			bool flag5 = true;
			for (int k = 0; k < this.gc.soundHelperList.Count; k++)
			{
				if (this.gc.soundHelperList[k].clipName == "BuyItem")
				{
					flag5 = false;
					break;
				}
			}
			if (flag5)
			{
				this.gc.audioHandler.Play(myPlayer, "CantDo");
			}
			myPlayer.SayDialogue("NoDeliveryNoAgentsNeed");
		}
		return null;
	}

	public void DeliverPackage(Agent causerAgent, bool knowResult, bool resultSuccess, int effectTime)
	{
		bool flag = false;
		if (causerAgent.inventory.HasItem("CourierPackageBroken") || (knowResult && !resultSuccess))
		{
			flag = true;
		}
		if (causerAgent.inventory.HasItem("CourierPackage") || (knowResult && resultSuccess) || flag)
		{
			int num = 6;
			if (causerAgent.statusEffects.hasTrait("MoreDeliveries") || (causerAgent.oma.superSpecialAbility && causerAgent.agentName == "Courier"))
			{
				num = 10;
			}
			if (causerAgent.localPlayer)
			{
				if (this.nonQuestObjectMarker != null)
				{
					global::UnityEngine.Object.Destroy(this.nonQuestObjectMarker);
				}
				if (!flag)
				{
					InvItem invItem = new InvItem();
					invItem.invItemName = "Money";
					invItem.invItemCount = 5 + causerAgent.deliveriesMade * 2;
					if (causerAgent.statusEffects.hasTrait("MoreMoneyFromDeliveries") || (causerAgent.oma.superSpecialAbility && causerAgent.agentName == "Courier"))
					{
						invItem.invItemCount *= 2;
					}
					invItem.SetupDetails(false);
					causerAgent.inventory.AddItem(invItem);
				}
				causerAgent.courierPackageDamage = 0f;
			}
			if (this.gc.serverPlayer)
			{
				causerAgent.deliveriesMade++;
				Agent agent = this.interactingAgent;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].statusEffects.hasStatusEffect("DeliverPackage"))
					{
						agent = this.gc.playerAgentList[i];
						if (effectTime == 0)
						{
							foreach (StatusEffect statusEffect in agent.statusEffects.StatusEffectList)
							{
								if (statusEffect.statusEffectName == "DeliverPackage")
								{
									effectTime = statusEffect.curTime;
									break;
								}
							}
						}
						this.gc.playerAgentList[i].statusEffects.RemoveStatusEffect("DeliverPackage", false);
					}
				}
				if (!flag)
				{
					this.gc.quests.AddBigQuestPoints(causerAgent, "DeliverPackage");
				}
				Agent agent2 = this.FindDeliveryAgent(causerAgent, false, flag);
				if (!(agent2 != null) || causerAgent.deliveriesMade >= num)
				{
					if (this.interactingAgent.localPlayer)
					{
						if (flag)
						{
							causerAgent.SayDialogue("DeliveryFail");
							this.gc.audioHandler.Play(this.interactingAgent, "Fail");
						}
						else
						{
							causerAgent.SayDialogue("DeliverySuccess");
							this.gc.audioHandler.Play(this.interactingAgent, "DeliverPackage");
						}
					}
					this.EndDelivery(true);
					return;
				}
				agent2.pathfindingAI.FindPathDist(this.tr.position, agent, "AtATM", effectTime, flag);
				if (this.interactingAgent.localPlayer)
				{
					if (flag)
					{
						this.gc.audioHandler.Play(this.interactingAgent, "Fail");
						return;
					}
					this.gc.audioHandler.Play(this.interactingAgent, "DeliverPackage");
					return;
				}
			}
			else
			{
				causerAgent.deliveriesMade++;
				foreach (StatusEffect statusEffect2 in causerAgent.statusEffects.StatusEffectList)
				{
					if (statusEffect2.statusEffectName == "DeliverPackage")
					{
						effectTime = statusEffect2.curTime;
						break;
					}
				}
				if (flag)
				{
					causerAgent.objectMult.ObjectAction(this.objectNetID, "DeliverPackageSuccessBroken", (float)effectTime);
				}
				else
				{
					causerAgent.objectMult.ObjectAction(this.objectNetID, "DeliverPackageSuccess", (float)effectTime);
				}
				if (this.FindDeliveryAgent(causerAgent, false, flag) != null && causerAgent.deliveriesMade < num)
				{
					if (flag)
					{
						this.gc.audioHandler.Play(this.interactingAgent, "Fail");
						return;
					}
					this.gc.audioHandler.Play(this.interactingAgent, "DeliverPackage");
					return;
				}
				else
				{
					if (flag)
					{
						causerAgent.SayDialogue("DeliveryFail");
						this.gc.audioHandler.Play(this.interactingAgent, "Fail");
					}
					else
					{
						causerAgent.SayDialogue("DeliverySuccess");
						this.gc.audioHandler.Play(this.interactingAgent, "DeliverPackage");
					}
					this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "EndDelivery");
				}
			}
		}
	}

	public void EndDelivery(bool reallyEnded)
	{
		this.isBigQuestObject = false;
		this.readyForDelivery = false;
		this.gc.quests.bigQuestObjectList.Remove(this);
		if (this.nonQuestObjectMarker != null)
		{
			global::UnityEngine.Object.Destroy(this.nonQuestObjectMarker);
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.oma.hasCourierPackage)
			{
				reallyEnded = true;
				agent.oma.hasCourierPackage = false;
				agent.oma.previouslyHadCourierPackage = false;
				this.gc.quests.bigQuestObjectList.Remove(agent);
				agent.isBigQuestObject = false;
				agent.oma.NetworkbigQuestTarget1 = "x";
				if (agent.nonQuestObjectMarker != null)
				{
					agent.nonQuestObjectMarker.DestroyMe();
				}
				agent.MinimapDisplay();
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcRecreateQuestMarker(agent.objectNetID);
				}
			}
		}
		if (reallyEnded)
		{
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent2 = this.gc.agentList[j];
				if (agent2.oma.previouslyHadCourierPackage)
				{
					agent2.oma.previouslyHadCourierPackage = false;
				}
			}
		}
		base.MinimapDisplay();
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.CallRpcRecreateQuestMarker(this.objectNetID);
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
			return;
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			base.DestroyMe(damagerObject);
			if (this.gc.serverPlayer)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].statusEffects.hasStatusEffect("DeliverPackage"))
					{
						this.gc.playerAgentList[i].statusEffects.RemoveStatusEffect("DeliverPackage");
					}
				}
			}
		}
	}
}
