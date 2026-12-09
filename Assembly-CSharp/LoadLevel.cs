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
			if (!this.gc.wasLevelEditingChunk)
			{
				foreach (ChunkData chunkData in this.gc.chunkLoadBasic.chunkListBasic)
				{
					if (chunkData.shape == 10 || chunkData.shape == 11 || chunkData.shape == 21)
					{
						this.chunkListBasic.Add(chunkData);
					}
					this.chunkListBasicBackup.Add(chunkData);
				}
			}
		}
		else
		{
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
		}
		if (this.gc.sessionDataBig.useCustomLevelChunks)
		{
			foreach (ChunkPackData chunkPackData in this.chunkPacks)
			{
				foreach (ChunkData chunkData5 in chunkPackData.chunkList)
				{
					bool flag = true;
					foreach (ChunkData chunkData6 in this.chunkListBasic)
					{
						if (chunkData6.chunkName == chunkData5.chunkName)
						{
							flag = false;
							break;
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
		if (!this.gc.serverPlayer)
		{
			Debug.Log(string.Concat(new object[]
			{
				"LoadStuff - RandomSeedLetter: ",
				this.gc.playerAgent.oma.randomSeedLetter,
				" - randomSeedNum: ",
				this.gc.playerAgent.oma.randomSeedNum,
				" - clientDifficulty: ",
				this.gc.playerAgent.oma.clientDifficulty,
				" - curLevel: ",
				this.gc.playerAgent.oma.curLevel,
				" - curLevelEndless: ",
				this.gc.playerAgent.oma.curLevelEndless,
				" - levelFeeling: ",
				this.gc.playerAgent.oma.convertIntToLevelFeeling(this.gc.playerAgent.oma.levelFeeling),
				" - levelType: ",
				this.gc.playerAgent.oma.convertIntToLevelType(this.gc.playerAgent.oma.levelType),
				" - serverVersion: ",
				this.gc.playerAgent.oma.serverVersion,
				" - pvp: ",
				this.gc.playerAgent.oma.pvp,
				" - serverInitiallyFull: ",
				this.gc.playerAgent.oma.serverInitiallyFull,
				" - notReadyToEnterLevel: ",
				this.gc.playerAgent.oma.notReadyToEnterLevel,
				" - finishedLevel: ",
				this.gc.playerAgent.oma.finishedLevel
			}));
			string text = this.gc.playerAgent.oma.serverVersion;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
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
				}
				catch
				{
				}
			}
			else if (this.gc.playerAgent.oma.serverVersion.Contains("^") || this.gc.playerAgent.oma.serverVersion.Contains("#"))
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
						text5 = text5.Replace("_xxD", string.Empty);
						flag2 = true;
					}
					if (text3 == text5)
					{
						this.customCampaign = this.gc.menuGUI.LoadFileCampaign(text5, flag2);
						if (text4 == this.customCampaign.versionNum.ToString())
						{
							flag = true;
							this.gc.customCampaign = true;
							if (!this.gc.serverPlayer)
							{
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
									}
								}
								else if (!(this.customCampaign.character == "None") && !(this.customCampaign.character == string.Empty) && this.customCampaign.character != null && !(this.customCampaign.character == "PlayerChooses"))
								{
									if (!this.gc.clientRestoringCharacter)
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
									}
								}
							}
							break;
						}
					}
				}
				if (!flag)
				{
					this.QuitToMainMenu("WrongCustomContent");
					return;
				}
				if (this.customCampaign != null)
				{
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
					}
					catch
					{
					}
				}
			}
			else if (text2 == "Cpk")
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
							text6 = text6.Replace("_xxD", string.Empty);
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
			}
			else
			{
				base.StartCoroutine(this.loadStuff2());
			}
		}
		else
		{
			this.gc.pvp = this.gc.sessionDataBig.pvp;
			base.StartCoroutine(this.loadStuff2());
		}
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
		for (int num = 0; num < this.gc.sessionData.usedChunks.Count; num++)
		{
			this.usedChunksBeforeLevelLoad.Add(this.gc.sessionData.usedChunks[num]);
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
		if ((this.gc.sessionData.gameCode == string.Empty || this.gc.sessionData.gameCode == null) && this.gc.serverPlayer)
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
				Debug.Log("Num Seed: " + this.randomSeedNum);
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else if (this.gc.sessionDataBig.userSetSeed != string.Empty && this.gc.sessionDataBig.userSetSeed != null)
			{
				this.randomSeedNum = this.gc.sessionDataBig.userSetSeed.GetHashCode();
				this.randomSeedLetter = this.gc.sessionDataBig.userSetSeed;
				Debug.Log("Letter Seed: " + this.gc.sessionDataBig.userSetSeed);
				Debug.Log("Num Seed: " + this.randomSeedNum);
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else if (this.gc.seedNum != 0)
			{
				this.randomSeedNum = this.gc.seedNum;
				Debug.Log("Num Seed: " + this.randomSeedNum);
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else if (this.gc.seedString != string.Empty)
			{
				this.randomSeedNum = this.gc.seedString.GetHashCode();
				this.randomSeedLetter = this.gc.seedString;
				Debug.Log("Letter Seed: " + this.gc.seedString);
				Debug.Log("Num Seed: " + this.randomSeedNum);
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else
			{
				string text = string.Empty;
				for (int num2 = 0; num2 < 8; num2++)
				{
					int num3 = global::UnityEngine.Random.Range(0, 26);
					char c = (char)(97 + num3);
					text += c;
				}
				this.randomSeedLetter = text;
				this.randomSeedNum = text.GetHashCode();
				Debug.Log("Letter Seed: " + this.randomSeedLetter);
				Debug.Log("Num Seed: " + this.randomSeedNum);
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
		}
		else if (!this.gc.serverPlayer)
		{
			Debug.Log("Num Seed: " + this.randomSeedNum);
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
			Debug.Log("Num Seed: " + this.randomSeedNum);
			global::UnityEngine.Random.InitState(this.randomSeedNum);
			Debug.Log("HEEERE4");
		}
		Debug.Log(string.Concat(new object[] { "RANDOM SEED: ", this.randomSeedLetter, " - ", this.randomSeedNum }));
		Debug.Log(string.Concat(new object[]
		{
			"LEVEL NUM: ",
			this.gc.sessionDataBig.curLevel,
			" - ",
			this.gc.sessionDataBig.curLevelEndless,
			" (Endless)"
		}));
		Debug.Log(string.Concat(new object[]
		{
			"RANDOM NUMBER: ",
			global::UnityEngine.Random.Range(0, 1000),
			" - ",
			this.gc.rnd.loadedRandomnessEarly
		}));
		if (this.gc.challenges.Count > 0)
		{
			string text2 = "Mutators: ";
			for (int num4 = 0; num4 < this.gc.challenges.Count; num4++)
			{
				text2 += this.gc.challenges[num4];
				if (num4 != this.gc.challenges.Count - 1)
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
					Debug.Log(string.Concat(new object[]
					{
						"Trying to load custom level: ",
						this.customCampaign.levelList.Count,
						" - ",
						this.gc.sessionDataBig.curLevelEndless - 1
					}));
					for (int num5 = 0; num5 < this.customCampaign.levelList.Count; num5++)
					{
						if (this.customCampaign.levelList[num5].levelName == this.customCampaign.levelNameList[this.gc.sessionDataBig.curLevelEndless - 1])
						{
							if (this.customCampaign.levelList[num5].randomizeLevelContent)
							{
								this.customLevel = this.customCampaign.levelList[num5];
								this.gc.customLevel = true;
								Debug.LogError("Loaded Custom Level: Random Content");
							}
							else
							{
								this.customLevel = this.customCampaign.levelList[num5];
								this.gc.customLevel = true;
								Debug.Log(string.Concat(new object[]
								{
									"Loaded Custom Level: ",
									this.gc.sessionDataBig.curLevelEndless,
									" - ",
									this.customLevel.levelName
								}));
							}
							flag = true;
						}
					}
					if (!flag)
					{
						Debug.LogError("Couldn't load custom level (Error 1): " + this.gc.sessionDataBig.curLevelEndless);
					}
				}
				catch
				{
					this.customLevel = null;
					this.gc.customLevel = false;
					Debug.LogError("Couldn't load custom level (Error 2): " + this.gc.sessionDataBig.curLevelEndless);
				}
				for (int num6 = 0; num6 < this.customCampaign.mutatorList.Count; num6++)
				{
					if (!this.gc.challenges.Contains(this.customCampaign.mutatorList[num6]))
					{
						this.gc.challenges.Add(this.customCampaign.mutatorList[num6]);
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
				for (int num7 = 0; num7 < this.customLevel.levelMutators.Count; num7++)
				{
					if (!this.gc.challenges.Contains(this.customLevel.levelMutators[num7]))
					{
						this.gc.challenges.Add(this.customLevel.levelMutators[num7]);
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
				GameObject myChunkPrefab = this.gc.chunkLoad.tutorialLevel;
				GameObject myPlayfieldChunk = global::UnityEngine.Object.Instantiate<GameObject>(myChunkPrefab, base.transform.position, base.transform.rotation);
				myPlayfieldChunk.transform.position = new Vector2(51.2f - this.halfTileSize, 51.2f - this.halfTileSize);
				myPlayfieldChunk.name = "ChunkStatic";
				myPlayfieldChunk.transform.parent = this.gc.chunksNest.transform;
				myPlayfieldChunk.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
				this.staticChunk = myPlayfieldChunk.GetComponent<Chunk>();
				this.gc.levelTheme = 0;
				IEnumerator enumerator = myPlayfieldChunk.transform.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Transform transform = (Transform)obj;
						if (transform.GetComponent<Scenario>())
						{
							transform.gameObject.SetActive(true);
						}
					}
				}
				finally
				{
					IDisposable disposable;
					if ((disposable = enumerator as IDisposable) != null)
					{
						disposable.Dispose();
					}
				}
				Chunk chunkScript = myPlayfieldChunk.GetComponent<Chunk>();
				chunkScript.chunkID = 0;
				chunkScript.chunkX = 1;
				chunkScript.chunkY = 1;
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
					Debug.Log("CURLEVEL CLIENT ONLY_6: " + this.gc.sessionDataBig.curLevel);
					this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.oma.curLevelEndless;
					this.gc.levelTheme = this.gc.playerAgent.oma.levelTheme;
				}
				GameObject myChunkPrefab2 = this.gc.chunkLoad.homeBase;
				GameObject myPlayfieldChunk2 = global::UnityEngine.Object.Instantiate<GameObject>(myChunkPrefab2, base.transform.position, base.transform.rotation);
				myPlayfieldChunk2.transform.position = new Vector2(51.2f - this.halfTileSize, 51.2f - this.halfTileSize);
				myPlayfieldChunk2.name = "ChunkStatic";
				myPlayfieldChunk2.transform.parent = this.gc.chunksNest.transform;
				myPlayfieldChunk2.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
				this.staticChunk = myPlayfieldChunk2.GetComponent<Chunk>();
				IEnumerator enumerator2 = myPlayfieldChunk2.transform.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						Transform transform2 = (Transform)obj2;
						if (transform2.GetComponent<Scenario>())
						{
							transform2.gameObject.SetActive(true);
						}
					}
				}
				finally
				{
					IDisposable disposable2;
					if ((disposable2 = enumerator2 as IDisposable) != null)
					{
						disposable2.Dispose();
					}
				}
				Chunk chunkScript2 = myPlayfieldChunk2.GetComponent<Chunk>();
				chunkScript2.chunkID = 0;
				chunkScript2.chunkX = 1;
				chunkScript2.chunkY = 1;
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
			else if (this.gc.staticChunk == string.Empty)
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
					Debug.Log("CURLEVEL CLIENT ONLY_7: " + this.gc.sessionDataBig.curLevel);
					this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.oma.curLevelEndless;
					this.gc.levelTheme = this.gc.playerAgent.oma.levelTheme;
				}
				else if (this.gc.sessionDataBig.curLevel == 0)
				{
					this.gc.sessionDataBig.curLevel = 1;
					Debug.Log("CURLEVEL SERVER ONLY_8: " + this.gc.sessionDataBig.curLevel);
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
				Debug.Log(string.Concat(new object[]
				{
					"CREATING INITIAL MAP WITH SEED NUM: ",
					this.randomSeedNum,
					" - UsedChunks Count: ",
					this.gc.sessionData.usedChunks.Count
				}));
				global::UnityEngine.Random.InitState(this.randomSeedNum);
				this.CreateInitialMap();
				Debug.Log("Random Number After CreateInitialMap: " + global::UnityEngine.Random.Range(0, 1000));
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
			else if (this.gc.staticChunk != string.Empty)
			{
				GameObject myChunkPrefab3 = null;
				for (int num8 = 0; num8 < this.gc.chunkLoad.chunkList.Count; num8++)
				{
					if (this.gc.chunkLoad.chunkList[num8].name == this.gc.staticChunk)
					{
						myChunkPrefab3 = this.gc.chunkLoad.chunkList[num8];
						break;
					}
				}
				Chunk chunkScript3 = null;
				GameObject myPlayfieldChunk3 = null;
				int myShape = 0;
				if (!this.gc.levelEditing && this.gc.staticChunk != "Streaming")
				{
					if (this.gc.basicSpawns)
					{
						ChunkData chunkData = null;
						for (int num9 = 0; num9 < this.chunkListBasic.Count; num9++)
						{
							if (this.chunkListBasic[num9].chunkName == this.gc.staticChunk)
							{
								chunkData = this.chunkListBasic[num9];
								break;
							}
						}
						myPlayfieldChunk3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.readChunks.chunkPrefab, base.transform.position, base.transform.rotation);
						Chunk component = myPlayfieldChunk3.GetComponent<Chunk>();
						myPlayfieldChunk3.name = chunkData.chunkName;
						component.shape = chunkData.shape;
						myShape = component.shape;
						component.description = chunkData.description;
						component.functionType = chunkData.functionType;
						component.spawnerList = chunkData.spawnerList;
						try
						{
							component.userCreated = chunkData.userCreated;
						}
						catch
						{
						}
						try
						{
							component.customCharacterList = chunkData.customCharacterList;
						}
						catch
						{
						}
						chunkScript3 = component;
						for (int num10 = 0; num10 < component.spawnerList.Count; num10++)
						{
							SpawnerBasic spawnerBasic = new SpawnerBasic();
							this.gc.readChunks.CopySpawnerData(component.spawnerList[num10], spawnerBasic);
							spawnerBasic.spawnerID = this.gc.spawnerCount++;
							this.gc.spawnerBasicList.Add(spawnerBasic);
							this.gc.loadLevel.spawnersBasic.Add(spawnerBasic);
							spawnerBasic.startingChunk = 1;
							spawnerBasic.startingChunkReal = chunkScript3;
						}
					}
					else
					{
						myPlayfieldChunk3 = global::UnityEngine.Object.Instantiate<GameObject>(myChunkPrefab3, base.transform.position, base.transform.rotation);
						chunkScript3 = myPlayfieldChunk3.GetComponent<Chunk>();
						if (myPlayfieldChunk3.name.Contains("Long"))
						{
							myShape = 5;
						}
						else
						{
							myShape = 6;
						}
					}
					if (myShape == 5)
					{
						myPlayfieldChunk3.transform.position = new Vector2(16f + this.halfTileSize, 20.16f);
					}
					else if (myShape == 6)
					{
						myPlayfieldChunk3.transform.position = new Vector2(20.16f, 20.16f);
					}
					else
					{
						myPlayfieldChunk3.transform.position = new Vector2(16f + this.halfTileSize, 11.84f);
					}
					myPlayfieldChunk3.name = "ChunkStatic";
					myPlayfieldChunk3.transform.SetParent(this.gc.chunksNest.transform);
					myPlayfieldChunk3.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
					this.staticChunk = myPlayfieldChunk3.GetComponent<Chunk>();
					IEnumerator enumerator4 = myPlayfieldChunk3.transform.GetEnumerator();
					try
					{
						while (enumerator4.MoveNext())
						{
							object obj3 = enumerator4.Current;
							Transform transform3 = (Transform)obj3;
							if (transform3.GetComponent<Scenario>())
							{
								transform3.gameObject.SetActive(true);
							}
						}
					}
					finally
					{
						IDisposable disposable3;
						if ((disposable3 = enumerator4 as IDisposable) != null)
						{
							disposable3.Dispose();
						}
					}
					chunkScript3.chunkID = 0;
					chunkScript3.chunkX = 1;
					chunkScript3.chunkY = 1;
					int num11 = this.gc.Choose<int>(0, 1, new int[0]);
					string text3 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
					string text4 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
					if (this.gc.wasLevelEditingChunk)
					{
						num11 = 0;
						text3 = "Normal";
						text4 = "Normal";
					}
					if (num11 == 1)
					{
						myPlayfieldChunk3.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
						chunkScript3.chunkRotate = num11;
					}
					if (text3 == "Reverse")
					{
						myPlayfieldChunk3.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
						chunkScript3.chunkDirX = text3;
					}
					if (text4 == "Reverse")
					{
						myPlayfieldChunk3.transform.localScale = new Vector3(myPlayfieldChunk3.transform.localScale.x, -0.01f, 1f);
						chunkScript3.chunkDirY = text4;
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
		Debug.Log("RANDOM NUMBER 1.4: " + global::UnityEngine.Random.Range(0, 1000));
		for (int num12 = 0; num12 < this.levelSizeAxis; num12++)
		{
			for (int num13 = 0; num13 < this.levelSizeAxis; num13++)
			{
				if (this.mapChunkArray[num12, num13].chunkID != 0)
				{
				}
			}
		}
		Debug.Log("RANDOM NUMBER 1.5: " + global::UnityEngine.Random.Range(0, 1000));
		if (this.gc.basicSpawns)
		{
			Debug.Log("Spawners Length: " + this.spawnersBasic.Count);
		}
		else
		{
			Debug.Log("Spawners Length: " + this.spawners.Count);
		}
		Debug.Log("RANDOM NUMBER 1.6: " + global::UnityEngine.Random.Range(0, 1000));
		if (!this.gc.basicSpawns)
		{
			foreach (GameObject gameObject in this.spawners)
			{
				try
				{
					gameObject.GetComponent<Spawner>().startingChunk = gameObject.transform.parent.GetComponent<Chunk>().chunkID;
				}
				catch
				{
					try
					{
						gameObject.GetComponent<Spawner>().startingChunk = gameObject.transform.parent.transform.parent.GetComponent<Chunk>().chunkID;
					}
					catch
					{
						Debug.LogError("Spawner error in LoadLevel: " + gameObject);
					}
				}
			}
			foreach (GameObject gameObject2 in this.spawners)
			{
				Spawner component2 = gameObject2.GetComponent<Spawner>();
				if (component2.scenarioChunk == string.Empty)
				{
					try
					{
						component2.scenarioChunk = component2.transform.parent.GetComponent<Scenario>().scenarioChunk;
						if (component2.scenarioChoice == string.Empty)
						{
							component2.scenarioChoice = component2.transform.parent.GetComponent<Scenario>().name;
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
			for (int num14 = 0; num14 < this.gc.sessionData.bigQuestsCompleted.Count; num14++)
			{
				string text5 = this.gc.sessionData.bigQuestsCompleted[num14];
				if (text5 == "Gangbanger")
				{
				}
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log("RANDOM NUMBER 2: " + global::UnityEngine.Random.Range(0, 1000));
		int wallSpawners = 0;
		int floorSpawners = 0;
		int lightSpawners = 0;
		bool highFrameRate = true;
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		this.memoryTest = false;
		if (this.gc.streamingWorld)
		{
			this.settingUpInitialStreamingObjects = true;
			foreach (KeyValuePair<string, ObjectVar> entry2 in this.gc.objectVars.objectVarDic)
			{
				ObjectVar myObjectVar = entry2.Value;
				for (int i = 0; i < myObjectVar.initialSpawns; i++)
				{
					ObjectReal myObjectReal = this.gc.poolsScene.SpawnObjectReal(entry2.Key, this.gr.objectPrefabDic[entry2.Key], Vector3.zero).GetComponent<ObjectReal>();
					if (!myObjectReal.movingObject)
					{
						myObjectReal.gameObject.isStatic = true;
					}
					if (myObjectReal.transform.childCount != 0)
					{
						Transform child = myObjectReal.transform.GetChild(0);
						if (child.localPosition.z != -1E-06f)
						{
							child.localPosition = new Vector3(child.localPosition.x, child.localPosition.y, -1E-06f);
						}
					}
					if (myObjectVar.originalName != string.Empty && myObjectVar.originalName != null)
					{
						myObjectReal.objectRealRealName = this.gc.nameDB.GetName(myObjectVar.originalName, "Object");
					}
					else
					{
						myObjectReal.objectRealRealName = this.gc.nameDB.GetName(entry2.Key, "Object");
					}
					myObjectReal.go.SetActive(false);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
			this.gc.poolsScene.ResetPoolObjectReal();
			this.settingUpInitialStreamingObjects = false;
		}
		if (this.gc.basicSpawns)
		{
			if (highFrameRate)
			{
				List<SpawnerBasic> wallList = new List<SpawnerBasic>();
				for (int num15 = 0; num15 < this.spawnersBasic.Count; num15++)
				{
					SpawnerBasic spawnerBasic2 = this.spawnersBasic[num15];
					if (spawnerBasic2.spawnerType == "Wall")
					{
						wallList.Add(spawnerBasic2);
					}
				}
				for (int num16 = 0; num16 < wallList.Count; num16++)
				{
					SpawnerBasic spawnerBasic3 = wallList[num16];
					int num17 = global::UnityEngine.Random.Range(num16, wallList.Count);
					wallList[num16] = wallList[num17];
					wallList[num17] = spawnerBasic3;
				}
				for (int j = 0; j < wallList.Count; j++)
				{
					SpawnerBasic mySpawner = wallList[j];
					global::UnityEngine.Random.InitState(this.randomSeedNum + j);
					this.gc.basicSpawn.DetermineSpawnType(mySpawner);
					wallSpawners++;
					this.spawnersBasic.Remove(mySpawner);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
			else
			{
				for (int num18 = 0; num18 < this.spawnersBasic.Count; num18++)
				{
					SpawnerBasic spawnerBasic4 = this.spawnersBasic[num18];
					if (spawnerBasic4.spawnerType == "Wall")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic4);
						wallSpawners++;
					}
				}
			}
		}
		else if (highFrameRate)
		{
			List<Spawner> wallList2 = new List<Spawner>();
			for (int num19 = 0; num19 < this.spawners.Count; num19++)
			{
				Spawner component3 = this.spawners[num19].GetComponent<Spawner>();
				if (component3.spawnerType == "Wall")
				{
					wallList2.Add(component3);
				}
			}
			for (int num20 = 0; num20 < wallList2.Count; num20++)
			{
				Spawner spawner = wallList2[num20];
				int num21 = global::UnityEngine.Random.Range(num20, wallList2.Count);
				wallList2[num20] = wallList2[num21];
				wallList2[num21] = spawner;
			}
			for (int k = 0; k < wallList2.Count; k++)
			{
				global::UnityEngine.Random.InitState(this.randomSeedNum + k);
				Spawner mySpawner2 = wallList2[k];
				mySpawner2.DetermineSpawnType();
				wallSpawners++;
				this.spawners.Remove(mySpawner2.gameObject);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
			}
		}
		else
		{
			for (int num22 = 0; num22 < this.spawners.Count; num22++)
			{
				Spawner component4 = this.spawners[num22].GetComponent<Spawner>();
				if (component4.spawnerType == "Wall")
				{
					component4.DetermineSpawnType();
					wallSpawners++;
				}
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log(string.Concat(new object[]
		{
			"RANDOM NUMBER 2.5: ",
			global::UnityEngine.Random.Range(0, 1000),
			" - ",
			wallSpawners,
			" - ",
			this.spawners.Count
		}));
		if (this.gc.basicSpawns)
		{
			if (highFrameRate)
			{
				List<SpawnerBasic> floorList = new List<SpawnerBasic>();
				for (int num23 = 0; num23 < this.spawnersBasic.Count; num23++)
				{
					SpawnerBasic spawnerBasic5 = this.spawnersBasic[num23];
					if (spawnerBasic5.spawnerType == "Floor")
					{
						floorList.Add(spawnerBasic5);
					}
				}
				for (int num24 = 0; num24 < floorList.Count; num24++)
				{
					SpawnerBasic spawnerBasic6 = floorList[num24];
					int num25 = global::UnityEngine.Random.Range(num24, floorList.Count);
					floorList[num24] = floorList[num25];
					floorList[num25] = spawnerBasic6;
				}
				for (int l = 0; l < floorList.Count; l++)
				{
					SpawnerBasic mySpawner3 = floorList[l];
					global::UnityEngine.Random.InitState(this.randomSeedNum + l);
					this.gc.basicSpawn.DetermineSpawnType(mySpawner3);
					floorSpawners++;
					this.spawnersBasic.Remove(mySpawner3);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
			else
			{
				for (int num26 = 0; num26 < this.spawnersBasic.Count; num26++)
				{
					SpawnerBasic spawnerBasic7 = this.spawnersBasic[num26];
					if (spawnerBasic7.spawnerType == "Floor")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic7);
						floorSpawners++;
					}
				}
			}
		}
		else if (highFrameRate)
		{
			List<Spawner> floorList2 = new List<Spawner>();
			for (int num27 = 0; num27 < this.spawners.Count; num27++)
			{
				Spawner component5 = this.spawners[num27].GetComponent<Spawner>();
				if (component5.spawnerType == "Floor")
				{
					floorList2.Add(component5);
				}
			}
			for (int num28 = 0; num28 < floorList2.Count; num28++)
			{
				Spawner spawner2 = floorList2[num28];
				int num29 = global::UnityEngine.Random.Range(num28, floorList2.Count);
				floorList2[num28] = floorList2[num29];
				floorList2[num29] = spawner2;
			}
			for (int m = 0; m < floorList2.Count; m++)
			{
				Spawner mySpawner4 = floorList2[m];
				global::UnityEngine.Random.InitState(this.randomSeedNum + m);
				mySpawner4.DetermineSpawnType();
				floorSpawners++;
				this.spawners.Remove(mySpawner4.gameObject);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
			}
		}
		else
		{
			for (int num30 = 0; num30 < this.spawners.Count; num30++)
			{
				Spawner component6 = this.spawners[num30].GetComponent<Spawner>();
				if (component6.spawnerType == "Floor")
				{
					component6.DetermineSpawnType();
					floorSpawners++;
				}
			}
		}
		if (((this.gc.levelTheme == 1 || this.gc.levelTheme == 3 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && this.gc.staticChunk == string.Empty && this.gc.levelType == "Normal") || this.gc.playerAgent.oma.hasTracks)
		{
			this.hasTracks = true;
		}
		if (this.gc.customLevel)
		{
			for (int num31 = 0; num31 < this.customLevel.levelFeatures.Count; num31++)
			{
				if (this.customLevel.levelFeatures[num31].Contains("Tracks"))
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
		Debug.Log("RANDOM NUMBER 3.5: " + global::UnityEngine.Random.Range(0, 1000));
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
			for (int num32 = 0; num32 < randomList.elementListDefinition.Count; num32++)
			{
				RandomElement randomElement = randomList.elementListDefinition[num32];
				SyringeReference syringeReference = new SyringeReference();
				syringeReference.myEffect = randomElement.rName;
				int num33 = global::UnityEngine.Random.Range(0, this.gc.syringeColorsAvailable.Count - 1);
				syringeReference.myColor = this.gc.syringeColorsAvailable[num33];
				this.gc.syringeReferences.Add(syringeReference);
				this.gc.sessionData.syringeReferences.Add(syringeReference);
				this.gc.syringeColorsAvailable.RemoveAt(num33);
			}
		}
		else if (this.gc.multiplayerMode)
		{
			RandomList randomList2 = this.gc.randomSelection.randomListTable["SyringeContents"];
			for (int num34 = 0; num34 < randomList2.elementListDefinition.Count; num34++)
			{
				int num35 = global::UnityEngine.Random.Range(0, this.gc.syringeColorsAvailable.Count - 1);
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log("RANDOM NUMBER 4: " + global::UnityEngine.Random.Range(0, 1000));
		if (this.gc.basicSpawns)
		{
			if (highFrameRate)
			{
				List<SpawnerBasic> lightList = new List<SpawnerBasic>();
				for (int num36 = 0; num36 < this.spawnersBasic.Count; num36++)
				{
					SpawnerBasic spawnerBasic8 = this.spawnersBasic[num36];
					if (spawnerBasic8.spawnerType == "Light")
					{
						lightList.Add(spawnerBasic8);
					}
				}
				for (int num37 = 0; num37 < lightList.Count; num37++)
				{
					SpawnerBasic spawnerBasic9 = lightList[num37];
					int num38 = global::UnityEngine.Random.Range(num37, lightList.Count);
					lightList[num37] = lightList[num38];
					lightList[num38] = spawnerBasic9;
				}
				for (int n = 0; n < lightList.Count; n++)
				{
					SpawnerBasic mySpawner5 = lightList[n];
					global::UnityEngine.Random.InitState(this.randomSeedNum + n);
					this.gc.basicSpawn.DetermineSpawnType(mySpawner5);
					lightSpawners++;
					this.spawnersBasic.Remove(mySpawner5);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
			else
			{
				for (int num39 = 0; num39 < this.spawnersBasic.Count; num39++)
				{
					SpawnerBasic spawnerBasic10 = this.spawnersBasic[num39];
					if (spawnerBasic10.spawnerType == "Light")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic10);
						lightSpawners++;
					}
				}
			}
		}
		else if (highFrameRate)
		{
			List<Spawner> lightList2 = new List<Spawner>();
			for (int num40 = 0; num40 < this.spawners.Count; num40++)
			{
				Spawner component7 = this.spawners[num40].GetComponent<Spawner>();
				if (component7.spawnerType == "Light")
				{
					lightList2.Add(component7);
				}
			}
			for (int num41 = 0; num41 < lightList2.Count; num41++)
			{
				Spawner spawner3 = lightList2[num41];
				int num42 = global::UnityEngine.Random.Range(num41, lightList2.Count);
				lightList2[num41] = lightList2[num42];
				lightList2[num42] = spawner3;
			}
			for (int i2 = 0; i2 < lightList2.Count; i2++)
			{
				Spawner mySpawner6 = lightList2[i2];
				global::UnityEngine.Random.InitState(this.randomSeedNum + i2);
				mySpawner6.DetermineSpawnType();
				lightSpawners++;
				this.spawners.Remove(mySpawner6.gameObject);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
			}
		}
		else
		{
			for (int num43 = 0; num43 < this.spawners.Count; num43++)
			{
				Spawner component8 = this.spawners[num43].GetComponent<Spawner>();
				if (component8.spawnerType == "Light")
				{
					component8.DetermineSpawnType();
					lightSpawners++;
				}
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log("RANDOM NUMBER 4.5: " + global::UnityEngine.Random.Range(0, 1000));
		if (this.gc.serverPlayer || this.gc.levelType == "HomeBase")
		{
			if (this.gc.basicSpawns)
			{
				if (highFrameRate)
				{
					List<SpawnerBasic> otherSpawnerList = new List<SpawnerBasic>();
					for (int num44 = 0; num44 < this.spawnersBasic.Count; num44++)
					{
						SpawnerBasic spawnerBasic11 = this.spawnersBasic[num44];
						if (spawnerBasic11.spawnerType != "Wall" && spawnerBasic11.spawnerType != "Floor" && spawnerBasic11.spawnerType != "Light")
						{
							otherSpawnerList.Add(spawnerBasic11);
						}
					}
					for (int num45 = 0; num45 < otherSpawnerList.Count; num45++)
					{
						SpawnerBasic spawnerBasic12 = otherSpawnerList[num45];
						int num46 = global::UnityEngine.Random.Range(num45, otherSpawnerList.Count);
						otherSpawnerList[num45] = otherSpawnerList[num46];
						otherSpawnerList[num46] = spawnerBasic12;
					}
					for (int i3 = 0; i3 < otherSpawnerList.Count; i3++)
					{
						SpawnerBasic mySpawner7 = otherSpawnerList[i3];
						global::UnityEngine.Random.InitState(this.randomSeedNum + i3);
						this.gc.basicSpawn.DetermineSpawnType(mySpawner7);
						this.spawnersBasic.Remove(mySpawner7);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
					}
				}
				else
				{
					for (int num47 = 0; num47 < this.spawnersBasic.Count; num47++)
					{
						SpawnerBasic spawnerBasic13 = this.spawnersBasic[num47];
						if (spawnerBasic13.spawnerType != "Wall" && spawnerBasic13.spawnerType != "Floor" && spawnerBasic13.spawnerType != "Light")
						{
							this.gc.basicSpawn.DetermineSpawnType(spawnerBasic13);
						}
					}
				}
			}
			else if (highFrameRate)
			{
				List<Spawner> otherSpawnerList2 = new List<Spawner>();
				for (int num48 = 0; num48 < this.spawners.Count; num48++)
				{
					Spawner component9 = this.spawners[num48].GetComponent<Spawner>();
					if (component9.spawnerType != "Wall" && component9.spawnerType != "Floor" && component9.spawnerType != "Light")
					{
						otherSpawnerList2.Add(component9);
					}
				}
				for (int num49 = 0; num49 < otherSpawnerList2.Count; num49++)
				{
					Spawner spawner4 = otherSpawnerList2[num49];
					int num50 = global::UnityEngine.Random.Range(num49, otherSpawnerList2.Count);
					otherSpawnerList2[num49] = otherSpawnerList2[num50];
					otherSpawnerList2[num50] = spawner4;
				}
				for (int i4 = 0; i4 < otherSpawnerList2.Count; i4++)
				{
					Spawner mySpawner8 = otherSpawnerList2[i4];
					global::UnityEngine.Random.InitState(this.randomSeedNum + i4);
					if (this.memoryTest)
					{
						if (mySpawner8.spawnerType == "Agent")
						{
							this.gc.spawnerMain.SpawnAgent(mySpawner8.transform.position, null, mySpawner8.name);
						}
					}
					else
					{
						mySpawner8.DetermineSpawnType();
					}
					this.spawners.Remove(mySpawner8.gameObject);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						if (this.memoryTest)
						{
							yield return null;
							yield return null;
						}
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
			else
			{
				for (int num51 = 0; num51 < this.spawners.Count; num51++)
				{
					Spawner component10 = this.spawners[num51].GetComponent<Spawner>();
					if (component10.spawnerType != "Wall" && component10.spawnerType != "Floor" && component10.spawnerType != "Light")
					{
						component10.DetermineSpawnType();
					}
				}
			}
		}
		Debug.Log("RANDOM NUMBER 5: " + global::UnityEngine.Random.Range(0, 1000));
		for (int num52 = 0; num52 < this.levelSizeAxis; num52++)
		{
			for (int num53 = 0; num53 < this.levelSizeAxis; num53++)
			{
				int num54 = num52 * 16;
				int num55 = num52 * 16 + 16;
				int num56 = 160 - num53 * 16;
				int num57 = 160 - num53 * 16 - 16;
				for (int num58 = num54; num58 < num55; num58++)
				{
					for (int num59 = num56; num59 > num57; num59--)
					{
						if (num58 == 0 || num59 == 160 || num58 == (this.levelSizeAxis - 1) * 16 + 16 - 1 || num59 == 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
						{
							this.tilemapWalls.ClearTile(num58, num59 - 1, 0);
							TileData tileData = this.tileInfo.tileArray[num58, num59 - 1];
							tileData.wallMaterialOffset = 0;
							tileData.wallMaterialOffsetTop = 0;
							tileData.wallMaterial = wallMaterialType.None;
							this.tilemapFloors.SetTile(num58, num59 - 1, 0, 206);
							this.tilemapFloors2.SetTile(num58, num59 - 1, 0, 206);
							tileData.hole = true;
							if (num59 == 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1 && num58 != 0 && num58 != (this.levelSizeAxis - 1) * 16 + 16 - 1)
							{
								this.tilemapFloors.SetTile(num58, num59 - 1, 0, this.gc.Choose<int>(194, 208, new int[] { 209, 210, 211 }));
							}
							else
							{
								this.tilemapFloors.SetTile(num58, num59 - 1, 0, 193);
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
			for (int num60 = 0; num60 < this.levelSizeAxis; num60++)
			{
				for (int num61 = 0; num61 < this.levelSizeAxis; num61++)
				{
					int num62 = num60 * 16;
					int num63 = num60 * 16 + 16;
					int num64 = 160 - num61 * 16;
					int num65 = 160 - num61 * 16 - 16;
					for (int num66 = num62; num66 < num63; num66++)
					{
						for (int num67 = num64; num67 > num65; num67--)
						{
							if (num66 % 16 == 15 && num67 % 16 == 0)
							{
								if (this.tileInfo.tileArray[num66, num67 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66 + 1, num67].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66 - 1, num67 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66 - 1, num67 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66, num67 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66 + 1, num67 - 1].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num66, num67].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num66, num67].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num66 - 1, num67].wallMaterial == wallMaterialType.None)
								{
									int num68 = 0;
									if (this.gc.levelTheme == 0)
									{
										num68 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 1)
									{
										num68 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 2)
									{
										num68 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 3)
									{
										num68 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 4)
									{
										num68 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 5)
									{
										num68 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
									}
									TileData tileData2 = this.tileInfo.tileArray[num66, num67 - 1];
									this.tilemapWalls.ClearTile(num66, num67 - 1, 0);
									tileData2.wallMaterialOffset = 0;
									tileData2.wallMaterialOffsetTop = 0;
									tileData2.wallMaterial = wallMaterialType.None;
									this.tilemapFloors2.SetTile(num66, num67 - 1, 0, num68);
									tileData2 = this.tileInfo.tileArray[num66 + 1, num67];
									this.tilemapWalls.ClearTile(num66 + 1, num67, 0);
									tileData2.wallMaterialOffset = 0;
									tileData2.wallMaterialOffsetTop = 0;
									tileData2.wallMaterial = wallMaterialType.None;
									this.tilemapFloors2.SetTile(num66 + 1, num67, 0, num68);
								}
							}
							else if (num66 % 16 == 0 && num67 % 16 == 0 && this.tileInfo.tileArray[num66, num67 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66 + 1, num67 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66 + 1, num67 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66, num67 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66 - 1, num67].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num66 - 1, num67 - 2].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num66 - 1, num67 - 1].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num66, num67].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num66 + 1, num67].wallMaterial == wallMaterialType.None)
							{
								int num69 = 0;
								if (this.gc.levelTheme == 0)
								{
									num69 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 1)
								{
									num69 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 2)
								{
									num69 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 3)
								{
									num69 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 4)
								{
									num69 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 5)
								{
									num69 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
								}
								TileData tileData3 = this.tileInfo.tileArray[num66, num67 - 1];
								this.tilemapWalls.ClearTile(num66, num67 - 1, 0);
								tileData3.wallMaterialOffset = 0;
								tileData3.wallMaterialOffsetTop = 0;
								tileData3.wallMaterial = wallMaterialType.None;
								this.tilemapFloors2.SetTile(num66, num67 - 1, 0, num69);
								tileData3 = this.tileInfo.tileArray[num66 - 1, num67];
								this.tilemapWalls.ClearTile(num66 - 1, num67, 0);
								tileData3.wallMaterialOffset = 0;
								tileData3.wallMaterialOffsetTop = 0;
								tileData3.wallMaterial = wallMaterialType.None;
								this.tilemapFloors2.SetTile(num66 - 1, num67, 0, num69);
							}
						}
					}
				}
			}
		}
		if ((this.gc.levelTheme == 4 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && this.gc.staticChunk == string.Empty && this.gc.serverPlayer && this.gc.levelType == "Normal")
		{
			this.gc.tileInfo.PlaceLockdownWalls();
			this.hasLockdownWalls = true;
		}
		if (this.gc.customLevel)
		{
			this.hasLockdownWalls = this.customLevel.levelFeatures.Contains("LockdownWall");
		}
		Debug.Log("RANDOM NUMBER 6: " + global::UnityEngine.Random.Range(0, 1000));
		if (this.gc.serverPlayer && !this.gc.streamingWorld)
		{
			this.tileInfo.SetupWallTiles(false, null);
			this.tileInfo.SetupFloorTiles(false, null);
			GameObject[] chunkHelpers = GameObject.FindGameObjectsWithTag("ChunkHelper");
			foreach (GameObject gameObject3 in chunkHelpers)
			{
				global::UnityEngine.Object.Destroy(gameObject3);
			}
			if (this.gc.lightingType == "Full")
			{
				this.gc.poolsScene.NLWalls = false;
			}
			else
			{
				this.gc.poolsScene.NLWalls = true;
			}
			for (int i5 = 0; i5 < this.gc.tileInfo.tileArray.GetLength(0); i5++)
			{
				for (int j2 = 0; j2 < this.gc.tileInfo.tileArray.GetLength(1); j2++)
				{
					TileData myTileData = this.gc.tileInfo.tileArray[i5, j2];
					this.gc.tileInfo.BuildWallObject(myTileData, null, false);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
		}
		Debug.Log("RANDOM NUMBER 7: " + global::UnityEngine.Random.Range(0, 1000));
		base.StartCoroutine(this.SetupMore());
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
			if (!this.gc.serverPlayer)
			{
			}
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
		Debug.Log("Set Level Theme: " + this.gc.levelTheme);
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
		Debug.Log("50% - RANDOM NUMBER 8: " + global::UnityEngine.Random.Range(0, 1000));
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
		Debug.Log(string.Concat(new object[]
		{
			"Hang Test ",
			Time.timeScale,
			" - ",
			this.gc.serverPlayer
		}));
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
		Danger[] extraDangers = global::UnityEngine.Object.FindObjectsOfType<Danger>();
		if (extraDangers.Length > 0)
		{
			Debug.LogError("Extra Dangers: " + extraDangers.Length);
			for (int k = 0; k < extraDangers.Length; k++)
			{
				if (extraDangers[k].gameObject.activeSelf)
				{
					extraDangers[k].DestroyMe(false);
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
			int num3 = num + 1;
			int num4 = num - 1;
			int num5 = num2 + 1;
			int num6 = num2 - 1;
			tileData = tileInfo.GetTileData(new Vector2(xPosition, yPosition));
			tileData2 = tileData;
			tileData3 = tileInfo.GetTileData(new Vector2(xPosition + this.tileSize, yPosition));
			tileData4 = tileInfo.GetTileData(new Vector2(xPosition - this.tileSize, yPosition));
			tileData5 = tileInfo.GetTileData(new Vector2(xPosition, yPosition + this.tileSize));
			tileData6 = tileInfo.GetTileData(new Vector2(xPosition, yPosition - this.tileSize));
			TileData[,] array = this.gc.tileInfo.GetTileArray(num + 1, num2);
			streamingTileArray = this.gc.tileInfo.curStreamingTileArray;
			array = this.gc.tileInfo.GetTileArray(num - 1, num2);
			streamingTileArray2 = this.gc.tileInfo.curStreamingTileArray;
			array = this.gc.tileInfo.GetTileArray(num, num2);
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
				Debug.LogError("LocalPlayerAuthority False: " + this.gc.playerAgent);
				this.QuitToMainMenu("Disconnected");
			}
			try
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].objectMultAgent.localPlayerAuthority)
					{
						flag = true;
						Debug.Log(string.Concat(new object[]
						{
							"LocalAuthority: ",
							this.gc.playerAgentList[i],
							" - ",
							this.gc.playerAgentList[i].objectMultAgent.localPlayerAuthority,
							" - ",
							this.gc.playerAgentList[i].GetComponent<NetworkIdentity>().isLocalPlayer
						}));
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
		if (!this.gc.serverPlayer && !this.gc.streamingWorld)
		{
			this.tileInfo.SetupWallTiles(false, null);
			this.tileInfo.SetupFloorTiles(false, null);
			GameObject[] chunkHelpers = GameObject.FindGameObjectsWithTag("ChunkHelper");
			foreach (GameObject gameObject in chunkHelpers)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			if (this.gc.lightingType == "Full")
			{
				this.gc.poolsScene.NLWalls = false;
			}
			else
			{
				this.gc.poolsScene.NLWalls = true;
			}
			for (int i = 0; i < this.gc.tileInfo.tileArray.GetLength(0); i++)
			{
				for (int j = 0; j < this.gc.tileInfo.tileArray.GetLength(1); j++)
				{
					TileData myTileData = this.gc.tileInfo.tileArray[i, j];
					this.gc.tileInfo.BuildWallObject(myTileData, null, false);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
		}
		int recycledWallsWanted = 70;
		Vector3 spawnWallPosition = new Vector3(-100f, -100f, 0f);
		Transform wallsPoolTr = this.gc.poolsScene.transform.Find("WallsPool").transform;
		for (int k = 0; k < this.gc.poolsScene.bigNumWalls; k++)
		{
			int myIterator = this.gc.poolsScene.wallIterator[k];
			int myCount = this.gc.poolsScene.wallCount[k];
			if (myCount > 5)
			{
				int currentRecycledWalls = myCount - myIterator;
				int recycledWallsNeeded = recycledWallsWanted - currentRecycledWalls;
				if (recycledWallsNeeded > 0)
				{
					for (int l = 0; l < recycledWallsNeeded; l++)
					{
						GameObject myWall = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.poolsScene.wallPrefabs[k], spawnWallPosition, Quaternion.identity, wallsPoolTr);
						this.gc.poolsScene.wallList[k].Add(myWall);
						if (!this.gc.consoleVersion && !this.gc.poolsScene.NLWalls)
						{
							this.gc.poolsScene.wallLightObstacleList[k].Add(myWall.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
						}
						this.gc.poolsScene.wallCount[k]++;
						myWall.SetActive(false);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + k + l);
					}
				}
			}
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
			this.gc.timer.speedRunDeath = false;
			this.gc.timer.myText.text = string.Empty;
			this.gc.mainGUI.menuGUI.OpenReadThis();
			if (!this.gc.coopMode)
			{
				base.StartCoroutine(this.gc.playerControl.analogNEWSUpdate(1));
			}
			this.gc.loadComplete = true;
			this.gc.loadCompleteReally = true;
			this.gc.saveGame.loadingSavedGame = false;
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.sessionDataBig.newCharacter2 == string.Empty)
			{
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent2, this.gc.sessionDataBig.newCharacter2);
				this.gc.sessionDataBig.newCharacter2 = string.Empty;
				this.gc.sessionDataBig.customData2 = null;
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.sessionDataBig.newCharacter3 == string.Empty)
				{
					this.gc.spawnerMain.TransformAgent(this.gc.playerAgent3, this.gc.sessionDataBig.newCharacter3);
					this.gc.sessionDataBig.newCharacter3 = string.Empty;
					this.gc.sessionDataBig.customData3 = null;
				}
				if (this.gc.sessionDataBig.newCharacter4 == string.Empty)
				{
					this.gc.spawnerMain.TransformAgent(this.gc.playerAgent4, this.gc.sessionDataBig.newCharacter4);
					this.gc.sessionDataBig.newCharacter4 = string.Empty;
					this.gc.sessionDataBig.customData4 = null;
				}
			}
		}
		else if (this.gc.sessionDataBig.newCharacter != string.Empty && !this.gc.multiplayerMode)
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
			this.gc.sessionDataBig.newCharacter = string.Empty;
			this.gc.sessionDataBig.newCharacter2 = string.Empty;
			this.gc.sessionDataBig.newCharacter3 = string.Empty;
			this.gc.sessionDataBig.newCharacter4 = string.Empty;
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
			for (int m = 0; m < agentListWithBackups.Count; m++)
			{
				Agent myAgent = agentListWithBackups[m];
				if (myAgent.isPlayer == 0 && myAgent.npcFromPreviousLevel == 0)
				{
					myAgent.relationships.SetupInterests();
					if (myAgent.tr.Find("InteractionHelper"))
					{
						myAgent.transform.Find("InteractionHelper").gameObject.SetActive(false);
					}
				}
				else if (myAgent.isPlayer == 0 && myAgent.npcFromPreviousLevel > 0)
				{
					myAgent.tr.position = this.gc.playerAgent.tr.position;
				}
				else if (myAgent.isPlayer > 0 && this.gc.levelType == "Tutorial")
				{
					if (myAgent.isPlayer == 1)
					{
						myAgent.tr.position = new Vector3(56.3f, 31.6f, myAgent.tr.position.z);
					}
					this.gc.cameraContainer.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
				}
				else if (this.gc.levelType == "HomeBase" || (this.gc.debugMode && this.gc.startInHomeBase))
				{
					if (this.gc.sessionDataBig.justFinishedTutorial)
					{
						if (myAgent.isPlayer == 1)
						{
							myAgent.tr.position = new Vector3(58.3f + this.halfTileSize, 32.6f + this.halfTileSize, myAgent.tr.position.z);
							myAgent.startingAngle = 180;
							this.gc.cameraContainer.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							myAgent.agentHitboxScript.canHaveFacialHair = false;
							myAgent.agentHitboxScript.facialHair.gameObject.SetActive(false);
							myAgent.agentHitboxScript.facialHairWB.gameObject.SetActive(false);
							myAgent.agentHitboxScript.facialHairType = "None";
							myAgent.agentHitboxScript.hairType = this.gc.sessionData.hairType[1];
							myAgent.agentHitboxScript.hairColorName = this.gc.sessionData.hairColorName[1];
							myAgent.agentHitboxScript.skinColorName = this.gc.sessionData.skinColorName[1];
							myAgent.agentHitboxScript.hairColor = this.gc.sessionData.hairColor[1];
							myAgent.agentHitboxScript.skinColor = this.gc.sessionData.skinColor[1];
							myAgent.agentHitboxScript.MustRefresh();
							myAgent.agentHitboxScript.UpdateAnim();
						}
					}
					else
					{
						if (myAgent.isPlayer == 1)
						{
							myAgent.tr.position = new Vector3(51.2f + this.halfTileSize, 51.2f + this.halfTileSize, myAgent.tr.position.z);
						}
						else if (myAgent.isPlayer == 2)
						{
							myAgent.tr.position = new Vector3(52.2f + this.halfTileSize, 51.2f + this.halfTileSize, myAgent.tr.position.z);
						}
						else if (myAgent.isPlayer == 3)
						{
							myAgent.tr.position = new Vector3(51.2f + this.halfTileSize, 52.2f + this.halfTileSize, myAgent.tr.position.z);
						}
						else if (myAgent.isPlayer == 4)
						{
							myAgent.tr.position = new Vector3(52.2f + this.halfTileSize, 52.2f + this.halfTileSize, myAgent.tr.position.z);
						}
						myAgent.startingAngle = 180;
						this.gc.cameraContainer.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
						if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraContainerS1.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							this.gc.cameraContainerS2.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
						}
						else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraContainerS1.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							this.gc.cameraContainerS2.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							this.gc.cameraContainerS3.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							this.gc.cameraContainerS4.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
						}
					}
				}
				else if (myAgent.isPlayer > 0 && this.gc.staticChunk == string.Empty)
				{
					if (this.gc.debugMode || this.gc.levelEditing || this.gc.wasLevelEditingChunk)
					{
						myAgent.tr.position = new Vector2(this.levelSizePixels / 2f, this.levelSizePixels / 2f);
						this.gc.cameraContainer.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
						if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraContainerS1.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							this.gc.cameraContainerS2.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
						}
						else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.splitScreenMode == "Split")
						{
							this.gc.cameraContainerS1.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							this.gc.cameraContainerS2.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							this.gc.cameraContainerS3.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
							this.gc.cameraContainerS4.transform.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -10f);
						}
						this.gc.worldSpaceGUI.DestroyStartingInfo();
					}
					else if (myAgent.isPlayer != 0)
					{
						List<ObjectReal> objectRealList = this.gc.objectRealList;
						for (int num = 0; num < objectRealList.Count; num++)
						{
							ObjectReal objectReal = objectRealList[num];
							if (objectReal.objectName == "StartingPoint")
							{
								if (myAgent.isPlayer == 1)
								{
									myAgent.tr.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y + 1.28f, myAgent.tr.position.z);
								}
								else if (myAgent.isPlayer == 2)
								{
									myAgent.tr.position = new Vector3(objectReal.tr.position.x + 1.28f, objectReal.tr.position.y + 1.28f, myAgent.tr.position.z);
								}
								else if (this.gc.fourPlayerMode)
								{
									if (myAgent.isPlayer == 3)
									{
										myAgent.tr.position = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y + 2.56f, myAgent.tr.position.z);
									}
									else if (myAgent.isPlayer == 4)
									{
										myAgent.tr.position = new Vector3(objectReal.tr.position.x + 1.28f, objectReal.tr.position.y + 2.56f, myAgent.tr.position.z);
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
				else if (myAgent.isPlayer > 0 && this.gc.staticChunk == "Streaming")
				{
					myAgent.tr.position = new Vector2(48f, 48f);
				}
				else if (myAgent.isPlayer > 0 && this.gc.staticChunk != string.Empty)
				{
					myAgent.tr.position = new Vector2(9.6f, 9.6f);
				}
				myAgent.relationships.SetupRelationshipList();
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + m);
			}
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
			for (int num2 = 0; num2 < this.gc.objectRealList.Count; num2++)
			{
				ObjectReal objectReal2 = this.gc.objectRealList[num2];
				if (objectReal2.objectName == "Door" && objectReal2.prisonObject > 0)
				{
					Door door = (Door)objectReal2;
					if (!door.locked)
					{
						door.FreeFromPrison("Door");
					}
				}
			}
			for (int num3 = 0; num3 < this.gc.objectRealList.Count; num3++)
			{
				ObjectReal objectReal3 = this.gc.objectRealList[num3];
				if (objectReal3.important)
				{
					bool flag = false;
					for (int num4 = 0; num4 < this.gc.agentList.Count; num4++)
					{
						Agent agent = this.gc.agentList[num4];
						if (agent.ownerID == objectReal3.owner && agent.startingChunk == objectReal3.startingChunk)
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
			for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
			{
				Agent agent2 = this.gc.agentList[num5];
				if (agent2.important)
				{
					this.gc.importantObjectList.Add(agent2);
					agent2.startingChunkReal.importantObjects.Add(agent2);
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
		Debug.Log(string.Concat(new object[]
		{
			"1 ",
			this.gc.playerAgent.retrievedAllData,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.gc.sessionData.gotData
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
		Debug.Log(string.Concat(new object[]
		{
			"SETUPMORE3 2 ",
			this.gc.playerAgent.retrievedAllData,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.gc.sessionData.gotData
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
			if (this.gc.sessionDataBig.curLevel > 0 && this.gc.staticChunk == string.Empty)
			{
				this.levelSizeModifier = (float)this.levelSizeMax / 30f;
			}
			if (this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial" && this.gc.staticChunk == string.Empty)
			{
				this.gc.levelFeelingsScript.StartLevelFeelings();
			}
			if (this.gc.sessionDataBig.curLevel > 0 && this.gc.staticChunk == string.Empty && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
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
						for (int num = 0; num < this.levelChunks.Count; num++)
						{
							if (this.levelChunks[num].description == "Hideout" || this.levelChunks[num].description == "Factory")
							{
								findingFactoryLake = true;
								factoryChunk = this.levelChunks[num];
							}
						}
					}
					for (int i = 0; i < numObjects; i++)
					{
						Vector2 myObjectLocation = Vector2.zero;
						int tries = 0;
						do
						{
							myObjectLocation = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							if (findingFactoryLake)
							{
								if (((myObjectLocation.x <= factoryChunk.chunkEdgeE || myObjectLocation.x >= factoryChunk.chunkEdgeE + this.chunkSize) && (myObjectLocation.x >= factoryChunk.chunkEdgeW || myObjectLocation.x <= factoryChunk.chunkEdgeW - this.chunkSize)) || myObjectLocation.y <= factoryChunk.chunkEdgeS - this.chunkSize || myObjectLocation.y >= factoryChunk.chunkEdgeN + this.chunkSize)
								{
									if (((myObjectLocation.y <= factoryChunk.chunkEdgeN || myObjectLocation.y >= factoryChunk.chunkEdgeN + this.chunkSize) && (myObjectLocation.y >= factoryChunk.chunkEdgeS || myObjectLocation.y <= factoryChunk.chunkEdgeS - this.chunkSize)) || myObjectLocation.x <= factoryChunk.chunkEdgeW - this.chunkSize || myObjectLocation.x >= factoryChunk.chunkEdgeE + this.chunkSize)
									{
										myObjectLocation = Vector2.zero;
									}
								}
							}
							tries++;
							TileData tileData = this.gc.tileInfo.GetTileData(myObjectLocation);
							if (tileData.chunkID == this.gc.startingPoint.startingChunk)
							{
								myObjectLocation = Vector2.zero;
							}
							if (this.gc.exitPoint != null && tileData.chunkID == this.gc.exitPoint.startingChunk)
							{
								myObjectLocation = Vector2.zero;
							}
							for (int num2 = -4; num2 < 5; num2++)
							{
								for (int num3 = -4; num3 < 5; num3++)
								{
									if (this.gc.tileInfo.GetTileDataInt(tileData.posX + num2, tileData.posY + num3).wallMaterial != wallMaterialType.None)
									{
										myObjectLocation = Vector2.zero;
										break;
									}
								}
							}
						}
						while ((myObjectLocation == Vector2.zero || Vector2.Distance(myObjectLocation, this.gc.playerAgent.tr.position) < 8f) && tries < 100);
						tries = 0;
						if (myObjectLocation != Vector2.zero)
						{
							this.gc.tileInfo.lakeN = 0f;
							this.gc.tileInfo.lakeS = 9999f;
							this.gc.tileInfo.lakeE = 0f;
							this.gc.tileInfo.lakeW = 9999f;
							global::UnityEngine.Random.InitState(this.randomSeedNum + i + randomCount);
							int num4 = global::UnityEngine.Random.Range(7, 12);
							this.gc.tileInfo.CreateLake(myObjectLocation, 0, num4, lakeType);
							Vector2 vector = new Vector2((this.gc.tileInfo.lakeE + this.gc.tileInfo.lakeW) / 2f, (this.gc.tileInfo.lakeN + this.gc.tileInfo.lakeS) / 2f);
							Vector2 vector2 = new Vector2((this.gc.tileInfo.lakeE - this.gc.tileInfo.lakeW) / 0.64f + 0.32f, (this.gc.tileInfo.lakeN - this.gc.tileInfo.lakeS) / 0.64f + 0.32f);
							if (lakeType == "Water")
							{
								Water water = this.gc.spawnerMain.SpawnWater(null, vector, vector2, base.transform.rotation, true, null);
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
								LightReal lightReal = this.gc.spawnerMain.SpawnLightReal(vector, null, 2);
								lightReal.name = "LakeLight";
								lightReal.tr.localScale = new Vector3(8f, 8f, 1f);
								lightReal.GetComponent<LightSprite>().Color = new Color32(0, 213, byte.MaxValue, 85);
								lightReal.GetComponent<LightSprite>().Sprite = lightReal.pointLightSpecial;
								this.gc.tileInfo.lakeLightLocations.Add(vector);
							}
							if (findingFactoryLake)
							{
								findingFactoryLake = false;
							}
						}
						bigTries++;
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
					}
					if (lakeType == "Water")
					{
						for (int num5 = 1; num5 < this.levelSizeAxis * 16 - 1; num5++)
						{
							for (int num6 = 1; num6 < this.levelSizeAxis * 16 - 1; num6++)
							{
								if (this.gc.tileInfo.tileArray[num5, num6].water)
								{
									this.gc.tileInfo.SetupFloorTile(num5, num6, 4);
								}
							}
						}
					}
					else if (lakeType == "Ice")
					{
						for (int num7 = 1; num7 < this.levelSizeAxis * 16 - 1; num7++)
						{
							for (int num8 = 1; num8 < this.levelSizeAxis * 16 - 1; num8++)
							{
								if (this.gc.tileInfo.tileArray[num7, num8].ice)
								{
									this.gc.tileInfo.SetupFloorTile(num7, num8, 4);
								}
							}
						}
					}
					if (lakeType == "Water")
					{
						int num9 = 0;
						while ((float)num9 < (float)lakeList.Count / 2.5f)
						{
							Water water2 = lakeList[num9];
							List<Vector3> list = new List<Vector3>();
							for (int num10 = 1; num10 < this.levelSizeAxis * 16 - 1; num10++)
							{
								for (int num11 = 1; num11 < this.levelSizeAxis * 16 - 1; num11++)
								{
									if (num10 >= water2.lakeWTile && num10 <= water2.lakeETile && num11 >= water2.lakeSTile && num11 <= water2.lakeNTile)
									{
										int tile = this.tilemapFloors4.GetTile(num10, num11, 0);
										if (tile == 695 || tile == 698 || tile == 699 || tile == 701 || tile == 702)
										{
											list.Add(new Vector3((float)num10, (float)num11, 0f));
										}
									}
								}
							}
							Vector3 vector3 = Vector3.zero;
							if (list.Count != 0 && water2.factory == null)
							{
								vector3 = list[global::UnityEngine.Random.Range(0, list.Count)];
							}
							Vector3 zero = Vector3.zero;
							if (vector3 != Vector3.zero)
							{
								int tile2 = this.tilemapFloors4.GetTile((int)vector3.x, (int)vector3.y, 0);
								int num12 = (int)vector3.x;
								int num13 = (int)vector3.y;
								if (tile2 == 688)
								{
									zero = new Vector3((float)num12, (float)(num13 + 1), 0f);
								}
								if (tile2 == 689)
								{
									zero = new Vector3((float)num12, (float)(num13 - 1), 0f);
								}
								if (tile2 == 690)
								{
									zero = new Vector3((float)(num12 + 1), (float)num13, 0f);
								}
								if (tile2 == 691)
								{
									zero = new Vector3((float)(num12 + 1), (float)(num13 - 1), 0f);
								}
								if (tile2 == 692)
								{
									zero = new Vector3((float)num12, (float)(num13 + 1), 0f);
								}
								if (tile2 == 693)
								{
									zero = new Vector3((float)(num12 + 1), (float)num13, 0f);
								}
								if (tile2 == 694)
								{
									zero = new Vector3((float)(num12 + 1), (float)(num13 + 1), 0f);
								}
								if (tile2 == 695)
								{
									zero = new Vector3((float)(num12 + 1), (float)num13, 0f);
								}
								if (tile2 == 696)
								{
									zero = new Vector3((float)(num12 - 1), (float)num13, 0f);
								}
								if (tile2 == 697)
								{
									zero = new Vector3((float)(num12 - 1), (float)(num13 - 1), 0f);
								}
								if (tile2 == 698)
								{
									zero = new Vector3((float)num12, (float)(num13 - 1), 0f);
								}
								if (tile2 == 699)
								{
									zero = new Vector3((float)num12, (float)(num13 - 1), 0f);
								}
								if (tile2 == 700)
								{
									zero = new Vector3((float)(num12 - 1), (float)(num13 - 1), 0f);
								}
								if (tile2 == 701)
								{
									zero = new Vector3((float)(num12 - 1), (float)num13, 0f);
								}
								if (tile2 == 702)
								{
									zero = new Vector3((float)num12, (float)(num13 + 1), 0f);
								}
							}
							if (zero != Vector3.zero)
							{
								zero = new Vector3(zero.x * 0.64f, zero.y * 0.64f, 0f);
								if (!this.gc.tileInfo.IsOverlapping(zero, "ObjectReal"))
								{
									ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(zero, null, "WaterPump");
									WaterPump waterPump = (WaterPump)objectReal;
									if (this.gc.tileInfo.tileArray[(int)vector3.x, (int)vector3.y].poisonWaterFake)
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
							num9++;
						}
					}
					for (int num14 = 0; num14 < this.levelSizeAxis * 16; num14++)
					{
						for (int num15 = 0; num15 < this.levelSizeAxis * 16; num15++)
						{
							if (this.gc.tileInfo.tileArray[num14, num15].lake)
							{
								this.gc.tileInfo.lakeTiles.Add(new Vector2((float)num14, (float)num15));
							}
						}
					}
				}
				int earlyCops = 0;
				bool hasPowerBoxes = false;
				bool hasExtraPowerBoxes = false;
				if ((this.gc.sessionDataBig.curLevel >= 2 || this.gc.levelTheme != 0) && this.gc.levelTheme != 2)
				{
					hasPowerBoxes = true;
				}
				if (this.gc.levelTheme == 3 && this.gc.debugMode)
				{
					hasPowerBoxes = true;
				}
				if (this.gc.customLevel)
				{
					hasPowerBoxes = this.customLevel.levelFeatures.Contains("PowerBox");
				}
				if (this.gc.quests.CanHaveBigQuest(null))
				{
					for (int num16 = 0; num16 < 5; num16++)
					{
						if (this.gc.sessionData.bigQuest[num16] == "RobotPlayer")
						{
							hasPowerBoxes = true;
							hasExtraPowerBoxes = true;
						}
					}
					if (!hasExtraPowerBoxes)
					{
						for (int num17 = 0; num17 < this.gc.playerAgentList.Count; num17++)
						{
							if (this.gc.playerAgentList[num17].bigQuest == "RobotPlayer")
							{
								hasPowerBoxes = true;
								hasExtraPowerBoxes = true;
							}
						}
					}
				}
				if (hasPowerBoxes)
				{
					Debug.Log("Loading Power Boxes");
					int numObjects2 = this.gc.Choose<int>(0, 1, new int[0]);
					if (hasExtraPowerBoxes)
					{
						numObjects2 = this.gc.Choose<int>(2, 3, new int[0]);
					}
					for (int j = 0; j < numObjects2; j++)
					{
						Vector2 myObjectLocation2 = Vector2.zero;
						int tries2 = 0;
						do
						{
							myObjectLocation2 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num18 = 0; num18 < this.gc.objectRealList.Count; num18++)
							{
								if (this.gc.objectRealList[num18].objectName == "PowerBox" && Vector2.Distance(this.gc.objectRealList[num18].tr.position, myObjectLocation2) < 28f)
								{
									myObjectLocation2 = Vector2.zero;
								}
							}
							if (myObjectLocation2 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(myObjectLocation2))
								{
									myObjectLocation2 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(myObjectLocation2))
								{
									myObjectLocation2 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(myObjectLocation2))
								{
									myObjectLocation2 = Vector2.zero;
								}
							}
							tries2++;
						}
						while ((myObjectLocation2 == Vector2.zero || Vector2.Distance(myObjectLocation2, this.gc.playerAgent.tr.position) < 5f || Vector2.Distance(myObjectLocation2, this.gc.elevatorDown.tr.position) < 20f) && tries2 < 100);
						if (myObjectLocation2 != Vector2.zero)
						{
							ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation2, null, "PowerBox");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + j);
					}
				}
				bool hasSlimeBarrelsOutdoor = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasSlimeBarrelsOutdoor = true;
				}
				if (this.gc.customLevel)
				{
					hasSlimeBarrelsOutdoor = this.customLevel.levelFeatures.Contains("SlimeBarrel");
				}
				if (hasSlimeBarrelsOutdoor)
				{
					Debug.Log("Loading Slime Barrels");
					int numObjects3 = global::UnityEngine.Random.Range(2, 6);
					Water myLake = null;
					for (int num19 = 0; num19 < this.gc.watersList.Count; num19++)
					{
						if (this.gc.watersList[num19].factory != null)
						{
							myLake = this.gc.watersList[num19];
						}
					}
					if (myLake != null)
					{
						for (int k = 0; k < numObjects3; k++)
						{
							Vector2 myObjectLocation3 = Vector2.zero;
							int tries3 = 0;
							do
							{
								myObjectLocation3 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
								tries3++;
							}
							while ((myObjectLocation3 == Vector2.zero || Vector2.Distance(myObjectLocation3, this.gc.playerAgent.tr.position) < 5f || Vector2.Distance(myObjectLocation3, myLake.tr.position) > 7f) && tries3 < 300);
							if (myObjectLocation3 != Vector2.zero)
							{
								ObjectReal objectReal3 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation3, null, "SlimeBarrel");
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + k);
						}
					}
				}
				bool hasOilSpills = false;
				if (this.gc.levelTheme == 1 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasOilSpills = true;
				}
				if (this.gc.customLevel)
				{
					hasOilSpills = this.customLevel.levelFeatures.Contains("OilSpill");
				}
				if (hasOilSpills && this.gc.serverPlayer)
				{
					Debug.Log("Loading Oil Spills");
					int numObjects4 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int l = 0; l < numObjects4; l++)
					{
						Vector2 mySpillLocation = Vector2.zero;
						mySpillLocation = this.gc.tileInfo.FindRandLocationGeneral();
						this.gc.tileInfo.SpillLiquidLarge(mySpillLocation, "Oil", false, 0, false);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + l);
					}
				}
				bool hasVendingMachines = true;
				if (this.gc.customLevel)
				{
					hasVendingMachines = this.customLevel.levelFeatures.Contains("VendingMachine");
				}
				if (hasVendingMachines)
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
						Vector2 vector4 = Vector2.zero;
						int num22 = 0;
						do
						{
							vector4 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
							if (vector4 != Vector2.zero)
							{
								TileData tileData2 = this.gc.tileInfo.GetTileData(vector4);
								if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x, vector4.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector4.x + 0.64f, vector4.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector4.x, vector4.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector4.x - 0.64f, vector4.y)).owner == 0)
								{
									vector4 = Vector2.zero;
								}
								if (!this.gc.tileInfo.IsOverlapping(new Vector2(vector4.x, vector4.y + 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector4.x, vector4.y - 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector4.x + 0.64f, vector4.y), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector4.x - 0.64f, vector4.y), "Wall"))
								{
									vector4 = Vector2.zero;
								}
								if (this.gc.tileInfo.IsOverlapping(vector4, "ObjectRealSprite", 0.64f))
								{
									vector4 = Vector2.zero;
								}
								if (list3.Contains(tileData2.chunkID))
								{
									vector4 = Vector2.zero;
								}
								if (this.gc.tileInfo.DestroyIfBetweenWalls(vector4))
								{
									vector4 = Vector2.zero;
								}
							}
							num22++;
						}
						while ((vector4 == Vector2.zero || Vector2.Distance(vector4, this.gc.playerAgent.tr.position) < 2f) && num22 < 100);
						if (vector4 != Vector2.zero)
						{
							global::UnityEngine.Random.InitState(this.randomSeedNum + 1);
							string text = list2[global::UnityEngine.Random.Range(0, list2.Count)];
							ObjectReal objectReal4 = this.gc.spawnerMain.spawnObjectReal(vector4, null, text);
							list2.Remove(text);
							bool flag = false;
							if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x, vector4.y + 0.64f)).owner != 0 && this.gc.tileInfo.GetTileData(new Vector2(vector4.x, vector4.y + 0.64f)).wallMaterial != wallMaterialType.None)
							{
								objectReal4.direction = "S";
								flag = true;
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x, vector4.y - 0.64f)).owner != 0 && this.gc.tileInfo.GetTileData(new Vector2(vector4.x, vector4.y - 0.64f)).wallMaterial != wallMaterialType.None)
							{
								objectReal4.direction = "N";
								flag = true;
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x + 0.64f, vector4.y)).owner != 0 && this.gc.tileInfo.GetTileData(new Vector2(vector4.x + 0.64f, vector4.y)).wallMaterial != wallMaterialType.None)
							{
								objectReal4.direction = "W";
								flag = true;
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x - 0.64f, vector4.y)).owner != 0 && this.gc.tileInfo.GetTileData(new Vector2(vector4.x - 0.64f, vector4.y)).wallMaterial != wallMaterialType.None)
							{
								objectReal4.direction = "E";
								flag = true;
							}
							if (!flag)
							{
								if (this.gc.tileInfo.IsOverlapping(new Vector2(vector4.x, vector4.y + 0.64f), "Wall"))
								{
									objectReal4.direction = "S";
								}
								else if (this.gc.tileInfo.IsOverlapping(new Vector2(vector4.x, vector4.y - 0.64f), "Wall"))
								{
									objectReal4.direction = "N";
								}
								else if (this.gc.tileInfo.IsOverlapping(new Vector2(vector4.x + 0.64f, vector4.y), "Wall"))
								{
									objectReal4.direction = "W";
								}
								else if (this.gc.tileInfo.IsOverlapping(new Vector2(vector4.x - 0.64f, vector4.y), "Wall"))
								{
									objectReal4.direction = "E";
								}
							}
							string text2 = objectReal4.direction;
							if (text2 == "S" || !objectReal4.fourDirection)
							{
								text2 = string.Empty;
							}
							objectReal4.ChangeSprite(text + text2);
							objectReal4.startingObjectSprite = text + text2;
							objectReal4.ShiftTowardWalls(objectReal4.direction);
							TileData tileData3 = this.gc.tileInfo.GetTileData(vector4);
							list3.Add(tileData3.chunkID);
							if (num21 < count - 1 && list2.Count != 0)
							{
								string text3 = string.Empty;
								Vector2 zero2 = Vector2.zero;
								Vector2 zero3 = Vector2.zero;
								if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x, vector4.y + 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector4.x + 1.28f, vector4.y);
									zero3 = new Vector2(vector4.x - 1.28f, vector4.y);
									text3 = "N";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x, vector4.y - 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector4.x + 1.28f, vector4.y);
									zero3 = new Vector2(vector4.x - 1.28f, vector4.y);
									text3 = "S";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x + 0.64f, vector4.y)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector4.x, vector4.y + 1.28f);
									zero3 = new Vector2(vector4.x, vector4.y - 1.28f);
									text3 = "E";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector4.x - 0.64f, vector4.y)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector4.x, vector4.y + 1.28f);
									zero3 = new Vector2(vector4.x, vector4.y - 1.28f);
									text3 = "W";
								}
								TileData tileData4 = this.gc.tileInfo.GetTileData(zero2);
								bool flag2 = true;
								if ((this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial == wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial == wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial == wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial == wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial != wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "W"))
								{
									flag2 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero2, "Anything"))
								{
									flag2 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite", 0.64f))
								{
									flag2 = false;
								}
								if (flag2 && zero2 != Vector2.zero)
								{
									global::UnityEngine.Random.InitState(this.randomSeedNum + 2);
									text = list2[global::UnityEngine.Random.Range(0, list2.Count)];
									ObjectReal objectReal5 = this.gc.spawnerMain.spawnObjectReal(zero2, null, text);
									list2.Remove(text);
									objectReal5.direction = objectReal4.direction;
									text2 = objectReal5.direction;
									if (text2 == "S" || !objectReal5.fourDirection)
									{
										text2 = string.Empty;
									}
									objectReal5.ChangeSprite(text + text2);
									objectReal5.startingObjectSprite = text + text2;
									objectReal5.ShiftTowardWalls(objectReal5.direction);
									num21++;
								}
								else
								{
									tileData4 = this.gc.tileInfo.GetTileData(zero3);
									flag2 = true;
									if ((this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y + 0.64f)).wallMaterial == wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y)).wallMaterial == wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y - 0.64f)).wallMaterial == wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y)).wallMaterial == wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y)).wallMaterial != wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text3 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text3 == "W"))
									{
										flag2 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero3, "Anything"))
									{
										flag2 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero3, "ObjectRealSprite", 0.64f))
									{
										flag2 = false;
									}
									if (flag2 && zero3 != Vector2.zero)
									{
										global::UnityEngine.Random.InitState(this.randomSeedNum + 3);
										text = list2[global::UnityEngine.Random.Range(0, list2.Count)];
										ObjectReal objectReal6 = this.gc.spawnerMain.spawnObjectReal(zero3, null, text);
										list2.Remove(text);
										objectReal6.direction = objectReal4.direction;
										text2 = objectReal6.direction;
										if (text2 == "S" || !objectReal6.fourDirection)
										{
											text2 = string.Empty;
										}
										objectReal6.ChangeSprite(text + text2);
										objectReal6.startingObjectSprite = text + text2;
										objectReal6.ShiftTowardWalls(objectReal6.direction);
										num21++;
									}
								}
							}
						}
					}
				}
				bool hasTrashCans = true;
				if (this.gc.customLevel)
				{
					hasTrashCans = this.customLevel.levelFeatures.Contains("TrashCan");
				}
				if (hasTrashCans)
				{
					Debug.Log("Loading Trash Cans");
					int numObjects5 = (int)((float)global::UnityEngine.Random.Range(6, 12) * this.levelSizeModifier);
					List<int> spawnedInChunks = new List<int>();
					for (int m = 0; m < numObjects5; m++)
					{
						Vector2 myObjectLocation4 = Vector2.zero;
						int tries4 = 0;
						do
						{
							myObjectLocation4 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
							if (myObjectLocation4 != Vector2.zero)
							{
								TileData tileData5 = this.gc.tileInfo.GetTileData(myObjectLocation4);
								if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation4.x, myObjectLocation4.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation4.x + 0.64f, myObjectLocation4.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation4.x, myObjectLocation4.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation4.x - 0.64f, myObjectLocation4.y)).owner == 0)
								{
									myObjectLocation4 = Vector2.zero;
								}
								if (!this.gc.tileInfo.IsOverlapping(new Vector2(myObjectLocation4.x, myObjectLocation4.y + 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(myObjectLocation4.x, myObjectLocation4.y - 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(myObjectLocation4.x + 0.64f, myObjectLocation4.y), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(myObjectLocation4.x - 0.64f, myObjectLocation4.y), "Wall"))
								{
									myObjectLocation4 = Vector2.zero;
								}
								if (this.gc.tileInfo.IsOverlapping(myObjectLocation4, "ObjectRealSprite", 0.64f))
								{
									myObjectLocation4 = Vector2.zero;
								}
								if (spawnedInChunks.Contains(tileData5.chunkID))
								{
									myObjectLocation4 = Vector2.zero;
								}
								if (this.gc.tileInfo.DestroyIfBetweenWalls(myObjectLocation4))
								{
									myObjectLocation4 = Vector2.zero;
								}
							}
							tries4++;
						}
						while ((myObjectLocation4 == Vector2.zero || Vector2.Distance(myObjectLocation4, this.gc.playerAgent.tr.position) < 5f) && tries4 < 100);
						if (myObjectLocation4 != Vector2.zero)
						{
							ObjectReal objectReal7 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation4, null, "TrashCan");
							objectReal7.ShiftTowardWalls();
							TileData tileData6 = this.gc.tileInfo.GetTileData(myObjectLocation4);
							spawnedInChunks.Add(tileData6.chunkID);
							bool flag3 = true;
							global::UnityEngine.Random.InitState(this.randomSeedNum + m + ++randomCount);
							if (m < numObjects5 - 1 && this.gc.percentChance(25) && flag3)
							{
								string text4 = string.Empty;
								Vector2 zero4 = Vector2.zero;
								Vector2 zero5 = Vector2.zero;
								if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation4.x, myObjectLocation4.y + 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(myObjectLocation4.x + 1.28f, myObjectLocation4.y);
									zero5 = new Vector2(myObjectLocation4.x - 1.28f, myObjectLocation4.y);
									text4 = "N";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation4.x, myObjectLocation4.y - 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(myObjectLocation4.x + 1.28f, myObjectLocation4.y);
									zero5 = new Vector2(myObjectLocation4.x - 1.28f, myObjectLocation4.y);
									text4 = "S";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation4.x + 0.64f, myObjectLocation4.y)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(myObjectLocation4.x, myObjectLocation4.y + 1.28f);
									zero5 = new Vector2(myObjectLocation4.x, myObjectLocation4.y - 1.28f);
									text4 = "E";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation4.x - 0.64f, myObjectLocation4.y)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(myObjectLocation4.x, myObjectLocation4.y + 1.28f);
									zero5 = new Vector2(myObjectLocation4.x, myObjectLocation4.y - 1.28f);
									text4 = "W";
								}
								TileData tileData7 = this.gc.tileInfo.GetTileData(zero4);
								bool flag4 = true;
								if ((this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y + 0.64f)).wallMaterial == wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y)).wallMaterial == wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y - 0.64f)).wallMaterial == wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y)).wallMaterial == wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y)).wallMaterial != wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "W"))
								{
									flag4 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero4, "Anything"))
								{
									flag4 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero4, "ObjectRealSprite", 0.64f))
								{
									flag4 = false;
								}
								if (flag4 && zero4 != Vector2.zero)
								{
									ObjectReal objectReal8 = this.gc.spawnerMain.spawnObjectReal(zero4, null, "TrashCan");
									objectReal8.ShiftTowardWalls();
									m++;
								}
								else
								{
									tileData7 = this.gc.tileInfo.GetTileData(zero5);
									flag4 = true;
									if ((this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y + 0.64f)).wallMaterial == wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y)).wallMaterial == wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y - 0.64f)).wallMaterial == wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y)).wallMaterial == wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y)).wallMaterial != wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text4 == "W"))
									{
										flag4 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero5, "Anything"))
									{
										flag4 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero5, "ObjectRealSprite", 0.64f))
									{
										flag4 = false;
									}
									if (flag4 && zero5 != Vector2.zero)
									{
										ObjectReal objectReal9 = this.gc.spawnerMain.spawnObjectReal(zero5, null, "TrashCan");
										objectReal9.ShiftTowardWalls();
										m++;
									}
								}
							}
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + m);
					}
				}
				bool hasVendorCarts = false;
				if (this.gc.levelTheme == 2)
				{
					hasVendorCarts = true;
				}
				if (this.gc.levelFeeling == "HarmAtIntervals" || this.gc.levelFeeling == "Lockdown" || this.gc.levelFeeling == "WarZone")
				{
					hasVendorCarts = false;
				}
				if (this.gc.customLevel)
				{
					hasVendorCarts = this.customLevel.levelFeatures.Contains("VendorCart");
				}
				if (hasVendorCarts)
				{
					Debug.Log("Loading Vendor Carts");
					int numObjects6 = 2;
					for (int n = 0; n < numObjects6; n++)
					{
						Vector2 myObjectLocation5 = Vector2.zero;
						int tries5 = 0;
						do
						{
							myObjectLocation5 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num23 = 0; num23 < this.gc.objectRealList.Count; num23++)
							{
								if (this.gc.objectRealList[num23].objectName == "VendorCart" && Vector2.Distance(this.gc.objectRealList[num23].tr.position, myObjectLocation5) < 28f)
								{
									myObjectLocation5 = Vector2.zero;
								}
							}
							if (myObjectLocation5 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(myObjectLocation5))
								{
									myObjectLocation5 = Vector2.zero;
								}
								if (this.gc.tileInfo.WaterNearby2(myObjectLocation5))
								{
									myObjectLocation5 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(myObjectLocation5))
								{
									myObjectLocation5 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(myObjectLocation5))
								{
									myObjectLocation5 = Vector2.zero;
								}
							}
							tries5++;
						}
						while ((myObjectLocation5 == Vector2.zero || Vector2.Distance(myObjectLocation5, this.gc.playerAgent.tr.position) < 10f) && tries5 < 100);
						if (myObjectLocation5 != Vector2.zero && tries5 < 100)
						{
							ObjectReal objectReal10 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation5, null, "VendorCart");
							Vector2 vector5 = Vector2.zero;
							int num24 = 0;
							do
							{
								vector5 = this.gc.tileInfo.FindLocationNearLocation(myObjectLocation5, null, 0.64f, 1.28f, true, true);
								num24++;
							}
							while (vector5 == Vector2.zero && num24 < 500);
							if (num24 >= 500 && vector5 == Vector2.zero)
							{
								objectReal10.RemoveMe();
							}
							else if (vector5 != Vector2.zero)
							{
								string text5 = "Shopkeeper";
								if (n == 1)
								{
									text5 = "Bartender";
								}
								Agent agent = this.gc.spawnerMain.SpawnAgent(vector5, null, text5);
								agent.SetDefaultGoal("Guard");
								agent.startingAngle = 270;
								objectReal10.owner = 255;
								agent.ownerID = 255;
							}
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + n);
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
						for (int j2 = 0; j2 < this.gc.tileInfo.lockdownZones.Count; j2++)
						{
							Vector2 myObjectLocation6 = Vector2.zero;
							int tries6 = 0;
							do
							{
								myObjectLocation6 = this.gc.tileInfo.FindRandLocationGeneral(2f);
								for (int num25 = 0; num25 < this.gc.objectRealList.Count; num25++)
								{
									if (this.gc.objectRealList[num25].objectName == "PoliceBox" && Vector2.Distance(this.gc.objectRealList[num25].tr.position, myObjectLocation6) < 14f)
									{
										myObjectLocation6 = Vector2.zero;
									}
								}
								if (myObjectLocation6 != Vector2.zero)
								{
									if (this.gc.tileInfo.WaterNearby(myObjectLocation6))
									{
										myObjectLocation6 = Vector2.zero;
									}
									if (this.gc.tileInfo.IceNearby(myObjectLocation6))
									{
										myObjectLocation6 = Vector2.zero;
									}
									if (this.gc.tileInfo.BridgeNearby(myObjectLocation6))
									{
										myObjectLocation6 = Vector2.zero;
									}
									if (this.gc.tileInfo.GetTileData(myObjectLocation6).lockdownZone != this.gc.tileInfo.lockdownZones[j2])
									{
										myObjectLocation6 = Vector2.zero;
									}
								}
								tries6++;
							}
							while ((myObjectLocation6 == Vector2.zero || Vector2.Distance(myObjectLocation6, this.gc.playerAgent.tr.position) < 5f) && tries6 < 500);
							if (myObjectLocation6 != Vector2.zero)
							{
								ObjectReal objectReal11 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation6, null, "PoliceBox");
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + j2);
						}
					}
					else
					{
						int numObjects7 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						for (int i2 = 0; i2 < numObjects7; i2++)
						{
							Vector2 myObjectLocation7 = Vector2.zero;
							int tries7 = 0;
							do
							{
								myObjectLocation7 = this.gc.tileInfo.FindRandLocationGeneral(2f);
								for (int num26 = 0; num26 < this.gc.objectRealList.Count; num26++)
								{
									if (this.gc.objectRealList[num26].objectName == "PoliceBox" && Vector2.Distance(this.gc.objectRealList[num26].tr.position, myObjectLocation7) < 14f)
									{
										myObjectLocation7 = Vector2.zero;
									}
								}
								if (myObjectLocation7 != Vector2.zero)
								{
									if (this.gc.tileInfo.WaterNearby(myObjectLocation7))
									{
										myObjectLocation7 = Vector2.zero;
									}
									if (this.gc.tileInfo.IceNearby(myObjectLocation7))
									{
										myObjectLocation7 = Vector2.zero;
									}
									if (this.gc.tileInfo.BridgeNearby(myObjectLocation7))
									{
										myObjectLocation7 = Vector2.zero;
									}
								}
								tries7++;
							}
							while ((myObjectLocation7 == Vector2.zero || Vector2.Distance(myObjectLocation7, this.gc.playerAgent.tr.position) < 5f) && tries7 < 100);
							if (myObjectLocation7 != Vector2.zero)
							{
								ObjectReal objectReal12 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation7, null, "PoliceBox");
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + i2);
						}
					}
				}
				bool hasAlarmButtons = false;
				if (this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || hasPoliceBoxes)
				{
					hasAlarmButtons = true;
				}
				if (this.gc.customLevel)
				{
					hasAlarmButtons = this.customLevel.levelFeatures.Contains("AlarmButton");
				}
				if (hasAlarmButtons)
				{
					Debug.Log("Loading Alarm Buttons");
					int numObjects8 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int i3 = 0; i3 < numObjects8; i3++)
					{
						Vector2 myObjectLocation8 = Vector2.zero;
						int tries8 = 0;
						do
						{
							myObjectLocation8 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num27 = 0; num27 < this.gc.objectRealList.Count; num27++)
							{
								if (this.gc.objectRealList[num27].objectName == "AlarmButton" && Vector2.Distance(this.gc.objectRealList[num27].tr.position, myObjectLocation8) < 14f)
								{
									myObjectLocation8 = Vector2.zero;
								}
							}
							if (myObjectLocation8 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(myObjectLocation8))
								{
									myObjectLocation8 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(myObjectLocation8))
								{
									myObjectLocation8 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(myObjectLocation8))
								{
									myObjectLocation8 = Vector2.zero;
								}
							}
							tries8++;
						}
						while ((myObjectLocation8 == Vector2.zero || Vector2.Distance(myObjectLocation8, this.gc.playerAgent.tr.position) < 5f) && tries8 < 100);
						if (myObjectLocation8 != Vector2.zero)
						{
							ObjectReal objectReal13 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation8, null, "AlarmButton");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i3);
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
					int numObjects9 = (int)((float)global::UnityEngine.Random.Range(4, 8) * this.levelSizeModifier);
					for (int i4 = 0; i4 < numObjects9; i4++)
					{
						Vector2 myObjectLocation9 = Vector2.zero;
						int tries9 = 0;
						do
						{
							myObjectLocation9 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num28 = 0; num28 < this.gc.objectRealList.Count; num28++)
							{
								if (this.gc.objectRealList[num28].objectName == "Manhole" && Vector2.Distance(this.gc.objectRealList[num28].tr.position, myObjectLocation9) < 14f)
								{
									myObjectLocation9 = Vector2.zero;
								}
							}
							if (myObjectLocation9 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(myObjectLocation9))
								{
									myObjectLocation9 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(myObjectLocation9))
								{
									myObjectLocation9 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(myObjectLocation9))
								{
									myObjectLocation9 = Vector2.zero;
								}
							}
							tries9++;
						}
						while ((myObjectLocation9 == Vector2.zero || Vector2.Distance(myObjectLocation9, this.gc.elevatorDown.tr.position) < 20f || Vector2.Distance(myObjectLocation9, this.gc.elevatorUp.tr.position) < 20f) && tries9 < 100);
						if (myObjectLocation9 != Vector2.zero && Vector2.Distance(myObjectLocation9, this.gc.elevatorDown.tr.position) >= 20f && Vector2.Distance(myObjectLocation9, this.gc.elevatorUp.tr.position) >= 20f)
						{
							ObjectReal objectReal14 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation9, null, "Manhole");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i4);
					}
				}
				bool hasManholes = false;
				if ((this.gc.levelTheme == 3 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && !hasManholesWarZone)
				{
					hasManholes = true;
				}
				if (this.gc.customLevel)
				{
					hasManholes = this.customLevel.levelFeatures.Contains("Manhole");
				}
				if (hasManholes)
				{
					Debug.Log("Loading Manholes");
					int numObjects10 = (int)((float)global::UnityEngine.Random.Range(8, 12) * this.levelSizeModifier);
					for (int i5 = 0; i5 < numObjects10; i5++)
					{
						Vector2 myObjectLocation10 = Vector2.zero;
						int tries10 = 0;
						do
						{
							myObjectLocation10 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num29 = 0; num29 < this.gc.objectRealList.Count; num29++)
							{
								if (this.gc.objectRealList[num29].objectName == "Manhole" && Vector2.Distance(this.gc.objectRealList[num29].tr.position, myObjectLocation10) < 14f)
								{
									myObjectLocation10 = Vector2.zero;
								}
							}
							if (myObjectLocation10 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(myObjectLocation10))
								{
									myObjectLocation10 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(myObjectLocation10))
								{
									myObjectLocation10 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(myObjectLocation10))
								{
									myObjectLocation10 = Vector2.zero;
								}
							}
							tries10++;
						}
						while ((myObjectLocation10 == Vector2.zero || Vector2.Distance(myObjectLocation10, this.gc.playerAgent.tr.position) < 5f) && tries10 < 100);
						if (myObjectLocation10 != Vector2.zero && Vector2.Distance(myObjectLocation10, this.gc.playerAgent.tr.position) >= 5f)
						{
							ObjectReal objectReal15 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation10, null, "Manhole");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i5);
					}
					int numHiddenAgents = (int)((float)global::UnityEngine.Random.Range(2, 4) * this.levelSizeModifier);
					List<Manhole> manholeList = new List<Manhole>();
					for (int num30 = 0; num30 < this.gc.objectRealList.Count; num30++)
					{
						if (this.gc.objectRealList[num30].objectName == "Manhole")
						{
							manholeList.Add((Manhole)this.gc.objectRealList[num30]);
						}
					}
					if (manholeList.Count > 0)
					{
						for (int i6 = 0; i6 < numHiddenAgents; i6++)
						{
							int tries11 = 0;
							bool foundMyManhole = true;
							Manhole myManhole = null;
							do
							{
								global::UnityEngine.Random.InitState(this.randomSeedNum + i6 + ++randomCount);
								myManhole = manholeList[global::UnityEngine.Random.Range(0, manholeList.Count)];
								foundMyManhole = true;
								for (int num31 = 0; num31 < this.gc.agentList.Count; num31++)
								{
									if (this.gc.agentList[num31].oma.hidden && Vector2.Distance(myManhole.tr.position, this.gc.agentList[num31].tr.position) < 10f)
									{
										tries11++;
										foundMyManhole = false;
									}
								}
								tries11++;
							}
							while (tries11 < 50 && !foundMyManhole);
							if (foundMyManhole)
							{
								string text6 = this.gc.Choose<string>("Thief", "Thief", new string[] { "Thief", "Cannibal" });
								if ((!(text6 == "Thief") || !this.gc.challenges.Contains("ThiefNoSteal")) && (!(text6 == "Cannibal") || !this.gc.challenges.Contains("CannibalsDontAttack")))
								{
									Agent agent2 = this.gc.spawnerMain.SpawnAgent(myManhole.tr.position, myManhole, text6);
									agent2.SetDefaultGoal("Idle");
									agent2.statusEffects.BecomeHidden(myManhole);
									agent2.oma.mustBeGuilty = true;
								}
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + i6);
						}
					}
				}
				bool hasFireHydrants = false;
				if (this.gc.levelTheme == 0 || this.gc.levelTheme == 1 || this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasFireHydrants = true;
				}
				if (this.gc.customLevel)
				{
					hasFireHydrants = this.customLevel.levelFeatures.Contains("FireHydrant");
				}
				if (hasFireHydrants)
				{
					Debug.Log("Loading Fire Hydrants");
					int numObjects11 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int i7 = 0; i7 < numObjects11; i7++)
					{
						Vector2 myObjectLocation11 = Vector2.zero;
						int tries12 = 0;
						do
						{
							myObjectLocation11 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num32 = 0; num32 < this.gc.objectRealList.Count; num32++)
							{
								if (this.gc.objectRealList[num32].objectName == "FireHydrant" && Vector2.Distance(this.gc.objectRealList[num32].tr.position, myObjectLocation11) < 14f)
								{
									myObjectLocation11 = Vector2.zero;
								}
							}
							if (myObjectLocation11 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(myObjectLocation11))
								{
									myObjectLocation11 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(myObjectLocation11))
								{
									myObjectLocation11 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(myObjectLocation11))
								{
									myObjectLocation11 = Vector2.zero;
								}
							}
							tries12++;
						}
						while ((myObjectLocation11 == Vector2.zero || Vector2.Distance(myObjectLocation11, this.gc.playerAgent.tr.position) < 5f) && tries12 < 100);
						if (myObjectLocation11 != Vector2.zero)
						{
							ObjectReal objectReal16 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation11, null, "FireHydrant");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i7);
					}
				}
				bool hasExplodingAndSlimeBarrels = false;
				if (this.gc.levelTheme == 1)
				{
					hasExplodingAndSlimeBarrels = true;
				}
				if (this.gc.customLevel)
				{
					hasExplodingAndSlimeBarrels = this.customLevel.levelFeatures.Contains("ExplodingSlimeBarrel");
				}
				if (hasExplodingAndSlimeBarrels || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					Debug.Log("Loading Exploding and Slime Barrels");
					int numObjects12 = (int)((float)global::UnityEngine.Random.Range(11, 16) * this.levelSizeModifier);
					for (int i8 = 0; i8 < numObjects12; i8++)
					{
						Vector2 myObjectLocation12 = Vector2.zero;
						int tries13 = 0;
						do
						{
							myObjectLocation12 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							tries13++;
						}
						while ((myObjectLocation12 == Vector2.zero || Vector2.Distance(myObjectLocation12, this.gc.playerAgent.tr.position) < 5f) && tries13 < 100);
						string barrelType = this.gc.Choose<string>("ExplodingBarrel", "SlimeBarrel", new string[0]);
						if (myObjectLocation12 != Vector2.zero)
						{
							ObjectReal objectReal17 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation12, null, barrelType);
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i8);
					}
				}
				bool hasFlamingBarrels = false;
				if (this.gc.levelTheme == 0 || this.gc.levelTheme == 1 || this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasFlamingBarrels = true;
				}
				if (this.gc.customLevel)
				{
					hasFlamingBarrels = this.customLevel.levelFeatures.Contains("FlamingBarrel");
				}
				if (hasFlamingBarrels)
				{
					Debug.Log("Loading Flaming Barrels");
					int numObjects13 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int i9 = 0; i9 < numObjects13; i9++)
					{
						Vector2 myObjectLocation13 = Vector2.zero;
						int tries14 = 0;
						do
						{
							myObjectLocation13 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							if (myObjectLocation13 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(myObjectLocation13))
								{
									myObjectLocation13 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(myObjectLocation13))
								{
									myObjectLocation13 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(myObjectLocation13))
								{
									myObjectLocation13 = Vector2.zero;
								}
							}
							tries14++;
						}
						while ((myObjectLocation13 == Vector2.zero || Vector2.Distance(myObjectLocation13, this.gc.playerAgent.tr.position) < 5f) && tries14 < 100);
						if (myObjectLocation13 != Vector2.zero)
						{
							ObjectReal objectReal18 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation13, null, "FlamingBarrel");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i9);
					}
				}
				if (this.hasFlameGrates)
				{
					Debug.Log("Loading Flame Grates");
					int numObjects14 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int i10 = 0; i10 < numObjects14; i10++)
					{
						Vector2 myLoc = Vector2.zero;
						int tries15 = 0;
						bool nearOil = false;
						do
						{
							myLoc = this.gc.tileInfo.FindRandLocationGeneral(1f);
							tries15++;
							nearOil = false;
							if (myLoc != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector3(myLoc.x, myLoc.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(myLoc.x, myLoc.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(myLoc.x, myLoc.y - 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(myLoc.x + 0.64f, myLoc.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(myLoc.x - 0.64f, myLoc.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(myLoc.x + 0.64f, myLoc.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(myLoc.x + 0.64f, myLoc.y - 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(myLoc.x - 0.64f, myLoc.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(myLoc.x - 0.64f, myLoc.y - 0.64f, 0f)).spillOil))
							{
								nearOil = true;
							}
							TileData tileData8 = this.gc.tileInfo.GetTileData(myLoc);
						}
						while ((myLoc == Vector2.zero || Vector2.Distance(myLoc, this.gc.playerAgent.tr.position) < 7f || nearOil) && tries15 < 100);
						tries15 = 0;
						if (myLoc == Vector2.zero)
						{
							global::UnityEngine.Random.InitState(this.randomSeedNum + i10 + ++randomCount);
							do
							{
								myLoc = this.gc.tileInfo.FindRandLocationGeneral();
								tries15++;
							}
							while ((myLoc == Vector2.zero || Vector2.Distance(myLoc, this.gc.playerAgent.tr.position) < 5f) && tries15 < 50);
						}
						if (myLoc != Vector2.zero)
						{
							ObjectReal objectReal19 = this.gc.spawnerMain.spawnObjectReal(myLoc, null, "FlameGrate");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i10);
					}
				}
				bool hasBarbecues = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasBarbecues = true;
				}
				if (this.gc.customLevel)
				{
					hasBarbecues = this.customLevel.levelFeatures.Contains("Barbecue");
				}
				if (hasBarbecues)
				{
					Debug.Log("Loading Barbecues");
					int numObjects15 = (int)((float)global::UnityEngine.Random.Range(3, 5) * this.levelSizeModifier);
					for (int i11 = 0; i11 < numObjects15; i11++)
					{
						Vector2 myObjectLocation14 = Vector2.zero;
						int tries16 = 0;
						do
						{
							myObjectLocation14 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num33 = 0; num33 < this.gc.objectRealList.Count; num33++)
							{
								if (this.gc.objectRealList[num33].objectName == "Barbecue" && Vector2.Distance(this.gc.objectRealList[num33].tr.position, myObjectLocation14) < 14f)
								{
									myObjectLocation14 = Vector2.zero;
								}
							}
							tries16++;
						}
						while ((myObjectLocation14 == Vector2.zero || Vector2.Distance(myObjectLocation14, this.gc.playerAgent.tr.position) < 5f) && tries16 < 100);
						if (myObjectLocation14 != Vector2.zero)
						{
							ObjectReal objectReal20 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation14, null, "Barbecue");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i11);
					}
				}
				bool hasFountains = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasFountains = true;
				}
				hasFountains = false;
				if (hasFountains)
				{
					Debug.Log("Loading Fountains");
					int numObjects16 = 1;
					for (int i12 = 0; i12 < numObjects16; i12++)
					{
						Vector2 myObjectLocation15 = Vector2.zero;
						int tries17 = 0;
						do
						{
							myObjectLocation15 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num34 = 0; num34 < this.gc.objectRealList.Count; num34++)
							{
								if (this.gc.objectRealList[num34].objectName == "Fountain" && Vector2.Distance(this.gc.objectRealList[num34].tr.position, myObjectLocation15) < 14f)
								{
									myObjectLocation15 = Vector2.zero;
								}
							}
							tries17++;
						}
						while ((myObjectLocation15 == Vector2.zero || Vector2.Distance(myObjectLocation15, this.gc.playerAgent.tr.position) < 5f) && tries17 < 100);
						if (myObjectLocation15 != Vector2.zero)
						{
							ObjectReal objectReal21 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation15, null, "Fountain");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i12);
					}
				}
				bool hasTrees = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasTrees = true;
				}
				if (this.gc.customLevel)
				{
					hasTrees = this.customLevel.levelFeatures.Contains("Tree");
				}
				if (hasTrees)
				{
					Debug.Log("Loading Trees");
					int numObjects17 = (int)((float)global::UnityEngine.Random.Range(30, 40) * this.levelSizeModifier);
					for (int i13 = 0; i13 < numObjects17; i13++)
					{
						Vector2 myObjectLocation16 = Vector2.zero;
						int tries18 = 0;
						do
						{
							myObjectLocation16 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							tries18++;
						}
						while ((myObjectLocation16 == Vector2.zero || Vector2.Distance(myObjectLocation16, this.gc.playerAgent.tr.position) < 5f) && tries18 < 100);
						if (myObjectLocation16 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation16.x, myObjectLocation16.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation16.x + 0.64f, myObjectLocation16.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation16.x + 0.64f, myObjectLocation16.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation16.x + 0.64f, myObjectLocation16.y)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation16.x, myObjectLocation16.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation16.x - 0.64f, myObjectLocation16.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation16.x - 0.64f, myObjectLocation16.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation16.x - 0.64f, myObjectLocation16.y)).lake))
						{
							myObjectLocation16 = Vector2.zero;
						}
						if (myObjectLocation16 != Vector2.zero)
						{
							ObjectReal objectReal22 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation16, null, "Tree");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i13);
					}
				}
				bool hasBoulders = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasBoulders = true;
				}
				if (this.gc.customLevel)
				{
					hasBoulders = this.customLevel.levelFeatures.Contains("Boulder");
				}
				if (hasBoulders)
				{
					Debug.Log("Loading Boulders");
					int numObjects18 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int i14 = 0; i14 < numObjects18; i14++)
					{
						Vector2 myObjectLocation17 = Vector2.zero;
						int tries19 = 0;
						do
						{
							myObjectLocation17 = this.gc.tileInfo.FindRandLocationGeneral(1.28f);
							tries19++;
						}
						while ((myObjectLocation17 == Vector2.zero || Vector2.Distance(myObjectLocation17, this.gc.playerAgent.tr.position) < 5f) && tries19 < 100);
						if (myObjectLocation17 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation17.x, myObjectLocation17.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation17.x + 0.64f, myObjectLocation17.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation17.x + 0.64f, myObjectLocation17.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation17.x + 0.64f, myObjectLocation17.y)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation17.x, myObjectLocation17.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation17.x - 0.64f, myObjectLocation17.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation17.x - 0.64f, myObjectLocation17.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation17.x - 0.64f, myObjectLocation17.y)).lake))
						{
							myObjectLocation17 = Vector2.zero;
						}
						if (myObjectLocation17 != Vector2.zero)
						{
							ObjectReal objectReal23 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation17, null, "Boulder");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i14);
					}
					numObjects18 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int i15 = 0; i15 < numObjects18; i15++)
					{
						Vector2 myObjectLocation18 = Vector2.zero;
						int tries20 = 0;
						do
						{
							myObjectLocation18 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							tries20++;
						}
						while ((myObjectLocation18 == Vector2.zero || Vector2.Distance(myObjectLocation18, this.gc.playerAgent.tr.position) < 5f) && tries20 < 100);
						if (myObjectLocation18 != Vector2.zero)
						{
							ObjectReal objectReal24 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation18, null, "BoulderSmall");
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i15);
					}
				}
				bool hasBushes = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasBushes = true;
				}
				if (this.gc.customLevel)
				{
					hasBushes = this.customLevel.levelFeatures.Contains("Bush");
				}
				if (hasBushes)
				{
					Debug.Log("Loading Bushes");
					global::UnityEngine.Random.InitState(this.randomSeedNum);
					int numObjects19 = (int)((float)global::UnityEngine.Random.Range(20, 30) * this.levelSizeModifier);
					for (int i16 = 0; i16 < numObjects19; i16++)
					{
						Vector2 myObjectLocation19 = Vector2.zero;
						int tries21 = 0;
						do
						{
							myObjectLocation19 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							for (int num35 = 0; num35 < this.gc.objectRealList.Count; num35++)
							{
								if (this.gc.objectRealList[num35].objectName == "VendorCart" && Vector2.Distance(this.gc.objectRealList[num35].tr.position, myObjectLocation19) < 4f)
								{
									myObjectLocation19 = Vector2.zero;
								}
							}
							tries21++;
						}
						while ((myObjectLocation19 == Vector2.zero || Vector2.Distance(myObjectLocation19, this.gc.playerAgent.tr.position) < 5f) && tries21 < 100);
						tries21 = 0;
						if (myObjectLocation19 == Vector2.zero)
						{
							global::UnityEngine.Random.InitState(this.randomSeedNum + i16 + ++randomCount);
							do
							{
								myObjectLocation19 = this.gc.tileInfo.FindRandLocationGeneral();
								tries21++;
							}
							while ((myObjectLocation19 == Vector2.zero || Vector2.Distance(myObjectLocation19, this.gc.playerAgent.tr.position) < 5f) && tries21 < 50);
						}
						if (myObjectLocation19 != Vector2.zero)
						{
							this.gc.tileInfo.CreateBushCluster(myObjectLocation19, 0);
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i16);
					}
					int numHiddenAgents2 = (int)((float)global::UnityEngine.Random.Range(4, 6) * this.levelSizeModifier);
					List<Bush> bushList = new List<Bush>();
					for (int num36 = 0; num36 < this.gc.objectRealList.Count; num36++)
					{
						if (this.gc.objectRealList[num36].objectName == "Bush")
						{
							bushList.Add((Bush)this.gc.objectRealList[num36]);
						}
					}
					for (int i17 = 0; i17 < numHiddenAgents2; i17++)
					{
						int tries22 = 0;
						bool foundMyBush = true;
						Bush myBush = null;
						global::UnityEngine.Random.InitState(this.randomSeedNum + i17 + ++randomCount);
						do
						{
							myBush = bushList[global::UnityEngine.Random.Range(0, bushList.Count)];
							foundMyBush = true;
							for (int num37 = 0; num37 < this.gc.agentList.Count; num37++)
							{
								if (this.gc.agentList[num37].oma.hidden && Vector2.Distance(myBush.tr.position, this.gc.agentList[num37].tr.position) < 10f)
								{
									tries22++;
									foundMyBush = false;
								}
							}
							if (Vector2.Distance(myBush.tr.position, this.gc.playerAgent.tr.position) < 10f)
							{
								foundMyBush = false;
							}
							tries22++;
						}
						while (tries22 < 50 && !foundMyBush);
						if (foundMyBush && !this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.levelFeeling != "HarmAtIntervals")
						{
							Agent agent3 = this.gc.spawnerMain.SpawnAgent(myBush.tr.position, myBush, "Cannibal");
							agent3.SetDefaultGoal("Idle");
							agent3.statusEffects.BecomeHidden(null);
							agent3.hiddenInBush = myBush;
							myBush.TurnOnShake();
							agent3.noEnforcerAlert = true;
							agent3.oma.mustBeGuilty = true;
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i17);
					}
				}
				bool hasMines = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasMines = true;
				}
				if (this.gc.customLevel)
				{
					hasMines = this.customLevel.levelFeatures.Contains("Mine");
				}
				if (hasMines)
				{
					Debug.Log("Loading Mines");
					if (this.gc.levelTheme == 2)
					{
						for (int j3 = 0; j3 < this.levelChunks.Count; j3++)
						{
							if (this.levelChunks[j3].description == "MilitaryOutpost")
							{
								int numObjects20 = global::UnityEngine.Random.Range(5, 10);
								for (int i18 = 0; i18 < numObjects20; i18++)
								{
									Vector2 myObjectLocation20 = Vector2.zero;
									int tries23 = 0;
									do
									{
										myObjectLocation20 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
										tries23++;
										if (((myObjectLocation20.x <= this.levelChunks[j3].chunkEdgeE || myObjectLocation20.x >= this.levelChunks[j3].chunkEdgeE + this.chunkSize) && (myObjectLocation20.x >= this.levelChunks[j3].chunkEdgeW || myObjectLocation20.x <= this.levelChunks[j3].chunkEdgeW - this.chunkSize)) || myObjectLocation20.y <= this.levelChunks[j3].chunkEdgeS - this.chunkSize || myObjectLocation20.y >= this.levelChunks[j3].chunkEdgeN + this.chunkSize)
										{
											if (((myObjectLocation20.y <= this.levelChunks[j3].chunkEdgeN || myObjectLocation20.y >= this.levelChunks[j3].chunkEdgeN + this.chunkSize) && (myObjectLocation20.y >= this.levelChunks[j3].chunkEdgeS || myObjectLocation20.y <= this.levelChunks[j3].chunkEdgeS - this.chunkSize)) || myObjectLocation20.x <= this.levelChunks[j3].chunkEdgeW - this.chunkSize || myObjectLocation20.x >= this.levelChunks[j3].chunkEdgeE + this.chunkSize)
											{
												myObjectLocation20 = Vector2.zero;
											}
										}
										for (int num38 = 0; num38 < this.gc.objectRealList.Count; num38++)
										{
											if (this.gc.objectRealList[num38].objectName == "Mine" && Vector2.Distance(this.gc.objectRealList[num38].tr.position, myObjectLocation20) < 1.92f)
											{
												myObjectLocation20 = Vector2.zero;
											}
										}
									}
									while ((myObjectLocation20 == Vector2.zero || Vector2.Distance(myObjectLocation20, this.gc.playerAgent.tr.position) < 5f) && tries23 < 100);
									tries23 = 0;
									if (myObjectLocation20 != Vector2.zero)
									{
										ObjectReal objectReal25 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation20, null, "Mine");
									}
									if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
									{
										yield return null;
										chunkStartTime = Time.realtimeSinceStartup;
									}
									global::UnityEngine.Random.InitState(this.randomSeedNum + i18);
								}
							}
						}
					}
					else
					{
						int numObjects21 = (int)((float)global::UnityEngine.Random.Range(5, 10) * this.levelSizeModifier);
						for (int i19 = 0; i19 < numObjects21; i19++)
						{
							Vector2 myObjectLocation21 = Vector2.zero;
							int tries24 = 0;
							do
							{
								myObjectLocation21 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
								for (int num39 = 0; num39 < this.gc.objectRealList.Count; num39++)
								{
									if (this.gc.objectRealList[num39].objectName == "Mine" && Vector2.Distance(this.gc.objectRealList[num39].tr.position, myObjectLocation21) < 1.92f)
									{
										myObjectLocation21 = Vector2.zero;
									}
								}
								tries24++;
							}
							while ((myObjectLocation21 == Vector2.zero || Vector2.Distance(myObjectLocation21, this.gc.playerAgent.tr.position) < 5f) && tries24 < 100);
							if (myObjectLocation21 != Vector2.zero)
							{
								ObjectReal objectReal26 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation21, null, "Mine");
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + i19);
						}
					}
				}
				bool hasBearTraps = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					hasBearTraps = true;
				}
				if (this.gc.customLevel)
				{
					hasBearTraps = this.customLevel.levelFeatures.Contains("BearTrap");
				}
				if (hasBearTraps)
				{
					Debug.Log("Loading Bear Traps");
					int numObjects22 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int i20 = 0; i20 < numObjects22; i20++)
					{
						Vector2 myObjectLocation22 = Vector2.zero;
						int tries25 = 0;
						do
						{
							myObjectLocation22 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							for (int num40 = 0; num40 < this.gc.itemList.Count; num40++)
							{
								if (this.gc.itemList[num40].objectName == "BearTrapPark" && Vector2.Distance(this.gc.itemList[num40].tr.position, myObjectLocation22) < 4f)
								{
									myObjectLocation22 = Vector2.zero;
								}
							}
							tries25++;
						}
						while ((myObjectLocation22 == Vector2.zero || Vector2.Distance(myObjectLocation22, this.gc.playerAgent.tr.position) < 5f) && tries25 < 100);
						tries25 = 0;
						if (myObjectLocation22 != Vector2.zero)
						{
							Item item = this.gc.spawnerMain.SpawnItem(myObjectLocation22, "BearTrapPark");
							item.interactable = false;
							item.SetCantPickUp(true);
							item.dangerous = true;
							item.danger = this.gc.spawnerMain.SpawnDanger(item, "Major", "Normal");
							item.danger.noFlee = true;
							item.dangerPenaltyAmount = 100000;
							item.danger.avoidInCombat = false;
							this.gc.objectModifyEnvironmentList.Add(item);
							this.gc.tileInfo.GetTileData(myObjectLocation22).dangerousToWalk = true;
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i20);
					}
				}
				bool hasLamps = true;
				if (this.gc.customLevel)
				{
					hasLamps = this.customLevel.levelFeatures.Contains("Lamp");
				}
				if (hasLamps)
				{
					Debug.Log("Loading Lamps");
					int numObjects23 = (int)((float)global::UnityEngine.Random.Range(18, 22) * this.levelSizeModifier);
					List<int> spawnedInChunks2 = new List<int>();
					for (int i21 = 0; i21 < numObjects23; i21++)
					{
						Vector2 myObjectLocation23 = Vector2.zero;
						int tries26 = 0;
						do
						{
							myObjectLocation23 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							if (myObjectLocation23 != Vector2.zero)
							{
								TileData tileData9 = this.gc.tileInfo.GetTileData(myObjectLocation23);
								int num41 = 0;
								for (int num42 = 0; num42 < spawnedInChunks2.Count; num42++)
								{
									if (spawnedInChunks2[num42] == tileData9.chunkID)
									{
										num41++;
									}
								}
								if (num41 >= 3)
								{
									myObjectLocation23 = Vector2.zero;
								}
							}
							if (myObjectLocation23 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(myObjectLocation23))
								{
									myObjectLocation23 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(myObjectLocation23))
								{
									myObjectLocation23 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(myObjectLocation23))
								{
									myObjectLocation23 = Vector2.zero;
								}
							}
							tries26++;
						}
						while ((myObjectLocation23 == Vector2.zero || Vector2.Distance(myObjectLocation23, this.gc.playerAgent.tr.position) < 5f) && tries26 < 100);
						if (myObjectLocation23 != Vector2.zero)
						{
							ObjectReal objectReal27 = this.gc.spawnerMain.spawnObjectReal(myObjectLocation23, null, "Lamp");
							TileData tileData10 = this.gc.tileInfo.GetTileData(myObjectLocation23);
							spawnedInChunks2.Add(tileData10.chunkID);
						}
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i21);
					}
				}
				bool hasAmbientObjects = true;
				if (hasAmbientObjects)
				{
					Debug.Log("Loading Ambient Objects");
					for (int num43 = 0; num43 < this.levelChunks.Count; num43++)
					{
						Chunk chunk = this.levelChunks[num43];
						string text7 = string.Empty;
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
												text7 = "ParkAmbience";
											}
										}
										else
										{
											text7 = "CavernAmbience";
										}
									}
									else
									{
										text7 = "SpaAmbience";
									}
								}
							}
							else
							{
								text7 = "GraveyardAmbience";
							}
						}
						if (text7 != string.Empty)
						{
							if (chunk.shape == 6)
							{
								Vector2 vector6 = new Vector2((chunk.chunkLeash1Tr.x + chunk.chunkLeash2Tr.x + chunk.chunkLeash3Tr.x + chunk.chunkLeash4Tr.x) / 4f, (chunk.chunkLeash1Tr.y + chunk.chunkLeash2Tr.y + chunk.chunkLeash3Tr.y + chunk.chunkLeash4Tr.y) / 4f);
								ObjectReal objectReal28 = this.gc.spawnerMain.spawnObjectReal(vector6, null, "AmbientObject");
								objectReal28.GetComponent<AmbientObject>().ambientAudioForObject = text7 + "_Huge";
							}
							else if (chunk.shape == 5)
							{
								ObjectReal objectReal29 = this.gc.spawnerMain.spawnObjectReal(chunk.chunkLeash1Tr, null, "AmbientObject");
								objectReal29.GetComponent<AmbientObject>().ambientAudioForObject = text7 + "_Long";
							}
							else
							{
								ObjectReal objectReal30 = this.gc.spawnerMain.spawnObjectReal(chunk.chunkLeash1Tr, null, "AmbientObject");
								objectReal30.GetComponent<AmbientObject>().ambientAudioForObject = text7;
							}
						}
					}
				}
				if (this.LevelContainsMayor())
				{
				}
				bool hasMayor = false;
				if (this.LevelContainsMayor())
				{
					hasMayor = true;
				}
				if (this.gc.customLevel)
				{
					hasMayor = this.customLevel.levelFeatures.Contains("Mayor");
				}
				if (hasMayor)
				{
					Debug.Log("Loading Mayor");
					bool spawnMayorCopsNearby = false;
					bool removeAgentsInBuilding = false;
					Agent mayorAgent = null;
					List<string> potentialMayorLocations = new List<string>();
					for (int num44 = 0; num44 < this.levelChunks.Count; num44++)
					{
						if (this.levelChunks[num44].description == "MayorHouse" && !potentialMayorLocations.Contains("Sleeping"))
						{
							potentialMayorLocations.Add("Sleeping");
						}
						if (this.levelChunks[num44].description == "DanceClub" && !potentialMayorLocations.Contains("Dancing"))
						{
							potentialMayorLocations.Add("Dancing");
						}
						if (this.levelChunks[num44].description == "Bar" && !potentialMayorLocations.Contains("Drinking"))
						{
							potentialMayorLocations.Add("Drinking");
						}
						if (this.levelChunks[num44].description == "MusicHall" && !potentialMayorLocations.Contains("WatchingShow"))
						{
							potentialMayorLocations.Add("WatchingShow");
						}
						if (this.levelChunks[num44].description == "MayorOffice" && !potentialMayorLocations.Contains("WalkingInOffice"))
						{
							potentialMayorLocations.Add("WalkingInOffice");
						}
						if (this.levelChunks[num44].description == "Bathhouse" && !potentialMayorLocations.Contains("Swimming"))
						{
							potentialMayorLocations.Add("Swimming");
						}
					}
					potentialMayorLocations.Add("Wandering");
					for (int num45 = 0; num45 < potentialMayorLocations.Count; num45++)
					{
						Debug.Log("Potential Location: " + potentialMayorLocations[num45]);
					}
					string mayorLocation = potentialMayorLocations[global::UnityEngine.Random.Range(0, potentialMayorLocations.Count)];
					Debug.Log("CHOSENLOCATION: " + mayorLocation);
					bool spawnedMayor = false;
					if (mayorLocation == "Sleeping")
					{
						for (int num46 = 0; num46 < this.gc.objectRealList.Count; num46++)
						{
							ObjectReal objectReal31 = this.gc.objectRealList[num46];
							if (objectReal31.objectName == "Bed" && objectReal31.startingChunkRealDescription == "MayorHouse")
							{
								Vector2 vector7 = objectReal31.tr.position;
								string text8 = "Mayor";
								Agent agent4 = this.gc.spawnerMain.SpawnAgent(vector7, null, text8);
								spawnedMayor = true;
								mayorAgent = agent4;
								agent4.startingChunk = objectReal31.startingChunk;
								agent4.initialStartingChunk = agent4.startingChunk;
								agent4.startingChunkReal = objectReal31.startingChunkReal;
								agent4.startingChunkRealDescription = objectReal31.startingChunkRealDescription;
								agent4.SetDefaultGoal("Sleep");
								agent4.cantBump = true;
								agent4.ownerID = 1;
								spawnMayorCopsNearby = true;
								removeAgentsInBuilding = true;
								break;
							}
						}
					}
					else if (mayorLocation == "Dancing")
					{
						List<EventTriggerFloor> list4 = new List<EventTriggerFloor>();
						for (int num47 = 0; num47 < this.gc.objectRealList.Count; num47++)
						{
							ObjectReal objectReal32 = this.gc.objectRealList[num47];
							if (objectReal32.objectName == "EventTriggerFloor")
							{
								EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal32;
								if (eventTriggerFloor.triggerType == "MayorDancePosition")
								{
									list4.Add(eventTriggerFloor);
									Vector2 vector8 = objectReal32.tr.position;
									string text9 = "Mayor";
									Agent agent5 = this.gc.spawnerMain.SpawnAgent(vector8, null, text9);
									spawnedMayor = true;
									mayorAgent = agent5;
									agent5.startingChunk = objectReal32.startingChunk;
									agent5.initialStartingChunk = agent5.startingChunk;
									agent5.startingChunkReal = objectReal32.startingChunkReal;
									agent5.startingChunkRealDescription = objectReal32.startingChunkRealDescription;
									agent5.SetDefaultGoal("Dance");
									agent5.cantBump = true;
									spawnMayorCopsNearby = true;
									break;
								}
							}
						}
						if (list4.Count > 0)
						{
							EventTriggerFloor eventTriggerFloor2 = list4[global::UnityEngine.Random.Range(0, list4.Count)];
						}
					}
					else if (mayorLocation == "Drinking")
					{
						for (int num48 = 0; num48 < this.gc.objectRealList.Count; num48++)
						{
							ObjectReal objectReal33 = this.gc.objectRealList[num48];
							if (objectReal33.objectName == "BarStool" && objectReal33.startingChunkRealDescription == "Bar")
							{
								Vector2 vector9 = objectReal33.tr.position;
								string text10 = "Mayor";
								Agent agent6 = this.gc.spawnerMain.SpawnAgent(vector9, null, text10);
								spawnedMayor = true;
								mayorAgent = agent6;
								agent6.startingChunk = objectReal33.startingChunk;
								agent6.initialStartingChunk = agent6.startingChunk;
								agent6.startingChunkReal = objectReal33.startingChunkReal;
								agent6.startingChunkRealDescription = objectReal33.startingChunkRealDescription;
								agent6.cantBump = true;
								spawnMayorCopsNearby = true;
								break;
							}
						}
					}
					else if (mayorLocation == "WatchingShow")
					{
						for (int num49 = 0; num49 < this.gc.objectRealList.Count; num49++)
						{
							ObjectReal objectReal34 = this.gc.objectRealList[num49];
							if (objectReal34.objectName == "Chair2" && objectReal34.startingChunkRealDescription == "MusicHall")
							{
								Vector2 vector10 = objectReal34.tr.position;
								string text11 = "Mayor";
								Agent agent7 = this.gc.spawnerMain.SpawnAgent(vector10, null, text11);
								spawnedMayor = true;
								mayorAgent = agent7;
								agent7.startingChunk = objectReal34.startingChunk;
								agent7.initialStartingChunk = agent7.startingChunk;
								agent7.startingChunkReal = objectReal34.startingChunkReal;
								agent7.startingChunkRealDescription = objectReal34.startingChunkRealDescription;
								agent7.SetDefaultGoal("ListenToJokeNPC");
								agent7.cantBump = true;
								spawnMayorCopsNearby = true;
								break;
							}
						}
					}
					else if (mayorLocation == "Swimming")
					{
						List<EventTriggerFloor> list5 = new List<EventTriggerFloor>();
						for (int num50 = 0; num50 < this.gc.objectRealList.Count; num50++)
						{
							ObjectReal objectReal35 = this.gc.objectRealList[num50];
							if (objectReal35.objectName == "EventTriggerFloor")
							{
								EventTriggerFloor eventTriggerFloor3 = (EventTriggerFloor)objectReal35;
								if (eventTriggerFloor3.triggerType == "MayorSwimPosition")
								{
									list5.Add(eventTriggerFloor3);
									Vector2 vector11 = objectReal35.tr.position;
									string text12 = "Mayor";
									Agent agent8 = this.gc.spawnerMain.SpawnAgent(vector11, null, text12);
									spawnedMayor = true;
									mayorAgent = agent8;
									agent8.startingChunk = objectReal35.startingChunk;
									agent8.initialStartingChunk = agent8.startingChunk;
									agent8.startingChunkReal = objectReal35.startingChunkReal;
									agent8.startingChunkRealDescription = objectReal35.startingChunkRealDescription;
									agent8.SetDefaultGoal("Swim");
									agent8.agentHitboxScript.SetupBodyStrings();
									agent8.cantBump = true;
									spawnMayorCopsNearby = true;
									break;
								}
							}
						}
						if (list5.Count > 0)
						{
							EventTriggerFloor eventTriggerFloor4 = list5[global::UnityEngine.Random.Range(0, list5.Count)];
						}
					}
					else if (mayorLocation == "WalkingInOffice")
					{
						List<EventTriggerFloor> list6 = new List<EventTriggerFloor>();
						for (int num51 = 0; num51 < this.gc.objectRealList.Count; num51++)
						{
							ObjectReal objectReal36 = this.gc.objectRealList[num51];
							if (objectReal36.objectName == "EventTriggerFloor")
							{
								EventTriggerFloor eventTriggerFloor5 = (EventTriggerFloor)objectReal36;
								if (eventTriggerFloor5.triggerType == "MayorOfficePosition")
								{
									list6.Add(eventTriggerFloor5);
									Vector2 vector12 = objectReal36.tr.position;
									string text13 = "Mayor";
									Agent agent9 = this.gc.spawnerMain.SpawnAgent(vector12, null, text13);
									spawnedMayor = true;
									mayorAgent = agent9;
									agent9.startingChunk = objectReal36.startingChunk;
									agent9.initialStartingChunk = agent9.startingChunk;
									agent9.startingChunkReal = objectReal36.startingChunkReal;
									agent9.startingChunkRealDescription = objectReal36.startingChunkRealDescription;
									agent9.SetDefaultGoal("CuriousObject");
									agent9.relationships.SetupInterests();
									agent9.cantBump = true;
									agent9.ownerID = 1;
									spawnMayorCopsNearby = true;
									break;
								}
							}
						}
					}
					if (mayorLocation == "Wandering" || !spawnedMayor)
					{
						Vector2 myLocation = Vector2.zero;
						int tries27 = 0;
						do
						{
							myLocation = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
							tries27++;
						}
						while ((myLocation == Vector2.zero || Vector2.Distance(myLocation, this.gc.playerAgent.tr.position) < 10f) && tries27 < 300);
						string agentType = "Mayor";
						Agent myAgent = this.gc.spawnerMain.SpawnAgent(myLocation, null, agentType);
						mayorAgent = myAgent;
						myAgent.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
						myAgent.SetDefaultGoal("WanderFar");
						myLocation = Vector2.zero;
						tries27 = 0;
						do
						{
							myLocation = this.gc.tileInfo.FindLocationNearLocation(myAgent.tr.position, null, 0.32f, 1.28f, true, true);
							tries27++;
						}
						while (myLocation == Vector2.zero && tries27 < 300);
						if (myLocation != Vector2.zero)
						{
							Agent.gangCount++;
							myAgent.gang = Agent.gangCount;
							myAgent.modLeashes = 0;
							global::UnityEngine.Random.InitState(this.randomSeedNum + ++randomCount);
							int numGuards = global::UnityEngine.Random.Range(4, 6);
							for (int j4 = 0; j4 < numGuards; j4++)
							{
								agentType = "Cop2";
								if (this.replaceCopWithGangbanger)
								{
									agentType = "Gangbanger";
								}
								Agent myGuard = this.gc.spawnerMain.SpawnAgent(myLocation, null, agentType);
								myGuard.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								myGuard.SetDefaultGoal("WanderFar");
								myGuard.gang = Agent.gangCount;
								myGuard.modVigilant = 0;
								myGuard.guardingMayor = true;
								myGuard.modLeashes = 1;
								myGuard.specialWalkSpeed = myAgent.speedMax;
								myGuard.oma.mustBeGuilty = true;
								for (int num52 = 0; num52 < this.gc.agentList.Count; num52++)
								{
									Agent agent10 = this.gc.agentList[num52];
									if (agent10.gang == myAgent.gang)
									{
										myGuard.relationships.SetRelInitial(agent10, "Aligned");
										agent10.relationships.SetRelInitial(myGuard, "Aligned");
										if (!agent10.gangMembers.Contains(myGuard))
										{
											agent10.gangMembers.Add(myGuard);
										}
										if (!myGuard.gangMembers.Contains(agent10))
										{
											myGuard.gangMembers.Add(agent10);
										}
									}
								}
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + j4);
							}
						}
					}
					if (removeAgentsInBuilding)
					{
						List<Agent> list7 = new List<Agent>();
						for (int num53 = 0; num53 < this.gc.agentList.Count; num53++)
						{
							if (this.gc.agentList[num53].startingChunk == mayorAgent.startingChunk && !this.gc.agentList[num53].isMayor && !list7.Contains(this.gc.agentList[num53]))
							{
								list7.Add(this.gc.agentList[num53]);
							}
						}
						while (list7.Count > 0)
						{
							list7[0].DestroyMe();
							list7.Remove(list7[0]);
						}
					}
					if (spawnMayorCopsNearby)
					{
						for (int num54 = 0; num54 < 5; num54++)
						{
							string text14 = "Cop2";
							if (this.replaceCopWithGangbanger)
							{
								text14 = "Gangbanger";
							}
							int num55 = 0;
							Vector2 vector13 = Vector2.zero;
							do
							{
								vector13 = this.gc.tileInfo.FindLocationNearLocation(mayorAgent.tr.position, null, 0.32f, 1.28f, true, false);
								if (!this.gc.tileInfo.IsIndoors(vector13))
								{
									vector13 = Vector2.zero;
								}
								num55++;
							}
							while (vector13 == Vector2.zero && num55 < 300);
							if (vector13 != Vector2.zero)
							{
								Agent agent11 = this.gc.spawnerMain.SpawnAgent(vector13, null, text14);
								agent11.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent11.startingChunk = mayorAgent.startingChunk;
								agent11.initialStartingChunk = agent11.startingChunk;
								agent11.startingChunkReal = mayorAgent.startingChunkReal;
								agent11.startingChunkRealDescription = mayorAgent.startingChunkRealDescription;
								agent11.SetDefaultGoal("CuriousObject");
								agent11.relationships.SetupInterests();
								agent11.guardingMayor = true;
								agent11.modLeashes = 1;
								agent11.oma.mustBeGuilty = true;
								if (mayorLocation == "WalkingInOffice")
								{
									agent11.ownerID = 1;
									agent11.SetFollowing(mayorAgent);
								}
								else if (mayorLocation == "Sleeping")
								{
									agent11.ownerID = 1;
									agent11.oma.modProtectsProperty = 2;
								}
								else if (mayorLocation == "Swimming")
								{
									agent11.SetDefaultGoal("Swim");
									agent11.agentHitboxScript.SetupBodyStrings();
									agent11.SetFollowing(mayorAgent);
								}
								if (num54 < 3)
								{
									agent11.modVigilant = 0;
								}
							}
						}
					}
					for (int num56 = 0; num56 < this.gc.agentList.Count; num56++)
					{
						Agent agent12 = this.gc.agentList[num56];
						if (agent12.startingChunkRealDescription == "MayorHouse" || agent12.startingChunkRealDescription == "MayorOffice")
						{
							agent12.oma.mustBeGuilty = true;
						}
					}
				}
				if (this.gc.levelFeeling != "HarmAtIntervals")
				{
					bool hasSlumDwellers = true;
					if (this.gc.sessionDataBig.curLevel >= 1)
					{
						hasSlumDwellers = true;
					}
					if (this.gc.customLevel)
					{
						hasSlumDwellers = this.customLevel.levelFeatures.Contains("Hobo");
					}
					if (hasSlumDwellers && this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone")
					{
						Debug.Log("Loading Slum Dwellers");
						int numAgents = (int)((float)global::UnityEngine.Random.Range(16, 20) * this.levelSizeModifier);
						for (int i22 = 0; i22 < numAgents; i22++)
						{
							Vector2 myLocation2 = Vector2.zero;
							int tries28 = 0;
							do
							{
								myLocation2 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								tries28++;
							}
							while ((myLocation2 == Vector2.zero || Vector2.Distance(myLocation2, this.gc.playerAgent.tr.position) < 10f) && tries28 < 300);
							if (myLocation2 != Vector2.zero)
							{
								string text15 = "Hobo";
								global::UnityEngine.Random.InitState(this.randomSeedNum + i22 + ++randomCount);
								if (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))
								{
									text15 = this.gc.Choose<string>("Hobo", "Worker", new string[]
									{
										this.gc.rnd.RandomSelect("ParkAgent", "Agents"),
										"UpperCruster"
									});
									if (this.gc.percentChance(10))
									{
										text15 = "Thief";
									}
									if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
									{
										text15 = "Zombie";
									}
									if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
									{
										text15 = "Cannibal";
									}
									if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
									{
										text15 = "Doctor";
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
												text15 = "Firefighter";
											}
											else
											{
												text15 = this.gc.Choose<string>("Hobo", "UpperCruster", new string[0]);
											}
										}
										if (this.gc.percentChance(10))
										{
											text15 = "Thief";
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text15 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text15 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text15 = "Doctor";
										}
									}
									if (this.gc.levelTheme == 1)
									{
										if (this.gc.percentChance(10))
										{
											text15 = "Firefighter";
										}
										else if (hasPoliceBoxes)
										{
											text15 = this.gc.Choose<string>("Hobo", "Worker", new string[] { "UpperCruster" });
										}
										else
										{
											text15 = this.gc.Choose<string>("Hobo", "Worker", new string[0]);
										}
										if (this.gc.percentChance(10))
										{
											text15 = "Thief";
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text15 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text15 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text15 = "Doctor";
										}
									}
									else if (this.gc.levelTheme == 2)
									{
										if (hasPoliceBoxes)
										{
											this.gc.Choose<string>(this.gc.rnd.RandomSelect("ParkAgent", "Agents"), "UpperCruster", new string[0]);
										}
										else
										{
											text15 = this.gc.rnd.RandomSelect("ParkAgent", "Agents");
										}
										if (this.gc.percentChance(10))
										{
											text15 = "Thief";
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text15 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text15 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text15 = "Doctor";
										}
									}
									else if (this.gc.levelTheme == 3)
									{
										if (this.gc.percentChance(8))
										{
											text15 = "Firefighter";
										}
										else
										{
											text15 = this.gc.Choose<string>("Hobo", "UpperCruster", new string[] { "UpperCruster" });
										}
										if (this.gc.percentChance(10))
										{
											text15 = "Thief";
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text15 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text15 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text15 = "Doctor";
										}
										if (this.gc.percentChance(3))
										{
											text15 = "Vampire";
										}
									}
									else if (this.gc.levelTheme == 4)
									{
										if (this.gc.percentChance(8))
										{
											text15 = "Firefighter";
										}
										else
										{
											text15 = this.gc.Choose<string>("UpperCruster", "UpperCruster", new string[0]);
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text15 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text15 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text15 = "Doctor";
										}
										if (this.gc.percentChance(3))
										{
											text15 = "Vampire";
										}
									}
									else if (this.gc.levelTheme == 5)
									{
										if (this.gc.percentChance(10))
										{
											text15 = "Firefighter";
										}
										else
										{
											text15 = this.gc.Choose<string>("UpperCruster", "UpperCruster", new string[0]);
										}
										if (this.gc.challenges.Contains("ZombiesWelcome") && this.gc.percentChance(10))
										{
											text15 = "Zombie";
										}
										if (this.gc.challenges.Contains("CannibalsDontAttack") && this.gc.percentChance(10))
										{
											text15 = "Cannibal";
										}
										if (this.gc.challenges.Contains("DoctorsMoreImportant") && this.gc.percentChance(10))
										{
											text15 = "Doctor";
										}
									}
								}
								Agent agent13 = this.gc.spawnerMain.SpawnAgent(myLocation2, null, text15);
								agent13.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								if (text15 == "UpperCruster")
								{
									if (this.gc.percentChance(20))
									{
										myLocation2 = Vector2.zero;
										tries28 = 0;
										global::UnityEngine.Random.InitState(this.randomSeedNum + i22 + ++randomCount);
										do
										{
											myLocation2 = this.gc.tileInfo.FindLocationNearLocation(agent13.tr.position, null, 0.32f, 1.28f, true, true);
											tries28++;
										}
										while (myLocation2 == Vector2.zero && tries28 < 300);
										if (myLocation2 != Vector2.zero && tries28 < 300)
										{
											text15 = "Slave";
											Agent agent14 = this.gc.spawnerMain.SpawnAgent(myLocation2, null, text15);
											agent14.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
											agent14.relationships.SetRelInitial(agent13, "Submissive");
											agent13.relationships.SetRelInitial(agent14, "Aligned");
											agent14.slaveOwners.Add(agent13);
											Agent.gangCount++;
											agent13.gang = Agent.gangCount;
											agent14.gang = Agent.gangCount;
											agent14.modLeashes = 0;
											agent13.gangMembers.Add(agent14);
											agent14.gangMembers.Add(agent13);
											agent14.SetDefaultGoal("WanderFar");
										}
									}
								}
								else if (text15 == "Thief" && this.gc.percentChance(50))
								{
									agent13.losCheckAtIntervals = true;
								}
							}
							if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
							{
								yield return null;
								chunkStartTime = Time.realtimeSinceStartup;
							}
							global::UnityEngine.Random.InitState(this.randomSeedNum + i22);
						}
					}
					bool hasMusician = false;
					if ((this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && this.gc.percentChance(33))
					{
						hasMusician = true;
					}
					if (this.gc.customLevel)
					{
						hasMusician = this.customLevel.levelFeatures.Contains("Musician");
					}
					if (hasMusician && this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone")
					{
						Debug.Log("Loading Musician");
						int numAgents2 = 1;
						for (int i23 = 0; i23 < numAgents2; i23++)
						{
							Vector2 myLocation3 = Vector2.zero;
							int tries29 = 0;
							do
							{
								myLocation3 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								tries29++;
							}
							while ((myLocation3 == Vector2.zero || Vector2.Distance(myLocation3, this.gc.playerAgent.tr.position) < 10f) && tries29 < 300);
							if (myLocation3 != Vector2.zero && tries29 < 300)
							{
								string agentType2 = "Musician";
								Agent myAgent2 = this.gc.spawnerMain.SpawnAgent(myLocation3, null, agentType2);
								myAgent2.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								myAgent2.SetDefaultGoal("WanderFar");
								myLocation3 = Vector2.zero;
								myAgent2.mustSpillMoney = true;
								tries29 = 0;
								global::UnityEngine.Random.InitState(this.randomSeedNum + i23 + ++randomCount);
								do
								{
									myLocation3 = this.gc.tileInfo.FindLocationNearLocation(myAgent2.tr.position, null, 0.32f, 1.28f, true, true);
									tries29++;
								}
								while (myLocation3 == Vector2.zero && tries29 < 300);
								if (myLocation3 != Vector2.zero)
								{
									Agent.gangCount++;
									myAgent2.gang = Agent.gangCount;
									myAgent2.modLeashes = 0;
									global::UnityEngine.Random.InitState(this.randomSeedNum + i23 + ++randomCount);
									int numGuards2 = global::UnityEngine.Random.Range(2, 4);
									for (int j5 = 0; j5 < numGuards2; j5++)
									{
										if ((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 9) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 6))
										{
											agentType2 = "Guard2";
										}
										else
										{
											agentType2 = "Guard";
										}
										Agent myGuard2 = this.gc.spawnerMain.SpawnAgent(myLocation3, null, agentType2);
										myGuard2.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
										myGuard2.SetDefaultGoal("WanderFar");
										myGuard2.gang = Agent.gangCount;
										myGuard2.modLeashes = 0;
										myGuard2.modVigilant = 0;
										for (int num57 = 0; num57 < this.gc.agentList.Count; num57++)
										{
											Agent agent15 = this.gc.agentList[num57];
											if (agent15.gang == myAgent2.gang)
											{
												myGuard2.relationships.SetRelInitial(agent15, "Aligned");
												agent15.relationships.SetRelInitial(myGuard2, "Aligned");
												if (!agent15.gangMembers.Contains(myGuard2))
												{
													agent15.gangMembers.Add(myGuard2);
												}
												if (!myGuard2.gangMembers.Contains(agent15))
												{
													myGuard2.gangMembers.Add(agent15);
												}
											}
										}
										if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
										{
											yield return null;
											chunkStartTime = Time.realtimeSinceStartup;
										}
										global::UnityEngine.Random.InitState(this.randomSeedNum + j5);
									}
								}
							}
						}
					}
					bool hasCops = false;
					if ((this.gc.sessionDataBig.curLevel >= 2 || this.gc.levelTheme != 0) && this.gc.levelTheme != 2 && !this.gc.challenges.Contains("NoCops"))
					{
						hasCops = true;
					}
					if ((this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || this.gc.levelTheme == 5) && !this.gc.challenges.Contains("NoCops") && this.gc.debugMode)
					{
						hasCops = true;
					}
					if (this.gc.customLevel)
					{
						hasCops = this.customLevel.levelFeatures.Contains("Cop");
					}
					if (hasCops)
					{
						Debug.Log("Loading Cops");
						int numAgents3 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						numAgents3 -= earlyCops;
						for (int i24 = 0; i24 < numAgents3; i24++)
						{
							Vector2 myCopLocation = Vector2.zero;
							int tries30 = 0;
							do
							{
								myCopLocation = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								tries30++;
							}
							while ((myCopLocation == Vector2.zero || Vector2.Distance(myCopLocation, this.gc.playerAgent.tr.position) < 20f) && tries30 < 300);
							if (myCopLocation != Vector2.zero && tries30 < 300)
							{
								string agentType3 = "Cop";
								if (this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || this.gc.challenges.Contains("SupercopsReplaceCops"))
								{
									agentType3 = "Cop2";
								}
								if (this.replaceCopWithGangbanger)
								{
									agentType3 = "Gangbanger";
								}
								Agent myAgent3 = this.gc.spawnerMain.SpawnAgent(myCopLocation, null, agentType3);
								myAgent3.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								if ((agentType3 == "Cop" || agentType3 == "Cop2") && this.gc.levelFeeling == "Lockdown")
								{
									myAgent3.oma.modProtectsProperty = 1;
								}
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + i24);
							}
						}
					}
					bool hasExtraCops = false;
					if (this.gc.sessionData.nextLevelExtraCops)
					{
						hasExtraCops = true;
						this.gc.sessionData.nextLevelExtraCops = false;
					}
					if (hasExtraCops)
					{
						Debug.Log("Loading Extra Cops");
						int numAgents4 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						numAgents4 -= earlyCops;
						for (int i25 = 0; i25 < numAgents4; i25++)
						{
							Vector2 myCopLocation2 = Vector2.zero;
							int tries31 = 0;
							do
							{
								myCopLocation2 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								tries31++;
							}
							while ((myCopLocation2 == Vector2.zero || Vector2.Distance(myCopLocation2, this.gc.playerAgent.tr.position) < 20f) && tries31 < 300);
							if (myCopLocation2 != Vector2.zero && tries31 < 300)
							{
								string agentType4 = "Cop2";
								Agent myAgent4 = this.gc.spawnerMain.SpawnAgent(myCopLocation2, null, agentType4);
								myAgent4.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								if (this.gc.levelFeeling == "Lockdown")
								{
									myAgent4.oma.modProtectsProperty = 1;
								}
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + i25);
							}
						}
					}
					for (int num58 = 0; num58 < this.gc.objectRealList.Count; num58++)
					{
						ObjectReal objectReal37 = this.gc.objectRealList[num58];
						if (objectReal37.objectName == "PowerBox")
						{
							if (hasExtraPowerBoxes)
							{
								this.SpawnCopNearLocation(objectReal37.tr.position, 1.28f, 2.56f, this.gc.Choose<int>(2, 3, new int[0]));
							}
							else
							{
								this.SpawnCopNearLocation(objectReal37.tr.position, 1.28f, 2.56f);
							}
						}
						else if (objectReal37.objectName == "ATMMachine")
						{
							this.SpawnCopNearLocation(objectReal37.tr.position, 0.64f, 2.56f);
						}
					}
					bool hasCopBots = false;
					if (this.gc.levelTheme == 4 && !this.gc.challenges.Contains("NoCops"))
					{
						hasCopBots = true;
					}
					if (this.gc.customLevel)
					{
						hasCopBots = this.customLevel.levelFeatures.Contains("CopBot");
					}
					if (hasCopBots)
					{
						Debug.Log("Loading CopBots");
						int numAgents5 = (int)((float)global::UnityEngine.Random.Range(4, 6) * this.levelSizeModifier);
						string curSecurityType = "Normal";
						for (int i26 = 0; i26 < numAgents5; i26++)
						{
							Vector2 myCopLocation3 = Vector2.zero;
							int tries32 = 0;
							do
							{
								myCopLocation3 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								for (int num59 = 0; num59 < this.gc.agentList.Count; num59++)
								{
									if (this.gc.agentList[num59].agentName == "CopBot" && Vector2.Distance(this.gc.agentList[num59].tr.position, myCopLocation3) < 14f)
									{
										myCopLocation3 = Vector2.zero;
									}
								}
								tries32++;
							}
							while ((myCopLocation3 == Vector2.zero || Vector2.Distance(myCopLocation3, this.gc.playerAgent.tr.position) < 20f) && tries32 < 500);
							if (myCopLocation3 != Vector2.zero && tries32 < 500)
							{
								string agentType5 = "CopBot";
								Agent myAgent5 = this.gc.spawnerMain.SpawnAgent(myCopLocation3, null, agentType5);
								myAgent5.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								myAgent5.oma.securityType = myAgent5.oma.convertSecurityTypeToInt(curSecurityType);
								if (curSecurityType == "Normal")
								{
									curSecurityType = "ID";
								}
								else if (curSecurityType == "ID")
								{
									curSecurityType = "Weapons";
								}
								else if (curSecurityType == "Weapons")
								{
									curSecurityType = "Normal";
								}
								if (this.gc.levelFeeling == "Lockdown")
								{
									myAgent5.oma.modProtectsProperty = 1;
								}
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + i26);
							}
						}
					}
					bool hasZombies = false;
					if (this.gc.challenges.Contains("ZombieMutator"))
					{
						hasZombies = true;
					}
					if (this.gc.customLevel)
					{
						hasZombies = this.customLevel.levelFeatures.Contains("Zombie");
					}
					if (hasZombies)
					{
						Debug.Log("Loading Zombies");
						int numZombies = (int)((float)global::UnityEngine.Random.Range(25, 36) * this.levelSizeModifier);
						for (int i27 = 0; i27 < numZombies; i27++)
						{
							Vector2 myZombieLocation = Vector2.zero;
							int tries33 = 0;
							do
							{
								myZombieLocation = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								tries33++;
							}
							while ((myZombieLocation == Vector2.zero || Vector2.Distance(myZombieLocation, this.gc.playerAgent.tr.position) < 20f) && tries33 < 200);
							if (myZombieLocation != Vector2.zero && tries33 < 200)
							{
								string agentType6 = "Zombie";
								Agent myAgent6 = this.gc.spawnerMain.SpawnAgent(myZombieLocation, null, agentType6);
								myAgent6.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								myAgent6.lowerItemChance = true;
								global::UnityEngine.Object.Destroy(myAgent6.nonQuestObjectMarker);
								if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
								{
									yield return null;
									chunkStartTime = Time.realtimeSinceStartup;
								}
								global::UnityEngine.Random.InitState(this.randomSeedNum + i27);
							}
						}
					}
					bool hasRovingGangs = false;
					bool needsGangbangers = false;
					bool needsGangbangersB = false;
					if ((this.gc.sessionDataBig.curLevel >= 2 && (this.gc.levelTheme == 0 || this.gc.levelTheme == 1 || this.gc.levelTheme == 2 || this.gc.levelTheme == 3)) || (this.gc.sessionDataBig.curLevel >= 2 && this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
					{
						hasRovingGangs = true;
					}
					if (this.gc.levelTheme == 2 || this.gc.levelTheme == 4)
					{
						for (int num60 = 0; num60 < this.gc.playerAgentList.Count; num60++)
						{
							if (this.gc.playerAgentList[num60].bigQuest == "Gangbanger")
							{
								needsGangbangersB = true;
							}
							else if (this.gc.playerAgentList[num60].bigQuest == "GangbangerB")
							{
								needsGangbangers = true;
							}
						}
						if (needsGangbangers || needsGangbangersB)
						{
							hasRovingGangs = true;
						}
					}
					if (this.gc.customLevel)
					{
						hasRovingGangs = this.customLevel.levelFeatures.Contains("Gangbanger");
					}
					if (hasRovingGangs && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone" && this.gc.levelFeeling != "Riot")
					{
						Debug.Log("Loading Roving Gangs");
						int numGangs = this.gc.Choose<int>(0, 0, new int[] { 0, 0, 1, 1, 2 });
						bool placedGangbangers = false;
						bool placedGangbangersB = false;
						if (needsGangbangers && needsGangbangersB)
						{
							numGangs = 2;
						}
						else if ((needsGangbangers || needsGangbangersB) && (numGangs == 0 || numGangs == 1))
						{
							numGangs = this.gc.Choose<int>(1, 2, new int[0]);
						}
						else if (this.gc.levelTheme == 2)
						{
							numGangs = this.gc.Choose<int>(1, 1, new int[] { 1, 1, 1, 2 });
						}
						for (int k2 = 0; k2 < numGangs; k2++)
						{
							string gangType = this.gc.Choose<string>("Gangbanger", "GangbangerB", new string[0]);
							if (needsGangbangers && k2 == 0 && !placedGangbangers)
							{
								gangType = "Gangbanger";
								placedGangbangers = true;
							}
							else if (needsGangbangersB && k2 == 0 && !placedGangbangersB)
							{
								gangType = "GangbangerB";
								placedGangbangersB = true;
							}
							else if ((placedGangbangers || placedGangbangersB) && k2 == 1)
							{
								if (placedGangbangers)
								{
									gangType = "GangbangerB";
								}
								else
								{
									gangType = "Gangbanger";
								}
							}
							Agent.gangCount++;
							int numAgents6 = global::UnityEngine.Random.Range(3, 5);
							if (this.gc.levelTheme == 2)
							{
								numAgents6 = global::UnityEngine.Random.Range(2, 4);
							}
							Vector2 gangLocation = Vector2.zero;
							for (int num61 = 0; num61 < numAgents6; num61++)
							{
								Vector2 vector14 = Vector2.zero;
								int num62 = 0;
								if (num61 == 0)
								{
									do
									{
										vector14 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
										num62++;
									}
									while ((vector14 == Vector2.zero || Vector2.Distance(vector14, this.gc.playerAgent.tr.position) < 20f) && num62 < 300);
									gangLocation = vector14;
								}
								else
								{
									vector14 = this.gc.tileInfo.FindLocationNearLocation(gangLocation, null, 0.32f, 1.28f, true, true);
								}
								if (vector14 != Vector2.zero && num62 < 300)
								{
									Agent agent16 = this.gc.spawnerMain.SpawnAgent(vector14, null, gangType);
									agent16.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
									agent16.gang = Agent.gangCount;
									agent16.modLeashes = 0;
									for (int num63 = 0; num63 < this.gc.agentList.Count; num63++)
									{
										if (this.gc.agentList[num63].gang == agent16.gang)
										{
											this.gc.agentList[num63].gangMembers.Add(agent16);
											if (!agent16.gangMembers.Contains(this.gc.agentList[num63]))
											{
												agent16.gangMembers.Add(this.gc.agentList[num63]);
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
							global::UnityEngine.Random.InitState(this.randomSeedNum + k2);
						}
					}
					bool hasMafia = false;
					if (this.gc.levelTheme == 3 || (this.gc.sessionDataBig.curLevel >= 2 && this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
					{
						hasMafia = true;
					}
					if (this.gc.customLevel)
					{
						hasMafia = this.customLevel.levelFeatures.Contains("Mafia");
					}
					if (hasMafia && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone")
					{
						Debug.Log("Loading Mafia");
						int numGangs2 = global::UnityEngine.Random.Range(3, 5);
						for (int k3 = 0; k3 < numGangs2; k3++)
						{
							Agent.gangCount++;
							int numAgents7 = global::UnityEngine.Random.Range(3, 5);
							Vector2 mafiaGangLocation = Vector2.zero;
							for (int num64 = 0; num64 < numAgents7; num64++)
							{
								Vector2 vector15 = Vector2.zero;
								int num65 = 0;
								if (num64 == 0)
								{
									do
									{
										vector15 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
										num65++;
									}
									while ((vector15 == Vector2.zero || Vector2.Distance(vector15, this.gc.playerAgent.tr.position) < 20f) && num65 < 300);
									mafiaGangLocation = vector15;
								}
								else
								{
									vector15 = this.gc.tileInfo.FindLocationNearLocation(mafiaGangLocation, null, 0.32f, 1.28f, true, true);
								}
								if (vector15 != Vector2.zero && num65 < 300)
								{
									Agent agent17 = this.gc.spawnerMain.SpawnAgent(vector15, null, "Mafia");
									agent17.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
									agent17.gang = Agent.gangCount;
									agent17.modLeashes = 0;
									if (num64 == 0 && k3 == 0)
									{
										agent17.gangLeader = true;
									}
									for (int num66 = 0; num66 < this.gc.agentList.Count; num66++)
									{
										if (this.gc.agentList[num66].gang == agent17.gang)
										{
											this.gc.agentList[num66].gangMembers.Add(agent17);
											if (!agent17.gangMembers.Contains(this.gc.agentList[num66]))
											{
												agent17.gangMembers.Add(this.gc.agentList[num66]);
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
							global::UnityEngine.Random.InitState(this.randomSeedNum + k3);
						}
					}
				}
				for (int num67 = 0; num67 < this.gc.agentList.Count; num67++)
				{
					if (this.gc.agentList[num67].isPlayer > 0 && (this.gc.agentList[num67].statusEffects.hasStatusEffect("InDebt3") || (this.gc.agentList[num67].isPlayer == 1 && this.gc.challenges.Contains("AssassinsEveryLevel"))))
					{
						this.SpawnAssassins(this.gc.agentList[num67], this.gc.agentList[num67].CalculateDebt());
					}
				}
			}
			if (!this.loadedObjectAgents)
			{
				Debug.Log("Loading Object Agents");
				List<Agent> objectAgents = new List<Agent>();
				for (int i28 = 0; i28 < 50; i28++)
				{
					Agent myAgent7 = this.gc.spawnerMain.SpawnAgent(Vector3.zero, null, "ObjectAgent");
					objectAgents.Add(myAgent7);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					global::UnityEngine.Random.InitState(this.randomSeedNum + i28);
				}
				yield return null;
				for (int i29 = 0; i29 < objectAgents.Count; i29++)
				{
					objectAgents[i29].DestroyMe();
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					global::UnityEngine.Random.InitState(this.randomSeedNum + i29);
				}
				this.loadedObjectAgents = true;
			}
			if (!this.gc.multiplayerMode)
			{
				List<Agent> recycledAgents = new List<Agent>();
				int recycledAgentsWanted = 10;
				if (this.gc.levelFeeling == "WarZone")
				{
					recycledAgentsWanted = 40;
				}
				int currentRecycledAgents = this.gc.poolsScene.agentCount - this.gc.poolsScene.agentIterator;
				int recycledAgentsNeeded = recycledAgentsWanted - currentRecycledAgents;
				if (recycledAgentsNeeded > 0)
				{
					Debug.Log("Loading Recycled Agents: " + recycledAgentsNeeded);
					for (int i30 = 0; i30 < recycledAgentsNeeded; i30++)
					{
						Agent myAgent8 = this.gc.spawnerMain.SpawnAgent(Vector3.zero, null, "Hobo");
						recycledAgents.Add(myAgent8);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i30);
					}
					yield return null;
					for (int i31 = 0; i31 < recycledAgents.Count; i31++)
					{
						recycledAgents[i31].DestroyMe();
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						global::UnityEngine.Random.InitState(this.randomSeedNum + i31);
					}
				}
			}
		}
		else if (!this.memoryTest && !this.gc.streamingWorld)
		{
			this.gc.levelFeeling = this.gc.playerAgent.oma.convertIntToLevelFeeling(this.gc.playerAgent.oma.levelFeeling);
			for (int i32 = 0; i32 < this.gc.tileInfo.simpleObjects.Count; i32++)
			{
				ObjectReal myNewObject = this.gc.spawnerMain.spawnObjectReal(this.gc.tileInfo.simpleObjectPositions[i32], null, this.gc.tileInfo.simpleObjects[i32]);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i32);
			}
		}
		if (!this.loadedPoolAgents && this.gc.streamingWorld && this.gc.streamingWorldController.usePools)
		{
			Debug.Log("Loading Pool Agents");
			this.spawningAgentPool = true;
			List<Agent> poolAgents = new List<Agent>();
			for (int i33 = 0; i33 < 149; i33++)
			{
				Agent myAgent9 = this.gc.spawnerMain.SpawnAgent(Vector3.zero, null, string.Empty);
				if (!this.gc.serverPlayer)
				{
					myAgent9.tr.SetParent(this.gc.agentsNest.transform);
				}
				poolAgents.Add(myAgent9);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i33);
			}
			yield return null;
			for (int i34 = 0; i34 < poolAgents.Count; i34++)
			{
				poolAgents[i34].DestroyMe();
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i34);
			}
			this.loadedPoolAgents = true;
			this.spawningAgentPool = false;
		}
		if (this.gc.streamingWorld)
		{
			while (this.gc.streamingWorldController.settingUpPools)
			{
				yield return null;
			}
		}
		for (int num68 = 0; num68 < this.levelChunks.Count; num68++)
		{
			this.levelChunks[num68].chunkPos = this.levelChunks[num68].transform.position;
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
		if (this.gc.staticChunk != string.Empty)
		{
			TileData[,] tileArray = this.tileInfo.tileArray;
			int length = tileArray.GetLength(0);
			int length2 = tileArray.GetLength(1);
			for (int n = 0; n < length; n++)
			{
				for (int num = 0; num < length2; num++)
				{
					TileData tileData = tileArray[n, num];
					tileData.chunkID = 1;
				}
			}
		}
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int i = 0; i < objectRealList.Count; i++)
		{
			ObjectReal myObjectReal = objectRealList[i];
			if (myObjectReal.objectInvDatabase != null)
			{
				myObjectReal.objectInvDatabase.FillChest();
			}
			try
			{
				if (myObjectReal.lightReal != null)
				{
					myObjectReal.SetLightBrightness();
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
		}
		Debug.Log("SETUPMORE4_1 " + this.gc.serverPlayer);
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
				if (this.hasQuests)
				{
					this.quests.setupQuests();
				}
			}
			catch
			{
				if (this.gc.levelType == "Normal" && this.gc.staticChunk == string.Empty)
				{
					Debug.LogError("Couldn't set up quests");
				}
			}
			Debug.Log("SETUPMORE4_2");
			for (int num2 = 0; num2 < objectRealList.Count; num2++)
			{
				ObjectReal objectReal = objectRealList[num2];
				try
				{
					if (objectReal.chestType == "Treasure")
					{
						objectReal.FillChestAfterQuestAssigned();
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
			for (int j = 0; j < agentList.Count; j++)
			{
				try
				{
					Agent agent = this.gc.agentList[j];
					if (agent.isPlayer == 0 && agent.prisoner > 0 && agent.ownerID == 0 && agent.startingChunkReal != null)
					{
						if (agent.rescueForQuest != null || agent.killForQuest != null)
						{
							for (int num3 = 0; num3 < this.gc.agentList.Count; num3++)
							{
								Agent agent2 = this.gc.agentList[num3];
								if (agent2.startingChunk == agent.startingChunk && agent2.prisoner == agent.prisoner && agent2.ownerID > 0 && agent != agent2 && !removeList.Contains(agent2))
								{
									removeList.Add(agent2);
								}
							}
						}
						else if (agent.startingChunkRealDescription != "Prison" && agent.startingChunkRealDescription != "Lab" && agent.startingChunkRealDescription != "PoliceStation" && agent.startingChunkRealDescription != "Farm" && agent.startingChunkRealDescription != "Zoo" && agent.startingChunkRealDescription != "DeportationCenter" && !agent.startingChunkReal.userCreated)
						{
							bool flag = true;
							for (int num4 = 0; num4 < 5; num4++)
							{
								if (this.gc.sessionData.bigQuest[num4] == "Gorilla" && agent.agentName == "Gorilla")
								{
									flag = false;
									for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
									{
										Agent agent3 = this.gc.agentList[num5];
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
				global::UnityEngine.Random.InitState(this.randomSeedNum + j);
			}
			Debug.Log("SETUPMORE4_4");
			try
			{
				do
				{
					int num6 = 0;
					if (num6 < removeList.Count)
					{
						Agent agent4 = removeList[num6];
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
				for (int num7 = 0; num7 < this.gc.objectRealList.Count; num7++)
				{
					ObjectReal objectReal2 = this.gc.objectRealList[num7];
					if (objectReal2.graphUpdateScene != null && objectReal2.graphUpdateScene.enabled)
					{
						objectReal2.graphUpdateScene.Apply();
					}
				}
			}
			catch
			{
				Debug.LogError("Couldn't Scan A* Path");
			}
			this.totalAISpeedOffset = 0f;
			for (int k = 0; k < this.gc.agentList.Count; k++)
			{
				try
				{
					Agent agent5 = this.gc.agentList[k];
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
				global::UnityEngine.Random.InitState(this.randomSeedNum + k);
			}
			Debug.Log("SETUPMORE4_7");
			for (int l = 0; l < this.gc.agentList.Count; l++)
			{
				try
				{
					Agent agent6 = this.gc.agentList[l];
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
					Debug.LogError("Couldn't do ChooseWeapon etc. for agent " + this.gc.agentList[l]);
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + l);
			}
			Debug.Log("SETUPMORE4_8");
			for (int m = 0; m < this.gc.agentList.Count; m++)
			{
				try
				{
					Agent agent7 = this.gc.agentList[m];
					if (agent7.rescueForQuest != null)
					{
						agent7.oma.mustBeInnocent = true;
					}
					else if (agent7.killForQuest != null)
					{
						agent7.oma.mustBeGuilty = true;
						if (agent7.agentName == "Slave")
						{
							for (int num8 = 0; num8 < this.gc.agentList.Count; num8++)
							{
								if (this.gc.agentList[num8].startingChunk == agent7.startingChunk && agent7.startingChunk != 0)
								{
									this.gc.agentList[num8].oma.mustBeGuilty = true;
								}
							}
						}
					}
					else if (agent7.startingChunkReal != null && agent7.isPlayer == 0 && agent7.startingChunkReal.finalQuest != null && agent7.rescueForQuest == null && agent7.startingChunkReal.finalQuest.questType != string.Empty && ((agent7.agentName != "Slave" && agent7.startingChunkReal.finalQuest.ownerID == agent7.ownerID && agent7.startingChunkReal.finalQuest.ownerID != 0) || agent7.ownerID > 0 || (agent7.startingChunkReal.finalQuest.chosenChunkID == agent7.startingChunk && agent7.ownerID == 99)))
					{
						agent7.oma.mustBeGuilty = true;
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
				global::UnityEngine.Random.InitState(this.randomSeedNum + m);
			}
			Debug.Log("SETUPMORE4_9");
			this.gc.tileInfo.DetermineSwimInfo();
			Debug.Log("SETUPMORE4_10");
			if (this.gc.challenges.Contains("ManyWerewolf") && this.gc.levelType != "HomeBase")
			{
				List<Agent> list = new List<Agent>();
				for (int num9 = 0; num9 < this.gc.agentList.Count; num9++)
				{
					Agent agent8 = this.gc.agentList[num9];
					if (agent8.isPlayer == 0 && !agent8.dead && !agent8.objectAgent && !agent8.ghost && !agent8.inhuman && !agent8.beast && !agent8.zombified && !agent8.oma.hidden && !agent8.oma.secretWerewolf && !agent8.arsonist && agent8.agentName != "Vampire" && !agent8.QuestInvolvementFull())
					{
						list.Add(agent8);
					}
				}
				for (int num10 = 0; num10 < 3; num10++)
				{
					if (list.Count > 0)
					{
						int num11 = global::UnityEngine.Random.Range(0, list.Count);
						Agent agent9 = list[num11];
						list.Remove(agent9);
						agent9.oma.secretWerewolf = true;
					}
				}
			}
			Debug.Log("SETUPMORE4_10.5");
			for (int num12 = 0; num12 < this.gc.agentList.Count; num12++)
			{
				Agent agent10 = this.gc.agentList[num12];
				if (this.gc.percentChance(1) && this.gc.serverPlayer && agent10.isPlayer == 0 && !agent10.oma.secretWerewolf && !agent10.inhuman && !agent10.ghost && !agent10.objectAgent && !agent10.warZoneAgent && agent10.agentName != "ShapeShifter" && this.gc.levelType != "Tutorial" && !agent10.statusEffects.hasSpecialAbility("Possess") && this.gc.levelType != "HomeBase" && !agent10.wasPossessed && !agent10.beast && !this.gc.loadLevel.shapeshifterSpawned && !this.gc.oneTimeVersion && this.gc.percentChance(50))
				{
					agent10.secretShapeShifter = true;
					agent10.oma.secretShapeShifter = true;
					agent10.oma.mustBeGuilty = true;
					agent10.agentHitboxScript.GetColorFromString("Red", "Eyes");
					this.gc.loadLevel.shapeshifterSpawned = true;
				}
			}
			Debug.Log("SETUPMORE4_11");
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
				for (int num13 = 0; num13 < this.gc.objectRealList.Count; num13++)
				{
					ObjectReal objectReal3 = this.gc.objectRealList[num13];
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
			Debug.Log("SETUPMORE4_12");
		}
		List<LightReal> lightOnList = new List<LightReal>();
		for (int num14 = 0; num14 < this.gc.lightRealsList.Count; num14++)
		{
			try
			{
				LightReal lightReal = this.gc.lightRealsList[num14];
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
		for (int num15 = 0; num15 < lightOnList.Count; num15++)
		{
			try
			{
				LightReal lightReal2 = lightOnList[num15];
				lightReal2.gameObject.SetActive(true);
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
		Debug.Log("SETUPMORE4_13 " + this.gc.mainGUI.doingInitialCharacterSelect);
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
		Debug.LogError("DONE SCANNING");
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
			int num = this.gc.Choose<int>(1, 2, new int[0]);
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

	public void SpawnAssassins(Agent targetAgent, int currentDebt)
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
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		this.gc.loadComplete = true;
		this.gc.saveGame.loadingSavedGame = false;
		this.gc.saveLoad.SaveSettings();
		if (!this.gc.serverPlayer)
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
			if (this.gc.playerAgentList[k].agentHitboxScript.facialHairType == "None" || this.gc.playerAgentList[k].agentHitboxScript.facialHairType == string.Empty || this.gc.playerAgentList[k].agentHitboxScript.facialHairType == null)
			{
				this.gc.playerAgentList[k].agentHitboxScript.facialHair.SetSprite("Clear");
			}
		}
		if (this.gc.multiplayerMode)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent myAgent = this.gc.playerAgentList[i];
				if (!myAgent.agentHitboxScript.didSetup && myAgent != this.gc.playerAgent)
				{
					if (myAgent.agentName == "Custom")
					{
						myAgent.agentHitboxScript.GetColorFromString(myAgent.customCharacterData.bodyColorName, "Body");
						myAgent.agentHitboxScript.GetColorFromString(myAgent.customCharacterData.legsColorName, "Legs");
						myAgent.agentHitboxScript.GetColorFromString(myAgent.customCharacterData.eyesColorName, "Eyes");
					}
					myAgent.agentHitboxScript.StartSetup2();
					myAgent.agentHitboxScript.hasSetup = false;
					myAgent.agentHitboxScript.SetupFeatures();
				}
				if (!myAgent.localPlayer)
				{
					myAgent.agentHitboxScript.prevDir = string.Empty;
					myAgent.objectSprite.agentColorDirty = true;
					myAgent.objectSprite.SetRenderer("Off");
					myAgent.agentHitboxScript.MustRefresh();
					myAgent.agentHitboxScript.UpdateAnim();
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + i);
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
		float chunkStartTime = Time.realtimeSinceStartup;
		for (int i = 0; i < this.gc.agentList.Count; i++)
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
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			global::UnityEngine.Random.InitState(this.randomSeedNum + i);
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
			if (this.gc.levelType == "HomeBase" && (this.gc.alphasMode || this.gc.sessionDataBig.mustSelectCharacter))
			{
				while (!this.gc.mainGUI.characterSelectScript.allSlotsLoaded)
				{
					yield return null;
				}
			}
			if (!this.gc.serverPlayer && (this.gc.playerAgent.agentName == string.Empty || this.gc.playerAgent.agentName == null))
			{
				yield return new WaitForSeconds(2f);
				if (this.gc.playerAgent.agentName == string.Empty || this.gc.playerAgent.agentName == null)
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
			if (this.gc.customCampaign && !this.gc.serverPlayer && (this.gc.playerAgent.agentName == string.Empty || this.gc.playerAgent.agentName == null))
			{
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent, this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1]);
				this.gc.playerAgent.objectMult.CharacterSelected(this.gc.networkManagerB.nextCharacter[this.gc.playerAgent.playerColor - 1]);
			}
			if (!this.gc.serverPlayer && (this.gc.playerAgent.agentName == string.Empty || this.gc.playerAgent.agentName == null))
			{
				yield return new WaitForSeconds(2f);
				if (this.gc.playerAgent.agentName == string.Empty || this.gc.playerAgent.agentName == null)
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
			if (this.gc.staticChunk != string.Empty)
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
				this.gc.timer.speedRunDeath = false;
				this.gc.timer.myText.text = string.Empty;
			}
		}
		else
		{
			this.gc.timer.myTimerOn = false;
			this.gc.timer.speedRunDeath = false;
			this.gc.timer.myText.text = string.Empty;
		}
		this.gc.loadCompleteReally = true;
		yield break;
	}

	private IEnumerator RecentlyStartedLevel()
	{
		for (int i = 0; i < 10; i++)
		{
			yield return null;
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
				string agentName = agent.agentName;
				if (agentName != null)
				{
					if (!(agentName == "ResistanceLeader"))
					{
						if (!(agentName == "Gangbanger"))
						{
							if (!(agentName == "Soldier"))
							{
								if (!(agentName == "Hacker"))
								{
									if (!(agentName == "Doctor"))
									{
										if (agentName == "Thief")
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
			string objectName = objectReal.objectName;
			if (objectName != null)
			{
				if (objectName == "Elevator")
				{
					if (objectReal.extraVar == 1)
					{
						this.gc.quests.CreateQuestMarker(objectReal, null, "HomeBaseMarker", "FloorSelectMarker");
					}
				}
			}
		}
		foreach (Unlock unlock in this.gc.sessionDataBig.agentUnlocks)
		{
			Agent agent2 = null;
			if (unlock.unlocked)
			{
				string unlockName = unlock.unlockName;
				switch (unlockName)
				{
				case "Alien":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(46.08f, 52.83f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Assassin":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(45.904f, 61.597f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Athlete":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(58.88f, 46.188f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 180;
					break;
				case "Bartender":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(43.715f, 47.106f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Bouncer":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(49.11f, 52.72f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 0;
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(49.11f, 53.72f, 0f), null, "Musician");
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Businessman":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(65.465f, 61.24f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Cannibal":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(41.8f, 47.1f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Comedian":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(66.791f, 61.05f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 225;
					break;
				case "Cop":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(65.017f, 61.132f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 315;
					break;
				case "Courier":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.53f, 52.24f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Demolitionist":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.53f, 54.76f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Firefighter":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(66.791f, 60.23f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 180;
					break;
				case "GangbangerB":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(57.6796f, 49.72499f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Gorilla":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.5f, 43.5033f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Guard":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(64.96f, 60.23f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 0;
					break;
				case "Mafia":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(44.019f, 46f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "MechPilot":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.74f, 48.66f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 0;
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.74f, 49.7f, 0f), null, "MechEmpty");
					agent2.startingAngle = 0;
					agent2.interactable = false;
					break;
				case "RobotPlayer":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(42.32f, 50.61f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Scientist":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(44f, 52f, 0f), null, unlock.unlockName);
					agent2.extraVar = 12;
					agent2.SetDefaultGoal("CuriousObject");
					agent2.relationships.SetupInterests();
					agent2.startingAngle = 270;
					this.gc.quests.CreateQuestMarker(agent2, null, "HomeBaseMarker", "SetSeedMarker");
					break;
				case "ShapeShifter":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(46f, 45f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Shopkeeper":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(66.313f, 61.315f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Slavemaster":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(48.06f, 46.97f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(47.56f, 47.45f, 0f), null, "Slave");
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Vampire":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(58.88f, 47.36f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 180;
					break;
				case "Werewolf":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(60.8f, 43.5033f, 0f), null, "WerewolfB");
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Wrestler":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(62.108f, 43.5033f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
				case "Zombie":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(55.68f, 42.86f, 0f), null, unlock.unlockName);
					agent2.SetDefaultGoal("Guard");
					agent2.startingAngle = 270;
					break;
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
			}
			else
			{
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
			Agent employedAgent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(employer.tr.position, employer, 0.96f, 1.8f, true, false), employer, this.gc.sessionData.agentName[i], i);
			employedAgent.npcFromPreviousLevel = i;
			employedAgent.agentHitboxScript.StartCoroutine(employedAgent.agentHitboxScript.SetupFeaturesLate());
			employedAgent.canGoBetweenLevels = true;
			bool gotSlave = false;
			if (this.gc.sessionData.equippedArmorHead[i] != null && this.gc.sessionData.equippedArmorHead[i].invItemName == "SlaveHelmet")
			{
				employedAgent.agentInteractions.GetSlave(employedAgent, employer);
				gotSlave = true;
				employedAgent.mutinous = this.gc.sessionData.mutinous[i];
				if (employedAgent.mutinous)
				{
					employedAgent.agentInteractions.MutinousTimer(employedAgent);
				}
			}
			if (!gotSlave)
			{
				string agentName = employedAgent.agentName;
				if (agentName != null)
				{
					if (agentName == "Gorilla")
					{
						employedAgent.agentInteractions.HireAsProtection(employedAgent, employer);
						goto IL_02B6;
					}
					if (agentName == "Slave")
					{
						employedAgent.agentInteractions.GetSlave(employedAgent, employer);
						goto IL_02B6;
					}
				}
				employedAgent.agentInteractions.HireUnofficially(employedAgent, employer);
			}
		}
		IL_02B6:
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
			for (int i = 0; i < newFollowers; i++)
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
				Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(myAgent.tr.position, myAgent, 0.96f, 1.8f, true, false), myAgent, text, string.Empty, myAgent);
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
					}
					catch
					{
					}
				}
				else
				{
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
					}
				}
				if (bodyguardSpawn)
				{
					agent.oma.bodyGuarded = true;
					agent.wontFlee = true;
					agent.SpawnNewMapMarker();
				}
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
					Debug.Log(string.Concat(new object[]
					{
						"Fill Custom Level Tile: ",
						this.mapChunkArray[num2, num3].chunkName,
						" - ",
						levelEditorTileChunk.directionX,
						" - ",
						this.mapChunkArray[num2, num3].chunkDirX,
						" - ",
						levelEditorTileChunk.rotation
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
			Debug.Log("LEVEL SIZE: " + num);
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
			Debug.Log("LEVEL SIZE: " + this.levelSizeMax);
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
							MapChunk mapChunk3 = this.mapChunkArray[m, n];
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
						MapChunk mapChunk4 = this.mapChunkArray[num11, num12];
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
						MapChunk mapChunk5 = this.mapChunkArray[num14, num15];
						if (mapChunk5.chunkID == num13 && (this.gc.levelTheme != 3 || num5 != num14))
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
				MapChunk mapChunk6 = this.mapChunkArray[list3[num16], list4[num16]];
				mapChunk6.exitN = true;
				MapChunk mapChunk7 = this.mapChunkArray[list3[num16], list4[num16] - 1];
				mapChunk7.chunkID = this.levelSize + 1;
				mapChunk7.exitS = true;
				mapChunk7.special = "LevelEnd";
				this.levelSize++;
			}
			int num17 = global::UnityEngine.Random.Range(0, list.Count);
			MapChunk mapChunk8 = this.mapChunkArray[list[num17], list2[num17]];
			mapChunk8.exitS = true;
			MapChunk mapChunk9 = this.mapChunkArray[list[num17], list2[num17] + 1];
			mapChunk9.chunkID = this.levelSize + 1;
			mapChunk9.exitN = true;
			mapChunk9.special = "LevelStart";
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
			Debug.Log(string.Concat(new object[]
			{
				"Num Sectors: ", num48, " - Door 1: ", num42, " - Door 2: ", num43, " - End: ", num38, " - Branch 1: ", num44,
				" - Branch 2: ", num45, " - Branch 3: ", num49, " - Branch 4: ", num46, " - Branch 5: ", num47, " - Branch 6: ", num50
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
						this.mapChunkArray[num57, num58].functionType = string.Empty;
					}
					if (!this.placedKey2 && this.mapChunkArray[num57, num58].chunkID == num43)
					{
						this.mapChunkArray[num57, num58].functionType = string.Empty;
					}
					if (this.placedKey3 || this.mapChunkArray[num57, num58].chunkID == num38)
					{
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
		if (this.mapChunkArray[chunkX, chunkY - 1].chunkID != 0 && !this.mapChunkArray[chunkX, chunkY].exitN && this.mapChunkArray[chunkX, chunkY - 1].functionType == string.Empty)
		{
			list.Add("N");
		}
		if (this.mapChunkArray[chunkX, chunkY + 1].chunkID != 0 && !this.mapChunkArray[chunkX, chunkY].exitS && this.mapChunkArray[chunkX, chunkY + 1].functionType == string.Empty)
		{
			list.Add("S");
		}
		if (this.mapChunkArray[chunkX - 1, chunkY].chunkID != 0 && !this.mapChunkArray[chunkX, chunkY].exitW && this.mapChunkArray[chunkX - 1, chunkY].functionType == string.Empty)
		{
			list.Add("W");
		}
		if (this.mapChunkArray[chunkX + 1, chunkY].chunkID != 0 && !this.mapChunkArray[chunkX, chunkY].exitE && this.mapChunkArray[chunkX + 1, chunkY].functionType == string.Empty)
		{
			list.Add("E");
		}
		string text = string.Empty;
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
		if (newPathSize >= 3 && !foundExit)
		{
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
			}
			else
			{
				this.PlaceKeyOrTreasure2(chunkX, chunkY);
			}
		}
		else
		{
			this.PlaceKeyOrTreasure2(chunkX, chunkY);
		}
	}

	public void PlaceKeyOrTreasure2(int chunkX, int chunkY)
	{
		if (this.mapChunkArray[chunkX, chunkY].sector == 1 && !this.placedKey1)
		{
			this.mapChunkArray[chunkX, chunkY].functionType = "Key";
			this.placedKey1 = true;
		}
		else if (this.mapChunkArray[chunkX, chunkY].sector == 2 && !this.placedKey2)
		{
			this.mapChunkArray[chunkX, chunkY].functionType = "Key";
			this.placedKey2 = true;
		}
		else if (this.mapChunkArray[chunkX, chunkY].sector == 3 && !this.placedKey3)
		{
			this.mapChunkArray[chunkX, chunkY].functionType = "Key";
			this.placedKey3 = true;
		}
		else
		{
			this.mapChunkArray[chunkX, chunkY].functionType = "Treasure";
		}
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
		float chunkStartTime = Time.realtimeSinceStartup;
		int triesCount = 0;
		for (int i2 = 0; i2 < this.levelSizeAxis; i2++)
		{
			for (int j2 = 0; j2 < this.levelSizeAxis; j2++)
			{
				triesCount++;
				if (this.mapChunkArray[i2, j2].chunkID != 0)
				{
					int num = i2 * 16;
					int num2 = i2 * 16 + 16;
					int num3 = 160 - j2 * 16;
					int num4 = 160 - j2 * 16 - 16;
					for (int k = num; k < num2; k++)
					{
						for (int l = num3; l > num4; l--)
						{
							this.tilemapWalls.ClearTile(k, l - 1, 0);
							this.tileInfo.tileArray[k, l - 1].chunkID = this.mapChunkArray[i2, j2].chunkID;
							int num5 = 0;
							if (this.gc.levelShape == 0 && this.gc.levelType != "HomeBase")
							{
								if (this.gc.levelTheme == 0)
								{
									num5 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 1)
								{
									num5 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 2)
								{
									num5 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 3)
								{
									num5 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 4)
								{
									num5 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 5)
								{
									num5 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
								}
							}
							else
							{
								num5 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
							}
							this.tilemapFloors2.SetTile(k, l - 1, 0, num5);
						}
					}
				}
				else if (!this.gc.holeLevel)
				{
					this.mapChunkArray[i2, j2].filled = true;
					int num6 = i2 * 16;
					int num7 = i2 * 16 + 16;
					int num8 = 160 - j2 * 16;
					int num9 = 160 - j2 * 16 - 16;
					for (int m = num6; m < num7; m++)
					{
						for (int n = num8; n > num9; n--)
						{
							if (m != 0 && n != 160 && m != (this.levelSizeAxis - 1) * 16 + 16 - 1 && n != 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
							{
								int num10 = 0;
								int num11 = 0;
								switch (this.gc.levelTheme)
								{
								case 0:
									num10 = 72;
									num11 = 140;
									break;
								case 1:
									num10 = 244;
									num11 = 1015;
									break;
								case 2:
									num10 = 220;
									num11 = 1085;
									break;
								case 3:
									num10 = 228;
									num11 = 1155;
									break;
								case 4:
									num10 = 236;
									num11 = 1225;
									break;
								case 5:
									num10 = 300;
									num11 = 1673;
									break;
								}
								this.tilemapWalls.SetTile(m, n - 1, 0, 0);
								TileData tileData = this.tileInfo.tileArray[m, n - 1];
								tileData.wallMaterialOffset = num10;
								tileData.wallMaterialOffsetTop = num11;
								tileData.wallFrontVariation = true;
								tileData.wallMaterial = wallMaterialType.Border;
								int num12 = 0;
								if (this.gc.levelShape == 0 && this.gc.levelType != "HomeBase")
								{
									if (this.gc.levelTheme == 0)
									{
										num12 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 1)
									{
										num12 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 2)
									{
										num12 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 3)
									{
										num12 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 4)
									{
										num12 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 5)
									{
										num12 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
									}
								}
								else
								{
									num12 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
								}
								this.tilemapFloors2.SetTile(m, n - 1, 0, num12);
								tileData.chunkID = this.mapChunkArray[i2, j2].chunkID;
							}
						}
					}
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + triesCount);
			}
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
		float chunkStartTime = Time.realtimeSinceStartup;
		int triesCount = 0;
		for (int i2 = 0; i2 < this.levelSizeAxis; i2++)
		{
			for (int j2 = 0; j2 < this.levelSizeAxis; j2++)
			{
				triesCount++;
				int kMin = i2 * 16;
				int kMax = i2 * 16 + 16;
				int lMin = 160 - j2 * 16;
				int lMax = 160 - j2 * 16 - 16;
				for (int k = kMin; k < kMax; k++)
				{
					for (int l = lMin; l > lMax; l--)
					{
						this.tileInfo.tileArray[k, l - 1].chunkID = this.mapChunkArray[i2, j2].chunkID;
						int num = 0;
						if (this.gc.levelShape == 0 && this.gc.levelType != "HomeBase")
						{
							if (this.gc.levelTheme == 0)
							{
								num = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 1)
							{
								num = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 2)
							{
								num = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 3)
							{
								num = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 4)
							{
								num = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
							}
							else if (this.gc.levelTheme == 5)
							{
								num = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMayor", "RandomFloorsWalls"));
							}
						}
						else
						{
							num = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
						}
						this.tilemapFloors2.SetTile(k, l - 1, 0, num);
					}
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(this.randomSeedNum + triesCount);
			}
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
		float chunkStartTime = Time.realtimeSinceStartup;
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		while (!this.allChunksFilled)
		{
			triesCount++;
			if (triesCount <= 50 || this.gc.sessionDataBig.useOnlyChunkPackChunks)
			{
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
				int num = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				int num2 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				if (!this.mapChunkArray[num, num2].filled)
				{
					MapChunk mapChunk2 = this.mapChunkArray[num, num2];
					MapChunk mapChunk3 = null;
					MapChunk mapChunk4 = null;
					MapChunk mapChunk5 = null;
					if (mapChunk2.chunkID != 0 && !mapChunk2.filled && (!this.gc.customLevel || this.gc.customRandomLevel || mapChunk2.chunkMainTile))
					{
						mapChunk2.filled = true;
						int num3 = 0;
						string text = "Normal";
						string text2 = "Normal";
						int num4 = 0;
						int num5 = 1;
						bool exitN = mapChunk2.exitN;
						bool exitS = mapChunk2.exitS;
						bool exitE = mapChunk2.exitE;
						bool exitW = mapChunk2.exitW;
						int num6 = 0;
						int num7 = 0;
						int num8 = 0;
						int num9 = 0;
						int num10 = 0;
						int num11 = 0;
						int num12 = 0;
						int num13 = 0;
						if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
						{
							if (mapChunk2.chunkShape == 5 || mapChunk2.chunkShape == 6)
							{
								num12 = 1;
								if (mapChunk2.chunkShape == 5)
								{
									if (mapChunk2.chunkRotate == 0)
									{
										num13 = 1;
									}
									else if (mapChunk2.chunkRotate == 1)
									{
										num13 = 2;
									}
								}
								else if (mapChunk2.chunkShape == 6)
								{
									num13 = 4;
								}
							}
						}
						else if (mapChunk2.special == string.Empty && mapChunk2.functionType == string.Empty)
						{
							if ((hugeChunks == 0 || (this.gc.levelTheme == 3 && hugeChunks < 2) || (this.gc.levelTheme == 4 && hugeChunks < 4) || (this.gc.levelTheme == 5 && hugeChunks < 2)) && hugeTries < 50)
							{
								num12 = 1;
								num13 = 4;
								hugeTries++;
							}
							else if ((longChunks == 0 || (this.gc.levelTheme == 3 && longChunks < 2) || (this.gc.levelTheme == 4 && longChunks < 4) || (this.gc.levelTheme == 5 && longChunks < 2)) && longTries < 50)
							{
								num12 = 1;
								num13 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								longTries++;
							}
							else if (longChunks >= 3 && hugeChunks >= 2)
							{
								num12 = 0;
							}
							else
							{
								num12 = this.gc.Choose<int>(0, 0, new int[] { 0, 1 });
								if (longChunks < 3 && hugeChunks < 2)
								{
									num13 = this.gc.Choose<int>(0, 1, new int[] { 2, 3, 4 });
								}
								else if (longChunks < 3 && hugeChunks >= 2)
								{
									num13 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								}
								else if (longChunks >= 3 && hugeChunks < 2)
								{
									num13 = 4;
								}
							}
						}
						float num14 = 0f;
						float num15 = 0f;
						bool flag = false;
						if (num12 == 1 && ((num > 0 && num2 > 0 && num < this.levelSizeAxis - 1 && num2 < this.levelSizeAxis - 1 && mapChunk2.special == string.Empty) || mapChunk2.customLevelChunk || mapChunk2.randomTile))
						{
							if (num13 == 0)
							{
								mapChunk3 = this.mapChunkArray[num, num2 + 1];
								if ((mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									num6 = num;
									num7 = num2 + 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num3 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = 0;
									}
									num5 = 1;
									num14 = 0f;
									num15 = -this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedS = true;
									mapChunk3.blockedN = true;
									longChunks++;
									flag = true;
								}
							}
							else if (num13 == 1)
							{
								mapChunk3 = this.mapChunkArray[num, num2 - 1];
								if ((mapChunk2.exitN && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									num6 = num;
									num7 = num2 - 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num3 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = 0;
									}
									num5 = 1;
									num14 = 0f;
									num15 = this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedN = true;
									mapChunk3.blockedS = true;
									longChunks++;
									flag = true;
								}
							}
							else if (num13 == 2)
							{
								mapChunk3 = this.mapChunkArray[num + 1, num2];
								if ((mapChunk2.exitE && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									num6 = num + 1;
									num7 = num2;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num3 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = 1;
									}
									num5 = 1;
									num14 = this.halfChunkSize;
									num15 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedE = true;
									mapChunk3.blockedW = true;
									longChunks++;
									flag = true;
								}
							}
							else if (num13 == 3)
							{
								mapChunk3 = this.mapChunkArray[num - 1, num2];
								if ((mapChunk2.exitW && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									num6 = num - 1;
									num7 = num2;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num3 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = 1;
									}
									num5 = 1;
									num14 = -this.halfChunkSize;
									num15 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedW = true;
									mapChunk3.blockedE = true;
									longChunks++;
									flag = true;
								}
							}
							else if (num13 == 4)
							{
								if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									mapChunk3 = this.mapChunkArray[num + 1, num2];
									mapChunk4 = this.mapChunkArray[num, num2 - 1];
									mapChunk5 = this.mapChunkArray[num + 1, num2 - 1];
								}
								else
								{
									mapChunk3 = this.mapChunkArray[num + 1, num2];
									mapChunk4 = this.mapChunkArray[num, num2 + 1];
									mapChunk5 = this.mapChunkArray[num + 1, num2 + 1];
								}
								if ((mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector && !mapChunk4.filled && mapChunk4.special == string.Empty && mapChunk4.functionType == string.Empty && mapChunk2.sector == mapChunk4.sector && !mapChunk5.filled && mapChunk5.special == string.Empty && mapChunk5.functionType == string.Empty && mapChunk2.sector == mapChunk5.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
									{
										num6 = num + 1;
										num7 = num2;
										num8 = num;
										num9 = num2 - 1;
										num10 = num + 1;
										num11 = num2 - 1;
									}
									else
									{
										num6 = num + 1;
										num7 = num2;
										num8 = num;
										num9 = num2 + 1;
										num10 = num + 1;
										num11 = num2 + 1;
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
									num3 = 6;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									num5 = 1;
									num14 = this.halfChunkSize;
									if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
									{
										num15 = this.halfChunkSize;
									}
									else
									{
										num15 = -this.halfChunkSize;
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
									hugeChunks++;
									flag = true;
								}
							}
							if (num5 == 0)
							{
								num12 = 0;
							}
							else if (this.gc.levelShape == 0)
							{
								mapChunk2.exitN = true;
								mapChunk2.exitS = true;
								mapChunk2.exitE = true;
								mapChunk2.exitW = true;
							}
						}
						if (!flag && num12 != 0)
						{
							mapChunk2.filled = false;
						}
						else
						{
							if (num12 == 0)
							{
								if (mapChunk2.customLevelChunk)
								{
									num3 = 0;
									text = mapChunk2.chunkDirX;
									text2 = mapChunk2.chunkDirY;
									num4 = mapChunk2.chunkRotate;
								}
								else if (exitN && exitS && exitE && exitW)
								{
									num3 = 0;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num4 = this.gc.Choose<int>(0, 1, new int[0]);
								}
								else if (!exitN && exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 1;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									if (num3 == 0)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 1;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									if (num3 == 0)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 1;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									num4 = 1;
									if (num3 == 0)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 1;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num4 = 1;
									if (num3 == 0)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (!exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 2;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = 0;
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num4 = 1;
									if (num3 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 2;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 2 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									if (num3 == 0)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (!exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 3;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Normal";
									if (num3 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num3 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (!exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 3;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Normal";
									if (num3 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num3 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 3;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Reverse";
									if (num3 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num3 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 3;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Reverse";
									if (num3 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num3 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (!exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 4;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									if (num3 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num3 == 2)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num3 == 3)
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
										num3 = 4;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									if (num3 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num3 == 2)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num3 == 3)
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
										num3 = 4;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num4 = 1;
									if (num3 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num3 == 2)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num3 == 3)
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
										num3 = 4;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									num4 = 1;
									if (num3 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num3 == 2)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num3 == 3)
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
									num3 = 21;
								}
								else
								{
									num3 = 10;
								}
								mapChunk2.exitN = true;
								mapChunk2.exitS = false;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
								text2 = "Reverse";
								num4 = 0;
							}
							else if (mapChunk2.special == "LevelEnd")
							{
								num3 = 11;
								mapChunk2.exitN = false;
								mapChunk2.exitS = true;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "Canal")
							{
								num3 = 12;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalBridge")
							{
								num3 = 13;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalEndE")
							{
								num3 = 14;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalEndW")
							{
								num3 = 15;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalCross")
							{
								num3 = 16;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalNS")
							{
								num3 = 17;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalEndN")
							{
								num3 = 18;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalEndS")
							{
								num3 = 19;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalBridgeNS")
							{
								num3 = 20;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							if (this.gc.levelTheme == 2)
							{
								if (num3 >= 1 && num3 <= 4)
								{
									num3 = 0;
								}
							}
							else if (this.gc.levelTheme == 3)
							{
								if (num2 < 9)
								{
									if (this.mapChunkArray[num, num2 + 1].special.Contains("Canal") && this.mapChunkArray[num, num2].special == string.Empty)
									{
										num3 = 0;
									}
								}
								else if (num2 > 0 && this.mapChunkArray[num, num2 - 1].special.Contains("Canal") && this.mapChunkArray[num, num2].special == string.Empty)
								{
									num3 = 0;
								}
								if (num < 9)
								{
									if (this.mapChunkArray[num + 1, num2].special.Contains("Canal") && this.mapChunkArray[num, num2].special == string.Empty)
									{
										num3 = 0;
									}
								}
								else if (num > 0 && this.mapChunkArray[num - 1, num2].special.Contains("Canal") && this.mapChunkArray[num, num2].special == string.Empty)
								{
									num3 = 0;
								}
							}
							else if (this.gc.levelTheme == 4)
							{
								if (num3 >= 1 && num3 <= 4)
								{
									num3 = 0;
								}
							}
							else if (this.gc.levelTheme == 5 && num3 >= 1 && num3 <= 4)
							{
								num3 = 0;
							}
							GameObject gameObject = null;
							ChunkData chunkData = null;
							if (this.gc.basicSpawns)
							{
								chunkData = this.chunkListBasic[0];
							}
							bool flag2 = false;
							bool flag3 = false;
							Vector3 vector = new Vector2(this.chunkSize * (float)num - this.halfTileSize + this.halfChunkSize + num14, -this.chunkSize * (float)num2 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize + num15);
							int num16 = 0;
							bool flag4 = false;
							bool flag5 = false;
							bool flag6 = false;
							bool flag7 = false;
							bool flag8 = false;
							while (!flag2)
							{
								List<ChunkData> list = this.chunkListBasic;
								if (num16 > 50 && this.gc.sessionDataBig.useOnlyChunkPackChunks)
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
									int num17 = global::UnityEngine.Random.Range(0, list.Count);
									ChunkData chunkData4 = list[num17];
									bool flag10 = false;
									if (this.gc.levelTheme == 4)
									{
										if (!this.placedDeportationCenter && !flag4 && !flag10)
										{
											flag4 = true;
											List<ChunkData> list2 = new List<ChunkData>();
											for (int k = 0; k < list.Count; k++)
											{
												if (list[k].description == "DeportationCenter" && num3 == list[k].shape)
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
												if (list[l].description == "ConfiscationCenter" && num3 == list[l].shape)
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
												if (list[m].description == "PodiumPark" && num3 == list[m].shape)
												{
													list4.Add(list[m]);
													text = "Normal";
													text2 = "Normal";
													if (num3 == 0 || num3 == 6)
													{
														num4 = 0;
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
												if (list[n].description == "MayorOffice" && num3 == list[n].shape)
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
											for (int num18 = 0; num18 < list.Count; num18++)
											{
												if (list[num18].description == "MayorHouse" && num3 == list[num18].shape)
												{
													list6.Add(list[num18]);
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
									else if (num16 < 500 && chunkData4.shape == num3 && this.CanUseChunk(null, chunkData4, true, num17, num3, vector) && chunkData4.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									else if (num16 >= 500 && chunkData4.shape == num3 && this.CanUseChunk(null, chunkData4, false, num17, num3, vector) && chunkData4.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									if (flag2)
									{
										chunkData = chunkData4;
										if (!this.gc.sessionData.usedChunks.Contains(num17))
										{
											this.gc.sessionData.usedChunks.Add(num17);
										}
										this.usedChunksThisLevelBasic.Add(chunkData);
									}
									num16++;
								}
								else
								{
									int num19 = global::UnityEngine.Random.Range(0, this.chunkList.Count);
									GameObject gameObject2 = this.chunkList[num19];
									if (this.gc.levelTheme == 4)
									{
										if (num3 == 0 && !this.placedDeportationCenter)
										{
											for (int num20 = 0; num20 < this.chunkList.Count; num20++)
											{
												if (this.chunkList[num20].GetComponent<Chunk>().description == "DeportationCenter")
												{
													gameObject2 = this.chunkList[num20];
												}
											}
										}
										else if (num3 == 0 && !this.placedConfiscationCenter)
										{
											for (int num21 = 0; num21 < this.chunkList.Count; num21++)
											{
												if (this.chunkList[num21].GetComponent<Chunk>().description == "ConfiscationCenter")
												{
													gameObject2 = this.chunkList[num21];
												}
											}
										}
									}
									else if (this.gc.levelTheme == 5)
									{
										if (num3 == 0 && !this.placedPodiumPark && this.LevelContainsMayor())
										{
											for (int num22 = 0; num22 < this.chunkList.Count; num22++)
											{
												if (this.chunkList[num22].GetComponent<Chunk>().description == "PodiumPark")
												{
													gameObject2 = this.chunkList[num22];
													text = "Normal";
													text2 = "Normal";
													num4 = 0;
												}
											}
										}
										else if (num3 == 6 && !this.placedMayorOffice && this.LevelContainsMayor())
										{
											for (int num23 = 0; num23 < this.chunkList.Count; num23++)
											{
												if (this.chunkList[num23].GetComponent<Chunk>().description == "MayorOffice")
												{
													gameObject2 = this.chunkList[num23];
												}
											}
										}
										else if (num3 == 6 && !this.placedMayorHouse && this.LevelContainsMayor())
										{
											for (int num24 = 0; num24 < this.chunkList.Count; num24++)
											{
												if (this.chunkList[num24].GetComponent<Chunk>().description == "MayorHouse")
												{
													gameObject2 = this.chunkList[num24];
												}
											}
										}
									}
									Chunk component = gameObject2.GetComponent<Chunk>();
									if (gameObject2 == null)
									{
										flag2 = false;
									}
									else if (num16 < 500 && component.shape == num3 && this.CanUseChunk(gameObject2.gameObject, null, true, num19, num3, vector) && component.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									else if (num16 >= 500 && component.shape == num3 && this.CanUseChunk(gameObject2.gameObject, null, false, num19, num3, vector) && component.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									if (flag2)
									{
										gameObject = gameObject2;
										if (!this.gc.sessionData.usedChunks.Contains(num19))
										{
											this.gc.sessionData.usedChunks.Add(num19);
										}
										this.usedChunksThisLevel.Add(gameObject);
									}
									num16++;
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
									for (int num25 = 0; num25 < component2.spawnerList.Count; num25++)
									{
										SpawnerBasic spawnerBasic = new SpawnerBasic();
										this.gc.readChunks.CopySpawnerData(component2.spawnerList[num25], spawnerBasic);
										spawnerBasic.spawnerID = this.gc.spawnerCount++;
										this.gc.spawnerBasicList.Add(spawnerBasic);
										this.gc.loadLevel.spawnersBasic.Add(spawnerBasic);
										spawnerBasic.startingChunk = mapChunk2.chunkID;
										spawnerBasic.startingChunkReal = chunk;
									}
								}
								else
								{
									chunk = gameObject.GetComponent<Chunk>();
									gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, base.transform.position, base.transform.rotation);
								}
								Vector3 position = gameObject3.transform.position;
								Vector2 vector2 = new Vector2(position.x + this.chunkSize * (float)num - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num2 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
								Vector2 vector3 = new Vector2(position.x + this.chunkSize * (float)num6 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num7 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
								Vector2 vector4 = new Vector2(position.x + this.chunkSize * (float)num8 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num9 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
								Vector2 vector5 = new Vector2(position.x + this.chunkSize * (float)num10 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num11 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
								gameObject3.transform.position = vector;
								gameObject3.name = string.Concat(new object[]
								{
									gameObject3.name, ".", num, ".", num2, " (", mapChunk2.chunkID, ") ", mapChunk2.special, " | ",
									chunk.functionType, " | ", chunk.description
								});
								gameObject3.transform.SetParent(this.gc.chunksNest.transform);
								gameObject3.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
								IEnumerator enumerator3 = gameObject3.transform.GetEnumerator();
								try
								{
									while (enumerator3.MoveNext())
									{
										object obj = enumerator3.Current;
										Transform transform = (Transform)obj;
										if (transform.GetComponent<Scenario>())
										{
											transform.gameObject.SetActive(true);
										}
									}
								}
								finally
								{
									IDisposable disposable;
									if ((disposable = enumerator3 as IDisposable) != null)
									{
										disposable.Dispose();
									}
								}
								Chunk component3 = gameObject3.GetComponent<Chunk>();
								Transform transform2 = gameObject3.transform;
								Vector3 position2 = transform2.position;
								this.levelChunks.Add(component3);
								component3.chunkID = mapChunk2.chunkID;
								component3.sector = mapChunk2.sector;
								component3.chunkX = num;
								component3.chunkY = num2;
								component3.chunkPos = gameObject3.transform.position;
								if (this.gc.customLevel)
								{
									component3.specificQuest = mapChunk2.specificQuest;
								}
								if (num12 == 0)
								{
									component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, position2, Quaternion.identity, transform2);
									component3.chunkSize = "Normal";
								}
								else if (num13 < 4)
								{
									component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, gameObject3.transform.position, Quaternion.identity, transform2);
									component3.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x, position2.y + this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x, position2.y - this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkSize = "Long";
								}
								else if (num13 == 4)
								{
									component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x + this.halfChunkSize, position2.y + this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x + this.halfChunkSize, position2.y - this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x - this.halfChunkSize, position2.y + this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkLeash4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x - this.halfChunkSize, position2.y - this.halfChunkSize), Quaternion.identity, transform2);
									component3.chunkSize = "Huge";
								}
								if (num4 == 1)
								{
									gameObject3.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
									component3.chunkRotate = num4;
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
									bool flag11 = num12 != 0 || this.gc.percentChance(30);
									if (flag11)
									{
										if (!mapChunk2.exitN)
										{
											GameObject gameObject4 = this.CreateSingleWall("WallHorizontal", gameObject3, vector2);
											gameObject4.transform.position = new Vector2(gameObject4.transform.position.x, gameObject4.transform.position.y + 4.8f);
										}
										else if (!mapChunk2.blockedN && !this.mapChunkArray[num, num2 - 1].doorS)
										{
											GameObject gameObject5 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector2);
											gameObject5.transform.position = new Vector2(gameObject5.transform.position.x, gameObject5.transform.position.y + 4.8f);
											this.mapChunkArray[num, num2].doorN = true;
										}
										if (num12 != 0)
										{
											if (!mapChunk3.exitN)
											{
												GameObject gameObject6 = this.CreateSingleWall("WallHorizontal", gameObject3, vector3);
												gameObject6.transform.position = new Vector2(gameObject6.transform.position.x, gameObject6.transform.position.y + 4.8f);
											}
											else if (!mapChunk3.blockedN && !this.mapChunkArray[num6, num7 - 1].doorS)
											{
												GameObject gameObject7 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector3);
												gameObject7.transform.position = new Vector2(gameObject7.transform.position.x, gameObject7.transform.position.y + 4.8f);
												this.mapChunkArray[num6, num7].doorN = true;
											}
											if (num13 == 4)
											{
												if (!mapChunk4.exitN)
												{
													GameObject gameObject8 = this.CreateSingleWall("WallHorizontal", gameObject3, vector4);
													gameObject8.transform.position = new Vector2(gameObject8.transform.position.x, gameObject8.transform.position.y + 4.8f);
												}
												else if (!mapChunk4.blockedN && !this.mapChunkArray[num8, num9 - 1].doorS)
												{
													GameObject gameObject9 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector4);
													gameObject9.transform.position = new Vector2(gameObject9.transform.position.x, gameObject9.transform.position.y + 4.8f);
													this.mapChunkArray[num8, num9].doorN = true;
												}
												if (!mapChunk5.exitN)
												{
													GameObject gameObject10 = this.CreateSingleWall("WallHorizontal", gameObject3, vector5);
													gameObject10.transform.position = new Vector2(gameObject10.transform.position.x, gameObject10.transform.position.y + 4.8f);
												}
												else if (!mapChunk5.blockedN && !this.mapChunkArray[num10, num11 - 1].doorS)
												{
													GameObject gameObject11 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector5);
													gameObject11.transform.position = new Vector2(gameObject11.transform.position.x, gameObject11.transform.position.y + 4.8f);
													this.mapChunkArray[num10, num11].doorN = true;
												}
											}
										}
									}
									flag11 = num12 != 0 || this.gc.percentChance(30);
									if (flag11)
									{
										if (!mapChunk2.exitS)
										{
											GameObject gameObject12 = this.CreateSingleWall("WallHorizontal", gameObject3, vector2);
											gameObject12.transform.position = new Vector2(gameObject12.transform.position.x, gameObject12.transform.position.y - 4.8f);
										}
										else if (!mapChunk2.blockedS && !this.mapChunkArray[num, num2 + 1].doorN)
										{
											GameObject gameObject13 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector2);
											gameObject13.transform.position = new Vector2(gameObject13.transform.position.x, gameObject13.transform.position.y - 4.8f);
											this.mapChunkArray[num, num2].doorS = true;
										}
										if (num12 != 0)
										{
											if (!mapChunk3.exitS)
											{
												GameObject gameObject14 = this.CreateSingleWall("WallHorizontal", gameObject3, vector3);
												gameObject14.transform.position = new Vector2(gameObject14.transform.position.x, gameObject14.transform.position.y - 4.8f);
											}
											else if (!mapChunk3.blockedS && !this.mapChunkArray[num6, num7 + 1].doorN)
											{
												GameObject gameObject15 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector3);
												gameObject15.transform.position = new Vector2(gameObject15.transform.position.x, gameObject15.transform.position.y - 4.8f);
												this.mapChunkArray[num6, num7].doorS = true;
											}
											if (num13 == 4)
											{
												if (!mapChunk4.exitS)
												{
													GameObject gameObject16 = this.CreateSingleWall("WallHorizontal", gameObject3, vector4);
													gameObject16.transform.position = new Vector2(gameObject16.transform.position.x, gameObject16.transform.position.y - 4.8f);
												}
												else if (!mapChunk4.blockedS && !this.mapChunkArray[num8, num9 + 1].doorN)
												{
													GameObject gameObject17 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector4);
													gameObject17.transform.position = new Vector2(gameObject17.transform.position.x, gameObject17.transform.position.y - 4.8f);
													this.mapChunkArray[num8, num9].doorS = true;
												}
												if (!mapChunk5.exitS)
												{
													GameObject gameObject18 = this.CreateSingleWall("WallHorizontal", gameObject3, vector5);
													gameObject18.transform.position = new Vector2(gameObject18.transform.position.x, gameObject18.transform.position.y - 4.8f);
												}
												else if (!mapChunk5.blockedS && !this.mapChunkArray[num10, num11 + 1].doorN)
												{
													GameObject gameObject19 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector5);
													gameObject19.transform.position = new Vector2(gameObject19.transform.position.x, gameObject19.transform.position.y - 4.8f);
													this.mapChunkArray[num10, num11].doorS = true;
												}
											}
										}
									}
									flag11 = num12 != 0 || this.gc.percentChance(30);
									if (flag11)
									{
										if (!mapChunk2.exitE)
										{
											GameObject gameObject20 = this.CreateSingleWall("WallVertical", gameObject3, vector2);
											gameObject20.transform.position = new Vector2(gameObject20.transform.position.x + 4.8f, gameObject20.transform.position.y);
										}
										else if (!mapChunk2.blockedE && !this.mapChunkArray[num + 1, num2].doorW)
										{
											GameObject gameObject21 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector2);
											gameObject21.transform.position = new Vector2(gameObject21.transform.position.x + 4.8f, gameObject21.transform.position.y);
											this.mapChunkArray[num, num2].doorE = true;
										}
										if (num12 != 0)
										{
											if (!mapChunk3.exitE)
											{
												GameObject gameObject22 = this.CreateSingleWall("WallVertical", gameObject3, vector3);
												gameObject22.transform.position = new Vector2(gameObject22.transform.position.x + 4.8f, gameObject22.transform.position.y);
											}
											else if (!mapChunk3.blockedE && !this.mapChunkArray[num6 + 1, num7].doorW)
											{
												GameObject gameObject23 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector3);
												gameObject23.transform.position = new Vector2(gameObject23.transform.position.x + 4.8f, gameObject23.transform.position.y);
												this.mapChunkArray[num6, num7].doorE = true;
											}
											if (num13 == 4)
											{
												if (!mapChunk4.exitE)
												{
													GameObject gameObject24 = this.CreateSingleWall("WallVertical", gameObject3, vector4);
													gameObject24.transform.position = new Vector2(gameObject24.transform.position.x + 4.8f, gameObject24.transform.position.y);
												}
												else if (!mapChunk4.blockedE && !this.mapChunkArray[num8 + 1, num9].doorW)
												{
													GameObject gameObject25 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector4);
													gameObject25.transform.position = new Vector2(gameObject25.transform.position.x + 4.8f, gameObject25.transform.position.y);
													this.mapChunkArray[num8, num9].doorE = true;
												}
												if (!mapChunk5.exitE)
												{
													GameObject gameObject26 = this.CreateSingleWall("WallVertical", gameObject3, vector5);
													gameObject26.transform.position = new Vector2(gameObject26.transform.position.x + 4.8f, gameObject26.transform.position.y);
												}
												else if (!mapChunk5.blockedE && !this.mapChunkArray[num10 + 1, num11].doorW)
												{
													GameObject gameObject27 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector5);
													gameObject27.transform.position = new Vector2(gameObject27.transform.position.x + 4.8f, gameObject27.transform.position.y);
													this.mapChunkArray[num10, num11].doorE = true;
												}
											}
										}
									}
									flag11 = num12 != 0 || this.gc.percentChance(30);
									if (flag11)
									{
										if (!mapChunk2.exitW)
										{
											GameObject gameObject28 = this.CreateSingleWall("WallVertical", gameObject3, vector2);
											gameObject28.transform.position = new Vector2(gameObject28.transform.position.x - 4.8f, gameObject28.transform.position.y);
										}
										else if (!mapChunk2.blockedW && !this.mapChunkArray[num - 1, num2].doorE)
										{
											GameObject gameObject29 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector2);
											gameObject29.transform.position = new Vector2(gameObject29.transform.position.x - 4.8f, gameObject29.transform.position.y);
											this.mapChunkArray[num, num2].doorW = true;
										}
										if (num12 != 0)
										{
											if (!mapChunk3.exitW)
											{
												GameObject gameObject30 = this.CreateSingleWall("WallVertical", gameObject3, vector3);
												gameObject30.transform.position = new Vector2(gameObject30.transform.position.x - 4.8f, gameObject30.transform.position.y);
											}
											else if (!mapChunk3.blockedW && !this.mapChunkArray[num6 - 1, num7].doorE)
											{
												GameObject gameObject31 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector3);
												gameObject31.transform.position = new Vector2(gameObject31.transform.position.x - 4.8f, gameObject31.transform.position.y);
												this.mapChunkArray[num6, num7].doorW = true;
											}
											if (num13 == 4)
											{
												if (!mapChunk4.exitW)
												{
													GameObject gameObject32 = this.CreateSingleWall("WallVertical", gameObject3, vector4);
													gameObject32.transform.position = new Vector2(gameObject32.transform.position.x - 4.8f, gameObject32.transform.position.y);
												}
												else if (!mapChunk4.blockedW && !this.mapChunkArray[num8 - 1, num9].doorE)
												{
													GameObject gameObject33 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector4);
													gameObject33.transform.position = new Vector2(gameObject33.transform.position.x - 4.8f, gameObject33.transform.position.y);
													this.mapChunkArray[num8, num9].doorW = true;
												}
												if (!mapChunk5.exitW)
												{
													GameObject gameObject34 = this.CreateSingleWall("WallVertical", gameObject3, vector5);
													gameObject34.transform.position = new Vector2(gameObject34.transform.position.x - 4.8f, gameObject34.transform.position.y);
												}
												else if (!mapChunk5.blockedW && !this.mapChunkArray[num10 - 1, num11].doorE)
												{
													GameObject gameObject35 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector5);
													gameObject35.transform.position = new Vector2(gameObject35.transform.position.x - 4.8f, gameObject35.transform.position.y);
													this.mapChunkArray[num10, num11].doorW = true;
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
									int num26 = 0;
									if (this.gc.debugMode && this.gc.sessionDataBig.curLevelEndless <= 3 && this.gc.levelTheme > 0)
									{
										num26 = this.gc.levelTheme * 3;
									}
									int num28;
									if (this.gc.serverPlayer)
									{
										int num27 = this.gc.sessionDataBig.curLevelEndless;
										if (this.gc.customLevel && this.customLevel.levelDifficulty != 0)
										{
											num27 = this.customLevel.levelDifficulty;
										}
										num28 = num27 + num26 + this.FindExtraPlayers();
										if (num28 > 10)
										{
											num28 = 10;
										}
										this.clientDifficulty = num28;
									}
									else
									{
										num28 = this.clientDifficulty;
									}
									string text3 = this.gc.rnd.RandomSelect(string.Concat(new object[]
									{
										"ScenarioDifficultyLevel",
										num28,
										"Quest_",
										questsAdded + 1
									}), "Scenarios");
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
									IEnumerator enumerator4 = gameObject3.transform.GetEnumerator();
									try
									{
										while (enumerator4.MoveNext())
										{
											object obj2 = enumerator4.Current;
											Transform transform3 = (Transform)obj2;
											if (transform3.name == text3 && transform3.childCount > 0)
											{
												flag12 = true;
											}
										}
									}
									finally
									{
										IDisposable disposable2;
										if ((disposable2 = enumerator4 as IDisposable) != null)
										{
											disposable2.Dispose();
										}
									}
									if (flag12)
									{
										if (component3.shape == 6 && this.gc.percentChance(80) && !component3.quested)
										{
											component3.giveQuest = questsAdded + 1;
											questsAdded++;
										}
										else if (component3.shape == 5 && this.gc.percentChance(80) && !component3.quested)
										{
											component3.giveQuest = questsAdded + 1;
											questsAdded++;
										}
										else if (component3.shape < 5 && !component3.quested)
										{
											component3.giveQuest = questsAdded + 1;
											questsAdded++;
										}
									}
								}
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
			global::UnityEngine.Random.InitState(this.randomSeedNum + triesCount);
		}
		if (this.gc.holeLevel)
		{
			GameObject holeChunk = this.gc.chunkLoad.holeChunk;
			for (int num29 = 0; num29 < this.levelSizeAxis; num29++)
			{
				for (int num30 = 0; num30 < this.levelSizeAxis; num30++)
				{
					if (this.mapChunkArray[num29, num30].chunkID == 0)
					{
						GameObject gameObject36 = global::UnityEngine.Object.Instantiate<GameObject>(holeChunk, base.transform.position, base.transform.rotation);
						gameObject36.transform.position = new Vector2(gameObject36.transform.position.x + this.chunkSize * (float)num29 - this.halfTileSize + this.halfChunkSize, gameObject36.transform.position.y - this.chunkSize * (float)num30 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
						gameObject36.name = "HoleChunk";
						gameObject36.transform.SetParent(this.gc.chunksNest.transform);
						gameObject36.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkN = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkS = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkE = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkW = false;
						try
						{
							if (this.mapChunkArray[num29 + 1, num30].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num29 - 1, num30].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkW = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num29, num30 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkS = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num29, num30 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkN = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num29 + 1, num30 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkNE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num29 - 1, num30 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkNW = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num29 + 1, num30 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkSE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num29 - 1, num30 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkSW = true;
							}
						}
						catch
						{
						}
						gameObject36.name = string.Concat(new object[] { num29, ", ", num30, " - " });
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
			foreach (ChunkData chunkData in this.usedChunksThisLevelBasic)
			{
				if (text == chunkData.description && checkSessionData)
				{
					num++;
				}
				if (text != "Generic" && text != "Lake" && myChunkBasic == chunkData)
				{
					return false;
				}
			}
		}
		else
		{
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
		}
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
					Agent agent = this.gc.playerAgentList[i];
					if (!agent.finishedLevelRealMult)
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
			Debug.Log("CURLEVEL_9: " + this.gc.sessionDataBig.curLevel);
			this.gc.sessionDataBig.curLevelEndless++;
			this.gc.sessionDataBig.curLevelActual++;
		}
		else if (this.gc.sessionDataBig.challenges.Contains("Endless") && this.gc.sessionDataBig.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevel == 10)
		{
			this.gc.sessionDataBig.curLevel = 1;
			Debug.Log("CURLEVEL_9.5: " + this.gc.sessionDataBig.curLevel);
			this.gc.sessionDataBig.curLevelEndless++;
			this.gc.sessionDataBig.curLevelActual++;
		}
		else
		{
			this.gc.sessionDataBig.curLevel++;
			this.gc.sessionDataBig.curLevelEndless++;
			this.gc.sessionDataBig.curLevelActual++;
			Debug.Log("CURLEVEL_10: " + this.gc.sessionDataBig.curLevel);
		}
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
			if (this.gc.consoleVersion || this.gc.usingUWP)
			{
				while (!this.gc.saveGame.loadedGame)
				{
					yield return null;
				}
			}
			this.gc.saveGame.loadedGame = false;
		}
		else
		{
			this.gc.sessionDataBig.restoringGame = true;
			this.gc.saveGame.LoadClient(false);
			if (this.gc.consoleVersion || this.gc.usingUWP)
			{
				while (!this.gc.saveGame.loadedGame)
				{
					yield return null;
				}
			}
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
			}
			else if (!this.gc.multiplayerMode)
			{
				this.gc.loadLevel.QuitToMainMenu("CustomCampaign");
			}
			return;
		}
		if (this.gc.ending.endingState != 0)
		{
			if (this.gc.sessionDataBig.dailyRun)
			{
				this.gc.loadLevel.QuitToMainMenu("DidDailyRun");
			}
			else if (this.gc.wasLevelEditing)
			{
				this.gc.levelEditor.ReturnToLevelEditor();
			}
			else if (this.gc.customCampaign)
			{
				this.gc.loadLevel.QuitToMainMenu("CustomCampaign");
			}
			else
			{
				this.RestartGame(0);
			}
			return;
		}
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
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				if (this.gc.multiplayerMode)
				{
					try
					{
						this.gc.sessionData.Store(this.gc.playerAgentList[k].playerColor, null, true);
					}
					catch
					{
						Debug.LogError("NextLevel Store Error: " + this.gc.playerAgentList[k]);
					}
				}
				else
				{
					this.gc.sessionData.Store(this.gc.playerAgentList[k].isPlayer, null, true);
				}
			}
			this.gc.analyticsFunctions.SendData("EndLevel");
			this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
			this.gc.audioHandler.MusicFade();
			this.gc.alienFX.ReturnToNormal();
			this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsClose();
			this.gc.SetTimeScaleZero();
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
						if (agent.multNextCharacter == string.Empty || agent.multNextCharacter == null)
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
		bool scrollToBottom = true;
		if (this.gc.chatLog.scrollBar.value != 0f && this.gc.chatLog.scrollBarGo.activeSelf)
		{
			scrollToBottom = false;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatCommand");
		this.gc.chatLog.AddChatlogText(this.gc.nameDB.GetName("MultMsg_ExitingLevel", "Interface"), scrollToBottom);
		do
		{
			canExit = true;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent.multNextCharacter == string.Empty || agent.multNextCharacter == null)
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
		this.randomSeedLetter = string.Empty;
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.RestartGame(myLevel);
		}
		if (this.gc.multiplayerMode)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (this.gc.networkManagerB.nextCharacter[agent.playerColor - 1] == string.Empty || this.gc.networkManagerB.nextCharacter[agent.playerColor - 1] == null)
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
		Debug.Log("CURLEVEL_11: " + this.gc.sessionDataBig.curLevel);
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
				}
				else
				{
					this.gc.sessionDataBig.nextLevelType = "Attract";
					this.gc.mustDoSceneChange = true;
				}
			}
			else
			{
				this.gc.sessionDataBig.curLevel = 0;
				this.gc.sessionDataBig.curLevelEndless = 0;
				this.gc.sessionDataBig.curLevelActual = 0;
				this.gc.sessionDataBig.ResetCharacterLooks();
				this.gc.sessionDataBig.nextLevelType = "Tutorial";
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
					if (this.gc.networkManagerB.currentCharacter[j] != string.Empty)
					{
						this.gc.networkManagerB.nextCharacter[j] = this.gc.networkManagerB.currentCharacter[j];
						this.gc.networkManagerB.currentCharacter[j] = string.Empty;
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
			}
			catch
			{
			}
		}
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			if (this.gc.sessionDataBig.newCharacter == string.Empty)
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
			if (this.gc.sessionDataBig.newCharacter == string.Empty)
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
			if (this.gc.sessionDataBig.newCharacter2 == string.Empty)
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
			if (this.gc.sessionDataBig.newCharacter == string.Empty)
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
				if (this.gc.sessionDataBig.newCharacter2 == string.Empty)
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
				if (this.gc.sessionDataBig.newCharacter3 == string.Empty)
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
				if (this.gc.sessionDataBig.newCharacter4 == string.Empty && !this.gc.sessionDataBig.threePlayer)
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
		this.QuitToMainMenu(string.Empty);
	}

	public void QuitToMainMenuClearStuff()
	{
		this.gc.sessionDataBig.curLevel = 0;
		Debug.Log("CURLEVEL_12: " + this.gc.sessionDataBig.curLevel);
		this.gc.sessionDataBig.curLevelEndless = 0;
		this.gc.sessionDataBig.curLevelActual = 0;
		this.gc.sessionDataBig.elevatorLevel = -1;
		this.gc.sessionData.ClearData();
		this.gc.sessionData.ClearNPCData();
		this.gc.sessionData.gotData = false;
		this.gc.sessionData.charactersExceed = false;
		this.gc.sessionData.nextLevelFeeling = string.Empty;
		this.gc.sessionData.nextLevelExtraCops = false;
		this.gc.sessionData.didCanalHoles = false;
		this.gc.sessionData.usedChunks.Clear();
		this.gc.sessionDataBig.challenges.Clear();
		this.gc.sessionDataBig.originalChallenges.Clear();
		this.gc.sessionDataBig.startedGame = false;
		this.gc.sessionDataBig.passwordProtection = false;
		this.gc.sessionDataBig.dailyRun = false;
		this.gc.sessionDataBig.mustSelectCharacter = false;
		this.gc.sessionDataBig.nextLevelType = string.Empty;
		this.gc.sessionDataBig.coopMode = false;
		this.gc.sessionDataBig.fourPlayerMode = false;
		this.gc.sessionDataBig.threePlayer = false;
		this.gc.sessionDataBig.dailyRun = false;
		this.gc.sessionDataBig.restoringGame = false;
		this.gc.sessionDataBig.restoringClientGame = false;
		this.gc.sessionDataBig.comingFromElevator = false;
		this.gc.sessionDataBig.userSetSeed = string.Empty;
		this.gc.sessionDataBig.multiplayerMode = false;
		this.gc.sessionDataBig.banList.Clear();
		for (int i = 0; i < 10; i++)
		{
			this.gc.sessionDataBig.hairType[i] = string.Empty;
			this.gc.sessionDataBig.hairColor[i] = string.Empty;
			this.gc.sessionDataBig.facialHairColor[i] = string.Empty;
			this.gc.sessionDataBig.facialHairType[i] = string.Empty;
			this.gc.sessionDataBig.skinColor[i] = string.Empty;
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

	public void QuitToMainMenu(string quitReason)
	{
		Debug.Log("QuitToMainMenu");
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
				Debug.LogError("Error storing data during QuitToMainMenu: " + this.gc.playerAgent);
			}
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
		this.gc.sessionDataBig.newCharacter = string.Empty;
		this.gc.sessionDataBig.newCharacter2 = string.Empty;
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
		if (!this.gc.multiplayerMode)
		{
			if (this.gc.networkManagerExtra == null)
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
		for (int i = 0; i < 120; i++)
		{
			yield return null;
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
					Debug.LogError("AI Update Error: " + agent);
				}
			}
			yield return new WaitForSeconds(waitTime);
			curGroup++;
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
			}
			else
			{
				this.SpawnEmployedAgents();
			}
		}
	}
}
