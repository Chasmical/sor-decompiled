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
		if (this.supplyCrate != "")
		{
			this.supplyCrate = "";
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
		if (this.supplyCrate == "")
		{
			base.StartCoroutine(base.RemoveUseObjectIfNoQuest());
			return;
		}
		this.noOwnCheck = true;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (this.locked)
		{
			base.ShowObjectButtons();
			return;
		}
		base.ShowChest();
		base.TreasureBonus(this.interactingAgent);
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.inventory.HasItem("Crowbar"))
		{
			if (!this.startedFlashing)
			{
				this.buttons.Add("UseCrowbar");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Crowbar").invItemCount.ToString() + ") -30");
				return;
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
		if (buttonText != null && buttonText == "UseCrowbar")
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Crowbar"), 2f, true, "Opening"));
			return;
		}
		base.StopInteraction();
	}

	public override void FinishedOperating()
	{
		string invItemName = this.operatingItem.invItemName;
		if (invItemName != null && invItemName == "Crowbar")
		{
			this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 30);
			this.UnlockCrate();
			base.ShowChest();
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
		if (!this.noMoreObjectActions && myAction != null && myAction == "Unlock")
		{
			this.UnlockCrate();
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
				if (this.gc.streamingWorld)
				{
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
				}
				else
				{
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				}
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
					if (text != null)
					{
						uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text);
						if (num2 <= 557795617U)
						{
							if (num2 <= 160423167U)
							{
								if (num2 != 154522027U)
								{
									if (num2 == 160423167U)
									{
										if (text == "FirstAidKit")
										{
											invItem.invItemCount = 1;
										}
									}
								}
								else if (text == "BulletproofVest")
								{
									invItem.invItemCount = invItem.initCount;
								}
							}
							else if (num2 != 264454281U)
							{
								if (num2 == 557795617U)
								{
									if (text == "RocketLauncher")
									{
										invItem.invItemCount = invItem.initCount;
									}
								}
							}
							else if (text == "Sledgehammer")
							{
								invItem.invItemCount = invItem.initCount;
							}
						}
						else if (num2 <= 913360285U)
						{
							if (num2 != 776091476U)
							{
								if (num2 == 913360285U)
								{
									if (text == "Grenade")
									{
										invItem.invItemCount = 8;
									}
								}
							}
							else if (text == "TimeBomb")
							{
								invItem.invItemCount = 1;
							}
						}
						else if (num2 != 2423464380U)
						{
							if (num2 == 2652616719U)
							{
								if (text == "LandMine")
								{
									invItem.invItemCount = 8;
								}
							}
						}
						else if (text == "MachineGun")
						{
							invItem.invItemCount = invItem.initCount;
						}
					}
					this.objectInvDatabase.AddItem(invItem);
				}
				return;
			}
			if (this.supplyCrate == "Bartender")
			{
				InvItem invItem2 = new InvItem();
				invItem2.invItemName = "CyanidePill";
				invItem2.SetupDetails(false);
				invItem2.invItemCount = 1;
				this.objectInvDatabase.AddItem(invItem2);
				return;
			}
			if (this.supplyCrate == "Scientist")
			{
				if (this.gc.streamingWorld)
				{
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
				}
				else
				{
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				}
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
