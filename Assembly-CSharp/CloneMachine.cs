using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class CloneMachine : ObjectReal
{
	[SyncVar]
	public int itemsCloned;

	[SyncVar]
	public int peopleCloned;

	[SyncVar]
	public bool hacked;

	public int itemLimit;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.NetworkdamageThreshold = 15;
		base.Networkhackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.itemLimit = 3;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkitemsCloned = 0;
		this.NetworkpeopleCloned = 0;
		this.Networkhacked = false;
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
		base.MinimapDisplay();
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
		if (this.functional)
		{
			base.Networkfunctional = false;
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
			if (!this.hacked)
			{
				this.buttons.Add("CloneRandomPerson");
			}
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
		else
		{
			this.buttons.Add("CloneItem");
			this.buttonPrices.Add(0);
			this.buttons.Add("CloneSelf");
			this.buttonPrices.Add(base.determineMoneyCost("CloneMachineAgent"));
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "CloneItem")
			{
				if (this.itemsCloned >= this.itemLimit)
				{
					this.interactingAgent.SayDialogue("CloneMachineOut");
					this.gc.audioHandler.Play(this, "CantDo");
					base.StopInteraction();
				}
				else
				{
					base.ShowUseOn("CloneItem");
				}
				return;
			}
			if (buttonText == "CloneSelf")
			{
				if (this.interactingAgent.CanHaveMoreFollowers(true))
				{
					if (base.moneySuccess(buttonPrice))
					{
						this.CloneSelf(this.interactingAgent);
					}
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
						this.NetworkitemsCloned = this.itemsCloned + 1;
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
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CloneSelf");
		}
	}

	public void CloneRandomPerson(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.ClonePerson("Random", causerAgent);
			if ((!causerAgent.objectMultExtraVars.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.Networkhackable = false;
			}
			this.Networkhacked = true;
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CloneRandomPerson");
		}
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
			list.Add("Musician");
			list.Add("Clerk");
			list.Add("Firefighter");
			if (this.gc.level6Ready)
			{
			}
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID + this.peopleCloned);
			text = list[global::UnityEngine.Random.Range(0, list.Count)];
			this.NetworkpeopleCloned = this.peopleCloned + 1;
		}
		Agent agent = this.gc.spawnerMain.SpawnAgent(vector, this, text, "CloneMachine", causerAgent);
		base.PlayAnim("MachineOperate", causerAgent);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (!item.questItem && item.itemValue > 0 && !item.cantBeCloned && !item.isArmor && !item.isArmorHead && item.itemType != "WeaponProjectile" && item.itemType != "WeaponMelee")
		{
			if (combineType == "Combine")
			{
				if (this.itemsCloned >= this.itemLimit)
				{
					this.interactingAgent.SayDialogue("CloneMachineOut");
					this.gc.audioHandler.Play(this, "CantDo");
					base.StopInteraction();
				}
				else if (!this.interactingAgent.inventory.hasEmptySlotForItem(item))
				{
					this.interactingAgent.inventory.PlayerFullResponse(this.interactingAgent);
				}
				else if (base.moneySuccess(base.determineMoneyCost(item.itemValue, "CloneMachineItem")))
				{
					InvItem invItem = new InvItem();
					invItem.invItemName = item.invItemName;
					invItem.invItemCount = 1;
					invItem.contents = item.contents;
					invItem.identifiedContents = item.identifiedContents;
					invItem.ItemSetup(true);
					this.interactingAgent.inventory.AddItem(invItem);
					this.interactingAgent.SayDialogue("CloneMachineItem");
					base.PlayAnim("MachineOperate", this.interactingAgent);
					this.NetworkitemsCloned = this.itemsCloned + 1;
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

	private void UNetVersion()
	{
	}

	public int NetworkitemsCloned
	{
		get
		{
			return this.itemsCloned;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.itemsCloned, 1048576U);
		}
	}

	public int NetworkpeopleCloned
	{
		get
		{
			return this.peopleCloned;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.peopleCloned, 2097152U);
		}
	}

	public bool Networkhacked
	{
		get
		{
			return this.hacked;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hacked, 4194304U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.itemsCloned);
			writer.WritePackedUInt32((uint)this.peopleCloned);
			writer.Write(this.hacked);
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
			writer.WritePackedUInt32((uint)this.itemsCloned);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.peopleCloned);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.hacked);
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
			this.itemsCloned = (int)reader.ReadPackedUInt32();
			this.peopleCloned = (int)reader.ReadPackedUInt32();
			this.hacked = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.itemsCloned = (int)reader.ReadPackedUInt32();
		}
		if ((num & 2097152) != 0)
		{
			this.peopleCloned = (int)reader.ReadPackedUInt32();
		}
		if ((num & 4194304) != 0)
		{
			this.hacked = reader.ReadBoolean();
		}
	}
}
