using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class PawnShopMachine : ObjectReal
{
	[SyncVar]
	public int hacked;

	[SyncVar]
	public int moneyEarned;

	public int moneyLimit;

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
		int num = Mathf.Clamp(this.gc.sessionDataBig.curLevelEndless, 1, 15);
		float num2 = 1f + (float)(num - 1) * 0.05f;
		this.moneyLimit = (int)(170f * num2);
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkhacked = 0;
		this.NetworkmoneyEarned = 0;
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
			if (this.moneyEarned >= this.moneyLimit)
			{
				this.interactingAgent.SayDialogue("PawnShopMachineOut");
				this.gc.audioHandler.Play(this, "CantDo");
				base.StopInteraction();
			}
			else
			{
				base.ShowUseOn("SellItem");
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
		if (this.hacked == 0)
		{
			this.buttons.Add("IncreasePawnShopMachinePrices");
		}
		if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
		{
			this.buttons.Add("HackExplode");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "IncreasePawnShopMachinePrices")
			{
				this.IncreasePawnShopMachinePrices(this.interactingAgent);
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
			if (!(myAction == "IncreasePawnShopMachinePrices"))
			{
				if (myAction == "IncreaseItemsBought")
				{
					this.NetworkmoneyEarned = this.moneyEarned + (int)extraFloat;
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
			this.Networkhacked = 1;
			if ((!causerAgent.objectMultExtraVars.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.Networkhackable = false;
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreasePawnShopMachinePrices");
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

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (!item.questItem && item.invItemName != "Money" && item.itemValue != 0 && !item.CantDrop(this.interactingAgent))
		{
			if (combineType == "Combine")
			{
				if (this.moneyEarned >= this.moneyLimit)
				{
					this.interactingAgent.SayDialogue("PawnShopMachineOut");
					this.gc.audioHandler.Play(this, "CantDo");
					base.StopInteraction();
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
						if (item.isArmor || item.isArmorHead || (item.isWeapon && item.itemType != "WeaponThrown"))
						{
							this.interactingAgent.inventory.DestroyItem(item);
						}
						else
						{
							this.interactingAgent.inventory.SubtractFromItemCount(item, 1);
						}
						this.interactingAgent.inventory.AddItem(invItem);
						this.gc.audioHandler.Play(this.interactingAgent, "SellItem");
						this.interactingAgent.SayDialogue("PawnShopMachineItem");
						base.PlayAnim("MachineOperate", this.interactingAgent);
						this.NetworkmoneyEarned = this.moneyEarned + num;
						if (!this.gc.serverPlayer)
						{
							this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreaseMoneyEarned", (float)num);
						}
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

	public int Networkhacked
	{
		get
		{
			return this.hacked;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.hacked, 1048576U);
		}
	}

	public int NetworkmoneyEarned
	{
		get
		{
			return this.moneyEarned;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.moneyEarned, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.hacked);
			writer.WritePackedUInt32((uint)this.moneyEarned);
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
			writer.WritePackedUInt32((uint)this.hacked);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.moneyEarned);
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
			this.hacked = (int)reader.ReadPackedUInt32();
			this.moneyEarned = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.hacked = (int)reader.ReadPackedUInt32();
		}
		if ((num & 2097152) != 0)
		{
			this.moneyEarned = (int)reader.ReadPackedUInt32();
		}
	}
}
