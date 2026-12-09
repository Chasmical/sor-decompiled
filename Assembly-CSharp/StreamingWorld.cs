using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StreamingWorld : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	public GameObject tilemapsStreamingPrefab;

	public float timeToSpawn;

	public bool didSpawn;

	public int playerPrevPosX;

	public int playerPrevPosY;

	public int chunkIDTotal;

	public int playerMostRecentChunkX;

	public int playerMostRecentChunkY;

	public List<Vector2> loadChunkQueue;

	public Vector2 loadingChunk;

	public List<Chunk> chunksLoaded;

	public List<StreamingTilemaps> tilemaps;

	public List<StreamingTileArray> tileArrays;

	public StreamingTilemaps curStreamingTilemaps;

	public bool settingUpTiles;

	private int onlyOne;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = GameResources.gameResources;
		this.RevertAllVars();
		if (this.gc.streamingWorld)
		{
		}
	}

	public void RevertAllVars()
	{
		this.didSpawn = false;
		this.timeToSpawn = 5f;
		this.playerPrevPosX = 4;
		this.playerPrevPosY = 4;
		this.chunkIDTotal = 0;
		this.playerMostRecentChunkX = -99999;
		this.playerMostRecentChunkY = -99999;
		this.loadChunkQueue = new List<Vector2>();
		this.loadingChunk = new Vector2(-99999f, -99999f);
		this.chunksLoaded = new List<Chunk>();
		this.tilemaps = new List<StreamingTilemaps>();
		this.tileArrays = new List<StreamingTileArray>();
	}

	private IEnumerator SpawnWalls()
	{
		yield return null;
		yield break;
	}

	private IEnumerator SpawnTrees()
	{
		float chunkStartTime = Time.realtimeSinceStartup;
		for (int i = 0; i < 40; i++)
		{
			Vector3 myPos = new Vector3((float)global::UnityEngine.Random.Range(0, 60), (float)global::UnityEngine.Random.Range(0, 60));
			ObjectReal myObject = this.gc.poolsScene.SpawnObjectReal("Tree", this.gr.objectPrefabDic["Tree"], myPos).GetComponent<ObjectReal>();
			if (myObject.graphUpdateScene != null && myObject.graphUpdateScene.enabled)
			{
				myObject.graphUpdateScene.Apply();
			}
			yield return null;
		}
		yield break;
	}

	private IEnumerator SpawnChunk(int xPos, int yPos)
	{
		GameObject tilemapStreamingObject = global::UnityEngine.Object.Instantiate<GameObject>(this.tilemapsStreamingPrefab).gameObject;
		tk2dTileMap tilemapWalls = tilemapStreamingObject.transform.Find("TileMapWalls").GetComponent<tk2dTileMap>();
		tilemapWalls.name = "TestWalls";
		tk2dTileMap tilemapWallTops = tilemapStreamingObject.transform.Find("TileMapWallTops").GetComponent<tk2dTileMap>();
		tilemapWallTops.name = "TestWallTops";
		tk2dTileMap tilemapFloors = tilemapStreamingObject.transform.Find("TileMapFloors").GetComponent<tk2dTileMap>();
		tilemapFloors.name = "TestFloors";
		tk2dTileMap tilemapFloors2 = tilemapStreamingObject.transform.Find("TileMapFloors2").GetComponent<tk2dTileMap>();
		tilemapFloors2.name = "TestFloors2";
		tk2dTileMap tilemapFloors3 = tilemapStreamingObject.transform.Find("TileMapFloors3").GetComponent<tk2dTileMap>();
		tilemapFloors3.name = "TestFloor3s";
		tk2dTileMap tilemapFloors4 = tilemapStreamingObject.transform.Find("TileMapFloors4").GetComponent<tk2dTileMap>();
		tilemapFloors4.name = "TestFloors4";
		tk2dTileMap tilemapLiquid = tilemapStreamingObject.transform.Find("TileMapLiquid").GetComponent<tk2dTileMap>();
		tilemapLiquid.name = "TestLiquid";
		tk2dTileMap tilemapShadows = tilemapStreamingObject.transform.Find("TileMapShadows").GetComponent<tk2dTileMap>();
		tilemapShadows.name = "TestShadows";
		tk2dTileMap tilemapOutsideE = tilemapStreamingObject.transform.Find("TileMapOutsideE").GetComponent<tk2dTileMap>();
		tilemapOutsideE.name = "TestOutsideE";
		tk2dTileMap tilemapOutsideW = tilemapStreamingObject.transform.Find("TileMapOutsideW").GetComponent<tk2dTileMap>();
		tilemapOutsideW.name = "TestOutsideW";
		tk2dTileMap tilemapOverlays = tilemapStreamingObject.transform.Find("TileMapOverlays").GetComponent<tk2dTileMap>();
		tilemapOverlays.name = "TestOverlays";
		float chunkStartTime = Time.realtimeSinceStartup;
		float maxChunkTime = 0.001f;
		this.loadingChunk = new Vector2((float)xPos, (float)yPos);
		this.chunkIDTotal++;
		int chunkID = this.chunkIDTotal;
		int randomSeedNum = 5;
		int multiRoomModX = 0;
		int multiRoomModY = 0;
		Debug.LogError(string.Concat(new object[]
		{
			"SPAWN CHUNK ",
			xPos,
			", ",
			yPos,
			" - ",
			chunkID,
			" - ",
			Time.realtimeSinceStartup
		}));
		List<SpawnerBasic> spawnersBasic = new List<SpawnerBasic>();
		ChunkData chunkDataBasic = null;
		for (int num = 0; num < this.gc.chunkLoadBasic.chunkListBasic.Count; num++)
		{
			if (this.gc.chunkLoadBasic.chunkListBasic[num].chunkName == "Test4_AlleyCorner")
			{
				chunkDataBasic = this.gc.chunkLoadBasic.chunkListBasic[num];
				break;
			}
		}
		Vector3 myNewPos = new Vector2(this.gc.loadLevel.chunkSize * (float)xPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + (float)multiRoomModX, this.gc.loadLevel.chunkSize * (float)yPos + this.gc.loadLevel.halfTileSize + this.gc.loadLevel.halfChunkSize + (float)multiRoomModY);
		Debug.LogError("MYNEWPOS: " + myNewPos);
		tilemapStreamingObject.transform.position = new Vector2(myNewPos.x - this.gc.loadLevel.halfChunkSize - 0.32f, myNewPos.y - this.gc.loadLevel.halfChunkSize - 0.32f);
		GameObject myPlayfieldChunk = null;
		myPlayfieldChunk = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.readChunks.chunkPrefab, base.transform.position, base.transform.rotation);
		Chunk myPlayfieldChunkReal = myPlayfieldChunk.GetComponent<Chunk>();
		myPlayfieldChunk.name = chunkDataBasic.chunkName;
		myPlayfieldChunkReal.shape = chunkDataBasic.shape;
		myPlayfieldChunkReal.description = chunkDataBasic.description;
		myPlayfieldChunkReal.functionType = chunkDataBasic.functionType;
		myPlayfieldChunkReal.spawnerList = chunkDataBasic.spawnerList;
		int chunkRotate = 0;
		string chunkDirX = "Normal";
		string chunkDirY = "Normal";
		StreamingTilemaps myStreamingTilemaps = new StreamingTilemaps();
		myStreamingTilemaps.chunk = myPlayfieldChunkReal;
		myStreamingTilemaps.chunkID = chunkID;
		myStreamingTilemaps.pos = new Vector2((float)xPos, (float)yPos);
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
			else if (streamingTilemaps.pos.x == myStreamingTilemaps.pos.x + 1f)
			{
				myStreamingTilemaps.tilemapsE = streamingTilemaps;
				myStreamingTilemaps.hasTilemapsE = true;
				streamingTilemaps.tilemapsW = myStreamingTilemaps;
				streamingTilemaps.hasTilemapsW = true;
			}
			else if (streamingTilemaps.pos.x == myStreamingTilemaps.pos.x - 1f)
			{
				myStreamingTilemaps.tilemapsW = streamingTilemaps;
				myStreamingTilemaps.hasTilemapsW = true;
				streamingTilemaps.tilemapsE = myStreamingTilemaps;
				streamingTilemaps.hasTilemapsE = true;
			}
			else if (streamingTilemaps.pos.y == myStreamingTilemaps.pos.y + 1f)
			{
				myStreamingTilemaps.tilemapsN = streamingTilemaps;
				myStreamingTilemaps.hasTilemapsN = true;
				streamingTilemaps.tilemapsS = myStreamingTilemaps;
				streamingTilemaps.hasTilemapsS = true;
			}
			else if (streamingTilemaps.pos.y == myStreamingTilemaps.pos.y - 1f)
			{
				myStreamingTilemaps.tilemapsS = streamingTilemaps;
				myStreamingTilemaps.hasTilemapsS = true;
				streamingTilemaps.tilemapsN = myStreamingTilemaps;
				streamingTilemaps.hasTilemapsN = true;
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
		myStreamingTilemaps.tilemapOutsideE = tilemapOutsideE;
		myStreamingTilemaps.tilemapOutsideW = tilemapOutsideW;
		myStreamingTilemaps.tilemapOverlays = tilemapOverlays;
		this.tilemaps.Add(myStreamingTilemaps);
		this.curStreamingTilemaps = myStreamingTilemaps;
		StreamingTileArray streamingTileArray = new StreamingTileArray();
		this.tileArrays.Add(streamingTileArray);
		streamingTileArray.tileArray = new TileData[16, 16];
		for (int num3 = 0; num3 < 16; num3++)
		{
			for (int num4 = 0; num4 < 16; num4++)
			{
				streamingTileArray.tileArray[num3, num4] = new TileData();
				streamingTileArray.tileArray[num3, num4].chunkID = chunkID;
			}
		}
		streamingTileArray.chunk = myPlayfieldChunkReal;
		streamingTileArray.chunkID = chunkID;
		streamingTileArray.pos = new Vector2((float)xPos, (float)yPos);
		for (int num5 = 0; num5 < this.tileArrays.Count; num5++)
		{
			StreamingTileArray streamingTileArray2 = this.tileArrays[num5];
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
			else if (streamingTileArray2.pos.x == streamingTileArray.pos.x + 1f)
			{
				streamingTileArray.tileArrayE = streamingTileArray2;
				streamingTileArray.hasTileArrayE = true;
				streamingTileArray2.tileArrayW = streamingTileArray;
				streamingTileArray2.hasTileArrayW = true;
			}
			else if (streamingTileArray2.pos.x == streamingTileArray.pos.x - 1f)
			{
				streamingTileArray.tileArrayW = streamingTileArray2;
				streamingTileArray.hasTileArrayW = true;
				streamingTileArray2.tileArrayE = streamingTileArray;
				streamingTileArray2.hasTileArrayE = true;
			}
			else if (streamingTileArray2.pos.y == streamingTileArray.pos.y + 1f)
			{
				streamingTileArray.tileArrayN = streamingTileArray2;
				streamingTileArray.hasTileArrayN = true;
				streamingTileArray2.tileArrayS = streamingTileArray;
				streamingTileArray2.hasTileArrayS = true;
			}
			else if (streamingTileArray2.pos.y == streamingTileArray.pos.y - 1f)
			{
				streamingTileArray.tileArrayS = streamingTileArray2;
				streamingTileArray.hasTileArrayS = true;
				streamingTileArray2.tileArrayN = streamingTileArray;
				streamingTileArray2.hasTileArrayN = true;
			}
		}
		myStreamingTilemaps.streamingTileArray = streamingTileArray;
		streamingTileArray.streamingTileMaps = myStreamingTilemaps;
		this.gc.tileInfo.tileArray = streamingTileArray.tileArray;
		Vector3 playfieldChunkTransformPosition = myPlayfieldChunk.transform.position;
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
		myPlayfieldChunkReal.chunkID = chunkID;
		myPlayfieldChunkReal.chunkX = xPos;
		myPlayfieldChunkReal.chunkY = yPos;
		myPlayfieldChunkReal.chunkPos = myPlayfieldChunk.transform.position;
		if (chunkRotate == 1)
		{
			myPlayfieldChunk.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			myPlayfieldChunkReal.chunkRotate = chunkRotate;
		}
		if (chunkDirX == "Reverse")
		{
			myPlayfieldChunk.transform.localScale = new Vector3(-0.01f, 0.01f, 1f);
			myPlayfieldChunkReal.chunkDirX = chunkDirX;
		}
		if (chunkDirY == "Reverse")
		{
			myPlayfieldChunk.transform.localScale = new Vector3(myPlayfieldChunk.transform.localScale.x, -0.01f, 1f);
			myPlayfieldChunkReal.chunkDirY = chunkDirY;
		}
		for (int num6 = 0; num6 < myPlayfieldChunkReal.spawnerList.Count; num6++)
		{
			SpawnerBasic spawnerBasic = new SpawnerBasic();
			this.gc.readChunks.CopySpawnerData(myPlayfieldChunkReal.spawnerList[num6], spawnerBasic);
			spawnerBasic.spawnerID = this.gc.spawnerCount++;
			this.gc.spawnerBasicList.Add(spawnerBasic);
			spawnersBasic.Add(spawnerBasic);
			spawnerBasic.startingChunk = chunkID;
			spawnerBasic.startingChunkReal = myPlayfieldChunkReal;
		}
		List<SpawnerBasic> wallList = new List<SpawnerBasic>();
		for (int num7 = 0; num7 < spawnersBasic.Count; num7++)
		{
			SpawnerBasic spawnerBasic2 = spawnersBasic[num7];
			if (spawnerBasic2.spawnerType == "Wall")
			{
				wallList.Add(spawnerBasic2);
			}
		}
		for (int num8 = 0; num8 < wallList.Count; num8++)
		{
			SpawnerBasic spawnerBasic3 = wallList[num8];
			int num9 = global::UnityEngine.Random.Range(num8, wallList.Count);
			wallList[num8] = wallList[num9];
			wallList[num9] = spawnerBasic3;
		}
		for (int i = 0; i < wallList.Count; i++)
		{
			SpawnerBasic mySpawner = wallList[i];
			global::UnityEngine.Random.InitState(randomSeedNum + i);
			this.gc.basicSpawn.DetermineSpawnType(mySpawner);
			spawnersBasic.Remove(mySpawner);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
		}
		Debug.LogError(string.Concat(new object[]
		{
			"SPAWN CHUNK 2 ",
			Time.realtimeSinceStartup,
			" - ",
			wallList.Count
		}));
		List<SpawnerBasic> floorList = new List<SpawnerBasic>();
		for (int num10 = 0; num10 < spawnersBasic.Count; num10++)
		{
			SpawnerBasic spawnerBasic4 = spawnersBasic[num10];
			if (spawnerBasic4.spawnerType == "Floor")
			{
				floorList.Add(spawnerBasic4);
			}
		}
		for (int num11 = 0; num11 < floorList.Count; num11++)
		{
			SpawnerBasic spawnerBasic5 = floorList[num11];
			int num12 = global::UnityEngine.Random.Range(num11, floorList.Count);
			floorList[num11] = floorList[num12];
			floorList[num12] = spawnerBasic5;
		}
		for (int j = 0; j < floorList.Count; j++)
		{
			SpawnerBasic mySpawner2 = floorList[j];
			global::UnityEngine.Random.InitState(randomSeedNum + j);
			this.gc.basicSpawn.DetermineSpawnType(mySpawner2);
			spawnersBasic.Remove(mySpawner2);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
		}
		Debug.LogError(string.Concat(new object[]
		{
			"SPAWN CHUNK 2.5 ",
			Time.realtimeSinceStartup,
			" - ",
			wallList.Count
		}));
		List<SpawnerBasic> lightList = new List<SpawnerBasic>();
		for (int num13 = 0; num13 < spawnersBasic.Count; num13++)
		{
			SpawnerBasic spawnerBasic6 = spawnersBasic[num13];
			if (spawnerBasic6.spawnerType == "Light")
			{
				lightList.Add(spawnerBasic6);
			}
		}
		for (int num14 = 0; num14 < lightList.Count; num14++)
		{
			SpawnerBasic spawnerBasic7 = lightList[num14];
			int num15 = global::UnityEngine.Random.Range(num14, lightList.Count);
			lightList[num14] = lightList[num15];
			lightList[num15] = spawnerBasic7;
		}
		for (int k = 0; k < lightList.Count; k++)
		{
			SpawnerBasic mySpawner3 = lightList[k];
			global::UnityEngine.Random.InitState(randomSeedNum + k);
			this.gc.basicSpawn.DetermineSpawnType(mySpawner3);
			spawnersBasic.Remove(mySpawner3);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
		}
		Debug.LogError(string.Concat(new object[]
		{
			"SPAWN CHUNK 2.7 ",
			Time.realtimeSinceStartup,
			" - ",
			wallList.Count
		}));
		List<SpawnerBasic> otherSpawnerList = new List<SpawnerBasic>();
		for (int num16 = 0; num16 < spawnersBasic.Count; num16++)
		{
			SpawnerBasic spawnerBasic8 = spawnersBasic[num16];
			if (spawnerBasic8.spawnerType != "Wall" && spawnerBasic8.spawnerType != "Floor" && spawnerBasic8.spawnerType != "Light")
			{
				otherSpawnerList.Add(spawnerBasic8);
			}
		}
		for (int num17 = 0; num17 < otherSpawnerList.Count; num17++)
		{
			SpawnerBasic spawnerBasic9 = otherSpawnerList[num17];
			int num18 = global::UnityEngine.Random.Range(num17, otherSpawnerList.Count);
			otherSpawnerList[num17] = otherSpawnerList[num18];
			otherSpawnerList[num18] = spawnerBasic9;
		}
		for (int l = 0; l < otherSpawnerList.Count; l++)
		{
			SpawnerBasic mySpawner4 = otherSpawnerList[l];
			global::UnityEngine.Random.InitState(randomSeedNum + l);
			this.gc.basicSpawn.DetermineSpawnType(mySpawner4);
			spawnersBasic.Remove(mySpawner4);
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
		}
		Debug.LogError(string.Concat(new object[]
		{
			"SPAWN CHUNK 3 ",
			Time.realtimeSinceStartup,
			" - ",
			otherSpawnerList.Count
		}));
		this.settingUpTiles = true;
		this.gc.tileInfo.lastStreamingTileArray = streamingTileArray;
		this.gc.tileInfo.SetupWallTiles(true);
		this.gc.tileInfo.SetupFloorTiles(true);
		Debug.LogError("---------------------------------");
		if (streamingTileArray.hasTileArrayW)
		{
			this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsW;
			this.gc.tileInfo.tileArray = streamingTileArray.tileArrayW.tileArray;
			this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
			for (int num19 = 0; num19 < 18; num19++)
			{
				this.curStreamingTilemaps.tilemapShadows.SetTile(17, num19, 0, -1);
			}
			for (int num20 = 0; num20 < 16; num20++)
			{
				if (this.curStreamingTilemaps.streamingTileArray.tileArray[15, num20].wallMaterial != wallMaterialType.None)
				{
					this.gc.tileInfo.SetupWallTile(15, num20, true);
				}
			}
			for (int num21 = 0; num21 < 18; num21++)
			{
				if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(1, num21, 0) != -1)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(17, num21, 0, -1);
				}
			}
		}
		if (streamingTileArray.hasTileArrayE)
		{
			this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsE;
			this.gc.tileInfo.tileArray = streamingTileArray.tileArrayE.tileArray;
			this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
			for (int num22 = 0; num22 < 16; num22++)
			{
				if (this.curStreamingTilemaps.streamingTileArray.tileArray[0, num22].wallMaterial != wallMaterialType.None)
				{
					this.gc.tileInfo.SetupWallTile(0, num22, true);
				}
			}
			for (int num23 = 0; num23 < 18; num23++)
			{
				if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(17, num23, 0) != -1)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(1, num23, 0, -1);
				}
			}
		}
		if (streamingTileArray.hasTileArrayS)
		{
			this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsS;
			this.gc.tileInfo.tileArray = streamingTileArray.tileArrayS.tileArray;
			this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
			for (int num24 = 0; num24 < 18; num24++)
			{
				this.curStreamingTilemaps.tilemapShadows.SetTile(num24, 17, 0, -1);
			}
			for (int num25 = 0; num25 < 16; num25++)
			{
				if (this.curStreamingTilemaps.streamingTileArray.tileArray[num25, 15].wallMaterial != wallMaterialType.None)
				{
					this.gc.tileInfo.SetupWallTile(num25, 15, true);
				}
			}
			for (int num26 = 0; num26 < 18; num26++)
			{
				if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(num26, 1, 0) != -1)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(num26, 17, 0, -1);
				}
			}
		}
		if (streamingTileArray.hasTileArrayN)
		{
			this.curStreamingTilemaps = this.curStreamingTilemaps.tilemapsN;
			this.gc.tileInfo.tileArray = streamingTileArray.tileArrayN.tileArray;
			this.gc.tileInfo.lastStreamingTileArray = this.curStreamingTilemaps.streamingTileArray;
			for (int num27 = 0; num27 < 16; num27++)
			{
				if (this.curStreamingTilemaps.streamingTileArray.tileArray[num27, 0].wallMaterial != wallMaterialType.None)
				{
					this.curStreamingTilemaps.streamingTileArray.tileArray[num27, 0].wallCollider.transform.Find("LightObstacle").transform.localPosition = new Vector2(0f, 0.56f);
					this.gc.tileInfo.SetupWallTile(num27, 0, true);
				}
			}
			for (int num28 = 0; num28 < 18; num28++)
			{
				if (streamingTileArray.streamingTileMaps.tilemapShadows.GetTile(num28, 17, 0) != -1)
				{
					this.curStreamingTilemaps.tilemapShadows.SetTile(num28, 1, 0, -1);
				}
			}
		}
		this.settingUpTiles = false;
		Debug.LogError("SPAWN CHUNK 3.5 " + Time.realtimeSinceStartup);
		this.curStreamingTilemaps = streamingTileArray.streamingTileMaps;
		this.gc.tileInfo.tileArray = streamingTileArray.tileArray;
		this.gc.tileInfo.tilemapWalls = this.curStreamingTilemaps.tilemapWalls;
		for (int m = 0; m < this.gc.tileInfo.tileArray.GetLength(0); m++)
		{
			for (int n = 0; n < this.gc.tileInfo.tileArray.GetLength(1); n++)
			{
				TileData myTileData = this.gc.tileInfo.tileArray[m, n];
				this.gc.tileInfo.BuildWallObject(myTileData, streamingTileArray);
				if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
				{
					yield return null;
					chunkStartTime = Time.realtimeSinceStartup;
				}
			}
		}
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int num29 = 0; num29 < objectRealList.Count; num29++)
		{
			ObjectReal objectReal = objectRealList[num29];
			if (objectReal.startingChunk == chunkID && (objectReal.objectName == "Door" || objectReal.objectName == "Window"))
			{
				if (objectReal.objectName == "Door")
				{
					this.gc.loadLevel.ClearDoorWindowWalls("Door", objectReal.tr.position.x, objectReal.tr.position.y);
					if (this.gc.serverPlayer && !this.gc.tileInfo.doorPositions.Contains(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y)))
					{
						this.gc.tileInfo.doorPositions.Add(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y));
					}
				}
				else if (objectReal.objectName == "Window")
				{
					if (objectReal.direction == "N" || objectReal.direction == "S")
					{
						this.gc.loadLevel.ClearDoorWindowWalls("WindowNS", objectReal.tr.position.x, objectReal.tr.position.y);
						if (this.gc.serverPlayer && !this.gc.tileInfo.windowPositionsNS.Contains(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y)))
						{
							this.gc.tileInfo.windowPositionsNS.Add(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y));
						}
					}
					else
					{
						this.gc.loadLevel.ClearDoorWindowWalls("WindowEW", objectReal.tr.position.x, objectReal.tr.position.y);
						if (this.gc.serverPlayer && !this.gc.tileInfo.windowPositionsEW.Contains(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y)))
						{
							this.gc.tileInfo.windowPositionsEW.Add(new Vector2(objectReal.tr.position.x, objectReal.tr.position.y));
						}
					}
				}
			}
		}
		Debug.LogError("SPAWN CHUNK 4 " + Time.realtimeSinceStartup);
		tilemapWalls.Build();
		tilemapWallTops.Build();
		tilemapFloors.Build();
		tilemapFloors2.Build();
		tilemapFloors3.Build();
		tilemapFloors4.Build();
		tilemapShadows.Build();
		if (myStreamingTilemaps.hasTilemapsW)
		{
			myStreamingTilemaps.tilemapsW.tilemapWalls.Build();
			myStreamingTilemaps.tilemapsW.tilemapWallTops.Build();
			myStreamingTilemaps.tilemapsW.tilemapFloors.Build();
			myStreamingTilemaps.tilemapsW.tilemapFloors2.Build();
			myStreamingTilemaps.tilemapsW.tilemapFloors3.Build();
			myStreamingTilemaps.tilemapsW.tilemapFloors4.Build();
			myStreamingTilemaps.tilemapsW.tilemapShadows.Build();
		}
		if (myStreamingTilemaps.hasTilemapsE)
		{
			myStreamingTilemaps.tilemapsE.tilemapWalls.Build();
			myStreamingTilemaps.tilemapsE.tilemapWallTops.Build();
			myStreamingTilemaps.tilemapsE.tilemapFloors.Build();
			myStreamingTilemaps.tilemapsE.tilemapFloors2.Build();
			myStreamingTilemaps.tilemapsE.tilemapFloors3.Build();
			myStreamingTilemaps.tilemapsE.tilemapFloors4.Build();
			myStreamingTilemaps.tilemapsE.tilemapShadows.Build();
		}
		if (myStreamingTilemaps.hasTilemapsN)
		{
			myStreamingTilemaps.tilemapsN.tilemapWalls.Build();
			myStreamingTilemaps.tilemapsN.tilemapWallTops.Build();
			myStreamingTilemaps.tilemapsN.tilemapFloors.Build();
			myStreamingTilemaps.tilemapsN.tilemapFloors2.Build();
			myStreamingTilemaps.tilemapsN.tilemapFloors3.Build();
			myStreamingTilemaps.tilemapsN.tilemapFloors4.Build();
			myStreamingTilemaps.tilemapsN.tilemapShadows.Build();
		}
		if (myStreamingTilemaps.hasTilemapsS)
		{
			myStreamingTilemaps.tilemapsS.tilemapWalls.Build();
			myStreamingTilemaps.tilemapsS.tilemapWallTops.Build();
			myStreamingTilemaps.tilemapsS.tilemapFloors.Build();
			myStreamingTilemaps.tilemapsS.tilemapFloors2.Build();
			myStreamingTilemaps.tilemapsS.tilemapFloors3.Build();
			myStreamingTilemaps.tilemapsS.tilemapFloors4.Build();
			myStreamingTilemaps.tilemapsS.tilemapShadows.Build();
		}
		this.gc.tileInfo.tilemapWalls.Build();
		this.gc.tileInfo.tilemapWallTops.Build();
		this.gc.tileInfo.tilemapFloors.Build();
		this.gc.tileInfo.tilemapFloors2.Build();
		this.gc.tileInfo.tilemapFloors3.Build();
		this.gc.tileInfo.tilemapFloors4.Build();
		this.gc.tileInfo.tilemapLiquid.Build();
		this.gc.tileInfo.tilemapShadows.Build();
		this.gc.tileInfo.tilemapOutsideE.Build();
		this.gc.tileInfo.tilemapOutsideW.Build();
		this.gc.tileInfo.tilemapOverlays.Build();
		myPlayfieldChunkReal.streamingLoaded = true;
		yield return null;
		myPlayfieldChunkReal.streamingLoaded2 = true;
		this.chunksLoaded.Add(myPlayfieldChunkReal);
		this.loadingChunk = new Vector2(-99999f, -99999f);
		this.loadChunkQueue.RemoveAt(0);
		Debug.LogError("SPAWN CHUNK 5 " + Time.realtimeSinceStartup);
		yield break;
	}

	private IEnumerator DestroyChunk(Chunk myChunk)
	{
		Debug.LogError(string.Concat(new object[] { "DC: ", myChunk.chunkX, ", ", myChunk.chunkY, " - ", myChunk.chunkID }));
		Vector2 chunkCenter = myChunk.transform.position;
		float minX = myChunk.transform.position.x - 5f;
		float maxX = myChunk.transform.position.x + 5f;
		float maxY = myChunk.transform.position.y + 5f;
		float minY = myChunk.transform.position.y - 5f;
		int xPosition = 0;
		int yPosition = 0;
		for (float num = minX + 0.32f; num < maxX; num += 0.64f)
		{
			for (float num2 = minY + 0.32f; num2 < maxY; num2 += 0.64f)
			{
				num = Mathf.Round(num * 100f) / 100f;
				num2 = Mathf.Round(num2 * 100f) / 100f;
				this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(num, num2), out xPosition, out yPosition);
				this.gc.tileInfo.tileArray[xPosition, yPosition] = new TileData();
				this.gc.tileInfo.tilemapWalls.SetTile(xPosition, yPosition, 0, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 0, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 1, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 2, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 3, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 4, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 5, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 6, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 7, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 8, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(xPosition, yPosition + 1, 9, -1);
				this.gc.tileInfo.tilemapFloors.SetTile(xPosition, yPosition, 0, -1);
				this.gc.tileInfo.tilemapFloors3.SetTile(xPosition, yPosition, 0, -1);
				this.gc.tileInfo.tilemapFloors4.SetTile(xPosition, yPosition, 0, -1);
				this.gc.tileInfo.tilemapLiquid.SetTile(xPosition, yPosition, 0, -1);
				this.gc.tileInfo.tilemapShadows.SetTile(xPosition, yPosition, 0, -1);
				this.gc.tileInfo.tilemapOutsideE.SetTile(xPosition, yPosition, 0, -1);
				this.gc.tileInfo.tilemapOutsideW.SetTile(xPosition, yPosition, 0, -1);
				this.gc.tileInfo.tilemapOverlays.SetTile(xPosition, yPosition, 0, -1);
			}
		}
		this.gc.poolsScene.ResetPoolChunk(myChunk.wallsListReal);
		this.gc.poolsScene.ResetPoolAgentChunk(myChunk.chunkID);
		this.gc.poolsScene.ResetPoolObjectRealChunk(myChunk.chunkID);
		List<LightReal> removeLightList = new List<LightReal>();
		List<LightReal> removeLightAmbientList = new List<LightReal>();
		for (int i = 0; i < this.gc.lightRealsList.Count; i++)
		{
			try
			{
				if (this.gc.lightRealsList[i].startingChunk == myChunk.chunkID)
				{
					removeLightList.Add(this.gc.lightRealsList[i]);
					if (this.gc.lightRealsList[i].name != "LightRealAgent" && this.gc.lightRealsList[i].name != "RogueLight")
					{
						global::UnityEngine.Object.Destroy(this.gc.lightRealsList[i].gameObject);
					}
					else if (this.gc.lightRealsList[i].name == "RogueLight")
					{
						this.gc.lightRealsList[i].gameObject.SetActive(false);
					}
				}
			}
			catch
			{
			}
		}
		for (int j = 0; j < this.gc.lightRealsAmbientList.Count; j++)
		{
			if (this.gc.lightRealsAmbientList[j].startingChunk == myChunk.chunkID)
			{
				removeLightAmbientList.Add(this.gc.lightRealsAmbientList[j]);
				try
				{
					global::UnityEngine.Object.Destroy(this.gc.lightRealsAmbientList[j].gameObject);
				}
				catch
				{
				}
			}
		}
		for (int k = 0; k < removeLightList.Count; k++)
		{
			this.gc.lightRealsList.Remove(removeLightList[k]);
		}
		for (int l = 0; l < removeLightAmbientList.Count; l++)
		{
			this.gc.lightRealsAmbientList.Remove(removeLightAmbientList[l]);
		}
		myChunk.streamingLoaded = false;
		myChunk.streamingLoaded2 = false;
		this.chunksLoaded.Remove(myChunk);
		for (int m = 0; m < this.tilemaps.Count; m++)
		{
			if (this.tilemaps[m].chunk == myChunk)
			{
				this.tilemaps.Remove(this.tilemaps[m]);
				break;
			}
		}
		global::UnityEngine.Object.Destroy(myChunk.gameObject);
		this.gc.tileInfo.tilemapWalls.Build();
		this.gc.tileInfo.tilemapWallTops.Build();
		this.gc.tileInfo.tilemapFloors.Build();
		this.gc.tileInfo.tilemapFloors3.Build();
		this.gc.tileInfo.tilemapFloors4.Build();
		this.gc.tileInfo.tilemapLiquid.Build();
		this.gc.tileInfo.tilemapShadows.Build();
		this.gc.tileInfo.tilemapOutsideE.Build();
		this.gc.tileInfo.tilemapOutsideW.Build();
		this.gc.tileInfo.tilemapOverlays.Build();
		yield return null;
		yield break;
	}

	public void ChunkChanges()
	{
		Agent playerAgent = this.gc.playerAgent;
		int num = (int)(this.gc.playerAgent.tr.position.x / 10f);
		int num2 = (int)(this.gc.playerAgent.tr.position.y / 10f);
		bool flag = true;
		if (flag)
		{
			if (num > this.playerPrevPosX && num != this.playerMostRecentChunkX)
			{
				Debug.LogError(string.Concat(new object[] { "CHANGE X: ", this.playerPrevPosX, " -> ", num }));
				this.playerMostRecentChunkX = this.playerPrevPosX;
				this.playerPrevPosX = num;
				this.LoadChunk(num + 2, num2);
			}
			else if (num >= this.playerPrevPosX || num == this.playerMostRecentChunkX)
			{
				if (num2 <= this.playerPrevPosY || num2 == this.playerMostRecentChunkY)
				{
					if (num2 < this.playerPrevPosY && num2 != this.playerMostRecentChunkY && this.onlyOne < 2)
					{
						Debug.LogError(string.Concat(new object[] { "CHANGE Y: ", this.playerPrevPosY, " -> ", num2 }));
						this.playerMostRecentChunkY = this.playerPrevPosY;
						this.playerPrevPosY = num2;
					}
				}
			}
		}
		else
		{
			if (num != this.playerMostRecentChunkX)
			{
				if (num > this.playerPrevPosX)
				{
					Debug.LogError(string.Concat(new object[] { "CHANGE X: ", this.playerPrevPosX, " -> ", num }));
					this.playerMostRecentChunkX = this.playerPrevPosX;
					this.LoadChunk(num + 2, num2);
					this.LoadChunk(num + 2, num2 + 1);
					this.LoadChunk(num + 2, num2 - 1);
					this.LoadChunk(num + 2, num2 + 2);
					this.LoadChunk(num + 2, num2 - 2);
					this.RemoveChunk(num - 3, num2);
					this.RemoveChunk(num - 3, num2 + 1);
					this.RemoveChunk(num - 3, num2 - 1);
					this.RemoveChunk(num - 3, num2 + 2);
					this.RemoveChunk(num - 3, num2 - 2);
					this.RemoveChunk(num - 4, num2);
					this.RemoveChunk(num - 4, num2 + 1);
					this.RemoveChunk(num - 4, num2 - 1);
					this.RemoveChunk(num - 4, num2 + 2);
					this.RemoveChunk(num - 4, num2 - 2);
				}
				else if (num < this.playerPrevPosX)
				{
					Debug.LogError(string.Concat(new object[] { "CHANGE X: ", this.playerPrevPosX, " -> ", num }));
					this.playerMostRecentChunkX = this.playerPrevPosX;
					this.LoadChunk(num - 2, num2);
					this.LoadChunk(num - 2, num2 + 1);
					this.LoadChunk(num - 2, num2 - 1);
					this.LoadChunk(num - 2, num2 + 2);
					this.LoadChunk(num - 2, num2 - 2);
					this.RemoveChunk(num + 3, num2);
					this.RemoveChunk(num + 3, num2 + 1);
					this.RemoveChunk(num + 3, num2 - 1);
					this.RemoveChunk(num + 3, num2 + 2);
					this.RemoveChunk(num + 3, num2 - 2);
					this.RemoveChunk(num + 4, num2);
					this.RemoveChunk(num + 4, num2 + 1);
					this.RemoveChunk(num + 4, num2 - 1);
					this.RemoveChunk(num + 4, num2 + 2);
					this.RemoveChunk(num + 4, num2 - 2);
				}
			}
			if (num2 != this.playerMostRecentChunkY)
			{
				if (num2 > this.playerPrevPosY)
				{
					Debug.LogError(string.Concat(new object[] { "CHANGE Y: ", this.playerPrevPosY, " -> ", num2 }));
					this.playerMostRecentChunkY = this.playerPrevPosY;
					this.LoadChunk(num, num2 + 2);
					this.LoadChunk(num + 1, num2 + 2);
					this.LoadChunk(num - 1, num2 + 2);
					this.LoadChunk(num + 2, num2 + 2);
					this.LoadChunk(num - 2, num2 + 2);
					this.RemoveChunk(num, num2 - 3);
					this.RemoveChunk(num + 1, num2 - 3);
					this.RemoveChunk(num - 1, num2 - 3);
					this.RemoveChunk(num + 2, num2 - 3);
					this.RemoveChunk(num - 2, num2 - 3);
					this.RemoveChunk(num, num2 - 4);
					this.RemoveChunk(num + 1, num2 - 4);
					this.RemoveChunk(num - 1, num2 - 4);
					this.RemoveChunk(num + 2, num2 - 4);
					this.RemoveChunk(num - 2, num2 - 4);
				}
				else if (num2 < this.playerPrevPosY)
				{
					Debug.LogError(string.Concat(new object[] { "CHANGE Y: ", this.playerPrevPosY, " -> ", num2 }));
					this.playerMostRecentChunkY = this.playerPrevPosY;
					this.LoadChunk(num, num2 - 2);
					this.LoadChunk(num + 1, num2 - 2);
					this.LoadChunk(num - 1, num2 - 2);
					this.LoadChunk(num + 2, num2 - 2);
					this.LoadChunk(num - 2, num2 - 2);
					this.RemoveChunk(num, num2 + 3);
					this.RemoveChunk(num + 1, num2 + 3);
					this.RemoveChunk(num - 1, num2 + 3);
					this.RemoveChunk(num + 2, num2 + 3);
					this.RemoveChunk(num - 2, num2 + 3);
					this.RemoveChunk(num, num2 + 4);
					this.RemoveChunk(num + 1, num2 + 4);
					this.RemoveChunk(num - 1, num2 + 4);
					this.RemoveChunk(num + 2, num2 + 4);
					this.RemoveChunk(num - 2, num2 + 4);
				}
			}
			this.playerPrevPosX = num;
			this.playerPrevPosY = num2;
		}
	}

	public void LoadChunk(int posX, int posY)
	{
		this.loadChunkQueue.Add(new Vector2((float)posX, (float)posY));
	}

	public void RemoveChunk(int posX, int posY)
	{
		posY++;
		for (int i = 0; i < this.chunksLoaded.Count; i++)
		{
			Chunk chunk = this.chunksLoaded[i];
			if (chunk.chunkX == posX && chunk.chunkY == posY)
			{
				base.StartCoroutine(this.DestroyChunk(chunk));
			}
		}
	}

	private void Update()
	{
		if (this.gc.loadCompleteReally)
		{
			this.timeToSpawn -= Time.deltaTime;
			if (this.timeToSpawn <= 0f)
			{
				this.timeToSpawn = 1f;
				if (!this.didSpawn)
				{
				}
			}
			this.ChunkChanges();
			if (this.loadChunkQueue.Count > 0 && this.loadChunkQueue[0].x != this.loadingChunk.x && this.loadChunkQueue[0].y != this.loadingChunk.y)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"START: ",
					this.loadChunkQueue.Count,
					" - ",
					this.loadChunkQueue[0].x,
					", ",
					this.loadChunkQueue[0].y
				}));
				base.StartCoroutine(this.SpawnChunk((int)this.loadChunkQueue[0].x, (int)this.loadChunkQueue[0].y));
			}
		}
	}
}
