using System;
using UnityEngine;

public class CapsuleMachine : ObjectReal
{
	public int normalPrice;

	public bool hacked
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

	public int numPurchases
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

	public bool collectedPart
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

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 15;
		base.hackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.vendingMachine = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.hacked)
		{
			this.hacked = false;
		}
		if (this.numPurchases != 0)
		{
			this.numPurchases = 0;
		}
		this.normalPrice = 0;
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
		if (this.streamingModified || !base.hackable || this.hacked || this.numPurchases != 0)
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
		worldData.boolList2[elementPosition] = this.hacked;
		worldData.intList[elementPosition] = this.numPurchases;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		base.hackable = worldData.boolList[elementPosition];
		this.hacked = worldData.boolList2[elementPosition];
		this.numPurchases = worldData.intList[elementPosition];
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
			if (this.numPurchases >= 3 && !this.gc.challenges.Contains("NoLimits"))
			{
				this.interactingAgent.SayDialogue("ObjectBroken");
				base.StopInteraction();
				return;
			}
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
			if (!this.hacked)
			{
				this.buttons.Add("LowerCapsuleMachinePrice");
			}
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else
		{
			this.buttons.Add("SpawnCapsuleItem");
			this.buttonPrices.Add(base.determineMoneyCost("CapsuleMachine"));
			base.ShowCollectAlienPartButton();
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "SpawnCapsuleItem")
			{
				this.SpawnCapsuleItem();
				return;
			}
			if (buttonText == "LowerCapsuleMachinePrice")
			{
				this.gc.audioHandler.Play(this.interactingAgent, "Success");
				this.LowerCapsuleMachinePrice(this.interactingAgent);
				base.StopInteraction();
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
			if (!(myAction == "LowerCapsuleMachinePrice"))
			{
				if (myAction == "IncreaseNumPurchases")
				{
					this.IncreaseNumPurchases();
				}
			}
			else
			{
				this.LowerCapsuleMachinePrice(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void LowerCapsuleMachinePrice(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.hacked = true;
			if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.hackable = false;
				return;
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "LowerCapsuleMachinePrice");
		}
	}

	public void IncreaseNumPurchases()
	{
		if (this.gc.serverPlayer)
		{
			int numPurchases = this.numPurchases;
			this.numPurchases = numPurchases + 1;
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreaseNumPurchases");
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

	public void SpawnCapsuleItem()
	{
		if (!this.interactingAgent.inventory.hasEmptySlot())
		{
			this.interactingAgent.inventory.PlayerFullResponse(this.interactingAgent);
			base.StopInteraction();
			return;
		}
		if (!base.moneySuccess(base.determineMoneyCost("CapsuleMachine")))
		{
			base.StopInteraction();
			return;
		}
		InvItem invItem = new InvItem();
		int num = 0;
		bool flag = false;
		while (num < 300 && (!(invItem.invItemName != "") || invItem.invItemName == null || flag))
		{
			flag = false;
			if (this.gc.streamingWorld)
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID + this.numPurchases);
			}
			else
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID + this.numPurchases);
			}
			invItem.invItemName = this.gc.randomSelection.RandomSelect("DefaultChallenge", "Items");
			if (this.gc.quests.ItemRemovedFromGame(invItem.invItemName))
			{
				invItem.invItemName = "";
			}
			invItem.invItemName = this.interactingAgent.agentInvDatabase.SwapWeaponTypes(invItem.invItemName);
			if (this.interactingAgent.inventory.HasItem(invItem.invItemName))
			{
				flag = true;
			}
			num++;
		}
		invItem.ItemSetup(true);
		invItem.invItemCount = invItem.rewardCount;
		invItem.ShowPickingUpText(this.interactingAgent);
		this.interactingAgent.inventory.AddItem(invItem);
		this.IncreaseNumPurchases();
		base.PlayAnim("MachineOperate", this.interactingAgent);
		base.StopInteraction();
	}
}
