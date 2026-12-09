using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class CapsuleMachine : ObjectReal
{
	[SyncVar]
	public bool hacked;

	[SyncVar]
	public int numPurchases;

	public int normalPrice;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.NetworkdamageThreshold = 15;
		base.Networkhackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkhacked = false;
		this.NetworknumPurchases = 0;
		this.normalPrice = 0;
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
			if (this.numPurchases >= 3)
			{
				this.interactingAgent.SayDialogue("ObjectBroken");
				base.StopInteraction();
			}
			else
			{
				base.ShowObjectButtons();
			}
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
				this.buttons.Add("LowerCapsuleMachinePrice");
			}
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
		else
		{
			this.buttons.Add("SpawnCapsuleItem");
			this.buttonPrices.Add(base.determineMoneyCost("CapsuleMachine"));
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
			this.Networkhacked = true;
			if ((!causerAgent.objectMultExtraVars.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.Networkhackable = false;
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
			this.NetworknumPurchases = this.numPurchases + 1;
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreaseNumPurchases");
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

	public void SpawnCapsuleItem()
	{
		if (!this.interactingAgent.inventory.hasEmptySlot())
		{
			this.interactingAgent.inventory.PlayerFullResponse(this.interactingAgent);
			base.StopInteraction();
		}
		else if (!base.moneySuccess(base.determineMoneyCost("CapsuleMachine")))
		{
			base.StopInteraction();
		}
		else
		{
			InvItem invItem = new InvItem();
			int num = 0;
			bool flag = false;
			while (num < 300 && (!(invItem.invItemName != string.Empty) || invItem.invItemName == null || flag))
			{
				flag = false;
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID + this.numPurchases);
				invItem.invItemName = this.gc.randomSelection.RandomSelect("DefaultChallenge", "Items");
				if (this.gc.quests.ItemRemovedFromGame(invItem.invItemName))
				{
					invItem.invItemName = string.Empty;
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

	private void UNetVersion()
	{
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
			base.SetSyncVar<bool>(value, ref this.hacked, 1048576U);
		}
	}

	public int NetworknumPurchases
	{
		get
		{
			return this.numPurchases;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.numPurchases, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.hacked);
			writer.WritePackedUInt32((uint)this.numPurchases);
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
			writer.Write(this.hacked);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.numPurchases);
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
			this.hacked = reader.ReadBoolean();
			this.numPurchases = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.hacked = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.numPurchases = (int)reader.ReadPackedUInt32();
		}
	}
}
