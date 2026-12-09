using System;
using System.Collections;
using UnityEngine;

public class AmmoDispenser : ObjectReal
{
	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	private float animationCountdown;

	private int animationFrame;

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
		base.damageThreshold = 30;
		base.hackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.animates = true;
		this.hasUpdate = true;
		this.vendingMachine = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.hacked != 0)
		{
			this.hacked = 0;
		}
		this.doAnimate = false;
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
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
		if (this.streamingModified || this.hacked != 0 || !base.hackable)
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
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.hacked = worldData.intList[elementPosition];
		base.hackable = worldData.boolList[elementPosition];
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
		base.StartCoroutine(this.SetAnimationFrames());
		base.AddExtraColliderWallS();
	}

	private IEnumerator SetAnimationFrames()
	{
		while (base.direction == "")
		{
			yield return null;
		}
		if (base.direction == "S")
		{
			this.doAnimate = true;
			this.animateSpriteID = this.spr.GetSpriteIdByName("AmmoDispenser");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("AmmoDispenser2");
		}
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBrokenShowButtons())
		{
			bool flag = false;
			for (int i = 0; i < this.interactingAgent.inventory.InvItemList.Count; i++)
			{
				if (this.interactingAgent.inventory.InvItemList[i].itemType == "WeaponProjectile")
				{
					flag = true;
					break;
				}
			}
			if (flag || this.interactingAgent.mechFilled || (this.interactingAgent.bigQuest == "Alien" && this.interactingAgent.oma.bigQuestObjectCount < 3 && !this.interactingAgent.interactionHelper.interactingFar && !this.gc.loadLevel.LevelContainsMayor()))
			{
				base.ShowObjectButtons();
				return;
			}
			this.interactingAgent.SayDialogue("CantUseAmmoDispenser");
			base.StopInteraction();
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

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken() && !this.tempNoOperating)
		{
			base.HackObject(agent);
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
				this.buttons.Add("ReduceAmmoPrices");
			}
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else
		{
			this.buttons.Add("RefillGun");
			this.buttonPrices.Add(0);
			if (this.interactingAgent.statusEffects.hasTrait("OilRestoresHealth"))
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = "OilContainer";
				invItem.invItemCount = 1;
				invItem.ItemSetup(false);
				float num = 1.5f;
				if (this.interactingAgent.statusEffects.hasTrait("OilRestoresMoreHealth") || this.interactingAgent.oma.superSpecialAbility)
				{
					num = 3f;
				}
				invItem.itemValue = (int)((float)invItem.itemValue / num);
				float num2 = this.interactingAgent.health / (float)invItem.initCount * (float)invItem.itemValue;
				int num3 = Mathf.Clamp(base.determineMoneyCost((int)(this.interactingAgent.healthMax / (float)invItem.initCount * (float)invItem.itemValue - num2), "AmmoDispenser"), 0, 9999);
				if (num3 > 0)
				{
					this.buttons.Add("GiveMechOil");
					this.buttonPrices.Add(num3);
				}
			}
			base.ShowCollectAlienPartButton();
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "RefillGun")
			{
				base.ShowUseOn("RefillGun");
				return;
			}
			if (buttonText == "GiveMechOil")
			{
				this.GiveMechOil();
				base.StopInteraction();
				return;
			}
			if (buttonText == "ReduceAmmoPrices")
			{
				this.gc.audioHandler.Play(this.interactingAgent, "Success");
				this.ReduceAmmoPrices(this.interactingAgent);
				base.StopInteraction();
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null && myAction == "ReduceAmmoPrices")
		{
			this.ReduceAmmoPrices(causerAgent);
		}
		this.noMoreObjectActions = false;
	}

	public void ReduceAmmoPrices(Agent causerAgent)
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
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ReduceAmmoPrices");
		}
	}

	public void RefillGun(int buttonPrice)
	{
		InvItem equippedWeapon = this.interactingAgent.inventory.equippedWeapon;
		if (equippedWeapon.invItemName == "Fist" || equippedWeapon.itemType != "WeaponProjectile")
		{
			this.interactingAgent.SayDialogue("AmmoDispenserEquip");
			base.StopInteraction();
			return;
		}
		if (equippedWeapon.invItemCount == equippedWeapon.maxAmmo)
		{
			this.interactingAgent.SayDialogue("AmmoDispenserFull");
			base.StopInteraction();
			return;
		}
		if (!base.moneySuccess(buttonPrice))
		{
			base.StopInteraction();
			return;
		}
		equippedWeapon.invItemCount = equippedWeapon.maxAmmo;
		this.interactingAgent.SayDialogue("AmmoDispenserFilled");
		base.StopInteraction();
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.itemType == "WeaponProjectile" && !item.noRefills)
		{
			if (combineType == "Combine")
			{
				float num = (float)item.invItemCount / (float)item.maxAmmo * (float)item.itemValue;
				int num2 = Mathf.Clamp(base.determineMoneyCost((int)((float)item.itemValue - num), "AmmoDispenser"), 0, 9999);
				int num3 = Mathf.Clamp(base.determineMoneyCost(item.itemValue, "AmmoDispenser"), 0, 9999);
				int num4 = (int)Mathf.Ceil((float)num3 / (float)item.maxAmmo);
				if (item.invItemCount == item.maxAmmo)
				{
					this.interactingAgent.SayDialogue("AmmoDispenserFull");
					this.gc.audioHandler.Play(this, "CantDo");
				}
				else if (this.interactingAgent.inventory.money.invItemCount < num2 && this.interactingAgent.inventory.money.invItemCount >= num4)
				{
					float num5 = (float)this.interactingAgent.inventory.money.invItemCount / (float)num3;
					item.invItemCount += (int)(num5 * (float)item.maxAmmo);
					if (item.invItemCount > item.maxAmmo)
					{
						item.invItemCount = item.maxAmmo;
					}
					base.moneySuccess(this.interactingAgent.inventory.money.invItemCount);
					this.interactingAgent.SayDialogue("AmmoDispenserFilled");
					base.PlayAnim("MachineOperate", this.interactingAgent);
				}
				else if (base.moneySuccess(Mathf.Clamp(base.determineMoneyCost((int)((float)item.itemValue - num), "AmmoDispenser"), 0, 9999)))
				{
					item.invItemCount = item.maxAmmo;
					this.interactingAgent.SayDialogue("AmmoDispenserFilled");
					base.PlayAnim("MachineOperate", this.interactingAgent);
				}
			}
			return true;
		}
		return false;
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

	public void GiveMechOil()
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = "OilContainer";
		invItem.invItemCount = 1;
		invItem.ItemSetup(false);
		float num = 1.5f;
		if (this.interactingAgent.statusEffects.hasTrait("OilRestoresMoreHealth") || this.interactingAgent.oma.superSpecialAbility)
		{
			num = 3f;
		}
		invItem.itemValue = (int)((float)invItem.itemValue / num);
		float num2 = this.interactingAgent.health / (float)invItem.initCount * (float)invItem.itemValue;
		int num3 = Mathf.Clamp(base.determineMoneyCost((int)(this.interactingAgent.healthMax / (float)invItem.initCount * (float)invItem.itemValue - num2), "AmmoDispenser"), 0, 9999);
		int num4 = Mathf.Clamp(base.determineMoneyCost(invItem.itemValue, "AmmoDispenser"), 0, 9999);
		int num5 = (int)Mathf.Ceil((float)num4 / (float)invItem.maxAmmo);
		if (this.interactingAgent.health == this.interactingAgent.healthMax)
		{
			this.interactingAgent.SayDialogue("AmmoDispenserFull");
			this.gc.audioHandler.Play(this, "CantDo");
			return;
		}
		if (this.interactingAgent.inventory.money.invItemCount < num3 && this.interactingAgent.inventory.money.invItemCount >= num5)
		{
			float num6 = (float)this.interactingAgent.inventory.money.invItemCount / (float)num4;
			this.interactingAgent.statusEffects.ChangeHealth((float)((int)(num6 * (float)invItem.initCount)));
			base.moneySuccess(this.interactingAgent.inventory.money.invItemCount);
			this.interactingAgent.SayDialogue("AmmoDispenserFilled");
			base.PlayAnim("MachineOperate", this.interactingAgent);
			this.gc.audioHandler.Play(this.interactingAgent, "OilChangeHealth");
			return;
		}
		if (base.moneySuccess(Mathf.Clamp(base.determineMoneyCost((int)(this.interactingAgent.healthMax / (float)invItem.initCount * (float)invItem.itemValue - num2), "AmmoDispenser"), 0, 9999)))
		{
			this.interactingAgent.statusEffects.ChangeHealth(this.interactingAgent.healthMax);
			this.interactingAgent.SayDialogue("AmmoDispenserFilled");
			base.PlayAnim("MachineOperate", this.interactingAgent);
			this.gc.audioHandler.Play(this.interactingAgent, "OilChangeHealth");
		}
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

	public void AnimationSequence()
	{
		if (!this.destroying && this.activeObject && !this.notInOriginalLocation && this.spawnedShadow && this.onCamera)
		{
			this.animationCountdown -= Time.deltaTime;
			if (this.animationCountdown <= 0f)
			{
				if (this.animationFrame == 0 && base.functional)
				{
					base.ChangeSpriteByID(this.animateSpriteID2);
					this.animationFrame = 1;
				}
				else
				{
					base.ChangeSpriteByID(this.animateSpriteID);
					this.animationFrame = 0;
				}
				this.animationCountdown = 0.2f;
			}
		}
	}

	public override void ObjectUpdate()
	{
		if (this.doAnimate)
		{
			this.AnimationSequence();
		}
	}
}
