using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SaveGame : MonoBehaviour
{
	private GameController gc;

	public bool isValidMultiplayerCheck;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public InvItem GetItem(InvItemLight myItem)
	{
		InvItem invItem = new InvItem();
		invItem.itemNetID = myItem.itemNetID;
		invItem.invItemID = myItem.invItemID;
		invItem.invItemName = myItem.invItemName;
		invItem.invItemRealName = myItem.invItemRealName;
		invItem.invItemDescription = myItem.invItemDescription;
		invItem.spriteName = myItem.spriteName;
		invItem.invItemCount = myItem.invItemCount;
		invItem.equipped = myItem.equipped;
		invItem.hierarchy = myItem.hierarchy;
		invItem.itemValue = myItem.itemValue;
		invItem.slotNum = myItem.slotNum;
		invItem.autoSortToolbarSlot = myItem.autoSortToolbarSlot;
		invItem.initCount = myItem.initCount;
		invItem.initCountAI = myItem.initCountAI;
		invItem.rewardCount = myItem.rewardCount;
		invItem.maxAmmo = myItem.maxAmmo;
		invItem.lowCountThreshold = myItem.lowCountThreshold;
		invItem.stackable = myItem.stackable;
		invItem.stackableContents = myItem.stackableContents;
		invItem.canRepeatInShop = myItem.canRepeatInShop;
		invItem.nonStackableInShop = myItem.nonStackableInShop;
		invItem.specialDamage = myItem.specialDamage;
		invItem.incendiaryDamage = myItem.incendiaryDamage;
		invItem.throwDistance = myItem.throwDistance;
		invItem.throwDamage = myItem.throwDamage;
		invItem.touchDamage = myItem.touchDamage;
		invItem.otherDamage = myItem.otherDamage;
		invItem.meleeDamage = myItem.meleeDamage;
		invItem.meleeNoHit = myItem.meleeNoHit;
		invItem.nonLethal = myItem.nonLethal;
		invItem.rapidFire = myItem.rapidFire;
		try
		{
			invItem.shortRangeProjectile = myItem.shortRangeProjectile;
		}
		catch
		{
		}
		try
		{
			invItem.longerRapidFire = myItem.longerRapidFire;
		}
		catch
		{
		}
		invItem.noRefills = myItem.noRefills;
		invItem.itemType = myItem.itemType;
		invItem.weaponCode = myItem.weaponCode;
		invItem.specificChunk = myItem.specificChunk;
		invItem.specificSector = myItem.specificSector;
		invItem.healthChange = myItem.healthChange;
		invItem.statusEffect = myItem.statusEffect;
		invItem.goesInToolbar = myItem.goesInToolbar;
		invItem.cantBeCloned = myItem.cantBeCloned;
		try
		{
			invItem.dontAutomaticallySelect = myItem.dontAutomaticallySelect;
		}
		catch
		{
		}
		invItem.thiefCantSteal = myItem.thiefCantSteal;
		invItem.dontSelectNPC = myItem.dontSelectNPC;
		invItem.isWeapon = myItem.isWeapon;
		invItem.isArmor = myItem.isArmor;
		invItem.isArmorHead = myItem.isArmorHead;
		invItem.questItem = myItem.questItem;
		invItem.permanentHeadPiece = myItem.permanentHeadPiece;
		invItem.behindHair = myItem.behindHair;
		invItem.cantShowHair = myItem.cantShowHair;
		invItem.cantShowHairAtAll = myItem.cantShowHairAtAll;
		invItem.destroyAtLevelEnd = myItem.destroyAtLevelEnd;
		invItem.specialMeleeTexture = myItem.specialMeleeTexture;
		invItem.doSpill = myItem.doSpill;
		invItem.canHaveStartingOwner = myItem.canHaveStartingOwner;
		invItem.stealable = myItem.stealable;
		invItem.treasureVal = myItem.treasureVal;
		invItem.used = myItem.used;
		invItem.addedToMoneyCount = myItem.addedToMoneyCount;
		invItem.noSoundOnAgentHit = myItem.noSoundOnAgentHit;
		invItem.weaponToBeLoaded = myItem.weaponToBeLoaded;
		invItem.reactOnTouch = myItem.reactOnTouch;
		invItem.noShadow = myItem.noShadow;
		invItem.canCatchFire = myItem.canCatchFire;
		invItem.rechargingItem = myItem.rechargingItem;
		invItem.hasCharges = myItem.hasCharges;
		invItem.startingItem = myItem.startingItem;
		invItem.canBeUsedOnDoor = myItem.canBeUsedOnDoor;
		invItem.canBeUsedOnWindow = myItem.canBeUsedOnWindow;
		invItem.canBeUsedOnSafe = myItem.canBeUsedOnSafe;
		invItem.canBeUsedOnComputer = myItem.canBeUsedOnComputer;
		invItem.isKey = myItem.isKey;
		invItem.isSafeCombination = myItem.isSafeCombination;
		invItem.notInLoadoutMachine = myItem.notInLoadoutMachine;
		invItem.rechargeAmount = myItem.rechargeAmount;
		invItem.addedToMoneyCount = myItem.addedToMoneyCount;
		invItem.identifiedContents = myItem.identifiedContents;
		invItem.cantDrop = myItem.cantDrop;
		invItem.cantDropSpecificCharacter = myItem.cantDropSpecificCharacter;
		invItem.characterExclusive = myItem.characterExclusive;
		invItem.characterExclusiveSpecificCharacter = myItem.characterExclusiveSpecificCharacter;
		invItem.hitSoundType = myItem.hitSoundType;
		invItem.armorDepletionType = myItem.armorDepletionType;
		invItem.startingChunk = myItem.startingChunk;
		invItem.ownerID = myItem.ownerID;
		invItem.canFix = myItem.canFix;
		invItem.tiedToItemCode = myItem.tiedToItemCode;
		invItem.Categories = myItem.Categories;
		invItem.contents = myItem.contents;
		invItem.chunks = myItem.chunks;
		invItem.sectors = myItem.sectors;
		invItem.speedMod = myItem.speedMod;
		invItem.strengthMod = myItem.strengthMod;
		invItem.accuracyMod = myItem.accuracyMod;
		invItem.enduranceMod = myItem.enduranceMod;
		invItem.shadowOffset = myItem.shadowOffset;
		invItem.chanceToWear = myItem.chanceToWear;
		invItem.gunKnockback = myItem.gunKnockback;
		invItem.justAddedForNewCharacterEveryLevel = myItem.justAddedForNewCharacterEveryLevel;
		invItem.dontFlash = myItem.dontFlash;
		invItem.colliderSize = myItem.colliderSize;
		invItem.LoadItemSprite(invItem.spriteName);
		return invItem;
	}

	public InvItemLight GetItemLight(InvItem myItem)
	{
		InvItemLight invItemLight = new InvItemLight();
		invItemLight.invItemID = myItem.itemNetID;
		invItemLight.invItemID = myItem.invItemID;
		invItemLight.invItemName = myItem.invItemName;
		invItemLight.invItemRealName = myItem.invItemRealName;
		invItemLight.invItemDescription = myItem.invItemDescription;
		invItemLight.spriteName = myItem.spriteName;
		invItemLight.invItemCount = myItem.invItemCount;
		invItemLight.equipped = myItem.equipped;
		invItemLight.hierarchy = myItem.hierarchy;
		invItemLight.itemValue = myItem.itemValue;
		invItemLight.slotNum = myItem.slotNum;
		invItemLight.autoSortToolbarSlot = myItem.autoSortToolbarSlot;
		invItemLight.initCount = myItem.initCount;
		invItemLight.initCountAI = myItem.initCountAI;
		invItemLight.rewardCount = myItem.rewardCount;
		invItemLight.maxAmmo = myItem.maxAmmo;
		invItemLight.lowCountThreshold = myItem.lowCountThreshold;
		invItemLight.stackable = myItem.stackable;
		invItemLight.stackableContents = myItem.stackableContents;
		try
		{
			invItemLight.canRepeatInShop = myItem.canRepeatInShop;
		}
		catch
		{
		}
		try
		{
			invItemLight.nonStackableInShop = myItem.nonStackableInShop;
		}
		catch
		{
		}
		invItemLight.specialDamage = myItem.specialDamage;
		invItemLight.incendiaryDamage = myItem.incendiaryDamage;
		invItemLight.throwDistance = myItem.throwDistance;
		invItemLight.throwDamage = myItem.throwDamage;
		invItemLight.touchDamage = myItem.touchDamage;
		invItemLight.otherDamage = myItem.otherDamage;
		invItemLight.meleeDamage = myItem.meleeDamage;
		invItemLight.meleeNoHit = myItem.meleeNoHit;
		invItemLight.nonLethal = myItem.nonLethal;
		invItemLight.rapidFire = myItem.rapidFire;
		try
		{
			invItemLight.shortRangeProjectile = myItem.shortRangeProjectile;
		}
		catch
		{
		}
		try
		{
			invItemLight.longerRapidFire = myItem.longerRapidFire;
		}
		catch
		{
		}
		invItemLight.noRefills = myItem.noRefills;
		invItemLight.itemType = myItem.itemType;
		invItemLight.weaponCode = myItem.weaponCode;
		invItemLight.specificChunk = myItem.specificChunk;
		invItemLight.specificSector = myItem.specificSector;
		invItemLight.healthChange = myItem.healthChange;
		invItemLight.statusEffect = myItem.statusEffect;
		invItemLight.goesInToolbar = myItem.goesInToolbar;
		invItemLight.cantBeCloned = myItem.cantBeCloned;
		invItemLight.dontAutomaticallySelect = myItem.dontAutomaticallySelect;
		try
		{
			invItemLight.thiefCantSteal = myItem.thiefCantSteal;
		}
		catch
		{
		}
		invItemLight.dontSelectNPC = myItem.dontSelectNPC;
		invItemLight.isWeapon = myItem.isWeapon;
		invItemLight.isArmor = myItem.isArmor;
		invItemLight.isArmorHead = myItem.isArmorHead;
		invItemLight.questItem = myItem.questItem;
		invItemLight.permanentHeadPiece = myItem.permanentHeadPiece;
		invItemLight.behindHair = myItem.behindHair;
		invItemLight.cantShowHair = myItem.cantShowHair;
		invItemLight.cantShowHairAtAll = myItem.cantShowHairAtAll;
		invItemLight.destroyAtLevelEnd = myItem.destroyAtLevelEnd;
		invItemLight.specialMeleeTexture = myItem.specialMeleeTexture;
		invItemLight.doSpill = myItem.doSpill;
		invItemLight.canHaveStartingOwner = myItem.canHaveStartingOwner;
		invItemLight.stealable = myItem.stealable;
		invItemLight.treasureVal = myItem.treasureVal;
		invItemLight.used = myItem.used;
		invItemLight.addedToMoneyCount = myItem.addedToMoneyCount;
		invItemLight.noSoundOnAgentHit = myItem.noSoundOnAgentHit;
		invItemLight.weaponToBeLoaded = myItem.weaponToBeLoaded;
		invItemLight.reactOnTouch = myItem.reactOnTouch;
		invItemLight.noShadow = myItem.noShadow;
		invItemLight.canCatchFire = myItem.canCatchFire;
		invItemLight.rechargingItem = myItem.rechargingItem;
		invItemLight.hasCharges = myItem.hasCharges;
		invItemLight.startingItem = myItem.startingItem;
		invItemLight.canBeUsedOnDoor = myItem.canBeUsedOnDoor;
		invItemLight.canBeUsedOnWindow = myItem.canBeUsedOnWindow;
		invItemLight.canBeUsedOnSafe = myItem.canBeUsedOnSafe;
		invItemLight.canBeUsedOnComputer = myItem.canBeUsedOnComputer;
		invItemLight.isKey = myItem.isKey;
		invItemLight.isSafeCombination = myItem.isSafeCombination;
		try
		{
			invItemLight.notInLoadoutMachine = myItem.notInLoadoutMachine;
		}
		catch
		{
		}
		invItemLight.rechargeAmount = myItem.rechargeAmount;
		invItemLight.addedToMoneyCount = myItem.addedToMoneyCount;
		invItemLight.identifiedContents = myItem.identifiedContents;
		invItemLight.cantDrop = myItem.cantDrop;
		invItemLight.cantDropSpecificCharacter = myItem.cantDropSpecificCharacter;
		invItemLight.characterExclusive = myItem.characterExclusive;
		invItemLight.characterExclusiveSpecificCharacter = myItem.characterExclusiveSpecificCharacter;
		invItemLight.hitSoundType = myItem.hitSoundType;
		invItemLight.armorDepletionType = myItem.armorDepletionType;
		invItemLight.startingChunk = myItem.startingChunk;
		invItemLight.ownerID = myItem.ownerID;
		invItemLight.canFix = myItem.canFix;
		invItemLight.tiedToItemCode = myItem.tiedToItemCode;
		invItemLight.Categories = myItem.Categories;
		invItemLight.contents = myItem.contents;
		invItemLight.chunks = myItem.chunks;
		invItemLight.sectors = myItem.sectors;
		invItemLight.speedMod = myItem.speedMod;
		invItemLight.strengthMod = myItem.strengthMod;
		invItemLight.accuracyMod = myItem.accuracyMod;
		invItemLight.enduranceMod = myItem.enduranceMod;
		invItemLight.shadowOffset = myItem.shadowOffset;
		invItemLight.chanceToWear = myItem.chanceToWear;
		invItemLight.gunKnockback = myItem.gunKnockback;
		invItemLight.justAddedForNewCharacterEveryLevel = myItem.justAddedForNewCharacterEveryLevel;
		invItemLight.dontFlash = myItem.dontFlash;
		invItemLight.colliderSize = myItem.colliderSize;
		return invItemLight;
	}

	public Color32Light GetColor32Light(Color32 myColor)
	{
		return new Color32Light
		{
			r = myColor.r,
			g = myColor.g,
			b = myColor.b,
			a = myColor.a
		};
	}

	public Color32 GetColor32(Color32Light myColor)
	{
		return new Color32
		{
			r = myColor.r,
			g = myColor.g,
			b = myColor.b,
			a = myColor.a
		};
	}

	public StatusEffectLight GetStatusEffectLight(StatusEffect myStatusEffect)
	{
		return new StatusEffectLight
		{
			statusEffectName = myStatusEffect.statusEffectName,
			curTime = myStatusEffect.curTime,
			prevTime = myStatusEffect.prevTime,
			onDisplay = myStatusEffect.onDisplay,
			startTime = myStatusEffect.startTime,
			infiniteTime = myStatusEffect.infiniteTime,
			keepBetweenLevels = myStatusEffect.keepBetweenLevels,
			dontRemoveOnDeath = myStatusEffect.dontRemoveOnDeath,
			removeOnKnockout = myStatusEffect.removeOnKnockout
		};
	}

	public StatusEffect GetStatusEffect(StatusEffectLight myStatusEffect)
	{
		return new StatusEffect
		{
			statusEffectName = myStatusEffect.statusEffectName,
			curTime = myStatusEffect.curTime,
			prevTime = myStatusEffect.prevTime,
			onDisplay = myStatusEffect.onDisplay,
			startTime = myStatusEffect.startTime,
			infiniteTime = myStatusEffect.infiniteTime,
			keepBetweenLevels = myStatusEffect.keepBetweenLevels,
			dontRemoveOnDeath = myStatusEffect.dontRemoveOnDeath,
			removeOnKnockout = myStatusEffect.removeOnKnockout
		};
	}

	public void Invalidate()
	{
		if (this.gc.serverPlayer)
		{
			try
			{
				if (!Directory.Exists(Application.persistentDataPath + "/CloudData/"))
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(Application.persistentDataPath + "/CloudData/");
				}
				if (!Directory.Exists(Application.persistentDataPath + "/CloudData/"))
				{
					Debug.LogError("Could not create directory");
				}
				else
				{
					SaveGameData saveGameData = new SaveGameData();
					saveGameData.invalidate = true;
					if (this.gc.switchVersion)
					{
						this.gc.switchSaveLoad.InvalidateSaveGame(saveGameData);
					}
					else if (!this.gc.xboxVersion)
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/SavedGame.dat");
						binaryFormatter.Serialize(fileStream, saveGameData);
						fileStream.Close();
					}
				}
			}
			catch
			{
				Debug.LogError("Couldn't save game data!");
			}
		}
	}

	public bool IsValid()
	{
		if (this.gc.xboxVersion)
		{
			return false;
		}
		if (File.Exists(Application.persistentDataPath + "/CloudData/SavedGame.dat"))
		{
			return this.IsValid2(true, null);
		}
		return this.IsValid2(false, null);
	}

	public bool IsValid2(bool foundFile, object mySaveObject)
	{
		if (foundFile)
		{
			SaveGameData saveGameData;
			if (this.gc.switchVersion)
			{
				saveGameData = this.gc.switchSaveLoad.LoadSavedGame();
			}
			else if (this.gc.xboxVersion)
			{
				saveGameData = (SaveGameData)mySaveObject;
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(Application.persistentDataPath + "/CloudData/SavedGame.dat", FileMode.Open);
				saveGameData = (SaveGameData)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
			}
			if (saveGameData.multiplayerMode)
			{
				this.isValidMultiplayerCheck = true;
			}
			else
			{
				this.isValidMultiplayerCheck = false;
			}
			if (!saveGameData.invalidate)
			{
				return true;
			}
		}
		return false;
	}

	public int DepleteContinue()
	{
		if (this.gc.xboxVersion)
		{
			return 0;
		}
		if (File.Exists(Application.persistentDataPath + "/CloudData/SavedGame.dat"))
		{
			return this.DepleteContinue2(true, null);
		}
		return this.DepleteContinue2(false, null);
	}

	public int DepleteContinue2(bool foundFile, object mySaveObject)
	{
		if (foundFile)
		{
			SaveGameData saveGameData;
			if (this.gc.switchVersion)
			{
				saveGameData = this.gc.switchSaveLoad.LoadSavedGame();
			}
			else if (this.gc.xboxVersion)
			{
				saveGameData = (SaveGameData)mySaveObject;
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(Application.persistentDataPath + "/CloudData/SavedGame.dat", FileMode.Open);
				saveGameData = (SaveGameData)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
			}
			saveGameData.continues--;
			if (saveGameData.continues == 0)
			{
				this.Invalidate();
			}
			else if (this.gc.switchVersion)
			{
				this.gc.switchSaveLoad.DepleteContinue(saveGameData);
			}
			else if (!this.gc.xboxVersion)
			{
				BinaryFormatter binaryFormatter2 = new BinaryFormatter();
				FileStream fileStream2 = File.Create(Application.persistentDataPath + "/CloudData/SavedGame.dat");
				binaryFormatter2.Serialize(fileStream2, saveGameData);
				fileStream2.Close();
			}
			return saveGameData.continues;
		}
		this.Invalidate();
		return 0;
	}

	public void Save()
	{
		if (this.gc.debugMode || this.gc.freeVersion || this.gc.demoMode)
		{
			return;
		}
		if (this.gc.serverPlayer)
		{
			try
			{
				if (!Directory.Exists(Application.persistentDataPath + "/CloudData/"))
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(Application.persistentDataPath + "/CloudData/");
				}
				if (!Directory.Exists(Application.persistentDataPath + "/CloudData/"))
				{
					Debug.LogError("Could not create directory");
				}
				else
				{
					SaveGameData saveGameData = new SaveGameData();
					saveGameData.randomSeedLetter = this.gc.sessionData.randomSeedLetter;
					saveGameData.randomSeedNum = this.gc.sessionData.randomSeedNum;
					saveGameData.filled = this.gc.sessionData.filled;
					saveGameData.agentName = this.gc.sessionData.agentName;
					saveGameData.agentOriginalName = this.gc.sessionData.agentOriginalName;
					saveGameData.gender = this.gc.sessionData.gender;
					saveGameData.firstName = this.gc.sessionData.firstName;
					saveGameData.lastName = this.gc.sessionData.lastName;
					saveGameData.health = this.gc.sessionData.health;
					saveGameData.healthMax = this.gc.sessionData.healthMax;
					saveGameData.ghost = this.gc.sessionData.ghost;
					saveGameData.zombified = this.gc.sessionData.zombified;
					saveGameData.loud = this.gc.sessionData.loud;
					saveGameData.shapeShifter = this.gc.sessionData.shapeShifter;
					saveGameData.inhuman = this.gc.sessionData.inhuman;
					saveGameData.enforcer = this.gc.sessionData.enforcer;
					saveGameData.shirtless = this.gc.sessionData.shirtless;
					saveGameData.pantsless = this.gc.sessionData.pantsless;
					saveGameData.scary = this.gc.sessionData.scary;
					saveGameData.confused = this.gc.sessionData.confused;
					saveGameData.upperCrusty = this.gc.sessionData.upperCrusty;
					saveGameData.hardToSeeFromDistance = this.gc.sessionData.hardToSeeFromDistance;
					saveGameData.timeSinceLastTookDrugs = this.gc.sessionData.timeSinceLastTookDrugs;
					saveGameData.enduranceStatDefault = this.gc.sessionData.enduranceStatDefault;
					saveGameData.enduranceStatMod = this.gc.sessionData.enduranceStatMod;
					saveGameData.speedMax = this.gc.sessionData.speedMax;
					saveGameData.speedStatDefault = this.gc.sessionData.speedStatDefault;
					saveGameData.speedStatMod = this.gc.sessionData.speedStatMod;
					saveGameData.strength = this.gc.sessionData.strength;
					saveGameData.strengthMax = this.gc.sessionData.strengthMax;
					saveGameData.strengthStatDefault = this.gc.sessionData.strengthStatDefault;
					saveGameData.strengthStatMod = this.gc.sessionData.strengthStatMod;
					saveGameData.accuracyStatDefault = this.gc.sessionData.accuracyStatDefault;
					saveGameData.accuracyStatMod = this.gc.sessionData.accuracyStatMod;
					saveGameData.critChance = this.gc.sessionData.critChance;
					saveGameData.employerNum = this.gc.sessionData.employerNum;
					saveGameData.debtAmount = this.gc.sessionData.debtAmount;
					saveGameData.deathMethod = this.gc.sessionData.deathMethod;
					saveGameData.deathMethodItem = this.gc.sessionData.deathMethodItem;
					saveGameData.deathMethodObject = this.gc.sessionData.deathMethodObject;
					saveGameData.deathKiller = this.gc.sessionData.deathKiller;
					saveGameData.modMeleeSkill = this.gc.sessionData.modMeleeSkill;
					saveGameData.modGunSkill = this.gc.sessionData.modGunSkill;
					saveGameData.modToughness = this.gc.sessionData.modToughness;
					saveGameData.modVigilant = this.gc.sessionData.modVigilant;
					saveGameData.statusEffectList = new List<StatusEffectLight>[30];
					for (int i = 0; i < this.gc.sessionData.statusEffectList.Length; i++)
					{
						saveGameData.statusEffectList[i] = new List<StatusEffectLight>();
						if (this.gc.sessionData.statusEffectList[i] != null)
						{
							for (int j = 0; j < this.gc.sessionData.statusEffectList[i].Count; j++)
							{
								StatusEffectLight statusEffectLight = this.GetStatusEffectLight(this.gc.sessionData.statusEffectList[i][j]);
								saveGameData.statusEffectList[i].Add(statusEffectLight);
							}
						}
					}
					saveGameData.invItemList = new List<InvItemLight>[30];
					for (int k = 0; k < this.gc.sessionData.invItemList.Length; k++)
					{
						saveGameData.invItemList[k] = new List<InvItemLight>();
						if (this.gc.sessionData.invItemList[k] != null)
						{
							for (int l = 0; l < this.gc.sessionData.invItemList[k].Count; l++)
							{
								InvItemLight itemLight = this.GetItemLight(this.gc.sessionData.invItemList[k][l]);
								saveGameData.invItemList[k].Add(itemLight);
							}
						}
					}
					saveGameData.traitList = this.gc.sessionData.traitList;
					saveGameData.equippedWeapon = new InvItemLight[30];
					saveGameData.equippedSpecialAbility = new InvItemLight[30];
					saveGameData.equippedArmor = new InvItemLight[30];
					saveGameData.equippedArmorHead = new InvItemLight[30];
					saveGameData.defaultArmorHead = new InvItemLight[30];
					for (int m = 0; m < saveGameData.equippedWeapon.Length; m++)
					{
						if (this.gc.sessionData.equippedWeapon[m] != null)
						{
							saveGameData.equippedWeapon[m] = this.GetItemLight(this.gc.sessionData.equippedWeapon[m]);
						}
						if (this.gc.sessionData.equippedSpecialAbility[m] != null)
						{
							saveGameData.equippedSpecialAbility[m] = this.GetItemLight(this.gc.sessionData.equippedSpecialAbility[m]);
						}
						if (this.gc.sessionData.equippedArmor[m] != null)
						{
							saveGameData.equippedArmor[m] = this.GetItemLight(this.gc.sessionData.equippedArmor[m]);
						}
						if (this.gc.sessionData.equippedArmorHead[m] != null)
						{
							saveGameData.equippedArmorHead[m] = this.GetItemLight(this.gc.sessionData.equippedArmorHead[m]);
						}
						if (this.gc.sessionData.defaultArmorHead[m] != null)
						{
							saveGameData.defaultArmorHead[m] = this.GetItemLight(this.gc.sessionData.defaultArmorHead[m]);
						}
					}
					saveGameData.skillPoints = this.gc.sessionData.skillPoints;
					saveGameData.skillLevel = this.gc.sessionData.skillLevel;
					saveGameData.drankAlcoholicBeverages = this.gc.sessionData.drankAlcoholicBeverages;
					saveGameData.usedOnlyFists = this.gc.sessionData.usedOnlyFists;
					saveGameData.bigQuest = this.gc.sessionData.bigQuest;
					saveGameData.bigQuestStatusGame = this.gc.sessionData.bigQuestStatusGame;
					saveGameData.bigQuestStatusTheme = this.gc.sessionData.bigQuestStatusTheme;
					saveGameData.bigQuestCountGame = this.gc.sessionData.bigQuestCountGame;
					saveGameData.bigQuestCountTheme = this.gc.sessionData.bigQuestCountTheme;
					saveGameData.gangbangersKilled = this.gc.sessionData.gangbangersKilled;
					saveGameData.gravestonesDestroyed = this.gc.sessionData.gravestonesDestroyed;
					saveGameData.skinColor = new Color32Light[30];
					saveGameData.hairColor = new Color32Light[30];
					saveGameData.facialHairColor = new Color32Light[30];
					saveGameData.bodyColor = new Color32Light[30];
					saveGameData.legsColor = new Color32Light[30];
					saveGameData.eyesColor = new Color32Light[30];
					for (int n = 0; n < saveGameData.skinColor.Length; n++)
					{
						saveGameData.skinColor[n] = this.GetColor32Light(this.gc.sessionData.skinColor[n]);
						saveGameData.hairColor[n] = this.GetColor32Light(this.gc.sessionData.hairColor[n]);
						saveGameData.facialHairColor[n] = this.GetColor32Light(this.gc.sessionData.facialHairColor[n]);
						saveGameData.bodyColor[n] = this.GetColor32Light(this.gc.sessionData.bodyColor[n]);
						saveGameData.legsColor[n] = this.GetColor32Light(this.gc.sessionData.legsColor[n]);
						saveGameData.eyesColor[n] = this.GetColor32Light(this.gc.sessionData.eyesColor[n]);
					}
					saveGameData.skinColorName = this.gc.sessionData.skinColorName;
					saveGameData.hairColorName = this.gc.sessionData.hairColorName;
					saveGameData.facialHairColorName = this.gc.sessionData.facialHairColorName;
					saveGameData.hairType = this.gc.sessionData.hairType;
					saveGameData.facialHairType = this.gc.sessionData.facialHairType;
					saveGameData.headPieceType = this.gc.sessionData.headPieceType;
					saveGameData.canHaveFacialHair = this.gc.sessionData.canHaveFacialHair;
					saveGameData.cantShowHairUnderHeadPiece = this.gc.sessionData.cantShowHairUnderHeadPiece;
					saveGameData.customCharacterData = this.gc.sessionData.customCharacterData;
					saveGameData.endStats = this.gc.sessionData.endStats;
					saveGameData.syringesIdentified = this.gc.sessionData.syringesIdentified;
					saveGameData.syringeReferences = this.gc.sessionData.syringeReferences;
					saveGameData.syringeColorsAvailable = this.gc.sessionData.syringeColorsAvailable;
					saveGameData.questItemsGiven = this.gc.sessionData.questItemsGiven;
					saveGameData.loadoutsForMachine1 = this.gc.sessionDataBig.loadoutsForMachine1;
					saveGameData.loadoutsForMachine2 = this.gc.sessionDataBig.loadoutsForMachine2;
					saveGameData.loadoutsForMachine3 = this.gc.sessionDataBig.loadoutsForMachine3;
					saveGameData.loadoutsForMachine4 = this.gc.sessionDataBig.loadoutsForMachine4;
					saveGameData.characterStartingItems1 = this.gc.sessionDataBig.characterStartingItems1;
					saveGameData.characterStartingItems2 = this.gc.sessionDataBig.characterStartingItems2;
					saveGameData.characterStartingItems3 = this.gc.sessionDataBig.characterStartingItems3;
					saveGameData.characterStartingItems4 = this.gc.sessionDataBig.characterStartingItems4;
					saveGameData.usedChunks = this.gc.sessionData.usedChunks;
					saveGameData.challenges = this.gc.sessionDataBig.challenges;
					saveGameData.originalChallenges = this.gc.sessionDataBig.originalChallenges;
					saveGameData.coopMode = this.gc.sessionDataBig.coopMode;
					saveGameData.fourPlayerMode = this.gc.sessionDataBig.fourPlayerMode;
					saveGameData.threePlayer = this.gc.sessionDataBig.threePlayer;
					saveGameData.multiplayerMode = this.gc.sessionDataBig.multiplayerMode;
					saveGameData.curLevel = this.gc.sessionDataBig.curLevel;
					saveGameData.curLevelEndless = this.gc.sessionDataBig.curLevelEndless;
					saveGameData.didCanalHoles = this.gc.sessionData.didCanalHoles;
					saveGameData.levelTheme = this.gc.levelTheme;
					saveGameData.continues = this.gc.sessionData.continues;
					if (this.gc.switchVersion)
					{
						this.gc.switchSaveLoad.SaveGame(saveGameData);
					}
					else if (!this.gc.xboxVersion)
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/Temp.dat");
						if (!File.Exists(Application.persistentDataPath + "/CloudData/SavedGame.dat"))
						{
							File.Create(Application.persistentDataPath + "/CloudData/SavedGame.dat");
						}
						binaryFormatter.Serialize(fileStream, saveGameData);
						fileStream.Close();
						File.Replace(Application.persistentDataPath + "/CloudData/Temp.dat", Application.persistentDataPath + "/CloudData/SavedGame.dat", Application.persistentDataPath + "/CloudData/BackupSavedGame.dat");
					}
				}
			}
			catch
			{
				Debug.LogError("Couldn't save game data!");
			}
		}
	}

	public void Load(bool secondTry)
	{
		this.gc = GameController.gameController;
		string text = "/CloudData/SavedGame.dat";
		if (secondTry)
		{
			text = "/CloudData/BackupSavedGame.dat";
		}
		if (!this.gc.xboxVersion)
		{
			if (File.Exists(Application.persistentDataPath + text))
			{
				this.Load2(secondTry, true, null);
			}
			else
			{
				this.Load2(secondTry, false, null);
			}
		}
	}

	public void Load2(bool secondTry, bool foundFile, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string text = "/CloudData/SavedGame.dat";
		if (secondTry)
		{
			text = "/CloudData/BackupSavedGame.dat";
		}
		if (foundFile)
		{
			try
			{
				SaveGameData saveGameData = null;
				if (this.gc.switchVersion)
				{
					saveGameData = this.gc.switchSaveLoad.LoadSavedGame();
				}
				else if (this.gc.xboxVersion)
				{
					saveGameData = (SaveGameData)mySaveObject;
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(Application.persistentDataPath + text, FileMode.Open);
					saveGameData = (SaveGameData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
				this.gc.sessionData.randomSeedLetter = saveGameData.randomSeedLetter;
				this.gc.sessionData.randomSeedNum = saveGameData.randomSeedNum;
				this.gc.sessionData.filled = saveGameData.filled;
				this.gc.sessionData.agentName = saveGameData.agentName;
				this.gc.sessionData.agentOriginalName = saveGameData.agentOriginalName;
				this.gc.sessionData.gender = saveGameData.gender;
				this.gc.sessionData.firstName = saveGameData.firstName;
				this.gc.sessionData.lastName = saveGameData.lastName;
				this.gc.sessionData.health = saveGameData.health;
				this.gc.sessionData.healthMax = saveGameData.healthMax;
				this.gc.sessionData.health = saveGameData.health;
				this.gc.sessionData.ghost = saveGameData.ghost;
				this.gc.sessionData.zombified = saveGameData.zombified;
				this.gc.sessionData.loud = saveGameData.loud;
				this.gc.sessionData.shapeShifter = saveGameData.shapeShifter;
				this.gc.sessionData.inhuman = saveGameData.inhuman;
				this.gc.sessionData.enforcer = saveGameData.enforcer;
				this.gc.sessionData.shirtless = saveGameData.shirtless;
				this.gc.sessionData.pantsless = saveGameData.pantsless;
				this.gc.sessionData.scary = saveGameData.scary;
				this.gc.sessionData.confused = saveGameData.confused;
				try
				{
					this.gc.sessionData.upperCrusty = saveGameData.upperCrusty;
				}
				catch
				{
				}
				this.gc.sessionData.hardToSeeFromDistance = saveGameData.hardToSeeFromDistance;
				this.gc.sessionData.timeSinceLastTookDrugs = saveGameData.timeSinceLastTookDrugs;
				this.gc.sessionData.enduranceStatDefault = saveGameData.enduranceStatDefault;
				this.gc.sessionData.enduranceStatMod = saveGameData.enduranceStatMod;
				this.gc.sessionData.speedMax = saveGameData.speedMax;
				this.gc.sessionData.speedStatDefault = saveGameData.speedStatDefault;
				this.gc.sessionData.speedStatMod = saveGameData.speedStatMod;
				this.gc.sessionData.strength = saveGameData.strength;
				this.gc.sessionData.strengthMax = saveGameData.strengthMax;
				this.gc.sessionData.strengthStatDefault = saveGameData.strengthStatDefault;
				this.gc.sessionData.strengthStatMod = saveGameData.strengthStatMod;
				this.gc.sessionData.accuracyStatDefault = saveGameData.accuracyStatDefault;
				this.gc.sessionData.accuracyStatMod = saveGameData.accuracyStatMod;
				this.gc.sessionData.critChance = saveGameData.critChance;
				this.gc.sessionData.employerNum = saveGameData.employerNum;
				this.gc.sessionData.debtAmount = saveGameData.debtAmount;
				this.gc.sessionData.deathMethod = saveGameData.deathMethod;
				this.gc.sessionData.deathMethodItem = saveGameData.deathMethodItem;
				this.gc.sessionData.deathMethodObject = saveGameData.deathMethodObject;
				this.gc.sessionData.deathKiller = saveGameData.deathKiller;
				this.gc.sessionData.modMeleeSkill = saveGameData.modMeleeSkill;
				this.gc.sessionData.modGunSkill = saveGameData.modGunSkill;
				this.gc.sessionData.modToughness = saveGameData.modToughness;
				this.gc.sessionData.modVigilant = saveGameData.modVigilant;
				for (int i = 0; i < saveGameData.statusEffectList.Length; i++)
				{
					this.gc.sessionData.statusEffectList[i] = new List<StatusEffect>();
					if (saveGameData.statusEffectList[i] != null)
					{
						for (int j = 0; j < saveGameData.statusEffectList[i].Count; j++)
						{
							StatusEffect statusEffect = this.GetStatusEffect(saveGameData.statusEffectList[i][j]);
							this.gc.sessionData.statusEffectList[i].Add(statusEffect);
						}
					}
				}
				for (int k = 0; k < saveGameData.invItemList.Length; k++)
				{
					this.gc.sessionData.invItemList[k] = new List<InvItem>();
					if (saveGameData.invItemList[k] != null)
					{
						for (int l = 0; l < saveGameData.invItemList[k].Count; l++)
						{
							InvItem item = this.GetItem(saveGameData.invItemList[k][l]);
							this.gc.sessionData.invItemList[k].Add(item);
						}
					}
				}
				this.gc.sessionData.traitList = saveGameData.traitList;
				this.gc.sessionData.equippedWeapon = new InvItem[30];
				this.gc.sessionData.equippedSpecialAbility = new InvItem[30];
				this.gc.sessionData.equippedArmor = new InvItem[30];
				this.gc.sessionData.equippedArmorHead = new InvItem[30];
				this.gc.sessionData.defaultArmorHead = new InvItem[30];
				for (int m = 0; m < this.gc.sessionData.equippedWeapon.Length; m++)
				{
					if (saveGameData.equippedWeapon[m] != null)
					{
						this.gc.sessionData.equippedWeapon[m] = this.GetItem(saveGameData.equippedWeapon[m]);
					}
					if (saveGameData.equippedSpecialAbility[m] != null)
					{
						this.gc.sessionData.equippedSpecialAbility[m] = this.GetItem(saveGameData.equippedSpecialAbility[m]);
					}
					if (saveGameData.equippedArmor[m] != null)
					{
						this.gc.sessionData.equippedArmor[m] = this.GetItem(saveGameData.equippedArmor[m]);
					}
					if (saveGameData.equippedArmorHead[m] != null)
					{
						this.gc.sessionData.equippedArmorHead[m] = this.GetItem(saveGameData.equippedArmorHead[m]);
					}
					if (saveGameData.defaultArmorHead[m] != null)
					{
						this.gc.sessionData.defaultArmorHead[m] = this.GetItem(saveGameData.defaultArmorHead[m]);
					}
				}
				this.gc.sessionData.skillPoints = saveGameData.skillPoints;
				this.gc.sessionData.skillLevel = saveGameData.skillLevel;
				this.gc.sessionData.drankAlcoholicBeverages = saveGameData.drankAlcoholicBeverages;
				this.gc.sessionData.usedOnlyFists = saveGameData.usedOnlyFists;
				this.gc.sessionData.bigQuest = saveGameData.bigQuest;
				this.gc.sessionData.bigQuestStatusGame = saveGameData.bigQuestStatusGame;
				this.gc.sessionData.bigQuestStatusTheme = saveGameData.bigQuestStatusTheme;
				this.gc.sessionData.bigQuestCountGame = saveGameData.bigQuestCountGame;
				this.gc.sessionData.bigQuestCountTheme = saveGameData.bigQuestCountTheme;
				this.gc.sessionData.gangbangersKilled = saveGameData.gangbangersKilled;
				this.gc.sessionData.gravestonesDestroyed = saveGameData.gravestonesDestroyed;
				this.gc.sessionData.skinColor = new Color32[30];
				this.gc.sessionData.hairColor = new Color32[30];
				this.gc.sessionData.facialHairColor = new Color32[30];
				this.gc.sessionData.bodyColor = new Color32[30];
				this.gc.sessionData.legsColor = new Color32[30];
				this.gc.sessionData.eyesColor = new Color32[30];
				for (int n = 0; n < this.gc.sessionData.skinColor.Length; n++)
				{
					if (saveGameData.skinColor[n] != null)
					{
						this.gc.sessionData.skinColor[n] = this.GetColor32(saveGameData.skinColor[n]);
					}
					if (saveGameData.hairColor[n] != null)
					{
						this.gc.sessionData.hairColor[n] = this.GetColor32(saveGameData.hairColor[n]);
					}
					if (saveGameData.facialHairColor[n] != null)
					{
						this.gc.sessionData.facialHairColor[n] = this.GetColor32(saveGameData.facialHairColor[n]);
					}
					if (saveGameData.bodyColor[n] != null)
					{
						this.gc.sessionData.bodyColor[n] = this.GetColor32(saveGameData.bodyColor[n]);
					}
					if (saveGameData.legsColor[n] != null)
					{
						this.gc.sessionData.legsColor[n] = this.GetColor32(saveGameData.legsColor[n]);
					}
					if (saveGameData.eyesColor[n] != null)
					{
						this.gc.sessionData.eyesColor[n] = this.GetColor32(saveGameData.eyesColor[n]);
					}
				}
				this.gc.sessionData.skinColorName = saveGameData.skinColorName;
				this.gc.sessionData.hairColorName = saveGameData.hairColorName;
				this.gc.sessionData.facialHairColorName = saveGameData.facialHairColorName;
				this.gc.sessionData.hairType = saveGameData.hairType;
				this.gc.sessionData.facialHairType = saveGameData.facialHairType;
				this.gc.sessionData.headPieceType = saveGameData.headPieceType;
				this.gc.sessionData.canHaveFacialHair = saveGameData.canHaveFacialHair;
				this.gc.sessionData.cantShowHairUnderHeadPiece = saveGameData.cantShowHairUnderHeadPiece;
				this.gc.sessionData.customCharacterData = saveGameData.customCharacterData;
				this.gc.sessionData.endStats = saveGameData.endStats;
				this.gc.sessionData.syringesIdentified = saveGameData.syringesIdentified;
				this.gc.sessionData.syringeReferences = saveGameData.syringeReferences;
				this.gc.sessionData.syringeColorsAvailable = saveGameData.syringeColorsAvailable;
				this.gc.sessionData.questItemsGiven = saveGameData.questItemsGiven;
				try
				{
					this.gc.sessionDataBig.loadoutsForMachine1 = saveGameData.loadoutsForMachine1;
					this.gc.sessionDataBig.loadoutsForMachine2 = saveGameData.loadoutsForMachine2;
					this.gc.sessionDataBig.loadoutsForMachine3 = saveGameData.loadoutsForMachine3;
					this.gc.sessionDataBig.loadoutsForMachine4 = saveGameData.loadoutsForMachine4;
					this.gc.sessionDataBig.characterStartingItems1 = saveGameData.characterStartingItems1;
					this.gc.sessionDataBig.characterStartingItems2 = saveGameData.characterStartingItems2;
					this.gc.sessionDataBig.characterStartingItems3 = saveGameData.characterStartingItems3;
					this.gc.sessionDataBig.characterStartingItems4 = saveGameData.characterStartingItems4;
				}
				catch
				{
				}
				this.gc.sessionData.usedChunks = saveGameData.usedChunks;
				this.gc.sessionDataBig.challenges = saveGameData.challenges;
				this.gc.sessionDataBig.originalChallenges = saveGameData.originalChallenges;
				this.gc.sessionDataBig.coopMode = saveGameData.coopMode;
				this.gc.sessionDataBig.fourPlayerMode = saveGameData.fourPlayerMode;
				this.gc.sessionDataBig.threePlayer = saveGameData.threePlayer;
				this.gc.sessionDataBig.multiplayerMode = saveGameData.multiplayerMode;
				this.gc.sessionDataBig.curLevel = saveGameData.curLevel;
				Debug.Log("CURLEVEL_20: " + this.gc.sessionDataBig.curLevel);
				this.gc.sessionDataBig.curLevelEndless = saveGameData.curLevelEndless;
				this.gc.sessionData.didCanalHoles = saveGameData.didCanalHoles;
				this.gc.sessionData.levelTheme = saveGameData.levelTheme;
				this.gc.sessionData.continues = saveGameData.continues;
			}
			catch
			{
				if (!secondTry)
				{
					Debug.LogError("Failed to Load SavedGame.dat, Trying Backup");
					this.Load(true);
				}
				else
				{
					Debug.LogError("Failed to Load Saved Game!");
				}
			}
		}
	}
}
