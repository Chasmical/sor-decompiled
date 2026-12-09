using System;
using System.Collections;
using System.Collections.Generic;
using Light2D;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class LoadLevel : MonoBehaviour
{
	public bool hasQuests = true;

	private GameController gc;

	public GameResources gr;

	private tk2dTileMap tilemapWalls;

	private tk2dTileMap tilemapWallTops;

	private tk2dTileMap tilemapFloors;

	private tk2dTileMap tilemapFloors2;

	private tk2dTileMap tilemapFloors3;

	private tk2dTileMap tilemapFloors4;

	private tk2dTileMap tilemapLiquid;

	private tk2dTileMap tilemapShadows;

	private tk2dTileMap tilemapOutsideW;

	private tk2dTileMap tilemapOutsideE;

	private tk2dTileMap tilemapOverlays;

	private List<GameObject> chunkList;

	private List<ChunkData> chunkListBasic;

	private List<ChunkData> chunkListBasicBackup;

	public List<Chunk> levelChunks = new List<Chunk>();

	private Minimap minimap;

	private Minimap minimapBig;

	public TileInfo tileInfo;

	public Quests quests;

	public Relationships relationships;

	public List<GameObject> spawners = new List<GameObject>();

	public List<SpawnerBasic> spawnersBasic = new List<SpawnerBasic>();

	public List<Chunk> startingChunkReals = new List<Chunk>();

	public int randomSeedNum;

	public string randomSeedLetter;

	public int clientDifficulty;

	public int levelSizeMax = 30;

	public int levelSizeAxis = 10;

	public float levelSizeModifier;

	public float levelSizePixels;

	public int levelSize;

	public bool mapSizeDetermined;

	public int curMapChunk;

	public int mapChunksAdded;

	public float chunkDx;

	public float chunkDy;

	public List<int> chunksInLevel = new List<int>();

	public List<GameObject> usedChunksThisLevel = new List<GameObject>();

	public List<ChunkData> usedChunksThisLevelBasic = new List<ChunkData>();

	public List<int> usedChunksBeforeLevelLoad;

	public MapChunk[,] mapChunkArray;

	private MapChunk mapChunk1;

	public Chunk staticChunk;

	public LevelData customLevel;

	public CampaignData customCampaign;

	public List<ChunkPackData> chunkPacks = new List<ChunkPackData>();

	public float tileSize = 0.64f;

	public float halfTileSize = 0.32f;

	public float chunkSize = 10.24f;

	public float halfChunkSize = 5.12f;

	private float tileSizeMod;

	public int levelNorth;

	public int levelSouth;

	public int levelEast;

	public int levelWest;

	public GameObject mapExitPrefab;

	public GameObject mapChunkPrefab;

	public GameObject wallNormalPrefab;

	public GameObject wallNormalFrontPrefab;

	public GameObject wallBorderPrefab;

	public GameObject wallBorderFrontPrefab;

	public GameObject wallWoodPrefab;

	public GameObject wallWoodFrontPrefab;

	public GameObject wallSteelPrefab;

	public GameObject wallSteelFrontPrefab;

	public GameObject wallGlassPrefab;

	public GameObject wallGlassFrontPrefab;

	public GameObject wallNormalNoLightPrefab;

	public GameObject wallNormalFrontNoLightPrefab;

	public GameObject wallBorderNoLightPrefab;

	public GameObject wallBorderFrontNoLightPrefab;

	public GameObject wallWoodNoLightPrefab;

	public GameObject wallWoodFrontNoLightPrefab;

	public GameObject wallSteelNoLightPrefab;

	public GameObject wallSteelFrontNoLightPrefab;

	public GameObject wallGlassNoLightPrefab;

	public GameObject wallGlassFrontNoLightPrefab;

	public GameObject barsPrefab;

	public GameObject barbedWirePrefab;

	public GameObject agentPrefab;

	public GameObject itemPrefab;

	public GameObject patrolPointPrefab;

	public GameObject o_TrashCanPrefab;

	public float totalAISpeedOffset;

	public int curAIOffsetGroup;

	public List<Agent>[] AIOffsetGroups = new List<Agent>[6];

	public bool spawnFromPreviousLevel;

	public bool creatingMultPlayerAgent;

	public bool passedFirstLevelClient;

	public bool recentlyStartedLevel;

	public bool readyForSetupMore2;

	public bool startedLoadStuff2;

	public bool startedSetupMore;

	public bool startedSetupMore3;

	public bool startedSetupMore4;

	public bool setupInitialWalls;

	public bool hasLakes;

	public bool hasLockdownWalls;

	public bool hasFlameGrates;

	public bool hasTracks;

	public bool quickGame;

	public bool didComeFromElevator;

	public bool replaceCopWithGangbanger;

	public bool allChunksFilled;

	public bool placedDeportationCenter;

	public bool placedConfiscationCenter;

	public bool placedPodiumPark;

	public bool placedMayorOffice;

	public bool placedMayorHouse;

	public bool setSecretWerewolf;

	public bool setArsonist;

	public bool shapeshifterSpawned;

	public bool levelContainsMayor;

	public bool setLevelContainsMayor;

	public bool memoryTest;

	public bool loadedPoolAgents;

	public bool spawningAgentPool;

	public bool loadedObjectAgents;

	public bool waitingForCompletedRebuildChangedObjectsOverTime;

	public bool mustInvalidateSave;

	public bool mustDepleteContinue;

	public bool dontUseOnlyChunkPackChunks;

	public bool doReturnToLevelEditor;

	public bool settingUpInitialStreamingObjects;

	public bool revertBackToBasicSpawns;

	public List<Door> doorsMakeHard = new List<Door>();

	public List<OneOfEachTracker> oneOfEachList = new List<OneOfEachTracker>();

	public bool hasSetLevelTheme;

	public Color originalLightingRendererColor;

	public Color32 originalLightingAmbientColor;

	public bool settingNewLightingRenderer;

	public Color newLightingRendererColor;

	public bool squareMap;

	private bool placedKey1;

	private bool placedKey2;

	private bool placedKey3;

	public bool continueGame;

	public bool switchingLevel;

	private bool waitingForEveryoneToSelectCharacter;

	public string[] nextHairType = new string[10];

	public string[] nextHairColor = new string[10];

	public string[] nextFacialHairType = new string[10];

	public string[] nextFacialHairColor = new string[10];

	public string[] nextSkinColor = new string[10];

	public Color32[] nextHairColor32 = new Color32[10];

	public Color32[] nextFacialHairColor32 = new Color32[10];

	public Color32[] nextSkinColor32 = new Color32[10];

	public SaveCharacterData[] nextCustomData = new SaveCharacterData[10];

	public string switchLevelMessage;

	public bool restartingGame;

	public bool quittingToMainMenu;

	public bool reallyMustDoSceneChange;

	public Coroutine AIOffsetGroupsCoroutine;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.gc.selectedTimeScale = 1f;
		this.gc.mainTimeScale = this.gc.selectedTimeScale;
		this.customCampaign = null;
	}

	private void Start()
	{
		this.tileInfo = base.GetComponent<TileInfo>();
		this.quests = base.GetComponent<Quests>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
		this.tilemapWallTops = this.tileInfo.tilemapWallTops;
		this.tilemapFloors = this.tileInfo.tilemapFloors;
		this.tilemapFloors2 = this.tileInfo.tilemapFloors2;
		this.tilemapFloors3 = this.tileInfo.tilemapFloors3;
		this.tilemapFloors4 = this.tileInfo.tilemapFloors4;
		this.tilemapLiquid = this.tileInfo.tilemapLiquid;
		this.tilemapShadows = this.tileInfo.tilemapShadows;
		this.tilemapOutsideW = this.tileInfo.tilemapOutsideW;
		this.tilemapOutsideE = this.tileInfo.tilemapOutsideE;
		this.tilemapOverlays = this.tileInfo.tilemapOverlays;
		this.tilemapWalls.transform.position = new Vector3(0f, 0f, -0.2f);
		this.tilemapWallTops.transform.position = new Vector3(0f, -0.12f, -0.2f);
		this.tilemapFloors.transform.position = new Vector3(0f, 0f, -0.002f);
		this.tilemapFloors2.transform.position = new Vector3(0f, 0f, -0.001f);
		this.tilemapFloors3.transform.position = new Vector3(0f, 0f, -0.003f);
		this.tilemapFloors4.transform.position = new Vector3(0f, 0f, -0.005f);
		this.tilemapLiquid.transform.position = new Vector3(0f, 0f, -0.007f);
		this.tilemapShadows.transform.position = new Vector3(-0.12f, 0f, -0.4f);
		this.tilemapOutsideW.transform.position = new Vector3(-102.4f, 0f, -0.003f);
		this.tilemapOutsideE.transform.position = new Vector3(102.4f, 0f, -0.003f);
		this.tilemapOverlays.transform.position = new Vector3(0f, 0f, -5f);
		this.minimap = GameObject.Find("Minimap").GetComponent<Minimap>();
		if (this.gc.chunkLoad != null)
		{
			this.chunkList = this.gc.chunkLoad.chunkList;
		}
		if (this.gc.chunkLoadBasic != null)
		{
			this.LoadChunkListBasic();
		}
		this.mapChunkArray = new MapChunk[this.levelSizeAxis, this.levelSizeAxis];
		this.levelSizePixels = (float)(this.levelSizeAxis * 16) * 0.64f;
		this.levelSize = 0;
		this.mapSizeDetermined = false;
		this.curMapChunk = 0;
		this.mapChunksAdded = 0;
		this.levelNorth = 5;
		this.levelSouth = 5;
		this.levelEast = 5;
		this.levelWest = 5;
		for (int i = 0; i < this.levelSizeAxis; i++)
		{
			for (int j = 0; j < this.levelSizeAxis; j++)
			{
				this.mapChunkArray[i, j] = new MapChunk();
			}
		}
		this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
	}

	public void LoadChunkListBasic()
	{
		this.chunkListBasic = new List<ChunkData>();
		this.chunkListBasicBackup = new List<ChunkData>();
		if (this.gc.sessionDataBig.useOnlyChunkPackChunks && !this.dontUseOnlyChunkPackChunks)
		{
			if (this.gc.wasLevelEditingChunk)
			{
				goto IL_0196;
			}
			using (List<ChunkData>.Enumerator enumerator = this.gc.chunkLoadBasic.chunkListBasic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ChunkData chunkData = enumerator.Current;
					if (chunkData.shape == 10 || chunkData.shape == 11 || chunkData.shape == 21)
					{
						this.chunkListBasic.Add(chunkData);
					}
					this.chunkListBasicBackup.Add(chunkData);
				}
				goto IL_0196;
			}
		}
		if (!this.gc.wasLevelEditingChunk)
		{
			foreach (ChunkData chunkData2 in this.gc.chunkLoadBasic.chunkListBasic)
			{
				this.chunkListBasic.Add(chunkData2);
			}
		}
		foreach (ChunkData chunkData3 in this.gc.chunkLoadBasic.chunkListBasic2)
		{
			this.chunkListBasic.Add(chunkData3);
		}
		foreach (ChunkData chunkData4 in this.gc.chunkLoadBasic.chunkListBasicTemp)
		{
			this.chunkListBasic.Add(chunkData4);
		}
		IL_0196:
		if (this.gc.sessionDataBig.useCustomLevelChunks)
		{
			foreach (ChunkPackData chunkPackData in this.chunkPacks)
			{
				foreach (ChunkData chunkData5 in chunkPackData.chunkList)
				{
					bool flag = true;
					using (List<ChunkData>.Enumerator enumerator3 = this.chunkListBasic.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							if (enumerator3.Current.chunkName == chunkData5.chunkName)
							{
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						this.chunkListBasic.Add(chunkData5);
					}
				}
			}
		}
	}

	public List<ChunkData> GetChunkListStreaming()
	{
		return this.chunkListBasic;
	}

	public List<ChunkData> GetChunkListStreamingBackup()
	{
		return this.chunkListBasicBackup;
	}

	public IEnumerator loadStuffWait()
	{
		if (this.gc.playerAgent.oma.randomSeedNum == 0)
		{
			Debug.LogError("loadStuff Data not received from server, waiting...");
			while (this.gc.playerAgent.oma.randomSeedNum == 0)
			{
				yield return null;
			}
		}
		this.loadStuff();
		yield break;
	}

	public void loadStuff()
	{
		this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadedOut", -1, 0f);
		if (this.gc.serverPlayer)
		{
			this.gc.pvp = this.gc.sessionDataBig.pvp;
			base.StartCoroutine(this.loadStuff2());
			return;
		}
		Debug.Log(string.Concat(new string[]
		{
			"LoadStuff - RandomSeedLetter: ",
			this.gc.playerAgent.oma.randomSeedLetter,
			" - randomSeedNum: ",
			this.gc.playerAgent.oma.randomSeedNum.ToString(),
			" - clientDifficulty: ",
			this.gc.playerAgent.oma.clientDifficulty.ToString(),
			" - curLevel: ",
			this.gc.playerAgent.oma.curLevel.ToString(),
			" - curLevelEndless: ",
			this.gc.playerAgent.oma.curLevelEndless.ToString(),
			" - levelFeeling: ",
			this.gc.playerAgent.oma.convertIntToLevelFeeling(this.gc.playerAgent.oma.levelFeeling),
			" - levelType: ",
			this.gc.playerAgent.oma.convertIntToLevelType(this.gc.playerAgent.oma.levelType),
			" - serverVersion: ",
			this.gc.playerAgent.oma.serverVersion,
			" - pvp: ",
			this.gc.playerAgent.oma.pvp.ToString(),
			" - serverInitiallyFull: ",
			this.gc.playerAgent.oma.serverInitiallyFull.ToString(),
			" - notReadyToEnterLevel: ",
			this.gc.playerAgent.oma.notReadyToEnterLevel.ToString(),
			" - finishedLevel: ",
			this.gc.playerAgent.oma.finishedLevel.ToString()
		}));
		string text = this.gc.playerAgent.oma.serverVersion;
		string text2 = "";
		string text3 = "";
		string text4 = "";
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (this.gc.playerAgent.oma.serverVersion.Contains("Cpk^") || this.gc.playerAgent.oma.serverVersion.Contains("Cpk#"))
		{
			string[] array = text.Split(new char[] { '^' });
			if (this.gc.usingUNetMatchmaking)
			{
				array = text.Split(new char[] { '#' });
			}
			text = array[0];
			try
			{
				text2 = array[1];
			}
			catch
			{
			}
			try
			{
				if (array[2] == "Y")
				{
					this.gc.sessionDataBig.useOnlyChunkPackChunks = true;
				}
				else
				{
					this.gc.sessionDataBig.useOnlyChunkPackChunks = false;
				}
			}
			catch
			{
			}
			try
			{
				for (int i = 3; i < 999; i += 2)
				{
					list.Add(array[i]);
					list2.Add(array[i + 1]);
				}
				goto IL_040E;
			}
			catch
			{
				goto IL_040E;
			}
		}
		if (this.gc.playerAgent.oma.serverVersion.Contains("^") || this.gc.playerAgent.oma.serverVersion.Contains("#"))
		{
			string[] array2 = text.Split(new char[] { '^' });
			if (this.gc.usingUNetMatchmaking)
			{
				array2 = text.Split(new char[] { '#' });
			}
			text = array2[0];
			try
			{
				text2 = array2[1];
			}
			catch
			{
			}
			try
			{
				text3 = array2[2];
			}
			catch
			{
			}
			try
			{
				text4 = array2[3];
			}
			catch
			{
			}
		}
		IL_040E:
		if (text != this.gc.version)
		{
			this.QuitToMainMenu("WrongVersion");
			return;
		}
		if (text2 == "Cmp")
		{
			List<string> fullCampaignFileList = this.gc.menuGUI.GetFullCampaignFileList();
			bool flag = false;
			for (int j = 0; j < fullCampaignFileList.Count; j++)
			{
				bool flag2 = false;
				string text5 = fullCampaignFileList[j];
				if (text5.Contains("_xxD"))
				{
					text5 = text5.Replace("_xxD", "");
					flag2 = true;
				}
				if (text3 == text5)
				{
					this.customCampaign = this.gc.menuGUI.LoadFileCampaign(text5, flag2);
					if (text4 == this.customCampaign.versionNum.ToString())
					{
						flag = true;
						this.gc.customCampaign = true;
						if (this.gc.serverPlayer)
						{
							break;
						}
						SaveCharacterData saveCharacterData = null;
						if (this.gc.playerAgent.playerColor == 2)
						{
							saveCharacterData = this.customCampaign.customCharacterData2;
						}
						else if (this.gc.playerAgent.playerColor == 3)
						{
							saveCharacterData = this.customCampaign.customCharacterData3;
						}
						else if (this.gc.playerAgent.playerColor == 4)
						{
							saveCharacterData = this.customCampaign.customCharacterData4;
						}
						if (saveCharacterData != null)
						{
							if (!this.gc.clientRestoringCharacter)
							{
								if (this.gc.playerAgent.playerColor == 2)
								{
									this.gc.sessionDataBig.newCharacter = "Custom";
									this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1] = "Custom";
									this.gc.sessionDataBig.customData1 = saveCharacterData;
								}
								else if (this.gc.playerAgent.playerColor == 3)
								{
									this.gc.sessionDataBig.newCharacter = "Custom";
									this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1] = "Custom";
									this.gc.sessionDataBig.customData1 = saveCharacterData;
								}
								else if (this.gc.playerAgent.playerColor == 4)
								{
									this.gc.sessionDataBig.newCharacter = "Custom";
									this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1] = "Custom";
									this.gc.sessionDataBig.customData1 = saveCharacterData;
								}
								this.gc.mainGUI.doingInitialCharacterSelect = false;
								break;
							}
							break;
						}
						else
						{
							if (!(this.customCampaign.character == "None") && !(this.customCampaign.character == "") && this.customCampaign.character != null && !(this.customCampaign.character == "PlayerChooses") && !this.gc.clientRestoringCharacter)
							{
								if (this.gc.playerAgent.playerColor == 2)
								{
									this.gc.sessionDataBig.newCharacter = this.customCampaign.character2;
									this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1] = this.customCampaign.character2;
								}
								if (this.gc.playerAgent.playerColor == 3)
								{
									this.gc.sessionDataBig.newCharacter = this.customCampaign.character3;
									this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1] = this.customCampaign.character3;
								}
								if (this.gc.playerAgent.playerColor == 4)
								{
									this.gc.sessionDataBig.newCharacter = this.customCampaign.character4;
									this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1] = this.customCampaign.character4;
								}
								this.gc.mainGUI.doingInitialCharacterSelect = false;
								break;
							}
							break;
						}
					}
				}
			}
			if (!flag)
			{
				this.QuitToMainMenu("WrongCustomContent");
				return;
			}
			if (this.customCampaign == null)
			{
				goto IL_0A05;
			}
			try
			{
				if (this.customCampaign.chunkPackToCampaignList.Count != 0)
				{
					this.chunkPacks = this.customCampaign.chunkPackToCampaignList;
					if (this.customCampaign.useOnlyChunkPacks)
					{
						this.gc.sessionDataBig.useOnlyChunkPackChunks = true;
					}
					this.gc.sessionDataBig.useCustomLevelChunks = true;
					this.LoadChunkListBasic();
				}
				goto IL_0A05;
			}
			catch
			{
				goto IL_0A05;
			}
		}
		if (text2 == "Cpk")
		{
			List<string> fullChunkPackFileList = this.gc.menuGUI.GetFullChunkPackFileList();
			bool flag3 = true;
			for (int k = 0; k < list.Count; k++)
			{
				bool flag4 = false;
				for (int l = 0; l < fullChunkPackFileList.Count; l++)
				{
					bool flag5 = false;
					string text6 = fullChunkPackFileList[l];
					if (text6.Contains("_xxD"))
					{
						text6 = text6.Replace("_xxD", "");
						flag5 = true;
					}
					if (list[k] == text6)
					{
						ChunkPackData chunkPackData = this.gc.menuGUI.LoadFileChunkPack(text6, flag5);
						this.chunkPacks.Add(chunkPackData);
						if (list2[k] == chunkPackData.versionNum.ToString())
						{
							flag4 = true;
							break;
						}
					}
				}
				if (!flag4)
				{
					flag3 = false;
				}
			}
			if (!flag3)
			{
				this.QuitToMainMenu("WrongCustomContent");
				return;
			}
			this.gc.sessionDataBig.useCustomLevelChunks = true;
			this.LoadChunkListBasic();
		}
		IL_0A05:
		if (this.gc.playerAgent.oma.serverInitiallyFull)
		{
			this.QuitToMainMenu("ServerFull");
			return;
		}
		this.gc.pvp = this.gc.playerAgent.oma.pvp;
		this.gc.levelType = this.gc.playerAgent.oma.convertIntToLevelType(this.gc.playerAgent.oma.levelType);
		this.gc.sessionData.randomSeedNum = this.gc.playerAgent.oma.randomSeedNum;
		this.gc.sessionData.randomSeedLetter = this.gc.playerAgent.oma.randomSeedLetter;
		this.randomSeedNum = this.gc.sessionData.randomSeedNum;
		this.clientDifficulty = this.gc.playerAgent.oma.clientDifficulty;
		this.randomSeedLetter = this.gc.sessionData.randomSeedLetter;
		if (this.gc.levelType == "HomeBase")
		{
			this.gc.clientControlling = true;
		}
		if (!this.gc.sessionData.gotData || this.gc.sessionDataBig.restoringGame)
		{
			Debug.Log("Client - CmdRetrieveUsedChunks");
			this.gc.playerAgent.objectMult.CallCmdRetrieveUsedChunks();
			this.gc.multFailSafes.StartCoroutine(this.gc.multFailSafes.RetryRetrieveUsedChunks(this.gc.playerAgent));
			return;
		}
		base.StartCoroutine(this.loadStuff2());
	}

	public IEnumerator loadStuff2()
	{
		Debug.Log("LoadStuff2");
		this.startedLoadStuff2 = true;
		if (this.gc.loadPoolsScene)
		{
			while (this.gc.poolsScene == null)
			{
				yield return null;
			}
			while (!this.gc.poolsScene.poolLoaded)
			{
				yield return null;
			}
		}
		if (this.gc.sessionData.gotData && this.gc.serverPlayer)
		{
			this.gc.sessionData.RetrieveSeeds();
		}
		for (int k = 0; k < this.gc.sessionData.usedChunks.Count; k++)
		{
			this.usedChunksBeforeLevelLoad.Add(this.gc.sessionData.usedChunks[k]);
		}
		if (this.gc.levelType != "Tutorial")
		{
			this.gc.tutorial.enabled = false;
		}
		if (this.revertBackToBasicSpawns)
		{
			this.gc.basicSpawns = true;
		}
		if (this.gc.basicSpawns)
		{
			if (this.gc.levelType == "HomeBase" || this.gc.levelType == "Tutorial")
			{
				this.gc.basicSpawns = false;
			}
			this.revertBackToBasicSpawns = true;
		}
		if ((this.gc.sessionData.gameCode == "" || this.gc.sessionData.gameCode == null) && this.gc.serverPlayer)
		{
			this.gc.sessionData.gameCode = DateTime.UtcNow.ToUniversalTime().ToString();
		}
		if (this.randomSeedNum == 0)
		{
			if (this.gc.sessionDataBig.dailyRun)
			{
				this.randomSeedNum = this.gc.sessionDataBig.dailyRunSeed.GetHashCode();
				this.randomSeedLetter = this.gc.sessionDataBig.dailyRunSeed;
				Debug.Log("Letter Seed: " + this.gc.sessionDataBig.dailyRunSeed);
				Debug.Log("Num Seed: " + this.randomSeedNum.ToString());
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else if (this.gc.sessionDataBig.userSetSeed != "" && this.gc.sessionDataBig.userSetSeed != null)
			{
				this.randomSeedNum = this.gc.sessionDataBig.userSetSeed.GetHashCode();
				this.randomSeedLetter = this.gc.sessionDataBig.userSetSeed;
				Debug.Log("Letter Seed: " + this.gc.sessionDataBig.userSetSeed);
				Debug.Log("Num Seed: " + this.randomSeedNum.ToString());
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else if (this.gc.seedNum != 0)
			{
				this.randomSeedNum = this.gc.seedNum;
				Debug.Log("Num Seed: " + this.randomSeedNum.ToString());
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else if (this.gc.seedString != "")
			{
				this.randomSeedNum = this.gc.seedString.GetHashCode();
				if (this.gc.seedString == "abc")
				{
					this.randomSeedNum = 96354;
				}
				this.randomSeedLetter = this.gc.seedString;
				Debug.Log("Letter Seed: " + this.gc.seedString);
				Debug.Log("Num Seed: " + this.randomSeedNum.ToString());
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else
			{
				string text = "";
				for (int l = 0; l < 8; l++)
				{
					int num = global::UnityEngine.Random.Range(0, 26);
					text += ((char)(97 + num)).ToString();
				}
				this.randomSeedLetter = text;
				this.randomSeedNum = text.GetHashCode();
				Debug.Log("Letter Seed: " + this.randomSeedLetter);
				Debug.Log("Num Seed: " + this.randomSeedNum.ToString());
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
		}
		else if (!this.gc.serverPlayer)
		{
			Debug.Log("Num Seed: " + this.randomSeedNum.ToString());
			global::UnityEngine.Random.InitState(this.randomSeedNum);
			Debug.Log("HEEERE3");
		}
		else
		{
			this.randomSeedNum++;
			if (this.gc.oneTimeVersion)
			{
				this.randomSeedNum++;
			}
			Debug.Log("Letter Seed: " + this.randomSeedLetter);
			Debug.Log("Num Seed: " + this.randomSeedNum.ToString());
			global::UnityEngine.Random.InitState(this.randomSeedNum);
			Debug.Log("HEEERE4");
		}
		if (this.gc.streamingWorld && this.gc.seedString == "abc")
		{
			this.randomSeedNum = 96355;
			this.randomSeedLetter = this.gc.seedString;
			global::UnityEngine.Random.InitState(this.randomSeedNum);
		}
		Debug.Log("RANDOM SEED: " + this.randomSeedLetter + " - " + this.randomSeedNum.ToString());
		Debug.Log(string.Concat(new string[]
		{
			"LEVEL NUM: ",
			this.gc.sessionDataBig.curLevel.ToString(),
			" - ",
			this.gc.sessionDataBig.curLevelEndless.ToString(),
			" (Endless)"
		}));
		Debug.Log("RANDOM NUMBER: " + global::UnityEngine.Random.Range(0, 1000).ToString() + " - " + this.gc.rnd.loadedRandomnessEarly.ToString());
		if (this.gc.challenges.Count > 0)
		{
			string text2 = "Mutators: ";
			for (int m = 0; m < this.gc.challenges.Count; m++)
			{
				text2 += this.gc.challenges[m];
				if (m != this.gc.challenges.Count - 1)
				{
					text2 += ", ";
				}
			}
			Debug.Log(text2);
		}
		if (!this.gc.rnd.loadedRandomnessEarly)
		{
			this.gc.rnd.LoadRandomnessEarly();
		}
		if (this.gc.sessionDataBig.challenges.Contains("RandomMutators") && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
		{
			this.gc.menuGUI.FindRandomMutators();
		}
		if (this.gc.streamingWorld)
		{
			this.gc.staticChunk = "Streaming";
		}
		if (this.gc.debugMode || this.gc.sessionDataBig.curLevel != 0)
		{
			this.gc.customRandomLevel = false;
			if (this.gc.customCampaign)
			{
				try
				{
					bool flag = false;
					if (!this.gc.serverPlayer)
					{
						this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.oma.curLevelEndless;
					}
					Debug.Log("Trying to load custom level: " + this.customCampaign.levelList.Count.ToString() + " - " + (this.gc.sessionDataBig.curLevelEndless - 1).ToString());
					for (int n = 0; n < this.customCampaign.levelList.Count; n++)
					{
						if (this.customCampaign.levelList[n].levelName == this.customCampaign.levelNameList[this.gc.sessionDataBig.curLevelEndless - 1])
						{
							if (this.customCampaign.levelList[n].randomizeLevelContent)
							{
								this.customLevel = this.customCampaign.levelList[n];
								this.gc.customLevel = true;
								Debug.LogError("Loaded Custom Level: Random Content");
							}
							else
							{
								this.customLevel = this.customCampaign.levelList[n];
								this.gc.customLevel = true;
								Debug.Log("Loaded Custom Level: " + this.gc.sessionDataBig.curLevelEndless.ToString() + " - " + this.customLevel.levelName);
							}
							flag = true;
						}
					}
					if (!flag)
					{
						Debug.LogError("Couldn't load custom level (Error 1): " + this.gc.sessionDataBig.curLevelEndless.ToString());
					}
				}
				catch
				{
					this.customLevel = null;
					this.gc.customLevel = false;
					Debug.LogError("Couldn't load custom level (Error 2): " + this.gc.sessionDataBig.curLevelEndless.ToString());
				}
				for (int num2 = 0; num2 < this.customCampaign.mutatorList.Count; num2++)
				{
					if (!this.gc.challenges.Contains(this.customCampaign.mutatorList[num2]))
					{
						this.gc.challenges.Add(this.customCampaign.mutatorList[num2]);
					}
				}
				this.gc.sessionDataBig.challenges = this.gc.challenges;
				this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
				this.gc.SetDailyRunText();
			}
			if (this.gc.customLevel)
			{
				if (this.customLevel.randomizeLevelContent)
				{
					this.gc.customRandomLevel = true;
				}
				for (int num3 = 0; num3 < this.customLevel.levelMutators.Count; num3++)
				{
					if (!this.gc.challenges.Contains(this.customLevel.levelMutators[num3]))
					{
						this.gc.challenges.Add(this.customLevel.levelMutators[num3]);
					}
				}
				this.gc.sessionDataBig.challenges = this.gc.challenges;
				this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
				this.gc.SetDailyRunText();
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		if (this.gc.sessionData.gotData || this.gc.debugMode || this.gc.sessionDataBig.startedGame || this.gc.levelEditing || this.gc.wasLevelEditing)
		{
			if (this.gc.levelType == "Attract")
			{
				this.gc.playerControl.SetCantPressGameplayButtons("Attract", 1, 0);
				this.gc.playerControl.SetCantPressGameplayButtons("Attract", 1, 1);
				this.gc.mainGUI.transform.Find("PressStart").gameObject.SetActive(true);
				this.gc.mainGUI.arcadeGUIScript.pressStartHolder.gameObject.SetActive(false);
				this.gc.mainGUI2.arcadeGUIScript.pressStartHolder.gameObject.SetActive(false);
				this.gc.mainGUI3.arcadeGUIScript.pressStartHolder.gameObject.SetActive(false);
				this.gc.mainGUI4.arcadeGUIScript.pressStartHolder.gameObject.SetActive(false);
				this.gc.nonClickableGUI.gameObject.SetActive(false);
				this.gc.nonClickableGUI2.gameObject.SetActive(false);
				this.gc.nonClickableGUI3.gameObject.SetActive(false);
				this.gc.nonClickableGUI4.gameObject.SetActive(false);
			}
			else if (this.gc.levelType == "Tutorial")
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLoad.tutorialLevel, base.transform.position, base.transform.rotation);
				gameObject.transform.position = new Vector2(51.2f - this.halfTileSize, 51.2f - this.halfTileSize);
				gameObject.name = "ChunkStatic";
				gameObject.transform.parent = this.gc.chunksNest.transform;
				gameObject.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
				this.staticChunk = gameObject.GetComponent<Chunk>();
				this.gc.levelTheme = 0;
				foreach (object obj in gameObject.transform)
				{
					Transform transform = (Transform)obj;
					if (transform.GetComponent<Scenario>())
					{
						transform.gameObject.SetActive(true);
					}
				}
				Chunk component = gameObject.GetComponent<Chunk>();
				component.chunkID = 0;
				component.chunkX = 1;
				component.chunkY = 1;
				this.mapChunkArray[6, 6].chunkID = 1;
				this.mapChunkArray[6, 5].chunkID = 1;
				this.mapChunkArray[6, 4].chunkID = 1;
				this.mapChunkArray[6, 3].chunkID = 1;
				this.mapChunkArray[5, 6].chunkID = 1;
				this.mapChunkArray[5, 5].chunkID = 1;
				this.mapChunkArray[5, 4].chunkID = 1;
				this.mapChunkArray[5, 3].chunkID = 1;
				this.mapChunkArray[4, 6].chunkID = 1;
				this.mapChunkArray[4, 5].chunkID = 1;
				this.mapChunkArray[4, 4].chunkID = 1;
				this.mapChunkArray[4, 3].chunkID = 1;
				this.mapChunkArray[3, 6].chunkID = 1;
				this.mapChunkArray[3, 5].chunkID = 1;
				this.mapChunkArray[3, 4].chunkID = 1;
				this.mapChunkArray[3, 3].chunkID = 1;
				this.SetupBasicLevel();
				base.StartCoroutine(this.FillMapChunks());
				while (!this.allChunksFilled)
				{
					yield return null;
				}
				this.gc.cameraScript.zoomLevel = 0.49999997f;
				if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
				{
					this.gc.cameraScriptS1.zoomLevel = 0.4f;
					this.gc.cameraScriptS2.zoomLevel = 0.4f;
				}
				else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenMode == "Split")
				{
					this.gc.cameraScriptS1.zoomLevel = 0.3f;
					this.gc.cameraScriptS2.zoomLevel = 0.3f;
					this.gc.cameraScriptS3.zoomLevel = 0.3f;
					this.gc.cameraScriptS4.zoomLevel = 0.3f;
				}
			}
			else if (this.gc.levelType == "HomeBase" || (!this.gc.debugMode && !this.gc.levelEditing && !this.gc.wasLevelEditing && this.gc.sessionDataBig.curLevel == 0) || (this.gc.debugMode && this.gc.startInHomeBase && this.gc.sessionDataBig.curLevel == 0))
			{
				this.gc.levelType = "HomeBase";
				this.gc.levelTheme = 0;
				if (!this.gc.serverPlayer)
				{
					this.gc.sessionDataBig.curLevel = this.gc.playerAgent.oma.curLevel;
					Debug.Log("CURLEVEL CLIENT ONLY_6: " + this.gc.sessionDataBig.curLevel.ToString());
					this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.oma.curLevelEndless;
					this.gc.levelTheme = this.gc.playerAgent.oma.levelTheme;
				}
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLoad.homeBase, base.transform.position, base.transform.rotation);
				gameObject2.transform.position = new Vector2(51.2f - this.halfTileSize, 51.2f - this.halfTileSize);
				gameObject2.name = "ChunkStatic";
				gameObject2.transform.parent = this.gc.chunksNest.transform;
				gameObject2.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
				this.staticChunk = gameObject2.GetComponent<Chunk>();
				foreach (object obj2 in gameObject2.transform)
				{
					Transform transform2 = (Transform)obj2;
					if (transform2.GetComponent<Scenario>())
					{
						transform2.gameObject.SetActive(true);
					}
				}
				Chunk component2 = gameObject2.GetComponent<Chunk>();
				component2.chunkID = 0;
				component2.chunkX = 1;
				component2.chunkY = 1;
				this.mapChunkArray[6, 6].chunkID = 1;
				this.mapChunkArray[6, 5].chunkID = 1;
				this.mapChunkArray[6, 4].chunkID = 1;
				this.mapChunkArray[6, 3].chunkID = 1;
				this.mapChunkArray[5, 6].chunkID = 1;
				this.mapChunkArray[5, 5].chunkID = 1;
				this.mapChunkArray[5, 4].chunkID = 1;
				this.mapChunkArray[5, 3].chunkID = 1;
				this.mapChunkArray[4, 6].chunkID = 1;
				this.mapChunkArray[4, 5].chunkID = 1;
				this.mapChunkArray[4, 4].chunkID = 1;
				this.mapChunkArray[4, 3].chunkID = 1;
				this.mapChunkArray[3, 6].chunkID = 1;
				this.mapChunkArray[3, 5].chunkID = 1;
				this.mapChunkArray[3, 4].chunkID = 1;
				this.mapChunkArray[3, 3].chunkID = 1;
				this.mapChunkArray[2, 4].chunkID = 1;
				this.mapChunkArray[7, 4].chunkID = 1;
				this.mapChunkArray[7, 6].chunkID = 1;
				foreach (Unlock unlock in this.gc.sessionDataBig.homeBaseUnlocks)
				{
				}
				this.SetupBasicLevel();
				base.StartCoroutine(this.FillMapChunks());
				while (!this.allChunksFilled)
				{
					yield return null;
				}
				this.gc.cameraScript.zoomLevel = 0.49999997f;
				if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
				{
					this.gc.cameraScriptS1.zoomLevel = 0.4f;
					this.gc.cameraScriptS2.zoomLevel = 0.4f;
				}
				else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenMode == "Split")
				{
					this.gc.cameraScriptS1.zoomLevel = 0.3f;
					this.gc.cameraScriptS2.zoomLevel = 0.3f;
					this.gc.cameraScriptS3.zoomLevel = 0.3f;
					this.gc.cameraScriptS4.zoomLevel = 0.3f;
				}
				if (this.gc.unlocks.IsUnlocked("ShootingGallery", "HomeBase"))
				{
				}
			}
			else if (this.gc.staticChunk == "")
			{
				if (!this.gc.serverPlayer)
				{
					if (this.gc.playerAgent.oma.curLevel == -1)
					{
						Debug.Log("Waiting for proper level number from server");
						while (this.gc.playerAgent.oma.curLevel == -1)
						{
							yield return null;
						}
					}
					this.gc.sessionDataBig.curLevel = this.gc.playerAgent.oma.curLevel;
					Debug.Log("CURLEVEL CLIENT ONLY_7: " + this.gc.sessionDataBig.curLevel.ToString());
					this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.oma.curLevelEndless;
					this.gc.levelTheme = this.gc.playerAgent.oma.levelTheme;
				}
				else if (this.gc.sessionDataBig.curLevel == 0)
				{
					this.gc.sessionDataBig.curLevel = 1;
					Debug.Log("CURLEVEL SERVER ONLY_8: " + this.gc.sessionDataBig.curLevel.ToString());
					this.gc.sessionDataBig.curLevelEndless = 1;
					this.gc.sessionDataBig.curLevelActual = 1;
				}
				if (this.gc.serverPlayer)
				{
					if (this.gc.challenges.Contains("QuickGame"))
					{
						this.quickGame = true;
					}
				}
				else if (this.gc.challenges.Contains("QuickGame"))
				{
					this.quickGame = true;
				}
				else if (this.gc.playerAgent.oma.quickGame && !this.gc.challenges.Contains("QuickGame"))
				{
					this.gc.challenges.Add("QuickGame");
					this.gc.originalChallenges.Add("QuickGame");
					this.quickGame = true;
				}
				this.SetLevelTheme();
				Debug.Log("CREATING INITIAL MAP WITH SEED NUM: " + this.randomSeedNum.ToString() + " - UsedChunks Count: " + this.gc.sessionData.usedChunks.Count.ToString());
				global::UnityEngine.Random.InitState(this.randomSeedNum);
				this.CreateInitialMap();
				Debug.Log("Random Number After CreateInitialMap: " + global::UnityEngine.Random.Range(0, 1000).ToString());
				base.StartCoroutine(this.FillMapChunks());
				while (!this.allChunksFilled)
				{
					yield return null;
				}
				if (!this.gc.levelEditing)
				{
					if (this.gc.debugMode || this.gc.wasLevelEditing)
					{
						if (this.gc.consoleVersion)
						{
							this.gc.cameraScript.zoomLevel = 0.9f;
						}
						else
						{
							this.gc.cameraScript.zoomLevel = 0.2f;
						}
					}
					else
					{
						this.gc.cameraScript.zoomLevel = 0.49999997f;
						if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraScriptS1.zoomLevel = 0.4f;
							this.gc.cameraScriptS2.zoomLevel = 0.4f;
						}
						else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraScriptS1.zoomLevel = 0.3f;
							this.gc.cameraScriptS2.zoomLevel = 0.3f;
							this.gc.cameraScriptS3.zoomLevel = 0.3f;
							this.gc.cameraScriptS4.zoomLevel = 0.3f;
						}
					}
				}
			}
			else if (this.gc.staticChunk != "")
			{
				GameObject gameObject3 = null;
				for (int num4 = 0; num4 < this.gc.chunkLoad.chunkList.Count; num4++)
				{
					if (this.gc.chunkLoad.chunkList[num4].name == this.gc.staticChunk)
					{
						gameObject3 = this.gc.chunkLoad.chunkList[num4];
						break;
					}
				}
				Chunk chunk = null;
				GameObject gameObject4 = null;
				int num5 = 0;
				if (!this.gc.levelEditing && this.gc.staticChunk != "Streaming")
				{
					if (this.gc.basicSpawns)
					{
						ChunkData chunkData = null;
						for (int num6 = 0; num6 < this.chunkListBasic.Count; num6++)
						{
							if (this.chunkListBasic[num6].chunkName == this.gc.staticChunk)
							{
								chunkData = this.chunkListBasic[num6];
								break;
							}
						}
						gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.readChunks.chunkPrefab, base.transform.position, base.transform.rotation);
						Chunk component3 = gameObject4.GetComponent<Chunk>();
						gameObject4.name = chunkData.chunkName;
						component3.shape = chunkData.shape;
						num5 = component3.shape;
						component3.description = chunkData.description;
						component3.functionType = chunkData.functionType;
						component3.spawnerList = chunkData.spawnerList;
						try
						{
							component3.userCreated = chunkData.userCreated;
						}
						catch
						{
						}
						try
						{
							component3.customCharacterList = chunkData.customCharacterList;
						}
						catch
						{
						}
						chunk = component3;
						for (int num7 = 0; num7 < component3.spawnerList.Count; num7++)
						{
							SpawnerBasic spawnerBasic = new SpawnerBasic();
							this.gc.readChunks.CopySpawnerData(component3.spawnerList[num7], spawnerBasic);
							SpawnerBasic spawnerBasic2 = spawnerBasic;
							GameController gameController = this.gc;
							int num8 = gameController.spawnerCount;
							gameController.spawnerCount = num8 + 1;
							spawnerBasic2.spawnerID = num8;
							this.gc.spawnerBasicList.Add(spawnerBasic);
							this.gc.loadLevel.spawnersBasic.Add(spawnerBasic);
							this.gc.loadLevel.startingChunkReals.Add(chunk);
							spawnerBasic.startingChunk = 1;
						}
					}
					else
					{
						gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject3, base.transform.position, base.transform.rotation);
						chunk = gameObject4.GetComponent<Chunk>();
						if (gameObject4.name.Contains("Long"))
						{
							num5 = 5;
						}
						else
						{
							num5 = 6;
						}
					}
					if (num5 == 5)
					{
						gameObject4.transform.position = new Vector2(16f + this.halfTileSize, 20.16f);
					}
					else if (num5 == 6)
					{
						gameObject4.transform.position = new Vector2(20.16f, 20.16f);
					}
					else
					{
						gameObject4.transform.position = new Vector2(16f + this.halfTileSize, 11.84f);
					}
					gameObject4.name = "ChunkStatic";
					gameObject4.transform.SetParent(this.gc.chunksNest.transform);
					gameObject4.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
					this.staticChunk = gameObject4.GetComponent<Chunk>();
					foreach (object obj3 in gameObject4.transform)
					{
						Transform transform3 = (Transform)obj3;
						if (transform3.GetComponent<Scenario>())
						{
							transform3.gameObject.SetActive(true);
						}
					}
					chunk.chunkID = 0;
					chunk.chunkX = 1;
					chunk.chunkY = 1;
					int num9 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
					string text3 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
					string text4 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
					if (this.gc.wasLevelEditingChunk)
					{
						num9 = 0;
						text3 = "Normal";
						text4 = "Normal";
					}
					if (num9 == 1)
					{
						gameObject4.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
						chunk.chunkRotate = num9;
					}
					if (text3 == "Reverse")
					{
						gameObject4.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
						chunk.chunkDirX = text3;
					}
					if (text4 == "Reverse")
					{
						gameObject4.transform.localScale = new Vector3(gameObject4.transform.localScale.x, -0.01f, 1f);
						chunk.chunkDirY = text4;
					}
				}
				this.SetLevelTheme();
				base.StartCoroutine(this.FillFloors());
				while (!this.allChunksFilled)
				{
					yield return null;
				}
			}
		}
		this.SetLevelTheme();
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		this.gc.findFloorName();
		Debug.Log("RANDOM NUMBER 1.4: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		for (int num10 = 0; num10 < this.levelSizeAxis; num10++)
		{
			for (int num11 = 0; num11 < this.levelSizeAxis; num11++)
			{
				int chunkID = this.mapChunkArray[num10, num11].chunkID;
			}
		}
		Debug.Log("RANDOM NUMBER 1.5: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		if (this.gc.basicSpawns)
		{
			Debug.Log("Spawners Length: " + this.spawnersBasic.Count.ToString());
		}
		else
		{
			Debug.Log("Spawners Length: " + this.spawners.Count.ToString());
		}
		Debug.Log("RANDOM NUMBER 1.6: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		if (!this.gc.basicSpawns)
		{
			foreach (GameObject gameObject5 in this.spawners)
			{
				try
				{
					gameObject5.GetComponent<Spawner>().startingChunk = gameObject5.transform.parent.GetComponent<Chunk>().chunkID;
				}
				catch
				{
					try
					{
						gameObject5.GetComponent<Spawner>().startingChunk = gameObject5.transform.parent.transform.parent.GetComponent<Chunk>().chunkID;
					}
					catch
					{
						string text5 = "Spawner error in LoadLevel: ";
						GameObject gameObject6 = gameObject5;
						Debug.LogError(text5 + ((gameObject6 != null) ? gameObject6.ToString() : null));
					}
				}
			}
			foreach (GameObject gameObject7 in this.spawners)
			{
				Spawner component4 = gameObject7.GetComponent<Spawner>();
				if (component4.scenarioChunk == "")
				{
					try
					{
						component4.scenarioChunk = component4.transform.parent.GetComponent<Scenario>().scenarioChunk;
						if (component4.scenarioChoice == "")
						{
							component4.scenarioChoice = component4.transform.parent.GetComponent<Scenario>().name;
						}
					}
					catch
					{
					}
				}
			}
		}
		if (this.LevelContainsMayor())
		{
			for (int num12 = 0; num12 < this.gc.sessionData.bigQuestsCompleted.Count; num12++)
			{
				this.gc.sessionData.bigQuestsCompleted[num12] == "Gangbanger";
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log("RANDOM NUMBER 2: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		int wallSpawners = 0;
		int floorSpawners = 0;
		int lightSpawners = 0;
		bool highFrameRate = true;
		float maxChunkTime = 0.02f;
		float num13 = Time.realtimeSinceStartup;
		this.memoryTest = false;
		if (this.gc.streamingWorld)
		{
			this.settingUpInitialStreamingObjects = true;
			foreach (KeyValuePair<string, ObjectVar> entry2 in this.gc.objectVars.objectVarDic)
			{
				ObjectVar myObjectVar = entry2.Value;
				int num8;
				for (int i = 0; i < myObjectVar.initialSpawns; i = num8 + 1)
				{
					ObjectReal component5 = this.gc.poolsScene.SpawnObjectReal(entry2.Key, this.gr.objectPrefabDic[entry2.Key], Vector3.zero).GetComponent<ObjectReal>();
					if (!component5.movingObject)
					{
						component5.gameObject.isStatic = true;
					}
					if (component5.transform.childCount != 0)
					{
						Transform child = component5.transform.GetChild(0);
						if (child.localPosition.z != -1E-06f)
						{
							child.localPosition = new Vector3(child.localPosition.x, child.localPosition.y, -1E-06f);
						}
					}
					if (myObjectVar.originalName != "" && myObjectVar.originalName != null)
					{
						component5.objectRealRealName = this.gc.nameDB.GetName(myObjectVar.originalName, "Object");
					}
					else
					{
						component5.objectRealRealName = this.gc.nameDB.GetName(entry2.Key, "Object");
					}
					component5.go.SetActive(false);
					if (Time.realtimeSinceStartup - num13 > maxChunkTime)
					{
						yield return null;
						num13 = Time.realtimeSinceStartup;
					}
					num8 = i;
				}
				myObjectVar = null;
				entry2 = default(KeyValuePair<string, ObjectVar>);
			}
			Dictionary<string, ObjectVar>.Enumerator enumerator4 = default(Dictionary<string, ObjectVar>.Enumerator);
			this.gc.poolsScene.ResetPoolObjectReal();
			this.settingUpInitialStreamingObjects = false;
		}
		if (this.gc.basicSpawns)
		{
			if (highFrameRate)
			{
				List<SpawnerBasic> wallList = new List<SpawnerBasic>();
				List<Chunk> wallListChunks = new List<Chunk>();
				for (int num14 = 0; num14 < this.spawnersBasic.Count; num14++)
				{
					SpawnerBasic spawnerBasic3 = this.spawnersBasic[num14];
					Chunk chunk2 = this.startingChunkReals[num14];
					if (spawnerBasic3.spawnerType == "Wall")
					{
						wallList.Add(spawnerBasic3);
						wallListChunks.Add(chunk2);
					}
				}
				for (int num15 = 0; num15 < wallList.Count; num15++)
				{
					SpawnerBasic spawnerBasic4 = wallList[num15];
					Chunk chunk3 = wallListChunks[num15];
					int num16 = global::UnityEngine.Random.Range(num15, wallList.Count);
					wallList[num15] = wallList[num16];
					wallList[num16] = spawnerBasic4;
					wallListChunks[num15] = wallListChunks[num16];
					wallListChunks[num16] = chunk3;
				}
				int num8;
				for (int i = 0; i < wallList.Count; i = num8 + 1)
				{
					SpawnerBasic spawnerBasic5 = wallList[i];
					Chunk chunk4 = wallListChunks[i];
					global::UnityEngine.Random.InitState(this.randomSeedNum + i);
					this.gc.basicSpawn.DetermineSpawnType(spawnerBasic5, chunk4);
					num8 = wallSpawners;
					wallSpawners = num8 + 1;
					this.spawnersBasic.Remove(spawnerBasic5);
					this.startingChunkReals.Remove(chunk4);
					if (Time.realtimeSinceStartup - num13 > maxChunkTime)
					{
						yield return null;
						num13 = Time.realtimeSinceStartup;
					}
					num8 = i;
				}
				wallList = null;
				wallListChunks = null;
			}
			else
			{
				for (int num17 = 0; num17 < this.spawnersBasic.Count; num17++)
				{
					SpawnerBasic spawnerBasic6 = this.spawnersBasic[num17];
					Chunk chunk5 = this.startingChunkReals[num17];
					if (spawnerBasic6.spawnerType == "Wall")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic6, chunk5);
						int num8 = wallSpawners;
						wallSpawners = num8 + 1;
					}
				}
			}
		}
		else if (highFrameRate)
		{
			List<Spawner> wallList2 = new List<Spawner>();
			for (int num18 = 0; num18 < this.spawners.Count; num18++)
			{
				Spawner component6 = this.spawners[num18].GetComponent<Spawner>();
				if (component6.spawnerType == "Wall")
				{
					wallList2.Add(component6);
				}
			}
			for (int num19 = 0; num19 < wallList2.Count; num19++)
			{
				Spawner spawner = wallList2[num19];
				int num20 = global::UnityEngine.Random.Range(num19, wallList2.Count);
				wallList2[num19] = wallList2[num20];
				wallList2[num20] = spawner;
			}
			int num8;
			for (int i = 0; i < wallList2.Count; i = num8 + 1)
			{
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				Spawner spawner2 = wallList2[i];
				spawner2.DetermineSpawnType();
				num8 = wallSpawners;
				wallSpawners = num8 + 1;
				this.spawners.Remove(spawner2.gameObject);
				if (Time.realtimeSinceStartup - num13 > maxChunkTime)
				{
					yield return null;
					num13 = Time.realtimeSinceStartup;
				}
				num8 = i;
			}
			wallList2 = null;
		}
		else
		{
			for (int num21 = 0; num21 < this.spawners.Count; num21++)
			{
				Spawner component7 = this.spawners[num21].GetComponent<Spawner>();
				if (component7.spawnerType == "Wall")
				{
					component7.DetermineSpawnType();
					int num8 = wallSpawners;
					wallSpawners = num8 + 1;
				}
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log(string.Concat(new string[]
		{
			"RANDOM NUMBER 2.5: ",
			global::UnityEngine.Random.Range(0, 1000).ToString(),
			" - ",
			wallSpawners.ToString(),
			" - ",
			this.spawners.Count.ToString()
		}));
		if (this.gc.basicSpawns)
		{
			if (highFrameRate)
			{
				List<SpawnerBasic> wallList = new List<SpawnerBasic>();
				List<Chunk> wallListChunks = new List<Chunk>();
				for (int num22 = 0; num22 < this.spawnersBasic.Count; num22++)
				{
					SpawnerBasic spawnerBasic7 = this.spawnersBasic[num22];
					Chunk chunk6 = this.startingChunkReals[num22];
					if (spawnerBasic7.spawnerType == "Floor")
					{
						wallList.Add(spawnerBasic7);
						wallListChunks.Add(chunk6);
					}
				}
				for (int num23 = 0; num23 < wallList.Count; num23++)
				{
					SpawnerBasic spawnerBasic8 = wallList[num23];
					Chunk chunk7 = wallListChunks[num23];
					int num24 = global::UnityEngine.Random.Range(num23, wallList.Count);
					wallList[num23] = wallList[num24];
					wallList[num24] = spawnerBasic8;
					wallListChunks[num23] = wallListChunks[num24];
					wallListChunks[num24] = chunk7;
				}
				int num8;
				for (int i = 0; i < wallList.Count; i = num8 + 1)
				{
					SpawnerBasic spawnerBasic9 = wallList[i];
					Chunk chunk8 = wallListChunks[i];
					global::UnityEngine.Random.InitState(this.randomSeedNum + i);
					this.gc.basicSpawn.DetermineSpawnType(spawnerBasic9, chunk8);
					num8 = floorSpawners;
					floorSpawners = num8 + 1;
					this.spawnersBasic.Remove(spawnerBasic9);
					this.startingChunkReals.Remove(chunk8);
					if (Time.realtimeSinceStartup - num13 > maxChunkTime)
					{
						yield return null;
						num13 = Time.realtimeSinceStartup;
					}
					num8 = i;
				}
				wallList = null;
				wallListChunks = null;
			}
			else
			{
				for (int num25 = 0; num25 < this.spawnersBasic.Count; num25++)
				{
					SpawnerBasic spawnerBasic10 = this.spawnersBasic[num25];
					Chunk chunk9 = this.startingChunkReals[num25];
					if (spawnerBasic10.spawnerType == "Floor")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic10, chunk9);
						int num8 = floorSpawners;
						floorSpawners = num8 + 1;
					}
				}
			}
		}
		else if (highFrameRate)
		{
			List<Spawner> wallList2 = new List<Spawner>();
			for (int num26 = 0; num26 < this.spawners.Count; num26++)
			{
				Spawner component8 = this.spawners[num26].GetComponent<Spawner>();
				if (component8.spawnerType == "Floor")
				{
					wallList2.Add(component8);
				}
			}
			for (int num27 = 0; num27 < wallList2.Count; num27++)
			{
				Spawner spawner3 = wallList2[num27];
				int num28 = global::UnityEngine.Random.Range(num27, wallList2.Count);
				wallList2[num27] = wallList2[num28];
				wallList2[num28] = spawner3;
			}
			int num8;
			for (int i = 0; i < wallList2.Count; i = num8 + 1)
			{
				Spawner spawner4 = wallList2[i];
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				spawner4.DetermineSpawnType();
				num8 = floorSpawners;
				floorSpawners = num8 + 1;
				this.spawners.Remove(spawner4.gameObject);
				if (Time.realtimeSinceStartup - num13 > maxChunkTime)
				{
					yield return null;
					num13 = Time.realtimeSinceStartup;
				}
				num8 = i;
			}
			wallList2 = null;
		}
		else
		{
			for (int num29 = 0; num29 < this.spawners.Count; num29++)
			{
				Spawner component9 = this.spawners[num29].GetComponent<Spawner>();
				if (component9.spawnerType == "Floor")
				{
					component9.DetermineSpawnType();
					int num8 = floorSpawners;
					floorSpawners = num8 + 1;
				}
			}
		}
		if (((this.gc.levelTheme == 1 || this.gc.levelTheme == 3 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && this.gc.staticChunk == "" && this.gc.levelType == "Normal") || this.gc.playerAgent.oma.hasTracks)
		{
			this.hasTracks = true;
		}
		if (this.gc.customLevel)
		{
			for (int num30 = 0; num30 < this.customLevel.levelFeatures.Count; num30++)
			{
				if (this.customLevel.levelFeatures[num30].Contains("Tracks"))
				{
					this.hasTracks = true;
					break;
				}
			}
		}
		if (this.hasTracks && !this.gc.levelEditing)
		{
			global::UnityEngine.Random.InitState(this.randomSeedNum);
			this.gc.tileInfo.PlaceTracks();
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		if (this.gc.levelTheme == 1 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
		{
			this.hasFlameGrates = true;
		}
		if (this.gc.customLevel)
		{
			this.hasFlameGrates = this.customLevel.levelFeatures.Contains("FlameGrate");
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log("RANDOM NUMBER 3.5: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		this.gc.rnd.LoadRandomness();
		if (this.gc.sessionData.syringeReferences.Count == 0)
		{
			this.gc.syringeColorsAvailable.Add("Red");
			this.gc.syringeColorsAvailable.Add("Blue");
			this.gc.syringeColorsAvailable.Add("Cyan");
			this.gc.syringeColorsAvailable.Add("Green");
			this.gc.syringeColorsAvailable.Add("Purple");
			this.gc.syringeColorsAvailable.Add("Pink");
			this.gc.syringeColorsAvailable.Add("White");
			this.gc.syringeColorsAvailable.Add("Yellow");
			this.gc.syringeColorsAvailable.Add("Orange");
			this.gc.syringeColorsAvailable.Add("Grey");
			this.gc.syringeColorsAvailable.Add("Black");
			this.gc.syringeColorsAvailable.Add("Brown");
			RandomList randomList = this.gc.randomSelection.randomListTable["SyringeContents"];
			for (int num31 = 0; num31 < randomList.elementListDefinition.Count; num31++)
			{
				RandomElement randomElement = randomList.elementListDefinition[num31];
				SyringeReference syringeReference = new SyringeReference();
				syringeReference.myEffect = randomElement.rName;
				int num32 = global::UnityEngine.Random.Range(0, this.gc.syringeColorsAvailable.Count - 1);
				syringeReference.myColor = this.gc.syringeColorsAvailable[num32];
				this.gc.syringeReferences.Add(syringeReference);
				this.gc.sessionData.syringeReferences.Add(syringeReference);
				this.gc.syringeColorsAvailable.RemoveAt(num32);
			}
		}
		else if (this.gc.multiplayerMode)
		{
			RandomList randomList2 = this.gc.randomSelection.randomListTable["SyringeContents"];
			for (int num33 = 0; num33 < randomList2.elementListDefinition.Count; num33++)
			{
				global::UnityEngine.Random.Range(0, this.gc.syringeColorsAvailable.Count - 1);
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log("RANDOM NUMBER 4: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		if (this.gc.basicSpawns)
		{
			if (highFrameRate)
			{
				List<SpawnerBasic> wallList = new List<SpawnerBasic>();
				List<Chunk> wallListChunks = new List<Chunk>();
				for (int num34 = 0; num34 < this.spawnersBasic.Count; num34++)
				{
					SpawnerBasic spawnerBasic11 = this.spawnersBasic[num34];
					Chunk chunk10 = this.startingChunkReals[num34];
					if (spawnerBasic11.spawnerType == "Light")
					{
						wallList.Add(spawnerBasic11);
						wallListChunks.Add(chunk10);
					}
				}
				for (int num35 = 0; num35 < wallList.Count; num35++)
				{
					SpawnerBasic spawnerBasic12 = wallList[num35];
					Chunk chunk11 = wallListChunks[num35];
					int num36 = global::UnityEngine.Random.Range(num35, wallList.Count);
					wallList[num35] = wallList[num36];
					wallList[num36] = spawnerBasic12;
					wallListChunks[num35] = wallListChunks[num36];
					wallListChunks[num36] = chunk11;
				}
				int num8;
				for (int i = 0; i < wallList.Count; i = num8 + 1)
				{
					SpawnerBasic spawnerBasic13 = wallList[i];
					Chunk chunk12 = wallListChunks[i];
					global::UnityEngine.Random.InitState(this.randomSeedNum + i);
					this.gc.basicSpawn.DetermineSpawnType(spawnerBasic13, chunk12);
					num8 = lightSpawners;
					lightSpawners = num8 + 1;
					this.spawnersBasic.Remove(spawnerBasic13);
					this.startingChunkReals.Remove(chunk12);
					if (Time.realtimeSinceStartup - num13 > maxChunkTime)
					{
						yield return null;
						num13 = Time.realtimeSinceStartup;
					}
					num8 = i;
				}
				wallList = null;
				wallListChunks = null;
			}
			else
			{
				for (int num37 = 0; num37 < this.spawnersBasic.Count; num37++)
				{
					SpawnerBasic spawnerBasic14 = this.spawnersBasic[num37];
					Chunk chunk13 = this.startingChunkReals[num37];
					if (spawnerBasic14.spawnerType == "Light")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic14, chunk13);
						int num8 = lightSpawners;
						lightSpawners = num8 + 1;
					}
				}
			}
		}
		else if (highFrameRate)
		{
			List<Spawner> wallList2 = new List<Spawner>();
			for (int num38 = 0; num38 < this.spawners.Count; num38++)
			{
				Spawner component10 = this.spawners[num38].GetComponent<Spawner>();
				if (component10.spawnerType == "Light")
				{
					wallList2.Add(component10);
				}
			}
			for (int num39 = 0; num39 < wallList2.Count; num39++)
			{
				Spawner spawner5 = wallList2[num39];
				int num40 = global::UnityEngine.Random.Range(num39, wallList2.Count);
				wallList2[num39] = wallList2[num40];
				wallList2[num40] = spawner5;
			}
			int num8;
			for (int i = 0; i < wallList2.Count; i = num8 + 1)
			{
				Spawner spawner6 = wallList2[i];
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				spawner6.DetermineSpawnType();
				num8 = lightSpawners;
				lightSpawners = num8 + 1;
				this.spawners.Remove(spawner6.gameObject);
				if (Time.realtimeSinceStartup - num13 > maxChunkTime)
				{
					yield return null;
					num13 = Time.realtimeSinceStartup;
				}
				num8 = i;
			}
			wallList2 = null;
		}
		else
		{
			for (int num41 = 0; num41 < this.spawners.Count; num41++)
			{
				Spawner component11 = this.spawners[num41].GetComponent<Spawner>();
				if (component11.spawnerType == "Light")
				{
					component11.DetermineSpawnType();
					int num8 = lightSpawners;
					lightSpawners = num8 + 1;
				}
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log("RANDOM NUMBER 4.5: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		if (this.gc.serverPlayer || this.gc.levelType == "HomeBase")
		{
			if (this.gc.basicSpawns)
			{
				if (highFrameRate)
				{
					List<SpawnerBasic> wallList = new List<SpawnerBasic>();
					List<Chunk> wallListChunks = new List<Chunk>();
					for (int num42 = 0; num42 < this.spawnersBasic.Count; num42++)
					{
						SpawnerBasic spawnerBasic15 = this.spawnersBasic[num42];
						Chunk chunk14 = this.startingChunkReals[num42];
						if (spawnerBasic15.spawnerType != "Wall" && spawnerBasic15.spawnerType != "Floor" && spawnerBasic15.spawnerType != "Light")
						{
							wallList.Add(spawnerBasic15);
							wallListChunks.Add(chunk14);
						}
					}
					for (int num43 = 0; num43 < wallList.Count; num43++)
					{
						SpawnerBasic spawnerBasic16 = wallList[num43];
						Chunk chunk15 = wallListChunks[num43];
						int num44 = global::UnityEngine.Random.Range(num43, wallList.Count);
						wallList[num43] = wallList[num44];
						wallList[num44] = spawnerBasic16;
						wallListChunks[num43] = wallListChunks[num44];
						wallListChunks[num44] = chunk15;
					}
					int num8;
					for (int i = 0; i < wallList.Count; i = num8 + 1)
					{
						SpawnerBasic spawnerBasic17 = wallList[i];
						Chunk chunk16 = wallListChunks[i];
						global::UnityEngine.Random.InitState(this.randomSeedNum + i);
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic17, chunk16);
						this.spawnersBasic.Remove(spawnerBasic17);
						this.startingChunkReals.Remove(chunk16);
						if (Time.realtimeSinceStartup - num13 > maxChunkTime)
						{
							yield return null;
							num13 = Time.realtimeSinceStartup;
						}
						num8 = i;
					}
					wallList = null;
					wallListChunks = null;
				}
				else
				{
					for (int num45 = 0; num45 < this.spawnersBasic.Count; num45++)
					{
						SpawnerBasic spawnerBasic18 = this.spawnersBasic[num45];
						Chunk chunk17 = this.startingChunkReals[num45];
						if (spawnerBasic18.spawnerType != "Wall" && spawnerBasic18.spawnerType != "Floor" && spawnerBasic18.spawnerType != "Light")
						{
							this.gc.basicSpawn.DetermineSpawnType(spawnerBasic18, chunk17);
						}
					}
				}
			}
			else if (highFrameRate)
			{
				List<Spawner> wallList2 = new List<Spawner>();
				for (int num46 = 0; num46 < this.spawners.Count; num46++)
				{
					Spawner component12 = this.spawners[num46].GetComponent<Spawner>();
					if (component12.spawnerType != "Wall" && component12.spawnerType != "Floor" && component12.spawnerType != "Light")
					{
						wallList2.Add(component12);
					}
				}
				for (int num47 = 0; num47 < wallList2.Count; num47++)
				{
					Spawner spawner7 = wallList2[num47];
					int num48 = global::UnityEngine.Random.Range(num47, wallList2.Count);
					wallList2[num47] = wallList2[num48];
					wallList2[num48] = spawner7;
				}
				int num8;
				for (int i = 0; i < wallList2.Count; i = num8 + 1)
				{
					Spawner spawner8 = wallList2[i];
					global::UnityEngine.Random.InitState(this.randomSeedNum + i);
					if (this.memoryTest)
					{
						if (spawner8.spawnerType == "Agent")
						{
							this.gc.spawnerMain.SpawnAgent(spawner8.transform.position, null, spawner8.name);
						}
					}
					else
					{
						spawner8.DetermineSpawnType();
					}
					this.spawners.Remove(spawner8.gameObject);
					if (Time.realtimeSinceStartup - num13 > maxChunkTime)
					{
						yield return null;
						if (this.memoryTest)
						{
							yield return null;
							yield return null;
						}
						num13 = Time.realtimeSinceStartup;
					}
					num8 = i;
				}
				wallList2 = null;
			}
			else
			{
				for (int num49 = 0; num49 < this.spawners.Count; num49++)
				{
					Spawner component13 = this.spawners[num49].GetComponent<Spawner>();
					if (component13.spawnerType != "Wall" && component13.spawnerType != "Floor" && component13.spawnerType != "Light")
					{
						component13.DetermineSpawnType();
					}
				}
			}
		}
		this.spawnersBasic.Clear();
		this.startingChunkReals.Clear();
		Debug.Log("RANDOM NUMBER 5: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		if (!this.gc.streamingWorld)
		{
			for (int num50 = 0; num50 < this.levelSizeAxis; num50++)
			{
				for (int num51 = 0; num51 < this.levelSizeAxis; num51++)
				{
					int num52 = num50 * 16;
					int num53 = num50 * 16 + 16;
					int num54 = 160 - num51 * 16;
					int num55 = 160 - num51 * 16 - 16;
					for (int num56 = num52; num56 < num53; num56++)
					{
						for (int num57 = num54; num57 > num55; num57--)
						{
							if (num56 == 0 || num57 == 160 || num56 == (this.levelSizeAxis - 1) * 16 + 16 - 1 || num57 == 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
							{
								this.tilemapWalls.ClearTile(num56, num57 - 1, 0);
								TileData tileData = this.tileInfo.tileArray[num56, num57 - 1];
								tileData.wallMaterialOffset = 0;
								tileData.wallMaterialOffsetTop = 0;
								tileData.wallMaterial = wallMaterialType.None;
								this.tilemapFloors.SetTile(num56, num57 - 1, 0, 206);
								this.tilemapFloors2.SetTile(num56, num57 - 1, 0, 206);
								tileData.hole = true;
								if (num57 == 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1 && num56 != 0 && num56 != (this.levelSizeAxis - 1) * 16 + 16 - 1)
								{
									this.tilemapFloors.SetTile(num56, num57 - 1, 0, this.gc.Choose<int>(194, 208, new int[] { 209, 210, 211 }));
								}
								else
								{
									this.tilemapFloors.SetTile(num56, num57 - 1, 0, 193);
								}
								tileData.floorMaterialOffset = 192;
								tileData.floorMaterial = floorMaterialType.Hole;
							}
						}
					}
				}
			}
			if (this.gc.levelShape == 0)
			{
				for (int num58 = 0; num58 < this.levelSizeAxis; num58++)
				{
					for (int num59 = 0; num59 < this.levelSizeAxis; num59++)
					{
						int num60 = num58 * 16;
						int num61 = num58 * 16 + 16;
						int num62 = 160 - num59 * 16;
						int num63 = 160 - num59 * 16 - 16;
						for (int num64 = num60; num64 < num61; num64++)
						{
							for (int num65 = num62; num65 > num63; num65--)
							{
								if (num64 % 16 == 15 && num65 % 16 == 0)
								{
									if (this.tileInfo.tileArray[num64, num65 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64 + 1, num65].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64 - 1, num65 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64 - 1, num65 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64, num65 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64 + 1, num65 - 1].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num64, num65].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num64, num65].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num64 - 1, num65].wallMaterial == wallMaterialType.None)
									{
										int num66 = 0;
										if (this.gc.levelTheme == 0)
										{
											num66 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
										}
										else if (this.gc.levelTheme == 1)
										{
											num66 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
										}
										else if (this.gc.levelTheme == 2)
										{
											num66 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
										}
										else if (this.gc.levelTheme == 3)
										{
											num66 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
										}
										else if (this.gc.levelTheme == 4)
										{
											num66 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
										}
										else if (this.gc.levelTheme == 5)
										{
											num66 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
										}
										TileData tileData2 = this.tileInfo.tileArray[num64, num65 - 1];
										this.tilemapWalls.ClearTile(num64, num65 - 1, 0);
										tileData2.wallMaterialOffset = 0;
										tileData2.wallMaterialOffsetTop = 0;
										tileData2.wallMaterial = wallMaterialType.None;
										this.tilemapFloors2.SetTile(num64, num65 - 1, 0, num66);
										TileData tileData3 = this.tileInfo.tileArray[num64 + 1, num65];
										this.tilemapWalls.ClearTile(num64 + 1, num65, 0);
										tileData3.wallMaterialOffset = 0;
										tileData3.wallMaterialOffsetTop = 0;
										tileData3.wallMaterial = wallMaterialType.None;
										this.tilemapFloors2.SetTile(num64 + 1, num65, 0, num66);
									}
								}
								else if (num64 % 16 == 0 && num65 % 16 == 0 && this.tileInfo.tileArray[num64, num65 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64 + 1, num65 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64 + 1, num65 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64, num65 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64 - 1, num65].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num64 - 1, num65 - 2].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num64 - 1, num65 - 1].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num64, num65].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num64 + 1, num65].wallMaterial == wallMaterialType.None)
								{
									int num67 = 0;
									if (this.gc.levelTheme == 0)
									{
										num67 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 1)
									{
										num67 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 2)
									{
										num67 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 3)
									{
										num67 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 4)
									{
										num67 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 5)
									{
										num67 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
									}
									TileData tileData4 = this.tileInfo.tileArray[num64, num65 - 1];
									this.tilemapWalls.ClearTile(num64, num65 - 1, 0);
									tileData4.wallMaterialOffset = 0;
									tileData4.wallMaterialOffsetTop = 0;
									tileData4.wallMaterial = wallMaterialType.None;
									this.tilemapFloors2.SetTile(num64, num65 - 1, 0, num67);
									TileData tileData5 = this.tileInfo.tileArray[num64 - 1, num65];
									this.tilemapWalls.ClearTile(num64 - 1, num65, 0);
									tileData5.wallMaterialOffset = 0;
									tileData5.wallMaterialOffsetTop = 0;
									tileData5.wallMaterial = wallMaterialType.None;
									this.tilemapFloors2.SetTile(num64 - 1, num65, 0, num67);
								}
							}
						}
					}
				}
			}
		}
		if ((this.gc.levelTheme == 4 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && this.gc.staticChunk == "" && this.gc.serverPlayer && this.gc.levelType == "Normal")
		{
			this.gc.tileInfo.PlaceLockdownWalls();
			this.hasLockdownWalls = true;
		}
		if (this.gc.customLevel)
		{
			this.hasLockdownWalls = this.customLevel.levelFeatures.Contains("LockdownWall");
		}
		Debug.Log("RANDOM NUMBER 6: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		if (this.gc.serverPlayer && !this.gc.streamingWorld)
		{
			this.tileInfo.SetupWallTiles(false, null);
			this.tileInfo.SetupFloorTiles(false, null);
			GameObject[] array = GameObject.FindGameObjectsWithTag("ChunkHelper");
			int num8;
			for (num8 = 0; num8 < array.Length; num8++)
			{
				global::UnityEngine.Object.Destroy(array[num8]);
			}
			if (this.gc.lightingType == "Full")
			{
				this.gc.poolsScene.NLWalls = false;
			}
			else
			{
				this.gc.poolsScene.NLWalls = true;
			}
			for (int i = 0; i < this.gc.tileInfo.tileArray.GetLength(0); i = num8 + 1)
			{
				for (int j = 0; j < this.gc.tileInfo.tileArray.GetLength(1); j = num8 + 1)
				{
					TileData tileData6 = this.gc.tileInfo.tileArray[i, j];
					this.gc.tileInfo.BuildWallObject(tileData6, null, false);
					if (Time.realtimeSinceStartup - num13 > maxChunkTime)
					{
						yield return null;
						num13 = Time.realtimeSinceStartup;
					}
					num8 = j;
				}
				num8 = i;
			}
		}
		Debug.Log("RANDOM NUMBER 7: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		base.StartCoroutine(this.SetupMore());
		yield break;
		yield break;
	}

	public void SetLevelTheme()
	{
		if (this.gc.levelType == "HomeBase" || this.gc.levelType == "Tutorial")
		{
			this.gc.levelTheme = 0;
		}
		else if (this.gc.wasLevelEditingChunk)
		{
			this.gc.levelTheme = this.gc.levelEditor.curLevelTheme;
		}
		else if (this.gc.customLevel)
		{
			this.gc.levelTheme = this.customLevel.levelTheme;
		}
		else if (!this.gc.sessionDataBig.challenges.Contains("Endless") && ((!this.quickGame && this.gc.sessionDataBig.curLevel == 16) || (this.quickGame && this.gc.sessionDataBig.curLevel == 11)))
		{
			this.hasSetLevelTheme = true;
			this.gc.levelTheme = 5;
		}
		else if (!this.hasSetLevelTheme && this.gc.serverPlayer)
		{
			this.hasSetLevelTheme = true;
			bool flag = this.gc.challenges.Contains("NoSlums");
			bool flag2 = this.gc.challenges.Contains("NoIndustrial");
			bool flag3 = this.gc.challenges.Contains("NoPark");
			bool flag4 = this.gc.challenges.Contains("NoDowntown");
			bool flag5 = this.gc.challenges.Contains("NoUptown");
			if (flag && flag2 && flag3 && flag4 && flag5)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
			}
			int num = 0;
			if (!flag)
			{
				num++;
			}
			if (!flag2)
			{
				num++;
			}
			if (!flag3)
			{
				num++;
			}
			if (!flag4)
			{
				num++;
			}
			if (!flag5)
			{
				num++;
			}
			if (this.gc.sessionData.levelTheme != -1)
			{
				this.gc.levelTheme = this.gc.sessionData.levelTheme;
				this.gc.sessionData.levelTheme = -1;
			}
			int levelTheme = this.gc.levelTheme;
			bool flag6 = false;
			bool flag7 = false;
			if ((!this.quickGame && (this.gc.sessionDataBig.curLevel == 1 || this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 7 || this.gc.sessionDataBig.curLevel == 10 || this.gc.sessionDataBig.curLevel == 13)) || (this.quickGame && (this.gc.sessionDataBig.curLevel == 1 || this.gc.sessionDataBig.curLevel == 3 || this.gc.sessionDataBig.curLevel == 5 || this.gc.sessionDataBig.curLevel == 7 || this.gc.sessionDataBig.curLevel == 9)))
			{
				flag6 = true;
			}
			else
			{
				flag7 = true;
			}
			if (this.gc.sessionDataBig.curLevelEndless <= 1)
			{
				flag6 = false;
			}
			if (num == 1)
			{
				flag6 = false;
			}
			if (this.gc.debugMode || this.gc.arcadeMode)
			{
				flag6 = false;
				flag7 = false;
			}
			if (this.gc.challenges.Contains("RandomLevelThemes"))
			{
				List<int> list = new List<int>();
				if (!flag)
				{
					list.Add(0);
				}
				if (!flag2)
				{
					list.Add(1);
				}
				if (!flag3)
				{
					list.Add(2);
				}
				if (!flag4)
				{
					list.Add(3);
				}
				if (!flag5)
				{
					list.Add(4);
				}
				this.gc.levelTheme = list[global::UnityEngine.Random.Range(0, list.Count)];
				flag7 = false;
				flag6 = false;
			}
			if (!flag7 && !this.gc.challenges.Contains("RandomLevelThemes"))
			{
				if (flag6)
				{
					this.gc.levelTheme = -1;
				}
				if ((!this.quickGame && this.gc.sessionDataBig.curLevel >= 0 && this.gc.sessionDataBig.curLevel <= 3 && !this.gc.debugMode) || (this.quickGame && this.gc.sessionDataBig.curLevel >= 0 && this.gc.sessionDataBig.curLevel <= 2 && !this.gc.debugMode))
				{
					if ((!flag6 || levelTheme != 0) && !flag)
					{
						this.gc.levelTheme = 0;
					}
					if (flag || this.gc.levelTheme == -1)
					{
						if ((!flag6 || levelTheme != 1) && !flag2)
						{
							this.gc.levelTheme = 1;
						}
						if (flag2 || this.gc.levelTheme == -1)
						{
							if ((!flag6 || levelTheme != 2) && !flag3)
							{
								this.gc.levelTheme = 2;
							}
							if (flag3 || this.gc.levelTheme == -1)
							{
								if ((!flag6 || levelTheme != 3) && !flag4)
								{
									this.gc.levelTheme = 3;
								}
								if ((flag4 || this.gc.levelTheme == -1) && !flag5)
								{
									this.gc.levelTheme = 4;
								}
							}
						}
					}
				}
				else if ((!this.quickGame && this.gc.sessionDataBig.curLevel >= 4 && this.gc.sessionDataBig.curLevel <= 6) || (this.quickGame && this.gc.sessionDataBig.curLevel >= 3 && this.gc.sessionDataBig.curLevel <= 4))
				{
					if ((!flag6 || levelTheme != 1) && !flag2)
					{
						this.gc.levelTheme = 1;
					}
					if (flag2 || this.gc.levelTheme == -1)
					{
						if ((!flag6 || levelTheme != 2) && !flag3)
						{
							this.gc.levelTheme = 2;
						}
						if (flag3 || this.gc.levelTheme == -1)
						{
							if ((!flag6 || levelTheme != 3) && !flag4)
							{
								this.gc.levelTheme = 3;
							}
							if (flag4 || this.gc.levelTheme == -1)
							{
								if ((!flag6 || levelTheme != 4) && !flag5)
								{
									this.gc.levelTheme = 4;
								}
								if ((flag5 || this.gc.levelTheme == -1) && !flag)
								{
									this.gc.levelTheme = 0;
								}
							}
						}
					}
				}
				else if ((!this.quickGame && this.gc.sessionDataBig.curLevel >= 7 && this.gc.sessionDataBig.curLevel <= 9) || (this.quickGame && this.gc.sessionDataBig.curLevel >= 5 && this.gc.sessionDataBig.curLevel <= 6))
				{
					if ((!flag6 || levelTheme != 2) && !flag3)
					{
						this.gc.levelTheme = 2;
					}
					if (flag3 || this.gc.levelTheme == -1)
					{
						if ((!flag6 || levelTheme != 3) && !flag4)
						{
							this.gc.levelTheme = 3;
						}
						if (flag4 || this.gc.levelTheme == -1)
						{
							if ((!flag6 || levelTheme != 4) && !flag5)
							{
								this.gc.levelTheme = 4;
							}
							if (flag5 || this.gc.levelTheme == -1)
							{
								if ((!flag6 || levelTheme != 1) && !flag2)
								{
									this.gc.levelTheme = 1;
								}
								if ((flag2 || this.gc.levelTheme == -1) && !flag)
								{
									this.gc.levelTheme = 0;
								}
							}
						}
					}
				}
				else if ((!this.quickGame && this.gc.sessionDataBig.curLevel >= 10 && this.gc.sessionDataBig.curLevel <= 12) || (this.quickGame && this.gc.sessionDataBig.curLevel >= 7 && this.gc.sessionDataBig.curLevel <= 8))
				{
					if ((!flag6 || levelTheme != 3) && !flag4)
					{
						this.gc.levelTheme = 3;
					}
					if (flag4 || this.gc.levelTheme == -1)
					{
						if ((!flag6 || levelTheme != 4) && !flag5)
						{
							this.gc.levelTheme = 4;
						}
						if (flag5 || this.gc.levelTheme == -1)
						{
							if ((!flag6 || levelTheme != 2) && !flag3)
							{
								this.gc.levelTheme = 2;
							}
							if (flag3 || this.gc.levelTheme == -1)
							{
								if ((!flag6 || levelTheme != 1) && !flag2)
								{
									this.gc.levelTheme = 1;
								}
								if ((flag2 || this.gc.levelTheme == -1) && !flag)
								{
									this.gc.levelTheme = 0;
								}
							}
						}
					}
				}
				else if ((!this.quickGame && this.gc.sessionDataBig.curLevel >= 13 && this.gc.sessionDataBig.curLevel <= 15) || (this.quickGame && this.gc.sessionDataBig.curLevel >= 9 && this.gc.sessionDataBig.curLevel <= 10))
				{
					if ((!flag6 || levelTheme != 4) && !flag5)
					{
						this.gc.levelTheme = 4;
					}
					if (flag5 || this.gc.levelTheme == -1)
					{
						if ((!flag6 || levelTheme != 3) && !flag4)
						{
							this.gc.levelTheme = 3;
						}
						if (flag4 || this.gc.levelTheme == -1)
						{
							if ((!flag6 || levelTheme != 2) && !flag3)
							{
								this.gc.levelTheme = 2;
							}
							if (flag3 || this.gc.levelTheme == -1)
							{
								if ((!flag6 || levelTheme != 1) && !flag2)
								{
									this.gc.levelTheme = 1;
								}
								if ((flag2 || this.gc.levelTheme == -1) && !flag)
								{
									this.gc.levelTheme = 0;
								}
							}
						}
					}
				}
			}
			if (!this.gc.challenges.Contains("RandomLevelThemes") && this.gc.levelTheme == -1)
			{
				if ((!flag6 || levelTheme != 0) && !flag)
				{
					this.gc.levelTheme = 0;
				}
				if (flag || this.gc.levelTheme == -1)
				{
					if ((!flag6 || levelTheme != 1) && !flag2)
					{
						this.gc.levelTheme = 1;
					}
					if (flag2 || this.gc.levelTheme == -1)
					{
						if ((!flag6 || levelTheme != 2) && !flag3)
						{
							this.gc.levelTheme = 2;
						}
						if (flag3 || this.gc.levelTheme == -1)
						{
							if ((!flag6 || levelTheme != 3) && !flag4)
							{
								this.gc.levelTheme = 3;
							}
							if ((flag4 || this.gc.levelTheme == -1) && !flag5)
							{
								this.gc.levelTheme = 4;
							}
						}
					}
				}
			}
			if (this.gc.levelTheme == 3)
			{
				if (this.gc.percentChance(50) && !this.gc.sessionData.didCanalHoles && this.gc.serverPlayer)
				{
					this.gc.sessionData.didCanalHoles = true;
				}
			}
			else
			{
				this.gc.sessionData.didCanalHoles = false;
			}
			bool serverPlayer = this.gc.serverPlayer;
		}
		if (this.gc.oneTimeVersion)
		{
			if (this.gc.sessionDataBig.curLevelEndless == 2)
			{
				this.gc.levelTheme = 2;
			}
			else if (this.gc.sessionDataBig.curLevelEndless == 3)
			{
				this.gc.levelTheme = 3;
			}
		}
		this.SetNormalLighting();
		Debug.Log("Set Level Theme: " + this.gc.levelTheme.ToString());
	}

	public void SetupBasicLevel()
	{
		for (int i = 0; i < this.levelSizeAxis; i++)
		{
			for (int j = 0; j < this.levelSizeAxis; j++)
			{
				if (this.mapChunkArray[i, j].chunkID != 0)
				{
					for (int k = i * 16; k < i * 16 + 16; k++)
					{
						for (int l = 160 - j * 16; l > 160 - j * 16 - 16; l--)
						{
							this.tilemapWalls.ClearTile(k, l - 1, 0);
							this.tileInfo.tileArray[k, l - 1].chunkID = this.mapChunkArray[i, j].chunkID;
							int num = global::UnityEngine.Random.Range(0, 0);
							this.tilemapFloors2.SetTile(k, l - 1, 0, num);
						}
					}
				}
				else
				{
					this.mapChunkArray[i, j].filled = true;
					int num2 = i * 16;
					int num3 = i * 16 + 16;
					int num4 = 160 - j * 16;
					int num5 = 160 - j * 16 - 16;
					for (int m = num2; m < num3; m++)
					{
						for (int n = num4; n > num5; n--)
						{
							if (m != 0 && n != 160 && m != (this.levelSizeAxis - 1) * 16 + 16 - 1 && n != 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
							{
								int num6 = 0;
								int num7 = 0;
								switch (this.gc.levelTheme)
								{
								case 0:
									num6 = 72;
									num7 = 140;
									break;
								case 1:
									num6 = 244;
									num7 = 1015;
									break;
								case 2:
									num6 = 220;
									num7 = 1085;
									break;
								case 3:
									num6 = 228;
									num7 = 1155;
									break;
								case 4:
									num6 = 236;
									num7 = 1225;
									break;
								case 5:
									num6 = 300;
									num7 = 1673;
									break;
								}
								TileData tileData = this.tileInfo.tileArray[m, n - 1];
								this.tilemapWalls.SetTile(m, n - 1, 0, 0);
								tileData.wallMaterialOffset = num6;
								tileData.wallMaterialOffsetTop = num7;
								tileData.wallFrontVariation = true;
								tileData.wallMaterial = wallMaterialType.Border;
								int num8 = global::UnityEngine.Random.Range(0, 0);
								this.tilemapFloors2.SetTile(m, n - 1, 0, num8);
								tileData.chunkID = this.mapChunkArray[i, j].chunkID;
							}
						}
					}
				}
			}
		}
	}

	public IEnumerator SetupMore()
	{
		Debug.Log("50% - RANDOM NUMBER 8: " + global::UnityEngine.Random.Range(0, 1000).ToString());
		this.startedSetupMore = true;
		this.gc.proTip.IncreaseLoadAmount();
		if (((!this.gc.mainGUI.menuGUI.titleScreen && this.gc.sessionDataBig.curLevel > 0) || this.gc.levelType == "Attract" || this.gc.levelType == "HomeBase" || this.gc.levelType == "Tutorial" || this.gc.levelEditing) && (!this.gc.debugMode || this.gc.musicOn))
		{
			this.gc.audioHandler.MusicLoad();
		}
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		if (!this.gc.streamingWorld)
		{
			for (int i = 0; i < objectRealList.Count; i++)
			{
				ObjectReal objectReal = objectRealList[i];
				if (objectReal.objectName == "Door" || objectReal.objectName == "Window")
				{
					if (objectReal.objectName == "Door")
					{
						this.ClearDoorWindowWalls("Door", objectReal.tr.position.x, objectReal.tr.position.y);
						if (this.gc.serverPlayer && !this.gc.tileInfo.doorPositions.Contains(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y)))
						{
							this.gc.tileInfo.doorPositions.Add(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y));
						}
					}
					else if (objectReal.objectName == "Window")
					{
						if (objectReal.direction == "N" || objectReal.direction == "S")
						{
							this.ClearDoorWindowWalls("WindowNS", objectReal.tr.position.x, objectReal.tr.position.y);
							if (this.gc.serverPlayer && !this.gc.tileInfo.windowPositionsNS.Contains(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y)))
							{
								this.gc.tileInfo.windowPositionsNS.Add(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y));
							}
						}
						else
						{
							this.ClearDoorWindowWalls("WindowEW", objectReal.tr.position.x, objectReal.tr.position.y);
							if (this.gc.serverPlayer && !this.gc.tileInfo.windowPositionsEW.Contains(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y)))
							{
								this.gc.tileInfo.windowPositionsEW.Add(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y));
							}
						}
					}
				}
			}
		}
		if (this.gc.serverPlayer)
		{
			this.setupInitialWalls = true;
		}
		if (!this.gc.serverPlayer)
		{
			List<ObjectReal> objectRealListTemp = this.gc.objectRealListTemp;
			for (int j = 0; j < objectRealListTemp.Count; j++)
			{
				ObjectReal objectReal2 = objectRealListTemp[j];
				this.gc.playfieldObjectDic.Remove(objectReal2.UID);
				this.gc.objectRealList.Remove(objectReal2);
				this.gc.objectRealListActive.Remove(objectReal2);
				this.gc.objectRealListAnimator.Remove(objectReal2);
				this.gc.objectRealListAnimatedSprite.Remove(objectReal2);
				this.gc.objectRealListUpdate.Remove(objectReal2);
				this.gc.quests.RemoveObjectFromQuestLists(objectReal2);
				this.gc.quests.bigQuestObjectList.Remove(objectReal2);
				global::UnityEngine.Object.Destroy(objectReal2.gameObject);
			}
			Debug.Log("readyForSetupMore2 true");
			this.readyForSetupMore2 = true;
		}
		else
		{
			base.Invoke("SetupMore2", 0.1f);
		}
		Debug.Log("Hang Test " + Time.timeScale.ToString() + " - " + this.gc.serverPlayer.ToString());
		if (this.gc.selectedTimeScale != 0f)
		{
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
		else
		{
			this.gc.mainTimeScale = 1f;
		}
		this.gc.SetTimeScale();
		Time.timeScale = this.gc.mainTimeScale;
		Time.fixedDeltaTime = 0.01666667f;
		Danger[] array = global::UnityEngine.Object.FindObjectsOfType<Danger>();
		if (array.Length != 0)
		{
			Debug.LogError("Extra Dangers: " + array.Length.ToString());
			for (int k = 0; k < array.Length; k++)
			{
				if (array[k].gameObject.activeSelf)
				{
					array[k].DestroyMe(false);
				}
			}
		}
		yield return null;
		yield break;
	}

	public void ClearDoorWindowWalls(string objectType, float xPosition, float yPosition)
	{
		TileInfo tileInfo = this.gc.tileInfo;
		tileInfo.clearingDoorWindowWalls = true;
		if (!this.gc.streamingWorld || !this.gc.serverPlayer)
		{
			tileInfo.DestroyWallTileAtPosition(xPosition, yPosition, false, null);
		}
		tileInfo.clearingDoorWindowWalls = false;
		StreamingTilemaps streamingTilemaps = null;
		StreamingTileArray streamingTileArray = null;
		StreamingTileArray streamingTileArray2 = null;
		TileData tileData;
		TileData tileData2;
		TileData tileData3;
		TileData tileData4;
		TileData tileData5;
		TileData tileData6;
		bool flag;
		bool flag2;
		if (this.gc.streamingWorld)
		{
			int num = (int)((xPosition + 0.32f) / 0.64f);
			int num2 = (int)((yPosition + 0.32f) / 0.64f);
			tileData = tileInfo.GetTileData(new Vector2(xPosition, yPosition));
			tileData2 = tileData;
			tileData3 = tileInfo.GetTileData(new Vector2(xPosition + this.tileSize, yPosition));
			tileData4 = tileInfo.GetTileData(new Vector2(xPosition - this.tileSize, yPosition));
			tileData5 = tileInfo.GetTileData(new Vector2(xPosition, yPosition + this.tileSize));
			tileData6 = tileInfo.GetTileData(new Vector2(xPosition, yPosition - this.tileSize));
			this.gc.tileInfo.GetTileArray(num + 1, num2);
			streamingTileArray = this.gc.tileInfo.curStreamingTileArray;
			this.gc.tileInfo.GetTileArray(num - 1, num2);
			streamingTileArray2 = this.gc.tileInfo.curStreamingTileArray;
			this.gc.tileInfo.GetTileArray(num, num2);
			streamingTilemaps = this.gc.tileInfo.curStreamingTileArray.streamingTileMaps;
			this.gc.tileInfo.tileArray = this.gc.tileInfo.curStreamingTileArray.tileArray;
			this.gc.tileInfo.lastStreamingTileArray = streamingTilemaps.streamingTileArray;
			flag = tileInfo.WallExist(tileData.posX + 1, tileData.posY);
			flag2 = tileInfo.WallExist(tileData.posX - 1, tileData.posY);
		}
		else
		{
			tileData = tileInfo.GetTileData(new Vector2(xPosition, yPosition));
			flag = tileInfo.WallExist(tileData.posX + 1, tileData.posY);
			flag2 = tileInfo.WallExist(tileData.posX - 1, tileData.posY);
			tileData2 = tileInfo.tileArray[tileData.posX, tileData.posY];
			tileData3 = tileInfo.tileArray[tileData.posX + 1, tileData.posY];
			tileData4 = tileInfo.tileArray[tileData.posX - 1, tileData.posY];
			tileData5 = tileInfo.tileArray[tileData.posX, tileData.posY + 1];
			tileData6 = tileInfo.tileArray[tileData.posX, tileData.posY - 1];
		}
		if (tileData3.isNearDoor == 0 || (this.gc.streamingWorld && this.gc.serverPlayer))
		{
			tileData3.isNearDoor = 2;
		}
		else
		{
			tileData3.isNearDoor = 3;
		}
		if (flag && tileData3.wallMaterial != wallMaterialType.Window && tileData3.wallMaterial != wallMaterialType.Door && tileData3.wallMaterial != wallMaterialType.DoorOpen)
		{
			StreamingTileArray streamingTileArray3 = null;
			if (this.gc.streamingWorld)
			{
				streamingTileArray3 = this.gc.tileInfo.curStreamingTileArray;
				this.gc.tileInfo.curStreamingTileArray = streamingTileArray;
			}
			else if (!this.gc.streamingWorld || !this.gc.serverPlayer)
			{
				tileInfo.SetupWallTile(tileData.posX + 1, tileData.posY, false);
			}
			if (this.gc.streamingWorld)
			{
				this.gc.tileInfo.curStreamingTileArray = streamingTileArray3;
				this.gc.tileInfo.lastStreamingTileArray = streamingTileArray3;
			}
		}
		if (tileData4.isNearDoor == 0 || (this.gc.streamingWorld && this.gc.serverPlayer))
		{
			tileData4.isNearDoor = 1;
		}
		else
		{
			tileData4.isNearDoor = 3;
		}
		if (flag2 && tileData4.wallMaterial != wallMaterialType.Window && tileData4.wallMaterial != wallMaterialType.Door && tileData4.wallMaterial != wallMaterialType.DoorOpen)
		{
			StreamingTileArray streamingTileArray4 = null;
			if (this.gc.streamingWorld)
			{
				streamingTileArray4 = this.gc.tileInfo.curStreamingTileArray;
				this.gc.tileInfo.curStreamingTileArray = streamingTileArray2;
			}
			else if (!this.gc.streamingWorld || !this.gc.serverPlayer)
			{
				tileInfo.SetupWallTile(tileData.posX - 1, tileData.posY, false);
			}
			if (this.gc.streamingWorld)
			{
				this.gc.tileInfo.curStreamingTileArray = streamingTileArray4;
				this.gc.tileInfo.lastStreamingTileArray = streamingTileArray4;
			}
		}
		tileData3.isNearDoorGeneral = true;
		tileData4.isNearDoorGeneral = true;
		tileData5.isNearDoorGeneral = true;
		tileData6.isNearDoorGeneral = true;
		if (objectType == "Door")
		{
			tileData2.wallMaterial = wallMaterialType.Door;
		}
		if (objectType == "WindowEW")
		{
			tileData5.isNearWindowS = 1;
			tileInfo.SetupWallTile(tileData.posX, tileData.posY + 1, true);
		}
		if (objectType == "WindowNS" || objectType == "WindowEW")
		{
			tileData2.wallMaterial = wallMaterialType.Window;
		}
		tileInfo.SetupWallTile(tileData.posX, tileData.posY, true);
		if (objectType == "WindowNS")
		{
			if (this.gc.streamingWorld)
			{
				streamingTilemaps.tilemapWalls.SetTile(tileData.posX, tileData.posY, 0, 1 + tileData3.wallMaterialOffset + 6);
			}
			else
			{
				tileInfo.tilemapWalls.SetTile(tileData.posX, tileData.posY, 0, 1 + tileData3.wallMaterialOffset + 6);
			}
		}
		this.gc.tileInfo.curStreamingTileArray = null;
	}

	public void SetupMore2()
	{
		Debug.Log("62% - SETUPMORE2");
		if (!this.gc.serverPlayer)
		{
			bool flag = false;
			if (!this.gc.playerAgent.objectMultAgent.localPlayerAuthority)
			{
				string text = "LocalPlayerAuthority False: ";
				Agent playerAgent = this.gc.playerAgent;
				Debug.LogError(text + ((playerAgent != null) ? playerAgent.ToString() : null));
				this.QuitToMainMenu("Disconnected");
			}
			try
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].objectMultAgent.localPlayerAuthority)
					{
						flag = true;
						string[] array = new string[6];
						array[0] = "LocalAuthority: ";
						int num = 1;
						Agent agent = this.gc.playerAgentList[i];
						array[num] = ((agent != null) ? agent.ToString() : null);
						array[2] = " - ";
						array[3] = this.gc.playerAgentList[i].objectMultAgent.localPlayerAuthority.ToString();
						array[4] = " - ";
						array[5] = this.gc.playerAgentList[i].GetComponent<NetworkIdentity>().isLocalPlayer.ToString();
						Debug.Log(string.Concat(array));
					}
				}
			}
			catch
			{
				Debug.LogError("Error finding localAuthority 0");
			}
			if (!flag)
			{
				Debug.LogError("Error finding localAuthority");
				Debug.Log("Error finding localAuthority");
				this.QuitToMainMenu("Disconnected");
			}
		}
		this.gc.proTip.IncreaseLoadAmount();
		base.StartCoroutine(this.SetupMore2_2());
	}

	private IEnumerator SetupMore2_2()
	{
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		int l;
		if (!this.gc.serverPlayer && !this.gc.streamingWorld)
		{
			this.tileInfo.SetupWallTiles(false, null);
			this.tileInfo.SetupFloorTiles(false, null);
			GameObject[] array = GameObject.FindGameObjectsWithTag("ChunkHelper");
			for (l = 0; l < array.Length; l++)
			{
				global::UnityEngine.Object.Destroy(array[l]);
			}
			if (this.gc.lightingType == "Full")
			{
				this.gc.poolsScene.NLWalls = false;
			}
			else
			{
				this.gc.poolsScene.NLWalls = true;
			}
			for (int i = 0; i < this.gc.tileInfo.tileArray.GetLength(0); i = l + 1)
			{
				for (int j = 0; j < this.gc.tileInfo.tileArray.GetLength(1); j = l + 1)
				{
					TileData tileData = this.gc.tileInfo.tileArray[i, j];
					this.gc.tileInfo.BuildWallObject(tileData, null, false);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					l = j;
				}
				l = i;
			}
		}
		int recycledWallsWanted = 70;
		Vector3 spawnWallPosition = new Vector3(-100f, -100f, 0f);
		Transform wallsPoolTr = this.gc.poolsScene.transform.Find("WallsPool").transform;
		for (int i = 0; i < this.gc.poolsScene.bigNumWalls; i = l + 1)
		{
			int num = this.gc.poolsScene.wallIterator[i];
			int num2 = this.gc.poolsScene.wallCount[i];
			if (num2 > 5)
			{
				int num3 = num2 - num;
				int j = recycledWallsWanted - num3;
				if (j > 0)
				{
					for (int k = 0; k < j; k = l + 1)
					{
						GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.poolsScene.wallPrefabs[i], spawnWallPosition, Quaternion.identity, wallsPoolTr);
						this.gc.poolsScene.wallList[i].Add(gameObject);
						if (!this.gc.consoleVersion && !this.gc.poolsScene.NLWalls)
						{
							this.gc.poolsScene.wallLightObstacleList[i].Add(gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
						}
						this.gc.poolsScene.wallCount[i]++;
						gameObject.SetActive(false);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i + k);
						l = k;
					}
				}
			}
			l = i;
		}
		if (!this.gc.serverPlayer)
		{
			this.setupInitialWalls = true;
		}
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallCmdReadyForObjects();
			this.gc.multFailSafes.StartCoroutine(this.gc.multFailSafes.RetryReadyForObjects(this.gc.playerAgent));
		}
		else
		{
			this.gc.playerAgent.readyForObjects = true;
		}
		this.tilemapFloors2.Build();
		if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
		{
			yield return null;
			chunkStartTime = Time.realtimeSinceStartup;
		}
		if (!this.gc.streamingWorld)
		{
			this.tilemapWalls.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.tilemapWallTops.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.tilemapFloors.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.tilemapFloors3.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.tilemapFloors4.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.tilemapLiquid.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.tilemapShadows.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.tilemapOutsideW.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.tilemapOutsideE.Build();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
		}
		if (this.gc.serverPlayer && !this.gc.streamingWorld)
		{
			this.tileInfo.DeterminePrivateProperty(0);
			this.tileInfo.DeterminePrisons(0);
		}
		if (!this.gc.sessionData.gotData && !this.gc.debugMode && !this.gc.sessionDataBig.startedGame && !this.gc.levelEditing && !this.gc.wasLevelEditing)
		{
			while (this.gc.spawnerMain.creatingPools)
			{
				yield return null;
			}
			this.gc.mainGUI.menuGUI.titleScreen = true;
			this.gc.playerControl.SetInGameControllers();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.gc.mainGUI.ShowMainMenu();
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			this.gc.timer.myTimerOn = false;
			this.gc.timer.timeTakenLevel = 0f;
			this.gc.timer.timeTakenLevelSeconds = 0f;
			this.gc.timer.speedRunDeath = false;
			this.gc.timer.myText.text = "";
			this.gc.mainGUI.menuGUI.OpenReadThis();
			if (!this.gc.coopMode)
			{
				base.StartCoroutine(this.gc.playerControl.analogNEWSUpdate(1));
			}
			this.gc.loadComplete = true;
			this.gc.loadCompleteReally = true;
			this.gc.saveGame.loadingSavedGame = false;
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.sessionDataBig.newCharacter2 == "")
			{
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent2, this.gc.sessionDataBig.newCharacter2);
				this.gc.sessionDataBig.newCharacter2 = "";
				this.gc.sessionDataBig.customData2 = null;
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.sessionDataBig.newCharacter3 == "")
				{
					this.gc.spawnerMain.TransformAgent(this.gc.playerAgent3, this.gc.sessionDataBig.newCharacter3);
					this.gc.sessionDataBig.newCharacter3 = "";
					this.gc.sessionDataBig.customData3 = null;
				}
				if (this.gc.sessionDataBig.newCharacter4 == "")
				{
					this.gc.spawnerMain.TransformAgent(this.gc.playerAgent4, this.gc.sessionDataBig.newCharacter4);
					this.gc.sessionDataBig.newCharacter4 = "";
					this.gc.sessionDataBig.customData4 = null;
				}
			}
		}
		else if (this.gc.sessionDataBig.newCharacter != "" && !this.gc.multiplayerMode)
		{
			this.gc.spawnerMain.TransformAgent(this.gc.playerAgent, this.gc.sessionDataBig.newCharacter);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent2, this.gc.sessionDataBig.newCharacter2);
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent3, this.gc.sessionDataBig.newCharacter3);
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent4, this.gc.sessionDataBig.newCharacter4);
			}
			this.gc.sessionDataBig.newCharacter = "";
			this.gc.sessionDataBig.newCharacter2 = "";
			this.gc.sessionDataBig.newCharacter3 = "";
			this.gc.sessionDataBig.newCharacter4 = "";
			if (!this.gc.customCampaign && !this.gc.levelEditing && !this.gc.wasLevelEditing)
			{
				this.gc.sessionDataBig.customData1 = null;
				this.gc.sessionDataBig.customData2 = null;
				this.gc.sessionDataBig.customData3 = null;
				this.gc.sessionDataBig.customData4 = null;
			}
		}
		if (this.gc.serverPlayer)
		{
			List<Agent> agentListWithBackups = this.gc.agentListWithBackups;
			for (int i = 0; i < agentListWithBackups.Count; i = l + 1)
			{
				Agent agent = agentListWithBackups[i];
				if (agent.isPlayer == 0 && agent.npcFromPreviousLevel == 0)
				{
					agent.relationships.SetupInterests();
					if (agent.tr.Find("InteractionHelper"))
					{
						agent.transform.Find("InteractionHelper").gameObject.SetActive(false);
					}
				}
				else if (agent.isPlayer == 0 && agent.npcFromPreviousLevel > 0)
				{
					agent.tr.position = this.gc.playerAgent.tr.position;
				}
				else if (agent.isPlayer > 0 && this.gc.levelType == "Tutorial")
				{
					if (agent.isPlayer == 1)
					{
						agent.tr.position = new Vector3(56.3f, 31.6f, agent.tr.position.z);
					}
					this.gc.cameraContainer.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
				}
				else if (this.gc.levelType == "HomeBase" || (this.gc.debugMode && this.gc.startInHomeBase))
				{
					if (this.gc.sessionDataBig.justFinishedTutorial)
					{
						if (agent.isPlayer == 1)
						{
							agent.tr.position = new Vector3(58.3f + this.halfTileSize, 32.6f + this.halfTileSize, agent.tr.position.z);
							agent.startingAngle = 180;
							this.gc.cameraContainer.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							agent.agentHitboxScript.canHaveFacialHair = false;
							agent.agentHitboxScript.facialHair.gameObject.SetActive(false);
							agent.agentHitboxScript.facialHairWB.gameObject.SetActive(false);
							agent.agentHitboxScript.facialHairType = "None";
							agent.agentHitboxScript.hairType = this.gc.sessionData.hairType[1];
							agent.agentHitboxScript.hairColorName = this.gc.sessionData.hairColorName[1];
							agent.agentHitboxScript.skinColorName = this.gc.sessionData.skinColorName[1];
							agent.agentHitboxScript.hairColor = this.gc.sessionData.hairColor[1];
							agent.agentHitboxScript.skinColor = this.gc.sessionData.skinColor[1];
							agent.agentHitboxScript.MustRefresh();
							agent.agentHitboxScript.UpdateAnim();
						}
					}
					else
					{
						if (agent.isPlayer == 1)
						{
							agent.tr.position = new Vector3(51.2f + this.halfTileSize, 51.2f + this.halfTileSize, agent.tr.position.z);
						}
						else if (agent.isPlayer == 2)
						{
							agent.tr.position = new Vector3(52.2f + this.halfTileSize, 51.2f + this.halfTileSize, agent.tr.position.z);
						}
						else if (agent.isPlayer == 3)
						{
							agent.tr.position = new Vector3(51.2f + this.halfTileSize, 52.2f + this.halfTileSize, agent.tr.position.z);
						}
						else if (agent.isPlayer == 4)
						{
							agent.tr.position = new Vector3(52.2f + this.halfTileSize, 52.2f + this.halfTileSize, agent.tr.position.z);
						}
						agent.startingAngle = 180;
						this.gc.cameraContainer.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
						if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraContainerS1.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							this.gc.cameraContainerS2.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
						}
						else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraContainerS1.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							this.gc.cameraContainerS2.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							this.gc.cameraContainerS3.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							this.gc.cameraContainerS4.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
						}
					}
				}
				else if (agent.isPlayer > 0 && this.gc.staticChunk == "")
				{
					if (this.gc.debugMode || this.gc.levelEditing || this.gc.wasLevelEditingChunk)
					{
						agent.tr.position = new Vector2(this.levelSizePixels / 2f, this.levelSizePixels / 2f);
						this.gc.cameraContainer.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
						if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraContainerS1.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							this.gc.cameraContainerS2.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
						}
						else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraContainerS1.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							this.gc.cameraContainerS2.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							this.gc.cameraContainerS3.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
							this.gc.cameraContainerS4.transform.position = new Vector3(agent.tr.position.x, agent.tr.position.y, -10f);
						}
						this.gc.worldSpaceGUI.DestroyStartingInfo();
					}
					else if (agent.isPlayer != 0)
					{
						List<ObjectReal> objectRealList = this.gc.objectRealList;
						for (int m = 0; m < objectRealList.Count; m++)
						{
							ObjectReal objectReal = objectRealList[m];
							if (objectReal.objectName == "StartingPoint")
							{
								if (agent.isPlayer == 1)
								{
									agent.tr.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y + 1.28f, agent.tr.position.z);
								}
								else if (agent.isPlayer == 2)
								{
									agent.tr.position = new Vector3(objectReal.tr.position.x + 1.28f, objectReal.tr.position.y + 1.28f, agent.tr.position.z);
								}
								else if (this.gc.fourPlayerMode)
								{
									if (agent.isPlayer == 3)
									{
										agent.tr.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y + 2.56f, agent.tr.position.z);
									}
									else if (agent.isPlayer == 4)
									{
										agent.tr.position = new Vector3(objectReal.tr.position.x + 1.28f, objectReal.tr.position.y + 2.56f, agent.tr.position.z);
									}
								}
								this.gc.cameraContainer.transform.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, -10f);
								if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
								{
									this.gc.cameraContainerS1.transform.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, -10f);
									this.gc.cameraContainerS2.transform.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, -10f);
								}
								else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenMode == "Split")
								{
									this.gc.cameraContainerS1.transform.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, -10f);
									this.gc.cameraContainerS2.transform.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, -10f);
									this.gc.cameraContainerS3.transform.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, -10f);
									this.gc.cameraContainerS4.transform.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, -10f);
								}
								Vector3 vector = new Vector3(this.gc.playerAgent.tr.position.x - 6f, this.gc.playerAgent.tr.position.y + 1f, this.gc.playerAgent.tr.position.z);
								Vector3 vector2 = new Vector3(vector.x + 13.5f, vector.y, this.gc.playerAgent.tr.position.z);
								if (!this.gc.sessionData.gotData || this.gc.demoMode)
								{
									this.gc.worldSpaceGUI.startingInfo.transform.position = vector;
									this.gc.worldSpaceGUI.startingInfo2.transform.position = vector2;
								}
								else
								{
									this.gc.worldSpaceGUI.DestroyStartingInfo();
								}
							}
						}
					}
				}
				else if (agent.isPlayer > 0 && this.gc.staticChunk == "Streaming")
				{
					agent.tr.position = new Vector2(48f, 48f);
				}
				else if (agent.isPlayer > 0 && this.gc.staticChunk != "")
				{
					agent.tr.position = new Vector2(9.6f, 9.6f);
				}
				agent.relationships.SetupRelationshipList();
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				l = i;
			}
			agentListWithBackups = null;
		}
		if (!this.gc.serverPlayer)
		{
			if (!this.gc.sessionData.gotData && this.gc.levelType != "HomeBase")
			{
				Vector3 vector3 = new Vector3(this.gc.playerAgent.tr.position.x - 6f, this.gc.playerAgent.tr.position.y + 1f, this.gc.playerAgent.tr.position.z);
				Vector3 vector4 = new Vector3(vector3.x + 13.5f, vector3.y, this.gc.playerAgent.tr.position.z);
				this.gc.worldSpaceGUI.startingInfo.transform.position = vector3;
				this.gc.worldSpaceGUI.startingInfo2.transform.position = vector4;
			}
			else if (this.gc.levelType != "HomeBase")
			{
				this.gc.worldSpaceGUI.DestroyStartingInfo();
			}
		}
		if (this.gc.levelType == "HomeBase")
		{
			this.HomeBaseAgentSpawns();
		}
		this.gc.playerAgent.agentHitboxScript.SetupFeatures();
		this.gc.playerAgent.agentHitboxScript.MustRefresh();
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.playerAgent2.agentHitboxScript.SetupFeatures();
			this.gc.playerAgent2.agentHitboxScript.MustRefresh();
		}
		if (this.gc.fourPlayerMode)
		{
			this.gc.playerAgent3.agentHitboxScript.SetupFeatures();
			this.gc.playerAgent3.agentHitboxScript.MustRefresh();
			this.gc.playerAgent4.agentHitboxScript.SetupFeatures();
			this.gc.playerAgent4.agentHitboxScript.MustRefresh();
		}
		if (this.gc.serverPlayer)
		{
			for (int n = 0; n < this.gc.objectRealList.Count; n++)
			{
				ObjectReal objectReal2 = this.gc.objectRealList[n];
				if (objectReal2.objectName == "Door" && objectReal2.prisonObject > 0)
				{
					Door door = (Door)objectReal2;
					if (!door.locked)
					{
						door.FreeFromPrison("Door");
					}
				}
			}
			for (int num4 = 0; num4 < this.gc.objectRealList.Count; num4++)
			{
				ObjectReal objectReal3 = this.gc.objectRealList[num4];
				if (objectReal3.important)
				{
					bool flag = false;
					for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
					{
						Agent agent2 = this.gc.agentList[num5];
						if (agent2.ownerID == objectReal3.owner && agent2.startingChunk == objectReal3.startingChunk)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						objectReal3.important = false;
					}
				}
				if (objectReal3.important)
				{
					this.gc.importantObjectList.Add(objectReal3);
					objectReal3.startingChunkReal.importantObjects.Add(objectReal3);
				}
			}
			for (int num6 = 0; num6 < this.gc.agentList.Count; num6++)
			{
				Agent agent3 = this.gc.agentList[num6];
				if (agent3.important && !agent3.ghost)
				{
					this.gc.importantObjectList.Add(agent3);
					agent3.startingChunkReal.importantObjects.Add(agent3);
				}
			}
		}
		base.Invoke("SetupMore3", 0.1f);
		yield break;
	}

	public void SetupMore3()
	{
		base.StartCoroutine(this.SetupMore3Wait());
	}

	private IEnumerator SetupMore3Wait()
	{
		Debug.Log("75% - SETUPMORE3");
		Debug.Log(string.Concat(new string[]
		{
			"1 ",
			this.gc.playerAgent.retrievedAllData.ToString(),
			" - ",
			this.gc.serverPlayer.ToString(),
			" - ",
			this.gc.sessionData.gotData.ToString()
		}));
		this.startedSetupMore3 = true;
		this.gc.proTip.IncreaseLoadAmount();
		bool canGo = false;
		do
		{
			if (this.gc.sessionDataBig.curLevel <= 1 || this.gc.levelType == "Attract" || this.gc.levelType == "Tutorial" || this.gc.sessionDataBig.restoringGame || this.gc.sessionDataBig.comingFromElevator)
			{
				canGo = true;
			}
			else if (this.gc.fourPlayerMode)
			{
				canGo = true;
				if (!this.gc.playerAgent.retrievedAllData && this.gc.sessionData.fourPlayerActive[0])
				{
					canGo = false;
				}
				if (!this.gc.playerAgent2.retrievedAllData && this.gc.sessionData.fourPlayerActive[1])
				{
					canGo = false;
				}
				if (!this.gc.playerAgent3.retrievedAllData && this.gc.sessionData.fourPlayerActive[2])
				{
					canGo = false;
				}
				if (!this.gc.playerAgent4.retrievedAllData && this.gc.sessionData.fourPlayerActive[3])
				{
					canGo = false;
				}
			}
			else if (this.gc.coopMode)
			{
				if (this.gc.playerAgent.retrievedAllData && this.gc.playerAgent2.retrievedAllData)
				{
					canGo = true;
				}
			}
			else if (this.gc.playerAgent.retrievedAllData || (!this.gc.serverPlayer && !this.gc.sessionData.gotData))
			{
				canGo = true;
			}
			yield return null;
		}
		while (!canGo);
		Debug.Log(string.Concat(new string[]
		{
			"SETUPMORE3 2 ",
			this.gc.playerAgent.retrievedAllData.ToString(),
			" - ",
			this.gc.serverPlayer.ToString(),
			" - ",
			this.gc.sessionData.gotData.ToString()
		}));
		this.gc.sessionDataBig.restoringGame = false;
		this.gc.sessionDataBig.restoringClientGame = false;
		if (this.gc.sessionDataBig.comingFromElevator)
		{
			this.gc.sessionDataBig.comingFromElevator = false;
			this.didComeFromElevator = true;
		}
		this.SetupMore3_2();
		yield break;
	}

	public void SetupMore3_2()
	{
		Debug.Log("87% - SETUPMORE3_2");
		this.gc.proTip.IncreaseLoadAmount();
		base.StartCoroutine(this.SetupMore3_3());
	}

	private IEnumerator SetupMore3_3()
	{
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		int randomCount = 0;
		if (this.gc.serverPlayer && !this.memoryTest && this.gc.levelType != "Attract")
		{
			if (this.gc.sessionDataBig.curLevel > 0 && this.gc.staticChunk == "")
			{
				this.levelSizeModifier = (float)this.levelSizeMax / 30f;
			}
			if (this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial" && this.gc.staticChunk == "")
			{
				this.gc.levelFeelingsScript.StartLevelFeelings();
			}
			if (this.gc.sessionDataBig.curLevel > 0 && this.gc.staticChunk == "" && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
			{
				this.hasLakes = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33) && this.gc.levelTheme != 3))
				{
					this.hasLakes = true;
				}
				if (this.gc.customLevel)
				{
					this.hasLakes = this.customLevel.levelFeatures.Contains("Lake");
				}
				if (this.hasLakes)
				{
					Debug.Log("Loading Lakes");
					List<Water> lakeList = new List<Water>();
					string lakeType = "Water";
					if (this.WaterToIce())
					{
						lakeType = "Ice";
					}
					int numObjects = (int)((float)global::UnityEngine.Random.Range(5, 10) * this.levelSizeModifier);
					int bigTries = 0;
					bool findingFactoryLake = false;
					Chunk factoryChunk = null;
					if (lakeType == "Water")
					{
						for (int k = 0; k < this.levelChunks.Count; k++)
						{
							if (this.levelChunks[k].description == "Hideout" || this.levelChunks[k].description == "Factory")
							{
								findingFactoryLake = true;
								factoryChunk = this.levelChunks[k];
							}
						}
					}
					int num3;
					for (int i = 0; i < numObjects; i = num3 + 1)
					{
						Vector2 vector = Vector2.zero;
						int num = 0;
						do
						{
							vector = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							if (findingFactoryLake && (((vector.x <= factoryChunk.chunkEdgeE || vector.x >= factoryChunk.chunkEdgeE + this.chunkSize) && (vector.x >= factoryChunk.chunkEdgeW || vector.x <= factoryChunk.chunkEdgeW - this.chunkSize)) || vector.y <= factoryChunk.chunkEdgeS - this.chunkSize || vector.y >= factoryChunk.chunkEdgeN + this.chunkSize) && (((vector.y <= factoryChunk.chunkEdgeN || vector.y >= factoryChunk.chunkEdgeN + this.chunkSize) && (vector.y >= factoryChunk.chunkEdgeS || vector.y <= factoryChunk.chunkEdgeS - this.chunkSize)) || vector.x <= factoryChunk.chunkEdgeW - this.chunkSize || vector.x >= factoryChunk.chunkEdgeE + this.chunkSize))
							{
								vector = Vector2.zero;
							}
							num++;
							TileData tileData = this.gc.tileInfo.GetTileData(vector);
							if (tileData.chunkID == this.gc.startingPoint.startingChunk)
							{
								vector = Vector2.zero;
							}
							if (this.gc.exitPoint != null && tileData.chunkID == this.gc.exitPoint.startingChunk)
							{
								vector = Vector2.zero;
							}
							for (int l = -4; l < 5; l++)
							{
								for (int m = -4; m < 5; m++)
								{
									if (this.gc.tileInfo.GetTileDataInt(tileData.posX + l, tileData.posY + m).wallMaterial != wallMaterialType.None)
									{
										vector = Vector2.zero;
										break;
									}
								}
							}
						}
						while ((vector == Vector2.zero || Vector2.Distance(vector, this.gc.playerAgent.tr.position) < 8f) && num < 100);
						if (vector != Vector2.zero)
						{
							this.gc.tileInfo.lakeN = 0f;
							this.gc.tileInfo.lakeS = 9999f;
							this.gc.tileInfo.lakeE = 0f;
							this.gc.tileInfo.lakeW = 9999f;
							global::UnityEngine.Random.InitState(this.randomSeedNum + i + randomCount);
							int num2 = global::UnityEngine.Random.Range(7, 12);
							this.gc.tileInfo.CreateLake(vector, 0, num2, lakeType);
							Vector2 vector2 = new Vector2((this.gc.tileInfo.lakeE + this.gc.tileInfo.lakeW) / 2f, (this.gc.tileInfo.lakeN + this.gc.tileInfo.lakeS) / 2f);
							Vector2 vector3 = new Vector2((this.gc.tileInfo.lakeE - this.gc.tileInfo.lakeW) / 0.64f + 0.32f, (this.gc.tileInfo.lakeN - this.gc.tileInfo.lakeS) / 0.64f + 0.32f);
							if (lakeType == "Water")
							{
								Water water = this.gc.spawnerMain.SpawnWater(null, vector2, vector3, base.transform.rotation, true, null);
								water.lakeNTile = this.gc.tileInfo.lakeNTile;
								water.lakeSTile = this.gc.tileInfo.lakeSTile;
								water.lakeETile = this.gc.tileInfo.lakeETile;
								water.lakeWTile = this.gc.tileInfo.lakeWTile;
								lakeList.Add(water);
								if (findingFactoryLake)
								{
									water.factory = factoryChunk;
									if (this.gc.oneTimeVersion)
									{
										water.SpreadPoisonWait("Giant");
									}
									else
									{
										water.SpreadPoisonWait(this.gc.playerAgent.statusEffects.ChooseRandomStatusEffectLake());
									}
								}
							}
							if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
							{
								LightReal lightReal = this.gc.spawnerMain.SpawnLightReal(vector2, null, 2);
								lightReal.name = "LakeLight";
								lightReal.tr.localScale = new Vector3(8f, 8f, 1f);
								lightReal.GetComponent<LightSprite>().Color = new Color32(0, 213, byte.MaxValue, 85);
								lightReal.GetComponent<LightSprite>().Sprite = lightReal.pointLightSpecial;
								this.gc.tileInfo.lakeLightLocations.Add(vector2);
							}
							if (findingFactoryLake)
							{
								findingFactoryLake = false;
							}
						}
						num3 = bigTries;
						bigTries = num3 + 1;
						if (bigTries >= 100)
						{
							break;
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i);
						num3 = i;
					}
					if (lakeType == "Water")
					{
						for (int n = 1; n < this.levelSizeAxis * 16 - 1; n++)
						{
							for (int num4 = 1; num4 < this.levelSizeAxis * 16 - 1; num4++)
							{
								if (this.gc.tileInfo.tileArray[n, num4].water)
								{
									this.gc.tileInfo.SetupFloorTile(n, num4, 4);
								}
							}
						}
					}
					else if (lakeType == "Ice")
					{
						for (int num5 = 1; num5 < this.levelSizeAxis * 16 - 1; num5++)
						{
							for (int num6 = 1; num6 < this.levelSizeAxis * 16 - 1; num6++)
							{
								if (this.gc.tileInfo.tileArray[num5, num6].ice)
								{
									this.gc.tileInfo.SetupFloorTile(num5, num6, 4);
								}
							}
						}
					}
					if (lakeType == "Water")
					{
						int num7 = 0;
						while ((float)num7 < (float)lakeList.Count / 2.5f)
						{
							Water water2 = lakeList[num7];
							List<Vector3> list = new List<Vector3>();
							for (int num8 = 1; num8 < this.levelSizeAxis * 16 - 1; num8++)
							{
								for (int num9 = 1; num9 < this.levelSizeAxis * 16 - 1; num9++)
								{
									if (num8 >= water2.lakeWTile && num8 <= water2.lakeETile && num9 >= water2.lakeSTile && num9 <= water2.lakeNTile)
									{
										int tile = this.tilemapFloors4.GetTile(num8, num9, 0);
										if (tile == 695 || tile == 699 || tile == 701 || tile == 702)
										{
											list.Add(new Vector3((float)num8, (float)num9, 0f));
										}
									}
								}
							}
							Vector3 vector4 = Vector3.zero;
							if (list.Count != 0 && water2.factory == null)
							{
								vector4 = list[global::UnityEngine.Random.Range(0, list.Count)];
							}
							Vector3 zero = Vector3.zero;
							if (vector4 != Vector3.zero)
							{
								int tile2 = this.tilemapFloors4.GetTile((int)vector4.x, (int)vector4.y, 0);
								int num10 = (int)vector4.x;
								int num11 = (int)vector4.y;
								if (tile2 == 688)
								{
									zero = new Vector3((float)num10, (float)(num11 + 1), 0f);
								}
								if (tile2 == 689)
								{
									zero = new Vector3((float)num10, (float)(num11 - 1), 0f);
								}
								if (tile2 == 690)
								{
									zero = new Vector3((float)(num10 + 1), (float)num11, 0f);
								}
								if (tile2 == 691)
								{
									zero = new Vector3((float)(num10 + 1), (float)(num11 - 1), 0f);
								}
								if (tile2 == 692)
								{
									zero = new Vector3((float)num10, (float)(num11 + 1), 0f);
								}
								if (tile2 == 693)
								{
									zero = new Vector3((float)(num10 + 1), (float)num11, 0f);
								}
								if (tile2 == 694)
								{
									zero = new Vector3((float)(num10 + 1), (float)(num11 + 1), 0f);
								}
								if (tile2 == 695)
								{
									zero = new Vector3((float)(num10 + 1), (float)num11, 0f);
								}
								if (tile2 == 696)
								{
									zero = new Vector3((float)(num10 - 1), (float)num11, 0f);
								}
								if (tile2 == 697)
								{
									zero = new Vector3((float)(num10 - 1), (float)(num11 - 1), 0f);
								}
								if (tile2 == 698)
								{
									zero = new Vector3((float)num10, (float)(num11 - 1), 0f);
								}
								if (tile2 == 699)
								{
									zero = new Vector3((float)num10, (float)(num11 - 1), 0f);
								}
								if (tile2 == 700)
								{
									zero = new Vector3((float)(num10 - 1), (float)(num11 - 1), 0f);
								}
								if (tile2 == 701)
								{
									zero = new Vector3((float)(num10 - 1), (float)num11, 0f);
								}
								if (tile2 == 702)
								{
									zero = new Vector3((float)num10, (float)(num11 + 1), 0f);
								}
							}
							if (zero != Vector3.zero)
							{
								zero = new Vector3(zero.x * 0.64f, zero.y * 0.64f, 0f);
								if (!this.gc.tileInfo.IsOverlapping(zero, "ObjectReal"))
								{
									WaterPump waterPump = (WaterPump)this.gc.spawnerMain.spawnObjectReal(zero, null, "WaterPump");
									if (this.gc.tileInfo.tileArray[(int)vector4.x, (int)vector4.y].poisonWaterFake)
									{
										waterPump.RemoveMe();
									}
									else
									{
										waterPump.lake = water2;
										water2.waterPump = waterPump;
										water2.SpreadPoisonStart(null, false);
									}
								}
							}
							num7++;
						}
					}
					for (int num12 = 0; num12 < this.levelSizeAxis * 16; num12++)
					{
						for (int num13 = 0; num13 < this.levelSizeAxis * 16; num13++)
						{
							if (this.gc.tileInfo.tileArray[num12, num13].lake)
							{
								this.gc.tileInfo.lakeTiles.Add(new Vector2((float)num12, (float)num13));
							}
						}
					}
					lakeList = null;
					lakeType = null;
					factoryChunk = null;
				}
				int earlyCops = 0;
				bool flag = false;
				bool hasExtraPowerBoxes = false;
				if ((this.gc.sessionDataBig.curLevel >= 2 || this.gc.levelTheme != 0) && this.gc.levelTheme != 2)
				{
					flag = true;
				}
				if (this.gc.levelTheme == 3 && this.gc.debugMode)
				{
					flag = true;
				}
				if (this.gc.customLevel)
				{
					flag = this.customLevel.levelFeatures.Contains("PowerBox");
				}
				if (this.gc.quests.CanHaveBigQuest(null))
				{
					for (int num14 = 0; num14 < 5; num14++)
					{
						if (this.gc.sessionData.bigQuest[num14] == "RobotPlayer")
						{
							flag = true;
							hasExtraPowerBoxes = true;
						}
					}
					if (!hasExtraPowerBoxes)
					{
						for (int num15 = 0; num15 < this.gc.playerAgentList.Count; num15++)
						{
							if (this.gc.playerAgentList[num15].bigQuest == "RobotPlayer")
							{
								flag = true;
								hasExtraPowerBoxes = true;
							}
						}
					}
				}
				if (flag)
				{
					Debug.Log("Loading Power Boxes");
					int bigTries = this.gc.Choose<int>(0, 1, Array.Empty<int>());
					if (hasExtraPowerBoxes)
					{
						bigTries = this.gc.Choose<int>(2, 3, Array.Empty<int>());
					}
					int num3;
					for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
					{
						Vector2 vector5 = Vector2.zero;
						int num16 = 0;
						do
						{
							vector5 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num17 = 0; num17 < this.gc.objectRealList.Count; num17++)
							{
								if (this.gc.objectRealList[num17].objectName == "PowerBox" && Vector2.Distance(this.gc.objectRealList[num17].tr.position, vector5) < 28f)
								{
									vector5 = Vector2.zero;
								}
							}
							if (vector5 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector5))
								{
									vector5 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector5))
								{
									vector5 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector5))
								{
									vector5 = Vector2.zero;
								}
							}
							num16++;
						}
						while ((vector5 == Vector2.zero || Vector2.Distance(vector5, this.gc.playerAgent.tr.position) < 5f || Vector2.Distance(vector5, this.gc.elevatorDown.tr.position) < 20f) && num16 < 100);
						if (vector5 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector5, null, "PowerBox");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
						num3 = numObjects;
					}
				}
				bool flag2 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag2 = true;
				}
				if (this.gc.customLevel)
				{
					flag2 = this.customLevel.levelFeatures.Contains("SlimeBarrel");
				}
				if (flag2)
				{
					Debug.Log("Loading Slime Barrels");
					int bigTries = global::UnityEngine.Random.Range(2, 6);
					Water myLake = null;
					for (int num18 = 0; num18 < this.gc.watersList.Count; num18++)
					{
						if (this.gc.watersList[num18].factory != null)
						{
							myLake = this.gc.watersList[num18];
						}
					}
					if (myLake != null)
					{
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 vector6 = Vector2.zero;
							int num19 = 0;
							do
							{
								vector6 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
								num19++;
							}
							while ((vector6 == Vector2.zero || Vector2.Distance(vector6, this.gc.playerAgent.tr.position) < 5f || Vector2.Distance(vector6, myLake.tr.position) > 7f) && num19 < 300);
							if (vector6 != Vector2.zero)
							{
								this.gc.spawnerMain.spawnObjectReal(vector6, null, "SlimeBarrel");
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							num3 = numObjects;
						}
					}
					myLake = null;
				}
				bool flag3 = false;
				if (this.gc.levelTheme == 1 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag3 = true;
				}
				if (this.gc.customLevel)
				{
					flag3 = this.customLevel.levelFeatures.Contains("OilSpill");
				}
				if (flag3 && this.gc.serverPlayer)
				{
					Debug.Log("Loading Oil Spills");
					int bigTries = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					int num3;
					for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
					{
						Vector2 vector7 = Vector2.zero;
						vector7 = this.gc.tileInfo.FindRandLocationGeneral();
						this.gc.tileInfo.SpillLiquidLarge(vector7, "Oil", false, 0, false);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
						num3 = numObjects;
					}
				}
				bool flag4 = true;
				if (this.gc.customLevel)
				{
					flag4 = this.customLevel.levelFeatures.Contains("VendingMachine");
				}
				if (flag4)
				{
					Debug.Log("Loading Vending Machines");
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + 12);
					List<string> list2 = new List<string>();
					list2.Add("PawnShopMachine");
					list2.Add("AmmoDispenser");
					list2.Add("CloneMachine");
					list2.Add("CapsuleMachine");
					list2.Add("ATMMachine");
					list2.Add("AugmentationBooth");
					if (!this.gc.arcadeMode)
					{
						list2.Add("LoadoutMachine");
					}
					for (int num20 = 0; num20 < this.gc.objectRealList.Count; num20++)
					{
						string objectName = this.gc.objectRealList[num20].objectName;
						if (objectName == "PawnShopMachine" || objectName == "AmmoDispenser" || objectName == "CloneMachine" || objectName == "CapsuleMachine" || objectName == "LoadoutMachine" || objectName == "ATMMachine" || objectName == "AugmentationBooth")
						{
							list2.Remove(objectName);
						}
					}
					int count = list2.Count;
					List<int> list3 = new List<int>();
					for (int num21 = 0; num21 < count; num21++)
					{
						Vector2 vector8 = Vector2.zero;
						int num22 = 0;
						do
						{
							vector8 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
							if (vector8 != Vector2.zero)
							{
								TileData tileData2 = this.gc.tileInfo.GetTileData(vector8);
								if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x + 0.64f, vector8.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x - 0.64f, vector8.y)).owner == 0)
								{
									vector8 = Vector2.zero;
								}
								if (!this.gc.tileInfo.IsOverlapping(new Vector2(vector8.x, vector8.y + 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector8.x, vector8.y - 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector8.x + 0.64f, vector8.y), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector8.x - 0.64f, vector8.y), "Wall"))
								{
									vector8 = Vector2.zero;
								}
								if (this.gc.tileInfo.IsOverlapping(vector8, "ObjectRealSprite", 0.64f))
								{
									vector8 = Vector2.zero;
								}
								if (list3.Contains(tileData2.chunkID))
								{
									vector8 = Vector2.zero;
								}
								if (this.gc.tileInfo.DestroyIfBetweenWalls(vector8))
								{
									vector8 = Vector2.zero;
								}
							}
							num22++;
						}
						while ((vector8 == Vector2.zero || Vector2.Distance(vector8, this.gc.playerAgent.tr.position) < 2f) && num22 < 100);
						if (vector8 != Vector2.zero)
						{
							global::UnityEngine.Random.InitState(this.randomSeedNum + 1);
							string text = list2[global::UnityEngine.Random.Range(0, list2.Count)];
							ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(vector8, null, text);
							list2.Remove(text);
							bool flag5 = false;
							if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y + 0.64f)).owner != 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y + 0.64f)).wallMaterial != wallMaterialType.None)
							{
								objectReal.direction = "S";
								flag5 = true;
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y - 0.64f)).owner != 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y - 0.64f)).wallMaterial != wallMaterialType.None)
							{
								objectReal.direction = "N";
								flag5 = true;
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x + 0.64f, vector8.y)).owner != 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x + 0.64f, vector8.y)).wallMaterial != wallMaterialType.None)
							{
								objectReal.direction = "W";
								flag5 = true;
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x - 0.64f, vector8.y)).owner != 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x - 0.64f, vector8.y)).wallMaterial != wallMaterialType.None)
							{
								objectReal.direction = "E";
								flag5 = true;
							}
							if (!flag5)
							{
								if (this.gc.tileInfo.IsOverlapping(new Vector2(vector8.x, vector8.y + 0.64f), "Wall"))
								{
									objectReal.direction = "S";
								}
								else if (this.gc.tileInfo.IsOverlapping(new Vector2(vector8.x, vector8.y - 0.64f), "Wall"))
								{
									objectReal.direction = "N";
								}
								else if (this.gc.tileInfo.IsOverlapping(new Vector2(vector8.x + 0.64f, vector8.y), "Wall"))
								{
									objectReal.direction = "W";
								}
								else if (this.gc.tileInfo.IsOverlapping(new Vector2(vector8.x - 0.64f, vector8.y), "Wall"))
								{
									objectReal.direction = "E";
								}
							}
							string text2 = objectReal.direction;
							if (text2 == "S" || !objectReal.fourDirection)
							{
								text2 = "";
							}
							objectReal.ChangeSprite(text + text2);
							objectReal.startingObjectSprite = text + text2;
							objectReal.ShiftTowardWalls(objectReal.direction);
							TileData tileData3 = this.gc.tileInfo.GetTileData(vector8);
							list3.Add(tileData3.chunkID);
							if (num21 < count - 1 && list2.Count != 0)
							{
								string text3 = "";
								Vector2 zero2 = Vector2.zero;
								Vector2 zero3 = Vector2.zero;
								if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y + 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector8.x + 1.28f, vector8.y);
									zero3 = new Vector2(vector8.x - 1.28f, vector8.y);
									text3 = "N";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y - 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector8.x + 1.28f, vector8.y);
									zero3 = new Vector2(vector8.x - 1.28f, vector8.y);
									text3 = "S";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x + 0.64f, vector8.y)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector8.x, vector8.y + 1.28f);
									zero3 = new Vector2(vector8.x, vector8.y - 1.28f);
									text3 = "E";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x - 0.64f, vector8.y)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector8.x, vector8.y + 1.28f);
									zero3 = new Vector2(vector8.x, vector8.y - 1.28f);
									text3 = "W";
								}
								this.gc.tileInfo.GetTileData(zero2);
								bool flag6 = true;
								if ((this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial == wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial == wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial == wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial == wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial != wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "W"))
								{
									flag6 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero2, "Anything"))
								{
									flag6 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite", 0.64f))
								{
									flag6 = false;
								}
								if (flag6 && zero2 != Vector2.zero)
								{
									global::UnityEngine.Random.InitState(this.randomSeedNum + 2);
									text = list2[global::UnityEngine.Random.Range(0, list2.Count)];
									ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(zero2, null, text);
									list2.Remove(text);
									objectReal2.direction = objectReal.direction;
									text2 = objectReal2.direction;
									if (text2 == "S" || !objectReal2.fourDirection)
									{
										text2 = "";
									}
									objectReal2.ChangeSprite(text + text2);
									objectReal2.startingObjectSprite = text + text2;
									objectReal2.ShiftTowardWalls(objectReal2.direction);
									num21++;
								}
								else
								{
									this.gc.tileInfo.GetTileData(zero3);
									flag6 = true;
									if ((this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y + 0.64f)).wallMaterial == wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y)).wallMaterial == wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y - 0.64f)).wallMaterial == wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y)).wallMaterial == wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y)).wallMaterial != wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "W"))
									{
										flag6 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero3, "Anything"))
									{
										flag6 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero3, "ObjectRealSprite", 0.64f))
									{
										flag6 = false;
									}
									if (flag6 && zero3 != Vector2.zero)
									{
										global::UnityEngine.Random.InitState(this.randomSeedNum + 3);
										text = list2[global::UnityEngine.Random.Range(0, list2.Count)];
										ObjectReal objectReal3 = this.gc.spawnerMain.spawnObjectReal(zero3, null, text);
										list2.Remove(text);
										objectReal3.direction = objectReal.direction;
										text2 = objectReal3.direction;
										if (text2 == "S" || !objectReal3.fourDirection)
										{
											text2 = "";
										}
										objectReal3.ChangeSprite(text + text2);
										objectReal3.startingObjectSprite = text + text2;
										objectReal3.ShiftTowardWalls(objectReal3.direction);
										num21++;
									}
								}
							}
						}
					}
				}
				bool flag7 = true;
				if (this.gc.customLevel)
				{
					flag7 = this.customLevel.levelFeatures.Contains("TrashCan");
				}
				if (flag7)
				{
					Debug.Log("Loading Trash Cans");
					int bigTries = (int)((float)global::UnityEngine.Random.Range(6, 12) * this.levelSizeModifier);
					List<int> spawnedInChunks = new List<int>();
					int num3;
					for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
					{
						Vector2 vector9 = Vector2.zero;
						int num23 = 0;
						do
						{
							vector9 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
							if (vector9 != Vector2.zero)
							{
								TileData tileData4 = this.gc.tileInfo.GetTileData(vector9);
								if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector9.x + 0.64f, vector9.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector9.x - 0.64f, vector9.y)).owner == 0)
								{
									vector9 = Vector2.zero;
								}
								if (!this.gc.tileInfo.IsOverlapping(new Vector2(vector9.x, vector9.y + 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector9.x, vector9.y - 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector9.x + 0.64f, vector9.y), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector9.x - 0.64f, vector9.y), "Wall"))
								{
									vector9 = Vector2.zero;
								}
								if (this.gc.tileInfo.IsOverlapping(vector9, "ObjectRealSprite", 0.64f))
								{
									vector9 = Vector2.zero;
								}
								if (spawnedInChunks.Contains(tileData4.chunkID))
								{
									vector9 = Vector2.zero;
								}
								if (this.gc.tileInfo.DestroyIfBetweenWalls(vector9))
								{
									vector9 = Vector2.zero;
								}
							}
							num23++;
						}
						while ((vector9 == Vector2.zero || Vector2.Distance(vector9, this.gc.playerAgent.tr.position) < 5f) && num23 < 100);
						if (vector9 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector9, null, "TrashCan").ShiftTowardWalls();
							TileData tileData5 = this.gc.tileInfo.GetTileData(vector9);
							spawnedInChunks.Add(tileData5.chunkID);
							bool flag8 = true;
							global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects + ++randomCount);
							if (numObjects < bigTries - 1 && this.gc.percentChance(25) && flag8)
							{
								string text4 = "";
								Vector2 zero4 = Vector2.zero;
								Vector2 zero5 = Vector2.zero;
								if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y + 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(vector9.x + 1.28f, vector9.y);
									zero5 = new Vector2(vector9.x - 1.28f, vector9.y);
									text4 = "N";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y - 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(vector9.x + 1.28f, vector9.y);
									zero5 = new Vector2(vector9.x - 1.28f, vector9.y);
									text4 = "S";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x + 0.64f, vector9.y)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(vector9.x, vector9.y + 1.28f);
									zero5 = new Vector2(vector9.x, vector9.y - 1.28f);
									text4 = "E";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x - 0.64f, vector9.y)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(vector9.x, vector9.y + 1.28f);
									zero5 = new Vector2(vector9.x, vector9.y - 1.28f);
									text4 = "W";
								}
								this.gc.tileInfo.GetTileData(zero4);
								bool flag9 = true;
								if ((this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y + 0.64f)).wallMaterial == wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y)).wallMaterial == wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y - 0.64f)).wallMaterial == wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y)).wallMaterial == wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y)).wallMaterial != wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "W"))
								{
									flag9 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero4, "Anything"))
								{
									flag9 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero4, "ObjectRealSprite", 0.64f))
								{
									flag9 = false;
								}
								if (flag9 && zero4 != Vector2.zero)
								{
									this.gc.spawnerMain.spawnObjectReal(zero4, null, "TrashCan").ShiftTowardWalls();
									num3 = numObjects;
									numObjects = num3 + 1;
								}
								else
								{
									this.gc.tileInfo.GetTileData(zero5);
									flag9 = true;
									if ((this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y + 0.64f)).wallMaterial == wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y)).wallMaterial == wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y - 0.64f)).wallMaterial == wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y)).wallMaterial == wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y)).wallMaterial != wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "W"))
									{
										flag9 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero5, "Anything"))
									{
										flag9 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero5, "ObjectRealSprite", 0.64f))
									{
										flag9 = false;
									}
									if (flag9 && zero5 != Vector2.zero)
									{
										this.gc.spawnerMain.spawnObjectReal(zero5, null, "TrashCan").ShiftTowardWalls();
										num3 = numObjects;
										numObjects = num3 + 1;
									}
								}
							}
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
						num3 = numObjects;
					}
					spawnedInChunks = null;
				}
				bool flag10 = false;
				if (this.gc.levelTheme == 2)
				{
					flag10 = true;
				}
				if (this.gc.levelFeeling == "HarmAtIntervals" || this.gc.levelFeeling == "Lockdown" || this.gc.levelFeeling == "WarZone")
				{
					flag10 = false;
				}
				if (this.gc.customLevel)
				{
					flag10 = this.customLevel.levelFeatures.Contains("VendorCart");
				}
				if (flag10)
				{
					Debug.Log("Loading Vendor Carts");
					int bigTries = 2;
					int num3;
					for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
					{
						Vector2 vector10 = Vector2.zero;
						int num24 = 0;
						do
						{
							vector10 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num25 = 0; num25 < this.gc.objectRealList.Count; num25++)
							{
								if (this.gc.objectRealList[num25].objectName == "VendorCart" && Vector2.Distance(this.gc.objectRealList[num25].tr.position, vector10) < 28f)
								{
									vector10 = Vector2.zero;
								}
							}
							if (vector10 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector10))
								{
									vector10 = Vector2.zero;
								}
								if (this.gc.tileInfo.WaterNearby2(vector10))
								{
									vector10 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector10))
								{
									vector10 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector10))
								{
									vector10 = Vector2.zero;
								}
							}
							num24++;
						}
						while ((vector10 == Vector2.zero || Vector2.Distance(vector10, this.gc.playerAgent.tr.position) < 10f) && num24 < 100);
						if (vector10 != Vector2.zero && num24 < 100)
						{
							ObjectReal objectReal4 = this.gc.spawnerMain.spawnObjectReal(vector10, null, "VendorCart");
							Vector2 vector11 = Vector2.zero;
							int num26 = 0;
							do
							{
								vector11 = this.gc.tileInfo.FindLocationNearLocation(vector10, null, 0.64f, 1.28f, true, true);
								num26++;
							}
							while (vector11 == Vector2.zero && num26 < 500);
							if (num26 >= 500 && vector11 == Vector2.zero)
							{
								objectReal4.RemoveMe();
							}
							else if (vector11 != Vector2.zero)
							{
								string text5 = "Shopkeeper";
								if (numObjects == 1)
								{
									text5 = "Bartender";
								}
								Agent agent = this.gc.spawnerMain.SpawnAgent(vector11, null, text5);
								agent.SetDefaultGoal("Guard");
								agent.startingAngle = 270;
								objectReal4.owner = 255;
								agent.ownerID = 255;
							}
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
						num3 = numObjects;
					}
				}
				bool hasPoliceBoxes = false;
				if (this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || this.hasLockdownWalls || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(20)))
				{
					hasPoliceBoxes = true;
				}
				if (this.gc.customLevel)
				{
					hasPoliceBoxes = this.customLevel.levelFeatures.Contains("PoliceBox");
				}
				if (hasPoliceBoxes)
				{
					Debug.Log("Loading Police Boxes");
					if (this.gc.levelTheme == 4)
					{
						int num3;
						for (int bigTries = 0; bigTries < this.gc.tileInfo.lockdownZones.Count; bigTries = num3 + 1)
						{
							Vector2 vector12 = Vector2.zero;
							int num27 = 0;
							do
							{
								vector12 = this.gc.tileInfo.FindRandLocationGeneral(2f);
								for (int num28 = 0; num28 < this.gc.objectRealList.Count; num28++)
								{
									if (this.gc.objectRealList[num28].objectName == "PoliceBox" && Vector2.Distance(this.gc.objectRealList[num28].tr.position, vector12) < 14f)
									{
										vector12 = Vector2.zero;
									}
								}
								if (vector12 != Vector2.zero)
								{
									if (this.gc.tileInfo.WaterNearby(vector12))
									{
										vector12 = Vector2.zero;
									}
									if (this.gc.tileInfo.IceNearby(vector12))
									{
										vector12 = Vector2.zero;
									}
									if (this.gc.tileInfo.BridgeNearby(vector12))
									{
										vector12 = Vector2.zero;
									}
									if (this.gc.tileInfo.GetTileData(vector12).lockdownZone != this.gc.tileInfo.lockdownZones[bigTries])
									{
										vector12 = Vector2.zero;
									}
								}
								num27++;
							}
							while ((vector12 == Vector2.zero || Vector2.Distance(vector12, this.gc.playerAgent.tr.position) < 5f) && num27 < 500);
							if (vector12 != Vector2.zero)
							{
								this.gc.spawnerMain.spawnObjectReal(vector12, null, "PoliceBox");
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
							num3 = bigTries;
						}
					}
					else
					{
						int bigTries = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 vector13 = Vector2.zero;
							int num29 = 0;
							do
							{
								vector13 = this.gc.tileInfo.FindRandLocationGeneral(2f);
								for (int num30 = 0; num30 < this.gc.objectRealList.Count; num30++)
								{
									if (this.gc.objectRealList[num30].objectName == "PoliceBox" && Vector2.Distance(this.gc.objectRealList[num30].tr.position, vector13) < 14f)
									{
										vector13 = Vector2.zero;
									}
								}
								if (vector13 != Vector2.zero)
								{
									if (this.gc.tileInfo.WaterNearby(vector13))
									{
										vector13 = Vector2.zero;
									}
									if (this.gc.tileInfo.IceNearby(vector13))
									{
										vector13 = Vector2.zero;
									}
									if (this.gc.tileInfo.BridgeNearby(vector13))
									{
										vector13 = Vector2.zero;
									}
								}
								num29++;
							}
							while ((vector13 == Vector2.zero || Vector2.Distance(vector13, this.gc.playerAgent.tr.position) < 5f) && num29 < 100);
							if (vector13 != Vector2.zero)
							{
								this.gc.spawnerMain.spawnObjectReal(vector13, null, "PoliceBox");
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							num3 = numObjects;
						}
					}
				}
				bool flag11 = false;
				if (this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || hasPoliceBoxes)
				{
					flag11 = true;
				}
				if (this.gc.customLevel)
				{
					flag11 = this.customLevel.levelFeatures.Contains("AlarmButton");
				}
				if (flag11)
				{
					Debug.Log("Loading Alarm Buttons");
					int bigTries = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					int num3;
					for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
					{
						Vector2 vector14 = Vector2.zero;
						int num31 = 0;
						do
						{
							vector14 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num32 = 0; num32 < this.gc.objectRealList.Count; num32++)
							{
								if (this.gc.objectRealList[num32].objectName == "AlarmButton" && Vector2.Distance(this.gc.objectRealList[num32].tr.position, vector14) < 14f)
								{
									vector14 = Vector2.zero;
								}
							}
							if (vector14 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector14))
								{
									vector14 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector14))
								{
									vector14 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector14))
								{
									vector14 = Vector2.zero;
								}
							}
							num31++;
						}
						while ((vector14 == Vector2.zero || Vector2.Distance(vector14, this.gc.playerAgent.tr.position) < 5f) && num31 < 100);
						if (vector14 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector14, null, "AlarmButton");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
						num3 = numObjects;
					}
				}
				bool hasManholesWarZone = false;
				if (this.gc.levelFeeling == "WarZone")
				{
					hasManholesWarZone = true;
				}
				if (hasManholesWarZone)
				{
					Debug.Log("Loading Manholes (War Zone)");
					int bigTries = (int)((float)global::UnityEngine.Random.Range(4, 8) * this.levelSizeModifier);
					int num3;
					for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
					{
						Vector2 vector15 = Vector2.zero;
						int num33 = 0;
						do
						{
							vector15 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num34 = 0; num34 < this.gc.objectRealList.Count; num34++)
							{
								if (this.gc.objectRealList[num34].objectName == "Manhole" && Vector2.Distance(this.gc.objectRealList[num34].tr.position, vector15) < 14f)
								{
									vector15 = Vector2.zero;
								}
							}
							if (vector15 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector15))
								{
									vector15 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector15))
								{
									vector15 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector15))
								{
									vector15 = Vector2.zero;
								}
							}
							num33++;
						}
						while ((vector15 == Vector2.zero || Vector2.Distance(vector15, this.gc.elevatorDown.tr.position) < 20f || Vector2.Distance(vector15, this.gc.elevatorUp.tr.position) < 20f) && num33 < 100);
						if (vector15 != Vector2.zero && Vector2.Distance(vector15, this.gc.elevatorDown.tr.position) >= 20f && Vector2.Distance(vector15, this.gc.elevatorUp.tr.position) >= 20f)
						{
							this.gc.spawnerMain.spawnObjectReal(vector15, null, "Manhole");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
						num3 = numObjects;
					}
				}
				bool flag12 = false;
				if ((this.gc.levelTheme == 3 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && !hasManholesWarZone)
				{
					flag12 = true;
				}
				if (this.gc.customLevel)
				{
					flag12 = this.customLevel.levelFeatures.Contains("Manhole");
				}
				if (flag12)
				{
					Debug.Log("Loading Manholes");
					int bigTries = (int)((float)global::UnityEngine.Random.Range(8, 12) * this.levelSizeModifier);
					int num3;
					for (int i = 0; i < bigTries; i = num3 + 1)
					{
						Vector2 vector16 = Vector2.zero;
						int num35 = 0;
						do
						{
							vector16 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num36 = 0; num36 < this.gc.objectRealList.Count; num36++)
							{
								if (this.gc.objectRealList[num36].objectName == "Manhole" && Vector2.Distance(this.gc.objectRealList[num36].tr.position, vector16) < 14f)
								{
									vector16 = Vector2.zero;
								}
							}
							if (vector16 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector16))
								{
									vector16 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector16))
								{
									vector16 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector16))
								{
									vector16 = Vector2.zero;
								}
							}
							num35++;
						}
						while ((vector16 == Vector2.zero || Vector2.Distance(vector16, this.gc.playerAgent.tr.position) < 5f) && num35 < 100);
						if (vector16 != Vector2.zero && Vector2.Distance(vector16, this.gc.playerAgent.tr.position) >= 5f)
						{
							this.gc.spawnerMain.spawnObjectReal(vector16, null, "Manhole");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i);
						num3 = i;
					}
					int numObjects = (int)((float)global::UnityEngine.Random.Range(2, 4) * this.levelSizeModifier);
					List<Manhole> manholeList = new List<Manhole>();
					for (int num37 = 0; num37 < this.gc.objectRealList.Count; num37++)
					{
						if (this.gc.objectRealList[num37].objectName == "Manhole")
						{
							manholeList.Add((Manhole)this.gc.objectRealList[num37]);
						}
					}
					if (manholeList.Count > 0)
					{
						for (int i = 0; i < numObjects; i = num3 + 1)
						{
							int num38 = 0;
							Manhole manhole;
							bool flag13;
							do
							{
								global::UnityEngine.Random.InitState(this.randomSeedNum + i + ++randomCount);
								manhole = manholeList[global::UnityEngine.Random.Range(0, manholeList.Count)];
								flag13 = true;
								for (int num39 = 0; num39 < this.gc.agentList.Count; num39++)
								{
									if (this.gc.agentList[num39].oma.hidden && Vector2.Distance(manhole.tr.position, this.gc.agentList[num39].tr.position) < 10f)
									{
										num38++;
										flag13 = false;
									}
								}
								num38++;
							}
							while (num38 < 50 && !flag13);
							if (flag13)
							{
								string text6 = this.gc.Choose<string>("Thief", "Thief", new string[] { "Thief", "Cannibal" });
								if ((!(text6 == "Thief") || !this.gc.challenges.Contains("ThiefNoSteal")) && (!(text6 == "Cannibal") || !this.gc.challenges.Contains("CannibalsDontAttack")))
								{
									Agent agent2 = this.gc.spawnerMain.SpawnAgent(manhole.tr.position, manhole, text6);
									agent2.SetDefaultGoal("Idle");
									agent2.statusEffects.BecomeHidden(manhole);
									agent2.oma.mustBeGuilty = true;
								}
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + i);
							num3 = i;
						}
					}
					manholeList = null;
				}
				bool flag14 = false;
				if (this.gc.levelTheme == 0 || this.gc.levelTheme == 1 || this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag14 = true;
				}
				if (this.gc.customLevel)
				{
					flag14 = this.customLevel.levelFeatures.Contains("FireHydrant");
				}
				if (flag14)
				{
					Debug.Log("Loading Fire Hydrants");
					int numObjects = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					int num3;
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector17 = Vector2.zero;
						int num40 = 0;
						do
						{
							vector17 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num41 = 0; num41 < this.gc.objectRealList.Count; num41++)
							{
								if (this.gc.objectRealList[num41].objectName == "FireHydrant" && Vector2.Distance(this.gc.objectRealList[num41].tr.position, vector17) < 14f)
								{
									vector17 = Vector2.zero;
								}
							}
							if (vector17 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector17))
								{
									vector17 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector17))
								{
									vector17 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector17))
								{
									vector17 = Vector2.zero;
								}
							}
							num40++;
						}
						while ((vector17 == Vector2.zero || Vector2.Distance(vector17, this.gc.playerAgent.tr.position) < 5f) && num40 < 100);
						if (vector17 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector17, null, "FireHydrant");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				bool flag15 = false;
				if (this.gc.levelTheme == 1)
				{
					flag15 = true;
				}
				if (this.gc.customLevel)
				{
					flag15 = this.customLevel.levelFeatures.Contains("ExplodingSlimeBarrel");
				}
				if (flag15 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					Debug.Log("Loading Exploding and Slime Barrels");
					int numObjects = (int)((float)global::UnityEngine.Random.Range(11, 16) * this.levelSizeModifier);
					int num3;
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector18 = Vector2.zero;
						int num42 = 0;
						do
						{
							vector18 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							num42++;
						}
						while ((vector18 == Vector2.zero || Vector2.Distance(vector18, this.gc.playerAgent.tr.position) < 5f) && num42 < 100);
						string text7 = this.gc.Choose<string>("ExplodingBarrel", "SlimeBarrel", Array.Empty<string>());
						if (vector18 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector18, null, text7);
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				bool flag16 = false;
				if (this.gc.levelTheme == 0 || this.gc.levelTheme == 1 || this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag16 = true;
				}
				if (this.gc.customLevel)
				{
					flag16 = this.customLevel.levelFeatures.Contains("FlamingBarrel");
				}
				if (flag16)
				{
					Debug.Log("Loading Flaming Barrels");
					int numObjects = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					int num3;
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector19 = Vector2.zero;
						int num43 = 0;
						do
						{
							vector19 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							if (vector19 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector19))
								{
									vector19 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector19))
								{
									vector19 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector19))
								{
									vector19 = Vector2.zero;
								}
							}
							num43++;
						}
						while ((vector19 == Vector2.zero || Vector2.Distance(vector19, this.gc.playerAgent.tr.position) < 5f) && num43 < 100);
						if (vector19 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector19, null, "FlamingBarrel");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				if (this.hasFlameGrates)
				{
					Debug.Log("Loading Flame Grates");
					int numObjects = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					int num3;
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector20 = Vector2.zero;
						int num44 = 0;
						bool flag17;
						do
						{
							vector20 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							num44++;
							flag17 = false;
							if (vector20 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector3(vector20.x, vector20.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector20.x, vector20.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector20.x, vector20.y - 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector20.x + 0.64f, vector20.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector20.x - 0.64f, vector20.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector20.x + 0.64f, vector20.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector20.x + 0.64f, vector20.y - 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector20.x - 0.64f, vector20.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector20.x - 0.64f, vector20.y - 0.64f, 0f)).spillOil))
							{
								flag17 = true;
							}
							this.gc.tileInfo.GetTileData(vector20);
						}
						while ((vector20 == Vector2.zero || Vector2.Distance(vector20, this.gc.playerAgent.tr.position) < 7f || flag17) && num44 < 100);
						num44 = 0;
						if (vector20 == Vector2.zero)
						{
							global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries + ++randomCount);
							do
							{
								vector20 = this.gc.tileInfo.FindRandLocationGeneral();
								num44++;
							}
							while ((vector20 == Vector2.zero || Vector2.Distance(vector20, this.gc.playerAgent.tr.position) < 5f) && num44 < 50);
						}
						if (vector20 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector20, null, "FlameGrate");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				bool flag18 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag18 = true;
				}
				if (this.gc.customLevel)
				{
					flag18 = this.customLevel.levelFeatures.Contains("Barbecue");
				}
				if (flag18)
				{
					Debug.Log("Loading Barbecues");
					int numObjects = (int)((float)global::UnityEngine.Random.Range(3, 5) * this.levelSizeModifier);
					int num3;
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector21 = Vector2.zero;
						int num45 = 0;
						do
						{
							vector21 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num46 = 0; num46 < this.gc.objectRealList.Count; num46++)
							{
								if (this.gc.objectRealList[num46].objectName == "Barbecue" && Vector2.Distance(this.gc.objectRealList[num46].tr.position, vector21) < 14f)
								{
									vector21 = Vector2.zero;
								}
							}
							num45++;
						}
						while ((vector21 == Vector2.zero || Vector2.Distance(vector21, this.gc.playerAgent.tr.position) < 5f) && num45 < 100);
						if (vector21 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector21, null, "Barbecue");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				if (this.gc.levelTheme != 2 && this.gc.challenges.Contains("MixedUpLevels"))
				{
					this.gc.percentChance(33);
				}
				if (false)
				{
					Debug.Log("Loading Fountains");
					int numObjects = 1;
					int num3;
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector22 = Vector2.zero;
						int num47 = 0;
						do
						{
							vector22 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num48 = 0; num48 < this.gc.objectRealList.Count; num48++)
							{
								if (this.gc.objectRealList[num48].objectName == "Fountain" && Vector2.Distance(this.gc.objectRealList[num48].tr.position, vector22) < 14f)
								{
									vector22 = Vector2.zero;
								}
							}
							num47++;
						}
						while ((vector22 == Vector2.zero || Vector2.Distance(vector22, this.gc.playerAgent.tr.position) < 5f) && num47 < 100);
						if (vector22 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector22, null, "Fountain");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				bool flag19 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag19 = true;
				}
				if (this.gc.customLevel)
				{
					flag19 = this.customLevel.levelFeatures.Contains("Tree");
				}
				if (flag19)
				{
					Debug.Log("Loading Trees");
					int numObjects = (int)((float)global::UnityEngine.Random.Range(30, 40) * this.levelSizeModifier);
					int num3;
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector23 = Vector2.zero;
						int num49 = 0;
						do
						{
							vector23 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							num49++;
						}
						while ((vector23 == Vector2.zero || Vector2.Distance(vector23, this.gc.playerAgent.tr.position) < 5f) && num49 < 100);
						if (vector23 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector2(vector23.x, vector23.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector23.x + 0.64f, vector23.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector23.x + 0.64f, vector23.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector23.x + 0.64f, vector23.y)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector23.x, vector23.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector23.x - 0.64f, vector23.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector23.x - 0.64f, vector23.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector23.x - 0.64f, vector23.y)).lake))
						{
							vector23 = Vector2.zero;
						}
						if (vector23 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector23, null, "Tree");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				bool flag20 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag20 = true;
				}
				if (this.gc.customLevel)
				{
					flag20 = this.customLevel.levelFeatures.Contains("Boulder");
				}
				if (flag20)
				{
					Debug.Log("Loading Boulders");
					int numObjects = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					int num3;
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector24 = Vector2.zero;
						int num50 = 0;
						do
						{
							vector24 = this.gc.tileInfo.FindRandLocationGeneral(1.28f);
							num50++;
						}
						while ((vector24 == Vector2.zero || Vector2.Distance(vector24, this.gc.playerAgent.tr.position) < 5f) && num50 < 100);
						if (vector24 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector2(vector24.x, vector24.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x + 0.64f, vector24.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x + 0.64f, vector24.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x + 0.64f, vector24.y)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x, vector24.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x - 0.64f, vector24.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x - 0.64f, vector24.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x - 0.64f, vector24.y)).lake))
						{
							vector24 = Vector2.zero;
						}
						if (vector24 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector24, null, "Boulder");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
					numObjects = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int bigTries = 0; bigTries < numObjects; bigTries = num3 + 1)
					{
						Vector2 vector25 = Vector2.zero;
						int num51 = 0;
						do
						{
							vector25 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							num51++;
						}
						while ((vector25 == Vector2.zero || Vector2.Distance(vector25, this.gc.playerAgent.tr.position) < 5f) && num51 < 100);
						if (vector25 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector25, null, "BoulderSmall");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				bool flag21 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag21 = true;
				}
				if (this.gc.customLevel)
				{
					flag21 = this.customLevel.levelFeatures.Contains("Bush");
				}
				if (flag21)
				{
					Debug.Log("Loading Bushes");
					global::UnityEngine.Random.InitState(this.randomSeedNum);
					int numObjects = (int)((float)global::UnityEngine.Random.Range(20, 30) * this.levelSizeModifier);
					int num3;
					for (int i = 0; i < numObjects; i = num3 + 1)
					{
						Vector2 vector26 = Vector2.zero;
						int num52 = 0;
						do
						{
							vector26 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							for (int num53 = 0; num53 < this.gc.objectRealList.Count; num53++)
							{
								if (this.gc.objectRealList[num53].objectName == "VendorCart" && Vector2.Distance(this.gc.objectRealList[num53].tr.position, vector26) < 4f)
								{
									vector26 = Vector2.zero;
								}
							}
							num52++;
						}
						while ((vector26 == Vector2.zero || Vector2.Distance(vector26, this.gc.playerAgent.tr.position) < 5f) && num52 < 100);
						num52 = 0;
						if (vector26 == Vector2.zero)
						{
							global::UnityEngine.Random.InitState(this.randomSeedNum + i + ++randomCount);
							do
							{
								vector26 = this.gc.tileInfo.FindRandLocationGeneral();
								num52++;
							}
							while ((vector26 == Vector2.zero || Vector2.Distance(vector26, this.gc.playerAgent.tr.position) < 5f) && num52 < 50);
						}
						if (vector26 != Vector2.zero)
						{
							this.gc.tileInfo.CreateBushCluster(vector26, 0);
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i);
						num3 = i;
					}
					int bigTries = (int)((float)global::UnityEngine.Random.Range(4, 6) * this.levelSizeModifier);
					List<Bush> bushList = new List<Bush>();
					for (int num54 = 0; num54 < this.gc.objectRealList.Count; num54++)
					{
						if (this.gc.objectRealList[num54].objectName == "Bush")
						{
							bushList.Add((Bush)this.gc.objectRealList[num54]);
						}
					}
					for (int i = 0; i < bigTries; i = num3 + 1)
					{
						int num55 = 0;
						global::UnityEngine.Random.InitState(this.randomSeedNum + i + ++randomCount);
						Bush bush;
						bool flag22;
						do
						{
							bush = bushList[global::UnityEngine.Random.Range(0, bushList.Count)];
							flag22 = true;
							for (int num56 = 0; num56 < this.gc.agentList.Count; num56++)
							{
								if (this.gc.agentList[num56].oma.hidden && Vector2.Distance(bush.tr.position, this.gc.agentList[num56].tr.position) < 10f)
								{
									num55++;
									flag22 = false;
								}
							}
							if (Vector2.Distance(bush.tr.position, this.gc.playerAgent.tr.position) < 10f)
							{
								flag22 = false;
							}
							num55++;
						}
						while (num55 < 50 && !flag22);
						if (flag22 && !this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.levelFeeling != "HarmAtIntervals")
						{
							Agent agent3 = this.gc.spawnerMain.SpawnAgent(bush.tr.position, bush, "Cannibal");
							agent3.SetDefaultGoal("Idle");
							agent3.statusEffects.BecomeHidden(null);
							agent3.hiddenInBush = bush;
							bush.TurnOnShake();
							agent3.noEnforcerAlert = true;
							agent3.oma.mustBeGuilty = true;
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i);
						num3 = i;
					}
					bushList = null;
				}
				bool flag23 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag23 = true;
				}
				if (this.gc.customLevel)
				{
					flag23 = this.customLevel.levelFeatures.Contains("Mine");
				}
				if (flag23)
				{
					Debug.Log("Loading Mines");
					if (this.gc.levelTheme == 2)
					{
						int num3;
						for (int bigTries = 0; bigTries < this.levelChunks.Count; bigTries = num3 + 1)
						{
							if (this.levelChunks[bigTries].description == "MilitaryOutpost")
							{
								int numObjects = global::UnityEngine.Random.Range(5, 10);
								for (int i = 0; i < numObjects; i = num3 + 1)
								{
									Vector2 vector27 = Vector2.zero;
									int num57 = 0;
									do
									{
										vector27 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
										num57++;
										if ((((vector27.x <= this.levelChunks[bigTries].chunkEdgeE || vector27.x >= this.levelChunks[bigTries].chunkEdgeE + this.chunkSize) && (vector27.x >= this.levelChunks[bigTries].chunkEdgeW || vector27.x <= this.levelChunks[bigTries].chunkEdgeW - this.chunkSize)) || vector27.y <= this.levelChunks[bigTries].chunkEdgeS - this.chunkSize || vector27.y >= this.levelChunks[bigTries].chunkEdgeN + this.chunkSize) && (((vector27.y <= this.levelChunks[bigTries].chunkEdgeN || vector27.y >= this.levelChunks[bigTries].chunkEdgeN + this.chunkSize) && (vector27.y >= this.levelChunks[bigTries].chunkEdgeS || vector27.y <= this.levelChunks[bigTries].chunkEdgeS - this.chunkSize)) || vector27.x <= this.levelChunks[bigTries].chunkEdgeW - this.chunkSize || vector27.x >= this.levelChunks[bigTries].chunkEdgeE + this.chunkSize))
										{
											vector27 = Vector2.zero;
										}
										for (int num58 = 0; num58 < this.gc.objectRealList.Count; num58++)
										{
											if (this.gc.objectRealList[num58].objectName == "Mine" && Vector2.Distance(this.gc.objectRealList[num58].tr.position, vector27) < 1.92f)
											{
												vector27 = Vector2.zero;
											}
										}
									}
									while ((vector27 == Vector2.zero || Vector2.Distance(vector27, this.gc.playerAgent.tr.position) < 5f) && num57 < 100);
									if (vector27 != Vector2.zero)
									{
										this.gc.spawnerMain.spawnObjectReal(vector27, null, "Mine");
									}
									if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
									{
										yield return null;
										chunkStartTime = Time.realtimeSinceStartup;
									}
									global::UnityEngine.Random.InitState(this.randomSeedNum + i);
									num3 = i;
								}
							}
							num3 = bigTries;
						}
					}
					else
					{
						int bigTries = (int)((float)global::UnityEngine.Random.Range(5, 10) * this.levelSizeModifier);
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 vector28 = Vector2.zero;
							int num59 = 0;
							do
							{
								vector28 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
								for (int num60 = 0; num60 < this.gc.objectRealList.Count; num60++)
								{
									if (this.gc.objectRealList[num60].objectName == "Mine" && Vector2.Distance(this.gc.objectRealList[num60].tr.position, vector28) < 1.92f)
									{
										vector28 = Vector2.zero;
									}
								}
								num59++;
							}
							while ((vector28 == Vector2.zero || Vector2.Distance(vector28, this.gc.playerAgent.tr.position) < 5f) && num59 < 100);
							if (vector28 != Vector2.zero)
							{
								this.gc.spawnerMain.spawnObjectReal(vector28, null, "Mine");
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							num3 = numObjects;
						}
					}
				}
				bool flag24 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag24 = true;
				}
				if (this.gc.customLevel)
				{
					flag24 = this.customLevel.levelFeatures.Contains("BearTrap");
				}
				if (flag24)
				{
					Debug.Log("Loading Bear Traps");
					int bigTries = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					int num3;
					for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
					{
						Vector2 vector29 = Vector2.zero;
						int num61 = 0;
						do
						{
							vector29 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							for (int num62 = 0; num62 < this.gc.itemList.Count; num62++)
							{
								if (this.gc.itemList[num62].objectName == "BearTrapPark" && Vector2.Distance(this.gc.itemList[num62].tr.position, vector29) < 4f)
								{
									vector29 = Vector2.zero;
								}
							}
							num61++;
						}
						while ((vector29 == Vector2.zero || Vector2.Distance(vector29, this.gc.playerAgent.tr.position) < 5f) && num61 < 100);
						if (vector29 != Vector2.zero)
						{
							Item item = this.gc.spawnerMain.SpawnItem(vector29, "BearTrapPark");
							item.interactable = false;
							item.SetCantPickUp(true);
							item.dangerous = true;
							item.danger = this.gc.spawnerMain.SpawnDanger(item, "Major", "Normal");
							item.danger.noFlee = true;
							item.dangerPenaltyAmount = 100000;
							item.danger.avoidInCombat = false;
							this.gc.objectModifyEnvironmentList.Add(item);
							this.gc.tileInfo.GetTileData(vector29).dangerousToWalk = true;
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
						num3 = numObjects;
					}
				}
				bool flag25 = true;
				if (this.gc.customLevel)
				{
					flag25 = this.customLevel.levelFeatures.Contains("Lamp");
				}
				if (flag25)
				{
					Debug.Log("Loading Lamps");
					int bigTries = (int)((float)global::UnityEngine.Random.Range(18, 22) * this.levelSizeModifier);
					List<int> spawnedInChunks = new List<int>();
					int num3;
					for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
					{
						Vector2 vector30 = Vector2.zero;
						int num63 = 0;
						do
						{
							vector30 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							if (vector30 != Vector2.zero)
							{
								TileData tileData6 = this.gc.tileInfo.GetTileData(vector30);
								int num64 = 0;
								for (int num65 = 0; num65 < spawnedInChunks.Count; num65++)
								{
									if (spawnedInChunks[num65] == tileData6.chunkID)
									{
										num64++;
									}
								}
								if (num64 >= 3)
								{
									vector30 = Vector2.zero;
								}
							}
							if (vector30 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector30))
								{
									vector30 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector30))
								{
									vector30 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector30))
								{
									vector30 = Vector2.zero;
								}
							}
							num63++;
						}
						while ((vector30 == Vector2.zero || Vector2.Distance(vector30, this.gc.playerAgent.tr.position) < 5f) && num63 < 100);
						if (vector30 != Vector2.zero)
						{
							this.gc.spawnerMain.spawnObjectReal(vector30, null, "Lamp");
							TileData tileData7 = this.gc.tileInfo.GetTileData(vector30);
							spawnedInChunks.Add(tileData7.chunkID);
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
						num3 = numObjects;
					}
					spawnedInChunks = null;
				}
				if (true)
				{
					Debug.Log("Loading Ambient Objects");
					for (int num66 = 0; num66 < this.levelChunks.Count; num66++)
					{
						Chunk chunk = this.levelChunks[num66];
						string text8 = "";
						string description = chunk.description;
						if (description != null)
						{
							if (!(description == "Graveyard"))
							{
								if (!(description == "Casino"))
								{
									if (!(description == "Bathhouse"))
									{
										if (!(description == "Cave"))
										{
											if (description == "CityPark")
											{
												text8 = "ParkAmbience";
											}
										}
										else
										{
											text8 = "CavernAmbience";
										}
									}
									else
									{
										text8 = "SpaAmbience";
									}
								}
							}
							else
							{
								text8 = "GraveyardAmbience";
							}
						}
						if (text8 != "")
						{
							if (chunk.shape == 6)
							{
								Vector2 vector31 = new Vector2((chunk.chunkLeash1Tr.x + chunk.chunkLeash2Tr.x + chunk.chunkLeash3Tr.x + chunk.chunkLeash4Tr.x) / 4f, (chunk.chunkLeash1Tr.y + chunk.chunkLeash2Tr.y + chunk.chunkLeash3Tr.y + chunk.chunkLeash4Tr.y) / 4f);
								this.gc.spawnerMain.spawnObjectReal(vector31, null, "AmbientObject").GetComponent<AmbientObject>().ambientAudioForObject = text8 + "_Huge";
							}
							else if (chunk.shape == 5)
							{
								this.gc.spawnerMain.spawnObjectReal(chunk.chunkLeash1Tr, null, "AmbientObject").GetComponent<AmbientObject>().ambientAudioForObject = text8 + "_Long";
							}
							else
							{
								this.gc.spawnerMain.spawnObjectReal(chunk.chunkLeash1Tr, null, "AmbientObject").GetComponent<AmbientObject>().ambientAudioForObject = text8;
							}
						}
					}
				}
				this.LevelContainsMayor();
				bool flag26 = false;
				if (this.LevelContainsMayor())
				{
					flag26 = true;
				}
				if (this.gc.customLevel)
				{
					flag26 = this.customLevel.levelFeatures.Contains("Mayor");
				}
				if (flag26)
				{
					Debug.Log("Loading Mayor");
					bool findingFactoryLake = false;
					bool removeAgentsInBuilding = false;
					Agent mayorAgent = null;
					List<string> list4 = new List<string>();
					for (int num67 = 0; num67 < this.levelChunks.Count; num67++)
					{
						if (this.levelChunks[num67].description == "MayorHouse" && !list4.Contains("Sleeping"))
						{
							list4.Add("Sleeping");
						}
						if (this.levelChunks[num67].description == "DanceClub" && !list4.Contains("Dancing"))
						{
							list4.Add("Dancing");
						}
						if (this.levelChunks[num67].description == "Bar" && !list4.Contains("Drinking"))
						{
							list4.Add("Drinking");
						}
						if (this.levelChunks[num67].description == "MusicHall" && !list4.Contains("WatchingShow"))
						{
							list4.Add("WatchingShow");
						}
						if (this.levelChunks[num67].description == "MayorOffice" && !list4.Contains("WalkingInOffice"))
						{
							list4.Add("WalkingInOffice");
						}
						if (this.levelChunks[num67].description == "Bathhouse" && !list4.Contains("Swimming"))
						{
							list4.Add("Swimming");
						}
					}
					list4.Add("Wandering");
					for (int num68 = 0; num68 < list4.Count; num68++)
					{
						Debug.Log("Potential Location: " + list4[num68]);
					}
					string lakeType = list4[global::UnityEngine.Random.Range(0, list4.Count)];
					Debug.Log("CHOSENLOCATION: " + lakeType);
					bool flag27 = false;
					if (lakeType == "Sleeping")
					{
						for (int num69 = 0; num69 < this.gc.objectRealList.Count; num69++)
						{
							ObjectReal objectReal5 = this.gc.objectRealList[num69];
							if (objectReal5.objectName == "Bed" && objectReal5.startingChunkRealDescription == "MayorHouse")
							{
								Vector2 vector32 = objectReal5.tr.position;
								string text9 = "Mayor";
								Agent agent4 = this.gc.spawnerMain.SpawnAgent(vector32, null, text9);
								flag27 = true;
								mayorAgent = agent4;
								agent4.startingChunk = objectReal5.startingChunk;
								agent4.initialStartingChunk = agent4.startingChunk;
								agent4.startingChunkReal = objectReal5.startingChunkReal;
								agent4.startingChunkRealDescription = objectReal5.startingChunkRealDescription;
								agent4.SetDefaultGoal("Sleep");
								agent4.cantBump = true;
								agent4.ownerID = 1;
								findingFactoryLake = true;
								removeAgentsInBuilding = true;
								break;
							}
						}
					}
					else if (lakeType == "Dancing")
					{
						List<EventTriggerFloor> list5 = new List<EventTriggerFloor>();
						for (int num70 = 0; num70 < this.gc.objectRealList.Count; num70++)
						{
							ObjectReal objectReal6 = this.gc.objectRealList[num70];
							if (objectReal6.objectName == "EventTriggerFloor")
							{
								EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal6;
								if (eventTriggerFloor.triggerType == "MayorDancePosition")
								{
									list5.Add(eventTriggerFloor);
									Vector2 vector33 = objectReal6.tr.position;
									string text10 = "Mayor";
									Agent agent5 = this.gc.spawnerMain.SpawnAgent(vector33, null, text10);
									flag27 = true;
									mayorAgent = agent5;
									agent5.startingChunk = objectReal6.startingChunk;
									agent5.initialStartingChunk = agent5.startingChunk;
									agent5.startingChunkReal = objectReal6.startingChunkReal;
									agent5.startingChunkRealDescription = objectReal6.startingChunkRealDescription;
									agent5.SetDefaultGoal("Dance");
									agent5.cantBump = true;
									findingFactoryLake = true;
									break;
								}
							}
						}
						if (list5.Count > 0)
						{
							EventTriggerFloor eventTriggerFloor2 = list5[global::UnityEngine.Random.Range(0, list5.Count)];
						}
					}
					else if (lakeType == "Drinking")
					{
						for (int num71 = 0; num71 < this.gc.objectRealList.Count; num71++)
						{
							ObjectReal objectReal7 = this.gc.objectRealList[num71];
							if (objectReal7.objectName == "BarStool" && objectReal7.startingChunkRealDescription == "Bar")
							{
								Vector2 vector34 = objectReal7.tr.position;
								string text11 = "Mayor";
								Agent agent6 = this.gc.spawnerMain.SpawnAgent(vector34, null, text11);
								flag27 = true;
								mayorAgent = agent6;
								agent6.startingChunk = objectReal7.startingChunk;
								agent6.initialStartingChunk = agent6.startingChunk;
								agent6.startingChunkReal = objectReal7.startingChunkReal;
								agent6.startingChunkRealDescription = objectReal7.startingChunkRealDescription;
								agent6.cantBump = true;
								findingFactoryLake = true;
								break;
							}
						}
					}
					else if (lakeType == "WatchingShow")
					{
						for (int num72 = 0; num72 < this.gc.objectRealList.Count; num72++)
						{
							ObjectReal objectReal8 = this.gc.objectRealList[num72];
							if (objectReal8.objectName == "Chair2" && objectReal8.startingChunkRealDescription == "MusicHall")
							{
								Vector2 vector35 = objectReal8.tr.position;
								string text12 = "Mayor";
								Agent agent7 = this.gc.spawnerMain.SpawnAgent(vector35, null, text12);
								flag27 = true;
								mayorAgent = agent7;
								agent7.startingChunk = objectReal8.startingChunk;
								agent7.initialStartingChunk = agent7.startingChunk;
								agent7.startingChunkReal = objectReal8.startingChunkReal;
								agent7.startingChunkRealDescription = objectReal8.startingChunkRealDescription;
								agent7.SetDefaultGoal("ListenToJokeNPC");
								agent7.cantBump = true;
								findingFactoryLake = true;
								break;
							}
						}
					}
					else if (lakeType == "Swimming")
					{
						List<EventTriggerFloor> list6 = new List<EventTriggerFloor>();
						for (int num73 = 0; num73 < this.gc.objectRealList.Count; num73++)
						{
							ObjectReal objectReal9 = this.gc.objectRealList[num73];
							if (objectReal9.objectName == "EventTriggerFloor")
							{
								EventTriggerFloor eventTriggerFloor3 = (EventTriggerFloor)objectReal9;
								if (eventTriggerFloor3.triggerType == "MayorSwimPosition")
								{
									list6.Add(eventTriggerFloor3);
									Vector2 vector36 = objectReal9.tr.position;
									string text13 = "Mayor";
									Agent agent8 = this.gc.spawnerMain.SpawnAgent(vector36, null, text13);
									flag27 = true;
									mayorAgent = agent8;
									agent8.startingChunk = objectReal9.startingChunk;
									agent8.initialStartingChunk = agent8.startingChunk;
									agent8.startingChunkReal = objectReal9.startingChunkReal;
									agent8.startingChunkRealDescription = objectReal9.startingChunkRealDescription;
									agent8.SetDefaultGoal("Swim");
									agent8.agentHitboxScript.SetupBodyStrings();
									agent8.cantBump = true;
									findingFactoryLake = true;
									break;
								}
							}
						}
						if (list6.Count > 0)
						{
							EventTriggerFloor eventTriggerFloor4 = list6[global::UnityEngine.Random.Range(0, list6.Count)];
						}
					}
					else if (lakeType == "WalkingInOffice")
					{
						List<EventTriggerFloor> list7 = new List<EventTriggerFloor>();
						for (int num74 = 0; num74 < this.gc.objectRealList.Count; num74++)
						{
							ObjectReal objectReal10 = this.gc.objectRealList[num74];
							if (objectReal10.objectName == "EventTriggerFloor")
							{
								EventTriggerFloor eventTriggerFloor5 = (EventTriggerFloor)objectReal10;
								if (eventTriggerFloor5.triggerType == "MayorOfficePosition")
								{
									list7.Add(eventTriggerFloor5);
									Vector2 vector37 = objectReal10.tr.position;
									string text14 = "Mayor";
									Agent agent9 = this.gc.spawnerMain.SpawnAgent(vector37, null, text14);
									flag27 = true;
									mayorAgent = agent9;
									agent9.startingChunk = objectReal10.startingChunk;
									agent9.initialStartingChunk = agent9.startingChunk;
									agent9.startingChunkReal = objectReal10.startingChunkReal;
									agent9.startingChunkRealDescription = objectReal10.startingChunkRealDescription;
									agent9.SetDefaultGoal("CuriousObject");
									agent9.relationships.SetupInterests();
									agent9.cantBump = true;
									agent9.ownerID = 1;
									findingFactoryLake = true;
									break;
								}
							}
						}
					}
					if (lakeType == "Wandering" || !flag27)
					{
						Vector2 myLocation = Vector2.zero;
						int num75 = 0;
						do
						{
							myLocation = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
							num75++;
						}
						while ((myLocation == Vector2.zero || Vector2.Distance(myLocation, this.gc.playerAgent.tr.position) < 10f) && num75 < 300);
						string text15 = "Mayor";
						Agent myAgent = this.gc.spawnerMain.SpawnAgent(myLocation, null, text15);
						mayorAgent = myAgent;
						myAgent.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
						myAgent.SetDefaultGoal("WanderFar");
						myLocation = Vector2.zero;
						num75 = 0;
						do
						{
							myLocation = this.gc.tileInfo.FindLocationNearLocation(myAgent.tr.position, null, 0.32f, 1.28f, true, true);
							num75++;
						}
						while (myLocation == Vector2.zero && num75 < 300);
						if (myLocation != Vector2.zero)
						{
							Agent.gangCount++;
							myAgent.gang = Agent.gangCount;
							myAgent.modLeashes = 0;
							global::UnityEngine.Random.InitState(this.randomSeedNum + ++randomCount);
							int bigTries = global::UnityEngine.Random.Range(4, 6);
							int num3;
							for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
							{
								text15 = "Cop2";
								if (this.replaceCopWithGangbanger)
								{
									text15 = "Gangbanger";
								}
								Agent agent10 = this.gc.spawnerMain.SpawnAgent(myLocation, null, text15);
								agent10.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent10.SetDefaultGoal("WanderFar");
								agent10.gang = Agent.gangCount;
								agent10.modVigilant = 0;
								agent10.guardingMayor = true;
								agent10.modLeashes = 1;
								agent10.specialWalkSpeed = myAgent.speedMax;
								agent10.oma.mustBeGuilty = true;
								for (int num76 = 0; num76 < this.gc.agentList.Count; num76++)
								{
									Agent agent11 = this.gc.agentList[num76];
									if (agent11.gang == myAgent.gang)
									{
										agent10.relationships.SetRelInitial(agent11, "Aligned");
										agent11.relationships.SetRelInitial(agent10, "Aligned");
										if (!agent11.gangMembers.Contains(agent10))
										{
											agent11.gangMembers.Add(agent10);
										}
										if (!agent10.gangMembers.Contains(agent11))
										{
											agent10.gangMembers.Add(agent11);
										}
									}
								}
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
								num3 = numObjects;
							}
						}
						myLocation = default(Vector2);
						myAgent = null;
					}
					if (removeAgentsInBuilding)
					{
						List<Agent> list8 = new List<Agent>();
						for (int num77 = 0; num77 < this.gc.agentList.Count; num77++)
						{
							if (this.gc.agentList[num77].startingChunk == mayorAgent.startingChunk && !this.gc.agentList[num77].isMayor && !list8.Contains(this.gc.agentList[num77]))
							{
								list8.Add(this.gc.agentList[num77]);
							}
						}
						while (list8.Count > 0)
						{
							list8[0].DestroyMe();
							list8.Remove(list8[0]);
						}
					}
					if (findingFactoryLake)
					{
						for (int num78 = 0; num78 < 5; num78++)
						{
							string text16 = "Cop2";
							if (this.replaceCopWithGangbanger)
							{
								text16 = "Gangbanger";
							}
							int num79 = 0;
							Vector2 vector38 = Vector2.zero;
							do
							{
								vector38 = this.gc.tileInfo.FindLocationNearLocation(mayorAgent.tr.position, null, 0.32f, 1.28f, true, false);
								if (!this.gc.tileInfo.IsIndoors(vector38))
								{
									vector38 = Vector2.zero;
								}
								num79++;
							}
							while (vector38 == Vector2.zero && num79 < 300);
							if (vector38 != Vector2.zero)
							{
								Agent agent12 = this.gc.spawnerMain.SpawnAgent(vector38, null, text16);
								agent12.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent12.startingChunk = mayorAgent.startingChunk;
								agent12.initialStartingChunk = agent12.startingChunk;
								agent12.startingChunkReal = mayorAgent.startingChunkReal;
								agent12.startingChunkRealDescription = mayorAgent.startingChunkRealDescription;
								agent12.SetDefaultGoal("CuriousObject");
								agent12.relationships.SetupInterests();
								agent12.guardingMayor = true;
								agent12.modLeashes = 1;
								agent12.oma.mustBeGuilty = true;
								if (lakeType == "WalkingInOffice")
								{
									agent12.ownerID = 1;
									agent12.SetFollowing(mayorAgent);
								}
								else if (lakeType == "Sleeping")
								{
									agent12.ownerID = 1;
									agent12.oma.modProtectsProperty = 2;
								}
								else if (lakeType == "Swimming")
								{
									agent12.SetDefaultGoal("Swim");
									agent12.agentHitboxScript.SetupBodyStrings();
									agent12.SetFollowing(mayorAgent);
								}
								if (num78 < 3)
								{
									agent12.modVigilant = 0;
								}
							}
						}
					}
					for (int num80 = 0; num80 < this.gc.agentList.Count; num80++)
					{
						Agent agent13 = this.gc.agentList[num80];
						if (agent13.startingChunkRealDescription == "MayorHouse" || agent13.startingChunkRealDescription == "MayorOffice")
						{
							agent13.oma.mustBeGuilty = true;
						}
					}
					mayorAgent = null;
					lakeType = null;
				}
				if (this.gc.levelFeeling != "HarmAtIntervals")
				{
					bool flag28 = true;
					if (this.gc.sessionDataBig.curLevel >= 1)
					{
						flag28 = true;
					}
					if (this.gc.customLevel)
					{
						flag28 = this.customLevel.levelFeatures.Contains("Hobo");
					}
					if (flag28 && this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone")
					{
						Debug.Log("Loading Slum Dwellers");
						int bigTries = (int)((float)global::UnityEngine.Random.Range(16, 20) * this.levelSizeModifier);
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 vector39 = Vector2.zero;
							int num81 = 0;
							do
							{
								vector39 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								num81++;
							}
							while ((vector39 == Vector2.zero || Vector2.Distance(vector39, this.gc.playerAgent.tr.position) < 10f) && num81 < 300);
							if (vector39 != Vector2.zero)
							{
								string text17 = "Hobo";
								global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects + ++randomCount);
								if (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))
								{
									text17 = this.gc.Choose<string>("Hobo", "Worker", new string[]
									{
										this.gc.rnd.RandomSelect("ParkAgent", "Agents"),
										"UpperCruster"
									});
									if (this.gc.percentChance(10))
									{
										text17 = "Thief";
									}
									if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
									{
										text17 = "Zombie";
									}
									if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
									{
										text17 = "Cannibal";
									}
									if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
									{
										text17 = "Doctor";
									}
								}
								else
								{
									if (this.gc.levelTheme == 0)
									{
										if (hasPoliceBoxes)
										{
											if (this.gc.percentChance(10))
											{
												text17 = "Firefighter";
											}
											else
											{
												text17 = this.gc.Choose<string>("Hobo", "UpperCruster", Array.Empty<string>());
											}
										}
										if (this.gc.percentChance(10))
										{
											text17 = "Thief";
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text17 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text17 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text17 = "Doctor";
										}
									}
									if (this.gc.levelTheme == 1)
									{
										if (this.gc.percentChance(10))
										{
											text17 = "Firefighter";
										}
										else if (hasPoliceBoxes)
										{
											text17 = this.gc.Choose<string>("Hobo", "Worker", new string[] { "UpperCruster" });
										}
										else
										{
											text17 = this.gc.Choose<string>("Hobo", "Worker", Array.Empty<string>());
										}
										if (this.gc.percentChance(10))
										{
											text17 = "Thief";
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text17 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text17 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text17 = "Doctor";
										}
									}
									else if (this.gc.levelTheme == 2)
									{
										if (hasPoliceBoxes)
										{
											this.gc.Choose<string>(this.gc.rnd.RandomSelect("ParkAgent", "Agents"), "UpperCruster", Array.Empty<string>());
										}
										else
										{
											text17 = this.gc.rnd.RandomSelect("ParkAgent", "Agents");
										}
										if (this.gc.percentChance(10))
										{
											text17 = "Thief";
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text17 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text17 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text17 = "Doctor";
										}
									}
									else if (this.gc.levelTheme == 3)
									{
										if (this.gc.percentChance(8))
										{
											text17 = "Firefighter";
										}
										else
										{
											text17 = this.gc.Choose<string>("Hobo", "UpperCruster", new string[] { "UpperCruster" });
										}
										if (this.gc.percentChance(10))
										{
											text17 = "Thief";
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text17 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text17 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text17 = "Doctor";
										}
										if (this.gc.percentChance(3))
										{
											text17 = "Vampire";
										}
									}
									else if (this.gc.levelTheme == 4)
									{
										if (this.gc.percentChance(8))
										{
											text17 = "Firefighter";
										}
										else
										{
											text17 = this.gc.Choose<string>("UpperCruster", "UpperCruster", Array.Empty<string>());
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text17 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text17 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text17 = "Doctor";
										}
										if (this.gc.percentChance(3))
										{
											text17 = "Vampire";
										}
									}
									else if (this.gc.levelTheme == 5)
									{
										if (this.gc.percentChance(10))
										{
											text17 = "Firefighter";
										}
										else
										{
											text17 = this.gc.Choose<string>("UpperCruster", "UpperCruster", Array.Empty<string>());
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text17 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text17 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text17 = "Doctor";
										}
									}
								}
								Agent agent14 = this.gc.spawnerMain.SpawnAgent(vector39, null, text17);
								agent14.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								if (text17 == "UpperCruster")
								{
									if (this.gc.percentChance(20))
									{
										vector39 = Vector2.zero;
										num81 = 0;
										global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects + ++randomCount);
										do
										{
											vector39 = this.gc.tileInfo.FindLocationNearLocation(agent14.tr.position, null, 0.32f, 1.28f, true, true);
											num81++;
										}
										while (vector39 == Vector2.zero && num81 < 300);
										if (vector39 != Vector2.zero && num81 < 300)
										{
											text17 = "Slave";
											Agent agent15 = this.gc.spawnerMain.SpawnAgent(vector39, null, text17);
											agent15.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
											agent15.relationships.SetRelInitial(agent14, "Submissive");
											agent14.relationships.SetRelInitial(agent15, "Aligned");
											agent15.slaveOwners.Add(agent14);
											agent14.slavesOwned.Add(agent15);
											Agent.gangCount++;
											agent14.gang = Agent.gangCount;
											agent15.gang = Agent.gangCount;
											agent15.modLeashes = 0;
											agent14.gangMembers.Add(agent15);
											agent15.gangMembers.Add(agent14);
											agent15.SetDefaultGoal("WanderFar");
										}
									}
								}
								else if (text17 == "Thief" && this.gc.percentChance(50))
								{
									agent14.losCheckAtIntervals = true;
								}
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							num3 = numObjects;
						}
					}
					bool flag29 = false;
					if ((this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && this.gc.percentChance(33))
					{
						flag29 = true;
					}
					if (this.gc.customLevel)
					{
						flag29 = this.customLevel.levelFeatures.Contains("Musician");
					}
					if (flag29 && this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone")
					{
						Debug.Log("Loading Musician");
						int bigTries = 1;
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 myLocation = Vector2.zero;
							int num82 = 0;
							do
							{
								myLocation = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								num82++;
							}
							while ((myLocation == Vector2.zero || Vector2.Distance(myLocation, this.gc.playerAgent.tr.position) < 10f) && num82 < 300);
							if (myLocation != Vector2.zero && num82 < 300)
							{
								string text18 = "Musician";
								Agent mayorAgent = this.gc.spawnerMain.SpawnAgent(myLocation, null, text18);
								mayorAgent.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								mayorAgent.SetDefaultGoal("WanderFar");
								myLocation = Vector2.zero;
								mayorAgent.mustSpillMoney = true;
								num82 = 0;
								global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects + ++randomCount);
								do
								{
									myLocation = this.gc.tileInfo.FindLocationNearLocation(mayorAgent.tr.position, null, 0.32f, 1.28f, true, true);
									num82++;
								}
								while (myLocation == Vector2.zero && num82 < 300);
								if (myLocation != Vector2.zero)
								{
									Agent.gangCount++;
									mayorAgent.gang = Agent.gangCount;
									mayorAgent.modLeashes = 0;
									global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects + ++randomCount);
									int i = global::UnityEngine.Random.Range(2, 4);
									for (int j = 0; j < i; j = num3 + 1)
									{
										if ((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 9) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 6))
										{
											text18 = "Guard2";
										}
										else
										{
											text18 = "Guard";
										}
										Agent agent16 = this.gc.spawnerMain.SpawnAgent(myLocation, null, text18);
										agent16.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
										agent16.SetDefaultGoal("WanderFar");
										agent16.gang = Agent.gangCount;
										agent16.modLeashes = 0;
										agent16.modVigilant = 0;
										for (int num83 = 0; num83 < this.gc.agentList.Count; num83++)
										{
											Agent agent17 = this.gc.agentList[num83];
											if (agent17.gang == mayorAgent.gang)
											{
												agent16.relationships.SetRelInitial(agent17, "Aligned");
												agent17.relationships.SetRelInitial(agent16, "Aligned");
												if (!agent17.gangMembers.Contains(agent16))
												{
													agent17.gangMembers.Add(agent16);
												}
												if (!agent16.gangMembers.Contains(agent17))
												{
													agent16.gangMembers.Add(agent17);
												}
											}
										}
										if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
										{
											yield return null;
											chunkStartTime = Time.realtimeSinceStartup;
										}
										global::UnityEngine.Random.InitState(this.randomSeedNum + j);
										num3 = j;
									}
								}
								mayorAgent = null;
							}
							myLocation = default(Vector2);
							num3 = numObjects;
						}
					}
					bool flag30 = false;
					if ((this.gc.sessionDataBig.curLevel >= 2 || this.gc.levelTheme != 0) && this.gc.levelTheme != 2 && !this.gc.challenges.Contains("NoCops"))
					{
						flag30 = true;
					}
					if ((this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || this.gc.levelTheme == 5) && !this.gc.challenges.Contains("NoCops") && this.gc.debugMode)
					{
						flag30 = true;
					}
					if (this.gc.customLevel)
					{
						flag30 = this.customLevel.levelFeatures.Contains("Cop");
					}
					if (flag30)
					{
						Debug.Log("Loading Cops");
						int bigTries = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						bigTries -= earlyCops;
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 vector40 = Vector2.zero;
							int num84 = 0;
							do
							{
								vector40 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								num84++;
							}
							while ((vector40 == Vector2.zero || Vector2.Distance(vector40, this.gc.playerAgent.tr.position) < 20f) && num84 < 300);
							if (vector40 != Vector2.zero && num84 < 300)
							{
								string text19 = "Cop";
								if (this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || this.gc.challenges.Contains("SupercopsReplaceCops"))
								{
									text19 = "Cop2";
								}
								if (this.replaceCopWithGangbanger)
								{
									text19 = "Gangbanger";
								}
								Agent agent18 = this.gc.spawnerMain.SpawnAgent(vector40, null, text19);
								agent18.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								if ((text19 == "Cop" || text19 == "Cop2") && this.gc.levelFeeling == "Lockdown")
								{
									agent18.oma.modProtectsProperty = 1;
								}
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							}
							num3 = numObjects;
						}
					}
					bool flag31 = false;
					if (this.gc.sessionData.nextLevelExtraCops)
					{
						flag31 = true;
						this.gc.sessionData.nextLevelExtraCops = false;
					}
					if (flag31)
					{
						Debug.Log("Loading Extra Cops");
						int bigTries = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						bigTries -= earlyCops;
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 vector41 = Vector2.zero;
							int num85 = 0;
							do
							{
								vector41 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								num85++;
							}
							while ((vector41 == Vector2.zero || Vector2.Distance(vector41, this.gc.playerAgent.tr.position) < 20f) && num85 < 300);
							if (vector41 != Vector2.zero && num85 < 300)
							{
								string text20 = "Cop2";
								Agent agent19 = this.gc.spawnerMain.SpawnAgent(vector41, null, text20);
								agent19.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								if (this.gc.levelFeeling == "Lockdown")
								{
									agent19.oma.modProtectsProperty = 1;
								}
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							}
							num3 = numObjects;
						}
					}
					for (int num86 = 0; num86 < this.gc.objectRealList.Count; num86++)
					{
						ObjectReal objectReal11 = this.gc.objectRealList[num86];
						if (objectReal11.objectName == "PowerBox")
						{
							if (hasExtraPowerBoxes)
							{
								this.SpawnCopNearLocation(objectReal11.tr.position, 1.28f, 2.56f, this.gc.Choose<int>(2, 3, Array.Empty<int>()));
							}
							else
							{
								this.SpawnCopNearLocation(objectReal11.tr.position, 1.28f, 2.56f);
							}
						}
						else if (objectReal11.objectName == "ATMMachine")
						{
							this.SpawnCopNearLocation(objectReal11.tr.position, 0.64f, 2.56f);
						}
					}
					bool flag32 = false;
					if (this.gc.levelTheme == 4 && !this.gc.challenges.Contains("NoCops"))
					{
						flag32 = true;
					}
					if (this.gc.customLevel)
					{
						flag32 = this.customLevel.levelFeatures.Contains("CopBot");
					}
					if (flag32)
					{
						Debug.Log("Loading CopBots");
						int bigTries = (int)((float)global::UnityEngine.Random.Range(4, 6) * this.levelSizeModifier);
						string lakeType = "Normal";
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 vector42 = Vector2.zero;
							int num87 = 0;
							do
							{
								vector42 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								for (int num88 = 0; num88 < this.gc.agentList.Count; num88++)
								{
									if (this.gc.agentList[num88].agentName == "CopBot" && Vector2.Distance(this.gc.agentList[num88].tr.position, vector42) < 14f)
									{
										vector42 = Vector2.zero;
									}
								}
								num87++;
							}
							while ((vector42 == Vector2.zero || Vector2.Distance(vector42, this.gc.playerAgent.tr.position) < 20f) && num87 < 500);
							if (vector42 != Vector2.zero && num87 < 500)
							{
								string text21 = "CopBot";
								Agent agent20 = this.gc.spawnerMain.SpawnAgent(vector42, null, text21);
								agent20.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent20.oma.securityType = agent20.oma.convertSecurityTypeToInt(lakeType);
								if (lakeType == "Normal")
								{
									lakeType = "ID";
								}
								else if (lakeType == "ID")
								{
									lakeType = "Weapons";
								}
								else if (lakeType == "Weapons")
								{
									lakeType = "Normal";
								}
								if (this.gc.levelFeeling == "Lockdown")
								{
									agent20.oma.modProtectsProperty = 1;
								}
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							}
							num3 = numObjects;
						}
						lakeType = null;
					}
					bool flag33 = false;
					if (this.gc.challenges.Contains("ZombieMutator"))
					{
						flag33 = true;
					}
					if (this.gc.customLevel)
					{
						flag33 = this.customLevel.levelFeatures.Contains("Zombie");
					}
					if (flag33)
					{
						Debug.Log("Loading Zombies");
						int bigTries = (int)((float)global::UnityEngine.Random.Range(25, 36) * this.levelSizeModifier);
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Vector2 vector43 = Vector2.zero;
							int num89 = 0;
							do
							{
								vector43 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								num89++;
							}
							while ((vector43 == Vector2.zero || Vector2.Distance(vector43, this.gc.playerAgent.tr.position) < 20f) && num89 < 200);
							if (vector43 != Vector2.zero && num89 < 200)
							{
								string text22 = "Zombie";
								Agent agent21 = this.gc.spawnerMain.SpawnAgent(vector43, null, text22);
								agent21.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent21.lowerItemChance = true;
								global::UnityEngine.Object.Destroy(agent21.nonQuestObjectMarker);
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							}
							num3 = numObjects;
						}
					}
					bool flag34 = false;
					bool removeAgentsInBuilding = false;
					bool findingFactoryLake = false;
					if ((this.gc.sessionDataBig.curLevel >= 2 && (this.gc.levelTheme == 0 || this.gc.levelTheme == 1 || this.gc.levelTheme == 2 || this.gc.levelTheme == 3)) || (this.gc.sessionDataBig.curLevel >= 2 && this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
					{
						flag34 = true;
					}
					if (this.gc.levelTheme == 2 || this.gc.levelTheme == 4)
					{
						for (int num90 = 0; num90 < this.gc.playerAgentList.Count; num90++)
						{
							if (this.gc.playerAgentList[num90].bigQuest == "Gangbanger")
							{
								findingFactoryLake = true;
							}
							else if (this.gc.playerAgentList[num90].bigQuest == "GangbangerB")
							{
								removeAgentsInBuilding = true;
							}
						}
						if (removeAgentsInBuilding || findingFactoryLake)
						{
							flag34 = true;
						}
					}
					if (this.gc.customLevel)
					{
						flag34 = this.customLevel.levelFeatures.Contains("Gangbanger");
					}
					if (flag34 && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone" && this.gc.levelFeeling != "Riot")
					{
						Debug.Log("Loading Roving Gangs");
						int bigTries = this.gc.Choose<int>(0, 0, new int[] { 0, 0, 1, 1, 2 });
						bool placedGangbangers = false;
						bool placedGangbangersB = false;
						if (removeAgentsInBuilding && findingFactoryLake)
						{
							bigTries = 2;
						}
						else if ((removeAgentsInBuilding || findingFactoryLake) && (bigTries == 0 || bigTries == 1))
						{
							bigTries = this.gc.Choose<int>(1, 2, Array.Empty<int>());
						}
						else if (this.gc.levelTheme == 2)
						{
							bigTries = this.gc.Choose<int>(1, 1, new int[] { 1, 1, 1, 2 });
						}
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							string text23 = this.gc.Choose<string>("Gangbanger", "GangbangerB", Array.Empty<string>());
							if (removeAgentsInBuilding && numObjects == 0 && !placedGangbangers)
							{
								text23 = "Gangbanger";
								placedGangbangers = true;
							}
							else if (findingFactoryLake && numObjects == 0 && !placedGangbangersB)
							{
								text23 = "GangbangerB";
								placedGangbangersB = true;
							}
							else if ((placedGangbangers || placedGangbangersB) && numObjects == 1)
							{
								if (placedGangbangers)
								{
									text23 = "GangbangerB";
								}
								else
								{
									text23 = "Gangbanger";
								}
							}
							Agent.gangCount++;
							int num91 = global::UnityEngine.Random.Range(3, 5);
							if (this.gc.levelTheme == 2)
							{
								num91 = global::UnityEngine.Random.Range(2, 4);
							}
							Vector2 vector44 = Vector2.zero;
							for (int num92 = 0; num92 < num91; num92++)
							{
								Vector2 vector45 = Vector2.zero;
								int num93 = 0;
								if (num92 == 0)
								{
									do
									{
										vector45 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
										num93++;
									}
									while ((vector45 == Vector2.zero || Vector2.Distance(vector45, this.gc.playerAgent.tr.position) < 20f) && num93 < 300);
									vector44 = vector45;
								}
								else
								{
									vector45 = this.gc.tileInfo.FindLocationNearLocation(vector44, null, 0.32f, 1.28f, true, true);
								}
								if (vector45 != Vector2.zero && num93 < 300)
								{
									Agent agent22 = this.gc.spawnerMain.SpawnAgent(vector45, null, text23);
									agent22.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
									agent22.gang = Agent.gangCount;
									agent22.modLeashes = 0;
									for (int num94 = 0; num94 < this.gc.agentList.Count; num94++)
									{
										if (this.gc.agentList[num94].gang == agent22.gang)
										{
											this.gc.agentList[num94].gangMembers.Add(agent22);
											if (!agent22.gangMembers.Contains(this.gc.agentList[num94]))
											{
												agent22.gangMembers.Add(this.gc.agentList[num94]);
											}
										}
									}
								}
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							num3 = numObjects;
						}
					}
					bool flag35 = false;
					if (this.gc.levelTheme == 3 || (this.gc.sessionDataBig.curLevel >= 2 && this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
					{
						flag35 = true;
					}
					if (this.gc.customLevel)
					{
						flag35 = this.customLevel.levelFeatures.Contains("Mafia");
					}
					if (flag35 && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone")
					{
						Debug.Log("Loading Mafia");
						int bigTries = global::UnityEngine.Random.Range(3, 5);
						int num3;
						for (int numObjects = 0; numObjects < bigTries; numObjects = num3 + 1)
						{
							Agent.gangCount++;
							int num95 = global::UnityEngine.Random.Range(3, 5);
							Vector2 vector46 = Vector2.zero;
							for (int num96 = 0; num96 < num95; num96++)
							{
								Vector2 vector47 = Vector2.zero;
								int num97 = 0;
								if (num96 == 0)
								{
									do
									{
										vector47 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
										num97++;
									}
									while ((vector47 == Vector2.zero || Vector2.Distance(vector47, this.gc.playerAgent.tr.position) < 20f) && num97 < 300);
									vector46 = vector47;
								}
								else
								{
									vector47 = this.gc.tileInfo.FindLocationNearLocation(vector46, null, 0.32f, 1.28f, true, true);
								}
								if (vector47 != Vector2.zero && num97 < 300)
								{
									Agent agent23 = this.gc.spawnerMain.SpawnAgent(vector47, null, "Mafia");
									agent23.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
									agent23.gang = Agent.gangCount;
									agent23.modLeashes = 0;
									if (num96 == 0 && numObjects == 0)
									{
										agent23.gangLeader = true;
									}
									for (int num98 = 0; num98 < this.gc.agentList.Count; num98++)
									{
										if (this.gc.agentList[num98].gang == agent23.gang)
										{
											this.gc.agentList[num98].gangMembers.Add(agent23);
											if (!agent23.gangMembers.Contains(this.gc.agentList[num98]))
											{
												agent23.gangMembers.Add(this.gc.agentList[num98]);
											}
										}
									}
								}
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + numObjects);
							num3 = numObjects;
						}
					}
				}
				for (int num99 = 0; num99 < this.gc.agentList.Count; num99++)
				{
					if (this.gc.agentList[num99].isPlayer > 0 && (this.gc.agentList[num99].statusEffects.hasStatusEffect("InDebt3") || (this.gc.agentList[num99].isPlayer == 1 && this.gc.challenges.Contains("AssassinsEveryLevel"))))
					{
						this.SpawnAssassins(this.gc.agentList[num99], this.gc.agentList[num99].CalculateDebt(), false);
					}
				}
			}
			if (!this.loadedObjectAgents)
			{
				Debug.Log("Loading Object Agents");
				List<Agent> objectAgents = new List<Agent>();
				int num3;
				for (int earlyCops = 0; earlyCops < 50; earlyCops = num3 + 1)
				{
					Agent agent24 = this.gc.spawnerMain.SpawnAgent(Vector3.zero, null, "ObjectAgent");
					objectAgents.Add(agent24);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					global::UnityEngine.Random.InitState(this.randomSeedNum + earlyCops);
					num3 = earlyCops;
				}
				yield return null;
				for (int earlyCops = 0; earlyCops < objectAgents.Count; earlyCops = num3 + 1)
				{
					objectAgents[earlyCops].DestroyMe();
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					global::UnityEngine.Random.InitState(this.randomSeedNum + earlyCops);
					num3 = earlyCops;
				}
				this.loadedObjectAgents = true;
				objectAgents = null;
			}
			if (!this.gc.multiplayerMode)
			{
				List<Agent> objectAgents = new List<Agent>();
				int num100 = 10;
				if (this.gc.levelFeeling == "WarZone")
				{
					num100 = 40;
				}
				int num101 = this.gc.poolsScene.agentCount - this.gc.poolsScene.agentIterator;
				int earlyCops = num100 - num101;
				if (earlyCops > 0)
				{
					Debug.Log("Loading Recycled Agents: " + earlyCops.ToString());
					int num3;
					for (int bigTries = 0; bigTries < earlyCops; bigTries = num3 + 1)
					{
						Agent agent25 = this.gc.spawnerMain.SpawnAgent(Vector3.zero, null, "Hobo");
						objectAgents.Add(agent25);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
					yield return null;
					for (int bigTries = 0; bigTries < objectAgents.Count; bigTries = num3 + 1)
					{
						objectAgents[bigTries].DestroyMe();
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + bigTries);
						num3 = bigTries;
					}
				}
				objectAgents = null;
			}
		}
		else if (!this.memoryTest && !this.gc.streamingWorld)
		{
			this.gc.levelFeeling = this.gc.playerAgent.oma.convertIntToLevelFeeling(this.gc.playerAgent.oma.levelFeeling);
			int num3;
			for (int earlyCops = 0; earlyCops < this.gc.tileInfo.simpleObjects.Count; earlyCops = num3 + 1)
			{
				this.gc.spawnerMain.spawnObjectReal(this.gc.tileInfo.simpleObjectPositions[earlyCops], null, this.gc.tileInfo.simpleObjects[earlyCops]);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + earlyCops);
				num3 = earlyCops;
			}
		}
		if (!this.loadedPoolAgents && this.gc.streamingWorld && this.gc.streamingWorldController.usePools)
		{
			Debug.Log("Loading Pool Agents");
			this.spawningAgentPool = true;
			List<Agent> objectAgents = new List<Agent>();
			int num3;
			for (int earlyCops = 0; earlyCops < 149; earlyCops = num3 + 1)
			{
				Agent agent26 = this.gc.spawnerMain.SpawnAgent(Vector3.zero, null, "");
				if (!this.gc.serverPlayer)
				{
					agent26.tr.SetParent(this.gc.agentsNest.transform);
				}
				objectAgents.Add(agent26);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + earlyCops);
				num3 = earlyCops;
			}
			yield return null;
			for (int earlyCops = 0; earlyCops < objectAgents.Count; earlyCops = num3 + 1)
			{
				objectAgents[earlyCops].DestroyMe();
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + earlyCops);
				num3 = earlyCops;
			}
			this.loadedPoolAgents = true;
			this.spawningAgentPool = false;
			objectAgents = null;
		}
		if (this.gc.streamingWorld)
		{
			while (this.gc.streamingWorldController.settingUpPools)
			{
				yield return null;
			}
		}
		for (int num102 = 0; num102 < this.levelChunks.Count; num102++)
		{
			this.levelChunks[num102].chunkPos = this.levelChunks[num102].transform.position;
		}
		if (!this.gc.serverPlayer)
		{
			this.tileInfo.SetupFloorTiles(false, null);
		}
		this.gc.tileInfo.SetupOrganicTiles(false);
		this.gc.tileInfo.SetupOrganicTiles2(false);
		this.tilemapFloors4.Build();
		this.minimap.UpdateMiniMap();
		base.Invoke("SetupMore4", 0.1f);
		yield break;
	}

	public void SetupMore4()
	{
		Debug.Log("100% - SETUPMORE4");
		this.gc.proTip.IncreaseLoadAmount();
		this.startedSetupMore4 = true;
		base.StartCoroutine(this.SetupMore4_2());
	}

	private IEnumerator SetupMore4_2()
	{
		yield return null;
		yield return null;
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		this.gc.SetDailyRunText();
		int num;
		if (this.gc.staticChunk != "")
		{
			TileData[,] tileArray = this.tileInfo.tileArray;
			int upperBound = tileArray.GetUpperBound(0);
			num = tileArray.GetUpperBound(1);
			for (int j = tileArray.GetLowerBound(0); j <= upperBound; j++)
			{
				for (int k = tileArray.GetLowerBound(1); k <= num; k++)
				{
					tileArray[j, k].chunkID = 1;
				}
			}
		}
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int i = 0; i < objectRealList.Count; i = num + 1)
		{
			ObjectReal objectReal = objectRealList[i];
			if (objectReal.objectInvDatabase != null)
			{
				objectReal.objectInvDatabase.FillChest();
			}
			try
			{
				if (objectReal.lightReal != null)
				{
					objectReal.SetLightBrightness();
				}
			}
			catch
			{
				Debug.LogError("Couldn't find object and set light brightness");
			}
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			global::UnityEngine.Random.InitState(this.randomSeedNum + i);
			num = i;
		}
		Debug.Log("SETUPMORE4_1 " + this.gc.serverPlayer.ToString());
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		if (this.gc.serverPlayer)
		{
			if (!this.gc.challenges.Contains("EveryoneHatesYou") || !(this.gc.levelType == "Normal"))
			{
				this.SetupRels();
			}
			Debug.Log("SETUPMORE4_1.5");
			global::UnityEngine.Random.InitState(this.randomSeedNum);
			try
			{
				if (this.hasQuests && !this.gc.streamingWorld)
				{
					this.quests.setupQuests();
				}
			}
			catch
			{
				if (this.gc.levelType == "Normal" && this.gc.staticChunk == "")
				{
					Debug.LogError("Couldn't set up quests");
				}
			}
			Debug.Log("SETUPMORE4_2");
			for (int l = 0; l < objectRealList.Count; l++)
			{
				ObjectReal objectReal2 = objectRealList[l];
				try
				{
					if (objectReal2.chestType == "Treasure")
					{
						objectReal2.FillChestAfterQuestAssigned();
					}
				}
				catch
				{
					Debug.LogError("Couldn't find object and fill chest");
				}
			}
			Debug.Log("SETUPMORE4_3");
			List<Agent> removeList = new List<Agent>();
			List<Agent> agentList = this.gc.agentList;
			for (int i = 0; i < agentList.Count; i = num + 1)
			{
				try
				{
					Agent agent = this.gc.agentList[i];
					if (agent.isPlayer == 0 && agent.prisoner > 0 && agent.ownerID == 0 && agent.startingChunkReal != null)
					{
						if (agent.rescueForQuest != null || agent.killForQuest != null)
						{
							for (int m = 0; m < this.gc.agentList.Count; m++)
							{
								Agent agent2 = this.gc.agentList[m];
								if (agent2.startingChunk == agent.startingChunk && agent2.prisoner == agent.prisoner && agent2.ownerID > 0 && agent != agent2 && !removeList.Contains(agent2))
								{
									removeList.Add(agent2);
								}
							}
						}
						else if (agent.startingChunkRealDescription != "Prison" && agent.startingChunkRealDescription != "Lab" && agent.startingChunkRealDescription != "PoliceStation" && agent.startingChunkRealDescription != "Farm" && agent.startingChunkRealDescription != "Zoo" && agent.startingChunkRealDescription != "DeportationCenter" && !agent.startingChunkReal.userCreated)
						{
							bool flag = true;
							for (int n = 0; n < 5; n++)
							{
								if (this.gc.sessionData.bigQuest[n] == "Gorilla" && agent.agentName == "Gorilla")
								{
									flag = false;
									for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
									{
										Agent agent3 = this.gc.agentList[num2];
										if (agent3.startingChunk == agent.startingChunk && agent3.prisoner == agent.prisoner && agent3.ownerID > 0 && agent != agent3)
										{
											if (agent.QuestInvolvementFull())
											{
												if (!agent3.QuestInvolvementFull() && !removeList.Contains(agent3))
												{
													removeList.Add(agent3);
												}
											}
											else if (!removeList.Contains(agent))
											{
												removeList.Add(agent);
											}
										}
									}
								}
							}
							if (flag && !removeList.Contains(agent))
							{
								removeList.Add(agent);
							}
						}
					}
				}
				catch
				{
					Debug.LogError("Failed to remove prison agents at start of game");
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				num = i;
			}
			Debug.Log("SETUPMORE4_4");
			try
			{
				do
				{
					int num3 = 0;
					if (num3 < removeList.Count)
					{
						Agent agent4 = removeList[num3];
						removeList.Remove(agent4);
						agent4.DestroyMe();
					}
				}
				while (removeList.Count > 0);
			}
			catch
			{
				Debug.LogError("Failed to destroy all prison agents");
			}
			Debug.Log("SETUPMORE4_5");
			if (this.gc.challenges.Contains("EveryoneHatesYou") && this.gc.levelType == "Normal")
			{
				global::UnityEngine.Random.InitState(this.randomSeedNum);
				this.SetupRels();
			}
			Debug.Log("SETUPMORE4_6");
			global::UnityEngine.Random.InitState(this.randomSeedNum);
			try
			{
				for (int num4 = 0; num4 < this.gc.objectRealList.Count; num4++)
				{
					ObjectReal objectReal3 = this.gc.objectRealList[num4];
					if (objectReal3.graphUpdateScene != null && objectReal3.graphUpdateScene.enabled)
					{
						objectReal3.graphUpdateScene.Apply();
					}
				}
			}
			catch
			{
				Debug.LogError("Couldn't Scan A* Path");
			}
			this.totalAISpeedOffset = 0f;
			for (int i = 0; i < this.gc.agentList.Count; i = num + 1)
			{
				try
				{
					Agent agent5 = this.gc.agentList[i];
					if (!agent5.brainUpdate.startedBrain)
					{
						base.StartCoroutine(agent5.brainUpdate.StartBrain(this.totalAISpeedOffset));
					}
				}
				catch
				{
					Debug.LogError("Couldn't start brain");
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				num = i;
			}
			Debug.Log("SETUPMORE4_7");
			for (int i = 0; i < this.gc.agentList.Count; i = num + 1)
			{
				try
				{
					Agent agent6 = this.gc.agentList[i];
					if (agent6.isPlayer == 0)
					{
						if (agent6.prisoner == 0)
						{
							agent6.inventory.FillAgent();
						}
						if (!agent6.bountyHunter || this.gc.challenges.Contains("RocketLaunchers"))
						{
							agent6.inventory.ChooseWeapon();
						}
						agent6.inventory.ChooseArmor();
						agent6.inventory.ChooseArmorHead();
					}
				}
				catch
				{
					string text = "Couldn't do ChooseWeapon etc. for agent ";
					Agent agent7 = this.gc.agentList[i];
					Debug.LogError(text + ((agent7 != null) ? agent7.ToString() : null));
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				num = i;
			}
			Debug.Log("SETUPMORE4_8");
			for (int i = 0; i < this.gc.agentList.Count; i = num + 1)
			{
				try
				{
					Agent agent8 = this.gc.agentList[i];
					if (agent8.rescueForQuest != null)
					{
						agent8.oma.mustBeInnocent = true;
					}
					else if (agent8.killForQuest != null)
					{
						agent8.oma.mustBeGuilty = true;
						if (agent8.agentName == "Slave")
						{
							for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
							{
								if (this.gc.agentList[num5].startingChunk == agent8.startingChunk && agent8.startingChunk != 0)
								{
									this.gc.agentList[num5].oma.mustBeGuilty = true;
								}
							}
						}
					}
					else if (agent8.startingChunkReal != null && agent8.isPlayer == 0 && agent8.startingChunkReal.finalQuest != null && agent8.rescueForQuest == null && agent8.startingChunkReal.finalQuest.questType != "" && ((agent8.agentName != "Slave" && agent8.startingChunkReal.finalQuest.ownerID == agent8.ownerID && agent8.startingChunkReal.finalQuest.ownerID != 0) || (agent8.startingChunkReal.finalQuest.ownerIDs.Contains(agent8.ownerID) && agent8.ownerID != 0) || (agent8.startingChunkReal.finalQuest.ownerID == 255 && agent8.ownerID != 0) || (agent8.startingChunkReal.finalQuest.chosenChunkID == agent8.startingChunk && agent8.ownerID == 99)))
					{
						agent8.oma.mustBeGuilty = true;
					}
				}
				catch
				{
					Debug.LogError("Couldn't do guilty thing");
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				num = i;
			}
			Debug.Log("SETUPMORE4_9");
			this.gc.tileInfo.DetermineSwimInfo();
			Debug.Log("SETUPMORE4_10");
			if (this.gc.challenges.Contains("ManyWerewolf") && this.gc.levelType != "HomeBase")
			{
				List<Agent> list = new List<Agent>();
				for (int num6 = 0; num6 < this.gc.agentList.Count; num6++)
				{
					Agent agent9 = this.gc.agentList[num6];
					if (agent9.isPlayer == 0 && !agent9.dead && !agent9.objectAgent && !agent9.ghost && !agent9.inhuman && !agent9.beast && !agent9.zombified && !agent9.oma.hidden && !agent9.oma.secretWerewolf && !agent9.arsonist && agent9.agentName != "Vampire" && !agent9.QuestInvolvementFull())
					{
						list.Add(agent9);
					}
				}
				for (int num7 = 0; num7 < 3; num7++)
				{
					if (list.Count > 0)
					{
						int num8 = global::UnityEngine.Random.Range(0, list.Count);
						Agent agent10 = list[num8];
						list.Remove(agent10);
						agent10.oma.secretWerewolf = true;
					}
				}
			}
			Debug.Log("SETUPMORE4_10.5");
			for (int num9 = 0; num9 < this.gc.agentList.Count; num9++)
			{
				Agent agent11 = this.gc.agentList[num9];
				if (this.gc.percentChance(1) && this.gc.serverPlayer && agent11.isPlayer == 0 && !agent11.oma.secretWerewolf && !agent11.inhuman && !agent11.ghost && !agent11.objectAgent && !agent11.warZoneAgent && agent11.agentName != "ShapeShifter" && this.gc.levelType != "Tutorial" && !agent11.statusEffects.hasSpecialAbility("Possess") && this.gc.levelType != "HomeBase" && !agent11.wasPossessed && !agent11.beast && !this.gc.loadLevel.shapeshifterSpawned && !this.gc.oneTimeVersion && this.gc.percentChance(50))
				{
					agent11.secretShapeShifter = true;
					agent11.oma.secretShapeShifter = true;
					agent11.oma.mustBeGuilty = true;
					agent11.agentHitboxScript.GetColorFromString("Red", "Eyes");
					this.gc.loadLevel.shapeshifterSpawned = true;
				}
			}
			Debug.Log("SETUPMORE4_11");
			removeList = null;
			agentList = null;
		}
		else
		{
			if (!this.gc.playerAgent.objectMult.completedRebuildChangedObjectsOverTime)
			{
				this.waitingForCompletedRebuildChangedObjectsOverTime = true;
				this.gc.proTip.IncreaseLoadAmount();
				while (!this.gc.playerAgent.objectMult.completedRebuildChangedObjectsOverTime)
				{
					yield return null;
				}
				yield return null;
				yield return null;
				this.waitingForCompletedRebuildChangedObjectsOverTime = false;
			}
			try
			{
				for (int num10 = 0; num10 < this.gc.objectRealList.Count; num10++)
				{
					ObjectReal objectReal4 = this.gc.objectRealList[num10];
					if (objectReal4.graphUpdateScene != null && objectReal4.graphUpdateScene.enabled)
					{
						objectReal4.graphUpdateScene.Apply();
					}
				}
			}
			catch
			{
				Debug.LogError("Couldn't Scan A* Path");
			}
			Debug.Log("SETUPMORE4_12");
		}
		List<LightReal> lightOnList = new List<LightReal>();
		for (int num11 = 0; num11 < this.gc.lightRealsList.Count; num11++)
		{
			try
			{
				LightReal lightReal = this.gc.lightRealsList[num11];
				if (lightReal.gameObject.activeSelf)
				{
					lightReal.gameObject.SetActive(false);
					lightReal.gameObject.SetActive(true);
					lightOnList.Add(lightReal);
				}
			}
			catch
			{
			}
		}
		yield return null;
		for (int num12 = 0; num12 < lightOnList.Count; num12++)
		{
			try
			{
				lightOnList[num12].gameObject.SetActive(true);
			}
			catch
			{
			}
		}
		if (this.gc.playerAgent.controllerType != "Keyboard" && !this.gc.debugMode)
		{
			this.gc.SetCursorVisible(false);
		}
		Resources.UnloadUnusedAssets();
		if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
		{
			yield return null;
			chunkStartTime = Time.realtimeSinceStartup;
		}
		GC.Collect();
		if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
		{
			yield return null;
			chunkStartTime = Time.realtimeSinceStartup;
		}
		try
		{
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.minimap.transform.SetParent(this.gc.coopMinimapSpot);
			}
		}
		catch
		{
			Debug.LogError("Couldn't set minimap parent");
		}
		if (this.gc.serverPlayer)
		{
			if (this.gc.sessionDataBig.curLevelEndless == 1 && this.gc.sessionDataBig.extraLifeMode)
			{
				this.gc.playerAgent.statusEffects.AddStatusEffect("ExtraLife");
				Debug.Log("EXTRA LIFE");
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					this.gc.playerAgent2.statusEffects.AddStatusEffect("ExtraLife");
				}
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.statusEffects.AddStatusEffect("ExtraLife");
					this.gc.playerAgent4.statusEffects.AddStatusEffect("ExtraLife");
				}
			}
			this.gc.playerAgent.objectMult.SetNewCharacterEveryLevel();
		}
		if (!this.gc.streamingWorld)
		{
			this.gc.edgeColliders.SetActive(true);
		}
		this.gc.loadCompleteEarly = true;
		Debug.Log("SETUPMORE4_13 " + this.gc.mainGUI.doingInitialCharacterSelect.ToString());
		if (!this.gc.mainGUI.doingInitialCharacterSelect)
		{
			this.SetupMore5();
		}
		yield break;
	}

	public void SetupRels()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				if (this.gc.agentList[j] != this.gc.agentList[i])
				{
					Agent agent2 = this.gc.agentList[j];
					agent.relationships.SetupRelationshipOriginal(agent2);
				}
			}
			global::UnityEngine.Random.InitState(this.randomSeedNum + i);
		}
		for (int k = 0; k < this.gc.agentList.Count; k++)
		{
			Agent agent3 = this.gc.agentList[k];
			if (agent3.prisoner > 0)
			{
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					Agent agent4 = this.gc.agentList[l];
					if (agent4 != agent3 && agent4.ownerID > 0 && agent4.startingChunk == agent3.startingChunk && agent4.relationships.GetRel(agent3) != "Aligned")
					{
						agent4.relationships.SetRel(agent3, "Hateful");
						agent4.relationships.SetRelHate(agent3, 5);
					}
				}
			}
			global::UnityEngine.Random.InitState(this.randomSeedNum + k);
		}
		if (this.gc.challenges.Contains("EveryoneHatesYou") && this.gc.levelType == "Normal")
		{
			for (int m = 0; m < this.gc.agentList.Count; m++)
			{
				try
				{
					Agent agent5 = this.gc.agentList[m];
					if (agent5.isPlayer == 0 && agent5.questGiverQuest == null && agent5.questEnderQuest == null && agent5.rescueForQuest == null)
					{
						for (int n = 0; n < this.gc.playerAgentList.Count; n++)
						{
							if (agent5.relationships.GetRel(this.gc.playerAgentList[n]) != "Aligned" && agent5.relationships.GetRel(this.gc.playerAgentList[n]) != "Loyal" && (!agent5.zombified || this.gc.challenges.Contains("ZombiesWelcome")) && !agent5.ghost && !agent5.mechEmpty && !agent5.butlerBot)
							{
								agent5.relationships.SetRel(this.gc.playerAgentList[n], "Hateful");
								agent5.relationships.SetRelHate(this.gc.playerAgentList[n], 5);
							}
						}
					}
				}
				catch
				{
					Debug.LogError("Couldn't set up Everyone Hates You rel properly");
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + m);
			}
		}
	}

	private IEnumerator DoScanAsync()
	{
		foreach (Progress progress in GameObject.Find("A*").GetComponent<AstarPath>().ScanAsync(null))
		{
			yield return null;
		}
		IEnumerator<Progress> enumerator = null;
		Debug.LogError("DONE SCANNING");
		yield break;
		yield break;
	}

	public void SpawnCopNearLocation(Vector2 myObjectLocation, float nearPosition, float farPosition)
	{
		this.SpawnCopNearLocation(myObjectLocation, nearPosition, farPosition, 0);
	}

	public void SpawnCopNearLocation(Vector2 myObjectLocation, float nearPosition, float farPosition, int setNumCops)
	{
		if (this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "WarZone" && ((this.gc.sessionDataBig.curLevelEndless > 1 && this.gc.levelTheme != 2) || setNumCops != 0))
		{
			int num = this.gc.Choose<int>(1, 2, Array.Empty<int>());
			if (setNumCops != 0)
			{
				num = setNumCops;
			}
			for (int i = 0; i < num; i++)
			{
				Vector2 vector = Vector2.zero;
				int num2 = 0;
				do
				{
					if (num2 < 100)
					{
						vector = this.gc.tileInfo.FindLocationNearLocation(myObjectLocation, null, nearPosition, farPosition, true, true);
					}
					else
					{
						vector = this.gc.tileInfo.FindLocationNearLocation(myObjectLocation, null, nearPosition, farPosition, true, true, true);
					}
					num2++;
				}
				while ((vector == myObjectLocation || vector == Vector2.zero || Vector2.Distance(vector, this.gc.elevatorDown.tr.position) < 20f) && num2 < 300);
				if (vector != Vector2.zero && num2 < 300)
				{
					string text = "Cop";
					if (this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || this.gc.challenges.Contains("SupercopsReplaceCops"))
					{
						text = "Cop2";
					}
					if (this.replaceCopWithGangbanger)
					{
						text = "Gangbanger";
					}
					Agent agent = this.gc.spawnerMain.SpawnAgent(vector, null, text);
					agent.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
					agent.guardingSomething = true;
					agent.SetDefaultGoal("Wander");
					if ((text == "Cop" || text == "Cop2") && this.gc.levelFeeling == "Lockdown")
					{
						agent.oma.modProtectsProperty = 1;
					}
				}
			}
		}
	}

	public void SpawnAssassins(Agent targetAgent, int currentDebt, bool fromClient)
	{
		Debug.Log("Loading Assassins");
		List<Agent> list = new List<Agent>();
		Agent.gangCount++;
		targetAgent.gangStalking = Agent.gangCount;
		Vector2 vector = Vector2.zero;
		int num = 0;
		while (currentDebt > 0)
		{
			currentDebt -= 50;
			num++;
		}
		if (this.gc.challenges.Contains("AssassinsEveryLevel"))
		{
			num = 3;
		}
		for (int i = 0; i < num; i++)
		{
			Vector2 vector2 = Vector2.zero;
			int num2 = 0;
			if (i == 0)
			{
				do
				{
					vector2 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
					num2++;
				}
				while ((vector2 == Vector2.zero || Vector2.Distance(vector2, this.gc.playerAgent.tr.position) < 20f) && num2 < 300);
				vector = vector2;
			}
			else
			{
				vector2 = this.gc.tileInfo.FindLocationNearLocation(vector, null, 0.32f, 1.28f, true, true);
			}
			if (vector2 != Vector2.zero && num2 < 300)
			{
				string text = "Assassin";
				Agent agent = this.gc.spawnerMain.SpawnAgent(vector2, null, text);
				if (fromClient)
				{
					agent.agentInvDatabase.FillAgent();
				}
				agent.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
				agent.gang = Agent.gangCount;
				agent.modLeashes = 0;
				agent.alwaysRun = true;
				agent.wontFlee = true;
				agent.agentActive = true;
				agent.statusEffects.AddStatusEffect("InvisiblePermanent");
				agent.oma.mustBeGuilty = true;
				list.Add(agent);
				if (list.Count > 1)
				{
					for (int j = 0; j < list.Count; j++)
					{
						if (list[j] != agent)
						{
							agent.relationships.SetRelInitial(list[j], "Aligned");
							list[j].relationships.SetRelInitial(agent, "Aligned");
						}
					}
				}
				agent.relationships.SetRel(targetAgent, "Hateful");
				agent.relationships.SetRelHate(targetAgent, 5);
				targetAgent.relationships.SetRel(agent, "Hateful");
				targetAgent.relationships.SetRelHate(agent, 5);
			}
		}
	}

	public void SetupMore5()
	{
		Debug.Log("SETUPMORE5");
		base.StartCoroutine(this.SetupMore5_2());
		this.AIOffsetGroupsCoroutine = base.StartCoroutine(this.UpdateAIOffsetGroups());
	}

	private IEnumerator SetupMore5_2()
	{
		while (this.gc.spawnerMain.creatingPools)
		{
			yield return null;
		}
		float maxChunkTime = 0.02f;
		float num = Time.realtimeSinceStartup;
		this.gc.loadComplete = true;
		this.gc.saveGame.loadingSavedGame = false;
		this.gc.saveLoad.SaveSettings();
		if (!this.gc.serverPlayer)
		{
			this.tilemapWalls.Build();
			if (Time.realtimeSinceStartup - num > maxChunkTime)
			{
				yield return null;
				num = Time.realtimeSinceStartup;
			}
			this.tilemapWallTops.Build();
			if (Time.realtimeSinceStartup - num > maxChunkTime)
			{
				yield return null;
				num = Time.realtimeSinceStartup;
			}
		}
		this.recentlyStartedLevel = true;
		base.StartCoroutine(this.RecentlyStartedLevel());
		if (this.gc.levelType == "Tutorial")
		{
			this.gc.tutorial.StartCinematics();
			this.gc.nuggetDisplay.HideGUI();
		}
		else if (this.gc.levelType == "HomeBase")
		{
			this.gc.cinematics.HideInterface();
			this.gc.nuggetDisplay.ShowGUI();
		}
		else
		{
			this.gc.cinematics.ShowInterface();
			this.gc.nuggetDisplay.HideGUI();
		}
		this.gc.clock.StartClock();
		this.gc.playerControl.SetCanPressAllButtons();
		this.gc.playerControl.SetCantPressGameplayButtons("All", 0, 0);
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			this.gc.playerAgentList[j].stopTime = false;
		}
		for (int k = 0; k < this.gc.playerAgentList.Count; k++)
		{
			if (this.gc.playerAgentList[k].agentHitboxScript.facialHairType == "None" || this.gc.playerAgentList[k].agentHitboxScript.facialHairType == "" || this.gc.playerAgentList[k].agentHitboxScript.facialHairType == null)
			{
				this.gc.playerAgentList[k].agentHitboxScript.facialHair.SetSprite("Clear");
			}
		}
		if (this.gc.multiplayerMode)
		{
			int num2;
			for (int i = 0; i < this.gc.playerAgentList.Count; i = num2 + 1)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (!agent.agentHitboxScript.didSetup && agent != this.gc.playerAgent)
				{
					if (agent.agentName == "Custom")
					{
						agent.agentHitboxScript.GetColorFromString(agent.customCharacterData.bodyColorName, "Body");
						agent.agentHitboxScript.GetColorFromString(agent.customCharacterData.legsColorName, "Legs");
						agent.agentHitboxScript.GetColorFromString(agent.customCharacterData.eyesColorName, "Eyes");
					}
					agent.agentHitboxScript.StartSetup2();
					agent.agentHitboxScript.hasSetup = false;
					agent.agentHitboxScript.SetupFeatures();
				}
				if (!agent.localPlayer)
				{
					agent.agentHitboxScript.prevDir = "";
					agent.objectSprite.agentColorDirty = true;
					agent.objectSprite.SetRenderer("Off");
					agent.agentHitboxScript.MustRefresh();
					agent.agentHitboxScript.UpdateAnim();
				}
				if (Time.realtimeSinceStartup - num > maxChunkTime)
				{
					yield return null;
					num = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
				num2 = i;
			}
		}
		this.spawnFromPreviousLevel = true;
		if (this.gc.challenges.Contains("SpeedUp") && this.gc.levelType == "Normal")
		{
			this.gc.selectedTimeScale = 1.3f;
		}
		else if (this.gc.challenges.Contains("SlowDown") && this.gc.levelType == "Normal")
		{
			this.gc.selectedTimeScale = 0.8f;
		}
		else
		{
			this.gc.selectedTimeScale = 1f;
		}
		this.gc.mainTimeScale = this.gc.selectedTimeScale;
		if (this.gc.levelEditing)
		{
			this.gc.levelEditor.PositionCamera();
		}
		base.StartCoroutine("Fade");
		yield break;
	}

	private IEnumerator Fade()
	{
		Debug.Log("FADE");
		yield return null;
		yield return null;
		for (int j = 0; j < this.doorsMakeHard.Count; j++)
		{
			if (this.doorsMakeHard[j] != null)
			{
				this.doorsMakeHard[j].MakeDoorHard();
			}
		}
		float maxChunkTime = 0.02f;
		float num = Time.realtimeSinceStartup;
		int num2;
		for (int i = 0; i < this.gc.agentList.Count; i = num2 + 1)
		{
			if (!this.gc.agentList[i].objectAgent)
			{
				this.gc.agentList[i].agentHitboxScript.MustRefresh();
				this.gc.agentList[i].SetImageAngle();
				this.gc.agentList[i].AgentLateUpdate();
				this.gc.agentList[i].melee.MeleeLateUpdate();
				this.gc.agentList[i].gun.GunLateUpdate();
				this.gc.agentList[i].objectSprite.MouseExitAgent();
				if (this.gc.agentList[i].agentHitboxScript.wholeBodyMode == 1)
				{
					this.gc.agentList[i].agentHitboxScript.SetWBSprites();
				}
			}
			if (Time.realtimeSinceStartup - num > maxChunkTime)
			{
				yield return null;
				num = Time.realtimeSinceStartup;
			}
			global::UnityEngine.Random.InitState(this.randomSeedNum + i);
			num2 = i;
		}
		for (int k = 0; k < this.gc.playerAgentList.Count; k++)
		{
			if (this.gc.playerAgentList[k].localPlayer)
			{
				this.gc.playerAgentList[k].SetBrainActive(true);
			}
			if (!this.gc.serverPlayer && !this.gc.playerAgentList[k].localPlayer)
			{
				this.gc.playerAgentList[k].agentHitboxScript.SetCantShowHairUnderHeadPiece();
				this.gc.playerAgentList[k].agentHitboxScript.MustRefresh();
				this.gc.playerAgentList[k].objectSprite.agentColorDirty = true;
				this.gc.playerAgentList[k].objectSprite.SetRenderer("Off");
			}
		}
		do
		{
			yield return null;
		}
		while (this.gc.mainGUI.menuGUI.gameObject.activeSelf);
		this.gc.mainGUI.proTip.ClearProTip();
		Debug.Log("FADE2");
		if (this.gc.levelType == "Tutorial")
		{
			do
			{
				yield return null;
			}
			while (this.gc.tutorial.tutorialPart != "LogoFinished" && this.gc.tutorial.tutorialPart != "FirstMove");
			this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsOpen();
		}
		else if (this.gc.levelType == "HomeBase")
		{
			Debug.Log("FADE3");
			if (this.gc.sessionDataBig.justFinishedTutorial)
			{
				this.gc.sessionDataBig.justFinishedTutorial = false;
				this.gc.justFinishedTutorial = true;
				if (this.gc.sessionDataBig.tutorialSeeDoctor)
				{
					this.gc.sessionDataBig.tutorialSeeDoctor = false;
					this.gc.tutorialSeeDoctor = true;
				}
				this.gc.unlocks.DoUnlock("CompleteTutorial", "Extra");
			}
			Debug.Log("FADE4");
			if (this.gc.levelType == "HomeBase")
			{
				if (!this.gc.alphasMode)
				{
					if (!this.gc.sessionDataBig.mustSelectCharacter)
					{
						goto IL_0535;
					}
				}
				while (!this.gc.mainGUI.characterSelectScript.allSlotsLoaded)
				{
					yield return null;
				}
			}
			IL_0535:
			if (!this.gc.serverPlayer && (this.gc.playerAgent.agentName == "" || this.gc.playerAgent.agentName == null))
			{
				yield return new WaitForSeconds(2f);
				if (this.gc.playerAgent.agentName == "" || this.gc.playerAgent.agentName == null)
				{
					this.QuitToMainMenu("Disconnected");
					yield return new WaitForSeconds(1f);
				}
			}
			this.gc.mainGUI.fader.GetComponent<Fader>().FadeIn();
		}
		else
		{
			Debug.Log("FADE5");
			if (this.gc.customCampaign && !this.gc.serverPlayer && (this.gc.playerAgent.agentName == "" || this.gc.playerAgent.agentName == null))
			{
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent, this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1]);
				this.gc.playerAgent.objectMult.CharacterSelected(this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1]);
			}
			if (!this.gc.serverPlayer && (this.gc.playerAgent.agentName == "" || this.gc.playerAgent.agentName == null))
			{
				yield return new WaitForSeconds(2f);
				if (this.gc.playerAgent.agentName == "" || this.gc.playerAgent.agentName == null)
				{
					this.QuitToMainMenu("Disconnected");
					yield return new WaitForSeconds(1f);
				}
			}
			this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsOpen();
		}
		Debug.Log("FADE6");
		if ((!this.gc.debugMode || this.gc.sessionDataBig.curLevel == 0) && !this.gc.levelEditing)
		{
			Debug.Log("FADE7");
			this.gc.cameraScript.actualCamera.ZoomFactor = 0.49999997f;
			this.gc.cameraScript.zoomLevel = 0.9f;
			if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
			{
				Debug.Log("FADE8");
				this.gc.cameraScriptS1.actualCamera.ZoomFactor = 0.4f;
				this.gc.cameraScriptS2.actualCamera.ZoomFactor = 0.4f;
				this.gc.cameraScriptS1.zoomLevel = 0.8f;
				this.gc.cameraScriptS2.zoomLevel = 0.8f;
			}
			else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split")
			{
				Debug.Log("FADE8");
				this.gc.cameraScriptS1.actualCamera.ZoomFactor = 0.3f;
				this.gc.cameraScriptS2.actualCamera.ZoomFactor = 0.3f;
				this.gc.cameraScriptS3.actualCamera.ZoomFactor = 0.3f;
				this.gc.cameraScriptS4.actualCamera.ZoomFactor = 0.3f;
				this.gc.cameraScriptS1.zoomLevel = 0.6f;
				this.gc.cameraScriptS2.zoomLevel = 0.6f;
				this.gc.cameraScriptS3.zoomLevel = 0.6f;
				this.gc.cameraScriptS4.zoomLevel = 0.6f;
			}
		}
		Debug.Log("FADE9");
		if (this.gc.sessionDataBig.curLevel > 0 && !this.gc.playerAgent.objectMult.finishedLevelAll && !this.gc.playerAgent.objectMult.allDead && (!this.gc.demoMode || (this.gc.sessionDataBig.curLevel > 1 && this.gc.sessionDataBig.curLevel != 201)) && !this.gc.levelEditing && !this.gc.wasLevelEditingChunk)
		{
			base.StartCoroutine(this.gc.mainGUI.questNotification.LevelStart());
		}
		else
		{
			this.gc.mainGUI.questNotification.showedLevelStart = true;
		}
		Debug.Log("FADE10");
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.SetInvisible(false);
			this.gc.playerAgent.statusEffects.Reappear();
			if (!this.gc.serverPlayer)
			{
				this.gc.playerAgent.oma.notReadyToEnterLevel = false;
				this.gc.playerAgent.objectMult.CallCmdPlayerReady(this.gc.playerAgent.health, this.gc.playerAgent.ghost);
				this.gc.multFailSafes.StartCoroutine(this.gc.multFailSafes.RetryPlayerReady(this.gc.playerAgent));
			}
		}
		if (!this.gc.mainGUI.menuGUI.titleScreen && this.gc.levelType != "Tutorial" && !this.gc.levelEditing)
		{
			bool flag = true;
			if (this.gc.customLevel && this.gc.loadLevel.customLevel.levelMusic == "None")
			{
				flag = false;
			}
			if (this.gc.staticChunk != "")
			{
				flag = false;
			}
			if (flag)
			{
				this.gc.audioHandler.MusicPlay();
			}
		}
		Debug.Log("FADE11");
		if (this.gc.challenges.Contains("SpeedRun") || this.gc.challenges.Contains("SpeedRun2"))
		{
			if (this.gc.levelType == "Normal")
			{
				this.gc.timer.myTimerOn = true;
				this.gc.timer.timeTakenLevel = 0f;
				this.gc.timer.timeTakenLevelSeconds = 0f;
				if (this.gc.challenges.Contains("SpeedRun2"))
				{
					this.gc.timer.speedRunDeath = true;
				}
				else
				{
					this.gc.timer.speedRunDeath = false;
				}
			}
			else
			{
				this.gc.timer.myTimerOn = false;
				this.gc.timer.timeTakenLevel = 0f;
				this.gc.timer.timeTakenLevelSeconds = 0f;
				this.gc.timer.speedRunDeath = false;
				this.gc.timer.myText.text = "";
			}
		}
		else
		{
			this.gc.timer.myTimerOn = false;
			this.gc.timer.speedRunDeath = false;
			this.gc.timer.myText.text = "";
		}
		this.gc.loadCompleteReally = true;
		yield break;
	}

	private IEnumerator RecentlyStartedLevel()
	{
		int num;
		for (int i = 0; i < 10; i = num + 1)
		{
			yield return null;
			num = i;
		}
		this.recentlyStartedLevel = false;
		yield break;
	}

	public void SetNormalLighting()
	{
		if (this.gc.lightingType != "None")
		{
			RenderSettings.ambientLight = new Color32(79, 79, 79, byte.MaxValue);
			RenderSettings.ambientLight = new Color32(56, 50, 56, byte.MaxValue);
			int num = 1;
			if ((!this.quickGame && (this.gc.sessionDataBig.curLevel <= 1 || this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 7 || this.gc.sessionDataBig.curLevel == 10 || this.gc.sessionDataBig.curLevel == 13)) || (this.quickGame && (this.gc.sessionDataBig.curLevel <= 1 || this.gc.sessionDataBig.curLevel == 3 || this.gc.sessionDataBig.curLevel == 5 || this.gc.sessionDataBig.curLevel == 7 || this.gc.sessionDataBig.curLevel == 9)))
			{
				num = 1;
			}
			else if ((!this.quickGame && (this.gc.sessionDataBig.curLevel == 2 || this.gc.sessionDataBig.curLevel == 5 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 11 || this.gc.sessionDataBig.curLevel == 14)) || (this.quickGame && (this.gc.sessionDataBig.curLevel == 2 || this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 10)))
			{
				num = 2;
			}
			else if (!this.quickGame && (this.gc.sessionDataBig.curLevel == 3 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 9 || this.gc.sessionDataBig.curLevel == 12 || this.gc.sessionDataBig.curLevel == 15))
			{
				num = 3;
			}
			switch (this.gc.levelTheme)
			{
			case 0:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, byte.MaxValue, byte.MaxValue);
				if (num == 1)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(45, 42, 45, byte.MaxValue);
				}
				else if (num == 2)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(31, 28, 54, byte.MaxValue);
				}
				else if (num == 3)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(77, 45, 74, byte.MaxValue);
				}
				break;
			case 1:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, 250, byte.MaxValue);
				if (num == 1)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(66, 50, 59, byte.MaxValue);
				}
				else if (num == 2)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(60, 31, 77, byte.MaxValue);
				}
				else if (num == 3)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(79, 23, 55, byte.MaxValue);
				}
				break;
			case 2:
				RenderSettings.ambientLight = new Color32(240, 240, byte.MaxValue, byte.MaxValue);
				if (num == 1)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(50, 45, 83, byte.MaxValue);
				}
				else if (num == 2)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(15, 42, 99, byte.MaxValue);
				}
				else if (num == 3)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(86, 40, 90, byte.MaxValue);
				}
				break;
			case 3:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, byte.MaxValue, byte.MaxValue);
				if (num == 1)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(45, 42, 45, byte.MaxValue);
				}
				else if (num == 2)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(35, 33, 54, byte.MaxValue);
				}
				else if (num == 3)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(62, 23, 47, byte.MaxValue);
				}
				break;
			case 4:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, byte.MaxValue, byte.MaxValue);
				if (num == 1)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(45, 42, 45, byte.MaxValue);
				}
				else if (num == 2)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(31, 28, 54, byte.MaxValue);
				}
				else if (num == 3)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(49, 23, 62, byte.MaxValue);
				}
				break;
			case 5:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, byte.MaxValue, byte.MaxValue);
				GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(62, 59, 24, byte.MaxValue);
				break;
			default:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(45, 45, 45, byte.MaxValue);
				break;
			}
			if (this.gc.levelFeeling == "HarmAtIntervals")
			{
				RenderSettings.ambientLight = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
			base.StartCoroutine(this.SetRogueVisionLighting());
		}
		else
		{
			RenderSettings.ambientLight = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		this.originalLightingRendererColor = RenderSettings.ambientLight;
		this.originalLightingAmbientColor = GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color;
	}

	private IEnumerator SetRogueVisionLighting()
	{
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete && (!this.gc.challenges.Contains("RogueVision") || !this.gc.serverPlayer));
		if (this.gc.challenges.Contains("RogueVision") && this.gc.lightingType == "Full")
		{
			if (this.gc.levelType != "HomeBase")
			{
				SpriteRenderer component = GameObject.Find("Ambient").GetComponent<SpriteRenderer>();
				component.color = new Color(component.color.r, component.color.g, component.color.b, 0.5f);
			}
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].localPlayer)
				{
					if (this.gc.levelType == "HomeBase")
					{
						this.gc.playerAgentList[i].rogueLight.gameObject.SetActive(false);
					}
					else
					{
						this.gc.playerAgentList[i].rogueLight.gameObject.SetActive(true);
					}
				}
			}
			if (this.gc.levelType != "HomeBase")
			{
				this.originalLightingRendererColor = RenderSettings.ambientLight;
				this.originalLightingAmbientColor = GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color;
			}
		}
		yield break;
	}

	public void SetNewLightingRenderer(float r, float g, float b, float a, float lerpTime)
	{
		if (r == -1f)
		{
			r = this.originalLightingRendererColor.r;
			g = this.originalLightingRendererColor.g;
			b = this.originalLightingRendererColor.b;
			a = this.originalLightingRendererColor.a;
		}
		if (this.gc.lightingType != "None")
		{
			base.StartCoroutine(this.SetNewLightingRenderer2(r, g, b, a, lerpTime));
		}
	}

	public IEnumerator SetNewLightingRenderer2(float r, float g, float b, float a, float lerpTime)
	{
		this.newLightingRendererColor = new Color(r, g, b, a);
		if (!this.settingNewLightingRenderer)
		{
			this.settingNewLightingRenderer = true;
			while (RenderSettings.ambientLight != this.newLightingRendererColor)
			{
				RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, this.newLightingRendererColor, lerpTime);
				if (Mathf.Abs(RenderSettings.ambientLight.r - this.newLightingRendererColor.r) < 0.01f && Mathf.Abs(RenderSettings.ambientLight.g - this.newLightingRendererColor.g) < 0.01f && Mathf.Abs(RenderSettings.ambientLight.b - this.newLightingRendererColor.b) < 0.01f && Mathf.Abs(RenderSettings.ambientLight.a - this.newLightingRendererColor.a) < 0.01f)
				{
					RenderSettings.ambientLight = this.newLightingRendererColor;
				}
				yield return new WaitForFixedUpdate();
			}
			this.settingNewLightingRenderer = false;
		}
		yield break;
	}

	public void SetNewLightingAmbient(byte r, byte g, byte b, byte a)
	{
		if (r == 99 && ((g == 99) & (b == 99)) && a == 99)
		{
			r = this.originalLightingAmbientColor.r;
			g = this.originalLightingAmbientColor.g;
			b = this.originalLightingAmbientColor.b;
			a = this.originalLightingAmbientColor.a;
		}
		if (this.gc.lightingType != "None")
		{
			GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(r, g, b, a);
		}
	}

	public bool WaterToIce()
	{
		return !this.gc.oneTimeVersion && ((!this.quickGame && (this.gc.sessionDataBig.curLevel == 2 || this.gc.sessionDataBig.curLevel == 5 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 11 || this.gc.sessionDataBig.curLevel == 14)) || (this.quickGame && (this.gc.sessionDataBig.curLevel == 2 || this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 10)) || (this.gc.debugMode && this.gc.levelTheme == 2 && this.gc.sessionDataBig.curLevelEndless == 2));
	}

	public void HomeBaseAgentSpawns()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.isPlayer == 0 && agent.playerColor == 0)
			{
				string text = agent.agentName;
				if (text != null)
				{
					if (!(text == "ResistanceLeader"))
					{
						if (!(text == "Gangbanger"))
						{
							if (!(text == "Soldier"))
							{
								if (!(text == "Hacker"))
								{
									if (!(text == "Doctor"))
									{
										if (text == "Thief")
										{
											this.gc.quests.CreateQuestMarker(agent, null, "HomeBaseMarker", "ItemUnlocksMarker");
										}
									}
									else
									{
										this.gc.quests.CreateQuestMarker(agent, null, "HomeBaseMarker", "TraitUnlocksMarker");
									}
								}
								else
								{
									this.gc.quests.CreateQuestMarker(agent, null, "HomeBaseMarker", "ChallengesMarker");
								}
							}
							else
							{
								this.gc.quests.CreateQuestMarker(agent, null, "HomeBaseMarker", "LoadoutMarker");
							}
						}
						else if (!this.gc.multiplayerMode)
						{
							this.gc.quests.CreateQuestMarker(agent, null, "HomeBaseMarker", "GenericCoopMarker");
						}
					}
					else if (agent.extraVar == 1)
					{
						agent.agentHitboxScript.canHaveFacialHair = true;
						agent.agentHitboxScript.facialHair.gameObject.SetActive(true);
						agent.agentHitboxScript.facialHairWB.gameObject.SetActive(true);
						agent.agentHitboxScript.hairType = "Curtains";
						agent.agentHitboxScript.facialHairType = "MustacheRedneck";
						agent.agentHitboxScript.hairColorName = "Brown";
						agent.agentHitboxScript.facialHairColorName = "Brown";
						agent.agentHitboxScript.skinColorName = "WhiteSkin";
						agent.agentHitboxScript.GetColorFromString("Brown", "Hair");
						agent.agentHitboxScript.facialHairColor = agent.agentHitboxScript.hairColor;
						agent.agentHitboxScript.GetColorFromString("WhiteSkin", "Skin");
						agent.agentHitboxScript.MustRefresh();
						agent.agentHitboxScript.UpdateAnim();
					}
					else if (agent.extraVar == 30)
					{
						agent.agentHitboxScript.canHaveFacialHair = false;
						agent.agentHitboxScript.facialHair.gameObject.SetActive(false);
						agent.agentHitboxScript.facialHairWB.gameObject.SetActive(false);
						agent.agentHitboxScript.hairType = this.gc.rnd.RandomSelect("FemaleStyles", "HairTypes");
						agent.agentHitboxScript.UpdateAnim();
					}
					else if (!this.gc.multiplayerMode && agent.extraVar == 3)
					{
						this.gc.quests.CreateQuestMarker(agent, null, "HomeBaseMarker", "TutorialMarker");
					}
				}
			}
		}
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			ObjectReal objectReal = this.gc.objectRealList[j];
			string text = objectReal.objectName;
			if (text != null && text == "Elevator" && objectReal.extraVar == 1)
			{
				this.gc.quests.CreateQuestMarker(objectReal, null, "HomeBaseMarker", "FloorSelectMarker");
			}
		}
		foreach (Unlock unlock in this.gc.sessionDataBig.agentUnlocks)
		{
			Agent agent2 = null;
			if (unlock.unlocked)
			{
				string text = unlock.unlockName;
				if (text != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
					if (num <= 1516942752U)
					{
						if (num <= 523596165U)
						{
							if (num <= 151230708U)
							{
								if (num != 99373740U)
								{
									if (num != 106374267U)
									{
										if (num == 151230708U)
										{
											if (text == "Courier")
											{
												agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.53f, 52.24f, 0f), null, unlock.unlockName);
												agent2.SetDefaultGoal("Guard");
												agent2.startingAngle = 270;
											}
										}
									}
									else if (text == "Shopkeeper")
									{
										agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(66.313f, 61.315f, 0f), null, unlock.unlockName);
										agent2.SetDefaultGoal("Guard");
										agent2.startingAngle = 270;
									}
								}
								else if (text == "Alien")
								{
									agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(46.08f, 52.83f, 0f), null, unlock.unlockName);
									agent2.SetDefaultGoal("Guard");
									agent2.startingAngle = 270;
								}
							}
							else if (num != 210446469U)
							{
								if (num != 346169229U)
								{
									if (num == 523596165U)
									{
										if (text == "Businessman")
										{
											agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(65.465f, 61.24f, 0f), null, unlock.unlockName);
											agent2.SetDefaultGoal("Guard");
											agent2.startingAngle = 270;
										}
									}
								}
								else if (text == "Vampire")
								{
									agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(58.88f, 47.36f, 0f), null, unlock.unlockName);
									agent2.SetDefaultGoal("Guard");
									agent2.startingAngle = 180;
								}
							}
							else if (text == "Gorilla")
							{
								agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.5f, 43.5033f, 0f), null, unlock.unlockName);
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 270;
							}
						}
						else if (num <= 1166091524U)
						{
							if (num != 799226801U)
							{
								if (num != 1126405965U)
								{
									if (num == 1166091524U)
									{
										if (text == "Assassin")
										{
											agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(45.904f, 61.597f, 0f), null, unlock.unlockName);
											agent2.SetDefaultGoal("Guard");
											agent2.startingAngle = 270;
										}
									}
								}
								else if (text == "Demolitionist")
								{
									agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.53f, 54.76f, 0f), null, unlock.unlockName);
									agent2.SetDefaultGoal("Guard");
									agent2.startingAngle = 270;
								}
							}
							else if (text == "Mafia")
							{
								agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(44.019f, 46f, 0f), null, unlock.unlockName);
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 270;
							}
						}
						else if (num <= 1462935646U)
						{
							if (num != 1449583599U)
							{
								if (num == 1462935646U)
								{
									if (text == "RobotPlayer")
									{
										agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(42.32f, 50.61f, 0f), null, unlock.unlockName);
										agent2.SetDefaultGoal("Guard");
										agent2.startingAngle = 270;
									}
								}
							}
							else if (text == "GangbangerB")
							{
								agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(57.6796f, 49.72499f, 0f), null, unlock.unlockName);
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 270;
							}
						}
						else if (num != 1470281313U)
						{
							if (num == 1516942752U)
							{
								if (text == "Athlete")
								{
									agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(58.88f, 46.188f, 0f), null, unlock.unlockName);
									agent2.SetDefaultGoal("Guard");
									agent2.startingAngle = 180;
								}
							}
						}
						else if (text == "ShapeShifter")
						{
							agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(46f, 45f, 0f), null, unlock.unlockName);
							agent2.SetDefaultGoal("Guard");
							agent2.startingAngle = 270;
						}
					}
					else if (num <= 2139093395U)
					{
						if (num <= 1710937162U)
						{
							if (num != 1628995317U)
							{
								if (num != 1634587502U)
								{
									if (num == 1710937162U)
									{
										if (text == "MechPilot")
										{
											agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.74f, 48.66f, 0f), null, unlock.unlockName);
											agent2.SetDefaultGoal("Guard");
											agent2.startingAngle = 0;
											agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.74f, 49.7f, 0f), null, "MechEmpty");
											agent2.startingAngle = 0;
											agent2.interactable = false;
										}
									}
								}
								else if (text == "Firefighter")
								{
									agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(66.791f, 60.23f, 0f), null, unlock.unlockName);
									agent2.SetDefaultGoal("Guard");
									agent2.startingAngle = 180;
								}
							}
							else if (text == "Cop")
							{
								agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(65.017f, 61.132f, 0f), null, unlock.unlockName);
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 315;
							}
						}
						else if (num != 1714463558U)
						{
							if (num != 1990038965U)
							{
								if (num == 2139093395U)
								{
									if (text == "Cannibal")
									{
										agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(41.8f, 47.1f, 0f), null, unlock.unlockName);
										agent2.SetDefaultGoal("Guard");
										agent2.startingAngle = 270;
									}
								}
							}
							else if (text == "Comedian")
							{
								agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(66.791f, 61.05f, 0f), null, unlock.unlockName);
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 225;
							}
						}
						else if (text == "Slavemaster")
						{
							agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(48.06f, 46.97f, 0f), null, unlock.unlockName);
							agent2.SetDefaultGoal("Guard");
							agent2.startingAngle = 270;
							agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(47.56f, 47.45f, 0f), null, "Slave");
							agent2.SetDefaultGoal("Guard");
							agent2.startingAngle = 270;
						}
					}
					else if (num <= 3007604652U)
					{
						if (num != 2203525375U)
						{
							if (num != 2714643965U)
							{
								if (num == 3007604652U)
								{
									if (text == "Bartender")
									{
										agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(43.715f, 47.106f, 0f), null, unlock.unlockName);
										agent2.SetDefaultGoal("Guard");
										agent2.startingAngle = 270;
									}
								}
							}
							else if (text == "Bouncer")
							{
								agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(49.11f, 52.72f, 0f), null, unlock.unlockName);
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 0;
								agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(49.11f, 53.72f, 0f), null, "Musician");
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 270;
							}
						}
						else if (text == "Zombie")
						{
							agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(55.68f, 42.86f, 0f), null, unlock.unlockName);
							agent2.SetDefaultGoal("Guard");
							agent2.startingAngle = 270;
						}
					}
					else if (num <= 3515770382U)
					{
						if (num != 3045026972U)
						{
							if (num == 3515770382U)
							{
								if (text == "Guard")
								{
									agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(64.96f, 60.23f, 0f), null, unlock.unlockName);
									agent2.SetDefaultGoal("Guard");
									agent2.startingAngle = 0;
								}
							}
						}
						else if (text == "Werewolf")
						{
							agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(60.8f, 43.5033f, 0f), null, "WerewolfB");
							agent2.SetDefaultGoal("Guard");
							agent2.startingAngle = 270;
						}
					}
					else if (num != 3705551377U)
					{
						if (num == 3843132479U)
						{
							if (text == "Wrestler")
							{
								agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(62.108f, 43.5033f, 0f), null, unlock.unlockName);
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 270;
							}
						}
					}
					else if (text == "Scientist")
					{
						agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(44f, 52f, 0f), null, unlock.unlockName);
						agent2.extraVar = 12;
						agent2.SetDefaultGoal("CuriousObject");
						agent2.relationships.SetupInterests();
						agent2.startingAngle = 270;
						this.gc.quests.CreateQuestMarker(agent2, null, "HomeBaseMarker", "SetSeedMarker");
					}
				}
			}
			if (agent2 != null)
			{
				base.StartCoroutine(this.ColorCorrectAgent(agent2));
			}
		}
	}

	private IEnumerator ColorCorrectAgent(Agent newAgent)
	{
		yield return new WaitForSeconds(0.1f);
		newAgent.objectSprite.SetRenderer("Off");
		yield break;
	}

	public void SpawnEmployedAgents()
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 6; i < 30; i++)
			{
				if (this.gc.sessionData.filled[i])
				{
					if (!this.gc.multiplayerMode)
					{
						Agent agent = null;
						if (this.gc.sessionData.employerNum[i] == 1)
						{
							agent = this.gc.playerAgent;
						}
						else if (this.gc.sessionData.employerNum[i] == 2)
						{
							agent = this.gc.playerAgent2;
						}
						else if (this.gc.sessionData.employerNum[i] == 3)
						{
							agent = this.gc.playerAgent3;
						}
						else if (this.gc.sessionData.employerNum[i] == 4)
						{
							agent = this.gc.playerAgent4;
						}
						base.StartCoroutine(this.SpawnEmployedAgent(agent, i));
					}
					else
					{
						base.StartCoroutine(this.SpawnEmployedAgentMult(i));
					}
				}
			}
		}
		if (this.gc.levelType != "HomeBase")
		{
			if (!this.gc.multiplayerMode)
			{
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					Agent agent2 = this.gc.playerAgentList[j];
					if (!agent2.ghost)
					{
						if (agent2.statusEffects.hasTrait("StartWithFollowers"))
						{
							int num = 1;
							base.StartCoroutine(this.SpawnStartingFollowers(agent2, num, false, false));
						}
						else if (agent2.statusEffects.hasTrait("StartWithFollowers2"))
						{
							int num = 2;
							base.StartCoroutine(this.SpawnStartingFollowers(agent2, num, false, false));
						}
					}
					if (agent2.statusEffects.hasTrait("Bodyguard") && (this.gc.sessionDataBig.curLevelActual == 1 || this.gc.challenges.Contains("NewCharacterEveryLevel")))
					{
						int num = 1;
						base.StartCoroutine(this.SpawnStartingFollowers(agent2, num, true, false));
					}
					if (agent2.statusEffects.hasSpecialAbility("MechTransform"))
					{
						int num = 1;
						base.StartCoroutine(this.SpawnStartingFollowers(agent2, num, false, true));
					}
				}
				return;
			}
			if (!this.gc.playerAgent.ghost)
			{
				if (this.gc.playerAgent.statusEffects.hasTrait("StartWithFollowers"))
				{
					this.gc.playerAgent.objectMult.StartWithFollowers();
				}
				else if (this.gc.playerAgent.statusEffects.hasTrait("StartWithFollowers2"))
				{
					this.gc.playerAgent.objectMult.StartWithFollowers2();
				}
			}
			if (this.gc.playerAgent.statusEffects.hasTrait("Bodyguard") && this.gc.sessionDataBig.curLevelActual == 1)
			{
				this.gc.playerAgent.objectMult.StartWithFollowersBodyguard();
			}
			if (this.gc.playerAgent.statusEffects.hasSpecialAbility("MechTransform"))
			{
				this.gc.playerAgent.objectMult.StartWithFollowersMech();
			}
		}
	}

	public IEnumerator SpawnEmployedAgentMult(int i)
	{
		Agent employer = null;
		do
		{
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				if (this.gc.sessionData.employerNum[i] == this.gc.playerAgentList[j].playerColor)
				{
					employer = this.gc.playerAgentList[j];
				}
			}
			yield return null;
		}
		while (!this.gc.loadComplete && employer == null);
		base.StartCoroutine(this.SpawnEmployedAgent(employer, i));
		yield break;
	}

	public IEnumerator SpawnEmployedAgent(Agent employer, int i)
	{
		if (employer != null)
		{
			if (this.gc.multiplayerMode && !employer.localPlayer)
			{
				while (!employer.readyToEnterLevel)
				{
					yield return null;
				}
			}
			Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(employer.tr.position, employer, 0.96f, 1.8f, true, false), employer, this.gc.sessionData.agentName[i], i);
			agent.npcFromPreviousLevel = i;
			agent.agentHitboxScript.StartCoroutine(agent.agentHitboxScript.SetupFeaturesLate());
			agent.canGoBetweenLevels = true;
			bool flag = false;
			if (this.gc.sessionData.equippedArmorHead[i] != null && this.gc.sessionData.equippedArmorHead[i].invItemName == "SlaveHelmet")
			{
				agent.agentInteractions.GetSlave(agent, employer);
				flag = true;
				agent.mutinous = this.gc.sessionData.mutinous[i];
				if (agent.mutinous)
				{
					agent.agentInteractions.MutinousTimer(agent);
				}
			}
			if (!flag)
			{
				string agentName = agent.agentName;
				if (agentName != null)
				{
					if (agentName == "Gorilla")
					{
						agent.agentInteractions.HireAsProtection(agent, employer);
						goto IL_01F8;
					}
					if (agentName == "Slave")
					{
						agent.agentInteractions.GetSlave(agent, employer);
						goto IL_01F8;
					}
				}
				agent.agentInteractions.HireUnofficially(agent, employer);
			}
		}
		IL_01F8:
		yield break;
	}

	public IEnumerator SpawnStartingFollowers(Agent myAgent, int newFollowers, bool bodyguardSpawn, bool mechSpawn)
	{
		if (this.gc.levelEditing)
		{
			yield break;
		}
		if (this.gc.multiplayerMode && !myAgent.localPlayer && myAgent != null)
		{
			while (!myAgent.readyToEnterLevel)
			{
				yield return null;
			}
		}
		if (myAgent != null)
		{
			int i = 0;
			while (i < newFollowers)
			{
				string text = myAgent.agentName;
				if (bodyguardSpawn)
				{
					text = "Musician";
				}
				else if (mechSpawn)
				{
					text = "MechEmpty";
				}
				Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(myAgent.tr.position, myAgent, 0.96f, 1.8f, true, false), myAgent, text, "", myAgent);
				if (mechSpawn)
				{
					agent.SpawnNewMapMarker();
					agent.mechTiedToPlayer = myAgent.isPlayer;
					try
					{
						if (this.gc.sessionData.mechHealth[myAgent.isPlayer] != 0)
						{
							agent.health = (float)this.gc.sessionData.mechHealth[myAgent.isPlayer];
						}
						goto IL_0215;
					}
					catch
					{
						goto IL_0215;
					}
					goto IL_018B;
				}
				goto IL_018B;
				IL_0215:
				if (bodyguardSpawn)
				{
					agent.oma.bodyGuarded = true;
					agent.wontFlee = true;
					agent.SpawnNewMapMarker();
				}
				i++;
				continue;
				IL_018B:
				agent.agentInteractions.HireUnofficially(agent, myAgent);
				agent.canGoBetweenLevels = true;
				agent.inventory.DontPlayPickupSounds(true);
				agent.inventory.AddRandWeapon();
				agent.inventory.DontPlayPickupSounds(false);
				if (agent.statusEffects.hasTrait("MoneyAtLevelStart") || agent.statusEffects.hasTrait("MoneyAtLevelStart2"))
				{
					agent.AddMoneyAtPlayerStart();
				}
				if (agent.statusEffects.hasStatusEffect("Revenue"))
				{
					agent.AddRevenueAtPlayerStart();
					goto IL_0215;
				}
				goto IL_0215;
			}
		}
		yield break;
	}

	public IEnumerator SpawnEmployedAgentsWait()
	{
		while (this.gc.playerAgentList.Count != this.gc.networkManagerB.FindNumPlayers())
		{
			yield return null;
		}
		this.SpawnEmployedAgents();
		yield break;
	}

	private void CreateInitialMap()
	{
		this.levelSizeMax = 30;
		this.levelSizeAxis = 10;
		if (this.gc.customLevel && !this.gc.customRandomLevel)
		{
			int num = 0;
			foreach (LevelEditorTileChunk levelEditorTileChunk in this.customLevel.chunkTiles)
			{
				if (levelEditorTileChunk.tileFilled)
				{
					num++;
					this.levelSize++;
					int num2 = (int)levelEditorTileChunk.posX;
					int num3 = (int)(9f - levelEditorTileChunk.posY);
					if (levelEditorTileChunk.tileName == "Randomized11" || levelEditorTileChunk.tileName == "Randomized12" || levelEditorTileChunk.tileName == "Randomized22")
					{
						this.mapChunkArray[num2, num3].randomTile = true;
						this.mapChunkArray[num2, num3].customLevelChunk = false;
					}
					else if (levelEditorTileChunk.tileName == "Empty11" || levelEditorTileChunk.tileName == "Empty12" || levelEditorTileChunk.tileName == "Empty22")
					{
						this.mapChunkArray[num2, num3].randomTile = false;
						this.mapChunkArray[num2, num3].customLevelChunk = false;
					}
					else
					{
						this.mapChunkArray[num2, num3].randomTile = false;
						this.mapChunkArray[num2, num3].customLevelChunk = true;
					}
					this.mapChunkArray[num2, num3].chunkID = num;
					this.mapChunkArray[num2, num3].chunkMainTile = levelEditorTileChunk.chunkMainTile;
					this.mapChunkArray[num2, num3].specificQuest = levelEditorTileChunk.specificQuest;
					this.mapChunkArray[num2, num3].chunkName = levelEditorTileChunk.tileName;
					this.mapChunkArray[num2, num3].chunkShape = levelEditorTileChunk.chunkShape;
					if (levelEditorTileChunk.directionX == 0)
					{
						this.mapChunkArray[num2, num3].chunkDirX = "Normal";
					}
					else
					{
						this.mapChunkArray[num2, num3].chunkDirX = "Reverse";
					}
					if (levelEditorTileChunk.directionY == 0)
					{
						this.mapChunkArray[num2, num3].chunkDirY = "Normal";
					}
					else
					{
						this.mapChunkArray[num2, num3].chunkDirY = "Reverse";
					}
					this.mapChunkArray[num2, num3].chunkRotate = levelEditorTileChunk.rotation;
					Debug.Log(string.Concat(new string[]
					{
						"Fill Custom Level Tile: ",
						this.mapChunkArray[num2, num3].chunkName,
						" - ",
						levelEditorTileChunk.directionX.ToString(),
						" - ",
						this.mapChunkArray[num2, num3].chunkDirX,
						" - ",
						levelEditorTileChunk.rotation.ToString()
					}));
				}
			}
			for (int i = 0; i < this.levelSizeAxis; i++)
			{
				for (int j = 0; j < this.levelSizeAxis; j++)
				{
					if (this.mapChunkArray[i, j].chunkID != 0)
					{
						if (i > 0)
						{
							if (this.mapChunkArray[i - 1, j].chunkID != 0)
							{
								this.mapChunkArray[i, j].exitW = true;
							}
							else
							{
								this.mapChunkArray[i, j].exitW = false;
							}
						}
						else
						{
							this.mapChunkArray[i, j].exitW = false;
						}
						if (i < this.levelSizeAxis - 1)
						{
							if (this.mapChunkArray[i + 1, j].chunkID != 0)
							{
								this.mapChunkArray[i, j].exitE = true;
							}
							else
							{
								this.mapChunkArray[i, j].exitE = false;
							}
						}
						else
						{
							this.mapChunkArray[i, j].exitE = false;
						}
						if (j > 0)
						{
							if (this.mapChunkArray[i, j - 1].chunkID != 0)
							{
								this.mapChunkArray[i, j].exitN = true;
							}
							else
							{
								this.mapChunkArray[i, j].exitN = false;
							}
						}
						else
						{
							this.mapChunkArray[i, j].exitN = false;
						}
						if (j < this.levelSizeAxis - 1)
						{
							if (this.mapChunkArray[i, j + 1].chunkID != 0)
							{
								this.mapChunkArray[i, j].exitS = true;
							}
							else
							{
								this.mapChunkArray[i, j].exitS = false;
							}
						}
						else
						{
							this.mapChunkArray[i, j].exitS = false;
						}
					}
				}
			}
			Debug.Log("LEVEL SIZE: " + num.ToString());
			switch (this.gc.sessionDataBig.curLevelEndless)
			{
			case 1:
				this.levelSizeMax = 20;
				this.gc.quests.questTriesTotal = 2;
				break;
			case 2:
				this.levelSizeMax = 30;
				this.gc.quests.questTriesTotal = 4;
				break;
			case 3:
				this.levelSizeMax = 24;
				this.gc.quests.questTriesTotal = 2;
				break;
			case 4:
				this.levelSizeMax = 20;
				this.gc.quests.questTriesTotal = 2;
				break;
			case 5:
				this.levelSizeMax = 30;
				this.gc.quests.questTriesTotal = 4;
				break;
			case 6:
				this.levelSizeMax = 24;
				this.gc.quests.questTriesTotal = 2;
				break;
			case 7:
				this.levelSizeMax = 20;
				this.gc.quests.questTriesTotal = 2;
				break;
			case 8:
				this.levelSizeMax = 30;
				this.gc.quests.questTriesTotal = 4;
				break;
			case 9:
				this.levelSizeMax = 24;
				this.gc.quests.questTriesTotal = 2;
				break;
			case 10:
				this.levelSizeMax = 20;
				this.gc.quests.questTriesTotal = 2;
				break;
			case 11:
				this.levelSizeMax = 30;
				this.gc.quests.questTriesTotal = 4;
				break;
			case 12:
				this.levelSizeMax = 24;
				this.gc.quests.questTriesTotal = 3;
				break;
			case 13:
				this.levelSizeMax = 20;
				this.gc.quests.questTriesTotal = 2;
				break;
			case 14:
				this.levelSizeMax = 30;
				this.gc.quests.questTriesTotal = 4;
				break;
			case 15:
				this.levelSizeMax = 24;
				this.gc.quests.questTriesTotal = 3;
				break;
			case 16:
				this.levelSizeMax = 30;
				break;
			}
			if (this.gc.fourPlayerMode && this.gc.quests.questTriesTotal < 3)
			{
				this.gc.quests.questTriesTotal = 3;
			}
			if (!this.customLevel.randomizeQuests)
			{
				this.gc.quests.questTriesTotal = 4;
				return;
			}
		}
		else if (this.gc.levelShape == 0)
		{
			if (!this.quickGame)
			{
				switch (this.gc.sessionDataBig.curLevelEndless)
				{
				case 1:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 2:
					this.levelSizeMax = 30;
					this.gc.quests.questTriesTotal = 4;
					break;
				case 3:
					this.levelSizeMax = 24;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 4:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 5:
					this.levelSizeMax = 30;
					this.gc.quests.questTriesTotal = 4;
					break;
				case 6:
					this.levelSizeMax = 24;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 7:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 8:
					this.levelSizeMax = 30;
					this.gc.quests.questTriesTotal = 4;
					break;
				case 9:
					this.levelSizeMax = 24;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 10:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 11:
					this.levelSizeMax = 30;
					this.gc.quests.questTriesTotal = 4;
					break;
				case 12:
					this.levelSizeMax = 24;
					this.gc.quests.questTriesTotal = 3;
					break;
				case 13:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 14:
					this.levelSizeMax = 30;
					this.gc.quests.questTriesTotal = 4;
					break;
				case 15:
					this.levelSizeMax = 24;
					this.gc.quests.questTriesTotal = 3;
					break;
				case 16:
					this.levelSizeMax = 30;
					break;
				}
			}
			else if (this.quickGame)
			{
				switch (this.gc.sessionDataBig.curLevelEndless)
				{
				case 1:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 2:
					this.levelSizeMax = 30;
					this.gc.quests.questTriesTotal = 4;
					break;
				case 3:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 4:
					this.levelSizeMax = 24;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 5:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 6:
					this.levelSizeMax = 30;
					this.gc.quests.questTriesTotal = 4;
					break;
				case 7:
					this.levelSizeMax = 20;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 8:
					this.levelSizeMax = 24;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 9:
					this.levelSizeMax = 30;
					this.gc.quests.questTriesTotal = 4;
					break;
				case 10:
					this.levelSizeMax = 24;
					this.gc.quests.questTriesTotal = 2;
					break;
				case 11:
					this.levelSizeMax = 30;
					break;
				}
			}
			if (this.gc.levelTheme == 2 && this.levelSizeMax < 24)
			{
				this.levelSizeMax = 24;
			}
			if (this.gc.levelTheme == 3)
			{
				if (this.levelSizeMax == 20)
				{
					this.levelSizeMax = 40;
				}
				else if (this.levelSizeMax == 30)
				{
					this.levelSizeMax = 50;
				}
				else if (this.levelSizeMax == 24)
				{
					this.levelSizeMax = 44;
				}
			}
			if (this.gc.levelTheme == 4)
			{
				if (this.levelSizeMax == 20)
				{
					this.levelSizeMax = 30;
				}
				else if (this.levelSizeMax == 30)
				{
					this.levelSizeMax = 40;
				}
				else if (this.levelSizeMax == 24)
				{
					this.levelSizeMax = 34;
				}
			}
			if (this.gc.levelTheme == 5)
			{
				this.levelSizeMax = 30;
			}
			if (this.gc.oneTimeVersion)
			{
				if (this.gc.levelTheme == 3)
				{
					this.levelSizeMax = 50;
				}
				else
				{
					this.levelSizeMax = 30;
				}
				this.gc.quests.questTriesTotal = 4;
			}
			if (this.gc.arcadeMode && this.gc.quests.questTriesTotal == 4)
			{
				this.gc.quests.questTriesTotal = 3;
			}
			if (this.gc.fourPlayerMode && this.gc.quests.questTriesTotal < 3)
			{
				this.gc.quests.questTriesTotal = 3;
			}
			if (this.squareMap)
			{
				this.mapChunkArray[2, 2].chunkID = 1;
				this.mapChunkArray[3, 2].chunkID = 2;
				this.mapChunkArray[4, 2].chunkID = 3;
				this.mapChunkArray[5, 2].chunkID = 4;
				this.mapChunkArray[6, 2].chunkID = 5;
				this.mapChunkArray[7, 2].chunkID = 6;
				this.levelNorth = 2;
				this.levelSouth = 2;
				this.levelEast = 2;
				this.levelWest = 2;
				this.levelSize = 6;
			}
			else
			{
				this.mapChunkArray[5, 5].chunkID = 1;
				this.levelSize++;
			}
			int num4 = global::UnityEngine.Random.Range(3, 7);
			int num5 = global::UnityEngine.Random.Range(3, 7);
			if (this.gc.levelTheme == 3)
			{
				for (int k = 0; k < 10; k++)
				{
					int num6 = k;
					int num7 = num4;
					MapChunk mapChunk = this.mapChunkArray[num6, num7];
					mapChunk.chunkID = this.levelSize + 1;
					if (k == 0)
					{
						mapChunk.special = "CanalEndW";
					}
					else if (k == 9)
					{
						mapChunk.special = "CanalEndE";
					}
					else
					{
						mapChunk.special = "Canal";
					}
					if (num7 > 5)
					{
						this.levelSouth = num7;
					}
					else if (num7 < 5)
					{
						this.levelNorth = num7;
					}
					if (num7 != 9)
					{
						this.mapChunkArray[num6, num7].exitN = true;
						this.mapChunkArray[num6, num7 + 1].exitS = true;
					}
					if (num7 != 0)
					{
						this.mapChunkArray[num6, num7].exitS = true;
						this.mapChunkArray[num6, num7 - 1].exitN = true;
					}
					if (num6 != 9)
					{
						this.mapChunkArray[num6, num7].exitE = true;
						this.mapChunkArray[num6 + 1, num7].exitW = true;
					}
					if (num6 != 0)
					{
						this.mapChunkArray[num6, num7].exitW = true;
						this.mapChunkArray[num6 - 1, num7].exitE = true;
					}
					this.levelSize++;
				}
				for (int l = 0; l < 10; l++)
				{
					int num8 = num5;
					int num9 = l;
					MapChunk mapChunk2 = this.mapChunkArray[num8, num9];
					mapChunk2.chunkID = this.levelSize + 1;
					if (l == num4)
					{
						mapChunk2.special = "CanalCross";
					}
					else if (l == 0)
					{
						mapChunk2.special = "CanalEndN";
					}
					else if (l == 9)
					{
						mapChunk2.special = "CanalEndS";
					}
					else
					{
						mapChunk2.special = "CanalNS";
					}
					if (num8 > 5)
					{
						this.levelEast = num8;
					}
					else if (num8 < 5)
					{
						this.levelWest = num8;
					}
					if (num9 != 9)
					{
						this.mapChunkArray[num8, num9].exitN = true;
						this.mapChunkArray[num8, num9 + 1].exitS = true;
					}
					if (num9 != 0)
					{
						this.mapChunkArray[num8, num9].exitS = true;
						this.mapChunkArray[num8, num9 - 1].exitN = true;
					}
					if (num8 != 9)
					{
						this.mapChunkArray[num8, num9].exitE = true;
						this.mapChunkArray[num8 + 1, num9].exitW = true;
					}
					if (num8 != 0)
					{
						this.mapChunkArray[num8, num9].exitW = true;
						this.mapChunkArray[num8 - 1, num9].exitE = true;
					}
					this.levelSize++;
				}
			}
			Debug.Log("LEVEL SIZE: " + this.levelSizeMax.ToString());
			if (this.squareMap)
			{
				for (int m = 2; m < 8; m++)
				{
					for (int n = 2; n < 7; n++)
					{
						string text = "S";
						if (this.PlaceChunk(text, m, n))
						{
							this.levelSize++;
							this.mapChunkArray[m, n];
						}
					}
				}
			}
			else
			{
				int num10 = 0;
				while (this.levelSize < this.levelSizeMax)
				{
					int num11 = global::UnityEngine.Random.Range(1, 9);
					int num12 = global::UnityEngine.Random.Range(1, 9);
					string text2 = this.gc.Choose<string>("N", "S", new string[] { "E", "W" });
					if (this.PlaceChunk(text2, num11, num12))
					{
						this.levelSize++;
						num10 = 0;
						this.mapChunkArray[num11, num12];
					}
					else
					{
						num10++;
					}
				}
			}
			if (this.levelNorth == 0)
			{
				this.levelNorth = 1;
			}
			if (this.levelSouth == 9)
			{
				this.levelSouth = 8;
			}
			bool flag = false;
			bool flag2 = false;
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			List<int> list4 = new List<int>();
			for (int num13 = 1; num13 < this.levelSizeMax + 1; num13++)
			{
				for (int num14 = 0; num14 < this.levelSizeAxis; num14++)
				{
					for (int num15 = 0; num15 < this.levelSizeAxis; num15++)
					{
						if (this.mapChunkArray[num14, num15].chunkID == num13 && (this.gc.levelTheme != 3 || num5 != num14))
						{
							if (num15 == this.levelNorth && !flag2)
							{
								list3.Add(num14);
								list4.Add(num15);
							}
							else if (num15 == this.levelSouth && !flag)
							{
								list.Add(num14);
								list2.Add(num15);
							}
						}
					}
				}
			}
			if (!this.LevelContainsMayor())
			{
				int num16 = global::UnityEngine.Random.Range(0, list3.Count);
				this.mapChunkArray[list3[num16], list4[num16]].exitN = true;
				MapChunk mapChunk3 = this.mapChunkArray[list3[num16], list4[num16] - 1];
				mapChunk3.chunkID = this.levelSize + 1;
				mapChunk3.exitS = true;
				mapChunk3.special = "LevelEnd";
				this.levelSize++;
			}
			int num17 = global::UnityEngine.Random.Range(0, list.Count);
			this.mapChunkArray[list[num17], list2[num17]].exitS = true;
			MapChunk mapChunk4 = this.mapChunkArray[list[num17], list2[num17] + 1];
			mapChunk4.chunkID = this.levelSize + 1;
			mapChunk4.exitN = true;
			mapChunk4.special = "LevelStart";
			this.levelSize++;
			if (this.gc.levelTheme == 3)
			{
				int num18 = -1;
				int num19 = -10;
				int num20 = 0;
				for (int num21 = 0; num21 < 2; num21++)
				{
					do
					{
						int num22 = global::UnityEngine.Random.Range(0, 10);
						if (this.mapChunkArray[num22, num4 - 1].chunkID != 0 && this.mapChunkArray[num22, num4 + 1].chunkID != 0 && Mathf.Abs(num22 - num19) > 2 && this.mapChunkArray[num22, num4].special == "Canal")
						{
							num18 = num22;
						}
						num20++;
					}
					while (num18 == -1 && num20 < 100);
					if (num18 == -1)
					{
						num20 = 0;
						do
						{
							int num23 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num23, num4 - 1].chunkID != 0 && Mathf.Abs(num23 - num19) > 2 && this.mapChunkArray[num23, num4].special == "Canal")
							{
								num18 = num23;
							}
							num20++;
						}
						while (num18 == -1 && num20 < 100);
					}
					if (num18 == -1)
					{
						num20 = 0;
						do
						{
							int num24 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num24, num4 + 1].chunkID != 0 && Mathf.Abs(num24 - num19) > 2 && this.mapChunkArray[num24, num4].special == "Canal")
							{
								num18 = num24;
							}
							num20++;
						}
						while (num18 == -1 && num20 < 100);
					}
					if (num18 == -1)
					{
						num20 = 0;
						do
						{
							int num25 = global::UnityEngine.Random.Range(0, 10);
							if (Mathf.Abs(num25 - num19) > 2 && this.mapChunkArray[num25, num4].special == "Canal")
							{
								num18 = num25;
							}
							num20++;
						}
						while (num18 == -1 && num20 < 100);
					}
					if (num18 != -1)
					{
						this.mapChunkArray[num18, num4].special = "CanalBridge";
					}
					if (num19 == -10)
					{
						num19 = num18;
					}
					num18 = -1;
					num20 = 0;
				}
				int num26 = -1;
				int num27 = -10;
				num20 = 0;
				for (int num28 = 0; num28 < 2; num28++)
				{
					do
					{
						int num29 = global::UnityEngine.Random.Range(0, 10);
						if (this.mapChunkArray[num5 - 1, num29].chunkID != 0 && this.mapChunkArray[num5 + 1, num29].chunkID != 0 && Mathf.Abs(num29 - num27) > 2 && this.mapChunkArray[num5, num29].special == "CanalNS")
						{
							num26 = num29;
						}
						num20++;
					}
					while (num26 == -1 && num20 < 100);
					if (num26 == -1)
					{
						num20 = 0;
						do
						{
							int num30 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num5 - 1, num30].chunkID != 0 && Mathf.Abs(num30 - num27) > 2 && this.mapChunkArray[num5, num30].special == "CanalNS")
							{
								num26 = num30;
							}
							num20++;
						}
						while (num26 == -1 && num20 < 100);
					}
					if (num26 == -1)
					{
						num20 = 0;
						do
						{
							int num31 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num5 + 1, num31].chunkID != 0 && Mathf.Abs(num31 - num27) > 2 && this.mapChunkArray[num5, num31].special == "CanalNS")
							{
								num26 = num31;
							}
							num20++;
						}
						while (num26 == -1 && num20 < 100);
					}
					if (num26 == -1)
					{
						num20 = 0;
						do
						{
							int num32 = global::UnityEngine.Random.Range(0, 10);
							if (Mathf.Abs(num32 - num27) > 2 && this.mapChunkArray[num5, num32].special == "CanalNS")
							{
								num26 = num32;
							}
							num20++;
						}
						while (num26 == -1 && num20 < 100);
					}
					if (num26 != -1)
					{
						this.mapChunkArray[num5, num26].special = "CanalBridgeNS";
					}
					if (num27 == -10)
					{
						num27 = num26;
					}
					num26 = -1;
					num20 = 0;
				}
				return;
			}
		}
		else if (this.gc.levelShape == 2)
		{
			bool flag3 = false;
			while (!flag3)
			{
				this.mapChunkArray = new MapChunk[this.levelSizeAxis, this.levelSizeAxis];
				for (int num33 = 0; num33 < this.levelSizeAxis; num33++)
				{
					for (int num34 = 0; num34 < this.levelSizeAxis; num34++)
					{
						this.mapChunkArray[num33, num34] = new MapChunk();
					}
				}
				int num35 = 5;
				int num36 = 9;
				int num37 = 0;
				this.levelSize = 0;
				this.mapChunkArray[num35, num36].chunkID = 1;
				this.mapChunkArray[num35, num36].exitN = true;
				this.mapChunkArray[num35, num36].special = "LevelStart";
				this.levelSize++;
				while (this.levelSize < this.levelSizeMax && num37 < 100 && !flag3)
				{
					num37++;
					string text3 = this.gc.Choose<string>("N", "N", new string[] { "S", "E", "E", "W", "W" });
					if (this.levelSize == 1)
					{
						text3 = "N";
					}
					if (text3 == "N" && num36 == 1)
					{
						flag3 = true;
					}
					if (!flag3 && this.PlaceChunk(text3, num35, num36))
					{
						if (text3 == "N")
						{
							num36--;
						}
						else if (text3 == "S")
						{
							num36++;
						}
						else if (text3 == "E")
						{
							num35++;
						}
						else if (text3 == "W")
						{
							num35--;
						}
						this.levelSize++;
					}
				}
			}
			bool flag4 = false;
			int num38 = this.levelSize + 1;
			for (int num39 = 1; num39 < this.levelSizeMax + 1; num39++)
			{
				for (int num40 = 0; num40 < this.levelSizeAxis; num40++)
				{
					for (int num41 = 0; num41 < this.levelSizeAxis; num41++)
					{
						if (this.mapChunkArray[num40, num41].chunkID == num39 && this.mapChunkArray[num40, num41].chunkID == this.levelSize && !flag4)
						{
							this.mapChunkArray[num40, num41].exitN = true;
							this.mapChunkArray[num40, num41 - 1].chunkID = this.levelSize + 1;
							this.mapChunkArray[num40, num41 - 1].exitS = true;
							this.mapChunkArray[num40, num41 - 1].special = "LevelEnd";
							num38 = this.levelSize + 1;
							this.levelSize++;
							flag4 = true;
						}
					}
				}
			}
			int num42 = -1;
			int num43 = -1;
			int num44 = -1;
			int num45 = -1;
			int num46 = -1;
			int num47 = -1;
			bool flag5;
			int num48;
			do
			{
				flag5 = true;
				num48 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 3 });
				if (num48 == 2)
				{
					num42 = this.levelSize / 2 + global::UnityEngine.Random.Range(-3, 4);
				}
				else if (num48 == 3)
				{
					num42 = this.levelSize / 3 + global::UnityEngine.Random.Range(-2, 3);
					num43 = this.levelSize * 2 / 3 + global::UnityEngine.Random.Range(-2, 3);
					if (Mathf.Abs(num42 - num43) < 3)
					{
						flag5 = false;
					}
				}
			}
			while (!flag5);
			if (num42 != -1)
			{
				num44 = global::UnityEngine.Random.Range(2, num42);
				num46 = global::UnityEngine.Random.Range(2, num42);
				if (num46 == num44)
				{
					num46 = -1;
				}
			}
			if (num43 != -1)
			{
				num45 = global::UnityEngine.Random.Range(num42 + 1, num43);
				num47 = global::UnityEngine.Random.Range(num42 + 1, num43);
				if (num47 == num45)
				{
					num47 = -1;
				}
			}
			int num49;
			int num50;
			if (num43 != -1)
			{
				num49 = global::UnityEngine.Random.Range(num43 + 1, num38);
				num50 = global::UnityEngine.Random.Range(num43 + 1, num38);
				if (num50 == num49)
				{
					num50 = -1;
				}
			}
			else if (num42 != -1)
			{
				num49 = global::UnityEngine.Random.Range(num42 + 1, num38);
				num50 = global::UnityEngine.Random.Range(num42 + 1, num38);
				if (num50 == num49)
				{
					num50 = -1;
				}
			}
			else
			{
				num49 = global::UnityEngine.Random.Range(2, num38);
				num50 = global::UnityEngine.Random.Range(2, num38);
				if (num50 == num49)
				{
					num50 = -1;
				}
			}
			Debug.Log(string.Concat(new string[]
			{
				"Num Sectors: ",
				num48.ToString(),
				" - Door 1: ",
				num42.ToString(),
				" - Door 2: ",
				num43.ToString(),
				" - End: ",
				num38.ToString(),
				" - Branch 1: ",
				num44.ToString(),
				" - Branch 2: ",
				num45.ToString(),
				" - Branch 3: ",
				num49.ToString(),
				" - Branch 4: ",
				num46.ToString(),
				" - Branch 5: ",
				num47.ToString(),
				" - Branch 6: ",
				num50.ToString()
			}));
			for (int num51 = 0; num51 < this.levelSizeAxis; num51++)
			{
				for (int num52 = 0; num52 < this.levelSizeAxis; num52++)
				{
					if (this.mapChunkArray[num51, num52].chunkID < num42 && this.mapChunkArray[num51, num52].chunkID != 0)
					{
						this.mapChunkArray[num51, num52].sector = 1;
					}
					else if (this.mapChunkArray[num51, num52].chunkID > num42 && this.mapChunkArray[num51, num52].chunkID < num43 && this.mapChunkArray[num51, num52].chunkID != 0)
					{
						this.mapChunkArray[num51, num52].sector = 2;
					}
					else if (this.mapChunkArray[num51, num52].chunkID > num42 && this.mapChunkArray[num51, num52].chunkID > num43 && this.mapChunkArray[num51, num52].chunkID < num38 && this.mapChunkArray[num51, num52].chunkID != 0)
					{
						this.mapChunkArray[num51, num52].sector = 3;
					}
					else if (this.mapChunkArray[num51, num52].chunkID == num42)
					{
						this.mapChunkArray[num51, num52].sector = 1;
						this.mapChunkArray[num51, num52].functionType = "Door";
					}
					else if (this.mapChunkArray[num51, num52].chunkID == num43)
					{
						this.mapChunkArray[num51, num52].sector = 2;
						this.mapChunkArray[num51, num52].functionType = "Door";
					}
					else if (this.mapChunkArray[num51, num52].chunkID == num38)
					{
						this.mapChunkArray[num51, num52].sector = 3;
					}
				}
			}
			for (int num53 = 0; num53 < this.levelSizeAxis; num53++)
			{
				for (int num54 = 0; num54 < this.levelSizeAxis; num54++)
				{
					if (this.mapChunkArray[num53, num54].chunkID == num44 || this.mapChunkArray[num53, num54].chunkID == num45 || this.mapChunkArray[num53, num54].chunkID == num49 || this.mapChunkArray[num53, num54].chunkID == num46 || this.mapChunkArray[num53, num54].chunkID == num47 || this.mapChunkArray[num53, num54].chunkID == num50)
					{
						int num55 = 0;
						int num37 = 0;
						int num35 = num53;
						int num36 = num54;
						bool flag6 = false;
						int num56 = global::UnityEngine.Random.Range(1, 5);
						while (num55 < num56 && num37 < 100)
						{
							num37++;
							string text4 = this.gc.Choose<string>("N", "S", new string[] { "E", "W" });
							if (this.PlaceChunk(text4, num35, num36))
							{
								if (text4 == "N")
								{
									num36--;
								}
								else if (text4 == "S")
								{
									num36++;
								}
								else if (text4 == "E")
								{
									num35++;
								}
								else if (text4 == "W")
								{
									num35--;
								}
								num55++;
								this.levelSize++;
								if (this.mapChunkArray[num53, num54].chunkID == num44 || this.mapChunkArray[num53, num54].chunkID == num46)
								{
									this.mapChunkArray[num35, num36].sector = 1;
								}
								else if (this.mapChunkArray[num53, num54].chunkID == num45 || this.mapChunkArray[num53, num54].chunkID == num47)
								{
									this.mapChunkArray[num35, num36].sector = 2;
								}
								else if (this.mapChunkArray[num53, num54].chunkID == num49 || this.mapChunkArray[num53, num54].chunkID == num50)
								{
									this.mapChunkArray[num35, num36].sector = 3;
								}
								if (num55 == num56)
								{
									this.PlaceKeyOrTreasure(num55, flag6, num35, num36);
								}
							}
						}
						if (num55 == 0)
						{
							if (this.mapChunkArray[num53, num54].chunkID == num44)
							{
								num44 = -1;
							}
							if (this.mapChunkArray[num53, num54].chunkID == num45)
							{
								num45 = -1;
							}
							if (this.mapChunkArray[num53, num54].chunkID == num49)
							{
								num49 = -1;
							}
							if (this.mapChunkArray[num53, num54].chunkID == num46)
							{
								num46 = -1;
							}
							if (this.mapChunkArray[num53, num54].chunkID == num47)
							{
								num47 = -1;
							}
							if (this.mapChunkArray[num53, num54].chunkID == num50)
							{
								num50 = -1;
							}
						}
						else if (num37 == 100)
						{
							this.PlaceKeyOrTreasure(num55, flag6, num35, num36);
						}
					}
				}
			}
			for (int num57 = 0; num57 < this.levelSizeAxis; num57++)
			{
				for (int num58 = 0; num58 < this.levelSizeAxis; num58++)
				{
					if (!this.placedKey1 && this.mapChunkArray[num57, num58].chunkID == num42)
					{
						this.mapChunkArray[num57, num58].functionType = "";
					}
					if (!this.placedKey2 && this.mapChunkArray[num57, num58].chunkID == num43)
					{
						this.mapChunkArray[num57, num58].functionType = "";
					}
					if (!this.placedKey3)
					{
						int chunkID = this.mapChunkArray[num57, num58].chunkID;
					}
				}
			}
		}
	}

	public bool PlaceChunk(string chunkExit, int chunkX, int chunkY)
	{
		bool flag = true;
		if (chunkExit == "N" && chunkY == 1)
		{
			flag = false;
		}
		else if (chunkExit == "S" && chunkY == 8)
		{
			flag = false;
		}
		else if (chunkExit == "E" && chunkX == 8)
		{
			flag = false;
		}
		else if (chunkExit == "W" && chunkX == 1)
		{
			flag = false;
		}
		if (flag && this.mapChunkArray[chunkX, chunkY].chunkID != 0)
		{
			flag = true;
			if (chunkExit == "N" && this.mapChunkArray[chunkX, chunkY - 1].chunkID != 0)
			{
				flag = false;
			}
			else if (chunkExit == "S" && this.mapChunkArray[chunkX, chunkY + 1].chunkID != 0)
			{
				flag = false;
			}
			else if (chunkExit == "E" && this.mapChunkArray[chunkX + 1, chunkY].chunkID != 0)
			{
				flag = false;
			}
			else if (chunkExit == "W" && this.mapChunkArray[chunkX - 1, chunkY].chunkID != 0)
			{
				flag = false;
			}
			if (flag)
			{
				if (chunkExit == "N")
				{
					this.mapChunkArray[chunkX, chunkY].exitN = true;
					this.mapChunkArray[chunkX, chunkY - 1].chunkID = this.levelSize + 1;
					this.mapChunkArray[chunkX, chunkY - 1].exitS = true;
					if (chunkY - 1 < this.levelNorth)
					{
						this.levelNorth = chunkY - 1;
					}
					if (chunkX > this.levelEast && chunkX < 9)
					{
						this.levelEast = chunkX;
					}
					if (chunkX < this.levelWest && chunkX > 0)
					{
						this.levelWest = chunkX;
					}
				}
				else if (chunkExit == "S")
				{
					this.mapChunkArray[chunkX, chunkY].exitS = true;
					this.mapChunkArray[chunkX, chunkY + 1].chunkID = this.levelSize + 1;
					this.mapChunkArray[chunkX, chunkY + 1].exitN = true;
					if (chunkY + 1 > this.levelSouth)
					{
						this.levelSouth = chunkY + 1;
					}
					if (chunkX > this.levelEast && chunkX < 9)
					{
						this.levelEast = chunkX;
					}
					if (chunkX < this.levelWest && chunkX > 0)
					{
						this.levelWest = chunkX;
					}
				}
				else if (chunkExit == "E")
				{
					this.mapChunkArray[chunkX, chunkY].exitE = true;
					this.mapChunkArray[chunkX + 1, chunkY].chunkID = this.levelSize + 1;
					this.mapChunkArray[chunkX + 1, chunkY].exitW = true;
					if (chunkX + 1 > this.levelEast)
					{
						this.levelEast = chunkX + 1;
					}
					if (chunkY < this.levelNorth && chunkY > 0)
					{
						this.levelNorth = chunkY;
					}
					if (chunkY > this.levelSouth && chunkY < 9)
					{
						this.levelSouth = chunkY;
					}
				}
				else if (chunkExit == "W")
				{
					this.mapChunkArray[chunkX, chunkY].exitW = true;
					this.mapChunkArray[chunkX - 1, chunkY].chunkID = this.levelSize + 1;
					this.mapChunkArray[chunkX - 1, chunkY].exitE = true;
					if (chunkX - 1 < this.levelWest)
					{
						this.levelWest = chunkX - 1;
					}
					if (chunkY < this.levelNorth && chunkY > 0)
					{
						this.levelNorth = chunkY;
					}
					if (chunkY > this.levelSouth && chunkY < 9)
					{
						this.levelSouth = chunkY;
					}
				}
			}
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	public bool PlaceConnector(int chunkX, int chunkY)
	{
		bool flag = false;
		List<string> list = new List<string>();
		if (this.mapChunkArray[chunkX, chunkY - 1].chunkID != 0 && !this.mapChunkArray[chunkX, chunkY].exitN && this.mapChunkArray[chunkX, chunkY - 1].functionType == "")
		{
			list.Add("N");
		}
		if (this.mapChunkArray[chunkX, chunkY + 1].chunkID != 0 && !this.mapChunkArray[chunkX, chunkY].exitS && this.mapChunkArray[chunkX, chunkY + 1].functionType == "")
		{
			list.Add("S");
		}
		if (this.mapChunkArray[chunkX - 1, chunkY].chunkID != 0 && !this.mapChunkArray[chunkX, chunkY].exitW && this.mapChunkArray[chunkX - 1, chunkY].functionType == "")
		{
			list.Add("W");
		}
		if (this.mapChunkArray[chunkX + 1, chunkY].chunkID != 0 && !this.mapChunkArray[chunkX, chunkY].exitE && this.mapChunkArray[chunkX + 1, chunkY].functionType == "")
		{
			list.Add("E");
		}
		string text = "";
		if (list.Count > 0)
		{
			text = list[global::UnityEngine.Random.Range(0, list.Count)];
		}
		if (text == "N")
		{
			this.mapChunkArray[chunkX, chunkY].exitN = true;
			this.mapChunkArray[chunkX, chunkY - 1].exitS = true;
			flag = true;
			if (this.mapChunkArray[chunkX, chunkY].sector != this.mapChunkArray[chunkX, chunkY - 1].sector)
			{
				this.mapChunkArray[chunkX, chunkY].functionType = "Obstacle";
			}
		}
		if (text == "S")
		{
			this.mapChunkArray[chunkX, chunkY].exitS = true;
			this.mapChunkArray[chunkX, chunkY + 1].exitN = true;
			flag = true;
			if (this.mapChunkArray[chunkX, chunkY].sector != this.mapChunkArray[chunkX, chunkY + 1].sector)
			{
				this.mapChunkArray[chunkX, chunkY].functionType = "Obstacle";
			}
		}
		if (text == "E")
		{
			this.mapChunkArray[chunkX, chunkY].exitE = true;
			this.mapChunkArray[chunkX + 1, chunkY].exitW = true;
			flag = true;
			if (this.mapChunkArray[chunkX, chunkY].sector != this.mapChunkArray[chunkX + 1, chunkY].sector)
			{
				this.mapChunkArray[chunkX, chunkY].functionType = "Obstacle";
			}
		}
		if (text == "W")
		{
			list.Add("W");
			this.mapChunkArray[chunkX, chunkY].exitW = true;
			this.mapChunkArray[chunkX - 1, chunkY].exitE = true;
			flag = true;
			if (this.mapChunkArray[chunkX, chunkY].sector != this.mapChunkArray[chunkX - 1, chunkY].sector)
			{
				this.mapChunkArray[chunkX, chunkY].functionType = "Obstacle";
			}
		}
		return flag;
	}

	public void PlaceKeyOrTreasure(int newPathSize, bool foundExit, int chunkX, int chunkY)
	{
		if (newPathSize < 3 || foundExit)
		{
			this.PlaceKeyOrTreasure2(chunkX, chunkY);
			return;
		}
		foundExit = this.PlaceConnector(chunkX, chunkY);
		if (foundExit)
		{
			int num = 0;
			if (newPathSize == 3)
			{
				num = 1;
			}
			else if (newPathSize == 4)
			{
				num = 2;
			}
			else if (newPathSize == 5)
			{
				num = 2;
			}
			int num2 = this.mapChunkArray[chunkX, chunkY].chunkID - num;
			for (int i = 0; i < this.levelSizeAxis; i++)
			{
				for (int j = 0; j < this.levelSizeAxis; j++)
				{
					if (this.mapChunkArray[i, j].chunkID == num2 && this.mapChunkArray[chunkX, chunkY].functionType != "Obstacle")
					{
						this.PlaceKeyOrTreasure2(i, j);
					}
				}
			}
			return;
		}
		this.PlaceKeyOrTreasure2(chunkX, chunkY);
	}

	public void PlaceKeyOrTreasure2(int chunkX, int chunkY)
	{
		if (this.mapChunkArray[chunkX, chunkY].sector == 1 && !this.placedKey1)
		{
			this.mapChunkArray[chunkX, chunkY].functionType = "Key";
			this.placedKey1 = true;
			return;
		}
		if (this.mapChunkArray[chunkX, chunkY].sector == 2 && !this.placedKey2)
		{
			this.mapChunkArray[chunkX, chunkY].functionType = "Key";
			this.placedKey2 = true;
			return;
		}
		if (this.mapChunkArray[chunkX, chunkY].sector == 3 && !this.placedKey3)
		{
			this.mapChunkArray[chunkX, chunkY].functionType = "Key";
			this.placedKey3 = true;
			return;
		}
		this.mapChunkArray[chunkX, chunkY].functionType = "Treasure";
	}

	public void SetMultiChunkID(int chunkIDOld, int chunkIDNew)
	{
		for (int i = 0; i < this.levelSizeAxis; i++)
		{
			for (int j = 0; j < this.levelSizeAxis; j++)
			{
				if (this.mapChunkArray[i, j].chunkID == chunkIDOld)
				{
					for (int k = i * 16; k < i * 16 + 16; k++)
					{
						for (int l = 160 - j * 16; l > 160 - j * 16 - 16; l--)
						{
							this.tileInfo.tileArray[k, l - 1].chunkID = chunkIDNew;
						}
					}
				}
			}
		}
	}

	private IEnumerator FillMapChunks()
	{
		float maxChunkTime = 0.02f;
		float num = Time.realtimeSinceStartup;
		int triesCount = 0;
		int num2;
		for (int i2 = 0; i2 < this.levelSizeAxis; i2 = num2 + 1)
		{
			for (int j2 = 0; j2 < this.levelSizeAxis; j2 = num2 + 1)
			{
				num2 = triesCount;
				triesCount = num2 + 1;
				if (this.mapChunkArray[i2, j2].chunkID != 0)
				{
					int num3 = i2 * 16;
					int num4 = i2 * 16 + 16;
					int num5 = 160 - j2 * 16;
					int num6 = 160 - j2 * 16 - 16;
					for (int k = num3; k < num4; k++)
					{
						for (int l = num5; l > num6; l--)
						{
							this.tilemapWalls.ClearTile(k, l - 1, 0);
							this.tileInfo.tileArray[k, l - 1].chunkID = this.mapChunkArray[i2, j2].chunkID;
							int num7 = 0;
							if (this.gc.levelShape == 0 && this.gc.levelType != "HomeBase")
							{
								if (this.gc.levelTheme == 0)
								{
									num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 1)
								{
									num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 2)
								{
									num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 3)
								{
									num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 4)
								{
									num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 5)
								{
									num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
								}
							}
							else
							{
								num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
							}
							this.tilemapFloors2.SetTile(k, l - 1, 0, num7);
						}
					}
				}
				else if (!this.gc.holeLevel)
				{
					this.mapChunkArray[i2, j2].filled = true;
					int num8 = i2 * 16;
					int num9 = i2 * 16 + 16;
					int num10 = 160 - j2 * 16;
					int num11 = 160 - j2 * 16 - 16;
					for (int m = num8; m < num9; m++)
					{
						for (int n = num10; n > num11; n--)
						{
							if (m != 0 && n != 160 && m != (this.levelSizeAxis - 1) * 16 + 16 - 1 && n != 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
							{
								int num12 = 0;
								int num13 = 0;
								switch (this.gc.levelTheme)
								{
								case 0:
									num12 = 72;
									num13 = 140;
									break;
								case 1:
									num12 = 244;
									num13 = 1015;
									break;
								case 2:
									num12 = 220;
									num13 = 1085;
									break;
								case 3:
									num12 = 228;
									num13 = 1155;
									break;
								case 4:
									num12 = 236;
									num13 = 1225;
									break;
								case 5:
									num12 = 300;
									num13 = 1673;
									break;
								}
								this.tilemapWalls.SetTile(m, n - 1, 0, 0);
								TileData tileData = this.tileInfo.tileArray[m, n - 1];
								tileData.wallMaterialOffset = num12;
								tileData.wallMaterialOffsetTop = num13;
								tileData.wallFrontVariation = true;
								tileData.wallMaterial = wallMaterialType.Border;
								int num14 = 0;
								if (this.gc.levelShape == 0 && this.gc.levelType != "HomeBase")
								{
									if (this.gc.levelTheme == 0)
									{
										num14 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 1)
									{
										num14 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 2)
									{
										num14 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 3)
									{
										num14 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 4)
									{
										num14 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 5)
									{
										num14 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
									}
								}
								else
								{
									num14 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
								}
								this.tilemapFloors2.SetTile(m, n - 1, 0, num14);
								tileData.chunkID = this.mapChunkArray[i2, j2].chunkID;
							}
						}
					}
				}
				if (Time.realtimeSinceStartup - num > maxChunkTime)
				{
					yield return null;
					num = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + triesCount);
				num2 = j2;
			}
			num2 = i2;
		}
		if (this.gc.levelType == "Tutorial" || this.gc.levelType == "HomeBase")
		{
			this.allChunksFilled = true;
		}
		else
		{
			base.StartCoroutine(this.FillMapChunks2());
		}
		yield break;
	}

	private IEnumerator FillFloors()
	{
		float maxChunkTime = 0.02f;
		float num = Time.realtimeSinceStartup;
		int triesCount = 0;
		int num2;
		for (int i2 = 0; i2 < this.levelSizeAxis; i2 = num2 + 1)
		{
			for (int j2 = 0; j2 < this.levelSizeAxis; j2 = num2 + 1)
			{
				num2 = triesCount;
				triesCount = num2 + 1;
				int num3 = i2 * 16;
				int num4 = i2 * 16 + 16;
				int num5 = 160 - j2 * 16;
				int num6 = 160 - j2 * 16 - 16;
				for (int k = num3; k < num4; k++)
				{
					for (int l = num5; l > num6; l--)
					{
						this.tileInfo.tileArray[k, l - 1].chunkID = this.mapChunkArray[i2, j2].chunkID;
						int num7 = 0;
						if (this.gc.levelShape == 0 && this.gc.levelType != "HomeBase")
						{
							if (this.gc.levelTheme == 0)
							{
								num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 1)
							{
								num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 2)
							{
								num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 3)
							{
								num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 4)
							{
								num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 5)
							{
								num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
							}
						}
						else
						{
							num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
						}
						this.tilemapFloors2.SetTile(k, l - 1, 0, num7);
					}
				}
				if (Time.realtimeSinceStartup - num > maxChunkTime)
				{
					yield return null;
					num = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + triesCount);
				num2 = j2;
			}
			num2 = i2;
		}
		this.allChunksFilled = true;
		yield break;
	}

	private IEnumerator FillMapChunks2()
	{
		int longChunks = 0;
		int hugeChunks = 0;
		int longTries = 0;
		int hugeTries = 0;
		int questsAdded = 0;
		int maxQuests = this.gc.quests.totalQuests;
		int triesCount = 0;
		float maxChunkTime = 0.02f;
		float num = Time.realtimeSinceStartup;
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		while (!this.allChunksFilled)
		{
			int num2 = triesCount;
			triesCount = num2 + 1;
			if (triesCount > 50)
			{
				bool useOnlyChunkPackChunks = this.gc.sessionDataBig.useOnlyChunkPackChunks;
			}
			this.allChunksFilled = true;
			for (int i = 0; i < this.levelSizeAxis; i++)
			{
				for (int j = 0; j < this.levelSizeAxis; j++)
				{
					MapChunk mapChunk = this.mapChunkArray[i, j];
					if (mapChunk.chunkID != 0 && !mapChunk.filled && (!this.gc.customLevel || this.gc.customRandomLevel || mapChunk.chunkMainTile))
					{
						this.allChunksFilled = false;
					}
				}
			}
			if (!this.allChunksFilled)
			{
				int num3 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				int num4 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				if (!this.mapChunkArray[num3, num4].filled)
				{
					MapChunk mapChunk2 = this.mapChunkArray[num3, num4];
					MapChunk mapChunk3 = null;
					MapChunk mapChunk4 = null;
					MapChunk mapChunk5 = null;
					if (mapChunk2.chunkID != 0 && !mapChunk2.filled && (!this.gc.customLevel || this.gc.customRandomLevel || mapChunk2.chunkMainTile))
					{
						mapChunk2.filled = true;
						int num5 = 0;
						string text = "Normal";
						string text2 = "Normal";
						int num6 = 0;
						int num7 = 1;
						bool exitN = mapChunk2.exitN;
						bool exitS = mapChunk2.exitS;
						bool exitE = mapChunk2.exitE;
						bool exitW = mapChunk2.exitW;
						int num8 = 0;
						int num9 = 0;
						int num10 = 0;
						int num11 = 0;
						int num12 = 0;
						int num13 = 0;
						int num14 = 0;
						int num15 = 0;
						if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
						{
							if (mapChunk2.chunkShape == 5 || mapChunk2.chunkShape == 6)
							{
								num14 = 1;
								if (mapChunk2.chunkShape == 5)
								{
									if (mapChunk2.chunkRotate == 0)
									{
										num15 = 1;
									}
									else if (mapChunk2.chunkRotate == 1)
									{
										num15 = 2;
									}
								}
								else if (mapChunk2.chunkShape == 6)
								{
									num15 = 4;
								}
							}
						}
						else if (mapChunk2.special == "" && mapChunk2.functionType == "")
						{
							if ((hugeChunks == 0 || (this.gc.levelTheme == 3 && hugeChunks < 2) || (this.gc.levelTheme == 4 && hugeChunks < 4) || (this.gc.levelTheme == 5 && hugeChunks < 2)) && hugeTries < 50)
							{
								num14 = 1;
								num15 = 4;
								num2 = hugeTries;
								hugeTries = num2 + 1;
							}
							else if ((longChunks == 0 || (this.gc.levelTheme == 3 && longChunks < 2) || (this.gc.levelTheme == 4 && longChunks < 4) || (this.gc.levelTheme == 5 && longChunks < 2)) && longTries < 50)
							{
								num14 = 1;
								num15 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								num2 = longTries;
								longTries = num2 + 1;
							}
							else if (longChunks >= 3 && hugeChunks >= 2)
							{
								num14 = 0;
							}
							else
							{
								num14 = this.gc.Choose<int>(0, 0, new int[] { 0, 1 });
								if (longChunks < 3 && hugeChunks < 2)
								{
									num15 = this.gc.Choose<int>(0, 1, new int[] { 2, 3, 4 });
								}
								else if (longChunks < 3 && hugeChunks >= 2)
								{
									num15 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								}
								else if (longChunks >= 3 && hugeChunks < 2)
								{
									num15 = 4;
								}
							}
						}
						float num16 = 0f;
						float num17 = 0f;
						bool flag = false;
						if (num14 == 1 && ((num3 > 0 && num4 > 0 && num3 < this.levelSizeAxis - 1 && num4 < this.levelSizeAxis - 1 && mapChunk2.special == "") || mapChunk2.customLevelChunk || mapChunk2.randomTile))
						{
							if (num15 == 0)
							{
								mapChunk3 = this.mapChunkArray[num3, num4 + 1];
								if ((mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									num8 = num3;
									num9 = num4 + 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num5 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = 0;
									}
									num7 = 1;
									num16 = 0f;
									num17 = -this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedS = true;
									mapChunk3.blockedN = true;
									num2 = longChunks;
									longChunks = num2 + 1;
									flag = true;
								}
							}
							else if (num15 == 1)
							{
								mapChunk3 = this.mapChunkArray[num3, num4 - 1];
								if ((mapChunk2.exitN && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									num8 = num3;
									num9 = num4 - 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num5 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = 0;
									}
									num7 = 1;
									num16 = 0f;
									num17 = this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedN = true;
									mapChunk3.blockedS = true;
									num2 = longChunks;
									longChunks = num2 + 1;
									flag = true;
								}
							}
							else if (num15 == 2)
							{
								mapChunk3 = this.mapChunkArray[num3 + 1, num4];
								if ((mapChunk2.exitE && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									num8 = num3 + 1;
									num9 = num4;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num5 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = 1;
									}
									num7 = 1;
									num16 = this.halfChunkSize;
									num17 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedE = true;
									mapChunk3.blockedW = true;
									num2 = longChunks;
									longChunks = num2 + 1;
									flag = true;
								}
							}
							else if (num15 == 3)
							{
								mapChunk3 = this.mapChunkArray[num3 - 1, num4];
								if ((mapChunk2.exitW && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									num8 = num3 - 1;
									num9 = num4;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num5 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = 1;
									}
									num7 = 1;
									num16 = -this.halfChunkSize;
									num17 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedW = true;
									mapChunk3.blockedE = true;
									num2 = longChunks;
									longChunks = num2 + 1;
									flag = true;
								}
							}
							else if (num15 == 4)
							{
								if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									mapChunk3 = this.mapChunkArray[num3 + 1, num4];
									mapChunk4 = this.mapChunkArray[num3, num4 - 1];
									mapChunk5 = this.mapChunkArray[num3 + 1, num4 - 1];
								}
								else
								{
									mapChunk3 = this.mapChunkArray[num3 + 1, num4];
									mapChunk4 = this.mapChunkArray[num3, num4 + 1];
									mapChunk5 = this.mapChunkArray[num3 + 1, num4 + 1];
								}
								if ((mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector && !mapChunk4.filled && mapChunk4.special == "" && mapChunk4.functionType == "" && mapChunk2.sector == mapChunk4.sector && !mapChunk5.filled && mapChunk5.special == "" && mapChunk5.functionType == "" && mapChunk2.sector == mapChunk5.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
									{
										num8 = num3 + 1;
										num9 = num4;
										num10 = num3;
										num11 = num4 - 1;
										num12 = num3 + 1;
										num13 = num4 - 1;
									}
									else
									{
										num8 = num3 + 1;
										num9 = num4;
										num10 = num3;
										num11 = num4 + 1;
										num12 = num3 + 1;
										num13 = num4 + 1;
									}
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									this.SetMultiChunkID(mapChunk4.chunkID, mapChunk2.chunkID);
									this.SetMultiChunkID(mapChunk5.chunkID, mapChunk2.chunkID);
									mapChunk3.filled = true;
									mapChunk3.chunkID = mapChunk2.chunkID;
									mapChunk4.filled = true;
									mapChunk4.chunkID = mapChunk2.chunkID;
									mapChunk5.filled = true;
									mapChunk5.chunkID = mapChunk2.chunkID;
									num5 = 6;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									num7 = 1;
									num16 = this.halfChunkSize;
									if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
									{
										num17 = this.halfChunkSize;
									}
									else
									{
										num17 = -this.halfChunkSize;
									}
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
										mapChunk4.exitN = true;
										mapChunk4.exitS = true;
										mapChunk4.exitE = true;
										mapChunk4.exitW = true;
										mapChunk5.exitN = true;
										mapChunk5.exitS = true;
										mapChunk5.exitE = true;
										mapChunk5.exitW = true;
									}
									else
									{
										mapChunk2.exitE = true;
										mapChunk2.exitS = true;
										mapChunk3.exitW = true;
										mapChunk3.exitS = true;
										mapChunk4.exitN = true;
										mapChunk4.exitE = true;
										mapChunk5.exitN = true;
										mapChunk5.exitW = true;
									}
									mapChunk2.blockedS = true;
									mapChunk2.blockedE = true;
									mapChunk3.blockedS = true;
									mapChunk3.blockedW = true;
									mapChunk4.blockedN = true;
									mapChunk4.blockedE = true;
									mapChunk5.blockedN = true;
									mapChunk5.blockedW = true;
									num2 = hugeChunks;
									hugeChunks = num2 + 1;
									flag = true;
								}
							}
							if (num7 == 0)
							{
								num14 = 0;
							}
							else if (this.gc.levelShape == 0)
							{
								mapChunk2.exitN = true;
								mapChunk2.exitS = true;
								mapChunk2.exitE = true;
								mapChunk2.exitW = true;
							}
						}
						if (!flag && num14 != 0)
						{
							mapChunk2.filled = false;
						}
						else
						{
							if (num14 == 0)
							{
								if (mapChunk2.customLevelChunk)
								{
									num5 = 0;
									text = mapChunk2.chunkDirX;
									text2 = mapChunk2.chunkDirY;
									num6 = mapChunk2.chunkRotate;
								}
								else if (exitN && exitS && exitE && exitW)
								{
									num5 = 0;
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
								}
								else if (!exitN && exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 1;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									if (num5 == 0)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 1;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Reverse";
									if (num5 == 0)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 1;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Reverse";
									num6 = 1;
									if (num5 == 0)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 1;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									num6 = 1;
									if (num5 == 0)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (!exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 2;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = 0;
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									num6 = 1;
									if (num5 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 2;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 2 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									if (num5 == 0)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (!exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 3;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Normal";
									if (num5 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									else if (num5 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
								}
								else if (!exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 3;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Normal";
									if (num5 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									else if (num5 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
								}
								else if (exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 3;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Reverse";
									if (num5 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									else if (num5 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
								}
								else if (exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 3;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Reverse";
									if (num5 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									else if (num5 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
								}
								else if (!exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 4;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									if (num5 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num5 == 2)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
									else if (num5 == 3)
									{
										if (text == "Normal")
										{
											mapChunk2.exitE = true;
										}
										else if (text == "Reverse")
										{
											mapChunk2.exitW = true;
										}
									}
								}
								else if (exitN && !exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 4;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Reverse";
									if (num5 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num5 == 2)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
									else if (num5 == 3)
									{
										if (text == "Normal")
										{
											mapChunk2.exitE = true;
										}
										else if (text == "Reverse")
										{
											mapChunk2.exitW = true;
										}
									}
								}
								else if (!exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 4;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									num6 = 1;
									if (num5 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num5 == 2)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
									else if (num5 == 3)
									{
										if (text2 == "Normal")
										{
											mapChunk2.exitS = true;
										}
										else if (text2 == "Reverse")
										{
											mapChunk2.exitN = true;
										}
									}
								}
								else if (!exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 4;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Reverse";
									num6 = 1;
									if (num5 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num5 == 2)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
									else if (num5 == 3)
									{
										if (text2 == "Normal")
										{
											mapChunk2.exitS = true;
										}
										else if (text2 == "Reverse")
										{
											mapChunk2.exitN = true;
										}
									}
								}
							}
							if (mapChunk2.special == "LevelStart")
							{
								if (this.LevelContainsMayor())
								{
									num5 = 21;
								}
								else
								{
									num5 = 10;
								}
								mapChunk2.exitN = true;
								mapChunk2.exitS = false;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
								text2 = "Reverse";
								num6 = 0;
							}
							else if (mapChunk2.special == "LevelEnd")
							{
								num5 = 11;
								mapChunk2.exitN = false;
								mapChunk2.exitS = true;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "Canal")
							{
								num5 = 12;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalBridge")
							{
								num5 = 13;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalEndE")
							{
								num5 = 14;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalEndW")
							{
								num5 = 15;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalCross")
							{
								num5 = 16;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalNS")
							{
								num5 = 17;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalEndN")
							{
								num5 = 18;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalEndS")
							{
								num5 = 19;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalBridgeNS")
							{
								num5 = 20;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							if (this.gc.levelTheme == 2)
							{
								if (num5 >= 1 && num5 <= 4)
								{
									num5 = 0;
								}
							}
							else if (this.gc.levelTheme == 3)
							{
								if (num4 < 9)
								{
									if (this.mapChunkArray[num3, num4 + 1].special.Contains("Canal") && this.mapChunkArray[num3, num4].special == "")
									{
										num5 = 0;
									}
								}
								else if (num4 > 0 && this.mapChunkArray[num3, num4 - 1].special.Contains("Canal") && this.mapChunkArray[num3, num4].special == "")
								{
									num5 = 0;
								}
								if (num3 < 9)
								{
									if (this.mapChunkArray[num3 + 1, num4].special.Contains("Canal") && this.mapChunkArray[num3, num4].special == "")
									{
										num5 = 0;
									}
								}
								else if (num3 > 0 && this.mapChunkArray[num3 - 1, num4].special.Contains("Canal") && this.mapChunkArray[num3, num4].special == "")
								{
									num5 = 0;
								}
							}
							else if (this.gc.levelTheme == 4)
							{
								if (num5 >= 1 && num5 <= 4)
								{
									num5 = 0;
								}
							}
							else if (this.gc.levelTheme == 5 && num5 >= 1 && num5 <= 4)
							{
								num5 = 0;
							}
							GameObject gameObject = null;
							ChunkData chunkData = null;
							if (this.gc.basicSpawns)
							{
								chunkData = this.chunkListBasic[0];
							}
							bool flag2 = false;
							bool flag3 = false;
							Vector3 vector = new Vector2(this.chunkSize * (float)num3 - this.halfTileSize + this.halfChunkSize + num16, -this.chunkSize * (float)num4 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize + num17);
							int num18 = 0;
							bool flag4 = false;
							bool flag5 = false;
							bool flag6 = false;
							bool flag7 = false;
							bool flag8 = false;
							while (!flag2)
							{
								List<ChunkData> list = this.chunkListBasic;
								if (num18 > 50 && this.gc.sessionDataBig.useOnlyChunkPackChunks)
								{
									list = this.chunkListBasicBackup;
								}
								if (mapChunk2.customLevelChunk)
								{
									bool flag9 = false;
									foreach (ChunkData chunkData2 in list)
									{
										if (chunkData2.chunkName == mapChunk2.chunkName)
										{
											chunkData = chunkData2;
											flag9 = true;
											break;
										}
									}
									if (!flag9)
									{
										foreach (ChunkData chunkData3 in this.customLevel.chunkList)
										{
											if (chunkData3.chunkName == mapChunk2.chunkName)
											{
												chunkData = chunkData3;
												flag9 = true;
												break;
											}
										}
									}
									flag2 = true;
								}
								else if (this.gc.customLevel && !this.gc.customRandomLevel && !mapChunk2.customLevelChunk && !mapChunk2.randomTile)
								{
									flag2 = true;
									flag3 = true;
								}
								else if (this.gc.basicSpawns)
								{
									int num19 = global::UnityEngine.Random.Range(0, list.Count);
									ChunkData chunkData4 = list[num19];
									bool flag10 = false;
									if (this.gc.levelTheme == 4)
									{
										if (!this.placedDeportationCenter && !flag4 && !flag10)
										{
											flag4 = true;
											List<ChunkData> list2 = new List<ChunkData>();
											for (int k = 0; k < list.Count; k++)
											{
												if (list[k].description == "DeportationCenter" && num5 == list[k].shape)
												{
													list2.Add(list[k]);
												}
											}
											if (list2.Count > 0)
											{
												chunkData4 = list2[global::UnityEngine.Random.Range(0, list2.Count)];
												flag10 = true;
											}
										}
										if (!this.placedConfiscationCenter && !flag5 && !flag10)
										{
											flag5 = true;
											List<ChunkData> list3 = new List<ChunkData>();
											for (int l = 0; l < list.Count; l++)
											{
												if (list[l].description == "ConfiscationCenter" && num5 == list[l].shape)
												{
													list3.Add(list[l]);
												}
											}
											if (list3.Count > 0)
											{
												chunkData4 = list3[global::UnityEngine.Random.Range(0, list3.Count)];
												flag10 = true;
											}
										}
									}
									else if (this.gc.levelTheme == 5)
									{
										if (!this.placedPodiumPark && this.LevelContainsMayor() && !flag6 && !flag10)
										{
											flag6 = true;
											List<ChunkData> list4 = new List<ChunkData>();
											for (int m = 0; m < list.Count; m++)
											{
												if (list[m].description == "PodiumPark" && num5 == list[m].shape)
												{
													list4.Add(list[m]);
													text = "Normal";
													text2 = "Normal";
													if (num5 == 0 || num5 == 6)
													{
														num6 = 0;
													}
												}
											}
											if (list4.Count > 0)
											{
												chunkData4 = list4[global::UnityEngine.Random.Range(0, list4.Count)];
												flag10 = true;
											}
										}
										if (!this.placedMayorOffice && this.LevelContainsMayor() && !flag7 && !flag10)
										{
											flag7 = true;
											List<ChunkData> list5 = new List<ChunkData>();
											for (int n = 0; n < list.Count; n++)
											{
												if (list[n].description == "MayorOffice" && num5 == list[n].shape)
												{
													list5.Add(list[n]);
												}
											}
											if (list5.Count > 0)
											{
												chunkData4 = list5[global::UnityEngine.Random.Range(0, list5.Count)];
												flag10 = true;
											}
										}
										if (!this.placedMayorHouse && this.LevelContainsMayor() && !flag8 && !flag10)
										{
											flag8 = true;
											List<ChunkData> list6 = new List<ChunkData>();
											for (int num20 = 0; num20 < list.Count; num20++)
											{
												if (list[num20].description == "MayorHouse" && num5 == list[num20].shape)
												{
													list6.Add(list[num20]);
												}
											}
											if (list6.Count > 0)
											{
												chunkData4 = list6[global::UnityEngine.Random.Range(0, list6.Count)];
												flag10 = true;
											}
										}
									}
									if (flag10)
									{
										flag2 = true;
									}
									else if (chunkData4 == null)
									{
										flag2 = false;
									}
									else if (num18 < 500 && chunkData4.shape == num5 && this.CanUseChunk(null, chunkData4, true, num19, num5, vector) && chunkData4.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									else if (num18 >= 500 && chunkData4.shape == num5 && this.CanUseChunk(null, chunkData4, false, num19, num5, vector) && chunkData4.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									if (flag2)
									{
										chunkData = chunkData4;
										if (!this.gc.sessionData.usedChunks.Contains(num19))
										{
											this.gc.sessionData.usedChunks.Add(num19);
										}
										this.usedChunksThisLevelBasic.Add(chunkData);
									}
									num18++;
								}
								else
								{
									int num21 = global::UnityEngine.Random.Range(0, this.chunkList.Count);
									GameObject gameObject2 = this.chunkList[num21];
									if (this.gc.levelTheme == 4)
									{
										if (num5 == 0 && !this.placedDeportationCenter)
										{
											for (int num22 = 0; num22 < this.chunkList.Count; num22++)
											{
												if (this.chunkList[num22].GetComponent<Chunk>().description == "DeportationCenter")
												{
													gameObject2 = this.chunkList[num22];
												}
											}
										}
										else if (num5 == 0 && !this.placedConfiscationCenter)
										{
											for (int num23 = 0; num23 < this.chunkList.Count; num23++)
											{
												if (this.chunkList[num23].GetComponent<Chunk>().description == "ConfiscationCenter")
												{
													gameObject2 = this.chunkList[num23];
												}
											}
										}
									}
									else if (this.gc.levelTheme == 5)
									{
										if (num5 == 0 && !this.placedPodiumPark && this.LevelContainsMayor())
										{
											for (int num24 = 0; num24 < this.chunkList.Count; num24++)
											{
												if (this.chunkList[num24].GetComponent<Chunk>().description == "PodiumPark")
												{
													gameObject2 = this.chunkList[num24];
													text = "Normal";
													text2 = "Normal";
													num6 = 0;
												}
											}
										}
										else if (num5 == 6 && !this.placedMayorOffice && this.LevelContainsMayor())
										{
											for (int num25 = 0; num25 < this.chunkList.Count; num25++)
											{
												if (this.chunkList[num25].GetComponent<Chunk>().description == "MayorOffice")
												{
													gameObject2 = this.chunkList[num25];
												}
											}
										}
										else if (num5 == 6 && !this.placedMayorHouse && this.LevelContainsMayor())
										{
											for (int num26 = 0; num26 < this.chunkList.Count; num26++)
											{
												if (this.chunkList[num26].GetComponent<Chunk>().description == "MayorHouse")
												{
													gameObject2 = this.chunkList[num26];
												}
											}
										}
									}
									Chunk component = gameObject2.GetComponent<Chunk>();
									if (gameObject2 == null)
									{
										flag2 = false;
									}
									else if (num18 < 500 && component.shape == num5 && this.CanUseChunk(gameObject2.gameObject, null, true, num21, num5, vector) && component.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									else if (num18 >= 500 && component.shape == num5 && this.CanUseChunk(gameObject2.gameObject, null, false, num21, num5, vector) && component.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									if (flag2)
									{
										gameObject = gameObject2;
										if (!this.gc.sessionData.usedChunks.Contains(num21))
										{
											this.gc.sessionData.usedChunks.Add(num21);
										}
										this.usedChunksThisLevel.Add(gameObject);
									}
									num18++;
								}
							}
							if (!flag3)
							{
								GameObject gameObject3 = null;
								Chunk chunk;
								if (this.gc.basicSpawns)
								{
									gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.readChunks.chunkPrefab, base.transform.position, base.transform.rotation);
									Chunk component2 = gameObject3.GetComponent<Chunk>();
									gameObject3.name = chunkData.chunkName;
									component2.shape = chunkData.shape;
									component2.description = chunkData.description;
									component2.functionType = chunkData.functionType;
									component2.spawnerList = chunkData.spawnerList;
									try
									{
										component2.userCreated = chunkData.userCreated;
									}
									catch
									{
									}
									try
									{
										component2.customCharacterList = chunkData.customCharacterList;
									}
									catch
									{
									}
									chunk = component2;
									for (int num27 = 0; num27 < component2.spawnerList.Count; num27++)
									{
										SpawnerBasic spawnerBasic = new SpawnerBasic();
										this.gc.readChunks.CopySpawnerData(component2.spawnerList[num27], spawnerBasic);
										SpawnerBasic spawnerBasic2 = spawnerBasic;
										GameController gameController = this.gc;
										num2 = gameController.spawnerCount;
										gameController.spawnerCount = num2 + 1;
										spawnerBasic2.spawnerID = num2;
										this.gc.spawnerBasicList.Add(spawnerBasic);
										this.gc.loadLevel.spawnersBasic.Add(spawnerBasic);
										this.gc.loadLevel.startingChunkReals.Add(chunk);
										spawnerBasic.startingChunk = mapChunk2.chunkID;
									}
								}
								else
								{
									chunk = gameObject.GetComponent<Chunk>();
									gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, base.transform.position, base.transform.rotation);
								}
								Vector3 position = gameObject3.transform.position;
								Vector2 vector2 = new Vector2(position.x + this.chunkSize * (float)num3 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num4 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
								Vector2 vector3 = new Vector2(position.x + this.chunkSize * (float)num8 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num9 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
								Vector2 vector4 = new Vector2(position.x + this.chunkSize * (float)num10 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num11 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
								Vector2 vector5 = new Vector2(position.x + this.chunkSize * (float)num12 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num13 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
								gameObject3.transform.position = vector;
								gameObject3.name = string.Concat(new string[]
								{
									gameObject3.name,
									".",
									num3.ToString(),
									".",
									num4.ToString(),
									" (",
									mapChunk2.chunkID.ToString(),
									") ",
									mapChunk2.special,
									" | ",
									chunk.functionType,
									" | ",
									chunk.description
								});
								gameObject3.transform.SetParent(this.gc.chunksNest.transform);
								gameObject3.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
								foreach (object obj in gameObject3.transform)
								{
									Transform transform = (Transform)obj;
									if (transform.GetComponent<Scenario>())
									{
										transform.gameObject.SetActive(true);
									}
								}
								Chunk component3 = gameObject3.GetComponent<Chunk>();
								Transform transform2 = gameObject3.transform;
								Vector3 position2 = transform2.position;
								this.levelChunks.Add(component3);
								component3.chunkID = mapChunk2.chunkID;
								component3.sector = mapChunk2.sector;
								component3.chunkX = num3;
								component3.chunkY = num4;
								component3.chunkPos = gameObject3.transform.position;
								if (this.gc.customLevel)
								{
									component3.specificQuest = mapChunk2.specificQuest;
								}
								if (num14 == 0)
								{
									component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, position2, Quaternion.identity, transform2);
									component3.chunkSize = "Normal";
								}
								else if (num15 < 4)
								{
									component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, gameObject3.transform.position, Quaternion.identity, transform2);
									component3.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x, position2.y + this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x, position2.y - this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkSize = "Long";
								}
								else if (num15 == 4)
								{
									component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x + this.halfChunkSize, position2.y + this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x + this.halfChunkSize, position2.y - this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x - this.halfChunkSize, position2.y + this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkLeash4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x - this.halfChunkSize, position2.y - this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkSize = "Huge";
								}
								if (num6 == 1)
								{
									gameObject3.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
									component3.chunkRotate = num6;
								}
								if (text == "Reverse")
								{
									gameObject3.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
									component3.chunkDirX = text;
								}
								if (text2 == "Reverse")
								{
									gameObject3.transform.localScale = new Vector3(gameObject3.transform.localScale.x, -0.01f, 1f);
									component3.chunkDirY = text2;
								}
								if (this.gc.levelShape == 2)
								{
									bool flag11 = num14 != 0 || this.gc.percentChance(30);
									if (flag11)
									{
										if (!mapChunk2.exitN)
										{
											GameObject gameObject4 = this.CreateSingleWall("WallHorizontal", gameObject3, vector2);
											gameObject4.transform.position = new Vector2(gameObject4.transform.position.x, gameObject4.transform.position.y + 4.8f);
										}
										else if (!mapChunk2.blockedN && !this.mapChunkArray[num3, num4 - 1].doorS)
										{
											GameObject gameObject5 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector2);
											gameObject5.transform.position = new Vector2(gameObject5.transform.position.x, gameObject5.transform.position.y + 4.8f);
											this.mapChunkArray[num3, num4].doorN = true;
										}
										if (num14 != 0)
										{
											if (!mapChunk3.exitN)
											{
												GameObject gameObject6 = this.CreateSingleWall("WallHorizontal", gameObject3, vector3);
												gameObject6.transform.position = new Vector2(gameObject6.transform.position.x, gameObject6.transform.position.y + 4.8f);
											}
											else if (!mapChunk3.blockedN && !this.mapChunkArray[num8, num9 - 1].doorS)
											{
												GameObject gameObject7 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector3);
												gameObject7.transform.position = new Vector2(gameObject7.transform.position.x, gameObject7.transform.position.y + 4.8f);
												this.mapChunkArray[num8, num9].doorN = true;
											}
											if (num15 == 4)
											{
												if (!mapChunk4.exitN)
												{
													GameObject gameObject8 = this.CreateSingleWall("WallHorizontal", gameObject3, vector4);
													gameObject8.transform.position = new Vector2(gameObject8.transform.position.x, gameObject8.transform.position.y + 4.8f);
												}
												else if (!mapChunk4.blockedN && !this.mapChunkArray[num10, num11 - 1].doorS)
												{
													GameObject gameObject9 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector4);
													gameObject9.transform.position = new Vector2(gameObject9.transform.position.x, gameObject9.transform.position.y + 4.8f);
													this.mapChunkArray[num10, num11].doorN = true;
												}
												if (!mapChunk5.exitN)
												{
													GameObject gameObject10 = this.CreateSingleWall("WallHorizontal", gameObject3, vector5);
													gameObject10.transform.position = new Vector2(gameObject10.transform.position.x, gameObject10.transform.position.y + 4.8f);
												}
												else if (!mapChunk5.blockedN && !this.mapChunkArray[num12, num13 - 1].doorS)
												{
													GameObject gameObject11 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector5);
													gameObject11.transform.position = new Vector2(gameObject11.transform.position.x, gameObject11.transform.position.y + 4.8f);
													this.mapChunkArray[num12, num13].doorN = true;
												}
											}
										}
									}
									flag11 = num14 != 0 || this.gc.percentChance(30);
									if (flag11)
									{
										if (!mapChunk2.exitS)
										{
											GameObject gameObject12 = this.CreateSingleWall("WallHorizontal", gameObject3, vector2);
											gameObject12.transform.position = new Vector2(gameObject12.transform.position.x, gameObject12.transform.position.y - 4.8f);
										}
										else if (!mapChunk2.blockedS && !this.mapChunkArray[num3, num4 + 1].doorN)
										{
											GameObject gameObject13 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector2);
											gameObject13.transform.position = new Vector2(gameObject13.transform.position.x, gameObject13.transform.position.y - 4.8f);
											this.mapChunkArray[num3, num4].doorS = true;
										}
										if (num14 != 0)
										{
											if (!mapChunk3.exitS)
											{
												GameObject gameObject14 = this.CreateSingleWall("WallHorizontal", gameObject3, vector3);
												gameObject14.transform.position = new Vector2(gameObject14.transform.position.x, gameObject14.transform.position.y - 4.8f);
											}
											else if (!mapChunk3.blockedS && !this.mapChunkArray[num8, num9 + 1].doorN)
											{
												GameObject gameObject15 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector3);
												gameObject15.transform.position = new Vector2(gameObject15.transform.position.x, gameObject15.transform.position.y - 4.8f);
												this.mapChunkArray[num8, num9].doorS = true;
											}
											if (num15 == 4)
											{
												if (!mapChunk4.exitS)
												{
													GameObject gameObject16 = this.CreateSingleWall("WallHorizontal", gameObject3, vector4);
													gameObject16.transform.position = new Vector2(gameObject16.transform.position.x, gameObject16.transform.position.y - 4.8f);
												}
												else if (!mapChunk4.blockedS && !this.mapChunkArray[num10, num11 + 1].doorN)
												{
													GameObject gameObject17 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector4);
													gameObject17.transform.position = new Vector2(gameObject17.transform.position.x, gameObject17.transform.position.y - 4.8f);
													this.mapChunkArray[num10, num11].doorS = true;
												}
												if (!mapChunk5.exitS)
												{
													GameObject gameObject18 = this.CreateSingleWall("WallHorizontal", gameObject3, vector5);
													gameObject18.transform.position = new Vector2(gameObject18.transform.position.x, gameObject18.transform.position.y - 4.8f);
												}
												else if (!mapChunk5.blockedS && !this.mapChunkArray[num12, num13 + 1].doorN)
												{
													GameObject gameObject19 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector5);
													gameObject19.transform.position = new Vector2(gameObject19.transform.position.x, gameObject19.transform.position.y - 4.8f);
													this.mapChunkArray[num12, num13].doorS = true;
												}
											}
										}
									}
									flag11 = num14 != 0 || this.gc.percentChance(30);
									if (flag11)
									{
										if (!mapChunk2.exitE)
										{
											GameObject gameObject20 = this.CreateSingleWall("WallVertical", gameObject3, vector2);
											gameObject20.transform.position = new Vector2(gameObject20.transform.position.x + 4.8f, gameObject20.transform.position.y);
										}
										else if (!mapChunk2.blockedE && !this.mapChunkArray[num3 + 1, num4].doorW)
										{
											GameObject gameObject21 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector2);
											gameObject21.transform.position = new Vector2(gameObject21.transform.position.x + 4.8f, gameObject21.transform.position.y);
											this.mapChunkArray[num3, num4].doorE = true;
										}
										if (num14 != 0)
										{
											if (!mapChunk3.exitE)
											{
												GameObject gameObject22 = this.CreateSingleWall("WallVertical", gameObject3, vector3);
												gameObject22.transform.position = new Vector2(gameObject22.transform.position.x + 4.8f, gameObject22.transform.position.y);
											}
											else if (!mapChunk3.blockedE && !this.mapChunkArray[num8 + 1, num9].doorW)
											{
												GameObject gameObject23 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector3);
												gameObject23.transform.position = new Vector2(gameObject23.transform.position.x + 4.8f, gameObject23.transform.position.y);
												this.mapChunkArray[num8, num9].doorE = true;
											}
											if (num15 == 4)
											{
												if (!mapChunk4.exitE)
												{
													GameObject gameObject24 = this.CreateSingleWall("WallVertical", gameObject3, vector4);
													gameObject24.transform.position = new Vector2(gameObject24.transform.position.x + 4.8f, gameObject24.transform.position.y);
												}
												else if (!mapChunk4.blockedE && !this.mapChunkArray[num10 + 1, num11].doorW)
												{
													GameObject gameObject25 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector4);
													gameObject25.transform.position = new Vector2(gameObject25.transform.position.x + 4.8f, gameObject25.transform.position.y);
													this.mapChunkArray[num10, num11].doorE = true;
												}
												if (!mapChunk5.exitE)
												{
													GameObject gameObject26 = this.CreateSingleWall("WallVertical", gameObject3, vector5);
													gameObject26.transform.position = new Vector2(gameObject26.transform.position.x + 4.8f, gameObject26.transform.position.y);
												}
												else if (!mapChunk5.blockedE && !this.mapChunkArray[num12 + 1, num13].doorW)
												{
													GameObject gameObject27 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector5);
													gameObject27.transform.position = new Vector2(gameObject27.transform.position.x + 4.8f, gameObject27.transform.position.y);
													this.mapChunkArray[num12, num13].doorE = true;
												}
											}
										}
									}
									flag11 = num14 != 0 || this.gc.percentChance(30);
									if (flag11)
									{
										if (!mapChunk2.exitW)
										{
											GameObject gameObject28 = this.CreateSingleWall("WallVertical", gameObject3, vector2);
											gameObject28.transform.position = new Vector2(gameObject28.transform.position.x - 4.8f, gameObject28.transform.position.y);
										}
										else if (!mapChunk2.blockedW && !this.mapChunkArray[num3 - 1, num4].doorE)
										{
											GameObject gameObject29 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector2);
											gameObject29.transform.position = new Vector2(gameObject29.transform.position.x - 4.8f, gameObject29.transform.position.y);
											this.mapChunkArray[num3, num4].doorW = true;
										}
										if (num14 != 0)
										{
											if (!mapChunk3.exitW)
											{
												GameObject gameObject30 = this.CreateSingleWall("WallVertical", gameObject3, vector3);
												gameObject30.transform.position = new Vector2(gameObject30.transform.position.x - 4.8f, gameObject30.transform.position.y);
											}
											else if (!mapChunk3.blockedW && !this.mapChunkArray[num8 - 1, num9].doorE)
											{
												GameObject gameObject31 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector3);
												gameObject31.transform.position = new Vector2(gameObject31.transform.position.x - 4.8f, gameObject31.transform.position.y);
												this.mapChunkArray[num8, num9].doorW = true;
											}
											if (num15 == 4)
											{
												if (!mapChunk4.exitW)
												{
													GameObject gameObject32 = this.CreateSingleWall("WallVertical", gameObject3, vector4);
													gameObject32.transform.position = new Vector2(gameObject32.transform.position.x - 4.8f, gameObject32.transform.position.y);
												}
												else if (!mapChunk4.blockedW && !this.mapChunkArray[num10 - 1, num11].doorE)
												{
													GameObject gameObject33 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector4);
													gameObject33.transform.position = new Vector2(gameObject33.transform.position.x - 4.8f, gameObject33.transform.position.y);
													this.mapChunkArray[num10, num11].doorW = true;
												}
												if (!mapChunk5.exitW)
												{
													GameObject gameObject34 = this.CreateSingleWall("WallVertical", gameObject3, vector5);
													gameObject34.transform.position = new Vector2(gameObject34.transform.position.x - 4.8f, gameObject34.transform.position.y);
												}
												else if (!mapChunk5.blockedW && !this.mapChunkArray[num12 - 1, num13].doorE)
												{
													GameObject gameObject35 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector5);
													gameObject35.transform.position = new Vector2(gameObject35.transform.position.x - 4.8f, gameObject35.transform.position.y);
													this.mapChunkArray[num12, num13].doorW = true;
												}
											}
										}
									}
								}
								component3.chunkLeash1Tr = component3.chunkLeash1.transform.position;
								if (component3.chunkLeash2 != null)
								{
									component3.chunkLeash2Tr = component3.chunkLeash2.transform.position;
								}
								if (component3.chunkLeash3 != null)
								{
									component3.chunkLeash3Tr = component3.chunkLeash3.transform.position;
								}
								if (component3.chunkLeash4 != null)
								{
									component3.chunkLeash4Tr = component3.chunkLeash4.transform.position;
								}
								component3.chunkEdgeN = component3.chunkPos.y;
								component3.chunkEdgeS = component3.chunkPos.y;
								component3.chunkEdgeE = component3.chunkPos.x;
								component3.chunkEdgeW = component3.chunkPos.x;
								if (component3.shape < 5)
								{
									component3.chunkEdgeN += 5.12f;
									component3.chunkEdgeS -= 5.12f;
									component3.chunkEdgeE += 5.12f;
									component3.chunkEdgeW -= 5.12f;
								}
								else if (component3.shape == 5 && component3.chunkRotate == 0)
								{
									component3.chunkEdgeN += 10.24f;
									component3.chunkEdgeS -= 10.24f;
									component3.chunkEdgeE += 5.12f;
									component3.chunkEdgeW -= 5.12f;
								}
								else if (component3.shape == 5 && component3.chunkRotate == 1)
								{
									component3.chunkEdgeN += 10.24f;
									component3.chunkEdgeS -= 10.24f;
									component3.chunkEdgeE += 5.12f;
									component3.chunkEdgeW -= 5.12f;
								}
								else if (component3.shape == 6)
								{
									component3.chunkEdgeN += 10.24f;
									component3.chunkEdgeS -= 10.24f;
									component3.chunkEdgeE += 10.24f;
									component3.chunkEdgeW -= 10.24f;
								}
								if (this.gc.levelTheme == 4)
								{
									if (component3.description == "DeportationCenter")
									{
										this.placedDeportationCenter = true;
									}
									else if (component3.description == "ConfiscationCenter")
									{
										this.placedConfiscationCenter = true;
									}
								}
								else if (this.gc.levelTheme == 5)
								{
									if (component3.description == "PodiumPark")
									{
										this.placedPodiumPark = true;
									}
									else if (component3.description == "MayorOffice")
									{
										this.placedMayorOffice = true;
									}
									else if (component3.description == "MayorHouse")
									{
										this.placedMayorHouse = true;
									}
								}
								if (questsAdded < maxQuests && component3.description != "Generic" && component3.description != "Graveyard" && component3.description != "Bathroom")
								{
									int num28 = 0;
									if (this.gc.debugMode && this.gc.sessionDataBig.curLevelEndless <= 3 && this.gc.levelTheme > 0)
									{
										num28 = this.gc.levelTheme * 3;
									}
									int num30;
									if (this.gc.serverPlayer)
									{
										int num29 = this.gc.sessionDataBig.curLevelEndless;
										if (this.gc.customLevel && this.customLevel.levelDifficulty != 0)
										{
											num29 = this.customLevel.levelDifficulty;
										}
										num30 = num29 + num28 + this.FindExtraPlayers();
										if (num30 > 10)
										{
											num30 = 10;
										}
										this.clientDifficulty = num30;
									}
									else
									{
										num30 = this.clientDifficulty;
									}
									string text3 = this.gc.rnd.RandomSelect("ScenarioDifficultyLevel" + num30.ToString() + "Quest_" + (questsAdded + 1).ToString(), "Scenarios");
									if (text3 == "ScenarioDifficulty1")
									{
										component3.difficultyLevel = 1;
									}
									else if (text3 == "ScenarioDifficulty2")
									{
										component3.difficultyLevel = 2;
									}
									else if (text3 == "ScenarioDifficulty3")
									{
										component3.difficultyLevel = 3;
									}
									else if (text3 == "ScenarioDifficulty4")
									{
										component3.difficultyLevel = 3;
										text3 = "ScenarioDifficulty3";
									}
									else if (text3 == "ScenarioDifficulty5")
									{
										component3.difficultyLevel = 3;
										text3 = "ScenarioDifficulty3";
									}
									bool flag12 = false;
									foreach (object obj2 in gameObject3.transform)
									{
										Transform transform3 = (Transform)obj2;
										if (transform3.name == text3 && transform3.childCount > 0)
										{
											flag12 = true;
										}
									}
									if (flag12)
									{
										if (component3.shape == 6 && this.gc.percentChance(80) && !component3.quested)
										{
											component3.giveQuest = questsAdded + 1;
											num2 = questsAdded;
											questsAdded = num2 + 1;
										}
										else if (component3.shape == 5 && this.gc.percentChance(80) && !component3.quested)
										{
											component3.giveQuest = questsAdded + 1;
											num2 = questsAdded;
											questsAdded = num2 + 1;
										}
										else if (component3.shape < 5 && !component3.quested)
										{
											component3.giveQuest = questsAdded + 1;
											num2 = questsAdded;
											questsAdded = num2 + 1;
										}
									}
								}
							}
						}
					}
				}
			}
			if (Time.realtimeSinceStartup - num > maxChunkTime)
			{
				yield return null;
				num = Time.realtimeSinceStartup;
			}
			global::UnityEngine.Random.InitState(this.randomSeedNum + triesCount);
		}
		if (this.gc.holeLevel)
		{
			GameObject holeChunk = this.gc.chunkLoad.holeChunk;
			for (int num31 = 0; num31 < this.levelSizeAxis; num31++)
			{
				for (int num32 = 0; num32 < this.levelSizeAxis; num32++)
				{
					if (this.mapChunkArray[num31, num32].chunkID == 0)
					{
						GameObject gameObject36 = global::UnityEngine.Object.Instantiate<GameObject>(holeChunk, base.transform.position, base.transform.rotation);
						gameObject36.transform.position = new Vector2(gameObject36.transform.position.x + this.chunkSize * (float)num31 - this.halfTileSize + this.halfChunkSize, gameObject36.transform.position.y - this.chunkSize * (float)num32 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
						gameObject36.name = "HoleChunk";
						gameObject36.transform.SetParent(this.gc.chunksNest.transform);
						gameObject36.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkN = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkS = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkE = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkW = false;
						try
						{
							if (this.mapChunkArray[num31 + 1, num32].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 - 1, num32].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkW = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31, num32 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkS = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31, num32 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkN = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 + 1, num32 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkNE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 - 1, num32 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkNW = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 + 1, num32 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkSE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 - 1, num32 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkSW = true;
							}
						}
						catch
						{
						}
						gameObject36.name = num31.ToString() + ", " + num32.ToString() + " - ";
					}
				}
			}
		}
		if (this.doReturnToLevelEditor)
		{
			base.StopAllCoroutines();
			this.gc.levelEditor.ReturnToLevelEditor();
		}
		yield break;
	}

	public int FindExtraPlayers()
	{
		int num = 0;
		if (this.gc.demoMode)
		{
			num = 0;
		}
		else if (this.gc.multiplayerMode)
		{
			num = this.gc.networkManagerB.FindNumPlayers() - 1;
		}
		else if (this.gc.coopMode)
		{
			num = 1;
		}
		else if (this.gc.fourPlayerMode)
		{
			if (this.gc.sessionDataBig.threePlayer)
			{
				num = 2;
			}
			else
			{
				num = 3;
			}
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	public GameObject CreateSingleWall(string wallType, GameObject myPlayfieldChunk, Vector3 myPosition)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gr.wallPrefabDic[wallType], myPlayfieldChunk.transform.position, base.transform.rotation, myPlayfieldChunk.transform);
		gameObject.name = "TestWall";
		gameObject.transform.position = myPosition;
		gameObject.transform.localScale = new Vector3(gameObject.transform.localScale.x * 0.01f, gameObject.transform.localScale.y * 0.01f, 1f);
		return gameObject;
	}

	public bool CanUseChunk(GameObject myChunkGo, ChunkData myChunkBasic, bool checkSessionData, int randChunkNum, int chunkShape, Vector3 myNewPos)
	{
		Chunk chunk = null;
		string text;
		if (this.gc.basicSpawns)
		{
			text = myChunkBasic.description;
		}
		else
		{
			chunk = myChunkGo.GetComponent<Chunk>();
			text = chunk.description;
		}
		int num = 0;
		if (checkSessionData && this.gc.sessionData.usedChunks.Contains(randChunkNum))
		{
			return false;
		}
		if (this.gc.basicSpawns)
		{
			using (List<ChunkData>.Enumerator enumerator = this.usedChunksThisLevelBasic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ChunkData chunkData = enumerator.Current;
					if (text == chunkData.description && checkSessionData)
					{
						num++;
					}
					if (text != "Generic" && text != "Lake" && myChunkBasic == chunkData)
					{
						return false;
					}
				}
				goto IL_013B;
			}
		}
		foreach (GameObject gameObject in this.usedChunksThisLevel)
		{
			Chunk component = gameObject.GetComponent<Chunk>();
			if (text == component.description && checkSessionData)
			{
				num++;
			}
			if (text != "Generic" && text != "Lake" && chunk == component)
			{
				return false;
			}
		}
		IL_013B:
		if (this.gc.levelTheme == 0)
		{
			if (text != "Generic")
			{
				if (this.gc.sessionDataBig.curLevelEndless == 1 && text == "PoliceStation")
				{
					return false;
				}
				if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Greenhouse" || text == "Farm" || text == "Arena" || text == "DanceClub" || text == "MusicHall" || text == "Arcade" || text == "Hotel" || text == "IceRink" || text == "Mall" || text == "MovieTheater" || text == "TVStation" || text == "CityPark" || text == "Church" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit" || text == "FireStation" || text == "PodiumPark" || text == "MayorOffice" || text == "MayorHouse")
				{
					return false;
				}
				if (num >= 3 && (text == "Apartments" || text == "DrugDen" || text == "House" || text == "OfficeBuilding" || text == "Shack"))
				{
					return false;
				}
				if (num >= 2 && (text == "Armory" || text == "Bar" || text == "Casino" || text == "Lab"))
				{
					return false;
				}
				if (num >= 1 && (text == "Bank" || text == "Bathroom" || text == "Graveyard" || text == "Hideout" || text == "Hospital" || text == "PoliceStation" || text == "Prison" || text == "Shop" || text == "SlaveShop"))
				{
					return false;
				}
			}
		}
		else if (this.gc.levelTheme == 1)
		{
			if (text != "Generic")
			{
				if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Greenhouse" || text == "Farm" || text == "Arena" || text == "DanceClub" || text == "MusicHall" || text == "Arcade" || text == "Hotel" || text == "IceRink" || text == "Mall" || text == "MovieTheater" || text == "TVStation" || text == "CityPark" || text == "Church" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit" || text == "PodiumPark" || text == "MayorOffice" || text == "MayorHouse")
				{
					return false;
				}
				if (num >= 3 && (text == "Apartments" || text == "DrugDen" || text == "House" || text == "OfficeBuilding" || text == "Shack"))
				{
					return false;
				}
				if (num >= 2 && (text == "Armory" || text == "Bar" || text == "Casino" || text == "Hideout" || text == "Factory" || text == "Lab"))
				{
					return false;
				}
				if (num >= 1 && (text == "Bank" || text == "Bathroom" || text == "Graveyard" || text == "Hospital" || text == "PoliceStation" || text == "Prison" || text == "Shop" || text == "SlaveShop" || text == "FireStation"))
				{
					return false;
				}
			}
		}
		else if (this.gc.levelTheme == 2)
		{
			if (text == "Arena" || text == "DanceClub" || text == "MusicHall" || text == "Arcade" || text == "Hotel" || text == "IceRink" || text == "Mall" || text == "MovieTheater" || text == "TVStation" || text == "CityPark" || text == "Church" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit" || text == "FireStation" || text == "PodiumPark" || text == "MayorOffice" || text == "MayorHouse")
			{
				return false;
			}
			if (num >= 3 && (text == "Cave" || text == "Cabin" || text == "Farm" || text == "Greenhouse"))
			{
				return false;
			}
			if (num >= 2 && text == "MilitaryOutpost")
			{
				return false;
			}
			if (num >= 1 && (text == "HedgeMaze" || text == "Hideout" || text == "Graveyard"))
			{
				return false;
			}
			if (chunkShape >= 0 && chunkShape <= 4)
			{
				bool flag = false;
				for (int i = 0; i < this.levelChunks.Count; i++)
				{
					if (this.levelChunks[i].description != "Generic" && this.levelChunks[i].description != "Lake" && Vector2.Distance(this.levelChunks[i].chunkPos, myNewPos) <= this.chunkSize * 2f)
					{
						flag = true;
					}
				}
				if (flag && text != "Generic" && text != "Lake")
				{
					return false;
				}
			}
			if (chunkShape == 5 || chunkShape == 6)
			{
				if (chunkShape == 6)
				{
					string text2 = this.gc.rnd.RandomSelect("Level3ChunkHuge", "RandomScenarios");
					if (text == "Hideout" && text2 == "NotHideout")
					{
						return false;
					}
					if (text != "Hideout" && text2 == "Hideout")
					{
						return false;
					}
				}
				return text == "Hideout" || text == "Graveyard" || text == "MilitaryOutpost" || text == "Cabin" || text == "Greenhouse" || text == "Cave" || text == "Farm" || text == "HedgeMaze";
			}
			if (chunkShape == 1 || chunkShape == 2 || chunkShape == 3)
			{
				return true;
			}
			if (!(text == "Generic") && !(text == "Lake") && !(text == "Hideout") && !(text == "MilitaryOutpost") && !(text == "Cabin") && !(text == "Greenhouse") && !(text == "Cave") && !(text == "Farm") && !(text == "HedgeMaze") && !(text == "Shop") && !(text == "Bathroom") && !(text == "Graveyard"))
			{
				return false;
			}
			if (text == "Lake")
			{
				bool flag2 = false;
				for (int j = 0; j < this.levelChunks.Count; j++)
				{
					if ((this.levelChunks[j].description == "Lake" || this.levelChunks[j].description == "Island") && Vector2.Distance(this.levelChunks[j].chunkPos, myNewPos) <= this.chunkSize * 2f)
					{
						flag2 = true;
					}
				}
				return !flag2;
			}
			return true;
		}
		else if (this.gc.levelTheme == 3)
		{
			if (text != "Generic")
			{
				if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Greenhouse" || text == "Farm" || text == "Shack" || text == "Lab" || text == "Prison" || text == "Armory" || text == "Apartments" || text == "OfficeBuilding" || text == "DrugDen" || text == "House" || text == "Hospital" || text == "Bank" || text == "TVStation" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit" || text == "PodiumPark" || text == "MayorOffice" || text == "MayorHouse")
				{
					return false;
				}
				if (num >= 3 && text == "Temp")
				{
					return false;
				}
				if (num >= 2 && (text == "Bar" || text == "Casino" || text == "Hotel"))
				{
					return false;
				}
				if (num >= 1 && (text == "Bank" || text == "Bathroom" || text == "Graveyard" || text == "Hideout" || text == "PoliceStation" || text == "Shop" || text == "SlaveShop" || text == "Arena" || text == "DanceClub" || text == "MusicHall" || text == "Arcade" || text == "IceRink" || text == "MovieTheater" || text == "Church" || text == "CityPark" || text == "Mall" || text == "FireStation"))
				{
					return false;
				}
			}
		}
		else if (this.gc.levelTheme == 4)
		{
			if (text != "Generic")
			{
				if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Farm" || text == "Shack" || text == "Prison" || text == "Armory" || text == "Apartments" || text == "OfficeBuilding" || text == "DrugDen" || text == "House" || text == "Casino" || text == "Bar" || text == "Arcade" || text == "MovieTheater" || text == "Arena" || text == "DanceClub" || text == "Hotel" || text == "Hideout" || text == "PodiumPark" || text == "MayorOffice" || text == "MayorHouse")
				{
					return false;
				}
				if (num >= 5 && text == "HouseUptown")
				{
					return false;
				}
				if (num >= 3 && text == "PoliceOutpost")
				{
					return false;
				}
				if (num >= 2 && (text == "MusicHall" || text == "GatedCommunity" || text == "PrivateClub" || text == "Bathroom"))
				{
					return false;
				}
				if (num >= 1 && !this.squareMap && (text == "Bank" || text == "Graveyard" || text == "Hideout" || text == "Shop" || text == "SlaveShop" || text == "IceRink" || text == "TVStation" || text == "Church" || text == "CityPark" || text == "Mall" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "DeportationCenter" || text == "PoliceStation" || text == "ConfiscationCenter" || text == "Pit" || text == "FireStation"))
				{
					return false;
				}
			}
		}
		else if (this.gc.levelTheme == 5 && text != "Generic")
		{
			if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Greenhouse" || text == "Farm" || text == "Shack" || text == "Lab" || text == "Prison" || text == "Armory" || text == "Apartments" || text == "OfficeBuilding" || text == "DrugDen" || text == "House" || text == "Casino" || text == "Arcade" || text == "MovieTheater" || text == "Arena" || text == "Hotel" || text == "Hideout" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "Bathroom" || text == "SlaveShop" || text == "TVStation" || text == "CityPark" || text == "Hideout" || text == "IceRink" || text == "Mall" || text == "Mansion" || text == "PoliceStation" || text == "Graveyard")
			{
				return false;
			}
			if (num >= 2 && text == "HouseUptown")
			{
				return false;
			}
			if (num >= 1 && !this.squareMap && (text == "Bank" || text == "Shop" || text == "Church" || text == "Bathhouse" || text == "Zoo" || text == "PoliceStation" || text == "Pit" || text == "FireStation" || text == "DanceClub" || text == "Bar" || text == "MusicHall" || text == "PodiumPark" || text == "MayorOffice" || text == "MayorHouse" || text == "PoliceOutpost" || text == "Hospital" || text == "Shop" || text == "PrivateClub" || text == "Bathroom"))
			{
				return false;
			}
		}
		return true;
	}

	public bool LevelContainsMayor()
	{
		if (!this.setLevelContainsMayor)
		{
			if (!this.gc.customLevel)
			{
				if (this.gc.levelTheme == 5)
				{
					this.levelContainsMayor = true;
				}
			}
			else
			{
				if (this.customLevel.levelFeatures.Contains("Mayor"))
				{
					this.levelContainsMayor = true;
				}
				if (!this.levelContainsMayor)
				{
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						if (this.gc.agentList[i].agentName == "Mayor")
						{
							this.levelContainsMayor = true;
							break;
						}
					}
				}
			}
			if (this.gc.loadCompleteReally)
			{
				this.setLevelContainsMayor = true;
			}
		}
		return this.levelContainsMayor;
	}

	public IEnumerator WaitForEveryoneToFinishLevel()
	{
		if (!this.gc.multiplayerMode)
		{
			this.NextLevel();
		}
		else
		{
			this.gc.playerAgent.finishedLevelRealMult = true;
			bool canExit = false;
			do
			{
				canExit = true;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (!this.gc.playerAgentList[i].finishedLevelRealMult)
					{
						canExit = false;
					}
				}
				yield return new WaitForSeconds(0.1f);
			}
			while (!canExit);
			if (this.gc.loadComplete && !this.restartingGame && !this.switchingLevel)
			{
				this.NextLevel();
			}
		}
		yield break;
	}

	public IEnumerator NextLevelDelayed()
	{
		yield return new WaitForSeconds(1f);
		this.NextLevel();
		yield break;
	}

	public void IncreaseLevel()
	{
		if (this.gc.sessionDataBig.challenges.Contains("Endless") && this.gc.sessionDataBig.curLevel == 15)
		{
			this.gc.sessionDataBig.curLevel = 1;
			Debug.Log("CURLEVEL_9: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelEndless++;
			this.gc.sessionDataBig.curLevelActual++;
			return;
		}
		if (this.gc.sessionDataBig.challenges.Contains("Endless") && this.gc.sessionDataBig.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevel == 10)
		{
			this.gc.sessionDataBig.curLevel = 1;
			Debug.Log("CURLEVEL_9.5: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelEndless++;
			this.gc.sessionDataBig.curLevelActual++;
			return;
		}
		this.gc.sessionDataBig.curLevel++;
		this.gc.sessionDataBig.curLevelEndless++;
		this.gc.sessionDataBig.curLevelActual++;
		Debug.Log("CURLEVEL_10: " + this.gc.sessionDataBig.curLevel.ToString());
	}

	public void ContinueGame()
	{
		Debug.Log("CONTINUE GAME");
		this.continueGame = true;
		this.switchingLevel = true;
		this.gc.sessionDataBig.progressedToLevel2 = true;
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.ContinueGame();
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].localPlayer)
			{
				this.gc.playerAgentList[i].statusEffects.myStatusEffectDisplay.DestroyAllDisplayPieces();
				this.gc.playerAgentList[i].statusEffects.myTraitDisplay.DestroyAllDisplayPieces();
			}
		}
		this.gc.sessionData.ClearNPCData();
		if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
		{
			this.gc.sessionDataBig.characterStartingItems1.Clear();
			this.gc.sessionDataBig.characterStartingItems2.Clear();
			this.gc.sessionDataBig.characterStartingItems3.Clear();
			this.gc.sessionDataBig.characterStartingItems4.Clear();
		}
		this.SetNextLevelSkinHair();
		this.ResetStatics();
		this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
		this.gc.audioHandler.MusicFade();
		this.gc.alienFX.ReturnToNormal();
		this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsClose();
		this.gc.SetTimeScaleZero();
	}

	public IEnumerator ContinueGame2()
	{
		if (this.mustDepleteContinue)
		{
			this.gc.saveGame.DepleteContinue();
			this.gc.saveGame.depletedContinue = false;
		}
		if (this.gc.serverPlayer)
		{
			this.gc.sessionDataBig.restoringGame = true;
			this.gc.saveGame.Load(false, this.gc.multiplayerMode);
			if (!this.gc.consoleVersion && !this.gc.usingUWP)
			{
				if (!this.gc.usingGDK)
				{
					goto IL_00E1;
				}
			}
			while (!this.gc.saveGame.loadedGame)
			{
				yield return null;
			}
			IL_00E1:
			this.gc.saveGame.loadedGame = false;
		}
		else
		{
			this.gc.sessionDataBig.restoringGame = true;
			this.gc.saveGame.LoadClient(false);
			if (!this.gc.consoleVersion && !this.gc.usingUWP)
			{
				if (!this.gc.usingGDK)
				{
					goto IL_016B;
				}
			}
			while (!this.gc.saveGame.loadedGame)
			{
				yield return null;
			}
			IL_016B:
			this.gc.saveGame.loadedGame = false;
		}
		this.gc.loadedClientData = false;
		this.gc.sessionData.gotData = true;
		this.gc.sessionDataBig.nextLevelType = "Normal";
		if (this.gc.serverPlayer)
		{
			this.gc.loadLevel.IncreaseLevel();
		}
		base.StartCoroutine(this.gc.mainGUI.proTip.SetProTipLevelEnd());
		yield break;
	}

	public void NextLevel()
	{
		if (this.gc.wasLevelEditingLevel || this.gc.wasLevelEditingChunk)
		{
			this.gc.levelEditor.ReturnToLevelEditor();
			return;
		}
		if (this.gc.customCampaign && this.gc.finishedCustomCampaign)
		{
			if (this.gc.wasLevelEditing)
			{
				this.gc.levelEditor.ReturnToLevelEditor();
				return;
			}
			if (!this.gc.multiplayerMode)
			{
				this.gc.loadLevel.QuitToMainMenu("CustomCampaign");
			}
			return;
		}
		else
		{
			if (this.gc.ending.endingState == 0)
			{
				if (!this.switchingLevel)
				{
					Debug.Log("NextLevel");
					this.switchingLevel = true;
					if (this.gc.menuGUI.onMenu)
					{
						this.gc.menuGUI.CloseAllMenus();
						this.gc.menuGUI.CloseMainMenu();
					}
					this.gc.sessionDataBig.progressedToLevel2 = true;
					if (this.gc.multiplayerMode)
					{
						this.gc.playerAgent.objectMult.NextLevel();
					}
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						if (this.gc.playerAgentList[i].fakeDead)
						{
							this.gc.playerAgentList[i].dead = false;
						}
						else if (this.gc.playerAgentList[i].dead)
						{
							this.gc.playerAgentList[i].dead = false;
							if (this.gc.serverPlayer || this.gc.playerAgentList[i].localPlayer)
							{
								this.gc.playerAgentList[i].ghost = true;
								this.gc.playerAgentList[i].objectSprite.agentColorDirty = true;
								this.gc.playerAgentList[i].health = 0f;
							}
						}
					}
					this.gc.loadedClientData = false;
					this.gc.sessionData.ClearNPCData();
					if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
					{
						this.gc.sessionDataBig.characterStartingItems1.Clear();
						this.gc.sessionDataBig.characterStartingItems2.Clear();
						this.gc.sessionDataBig.characterStartingItems3.Clear();
						this.gc.sessionDataBig.characterStartingItems4.Clear();
					}
					this.SetNextLevelSkinHair();
					this.ResetStatics();
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						if (this.gc.playerAgentList[j].statusEffects.hasStatusEffect("OweCops1") || this.gc.playerAgentList[j].statusEffects.hasStatusEffect("OweCops2"))
						{
							this.gc.sessionData.nextLevelExtraCops = true;
							break;
						}
					}
					if (this.gc.serverPlayer)
					{
						this.gc.ChangeStockPrice("Random");
					}
					this.gc.SetMainStockPrice();
					int k = 0;
					while (k < this.gc.playerAgentList.Count)
					{
						if (this.gc.multiplayerMode)
						{
							try
							{
								this.gc.sessionData.Store(this.gc.playerAgentList[k].playerColor, null, true);
								goto IL_0446;
							}
							catch
							{
								string text = "NextLevel Store Error: ";
								Agent agent = this.gc.playerAgentList[k];
								Debug.LogError(text + ((agent != null) ? agent.ToString() : null));
								goto IL_0446;
							}
							goto IL_041E;
						}
						goto IL_041E;
						IL_0446:
						k++;
						continue;
						IL_041E:
						this.gc.sessionData.Store(this.gc.playerAgentList[k].isPlayer, null, true);
						goto IL_0446;
					}
					this.gc.analyticsFunctions.SendData("EndLevel");
					this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
					this.gc.audioHandler.MusicFade();
					this.gc.alienFX.ReturnToNormal();
					this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsClose();
					this.gc.SetTimeScaleZero();
				}
				return;
			}
			if (this.gc.sessionDataBig.dailyRun)
			{
				this.gc.loadLevel.QuitToMainMenu("DidDailyRun");
				return;
			}
			if (this.gc.wasLevelEditing)
			{
				this.gc.levelEditor.ReturnToLevelEditor();
				return;
			}
			if (this.gc.customCampaign)
			{
				this.gc.loadLevel.QuitToMainMenu("CustomCampaign");
				return;
			}
			this.RestartGame(0);
			return;
		}
	}

	public void LoadLevel2()
	{
		if (this.gc.customLevel)
		{
			for (int i = 0; i < this.customLevel.levelMutators.Count; i++)
			{
				string text = this.customLevel.levelMutators[i];
				this.gc.challenges.Remove(text);
				this.gc.sessionDataBig.challenges.Remove(text);
				this.gc.sessionDataBig.originalChallenges.Remove(text);
			}
		}
		if (this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial")
		{
			this.gc.saveGame.Save();
		}
		if (this.gc.consoleVersion)
		{
			this.gc.unlocks.SaveUnlockData();
		}
		this.gc.sessionDataBig.nextLevelType = "Normal";
		this.IncreaseLevel();
		base.StartCoroutine(this.gc.mainGUI.proTip.SetProTipLevelEnd());
	}

	public IEnumerator WaitForEveryoneToSelectCharacter(int myLevel)
	{
		if (!this.waitingForEveryoneToSelectCharacter)
		{
			this.waitingForEveryoneToSelectCharacter = true;
			if (!this.gc.multiplayerMode)
			{
				this.RestartGame(myLevel);
			}
			else
			{
				bool canExit = false;
				do
				{
					canExit = true;
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						Agent agent = this.gc.playerAgentList[i];
						if (agent.multNextCharacter == "" || agent.multNextCharacter == null)
						{
							canExit = false;
						}
					}
					if (!canExit)
					{
						yield return new WaitForSeconds(0.1f);
					}
				}
				while (!canExit);
				if (this.gc.sessionDataBig.elevatorLevel != -1)
				{
					this.gc.sessionDataBig.comingFromElevator = true;
				}
				base.StartCoroutine(this.WaitForEveryoneToSelectCharacter2(myLevel));
			}
		}
		yield break;
	}

	public IEnumerator WaitForEveryoneToSelectCharacter2(int myLevel)
	{
		bool canExit = false;
		bool cancelCheck = false;
		this.gc.playerAgent.finalCheckBeforSceneChangeMult = true;
		this.gc.playerAgent.objectMult.CallRpcFinalCheckBeforSceneChange();
		bool flag = true;
		if (this.gc.chatLog.scrollBar.value != 0f && this.gc.chatLog.scrollBarGo.activeSelf)
		{
			flag = false;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatCommand");
		this.gc.chatLog.AddChatlogText(this.gc.nameDB.GetName("MultMsg_ExitingLevel", "Interface"), flag);
		do
		{
			canExit = true;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent.multNextCharacter == "" || agent.multNextCharacter == null)
				{
					cancelCheck = true;
				}
				if (!agent.finalCheckBeforSceneChangeMult)
				{
					canExit = false;
				}
			}
			if (!canExit && !cancelCheck)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		while (!canExit && !cancelCheck);
		if (!cancelCheck)
		{
			this.waitingForEveryoneToSelectCharacter = false;
			this.RestartGame(myLevel);
		}
		else
		{
			this.gc.playerAgent.objectMult.CallRpcCancelFinalCheckBeforeSceneChange();
			this.waitingForEveryoneToSelectCharacter = false;
			base.StartCoroutine(this.WaitForEveryoneToSelectCharacter(myLevel));
		}
		yield break;
	}

	public void SetNextLevelSkinHair()
	{
		for (int i = 0; i < 10; i++)
		{
			this.gc.sessionDataBig.hairType[i] = this.nextHairType[i];
			this.gc.sessionDataBig.hairColor[i] = this.nextHairColor[i];
			this.gc.sessionDataBig.facialHairColor[i] = this.nextFacialHairColor[i];
			this.gc.sessionDataBig.facialHairType[i] = this.nextFacialHairType[i];
			this.gc.sessionDataBig.skinColor[i] = this.nextSkinColor[i];
			this.gc.sessionDataBig.hairColor32[i] = this.nextHairColor32[i];
			this.gc.sessionDataBig.facialHairColor32[i] = this.nextFacialHairColor32[i];
			this.gc.sessionDataBig.skinColor32[i] = this.nextSkinColor32[i];
		}
	}

	public void SaveLoadoutChanges()
	{
		try
		{
			for (int i = 1; i < 5; i++)
			{
				for (int j = 0; j < this.gc.sessionDataBig.loadoutList[i].Count; j++)
				{
					bool flag = false;
					if (i == 1)
					{
						for (int k = 0; k < this.gc.sessionDataBig.loadouts1.Count; k++)
						{
							if (this.gc.sessionDataBig.loadouts1[k] == this.gc.sessionDataBig.loadoutList[i][j].unlockName)
							{
								this.gc.sessionDataBig.loadoutList[i][j] = null;
								flag = true;
								break;
							}
						}
					}
					if (i == 2)
					{
						for (int l = 0; l < this.gc.sessionDataBig.loadouts2.Count; l++)
						{
							if (this.gc.sessionDataBig.loadouts2[l] == this.gc.sessionDataBig.loadoutList[i][j].unlockName)
							{
								this.gc.sessionDataBig.loadoutList[i][j] = null;
								flag = true;
								break;
							}
						}
					}
					if (i == 3)
					{
						for (int m = 0; m < this.gc.sessionDataBig.loadouts3.Count; m++)
						{
							if (this.gc.sessionDataBig.loadouts3[m] == this.gc.sessionDataBig.loadoutList[i][j].unlockName)
							{
								this.gc.sessionDataBig.loadoutList[i][j] = null;
								flag = true;
								break;
							}
						}
					}
					if (i == 4)
					{
						for (int n = 0; n < this.gc.sessionDataBig.loadouts4.Count; n++)
						{
							if (this.gc.sessionDataBig.loadouts4[n] == this.gc.sessionDataBig.loadoutList[i][j].unlockName)
							{
								this.gc.sessionDataBig.loadoutList[i][j] = null;
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
		}
		catch
		{
			Debug.LogError("Error Saving loadouts in RestartGame");
		}
	}

	public void RestartGame(int myLevel)
	{
		this.restartingGame = true;
		if (this.gc.menuGUI.onMenu)
		{
			this.gc.menuGUI.CloseAllMenus();
			this.gc.menuGUI.CloseMainMenu();
		}
		if (myLevel == 101 || this.reallyMustDoSceneChange || this.gc.levelType == "Attract")
		{
			this.gc.mustDoSceneChange = true;
		}
		this.randomSeedNum = 0;
		this.randomSeedLetter = "";
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.RestartGame(myLevel);
		}
		if (this.gc.multiplayerMode)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (this.gc.networkManagerB.nextCharacter[agent.playerColor - 1] == "" || this.gc.networkManagerB.nextCharacter[agent.playerColor - 1] == null)
				{
					this.gc.networkManagerB.nextCharacter[agent.playerColor - 1] = agent.agentName;
				}
			}
		}
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			if (this.gc.playerAgentList[j].localPlayer)
			{
				this.gc.playerAgentList[j].statusEffects.myStatusEffectDisplay.DestroyAllDisplayPieces();
				this.gc.playerAgentList[j].statusEffects.myTraitDisplay.DestroyAllDisplayPieces();
			}
		}
		this.SaveLoadoutChanges();
		if (!this.gc.versionText2.gameObject.activeSelf)
		{
			try
			{
				this.gc.mainGUI.HideDialogueBox();
			}
			catch
			{
			}
		}
		try
		{
			this.gc.mainGUI.transform.Find("IntroText").gameObject.SetActive(false);
		}
		catch
		{
		}
		try
		{
			this.gc.mainGUI.transform.Find("AnimatedLogo").gameObject.SetActive(false);
		}
		catch
		{
		}
		this.gc.sessionDataBig.curLevel = myLevel;
		Debug.Log("CURLEVEL_11: " + this.gc.sessionDataBig.curLevel.ToString());
		this.gc.sessionDataBig.curLevelEndless = myLevel;
		this.gc.sessionDataBig.curLevelActual = 1;
		if (this.gc.sessionDataBig.dailyRun)
		{
			this.gc.sessionDataBig.newCharacter = this.gc.sessionDataBig.dailyRunInitialCharacter;
		}
		if (this.gc.levelType != "Tutorial")
		{
			this.gc.sessionData.ClearData();
		}
		this.gc.sessionData.ClearDebtAndInvestments();
		this.gc.sessionData.ClearNPCData();
		this.gc.loadedClientData = false;
		this.gc.sessionData.gotData = false;
		this.gc.sessionData.usedChunks.Clear();
		if (!this.gc.sessionDataBig.dailyRun)
		{
			for (int k = 0; k < this.gc.sessionDataBig.challengeUnlocks.Count; k++)
			{
				Unlock unlock = this.gc.sessionDataBig.challengeUnlocks[k];
				if (!unlock.unlocked)
				{
					this.gc.challenges.Remove(unlock.unlockName);
					this.gc.originalChallenges.Remove(unlock.unlockName);
					this.gc.sessionDataBig.challenges.Remove(unlock.unlockName);
				}
			}
		}
		if (this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
		{
			this.gc.sessionDataBig.challenges.Clear();
			for (int l = 0; l < this.gc.sessionDataBig.originalChallenges.Count; l++)
			{
				this.gc.sessionDataBig.challenges.Add(this.gc.sessionDataBig.originalChallenges[l]);
			}
		}
		this.gc.alienFX.ReturnToNormal();
		if (this.gc.sessionDataBig.loadoutNuggetsSpent > 0)
		{
			if (myLevel == 101 || myLevel == 0 || this.gc.challenges.Contains("SpeedRun") || this.gc.challenges.Contains("SpeedRun2"))
			{
				this.gc.sessionDataBig.nuggets += this.gc.sessionDataBig.loadoutNuggetsSpent;
				this.gc.sessionDataBig.loadouts1.Clear();
				this.gc.sessionDataBig.loadouts2.Clear();
				this.gc.sessionDataBig.loadouts3.Clear();
				this.gc.sessionDataBig.loadouts4.Clear();
			}
			this.gc.sessionDataBig.loadoutNuggetsSpent = 0;
		}
		this.gc.sessionDataBig.loadoutsForMachine1.Clear();
		this.gc.sessionDataBig.loadoutsForMachine2.Clear();
		this.gc.sessionDataBig.loadoutsForMachine3.Clear();
		this.gc.sessionDataBig.loadoutsForMachine4.Clear();
		this.gc.sessionDataBig.characterStartingItems1.Clear();
		this.gc.sessionDataBig.characterStartingItems2.Clear();
		this.gc.sessionDataBig.characterStartingItems3.Clear();
		this.gc.sessionDataBig.characterStartingItems4.Clear();
		this.ResetStatics();
		if (this.gc.serverPlayer)
		{
			if (this.gc.sessionDataBig.customData1 != null)
			{
				if (this.gc.sessionDataBig.customData1.exceededPoints)
				{
					this.gc.sessionData.charactersExceed = true;
				}
			}
			else if (this.gc.sessionDataBig.customData2 != null)
			{
				if (this.gc.sessionDataBig.customData2.exceededPoints)
				{
					this.gc.sessionData.charactersExceed = true;
				}
			}
			else if (this.gc.sessionDataBig.customData3 != null)
			{
				if (this.gc.sessionDataBig.customData3.exceededPoints)
				{
					this.gc.sessionData.charactersExceed = true;
				}
			}
			else if (this.gc.sessionDataBig.customData4 != null && this.gc.sessionDataBig.customData4.exceededPoints)
			{
				this.gc.sessionData.charactersExceed = true;
			}
		}
		if (this.gc.sessionDataBig.curLevel == 0)
		{
			this.gc.sessionData.charactersExceed = false;
		}
		this.gc.SetDailyRunText();
		this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
		this.gc.audioHandler.MusicFade();
		this.gc.mainGUI.fader.GetComponent<Fader>().FadeOut();
		this.gc.mainTimeScale = 0f;
	}

	public void RestartGame2()
	{
		if (this.gc.customLevel)
		{
			for (int i = 0; i < this.customLevel.levelMutators.Count; i++)
			{
				string text = this.customLevel.levelMutators[i];
				this.gc.challenges.Remove(text);
				this.gc.sessionDataBig.challenges.Remove(text);
				this.gc.sessionDataBig.originalChallenges.Remove(text);
			}
		}
		this.gc.saveGame.Invalidate(this.gc.multiplayerMode);
		if (this.gc.consoleVersion)
		{
			this.gc.unlocks.SaveUnlockData();
		}
		int curLevel = this.gc.sessionDataBig.curLevel;
		if (curLevel != 0)
		{
			if (curLevel != 101)
			{
				if (curLevel != 201)
				{
					this.gc.sessionDataBig.nextLevelType = "Normal";
					this.SetNextLevelSkinHair();
					goto IL_042E;
				}
				this.gc.sessionDataBig.nextLevelType = "Attract";
				this.gc.mustDoSceneChange = true;
				goto IL_042E;
			}
		}
		else
		{
			this.gc.sessionDataBig.nextLevelType = "HomeBase";
			this.gc.sessionDataBig.elevatorLevel = -1;
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				for (int j = 0; j < this.gc.networkManagerB.currentCharacter.Count; j++)
				{
					if (this.gc.networkManagerB.currentCharacter[j] != "")
					{
						this.gc.networkManagerB.nextCharacter[j] = this.gc.networkManagerB.currentCharacter[j];
						this.gc.networkManagerB.currentCharacter[j] = "";
					}
				}
			}
			try
			{
				for (int k = 0; k < this.gc.playerAgentList.Count; k++)
				{
					if (this.gc.playerAgentList[k].possessing || this.gc.playerAgentList[k].transforming)
					{
						int num = this.gc.playerAgentList[k].isPlayer;
						if (this.gc.multiplayerMode)
						{
							num = this.gc.playerAgentList[k].playerColor;
						}
						if (num == 1)
						{
							this.gc.sessionDataBig.homeBaseCustomCharacter[this.gc.playerAgentList[k].isPlayer] = this.gc.backupAgent1.customCharacterData;
						}
						else if (num == 2)
						{
							this.gc.sessionDataBig.homeBaseCustomCharacter[this.gc.playerAgentList[k].isPlayer] = this.gc.backupAgent2.customCharacterData;
						}
						else if (num == 3)
						{
							this.gc.sessionDataBig.homeBaseCustomCharacter[this.gc.playerAgentList[k].isPlayer] = this.gc.backupAgent3.customCharacterData;
						}
						else if (num == 4)
						{
							this.gc.sessionDataBig.homeBaseCustomCharacter[this.gc.playerAgentList[k].isPlayer] = this.gc.backupAgent4.customCharacterData;
						}
					}
					else
					{
						this.gc.sessionDataBig.homeBaseCustomCharacter[this.gc.playerAgentList[k].isPlayer] = this.gc.playerAgentList[k].customCharacterData;
					}
				}
				goto IL_042E;
			}
			catch
			{
				goto IL_042E;
			}
		}
		this.gc.sessionDataBig.curLevel = 0;
		this.gc.sessionDataBig.curLevelEndless = 0;
		this.gc.sessionDataBig.curLevelActual = 0;
		this.gc.sessionDataBig.ResetCharacterLooks();
		this.gc.sessionDataBig.nextLevelType = "Tutorial";
		IL_042E:
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			if (this.gc.sessionDataBig.newCharacter == "")
			{
				if (this.gc.playerAgent.possessing)
				{
					if (this.gc.playerAgent.statusEffects.customShapeShifter)
					{
						this.gc.playerAgent.agentName = "Custom";
					}
					else
					{
						this.gc.playerAgent.agentName = "ShapeShifter";
					}
				}
				this.gc.sessionDataBig.newCharacter = this.gc.playerAgent.agentName;
			}
		}
		else if (this.gc.coopMode)
		{
			if (this.gc.sessionDataBig.newCharacter == "")
			{
				if (this.gc.playerAgent.possessing)
				{
					if (this.gc.playerAgent.statusEffects.customShapeShifter)
					{
						this.gc.playerAgent.agentName = "Custom";
					}
					else
					{
						this.gc.playerAgent.agentName = "ShapeShifter";
					}
				}
				this.gc.sessionDataBig.newCharacter = this.gc.playerAgent.agentName;
			}
			if (this.gc.sessionDataBig.newCharacter2 == "")
			{
				if (this.gc.playerAgent2.possessing)
				{
					if (this.gc.playerAgent2.statusEffects.customShapeShifter)
					{
						this.gc.playerAgent2.agentName = "Custom";
					}
					else
					{
						this.gc.playerAgent2.agentName = "ShapeShifter";
					}
				}
				this.gc.sessionDataBig.newCharacter2 = this.gc.playerAgent2.agentName;
			}
		}
		else if (this.gc.fourPlayerMode)
		{
			if (this.gc.sessionDataBig.newCharacter == "")
			{
				if (this.gc.playerAgent.possessing)
				{
					if (this.gc.playerAgent.statusEffects.customShapeShifter)
					{
						this.gc.playerAgent.agentName = "Custom";
					}
					else
					{
						this.gc.playerAgent.agentName = "ShapeShifter";
					}
				}
				this.gc.sessionDataBig.newCharacter = this.gc.playerAgent.agentName;
			}
			if (this.gc.playerAgent2 != null)
			{
				if (this.gc.sessionDataBig.newCharacter2 == "")
				{
					if (this.gc.playerAgent2.possessing)
					{
						if (this.gc.playerAgent2.statusEffects.customShapeShifter)
						{
							this.gc.playerAgent2.agentName = "Custom";
						}
						else
						{
							this.gc.playerAgent2.agentName = "ShapeShifter";
						}
					}
					this.gc.sessionDataBig.newCharacter2 = this.gc.playerAgent2.agentName;
				}
				if (this.gc.sessionDataBig.newCharacter3 == "")
				{
					if (this.gc.playerAgent3.possessing)
					{
						if (this.gc.playerAgent3.statusEffects.customShapeShifter)
						{
							this.gc.playerAgent3.agentName = "Custom";
						}
						else
						{
							this.gc.playerAgent3.agentName = "ShapeShifter";
						}
					}
					this.gc.sessionDataBig.newCharacter3 = this.gc.playerAgent3.agentName;
				}
				if (this.gc.sessionDataBig.newCharacter4 == "" && !this.gc.sessionDataBig.threePlayer)
				{
					if (this.gc.playerAgent4.possessing)
					{
						if (this.gc.playerAgent4.statusEffects.customShapeShifter)
						{
							this.gc.playerAgent4.agentName = "Custom";
						}
						else
						{
							this.gc.playerAgent4.agentName = "ShapeShifter";
						}
					}
					this.gc.sessionDataBig.newCharacter4 = this.gc.playerAgent4.agentName;
				}
			}
			if (!this.gc.arcadeMode)
			{
				this.gc.sessionData.fourPlayerActive[0] = true;
				this.gc.sessionData.fourPlayerActive[1] = true;
				this.gc.sessionData.fourPlayerActive[2] = true;
				if (!this.gc.sessionDataBig.threePlayer)
				{
					this.gc.sessionData.fourPlayerActive[3] = true;
				}
			}
		}
		if (this.gc.sessionDataBig.nextLevelType == "HomeBase")
		{
			for (int l = 0; l < this.gc.playerAgentList.Count; l++)
			{
				if (this.gc.playerAgentList[l].mechFilled && this.gc.playerAgentList[l].localPlayer)
				{
					if (this.gc.playerAgentList[l].statusEffects.customShapeShifter)
					{
						this.gc.playerAgentList[l].agentName = "Custom";
					}
					else
					{
						this.gc.playerAgentList[l].agentName = "MechPilot";
					}
					if (this.gc.playerAgentList[l].localPlayer)
					{
						Agent agent = this.gc.backupAgent1;
						if (this.gc.playerAgentList[l].isPlayer == 2)
						{
							agent = this.gc.backupAgent2;
						}
						else if (this.gc.playerAgentList[l].isPlayer == 3)
						{
							agent = this.gc.backupAgent3;
						}
						else if (this.gc.playerAgentList[l].isPlayer == 4)
						{
							agent = this.gc.backupAgent4;
						}
						this.gc.playerAgentList[l].agentHitboxScript.skinColorName = agent.agentHitboxScript.skinColorName;
						this.gc.playerAgentList[l].agentHitboxScript.skinColor = agent.agentHitboxScript.skinColor;
					}
					else
					{
						this.gc.playerAgentList[l].agentHitboxScript.chooseSkinColor(this.gc.playerAgentList[l].agentName);
					}
					this.gc.sessionDataBig.skinColor[this.gc.playerAgentList[l].isPlayer] = this.gc.playerAgentList[l].agentHitboxScript.skinColorName;
					this.gc.sessionDataBig.skinColor32[this.gc.playerAgentList[l].isPlayer] = this.gc.playerAgentList[l].agentHitboxScript.skinColor;
					this.gc.sessionDataBig.newCharacter = this.gc.playerAgentList[l].agentName;
				}
			}
		}
		base.StartCoroutine(this.gc.mainGUI.proTip.SetProTipLevelEnd());
	}

	public void QuitToMainMenu()
	{
		this.QuitToMainMenu("");
	}

	public void QuitToMainMenuClearStuff()
	{
		this.gc.sessionDataBig.curLevel = 0;
		Debug.Log("CURLEVEL_12: " + this.gc.sessionDataBig.curLevel.ToString());
		this.gc.sessionDataBig.curLevelEndless = 0;
		this.gc.sessionDataBig.curLevelActual = 0;
		this.gc.sessionDataBig.elevatorLevel = -1;
		this.gc.sessionData.ClearData();
		this.gc.sessionData.ClearNPCData();
		this.gc.sessionData.gotData = false;
		this.gc.sessionData.charactersExceed = false;
		this.gc.sessionData.nextLevelFeeling = "";
		this.gc.sessionData.nextLevelExtraCops = false;
		this.gc.sessionData.didCanalHoles = false;
		this.gc.sessionData.usedChunks.Clear();
		this.gc.sessionDataBig.challenges.Clear();
		this.gc.sessionDataBig.originalChallenges.Clear();
		this.gc.sessionDataBig.startedGame = false;
		this.gc.sessionDataBig.passwordProtection = false;
		this.gc.sessionDataBig.dailyRun = false;
		this.gc.sessionDataBig.mustSelectCharacter = false;
		this.gc.sessionDataBig.nextLevelType = "";
		this.gc.sessionDataBig.coopMode = false;
		this.gc.sessionDataBig.fourPlayerMode = false;
		this.gc.sessionDataBig.threePlayer = false;
		this.gc.sessionDataBig.dailyRun = false;
		this.gc.sessionDataBig.restoringGame = false;
		this.gc.sessionDataBig.restoringClientGame = false;
		this.gc.sessionDataBig.comingFromElevator = false;
		this.gc.sessionDataBig.userSetSeed = "";
		this.gc.sessionDataBig.multiplayerMode = false;
		this.gc.sessionDataBig.banList.Clear();
		for (int i = 0; i < 10; i++)
		{
			this.gc.sessionDataBig.hairType[i] = "";
			this.gc.sessionDataBig.hairColor[i] = "";
			this.gc.sessionDataBig.facialHairColor[i] = "";
			this.gc.sessionDataBig.facialHairType[i] = "";
			this.gc.sessionDataBig.skinColor[i] = "";
			this.gc.sessionDataBig.hairColor32[i] = Color.clear;
			this.gc.sessionDataBig.facialHairColor32[i] = Color.clear;
			this.gc.sessionDataBig.skinColor32[i] = Color.clear;
		}
	}

	public void ResetStatics()
	{
		this.gc.recentlyHitAgents.Clear();
		try
		{
			Door.freerAgent = null;
		}
		catch
		{
		}
		try
		{
			Door.playerFreed = false;
		}
		catch
		{
		}
		try
		{
			Door.freedPrisoners = 0;
		}
		catch
		{
		}
		try
		{
			Fire.AgentCollisions.Clear();
		}
		catch
		{
		}
		try
		{
			Movement.recentlySpilledAngles.Clear();
		}
		catch
		{
		}
		try
		{
			MovieScreen.movieScreenAnimationCountdown = 0f;
		}
		catch
		{
		}
		try
		{
			MovieScreen.movieScreenAnimationCountedDown = false;
		}
		catch
		{
		}
		try
		{
			MenuButtonHelper.biggestSize = 0f;
		}
		catch
		{
		}
		try
		{
			MenuButtonHelper.biggestSize2 = 0f;
		}
		catch
		{
		}
		try
		{
			MenuButtonHelper.revertBiggestSize = false;
		}
		catch
		{
		}
		try
		{
			MenuButtonHelper.revertBiggestSize2 = false;
		}
		catch
		{
		}
		try
		{
			SelectableHelper.biggestSize = 0f;
		}
		catch
		{
		}
		try
		{
			SelectableHelper.biggestSize2 = 0f;
		}
		catch
		{
		}
		try
		{
			SelectableHelper.revertBiggestSize = false;
		}
		catch
		{
		}
		try
		{
			SelectableHelper.revertBiggestSize2 = false;
		}
		catch
		{
		}
		try
		{
			WeaponSelectImage.weaponSelectNumTotal = 0;
		}
		catch
		{
		}
		try
		{
			ObjectMultAgent.primaryObserversList.Clear();
		}
		catch
		{
		}
		try
		{
			NetworkVisibilityPlayer.primaryObserversList.Clear();
		}
		catch
		{
		}
	}

	public void ClientSaveQuit()
	{
		if (!this.gc.serverPlayer && this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial" && this.gc.loadComplete && !this.gc.gettingInvitedToGame)
		{
			try
			{
				if (this.gc.playerAgent.mechFilled)
				{
					this.gc.playerAgent.statusEffects.MechTransformBack(false);
				}
				else if (this.gc.playerAgent.transforming)
				{
					this.gc.playerAgent.statusEffects.WerewolfTransformBack(false);
				}
				else if (this.gc.playerAgent.possessing)
				{
					this.gc.playerAgent.statusEffects.Depossess(this.gc.playerAgent.inventory.FindItem("Depossessor"), false);
				}
				this.gc.sessionData.Store(this.gc.playerAgent.playerColor, null, false);
				if (!this.gc.playerAgent.finishedLevel)
				{
					this.gc.saveGame.Save();
				}
			}
			catch
			{
				string text = "Error storing data during QuitToMainMenu: ";
				Agent playerAgent = this.gc.playerAgent;
				Debug.LogError(text + ((playerAgent != null) ? playerAgent.ToString() : null));
			}
		}
	}

	public void QuitToMainMenu(string quitReason)
	{
		Debug.Log("QuitToMainMenu");
		if (this.quittingToMainMenu)
		{
			return;
		}
		this.quittingToMainMenu = true;
		this.switchLevelMessage = "LoadingMainMenu";
		this.gc.proTip.SetActualText();
		this.gc.dialogueBox.gameObject.SetActive(false);
		this.gc.proTip.protipEscText.gameObject.SetActive(false);
		this.gc.proTip.protipEscTextJ.gameObject.SetActive(false);
		this.gc.proTip.protipEscImage.gameObject.SetActive(false);
		try
		{
			this.gc.menuGUI.transform.Find("BlackScreen").GetComponent<CanvasGroup>().alpha = 1f;
			this.gc.menuGUI.transform.Find("BlackScreen").GetComponent<CanvasGroup>().blocksRaycasts = true;
			if (!this.gc.menuGUI.onMenu)
			{
				this.gc.menuGUI.OpenMainMenu();
			}
			this.gc.audioHandler.StopAllSounds();
			this.gc.audioHandler.MusicStop();
			this.gc.alienFX.ReturnToNormal();
		}
		catch
		{
		}
		if (this.gc.sessionDataBig.loadoutNuggetsSpent > 0)
		{
			this.gc.sessionDataBig.nuggets += this.gc.sessionDataBig.loadoutNuggetsSpent;
			this.gc.sessionDataBig.loadoutNuggetsSpent = 0;
		}
		try
		{
			this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadedOut", -1, 0f);
			this.gc.mainGUI.fader.GetComponent<Fader>().AddLetterboxSides();
		}
		catch
		{
		}
		if (this.mustInvalidateSave)
		{
			this.gc.saveGame.Invalidate(this.gc.multiplayerMode);
		}
		else if (this.mustDepleteContinue)
		{
			this.gc.saveGame.DepleteContinue();
			this.gc.saveGame.depletedContinue = false;
		}
		this.ClientSaveQuit();
		if (this.gc.streamingWorld && this.gc.serverPlayer)
		{
			this.gc.saveLoadStreaming.UpdateCurrentAgentsObjects();
			this.gc.saveLoadStreaming.SaveTiles();
		}
		this.restartingGame = true;
		if (this.gc.wasLevelEditing)
		{
			this.gc.chunkLoadBasic.chunkListBasicTemp.Clear();
		}
		this.gc.sessionDataBig.levelEditing = false;
		this.gc.sessionDataBig.quitToMainMenuReason = quitReason;
		this.gc.sessionDataBig.useCustomLevelChunks = false;
		this.gc.sessionDataBig.useOnlyChunkPackChunks = false;
		if (!this.gc.sessionDataBig.finishedTutorial)
		{
			this.gc.sessionDataBig.finishedTutorial = true;
			this.gc.unlocks.SaveUnlockData(true);
		}
		else if (this.gc.consoleVersion && quitReason != "ChangeSaveSlot" && quitReason != "DeleteUnlockData")
		{
			this.gc.unlocks.SaveUnlockData();
		}
		try
		{
			base.StartCoroutine(this.QuitToMainMenu2());
		}
		catch
		{
		}
		this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
		if (this.gc.multiplayerMode && this.gc.playerAgent != null)
		{
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.CallRpcServerQuit();
			}
			else
			{
				this.gc.playerAgent.objectMult.QuitToMainMenu();
			}
		}
		this.gc.mainTimeScale = 0f;
	}

	private IEnumerator QuitToMainMenu2()
	{
		if (this.gc.proTip != null)
		{
			yield return null;
		}
		this.QuitToMainMenuClearStuff();
		this.ResetStatics();
		this.gc.sessionDataBig.newCharacter = "";
		this.gc.sessionDataBig.newCharacter2 = "";
		this.gc.sessionDataBig.customData1 = null;
		this.gc.sessionDataBig.customData2 = null;
		this.gc.sessionDataBig.customData3 = null;
		this.gc.sessionDataBig.customData4 = null;
		if (this.gc.usingUWP)
		{
			while (this.gc.uwpFunctions.savingData)
			{
				yield return null;
			}
		}
		if (this.gc.usingGDK)
		{
			while (this.gc.gdkFunctions.savingData)
			{
				yield return null;
			}
		}
		if (!this.gc.multiplayerMode)
		{
			if (this.gc.networkManagerUWP == null)
			{
				Debug.Log("Instantiate NetworkManager (LoadLevel)");
				this.gc.InstantiateNetworkManager();
			}
			else
			{
				Debug.Log("Destroy NetworkManager (LoadLevel)");
				this.gc.networkManagerB.DestroyNetworkManager(true);
			}
			if (this.gc.noSceneChangeReturn)
			{
				this.gc.returningToMainMenu = true;
				this.gc.multiplayerMode = false;
				this.gc.coopMode = false;
				this.gc.fourPlayerMode = false;
				Fader component = this.gc.mainGUI.fader.GetComponent<Fader>();
				this.gc.mainGUI.invInterface.HideCursorText();
				this.gc.levelEnded = true;
				component.GetComponent<Animator>().enabled = true;
				component.GetComponent<Canvas>().enabled = true;
				component.StartCoroutine(component.RecentlyFadedOut());
				this.gc.audioHandler.StopAllSounds();
				component.StartCoroutine(this.gc.mainGUI.proTip.SetProTipLevelEnd());
				this.gc.mainTimeScale = 0f;
				this.gc.mainGUI.menuGUI.titleScreen = true;
			}
			else
			{
				this.gc.loadLevel.LoadScene("BetweenLevels");
			}
		}
		else
		{
			Debug.Log("MULTIPLAYER QUIT");
			this.gc.sessionDataBig.multiplayerMode = false;
			if (this.gc.serverPlayer)
			{
				this.gc.sessionDataBig.progressedToLevel2 = false;
				this.gc.networkManagerB.StopHostingExtra();
				Debug.Log("StopHost");
				if (this.gc.noSceneChangeReturn)
				{
					this.gc.returningToMainMenu = true;
					this.gc.multiplayerMode = false;
					this.gc.coopMode = false;
					this.gc.fourPlayerMode = false;
					Fader component2 = this.gc.mainGUI.fader.GetComponent<Fader>();
					this.gc.mainGUI.invInterface.HideCursorText();
					this.gc.levelEnded = true;
					component2.GetComponent<Animator>().enabled = true;
					component2.GetComponent<Canvas>().enabled = true;
					component2.StartCoroutine(component2.RecentlyFadedOut());
					this.gc.audioHandler.StopAllSounds();
					component2.StartCoroutine(this.gc.mainGUI.proTip.SetProTipLevelEnd());
					this.gc.mainTimeScale = 0f;
					this.gc.mainGUI.menuGUI.titleScreen = true;
				}
				else
				{
					this.gc.loadLevel.LoadScene("BetweenLevels");
				}
			}
			else
			{
				this.gc.networkManagerB.StopClientingExtra();
				if (this.gc.noSceneChangeReturn)
				{
					this.gc.returningToMainMenu = true;
					this.gc.multiplayerMode = false;
					this.gc.coopMode = false;
					this.gc.fourPlayerMode = false;
					Fader component3 = this.gc.mainGUI.fader.GetComponent<Fader>();
					this.gc.mainGUI.invInterface.HideCursorText();
					this.gc.levelEnded = true;
					component3.GetComponent<Animator>().enabled = true;
					component3.GetComponent<Canvas>().enabled = true;
					component3.StartCoroutine(component3.RecentlyFadedOut());
					this.gc.audioHandler.StopAllSounds();
					component3.StartCoroutine(this.gc.mainGUI.proTip.SetProTipLevelEnd());
					this.gc.mainTimeScale = 0f;
					this.gc.mainGUI.menuGUI.titleScreen = true;
				}
				else
				{
					SceneManager.LoadScene("BetweenLevels");
				}
			}
		}
		yield break;
	}

	public void LoadScene(string sceneName)
	{
		if (this.gc.sessionData != null)
		{
			this.gc.sessionData.StopAllCoroutines();
		}
		if (this.gc.sessionDataBig != null)
		{
			this.gc.sessionDataBig.StopAllCoroutines();
		}
		SceneManager.LoadScene(sceneName);
	}

	private IEnumerator MultQuitFailSafe()
	{
		int num;
		for (int i = 0; i < 120; i = num + 1)
		{
			yield return null;
			num = i;
		}
		Debug.Log("Used StopClient FailSafe");
		this.gc.loadLevel.LoadScene("BetweenLevels");
		yield break;
	}

	private IEnumerator UpdateAIOffsetGroups()
	{
		int curGroup = 0;
		float waitTime = 0.01666667f;
		for (int i = 0; i < 6; i++)
		{
			this.AIOffsetGroups[i] = new List<Agent>();
		}
		for (;;)
		{
			for (int j = 0; j < this.AIOffsetGroups[curGroup].Count; j++)
			{
				Agent agent = null;
				try
				{
					agent = this.AIOffsetGroups[curGroup][j];
					agent.brainUpdate.MyUpdate();
					agent.combat.CombatCheck();
					agent.pathfindingAI.UpdateTargetPosition();
				}
				catch
				{
					string text = "AI Update Error: ";
					Agent agent2 = agent;
					Debug.LogError(text + ((agent2 != null) ? agent2.ToString() : null));
				}
			}
			yield return new WaitForSeconds(waitTime);
			int num = curGroup;
			curGroup = num + 1;
			if (curGroup >= 6)
			{
				curGroup = 0;
			}
		}
		yield break;
	}

	private void Update()
	{
		if (this.spawnFromPreviousLevel)
		{
			this.spawnFromPreviousLevel = false;
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				base.StartCoroutine(this.SpawnEmployedAgentsWait());
				return;
			}
			this.SpawnEmployedAgents();
		}
	}
}
