using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SessionData : MonoBehaviour
{
	public static SessionData sessionData;

	public bool gotData;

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

	public bool[] confused;

	public bool[] diminutive;

	public bool[] upperCrusty;

	public bool[] aboveTheLaw;

	public bool[] copsDontCare;

	public bool[] enslavedByPlayer;

	public bool[] mutinous;

	public bool[] preventsMindControl;

	public bool[] preventStatusEffects;

	public bool[] wontFlee;

	public bool[] mustFlee;

	public bool[] originalWerewolf;

	public bool[] superSpecialAbility;

	public bool[] feelingLucky;

	public bool[] feelingUnlucky;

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

	public string[] previousAgentName;

	public int[] modMeleeSkill;

	public int[] modGunSkill;

	public int[] modToughness;

	public int[] modVigilant;

	public List<StatusEffect>[] statusEffectList;

	public List<Trait>[] traitList;

	public List<InvItem>[] invItemList;

	public List<string>[] shownTraits;

	public InvItem[] equippedWeapon;

	public InvItem[] equippedSpecialAbility;

	public InvItem[] equippedArmor;

	public InvItem[] equippedArmorHead;

	public InvItem[] defaultArmorHead;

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

	public int[] usedOnlyFists;

	public int[] mechHealth;

	public string[] bigQuest;

	public string[] bigQuestStatusGame;

	public string[] bigQuestStatusTheme;

	public int[] bigQuestCountGame;

	public int[] bigQuestCountTheme;

	public List<string> bigQuestsCompleted;

	public List<int> agentsCompletedBigQuest;

	public int gangbangersKilled;

	public int gravestonesDestroyed;

	public float timeTakenTotal;

	public float stockPrice;

	public float currentStockPrice;

	public Color32[] skinColor;

	public string[] skinColorName;

	public Color32[] hairColor;

	public string[] hairColorName;

	public Color32[] facialHairColor;

	public string[] facialHairColorName;

	public Color32[] bodyColor;

	public Color32[] legsColor;

	public Color32[] eyesColor;

	public string[] bodyType;

	public string[] bodyColorName;

	public string[] legsColorName;

	public string[] hairType;

	public string[] facialHairType;

	public string[] headPieceType;

	public bool[] canHaveFacialHair;

	public bool[] cantShowHairUnderHeadPiece;

	public SaveCharacterData[] customCharacterData;

	public EndStats[] endStats;

	public bool[] fourPlayerActive;

	public List<string> syringesIdentified;

	public List<SyringeReference> syringeReferences;

	public List<string> syringeColorsAvailable;

	public List<string> questItemsGiven;

	public List<int> usedChunks;

	public Dictionary<string, RandomList> randomListTable;

	public Dictionary<string, RandomList> randomListTableStatic;

	public List<string> availableAgentsNewCharacterEveryLevel;

	public string nextLevelFeeling;

	public bool nextLevelExtraCops;

	public bool charactersExceed;

	public bool didCanalHoles;

	public int levelTheme = -1;

	public int continues;

	private void Awake()
	{
		if (SessionData.sessionData != this && SessionData.sessionData != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void RealAwake()
	{
		if (SessionData.sessionData == null)
		{
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			SessionData.sessionData = this;
			this.filled = new bool[30];
			this.agentName = new string[30];
			this.agentOriginalName = new string[30];
			this.gender = new string[30];
			this.firstName = new string[30];
			this.lastName = new string[30];
			this.health = new float[30];
			this.healthMax = new float[30];
			this.ghost = new bool[30];
			this.zombified = new bool[30];
			this.loud = new bool[30];
			this.shapeShifter = new bool[30];
			this.electronic = new bool[30];
			this.bodyGuarded = new bool[30];
			this.inhuman = new bool[30];
			this.beast = new bool[30];
			this.enforcer = new bool[30];
			this.firefighter = new bool[30];
			this.shirtless = new bool[30];
			this.pantsless = new bool[30];
			this.scary = new bool[30];
			this.scary2 = new bool[30];
			this.ownersNotHostile = new bool[30];
			this.bigCollider = new bool[30];
			this.hasMindControl = new bool[30];
			this.bodyguardedWantsRevenge = new bool[30];
			this.feelingLucky = new bool[30];
			this.feelingUnlucky = new bool[30];
			this.confused = new bool[30];
			this.diminutive = new bool[30];
			this.upperCrusty = new bool[30];
			this.aboveTheLaw = new bool[30];
			this.copsDontCare = new bool[30];
			this.enslavedByPlayer = new bool[30];
			this.mutinous = new bool[30];
			this.preventsMindControl = new bool[30];
			this.preventStatusEffects = new bool[30];
			this.wontFlee = new bool[30];
			this.mustFlee = new bool[30];
			this.originalWerewolf = new bool[30];
			this.superSpecialAbility = new bool[30];
			this.timeSinceLastTookDrugs = new float[30];
			this.hardToSeeFromDistance = new float[30];
			this.enduranceStatDefault = new int[30];
			this.enduranceStatMod = new int[30];
			this.speedMax = new int[30];
			this.speedStatDefault = new int[30];
			this.speedStatMod = new int[30];
			this.strength = new int[30];
			this.strengthMax = new int[30];
			this.strengthStatDefault = new int[30];
			this.strengthStatMod = new int[30];
			this.accuracyStatDefault = new int[30];
			this.accuracyStatMod = new int[30];
			this.critChance = new int[30];
			this.employerNum = new int[30];
			this.debtAmount = new int[30];
			this.revenueAmount = new int[30];
			this.investment = new int[30];
			this.specialAbilityCount = new int[30];
			this.levelsGained = new int[30];
			this.deathMethod = new string[30];
			this.deathMethodItem = new string[30];
			this.deathMethodObject = new string[30];
			this.deathKiller = new string[30];
			this.previousAgentName = new string[30];
			this.modMeleeSkill = new int[30];
			this.modGunSkill = new int[30];
			this.modToughness = new int[30];
			this.modVigilant = new int[30];
			this.statusEffectList = new List<StatusEffect>[30];
			this.traitList = new List<Trait>[30];
			this.invItemList = new List<InvItem>[30];
			this.shownTraits = new List<string>[30];
			for (int i = 0; i < 30; i++)
			{
				this.shownTraits[i] = new List<string>();
			}
			this.equippedWeapon = new InvItem[30];
			this.equippedSpecialAbility = new InvItem[30];
			this.equippedArmor = new InvItem[30];
			this.equippedArmorHead = new InvItem[30];
			this.defaultArmorHead = new InvItem[30];
			this.skillLevel = new int[30];
			for (int j = 0; j < 30; j++)
			{
				this.skillLevel[j] = 1;
			}
			this.skillPoints = new int[30];
			this.electionScore = new int[30];
			for (int k = 0; k < 30; k++)
			{
				this.electionScore[k] = -5;
			}
			this.electionBribedMob = new bool[30];
			this.setInitialCategories = new bool[30];
			this.category1 = new string[30];
			this.category2 = new string[30];
			this.category3 = new string[30];
			this.drankAlcoholicBeverages = new int[30];
			this.firesExtinguished = new int[30];
			this.mechHealth = new int[30];
			this.usedOnlyFists = new int[30];
			this.bigQuest = new string[30];
			this.bigQuestStatusGame = new string[30];
			this.bigQuestStatusTheme = new string[30];
			this.bigQuestCountGame = new int[30];
			this.bigQuestCountTheme = new int[30];
			for (int l = 0; l < 30; l++)
			{
			}
			this.skinColor = new Color32[30];
			this.skinColorName = new string[30];
			this.hairColor = new Color32[30];
			this.hairColorName = new string[30];
			this.facialHairColor = new Color32[30];
			this.facialHairColorName = new string[30];
			this.bodyColor = new Color32[30];
			this.legsColor = new Color32[30];
			this.eyesColor = new Color32[30];
			this.bodyType = new string[30];
			this.bodyColorName = new string[30];
			this.legsColorName = new string[30];
			this.hairType = new string[30];
			this.facialHairType = new string[30];
			this.headPieceType = new string[30];
			this.canHaveFacialHair = new bool[30];
			this.cantShowHairUnderHeadPiece = new bool[30];
			this.customCharacterData = new SaveCharacterData[30];
			this.endStats = new EndStats[30];
			for (int m = 1; m < 30; m++)
			{
				this.endStats[m] = new EndStats();
			}
			this.fourPlayerActive = new bool[4];
			this.usedChunks = new List<int>();
			this.randomListTable = new Dictionary<string, RandomList>();
			this.randomListTableStatic = new Dictionary<string, RandomList>();
			this.availableAgentsNewCharacterEveryLevel = new List<string>();
			this.continues = 3;
			this.levelTheme = -1;
			this.stockPrice = 1f;
			this.currentStockPrice = 1f;
		}
	}

	private void Start()
	{
	}

	public void Store(int playerNum, Agent npcAgent, bool isLevelEnd)
	{
		Debug.Log("SessionData Store: " + playerNum.ToString() + " - " + ((npcAgent != null) ? npcAgent.ToString() : null));
		GameController gameController = GameController.gameController;
		Agent agent = null;
		try
		{
			if (gameController.multiplayerMode && playerNum > 0)
			{
				for (int i = 0; i < gameController.playerAgentList.Count; i++)
				{
					if (gameController.playerAgentList[i].playerColor == playerNum)
					{
						agent = gameController.playerAgentList[i];
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < gameController.playerAgentList.Count; j++)
				{
					if (gameController.playerAgentList[j].isPlayer == playerNum)
					{
						agent = gameController.playerAgentList[j];
						break;
					}
				}
			}
		}
		catch
		{
			Debug.LogError("PlayerAgentList Error (Store)");
		}
		if (!gameController.serverPlayer && gameController.loadLevel.quittingToMainMenu)
		{
			agent = gameController.playerAgent;
		}
		if (agent == null)
		{
			agent = npcAgent;
		}
		if ((this.endStats[playerNum] == null && playerNum <= 5) || agent == null)
		{
			Debug.LogError("Couldn't store data for player " + playerNum.ToString());
			this.gotData = true;
			return;
		}
		if (playerNum <= 5)
		{
			string text = "Store MyAgent: ";
			Agent agent2 = agent;
			Debug.Log(text + ((agent2 != null) ? agent2.ToString() : null) + " - " + playerNum.ToString());
			this.gotData = true;
			try
			{
				this.randomSeedLetter = gameController.loadLevel.randomSeedLetter;
				this.randomSeedNum = gameController.loadLevel.randomSeedNum;
				this.endStats[playerNum].killed += gameController.stats.killed[playerNum];
				this.endStats[playerNum].knockedOut += gameController.stats.knockedOut[playerNum];
				this.endStats[playerNum].indirectlyKilled += gameController.stats.indirectlyKilled[playerNum];
				this.endStats[playerNum].innocentsKilled += gameController.stats.innocentsKilled[playerNum];
				this.endStats[playerNum].angered += gameController.stats.angered[playerNum];
				this.endStats[playerNum].damageTaken += gameController.stats.damageTaken[playerNum];
				this.endStats[playerNum].timeTaken += gameController.stats.timeTaken[playerNum];
				this.endStats[playerNum].destruction += gameController.stats.destruction[playerNum];
				this.endStats[playerNum].stoleItems += gameController.stats.stoleItems[playerNum];
				this.endStats[playerNum].treasuresFound += gameController.stats.treasuresFound[playerNum];
				this.endStats[playerNum].moneyFound += gameController.stats.moneyFound[playerNum];
				this.endStats[playerNum].moneySpent += gameController.stats.moneySpent[playerNum];
				this.endStats[playerNum].itemsUsed += gameController.stats.itemsUsed[playerNum];
				if (gameController.stats.gunsUsed[playerNum])
				{
					this.endStats[playerNum].gunsUsed = true;
				}
				if (gameController.stats.meleeUsed[playerNum])
				{
					this.endStats[playerNum].meleeUsed = true;
				}
				if (playerNum == 1)
				{
					this.timeTakenTotal += gameController.stats.timeTakenTotal;
				}
				this.syringesIdentified = gameController.syringesIdentified;
				this.syringeReferences = gameController.syringeReferences;
				this.syringeColorsAvailable = gameController.syringeColorsAvailable;
				this.questItemsGiven = gameController.quests.questItemsGiven;
				this.randomListTable = gameController.rnd.randomListTable;
				this.randomListTableStatic = gameController.rnd.randomListTableStatic;
			}
			catch
			{
				Debug.LogError("Store Error 1");
			}
			int num = 6;
			if (playerNum == 2)
			{
				num = 11;
			}
			if (playerNum == 3)
			{
				num = 16;
			}
			if (playerNum == 4)
			{
				num = 21;
			}
			int num2 = 0;
			try
			{
				for (int k = 0; k < gameController.agentList.Count; k++)
				{
					Agent agent3 = gameController.agentList[k];
					bool flag = false;
					if ((agent3.dead && !agent3.fakeDead) || agent3.health <= 0f)
					{
						flag = true;
					}
					if ((agent3 != agent && agent3.employer == agent && !flag && agent3.gameObject.activeSelf && (agent3.canGoBetweenLevels || agent.statusEffects.hasTrait("AgentsFollowToNextLevel")) && (!agent3.oma.bodyGuarded || !gameController.challenges.Contains("NewCharacterEveryLevel"))) || (agent3.oma.bodyGuarded && agent3.employer == agent && !gameController.challenges.Contains("NewCharacterEveryLevel")))
					{
						if (agent3.oma.bodyGuarded && agent3.health <= 0f)
						{
							agent3.health = 1f;
						}
						agent3.canGoBetweenLevels = true;
						gameController.sessionData.Store(num, agent3, isLevelEnd);
						num2++;
						num++;
						if (num2 == 5)
						{
							break;
						}
					}
				}
			}
			catch
			{
				string text2 = "Error storing agent employees: ";
				Agent agent4 = agent;
				Debug.LogError(text2 + ((agent4 != null) ? agent4.ToString() : null));
			}
		}
		try
		{
			bool flag2 = false;
			int num3 = 0;
			while (!flag2 && num3 < 50)
			{
				flag2 = true;
				num3++;
				for (int l = 0; l < agent.statusEffects.StatusEffectList.Count; l++)
				{
					if (!agent.statusEffects.StatusEffectList[l].keepBetweenLevels)
					{
						agent.statusEffects.RemoveStatusEffect(agent.statusEffects.StatusEffectList[l].statusEffectName, false);
						flag2 = false;
						break;
					}
				}
			}
		}
		catch
		{
			Debug.LogError("Error in Store RemoveStatusEffects");
		}
		this.filled[playerNum] = true;
		try
		{
			if (gameController.challenges.Contains("NewCharacterEveryLevel") && (agent.isPlayer != 0 || agent.playerColor != 0) && gameController.multiplayerMode && isLevelEnd)
			{
				if (agent.playerColor == 1)
				{
					this.agentName[playerNum] = gameController.playerAgent.objectMult.setNewChar1;
				}
				else if (agent.playerColor == 2)
				{
					this.agentName[playerNum] = gameController.playerAgent.objectMult.setNewChar2;
				}
				else if (agent.playerColor == 3)
				{
					this.agentName[playerNum] = gameController.playerAgent.objectMult.setNewChar3;
				}
				else if (agent.playerColor == 4)
				{
					this.agentName[playerNum] = gameController.playerAgent.objectMult.setNewChar4;
				}
				if (gameController.serverPlayer)
				{
					if (agent.playerColor == 1)
					{
						gameController.networkManagerB.nextCharacter[0] = gameController.playerAgent.objectMult.setNewChar1;
					}
					else if (agent.playerColor == 2)
					{
						gameController.networkManagerB.nextCharacter[1] = gameController.playerAgent.objectMult.setNewChar2;
					}
					else if (agent.playerColor == 3)
					{
						gameController.networkManagerB.nextCharacter[2] = gameController.playerAgent.objectMult.setNewChar3;
					}
					else if (agent.playerColor == 4)
					{
						gameController.networkManagerB.nextCharacter[3] = gameController.playerAgent.objectMult.setNewChar4;
					}
					this.availableAgentsNewCharacterEveryLevel.Remove(this.agentName[playerNum]);
				}
			}
			else
			{
				this.agentName[playerNum] = agent.agentName;
			}
		}
		catch
		{
			Debug.LogError("Error in Store NewCharacterEveryLevel");
		}
		try
		{
			this.agentOriginalName[playerNum] = agent.agentOriginalName;
			this.gender[playerNum] = agent.gender;
			this.firstName[playerNum] = agent.firstName;
			this.lastName[playerNum] = agent.lastName;
			this.ghost[playerNum] = agent.ghost;
			this.zombified[playerNum] = agent.zombified;
			if (agent.zombified && agent.agentName == "Custom")
			{
				agent.customZombified = true;
			}
			this.loud[playerNum] = agent.loud;
			this.shapeShifter[playerNum] = agent.shapeShifter;
			try
			{
				this.electronic[playerNum] = agent.electronic;
			}
			catch
			{
			}
			try
			{
				this.bodyGuarded[playerNum] = agent.oma.bodyGuarded;
			}
			catch
			{
			}
			this.inhuman[playerNum] = agent.inhuman;
			try
			{
				this.beast[playerNum] = agent.beast;
			}
			catch
			{
			}
			this.enforcer[playerNum] = agent.enforcer;
			try
			{
				this.firefighter[playerNum] = agent.firefighter;
			}
			catch
			{
			}
			this.shirtless[playerNum] = agent.shirtless;
			this.pantsless[playerNum] = agent.pantsless;
			this.scary[playerNum] = agent.scary;
			try
			{
				this.scary2[playerNum] = agent.scary2;
			}
			catch
			{
			}
			try
			{
				this.ownersNotHostile[playerNum] = agent.ownersNotHostile;
			}
			catch
			{
			}
			try
			{
				this.bigCollider[playerNum] = agent.bigCollider;
			}
			catch
			{
			}
			try
			{
				this.hasMindControl[playerNum] = agent.hasMindControl;
			}
			catch
			{
			}
			try
			{
				this.feelingLucky[playerNum] = agent.feelingLucky;
				this.feelingUnlucky[playerNum] = agent.feelingUnlucky;
			}
			catch
			{
			}
			this.confused[playerNum] = agent.confused;
			try
			{
				this.diminutive[playerNum] = agent.diminutive;
			}
			catch
			{
			}
			this.upperCrusty[playerNum] = agent.upperCrusty;
			try
			{
				this.aboveTheLaw[playerNum] = agent.aboveTheLaw;
			}
			catch
			{
			}
			try
			{
				this.copsDontCare[playerNum] = agent.copsDontCare;
			}
			catch
			{
			}
			this.enslavedByPlayer[playerNum] = agent.enslavedByPlayer;
			this.mutinous[playerNum] = agent.mutinous;
			try
			{
				this.preventsMindControl[playerNum] = agent.preventsMindControl;
				this.preventStatusEffects[playerNum] = agent.preventStatusEffects;
				this.wontFlee[playerNum] = agent.wontFlee;
				this.mustFlee[playerNum] = agent.mustFlee;
				this.originalWerewolf[playerNum] = agent.originalWerewolf;
			}
			catch
			{
			}
			try
			{
				this.superSpecialAbility[playerNum] = agent.oma.superSpecialAbility;
			}
			catch
			{
			}
			this.hardToSeeFromDistance[playerNum] = agent.hardToSeeFromDistance;
			this.timeSinceLastTookDrugs[playerNum] = agent.timeSinceLastTookDrugs;
			if ((agent.dead || agent.ghost || agent.health <= 0f) && (agent.isPlayer > 0 || agent.playerColor != 0) && (gameController.serverPlayer || agent.localPlayer))
			{
				string[] array = new string[10];
				array[0] = "SessionData Ghost: ";
				int num4 = 1;
				Agent agent5 = agent;
				array[num4] = ((agent5 != null) ? agent5.ToString() : null);
				array[2] = " - ";
				array[3] = agent.playerColor.ToString();
				array[4] = " - ";
				array[5] = agent.dead.ToString();
				array[6] = " - ";
				array[7] = agent.ghost.ToString();
				array[8] = " - ";
				array[9] = agent.health.ToString();
				Debug.Log(string.Concat(array));
				this.ghost[playerNum] = true;
				agent.health = 0f;
			}
			this.health[playerNum] = agent.health;
			this.healthMax[playerNum] = agent.healthMax;
			this.enduranceStatDefault[playerNum] = agent.enduranceStatDefault;
			this.enduranceStatMod[playerNum] = agent.enduranceStatMod;
			this.speedMax[playerNum] = agent.speedMax;
			this.speedStatDefault[playerNum] = agent.speedStatDefault;
			this.speedStatMod[playerNum] = agent.speedStatMod;
			this.strength[playerNum] = agent.strength;
			this.strengthMax[playerNum] = agent.strengthMax;
			this.strengthStatDefault[playerNum] = agent.strengthStatDefault;
			this.strengthStatMod[playerNum] = agent.strengthStatMod;
			this.accuracyStatDefault[playerNum] = agent.accuracyStatDefault;
			this.accuracyStatMod[playerNum] = agent.accuracyStatMod;
			this.deathMethod[playerNum] = agent.deathMethod;
			this.deathMethodItem[playerNum] = agent.deathMethodItem;
			this.deathMethodObject[playerNum] = agent.deathMethodObject;
			this.deathKiller[playerNum] = agent.deathKiller;
			this.previousAgentName[playerNum] = agent.agentName;
		}
		catch
		{
			Debug.LogError("Store Error 2");
		}
		try
		{
			if (agent.inventory.equippedSpecialAbility != null)
			{
				this.specialAbilityCount[playerNum] = agent.inventory.equippedSpecialAbility.invItemCount;
			}
		}
		catch
		{
		}
		try
		{
			this.bigQuest[playerNum] = agent.bigQuest;
			string[] array2 = new string[6];
			array2[0] = "Storing BigQuest: ";
			array2[1] = playerNum.ToString();
			array2[2] = " - ";
			int num5 = 3;
			Agent agent6 = agent;
			array2[num5] = ((agent6 != null) ? agent6.ToString() : null);
			array2[4] = " - ";
			array2[5] = agent.bigQuest;
			Debug.Log(string.Concat(array2));
		}
		catch
		{
			string[] array3 = new string[6];
			array3[0] = "Couldn't Store BigQuest: ";
			array3[1] = playerNum.ToString();
			array3[2] = " - ";
			int num6 = 3;
			Agent agent7 = agent;
			array3[num6] = ((agent7 != null) ? agent7.ToString() : null);
			array3[4] = " - ";
			array3[5] = agent.bigQuest;
			Debug.LogError(string.Concat(array3));
		}
		try
		{
			this.setInitialCategories[playerNum] = agent.setInitialCategories;
			this.category1[playerNum] = agent.category1;
			this.category2[playerNum] = agent.category2;
			this.category3[playerNum] = agent.category3;
		}
		catch
		{
		}
		try
		{
			this.modMeleeSkill[playerNum] = agent.modMeleeSkill;
			this.modGunSkill[playerNum] = agent.modGunSkill;
			this.modToughness[playerNum] = agent.modToughness;
			this.modVigilant[playerNum] = agent.modVigilant;
			if (agent.employer != null)
			{
				if (gameController.multiplayerMode)
				{
					this.employerNum[playerNum] = agent.employer.playerColor;
				}
				else
				{
					this.employerNum[playerNum] = agent.employer.isPlayer;
				}
			}
			this.statusEffectList[playerNum] = new List<StatusEffect>();
			this.traitList[playerNum] = new List<Trait>();
			this.statusEffectList[playerNum].Clear();
			this.traitList[playerNum].Clear();
			if (agent.statusEffects.StatusEffectList != null)
			{
				for (int m = 0; m < agent.statusEffects.StatusEffectList.Count; m++)
				{
					this.statusEffectList[playerNum].Add(agent.statusEffects.StatusEffectList[m]);
				}
			}
			if (agent.statusEffects.TraitList != null)
			{
				for (int n = 0; n < agent.statusEffects.TraitList.Count; n++)
				{
					this.traitList[playerNum].Add(agent.statusEffects.TraitList[n]);
				}
			}
			if (isLevelEnd)
			{
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					invItem.agent = null;
					invItem.database = null;
					invItem.invInterface = null;
					invItem.objectReal = null;
				}
				if (this.defaultArmorHead[playerNum] != null)
				{
					this.defaultArmorHead[playerNum].agent = null;
					this.defaultArmorHead[playerNum].database = null;
					this.defaultArmorHead[playerNum].invInterface = null;
					this.defaultArmorHead[playerNum].objectReal = null;
				}
			}
			this.invItemList[playerNum] = new List<InvItem>();
			if (agent.inventory.InvItemList != null)
			{
				for (int num7 = 0; num7 < agent.inventory.InvItemList.Count; num7++)
				{
					this.invItemList[playerNum].Add(agent.inventory.InvItemList[num7]);
				}
			}
			this.equippedWeapon[playerNum] = agent.inventory.equippedWeapon;
			this.equippedSpecialAbility[playerNum] = agent.inventory.equippedSpecialAbility;
			this.equippedArmor[playerNum] = agent.inventory.equippedArmor;
			this.equippedArmorHead[playerNum] = agent.inventory.equippedArmorHead;
			this.defaultArmorHead[playerNum] = agent.inventory.defaultArmorHead;
			this.skinColor[playerNum] = agent.agentHitboxScript.skinColor;
			this.skinColorName[playerNum] = agent.agentHitboxScript.skinColorName;
			this.hairColor[playerNum] = agent.agentHitboxScript.hairColor;
			this.hairColorName[playerNum] = agent.agentHitboxScript.hairColorName;
			this.facialHairColor[playerNum] = agent.agentHitboxScript.facialHairColor;
			this.facialHairColorName[playerNum] = agent.agentHitboxScript.facialHairColorName;
			this.bodyColor[playerNum] = agent.agentHitboxScript.bodyColor;
			this.legsColor[playerNum] = agent.agentHitboxScript.legsColor;
			this.eyesColor[playerNum] = agent.agentHitboxScript.eyesColor;
			if (agent.agentName == "Custom")
			{
				this.bodyType[playerNum] = agent.customCharacterData.bodyType;
				this.bodyColorName[playerNum] = agent.customCharacterData.bodyColorName;
				this.legsColorName[playerNum] = agent.customCharacterData.legsColorName;
			}
			this.hairType[playerNum] = agent.agentHitboxScript.hairType;
			this.facialHairType[playerNum] = agent.agentHitboxScript.facialHairType;
			this.headPieceType[playerNum] = agent.agentHitboxScript.headPieceType;
			this.canHaveFacialHair[playerNum] = agent.agentHitboxScript.canHaveFacialHair;
			this.cantShowHairUnderHeadPiece[playerNum] = agent.agentHitboxScript.cantShowHairUnderHeadPiece;
			this.customCharacterData[playerNum] = agent.customCharacterData;
			if (isLevelEnd)
			{
				new List<InvItem>();
				for (int num8 = 0; num8 < this.invItemList[playerNum].Count; num8++)
				{
					InvItem invItem2 = this.invItemList[playerNum][num8];
					if (invItem2.destroyAtLevelEnd || invItem2.questItem)
					{
						agent.inventory.DestroyItem(invItem2);
						this.invItemList[playerNum][num8] = new InvItem();
					}
				}
				gameController = null;
			}
		}
		catch
		{
			Debug.LogError("Store Error 3");
		}
	}

	public void RetrieveSeeds()
	{
		GameController gameController = GameController.gameController;
		gameController.loadLevel.randomSeedLetter = this.randomSeedLetter;
		gameController.loadLevel.randomSeedNum = this.randomSeedNum;
	}

	public void RetrieveStats(int playerNum, Agent npcAgent)
	{
		base.StartCoroutine(this.RetrieveStats2(playerNum, npcAgent));
	}

	public IEnumerator RetrieveStats2(int playerNum, Agent npcAgent)
	{
		GameController gc = GameController.gameController;
		Agent myAgent = null;
		do
		{
			if (gc.multiplayerMode && playerNum > 0)
			{
				for (int i = 0; i < gc.playerAgentList.Count; i++)
				{
					if (gc.playerAgentList[i].playerColor == playerNum)
					{
						myAgent = gc.playerAgentList[i];
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < gc.playerAgentList.Count; j++)
				{
					if (gc.playerAgentList[j].isPlayer == playerNum)
					{
						myAgent = gc.playerAgentList[j];
						break;
					}
				}
			}
			if (myAgent == null)
			{
				myAgent = npcAgent;
			}
			if (myAgent == null)
			{
				yield return null;
			}
		}
		while (myAgent == null);
		this.RetrieveStats3(myAgent, playerNum, npcAgent);
		yield break;
	}

	public void RetrieveStats3(Agent myAgent, int playerNum, Agent npcAgent)
	{
		Debug.Log(string.Concat(new string[]
		{
			"RetrieveStats3: ",
			(myAgent != null) ? myAgent.ToString() : null,
			" - ",
			playerNum.ToString(),
			" - ",
			(npcAgent != null) ? npcAgent.ToString() : null
		}));
		GameController gameController = GameController.gameController;
		if (gameController.challenges.Contains("NewCharacterEveryLevel") && (myAgent.isPlayer != 0 || myAgent.playerColor != 0))
		{
			if (gameController.multiplayerMode && !gameController.saveGame.loadingSavedGame)
			{
				myAgent.agentName = this.agentName[playerNum];
				myAgent.agentRealName = gameController.nameDB.GetName(this.agentName[playerNum], "Agent");
			}
			myAgent.agentHitboxScript.SetupBodyStrings();
		}
		else
		{
			myAgent.agentName = this.agentName[playerNum];
			if (myAgent.agentName != "Custom")
			{
				myAgent.agentRealName = gameController.nameDB.GetName(this.agentName[playerNum], "Agent");
			}
		}
		myAgent.agentOriginalName = this.agentOriginalName[playerNum];
		if (myAgent.agentName == "Zombie")
		{
			myAgent.agentHitboxScript.SetupBodyStrings();
		}
		myAgent.gender = this.gender[playerNum];
		myAgent.firstName = this.firstName[playerNum];
		myAgent.lastName = this.lastName[playerNum];
		myAgent.health = this.health[playerNum];
		myAgent.skillPoints.levelsGained = this.levelsGained[myAgent.isPlayer];
		if (!gameController.challenges.Contains("NewCharacterEveryLevel") || (myAgent.isPlayer == 0 && myAgent.playerColor == 0))
		{
			myAgent.healthMax = this.healthMax[playerNum];
			if (gameController.multiplayerMode)
			{
				myAgent.oma.healthMax = (int)myAgent.healthMax;
			}
			myAgent.enduranceStatDefault = this.enduranceStatDefault[playerNum];
			myAgent.enduranceStatMod = this.enduranceStatMod[playerNum];
			myAgent.speedMax = this.speedMax[playerNum];
			myAgent.speedStatDefault = this.speedStatDefault[playerNum];
			myAgent.speedStatMod = this.speedStatMod[playerNum];
			myAgent.strength = this.strength[playerNum];
			myAgent.strengthMax = this.strengthMax[playerNum];
			myAgent.strengthStatDefault = this.strengthStatDefault[playerNum];
			myAgent.strengthStatMod = this.strengthStatMod[playerNum];
			myAgent.accuracyStatDefault = this.accuracyStatDefault[playerNum];
			myAgent.accuracyStatMod = this.accuracyStatMod[playerNum];
			myAgent.deathMethod = this.deathMethod[playerNum];
			myAgent.deathMethodItem = this.deathMethodItem[playerNum];
			myAgent.deathMethodObject = this.deathMethodObject[playerNum];
			myAgent.deathKiller = this.deathKiller[playerNum];
			try
			{
				myAgent.bigQuest = this.bigQuest[playerNum];
				Debug.Log(string.Concat(new string[]
				{
					"Set BigQuest from SessionData: ",
					playerNum.ToString(),
					" - ",
					(myAgent != null) ? myAgent.ToString() : null,
					" - ",
					myAgent.bigQuest
				}));
			}
			catch
			{
				Debug.LogError("Couldn't retrieve Big Quest: " + playerNum.ToString() + " - " + ((myAgent != null) ? myAgent.ToString() : null));
			}
			myAgent.modMeleeSkill = this.modMeleeSkill[playerNum];
			myAgent.modGunSkill = this.modGunSkill[playerNum];
			myAgent.modToughness = this.modToughness[playerNum];
			myAgent.modVigilant = this.modVigilant[playerNum];
			try
			{
				myAgent.setInitialCategories = this.setInitialCategories[playerNum];
				myAgent.category1 = this.category1[playerNum];
				myAgent.category2 = this.category2[playerNum];
				myAgent.category3 = this.category3[playerNum];
				goto IL_03B8;
			}
			catch
			{
				goto IL_03B8;
			}
		}
		if (myAgent.health > myAgent.healthMax)
		{
			myAgent.health = myAgent.healthMax;
		}
		IL_03B8:
		if (this.employerNum[playerNum] == 1)
		{
			myAgent.SetEmployer(gameController.playerAgent);
		}
		else if (this.employerNum[playerNum] == 2)
		{
			myAgent.SetEmployer(gameController.playerAgent2);
		}
		else if (this.employerNum[playerNum] == 3)
		{
			myAgent.SetEmployer(gameController.playerAgent3);
		}
		else if (this.employerNum[playerNum] == 4)
		{
			myAgent.SetEmployer(gameController.playerAgent4);
		}
		if (!gameController.challenges.Contains("NewCharacterEveryLevel") || (myAgent.isPlayer == 0 && myAgent.playerColor == 0))
		{
			myAgent.agentHitboxScript.skinColor = this.skinColor[playerNum];
			myAgent.agentHitboxScript.skinColorName = this.skinColorName[playerNum];
			myAgent.agentHitboxScript.hairColor = this.hairColor[playerNum];
			myAgent.agentHitboxScript.hairColorName = this.hairColorName[playerNum];
			myAgent.agentHitboxScript.facialHairColor = this.facialHairColor[playerNum];
			myAgent.agentHitboxScript.facialHairColorName = this.facialHairColorName[playerNum];
			myAgent.agentHitboxScript.bodyColor = this.bodyColor[playerNum];
			myAgent.agentHitboxScript.legsColor = this.legsColor[playerNum];
			myAgent.agentHitboxScript.eyesColor = this.eyesColor[playerNum];
			myAgent.agentHitboxScript.hairType = this.hairType[playerNum];
			myAgent.agentHitboxScript.facialHairType = this.facialHairType[playerNum];
			myAgent.agentHitboxScript.headPieceType = this.headPieceType[playerNum];
			myAgent.agentHitboxScript.canHaveFacialHair = this.canHaveFacialHair[playerNum];
			myAgent.agentHitboxScript.cantShowHairUnderHeadPiece = this.cantShowHairUnderHeadPiece[playerNum];
			if (gameController.serverPlayer && gameController.multiplayerMode && myAgent.agentName == "Custom")
			{
				myAgent.oma.bodyColor = myAgent.oma.convertColorToInt(this.bodyColorName[playerNum]);
				myAgent.oma.NetworkbodyType = this.bodyType[playerNum];
				myAgent.oma.legsColor = myAgent.oma.convertColorToInt(this.legsColorName[playerNum]);
				myAgent.oma.hairColor = myAgent.oma.convertColorToInt(this.hairColorName[playerNum]);
				myAgent.oma.skinColor = myAgent.oma.convertColorToInt(this.skinColorName[playerNum]);
			}
		}
		myAgent.customCharacterData = this.customCharacterData[playerNum];
		if (myAgent.customCharacterData != null)
		{
			myAgent.agentHitboxScript.SetupBodyStrings();
		}
		myAgent.agentHitboxScript.hasSetup = true;
		gameController.syringesIdentified = this.syringesIdentified;
		gameController.syringeReferences = this.syringeReferences;
		gameController.syringeColorsAvailable = this.syringeColorsAvailable;
		gameController.quests.questItemsGiven = this.questItemsGiven;
		gameController = null;
	}

	public void RetrieveInventory(int playerNum, Agent npcAgent)
	{
		base.StartCoroutine(this.RetrieveInventory2(playerNum, npcAgent));
	}

	private IEnumerator RetrieveInventory2(int playerNum, Agent npcAgent)
	{
		yield return null;
		GameController gc = GameController.gameController;
		Agent myAgent = null;
		while (gc.clientRestoringCharacter)
		{
			if (gc.loadedClientData)
			{
				break;
			}
			yield return null;
		}
		while (GameController.gameController.playerAgent == null)
		{
			yield return null;
		}
		do
		{
			if (gc.multiplayerMode && playerNum > 0)
			{
				for (int i = 0; i < gc.playerAgentList.Count; i++)
				{
					if (gc.playerAgentList[i].playerColor == playerNum)
					{
						myAgent = gc.playerAgentList[i];
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < gc.playerAgentList.Count; j++)
				{
					if (gc.playerAgentList[j].isPlayer == playerNum)
					{
						myAgent = gc.playerAgentList[j];
						break;
					}
				}
			}
			if (myAgent == null)
			{
				myAgent = npcAgent;
			}
			if (myAgent == null)
			{
				yield return null;
			}
		}
		while (myAgent == null);
		if (gc.challenges.Contains("RandomItemsEveryLevel") && myAgent.isPlayer != 0)
		{
			while (!gc.randomSelection.loadedRandomness)
			{
				yield return null;
			}
		}
		this.RetrieveInventory3(myAgent, playerNum, npcAgent);
		yield break;
	}

	public void RetrieveInventory3(Agent myAgent, int playerNum, Agent npcAgent)
	{
		Debug.Log(string.Concat(new string[]
		{
			"RetrieveInventory3: ",
			(myAgent != null) ? myAgent.ToString() : null,
			" - ",
			playerNum.ToString(),
			" - ",
			(npcAgent != null) ? npcAgent.ToString() : null
		}));
		GameController gameController = GameController.gameController;
		List<InvItem> list = new List<InvItem>();
		try
		{
			if (myAgent.gc.challenges.Contains("NewCharacterEveryLevel"))
			{
				foreach (InvItem invItem in myAgent.inventory.InvItemList)
				{
					if (invItem.justAddedForNewCharacterEveryLevel)
					{
						list.Add(invItem);
					}
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 1");
		}
		try
		{
			if (this.invItemList[playerNum] != null)
			{
				myAgent.inventory.InvItemList.Clear();
				for (int i = 0; i < this.invItemList[playerNum].Count; i++)
				{
					myAgent.inventory.InvItemList.Add(this.invItemList[playerNum][i]);
				}
			}
		}
		catch
		{
			string text = "FAILED RETRIEVEINVENTORY 2 - ";
			InvDatabase inventory = myAgent.inventory;
			string text2 = ((inventory != null) ? inventory.ToString() : null);
			string text3 = " - ";
			List<InvItem>[] array = this.invItemList;
			Debug.LogError(text + text2 + text3 + ((array != null) ? array.ToString() : null));
		}
		for (int j = 0; j < myAgent.inventory.InvItemList.Count; j++)
		{
			InvItem invItem2 = myAgent.inventory.InvItemList[j];
			invItem2.invItemRealName = gameController.nameDB.GetName(invItem2.invItemName, "Item");
			invItem2.invItemDescription = gameController.nameDB.GetName(invItem2.invItemName, "Description");
		}
		try
		{
			if (gameController.challenges.Contains("RandomItemsEveryLevel") && myAgent.isPlayer != 0)
			{
				int num = 0;
				int num2 = 0;
				for (int k = 0; k < myAgent.inventory.InvItemList.Count; k++)
				{
					InvItem invItem3 = myAgent.inventory.InvItemList[k];
					if (!invItem3.CantDrop(myAgent) && invItem3.invItemName != "Money")
					{
						myAgent.inventory.DestroyItem(invItem3);
					}
				}
				string text4;
				do
				{
					text4 = gameController.rnd.RandomSelect("RandomItemsEveryLevelMelee", "Items");
					num++;
				}
				while (myAgent.inventory.HasItem(text4) && num < 100);
				if (num < 100)
				{
					InvItem invItem4 = new InvItem();
					invItem4.invItemName = text4;
					invItem4.ItemSetup(false);
					invItem4.invItemCount = invItem4.initCount;
					myAgent.inventory.AddItemPlayerStart(text4, invItem4.invItemCount);
				}
				num = 0;
				do
				{
					text4 = gameController.rnd.RandomSelect("RandomItemsEveryLevelGun", "Items");
					num++;
				}
				while (myAgent.inventory.HasItem(text4) && num < 100);
				if (num < 100)
				{
					InvItem invItem5 = new InvItem();
					invItem5.invItemName = text4;
					invItem5.ItemSetup(false);
					invItem5.invItemCount = invItem5.initCount;
					myAgent.inventory.AddItemPlayerStart(text4, invItem5.invItemCount);
				}
				for (int l = 0; l < 2; l++)
				{
					num = 0;
					do
					{
						text4 = gameController.rnd.RandomSelect("RandomItemsEveryLevelHealing", "Items");
						num++;
					}
					while (myAgent.inventory.HasItem(text4) && num < 100);
					if (num < 100)
					{
						InvItem invItem6 = new InvItem();
						invItem6.invItemName = text4;
						invItem6.ItemSetup(false);
						invItem6.invItemCount = 1;
						myAgent.inventory.AddItemPlayerStart(text4, invItem6.invItemCount);
					}
				}
				for (int m = 0; m < 3; m++)
				{
					InvItem invItem7 = new InvItem();
					do
					{
						num = 0;
						do
						{
							text4 = gameController.rnd.RandomSelect("RandomItemsEveryLevelTool", "Items");
							num++;
						}
						while (myAgent.inventory.HasItem(text4) && num < 100);
						if (num < 100)
						{
							invItem7 = new InvItem();
							invItem7.invItemName = text4;
							invItem7.ItemSetup(false);
							invItem7.invItemCount = invItem7.initCount;
						}
						num2++;
					}
					while (invItem7.isWeapon && num2 < 100);
					if (num2 < 100)
					{
						myAgent.inventory.AddItemPlayerStart(text4, invItem7.invItemCount);
					}
				}
			}
		}
		catch
		{
			string text5 = "FAILED RETRIEVEINVENTORY 2.5 - ";
			InvDatabase inventory2 = myAgent.inventory;
			string text6 = ((inventory2 != null) ? inventory2.ToString() : null);
			string text7 = " - ";
			List<InvItem>[] array2 = this.invItemList;
			Debug.LogError(text5 + text6 + text7 + ((array2 != null) ? array2.ToString() : null));
		}
		try
		{
			if (myAgent.gc.challenges.Contains("NewCharacterEveryLevel"))
			{
				int num3 = 0;
				bool flag;
				do
				{
					num3++;
					flag = false;
					for (int n = 0; n < myAgent.inventory.InvItemList.Count; n++)
					{
						InvItem invItem8 = myAgent.inventory.InvItemList[n];
						if (invItem8.CharacterExclusiveSpecificCharacter(this.previousAgentName[playerNum]) && invItem8.startingItem)
						{
							myAgent.inventory.DestroyItem(invItem8);
							flag = true;
							break;
						}
					}
				}
				while (flag && num3 < 20);
				foreach (InvItem invItem9 in list)
				{
					if (!myAgent.inventory.HasItem(invItem9.invItemName))
					{
						if (!myAgent.inventory.hasEmptySlot())
						{
							for (int num4 = 0; num4 < myAgent.inventory.InvItemList.Count; num4++)
							{
								InvItem invItem10 = myAgent.inventory.InvItemList[num4];
								if (!invItem10.CantDrop(this.previousAgentName[playerNum]))
								{
									Item item = myAgent.inventory.DropItem(invItem10);
									myAgent.inventory.DropItemAtStart(item);
									break;
								}
							}
						}
						bool startingItem = invItem9.startingItem;
						InvItem invItem11 = myAgent.inventory.AddItem(invItem9);
						invItem11.justAddedForNewCharacterEveryLevel = false;
						invItem11.startingItem = startingItem;
					}
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 3");
		}
		try
		{
			if (this.invItemList[playerNum] == null)
			{
				Debug.LogError("Couldn't retrieve inventory for player " + playerNum.ToString());
				return;
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 4");
		}
		try
		{
			foreach (InvItem invItem12 in this.invItemList[playerNum])
			{
				invItem12.agent = myAgent;
				invItem12.database = myAgent.inventory;
				invItem12.invInterface = myAgent.mainGUI.invInterface;
				if (invItem12.invItemName == "Money")
				{
					Debug.Log("Money Test: " + ((myAgent != null) ? myAgent.ToString() : null) + " - " + invItem12.invItemCount.ToString());
					base.StartCoroutine(this.SetInventoryMoney(myAgent, invItem12));
				}
			}
			this.invItemList[playerNum] = null;
			Debug.Log("Money Test 2: " + ((myAgent != null) ? myAgent.ToString() : null) + " - " + myAgent.inventory.money.invItemCount.ToString());
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 5");
		}
		try
		{
			if (this.equippedWeapon[playerNum] != null && this.equippedWeapon[playerNum].invItemName != null)
			{
				InvItem invItem13 = myAgent.inventory.FindItemWithCount(this.equippedWeapon[playerNum].invItemName, this.equippedWeapon[playerNum].invItemCount);
				if (invItem13 != null)
				{
					invItem13.equipped = false;
					myAgent.inventory.EquipWeapon(invItem13, false);
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 6");
		}
		try
		{
			if ((!gameController.challenges.Contains("NewCharacterEveryLevel") || (myAgent.isPlayer == 0 && myAgent.playerColor == 0)) && this.equippedSpecialAbility[playerNum] != null && this.equippedSpecialAbility[playerNum].invItemName != null)
			{
				this.equippedSpecialAbility[playerNum].equipped = false;
				myAgent.statusEffects.GiveSpecialAbility(this.equippedSpecialAbility[playerNum].invItemName);
				if (myAgent.inventory.equippedSpecialAbility != null)
				{
					try
					{
						if (myAgent.inventory.equippedSpecialAbility.itemType == "WeaponProjectile")
						{
							myAgent.inventory.equippedSpecialAbility.invItemCount = this.specialAbilityCount[playerNum];
						}
						if (myAgent.agentName == "Firefighter" && myAgent.oma.superSpecialAbility)
						{
							myAgent.inventory.equippedSpecialAbility.invItemCount = myAgent.inventory.equippedSpecialAbility.initCount;
						}
					}
					catch
					{
					}
				}
				if (myAgent.isPlayer > 0 && myAgent.localPlayer)
				{
					myAgent.inventory.buffDisplay.AddSpecialAbility();
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 7");
		}
		try
		{
			if (this.equippedArmor[playerNum] != null && this.equippedArmor[playerNum].invItemName != null)
			{
				InvItem invItem14 = myAgent.inventory.FindItemWithCount(this.equippedArmor[playerNum].invItemName, this.equippedArmor[playerNum].invItemCount);
				if (invItem14 != null)
				{
					invItem14.equipped = false;
					myAgent.inventory.EquipArmor(invItem14, false);
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 8");
		}
		try
		{
			if (this.equippedArmorHead[playerNum] != null && this.equippedArmorHead[playerNum].invItemName != null)
			{
				InvItem invItem15 = myAgent.inventory.FindItemWithCount(this.equippedArmorHead[playerNum].invItemName, this.equippedArmorHead[playerNum].invItemCount);
				if (invItem15 != null)
				{
					invItem15.equipped = false;
					if (!gameController.challenges.Contains("NewCharacterEveryLevel") || (myAgent.isPlayer == 0 && myAgent.playerColor == 0) || !this.equippedArmorHead[playerNum].permanentHeadPiece)
					{
						myAgent.inventory.EquipArmorHead(invItem15, false);
					}
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 9");
		}
		try
		{
			if ((!gameController.challenges.Contains("NewCharacterEveryLevel") || (myAgent.isPlayer == 0 && myAgent.playerColor == 0)) && this.defaultArmorHead[playerNum] != null && this.defaultArmorHead[playerNum].invItemName != null)
			{
				myAgent.inventory.defaultArmorHead = this.defaultArmorHead[playerNum];
				myAgent.agentHitboxScript.prevDir = "XX";
				if (gameController.serverPlayer && myAgent.isPlayer != 0 && myAgent.inventory.defaultArmorHead != null)
				{
					myAgent.oma.startingHeadPiece = myAgent.oma.convertArmorHeadToInt(myAgent.inventory.defaultArmorHead.invItemName);
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 10");
		}
		try
		{
			if ((myAgent.agentName == "Slavemaster" || myAgent.statusEffects.hasSpecialAbility("Enslave")) && myAgent.isPlayer != 0)
			{
				InvItem invItem16 = myAgent.inventory.FindItem("SlaveHelmetRemote");
				if (invItem16 != null)
				{
					invItem16.invItemCount = 3;
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 11");
		}
		try
		{
			myAgent.inventory.RechargeItemsFully();
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 12");
		}
		try
		{
			if ((myAgent.statusEffects.hasTrait("ReloadWeaponsNewLevel") || myAgent.statusEffects.hasTrait("ReloadWeaponsNewLevel2")) && (myAgent.localPlayer || myAgent.isPlayer == 0))
			{
				foreach (InvItem invItem17 in myAgent.inventory.InvItemList)
				{
					if (invItem17.itemType == "WeaponProjectile" && !invItem17.noRefills && !invItem17.Categories.Contains("NotRealWeapons"))
					{
						if (myAgent.statusEffects.hasTrait("ReloadWeaponsNewLevel"))
						{
							invItem17.invItemCount += (int)((float)invItem17.maxAmmo * 0.4f);
						}
						else if (myAgent.statusEffects.hasTrait("ReloadWeaponsNewLevel2"))
						{
							invItem17.invItemCount += (int)((float)invItem17.maxAmmo * 0.65f);
						}
						if (invItem17.invItemCount > invItem17.maxAmmo)
						{
							invItem17.invItemCount = invItem17.maxAmmo;
						}
					}
				}
				if (myAgent.inventory.equippedSpecialAbility != null && myAgent.inventory.equippedSpecialAbility.itemType == "WeaponProjectile")
				{
					myAgent.inventory.equippedSpecialAbility.invItemCount = myAgent.inventory.equippedSpecialAbility.initCount;
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 13");
		}
		try
		{
			if ((myAgent.statusEffects.hasTrait("MoneyAtLevelStart") || myAgent.statusEffects.hasTrait("MoneyAtLevelStart2")) && ((myAgent.isPlayer != 0 && myAgent.localPlayer) || (gameController.serverPlayer && myAgent.isPlayer == 0)))
			{
				myAgent.AddMoneyAtPlayerStart();
			}
			if (myAgent.statusEffects.hasStatusEffect("Revenue") && ((myAgent.isPlayer != 0 && myAgent.localPlayer) || (gameController.serverPlayer && myAgent.isPlayer == 0)))
			{
				myAgent.AddRevenueAtPlayerStart();
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVEINVENTORY 13");
		}
		gameController = null;
	}

	private IEnumerator SetInventoryMoney(Agent myAgent, InvItem myInvItem)
	{
		GameController gc = GameController.gameController;
		while (!gc.loadCompleteReally)
		{
			yield return null;
		}
		Debug.Log("Money Test 3: " + ((myAgent != null) ? myAgent.ToString() : null) + " - " + myInvItem.invItemCount.ToString());
		myAgent.inventory.money = myInvItem;
		myAgent.inventory.MoneyCheck();
		yield break;
	}

	public void RetrieveStatusEffects(int playerNum, Agent npcAgent)
	{
		base.StartCoroutine(this.RetrieveStatusEffects2(playerNum, npcAgent));
	}

	public IEnumerator RetrieveStatusEffects2(int playerNum, Agent npcAgent)
	{
		GameController gc = GameController.gameController;
		Agent myAgent = null;
		while (gc.clientRestoringCharacter && !gc.loadedClientData)
		{
			yield return null;
		}
		do
		{
			if (gc.multiplayerMode && playerNum > 0)
			{
				for (int i = 0; i < gc.playerAgentList.Count; i++)
				{
					if (gc.playerAgentList[i].playerColor == playerNum)
					{
						myAgent = gc.playerAgentList[i];
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < gc.playerAgentList.Count; j++)
				{
					if (gc.playerAgentList[j].isPlayer == playerNum)
					{
						myAgent = gc.playerAgentList[j];
						break;
					}
				}
			}
			if (myAgent == null)
			{
				myAgent = npcAgent;
			}
			if (myAgent == null)
			{
				yield return null;
			}
		}
		while (myAgent == null);
		this.RetrieveStatusEffects3(myAgent, playerNum, npcAgent);
		yield break;
	}

	public void RetrieveStatusEffects3(Agent myAgent, int playerNum, Agent npcAgent)
	{
		Debug.Log(string.Concat(new string[]
		{
			"RetrieveStatusEffects3: ",
			(myAgent != null) ? myAgent.ToString() : null,
			" - ",
			playerNum.ToString(),
			" - ",
			(npcAgent != null) ? npcAgent.ToString() : null
		}));
		List<Trait> list = new List<Trait>();
		if (myAgent.gc.challenges.Contains("NewCharacterEveryLevel"))
		{
			foreach (Trait trait in myAgent.statusEffects.TraitList)
			{
				if (trait.justAddedForNewCharacterEveryLevel)
				{
					list.Add(trait);
				}
			}
		}
		if (this.statusEffectList[playerNum] == null)
		{
			Debug.LogError("Couldn't retrieve status effects for player " + playerNum.ToString());
			return;
		}
		myAgent.statusEffects.StatusEffectList = this.statusEffectList[playerNum];
		myAgent.statusEffects.TraitList = this.traitList[playerNum];
		bool flag;
		do
		{
			flag = false;
			foreach (StatusEffect statusEffect in this.statusEffectList[playerNum])
			{
				if (!statusEffect.keepBetweenLevels || statusEffect.curTime == 0)
				{
					this.statusEffectList[playerNum].Remove(statusEffect);
					if (!myAgent.localPlayer)
					{
						myAgent.statusEffects.StatusEffectList.Remove(statusEffect);
					}
					flag = true;
					using (List<Trait>.Enumerator enumerator = this.traitList[playerNum].GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Trait trait2 = enumerator.Current;
							if (trait2.traitName == statusEffect.statusEffectName)
							{
								this.traitList[playerNum].Remove(trait2);
								if (!myAgent.localPlayer)
								{
									myAgent.statusEffects.TraitList.Remove(trait2);
									break;
								}
								break;
							}
						}
						break;
					}
				}
			}
			foreach (Trait trait3 in this.traitList[playerNum])
			{
				if (myAgent.gc.challenges.Contains("NewCharacterEveryLevel") && (myAgent.isPlayer != 0 || myAgent.playerColor != 0) && !trait3.addedInGame)
				{
					this.traitList[playerNum].Remove(trait3);
					if (!myAgent.localPlayer)
					{
						myAgent.statusEffects.TraitList.Remove(trait3);
					}
					flag = true;
					break;
				}
			}
		}
		while (flag);
		if (myAgent.gc.challenges.Contains("NewCharacterEveryLevel"))
		{
			foreach (Trait trait4 in list)
			{
				this.traitList[playerNum].Add(trait4);
				trait4.justAddedForNewCharacterEveryLevel = false;
			}
		}
		try
		{
			foreach (Trait trait5 in this.traitList[playerNum])
			{
				if (trait5.requiresUpdates)
				{
					myAgent.statusEffects.StartCoroutine(myAgent.statusEffects.UpdateTrait(trait5));
				}
			}
		}
		catch
		{
			Debug.LogError("Error: Couldn't finish UpdateTraits in SessionData");
		}
		try
		{
			foreach (StatusEffect statusEffect2 in this.statusEffectList[playerNum])
			{
				myAgent.StartCoroutine(myAgent.statusEffects.UpdateStatusEffect(statusEffect2, true));
			}
		}
		catch
		{
			Debug.LogError("Error: Couldn't finish UpdateStatusEffects in SessionData");
		}
		base.StartCoroutine(this.RetrieveStatusEffects4(playerNum, npcAgent));
		this.statusEffectList[playerNum] = null;
		this.traitList[playerNum] = null;
	}

	private IEnumerator RetrieveStatusEffects4(int playerNum, Agent npcAgent)
	{
		yield return null;
		GameController gc = GameController.gameController;
		string[] array = new string[6];
		array[0] = "RetrieveStatusEffects4: ";
		array[1] = playerNum.ToString();
		array[2] = " - ";
		array[3] = ((npcAgent != null) ? npcAgent.ToString() : null);
		array[4] = " - ";
		int num = 5;
		Agent playerAgent = gc.playerAgent;
		array[num] = ((playerAgent != null) ? playerAgent.ToString() : null);
		Debug.Log(string.Concat(array));
		Agent myAgent = null;
		while (gc.playerAgent == null)
		{
			yield return null;
		}
		try
		{
			if (gc.multiplayerMode && playerNum > 0)
			{
				for (int i = 0; i < gc.playerAgentList.Count; i++)
				{
					if (gc.playerAgentList[i].playerColor == playerNum)
					{
						myAgent = gc.playerAgentList[i];
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < gc.playerAgentList.Count; j++)
				{
					if (gc.playerAgentList[j].isPlayer == playerNum)
					{
						myAgent = gc.playerAgentList[j];
						break;
					}
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 1");
		}
		if (myAgent == null)
		{
			myAgent = npcAgent;
		}
		try
		{
			if (gc.serverPlayer || myAgent.localPlayer)
			{
				myAgent.ghost = this.ghost[playerNum];
			}
			if (!gc.challenges.Contains("NewCharacterEveryLevel") || (myAgent.isPlayer == 0 && myAgent.playerColor == 0))
			{
				myAgent.zombified = this.zombified[playerNum];
				myAgent.loud = this.loud[playerNum];
				myAgent.shapeShifter = this.shapeShifter[playerNum];
				try
				{
					myAgent.electronic = this.electronic[playerNum];
				}
				catch
				{
				}
				try
				{
					myAgent.oma.bodyGuarded = this.bodyGuarded[playerNum];
					if (myAgent.oma.bodyGuarded)
					{
						myAgent.SpawnNewMapMarker();
					}
				}
				catch
				{
				}
				myAgent.inhuman = this.inhuman[playerNum];
				try
				{
					myAgent.beast = this.beast[playerNum];
				}
				catch
				{
				}
				myAgent.enforcer = this.enforcer[playerNum];
				try
				{
					myAgent.firefighter = this.firefighter[playerNum];
				}
				catch
				{
				}
				myAgent.timeSinceLastTookDrugs = this.timeSinceLastTookDrugs[playerNum];
				myAgent.agentHitboxScript.SetShirtless(this.shirtless[playerNum]);
				myAgent.agentHitboxScript.SetPantsless(this.pantsless[playerNum]);
				if (myAgent.shirtless || myAgent.pantsless)
				{
					myAgent.objectSprite.agentColorDirty = true;
					myAgent.objectSprite.RefreshRenderer();
				}
				try
				{
					myAgent.upperCrusty = this.upperCrusty[playerNum];
				}
				catch
				{
				}
				try
				{
					myAgent.aboveTheLaw = this.aboveTheLaw[playerNum];
				}
				catch
				{
				}
				try
				{
					myAgent.copsDontCare = this.copsDontCare[playerNum];
				}
				catch
				{
				}
				try
				{
					myAgent.confused = this.confused[playerNum];
					if (!gc.challenges.Contains("NewCharacterEveryLevel"))
					{
						try
						{
							myAgent.diminutive = this.diminutive[playerNum];
						}
						catch
						{
						}
					}
					myAgent.enslavedByPlayer = this.enslavedByPlayer[playerNum];
					try
					{
						myAgent.oma.superSpecialAbility = this.superSpecialAbility[playerNum];
					}
					catch
					{
					}
					if (myAgent.oma.superSpecialAbility && !gc.serverPlayer && myAgent.localPlayer)
					{
						myAgent.objectMult.CallCmdSetSuperSpecial(true);
					}
					myAgent.mutinous = this.mutinous[playerNum];
					try
					{
						myAgent.preventsMindControl = this.preventsMindControl[playerNum];
						myAgent.preventStatusEffects = this.preventStatusEffects[playerNum];
						myAgent.wontFlee = this.wontFlee[playerNum];
						myAgent.mustFlee = this.mustFlee[playerNum];
						myAgent.originalWerewolf = this.originalWerewolf[playerNum];
						myAgent.ownersNotHostile = this.ownersNotHostile[playerNum];
						myAgent.bigCollider = this.bigCollider[playerNum];
						myAgent.hasMindControl = this.hasMindControl[playerNum];
						myAgent.bodyguardedWantsRevenge = this.bodyguardedWantsRevenge[playerNum];
					}
					catch
					{
					}
					myAgent.hardToSeeFromDistance = this.hardToSeeFromDistance[playerNum];
					myAgent.feelingLucky = this.feelingLucky[playerNum];
					myAgent.feelingUnlucky = this.feelingUnlucky[playerNum];
					myAgent.scary = this.scary[playerNum];
					myAgent.scary2 = this.scary2[playerNum];
					goto IL_06F0;
				}
				catch
				{
					Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 3");
					goto IL_06F0;
				}
			}
			try
			{
				bool flag = false;
				for (int k = 0; k < myAgent.statusEffects.TraitList.Count; k++)
				{
					Trait trait = myAgent.statusEffects.TraitList[k];
					if (trait.traitName == "UpperCrusty" && trait.addedInGame)
					{
						flag = true;
					}
				}
				if (flag)
				{
					myAgent.upperCrusty = this.upperCrusty[playerNum];
				}
			}
			catch
			{
			}
			IL_06F0:;
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 2");
		}
		try
		{
			if (myAgent.statusEffects.hasTrait("EveryoneHatesZombie") && gc.serverPlayer)
			{
				myAgent.StartCoroutine(myAgent.SpawnDangerMajorMinorLate());
				myAgent.hasDangerMajorMinor = true;
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 4");
		}
		try
		{
			if ((myAgent.ghost || (myAgent.health <= 0f && (myAgent.isPlayer > 0 || myAgent.playerColor != 0))) && (gc.serverPlayer || myAgent.localPlayer))
			{
				string[] array2 = new string[8];
				array2[0] = "SessionData Ghost 2: ";
				int num2 = 1;
				Agent agent = myAgent;
				array2[num2] = ((agent != null) ? agent.ToString() : null);
				array2[2] = " - ";
				array2[3] = myAgent.playerColor.ToString();
				array2[4] = " - ";
				array2[5] = myAgent.ghost.ToString();
				array2[6] = " - ";
				array2[7] = myAgent.health.ToString();
				Debug.Log(string.Concat(array2));
				base.StartCoroutine(this.RespawnAsGhostWhenPossible(myAgent));
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 5");
		}
		try
		{
			if (myAgent.statusEffects.hasTrait("Diminutive") || (this.diminutive[playerNum] && !gc.challenges.Contains("NewCharacterEveryLevel")))
			{
				myAgent.oma.diminutive = true;
				myAgent.agentSpriteTransform.localScale = new Vector3(0.666666f, 0.666666f, myAgent.agentSpriteTransform.localScale.z);
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 6");
		}
		try
		{
			if (myAgent.statusEffects.hasTrait("RollerSkates") || myAgent.statusEffects.hasTrait("RollerSkates2"))
			{
				myAgent.movement.SetPhysics("Normal");
				myAgent.GetComponent<CircleCollider2D>().sharedMaterial = myAgent.movement.bouncyLightPhysics;
				myAgent.agentHitboxScript.footwear1.gameObject.SetActive(true);
				myAgent.agentHitboxScript.footwear2.gameObject.SetActive(true);
				myAgent.agentHitboxScript.footwear1WB.gameObject.SetActive(true);
				myAgent.agentHitboxScript.footwear2WB.gameObject.SetActive(true);
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 6.5");
		}
		try
		{
			if (myAgent.statusEffects.hasTrait("BigCollider"))
			{
				myAgent.bigCollider = true;
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 6.5");
		}
		try
		{
			if (myAgent.statusEffects.hasTrait("AlwaysCrit"))
			{
				myAgent.critChance += 100;
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 6.7");
		}
		try
		{
			if (myAgent.isPlayer > 0 || myAgent.playerColor != 0)
			{
				if (myAgent.localPlayer)
				{
					foreach (Trait trait2 in myAgent.statusEffects.TraitList)
					{
						if (!myAgent.statusEffects.hasStatusEffect(trait2.traitName) && trait2.addedInGame && !myAgent.statusEffects.myStatusEffectDisplay.HasPiece(trait2.traitName))
						{
							myAgent.statusEffects.myTraitDisplay.AddDisplayPiece(null, trait2);
						}
					}
					foreach (StatusEffect statusEffect in myAgent.statusEffects.StatusEffectList)
					{
						if (statusEffect.statusEffectName != "Ghost" && !myAgent.statusEffects.myStatusEffectDisplay.HasPiece(statusEffect.statusEffectName))
						{
							myAgent.statusEffects.myStatusEffectDisplay.AddDisplayPiece(statusEffect, null);
						}
					}
					myAgent.statusEffects.myStatusEffectDisplay.RefreshStatusEffectText();
					myAgent.statusEffects.myTraitDisplay.RefreshStatusEffectText();
				}
				if (myAgent.statusEffects.hasStatusEffect("InDebt"))
				{
					myAgent.statusEffects.RemoveStatusEffect("InDebt");
					myAgent.statusEffects.AddStatusEffect("InDebt2", false, true);
					if (myAgent.localPlayer)
					{
						myAgent.statusEffects.myTraitDisplay.RefreshStatusEffectText();
					}
				}
				else if (myAgent.statusEffects.hasStatusEffect("InDebt2"))
				{
					myAgent.statusEffects.RemoveStatusEffect("InDebt2");
					myAgent.statusEffects.AddStatusEffect("InDebt3", false, true);
					if (myAgent.localPlayer)
					{
						myAgent.statusEffects.myTraitDisplay.RefreshStatusEffectText();
					}
					if (gc.serverPlayer && gc.multiplayerMode && myAgent.isPlayer != 0 && !myAgent.localPlayer)
					{
						myAgent.objectMult.CallRpcSpawnAssassins();
					}
				}
				else if (myAgent.statusEffects.hasStatusEffect("InDebt3") && gc.serverPlayer && gc.multiplayerMode && myAgent.isPlayer != 0 && !myAgent.localPlayer)
				{
					myAgent.objectMult.CallRpcSpawnAssassins();
				}
				if (myAgent.statusEffects.hasTrait("MustPayCops"))
				{
					if (myAgent.statusEffects.hasStatusEffect("OweCops1"))
					{
						myAgent.statusEffects.RemoveStatusEffect("OweCops1");
						myAgent.statusEffects.AddStatusEffect("OweCops2", false, true);
						if (myAgent.localPlayer)
						{
							myAgent.statusEffects.myTraitDisplay.RefreshStatusEffectText();
						}
					}
					else if (!myAgent.statusEffects.hasStatusEffect("OweCops2"))
					{
						myAgent.statusEffects.AddStatusEffect("OweCops1", false, true);
						if (myAgent.localPlayer)
						{
							myAgent.statusEffects.myTraitDisplay.RefreshStatusEffectText();
						}
					}
				}
			}
		}
		catch
		{
			Debug.LogError("FAILED RETRIEVESTATUSEFFECTS 7");
		}
		if (myAgent.hasEmployer && gc.serverPlayer)
		{
			if (myAgent.statusEffects.hasTrait("GenericAgentsAligned"))
			{
				myAgent.statusEffects.AddTrait("GenericAgentsAligned", false, true);
			}
			if (myAgent.statusEffects.hasTrait("MafiaAligned"))
			{
				myAgent.statusEffects.AddTrait("MafiaAligned", false, true);
			}
			if (myAgent.statusEffects.hasTrait("Likeable"))
			{
				myAgent.statusEffects.AddTrait("Likeable", false, true);
			}
			if (myAgent.statusEffects.hasTrait("Likeable2"))
			{
				myAgent.statusEffects.AddTrait("Likeable2", false, true);
			}
			if (myAgent.statusEffects.hasTrait("Unlikeable"))
			{
				myAgent.statusEffects.AddTrait("Unlikeable", false, true);
			}
			if (myAgent.statusEffects.hasTrait("TheLaw"))
			{
				myAgent.statusEffects.AddTrait("TheLaw", false, true);
			}
			if (myAgent.statusEffects.hasTrait("HatesCrepes"))
			{
				myAgent.statusEffects.AddTrait("HatesCrepes", false, true);
			}
			if (myAgent.statusEffects.hasTrait("HatesBlahds"))
			{
				myAgent.statusEffects.AddTrait("HatesBlahds", false, true);
			}
			if (myAgent.statusEffects.hasTrait("HatesScientist"))
			{
				myAgent.statusEffects.AddTrait("HatesScientist", false, true);
			}
			if (myAgent.statusEffects.hasTrait("HatesGorilla"))
			{
				myAgent.statusEffects.AddTrait("HatesGorilla", false, true);
			}
			if (myAgent.statusEffects.hasTrait("DontHitOwnKind"))
			{
				myAgent.statusEffects.AddTrait("DontHitOwnKind", false, true);
			}
		}
		string text = "RetrievedAllData: ";
		Agent agent2 = myAgent;
		Debug.Log(text + ((agent2 != null) ? agent2.ToString() : null) + " - " + myAgent.playerUniqueID);
		myAgent.retrievedAllData = true;
		if (gc.clientRestoringCharacter && myAgent.isPlayer == 1 && myAgent.localPlayer && !gc.serverPlayer)
		{
			myAgent.objectMult.LoadSavedClient();
			gc.clientRestoringCharacter = false;
		}
		if (myAgent.agentName == "Zombie")
		{
			myAgent.objectSprite.agentColorDirty = true;
			myAgent.agentHitboxScript.MustRefresh();
		}
		if (myAgent.oma.superSpecialAbility && gc.loadLevel.LevelContainsMayor())
		{
			string text2 = myAgent.agentName;
			if (text2 != null)
			{
				uint num3 = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num3 <= 1634587502U)
				{
					if (num3 <= 522907764U)
					{
						if (num3 != 210446469U)
						{
							if (num3 == 522907764U)
							{
								if (text2 == "Guard2")
								{
									if (myAgent.strengthStatMod < 2)
									{
										myAgent.SetStrength(2);
									}
									if (myAgent.enduranceStatMod < 2)
									{
										myAgent.SetEndurance(2);
									}
									if (myAgent.accuracyStatMod < 3)
									{
										myAgent.SetAccuracy(3);
									}
									if (myAgent.speedStatMod < 2)
									{
										myAgent.SetSpeed(2);
									}
								}
							}
						}
						else if (text2 == "Gorilla")
						{
							if (!myAgent.statusEffects.hasTrait("FollowersExtraHealth"))
							{
								myAgent.statusEffects.AddTrait("FollowersExtraHealth");
							}
						}
					}
					else if (num3 != 523596165U)
					{
						if (num3 != 571505763U)
						{
							if (num3 == 1634587502U)
							{
								if (text2 == "Firefighter")
								{
									if (myAgent.inventory.equippedSpecialAbility != null)
									{
										myAgent.inventory.equippedSpecialAbility.invItemCount = myAgent.inventory.equippedSpecialAbility.initCount;
									}
								}
							}
						}
						else if (text2 == "Thief")
						{
							myAgent.inventory.AddItemOrDrop("SkeletonKey", 1);
							myAgent.inventory.AddItemOrDrop("SafeCrackingTool", 1);
						}
					}
					else if (text2 == "Businessman")
					{
						if (myAgent.statusEffects.hasTrait("FeelingGood"))
						{
							myAgent.statusEffects.AddStatusEffect("Fast", false);
							myAgent.statusEffects.AddStatusEffect("KillerThrower", false);
							myAgent.statusEffects.AddStatusEffect("ResistDamageMed", false);
							myAgent.statusEffects.AddStatusEffect("Accurate", false);
						}
					}
				}
				else if (num3 <= 2222093101U)
				{
					if (num3 != 1714463558U)
					{
						if (num3 != 2203525375U)
						{
							if (num3 == 2222093101U)
							{
								if (text2 == "UpperCruster")
								{
									if (myAgent.enduranceStatMod < 2)
									{
										myAgent.SetEndurance(2);
									}
									if (myAgent.speedStatMod < 2)
									{
										myAgent.SetSpeed(2);
									}
									if (!myAgent.statusEffects.hasTrait("UpperCrusty"))
									{
										myAgent.statusEffects.AddTrait("UpperCrusty");
									}
									myAgent.agentHitboxScript.legsColor = new Color32(74, 74, 74, byte.MaxValue);
								}
							}
						}
						else if (text2 == "Zombie")
						{
							if (myAgent.strengthStatMod < 3)
							{
								myAgent.SetStrength(3);
							}
							if (myAgent.enduranceStatMod < 2)
							{
								myAgent.SetEndurance(2);
								myAgent.health = myAgent.healthMax;
								if (myAgent.isPlayer > 0 && myAgent.localPlayer)
								{
									myAgent.healthBar.StartChange();
								}
								else if (!myAgent.localPlayer && myAgent.agentHealthBar != null)
								{
									myAgent.agentHealthBar.ChangeHealth();
								}
							}
							if (myAgent.speedStatMod < 2)
							{
								myAgent.SetSpeed(2);
							}
						}
					}
					else if (text2 == "Slavemaster")
					{
						myAgent.statusEffects.RemoveTrait("RandomPeopleSecretHate");
					}
				}
				else if (num3 != 2693763909U)
				{
					if (num3 != 3447164501U)
					{
						if (num3 == 3705551377U)
						{
							if (text2 == "Scientist")
							{
								myAgent.inventory.AddItemOrDrop("CritterUpper", 3);
								myAgent.inventory.AddItemOrDrop("CyanidePill", 3);
								myAgent.inventory.AddItemOrDrop("ElectroPill", 3);
								myAgent.inventory.AddItemOrDrop("Giantizer", 3);
								myAgent.inventory.AddItemOrDrop("RagePoison", 3);
								myAgent.inventory.AddItemOrDrop("KillerThrower", 3);
								myAgent.inventory.AddItemOrDrop("Shrinker", 3);
								myAgent.inventory.AddItemOrDrop("Steroids", 3);
							}
						}
					}
					else if (text2 == "Soldier")
					{
						if (myAgent.accuracyStatMod < 4)
						{
							myAgent.SetAccuracy(4);
						}
					}
				}
				else if (text2 == "Cop2")
				{
					if (myAgent.strengthStatMod < 2)
					{
						myAgent.SetStrength(2);
					}
					if (myAgent.enduranceStatMod < 3)
					{
						myAgent.SetEndurance(3);
					}
					if (myAgent.accuracyStatMod < 3)
					{
						myAgent.SetAccuracy(3);
					}
					if (myAgent.speedStatMod < 2)
					{
						myAgent.SetSpeed(2);
					}
					myAgent.inventory.startingHeadPiece = "Cop2Hat";
				}
			}
		}
		yield break;
	}

	private IEnumerator RespawnAsGhostWhenPossible(Agent myAgent)
	{
		while (!myAgent.gc.loadComplete)
		{
			yield return null;
		}
		myAgent.statusEffects.RespawnAsGhost(true, true);
		yield break;
	}

	public void FinalRetrieve()
	{
	}

	public void ClearDebtAndInvestments()
	{
		for (int i = 0; i < 30; i++)
		{
			try
			{
				this.debtAmount[i] = 0;
				this.investment[i] = 0;
				this.revenueAmount[i] = 0;
			}
			catch
			{
			}
		}
	}

	public void ClearData()
	{
		Debug.Log("CLEAR DATA");
		GameController gameController = GameController.gameController;
		for (int i = 0; i < 30; i++)
		{
			if (this.endStats[i] != null)
			{
				this.ClearDataIndividual(i);
			}
		}
		for (int j = 0; j < 4; j++)
		{
			this.fourPlayerActive[j] = false;
		}
		this.syringesIdentified.Clear();
		this.syringeReferences.Clear();
		this.syringeColorsAvailable.Clear();
		gameController.syringesIdentified.Clear();
		gameController.syringeReferences.Clear();
		gameController.syringeColorsAvailable.Clear();
		this.questItemsGiven.Clear();
		this.availableAgentsNewCharacterEveryLevel.Clear();
		this.continues = 3;
		this.levelTheme = -1;
		this.stockPrice = 1f;
		this.currentStockPrice = 1f;
		this.agentsCompletedBigQuest.Clear();
		if (gameController.debugMode)
		{
			gameController.levelTheme = gameController.originalLevelTheme;
		}
		else
		{
			gameController.levelTheme = 0;
		}
		if (gameController.levelType == "HomeBase")
		{
			gameController.justCameFromHomeBase = true;
		}
		gameController.levelType = "Normal";
		this.gameCode = "";
	}

	public void ClearDataIndividual(int i)
	{
		GameController gameController = GameController.gameController;
		this.endStats[i].killed = 0;
		this.endStats[i].knockedOut = 0;
		this.endStats[i].indirectlyKilled = 0;
		this.endStats[i].innocentsKilled = 0;
		this.endStats[i].angered = 0;
		this.endStats[i].damageTaken = 0;
		this.endStats[i].timeTaken = 0f;
		this.endStats[i].destruction = 0;
		this.endStats[i].stoleItems = 0;
		this.endStats[i].treasuresFound = 0;
		this.endStats[i].moneyFound = 0;
		this.endStats[i].moneySpent = 0;
		this.endStats[i].itemsUsed = 0;
		this.endStats[i].gunsUsed = false;
		this.endStats[i].meleeUsed = false;
		this.skillLevel[i] = 1;
		this.skillPoints[i] = 0;
		try
		{
			if (gameController.sessionDataBig.challenges.Contains("QuickGame") && !gameController.loadLevel.quittingToMainMenu)
			{
				this.electionScore[i] = -3;
			}
			else
			{
				this.electionScore[i] = -5;
			}
		}
		catch
		{
		}
		try
		{
			this.electionBribedMob[i] = false;
		}
		catch
		{
		}
		try
		{
			this.setInitialCategories[i] = false;
			this.category1[i] = "";
			this.category2[i] = "";
			this.category3[i] = "";
		}
		catch
		{
		}
		this.drankAlcoholicBeverages[i] = 0;
		try
		{
			this.firesExtinguished[i] = 0;
		}
		catch
		{
		}
		try
		{
			this.mechHealth[i] = 0;
		}
		catch
		{
		}
		this.usedOnlyFists[i] = 0;
		this.gangbangersKilled = 0;
		this.gravestonesDestroyed = 0;
		this.timeTakenTotal = 0f;
		this.critChance[i] = 0;
		this.debtAmount[i] = 0;
		try
		{
			this.revenueAmount[i] = 0;
		}
		catch
		{
		}
		try
		{
			this.investment[i] = 0;
		}
		catch
		{
		}
		try
		{
			this.specialAbilityCount[i] = 0;
		}
		catch
		{
		}
		this.levelsGained[i] = 0;
		this.deathMethod[i] = "";
		this.deathMethodItem[i] = "";
		this.deathMethodObject[i] = "";
		this.deathKiller[i] = "";
		this.agentOriginalName[i] = "";
		this.previousAgentName[i] = "";
		this.agentName[i] = "";
		this.ClearNormalData(i);
	}

	public void ClearNPCData()
	{
		for (int i = 6; i < 30; i++)
		{
			if (this.filled[i])
			{
				this.filled[i] = false;
				this.agentName[i] = "";
				this.agentOriginalName[i] = "";
				this.gender[i] = "";
				this.firstName[i] = "";
				this.lastName[i] = "";
				this.ClearNormalData(i);
				this.endStats[i] = null;
			}
		}
	}

	public void ClearNormalData(int i)
	{
		this.filled[i] = false;
		this.health[i] = 0f;
		this.healthMax[i] = 0f;
		this.ghost[i] = false;
		this.zombified[i] = false;
		this.loud[i] = false;
		this.shapeShifter[i] = false;
		try
		{
			this.electronic[i] = false;
		}
		catch
		{
		}
		try
		{
			this.bodyGuarded[i] = false;
		}
		catch
		{
		}
		this.inhuman[i] = false;
		try
		{
			this.beast[i] = false;
		}
		catch
		{
		}
		this.enforcer[i] = false;
		try
		{
			this.firefighter[i] = false;
		}
		catch
		{
		}
		this.shirtless[i] = false;
		this.pantsless[i] = false;
		this.scary[i] = false;
		this.scary2[i] = false;
		try
		{
			this.ownersNotHostile[i] = false;
		}
		catch
		{
		}
		try
		{
			this.bigCollider[i] = false;
		}
		catch
		{
		}
		try
		{
			this.hasMindControl[i] = false;
		}
		catch
		{
		}
		try
		{
			this.bodyguardedWantsRevenge[i] = false;
		}
		catch
		{
		}
		this.feelingLucky[i] = false;
		this.feelingUnlucky[i] = false;
		this.confused[i] = false;
		this.diminutive[i] = false;
		this.upperCrusty[i] = false;
		try
		{
			this.aboveTheLaw[i] = false;
		}
		catch
		{
		}
		try
		{
			this.copsDontCare[i] = false;
		}
		catch
		{
		}
		this.enslavedByPlayer[i] = false;
		this.mutinous[i] = false;
		try
		{
			this.preventsMindControl[i] = false;
			this.preventStatusEffects[i] = false;
			this.wontFlee[i] = false;
			this.mustFlee[i] = false;
			this.originalWerewolf[i] = false;
		}
		catch
		{
		}
		try
		{
			this.superSpecialAbility[i] = false;
		}
		catch
		{
		}
		this.hardToSeeFromDistance[i] = 1f;
		this.timeSinceLastTookDrugs[i] = 0f;
		this.enduranceStatDefault[i] = 0;
		this.enduranceStatMod[i] = 0;
		this.speedMax[i] = 0;
		this.speedStatDefault[i] = 0;
		this.speedStatMod[i] = 0;
		this.strength[i] = 0;
		this.strengthMax[i] = 0;
		this.strengthStatDefault[i] = 0;
		this.strengthStatMod[i] = 0;
		this.accuracyStatDefault[i] = 0;
		this.accuracyStatMod[i] = 0;
		this.critChance[i] = 0;
		this.employerNum[i] = 0;
		this.debtAmount[i] = 0;
		try
		{
			this.revenueAmount[i] = 0;
		}
		catch
		{
		}
		try
		{
			this.specialAbilityCount[i] = 0;
		}
		catch
		{
		}
		this.levelsGained[i] = 0;
		this.deathMethod[i] = "";
		this.deathMethodItem[i] = "";
		this.deathMethodObject[i] = "";
		this.deathKiller[i] = "";
		this.agentOriginalName[i] = "";
		this.previousAgentName[i] = "";
		if (i > 0)
		{
			try
			{
				this.bigQuest[i - 1] = "";
				this.bigQuestStatusGame[i - 1] = "";
				this.bigQuestStatusTheme[i - 1] = "";
				this.bigQuestCountGame[i - 1] = 0;
				this.bigQuestCountTheme[i - 1] = 0;
			}
			catch
			{
				Debug.LogError("Error Clearing BigQuests");
			}
			try
			{
				this.debtAmount[i - 1] = 0;
			}
			catch
			{
			}
			try
			{
				this.revenueAmount[i - 1] = 0;
			}
			catch
			{
			}
		}
		this.modMeleeSkill[i] = 0;
		this.modGunSkill[i] = 0;
		this.modToughness[i] = 0;
		this.modVigilant[i] = 0;
		if (this.statusEffectList[i] != null)
		{
			this.statusEffectList[i].Clear();
		}
		if (this.traitList[i] != null)
		{
			this.traitList[i].Clear();
		}
		if (this.invItemList[i] != null)
		{
			this.invItemList[i].Clear();
		}
		try
		{
			if (this.shownTraits[i] != null)
			{
				this.shownTraits[i].Clear();
			}
		}
		catch
		{
		}
		this.equippedWeapon[i] = null;
		this.equippedSpecialAbility[i] = null;
		this.equippedArmor[i] = null;
		this.equippedArmorHead[i] = null;
		this.defaultArmorHead[i] = null;
		this.bodyColor[i] = Color.white;
		this.legsColor[i] = Color.white;
		this.eyesColor[i] = Color.white;
		this.bodyType[i] = "";
		this.bodyColorName[i] = "";
		this.legsColorName[i] = "";
		this.cantShowHairUnderHeadPiece[i] = false;
		this.customCharacterData[i] = null;
	}
}
