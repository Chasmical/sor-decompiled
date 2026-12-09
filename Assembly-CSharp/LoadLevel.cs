using System;
using System.Collections;
using System.Collections.Generic;
using Light2D;
using UnityEngine;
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

	private float tileSize = 0.64f;

	private float halfTileSize = 0.32f;

	private float chunkSize = 10.24f;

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

	public bool spawnFromPreviousLevel;

	public bool recentlyStartedLevel;

	public bool readyForSetupMore2;

	public bool startedSetupMore;

	public bool hasLakes;

	public bool hasLockdownWalls;

	public bool hasFlameGrates;

	public bool hasTracks;

	public bool quickGame;

	public bool didComeFromElevator;

	public bool placedDeportationCenter;

	public bool placedConfiscationCenter;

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

	public bool reallyMustDoSceneChange;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.gc.selectedTimeScale = 1f;
		this.gc.mainTimeScale = this.gc.selectedTimeScale;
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
		this.tilemapShadows.transform.position = new Vector3(-0.12f, 0f, -0.3f);
		this.tilemapOutsideW.transform.position = new Vector3(-102.4f, 0f, -0.003f);
		this.tilemapOutsideE.transform.position = new Vector3(102.4f, 0f, -0.003f);
		this.tilemapOverlays.transform.position = new Vector3(0f, 0f, -5f);
		this.minimap = GameObject.Find("Minimap").GetComponent<Minimap>();
		this.chunkList = this.gc.chunkLoad.chunkList;
		this.chunkListBasic = this.gc.chunkLoad.chunkListBasic;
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
		this.gc.playerControl.cantPressButtons = true;
	}

	public IEnumerator loadStuffWait()
	{
		if (this.gc.playerAgent.objectMultExtra.randomSeedNum == 0)
		{
			Debug.LogError("loadStuff Data not received from server, waiting...");
			while (this.gc.playerAgent.objectMultExtra.randomSeedNum == 0)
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
				this.gc.playerAgent.objectMultExtra.randomSeedLetter,
				" - randomSeedNum: ",
				this.gc.playerAgent.objectMultExtra.randomSeedNum,
				" - clientDifficulty: ",
				this.gc.playerAgent.objectMultExtra.clientDifficulty,
				" - curLevel: ",
				this.gc.playerAgent.objectMultExtra.curLevel,
				" - curLevelEndless: ",
				this.gc.playerAgent.objectMultExtra.curLevelEndless,
				" - levelFeeling: ",
				this.gc.playerAgent.objectMultExtra.levelFeeling,
				" - levelType: ",
				this.gc.playerAgent.objectMultExtra.levelType,
				" - serverVersion: ",
				this.gc.playerAgent.objectMultExtra.serverVersion,
				" - pvp: ",
				this.gc.playerAgent.objectMultExtra.pvp,
				" - serverInitiallyFull: ",
				this.gc.playerAgent.objectMultExtra.serverInitiallyFull,
				" - notReadyToEnterLevel: ",
				this.gc.playerAgent.objectMultExtra.notReadyToEnterLevel,
				" - finishedLevel: ",
				this.gc.playerAgent.objectMultExtra.finishedLevel
			}));
			if (this.gc.playerAgent.objectMultExtra.serverVersion != this.gc.version)
			{
				this.QuitToMainMenu("WrongVersion");
				return;
			}
			if (this.gc.playerAgent.objectMultExtra.serverInitiallyFull)
			{
				this.QuitToMainMenu("ServerFull");
				return;
			}
			this.gc.pvp = this.gc.playerAgent.objectMultExtra.pvp;
			this.gc.levelType = this.gc.playerAgent.objectMultExtra.levelType;
			this.gc.sessionData.randomSeedNum = this.gc.playerAgent.objectMultExtra.randomSeedNum;
			this.gc.sessionData.randomSeedLetter = this.gc.playerAgent.objectMultExtra.randomSeedLetter;
			this.randomSeedNum = this.gc.sessionData.randomSeedNum;
			this.clientDifficulty = this.gc.playerAgent.objectMultExtra.clientDifficulty;
			this.randomSeedLetter = this.gc.sessionData.randomSeedLetter;
			if (this.gc.levelType == "HomeBase")
			{
				this.gc.clientControlling = true;
			}
			if (!this.gc.sessionData.gotData || this.gc.sessionDataBig.restoringGame)
			{
				Debug.Log("Client - CmdRetrieveUsedChunks");
				this.gc.playerAgent.objectMult.CallCmdRetrieveUsedChunks();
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
		if (!this.gc.rnd.loadedRandomnessEarly)
		{
			this.gc.rnd.LoadRandomnessEarly();
		}
		if (this.gc.sessionDataBig.challenges.Contains("RandomMutators") && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
		{
			this.gc.menuGUI.FindRandomMutators();
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		if (this.gc.sessionData.gotData || this.gc.debugMode || this.gc.sessionDataBig.startedGame)
		{
			if (this.gc.levelType == "Attract")
			{
				this.gc.playerControl.cantPressGameplayButtonsP[0] = 1;
				this.gc.playerControl.cantPressGameplayButtonsP[1] = 1;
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
				GameObject tutorialLevel = this.gc.chunkLoad.tutorialLevel;
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(tutorialLevel, base.transform.position, base.transform.rotation);
				gameObject.transform.position = new Vector2(51.2f - this.halfTileSize, 51.2f - this.halfTileSize);
				gameObject.name = "ChunkStatic";
				gameObject.transform.parent = this.gc.chunksNest.transform;
				gameObject.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
				this.staticChunk = gameObject.GetComponent<Chunk>();
				this.gc.levelTheme = 0;
				IEnumerator enumerator = gameObject.transform.GetEnumerator();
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
				this.FillMapChunks();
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
			else if (this.gc.levelType == "HomeBase" || (!this.gc.debugMode && this.gc.sessionDataBig.curLevel == 0) || (this.gc.debugMode && this.gc.startInHomeBase && this.gc.sessionDataBig.curLevel == 0))
			{
				this.gc.levelType = "HomeBase";
				this.gc.levelTheme = 0;
				if (!this.gc.serverPlayer)
				{
					this.gc.sessionDataBig.curLevel = this.gc.playerAgent.objectMultExtra.curLevel;
					Debug.Log("CURLEVEL CLIENT ONLY_6: " + this.gc.sessionDataBig.curLevel);
					this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.objectMultExtra.curLevelEndless;
					this.gc.levelTheme = this.gc.playerAgent.objectMultExtraVars.levelTheme;
				}
				GameObject homeBase = this.gc.chunkLoad.homeBase;
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(homeBase, base.transform.position, base.transform.rotation);
				gameObject2.transform.position = new Vector2(51.2f - this.halfTileSize, 51.2f - this.halfTileSize);
				gameObject2.name = "ChunkStatic";
				gameObject2.transform.parent = this.gc.chunksNest.transform;
				gameObject2.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
				this.staticChunk = gameObject2.GetComponent<Chunk>();
				IEnumerator enumerator2 = gameObject2.transform.GetEnumerator();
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
				this.FillMapChunks();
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
					if (this.gc.playerAgent.objectMultExtra.curLevel == -1)
					{
						Debug.Log("Waiting for proper level number from server");
						while (this.gc.playerAgent.objectMultExtra.curLevel == -1)
						{
							yield return null;
						}
					}
					this.gc.sessionDataBig.curLevel = this.gc.playerAgent.objectMultExtra.curLevel;
					Debug.Log("CURLEVEL CLIENT ONLY_7: " + this.gc.sessionDataBig.curLevel);
					this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.objectMultExtra.curLevelEndless;
					this.gc.levelTheme = this.gc.playerAgent.objectMultExtraVars.levelTheme;
				}
				else if (this.gc.sessionDataBig.curLevel == 0)
				{
					this.gc.sessionDataBig.curLevel = 1;
					Debug.Log("CURLEVEL SERVER ONLY_8: " + this.gc.sessionDataBig.curLevel);
					this.gc.sessionDataBig.curLevelEndless = 1;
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
				else if (this.gc.playerAgent.objectMultExtra.quickGame && !this.gc.challenges.Contains("QuickGame"))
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
				this.FillMapChunks();
				if (this.gc.debugMode)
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
			else if (this.gc.staticChunk != string.Empty)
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
				if (this.gc.basicSpawns)
				{
					ChunkData chunkData = null;
					for (int num5 = 0; num5 < this.chunkListBasic.Count; num5++)
					{
						if (this.chunkListBasic[num5].chunkName == this.gc.staticChunk)
						{
							chunkData = this.chunkListBasic[num5];
							break;
						}
					}
					gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.readChunks.chunkPrefab, base.transform.position, base.transform.rotation);
					Chunk component3 = gameObject4.GetComponent<Chunk>();
					gameObject4.name = chunkData.chunkName;
					component3.shape = chunkData.shape;
					component3.description = chunkData.description;
					component3.functionType = chunkData.functionType;
					component3.spawnerList = chunkData.spawnerList;
					chunk = component3;
					for (int num6 = 0; num6 < component3.spawnerList.Count; num6++)
					{
						SpawnerBasic spawnerBasic = new SpawnerBasic();
						this.gc.readChunks.CopySpawnerData(component3.spawnerList[num6], spawnerBasic);
						spawnerBasic.spawnerID = this.gc.spawnerCount++;
						this.gc.spawnerBasicList.Add(spawnerBasic);
						this.gc.loadLevel.spawnersBasic.Add(spawnerBasic);
						spawnerBasic.startingChunk = 0;
						spawnerBasic.startingChunkReal = chunk;
					}
				}
				else
				{
					gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject3, base.transform.position, base.transform.rotation);
					chunk = gameObject4.GetComponent<Chunk>();
				}
				if (gameObject4.name.Contains("Long") || gameObject4.name.Contains("Huge"))
				{
					gameObject4.transform.position = new Vector2(13.76f, 13.76f);
				}
				else
				{
					gameObject4.transform.position = new Vector2(9.6f + this.halfTileSize, 5.44f);
				}
				gameObject4.name = "ChunkStatic";
				gameObject4.transform.parent = this.gc.chunksNest.transform;
				gameObject4.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
				this.staticChunk = gameObject4.GetComponent<Chunk>();
				IEnumerator enumerator4 = gameObject4.transform.GetEnumerator();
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
				chunk.chunkID = 0;
				chunk.chunkX = 1;
				chunk.chunkY = 1;
				int num7 = this.gc.Choose<int>(0, 1, new int[0]);
				string text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
				string text3 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
				if (num7 == 1)
				{
					gameObject4.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
					chunk.chunkRotate = num7;
				}
				if (text2 == "Reverse")
				{
					gameObject4.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
					chunk.chunkDirX = text2;
				}
				if (text3 == "Reverse")
				{
					gameObject4.transform.localScale = new Vector3(gameObject4.transform.localScale.x, -0.01f, 1f);
					chunk.chunkDirY = text3;
				}
			}
		}
		this.SetLevelTheme();
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		this.gc.findFloorName();
		Debug.Log("RANDOM NUMBER 1.4: " + global::UnityEngine.Random.Range(0, 1000));
		for (int num8 = 0; num8 < this.levelSizeAxis; num8++)
		{
			for (int num9 = 0; num9 < this.levelSizeAxis; num9++)
			{
				if (this.mapChunkArray[num8, num9].chunkID != 0)
				{
				}
			}
		}
		Debug.Log("RANDOM NUMBER 1.5: " + global::UnityEngine.Random.Range(0, 1000));
		if (this.gc.basicSpawns)
		{
			Debug.Log("Spawners Length: " + this.spawnersBasic.Count);
			for (int num10 = 0; num10 < this.spawnersBasic.Count; num10++)
			{
				SpawnerBasic spawnerBasic2 = this.spawnersBasic[num10];
				int num11 = global::UnityEngine.Random.Range(num10, this.spawnersBasic.Count);
				this.spawnersBasic[num10] = this.spawnersBasic[num11];
				this.spawnersBasic[num11] = spawnerBasic2;
			}
		}
		else
		{
			Debug.Log("Spawners Length: " + this.spawners.Count);
			for (int num12 = 0; num12 < this.spawners.Count; num12++)
			{
				GameObject gameObject5 = this.spawners[num12];
				int num13 = global::UnityEngine.Random.Range(num12, this.spawners.Count);
				this.spawners[num12] = this.spawners[num13];
				this.spawners[num13] = gameObject5;
			}
		}
		Debug.Log("RANDOM NUMBER 1.6: " + global::UnityEngine.Random.Range(0, 1000));
		if (!this.gc.basicSpawns)
		{
			foreach (GameObject gameObject6 in this.spawners)
			{
				try
				{
					gameObject6.GetComponent<Spawner>().startingChunk = gameObject6.transform.parent.GetComponent<Chunk>().chunkID;
				}
				catch
				{
					gameObject6.GetComponent<Spawner>().startingChunk = gameObject6.transform.parent.transform.parent.GetComponent<Chunk>().chunkID;
				}
			}
			foreach (GameObject gameObject7 in this.spawners)
			{
				Spawner component4 = gameObject7.GetComponent<Spawner>();
				if (component4.scenarioChunk == string.Empty)
				{
					try
					{
						component4.scenarioChunk = component4.transform.parent.GetComponent<Scenario>().scenarioChunk;
						if (component4.scenarioChoice == string.Empty)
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
		Debug.Log("RANDOM NUMBER 2: " + global::UnityEngine.Random.Range(0, 1000));
		int wallSpawners = 0;
		int floorSpawners = 0;
		int lightSpawners = 0;
		bool highFrameRate = true;
		bool tempStop = true;
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		int countInThisFrame = 0;
		if (this.gc.basicSpawns)
		{
			if (highFrameRate && !tempStop)
			{
				Debug.LogError("HIGH");
				List<SpawnerBasic> wallList = new List<SpawnerBasic>();
				for (int num14 = 0; num14 < this.spawnersBasic.Count; num14++)
				{
					SpawnerBasic spawnerBasic3 = this.spawnersBasic[num14];
					if (spawnerBasic3.spawnerType == "Wall")
					{
						wallList.Add(spawnerBasic3);
					}
				}
				countInThisFrame = 0;
				for (int i = 0; i < wallList.Count; i++)
				{
					SpawnerBasic mySpawner = wallList[i];
					this.gc.basicSpawn.DetermineSpawnType(mySpawner);
					wallSpawners++;
					this.spawnersBasic.Remove(mySpawner);
					countInThisFrame++;
					float currentTime = Time.realtimeSinceStartup;
					if (currentTime - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
						countInThisFrame = 0;
					}
				}
			}
			else
			{
				for (int num15 = 0; num15 < this.spawnersBasic.Count; num15++)
				{
					SpawnerBasic spawnerBasic4 = this.spawnersBasic[num15];
					if (spawnerBasic4.spawnerType == "Wall")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic4);
						wallSpawners++;
					}
				}
			}
		}
		else if (highFrameRate && !tempStop)
		{
			List<Spawner> wallList2 = new List<Spawner>();
			for (int num16 = 0; num16 < this.spawners.Count; num16++)
			{
				Spawner component5 = this.spawners[num16].GetComponent<Spawner>();
				if (component5.spawnerType == "Wall")
				{
					wallList2.Add(component5);
				}
			}
			countInThisFrame = 0;
			for (int j = 0; j < wallList2.Count; j++)
			{
				Spawner mySpawner2 = wallList2[j];
				mySpawner2.DetermineSpawnType();
				wallSpawners++;
				this.spawners.Remove(mySpawner2.gameObject);
				countInThisFrame++;
				float currentTime2 = Time.realtimeSinceStartup;
				if (currentTime2 - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
					countInThisFrame = 0;
				}
			}
		}
		else
		{
			for (int num17 = 0; num17 < this.spawners.Count; num17++)
			{
				Spawner component6 = this.spawners[num17].GetComponent<Spawner>();
				if (component6.spawnerType == "Wall")
				{
					component6.DetermineSpawnType();
					wallSpawners++;
				}
			}
		}
		Debug.Log(string.Concat(new object[]
		{
			"RANDOM NUMBER 2.5: ",
			global::UnityEngine.Random.Range(0, 1000),
			" - ",
			wallSpawners
		}));
		if (this.gc.basicSpawns)
		{
			if (highFrameRate && !tempStop)
			{
				List<SpawnerBasic> floorList = new List<SpawnerBasic>();
				for (int num18 = 0; num18 < this.spawnersBasic.Count; num18++)
				{
					SpawnerBasic spawnerBasic5 = this.spawnersBasic[num18];
					if (spawnerBasic5.spawnerType == "Floor")
					{
						floorList.Add(spawnerBasic5);
					}
				}
				countInThisFrame = 0;
				for (int k = 0; k < floorList.Count; k++)
				{
					SpawnerBasic mySpawner3 = floorList[k];
					this.gc.basicSpawn.DetermineSpawnType(mySpawner3);
					floorSpawners++;
					this.spawnersBasic.Remove(mySpawner3);
					countInThisFrame++;
					float currentTime3 = Time.realtimeSinceStartup;
					if (currentTime3 - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
						countInThisFrame = 0;
					}
				}
			}
			else
			{
				for (int num19 = 0; num19 < this.spawnersBasic.Count; num19++)
				{
					SpawnerBasic spawnerBasic6 = this.spawnersBasic[num19];
					if (spawnerBasic6.spawnerType == "Floor")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic6);
						floorSpawners++;
					}
				}
			}
		}
		else if (highFrameRate && !tempStop)
		{
			List<Spawner> floorList2 = new List<Spawner>();
			for (int num20 = 0; num20 < this.spawners.Count; num20++)
			{
				Spawner component7 = this.spawners[num20].GetComponent<Spawner>();
				if (component7.spawnerType == "Floor")
				{
					floorList2.Add(component7);
				}
			}
			countInThisFrame = 0;
			for (int l = 0; l < floorList2.Count; l++)
			{
				Spawner mySpawner4 = floorList2[l];
				mySpawner4.DetermineSpawnType();
				floorSpawners++;
				this.spawners.Remove(mySpawner4.gameObject);
				countInThisFrame++;
				float currentTime4 = Time.realtimeSinceStartup;
				if (currentTime4 - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
					countInThisFrame = 0;
				}
			}
		}
		else
		{
			for (int num21 = 0; num21 < this.spawners.Count; num21++)
			{
				Spawner component8 = this.spawners[num21].GetComponent<Spawner>();
				if (component8.spawnerType == "Floor")
				{
					component8.DetermineSpawnType();
					floorSpawners++;
				}
			}
		}
		if (((this.gc.levelTheme == 1 || this.gc.levelTheme == 3 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && this.gc.staticChunk == string.Empty && this.gc.levelType == "Normal") || this.gc.playerAgent.objectMultExtra.hasTracks)
		{
			global::UnityEngine.Random.InitState(this.randomSeedNum);
			this.gc.tileInfo.PlaceTracks();
			this.hasTracks = true;
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		if (this.gc.levelTheme == 1 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
		{
			this.hasFlameGrates = true;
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
			for (int num22 = 0; num22 < randomList.elementListDefinition.Count; num22++)
			{
				RandomElement randomElement = randomList.elementListDefinition[num22];
				SyringeReference syringeReference = new SyringeReference();
				syringeReference.myEffect = randomElement.rName;
				int num23 = global::UnityEngine.Random.Range(0, this.gc.syringeColorsAvailable.Count - 1);
				syringeReference.myColor = this.gc.syringeColorsAvailable[num23];
				this.gc.syringeReferences.Add(syringeReference);
				this.gc.sessionData.syringeReferences.Add(syringeReference);
				this.gc.syringeColorsAvailable.RemoveAt(num23);
			}
		}
		else if (this.gc.multiplayerMode)
		{
			RandomList randomList2 = this.gc.randomSelection.randomListTable["SyringeContents"];
			for (int num24 = 0; num24 < randomList2.elementListDefinition.Count; num24++)
			{
				int num25 = global::UnityEngine.Random.Range(0, this.gc.syringeColorsAvailable.Count - 1);
			}
		}
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		Debug.Log("RANDOM NUMBER 4: " + global::UnityEngine.Random.Range(0, 1000));
		if (this.gc.basicSpawns)
		{
			if (highFrameRate && !tempStop)
			{
				List<SpawnerBasic> lightList = new List<SpawnerBasic>();
				for (int num26 = 0; num26 < this.spawnersBasic.Count; num26++)
				{
					SpawnerBasic spawnerBasic7 = this.spawnersBasic[num26];
					if (spawnerBasic7.spawnerType == "Light")
					{
						lightList.Add(spawnerBasic7);
					}
				}
				countInThisFrame = 0;
				for (int m = 0; m < lightList.Count; m++)
				{
					SpawnerBasic mySpawner5 = lightList[m];
					this.gc.basicSpawn.DetermineSpawnType(mySpawner5);
					lightSpawners++;
					this.spawnersBasic.Remove(mySpawner5);
					countInThisFrame++;
					float currentTime5 = Time.realtimeSinceStartup;
					if (currentTime5 - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
						countInThisFrame = 0;
					}
				}
			}
			else
			{
				for (int num27 = 0; num27 < this.spawnersBasic.Count; num27++)
				{
					SpawnerBasic spawnerBasic8 = this.spawnersBasic[num27];
					if (spawnerBasic8.spawnerType == "Light")
					{
						this.gc.basicSpawn.DetermineSpawnType(spawnerBasic8);
						lightSpawners++;
					}
				}
			}
		}
		else if (highFrameRate && !tempStop)
		{
			List<Spawner> lightList2 = new List<Spawner>();
			for (int num28 = 0; num28 < this.spawners.Count; num28++)
			{
				Spawner component9 = this.spawners[num28].GetComponent<Spawner>();
				if (component9.spawnerType == "Light")
				{
					lightList2.Add(component9);
				}
			}
			countInThisFrame = 0;
			for (int n = 0; n < lightList2.Count; n++)
			{
				Spawner mySpawner6 = lightList2[n];
				mySpawner6.DetermineSpawnType();
				lightSpawners++;
				this.spawners.Remove(mySpawner6.gameObject);
				countInThisFrame++;
				float currentTime6 = Time.realtimeSinceStartup;
				if (currentTime6 - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
					countInThisFrame = 0;
				}
			}
		}
		else
		{
			for (int num29 = 0; num29 < this.spawners.Count; num29++)
			{
				Spawner component10 = this.spawners[num29].GetComponent<Spawner>();
				if (component10.spawnerType == "Light")
				{
					component10.DetermineSpawnType();
					lightSpawners++;
				}
			}
		}
		Debug.Log("RANDOM NUMBER 4.5: " + global::UnityEngine.Random.Range(0, 1000));
		if (this.gc.serverPlayer || this.gc.levelType == "HomeBase")
		{
			if (this.gc.basicSpawns)
			{
				if (highFrameRate && !tempStop)
				{
					List<SpawnerBasic> otherSpawnerList = new List<SpawnerBasic>();
					for (int num30 = 0; num30 < this.spawnersBasic.Count; num30++)
					{
						SpawnerBasic spawnerBasic9 = this.spawnersBasic[num30];
						if (spawnerBasic9.spawnerType != "Wall" && spawnerBasic9.spawnerType != "Floor" && spawnerBasic9.spawnerType != "Light")
						{
							otherSpawnerList.Add(spawnerBasic9);
						}
					}
					countInThisFrame = 0;
					for (int i2 = 0; i2 < otherSpawnerList.Count; i2++)
					{
						SpawnerBasic mySpawner7 = otherSpawnerList[i2];
						this.gc.basicSpawn.DetermineSpawnType(mySpawner7);
						this.spawnersBasic.Remove(mySpawner7);
						countInThisFrame++;
						float currentTime7 = Time.realtimeSinceStartup;
						if (currentTime7 - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
							countInThisFrame = 0;
						}
					}
				}
				else
				{
					for (int num31 = 0; num31 < this.spawnersBasic.Count; num31++)
					{
						SpawnerBasic spawnerBasic10 = this.spawnersBasic[num31];
						if (spawnerBasic10.spawnerType != "Wall" && spawnerBasic10.spawnerType != "Floor" && spawnerBasic10.spawnerType != "Light")
						{
							this.gc.basicSpawn.DetermineSpawnType(spawnerBasic10);
						}
					}
				}
			}
			else if (highFrameRate && !tempStop)
			{
				List<Spawner> otherSpawnerList2 = new List<Spawner>();
				for (int num32 = 0; num32 < this.spawners.Count; num32++)
				{
					Spawner component11 = this.spawners[num32].GetComponent<Spawner>();
					if (component11.spawnerType != "Wall" && component11.spawnerType != "Floor" && component11.spawnerType != "Light")
					{
						otherSpawnerList2.Add(component11);
					}
				}
				countInThisFrame = 0;
				for (int i3 = 0; i3 < otherSpawnerList2.Count; i3++)
				{
					Spawner mySpawner8 = otherSpawnerList2[i3];
					mySpawner8.DetermineSpawnType();
					this.spawners.Remove(mySpawner8.gameObject);
					countInThisFrame++;
					float currentTime8 = Time.realtimeSinceStartup;
					if (currentTime8 - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
						countInThisFrame = 0;
					}
				}
			}
			else
			{
				for (int num33 = 0; num33 < this.spawners.Count; num33++)
				{
					Spawner component12 = this.spawners[num33].GetComponent<Spawner>();
					if (component12.spawnerType != "Wall" && component12.spawnerType != "Floor" && component12.spawnerType != "Light")
					{
						component12.DetermineSpawnType();
					}
				}
			}
		}
		Debug.Log("RANDOM NUMBER 5: " + global::UnityEngine.Random.Range(0, 1000));
		for (int num34 = 0; num34 < this.levelSizeAxis; num34++)
		{
			for (int num35 = 0; num35 < this.levelSizeAxis; num35++)
			{
				int num36 = num34 * 16;
				int num37 = num34 * 16 + 16;
				int num38 = 160 - num35 * 16;
				int num39 = 160 - num35 * 16 - 16;
				for (int num40 = num36; num40 < num37; num40++)
				{
					for (int num41 = num38; num41 > num39; num41--)
					{
						if (num40 == 0 || num41 == 160 || num40 == (this.levelSizeAxis - 1) * 16 + 16 - 1 || num41 == 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
						{
							this.tilemapWalls.ClearTile(num40, num41 - 1, 0);
							TileData tileData = this.tileInfo.tileArray[num40, num41 - 1];
							tileData.wallMaterialOffset = 0;
							tileData.wallMaterialOffsetTop = 0;
							tileData.wallMaterial = wallMaterialType.None;
							this.tilemapFloors.SetTile(num40, num41 - 1, 0, 206);
							this.tilemapFloors2.SetTile(num40, num41 - 1, 0, 206);
							tileData.hole = true;
							if (num41 == 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1 && num40 != 0 && num40 != (this.levelSizeAxis - 1) * 16 + 16 - 1)
							{
								this.tilemapFloors.SetTile(num40, num41 - 1, 0, this.gc.Choose<int>(194, 208, new int[] { 209, 210, 211 }));
							}
							else
							{
								this.tilemapFloors.SetTile(num40, num41 - 1, 0, 193);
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
			for (int num42 = 0; num42 < this.levelSizeAxis; num42++)
			{
				for (int num43 = 0; num43 < this.levelSizeAxis; num43++)
				{
					int num44 = num42 * 16;
					int num45 = num42 * 16 + 16;
					int num46 = 160 - num43 * 16;
					int num47 = 160 - num43 * 16 - 16;
					for (int num48 = num44; num48 < num45; num48++)
					{
						for (int num49 = num46; num49 > num47; num49--)
						{
							if (num48 % 16 == 15 && num49 % 16 == 0)
							{
								if (this.tileInfo.tileArray[num48, num49 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48 + 1, num49].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48 - 1, num49 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48 - 1, num49 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48, num49 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48 + 1, num49 - 1].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num48, num49].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num48, num49].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num48 - 1, num49].wallMaterial == wallMaterialType.None)
								{
									int num50 = 0;
									if (this.gc.levelTheme == 0)
									{
										num50 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 1)
									{
										num50 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 2)
									{
										num50 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 3)
									{
										num50 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 4)
									{
										num50 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
									}
									TileData tileData2 = this.tileInfo.tileArray[num48, num49 - 1];
									this.tilemapWalls.ClearTile(num48, num49 - 1, 0);
									tileData2.wallMaterialOffset = 0;
									tileData2.wallMaterialOffsetTop = 0;
									tileData2.wallMaterial = wallMaterialType.None;
									this.tilemapFloors2.SetTile(num48, num49 - 1, 0, num50);
									tileData2 = this.tileInfo.tileArray[num48 + 1, num49];
									this.tilemapWalls.ClearTile(num48 + 1, num49, 0);
									tileData2.wallMaterialOffset = 0;
									tileData2.wallMaterialOffsetTop = 0;
									tileData2.wallMaterial = wallMaterialType.None;
									this.tilemapFloors2.SetTile(num48 + 1, num49, 0, num50);
								}
							}
							else if (num48 % 16 == 0 && num49 % 16 == 0 && this.tileInfo.tileArray[num48, num49 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48 + 1, num49 - 1].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48 + 1, num49 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48, num49 - 2].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48 - 1, num49].wallMaterial != wallMaterialType.None && this.tileInfo.tileArray[num48 - 1, num49 - 2].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num48 - 1, num49 - 1].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num48, num49].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num48 + 1, num49].wallMaterial == wallMaterialType.None)
							{
								int num51 = 0;
								if (this.gc.levelTheme == 0)
								{
									num51 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 1)
								{
									num51 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 2)
								{
									num51 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 3)
								{
									num51 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 4)
								{
									num51 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
								}
								TileData tileData3 = this.tileInfo.tileArray[num48, num49 - 1];
								this.tilemapWalls.ClearTile(num48, num49 - 1, 0);
								tileData3.wallMaterialOffset = 0;
								tileData3.wallMaterialOffsetTop = 0;
								tileData3.wallMaterial = wallMaterialType.None;
								this.tilemapFloors2.SetTile(num48, num49 - 1, 0, num51);
								tileData3 = this.tileInfo.tileArray[num48 - 1, num49];
								this.tilemapWalls.ClearTile(num48 - 1, num49, 0);
								tileData3.wallMaterialOffset = 0;
								tileData3.wallMaterialOffsetTop = 0;
								tileData3.wallMaterial = wallMaterialType.None;
								this.tilemapFloors2.SetTile(num48 - 1, num49, 0, num51);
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
		Debug.Log("RANDOM NUMBER 6: " + global::UnityEngine.Random.Range(0, 1000));
		this.tileInfo.SetupWallTiles();
		this.tileInfo.SetupFloorTiles();
		GameObject[] chunkHelpers = GameObject.FindGameObjectsWithTag("ChunkHelper");
		foreach (GameObject gameObject8 in chunkHelpers)
		{
			global::UnityEngine.Object.Destroy(gameObject8);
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
			if (this.gc.debugMode)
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
				this.gc.levelTheme = global::UnityEngine.Random.Range(0, list.Count);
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
		this.SetNormalLighting();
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
		if (((!this.gc.mainGUI.menuGUI.titleScreen && this.gc.sessionDataBig.curLevel > 0) || this.gc.levelType == "Attract" || this.gc.levelType == "HomeBase" || this.gc.levelType == "Tutorial") && (!this.gc.debugMode || this.gc.musicOn))
		{
			this.gc.audioHandler.MusicLoad();
		}
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int i = 0; i < objectRealList.Count; i++)
		{
			ObjectReal objectReal = objectRealList[i];
			bool flag = false;
			if (objectReal.objectName == "Door")
			{
				flag = true;
			}
			if (objectReal.objectName == "Window")
			{
				flag = true;
			}
			if (flag)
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
				global::UnityEngine.Object.Destroy(objectReal2.gameObject);
			}
			Debug.Log("readyForSetupMore2 true");
			this.readyForSetupMore2 = true;
		}
		else
		{
			base.Invoke("SetupMore2", 0.1f);
		}
		yield return null;
		yield break;
	}

	public void ClearDoorWindowWalls(string objectType, float xPosition, float yPosition)
	{
		TileInfo tileInfo = this.gc.tileInfo;
		tileInfo.DestroyWallTileAtPosition(xPosition, yPosition, false, null);
		TileData tileData = tileInfo.GetTileData(new Vector2(xPosition, yPosition));
		if (tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearDoor == 0)
		{
			tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearDoor = 2;
		}
		else
		{
			tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearDoor = 3;
		}
		if (tileInfo.WallExist(tileData.posX + 1, tileData.posY))
		{
			tileInfo.SetupWallTile(tileData.posX + 1, tileData.posY, false);
		}
		if (tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearDoor == 0)
		{
			tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearDoor = 1;
		}
		else
		{
			tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearDoor = 3;
		}
		if (tileInfo.WallExist(tileData.posX + 1, tileData.posY))
		{
			tileInfo.SetupWallTile(tileData.posX - 1, tileData.posY, false);
		}
		tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearDoorGeneral = true;
		tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearDoorGeneral = true;
		tileInfo.tileArray[tileData.posX, tileData.posY + 1].isNearDoorGeneral = true;
		tileInfo.tileArray[tileData.posX, tileData.posY - 1].isNearDoorGeneral = true;
		if (objectType == "Door")
		{
			tileInfo.tileArray[tileData.posX, tileData.posY].wallMaterial = wallMaterialType.Door;
		}
		if (objectType == "WindowEW")
		{
			tileInfo.tileArray[tileData.posX, tileData.posY + 1].isNearWindowS = 1;
			tileInfo.SetupWallTile(tileData.posX, tileData.posY + 1, true);
		}
		if (objectType == "WindowNS" || objectType == "WindowEW")
		{
			tileInfo.tileArray[tileData.posX, tileData.posY].wallMaterial = wallMaterialType.Window;
		}
		tileInfo.SetupWallTile(tileData.posX, tileData.posY, true);
		if (objectType == "WindowNS")
		{
			tileInfo.tilemapWalls.SetTile(tileData.posX, tileData.posY, 0, 1 + tileInfo.tileArray[tileData.posX + 1, tileData.posY].wallMaterialOffset + 6);
		}
	}

	public void SetupMore2()
	{
		Debug.Log("62% - SETUPMORE2");
		this.gc.proTip.IncreaseLoadAmount();
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallCmdReadyForObjects();
		}
		else
		{
			this.gc.playerAgent.readyForObjects = true;
		}
		this.tilemapWalls.Build();
		this.tilemapWallTops.Build();
		this.tilemapFloors.Build();
		this.tilemapFloors2.Build();
		this.tilemapFloors3.Build();
		this.tilemapFloors4.Build();
		this.tilemapLiquid.Build();
		this.tilemapShadows.Build();
		this.tilemapOutsideW.Build();
		this.tilemapOutsideE.Build();
		if (this.gc.serverPlayer)
		{
			this.tileInfo.DeterminePrivateProperty();
			this.tileInfo.DeterminePrisons();
		}
		if (!this.gc.sessionData.gotData && !this.gc.debugMode && !this.gc.sessionDataBig.startedGame)
		{
			this.gc.mainGUI.menuGUI.titleScreen = true;
			this.gc.playerControl.SetInGameControllers();
			this.gc.mainGUI.ShowMainMenu();
			this.gc.mainGUI.menuGUI.OpenReadThis();
			if (!this.gc.coopMode)
			{
				base.StartCoroutine(this.gc.playerControl.analogNEWSUpdate(1));
			}
			this.gc.loadComplete = true;
			this.gc.loadCompleteReally = true;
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
			this.gc.sessionDataBig.customData1 = null;
			this.gc.sessionDataBig.newCharacter2 = string.Empty;
			this.gc.sessionDataBig.customData2 = null;
			this.gc.sessionDataBig.newCharacter3 = string.Empty;
			this.gc.sessionDataBig.customData3 = null;
			this.gc.sessionDataBig.newCharacter4 = string.Empty;
			this.gc.sessionDataBig.customData4 = null;
		}
		if (this.gc.serverPlayer)
		{
			List<Agent> agentListWithBackups = this.gc.agentListWithBackups;
			for (int i = 0; i < agentListWithBackups.Count; i++)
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
							agent.agentHitboxScript.mustRefresh = true;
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
				else if (agent.isPlayer > 0 && this.gc.staticChunk == string.Empty)
				{
					if (this.gc.debugMode)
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
						for (int j = 0; j < objectRealList.Count; j++)
						{
							ObjectReal objectReal = objectRealList[j];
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
				agent.relationships.SetupRelationshipList();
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
			else
			{
				this.gc.worldSpaceGUI.DestroyStartingInfo();
			}
		}
		if (this.gc.levelType == "HomeBase")
		{
			this.HomeBaseAgentSpawns();
		}
		this.gc.playerAgent.agentHitboxScript.SetupFeatures();
		this.gc.playerAgent.agentHitboxScript.mustRefresh = true;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.playerAgent2.agentHitboxScript.SetupFeatures();
			this.gc.playerAgent2.agentHitboxScript.mustRefresh = true;
		}
		if (this.gc.fourPlayerMode)
		{
			this.gc.playerAgent3.agentHitboxScript.SetupFeatures();
			this.gc.playerAgent3.agentHitboxScript.mustRefresh = true;
			this.gc.playerAgent4.agentHitboxScript.SetupFeatures();
			this.gc.playerAgent4.agentHitboxScript.mustRefresh = true;
		}
		if (this.gc.serverPlayer)
		{
			for (int k = 0; k < this.gc.objectRealList.Count; k++)
			{
				ObjectReal objectReal2 = this.gc.objectRealList[k];
				if (objectReal2.objectName == "Door" && objectReal2.prisonObject > 0)
				{
					Door door = (Door)objectReal2;
					if (!door.locked)
					{
						door.FreeFromPrison("Door");
					}
				}
			}
			foreach (KeyValuePair<int, PlayfieldObject> keyValuePair in this.gc.playfieldObjectDic)
			{
				PlayfieldObject value = keyValuePair.Value;
				if (value.important && value.playfieldObjectType == "ObjectReal")
				{
					bool flag = false;
					ObjectReal objectReal3 = (ObjectReal)value;
					for (int l = 0; l < this.gc.agentList.Count; l++)
					{
						Agent agent2 = this.gc.agentList[l];
						if (agent2.ownerID == objectReal3.owner && agent2.startingChunk == objectReal3.startingChunk)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						value.important = false;
					}
				}
				if (value.important)
				{
					this.gc.importantObjectList.Add(value);
					value.startingChunkReal.importantObjects.Add(value);
				}
			}
		}
		base.Invoke("SetupMore3", 0.1f);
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
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		if (this.gc.serverPlayer)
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
				if (this.hasLakes)
				{
					List<Water> list = new List<Water>();
					string text = "Water";
					if (this.WaterToIce())
					{
						text = "Ice";
					}
					int num = (int)((float)global::UnityEngine.Random.Range(5, 10) * this.levelSizeModifier);
					int num2 = 0;
					bool flag = false;
					Chunk chunk = null;
					if (text == "Water")
					{
						for (int i = 0; i < this.levelChunks.Count; i++)
						{
							if (this.levelChunks[i].description == "Hideout" || this.levelChunks[i].description == "Factory")
							{
								flag = true;
								chunk = this.levelChunks[i];
							}
						}
					}
					for (int j = 0; j < num; j++)
					{
						Vector2 vector = Vector2.zero;
						int num3 = 0;
						do
						{
							vector = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							if (flag)
							{
								if (((vector.x <= chunk.chunkEdgeE || vector.x >= chunk.chunkEdgeE + this.chunkSize) && (vector.x >= chunk.chunkEdgeW || vector.x <= chunk.chunkEdgeW - this.chunkSize)) || vector.y <= chunk.chunkEdgeS - this.chunkSize || vector.y >= chunk.chunkEdgeN + this.chunkSize)
								{
									if (((vector.y <= chunk.chunkEdgeN || vector.y >= chunk.chunkEdgeN + this.chunkSize) && (vector.y >= chunk.chunkEdgeS || vector.y <= chunk.chunkEdgeS - this.chunkSize)) || vector.x <= chunk.chunkEdgeW - this.chunkSize || vector.x >= chunk.chunkEdgeE + this.chunkSize)
									{
										vector = Vector2.zero;
									}
								}
							}
							num3++;
							TileData tileData = this.gc.tileInfo.GetTileData(vector);
							if (tileData.chunkID == this.gc.startingPoint.startingChunk || tileData.chunkID == this.gc.exitPoint.startingChunk)
							{
								vector = Vector2.zero;
							}
							for (int k = -4; k < 5; k++)
							{
								for (int l = -4; l < 5; l++)
								{
									if (this.gc.tileInfo.GetTileDataInt(tileData.posX + k, tileData.posY + l).wallMaterial != wallMaterialType.None)
									{
										vector = Vector2.zero;
										break;
									}
								}
							}
						}
						while ((vector == Vector2.zero || Vector2.Distance(vector, this.gc.playerAgent.tr.position) < 8f) && num3 < 100);
						if (vector != Vector2.zero)
						{
							this.gc.tileInfo.lakeN = 0f;
							this.gc.tileInfo.lakeS = 9999f;
							this.gc.tileInfo.lakeE = 0f;
							this.gc.tileInfo.lakeW = 9999f;
							int num4 = global::UnityEngine.Random.Range(7, 12);
							this.gc.tileInfo.CreateLake(vector, 0, num4, text);
							Vector2 vector2 = new Vector2((this.gc.tileInfo.lakeE + this.gc.tileInfo.lakeW) / 2f, (this.gc.tileInfo.lakeN + this.gc.tileInfo.lakeS) / 2f);
							Vector2 vector3 = new Vector2((this.gc.tileInfo.lakeE - this.gc.tileInfo.lakeW) / 0.64f + 0.32f, (this.gc.tileInfo.lakeN - this.gc.tileInfo.lakeS) / 0.64f + 0.32f);
							if (text == "Water")
							{
								Water water = this.gc.spawnerMain.SpawnWater(null, vector2, vector3, base.transform.rotation, true, null);
								water.lakeNTile = this.gc.tileInfo.lakeNTile;
								water.lakeSTile = this.gc.tileInfo.lakeSTile;
								water.lakeETile = this.gc.tileInfo.lakeETile;
								water.lakeWTile = this.gc.tileInfo.lakeWTile;
								list.Add(water);
								if (flag)
								{
									water.factory = chunk;
									water.SpreadPoisonWait(this.gc.playerAgent.statusEffects.ChooseRandomStatusEffectLake());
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
							if (flag)
							{
								flag = false;
							}
						}
						num2++;
						if (num2 >= 100)
						{
							break;
						}
					}
					if (text == "Water")
					{
						for (int m = 1; m < this.levelSizeAxis * 16 - 1; m++)
						{
							for (int n = 1; n < this.levelSizeAxis * 16 - 1; n++)
							{
								if (this.gc.tileInfo.tileArray[m, n].water)
								{
									this.gc.tileInfo.SetupFloorTile(m, n, 4);
								}
							}
						}
					}
					else if (text == "Ice")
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
					if (text == "Water")
					{
						int num7 = 0;
						while ((float)num7 < (float)list.Count / 2.5f)
						{
							Water water2 = list[num7];
							List<Vector3> list2 = new List<Vector3>();
							for (int num8 = 1; num8 < this.levelSizeAxis * 16 - 1; num8++)
							{
								for (int num9 = 1; num9 < this.levelSizeAxis * 16 - 1; num9++)
								{
									if (num8 >= water2.lakeWTile && num8 <= water2.lakeETile && num9 >= water2.lakeSTile && num9 <= water2.lakeNTile)
									{
										int tile = this.tilemapFloors4.GetTile(num8, num9, 0);
										if (tile == 695 || tile == 698 || tile == 699 || tile == 701 || tile == 702)
										{
											list2.Add(new Vector3((float)num8, (float)num9, 0f));
										}
									}
								}
							}
							Vector3 vector4 = Vector3.zero;
							if (list2.Count != 0 && water2.factory == null)
							{
								vector4 = list2[global::UnityEngine.Random.Range(0, list2.Count)];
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
									ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(zero, null, "WaterPump");
									WaterPump waterPump = (WaterPump)objectReal;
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
				}
				int num14 = 0;
				bool flag2 = false;
				if ((this.gc.sessionDataBig.curLevel >= 2 || this.gc.levelTheme != 0) && this.gc.levelTheme != 2)
				{
					flag2 = true;
				}
				if (this.gc.levelTheme == 3 && this.gc.debugMode)
				{
					flag2 = true;
				}
				if (flag2)
				{
					int num15 = this.gc.Choose<int>(0, 1, new int[0]);
					for (int num16 = 0; num16 < num15; num16++)
					{
						Vector2 vector5 = Vector2.zero;
						int num17 = 0;
						do
						{
							vector5 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num18 = 0; num18 < this.gc.objectRealList.Count; num18++)
							{
								if (this.gc.objectRealList[num18].objectName == "PowerBox" && Vector2.Distance(this.gc.objectRealList[num18].tr.position, vector5) < 28f)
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
							num17++;
						}
						while ((vector5 == Vector2.zero || Vector2.Distance(vector5, this.gc.playerAgent.tr.position) < 5f) && num17 < 100);
						if (vector5 != Vector2.zero)
						{
							ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(vector5, null, "PowerBox");
							if (this.gc.levelFeeling != "HarmAtIntervals")
							{
								int num19 = this.gc.Choose<int>(1, 2, new int[0]);
								for (int num20 = 0; num20 < num19; num20++)
								{
									Vector2 vector6 = Vector2.zero;
									do
									{
										vector6 = this.gc.tileInfo.FindLocationNearLocation(vector5, null, 1.28f, 2.56f, true, true);
										num17++;
									}
									while (vector6 == Vector2.zero && num17 < 300);
									string text2 = "Cop";
									if (this.gc.levelTheme == 4)
									{
										text2 = "Cop2";
									}
									Agent agent = this.gc.spawnerMain.SpawnAgent(vector6, null, text2);
									agent.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
									agent.guardingSomething = true;
								}
							}
						}
					}
				}
				bool flag3 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag3 = true;
				}
				if (flag3)
				{
					int num21 = global::UnityEngine.Random.Range(2, 6);
					Water water3 = null;
					for (int num22 = 0; num22 < this.gc.watersList.Count; num22++)
					{
						if (this.gc.watersList[num22].factory != null)
						{
							water3 = this.gc.watersList[num22];
						}
					}
					if (water3 != null)
					{
						for (int num23 = 0; num23 < num21; num23++)
						{
							Vector2 vector7 = Vector2.zero;
							int num24 = 0;
							do
							{
								vector7 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
								num24++;
							}
							while ((vector7 == Vector2.zero || Vector2.Distance(vector7, this.gc.playerAgent.tr.position) < 5f || Vector2.Distance(vector7, water3.tr.position) > 7f) && num24 < 300);
							if (vector7 != Vector2.zero)
							{
								ObjectReal objectReal3 = this.gc.spawnerMain.spawnObjectReal(vector7, null, "SlimeBarrel");
							}
						}
					}
				}
				bool flag4 = false;
				if (this.gc.levelTheme == 1 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag4 = true;
				}
				if (flag4 && this.gc.serverPlayer)
				{
					int num25 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num26 = 0; num26 < num25; num26++)
					{
						Vector2 vector8 = Vector2.zero;
						vector8 = this.gc.tileInfo.FindRandLocationGeneral();
						this.gc.tileInfo.SpillLiquidLarge(vector8, "Oil", false, 0);
					}
				}
				bool flag5 = true;
				if (flag5)
				{
					List<string> list3 = new List<string>();
					list3.Add("PawnShopMachine");
					list3.Add("AmmoDispenser");
					list3.Add("CloneMachine");
					list3.Add("CapsuleMachine");
					list3.Add("ATMMachine");
					if (!this.gc.arcadeMode)
					{
						list3.Add("LoadoutMachine");
					}
					for (int num27 = 0; num27 < this.gc.objectRealList.Count; num27++)
					{
						string objectName = this.gc.objectRealList[num27].objectName;
						if (objectName == "PawnShopMachine" || objectName == "AmmoDispenser" || objectName == "CloneMachine" || objectName == "CapsuleMachine" || objectName == "LoadoutMachine" || objectName == "ATMMachine")
						{
							list3.Remove(objectName);
						}
					}
					int count = list3.Count;
					List<int> list4 = new List<int>();
					for (int num28 = 0; num28 < count; num28++)
					{
						Vector2 vector9 = Vector2.zero;
						int num29 = 0;
						do
						{
							vector9 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
							if (vector9 != Vector2.zero)
							{
								TileData tileData2 = this.gc.tileInfo.GetTileData(vector9);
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
								if (list4.Contains(tileData2.chunkID))
								{
									vector9 = Vector2.zero;
								}
								if (this.gc.tileInfo.DestroyIfBetweenWalls(vector9))
								{
									vector9 = Vector2.zero;
								}
							}
							num29++;
						}
						while ((vector9 == Vector2.zero || Vector2.Distance(vector9, this.gc.playerAgent.tr.position) < 2f) && num29 < 100);
						if (vector9 != Vector2.zero)
						{
							string text3 = list3[global::UnityEngine.Random.Range(0, list3.Count)];
							ObjectReal objectReal4 = this.gc.spawnerMain.spawnObjectReal(vector9, null, text3);
							list3.Remove(text3);
							if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y + 0.64f)).owner != 0)
							{
								objectReal4.Networkdirection = "S";
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y - 0.64f)).owner != 0)
							{
								objectReal4.Networkdirection = "N";
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x + 0.64f, vector9.y)).owner != 0)
							{
								objectReal4.Networkdirection = "W";
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x - 0.64f, vector9.y)).owner != 0)
							{
								objectReal4.Networkdirection = "E";
							}
							string text4 = objectReal4.direction;
							if (text4 == "S" || !objectReal4.fourDirection)
							{
								text4 = string.Empty;
							}
							objectReal4.ChangeSprite(text3 + text4);
							objectReal4.NetworkstartingObjectSprite = text3 + text4;
							objectReal4.ShiftTowardWalls(objectReal4.direction);
							TileData tileData3 = this.gc.tileInfo.GetTileData(vector9);
							list4.Add(tileData3.chunkID);
							if (num28 < count - 1 && list3.Count != 0)
							{
								string text5 = string.Empty;
								Vector2 zero2 = Vector2.zero;
								Vector2 zero3 = Vector2.zero;
								if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y + 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector9.x + 1.28f, vector9.y);
									zero3 = new Vector2(vector9.x - 1.28f, vector9.y);
									text5 = "N";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y - 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector9.x + 1.28f, vector9.y);
									zero3 = new Vector2(vector9.x - 1.28f, vector9.y);
									text5 = "S";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x + 0.64f, vector9.y)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector9.x, vector9.y + 1.28f);
									zero3 = new Vector2(vector9.x, vector9.y - 1.28f);
									text5 = "E";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x - 0.64f, vector9.y)).wallMaterial != wallMaterialType.None)
								{
									zero2 = new Vector2(vector9.x, vector9.y + 1.28f);
									zero3 = new Vector2(vector9.x, vector9.y - 1.28f);
									text5 = "W";
								}
								TileData tileData4 = this.gc.tileInfo.GetTileData(zero2);
								bool flag6 = true;
								if ((this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial == wallMaterialType.None && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial == wallMaterialType.None && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial != wallMaterialType.None && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial == wallMaterialType.None && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial == wallMaterialType.None && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial != wallMaterialType.None && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "W"))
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
									text3 = list3[global::UnityEngine.Random.Range(0, list3.Count)];
									ObjectReal objectReal5 = this.gc.spawnerMain.spawnObjectReal(zero2, null, text3);
									list3.Remove(text3);
									objectReal5.Networkdirection = objectReal4.direction;
									text4 = objectReal5.direction;
									if (text4 == "S" || !objectReal5.fourDirection)
									{
										text4 = string.Empty;
									}
									objectReal5.ChangeSprite(text3 + text4);
									objectReal5.NetworkstartingObjectSprite = text3 + text4;
									objectReal5.ShiftTowardWalls(objectReal5.direction);
									num28++;
								}
								else
								{
									tileData4 = this.gc.tileInfo.GetTileData(zero3);
									flag6 = true;
									if ((this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y + 0.64f)).wallMaterial == wallMaterialType.None && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y)).wallMaterial == wallMaterialType.None && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y)).wallMaterial != wallMaterialType.None && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y - 0.64f)).wallMaterial == wallMaterialType.None && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y)).wallMaterial == wallMaterialType.None && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y)).wallMaterial != wallMaterialType.None && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y + 0.64f)).wallMaterial != wallMaterialType.None && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y - 0.64f)).wallMaterial != wallMaterialType.None && text5 == "W"))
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
										text3 = list3[global::UnityEngine.Random.Range(0, list3.Count)];
										ObjectReal objectReal6 = this.gc.spawnerMain.spawnObjectReal(zero3, null, text3);
										list3.Remove(text3);
										objectReal6.Networkdirection = objectReal4.direction;
										text4 = objectReal6.direction;
										if (text4 == "S" || !objectReal6.fourDirection)
										{
											text4 = string.Empty;
										}
										objectReal6.ChangeSprite(text3 + text4);
										objectReal6.NetworkstartingObjectSprite = text3 + text4;
										objectReal6.ShiftTowardWalls(objectReal6.direction);
										num28++;
									}
								}
							}
						}
					}
				}
				bool flag7 = true;
				if (flag7)
				{
					int num30 = (int)((float)global::UnityEngine.Random.Range(6, 12) * this.levelSizeModifier);
					List<int> list5 = new List<int>();
					for (int num31 = 0; num31 < num30; num31++)
					{
						Vector2 vector10 = Vector2.zero;
						int num32 = 0;
						do
						{
							vector10 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
							if (vector10 != Vector2.zero)
							{
								TileData tileData5 = this.gc.tileInfo.GetTileData(vector10);
								if (this.gc.tileInfo.GetTileData(new Vector2(vector10.x, vector10.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector10.x + 0.64f, vector10.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector10.x, vector10.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector10.x - 0.64f, vector10.y)).owner == 0)
								{
									vector10 = Vector2.zero;
								}
								if (!this.gc.tileInfo.IsOverlapping(new Vector2(vector10.x, vector10.y + 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector10.x, vector10.y - 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector10.x + 0.64f, vector10.y), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector10.x - 0.64f, vector10.y), "Wall"))
								{
									vector10 = Vector2.zero;
								}
								if (this.gc.tileInfo.IsOverlapping(vector10, "ObjectRealSprite", 0.64f))
								{
									vector10 = Vector2.zero;
								}
								if (list5.Contains(tileData5.chunkID))
								{
									vector10 = Vector2.zero;
								}
								if (this.gc.tileInfo.DestroyIfBetweenWalls(vector10))
								{
									vector10 = Vector2.zero;
								}
							}
							num32++;
						}
						while ((vector10 == Vector2.zero || Vector2.Distance(vector10, this.gc.playerAgent.tr.position) < 5f) && num32 < 100);
						if (vector10 != Vector2.zero)
						{
							ObjectReal objectReal7 = this.gc.spawnerMain.spawnObjectReal(vector10, null, "TrashCan");
							objectReal7.ShiftTowardWalls();
							TileData tileData6 = this.gc.tileInfo.GetTileData(vector10);
							list5.Add(tileData6.chunkID);
							bool flag8 = true;
							if (num31 < num30 - 1 && this.gc.percentChance(25) && flag8)
							{
								string text6 = string.Empty;
								Vector2 zero4 = Vector2.zero;
								Vector2 zero5 = Vector2.zero;
								if (this.gc.tileInfo.GetTileData(new Vector2(vector10.x, vector10.y + 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(vector10.x + 1.28f, vector10.y);
									zero5 = new Vector2(vector10.x - 1.28f, vector10.y);
									text6 = "N";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector10.x, vector10.y - 0.64f)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(vector10.x + 1.28f, vector10.y);
									zero5 = new Vector2(vector10.x - 1.28f, vector10.y);
									text6 = "S";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector10.x + 0.64f, vector10.y)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(vector10.x, vector10.y + 1.28f);
									zero5 = new Vector2(vector10.x, vector10.y - 1.28f);
									text6 = "E";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector10.x - 0.64f, vector10.y)).wallMaterial != wallMaterialType.None)
								{
									zero4 = new Vector2(vector10.x, vector10.y + 1.28f);
									zero5 = new Vector2(vector10.x, vector10.y - 1.28f);
									text6 = "W";
								}
								TileData tileData7 = this.gc.tileInfo.GetTileData(zero4);
								bool flag9 = true;
								if ((this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y + 0.64f)).wallMaterial == wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y)).wallMaterial == wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y - 0.64f)).wallMaterial == wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y)).wallMaterial == wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y)).wallMaterial != wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "W"))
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
									ObjectReal objectReal8 = this.gc.spawnerMain.spawnObjectReal(zero4, null, "TrashCan");
									objectReal8.ShiftTowardWalls();
									num31++;
								}
								else
								{
									tileData7 = this.gc.tileInfo.GetTileData(zero5);
									flag9 = true;
									if ((this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y + 0.64f)).wallMaterial == wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y)).wallMaterial == wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y - 0.64f)).wallMaterial == wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y)).wallMaterial == wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y)).wallMaterial != wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "W"))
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
										ObjectReal objectReal9 = this.gc.spawnerMain.spawnObjectReal(zero5, null, "TrashCan");
										objectReal9.ShiftTowardWalls();
										num31++;
									}
								}
							}
						}
					}
				}
				bool flag10 = false;
				if (this.gc.levelTheme == 2)
				{
					flag10 = true;
				}
				if (this.gc.levelFeeling == "HarmAtIntervals" || this.gc.levelFeeling == "Lockdown")
				{
					flag10 = false;
				}
				if (flag10)
				{
					int num33 = 2;
					for (int num34 = 0; num34 < num33; num34++)
					{
						Vector2 vector11 = Vector2.zero;
						int num35 = 0;
						do
						{
							vector11 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num36 = 0; num36 < this.gc.objectRealList.Count; num36++)
							{
								if (this.gc.objectRealList[num36].objectName == "VendorCart" && Vector2.Distance(this.gc.objectRealList[num36].tr.position, vector11) < 28f)
								{
									vector11 = Vector2.zero;
								}
							}
							if (vector11 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector11))
								{
									vector11 = Vector2.zero;
								}
								if (this.gc.tileInfo.WaterNearby2(vector11))
								{
									vector11 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector11))
								{
									vector11 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector11))
								{
									vector11 = Vector2.zero;
								}
							}
							num35++;
						}
						while ((vector11 == Vector2.zero || Vector2.Distance(vector11, this.gc.playerAgent.tr.position) < 5f) && num35 < 100);
						if (vector11 != Vector2.zero)
						{
							ObjectReal objectReal10 = this.gc.spawnerMain.spawnObjectReal(vector11, null, "VendorCart");
							Vector2 vector12 = Vector2.zero;
							int num37 = 0;
							do
							{
								vector12 = this.gc.tileInfo.FindLocationNearLocation(vector11, null, 0.64f, 1.28f, true, true);
								num37++;
							}
							while (vector12 == Vector2.zero && num37 < 500);
							if (num37 >= 500 && vector12 == Vector2.zero)
							{
								objectReal10.RemoveMe();
							}
							else
							{
								string text7 = "Shopkeeper";
								if (num34 == 1)
								{
									text7 = "Bartender";
								}
								Agent agent2 = this.gc.spawnerMain.SpawnAgent(vector12, null, text7);
								agent2.SetDefaultGoal("Guard");
								agent2.startingAngle = 270;
								objectReal10.Networkowner = agent2.UID + 1000;
								agent2.ownerID = agent2.UID + 1000;
							}
						}
					}
				}
				bool flag11 = false;
				if (this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || this.hasLockdownWalls || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(20)))
				{
					flag11 = true;
				}
				if (flag11)
				{
					if (this.gc.levelTheme == 4)
					{
						for (int num38 = 0; num38 < this.gc.tileInfo.lockdownZones.Count; num38++)
						{
							Vector2 vector13 = Vector2.zero;
							int num39 = 0;
							do
							{
								vector13 = this.gc.tileInfo.FindRandLocationGeneral(2f);
								for (int num40 = 0; num40 < this.gc.objectRealList.Count; num40++)
								{
									if (this.gc.objectRealList[num40].objectName == "PoliceBox" && Vector2.Distance(this.gc.objectRealList[num40].tr.position, vector13) < 14f)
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
									if (this.gc.tileInfo.GetTileData(vector13).lockdownZone != this.gc.tileInfo.lockdownZones[num38])
									{
										vector13 = Vector2.zero;
									}
								}
								num39++;
							}
							while ((vector13 == Vector2.zero || Vector2.Distance(vector13, this.gc.playerAgent.tr.position) < 5f) && num39 < 500);
							if (vector13 != Vector2.zero)
							{
								ObjectReal objectReal11 = this.gc.spawnerMain.spawnObjectReal(vector13, null, "PoliceBox");
							}
						}
					}
					else
					{
						int num41 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						for (int num42 = 0; num42 < num41; num42++)
						{
							Vector2 vector14 = Vector2.zero;
							int num43 = 0;
							do
							{
								vector14 = this.gc.tileInfo.FindRandLocationGeneral(2f);
								for (int num44 = 0; num44 < this.gc.objectRealList.Count; num44++)
								{
									if (this.gc.objectRealList[num44].objectName == "PoliceBox" && Vector2.Distance(this.gc.objectRealList[num44].tr.position, vector14) < 14f)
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
								num43++;
							}
							while ((vector14 == Vector2.zero || Vector2.Distance(vector14, this.gc.playerAgent.tr.position) < 5f) && num43 < 100);
							if (vector14 != Vector2.zero)
							{
								ObjectReal objectReal12 = this.gc.spawnerMain.spawnObjectReal(vector14, null, "PoliceBox");
							}
						}
					}
				}
				bool flag12 = false;
				if (this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || flag11)
				{
					flag12 = true;
				}
				if (flag12)
				{
					int num45 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num46 = 0; num46 < num45; num46++)
					{
						Vector2 vector15 = Vector2.zero;
						int num47 = 0;
						do
						{
							vector15 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num48 = 0; num48 < this.gc.objectRealList.Count; num48++)
							{
								if (this.gc.objectRealList[num48].objectName == "AlarmButton" && Vector2.Distance(this.gc.objectRealList[num48].tr.position, vector15) < 14f)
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
							num47++;
						}
						while ((vector15 == Vector2.zero || Vector2.Distance(vector15, this.gc.playerAgent.tr.position) < 5f) && num47 < 100);
						if (vector15 != Vector2.zero)
						{
							ObjectReal objectReal13 = this.gc.spawnerMain.spawnObjectReal(vector15, null, "AlarmButton");
						}
					}
				}
				bool flag13 = false;
				if (this.gc.levelFeeling == "WarZone")
				{
					flag13 = true;
				}
				if (flag13)
				{
					int num49 = (int)((float)global::UnityEngine.Random.Range(4, 8) * this.levelSizeModifier);
					for (int num50 = 0; num50 < num49; num50++)
					{
						Vector2 vector16 = Vector2.zero;
						int num51 = 0;
						do
						{
							vector16 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num52 = 0; num52 < this.gc.objectRealList.Count; num52++)
							{
								if (this.gc.objectRealList[num52].objectName == "Manhole" && Vector2.Distance(this.gc.objectRealList[num52].tr.position, vector16) < 14f)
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
							num51++;
						}
						while ((vector16 == Vector2.zero || Vector2.Distance(vector16, this.gc.elevatorDown.tr.position) < 20f || Vector2.Distance(vector16, this.gc.elevatorUp.tr.position) < 20f) && num51 < 100);
						if (vector16 != Vector2.zero && Vector2.Distance(vector16, this.gc.elevatorDown.tr.position) >= 20f && Vector2.Distance(vector16, this.gc.elevatorUp.tr.position) >= 20f)
						{
							ObjectReal objectReal14 = this.gc.spawnerMain.spawnObjectReal(vector16, null, "Manhole");
						}
					}
				}
				bool flag14 = false;
				if ((this.gc.levelTheme == 3 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && !flag13)
				{
					flag14 = true;
				}
				if (flag14)
				{
					int num53 = (int)((float)global::UnityEngine.Random.Range(8, 12) * this.levelSizeModifier);
					for (int num54 = 0; num54 < num53; num54++)
					{
						Vector2 vector17 = Vector2.zero;
						int num55 = 0;
						do
						{
							vector17 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num56 = 0; num56 < this.gc.objectRealList.Count; num56++)
							{
								if (this.gc.objectRealList[num56].objectName == "Manhole" && Vector2.Distance(this.gc.objectRealList[num56].tr.position, vector17) < 14f)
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
							num55++;
						}
						while ((vector17 == Vector2.zero || Vector2.Distance(vector17, this.gc.playerAgent.tr.position) < 5f) && num55 < 100);
						if (vector17 != Vector2.zero && Vector2.Distance(vector17, this.gc.playerAgent.tr.position) >= 5f)
						{
							ObjectReal objectReal15 = this.gc.spawnerMain.spawnObjectReal(vector17, null, "Manhole");
						}
					}
					int num57 = (int)((float)global::UnityEngine.Random.Range(2, 4) * this.levelSizeModifier);
					List<Manhole> list6 = new List<Manhole>();
					for (int num58 = 0; num58 < this.gc.objectRealList.Count; num58++)
					{
						if (this.gc.objectRealList[num58].objectName == "Manhole")
						{
							list6.Add((Manhole)this.gc.objectRealList[num58]);
						}
					}
					if (list6.Count > 0)
					{
						for (int num59 = 0; num59 < num57; num59++)
						{
							int num60 = 0;
							Manhole manhole;
							bool flag15;
							do
							{
								manhole = list6[global::UnityEngine.Random.Range(0, list6.Count)];
								flag15 = true;
								for (int num61 = 0; num61 < this.gc.agentList.Count; num61++)
								{
									if (this.gc.agentList[num61].objectMultExtra.hidden && Vector2.Distance(manhole.tr.position, this.gc.agentList[num61].tr.position) < 10f)
									{
										num60++;
										flag15 = false;
									}
								}
							}
							while (num60 < 50 && !flag15);
							if (flag15)
							{
								string text8 = this.gc.Choose<string>("Thief", "Thief", new string[] { "Thief", "Cannibal" });
								Agent agent3 = this.gc.spawnerMain.SpawnAgent(manhole.tr.position, manhole, text8);
								agent3.SetDefaultGoal("Idle");
								agent3.statusEffects.BecomeHidden(manhole);
								agent3.objectMult.NetworkmustBeGuilty = true;
							}
						}
					}
				}
				bool flag16 = false;
				if (this.gc.levelTheme == 1 || this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag16 = true;
				}
				if (flag16)
				{
					int num62 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num63 = 0; num63 < num62; num63++)
					{
						Vector2 vector18 = Vector2.zero;
						int num64 = 0;
						do
						{
							vector18 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num65 = 0; num65 < this.gc.objectRealList.Count; num65++)
							{
								if (this.gc.objectRealList[num65].objectName == "FireHydrant" && Vector2.Distance(this.gc.objectRealList[num65].tr.position, vector18) < 14f)
								{
									vector18 = Vector2.zero;
								}
							}
							if (vector18 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector18))
								{
									vector18 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector18))
								{
									vector18 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector18))
								{
									vector18 = Vector2.zero;
								}
							}
							num64++;
						}
						while ((vector18 == Vector2.zero || Vector2.Distance(vector18, this.gc.playerAgent.tr.position) < 5f) && num64 < 100);
						if (vector18 != Vector2.zero)
						{
							ObjectReal objectReal16 = this.gc.spawnerMain.spawnObjectReal(vector18, null, "FireHydrant");
						}
					}
				}
				bool flag17 = false;
				if (this.gc.levelTheme == 1)
				{
					flag17 = true;
				}
				if (flag17 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					int num66 = (int)((float)global::UnityEngine.Random.Range(11, 16) * this.levelSizeModifier);
					for (int num67 = 0; num67 < num66; num67++)
					{
						Vector2 vector19 = Vector2.zero;
						int num68 = 0;
						do
						{
							vector19 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							num68++;
						}
						while ((vector19 == Vector2.zero || Vector2.Distance(vector19, this.gc.playerAgent.tr.position) < 5f) && num68 < 100);
						string text9 = this.gc.Choose<string>("ExplodingBarrel", "SlimeBarrel", new string[0]);
						if (vector19 != Vector2.zero)
						{
							ObjectReal objectReal17 = this.gc.spawnerMain.spawnObjectReal(vector19, null, text9);
						}
					}
				}
				bool flag18 = false;
				if (this.gc.levelTheme == 0 || this.gc.levelTheme == 1 || this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag18 = true;
				}
				if (flag18)
				{
					int num69 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num70 = 0; num70 < num69; num70++)
					{
						Vector2 vector20 = Vector2.zero;
						int num71 = 0;
						do
						{
							vector20 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							if (vector20 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector20))
								{
									vector20 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector20))
								{
									vector20 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector20))
								{
									vector20 = Vector2.zero;
								}
							}
							num71++;
						}
						while ((vector20 == Vector2.zero || Vector2.Distance(vector20, this.gc.playerAgent.tr.position) < 5f) && num71 < 100);
						if (vector20 != Vector2.zero)
						{
							ObjectReal objectReal18 = this.gc.spawnerMain.spawnObjectReal(vector20, null, "FlamingBarrel");
						}
					}
				}
				if (this.hasFlameGrates)
				{
					int num72 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num73 = 0; num73 < num72; num73++)
					{
						Vector2 vector21 = Vector2.zero;
						int num74 = 0;
						bool flag19;
						do
						{
							vector21 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							num74++;
							flag19 = false;
							if (vector21 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector3(vector21.x, vector21.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector21.x, vector21.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector21.x, vector21.y - 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector21.x + 0.64f, vector21.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector21.x - 0.64f, vector21.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector21.x + 0.64f, vector21.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector21.x + 0.64f, vector21.y - 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector21.x - 0.64f, vector21.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector21.x - 0.64f, vector21.y - 0.64f, 0f)).spillOil))
							{
								flag19 = true;
							}
							TileData tileData8 = this.gc.tileInfo.GetTileData(vector21);
						}
						while ((vector21 == Vector2.zero || Vector2.Distance(vector21, this.gc.playerAgent.tr.position) < 7f || flag19) && num74 < 100);
						num74 = 0;
						if (vector21 == Vector2.zero)
						{
							do
							{
								vector21 = this.gc.tileInfo.FindRandLocationGeneral();
								num74++;
							}
							while ((vector21 == Vector2.zero || Vector2.Distance(vector21, this.gc.playerAgent.tr.position) < 5f) && num74 < 50);
						}
						if (vector21 != Vector2.zero)
						{
							ObjectReal objectReal19 = this.gc.spawnerMain.spawnObjectReal(vector21, null, "FlameGrate");
						}
					}
				}
				bool flag20 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag20 = true;
				}
				if (flag20)
				{
					int num75 = (int)((float)global::UnityEngine.Random.Range(3, 5) * this.levelSizeModifier);
					for (int num76 = 0; num76 < num75; num76++)
					{
						Vector2 vector22 = Vector2.zero;
						int num77 = 0;
						do
						{
							vector22 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num78 = 0; num78 < this.gc.objectRealList.Count; num78++)
							{
								if (this.gc.objectRealList[num78].objectName == "Barbecue" && Vector2.Distance(this.gc.objectRealList[num78].tr.position, vector22) < 14f)
								{
									vector22 = Vector2.zero;
								}
							}
							num77++;
						}
						while ((vector22 == Vector2.zero || Vector2.Distance(vector22, this.gc.playerAgent.tr.position) < 5f) && num77 < 100);
						if (vector22 != Vector2.zero)
						{
							ObjectReal objectReal20 = this.gc.spawnerMain.spawnObjectReal(vector22, null, "Barbecue");
						}
					}
				}
				bool flag21 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag21 = true;
				}
				if (flag21)
				{
					int num79 = 1;
					for (int num80 = 0; num80 < num79; num80++)
					{
						Vector2 vector23 = Vector2.zero;
						int num81 = 0;
						do
						{
							vector23 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num82 = 0; num82 < this.gc.objectRealList.Count; num82++)
							{
								if (this.gc.objectRealList[num82].objectName == "Fountain" && Vector2.Distance(this.gc.objectRealList[num82].tr.position, vector23) < 14f)
								{
									vector23 = Vector2.zero;
								}
							}
							num81++;
						}
						while ((vector23 == Vector2.zero || Vector2.Distance(vector23, this.gc.playerAgent.tr.position) < 5f) && num81 < 100);
						if (vector23 != Vector2.zero)
						{
							ObjectReal objectReal21 = this.gc.spawnerMain.spawnObjectReal(vector23, null, "Fountain");
						}
					}
				}
				bool flag22 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag22 = true;
				}
				if (flag22)
				{
					int num83 = (int)((float)global::UnityEngine.Random.Range(30, 40) * this.levelSizeModifier);
					for (int num84 = 0; num84 < num83; num84++)
					{
						Vector2 vector24 = Vector2.zero;
						int num85 = 0;
						do
						{
							vector24 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							num85++;
						}
						while ((vector24 == Vector2.zero || Vector2.Distance(vector24, this.gc.playerAgent.tr.position) < 5f) && num85 < 100);
						if (vector24 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector2(vector24.x, vector24.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x + 0.64f, vector24.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x + 0.64f, vector24.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x + 0.64f, vector24.y)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x, vector24.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x - 0.64f, vector24.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x - 0.64f, vector24.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector24.x - 0.64f, vector24.y)).lake))
						{
							vector24 = Vector2.zero;
						}
						if (vector24 != Vector2.zero)
						{
							ObjectReal objectReal22 = this.gc.spawnerMain.spawnObjectReal(vector24, null, "Tree");
						}
					}
				}
				bool flag23 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag23 = true;
				}
				if (flag23)
				{
					int num86 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int num87 = 0; num87 < num86; num87++)
					{
						Vector2 vector25 = Vector2.zero;
						int num88 = 0;
						do
						{
							vector25 = this.gc.tileInfo.FindRandLocationGeneral(1.28f);
							num88++;
						}
						while ((vector25 == Vector2.zero || Vector2.Distance(vector25, this.gc.playerAgent.tr.position) < 5f) && num88 < 100);
						if (vector25 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector2(vector25.x, vector25.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector25.x + 0.64f, vector25.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector25.x + 0.64f, vector25.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector25.x + 0.64f, vector25.y)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector25.x, vector25.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector25.x - 0.64f, vector25.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector25.x - 0.64f, vector25.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector25.x - 0.64f, vector25.y)).lake))
						{
							vector25 = Vector2.zero;
						}
						if (vector25 != Vector2.zero)
						{
							ObjectReal objectReal23 = this.gc.spawnerMain.spawnObjectReal(vector25, null, "Boulder");
						}
					}
					num86 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int num89 = 0; num89 < num86; num89++)
					{
						Vector2 vector26 = Vector2.zero;
						int num90 = 0;
						do
						{
							vector26 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							num90++;
						}
						while ((vector26 == Vector2.zero || Vector2.Distance(vector26, this.gc.playerAgent.tr.position) < 5f) && num90 < 100);
						if (vector26 != Vector2.zero)
						{
							ObjectReal objectReal24 = this.gc.spawnerMain.spawnObjectReal(vector26, null, "BoulderSmall");
						}
					}
				}
				bool flag24 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag24 = true;
				}
				if (flag24)
				{
					global::UnityEngine.Random.InitState(this.randomSeedNum);
					int num91 = (int)((float)global::UnityEngine.Random.Range(20, 30) * this.levelSizeModifier);
					for (int num92 = 0; num92 < num91; num92++)
					{
						Vector2 vector27 = Vector2.zero;
						int num93 = 0;
						do
						{
							vector27 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							for (int num94 = 0; num94 < this.gc.objectRealList.Count; num94++)
							{
								if (this.gc.objectRealList[num94].objectName == "VendorCart" && Vector2.Distance(this.gc.objectRealList[num94].tr.position, vector27) < 4f)
								{
									vector27 = Vector2.zero;
								}
							}
							num93++;
						}
						while ((vector27 == Vector2.zero || Vector2.Distance(vector27, this.gc.playerAgent.tr.position) < 5f) && num93 < 100);
						num93 = 0;
						if (vector27 == Vector2.zero)
						{
							do
							{
								vector27 = this.gc.tileInfo.FindRandLocationGeneral();
								num93++;
							}
							while ((vector27 == Vector2.zero || Vector2.Distance(vector27, this.gc.playerAgent.tr.position) < 5f) && num93 < 50);
						}
						if (vector27 != Vector2.zero)
						{
							this.gc.tileInfo.CreateBushCluster(vector27, 0);
						}
					}
					int num95 = (int)((float)global::UnityEngine.Random.Range(4, 6) * this.levelSizeModifier);
					List<Bush> list7 = new List<Bush>();
					for (int num96 = 0; num96 < this.gc.objectRealList.Count; num96++)
					{
						if (this.gc.objectRealList[num96].objectName == "Bush")
						{
							list7.Add((Bush)this.gc.objectRealList[num96]);
						}
					}
					for (int num97 = 0; num97 < num95; num97++)
					{
						int num98 = 0;
						Bush bush;
						bool flag25;
						do
						{
							bush = list7[global::UnityEngine.Random.Range(0, list7.Count)];
							flag25 = true;
							for (int num99 = 0; num99 < this.gc.agentList.Count; num99++)
							{
								if (this.gc.agentList[num99].objectMultExtra.hidden && Vector2.Distance(bush.tr.position, this.gc.agentList[num99].tr.position) < 10f)
								{
									num98++;
									flag25 = false;
								}
							}
						}
						while (num98 < 50 && !flag25);
						if (flag25)
						{
							Agent agent4 = this.gc.spawnerMain.SpawnAgent(bush.tr.position, bush, "Cannibal");
							agent4.SetDefaultGoal("Idle");
							agent4.statusEffects.BecomeHidden(null);
						}
					}
				}
				bool flag26 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag26 = true;
				}
				if (flag26)
				{
					if (this.gc.levelTheme == 2)
					{
						for (int num100 = 0; num100 < this.levelChunks.Count; num100++)
						{
							if (this.levelChunks[num100].description == "MilitaryOutpost")
							{
								int num101 = global::UnityEngine.Random.Range(5, 10);
								for (int num102 = 0; num102 < num101; num102++)
								{
									Vector2 vector28 = Vector2.zero;
									int num103 = 0;
									do
									{
										vector28 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
										num103++;
										if (((vector28.x <= this.levelChunks[num100].chunkEdgeE || vector28.x >= this.levelChunks[num100].chunkEdgeE + this.chunkSize) && (vector28.x >= this.levelChunks[num100].chunkEdgeW || vector28.x <= this.levelChunks[num100].chunkEdgeW - this.chunkSize)) || vector28.y <= this.levelChunks[num100].chunkEdgeS - this.chunkSize || vector28.y >= this.levelChunks[num100].chunkEdgeN + this.chunkSize)
										{
											if (((vector28.y <= this.levelChunks[num100].chunkEdgeN || vector28.y >= this.levelChunks[num100].chunkEdgeN + this.chunkSize) && (vector28.y >= this.levelChunks[num100].chunkEdgeS || vector28.y <= this.levelChunks[num100].chunkEdgeS - this.chunkSize)) || vector28.x <= this.levelChunks[num100].chunkEdgeW - this.chunkSize || vector28.x >= this.levelChunks[num100].chunkEdgeE + this.chunkSize)
											{
												vector28 = Vector2.zero;
											}
										}
										for (int num104 = 0; num104 < this.gc.objectRealList.Count; num104++)
										{
											if (this.gc.objectRealList[num104].objectName == "Mine" && Vector2.Distance(this.gc.objectRealList[num104].tr.position, vector28) < 1.92f)
											{
												vector28 = Vector2.zero;
											}
										}
									}
									while ((vector28 == Vector2.zero || Vector2.Distance(vector28, this.gc.playerAgent.tr.position) < 5f) && num103 < 100);
									if (vector28 != Vector2.zero)
									{
										ObjectReal objectReal25 = this.gc.spawnerMain.spawnObjectReal(vector28, null, "Mine");
									}
								}
							}
						}
					}
					else
					{
						int num105 = (int)((float)global::UnityEngine.Random.Range(5, 10) * this.levelSizeModifier);
						for (int num106 = 0; num106 < num105; num106++)
						{
							Vector2 vector29 = Vector2.zero;
							int num107 = 0;
							do
							{
								vector29 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
								for (int num108 = 0; num108 < this.gc.objectRealList.Count; num108++)
								{
									if (this.gc.objectRealList[num108].objectName == "Mine" && Vector2.Distance(this.gc.objectRealList[num108].tr.position, vector29) < 1.92f)
									{
										vector29 = Vector2.zero;
									}
								}
								num107++;
							}
							while ((vector29 == Vector2.zero || Vector2.Distance(vector29, this.gc.playerAgent.tr.position) < 5f) && num107 < 100);
							if (vector29 != Vector2.zero)
							{
								ObjectReal objectReal26 = this.gc.spawnerMain.spawnObjectReal(vector29, null, "Mine");
							}
						}
					}
				}
				bool flag27 = false;
				if (this.gc.levelTheme == 2 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
				{
					flag27 = true;
				}
				if (flag27)
				{
					int num109 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int num110 = 0; num110 < num109; num110++)
					{
						Vector2 vector30 = Vector2.zero;
						int num111 = 0;
						do
						{
							vector30 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							for (int num112 = 0; num112 < this.gc.itemList.Count; num112++)
							{
								if (this.gc.itemList[num112].objectName == "BearTrapPark" && Vector2.Distance(this.gc.itemList[num112].tr.position, vector30) < 4f)
								{
									vector30 = Vector2.zero;
								}
							}
							num111++;
						}
						while ((vector30 == Vector2.zero || Vector2.Distance(vector30, this.gc.playerAgent.tr.position) < 5f) && num111 < 100);
						if (vector30 != Vector2.zero)
						{
							Item item = this.gc.spawnerMain.SpawnItem(vector30, "BearTrapPark");
							item.Networkinteractable = false;
							item.SetCantPickUp(true);
							item.Networkdangerous = true;
							item.danger = this.gc.spawnerMain.SpawnDanger(item, "Major", "Normal");
							item.danger.noFlee = true;
							item.dangerPenaltyAmount = 100000;
							item.danger.avoidInCombat = false;
							this.gc.objectModifyEnvironmentList.Add(item);
							this.gc.tileInfo.GetTileData(vector30).dangerousToWalk = true;
						}
					}
				}
				bool flag28 = true;
				if (flag28)
				{
					int num113 = (int)((float)global::UnityEngine.Random.Range(18, 22) * this.levelSizeModifier);
					List<int> list8 = new List<int>();
					for (int num114 = 0; num114 < num113; num114++)
					{
						Vector2 vector31 = Vector2.zero;
						int num115 = 0;
						do
						{
							vector31 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							if (vector31 != Vector2.zero)
							{
								TileData tileData9 = this.gc.tileInfo.GetTileData(vector31);
								int num116 = 0;
								for (int num117 = 0; num117 < list8.Count; num117++)
								{
									if (list8[num117] == tileData9.chunkID)
									{
										num116++;
									}
								}
								if (num116 >= 3)
								{
									vector31 = Vector2.zero;
								}
							}
							if (vector31 != Vector2.zero)
							{
								if (this.gc.tileInfo.WaterNearby(vector31))
								{
									vector31 = Vector2.zero;
								}
								if (this.gc.tileInfo.IceNearby(vector31))
								{
									vector31 = Vector2.zero;
								}
								if (this.gc.tileInfo.BridgeNearby(vector31))
								{
									vector31 = Vector2.zero;
								}
							}
							num115++;
						}
						while ((vector31 == Vector2.zero || Vector2.Distance(vector31, this.gc.playerAgent.tr.position) < 5f) && num115 < 100);
						if (vector31 != Vector2.zero)
						{
							ObjectReal objectReal27 = this.gc.spawnerMain.spawnObjectReal(vector31, null, "Lamp");
							TileData tileData10 = this.gc.tileInfo.GetTileData(vector31);
							list8.Add(tileData10.chunkID);
						}
					}
				}
				if (this.gc.levelFeeling != "HarmAtIntervals")
				{
					bool flag29 = true;
					if (this.gc.sessionDataBig.curLevel >= 1)
					{
						flag29 = true;
					}
					if (flag29 && this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown")
					{
						int num118 = (int)((float)global::UnityEngine.Random.Range(16, 20) * this.levelSizeModifier);
						for (int num119 = 0; num119 < num118; num119++)
						{
							Vector2 vector32 = Vector2.zero;
							int num120 = 0;
							do
							{
								vector32 = this.gc.tileInfo.FindRandLocationGeneral();
								num120++;
							}
							while ((vector32 == Vector2.zero || Vector2.Distance(vector32, this.gc.playerAgent.tr.position) < 10f) && num120 < 300);
							string text10 = "Hobo";
							if (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))
							{
								text10 = this.gc.Choose<string>("Hobo", "Worker", new string[]
								{
									this.gc.rnd.RandomSelect("ParkAgent", "Agents"),
									"UpperCruster"
								});
							}
							else
							{
								if (this.gc.levelTheme == 0 && flag11)
								{
									if (this.gc.percentChance(10))
									{
										text10 = "Firefighter";
									}
									else
									{
										text10 = this.gc.Choose<string>("Hobo", "UpperCruster", new string[0]);
									}
								}
								if (this.gc.levelTheme == 1)
								{
									if (this.gc.percentChance(10))
									{
										text10 = "Firefighter";
									}
									else if (flag11)
									{
										text10 = this.gc.Choose<string>("Hobo", "Worker", new string[] { "UpperCruster" });
									}
									else
									{
										text10 = this.gc.Choose<string>("Hobo", "Worker", new string[0]);
									}
								}
								if (this.gc.levelTheme == 2)
								{
									if (flag11)
									{
										this.gc.Choose<string>(this.gc.rnd.RandomSelect("ParkAgent", "Agents"), "UpperCruster", new string[0]);
									}
									else
									{
										text10 = this.gc.rnd.RandomSelect("ParkAgent", "Agents");
									}
								}
								if (this.gc.levelTheme == 3)
								{
									if (this.gc.percentChance(10))
									{
										text10 = "Firefighter";
									}
									else
									{
										text10 = this.gc.Choose<string>("Hobo", "UpperCruster", new string[] { "UpperCruster" });
									}
								}
								if (this.gc.levelTheme == 4)
								{
									if (this.gc.percentChance(10))
									{
										text10 = "Firefighter";
									}
									else
									{
										text10 = this.gc.Choose<string>("UpperCruster", "UpperCruster", new string[0]);
									}
								}
							}
							Agent agent5 = this.gc.spawnerMain.SpawnAgent(vector32, null, text10);
							agent5.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
							if (text10 == "UpperCruster" && this.gc.percentChance(20))
							{
								vector32 = Vector2.zero;
								num120 = 0;
								do
								{
									vector32 = this.gc.tileInfo.FindLocationNearLocation(agent5.tr.position, null, 0.32f, 1.28f, true, true);
									num120++;
								}
								while (vector32 == Vector2.zero && num120 < 300);
								text10 = "Slave";
								Agent agent6 = this.gc.spawnerMain.SpawnAgent(vector32, null, text10);
								agent6.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent6.relationships.SetRelInitial(agent5, "Submissive");
								agent5.relationships.SetRelInitial(agent6, "Aligned");
								agent6.slaveOwners.Add(agent5);
								Agent.gangCount++;
								agent5.gang = Agent.gangCount;
								agent6.gang = Agent.gangCount;
								agent6.modLeashes = 0;
								agent5.gangMembers.Add(agent6);
								agent6.gangMembers.Add(agent5);
								agent6.SetDefaultGoal("WanderFar");
							}
						}
					}
					bool flag30 = false;
					if ((this.gc.levelTheme == 3 || this.gc.levelTheme == 4 || (this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33))) && this.gc.percentChance(33))
					{
						flag30 = true;
					}
					if (flag30 && this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown")
					{
						int num121 = 1;
						for (int num122 = 0; num122 < num121; num122++)
						{
							Vector2 vector33 = Vector2.zero;
							int num123 = 0;
							do
							{
								vector33 = this.gc.tileInfo.FindRandLocationGeneral();
								num123++;
							}
							while ((vector33 == Vector2.zero || Vector2.Distance(vector33, this.gc.playerAgent.tr.position) < 10f) && num123 < 300);
							string text11 = "Musician";
							Agent agent7 = this.gc.spawnerMain.SpawnAgent(vector33, null, text11);
							agent7.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
							agent7.SetDefaultGoal("WanderFar");
							vector33 = Vector2.zero;
							num123 = 0;
							do
							{
								vector33 = this.gc.tileInfo.FindLocationNearLocation(agent7.tr.position, null, 0.32f, 1.28f, true, true);
								num123++;
							}
							while (vector33 == Vector2.zero && num123 < 300);
							Agent.gangCount++;
							agent7.gang = Agent.gangCount;
							agent7.modLeashes = 0;
							int num124 = global::UnityEngine.Random.Range(2, 4);
							for (int num125 = 0; num125 < num124; num125++)
							{
								text11 = "Guard";
								Agent agent8 = this.gc.spawnerMain.SpawnAgent(vector33, null, text11);
								agent8.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent8.SetDefaultGoal("WanderFar");
								agent8.gang = Agent.gangCount;
								agent8.modLeashes = 0;
								for (int num126 = 0; num126 < this.gc.agentList.Count; num126++)
								{
									Agent agent9 = this.gc.agentList[num126];
									if (agent9.gang == agent7.gang)
									{
										agent8.relationships.SetRelInitial(agent9, "Aligned");
										agent9.relationships.SetRelInitial(agent8, "Aligned");
										if (!agent9.gangMembers.Contains(agent8))
										{
											agent9.gangMembers.Add(agent8);
										}
										if (!agent8.gangMembers.Contains(agent9))
										{
											agent8.gangMembers.Add(agent9);
										}
									}
								}
							}
						}
					}
					bool flag31 = false;
					if ((this.gc.sessionDataBig.curLevel >= 2 || this.gc.levelTheme != 0) && this.gc.levelTheme != 2 && !this.gc.challenges.Contains("NoCops"))
					{
						flag31 = true;
					}
					if ((this.gc.levelTheme == 3 || this.gc.levelTheme == 4) && !this.gc.challenges.Contains("NoCops") && this.gc.debugMode)
					{
						flag31 = true;
					}
					if (flag31)
					{
						int num127 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						num127 -= num14;
						for (int num128 = 0; num128 < num127; num128++)
						{
							Vector2 vector34 = Vector2.zero;
							int num129 = 0;
							do
							{
								vector34 = this.gc.tileInfo.FindRandLocationGeneral();
								num129++;
							}
							while ((vector34 == Vector2.zero || Vector2.Distance(vector34, this.gc.playerAgent.tr.position) < 20f) && num129 < 300);
							string text12 = "Cop";
							if (this.gc.levelTheme == 4)
							{
								text12 = "Cop2";
							}
							Agent agent10 = this.gc.spawnerMain.SpawnAgent(vector34, null, text12);
							agent10.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
						}
					}
					bool flag32 = false;
					if (this.gc.levelTheme == 4 && !this.gc.challenges.Contains("NoCops"))
					{
						flag32 = true;
					}
					if (flag32)
					{
						int num130 = (int)((float)global::UnityEngine.Random.Range(4, 6) * this.levelSizeModifier);
						string text13 = "Normal";
						for (int num131 = 0; num131 < num130; num131++)
						{
							Vector2 vector35 = Vector2.zero;
							int num132 = 0;
							do
							{
								vector35 = this.gc.tileInfo.FindRandLocationGeneral();
								for (int num133 = 0; num133 < this.gc.agentList.Count; num133++)
								{
									if (this.gc.agentList[num133].agentName == "CopBot" && Vector2.Distance(this.gc.agentList[num133].tr.position, vector35) < 14f)
									{
										vector35 = Vector2.zero;
									}
								}
								num132++;
							}
							while ((vector35 == Vector2.zero || Vector2.Distance(vector35, this.gc.playerAgent.tr.position) < 20f) && num132 < 500);
							string text14 = "CopBot";
							Agent agent11 = this.gc.spawnerMain.SpawnAgent(vector35, null, text14);
							agent11.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
							agent11.agentSecurityBeams.NetworksecurityType = text13;
							if (text13 == "Normal")
							{
								text13 = "ID";
							}
							else if (text13 == "ID")
							{
								text13 = "Weapons";
							}
							else if (text13 == "Weapons")
							{
								text13 = "Normal";
							}
						}
					}
					bool flag33 = false;
					if (this.gc.challenges.Contains("ZombieMutator"))
					{
						flag33 = true;
					}
					if (flag33)
					{
						int num134 = (int)((float)global::UnityEngine.Random.Range(25, 36) * this.levelSizeModifier);
						for (int num135 = 0; num135 < num134; num135++)
						{
							Vector2 vector36 = Vector2.zero;
							int num136 = 0;
							do
							{
								vector36 = this.gc.tileInfo.FindRandLocationGeneral();
							}
							while ((vector36 == Vector2.zero || Vector2.Distance(vector36, this.gc.playerAgent.tr.position) < 20f) && num136 < 200);
							string text15 = "Zombie";
							Agent agent12 = this.gc.spawnerMain.SpawnAgent(vector36, null, text15);
							agent12.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
							agent12.lowerItemChance = true;
							global::UnityEngine.Object.Destroy(agent12.nonQuestObjectMarker);
						}
					}
					bool flag34 = false;
					if ((this.gc.sessionDataBig.curLevel >= 2 && (this.gc.levelTheme == 0 || this.gc.levelTheme == 1 || this.gc.levelTheme == 3)) || (this.gc.sessionDataBig.curLevel >= 2 && this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
					{
						flag34 = true;
					}
					if (flag34 && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown")
					{
						int num137 = this.gc.Choose<int>(0, 0, new int[] { 0, 0, 1, 1, 2 });
						for (int num138 = 0; num138 < num137; num138++)
						{
							string text16 = this.gc.Choose<string>("Gangbanger", "GangbangerB", new string[0]);
							Agent.gangCount++;
							int num139 = global::UnityEngine.Random.Range(3, 5);
							Vector2 vector37 = Vector2.zero;
							for (int num140 = 0; num140 < num139; num140++)
							{
								Vector2 vector38 = Vector2.zero;
								int num141 = 0;
								if (num140 == 0)
								{
									do
									{
										vector38 = this.gc.tileInfo.FindRandLocationGeneral();
										num141++;
									}
									while ((vector38 == Vector2.zero || Vector2.Distance(vector38, this.gc.playerAgent.tr.position) < 20f) && num141 < 300);
									vector37 = vector38;
								}
								else
								{
									vector38 = this.gc.tileInfo.FindLocationNearLocation(vector37, null, 0.32f, 1.28f, true, true);
								}
								Agent agent13 = this.gc.spawnerMain.SpawnAgent(vector38, null, text16);
								agent13.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent13.gang = Agent.gangCount;
								agent13.modLeashes = 0;
								for (int num142 = 0; num142 < this.gc.agentList.Count; num142++)
								{
									if (this.gc.agentList[num142].gang == agent13.gang)
									{
										this.gc.agentList[num142].gangMembers.Add(agent13);
										if (!agent13.gangMembers.Contains(this.gc.agentList[num142]))
										{
											agent13.gangMembers.Add(this.gc.agentList[num142]);
										}
									}
								}
							}
						}
					}
					bool flag35 = false;
					if (this.gc.levelTheme == 3 || (this.gc.sessionDataBig.curLevel >= 2 && this.gc.challenges.Contains("MixedUpLevels") && this.gc.percentChance(33)))
					{
						flag35 = true;
					}
					if (flag35 && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown")
					{
						int num143 = global::UnityEngine.Random.Range(3, 5);
						for (int num144 = 0; num144 < num143; num144++)
						{
							Agent.gangCount++;
							int num145 = global::UnityEngine.Random.Range(3, 5);
							Vector2 vector39 = Vector2.zero;
							for (int num146 = 0; num146 < num145; num146++)
							{
								Vector2 vector40 = Vector2.zero;
								int num147 = 0;
								if (num146 == 0)
								{
									do
									{
										vector40 = this.gc.tileInfo.FindRandLocationGeneral();
										num147++;
									}
									while ((vector40 == Vector2.zero || Vector2.Distance(vector40, this.gc.playerAgent.tr.position) < 20f) && num147 < 300);
									vector39 = vector40;
								}
								else
								{
									vector40 = this.gc.tileInfo.FindLocationNearLocation(vector39, null, 0.32f, 1.28f, true, true);
								}
								Agent agent14 = this.gc.spawnerMain.SpawnAgent(vector40, null, "Mafia");
								agent14.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent14.gang = Agent.gangCount;
								agent14.modLeashes = 0;
								if (num146 == 0 && num144 == 0)
								{
									agent14.gangLeader = true;
								}
								for (int num148 = 0; num148 < this.gc.agentList.Count; num148++)
								{
									if (this.gc.agentList[num148].gang == agent14.gang)
									{
										this.gc.agentList[num148].gangMembers.Add(agent14);
										if (!agent14.gangMembers.Contains(this.gc.agentList[num148]))
										{
											agent14.gangMembers.Add(this.gc.agentList[num148]);
										}
									}
								}
							}
						}
					}
				}
				for (int num149 = 0; num149 < this.gc.agentList.Count; num149++)
				{
					if (this.gc.agentList[num149].isPlayer > 0 && this.gc.agentList[num149].statusEffects.hasStatusEffect("InDebt3"))
					{
						List<Agent> list9 = new List<Agent>();
						Agent.gangCount++;
						this.gc.agentList[num149].gangStalking = Agent.gangCount;
						Vector2 vector41 = Vector2.zero;
						int num150 = 0;
						int num151 = this.gc.agentList[num149].CalculateDebt();
						while (num151 > 0)
						{
							num151 -= 50;
							num150++;
						}
						for (int num152 = 0; num152 < num150; num152++)
						{
							Vector2 vector42 = Vector2.zero;
							int num153 = 0;
							if (num152 == 0)
							{
								do
								{
									vector42 = this.gc.tileInfo.FindRandLocationGeneral();
									num153++;
								}
								while ((vector42 == Vector2.zero || Vector2.Distance(vector42, this.gc.playerAgent.tr.position) < 20f) && num153 < 300);
								vector41 = vector42;
							}
							else
							{
								vector42 = this.gc.tileInfo.FindLocationNearLocation(vector41, null, 0.32f, 1.28f, true, true);
							}
							string text17 = "Assassin";
							Agent agent15 = this.gc.spawnerMain.SpawnAgent(vector42, null, text17);
							agent15.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
							agent15.gang = Agent.gangCount;
							agent15.modLeashes = 0;
							agent15.alwaysRun = true;
							agent15.wontFlee = true;
							agent15.agentActive = true;
							agent15.statusEffects.AddStatusEffect("InvisiblePermanent");
							list9.Add(agent15);
							if (list9.Count > 1)
							{
								for (int num154 = 0; num154 < list9.Count; num154++)
								{
									if (list9[num154] != agent15)
									{
										agent15.relationships.SetRelInitial(list9[num154], "Aligned");
										list9[num154].relationships.SetRelInitial(agent15, "Aligned");
									}
								}
							}
							agent15.relationships.SetRel(this.gc.agentList[num149], "Hateful");
							agent15.relationships.SetRelHate(this.gc.agentList[num149], 5);
							this.gc.agentList[num149].relationships.SetRel(agent15, "Hateful");
							this.gc.agentList[num149].relationships.SetRelHate(agent15, 5);
						}
					}
				}
			}
		}
		else
		{
			this.gc.levelFeeling = this.gc.playerAgent.objectMultExtra.levelFeeling;
			for (int num155 = 0; num155 < this.gc.tileInfo.simpleObjects.Count; num155++)
			{
				ObjectReal objectReal28 = this.gc.spawnerMain.spawnObjectReal(this.gc.tileInfo.simpleObjectPositions[num155], null, this.gc.tileInfo.simpleObjects[num155]);
			}
		}
		if (!this.gc.serverPlayer)
		{
			this.tileInfo.SetupFloorTiles();
		}
		this.gc.tileInfo.SetupOrganicTiles();
		this.gc.tileInfo.SetupOrganicTiles2();
		this.tilemapFloors4.Build();
		this.minimap.UpdateMiniMap();
		base.Invoke("SetupMore4", 0.1f);
	}

	public void SetupMore4()
	{
		Debug.Log("100% - SETUPMORE4");
		this.gc.proTip.IncreaseLoadAmount();
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int i = 0; i < objectRealList.Count; i++)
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
		}
		Debug.Log("SETUPMORE4_1");
		global::UnityEngine.Random.InitState(this.randomSeedNum);
		if (this.gc.serverPlayer)
		{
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
			for (int j = 0; j < objectRealList.Count; j++)
			{
				ObjectReal objectReal2 = objectRealList[j];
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
			List<Agent> list = new List<Agent>();
			List<Agent> agentList = this.gc.agentList;
			for (int k = 0; k < agentList.Count; k++)
			{
				try
				{
					Agent agent = this.gc.agentList[k];
					if (agent.isPlayer == 0 && agent.prisoner > 0 && agent.ownerID == 0 && agent.startingChunkReal != null)
					{
						if (agent.rescueForQuest != null || agent.killForQuest != null)
						{
							for (int l = 0; l < this.gc.agentList.Count; l++)
							{
								Agent agent2 = this.gc.agentList[l];
								if (agent2.startingChunk == agent.startingChunk && agent2.prisoner == agent.prisoner && agent2.ownerID > 0 && agent != agent2)
								{
									list.Add(agent2);
								}
							}
						}
						else if (agent.startingChunkRealDescription != "Prison" && agent.startingChunkRealDescription != "Lab" && agent.startingChunkRealDescription != "PoliceStation" && agent.startingChunkRealDescription != "Farm" && agent.startingChunkRealDescription != "Zoo")
						{
							list.Add(agent);
						}
					}
				}
				catch
				{
					Debug.LogError("Failed to remove prison agents at start of game");
				}
			}
			Debug.Log("SETUPMORE4_4");
			try
			{
				do
				{
					int num = 0;
					if (num < list.Count)
					{
						Agent agent3 = list[num];
						list.Remove(agent3);
						agent3.DestroyMe();
					}
				}
				while (list.Count > 0);
			}
			catch
			{
				Debug.LogError("Failed to destroy all prison agents");
			}
			Debug.Log("SETUPMORE4_5");
			for (int m = 0; m < this.gc.agentList.Count; m++)
			{
				Agent agent4 = this.gc.agentList[m];
				for (int n = 0; n < this.gc.agentList.Count; n++)
				{
					if (this.gc.agentList[n] != this.gc.agentList[m])
					{
						Agent agent5 = this.gc.agentList[n];
						agent4.relationships.SetupRelationshipOriginal(agent5);
					}
				}
			}
			for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
			{
				Agent agent6 = this.gc.agentList[num2];
				if (agent6.prisoner > 0)
				{
					for (int num3 = 0; num3 < this.gc.agentList.Count; num3++)
					{
						Agent agent7 = this.gc.agentList[num3];
						if (agent7 != agent6 && agent7.ownerID > 0 && agent7.startingChunk == agent6.startingChunk && agent7.relationships.GetRel(agent6) != "Aligned")
						{
							agent7.relationships.SetRel(agent6, "Hateful");
							agent7.relationships.SetRelHate(agent6, 5);
						}
					}
				}
			}
			if (this.gc.challenges.Contains("EveryoneHatesYou") && this.gc.levelType == "Normal")
			{
				for (int num4 = 0; num4 < this.gc.agentList.Count; num4++)
				{
					try
					{
						Agent agent8 = this.gc.agentList[num4];
						if (agent8.isPlayer == 0 && agent8.questGiverQuest == null && agent8.questEnderQuest == null && agent8.rescueForQuest == null)
						{
							for (int num5 = 0; num5 < this.gc.playerAgentList.Count; num5++)
							{
								if (agent8.relationships.GetRel(this.gc.playerAgentList[num5]) != "Aligned" && agent8.relationships.GetRel(this.gc.playerAgentList[num5]) != "Loyal" && !agent8.zombified && !agent8.ghost)
								{
									agent8.relationships.SetRel(this.gc.playerAgentList[num5], "Hateful");
									agent8.relationships.SetRelHate(this.gc.playerAgentList[num5], 5);
								}
							}
						}
					}
					catch
					{
						Debug.LogError("Couldn't set up Everyone Hates You rel properly");
					}
				}
			}
			Debug.Log("SETUPMORE4_6");
			try
			{
				GameObject.Find("A*").GetComponent<AstarPath>().Scan(null);
			}
			catch
			{
				Debug.LogError("Couldn't Scan A* Path");
			}
			this.totalAISpeedOffset = 0f;
			for (int num6 = 0; num6 < this.gc.agentList.Count; num6++)
			{
				try
				{
					Agent agent9 = this.gc.agentList[num6];
					if (!agent9.brainUpdate.startedBrain)
					{
						base.StartCoroutine(agent9.brainUpdate.StartBrain(this.totalAISpeedOffset));
					}
				}
				catch
				{
					Debug.LogError("Couldn't start brain");
				}
			}
			Debug.Log("SETUPMORE4_7");
			for (int num7 = 0; num7 < this.gc.agentList.Count; num7++)
			{
				try
				{
					Agent agent10 = this.gc.agentList[num7];
					if (agent10.isPlayer == 0)
					{
						if (agent10.prisoner == 0)
						{
							agent10.inventory.FillAgent();
						}
						if (!agent10.bountyHunter)
						{
							agent10.inventory.ChooseWeapon();
						}
						agent10.inventory.ChooseArmor();
						agent10.inventory.ChooseArmorHead();
					}
				}
				catch
				{
					Debug.LogError("Couldn't do ChooseWeapon etc. for agent " + this.gc.agentList[num7]);
				}
			}
			Debug.Log("SETUPMORE4_8");
			for (int num8 = 0; num8 < this.gc.agentList.Count; num8++)
			{
				try
				{
					Agent agent11 = this.gc.agentList[num8];
					if (agent11.rescueForQuest != null)
					{
						agent11.objectMult.NetworkmustBeInnocent = true;
					}
					else if (agent11.killForQuest != null)
					{
						agent11.objectMult.NetworkmustBeGuilty = true;
						if (agent11.agentName == "Slave")
						{
							for (int num9 = 0; num9 < this.gc.agentList.Count; num9++)
							{
								if (this.gc.agentList[num9].startingChunk == agent11.startingChunk && agent11.startingChunk != 0)
								{
									this.gc.agentList[num9].objectMult.NetworkmustBeGuilty = true;
								}
							}
						}
					}
					else if (agent11.startingChunkReal != null && agent11.isPlayer == 0 && agent11.startingChunkReal.finalQuest != null && agent11.rescueForQuest == null && agent11.startingChunkReal.finalQuest.questType != string.Empty && ((agent11.agentName != "Slave" && agent11.startingChunkReal.finalQuest.ownerID == agent11.ownerID && agent11.startingChunkReal.finalQuest.ownerID != 0) || (agent11.startingChunkReal.finalQuest.ownerID == 9999 && agent11.ownerID > 0)))
					{
						agent11.objectMult.NetworkmustBeGuilty = true;
					}
				}
				catch
				{
					Debug.LogError("Couldn't do guilty thing");
				}
			}
			Debug.Log("SETUPMORE4_9");
			this.gc.tileInfo.DetermineSwimInfo();
		}
		if (this.gc.playerAgent.controllerType != "Keyboard" && !this.gc.debugMode)
		{
			this.gc.SetCursorVisible(false);
		}
		Resources.UnloadUnusedAssets();
		GC.Collect();
		try
		{
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.minimap.transform.SetParent(GameObject.Find("CoopMinimapSpot").transform);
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
		this.gc.edgeColliders.SetActive(true);
		this.gc.loadCompleteEarly = true;
		if (!this.gc.mainGUI.doingInitialCharacterSelect)
		{
			this.SetupMore5();
		}
	}

	public void SetupMore5()
	{
		Debug.Log("SETUPMORE5");
		this.gc.loadComplete = true;
		this.gc.saveLoad.SaveSettings();
		if (!this.gc.serverPlayer)
		{
			this.tilemapWalls.Build();
			this.tilemapWallTops.Build();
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
		this.gc.playerControl.cantPressButtons = false;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			this.gc.playerAgentList[i].stopTime = false;
		}
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			if (this.gc.playerAgentList[j].agentHitboxScript.facialHairType == "None" || this.gc.playerAgentList[j].agentHitboxScript.facialHairType == string.Empty || this.gc.playerAgentList[j].agentHitboxScript.facialHairType == null)
			{
				this.gc.playerAgentList[j].agentHitboxScript.facialHair.SetSprite("Clear");
			}
		}
		if (this.gc.multiplayerMode)
		{
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				if (!this.gc.playerAgentList[k].agentHitboxScript.didSetup && this.gc.playerAgentList[k] != this.gc.playerAgent)
				{
					Agent agent = this.gc.playerAgentList[k];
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
			}
		}
		this.spawnFromPreviousLevel = true;
		if (this.gc.challenges.Contains("SpeedUp") && this.gc.levelType == "Normal")
		{
			this.gc.selectedTimeScale = 1.3f;
		}
		else
		{
			this.gc.selectedTimeScale = 1f;
		}
		this.gc.mainTimeScale = this.gc.selectedTimeScale;
		base.StartCoroutine("Fade");
	}

	private IEnumerator Fade()
	{
		Debug.Log("FADE");
		yield return null;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (!this.gc.agentList[i].objectAgent)
			{
				this.gc.agentList[i].agentHitboxScript.mustRefresh = true;
				this.gc.agentList[i].SetImageAngle();
				this.gc.agentList[i].AgentLateUpdate();
				this.gc.agentList[i].melee.MeleeLateUpdate();
				this.gc.agentList[i].gun.GunLateUpdate();
				this.gc.agentList[i].objectSprite.MouseExitAgent();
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
			this.gc.mainGUI.fader.GetComponent<Fader>().FadeIn();
		}
		else
		{
			Debug.Log("FADE5");
			this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsOpen();
		}
		Debug.Log("FADE6");
		if (!this.gc.debugMode || this.gc.sessionDataBig.curLevel == 0)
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
		if (this.gc.sessionDataBig.curLevel > 0 && !this.gc.playerAgent.objectMult.finishedLevelAll && !this.gc.playerAgent.objectMult.allDead && (!this.gc.demoMode || this.gc.sessionDataBig.curLevel != 1))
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
				this.gc.playerAgent.objectMultExtra.NetworknotReadyToEnterLevel = false;
				this.gc.playerAgent.objectMult.CallCmdPlayerReady();
			}
		}
		if (!this.gc.mainGUI.menuGUI.titleScreen && this.gc.levelType != "Tutorial")
		{
			this.gc.audioHandler.MusicPlay();
		}
		Debug.Log("FADE11");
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
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(82, 42, 105, byte.MaxValue);
				}
				else if (num == 3)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(83, 45, 67, byte.MaxValue);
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
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(92, 56, 99, byte.MaxValue);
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
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(77, 45, 74, byte.MaxValue);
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
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(77, 45, 74, byte.MaxValue);
				}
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
		while (!this.gc.loadComplete && !this.gc.challenges.Contains("RogueVision"));
		if (this.gc.challenges.Contains("RogueVision") && this.gc.levelType != "HomeBase")
		{
			SpriteRenderer component = GameObject.Find("Ambient").GetComponent<SpriteRenderer>();
			component.color = new Color(component.color.r, component.color.g, component.color.b, 0.5f);
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].localPlayer)
				{
					this.gc.playerAgentList[i].rogueLight.gameObject.SetActive(true);
				}
			}
			this.originalLightingRendererColor = RenderSettings.ambientLight;
			this.originalLightingAmbientColor = GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color;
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
		return (!this.quickGame && (this.gc.sessionDataBig.curLevel == 2 || this.gc.sessionDataBig.curLevel == 5 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 11 || this.gc.sessionDataBig.curLevel == 14)) || (this.quickGame && (this.gc.sessionDataBig.curLevel == 2 || this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 10)) || (this.gc.debugMode && this.gc.levelTheme == 2 && this.gc.sessionDataBig.curLevelEndless == 2);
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
						agent.agentHitboxScript.mustRefresh = true;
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
					Agent agent = null;
					if (!this.gc.multiplayerMode)
					{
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
					}
					else
					{
						for (int j = 0; j < this.gc.playerAgentList.Count; j++)
						{
							if (this.gc.sessionData.employerNum[i] == this.gc.playerAgentList[j].playerColor)
							{
								agent = this.gc.playerAgentList[j];
							}
						}
					}
					Agent agent2 = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.32f, 0.96f, true, false), agent, this.gc.sessionData.agentName[i], i);
					agent2.npcFromPreviousLevel = i;
					agent2.agentHitboxScript.StartCoroutine(agent2.agentHitboxScript.SetupFeaturesLate());
					agent2.canGoBetweenLevels = true;
					bool flag = false;
					if (this.gc.sessionData.equippedArmorHead[i] != null && this.gc.sessionData.equippedArmorHead[i].invItemName == "SlaveHelmet")
					{
						agent2.agentInteractions.GetSlave(agent2, agent);
						flag = true;
						agent2.mutinous = this.gc.sessionData.mutinous[i];
						if (agent2.mutinous)
						{
							agent2.agentInteractions.MutinousTimer(agent2);
						}
					}
					if (!flag)
					{
						string agentName = agent2.agentName;
						if (agentName != null)
						{
							if (agentName == "Gorilla")
							{
								agent2.agentInteractions.HireAsProtection(agent2, agent);
								goto IL_02B2;
							}
							if (agentName == "Slave")
							{
								agent2.agentInteractions.GetSlave(agent2, agent);
								goto IL_02B2;
							}
						}
						agent2.agentInteractions.HireUnofficially(agent2, agent);
					}
				}
				IL_02B2:;
			}
		}
		if (this.gc.levelType != "HomeBase")
		{
			if (!this.gc.multiplayerMode)
			{
				for (int k = 0; k < this.gc.playerAgentList.Count; k++)
				{
					Agent agent3 = this.gc.playerAgentList[k];
					if (agent3.statusEffects.hasTrait("StartWithFollowers"))
					{
						Agent agent4 = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(agent3.tr.position, agent3, 0.32f, 0.96f, true, false), agent3, agent3.agentName, string.Empty, agent3);
						agent4.agentInteractions.HireUnofficially(agent4, agent3);
						agent4.canGoBetweenLevels = true;
					}
				}
			}
			else if (this.gc.playerAgent.statusEffects.hasTrait("StartWithFollowers"))
			{
				this.gc.playerAgent.objectMult.StartWithFollowers();
			}
		}
	}

	public IEnumerator SpawnEmployedAgentsWait()
	{
		while (this.gc.playerAgentList.Count != this.gc.networkManagerExtra.FindNumPlayers())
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
		if (this.gc.levelShape == 0)
		{
			if ((!this.quickGame && (this.gc.sessionDataBig.curLevelEndless == 1 || this.gc.sessionDataBig.curLevelEndless == 4)) || (this.quickGame && (this.gc.sessionDataBig.curLevelEndless == 1 || this.gc.sessionDataBig.curLevelEndless == 3)))
			{
				this.levelSizeMax = 20;
			}
			if (this.gc.levelTheme == 4)
			{
				this.levelSizeMax = 40;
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
			int num = global::UnityEngine.Random.Range(3, 7);
			int num2 = global::UnityEngine.Random.Range(3, 7);
			if (this.gc.levelTheme == 3)
			{
				this.levelSizeMax = 40;
				for (int i = 0; i < 10; i++)
				{
					int num3 = i;
					int num4 = num;
					MapChunk mapChunk = this.mapChunkArray[num3, num4];
					mapChunk.chunkID = this.levelSize + 1;
					if (i == 0)
					{
						mapChunk.special = "CanalEndW";
					}
					else if (i == 9)
					{
						mapChunk.special = "CanalEndE";
					}
					else
					{
						mapChunk.special = "Canal";
					}
					if (num4 > 5)
					{
						this.levelSouth = num4;
					}
					else if (num4 < 5)
					{
						this.levelNorth = num4;
					}
					if (num4 != 9)
					{
						this.mapChunkArray[num3, num4].exitN = true;
						this.mapChunkArray[num3, num4 + 1].exitS = true;
					}
					if (num4 != 0)
					{
						this.mapChunkArray[num3, num4].exitS = true;
						this.mapChunkArray[num3, num4 - 1].exitN = true;
					}
					if (num3 != 9)
					{
						this.mapChunkArray[num3, num4].exitE = true;
						this.mapChunkArray[num3 + 1, num4].exitW = true;
					}
					if (num3 != 0)
					{
						this.mapChunkArray[num3, num4].exitW = true;
						this.mapChunkArray[num3 - 1, num4].exitE = true;
					}
					this.levelSize++;
				}
				this.levelSizeMax = 50;
				for (int j = 0; j < 10; j++)
				{
					int num5 = num2;
					int num6 = j;
					MapChunk mapChunk2 = this.mapChunkArray[num5, num6];
					mapChunk2.chunkID = this.levelSize + 1;
					if (j == num)
					{
						mapChunk2.special = "CanalCross";
					}
					else if (j == 0)
					{
						mapChunk2.special = "CanalEndN";
					}
					else if (j == 9)
					{
						mapChunk2.special = "CanalEndS";
					}
					else
					{
						mapChunk2.special = "CanalNS";
					}
					if (num5 > 5)
					{
						this.levelEast = num5;
					}
					else if (num5 < 5)
					{
						this.levelWest = num5;
					}
					if (num6 != 9)
					{
						this.mapChunkArray[num5, num6].exitN = true;
						this.mapChunkArray[num5, num6 + 1].exitS = true;
					}
					if (num6 != 0)
					{
						this.mapChunkArray[num5, num6].exitS = true;
						this.mapChunkArray[num5, num6 - 1].exitN = true;
					}
					if (num5 != 9)
					{
						this.mapChunkArray[num5, num6].exitE = true;
						this.mapChunkArray[num5 + 1, num6].exitW = true;
					}
					if (num5 != 0)
					{
						this.mapChunkArray[num5, num6].exitW = true;
						this.mapChunkArray[num5 - 1, num6].exitE = true;
					}
					this.levelSize++;
				}
			}
			if (this.squareMap)
			{
				for (int k = 2; k < 8; k++)
				{
					for (int l = 2; l < 7; l++)
					{
						string text = "S";
						if (this.PlaceChunk(text, k, l))
						{
							this.levelSize++;
							MapChunk mapChunk3 = this.mapChunkArray[k, l];
						}
					}
				}
			}
			else
			{
				int num7 = 0;
				while (this.levelSize < this.levelSizeMax)
				{
					int num8 = global::UnityEngine.Random.Range(1, 9);
					int num9 = global::UnityEngine.Random.Range(1, 9);
					string text2 = this.gc.Choose<string>("N", "S", new string[] { "E", "W" });
					if (this.PlaceChunk(text2, num8, num9))
					{
						this.levelSize++;
						num7 = 0;
						MapChunk mapChunk4 = this.mapChunkArray[num8, num9];
					}
					else
					{
						num7++;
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
			for (int m = 1; m < this.levelSizeMax + 1; m++)
			{
				for (int n = 0; n < this.levelSizeAxis; n++)
				{
					for (int num10 = 0; num10 < this.levelSizeAxis; num10++)
					{
						MapChunk mapChunk5 = this.mapChunkArray[n, num10];
						if (mapChunk5.chunkID == m && (this.gc.levelTheme != 3 || num2 != n))
						{
							if (num10 == this.levelNorth && !flag2)
							{
								list3.Add(n);
								list4.Add(num10);
							}
							else if (num10 == this.levelSouth && !flag)
							{
								list.Add(n);
								list2.Add(num10);
							}
						}
					}
				}
			}
			int num11 = global::UnityEngine.Random.Range(0, list3.Count);
			MapChunk mapChunk6 = this.mapChunkArray[list3[num11], list4[num11]];
			mapChunk6.exitN = true;
			MapChunk mapChunk7 = this.mapChunkArray[list3[num11], list4[num11] - 1];
			mapChunk7.chunkID = this.levelSize + 1;
			mapChunk7.exitS = true;
			mapChunk7.special = "LevelEnd";
			this.levelSize++;
			int num12 = global::UnityEngine.Random.Range(0, list.Count);
			MapChunk mapChunk8 = this.mapChunkArray[list[num12], list2[num12]];
			mapChunk8.exitS = true;
			MapChunk mapChunk9 = this.mapChunkArray[list[num12], list2[num12] + 1];
			mapChunk9.chunkID = this.levelSize + 1;
			mapChunk9.exitN = true;
			mapChunk9.special = "LevelStart";
			this.levelSize++;
			if (this.gc.levelTheme == 3)
			{
				int num13 = -1;
				int num14 = -10;
				int num15 = 0;
				for (int num16 = 0; num16 < 2; num16++)
				{
					do
					{
						int num17 = global::UnityEngine.Random.Range(0, 10);
						if (this.mapChunkArray[num17, num - 1].chunkID != 0 && this.mapChunkArray[num17, num + 1].chunkID != 0 && Mathf.Abs(num17 - num14) > 2 && this.mapChunkArray[num17, num].special == "Canal")
						{
							num13 = num17;
						}
						num15++;
					}
					while (num13 == -1 && num15 < 100);
					if (num13 == -1)
					{
						num15 = 0;
						do
						{
							int num18 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num18, num - 1].chunkID != 0 && Mathf.Abs(num18 - num14) > 2 && this.mapChunkArray[num18, num].special == "Canal")
							{
								num13 = num18;
							}
							num15++;
						}
						while (num13 == -1 && num15 < 100);
					}
					if (num13 == -1)
					{
						num15 = 0;
						do
						{
							int num19 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num19, num + 1].chunkID != 0 && Mathf.Abs(num19 - num14) > 2 && this.mapChunkArray[num19, num].special == "Canal")
							{
								num13 = num19;
							}
							num15++;
						}
						while (num13 == -1 && num15 < 100);
					}
					if (num13 == -1)
					{
						num15 = 0;
						do
						{
							int num20 = global::UnityEngine.Random.Range(0, 10);
							if (Mathf.Abs(num20 - num14) > 2 && this.mapChunkArray[num20, num].special == "Canal")
							{
								num13 = num20;
							}
							num15++;
						}
						while (num13 == -1 && num15 < 100);
					}
					if (num13 != -1)
					{
						this.mapChunkArray[num13, num].special = "CanalBridge";
					}
					if (num14 == -10)
					{
						num14 = num13;
					}
					num13 = -1;
					num15 = 0;
				}
				int num21 = -1;
				int num22 = -10;
				num15 = 0;
				for (int num23 = 0; num23 < 2; num23++)
				{
					do
					{
						int num24 = global::UnityEngine.Random.Range(0, 10);
						if (this.mapChunkArray[num2 - 1, num24].chunkID != 0 && this.mapChunkArray[num2 + 1, num24].chunkID != 0 && Mathf.Abs(num24 - num22) > 2 && this.mapChunkArray[num2, num24].special == "CanalNS")
						{
							num21 = num24;
						}
						num15++;
					}
					while (num21 == -1 && num15 < 100);
					if (num21 == -1)
					{
						num15 = 0;
						do
						{
							int num25 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num2 - 1, num25].chunkID != 0 && Mathf.Abs(num25 - num22) > 2 && this.mapChunkArray[num2, num25].special == "CanalNS")
							{
								num21 = num25;
							}
							num15++;
						}
						while (num21 == -1 && num15 < 100);
					}
					if (num21 == -1)
					{
						num15 = 0;
						do
						{
							int num26 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num2 + 1, num26].chunkID != 0 && Mathf.Abs(num26 - num22) > 2 && this.mapChunkArray[num2, num26].special == "CanalNS")
							{
								num21 = num26;
							}
							num15++;
						}
						while (num21 == -1 && num15 < 100);
					}
					if (num21 == -1)
					{
						num15 = 0;
						do
						{
							int num27 = global::UnityEngine.Random.Range(0, 10);
							if (Mathf.Abs(num27 - num22) > 2 && this.mapChunkArray[num2, num27].special == "CanalNS")
							{
								num21 = num27;
							}
							num15++;
						}
						while (num21 == -1 && num15 < 100);
					}
					if (num21 != -1)
					{
						this.mapChunkArray[num2, num21].special = "CanalBridgeNS";
					}
					if (num22 == -10)
					{
						num22 = num21;
					}
					num21 = -1;
					num15 = 0;
				}
			}
		}
		else if (this.gc.levelShape == 2)
		{
			bool flag3 = false;
			while (!flag3)
			{
				this.mapChunkArray = new MapChunk[this.levelSizeAxis, this.levelSizeAxis];
				for (int num28 = 0; num28 < this.levelSizeAxis; num28++)
				{
					for (int num29 = 0; num29 < this.levelSizeAxis; num29++)
					{
						this.mapChunkArray[num28, num29] = new MapChunk();
					}
				}
				int num30 = 5;
				int num31 = 9;
				int num32 = 0;
				this.levelSize = 0;
				this.mapChunkArray[num30, num31].chunkID = 1;
				this.mapChunkArray[num30, num31].exitN = true;
				this.mapChunkArray[num30, num31].special = "LevelStart";
				this.levelSize++;
				while (this.levelSize < this.levelSizeMax && num32 < 100 && !flag3)
				{
					num32++;
					string text3 = this.gc.Choose<string>("N", "N", new string[] { "S", "E", "E", "W", "W" });
					if (this.levelSize == 1)
					{
						text3 = "N";
					}
					if (text3 == "N" && num31 == 1)
					{
						flag3 = true;
					}
					if (!flag3 && this.PlaceChunk(text3, num30, num31))
					{
						if (text3 == "N")
						{
							num31--;
						}
						else if (text3 == "S")
						{
							num31++;
						}
						else if (text3 == "E")
						{
							num30++;
						}
						else if (text3 == "W")
						{
							num30--;
						}
						this.levelSize++;
					}
				}
			}
			bool flag4 = false;
			int num33 = this.levelSize + 1;
			for (int num34 = 1; num34 < this.levelSizeMax + 1; num34++)
			{
				for (int num35 = 0; num35 < this.levelSizeAxis; num35++)
				{
					for (int num36 = 0; num36 < this.levelSizeAxis; num36++)
					{
						if (this.mapChunkArray[num35, num36].chunkID == num34 && this.mapChunkArray[num35, num36].chunkID == this.levelSize && !flag4)
						{
							this.mapChunkArray[num35, num36].exitN = true;
							this.mapChunkArray[num35, num36 - 1].chunkID = this.levelSize + 1;
							this.mapChunkArray[num35, num36 - 1].exitS = true;
							this.mapChunkArray[num35, num36 - 1].special = "LevelEnd";
							num33 = this.levelSize + 1;
							this.levelSize++;
							flag4 = true;
						}
					}
				}
			}
			int num37 = -1;
			int num38 = -1;
			int num39 = -1;
			int num40 = -1;
			int num41 = -1;
			int num42 = -1;
			bool flag5;
			int num43;
			do
			{
				flag5 = true;
				num43 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 3 });
				if (num43 == 2)
				{
					num37 = this.levelSize / 2 + global::UnityEngine.Random.Range(-3, 4);
				}
				else if (num43 == 3)
				{
					num37 = this.levelSize / 3 + global::UnityEngine.Random.Range(-2, 3);
					num38 = this.levelSize * 2 / 3 + global::UnityEngine.Random.Range(-2, 3);
					if (Mathf.Abs(num37 - num38) < 3)
					{
						flag5 = false;
					}
				}
			}
			while (!flag5);
			if (num37 != -1)
			{
				num39 = global::UnityEngine.Random.Range(2, num37);
				num41 = global::UnityEngine.Random.Range(2, num37);
				if (num41 == num39)
				{
					num41 = -1;
				}
			}
			if (num38 != -1)
			{
				num40 = global::UnityEngine.Random.Range(num37 + 1, num38);
				num42 = global::UnityEngine.Random.Range(num37 + 1, num38);
				if (num42 == num40)
				{
					num42 = -1;
				}
			}
			int num44;
			int num45;
			if (num38 != -1)
			{
				num44 = global::UnityEngine.Random.Range(num38 + 1, num33);
				num45 = global::UnityEngine.Random.Range(num38 + 1, num33);
				if (num45 == num44)
				{
					num45 = -1;
				}
			}
			else if (num37 != -1)
			{
				num44 = global::UnityEngine.Random.Range(num37 + 1, num33);
				num45 = global::UnityEngine.Random.Range(num37 + 1, num33);
				if (num45 == num44)
				{
					num45 = -1;
				}
			}
			else
			{
				num44 = global::UnityEngine.Random.Range(2, num33);
				num45 = global::UnityEngine.Random.Range(2, num33);
				if (num45 == num44)
				{
					num45 = -1;
				}
			}
			Debug.Log(string.Concat(new object[]
			{
				"Num Sectors: ", num43, " - Door 1: ", num37, " - Door 2: ", num38, " - End: ", num33, " - Branch 1: ", num39,
				" - Branch 2: ", num40, " - Branch 3: ", num44, " - Branch 4: ", num41, " - Branch 5: ", num42, " - Branch 6: ", num45
			}));
			for (int num46 = 0; num46 < this.levelSizeAxis; num46++)
			{
				for (int num47 = 0; num47 < this.levelSizeAxis; num47++)
				{
					if (this.mapChunkArray[num46, num47].chunkID < num37 && this.mapChunkArray[num46, num47].chunkID != 0)
					{
						this.mapChunkArray[num46, num47].sector = 1;
					}
					else if (this.mapChunkArray[num46, num47].chunkID > num37 && this.mapChunkArray[num46, num47].chunkID < num38 && this.mapChunkArray[num46, num47].chunkID != 0)
					{
						this.mapChunkArray[num46, num47].sector = 2;
					}
					else if (this.mapChunkArray[num46, num47].chunkID > num37 && this.mapChunkArray[num46, num47].chunkID > num38 && this.mapChunkArray[num46, num47].chunkID < num33 && this.mapChunkArray[num46, num47].chunkID != 0)
					{
						this.mapChunkArray[num46, num47].sector = 3;
					}
					else if (this.mapChunkArray[num46, num47].chunkID == num37)
					{
						this.mapChunkArray[num46, num47].sector = 1;
						this.mapChunkArray[num46, num47].functionType = "Door";
					}
					else if (this.mapChunkArray[num46, num47].chunkID == num38)
					{
						this.mapChunkArray[num46, num47].sector = 2;
						this.mapChunkArray[num46, num47].functionType = "Door";
					}
					else if (this.mapChunkArray[num46, num47].chunkID == num33)
					{
						this.mapChunkArray[num46, num47].sector = 3;
					}
				}
			}
			for (int num48 = 0; num48 < this.levelSizeAxis; num48++)
			{
				for (int num49 = 0; num49 < this.levelSizeAxis; num49++)
				{
					if (this.mapChunkArray[num48, num49].chunkID == num39 || this.mapChunkArray[num48, num49].chunkID == num40 || this.mapChunkArray[num48, num49].chunkID == num44 || this.mapChunkArray[num48, num49].chunkID == num41 || this.mapChunkArray[num48, num49].chunkID == num42 || this.mapChunkArray[num48, num49].chunkID == num45)
					{
						int num50 = 0;
						int num32 = 0;
						int num30 = num48;
						int num31 = num49;
						bool flag6 = false;
						int num51 = global::UnityEngine.Random.Range(1, 5);
						while (num50 < num51 && num32 < 100)
						{
							num32++;
							string text4 = this.gc.Choose<string>("N", "S", new string[] { "E", "W" });
							if (this.PlaceChunk(text4, num30, num31))
							{
								if (text4 == "N")
								{
									num31--;
								}
								else if (text4 == "S")
								{
									num31++;
								}
								else if (text4 == "E")
								{
									num30++;
								}
								else if (text4 == "W")
								{
									num30--;
								}
								num50++;
								this.levelSize++;
								if (this.mapChunkArray[num48, num49].chunkID == num39 || this.mapChunkArray[num48, num49].chunkID == num41)
								{
									this.mapChunkArray[num30, num31].sector = 1;
								}
								else if (this.mapChunkArray[num48, num49].chunkID == num40 || this.mapChunkArray[num48, num49].chunkID == num42)
								{
									this.mapChunkArray[num30, num31].sector = 2;
								}
								else if (this.mapChunkArray[num48, num49].chunkID == num44 || this.mapChunkArray[num48, num49].chunkID == num45)
								{
									this.mapChunkArray[num30, num31].sector = 3;
								}
								if (num50 == num51)
								{
									this.PlaceKeyOrTreasure(num50, flag6, num30, num31);
								}
							}
						}
						if (num50 == 0)
						{
							if (this.mapChunkArray[num48, num49].chunkID == num39)
							{
								num39 = -1;
							}
							if (this.mapChunkArray[num48, num49].chunkID == num40)
							{
								num40 = -1;
							}
							if (this.mapChunkArray[num48, num49].chunkID == num44)
							{
								num44 = -1;
							}
							if (this.mapChunkArray[num48, num49].chunkID == num41)
							{
								num41 = -1;
							}
							if (this.mapChunkArray[num48, num49].chunkID == num42)
							{
								num42 = -1;
							}
							if (this.mapChunkArray[num48, num49].chunkID == num45)
							{
								num45 = -1;
							}
						}
						else if (num32 == 100)
						{
							this.PlaceKeyOrTreasure(num50, flag6, num30, num31);
						}
					}
				}
			}
			for (int num52 = 0; num52 < this.levelSizeAxis; num52++)
			{
				for (int num53 = 0; num53 < this.levelSizeAxis; num53++)
				{
					if (!this.placedKey1 && this.mapChunkArray[num52, num53].chunkID == num37)
					{
						this.mapChunkArray[num52, num53].functionType = string.Empty;
					}
					if (!this.placedKey2 && this.mapChunkArray[num52, num53].chunkID == num38)
					{
						this.mapChunkArray[num52, num53].functionType = string.Empty;
					}
					if (this.placedKey3 || this.mapChunkArray[num52, num53].chunkID == num33)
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

	private void FillMapChunks()
	{
		for (int i = 0; i < this.levelSizeAxis; i++)
		{
			for (int j = 0; j < this.levelSizeAxis; j++)
			{
				if (this.mapChunkArray[i, j].chunkID != 0)
				{
					int num = i * 16;
					int num2 = i * 16 + 16;
					int num3 = 160 - j * 16;
					int num4 = 160 - j * 16 - 16;
					for (int k = num; k < num2; k++)
					{
						for (int l = num3; l > num4; l--)
						{
							this.tilemapWalls.ClearTile(k, l - 1, 0);
							this.tileInfo.tileArray[k, l - 1].chunkID = this.mapChunkArray[i, j].chunkID;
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
					this.mapChunkArray[i, j].filled = true;
					int num6 = i * 16;
					int num7 = i * 16 + 16;
					int num8 = 160 - j * 16;
					int num9 = 160 - j * 16 - 16;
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
								}
								else
								{
									num12 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
								}
								this.tilemapFloors2.SetTile(m, n - 1, 0, num12);
								tileData.chunkID = this.mapChunkArray[i, j].chunkID;
							}
						}
					}
				}
			}
		}
		if (this.gc.levelType == "Tutorial" || this.gc.levelType == "HomeBase")
		{
			return;
		}
		if (this.gc.fourPlayerMode)
		{
			this.gc.quests.questTriesTotal = 3;
		}
		else if ((!this.quickGame && (this.gc.sessionDataBig.curLevelEndless == 1 || this.gc.sessionDataBig.curLevelEndless == 3 || this.gc.sessionDataBig.curLevelEndless == 4)) || (this.quickGame && this.gc.sessionDataBig.curLevelEndless == 1))
		{
			this.gc.quests.questTriesTotal = 2;
		}
		else if (!this.quickGame && this.gc.sessionDataBig.curLevelEndless == 6)
		{
			this.gc.quests.questTriesTotal = 3;
		}
		bool flag = false;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int totalQuests = this.gc.quests.totalQuests;
		while (!flag)
		{
			flag = true;
			for (int num18 = 0; num18 < this.levelSizeAxis; num18++)
			{
				for (int num19 = 0; num19 < this.levelSizeAxis; num19++)
				{
					MapChunk mapChunk = this.mapChunkArray[num18, num19];
					if (mapChunk.chunkID != 0 && !mapChunk.filled)
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				int num20 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				int num21 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				if (!this.mapChunkArray[num20, num21].filled)
				{
					MapChunk mapChunk2 = this.mapChunkArray[num20, num21];
					MapChunk mapChunk3 = null;
					MapChunk mapChunk4 = null;
					MapChunk mapChunk5 = null;
					if (mapChunk2.chunkID != 0 && !mapChunk2.filled)
					{
						mapChunk2.filled = true;
						int num22 = 0;
						string text = "Normal";
						string text2 = "Normal";
						int num23 = 0;
						int num24 = 1;
						bool exitN = mapChunk2.exitN;
						bool exitS = mapChunk2.exitS;
						bool exitE = mapChunk2.exitE;
						bool exitW = mapChunk2.exitW;
						int num25 = 0;
						int num26 = 0;
						int num27 = 0;
						int num28 = 0;
						int num29 = 0;
						int num30 = 0;
						int num31 = 0;
						int num32 = 0;
						if (mapChunk2.special == string.Empty && mapChunk2.functionType == string.Empty)
						{
							if ((num14 == 0 || (this.gc.levelTheme == 3 && num14 < 2) || (this.gc.levelTheme == 4 && num14 < 4)) && num16 < 50)
							{
								num31 = 1;
								num32 = 4;
								num16++;
							}
							else if ((num13 == 0 || (this.gc.levelTheme == 3 && num13 < 2) || (this.gc.levelTheme == 4 && num13 < 4)) && num15 < 50)
							{
								num31 = 1;
								num32 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								num15++;
							}
							else if (num13 >= 3 && num14 >= 2)
							{
								num31 = 0;
							}
							else
							{
								num31 = this.gc.Choose<int>(0, 0, new int[] { 0, 1 });
								if (num13 < 3 && num14 < 2)
								{
									num32 = this.gc.Choose<int>(0, 1, new int[] { 2, 3, 4 });
								}
								else if (num13 < 3 && num14 >= 2)
								{
									num32 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								}
								else if (num13 >= 3 && num14 < 2)
								{
									num32 = 4;
								}
							}
						}
						float num33 = 0f;
						float num34 = 0f;
						bool flag2 = false;
						if (num31 == 1 && num20 > 0 && num21 > 0 && num20 < this.levelSizeAxis - 1 && num21 < this.levelSizeAxis - 1 && mapChunk2.special == string.Empty)
						{
							if (num32 == 0)
							{
								mapChunk3 = this.mapChunkArray[num20, num21 + 1];
								if (mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector)
								{
									num25 = num20;
									num26 = num21 + 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num22 = 5;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num23 = 0;
									num24 = 1;
									num33 = 0f;
									num34 = -this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedS = true;
									mapChunk3.blockedN = true;
									num13++;
									flag2 = true;
								}
							}
							else if (num32 == 1)
							{
								mapChunk3 = this.mapChunkArray[num20, num21 - 1];
								if (mapChunk2.exitN && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector)
								{
									num25 = num20;
									num26 = num21 - 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num22 = 5;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num23 = 0;
									num24 = 1;
									num33 = 0f;
									num34 = this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedN = true;
									mapChunk3.blockedS = true;
									num13++;
									flag2 = true;
								}
							}
							else if (num32 == 2)
							{
								mapChunk3 = this.mapChunkArray[num20 + 1, num21];
								if (mapChunk2.exitE && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector)
								{
									num25 = num20 + 1;
									num26 = num21;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num22 = 5;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num23 = 1;
									num24 = 1;
									num33 = this.halfChunkSize;
									num34 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedE = true;
									mapChunk3.blockedW = true;
									num13++;
									flag2 = true;
								}
							}
							else if (num32 == 3)
							{
								mapChunk3 = this.mapChunkArray[num20 - 1, num21];
								if (mapChunk2.exitW && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector)
								{
									num25 = num20 - 1;
									num26 = num21;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num22 = 5;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num23 = 1;
									num24 = 1;
									num33 = -this.halfChunkSize;
									num34 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedW = true;
									mapChunk3.blockedE = true;
									num13++;
									flag2 = true;
								}
							}
							else if (num32 == 4)
							{
								mapChunk3 = this.mapChunkArray[num20 + 1, num21];
								mapChunk4 = this.mapChunkArray[num20, num21 + 1];
								mapChunk5 = this.mapChunkArray[num20 + 1, num21 + 1];
								if (mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector && !mapChunk4.filled && mapChunk4.special == string.Empty && mapChunk4.functionType == string.Empty && mapChunk2.sector == mapChunk4.sector && !mapChunk5.filled && mapChunk5.special == string.Empty && mapChunk5.functionType == string.Empty && mapChunk2.sector == mapChunk5.sector)
								{
									num25 = num20 + 1;
									num26 = num21;
									num27 = num20;
									num28 = num21 + 1;
									num29 = num20 + 1;
									num30 = num21 + 1;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									this.SetMultiChunkID(mapChunk4.chunkID, mapChunk2.chunkID);
									this.SetMultiChunkID(mapChunk5.chunkID, mapChunk2.chunkID);
									mapChunk3.filled = true;
									mapChunk3.chunkID = mapChunk2.chunkID;
									mapChunk4.filled = true;
									mapChunk4.chunkID = mapChunk2.chunkID;
									mapChunk5.filled = true;
									mapChunk5.chunkID = mapChunk2.chunkID;
									num22 = 6;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num23 = this.gc.Choose<int>(0, 1, new int[0]);
									num24 = 1;
									num33 = this.halfChunkSize;
									num34 = -this.halfChunkSize;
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
									num14++;
									flag2 = true;
								}
							}
							if (num24 == 0)
							{
								num31 = 0;
							}
							else if (this.gc.levelShape == 0)
							{
								mapChunk2.exitN = true;
								mapChunk2.exitS = true;
								mapChunk2.exitE = true;
								mapChunk2.exitW = true;
							}
						}
						if (!flag2 && num31 != 0)
						{
							mapChunk2.filled = false;
						}
						else
						{
							if (num31 == 0)
							{
								if (exitN && exitS && exitE && exitW)
								{
									num22 = 0;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num23 = this.gc.Choose<int>(0, 1, new int[0]);
								}
								else if (!exitN && exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 1;
									}
									else if (this.squareMap)
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									if (num22 == 0)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 1;
									}
									else if (this.squareMap)
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									if (num22 == 0)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 1;
									}
									else if (this.squareMap)
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									num23 = 1;
									if (num22 == 0)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 1;
									}
									else if (this.squareMap)
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num23 = 1;
									if (num22 == 0)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (!exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 2;
									}
									else if (this.squareMap)
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num22 = 0;
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num23 = 1;
									if (num22 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 2;
									}
									else if (this.squareMap)
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 0, new int[] { 2 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									if (num22 == 0)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (!exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 3;
									}
									else if (this.squareMap)
									{
										num22 = 0;
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Normal";
									if (num22 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num22 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (!exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 3;
									}
									else if (this.squareMap)
									{
										num22 = 0;
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Normal";
									if (num22 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num22 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 3;
									}
									else if (this.squareMap)
									{
										num22 = 0;
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Reverse";
									if (num22 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num22 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 3;
									}
									else if (this.squareMap)
									{
										num22 = 0;
									}
									else
									{
										num22 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Reverse";
									if (num22 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num23 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num22 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (!exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num22 = 4;
									}
									else if (this.squareMap)
									{
										num22 = 0;
									}
									else
									{
										num22 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									if (num22 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num22 == 2)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num22 == 3)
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
										num22 = 4;
									}
									else if (this.squareMap)
									{
										num22 = 0;
									}
									else
									{
										num22 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									if (num22 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num22 == 2)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num22 == 3)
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
										num22 = 4;
									}
									else if (this.squareMap)
									{
										num22 = 0;
									}
									else
									{
										num22 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num23 = 1;
									if (num22 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num22 == 2)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num22 == 3)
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
										num22 = 4;
									}
									else if (this.squareMap)
									{
										num22 = 0;
									}
									else
									{
										num22 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									num23 = 1;
									if (num22 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num22 == 2)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num22 == 3)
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
								num22 = 10;
								mapChunk2.exitN = true;
								mapChunk2.exitS = false;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
								text2 = "Reverse";
								num23 = 0;
							}
							else if (mapChunk2.special == "LevelEnd")
							{
								num22 = 11;
								mapChunk2.exitN = false;
								mapChunk2.exitS = true;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "Canal")
							{
								num22 = 12;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "CanalBridge")
							{
								num22 = 13;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "CanalEndE")
							{
								num22 = 14;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "CanalEndW")
							{
								num22 = 15;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "CanalCross")
							{
								num22 = 16;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "CanalNS")
							{
								num22 = 17;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "CanalEndN")
							{
								num22 = 18;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "CanalEndS")
							{
								num22 = 19;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							else if (mapChunk2.special == "CanalBridgeNS")
							{
								num22 = 20;
								text = "Normal";
								text2 = "Normal";
								num23 = 0;
							}
							if (this.gc.levelTheme == 2)
							{
								if (num22 >= 1 && num22 <= 4)
								{
									num22 = 0;
								}
							}
							else if (this.gc.levelTheme == 3)
							{
								if (num21 < 9)
								{
									if (this.mapChunkArray[num20, num21 + 1].special.Contains("Canal") && this.mapChunkArray[num20, num21].special == string.Empty)
									{
										num22 = 0;
									}
								}
								else if (num21 > 0 && this.mapChunkArray[num20, num21 - 1].special.Contains("Canal") && this.mapChunkArray[num20, num21].special == string.Empty)
								{
									num22 = 0;
								}
								if (num20 < 9)
								{
									if (this.mapChunkArray[num20 + 1, num21].special.Contains("Canal") && this.mapChunkArray[num20, num21].special == string.Empty)
									{
										num22 = 0;
									}
								}
								else if (num20 > 0 && this.mapChunkArray[num20 - 1, num21].special.Contains("Canal") && this.mapChunkArray[num20, num21].special == string.Empty)
								{
									num22 = 0;
								}
							}
							else if (this.gc.levelTheme == 4 && num22 >= 1 && num22 <= 4)
							{
								num22 = 0;
							}
							GameObject gameObject = this.chunkList[0];
							ChunkData chunkData = null;
							if (this.gc.basicSpawns)
							{
								chunkData = this.chunkListBasic[0];
							}
							bool flag3 = false;
							Vector3 vector = new Vector2(this.chunkSize * (float)num20 - this.halfTileSize + this.halfChunkSize + num33, -this.chunkSize * (float)num21 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize + num34);
							int num35 = 0;
							while (!flag3)
							{
								if (this.gc.basicSpawns)
								{
									int num36 = global::UnityEngine.Random.Range(0, this.chunkListBasic.Count);
									ChunkData chunkData2 = this.chunkListBasic[num36];
									if (this.gc.levelTheme == 4)
									{
										if (num22 == 0 && !this.placedDeportationCenter)
										{
											for (int num37 = 0; num37 < this.chunkListBasic.Count; num37++)
											{
												if (this.chunkListBasic[num37].description == "DeportationCenter")
												{
													chunkData2 = this.chunkListBasic[num37];
												}
											}
										}
										else if (num22 == 0 && !this.placedConfiscationCenter)
										{
											for (int num38 = 0; num38 < this.chunkListBasic.Count; num38++)
											{
												if (this.chunkListBasic[num38].description == "ConfiscationCenter")
												{
													chunkData2 = this.chunkListBasic[num38];
												}
											}
										}
									}
									if (chunkData2 == null)
									{
										flag3 = false;
									}
									else if (num35 < 500 && chunkData2.shape == num22 && this.CanUseChunk(null, chunkData2, true, num36, num22, vector) && chunkData2.functionType == mapChunk2.functionType)
									{
										flag3 = true;
									}
									else if (num35 >= 500 && chunkData2.shape == num22 && this.CanUseChunk(null, chunkData2, false, num36, num22, vector) && chunkData2.functionType == mapChunk2.functionType)
									{
										flag3 = true;
									}
									if (flag3)
									{
										chunkData = chunkData2;
										if (!this.gc.sessionData.usedChunks.Contains(num36))
										{
											this.gc.sessionData.usedChunks.Add(num36);
										}
										this.usedChunksThisLevelBasic.Add(chunkData);
									}
									num35++;
								}
								else
								{
									int num39 = global::UnityEngine.Random.Range(0, this.chunkList.Count);
									GameObject gameObject2 = this.chunkList[num39];
									if (this.gc.levelTheme == 4)
									{
										if (num22 == 0 && !this.placedDeportationCenter)
										{
											for (int num40 = 0; num40 < this.chunkList.Count; num40++)
											{
												if (this.chunkList[num40].GetComponent<Chunk>().description == "DeportationCenter")
												{
													gameObject2 = this.chunkList[num40];
												}
											}
										}
										else if (num22 == 0 && !this.placedConfiscationCenter)
										{
											for (int num41 = 0; num41 < this.chunkList.Count; num41++)
											{
												if (this.chunkList[num41].GetComponent<Chunk>().description == "ConfiscationCenter")
												{
													gameObject2 = this.chunkList[num41];
												}
											}
										}
									}
									Chunk component = gameObject2.GetComponent<Chunk>();
									if (gameObject2 == null)
									{
										flag3 = false;
									}
									else if (num35 < 500 && component.shape == num22 && this.CanUseChunk(gameObject2.gameObject, null, true, num39, num22, vector) && component.functionType == mapChunk2.functionType)
									{
										flag3 = true;
									}
									else if (num35 >= 500 && component.shape == num22 && this.CanUseChunk(gameObject2.gameObject, null, false, num39, num22, vector) && component.functionType == mapChunk2.functionType)
									{
										flag3 = true;
									}
									if (flag3)
									{
										gameObject = gameObject2;
										if (!this.gc.sessionData.usedChunks.Contains(num39))
										{
											this.gc.sessionData.usedChunks.Add(num39);
										}
										this.usedChunksThisLevel.Add(gameObject);
									}
									num35++;
								}
							}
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
								chunk = component2;
								for (int num42 = 0; num42 < component2.spawnerList.Count; num42++)
								{
									SpawnerBasic spawnerBasic = new SpawnerBasic();
									this.gc.readChunks.CopySpawnerData(component2.spawnerList[num42], spawnerBasic);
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
							Vector2 vector2 = new Vector2(position.x + this.chunkSize * (float)num20 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num21 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
							Vector2 vector3 = new Vector2(position.x + this.chunkSize * (float)num25 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num26 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
							Vector2 vector4 = new Vector2(position.x + this.chunkSize * (float)num27 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num28 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
							Vector2 vector5 = new Vector2(position.x + this.chunkSize * (float)num29 - this.halfTileSize + this.halfChunkSize, position.y - this.chunkSize * (float)num30 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
							gameObject3.transform.position = vector;
							gameObject3.name = string.Concat(new object[]
							{
								gameObject3.name, ".", num20, ".", num21, " (", mapChunk2.chunkID, ") ", mapChunk2.special, " | ",
								chunk.functionType, " | ", chunk.description
							});
							gameObject3.transform.SetParent(this.gc.chunksNest.transform);
							gameObject3.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
							IEnumerator enumerator = gameObject3.transform.GetEnumerator();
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
							Chunk component3 = gameObject3.GetComponent<Chunk>();
							Transform transform2 = gameObject3.transform;
							Vector3 position2 = transform2.position;
							this.levelChunks.Add(component3);
							component3.chunkID = mapChunk2.chunkID;
							component3.sector = mapChunk2.sector;
							component3.chunkX = num20;
							component3.chunkY = num21;
							component3.chunkPos = gameObject3.transform.position;
							if (num31 == 0)
							{
								component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, position2, Quaternion.identity);
								component3.chunkLeash1.transform.SetParent(transform2);
								component3.chunkSize = "Normal";
							}
							else if (num32 < 4)
							{
								component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, gameObject3.transform.position, Quaternion.identity);
								component3.chunkLeash1.transform.SetParent(transform2);
								component3.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x, position2.y + this.halfChunkSize), Quaternion.identity);
								component3.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x, position2.y - this.halfChunkSize), Quaternion.identity);
								component3.chunkLeash2.transform.SetParent(transform2);
								component3.chunkLeash3.transform.SetParent(transform2);
								component3.chunkSize = "Long";
							}
							else if (num32 == 4)
							{
								component3.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x + this.halfChunkSize, position2.y + this.halfChunkSize), Quaternion.identity);
								component3.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x + this.halfChunkSize, position2.y - this.halfChunkSize), Quaternion.identity);
								component3.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x - this.halfChunkSize, position2.y + this.halfChunkSize), Quaternion.identity);
								component3.chunkLeash4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(position2.x - this.halfChunkSize, position2.y - this.halfChunkSize), Quaternion.identity);
								component3.chunkLeash1.transform.SetParent(transform2);
								component3.chunkLeash2.transform.SetParent(transform2);
								component3.chunkLeash3.transform.SetParent(transform2);
								component3.chunkLeash4.transform.SetParent(transform2);
								component3.chunkSize = "Huge";
							}
							if (num23 == 1)
							{
								gameObject3.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
								component3.chunkRotate = num23;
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
								bool flag4 = num31 != 0 || this.gc.percentChance(30);
								if (flag4)
								{
									if (!mapChunk2.exitN)
									{
										GameObject gameObject4 = this.CreateSingleWall("WallHorizontal", gameObject3, vector2);
										gameObject4.transform.position = new Vector2(gameObject4.transform.position.x, gameObject4.transform.position.y + 4.8f);
									}
									else if (!mapChunk2.blockedN && !this.mapChunkArray[num20, num21 - 1].doorS)
									{
										GameObject gameObject5 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector2);
										gameObject5.transform.position = new Vector2(gameObject5.transform.position.x, gameObject5.transform.position.y + 4.8f);
										this.mapChunkArray[num20, num21].doorN = true;
									}
									if (num31 != 0)
									{
										if (!mapChunk3.exitN)
										{
											GameObject gameObject6 = this.CreateSingleWall("WallHorizontal", gameObject3, vector3);
											gameObject6.transform.position = new Vector2(gameObject6.transform.position.x, gameObject6.transform.position.y + 4.8f);
										}
										else if (!mapChunk3.blockedN && !this.mapChunkArray[num25, num26 - 1].doorS)
										{
											GameObject gameObject7 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector3);
											gameObject7.transform.position = new Vector2(gameObject7.transform.position.x, gameObject7.transform.position.y + 4.8f);
											this.mapChunkArray[num25, num26].doorN = true;
										}
										if (num32 == 4)
										{
											if (!mapChunk4.exitN)
											{
												GameObject gameObject8 = this.CreateSingleWall("WallHorizontal", gameObject3, vector4);
												gameObject8.transform.position = new Vector2(gameObject8.transform.position.x, gameObject8.transform.position.y + 4.8f);
											}
											else if (!mapChunk4.blockedN && !this.mapChunkArray[num27, num28 - 1].doorS)
											{
												GameObject gameObject9 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector4);
												gameObject9.transform.position = new Vector2(gameObject9.transform.position.x, gameObject9.transform.position.y + 4.8f);
												this.mapChunkArray[num27, num28].doorN = true;
											}
											if (!mapChunk5.exitN)
											{
												GameObject gameObject10 = this.CreateSingleWall("WallHorizontal", gameObject3, vector5);
												gameObject10.transform.position = new Vector2(gameObject10.transform.position.x, gameObject10.transform.position.y + 4.8f);
											}
											else if (!mapChunk5.blockedN && !this.mapChunkArray[num29, num30 - 1].doorS)
											{
												GameObject gameObject11 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector5);
												gameObject11.transform.position = new Vector2(gameObject11.transform.position.x, gameObject11.transform.position.y + 4.8f);
												this.mapChunkArray[num29, num30].doorN = true;
											}
										}
									}
								}
								flag4 = num31 != 0 || this.gc.percentChance(30);
								if (flag4)
								{
									if (!mapChunk2.exitS)
									{
										GameObject gameObject12 = this.CreateSingleWall("WallHorizontal", gameObject3, vector2);
										gameObject12.transform.position = new Vector2(gameObject12.transform.position.x, gameObject12.transform.position.y - 4.8f);
									}
									else if (!mapChunk2.blockedS && !this.mapChunkArray[num20, num21 + 1].doorN)
									{
										GameObject gameObject13 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector2);
										gameObject13.transform.position = new Vector2(gameObject13.transform.position.x, gameObject13.transform.position.y - 4.8f);
										this.mapChunkArray[num20, num21].doorS = true;
									}
									if (num31 != 0)
									{
										if (!mapChunk3.exitS)
										{
											GameObject gameObject14 = this.CreateSingleWall("WallHorizontal", gameObject3, vector3);
											gameObject14.transform.position = new Vector2(gameObject14.transform.position.x, gameObject14.transform.position.y - 4.8f);
										}
										else if (!mapChunk3.blockedS && !this.mapChunkArray[num25, num26 + 1].doorN)
										{
											GameObject gameObject15 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector3);
											gameObject15.transform.position = new Vector2(gameObject15.transform.position.x, gameObject15.transform.position.y - 4.8f);
											this.mapChunkArray[num25, num26].doorS = true;
										}
										if (num32 == 4)
										{
											if (!mapChunk4.exitS)
											{
												GameObject gameObject16 = this.CreateSingleWall("WallHorizontal", gameObject3, vector4);
												gameObject16.transform.position = new Vector2(gameObject16.transform.position.x, gameObject16.transform.position.y - 4.8f);
											}
											else if (!mapChunk4.blockedS && !this.mapChunkArray[num27, num28 + 1].doorN)
											{
												GameObject gameObject17 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector4);
												gameObject17.transform.position = new Vector2(gameObject17.transform.position.x, gameObject17.transform.position.y - 4.8f);
												this.mapChunkArray[num27, num28].doorS = true;
											}
											if (!mapChunk5.exitS)
											{
												GameObject gameObject18 = this.CreateSingleWall("WallHorizontal", gameObject3, vector5);
												gameObject18.transform.position = new Vector2(gameObject18.transform.position.x, gameObject18.transform.position.y - 4.8f);
											}
											else if (!mapChunk5.blockedS && !this.mapChunkArray[num29, num30 + 1].doorN)
											{
												GameObject gameObject19 = this.CreateSingleWall("WallHorizontalSplit", gameObject3, vector5);
												gameObject19.transform.position = new Vector2(gameObject19.transform.position.x, gameObject19.transform.position.y - 4.8f);
												this.mapChunkArray[num29, num30].doorS = true;
											}
										}
									}
								}
								flag4 = num31 != 0 || this.gc.percentChance(30);
								if (flag4)
								{
									if (!mapChunk2.exitE)
									{
										GameObject gameObject20 = this.CreateSingleWall("WallVertical", gameObject3, vector2);
										gameObject20.transform.position = new Vector2(gameObject20.transform.position.x + 4.8f, gameObject20.transform.position.y);
									}
									else if (!mapChunk2.blockedE && !this.mapChunkArray[num20 + 1, num21].doorW)
									{
										GameObject gameObject21 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector2);
										gameObject21.transform.position = new Vector2(gameObject21.transform.position.x + 4.8f, gameObject21.transform.position.y);
										this.mapChunkArray[num20, num21].doorE = true;
									}
									if (num31 != 0)
									{
										if (!mapChunk3.exitE)
										{
											GameObject gameObject22 = this.CreateSingleWall("WallVertical", gameObject3, vector3);
											gameObject22.transform.position = new Vector2(gameObject22.transform.position.x + 4.8f, gameObject22.transform.position.y);
										}
										else if (!mapChunk3.blockedE && !this.mapChunkArray[num25 + 1, num26].doorW)
										{
											GameObject gameObject23 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector3);
											gameObject23.transform.position = new Vector2(gameObject23.transform.position.x + 4.8f, gameObject23.transform.position.y);
											this.mapChunkArray[num25, num26].doorE = true;
										}
										if (num32 == 4)
										{
											if (!mapChunk4.exitE)
											{
												GameObject gameObject24 = this.CreateSingleWall("WallVertical", gameObject3, vector4);
												gameObject24.transform.position = new Vector2(gameObject24.transform.position.x + 4.8f, gameObject24.transform.position.y);
											}
											else if (!mapChunk4.blockedE && !this.mapChunkArray[num27 + 1, num28].doorW)
											{
												GameObject gameObject25 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector4);
												gameObject25.transform.position = new Vector2(gameObject25.transform.position.x + 4.8f, gameObject25.transform.position.y);
												this.mapChunkArray[num27, num28].doorE = true;
											}
											if (!mapChunk5.exitE)
											{
												GameObject gameObject26 = this.CreateSingleWall("WallVertical", gameObject3, vector5);
												gameObject26.transform.position = new Vector2(gameObject26.transform.position.x + 4.8f, gameObject26.transform.position.y);
											}
											else if (!mapChunk5.blockedE && !this.mapChunkArray[num29 + 1, num30].doorW)
											{
												GameObject gameObject27 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector5);
												gameObject27.transform.position = new Vector2(gameObject27.transform.position.x + 4.8f, gameObject27.transform.position.y);
												this.mapChunkArray[num29, num30].doorE = true;
											}
										}
									}
								}
								flag4 = num31 != 0 || this.gc.percentChance(30);
								if (flag4)
								{
									if (!mapChunk2.exitW)
									{
										GameObject gameObject28 = this.CreateSingleWall("WallVertical", gameObject3, vector2);
										gameObject28.transform.position = new Vector2(gameObject28.transform.position.x - 4.8f, gameObject28.transform.position.y);
									}
									else if (!mapChunk2.blockedW && !this.mapChunkArray[num20 - 1, num21].doorE)
									{
										GameObject gameObject29 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector2);
										gameObject29.transform.position = new Vector2(gameObject29.transform.position.x - 4.8f, gameObject29.transform.position.y);
										this.mapChunkArray[num20, num21].doorW = true;
									}
									if (num31 != 0)
									{
										if (!mapChunk3.exitW)
										{
											GameObject gameObject30 = this.CreateSingleWall("WallVertical", gameObject3, vector3);
											gameObject30.transform.position = new Vector2(gameObject30.transform.position.x - 4.8f, gameObject30.transform.position.y);
										}
										else if (!mapChunk3.blockedW && !this.mapChunkArray[num25 - 1, num26].doorE)
										{
											GameObject gameObject31 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector3);
											gameObject31.transform.position = new Vector2(gameObject31.transform.position.x - 4.8f, gameObject31.transform.position.y);
											this.mapChunkArray[num25, num26].doorW = true;
										}
										if (num32 == 4)
										{
											if (!mapChunk4.exitW)
											{
												GameObject gameObject32 = this.CreateSingleWall("WallVertical", gameObject3, vector4);
												gameObject32.transform.position = new Vector2(gameObject32.transform.position.x - 4.8f, gameObject32.transform.position.y);
											}
											else if (!mapChunk4.blockedW && !this.mapChunkArray[num27 - 1, num28].doorE)
											{
												GameObject gameObject33 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector4);
												gameObject33.transform.position = new Vector2(gameObject33.transform.position.x - 4.8f, gameObject33.transform.position.y);
												this.mapChunkArray[num27, num28].doorW = true;
											}
											if (!mapChunk5.exitW)
											{
												GameObject gameObject34 = this.CreateSingleWall("WallVertical", gameObject3, vector5);
												gameObject34.transform.position = new Vector2(gameObject34.transform.position.x - 4.8f, gameObject34.transform.position.y);
											}
											else if (!mapChunk5.blockedW && !this.mapChunkArray[num29 - 1, num30].doorE)
											{
												GameObject gameObject35 = this.CreateSingleWall("WallVerticalSplit", gameObject3, vector5);
												gameObject35.transform.position = new Vector2(gameObject35.transform.position.x - 4.8f, gameObject35.transform.position.y);
												this.mapChunkArray[num29, num30].doorW = true;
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
							if (num17 < totalQuests && component3.description != "Generic" && component3.description != "Graveyard" && component3.description != "Bathroom")
							{
								int num43 = 0;
								if (this.gc.debugMode && this.gc.sessionDataBig.curLevelEndless <= 3 && this.gc.levelTheme > 0)
								{
									num43 = this.gc.levelTheme * 3;
								}
								int num44;
								if (this.gc.serverPlayer)
								{
									num44 = this.gc.sessionDataBig.curLevelEndless + num43 + this.FindExtraPlayers();
									if (num44 > 10)
									{
										num44 = 10;
									}
									this.clientDifficulty = num44;
								}
								else
								{
									num44 = this.clientDifficulty;
								}
								string text3 = this.gc.rnd.RandomSelect(string.Concat(new object[]
								{
									"ScenarioDifficultyLevel",
									num44,
									"Quest_",
									num17 + 1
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
								bool flag5 = false;
								IEnumerator enumerator2 = gameObject3.transform.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										object obj2 = enumerator2.Current;
										Transform transform3 = (Transform)obj2;
										if (transform3.name == text3 && transform3.childCount > 0)
										{
											flag5 = true;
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
								if (flag5)
								{
									if (component3.shape == 6 && this.gc.percentChance(80) && !component3.quested)
									{
										component3.giveQuest = num17 + 1;
										num17++;
									}
									else if (component3.shape == 5 && this.gc.percentChance(80) && !component3.quested)
									{
										component3.giveQuest = num17 + 1;
										num17++;
									}
									else if (component3.shape < 5 && !component3.quested)
									{
										component3.giveQuest = num17 + 1;
										num17++;
									}
								}
							}
						}
					}
				}
			}
		}
		if (this.gc.holeLevel)
		{
			GameObject holeChunk = this.gc.chunkLoad.holeChunk;
			for (int num45 = 0; num45 < this.levelSizeAxis; num45++)
			{
				for (int num46 = 0; num46 < this.levelSizeAxis; num46++)
				{
					if (this.mapChunkArray[num45, num46].chunkID == 0)
					{
						GameObject gameObject36 = global::UnityEngine.Object.Instantiate<GameObject>(holeChunk, base.transform.position, base.transform.rotation);
						gameObject36.transform.position = new Vector2(gameObject36.transform.position.x + this.chunkSize * (float)num45 - this.halfTileSize + this.halfChunkSize, gameObject36.transform.position.y - this.chunkSize * (float)num46 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
						gameObject36.name = "HoleChunk";
						gameObject36.transform.parent = this.gc.chunksNest.transform;
						gameObject36.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkN = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkS = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkE = false;
						gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkW = false;
						try
						{
							if (this.mapChunkArray[num45 + 1, num46].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num45 - 1, num46].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkW = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num45, num46 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkS = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num45, num46 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkN = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num45 + 1, num46 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkNE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num45 - 1, num46 - 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkNW = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num45 + 1, num46 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkSE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num45 - 1, num46 + 1].chunkID != 0)
							{
								gameObject36.transform.Find("Border").GetComponent<SpawnerWall>().chunkSW = true;
							}
						}
						catch
						{
						}
						gameObject36.name = string.Concat(new object[] { num45, ", ", num46, " - " });
					}
				}
			}
		}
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
			num = this.gc.networkManagerExtra.FindNumPlayers() - 1;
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
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gr.wallPrefabDic[wallType], myPlayfieldChunk.transform.position, base.transform.rotation);
		gameObject.name = "TestWall";
		gameObject.transform.parent = myPlayfieldChunk.transform;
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
				if (text == chunkData.description)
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
				if (text == component.description)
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
				if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Greenhouse" || text == "Farm" || text == "Arena" || text == "DanceClub" || text == "MusicHall" || text == "Arcade" || text == "Hotel" || text == "IceRink" || text == "Mall" || text == "MovieTheater" || text == "TVStation" || text == "CityPark" || text == "Church" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit" || text == "FireStation")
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
				if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Greenhouse" || text == "Farm" || text == "Arena" || text == "DanceClub" || text == "MusicHall" || text == "Arcade" || text == "Hotel" || text == "IceRink" || text == "Mall" || text == "MovieTheater" || text == "TVStation" || text == "CityPark" || text == "Church" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit")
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
			if (text == "Arena" || text == "DanceClub" || text == "MusicHall" || text == "Arcade" || text == "Hotel" || text == "IceRink" || text == "Mall" || text == "MovieTheater" || text == "TVStation" || text == "CityPark" || text == "Church" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit" || text == "FireStation")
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
				if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Greenhouse" || text == "Farm" || text == "Shack" || text == "Lab" || text == "Prison" || text == "Armory" || text == "Apartments" || text == "OfficeBuilding" || text == "DrugDen" || text == "House" || text == "Hospital" || text == "Bank" || text == "TVStation" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit")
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
		else if (this.gc.levelTheme == 4 && text != "Generic")
		{
			if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Farm" || text == "Shack" || text == "Prison" || text == "Armory" || text == "Apartments" || text == "OfficeBuilding" || text == "DrugDen" || text == "House" || text == "Casino" || text == "Bar" || text == "Arcade" || text == "MovieTheater" || text == "Arena" || text == "DanceClub" || text == "Hotel" || text == "Hideout")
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
		return true;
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
			this.NextLevel();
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
		if ((this.gc.sessionDataBig.challenges.Contains("Endless") || this.gc.sessionDataBig.challenges.Contains("Sandbox")) && ((!this.gc.level5Ready && this.gc.sessionDataBig.curLevel == 12) || (this.gc.level5Ready && this.gc.sessionDataBig.curLevel == 15)))
		{
			this.gc.sessionDataBig.curLevel = 1;
			Debug.Log("CURLEVEL_9: " + this.gc.sessionDataBig.curLevel);
			this.gc.sessionDataBig.curLevelEndless++;
		}
		else if ((this.gc.sessionDataBig.challenges.Contains("Endless") || this.gc.sessionDataBig.challenges.Contains("Sandbox")) && this.gc.sessionDataBig.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevel == 10)
		{
			this.gc.sessionDataBig.curLevel = 1;
			Debug.Log("CURLEVEL_9.5: " + this.gc.sessionDataBig.curLevel);
			this.gc.sessionDataBig.curLevelEndless++;
		}
		else
		{
			this.gc.sessionDataBig.curLevel++;
			this.gc.sessionDataBig.curLevelEndless++;
			Debug.Log("CURLEVEL_10: " + this.gc.sessionDataBig.curLevel);
		}
	}

	public void ContinueGame()
	{
		Debug.LogError("CONTINUE GAME");
		this.switchingLevel = true;
		this.gc.sessionDataBig.progressedToLevel2 = true;
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.ContinueGame();
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].fakeDead)
			{
				this.gc.playerAgentList[i].Networkdead = false;
			}
			else if (this.gc.playerAgentList[i].dead)
			{
				this.gc.playerAgentList[i].Networkdead = false;
				this.gc.playerAgentList[i].ghost = true;
				this.gc.playerAgentList[i].objectSprite.agentColorDirty = true;
				this.gc.playerAgentList[i].health = 0f;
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
		base.StartCoroutine(this.ContinueGame2());
	}

	private IEnumerator ContinueGame2()
	{
		this.gc.playerControl.cantPressButtons = true;
		if (this.gc.serverPlayer)
		{
			this.gc.sessionDataBig.restoringGame = true;
			this.gc.saveGame.Load(false, this.gc.multiplayerMode);
			while (!this.gc.saveGame.loadedGame)
			{
				yield return null;
			}
			this.gc.saveGame.loadedGame = false;
		}
		else
		{
			this.gc.sessionDataBig.restoringGame = true;
			this.gc.saveGame.LoadClient(false);
			while (!this.gc.saveGame.loadedGame)
			{
				yield return null;
			}
			this.gc.saveGame.loadedGame = false;
		}
		this.gc.sessionData.gotData = true;
		this.gc.sessionDataBig.nextLevelType = "Normal";
		if (this.gc.serverPlayer)
		{
			this.gc.loadLevel.IncreaseLevel();
		}
		this.gc.audioHandler.MusicFade();
		this.gc.alienFX.ReturnToNormal();
		this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsClose();
		this.gc.SetTimeScaleZero();
		yield break;
	}

	public void NextLevel()
	{
		if (!this.switchingLevel)
		{
			Debug.Log("NextLevel");
			this.switchingLevel = true;
			this.gc.sessionDataBig.progressedToLevel2 = true;
			if (this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.NextLevel();
			}
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].fakeDead)
				{
					this.gc.playerAgentList[i].Networkdead = false;
				}
				else if (this.gc.playerAgentList[i].dead)
				{
					this.gc.playerAgentList[i].Networkdead = false;
					this.gc.playerAgentList[i].ghost = true;
					this.gc.playerAgentList[i].objectSprite.agentColorDirty = true;
					this.gc.playerAgentList[i].health = 0f;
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
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				if (this.gc.multiplayerMode)
				{
					this.gc.sessionData.Store(this.gc.playerAgentList[j].playerColor, null, true);
				}
				else
				{
					this.gc.sessionData.Store(this.gc.playerAgentList[j].isPlayer, null, true);
				}
			}
			if (this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial")
			{
				this.gc.saveGame.Save();
			}
			this.gc.sessionDataBig.nextLevelType = "Normal";
			this.gc.analyticsFunctions.SendData("EndLevel");
			this.gc.playerControl.cantPressButtons = true;
			this.IncreaseLevel();
			this.gc.audioHandler.MusicFade();
			this.gc.alienFX.ReturnToNormal();
			this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsClose();
			this.gc.SetTimeScaleZero();
		}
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

	public void RestartGame(int myLevel)
	{
		this.restartingGame = true;
		if (myLevel == 101 || this.gc.levelType == "Tutorial" || this.reallyMustDoSceneChange)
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
				if (this.gc.networkManagerExtra.nextCharacter[agent.playerColor - 1] == string.Empty || this.gc.networkManagerExtra.nextCharacter[agent.playerColor - 1] == null)
				{
					this.gc.networkManagerExtra.nextCharacter[agent.playerColor - 1] = agent.agentName;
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
		this.gc.sessionDataBig.curLevel = myLevel;
		Debug.Log("CURLEVEL_11: " + this.gc.sessionDataBig.curLevel);
		this.gc.sessionDataBig.curLevelEndless = myLevel;
		if (this.gc.sessionDataBig.dailyRun)
		{
			this.gc.sessionDataBig.newCharacter = this.gc.sessionDataBig.dailyRunInitialCharacter;
		}
		if (this.gc.levelType != "Tutorial")
		{
			this.gc.sessionData.ClearData();
		}
		this.gc.sessionData.ClearDebt();
		this.gc.sessionData.ClearNPCData();
		this.gc.sessionData.gotData = false;
		this.gc.sessionData.usedChunks.Clear();
		if (this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
		{
			this.gc.sessionDataBig.challenges.Clear();
			for (int k = 0; k < this.gc.sessionDataBig.originalChallenges.Count; k++)
			{
				this.gc.sessionDataBig.challenges.Add(this.gc.sessionDataBig.originalChallenges[k]);
			}
		}
		this.gc.alienFX.ReturnToNormal();
		if (this.gc.sessionDataBig.loadoutNuggetsSpent > 0)
		{
			if (myLevel == 101 || myLevel == 0)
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
					Debug.LogError("EXCEED2");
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
		this.gc.SetDailyRunText();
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
				}
			}
			else
			{
				this.gc.sessionDataBig.curLevel = 0;
				this.gc.sessionDataBig.curLevelEndless = 0;
				this.gc.sessionDataBig.ResetCharacterLooks();
				this.gc.sessionDataBig.nextLevelType = "Tutorial";
			}
		}
		else
		{
			this.gc.sessionDataBig.nextLevelType = "HomeBase";
			this.gc.sessionDataBig.elevatorLevel = -1;
			try
			{
				for (int l = 0; l < this.gc.playerAgentList.Count; l++)
				{
					this.gc.sessionDataBig.homeBaseCustomCharacter[this.gc.playerAgentList[l].isPlayer] = this.gc.playerAgentList[l].customCharacterData;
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
					this.gc.playerAgent.NetworkagentName = "ShapeShifter";
				}
				this.gc.sessionDataBig.newCharacter = this.gc.playerAgent.agentName;
			}
			this.gc.playerControl.cantPressButtons = true;
			this.gc.audioHandler.MusicFade();
			this.gc.mainGUI.fader.GetComponent<Fader>().FadeOut();
			this.gc.mainTimeScale = 0f;
		}
		else if (this.gc.coopMode)
		{
			if (this.gc.sessionDataBig.newCharacter == string.Empty)
			{
				if (this.gc.playerAgent.possessing)
				{
					this.gc.playerAgent.NetworkagentName = "ShapeShifter";
				}
				this.gc.sessionDataBig.newCharacter = this.gc.playerAgent.agentName;
			}
			if (this.gc.sessionDataBig.newCharacter2 == string.Empty)
			{
				if (this.gc.playerAgent2.possessing)
				{
					this.gc.playerAgent2.NetworkagentName = "ShapeShifter";
				}
				this.gc.sessionDataBig.newCharacter2 = this.gc.playerAgent2.agentName;
			}
			this.gc.playerControl.cantPressButtons = true;
			this.gc.audioHandler.MusicFade();
			this.gc.mainGUI.fader.GetComponent<Fader>().FadeOut();
			this.gc.mainTimeScale = 0f;
		}
		else if (this.gc.fourPlayerMode)
		{
			if (this.gc.sessionDataBig.newCharacter == string.Empty)
			{
				if (this.gc.playerAgent.possessing)
				{
					this.gc.playerAgent.NetworkagentName = "ShapeShifter";
				}
				this.gc.sessionDataBig.newCharacter = this.gc.playerAgent.agentName;
			}
			if (this.gc.playerAgent2 != null)
			{
				if (this.gc.sessionDataBig.newCharacter2 == string.Empty)
				{
					if (this.gc.playerAgent2.possessing)
					{
						this.gc.playerAgent2.NetworkagentName = "ShapeShifter";
					}
					this.gc.sessionDataBig.newCharacter2 = this.gc.playerAgent2.agentName;
				}
				if (this.gc.sessionDataBig.newCharacter3 == string.Empty)
				{
					if (this.gc.playerAgent3.possessing)
					{
						this.gc.playerAgent3.NetworkagentName = "ShapeShifter";
					}
					this.gc.sessionDataBig.newCharacter3 = this.gc.playerAgent3.agentName;
				}
				if (this.gc.sessionDataBig.newCharacter4 == string.Empty && !this.gc.sessionDataBig.threePlayer)
				{
					if (this.gc.playerAgent4.possessing)
					{
						this.gc.playerAgent4.NetworkagentName = "ShapeShifter";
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
			this.gc.playerControl.cantPressButtons = true;
			this.gc.audioHandler.MusicFade();
			this.gc.mainGUI.fader.GetComponent<Fader>().FadeOut();
			this.gc.mainTimeScale = 0f;
		}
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
		this.gc.sessionDataBig.elevatorLevel = -1;
		this.gc.sessionData.ClearData();
		this.gc.sessionData.ClearNPCData();
		this.gc.sessionData.gotData = false;
		this.gc.sessionData.usedChunks.Clear();
		this.gc.sessionDataBig.challenges.Clear();
		this.gc.sessionDataBig.originalChallenges.Clear();
		this.gc.sessionDataBig.startedGame = false;
		this.gc.sessionDataBig.passwordProtection = false;
		this.gc.sessionDataBig.dailyRun = false;
		this.gc.sessionDataBig.nextLevelType = "Normal";
		this.gc.sessionDataBig.coopMode = false;
		this.gc.sessionDataBig.fourPlayerMode = false;
		this.gc.sessionDataBig.threePlayer = false;
		this.gc.sessionDataBig.dailyRun = false;
		this.gc.sessionDataBig.restoringGame = false;
		this.gc.sessionDataBig.comingFromElevator = false;
		this.gc.sessionDataBig.userSetSeed = string.Empty;
		this.gc.sessionDataBig.multiplayerMode = false;
		this.gc.sessionDataBig.banList.Clear();
	}

	public void ResetStatics()
	{
		try
		{
			BarbedWire.recentlyHitAgents.Clear();
		}
		catch
		{
		}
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
			Fire.recentlyHitAgents.Clear();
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
			KillerPlant.recentlyHitAgents.Clear();
		}
		catch
		{
		}
		try
		{
			MineCart.recentlyHitAgents.Clear();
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
			Refrigerator.recentlyHitAgents.Clear();
		}
		catch
		{
		}
		try
		{
			SawBlade.recentlyHitAgents.Clear();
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
			Train.recentlyHitAgents.Clear();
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
			NetworkVisibilityPlayer.primaryObserversList.Clear();
		}
		catch
		{
		}
	}

	public void QuitToMainMenu(string quitReason)
	{
		Debug.Log("QuitToMainMenu");
		if (!this.gc.serverPlayer && this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial" && this.gc.loadComplete)
		{
			this.gc.sessionData.Store(this.gc.playerAgent.playerColor, null, false);
			this.gc.saveGame.Save();
		}
		this.restartingGame = true;
		this.QuitToMainMenuClearStuff();
		this.ResetStatics();
		this.gc.sessionDataBig.newCharacter = string.Empty;
		this.gc.sessionDataBig.newCharacter2 = string.Empty;
		this.gc.sessionDataBig.customData1 = null;
		this.gc.sessionDataBig.customData2 = null;
		this.gc.sessionDataBig.customData3 = null;
		this.gc.sessionDataBig.customData4 = null;
		this.gc.sessionDataBig.quitToMainMenuReason = quitReason;
		if (!this.gc.sessionDataBig.finishedTutorial)
		{
			this.gc.sessionDataBig.finishedTutorial = true;
			this.gc.unlocks.SaveUnlockData();
		}
		base.StartCoroutine(this.QuitToMainMenu2());
		this.gc.menuGUI.transform.Find("BlackScreen").GetComponent<CanvasGroup>().alpha = 1f;
		this.gc.menuGUI.transform.Find("BlackScreen").GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.gc.audioHandler.StopAllSounds();
		this.gc.audioHandler.MusicStop();
		this.gc.alienFX.ReturnToNormal();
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
		this.gc.playerControl.cantPressButtons = true;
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
		if (!this.gc.proTip.protipOnScreen)
		{
			yield return null;
		}
		if (!this.gc.multiplayerMode)
		{
			Debug.Log("Instantiate NetworkManager (LoadLevel)");
			this.gc.InstantiateNetworkManager();
			this.gc.loadLevel.LoadScene("MainGame");
		}
		else
		{
			Debug.Log("MULTIPLAYER QUIT");
			this.gc.sessionDataBig.multiplayerMode = false;
			if (this.gc.serverPlayer)
			{
				this.gc.sessionDataBig.progressedToLevel2 = false;
				this.gc.networkManagerExtra.StopHostingExtra();
				Debug.Log("StopHost");
				this.gc.loadLevel.LoadScene("MainGame");
			}
			else
			{
				this.gc.networkManagerExtra.StopClientingExtra();
				SceneManager.LoadScene("MainGame");
			}
		}
		yield break;
	}

	public void LoadScene(string sceneName)
	{
		this.gc.sessionData.StopAllCoroutines();
		this.gc.sessionDataBig.StopAllCoroutines();
		SceneManager.LoadScene(sceneName);
	}

	private IEnumerator MultQuitFailSafe()
	{
		for (int i = 0; i < 120; i++)
		{
			yield return null;
		}
		Debug.Log("Used StopClient FailSafe");
		this.gc.loadLevel.LoadScene("MainGame");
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
