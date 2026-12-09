using System;

public class Safe : ObjectReal
{
	public Agent distributedKey;

	public bool locked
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
		this.shiftAmountN = 0.36f;
		this.chestMoneyTier = 3;
		this.distributedKey = null;
		this.chestReal = true;
		base.fireProof = true;
		base.damageAccumulates = false;
		base.cantMakeFollowersAttack = true;
		base.damageThreshold = 100;
		this.chestType = "Treasure";
		base.hackable = true;
		this.customShadow = true;
		this.electronic = true;
		this.locked = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (!this.locked)
		{
			this.locked = true;
		}
		this.distributedKey = null;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || !this.locked || !base.hackable)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
		}
		else
		{
			base.CheckSaveWorldData();
		}
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.locked;
		worldData.boolList2[elementPosition] = base.hackable;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.locked = worldData.boolList[elementPosition];
		base.hackable = worldData.boolList2[elementPosition];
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
				if (invItem.invItemName == "SafeCombination" && invItem.chunks.Contains(base.startingChunk))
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
				this.gc.audioHandler.Play(this.interactingAgent, "Success");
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
		this.locked = false;
		base.hackable = false;
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Unlock");
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.invItemName == "SafeCombination" && item.specificChunk == base.startingChunk)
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
				if (myItem.chunks[i] == base.startingChunk)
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
		if (damageAmount >= (float)base.damageThreshold)
		{
			base.DestroyKeyItem("SafeCombination");
			this.DestroyMe(damagerObject);
			base.TreasureBonus(this.lastHitByAgent);
		}
	}
}
