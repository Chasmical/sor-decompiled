using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SaveGame : MonoBehaviour
{
	private GameController gc;

	public bool loadingSavedGame;

	public bool loadedGame;

	public bool invalidating;

	public bool isValidMultiplayerCheck;

	public bool depletedContinue;

	public int continuesAfterDepletion;

	public SaveGameData myClientData;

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
		try
		{
			invItem.hierarchy2 = myItem.hierarchy2;
		}
		catch
		{
		}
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
		try
		{
			invItem.throwExtraDist = myItem.throwExtraDist;
		}
		catch
		{
		}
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
		try
		{
			invItem.cantStoreInATMMachine = myItem.cantStoreInATMMachine;
		}
		catch
		{
		}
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
		try
		{
			invItem.questItemCanBuy = myItem.questItemCanBuy;
		}
		catch
		{
		}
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
		try
		{
			invItem.canHaveExtraAmmo = myItem.canHaveExtraAmmo;
		}
		catch
		{
		}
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
		invItem.noCountText = myItem.noCountText;
		try
		{
			invItem.doesNoDamage = myItem.doesNoDamage;
		}
		catch
		{
		}
		invItem.rechargeAmount = myItem.rechargeAmount;
		try
		{
			invItem.rechargeAmountInverse = myItem.rechargeAmountInverse;
		}
		catch
		{
		}
		invItem.addedToMoneyCount = myItem.addedToMoneyCount;
		invItem.identifiedContents = myItem.identifiedContents;
		invItem.cantDrop = myItem.cantDrop;
		try
		{
			invItem.cantDropNPC = myItem.cantDropNPC;
		}
		catch
		{
		}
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
		try
		{
			invItemLight.hierarchy2 = myItem.hierarchy2;
		}
		catch
		{
		}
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
		try
		{
			invItemLight.throwExtraDist = myItem.throwExtraDist;
		}
		catch
		{
		}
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
		try
		{
			invItemLight.cantStoreInATMMachine = myItem.cantStoreInATMMachine;
		}
		catch
		{
		}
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
		try
		{
			invItemLight.questItemCanBuy = myItem.questItemCanBuy;
		}
		catch
		{
		}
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
		try
		{
			invItemLight.canHaveExtraAmmo = myItem.canHaveExtraAmmo;
		}
		catch
		{
		}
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
		try
		{
			invItemLight.noCountText = myItem.noCountText;
		}
		catch
		{
		}
		try
		{
			invItemLight.doesNoDamage = myItem.doesNoDamage;
		}
		catch
		{
		}
		invItemLight.rechargeAmount = myItem.rechargeAmount;
		try
		{
			invItemLight.rechargeAmountInverse = myItem.rechargeAmountInverse;
		}
		catch
		{
		}
		invItemLight.addedToMoneyCount = myItem.addedToMoneyCount;
		invItemLight.identifiedContents = myItem.identifiedContents;
		invItemLight.cantDrop = myItem.cantDrop;
		try
		{
			invItemLight.cantDropNPC = myItem.cantDropNPC;
		}
		catch
		{
		}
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

	public void Invalidate(bool isMultiplayer)
	{
		if (!this.invalidating && !this.gc.debugMode && !this.gc.levelEditing && !this.gc.wasLevelEditing)
		{
			this.invalidating = true;
			base.StartCoroutine(this.Invalidate2(isMultiplayer));
		}
	}

	public IEnumerator Invalidate2(bool isMultiplayer)
	{
		yield return new WaitForEndOfFrame();
		this.invalidating = false;
		if (this.gc.serverPlayer)
		{
			try
			{
				bool flag = true;
				string text = "SavedGame";
				if (isMultiplayer)
				{
					text = "SavedGameHost";
				}
				string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
				string text2 = Application.persistentDataPath;
				if (!this.gc.consoleVersion || this.gc.fakeConsole)
				{
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
					{
						text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
						if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/"))
						{
							Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/");
						}
					}
					if (!Directory.Exists(text2 + "/CloudData/"))
					{
						Directory.CreateDirectory(text2 + "/CloudData/");
					}
					if (!Directory.Exists(text2 + "/CloudData/"))
					{
						Debug.LogError("Could not create directory");
						flag = false;
					}
				}
				if (flag)
				{
					SaveGameData saveGameData = new SaveGameData();
					saveGameData.invalidate = true;
					if (this.gc.consoleVersion && !this.gc.fakeConsole)
					{
						this.gc.consoleFunctions.SaveData(saveGameData, saveSlotText + text);
					}
					else if (this.gc.usingUWP)
					{
						this.gc.uwpFunctions.SaveData(saveGameData, saveSlotText + text);
					}
					else
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Create(string.Concat(new string[] { text2, "/CloudData/", saveSlotText, text, ".dat" }));
						binaryFormatter.Serialize(fileStream, saveGameData);
						fileStream.Close();
						this.gc.steamGog.CloudSave(string.Concat(new string[] { text2, "/CloudData/", saveSlotText, text, ".dat" }));
						if (this.gc.usingGDK)
						{
							this.gc.gdkFunctions.SaveData(saveGameData, saveSlotText + text, binaryFormatter);
						}
					}
				}
				yield break;
			}
			catch
			{
				Debug.LogError("Couldn't save game data!");
				yield break;
			}
		}
		yield break;
	}

	public void CreateSavedGameClient()
	{
		try
		{
			string text = Application.persistentDataPath;
			if (!this.gc.consoleVersion || this.gc.fakeConsole)
			{
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/"))
					{
						Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/");
					}
				}
				if (!Directory.Exists(text + "/CloudData/"))
				{
					Directory.CreateDirectory(text + "/CloudData/");
				}
				if (!Directory.Exists(text + "/CloudData/"))
				{
					Debug.LogError("Could not create directory");
					return;
				}
			}
			SaveGameData saveGameData = new SaveGameData();
			saveGameData.invalidate = true;
			string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				this.gc.consoleFunctions.SaveData(saveGameData, saveSlotText + "SavedGameClient");
			}
			else if (this.gc.usingUWP)
			{
				this.gc.uwpFunctions.SaveData(saveGameData, saveSlotText + "SavedGameClient");
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Create(text + "/CloudData/" + saveSlotText + "SavedGameClient.dat");
				binaryFormatter.Serialize(fileStream, saveGameData);
				fileStream.Close();
				this.gc.steamGog.CloudSave(text + "/CloudData/" + saveSlotText + "SavedGameClient.dat");
				if (this.gc.usingGDK)
				{
					this.gc.gdkFunctions.SaveData(saveGameData, saveSlotText + "SavedGameClient", binaryFormatter);
				}
			}
		}
		catch
		{
			Debug.LogError("Couldn't save game data!");
		}
	}

	public void IsValid(bool isMultiplayer, bool isClient)
	{
		this.gc = GameController.gameController;
		string text = "SavedGame";
		if (isMultiplayer)
		{
			if (isClient)
			{
				text = "SavedGameClient";
			}
			else
			{
				text = "SavedGameHost";
			}
		}
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.LoadData(saveSlotText + text, "IsValid", false);
			return;
		}
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.LoadData(saveSlotText + text, "IsValid", false);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.LoadData(saveSlotText + text, "IsValid", false);
			return;
		}
		string text2 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (File.Exists(string.Concat(new string[] { text2, "/CloudData/", saveSlotText, text, ".dat" })))
		{
			this.IsValid2(true, null, isMultiplayer, isClient);
			return;
		}
		this.IsValid2(false, null, isMultiplayer, isClient);
	}

	public void IsValid2(bool foundFile, object mySaveObject, bool isMultiplayer, bool isClient)
	{
		try
		{
			if (foundFile)
			{
				string text = "SavedGame";
				if (isMultiplayer)
				{
					if (isClient)
					{
						text = "SavedGameClient";
					}
					else
					{
						text = "SavedGameHost";
					}
				}
				SaveGameData saveGameData = null;
				string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					saveGameData = (SaveGameData)mySaveObject;
				}
				else
				{
					string text2 = Application.persistentDataPath;
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
					{
						text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(string.Concat(new string[] { text2, "/CloudData/", saveSlotText, text, ".dat" }), FileMode.Open);
					saveGameData = (SaveGameData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
				if (text == "SavedGameClient" && saveGameData != null)
				{
					this.myClientData = saveGameData;
				}
				if (isMultiplayer)
				{
					if (saveGameData.multiplayerMode)
					{
						this.isValidMultiplayerCheck = true;
					}
					else
					{
						this.isValidMultiplayerCheck = false;
					}
				}
				bool flag = false;
				if (!this.gc.dcContent)
				{
					try
					{
						for (int i = 0; i < saveGameData.agentName.Length; i++)
						{
							string text3 = saveGameData.agentName[i];
							if (text3 == "Guard" || text3 == "Guard2" || text3 == "Alien" || text3 == "Courier" || text3 == "Demolitionist" || text3 == "MechPilot" || text3 == "Bouncer")
							{
								flag = true;
							}
						}
					}
					catch
					{
					}
				}
				if (!saveGameData.invalidate && !flag)
				{
					if (isMultiplayer)
					{
						if (!isClient)
						{
							this.gc.menuGUI.onlineHostSaveValid = 2;
						}
						else
						{
							this.gc.menuGUI.onlineClientSaveValid = 2;
						}
					}
					else
					{
						this.gc.menuGUI.offlineSaveValid = 2;
					}
					return;
				}
			}
			if (isMultiplayer)
			{
				if (!isClient)
				{
					this.gc.menuGUI.onlineHostSaveValid = 1;
				}
				else
				{
					this.gc.menuGUI.onlineClientSaveValid = 1;
				}
			}
			else
			{
				this.gc.menuGUI.offlineSaveValid = 1;
			}
		}
		catch
		{
			Debug.LogError("Error in IsValid2");
			if (isMultiplayer)
			{
				if (!isClient)
				{
					this.gc.menuGUI.onlineHostSaveValid = 1;
				}
				else
				{
					this.gc.menuGUI.onlineClientSaveValid = 1;
				}
			}
			else
			{
				this.gc.menuGUI.offlineSaveValid = 1;
			}
		}
	}

	public void DepleteContinue()
	{
		if (!this.gc.levelEditing && !this.gc.wasLevelEditing)
		{
			string text = "SavedGame";
			if (this.gc.multiplayerMode)
			{
				text = "SavedGameHost";
			}
			string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				this.gc.consoleFunctions.LoadData(saveSlotText + text, "DepleteContinue", false);
				return;
			}
			if (this.gc.usingUWP)
			{
				this.gc.uwpFunctions.LoadData(saveSlotText + text, "DepleteContinue", false);
				return;
			}
			if (this.gc.usingGDK)
			{
				this.gc.gdkFunctions.LoadData(saveSlotText + text, "DepleteContinue", false);
				return;
			}
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (File.Exists(string.Concat(new string[] { text2, "/CloudData/", saveSlotText, text, ".dat" })))
			{
				this.DepleteContinue2(true, null);
				return;
			}
			this.DepleteContinue2(false, null);
		}
	}

	public void DepleteContinue2(bool foundFile, object mySaveObject)
	{
		if (foundFile)
		{
			string text = "SavedGame";
			if (this.gc.multiplayerMode)
			{
				text = "SavedGameHost";
			}
			string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
			SaveGameData saveGameData;
			if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
			{
				saveGameData = (SaveGameData)mySaveObject;
			}
			else
			{
				string text2 = Application.persistentDataPath;
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(string.Concat(new string[] { text2, "/CloudData/", saveSlotText, text, ".dat" }), FileMode.Open);
				saveGameData = (SaveGameData)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
			}
			saveGameData.continues--;
			if (saveGameData.continues == 0)
			{
				this.Invalidate(this.gc.multiplayerMode);
			}
			else if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				this.gc.consoleFunctions.SaveData(saveGameData, saveSlotText + text);
			}
			else if (this.gc.usingUWP)
			{
				this.gc.uwpFunctions.SaveData(saveGameData, saveSlotText + text);
			}
			else
			{
				string text3 = Application.persistentDataPath;
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text3 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				BinaryFormatter binaryFormatter2 = new BinaryFormatter();
				FileStream fileStream2 = File.Create(string.Concat(new string[] { text3, "/CloudData/", saveSlotText, text, ".dat" }));
				binaryFormatter2.Serialize(fileStream2, saveGameData);
				fileStream2.Close();
				this.gc.steamGog.CloudSave(string.Concat(new string[] { text3, "/CloudData/", saveSlotText, text, ".dat" }));
				if (this.gc.usingGDK)
				{
					this.gc.gdkFunctions.SaveData(saveGameData, saveSlotText + text, binaryFormatter2);
				}
			}
			this.depletedContinue = true;
			this.continuesAfterDepletion = saveGameData.continues;
			return;
		}
		this.Invalidate(this.gc.multiplayerMode);
	}

	public void Save()
	{
		if ((this.gc.serverPlayer || !this.gc.serverPlayer) && !this.gc.debugMode && !this.gc.levelEditing && !this.gc.wasLevelEditing)
		{
			try
			{
				bool flag = true;
				string text = Application.persistentDataPath;
				if (!this.gc.consoleVersion || this.gc.fakeConsole)
				{
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
					{
						text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
						if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/"))
						{
							Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/");
						}
					}
					if (!Directory.Exists(text + "/CloudData/"))
					{
						Directory.CreateDirectory(text + "/CloudData/");
					}
					if (!Directory.Exists(text + "/CloudData/"))
					{
						Debug.LogError("Could not create directory");
						flag = false;
					}
				}
				if (this.gc.playerAgent != null && this.gc.multiplayerMode && (this.gc.sessionData.agentName[this.gc.playerAgent.playerColor] == "" || this.gc.sessionData.agentName[this.gc.playerAgent.playerColor] == null || this.gc.sessionData.agentOriginalName[this.gc.playerAgent.playerColor] == "" || this.gc.sessionData.agentOriginalName[this.gc.playerAgent.playerColor] == null))
				{
					flag = false;
					Debug.LogError(string.Concat(new object[]
					{
						"Couldn't save data due to player not being ready: ",
						this.gc.playerAgent,
						" - ",
						this.gc.playerAgent.playerColor
					}));
				}
				if (flag)
				{
					SaveGameData saveGameData = new SaveGameData();
					saveGameData.invalidate = false;
					saveGameData.randomSeedLetter = this.gc.sessionData.randomSeedLetter;
					saveGameData.randomSeedNum = this.gc.sessionData.randomSeedNum;
					try
					{
						if (this.gc.serverPlayer)
						{
							saveGameData.gameCode = this.gc.sessionData.gameCode;
						}
						else
						{
							saveGameData.gameCode = this.gc.playerAgent.oma.gameCode;
						}
					}
					catch
					{
					}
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
					try
					{
						saveGameData.electronic = this.gc.sessionData.electronic;
					}
					catch
					{
					}
					try
					{
						saveGameData.bodyGuarded = this.gc.sessionData.bodyGuarded;
					}
					catch
					{
					}
					saveGameData.inhuman = this.gc.sessionData.inhuman;
					try
					{
						saveGameData.preventStatusEffects = this.gc.sessionData.preventStatusEffects;
					}
					catch
					{
					}
					try
					{
						saveGameData.preventsMindControl = this.gc.sessionData.preventsMindControl;
					}
					catch
					{
					}
					try
					{
						saveGameData.wontFlee = this.gc.sessionData.wontFlee;
					}
					catch
					{
					}
					try
					{
						saveGameData.mustFlee = this.gc.sessionData.mustFlee;
					}
					catch
					{
					}
					try
					{
						saveGameData.beast = this.gc.sessionData.beast;
					}
					catch
					{
					}
					saveGameData.enforcer = this.gc.sessionData.enforcer;
					try
					{
						saveGameData.firefighter = this.gc.sessionData.firefighter;
					}
					catch
					{
					}
					saveGameData.shirtless = this.gc.sessionData.shirtless;
					saveGameData.pantsless = this.gc.sessionData.pantsless;
					saveGameData.scary = this.gc.sessionData.scary;
					try
					{
						saveGameData.scary2 = this.gc.sessionData.scary2;
					}
					catch
					{
					}
					try
					{
						saveGameData.ownersNotHostile = this.gc.sessionData.ownersNotHostile;
					}
					catch
					{
					}
					try
					{
						saveGameData.bigCollider = this.gc.sessionData.bigCollider;
					}
					catch
					{
					}
					try
					{
						saveGameData.hasMindControl = this.gc.sessionData.hasMindControl;
					}
					catch
					{
					}
					try
					{
						saveGameData.bodyguardedWantsRevenge = this.gc.sessionData.bodyguardedWantsRevenge;
					}
					catch
					{
					}
					try
					{
						saveGameData.feelingLucky = this.gc.sessionData.feelingLucky;
						saveGameData.feelingUnlucky = this.gc.sessionData.feelingUnlucky;
					}
					catch
					{
					}
					saveGameData.confused = this.gc.sessionData.confused;
					try
					{
						saveGameData.diminutive = this.gc.sessionData.diminutive;
					}
					catch
					{
					}
					try
					{
						saveGameData.mechHealth = this.gc.sessionData.mechHealth;
					}
					catch
					{
					}
					saveGameData.upperCrusty = this.gc.sessionData.upperCrusty;
					try
					{
						saveGameData.aboveTheLaw = this.gc.sessionData.aboveTheLaw;
					}
					catch
					{
					}
					try
					{
						saveGameData.copsDontCare = this.gc.sessionData.copsDontCare;
					}
					catch
					{
					}
					try
					{
						saveGameData.superSpecialAbility = this.gc.sessionData.superSpecialAbility;
					}
					catch
					{
					}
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
					try
					{
						saveGameData.revenueAmount = this.gc.sessionData.revenueAmount;
					}
					catch
					{
					}
					try
					{
						saveGameData.investment = this.gc.sessionData.investment;
					}
					catch
					{
					}
					try
					{
						saveGameData.specialAbilityCount = this.gc.sessionData.specialAbilityCount;
					}
					catch
					{
					}
					try
					{
						saveGameData.levelsGained = this.gc.sessionData.levelsGained;
					}
					catch
					{
					}
					saveGameData.deathMethod = this.gc.sessionData.deathMethod;
					saveGameData.deathMethodItem = this.gc.sessionData.deathMethodItem;
					saveGameData.deathMethodObject = this.gc.sessionData.deathMethodObject;
					saveGameData.deathKiller = this.gc.sessionData.deathKiller;
					saveGameData.modMeleeSkill = this.gc.sessionData.modMeleeSkill;
					saveGameData.modGunSkill = this.gc.sessionData.modGunSkill;
					saveGameData.modToughness = this.gc.sessionData.modToughness;
					saveGameData.modVigilant = this.gc.sessionData.modVigilant;
					try
					{
						saveGameData.playerColor = this.gc.playerAgent.playerColor;
					}
					catch
					{
					}
					saveGameData.statusEffectList = new List<StatusEffectLight>[30];
					bool flag2 = false;
					for (int i = 0; i < this.gc.sessionData.statusEffectList.Length; i++)
					{
						saveGameData.statusEffectList[i] = new List<StatusEffectLight>();
						if (this.gc.sessionData.statusEffectList[i] != null)
						{
							for (int j = 0; j < this.gc.sessionData.statusEffectList[i].Count; j++)
							{
								StatusEffectLight statusEffectLight = this.GetStatusEffectLight(this.gc.sessionData.statusEffectList[i][j]);
								saveGameData.statusEffectList[i].Add(statusEffectLight);
								flag2 = true;
							}
						}
					}
					if (this.gc.multiplayerMode && !this.gc.serverPlayer && !flag2)
					{
						try
						{
							if (this.gc.playerAgent.statusEffects.StatusEffectList.Count > 0)
							{
								Debug.LogError("Save status effects fail-safe");
								saveGameData.statusEffectList[this.gc.playerAgent.playerColor] = new List<StatusEffectLight>();
								for (int k = 0; k < this.gc.playerAgent.statusEffects.StatusEffectList.Count; k++)
								{
									StatusEffectLight statusEffectLight2 = this.GetStatusEffectLight(this.gc.playerAgent.statusEffects.StatusEffectList[k]);
									saveGameData.statusEffectList[this.gc.playerAgent.playerColor].Add(statusEffectLight2);
								}
							}
						}
						catch
						{
							Debug.LogError("Save status effects data fail-safe error");
						}
					}
					saveGameData.invItemList = new List<InvItemLight>[30];
					bool flag3 = false;
					for (int l = 0; l < this.gc.sessionData.invItemList.Length; l++)
					{
						saveGameData.invItemList[l] = new List<InvItemLight>();
						if (this.gc.sessionData.invItemList[l] != null)
						{
							for (int m = 0; m < this.gc.sessionData.invItemList[l].Count; m++)
							{
								InvItemLight invItemLight = this.GetItemLight(this.gc.sessionData.invItemList[l][m]);
								if (!this.gc.serverPlayer && (invItemLight.questItem || invItemLight.invItemName == "Key" || invItemLight.invItemName == "KeyCard" || invItemLight.invItemName == "SafeCombination"))
								{
									invItemLight = new InvItemLight();
								}
								saveGameData.invItemList[l].Add(invItemLight);
								flag3 = true;
							}
						}
					}
					if (this.gc.multiplayerMode && !this.gc.serverPlayer && !flag3)
					{
						try
						{
							Debug.LogError("Save items fail-safe");
							saveGameData.invItemList[this.gc.playerAgent.playerColor] = new List<InvItemLight>();
							for (int n = 0; n < this.gc.playerAgent.inventory.InvItemList.Count; n++)
							{
								InvItemLight invItemLight2 = this.GetItemLight(this.gc.playerAgent.inventory.InvItemList[n]);
								if (!this.gc.serverPlayer && (invItemLight2.questItem || invItemLight2.invItemName == "Key" || invItemLight2.invItemName == "KeyCard" || invItemLight2.invItemName == "SafeCombination"))
								{
									invItemLight2 = new InvItemLight();
								}
								saveGameData.invItemList[this.gc.playerAgent.playerColor].Add(invItemLight2);
							}
						}
						catch
						{
							Debug.LogError("Save inventory data fail-safe error");
						}
					}
					saveGameData.traitList = new List<Trait>[30];
					bool flag4 = false;
					for (int num = 0; num < this.gc.sessionData.traitList.Length; num++)
					{
						saveGameData.traitList[num] = new List<Trait>();
						if (this.gc.sessionData.traitList[num] != null)
						{
							for (int num2 = 0; num2 < this.gc.sessionData.traitList[num].Count; num2++)
							{
								Trait trait = this.gc.sessionData.traitList[num][num2];
								saveGameData.traitList[num].Add(trait);
								flag4 = true;
							}
						}
					}
					if (this.gc.multiplayerMode && !this.gc.serverPlayer && !flag4)
					{
						try
						{
							if (this.gc.playerAgent.statusEffects.TraitList.Count > 0)
							{
								Debug.LogError("Save traits fail-safe");
								saveGameData.traitList[this.gc.playerAgent.playerColor] = new List<Trait>();
								for (int num3 = 0; num3 < this.gc.playerAgent.statusEffects.TraitList.Count; num3++)
								{
									Trait trait2 = this.gc.playerAgent.statusEffects.TraitList[num3];
									saveGameData.traitList[this.gc.playerAgent.playerColor].Add(trait2);
								}
							}
						}
						catch
						{
							Debug.LogError("Save traits data fail-safe error");
						}
					}
					try
					{
						saveGameData.shownTraits = new List<string>[30];
						for (int num4 = 0; num4 < this.gc.sessionData.shownTraits.Length; num4++)
						{
							saveGameData.shownTraits[num4] = new List<string>();
							if (this.gc.sessionData.shownTraits[num4] != null)
							{
								for (int num5 = 0; num5 < this.gc.sessionData.shownTraits[num4].Count; num5++)
								{
									string text2 = this.gc.sessionData.shownTraits[num4][num5];
									saveGameData.shownTraits[num4].Add(text2);
								}
							}
						}
					}
					catch
					{
						this.gc.sessionData.shownTraits = new List<string>[30];
						for (int num6 = 0; num6 < 30; num6++)
						{
							this.gc.sessionData.shownTraits[num6] = new List<string>();
						}
					}
					saveGameData.equippedWeapon = new InvItemLight[30];
					saveGameData.equippedSpecialAbility = new InvItemLight[30];
					saveGameData.equippedArmor = new InvItemLight[30];
					saveGameData.equippedArmorHead = new InvItemLight[30];
					saveGameData.defaultArmorHead = new InvItemLight[30];
					for (int num7 = 0; num7 < saveGameData.equippedWeapon.Length; num7++)
					{
						if (this.gc.sessionData.equippedWeapon[num7] != null)
						{
							saveGameData.equippedWeapon[num7] = this.GetItemLight(this.gc.sessionData.equippedWeapon[num7]);
						}
						if (this.gc.sessionData.equippedSpecialAbility[num7] != null)
						{
							saveGameData.equippedSpecialAbility[num7] = this.GetItemLight(this.gc.sessionData.equippedSpecialAbility[num7]);
						}
						if (this.gc.sessionData.equippedArmor[num7] != null)
						{
							saveGameData.equippedArmor[num7] = this.GetItemLight(this.gc.sessionData.equippedArmor[num7]);
						}
						if (this.gc.sessionData.equippedArmorHead[num7] != null)
						{
							saveGameData.equippedArmorHead[num7] = this.GetItemLight(this.gc.sessionData.equippedArmorHead[num7]);
						}
						if (this.gc.sessionData.defaultArmorHead[num7] != null)
						{
							saveGameData.defaultArmorHead[num7] = this.GetItemLight(this.gc.sessionData.defaultArmorHead[num7]);
						}
					}
					saveGameData.skillPoints = this.gc.sessionData.skillPoints;
					saveGameData.skillLevel = this.gc.sessionData.skillLevel;
					try
					{
						saveGameData.electionScore = this.gc.sessionData.electionScore;
					}
					catch
					{
					}
					try
					{
						saveGameData.electionBribedMob = this.gc.sessionData.electionBribedMob;
					}
					catch
					{
					}
					try
					{
						saveGameData.setInitialCategories = this.gc.sessionData.setInitialCategories;
						saveGameData.category1 = this.gc.sessionData.category1;
						saveGameData.category2 = this.gc.sessionData.category2;
						saveGameData.category3 = this.gc.sessionData.category3;
					}
					catch
					{
					}
					saveGameData.drankAlcoholicBeverages = this.gc.sessionData.drankAlcoholicBeverages;
					try
					{
						saveGameData.firesExtinguished = this.gc.sessionData.firesExtinguished;
					}
					catch
					{
					}
					saveGameData.usedOnlyFists = this.gc.sessionData.usedOnlyFists;
					saveGameData.bigQuest = this.gc.sessionData.bigQuest;
					saveGameData.bigQuestStatusGame = this.gc.sessionData.bigQuestStatusGame;
					saveGameData.bigQuestStatusTheme = this.gc.sessionData.bigQuestStatusTheme;
					saveGameData.bigQuestCountGame = this.gc.sessionData.bigQuestCountGame;
					saveGameData.bigQuestCountTheme = this.gc.sessionData.bigQuestCountTheme;
					saveGameData.gangbangersKilled = this.gc.sessionData.gangbangersKilled;
					saveGameData.gravestonesDestroyed = this.gc.sessionData.gravestonesDestroyed;
					try
					{
						saveGameData.timeTakenTotal = this.gc.sessionData.timeTakenTotal;
					}
					catch
					{
					}
					try
					{
						saveGameData.stockPrice = this.gc.sessionData.stockPrice;
						saveGameData.currentStockPrice = this.gc.sessionData.currentStockPrice;
					}
					catch
					{
					}
					saveGameData.skinColor = new Color32Light[30];
					saveGameData.hairColor = new Color32Light[30];
					saveGameData.facialHairColor = new Color32Light[30];
					saveGameData.bodyColor = new Color32Light[30];
					saveGameData.legsColor = new Color32Light[30];
					saveGameData.eyesColor = new Color32Light[30];
					for (int num8 = 0; num8 < saveGameData.skinColor.Length; num8++)
					{
						saveGameData.skinColor[num8] = this.GetColor32Light(this.gc.sessionData.skinColor[num8]);
						saveGameData.hairColor[num8] = this.GetColor32Light(this.gc.sessionData.hairColor[num8]);
						saveGameData.facialHairColor[num8] = this.GetColor32Light(this.gc.sessionData.facialHairColor[num8]);
						saveGameData.bodyColor[num8] = this.GetColor32Light(this.gc.sessionData.bodyColor[num8]);
						saveGameData.legsColor[num8] = this.GetColor32Light(this.gc.sessionData.legsColor[num8]);
						saveGameData.eyesColor[num8] = this.GetColor32Light(this.gc.sessionData.eyesColor[num8]);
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
					try
					{
						foreach (KeyValuePair<string, RandomList> keyValuePair in this.gc.sessionData.randomListTable)
						{
							saveGameData.randomListTableKeys.Add(keyValuePair.Key);
							saveGameData.randomListTableObjects.Add(keyValuePair.Value);
						}
					}
					catch
					{
						Debug.LogError("Couldn't Save rand data");
					}
					try
					{
						foreach (KeyValuePair<string, RandomList> keyValuePair2 in this.gc.sessionData.randomListTableStatic)
						{
							saveGameData.randomListTableStaticKeys.Add(keyValuePair2.Key);
							saveGameData.randomListTableStaticObjects.Add(keyValuePair2.Value);
						}
					}
					catch
					{
						Debug.LogError("Couldn't Save rand data 2");
					}
					saveGameData.coopMode = this.gc.sessionDataBig.coopMode;
					saveGameData.fourPlayerMode = this.gc.sessionDataBig.fourPlayerMode;
					saveGameData.threePlayer = this.gc.sessionDataBig.threePlayer;
					saveGameData.multiplayerMode = this.gc.sessionDataBig.multiplayerMode;
					if (!this.gc.serverPlayer && this.gc.finishedLevel)
					{
						saveGameData.curLevel = this.gc.sessionDataBig.curLevel + 1;
						try
						{
							saveGameData.curLevelActual = this.gc.sessionDataBig.curLevelActual + 1;
							goto IL_181F;
						}
						catch
						{
							goto IL_181F;
						}
					}
					saveGameData.curLevel = this.gc.sessionDataBig.curLevel;
					try
					{
						saveGameData.curLevelActual = this.gc.sessionDataBig.curLevelActual;
					}
					catch
					{
					}
					IL_181F:
					saveGameData.curLevelEndless = this.gc.sessionDataBig.curLevelEndless;
					saveGameData.didCanalHoles = this.gc.sessionData.didCanalHoles;
					saveGameData.levelTheme = this.gc.levelTheme;
					try
					{
						saveGameData.useCustomLevelChunks = this.gc.sessionDataBig.useCustomLevelChunks;
					}
					catch
					{
					}
					if (this.gc.customCampaign)
					{
						try
						{
							saveGameData.campaignName = this.gc.loadLevel.customCampaign.campaignName;
							goto IL_18B5;
						}
						catch
						{
							goto IL_18B5;
						}
					}
					try
					{
						saveGameData.campaignName = "";
					}
					catch
					{
					}
					IL_18B5:
					saveGameData.chunkPackNames = new List<string>();
					if (this.gc.sessionDataBig.useCustomLevelChunks)
					{
						try
						{
							for (int num9 = 0; num9 < this.gc.loadLevel.chunkPacks.Count; num9++)
							{
								saveGameData.chunkPackNames.Add(this.gc.loadLevel.chunkPacks[num9].chunkPackName);
							}
							goto IL_1933;
						}
						catch
						{
							goto IL_1933;
						}
					}
					try
					{
						saveGameData.chunkPackNames.Clear();
					}
					catch
					{
					}
					IL_1933:
					try
					{
						saveGameData.useOnlyChunkPackChunks = this.gc.sessionDataBig.useOnlyChunkPackChunks;
					}
					catch
					{
					}
					saveGameData.continues = this.gc.sessionData.continues;
					string text3 = "SavedGame";
					if (this.gc.multiplayerMode)
					{
						if (this.gc.serverPlayer)
						{
							text3 = "SavedGameHost";
						}
						else
						{
							text3 = "SavedGameClient";
							this.myClientData = saveGameData;
						}
					}
					string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
					if (this.gc.consoleVersion && !this.gc.fakeConsole)
					{
						this.gc.consoleFunctions.SaveData(saveGameData, saveSlotText + text3);
					}
					else if (this.gc.usingUWP)
					{
						this.gc.uwpFunctions.SaveData(saveGameData, saveSlotText + text3);
					}
					else
					{
						if (this.gc.usingUWP)
						{
							BinaryFormatter binaryFormatter = new BinaryFormatter();
							FileStream fileStream = File.Create(string.Concat(new string[] { text, "/CloudData/", saveSlotText, text3, ".dat" }));
							binaryFormatter.Serialize(fileStream, saveGameData);
							fileStream.Close();
						}
						else
						{
							BinaryFormatter binaryFormatter2 = new BinaryFormatter();
							FileStream fileStream2 = File.Create(text + "/CloudData/Temp.dat");
							if (!File.Exists(string.Concat(new string[] { text, "/CloudData/", saveSlotText, text3, ".dat" })))
							{
								File.Create(string.Concat(new string[] { text, "/CloudData/", saveSlotText, text3, ".dat" }));
							}
							binaryFormatter2.Serialize(fileStream2, saveGameData);
							fileStream2.Close();
							File.Replace(text + "/CloudData/Temp.dat", string.Concat(new string[] { text, "/CloudData/", saveSlotText, text3, ".dat" }), string.Concat(new string[] { text, "/BackupData/", saveSlotText, "Backup", text3, ".dat" }));
							if (this.gc.usingGDK)
							{
								this.gc.gdkFunctions.SaveData(saveGameData, saveSlotText + text3, binaryFormatter2);
							}
						}
						base.StartCoroutine(this.BackupSavedGame(text, saveSlotText, saveGameData, text3));
						this.gc.steamGog.CloudSave(string.Concat(new string[] { text, "/CloudData/", saveSlotText, text3, ".dat" }));
					}
				}
			}
			catch
			{
				Debug.LogError("Couldn't save game data!");
			}
		}
	}

	private IEnumerator BackupSavedGame(string myDataPath, string saveSlot, SaveGameData data, string saveName)
	{
		yield return new WaitForSeconds(1.5f);
		if (this.gc.usingUWP)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Create(string.Concat(new string[] { myDataPath, "/BackupData/", saveSlot, "Backup", saveName, ".dat" }));
			binaryFormatter.Serialize(fileStream, data);
			fileStream.Close();
		}
		else
		{
			BinaryFormatter binaryFormatter2 = new BinaryFormatter();
			FileStream fileStream2 = File.Create(myDataPath + "/BackupData/Temp.dat");
			binaryFormatter2.Serialize(fileStream2, data);
			fileStream2.Close();
			File.Replace(myDataPath + "/BackupData/Temp.dat", string.Concat(new string[] { myDataPath, "/BackupData/", saveSlot, "Backup", saveName, ".dat" }), string.Concat(new string[] { myDataPath, "/BackupData/", saveSlot, "Backup", saveName, "2.dat" }));
		}
		yield break;
	}

	public void Load(bool secondTry, bool isMultiplayer)
	{
		this.gc = GameController.gameController;
		string text = "SavedGame";
		if (isMultiplayer)
		{
			text = "SavedGameHost";
		}
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		string text2 = "/CloudData/" + saveSlotText + text + ".dat";
		if (secondTry)
		{
			text2 = string.Concat(new string[] { "/BackupData/", saveSlotText, "Backup", text, "2.dat" });
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.LoadData(saveSlotText + text, "Load", secondTry);
			return;
		}
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.LoadData(saveSlotText + text, "Load", secondTry);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.LoadData(saveSlotText + text, "Load", secondTry);
			return;
		}
		string text3 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text3 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (File.Exists(text3 + text2))
		{
			this.Load2(secondTry, true, null, isMultiplayer);
			return;
		}
		this.Load2(secondTry, false, null, isMultiplayer);
	}

	public void Load2(bool secondTry, bool foundFile, object mySaveObject, bool isMultiplayer)
	{
		this.gc = GameController.gameController;
		string text = "SavedGame";
		if (isMultiplayer)
		{
			text = "SavedGameHost";
		}
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		string text2 = "/CloudData/" + saveSlotText + text + ".dat";
		if (secondTry)
		{
			text2 = string.Concat(new string[] { "/BackupData/", saveSlotText, "Backup", text, "2.dat" });
		}
		if (foundFile)
		{
			FileStream fileStream = null;
			try
			{
				SaveGameData saveGameData = null;
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					saveGameData = (SaveGameData)mySaveObject;
				}
				else
				{
					string text3 = Application.persistentDataPath;
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
					{
						text3 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text3 + text2, FileMode.Open);
					saveGameData = (SaveGameData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
				this.gc.sessionData.randomSeedLetter = saveGameData.randomSeedLetter;
				this.gc.sessionData.randomSeedNum = saveGameData.randomSeedNum;
				try
				{
					this.gc.sessionData.gameCode = saveGameData.gameCode;
				}
				catch
				{
				}
				this.gc.sessionData.filled = saveGameData.filled;
				this.gc.sessionData.agentName = saveGameData.agentName;
				this.gc.sessionData.agentOriginalName = saveGameData.agentOriginalName;
				this.gc.sessionData.gender = saveGameData.gender;
				this.gc.sessionData.firstName = saveGameData.firstName;
				this.gc.sessionData.lastName = saveGameData.lastName;
				this.gc.sessionData.health = saveGameData.health;
				try
				{
					if (isMultiplayer && this.gc.sessionData.health[1] == 0f)
					{
						this.gc.sessionData.health[1] = 1f;
					}
				}
				catch
				{
				}
				this.gc.sessionData.healthMax = saveGameData.healthMax;
				this.gc.sessionData.health = saveGameData.health;
				this.gc.sessionData.ghost = saveGameData.ghost;
				try
				{
					if (isMultiplayer)
					{
						this.gc.sessionData.ghost[1] = false;
					}
				}
				catch
				{
				}
				this.gc.sessionData.zombified = saveGameData.zombified;
				this.gc.sessionData.loud = saveGameData.loud;
				this.gc.sessionData.shapeShifter = saveGameData.shapeShifter;
				try
				{
					this.gc.sessionData.electronic = saveGameData.electronic;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.bodyGuarded = saveGameData.bodyGuarded;
				}
				catch
				{
				}
				this.gc.sessionData.inhuman = saveGameData.inhuman;
				try
				{
					this.gc.sessionData.preventStatusEffects = saveGameData.preventStatusEffects;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.preventsMindControl = saveGameData.preventsMindControl;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.wontFlee = saveGameData.wontFlee;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.mustFlee = saveGameData.mustFlee;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.beast = saveGameData.beast;
				}
				catch
				{
				}
				this.gc.sessionData.enforcer = saveGameData.enforcer;
				try
				{
					this.gc.sessionData.firefighter = saveGameData.firefighter;
				}
				catch
				{
				}
				this.gc.sessionData.shirtless = saveGameData.shirtless;
				this.gc.sessionData.pantsless = saveGameData.pantsless;
				this.gc.sessionData.scary = saveGameData.scary;
				try
				{
					this.gc.sessionData.scary2 = saveGameData.scary2;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.ownersNotHostile = saveGameData.ownersNotHostile;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.bigCollider = saveGameData.bigCollider;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.hasMindControl = saveGameData.hasMindControl;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.bodyguardedWantsRevenge = saveGameData.bodyguardedWantsRevenge;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.feelingLucky = saveGameData.feelingLucky;
					this.gc.sessionData.feelingUnlucky = saveGameData.feelingUnlucky;
				}
				catch
				{
				}
				this.gc.sessionData.confused = saveGameData.confused;
				try
				{
					this.gc.sessionData.diminutive = saveGameData.diminutive;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.mechHealth = saveGameData.mechHealth;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.upperCrusty = saveGameData.upperCrusty;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.aboveTheLaw = saveGameData.aboveTheLaw;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.copsDontCare = saveGameData.copsDontCare;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.superSpecialAbility = saveGameData.superSpecialAbility;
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
				try
				{
					this.gc.sessionData.revenueAmount = saveGameData.revenueAmount;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.investment = saveGameData.investment;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.specialAbilityCount = saveGameData.specialAbilityCount;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.levelsGained = saveGameData.levelsGained;
				}
				catch
				{
				}
				this.gc.sessionData.deathMethod = saveGameData.deathMethod;
				this.gc.sessionData.deathMethodItem = saveGameData.deathMethodItem;
				this.gc.sessionData.deathMethodObject = saveGameData.deathMethodObject;
				this.gc.sessionData.deathKiller = saveGameData.deathKiller;
				this.gc.sessionData.modMeleeSkill = saveGameData.modMeleeSkill;
				this.gc.sessionData.modGunSkill = saveGameData.modGunSkill;
				this.gc.sessionData.modToughness = saveGameData.modToughness;
				this.gc.sessionData.modVigilant = saveGameData.modVigilant;
				try
				{
					this.gc.loadedPlayerColor = saveGameData.playerColor;
				}
				catch
				{
				}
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
				for (int m = 0; m < saveGameData.traitList.Length; m++)
				{
					this.gc.sessionData.traitList[m] = new List<Trait>();
					if (saveGameData.traitList[m] != null)
					{
						for (int n = 0; n < saveGameData.traitList[m].Count; n++)
						{
							Trait trait = saveGameData.traitList[m][n];
							this.gc.sessionData.traitList[m].Add(trait);
						}
					}
				}
				try
				{
					for (int num = 0; num < saveGameData.shownTraits.Length; num++)
					{
						this.gc.sessionData.shownTraits[num] = new List<string>();
						if (saveGameData.shownTraits[num] != null)
						{
							for (int num2 = 0; num2 < saveGameData.shownTraits[num].Count; num2++)
							{
								string text4 = saveGameData.shownTraits[num][num2];
								this.gc.sessionData.shownTraits[num].Add(text4);
							}
						}
					}
				}
				catch
				{
					this.gc.sessionData.shownTraits = new List<string>[30];
					for (int num3 = 0; num3 < 30; num3++)
					{
						this.gc.sessionData.shownTraits[num3] = new List<string>();
					}
				}
				this.gc.sessionData.equippedWeapon = new InvItem[30];
				this.gc.sessionData.equippedSpecialAbility = new InvItem[30];
				this.gc.sessionData.equippedArmor = new InvItem[30];
				this.gc.sessionData.equippedArmorHead = new InvItem[30];
				this.gc.sessionData.defaultArmorHead = new InvItem[30];
				for (int num4 = 0; num4 < this.gc.sessionData.equippedWeapon.Length; num4++)
				{
					if (saveGameData.equippedWeapon[num4] != null)
					{
						this.gc.sessionData.equippedWeapon[num4] = this.GetItem(saveGameData.equippedWeapon[num4]);
					}
					if (saveGameData.equippedSpecialAbility[num4] != null)
					{
						this.gc.sessionData.equippedSpecialAbility[num4] = this.GetItem(saveGameData.equippedSpecialAbility[num4]);
					}
					if (saveGameData.equippedArmor[num4] != null)
					{
						this.gc.sessionData.equippedArmor[num4] = this.GetItem(saveGameData.equippedArmor[num4]);
					}
					if (saveGameData.equippedArmorHead[num4] != null)
					{
						this.gc.sessionData.equippedArmorHead[num4] = this.GetItem(saveGameData.equippedArmorHead[num4]);
					}
					if (saveGameData.defaultArmorHead[num4] != null)
					{
						this.gc.sessionData.defaultArmorHead[num4] = this.GetItem(saveGameData.defaultArmorHead[num4]);
					}
				}
				this.gc.sessionData.skillPoints = saveGameData.skillPoints;
				this.gc.sessionData.skillLevel = saveGameData.skillLevel;
				try
				{
					this.gc.sessionData.electionScore = saveGameData.electionScore;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.electionBribedMob = saveGameData.electionBribedMob;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.setInitialCategories = saveGameData.setInitialCategories;
					this.gc.sessionData.category1 = saveGameData.category1;
					this.gc.sessionData.category2 = saveGameData.category2;
					this.gc.sessionData.category3 = saveGameData.category3;
				}
				catch
				{
				}
				this.gc.sessionData.drankAlcoholicBeverages = saveGameData.drankAlcoholicBeverages;
				try
				{
					this.gc.sessionData.firesExtinguished = saveGameData.firesExtinguished;
				}
				catch
				{
				}
				this.gc.sessionData.usedOnlyFists = saveGameData.usedOnlyFists;
				this.gc.sessionData.bigQuest = saveGameData.bigQuest;
				this.gc.sessionData.bigQuestStatusGame = saveGameData.bigQuestStatusGame;
				this.gc.sessionData.bigQuestStatusTheme = saveGameData.bigQuestStatusTheme;
				this.gc.sessionData.bigQuestCountGame = saveGameData.bigQuestCountGame;
				this.gc.sessionData.bigQuestCountTheme = saveGameData.bigQuestCountTheme;
				this.gc.sessionData.gangbangersKilled = saveGameData.gangbangersKilled;
				this.gc.sessionData.gravestonesDestroyed = saveGameData.gravestonesDestroyed;
				try
				{
					this.gc.sessionData.timeTakenTotal = saveGameData.timeTakenTotal;
				}
				catch
				{
				}
				try
				{
					this.gc.sessionData.stockPrice = saveGameData.stockPrice;
					this.gc.sessionData.currentStockPrice = saveGameData.currentStockPrice;
				}
				catch
				{
				}
				this.gc.sessionData.skinColor = new Color32[30];
				this.gc.sessionData.hairColor = new Color32[30];
				this.gc.sessionData.facialHairColor = new Color32[30];
				this.gc.sessionData.bodyColor = new Color32[30];
				this.gc.sessionData.legsColor = new Color32[30];
				this.gc.sessionData.eyesColor = new Color32[30];
				for (int num5 = 0; num5 < this.gc.sessionData.skinColor.Length; num5++)
				{
					if (saveGameData.skinColor[num5] != null)
					{
						this.gc.sessionData.skinColor[num5] = this.GetColor32(saveGameData.skinColor[num5]);
					}
					if (saveGameData.hairColor[num5] != null)
					{
						this.gc.sessionData.hairColor[num5] = this.GetColor32(saveGameData.hairColor[num5]);
					}
					if (saveGameData.facialHairColor[num5] != null)
					{
						this.gc.sessionData.facialHairColor[num5] = this.GetColor32(saveGameData.facialHairColor[num5]);
					}
					if (saveGameData.bodyColor[num5] != null)
					{
						this.gc.sessionData.bodyColor[num5] = this.GetColor32(saveGameData.bodyColor[num5]);
					}
					if (saveGameData.legsColor[num5] != null)
					{
						this.gc.sessionData.legsColor[num5] = this.GetColor32(saveGameData.legsColor[num5]);
					}
					if (saveGameData.eyesColor[num5] != null)
					{
						this.gc.sessionData.eyesColor[num5] = this.GetColor32(saveGameData.eyesColor[num5]);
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
				this.gc.challenges = this.gc.sessionDataBig.challenges;
				this.gc.originalChallenges = this.gc.sessionDataBig.originalChallenges;
				this.gc.SetDailyRunText();
				try
				{
					this.gc.sessionData.randomListTable.Clear();
					for (int num6 = 0; num6 < saveGameData.randomListTableKeys.Count; num6++)
					{
						this.gc.sessionData.randomListTable.Add(saveGameData.randomListTableKeys[num6], saveGameData.randomListTableObjects[num6]);
					}
				}
				catch
				{
					Debug.LogError("Couldn't Load rand data");
				}
				try
				{
					this.gc.sessionData.randomListTableStatic.Clear();
					for (int num7 = 0; num7 < saveGameData.randomListTableStaticKeys.Count; num7++)
					{
						this.gc.sessionData.randomListTableStatic.Add(saveGameData.randomListTableStaticKeys[num7], saveGameData.randomListTableStaticObjects[num7]);
					}
				}
				catch
				{
					Debug.LogError("Couldn't Load rand data 2");
				}
				this.gc.sessionDataBig.coopMode = saveGameData.coopMode;
				this.gc.sessionDataBig.fourPlayerMode = saveGameData.fourPlayerMode;
				this.gc.sessionDataBig.threePlayer = saveGameData.threePlayer;
				this.gc.sessionDataBig.multiplayerMode = saveGameData.multiplayerMode;
				this.gc.sessionDataBig.curLevel = saveGameData.curLevel;
				Debug.Log("CURLEVEL_20: " + this.gc.sessionDataBig.curLevel);
				this.gc.sessionDataBig.curLevelEndless = saveGameData.curLevelEndless;
				try
				{
					this.gc.sessionDataBig.curLevelActual = saveGameData.curLevelActual;
				}
				catch
				{
				}
				this.gc.sessionData.didCanalHoles = saveGameData.didCanalHoles;
				this.gc.sessionData.levelTheme = saveGameData.levelTheme;
				try
				{
					this.gc.sessionDataBig.useCustomLevelChunks = saveGameData.useCustomLevelChunks;
				}
				catch
				{
				}
				try
				{
					if (saveGameData.campaignName != "" && saveGameData.campaignName != null)
					{
						this.gc.customLevel = true;
						this.gc.customCampaign = true;
						string text5 = Application.persistentDataPath;
						if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
						{
							text5 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
						}
						string text6 = "/Campaigns/";
						string text7 = string.Concat(new string[] { text5, text6, saveGameData.campaignName, "/", saveGameData.campaignName, ".dat" });
						if (!File.Exists(text7))
						{
							text6 = "/CampaignDownloads/";
							text7 = string.Concat(new string[] { text5, text6, saveGameData.campaignName, "/", saveGameData.campaignName, ".dat" });
						}
						if (File.Exists(text7))
						{
							BinaryFormatter binaryFormatter2 = new BinaryFormatter();
							FileStream fileStream2 = File.Open(text7, FileMode.Open);
							CampaignData campaignData = (CampaignData)binaryFormatter2.Deserialize(fileStream2);
							fileStream2.Close();
							this.gc.loadLevel.customCampaign = campaignData;
							if (isMultiplayer)
							{
								this.gc.sessionDataBig.multCampaignData = campaignData;
							}
							try
							{
								if (campaignData.chunkPackToCampaignList.Count > 0)
								{
									this.gc.sessionDataBig.useCustomLevelChunks = true;
									if (campaignData.useOnlyChunkPacks)
									{
										this.gc.sessionDataBig.useOnlyChunkPackChunks = true;
									}
									this.gc.loadLevel.chunkPacks = campaignData.chunkPackToCampaignList;
								}
							}
							catch
							{
							}
							Debug.Log(string.Concat(new object[]
							{
								"LOADED CUSTOM CAMPAIGN: ",
								this.gc.loadLevel.customCampaign.campaignName,
								" - ",
								this.gc.loadLevel.customCampaign.levelList.Count
							}));
						}
					}
				}
				catch
				{
					Debug.LogError("Couldn't load custom campaign");
				}
				foreach (string text8 in saveGameData.chunkPackNames)
				{
					try
					{
						if (text8 != "" && text8 != null)
						{
							this.gc.sessionDataBig.useCustomLevelChunks = true;
							string text9 = Application.persistentDataPath;
							if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
							{
								text9 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
							}
							string text10 = "/ChunkPacks/";
							string text11 = string.Concat(new string[] { text9, text10, text8, "/", text8, ".dat" });
							if (!File.Exists(text11))
							{
								text10 = "/ChunkPackDownloads/";
								text11 = string.Concat(new string[] { text9, text10, text8, "/", text8, ".dat" });
							}
							if (File.Exists(text11))
							{
								BinaryFormatter binaryFormatter3 = new BinaryFormatter();
								FileStream fileStream3 = File.Open(text11, FileMode.Open);
								ChunkPackData chunkPackData = (ChunkPackData)binaryFormatter3.Deserialize(fileStream3);
								fileStream3.Close();
								this.gc.loadLevel.chunkPacks.Add(chunkPackData);
								if (isMultiplayer)
								{
									if (this.gc.sessionDataBig.multChunkPackData == null)
									{
										this.gc.sessionDataBig.multChunkPackData = new List<ChunkPackData>();
									}
									this.gc.sessionDataBig.multChunkPackData.Add(chunkPackData);
								}
								Debug.Log(string.Concat(new object[]
								{
									"LOADED CHUNK PACK: ",
									chunkPackData.chunkPackName,
									" - ",
									chunkPackData.chunkList.Count
								}));
							}
						}
					}
					catch
					{
						Debug.LogError("Couldn't load ChunkPack: " + text8);
					}
				}
				try
				{
					this.gc.sessionDataBig.useOnlyChunkPackChunks = saveGameData.useOnlyChunkPackChunks;
				}
				catch
				{
				}
				this.gc.sessionData.continues = saveGameData.continues;
				this.loadedGame = true;
				this.loadingSavedGame = true;
				return;
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load SavedGame, Trying Backup");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text2, text + ".dat", saveSlotText);
					this.Load(true, isMultiplayer);
				}
				else
				{
					Debug.LogError("Failed to Load Saved Game!");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text2, text + "2.dat", saveSlotText);
				}
				return;
			}
		}
		if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
		{
			Debug.Log("Failed to Load SavedGame (File Not Found), Trying Backup");
			this.Load(true, isMultiplayer);
		}
	}

	public void LoadClient(bool secondTry)
	{
		this.LoadClient3();
	}

	public void LoadClient2(bool secondTry, bool foundFile, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		string text = "/CloudData/" + saveSlotText + "SavedGameClient.dat";
		if (secondTry)
		{
			text = "/BackupData/" + saveSlotText + "BackupSavedGameClient2.dat";
		}
		if (foundFile)
		{
			FileStream fileStream = null;
			try
			{
				SaveGameData saveGameData;
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					saveGameData = (SaveGameData)mySaveObject;
				}
				else
				{
					string text2 = Application.persistentDataPath;
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
					{
						text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text2 + text, FileMode.Open);
					saveGameData = (SaveGameData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
				this.myClientData = saveGameData;
				return;
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load SavedGameClient, Trying Backup");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text, "SavedGameClient.dat", saveSlotText);
					this.LoadClient(true);
				}
				else
				{
					Debug.LogError("Failed to Load Saved Game!");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text, "BackupSavedGameClient2.dat", saveSlotText);
				}
				return;
			}
		}
		if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
		{
			Debug.LogError("Failed to Load SavedGameClient (File Not Found), Trying Backup");
			this.LoadClient(true);
		}
	}

	public void LoadClient3()
	{
		SaveGameData saveGameData = this.myClientData;
		this.gc.loadedPlayerColor = saveGameData.playerColor;
		int playerColor = this.gc.playerAgent.playerColor;
		int loadedPlayerColor = this.gc.loadedPlayerColor;
		this.gc.loadedClientData = true;
		bool flag = true;
		if (saveGameData.gameCode != this.gc.playerAgent.oma.gameCode || saveGameData.agentName[loadedPlayerColor] == "" || saveGameData.agentName[loadedPlayerColor] == null || saveGameData.agentOriginalName[loadedPlayerColor] == "" || saveGameData.agentOriginalName[loadedPlayerColor] == null)
		{
			this.gc.clientRestoringCharacter = false;
			this.gc.clientRestoringCharacterFail = true;
			flag = false;
		}
		if (flag)
		{
			Debug.Log(string.Concat(new object[]
			{
				"FILLLLEEEEEEEEEED: ",
				saveGameData.filled[loadedPlayerColor].ToString(),
				" - ",
				playerColor
			}));
			this.gc.sessionDataBig.restoringClientGame = true;
			this.gc.sessionData.filled[playerColor] = saveGameData.filled[loadedPlayerColor];
			this.gc.sessionData.agentName[playerColor] = saveGameData.agentName[loadedPlayerColor];
			this.gc.sessionData.agentOriginalName[playerColor] = saveGameData.agentOriginalName[loadedPlayerColor];
			this.gc.sessionData.gender[playerColor] = saveGameData.gender[loadedPlayerColor];
			this.gc.sessionData.firstName[playerColor] = saveGameData.firstName[loadedPlayerColor];
			this.gc.sessionData.lastName[playerColor] = saveGameData.lastName[loadedPlayerColor];
			this.gc.sessionData.health[playerColor] = saveGameData.health[loadedPlayerColor];
			this.gc.sessionData.healthMax[playerColor] = saveGameData.healthMax[loadedPlayerColor];
			this.gc.sessionData.health[playerColor] = saveGameData.health[loadedPlayerColor];
			this.gc.sessionData.ghost[playerColor] = saveGameData.ghost[loadedPlayerColor];
			this.gc.sessionData.zombified[playerColor] = saveGameData.zombified[loadedPlayerColor];
			this.gc.sessionData.loud[playerColor] = saveGameData.loud[loadedPlayerColor];
			this.gc.sessionData.shapeShifter[playerColor] = saveGameData.shapeShifter[loadedPlayerColor];
			try
			{
				this.gc.sessionData.electronic[playerColor] = saveGameData.electronic[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.bodyGuarded[playerColor] = saveGameData.bodyGuarded[loadedPlayerColor];
			}
			catch
			{
			}
			this.gc.sessionData.inhuman[playerColor] = saveGameData.inhuman[loadedPlayerColor];
			try
			{
				this.gc.sessionData.preventStatusEffects[playerColor] = saveGameData.preventStatusEffects[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.preventsMindControl[playerColor] = saveGameData.preventsMindControl[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.wontFlee[playerColor] = saveGameData.wontFlee[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.mustFlee[playerColor] = saveGameData.mustFlee[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.beast[playerColor] = saveGameData.beast[loadedPlayerColor];
			}
			catch
			{
			}
			this.gc.sessionData.enforcer[playerColor] = saveGameData.enforcer[loadedPlayerColor];
			try
			{
				this.gc.sessionData.firefighter[playerColor] = saveGameData.firefighter[loadedPlayerColor];
			}
			catch
			{
			}
			this.gc.sessionData.shirtless[playerColor] = saveGameData.shirtless[loadedPlayerColor];
			this.gc.sessionData.pantsless[playerColor] = saveGameData.pantsless[loadedPlayerColor];
			this.gc.sessionData.scary[playerColor] = saveGameData.scary[loadedPlayerColor];
			try
			{
				this.gc.sessionData.scary2[playerColor] = saveGameData.scary2[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.ownersNotHostile[playerColor] = saveGameData.ownersNotHostile[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.bigCollider[playerColor] = saveGameData.bigCollider[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.hasMindControl[playerColor] = saveGameData.hasMindControl[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.bodyguardedWantsRevenge[playerColor] = saveGameData.bodyguardedWantsRevenge[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.feelingLucky[playerColor] = saveGameData.feelingLucky[loadedPlayerColor];
				this.gc.sessionData.feelingUnlucky[playerColor] = saveGameData.feelingUnlucky[loadedPlayerColor];
			}
			catch
			{
			}
			this.gc.sessionData.confused[playerColor] = saveGameData.confused[loadedPlayerColor];
			try
			{
				this.gc.sessionData.diminutive[playerColor] = saveGameData.diminutive[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.mechHealth[playerColor] = saveGameData.mechHealth[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.upperCrusty[playerColor] = saveGameData.upperCrusty[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.aboveTheLaw[playerColor] = saveGameData.aboveTheLaw[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.copsDontCare[playerColor] = saveGameData.copsDontCare[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.superSpecialAbility[playerColor] = saveGameData.superSpecialAbility[loadedPlayerColor];
			}
			catch
			{
			}
			this.gc.sessionData.hardToSeeFromDistance[playerColor] = saveGameData.hardToSeeFromDistance[loadedPlayerColor];
			this.gc.sessionData.timeSinceLastTookDrugs[playerColor] = saveGameData.timeSinceLastTookDrugs[loadedPlayerColor];
			this.gc.sessionData.enduranceStatDefault[playerColor] = saveGameData.enduranceStatDefault[loadedPlayerColor];
			this.gc.sessionData.enduranceStatMod[playerColor] = saveGameData.enduranceStatMod[loadedPlayerColor];
			this.gc.sessionData.speedMax[playerColor] = saveGameData.speedMax[loadedPlayerColor];
			this.gc.sessionData.speedStatDefault[playerColor] = saveGameData.speedStatDefault[loadedPlayerColor];
			this.gc.sessionData.speedStatMod[playerColor] = saveGameData.speedStatMod[loadedPlayerColor];
			this.gc.sessionData.strength[playerColor] = saveGameData.strength[loadedPlayerColor];
			this.gc.sessionData.strengthMax[playerColor] = saveGameData.strengthMax[loadedPlayerColor];
			this.gc.sessionData.strengthStatDefault[playerColor] = saveGameData.strengthStatDefault[loadedPlayerColor];
			this.gc.sessionData.strengthStatMod[playerColor] = saveGameData.strengthStatMod[loadedPlayerColor];
			this.gc.sessionData.accuracyStatDefault[playerColor] = saveGameData.accuracyStatDefault[loadedPlayerColor];
			this.gc.sessionData.accuracyStatMod[playerColor] = saveGameData.accuracyStatMod[loadedPlayerColor];
			this.gc.sessionData.critChance[playerColor] = saveGameData.critChance[loadedPlayerColor];
			this.gc.sessionData.employerNum[playerColor] = saveGameData.employerNum[loadedPlayerColor];
			this.gc.sessionData.debtAmount[playerColor] = saveGameData.debtAmount[loadedPlayerColor];
			try
			{
				this.gc.sessionData.investment[playerColor] = saveGameData.investment[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.specialAbilityCount[playerColor] = saveGameData.specialAbilityCount[loadedPlayerColor];
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.levelsGained[playerColor] = saveGameData.levelsGained[loadedPlayerColor];
			}
			catch
			{
			}
			this.gc.sessionData.deathMethod[playerColor] = saveGameData.deathMethod[loadedPlayerColor];
			this.gc.sessionData.deathMethodItem[playerColor] = saveGameData.deathMethodItem[loadedPlayerColor];
			this.gc.sessionData.deathMethodObject[playerColor] = saveGameData.deathMethodObject[loadedPlayerColor];
			this.gc.sessionData.deathKiller[playerColor] = saveGameData.deathKiller[loadedPlayerColor];
			this.gc.sessionData.modMeleeSkill[playerColor] = saveGameData.modMeleeSkill[loadedPlayerColor];
			this.gc.sessionData.modGunSkill[playerColor] = saveGameData.modGunSkill[loadedPlayerColor];
			this.gc.sessionData.modToughness[playerColor] = saveGameData.modToughness[loadedPlayerColor];
			this.gc.sessionData.modVigilant[playerColor] = saveGameData.modVigilant[loadedPlayerColor];
			this.gc.sessionData.statusEffectList[playerColor] = new List<StatusEffect>();
			if (saveGameData.statusEffectList[loadedPlayerColor] != null)
			{
				for (int i = 0; i < saveGameData.statusEffectList[loadedPlayerColor].Count; i++)
				{
					StatusEffect statusEffect = this.GetStatusEffect(saveGameData.statusEffectList[loadedPlayerColor][i]);
					this.gc.sessionData.statusEffectList[playerColor].Add(statusEffect);
				}
			}
			this.gc.sessionData.invItemList[playerColor] = new List<InvItem>();
			if (saveGameData.invItemList[loadedPlayerColor] != null)
			{
				for (int j = 0; j < saveGameData.invItemList[loadedPlayerColor].Count; j++)
				{
					InvItem item = this.GetItem(saveGameData.invItemList[loadedPlayerColor][j]);
					this.gc.sessionData.invItemList[playerColor].Add(item);
				}
			}
			this.gc.sessionData.traitList[playerColor] = new List<Trait>();
			if (saveGameData.traitList[loadedPlayerColor] != null)
			{
				for (int k = 0; k < saveGameData.traitList[loadedPlayerColor].Count; k++)
				{
					Trait trait = saveGameData.traitList[loadedPlayerColor][k];
					this.gc.sessionData.traitList[playerColor].Add(trait);
				}
			}
			try
			{
				this.gc.sessionData.shownTraits[1] = new List<string>();
				if (saveGameData.shownTraits[1] != null)
				{
					for (int l = 0; l < saveGameData.shownTraits[1].Count; l++)
					{
						string text = saveGameData.shownTraits[1][l];
						this.gc.sessionData.shownTraits[1].Add(text);
					}
				}
			}
			catch
			{
				this.gc.sessionData.shownTraits = new List<string>[30];
				for (int m = 0; m < 30; m++)
				{
					this.gc.sessionData.shownTraits[m] = new List<string>();
				}
			}
			this.gc.sessionData.equippedWeapon[playerColor] = new InvItem();
			this.gc.sessionData.equippedSpecialAbility[playerColor] = new InvItem();
			this.gc.sessionData.equippedArmor[playerColor] = new InvItem();
			this.gc.sessionData.equippedArmorHead[playerColor] = new InvItem();
			this.gc.sessionData.defaultArmorHead[playerColor] = new InvItem();
			if (saveGameData.equippedWeapon[loadedPlayerColor] != null)
			{
				this.gc.sessionData.equippedWeapon[playerColor] = this.GetItem(saveGameData.equippedWeapon[loadedPlayerColor]);
			}
			if (saveGameData.equippedSpecialAbility[loadedPlayerColor] != null)
			{
				this.gc.sessionData.equippedSpecialAbility[playerColor] = this.GetItem(saveGameData.equippedSpecialAbility[loadedPlayerColor]);
			}
			if (saveGameData.equippedArmor[loadedPlayerColor] != null)
			{
				this.gc.sessionData.equippedArmor[playerColor] = this.GetItem(saveGameData.equippedArmor[loadedPlayerColor]);
			}
			if (saveGameData.equippedArmorHead[loadedPlayerColor] != null)
			{
				this.gc.sessionData.equippedArmorHead[playerColor] = this.GetItem(saveGameData.equippedArmorHead[loadedPlayerColor]);
			}
			if (saveGameData.defaultArmorHead[loadedPlayerColor] != null)
			{
				this.gc.sessionData.defaultArmorHead[playerColor] = this.GetItem(saveGameData.defaultArmorHead[loadedPlayerColor]);
			}
			this.gc.sessionData.skillPoints = saveGameData.skillPoints;
			this.gc.sessionData.skillLevel = saveGameData.skillLevel;
			try
			{
				this.gc.sessionData.electionScore = saveGameData.electionScore;
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.electionBribedMob = saveGameData.electionBribedMob;
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.setInitialCategories = saveGameData.setInitialCategories;
				this.gc.sessionData.category1 = saveGameData.category1;
				this.gc.sessionData.category2 = saveGameData.category2;
				this.gc.sessionData.category3 = saveGameData.category3;
			}
			catch
			{
			}
			this.gc.sessionData.drankAlcoholicBeverages = saveGameData.drankAlcoholicBeverages;
			try
			{
				this.gc.sessionData.firesExtinguished = saveGameData.firesExtinguished;
			}
			catch
			{
			}
			this.gc.sessionData.usedOnlyFists = saveGameData.usedOnlyFists;
			this.gc.sessionData.gangbangersKilled = saveGameData.gangbangersKilled;
			this.gc.sessionData.gravestonesDestroyed = saveGameData.gravestonesDestroyed;
			try
			{
				this.gc.sessionData.timeTakenTotal = saveGameData.timeTakenTotal;
			}
			catch
			{
			}
			try
			{
				this.gc.sessionData.stockPrice = saveGameData.stockPrice;
				this.gc.sessionData.currentStockPrice = saveGameData.currentStockPrice;
			}
			catch
			{
			}
			this.gc.sessionData.bigQuest[playerColor] = saveGameData.bigQuest[loadedPlayerColor];
			this.gc.sessionData.bigQuestStatusGame = saveGameData.bigQuestStatusGame;
			this.gc.sessionData.bigQuestStatusTheme = saveGameData.bigQuestStatusTheme;
			this.gc.sessionData.bigQuestCountGame = saveGameData.bigQuestCountGame;
			this.gc.sessionData.bigQuestCountTheme = saveGameData.bigQuestCountTheme;
			try
			{
				this.gc.sessionData.revenueAmount = saveGameData.revenueAmount;
			}
			catch
			{
			}
			this.gc.sessionData.skinColor[playerColor] = default(Color32);
			this.gc.sessionData.hairColor[playerColor] = default(Color32);
			this.gc.sessionData.facialHairColor[playerColor] = default(Color32);
			this.gc.sessionData.bodyColor[playerColor] = default(Color32);
			this.gc.sessionData.legsColor[playerColor] = default(Color32);
			this.gc.sessionData.eyesColor[playerColor] = default(Color32);
			if (saveGameData.skinColor[loadedPlayerColor] != null)
			{
				this.gc.sessionData.skinColor[playerColor] = this.GetColor32(saveGameData.skinColor[loadedPlayerColor]);
			}
			if (saveGameData.hairColor[loadedPlayerColor] != null)
			{
				this.gc.sessionData.hairColor[playerColor] = this.GetColor32(saveGameData.hairColor[loadedPlayerColor]);
			}
			if (saveGameData.facialHairColor[playerColor] != null)
			{
				this.gc.sessionData.facialHairColor[playerColor] = this.GetColor32(saveGameData.facialHairColor[loadedPlayerColor]);
			}
			if (saveGameData.bodyColor[loadedPlayerColor] != null)
			{
				this.gc.sessionData.bodyColor[playerColor] = this.GetColor32(saveGameData.bodyColor[loadedPlayerColor]);
			}
			if (saveGameData.legsColor[loadedPlayerColor] != null)
			{
				this.gc.sessionData.legsColor[playerColor] = this.GetColor32(saveGameData.legsColor[loadedPlayerColor]);
			}
			if (saveGameData.eyesColor[loadedPlayerColor] != null)
			{
				this.gc.sessionData.eyesColor[playerColor] = this.GetColor32(saveGameData.eyesColor[loadedPlayerColor]);
			}
			this.gc.sessionData.skinColorName[playerColor] = saveGameData.skinColorName[loadedPlayerColor];
			this.gc.sessionData.hairColorName[playerColor] = saveGameData.hairColorName[loadedPlayerColor];
			this.gc.sessionData.facialHairColorName[playerColor] = saveGameData.facialHairColorName[loadedPlayerColor];
			this.gc.sessionData.hairType[playerColor] = saveGameData.hairType[loadedPlayerColor];
			this.gc.sessionData.facialHairType[playerColor] = saveGameData.facialHairType[loadedPlayerColor];
			this.gc.sessionData.headPieceType[playerColor] = saveGameData.headPieceType[loadedPlayerColor];
			this.gc.sessionData.canHaveFacialHair[playerColor] = saveGameData.canHaveFacialHair[loadedPlayerColor];
			this.gc.sessionData.cantShowHairUnderHeadPiece[playerColor] = saveGameData.cantShowHairUnderHeadPiece[loadedPlayerColor];
			this.gc.sessionData.customCharacterData[playerColor] = saveGameData.customCharacterData[loadedPlayerColor];
			this.gc.sessionData.endStats[playerColor] = saveGameData.endStats[loadedPlayerColor];
			this.gc.sessionData.syringesIdentified = saveGameData.syringesIdentified;
			this.gc.sessionData.syringeReferences = saveGameData.syringeReferences;
			this.gc.sessionData.syringeColorsAvailable = saveGameData.syringeColorsAvailable;
			this.gc.sessionData.questItemsGiven = saveGameData.questItemsGiven;
			try
			{
				this.gc.playerAgent.quitOnLevel = saveGameData.curLevel;
			}
			catch
			{
			}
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
			this.loadedGame = true;
			this.loadingSavedGame = true;
		}
	}
}
