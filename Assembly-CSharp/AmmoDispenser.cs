using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class AmmoDispenser : ObjectReal
{
	[SyncVar]
	public int hacked;

	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	private float animationCountdown;

	private int animationFrame;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.NetworkdamageThreshold = 30;
		base.Networkhackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.animates = true;
		this.hasUpdate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkhacked = 0;
		this.doAnimate = false;
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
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
		base.StartCoroutine(this.SetAnimationFrames());
	}

	private IEnumerator SetAnimationFrames()
	{
		while (this.direction == string.Empty)
		{
			yield return null;
		}
		if (this.direction == "S")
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
		if (!base.isBroken())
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
			if (flag)
			{
				base.ShowObjectButtons();
			}
			else
			{
				this.interactingAgent.SayDialogue("CantUseAmmoDispenser");
				base.StopInteraction();
			}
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

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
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
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
		else
		{
			this.buttons.Add("RefillGun");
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
			if (buttonText == "ReduceAmmoPrices")
			{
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
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "ReduceAmmoPrices")
			{
				this.ReduceAmmoPrices(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void ReduceAmmoPrices(Agent causerAgent)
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
		}
		else if (equippedWeapon.invItemCount == equippedWeapon.maxAmmo)
		{
			this.interactingAgent.SayDialogue("AmmoDispenserFull");
			base.StopInteraction();
		}
		else if (!base.moneySuccess(buttonPrice))
		{
			base.StopInteraction();
		}
		else
		{
			equippedWeapon.invItemCount = equippedWeapon.maxAmmo;
			this.interactingAgent.SayDialogue("AmmoDispenserFilled");
			base.StopInteraction();
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.itemType == "WeaponProjectile" && !item.noRefills)
		{
			if (combineType == "Combine")
			{
				float num = (float)item.invItemCount / (float)item.maxAmmo * (float)item.itemValue;
				if (item.invItemCount == item.maxAmmo)
				{
					this.interactingAgent.SayDialogue("AmmoDispenserFull");
					this.gc.audioHandler.Play(this, "CantDo");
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

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
		else if (damageAmount >= 15f)
		{
		}
	}

	public void AnimationSequence()
	{
		if (!this.destroying && this.activeObject && !this.notInOriginalLocation && this.spawnedShadow && this.onCamera)
		{
			this.animationCountdown -= Time.deltaTime;
			if (this.animationCountdown <= 0f)
			{
				if (this.animationFrame == 0 && this.functional)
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

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.hacked);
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
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.hacked = (int)reader.ReadPackedUInt32();
		}
	}
}
