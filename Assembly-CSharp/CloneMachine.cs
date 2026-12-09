using System;
using System.Collections.Generic;
using UnityEngine;

public class CloneMachine : ObjectReal
{
	public int itemsClonedClient;

	public int itemLimit;

	public int itemsCloned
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

	public int peopleCloned
	{
		get
		{
			return this.ora.objectInt2;
		}
		set
		{
			this.ora.objectInt2 = value;
		}
	}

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
		this.itemLimit = 3;
		if (this.gc.challenges.Contains("NoLimits"))
		{
			this.itemLimit = 999999;
		}
		this.vendingMachine = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.itemsCloned != 0)
		{
			this.itemsCloned = 0;
		}
		this.itemsClonedClient = 0;
		if (this.peopleCloned != 0)
		{
			this.peopleCloned = 0;
		}
		if (this.hacked)
		{
			this.hacked = false;
		}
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
		if (this.streamingModified || !base.hackable || this.hacked || this.itemsCloned != 0 || this.peopleCloned != 0)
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
		worldData.intList[elementPosition] = this.itemsCloned;
		worldData.intList2[elementPosition] = this.peopleCloned;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		base.hackable = worldData.boolList[elementPosition];
		this.hacked = worldData.boolList2[elementPosition];
		this.itemsCloned = worldData.intList[elementPosition];
		this.peopleCloned = worldData.intList2[elementPosition];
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
				this.buttons.Add("CloneRandomPerson");
			}
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else
		{
			this.buttons.Add("CloneItem");
			this.buttonPrices.Add(0);
			this.buttons.Add("CloneSelf");
			this.buttonPrices.Add(base.determineMoneyCost("CloneMachineAgent"));
			base.ShowCollectAlienPartButton();
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (!(buttonText == "CloneItem"))
			{
				if (buttonText == "CloneSelf")
				{
					if (this.interactingAgent.CanHaveMoreFollowers(true) && base.moneySuccess(buttonPrice))
					{
						this.CloneSelf(this.interactingAgent);
					}
					base.StopInteraction();
					return;
				}
				if (buttonText == "CloneRandomPerson")
				{
					bool flag = false;
					if (this.hiredHackerHacking)
					{
						flag = true;
					}
					if (this.interactingAgent.CanHaveMoreFollowers(true, false, flag))
					{
						this.CloneRandomPerson(this.interactingAgent);
					}
					base.StopInteraction();
					return;
				}
			}
			else
			{
				if (this.itemsCloned >= this.itemLimit)
				{
					this.interactingAgent.SayDialogue("CloneMachineOut");
					this.gc.audioHandler.Play(this, "CantDo");
					base.StopInteraction();
					return;
				}
				this.itemsClonedClient = this.itemsCloned;
				base.ShowUseOn("CloneItem");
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
			if (!(myAction == "CloneSelf"))
			{
				if (!(myAction == "CloneRandomPerson"))
				{
					if (myAction == "IncreaseItemsCloned")
					{
						int itemsCloned = this.itemsCloned;
						this.itemsCloned = itemsCloned + 1;
					}
				}
				else
				{
					this.CloneRandomPerson(causerAgent);
				}
			}
			else
			{
				this.CloneSelf(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void CloneSelf(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.ClonePerson("Self", causerAgent);
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CloneSelf");
	}

	public void CloneRandomPerson(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.ClonePerson("Random", causerAgent);
			if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.hackable = false;
			}
			this.hacked = true;
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CloneRandomPerson");
	}

	public void ClonePerson(string personType, Agent causerAgent)
	{
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = new Vector3(this.tr.position.x, this.tr.position.y - 0.64f, this.tr.position.z);
		Vector3 vector3 = new Vector3(this.tr.position.x, this.tr.position.y + 0.64f, this.tr.position.z);
		Vector3 vector4 = new Vector3(this.tr.position.x + 0.64f, this.tr.position.y, this.tr.position.z);
		Vector3 vector5 = new Vector3(this.tr.position.x - 0.64f, this.tr.position.y, this.tr.position.z);
		TileData tileData = this.gc.tileInfo.GetTileData(vector2);
		TileData tileData2 = this.gc.tileInfo.GetTileData(vector3);
		TileData tileData3 = this.gc.tileInfo.GetTileData(vector4);
		TileData tileData4 = this.gc.tileInfo.GetTileData(vector5);
		if (tileData.wallMaterial == wallMaterialType.None)
		{
			vector = vector2;
		}
		else if (tileData2.wallMaterial == wallMaterialType.None)
		{
			vector = vector3;
		}
		else if (tileData3.wallMaterial == wallMaterialType.None)
		{
			vector = vector4;
		}
		else if (tileData4.wallMaterial == wallMaterialType.None)
		{
			vector = vector5;
		}
		string text = causerAgent.agentName;
		if (causerAgent.mechFilled)
		{
			text = causerAgent.statusEffects.agentInMech;
		}
		if (personType == "Random")
		{
			List<string> list = new List<string>();
			list.Add("Soldier");
			list.Add("Shopkeeper");
			list.Add("Gangbanger");
			list.Add("GangbangerB");
			list.Add("Hobo");
			list.Add("Thief");
			list.Add("DrugDealer");
			list.Add("Bartender");
			list.Add("Hacker");
			list.Add("Doctor");
			list.Add("Scientist");
			list.Add("OfficeDrone");
			list.Add("Guard");
			list.Add("Bouncer");
			list.Add("Slavemaster");
			list.Add("Worker");
			list.Add("Gorilla");
			list.Add("Cop");
			list.Add("Vampire");
			list.Add("Athlete");
			list.Add("Assassin");
			list.Add("Comedian");
			list.Add("Wrestler");
			list.Add("Businessman");
			list.Add("WerewolfB");
			list.Add("Cannibal");
			list.Add("Zombie");
			list.Add("UpperCruster");
			list.Add("Mafia");
			list.Add("Cop2");
			list.Add("Guard2");
			list.Add("Musician");
			list.Add("Clerk");
			list.Add("Firefighter");
			if (this.gc.streamingWorld)
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID + this.peopleCloned);
			}
			else
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID + this.peopleCloned);
			}
			text = list[global::UnityEngine.Random.Range(0, list.Count)];
			int peopleCloned = this.peopleCloned;
			this.peopleCloned = peopleCloned + 1;
		}
		this.gc.spawnerMain.SpawnAgent(vector, this, text, "CloneMachine", causerAgent);
		base.PlayAnim("MachineOperate", causerAgent);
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
		if (!item.questItem && item.itemValue > 0 && !item.cantBeCloned && item.itemType != "WeaponProjectile" && item.itemType != "WeaponMelee" && !item.hasCharges)
		{
			if (combineType == "Combine")
			{
				if ((this.gc.serverPlayer && this.itemsCloned >= this.itemLimit) || (!this.gc.serverPlayer && this.itemsClonedClient >= this.itemLimit))
				{
					this.interactingAgent.SayDialogue("CloneMachineOut");
					this.gc.audioHandler.Play(this, "CantDo");
				}
				else if (!this.interactingAgent.inventory.hasEmptySlotForItem(item))
				{
					this.interactingAgent.inventory.PlayerFullResponse(this.interactingAgent);
				}
				else if (base.moneySuccess(base.determineMoneyCost(item, item.itemValue, "CloneMachineItem")))
				{
					InvItem invItem = new InvItem();
					invItem.invItemName = item.invItemName;
					if (item.isArmor || item.isArmorHead)
					{
						invItem.invItemCount = item.invItemCount;
					}
					else
					{
						invItem.invItemCount = 1;
					}
					invItem.contents = item.contents;
					invItem.identifiedContents = item.identifiedContents;
					invItem.ItemSetup(true);
					this.interactingAgent.inventory.AddItem(invItem);
					this.interactingAgent.SayDialogue("CloneMachineItem");
					base.PlayAnim("MachineOperate", this.interactingAgent);
					int itemsCloned = this.itemsCloned;
					this.itemsCloned = itemsCloned + 1;
					this.itemsClonedClient++;
					if (!this.gc.serverPlayer)
					{
						this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreaseItemsCloned");
					}
				}
			}
			return true;
		}
		return false;
	}
}
