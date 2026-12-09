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

	public bool didSpawn;

	public bool spawningStreamingObjectReal;

	public List<int> playerPrevPosX;

	public List<int> playerPrevPosY;

	public int chunkIDTotal;

	public List<int> playerMostRecentChunkX;

	public List<int> playerMostRecentChunkY;

	public List<Vector2> loadChunkQueue;

	public List<Vector2> destroyChunkQueue;

	public List<Vector2> destroyChunkQueueTempPos;

	public Vector2 loadingChunk;

	public Vector2 destroyingChunk;

	public Vector2 removeAfterLoad;

	public List<Chunk> chunksLoaded;

	public List<StreamingTilemaps> tilemaps;

	public List<StreamingTilemaps> tilemapsLarge;

	public List<StreamingTilemaps> tilemapsLong0;

	public List<StreamingTilemaps> tilemapsLong1;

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

	public bool usePools;

	public bool useWorldGen;

	public bool settingUpPools;

	private List<string> worldKeyList = new List<string>();

	private bool setupInitialChunks;

	private bool quickLoadChunks;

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
		this.useWorldGen = false;
		this.RevertAllVars();
		if (this.gc.streamingWorld && this.useWorldGen)
		{
			this.gc.loadLevel.randomSeedNum = this.gc.seedString.GetHashCode();
			this.gc.loadLevel.randomSeedLetter = this.gc.seedString;
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum);
			this.gc.streamingGen.CreateInitialMap();
			this.gc.streamingGen.FillMapChunks();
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
		this.chunkIDTotal = 0;
		this.loadChunkQueue = new List<Vector2>();
		this.destroyChunkQueue = new List<Vector2>();
		this.destroyChunkQueueTempPos = new List<Vector2>();
		this.loadingChunk = new Vector2(-99999f, -99999f);
		this.destroyingChunk = new Vector2(-99999f, -99999f);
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
		this.tileArrays = new List<StreamingTileArray>();
		this.tileArrayPool = new List<StreamingTileArray>();
		this.worldChunkPositions = new List<Vector2>();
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
		this.worldChunks = new WorldChunk[160, 160];
		int num = 0;
		if (this.useWorldGen)
		{
			for (int k = 0; k < 32; k++)
			{
				for (int l = 0; l < 32; l++)
				{
					this.worldChunks[k, l] = new WorldChunk();
					this.worldChunks[k, l].chunkName = "BorderWall";
					num++;
				}
			}
		}
		else
		{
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
			}
			else if (num2 == 2)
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
			}
			else if (num2 == 3)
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
		float chunkStartTime = Time.realtimeSinceStartup;
		float maxChunkTime = 0.02f;
		TileData myTileData = new TileData();
		for (int i = 0; i < 10; i++)
		{
			for (int j = 0; j < 9; j++)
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
				for (int z = 0; z < numWalls; z++)
				{
					this.gc.poolsScene.SpawnWall(false, wallMaterialType.None, Vector2.zero, myTileData, i, j, false);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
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
		string text = string.Empty;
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
				this.chunkIDTotal = 0;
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
		}
		else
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
		Vector2 vector2 = this.gc.objectVars.SetInitialPos(spawnPosition, vector, objectType, string.Empty, 0, 0, 0);
		string objectPrefabName = this.gc.poolsScene.GetObjectPrefabName(objectType, spawnPosition, string.Empty, 0);
		GameObject gameObject = this.gr.objectPrefabDic[objectPrefabName];
		spawnPosition = new Vector2(spawnPosition.x + vector2.x, spawnPosition.y + vector2.y);
		Vector3 vector3 = new Vector3(spawnPosition.x, spawnPosition.y, this.AdjustZ(spawnPosition));
		WorldDataObject chunkWorldDataObject = this.gc.saveLoadStreaming.GetChunkWorldDataObject((int)myStreamingTileArray.worldChunkPos.x, (int)myStreamingTileArray.worldChunkPos.y);
		if (chunkWorldDataObject != null)
		{
			int objectElementInWorldDataObject = this.gc.saveLoadStreaming.GetObjectElementInWorldDataObject(chunkWorldDataObject, tileData.posX, tileData.posY);
			if (objectElementInWorldDataObject != -99 && chunkWorldDataObject.destroyedList[objectElementInWorldDataObject])
			{
				flag = false;
			}
		}
		if (flag)
		{
			GameObject gameObject2 = this.gc.poolsScene.SpawnObjectReal(objectPrefabName, gameObject, vector3);
			gameObject2.transform.SetParent(this.gc.wallsNest.transform);
			gameObject2.name = string.Concat(new object[] { "(", i, ".", j, ") ", gameObject.name });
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
		}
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
		WorldChunk myWorldChunk = null;
		ChunkData chunkDataBasic = null;
		string myChunkName = "Bank_010";
		int worldChunkPosX = this.GetWorldChunkPos(xPos);
		int worldChunkPosY = this.GetWorldChunkPos(yPos);
		int chunkID = this.GetChunkID(worldChunkPosX, worldChunkPosY);
		myWorldChunk = this.worldChunks[worldChunkPosX, worldChunkPosY];
		Debug.LogError(string.Concat(new object[]
		{
			"WorldChunk: ", myWorldChunk.chunkName, " - ", worldChunkPosX, ",", worldChunkPosY, " - ", myWorldChunk.chunkShape, " - ", myWorldChunk.chunkRotate,
			" - ", myWorldChunk.chunkDirX, " - ", myWorldChunk.chunkDirY, " - ", myWorldChunk.chunkCorner
		}));
		this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)worldChunkPosY));
		if (myWorldChunk.chunkShape == 5)
		{
			if (myWorldChunk.chunkRotate == 0)
			{
				if (myWorldChunk.chunkCorner == 0)
				{
					this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
				}
				else if (myWorldChunk.chunkCorner == 1)
				{
					myWorldChunk = this.worldChunks[worldChunkPosX, worldChunkPosY - 1];
					yPos--;
					this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
					worldChunkPosY--;
				}
			}
			else if (myWorldChunk.chunkRotate == 1)
			{
				if (myWorldChunk.chunkCorner == 0)
				{
					this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
				}
				else if (myWorldChunk.chunkCorner == 1)
				{
					myWorldChunk = this.worldChunks[worldChunkPosX - 1, worldChunkPosY];
					xPos--;
					this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
					worldChunkPosX--;
				}
			}
		}
		else if (myWorldChunk.chunkShape == 6)
		{
			if (myWorldChunk.chunkCorner == 0)
			{
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
				this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)(worldChunkPosY + 1)));
			}
			else if (myWorldChunk.chunkCorner == 1)
			{
				myWorldChunk = this.worldChunks[worldChunkPosX - 1, worldChunkPosY];
				xPos--;
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)(worldChunkPosY + 1)));
				this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
				worldChunkPosX--;
			}
			else if (myWorldChunk.chunkCorner == 2)
			{
				myWorldChunk = this.worldChunks[worldChunkPosX, worldChunkPosY - 1];
				yPos--;
				this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
				worldChunkPosY--;
			}
			else if (myWorldChunk.chunkCorner == 3)
			{
				myWorldChunk = this.worldChunks[worldChunkPosX - 1, worldChunkPosY - 1];
				xPos--;
				yPos--;
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Add(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Add(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
				worldChunkPosX--;
				worldChunkPosY--;
			}
		}
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.worldKeyList.Count; i++)
			{
				while (!this.gc.saveLoadStreaming.allWorldDataUnmodified.ContainsKey(this.worldKeyList[i]))
				{
					yield return null;
				}
			}
			this.worldKeyList.Clear();
			string myKey = worldChunkPosX.ToString() + "," + worldChunkPosY.ToString();
			if (this.gc.saveLoadStreaming.allWorldDataUnmodified.ContainsKey(myKey))
			{
				chunkID = this.gc.saveLoadStreaming.allWorldDataUnmodified[myKey].chunkID;
			}
		}
		int randomSeedNum = int.Parse(worldChunkPosX + string.Empty + worldChunkPosY);
		myChunkName = myWorldChunk.chunkName;
		for (int num = 0; num < this.gc.chunkLoadBasic.chunkListBasic.Count; num++)
		{
			if (this.gc.chunkLoadBasic.chunkListBasic[num].chunkName == myChunkName)
			{
				chunkDataBasic = this.gc.chunkLoadBasic.chunkListBasic[num];
				break;
			}
		}
		if (chunkDataBasic == null)
		{
			chunkDataBasic = new ChunkData();
			chunkDataBasic.chunkName = myWorldChunk.chunkName;
			chunkDataBasic.description = myWorldChunk.chunkName;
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
		int chunkShape = chunkDataBasic.shape;
		int chunkRotate = myWorldChunk.chunkRotate;
		int chunkDirX = myWorldChunk.chunkDirX;
		int chunkDirY = myWorldChunk.chunkDirY;
		int difficultyLevel = myWorldChunk.difficultyLevel;
		GameObject tilemapStreamingObject = null;
		this.SetChunkSizes(chunkShape, chunkRotate);
		if (chunkShape == 5)
		{
			if (chunkRotate == 0)
			{
				if (this.tilemapLong0Iterator >= this.tilemapLong0Count)
				{
					tilemapStreamingObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLong0).gameObject;
					this.tilemapLong0List.Add(tilemapStreamingObject);
					this.tilemapLong0Count++;
				}
				this.tilemapLong0List[this.tilemapLong0Iterator].SetActive(true);
				tilemapStreamingObject = this.tilemapLong0List[this.tilemapLong0Iterator];
				this.tilemapLong0Iterator++;
			}
			else
			{
				if (this.tilemapLong1Iterator >= this.tilemapLong1Count)
				{
					tilemapStreamingObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLong1).gameObject;
					this.tilemapLong1List.Add(tilemapStreamingObject);
					this.tilemapLong1Count++;
				}
				this.tilemapLong1List[this.tilemapLong1Iterator].SetActive(true);
				tilemapStreamingObject = this.tilemapLong1List[this.tilemapLong1Iterator];
				this.tilemapLong1Iterator++;
			}
		}
		else if (chunkShape == 6)
		{
			if (this.tilemapLargeIterator >= this.tilemapLargeCount)
			{
				tilemapStreamingObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefabLarge).gameObject;
				this.tilemapLargeList.Add(tilemapStreamingObject);
				this.tilemapLargeCount++;
			}
			this.tilemapLargeList[this.tilemapLargeIterator].SetActive(true);
			tilemapStreamingObject = this.tilemapLargeList[this.tilemapLargeIterator];
			this.tilemapLargeIterator++;
		}
		else
		{
			if (this.tilemapNormalIterator >= this.tilemapNormalCount)
			{
				tilemapStreamingObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefab).gameObject;
				this.tilemapNormalList.Add(tilemapStreamingObject);
				this.tilemapNormalCount++;
			}
			this.tilemapNormalList[this.tilemapNormalIterator].SetActive(true);
			tilemapStreamingObject = this.tilemapNormalList[this.tilemapNormalIterator];
			this.tilemapNormalIterator++;
		}
		tk2dTileMap tilemapWalls = tilemapStreamingObject.transform.Find("TileMapWalls").GetComponent<tk2dTileMap>();
		tk2dTileMap tilemapWallTops = tilemapStreamingObject.transform.Find("TileMapWallTops").GetComponent<tk2dTileMap>();
		tk2dTileMap tilemapFloors = tilemapStreamingObject.transform.Find("TileMapFloors").GetComponent<tk2dTileMap>();
		tk2dTileMap tilemapFloors2 = tilemapStreamingObject.transform.Find("TileMapFloors2").GetComponent<tk2dTileMap>();
		tk2dTileMap tilemapFloors3 = tilemapStreamingObject.transform.Find("TileMapFloors3").GetComponent<tk2dTileMap>();
		tk2dTileMap tilemapFloors4 = tilemapStreamingObject.transform.Find("TileMapFloors4").GetComponent<tk2dTileMap>();
		tk2dTileMap tilemapLiquid = tilemapStreamingObject.transform.Find("TileMapLiquid").GetComponent<tk2dTileMap>();
		tk2dTileMap tilemapShadows = tilemapStreamingObject.transform.Find("TileMapShadows").GetComponent<tk2dTileMap>();
		tilemapWalls.transform.position = new Vector3(tilemapWalls.transform.position.x, tilemapWalls.transform.position.y, -0.2f);
		tilemapWallTops.transform.position = new Vector3(tilemapWallTops.transform.position.x, tilemapWallTops.transform.position.y, -0.2f);
		tilemapFloors.transform.position = new Vector3(tilemapFloors.transform.position.x, tilemapFloors.transform.position.y, -0.002f);
		tilemapFloors2.transform.position = new Vector3(tilemapFloors2.transform.position.x, tilemapFloors2.transform.position.y, -0.001f);
		tilemapFloors3.transform.position = new Vector3(tilemapFloors3.transform.position.x, tilemapFloors3.transform.position.y, -0.003f);
		tilemapFloors4.transform.position = new Vector3(tilemapFloors4.transform.position.x, tilemapFloors4.transform.position.y, -0.005f);
		tilemapLiquid.transform.position = new Vector3(tilemapLiquid.transform.position.x, tilemapLiquid.transform.position.y, -0.007f);
		tilemapShadows.transform.position = new Vector3(tilemapShadows.transform.position.x, tilemapShadows.transform.position.y, -0.4f);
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
		float zPos = myNewPos.y * 100f / 100000f;
		tilemapStreamingObject.transform.position = new Vector3(myNewPos.x - this.gc.loadLevel.halfChunkSize - 0.32f, myNewPos.y - this.gc.loadLevel.halfChunkSize - 0.32f, zPos);
		GameObject myPlayfieldChunk = null;
		if (this.chunkObjectIterator >= this.chunkObjectCount)
		{
			myPlayfieldChunk = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.readChunks.chunkPrefab, base.transform.position, base.transform.rotation);
			this.chunkObjectList.Add(myPlayfieldChunk);
			this.chunkObjectCount++;
		}
		else
		{
			Chunk chunk = this.chunkObjectList[this.chunkObjectIterator].GetComponent<Chunk>();
			chunk = new Chunk();
		}
		this.chunkObjectList[this.chunkObjectIterator].SetActive(true);
		myPlayfieldChunk = this.chunkObjectList[this.chunkObjectIterator];
		this.chunkObjectIterator++;
		Chunk myPlayfieldChunkReal = myPlayfieldChunk.GetComponent<Chunk>();
		this.chunksLoaded.Add(myPlayfieldChunkReal);
		myPlayfieldChunk.name = chunkDataBasic.chunkName;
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
		myStreamingTilemaps.tilemapStreamingObjects.Add(tilemapStreamingObject);
		if (chunkShape != 5 && chunkShape != 6)
		{
			for (int num2 = 0; num2 < this.tilemaps.Count; num2++)
			{
				StreamingTilemaps streamingTilemaps = this.tilemaps[num2];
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
		myStreamingTilemaps.tilemapWalls = tilemapWalls;
		myStreamingTilemaps.tilemapWallTops = tilemapWallTops;
		myStreamingTilemaps.tilemapFloors = tilemapFloors;
		myStreamingTilemaps.tilemapFloors2 = tilemapFloors2;
		myStreamingTilemaps.tilemapFloors3 = tilemapFloors3;
		myStreamingTilemaps.tilemapFloors4 = tilemapFloors4;
		myStreamingTilemaps.tilemapLiquid = tilemapLiquid;
		myStreamingTilemaps.tilemapShadows = tilemapShadows;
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
		bool setupNewStreamingTileArray = false;
		if (this.usePools)
		{
			if (this.streamingTileArrayPoolIterator >= this.streamingTileArrayPoolCount)
			{
				streamingTileArray = new StreamingTileArray();
				this.tileArrayPool.Add(streamingTileArray);
				this.streamingTileArrayPoolCount++;
				setupNewStreamingTileArray = true;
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
			bool flag = false;
			for (int num3 = 0; num3 < this.tileArrays.Count; num3++)
			{
				if (this.tileArrays[num3].pos.x == (float)xPos && this.tileArrays[num3].pos.y == (float)yPos)
				{
					this.tileArrays[num3] = streamingTileArray;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.tileArrays.Add(streamingTileArray);
			}
		}
		if (this.usePools && !setupNewStreamingTileArray)
		{
			for (int num4 = 0; num4 < this.chunkSizeX; num4++)
			{
				for (int num5 = 0; num5 < this.chunkSizeY; num5++)
				{
					this.gc.tileInfo.RevertTileData(streamingTileArray.tileArray[num4, num5]);
					streamingTileArray.tileArray[num4, num5].chunkID = chunkID;
				}
			}
		}
		else
		{
			streamingTileArray.tileArray = new TileData[this.chunkSizeX, this.chunkSizeY];
			for (int num6 = 0; num6 < this.chunkSizeX; num6++)
			{
				for (int num7 = 0; num7 < this.chunkSizeY; num7++)
				{
					streamingTileArray.tileArray[num6, num7] = new TileData();
					streamingTileArray.tileArray[num6, num7].chunkID = chunkID;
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
			for (int num8 = 0; num8 < this.tileArrays.Count; num8++)
			{
				StreamingTileArray streamingTileArray2 = this.tileArrays[num8];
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
		myPlayfieldChunk.transform.position = myNewPos;
		myPlayfieldChunk.transform.SetParent(this.gc.chunksNest.transform);
		myPlayfieldChunk.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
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
		if (chunkShape == 5)
		{
			bool flag2 = false;
			Vector2 vector = myNewPos;
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector, Quaternion.identity, myPlayfieldChunk.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash1);
				this.leashCount++;
			}
			else
			{
				flag2 = true;
			}
			myPlayfieldChunkReal.chunkLeash1 = this.leashList[this.leashIterator];
			if (flag2)
			{
				myPlayfieldChunkReal.chunkLeash1.transform.position = vector;
				myPlayfieldChunkReal.chunkLeash1.transform.SetParent(myPlayfieldChunk.transform);
			}
			myPlayfieldChunkReal.chunkLeash1Tr = myPlayfieldChunkReal.chunkLeash1.transform.position;
			myPlayfieldChunkReal.chunkLeash1.SetActive(true);
			this.leashIterator++;
			flag2 = false;
			vector = new Vector2(myNewPos.x, myNewPos.y + this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector, Quaternion.identity, myPlayfieldChunk.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash2);
				this.leashCount++;
			}
			else
			{
				flag2 = true;
			}
			myPlayfieldChunkReal.chunkLeash2 = this.leashList[this.leashIterator];
			if (flag2)
			{
				myPlayfieldChunkReal.chunkLeash2.transform.position = vector;
				myPlayfieldChunkReal.chunkLeash2.transform.SetParent(myPlayfieldChunk.transform);
			}
			myPlayfieldChunkReal.chunkLeash2Tr = myPlayfieldChunkReal.chunkLeash2.transform.position;
			myPlayfieldChunkReal.chunkLeash2.SetActive(true);
			this.leashIterator++;
			flag2 = false;
			vector = new Vector2(myNewPos.x, myNewPos.y - this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector, Quaternion.identity, myPlayfieldChunk.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash3);
				this.leashCount++;
			}
			else
			{
				flag2 = true;
			}
			myPlayfieldChunkReal.chunkLeash3 = this.leashList[this.leashIterator];
			if (flag2)
			{
				myPlayfieldChunkReal.chunkLeash3.transform.position = vector;
				myPlayfieldChunkReal.chunkLeash3.transform.SetParent(myPlayfieldChunk.transform);
			}
			myPlayfieldChunkReal.chunkLeash3Tr = myPlayfieldChunkReal.chunkLeash3.transform.position;
			myPlayfieldChunkReal.chunkLeash3.SetActive(true);
			this.leashIterator++;
		}
		else if (chunkShape == 6)
		{
			bool flag3 = false;
			Vector2 vector2 = myNewPos;
			vector2 = new Vector2(myNewPos.x + this.gc.loadLevel.halfChunkSize, myNewPos.y + this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector2, Quaternion.identity, myPlayfieldChunk.transform);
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
				myPlayfieldChunkReal.chunkLeash1.transform.SetParent(myPlayfieldChunk.transform);
			}
			myPlayfieldChunkReal.chunkLeash1Tr = myPlayfieldChunkReal.chunkLeash1.transform.position;
			myPlayfieldChunkReal.chunkLeash1.SetActive(true);
			this.leashIterator++;
			flag3 = false;
			vector2 = new Vector2(myNewPos.x + this.gc.loadLevel.halfChunkSize, myNewPos.y - this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector2, Quaternion.identity, myPlayfieldChunk.transform);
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
				myPlayfieldChunkReal.chunkLeash2.transform.SetParent(myPlayfieldChunk.transform);
			}
			myPlayfieldChunkReal.chunkLeash2Tr = myPlayfieldChunkReal.chunkLeash2.transform.position;
			myPlayfieldChunkReal.chunkLeash2.SetActive(true);
			this.leashIterator++;
			flag3 = false;
			vector2 = new Vector2(myNewPos.x - this.gc.loadLevel.halfChunkSize, myNewPos.y + this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector2, Quaternion.identity, myPlayfieldChunk.transform);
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
				myPlayfieldChunkReal.chunkLeash3.transform.SetParent(myPlayfieldChunk.transform);
			}
			myPlayfieldChunkReal.chunkLeash3Tr = myPlayfieldChunkReal.chunkLeash3.transform.position;
			myPlayfieldChunkReal.chunkLeash3.SetActive(true);
			this.leashIterator++;
			flag3 = false;
			vector2 = new Vector2(myNewPos.x - this.gc.loadLevel.halfChunkSize, myNewPos.y - this.gc.loadLevel.halfChunkSize);
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, vector2, Quaternion.identity, myPlayfieldChunk.transform);
				this.leashList.Add(myPlayfieldChunkReal.chunkLeash4);
				this.leashCount++;
			}
			else
			{
				flag3 = true;
			}
			myPlayfieldChunkReal.chunkLeash4 = this.leashList[this.leashIterator];
			if (flag3)
			{
				myPlayfieldChunkReal.chunkLeash4.transform.position = vector2;
				myPlayfieldChunkReal.chunkLeash4.transform.SetParent(myPlayfieldChunk.transform);
			}
			myPlayfieldChunkReal.chunkLeash4Tr = myPlayfieldChunkReal.chunkLeash4.transform.position;
			myPlayfieldChunkReal.chunkLeash4.SetActive(true);
			this.leashIterator++;
		}
		else
		{
			bool flag4 = false;
			if (this.leashIterator >= this.leashCount)
			{
				myPlayfieldChunkReal.chunkLeash1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.chunkLeashPrefab, myNewPos, Quaternion.identity, myPlayfieldChunk.transform);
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
				myPlayfieldChunkReal.chunkLeash1.transform.position = myNewPos;
				myPlayfieldChunkReal.chunkLeash1.transform.SetParent(myPlayfieldChunk.transform);
			}
			myPlayfieldChunkReal.chunkLeash1Tr = myPlayfieldChunkReal.chunkLeash1.transform.position;
			myPlayfieldChunkReal.chunkLeash1.SetActive(true);
			this.leashIterator++;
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
		myPlayfieldChunkReal.chunkPos = myPlayfieldChunk.transform.position;
		if (chunkRotate == 1)
		{
			myPlayfieldChunk.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			myPlayfieldChunkReal.chunkRotate = chunkRotate;
		}
		else
		{
			myPlayfieldChunk.transform.rotation = Quaternion.identity;
			myPlayfieldChunkReal.chunkRotate = chunkRotate;
		}
		if (chunkDirX == 1)
		{
			myPlayfieldChunk.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
			myPlayfieldChunkReal.chunkDirX = "Reverse";
		}
		else
		{
			myPlayfieldChunk.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
			myPlayfieldChunkReal.chunkDirX = "Normal";
		}
		if (chunkDirY == 1)
		{
			myPlayfieldChunk.transform.localScale = new Vector3(myPlayfieldChunk.transform.localScale.x, -0.01f, 1f);
			myPlayfieldChunkReal.chunkDirY = "Reverse";
		}
		else
		{
			myPlayfieldChunk.transform.localScale = new Vector3(myPlayfieldChunk.transform.localScale.x, 0.01f, 1f);
			myPlayfieldChunkReal.chunkDirY = "Normal";
		}
		List<GameObject> extraTilemaps = new List<GameObject>();
		List<StreamingTilemaps> extraStreamingTilemapsCollection = new List<StreamingTilemaps>();
		List<StreamingTileArray> extraStreamingTileArraysCollection = new List<StreamingTileArray>();
		if (chunkShape == 5 || chunkShape == 6)
		{
			int num9;
			if (chunkShape == 5)
			{
				num9 = 2;
			}
			else
			{
				num9 = 4;
			}
			for (int num10 = 0; num10 < num9; num10++)
			{
				GameObject gameObject;
				if (this.tilemapNormalIterator >= this.tilemapNormalCount)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefab).gameObject;
					this.tilemapNormalList.Add(gameObject);
					this.tilemapNormalCount++;
				}
				this.tilemapNormalList[this.tilemapNormalIterator].SetActive(true);
				gameObject = this.tilemapNormalList[this.tilemapNormalIterator];
				this.tilemapNormalIterator++;
				StreamingTilemaps streamingTilemaps2 = new StreamingTilemaps();
				extraTilemaps.Add(gameObject);
				extraStreamingTilemapsCollection.Add(streamingTilemaps2);
				streamingTilemaps2.chunk = myPlayfieldChunkReal;
				streamingTilemaps2.chunkID = chunkID;
				streamingTilemaps2.chunkShape = chunkShape;
				streamingTilemaps2.chunkDirX = chunkDirX;
				streamingTilemaps2.chunkDirY = chunkDirY;
				streamingTilemaps2.chunkRotate = chunkRotate;
				Vector3 vector3 = Vector3.zero;
				if (chunkShape == 5)
				{
					if (chunkRotate == 0)
					{
						if (num10 == 0)
						{
							vector3 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize);
							streamingTilemaps2.pos = new Vector2((float)xPos, (float)yPos);
							streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
						}
						else if (num10 == 1)
						{
							vector3 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize);
							streamingTilemaps2.pos = new Vector2((float)xPos, (float)(yPos + 1));
							streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1));
						}
						float num11 = vector3.y * 100f / 100000f;
						gameObject.transform.position = new Vector3(vector3.x - 0.32f, vector3.y - this.gc.loadLevel.halfChunkSize - 0.32f, num11);
					}
					else if (chunkRotate == 1)
					{
						if (num10 == 0)
						{
							vector3 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize);
							streamingTilemaps2.pos = new Vector2((float)xPos, (float)yPos);
							streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
						}
						else if (num10 == 1)
						{
							vector3 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize);
							streamingTilemaps2.pos = new Vector2((float)(xPos + 1), (float)yPos);
							streamingTilemaps2.worldChunkPos = new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY);
						}
						float num12 = vector3.y * 100f / 100000f;
						gameObject.transform.position = new Vector3(vector3.x - this.gc.loadLevel.halfChunkSize - 0.32f, vector3.y - 0.32f, num12);
					}
				}
				else if (chunkShape == 6)
				{
					if (num10 == 0)
					{
						vector3 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize);
						streamingTilemaps2.pos = new Vector2((float)xPos, (float)yPos);
						streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)worldChunkPosY);
					}
					else if (num10 == 1)
					{
						vector3 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize);
						streamingTilemaps2.pos = new Vector2((float)(xPos + 1), (float)yPos);
						streamingTilemaps2.worldChunkPos = new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY);
					}
					else if (num10 == 2)
					{
						vector3 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize);
						streamingTilemaps2.pos = new Vector2((float)xPos, (float)(yPos + 1));
						streamingTilemaps2.worldChunkPos = new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1));
					}
					else if (num10 == 3)
					{
						vector3 = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + this.gc.loadLevel.chunkSize);
						streamingTilemaps2.pos = new Vector2((float)(xPos + 1), (float)(yPos + 1));
						streamingTilemaps2.worldChunkPos = new Vector2((float)(worldChunkPosX + 1), (float)(worldChunkPosY + 1));
					}
					float num13 = vector3.y * 100f / 100000f;
					gameObject.transform.position = new Vector3(vector3.x - this.gc.loadLevel.halfChunkSize - 0.32f, vector3.y - this.gc.loadLevel.halfChunkSize - 0.32f, num13);
				}
				for (int num14 = 0; num14 < this.tilemaps.Count; num14++)
				{
					StreamingTilemaps streamingTilemaps3 = this.tilemaps[num14];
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
				streamingTilemaps2.tilemapWalls = gameObject.transform.Find("TileMapWalls").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapWallTops = gameObject.transform.Find("TileMapWallTops").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapFloors = gameObject.transform.Find("TileMapFloors").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapFloors2 = gameObject.transform.Find("TileMapFloors2").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapFloors3 = gameObject.transform.Find("TileMapFloors3").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapFloors4 = gameObject.transform.Find("TileMapFloors4").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapLiquid = gameObject.transform.Find("TileMapLiquid").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapShadows = gameObject.transform.Find("TileMapShadows").GetComponent<tk2dTileMap>();
				streamingTilemaps2.tilemapWalls.transform.position = new Vector3(streamingTilemaps2.tilemapWalls.transform.position.x, streamingTilemaps2.tilemapWalls.transform.position.y, -0.2f);
				streamingTilemaps2.tilemapWallTops.transform.position = new Vector3(streamingTilemaps2.tilemapWallTops.transform.position.x, streamingTilemaps2.tilemapWallTops.transform.position.y, -0.2f);
				streamingTilemaps2.tilemapFloors.transform.position = new Vector3(streamingTilemaps2.tilemapFloors.transform.position.x, streamingTilemaps2.tilemapFloors.transform.position.y, -0.002f);
				streamingTilemaps2.tilemapFloors2.transform.position = new Vector3(streamingTilemaps2.tilemapFloors2.transform.position.x, streamingTilemaps2.tilemapFloors2.transform.position.y, -0.001f);
				streamingTilemaps2.tilemapFloors3.transform.position = new Vector3(streamingTilemaps2.tilemapFloors3.transform.position.x, streamingTilemaps2.tilemapFloors3.transform.position.y, -0.003f);
				streamingTilemaps2.tilemapFloors4.transform.position = new Vector3(streamingTilemaps2.tilemapFloors4.transform.position.x, streamingTilemaps2.tilemapFloors4.transform.position.y, -0.005f);
				streamingTilemaps2.tilemapLiquid.transform.position = new Vector3(streamingTilemaps2.tilemapLiquid.transform.position.x, streamingTilemaps2.tilemapLiquid.transform.position.y, -0.007f);
				streamingTilemaps2.tilemapShadows.transform.position = new Vector3(streamingTilemaps2.tilemapShadows.transform.position.x, streamingTilemaps2.tilemapShadows.transform.position.y, -0.4f);
				streamingTilemaps2.tilemapStreamingObjects.Add(gameObject);
				this.tilemaps.Add(streamingTilemaps2);
				bool flag5 = false;
				StreamingTileArray streamingTileArray3;
				if (this.usePools)
				{
					if (this.streamingTileArrayPoolIterator >= this.streamingTileArrayPoolCount)
					{
						streamingTileArray3 = new StreamingTileArray();
						this.tileArrayPool.Add(streamingTileArray3);
						this.streamingTileArrayPoolCount++;
						flag5 = true;
					}
					streamingTileArray3 = this.tileArrayPool[this.streamingTileArrayPoolIterator];
					this.streamingTileArrayPoolIterator++;
				}
				else
				{
					streamingTileArray3 = new StreamingTileArray();
				}
				extraStreamingTileArraysCollection.Add(streamingTileArray3);
				if (this.usePools && !flag5)
				{
					for (int num15 = 0; num15 < this.chunkSizeX; num15++)
					{
						for (int num16 = 0; num16 < this.chunkSizeY; num16++)
						{
							this.gc.tileInfo.RevertTileData(streamingTileArray3.tileArray[num15, num16]);
							streamingTileArray3.tileArray[num15, num16].chunkID = chunkID;
						}
					}
				}
				else
				{
					streamingTileArray3.tileArray = new TileData[this.chunkSizeX, this.chunkSizeY];
					for (int num17 = 0; num17 < this.chunkSizeX; num17++)
					{
						for (int num18 = 0; num18 < this.chunkSizeY; num18++)
						{
							streamingTileArray3.tileArray[num17, num18] = new TileData();
							streamingTileArray3.tileArray[num17, num18].chunkID = chunkID;
						}
					}
				}
				streamingTileArray3.chunk = myPlayfieldChunkReal;
				streamingTileArray3.chunkID = chunkID;
				streamingTileArray3.chunkShape = chunkShape;
				streamingTileArray3.chunkDirX = chunkDirX;
				streamingTileArray3.chunkDirY = chunkDirY;
				streamingTileArray3.chunkRotate = chunkRotate;
				bool flag6 = false;
				for (int num19 = 0; num19 < this.tileArrays.Count; num19++)
				{
					if (this.tileArrays[num19].pos.x == streamingTilemaps2.pos.x && this.tileArrays[num19].pos.y == streamingTilemaps2.pos.y)
					{
						this.tileArrays[num19] = streamingTileArray3;
						flag6 = true;
						break;
					}
				}
				if (!flag6)
				{
					this.tileArrays.Add(streamingTileArray3);
				}
				streamingTileArray3.pos = streamingTilemaps2.pos;
				streamingTileArray3.worldChunkPos = streamingTilemaps2.worldChunkPos;
				for (int num20 = 0; num20 < this.tileArrays.Count; num20++)
				{
					StreamingTileArray streamingTileArray4 = this.tileArrays[num20];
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
		for (int num21 = 0; num21 < myPlayfieldChunkReal.spawnerList.Count; num21++)
		{
			SpawnerBasic spawnerBasic10 = new SpawnerBasic();
			this.gc.readChunks.CopySpawnerData(myPlayfieldChunkReal.spawnerList[num21], spawnerBasic10);
			spawnerBasic10.spawnerID = this.gc.spawnerCount++;
			this.gc.spawnerBasicList.Add(spawnerBasic10);
			this.spawnersBasic.Add(spawnerBasic10);
			spawnerBasic10.startingChunk = chunkID;
			spawnerBasic10.startingChunkReal = myPlayfieldChunkReal;
		}
		List<SpawnerBasic> wallList = new List<SpawnerBasic>();
		List<SpawnerBasic> floorList = new List<SpawnerBasic>();
		List<SpawnerBasic> otherSpawnerList = new List<SpawnerBasic>();
		List<SpawnerBasic> lightList = new List<SpawnerBasic>();
		for (int num22 = 0; num22 < this.spawnersBasic.Count; num22++)
		{
			SpawnerBasic spawnerBasic11 = this.spawnersBasic[num22];
			if (spawnerBasic11.spawnerType == "Wall")
			{
				wallList.Add(spawnerBasic11);
			}
			else if (spawnerBasic11.spawnerType == "Floor")
			{
				floorList.Add(spawnerBasic11);
			}
			else if (spawnerBasic11.spawnerType == "Light")
			{
				lightList.Add(spawnerBasic11);
			}
			else if (this.gc.serverPlayer)
			{
				if (spawnerBasic11.spawnerType != "Wall" && spawnerBasic11.spawnerType != "Floor" && spawnerBasic11.spawnerType != "Light")
				{
					otherSpawnerList.Add(spawnerBasic11);
				}
			}
			else if (spawnerBasic11.spawnerType == "Object" && this.gc.objectVars.objectVarDic.ContainsKey(spawnerBasic11.spawnerName) && this.gc.objectVars.objectVarDic[spawnerBasic11.spawnerName].simpleObject)
			{
				otherSpawnerList.Add(spawnerBasic11);
			}
		}
		this.spawnerListWalls = wallList;
		this.spawnerListFloors = floorList;
		this.spawnerListLights = lightList;
		global::UnityEngine.Random.InitState(randomSeedNum);
		for (int num23 = 0; num23 < wallList.Count; num23++)
		{
			SpawnerBasic spawnerBasic12 = wallList[num23];
			int num24 = global::UnityEngine.Random.Range(num23, wallList.Count);
			wallList[num23] = wallList[num24];
			wallList[num24] = spawnerBasic12;
		}
		for (int j = 0; j < wallList.Count; j++)
		{
			SpawnerBasic mySpawner = wallList[j];
			global::UnityEngine.Random.InitState(randomSeedNum + j);
			this.gc.basicSpawn.DetermineSpawnType(mySpawner);
			this.spawnersBasic.Remove(mySpawner);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
		}
		global::UnityEngine.Random.InitState(randomSeedNum);
		for (int num25 = 0; num25 < floorList.Count; num25++)
		{
			SpawnerBasic spawnerBasic13 = floorList[num25];
			int num26 = global::UnityEngine.Random.Range(num25, floorList.Count);
			floorList[num25] = floorList[num26];
			floorList[num26] = spawnerBasic13;
		}
		for (int k = 0; k < floorList.Count; k++)
		{
			SpawnerBasic mySpawner2 = floorList[k];
			global::UnityEngine.Random.InitState(randomSeedNum + k);
			this.gc.basicSpawn.DetermineSpawnType(mySpawner2);
			this.spawnersBasic.Remove(mySpawner2);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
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
		for (int num27 = 0; num27 < otherSpawnerList.Count; num27++)
		{
			SpawnerBasic spawnerBasic14 = otherSpawnerList[num27];
			int num28 = global::UnityEngine.Random.Range(num27, otherSpawnerList.Count);
			otherSpawnerList[num27] = otherSpawnerList[num28];
			otherSpawnerList[num28] = spawnerBasic14;
		}
		this.spawnerListOther = otherSpawnerList;
		this.spawnerListOtherPositions.Clear();
		for (int num29 = 0; num29 < this.spawnerListOther.Count; num29++)
		{
			this.spawnerListOtherPositions.Add(new Vector2(this.spawnerListOther[num29].myPosX, this.spawnerListOther[num29].myPosY));
			if (chunkDirX == 1 && !this.spawnerListOther[num29].skipRotations)
			{
				this.spawnerListOtherPositions[num29] = new Vector2(-this.spawnerListOtherPositions[num29].x, this.spawnerListOtherPositions[num29].y);
			}
			if (chunkDirY == 1 && !this.spawnerListOther[num29].skipRotations)
			{
				this.spawnerListOtherPositions[num29] = new Vector2(this.spawnerListOtherPositions[num29].x, -this.spawnerListOtherPositions[num29].y);
			}
			if (chunkRotate == 1 && !this.spawnerListOther[num29].skipRotations)
			{
				this.spawnerListOtherPositions[num29] = new Vector2(-this.spawnerListOtherPositions[num29].y, this.spawnerListOtherPositions[num29].x);
			}
		}
		this.streamingChunkObjectID = int.Parse(worldChunkPosX.ToString() + worldChunkPosY.ToString()) * 10;
		for (int l = 0; l < otherSpawnerList.Count; l++)
		{
			SpawnerBasic mySpawner3 = otherSpawnerList[l];
			global::UnityEngine.Random.InitState(randomSeedNum + l);
			this.spawningStreamingObjectReal = true;
			this.streamingChunkObjectID++;
			this.gc.basicSpawn.DetermineSpawnType(mySpawner3);
			this.spawningStreamingObjectReal = false;
			this.spawnersBasic.Remove(mySpawner3);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
		}
		yield return null;
		for (int m = 0; m < this.gc.poolsScene.streamingChunkObjectRealList.Count; m++)
		{
			if (m == this.gc.poolsScene.streamingChunkObjectRealList.Count / 2)
			{
				yield return null;
			}
			if (this.gc.poolsScene.streamingChunkObjectRealList[m].graphUpdateScene != null && this.gc.poolsScene.streamingChunkObjectRealList[m].graphUpdateScene.enabled)
			{
				this.gc.poolsScene.streamingChunkObjectRealList[m].graphUpdateScene.Apply();
			}
		}
		this.gc.poolsScene.streamingChunkObjectRealList.Clear();
		this.settingUpTiles = true;
		for (int num30 = 0; num30 < numChunks; num30++)
		{
			if (chunkShape == 5 || chunkShape == 6)
			{
				streamingTileArray = extraStreamingTileArraysCollection[num30];
				this.curStreamingTilemaps = extraStreamingTilemapsCollection[num30];
				this.gc.tileInfo.tileArray = streamingTileArray.tileArray;
			}
			WorldDataItem chunkWorldDataItem = this.gc.saveLoadStreaming.GetChunkWorldDataItem((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y);
			if (chunkWorldDataItem != null)
			{
				for (int num31 = 0; num31 < chunkWorldDataItem.xList.Count; num31++)
				{
					InvItem invItem = new InvItem();
					invItem.invItemName = chunkWorldDataItem.itemNameList[num31];
					invItem.invItemCount = chunkWorldDataItem.itemCountList[num31];
					invItem.SetupDetails(false);
					Vector2 vector4 = new Vector2(myPlayfieldChunkReal.transform.position.x + chunkWorldDataItem.xList[num31], myPlayfieldChunkReal.transform.position.y + chunkWorldDataItem.yList[num31]);
					Item item = this.gc.spawnerMain.SpawnItem(vector4, invItem, false, null, false);
				}
			}
			WorldDataWall chunkWorldDataWall = this.gc.saveLoadStreaming.GetChunkWorldDataWall((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y);
			if (chunkWorldDataWall != null)
			{
				for (int num32 = 0; num32 < chunkWorldDataWall.xList.Count; num32++)
				{
					if (!chunkWorldDataWall.destroyedList[num32] && chunkWorldDataWall.wallTypeList[num32] != wallMaterialType.None)
					{
						TileData tileData = streamingTileArray.tileArray[chunkWorldDataWall.xList[num32], chunkWorldDataWall.yList[num32]];
						tileData.wallMaterial = chunkWorldDataWall.wallTypeList[num32];
						wallMaterialType wallMaterial = tileData.wallMaterial;
						if (wallMaterial == wallMaterialType.Normal)
						{
							this.curStreamingTilemaps.tilemapWalls.SetTile(chunkWorldDataWall.xList[num32], chunkWorldDataWall.yList[num32], 0, 0);
							tileData.wallMaterialOffset = 0;
							tileData.wallMaterialOffsetTop = 0;
						}
					}
				}
			}
			WorldDataFloor chunkWorldDataFloor = this.gc.saveLoadStreaming.GetChunkWorldDataFloor((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y);
			if (chunkWorldDataFloor != null)
			{
				for (int num33 = 0; num33 < chunkWorldDataFloor.xList.Count; num33++)
				{
					if (!chunkWorldDataFloor.destroyedList[num33] && chunkWorldDataFloor.floorTypeList[num33] != floorMaterialType.None)
					{
						TileData tileData2 = streamingTileArray.tileArray[chunkWorldDataFloor.xList[num33], chunkWorldDataFloor.yList[num33]];
						tileData2.floorMaterial = chunkWorldDataFloor.floorTypeList[num33];
						floorMaterialType floorMaterial = tileData2.floorMaterial;
						if (floorMaterial == floorMaterialType.Normal)
						{
							this.curStreamingTilemaps.tilemapFloors.SetTile(chunkWorldDataFloor.xList[num33], chunkWorldDataFloor.yList[num33], 0, 1);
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
					for (int num34 = 0; num34 < chunkWorldDataObject.xList.Count; num34++)
					{
						if (chunkWorldDataObject.playerAddedList[num34] && !chunkWorldDataObject.destroyedList[num34])
						{
							Vector2 vector5 = new Vector2(myPlayfieldChunkReal.transform.position.x - 5.12f - 0.48f + (float)chunkWorldDataObject.xList[num34] * 0.32f, myPlayfieldChunkReal.transform.position.y - 5.12f - 0.48f + (float)chunkWorldDataObject.yList[num34] * 0.32f);
							TileData tileData3 = this.gc.tileInfo.GetTileData(vector5);
							string text = chunkWorldDataObject.objectNameList[num34];
							GameObject gameObject2 = this.gr.objectPrefabDic[text];
							ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(vector5, null, text);
							objectReal.streamingModified = true;
							Debug.LogError("SPAWN: " + objectReal);
						}
					}
				}
			}
			global::UnityEngine.Random.InitState(randomSeedNum);
			this.gc.tileInfo.lastStreamingTileArray = streamingTileArray;
			this.gc.tileInfo.SetupWallTiles(true, streamingTileArray);
			this.gc.tileInfo.SetupFloorTiles(true, streamingTileArray);
			for (int num35 = 0; num35 < this.curBarsList.Count; num35++)
			{
				this.specificBarsList[num30].Add(this.curBarsList[num35]);
			}
			for (int num36 = 0; num36 < this.curBarbedWireList.Count; num36++)
			{
				this.specificBarbedWireList[num30].Add(this.curBarbedWireList[num36]);
			}
			this.curBarsList.Clear();
			this.curBarbedWireList.Clear();
			if (this.curStreamingTilemaps.tilemapsW != null)
			{
				this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsW;
				this.gc.tileInfo.tileArray = streamingTileArray.tileArrayW.tileArray;
				this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
				this.SetChunkSizesStandard();
				for (int num37 = 0; num37 < this.chunkSizeYextended; num37++)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(this.chunkSizeXextended - 1, num37, 0, -1);
				}
				for (int num38 = 0; num38 < this.chunkSizeY; num38++)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[this.chunkSizeX - 1, num38].wallMaterial != wallMaterialType.None)
					{
						this.gc.tileInfo.SetupWallTile(this.chunkSizeX - 1, num38, true);
					}
				}
				for (int num39 = 0; num39 < this.chunkSizeYextended; num39++)
				{
					if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(1, num39, 0) != -1)
					{
						this.curStreamingTilemaps.tilemapShadows.SetTile(this.chunkSizeXextended - 1, num39, 0, -1);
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
				for (int num40 = 0; num40 < this.chunkSizeY; num40++)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[0, num40].wallMaterial != wallMaterialType.None)
					{
						this.gc.tileInfo.SetupWallTile(0, num40, true);
					}
				}
				for (int num41 = 0; num41 < this.chunkSizeYextended; num41++)
				{
					if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(this.chunkSizeXextended - 1, num41, 0) != -1)
					{
						this.curStreamingTilemaps.tilemapShadows.SetTile(1, num41, 0, -1);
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
				for (int num42 = 0; num42 < this.chunkSizeXextended; num42++)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(num42, this.chunkSizeYextended - 1, 0, -1);
				}
				for (int num43 = 0; num43 < this.chunkSizeX; num43++)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[num43, this.chunkSizeY - 1].wallMaterial != wallMaterialType.None)
					{
						this.gc.tileInfo.SetupWallTile(num43, this.chunkSizeY - 1, true);
					}
				}
				for (int num44 = 0; num44 < this.chunkSizeXextended; num44++)
				{
					if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(num44, 1, 0) != -1)
					{
						this.curStreamingTilemaps.tilemapShadows.SetTile(num44, this.chunkSizeYextended - 1, 0, -1);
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
				for (int num45 = 0; num45 < this.chunkSizeX; num45++)
				{
					if (this.curStreamingTilemaps.streamingTileArray.tileArray[num45, 0].wallMaterial != wallMaterialType.None)
					{
						if (this.curStreamingTilemaps.streamingTileArray.tileArray[num45, 0].wallCollider != null)
						{
							this.curStreamingTilemaps.streamingTileArray.tileArray[num45, 0].wallCollider.transform.Find("LightObstacle").transform.localPosition = new Vector2(0f, 0.56f);
						}
						this.gc.tileInfo.SetupWallTile(num45, 0, true);
					}
				}
				for (int num46 = 0; num46 < this.chunkSizeXextended; num46++)
				{
					if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(num46, this.chunkSizeYextended - 1, 0) != -1)
					{
						this.curStreamingTilemaps.tilemapShadows.SetTile(num46, 1, 0, -1);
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
		for (int n = 0; n < numChunks; n++)
		{
			if (chunkShape == 5 || chunkShape == 6)
			{
				streamingTileArray = extraStreamingTileArraysCollection[n];
				this.curStreamingTilemaps = extraStreamingTilemapsCollection[n];
				this.gc.tileInfo.tileArray = streamingTileArray.tileArray;
			}
			for (int l2 = 0; l2 < this.specificBarsList[n].Count; l2++)
			{
				global::UnityEngine.Random.InitState(randomSeedNum + l2);
				int i2 = (int)this.specificBarsList[n][l2].x;
				int j2 = (int)this.specificBarsList[n][l2].y;
				Vector2 tilePosition = this.curStreamingTilemaps.tilemapWalls.GetTilePosition(i2, j2);
				Vector2 spawnPosition = new Vector2(tilePosition.x + 0.32f, tilePosition.y + 0.32f);
				this.SetupWallAsObject("Bars", i2, j2, myPlayfieldChunkReal, spawnPosition, streamingTileArray);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
			}
			this.specificBarsList[n].Clear();
			for (int l3 = 0; l3 < this.specificBarbedWireList[n].Count; l3++)
			{
				global::UnityEngine.Random.InitState(randomSeedNum + l3);
				int i3 = (int)this.specificBarbedWireList[n][l3].x;
				int j3 = (int)this.specificBarbedWireList[n][l3].y;
				Vector2 tilePosition2 = this.curStreamingTilemaps.tilemapWalls.GetTilePosition(i3, j3);
				Vector2 spawnPosition2 = new Vector2(tilePosition2.x + 0.32f, tilePosition2.y + 0.32f);
				this.SetupWallAsObject("BarbedWire", i3, j3, myPlayfieldChunkReal, spawnPosition2, streamingTileArray);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
			}
			this.specificBarbedWireList[n].Clear();
		}
		this.barsList.Clear();
		this.barbedWireList.Clear();
		this.settingUpTiles = false;
		if (numChunks == 1)
		{
			for (int i4 = 0; i4 < this.gc.tileInfo.tileArray.GetLength(0); i4++)
			{
				for (int j4 = 0; j4 < this.gc.tileInfo.tileArray.GetLength(1); j4++)
				{
					this.gc.tileInfo.tileArray = originalStreamingTileArray.tileArray;
					this.gc.tileInfo.tilemapWalls = this.curStreamingTilemaps.tilemapWalls;
					this.SetChunkSizesStandard();
					TileData myTileData = this.gc.tileInfo.tileArray[i4, j4];
					this.gc.tileInfo.BuildWallObject(myTileData, streamingTileArray, true);
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
				}
			}
		}
		else
		{
			for (int k2 = 0; k2 < numChunks; k2++)
			{
				for (int i5 = 0; i5 < this.gc.tileInfo.tileArray.GetLength(0); i5++)
				{
					for (int j5 = 0; j5 < this.gc.tileInfo.tileArray.GetLength(1); j5++)
					{
						this.curStreamingTilemaps = extraStreamingTilemapsCollection[k2];
						this.gc.tileInfo.tileArray = extraStreamingTileArraysCollection[k2].tileArray;
						this.gc.tileInfo.tilemapWalls = this.curStreamingTilemaps.tilemapWalls;
						this.SetChunkSizesStandard();
						TileData myTileData2 = this.gc.tileInfo.tileArray[i5, j5];
						this.gc.tileInfo.BuildWallObject(myTileData2, extraStreamingTileArraysCollection[k2], true);
						if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
						{
							yield return null;
							chunkStartTime = Time.realtimeSinceStartup;
						}
					}
				}
			}
		}
		for (int i6 = 0; i6 < this.gc.poolsScene.streamingChunkWallList.Count; i6++)
		{
			if (i6 == this.gc.poolsScene.streamingChunkWallList.Count / 2)
			{
				yield return null;
			}
			this.gc.poolsScene.streamingChunkWallList[i6].GetComponent<GraphUpdateScene>().Apply();
		}
		this.gc.poolsScene.streamingChunkWallList.Clear();
		global::UnityEngine.Random.InitState(randomSeedNum);
		for (int num47 = 0; num47 < lightList.Count; num47++)
		{
			SpawnerBasic spawnerBasic15 = lightList[num47];
			int num48 = global::UnityEngine.Random.Range(num47, lightList.Count);
			lightList[num47] = lightList[num48];
			lightList[num48] = spawnerBasic15;
		}
		for (int i7 = 0; i7 < lightList.Count; i7++)
		{
			SpawnerBasic mySpawner4 = lightList[i7];
			global::UnityEngine.Random.InitState(randomSeedNum + i7);
			this.gc.basicSpawn.DetermineSpawnType(mySpawner4);
			this.spawnersBasic.Remove(mySpawner4);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
		}
		if (this.gc.serverPlayer)
		{
			this.gc.tileInfo.DeterminePrivateProperty(chunkID);
			this.gc.tileInfo.DeterminePrisons(chunkID);
		}
		yield return null;
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int i8 = 0; i8 < objectRealList.Count; i8++)
		{
			ObjectReal myObjectReal = objectRealList[i8];
			if (myObjectReal.startingChunk == chunkID)
			{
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
				global::UnityEngine.Random.InitState(randomSeedNum + i8);
			}
		}
		if (this.gc.serverPlayer)
		{
			for (int num49 = 0; num49 < this.gc.objectRealList.Count; num49++)
			{
				ObjectReal objectReal2 = this.gc.objectRealList[num49];
				if (objectReal2.startingChunk == chunkID && objectReal2.objectName == "Door" && objectReal2.prisonObject > 0)
				{
					Door door = (Door)objectReal2;
					if (!door.locked)
					{
						door.FreeFromPrison("Door");
					}
				}
			}
			for (int num50 = 0; num50 < this.gc.objectRealList.Count; num50++)
			{
				ObjectReal objectReal3 = this.gc.objectRealList[num50];
				if (objectReal3.startingChunk == chunkID)
				{
					if (objectReal3.important)
					{
						bool flag7 = false;
						for (int num51 = 0; num51 < this.gc.agentList.Count; num51++)
						{
							Agent agent = this.gc.agentList[num51];
							if (agent.ownerID == objectReal3.owner && agent.startingChunk == objectReal3.startingChunk)
							{
								flag7 = true;
							}
						}
						if (!flag7)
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
			}
			for (int num52 = 0; num52 < this.gc.agentList.Count; num52++)
			{
				Agent agent2 = this.gc.agentList[num52];
				if (agent2.startingChunk == chunkID && agent2.isPlayer == 0 && !agent2.objectAgent && agent2.important)
				{
					this.gc.importantObjectList.Add(agent2);
					agent2.startingChunkReal.importantObjects.Add(agent2);
				}
			}
			for (int num53 = 0; num53 < this.gc.objectRealList.Count; num53++)
			{
				ObjectReal objectReal4 = this.gc.objectRealList[num53];
				if (objectReal4.startingChunk == chunkID)
				{
					try
					{
						if (objectReal4.chestType == "Treasure")
						{
							objectReal4.FillChestAfterQuestAssigned();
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
			for (int i9 = 0; i9 < agentList.Count; i9++)
			{
				try
				{
					Agent agent3 = this.gc.agentList[i9];
					if (agent3.startingChunk == chunkID && agent3.isPlayer == 0 && !agent3.objectAgent && agent3.prisoner > 0 && agent3.ownerID == 0 && agent3.startingChunkReal != null)
					{
						if (agent3.rescueForQuest != null || agent3.killForQuest != null)
						{
							for (int num54 = 0; num54 < this.gc.agentList.Count; num54++)
							{
								Agent agent4 = this.gc.agentList[num54];
								if (agent4.startingChunk == agent3.startingChunk && agent4.prisoner == agent3.prisoner && agent4.ownerID > 0 && agent3 != agent4 && !removeList.Contains(agent4))
								{
									removeList.Add(agent4);
								}
							}
						}
						else if (agent3.startingChunkRealDescription != "Prison" && agent3.startingChunkRealDescription != "Lab" && agent3.startingChunkRealDescription != "PoliceStation" && agent3.startingChunkRealDescription != "Farm" && agent3.startingChunkRealDescription != "Zoo" && agent3.startingChunkRealDescription != "DeportationCenter" && !agent3.startingChunkReal.userCreated)
						{
							bool flag8 = true;
							for (int num55 = 0; num55 < 5; num55++)
							{
								if (this.gc.sessionData.bigQuest[num55] == "Gorilla" && agent3.agentName == "Gorilla")
								{
									flag8 = false;
									for (int num56 = 0; num56 < this.gc.agentList.Count; num56++)
									{
										Agent agent5 = this.gc.agentList[num56];
										if (agent5.startingChunk == agent3.startingChunk && agent5.prisoner == agent3.prisoner && agent5.ownerID > 0 && agent3 != agent5)
										{
											if (agent3.QuestInvolvementFull())
											{
												if (!agent5.QuestInvolvementFull() && !removeList.Contains(agent5))
												{
													removeList.Add(agent5);
												}
											}
											else if (!removeList.Contains(agent3))
											{
												removeList.Add(agent3);
											}
										}
									}
								}
							}
							if (flag8 && !removeList.Contains(agent3))
							{
								removeList.Add(agent3);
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
				global::UnityEngine.Random.InitState(randomSeedNum + i9);
			}
			Debug.Log("SETUPMORE4_4");
			try
			{
				do
				{
					int num57 = 0;
					if (num57 < removeList.Count)
					{
						Agent agent6 = removeList[num57];
						removeList.Remove(agent6);
						agent6.DestroyMe();
					}
				}
				while (removeList.Count > 0);
			}
			catch
			{
				Debug.LogError("Failed to destroy all prison agents");
			}
			for (int i10 = 0; i10 < this.gc.agentList.Count; i10++)
			{
				Agent myAgent = this.gc.agentList[i10];
				if (myAgent.startingChunk == chunkID && myAgent.isPlayer == 0 && !myAgent.objectAgent)
				{
					myAgent.StartCoroutine(myAgent.JustSpawned());
					myAgent.relationships.SetupInterests();
					if (myAgent.tr.Find("InteractionHelper"))
					{
						myAgent.transform.Find("InteractionHelper").gameObject.SetActive(false);
					}
					myAgent.relationships.SetupRelationshipList();
					myAgent.relationships.SetupRelationshipList2();
					for (int num58 = 0; num58 < this.gc.agentList.Count; num58++)
					{
						Agent agent7 = this.gc.agentList[num58];
						if (myAgent != agent7)
						{
							myAgent.relationships.SetupRelationshipOriginal(agent7);
							agent7.relationships.SetupRelationshipOriginal(myAgent);
						}
					}
					if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
					{
						yield return null;
						chunkStartTime = Time.realtimeSinceStartup;
					}
					global::UnityEngine.Random.InitState(randomSeedNum + i10);
				}
			}
			for (int num59 = 0; num59 < this.gc.agentList.Count; num59++)
			{
				Agent agent8 = this.gc.agentList[num59];
				if (agent8.startingChunk == chunkID && agent8.isPlayer == 0 && !agent8.objectAgent && agent8.prisoner > 0)
				{
					for (int num60 = 0; num60 < this.gc.agentList.Count; num60++)
					{
						Agent agent9 = this.gc.agentList[num60];
						if (agent9 != agent8 && agent9.ownerID > 0 && agent9.startingChunk == agent8.startingChunk && agent9.relationships.GetRel(agent8) != "Aligned")
						{
							agent9.relationships.SetRel(agent8, "Hateful");
							agent9.relationships.SetRelHate(agent8, 5);
						}
					}
				}
				global::UnityEngine.Random.InitState(randomSeedNum + num59);
			}
			for (int i11 = 0; i11 < this.gc.agentList.Count; i11++)
			{
				try
				{
					Agent agent10 = this.gc.agentList[i11];
					if (agent10.startingChunk == chunkID && !agent10.brainUpdate.startedBrain)
					{
						base.StartCoroutine(agent10.brainUpdate.StartBrain(this.gc.loadLevel.totalAISpeedOffset));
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
				global::UnityEngine.Random.InitState(randomSeedNum + i11);
			}
			for (int i12 = 0; i12 < this.gc.agentList.Count; i12++)
			{
				try
				{
					Agent agent11 = this.gc.agentList[i12];
					if (agent11.startingChunk == chunkID && agent11.isPlayer == 0 && !agent11.objectAgent)
					{
						if (agent11.prisoner == 0)
						{
							agent11.inventory.FillAgent();
						}
						if (!agent11.bountyHunter || this.gc.challenges.Contains("RocketLaunchers"))
						{
							agent11.inventory.ChooseWeapon();
						}
						agent11.inventory.ChooseArmor();
						agent11.inventory.ChooseArmorHead();
					}
				}
				catch
				{
					Debug.LogError("Couldn't do ChooseWeapon etc. for agent " + this.gc.agentList[i12]);
				}
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
				global::UnityEngine.Random.InitState(randomSeedNum + i12);
			}
			for (int i13 = 0; i13 < this.gc.agentList.Count; i13++)
			{
				try
				{
					Agent agent12 = this.gc.agentList[i13];
					if (agent12.startingChunk == chunkID && agent12.isPlayer == 0 && !agent12.objectAgent)
					{
						if (agent12.rescueForQuest != null)
						{
							agent12.oma.mustBeInnocent = true;
						}
						else if (agent12.killForQuest != null)
						{
							agent12.oma.mustBeGuilty = true;
							if (agent12.agentName == "Slave")
							{
								for (int num61 = 0; num61 < this.gc.agentList.Count; num61++)
								{
									if (this.gc.agentList[num61].startingChunk == agent12.startingChunk && agent12.startingChunk != 0)
									{
										this.gc.agentList[num61].oma.mustBeGuilty = true;
									}
								}
							}
						}
						else if (agent12.startingChunkReal != null && agent12.isPlayer == 0 && agent12.startingChunkReal.finalQuest != null && agent12.rescueForQuest == null && agent12.startingChunkReal.finalQuest.questType != string.Empty && ((agent12.agentName != "Slave" && agent12.startingChunkReal.finalQuest.ownerID == agent12.ownerID && agent12.startingChunkReal.finalQuest.ownerID != 0) || agent12.ownerID > 0 || (agent12.startingChunkReal.finalQuest.chosenChunkID == agent12.startingChunk && agent12.ownerID == 99)))
						{
							agent12.oma.mustBeGuilty = true;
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
				global::UnityEngine.Random.InitState(randomSeedNum + i13);
			}
		}
		yield return null;
		this.buildList = new List<StreamingTilemaps>();
		myPlayfieldChunkReal.streamingLoaded = true;
		yield return null;
		for (int num62 = 0; num62 < numChunks; num62++)
		{
			if (chunkShape == 5 || chunkShape == 6)
			{
				myStreamingTilemaps = extraStreamingTilemapsCollection[num62];
			}
			this.RebuildTilemaps(myStreamingTilemaps);
		}
		myPlayfieldChunkReal.streamingLoaded2 = true;
		bool doRemoveAfterLoad = false;
		Vector2 loadingChunkTemp = new Vector2(this.loadingChunk.x, this.loadingChunk.y);
		if (this.removeAfterLoad == this.loadingChunk)
		{
			doRemoveAfterLoad = true;
		}
		this.loadingChunk = new Vector2(-99999f, -99999f);
		if (this.loadChunkQueue.Count > 0)
		{
			this.loadChunkQueue.RemoveAt(0);
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallRpcStreamingLoadedChunk(myPlayfieldChunkReal.chunkID, myPlayfieldChunkReal.worldChunkPos);
		}
		if (doRemoveAfterLoad)
		{
			yield return null;
			Debug.LogError(string.Concat(new object[] { "REMOVE JUST-LOADED CHUNK: ", loadingChunkTemp.x, ",", loadingChunkTemp.y }));
			base.StartCoroutine(this.DestroyChunk(myPlayfieldChunkReal, (int)loadingChunkTemp.x, (int)loadingChunkTemp.y));
		}
		this.gc.minimap.UpdateMiniMap();
		yield break;
	}

	public IEnumerator DestroyChunk(Chunk myChunk, int origX, int origY)
	{
		this.destroyingChunk = new Vector2((float)origX, (float)origY);
		Vector2 chunkCenter = myChunk.transform.position;
		float minX = myChunk.transform.position.x - 5f;
		float maxX = myChunk.transform.position.x + 5f;
		float maxY = myChunk.transform.position.y + 5f;
		float minY = myChunk.transform.position.y - 5f;
		TileData[,] tileArray = null;
		tk2dTileMap tilemapWalls = null;
		tk2dTileMap tilemapWallTops = null;
		tk2dTileMap tilemapFloors = null;
		tk2dTileMap tilemapFloors2 = null;
		tk2dTileMap tilemapFloors3 = null;
		tk2dTileMap tilemapFloors4 = null;
		tk2dTileMap tilemapLiquid = null;
		tk2dTileMap tilemapShadows = null;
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
					Debug.LogError("Error Removing SecurityCam Particles : " + this.gc.objectRealList[i]);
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
					Debug.LogError("Error Removing LightTemp on: " + this.gc.objectRealList[i]);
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
			List<Item> chunkItemList = new List<Item>();
			for (int j = 0; j < this.gc.itemList.Count; j++)
			{
				Item item = this.gc.itemList[j];
				TileData tileData = this.gc.tileInfo.GetTileData(item.tr.position);
				if (tileData.chunkID == myChunk.chunkID)
				{
					chunkItemList.Add(item);
				}
			}
			for (int k = 0; k < chunkItemList.Count; k++)
			{
				Item item2 = chunkItemList[k];
				item2.streamingOutOfView = true;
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
		List<LightReal> removeLightList = new List<LightReal>();
		List<LightReal> removeLightAmbientList = new List<LightReal>();
		for (int l = 0; l < this.gc.lightRealsList.Count; l++)
		{
			try
			{
				if (this.gc.lightRealsList[l].startingChunk == myChunk.chunkID)
				{
					removeLightList.Add(this.gc.lightRealsList[l]);
					if (this.gc.lightRealsList[l].gameObject.activeSelf)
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
			catch
			{
			}
		}
		for (int m = 0; m < this.gc.lightRealsAmbientList.Count; m++)
		{
			if (this.gc.lightRealsAmbientList[m].startingChunk == myChunk.chunkID)
			{
				removeLightAmbientList.Add(this.gc.lightRealsAmbientList[m]);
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
		for (int n = 0; n < removeLightList.Count; n++)
		{
			this.gc.lightRealsList.Remove(removeLightList[n]);
		}
		for (int num = 0; num < removeLightAmbientList.Count; num++)
		{
			this.gc.lightRealsAmbientList.Remove(removeLightAmbientList[num]);
		}
		myChunk.streamingLoaded = false;
		myChunk.streamingLoaded2 = false;
		this.chunksLoaded.Remove(myChunk);
		StreamingTilemaps myStreamingTilemaps = null;
		for (int num2 = 0; num2 < this.tilemaps.Count; num2++)
		{
			if (this.tilemaps[num2].chunk == myChunk)
			{
				myStreamingTilemaps = this.tilemaps[num2];
				break;
			}
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallRpcStreamingDestroyedChunk(myChunk.chunkID, myChunk.worldChunkPos);
		}
		List<StreamingTilemaps> removeChunks = new List<StreamingTilemaps>();
		List<StreamingTilemaps> removeChunksLarge = new List<StreamingTilemaps>();
		List<StreamingTilemaps> removeChunksLong0 = new List<StreamingTilemaps>();
		List<StreamingTilemaps> removeChunksLong = new List<StreamingTilemaps>();
		for (int num3 = 0; num3 < this.tilemaps.Count; num3++)
		{
			if (this.tilemaps[num3].chunkID == myStreamingTilemaps.chunkID)
			{
				removeChunks.Add(this.tilemaps[num3]);
			}
		}
		for (int num4 = 0; num4 < this.tilemapsLarge.Count; num4++)
		{
			if (this.tilemapsLarge[num4].chunkID == myStreamingTilemaps.chunkID)
			{
				removeChunksLarge.Add(this.tilemapsLarge[num4]);
			}
		}
		for (int num5 = 0; num5 < this.tilemapsLong0.Count; num5++)
		{
			if (this.tilemapsLong0[num5].chunkID == myStreamingTilemaps.chunkID)
			{
				removeChunksLong0.Add(this.tilemapsLong0[num5]);
			}
		}
		for (int num6 = 0; num6 < this.tilemapsLong1.Count; num6++)
		{
			if (this.tilemapsLong1[num6].chunkID == myStreamingTilemaps.chunkID)
			{
				removeChunksLong.Add(this.tilemapsLong1[num6]);
			}
		}
		for (int num7 = 0; num7 < removeChunks.Count; num7++)
		{
			for (int num8 = 0; num8 < this.tilemaps.Count; num8++)
			{
				if (this.tilemaps[num8].tilemapsE == removeChunks[num7])
				{
					this.tilemaps[num8].tilemapsE = null;
					this.tilemaps[num8].hasTilemapsE = false;
				}
				if (this.tilemaps[num8].tilemapsW == removeChunks[num7])
				{
					this.tilemaps[num8].tilemapsW = null;
					this.tilemaps[num8].hasTilemapsW = false;
				}
				if (this.tilemaps[num8].tilemapsN == removeChunks[num7])
				{
					this.tilemaps[num8].tilemapsN = null;
					this.tilemaps[num8].hasTilemapsN = false;
				}
				if (this.tilemaps[num8].tilemapsS == removeChunks[num7])
				{
					this.tilemaps[num8].tilemapsS = null;
					this.tilemaps[num8].hasTilemapsS = false;
				}
				if (this.tilemaps[num8].tilemapsNE == removeChunks[num7])
				{
					this.tilemaps[num8].tilemapsNE = null;
					this.tilemaps[num8].hasTilemapsNE = false;
				}
				if (this.tilemaps[num8].tilemapsSE == removeChunks[num7])
				{
					this.tilemaps[num8].tilemapsSE = null;
					this.tilemaps[num8].hasTilemapsSE = false;
				}
				if (this.tilemaps[num8].tilemapsNW == removeChunks[num7])
				{
					this.tilemaps[num8].tilemapsNW = null;
					this.tilemaps[num8].hasTilemapsNW = false;
				}
				if (this.tilemaps[num8].tilemapsSW == removeChunks[num7])
				{
					this.tilemaps[num8].tilemapsSW = null;
					this.tilemaps[num8].hasTilemapsSW = false;
				}
			}
			for (int num9 = 0; num9 < removeChunks[num7].tilemapStreamingObjects.Count; num9++)
			{
				GameObject gameObject = removeChunks[num7].tilemapStreamingObjects[num9];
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
			this.tilemaps.Remove(removeChunks[num7]);
		}
		for (int num10 = 0; num10 < removeChunksLarge.Count; num10++)
		{
			for (int num11 = 0; num11 < removeChunksLarge[num10].tilemapStreamingObjects.Count; num11++)
			{
				GameObject gameObject2 = removeChunksLarge[num10].tilemapStreamingObjects[num11];
				this.tilemapLargeList.Remove(gameObject2);
				this.tilemapLargeList.Insert(this.tilemapLargeList.Count, gameObject2);
				gameObject2.SetActive(false);
				this.tilemapLargeIterator--;
			}
			this.tilemapsLarge.Remove(removeChunksLarge[num10]);
		}
		for (int num12 = 0; num12 < removeChunksLong0.Count; num12++)
		{
			for (int num13 = 0; num13 < removeChunksLong0[num12].tilemapStreamingObjects.Count; num13++)
			{
				GameObject gameObject3 = removeChunksLong0[num12].tilemapStreamingObjects[num13];
				this.tilemapLong0List.Remove(gameObject3);
				this.tilemapLong0List.Insert(this.tilemapLong0List.Count, gameObject3);
				gameObject3.SetActive(false);
				this.tilemapLong0Iterator--;
			}
			this.tilemapsLong0.Remove(removeChunksLong0[num12]);
		}
		for (int num14 = 0; num14 < removeChunksLong.Count; num14++)
		{
			for (int num15 = 0; num15 < removeChunksLong[num14].tilemapStreamingObjects.Count; num15++)
			{
				GameObject gameObject4 = removeChunksLong[num14].tilemapStreamingObjects[num15];
				this.tilemapLong1List.Remove(gameObject4);
				this.tilemapLong1List.Insert(this.tilemapLong1List.Count, gameObject4);
				gameObject4.SetActive(false);
				this.tilemapLong1Iterator--;
			}
			this.tilemapsLong1.Remove(removeChunksLong[num14]);
		}
		List<StreamingTileArray> removeTileArrays = new List<StreamingTileArray>();
		for (int num16 = 0; num16 < this.tileArrays.Count; num16++)
		{
			if (this.tileArrays[num16].chunkID == myStreamingTilemaps.chunkID)
			{
				removeTileArrays.Add(this.tileArrays[num16]);
			}
		}
		for (int num17 = 0; num17 < removeTileArrays.Count; num17++)
		{
			removeTileArrays[num17].RevertAllVars();
			this.tileArrayPool.Remove(removeTileArrays[num17]);
			this.tileArrayPool.Insert(this.tileArrayPool.Count, removeTileArrays[num17]);
			this.streamingTileArrayPoolIterator--;
			this.tileArrays.Remove(removeTileArrays[num17]);
		}
		int worldChunkPosX = this.GetWorldChunkPos(myChunk.chunkX);
		int worldChunkPosY = this.GetWorldChunkPos(myChunk.chunkY);
		WorldChunk myWorldChunk = this.worldChunks[worldChunkPosX, worldChunkPosY];
		this.worldChunkPositions.Remove(myStreamingTilemaps.worldChunkPos);
		if (myStreamingTilemaps.chunkShape == 5)
		{
			if (myStreamingTilemaps.chunkRotate == 0)
			{
				if (myWorldChunk.chunkCorner == 0)
				{
					this.worldChunkPositions.Remove(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
				}
				else if (myWorldChunk.chunkCorner == 1)
				{
					this.worldChunkPositions.Remove(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
				}
			}
			else if (myWorldChunk.chunkCorner == 0)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
			}
			else if (myWorldChunk.chunkCorner == 1)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
			}
		}
		else if (myStreamingTilemaps.chunkShape == 6)
		{
			if (myWorldChunk.chunkCorner == 0)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
				this.worldChunkPositions.Remove(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX + 1), (float)(worldChunkPosY + 1)));
			}
			else if (myWorldChunk.chunkCorner == 1)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX - 1), (float)(worldChunkPosY + 1)));
				this.worldChunkPositions.Remove(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY + 1)));
			}
			else if (myWorldChunk.chunkCorner == 2)
			{
				this.worldChunkPositions.Remove(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX + 1), (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX + 1), (float)worldChunkPosY));
			}
			else if (myWorldChunk.chunkCorner == 3)
			{
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX - 1), (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Remove(new Vector2((float)worldChunkPosX, (float)(worldChunkPosY - 1)));
				this.worldChunkPositions.Remove(new Vector2((float)(worldChunkPosX - 1), (float)worldChunkPosY));
			}
		}
		for (int num18 = 0; num18 < removeChunks.Count; num18++)
		{
			tileArray = removeChunks[num18].streamingTileArray.tileArray;
			tilemapWalls = removeChunks[num18].tilemapWalls;
			tilemapWallTops = removeChunks[num18].tilemapWallTops;
			tilemapFloors = removeChunks[num18].tilemapFloors;
			tilemapFloors2 = removeChunks[num18].tilemapFloors2;
			tilemapFloors3 = removeChunks[num18].tilemapFloors3;
			tilemapFloors4 = removeChunks[num18].tilemapFloors4;
			tilemapLiquid = removeChunks[num18].tilemapLiquid;
			tilemapShadows = removeChunks[num18].tilemapShadows;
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
		int chunkShape = myStreamingTilemaps.chunkShape;
		if (chunkShape != 5)
		{
			if (chunkShape == 6)
			{
			}
		}
		this.buildList = new List<StreamingTilemaps>();
		for (int num23 = 0; num23 < removeChunks.Count; num23++)
		{
			myStreamingTilemaps = removeChunks[num23];
		}
		yield return null;
		this.destroyingChunk = new Vector2(-99999f, -99999f);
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
		this.gc.pathStreaming.UpdateGraph(myAgent.isPlayer - 1, vector);
	}

	public void SetupInitialChunks()
	{
		this.setupInitialChunks = true;
		this.quickLoadChunks = true;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			int num = (int)(agent.tr.position.x / 10.24f);
			int num2 = (int)(agent.tr.position.y / 10.24f);
			if (agent.tr.position.x < 0f)
			{
				num--;
			}
			if (agent.tr.position.y < 0f)
			{
				num2--;
			}
			this.ChangeCameraZPos(agent);
			this.UpdateGraphs(num, num2, agent);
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
				this.LoadChunk(num + 1, num2);
				this.LoadChunk(num + 1, num2 + 1);
				this.LoadChunk(num + 1, num2 - 1);
				this.LoadChunk(num + 1, num2 + 2);
				this.LoadChunk(num + 1, num2 - 2);
				this.LoadChunk(num - 1, num2);
				this.LoadChunk(num - 1, num2 + 1);
				this.LoadChunk(num - 1, num2 - 1);
				this.LoadChunk(num - 1, num2 + 2);
				this.LoadChunk(num - 1, num2 - 2);
				this.LoadChunk(num + 2, num2);
				this.LoadChunk(num + 2, num2 + 1);
				this.LoadChunk(num + 2, num2 - 1);
				this.LoadChunk(num + 2, num2 + 2);
				this.LoadChunk(num + 2, num2 - 2);
				this.LoadChunk(num - 2, num2);
				this.LoadChunk(num - 2, num2 + 1);
				this.LoadChunk(num - 2, num2 - 1);
				this.LoadChunk(num - 2, num2 + 2);
				this.LoadChunk(num - 2, num2 - 2);
			}
		}
	}

	public void ChunkChanges()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			int num = (int)(agent.tr.position.x / 10.24f);
			int num2 = (int)(agent.tr.position.y / 10.24f);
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
			if (num > this.playerPrevPosX[i] && num != this.playerMostRecentChunkX[i])
			{
				Debug.LogError(string.Concat(new object[]
				{
					"CHANGE X: ",
					this.playerPrevPosX[i],
					" -> ",
					num
				}));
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
					this.LoadChunk(num + 2, num2);
					this.LoadChunk(num + 2, num2 + 1);
					this.LoadChunk(num + 2, num2 - 1);
					this.LoadChunk(num + 2, num2 + 2);
					this.LoadChunk(num + 2, num2 - 2);
					List<Vector2> list = new List<Vector2>();
					for (int j = 0; j < this.chunksLoaded.Count; j++)
					{
						if (this.chunksLoaded[j].chunkX <= num - 4)
						{
							list.Add(new Vector2((float)this.chunksLoaded[j].chunkX, (float)this.chunksLoaded[j].chunkY));
						}
					}
					for (int k = 0; k < this.loadChunkQueue.Count; k++)
					{
						if (this.loadChunkQueue[k].x <= (float)(num - 4))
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
				Debug.LogError(string.Concat(new object[]
				{
					"CHANGE X2: ",
					this.playerPrevPosX[i],
					" -> ",
					num
				}));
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
					this.LoadChunk(num - 2, num2);
					this.LoadChunk(num - 2, num2 + 1);
					this.LoadChunk(num - 2, num2 - 1);
					this.LoadChunk(num - 2, num2 + 2);
					this.LoadChunk(num - 2, num2 - 2);
					List<Vector2> list2 = new List<Vector2>();
					for (int m = 0; m < this.chunksLoaded.Count; m++)
					{
						if (this.chunksLoaded[m].chunkX >= num + 4)
						{
							list2.Add(new Vector2((float)this.chunksLoaded[m].chunkX, (float)this.chunksLoaded[m].chunkY));
						}
					}
					for (int n = 0; n < this.loadChunkQueue.Count; n++)
					{
						if (this.loadChunkQueue[n].x >= (float)(num + 4))
						{
							list2.Add(this.loadChunkQueue[n]);
						}
					}
					for (int num3 = 0; num3 < list2.Count; num3++)
					{
						this.RemoveChunk((int)list2[num3].x, (int)list2[num3].y);
					}
				}
			}
			if (num2 > this.playerPrevPosY[i] && num2 != this.playerMostRecentChunkY[i] && !this.smallTest)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"CHANGE Y: ",
					this.playerPrevPosY[i],
					" -> ",
					num2
				}));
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
					this.LoadChunk(num, num2 + 2);
					this.LoadChunk(num + 1, num2 + 2);
					this.LoadChunk(num - 1, num2 + 2);
					this.LoadChunk(num + 2, num2 + 2);
					this.LoadChunk(num - 2, num2 + 2);
					List<Vector2> list3 = new List<Vector2>();
					for (int num4 = 0; num4 < this.chunksLoaded.Count; num4++)
					{
						if (this.chunksLoaded[num4].chunkY <= num2 - 4)
						{
							list3.Add(new Vector2((float)this.chunksLoaded[num4].chunkX, (float)this.chunksLoaded[num4].chunkY));
						}
					}
					for (int num5 = 0; num5 < this.loadChunkQueue.Count; num5++)
					{
						if (this.loadChunkQueue[num5].y <= (float)(num2 - 4))
						{
							list3.Add(this.loadChunkQueue[num5]);
						}
					}
					for (int num6 = 0; num6 < list3.Count; num6++)
					{
						this.RemoveChunk((int)list3[num6].x, (int)list3[num6].y);
					}
				}
			}
			else if (num2 < this.playerPrevPosY[i] && num2 != this.playerMostRecentChunkY[i] && !this.smallTest)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"CHANGE Y2: ",
					this.playerPrevPosY[i],
					" -> ",
					num2
				}));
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
					this.LoadChunk(num, num2 - 2);
					this.LoadChunk(num + 1, num2 - 2);
					this.LoadChunk(num - 1, num2 - 2);
					this.LoadChunk(num + 2, num2 - 2);
					this.LoadChunk(num - 2, num2 - 2);
					List<Vector2> list4 = new List<Vector2>();
					for (int num7 = 0; num7 < this.chunksLoaded.Count; num7++)
					{
						if (this.chunksLoaded[num7].chunkY >= num2 + 4)
						{
							list4.Add(new Vector2((float)this.chunksLoaded[num7].chunkX, (float)this.chunksLoaded[num7].chunkY));
						}
					}
					for (int num8 = 0; num8 < this.loadChunkQueue.Count; num8++)
					{
						if (this.loadChunkQueue[num8].y >= (float)(num2 + 4))
						{
							list4.Add(this.loadChunkQueue[num8]);
						}
					}
					for (int num9 = 0; num9 < list4.Count; num9++)
					{
						this.RemoveChunk((int)list4[num9].x, (int)list4[num9].y);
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
		int worldChunkPos = this.GetWorldChunkPos(posX);
		int worldChunkPos2 = this.GetWorldChunkPos(posY);
		int chunkID = this.GetChunkID(worldChunkPos, worldChunkPos2);
		WorldChunk worldChunk = this.worldChunks[worldChunkPos, worldChunkPos2];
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
			int num = (int)(this.gc.playerAgentList[j].tr.position.x / 10.24f);
			int num2 = (int)(this.gc.playerAgentList[j].tr.position.y / 10.24f);
			if (this.gc.playerAgentList[j].tr.position.x < 0f)
			{
				num--;
			}
			if (this.gc.playerAgentList[j].tr.position.y < 0f)
			{
				num2--;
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
								if (num >= posX + 4 || num2 > posY + 4 || num <= posX - 4 || num2 <= posY - 4)
								{
									flag = true;
								}
							}
							else
							{
								this.tempRemoveY--;
								if (num >= posX + 4 || num2 >= posY + 4 || num <= posX - 4 || num2 < posY - 4)
								{
									flag = true;
								}
							}
						}
						else if (worldChunk.chunkCorner == 0)
						{
							if (num > posX + 4 || num2 >= posY + 4 || num <= posX - 4 || num2 <= posY - 4)
							{
								flag = true;
							}
						}
						else
						{
							this.tempRemoveX--;
							if (num >= posX + 4 || num2 >= posY + 4 || num < posX - 4 || num2 <= posY - 4)
							{
								flag = true;
							}
						}
					}
					else if (worldChunk.chunkShape == 6)
					{
						if (worldChunk.chunkCorner == 0)
						{
							if (num > posX + 4 || num2 > posY + 4 || num <= posX - 4 || num2 <= posY - 4)
							{
								flag = true;
							}
						}
						else if (worldChunk.chunkCorner == 1)
						{
							this.tempRemoveX--;
							if (num >= posX + 4 || num2 > posY + 4 || num < posX - 4 || num2 <= posY - 4)
							{
								flag = true;
							}
						}
						else if (worldChunk.chunkCorner == 2)
						{
							this.tempRemoveY--;
							if (num > posX + 4 || num2 >= posY + 4 || num <= posX - 4 || num2 < posY - 4)
							{
								flag = true;
							}
						}
						else if (worldChunk.chunkCorner == 3)
						{
							this.tempRemoveX--;
							this.tempRemoveY--;
							if (num >= posX + 4 || num2 >= posY + 4 || num < posX - 4 || num2 < posY - 4)
							{
								flag = true;
							}
						}
					}
					else if (num >= posX + 4 || num2 >= posY + 4 || num <= posX - 4 || num2 <= posY - 4)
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
			}
			flag = true;
		}
		if (!flag && this.CanRemoveChunk(posX, posY, this.worldChunkPositions, false))
		{
			this.destroyChunkQueue.Add(new Vector2((float)posX, (float)posY));
			this.destroyChunkQueueTempPos.Add(new Vector2((float)this.tempRemoveX, (float)this.tempRemoveY));
			if (this.loadChunkQueue.Contains(new Vector2((float)posX, (float)posY)) && this.loadingChunk != new Vector2((float)posX, (float)posY))
			{
				this.loadChunkQueue.Remove(new Vector2((float)posX, (float)posY));
			}
		}
	}

	public void EnterBuilding()
	{
	}

	private void Update()
	{
		if (this.gc.loadCompleteReally)
		{
			if (!this.setupInitialChunks)
			{
				this.SetupInitialChunks();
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
						float num = this.gc.playerAgentList[i].tr.position.x / 10.24f;
						float num2 = this.gc.playerAgentList[i].tr.position.y / 10.24f;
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
					for (int l = 0; l < this.chunksLoaded.Count; l++)
					{
						if ((float)this.chunksLoaded[l].chunkX == this.destroyChunkQueueTempPos[0].x && (float)this.chunksLoaded[l].chunkY == this.destroyChunkQueueTempPos[0].y)
						{
							base.StartCoroutine(this.DestroyChunk(this.chunksLoaded[l], (int)this.destroyChunkQueue[0].x, (int)this.destroyChunkQueue[0].y));
							break;
						}
					}
				}
			}
		}
	}
}
