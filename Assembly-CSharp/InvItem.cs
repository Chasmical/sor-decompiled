using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InvItem : IComparable<InvItem>
{
	public string invItemName;

	public GameController gc;

	public GameResources gr;

	public InvDatabase database;

	public static int totalInvItems;

	public int invItemID;

	public int itemNetID;

	public string invItemRealName;

	public string invItemDescription;

	public string spriteName;

	public ItemFunctions itemFunctions = new ItemFunctions();

	public int invItemCount;

	public bool equipped;

	public Agent agent;

	public ObjectReal objectReal;

	public InvDatabase belongsToInventory;

	public ParticleSystem particleSystem;

	public float hierarchy;

	public float hierarchy2;

	public int itemValue;

	public int slotNum = -1;

	public int autoSortToolbarSlot = -1;

	public int initCount = 1;

	public int initCountAI = 1;

	public int rewardCount;

	public int maxAmmo;

	public int lowCountThreshold;

	public bool stackable;

	public bool stackableContents;

	public bool canRepeatInShop;

	public bool nonStackableInShop;

	public bool specialDamage;

	public bool incendiaryDamage;

	public int throwDistance;

	public int throwDamage;

	public bool throwExtraDist;

	public int touchDamage;

	public int otherDamage;

	public int meleeDamage;

	public bool meleeNoHit;

	public bool nonLethal;

	public bool rapidFire;

	public bool shortRangeProjectile;

	public bool longerRapidFire;

	public bool noRefills;

	public bool cantStoreInATMMachine;

	public string itemType;

	public weaponType weaponCode;

	public int specificChunk;

	public int specificSector;

	public int healthChange;

	public string statusEffect;

	public bool goesInToolbar;

	public bool cantBeCloned;

	public bool dontAutomaticallySelect;

	public bool thiefCantSteal;

	public bool dontSelectNPC;

	public bool isWeapon;

	public bool isArmor;

	public bool isArmorHead;

	public bool questItem;

	public bool questItemCanBuy;

	public bool permanentHeadPiece;

	public bool behindHair;

	public bool cantShowHair;

	public bool cantShowHairAtAll;

	public bool destroyAtLevelEnd;

	public bool specialMeleeTexture;

	public bool doSpill = true;

	public bool canHaveStartingOwner = true;

	public bool stealable;

	public bool used;

	public bool addedToMoneyCount;

	public bool noSoundOnAgentHit;

	public bool weaponToBeLoaded;

	public bool reactOnTouch;

	public bool noShadow;

	public bool canCatchFire;

	public bool rechargingItem;

	public bool hasCharges;

	public bool startingItem;

	public bool canBeUsedOnDoor;

	public bool canBeUsedOnWindow;

	public bool canBeUsedOnSafe;

	public bool canBeUsedOnComputer;

	public bool isKey;

	public bool isSafeCombination;

	public bool notInLoadoutMachine;

	public bool noCountText;

	public bool doesNoDamage;

	public int rechargeAmount;

	public int rechargeAmountInverse;

	public int treasureVal;

	public bool canHaveExtraAmmo;

	public bool identifiedContents;

	public bool cantDrop;

	public bool cantDropNPC;

	public string cantDropSpecificCharacter;

	public bool characterExclusive;

	public string characterExclusiveSpecificCharacter;

	public string hitSoundType;

	public string armorDepletionType;

	public int startingChunk;

	public int ownerID;

	public bool canFix;

	public int tiedToItemCode;

	public List<string> Categories = new List<string>();

	public InvInterface invInterface;

	public List<string> contents = new List<string>();

	public List<int> chunks = new List<int>();

	public List<int> sectors = new List<int>();

	public int speedMod;

	public int strengthMod;

	public int accuracyMod;

	public int enduranceMod;

	public int shadowOffset;

	public int chanceToWear = 100;

	public int gunKnockback;

	public RandomSelection rnd;

	public bool justAddedForNewCharacterEveryLevel;

	public bool dontFlash;

	public Sprite itemIcon;

	public GameObject itemModel;

	public string colliderSize;

	public void RevertInvItem()
	{
		this.invItemName = null;
		this.invItemID = 0;
		this.itemNetID = 0;
		this.invItemRealName = "";
		this.invItemDescription = "";
		this.spriteName = "";
		this.invItemCount = 0;
		this.equipped = false;
		this.agent = null;
		this.objectReal = null;
		this.belongsToInventory = null;
		this.particleSystem = null;
		this.hierarchy = 0f;
		this.hierarchy2 = 0f;
		this.itemValue = 0;
		this.slotNum = -1;
		this.autoSortToolbarSlot = -1;
		this.initCount = 1;
		this.initCountAI = 1;
		this.rewardCount = 0;
		this.maxAmmo = 0;
		this.lowCountThreshold = 0;
		this.stackable = false;
		this.stackableContents = false;
		this.canRepeatInShop = false;
		this.nonStackableInShop = false;
		this.specialDamage = false;
		this.incendiaryDamage = false;
		this.throwDistance = 0;
		this.throwDamage = 0;
		this.throwExtraDist = false;
		this.touchDamage = 0;
		this.otherDamage = 0;
		this.meleeDamage = 0;
		this.meleeNoHit = false;
		this.nonLethal = false;
		this.rapidFire = false;
		this.shortRangeProjectile = false;
		this.longerRapidFire = false;
		this.noRefills = false;
		this.cantStoreInATMMachine = false;
		this.itemType = "";
		this.weaponCode = weaponType.None;
		this.specificChunk = 0;
		this.specificSector = 0;
		this.healthChange = 0;
		this.statusEffect = "";
		this.goesInToolbar = false;
		this.cantBeCloned = false;
		this.dontAutomaticallySelect = false;
		this.thiefCantSteal = false;
		this.dontSelectNPC = false;
		this.isWeapon = false;
		this.isArmor = false;
		this.isArmorHead = false;
		this.questItem = false;
		this.questItemCanBuy = false;
		this.permanentHeadPiece = false;
		this.behindHair = false;
		this.cantShowHair = false;
		this.cantShowHairAtAll = false;
		this.destroyAtLevelEnd = false;
		this.specialMeleeTexture = false;
		this.doSpill = true;
		this.canHaveStartingOwner = true;
		this.stealable = false;
		this.used = false;
		this.addedToMoneyCount = false;
		this.noSoundOnAgentHit = false;
		this.weaponToBeLoaded = false;
		this.reactOnTouch = false;
		this.noShadow = false;
		this.canCatchFire = false;
		this.rechargingItem = false;
		this.hasCharges = false;
		this.startingItem = false;
		this.canBeUsedOnDoor = false;
		this.canBeUsedOnWindow = false;
		this.canBeUsedOnSafe = false;
		this.canBeUsedOnComputer = false;
		this.isKey = false;
		this.isSafeCombination = false;
		this.notInLoadoutMachine = false;
		this.noCountText = false;
		this.doesNoDamage = false;
		this.rechargeAmount = 0;
		this.rechargeAmountInverse = 0;
		this.treasureVal = 0;
		this.canHaveExtraAmmo = false;
		this.identifiedContents = false;
		this.cantDrop = false;
		this.cantDropNPC = false;
		this.cantDropSpecificCharacter = "";
		this.characterExclusive = false;
		this.characterExclusiveSpecificCharacter = "";
		this.hitSoundType = "";
		this.armorDepletionType = "";
		this.startingChunk = 0;
		this.ownerID = 0;
		this.canFix = false;
		this.tiedToItemCode = 0;
		this.Categories.Clear();
		this.invInterface = null;
		this.contents.Clear();
		this.chunks.Clear();
		this.sectors.Clear();
		this.speedMod = 0;
		this.strengthMod = 0;
		this.accuracyMod = 0;
		this.enduranceMod = 0;
		this.shadowOffset = 0;
		this.chanceToWear = 100;
		this.gunKnockback = 0;
		this.rnd = null;
		this.justAddedForNewCharacterEveryLevel = false;
		this.dontFlash = false;
		this.itemIcon = null;
		this.itemModel = null;
		this.colliderSize = "";
	}

	public int CompareTo(InvItem item)
	{
		if (this.hierarchy > item.hierarchy)
		{
			return 1;
		}
		if (this.hierarchy < item.hierarchy)
		{
			return -1;
		}
		return 0;
	}

	public void ItemSetup(bool notNew)
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		if (this.agent != null)
		{
			this.database = this.agent.GetComponent<InvDatabase>();
		}
		else if (this.objectReal != null)
		{
			this.database = this.objectReal.GetComponent<InvDatabase>();
		}
		this.SetupDetails(notNew);
	}

	public void LoadItemSprite(string myName)
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		try
		{
			this.itemIcon = this.gr.itemDic[myName];
		}
		catch
		{
		}
		this.spriteName = myName;
	}

	public void SetupDetails(bool notNew)
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.invItemRealName = this.gc.nameDB.GetName(this.invItemName, "Item");
		this.invItemDescription = this.gc.nameDB.GetName(this.invItemName, "Description");
		if (this.gc.serverPlayer && this.itemNetID == 0)
		{
			this.itemNetID = InvItem.totalInvItems++;
		}
		else if (!this.gc.serverPlayer && this.itemNetID == 0)
		{
			this.itemNetID = global::UnityEngine.Random.Range(10000, 100000);
		}
		string text = this.invItemName;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2124422114U)
			{
				if (num <= 895910569U)
				{
					if (num <= 383921422U)
					{
						if (num <= 143905976U)
						{
							if (num <= 65411720U)
							{
								if (num <= 23461952U)
								{
									if (num != 4674389U)
									{
										if (num != 21515129U)
										{
											if (num != 23461952U)
											{
												goto IL_8C14;
											}
											if (!(text == "Fud"))
											{
												goto IL_8C14;
											}
											this.LoadItemSprite("Fud");
											this.itemType = "Food";
											this.Categories.Add("Food");
											this.hierarchy = 0f;
											this.itemValue = 7;
											this.stackable = true;
											this.throwDamage = 0;
											this.healthChange = 5;
											this.shadowOffset = -1;
											this.rewardCount = 3;
											goto IL_8C14;
										}
										else
										{
											if (!(text == "MeleeDurabilityDoubler"))
											{
												goto IL_8C14;
											}
											this.LoadItemSprite("MeleeDurabilityDoubler");
											this.itemType = "Combine";
											this.Categories.Add("Technology");
											this.Categories.Add("MeleeAccessory");
											this.Categories.Add("Melee");
											this.hierarchy = 0f;
											this.itemValue = 50;
											this.initCount = 1;
											this.rewardCount = 2;
											this.stackable = true;
											this.throwDamage = 0;
											this.shadowOffset = 0;
											goto IL_8C14;
										}
									}
									else
									{
										if (!(text == "SkeletonKey"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("SkeletonKey");
										this.itemType = "Tool";
										this.Categories.Add("NonUsableTool");
										this.Categories.Add("Stealth");
										this.canBeUsedOnDoor = true;
										this.hierarchy = 0f;
										this.itemValue = 150;
										this.stackable = false;
										this.throwDamage = 0;
										this.shadowOffset = 1;
										this.notInLoadoutMachine = true;
										goto IL_8C14;
									}
								}
								else if (num <= 39253367U)
								{
									if (num != 34199230U)
									{
										if (num != 39253367U)
										{
											goto IL_8C14;
										}
										if (!(text == "Blindenizer"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("Blindenizer");
										this.itemType = "Tool";
										this.Categories.Add("Technology");
										this.Categories.Add("Usable");
										this.Categories.Add("Stealth");
										this.hierarchy = 0f;
										this.itemValue = 40;
										this.initCount = 1;
										this.rewardCount = 1;
										this.stackable = true;
										this.throwDamage = 0;
										this.shadowOffset = 0;
										this.goesInToolbar = true;
										goto IL_8C14;
									}
									else
									{
										if (!(text == "DrinkMixer"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("DrinkMixer");
										this.itemType = "Combine";
										this.Categories.Add("Technology");
										this.Categories.Add("Social");
										this.hierarchy = 0f;
										this.itemValue = 100;
										this.initCount = 1;
										this.rewardCount = 1;
										this.stackable = false;
										this.throwDamage = 0;
										this.shadowOffset = 0;
										this.notInLoadoutMachine = true;
										this.cantDropSpecificCharacter = "Bartender";
										this.characterExclusiveSpecificCharacter = "Bartender";
										goto IL_8C14;
									}
								}
								else if (num != 60431836U)
								{
									if (num != 65411720U)
									{
										goto IL_8C14;
									}
									if (!(text == "BraceletStrength"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("BraceletStrength");
									this.itemType = "Wearable";
									this.Categories.Add("Weapons");
									this.Categories.Add("Melee");
									this.isArmor = true;
									this.hierarchy = 10f;
									this.itemValue = 70;
									this.stackable = false;
									this.throwDamage = 0;
									this.initCount = 100;
									this.shadowOffset = 1;
									this.armorDepletionType = "MeleeAttack";
									if (!this.contents.Contains("StrengthSmall"))
									{
										this.contents.Add("StrengthSmall");
										goto IL_8C14;
									}
									goto IL_8C14;
								}
								else
								{
									if (!(text == "SafeCrackingTool"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("SafeCrackingTool");
									this.itemType = "Tool";
									this.Categories.Add("Supplies");
									this.Categories.Add("NonUsableTool");
									this.Categories.Add("Stealth");
									this.canBeUsedOnSafe = true;
									this.hierarchy = 0f;
									this.itemValue = 200;
									this.stackable = false;
									this.throwDamage = 0;
									this.shadowOffset = 3;
									this.notInLoadoutMachine = true;
									goto IL_8C14;
								}
							}
							else if (num <= 93289241U)
							{
								if (num != 70835745U)
								{
									if (num != 72888551U)
									{
										if (num != 93289241U)
										{
											goto IL_8C14;
										}
										if (!(text == "Necronomicon"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("Necronomicon");
										this.itemType = "Tool";
										this.Categories.Add("Weird");
										this.Categories.Add("Usable");
										this.Categories.Add("Social");
										this.itemValue = 40;
										this.initCount = 1;
										this.rewardCount = 2;
										this.stackable = true;
										this.shadowOffset = 0;
										this.goesInToolbar = true;
										goto IL_8C14;
									}
									else
									{
										if (!(text == "Sunglasses"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("Sunglasses");
										this.itemType = "Wearable";
										this.isArmorHead = true;
										this.permanentHeadPiece = true;
										this.behindHair = true;
										this.cantShowHair = false;
										goto IL_8C14;
									}
								}
								else
								{
									if (!(text == "AmmoProcessor"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("AmmoProcessor");
									this.itemType = "Combine";
									this.Categories.Add("Technology");
									this.Categories.Add("GunAccessory");
									this.Categories.Add("Guns");
									this.hierarchy = 0f;
									this.itemValue = 4;
									this.throwDamage = 0;
									this.shadowOffset = 0;
									this.notInLoadoutMachine = true;
									this.hasCharges = true;
									this.stackable = true;
									this.initCount = 20;
									this.rewardCount = 20;
									goto IL_8C14;
								}
							}
							else if (num <= 119705372U)
							{
								if (num != 99416484U)
								{
									if (num != 119705372U)
									{
										goto IL_8C14;
									}
									if (!(text == "ExplosiveStimulator"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("ExplosiveStimulator");
									this.itemType = "Tool";
									this.Categories.Add("Technology");
									this.Categories.Add("Usable");
									this.hierarchy = 0f;
									this.itemValue = 50;
									this.initCount = 1;
									this.rewardCount = 2;
									this.stackable = true;
									this.throwDamage = 0;
									this.shadowOffset = 0;
									this.goesInToolbar = true;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "BearTrap"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("BearTrap");
									this.itemType = "WeaponThrown";
									this.weaponCode = weaponType.WeaponThrown;
									this.Categories.Add("Weapons");
									this.isWeapon = true;
									this.hierarchy = 35f;
									this.itemValue = 20;
									this.initCount = 3;
									this.rewardCount = 5;
									this.stackable = true;
									this.throwDamage = 0;
									this.throwDistance = 4;
									this.touchDamage = 15;
									this.noSoundOnAgentHit = true;
									this.specialDamage = true;
									this.statusEffect = "Slow";
									this.dontAutomaticallySelect = true;
									this.thiefCantSteal = true;
									this.shadowOffset = 2;
									goto IL_8C14;
								}
							}
							else if (num != 141218842U)
							{
								if (num != 143905976U)
								{
									goto IL_8C14;
								}
								if (!(text == "Wreckage"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Wreckage1");
								this.itemType = "NonItem";
								this.throwDamage = 0;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "BFG"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("BFG");
								this.itemType = "WeaponProjectile";
								this.weaponCode = weaponType.WeaponProjectile;
								this.Categories.Add("Weapons");
								this.Categories.Add("NonStandardWeapons");
								this.isWeapon = true;
								this.hierarchy = 24f;
								this.itemValue = 200;
								this.initCount = 3;
								this.initCountAI = 3;
								this.stackable = true;
								this.throwDamage = 0;
								this.dontAutomaticallySelect = true;
								this.thiefCantSteal = true;
								this.shadowOffset = 2;
								this.gunKnockback = 30;
								goto IL_8C14;
							}
						}
						else if (num <= 230871147U)
						{
							if (num <= 160423167U)
							{
								if (num != 154522027U)
								{
									if (num != 154965655U)
									{
										if (num != 160423167U)
										{
											goto IL_8C14;
										}
										if (!(text == "FirstAidKit"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("FirstAidKit");
										this.itemType = "Consumable";
										this.Categories.Add("Supplies");
										this.Categories.Add("Health");
										this.hierarchy = 0f;
										this.itemValue = 50;
										this.stackable = true;
										this.throwDamage = 0;
										this.healthChange = 40;
										this.shadowOffset = 0;
										this.rewardCount = 3;
										goto IL_8C14;
									}
									else
									{
										if (!(text == "Beer"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("Beer");
										this.itemType = "Food";
										this.Categories.Add("Alcohol");
										this.hierarchy = 0f;
										this.itemValue = 10;
										this.stackable = true;
										this.canRepeatInShop = true;
										this.nonStackableInShop = true;
										this.throwDamage = 0;
										this.healthChange = 10;
										this.shadowOffset = 2;
										this.rewardCount = 3;
										goto IL_8C14;
									}
								}
								else
								{
									if (!(text == "BulletproofVest"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("BulletproofVest");
									this.itemType = "Wearable";
									this.Categories.Add("Weapons");
									this.Categories.Add("GunAccessory");
									this.isArmor = true;
									this.hierarchy = 15f;
									this.itemValue = 100;
									this.initCount = 100;
									this.stackable = false;
									this.throwDamage = 0;
									this.armorDepletionType = "Bullet";
									this.shadowOffset = 1;
									if (!this.contents.Contains("ResistBullets"))
									{
										this.contents.Add("ResistBullets");
										goto IL_8C14;
									}
									goto IL_8C14;
								}
							}
							else if (num <= 222467740U)
							{
								if (num != 213595888U)
								{
									if (num != 222467740U)
									{
										goto IL_8C14;
									}
									if (!(text == "MonkeyBarrel"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("MonkeyBarrel");
									this.itemType = "Tool";
									this.Categories.Add("Technology");
									this.Categories.Add("Usable");
									this.itemValue = 40;
									this.initCount = 1;
									this.rewardCount = 2;
									this.stackable = true;
									this.throwDamage = 0;
									this.shadowOffset = -1;
									this.goesInToolbar = true;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "ChloroformHankie"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("ChloroformHankie");
									this.itemType = "WeaponMelee";
									this.weaponCode = weaponType.WeaponMelee;
									this.Categories.Add("Weapons");
									this.isWeapon = true;
									this.hierarchy = 0f;
									this.itemValue = 100;
									this.meleeDamage = 5;
									this.throwDamage = 0;
									this.shadowOffset = 0;
									this.nonLethal = true;
									this.specialMeleeTexture = true;
									this.hitSoundType = "Normal";
									this.meleeNoHit = true;
									this.lowCountThreshold = 100;
									this.initCount = 0;
									this.stackable = true;
									goto IL_8C14;
								}
							}
							else if (num != 225907190U)
							{
								if (num != 230871147U)
								{
									goto IL_8C14;
								}
								if (!(text == "FoodProcessor"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("FoodProcessor");
								this.itemType = "Combine";
								this.Categories.Add("Technology");
								this.hierarchy = 0f;
								this.itemValue = 4;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.notInLoadoutMachine = true;
								this.hasCharges = true;
								this.stackable = true;
								this.initCount = 20;
								this.rewardCount = 20;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Syringe"))
								{
									goto IL_8C14;
								}
								this.itemType = "Consumable";
								this.Categories.Add("Drugs");
								this.hierarchy = 0f;
								this.itemValue = 50;
								this.initCount = 1;
								this.stackable = false;
								this.stackableContents = true;
								this.specialDamage = true;
								this.throwDamage = 0;
								this.shadowOffset = 1;
								this.goesInToolbar = true;
								this.cantStoreInATMMachine = true;
								if (!notNew)
								{
									try
									{
										this.contents.Add(this.rnd.RandomSelect("SyringeContents", "StatusEffects"));
									}
									catch
									{
										string text2 = this.gc.Choose<string>("Poisoned", "RegenerateHealth", new string[] { "Slow", "Fast", "Strength", "Weak", "Acid", "Invincible", "Invisible", "Confused" });
										this.contents.Add(text2);
									}
									using (List<SyringeReference>.Enumerator enumerator = this.gc.syringeReferences.GetEnumerator())
									{
										while (enumerator.MoveNext())
										{
											SyringeReference syringeReference = enumerator.Current;
											if (syringeReference.myEffect == this.contents[0])
											{
												this.LoadItemSprite("Syringe" + syringeReference.myColor);
											}
										}
										goto IL_8C14;
									}
								}
								using (List<SyringeReference>.Enumerator enumerator = this.gc.syringeReferences.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										SyringeReference syringeReference2 = enumerator.Current;
										if (syringeReference2.myEffect == this.contents[0])
										{
											this.LoadItemSprite("Syringe" + syringeReference2.myColor);
										}
									}
									goto IL_8C14;
								}
								goto IL_3294;
							}
						}
						else if (num <= 316350917U)
						{
							if (num <= 264454281U)
							{
								if (num != 263192768U)
								{
									if (num != 264454281U)
									{
										goto IL_8C14;
									}
									if (!(text == "Sledgehammer"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Sledgehammer");
									this.itemType = "WeaponMelee";
									this.weaponCode = weaponType.WeaponMelee;
									this.Categories.Add("Weapons");
									this.isWeapon = true;
									this.hierarchy = 11f;
									this.itemValue = 80;
									this.initCount = 100;
									this.rewardCount = 200;
									this.stackable = true;
									this.meleeDamage = 15;
									this.throwDamage = 0;
									this.shadowOffset = 0;
									this.hitSoundType = "Normal";
									goto IL_8C14;
								}
								else
								{
									if (!(text == "KillProfiter"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("KillProfiter");
									this.itemType = "Tool";
									this.Categories.Add("Passive");
									this.Categories.Add("Melee");
									this.Categories.Add("Guns");
									this.hierarchy = 0f;
									this.itemValue = 100;
									this.initCount = 1;
									this.rewardCount = 1;
									this.stackable = false;
									this.throwDamage = 0;
									this.shadowOffset = 0;
									this.notInLoadoutMachine = true;
									goto IL_8C14;
								}
							}
							else if (num != 289441015U)
							{
								if (num != 316350917U)
								{
									goto IL_8C14;
								}
								if (!(text == "Haterator"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Haterator");
								this.itemType = "Tool";
								this.Categories.Add("Technology");
								this.Categories.Add("Usable");
								this.Categories.Add("Stealth");
								this.Categories.Add("Social");
								this.hierarchy = 0f;
								this.itemValue = 40;
								this.initCount = 1;
								this.rewardCount = 2;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "BombTrigger"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("BombTrigger");
								this.itemType = "Tool";
								this.Categories.Add("Technology");
								this.Categories.Add("Usable");
								this.hierarchy = 0f;
								this.itemValue = 0;
								this.initCount = 1;
								this.rewardCount = 2;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.goesInToolbar = true;
								this.cantDropSpecificCharacter = "Demolitionist";
								this.characterExclusiveSpecificCharacter = "Demolitionist";
								this.cantStoreInATMMachine = true;
								this.notInLoadoutMachine = true;
								this.cantBeCloned = true;
								goto IL_8C14;
							}
						}
						else if (num <= 363923116U)
						{
							if (num != 339788125U)
							{
								if (num != 363923116U)
								{
									goto IL_8C14;
								}
								if (!(text == "ArmorDurabilityDoubler"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("ArmorDurabilityDoubler");
								this.itemType = "Combine";
								this.Categories.Add("Technology");
								this.Categories.Add("Defense");
								this.hierarchy = 0f;
								this.itemValue = 100;
								this.initCount = 1;
								this.rewardCount = 1;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Note"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Note");
								this.itemType = "Readable";
								this.hierarchy = 0f;
								this.itemValue = 5;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								goto IL_8C14;
							}
						}
						else if (num != 375072429U)
						{
							if (num != 383921422U)
							{
								goto IL_8C14;
							}
							if (!(text == "FreezeRay"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("FreezeRay");
							this.itemType = "WeaponProjectile";
							this.weaponCode = weaponType.WeaponProjectile;
							this.Categories.Add("Weapons");
							this.Categories.Add("NonStandardWeapons");
							this.Categories.Add("NPCsCantPickUp");
							this.isWeapon = true;
							this.hierarchy = 24.5f;
							this.itemValue = 100;
							this.initCount = 10;
							this.initCountAI = 6;
							this.stackable = true;
							this.throwDamage = 0;
							this.dontAutomaticallySelect = true;
							this.shadowOffset = 2;
							this.gunKnockback = 15;
							this.thiefCantSteal = true;
							this.doesNoDamage = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "WaterCannon"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("WaterCannon");
							this.itemType = "WeaponProjectile";
							this.weaponCode = weaponType.WeaponProjectile;
							this.Categories.Add("Weapons");
							this.Categories.Add("NonViolent");
							this.Categories.Add("NonStandardWeapons2");
							this.Categories.Add("NPCsCantPickUp");
							this.isWeapon = true;
							this.rapidFire = true;
							this.shortRangeProjectile = true;
							this.longerRapidFire = true;
							this.hierarchy = 26f;
							this.itemValue = 50;
							this.initCount = 250;
							this.initCountAI = 250;
							this.stackable = true;
							this.throwDamage = 0;
							this.dontAutomaticallySelect = true;
							this.dontSelectNPC = true;
							this.shadowOffset = 2;
							this.gunKnockback = 5;
							this.doesNoDamage = true;
							this.specialMeleeTexture = true;
							goto IL_8C14;
						}
					}
					else if (num <= 587132852U)
					{
						if (num <= 470250717U)
						{
							if (num <= 411749147U)
							{
								if (num != 387437508U)
								{
									if (num != 393202694U)
									{
										if (num != 411749147U)
										{
											goto IL_8C14;
										}
										if (!(text == "TwitchMystery"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("TwitchMystery");
										goto IL_8C14;
									}
									else
									{
										if (!(text == "BananaPeel"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("BananaPeel");
										this.itemType = "WeaponThrown";
										this.weaponCode = weaponType.WeaponThrown;
										this.Categories.Add("Weapons");
										this.Categories.Add("NonViolent");
										this.isWeapon = true;
										this.hierarchy = 36f;
										this.itemValue = 5;
										this.initCount = 1;
										this.rewardCount = 3;
										this.stackable = true;
										this.throwDamage = 0;
										this.throwDistance = 4;
										this.specialDamage = true;
										this.otherDamage = 5;
										this.noSoundOnAgentHit = true;
										this.dontAutomaticallySelect = true;
										this.shadowOffset = 1;
										goto IL_8C14;
									}
								}
								else
								{
									if (!(text == "HardDrive"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("HardDrive");
									this.questItem = true;
									this.shadowOffset = 1;
									goto IL_8C14;
								}
							}
							else if (num <= 436851568U)
							{
								if (num != 414363203U)
								{
									if (num != 436851568U)
									{
										goto IL_8C14;
									}
									if (!(text == "SoldierHelmet"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("SoldierHelmet");
									this.itemType = "Wearable";
									this.Categories.Add("Weapons");
									this.Categories.Add("Supplies");
									this.isArmorHead = true;
									this.behindHair = false;
									this.cantShowHair = true;
									this.hierarchy = 9f;
									this.itemValue = 80;
									this.initCount = 100;
									this.stackable = false;
									this.throwDamage = 0;
									this.shadowOffset = 5;
									this.armorDepletionType = "Everything";
									if (!this.contents.Contains("ResistDamageSmall"))
									{
										this.contents.Add("ResistDamageSmall");
										goto IL_8C14;
									}
									goto IL_8C14;
								}
								else
								{
									if (!(text == "Nugget"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Nugget");
									this.itemType = "Nugget";
									this.Categories.Add("Nugget");
									this.Categories.Add("Passive");
									this.hierarchy = 0f;
									this.itemValue = 1;
									this.initCount = 1;
									this.stackable = true;
									this.throwDamage = 0;
									this.cantBeCloned = true;
									this.shadowOffset = 4;
									goto IL_8C14;
								}
							}
							else if (num != 459617651U)
							{
								if (num != 470250717U)
								{
									goto IL_8C14;
								}
								if (!(text == "GrenadeEMP"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("GrenadeEMP");
								this.itemType = "WeaponThrown";
								this.weaponCode = weaponType.WeaponThrown;
								this.Categories.Add("Weapons");
								this.Categories.Add("NonViolent");
								this.Categories.Add("Stealth");
								this.isWeapon = true;
								this.hierarchy = 32f;
								this.itemValue = 15;
								this.initCount = 2;
								this.rewardCount = 3;
								this.stackable = true;
								this.incendiaryDamage = true;
								this.throwDamage = 0;
								this.throwDistance = 6;
								this.dontAutomaticallySelect = true;
								this.shadowOffset = 2;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "TutorialAbility"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("TutorialAbility");
								goto IL_8C14;
							}
						}
						else if (num <= 498879471U)
						{
							if (num != 476257929U)
							{
								if (num != 480463716U)
								{
									if (num != 498879471U)
									{
										goto IL_8C14;
									}
									if (!(text == "Bite"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Bite");
									goto IL_8C14;
								}
								else
								{
									if (!(text == "ElectroPill"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("ElectroPill");
									this.itemType = "Consumable";
									this.Categories.Add("Drugs");
									this.Categories.Add("Melee");
									this.hierarchy = 0f;
									this.itemValue = 60;
									this.initCount = 1;
									this.rewardCount = 1;
									this.stackable = true;
									this.throwDamage = 0;
									this.shadowOffset = 4;
									this.statusEffect = "ElectroTouch";
									this.goesInToolbar = true;
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "AmmoCapacityMod"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("AmmoCapacityMod");
								this.itemType = "Combine";
								this.Categories.Add("Weapons");
								this.Categories.Add("GunAccessory");
								this.Categories.Add("Guns");
								this.hierarchy = 0f;
								this.itemValue = 50;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 1;
								goto IL_8C14;
							}
						}
						else if (num <= 557795617U)
						{
							if (num != 545708802U)
							{
								if (num != 557795617U)
								{
									goto IL_8C14;
								}
								if (!(text == "RocketLauncher"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("RocketLauncher");
								this.itemType = "WeaponProjectile";
								this.weaponCode = weaponType.WeaponProjectile;
								this.Categories.Add("Weapons");
								this.Categories.Add("NonStandardWeapons");
								this.isWeapon = true;
								this.hierarchy = 23f;
								if (this.gc.challenges.Contains("RocketLaunchers"))
								{
									this.itemValue = 20;
								}
								else
								{
									this.itemValue = 140;
								}
								this.initCount = 8;
								this.initCountAI = 5;
								this.stackable = true;
								this.throwDamage = 0;
								this.dontAutomaticallySelect = true;
								this.thiefCantSteal = true;
								this.shadowOffset = 3;
								this.gunKnockback = 60;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "MindControl"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("MindControl");
								this.lowCountThreshold = 100;
								this.initCount = 0;
								this.stackable = true;
								goto IL_8C14;
							}
						}
						else if (num != 574889604U)
						{
							if (num != 587132852U)
							{
								goto IL_8C14;
							}
							if (!(text == "MoodRing"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("MoodRing");
							this.itemType = "Wearable";
							this.Categories.Add("Weird");
							this.isArmor = true;
							this.hierarchy = 1f;
							this.itemValue = 10;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 4;
							this.initCount = 1;
							this.noCountText = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "MayorHat"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("MayorHat");
							this.itemType = "Wearable";
							this.isArmorHead = true;
							this.behindHair = false;
							this.cantShowHair = true;
							this.hierarchy = 9f;
							this.itemValue = 1200;
							this.initCount = 1;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 3;
							this.questItem = true;
							this.questItemCanBuy = true;
							this.noCountText = true;
							goto IL_8C14;
						}
					}
					else if (num <= 776091476U)
					{
						if (num <= 687721318U)
						{
							if (num != 626195061U)
							{
								if (num != 626861853U)
								{
									if (num != 687721318U)
									{
										goto IL_8C14;
									}
									if (!(text == "Joke"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Joke");
									this.lowCountThreshold = 100;
									this.initCount = 0;
									this.stackable = true;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "WarpZoner"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("WarpZoner");
									this.itemType = "Tool";
									this.Categories.Add("Technology");
									this.Categories.Add("Usable");
									this.hierarchy = 0f;
									this.itemValue = 200;
									this.initCount = 1;
									this.rewardCount = 1;
									this.stackable = false;
									this.throwDamage = 0;
									this.cantBeCloned = true;
									this.shadowOffset = 2;
									this.goesInToolbar = true;
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "Shotgun"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Shotgun");
								this.itemType = "WeaponProjectile";
								this.weaponCode = weaponType.WeaponProjectile;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 21f;
								this.itemValue = 70;
								this.initCount = 12;
								this.initCountAI = 8;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 3;
								this.gunKnockback = 60;
								goto IL_8C14;
							}
						}
						else if (num <= 731742070U)
						{
							if (num != 703467827U)
							{
								if (num != 731742070U)
								{
									goto IL_8C14;
								}
								if (!(text == "Pistol"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Pistol");
								this.itemType = "WeaponProjectile";
								this.weaponCode = weaponType.WeaponProjectile;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 20f;
								this.itemValue = 70;
								this.initCount = 30;
								this.initCountAI = 18;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "IncriminatingPhoto"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("IncriminatingPhoto");
								this.questItem = true;
								this.shadowOffset = 1;
								goto IL_8C14;
							}
						}
						else if (num != 735694647U)
						{
							if (num != 776091476U)
							{
								goto IL_8C14;
							}
							if (!(text == "TimeBomb"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("TimeBomb");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.Categories.Add("Bomb");
							this.itemValue = 100;
							this.initCount = 1;
							this.rewardCount = 1;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 2;
							this.incendiaryDamage = true;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "Fist"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Fist");
							this.itemType = "WeaponMelee";
							this.weaponCode = weaponType.WeaponMelee;
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 1f;
							this.itemValue = 0;
							this.stackable = false;
							this.meleeDamage = 5;
							this.throwDamage = 0;
							this.hitSoundType = "Normal";
							this.noCountText = true;
							goto IL_8C14;
						}
					}
					else if (num <= 826438737U)
					{
						if (num <= 792042037U)
						{
							if (num != 790870769U)
							{
								if (num != 792042037U)
								{
									goto IL_8C14;
								}
								if (!(text == "Whiskey"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Whiskey");
								this.itemType = "Food";
								this.Categories.Add("Alcohol");
								this.hierarchy = 0f;
								this.itemValue = 20;
								this.stackable = true;
								this.nonStackableInShop = true;
								this.canRepeatInShop = true;
								this.specialDamage = true;
								this.throwDamage = 0;
								this.healthChange = 15;
								this.shadowOffset = 3;
								this.rewardCount = 3;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "CodPiece"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("CodPiece");
								this.itemType = "Wearable";
								this.Categories.Add("Weapons");
								this.Categories.Add("Sex");
								this.isArmor = true;
								this.hierarchy = 10f;
								this.itemValue = 40;
								this.initCount = 50;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 1;
								this.armorDepletionType = "Everything";
								if (!this.contents.Contains("ResistDamageSmall"))
								{
									this.contents.Add("ResistDamageSmall");
									goto IL_8C14;
								}
								goto IL_8C14;
							}
						}
						else if (num != 825575139U)
						{
							if (num != 826438737U)
							{
								goto IL_8C14;
							}
							if (!(text == "StickyMine"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("NoImage");
							this.itemType = "WeaponThrown";
							this.weaponCode = weaponType.WeaponThrown;
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 33f;
							this.itemValue = 50;
							this.initCount = 1;
							this.rewardCount = 3;
							this.stackable = true;
							this.incendiaryDamage = true;
							this.dontAutomaticallySelect = true;
							this.throwDamage = 0;
							this.throwDistance = 4;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "HearingBlocker"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("HearingBlocker");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.Categories.Add("Stealth");
							this.hierarchy = 0f;
							this.itemValue = 40;
							this.initCount = 1;
							this.rewardCount = 1;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
					}
					else if (num <= 835154271U)
					{
						if (num != 834273808U)
						{
							if (num != 835154271U)
							{
								goto IL_8C14;
							}
							if (!(text == "QuickEscapeTeleporter"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("QuickEscapeTeleporter");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Passive");
							this.Categories.Add("Movement");
							this.Categories.Add("Defense");
							this.hierarchy = 0f;
							this.itemValue = 30;
							this.initCount = 1;
							this.rewardCount = 3;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 2;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "AugmentationCanister"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("AugmentationCanister");
							this.itemType = "Tool";
							this.Categories.Add("Supplies");
							this.hierarchy = 0f;
							this.itemValue = 150;
							this.initCount = 1;
							this.rewardCount = 1;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							goto IL_8C14;
						}
					}
					else if (num != 849300266U)
					{
						if (num != 895910569U)
						{
							goto IL_8C14;
						}
						if (!(text == "CourierPackageBroken"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("CourierPackageBroken");
						this.questItem = true;
						this.shadowOffset = 0;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "GasMask"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("GasMask");
						this.itemType = "Wearable";
						this.Categories.Add("Weapons");
						this.Categories.Add("Supplies");
						this.isArmorHead = true;
						this.behindHair = false;
						this.cantShowHairAtAll = true;
						this.hierarchy = 7f;
						this.itemValue = 70;
						this.initCount = 75;
						this.stackable = false;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						this.doSpill = false;
						if (!this.contents.Contains("ResistGas"))
						{
							this.contents.Add("ResistGas");
						}
						if (!this.contents.Contains("ResistDamageSmall"))
						{
							this.contents.Add("ResistDamageSmall");
						}
						this.armorDepletionType = "Everything";
						goto IL_8C14;
					}
				}
				else if (num <= 1440042383U)
				{
					if (num <= 1073878550U)
					{
						if (num <= 971298057U)
						{
							if (num <= 913360285U)
							{
								if (num != 897408417U)
								{
									if (num != 902964658U)
									{
										if (num != 913360285U)
										{
											goto IL_8C14;
										}
										if (!(text == "Grenade"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("Grenade");
										this.itemType = "WeaponThrown";
										this.weaponCode = weaponType.WeaponThrown;
										this.Categories.Add("Weapons");
										this.isWeapon = true;
										this.hierarchy = 31f;
										this.itemValue = 20;
										this.initCount = 2;
										this.rewardCount = 3;
										this.stackable = true;
										this.incendiaryDamage = true;
										this.throwDamage = 0;
										this.throwDistance = 6;
										this.dontAutomaticallySelect = true;
										this.shadowOffset = 2;
										goto IL_8C14;
									}
									else
									{
										if (!(text == "PropertyDeed"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("PropertyDeed");
										this.itemType = "Tool";
										this.Categories.Add("Passive");
										this.hierarchy = 0f;
										this.itemValue = 150;
										this.stackable = false;
										this.throwDamage = 0;
										this.cantBeCloned = true;
										this.shadowOffset = 0;
										this.destroyAtLevelEnd = true;
										goto IL_8C14;
									}
								}
								else
								{
									if (!(text == "Enslave"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Enslave");
									goto IL_8C14;
								}
							}
							else if (num <= 950799972U)
							{
								if (num != 932707788U)
								{
									if (num != 950799972U)
									{
										goto IL_8C14;
									}
									if (!(text == "Taser"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Taser");
									this.itemType = "WeaponProjectile";
									this.weaponCode = weaponType.WeaponProjectile;
									this.Categories.Add("Weapons");
									this.Categories.Add("NonViolent");
									this.Categories.Add("NPCsCantPickUp");
									this.isWeapon = true;
									this.hierarchy = 19f;
									this.itemValue = 70;
									this.initCount = 1;
									this.initCountAI = 1;
									this.stackable = true;
									this.throwDamage = 0;
									this.dontAutomaticallySelect = true;
									this.dontSelectNPC = true;
									this.shadowOffset = 2;
									this.rechargeAmount = 10;
									this.noRefills = true;
									this.cantDropSpecificCharacter = "Slavemaster";
									this.characterExclusiveSpecificCharacter = "Slavemaster";
									this.notInLoadoutMachine = true;
									this.doesNoDamage = true;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "RocketLauncherInf"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("RocketLauncher");
									this.itemType = "WeaponProjectile";
									this.weaponCode = weaponType.WeaponProjectile;
									this.Categories.Add("Weapons");
									this.isWeapon = true;
									this.hierarchy = 100f;
									this.itemValue = 120;
									this.initCount = 10000;
									this.initCountAI = 10000;
									this.stackable = true;
									this.throwDamage = 0;
									this.dontAutomaticallySelect = true;
									this.thiefCantSteal = true;
									this.shadowOffset = 3;
									this.doSpill = false;
									goto IL_8C14;
								}
							}
							else if (num != 967257098U)
							{
								if (num != 971298057U)
								{
									goto IL_8C14;
								}
								if (!(text == "HardHat"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("HardHat");
								this.itemType = "Wearable";
								this.Categories.Add("Weapons");
								this.Categories.Add("Supplies");
								this.isArmorHead = true;
								this.behindHair = false;
								this.cantShowHair = true;
								this.hierarchy = 8f;
								this.itemValue = 60;
								this.initCount = 75;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 4;
								this.chanceToWear = 40;
								this.armorDepletionType = "Everything";
								if (!this.contents.Contains("ResistDamageSmall"))
								{
									this.contents.Add("ResistDamageSmall");
									goto IL_8C14;
								}
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Saw"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("NoImage");
								this.itemType = "Tool";
								this.Categories.Add("Supplies");
								this.hierarchy = 0f;
								this.itemValue = 40;
								this.stackable = false;
								this.throwDamage = 0;
								goto IL_8C14;
							}
						}
						else if (num <= 1019508931U)
						{
							if (num != 1009727958U)
							{
								if (num != 1011320423U)
								{
									if (num != 1019508931U)
									{
										goto IL_8C14;
									}
									if (!(text == "Cocktail"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Cocktail");
									this.itemType = "Consumable";
									this.Categories.Add("Drugs");
									this.Categories.Add("Social");
									this.hierarchy = 0f;
									this.itemValue = 40;
									this.initCount = 1;
									this.stackable = false;
									this.specialDamage = true;
									this.throwDamage = 0;
									this.shadowOffset = 1;
									this.goesInToolbar = true;
									if (notNew)
									{
										goto IL_8C14;
									}
									try
									{
										this.contents.Add(this.rnd.RandomSelect("CocktailContents", "StatusEffects"));
										goto IL_8C14;
									}
									catch
									{
										string text3 = this.gc.Choose<string>("RegenerateHealth", "Fast", new string[] { "Strength", "Invincible", "Invisible", "Giant", "Resurrection", "AlwaysCrit", "Accurate" });
										this.contents.Add(text3);
										goto IL_8C14;
									}
								}
								else
								{
									if (!(text == "Crowbar"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Crowbar");
									this.itemType = "WeaponMelee";
									this.weaponCode = weaponType.WeaponMelee;
									this.Categories.Add("Supplies");
									this.Categories.Add("Weapons");
									this.canBeUsedOnDoor = true;
									this.isWeapon = true;
									this.hierarchy = 12f;
									this.hierarchy2 = 3f;
									this.itemValue = 40;
									this.initCount = 100;
									this.rewardCount = 200;
									this.stackable = true;
									this.meleeDamage = 8;
									this.throwDamage = 0;
									this.shadowOffset = 2;
									this.hitSoundType = "Normal";
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "Duster"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Duster");
								this.itemType = "WeaponMelee";
								this.weaponCode = weaponType.WeaponMelee;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 11f;
								this.itemValue = 80;
								this.initCount = 100;
								this.stackable = true;
								this.meleeDamage = 15;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.hitSoundType = "Normal";
								goto IL_8C14;
							}
						}
						else if (num <= 1041406606U)
						{
							if (num != 1035032414U)
							{
								if (num != 1041406606U)
								{
									goto IL_8C14;
								}
								if (!(text == "KillProfiterAmmo"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("KillProfiterAmmo");
								this.itemType = "Tool";
								this.Categories.Add("Passive");
								this.Categories.Add("GunAccessory");
								this.Categories.Add("Guns");
								this.hierarchy = 0f;
								this.itemValue = 100;
								this.initCount = 1;
								this.rewardCount = 1;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.notInLoadoutMachine = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "MagicLamp"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("MagicLamp");
								this.itemType = "Tool";
								this.Categories.Add("Weird");
								this.Categories.Add("Usable");
								this.hierarchy = 0f;
								this.itemValue = 100;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 1;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
						}
						else if (num != 1066316929U)
						{
							if (num != 1073878550U)
							{
								goto IL_8C14;
							}
							if (!(text == "OilContainer"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("OilContainer");
							this.itemType = "WeaponProjectile";
							this.weaponCode = weaponType.WeaponProjectile;
							this.Categories.Add("Weapons");
							this.Categories.Add("NotRealWeapons");
							this.isWeapon = true;
							this.rapidFire = true;
							this.hierarchy = 50f;
							this.itemValue = 70;
							this.initCount = 50;
							this.stackable = true;
							this.dontAutomaticallySelect = true;
							this.dontSelectNPC = true;
							this.throwDamage = 0;
							this.shadowOffset = 1;
							this.cantDropSpecificCharacter = "MechFilled";
							this.characterExclusiveSpecificCharacter = "MechFilled";
							goto IL_8C14;
						}
						else
						{
							if (!(text == "Condom"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("NoImage");
							this.itemType = "Wearable";
							this.Categories.Add("Sex");
							this.isArmor = true;
							this.hierarchy = 3f;
							this.itemValue = 5;
							this.stackable = false;
							this.throwDamage = 0;
							this.armorDepletionType = "Everything";
							goto IL_8C14;
						}
					}
					else if (num <= 1157051642U)
					{
						if (num <= 1127129708U)
						{
							if (num != 1088492695U)
							{
								if (num != 1092807015U)
								{
									if (num != 1127129708U)
									{
										goto IL_8C14;
									}
									if (!(text == "CourierPackage"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("CourierPackage");
									this.questItem = true;
									this.shadowOffset = 0;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "GrenadeWarp"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("GrenadeWarp");
									this.itemType = "WeaponThrown";
									this.weaponCode = weaponType.WeaponThrown;
									this.Categories.Add("Weapons");
									this.Categories.Add("NonViolent");
									this.Categories.Add("Stealth");
									this.isWeapon = true;
									this.hierarchy = 32.6f;
									this.itemValue = 25;
									this.initCount = 2;
									this.rewardCount = 3;
									this.stackable = true;
									this.incendiaryDamage = true;
									this.throwDamage = 0;
									this.throwDistance = 6;
									this.dontAutomaticallySelect = true;
									this.shadowOffset = 2;
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "MiniFridge"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("MiniFridge");
								this.itemType = "Tool";
								this.Categories.Add("Supplies");
								this.Categories.Add("Food");
								this.Categories.Add("Passive");
								this.Categories.Add("Defense");
								this.hierarchy = 0f;
								this.itemValue = 50;
								this.stackable = false;
								this.throwDamage = 0;
								this.notInLoadoutMachine = true;
								goto IL_8C14;
							}
						}
						else if (num <= 1150718760U)
						{
							if (num != 1132362106U)
							{
								if (num != 1150718760U)
								{
									goto IL_8C14;
								}
								if (!(text == "Newspaper"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Note");
								this.itemType = "Readable";
								this.hierarchy = 0f;
								this.itemValue = 10;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Knife"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Knife");
								this.itemType = "WeaponMelee";
								this.weaponCode = weaponType.WeaponMelee;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 4.5f;
								this.itemValue = 30;
								this.initCount = 100;
								this.rewardCount = 200;
								this.stackable = true;
								this.meleeDamage = 8;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								this.hitSoundType = "Cut";
								goto IL_8C14;
							}
						}
						else if (num != 1151856721U)
						{
							if (num != 1157051642U)
							{
								goto IL_8C14;
							}
							if (!(text == "Silencer"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Silencer");
							this.itemType = "Combine";
							this.Categories.Add("Weapons");
							this.Categories.Add("GunAccessory");
							this.Categories.Add("Stealth");
							this.Categories.Add("Guns");
							this.hierarchy = 0f;
							this.itemValue = 50;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 4;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "Map"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Note");
							this.itemType = "Readable";
							this.hierarchy = 0f;
							this.itemValue = 50;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 2;
							goto IL_8C14;
						}
					}
					else if (num <= 1357986150U)
					{
						if (num <= 1183256710U)
						{
							if (num != 1182752160U)
							{
								if (num != 1183256710U)
								{
									goto IL_8C14;
								}
								if (!(text == "LaserGun"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("LaserGun");
								this.itemType = "WeaponProjectile";
								this.weaponCode = weaponType.WeaponProjectile;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.rapidFire = true;
								this.hierarchy = 22f;
								this.itemValue = 110;
								this.initCount = 15;
								this.initCountAI = 15;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								this.gunKnockback = 15;
								this.rechargeAmountInverse = this.initCount;
								this.cantDropSpecificCharacter = "MechFilled";
								this.characterExclusiveSpecificCharacter = "MechFilled";
								this.Categories.Add("NPCsCantPickUp");
								this.dontAutomaticallySelect = true;
								this.dontSelectNPC = true;
								this.specialMeleeTexture = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Steroids"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Steroids");
								this.itemType = "Consumable";
								this.Categories.Add("Drugs");
								this.Categories.Add("Melee");
								this.hierarchy = 0f;
								this.itemValue = 40;
								this.initCount = 1;
								this.rewardCount = 3;
								this.stackable = true;
								this.throwDamage = 0;
								this.statusEffect = "Strength";
								this.shadowOffset = 4;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
						}
						else if (num != 1249126044U)
						{
							if (num != 1357986150U)
							{
								goto IL_8C14;
							}
							if (!(text == "KillProfiterHealth"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("KillProfiterHealth");
							this.itemType = "Tool";
							this.Categories.Add("Passive");
							this.Categories.Add("Defense");
							this.hierarchy = 0f;
							this.itemValue = 70;
							this.initCount = 1;
							this.rewardCount = 1;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.notInLoadoutMachine = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "RagePoison"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("RagePoison");
							this.itemType = "Consumable";
							this.Categories.Add("Drugs");
							this.Categories.Add("Stealth");
							this.hierarchy = 0f;
							this.itemValue = 75;
							this.initCount = 1;
							this.rewardCount = 1;
							this.stackable = true;
							this.throwDamage = 0;
							this.specialDamage = true;
							this.statusEffect = "Enraged";
							this.shadowOffset = 0;
							goto IL_8C14;
						}
					}
					else if (num <= 1379998224U)
					{
						if (num != 1367205466U)
						{
							if (num != 1379998224U)
							{
								goto IL_8C14;
							}
							if (!(text == "Flask"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Flask");
							this.itemType = "Consumable";
							this.Categories.Add("Technology");
							this.hierarchy = 0f;
							this.itemValue = 5;
							this.stackable = false;
							this.specialDamage = true;
							this.throwDamage = 0;
							this.shadowOffset = 2;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "BooUrn"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("BooUrn");
							this.itemType = "Tool";
							this.Categories.Add("Weird");
							this.Categories.Add("Usable");
							this.Categories.Add("Social");
							this.itemValue = 40;
							this.initCount = 1;
							this.rewardCount = 2;
							this.stackable = true;
							this.shadowOffset = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
					}
					else if (num != 1382629684U)
					{
						if (num != 1440042383U)
						{
							goto IL_8C14;
						}
						if (!(text == "Translator"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Translator");
						this.itemType = "Tool";
						this.Categories.Add("Technology");
						this.Categories.Add("Passive");
						this.Categories.Add("Social");
						this.hierarchy = 0f;
						this.itemValue = 50;
						this.stackable = false;
						this.throwDamage = 0;
						this.shadowOffset = 1;
						this.notInLoadoutMachine = true;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "Jackhammer"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Jackhammer");
						this.itemType = "WeaponMelee";
						this.weaponCode = weaponType.WeaponMelee;
						this.Categories.Add("Supplies");
						this.Categories.Add("Weapons");
						this.isWeapon = true;
						this.hierarchy = 15f;
						this.itemValue = 5;
						this.initCount = 100;
						this.rewardCount = 200;
						this.stackable = true;
						this.meleeDamage = 10;
						this.throwDamage = 0;
						goto IL_8C14;
					}
				}
				else if (num <= 1854382392U)
				{
					if (num <= 1573811405U)
					{
						if (num <= 1505613683U)
						{
							if (num != 1467680172U)
							{
								if (num != 1489977050U)
								{
									if (num != 1505613683U)
									{
										goto IL_8C14;
									}
									if (!(text == "Lockpick"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Lockpick");
									this.itemType = "Tool";
									this.Categories.Add("Supplies");
									this.Categories.Add("NonUsableTool");
									this.Categories.Add("Stealth");
									this.canBeUsedOnDoor = true;
									this.hierarchy = 0f;
									this.itemValue = 20;
									this.initCount = 1;
									this.rewardCount = 3;
									this.stackable = true;
									this.throwDamage = 0;
									this.shadowOffset = 1;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "FreeItemVoucher"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("FreeItemVoucher");
									this.itemType = "Tool";
									this.Categories.Add("NonUsableTool");
									this.Categories.Add("Trade");
									this.hierarchy = 0f;
									this.itemValue = 50;
									this.initCount = 1;
									this.rewardCount = 1;
									this.stackable = true;
									this.throwDamage = 0;
									this.shadowOffset = 2;
									this.notInLoadoutMachine = true;
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "HamSandwich"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("HamSandwich");
								this.itemType = "Food";
								this.Categories.Add("Food");
								this.hierarchy = 0f;
								this.itemValue = 15;
								this.stackable = true;
								this.throwDamage = 0;
								this.healthChange = 10;
								this.shadowOffset = 3;
								this.rewardCount = 3;
								goto IL_8C14;
							}
						}
						else if (num <= 1538296615U)
						{
							if (num != 1513912567U)
							{
								if (num != 1538296615U)
								{
									goto IL_8C14;
								}
								if (!(text == "ResurrectionShampoo"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("ResurrectionShampoo");
								this.itemType = "Consumable";
								this.Categories.Add("Drugs");
								this.Categories.Add("Defense");
								this.hierarchy = 0f;
								this.itemValue = 200;
								this.initCount = 1;
								this.rewardCount = 1;
								this.stackable = true;
								this.throwDamage = 0;
								this.specialDamage = true;
								this.statusEffect = "Resurrection";
								this.shadowOffset = 0;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "DoorDetonator"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("DoorDetonator");
								this.itemType = "Tool";
								this.Categories.Add("Technology");
								this.Categories.Add("NonUsableTool");
								this.canBeUsedOnDoor = true;
								this.hierarchy = 0f;
								this.itemValue = 50;
								this.initCount = 1;
								this.rewardCount = 2;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								goto IL_8C14;
							}
						}
						else if (num != 1555684646U)
						{
							if (num != 1573811405U)
							{
								goto IL_8C14;
							}
							if (!(text == "BodyVanisher"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("BodyVanisher");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.hierarchy = 0f;
							this.itemValue = 20;
							this.initCount = 1;
							this.rewardCount = 5;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "MacguffinMuffin"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("MacguffinMuffin");
							this.questItem = true;
							this.shadowOffset = 0;
							goto IL_8C14;
						}
					}
					else if (num <= 1681508420U)
					{
						if (num <= 1624700090U)
						{
							if (num != 1580320738U)
							{
								if (num != 1624700090U)
								{
									goto IL_8C14;
								}
								if (!(text == "Stomp"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Stomp");
								goto IL_8C14;
							}
							else
							{
								if (!(text == "LaserBlazer"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("LaserBlazer");
								this.itemType = "Wearable";
								this.Categories.Add("Weapons");
								this.isArmor = true;
								this.hierarchy = 7f;
								this.itemValue = 70;
								this.initCount = 100;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 1;
								if (!this.contents.Contains("IgnoreLasers"))
								{
									this.contents.Add("IgnoreLasers");
									goto IL_8C14;
								}
								goto IL_8C14;
							}
						}
						else if (num != 1669810232U)
						{
							if (num != 1681508420U)
							{
								goto IL_8C14;
							}
							if (!(text == "Fedora"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Fedora");
							this.itemType = "Wearable";
							this.isArmorHead = true;
							this.permanentHeadPiece = true;
							this.behindHair = false;
							this.cantShowHair = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "AccuracyMod"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("AccuracyMod");
							this.itemType = "Combine";
							this.Categories.Add("Weapons");
							this.Categories.Add("GunAccessory");
							this.Categories.Add("Guns");
							this.hierarchy = 0f;
							this.itemValue = 50;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = -1;
							goto IL_8C14;
						}
					}
					else if (num <= 1834400925U)
					{
						if (num != 1741773036U)
						{
							if (num != 1834400925U)
							{
								goto IL_8C14;
							}
							if (!(text == "BloodTransfusionKit"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("BloodTransfusionKit");
							this.itemType = "Tool";
							this.Categories.Add("Passive");
							this.hierarchy = 0f;
							this.itemValue = 0;
							this.initCount = 1;
							this.rewardCount = 1;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.notInLoadoutMachine = true;
							this.cantDrop = true;
							this.characterExclusive = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "Lunge"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Lunge");
							goto IL_8C14;
						}
					}
					else if (num != 1853870174U)
					{
						if (num != 1854382392U)
						{
							goto IL_8C14;
						}
						if (!(text == "BaconCheeseburger"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("BaconCheeseburger");
						this.itemType = "Food";
						this.Categories.Add("Food");
						this.hierarchy = 0f;
						this.itemValue = 25;
						this.stackable = true;
						this.throwDamage = 0;
						this.healthChange = 20;
						this.shadowOffset = 1;
						this.rewardCount = 3;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "Giantizer"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Giantizer");
						this.itemType = "Consumable";
						this.Categories.Add("Drugs");
						this.hierarchy = 0f;
						this.itemValue = 100;
						this.initCount = 1;
						this.rewardCount = 1;
						this.stackable = true;
						this.throwDamage = 0;
						this.statusEffect = "Giant";
						this.shadowOffset = 2;
						this.goesInToolbar = true;
						goto IL_8C14;
					}
				}
				else if (num <= 2015328655U)
				{
					if (num <= 1884395074U)
					{
						if (num != 1859950373U)
						{
							if (num != 1865482087U)
							{
								if (num != 1884395074U)
								{
									goto IL_8C14;
								}
								if (!(text == "Giblet"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Giblet1");
								this.itemType = "NonItem";
								this.throwDamage = 0;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Shrinker"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Shrinker");
								this.itemType = "Consumable";
								this.Categories.Add("Drugs");
								this.hierarchy = 0f;
								this.itemValue = 50;
								this.initCount = 1;
								this.rewardCount = 1;
								this.stackable = true;
								this.throwDamage = 0;
								this.statusEffect = "Shrunk";
								this.shadowOffset = 2;
								goto IL_8C14;
							}
						}
						else
						{
							if (!(text == "Blowtorch"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("NoImage");
							this.itemType = "WeaponMelee";
							this.weaponCode = weaponType.WeaponMelee;
							this.Categories.Add("Supplies");
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 2f;
							this.itemValue = 5;
							this.initCount = 100;
							this.rewardCount = 200;
							this.stackable = true;
							this.meleeDamage = 10;
							this.throwDamage = 0;
							goto IL_8C14;
						}
					}
					else if (num <= 1933255657U)
					{
						if (num != 1892656820U)
						{
							if (num != 1933255657U)
							{
								goto IL_8C14;
							}
							if (!(text == "Handcuffs"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Handcuffs");
							goto IL_8C14;
						}
						else
						{
							if (!(text == "ShrinkRay"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("ShrinkRay");
							this.itemType = "WeaponProjectile";
							this.weaponCode = weaponType.WeaponProjectile;
							this.Categories.Add("Weapons");
							this.Categories.Add("NonStandardWeapons");
							this.Categories.Add("NPCsCantPickUp");
							this.isWeapon = true;
							this.hierarchy = 24f;
							this.itemValue = 100;
							this.initCount = 8;
							this.initCountAI = 6;
							this.stackable = true;
							this.throwDamage = 0;
							this.dontAutomaticallySelect = true;
							this.thiefCantSteal = true;
							this.shadowOffset = 2;
							this.gunKnockback = 15;
							this.doesNoDamage = true;
							goto IL_8C14;
						}
					}
					else if (num != 1982138149U)
					{
						if (num != 2015328655U)
						{
							goto IL_8C14;
						}
						if (!(text == "PowerDrill"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("PowerDrill");
						this.itemType = "WeaponMelee";
						this.weaponCode = weaponType.WeaponMelee;
						this.Categories.Add("Weapons");
						this.Categories.Add("Supplies");
						this.isWeapon = true;
						this.hierarchy = 10f;
						this.itemValue = 100;
						this.initCount = 100;
						this.rewardCount = 200;
						this.stackable = true;
						this.meleeDamage = 15;
						this.throwDamage = 0;
						this.shadowOffset = 4;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "Fireworks"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Fireworks");
						this.itemType = "Tool";
						this.Categories.Add("Technology");
						this.Categories.Add("Usable");
						this.itemValue = 70;
						this.initCount = 1;
						this.rewardCount = 1;
						this.stackable = true;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						this.goesInToolbar = true;
						goto IL_8C14;
					}
				}
				else if (num <= 2061591163U)
				{
					if (num <= 2056724609U)
					{
						if (num != 2037134567U)
						{
							if (num != 2056724609U)
							{
								goto IL_8C14;
							}
							if (!(text == "ZombieSpit"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("ZombieSpit");
							goto IL_8C14;
						}
						else
						{
							if (!(text == "PoliceBaton"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("PoliceBaton");
							this.itemType = "WeaponMelee";
							this.weaponCode = weaponType.WeaponMelee;
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 4f;
							this.itemValue = 30;
							this.initCount = 100;
							this.rewardCount = 200;
							this.stackable = true;
							this.meleeDamage = 8;
							this.throwDamage = 0;
							this.shadowOffset = 1;
							this.hitSoundType = "Normal";
							goto IL_8C14;
						}
					}
					else if (num != 2060602153U)
					{
						if (num != 2061591163U)
						{
							goto IL_8C14;
						}
						if (!(text == "Cannibalize"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Cannibalize");
						goto IL_8C14;
					}
					else
					{
						if (!(text == "TossItem"))
						{
							goto IL_8C14;
						}
						this.itemType = "WeaponThrown";
						this.weaponCode = weaponType.WeaponThrown;
						this.Categories.Add("Weapons");
						this.Categories.Add("NonViolent");
						this.isWeapon = true;
						this.specialDamage = true;
						this.initCount = 1;
						this.throwDamage = 14;
						this.throwDistance = 8;
						this.shadowOffset = 0;
						this.specialDamage = true;
						this.noCountText = true;
						goto IL_8C14;
					}
				}
				else if (num <= 2100596263U)
				{
					if (num != 2082964528U)
					{
						if (num != 2100596263U)
						{
							goto IL_8C14;
						}
						if (!(text == "IdentifyWand"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("IdentifyWand");
						this.itemType = "Combine";
						this.Categories.Add("Technology");
						this.hierarchy = 0f;
						this.itemValue = 20;
						this.initCount = 1;
						this.rewardCount = 3;
						this.stackable = true;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "Cigarettes"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Cigarettes");
						this.itemType = "Consumable";
						this.Categories.Add("Drugs");
						this.hierarchy = 0f;
						this.itemValue = 15;
						this.initCount = 1;
						this.rewardCount = 3;
						this.stackable = true;
						this.statusEffect = "Nicotine";
						this.throwDamage = 0;
						this.shadowOffset = 2;
						goto IL_8C14;
					}
				}
				else if (num != 2112484714U)
				{
					if (num != 2124422114U)
					{
						goto IL_8C14;
					}
					if (!(text == "Cop2Hat"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("Cop2Hat");
					this.itemType = "Wearable";
					this.isArmorHead = true;
					this.permanentHeadPiece = true;
					this.behindHair = false;
					this.cantShowHair = true;
					goto IL_8C14;
				}
				else
				{
					if (!(text == "LeafBlower"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("LeafBlower");
					this.itemType = "WeaponProjectile";
					this.weaponCode = weaponType.WeaponProjectile;
					this.Categories.Add("Weapons");
					this.Categories.Add("NonViolent");
					this.Categories.Add("NonStandardWeapons2");
					this.Categories.Add("NPCsCantPickUp");
					this.isWeapon = true;
					this.rapidFire = true;
					this.hierarchy = 29f;
					this.itemValue = 70;
					this.initCount = 200;
					this.initCountAI = 200;
					this.stackable = true;
					this.throwDamage = 0;
					this.dontAutomaticallySelect = true;
					this.shadowOffset = 3;
					this.gunKnockback = 10;
					this.doesNoDamage = true;
					goto IL_8C14;
				}
			}
			else if (num <= 3228626509U)
			{
				if (num <= 2790560561U)
				{
					if (num <= 2391385820U)
					{
						if (num <= 2277523453U)
						{
							if (num <= 2166574870U)
							{
								if (num != 2140929127U)
								{
									if (num != 2158446915U)
									{
										if (num != 2166574870U)
										{
											goto IL_8C14;
										}
										if (!(text == "WalkieTalkie"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("WalkieTalkie");
										this.itemType = "Tool";
										this.Categories.Add("Technology");
										this.Categories.Add("Usable");
										this.Categories.Add("Stealth");
										this.Categories.Add("Social");
										this.hierarchy = 0f;
										this.itemValue = 40;
										this.initCount = 1;
										this.rewardCount = 2;
										this.stackable = true;
										this.throwDamage = 0;
										this.shadowOffset = 0;
										this.goesInToolbar = true;
										goto IL_8C14;
									}
									else
									{
										if (!(text == "Hypnotizer2"))
										{
											goto IL_8C14;
										}
										this.LoadItemSprite("Hypnotizer2");
										this.itemType = "Tool";
										this.Categories.Add("Technology");
										this.Categories.Add("Usable");
										this.Categories.Add("Social");
										this.hierarchy = 0f;
										this.itemValue = 50;
										this.initCount = 1;
										this.rewardCount = 2;
										this.stackable = true;
										this.throwDamage = 0;
										this.shadowOffset = 0;
										this.goesInToolbar = true;
										goto IL_8C14;
									}
								}
								else
								{
									if (!(text == "BloodBag"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("BloodBag");
									this.itemType = "Consumable";
									this.Categories.Add("Supplies");
									this.Categories.Add("Health");
									this.hierarchy = 0f;
									this.itemValue = 20;
									this.stackable = true;
									this.throwDamage = 0;
									this.healthChange = 20;
									this.shadowOffset = 1;
									this.rewardCount = 3;
									goto IL_8C14;
								}
							}
							else if (num <= 2216646413U)
							{
								if (num != 2181158260U)
								{
									if (num != 2216646413U)
									{
										goto IL_8C14;
									}
									if (!(text == "SlaveHelmetRemover"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("SlaveHelmetRemover");
									this.itemType = "Tool";
									this.Categories.Add("Technology");
									this.Categories.Add("Usable");
									this.Categories.Add("NonUsableTool");
									this.Categories.Add("Social");
									this.hierarchy = 0f;
									this.itemValue = 50;
									this.initCount = 1;
									this.rewardCount = 1;
									this.stackable = false;
									this.throwDamage = 0;
									this.shadowOffset = 1;
									this.notInLoadoutMachine = true;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "RemoteControl"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("RemoteControl");
									this.itemType = "Tool";
									this.Categories.Add("Technology");
									this.Categories.Add("Usable");
									this.hierarchy = 0f;
									this.itemValue = 150;
									this.stackable = false;
									this.throwDamage = 0;
									this.shadowOffset = 1;
									goto IL_8C14;
								}
							}
							else if (num != 2244479931U)
							{
								if (num != 2277523453U)
								{
									goto IL_8C14;
								}
								if (!(text == "BodySwapper"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("BodySwapper");
								this.itemType = "Tool";
								this.Categories.Add("Technology");
								this.Categories.Add("Usable");
								this.Categories.Add("Stealth");
								this.Categories.Add("Social");
								this.hierarchy = 0f;
								this.itemValue = 40;
								this.initCount = 1;
								this.rewardCount = 3;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Cocaine"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Cocaine");
								this.itemType = "Consumable";
								this.Categories.Add("Drugs");
								this.Categories.Add("Movement");
								this.hierarchy = 0f;
								this.itemValue = 50;
								this.initCount = 1;
								this.rewardCount = 3;
								this.stackable = true;
								this.throwDamage = 0;
								this.statusEffect = "Fast";
								this.goesInToolbar = true;
								goto IL_8C14;
							}
						}
						else if (num <= 2310789897U)
						{
							if (num != 2288292173U)
							{
								if (num != 2309156678U)
								{
									if (num != 2310789897U)
									{
										goto IL_8C14;
									}
									if (!(text == "Blueprints"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Blueprints");
									this.questItem = true;
									this.shadowOffset = 1;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "Headphones"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Headphones");
									this.itemType = "Wearable";
									this.isArmorHead = true;
									this.permanentHeadPiece = true;
									this.behindHair = false;
									this.cantShowHair = false;
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "Laptop"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Laptop");
								this.itemType = "Tool";
								this.Categories.Add("Technology");
								this.Categories.Add("Usable");
								this.canBeUsedOnComputer = true;
								this.hierarchy = 0f;
								this.initCount = 1;
								this.itemValue = 250;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
						}
						else if (num <= 2330986522U)
						{
							if (num != 2312878903U)
							{
								if (num != 2330986522U)
								{
									goto IL_8C14;
								}
								if (!(text == "CardboardBox"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("CardboardBox");
								this.itemType = "Tool";
								this.Categories.Add("Supplies");
								this.Categories.Add("Usable");
								this.Categories.Add("Stealth");
								this.hierarchy = 0f;
								this.itemValue = 50;
								this.initCount = 1;
								this.rewardCount = 3;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Boombox"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Boombox");
								this.itemType = "Tool";
								this.Categories.Add("Technology");
								this.Categories.Add("Usable");
								this.Categories.Add("Stealth");
								this.specialDamage = true;
								this.hierarchy = 0f;
								this.itemValue = 30;
								this.initCount = 1;
								this.rewardCount = 1;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
						}
						else if (num != 2349274910U)
						{
							if (num != 2391385820U)
							{
								goto IL_8C14;
							}
							if (!(text == "ProtectiveShell"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("ProtectiveShell");
							this.initCount = 50;
							this.lowCountThreshold = 15;
							this.stackable = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "CigaretteLighter"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("CigaretteLighter");
							this.itemType = "Tool";
							this.Categories.Add("Supplies");
							this.Categories.Add("Usable");
							this.hierarchy = 0f;
							this.itemValue = 10;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 3;
							this.goesInToolbar = true;
							this.notInLoadoutMachine = true;
							goto IL_8C14;
						}
					}
					else if (num <= 2602159992U)
					{
						if (num <= 2472490016U)
						{
							if (num != 2419898797U)
							{
								if (num != 2423464380U)
								{
									if (num != 2472490016U)
									{
										goto IL_8C14;
									}
									if (!(text == "KnockerMelee"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("NoImage");
									this.itemType = "WeaponMelee";
									this.weaponCode = weaponType.WeaponMelee;
									this.Categories.Add("Weapons");
									this.isWeapon = true;
									this.hierarchy = 4f;
									this.itemValue = 5;
									this.stackable = true;
									this.meleeDamage = 0;
									this.throwDamage = 0;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "MachineGun"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("MachineGun");
									this.itemType = "WeaponProjectile";
									this.weaponCode = weaponType.WeaponProjectile;
									this.Categories.Add("Weapons");
									this.isWeapon = true;
									this.rapidFire = true;
									this.hierarchy = 22f;
									this.itemValue = 110;
									this.initCount = 50;
									this.initCountAI = 30;
									this.stackable = true;
									this.throwDamage = 0;
									this.shadowOffset = 2;
									this.gunKnockback = 15;
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "Will"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Will");
								this.questItem = true;
								this.shadowOffset = 0;
								goto IL_8C14;
							}
						}
						else if (num <= 2586784559U)
						{
							if (num != 2534471568U)
							{
								if (num != 2586784559U)
								{
									goto IL_8C14;
								}
								if (!(text == "SafeCombination"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Note");
								this.itemType = "Tool";
								this.Categories.Add("NonUsableTool");
								this.canBeUsedOnSafe = true;
								this.isSafeCombination = true;
								this.hierarchy = 0f;
								this.itemValue = 0;
								this.initCount = 1;
								this.rewardCount = 2;
								this.stackable = true;
								this.throwDamage = 0;
								this.cantBeCloned = true;
								this.shadowOffset = 2;
								this.destroyAtLevelEnd = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "SniperRifle"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("SniperRifle");
								this.itemType = "WeaponProjectile";
								this.weaponCode = weaponType.WeaponProjectile;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 23f;
								this.itemValue = 80;
								this.initCount = 10;
								this.initCountAI = 10;
								this.stackable = true;
								this.throwDamage = 0;
								this.dontAutomaticallySelect = true;
								this.thiefCantSteal = true;
								this.shadowOffset = 3;
								goto IL_8C14;
							}
						}
						else if (num != 2587637399U)
						{
							if (num != 2602159992U)
							{
								goto IL_8C14;
							}
							if (!(text == "FiveLeafClover"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("FiveLeafClover");
							this.itemType = "Tool";
							this.Categories.Add("Passive");
							this.hierarchy = 0f;
							this.itemValue = 140;
							this.initCount = 1;
							this.rewardCount = 1;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.notInLoadoutMachine = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "Chainsaw"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Chainsaw");
							this.itemType = "WeaponMelee";
							this.weaponCode = weaponType.WeaponMelee;
							this.Categories.Add("Weapons");
							this.Categories.Add("Supplies");
							this.isWeapon = true;
							this.hierarchy = 10f;
							this.itemValue = 100;
							this.initCount = 100;
							this.rewardCount = 200;
							this.stackable = true;
							this.meleeDamage = 15;
							this.throwDamage = 0;
							this.shadowOffset = 4;
							this.hitSoundType = "Cut";
							goto IL_8C14;
						}
					}
					else if (num <= 2703190414U)
					{
						if (num <= 2665595067U)
						{
							if (num != 2652616719U)
							{
								if (num != 2665595067U)
								{
									goto IL_8C14;
								}
								if (!(text == "Axe"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Axe");
								this.itemType = "WeaponMelee";
								this.weaponCode = weaponType.WeaponMelee;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 6f;
								this.itemValue = 70;
								this.initCount = 100;
								this.rewardCount = 200;
								this.stackable = true;
								this.meleeDamage = 11;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.hitSoundType = "Cut";
								goto IL_8C14;
							}
							else
							{
								if (!(text == "LandMine"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("LandMine");
								this.itemType = "WeaponThrown";
								this.weaponCode = weaponType.WeaponThrown;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 35f;
								this.itemValue = 30;
								this.initCount = 2;
								this.rewardCount = 3;
								this.stackable = true;
								this.throwDamage = 0;
								this.throwDistance = 4;
								this.incendiaryDamage = true;
								this.dontAutomaticallySelect = true;
								this.thiefCantSteal = true;
								this.shadowOffset = 3;
								this.reactOnTouch = true;
								this.specialDamage = true;
								goto IL_8C14;
							}
						}
						else if (num != 2696602498U)
						{
							if (num != 2703190414U)
							{
								goto IL_8C14;
							}
							if (!(text == "PowerSap"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("PowerSap");
							this.lowCountThreshold = 100;
							this.initCount = 0;
							this.stackable = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "VoodooDoll"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("VoodooDoll");
							this.itemType = "Tool";
							this.Categories.Add("Weird");
							this.hierarchy = 0f;
							this.itemValue = 5;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 1;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
					}
					else if (num <= 2734490073U)
					{
						if (num != 2721012369U)
						{
							if (num != 2734490073U)
							{
								goto IL_8C14;
							}
							if (!(text == "HologramItem"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("HologramItem");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.Categories.Add("Stealth");
							this.hierarchy = 0f;
							this.itemValue = 30;
							this.initCount = 1;
							this.rewardCount = 2;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "HatRed"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("HatRed");
							this.itemType = "Wearable";
							this.isArmorHead = true;
							this.permanentHeadPiece = true;
							this.behindHair = false;
							this.cantShowHair = true;
							goto IL_8C14;
						}
					}
					else if (num != 2776971666U)
					{
						if (num != 2790560561U)
						{
							goto IL_8C14;
						}
						if (!(text == "SafeBuster"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("SafeBuster");
						this.itemType = "Tool";
						this.Categories.Add("Supplies");
						this.Categories.Add("NonUsableTool");
						this.Categories.Add("Stealth");
						this.canBeUsedOnSafe = true;
						this.hierarchy = 0f;
						this.itemValue = 30;
						this.initCount = 1;
						this.rewardCount = 3;
						this.stackable = true;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "CopHat"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("CopHat");
						this.itemType = "Wearable";
						this.isArmorHead = true;
						this.permanentHeadPiece = true;
						this.behindHair = false;
						this.cantShowHair = true;
						goto IL_8C14;
					}
				}
				else if (num <= 3034593030U)
				{
					if (num <= 2897010148U)
					{
						if (num <= 2826409085U)
						{
							if (num != 2805208460U)
							{
								if (num != 2815692846U)
								{
									if (num != 2826409085U)
									{
										goto IL_8C14;
									}
									if (!(text == "CubeOfLampey"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("CubeOfLampey");
									this.itemType = "Tool";
									this.Categories.Add("Passive");
									this.Categories.Add("Trade");
									this.hierarchy = 0f;
									this.itemValue = 4;
									this.stackable = false;
									this.throwDamage = 0;
									this.shadowOffset = 1;
									this.cantBeCloned = true;
									this.notInLoadoutMachine = true;
									this.hasCharges = true;
									this.stackable = true;
									this.initCount = 10;
									this.rewardCount = 10;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "Matches"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Matches");
									this.itemType = "Tool";
									this.Categories.Add("Supplies");
									this.hierarchy = 0f;
									this.itemValue = 10;
									this.initCount = 10;
									this.stackable = true;
									this.throwDamage = 0;
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "PlasmaSword"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("PlasmaSword");
								this.itemType = "WeaponMelee";
								this.weaponCode = weaponType.WeaponMelee;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 9f;
								this.itemValue = 60;
								this.initCount = 100;
								this.rewardCount = 200;
								this.stackable = true;
								this.meleeDamage = 13;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.hitSoundType = "Cut";
								goto IL_8C14;
							}
						}
						else if (num <= 2828311116U)
						{
							if (num != 2827290715U)
							{
								if (num != 2828311116U)
								{
									goto IL_8C14;
								}
								if (!(text == "ThiefHat"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("ThiefHat");
								this.itemType = "Wearable";
								this.isArmorHead = true;
								this.permanentHeadPiece = true;
								this.behindHair = false;
								this.cantShowHair = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "BombMaker"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("BombMaker");
								this.itemType = "Combine";
								this.Categories.Add("Technology");
								this.Categories.Add("GunAccessory");
								this.Categories.Add("Guns");
								this.hierarchy = 0f;
								this.itemValue = 4;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.notInLoadoutMachine = true;
								this.hasCharges = true;
								this.stackable = true;
								this.initCount = 0;
								this.rewardCount = 0;
								this.cantDropSpecificCharacter = "Demolitionist";
								this.characterExclusiveSpecificCharacter = "Demolitionist";
								this.cantStoreInATMMachine = true;
								this.cantBeCloned = true;
								goto IL_8C14;
							}
						}
						else if (num != 2859225292U)
						{
							if (num != 2897010148U)
							{
								goto IL_8C14;
							}
							if (!(text == "MindReaderDevice"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("NoImage");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.hierarchy = 0f;
							this.itemValue = 100;
							this.stackable = false;
							this.throwDamage = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "BearTrapPark"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("BearTrapPark");
							this.itemType = "WeaponThrown";
							this.weaponCode = weaponType.WeaponThrown;
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 35f;
							this.itemValue = 30;
							this.initCount = 1;
							this.rewardCount = 5;
							this.stackable = true;
							this.throwDamage = 0;
							this.throwDistance = 4;
							this.touchDamage = 15;
							this.noSoundOnAgentHit = true;
							this.specialDamage = true;
							this.statusEffect = "Slow";
							this.dontAutomaticallySelect = true;
							this.shadowOffset = 2;
							this.dontFlash = true;
							this.noShadow = true;
							goto IL_8C14;
						}
					}
					else if (num <= 2976751635U)
					{
						if (num <= 2949065301U)
						{
							if (num != 2905088039U)
							{
								if (num != 2949065301U)
								{
									goto IL_8C14;
								}
								if (!(text == "Tooth"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Tooth");
								this.questItem = true;
								this.shadowOffset = 1;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "HotFud"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("HotFud");
								this.itemType = "Food";
								this.Categories.Add("Food");
								this.hierarchy = 0f;
								this.itemValue = 15;
								this.stackable = true;
								this.throwDamage = 0;
								this.healthChange = 15;
								this.shadowOffset = -1;
								goto IL_8C14;
							}
						}
						else if (num != 2968063842U)
						{
							if (num != 2976751635U)
							{
								goto IL_8C14;
							}
							if (!(text == "VisionDetector"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("NoImage");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.hierarchy = 0f;
							this.itemValue = 5;
							this.stackable = false;
							this.throwDamage = 0;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "FactoryObject"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite(this.gc.Choose<string>("Giblet1", "Giblet2", new string[] { "Giblet3", "Giblet4", "Giblet5" }));
							this.itemType = "NonItem";
							this.noShadow = true;
							this.canCatchFire = true;
							this.throwDamage = 0;
							goto IL_8C14;
						}
					}
					else if (num <= 3008056303U)
					{
						if (num != 3004663970U)
						{
							if (num != 3008056303U)
							{
								goto IL_8C14;
							}
							if (!(text == "Money"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Money");
							this.itemType = "Money";
							this.Categories.Add("Money");
							this.Categories.Add("Passive");
							this.hierarchy = 0f;
							this.itemValue = 1;
							this.initCount = 300;
							this.stackable = true;
							this.throwDamage = 0;
							this.cantBeCloned = true;
							this.shadowOffset = 4;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "KeyCard"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("KeyCard");
							this.itemType = "Tool";
							this.Categories.Add("NonUsableTool");
							this.isKey = true;
							this.hierarchy = 0f;
							this.itemValue = 0;
							this.stackable = true;
							this.throwDamage = 0;
							this.cantBeCloned = true;
							this.shadowOffset = 3;
							this.destroyAtLevelEnd = true;
							goto IL_8C14;
						}
					}
					else if (num != 3033830214U)
					{
						if (num != 3034593030U)
						{
							goto IL_8C14;
						}
						if (!(text == "Shuriken"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Shuriken");
						this.itemType = "WeaponThrown";
						this.weaponCode = weaponType.WeaponThrown;
						this.Categories.Add("Weapons");
						this.isWeapon = true;
						this.hierarchy = 18f;
						this.itemValue = 5;
						this.initCount = 10;
						this.rewardCount = 15;
						this.stackable = true;
						this.throwDamage = 10;
						this.throwDistance = 8;
						this.throwExtraDist = true;
						this.noSoundOnAgentHit = true;
						this.dontAutomaticallySelect = true;
						this.specialDamage = true;
						this.shadowOffset = 2;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "ResearchGun"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("ResearchGun");
						this.itemType = "WeaponProjectile";
						this.weaponCode = weaponType.WeaponProjectile;
						this.Categories.Add("Weapons");
						this.Categories.Add("NonViolent");
						this.Categories.Add("NonStandardWeapons2");
						this.Categories.Add("NotRealWeapons");
						this.isWeapon = true;
						this.rapidFire = true;
						this.hierarchy = 30.5f;
						this.itemValue = 0;
						this.stackable = true;
						this.throwDamage = 0;
						this.dontAutomaticallySelect = true;
						this.shadowOffset = 3;
						this.gunKnockback = 0;
						this.noRefills = true;
						this.cantDropSpecificCharacter = "Scientist";
						this.characterExclusiveSpecificCharacter = "Scientist";
						this.notInLoadoutMachine = true;
						this.noCountText = true;
						this.doesNoDamage = true;
						goto IL_8C14;
					}
				}
				else if (num <= 3125253844U)
				{
					if (num <= 3062481857U)
					{
						if (num != 3042427187U)
						{
							if (num != 3057370298U)
							{
								if (num != 3062481857U)
								{
									goto IL_8C14;
								}
								if (!(text == "Rag"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Rag");
								this.itemType = "Junk";
								this.Categories.Add("Supplies");
								this.hierarchy = 0f;
								this.itemValue = 5;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "MayorBadge"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("MayorBadge");
								this.itemType = "Wearable";
								this.isArmor = true;
								this.hierarchy = 1f;
								this.itemValue = 0;
								this.stackable = false;
								this.throwDamage = 0;
								this.noCountText = true;
								this.shadowOffset = 2;
								goto IL_8C14;
							}
						}
						else
						{
							if (!(text == "GuidedMissileLauncher"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("NoImage");
							this.itemType = "WeaponProjectile";
							this.weaponCode = weaponType.WeaponProjectile;
							this.Categories.Add("Weapons");
							this.Categories.Add("NonStandardWeapons");
							this.isWeapon = true;
							this.hierarchy = 24f;
							this.itemValue = 180;
							this.initCount = 5;
							this.initCountAI = 5;
							this.stackable = true;
							this.dontAutomaticallySelect = true;
							this.thiefCantSteal = true;
							this.throwDamage = 0;
							goto IL_8C14;
						}
					}
					else if (num <= 3077019482U)
					{
						if (num != 3076743958U)
						{
							if (num != 3077019482U)
							{
								goto IL_8C14;
							}
							if (!(text == "HackingTool"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("HackingTool");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.Categories.Add("Stealth");
							this.canBeUsedOnComputer = true;
							this.hierarchy = 0f;
							this.itemValue = 30;
							this.initCount = 1;
							this.rewardCount = 2;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "Shovel"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Shovel");
							this.itemType = "WeaponMelee";
							this.weaponCode = weaponType.WeaponMelee;
							this.Categories.Add("Supplies");
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 14f;
							this.itemValue = 40;
							this.initCount = 100;
							this.rewardCount = 200;
							this.stackable = true;
							this.meleeDamage = 8;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.hitSoundType = "Normal";
							goto IL_8C14;
						}
					}
					else if (num != 3121637132U)
					{
						if (num != 3125253844U)
						{
							goto IL_8C14;
						}
						if (!(text == "Rock"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Rock");
						this.itemType = "WeaponThrown";
						this.weaponCode = weaponType.WeaponThrown;
						this.Categories.Add("Weapons");
						this.Categories.Add("NonViolent");
						this.isWeapon = true;
						this.hierarchy = 40f;
						this.itemValue = 5;
						this.initCount = 1;
						this.rewardCount = 10;
						this.stackable = true;
						if (this.gc.levelType == "Tutorial")
						{
							this.throwDamage = 0;
						}
						else
						{
							this.throwDamage = 5;
						}
						this.throwDistance = 8;
						this.throwExtraDist = true;
						this.dontAutomaticallySelect = true;
						this.specialDamage = true;
						this.shadowOffset = 4;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "RubberBulletsMod"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("RubberBulletsMod");
						this.itemType = "Combine";
						this.Categories.Add("Weapons");
						this.Categories.Add("GunAccessory");
						this.Categories.Add("Guns");
						this.hierarchy = 0f;
						this.itemValue = 50;
						this.stackable = true;
						this.throwDamage = 0;
						this.shadowOffset = 2;
						goto IL_8C14;
					}
				}
				else if (num <= 3175587640U)
				{
					if (num <= 3159617975U)
					{
						if (num != 3156467214U)
						{
							if (num != 3159617975U)
							{
								goto IL_8C14;
							}
							if (!(text == "FriendPhone"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("FriendPhone");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.Categories.Add("Social");
							this.hierarchy = 0f;
							this.itemValue = 50;
							this.initCount = 1;
							this.rewardCount = 2;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "WallBypasser"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("WallBypasser");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.Categories.Add("Stealth");
							this.hierarchy = 0f;
							this.itemValue = 40;
							this.initCount = 1;
							this.rewardCount = 4;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
					}
					else if (num != 3161177015U)
					{
						if (num != 3175587640U)
						{
							goto IL_8C14;
						}
						if (!(text == "FlamingSword"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Sword");
						this.itemType = "WeaponMelee";
						this.weaponCode = weaponType.WeaponMelee;
						this.Categories.Add("Weapons");
						this.isWeapon = true;
						this.hierarchy = 9f;
						this.itemValue = 100;
						this.initCount = 100;
						this.rewardCount = 200;
						this.stackable = true;
						this.meleeDamage = 15;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						this.hitSoundType = "Cut";
						goto IL_8C14;
					}
					else
					{
						if (!(text == "PortableSellOMatic"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("PortableSellOMatic");
						this.itemType = "Combine";
						this.Categories.Add("Technology");
						this.Categories.Add("Trade");
						this.hierarchy = 0f;
						this.itemValue = 100;
						this.initCount = 1;
						this.rewardCount = 1;
						this.stackable = false;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						this.notInLoadoutMachine = true;
						this.cantDropSpecificCharacter = "Shopkeeper";
						goto IL_8C14;
					}
				}
				else if (num <= 3200209426U)
				{
					if (num != 3185139607U)
					{
						if (num != 3200209426U)
						{
							goto IL_8C14;
						}
						if (!(text == "Toss"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Toss");
						goto IL_8C14;
					}
					else
					{
						if (!(text == "WaterPistol"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("WaterPistol");
						this.weaponCode = weaponType.WeaponProjectile;
						this.itemType = "Combine";
						this.Categories.Add("Weapons");
						this.Categories.Add("NonStandardWeapons2");
						this.Categories.Add("NPCsCantPickUp");
						this.isWeapon = false;
						this.hierarchy = 30f;
						this.itemValue = 100;
						this.initCount = 0;
						this.maxAmmo = 5;
						this.initCountAI = 5;
						this.stackable = true;
						this.throwDamage = 0;
						this.dontAutomaticallySelect = true;
						this.shadowOffset = 2;
						this.weaponToBeLoaded = true;
						this.cantBeCloned = true;
						this.noRefills = true;
						this.notInLoadoutMachine = true;
						this.doesNoDamage = true;
						goto IL_8C14;
					}
				}
				else if (num != 3208608406U)
				{
					if (num != 3228626509U)
					{
						goto IL_8C14;
					}
					if (!(text == "Rope"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("NoImage");
					this.itemType = "Tool";
					this.Categories.Add("Supplies");
					this.hierarchy = 0f;
					this.itemValue = 5;
					this.stackable = false;
					this.throwDamage = 0;
					goto IL_8C14;
				}
				else
				{
					if (!(text == "BodyguardTether"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("BodyguardTether");
					this.itemType = "Tool";
					this.Categories.Add("Passive");
					this.hierarchy = 0f;
					this.itemValue = 0;
					this.initCount = 1;
					this.rewardCount = 1;
					this.stackable = false;
					this.throwDamage = 0;
					this.shadowOffset = 0;
					this.notInLoadoutMachine = true;
					this.cantDrop = true;
					this.characterExclusive = true;
					this.equipped = true;
					goto IL_8C14;
				}
			}
			else if (num <= 3694390630U)
			{
				if (num <= 3428428504U)
				{
					if (num <= 3336821872U)
					{
						if (num <= 3293489385U)
						{
							if (num != 3236626567U)
							{
								if (num != 3292238774U)
								{
									if (num != 3293489385U)
									{
										goto IL_8C14;
									}
									if (!(text == "InvisibleLimitedItem"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("InvisibleLimitedItem");
									this.lowCountThreshold = 100;
									this.initCount = 0;
									this.stackable = true;
									goto IL_8C14;
								}
								else
								{
									if (!(text == "Revolver"))
									{
										goto IL_8C14;
									}
									this.LoadItemSprite("Revolver");
									this.itemType = "WeaponProjectile";
									this.weaponCode = weaponType.WeaponProjectile;
									this.Categories.Add("Weapons");
									this.isWeapon = true;
									this.hierarchy = 21.5f;
									this.itemValue = 90;
									this.initCount = 10;
									this.initCountAI = 6;
									this.stackable = true;
									this.throwDamage = 0;
									this.shadowOffset = 2;
									this.gunKnockback = 30;
									goto IL_8C14;
								}
							}
							else
							{
								if (!(text == "MechTransformItem"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("MechTransformItem");
								this.itemType = "Tool";
								this.Categories.Add("Technology");
								this.Categories.Add("Usable");
								this.hierarchy = 0f;
								this.itemValue = 0;
								this.initCount = 1;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.goesInToolbar = true;
								this.cantDrop = true;
								this.characterExclusive = true;
								goto IL_8C14;
							}
						}
						else if (num <= 3329130761U)
						{
							if (num != 3317523543U)
							{
								if (num != 3329130761U)
								{
									goto IL_8C14;
								}
								if (!(text == "StealingGlove"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("StealingGlove");
								this.itemType = "WeaponMelee";
								this.weaponCode = weaponType.WeaponMelee;
								this.Categories.Add("Weapons");
								this.isWeapon = true;
								this.hierarchy = 0f;
								this.itemValue = 100;
								this.initCount = 100;
								this.meleeDamage = 5;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.nonLethal = true;
								this.specialMeleeTexture = true;
								this.hitSoundType = "Normal";
								this.meleeNoHit = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Antidote"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Antidote");
								this.itemType = "Consumable";
								this.Categories.Add("Drugs");
								this.Categories.Add("Movement");
								this.hierarchy = 0f;
								this.itemValue = 50;
								this.initCount = 1;
								this.rewardCount = 3;
								this.stackable = true;
								this.throwDamage = 0;
								this.statusEffect = "BlockDebuffs";
								this.shadowOffset = 1;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
						}
						else if (num != 3331684164U)
						{
							if (num != 3336821872U)
							{
								goto IL_8C14;
							}
							if (!(text == "Banana"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Banana");
							this.itemType = "Food";
							this.Categories.Add("Food");
							this.hierarchy = 0f;
							this.itemValue = 15;
							this.stackable = true;
							this.throwDamage = 0;
							this.healthChange = 10;
							this.shadowOffset = 1;
							this.rewardCount = 3;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "CritterUpper"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("CritterUpper");
							this.itemType = "Consumable";
							this.Categories.Add("Drugs");
							this.Categories.Add("Melee");
							this.hierarchy = 0f;
							this.itemValue = 50;
							this.initCount = 1;
							this.rewardCount = 1;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 2;
							this.statusEffect = "AlwaysCrit";
							this.goesInToolbar = true;
							goto IL_8C14;
						}
					}
					else if (num <= 3380562620U)
					{
						if (num != 3371870767U)
						{
							if (num != 3372478829U)
							{
								if (num != 3380562620U)
								{
									goto IL_8C14;
								}
								if (!(text == "GrenadeKnocker"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("GrenadeKnocker");
								this.itemType = "WeaponThrown";
								this.weaponCode = weaponType.WeaponThrown;
								this.Categories.Add("Weapons");
								this.Categories.Add("NonViolent");
								this.isWeapon = true;
								this.hierarchy = 28f;
								this.itemValue = 20;
								this.initCount = 2;
								this.rewardCount = 6;
								this.stackable = true;
								this.incendiaryDamage = true;
								this.throwDamage = 0;
								this.throwDistance = 6;
								this.dontAutomaticallySelect = true;
								this.shadowOffset = 2;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "SignedBaseball"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("SignedBaseball");
								this.questItem = true;
								this.shadowOffset = 1;
								goto IL_8C14;
							}
						}
						else
						{
							if (!(text == "Flamethrower"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Flamethrower");
							this.itemType = "WeaponProjectile";
							this.weaponCode = weaponType.WeaponProjectile;
							this.Categories.Add("Weapons");
							this.Categories.Add("NonStandardWeapons");
							this.isWeapon = true;
							this.rapidFire = true;
							this.shortRangeProjectile = true;
							this.longerRapidFire = true;
							this.hierarchy = 25f;
							this.itemValue = 120;
							this.initCount = 100;
							this.initCountAI = 60;
							this.stackable = true;
							this.throwDamage = 0;
							this.dontAutomaticallySelect = true;
							this.shadowOffset = 2;
							this.gunKnockback = 5;
							goto IL_8C14;
						}
					}
					else if (num <= 3402792544U)
					{
						if (num != 3390878709U)
						{
							if (num != 3402792544U)
							{
								goto IL_8C14;
							}
							if (!(text == "GrapplingHook"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("GrapplingHook");
							this.itemType = "WeaponProjectile";
							this.weaponCode = weaponType.WeaponProjectile;
							this.Categories.Add("Supplies");
							this.isWeapon = true;
							this.hierarchy = 1f;
							this.itemValue = 5;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 2;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "AmmoStealer"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("AmmoStealer");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.Categories.Add("GunAccessory");
							this.Categories.Add("Guns");
							this.hierarchy = 0f;
							this.itemValue = 35;
							this.initCount = 1;
							this.rewardCount = 2;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.goesInToolbar = true;
							goto IL_8C14;
						}
					}
					else if (num != 3421664472U)
					{
						if (num != 3428428504U)
						{
							goto IL_8C14;
						}
						if (!(text == "MechTransform"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("MechTransform");
						this.lowCountThreshold = 100;
						this.initCount = 0;
						this.stackable = true;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "ForceField"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("ForceField");
						this.itemType = "Tool";
						this.Categories.Add("Technology");
						this.Categories.Add("Usable");
						this.itemValue = 50;
						this.initCount = 1;
						this.rewardCount = 2;
						this.stackable = true;
						this.shadowOffset = 0;
						this.goesInToolbar = true;
						goto IL_8C14;
					}
				}
				else if (num <= 3523006162U)
				{
					if (num <= 3458444609U)
					{
						if (num != 3440297014U)
						{
							if (num != 3441084684U)
							{
								if (num != 3458444609U)
								{
									goto IL_8C14;
								}
								if (!(text == "CyanidePill"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("CyanidePill");
								this.itemType = "Consumable";
								this.Categories.Add("Drugs");
								this.Categories.Add("Stealth");
								this.hierarchy = 0f;
								this.itemValue = 150;
								this.initCount = 1;
								this.rewardCount = 2;
								this.stackable = true;
								this.throwDamage = 0;
								this.statusEffect = "Cyanide";
								this.shadowOffset = 4;
								this.goesInToolbar = false;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Key"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Key");
								this.itemType = "Tool";
								this.Categories.Add("NonUsableTool");
								this.isKey = true;
								this.hierarchy = 0f;
								this.itemValue = 0;
								this.stackable = true;
								this.throwDamage = 0;
								this.cantBeCloned = true;
								this.shadowOffset = 1;
								this.destroyAtLevelEnd = true;
								goto IL_8C14;
							}
						}
						else
						{
							if (!(text == "Sword"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Sword");
							this.itemType = "WeaponMelee";
							this.weaponCode = weaponType.WeaponMelee;
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 8f;
							this.itemValue = 60;
							this.initCount = 100;
							this.rewardCount = 200;
							this.stackable = true;
							this.meleeDamage = 11;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.hitSoundType = "Cut";
							goto IL_8C14;
						}
					}
					else if (num <= 3477275435U)
					{
						if (num != 3474116847U)
						{
							if (num != 3477275435U)
							{
								goto IL_8C14;
							}
							if (!(text == "RemoteBomb"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("RemoteBomb");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.Categories.Add("Bomb");
							this.itemValue = 20;
							this.initCount = 3;
							this.rewardCount = 3;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 1;
							this.incendiaryDamage = true;
							this.goesInToolbar = true;
							this.cantStoreInATMMachine = true;
							this.reactOnTouch = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "Possess"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("Possess");
							this.lowCountThreshold = 100;
							this.initCount = 0;
							this.stackable = true;
							goto IL_8C14;
						}
					}
					else if (num != 3479447095U)
					{
						if (num != 3523006162U)
						{
							goto IL_8C14;
						}
						if (!(text == "HatBlue"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("HatBlue");
						this.itemType = "Wearable";
						this.isArmorHead = true;
						this.permanentHeadPiece = true;
						this.behindHair = false;
						this.cantShowHair = true;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "Depossessor"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Depossessor");
						this.itemType = "Tool";
						this.Categories.Add("Technology");
						this.Categories.Add("Usable");
						this.hierarchy = 0f;
						this.itemValue = 0;
						this.initCount = 1;
						this.stackable = false;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						this.goesInToolbar = true;
						this.cantDrop = true;
						this.characterExclusive = true;
						goto IL_8C14;
					}
				}
				else if (num <= 3602518627U)
				{
					if (num <= 3590182600U)
					{
						if (num != 3537700832U)
						{
							if (num != 3590182600U)
							{
								goto IL_8C14;
							}
							if (!(text == "FireproofSuit"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("FireproofSuit");
							this.itemType = "Wearable";
							this.Categories.Add("Weapons");
							this.isArmor = true;
							this.hierarchy = 7f;
							this.itemValue = 70;
							this.initCount = 100;
							this.stackable = false;
							this.throwDamage = 0;
							this.shadowOffset = 1;
							this.armorDepletionType = "FireAndEverything";
							if (!this.contents.Contains("ResistFire"))
							{
								this.contents.Add("ResistFire");
							}
							if (!this.contents.Contains("ResistDamageSmall"))
							{
								this.contents.Add("ResistDamageSmall");
								goto IL_8C14;
							}
							goto IL_8C14;
						}
						else
						{
							if (!(text == "DartPoison"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("WaterPistol");
							this.itemType = "WeaponThrown";
							this.weaponCode = weaponType.WeaponThrown;
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 38f;
							this.itemValue = 20;
							this.initCount = 1;
							this.stackable = true;
							this.throwDamage = 0;
							goto IL_8C14;
						}
					}
					else if (num != 3596542910U)
					{
						if (num != 3602518627U)
						{
							goto IL_8C14;
						}
						if (!(text == "Briefcase"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Briefcase");
						this.questItem = true;
						this.shadowOffset = 1;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "WindowCutter"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("WindowCutter");
						this.itemType = "Tool";
						this.Categories.Add("Supplies");
						this.Categories.Add("NonUsableTool");
						this.Categories.Add("Stealth");
						this.canBeUsedOnWindow = true;
						this.hierarchy = 0f;
						this.itemValue = 30;
						this.initCount = 1;
						this.rewardCount = 3;
						this.stackable = true;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						goto IL_8C14;
					}
				}
				else if (num <= 3656869589U)
				{
					if (num != 3633522595U)
					{
						if (num != 3656869589U)
						{
							goto IL_8C14;
						}
						if (!(text == "KillerThrower"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("KillerThrower");
						this.itemType = "Consumable";
						this.Categories.Add("Drugs");
						this.hierarchy = 0f;
						this.itemValue = 50;
						this.initCount = 1;
						this.rewardCount = 1;
						this.stackable = true;
						this.throwDamage = 0;
						this.statusEffect = "KillerThrower";
						this.shadowOffset = 3;
						this.goesInToolbar = true;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "Hypnotizer"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Hypnotizer");
						this.itemType = "Tool";
						this.Categories.Add("Technology");
						this.Categories.Add("Usable");
						this.Categories.Add("Social");
						this.hierarchy = 0f;
						this.itemValue = 30;
						this.initCount = 1;
						this.rewardCount = 3;
						this.stackable = true;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						this.goesInToolbar = true;
						goto IL_8C14;
					}
				}
				else if (num != 3674808079U)
				{
					if (num != 3694390630U)
					{
						goto IL_8C14;
					}
					if (!(text == "MayorEvidence"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("MayorEvidence");
					this.questItem = true;
					this.shadowOffset = 0;
					goto IL_8C14;
				}
				else
				{
					if (!(text == "MolotovCocktail"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("MolotovCocktail");
					this.itemType = "WeaponThrown";
					this.weaponCode = weaponType.WeaponThrown;
					this.Categories.Add("Weapons");
					this.isWeapon = true;
					this.hierarchy = 34f;
					this.itemValue = 20;
					this.initCount = 3;
					this.rewardCount = 5;
					this.stackable = true;
					this.incendiaryDamage = true;
					this.dontAutomaticallySelect = true;
					this.thiefCantSteal = true;
					this.throwDamage = 0;
					this.throwDistance = 6;
					goto IL_8C14;
				}
			}
			else if (num <= 4015435100U)
			{
				if (num <= 3857915237U)
				{
					if (num <= 3734750536U)
					{
						if (num != 3727194806U)
						{
							if (num != 3732063721U)
							{
								if (num != 3734750536U)
								{
									goto IL_8C14;
								}
								if (!(text == "FourLeafClover"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("FourLeafClover");
								this.itemType = "Tool";
								this.Categories.Add("Passive");
								this.hierarchy = 0f;
								this.itemValue = 80;
								this.initCount = 1;
								this.rewardCount = 1;
								this.stackable = false;
								this.throwDamage = 0;
								this.shadowOffset = 0;
								this.notInLoadoutMachine = true;
								goto IL_8C14;
							}
							else
							{
								if (!(text == "Teleporter"))
								{
									goto IL_8C14;
								}
								this.LoadItemSprite("Teleporter");
								this.itemType = "Tool";
								this.Categories.Add("Technology");
								this.Categories.Add("Usable");
								this.hierarchy = 0f;
								this.itemValue = 15;
								this.initCount = 1;
								this.rewardCount = 3;
								this.stackable = true;
								this.throwDamage = 0;
								this.shadowOffset = 2;
								this.goesInToolbar = true;
								goto IL_8C14;
							}
						}
						else
						{
							if (!(text == "HiringVoucher"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("HiringVoucher");
							this.itemType = "Tool";
							this.Categories.Add("NonUsableTool");
							this.Categories.Add("Trade");
							this.hierarchy = 0f;
							this.itemValue = 30;
							this.initCount = 1;
							this.rewardCount = 2;
							this.stackable = true;
							this.throwDamage = 0;
							this.shadowOffset = 2;
							this.notInLoadoutMachine = true;
							goto IL_8C14;
						}
					}
					else if (num <= 3824579394U)
					{
						if (num != 3777641808U)
						{
							if (num != 3824579394U)
							{
								goto IL_8C14;
							}
							if (!(text == "ItemTeleporter"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("ItemTeleporter");
							this.itemType = "Tool";
							this.Categories.Add("Technology");
							this.Categories.Add("Usable");
							this.hierarchy = 0f;
							this.itemValue = 0;
							this.initCount = 1;
							this.stackable = false;
							this.goesInToolbar = true;
							this.shadowOffset = 0;
							this.cantDrop = true;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "BaseballBat"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("BaseballBat");
							this.itemType = "WeaponMelee";
							this.weaponCode = weaponType.WeaponMelee;
							this.Categories.Add("Weapons");
							this.isWeapon = true;
							this.hierarchy = 5f;
							this.itemValue = 50;
							this.initCount = 100;
							this.rewardCount = 200;
							this.stackable = true;
							this.meleeDamage = 8;
							this.throwDamage = 0;
							this.shadowOffset = 0;
							this.hitSoundType = "Normal";
							goto IL_8C14;
						}
					}
					else if (num != 3851879866U)
					{
						if (num != 3857915237U)
						{
							goto IL_8C14;
						}
						if (!(text == "BigBomb"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("BigBomb");
						this.questItem = true;
						this.shadowOffset = 2;
						this.stackable = true;
						this.canHaveStartingOwner = false;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "ParalyzerTrap"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("ParalyzerTrap");
						this.itemType = "WeaponThrown";
						this.weaponCode = weaponType.WeaponThrown;
						this.Categories.Add("Weapons");
						this.Categories.Add("NonViolent");
						this.isWeapon = true;
						this.hierarchy = 35f;
						this.itemValue = 20;
						this.initCount = 3;
						this.rewardCount = 5;
						this.stackable = true;
						this.throwDamage = 0;
						this.throwDistance = 4;
						this.touchDamage = 0;
						this.noSoundOnAgentHit = true;
						this.specialDamage = true;
						this.statusEffect = "Paralyzed";
						this.dontAutomaticallySelect = true;
						this.shadowOffset = 1;
						goto IL_8C14;
					}
				}
				else if (num <= 3939699458U)
				{
					if (num <= 3871876529U)
					{
						if (num != 3863828683U)
						{
							if (num != 3871876529U)
							{
								goto IL_8C14;
							}
							if (!(text == "HackerGlasses"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("HackerGlasses");
							this.itemType = "Wearable";
							this.isArmorHead = true;
							this.permanentHeadPiece = true;
							this.behindHair = true;
							this.cantShowHair = false;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "WerewolfLunge"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("WerewolfLunge");
							goto IL_8C14;
						}
					}
					else if (num != 3899362068U)
					{
						if (num != 3939699458U)
						{
							goto IL_8C14;
						}
						if (!(text == "RateOfFireMod"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("RateOfFireMod");
						this.itemType = "Combine";
						this.Categories.Add("Weapons");
						this.Categories.Add("GunAccessory");
						this.Categories.Add("Guns");
						this.hierarchy = 0f;
						this.itemValue = 50;
						this.stackable = true;
						this.throwDamage = 0;
						this.shadowOffset = 1;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "Wrench"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Wrench");
						this.itemType = "WeaponMelee";
						this.weaponCode = weaponType.WeaponMelee;
						this.Categories.Add("Supplies");
						this.Categories.Add("Weapons");
						this.isWeapon = true;
						this.hierarchy = 13f;
						this.hierarchy2 = 2f;
						this.itemValue = 40;
						this.initCount = 100;
						this.rewardCount = 200;
						this.stackable = true;
						this.meleeDamage = 8;
						this.throwDamage = 0;
						this.shadowOffset = 1;
						this.hitSoundType = "Normal";
						goto IL_8C14;
					}
				}
				else if (num <= 3958428252U)
				{
					if (num != 3956415794U)
					{
						if (num != 3958428252U)
						{
							goto IL_8C14;
						}
						if (!(text == "CircuitBoard"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("CircuitBoard");
						this.questItem = true;
						this.shadowOffset = 0;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "FireExtinguisher"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("FireExtinguisher");
						this.itemType = "WeaponProjectile";
						this.weaponCode = weaponType.WeaponProjectile;
						this.Categories.Add("Weapons");
						this.Categories.Add("NonViolent");
						this.Categories.Add("NonStandardWeapons2");
						this.Categories.Add("NPCsCantPickUp");
						this.isWeapon = true;
						this.rapidFire = true;
						this.shortRangeProjectile = true;
						this.longerRapidFire = true;
						this.hierarchy = 26f;
						this.itemValue = 50;
						this.initCount = 80;
						this.initCountAI = 80;
						this.stackable = true;
						this.throwDamage = 0;
						this.dontAutomaticallySelect = true;
						this.dontSelectNPC = true;
						this.shadowOffset = 2;
						this.gunKnockback = 5;
						this.doesNoDamage = true;
						goto IL_8C14;
					}
				}
				else if (num != 3985696913U)
				{
					if (num != 4015435100U)
					{
						goto IL_8C14;
					}
					if (!(text == "DeliveryApp"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("DeliveryApp");
					this.itemType = "Tool";
					this.Categories.Add("Technology");
					this.Categories.Add("Usable");
					this.hierarchy = 0f;
					this.itemValue = 0;
					this.initCount = 1;
					this.stackable = false;
					this.throwDamage = 0;
					this.shadowOffset = 0;
					this.goesInToolbar = true;
					this.cantDrop = true;
					this.characterExclusive = true;
					goto IL_8C14;
				}
				else
				{
					if (!(text == "Charge"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("Charge");
					goto IL_8C14;
				}
			}
			else if (num <= 4106657569U)
			{
				if (num <= 4056824405U)
				{
					if (num != 4020828622U)
					{
						if (num != 4038978055U)
						{
							if (num != 4056824405U)
							{
								goto IL_8C14;
							}
							if (!(text == "SlaveHelmet"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("SlaveHelmet");
							this.itemType = "Wearable";
							this.Categories.Add("Weapons");
							this.Categories.Add("Supplies");
							this.isArmorHead = true;
							this.behindHair = false;
							this.cantShowHair = false;
							this.hierarchy = 0f;
							this.itemValue = 0;
							this.initCount = 100;
							this.stackable = false;
							this.throwDamage = 0;
							this.dontAutomaticallySelect = true;
							this.shadowOffset = 8;
							goto IL_8C14;
						}
						else
						{
							if (!(text == "ZombieReanimator"))
							{
								goto IL_8C14;
							}
							this.LoadItemSprite("NoImage");
							this.itemType = "Tool";
							this.Categories.Add("Weird");
							this.hierarchy = 0f;
							this.itemValue = 5;
							this.stackable = false;
							this.throwDamage = 0;
							goto IL_8C14;
						}
					}
					else
					{
						if (!(text == "DoctorHeadLamp"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("DoctorHeadLamp");
						this.itemType = "Wearable";
						this.isArmorHead = true;
						this.permanentHeadPiece = true;
						this.behindHair = false;
						this.cantShowHair = false;
						goto IL_8C14;
					}
				}
				else if (num <= 4072388139U)
				{
					if (num != 4061797906U)
					{
						if (num != 4072388139U)
						{
							goto IL_8C14;
						}
						if (!(text == "TranquilizerGun"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("TranquilizerGun");
						this.itemType = "WeaponProjectile";
						this.weaponCode = weaponType.WeaponProjectile;
						this.Categories.Add("Weapons");
						this.Categories.Add("NonViolent");
						this.Categories.Add("NonStandardWeapons2");
						this.Categories.Add("NPCsCantPickUp");
						this.isWeapon = true;
						this.hierarchy = 19.5f;
						this.itemValue = 120;
						this.initCount = 8;
						this.initCountAI = 8;
						this.stackable = true;
						this.throwDamage = 0;
						this.dontAutomaticallySelect = true;
						this.thiefCantSteal = true;
						this.shadowOffset = 2;
						this.doesNoDamage = true;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "SixLeafClover"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("SixLeafClover");
						this.itemType = "Tool";
						this.Categories.Add("Passive");
						this.hierarchy = 0f;
						this.itemValue = 200;
						this.initCount = 1;
						this.rewardCount = 1;
						this.stackable = false;
						this.throwDamage = 0;
						this.shadowOffset = 0;
						this.notInLoadoutMachine = true;
						goto IL_8C14;
					}
				}
				else if (num != 4093727948U)
				{
					if (num != 4106657569U)
					{
						goto IL_8C14;
					}
					if (!(text == "TripMine"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("NoImage");
					this.itemType = "WeaponThrown";
					this.weaponCode = weaponType.WeaponThrown;
					this.Categories.Add("Weapons");
					this.isWeapon = true;
					this.hierarchy = 34f;
					this.itemValue = 50;
					this.initCount = 1;
					this.rewardCount = 3;
					this.stackable = true;
					this.throwDamage = 0;
					this.dontAutomaticallySelect = true;
					this.shadowOffset = 5;
					this.throwDistance = 4;
					goto IL_8C14;
				}
				else
				{
					if (!(text == "FireHelmet"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("FireHelmet");
					this.itemType = "Wearable";
					this.isArmorHead = true;
					this.permanentHeadPiece = true;
					this.behindHair = false;
					this.cantShowHair = true;
					goto IL_8C14;
				}
			}
			else if (num <= 4211117059U)
			{
				if (num <= 4171928941U)
				{
					if (num != 4160798276U)
					{
						if (num != 4171928941U)
						{
							goto IL_8C14;
						}
						if (!(text == "GhostBlaster"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("GhostBlaster");
						this.itemType = "WeaponProjectile";
						this.weaponCode = weaponType.WeaponProjectile;
						this.Categories.Add("Weapons");
						this.Categories.Add("NonStandardWeapons");
						this.Categories.Add("NPCsCantPickUp");
						this.isWeapon = true;
						this.rapidFire = true;
						this.hierarchy = 27f;
						this.itemValue = 120;
						this.initCount = 250;
						this.initCountAI = 250;
						this.stackable = true;
						this.throwDamage = 0;
						this.dontAutomaticallySelect = true;
						this.shadowOffset = 2;
						this.doesNoDamage = true;
						goto IL_8C14;
					}
					else
					{
						if (!(text == "Evidence"))
						{
							goto IL_8C14;
						}
						this.LoadItemSprite("Evidence");
						this.questItem = true;
						this.shadowOffset = 2;
						goto IL_8C14;
					}
				}
				else if (num != 4201059059U)
				{
					if (num != 4211117059U)
					{
						goto IL_8C14;
					}
					if (!(text == "SlaveHelmetRemote"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("RemoteControl");
					this.itemType = "Tool";
					this.Categories.Add("Technology");
					this.Categories.Add("Usable");
					this.hierarchy = 0f;
					this.itemValue = 0;
					this.stackable = false;
					this.throwDamage = 0;
					this.shadowOffset = 1;
					this.goesInToolbar = true;
					this.stackable = true;
					this.hasCharges = true;
					this.cantDropSpecificCharacter = "Slavemaster";
					this.characterExclusiveSpecificCharacter = "Slavemaster";
					this.notInLoadoutMachine = true;
					goto IL_8C14;
				}
				else
				{
					if (!(text == "BalletShoes"))
					{
						goto IL_8C14;
					}
					goto IL_3294;
				}
			}
			else if (num <= 4247431801U)
			{
				if (num != 4245105032U)
				{
					if (num != 4247431801U)
					{
						goto IL_8C14;
					}
					if (!(text == "GrenadeDizzy"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("GrenadeDizzy");
					this.itemType = "WeaponThrown";
					this.weaponCode = weaponType.WeaponThrown;
					this.Categories.Add("Weapons");
					this.Categories.Add("NonViolent");
					this.isWeapon = true;
					this.hierarchy = 32.3f;
					this.itemValue = 15;
					this.initCount = 5;
					this.rewardCount = 6;
					this.stackable = true;
					this.incendiaryDamage = true;
					this.throwDamage = 0;
					this.throwDistance = 6;
					this.dontAutomaticallySelect = true;
					this.shadowOffset = 2;
					goto IL_8C14;
				}
				else
				{
					if (!(text == "WerewolfTransform"))
					{
						goto IL_8C14;
					}
					this.LoadItemSprite("WerewolfTransform");
					this.lowCountThreshold = 100;
					this.initCount = 0;
					this.stackable = true;
					goto IL_8C14;
				}
			}
			else if (num != 4261922234U)
			{
				if (num != 4274689386U)
				{
					goto IL_8C14;
				}
				if (!(text == "Cologne"))
				{
					goto IL_8C14;
				}
			}
			else
			{
				if (!(text == "MemoryEraser"))
				{
					goto IL_8C14;
				}
				this.LoadItemSprite("MemoryEraser");
				this.itemType = "Tool";
				this.Categories.Add("Technology");
				this.Categories.Add("Usable");
				this.Categories.Add("Social");
				this.hierarchy = 0f;
				this.itemValue = 40;
				this.initCount = 1;
				this.rewardCount = 1;
				this.stackable = true;
				this.throwDamage = 0;
				this.shadowOffset = 0;
				this.goesInToolbar = true;
				goto IL_8C14;
			}
			this.LoadItemSprite("Cologne");
			this.itemType = "Consumable";
			this.Categories.Add("Drugs");
			this.Categories.Add("Social");
			this.hierarchy = 0f;
			this.itemValue = 100;
			this.initCount = 1;
			this.rewardCount = 1;
			this.stackable = true;
			this.throwDamage = 0;
			this.statusEffect = "NiceSmelling";
			this.goesInToolbar = true;
			goto IL_8C14;
			IL_3294:
			this.LoadItemSprite("NoImage");
			this.itemType = "Wearable";
			this.Categories.Add("Weapons");
			this.isArmor = true;
			this.hierarchy = 5f;
			this.itemValue = 5;
			this.stackable = false;
			this.throwDamage = 0;
			this.speedMod = 1;
			if (!this.contents.Contains("SpeedPlus1"))
			{
				this.contents.Add("SpeedPlus1");
			}
		}
		IL_8C14:
		if (this.weaponCode == weaponType.WeaponProjectile)
		{
			if (this.gc.challenges.Contains("InfiniteAmmoNormalWeapons") && !this.Categories.Contains("NonStandardWeapons") && !this.Categories.Contains("NonStandardWeapons2"))
			{
				this.itemValue = (int)((float)this.itemValue * 0.5f);
			}
			else if (this.gc.challenges.Contains("InfiniteAmmo") && this.invItemName != "WaterPistol")
			{
				this.itemValue = (int)((float)this.itemValue * 0.5f);
			}
		}
		if (this.hierarchy2 == 0f)
		{
			this.hierarchy2 = this.hierarchy;
		}
		if (this.maxAmmo == 0)
		{
			this.maxAmmo = this.initCount;
		}
		if (this.rewardCount == 0)
		{
			this.rewardCount = this.initCount;
		}
		if (this.lowCountThreshold == 0)
		{
			if (this.itemType == "WeaponProjectile" || this.invItemName == "WaterPistol")
			{
				this.lowCountThreshold = this.maxAmmo / 4;
				if (this.lowCountThreshold < 3)
				{
					this.lowCountThreshold = 3;
				}
			}
			if (this.itemType == "WeaponMelee")
			{
				this.lowCountThreshold = 25;
			}
			if (this.itemType == "WeaponThrown")
			{
				this.lowCountThreshold = 5;
			}
			if (this.isArmor || this.isArmorHead)
			{
				this.lowCountThreshold = 25;
			}
		}
	}

	public void OperateItem()
	{
		try
		{
			if (this.agent != null)
			{
				if (this.agent.mainGUI.invInterface.thrownItem == this)
				{
					this.agent.mainGUI.invInterface.HideThrownItem();
				}
				if (this.agent.isHoisting)
				{
					return;
				}
				this.database = this.agent.GetComponent<InvDatabase>();
			}
		}
		catch
		{
			Debug.LogError("Operate Item Error 1");
		}
		if (this.isWeapon)
		{
			try
			{
				if (!this.equipped)
				{
					this.database.EquipWeapon(this);
				}
				else
				{
					this.database.UnequipWeapon();
				}
				goto IL_02DC;
			}
			catch
			{
				string text = "Operate Item Error 2: ";
				Agent agent = this.agent;
				string text2 = ((agent != null) ? agent.ToString() : null);
				string text3 = " - ";
				InvDatabase invDatabase = this.database;
				Debug.LogError(text + text2 + text3 + ((invDatabase != null) ? invDatabase.ToString() : null));
				goto IL_02DC;
			}
		}
		if (this.isArmor)
		{
			try
			{
				if (!this.equipped)
				{
					this.database.EquipArmor(this);
				}
				else
				{
					this.database.UnequipArmor();
				}
				goto IL_02DC;
			}
			catch
			{
				string text4 = "Operate Item Error 3: ";
				Agent agent2 = this.agent;
				string text5 = ((agent2 != null) ? agent2.ToString() : null);
				string text6 = " - ";
				InvDatabase invDatabase2 = this.database;
				Debug.LogError(text4 + text5 + text6 + ((invDatabase2 != null) ? invDatabase2.ToString() : null));
				goto IL_02DC;
			}
		}
		if (this.isArmorHead)
		{
			try
			{
				if (!this.equipped)
				{
					this.database.EquipArmorHead(this);
				}
				else
				{
					this.database.UnequipArmorHead();
				}
				goto IL_02DC;
			}
			catch
			{
				string text7 = "Operate Item Error 4: ";
				Agent agent3 = this.agent;
				string text8 = ((agent3 != null) ? agent3.ToString() : null);
				string text9 = " - ";
				InvDatabase invDatabase3 = this.database;
				Debug.LogError(text7 + text8 + text9 + ((invDatabase3 != null) ? invDatabase3.ToString() : null));
				goto IL_02DC;
			}
		}
		if (this.itemType == "Consumable" || this.itemType == "Tool" || this.itemType == "Food")
		{
			try
			{
				this.UseItem();
				goto IL_02DC;
			}
			catch
			{
				string text10 = "Operate Item Error 5: ";
				Agent agent4 = this.agent;
				string text11 = ((agent4 != null) ? agent4.ToString() : null);
				string text12 = " - ";
				InvDatabase invDatabase4 = this.database;
				Debug.LogError(text10 + text11 + text12 + ((invDatabase4 != null) ? invDatabase4.ToString() : null));
				goto IL_02DC;
			}
		}
		if (this.itemType == "Combine")
		{
			try
			{
				if (this.agent.controllerType == "Keyboard")
				{
					this.invInterface.ShowTarget(this);
				}
				else
				{
					if (!this.agent.mainGUI.openedInventory)
					{
						this.agent.mainGUI.ShowInventory();
					}
					this.invInterface.CombineItem(this, this.slotNum);
				}
			}
			catch
			{
				string text13 = "Operate Item Error 6: ";
				Agent agent5 = this.agent;
				string text14 = ((agent5 != null) ? agent5.ToString() : null);
				string text15 = " - ";
				InvDatabase invDatabase5 = this.database;
				Debug.LogError(text13 + text14 + text15 + ((invDatabase5 != null) ? invDatabase5.ToString() : null));
			}
		}
		IL_02DC:
		try
		{
			this.gc = GameController.gameController;
			this.gc.StartCoroutine(this.TooltipCheck(this.agent));
		}
		catch
		{
			string[] array = new string[6];
			array[0] = "Operate Item Error 7: ";
			int num = 1;
			GameController gameController = this.gc;
			array[num] = ((gameController != null) ? gameController.ToString() : null);
			array[2] = " - ";
			int num2 = 3;
			Agent agent6 = this.agent;
			array[num2] = ((agent6 != null) ? agent6.ToString() : null);
			array[4] = " - ";
			int num3 = 5;
			InvDatabase invDatabase6 = this.database;
			array[num3] = ((invDatabase6 != null) ? invDatabase6.ToString() : null);
			Debug.LogError(string.Concat(array));
		}
	}

	private IEnumerator TooltipCheck(Agent agent)
	{
		yield return null;
		if (agent != null && agent.isPlayer != 0 && agent.localPlayer)
		{
			bool flag = false;
			if (agent.mainGUI.showingInterface)
			{
				flag = true;
			}
			agent.mainGUI.invInterface.HideTooltip();
			if (flag)
			{
				agent.mainGUI.CheckMouseOver();
			}
			else
			{
				agent.mainGUI.showingInterface = true;
				agent.mainGUI.CheckMouseOver();
				agent.mainGUI.showingInterface = false;
			}
		}
		yield break;
	}

	public void addStatusEffect(Agent affectedAgent, Agent damagerAgent)
	{
		affectedAgent.statusEffects.AddStatusEffect(this.statusEffect, damagerAgent);
	}

	public void addStatusEffectFromContents(Agent affectedAgent)
	{
		this.addStatusEffectFromContents(affectedAgent, null);
	}

	public void addStatusEffectFromContents(Agent affectedAgent, Agent damagerAgent)
	{
		foreach (string text in this.contents)
		{
			affectedAgent.statusEffects.AddStatusEffectSpecial(text, damagerAgent, damagerAgent, false);
		}
	}

	public void UseItem()
	{
		this.itemFunctions.UseItem(this, this.agent);
		try
		{
			this.gc = GameController.gameController;
			this.gc.StartCoroutine(this.TooltipCheck(this.agent));
		}
		catch
		{
		}
	}

	public void ShowPickingUpText(Agent myAgent)
	{
		string text = this.invItemRealName;
		string text2 = myAgent.mainGUI.invInterface.AddSyringeText(this, true);
		text += text2;
		string text3 = "";
		if ((this.invItemCount > 1 || this.itemType == "WeaponProjectile" || this.itemType == "WeaponMelee" || this.invItemName == "Money") && this.rechargeAmount == 0)
		{
			text3 = this.invItemCount.ToString();
			text = text + " (" + text3 + ")";
		}
		if (this.invItemName == "Syringe")
		{
			myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.contents[0], this.invItemName, "ItemPickUpSyringe", text3);
			return;
		}
		if (this.invItemName == "Cocktail")
		{
			if (text2.Contains("?"))
			{
				myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.contents[0], this.invItemName, "ItemPickUpCocktailUnidentified", text3);
				return;
			}
			myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.contents[0], this.invItemName, "ItemPickUpCocktailIdentified", text3);
			return;
		}
		else
		{
			if ((this.invItemName == "Key" || this.invItemName == "KeyCard" || this.invItemName == "SafeCombination") && this.invItemCount == 1 && this.contents.Count > 0)
			{
				myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.contents[0], this.invItemName, "ItemPickUpKey", text3);
				return;
			}
			myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.invItemName, "", "ItemPickUp", text3);
			return;
		}
	}

	public bool TargetObject(PlayfieldObject otherObject, string combineType)
	{
		return this.itemFunctions.TargetObject(this, this.agent, otherObject, combineType);
	}

	public bool CombineItems(InvItem otherItem, int slotNum, string combineType, Agent myAgent)
	{
		return this.itemFunctions.CombineItems(this, myAgent, otherItem, slotNum, combineType);
	}

	public bool CanSteal(Agent myAgent)
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		if (!myAgent.possessing)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				try
				{
					if (agent.startingChunk == this.startingChunk && agent.ownerID == this.ownerID && myAgent.relationships.GetRelationship(agent).initialRelTypeCode == relStatus.Aligned)
					{
						return false;
					}
				}
				catch
				{
				}
			}
		}
		return true;
	}

	public bool CantDrop(string agentName)
	{
		return this.cantDrop || (this.cantDropSpecificCharacter == agentName || (agentName == "Custom" && this.startingItem && this.cantDropSpecificCharacter != "" && this.cantDropSpecificCharacter != null)) || (agentName == "MechPilot" && this.invItemName == "OilContainer");
	}

	public bool CantDrop(Agent myAgent)
	{
		int num = 0;
		using (List<InvItem>.Enumerator enumerator = myAgent.inventory.InvItemList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.invItemName == this.invItemName)
				{
					num++;
				}
			}
		}
		if (num > 1)
		{
			return false;
		}
		if (this.cantDrop)
		{
			return true;
		}
		if (myAgent != null)
		{
			if ((this.cantDropSpecificCharacter == myAgent.agentName || (myAgent.agentName == "Custom" && this.startingItem && this.cantDropSpecificCharacter != "" && this.cantDropSpecificCharacter != null)) && !myAgent.possessing)
			{
				return true;
			}
			if (myAgent.isPlayer == 0 && this.cantDropNPC)
			{
				return true;
			}
		}
		return myAgent.statusEffects.hasSpecialAbility("MechTransform") && this.invItemName == "OilContainer";
	}

	public bool CharacterExclusiveSpecificCharacter(string agentName)
	{
		return this.characterExclusive || (this.characterExclusiveSpecificCharacter == agentName || (agentName == "Custom" && this.startingItem && this.startingItem && this.characterExclusiveSpecificCharacter != "" && this.characterExclusiveSpecificCharacter != null));
	}

	public bool CharacterExclusiveSpecificCharacter(Agent myAgent)
	{
		return this.characterExclusive || (myAgent != null && (this.characterExclusiveSpecificCharacter == myAgent.agentName || (myAgent.agentName == "Custom" && this.startingItem && this.characterExclusiveSpecificCharacter != "" && this.characterExclusiveSpecificCharacter != null)) && !myAgent.possessing);
	}

	public bool StealFromInnocent(Agent agentGettingPoints)
	{
		if (this.agent.statusEffects.hasTrait("TheLaw"))
		{
			this.gc = GameController.gameController;
			this.gr = this.gc.gameResources;
			bool flag = false;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.startingChunk == this.startingChunk && this.startingChunk != 0 && agent.ownerID == this.ownerID && this.ownerID != 0)
				{
					flag = true;
					if (agent.statusEffects.IsInnocent(agentGettingPoints))
					{
						return true;
					}
				}
			}
			return !flag;
		}
		return false;
	}

	public bool IsRealWeapon(Agent myAgent)
	{
		return (this.Categories.Contains("Weapons") && !this.Categories.Contains("GunAccessory") && !this.Categories.Contains("NotRealWeapons") && this.itemType != "Wearable" && !this.CantDrop(myAgent)) || this.itemType == "WeaponThrown" || (this.incendiaryDamage && !this.Categories.Contains("NonViolent"));
	}

	public bool CanSplitStack()
	{
		return this.stackable && !this.hasCharges && this.invItemCount > 1 && this.weaponCode != weaponType.WeaponMelee && this.weaponCode != weaponType.WeaponProjectile && !this.isArmor && (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode);
	}
}
