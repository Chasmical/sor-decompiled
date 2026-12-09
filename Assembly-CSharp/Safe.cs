using System;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

public class Safe : ObjectReal
{
	[SyncVar]
	public bool locked = true;

	public Agent distributedKey;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountN = 0.36f;
		this.chestMoneyTier = 3;
		this.distributedKey = null;
		this.chestReal = true;
		base.NetworkfireProof = true;
		base.NetworkdamageAccumulates = false;
		base.NetworkcantMakeFollowersAttack = true;
		base.NetworkdamageThreshold = 100;
		this.chestType = "Treasure";
		base.Networkhackable = true;
		this.customShadow = true;
		this.electronic = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networklocked = true;
		this.distributedKey = null;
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
		if (this.locked)
		{
			base.ShowObjectButtons();
		}
		else
		{
			base.ShowChest();
			base.TreasureBonus(this.interactingAgent);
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
		}
		this.UnlockSafe();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("HackSafe");
		}
		else
		{
			bool flag = false;
			foreach (InvItem invItem in this.interactingAgent.inventory.InvItemList)
			{
				if (invItem.invItemName == "SafeCombination" && invItem.chunks.Contains(this.startingChunk))
				{
					this.buttons.Add("UseSafeCombination");
					this.buttonsExtra.Add(string.Empty);
					flag = true;
				}
			}
			if (!flag && this.interactingAgent.inventory.HasItem("SafeCrackingTool"))
			{
				this.buttons.Add("UseSafeCrackingTool");
				this.buttonsExtra.Add(string.Empty);
				flag = true;
			}
			if (!flag && this.interactingAgent.inventory.HasItem("SafeBuster"))
			{
				this.buttons.Add("UseSafeBuster");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("SafeBuster").invItemCount + ")");
				flag = true;
			}
			if (!flag && this.locked)
			{
				this.interactingAgent.SayDialogue("CantOpenSafe");
			}
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			if (buttonText == "Unlock")
			{
				base.ShowUseOn("Unlock");
				return;
			}
			if (buttonText == "UseSafeCombination")
			{
				this.UnlockSafe();
				base.ShowChest();
				base.TreasureBonus(this.interactingAgent);
				return;
			}
			if (buttonText == "UseSafeCrackingTool")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("SafeCrackingTool"), 2f, true, "Unlocking"));
				return;
			}
			if (buttonText == "UseSafeBuster")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("SafeBuster"), 2f, true, "Unlocking"));
				return;
			}
			if (buttonText == "HackSafe")
			{
				this.UnlockSafe();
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
			if (myAction == "Unlock")
			{
				this.UnlockSafe();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void UnlockSafe()
	{
		base.DestroyKeyItem("SafeCombination");
		this.Networklocked = false;
		base.Networkhackable = false;
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Unlock");
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.invItemName == "SafeCombination" && item.specificChunk == this.startingChunk)
		{
			if (combineType == "Combine")
			{
				this.playerInvDatabase.SubtractFromItemCount(item, 1);
				this.UnlockSafe();
				base.ShowChest();
				base.TreasureBonus(this.interactingAgent);
			}
			return true;
		}
		if (item.invItemName == "SafeBuster")
		{
			if (combineType == "Combine")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, item, 2f, true, "Unlocking"));
			}
			return true;
		}
		if (item.invItemName == "SafeCrackingTool")
		{
			if (combineType == "Combine")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, item, 2f, true, "Unlocking"));
			}
			return true;
		}
		return false;
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		if (this.locked && myItem.canBeUsedOnSafe)
		{
			for (int i = 0; i < myItem.chunks.Count; i++)
			{
				if (myItem.chunks[i] == this.startingChunk)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
		else
		{
			string invItemName = this.operatingItem.invItemName;
			if (invItemName != null)
			{
				if (!(invItemName == "SafeBuster"))
				{
					if (invItemName == "SafeCrackingTool")
					{
						this.UnlockSafe();
						base.ShowChest();
						base.TreasureBonus(this.interactingAgent);
						this.operatingAgent.skillPoints.AddPoints("UnlockSafePoints");
					}
				}
				else
				{
					bool flag = true;
					if (this.operatingAgent.statusEffects.hasTrait("ThiefToolsMayNotSubtract2"))
					{
						if (this.gc.percentChance(this.operatingAgent.DetermineLuck(80, "ThiefToolsMayNotSubtract", true)))
						{
							flag = false;
						}
					}
					else if (this.operatingAgent.statusEffects.hasTrait("ThiefToolsMayNotSubtract") && this.gc.percentChance(this.operatingAgent.DetermineLuck(40, "ThiefToolsMayNotSubtract", true)))
					{
						flag = false;
					}
					if (flag)
					{
						this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 1);
					}
					this.UnlockSafe();
					base.ShowChest();
					base.TreasureBonus(this.interactingAgent);
					this.operatingAgent.skillPoints.AddPoints("UnlockSafePoints");
				}
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			base.DestroyKeyItem("SafeCombination");
			this.DestroyMe(damagerObject);
			base.TreasureBonus(this.lastHitByAgent);
		}
	}

	private void UNetVersion()
	{
	}

	public bool Networklocked
	{
		get
		{
			return this.locked;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.locked, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.locked);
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
			writer.Write(this.locked);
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
			this.locked = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.locked = reader.ReadBoolean();
		}
	}
}
