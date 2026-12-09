using System;
using System.Collections.Generic;

[Serializable]
public class InvItemLight
{
	public int invItemID;

	public int itemNetID;

	public string invItemName;

	public string invItemRealName;

	public string invItemDescription;

	public string spriteName;

	public int invItemCount;

	public bool equipped;

	public float hierarchy;

	public float hierarchy2;

	public int itemValue;

	public int slotNum;

	public int autoSortToolbarSlot;

	public int initCount;

	public int initCountAI;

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

	public bool doSpill;

	public bool canHaveStartingOwner;

	public bool stealable;

	public bool used;

	public bool addedToMoneyCount;

	public bool noSoundOnAgentHit;

	public bool weaponToBeLoaded;

	public bool reactOnTouch;

	public bool noShadow;

	public bool canCatchFire;

	public bool rechargingItem;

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

	public List<string> contents = new List<string>();

	public List<int> chunks = new List<int>();

	public List<int> sectors = new List<int>();

	public int speedMod;

	public int strengthMod;

	public int accuracyMod;

	public int enduranceMod;

	public int shadowOffset;

	public int chanceToWear;

	public int gunKnockback;

	public bool justAddedForNewCharacterEveryLevel;

	public bool dontFlash;

	public string colliderSize;
}
