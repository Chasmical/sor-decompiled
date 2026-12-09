using System;
using System.Collections.Generic;

[Serializable]
public class SaveGameData
{
	public bool invalidate;

	public string randomSeedLetter;

	public int randomSeedNum;

	public string gameCode;

	public bool[] filled;

	public string[] agentName;

	public string[] agentOriginalName;

	public string[] gender;

	public string[] firstName;

	public string[] lastName;

	public float[] health;

	public float[] healthMax;

	public bool[] ghost;

	public bool[] zombified;

	public bool[] loud;

	public bool[] shapeShifter;

	public bool[] electronic;

	public bool[] bodyGuarded;

	public bool[] inhuman;

	public bool[] preventStatusEffects;

	public bool[] preventsMindControl;

	public bool[] wontFlee;

	public bool[] mustFlee;

	public bool[] beast;

	public bool[] enforcer;

	public bool[] firefighter;

	public bool[] shirtless;

	public bool[] pantsless;

	public bool[] scary;

	public bool[] scary2;

	public bool[] ownersNotHostile;

	public bool[] bigCollider;

	public bool[] hasMindControl;

	public bool[] bodyguardedWantsRevenge;

	public bool[] feelingLucky;

	public bool[] feelingUnlucky;

	public bool[] confused;

	public bool[] diminutive;

	public bool[] upperCrusty;

	public bool[] aboveTheLaw;

	public bool[] copsDontCare;

	public bool[] superSpecialAbility;

	public float[] hardToSeeFromDistance;

	public float[] timeSinceLastTookDrugs;

	public int[] enduranceStatDefault;

	public int[] enduranceStatMod;

	public int[] speedMax;

	public int[] speedStatDefault;

	public int[] speedStatMod;

	public int[] strength;

	public int[] strengthMax;

	public int[] strengthStatDefault;

	public int[] strengthStatMod;

	public int[] accuracyStatDefault;

	public int[] accuracyStatMod;

	public int[] critChance;

	public int[] employerNum;

	public int[] debtAmount;

	public int[] revenueAmount;

	public int[] investment;

	public int[] specialAbilityCount;

	public int[] levelsGained;

	public string[] deathMethod;

	public string[] deathMethodItem;

	public string[] deathMethodObject;

	public string[] deathKiller;

	public int[] modMeleeSkill;

	public int[] modGunSkill;

	public int[] modToughness;

	public int[] modVigilant;

	public int playerColor;

	public List<StatusEffectLight>[] statusEffectList;

	public List<Trait>[] traitList;

	public List<InvItemLight>[] invItemList;

	public List<string>[] shownTraits;

	public InvItemLight[] equippedWeapon;

	public InvItemLight[] equippedSpecialAbility;

	public InvItemLight[] equippedArmor;

	public InvItemLight[] equippedArmorHead;

	public InvItemLight[] defaultArmorHead;

	public int[] skillPoints;

	public int[] skillLevel;

	public int[] electionScore;

	public bool[] electionBribedMob;

	public bool[] setInitialCategories;

	public string[] category1;

	public string[] category2;

	public string[] category3;

	public int[] drankAlcoholicBeverages;

	public int[] firesExtinguished;

	public int[] mechHealth;

	public int[] usedOnlyFists;

	public string[] bigQuest;

	public string[] bigQuestStatusGame;

	public string[] bigQuestStatusTheme;

	public int[] bigQuestCountGame;

	public int[] bigQuestCountTheme;

	public int gangbangersKilled;

	public int gravestonesDestroyed;

	public float timeTakenTotal;

	public float stockPrice;

	public float currentStockPrice;

	public Color32Light[] skinColor;

	public string[] skinColorName;

	public Color32Light[] hairColor;

	public string[] hairColorName;

	public Color32Light[] facialHairColor;

	public string[] facialHairColorName;

	public Color32Light[] bodyColor;

	public Color32Light[] legsColor;

	public Color32Light[] eyesColor;

	public string[] hairType;

	public string[] facialHairType;

	public string[] headPieceType;

	public bool[] canHaveFacialHair;

	public bool[] cantShowHairUnderHeadPiece;

	public SaveCharacterData[] customCharacterData;

	public EndStats[] endStats;

	public List<string> syringesIdentified;

	public List<SyringeReference> syringeReferences;

	public List<string> syringeColorsAvailable;

	public List<string> questItemsGiven;

	public List<int> usedChunks;

	public List<string> challenges;

	public List<string> originalChallenges;

	public List<string> randomListTableKeys = new List<string>();

	public List<RandomList> randomListTableObjects = new List<RandomList>();

	public List<string> randomListTableStaticKeys = new List<string>();

	public List<RandomList> randomListTableStaticObjects = new List<RandomList>();

	public bool coopMode;

	public bool fourPlayerMode;

	public bool threePlayer;

	public bool multiplayerMode;

	public int curLevel;

	public int curLevelEndless;

	public int curLevelActual;

	public bool didCanalHoles;

	public int levelTheme;

	public bool useCustomLevelChunks;

	public string campaignName;

	public List<string> chunkPackNames;

	public bool useOnlyChunkPackChunks;

	public List<string> loadoutsForMachine1;

	public List<string> loadoutsForMachine2;

	public List<string> loadoutsForMachine3;

	public List<string> loadoutsForMachine4;

	public List<string> characterStartingItems1;

	public List<string> characterStartingItems2;

	public List<string> characterStartingItems3;

	public List<string> characterStartingItems4;

	public int continues;
}
