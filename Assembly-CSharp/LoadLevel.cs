using System;
using System.Collections;
using System.Collections.Generic;
using Light2D;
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

	public List<Chunk> levelChunks = new List<Chunk>();

	private Minimap minimap;

	private Minimap minimapBig;

	public TileInfo tileInfo;

	public Quests quests;

	public Relationships relationships;

	public List<GameObject> spawners = new List<GameObject>();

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

	public List<int> usedChunksBeforeLevelLoad;

	public MapChunk[,] mapChunkArray;

	private MapChunk mapChunk1;

	public Chunk staticChunk;

	private float tileSize = 0.64f;

	private float halfTileSize = 0.32f;

	private float chunkSize = 10.24f;

	public float halfChunkSize = 5.12f;

	private float tileSizeMod;

	private int levelNorth;

	private int levelSouth;

	private int levelEast;

	private int levelWest;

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

	public GameObject barsPrefab;

	public GameObject barbedWirePrefab;

	public GameObject agentPrefab;

	public GameObject itemPrefab;

	public GameObject patrolPointPrefab;

	public GameObject o_TrashCanPrefab;

	public float totalAISpeedOffset;

	private bool spawnFromPreviousLevel;

	public bool recentlyStartedLevel;

	public bool readyForSetupMore2;

	public List<OneOfEachTracker> oneOfEachList = new List<OneOfEachTracker>();

	public bool hasSetLevelTheme;

	public Color originalLightingRendererColor;

	public Color32 originalLightingAmbientColor;

	public bool settingNewLightingRenderer;

	public Color newLightingRendererColor;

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
			if (!this.gc.sessionData.gotData)
			{
				Debug.Log("Client - CmdRetrieveUsedChunks");
				this.gc.playerAgent.objectMult.CallCmdRetrieveUsedChunks();
			}
			else
			{
				this.loadStuff2();
			}
		}
		else
		{
			this.gc.pvp = this.gc.sessionDataBig.pvp;
			this.loadStuff2();
		}
	}

	public void loadStuff2()
	{
		if (this.gc.sessionData.gotData && this.gc.serverPlayer)
		{
			this.gc.sessionData.RetrieveSeeds();
		}
		for (int i = 0; i < this.gc.sessionData.usedChunks.Count; i++)
		{
			this.usedChunksBeforeLevelLoad.Add(this.gc.sessionData.usedChunks[i]);
		}
		if (this.gc.levelType != "Tutorial")
		{
			this.gc.tutorial.enabled = false;
		}
		if (this.randomSeedNum == 0)
		{
			if (this.gc.sessionDataBig.dailyRun)
			{
				this.randomSeedNum = this.gc.sessionDataBig.dailyRunSeed.GetHashCode();
				Debug.Log("Letter Seed: " + this.gc.sessionDataBig.dailyRunSeed);
				Debug.Log("Num Seed: " + this.randomSeedNum);
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else if (this.gc.sessionDataBig.userSetSeed != string.Empty && this.gc.sessionDataBig.userSetSeed != null)
			{
				this.randomSeedNum = this.gc.sessionDataBig.userSetSeed.GetHashCode();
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
				Debug.Log("Letter Seed: " + this.gc.seedString);
				Debug.Log("Num Seed: " + this.randomSeedNum);
				global::UnityEngine.Random.InitState(this.randomSeedNum);
			}
			else
			{
				string text = string.Empty;
				for (int j = 0; j < 8; j++)
				{
					int num = global::UnityEngine.Random.Range(0, 26);
					char c = (char)(97 + num);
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
		Debug.Log("RANDOM NUMBER: " + global::UnityEngine.Random.Range(0, 1000));
		this.gc.rnd.LoadRandomnessEarly();
		if (this.gc.sessionData.gotData || this.gc.debugMode || this.gc.sessionDataBig.startedGame)
		{
			if (this.gc.levelType == "Attract")
			{
				this.gc.movie.gameObject.SetActive(true);
				this.gc.movie.PlayMovie();
				this.gc.playerControl.cantPressGameplayButtonsP[0] = 1;
				this.gc.playerControl.cantPressGameplayButtonsP[1] = 1;
				this.gc.mainGUI.transform.Find("PressStart").gameObject.SetActive(true);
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
			}
			else if (this.gc.levelType == "HomeBase" || (!this.gc.debugMode && this.gc.sessionDataBig.curLevel == 0) || (this.gc.debugMode && this.gc.startInHomeBase && this.gc.sessionDataBig.curLevel == 0))
			{
				this.gc.levelType = "HomeBase";
				if (!this.gc.serverPlayer)
				{
					this.gc.sessionDataBig.curLevel = this.gc.playerAgent.objectMultExtra.curLevel;
					this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.objectMultExtra.curLevelEndless;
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
				if (this.gc.unlocks.IsUnlocked("ShootingGallery", "HomeBase"))
				{
				}
			}
			else if (this.gc.staticChunk == string.Empty)
			{
				if (!this.gc.serverPlayer)
				{
					this.gc.sessionDataBig.curLevel = this.gc.playerAgent.objectMultExtra.curLevel;
					this.gc.sessionDataBig.curLevelEndless = this.gc.playerAgent.objectMultExtra.curLevelEndless;
				}
				else if (this.gc.sessionDataBig.curLevel == 0)
				{
					this.gc.sessionDataBig.curLevel = 1;
					this.gc.sessionDataBig.curLevelEndless = 1;
				}
				this.SetLevelTheme();
				this.CreateInitialMap();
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
				}
			}
			else if (this.gc.staticChunk != string.Empty)
			{
				GameObject gameObject3 = Resources.Load<GameObject>(this.gc.staticChunk);
				GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject3, base.transform.position, base.transform.rotation);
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
				Chunk component3 = gameObject4.GetComponent<Chunk>();
				component3.chunkID = 0;
				component3.chunkX = 1;
				component3.chunkY = 1;
				int num2 = this.gc.Choose<int>(0, 1, new int[0]);
				string text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
				string text3 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
				if (num2 == 1)
				{
					gameObject4.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
					component3.chunkRotate = num2;
				}
				if (text2 == "Reverse")
				{
					gameObject4.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
					component3.chunkDirX = text2;
				}
				if (text3 == "Reverse")
				{
					gameObject4.transform.localScale = new Vector3(gameObject4.transform.localScale.x, -0.01f, 1f);
					component3.chunkDirY = text3;
				}
			}
		}
		this.SetLevelTheme();
		this.gc.findFloorName();
		Debug.Log("RANDOM NUMBER 1.4: " + global::UnityEngine.Random.Range(0, 1000));
		for (int k = 0; k < this.levelSizeAxis; k++)
		{
			for (int l = 0; l < this.levelSizeAxis; l++)
			{
				if (this.mapChunkArray[k, l].chunkID != 0)
				{
				}
			}
		}
		Debug.Log("RANDOM NUMBER 1.5: " + global::UnityEngine.Random.Range(0, 1000));
		Debug.Log("Spawners Length: " + this.spawners.Count);
		for (int m = 0; m < this.spawners.Count; m++)
		{
			GameObject gameObject5 = this.spawners[m];
			int num3 = global::UnityEngine.Random.Range(m, this.spawners.Count);
			this.spawners[m] = this.spawners[num3];
			this.spawners[num3] = gameObject5;
		}
		Debug.Log("RANDOM NUMBER 1.6: " + global::UnityEngine.Random.Range(0, 1000));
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
		Debug.Log("RANDOM NUMBER 2: " + global::UnityEngine.Random.Range(0, 1000));
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		foreach (GameObject gameObject8 in this.spawners)
		{
			Spawner component5 = gameObject8.GetComponent<Spawner>();
			if (component5.spawnerType == "Wall")
			{
				component5.DetermineSpawnType();
				num4++;
			}
		}
		Debug.Log(string.Concat(new object[]
		{
			"RANDOM NUMBER 2.5: ",
			global::UnityEngine.Random.Range(0, 1000),
			" - ",
			num4
		}));
		foreach (GameObject gameObject9 in this.spawners)
		{
			Spawner component6 = gameObject9.GetComponent<Spawner>();
			if (component6.spawnerType == "Floor")
			{
				component6.DetermineSpawnType();
				num5++;
			}
		}
		if ((this.gc.levelTheme == 1 || this.gc.levelTheme == 3) && this.gc.staticChunk == string.Empty)
		{
			this.gc.tileInfo.PlaceTracks();
		}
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
			for (int n = 0; n < randomList.elementListDefinition.Count; n++)
			{
				RandomElement randomElement = randomList.elementListDefinition[n];
				SyringeReference syringeReference = new SyringeReference();
				syringeReference.myEffect = randomElement.rName;
				int num7 = global::UnityEngine.Random.Range(0, this.gc.syringeColorsAvailable.Count - 1);
				syringeReference.myColor = this.gc.syringeColorsAvailable[num7];
				this.gc.syringeReferences.Add(syringeReference);
				this.gc.sessionData.syringeReferences.Add(syringeReference);
				this.gc.syringeColorsAvailable.RemoveAt(num7);
			}
		}
		else if (this.gc.multiplayerMode)
		{
			RandomList randomList2 = this.gc.randomSelection.randomListTable["SyringeContents"];
			for (int num8 = 0; num8 < randomList2.elementListDefinition.Count; num8++)
			{
				int num9 = global::UnityEngine.Random.Range(0, this.gc.syringeColorsAvailable.Count - 1);
			}
		}
		Debug.Log("RANDOM NUMBER 4: " + global::UnityEngine.Random.Range(0, 1000));
		if (this.gc.serverPlayer || this.gc.levelType == "HomeBase")
		{
			foreach (GameObject gameObject10 in this.spawners)
			{
				Spawner component7 = gameObject10.GetComponent<Spawner>();
				if (component7.spawnerType != "Wall" && component7.spawnerType != "Floor" && component7.spawnerType != "Light")
				{
					component7.DetermineSpawnType();
				}
			}
		}
		Debug.Log("RANDOM NUMBER 4.5: " + global::UnityEngine.Random.Range(0, 1000));
		foreach (GameObject gameObject11 in this.spawners)
		{
			Spawner component8 = gameObject11.GetComponent<Spawner>();
			if (component8.spawnerType == "Light")
			{
				component8.DetermineSpawnType();
				num6++;
			}
		}
		Debug.Log("RANDOM NUMBER 5: " + global::UnityEngine.Random.Range(0, 1000));
		for (int num10 = 0; num10 < this.levelSizeAxis; num10++)
		{
			for (int num11 = 0; num11 < this.levelSizeAxis; num11++)
			{
				for (int num12 = num10 * 16; num12 < num10 * 16 + 16; num12++)
				{
					for (int num13 = 160 - num11 * 16; num13 > 160 - num11 * 16 - 16; num13--)
					{
						if (num12 == 0 || num13 == 160 || num12 == (this.levelSizeAxis - 1) * 16 + 16 - 1 || num13 == 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
						{
							this.tilemapWalls.ClearTile(num12, num13 - 1, 0);
							this.tileInfo.tileArray[num12, num13 - 1].wallMaterialOffset = 0;
							this.tileInfo.tileArray[num12, num13 - 1].wallMaterialOffsetTop = 0;
							this.tileInfo.tileArray[num12, num13 - 1].wallMaterial = string.Empty;
							this.tilemapFloors.SetTile(num12, num13 - 1, 0, 206);
							this.tilemapFloors2.SetTile(num12, num13 - 1, 0, 206);
							this.tileInfo.tileArray[num12, num13 - 1].hole = true;
							if (num13 == 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1 && num12 != 0 && num12 != (this.levelSizeAxis - 1) * 16 + 16 - 1)
							{
								this.tilemapFloors.SetTile(num12, num13 - 1, 0, this.gc.Choose<int>(194, 208, new int[] { 209, 210, 211 }));
							}
							else
							{
								this.tilemapFloors.SetTile(num12, num13 - 1, 0, 193);
							}
							this.tileInfo.tileArray[num12, num13 - 1].floorMaterialOffset = 192;
							this.tileInfo.tileArray[num12, num13 - 1].floorMaterial = "Hole";
						}
					}
				}
			}
		}
		if (this.gc.levelShape == 0)
		{
			for (int num14 = 0; num14 < this.levelSizeAxis; num14++)
			{
				for (int num15 = 0; num15 < this.levelSizeAxis; num15++)
				{
					for (int num16 = num14 * 16; num16 < num14 * 16 + 16; num16++)
					{
						for (int num17 = 160 - num15 * 16; num17 > 160 - num15 * 16 - 16; num17--)
						{
							if (num16 % 16 == 15 && num17 % 16 == 0)
							{
								if (this.tileInfo.tileArray[num16, num17 - 1].wallMaterial != string.Empty && this.tileInfo.tileArray[num16 + 1, num17].wallMaterial != string.Empty && this.tileInfo.tileArray[num16 - 1, num17 - 1].wallMaterial != string.Empty && this.tileInfo.tileArray[num16 - 1, num17 - 2].wallMaterial != string.Empty && this.tileInfo.tileArray[num16, num17 - 2].wallMaterial != string.Empty && this.tileInfo.tileArray[num16 + 1, num17 - 1].wallMaterial == string.Empty && this.tileInfo.tileArray[num16, num17].wallMaterial == string.Empty && this.tileInfo.tileArray[num16, num17].wallMaterial == string.Empty && this.tileInfo.tileArray[num16 - 1, num17].wallMaterial == string.Empty)
								{
									int num18 = 0;
									if (this.gc.levelTheme == 0)
									{
										num18 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 1)
									{
										num18 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 2)
									{
										num18 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 3)
									{
										num18 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 4)
									{
										num18 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
									}
									this.tilemapWalls.ClearTile(num16, num17 - 1, 0);
									this.tileInfo.tileArray[num16, num17 - 1].wallMaterialOffset = 0;
									this.tileInfo.tileArray[num16, num17 - 1].wallMaterialOffsetTop = 0;
									this.tileInfo.tileArray[num16, num17 - 1].wallMaterial = string.Empty;
									this.tilemapFloors2.SetTile(num16, num17 - 1, 0, num18);
									this.tilemapWalls.ClearTile(num16 + 1, num17, 0);
									this.tileInfo.tileArray[num16 + 1, num17].wallMaterialOffset = 0;
									this.tileInfo.tileArray[num16 + 1, num17].wallMaterialOffsetTop = 0;
									this.tileInfo.tileArray[num16 + 1, num17].wallMaterial = string.Empty;
									this.tilemapFloors2.SetTile(num16 + 1, num17, 0, num18);
								}
							}
							else if (num16 % 16 == 0 && num17 % 16 == 0 && this.tileInfo.tileArray[num16, num17 - 1].wallMaterial != string.Empty && this.tileInfo.tileArray[num16 + 1, num17 - 1].wallMaterial != string.Empty && this.tileInfo.tileArray[num16 + 1, num17 - 2].wallMaterial != string.Empty && this.tileInfo.tileArray[num16, num17 - 2].wallMaterial != string.Empty && this.tileInfo.tileArray[num16 - 1, num17].wallMaterial != string.Empty && this.tileInfo.tileArray[num16 - 1, num17 - 2].wallMaterial == string.Empty && this.tileInfo.tileArray[num16 - 1, num17 - 1].wallMaterial == string.Empty && this.tileInfo.tileArray[num16, num17].wallMaterial == string.Empty && this.tileInfo.tileArray[num16 + 1, num17].wallMaterial == string.Empty)
							{
								int num19 = 0;
								if (this.gc.levelTheme == 0)
								{
									num19 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 1)
								{
									num19 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 2)
								{
									num19 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 3)
								{
									num19 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
								}
								else if (this.gc.levelTheme == 4)
								{
									num19 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
								}
								this.tilemapWalls.ClearTile(num16, num17 - 1, 0);
								this.tileInfo.tileArray[num16, num17 - 1].wallMaterialOffset = 0;
								this.tileInfo.tileArray[num16, num17 - 1].wallMaterialOffsetTop = 0;
								this.tileInfo.tileArray[num16, num17 - 1].wallMaterial = string.Empty;
								this.tilemapFloors2.SetTile(num16, num17 - 1, 0, num19);
								this.tilemapWalls.ClearTile(num16 - 1, num17, 0);
								this.tileInfo.tileArray[num16 - 1, num17].wallMaterialOffset = 0;
								this.tileInfo.tileArray[num16 - 1, num17].wallMaterialOffsetTop = 0;
								this.tileInfo.tileArray[num16 - 1, num17].wallMaterial = string.Empty;
								this.tilemapFloors2.SetTile(num16 - 1, num17, 0, num19);
							}
						}
					}
				}
			}
		}
		Debug.Log("RANDOM NUMBER 6: " + global::UnityEngine.Random.Range(0, 1000));
		this.tileInfo.SetupWallTiles();
		this.tileInfo.SetupFloorTiles();
		GameObject[] array = GameObject.FindGameObjectsWithTag("ChunkHelper");
		foreach (GameObject gameObject12 in array)
		{
			global::UnityEngine.Object.Destroy(gameObject12);
		}
		Debug.Log("RANDOM NUMBER 7: " + global::UnityEngine.Random.Range(0, 1000));
		base.StartCoroutine(this.SetupMore());
	}

	public void SetLevelTheme()
	{
		if (!this.hasSetLevelTheme)
		{
			this.hasSetLevelTheme = true;
			if (this.gc.sessionDataBig.curLevel >= 4 && this.gc.sessionDataBig.curLevel <= 6)
			{
				this.gc.levelTheme = 1;
			}
			else if (this.gc.sessionDataBig.curLevel >= 7 && this.gc.sessionDataBig.curLevel <= 9)
			{
				this.gc.levelTheme = 2;
			}
			else if (this.gc.sessionDataBig.curLevel >= 10 && this.gc.sessionDataBig.curLevel <= 12)
			{
				this.gc.levelTheme = 3;
			}
			else if (this.gc.sessionDataBig.curLevel >= 13 && this.gc.sessionDataBig.curLevel <= 15)
			{
				this.gc.levelTheme = 4;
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
					for (int m = i * 16; m < i * 16 + 16; m++)
					{
						for (int n = 160 - j * 16; n > 160 - j * 16 - 16; n--)
						{
							if (m != 0 && n != 160 && m != (this.levelSizeAxis - 1) * 16 + 16 - 1 && n != 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
							{
								int num2 = 0;
								int num3 = 0;
								switch (this.gc.levelTheme)
								{
								case 0:
									num2 = 72;
									num3 = 140;
									break;
								case 1:
									num2 = 244;
									num3 = 1015;
									break;
								case 2:
									num2 = 220;
									num3 = 1085;
									break;
								case 3:
									num2 = 228;
									num3 = 1155;
									break;
								case 4:
									num2 = 236;
									num3 = 1225;
									break;
								}
								this.tilemapWalls.SetTile(m, n - 1, 0, 0);
								this.tileInfo.tileArray[m, n - 1].wallMaterialOffset = num2;
								this.tileInfo.tileArray[m, n - 1].wallMaterialOffsetTop = num3;
								this.tileInfo.tileArray[m, n - 1].wallFrontVariation = true;
								this.tileInfo.tileArray[m, n - 1].wallMaterial = "Border";
								int num4 = global::UnityEngine.Random.Range(0, 0);
								this.tilemapFloors2.SetTile(m, n - 1, 0, num4);
								this.tileInfo.tileArray[m, n - 1].chunkID = this.mapChunkArray[i, j].chunkID;
							}
						}
					}
				}
			}
		}
	}

	public IEnumerator SetupMore()
	{
		Debug.Log("RANDOM NUMBER 8: " + global::UnityEngine.Random.Range(0, 1000));
		this.gc.proTip.IncreaseLoadAmount();
		if (((!this.gc.mainGUI.menuGUI.titleScreen && this.gc.sessionDataBig.curLevel > 0) || this.gc.levelType == "Attract" || this.gc.levelType == "HomeBase" || this.gc.levelType == "Tutorial") && (!this.gc.debugMode || this.gc.musicOn))
		{
			this.gc.audioHandler.MusicLoad();
		}
		foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
		{
			ObjectReal value = keyValuePair.Value;
			bool flag = false;
			if (value.objectName == "Door")
			{
				flag = true;
			}
			if (value.objectName == "Window")
			{
				flag = true;
			}
			if (flag)
			{
				if (value.objectName == "Door")
				{
					this.ClearDoorWindowWalls("Door", value.tr.position.x, value.tr.position.y);
					if (this.gc.serverPlayer && !this.gc.tileInfo.doorPositions.Contains(new Vector2(value.tr.position.x, value.tr.position.y)))
					{
						this.gc.tileInfo.doorPositions.Add(new Vector2(value.tr.position.x, value.tr.position.y));
					}
				}
				else if (value.objectName == "Window")
				{
					if (value.direction == "N" || value.direction == "S")
					{
						this.ClearDoorWindowWalls("WindowNS", value.tr.position.x, value.tr.position.y);
						if (this.gc.serverPlayer && !this.gc.tileInfo.windowPositionsNS.Contains(new Vector2(value.tr.position.x, value.tr.position.y)))
						{
							this.gc.tileInfo.windowPositionsNS.Add(new Vector2(value.tr.position.x, value.tr.position.y));
						}
					}
					else
					{
						this.ClearDoorWindowWalls("WindowEW", value.tr.position.x, value.tr.position.y);
						if (this.gc.serverPlayer && !this.gc.tileInfo.windowPositionsEW.Contains(new Vector2(value.tr.position.x, value.tr.position.y)))
						{
							this.gc.tileInfo.windowPositionsEW.Add(new Vector2(value.tr.position.x, value.tr.position.y));
						}
					}
				}
			}
		}
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealListTemp.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealListTemp[i];
				this.gc.playfieldObjectDic.Remove(objectReal.UID);
				this.gc.objectRealDic.Remove(objectReal.objectRealID);
				this.gc.objectRealList.Remove(objectReal);
				this.gc.objectRealListActive.Remove(objectReal);
				this.gc.objectRealListAnimator.Remove(objectReal);
				this.gc.objectRealListUpdate.Remove(objectReal);
				global::UnityEngine.Object.Destroy(objectReal.gameObject);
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
			tileInfo.SetupWallTile(tileData.posX + 1, tileData.posY, string.Empty);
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
			tileInfo.SetupWallTile(tileData.posX - 1, tileData.posY, string.Empty);
		}
		tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearDoorGeneral = true;
		tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearDoorGeneral = true;
		tileInfo.tileArray[tileData.posX, tileData.posY + 1].isNearDoorGeneral = true;
		tileInfo.tileArray[tileData.posX, tileData.posY - 1].isNearDoorGeneral = true;
		if (objectType == "Door")
		{
			tileInfo.tileArray[tileData.posX, tileData.posY].wallMaterial = "Door";
		}
		if (objectType == "WindowEW")
		{
			tileInfo.tileArray[tileData.posX, tileData.posY + 1].isNearWindowS = 1;
			tileInfo.SetupWallTile(tileData.posX, tileData.posY + 1, "change");
		}
		if (objectType == "WindowNS" || objectType == "WindowEW")
		{
			tileInfo.tileArray[tileData.posX, tileData.posY].wallMaterial = "Window";
		}
		tileInfo.SetupWallTile(tileData.posX, tileData.posY, "change");
		if (objectType == "WindowNS")
		{
			tileInfo.tilemapWalls.SetTile(tileData.posX, tileData.posY, 0, 1 + tileInfo.tileArray[tileData.posX + 1, tileData.posY].wallMaterialOffset + 6);
		}
	}

	public void SetupMore2()
	{
		Debug.Log("SETUPMORE2");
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
			for (int i = 0; i < this.gc.agentListWithBackups.Count; i++)
			{
				Agent agent = this.gc.agentListWithBackups[i];
				if (agent.isPlayer == 0 && agent.npcFromPreviousLevel == 0)
				{
					agent.relationships.SetupInterests();
					global::UnityEngine.Object.Destroy(agent.tr.Find("InteractionHelper").gameObject);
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
						this.gc.worldSpaceGUI.DestroyStartingInfo();
					}
					else
					{
						foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
						{
							ObjectReal value = keyValuePair.Value;
							if (value.objectName == "StartingPoint")
							{
								if (agent.isPlayer == 1)
								{
									agent.tr.position = new Vector3(value.tr.position.x, value.tr.position.y + 1.28f, agent.tr.position.z);
								}
								else if (agent.isPlayer == 2)
								{
									agent.tr.position = new Vector3(value.tr.position.x + 1.28f, value.tr.position.y + 1.28f, agent.tr.position.z);
								}
								else if (this.gc.fourPlayerMode)
								{
									if (agent.isPlayer == 3)
									{
										agent.tr.position = new Vector3(value.tr.position.x, value.tr.position.y + 2.56f, agent.tr.position.z);
									}
									else if (agent.isPlayer == 4)
									{
										agent.tr.position = new Vector3(value.tr.position.x + 1.28f, value.tr.position.y + 2.56f, agent.tr.position.z);
									}
								}
								this.gc.cameraContainer.transform.position = new Vector3(value.tr.position.x, value.tr.position.y, -10f);
								if (this.gc.coopMode && this.gc.sessionDataBig.splitScreenMode == "Split")
								{
									this.gc.cameraContainerS1.transform.position = new Vector3(value.tr.position.x, value.tr.position.y, -10f);
									this.gc.cameraContainerS2.transform.position = new Vector3(value.tr.position.x, value.tr.position.y, -10f);
								}
								Vector3 vector = new Vector3(this.gc.playerAgent.tr.position.x - 6f, this.gc.playerAgent.tr.position.y + 1f, this.gc.playerAgent.tr.position.z);
								Vector3 vector2 = new Vector3(vector.x + 13.5f, vector.y, this.gc.playerAgent.tr.position.z);
								if (!this.gc.sessionData.gotData)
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
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent2 = this.gc.agentList[j];
				for (int k = 0; k < this.gc.agentList.Count; k++)
				{
					if (this.gc.agentList[k] != this.gc.agentList[j])
					{
						Agent agent3 = this.gc.agentList[k];
						agent2.relationships.SetupRelationshipOriginal(agent3);
					}
				}
			}
			for (int l = 0; l < this.gc.agentList.Count; l++)
			{
				Agent agent4 = this.gc.agentList[l];
				if (agent4.prisoner > 0)
				{
					for (int m = 0; m < this.gc.agentList.Count; m++)
					{
						Agent agent5 = this.gc.agentList[m];
						if (agent5 != agent4 && agent5.ownerID > 0 && agent5.startingChunk == agent4.startingChunk && agent5.relationships.GetRel(agent4) != "Aligned")
						{
							agent5.relationships.SetRel(agent4, "Hateful");
							agent5.relationships.SetRelHate(agent4, 5);
						}
					}
				}
			}
			foreach (KeyValuePair<int, ObjectReal> keyValuePair2 in this.gc.objectRealDic)
			{
				ObjectReal value2 = keyValuePair2.Value;
				if (value2.objectName == "Door" && value2.prisonObject > 0)
				{
					Door door = (Door)value2;
					if (!door.locked)
					{
						door.FreeFromPrison("Door");
					}
				}
			}
			foreach (KeyValuePair<int, PlayfieldObject> keyValuePair3 in this.gc.playfieldObjectDic)
			{
				PlayfieldObject value3 = keyValuePair3.Value;
				if (value3.important && value3.playfieldObjectType == "ObjectReal")
				{
					bool flag = false;
					ObjectReal objectReal = (ObjectReal)value3;
					for (int n = 0; n < this.gc.agentList.Count; n++)
					{
						Agent agent6 = this.gc.agentList[n];
						if (agent6.ownerID == objectReal.owner && agent6.startingChunk == objectReal.startingChunk)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						value3.important = false;
					}
				}
				if (value3.important)
				{
					this.gc.importantObjectList.Add(value3);
					value3.startingChunkReal.importantObjects.Add(value3);
					foreach (KeyValuePair<int, PlayfieldObject> keyValuePair4 in this.gc.playfieldObjectDic)
					{
						PlayfieldObject value4 = keyValuePair4.Value;
						if (!(value4 != value3) || value4.startingChunk == value3.startingChunk)
						{
						}
					}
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
		Debug.Log("SETUPMORE3");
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
		this.gc.sessionDataBig.comingFromElevator = false;
		this.SetupMore3_2();
		yield break;
	}

	public void SetupMore3_2()
	{
		Debug.Log("SETUPMORE3_2");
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
				bool flag = false;
				if (this.gc.levelTheme == 2)
				{
					flag = true;
				}
				if (flag)
				{
					List<Water> list = new List<Water>();
					string text = "Water";
					if (this.gc.sessionDataBig.curLevel == 8 || (this.gc.debugMode && this.gc.levelTheme == 2 && this.gc.sessionDataBig.curLevelEndless == 2))
					{
						text = "Ice";
					}
					int num = (int)((float)global::UnityEngine.Random.Range(5, 10) * this.levelSizeModifier);
					int num2 = 0;
					bool flag2 = false;
					Chunk chunk = null;
					if (text == "Water")
					{
						for (int i = 0; i < this.levelChunks.Count; i++)
						{
							if (this.levelChunks[i].description == "Hideout" || this.levelChunks[i].description == "Factory")
							{
								flag2 = true;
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
							if (flag2)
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
									if (this.gc.tileInfo.GetTileDataInt(tileData.posX + k, tileData.posY + l).wallMaterial != string.Empty)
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
								Water water = this.gc.spawnerMain.SpawnWater(null, vector2, vector3, base.transform.rotation, true);
								water.lakeNTile = this.gc.tileInfo.lakeNTile;
								water.lakeSTile = this.gc.tileInfo.lakeSTile;
								water.lakeETile = this.gc.tileInfo.lakeETile;
								water.lakeWTile = this.gc.tileInfo.lakeWTile;
								list.Add(water);
								if (flag2)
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
							}
							if (flag2)
							{
								flag2 = false;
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
				bool flag3 = false;
				if (this.gc.levelTheme == 2)
				{
					flag3 = true;
				}
				if (flag3)
				{
					int num14 = global::UnityEngine.Random.Range(2, 6);
					Water water3 = null;
					for (int num15 = 0; num15 < this.gc.watersList.Count; num15++)
					{
						if (this.gc.watersList[num15].factory != null)
						{
							water3 = this.gc.watersList[num15];
						}
					}
					if (water3 != null)
					{
						for (int num16 = 0; num16 < num14; num16++)
						{
							Vector2 vector5 = Vector2.zero;
							int num17 = 0;
							do
							{
								vector5 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
								num17++;
							}
							while ((vector5 == Vector2.zero || Vector2.Distance(vector5, this.gc.playerAgent.tr.position) < 5f || Vector2.Distance(vector5, water3.tr.position) > 7f) && num17 < 300);
							if (vector5 != Vector2.zero)
							{
								ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(vector5, null, "SlimeBarrel");
							}
						}
					}
				}
				bool flag4 = false;
				if (this.gc.levelTheme == 1)
				{
					flag4 = true;
				}
				if (flag4 && this.gc.serverPlayer)
				{
					int num18 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num19 = 0; num19 < num18; num19++)
					{
						Vector2 vector6 = Vector2.zero;
						vector6 = this.gc.tileInfo.FindRandLocationGeneral();
						this.gc.tileInfo.SpillLiquidLarge(vector6, "Oil", false, 0);
					}
				}
				bool flag5 = true;
				if (flag5)
				{
					int num20 = (int)((float)global::UnityEngine.Random.Range(18, 22) * this.levelSizeModifier);
					List<int> list3 = new List<int>();
					for (int num21 = 0; num21 < num20; num21++)
					{
						Vector2 vector7 = Vector2.zero;
						int num22 = 0;
						do
						{
							vector7 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							if (vector7 != Vector2.zero)
							{
								TileData tileData2 = this.gc.tileInfo.GetTileData(vector7);
								int num23 = 0;
								for (int num24 = 0; num24 < list3.Count; num24++)
								{
									if (list3[num24] == tileData2.chunkID)
									{
										num23++;
									}
								}
								if (num23 >= 3)
								{
									vector7 = Vector2.zero;
								}
							}
							num22++;
						}
						while ((vector7 == Vector2.zero || Vector2.Distance(vector7, this.gc.playerAgent.tr.position) < 5f) && num22 < 100);
						if (vector7 != Vector2.zero)
						{
							ObjectReal objectReal3 = this.gc.spawnerMain.spawnObjectReal(vector7, null, "Lamp");
							TileData tileData3 = this.gc.tileInfo.GetTileData(vector7);
							list3.Add(this.gc.tileInfo.GetTileData(vector7).chunkID);
						}
					}
				}
				bool flag6 = true;
				if (flag6)
				{
					List<string> list4 = new List<string>();
					list4.Add("PawnShopMachine");
					list4.Add("AmmoDispenser");
					list4.Add("CloneMachine");
					list4.Add("CapsuleMachine");
					for (int num25 = 0; num25 < this.gc.objectRealList.Count; num25++)
					{
						string objectName = this.gc.objectRealList[num25].objectName;
						if (objectName == "PawnShopMachine" || objectName == "AmmoDispenser" || objectName == "CloneMachine" || objectName == "CapsuleMachine")
						{
							list4.Remove(objectName);
						}
					}
					int count = list4.Count;
					List<int> list5 = new List<int>();
					for (int num26 = 0; num26 < count; num26++)
					{
						Vector2 vector8 = Vector2.zero;
						int num27 = 0;
						do
						{
							vector8 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
							if (vector8 != Vector2.zero)
							{
								TileData tileData4 = this.gc.tileInfo.GetTileData(vector8);
								if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x + 0.64f, vector8.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector8.x - 0.64f, vector8.y)).owner == 0)
								{
									vector8 = Vector2.zero;
								}
								if (this.gc.tileInfo.IsOverlapping(vector8, "ObjectRealSprite", 0.64f))
								{
									vector8 = Vector2.zero;
								}
								if (list5.Contains(tileData4.chunkID))
								{
									vector8 = Vector2.zero;
								}
								if (this.gc.tileInfo.DestroyIfBetweenWalls(vector8))
								{
									vector8 = Vector2.zero;
								}
							}
							num27++;
						}
						while ((vector8 == Vector2.zero || Vector2.Distance(vector8, this.gc.playerAgent.tr.position) < 2f) && num27 < 100);
						if (vector8 != Vector2.zero)
						{
							string text2 = list4[global::UnityEngine.Random.Range(0, list4.Count)];
							ObjectReal objectReal4 = this.gc.spawnerMain.spawnObjectReal(vector8, null, text2);
							list4.Remove(text2);
							if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y + 0.64f)).owner != 0)
							{
								objectReal4.Networkdirection = "S";
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y - 0.64f)).owner != 0)
							{
								objectReal4.Networkdirection = "N";
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x + 0.64f, vector8.y)).owner != 0)
							{
								objectReal4.Networkdirection = "W";
							}
							else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x - 0.64f, vector8.y)).owner != 0)
							{
								objectReal4.Networkdirection = "E";
							}
							string text3 = objectReal4.direction;
							if (text3 == "S" || !objectReal4.fourDirection)
							{
								text3 = string.Empty;
							}
							objectReal4.ChangeSprite(text2 + text3);
							objectReal4.NetworkstartingObjectSprite = text2 + text3;
							objectReal4.ShiftTowardWalls(objectReal4.direction);
							TileData tileData5 = this.gc.tileInfo.GetTileData(vector8);
							list5.Add(this.gc.tileInfo.GetTileData(vector8).chunkID);
							if (num26 < count - 1 && list4.Count != 0)
							{
								string text4 = string.Empty;
								Vector2 zero2 = Vector2.zero;
								Vector2 zero3 = Vector2.zero;
								if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y + 0.64f)).wallMaterial != string.Empty)
								{
									zero2 = new Vector2(vector8.x + 1.28f, vector8.y);
									zero3 = new Vector2(vector8.x - 1.28f, vector8.y);
									text4 = "N";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x, vector8.y - 0.64f)).wallMaterial != string.Empty)
								{
									zero2 = new Vector2(vector8.x + 1.28f, vector8.y);
									zero3 = new Vector2(vector8.x - 1.28f, vector8.y);
									text4 = "S";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x + 0.64f, vector8.y)).wallMaterial != string.Empty)
								{
									zero2 = new Vector2(vector8.x, vector8.y + 1.28f);
									zero3 = new Vector2(vector8.x, vector8.y - 1.28f);
									text4 = "E";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector8.x - 0.64f, vector8.y)).wallMaterial != string.Empty)
								{
									zero2 = new Vector2(vector8.x, vector8.y + 1.28f);
									zero3 = new Vector2(vector8.x, vector8.y - 1.28f);
									text4 = "W";
								}
								TileData tileData6 = this.gc.tileInfo.GetTileData(zero2);
								bool flag7 = true;
								if ((this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial == string.Empty && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial != string.Empty && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != string.Empty && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != string.Empty && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial == string.Empty && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial != string.Empty && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != string.Empty && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != string.Empty && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial == string.Empty && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial != string.Empty && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != string.Empty && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != string.Empty && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial == string.Empty && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial != string.Empty && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != string.Empty && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != string.Empty && text4 == "W"))
								{
									flag7 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero2, "Anything"))
								{
									flag7 = false;
								}
								if (this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite", 0.64f))
								{
									flag7 = false;
								}
								if (flag7 && zero2 != Vector2.zero)
								{
									text2 = list4[global::UnityEngine.Random.Range(0, list4.Count)];
									ObjectReal objectReal5 = this.gc.spawnerMain.spawnObjectReal(zero2, null, text2);
									list4.Remove(text2);
									objectReal5.Networkdirection = objectReal4.direction;
									text3 = objectReal5.direction;
									if (text3 == "S" || !objectReal5.fourDirection)
									{
										text3 = string.Empty;
									}
									objectReal5.ChangeSprite(text2 + text3);
									objectReal5.NetworkstartingObjectSprite = text2 + text3;
									objectReal5.ShiftTowardWalls(objectReal5.direction);
									num26++;
								}
								else
								{
									tileData6 = this.gc.tileInfo.GetTileData(zero3);
									flag7 = true;
									if ((this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y + 0.64f)).wallMaterial == string.Empty && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y - 0.64f)).wallMaterial != string.Empty && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y - 0.64f)).wallMaterial != string.Empty && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y - 0.64f)).wallMaterial != string.Empty && text4 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y)).wallMaterial == string.Empty && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y)).wallMaterial != string.Empty && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y + 0.64f)).wallMaterial != string.Empty && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y - 0.64f)).wallMaterial != string.Empty && text4 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y - 0.64f)).wallMaterial == string.Empty && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y + 0.64f)).wallMaterial != string.Empty && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y + 0.64f)).wallMaterial != string.Empty && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y + 0.64f)).wallMaterial != string.Empty && text4 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x - 0.64f, zero3.y)).wallMaterial == string.Empty && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y)).wallMaterial != string.Empty && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y + 0.64f)).wallMaterial != string.Empty && text4 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero3.x + 0.64f, zero3.y - 0.64f)).wallMaterial != string.Empty && text4 == "W"))
									{
										flag7 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero3, "Anything"))
									{
										flag7 = false;
									}
									if (this.gc.tileInfo.IsOverlapping(zero3, "ObjectRealSprite", 0.64f))
									{
										flag7 = false;
									}
									if (flag7 && zero3 != Vector2.zero)
									{
										text2 = list4[global::UnityEngine.Random.Range(0, list4.Count)];
										ObjectReal objectReal6 = this.gc.spawnerMain.spawnObjectReal(zero3, null, text2);
										list4.Remove(text2);
										objectReal6.Networkdirection = objectReal4.direction;
										text3 = objectReal6.direction;
										if (text3 == "S" || !objectReal6.fourDirection)
										{
											text3 = string.Empty;
										}
										objectReal6.ChangeSprite(text2 + text3);
										objectReal6.NetworkstartingObjectSprite = text2 + text3;
										objectReal6.ShiftTowardWalls(objectReal6.direction);
										num26++;
									}
								}
							}
						}
					}
				}
				bool flag8 = true;
				if (flag8)
				{
					int num28 = (int)((float)global::UnityEngine.Random.Range(7, 15) * this.levelSizeModifier);
					List<int> list6 = new List<int>();
					for (int num29 = 0; num29 < num28; num29++)
					{
						Vector2 vector9 = Vector2.zero;
						int num30 = 0;
						do
						{
							vector9 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
							if (vector9 != Vector2.zero)
							{
								TileData tileData7 = this.gc.tileInfo.GetTileData(vector9);
								if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector9.x + 0.64f, vector9.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector9.x - 0.64f, vector9.y)).owner == 0)
								{
									vector9 = Vector2.zero;
								}
								if (this.gc.tileInfo.IsOverlapping(vector9, "ObjectRealSprite", 0.64f))
								{
									vector9 = Vector2.zero;
								}
								if (list6.Contains(tileData7.chunkID))
								{
									vector9 = Vector2.zero;
								}
								if (this.gc.tileInfo.DestroyIfBetweenWalls(vector9))
								{
									vector9 = Vector2.zero;
								}
							}
							num30++;
						}
						while ((vector9 == Vector2.zero || Vector2.Distance(vector9, this.gc.playerAgent.tr.position) < 5f) && num30 < 100);
						if (vector9 != Vector2.zero)
						{
							ObjectReal objectReal7 = this.gc.spawnerMain.spawnObjectReal(vector9, null, "TrashCan");
							objectReal7.ShiftTowardWalls();
							TileData tileData8 = this.gc.tileInfo.GetTileData(vector9);
							list6.Add(this.gc.tileInfo.GetTileData(vector9).chunkID);
							if (num29 < num28 - 1 && this.gc.percentChance(50))
							{
								string text5 = string.Empty;
								Vector2 zero4 = Vector2.zero;
								Vector2 zero5 = Vector2.zero;
								if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y + 0.64f)).wallMaterial != string.Empty)
								{
									zero4 = new Vector2(vector9.x + 1.28f, vector9.y);
									zero5 = new Vector2(vector9.x - 1.28f, vector9.y);
									text5 = "N";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x, vector9.y - 0.64f)).wallMaterial != string.Empty)
								{
									zero4 = new Vector2(vector9.x + 1.28f, vector9.y);
									zero5 = new Vector2(vector9.x - 1.28f, vector9.y);
									text5 = "S";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x + 0.64f, vector9.y)).wallMaterial != string.Empty)
								{
									zero4 = new Vector2(vector9.x, vector9.y + 1.28f);
									zero5 = new Vector2(vector9.x, vector9.y - 1.28f);
									text5 = "E";
								}
								else if (this.gc.tileInfo.GetTileData(new Vector2(vector9.x - 0.64f, vector9.y)).wallMaterial != string.Empty)
								{
									zero4 = new Vector2(vector9.x, vector9.y + 1.28f);
									zero5 = new Vector2(vector9.x, vector9.y - 1.28f);
									text5 = "W";
								}
								TileData tileData9 = this.gc.tileInfo.GetTileData(zero4);
								bool flag9 = true;
								if ((this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y + 0.64f)).wallMaterial == string.Empty && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y - 0.64f)).wallMaterial != string.Empty && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y - 0.64f)).wallMaterial != string.Empty && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y - 0.64f)).wallMaterial != string.Empty && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y)).wallMaterial == string.Empty && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y)).wallMaterial != string.Empty && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y + 0.64f)).wallMaterial != string.Empty && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y - 0.64f)).wallMaterial != string.Empty && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y - 0.64f)).wallMaterial == string.Empty && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y + 0.64f)).wallMaterial != string.Empty && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y + 0.64f)).wallMaterial != string.Empty && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y + 0.64f)).wallMaterial != string.Empty && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x - 0.64f, zero4.y)).wallMaterial == string.Empty && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y)).wallMaterial != string.Empty && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y + 0.64f)).wallMaterial != string.Empty && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero4.x + 0.64f, zero4.y - 0.64f)).wallMaterial != string.Empty && text5 == "W"))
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
									num29++;
								}
								else
								{
									tileData9 = this.gc.tileInfo.GetTileData(zero5);
									flag9 = true;
									if ((this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y + 0.64f)).wallMaterial == string.Empty && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y - 0.64f)).wallMaterial != string.Empty && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y - 0.64f)).wallMaterial != string.Empty && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y - 0.64f)).wallMaterial != string.Empty && text5 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y)).wallMaterial == string.Empty && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y)).wallMaterial != string.Empty && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y + 0.64f)).wallMaterial != string.Empty && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y - 0.64f)).wallMaterial != string.Empty && text5 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y - 0.64f)).wallMaterial == string.Empty && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x, zero5.y + 0.64f)).wallMaterial != string.Empty && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y + 0.64f)).wallMaterial != string.Empty && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y + 0.64f)).wallMaterial != string.Empty && text5 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x - 0.64f, zero5.y)).wallMaterial == string.Empty && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y)).wallMaterial != string.Empty && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y + 0.64f)).wallMaterial != string.Empty && text5 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero5.x + 0.64f, zero5.y - 0.64f)).wallMaterial != string.Empty && text5 == "W"))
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
										num29++;
									}
								}
							}
						}
					}
				}
				bool flag10 = false;
				if (this.gc.levelTheme == 1 || this.gc.levelTheme == 3 || this.gc.levelTheme == 4)
				{
					flag10 = true;
				}
				if (flag10)
				{
					int num31 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num32 = 0; num32 < num31; num32++)
					{
						Vector2 vector10 = Vector2.zero;
						int num33 = 0;
						do
						{
							vector10 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num34 = 0; num34 < this.gc.objectRealList.Count; num34++)
							{
								if (this.gc.objectRealList[num34].objectName == "FireHydrant" && Vector2.Distance(this.gc.objectRealList[num34].tr.position, vector10) < 14f)
								{
									vector10 = Vector2.zero;
								}
							}
							num33++;
						}
						while ((vector10 == Vector2.zero || Vector2.Distance(vector10, this.gc.playerAgent.tr.position) < 5f) && num33 < 100);
						if (vector10 != Vector2.zero)
						{
							ObjectReal objectReal10 = this.gc.spawnerMain.spawnObjectReal(vector10, null, "FireHydrant");
						}
					}
				}
				bool flag11 = false;
				if (this.gc.levelTheme == 3 || this.gc.levelTheme == 4)
				{
					flag11 = true;
				}
				if (flag11)
				{
					int num35 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num36 = 0; num36 < num35; num36++)
					{
						Vector2 vector11 = Vector2.zero;
						int num37 = 0;
						do
						{
							vector11 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num38 = 0; num38 < this.gc.objectRealList.Count; num38++)
							{
								if (this.gc.objectRealList[num38].objectName == "PoliceBox" && Vector2.Distance(this.gc.objectRealList[num38].tr.position, vector11) < 14f)
								{
									vector11 = Vector2.zero;
								}
							}
							num37++;
						}
						while ((vector11 == Vector2.zero || Vector2.Distance(vector11, this.gc.playerAgent.tr.position) < 5f) && num37 < 100);
						if (vector11 != Vector2.zero)
						{
							ObjectReal objectReal11 = this.gc.spawnerMain.spawnObjectReal(vector11, null, "PoliceBox");
						}
					}
				}
				bool flag12 = false;
				if (this.gc.levelTheme == 3 || this.gc.levelTheme == 4)
				{
					flag12 = false;
				}
				if (flag12)
				{
					int num39 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num40 = 0; num40 < num39; num40++)
					{
						Vector2 vector12 = Vector2.zero;
						int num41 = 0;
						do
						{
							vector12 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num42 = 0; num42 < this.gc.objectRealList.Count; num42++)
							{
								if (this.gc.objectRealList[num42].objectName == "AlarmButton" && Vector2.Distance(this.gc.objectRealList[num42].tr.position, vector12) < 14f)
								{
									vector12 = Vector2.zero;
								}
							}
							num41++;
						}
						while ((vector12 == Vector2.zero || Vector2.Distance(vector12, this.gc.playerAgent.tr.position) < 5f) && num41 < 100);
						if (vector12 != Vector2.zero)
						{
							ObjectReal objectReal12 = this.gc.spawnerMain.spawnObjectReal(vector12, null, "AlarmButton");
						}
					}
				}
				bool flag13 = false;
				if (this.gc.levelTheme == 3)
				{
					flag13 = true;
				}
				if (flag13)
				{
					int num43 = (int)((float)global::UnityEngine.Random.Range(11, 16) * this.levelSizeModifier);
					for (int num44 = 0; num44 < num43; num44++)
					{
						Vector2 vector13 = Vector2.zero;
						int num45 = 0;
						do
						{
							vector13 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							for (int num46 = 0; num46 < this.gc.objectRealList.Count; num46++)
							{
								if (this.gc.objectRealList[num46].objectName == "Manhole" && Vector2.Distance(this.gc.objectRealList[num46].tr.position, vector13) < 14f)
								{
									vector13 = Vector2.zero;
								}
							}
							num45++;
						}
						while ((vector13 == Vector2.zero || Vector2.Distance(vector13, this.gc.playerAgent.tr.position) < 5f) && num45 < 100);
						if (vector13 != Vector2.zero)
						{
							ObjectReal objectReal13 = this.gc.spawnerMain.spawnObjectReal(vector13, null, "Manhole");
						}
					}
					int num47 = (int)((float)global::UnityEngine.Random.Range(4, 6) * this.levelSizeModifier);
					List<Manhole> list7 = new List<Manhole>();
					for (int num48 = 0; num48 < this.gc.objectRealList.Count; num48++)
					{
						if (this.gc.objectRealList[num48].objectName == "Manhole")
						{
							list7.Add((Manhole)this.gc.objectRealList[num48]);
						}
					}
					for (int num49 = 0; num49 < num47; num49++)
					{
						int num50 = 0;
						Manhole manhole;
						bool flag14;
						do
						{
							manhole = list7[global::UnityEngine.Random.Range(0, list7.Count)];
							flag14 = true;
							for (int num51 = 0; num51 < this.gc.agentList.Count; num51++)
							{
								if (this.gc.agentList[num51].objectMultExtra.hidden && Vector2.Distance(manhole.tr.position, this.gc.agentList[num51].tr.position) < 10f)
								{
									num50++;
									flag14 = false;
								}
							}
						}
						while (num50 < 50 && !flag14);
						if (flag14)
						{
							Agent agent = this.gc.spawnerMain.SpawnAgent(manhole.tr.position, manhole, "Thief");
							agent.defaultGoal = "Idle";
							agent.statusEffects.BecomeHidden(null);
						}
					}
				}
				bool flag15 = false;
				if (this.gc.levelTheme == 1)
				{
					flag15 = true;
				}
				if (flag15)
				{
					int num52 = (int)((float)global::UnityEngine.Random.Range(11, 16) * this.levelSizeModifier);
					for (int num53 = 0; num53 < num52; num53++)
					{
						Vector2 vector14 = Vector2.zero;
						int num54 = 0;
						do
						{
							vector14 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							num54++;
						}
						while ((vector14 == Vector2.zero || Vector2.Distance(vector14, this.gc.playerAgent.tr.position) < 5f) && num54 < 100);
						string text6 = this.gc.Choose<string>("ExplodingBarrel", "SlimeBarrel", new string[0]);
						if (vector14 != Vector2.zero)
						{
							ObjectReal objectReal14 = this.gc.spawnerMain.spawnObjectReal(vector14, null, text6);
						}
					}
				}
				bool flag16 = false;
				if (this.gc.sessionDataBig.curLevel >= 1)
				{
					flag16 = true;
				}
				if (flag16)
				{
					int num55 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num56 = 0; num56 < num55; num56++)
					{
						Vector2 vector15 = Vector2.zero;
						int num57 = 0;
						do
						{
							vector15 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							num57++;
						}
						while ((vector15 == Vector2.zero || Vector2.Distance(vector15, this.gc.playerAgent.tr.position) < 5f) && num57 < 100);
						if (vector15 != Vector2.zero)
						{
							ObjectReal objectReal15 = this.gc.spawnerMain.spawnObjectReal(vector15, null, "FlamingBarrel");
						}
					}
				}
				bool flag17 = false;
				if (this.gc.levelTheme == 1)
				{
					flag17 = true;
				}
				if (flag17)
				{
					int num58 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
					for (int num59 = 0; num59 < num58; num59++)
					{
						Vector2 vector16 = Vector2.zero;
						int num60 = 0;
						bool flag18;
						do
						{
							vector16 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							num60++;
							flag18 = false;
							if (vector16 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector3(vector16.x, vector16.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector16.x, vector16.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector16.x, vector16.y - 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector16.x + 0.64f, vector16.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector16.x - 0.64f, vector16.y, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector16.x + 0.64f, vector16.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector16.x + 0.64f, vector16.y - 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector16.x - 0.64f, vector16.y + 0.64f, 0f)).spillOil || this.gc.tileInfo.GetTileData(new Vector3(vector16.x - 0.64f, vector16.y - 0.64f, 0f)).spillOil))
							{
								flag18 = true;
							}
							TileData tileData10 = this.gc.tileInfo.GetTileData(vector16);
						}
						while ((vector16 == Vector2.zero || Vector2.Distance(vector16, this.gc.playerAgent.tr.position) < 5f || flag18) && num60 < 100);
						num60 = 0;
						if (vector16 == Vector2.zero)
						{
							do
							{
								vector16 = this.gc.tileInfo.FindRandLocationGeneral();
								num60++;
							}
							while ((vector16 == Vector2.zero || Vector2.Distance(vector16, this.gc.playerAgent.tr.position) < 5f) && num60 < 50);
						}
						if (vector16 != Vector2.zero)
						{
							ObjectReal objectReal16 = this.gc.spawnerMain.spawnObjectReal(vector16, null, "FlameGrate");
						}
					}
				}
				bool flag19 = false;
				if (this.gc.levelTheme == 2)
				{
					flag19 = true;
				}
				if (flag19)
				{
					int num61 = (int)((float)global::UnityEngine.Random.Range(3, 5) * this.levelSizeModifier);
					for (int num62 = 0; num62 < num61; num62++)
					{
						Vector2 vector17 = Vector2.zero;
						int num63 = 0;
						do
						{
							vector17 = this.gc.tileInfo.FindRandLocationGeneral(1f);
							for (int num64 = 0; num64 < this.gc.objectRealList.Count; num64++)
							{
								if (this.gc.objectRealList[num64].objectName == "Barbecue" && Vector2.Distance(this.gc.objectRealList[num64].tr.position, vector17) < 14f)
								{
									vector17 = Vector2.zero;
								}
							}
							num63++;
						}
						while ((vector17 == Vector2.zero || Vector2.Distance(vector17, this.gc.playerAgent.tr.position) < 5f) && num63 < 100);
						if (vector17 != Vector2.zero)
						{
							ObjectReal objectReal17 = this.gc.spawnerMain.spawnObjectReal(vector17, null, "Barbecue");
						}
					}
				}
				bool flag20 = false;
				if (this.gc.levelTheme == 2)
				{
					flag20 = true;
				}
				if (flag20)
				{
					int num65 = (int)((float)global::UnityEngine.Random.Range(30, 40) * this.levelSizeModifier);
					for (int num66 = 0; num66 < num65; num66++)
					{
						Vector2 vector18 = Vector2.zero;
						int num67 = 0;
						do
						{
							vector18 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							num67++;
						}
						while ((vector18 == Vector2.zero || Vector2.Distance(vector18, this.gc.playerAgent.tr.position) < 5f) && num67 < 100);
						if (vector18 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector2(vector18.x, vector18.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector18.x + 0.64f, vector18.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector18.x + 0.64f, vector18.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector18.x + 0.64f, vector18.y)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector18.x, vector18.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector18.x - 0.64f, vector18.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector18.x - 0.64f, vector18.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector18.x - 0.64f, vector18.y)).lake))
						{
							vector18 = Vector2.zero;
						}
						if (vector18 != Vector2.zero)
						{
							ObjectReal objectReal18 = this.gc.spawnerMain.spawnObjectReal(vector18, null, "Tree");
						}
					}
				}
				bool flag21 = false;
				if (this.gc.levelTheme == 2)
				{
					flag21 = true;
				}
				if (flag21)
				{
					int num68 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int num69 = 0; num69 < num68; num69++)
					{
						Vector2 vector19 = Vector2.zero;
						int num70 = 0;
						do
						{
							vector19 = this.gc.tileInfo.FindRandLocationGeneral(1.28f);
							num70++;
						}
						while ((vector19 == Vector2.zero || Vector2.Distance(vector19, this.gc.playerAgent.tr.position) < 5f) && num70 < 100);
						if (vector19 != Vector2.zero && (this.gc.tileInfo.GetTileData(new Vector2(vector19.x, vector19.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector19.x + 0.64f, vector19.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector19.x + 0.64f, vector19.y + 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector19.x + 0.64f, vector19.y)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector19.x, vector19.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector19.x - 0.64f, vector19.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector19.x - 0.64f, vector19.y - 0.64f)).lake || this.gc.tileInfo.GetTileData(new Vector2(vector19.x - 0.64f, vector19.y)).lake))
						{
							vector19 = Vector2.zero;
						}
						if (vector19 != Vector2.zero)
						{
							ObjectReal objectReal19 = this.gc.spawnerMain.spawnObjectReal(vector19, null, "Boulder");
						}
					}
					num68 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int num71 = 0; num71 < num68; num71++)
					{
						Vector2 vector20 = Vector2.zero;
						int num72 = 0;
						do
						{
							vector20 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							num72++;
						}
						while ((vector20 == Vector2.zero || Vector2.Distance(vector20, this.gc.playerAgent.tr.position) < 5f) && num72 < 100);
						if (vector20 != Vector2.zero)
						{
							ObjectReal objectReal20 = this.gc.spawnerMain.spawnObjectReal(vector20, null, "BoulderSmall");
						}
					}
				}
				bool flag22 = false;
				if (this.gc.levelTheme == 2)
				{
					flag22 = true;
				}
				if (flag22)
				{
					int num73 = (int)((float)global::UnityEngine.Random.Range(20, 30) * this.levelSizeModifier);
					for (int num74 = 0; num74 < num73; num74++)
					{
						Vector2 vector21 = Vector2.zero;
						int num75 = 0;
						do
						{
							vector21 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							num75++;
						}
						while ((vector21 == Vector2.zero || Vector2.Distance(vector21, this.gc.playerAgent.tr.position) < 5f) && num75 < 100);
						num75 = 0;
						if (vector21 == Vector2.zero)
						{
							do
							{
								vector21 = this.gc.tileInfo.FindRandLocationGeneral();
								num75++;
							}
							while ((vector21 == Vector2.zero || Vector2.Distance(vector21, this.gc.playerAgent.tr.position) < 5f) && num75 < 50);
						}
						if (vector21 != Vector2.zero)
						{
							this.gc.tileInfo.CreateBushCluster(vector21, 0);
						}
					}
					int num76 = (int)((float)global::UnityEngine.Random.Range(4, 6) * this.levelSizeModifier);
					List<Bush> list8 = new List<Bush>();
					for (int num77 = 0; num77 < this.gc.objectRealList.Count; num77++)
					{
						if (this.gc.objectRealList[num77].objectName == "Bush")
						{
							list8.Add((Bush)this.gc.objectRealList[num77]);
						}
					}
					for (int num78 = 0; num78 < num76; num78++)
					{
						int num79 = 0;
						Bush bush;
						bool flag23;
						do
						{
							bush = list8[global::UnityEngine.Random.Range(0, list8.Count)];
							flag23 = true;
							for (int num80 = 0; num80 < this.gc.agentList.Count; num80++)
							{
								if (this.gc.agentList[num80].objectMultExtra.hidden && Vector2.Distance(bush.tr.position, this.gc.agentList[num80].tr.position) < 10f)
								{
									num79++;
									flag23 = false;
								}
							}
						}
						while (num79 < 50 && !flag23);
						if (flag23)
						{
							Agent agent2 = this.gc.spawnerMain.SpawnAgent(bush.tr.position, bush, "Cannibal");
							agent2.defaultGoal = "Idle";
							agent2.statusEffects.BecomeHidden(null);
						}
					}
				}
				bool flag24 = false;
				if (this.gc.levelTheme == 2)
				{
					flag24 = true;
				}
				if (flag24)
				{
					for (int num81 = 0; num81 < this.levelChunks.Count; num81++)
					{
						if (this.levelChunks[num81].description == "MilitaryOutpost")
						{
							int num82 = global::UnityEngine.Random.Range(5, 10);
							for (int num83 = 0; num83 < num82; num83++)
							{
								Vector2 vector22 = Vector2.zero;
								int num84 = 0;
								do
								{
									vector22 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
									num84++;
									if (((vector22.x <= this.levelChunks[num81].chunkEdgeE || vector22.x >= this.levelChunks[num81].chunkEdgeE + this.chunkSize) && (vector22.x >= this.levelChunks[num81].chunkEdgeW || vector22.x <= this.levelChunks[num81].chunkEdgeW - this.chunkSize)) || vector22.y <= this.levelChunks[num81].chunkEdgeS - this.chunkSize || vector22.y >= this.levelChunks[num81].chunkEdgeN + this.chunkSize)
									{
										if (((vector22.y <= this.levelChunks[num81].chunkEdgeN || vector22.y >= this.levelChunks[num81].chunkEdgeN + this.chunkSize) && (vector22.y >= this.levelChunks[num81].chunkEdgeS || vector22.y <= this.levelChunks[num81].chunkEdgeS - this.chunkSize)) || vector22.x <= this.levelChunks[num81].chunkEdgeW - this.chunkSize || vector22.x >= this.levelChunks[num81].chunkEdgeE + this.chunkSize)
										{
											vector22 = Vector2.zero;
										}
									}
									for (int num85 = 0; num85 < this.gc.objectRealList.Count; num85++)
									{
										if (this.gc.objectRealList[num85].objectName == "Mine" && Vector2.Distance(this.gc.objectRealList[num85].tr.position, vector22) < 1.92f)
										{
											vector22 = Vector2.zero;
										}
									}
								}
								while ((vector22 == Vector2.zero || Vector2.Distance(vector22, this.gc.playerAgent.tr.position) < 5f) && num84 < 100);
								if (vector22 != Vector2.zero)
								{
									ObjectReal objectReal21 = this.gc.spawnerMain.spawnObjectReal(vector22, null, "Mine");
								}
							}
						}
					}
				}
				bool flag25 = false;
				if (this.gc.levelTheme == 2)
				{
					flag25 = true;
				}
				if (flag25)
				{
					int num86 = (int)((float)global::UnityEngine.Random.Range(10, 20) * this.levelSizeModifier);
					for (int num87 = 0; num87 < num86; num87++)
					{
						Vector2 vector23 = Vector2.zero;
						int num88 = 0;
						do
						{
							vector23 = this.gc.tileInfo.FindRandLocationGeneral(0.64f);
							for (int num89 = 0; num89 < this.gc.itemList.Count; num89++)
							{
								if (this.gc.itemList[num89].objectName == "BearTrapPark" && Vector2.Distance(this.gc.itemList[num89].tr.position, vector23) < 4f)
								{
									vector23 = Vector2.zero;
								}
							}
							num88++;
						}
						while ((vector23 == Vector2.zero || Vector2.Distance(vector23, this.gc.playerAgent.tr.position) < 5f) && num88 < 100);
						if (vector23 != Vector2.zero)
						{
							Item item = this.gc.spawnerMain.SpawnItem(vector23, "BearTrapPark");
							item.Networkinteractable = false;
							item.SetCantPickUp(true);
							item.Networkdangerous = true;
							item.danger = this.gc.spawnerMain.SpawnDanger(item, "Major", "Normal");
							item.danger.noFlee = true;
							item.dangerPenaltyAmount = 100000;
							item.danger.avoidInCombat = false;
							this.gc.objectModifyEnvironmentList.Add(item);
							this.gc.tileInfo.GetTileData(vector23).dangerousToWalk = true;
						}
					}
				}
				if (this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown")
				{
					bool flag26 = true;
					if (this.gc.sessionDataBig.curLevel >= 1)
					{
						flag26 = true;
					}
					if (flag26 && this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals")
					{
						int num90 = (int)((float)global::UnityEngine.Random.Range(16, 20) * this.levelSizeModifier);
						for (int num91 = 0; num91 < num90; num91++)
						{
							Vector2 vector24 = Vector2.zero;
							int num92 = 0;
							do
							{
								vector24 = this.gc.tileInfo.FindRandLocationGeneral();
								num92++;
							}
							while ((vector24 == Vector2.zero || Vector2.Distance(vector24, this.gc.playerAgent.tr.position) < 10f) && num92 < 300);
							string text7 = "Hobo";
							if (this.gc.levelTheme == 1)
							{
								text7 = this.gc.Choose<string>("Hobo", "Worker", new string[0]);
							}
							if (this.gc.levelTheme == 2)
							{
								text7 = this.gc.rnd.RandomSelect("ParkAgent", "Agents");
							}
							if (this.gc.levelTheme == 3)
							{
								text7 = this.gc.Choose<string>("Hobo", "UpperCruster", new string[0]);
							}
							Agent agent3 = this.gc.spawnerMain.SpawnAgent(vector24, null, text7);
							agent3.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
						}
					}
					bool flag27 = false;
					if (this.gc.sessionDataBig.curLevel >= 2 && this.gc.levelTheme != 2)
					{
						flag27 = true;
					}
					if (flag27)
					{
						int num93 = (int)((float)global::UnityEngine.Random.Range(6, 10) * this.levelSizeModifier);
						for (int num94 = 0; num94 < num93; num94++)
						{
							Vector2 vector25 = Vector2.zero;
							int num95 = 0;
							do
							{
								vector25 = this.gc.tileInfo.FindRandLocationGeneral();
								num95++;
							}
							while ((vector25 == Vector2.zero || Vector2.Distance(vector25, this.gc.playerAgent.tr.position) < 20f) && num95 < 300);
							string text8 = "Cop";
							Agent agent4 = this.gc.spawnerMain.SpawnAgent(vector25, null, text8);
							agent4.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
						}
					}
				}
				for (int num96 = 0; num96 < this.gc.agentList.Count; num96++)
				{
					if (this.gc.agentList[num96].isPlayer > 0 && this.gc.agentList[num96].statusEffects.hasStatusEffect("InDebt3"))
					{
						List<Agent> list9 = new List<Agent>();
						Agent.gangCount++;
						this.gc.agentList[num96].gangStalking = Agent.gangCount;
						Vector2 vector26 = Vector2.zero;
						int num97 = 0;
						int num98 = this.gc.agentList[num96].CalculateDebt();
						while (num98 > 0)
						{
							num98 -= 50;
							num97++;
						}
						for (int num99 = 0; num99 < num97; num99++)
						{
							Vector2 vector27 = Vector2.zero;
							int num100 = 0;
							if (num99 == 0)
							{
								do
								{
									vector27 = this.gc.tileInfo.FindRandLocationGeneral();
									num100++;
								}
								while ((vector27 == Vector2.zero || Vector2.Distance(vector27, this.gc.playerAgent.tr.position) < 20f) && num100 < 300);
								vector26 = vector27;
							}
							else
							{
								vector27 = this.gc.tileInfo.FindLocationNearLocation(vector26, null, 0.32f, 1.28f, true, true);
							}
							string text9 = "Assassin";
							Agent agent5 = this.gc.spawnerMain.SpawnAgent(vector27, null, text9);
							agent5.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
							agent5.gang = Agent.gangCount;
							agent5.alwaysRun = true;
							agent5.wontFlee = true;
							agent5.agentActive = true;
							agent5.statusEffects.AddStatusEffect("InvisiblePermanent");
							list9.Add(agent5);
							if (list9.Count > 1)
							{
								for (int num101 = 0; num101 < list9.Count; num101++)
								{
									if (list9[num101] != agent5)
									{
										agent5.relationships.SetRelInitial(list9[num101], "Aligned");
										list9[num101].relationships.SetRelInitial(agent5, "Aligned");
									}
								}
							}
							agent5.relationships.SetRel(this.gc.agentList[num96], "Hateful");
							agent5.relationships.SetRelHate(this.gc.agentList[num96], 5);
							this.gc.agentList[num96].relationships.SetRel(agent5, "Hateful");
							this.gc.agentList[num96].relationships.SetRelHate(agent5, 5);
						}
					}
				}
			}
		}
		else
		{
			this.gc.levelFeeling = this.gc.playerAgent.objectMultExtra.levelFeeling;
			for (int num102 = 0; num102 < this.gc.tileInfo.simpleObjects.Count; num102++)
			{
				ObjectReal objectReal22 = this.gc.spawnerMain.spawnObjectReal(this.gc.tileInfo.simpleObjectPositions[num102], null, this.gc.tileInfo.simpleObjects[num102]);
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
		Debug.Log("SETUPMORE4");
		this.gc.proTip.IncreaseLoadAmount();
		foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
		{
			ObjectReal value = keyValuePair.Value;
			if (value.objectInvDatabase != null)
			{
				value.objectInvDatabase.FillChest();
			}
		}
		foreach (KeyValuePair<int, ObjectReal> keyValuePair2 in this.gc.objectRealDic)
		{
			ObjectReal value2 = keyValuePair2.Value;
			try
			{
				if (value2.lightReal != null)
				{
					value2.SetLightBrightness();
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
				Debug.LogError("Couldn't set up quests");
			}
			Debug.Log("SETUPMORE4_2");
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				try
				{
					if (this.gc.objectRealList[i].chestType == "Treasure")
					{
						this.gc.objectRealList[i].FillChestAfterQuestAssigned();
					}
				}
				catch
				{
					Debug.LogError("Couldn't find object and fill chest");
				}
			}
			Debug.Log("SETUPMORE4_3");
			List<Agent> list = new List<Agent>();
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				try
				{
					Agent agent = this.gc.agentList[j];
					if (agent.isPlayer == 0 && agent.startingChunkReal != null && agent.prisoner > 0 && agent.ownerID == 0)
					{
						if (agent.rescueForQuest != null || agent.killForQuest != null)
						{
							for (int k = 0; k < this.gc.agentList.Count; k++)
							{
								Agent agent2 = this.gc.agentList[k];
								if (agent2.startingChunk == agent.startingChunk && agent2.prisoner == agent.prisoner && agent2.ownerID > 0 && agent != agent2)
								{
									list.Add(agent2);
								}
							}
						}
						else if (agent.startingChunkRealDescription != "Prison" && agent.startingChunkRealDescription != "Lab" && agent.startingChunkRealDescription != "PoliceStation" && agent.startingChunkRealDescription != "Farm")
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
					using (List<Agent>.Enumerator enumerator3 = list.GetEnumerator())
					{
						if (enumerator3.MoveNext())
						{
							Agent agent3 = enumerator3.Current;
							list.Remove(agent3);
							agent3.DestroyMe();
						}
					}
				}
				while (list.Count > 0);
			}
			catch
			{
				Debug.LogError("Failed to destroy all prison agents");
			}
			Debug.Log("SETUPMORE4_5");
			if (this.gc.challenges.Contains("EveryoneHatesYou") && this.gc.levelType == "Normal")
			{
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					try
					{
						Agent agent4 = this.gc.agentList[l];
						if (agent4.isPlayer == 0 && agent4.questGiverQuest == null && agent4.questEnderQuest == null && agent4.rescueForQuest == null)
						{
							for (int m = 0; m < this.gc.playerAgentList.Count; m++)
							{
								if (agent4.relationships.GetRel(this.gc.playerAgentList[m]) != "Aligned" && agent4.relationships.GetRel(this.gc.playerAgentList[m]) != "Loyal")
								{
									agent4.relationships.SetRel(this.gc.playerAgentList[m], "Hateful");
									agent4.relationships.SetRelHate(this.gc.playerAgentList[m], 5);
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
			for (int n = 0; n < this.gc.agentList.Count; n++)
			{
				try
				{
					Agent agent5 = this.gc.agentList[n];
					base.StartCoroutine(agent5.brainUpdate.StartBrain(this.totalAISpeedOffset));
					this.totalAISpeedOffset += 0.016f;
				}
				catch
				{
					Debug.LogError("Couldn't start brain");
				}
			}
			Debug.Log("SETUPMORE4_7");
			for (int num = 0; num < this.gc.agentList.Count; num++)
			{
				try
				{
					Agent agent6 = this.gc.agentList[num];
					if (agent6.isPlayer == 0)
					{
						if (agent6.prisoner == 0)
						{
							agent6.inventory.FillAgent();
						}
						agent6.inventory.ChooseWeapon();
						agent6.inventory.ChooseArmor();
						agent6.inventory.ChooseArmorHead();
					}
				}
				catch
				{
					Debug.LogError("Couldn't do ChooseWeapon etc. for agent " + this.gc.agentList[num]);
				}
			}
			Debug.Log("SETUPMORE4_8");
			for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
			{
				try
				{
					Agent agent7 = this.gc.agentList[num2];
					if (agent7.rescueForQuest != null)
					{
						agent7.objectMult.NetworkmustBeInnocent = true;
					}
					else if (agent7.killForQuest != null)
					{
						agent7.objectMult.NetworkmustBeGuilty = true;
					}
					else if (agent7.startingChunkReal != null && agent7.isPlayer == 0 && agent7.startingChunkReal.finalQuest != null && agent7.rescueForQuest == null && agent7.startingChunkReal.finalQuest.questType != string.Empty && ((agent7.agentName != "Slave" && agent7.startingChunkReal.finalQuest.ownerID == agent7.ownerID && agent7.startingChunkReal.finalQuest.ownerID != 0) || (agent7.startingChunkReal.finalQuest.ownerID == 9999 && agent7.ownerID > 0)))
					{
						agent7.objectMult.NetworkmustBeGuilty = true;
					}
				}
				catch
				{
					Debug.LogError("Couldn't do guilty thing");
				}
			}
			Debug.Log("SETUPMORE4_9");
		}
		if (this.gc.playerAgent.controllerType != "Keyboard" && !this.gc.debugMode)
		{
			Cursor.visible = false;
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
		}
		else
		{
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
			this.gc.agentList[i].agentHitboxScript.mustRefresh = true;
			this.gc.agentList[i].SetImageAngle();
			this.gc.agentList[i].AgentLateUpdate();
			this.gc.agentList[i].melee.MeleeLateUpdate();
			this.gc.agentList[i].gun.GunLateUpdate();
			this.gc.agentList[i].objectSprite.MouseExitAgent();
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
			this.gc.playerAgent.invisible = false;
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
			switch (this.gc.levelTheme)
			{
			case 0:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, byte.MaxValue, byte.MaxValue);
				if (this.gc.sessionDataBig.curLevel <= 1)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(45, 42, 45, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 2)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(31, 28, 54, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 3)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(77, 45, 74, byte.MaxValue);
				}
				break;
			case 1:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, 250, byte.MaxValue);
				if (this.gc.sessionDataBig.curLevel == 4 || (this.gc.debugMode && (this.gc.sessionDataBig.curLevel == 0 || this.gc.sessionDataBig.curLevel == 1)))
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(66, 50, 59, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 5 || (this.gc.debugMode && this.gc.sessionDataBig.curLevel == 2))
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(82, 42, 105, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 6 || (this.gc.debugMode && this.gc.sessionDataBig.curLevel == 3))
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(83, 45, 67, byte.MaxValue);
				}
				break;
			case 2:
				RenderSettings.ambientLight = new Color32(240, 240, byte.MaxValue, byte.MaxValue);
				if (this.gc.sessionDataBig.curLevel == 7 || (this.gc.debugMode && (this.gc.sessionDataBig.curLevel == 0 || this.gc.sessionDataBig.curLevel == 1)))
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(50, 45, 83, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 8 || (this.gc.debugMode && this.gc.sessionDataBig.curLevel == 2))
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(15, 42, 99, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 9 || (this.gc.debugMode && this.gc.sessionDataBig.curLevel == 3))
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(92, 56, 99, byte.MaxValue);
				}
				break;
			case 3:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, byte.MaxValue, byte.MaxValue);
				if (this.gc.sessionDataBig.curLevel <= 10)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(45, 42, 45, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 11)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(31, 28, 54, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 12)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(77, 45, 74, byte.MaxValue);
				}
				break;
			case 4:
				RenderSettings.ambientLight = new Color32(byte.MaxValue, 240, byte.MaxValue, byte.MaxValue);
				if (this.gc.sessionDataBig.curLevel <= 13)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(45, 42, 45, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 14)
				{
					GameObject.Find("Ambient").GetComponent<SpriteRenderer>().color = new Color32(31, 28, 54, byte.MaxValue);
				}
				else if (this.gc.sessionDataBig.curLevel == 15)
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
				if (!(objectName == "Elevator"))
				{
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
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Athlete":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(58.88f, 46.188f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 180;
					break;
				case "Bartender":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(43.715f, 47.106f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Businessman":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(65.465f, 61.24f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Cannibal":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(41.8f, 47.1f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Comedian":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(66.791f, 61.05f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 225;
					break;
				case "Cop":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(65.017f, 61.132f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 315;
					break;
				case "GangbangerB":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(57.6796f, 49.72499f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Gorilla":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(59.5f, 43.5033f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Scientist":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(44f, 52f, 0f), null, unlock.unlockName);
					agent2.extraVar = 12;
					agent2.defaultGoal = "CuriousObject";
					agent2.relationships.SetupInterests();
					agent2.startingAngle = 270;
					this.gc.quests.CreateQuestMarker(agent2, null, "HomeBaseMarker", "SetSeedMarker");
					break;
				case "ShapeShifter":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(46f, 45f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Shopkeeper":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(66.313f, 61.315f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Slavemaster":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(48.06f, 46.97f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(47.56f, 47.45f, 0f), null, "Slave");
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Vampire":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(58.88f, 47.36f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 180;
					break;
				case "Werewolf":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(60.8f, 43.5033f, 0f), null, "WerewolfB");
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Wrestler":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(62.108f, 43.5033f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
					agent2.startingAngle = 270;
					break;
				case "Zombie":
					agent2 = this.gc.spawnerMain.SpawnAgent(new Vector3(55.68f, 42.86f, 0f), null, unlock.unlockName);
					agent2.defaultGoal = "Guard";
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
		if (this.gc.levelShape == 0)
		{
			if (this.gc.sessionDataBig.curLevelEndless == 1 || this.gc.sessionDataBig.curLevelEndless == 4)
			{
				this.levelSizeMax = 20;
			}
			this.mapChunkArray[5, 5].chunkID = 1;
			this.levelSize++;
			int num = global::UnityEngine.Random.Range(3, 7);
			int num2 = global::UnityEngine.Random.Range(3, 7);
			if (this.gc.levelTheme == 3)
			{
				this.levelSizeMax = 40;
				for (int i = 0; i < 10; i++)
				{
					int num3 = i;
					int num4 = num;
					this.mapChunkArray[num3, num4].chunkID = this.levelSize + 1;
					if (i == 0)
					{
						this.mapChunkArray[num3, num4].special = "CanalEndW";
					}
					else if (i == 9)
					{
						this.mapChunkArray[num3, num4].special = "CanalEndE";
					}
					else
					{
						this.mapChunkArray[num3, num4].special = "Canal";
					}
					this.levelSouth = num4;
					this.levelNorth = num4;
					this.levelSize++;
				}
				this.levelSizeMax = 50;
				for (int j = 0; j < 10; j++)
				{
					int num5 = num2;
					int num6 = j;
					this.mapChunkArray[num5, num6].chunkID = this.levelSize + 1;
					if (j == num)
					{
						this.mapChunkArray[num5, num6].special = "CanalCross";
					}
					else if (j == 0)
					{
						this.mapChunkArray[num5, num6].special = "CanalEndN";
					}
					else if (j == 9)
					{
						this.mapChunkArray[num5, num6].special = "CanalEndS";
					}
					else
					{
						this.mapChunkArray[num5, num6].special = "CanalNS";
					}
					this.levelEast = num5;
					this.levelWest = num5;
					this.levelSize++;
				}
			}
			int num7 = 0;
			while (this.levelSize < this.levelSizeMax)
			{
				int num8 = global::UnityEngine.Random.Range(1, 9);
				int num9 = global::UnityEngine.Random.Range(1, 9);
				string text = this.gc.Choose<string>("N", "S", new string[] { "E", "W" });
				if (this.PlaceChunk(text, num8, num9))
				{
					this.levelSize++;
					num7 = 0;
				}
				else
				{
					num7++;
				}
			}
			bool flag = false;
			bool flag2 = false;
			for (int k = 1; k < this.levelSizeMax + 1; k++)
			{
				for (int l = 0; l < this.levelSizeAxis; l++)
				{
					for (int m = 0; m < this.levelSizeAxis; m++)
					{
						if (this.mapChunkArray[l, m].chunkID == k && (this.gc.levelTheme != 3 || num2 != l))
						{
							if (m == this.levelNorth && !flag2)
							{
								this.mapChunkArray[l, m].exitN = true;
								this.mapChunkArray[l, m - 1].chunkID = this.levelSize + 1;
								this.mapChunkArray[l, m - 1].exitS = true;
								this.mapChunkArray[l, m - 1].special = "LevelEnd";
								this.levelSize++;
								flag2 = true;
							}
							else if (m == this.levelSouth && !flag)
							{
								this.mapChunkArray[l, m].exitS = true;
								this.mapChunkArray[l, m + 1].chunkID = this.levelSize + 1;
								this.mapChunkArray[l, m + 1].exitN = true;
								this.mapChunkArray[l, m + 1].special = "LevelStart";
								this.levelSize++;
								flag = true;
							}
						}
					}
				}
			}
			if (this.gc.levelTheme == 3)
			{
				int num10 = -1;
				int num11 = -10;
				int num12 = 0;
				for (int n = 0; n < 2; n++)
				{
					do
					{
						int num13 = global::UnityEngine.Random.Range(0, 10);
						if (this.mapChunkArray[num13, num - 1].chunkID != 0 && this.mapChunkArray[num13, num + 1].chunkID != 0 && Mathf.Abs(num13 - num11) > 2 && this.mapChunkArray[num13, num].special == "Canal")
						{
							num10 = num13;
						}
						num12++;
					}
					while (num10 == -1 && num12 < 100);
					if (num10 == -1)
					{
						num12 = 0;
						do
						{
							int num14 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num14, num - 1].chunkID != 0 && Mathf.Abs(num14 - num11) > 2 && this.mapChunkArray[num14, num].special == "Canal")
							{
								num10 = num14;
							}
							num12++;
						}
						while (num10 == -1 && num12 < 100);
					}
					if (num10 == -1)
					{
						num12 = 0;
						do
						{
							int num15 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num15, num + 1].chunkID != 0 && Mathf.Abs(num15 - num11) > 2 && this.mapChunkArray[num15, num].special == "Canal")
							{
								num10 = num15;
							}
							num12++;
						}
						while (num10 == -1 && num12 < 100);
					}
					if (num10 == -1)
					{
						num12 = 0;
						do
						{
							int num16 = global::UnityEngine.Random.Range(0, 10);
							if (Mathf.Abs(num16 - num11) > 2 && this.mapChunkArray[num16, num].special == "Canal")
							{
								num10 = num16;
							}
							num12++;
						}
						while (num10 == -1 && num12 < 100);
					}
					if (num10 != -1)
					{
						this.mapChunkArray[num10, num].special = "CanalBridge";
					}
					if (num11 == -10)
					{
						num11 = num10;
					}
					num10 = -1;
					num12 = 0;
				}
				int num17 = -1;
				int num18 = -10;
				num12 = 0;
				for (int num19 = 0; num19 < 2; num19++)
				{
					do
					{
						int num20 = global::UnityEngine.Random.Range(0, 10);
						if (this.mapChunkArray[num2 - 1, num20].chunkID != 0 && this.mapChunkArray[num2 + 1, num20].chunkID != 0 && Mathf.Abs(num20 - num18) > 2 && this.mapChunkArray[num2, num20].special == "CanalNS")
						{
							num17 = num20;
						}
						num12++;
					}
					while (num17 == -1 && num12 < 100);
					if (num17 == -1)
					{
						num12 = 0;
						do
						{
							int num21 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num2 - 1, num21].chunkID != 0 && Mathf.Abs(num21 - num18) > 2 && this.mapChunkArray[num2, num21].special == "CanalNS")
							{
								num17 = num21;
							}
							num12++;
						}
						while (num17 == -1 && num12 < 100);
					}
					if (num17 == -1)
					{
						num12 = 0;
						do
						{
							int num22 = global::UnityEngine.Random.Range(0, 10);
							if (this.mapChunkArray[num2 + 1, num22].chunkID != 0 && Mathf.Abs(num22 - num18) > 2 && this.mapChunkArray[num2, num22].special == "CanalNS")
							{
								num17 = num22;
							}
							num12++;
						}
						while (num17 == -1 && num12 < 100);
					}
					if (num17 == -1)
					{
						num12 = 0;
						do
						{
							int num23 = global::UnityEngine.Random.Range(0, 10);
							if (Mathf.Abs(num23 - num18) > 2 && this.mapChunkArray[num2, num23].special == "CanalNS")
							{
								num17 = num23;
							}
							num12++;
						}
						while (num17 == -1 && num12 < 100);
					}
					if (num17 != -1)
					{
						this.mapChunkArray[num2, num17].special = "CanalBridgeNS";
					}
					if (num18 == -10)
					{
						num18 = num17;
					}
					num17 = -1;
					num12 = 0;
				}
			}
		}
		else if (this.gc.levelShape == 2)
		{
			bool flag3 = false;
			while (!flag3)
			{
				this.mapChunkArray = new MapChunk[this.levelSizeAxis, this.levelSizeAxis];
				for (int num24 = 0; num24 < this.levelSizeAxis; num24++)
				{
					for (int num25 = 0; num25 < this.levelSizeAxis; num25++)
					{
						this.mapChunkArray[num24, num25] = new MapChunk();
					}
				}
				int num26 = 5;
				int num27 = 9;
				int num28 = 0;
				this.levelSize = 0;
				this.mapChunkArray[num26, num27].chunkID = 1;
				this.mapChunkArray[num26, num27].exitN = true;
				this.mapChunkArray[num26, num27].special = "LevelStart";
				this.levelSize++;
				while (this.levelSize < this.levelSizeMax && num28 < 100 && !flag3)
				{
					num28++;
					string text2 = this.gc.Choose<string>("N", "N", new string[] { "S", "E", "E", "W", "W" });
					if (this.levelSize == 1)
					{
						text2 = "N";
					}
					if (text2 == "N" && num27 == 1)
					{
						flag3 = true;
					}
					if (!flag3 && this.PlaceChunk(text2, num26, num27))
					{
						if (text2 == "N")
						{
							num27--;
						}
						else if (text2 == "S")
						{
							num27++;
						}
						else if (text2 == "E")
						{
							num26++;
						}
						else if (text2 == "W")
						{
							num26--;
						}
						this.levelSize++;
					}
				}
			}
			bool flag4 = false;
			int num29 = this.levelSize + 1;
			for (int num30 = 1; num30 < this.levelSizeMax + 1; num30++)
			{
				for (int num31 = 0; num31 < this.levelSizeAxis; num31++)
				{
					for (int num32 = 0; num32 < this.levelSizeAxis; num32++)
					{
						if (this.mapChunkArray[num31, num32].chunkID == num30 && this.mapChunkArray[num31, num32].chunkID == this.levelSize && !flag4)
						{
							this.mapChunkArray[num31, num32].exitN = true;
							this.mapChunkArray[num31, num32 - 1].chunkID = this.levelSize + 1;
							this.mapChunkArray[num31, num32 - 1].exitS = true;
							this.mapChunkArray[num31, num32 - 1].special = "LevelEnd";
							num29 = this.levelSize + 1;
							this.levelSize++;
							flag4 = true;
						}
					}
				}
			}
			int num33 = -1;
			int num34 = -1;
			int num35 = -1;
			int num36 = -1;
			int num37 = -1;
			int num38 = -1;
			bool flag5;
			int num39;
			do
			{
				flag5 = true;
				num39 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 3 });
				if (num39 == 2)
				{
					num33 = this.levelSize / 2 + global::UnityEngine.Random.Range(-3, 4);
				}
				else if (num39 == 3)
				{
					num33 = this.levelSize / 3 + global::UnityEngine.Random.Range(-2, 3);
					num34 = this.levelSize * 2 / 3 + global::UnityEngine.Random.Range(-2, 3);
					if (Mathf.Abs(num33 - num34) < 3)
					{
						flag5 = false;
					}
				}
			}
			while (!flag5);
			if (num33 != -1)
			{
				num35 = global::UnityEngine.Random.Range(2, num33);
				num37 = global::UnityEngine.Random.Range(2, num33);
				if (num37 == num35)
				{
					num37 = -1;
				}
			}
			if (num34 != -1)
			{
				num36 = global::UnityEngine.Random.Range(num33 + 1, num34);
				num38 = global::UnityEngine.Random.Range(num33 + 1, num34);
				if (num38 == num36)
				{
					num38 = -1;
				}
			}
			int num40;
			int num41;
			if (num34 != -1)
			{
				num40 = global::UnityEngine.Random.Range(num34 + 1, num29);
				num41 = global::UnityEngine.Random.Range(num34 + 1, num29);
				if (num41 == num40)
				{
					num41 = -1;
				}
			}
			else if (num33 != -1)
			{
				num40 = global::UnityEngine.Random.Range(num33 + 1, num29);
				num41 = global::UnityEngine.Random.Range(num33 + 1, num29);
				if (num41 == num40)
				{
					num41 = -1;
				}
			}
			else
			{
				num40 = global::UnityEngine.Random.Range(2, num29);
				num41 = global::UnityEngine.Random.Range(2, num29);
				if (num41 == num40)
				{
					num41 = -1;
				}
			}
			Debug.Log(string.Concat(new object[]
			{
				"Num Sectors: ", num39, " - Door 1: ", num33, " - Door 2: ", num34, " - End: ", num29, " - Branch 1: ", num35,
				" - Branch 2: ", num36, " - Branch 3: ", num40, " - Branch 4: ", num37, " - Branch 5: ", num38, " - Branch 6: ", num41
			}));
			for (int num42 = 0; num42 < this.levelSizeAxis; num42++)
			{
				for (int num43 = 0; num43 < this.levelSizeAxis; num43++)
				{
					if (this.mapChunkArray[num42, num43].chunkID < num33 && this.mapChunkArray[num42, num43].chunkID != 0)
					{
						this.mapChunkArray[num42, num43].sector = 1;
					}
					else if (this.mapChunkArray[num42, num43].chunkID > num33 && this.mapChunkArray[num42, num43].chunkID < num34 && this.mapChunkArray[num42, num43].chunkID != 0)
					{
						this.mapChunkArray[num42, num43].sector = 2;
					}
					else if (this.mapChunkArray[num42, num43].chunkID > num33 && this.mapChunkArray[num42, num43].chunkID > num34 && this.mapChunkArray[num42, num43].chunkID < num29 && this.mapChunkArray[num42, num43].chunkID != 0)
					{
						this.mapChunkArray[num42, num43].sector = 3;
					}
					else if (this.mapChunkArray[num42, num43].chunkID == num33)
					{
						this.mapChunkArray[num42, num43].sector = 1;
						this.mapChunkArray[num42, num43].functionType = "Door";
					}
					else if (this.mapChunkArray[num42, num43].chunkID == num34)
					{
						this.mapChunkArray[num42, num43].sector = 2;
						this.mapChunkArray[num42, num43].functionType = "Door";
					}
					else if (this.mapChunkArray[num42, num43].chunkID == num29)
					{
						this.mapChunkArray[num42, num43].sector = 3;
					}
				}
			}
			for (int num44 = 0; num44 < this.levelSizeAxis; num44++)
			{
				for (int num45 = 0; num45 < this.levelSizeAxis; num45++)
				{
					if (this.mapChunkArray[num44, num45].chunkID == num35 || this.mapChunkArray[num44, num45].chunkID == num36 || this.mapChunkArray[num44, num45].chunkID == num40 || this.mapChunkArray[num44, num45].chunkID == num37 || this.mapChunkArray[num44, num45].chunkID == num38 || this.mapChunkArray[num44, num45].chunkID == num41)
					{
						int num46 = 0;
						int num28 = 0;
						int num26 = num44;
						int num27 = num45;
						bool flag6 = false;
						int num47 = global::UnityEngine.Random.Range(1, 5);
						while (num46 < num47 && num28 < 100)
						{
							num28++;
							string text3 = this.gc.Choose<string>("N", "S", new string[] { "E", "W" });
							if (this.PlaceChunk(text3, num26, num27))
							{
								if (text3 == "N")
								{
									num27--;
								}
								else if (text3 == "S")
								{
									num27++;
								}
								else if (text3 == "E")
								{
									num26++;
								}
								else if (text3 == "W")
								{
									num26--;
								}
								num46++;
								this.levelSize++;
								if (this.mapChunkArray[num44, num45].chunkID == num35 || this.mapChunkArray[num44, num45].chunkID == num37)
								{
									this.mapChunkArray[num26, num27].sector = 1;
								}
								else if (this.mapChunkArray[num44, num45].chunkID == num36 || this.mapChunkArray[num44, num45].chunkID == num38)
								{
									this.mapChunkArray[num26, num27].sector = 2;
								}
								else if (this.mapChunkArray[num44, num45].chunkID == num40 || this.mapChunkArray[num44, num45].chunkID == num41)
								{
									this.mapChunkArray[num26, num27].sector = 3;
								}
								if (num46 == num47)
								{
									this.PlaceKeyOrTreasure(num46, flag6, num26, num27);
								}
							}
						}
						if (num46 == 0)
						{
							if (this.mapChunkArray[num44, num45].chunkID == num35)
							{
								num35 = -1;
							}
							if (this.mapChunkArray[num44, num45].chunkID == num36)
							{
								num36 = -1;
							}
							if (this.mapChunkArray[num44, num45].chunkID == num40)
							{
								num40 = -1;
							}
							if (this.mapChunkArray[num44, num45].chunkID == num37)
							{
								num37 = -1;
							}
							if (this.mapChunkArray[num44, num45].chunkID == num38)
							{
								num38 = -1;
							}
							if (this.mapChunkArray[num44, num45].chunkID == num41)
							{
								num41 = -1;
							}
						}
						else if (num28 == 100)
						{
							this.PlaceKeyOrTreasure(num46, flag6, num26, num27);
						}
					}
				}
			}
			for (int num48 = 0; num48 < this.levelSizeAxis; num48++)
			{
				for (int num49 = 0; num49 < this.levelSizeAxis; num49++)
				{
					if (!this.placedKey1 && this.mapChunkArray[num48, num49].chunkID == num33)
					{
						this.mapChunkArray[num48, num49].functionType = string.Empty;
					}
					if (!this.placedKey2 && this.mapChunkArray[num48, num49].chunkID == num34)
					{
						this.mapChunkArray[num48, num49].functionType = string.Empty;
					}
					if (this.placedKey3 || this.mapChunkArray[num48, num49].chunkID == num29)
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
					for (int k = i * 16; k < i * 16 + 16; k++)
					{
						for (int l = 160 - j * 16; l > 160 - j * 16 - 16; l--)
						{
							this.tilemapWalls.ClearTile(k, l - 1, 0);
							this.tileInfo.tileArray[k, l - 1].chunkID = this.mapChunkArray[i, j].chunkID;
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
							}
							else
							{
								num = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
							}
							this.tilemapFloors2.SetTile(k, l - 1, 0, num);
						}
					}
				}
				else if (!this.gc.holeLevel)
				{
					this.mapChunkArray[i, j].filled = true;
					for (int m = i * 16; m < i * 16 + 16; m++)
					{
						for (int n = 160 - j * 16; n > 160 - j * 16 - 16; n--)
						{
							if (m != 0 && n != 160 && m != (this.levelSizeAxis - 1) * 16 + 16 - 1 && n != 160 - (this.levelSizeAxis - 1) * 16 - 16 + 1)
							{
								int num2 = 0;
								int num3 = 0;
								switch (this.gc.levelTheme)
								{
								case 0:
									num2 = 72;
									num3 = 140;
									break;
								case 1:
									num2 = 244;
									num3 = 1015;
									break;
								case 2:
									num2 = 220;
									num3 = 1085;
									break;
								case 3:
									num2 = 228;
									num3 = 1155;
									break;
								case 4:
									num2 = 236;
									num3 = 1225;
									break;
								}
								this.tilemapWalls.SetTile(m, n - 1, 0, 0);
								this.tileInfo.tileArray[m, n - 1].wallMaterialOffset = num2;
								this.tileInfo.tileArray[m, n - 1].wallMaterialOffsetTop = num3;
								this.tileInfo.tileArray[m, n - 1].wallFrontVariation = true;
								this.tileInfo.tileArray[m, n - 1].wallMaterial = "Border";
								int num4 = 0;
								if (this.gc.levelShape == 0 && this.gc.levelType != "HomeBase")
								{
									if (this.gc.levelTheme == 0)
									{
										num4 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesMain", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 1)
									{
										num4 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 2)
									{
										num4 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesOutdoor", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 3)
									{
										num4 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesDowntown", "RandomFloorsWalls"));
									}
									else if (this.gc.levelTheme == 4)
									{
										num4 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
									}
								}
								else
								{
									num4 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesBuilding", "RandomFloorsWalls"));
								}
								this.tilemapFloors2.SetTile(m, n - 1, 0, num4);
								this.tileInfo.tileArray[m, n - 1].chunkID = this.mapChunkArray[i, j].chunkID;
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
		else if (this.gc.sessionDataBig.curLevelEndless == 1 || this.gc.sessionDataBig.curLevelEndless == 3 || this.gc.sessionDataBig.curLevelEndless == 4)
		{
			this.gc.quests.questTriesTotal = 2;
		}
		else if (this.gc.sessionDataBig.curLevelEndless == 6)
		{
			this.gc.quests.questTriesTotal = 3;
		}
		bool flag = false;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int totalQuests = this.gc.quests.totalQuests;
		while (!flag)
		{
			flag = true;
			for (int num10 = 0; num10 < this.levelSizeAxis; num10++)
			{
				for (int num11 = 0; num11 < this.levelSizeAxis; num11++)
				{
					if (this.mapChunkArray[num10, num11].chunkID != 0 && !this.mapChunkArray[num10, num11].filled)
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				int num12 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				int num13 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				if (!this.mapChunkArray[num12, num13].filled)
				{
					MapChunk mapChunk = this.mapChunkArray[num12, num13];
					MapChunk mapChunk2 = null;
					MapChunk mapChunk3 = null;
					MapChunk mapChunk4 = null;
					if (mapChunk.chunkID != 0 && !mapChunk.filled)
					{
						mapChunk.filled = true;
						int num14 = 0;
						string text = "Normal";
						string text2 = "Normal";
						int num15 = 0;
						int num16 = 1;
						bool exitN = mapChunk.exitN;
						bool exitS = mapChunk.exitS;
						bool exitE = mapChunk.exitE;
						bool exitW = mapChunk.exitW;
						int num17 = 0;
						int num18 = 0;
						int num19 = 0;
						int num20 = 0;
						int num21 = 0;
						int num22 = 0;
						int num23 = 0;
						int num24 = 0;
						if (mapChunk.special == string.Empty && mapChunk.functionType == string.Empty)
						{
							if ((num6 == 0 || (this.gc.levelTheme == 3 && num6 < 2)) && num8 < 50)
							{
								num23 = 1;
								num24 = 4;
								num8++;
							}
							else if ((num5 == 0 || (this.gc.levelTheme == 3 && num5 < 2)) && num7 < 50)
							{
								num23 = 1;
								num24 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								num7++;
							}
							else if (num5 >= 3 && num6 >= 2)
							{
								num23 = 0;
							}
							else
							{
								num23 = this.gc.Choose<int>(0, 0, new int[] { 0, 1 });
								if (num5 < 3 && num6 < 2)
								{
									num24 = this.gc.Choose<int>(0, 1, new int[] { 2, 3, 4 });
								}
								else if (num5 < 3 && num6 >= 2)
								{
									num24 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								}
								else if (num5 >= 3 && num6 < 2)
								{
									num24 = 4;
								}
							}
						}
						float num25 = 0f;
						float num26 = 0f;
						bool flag2 = false;
						if (num23 == 1 && num12 > 0 && num13 > 0 && num12 < this.levelSizeAxis - 1 && num13 < this.levelSizeAxis - 1 && mapChunk.special == string.Empty)
						{
							if (num24 == 0)
							{
								mapChunk2 = this.mapChunkArray[num12, num13 + 1];
								if (mapChunk.exitS && !mapChunk2.filled && mapChunk2.special == string.Empty && mapChunk2.functionType == string.Empty && mapChunk.sector == mapChunk2.sector)
								{
									num17 = num12;
									num18 = num13 + 1;
									mapChunk2.filled = true;
									this.SetMultiChunkID(mapChunk2.chunkID, mapChunk.chunkID);
									mapChunk2.chunkID = mapChunk.chunkID;
									num14 = 5;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num15 = 0;
									num16 = 1;
									num25 = 0f;
									num26 = -this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									mapChunk.blockedS = true;
									mapChunk2.blockedN = true;
									num5++;
									flag2 = true;
								}
							}
							else if (num24 == 1)
							{
								mapChunk2 = this.mapChunkArray[num12, num13 - 1];
								if (mapChunk.exitN && !mapChunk2.filled && mapChunk2.special == string.Empty && mapChunk2.functionType == string.Empty && mapChunk.sector == mapChunk2.sector)
								{
									num17 = num12;
									num18 = num13 - 1;
									mapChunk2.filled = true;
									this.SetMultiChunkID(mapChunk2.chunkID, mapChunk.chunkID);
									mapChunk2.chunkID = mapChunk.chunkID;
									num14 = 5;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num15 = 0;
									num16 = 1;
									num25 = 0f;
									num26 = this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									mapChunk.blockedN = true;
									mapChunk2.blockedS = true;
									num5++;
									flag2 = true;
								}
							}
							else if (num24 == 2)
							{
								mapChunk2 = this.mapChunkArray[num12 + 1, num13];
								if (mapChunk.exitE && !mapChunk2.filled && mapChunk2.special == string.Empty && mapChunk2.functionType == string.Empty && mapChunk.sector == mapChunk2.sector)
								{
									num17 = num12 + 1;
									num18 = num13;
									mapChunk2.filled = true;
									this.SetMultiChunkID(mapChunk2.chunkID, mapChunk.chunkID);
									mapChunk2.chunkID = mapChunk.chunkID;
									num14 = 5;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num15 = 1;
									num16 = 1;
									num25 = this.halfChunkSize;
									num26 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									mapChunk.blockedE = true;
									mapChunk2.blockedW = true;
									num5++;
									flag2 = true;
								}
							}
							else if (num24 == 3)
							{
								mapChunk2 = this.mapChunkArray[num12 - 1, num13];
								if (mapChunk.exitW && !mapChunk2.filled && mapChunk2.special == string.Empty && mapChunk2.functionType == string.Empty && mapChunk.sector == mapChunk2.sector)
								{
									num17 = num12 - 1;
									num18 = num13;
									mapChunk2.filled = true;
									this.SetMultiChunkID(mapChunk2.chunkID, mapChunk.chunkID);
									mapChunk2.chunkID = mapChunk.chunkID;
									num14 = 5;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num15 = 1;
									num16 = 1;
									num25 = -this.halfChunkSize;
									num26 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									mapChunk.blockedW = true;
									mapChunk2.blockedE = true;
									num5++;
									flag2 = true;
								}
							}
							else if (num24 == 4)
							{
								mapChunk2 = this.mapChunkArray[num12 + 1, num13];
								mapChunk3 = this.mapChunkArray[num12, num13 + 1];
								mapChunk4 = this.mapChunkArray[num12 + 1, num13 + 1];
								if (mapChunk.exitS && !mapChunk2.filled && mapChunk2.special == string.Empty && mapChunk2.functionType == string.Empty && mapChunk.sector == mapChunk2.sector && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk.sector == mapChunk3.sector && !mapChunk4.filled && mapChunk4.special == string.Empty && mapChunk4.functionType == string.Empty && mapChunk.sector == mapChunk4.sector)
								{
									num17 = num12 + 1;
									num18 = num13;
									num19 = num12;
									num20 = num13 + 1;
									num21 = num12 + 1;
									num22 = num13 + 1;
									this.SetMultiChunkID(mapChunk2.chunkID, mapChunk.chunkID);
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk.chunkID);
									this.SetMultiChunkID(mapChunk4.chunkID, mapChunk.chunkID);
									mapChunk2.filled = true;
									mapChunk2.chunkID = mapChunk.chunkID;
									mapChunk3.filled = true;
									mapChunk3.chunkID = mapChunk.chunkID;
									mapChunk4.filled = true;
									mapChunk4.chunkID = mapChunk.chunkID;
									num14 = 6;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num15 = this.gc.Choose<int>(0, 1, new int[0]);
									num16 = 1;
									num25 = this.halfChunkSize;
									num26 = -this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
										mapChunk4.exitN = true;
										mapChunk4.exitS = true;
										mapChunk4.exitE = true;
										mapChunk4.exitW = true;
									}
									else
									{
										mapChunk.exitE = true;
										mapChunk.exitS = true;
										mapChunk2.exitW = true;
										mapChunk2.exitS = true;
										mapChunk3.exitN = true;
										mapChunk3.exitE = true;
										mapChunk4.exitN = true;
										mapChunk4.exitW = true;
									}
									mapChunk.blockedS = true;
									mapChunk.blockedE = true;
									mapChunk2.blockedS = true;
									mapChunk2.blockedW = true;
									mapChunk3.blockedN = true;
									mapChunk3.blockedE = true;
									mapChunk4.blockedN = true;
									mapChunk4.blockedW = true;
									num6++;
									flag2 = true;
								}
							}
							if (num16 == 0)
							{
								num23 = 0;
							}
							else if (this.gc.levelShape == 0)
							{
								mapChunk.exitN = true;
								mapChunk.exitS = true;
								mapChunk.exitE = true;
								mapChunk.exitW = true;
							}
						}
						if (!flag2 && num23 != 0)
						{
							mapChunk.filled = false;
						}
						else
						{
							if (num23 == 0)
							{
								if (exitN && exitS && exitE && exitW)
								{
									num14 = 0;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num15 = this.gc.Choose<int>(0, 1, new int[0]);
								}
								else if (!exitN && exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 1;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									if (num14 == 0)
									{
										mapChunk.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 1;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									if (num14 == 0)
									{
										mapChunk.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 1;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									num15 = 1;
									if (num14 == 0)
									{
										mapChunk.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 1;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num15 = 1;
									if (num14 == 0)
									{
										mapChunk.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (!exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 2;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 0, new int[] { 2 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num15 = 1;
									if (num14 == 0)
									{
										mapChunk.exitN = true;
										mapChunk.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 2;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 0, new int[] { 2 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									if (num14 == 0)
									{
										mapChunk.exitE = true;
										mapChunk.exitW = true;
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (!exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 3;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Normal";
									if (num14 == 0)
									{
										mapChunk.exitN = true;
										mapChunk.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num14 == 1)
									{
										mapChunk.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (!exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 3;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Normal";
									if (num14 == 0)
									{
										mapChunk.exitN = true;
										mapChunk.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num14 == 1)
									{
										mapChunk.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 3;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Reverse";
									if (num14 == 0)
									{
										mapChunk.exitS = true;
										mapChunk.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num14 == 1)
									{
										mapChunk.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 3;
									}
									else
									{
										num14 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Reverse";
									if (num14 == 0)
									{
										mapChunk.exitS = true;
										mapChunk.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num15 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num14 == 1)
									{
										mapChunk.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (!exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 4;
									}
									else
									{
										num14 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									if (num14 == 1)
									{
										mapChunk.exitE = true;
										mapChunk.exitW = true;
									}
									else if (num14 == 2)
									{
										mapChunk.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num14 == 3)
									{
										if (text == "Normal")
										{
											mapChunk.exitE = true;
										}
										else if (text == "Reverse")
										{
											mapChunk.exitW = true;
										}
									}
								}
								else if (exitN && !exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 4;
									}
									else
									{
										num14 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									if (num14 == 1)
									{
										mapChunk.exitE = true;
										mapChunk.exitW = true;
									}
									else if (num14 == 2)
									{
										mapChunk.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num14 == 3)
									{
										if (text == "Normal")
										{
											mapChunk.exitE = true;
										}
										else if (text == "Reverse")
										{
											mapChunk.exitW = true;
										}
									}
								}
								else if (!exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 4;
									}
									else
									{
										num14 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num15 = 1;
									if (num14 == 1)
									{
										mapChunk.exitN = true;
										mapChunk.exitS = true;
									}
									else if (num14 == 2)
									{
										mapChunk.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num14 == 3)
									{
										if (text2 == "Normal")
										{
											mapChunk.exitS = true;
										}
										else if (text2 == "Reverse")
										{
											mapChunk.exitN = true;
										}
									}
								}
								else if (!exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num14 = 4;
									}
									else
									{
										num14 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									num15 = 1;
									if (num14 == 1)
									{
										mapChunk.exitN = true;
										mapChunk.exitS = true;
									}
									else if (num14 == 2)
									{
										mapChunk.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num14 == 3)
									{
										if (text2 == "Normal")
										{
											mapChunk.exitS = true;
										}
										else if (text2 == "Reverse")
										{
											mapChunk.exitN = true;
										}
									}
								}
							}
							if (mapChunk.special == "LevelStart")
							{
								num14 = 10;
								mapChunk.exitN = true;
								mapChunk.exitS = false;
								mapChunk.exitE = false;
								mapChunk.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
								text2 = "Reverse";
								num15 = 0;
							}
							else if (mapChunk.special == "LevelEnd")
							{
								num14 = 11;
								mapChunk.exitN = false;
								mapChunk.exitS = true;
								mapChunk.exitE = false;
								mapChunk.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "Canal")
							{
								num14 = 12;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "CanalBridge")
							{
								num14 = 13;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "CanalEndE")
							{
								num14 = 14;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "CanalEndW")
							{
								num14 = 15;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "CanalCross")
							{
								num14 = 16;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "CanalNS")
							{
								num14 = 17;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "CanalEndN")
							{
								num14 = 18;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "CanalEndS")
							{
								num14 = 19;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							else if (mapChunk.special == "CanalBridgeNS")
							{
								num14 = 20;
								text = "Normal";
								text2 = "Normal";
								num15 = 0;
							}
							if (this.gc.levelTheme == 2)
							{
								if (num14 >= 1 && num14 <= 4)
								{
									num14 = 0;
								}
							}
							else if (this.gc.levelTheme == 3)
							{
								if (num13 < 9)
								{
									if (this.mapChunkArray[num12, num13 + 1].special.Contains("Canal") && this.mapChunkArray[num12, num13].special == string.Empty)
									{
										num14 = 0;
									}
								}
								else if (num13 > 0 && this.mapChunkArray[num12, num13 - 1].special.Contains("Canal") && this.mapChunkArray[num12, num13].special == string.Empty)
								{
									num14 = 0;
								}
								if (num12 < 9)
								{
									if (this.mapChunkArray[num12 + 1, num13].special.Contains("Canal") && this.mapChunkArray[num12, num13].special == string.Empty)
									{
										num14 = 0;
									}
								}
								else if (num12 > 0 && this.mapChunkArray[num12 - 1, num13].special.Contains("Canal") && this.mapChunkArray[num12, num13].special == string.Empty)
								{
									num14 = 0;
								}
							}
							GameObject gameObject = this.chunkList[0];
							bool flag3 = false;
							Vector3 vector = new Vector2(this.chunkSize * (float)num12 - this.halfTileSize + this.halfChunkSize + num25, -this.chunkSize * (float)num13 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize + num26);
							int num27 = 0;
							while (!flag3)
							{
								int num28 = global::UnityEngine.Random.Range(0, this.chunkList.Count);
								if (this.chunkList[num28] == null)
								{
									flag3 = false;
								}
								else if (num27 < 500 && this.chunkList[num28].GetComponent<Chunk>().shape == num14 && this.CanUseChunk(this.chunkList[num28].gameObject, true, num28, num14, vector) && this.chunkList[num28].GetComponent<Chunk>().functionType == mapChunk.functionType)
								{
									flag3 = true;
								}
								else if (num27 >= 500 && this.chunkList[num28].GetComponent<Chunk>().shape == num14 && this.CanUseChunk(this.chunkList[num28].gameObject, false, num28, num14, vector) && this.chunkList[num28].GetComponent<Chunk>().functionType == mapChunk.functionType)
								{
									flag3 = true;
								}
								if (flag3)
								{
									gameObject = this.chunkList[num28];
									if (!this.gc.sessionData.usedChunks.Contains(num28))
									{
										this.gc.sessionData.usedChunks.Add(num28);
									}
									this.usedChunksThisLevel.Add(gameObject);
								}
								num27++;
							}
							Chunk component = gameObject.GetComponent<Chunk>();
							GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, base.transform.position, base.transform.rotation);
							Vector2 vector2 = new Vector2(gameObject2.transform.position.x + this.chunkSize * (float)num12 - this.halfTileSize + this.halfChunkSize, gameObject2.transform.position.y - this.chunkSize * (float)num13 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
							Vector2 vector3 = new Vector2(gameObject2.transform.position.x + this.chunkSize * (float)num17 - this.halfTileSize + this.halfChunkSize, gameObject2.transform.position.y - this.chunkSize * (float)num18 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
							Vector2 vector4 = new Vector2(gameObject2.transform.position.x + this.chunkSize * (float)num19 - this.halfTileSize + this.halfChunkSize, gameObject2.transform.position.y - this.chunkSize * (float)num20 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
							Vector2 vector5 = new Vector2(gameObject2.transform.position.x + this.chunkSize * (float)num21 - this.halfTileSize + this.halfChunkSize, gameObject2.transform.position.y - this.chunkSize * (float)num22 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
							gameObject2.transform.position = vector;
							gameObject2.name = string.Concat(new object[]
							{
								gameObject2.name, ".", num12, ".", num13, " (", mapChunk.chunkID, ") ", mapChunk.special, " | ",
								component.functionType, " | ", component.description
							});
							gameObject2.transform.parent = this.gc.chunksNest.transform;
							gameObject2.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
							IEnumerator enumerator = gameObject2.transform.GetEnumerator();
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
							Chunk component2 = gameObject2.GetComponent<Chunk>();
							this.levelChunks.Add(component2);
							component2.chunkID = mapChunk.chunkID;
							component2.sector = mapChunk.sector;
							component2.chunkX = num12;
							component2.chunkY = num13;
							component2.chunkPos = gameObject2.transform.position;
							if (num23 == 0)
							{
								component2.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, gameObject2.transform.position, base.transform.rotation);
								component2.chunkLeash1.transform.parent = gameObject2.transform;
								component2.chunkSize = "Normal";
							}
							else if (num24 < 4)
							{
								component2.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, gameObject2.transform.position, base.transform.rotation);
								component2.chunkLeash1.transform.parent = gameObject2.transform;
								component2.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(gameObject2.transform.position.x, gameObject2.transform.position.y + this.halfChunkSize), base.transform.rotation);
								component2.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(gameObject2.transform.position.x, gameObject2.transform.position.y - this.halfChunkSize), base.transform.rotation);
								component2.chunkLeash2.transform.parent = gameObject2.transform;
								component2.chunkLeash3.transform.parent = gameObject2.transform;
								component2.chunkSize = "Long";
							}
							else if (num24 == 4)
							{
								component2.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(gameObject2.transform.position.x + this.halfChunkSize, gameObject2.transform.position.y + this.halfChunkSize), base.transform.rotation);
								component2.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(gameObject2.transform.position.x + this.halfChunkSize, gameObject2.transform.position.y - this.halfChunkSize), base.transform.rotation);
								component2.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(gameObject2.transform.position.x - this.halfChunkSize, gameObject2.transform.position.y + this.halfChunkSize), base.transform.rotation);
								component2.chunkLeash4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, new Vector2(gameObject2.transform.position.x - this.halfChunkSize, gameObject2.transform.position.y - this.halfChunkSize), base.transform.rotation);
								component2.chunkLeash1.transform.parent = gameObject2.transform;
								component2.chunkLeash2.transform.parent = gameObject2.transform;
								component2.chunkLeash3.transform.parent = gameObject2.transform;
								component2.chunkLeash4.transform.parent = gameObject2.transform;
								component2.chunkSize = "Huge";
							}
							if (num15 == 1)
							{
								gameObject2.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
								component2.chunkRotate = num15;
							}
							if (text == "Reverse")
							{
								gameObject2.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
								component2.chunkDirX = text;
							}
							if (text2 == "Reverse")
							{
								gameObject2.transform.localScale = new Vector3(gameObject2.transform.localScale.x, -0.01f, 1f);
								component2.chunkDirY = text2;
							}
							if (this.gc.levelShape == 2)
							{
								bool flag4 = num23 != 0 || this.gc.percentChance(30);
								if (flag4)
								{
									if (!mapChunk.exitN)
									{
										GameObject gameObject3 = this.CreateSingleWall("WallHorizontal", gameObject2, vector2);
										gameObject3.transform.position = new Vector2(gameObject3.transform.position.x, gameObject3.transform.position.y + 4.8f);
									}
									else if (!mapChunk.blockedN && !this.mapChunkArray[num12, num13 - 1].doorS)
									{
										GameObject gameObject4 = this.CreateSingleWall("WallHorizontalSplit", gameObject2, vector2);
										gameObject4.transform.position = new Vector2(gameObject4.transform.position.x, gameObject4.transform.position.y + 4.8f);
										this.mapChunkArray[num12, num13].doorN = true;
									}
									if (num23 != 0)
									{
										if (!mapChunk2.exitN)
										{
											GameObject gameObject5 = this.CreateSingleWall("WallHorizontal", gameObject2, vector3);
											gameObject5.transform.position = new Vector2(gameObject5.transform.position.x, gameObject5.transform.position.y + 4.8f);
										}
										else if (!mapChunk2.blockedN && !this.mapChunkArray[num17, num18 - 1].doorS)
										{
											GameObject gameObject6 = this.CreateSingleWall("WallHorizontalSplit", gameObject2, vector3);
											gameObject6.transform.position = new Vector2(gameObject6.transform.position.x, gameObject6.transform.position.y + 4.8f);
											this.mapChunkArray[num17, num18].doorN = true;
										}
										if (num24 == 4)
										{
											if (!mapChunk3.exitN)
											{
												GameObject gameObject7 = this.CreateSingleWall("WallHorizontal", gameObject2, vector4);
												gameObject7.transform.position = new Vector2(gameObject7.transform.position.x, gameObject7.transform.position.y + 4.8f);
											}
											else if (!mapChunk3.blockedN && !this.mapChunkArray[num19, num20 - 1].doorS)
											{
												GameObject gameObject8 = this.CreateSingleWall("WallHorizontalSplit", gameObject2, vector4);
												gameObject8.transform.position = new Vector2(gameObject8.transform.position.x, gameObject8.transform.position.y + 4.8f);
												this.mapChunkArray[num19, num20].doorN = true;
											}
											if (!mapChunk4.exitN)
											{
												GameObject gameObject9 = this.CreateSingleWall("WallHorizontal", gameObject2, vector5);
												gameObject9.transform.position = new Vector2(gameObject9.transform.position.x, gameObject9.transform.position.y + 4.8f);
											}
											else if (!mapChunk4.blockedN && !this.mapChunkArray[num21, num22 - 1].doorS)
											{
												GameObject gameObject10 = this.CreateSingleWall("WallHorizontalSplit", gameObject2, vector5);
												gameObject10.transform.position = new Vector2(gameObject10.transform.position.x, gameObject10.transform.position.y + 4.8f);
												this.mapChunkArray[num21, num22].doorN = true;
											}
										}
									}
								}
								flag4 = num23 != 0 || this.gc.percentChance(30);
								if (flag4)
								{
									if (!mapChunk.exitS)
									{
										GameObject gameObject11 = this.CreateSingleWall("WallHorizontal", gameObject2, vector2);
										gameObject11.transform.position = new Vector2(gameObject11.transform.position.x, gameObject11.transform.position.y - 4.8f);
									}
									else if (!mapChunk.blockedS && !this.mapChunkArray[num12, num13 + 1].doorN)
									{
										GameObject gameObject12 = this.CreateSingleWall("WallHorizontalSplit", gameObject2, vector2);
										gameObject12.transform.position = new Vector2(gameObject12.transform.position.x, gameObject12.transform.position.y - 4.8f);
										this.mapChunkArray[num12, num13].doorS = true;
									}
									if (num23 != 0)
									{
										if (!mapChunk2.exitS)
										{
											GameObject gameObject13 = this.CreateSingleWall("WallHorizontal", gameObject2, vector3);
											gameObject13.transform.position = new Vector2(gameObject13.transform.position.x, gameObject13.transform.position.y - 4.8f);
										}
										else if (!mapChunk2.blockedS && !this.mapChunkArray[num17, num18 + 1].doorN)
										{
											GameObject gameObject14 = this.CreateSingleWall("WallHorizontalSplit", gameObject2, vector3);
											gameObject14.transform.position = new Vector2(gameObject14.transform.position.x, gameObject14.transform.position.y - 4.8f);
											this.mapChunkArray[num17, num18].doorS = true;
										}
										if (num24 == 4)
										{
											if (!mapChunk3.exitS)
											{
												GameObject gameObject15 = this.CreateSingleWall("WallHorizontal", gameObject2, vector4);
												gameObject15.transform.position = new Vector2(gameObject15.transform.position.x, gameObject15.transform.position.y - 4.8f);
											}
											else if (!mapChunk3.blockedS && !this.mapChunkArray[num19, num20 + 1].doorN)
											{
												GameObject gameObject16 = this.CreateSingleWall("WallHorizontalSplit", gameObject2, vector4);
												gameObject16.transform.position = new Vector2(gameObject16.transform.position.x, gameObject16.transform.position.y - 4.8f);
												this.mapChunkArray[num19, num20].doorS = true;
											}
											if (!mapChunk4.exitS)
											{
												GameObject gameObject17 = this.CreateSingleWall("WallHorizontal", gameObject2, vector5);
												gameObject17.transform.position = new Vector2(gameObject17.transform.position.x, gameObject17.transform.position.y - 4.8f);
											}
											else if (!mapChunk4.blockedS && !this.mapChunkArray[num21, num22 + 1].doorN)
											{
												GameObject gameObject18 = this.CreateSingleWall("WallHorizontalSplit", gameObject2, vector5);
												gameObject18.transform.position = new Vector2(gameObject18.transform.position.x, gameObject18.transform.position.y - 4.8f);
												this.mapChunkArray[num21, num22].doorS = true;
											}
										}
									}
								}
								flag4 = num23 != 0 || this.gc.percentChance(30);
								if (flag4)
								{
									if (!mapChunk.exitE)
									{
										GameObject gameObject19 = this.CreateSingleWall("WallVertical", gameObject2, vector2);
										gameObject19.transform.position = new Vector2(gameObject19.transform.position.x + 4.8f, gameObject19.transform.position.y);
									}
									else if (!mapChunk.blockedE && !this.mapChunkArray[num12 + 1, num13].doorW)
									{
										GameObject gameObject20 = this.CreateSingleWall("WallVerticalSplit", gameObject2, vector2);
										gameObject20.transform.position = new Vector2(gameObject20.transform.position.x + 4.8f, gameObject20.transform.position.y);
										this.mapChunkArray[num12, num13].doorE = true;
									}
									if (num23 != 0)
									{
										if (!mapChunk2.exitE)
										{
											GameObject gameObject21 = this.CreateSingleWall("WallVertical", gameObject2, vector3);
											gameObject21.transform.position = new Vector2(gameObject21.transform.position.x + 4.8f, gameObject21.transform.position.y);
										}
										else if (!mapChunk2.blockedE && !this.mapChunkArray[num17 + 1, num18].doorW)
										{
											GameObject gameObject22 = this.CreateSingleWall("WallVerticalSplit", gameObject2, vector3);
											gameObject22.transform.position = new Vector2(gameObject22.transform.position.x + 4.8f, gameObject22.transform.position.y);
											this.mapChunkArray[num17, num18].doorE = true;
										}
										if (num24 == 4)
										{
											if (!mapChunk3.exitE)
											{
												GameObject gameObject23 = this.CreateSingleWall("WallVertical", gameObject2, vector4);
												gameObject23.transform.position = new Vector2(gameObject23.transform.position.x + 4.8f, gameObject23.transform.position.y);
											}
											else if (!mapChunk3.blockedE && !this.mapChunkArray[num19 + 1, num20].doorW)
											{
												GameObject gameObject24 = this.CreateSingleWall("WallVerticalSplit", gameObject2, vector4);
												gameObject24.transform.position = new Vector2(gameObject24.transform.position.x + 4.8f, gameObject24.transform.position.y);
												this.mapChunkArray[num19, num20].doorE = true;
											}
											if (!mapChunk4.exitE)
											{
												GameObject gameObject25 = this.CreateSingleWall("WallVertical", gameObject2, vector5);
												gameObject25.transform.position = new Vector2(gameObject25.transform.position.x + 4.8f, gameObject25.transform.position.y);
											}
											else if (!mapChunk4.blockedE && !this.mapChunkArray[num21 + 1, num22].doorW)
											{
												GameObject gameObject26 = this.CreateSingleWall("WallVerticalSplit", gameObject2, vector5);
												gameObject26.transform.position = new Vector2(gameObject26.transform.position.x + 4.8f, gameObject26.transform.position.y);
												this.mapChunkArray[num21, num22].doorE = true;
											}
										}
									}
								}
								flag4 = num23 != 0 || this.gc.percentChance(30);
								if (flag4)
								{
									if (!mapChunk.exitW)
									{
										GameObject gameObject27 = this.CreateSingleWall("WallVertical", gameObject2, vector2);
										gameObject27.transform.position = new Vector2(gameObject27.transform.position.x - 4.8f, gameObject27.transform.position.y);
									}
									else if (!mapChunk.blockedW && !this.mapChunkArray[num12 - 1, num13].doorE)
									{
										GameObject gameObject28 = this.CreateSingleWall("WallVerticalSplit", gameObject2, vector2);
										gameObject28.transform.position = new Vector2(gameObject28.transform.position.x - 4.8f, gameObject28.transform.position.y);
										this.mapChunkArray[num12, num13].doorW = true;
									}
									if (num23 != 0)
									{
										if (!mapChunk2.exitW)
										{
											GameObject gameObject29 = this.CreateSingleWall("WallVertical", gameObject2, vector3);
											gameObject29.transform.position = new Vector2(gameObject29.transform.position.x - 4.8f, gameObject29.transform.position.y);
										}
										else if (!mapChunk2.blockedW && !this.mapChunkArray[num17 - 1, num18].doorE)
										{
											GameObject gameObject30 = this.CreateSingleWall("WallVerticalSplit", gameObject2, vector3);
											gameObject30.transform.position = new Vector2(gameObject30.transform.position.x - 4.8f, gameObject30.transform.position.y);
											this.mapChunkArray[num17, num18].doorW = true;
										}
										if (num24 == 4)
										{
											if (!mapChunk3.exitW)
											{
												GameObject gameObject31 = this.CreateSingleWall("WallVertical", gameObject2, vector4);
												gameObject31.transform.position = new Vector2(gameObject31.transform.position.x - 4.8f, gameObject31.transform.position.y);
											}
											else if (!mapChunk3.blockedW && !this.mapChunkArray[num19 - 1, num20].doorE)
											{
												GameObject gameObject32 = this.CreateSingleWall("WallVerticalSplit", gameObject2, vector4);
												gameObject32.transform.position = new Vector2(gameObject32.transform.position.x - 4.8f, gameObject32.transform.position.y);
												this.mapChunkArray[num19, num20].doorW = true;
											}
											if (!mapChunk4.exitW)
											{
												GameObject gameObject33 = this.CreateSingleWall("WallVertical", gameObject2, vector5);
												gameObject33.transform.position = new Vector2(gameObject33.transform.position.x - 4.8f, gameObject33.transform.position.y);
											}
											else if (!mapChunk4.blockedW && !this.mapChunkArray[num21 - 1, num22].doorE)
											{
												GameObject gameObject34 = this.CreateSingleWall("WallVerticalSplit", gameObject2, vector5);
												gameObject34.transform.position = new Vector2(gameObject34.transform.position.x - 4.8f, gameObject34.transform.position.y);
												this.mapChunkArray[num21, num22].doorW = true;
											}
										}
									}
								}
							}
							component2.chunkLeash1Tr = component2.chunkLeash1.transform.position;
							if (component2.chunkLeash2 != null)
							{
								component2.chunkLeash2Tr = component2.chunkLeash2.transform.position;
							}
							if (component2.chunkLeash3 != null)
							{
								component2.chunkLeash3Tr = component2.chunkLeash3.transform.position;
							}
							if (component2.chunkLeash4 != null)
							{
								component2.chunkLeash4Tr = component2.chunkLeash4.transform.position;
							}
							component2.chunkEdgeN = component2.chunkPos.y;
							component2.chunkEdgeS = component2.chunkPos.y;
							component2.chunkEdgeE = component2.chunkPos.x;
							component2.chunkEdgeW = component2.chunkPos.x;
							if (component2.shape < 5)
							{
								component2.chunkEdgeN += 5.12f;
								component2.chunkEdgeS -= 5.12f;
								component2.chunkEdgeE += 5.12f;
								component2.chunkEdgeW -= 5.12f;
							}
							else if (component2.shape == 5 && component2.chunkRotate == 0)
							{
								component2.chunkEdgeN += 10.24f;
								component2.chunkEdgeS -= 10.24f;
								component2.chunkEdgeE += 5.12f;
								component2.chunkEdgeW -= 5.12f;
							}
							else if (component2.shape == 5 && component2.chunkRotate == 1)
							{
								component2.chunkEdgeN += 10.24f;
								component2.chunkEdgeS -= 10.24f;
								component2.chunkEdgeE += 5.12f;
								component2.chunkEdgeW -= 5.12f;
							}
							else if (component2.shape == 6)
							{
								component2.chunkEdgeN += 10.24f;
								component2.chunkEdgeS -= 10.24f;
								component2.chunkEdgeE += 10.24f;
								component2.chunkEdgeW -= 10.24f;
							}
							if (num9 < totalQuests && component2.description != "Generic" && component2.description != "Graveyard" && component2.description != "Bathroom")
							{
								int num29 = 0;
								if (this.gc.debugMode && this.gc.sessionDataBig.curLevelEndless <= 3 && this.gc.levelTheme > 0)
								{
									num29 = this.gc.levelTheme * 3;
								}
								int num30;
								if (this.gc.serverPlayer)
								{
									num30 = this.gc.sessionDataBig.curLevelEndless + num29 + this.FindExtraPlayers();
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
								string text3 = this.gc.rnd.RandomSelect(string.Concat(new object[]
								{
									"ScenarioDifficultyLevel",
									num30,
									"Quest_",
									num9 + 1
								}), "Scenarios");
								if (text3 == "ScenarioDifficulty1")
								{
									component2.difficultyLevel = 1;
								}
								else if (text3 == "ScenarioDifficulty2")
								{
									component2.difficultyLevel = 2;
								}
								else if (text3 == "ScenarioDifficulty3")
								{
									component2.difficultyLevel = 3;
								}
								else if (text3 == "ScenarioDifficulty4")
								{
									component2.difficultyLevel = 3;
								}
								else if (text3 == "ScenarioDifficulty5")
								{
									component2.difficultyLevel = 3;
								}
								bool flag5 = false;
								IEnumerator enumerator2 = gameObject2.transform.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										object obj2 = enumerator2.Current;
										Transform transform2 = (Transform)obj2;
										if (transform2.name == text3 && transform2.childCount > 0)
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
									if (component2.shape == 6 && this.gc.percentChance(80) && !component2.quested)
									{
										component2.giveQuest = num9 + 1;
										num9++;
									}
									else if (component2.shape == 5 && this.gc.percentChance(80) && !component2.quested)
									{
										component2.giveQuest = num9 + 1;
										num9++;
									}
									else if (component2.shape < 5 && !component2.quested)
									{
										component2.giveQuest = num9 + 1;
										num9++;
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
			for (int num31 = 0; num31 < this.levelSizeAxis; num31++)
			{
				for (int num32 = 0; num32 < this.levelSizeAxis; num32++)
				{
					if (this.mapChunkArray[num31, num32].chunkID == 0)
					{
						GameObject gameObject35 = global::UnityEngine.Object.Instantiate<GameObject>(holeChunk, base.transform.position, base.transform.rotation);
						gameObject35.transform.position = new Vector2(gameObject35.transform.position.x + this.chunkSize * (float)num31 - this.halfTileSize + this.halfChunkSize, gameObject35.transform.position.y - this.chunkSize * (float)num32 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize);
						gameObject35.name = "HoleChunk";
						gameObject35.transform.parent = this.gc.chunksNest.transform;
						gameObject35.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
						gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkN = false;
						gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkS = false;
						gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkE = false;
						gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkW = false;
						try
						{
							if (this.mapChunkArray[num31 + 1, num32].chunkID != 0)
							{
								gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 - 1, num32].chunkID != 0)
							{
								gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkW = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31, num32 + 1].chunkID != 0)
							{
								gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkS = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31, num32 - 1].chunkID != 0)
							{
								gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkN = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 + 1, num32 - 1].chunkID != 0)
							{
								gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkNE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 - 1, num32 - 1].chunkID != 0)
							{
								gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkNW = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 + 1, num32 + 1].chunkID != 0)
							{
								gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkSE = true;
							}
						}
						catch
						{
						}
						try
						{
							if (this.mapChunkArray[num31 - 1, num32 + 1].chunkID != 0)
							{
								gameObject35.transform.Find("Border").GetComponent<SpawnerWall>().chunkSW = true;
							}
						}
						catch
						{
						}
						gameObject35.name = string.Concat(new object[] { num31, ", ", num32, " - " });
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

	public bool CanUseChunk(GameObject myChunkGo, bool checkSessionData, int randChunkNum, int chunkShape, Vector3 myNewPos)
	{
		Chunk component = myChunkGo.GetComponent<Chunk>();
		int num = 0;
		if (checkSessionData && this.gc.sessionData.usedChunks.Contains(randChunkNum))
		{
			return false;
		}
		foreach (GameObject gameObject in this.usedChunksThisLevel)
		{
			Chunk component2 = gameObject.GetComponent<Chunk>();
			if (component.description == component2.description)
			{
				num++;
			}
			if (component.description != "Generic" && component.description != "Lake" && component == component2)
			{
				return false;
			}
		}
		if (this.gc.levelTheme == 0)
		{
			if (component.description != "Generic")
			{
				if (this.gc.sessionDataBig.curLevelEndless == 1 && component.description == "PoliceStation")
				{
					return false;
				}
				if (component.description == "Island" || component.description == "Lake" || component.description == "Cabin" || component.description == "HedgeMaze" || component.description == "MilitaryOutpost" || component.description == "Cave" || component.description == "Greenhouse" || component.description == "Farm" || component.description == "Arena" || component.description == "CityPark" || component.description == "DanceClub" || component.description == "CityPark" || component.description == "Hotel" || component.description == "IceRink" || component.description == "Mall" || component.description == "MovieTheater" || component.description == "TVStation" || component.description == "CityPark" || component.description == "Church")
				{
					return false;
				}
				if (num >= 3 && (component.description == "Apartments" || component.description == "DrugDen" || component.description == "House" || component.description == "OfficeBuilding" || component.description == "Shack"))
				{
					return false;
				}
				if (num >= 2 && (component.description == "Armory" || component.description == "Bar" || component.description == "Casino" || component.description == "Lab"))
				{
					return false;
				}
				if (num >= 1 && (component.description == "Bank" || component.description == "Bathroom" || component.description == "Graveyard" || component.description == "Hideout" || component.description == "Hospital" || component.description == "PoliceStation" || component.description == "Prison" || component.description == "Shop" || component.description == "SlaveShop"))
				{
					return false;
				}
			}
		}
		else if (this.gc.levelTheme == 1)
		{
			if (component.description != "Generic")
			{
				if (component.description == "Island" || component.description == "Lake" || component.description == "Cabin" || component.description == "HedgeMaze" || component.description == "MilitaryOutpost" || component.description == "Cave" || component.description == "Greenhouse" || component.description == "Farm" || component.description == "Arena" || component.description == "CityPark" || component.description == "DanceClub" || component.description == "CityPark" || component.description == "Hotel" || component.description == "IceRink" || component.description == "Mall" || component.description == "MovieTheater" || component.description == "TVStation" || component.description == "CityPark" || component.description == "Church")
				{
					return false;
				}
				if (num >= 3 && (component.description == "Apartments" || component.description == "DrugDen" || component.description == "House" || component.description == "OfficeBuilding" || component.description == "Shack"))
				{
					return false;
				}
				if (num >= 2 && (component.description == "Armory" || component.description == "Bar" || component.description == "Casino" || component.description == "Hideout" || component.description == "Factory" || component.description == "Lab"))
				{
					return false;
				}
				if (num >= 1 && (component.description == "Bank" || component.description == "Bathroom" || component.description == "Graveyard" || component.description == "Hospital" || component.description == "PoliceStation" || component.description == "Prison" || component.description == "Shop" || component.description == "SlaveShop"))
				{
					return false;
				}
			}
		}
		else if (this.gc.levelTheme == 2)
		{
			if (component.description == "Arena" || component.description == "CityPark" || component.description == "DanceClub" || component.description == "CityPark" || component.description == "Hotel" || component.description == "IceRink" || component.description == "Mall" || component.description == "MovieTheater" || component.description == "TVStation" || component.description == "CityPark" || component.description == "Church")
			{
				return false;
			}
			if (num >= 3 && (component.description == "Cave" || component.description == "Cabin" || component.description == "Farm" || component.description == "Greenhouse"))
			{
				return false;
			}
			if (num >= 2 && component.description == "MilitaryOutpost")
			{
				return false;
			}
			if (num >= 1 && (component.description == "HedgeMaze" || component.description == "Hideout" || component.description == "Graveyard"))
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
				if (flag && component.description != "Generic" && component.description != "Lake")
				{
					return false;
				}
			}
			if (chunkShape == 5 || chunkShape == 6)
			{
				if (chunkShape == 6)
				{
					string text = this.gc.rnd.RandomSelect("Level3ChunkHuge", "RandomScenarios");
					if (component.description == "Hideout" && text == "NotHideout")
					{
						return false;
					}
					if (component.description != "Hideout" && text == "Hideout")
					{
						return false;
					}
				}
				return component.description == "Hideout" || component.description == "Graveyard" || component.description == "MilitaryOutpost" || component.description == "Cabin" || component.description == "Greenhouse" || component.description == "Cave" || component.description == "Farm" || component.description == "HedgeMaze";
			}
			if (chunkShape == 1 || chunkShape == 2 || chunkShape == 3)
			{
				return true;
			}
			if (!(component.description == "Generic") && !(component.description == "Lake") && !(component.description == "Hideout") && !(component.description == "MilitaryOutpost") && !(component.description == "Cabin") && !(component.description == "Greenhouse") && !(component.description == "Cave") && !(component.description == "Farm") && !(component.description == "HedgeMaze") && !(component.description == "Shop") && !(component.description == "Bathroom") && !(component.description == "Graveyard"))
			{
				return false;
			}
			if (component.description == "Lake")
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
		else if (this.gc.levelTheme == 3 && component.description != "Generic")
		{
			if (component.description == "Island" || component.description == "Lake" || component.description == "Cabin" || component.description == "HedgeMaze" || component.description == "MilitaryOutpost" || component.description == "Cave" || component.description == "Greenhouse" || component.description == "Farm" || component.description == "Shack" || component.description == "Lab" || component.description == "Prison" || component.description == "Armory" || component.description == "Apartments" || component.description == "OfficeBuilding" || component.description == "DrugDen" || component.description == "House")
			{
				return false;
			}
			if (num >= 3 && component.description == "Temp")
			{
				return false;
			}
			if (num >= 2 && (component.description == "Bar" || component.description == "Casino" || component.description == "Hotel"))
			{
				return false;
			}
			if (num >= 1 && (component.description == "Bank" || component.description == "Bathroom" || component.description == "Graveyard" || component.description == "Hideout" || component.description == "Hospital" || component.description == "PoliceStation" || component.description == "Shop" || component.description == "SlaveShop" || component.description == "Arena" || component.description == "DanceClub" || component.description == "IceRink" || component.description == "MovieTheater" || component.description == "TVStation" || component.description == "Church"))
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
		if ((this.gc.sessionDataBig.challenges.Contains("Endless") || this.gc.sessionDataBig.challenges.Contains("Sandbox")) && ((!this.gc.level4Ready && this.gc.sessionDataBig.curLevel == 9) || (this.gc.level4Ready && this.gc.sessionDataBig.curLevel == 12)))
		{
			this.gc.sessionDataBig.curLevel = 1;
			this.gc.sessionDataBig.curLevelEndless++;
		}
		else
		{
			this.gc.sessionDataBig.curLevel++;
			this.gc.sessionDataBig.curLevelEndless++;
		}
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
					this.gc.playerAgentList[i].health = 0f;
				}
			}
			this.gc.sessionData.ClearNPCData();
			this.SetNextLevelSkinHair();
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				if (this.gc.multiplayerMode)
				{
					this.gc.sessionData.Store(this.gc.playerAgentList[j].playerColor, null);
				}
				else
				{
					this.gc.sessionData.Store(this.gc.playerAgentList[j].isPlayer, null);
				}
			}
			if (this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial")
			{
				this.gc.saveGame.Save();
			}
			this.gc.sessionDataBig.nextLevelType = "Normal";
			if (this.continueGame)
			{
				this.gc.saveGame.Load();
			}
			else
			{
				this.gc.analyticsFunctions.SendData("EndLevel");
				this.gc.playerControl.cantPressButtons = true;
			}
			this.IncreaseLevel();
			this.gc.audioHandler.MusicFade();
			this.gc.alienFX.ReturnToNormal();
			this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsClose();
			this.gc.mainTimeScale = 0f;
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
		this.gc.sessionDataBig.curLevel = myLevel;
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
		this.gc.alienFX.ReturnToNormal();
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
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					this.gc.sessionDataBig.homeBaseCustomCharacter[this.gc.playerAgentList[j].isPlayer] = this.gc.playerAgentList[j].customCharacterData;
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
		this.gc.sessionDataBig.curLevelEndless = 0;
		this.gc.sessionDataBig.elevatorLevel = -1;
		this.gc.sessionData.ClearData();
		this.gc.sessionData.ClearNPCData();
		this.gc.sessionData.gotData = false;
		this.gc.sessionData.usedChunks.Clear();
		this.gc.sessionDataBig.challenges.Clear();
		this.gc.sessionDataBig.startedGame = false;
		this.gc.sessionDataBig.passwordProtection = false;
		this.gc.sessionDataBig.dailyRun = false;
		this.gc.sessionDataBig.nextLevelType = "Normal";
		this.gc.sessionDataBig.coopMode = false;
		this.gc.sessionDataBig.fourPlayerMode = false;
		this.gc.sessionDataBig.threePlayer = false;
	}

	public void QuitToMainMenu(string quitReason)
	{
		Debug.Log("QuitToMainMenu");
		this.restartingGame = true;
		this.QuitToMainMenuClearStuff();
		this.gc.sessionDataBig.quitToMainMenuReason = quitReason;
		if (!this.gc.sessionDataBig.finishedTutorial)
		{
			this.gc.sessionDataBig.finishedTutorial = true;
			this.gc.unlocks.SaveUnlockData();
		}
		base.StartCoroutine(this.QuitToMainMenu2());
		this.gc.menuGUI.transform.Find("BlackScreen").GetComponent<CanvasGroup>().alpha = 1f;
		this.gc.audioHandler.StopAllSounds();
		this.gc.audioHandler.MusicStop();
		this.gc.alienFX.ReturnToNormal();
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
			GameObject gameObject = global::UnityEngine.Object.Instantiate<NetworkManager>(this.gc.networkManagerPrefab).gameObject;
			gameObject.name = "NetworkManager";
			gameObject.GetComponent<NetworkManagerExtra>().RealAwake();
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
