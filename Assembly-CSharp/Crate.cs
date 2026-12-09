using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crate : ObjectReal
{
	public Agent scientistForBigQuest;

	public string supplyCrate
	{
		get
		{
			return this.ora.objectString1;
		}
		set
		{
			this.ora.NetworkobjectString1 = value;
		}
	}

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
		this.chestMoneyTier = 1;
		this.chestReal = true;
		base.damageThreshold = 15;
		this.destroyableForQuest = true;
		this.pickUppable = false;
		this.customShadow = true;
		this.locked = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.supplyCrate != string.Empty)
		{
			this.supplyCrate = string.Empty;
		}
		if (!this.locked)
		{
			this.locked = true;
		}
		this.scientistForBigQuest = null;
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
		if (this.supplyCrate == string.Empty)
		{
			base.StartCoroutine(base.RemoveUseObjectIfNoQuest());
		}
		else
		{
			this.noOwnCheck = true;
		}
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

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.inventory.HasItem("Crowbar"))
		{
			if (!this.startedFlashing)
			{
				this.buttons.Add("UseCrowbar");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Crowbar").invItemCount + ") -30");
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("CantOpenDoor");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "UseCrowbar")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Crowbar"), 2f, true, "Opening"));
				return;
			}
		}
		base.StopInteraction();
	}

	public override void FinishedOperating()
	{
		string invItemName = this.operatingItem.invItemName;
		if (invItemName != null)
		{
			if (invItemName == "Crowbar")
			{
				this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 30);
				this.UnlockCrate();
				base.ShowChest();
			}
		}
	}

	public void UnlockCrate()
	{
		this.locked = false;
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Unlock");
		}
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "Unlock")
			{
				this.UnlockCrate();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void AddSuppliesLate()
	{
		base.StartCoroutine(this.AddSuppliesLate2());
	}

	private IEnumerator AddSuppliesLate2()
	{
		while (this.objectInvDatabase == null)
		{
			yield return null;
		}
		this.AddSupplies();
		yield break;
	}

	public void AddSupplies()
	{
		if (this.gc.serverPlayer)
		{
			if (this.supplyCrate == "Soldier")
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				list.Add("FirstAidKit");
				list.Add("MachineGun");
				list.Add("Grenade");
				list.Add("RocketLauncher");
				list.Add("Sledgehammer");
				list.Add("BulletproofVest");
				list.Add("LandMine");
				list.Add("TimeBomb");
				int count = list.Count;
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				while (list.Count > count - 3)
				{
					int num = global::UnityEngine.Random.Range(0, list.Count);
					list2.Add(list[num]);
					list.RemoveAt(num);
				}
				for (int i = 0; i < list2.Count; i++)
				{
					InvItem invItem = new InvItem();
					invItem.invItemName = list2[i];
					invItem.SetupDetails(false);
					string text = list2[i];
					switch (text)
					{
					case "FirstAidKit":
						invItem.invItemCount = 1;
						break;
					case "MachineGun":
						invItem.invItemCount = invItem.initCount;
						break;
					case "Grenade":
						invItem.invItemCount = 8;
						break;
					case "RocketLauncher":
						invItem.invItemCount = invItem.initCount;
						break;
					case "Sledgehammer":
						invItem.invItemCount = invItem.initCount;
						break;
					case "BulletproofVest":
						invItem.invItemCount = invItem.initCount;
						break;
					case "LandMine":
						invItem.invItemCount = 8;
						break;
					case "TimeBomb":
						invItem.invItemCount = 1;
						break;
					}
					this.objectInvDatabase.AddItem(invItem);
				}
			}
			else if (this.supplyCrate == "Bartender")
			{
				InvItem invItem2 = new InvItem();
				invItem2.invItemName = "CyanidePill";
				invItem2.SetupDetails(false);
				invItem2.invItemCount = 1;
				this.objectInvDatabase.AddItem(invItem2);
			}
			else if (this.supplyCrate == "Scientist")
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				string text2 = this.gc.Choose<string>("Syringe", "Syringe", new string[] { "Syringe", "Syringe", "Syringe", "Syringe", "Syringe", "Syringe", "Giantizer", "Shrinker", "RagePoison", "ElectroPill" });
				InvItem invItem3 = new InvItem();
				if (text2 == "Syringe")
				{
					invItem3.invItemName = "Syringe";
					invItem3.SetupDetails(false);
					invItem3.invItemCount = 1;
					invItem3.contents[0] = this.gc.Choose<string>("Poisoned", "RegenerateHealth", new string[] { "Slow", "Fast", "Strength", "Weak", "Invincible", "Confused" });
					foreach (SyringeReference syringeReference in this.gc.syringeReferences)
					{
						if (syringeReference.myEffect == invItem3.contents[0])
						{
							invItem3.LoadItemSprite("Syringe" + syringeReference.myColor);
						}
					}
					this.scientistForBigQuest.oma.NetworkbigQuestTarget2 = invItem3.contents[0];
				}
				else
				{
					invItem3.invItemName = text2;
					invItem3.SetupDetails(false);
					invItem3.invItemCount = 1;
					if (text2 == "Giantizer")
					{
						this.scientistForBigQuest.oma.NetworkbigQuestTarget2 = "Giant";
					}
					else if (text2 == "Shrinker")
					{
						this.scientistForBigQuest.oma.NetworkbigQuestTarget2 = "Shrunk";
					}
					else if (text2 == "RagePoison")
					{
						this.scientistForBigQuest.oma.NetworkbigQuestTarget2 = "Enraged";
					}
					else if (text2 == "ElectroPill")
					{
						this.scientistForBigQuest.oma.NetworkbigQuestTarget2 = "ElectroTouch";
					}
				}
				this.objectInvDatabase.AddItem(invItem3);
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}
}
