using System;
using System.Collections.Generic;
using UnityEngine;

public class SessionDataBig : MonoBehaviour
{
	public static SessionDataBig sessionDataBig;

	public bool loaded;

	public bool gotData;

	public bool setupFirstTime;

	public int checkedNewBuild;

	public string checkedNewBuildBeta;

	public string latestDevlog;

	public bool startedGame;

	public bool passwordProtection;

	public bool passedAttract;

	public bool coopMode;

	public bool fourPlayerMode;

	public bool threePlayer;

	public bool musicOn;

	public int curLevel;

	public int curLevelEndless;

	public int curLevelActual;

	public string newCharacter;

	public string newCharacter2;

	public string newCharacter3;

	public string newCharacter4;

	public SaveCharacterData customData1;

	public SaveCharacterData customData2;

	public SaveCharacterData customData3;

	public SaveCharacterData customData4;

	public string[] hairType;

	public string[] hairColor;

	public string[] facialHairColor;

	public string[] facialHairType;

	public string[] skinColor;

	public Color32[] hairColor32;

	public Color32[] facialHairColor32;

	public Color32[] skinColor32;

	public string[,] CSskinColor;

	public string[,] CShairColor;

	public string[,] CSfacialHairColor;

	public Color32[,] CSskinColor32;

	public Color32[,] CShairColor32;

	public Color32[,] CSfacialHairColor32;

	public string[,] CShairType;

	public string[,] CSfacialHairType;

	public bool[] CSarmorBehindHair;

	public bool[] CScantShowHair;

	public string player1Controller;

	public string player2Controller;

	public string lightingType;

	public int musicVolume;

	public int SFXVolume;

	public string gameLanguage;

	public bool screenShakeDisabled;

	public bool screenShakeHalved;

	public bool freezeFramesDisabled;

	public bool damageNumbersDisabled;

	public bool objectGlowDisabled;

	public bool autoSortInventory;

	public string autoAim;

	public bool pvp;

	public bool slowMotionMenus;

	public bool slowMotionCinematic;

	public bool autoEquipWeapons;

	public bool bloodEnabled;

	public bool soundWhenUnfocused;

	public bool alienFXEnabled;

	public string fontSelection;

	public bool endLevelTimer;

	public string splitScreenMode;

	public string splitScreenModeFourPlayer;

	public bool vSyncEnabled;

	public bool softwareCursor;

	public int monitorNum;

	public float cameraSpeedKeyboard;

	public float cameraSpeedG1;

	public float cameraSpeedG2;

	public float cameraSpeedG3;

	public float cameraSpeedG4;

	public int vibrationG1;

	public int vibrationG2;

	public int vibrationG3;

	public int vibrationG4;

	public string buttonImagesG1;

	public string buttonImagesG2;

	public string buttonImagesG3;

	public string buttonImagesG4;

	public bool swapMouseButtons;

	public int resNum;

	public bool fullScreen;

	public FullScreenMode fullScreenMode;

	public string minimapSetting;

	public bool twitchOn;

	public string twitchName;

	public string twitchChannel;

	public string twitchOAuth;

	public int twitchVoteDuration;

	public bool twitchTraits;

	public bool twitchLevelFeelings;

	public bool twitchRewards;

	public bool fanTranslationsOn;

	public string regionSetting;

	public string proTipText;

	public string generatingFloorText;

	public string proTipEscText;

	public bool multiplayerMode;

	public string multPlayerName;

	public string multGameType;

	public bool dailyRun;

	public string dailyRunSeed;

	public string dailyRunDate;

	public string dailyRunInitialCharacter;

	public string userSetSeed;

	public bool copiedWorkshopItems;

	public bool dcContent;

	public ControllerScheme player1Keyboard;

	public ControllerScheme player1Gamepad;

	public ControllerScheme player2Gamepad;

	public ControllerScheme player3Gamepad;

	public ControllerScheme player4Gamepad;

	public List<string> proTips;

	public List<string> earlyProTips;

	public bool finishedEarlyProTips;

	public List<string> musicTracks;

	public List<Unlock>[] loadoutList;

	public List<string>[] rewardConfigConsoleList;

	public List<string>[] traitConfigConsoleList;

	public List<string>[] mutatorConfigConsoleList;

	public Dictionary<string, AudioClip> musicTrackDic = new Dictionary<string, AudioClip>();

	public int demoMusicTrack;

	public bool loadedDialogue;

	public List<DialogueType> dialogueTypes;

	public List<string> challenges = new List<string>();

	public List<string> originalChallenges = new List<string>();

	public List<string> loadouts1;

	public List<string> loadouts2;

	public List<string> loadouts3;

	public List<string> loadouts4;

	public List<string> loadoutsForMachine1;

	public List<string> loadoutsForMachine2;

	public List<string> loadoutsForMachine3;

	public List<string> loadoutsForMachine4;

	public List<string> characterStartingItems1;

	public List<string> characterStartingItems2;

	public List<string> characterStartingItems3;

	public List<string> characterStartingItems4;

	public List<string> newRewardQueue;

	public List<string> newTraitQueue;

	public List<Unlock> unlocks;

	public List<Unlock> extraUnlocks;

	public List<Unlock> homeBaseUnlocks;

	public List<Unlock> agentUnlocks;

	public List<Unlock> bigQuestUnlocks;

	public List<Unlock> challengeUnlocks;

	public List<Unlock> floorUnlocks;

	public List<Unlock> itemUnlocks;

	public List<Unlock> itemUnlocksCharacterCreation;

	public List<Unlock> freeItemUnlocks;

	public List<Unlock> loadoutUnlocks;

	public List<Unlock> achievementUnlocks;

	public List<Unlock> traitUnlocks;

	public List<Unlock> traitUnlocksCharacterCreation;

	public List<Unlock> abilityUnlocks;

	public List<HighScore> highScores;

	public List<string> customCharacterSlots;

	public List<SaveCharacterData> customCharacterSlotsDetails;

	public List<int> joystickAssignments;

	public InvItemLight storedItem;

	public InvItemLight storedItem2;

	public InvItemLight storedItem3;

	public InvItemLight storedItem4;

	public InvItemLight storedItem5;

	public int totalDeaths;

	public int totalWins;

	public int totalGamesPlayed;

	public int nuggets;

	public int loadoutNuggetsSpent;

	public string lastDailyRun;

	public bool finishedTutorial;

	public bool viewedReadThis;

	public bool justFinishedTutorial;

	public bool tutorialSeeDoctor;

	public string nextLevelType;

	public bool mustSelectCharacter;

	public bool startedFirstGame;

	public string quitToMainMenuReason;

	public bool progressedToLevel2;

	public bool cheatMode;

	public int fourPlayerStarted;

	public bool restoringGame;

	public bool restoringClientGame;

	public bool comingFromElevator;

	public bool newLanguageNextLevel;

	public int elevatorLevel = -1;

	public string externalIP;

	public string fakePing;

	public bool usingSteam;

	public bool usingSteamReal;

	public bool loadedPoolsScene;

	public int specialLevelFeeling;

	public bool specialCharacterSizeFitting;

	public bool usePolishCharacters;

	public bool trackpadMode;

	public bool showPlayerIdentifier;

	public bool noShowNPCIdentifier;

	public bool timerOn;

	public bool profanityFilter;

	public int saveSlot;

	public bool loadedUnlockData;

	public string multLANPlayerName;

	public string multLANLevelSetting;

	public string multInternetLevelSetting;

	public string multHostPort;

	public string multIPAddress;

	public string multClientPort;

	public string multGameTitle;

	public string multPassword;

	public int multPlayerLimit;

	public string multFilter;

	public bool playedLogoMenuAnimation;

	public bool spawnedGalaxyManager;

	public bool levelEditing;

	public bool useCustomLevelChunks;

	public bool useOnlyChunkPackChunks;

	public CampaignData multCampaignData;

	public List<ChunkPackData> multChunkPackData = new List<ChunkPackData>();

	public bool demoAllMusic;

	public SaveCharacterData[] homeBaseCustomCharacter;

	public ulong inviteLobby;

	public bool didInitialInvite;

	public bool extraLifeMode;

	public List<GameObject> chunkList;

	public List<string> banList;

	public List<ulong> banList2;

	private void Awake()
	{
		if (SessionDataBig.sessionDataBig != this && SessionDataBig.sessionDataBig != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void RealAwake()
	{
		this.loaded = true;
		if (SessionDataBig.sessionDataBig == null)
		{
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			SessionDataBig.sessionDataBig = this;
			this.hairType = new string[10];
			this.hairColor = new string[10];
			this.facialHairColor = new string[10];
			this.facialHairType = new string[10];
			this.skinColor = new string[10];
			this.hairColor32 = new Color32[10];
			this.facialHairColor32 = new Color32[10];
			this.skinColor32 = new Color32[10];
			this.CShairType = new string[4, 50];
			this.CShairColor = new string[4, 50];
			this.CSfacialHairColor = new string[4, 50];
			this.CSfacialHairType = new string[4, 50];
			this.CSskinColor = new string[4, 50];
			this.CShairColor32 = new Color32[4, 50];
			this.CSfacialHairColor32 = new Color32[4, 50];
			this.CSskinColor32 = new Color32[4, 50];
			this.CSarmorBehindHair = new bool[50];
			this.CScantShowHair = new bool[50];
			this.multCampaignData = null;
			this.multChunkPackData = null;
			this.proTips = new List<string>();
			this.earlyProTips = new List<string>();
			this.loadoutList = new List<Unlock>[30];
			for (int i = 0; i < 30; i++)
			{
				this.loadoutList[i] = new List<Unlock>();
				for (int j = 0; j < 5; j++)
				{
					this.loadoutList[i].Add(null);
				}
			}
			this.rewardConfigConsoleList = new List<string>[10];
			for (int k = 0; k < 10; k++)
			{
				this.rewardConfigConsoleList[k] = new List<string>();
			}
			this.traitConfigConsoleList = new List<string>[10];
			for (int l = 0; l < 10; l++)
			{
				this.traitConfigConsoleList[l] = new List<string>();
			}
			this.mutatorConfigConsoleList = new List<string>[10];
			for (int m = 0; m < 10; m++)
			{
				this.mutatorConfigConsoleList[m] = new List<string>();
			}
			this.musicTracks = new List<string>();
			this.dialogueTypes = new List<DialogueType>();
			this.loadouts1 = new List<string>();
			this.loadouts2 = new List<string>();
			this.loadouts3 = new List<string>();
			this.loadouts4 = new List<string>();
			this.loadoutsForMachine1 = new List<string>();
			this.loadoutsForMachine2 = new List<string>();
			this.loadoutsForMachine3 = new List<string>();
			this.loadoutsForMachine4 = new List<string>();
			this.characterStartingItems1 = new List<string>();
			this.characterStartingItems2 = new List<string>();
			this.characterStartingItems3 = new List<string>();
			this.characterStartingItems4 = new List<string>();
			this.unlocks = new List<Unlock>();
			this.homeBaseUnlocks = new List<Unlock>();
			this.agentUnlocks = new List<Unlock>();
			this.bigQuestUnlocks = new List<Unlock>();
			this.challengeUnlocks = new List<Unlock>();
			this.floorUnlocks = new List<Unlock>();
			this.itemUnlocks = new List<Unlock>();
			this.itemUnlocksCharacterCreation = new List<Unlock>();
			this.freeItemUnlocks = new List<Unlock>();
			this.loadoutUnlocks = new List<Unlock>();
			this.achievementUnlocks = new List<Unlock>();
			this.traitUnlocks = new List<Unlock>();
			this.traitUnlocksCharacterCreation = new List<Unlock>();
			this.abilityUnlocks = new List<Unlock>();
			this.highScores = new List<HighScore>();
			this.customCharacterSlots = new List<string>();
			this.homeBaseCustomCharacter = new SaveCharacterData[10];
			this.customCharacterSlotsDetails = new List<SaveCharacterData>();
			for (int n = 0; n < 16; n++)
			{
				this.customCharacterSlots.Add("");
				this.customCharacterSlotsDetails.Add(new SaveCharacterData());
			}
			if (this.joystickAssignments == null || GameController.gameController.debugMode)
			{
				this.joystickAssignments = new List<int>();
				if (this.player1Controller == "Keyboard")
				{
					this.joystickAssignments.Add(0);
					this.joystickAssignments.Add(0);
					this.joystickAssignments.Add(1);
					this.joystickAssignments.Add(2);
					this.joystickAssignments.Add(3);
				}
				else
				{
					this.joystickAssignments.Add(0);
					this.joystickAssignments.Add(1);
					this.joystickAssignments.Add(2);
					this.joystickAssignments.Add(3);
					this.joystickAssignments.Add(5);
				}
			}
			this.chunkList = new List<GameObject>();
			if (GameController.gameController.debugMode)
			{
				this.minimapSetting = "AlwaysOn";
				this.pvp = true;
				this.autoEquipWeapons = true;
				this.slowMotionMenus = true;
				this.slowMotionCinematic = true;
				return;
			}
			this.musicOn = true;
		}
	}

	public void ResetCharacterLooks()
	{
		this.hairType = new string[10];
		this.hairColor = new string[10];
		this.facialHairColor = new string[10];
		this.facialHairType = new string[10];
		this.skinColor = new string[10];
		this.hairColor32 = new Color32[10];
		this.facialHairColor32 = new Color32[10];
		this.skinColor32 = new Color32[10];
	}

	public void ResetCharSelect()
	{
		this.CShairType = new string[4, 50];
		this.CShairColor = new string[4, 50];
		this.CSfacialHairColor = new string[4, 50];
		this.CSfacialHairType = new string[4, 50];
		this.CSskinColor = new string[4, 50];
		this.CShairColor32 = new Color32[4, 50];
		this.CSfacialHairColor32 = new Color32[4, 50];
		this.CSskinColor32 = new Color32[4, 50];
		this.CSarmorBehindHair = new bool[50];
		this.CScantShowHair = new bool[50];
	}

	public void ClearLoadouts()
	{
		this.loadouts1.Clear();
		this.loadouts2.Clear();
		this.loadouts3.Clear();
		this.loadouts4.Clear();
		this.loadoutsForMachine1.Clear();
		this.loadoutsForMachine2.Clear();
		this.loadoutsForMachine3.Clear();
		this.loadoutsForMachine4.Clear();
		this.characterStartingItems1.Clear();
		this.characterStartingItems2.Clear();
		this.characterStartingItems3.Clear();
		this.characterStartingItems4.Clear();
	}

	private void Start()
	{
	}

	public void Store()
	{
		this.gotData = true;
	}

	public void RetrieveStuff()
	{
	}

	public void RetrieveInitialStats(int playerNum)
	{
		Agent agent = null;
		if (playerNum == 1)
		{
			agent = GameController.gameController.playerAgent;
		}
		else if (playerNum == 2)
		{
			agent = GameController.gameController.playerAgent2;
		}
		else if (GameController.gameController.fourPlayerMode)
		{
			if (playerNum == 3)
			{
				agent = GameController.gameController.playerAgent3;
			}
			else if (playerNum == 4)
			{
				agent = GameController.gameController.playerAgent4;
			}
		}
		if (agent.agentName == "Custom")
		{
			agent.agentHitboxScript.GetColorFromString(agent.customCharacterData.hairColorName, "Hair");
			agent.agentHitboxScript.GetColorFromString(agent.customCharacterData.skinColorName, "Skin");
			agent.agentHitboxScript.hairColorName = agent.customCharacterData.hairColorName;
			agent.agentHitboxScript.skinColorName = agent.customCharacterData.skinColorName;
			agent.agentHitboxScript.facialHairColor = agent.agentHitboxScript.hairColor;
			agent.agentHitboxScript.hairType = agent.customCharacterData.hairType;
			agent.agentHitboxScript.facialHairType = agent.customCharacterData.facialHair;
			agent.oma.hairColor = agent.oma.convertColorToInt(agent.customCharacterData.hairColorName);
			agent.oma.skinColor = agent.oma.convertColorToInt(agent.customCharacterData.skinColorName);
		}
		else
		{
			agent.agentHitboxScript.skinColorName = this.skinColor[playerNum];
			agent.agentHitboxScript.hairColorName = this.hairColor[playerNum];
			agent.agentHitboxScript.facialHairColorName = this.hairColor[playerNum];
			agent.agentHitboxScript.skinColor = this.skinColor32[playerNum];
			agent.agentHitboxScript.hairColor = this.hairColor32[playerNum];
			agent.agentHitboxScript.facialHairColor = this.facialHairColor32[playerNum];
			agent.agentHitboxScript.hairType = this.hairType[playerNum];
			agent.agentHitboxScript.facialHairType = this.facialHairType[playerNum];
		}
		agent.agentHitboxScript.hasSetup = true;
		agent.inventory.ChooseWeapon();
		if (agent.agentName == "Custom")
		{
			agent.inventory.ChooseArmor();
			agent.inventory.ChooseArmorHead();
		}
	}

	public string GetSaveSlotText()
	{
		if (GameController.gameController.usingUWP || GameController.gameController.usingGDK)
		{
			if (this.saveSlot == 0)
			{
				return "playerSlot_1";
			}
			return "playerSlot_" + this.saveSlot.ToString();
		}
		else
		{
			if (this.saveSlot <= 1)
			{
				return "";
			}
			return this.saveSlot.ToString() + "_";
		}
	}
}
