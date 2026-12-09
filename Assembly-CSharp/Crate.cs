using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Crate : ObjectReal
{
	[SyncVar]
	public string supplyCrate;

	public Agent scientistForBigQuest;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.chestMoneyTier = 1;
		this.chestReal = true;
		base.NetworkdamageThreshold = 15;
		this.destroyableForQuest = true;
		base.Networkinteractable = false;
		this.pickUppable = false;
		this.customShadow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworksupplyCrate = string.Empty;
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
					this.scientistForBigQuest.objectMultExtraVars.NetworkbigQuestTarget2 = invItem3.contents[0];
				}
				else
				{
					invItem3.invItemName = text2;
					invItem3.SetupDetails(false);
					invItem3.invItemCount = 1;
					if (text2 == "Giantizer")
					{
						this.scientistForBigQuest.objectMultExtraVars.NetworkbigQuestTarget2 = "Giant";
					}
					else if (text2 == "Shrinker")
					{
						this.scientistForBigQuest.objectMultExtraVars.NetworkbigQuestTarget2 = "Shrunk";
					}
					else if (text2 == "RagePoison")
					{
						this.scientistForBigQuest.objectMultExtraVars.NetworkbigQuestTarget2 = "Enraged";
					}
					else if (text2 == "ElectroPill")
					{
						this.scientistForBigQuest.objectMultExtraVars.NetworkbigQuestTarget2 = "ElectroTouch";
					}
				}
				this.objectInvDatabase.AddItem(invItem3);
			}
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

	private void UNetVersion()
	{
	}

	public string NetworksupplyCrate
	{
		get
		{
			return this.supplyCrate;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.supplyCrate, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.supplyCrate);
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
			writer.Write(this.supplyCrate);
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
			this.supplyCrate = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.supplyCrate = reader.ReadString();
		}
	}
}
