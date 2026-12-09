using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class StreamingWorld : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	public GameObject tilemapsStreamingPrefab;

	public GameObject tilemapsStreamingPrefabLong0;

	public GameObject tilemapsStreamingPrefabLong1;

	public GameObject tilemapsStreamingPrefabLarge;

	public bool setupInitialChunks;

	public bool quickLoadChunks;

	public bool didSpawn;

	public bool spawningStreamingObjectReal;

	public List<int> playerPrevPosX;

	public List<int> playerPrevPosY;

	public int chunkIDTotal;

	public int curLoadingChunkID;

	public List<int> playerMostRecentChunkX;

	public List<int> playerMostRecentChunkY;

	public List<Vector2> loadChunkQueue;

	public List<Vector2> loadChunksAroundPositionQueue;

	public List<Vector2> destroyChunkQueue;

	public List<Vector2> destroyChunkQueueTempPos;

	public Vector2 loadingChunk;

	public Vector2 destroyingChunk;

	public Chunk destroyingChunkReal;

	public Vector2 removeAfterLoad;

	public List<Chunk> chunksLoaded;

	public List<StreamingTilemaps> tilemaps;

	public List<StreamingTilemaps> tilemapsLarge;

	public List<StreamingTilemaps> tilemapsLong0;

	public List<StreamingTilemaps> tilemapsLong1;

	public List<StreamingTilemaps> removedTilemaps;

	public List<StreamingTileArray> tileArrays;

	public List<StreamingTileArray> tileArrayPool;

	public List<Vector2> worldChunkPositions;

	public StreamingTilemaps curStreamingTilemaps;

	public WorldChunk[,] worldChunks;

	public List<SpawnerBasic> spawnersBasic = new List<SpawnerBasic>();

	public bool settingUpTiles;

	public int chunkSizeX;

	public int chunkSizeY;

	public int chunkSizeXextended;

	public int chunkSizeYextended;

	public bool smallTest;

	public List<int> clientLoadedChunkIDs;

	public List<Vector2> clientLoadedChunkPositions;

	public List<StreamingTilemaps> buildList;

	public int tilemapNormalIterator;

	public int tilemapNormalCount;

	public List<GameObject> tilemapNormalList;

	public int tilemapLong0Iterator;

	public int tilemapLong0Count;

	public List<GameObject> tilemapLong0List;

	public int tilemapLong1Iterator;

	public int tilemapLong1Count;

	public List<GameObject> tilemapLong1List;

	public int tilemapLargeIterator;

	public int tilemapLargeCount;

	public List<GameObject> tilemapLargeList;

	public int leashIterator;

	public int leashCount;

	public List<GameObject> leashList;

	public int chunkObjectIterator;

	public int chunkObjectCount;

	public int ownerPropertyCount;

	public int ownerPropertyIterator;

	public int questMarkerCount;

	public int questMarkerIterator;

	public int questMarkerSmallCount;

	public int questMarkerSmallIterator;

	public int questMarkerTextCount;

	public int questMarkerTextIterator;

	public int lightRealCount;

	public int lightRealIterator;

	public int lightReal2Count;

	public int lightReal2Iterator;

	public int shadowCount;

	public int shadowIterator;

	public int shadowMaterialCount;

	public int shadowMaterialIterator;

	public int streamingTileArrayPoolCount;

	public int streamingTileArrayPoolIterator;

	public List<GameObject> chunkObjectList;

	public List<Agent> agentsInChunkList = new List<Agent>();

	public List<ObjectReal> objectsInChunkList = new List<ObjectReal>();

	public List<Vector2> barsList;

	public List<Vector2> barbedWireList;

	public List<Vector2> curBarsList;

	public List<Vector2> curBarbedWireList;

	public List<Vector2>[] specificBarsList;

	public List<Vector2>[] specificBarbedWireList;

	public Vector2 playerCurWorldPos;

	public List<SpawnerBasic> spawnerListWalls;

	public List<SpawnerBasic> spawnerListFloors;

	public List<SpawnerBasic> spawnerListLights;

	public List<SpawnerBasic> spawnerListOther;

	public List<Vector2> spawnerListOtherPositions;

	public List<GameObject> ownerPropertyList;

	public List<GameObject> questMarkerList;

	public List<GameObject> questMarkerSmallList;

	public List<GameObject> questMarkerTextList;

	public List<GameObject> lightRealList;

	public List<GameObject> lightReal2List;

	public List<tk2dSprite> shadowList;

	public List<Material> shadowMaterialList;

	public int curWallType;

	public int streamingChunkObjectID;

	public int streamingChunkObjectIDScattered;

	public int streamingNoChunkObjectID;

	public bool usePools;

	public bool useWorldGen;

	public bool settingUpPools;

	public bool spawningScatteredObjects;

	public bool expandChunkArea;

	public bool settingUpChunksAroundPosition;

	public WorldChunk curWorldChunk;

	private List<string> worldKeyList = new List<string>();

	public bool completedFirstChunkChanges;

	public int consecutiveNChanges;

	public int consecutiveSChanges;

	public int consecutiveEChanges;

	public int consecutiveWChanges;

	private int tempRemoveX;

	private int tempRemoveY;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = GameResources.gameResources;
		this.useWorldGen = true;
		this.expandChunkArea = false;
		this.RevertAllVars();
		if (this.gc.streamingWorld && this.useWorldGen)
		{
			this.gc.loadLevel.randomSeedNum = this.gc.seedString.GetHashCode();
			if (this.gc.seedString == "abc")
			{
				this.gc.loadLevel.randomSeedNum = 96354;
			}
			this.gc.loadLevel.randomSeedLetter = this.gc.seedString;
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum);
			this.gc.streamingGen.CreateInitialMap("Main");
			this.gc.streamingGen.FillMapChunks("Main");
		}
		if (this.gc.streamingWorld)
		{
			this.usePools = true;
			if (this.usePools)
			{
				this.SetupPool();
			}
			if (!this.useWorldGen)
			{
				this.smallTest = true;
			}
		}
	}

	public void RevertAllVars()
	{
		this.didSpawn = false;
		this.spawningStreamingObjectReal = false;
		this.chunkIDTotal = 1;
		this.curLoadingChunkID = -999999;
		this.loadChunkQueue = new List<Vector2>();
		this.loadChunksAroundPositionQueue = new List<Vector2>();
		this.destroyChunkQueue = new List<Vector2>();
		this.destroyChunkQueueTempPos = new List<Vector2>();
		this.loadingChunk = new Vector2(-99999f, -99999f);
		this.destroyingChunk = new Vector2(-99999f, -99999f);
		this.destroyingChunkReal = null;
		this.removeAfterLoad = new Vector2(-99999f, -99999f);
		this.playerPrevPosX = new List<int>();
		this.playerPrevPosY = new List<int>();
		this.playerMostRecentChunkX = new List<int>();
		this.playerMostRecentChunkY = new List<int>();
		for (int i = 0; i < 4; i++)
		{
			this.playerPrevPosX.Add(4);
			this.playerPrevPosY.Add(4);
			this.playerMostRecentChunkX.Add(-99999);
			this.playerMostRecentChunkY.Add(-99999);
		}
		this.chunksLoaded = new List<Chunk>();
		this.tilemaps = new List<StreamingTilemaps>();
		this.tilemapsLarge = new List<StreamingTilemaps>();
		this.tilemapsLong0 = new List<StreamingTilemaps>();
		this.tilemapsLong1 = new List<StreamingTilemaps>();
		this.removedTilemaps = new List<StreamingTilemaps>();
		this.tileArrays = new List<StreamingTileArray>();
		this.tileArrayPool = new List<StreamingTileArray>();
		this.worldChunkPositions = new List<Vector2>();
		this.curWorldChunk = null;
		this.chunkSizeX = 0;
		this.chunkSizeY = 0;
		this.chunkSizeXextended = 0;
		this.chunkSizeYextended = 0;
		this.clientLoadedChunkIDs = new List<int>();
		this.clientLoadedChunkPositions = new List<Vector2>();
		this.tilemapNormalList = new List<GameObject>();
		this.tilemapLong0List = new List<GameObject>();
		this.tilemapLong1List = new List<GameObject>();
		this.tilemapLargeList = new List<GameObject>();
		this.leashList = new List<GameObject>();
		this.chunkObjectList = new List<GameObject>();
		this.spawnerListWalls = new List<SpawnerBasic>();
		this.spawnerListFloors = new List<SpawnerBasic>();
		this.spawnerListLights = new List<SpawnerBasic>();
		this.spawnerListOther = new List<SpawnerBasic>();
		this.spawnerListOtherPositions = new List<Vector2>();
		this.ownerPropertyList = new List<GameObject>();
		this.questMarkerList = new List<GameObject>();
		this.questMarkerSmallList = new List<GameObject>();
		this.questMarkerTextList = new List<GameObject>();
		this.lightRealList = new List<GameObject>();
		this.lightReal2List = new List<GameObject>();
		this.shadowList = new List<tk2dSprite>();
		this.shadowMaterialList = new List<Material>();
		this.barsList = new List<Vector2>();
		this.barbedWireList = new List<Vector2>();
		this.curBarsList = new List<Vector2>();
		this.curBarbedWireList = new List<Vector2>();
		this.specificBarsList = new List<Vector2>[4];
		this.specificBarbedWireList = new List<Vector2>[4];
		for (int j = 0; j < 4; j++)
		{
			this.specificBarsList[j] = new List<Vector2>();
			this.specificBarbedWireList[j] = new List<Vector2>();
		}
		this.playerCurWorldPos = Vector2.zero;
		this.worldKeyList = new List<string>();
		this.completedFirstChunkChanges = false;
		this.settingUpPools = false;
		this.spawningScatteredObjects = false;
		this.settingUpChunksAroundPosition = false;
		this.streamingNoChunkObjectID = 100000000;
		this.worldChunks = new WorldChunk[160, 160];
		int num = 0;
		if (this.useWorldGen)
		{
			for (int k = 0; k < 160; k++)
			{
				for (int l = 0; l < 160; l++)
				{
					this.worldChunks[k, l] = new WorldChunk();
					this.worldChunks[k, l].chunkName = "BorderWall";
					num++;
				}
			}
			return;
		}
		for (int m = 0; m < 32; m++)
		{
			for (int n = 0; n < 32; n++)
			{
				this.worldChunks[m, n] = new WorldChunk();
				this.worldChunks[m, n].chunkName = "Bank_010";
				this.worldChunks[m, n].chunkDirX = 0;
				this.worldChunks[m, n].chunkDirY = 0;
				this.worldChunks[m, n].chunkRotate = 0;
				num++;
			}
		}
		int num2 = 1;
		if (num2 == 1)
		{
			int num3 = 12;
			int num4 = 7;
			this.worldChunks[num3, num4].chunkName = "Casino_Long_009";
			this.worldChunks[num3, num4].chunkShape = 5;
			this.worldChunks[num3, num4].chunkDirX = 0;
			this.worldChunks[num3, num4].chunkDirY = 0;
			this.worldChunks[num3, num4].chunkRotate = 0;
			this.worldChunks[num3, num4].chunkCorner = 0;
			this.worldChunks[num3, num4 + 1].chunkName = this.worldChunks[num3, num4].chunkName;
			this.worldChunks[num3, num4 + 1].chunkShape = 5;
			this.worldChunks[num3, num4 + 1].chunkDirX = 0;
			this.worldChunks[num3, num4 + 1].chunkDirY = 0;
			this.worldChunks[num3, num4 + 1].chunkRotate = 0;
			this.worldChunks[num3, num4 + 1].chunkCorner = 1;
			return;
		}
		if (num2 == 2)
		{
			int num5 = 12;
			int num6 = 8;
			this.worldChunks[num5, num6].chunkName = "Bar_Long_006";
			this.worldChunks[num5, num6].chunkShape = 5;
			this.worldChunks[num5, num6].chunkDirX = 0;
			this.worldChunks[num5, num6].chunkDirY = 0;
			this.worldChunks[num5, num6].chunkRotate = 1;
			this.worldChunks[num5, num6].chunkCorner = 0;
			this.worldChunks[num5 + 1, num6].chunkName = this.worldChunks[num5, num6].chunkName;
			this.worldChunks[num5 + 1, num6].chunkShape = 5;
			this.worldChunks[num5 + 1, num6].chunkDirX = 0;
			this.worldChunks[num5 + 1, num6].chunkDirY = 0;
			this.worldChunks[num5 + 1, num6].chunkRotate = 1;
			this.worldChunks[num5 + 1, num6].chunkCorner = 1;
			return;
		}
		if (num2 == 3)
		{
			int num7 = 12;
			int num8 = 7;
			this.worldChunks[num7, num8].chunkName = "Apartments_Huge_005";
			this.worldChunks[num7, num8].chunkShape = 6;
			this.worldChunks[num7, num8].chunkDirX = 0;
			this.worldChunks[num7, num8].chunkDirY = 0;
			this.worldChunks[num7, num8].chunkCorner = 0;
			this.worldChunks[num7, num8].chunkRotate = 0;
			this.worldChunks[num7 + 1, num8].chunkName = this.worldChunks[num7, num8].chunkName;
			this.worldChunks[num7 + 1, num8].chunkShape = 6;
			this.worldChunks[num7 + 1, num8].chunkDirX = 0;
			this.worldChunks[num7 + 1, num8].chunkDirY = 0;
			this.worldChunks[num7 + 1, num8].chunkCorner = 1;
			this.worldChunks[num7 + 1, num8].chunkRotate = 0;
			this.worldChunks[num7, num8 + 1].chunkName = this.worldChunks[num7, num8].chunkName;
			this.worldChunks[num7, num8 + 1].chunkShape = 6;
			this.worldChunks[num7, num8 + 1].chunkDirX = 0;
			this.worldChunks[num7, num8 + 1].chunkDirY = 0;
			this.worldChunks[num7, num8 + 1].chunkCorner = 2;
			this.worldChunks[num7, num8 + 1].chunkRotate = 0;
			this.worldChunks[num7 + 1, num8 + 1].chunkName = this.worldChunks[num7, num8].chunkName;
			this.worldChunks[num7 + 1, num8 + 1].chunkShape = 6;
			this.worldChunks[num7 + 1, num8 + 1].chunkDirX = 0;
			this.worldChunks[num7 + 1, num8 + 1].chunkDirY = 0;
			this.worldChunks[num7 + 1, num8 + 1].chunkCorner = 3;
			this.worldChunks[num7 + 1, num8 + 1].chunkRotate = 0;
		}
	}

	public void SetupPool()
	{
		this.settingUpPools = true;
		for (int i = 0; i < 15; i++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLong0).gameObject;
			this.tilemapLong0List.Add(gameObject);
			this.tilemapLong0Count++;
			gameObject.SetActive(false);
		}
		for (int j = 0; j < 15; j++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLong1).gameObject;
			this.tilemapLong1List.Add(gameObject2);
			this.tilemapLong1Count++;
			gameObject2.SetActive(false);
		}
		for (int k = 0; k < 15; k++)
		{
			GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLarge).gameObject;
			this.tilemapLargeList.Add(gameObject3);
			this.tilemapLargeCount++;
			gameObject3.SetActive(false);
		}
		for (int l = 0; l < 40; l++)
		{
			GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefab).gameObject;
			this.tilemapNormalList.Add(gameObject4);
			this.tilemapNormalCount++;
			gameObject4.SetActive(false);
		}
		for (int m = 0; m < 25; m++)
		{
			GameObject gameObject5 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab);
			this.leashList.Add(gameObject5);
			this.leashCount++;
			gameObject5.SetActive(false);
		}
		for (int n = 0; n < 40; n++)
		{
			GameObject gameObject6 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.readChunks.chunkPrefab, base.transform.position, base.transform.rotation);
			this.chunkObjectList.Add(gameObject6);
			this.chunkObjectCount++;
			gameObject6.transform.SetParent(this.gc.chunksNest.transform);
			gameObject6.SetActive(false);
		}
		for (int num = 0; num < 100; num++)
		{
		}
		for (int num2 = 0; num2 < 50; num2++)
		{
			GameObject gameObject7 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.quests.questMarkerPrefab, base.transform.position, Quaternion.Euler(0f, 0f, 0f), this.gc.questMarkerNest.transform);
			this.questMarkerList.Add(gameObject7);
			this.questMarkerCount++;
			gameObject7.SetActive(false);
		}
		for (int num3 = 0; num3 < 50; num3++)
		{
			GameObject gameObject8 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.quests.questMarkerSmallPrefab, base.transform.position, Quaternion.Euler(0f, 0f, 0f), this.gc.minimap.transform);
			this.questMarkerSmallList.Add(gameObject8);
			this.questMarkerSmallCount++;
			gameObject8.SetActive(false);
		}
		for (int num4 = 0; num4 < 50; num4++)
		{
			GameObject gameObject9 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.quests.questMarkerSmallPrefab, base.transform.position, Quaternion.Euler(0f, 0f, 0f), this.gc.minimapBig.transform);
			this.questMarkerSmallList.Add(gameObject9);
			this.questMarkerSmallCount++;
			gameObject9.SetActive(false);
		}
		for (int num5 = 0; num5 < 40; num5++)
		{
			GameObject gameObject10 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightRealPrefab, base.transform.position, Quaternion.Euler(0f, 0f, 0f));
			this.lightRealList.Add(gameObject10);
			this.lightRealCount++;
			gameObject10.transform.SetParent(this.gc.lightsNest.transform);
			gameObject10.SetActive(false);
		}
		for (int num6 = 0; num6 < 40; num6++)
		{
			GameObject gameObject11 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2Prefab, base.transform.position, Quaternion.Euler(0f, 0f, 0f));
			this.lightReal2List.Add(gameObject11);
			this.lightReal2Count++;
			gameObject11.transform.SetParent(this.gc.lightsNest.transform);
			gameObject11.SetActive(false);
		}
		for (int num7 = 0; num7 < 100; num7++)
		{
			tk2dSprite tk2dSprite = global::UnityEngine.Object.Instantiate<tk2dSprite>(this.gc.spawnerMain.objectShadowPrefab, base.transform.position, Quaternion.Euler(0f, 0f, 0f), this.gc.lightsNest.transform);
			this.shadowList.Add(tk2dSprite);
			this.shadowCount++;
			tk2dSprite.transform.SetParent(this.gc.objectRealsNest.transform);
			tk2dSprite.gameObject.SetActive(false);
		}
		for (int num8 = 0; num8 < 50; num8++)
		{
			StreamingTileArray streamingTileArray = new StreamingTileArray();
			streamingTileArray.tileArray = new TileData[16, 16];
			for (int num9 = 0; num9 < 16; num9++)
			{
				for (int num10 = 0; num10 < 16; num10++)
				{
					streamingTileArray.tileArray[num9, num10] = new TileData();
				}
			}
			this.tileArrayPool.Add(streamingTileArray);
			this.streamingTileArrayPoolCount++;
		}
		base.StartCoroutine(this.SetupPool2());
	}

	private IEnumerator SetupPool2()
	{
		while (this.gc.worldSpaceGUI.questMarkerTextNest == null)
		{
			yield return null;
		}
		for (int k = 0; k < 50; k++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.quests.questMarkerTextPrefab, base.transform.position, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
			this.questMarkerTextList.Add(gameObject);
			this.questMarkerTextCount++;
			gameObject.SetActive(false);
		}
		this.gc.spawnerMain.normalObjectShaderMaterial = this.gc.playerAgent.agentHitboxScript.head.GetComponent<Renderer>().material;
		for (int l = 0; l < 100; l++)
		{
			Material material = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.normalObjectShaderMaterial);
			this.shadowMaterialList.Add(material);
			this.shadowMaterialCount++;
		}
		while (this.gc.poolsScene == null)
		{
			yield return null;
		}
		while (!this.gc.poolsScene.poolLoaded)
		{
			yield return null;
		}
		this.gc.poolsScene.spawnStreamingInitial = true;
		float num = Time.realtimeSinceStartup;
		float maxChunkTime = 0.02f;
		TileData myTileData = new TileData();
		int num2;
		for (int i = 0; i < 10; i = num2 + 1)
		{
			for (int j = 0; j < 9; j = num2 + 1)
			{
				int numWalls = 15;
				this.gc.poolsScene.SpawnWall(false, wallMaterialType.None, new Vector2((float)i, (float)j), myTileData, i, j, false);
				if (this.curWallType == 3)
				{
					numWalls = 1500;
				}
				else if (this.curWallType == 52)
				{
					numWalls = 1000;
				}
				else if (this.curWallType == 16 || this.curWallType == 15)
				{
					numWalls = 400;
				}
				else if (this.curWallType == 73)
				{
					numWalls = 700;
				}
				else if (this.curWallType == 22)
				{
					numWalls = 150;
				}
				else if (this.curWallType == 31)
				{
					numWalls = 150;
				}
				else if (this.curWallType == 34)
				{
					numWalls = 100;
				}
				for (int z = 0; z < numWalls; z = num2 + 1)
				{
					this.gc.poolsScene.SpawnWall(false, wallMaterialType.None, Vector2.zero, myTileData, i, j, false);
					if (Time.realtimeSinceStartup - num > maxChunkTime)
					{
						yield return null;
						num = Time.realtimeSinceStartup;
					}
					num2 = z;
				}
				num2 = j;
			}
			num2 = i;
		}
		this.gc.poolsScene.spawnStreamingInitial = false;
		this.settingUpPools = false;
		yield break;
	}

	public void SetChunkSizes(int chunkShape, int chunkRotate)
	{
		this.chunkSizeX = 16;
		this.chunkSizeY = 16;
		this.chunkSizeXextended = 18;
		this.chunkSizeYextended = 18;
	}

	public void SetChunkSizesStandard()
	{
		this.chunkSizeX = 16;
		this.chunkSizeY = 16;
		this.chunkSizeXextended = 18;
		this.chunkSizeYextended = 18;
	}

	public int GetWorldChunkPos(int myPos)
	{
		return 4 + myPos;
	}

	public Vector2 GetWorldActualPos(Vector2 myPos)
	{
		return myPos;
	}

	public float SetWorldActualPos(float myPos)
	{
		return myPos;
	}

	public int GetStreamingChunkObjectIDScattered()
	{
		this.streamingChunkObjectIDScattered--;
		return this.streamingChunkObjectIDScattered;
	}

	public bool StreamingLoaded(int chunkID, Chunk chunkReal)
	{
		if (!this.gc.loadCompleteReally)
		{
			return false;
		}
		if (this.gc.serverPlayer)
		{
			return !(chunkReal == null) && chunkReal.streamingLoaded;
		}
		Vector2 vector = Vector2.zero;
		bool flag = false;
		for (int i = 0; i < this.clientLoadedChunkIDs.Count; i++)
		{
			if (this.clientLoadedChunkIDs[i] == chunkID)
			{
				flag = true;
				vector = this.clientLoadedChunkPositions[i];
				break;
			}
		}
		if (flag)
		{
			for (int j = 0; j < this.chunksLoaded.Count; j++)
			{
				if (this.chunksLoaded[j].worldChunkPos == vector && this.chunksLoaded[j].streamingLoaded)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SetupChunkWorld(int worldChunkPosX, int worldChunkPosY, int chunkID)
	{
		if (this.gc.multiplayerMode)
		{
			string text = worldChunkPosX.ToString() + "," + worldChunkPosY.ToString();
			if (!this.gc.saveLoadStreaming.allWorldDataUnmodified.ContainsKey(text))
			{
				if (this.gc.serverPlayer)
				{
					WorldDataUnmodified worldDataUnmodified = new WorldDataUnmodified();
					worldDataUnmodified.chunkID = chunkID;
					this.gc.saveLoadStreaming.allWorldDataUnmodified[text] = worldDataUnmodified;
				}
				else
				{
					this.gc.playerAgent.objectMult.StreamingLoadChunkWorldData(worldChunkPosX, worldChunkPosY, -99);
					this.worldKeyList.Add(text);
				}
			}
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.StreamingLoadChunkWorldData(worldChunkPosX, worldChunkPosY, chunkID);
			}
		}
	}

	public int GetChunkID(int worldChunkPosX, int worldChunkPosY)
	{
		int num = -1;
		bool flag = false;
		string text = "";
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			text = worldChunkPosX.ToString() + "," + worldChunkPosY.ToString();
			if (this.gc.saveLoadStreaming.allWorldDataUnmodified.ContainsKey(text))
			{
				return this.gc.saveLoadStreaming.allWorldDataUnmodified[text].chunkID;
			}
			flag = true;
		}
		while (num == -1)
		{
			this.chunkIDTotal++;
			if (this.chunkIDTotal > 255)
			{
				this.chunkIDTotal = 1;
			}
			bool flag2 = true;
			for (int i = 0; i < this.chunksLoaded.Count; i++)
			{
				if (this.chunksLoaded[i].chunkID == this.chunkIDTotal)
				{
					flag2 = false;
					break;
				}
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				if ((this.gc.agentList[j].startingChunk == this.chunkIDTotal || this.gc.agentList[j].startingChunkWander == this.chunkIDTotal) && this.gc.agentList[j].go.activeSelf)
				{
					flag2 = false;
					break;
				}
			}
			for (int k = 0; k < this.tileArrays.Count; k++)
			{
				if (this.tileArrays[k].chunkID == this.chunkIDTotal)
				{
					flag2 = false;
					break;
				}
			}
			for (int l = 0; l < this.tilemaps.Count; l++)
			{
				if (this.tilemaps[l].chunkID == this.chunkIDTotal)
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				num = this.chunkIDTotal;
			}
		}
		if (flag)
		{
			WorldDataUnmodified worldDataUnmodified = new WorldDataUnmodified();
			worldDataUnmodified.chunkID = num;
			this.gc.saveLoadStreaming.allWorldDataUnmodified[text] = worldDataUnmodified;
		}
		return num;
	}

	public float AdjustZ(Vector2 myPos)
	{
		return -2f + myPos.y * 100f / 100000f;
	}

	public void ChangeCameraZPos(Agent myAgent)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.cameraScript.cameraZPos = -10f + myAgent.tr.position.y * 100f / 100000f;
			return;
		}
		if (myAgent.localPlayer)
		{
			myAgent.agentCamera.cameraZPos = -10f + myAgent.tr.position.y * 100f / 100000f;
		}
	}

	public void SetupWallAsObject(string objectType, int i, int j, Chunk chunk, Vector2 spawnPosition, StreamingTileArray myStreamingTileArray)
	{
		bool flag = true;
		Vector2 zero = Vector2.zero;
		TileData tileData = this.gc.tileInfo.GetTileData32(spawnPosition);
		zero = new Vector2((float)tileData.posX, (float)tileData.posY);
		TileData tileData2 = this.gc.tileInfo.GetTileData(spawnPosition);
		Vector2 vector = new Vector2((float)tileData2.posX, (float)tileData2.posY);
		Vector2 vector2 = this.gc.objectVars.SetInitialPos(spawnPosition, vector, objectType, "", 0, 0, 0);
		string objectPrefabName = this.gc.poolsScene.GetObjectPrefabName(objectType, spawnPosition, "", 0, null, -99);
		GameObject gameObject = this.gr.objectPrefabDic[objectPrefabName];
		spawnPosition = new Vector2(spawnPosition.x + vector2.x, spawnPosition.y + vector2.y);
		Vector3 vector3 = new Vector3(spawnPosition.x, spawnPosition.y, this.AdjustZ(spawnPosition));
		WorldDataObject chunkWorldDataObject = this.gc.saveLoadStreaming.GetChunkWorldDataObject((int)myStreamingTileArray.worldChunkPos.x, (int)myStreamingTileArray.worldChunkPos.y);
		if (chunkWorldDataObject != null)
		{
			int objectElementInWorldDataObject = this.gc.saveLoadStreaming.GetObjectElementInWorldDataObject(chunkWorldDataObject, (float)tileData.posX, (float)tileData.posY);
			if (objectElementInWorldDataObject != -99 && chunkWorldDataObject.destroyedList[objectElementInWorldDataObject])
			{
				flag = false;
			}
		}
		if (flag)
		{
			GameObject gameObject2 = this.gc.poolsScene.SpawnObjectReal(objectPrefabName, gameObject, vector3);
			gameObject2.transform.SetParent(this.gc.wallsNest.transform);
			gameObject2.name = string.Concat(new string[]
			{
				"(",
				i.ToString(),
				".",
				j.ToString(),
				") ",
				gameObject.name
			});
			ObjectReal component = gameObject2.GetComponent<ObjectReal>();
			component.objectName = objectType;
			component.owner = this.gc.tileInfo.GetTileData(component.tr.position).barsOwner;
			component.startingChunkReal = chunk;
			component.startingChunkRealDescription = chunk.description;
			component.startingChunk = chunk.chunkID;
			component.originalSpawnerPos = zero;
			component.originalPosReal = component.tr.position;
			component.graphUpdateScene.Apply();
			component.prefabName = objectPrefabName;
			this.objectsInChunkList.Add(component);
		}
	}

	public void QuestObjectStreamingSwap(Quest myQuest, PlayfieldObject questTargetObject, PlayfieldObject myObject)
	{
		if (myQuest.questGiver == questTargetObject)
		{
			myQuest.questGiver = myObject.GetComponent<Agent>();
		}
		if (myQuest.questEnder == questTargetObject)
		{
			myQuest.questEnder = myObject.GetComponent<Agent>();
		}
		if (myQuest.questTarget1 == questTargetObject)
		{
			myQuest.questTarget1 = myObject;
		}
		else if (myQuest.questTarget2 == questTargetObject)
		{
			myQuest.questTarget2 = myObject;
		}
		else if (myQuest.questTarget3 == questTargetObject)
		{
			myQuest.questTarget3 = myObject;
		}
		if (questTargetObject.questObjectMarker != null)
		{
			questTargetObject.questObjectMarker.myObject = myObject;
			myObject.questObjectMarker = questTargetObject.questObjectMarker;
			myObject.questObjectMarker.tr.SetParent(myObject.tr);
			if (questTargetObject.questObjectMarker.questMarkerText != null)
			{
				questTargetObject.questObjectMarker.questMarkerText.playfieldObject = myObject;
			}
		}
		myObject.cameFromFakeStreaming = true;
		if (myObject.isAgent)
		{
			Agent component = myObject.GetComponent<Agent>();
			Agent component2 = questTargetObject.GetComponent<Agent>();
			component.hasQuestGiverQuest = component2.hasQuestGiverQuest;
			component.hasQuestEnderQuest = component2.hasQuestEnderQuest;
			component.questGiverQuest = component2.questGiverQuest;
			component.questEnderQuest = component2.questEnderQuest;
			component.killForQuest = component2.killForQuest;
			component.rescueForQuest = component2.rescueForQuest;
			component.isQuestObject = component2.isQuestObject;
			component.dead = component2.dead;
			component.zombified = component2.zombified;
		}
		else if (myObject.isObjectReal)
		{
			ObjectReal component3 = myObject.GetComponent<ObjectReal>();
			ObjectReal component4 = questTargetObject.GetComponent<ObjectReal>();
			component3.useForQuest = component4.useForQuest;
			component3.destroyForQuest = component4.destroyForQuest;
			component3.questChest = component4.questChest;
			component3.isQuestObject = component4.isQuestObject;
			component3.destroyed = component4.destroyed;
			component3.destroying = component4.destroying;
		}
		else if (myObject.isItem)
		{
			PlayfieldObject component5 = myObject.GetComponent<Item>();
			Item component6 = questTargetObject.GetComponent<Item>();
			component5.isQuestObject = component6.isQuestObject;
		}
		myQuest.createdLists = false;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			base.StartCoroutine(this.QuestObjectStreamingSwap2(questTargetObject, myObject));
		}
	}

	private IEnumerator QuestObjectStreamingSwap2(PlayfieldObject questTargetObject, PlayfieldObject myObject)
	{
		yield return null;
		this.gc.playerAgent.objectMult.CallRpcUpdateQuestObjectStreamingSwap(questTargetObject.objectNetID, myObject.objectNetID);
		yield break;
	}

	private IEnumerator SpawnChunk(int xPos, int yPos)
	{
		float chunkStartTime = Time.realtimeSinceStartup;
		float maxChunkTime = 0.001f;
		if (this.quickLoadChunks)
		{
			maxChunkTime = 0.02f;
		}
		this.loadingChunk = new Vector2((float)xPos, (float)yPos);
		this.spawnersBasic.Clear();
		ChunkData chunkDataBasic = null;
		int worldChunkPosX = this.GetWorldChunkPos(xPos);
		int worldChunkPosY = this.GetWorldChunkPos(yPos);
		int chunkID = this.GetChunkID(worldChunkPosX, worldChunkPosY);
		this.curWorldChunk = this.worldChunks[worldChunkPosX, worldChunkPosY];
		Debug.Log(string.Concat(new string[]
		{
			"WorldChunk: ",
			chunkID.ToString(),
			" - ",
			this.curWorldChunk.chunkName,
			" - ",
			worldChunkPosX.ToString(),
			",",
			worldChunkPosY.ToString(),
			" - ",
			this.curWorldChunk.chunkShape.ToString(),
			" - ",
			this.curWorldChunk.chunkRotate.ToString(),
			" - ",
			this.curWorldChunk.chunkDirX.ToString(),
			" - ",
			this.curWorldChunk.chunkDirY.ToString(),
			" - ",
			this.curWorldChunk.chunkCorner.ToString()
		}));
		this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)worldChunkPosY));
		if (this.curWorldChunk.chunkShape == 5)
		{
			if (this.curWorldChunk.chunkRotate == 0)
			{
				if (this.curWorldChunk.chunkCorner == 0)
				{
					this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
				}
				else if (this.curWorldChunk.chunkCorner == 1)
				{
					this.curWorldChunk = this.worldChunks[worldChunkPosX, worldChunkPosY - 1];
					yPos--;
					this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
					worldChunkPosY--;
				}
			}
			else if (this.curWorldChunk.chunkRotate == 1)
			{
				if (this.curWorldChunk.chunkCorner == 0)
				{
					this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
				}
				else if (this.curWorldChunk.chunkCorner == 1)
				{
					this.curWorldChunk = this.worldChunks[worldChunkPosX - 1, worldChunkPosY];
					xPos--;
					this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
					worldChunkPosX--;
				}
			}
		}
		else if (this.curWorldChunk.chunkShape == 6)
		{
			if (this.curWorldChunk.chunkCorner == 0)
			{
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
				this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)(worldChunkPosY + 1)));
			}
			else if (this.curWorldChunk.chunkCorner == 1)
			{
				this.curWorldChunk = this.worldChunks[worldChunkPosX - 1, worldChunkPosY];
				xPos--;
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)(worldChunkPosY + 1)));
				this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
				worldChunkPosX--;
			}
			else if (this.curWorldChunk.chunkCorner == 2)
			{
				this.curWorldChunk = this.worldChunks[worldChunkPosX, worldChunkPosY - 1];
				yPos--;
				this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
				worldChunkPosY--;
			}
			else if (this.curWorldChunk.chunkCorner == 3)
			{
				this.curWorldChunk = this.worldChunks[worldChunkPosX - 1, worldChunkPosY - 1];
				xPos--;
				yPos--;
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
				worldChunkPosX--;
				worldChunkPosY--;
			}
		}
		int num;
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.worldKeyList.Count; i = num + 1)
			{
				while (!this.gc.saveLoadStreaming.allWorldDataUnmodified.ContainsKey(this.worldKeyList[i]))
				{
					yield return null;
				}
				num = i;
			}
			this.worldKeyList.Clear();
			string text = worldChunkPosX.ToString() + "," + worldChunkPosY.ToString();
			if (this.gc.saveLoadStreaming.allWorldDataUnmodified.ContainsKey(text))
			{
				chunkID = this.gc.saveLoadStreaming.allWorldDataUnmodified[text].chunkID;
			}
		}
		int randomSeedNum = int.Parse(worldChunkPosX.ToString() + worldChunkPosY.ToString());
		string chunkName = this.curWorldChunk.chunkName;
		this.curLoadingChunkID = chunkID;
		for (int l = 0; l < this.gc.chunkLoadBasic.chunkListBasic.Count; l++)
		{
			if (this.gc.chunkLoadBasic.chunkListBasic[l].chunkName == chunkName)
			{
				chunkDataBasic = this.gc.chunkLoadBasic.chunkListBasic[l];
				break;
			}
		}
		if (chunkDataBasic == null)
		{
			chunkDataBasic = new ChunkData();
			chunkDataBasic.chunkName = this.curWorldChunk.chunkName;
			chunkDataBasic.description = this.curWorldChunk.chunkName;
			SpawnerBasic spawnerBasic = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic);
			spawnerBasic.spawnerName = "Border";
			spawnerBasic.spawnerType = "Wall";
			spawnerBasic.spawnChance = 100;
			spawnerBasic.myPosX = 0f;
			spawnerBasic.myPosY = 0f;
			spawnerBasic.myScaleX = 14f;
			spawnerBasic.myScaleY = 14f;
			SpawnerBasic spawnerBasic2 = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic2);
			spawnerBasic2.spawnerName = "Border";
			spawnerBasic2.spawnerType = "Wall";
			spawnerBasic2.spawnChance = 100;
			spawnerBasic2.myPosX = 0f;
			spawnerBasic2.myPosY = 480f;
			spawnerBasic2.myScaleX = 14f;
			spawnerBasic2.myScaleY = 1f;
			SpawnerBasic spawnerBasic3 = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic3);
			spawnerBasic3.spawnerName = "Border";
			spawnerBasic3.spawnerType = "Wall";
			spawnerBasic3.spawnChance = 100;
			spawnerBasic3.myPosX = 0f;
			spawnerBasic3.myPosY = -480f;
			spawnerBasic3.myScaleX = 14f;
			spawnerBasic3.myScaleY = 1f;
			SpawnerBasic spawnerBasic4 = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic4);
			spawnerBasic4.spawnerName = "Border";
			spawnerBasic4.spawnerType = "Wall";
			spawnerBasic4.spawnChance = 100;
			spawnerBasic4.myPosX = 480f;
			spawnerBasic4.myPosY = 0f;
			spawnerBasic4.myScaleX = 1f;
			spawnerBasic4.myScaleY = 14f;
			SpawnerBasic spawnerBasic5 = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic5);
			spawnerBasic5.spawnerName = "Border";
			spawnerBasic5.spawnerType = "Wall";
			spawnerBasic5.spawnChance = 100;
			spawnerBasic5.myPosX = -480f;
			spawnerBasic5.myPosY = 0f;
			spawnerBasic5.myScaleX = 1f;
			spawnerBasic5.myScaleY = 14f;
			SpawnerBasic spawnerBasic6 = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic6);
			spawnerBasic6.spawnerName = "Border";
			spawnerBasic6.spawnerType = "Wall";
			spawnerBasic6.spawnChance = 100;
			spawnerBasic6.myPosX = 480f;
			spawnerBasic6.myPosY = 480f;
			spawnerBasic6.myScaleX = 1f;
			spawnerBasic6.myScaleY = 1f;
			SpawnerBasic spawnerBasic7 = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic7);
			spawnerBasic7.spawnerName = "Border";
			spawnerBasic7.spawnerType = "Wall";
			spawnerBasic7.spawnChance = 100;
			spawnerBasic7.myPosX = -480f;
			spawnerBasic7.myPosY = 480f;
			spawnerBasic7.myScaleX = 1f;
			spawnerBasic7.myScaleY = 1f;
			SpawnerBasic spawnerBasic8 = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic8);
			spawnerBasic8.spawnerName = "Border";
			spawnerBasic8.spawnerType = "Wall";
			spawnerBasic8.spawnChance = 100;
			spawnerBasic8.myPosX = 480f;
			spawnerBasic8.myPosY = -480f;
			spawnerBasic8.myScaleX = 1f;
			spawnerBasic8.myScaleY = 1f;
			SpawnerBasic spawnerBasic9 = new SpawnerBasic();
			chunkDataBasic.spawnerList.Add(spawnerBasic9);
			spawnerBasic9.spawnerName = "Border";
			spawnerBasic9.spawnerType = "Wall";
			spawnerBasic9.spawnChance = 100;
			spawnerBasic9.myPosX = -480f;
			spawnerBasic9.myPosY = -480f;
			spawnerBasic9.myScaleX = 1f;
			spawnerBasic9.myScaleY = 1f;
			try
			{
				if (this.worldChunks[worldChunkPosX - 1, worldChunkPosY - 1].chunkName == "BorderWall" && this.worldChunks[worldChunkPosX - 1, worldChunkPosY].chunkName != "BorderWall" && this.worldChunks[worldChunkPosX, worldChunkPosY - 1].chunkName != "BorderWall")
				{
					chunkDataBasic.spawnerList.Remove(spawnerBasic9);
				}
				if (this.worldChunks[worldChunkPosX + 1, worldChunkPosY + 1].chunkName == "BorderWall" && this.worldChunks[worldChunkPosX + 1, worldChunkPosY].chunkName != "BorderWall" && this.worldChunks[worldChunkPosX, worldChunkPosY + 1].chunkName != "BorderWall")
				{
					chunkDataBasic.spawnerList.Remove(spawnerBasic6);
				}
				if (this.worldChunks[worldChunkPosX + 1, worldChunkPosY - 1].chunkName == "BorderWall" && this.worldChunks[worldChunkPosX + 1, worldChunkPosY].chunkName != "BorderWall" && this.worldChunks[worldChunkPosX, worldChunkPosY - 1].chunkName != "BorderWall")
				{
					chunkDataBasic.spawnerList.Remove(spawnerBasic8);
				}
				if (this.worldChunks[worldChunkPosX - 1, worldChunkPosY + 1].chunkName == "BorderWall" && this.worldChunks[worldChunkPosX - 1, worldChunkPosY].chunkName != "BorderWall" && this.worldChunks[worldChunkPosX, worldChunkPosY + 1].chunkName != "BorderWall")
				{
					chunkDataBasic.spawnerList.Remove(spawnerBasic9);
				}
			}
			catch
			{
				string text2 = "Break SpawnChunk: ";
				Vector2 vector = this.loadingChunk;
				Debug.LogError(text2 + vector.ToString());
				this.loadingChunk = new Vector2(-99999f, -99999f);
				this.curLoadingChunkID = -999999;
				if (this.loadChunkQueue.Count > 0)
				{
					this.loadChunkQueue.RemoveAt(0);
				}
				yield break;
			}
		}
		int chunkShape = chunkDataBasic.shape;
		int chunkRotate = this.curWorldChunk.chunkRotate;
		int chunkDirX = this.curWorldChunk.chunkDirX;
		int chunkDirY = this.curWorldChunk.chunkDirY;
		int difficultyLevel = this.curWorldChunk.difficultyLevel;
		this.SetChunkSizes(chunkShape, chunkRotate);
		GameObject gameObject;
		if (chunkShape == 5)
		{
			if (chunkRotate == 0)
			{
				if (this.tilemapLong0Iterator >= this.tilemapLong0Count)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLong0).gameObject;
					this.tilemapLong0List.Add(gameObject);
					this.tilemapLong0Count++;
				}
				this.tilemapLong0List[this.tilemapLong0Iterator].SetActive(true);
				gameObject = this.tilemapLong0List[this.tilemapLong0Iterator];
				this.tilemapLong0Iterator++;
			}
			else
			{
				if (this.tilemapLong1Iterator >= this.tilemapLong1Count)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLong1).gameObject;
					this.tilemapLong1List.Add(gameObject);
					this.tilemapLong1Count++;
				}
				this.tilemapLong1List[this.tilemapLong1Iterator].SetActive(true);
				gameObject = this.tilemapLong1List[this.tilemapLong1Iterator];
				this.tilemapLong1Iterator++;
			}
		}
		else if (chunkShape == 6)
		{
			if (this.tilemapLargeIterator >= this.tilemapLargeCount)
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLarge).gameObject;
				this.tilemapLargeList.Add(gameObject);
				this.tilemapLargeCount++;
			}
			this.tilemapLargeList[this.tilemapLargeIterator].SetActive(true);
			gameObject = this.tilemapLargeList[this.tilemapLargeIterator];
			this.tilemapLargeIterator++;
		}
		else
		{
			if (this.tilemapNormalIterator >= this.tilemapNormalCount)
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefab).gameObject;
				this.tilemapNormalList.Add(gameObject);
				this.tilemapNormalCount++;
			}
			this.tilemapNormalList[this.tilemapNormalIterator].SetActive(true);
			gameObject = this.tilemapNormalList[this.tilemapNormalIterator];
			this.tilemapNormalIterator++;
		}
		tk2dTileMap component = gameObject.transform.Find("TileMapWalls").GetComponent<tk2dTileMap>();
		tk2dTileMap component2 = gameObject.transform.Find("TileMapWallTops").GetComponent<tk2dTileMap>();
		tk2dTileMap component3 = gameObject.transform.Find("TileMapFloors").GetComponent<tk2dTileMap>();
		tk2dTileMap component4 = gameObject.transform.Find("TileMapFloors2").GetComponent<tk2dTileMap>();
		tk2dTileMap component5 = gameObject.transform.Find("TileMapFloors3").GetComponent<tk2dTileMap>();
		tk2dTileMap component6 = gameObject.transform.Find("TileMapFloors4").GetComponent<tk2dTileMap>();
		tk2dTileMap component7 = gameObject.transform.Find("TileMapLiquid").GetComponent<tk2dTileMap>();
		tk2dTileMap component8 = gameObject.transform.Find("TileMapShadows").GetComponent<tk2dTileMap>();
		component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y, -0.2f);
		component2.transform.position = new Vector3(component2.transform.position.x, component2.transform.position.y, -0.2f);
		component3.transform.position = new Vector3(component3.transform.position.x, component3.transform.position.y, -0.002f);
		component4.transform.position = new Vector3(component4.transform.position.x, component4.transform.position.y, -0.001f);
		component5.transform.position = new Vector3(component5.transform.position.x, component5.transform.position.y, -0.003f);
		component6.transform.position = new Vector3(component6.transform.position.x, component6.transform.position.y, -0.005f);
		component7.transform.position = new Vector3(component7.transform.position.x, component7.transform.position.y, -0.007f);
		component8.transform.position = new Vector3(component8.transform.position.x, component8.transform.position.y, -0.4f);
		Vector3 myNewPos = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize);
		if (chunkShape == 5)
		{
			if (chunkRotate == 0)
			{
				myNewPos = new Vector2(myNewPos.x, myNewPos.y + this.gc.loadLevel.halfChunkSize);
			}
			else
			{
				myNewPos = new Vector2(myNewPos.x + this.gc.loadLevel.halfChunkSize, myNewPos.y);
			}
		}
		else if (chunkShape == 6)
		{
			myNewPos = new Vector2(myNewPos.x + this.gc.loadLevel.halfChunkSize, myNewPos.y + this.gc.loadLevel.halfChunkSize);
		}
		float num2 = myNewPos.y * 100f / 100000f;
		gameObject.transform.position = new Vector3(myNewPos.x - this.gc.loadLevel.halfChunkSize - 0.32f, myNewPos.y - this.gc.loadLevel.halfChunkSize - 0.32f, num2);
		GameObject gameObject2 = null;
		if (this.chunkObjectIterator >= this.chunkObjectCount)
		{
			gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.readChunks.chunkPrefab, base.transform.position, base.transform.rotation);
			this.chunkObjectList.Add(gameObject2);
			this.chunkObjectCount++;
		}
		else
		{
			this.chunkObjectList[this.chunkObjectIterator].GetComponent<Chunk>();
			new Chunk();
		}
		this.chunkObjectList[this.chunkObjectIterator].SetActive(true);
		gameObject2 = this.chunkObjectList[this.chunkObjectIterator];
		this.chunkObjectIterator++;
		Chunk myPlayfieldChunkReal = gameObject2.GetComponent<Chunk>();
		this.chunksLoaded.Add(myPlayfieldChunkReal);
		gameObject2.name = chunkDataBasic.chunkName;
		myPlayfieldChunkReal.shape = chunkDataBasic.shape;
		myPlayfieldChunkReal.description = chunkDataBasic.description;
		myPlayfieldChunkReal.functionType = chunkDataBasic.functionType;
		myPlayfieldChunkReal.spawnerList = chunkDataBasic.spawnerList;
		myPlayfieldChunkReal.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
		if (myPlayfieldChunkReal.shape == 6)
		{
			myPlayfieldChunkReal.chunkSize = "Huge";
		}
		else if (myPlayfieldChunkReal.shape == 5)
		{
			myPlayfieldChunkReal.chunkSize = "Long";
		}
		else
		{
			myPlayfieldChunkReal.chunkSize = "Normal";
		}
		StreamingTilemaps myStreamingTilemaps = new StreamingTilemaps();
		myStreamingTilemaps.chunk = myPlayfieldChunkReal;
		myStreamingTilemaps.chunkID = chunkID;
		myStreamingTilemaps.chunkShape = chunkShape;
		myStreamingTilemaps.chunkDirX = chunkDirX;
		myStreamingTilemaps.chunkDirY = chunkDirY;
		myStreamingTilemaps.chunkRotate = chunkRotate;
		myStreamingTilemaps.pos = new Vector2((float)xPos, (float)yPos);
		myStreamingTilemaps.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
		myStreamingTilemaps.tilemapStreamingObjects.Add(gameObject);
		if (chunkShape != 5 && chunkShape != 6)
		{
			for (int m = 0; m < this.tilemaps.Count; m++)
			{
				StreamingTilemaps streamingTilemaps = this.tilemaps[m];
				if (streamingTilemaps.pos.x == myStreamingTilemaps.pos.x + 1f && streamingTilemaps.pos.y == myStreamingTilemaps.pos.y + 1f)
				{
					myStreamingTilemaps.tilemapsNE = streamingTilemaps;
					myStreamingTilemaps.hasTilemapsNE = true;
					streamingTilemaps.tilemapsSW = myStreamingTilemaps;
					streamingTilemaps.hasTilemapsSW = true;
				}
				else if (streamingTilemaps.pos.x == myStreamingTilemaps.pos.x - 1f && streamingTilemaps.pos.y == myStreamingTilemaps.pos.y + 1f)
				{
					myStreamingTilemaps.tilemapsNW = streamingTilemaps;
					myStreamingTilemaps.hasTilemapsNW = true;
					streamingTilemaps.tilemapsSE = myStreamingTilemaps;
					streamingTilemaps.hasTilemapsSE = true;
				}
				else if (streamingTilemaps.pos.x == myStreamingTilemaps.pos.x + 1f && streamingTilemaps.pos.y == myStreamingTilemaps.pos.y - 1f)
				{
					myStreamingTilemaps.tilemapsSE = streamingTilemaps;
					myStreamingTilemaps.hasTilemapsSE = true;
					streamingTilemaps.tilemapsNW = myStreamingTilemaps;
					streamingTilemaps.hasTilemapsNW = true;
				}
				else if (streamingTilemaps.pos.x == myStreamingTilemaps.pos.x - 1f && streamingTilemaps.pos.y == myStreamingTilemaps.pos.y - 1f)
				{
					myStreamingTilemaps.tilemapsSW = streamingTilemaps;
					myStreamingTilemaps.hasTilemapsSW = true;
					streamingTilemaps.tilemapsNE = myStreamingTilemaps;
					streamingTilemaps.hasTilemapsNE = true;
				}
				else if (streamingTilemaps.pos.x == myStreamingTilemaps.pos.x + 1f && streamingTilemaps.pos.y == myStreamingTilemaps.pos.y)
				{
					myStreamingTilemaps.tilemapsE = streamingTilemaps;
					myStreamingTilemaps.hasTilemapsE = true;
					streamingTilemaps.tilemapsW = myStreamingTilemaps;
					streamingTilemaps.hasTilemapsW = true;
				}
				else if (streamingTilemaps.pos.x == myStreamingTilemaps.pos.x - 1f && streamingTilemaps.pos.y == myStreamingTilemaps.pos.y)
				{
					myStreamingTilemaps.tilemapsW = streamingTilemaps;
					myStreamingTilemaps.hasTilemapsW = true;
					streamingTilemaps.tilemapsE = myStreamingTilemaps;
					streamingTilemaps.hasTilemapsE = true;
				}
				else if (streamingTilemaps.pos.y == myStreamingTilemaps.pos.y + 1f && streamingTilemaps.pos.x == myStreamingTilemaps.pos.x)
				{
					myStreamingTilemaps.tilemapsN = streamingTilemaps;
					myStreamingTilemaps.hasTilemapsN = true;
					streamingTilemaps.tilemapsS = myStreamingTilemaps;
					streamingTilemaps.hasTilemapsS = true;
				}
				else if (streamingTilemaps.pos.y == myStreamingTilemaps.pos.y - 1f && streamingTilemaps.pos.x == myStreamingTilemaps.pos.x)
				{
					myStreamingTilemaps.tilemapsS = streamingTilemaps;
					myStreamingTilemaps.hasTilemapsS = true;
					streamingTilemaps.tilemapsN = myStreamingTilemaps;
					streamingTilemaps.hasTilemapsN = true;
				}
			}
		}
		myStreamingTilemaps.tilemapWalls = component;
		myStreamingTilemaps.tilemapWallTops = component2;
		myStreamingTilemaps.tilemapFloors = component3;
		myStreamingTilemaps.tilemapFloors2 = component4;
		myStreamingTilemaps.tilemapFloors3 = component5;
		myStreamingTilemaps.tilemapFloors4 = component6;
		myStreamingTilemaps.tilemapLiquid = component7;
		myStreamingTilemaps.tilemapShadows = component8;
		if (chunkShape == 6)
		{
			this.tilemapsLarge.Add(myStreamingTilemaps);
		}
		else if (chunkShape == 5 && chunkRotate == 0)
		{
			this.tilemapsLong0.Add(myStreamingTilemaps);
		}
		else if (chunkShape == 5 && chunkRotate == 1)
		{
			this.tilemapsLong1.Add(myStreamingTilemaps);
		}
		else
		{
			this.tilemaps.Add(myStreamingTilemaps);
		}
		this.curStreamingTilemaps = myStreamingTilemaps;
		StreamingTileArray streamingTileArray = null;
		bool flag = false;
		if (this.usePools)
		{
			if (this.streamingTileArrayPoolIterator >= this.streamingTileArrayPoolCount)
			{
				streamingTileArray = new StreamingTileArray();
				this.tileArrayPool.Add(streamingTileArray);
				this.streamingTileArrayPoolCount++;
				flag = true;
			}
			streamingTileArray = this.tileArrayPool[this.streamingTileArrayPoolIterator];
			this.streamingTileArrayPoolIterator++;
		}
		else
		{
			streamingTileArray = new StreamingTileArray();
		}
		if (chunkShape != 5 && chunkShape != 6)
		{
			bool flag2 = false;
			for (int n = 0; n < this.tileArrays.Count; n++)
			{
				if (this.tileArrays[n].pos.x == (float)xPos && this.tileArrays[n].pos.y == (float)yPos)
				{
					this.tileArrays[n] = streamingTileArray;
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				this.tileArrays.Add(streamingTileArray);
			}
		}
		if (this.usePools && !flag)
		{
			for (int num3 = 0; num3 < this.chunkSizeX; num3++)
			{
				for (int num4 = 0; num4 < this.chunkSizeY; num4++)
				{
					this.gc.tileInfo.RevertTileData(streamingTileArray.tileArray[num3, num4]);
					streamingTileArray.tileArray[num3, num4].chunkID = chunkID;
				}
			}
		}
		else
		{
			streamingTileArray.tileArray = new TileData[this.chunkSizeX, this.chunkSizeY];
			for (int num5 = 0; num5 < this.chunkSizeX; num5++)
			{
				for (int num6 = 0; num6 < this.chunkSizeY; num6++)
				{
					streamingTileArray.tileArray[num5, num6] = new TileData();
					streamingTileArray.tileArray[num5, num6].chunkID = chunkID;
				}
			}
		}
		streamingTileArray.chunk = myPlayfieldChunkReal;
		streamingTileArray.chunkID = chunkID;
		streamingTileArray.chunkShape = chunkShape;
		streamingTileArray.chunkDirX = chunkDirX;
		streamingTileArray.chunkDirY = chunkDirY;
		streamingTileArray.chunkRotate = chunkRotate;
		streamingTileArray.pos = new Vector2((float)xPos, (float)yPos);
		streamingTileArray.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
		if (chunkShape != 5 && chunkShape != 6)
		{
			for (int num7 = 0; num7 < this.tileArrays.Count; num7++)
			{
				StreamingTileArray streamingTileArray2 = this.tileArrays[num7];
				if (streamingTileArray2.pos.x == streamingTileArray.pos.x + 1f && streamingTileArray2.pos.y == streamingTileArray.pos.y + 1f)
				{
					streamingTileArray.tileArrayNE = streamingTileArray2;
					streamingTileArray.hasTileArrayNE = true;
					streamingTileArray2.tileArraySW = streamingTileArray;
					streamingTileArray2.hasTileArraySW = true;
				}
				else if (streamingTileArray2.pos.x == streamingTileArray.pos.x - 1f && streamingTileArray2.pos.y == streamingTileArray.pos.y + 1f)
				{
					streamingTileArray.tileArrayNW = streamingTileArray2;
					streamingTileArray.hasTileArrayNW = true;
					streamingTileArray2.tileArraySE = streamingTileArray;
					streamingTileArray2.hasTileArraySE = true;
				}
				else if (streamingTileArray2.pos.x == streamingTileArray.pos.x + 1f && streamingTileArray2.pos.y == streamingTileArray.pos.y - 1f)
				{
					streamingTileArray.tileArraySE = streamingTileArray2;
					streamingTileArray.hasTileArraySE = true;
					streamingTileArray2.tileArrayNW = streamingTileArray;
					streamingTileArray2.hasTileArrayNW = true;
				}
				else if (streamingTileArray2.pos.x == streamingTileArray.pos.x - 1f && streamingTileArray2.pos.y == streamingTileArray.pos.y - 1f)
				{
					streamingTileArray.tileArraySW = streamingTileArray2;
					streamingTileArray.hasTileArraySW = true;
					streamingTileArray2.tileArrayNE = streamingTileArray;
					streamingTileArray2.hasTileArrayNE = true;
				}
				else if (streamingTileArray2.pos.x == streamingTileArray.pos.x + 1f && streamingTileArray2.pos.y == streamingTileArray.pos.y)
				{
					streamingTileArray.tileArrayE = streamingTileArray2;
					streamingTileArray.hasTileArrayE = true;
					streamingTileArray2.tileArrayW = streamingTileArray;
					streamingTileArray2.hasTileArrayW = true;
				}
				else if (streamingTileArray2.pos.x == streamingTileArray.pos.x - 1f && streamingTileArray2.pos.y == streamingTileArray.pos.y)
				{
					streamingTileArray.tileArrayW = streamingTileArray2;
					streamingTileArray.hasTileArrayW = true;
					streamingTileArray2.tileArrayE = streamingTileArray;
					streamingTileArray2.hasTileArrayE = true;
				}
				else if (streamingTileArray2.pos.y == streamingTileArray.pos.y + 1f && streamingTileArray2.pos.x == streamingTileArray.pos.x)
				{
					streamingTileArray.tileArrayN = streamingTileArray2;
					streamingTileArray.hasTileArrayN = true;
					streamingTileArray2.tileArrayS = streamingTileArray;
					streamingTileArray2.hasTileArrayS = true;
				}
				else if (streamingTileArray2.pos.y == streamingTileArray.pos.y - 1f && streamingTileArray2.pos.x == streamingTileArray.pos.x)
				{
					streamingTileArray.tileArrayS = streamingTileArray2;
					streamingTileArray.hasTileArrayS = true;
					streamingTileArray2.tileArrayN = streamingTileArray;
					streamingTileArray2.hasTileArrayN = true;
				}
			}
		}
		myStreamingTilemaps.streamingTileArray = streamingTileArray;
		streamingTileArray.streamingTileMaps = myStreamingTilemaps;
		this.gc.tileInfo.tileArray = streamingTileArray.tileArray;
		gameObject2.transform.position = myNewPos;
		gameObject2.transform.SetParent(this.gc.chunksNest.transform);
		gameObject2.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
		foreach (object obj in gameObject2.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<Scenario>())
			{
				transform.gameObject.SetActive(true);
			}
		}
		if (chunkShape == 5)
		{
			bool flag3 = false;
			Vector2 vector2 = myNewPos;
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector2, Quaternion.identity, gameObject2.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash1);
				this.leashCount++;
			}
			else
			{
				flag3 = true;
			}
			myPlayfieldChunkReal.chunkLeash1 = this.leashList[this.leashIterator];
			if (flag3)
			{
				myPlayfieldChunkReal.chunkLeash1.transform.position = vector2;
				myPlayfieldChunkReal.chunkLeash1.transform.SetParent(gameObject2.transform);
			}
			myPlayfieldChunkReal.chunkLeash1Tr = myPlayfieldChunkReal.chunkLeash1.transform.position;
			myPlayfieldChunkReal.chunkLeash1.SetActive(true);
			this.leashIterator++;
			flag3 = false;
			vector2 = new Vector2(myNewPos.x, myNewPos.y + this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector2, Quaternion.identity, gameObject2.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash2);
				this.leashCount++;
			}
			else
			{
				flag3 = true;
			}
			myPlayfieldChunkReal.chunkLeash2 = this.leashList[this.leashIterator];
			if (flag3)
			{
				myPlayfieldChunkReal.chunkLeash2.transform.position = vector2;
				myPlayfieldChunkReal.chunkLeash2.transform.SetParent(gameObject2.transform);
			}
			myPlayfieldChunkReal.chunkLeash2Tr = myPlayfieldChunkReal.chunkLeash2.transform.position;
			myPlayfieldChunkReal.chunkLeash2.SetActive(true);
			this.leashIterator++;
			flag3 = false;
			vector2 = new Vector2(myNewPos.x, myNewPos.y - this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector2, Quaternion.identity, gameObject2.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash3);
				this.leashCount++;
			}
			else
			{
				flag3 = true;
			}
			myPlayfieldChunkReal.chunkLeash3 = this.leashList[this.leashIterator];
			if (flag3)
			{
				myPlayfieldChunkReal.chunkLeash3.transform.position = vector2;
				myPlayfieldChunkReal.chunkLeash3.transform.SetParent(gameObject2.transform);
			}
			myPlayfieldChunkReal.chunkLeash3Tr = myPlayfieldChunkReal.chunkLeash3.transform.position;
			myPlayfieldChunkReal.chunkLeash3.SetActive(true);
			this.leashIterator++;
		}
		else if (chunkShape == 6)
		{
			bool flag4 = false;
			Vector2 vector3 = myNewPos;
			vector3 = new Vector2(myNewPos.x + this.gc.loadLevel.halfChunkSize, myNewPos.y + this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector3, Quaternion.identity, gameObject2.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash1);
				this.leashCount++;
			}
			else
			{
				flag4 = true;
			}
			myPlayfieldChunkReal.chunkLeash1 = this.leashList[this.leashIterator];
			if (flag4)
			{
				myPlayfieldChunkReal.chunkLeash1.transform.position = vector3;
				myPlayfieldChunkReal.chunkLeash1.transform.SetParent(gameObject2.transform);
			}
			myPlayfieldChunkReal.chunkLeash1Tr = myPlayfieldChunkReal.chunkLeash1.transform.position;
			myPlayfieldChunkReal.chunkLeash1.SetActive(true);
			this.leashIterator++;
			flag4 = false;
			vector3 = new Vector2(myNewPos.x + this.gc.loadLevel.halfChunkSize, myNewPos.y - this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector3, Quaternion.identity, gameObject2.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash2);
				this.leashCount++;
			}
			else
			{
				flag4 = true;
			}
			myPlayfieldChunkReal.chunkLeash2 = this.leashList[this.leashIterator];
			if (flag4)
			{
				myPlayfieldChunkReal.chunkLeash2.transform.position = vector3;
				myPlayfieldChunkReal.chunkLeash2.transform.SetParent(gameObject2.transform);
			}
			myPlayfieldChunkReal.chunkLeash2Tr = myPlayfieldChunkReal.chunkLeash2.transform.position;
			myPlayfieldChunkReal.chunkLeash2.SetActive(true);
			this.leashIterator++;
			flag4 = false;
			vector3 = new Vector2(myNewPos.x - this.gc.loadLevel.halfChunkSize, myNewPos.y + this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector3, Quaternion.identity, gameObject2.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash3);
				this.leashCount++;
			}
			else
			{
				flag4 = true;
			}
			myPlayfieldChunkReal.chunkLeash3 = this.leashList[this.leashIterator];
			if (flag4)
			{
				myPlayfieldChunkReal.chunkLeash3.transform.position = vector3;
				myPlayfieldChunkReal.chunkLeash3.transform.SetParent(gameObject2.transform);
			}
			myPlayfieldChunkReal.chunkLeash3Tr = myPlayfieldChunkReal.chunkLeash3.transform.position;
			myPlayfieldChunkReal.chunkLeash3.SetActive(true);
			this.leashIterator++;
			flag4 = false;
			vector3 = new Vector2(myNewPos.x - this.gc.loadLevel.halfChunkSize, myNewPos.y - this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector3, Quaternion.identity, gameObject2.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash4);
				this.leashCount++;
			}
			else
			{
				flag4 = true;
			}
			myPlayfieldChunkReal.chunkLeash4 = this.leashList[this.leashIterator];
			if (flag4)
			{
				myPlayfieldChunkReal.chunkLeash4.transform.position = vector3;
				myPlayfieldChunkReal.chunkLeash4.transform.SetParent(gameObject2.transform);
			}
			myPlayfieldChunkReal.chunkLeash4Tr = myPlayfieldChunkReal.chunkLeash4.transform.position;
			myPlayfieldChunkReal.chunkLeash4.SetActive(true);
			this.leashIterator++;
		}
		else
		{
			bool flag5 = false;
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, myNewPos, Quaternion.identity, gameObject2.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash1);
				this.leashCount++;
			}
			else
			{
				flag5 = true;
			}
			myPlayfieldChunkReal.chunkLeash1 = this.leashList[this.leashIterator];
			if (flag5)
			{
				myPlayfieldChunkReal.chunkLeash1.transform.position = myNewPos;
				myPlayfieldChunkReal.chunkLeash1.transform.SetParent(gameObject2.transform);
			}
			myPlayfieldChunkReal.chunkLeash1Tr = myPlayfieldChunkReal.chunkLeash1.transform.position;
			myPlayfieldChunkReal.chunkLeash1.SetActive(true);
			this.leashIterator++;
		}
		myPlayfieldChunkReal.chunkEdgeN = myPlayfieldChunkReal.chunkPos.y;
		myPlayfieldChunkReal.chunkEdgeS = myPlayfieldChunkReal.chunkPos.y;
		myPlayfieldChunkReal.chunkEdgeE = myPlayfieldChunkReal.chunkPos.x;
		myPlayfieldChunkReal.chunkEdgeW = myPlayfieldChunkReal.chunkPos.x;
		if (myPlayfieldChunkReal.shape < 5)
		{
			myPlayfieldChunkReal.chunkEdgeN += 5.12f;
			myPlayfieldChunkReal.chunkEdgeS -= 5.12f;
			myPlayfieldChunkReal.chunkEdgeE += 5.12f;
			myPlayfieldChunkReal.chunkEdgeW -= 5.12f;
		}
		else if (myPlayfieldChunkReal.shape == 5 && myPlayfieldChunkReal.chunkRotate == 0)
		{
			myPlayfieldChunkReal.chunkEdgeN += 10.24f;
			myPlayfieldChunkReal.chunkEdgeS -= 10.24f;
			myPlayfieldChunkReal.chunkEdgeE += 5.12f;
			myPlayfieldChunkReal.chunkEdgeW -= 5.12f;
		}
		else if (myPlayfieldChunkReal.shape == 5 && myPlayfieldChunkReal.chunkRotate == 1)
		{
			myPlayfieldChunkReal.chunkEdgeN += 10.24f;
			myPlayfieldChunkReal.chunkEdgeS -= 10.24f;
			myPlayfieldChunkReal.chunkEdgeE += 5.12f;
			myPlayfieldChunkReal.chunkEdgeW -= 5.12f;
		}
		else if (myPlayfieldChunkReal.shape == 6)
		{
			myPlayfieldChunkReal.chunkEdgeN += 10.24f;
			myPlayfieldChunkReal.chunkEdgeS -= 10.24f;
			myPlayfieldChunkReal.chunkEdgeE += 10.24f;
			myPlayfieldChunkReal.chunkEdgeW -= 10.24f;
		}
		myPlayfieldChunkReal.chunkID = chunkID;
		myPlayfieldChunkReal.shape = chunkShape;
		if (chunkDirX == 0)
		{
			myPlayfieldChunkReal.chunkDirX = "Normal";
		}
		else
		{
			myPlayfieldChunkReal.chunkDirX = "Reverse";
		}
		if (chunkDirY == 0)
		{
			myPlayfieldChunkReal.chunkDirY = "Normal";
		}
		else
		{
			myPlayfieldChunkReal.chunkDirY = "Reverse";
		}
		myPlayfieldChunkReal.chunkX = xPos;
		myPlayfieldChunkReal.chunkY = yPos;
		myPlayfieldChunkReal.chunkPos = gameObject2.transform.position;
		if (chunkRotate == 1)
		{
			gameObject2.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			myPlayfieldChunkReal.chunkRotate = chunkRotate;
		}
		else
		{
			gameObject2.transform.rotation = Quaternion.identity;
			myPlayfieldChunkReal.chunkRotate = chunkRotate;
		}
		if (chunkDirX == 1)
		{
			gameObject2.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
			myPlayfieldChunkReal.chunkDirX = "Reverse";
		}
		else
		{
			gameObject2.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
			myPlayfieldChunkReal.chunkDirX = "Normal";
		}
		if (chunkDirY == 1)
		{
			gameObject2.transform.localScale = new Vector3(gameObject2.transform.localScale.x, -0.01f, 1f);
			myPlayfieldChunkReal.chunkDirY = "Reverse";
		}
		else
		{
			gameObject2.transform.localScale = new Vector3(gameObject2.transform.localScale.x, 0.01f, 1f);
			myPlayfieldChunkReal.chunkDirY = "Normal";
		}
		List<GameObject> list = new List<GameObject>();
		List<Vector2> list2 = new List<Vector2>();
		List<StreamingTilemaps> extraStreamingTilemapsCollection = new List<StreamingTilemaps>();
		List<StreamingTileArray> extraStreamingTileArraysCollection = new List<StreamingTileArray>();
		if (chunkShape == 5 || chunkShape == 6)
		{
			int num8;
			if (chunkShape == 5)
			{
				num8 = 2;
			}
			else
			{
				num8 = 4;
			}
			for (int num9 = 0; num9 < num8; num9++)
			{
				GameObject gameObject3;
				if (this.tilemapNormalIterator >= this.tilemapNormalCount)
				{
					gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefab).gameObject;
					this.tilemapNormalList.Add(gameObject3);
					this.tilemapNormalCount++;
				}
				this.tilemapNormalList[this.tilemapNormalIterator].SetActive(true);
				gameObject3 = this.tilemapNormalList[this.tilemapNormalIterator];
				this.tilemapNormalIterator++;
				StreamingTilemaps streamingTilemaps2 = new StreamingTilemaps();
				list.Add(gameObject3);
				extraStreamingTilemapsCollection.Add(streamingTilemaps2);
				streamingTilemaps2.chunk = myPlayfieldChunkReal;
				streamingTilemaps2.chunkID = chunkID;
				streamingTilemaps2.chunkShape = chunkShape;
				streamingTilemaps2.chunkDirX = chunkDirX;
				streamingTilemaps2.chunkDirY = chunkDirY;
				streamingTilemaps2.chunkRotate = chunkRotate;
				Vector3 vector4 = Vector3.zero;
				if (chunkShape == 5)
				{
					if (chunkRotate == 0)
					{
						if (num9 == 0)
						{
							vector4 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize);
							list2.Add(vector4);
							streamingTilemaps2.pos = new Vector2((float)xPos, (float)yPos);
							streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
						}
						else if (num9 == 1)
						{
							vector4 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize);
							list2.Add(vector4);
							streamingTilemaps2.pos = new Vector2((float)xPos, (float)(yPos + 1));
							streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1));
						}
						float num10 = vector4.y * 100f / 100000f;
						gameObject3.transform.position = new Vector3(vector4.x - 0.32f, vector4.y - this.gc.loadLevel.halfChunkSize - 0.32f, num10);
					}
					else if (chunkRotate == 1)
					{
						if (num9 == 0)
						{
							vector4 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize);
							list2.Add(vector4);
							streamingTilemaps2.pos = new Vector2((float)xPos, (float)yPos);
							streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
						}
						else if (num9 == 1)
						{
							vector4 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize);
							list2.Add(vector4);
							streamingTilemaps2.pos = new Vector2((float)(xPos + 1), (float)yPos);
							streamingTilemaps2.worldChunkPos = new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY);
						}
						float num11 = vector4.y * 100f / 100000f;
						gameObject3.transform.position = new Vector3(vector4.x - this.gc.loadLevel.halfChunkSize - 0.32f, vector4.y - 0.32f, num11);
					}
				}
				else if (chunkShape == 6)
				{
					if (num9 == 0)
					{
						vector4 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize);
						list2.Add(vector4);
						streamingTilemaps2.pos = new Vector2((float)xPos, (float)yPos);
						streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
					}
					else if (num9 == 1)
					{
						vector4 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize);
						list2.Add(vector4);
						streamingTilemaps2.pos = new Vector2((float)(xPos + 1), (float)yPos);
						streamingTilemaps2.worldChunkPos = new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY);
					}
					else if (num9 == 2)
					{
						vector4 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize);
						list2.Add(vector4);
						streamingTilemaps2.pos = new Vector2((float)xPos, (float)(yPos + 1));
						streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1));
					}
					else if (num9 == 3)
					{
						vector4 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize);
						list2.Add(vector4);
						streamingTilemaps2.pos = new Vector2((float)(xPos + 1), (float)(yPos + 1));
						streamingTilemaps2.worldChunkPos = new Vector2((float)(worldChunkPosX + 1), (float)(worldChunkPosY + 1));
					}
					float num12 = vector4.y * 100f / 100000f;
					gameObject3.transform.position = new Vector3(vector4.x - this.gc.loadLevel.halfChunkSize - 0.32f, vector4.y - this.gc.loadLevel.halfChunkSize - 0.32f, num12);
				}
				for (int num13 = 0; num13 < this.tilemaps.Count; num13++)
				{
					StreamingTilemaps streamingTilemaps3 = this.tilemaps[num13];
					if (streamingTilemaps3.pos.x == streamingTilemaps2.pos.x + 1f && streamingTilemaps3.pos.y == streamingTilemaps2.pos.y + 1f)
					{
						streamingTilemaps2.tilemapsNE = streamingTilemaps3;
						streamingTilemaps2.hasTilemapsNE = true;
						streamingTilemaps3.tilemapsSW = streamingTilemaps2;
						streamingTilemaps3.hasTilemapsSW = true;
					}
					else if (streamingTilemaps3.pos.x == streamingTilemaps2.pos.x - 1f && streamingTilemaps3.pos.y == streamingTilemaps2.pos.y + 1f)
					{
						streamingTilemaps2.tilemapsNW = streamingTilemaps3;
						streamingTilemaps2.hasTilemapsNW = true;
						streamingTilemaps3.tilemapsSE = streamingTilemaps2;
						streamingTilemaps3.hasTilemapsSE = true;
					}
					else if (streamingTilemaps3.pos.x == streamingTilemaps2.pos.x + 1f && streamingTilemaps3.pos.y == streamingTilemaps2.pos.y - 1f)
					{
						streamingTilemaps2.tilemapsSE = streamingTilemaps3;
						streamingTilemaps2.hasTilemapsSE = true;
						streamingTilemaps3.tilemapsNW = streamingTilemaps2;
						streamingTilemaps3.hasTilemapsNW = true;
					}
					else if (streamingTilemaps3.pos.x == streamingTilemaps2.pos.x - 1f && streamingTilemaps3.pos.y == streamingTilemaps2.pos.y - 1f)
					{
						streamingTilemaps2.tilemapsSW = streamingTilemaps3;
						streamingTilemaps2.hasTilemapsSW = true;
						streamingTilemaps3.tilemapsNE = streamingTilemaps2;
						streamingTilemaps3.hasTilemapsNE = true;
					}
					else if (streamingTilemaps3.pos.x == streamingTilemaps2.pos.x + 1f && streamingTilemaps3.pos.y == streamingTilemaps2.pos.y)
					{
						streamingTilemaps2.tilemapsE = streamingTilemaps3;
						streamingTilemaps2.hasTilemapsE = true;
						streamingTilemaps3.tilemapsW = streamingTilemaps2;
						streamingTilemaps3.hasTilemapsW = true;
					}
					else if (streamingTilemaps3.pos.x == streamingTilemaps2.pos.x - 1f && streamingTilemaps3.pos.y == streamingTilemaps2.pos.y)
					{
						streamingTilemaps2.tilemapsW = streamingTilemaps3;
						streamingTilemaps2.hasTilemapsW = true;
						streamingTilemaps3.tilemapsE = streamingTilemaps2;
						streamingTilemaps3.hasTilemapsE = true;
					}
					else if (streamingTilemaps3.pos.y == streamingTilemaps2.pos.y + 1f && streamingTilemaps3.pos.x == streamingTilemaps2.pos.x)
					{
						streamingTilemaps2.tilemapsN = streamingTilemaps3;
						streamingTilemaps2.hasTilemapsN = true;
						streamingTilemaps3.tilemapsS = streamingTilemaps2;
						streamingTilemaps3.hasTilemapsS = true;
					}
					else if (streamingTilemaps3.pos.y == streamingTilemaps2.pos.y - 1f && streamingTilemaps3.pos.x == streamingTilemaps2.pos.x)
					{
						streamingTilemaps2.tilemapsS = streamingTilemaps3;
						streamingTilemaps2.hasTilemapsS = true;
						streamingTilemaps3.tilemapsN = streamingTilemaps2;
						streamingTilemaps3.hasTilemapsN = true;
					}
				}
				streamingTilemaps2.tilemapWalls = gameObject3.transform.Find("TileMapWalls").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapWallTops = gameObject3.transform.Find("TileMapWallTops").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapFloors = gameObject3.transform.Find("TileMapFloors").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapFloors2 = gameObject3.transform.Find("TileMapFloors2").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapFloors3 = gameObject3.transform.Find("TileMapFloors3").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapFloors4 = gameObject3.transform.Find("TileMapFloors4").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapLiquid = gameObject3.transform.Find("TileMapLiquid").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapShadows = gameObject3.transform.Find("TileMapShadows").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapWalls.transform.position = new Vector3(streamingTilemaps2.tilemapWalls.transform.position.x, streamingTilemaps2.tilemapWalls.transform.position.y, -0.2f);
				streamingTilemaps2.tilemapWallTops.transform.position = new Vector3(streamingTilemaps2.tilemapWallTops.transform.position.x, streamingTilemaps2.tilemapWallTops.transform.position.y, -0.2f);
				streamingTilemaps2.tilemapFloors.transform.position = new Vector3(streamingTilemaps2.tilemapFloors.transform.position.x, streamingTilemaps2.tilemapFloors.transform.position.y, -0.002f);
				streamingTilemaps2.tilemapFloors2.transform.position = new Vector3(streamingTilemaps2.tilemapFloors2.transform.position.x, streamingTilemaps2.tilemapFloors2.transform.position.y, -0.001f);
				streamingTilemaps2.tilemapFloors3.transform.position = new Vector3(streamingTilemaps2.tilemapFloors3.transform.position.x, streamingTilemaps2.tilemapFloors3.transform.position.y, -0.003f);
				streamingTilemaps2.tilemapFloors4.transform.position = new Vector3(streamingTilemaps2.tilemapFloors4.transform.position.x, streamingTilemaps2.tilemapFloors4.transform.position.y, -0.005f);
				streamingTilemaps2.tilemapLiquid.transform.position = new Vector3(streamingTilemaps2.tilemapLiquid.transform.position.x, streamingTilemaps2.tilemapLiquid.transform.position.y, -0.007f);
				streamingTilemaps2.tilemapShadows.transform.position = new Vector3(streamingTilemaps2.tilemapShadows.transform.position.x, streamingTilemaps2.tilemapShadows.transform.position.y, -0.4f);
				streamingTilemaps2.tilemapStreamingObjects.Add(gameObject3);
				this.tilemaps.Add(streamingTilemaps2);
				bool flag6 = false;
				StreamingTileArray streamingTileArray3;
				if (this.usePools)
				{
					if (this.streamingTileArrayPoolIterator >= this.streamingTileArrayPoolCount)
					{
						streamingTileArray3 = new StreamingTileArray();
						this.tileArrayPool.Add(streamingTileArray3);
						this.streamingTileArrayPoolCount++;
						flag6 = true;
					}
					streamingTileArray3 = this.tileArrayPool[this.streamingTileArrayPoolIterator];
					this.streamingTileArrayPoolIterator++;
				}
				else
				{
					streamingTileArray3 = new StreamingTileArray();
				}
				extraStreamingTileArraysCollection.Add(streamingTileArray3);
				if (this.usePools && !flag6)
				{
					for (int num14 = 0; num14 < this.chunkSizeX; num14++)
					{
						for (int num15 = 0; num15 < this.chunkSizeY; num15++)
						{
							this.gc.tileInfo.RevertTileData(streamingTileArray3.tileArray[num14, num15]);
							streamingTileArray3.tileArray[num14, num15].chunkID = chunkID;
						}
					}
				}
				else
				{
					streamingTileArray3.tileArray = new TileData[this.chunkSizeX, this.chunkSizeY];
					for (int num16 = 0; num16 < this.chunkSizeX; num16++)
					{
						for (int num17 = 0; num17 < this.chunkSizeY; num17++)
						{
							streamingTileArray3.tileArray[num16, num17] = new TileData();
							streamingTileArray3.tileArray[num16, num17].chunkID = chunkID;
						}
					}
				}
				streamingTileArray3.chunk = myPlayfieldChunkReal;
				streamingTileArray3.chunkID = chunkID;
				streamingTileArray3.chunkShape = chunkShape;
				streamingTileArray3.chunkDirX = chunkDirX;
				streamingTileArray3.chunkDirY = chunkDirY;
				streamingTileArray3.chunkRotate = chunkRotate;
				bool flag7 = false;
				for (int num18 = 0; num18 < this.tileArrays.Count; num18++)
				{
					if (this.tileArrays[num18].pos.x == streamingTilemaps2.pos.x && this.tileArrays[num18].pos.y == streamingTilemaps2.pos.y)
					{
						this.tileArrays[num18] = streamingTileArray3;
						flag7 = true;
						break;
					}
				}
				if (!flag7)
				{
					this.tileArrays.Add(streamingTileArray3);
				}
				streamingTileArray3.pos = streamingTilemaps2.pos;
				streamingTileArray3.worldChunkPos = streamingTilemaps2.worldChunkPos;
				for (int num19 = 0; num19 < this.tileArrays.Count; num19++)
				{
					StreamingTileArray streamingTileArray4 = this.tileArrays[num19];
					if (streamingTileArray4.pos.x == streamingTileArray3.pos.x + 1f && streamingTileArray4.pos.y == streamingTileArray3.pos.y + 1f)
					{
						streamingTileArray3.tileArrayNE = streamingTileArray4;
						streamingTileArray3.hasTileArrayNE = true;
						streamingTileArray4.tileArraySW = streamingTileArray3;
						streamingTileArray4.hasTileArraySW = true;
					}
					else if (streamingTileArray4.pos.x == streamingTileArray3.pos.x - 1f && streamingTileArray4.pos.y == streamingTileArray3.pos.y + 1f)
					{
						streamingTileArray3.tileArrayNW = streamingTileArray4;
						streamingTileArray3.hasTileArrayNW = true;
						streamingTileArray4.tileArraySE = streamingTileArray3;
						streamingTileArray4.hasTileArraySE = true;
					}
					else if (streamingTileArray4.pos.x == streamingTileArray3.pos.x + 1f && streamingTileArray4.pos.y == streamingTileArray3.pos.y - 1f)
					{
						streamingTileArray3.tileArraySE = streamingTileArray4;
						streamingTileArray3.hasTileArraySE = true;
						streamingTileArray4.tileArrayNW = streamingTileArray3;
						streamingTileArray4.hasTileArrayNW = true;
					}
					else if (streamingTileArray4.pos.x == streamingTileArray3.pos.x - 1f && streamingTileArray4.pos.y == streamingTileArray3.pos.y - 1f)
					{
						streamingTileArray3.tileArraySW = streamingTileArray4;
						streamingTileArray3.hasTileArraySW = true;
						streamingTileArray4.tileArrayNE = streamingTileArray3;
						streamingTileArray4.hasTileArrayNE = true;
					}
					else if (streamingTileArray4.pos.x == streamingTileArray3.pos.x + 1f && streamingTileArray4.pos.y == streamingTileArray3.pos.y)
					{
						streamingTileArray3.tileArrayE = streamingTileArray4;
						streamingTileArray3.hasTileArrayE = true;
						streamingTileArray4.tileArrayW = streamingTileArray3;
						streamingTileArray4.hasTileArrayW = true;
					}
					else if (streamingTileArray4.pos.x == streamingTileArray3.pos.x - 1f && streamingTileArray4.pos.y == streamingTileArray3.pos.y)
					{
						streamingTileArray3.tileArrayW = streamingTileArray4;
						streamingTileArray3.hasTileArrayW = true;
						streamingTileArray4.tileArrayE = streamingTileArray3;
						streamingTileArray4.hasTileArrayE = true;
					}
					else if (streamingTileArray4.pos.y == streamingTileArray3.pos.y + 1f && streamingTileArray4.pos.x == streamingTileArray3.pos.x)
					{
						streamingTileArray3.tileArrayN = streamingTileArray4;
						streamingTileArray3.hasTileArrayN = true;
						streamingTileArray4.tileArrayS = streamingTileArray3;
						streamingTileArray4.hasTileArrayS = true;
					}
					else if (streamingTileArray4.pos.y == streamingTileArray3.pos.y - 1f && streamingTileArray4.pos.x == streamingTileArray3.pos.x)
					{
						streamingTileArray3.tileArrayS = streamingTileArray4;
						streamingTileArray3.hasTileArrayS = true;
						streamingTileArray4.tileArrayN = streamingTileArray3;
						streamingTileArray4.hasTileArrayN = true;
					}
				}
				streamingTilemaps2.streamingTileArray = streamingTileArray3;
				streamingTileArray3.streamingTileMaps = streamingTilemaps2;
			}
		}
		for (int num20 = 0; num20 < myPlayfieldChunkReal.spawnerList.Count; num20++)
		{
			SpawnerBasic spawnerBasic10 = new SpawnerBasic();
			this.gc.readChunks.CopySpawnerData(myPlayfieldChunkReal.spawnerList[num20], spawnerBasic10);
			SpawnerBasic spawnerBasic11 = spawnerBasic10;
			GameController gameController = this.gc;
			num = gameController.spawnerCount;
			gameController.spawnerCount = num + 1;
			spawnerBasic11.spawnerID = num;
			this.gc.spawnerBasicList.Add(spawnerBasic10);
			this.spawnersBasic.Add(spawnerBasic10);
			spawnerBasic10.startingChunk = chunkID;
		}
		List<SpawnerBasic> wallList = new List<SpawnerBasic>();
		List<SpawnerBasic> floorList = new List<SpawnerBasic>();
		List<SpawnerBasic> otherSpawnerList = new List<SpawnerBasic>();
		List<SpawnerBasic> lightList = new List<SpawnerBasic>();
		for (int num21 = 0; num21 < this.spawnersBasic.Count; num21++)
		{
			SpawnerBasic spawnerBasic12 = this.spawnersBasic[num21];
			if (spawnerBasic12.spawnerType == "Wall")
			{
				wallList.Add(spawnerBasic12);
			}
			else if (spawnerBasic12.spawnerType == "Floor")
			{
				floorList.Add(spawnerBasic12);
			}
			else if (spawnerBasic12.spawnerType == "Light")
			{
				lightList.Add(spawnerBasic12);
			}
			else if (this.gc.serverPlayer)
			{
				if (spawnerBasic12.spawnerType != "Wall" && spawnerBasic12.spawnerType != "Floor" && spawnerBasic12.spawnerType != "Light")
				{
					otherSpawnerList.Add(spawnerBasic12);
				}
			}
			else if (spawnerBasic12.spawnerType == "Object" && this.gc.objectVars.objectVarDic.ContainsKey(spawnerBasic12.spawnerName) && this.gc.objectVars.objectVarDic[spawnerBasic12.spawnerName].simpleObject)
			{
				otherSpawnerList.Add(spawnerBasic12);
			}
		}
		this.spawnerListWalls = wallList;
		this.spawnerListFloors = floorList;
		this.spawnerListLights = lightList;
		global::UnityEngine.Random.InitState(randomSeedNum);
		for (int num22 = 0; num22 < wallList.Count; num22++)
		{
			SpawnerBasic spawnerBasic13 = wallList[num22];
			int num23 = global::UnityEngine.Random.Range(num22, wallList.Count);
			wallList[num22] = wallList[num23];
			wallList[num23] = spawnerBasic13;
		}
		for (int i = 0; i < wallList.Count; i = num + 1)
		{
			SpawnerBasic spawnerBasic14 = wallList[i];
			global::UnityEngine.Random.InitState(randomSeedNum + i);
			try
			{
				this.gc.basicSpawn.DetermineSpawnType(spawnerBasic14, myPlayfieldChunkReal);
			}
			catch
			{
				string text3 = "Break SpawnChunk 2: ";
				Vector2 vector = this.loadingChunk;
				Debug.LogError(text3 + vector.ToString());
				this.loadingChunk = new Vector2(-99999f, -99999f);
				this.curLoadingChunkID = -999999;
				if (this.loadChunkQueue.Count > 0)
				{
					this.loadChunkQueue.RemoveAt(0);
				}
				yield break;
			}
			this.spawnersBasic.Remove(spawnerBasic14);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			num = i;
		}
		global::UnityEngine.Random.InitState(randomSeedNum);
		for (int num24 = 0; num24 < floorList.Count; num24++)
		{
			SpawnerBasic spawnerBasic15 = floorList[num24];
			int num25 = global::UnityEngine.Random.Range(num24, floorList.Count);
			floorList[num24] = floorList[num25];
			floorList[num25] = spawnerBasic15;
		}
		for (int i = 0; i < floorList.Count; i = num + 1)
		{
			SpawnerBasic spawnerBasic16 = floorList[i];
			global::UnityEngine.Random.InitState(randomSeedNum + i);
			this.gc.basicSpawn.DetermineSpawnType(spawnerBasic16, myPlayfieldChunkReal);
			this.spawnersBasic.Remove(spawnerBasic16);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			num = i;
		}
		StreamingTileArray originalStreamingTileArray = streamingTileArray;
		int numChunks = 1;
		if (chunkShape == 5)
		{
			numChunks = 2;
		}
		else if (chunkShape == 6)
		{
			numChunks = 4;
		}
		global::UnityEngine.Random.InitState(randomSeedNum);
		for (int num26 = 0; num26 < otherSpawnerList.Count; num26++)
		{
			SpawnerBasic spawnerBasic17 = otherSpawnerList[num26];
			int num27 = global::UnityEngine.Random.Range(num26, otherSpawnerList.Count);
			otherSpawnerList[num26] = otherSpawnerList[num27];
			otherSpawnerList[num27] = spawnerBasic17;
		}
		this.spawnerListOther = otherSpawnerList;
		this.spawnerListOtherPositions.Clear();
		for (int num28 = 0; num28 < this.spawnerListOther.Count; num28++)
		{
			this.spawnerListOtherPositions.Add(new Vector2(this.spawnerListOther[num28].myPosX, this.spawnerListOther[num28].myPosY));
			if (chunkDirX == 1 && !this.spawnerListOther[num28].skipRotations)
			{
				this.spawnerListOtherPositions[num28] = new Vector2(-this.spawnerListOtherPositions[num28].x, this.spawnerListOtherPositions[num28].y);
			}
			if (chunkDirY == 1 && !this.spawnerListOther[num28].skipRotations)
			{
				this.spawnerListOtherPositions[num28] = new Vector2(this.spawnerListOtherPositions[num28].x, -this.spawnerListOtherPositions[num28].y);
			}
			if (chunkRotate == 1 && !this.spawnerListOther[num28].skipRotations)
			{
				this.spawnerListOtherPositions[num28] = new Vector2(-this.spawnerListOtherPositions[num28].y, this.spawnerListOtherPositions[num28].x);
			}
		}
		int num29 = worldChunkPosX;
		int num30 = worldChunkPosY;
		if (num29 < 0 || num30 < 0)
		{
			num29 = -Mathf.Abs(num29);
			num30 = Mathf.Abs(num30);
			this.streamingChunkObjectID = int.Parse(num29.ToString() + num30.ToString()) * 1000;
		}
		else if (num29 == 0 && num30 == 0)
		{
			this.streamingChunkObjectID = 100;
		}
		else
		{
			this.streamingChunkObjectID = int.Parse(num29.ToString() + num30.ToString()) * 1000;
		}
		List<WorldDataAgent> worldDataAgentsList = new List<WorldDataAgent>();
		List<Vector2> noSpawnPositions = new List<Vector2>();
		List<int> existingIDList = new List<int>();
		for (int num31 = 0; num31 < numChunks; num31++)
		{
			if (chunkShape == 5 || chunkShape == 6)
			{
				streamingTileArray = extraStreamingTileArraysCollection[num31];
			}
			worldDataAgentsList.Add(this.gc.saveLoadStreaming.GetChunkWorldDataAgent((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y));
			if (worldDataAgentsList[num31] != null)
			{
				WorldDataAgent worldDataAgent = worldDataAgentsList[num31];
				for (int num32 = 0; num32 < worldDataAgent.xList.Count; num32++)
				{
					if (worldDataAgent.wandererList[num32])
					{
						Vector2 vector5 = new Vector2(myPlayfieldChunkReal.transform.position.x + worldDataAgent.xList[num32], myPlayfieldChunkReal.transform.position.y + worldDataAgent.yList[num32]);
						if (worldDataAgent.agentNameList[num32] == "")
						{
							noSpawnPositions.Add(vector5);
							existingIDList.Add(worldDataAgent.streamingChunkObjectIDList[num32]);
						}
					}
				}
			}
		}
		Agent questTargetAgent = null;
		ObjectReal questTargetObject = null;
		Item questTargetItem = null;
		for (int i = 0; i < otherSpawnerList.Count; i = num + 1)
		{
			SpawnerBasic spawnerBasic18 = otherSpawnerList[i];
			global::UnityEngine.Random.InitState(randomSeedNum + i);
			this.spawningStreamingObjectReal = true;
			this.streamingChunkObjectID++;
			bool flag8 = true;
			bool flag9 = false;
			bool flag10 = false;
			bool flag11 = false;
			if (spawnerBasic18.spawnerType == "Agent")
			{
				int num33 = 0;
				while (num33 < this.gc.agentList.Count)
				{
					Agent agent = this.gc.agentList[num33];
					if (agent.streamingChunkObjectID == this.streamingChunkObjectID)
					{
						if (agent.fakeStreaming)
						{
							questTargetAgent = agent;
							flag9 = true;
							Debug.LogError("DESTROY OLD AGENT");
							break;
						}
						flag8 = false;
						agent.fakeNotActiveStreaming = false;
						agent.startingChunk = spawnerBasic18.startingChunk;
						agent.curChunk = spawnerBasic18.startingChunk;
						agent.startingChunkReal = myPlayfieldChunkReal;
						agent.startingSector = myPlayfieldChunkReal.sector;
						agent.interests.Clear();
						agent.interest = null;
						agent.patrolPointInterests.Clear();
						agent.patrolNum = 0;
						agent.curPatrolPoint = 0;
						agent.patrolPointInterest = null;
						agent.relationships.SetupInterests();
						break;
					}
					else
					{
						num33++;
					}
				}
				for (int num34 = 0; num34 < existingIDList.Count; num34++)
				{
					if (existingIDList[num34] == this.streamingChunkObjectID)
					{
						flag8 = false;
						break;
					}
				}
			}
			else if (spawnerBasic18.spawnerType == "Object")
			{
				int num35 = 0;
				while (num35 < this.gc.objectRealListWithDestroyed.Count)
				{
					ObjectReal objectReal = this.gc.objectRealListWithDestroyed[num35];
					if (objectReal.streamingChunkObjectID == this.streamingChunkObjectID)
					{
						if (objectReal.fakeStreaming)
						{
							questTargetObject = objectReal;
							flag10 = true;
							Debug.LogError("DESTROY OLD OBJECT");
							break;
						}
						flag8 = false;
						objectReal.startingChunk = spawnerBasic18.startingChunk;
						objectReal.startingChunkReal = myPlayfieldChunkReal;
						objectReal.startingSector = myPlayfieldChunkReal.sector;
						break;
					}
					else
					{
						num35++;
					}
				}
			}
			else if (spawnerBasic18.spawnerType == "Item")
			{
				int num36 = 0;
				while (num36 < this.gc.itemList.Count)
				{
					Item item = this.gc.itemList[num36];
					if (item.streamingChunkObjectID == this.streamingChunkObjectID)
					{
						if (item.fakeStreaming)
						{
							questTargetItem = item;
							flag11 = true;
							Debug.LogError("DESTROY OLD ITEM");
							break;
						}
						flag8 = false;
						item.startingChunk = spawnerBasic18.startingChunk;
						item.startingChunkReal = myPlayfieldChunkReal;
						item.startingSector = myPlayfieldChunkReal.sector;
						break;
					}
					else
					{
						num36++;
					}
				}
			}
			if (flag8)
			{
				this.gc.basicSpawn.DetermineSpawnType(spawnerBasic18, myPlayfieldChunkReal);
				if (flag9 && questTargetAgent != null)
				{
					for (int num37 = 0; num37 < this.gc.agentList.Count; num37++)
					{
						Agent agent2 = this.gc.agentList[num37];
						if (agent2.streamingChunkObjectID == this.streamingChunkObjectID && !agent2.fakeStreaming)
						{
							for (int num38 = 0; num38 < this.gc.quests.mainQuestList.Count; num38++)
							{
								Quest quest = this.gc.quests.mainQuestList[num38];
								this.QuestObjectStreamingSwap(quest, questTargetAgent, agent2);
							}
						}
					}
					questTargetAgent.questObjectMarker = null;
					if (this.gc.multiplayerMode)
					{
						this.gc.poolsScene.RemoveObjectLateGeneral(questTargetAgent);
					}
					else
					{
						questTargetAgent.DestroyMe();
					}
				}
				if (flag10 && questTargetObject != null)
				{
					for (int num39 = 0; num39 < this.gc.objectRealListWithDestroyed.Count; num39++)
					{
						ObjectReal objectReal2 = this.gc.objectRealListWithDestroyed[num39];
						if (objectReal2.streamingChunkObjectID == this.streamingChunkObjectID && !objectReal2.fakeStreaming)
						{
							for (int num40 = 0; num40 < this.gc.quests.mainQuestList.Count; num40++)
							{
								Quest quest2 = this.gc.quests.mainQuestList[num40];
								this.QuestObjectStreamingSwap(quest2, questTargetObject, objectReal2);
							}
						}
					}
					questTargetObject.questObjectMarker = null;
					if (this.gc.multiplayerMode)
					{
						this.gc.poolsScene.RemoveObjectLateGeneral(questTargetObject);
					}
					else
					{
						questTargetObject.RemoveMe();
					}
				}
				if (flag11 && questTargetItem != null)
				{
					for (int num41 = 0; num41 < this.gc.itemList.Count; num41++)
					{
						Item item2 = this.gc.itemList[num41];
						if (item2.streamingChunkObjectID == this.streamingChunkObjectID && !item2.fakeStreaming)
						{
							for (int num42 = 0; num42 < this.gc.quests.mainQuestList.Count; num42++)
							{
								Quest quest3 = this.gc.quests.mainQuestList[num42];
								this.QuestObjectStreamingSwap(quest3, questTargetItem, item2);
							}
						}
					}
					questTargetItem.questObjectMarker = null;
					if (this.gc.multiplayerMode)
					{
						this.gc.poolsScene.RemoveObjectLateGeneral(questTargetItem);
					}
					else
					{
						questTargetItem.DestroyMe();
					}
				}
				questTargetAgent = null;
				questTargetObject = null;
				questTargetItem = null;
			}
			this.spawningStreamingObjectReal = false;
			this.spawnersBasic.Remove(spawnerBasic18);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			num = i;
		}
		yield return null;
		for (int i = 0; i < this.gc.poolsScene.streamingChunkObjectRealList.Count; i = num + 1)
		{
			if (i == this.gc.poolsScene.streamingChunkObjectRealList.Count / 2)
			{
				yield return null;
			}
			if (this.gc.poolsScene.streamingChunkObjectRealList[i].graphUpdateScene != null && this.gc.poolsScene.streamingChunkObjectRealList[i].graphUpdateScene.enabled)
			{
				this.gc.poolsScene.streamingChunkObjectRealList[i].graphUpdateScene.Apply();
			}
			num = i;
		}
		this.gc.poolsScene.streamingChunkObjectRealList.Clear();
		this.settingUpTiles = true;
		for (int num43 = 0; num43 < numChunks; num43++)
		{
			if (chunkShape == 5 || chunkShape == 6)
			{
				streamingTileArray = extraStreamingTileArraysCollection[num43];
				this.curStreamingTilemaps = extraStreamingTilemapsCollection[num43];
				this.gc.tileInfo.tileArray = streamingTileArray.tileArray;
			}
			WorldDataItem chunkWorldDataItem = this.gc.saveLoadStreaming.GetChunkWorldDataItem((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y);
			if (chunkWorldDataItem != null)
			{
				for (int num44 = 0; num44 < chunkWorldDataItem.xList.Count; num44++)
				{
					bool flag12 = false;
					for (int num45 = 0; num45 < this.gc.itemList.Count; num45++)
					{
						Item item3 = this.gc.itemList[num45];
						if (item3.streamingChunkObjectID == chunkWorldDataItem.streamingChunkObjectIDList[num44])
						{
							flag12 = true;
							item3.startingChunk = myPlayfieldChunkReal.chunkID;
							item3.startingChunkReal = myPlayfieldChunkReal;
							item3.startingSector = myPlayfieldChunkReal.sector;
							break;
						}
					}
					if (!flag12)
					{
						InvItem invItem = new InvItem();
						invItem.invItemName = chunkWorldDataItem.itemNameList[num44];
						invItem.invItemCount = chunkWorldDataItem.itemCountList[num44];
						invItem.SetupDetails(false);
						Vector2 vector6 = new Vector2(myPlayfieldChunkReal.transform.position.x + chunkWorldDataItem.xList[num44], myPlayfieldChunkReal.transform.position.y + chunkWorldDataItem.yList[num44]);
						this.gc.spawnerMain.SpawnItem(vector6, invItem, false, null, false).streamingChunkObjectID = chunkWorldDataItem.streamingChunkObjectIDList[num44];
					}
				}
			}
			WorldDataWall chunkWorldDataWall = this.gc.saveLoadStreaming.GetChunkWorldDataWall((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y);
			if (chunkWorldDataWall != null)
			{
				for (int num46 = 0; num46 < chunkWorldDataWall.xList.Count; num46++)
				{
					if (!chunkWorldDataWall.destroyedList[num46] && chunkWorldDataWall.wallTypeList[num46] != wallMaterialType.None)
					{
						TileData tileData = streamingTileArray.tileArray[chunkWorldDataWall.xList[num46], chunkWorldDataWall.yList[num46]];
						tileData.wallMaterial = chunkWorldDataWall.wallTypeList[num46];
						if (tileData.wallMaterial == wallMaterialType.Normal)
						{
							this.curStreamingTilemaps.tilemapWalls.SetTile(chunkWorldDataWall.xList[num46], chunkWorldDataWall.yList[num46], 0, 0);
							tileData.wallMaterialOffset = 0;
							tileData.wallMaterialOffsetTop = 0;
						}
					}
				}
			}
			WorldDataFloor chunkWorldDataFloor = this.gc.saveLoadStreaming.GetChunkWorldDataFloor((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y);
			if (chunkWorldDataFloor != null)
			{
				for (int num47 = 0; num47 < chunkWorldDataFloor.xList.Count; num47++)
				{
					if (!chunkWorldDataFloor.destroyedList[num47] && chunkWorldDataFloor.floorTypeList[num47] != floorMaterialType.None)
					{
						TileData tileData2 = streamingTileArray.tileArray[chunkWorldDataFloor.xList[num47], chunkWorldDataFloor.yList[num47]];
						tileData2.floorMaterial = chunkWorldDataFloor.floorTypeList[num47];
						if (tileData2.floorMaterial == floorMaterialType.Normal)
						{
							this.curStreamingTilemaps.tilemapFloors.SetTile(chunkWorldDataFloor.xList[num47], chunkWorldDataFloor.yList[num47], 0, 1);
							tileData2.floorMaterialOffset = 110;
						}
					}
				}
			}
			if (this.gc.serverPlayer)
			{
				WorldDataObject chunkWorldDataObject = this.gc.saveLoadStreaming.GetChunkWorldDataObject((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y);
				if (chunkWorldDataObject != null)
				{
					for (int num48 = 0; num48 < chunkWorldDataObject.xList.Count; num48++)
					{
						if (chunkWorldDataObject.playerAddedList[num48] && !chunkWorldDataObject.destroyedList[num48])
						{
							Vector2 vector7 = new Vector2(myPlayfieldChunkReal.transform.position.x + chunkWorldDataObject.xList[num48], myPlayfieldChunkReal.transform.position.y + chunkWorldDataObject.yList[num48]);
							this.gc.tileInfo.GetTileData(vector7);
							string text4 = chunkWorldDataObject.objectNameList[num48];
							GameObject gameObject4 = this.gr.objectPrefabDic[text4];
							ObjectReal objectReal3 = this.gc.spawnerMain.spawnObjectReal(vector7, text4, chunkWorldDataObject, num48);
							objectReal3.streamingModified = true;
							this.objectsInChunkList.Add(objectReal3);
							string text5 = "SPAWN: ";
							ObjectReal objectReal4 = objectReal3;
							Debug.LogError(text5 + ((objectReal4 != null) ? objectReal4.ToString() : null));
						}
					}
				}
			}
			global::UnityEngine.Random.InitState(randomSeedNum);
			this.gc.tileInfo.lastStreamingTileArray = streamingTileArray;
			this.gc.tileInfo.SetupWallTiles(true, streamingTileArray);
			this.gc.tileInfo.SetupFloorTiles(true, streamingTileArray);
			for (int num49 = 0; num49 < this.curBarsList.Count; num49++)
			{
				this.specificBarsList[num43].Add(this.curBarsList[num49]);
			}
			for (int num50 = 0; num50 < this.curBarbedWireList.Count; num50++)
			{
				this.specificBarbedWireList[num43].Add(this.curBarbedWireList[num50]);
			}
			this.curBarsList.Clear();
			this.curBarbedWireList.Clear();
			if (this.curStreamingTilemaps.tilemapsW != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsW;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArrayW.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				for (int num51 = 0; num51 < this.chunkSizeYextended; num51++)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(this.chunkSizeXextended - 1, num51, 0, -1);
				}
				for (int num52 = 0; num52 < this.chunkSizeY; num52++)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[this.chunkSizeX - 1, num52].wallMaterial != wallMaterialType.None)
					{
						this.gc.tileInfo.SetupWallTile(this.chunkSizeX - 1, num52, true);
					}
				}
				for (int num53 = 0; num53 < this.chunkSizeYextended; num53++)
				{
					if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(1, num53, 0) != -1)
					{
						this.curStreamingTilemaps.tilemapShadows.SetTile(this.chunkSizeXextended - 1, num53, 0, -1);
					}
				}
			}
			this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
			if (this.curStreamingTilemaps.tilemapsE != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsE;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArrayE.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				for (int num54 = 0; num54 < this.chunkSizeY; num54++)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[0, num54].wallMaterial != wallMaterialType.None)
					{
						this.gc.tileInfo.SetupWallTile(0, num54, true);
					}
				}
				for (int num55 = 0; num55 < this.chunkSizeYextended; num55++)
				{
					if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(this.chunkSizeXextended - 1, num55, 0) != -1)
					{
						this.curStreamingTilemaps.tilemapShadows.SetTile(1, num55, 0, -1);
					}
				}
			}
			this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
			if (this.curStreamingTilemaps.tilemapsS != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsS;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArrayS.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				for (int num56 = 0; num56 < this.chunkSizeXextended; num56++)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(num56, this.chunkSizeYextended - 1, 0, -1);
				}
				for (int num57 = 0; num57 < this.chunkSizeX; num57++)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[num57, this.chunkSizeY - 1].wallMaterial != wallMaterialType.None)
					{
						this.gc.tileInfo.SetupWallTile(num57, this.chunkSizeY - 1, true);
					}
				}
				for (int num58 = 0; num58 < this.chunkSizeXextended; num58++)
				{
					if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(num58, 1, 0) != -1)
					{
						this.curStreamingTilemaps.tilemapShadows.SetTile(num58, this.chunkSizeYextended - 1, 0, -1);
					}
				}
			}
			this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
			if (this.curStreamingTilemaps.tilemapsN != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsN;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArrayN.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				for (int num59 = 0; num59 < this.chunkSizeX; num59++)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[num59, 0].wallMaterial != wallMaterialType.None)
					{
						if (this.curStreamingTilemaps.streamingTileArray.tileArray[num59, 0].wallCollider != null)
						{
							this.curStreamingTilemaps.streamingTileArray.tileArray[num59, 0].wallCollider.transform.Find("LightObstacle").transform.localPosition = new Vector2(0f, 0.56f);
						}
						this.gc.tileInfo.SetupWallTile(num59, 0, true);
					}
				}
				for (int num60 = 0; num60 < this.chunkSizeXextended; num60++)
				{
					if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(num60, this.chunkSizeYextended - 1, 0) != -1)
					{
						this.curStreamingTilemaps.tilemapShadows.SetTile(num60, 1, 0, -1);
					}
				}
			}
			this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
			if (this.curStreamingTilemaps.tilemapsSW != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsSW;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArraySW.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				if (this.curStreamingTilemaps.streamingTileArray.tileArray[this.chunkSizeX - 1, this.chunkSizeY - 1].wallMaterial != wallMaterialType.None)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[this.chunkSizeX - 1, this.chunkSizeY - 1].wallCollider != null)
					{
						this.curStreamingTilemaps.streamingTileArray.tileArray[this.chunkSizeX - 1, this.chunkSizeY - 1].wallCollider.transform.Find("LightObstacle").transform.localPosition = new Vector2(0f, 0.56f);
					}
					this.gc.tileInfo.SetupWallTile(this.chunkSizeX - 1, this.chunkSizeY - 1, true);
				}
				if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(this.chunkSizeXextended - 1, this.chunkSizeYextended - 1, 0) != -1)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(this.chunkSizeXextended - 1, this.chunkSizeYextended - 1, 0, -1);
				}
			}
			this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
			if (this.curStreamingTilemaps.tilemapsSE != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsSE;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArraySE.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				if (this.curStreamingTilemaps.streamingTileArray.tileArray[0, this.chunkSizeY - 1].wallMaterial != wallMaterialType.None)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[0, this.chunkSizeY - 1].wallCollider != null)
					{
						this.curStreamingTilemaps.streamingTileArray.tileArray[0, this.chunkSizeY - 1].wallCollider.transform.Find("LightObstacle").transform.localPosition = new Vector2(0f, 0.56f);
					}
					this.gc.tileInfo.SetupWallTile(0, this.chunkSizeY - 1, true);
				}
				if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(0, this.chunkSizeYextended - 1, 0) != -1)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(0, this.chunkSizeYextended - 1, 0, -1);
				}
			}
			this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
			if (this.curStreamingTilemaps.tilemapsNW != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsNW;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArrayNW.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				if (this.curStreamingTilemaps.streamingTileArray.tileArray[this.chunkSizeX - 1, 0].wallMaterial != wallMaterialType.None)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[this.chunkSizeX - 1, 0].wallCollider != null)
					{
						this.curStreamingTilemaps.streamingTileArray.tileArray[this.chunkSizeX - 1, 0].wallCollider.transform.Find("LightObstacle").transform.localPosition = new Vector2(0f, 0.56f);
					}
					this.gc.tileInfo.SetupWallTile(this.chunkSizeX - 1, 0, true);
				}
				if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(this.chunkSizeXextended - 1, 0, 0) != -1)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(this.chunkSizeXextended - 1, 0, 0, -1);
				}
			}
			this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
			if (this.curStreamingTilemaps.tilemapsNE != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsNE;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArrayNE.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				if (this.curStreamingTilemaps.streamingTileArray.tileArray[0, 0].wallMaterial != wallMaterialType.None)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[0, 0].wallCollider != null)
					{
						this.curStreamingTilemaps.streamingTileArray.tileArray[0, 0].wallCollider.transform.Find("LightObstacle").transform.localPosition = new Vector2(0f, 0.56f);
					}
					this.gc.tileInfo.SetupWallTile(0, 0, true);
				}
				if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(0, 0, 0) != -1)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(0, 0, 0, -1);
				}
			}
		}
		this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
		this.gc.tileInfo.tileArray = streamingTileArray.tileArray;
		for (int i = 0; i < numChunks; i = num + 1)
		{
			if (chunkShape == 5 || chunkShape == 6)
			{
				streamingTileArray = extraStreamingTileArraysCollection[i];
				this.curStreamingTilemaps = extraStreamingTilemapsCollection[i];
				this.gc.tileInfo.tileArray = streamingTileArray.tileArray;
			}
			for (int j = 0; j < this.specificBarsList[i].Count; j = num + 1)
			{
				global::UnityEngine.Random.InitState(randomSeedNum + j);
				int num61 = (int)this.specificBarsList[i][j].x;
				int num62 = (int)this.specificBarsList[i][j].y;
				Vector2 vector8 = this.curStreamingTilemaps.tilemapWalls.GetTilePosition(num61, num62);
				Vector2 vector9 = new Vector2(vector8.x + 0.32f, vector8.y + 0.32f);
				this.SetupWallAsObject("Bars", num61, num62, myPlayfieldChunkReal, vector9, streamingTileArray);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				num = j;
			}
			this.specificBarsList[i].Clear();
			for (int j = 0; j < this.specificBarbedWireList[i].Count; j = num + 1)
			{
				global::UnityEngine.Random.InitState(randomSeedNum + j);
				int num63 = (int)this.specificBarbedWireList[i][j].x;
				int num64 = (int)this.specificBarbedWireList[i][j].y;
				Vector2 vector10 = this.curStreamingTilemaps.tilemapWalls.GetTilePosition(num63, num64);
				Vector2 vector11 = new Vector2(vector10.x + 0.32f, vector10.y + 0.32f);
				this.SetupWallAsObject("BarbedWire", num63, num64, myPlayfieldChunkReal, vector11, streamingTileArray);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				num = j;
			}
			this.specificBarbedWireList[i].Clear();
			num = i;
		}
		this.barsList.Clear();
		this.barbedWireList.Clear();
		this.settingUpTiles = false;
		if (numChunks == 1)
		{
			for (int i = 0; i < this.gc.tileInfo.tileArray.GetLength(0); i = num + 1)
			{
				for (int j = 0; j < this.gc.tileInfo.tileArray.GetLength(1); j = num + 1)
				{
					this.gc.tileInfo.tileArray = originalStreamingTileArray.tileArray;
					this.gc.tileInfo.tilemapWalls = this.curStreamingTilemaps.tilemapWalls;
					this.SetChunkSizesStandard();
					TileData tileData3 = this.gc.tileInfo.tileArray[i, j];
					this.gc.tileInfo.BuildWallObject(tileData3, streamingTileArray, true);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					num = j;
				}
				num = i;
			}
		}
		else
		{
			for (int i = 0; i < numChunks; i = num + 1)
			{
				for (int j = 0; j < this.gc.tileInfo.tileArray.GetLength(0); j = num + 1)
				{
					for (int k = 0; k < this.gc.tileInfo.tileArray.GetLength(1); k = num + 1)
					{
						this.curStreamingTilemaps = extraStreamingTilemapsCollection[i];
						this.gc.tileInfo.tileArray = extraStreamingTileArraysCollection[i].tileArray;
						this.gc.tileInfo.tilemapWalls = this.curStreamingTilemaps.tilemapWalls;
						this.SetChunkSizesStandard();
						TileData tileData4 = this.gc.tileInfo.tileArray[j, k];
						this.gc.tileInfo.BuildWallObject(tileData4, extraStreamingTileArraysCollection[i], true);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
						num = k;
					}
					num = j;
				}
				num = i;
			}
		}
		for (int i = 0; i < this.gc.poolsScene.streamingChunkWallList.Count; i = num + 1)
		{
			if (i == this.gc.poolsScene.streamingChunkWallList.Count / 2)
			{
				yield return null;
			}
			this.gc.poolsScene.streamingChunkWallList[i].GetComponent<GraphUpdateScene>().Apply();
			num = i;
		}
		this.gc.poolsScene.streamingChunkWallList.Clear();
		global::UnityEngine.Random.InitState(randomSeedNum);
		for (int num65 = 0; num65 < lightList.Count; num65++)
		{
			SpawnerBasic spawnerBasic19 = lightList[num65];
			int num66 = global::UnityEngine.Random.Range(num65, lightList.Count);
			lightList[num65] = lightList[num66];
			lightList[num66] = spawnerBasic19;
		}
		for (int i = 0; i < lightList.Count; i = num + 1)
		{
			SpawnerBasic spawnerBasic20 = lightList[i];
			global::UnityEngine.Random.InitState(randomSeedNum + i);
			this.gc.basicSpawn.DetermineSpawnType(spawnerBasic20, myPlayfieldChunkReal);
			this.spawnersBasic.Remove(spawnerBasic20);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			num = i;
		}
		if (this.gc.serverPlayer)
		{
			this.gc.tileInfo.DeterminePrivateProperty(chunkID);
			this.gc.tileInfo.DeterminePrisons(chunkID);
		}
		yield return null;
		this.spawningScatteredObjects = true;
		global::UnityEngine.Random.InitState(randomSeedNum);
		List<ObjectReal> scatteredObjects = new List<ObjectReal>();
		int sizeMod = 1;
		if (chunkShape == 5)
		{
			sizeMod = 2;
		}
		else if (chunkShape == 6)
		{
			sizeMod = 4;
		}
		if (this.gc.serverPlayer && true)
		{
			int i = global::UnityEngine.Random.Range(2 * sizeMod, 4 * sizeMod);
			List<int> spawnedInChunks = new List<int>();
			for (int j = 0; j < i; j = num + 1)
			{
				Vector2 vector12 = Vector2.zero;
				vector12 = this.gc.tileInfo.FindRandLocationWithinChunk(myNewPos, chunkShape, chunkRotate, 2f);
				if (vector12 != Vector2.zero)
				{
					TileData tileData5 = this.gc.tileInfo.GetTileData(vector12);
					int num67 = 0;
					for (int num68 = 0; num68 < spawnedInChunks.Count; num68++)
					{
						if (spawnedInChunks[num68] == tileData5.chunkID)
						{
							num67++;
						}
					}
					if (num67 >= 3)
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
				}
				if (vector12 != Vector2.zero)
				{
					ObjectReal objectReal5 = this.gc.spawnerMain.spawnObjectReal(vector12, null, "FlamingBarrel");
					TileData tileData6 = this.gc.tileInfo.GetTileData(vector12);
					spawnedInChunks.Add(tileData6.chunkID);
					scatteredObjects.Add(objectReal5);
					this.objectsInChunkList.Add(objectReal5);
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(randomSeedNum + j);
				num = j;
			}
			spawnedInChunks = null;
		}
		bool flag13 = true;
		int randomCount = 0;
		if (flag13)
		{
			int i = global::UnityEngine.Random.Range(sizeMod, 3 * sizeMod);
			List<int> spawnedInChunks = new List<int>();
			for (int j = 0; j < i; j = num + 1)
			{
				Vector2 vector13 = Vector2.zero;
				vector13 = this.gc.tileInfo.FindRandLocationNearWallWithinChunk(myNewPos, chunkShape, chunkRotate, 0.64f);
				if (vector13 != Vector2.zero)
				{
					TileData tileData7 = this.gc.tileInfo.GetTileData(vector13);
					if (this.gc.tileInfo.GetTileData(new Vector2(vector13.x, vector13.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector13.x + 0.64f, vector13.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector13.x, vector13.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector13.x - 0.64f, vector13.y)).owner == 0)
					{
						vector13 = Vector2.zero;
					}
					if (!this.gc.tileInfo.IsOverlapping(new Vector2(vector13.x, vector13.y + 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector13.x, vector13.y - 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector13.x + 0.64f, vector13.y), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector13.x - 0.64f, vector13.y), "Wall"))
					{
						vector13 = Vector2.zero;
					}
					if (this.gc.tileInfo.IsOverlapping(vector13, "ObjectRealSprite", 0.64f))
					{
						vector13 = Vector2.zero;
					}
					if (spawnedInChunks.Contains(tileData7.chunkID))
					{
						vector13 = Vector2.zero;
					}
					if (this.gc.tileInfo.DestroyIfBetweenWalls(vector13))
					{
						vector13 = Vector2.zero;
					}
				}
				if (vector13 != Vector2.zero)
				{
					vector13 = this.ShiftTowardWalls("TrashCan", vector13);
					ObjectReal objectReal6 = this.gc.spawnerMain.spawnObjectReal(vector13, null, "TrashCan");
					TileData tileData8 = this.gc.tileInfo.GetTileData(vector13);
					spawnedInChunks.Add(tileData8.chunkID);
					scatteredObjects.Add(objectReal6);
					this.objectsInChunkList.Add(objectReal6);
					bool flag14 = false;
					global::UnityEngine.Random.InitState(randomSeedNum + j + ++randomCount);
					if (j < i - 1 && this.gc.percentChance(25) && flag14)
					{
						string text6 = "";
						Vector2 zero = Vector2.zero;
						Vector2 zero2 = Vector2.zero;
						if (this.gc.tileInfo.GetTileData(new Vector2(vector13.x, vector13.y + 0.64f)).wallMaterial != wallMaterialType.None)
						{
							zero = new Vector2(vector13.x + 1.28f, vector13.y);
							zero2 = new Vector2(vector13.x - 1.28f, vector13.y);
							text6 = "N";
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(vector13.x, vector13.y - 0.64f)).wallMaterial != wallMaterialType.None)
						{
							zero = new Vector2(vector13.x + 1.28f, vector13.y);
							zero2 = new Vector2(vector13.x - 1.28f, vector13.y);
							text6 = "S";
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(vector13.x + 0.64f, vector13.y)).wallMaterial != wallMaterialType.None)
						{
							zero = new Vector2(vector13.x, vector13.y + 1.28f);
							zero2 = new Vector2(vector13.x, vector13.y - 1.28f);
							text6 = "E";
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(vector13.x - 0.64f, vector13.y)).wallMaterial != wallMaterialType.None)
						{
							zero = new Vector2(vector13.x, vector13.y + 1.28f);
							zero2 = new Vector2(vector13.x, vector13.y - 1.28f);
							text6 = "W";
						}
						this.gc.tileInfo.GetTileData(zero);
						bool flag15 = true;
						if ((this.gc.tileInfo.GetTileData(new Vector2(zero.x, zero.y + 0.64f)).wallMaterial == wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x, zero.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x + 0.64f, zero.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x - 0.64f, zero.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x + 0.64f, zero.y)).wallMaterial == wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x - 0.64f, zero.y)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x - 0.64f, zero.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x - 0.64f, zero.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x, zero.y - 0.64f)).wallMaterial == wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x, zero.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x + 0.64f, zero.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x - 0.64f, zero.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x - 0.64f, zero.y)).wallMaterial == wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x + 0.64f, zero.y)).wallMaterial != wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x + 0.64f, zero.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero.x + 0.64f, zero.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "W"))
						{
							flag15 = false;
						}
						if (this.gc.tileInfo.IsOverlapping(zero, "Anything"))
						{
							flag15 = false;
						}
						if (this.gc.tileInfo.IsOverlapping(zero, "ObjectRealSprite", 0.64f))
						{
							flag15 = false;
						}
						if (flag15 && zero != Vector2.zero)
						{
							ObjectReal objectReal7 = this.gc.spawnerMain.spawnObjectReal(zero, null, "TrashCan");
							scatteredObjects.Add(objectReal6);
							this.objectsInChunkList.Add(objectReal7);
							objectReal7.ShiftTowardWalls();
							num = j;
							j = num + 1;
						}
						else
						{
							this.gc.tileInfo.GetTileData(zero2);
							flag15 = true;
							if ((this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial == wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "N") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial == wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "E") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y - 0.64f)).wallMaterial == wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "S") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x - 0.64f, zero2.y)).wallMaterial == wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y)).wallMaterial != wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y + 0.64f)).wallMaterial != wallMaterialType.None && text6 == "W") || (this.gc.tileInfo.GetTileData(new Vector2(zero2.x + 0.64f, zero2.y - 0.64f)).wallMaterial != wallMaterialType.None && text6 == "W"))
							{
								flag15 = false;
							}
							if (this.gc.tileInfo.IsOverlapping(zero2, "Anything"))
							{
								flag15 = false;
							}
							if (this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite", 0.64f))
							{
								flag15 = false;
							}
							if (flag15 && zero2 != Vector2.zero)
							{
								ObjectReal objectReal8 = this.gc.spawnerMain.spawnObjectReal(zero2, null, "TrashCan");
								scatteredObjects.Add(objectReal6);
								this.objectsInChunkList.Add(objectReal8);
								objectReal8.ShiftTowardWalls();
								num = j;
								j = num + 1;
							}
						}
					}
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(randomSeedNum + j);
				num = j;
			}
			spawnedInChunks = null;
		}
		for (int i = 0; i < scatteredObjects.Count; i = num + 1)
		{
			if (i == scatteredObjects.Count / 2)
			{
				yield return null;
			}
			if (scatteredObjects[i].graphUpdateScene != null && scatteredObjects[i].graphUpdateScene.enabled)
			{
				scatteredObjects[i].graphUpdateScene.Apply();
			}
			num = i;
		}
		global::UnityEngine.Random.InitState(randomSeedNum);
		int num79;
		if (this.gc.serverPlayer)
		{
			List<int> spawnedInChunks = new List<int>();
			List<int> removeWanderers2 = new List<int>();
			List<int> removeWanderers3 = new List<int>();
			List<int> removeWanderers4 = new List<int>();
			for (int num69 = 0; num69 < numChunks; num69++)
			{
				if (chunkShape == 5 || chunkShape == 6)
				{
					streamingTileArray = extraStreamingTileArraysCollection[num69];
				}
				if (worldDataAgentsList[num69] != null)
				{
					WorldDataAgent worldDataAgent2 = worldDataAgentsList[num69];
					for (int num70 = 0; num70 < worldDataAgent2.xList.Count; num70++)
					{
						if (worldDataAgent2.wandererList[num70])
						{
							Vector2 vector14 = new Vector2(myPlayfieldChunkReal.transform.position.x + worldDataAgent2.xList[num70], myPlayfieldChunkReal.transform.position.y + worldDataAgent2.yList[num70]);
							if (worldDataAgent2.agentNameList[num70] != "")
							{
								this.gc.tileInfo.GetTileData(vector14);
								string text7 = worldDataAgent2.agentNameList[num70];
								Agent agent3 = this.gc.spawnerMain.SpawnAgent(vector14, text7, worldDataAgent2, num70);
								agent3.SetDefaultGoal("Idle");
								agent3.streamingModified = true;
								agent3.startingChunkWander = chunkID;
								agent3.startingChunkWanderReal = myPlayfieldChunkReal;
								this.agentsInChunkList.Add(agent3);
								if (num69 == 0)
								{
									spawnedInChunks.Add(num70);
								}
								else if (num69 == 1)
								{
									removeWanderers2.Add(num70);
								}
								else if (num69 == 2)
								{
									removeWanderers3.Add(num70);
								}
								else if (num69 == 3)
								{
									removeWanderers4.Add(num70);
								}
								string[] array = new string[12];
								array[0] = "SPAWN: ";
								int num71 = 1;
								Agent agent4 = agent3;
								array[num71] = ((agent4 != null) ? agent4.ToString() : null);
								array[2] = " - ";
								int num72 = 3;
								Vector2 vector = vector14;
								array[num72] = vector.ToString();
								array[4] = " - ";
								array[5] = myPlayfieldChunkReal.transform.position.ToString();
								array[6] = " - ";
								array[7] = worldDataAgent2.xList[num70].ToString();
								array[8] = ",";
								array[9] = worldDataAgent2.yList[num70].ToString();
								array[10] = " - ";
								array[11] = agent3.streamingChunkObjectID.ToString();
								Debug.Log(string.Concat(array));
							}
						}
					}
				}
			}
			if (!this.curWorldChunk.spawnedOnce && true)
			{
				int i = global::UnityEngine.Random.Range(sizeMod, 2 * sizeMod);
				for (int j = 0; j < i; j = num + 1)
				{
					Vector2 vector15 = Vector2.zero;
					int num73 = 0;
					do
					{
						vector15 = this.gc.tileInfo.FindRandLocationWithinChunk(myNewPos, chunkShape, chunkRotate, 0.64f);
						num73++;
					}
					while (vector15 == Vector2.zero && num73 < 3);
					if (vector15 != Vector2.zero)
					{
						this.streamingChunkObjectID++;
						bool flag16 = false;
						for (int num74 = 0; num74 < this.gc.agentList.Count; num74++)
						{
							if (this.gc.agentList[num74].streamingChunkObjectID == this.streamingChunkObjectID)
							{
								flag16 = true;
								break;
							}
						}
						if (!flag16)
						{
							for (int num75 = 0; num75 < noSpawnPositions.Count; num75++)
							{
								if (vector15 == noSpawnPositions[num75])
								{
									flag16 = true;
									break;
								}
							}
						}
						if (!flag16)
						{
							Agent agent5 = this.gc.spawnerMain.SpawnAgent(vector15, null, "Hobo", 0, this.streamingChunkObjectID);
							agent5.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
							agent5.startingChunkWander = chunkID;
							agent5.startingChunkWanderReal = myPlayfieldChunkReal;
							agent5.SetDefaultGoal("Idle");
							this.agentsInChunkList.Add(agent5);
							string text8 = "SPAWNWANDERER: ";
							Agent agent6 = agent5;
							Debug.Log(text8 + ((agent6 != null) ? agent6.ToString() : null) + " - " + myPlayfieldChunkReal.transform.position.ToString());
						}
					}
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					global::UnityEngine.Random.InitState(randomSeedNum + j);
					num = j;
				}
			}
			for (int num76 = 0; num76 < numChunks; num76++)
			{
				if (chunkShape == 5 || chunkShape == 6)
				{
					streamingTileArray = extraStreamingTileArraysCollection[num76];
				}
				List<int> list3 = new List<int>();
				if (num76 == 0)
				{
					list3 = spawnedInChunks;
				}
				else if (num76 == 1)
				{
					list3 = removeWanderers2;
				}
				else if (num76 == 2)
				{
					list3 = removeWanderers3;
				}
				else if (num76 == 3)
				{
					list3 = removeWanderers4;
				}
				for (int num77 = 0; num77 < list3.Count; num77++)
				{
					this.gc.saveLoadStreaming.RemoveAgent(worldDataAgentsList[num76], list3[num77]);
					for (int num78 = 0; num78 < list3.Count; num78++)
					{
						List<int> list4 = list3;
						num = num78;
						num79 = list4[num];
						list4[num] = num79 - 1;
					}
				}
			}
			spawnedInChunks = null;
			removeWanderers2 = null;
			removeWanderers3 = null;
			removeWanderers4 = null;
		}
		this.spawningScatteredObjects = false;
		yield return null;
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int i = 0; i < objectRealList.Count; i = num79 + 1)
		{
			ObjectReal objectReal9 = objectRealList[i];
			if (objectReal9.startingChunk == chunkID)
			{
				if (objectReal9.objectInvDatabase != null)
				{
					objectReal9.objectInvDatabase.FillChest();
				}
				try
				{
					if (objectReal9.lightReal != null)
					{
						objectReal9.SetLightBrightness();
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
				global::UnityEngine.Random.InitState(randomSeedNum + i);
			}
			num79 = i;
		}
		if (this.gc.serverPlayer)
		{
			for (int num80 = 0; num80 < this.gc.objectRealList.Count; num80++)
			{
				ObjectReal objectReal10 = this.gc.objectRealList[num80];
				if (objectReal10.startingChunk == chunkID && objectReal10.objectName == "Door" && objectReal10.prisonObject > 0)
				{
					Door door = (Door)objectReal10;
					if (!door.locked)
					{
						door.FreeFromPrison("Door");
					}
				}
			}
			for (int num81 = 0; num81 < this.gc.objectRealList.Count; num81++)
			{
				ObjectReal objectReal11 = this.gc.objectRealList[num81];
				if (objectReal11.startingChunk == chunkID)
				{
					if (objectReal11.important)
					{
						bool flag17 = false;
						for (int num82 = 0; num82 < this.gc.agentList.Count; num82++)
						{
							Agent agent7 = this.gc.agentList[num82];
							if (agent7.ownerID == objectReal11.owner && agent7.startingChunk == objectReal11.startingChunk)
							{
								flag17 = true;
							}
						}
						if (!flag17)
						{
							objectReal11.important = false;
						}
					}
					if (objectReal11.important)
					{
						this.gc.importantObjectList.Add(objectReal11);
						objectReal11.startingChunkReal.importantObjects.Add(objectReal11);
					}
				}
			}
			for (int num83 = 0; num83 < this.gc.agentList.Count; num83++)
			{
				Agent agent8 = this.gc.agentList[num83];
				if (agent8.startingChunk == chunkID && agent8.isPlayer == 0 && !agent8.objectAgent && agent8.important)
				{
					this.gc.importantObjectList.Add(agent8);
					agent8.startingChunkReal.importantObjects.Add(agent8);
				}
			}
			for (int num84 = 0; num84 < this.gc.objectRealList.Count; num84++)
			{
				ObjectReal objectReal12 = this.gc.objectRealList[num84];
				if (objectReal12.startingChunk == chunkID)
				{
					try
					{
						if (objectReal12.chestType == "Treasure")
						{
							objectReal12.FillChestAfterQuestAssigned();
						}
					}
					catch
					{
						Debug.LogError("Couldn't find object and fill chest");
					}
				}
			}
			List<Agent> removeList = new List<Agent>();
			List<Agent> agentList = this.gc.agentList;
			for (int i = 0; i < agentList.Count; i = num79 + 1)
			{
				try
				{
					Agent agent9 = this.gc.agentList[i];
					if (agent9.startingChunk == chunkID && agent9.isPlayer == 0 && !agent9.objectAgent && agent9.prisoner > 0 && agent9.ownerID == 0 && agent9.startingChunkReal != null)
					{
						if (agent9.rescueForQuest != null || agent9.killForQuest != null)
						{
							for (int num85 = 0; num85 < this.gc.agentList.Count; num85++)
							{
								Agent agent10 = this.gc.agentList[num85];
								if (agent10.startingChunk == agent9.startingChunk && agent10.prisoner == agent9.prisoner && agent10.ownerID > 0 && agent9 != agent10 && !removeList.Contains(agent10))
								{
									removeList.Add(agent10);
								}
							}
						}
						else if (agent9.startingChunkRealDescription != "Prison" && agent9.startingChunkRealDescription != "Lab" && agent9.startingChunkRealDescription != "PoliceStation" && agent9.startingChunkRealDescription != "Farm" && agent9.startingChunkRealDescription != "Zoo" && agent9.startingChunkRealDescription != "DeportationCenter" && !agent9.startingChunkReal.userCreated)
						{
							bool flag18 = true;
							for (int num86 = 0; num86 < 5; num86++)
							{
								if (this.gc.sessionData.bigQuest[num86] == "Gorilla" && agent9.agentName == "Gorilla")
								{
									flag18 = false;
									for (int num87 = 0; num87 < this.gc.agentList.Count; num87++)
									{
										Agent agent11 = this.gc.agentList[num87];
										if (agent11.startingChunk == agent9.startingChunk && agent11.prisoner == agent9.prisoner && agent11.ownerID > 0 && agent9 != agent11)
										{
											if (agent9.QuestInvolvementFull())
											{
												if (!agent11.QuestInvolvementFull() && !removeList.Contains(agent11))
												{
													removeList.Add(agent11);
												}
											}
											else if (!removeList.Contains(agent9))
											{
												removeList.Add(agent9);
											}
										}
									}
								}
							}
							if (flag18 && !removeList.Contains(agent9))
							{
								removeList.Add(agent9);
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
				global::UnityEngine.Random.InitState(randomSeedNum + i);
				num79 = i;
			}
			try
			{
				do
				{
					int num88 = 0;
					if (num88 < removeList.Count)
					{
						Agent agent12 = removeList[num88];
						removeList.Remove(agent12);
						agent12.DestroyMe();
					}
				}
				while (removeList.Count > 0);
			}
			catch
			{
				Debug.LogError("Failed to destroy all prison agents");
			}
			for (int i = 0; i < this.gc.agentList.Count; i = num79 + 1)
			{
				Agent agent13 = this.gc.agentList[i];
				if (agent13.startingChunk == chunkID && agent13.isPlayer == 0 && !agent13.objectAgent)
				{
					agent13.StartCoroutine(agent13.JustSpawned());
					agent13.relationships.SetupInterests();
					if (agent13.tr.Find("InteractionHelper"))
					{
						agent13.transform.Find("InteractionHelper").gameObject.SetActive(false);
					}
					agent13.relationships.SetupRelationshipList();
					agent13.relationships.SetupRelationshipList2();
					for (int num89 = 0; num89 < this.gc.agentList.Count; num89++)
					{
						Agent agent14 = this.gc.agentList[num89];
						if (agent13 != agent14)
						{
							agent13.relationships.SetupRelationshipOriginal(agent14);
							agent14.relationships.SetupRelationshipOriginal(agent13);
						}
					}
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					global::UnityEngine.Random.InitState(randomSeedNum + i);
				}
				num79 = i;
			}
			for (int num90 = 0; num90 < this.gc.agentList.Count; num90++)
			{
				Agent agent15 = this.gc.agentList[num90];
				if (agent15.startingChunk == chunkID && agent15.isPlayer == 0 && !agent15.objectAgent && agent15.prisoner > 0)
				{
					for (int num91 = 0; num91 < this.gc.agentList.Count; num91++)
					{
						Agent agent16 = this.gc.agentList[num91];
						if (agent16 != agent15 && agent16.ownerID > 0 && agent16.startingChunk == agent15.startingChunk && agent16.relationships.GetRel(agent15) != "Aligned")
						{
							agent16.relationships.SetRelInitial(agent15, "Hateful");
							agent16.relationships.SetRelHate(agent15, 5);
						}
					}
				}
				global::UnityEngine.Random.InitState(randomSeedNum + num90);
			}
			for (int i = 0; i < this.gc.agentList.Count; i = num79 + 1)
			{
				try
				{
					Agent agent17 = this.gc.agentList[i];
					if (agent17.startingChunk == chunkID && !agent17.brainUpdate.startedBrain)
					{
						base.StartCoroutine(agent17.brainUpdate.StartBrain(this.gc.loadLevel.totalAISpeedOffset));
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
				global::UnityEngine.Random.InitState(randomSeedNum + i);
				num79 = i;
			}
			for (int i = 0; i < this.gc.agentList.Count; i = num79 + 1)
			{
				try
				{
					Agent agent18 = this.gc.agentList[i];
					if (((agent18.startingChunk == chunkID && agent18.startingChunk != 0) || (agent18.startingChunkWander == chunkID && agent18.startingChunkWander != 0)) && agent18.isPlayer == 0 && !agent18.objectAgent)
					{
						if (agent18.prisoner == 0)
						{
							agent18.inventory.FillAgent();
						}
						if (!agent18.bountyHunter || this.gc.challenges.Contains("RocketLaunchers"))
						{
							agent18.inventory.ChooseWeapon();
						}
						agent18.inventory.ChooseArmor();
						agent18.inventory.ChooseArmorHead();
					}
				}
				catch
				{
					string text9 = "Couldn't do ChooseWeapon etc. for agent ";
					Agent agent19 = this.gc.agentList[i];
					Debug.LogError(text9 + ((agent19 != null) ? agent19.ToString() : null));
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(randomSeedNum + i);
				num79 = i;
			}
			for (int i = 0; i < this.gc.agentList.Count; i = num79 + 1)
			{
				try
				{
					Agent agent20 = this.gc.agentList[i];
					if (agent20.startingChunk == chunkID && agent20.isPlayer == 0 && !agent20.objectAgent)
					{
						if (agent20.rescueForQuest != null)
						{
							agent20.oma.mustBeInnocent = true;
						}
						else if (agent20.killForQuest != null)
						{
							agent20.oma.mustBeGuilty = true;
							if (agent20.agentName == "Slave")
							{
								for (int num92 = 0; num92 < this.gc.agentList.Count; num92++)
								{
									if (this.gc.agentList[num92].startingChunk == agent20.startingChunk && agent20.startingChunk != 0)
									{
										this.gc.agentList[num92].oma.mustBeGuilty = true;
									}
								}
							}
						}
						else if (agent20.startingChunkReal != null && agent20.isPlayer == 0 && agent20.startingChunkReal.finalQuest != null && agent20.rescueForQuest == null && agent20.startingChunkReal.finalQuest.questType != "" && ((agent20.agentName != "Slave" && agent20.startingChunkReal.finalQuest.ownerID == agent20.ownerID && agent20.startingChunkReal.finalQuest.ownerID != 0) || agent20.ownerID > 0 || (agent20.startingChunkReal.finalQuest.chosenChunkID == agent20.startingChunk && agent20.ownerID == 99)))
						{
							agent20.oma.mustBeGuilty = true;
						}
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
				global::UnityEngine.Random.InitState(randomSeedNum + i);
				num79 = i;
			}
			removeList = null;
			agentList = null;
		}
		yield return null;
		this.buildList = new List<StreamingTilemaps>();
		this.curWorldChunk.spawnedOnce = true;
		this.curWorldChunk = null;
		myPlayfieldChunkReal.streamingLoaded = true;
		yield return null;
		for (int num93 = 0; num93 < numChunks; num93++)
		{
			if (chunkShape == 5 || chunkShape == 6)
			{
				myStreamingTilemaps = extraStreamingTilemapsCollection[num93];
			}
			this.RebuildTilemaps(myStreamingTilemaps);
		}
		myPlayfieldChunkReal.streamingLoaded2 = true;
		for (int num94 = 0; num94 < this.agentsInChunkList.Count; num94++)
		{
			this.agentsInChunkList[num94].streamingChunkLoaded = true;
		}
		this.agentsInChunkList.Clear();
		for (int num95 = 0; num95 < this.objectsInChunkList.Count; num95++)
		{
			this.objectsInChunkList[num95].streamingChunkLoaded = true;
		}
		this.objectsInChunkList.Clear();
		bool flag19 = false;
		Vector2 loadingChunkTemp = new Vector2(this.loadingChunk.x, this.loadingChunk.y);
		if (this.removeAfterLoad == this.loadingChunk)
		{
			flag19 = true;
		}
		this.loadingChunk = new Vector2(-99999f, -99999f);
		this.curLoadingChunkID = -999999;
		if (this.loadChunkQueue.Count > 0)
		{
			this.loadChunkQueue.RemoveAt(0);
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallRpcStreamingLoadedChunk(myPlayfieldChunkReal.chunkID, myPlayfieldChunkReal.worldChunkPos);
		}
		if (flag19)
		{
			yield return null;
			Debug.LogError("REMOVE JUST-LOADED CHUNK: " + loadingChunkTemp.x.ToString() + "," + loadingChunkTemp.y.ToString());
			this.RemoveChunk((int)loadingChunkTemp.x, (int)loadingChunkTemp.y);
		}
		this.gc.minimap.UpdateMiniMap();
		yield break;
	}

	public Vector2 ShiftTowardWalls(string objectName, Vector2 myObjectLocation)
	{
		ObjectVar objectVar = this.gc.objectVars.objectVarDic[objectName];
		if (objectVar.shiftAmountN == 0f)
		{
			objectVar.shiftAmountN = 0.24f;
		}
		if (objectVar.shiftAmountS == 0f)
		{
			objectVar.shiftAmountS = -0.16f;
		}
		if (objectVar.shiftAmountEW == 0f)
		{
			objectVar.shiftAmountEW = 0.12f;
		}
		try
		{
			if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation.x, myObjectLocation.y + 0.64f)).wallMaterial != wallMaterialType.None)
			{
				myObjectLocation = new Vector3(myObjectLocation.x, myObjectLocation.y + objectVar.shiftAmountN);
			}
		}
		catch
		{
		}
		try
		{
			if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation.x, myObjectLocation.y - 0.64f)).wallMaterial != wallMaterialType.None)
			{
				myObjectLocation = new Vector3(myObjectLocation.x, myObjectLocation.y - objectVar.shiftAmountS);
			}
		}
		catch
		{
		}
		try
		{
			if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation.x - 0.64f, myObjectLocation.y)).wallMaterial != wallMaterialType.None)
			{
				myObjectLocation = new Vector3(myObjectLocation.x - objectVar.shiftAmountEW, myObjectLocation.y);
			}
		}
		catch
		{
		}
		try
		{
			if (this.gc.tileInfo.GetTileData(new Vector2(myObjectLocation.x + 0.64f, myObjectLocation.y)).wallMaterial != wallMaterialType.None)
			{
				myObjectLocation = new Vector3(myObjectLocation.x + objectVar.shiftAmountEW, myObjectLocation.y);
			}
		}
		catch
		{
		}
		return myObjectLocation;
	}

	public IEnumerator DestroyChunk(Chunk myChunk, int origX, int origY)
	{
		Debug.Log(string.Concat(new string[]
		{
			"DC: ",
			myChunk.chunkX.ToString(),
			", ",
			myChunk.chunkY.ToString(),
			" - ",
			myChunk.chunkID.ToString(),
			" - ",
			myChunk.shape.ToString(),
			" - ",
			Time.timeSinceLevelLoad.ToString()
		}));
		this.destroyingChunk = new Vector2((float)origX, (float)origY);
		this.destroyingChunkReal = myChunk;
		myChunk.transform.position;
		Vector3 position = myChunk.transform.position;
		Vector3 position2 = myChunk.transform.position;
		Vector3 position3 = myChunk.transform.position;
		Vector3 position4 = myChunk.transform.position;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].startingChunk == myChunk.chunkID)
			{
				try
				{
					if (this.gc.objectRealList[i].objectName == "SecurityCam")
					{
						this.gc.objectRealList[i].GetComponent<SecurityCam>().RemoveAllParticles();
					}
				}
				catch
				{
					string text = "Error Removing SecurityCam Particles : ";
					ObjectReal objectReal = this.gc.objectRealList[i];
					Debug.LogError(text + ((objectReal != null) ? objectReal.ToString() : null));
				}
				try
				{
					if (this.gc.objectRealList[i].lightTemp != null)
					{
						this.gc.objectRealList[i].lightTemp.RecycleMe();
					}
				}
				catch
				{
					string text2 = "Error Removing LightTemp on: ";
					ObjectReal objectReal2 = this.gc.objectRealList[i];
					Debug.LogError(text2 + ((objectReal2 != null) ? objectReal2.ToString() : null));
				}
			}
		}
		if (this.gc.serverPlayer)
		{
			this.gc.poolsScene.ResetPoolAgentChunk(myChunk.chunkID);
			yield return null;
		}
		this.gc.poolsScene.ResetPoolChunk(myChunk.wallsListReal);
		yield return null;
		if (this.gc.serverPlayer)
		{
			this.gc.poolsScene.ResetPoolObjectRealChunk(myChunk.chunkID);
			yield return null;
			List<Item> list = new List<Item>();
			for (int j = 0; j < this.gc.itemList.Count; j++)
			{
				Item item = this.gc.itemList[j];
				if (this.gc.tileInfo.GetTileData(item.tr.position).chunkID == myChunk.chunkID)
				{
					list.Add(item);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				Item item2 = list[k];
				item2.streamingOutOfView = true;
				if (!item2.invItem.questItem && !item2.invItem.destroyAtLevelEnd)
				{
					try
					{
						this.gc.playfieldObjectDic.Remove(item2.UID);
					}
					catch
					{
					}
					try
					{
						item2.DestroyMe();
					}
					catch
					{
					}
					this.gc.itemList.Remove(item2);
					this.gc.moneyList.Remove(item2);
					this.gc.weaponList.Remove(item2);
					this.gc.itemDic.Remove(item2.itemID);
				}
			}
		}
		List<LightReal> list2 = new List<LightReal>();
		List<LightReal> list3 = new List<LightReal>();
		for (int l = 0; l < this.gc.lightRealsList.Count; l++)
		{
			try
			{
				if (this.gc.lightRealsList[l].startingChunk == myChunk.chunkID)
				{
					list2.Add(this.gc.lightRealsList[l]);
					if (this.gc.lightRealsList[l].gameObject.activeSelf)
					{
						bool flag = true;
						PlayfieldObject component = this.gc.lightRealsList[l].tr.parent.GetComponent<PlayfieldObject>();
						if (component != null && component.StreamingDontDisappear(false))
						{
							flag = false;
						}
						if (flag)
						{
							if (!this.gc.lightRealsList[l].isLightReal2)
							{
								this.lightRealIterator--;
								this.gc.lightRealsList[l].RevertAllVars();
								this.gc.lightRealsList[l].tr.parent.GetComponent<PlayfieldObject>().lightReal = null;
								this.gc.lightRealsList[l].tr.SetParent(this.gc.lightsNest.transform);
								this.lightRealList.Remove(this.gc.lightRealsList[l].gameObject);
								this.lightRealList.Insert(this.lightRealList.Count, this.gc.lightRealsList[l].gameObject);
							}
							else
							{
								this.lightReal2Iterator--;
								this.gc.lightRealsList[l].RevertAllVars();
								this.lightReal2List.Remove(this.gc.lightRealsList[l].gameObject);
								this.lightReal2List.Insert(this.lightReal2List.Count, this.gc.lightRealsList[l].gameObject);
							}
							this.gc.lightRealsList[l].gameObject.SetActive(false);
						}
					}
				}
			}
			catch
			{
			}
		}
		for (int m = 0; m < this.gc.lightRealsAmbientList.Count; m++)
		{
			if (this.gc.lightRealsAmbientList[m].startingChunk == myChunk.chunkID)
			{
				list3.Add(this.gc.lightRealsAmbientList[m]);
				try
				{
					if (this.gc.lightRealsAmbientList[m].gameObject.activeSelf)
					{
						if (!this.gc.lightRealsAmbientList[m].isLightReal2)
						{
							this.lightRealIterator--;
							this.gc.lightRealsAmbientList[m].RevertAllVars();
							this.gc.lightRealsAmbientList[m].tr.parent.GetComponent<PlayfieldObject>().lightReal = null;
							this.gc.lightRealsAmbientList[m].tr.SetParent(this.gc.lightsNest.transform);
							this.lightRealList.Remove(this.gc.lightRealsAmbientList[m].gameObject);
							this.lightRealList.Insert(this.lightRealList.Count, this.gc.lightRealsAmbientList[m].gameObject);
						}
						else
						{
							this.lightReal2Iterator--;
							this.gc.lightRealsAmbientList[m].RevertAllVars();
							this.lightReal2List.Remove(this.gc.lightRealsAmbientList[m].gameObject);
							this.lightReal2List.Insert(this.lightReal2List.Count, this.gc.lightRealsAmbientList[m].gameObject);
						}
						this.gc.lightRealsAmbientList[m].gameObject.SetActive(false);
					}
				}
				catch
				{
				}
			}
		}
		for (int n = 0; n < list2.Count; n++)
		{
			this.gc.lightRealsList.Remove(list2[n]);
		}
		for (int num = 0; num < list3.Count; num++)
		{
			this.gc.lightRealsAmbientList.Remove(list3[num]);
		}
		myChunk.streamingLoaded = false;
		myChunk.streamingLoaded2 = false;
		this.chunksLoaded.Remove(myChunk);
		StreamingTilemaps streamingTilemaps = null;
		for (int num2 = 0; num2 < this.tilemaps.Count; num2++)
		{
			if (this.tilemaps[num2].chunk == myChunk)
			{
				streamingTilemaps = this.tilemaps[num2];
				break;
			}
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallRpcStreamingDestroyedChunk(myChunk.chunkID, myChunk.worldChunkPos);
		}
		List<StreamingTilemaps> list4 = new List<StreamingTilemaps>();
		List<StreamingTilemaps> list5 = new List<StreamingTilemaps>();
		List<StreamingTilemaps> list6 = new List<StreamingTilemaps>();
		List<StreamingTilemaps> list7 = new List<StreamingTilemaps>();
		for (int num3 = 0; num3 < this.tilemaps.Count; num3++)
		{
			if (this.tilemaps[num3].chunkID == streamingTilemaps.chunkID)
			{
				list4.Add(this.tilemaps[num3]);
			}
		}
		for (int num4 = 0; num4 < this.tilemapsLarge.Count; num4++)
		{
			if (this.tilemapsLarge[num4].chunkID == streamingTilemaps.chunkID)
			{
				list5.Add(this.tilemapsLarge[num4]);
			}
		}
		for (int num5 = 0; num5 < this.tilemapsLong0.Count; num5++)
		{
			if (this.tilemapsLong0[num5].chunkID == streamingTilemaps.chunkID)
			{
				list6.Add(this.tilemapsLong0[num5]);
			}
		}
		for (int num6 = 0; num6 < this.tilemapsLong1.Count; num6++)
		{
			if (this.tilemapsLong1[num6].chunkID == streamingTilemaps.chunkID)
			{
				list7.Add(this.tilemapsLong1[num6]);
			}
		}
		for (int num7 = 0; num7 < list4.Count; num7++)
		{
			for (int num8 = 0; num8 < this.tilemaps.Count; num8++)
			{
				if (this.tilemaps[num8].tilemapsE == list4[num7])
				{
					this.tilemaps[num8].tilemapsE = null;
					this.tilemaps[num8].hasTilemapsE = false;
				}
				if (this.tilemaps[num8].tilemapsW == list4[num7])
				{
					this.tilemaps[num8].tilemapsW = null;
					this.tilemaps[num8].hasTilemapsW = false;
				}
				if (this.tilemaps[num8].tilemapsN == list4[num7])
				{
					this.tilemaps[num8].tilemapsN = null;
					this.tilemaps[num8].hasTilemapsN = false;
				}
				if (this.tilemaps[num8].tilemapsS == list4[num7])
				{
					this.tilemaps[num8].tilemapsS = null;
					this.tilemaps[num8].hasTilemapsS = false;
				}
				if (this.tilemaps[num8].tilemapsNE == list4[num7])
				{
					this.tilemaps[num8].tilemapsNE = null;
					this.tilemaps[num8].hasTilemapsNE = false;
				}
				if (this.tilemaps[num8].tilemapsSE == list4[num7])
				{
					this.tilemaps[num8].tilemapsSE = null;
					this.tilemaps[num8].hasTilemapsSE = false;
				}
				if (this.tilemaps[num8].tilemapsNW == list4[num7])
				{
					this.tilemaps[num8].tilemapsNW = null;
					this.tilemaps[num8].hasTilemapsNW = false;
				}
				if (this.tilemaps[num8].tilemapsSW == list4[num7])
				{
					this.tilemaps[num8].tilemapsSW = null;
					this.tilemaps[num8].hasTilemapsSW = false;
				}
			}
			for (int num9 = 0; num9 < list4[num7].tilemapStreamingObjects.Count; num9++)
			{
				GameObject gameObject = list4[num7].tilemapStreamingObjects[num9];
				gameObject.transform.Find("TileMapWalls").GetComponent<tk2dTileMap>().renderData.SetActive(false);
				gameObject.transform.Find("TileMapWallTops").GetComponent<tk2dTileMap>().renderData.SetActive(false);
				gameObject.transform.Find("TileMapFloors").GetComponent<tk2dTileMap>().renderData.SetActive(false);
				gameObject.transform.Find("TileMapFloors2").GetComponent<tk2dTileMap>().renderData.SetActive(false);
				gameObject.transform.Find("TileMapFloors3").GetComponent<tk2dTileMap>().renderData.SetActive(false);
				gameObject.transform.Find("TileMapFloors4").GetComponent<tk2dTileMap>().renderData.SetActive(false);
				gameObject.transform.Find("TileMapLiquid").GetComponent<tk2dTileMap>().renderData.SetActive(false);
				gameObject.transform.Find("TileMapShadows").GetComponent<tk2dTileMap>().renderData.SetActive(false);
				this.tilemapNormalList.Remove(gameObject);
				this.tilemapNormalList.Insert(this.tilemapNormalList.Count, gameObject);
				gameObject.SetActive(false);
				this.tilemapNormalIterator--;
			}
			this.tilemaps.Remove(list4[num7]);
			this.removedTilemaps.Add(list4[num7]);
		}
		for (int num10 = 0; num10 < list5.Count; num10++)
		{
			for (int num11 = 0; num11 < list5[num10].tilemapStreamingObjects.Count; num11++)
			{
				GameObject gameObject2 = list5[num10].tilemapStreamingObjects[num11];
				this.tilemapLargeList.Remove(gameObject2);
				this.tilemapLargeList.Insert(this.tilemapLargeList.Count, gameObject2);
				gameObject2.SetActive(false);
				this.tilemapLargeIterator--;
			}
			this.tilemapsLarge.Remove(list5[num10]);
		}
		for (int num12 = 0; num12 < list6.Count; num12++)
		{
			for (int num13 = 0; num13 < list6[num12].tilemapStreamingObjects.Count; num13++)
			{
				GameObject gameObject3 = list6[num12].tilemapStreamingObjects[num13];
				this.tilemapLong0List.Remove(gameObject3);
				this.tilemapLong0List.Insert(this.tilemapLong0List.Count, gameObject3);
				gameObject3.SetActive(false);
				this.tilemapLong0Iterator--;
			}
			this.tilemapsLong0.Remove(list6[num12]);
		}
		for (int num14 = 0; num14 < list7.Count; num14++)
		{
			for (int num15 = 0; num15 < list7[num14].tilemapStreamingObjects.Count; num15++)
			{
				GameObject gameObject4 = list7[num14].tilemapStreamingObjects[num15];
				this.tilemapLong1List.Remove(gameObject4);
				this.tilemapLong1List.Insert(this.tilemapLong1List.Count, gameObject4);
				gameObject4.SetActive(false);
				this.tilemapLong1Iterator--;
			}
			this.tilemapsLong1.Remove(list7[num14]);
		}
		List<StreamingTileArray> list8 = new List<StreamingTileArray>();
		for (int num16 = 0; num16 < this.tileArrays.Count; num16++)
		{
			if (this.tileArrays[num16].chunkID == streamingTilemaps.chunkID)
			{
				list8.Add(this.tileArrays[num16]);
			}
		}
		for (int num17 = 0; num17 < list8.Count; num17++)
		{
			list8[num17].RevertAllVars();
			this.tileArrayPool.Remove(list8[num17]);
			this.tileArrayPool.Insert(this.tileArrayPool.Count, list8[num17]);
			this.streamingTileArrayPoolIterator--;
			this.tileArrays.Remove(list8[num17]);
		}
		int worldChunkPos = this.GetWorldChunkPos(myChunk.chunkX);
		int worldChunkPos2 = this.GetWorldChunkPos(myChunk.chunkY);
		this.curWorldChunk = this.worldChunks[worldChunkPos, worldChunkPos2];
		this.worldChunkPositions.Remove(streamingTilemaps.worldChunkPos);
		if (streamingTilemaps.chunkShape == 5)
		{
			if (streamingTilemaps.chunkRotate == 0)
			{
				if (this.curWorldChunk.chunkCorner == 0)
				{
					this.worldChunkPositions.Remove(new Vector2((float)worldChunkPos, (float)(worldChunkPos2 + 1)));
				}
				else if (this.curWorldChunk.chunkCorner == 1)
				{
					this.worldChunkPositions.Remove(new Vector2((float)worldChunkPos, (float)(worldChunkPos2 - 1)));
				}
			}
			else if (this.curWorldChunk.chunkCorner == 0)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos + 1), (float)worldChunkPos2));
			}
			else if (this.curWorldChunk.chunkCorner == 1)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos - 1), (float)worldChunkPos2));
			}
		}
		else if (streamingTilemaps.chunkShape == 6)
		{
			if (this.curWorldChunk.chunkCorner == 0)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos + 1), (float)worldChunkPos2));
				this.worldChunkPositions.Remove(new Vector2((float)worldChunkPos, (float)(worldChunkPos2 + 1)));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos + 1), (float)(worldChunkPos2 + 1)));
			}
			else if (this.curWorldChunk.chunkCorner == 1)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos - 1), (float)worldChunkPos2));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos - 1), (float)(worldChunkPos2 + 1)));
				this.worldChunkPositions.Remove(new Vector2((float)worldChunkPos, (float)(worldChunkPos2 + 1)));
			}
			else if (this.curWorldChunk.chunkCorner == 2)
			{
				this.worldChunkPositions.Remove(new Vector2((float)worldChunkPos, (float)(worldChunkPos2 - 1)));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos + 1), (float)(worldChunkPos2 - 1)));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos + 1), (float)worldChunkPos2));
			}
			else if (this.curWorldChunk.chunkCorner == 3)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos - 1), (float)(worldChunkPos2 - 1)));
				this.worldChunkPositions.Remove(new Vector2((float)worldChunkPos, (float)(worldChunkPos2 - 1)));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPos - 1), (float)worldChunkPos2));
			}
		}
		for (int num18 = 0; num18 < list4.Count; num18++)
		{
			TileData[,] tileArray = list4[num18].streamingTileArray.tileArray;
			tk2dTileMap tilemapWalls = list4[num18].tilemapWalls;
			tk2dTileMap tilemapWallTops = list4[num18].tilemapWallTops;
			tk2dTileMap tilemapFloors = list4[num18].tilemapFloors;
			tk2dTileMap tilemapFloors2 = list4[num18].tilemapFloors2;
			tk2dTileMap tilemapFloors3 = list4[num18].tilemapFloors3;
			tk2dTileMap tilemapFloors4 = list4[num18].tilemapFloors4;
			tk2dTileMap tilemapLiquid = list4[num18].tilemapLiquid;
			tk2dTileMap tilemapShadows = list4[num18].tilemapShadows;
			for (int num19 = 0; num19 < 16; num19++)
			{
				for (int num20 = 0; num20 < 16; num20++)
				{
					this.gc.tileInfo.RevertTileData(tileArray[num19, num20]);
					if (tilemapWalls.GetTile(num19, num20, 0) != -1)
					{
						tilemapWalls.SetTile(num19, num20, 0, -1);
					}
					if (tilemapFloors.GetTile(num19, num20, 0) != -1)
					{
						tilemapFloors.SetTile(num19, num20, 0, -1);
					}
					if (tilemapFloors2.GetTile(num19, num20, 0) != -1)
					{
						tilemapFloors2.SetTile(num19, num20, 0, -1);
					}
					if (tilemapFloors3.GetTile(num19, num20, 0) != -1)
					{
						tilemapFloors3.SetTile(num19, num20, 0, -1);
					}
					if (tilemapFloors4.GetTile(num19, num20, 0) != -1)
					{
						tilemapFloors4.SetTile(num19, num20, 0, -1);
					}
					if (tilemapLiquid.GetTile(num19, num20, 0) != -1)
					{
						tilemapLiquid.SetTile(num19, num20, 0, -1);
					}
				}
			}
			for (int num21 = 0; num21 < 18; num21++)
			{
				for (int num22 = 0; num22 < 18; num22++)
				{
					if (tilemapWallTops.GetTile(num21, num22, 0) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 0, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 1) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 1, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 2) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 2, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 3) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 3, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 4) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 4, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 5) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 5, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 6) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 6, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 7) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 7, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 8) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 8, -1);
					}
					if (tilemapWallTops.GetTile(num21, num22, 9) != -1)
					{
						tilemapWallTops.SetTile(num21, num22, 9, -1);
					}
					if (tilemapShadows.GetTile(num21, num22, 0) != -1)
					{
						tilemapShadows.SetTile(num21, num22, 0, -1);
					}
				}
			}
		}
		if (myChunk.chunkLeash1 != null)
		{
			this.leashList.Remove(myChunk.chunkLeash1);
			this.leashList.Insert(this.leashList.Count, myChunk.chunkLeash1);
			myChunk.chunkLeash1.SetActive(false);
			this.leashIterator--;
			myChunk.chunkLeash1 = null;
		}
		if (myChunk.chunkLeash2 != null)
		{
			this.leashList.Remove(myChunk.chunkLeash2);
			this.leashList.Insert(this.leashList.Count, myChunk.chunkLeash2);
			myChunk.chunkLeash2.SetActive(false);
			this.leashIterator--;
			myChunk.chunkLeash2 = null;
		}
		if (myChunk.chunkLeash3 != null)
		{
			this.leashList.Remove(myChunk.chunkLeash3);
			this.leashList.Insert(this.leashList.Count, myChunk.chunkLeash3);
			myChunk.chunkLeash3.SetActive(false);
			this.leashIterator--;
			myChunk.chunkLeash3 = null;
		}
		if (myChunk.chunkLeash4 != null)
		{
			this.leashList.Remove(myChunk.chunkLeash4);
			this.leashList.Insert(this.leashList.Count, myChunk.chunkLeash4);
			myChunk.chunkLeash4.SetActive(false);
			this.leashIterator--;
			myChunk.chunkLeash4 = null;
		}
		this.chunkObjectList.Remove(myChunk.gameObject);
		this.chunkObjectList.Insert(this.chunkObjectList.Count, myChunk.gameObject);
		myChunk.gameObject.SetActive(false);
		this.chunkObjectIterator--;
		int chunkShape = streamingTilemaps.chunkShape;
		if (chunkShape != 5)
		{
		}
		this.buildList = new List<StreamingTilemaps>();
		for (int num23 = 0; num23 < list4.Count; num23++)
		{
			streamingTilemaps = list4[num23];
		}
		yield return null;
		this.destroyingChunk = new Vector2(-99999f, -99999f);
		this.destroyingChunkReal = null;
		this.destroyChunkQueue.RemoveAt(0);
		this.destroyChunkQueueTempPos.RemoveAt(0);
		yield break;
	}

	public void RebuildTilemaps(StreamingTilemaps myStreamingTilemaps)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		for (int i = 0; i < myStreamingTilemaps.chunk.spawnerList.Count; i++)
		{
			SpawnerBasic spawnerBasic = myStreamingTilemaps.chunk.spawnerList[i];
			if (spawnerBasic.spawnerType == "Wall")
			{
				flag = true;
			}
			else if (spawnerBasic.spawnerType == "Floor")
			{
				int floorLayer = spawnerBasic.floorLayer;
				if (floorLayer == 0)
				{
					flag2 = true;
				}
				else if (floorLayer == 1)
				{
					flag4 = true;
				}
				else if (floorLayer == 2)
				{
					flag5 = true;
				}
			}
		}
		if (flag)
		{
			myStreamingTilemaps.tilemapWalls.renderData.gameObject.SetActive(true);
			myStreamingTilemaps.tilemapWallTops.renderData.gameObject.SetActive(true);
			myStreamingTilemaps.tilemapShadows.renderData.gameObject.SetActive(true);
			myStreamingTilemaps.tilemapWalls.Build();
			myStreamingTilemaps.tilemapWallTops.Build();
			myStreamingTilemaps.tilemapShadows.Build();
		}
		if (flag2)
		{
			myStreamingTilemaps.tilemapFloors.renderData.gameObject.SetActive(true);
			myStreamingTilemaps.tilemapFloors.Build();
		}
		if (flag3)
		{
			myStreamingTilemaps.tilemapFloors2.renderData.gameObject.SetActive(true);
			myStreamingTilemaps.tilemapFloors2.Build();
		}
		if (flag4)
		{
			myStreamingTilemaps.tilemapFloors3.renderData.gameObject.SetActive(true);
			myStreamingTilemaps.tilemapFloors3.Build();
		}
		if (flag5)
		{
			myStreamingTilemaps.tilemapFloors4.renderData.gameObject.SetActive(true);
			myStreamingTilemaps.tilemapFloors4.Build();
		}
		if (myStreamingTilemaps.hasTilemapsW && myStreamingTilemaps.tilemapsW.chunkID != myStreamingTilemaps.chunkID && !this.buildList.Contains(myStreamingTilemaps.tilemapsW))
		{
			this.buildList.Add(myStreamingTilemaps.tilemapsW);
			if (myStreamingTilemaps.tilemapsW.tilemapWalls != null)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
				for (int j = 0; j < myStreamingTilemaps.tilemapsW.chunk.spawnerList.Count; j++)
				{
					SpawnerBasic spawnerBasic2 = myStreamingTilemaps.tilemapsW.chunk.spawnerList[j];
					if (spawnerBasic2.spawnerType == "Wall")
					{
						flag = true;
					}
					else if (spawnerBasic2.spawnerType == "Floor")
					{
						int floorLayer2 = spawnerBasic2.floorLayer;
						if (floorLayer2 == 0)
						{
							flag2 = true;
						}
						else if (floorLayer2 == 1)
						{
							flag4 = true;
						}
						else if (floorLayer2 == 2)
						{
							flag5 = true;
						}
					}
				}
				if (flag)
				{
					myStreamingTilemaps.tilemapsW.tilemapWalls.Build();
					myStreamingTilemaps.tilemapsW.tilemapWallTops.Build();
					myStreamingTilemaps.tilemapsW.tilemapShadows.Build();
				}
				for (int k = 0; k < myStreamingTilemaps.tilemapsW.chunk.floorList.Count; k++)
				{
					int floorLayer3 = myStreamingTilemaps.tilemapsW.chunk.floorList[k].floorLayer;
					if (floorLayer3 == 0)
					{
						flag2 = true;
					}
					else if (floorLayer3 == 1)
					{
						flag4 = true;
					}
					else if (floorLayer3 == 2)
					{
						flag5 = true;
					}
				}
				if (flag2)
				{
					myStreamingTilemaps.tilemapsW.tilemapFloors.Build();
				}
				if (flag3)
				{
					myStreamingTilemaps.tilemapsW.tilemapFloors2.Build();
				}
				if (flag4)
				{
					myStreamingTilemaps.tilemapsW.tilemapFloors3.Build();
				}
				if (flag5)
				{
					myStreamingTilemaps.tilemapsW.tilemapFloors4.Build();
				}
			}
			else
			{
				myStreamingTilemaps.hasTilemapsW = false;
			}
		}
		if (myStreamingTilemaps.hasTilemapsE && myStreamingTilemaps.tilemapsE.chunkID != myStreamingTilemaps.chunkID && !this.buildList.Contains(myStreamingTilemaps.tilemapsE))
		{
			this.buildList.Add(myStreamingTilemaps.tilemapsE);
			if (myStreamingTilemaps.tilemapsE.tilemapWalls != null)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
				for (int l = 0; l < myStreamingTilemaps.tilemapsE.chunk.spawnerList.Count; l++)
				{
					SpawnerBasic spawnerBasic3 = myStreamingTilemaps.tilemapsE.chunk.spawnerList[l];
					if (spawnerBasic3.spawnerType == "Wall")
					{
						flag = true;
					}
					else if (spawnerBasic3.spawnerType == "Floor")
					{
						int floorLayer4 = spawnerBasic3.floorLayer;
						if (floorLayer4 == 0)
						{
							flag2 = true;
						}
						else if (floorLayer4 == 1)
						{
							flag4 = true;
						}
						else if (floorLayer4 == 2)
						{
							flag5 = true;
						}
					}
				}
				if (flag)
				{
					myStreamingTilemaps.tilemapsE.tilemapWalls.Build();
					myStreamingTilemaps.tilemapsE.tilemapWallTops.Build();
					myStreamingTilemaps.tilemapsE.tilemapShadows.Build();
				}
				for (int m = 0; m < myStreamingTilemaps.tilemapsE.chunk.floorList.Count; m++)
				{
					int floorLayer5 = myStreamingTilemaps.tilemapsE.chunk.floorList[m].floorLayer;
					if (floorLayer5 == 0)
					{
						flag2 = true;
					}
					else if (floorLayer5 == 1)
					{
						flag4 = true;
					}
					else if (floorLayer5 == 2)
					{
						flag5 = true;
					}
				}
				if (flag2)
				{
					myStreamingTilemaps.tilemapsE.tilemapFloors.Build();
				}
				if (flag3)
				{
					myStreamingTilemaps.tilemapsE.tilemapFloors2.Build();
				}
				if (flag4)
				{
					myStreamingTilemaps.tilemapsE.tilemapFloors3.Build();
				}
				if (flag5)
				{
					myStreamingTilemaps.tilemapsE.tilemapFloors4.Build();
				}
			}
			else
			{
				myStreamingTilemaps.hasTilemapsE = false;
			}
		}
		if (myStreamingTilemaps.hasTilemapsN && myStreamingTilemaps.tilemapsN.chunkID != myStreamingTilemaps.chunkID && !this.buildList.Contains(myStreamingTilemaps.tilemapsN))
		{
			this.buildList.Add(myStreamingTilemaps.tilemapsN);
			if (myStreamingTilemaps.tilemapsN.tilemapWalls != null)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
				for (int n = 0; n < myStreamingTilemaps.tilemapsN.chunk.spawnerList.Count; n++)
				{
					SpawnerBasic spawnerBasic4 = myStreamingTilemaps.tilemapsN.chunk.spawnerList[n];
					if (spawnerBasic4.spawnerType == "Wall")
					{
						flag = true;
					}
					else if (spawnerBasic4.spawnerType == "Floor")
					{
						int floorLayer6 = spawnerBasic4.floorLayer;
						if (floorLayer6 == 0)
						{
							flag2 = true;
						}
						else if (floorLayer6 == 1)
						{
							flag4 = true;
						}
						else if (floorLayer6 == 2)
						{
							flag5 = true;
						}
					}
				}
				if (flag)
				{
					myStreamingTilemaps.tilemapsN.tilemapWalls.Build();
					myStreamingTilemaps.tilemapsN.tilemapWallTops.Build();
					myStreamingTilemaps.tilemapsN.tilemapShadows.Build();
				}
				for (int num = 0; num < myStreamingTilemaps.tilemapsN.chunk.floorList.Count; num++)
				{
					int floorLayer7 = myStreamingTilemaps.tilemapsN.chunk.floorList[num].floorLayer;
					if (floorLayer7 == 0)
					{
						flag2 = true;
					}
					else if (floorLayer7 == 1)
					{
						flag4 = true;
					}
					else if (floorLayer7 == 2)
					{
						flag5 = true;
					}
				}
				if (flag2)
				{
					myStreamingTilemaps.tilemapsN.tilemapFloors.Build();
				}
				if (flag3)
				{
					myStreamingTilemaps.tilemapsN.tilemapFloors2.Build();
				}
				if (flag4)
				{
					myStreamingTilemaps.tilemapsN.tilemapFloors3.Build();
				}
				if (flag5)
				{
					myStreamingTilemaps.tilemapsN.tilemapFloors4.Build();
				}
			}
			else
			{
				myStreamingTilemaps.hasTilemapsN = false;
			}
		}
		if (myStreamingTilemaps.hasTilemapsS && myStreamingTilemaps.tilemapsS.chunkID != myStreamingTilemaps.chunkID && !this.buildList.Contains(myStreamingTilemaps.tilemapsS))
		{
			this.buildList.Add(myStreamingTilemaps.tilemapsS);
			if (myStreamingTilemaps.tilemapsS.tilemapWalls != null)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
				for (int num2 = 0; num2 < myStreamingTilemaps.tilemapsS.chunk.spawnerList.Count; num2++)
				{
					SpawnerBasic spawnerBasic5 = myStreamingTilemaps.tilemapsS.chunk.spawnerList[num2];
					if (spawnerBasic5.spawnerType == "Wall")
					{
						flag = true;
					}
					else if (spawnerBasic5.spawnerType == "Floor")
					{
						int floorLayer8 = spawnerBasic5.floorLayer;
						if (floorLayer8 == 0)
						{
							flag2 = true;
						}
						else if (floorLayer8 == 1)
						{
							flag4 = true;
						}
						else if (floorLayer8 == 2)
						{
							flag5 = true;
						}
					}
				}
				if (flag)
				{
					myStreamingTilemaps.tilemapsS.tilemapWalls.Build();
					myStreamingTilemaps.tilemapsS.tilemapWallTops.Build();
					myStreamingTilemaps.tilemapsS.tilemapShadows.Build();
				}
				for (int num3 = 0; num3 < myStreamingTilemaps.tilemapsS.chunk.floorList.Count; num3++)
				{
					int floorLayer9 = myStreamingTilemaps.tilemapsS.chunk.floorList[num3].floorLayer;
					if (floorLayer9 == 0)
					{
						flag2 = true;
					}
					else if (floorLayer9 == 1)
					{
						flag4 = true;
					}
					else if (floorLayer9 == 2)
					{
						flag5 = true;
					}
				}
				if (flag2)
				{
					myStreamingTilemaps.tilemapsS.tilemapFloors.Build();
				}
				if (flag3)
				{
					myStreamingTilemaps.tilemapsS.tilemapFloors2.Build();
				}
				if (flag4)
				{
					myStreamingTilemaps.tilemapsS.tilemapFloors3.Build();
				}
				if (flag5)
				{
					myStreamingTilemaps.tilemapsS.tilemapFloors4.Build();
				}
			}
			else
			{
				myStreamingTilemaps.hasTilemapsS = false;
			}
		}
		if (myStreamingTilemaps.hasTilemapsNE && myStreamingTilemaps.tilemapsNE.chunkID != myStreamingTilemaps.chunkID && !this.buildList.Contains(myStreamingTilemaps.tilemapsNE))
		{
			this.buildList.Add(myStreamingTilemaps.tilemapsNE);
			if (myStreamingTilemaps.tilemapsNE.tilemapWalls != null)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
				for (int num4 = 0; num4 < myStreamingTilemaps.tilemapsNE.chunk.spawnerList.Count; num4++)
				{
					SpawnerBasic spawnerBasic6 = myStreamingTilemaps.tilemapsNE.chunk.spawnerList[num4];
					if (spawnerBasic6.spawnerType == "Wall")
					{
						flag = true;
					}
					else if (spawnerBasic6.spawnerType == "Floor")
					{
						int floorLayer10 = spawnerBasic6.floorLayer;
						if (floorLayer10 == 0)
						{
							flag2 = true;
						}
						else if (floorLayer10 == 1)
						{
							flag4 = true;
						}
						else if (floorLayer10 == 2)
						{
							flag5 = true;
						}
					}
				}
				if (flag)
				{
					myStreamingTilemaps.tilemapsNE.tilemapWalls.Build();
					myStreamingTilemaps.tilemapsNE.tilemapWallTops.Build();
					myStreamingTilemaps.tilemapsNE.tilemapShadows.Build();
				}
				for (int num5 = 0; num5 < myStreamingTilemaps.tilemapsNE.chunk.floorList.Count; num5++)
				{
					int floorLayer11 = myStreamingTilemaps.tilemapsNE.chunk.floorList[num5].floorLayer;
					if (floorLayer11 == 0)
					{
						flag2 = true;
					}
					else if (floorLayer11 == 1)
					{
						flag4 = true;
					}
					else if (floorLayer11 == 2)
					{
						flag5 = true;
					}
				}
				if (flag2)
				{
					myStreamingTilemaps.tilemapsNE.tilemapFloors.Build();
				}
				if (flag3)
				{
					myStreamingTilemaps.tilemapsNE.tilemapFloors2.Build();
				}
				if (flag4)
				{
					myStreamingTilemaps.tilemapsNE.tilemapFloors3.Build();
				}
				if (flag5)
				{
					myStreamingTilemaps.tilemapsNE.tilemapFloors4.Build();
				}
			}
			else
			{
				myStreamingTilemaps.hasTilemapsNE = false;
			}
		}
		if (myStreamingTilemaps.hasTilemapsNW && myStreamingTilemaps.tilemapsNW.chunkID != myStreamingTilemaps.chunkID && !this.buildList.Contains(myStreamingTilemaps.tilemapsNW))
		{
			this.buildList.Add(myStreamingTilemaps.tilemapsNW);
			if (myStreamingTilemaps.tilemapsNW.tilemapWalls != null)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
				for (int num6 = 0; num6 < myStreamingTilemaps.tilemapsNW.chunk.spawnerList.Count; num6++)
				{
					SpawnerBasic spawnerBasic7 = myStreamingTilemaps.tilemapsNW.chunk.spawnerList[num6];
					if (spawnerBasic7.spawnerType == "Wall")
					{
						flag = true;
					}
					else if (spawnerBasic7.spawnerType == "Floor")
					{
						int floorLayer12 = spawnerBasic7.floorLayer;
						if (floorLayer12 == 0)
						{
							flag2 = true;
						}
						else if (floorLayer12 == 1)
						{
							flag4 = true;
						}
						else if (floorLayer12 == 2)
						{
							flag5 = true;
						}
					}
				}
				if (flag)
				{
					myStreamingTilemaps.tilemapsNW.tilemapWalls.Build();
					myStreamingTilemaps.tilemapsNW.tilemapWallTops.Build();
					myStreamingTilemaps.tilemapsNW.tilemapShadows.Build();
				}
				for (int num7 = 0; num7 < myStreamingTilemaps.tilemapsNW.chunk.floorList.Count; num7++)
				{
					int floorLayer13 = myStreamingTilemaps.tilemapsNW.chunk.floorList[num7].floorLayer;
					if (floorLayer13 == 0)
					{
						flag2 = true;
					}
					else if (floorLayer13 == 1)
					{
						flag4 = true;
					}
					else if (floorLayer13 == 2)
					{
						flag5 = true;
					}
				}
				if (flag2)
				{
					myStreamingTilemaps.tilemapsNW.tilemapFloors.Build();
				}
				if (flag3)
				{
					myStreamingTilemaps.tilemapsNW.tilemapFloors2.Build();
				}
				if (flag4)
				{
					myStreamingTilemaps.tilemapsNW.tilemapFloors3.Build();
				}
				if (flag5)
				{
					myStreamingTilemaps.tilemapsNW.tilemapFloors4.Build();
				}
			}
			else
			{
				myStreamingTilemaps.hasTilemapsNW = false;
			}
		}
		if (myStreamingTilemaps.hasTilemapsSE && myStreamingTilemaps.tilemapsSE.chunkID != myStreamingTilemaps.chunkID && !this.buildList.Contains(myStreamingTilemaps.tilemapsSE))
		{
			this.buildList.Add(myStreamingTilemaps.tilemapsSE);
			if (myStreamingTilemaps.tilemapsSE.tilemapWalls != null)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
				for (int num8 = 0; num8 < myStreamingTilemaps.tilemapsSE.chunk.spawnerList.Count; num8++)
				{
					SpawnerBasic spawnerBasic8 = myStreamingTilemaps.tilemapsSE.chunk.spawnerList[num8];
					if (spawnerBasic8.spawnerType == "Wall")
					{
						flag = true;
					}
					else if (spawnerBasic8.spawnerType == "Floor")
					{
						int floorLayer14 = spawnerBasic8.floorLayer;
						if (floorLayer14 == 0)
						{
							flag2 = true;
						}
						else if (floorLayer14 == 1)
						{
							flag4 = true;
						}
						else if (floorLayer14 == 2)
						{
							flag5 = true;
						}
					}
				}
				if (flag)
				{
					myStreamingTilemaps.tilemapsSE.tilemapWalls.Build();
					myStreamingTilemaps.tilemapsSE.tilemapWallTops.Build();
					myStreamingTilemaps.tilemapsSE.tilemapFloors.Build();
				}
				for (int num9 = 0; num9 < myStreamingTilemaps.tilemapsSE.chunk.floorList.Count; num9++)
				{
					int floorLayer15 = myStreamingTilemaps.tilemapsSE.chunk.floorList[num9].floorLayer;
					if (floorLayer15 == 0)
					{
						flag2 = true;
					}
					else if (floorLayer15 == 1)
					{
						flag4 = true;
					}
					else if (floorLayer15 == 2)
					{
						flag5 = true;
					}
				}
				if (flag2)
				{
					myStreamingTilemaps.tilemapsSE.tilemapFloors2.Build();
				}
				if (flag3)
				{
					myStreamingTilemaps.tilemapsSE.tilemapFloors3.Build();
				}
				if (flag4)
				{
					myStreamingTilemaps.tilemapsSE.tilemapFloors4.Build();
				}
				if (flag5)
				{
					myStreamingTilemaps.tilemapsSE.tilemapShadows.Build();
				}
			}
			else
			{
				myStreamingTilemaps.hasTilemapsSE = false;
			}
		}
		if (myStreamingTilemaps.hasTilemapsSW && myStreamingTilemaps.tilemapsSW.chunkID != myStreamingTilemaps.chunkID && !this.buildList.Contains(myStreamingTilemaps.tilemapsSW))
		{
			this.buildList.Add(myStreamingTilemaps.tilemapsSW);
			if (myStreamingTilemaps.tilemapsSW.tilemapWalls != null)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = false;
				flag5 = false;
				for (int num10 = 0; num10 < myStreamingTilemaps.tilemapsSW.chunk.spawnerList.Count; num10++)
				{
					SpawnerBasic spawnerBasic9 = myStreamingTilemaps.tilemapsSW.chunk.spawnerList[num10];
					if (spawnerBasic9.spawnerType == "Wall")
					{
						flag = true;
					}
					else if (spawnerBasic9.spawnerType == "Floor")
					{
						int floorLayer16 = spawnerBasic9.floorLayer;
						if (floorLayer16 == 0)
						{
							flag2 = true;
						}
						else if (floorLayer16 == 1)
						{
							flag4 = true;
						}
						else if (floorLayer16 == 2)
						{
							flag5 = true;
						}
					}
				}
				if (flag)
				{
					myStreamingTilemaps.tilemapsSW.tilemapWalls.Build();
					myStreamingTilemaps.tilemapsSW.tilemapWallTops.Build();
					myStreamingTilemaps.tilemapsSW.tilemapShadows.Build();
				}
				for (int num11 = 0; num11 < myStreamingTilemaps.tilemapsSW.chunk.floorList.Count; num11++)
				{
					int floorLayer17 = myStreamingTilemaps.tilemapsSW.chunk.floorList[num11].floorLayer;
					if (floorLayer17 == 0)
					{
						flag2 = true;
					}
					else if (floorLayer17 == 1)
					{
						flag4 = true;
					}
					else if (floorLayer17 == 2)
					{
						flag5 = true;
					}
				}
				if (flag2)
				{
					myStreamingTilemaps.tilemapsSW.tilemapFloors.Build();
				}
				if (flag3)
				{
					myStreamingTilemaps.tilemapsSW.tilemapFloors2.Build();
				}
				if (flag4)
				{
					myStreamingTilemaps.tilemapsSW.tilemapFloors3.Build();
				}
				if (flag5)
				{
					myStreamingTilemaps.tilemapsSW.tilemapFloors4.Build();
					return;
				}
			}
			else
			{
				myStreamingTilemaps.hasTilemapsSW = false;
			}
		}
	}

	public void UpdateGraphs(int posX, int posY, Agent myAgent)
	{
		Vector3 vector = new Vector2(this.gc.loadLevel.chunkSize * (float)posX + this.gc.loadLevel.halfChunkSize, this.gc.loadLevel.chunkSize * (float)posY + this.gc.loadLevel.halfChunkSize);
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.pathStreaming.UpdateGraph(myAgent.playerColor - 1, vector);
			return;
		}
		if (myAgent.localPlayer)
		{
			this.gc.pathStreaming.UpdateGraph(myAgent.isPlayer - 1, vector);
		}
	}

	public void SetupChunksAroundPosition(Agent myAgent, Vector2 newPos, bool doQuickLoad)
	{
		Debug.Log("SetupChunksAroundPosition: " + Time.realtimeSinceStartup.ToString());
		this.setupInitialChunks = true;
		this.settingUpChunksAroundPosition = true;
		if (doQuickLoad)
		{
			this.quickLoadChunks = true;
		}
		int num = (int)((newPos.x + 0.01f) / 10.24f);
		int num2 = (int)((newPos.y + 0.01f) / 10.24f);
		if (newPos.x < 0f)
		{
			num--;
		}
		if (newPos.y < 0f)
		{
			num2--;
		}
		if (myAgent != null)
		{
			this.ChangeCameraZPos(myAgent);
			this.UpdateGraphs(num, num2, myAgent);
		}
		this.playerCurWorldPos = new Vector2((float)this.GetWorldChunkPos(num), (float)this.GetWorldChunkPos(num2));
		if (this.smallTest)
		{
			this.LoadChunk(num, num2);
		}
		else
		{
			this.LoadChunk(num, num2);
			this.LoadChunk(num, num2 + 1);
			this.LoadChunk(num, num2 - 1);
			this.LoadChunk(num, num2 + 2);
			this.LoadChunk(num, num2 - 2);
			if (this.expandChunkArea)
			{
				this.LoadChunk(num, num2 + 3);
				this.LoadChunk(num, num2 - 3);
			}
			this.LoadChunk(num + 1, num2);
			this.LoadChunk(num + 1, num2 + 1);
			this.LoadChunk(num + 1, num2 - 1);
			this.LoadChunk(num + 1, num2 + 2);
			this.LoadChunk(num + 1, num2 - 2);
			if (this.expandChunkArea)
			{
				this.LoadChunk(num + 1, num2 + 3);
				this.LoadChunk(num + 1, num2 - 3);
			}
			this.LoadChunk(num - 1, num2);
			this.LoadChunk(num - 1, num2 + 1);
			this.LoadChunk(num - 1, num2 - 1);
			this.LoadChunk(num - 1, num2 + 2);
			this.LoadChunk(num - 1, num2 - 2);
			if (this.expandChunkArea)
			{
				this.LoadChunk(num - 1, num2 + 3);
				this.LoadChunk(num - 1, num2 - 3);
			}
			this.LoadChunk(num + 2, num2);
			this.LoadChunk(num + 2, num2 + 1);
			this.LoadChunk(num + 2, num2 - 1);
			this.LoadChunk(num + 2, num2 + 2);
			this.LoadChunk(num + 2, num2 - 2);
			if (this.expandChunkArea)
			{
				this.LoadChunk(num + 2, num2 + 3);
				this.LoadChunk(num + 2, num2 - 3);
			}
			this.LoadChunk(num - 2, num2);
			this.LoadChunk(num - 2, num2 + 1);
			this.LoadChunk(num - 2, num2 - 1);
			this.LoadChunk(num - 2, num2 + 2);
			this.LoadChunk(num - 2, num2 - 2);
			if (this.expandChunkArea)
			{
				this.LoadChunk(num - 2, num2 + 3);
				this.LoadChunk(num - 2, num2 - 3);
			}
			if (this.expandChunkArea)
			{
				this.LoadChunk(num + 3, num2);
				this.LoadChunk(num + 3, num2 + 1);
				this.LoadChunk(num + 3, num2 - 1);
				this.LoadChunk(num + 3, num2 + 2);
				this.LoadChunk(num + 3, num2 - 2);
				this.LoadChunk(num + 3, num2 + 3);
				this.LoadChunk(num + 3, num2 - 3);
				this.LoadChunk(num - 3, num2);
				this.LoadChunk(num - 3, num2 + 1);
				this.LoadChunk(num - 3, num2 - 1);
				this.LoadChunk(num - 3, num2 + 2);
				this.LoadChunk(num - 3, num2 - 2);
				this.LoadChunk(num - 3, num2 + 3);
				this.LoadChunk(num - 3, num2 - 3);
			}
		}
		this.settingUpChunksAroundPosition = false;
	}

	public void RemoveChunksAroundPosition(Vector2 pos)
	{
		int num = (int)((pos.x + 0.01f) / 10.24f);
		int num2 = (int)((pos.y + 0.01f) / 10.24f);
		if (pos.x < 0f)
		{
			num--;
		}
		if (pos.y < 0f)
		{
			num2--;
		}
		if (this.smallTest)
		{
			this.RemoveChunk(num + 1, num2);
			this.RemoveChunk(num + 2, num2);
			this.RemoveChunk(num - 1, num2);
			this.RemoveChunk(num - 2, num2);
			return;
		}
		this.RemoveChunk(num, num2);
		this.RemoveChunk(num, num2 + 1);
		this.RemoveChunk(num, num2 - 1);
		this.RemoveChunk(num, num2 + 2);
		this.RemoveChunk(num, num2 - 2);
		if (this.expandChunkArea)
		{
			this.RemoveChunk(num, num2 + 3);
			this.RemoveChunk(num, num2 - 3);
		}
		this.RemoveChunk(num + 1, num2);
		this.RemoveChunk(num + 1, num2 + 1);
		this.RemoveChunk(num + 1, num2 - 1);
		this.RemoveChunk(num + 1, num2 + 2);
		this.RemoveChunk(num + 1, num2 - 2);
		if (this.expandChunkArea)
		{
			this.RemoveChunk(num + 1, num2 + 3);
			this.RemoveChunk(num + 1, num2 - 3);
		}
		this.RemoveChunk(num - 1, num2);
		this.RemoveChunk(num - 1, num2 + 1);
		this.RemoveChunk(num - 1, num2 - 1);
		this.RemoveChunk(num - 1, num2 + 2);
		this.RemoveChunk(num - 1, num2 - 2);
		if (this.expandChunkArea)
		{
			this.RemoveChunk(num - 1, num2 + 3);
			this.RemoveChunk(num - 1, num2 - 3);
		}
		this.RemoveChunk(num + 2, num2);
		this.RemoveChunk(num + 2, num2 + 1);
		this.RemoveChunk(num + 2, num2 - 1);
		this.RemoveChunk(num + 2, num2 + 2);
		this.RemoveChunk(num + 2, num2 - 2);
		if (this.expandChunkArea)
		{
			this.RemoveChunk(num + 2, num2 + 3);
			this.RemoveChunk(num + 2, num2 - 3);
		}
		this.RemoveChunk(num - 2, num2);
		this.RemoveChunk(num - 2, num2 + 1);
		this.RemoveChunk(num - 2, num2 - 1);
		this.RemoveChunk(num - 2, num2 + 2);
		this.RemoveChunk(num - 2, num2 - 2);
		if (this.expandChunkArea)
		{
			this.RemoveChunk(num - 2, num2 + 3);
			this.RemoveChunk(num - 2, num2 - 3);
		}
		if (this.expandChunkArea)
		{
			this.RemoveChunk(num + 3, num2);
			this.RemoveChunk(num + 3, num2 + 1);
			this.RemoveChunk(num + 3, num2 - 1);
			this.RemoveChunk(num + 3, num2 + 2);
			this.RemoveChunk(num + 3, num2 - 2);
			this.RemoveChunk(num + 3, num2 + 3);
			this.RemoveChunk(num + 3, num2 - 3);
			this.RemoveChunk(num - 3, num2);
			this.RemoveChunk(num - 3, num2 + 1);
			this.RemoveChunk(num - 3, num2 - 1);
			this.RemoveChunk(num - 3, num2 + 2);
			this.RemoveChunk(num - 3, num2 - 2);
			this.RemoveChunk(num - 3, num2 + 3);
			this.RemoveChunk(num - 3, num2 - 3);
		}
	}

	public void ChunkChanges()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			int num = (int)((agent.tr.position.x + 0.01f) / 10.24f);
			int num2 = (int)((agent.tr.position.y + 0.01f) / 10.24f);
			if (agent.tr.position.x < 0f)
			{
				num--;
			}
			if (agent.tr.position.y < 0f)
			{
				num2--;
			}
			if (!this.completedFirstChunkChanges)
			{
				this.playerPrevPosX[i] = num;
				this.playerPrevPosY[i] = num2;
			}
			int num3 = 4;
			if (this.expandChunkArea)
			{
				num3 = 5;
			}
			if (num > this.playerPrevPosX[i] && num != this.playerMostRecentChunkX[i])
			{
				Debug.Log("CHANGE X: " + this.playerPrevPosX[i].ToString() + " -> " + num.ToString());
				this.UpdateGraphs(num, num2, agent);
				this.playerCurWorldPos = new Vector2((float)this.GetWorldChunkPos(num), (float)this.GetWorldChunkPos(num2));
				this.consecutiveEChanges++;
				if (this.consecutiveWChanges != 0)
				{
					this.consecutiveWChanges--;
				}
				this.consecutiveNChanges = 0;
				this.consecutiveSChanges = 0;
				if (this.consecutiveEChanges >= 2)
				{
					this.playerMostRecentChunkY[i] = -999999;
				}
				this.playerMostRecentChunkX[i] = this.playerPrevPosX[i];
				this.playerPrevPosX[i] = num;
				if (this.smallTest)
				{
					this.LoadChunk(num + 2, num2);
					this.RemoveChunk(num - 4, num2);
				}
				else
				{
					this.LoadChunk(num + 1, num2);
					this.LoadChunk(num + 1, num2 + 1);
					this.LoadChunk(num + 1, num2 - 1);
					this.LoadChunk(num + 1, num2 + 2);
					this.LoadChunk(num + 1, num2 - 2);
					if (this.expandChunkArea)
					{
						this.LoadChunk(num + 1, num2 + 3);
						this.LoadChunk(num + 1, num2 - 3);
					}
					this.LoadChunk(num + 2, num2);
					this.LoadChunk(num + 2, num2 + 1);
					this.LoadChunk(num + 2, num2 - 1);
					this.LoadChunk(num + 2, num2 + 2);
					this.LoadChunk(num + 2, num2 - 2);
					if (this.expandChunkArea)
					{
						this.LoadChunk(num + 2, num2 + 3);
						this.LoadChunk(num + 2, num2 - 3);
					}
					if (this.expandChunkArea)
					{
						this.LoadChunk(num + 3, num2);
						this.LoadChunk(num + 3, num2 + 1);
						this.LoadChunk(num + 3, num2 - 1);
						this.LoadChunk(num + 3, num2 + 2);
						this.LoadChunk(num + 3, num2 - 2);
						this.LoadChunk(num + 3, num2 + 3);
						this.LoadChunk(num + 3, num2 - 3);
					}
					List<Vector2> list = new List<Vector2>();
					for (int j = 0; j < this.chunksLoaded.Count; j++)
					{
						if (this.chunksLoaded[j].chunkX <= num - num3)
						{
							list.Add(new Vector2((float)this.chunksLoaded[j].chunkX, (float)this.chunksLoaded[j].chunkY));
						}
					}
					for (int k = 0; k < this.loadChunkQueue.Count; k++)
					{
						if (this.loadChunkQueue[k].x <= (float)(num - num3))
						{
							list.Add(this.loadChunkQueue[k]);
						}
					}
					for (int l = 0; l < list.Count; l++)
					{
						this.RemoveChunk((int)list[l].x, (int)list[l].y);
					}
				}
			}
			else if (num < this.playerPrevPosX[i] && num != this.playerMostRecentChunkX[i])
			{
				Debug.Log("CHANGE X2: " + this.playerPrevPosX[i].ToString() + " -> " + num.ToString());
				this.UpdateGraphs(num, num2, agent);
				this.playerCurWorldPos = new Vector2((float)this.GetWorldChunkPos(num), (float)this.GetWorldChunkPos(num2));
				this.consecutiveWChanges++;
				if (this.consecutiveEChanges != 0)
				{
					this.consecutiveEChanges--;
				}
				this.consecutiveNChanges = 0;
				this.consecutiveSChanges = 0;
				if (this.consecutiveWChanges >= 2)
				{
					this.playerMostRecentChunkY[i] = -999999;
				}
				this.playerMostRecentChunkX[i] = this.playerPrevPosX[i];
				this.playerPrevPosX[i] = num;
				if (this.smallTest)
				{
					this.LoadChunk(num - 2, num2);
					this.RemoveChunk(num + 4, num2);
				}
				else
				{
					this.LoadChunk(num - 1, num2);
					this.LoadChunk(num - 1, num2 + 1);
					this.LoadChunk(num - 1, num2 - 1);
					this.LoadChunk(num - 1, num2 + 2);
					this.LoadChunk(num - 1, num2 - 2);
					if (this.expandChunkArea)
					{
						this.LoadChunk(num - 1, num2 + 3);
						this.LoadChunk(num - 1, num2 - 3);
					}
					this.LoadChunk(num - 2, num2);
					this.LoadChunk(num - 2, num2 + 1);
					this.LoadChunk(num - 2, num2 - 1);
					this.LoadChunk(num - 2, num2 + 2);
					this.LoadChunk(num - 2, num2 - 2);
					if (this.expandChunkArea)
					{
						this.LoadChunk(num - 2, num2 + 3);
						this.LoadChunk(num - 2, num2 - 3);
					}
					if (this.expandChunkArea)
					{
						this.LoadChunk(num - 3, num2);
						this.LoadChunk(num - 3, num2 + 1);
						this.LoadChunk(num - 3, num2 - 1);
						this.LoadChunk(num - 3, num2 + 2);
						this.LoadChunk(num - 3, num2 - 2);
						this.LoadChunk(num - 3, num2 + 3);
						this.LoadChunk(num - 3, num2 - 3);
					}
					List<Vector2> list2 = new List<Vector2>();
					for (int m = 0; m < this.chunksLoaded.Count; m++)
					{
						if (this.chunksLoaded[m].chunkX >= num + num3)
						{
							list2.Add(new Vector2((float)this.chunksLoaded[m].chunkX, (float)this.chunksLoaded[m].chunkY));
						}
					}
					for (int n = 0; n < this.loadChunkQueue.Count; n++)
					{
						if (this.loadChunkQueue[n].x >= (float)(num + num3))
						{
							list2.Add(this.loadChunkQueue[n]);
						}
					}
					for (int num4 = 0; num4 < list2.Count; num4++)
					{
						this.RemoveChunk((int)list2[num4].x, (int)list2[num4].y);
					}
				}
			}
			if (num2 > this.playerPrevPosY[i] && num2 != this.playerMostRecentChunkY[i] && !this.smallTest)
			{
				Debug.Log("CHANGE Y: " + this.playerPrevPosY[i].ToString() + " -> " + num2.ToString());
				this.ChangeCameraZPos(agent);
				this.UpdateGraphs(num, num2, agent);
				this.playerCurWorldPos = new Vector2((float)this.GetWorldChunkPos(num), (float)this.GetWorldChunkPos(num2));
				this.consecutiveNChanges++;
				if (this.consecutiveSChanges != 0)
				{
					this.consecutiveSChanges--;
				}
				this.consecutiveEChanges = 0;
				this.consecutiveWChanges = 0;
				if (this.consecutiveNChanges >= 2)
				{
					this.playerMostRecentChunkX[i] = -999999;
				}
				this.playerMostRecentChunkY[i] = this.playerPrevPosY[i];
				this.playerPrevPosY[i] = num2;
				if (this.smallTest)
				{
					this.LoadChunk(num, num2 + 2);
					this.RemoveChunk(num, num2 - 3);
				}
				else
				{
					this.LoadChunk(num, num2 + 1);
					this.LoadChunk(num + 1, num2 + 1);
					this.LoadChunk(num - 1, num2 + 1);
					this.LoadChunk(num + 2, num2 + 1);
					this.LoadChunk(num - 2, num2 + 1);
					if (this.expandChunkArea)
					{
						this.LoadChunk(num + 3, num2 + 1);
						this.LoadChunk(num - 3, num2 + 1);
					}
					this.LoadChunk(num, num2 + 2);
					this.LoadChunk(num + 1, num2 + 2);
					this.LoadChunk(num - 1, num2 + 2);
					this.LoadChunk(num + 2, num2 + 2);
					this.LoadChunk(num - 2, num2 + 2);
					if (this.expandChunkArea)
					{
						this.LoadChunk(num + 3, num2 + 2);
						this.LoadChunk(num - 3, num2 + 2);
					}
					if (this.expandChunkArea)
					{
						this.LoadChunk(num, num2 + 3);
						this.LoadChunk(num + 1, num2 + 3);
						this.LoadChunk(num - 1, num2 + 3);
						this.LoadChunk(num + 2, num2 + 3);
						this.LoadChunk(num - 2, num2 + 3);
						this.LoadChunk(num + 3, num2 + 3);
						this.LoadChunk(num - 3, num2 + 3);
					}
					List<Vector2> list3 = new List<Vector2>();
					for (int num5 = 0; num5 < this.chunksLoaded.Count; num5++)
					{
						if (this.chunksLoaded[num5].chunkY <= num2 - num3)
						{
							list3.Add(new Vector2((float)this.chunksLoaded[num5].chunkX, (float)this.chunksLoaded[num5].chunkY));
						}
					}
					for (int num6 = 0; num6 < this.loadChunkQueue.Count; num6++)
					{
						if (this.loadChunkQueue[num6].y <= (float)(num2 - num3))
						{
							list3.Add(this.loadChunkQueue[num6]);
						}
					}
					for (int num7 = 0; num7 < list3.Count; num7++)
					{
						this.RemoveChunk((int)list3[num7].x, (int)list3[num7].y);
					}
				}
			}
			else if (num2 < this.playerPrevPosY[i] && num2 != this.playerMostRecentChunkY[i] && !this.smallTest)
			{
				Debug.Log("CHANGE Y2: " + this.playerPrevPosY[i].ToString() + " -> " + num2.ToString());
				this.ChangeCameraZPos(agent);
				this.UpdateGraphs(num, num2, agent);
				this.playerCurWorldPos = new Vector2((float)this.GetWorldChunkPos(num), (float)this.GetWorldChunkPos(num2));
				this.consecutiveSChanges++;
				if (this.consecutiveNChanges != 0)
				{
					this.consecutiveNChanges--;
				}
				this.consecutiveEChanges = 0;
				this.consecutiveWChanges = 0;
				if (this.consecutiveSChanges >= 2)
				{
					this.playerMostRecentChunkX[i] = -999999;
				}
				this.playerMostRecentChunkY[i] = this.playerPrevPosY[i];
				this.playerPrevPosY[i] = num2;
				if (this.smallTest)
				{
					this.LoadChunk(num, num2 - 2);
					this.RemoveChunk(num, num2 + 3);
				}
				else
				{
					this.LoadChunk(num, num2 - 1);
					this.LoadChunk(num + 1, num2 - 1);
					this.LoadChunk(num - 1, num2 - 1);
					this.LoadChunk(num + 2, num2 - 1);
					this.LoadChunk(num - 2, num2 - 1);
					if (this.expandChunkArea)
					{
						this.LoadChunk(num + 3, num2 - 1);
						this.LoadChunk(num - 3, num2 - 1);
					}
					this.LoadChunk(num, num2 - 2);
					this.LoadChunk(num + 1, num2 - 2);
					this.LoadChunk(num - 1, num2 - 2);
					this.LoadChunk(num + 2, num2 - 2);
					this.LoadChunk(num - 2, num2 - 2);
					if (this.expandChunkArea)
					{
						this.LoadChunk(num + 3, num2 - 2);
						this.LoadChunk(num - 3, num2 - 2);
					}
					if (this.expandChunkArea)
					{
						this.LoadChunk(num, num2 - 3);
						this.LoadChunk(num + 1, num2 - 3);
						this.LoadChunk(num - 1, num2 - 3);
						this.LoadChunk(num + 2, num2 - 3);
						this.LoadChunk(num - 2, num2 - 3);
						this.LoadChunk(num + 3, num2 - 3);
						this.LoadChunk(num - 3, num2 - 3);
					}
					List<Vector2> list4 = new List<Vector2>();
					for (int num8 = 0; num8 < this.chunksLoaded.Count; num8++)
					{
						if (this.chunksLoaded[num8].chunkY >= num2 + num3)
						{
							list4.Add(new Vector2((float)this.chunksLoaded[num8].chunkX, (float)this.chunksLoaded[num8].chunkY));
						}
					}
					for (int num9 = 0; num9 < this.loadChunkQueue.Count; num9++)
					{
						if (this.loadChunkQueue[num9].y >= (float)(num2 + num3))
						{
							list4.Add(this.loadChunkQueue[num9]);
						}
					}
					for (int num10 = 0; num10 < list4.Count; num10++)
					{
						this.RemoveChunk((int)list4[num10].x, (int)list4[num10].y);
					}
				}
			}
		}
		if (!this.completedFirstChunkChanges)
		{
			this.completedFirstChunkChanges = true;
		}
	}

	public void LoadChunk(int posX, int posY)
	{
		WorldChunk worldChunk = null;
		int worldChunkPos = this.GetWorldChunkPos(posX);
		int worldChunkPos2 = this.GetWorldChunkPos(posY);
		int chunkID = this.GetChunkID(worldChunkPos, worldChunkPos2);
		try
		{
			worldChunk = this.worldChunks[worldChunkPos, worldChunkPos2];
		}
		catch
		{
			return;
		}
		this.SetupChunkWorld(worldChunkPos, worldChunkPos2, chunkID);
		if (worldChunk.chunkShape == 5)
		{
			if (worldChunk.chunkRotate == 0)
			{
				if (worldChunk.chunkCorner == 0)
				{
					this.SetupChunkWorld(worldChunkPos, worldChunkPos2 + 1, chunkID);
				}
				else if (worldChunk.chunkCorner == 1)
				{
					this.SetupChunkWorld(worldChunkPos, worldChunkPos2 - 1, chunkID);
				}
			}
			else if (worldChunk.chunkRotate == 1)
			{
				if (worldChunk.chunkCorner == 0)
				{
					this.SetupChunkWorld(worldChunkPos + 1, worldChunkPos2, chunkID);
				}
				else if (worldChunk.chunkCorner == 1)
				{
					this.SetupChunkWorld(worldChunkPos - 1, worldChunkPos2, chunkID);
				}
			}
		}
		else if (worldChunk.chunkShape == 6)
		{
			if (worldChunk.chunkCorner == 0)
			{
				this.SetupChunkWorld(worldChunkPos + 1, worldChunkPos2, chunkID);
				this.SetupChunkWorld(worldChunkPos, worldChunkPos2 + 1, chunkID);
				this.SetupChunkWorld(worldChunkPos + 1, worldChunkPos2 + 1, chunkID);
			}
			else if (worldChunk.chunkCorner == 1)
			{
				this.SetupChunkWorld(worldChunkPos - 1, worldChunkPos2, chunkID);
				this.SetupChunkWorld(worldChunkPos - 1, worldChunkPos2 + 1, chunkID);
				this.SetupChunkWorld(worldChunkPos, worldChunkPos2 + 1, chunkID);
			}
			else if (worldChunk.chunkCorner == 2)
			{
				this.SetupChunkWorld(worldChunkPos, worldChunkPos2 - 1, chunkID);
				this.SetupChunkWorld(worldChunkPos + 1, worldChunkPos2 - 1, chunkID);
				this.SetupChunkWorld(worldChunkPos + 1, worldChunkPos2, chunkID);
			}
			else if (worldChunk.chunkCorner == 3)
			{
				this.SetupChunkWorld(worldChunkPos - 1, worldChunkPos2 - 1, chunkID);
				this.SetupChunkWorld(worldChunkPos, worldChunkPos2 - 1, chunkID);
				this.SetupChunkWorld(worldChunkPos - 1, worldChunkPos2, chunkID);
			}
		}
		Vector2 vector = new Vector2((float)posX, (float)posY);
		if (!this.loadChunkQueue.Contains(vector))
		{
			this.loadChunkQueue.Add(vector);
			if (this.settingUpChunksAroundPosition)
			{
				this.loadChunksAroundPositionQueue.Add(vector);
			}
			if (this.destroyChunkQueue.Contains(vector) && this.destroyingChunk != vector)
			{
				this.destroyChunkQueue.Remove(vector);
			}
		}
	}

	public bool CanRemoveChunk(int posX, int posY, List<Vector2> chunkPositions, bool transformToWorld)
	{
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < chunkPositions.Count; i++)
		{
			if (transformToWorld)
			{
				list.Add(new Vector2((float)this.GetWorldChunkPos((int)chunkPositions[i].x), (float)this.GetWorldChunkPos((int)chunkPositions[i].y)));
			}
			else
			{
				list.Add(chunkPositions[i]);
			}
		}
		Vector2 vector = new Vector2((float)this.GetWorldChunkPos(posX), (float)this.GetWorldChunkPos(posY));
		bool flag = true;
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			flag = false;
			int num = (int)((this.gc.playerAgentList[j].tr.position.x + 0.01f) / 10.24f);
			int num2 = (int)((this.gc.playerAgentList[j].tr.position.y + 0.01f) / 10.24f);
			if (this.gc.playerAgentList[j].tr.position.x < 0f)
			{
				num--;
			}
			if (this.gc.playerAgentList[j].tr.position.y < 0f)
			{
				num2--;
			}
			int num3 = 4;
			if (this.expandChunkArea)
			{
				num3 = 5;
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k] == vector)
				{
					WorldChunk worldChunk = this.worldChunks[this.GetWorldChunkPos(posX), this.GetWorldChunkPos(posY)];
					this.tempRemoveX = posX;
					this.tempRemoveY = posY;
					if (worldChunk.chunkShape == 5)
					{
						if (worldChunk.chunkRotate == 0)
						{
							if (worldChunk.chunkCorner == 0)
							{
								if (num >= posX + num3 || num2 > posY + num3 || num <= posX - num3 || num2 <= posY - num3)
								{
									flag = true;
								}
							}
							else
							{
								this.tempRemoveY--;
								if (num >= posX + num3 || num2 >= posY + num3 || num <= posX - num3 || num2 < posY - num3)
								{
									flag = true;
								}
							}
						}
						else if (worldChunk.chunkCorner == 0)
						{
							if (num > posX + num3 || num2 >= posY + num3 || num <= posX - num3 || num2 <= posY - num3)
							{
								flag = true;
							}
						}
						else
						{
							this.tempRemoveX--;
							if (num >= posX + num3 || num2 >= posY + num3 || num < posX - num3 || num2 <= posY - num3)
							{
								flag = true;
							}
						}
					}
					else if (worldChunk.chunkShape == 6)
					{
						if (worldChunk.chunkCorner == 0)
						{
							if (num > posX + num3 || num2 > posY + num3 || num <= posX - num3 || num2 <= posY - num3)
							{
								flag = true;
							}
						}
						else if (worldChunk.chunkCorner == 1)
						{
							this.tempRemoveX--;
							if (num >= posX + num3 || num2 > posY + num3 || num < posX - num3 || num2 <= posY - num3)
							{
								flag = true;
							}
						}
						else if (worldChunk.chunkCorner == 2)
						{
							this.tempRemoveY--;
							if (num > posX + num3 || num2 >= posY + num3 || num <= posX - num3 || num2 < posY - num3)
							{
								flag = true;
							}
						}
						else if (worldChunk.chunkCorner == 3)
						{
							this.tempRemoveX--;
							this.tempRemoveY--;
							if (num >= posX + num3 || num2 >= posY + num3 || num < posX - num3 || num2 < posY - num3)
							{
								flag = true;
							}
						}
					}
					else if (num >= posX + num3 || num2 >= posY + num3 || num <= posX - num3 || num2 <= posY - num3)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return flag;
	}

	public void RemoveChunk(int posX, int posY)
	{
		Vector2 vector = new Vector2((float)posX, (float)posY);
		bool flag = false;
		if (this.CanRemoveChunk(posX, posY, this.loadChunkQueue, true))
		{
			if (this.loadingChunk == vector)
			{
				this.removeAfterLoad = vector;
			}
			else
			{
				this.loadChunkQueue.Remove(vector);
				this.loadChunksAroundPositionQueue.Remove(vector);
			}
			flag = true;
		}
		if (!flag && this.CanRemoveChunk(posX, posY, this.worldChunkPositions, false))
		{
			Vector2 vector2 = new Vector2((float)posX, (float)posY);
			if (!this.destroyChunkQueue.Contains(vector2))
			{
				this.destroyChunkQueue.Add(vector2);
				this.destroyChunkQueueTempPos.Add(new Vector2((float)this.tempRemoveX, (float)this.tempRemoveY));
				if (this.loadChunkQueue.Contains(new Vector2((float)posX, (float)posY)) && this.loadingChunk != new Vector2((float)posX, (float)posY))
				{
					this.loadChunkQueue.Remove(new Vector2((float)posX, (float)posY));
					this.loadChunksAroundPositionQueue.Remove(new Vector2((float)posX, (float)posY));
				}
			}
		}
	}

	public void EnterBuilding(Agent myPlayer)
	{
		myPlayer.enteringBuilding = true;
		myPlayer.Teleport(new Vector3(myPlayer.tr.position.x + 960f, myPlayer.tr.position.y + 960f, 0f), true, false);
	}

	private void Update()
	{
		if (this.gc.loadCompleteReally)
		{
			if (!this.setupInitialChunks)
			{
				this.SetupChunksAroundPosition(this.gc.playerAgent, this.gc.playerAgent.tr.position, true);
			}
			if (this.quickLoadChunks && this.loadChunkQueue.Count == 0)
			{
				this.quickLoadChunks = false;
			}
			this.ChunkChanges();
			bool flag = false;
			while (this.loadChunkQueue.Count > 0 && !flag)
			{
				flag = true;
				bool flag2 = true;
				if (this.destroyChunkQueue.Count > 0 && this.destroyChunkQueue[0] == this.loadingChunk)
				{
					flag2 = false;
				}
				if (this.loadChunkQueue[0] != this.loadingChunk && flag2)
				{
					List<Vector2> list = new List<Vector2>();
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						float num = (this.gc.playerAgentList[i].tr.position.x + 0.01f) / 10.24f;
						float num2 = (this.gc.playerAgentList[i].tr.position.y + 0.01f) / 10.24f;
						if (this.gc.playerAgentList[i].tr.position.x < 0f)
						{
							num -= 1f;
						}
						if (this.gc.playerAgentList[i].tr.position.y < 0f)
						{
							num2 -= 1f;
						}
						Vector2 vector = new Vector2(num, num2);
						list.Add(vector);
					}
					Vector2 vector2 = this.loadChunkQueue[0];
					for (int j = 0; j < this.loadChunkQueue.Count; j++)
					{
						for (int k = 0; k < list.Count; k++)
						{
							if (Vector2.Distance(new Vector2(this.loadChunkQueue[j].x + 0.5f, this.loadChunkQueue[j].y + 0.5f), list[k]) < Vector2.Distance(new Vector2(vector2.x + 0.5f, vector2.y + 0.5f), list[k]))
							{
								vector2 = this.loadChunkQueue[j];
							}
						}
					}
					this.loadChunkQueue.Remove(vector2);
					this.loadChunksAroundPositionQueue.Remove(vector2);
					this.loadChunkQueue.Insert(0, vector2);
					int num3 = (int)this.loadChunkQueue[0].x;
					int num4 = (int)this.loadChunkQueue[0].y;
					int worldChunkPos = this.GetWorldChunkPos(num3);
					int worldChunkPos2 = this.GetWorldChunkPos(num4);
					if (this.worldChunkPositions.Contains(new Vector2((float)worldChunkPos, (float)worldChunkPos2)))
					{
						this.loadingChunk = new Vector2(-99999f, -99999f);
						this.loadChunkQueue.RemoveAt(0);
						flag = false;
					}
					else
					{
						base.StartCoroutine(this.SpawnChunk(num3, num4));
					}
				}
			}
			if (this.destroyChunkQueue.Count > 0)
			{
				bool flag3 = true;
				if (this.loadChunkQueue.Count > 0 && this.loadChunkQueue[0] == this.destroyingChunk)
				{
					flag3 = false;
				}
				if (this.destroyChunkQueue[0] != this.destroyingChunk && flag3)
				{
					bool flag4 = false;
					int l = 0;
					while (l < this.chunksLoaded.Count)
					{
						if ((float)this.chunksLoaded[l].chunkX == this.destroyChunkQueueTempPos[0].x && (float)this.chunksLoaded[l].chunkY == this.destroyChunkQueueTempPos[0].y)
						{
							flag4 = true;
							if (this.chunksLoaded[l].chunkID != this.curLoadingChunkID)
							{
								base.StartCoroutine(this.DestroyChunk(this.chunksLoaded[l], (int)this.destroyChunkQueue[0].x, (int)this.destroyChunkQueue[0].y));
								break;
							}
							Debug.LogError(string.Concat(new string[]
							{
								"OMGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGG  - ",
								this.chunksLoaded[l].chunkX.ToString(),
								", ",
								this.chunksLoaded[l].chunkY.ToString(),
								" - ",
								this.chunksLoaded[l].chunkID.ToString(),
								" - ",
								this.chunksLoaded[l].shape.ToString()
							}));
							break;
						}
						else
						{
							l++;
						}
					}
					if (!flag4)
					{
						if (!this.gc.playerAgent.teleporting)
						{
							string[] array = new string[6];
							array[0] = "REMOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOVE  - ";
							int num5 = 1;
							Vector2 vector3 = this.destroyChunkQueue[0];
							array[num5] = vector3.x.ToString();
							array[2] = ", ";
							int num6 = 3;
							vector3 = this.destroyChunkQueue[0];
							array[num6] = vector3.y.ToString();
							array[4] = " - ";
							array[5] = this.destroyChunkQueue.Count.ToString();
							Debug.LogError(string.Concat(array));
						}
						this.destroyChunkQueue.RemoveAt(0);
						this.destroyChunkQueueTempPos.RemoveAt(0);
					}
				}
			}
		}
	}
}
