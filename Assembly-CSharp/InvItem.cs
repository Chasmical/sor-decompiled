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
		this.invItemRealName = string.Empty;
		this.invItemDescription = string.Empty;
		this.spriteName = string.Empty;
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
		this.itemType = string.Empty;
		this.weaponCode = weaponType.None;
		this.specificChunk = 0;
		this.specificSector = 0;
		this.healthChange = 0;
		this.statusEffect = string.Empty;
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
		this.cantDropSpecificCharacter = string.Empty;
		this.characterExclusive = false;
		this.characterExclusiveSpecificCharacter = string.Empty;
		this.hitSoundType = string.Empty;
		this.armorDepletionType = string.Empty;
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
		this.colliderSize = string.Empty;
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
		switch (text)
		{
		case "Money":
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
			break;
		case "Nugget":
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
			break;
		case "Giblet":
			this.LoadItemSprite("Giblet1");
			this.itemType = "NonItem";
			this.throwDamage = 0;
			break;
		case "Wreckage":
			this.LoadItemSprite("Wreckage1");
			this.itemType = "NonItem";
			this.throwDamage = 0;
			break;
		case "TwitchMystery":
			this.LoadItemSprite("TwitchMystery");
			break;
		case "FactoryObject":
			this.LoadItemSprite(this.gc.Choose<string>("Giblet1", "Giblet2", new string[] { "Giblet3", "Giblet4", "Giblet5" }));
			this.itemType = "NonItem";
			this.noShadow = true;
			this.canCatchFire = true;
			this.throwDamage = 0;
			break;
		case "BaconCheeseburger":
			this.LoadItemSprite("BaconCheeseburger");
			this.itemType = "Food";
			this.Categories.Add("Food");
			this.hierarchy = 0f;
			this.itemValue = 25;
			this.stackable = true;
			this.throwDamage = 0;
			this.healthChange = 20;
			this.shadowOffset = 1;
			break;
		case "Banana":
			this.LoadItemSprite("Banana");
			this.itemType = "Food";
			this.Categories.Add("Food");
			this.hierarchy = 0f;
			this.itemValue = 15;
			this.stackable = true;
			this.throwDamage = 0;
			this.healthChange = 10;
			this.shadowOffset = 1;
			break;
		case "Beer":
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
			break;
		case "BloodBag":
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
			break;
		case "Fud":
			this.LoadItemSprite("Fud");
			this.itemType = "Food";
			this.Categories.Add("Food");
			this.hierarchy = 0f;
			this.itemValue = 7;
			this.stackable = true;
			this.throwDamage = 0;
			this.healthChange = 5;
			this.shadowOffset = -1;
			break;
		case "HotFud":
			this.LoadItemSprite("HotFud");
			this.itemType = "Food";
			this.Categories.Add("Food");
			this.hierarchy = 0f;
			this.itemValue = 15;
			this.stackable = true;
			this.throwDamage = 0;
			this.healthChange = 15;
			this.shadowOffset = -1;
			break;
		case "FirstAidKit":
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
			break;
		case "HamSandwich":
			this.LoadItemSprite("HamSandwich");
			this.itemType = "Food";
			this.Categories.Add("Food");
			this.hierarchy = 0f;
			this.itemValue = 15;
			this.stackable = true;
			this.throwDamage = 0;
			this.healthChange = 10;
			this.shadowOffset = 3;
			break;
		case "Whiskey":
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
			break;
		case "Cigarettes":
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
			break;
		case "Cocaine":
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
			break;
		case "Cocktail":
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
			if (!notNew)
			{
				try
				{
					this.contents.Add(this.rnd.RandomSelect("CocktailContents", "StatusEffects"));
				}
				catch
				{
					string text2 = this.gc.Choose<string>("RegenerateHealth", "Fast", new string[] { "Strength", "Invincible", "Invisible", "Giant", "Resurrection", "AlwaysCrit", "Accurate" });
					this.contents.Add(text2);
				}
			}
			break;
		case "Cologne":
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
			break;
		case "CritterUpper":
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
			break;
		case "CyanidePill":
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
			break;
		case "Antidote":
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
			break;
		case "ElectroPill":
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
			break;
		case "Flask":
			this.LoadItemSprite("Flask");
			this.itemType = "Consumable";
			this.Categories.Add("Technology");
			this.hierarchy = 0f;
			this.itemValue = 5;
			this.stackable = false;
			this.specialDamage = true;
			this.throwDamage = 0;
			this.shadowOffset = 2;
			break;
		case "Giantizer":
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
			break;
		case "KillerThrower":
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
			break;
		case "RagePoison":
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
			break;
		case "ResurrectionShampoo":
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
			break;
		case "Shrinker":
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
			break;
		case "Steroids":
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
			break;
		case "Syringe":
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
					string text3 = this.gc.Choose<string>("Poisoned", "RegenerateHealth", new string[] { "Slow", "Fast", "Strength", "Weak", "Acid", "Invincible", "Invisible", "Confused" });
					this.contents.Add(text3);
				}
				foreach (SyringeReference syringeReference in this.gc.syringeReferences)
				{
					if (syringeReference.myEffect == this.contents[0])
					{
						this.LoadItemSprite("Syringe" + syringeReference.myColor);
					}
				}
			}
			else
			{
				foreach (SyringeReference syringeReference2 in this.gc.syringeReferences)
				{
					if (syringeReference2.myEffect == this.contents[0])
					{
						this.LoadItemSprite("Syringe" + syringeReference2.myColor);
					}
				}
			}
			break;
		case "BalletShoes":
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
			break;
		case "BraceletStrength":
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
			}
			break;
		case "BulletproofVest":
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
			}
			break;
		case "CodPiece":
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
			}
			break;
		case "Condom":
			this.LoadItemSprite("NoImage");
			this.itemType = "Wearable";
			this.Categories.Add("Sex");
			this.isArmor = true;
			this.hierarchy = 3f;
			this.itemValue = 5;
			this.stackable = false;
			this.throwDamage = 0;
			this.armorDepletionType = "Everything";
			break;
		case "CopHat":
			this.LoadItemSprite("CopHat");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = true;
			break;
		case "Cop2Hat":
			this.LoadItemSprite("Cop2Hat");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = true;
			break;
		case "DoctorHeadLamp":
			this.LoadItemSprite("DoctorHeadLamp");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = false;
			break;
		case "Fedora":
			this.LoadItemSprite("Fedora");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = true;
			break;
		case "FireHelmet":
			this.LoadItemSprite("FireHelmet");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = true;
			break;
		case "FireproofSuit":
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
			}
			break;
		case "GasMask":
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
			break;
		case "HackerGlasses":
			this.LoadItemSprite("HackerGlasses");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = true;
			this.cantShowHair = false;
			break;
		case "HardHat":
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
			}
			break;
		case "HatBlue":
			this.LoadItemSprite("HatBlue");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = true;
			break;
		case "HatRed":
			this.LoadItemSprite("HatRed");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = true;
			break;
		case "Headphones":
			this.LoadItemSprite("Headphones");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = false;
			break;
		case "LaserBlazer":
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
			}
			break;
		case "MayorBadge":
			this.LoadItemSprite("MayorBadge");
			this.itemType = "Wearable";
			this.isArmor = true;
			this.hierarchy = 1f;
			this.itemValue = 0;
			this.stackable = false;
			this.throwDamage = 0;
			this.noCountText = true;
			this.shadowOffset = 2;
			break;
		case "MayorHat":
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
			break;
		case "MoodRing":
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
			break;
		case "SlaveHelmet":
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
			break;
		case "SoldierHelmet":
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
			}
			break;
		case "Sunglasses":
			this.LoadItemSprite("Sunglasses");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = true;
			this.cantShowHair = false;
			break;
		case "ThiefHat":
			this.LoadItemSprite("ThiefHat");
			this.itemType = "Wearable";
			this.isArmorHead = true;
			this.permanentHeadPiece = true;
			this.behindHair = false;
			this.cantShowHair = true;
			break;
		case "Bite":
			this.LoadItemSprite("Bite");
			break;
		case "Cannibalize":
			this.LoadItemSprite("Cannibalize");
			break;
		case "Charge":
			this.LoadItemSprite("Charge");
			break;
		case "Depossessor":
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
			break;
		case "Enslave":
			this.LoadItemSprite("Enslave");
			break;
		case "InvisibleLimitedItem":
			this.LoadItemSprite("InvisibleLimitedItem");
			this.lowCountThreshold = 100;
			this.initCount = 0;
			this.stackable = true;
			break;
		case "Joke":
			this.LoadItemSprite("Joke");
			this.lowCountThreshold = 100;
			this.initCount = 0;
			this.stackable = true;
			break;
		case "Lunge":
			this.LoadItemSprite("Lunge");
			break;
		case "MechTransform":
			this.LoadItemSprite("MechTransform");
			this.lowCountThreshold = 100;
			this.initCount = 0;
			this.stackable = true;
			break;
		case "MechTransformItem":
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
			break;
		case "MindControl":
			this.LoadItemSprite("MindControl");
			this.lowCountThreshold = 100;
			this.initCount = 0;
			this.stackable = true;
			break;
		case "Possess":
			this.LoadItemSprite("Possess");
			this.lowCountThreshold = 100;
			this.initCount = 0;
			this.stackable = true;
			break;
		case "PowerSap":
			this.LoadItemSprite("PowerSap");
			this.lowCountThreshold = 100;
			this.initCount = 0;
			this.stackable = true;
			break;
		case "ProtectiveShell":
			this.LoadItemSprite("ProtectiveShell");
			this.initCount = 50;
			this.lowCountThreshold = 15;
			this.stackable = true;
			break;
		case "Stomp":
			this.LoadItemSprite("Stomp");
			break;
		case "Toss":
			this.LoadItemSprite("Toss");
			break;
		case "TossItem":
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
			break;
		case "TutorialAbility":
			this.LoadItemSprite("TutorialAbility");
			break;
		case "WerewolfTransform":
			this.LoadItemSprite("WerewolfTransform");
			this.lowCountThreshold = 100;
			this.initCount = 0;
			this.stackable = true;
			break;
		case "WerewolfLunge":
			this.LoadItemSprite("WerewolfLunge");
			break;
		case "ZombieSpit":
			this.LoadItemSprite("ZombieSpit");
			break;
		case "Blueprints":
			this.LoadItemSprite("Blueprints");
			this.questItem = true;
			this.shadowOffset = 1;
			break;
		case "Briefcase":
			this.LoadItemSprite("Briefcase");
			this.questItem = true;
			this.shadowOffset = 1;
			break;
		case "CircuitBoard":
			this.LoadItemSprite("CircuitBoard");
			this.questItem = true;
			this.shadowOffset = 0;
			break;
		case "Evidence":
			this.LoadItemSprite("Evidence");
			this.questItem = true;
			this.shadowOffset = 2;
			break;
		case "HardDrive":
			this.LoadItemSprite("HardDrive");
			this.questItem = true;
			this.shadowOffset = 1;
			break;
		case "IncriminatingPhoto":
			this.LoadItemSprite("IncriminatingPhoto");
			this.questItem = true;
			this.shadowOffset = 1;
			break;
		case "MacguffinMuffin":
			this.LoadItemSprite("MacguffinMuffin");
			this.questItem = true;
			this.shadowOffset = 0;
			break;
		case "SignedBaseball":
			this.LoadItemSprite("SignedBaseball");
			this.questItem = true;
			this.shadowOffset = 1;
			break;
		case "Tooth":
			this.LoadItemSprite("Tooth");
			this.questItem = true;
			this.shadowOffset = 1;
			break;
		case "Will":
			this.LoadItemSprite("Will");
			this.questItem = true;
			this.shadowOffset = 0;
			break;
		case "BigBomb":
			this.LoadItemSprite("BigBomb");
			this.questItem = true;
			this.shadowOffset = 2;
			this.stackable = true;
			this.canHaveStartingOwner = false;
			break;
		case "MayorEvidence":
			this.LoadItemSprite("MayorEvidence");
			this.questItem = true;
			this.shadowOffset = 0;
			break;
		case "CourierPackage":
			this.LoadItemSprite("CourierPackage");
			this.questItem = true;
			this.shadowOffset = 0;
			break;
		case "CourierPackageBroken":
			this.LoadItemSprite("CourierPackageBroken");
			this.questItem = true;
			this.shadowOffset = 0;
			break;
		case "Note":
			this.LoadItemSprite("Note");
			this.itemType = "Readable";
			this.hierarchy = 0f;
			this.itemValue = 5;
			this.stackable = false;
			this.throwDamage = 0;
			this.shadowOffset = 2;
			break;
		case "Newspaper":
			this.LoadItemSprite("Note");
			this.itemType = "Readable";
			this.hierarchy = 0f;
			this.itemValue = 10;
			this.stackable = false;
			this.throwDamage = 0;
			this.shadowOffset = 2;
			break;
		case "Map":
			this.LoadItemSprite("Note");
			this.itemType = "Readable";
			this.hierarchy = 0f;
			this.itemValue = 50;
			this.stackable = false;
			this.throwDamage = 0;
			this.shadowOffset = 2;
			break;
		case "Rag":
			this.LoadItemSprite("Rag");
			this.itemType = "Junk";
			this.Categories.Add("Supplies");
			this.hierarchy = 0f;
			this.itemValue = 5;
			this.stackable = true;
			this.throwDamage = 0;
			this.shadowOffset = 2;
			break;
		case "AmmoProcessor":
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
			break;
		case "AmmoStealer":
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
			break;
		case "ArmorDurabilityDoubler":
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
			break;
		case "AugmentationCanister":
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
			break;
		case "Blindenizer":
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
			break;
		case "BloodTransfusionKit":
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
			break;
		case "BodyguardTether":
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
			break;
		case "BodySwapper":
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
			break;
		case "BodyVanisher":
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
			break;
		case "BombMaker":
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
			break;
		case "BombTrigger":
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
			break;
		case "Boombox":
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
			break;
		case "BooUrn":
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
			break;
		case "CardboardBox":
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
			break;
		case "CigaretteLighter":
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
			break;
		case "Crowbar":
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
			break;
		case "CubeOfLampey":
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
			break;
		case "DeliveryApp":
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
			break;
		case "DoorDetonator":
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
			break;
		case "DrinkMixer":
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
			break;
		case "ExplosiveStimulator":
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
			break;
		case "FoodProcessor":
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
			break;
		case "FourLeafClover":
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
			break;
		case "FiveLeafClover":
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
			break;
		case "PortableSellOMatic":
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
			break;
		case "SixLeafClover":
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
			break;
		case "ForceField":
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
			break;
		case "FreeItemVoucher":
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
			break;
		case "HiringVoucher":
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
			break;
		case "Fireworks":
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
			break;
		case "FriendPhone":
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
			break;
		case "GrapplingHook":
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
			break;
		case "HackingTool":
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
			break;
		case "Haterator":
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
			break;
		case "HearingBlocker":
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
			break;
		case "HologramItem":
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
			break;
		case "Hypnotizer":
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
			break;
		case "Hypnotizer2":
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
			break;
		case "IdentifyWand":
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
			break;
		case "ItemTeleporter":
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
			break;
		case "Jackhammer":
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
			break;
		case "Key":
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
			break;
		case "SkeletonKey":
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
			break;
		case "KeyCard":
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
			break;
		case "KillProfiter":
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
			break;
		case "KillProfiterAmmo":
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
			break;
		case "KillProfiterHealth":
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
			break;
		case "Laptop":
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
			break;
		case "Lockpick":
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
			break;
		case "MagicLamp":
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
			break;
		case "Matches":
			this.LoadItemSprite("Matches");
			this.itemType = "Tool";
			this.Categories.Add("Supplies");
			this.hierarchy = 0f;
			this.itemValue = 10;
			this.initCount = 10;
			this.stackable = true;
			this.throwDamage = 0;
			break;
		case "MeleeDurabilityDoubler":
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
			break;
		case "MemoryEraser":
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
			break;
		case "MindReaderDevice":
			this.LoadItemSprite("NoImage");
			this.itemType = "Tool";
			this.Categories.Add("Technology");
			this.hierarchy = 0f;
			this.itemValue = 100;
			this.stackable = false;
			this.throwDamage = 0;
			this.goesInToolbar = true;
			break;
		case "MiniFridge":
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
			break;
		case "MonkeyBarrel":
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
			break;
		case "Necronomicon":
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
			break;
		case "PropertyDeed":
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
			break;
		case "QuickEscapeTeleporter":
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
			break;
		case "RemoteBomb":
			this.LoadItemSprite("RemoteBomb");
			this.itemType = "Tool";
			this.Categories.Add("Technology");
			this.Categories.Add("Usable");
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
			break;
		case "RemoteControl":
			this.LoadItemSprite("RemoteControl");
			this.itemType = "Tool";
			this.Categories.Add("Technology");
			this.Categories.Add("Usable");
			this.hierarchy = 0f;
			this.itemValue = 150;
			this.stackable = false;
			this.throwDamage = 0;
			this.shadowOffset = 1;
			break;
		case "Rope":
			this.LoadItemSprite("NoImage");
			this.itemType = "Tool";
			this.Categories.Add("Supplies");
			this.hierarchy = 0f;
			this.itemValue = 5;
			this.stackable = false;
			this.throwDamage = 0;
			break;
		case "SafeBuster":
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
			break;
		case "SafeCombination":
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
			break;
		case "SafeCrackingTool":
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
			break;
		case "Saw":
			this.LoadItemSprite("NoImage");
			this.itemType = "Tool";
			this.Categories.Add("Supplies");
			this.hierarchy = 0f;
			this.itemValue = 40;
			this.stackable = false;
			this.throwDamage = 0;
			break;
		case "Shovel":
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
			break;
		case "SlaveHelmetRemote":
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
			break;
		case "SlaveHelmetRemover":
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
			break;
		case "Teleporter":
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
			break;
		case "TimeBomb":
			this.LoadItemSprite("TimeBomb");
			this.itemType = "Tool";
			this.Categories.Add("Technology");
			this.Categories.Add("Usable");
			this.itemValue = 100;
			this.initCount = 1;
			this.rewardCount = 1;
			this.stackable = true;
			this.throwDamage = 0;
			this.shadowOffset = 2;
			this.incendiaryDamage = true;
			this.goesInToolbar = true;
			break;
		case "Translator":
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
			break;
		case "VisionDetector":
			this.LoadItemSprite("NoImage");
			this.itemType = "Tool";
			this.Categories.Add("Technology");
			this.hierarchy = 0f;
			this.itemValue = 5;
			this.stackable = false;
			this.throwDamage = 0;
			break;
		case "VoodooDoll":
			this.LoadItemSprite("VoodooDoll");
			this.itemType = "Tool";
			this.Categories.Add("Weird");
			this.hierarchy = 0f;
			this.itemValue = 5;
			this.stackable = true;
			this.throwDamage = 0;
			this.shadowOffset = 1;
			this.goesInToolbar = true;
			break;
		case "WalkieTalkie":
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
			break;
		case "WallBypasser":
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
			break;
		case "WarpZoner":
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
			break;
		case "WindowCutter":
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
			break;
		case "Wrench":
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
			break;
		case "ZombieReanimator":
			this.LoadItemSprite("NoImage");
			this.itemType = "Tool";
			this.Categories.Add("Weird");
			this.hierarchy = 0f;
			this.itemValue = 5;
			this.stackable = false;
			this.throwDamage = 0;
			break;
		case "AccuracyMod":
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
			break;
		case "AmmoCapacityMod":
			this.LoadItemSprite("AmmoCapacityMod");
			this.itemType = "Combine";
			this.Categories.Add("Weapons");
			this.Categories.Add("GunAccessory");
			this.Categories.Add("Guns");
			this.hierarchy = 0f;
			this.itemValue = 50;
			this.stackable = true;
			this.throwDamage = 0;
			this.shadowOffset = -1;
			break;
		case "RateOfFireMod":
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
			break;
		case "RubberBulletsMod":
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
			break;
		case "Silencer":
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
			break;
		case "BFG":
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
			break;
		case "FireExtinguisher":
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
			break;
		case "WaterCannon":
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
			break;
		case "Flamethrower":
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
			break;
		case "FreezeRay":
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
			break;
		case "GhostBlaster":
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
			break;
		case "GuidedMissileLauncher":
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
			break;
		case "LaserGun":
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
			break;
		case "LeafBlower":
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
			break;
		case "MachineGun":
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
			break;
		case "OilContainer":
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
			break;
		case "Pistol":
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
			break;
		case "ResearchGun":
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
			break;
		case "Revolver":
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
			break;
		case "RocketLauncher":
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
			break;
		case "RocketLauncherInf":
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
			break;
		case "Shotgun":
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
			break;
		case "ShrinkRay":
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
			break;
		case "SniperRifle":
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
			break;
		case "Taser":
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
			break;
		case "TranquilizerGun":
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
			break;
		case "WaterPistol":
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
			break;
		case "Axe":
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
			break;
		case "BaseballBat":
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
			break;
		case "Blowtorch":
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
			break;
		case "Chainsaw":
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
			break;
		case "ChloroformHankie":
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
			break;
		case "Duster":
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
			break;
		case "Fist":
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
			break;
		case "Handcuffs":
			this.LoadItemSprite("Handcuffs");
			break;
		case "Knife":
			this.LoadItemSprite("Knife");
			this.itemType = "WeaponMelee";
			this.weaponCode = weaponType.WeaponMelee;
			this.Categories.Add("Weapons");
			this.isWeapon = true;
			this.hierarchy = 7f;
			this.itemValue = 30;
			this.initCount = 100;
			this.rewardCount = 200;
			this.stackable = true;
			this.meleeDamage = 8;
			this.throwDamage = 0;
			this.shadowOffset = 2;
			this.hitSoundType = "Cut";
			break;
		case "KnockerMelee":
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
			break;
		case "PoliceBaton":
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
			break;
		case "PowerDrill":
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
			break;
		case "Sledgehammer":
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
			break;
		case "StealingGlove":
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
			break;
		case "Sword":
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
			break;
		case "FlamingSword":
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
			break;
		case "PlasmaSword":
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
			break;
		case "BananaPeel":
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
			break;
		case "BearTrap":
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
			break;
		case "BearTrapPark":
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
			break;
		case "DartPoison":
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
			break;
		case "Grenade":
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
			break;
		case "GrenadeEMP":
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
			break;
		case "GrenadeKnocker":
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
			break;
		case "GrenadeDizzy":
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
			break;
		case "GrenadeWarp":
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
			break;
		case "LandMine":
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
			break;
		case "MolotovCocktail":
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
			break;
		case "ParalyzerTrap":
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
			break;
		case "Rock":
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
			break;
		case "Shuriken":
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
			break;
		case "StickyMine":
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
			break;
		case "TripMine":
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
			break;
		}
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
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "Operate Item Error 2: ", this.agent, " - ", this.database }));
			}
		}
		else if (this.isArmor)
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
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "Operate Item Error 3: ", this.agent, " - ", this.database }));
			}
		}
		else if (this.isArmorHead)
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
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "Operate Item Error 4: ", this.agent, " - ", this.database }));
			}
		}
		else
		{
			if (!(this.itemType == "Consumable") && !(this.itemType == "Tool"))
			{
				if (!(this.itemType == "Food"))
				{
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
							Debug.LogError(string.Concat(new object[] { "Operate Item Error 6: ", this.agent, " - ", this.database }));
						}
						goto Block_8;
					}
					goto IL_0313;
				}
			}
			try
			{
				this.UseItem();
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "Operate Item Error 5: ", this.agent, " - ", this.database }));
			}
		}
		Block_8:
		try
		{
			IL_0313:
			this.gc = GameController.gameController;
			this.gc.StartCoroutine(this.TooltipCheck(this.agent));
		}
		catch
		{
			Debug.LogError(string.Concat(new object[] { "Operate Item Error 7: ", this.gc, " - ", this.agent, " - ", this.database }));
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
		string text3 = string.Empty;
		if ((this.invItemCount > 1 || this.itemType == "WeaponProjectile" || this.itemType == "WeaponMelee" || this.invItemName == "Money") && this.rechargeAmount == 0)
		{
			text3 = this.invItemCount.ToString();
			text = text + " (" + text3 + ")";
		}
		if (this.invItemName == "Syringe")
		{
			myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.contents[0], this.invItemName, "ItemPickUpSyringe", text3);
		}
		else if (this.invItemName == "Cocktail")
		{
			if (text2.Contains("?"))
			{
				myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.contents[0], this.invItemName, "ItemPickUpCocktailUnidentified", text3);
			}
			else
			{
				myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.contents[0], this.invItemName, "ItemPickUpCocktailIdentified", text3);
			}
		}
		else if ((this.invItemName == "Key" || this.invItemName == "KeyCard" || this.invItemName == "SafeCombination") && this.invItemCount == 1 && this.contents.Count > 0)
		{
			myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.contents[0], this.invItemName, "ItemPickUpKey", text3);
		}
		else
		{
			myAgent.gc.spawnerMain.SpawnStatusText(myAgent, "ItemPickup", this.invItemName, string.Empty, "ItemPickUp", text3);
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
		return this.cantDrop || (this.cantDropSpecificCharacter == agentName || (agentName == "Custom" && this.startingItem && this.cantDropSpecificCharacter != string.Empty && this.cantDropSpecificCharacter != null)) || (agentName == "MechPilot" && this.invItemName == "OilContainer");
	}

	public bool CantDrop(Agent myAgent)
	{
		int num = 0;
		foreach (InvItem invItem in myAgent.inventory.InvItemList)
		{
			if (invItem.invItemName == this.invItemName)
			{
				num++;
			}
		}
		return num <= 1 && (this.cantDrop || (myAgent != null && (this.cantDropSpecificCharacter == myAgent.agentName || (myAgent.agentName == "Custom" && this.startingItem && this.cantDropSpecificCharacter != string.Empty && this.cantDropSpecificCharacter != null)) && !myAgent.possessing) || (myAgent.statusEffects.hasSpecialAbility("MechTransform") && this.invItemName == "OilContainer"));
	}

	public bool CharacterExclusiveSpecificCharacter(string agentName)
	{
		return this.characterExclusive || (this.characterExclusiveSpecificCharacter == agentName || (agentName == "Custom" && this.startingItem && this.startingItem && this.characterExclusiveSpecificCharacter != string.Empty && this.characterExclusiveSpecificCharacter != null));
	}

	public bool CharacterExclusiveSpecificCharacter(Agent myAgent)
	{
		return this.characterExclusive || (myAgent != null && (this.characterExclusiveSpecificCharacter == myAgent.agentName || (myAgent.agentName == "Custom" && this.startingItem && this.characterExclusiveSpecificCharacter != string.Empty && this.characterExclusiveSpecificCharacter != null)) && !myAgent.possessing);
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
