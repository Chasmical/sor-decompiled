using System;
using System.Collections;
using System.Collections.Generic;
using Mirror;
using Pathfinding;
using UnityEngine;

public class PoolsScene : MonoBehaviour
{
	public static PoolsScene poolsScene;

	private GameController gc;

	private GameResources gr;

	public Sprite LightObstacle;

	public int numWallTypes;

	public int numWallOffsets;

	public int bigNumWalls;

	public int[] wallInitial;

	public int[] wallCount;

	public int[] wallIterator;

	public GameObject[] wallPrefabs;

	public Vector2[] wallSize;

	public Vector2[] wallOffset;

	public List<GameObject>[] wallList;

	public List<SpriteRenderer>[] wallLightObstacleList;

	public GameObject wallPrefab1;

	public GameObject wallPrefab2;

	public GameObject wallPrefab3;

	public GameObject wallPrefab4;

	public GameObject wallPrefab5;

	public GameObject wallPrefab6;

	public GameObject wallPrefab7;

	public GameObject wallPrefab8;

	public GameObject wallPrefab9;

	public GameObject wallPrefab10;

	public GameObject wallPrefab1_1;

	public GameObject wallPrefab2_1;

	public GameObject wallPrefab3_1;

	public GameObject wallPrefab4_1;

	public GameObject wallPrefab5_1;

	public GameObject wallPrefab6_1;

	public GameObject wallPrefab7_1;

	public GameObject wallPrefab8_1;

	public GameObject wallPrefab9_1;

	public GameObject wallPrefab10_1;

	public GameObject wallPrefab1_2;

	public GameObject wallPrefab2_2;

	public GameObject wallPrefab3_2;

	public GameObject wallPrefab4_2;

	public GameObject wallPrefab5_2;

	public GameObject wallPrefab6_2;

	public GameObject wallPrefab7_2;

	public GameObject wallPrefab8_2;

	public GameObject wallPrefab9_2;

	public GameObject wallPrefab10_2;

	public GameObject wallPrefab1_3;

	public GameObject wallPrefab2_3;

	public GameObject wallPrefab3_3;

	public GameObject wallPrefab4_3;

	public GameObject wallPrefab5_3;

	public GameObject wallPrefab6_3;

	public GameObject wallPrefab7_3;

	public GameObject wallPrefab8_3;

	public GameObject wallPrefab9_3;

	public GameObject wallPrefab10_3;

	public GameObject wallPrefab1_4;

	public GameObject wallPrefab2_4;

	public GameObject wallPrefab3_4;

	public GameObject wallPrefab4_4;

	public GameObject wallPrefab5_4;

	public GameObject wallPrefab6_4;

	public GameObject wallPrefab7_4;

	public GameObject wallPrefab8_4;

	public GameObject wallPrefab9_4;

	public GameObject wallPrefab10_4;

	public GameObject wallPrefab1_5;

	public GameObject wallPrefab2_5;

	public GameObject wallPrefab3_5;

	public GameObject wallPrefab4_5;

	public GameObject wallPrefab5_5;

	public GameObject wallPrefab6_5;

	public GameObject wallPrefab7_5;

	public GameObject wallPrefab8_5;

	public GameObject wallPrefab9_5;

	public GameObject wallPrefab10_5;

	public GameObject wallPrefab1_6;

	public GameObject wallPrefab2_6;

	public GameObject wallPrefab3_6;

	public GameObject wallPrefab4_6;

	public GameObject wallPrefab5_6;

	public GameObject wallPrefab6_6;

	public GameObject wallPrefab7_6;

	public GameObject wallPrefab8_6;

	public GameObject wallPrefab9_6;

	public GameObject wallPrefab10_6;

	public GameObject wallPrefab1_7;

	public GameObject wallPrefab2_7;

	public GameObject wallPrefab3_7;

	public GameObject wallPrefab4_7;

	public GameObject wallPrefab5_7;

	public GameObject wallPrefab6_7;

	public GameObject wallPrefab7_7;

	public GameObject wallPrefab8_7;

	public GameObject wallPrefab9_7;

	public GameObject wallPrefab10_7;

	public GameObject wallPrefab1_8;

	public GameObject wallPrefab2_8;

	public GameObject wallPrefab3_8;

	public GameObject wallPrefab4_8;

	public GameObject wallPrefab5_8;

	public GameObject wallPrefab6_8;

	public GameObject wallPrefab7_8;

	public GameObject wallPrefab8_8;

	public GameObject wallPrefab9_8;

	public GameObject wallPrefab10_8;

	public GameObject wallPrefab1_NL;

	public GameObject wallPrefab2_NL;

	public GameObject wallPrefab3_NL;

	public GameObject wallPrefab4_NL;

	public GameObject wallPrefab5_NL;

	public GameObject wallPrefab6_NL;

	public GameObject wallPrefab7_NL;

	public GameObject wallPrefab8_NL;

	public GameObject wallPrefab9_NL;

	public GameObject wallPrefab10_NL;

	public GameObject wallPrefab1_NL_1;

	public GameObject wallPrefab2_NL_1;

	public GameObject wallPrefab3_NL_1;

	public GameObject wallPrefab4_NL_1;

	public GameObject wallPrefab5_NL_1;

	public GameObject wallPrefab6_NL_1;

	public GameObject wallPrefab7_NL_1;

	public GameObject wallPrefab8_NL_1;

	public GameObject wallPrefab9_NL_1;

	public GameObject wallPrefab10_NL_1;

	public GameObject wallPrefab1_NL_2;

	public GameObject wallPrefab2_NL_2;

	public GameObject wallPrefab3_NL_2;

	public GameObject wallPrefab4_NL_2;

	public GameObject wallPrefab5_NL_2;

	public GameObject wallPrefab6_NL_2;

	public GameObject wallPrefab7_NL_2;

	public GameObject wallPrefab8_NL_2;

	public GameObject wallPrefab9_NL_2;

	public GameObject wallPrefab10_NL_2;

	public GameObject wallPrefab1_NL_3;

	public GameObject wallPrefab2_NL_3;

	public GameObject wallPrefab3_NL_3;

	public GameObject wallPrefab4_NL_3;

	public GameObject wallPrefab5_NL_3;

	public GameObject wallPrefab6_NL_3;

	public GameObject wallPrefab7_NL_3;

	public GameObject wallPrefab8_NL_3;

	public GameObject wallPrefab9_NL_3;

	public GameObject wallPrefab10_NL_3;

	public GameObject wallPrefab1_NL_4;

	public GameObject wallPrefab2_NL_4;

	public GameObject wallPrefab3_NL_4;

	public GameObject wallPrefab4_NL_4;

	public GameObject wallPrefab5_NL_4;

	public GameObject wallPrefab6_NL_4;

	public GameObject wallPrefab7_NL_4;

	public GameObject wallPrefab8_NL_4;

	public GameObject wallPrefab9_NL_4;

	public GameObject wallPrefab10_NL_4;

	public GameObject wallPrefab1_NL_5;

	public GameObject wallPrefab2_NL_5;

	public GameObject wallPrefab3_NL_5;

	public GameObject wallPrefab4_NL_5;

	public GameObject wallPrefab5_NL_5;

	public GameObject wallPrefab6_NL_5;

	public GameObject wallPrefab7_NL_5;

	public GameObject wallPrefab8_NL_5;

	public GameObject wallPrefab9_NL_5;

	public GameObject wallPrefab10_NL_5;

	public GameObject wallPrefab1_NL_6;

	public GameObject wallPrefab2_NL_6;

	public GameObject wallPrefab3_NL_6;

	public GameObject wallPrefab4_NL_6;

	public GameObject wallPrefab5_NL_6;

	public GameObject wallPrefab6_NL_6;

	public GameObject wallPrefab7_NL_6;

	public GameObject wallPrefab8_NL_6;

	public GameObject wallPrefab9_NL_6;

	public GameObject wallPrefab10_NL_6;

	public GameObject wallPrefab1_NL_7;

	public GameObject wallPrefab2_NL_7;

	public GameObject wallPrefab3_NL_7;

	public GameObject wallPrefab4_NL_7;

	public GameObject wallPrefab5_NL_7;

	public GameObject wallPrefab6_NL_7;

	public GameObject wallPrefab7_NL_7;

	public GameObject wallPrefab8_NL_7;

	public GameObject wallPrefab9_NL_7;

	public GameObject wallPrefab10_NL_7;

	public GameObject wallPrefab1_NL_8;

	public GameObject wallPrefab2_NL_8;

	public GameObject wallPrefab3_NL_8;

	public GameObject wallPrefab4_NL_8;

	public GameObject wallPrefab5_NL_8;

	public GameObject wallPrefab6_NL_8;

	public GameObject wallPrefab7_NL_8;

	public GameObject wallPrefab8_NL_8;

	public GameObject wallPrefab9_NL_8;

	public GameObject wallPrefab10_NL_8;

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

	public List<GameObject> wallNormalList = new List<GameObject>();

	public List<GameObject> wallNormalFrontList = new List<GameObject>();

	public List<GameObject> wallBorderList = new List<GameObject>();

	public List<GameObject> wallBorderFrontList = new List<GameObject>();

	public List<GameObject> wallWoodList = new List<GameObject>();

	public List<GameObject> wallWoodFrontList = new List<GameObject>();

	public List<GameObject> wallSteelList = new List<GameObject>();

	public List<GameObject> wallSteelFrontList = new List<GameObject>();

	public List<GameObject> wallGlassList = new List<GameObject>();

	public List<GameObject> wallGlassFrontList = new List<GameObject>();

	public List<SpriteRenderer> wallNormalLightObstacleList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallNormalLightObstacleFrontList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallBorderLightObstacleList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallBorderLightObstacleFrontList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallWoodLightObstacleList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallWoodLightObstacleFrontList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallSteelLightObstacleList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallSteelLightObstacleFrontList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallGlassLightObstacleList = new List<SpriteRenderer>();

	public List<SpriteRenderer> wallGlassLightObstacleFrontList = new List<SpriteRenderer>();

	public int wallNormalIterator;

	public int wallNormalFrontIterator;

	public int wallBorderIterator;

	public int wallBorderFrontIterator;

	public int wallWoodIterator;

	public int wallWoodFrontIterator;

	public int wallSteelIterator;

	public int wallSteelFrontIterator;

	public int wallGlassIterator;

	public int wallGlassFrontIterator;

	public bool poolLoaded;

	private Vector2 lightObstaclePosition;

	private Transform tr;

	private Transform wallsPoolTr;

	private Transform objectRealsPoolTr;

	public int wallNormalCount;

	public int wallNormalFrontCount;

	public int wallBorderCount;

	public int wallBorderFrontCount;

	public int wallWoodCount;

	public int wallWoodFrontCount;

	public int wallSteelCount;

	public int wallSteelFrontCount;

	public int wallGlassCount;

	public int wallGlassFrontCount;

	public int wallNormalInitial;

	public int wallNormalFrontInitial;

	public int wallBorderInitial;

	public int wallBorderFrontInitial;

	public int wallWoodInitial;

	public int wallWoodFrontInitial;

	public int wallSteelInitial;

	public int wallSteelFrontInitial;

	public int wallGlassInitial;

	public int wallGlassFrontInitial;

	public uint[] objectRealAssetId;

	public Dictionary<string, GameObject> objectRealAssetIDDic = new Dictionary<string, GameObject>();

	public List<GameObject> streamingChunkWallList = new List<GameObject>();

	public List<ObjectReal> streamingChunkObjectRealList = new List<ObjectReal>();

	public bool NLWalls;

	public bool spawnStreamingInitial;

	private bool resettingPoolChunk;

	public Dictionary<string, ObjectRealPool> objectRealPoolDic = new Dictionary<string, ObjectRealPool>();

	public Dictionary<string, ObjectRealPool> objectRealLocalPoolDic = new Dictionary<string, ObjectRealPool>();

	public bool clientLateEnableObjectLogs;

	private bool resettingPoolObjectRealChunk;

	public List<GameObject> agentListGo = new List<GameObject>();

	public List<Agent> agentList = new List<Agent>();

	public int agentIterator;

	public int agentCount;

	public List<GameObject> agentLocalListGo = new List<GameObject>();

	public List<Agent> agentLocalList = new List<Agent>();

	public int agentLocalIterator;

	public int agentLocalCount;

	public List<GameObject> objectAgentListGo = new List<GameObject>();

	public List<Agent> objectAgentList = new List<Agent>();

	public int objectAgentIterator;

	public int objectAgentCount;

	private bool resettingPoolAgentChunk;

	public uint agentAssetId { get; set; }

	public uint itemAssetID { get; set; }

	public uint factoryObjectAssetID { get; set; }

	public uint fireAssetID { get; set; }

	public uint gasAssetID { get; set; }

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.wallNormalInitial = 1000;
		this.wallNormalFrontInitial = 1000;
		this.wallBorderInitial = 1500;
		this.wallBorderFrontInitial = 1500;
		this.wallWoodInitial = 500;
		this.wallWoodFrontInitial = 500;
		this.wallSteelInitial = 500;
		this.wallSteelFrontInitial = 500;
		this.wallGlassInitial = 500;
		this.wallGlassFrontInitial = 500;
		this.lightObstaclePosition = new Vector2(0f, 0.56f);
		if (this.gc.loadPoolsScene)
		{
			if (PoolsScene.poolsScene != this && PoolsScene.poolsScene != null)
			{
				Object.Destroy(base.gameObject);
			}
			else
			{
				PoolsScene.poolsScene = this;
				this.tr = base.transform;
				this.wallsPoolTr = this.tr.Find("WallsPool").transform;
				this.objectRealsPoolTr = this.tr.Find("ObjectRealsPool").transform;
				this.poolLoaded = true;
			}
		}
		this.SetupWalls();
	}

	public void SetupWalls()
	{
		this.numWallTypes = 10;
		this.numWallOffsets = 8;
		this.bigNumWalls = 100;
		this.wallInitial = new int[this.numWallTypes];
		this.wallCount = new int[this.bigNumWalls];
		this.wallIterator = new int[this.bigNumWalls];
		this.wallPrefabs = new GameObject[this.bigNumWalls];
		this.wallSize = new Vector2[this.numWallTypes];
		this.wallOffset = new Vector2[this.numWallOffsets];
		this.wallList = new List<GameObject>[this.bigNumWalls];
		this.wallLightObstacleList = new List<SpriteRenderer>[this.bigNumWalls];
		for (int i = 0; i < this.bigNumWalls; i++)
		{
			this.wallList[i] = new List<GameObject>();
			this.wallLightObstacleList[i] = new List<SpriteRenderer>();
		}
		for (int j = 0; j < this.numWallTypes; j++)
		{
			switch (j)
			{
			case 0:
				this.wallSize[j] = new Vector2(0.641f, 0.44f);
				this.wallInitial[j] = 1000;
				break;
			case 1:
				this.wallSize[j] = new Vector2(0.52f, 0.44f);
				this.wallInitial[j] = 400;
				break;
			case 2:
				this.wallSize[j] = new Vector2(0.641f, 0.72f);
				this.wallInitial[j] = 600;
				break;
			case 3:
				this.wallSize[j] = new Vector2(0.52f, 0.72f);
				this.wallInitial[j] = 1000;
				break;
			case 4:
				this.wallSize[j] = new Vector2(0.52f, 0.88f);
				this.wallInitial[j] = 100;
				break;
			case 5:
				this.wallSize[j] = new Vector2(0.4f, 0.72f);
				this.wallInitial[j] = 700;
				break;
			case 6:
				this.wallSize[j] = new Vector2(0.4f, 0.64f);
				this.wallInitial[j] = 100;
				break;
			case 7:
				this.wallSize[j] = new Vector2(0.4f, 0.88f);
				this.wallInitial[j] = 300;
				break;
			case 8:
				this.wallSize[j] = new Vector2(0.4f, 0.44f);
				this.wallInitial[j] = 100;
				break;
			case 9:
				this.wallSize[j] = new Vector2(0.4f, 0.48f);
				this.wallInitial[j] = 10;
				break;
			}
		}
		for (int k = 0; k < this.numWallOffsets; k++)
		{
			switch (k)
			{
			case 0:
				this.wallOffset[k] = new Vector2(0.06f, 0.04f);
				break;
			case 1:
				this.wallOffset[k] = new Vector2(0f, 0.04f);
				break;
			case 2:
				this.wallOffset[k] = new Vector2(0f, 0.1f);
				break;
			case 3:
				this.wallOffset[k] = new Vector2(-0.06f, 0.04f);
				break;
			case 4:
				this.wallOffset[k] = new Vector2(-0.06f, 0.1f);
				break;
			case 5:
				this.wallOffset[k] = new Vector2(0.06f, 0.1f);
				break;
			case 6:
				this.wallOffset[k] = new Vector2(0.06f, 0.24f);
				break;
			case 7:
				this.wallOffset[k] = new Vector2(0f, 0.24f);
				break;
			}
		}
	}

	private void Start()
	{
		this.agentAssetId = this.gc.spawnerMain.agentPrefab.GetComponent<NetworkIdentity>().assetId;
		NetworkClient.RegisterSpawnHandler(this.agentAssetId, new global::Mirror.SpawnDelegate(this.SpawnAgentClient), new global::Mirror.UnSpawnDelegate(this.UnSpawnAgentClient));
		this.itemAssetID = this.gc.spawnerMain.itemPrefab.GetComponent<NetworkIdentity>().assetId;
		NetworkClient.RegisterSpawnHandler(this.itemAssetID, new global::Mirror.SpawnDelegate(this.SpawnItemClient), new global::Mirror.UnSpawnDelegate(this.UnSpawnItemClient));
		this.factoryObjectAssetID = this.gc.spawnerMain.factoryObjectPrefab.GetComponent<NetworkIdentity>().assetId;
		NetworkClient.RegisterSpawnHandler(this.factoryObjectAssetID, new global::Mirror.SpawnDelegate(this.SpawnFactoryObjectClient), new global::Mirror.UnSpawnDelegate(this.UnSpawnFactoryObjectClient));
		this.fireAssetID = this.gc.spawnerMain.firePrefab.GetComponent<NetworkIdentity>().assetId;
		NetworkClient.RegisterSpawnHandler(this.fireAssetID, new global::Mirror.SpawnDelegate(this.SpawnFireClient), new global::Mirror.UnSpawnDelegate(this.UnSpawnFireClient));
		this.gasAssetID = this.gc.spawnerMain.gasPrefab.GetComponent<NetworkIdentity>().assetId;
		NetworkClient.RegisterSpawnHandler(this.gasAssetID, new global::Mirror.SpawnDelegate(this.SpawnGasClient), new global::Mirror.UnSpawnDelegate(this.UnSpawnGasClient));
		this.objectRealAssetId = new uint[this.gc.gameResources.objectPrefabList.Count];
		for (int i = 0; i < this.gc.gameResources.objectPrefabList.Count; i++)
		{
			GameObject gameObject = this.gc.gameResources.objectPrefabList[i];
			NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
			if (component != null)
			{
				this.objectRealAssetId[i] = component.assetId;
				this.objectRealAssetIDDic.Add(component.assetId.ToString(), gameObject);
				NetworkClient.RegisterSpawnHandler(this.objectRealAssetId[i], new global::Mirror.SpawnDelegate(this.SpawnObjectRealClient), new global::Mirror.UnSpawnDelegate(this.UnSpawnObjectRealClient));
			}
		}
	}

	private IEnumerator DoInstantiate()
	{
		float maxChunkTime = 0.02f;
		float num = Time.realtimeSinceStartup;
		int num2 = 0;
		Vector3 spawnPosition = new Vector3(-100f, -100f, 0f);
		int num3;
		for (int i = 0; i < this.numWallTypes; i = num3 + 1)
		{
			GameObject myPrefab = null;
			switch (i)
			{
			case 0:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab1_NL;
				}
				else
				{
					myPrefab = this.wallPrefab1;
				}
				break;
			case 1:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab2_NL;
				}
				else
				{
					myPrefab = this.wallPrefab2;
				}
				break;
			case 2:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab3_NL;
				}
				else
				{
					myPrefab = this.wallPrefab3;
				}
				break;
			case 3:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab4_NL;
				}
				else
				{
					myPrefab = this.wallPrefab4;
				}
				break;
			case 4:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab5_NL;
				}
				else
				{
					myPrefab = this.wallPrefab5;
				}
				break;
			case 5:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab6_NL;
				}
				else
				{
					myPrefab = this.wallPrefab6;
				}
				break;
			case 6:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab7_NL;
				}
				else
				{
					myPrefab = this.wallPrefab7;
				}
				break;
			case 7:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab8_NL;
				}
				else
				{
					myPrefab = this.wallPrefab8;
				}
				break;
			case 8:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab9_NL;
				}
				else
				{
					myPrefab = this.wallPrefab9;
				}
				break;
			case 9:
				if (this.gc.consoleVersion || this.NLWalls)
				{
					myPrefab = this.wallPrefab10_NL;
				}
				else
				{
					myPrefab = this.wallPrefab10;
				}
				break;
			}
			for (int j = 0; j < this.wallInitial[i]; j = num3 + 1)
			{
				this.wallList[i].Add(Object.Instantiate<GameObject>(myPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
				this.wallList[i][j].SetActive(false);
				this.wallCount[i]++;
				num2++;
				if (Time.realtimeSinceStartup - num > maxChunkTime)
				{
					yield return null;
					num = Time.realtimeSinceStartup;
					num2 = 0;
				}
				num3 = j;
			}
			myPrefab = null;
			num3 = i;
		}
		yield return null;
		this.poolLoaded = true;
		yield break;
	}

	public GameObject SpawnWall(bool isFront, wallMaterialType myWallMaterial, Vector3 myPos, TileData myTileData, int streamingSize, int streamingOffset, bool buildingStreamingChunk)
	{
		Vector2 vector = myTileData.wallSize;
		int num = 0;
		GameObject gameObject;
		int num2;
		if (vector == this.wallSize[0] || streamingSize == 0)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab1_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab1_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab1_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab1_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab1_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab1_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab1_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab1_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab1_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab1_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab1_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab1_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab1_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab1_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab1_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab1_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab1_NL;
			}
			else
			{
				gameObject = this.wallPrefab1;
			}
			num2 = 0;
		}
		else if (vector == this.wallSize[3] || streamingSize == 3)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab4_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab4_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab4_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab4_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab4_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab4_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab4_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab4_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab4_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab4_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab4_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab4_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab4_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab4_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab4_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab4_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab4_NL;
			}
			else
			{
				gameObject = this.wallPrefab4;
			}
			num2 = 3;
		}
		else if (vector == this.wallSize[5] || streamingSize == 5)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab6_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab6_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab6_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab6_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab6_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab6_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab6_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab6_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab6_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab6_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab6_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab6_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab6_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab6_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab6_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab6_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab6_NL;
			}
			else
			{
				gameObject = this.wallPrefab6;
			}
			num2 = 5;
		}
		else if (vector == this.wallSize[2] || streamingSize == 2)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab3_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab3_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab3_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab3_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab3_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab3_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab3_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab3_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab3_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab3_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab3_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab3_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab3_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab3_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab3_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab3_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab3_NL;
			}
			else
			{
				gameObject = this.wallPrefab3;
			}
			num2 = 2;
		}
		else if (vector == this.wallSize[1] || streamingSize == 1)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab2_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab2_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab2_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab2_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab2_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab2_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab2_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab2_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab2_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab2_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab2_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab2_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab2_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab2_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab2_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab2_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab2_NL;
			}
			else
			{
				gameObject = this.wallPrefab2;
			}
			num2 = 1;
		}
		else if (vector == this.wallSize[7] || streamingSize == 7)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab8_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab8_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab8_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab8_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab8_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab8_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab8_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab8_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab8_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab8_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab8_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab8_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab8_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab8_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab8_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab8_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab8_NL;
			}
			else
			{
				gameObject = this.wallPrefab8;
			}
			num2 = 7;
		}
		else if (vector == this.wallSize[4] || streamingSize == 4)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab5_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab5_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab5_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab5_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab5_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab5_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab5_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab5_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab5_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab5_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab5_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab5_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab5_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab5_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab5_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab5_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab5_NL;
			}
			else
			{
				gameObject = this.wallPrefab5;
			}
			num2 = 4;
		}
		else if (vector == this.wallSize[6] || streamingSize == 6)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab7_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab7_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab7_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab7_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab7_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab7_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab7_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab7_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab7_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab7_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab7_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab7_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab7_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab7_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab7_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab7_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab7_NL;
			}
			else
			{
				gameObject = this.wallPrefab7;
			}
			num2 = 6;
		}
		else if (vector == this.wallSize[8] || streamingSize == 8)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab9_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab9_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab9_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab9_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab9_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab9_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab9_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab9_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab9_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab9_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab9_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab9_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab9_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab9_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab9_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab9_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab9_NL;
			}
			else
			{
				gameObject = this.wallPrefab9;
			}
			num2 = 8;
		}
		else if (vector == this.wallSize[9] || streamingSize == 9)
		{
			if (myTileData.wallOffset == this.wallOffset[0] || streamingOffset == 0)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab10_NL_1;
				}
				else
				{
					gameObject = this.wallPrefab10_1;
				}
				num = 1;
			}
			else if (myTileData.wallOffset == this.wallOffset[1] || streamingOffset == 1)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab10_NL_2;
				}
				else
				{
					gameObject = this.wallPrefab10_2;
				}
				num = 2;
			}
			else if (myTileData.wallOffset == this.wallOffset[2] || streamingOffset == 2)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab10_NL_3;
				}
				else
				{
					gameObject = this.wallPrefab10_3;
				}
				num = 3;
			}
			else if (myTileData.wallOffset == this.wallOffset[3] || streamingOffset == 3)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab10_NL_4;
				}
				else
				{
					gameObject = this.wallPrefab10_4;
				}
				num = 4;
			}
			else if (myTileData.wallOffset == this.wallOffset[4] || streamingOffset == 4)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab10_NL_5;
				}
				else
				{
					gameObject = this.wallPrefab10_5;
				}
				num = 5;
			}
			else if (myTileData.wallOffset == this.wallOffset[5] || streamingOffset == 5)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab10_NL_6;
				}
				else
				{
					gameObject = this.wallPrefab10_6;
				}
				num = 6;
			}
			else if (myTileData.wallOffset == this.wallOffset[6] || streamingOffset == 6)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab10_NL_7;
				}
				else
				{
					gameObject = this.wallPrefab10_7;
				}
				num = 7;
			}
			else if (myTileData.wallOffset == this.wallOffset[7] || streamingOffset == 7)
			{
				if (this.gc.consoleVersion || this.NLWalls)
				{
					gameObject = this.wallPrefab10_NL_8;
				}
				else
				{
					gameObject = this.wallPrefab10_8;
				}
				num = 8;
			}
			else if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab10_NL;
			}
			else
			{
				gameObject = this.wallPrefab10;
			}
			num2 = 9;
		}
		else
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab1_NL;
			}
			else
			{
				gameObject = this.wallPrefab1;
			}
			num2 = 0;
		}
		num2 = num2 * 10 + num;
		this.wallPrefabs[num2] = gameObject;
		GameObject gameObject2 = null;
		if (this.spawnStreamingInitial)
		{
			this.gc.streamingWorldController.curWallType = num2;
			gameObject2 = Object.Instantiate<GameObject>(gameObject, myPos, Quaternion.identity, this.wallsPoolTr);
			this.wallList[num2].Add(gameObject2);
			if (!this.gc.consoleVersion && !this.NLWalls)
			{
				this.wallLightObstacleList[num2].Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
			}
			this.wallCount[num2]++;
			gameObject2.SetActive(false);
		}
		else
		{
			bool flag = false;
			if (this.gc.streamingWorld)
			{
				for (int i = 0; i < this.wallList[num2].Count; i++)
				{
					if (!this.wallList[num2][i].activeSelf)
					{
						TileData tileData = this.gc.tileInfo.GetTileData(this.wallList[num2][i].transform.position);
						bool flag2 = false;
						if (tileData != null && tileData.wallJustDestroyed)
						{
							flag2 = true;
						}
						if (!flag2)
						{
							gameObject2 = this.wallList[num2][i];
							flag = true;
							break;
						}
					}
				}
			}
			else
			{
				flag = true;
			}
			if (!flag || (!this.gc.streamingWorld && this.wallIterator[num2] >= this.wallCount[num2]))
			{
				gameObject2 = Object.Instantiate<GameObject>(gameObject, myPos, Quaternion.identity, this.wallsPoolTr);
				this.wallList[num2].Add(gameObject2);
				if (!this.gc.consoleVersion && !this.NLWalls)
				{
					this.wallLightObstacleList[num2].Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
				}
				this.wallCount[num2]++;
			}
			if (!this.gc.streamingWorld)
			{
				gameObject2 = this.wallList[num2][this.wallIterator[num2]];
			}
			gameObject2.transform.position = myPos;
			switch (myWallMaterial)
			{
			case wallMaterialType.Normal:
				gameObject2.layer = 8;
				if (isFront)
				{
					gameObject2.name = "WallNormalFront";
				}
				else
				{
					gameObject2.name = "WallNormal";
				}
				break;
			case wallMaterialType.Wood:
				gameObject2.layer = 8;
				if (isFront)
				{
					gameObject2.name = "WallWoodFront";
				}
				else
				{
					gameObject2.name = "WallWood";
				}
				break;
			case wallMaterialType.Border:
				gameObject2.layer = 9;
				if (isFront)
				{
					gameObject2.name = "WallBorderFront";
				}
				else
				{
					gameObject2.name = "WallBorder";
				}
				break;
			case wallMaterialType.Steel:
				gameObject2.layer = 9;
				if (isFront)
				{
					gameObject2.name = "WallSteelFront";
				}
				else
				{
					gameObject2.name = "WallSteel";
				}
				break;
			case wallMaterialType.Glass:
				gameObject2.layer = 21;
				if (isFront)
				{
					gameObject2.name = "WallGlassFront";
				}
				else
				{
					gameObject2.name = "WallGlass";
				}
				break;
			}
			gameObject2.SetActive(true);
			if (buildingStreamingChunk)
			{
				this.streamingChunkWallList.Add(gameObject2);
			}
			else if (!this.gc.streamingWorldController.settingUpPools)
			{
				gameObject2.GetComponent<GraphUpdateScene>().Apply();
			}
			this.wallIterator[num2]++;
		}
		return gameObject2;
	}

	public void ResetPool()
	{
		if (this.gc.levelEditing)
		{
			foreach (object obj in this.wallsPoolTr)
			{
				Object.Destroy(((Transform)obj).gameObject);
			}
			this.SetupWalls();
			this.gc.wallsList.Clear();
			return;
		}
		for (int i = 0; i < this.bigNumWalls; i++)
		{
			for (int j = 0; j < this.wallIterator[i]; j++)
			{
				if (!this.resettingPoolChunk)
				{
					this.wallList[i][j].GetComponent<GraphUpdateScene>().Apply();
				}
				this.wallList[i][j].SetActive(false);
				if (!this.gc.consoleVersion && !this.NLWalls)
				{
					this.wallLightObstacleList[i][j].sprite = this.LightObstacle;
					this.wallLightObstacleList[i][j].transform.localPosition = this.lightObstaclePosition;
				}
			}
			this.wallIterator[i] = 0;
		}
	}

	public void ResetPoolChunk(List<GameObject> wallsListChunk)
	{
		this.resettingPoolChunk = true;
		for (int i = 0; i < wallsListChunk.Count; i++)
		{
			TileData tileData = this.gc.tileInfo.GetTileData(wallsListChunk[i].transform.position);
			this.ResetWall(wallsListChunk[i], tileData);
			tileData.wallCollider = null;
		}
		wallsListChunk.Clear();
		this.resettingPoolChunk = false;
	}

	public int GetWallType(GameObject myWall)
	{
		int num = 0;
		int num2 = 0;
		Vector2 size = myWall.GetComponent<BoxCollider2D>().size;
		Vector2 offset = myWall.GetComponent<BoxCollider2D>().offset;
		if (size == this.wallSize[0])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 0;
		}
		else if (size == this.wallSize[3])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 3;
		}
		else if (size == this.wallSize[5])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 5;
		}
		else if (size == this.wallSize[2])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 2;
		}
		else if (size == this.wallSize[1])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 1;
		}
		else if (size == this.wallSize[7])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 7;
		}
		else if (size == this.wallSize[4])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 4;
		}
		else if (size == this.wallSize[6])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 6;
		}
		else if (size == this.wallSize[8])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 8;
		}
		else if (size == this.wallSize[9])
		{
			if (offset == this.wallOffset[0])
			{
				num2 = 1;
			}
			else if (offset == this.wallOffset[1])
			{
				num2 = 2;
			}
			else if (offset == this.wallOffset[2])
			{
				num2 = 3;
			}
			else if (offset == this.wallOffset[3])
			{
				num2 = 4;
			}
			else if (offset == this.wallOffset[4])
			{
				num2 = 5;
			}
			else if (offset == this.wallOffset[5])
			{
				num2 = 6;
			}
			else if (offset == this.wallOffset[6])
			{
				num2 = 7;
			}
			else if (offset == this.wallOffset[7])
			{
				num2 = 8;
			}
			num = 9;
		}
		return num * 10 + num2;
	}

	public void ResetWall(GameObject myWall, TileData myTileData)
	{
		int wallType = this.GetWallType(myWall);
		if (!this.gc.streamingWorld)
		{
			this.wallList[wallType].Remove(myWall);
			this.wallList[wallType].Insert(this.wallList[wallType].Count, myWall);
			if (!this.gc.consoleVersion && !this.NLWalls)
			{
				this.wallLightObstacleList[wallType].Remove(myWall.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
				this.wallLightObstacleList[wallType].Insert(this.wallLightObstacleList[wallType].Count, myWall.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
			}
		}
		if (!this.resettingPoolChunk)
		{
			myWall.GetComponent<GraphUpdateScene>().Apply();
		}
		myWall.SetActive(false);
		if (!this.gc.consoleVersion && !this.NLWalls)
		{
			SpriteRenderer component = myWall.transform.Find("LightObstacle").GetComponent<SpriteRenderer>();
			component.sprite = this.LightObstacle;
			component.transform.localPosition = this.lightObstaclePosition;
		}
		this.wallIterator[wallType]--;
	}

	public void ChangeWallSize(BoxCollider2D myCollider, Vector2 wallSize, Vector2 wallOffset)
	{
		try
		{
			GameObject gameObject = myCollider.gameObject;
			int wallType = this.GetWallType(gameObject);
			this.wallList[wallType].Remove(gameObject);
			if (!this.gc.consoleVersion && !this.NLWalls)
			{
				this.wallLightObstacleList[wallType].Remove(gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
			}
			this.wallIterator[wallType]--;
			this.wallCount[wallType]--;
			if (wallSize != Vector2.zero)
			{
				myCollider.size = wallSize;
			}
			if (wallOffset != Vector2.zero)
			{
				myCollider.offset = wallOffset;
			}
			int wallType2 = this.GetWallType(gameObject);
			this.wallList[wallType2].Insert(0, gameObject);
			if (!this.gc.consoleVersion && !this.NLWalls)
			{
				this.wallLightObstacleList[wallType2].Insert(0, gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
			}
			this.wallIterator[wallType2]++;
			this.wallCount[wallType2]++;
		}
		catch
		{
			string[] array = new string[6];
			array[0] = "ChangeWallSize Error ";
			array[1] = ((myCollider != null) ? myCollider.ToString() : null);
			array[2] = " - ";
			int num = 3;
			Vector2 vector = wallSize;
			array[num] = vector.ToString();
			array[4] = " - ";
			int num2 = 5;
			vector = wallOffset;
			array[num2] = vector.ToString();
			Debug.LogError(string.Concat(array));
		}
	}

	public string GetObjectPrefabName(string objectType, Vector2 myPos, string dir, int extraVar, WorldDataObject worldData, int elementPosition)
	{
		if ((this.gc.objectVars.objectVarDic[objectType].fourDirection || objectType == "LockdownWall") && (dir == "E" || dir == "W"))
		{
			string text = objectType + "B";
			if (this.gc.objectVars.objectVarDic.ContainsKey(text))
			{
				return text;
			}
		}
		else if (objectType == "Door" || objectType == "Window")
		{
			bool flag = false;
			if (objectType == "Door" && (!this.gc.tileInfo.IsIndoors(new Vector3(myPos.x, myPos.y + 0.64f, 0f)) || !this.gc.tileInfo.IsIndoors(new Vector3(myPos.x, myPos.y - 0.64f, 0f)) || !this.gc.tileInfo.IsIndoors(new Vector3(myPos.x + 0.64f, myPos.y, 0f)) || !this.gc.tileInfo.IsIndoors(new Vector3(myPos.x - 0.64f, myPos.y, 0f))))
			{
				flag = true;
			}
			if (objectType == "Door" && (this.gc.serverPlayer || this.gc.clientControlling) && (flag || extraVar == 1 || extraVar == 7 || extraVar == 8 || extraVar == 9 || extraVar == 10))
			{
				if (dir == "S")
				{
					return objectType + "E";
				}
				if (dir == "N")
				{
					return objectType + "F";
				}
				if (dir == "E")
				{
					return objectType + "G";
				}
				if (dir == "W")
				{
					return objectType + "H";
				}
			}
			else
			{
				if (dir == "N")
				{
					return objectType + "B";
				}
				if (dir == "E")
				{
					return objectType + "C";
				}
				if (dir == "W")
				{
					return objectType + "D";
				}
			}
		}
		if (!this.gc.streamingWorld)
		{
			return objectType;
		}
		if (!(objectType == "Bars"))
		{
			if (!(objectType == "BarbedWire"))
			{
				if (!(objectType == "Counter"))
				{
					if (!(objectType == "Shelf"))
					{
						return objectType;
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, 0f) && this.gc.objectVars.curColliderSize == new Vector2(0.56f, 0.64f))
					{
						return "Shelf";
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, 0f) && this.gc.objectVars.curColliderSize == new Vector2(0.24f, 0.64f))
					{
						return "ShelfB";
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, 0.12f) && this.gc.objectVars.curColliderSize == new Vector2(0.24f, 0.4f))
					{
						return "ShelfC";
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, -0.13f) && this.gc.objectVars.curColliderSize == new Vector2(0.24f, 0.38f))
					{
						return "ShelfD";
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, 0.04f) && this.gc.objectVars.curColliderSize == new Vector2(0.24f, 0.16f))
					{
						return "ShelfE";
					}
					return "Shelf";
				}
				else
				{
					if (worldData != null && elementPosition != -99)
					{
						return worldData.stringList[elementPosition];
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, 0.02f) && this.gc.objectVars.curColliderSize == new Vector2(0.64f, 0.12f))
					{
						return "Counter";
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, 0f) && this.gc.objectVars.curColliderSize == new Vector2(0.36f, 0.12f))
					{
						return "CounterB";
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, 0f) && this.gc.objectVars.curColliderSize == new Vector2(0.36f, 0.64f))
					{
						return "CounterC";
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, -0.1f) && this.gc.objectVars.curColliderSize == new Vector2(0.36f, 0.36f))
					{
						return "CounterD";
					}
					if (this.gc.objectVars.curColliderOffset == new Vector2(0f, 0.12f) && this.gc.objectVars.curColliderSize == new Vector2(0.36f, 0.32f))
					{
						return "CounterE";
					}
					return "Counter";
				}
			}
			else
			{
				if (this.gc.objectVars.curColliderSize == new Vector2(0.24f, 0.64f))
				{
					return "BarbedWireB";
				}
				return "BarbedWire";
			}
		}
		else
		{
			if (this.gc.objectVars.curColliderSize == new Vector2(0.24f, 0.64f))
			{
				return "BarsB";
			}
			return "Bars";
		}
	}

	public GameObject SpawnObjectReal(string objectRealName, GameObject objectRealPrefab, Vector3 spawnPosition)
	{
		GameObject gameObject = null;
		ObjectRealPool objectRealPool = null;
		if (this.gc.multiplayerMode && (this.gc.levelType == "HomeBase" || this.gc.justCameFromHomeBase))
		{
			try
			{
				objectRealPool = this.objectRealLocalPoolDic[objectRealName];
				goto IL_0081;
			}
			catch
			{
				objectRealPool = new ObjectRealPool();
				this.objectRealLocalPoolDic.Add(objectRealName, objectRealPool);
				goto IL_0081;
			}
		}
		try
		{
			objectRealPool = this.objectRealPoolDic[objectRealName];
		}
		catch
		{
			objectRealPool = new ObjectRealPool();
			this.objectRealPoolDic.Add(objectRealName, objectRealPool);
		}
		IL_0081:
		bool flag = false;
		ObjectReal objectReal = null;
		if (objectRealPool.objectIterator >= objectRealPool.objectCount)
		{
			gameObject = Object.Instantiate<GameObject>(objectRealPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
			if (this.clientLateEnableObjectLogs && !this.gc.serverPlayer)
			{
				string[] array = new string[6];
				array[0] = "Instantiate A: ";
				int num = 1;
				GameObject gameObject2 = gameObject;
				array[num] = ((gameObject2 != null) ? gameObject2.ToString() : null);
				array[2] = " - ";
				array[3] = gameObject.GetComponent<ObjectMultObject>().objectName;
				array[4] = " - ";
				array[5] = gameObject.GetComponent<ObjectMultObject>().startingObjectSprite;
				Debug.LogError(string.Concat(array));
			}
			objectReal = gameObject.GetComponent<ObjectReal>();
			objectReal.dirtyObject = true;
			objectRealPool.objectRealList.Add(objectReal);
			objectRealPool.objectCount++;
			flag = true;
			if (!this.gc.serverPlayer && !this.IsSimpleObject(gameObject) && !this.gc.clientControlling)
			{
				base.StartCoroutine(this.EnableWhenSyncVarsAvailable(objectReal, false));
			}
			if (this.gc.loadComplete)
			{
				bool streamingWorld = this.gc.streamingWorld;
			}
		}
		if (!flag)
		{
			if (!this.gc.serverPlayer && !this.gc.clientControlling)
			{
				objectReal = objectRealPool.objectRealList[objectRealPool.objectIterator];
				if (objectReal == null)
				{
					gameObject = Object.Instantiate<GameObject>(objectRealPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
					if (this.clientLateEnableObjectLogs && !this.gc.serverPlayer)
					{
						string[] array2 = new string[6];
						array2[0] = "Instantiate B: ";
						int num2 = 1;
						GameObject gameObject3 = gameObject;
						array2[num2] = ((gameObject3 != null) ? gameObject3.ToString() : null);
						array2[2] = " - ";
						array2[3] = gameObject.GetComponent<ObjectMultObject>().objectName;
						array2[4] = " - ";
						array2[5] = gameObject.GetComponent<ObjectMultObject>().startingObjectSprite;
						Debug.LogError(string.Concat(array2));
					}
					objectReal = gameObject.GetComponent<ObjectReal>();
					objectReal.dirtyObject = true;
					objectRealPool.objectRealList[objectRealPool.objectIterator] = objectReal;
					if (!this.gc.serverPlayer && !this.IsSimpleObject(gameObject))
					{
						base.StartCoroutine(this.EnableWhenSyncVarsAvailable(objectReal, false));
					}
					string text = "Pool Object Null, created new object: ";
					ObjectReal objectReal2 = objectReal;
					Debug.LogError(text + ((objectReal2 != null) ? objectReal2.ToString() : null));
				}
				else
				{
					gameObject = objectReal.gameObject;
					if (this.clientLateEnableObjectLogs && !this.gc.serverPlayer)
					{
						string[] array3 = new string[6];
						array3[0] = "Instantiate C: ";
						int num3 = 1;
						GameObject gameObject4 = gameObject;
						array3[num3] = ((gameObject4 != null) ? gameObject4.ToString() : null);
						array3[2] = " - ";
						array3[3] = gameObject.GetComponent<ObjectMultObject>().objectName;
						array3[4] = " - ";
						array3[5] = gameObject.GetComponent<ObjectMultObject>().startingObjectSprite;
						Debug.LogError(string.Concat(array3));
					}
					objectReal = objectRealPool.objectRealList[objectRealPool.objectIterator];
					objectReal.dirtyObject = true;
					if (!this.gc.serverPlayer && !this.IsSimpleObject(gameObject) && (!this.gc.loadLevel.startedSetupMore || objectReal.objectMultObject.objectName == "" || objectReal.objectMultObject.objectName == null))
					{
						base.StartCoroutine(this.EnableWhenSyncVarsAvailable(objectReal, true));
					}
					else
					{
						gameObject.SetActive(true);
						objectReal.RecycleAwake();
						objectReal.RecycleStart();
					}
					if (!this.gc.serverPlayer && !this.gc.clientControlling && objectReal.simpleObject)
					{
						gameObject.transform.position = spawnPosition;
					}
				}
			}
			else
			{
				objectReal = objectRealPool.objectRealList[objectRealPool.objectIterator];
				if (objectReal == null)
				{
					gameObject = Object.Instantiate<GameObject>(objectRealPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
					if (this.clientLateEnableObjectLogs && !this.gc.serverPlayer)
					{
						string text2 = "Instantiate D: ";
						GameObject gameObject5 = gameObject;
						Debug.LogError(text2 + ((gameObject5 != null) ? gameObject5.ToString() : null));
					}
					objectReal = gameObject.GetComponent<ObjectReal>();
					objectReal.dirtyObject = true;
					objectRealPool.objectRealList[objectRealPool.objectIterator] = objectReal;
					string text3 = "Pool Object Null, created new object: ";
					ObjectReal objectReal3 = objectReal;
					Debug.LogError(text3 + ((objectReal3 != null) ? objectReal3.ToString() : null));
				}
				else
				{
					gameObject = objectReal.gameObject;
					if (this.clientLateEnableObjectLogs && !this.gc.serverPlayer)
					{
						string text4 = "Instantiate E: ";
						GameObject gameObject6 = gameObject;
						Debug.LogError(text4 + ((gameObject6 != null) ? gameObject6.ToString() : null));
					}
					gameObject.transform.position = spawnPosition;
					gameObject.SetActive(true);
					objectReal = objectRealPool.objectRealList[objectRealPool.objectIterator];
					objectReal.dirtyObject = true;
					objectReal.RecycleAwake();
					objectReal.RecycleStart();
				}
			}
		}
		objectRealPool.objectIterator++;
		objectReal.savedName = objectRealName;
		if (objectReal.dontRecycleOrDestroy || objectReal.mustDestroyNotRecycle)
		{
			objectRealPool.objectRealList.Remove(objectReal);
			objectRealPool.objectCount--;
			objectRealPool.objectIterator--;
		}
		return gameObject;
	}

	private IEnumerator EnableWhenSyncVarsAvailable(ObjectReal myObjectReal, bool recycling)
	{
		myObjectReal.gameObject.SetActive(false);
		myObjectReal.enableWhenSyncVarsAvailable = true;
		if (this.clientLateEnableObjectLogs)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"TesttO: ",
				(myObjectReal != null) ? myObjectReal.ToString() : null,
				" - ",
				myObjectReal.UID.ToString(),
				" - ",
				myObjectReal.objectNetID.ToString(),
				" - ",
				myObjectReal.objectName,
				" - ",
				myObjectReal.startingObjectSprite,
				" - ",
				myObjectReal.gameObject.activeSelf.ToString()
			}));
		}
		if ((myObjectReal.didAwake && !myObjectReal.didStartOnce) || recycling)
		{
			myObjectReal.RecycleAwake();
		}
		while (myObjectReal.objectMultObject.objectName == "" || myObjectReal.objectMultObject.objectName == null)
		{
			yield return null;
		}
		if (this.clientLateEnableObjectLogs)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"TesttO2: ",
				(myObjectReal != null) ? myObjectReal.ToString() : null,
				" - ",
				myObjectReal.UID.ToString(),
				" - ",
				myObjectReal.objectNetID.ToString(),
				" - ",
				myObjectReal.objectName,
				" - ",
				myObjectReal.startingObjectSprite,
				" - ",
				myObjectReal.gameObject.activeSelf.ToString(),
				" - ",
				myObjectReal.didAwake.ToString(),
				" - ",
				myObjectReal.didStart.ToString(),
				" - ",
				myObjectReal.didStartOnce.ToString()
			}));
		}
		myObjectReal.enableWhenSyncVarsAvailable = false;
		myObjectReal.gameObject.SetActive(true);
		if (this.clientLateEnableObjectLogs)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"TesttO2a: ",
				(myObjectReal != null) ? myObjectReal.ToString() : null,
				" - ",
				myObjectReal.UID.ToString(),
				" - ",
				myObjectReal.objectNetID.ToString(),
				" - ",
				myObjectReal.objectName,
				" - ",
				myObjectReal.startingObjectSprite,
				" - ",
				myObjectReal.gameObject.activeSelf.ToString(),
				" - ",
				myObjectReal.didAwake.ToString(),
				" - ",
				myObjectReal.didStart.ToString(),
				" - ",
				myObjectReal.didStartOnce.ToString()
			}));
		}
		if ((!myObjectReal.didAwake || myObjectReal.didStartOnce) && recycling)
		{
			myObjectReal.RecycleStart();
		}
		yield break;
	}

	public bool IsSimpleObject(GameObject myGo)
	{
		string text = myGo.name.Replace("(Clone)", "");
		return text.Contains("BarbedWire") || (text.Contains("Bars") && !text.Contains("BarStool")) || text.Contains("Boulder") || text.Contains("Bush") || text.Contains("CornStalk") || text.Contains("LightObject") || text.Contains("LockdownWall") || text.Contains("Manhole") || text.Contains("BarbedWire");
	}

	private IEnumerator WaitToRecycleObject(GameObject myObject, ObjectReal myObjectReal)
	{
		yield return new WaitForEndOfFrame();
		myObject.SetActive(true);
		myObjectReal.RecycleAwake();
		myObjectReal.RecycleStart();
		yield break;
	}

	public void ResetPoolObjectReal()
	{
		Dictionary<string, ObjectRealPool> dictionary = this.objectRealPoolDic;
		if (this.gc.multiplayerMode && (this.gc.levelType == "HomeBase" || this.gc.justCameFromHomeBase))
		{
			dictionary = this.objectRealLocalPoolDic;
		}
		foreach (KeyValuePair<string, ObjectRealPool> keyValuePair in dictionary)
		{
			ObjectRealPool value = keyValuePair.Value;
			int objectIterator = value.objectIterator;
			for (int i = 0; i < objectIterator; i++)
			{
				try
				{
					this.ResetObjectReal(value.objectRealList[i], value);
				}
				catch
				{
					string text = "Error in ResetObjectReal: ";
					ObjectReal objectReal = value.objectRealList[i];
					Debug.LogError(text + ((objectReal != null) ? objectReal.ToString() : null) + " - " + keyValuePair.Key);
				}
			}
			value.objectIterator = 0;
		}
	}

	public void ResetPoolObjectRealChunk(int chunkID)
	{
		this.resettingPoolObjectRealChunk = true;
		Dictionary<string, ObjectRealPool> dictionary = this.objectRealPoolDic;
		if (this.gc.multiplayerMode && (this.gc.levelType == "HomeBase" || this.gc.justCameFromHomeBase))
		{
			dictionary = this.objectRealLocalPoolDic;
		}
		foreach (KeyValuePair<string, ObjectRealPool> keyValuePair in dictionary)
		{
			ObjectRealPool value = keyValuePair.Value;
			int objectIterator = value.objectIterator;
			List<ObjectReal> list = new List<ObjectReal>();
			for (int i = 0; i < value.objectRealList.Count; i++)
			{
				try
				{
					ObjectReal objectReal = value.objectRealList[i];
					if (objectReal.startingChunk == chunkID)
					{
						objectReal.CheckSaveWorldData();
						if (!objectReal.StreamingDontDisappear(false))
						{
							this.ResetObjectReal(objectReal, value);
							list.Add(objectReal);
						}
					}
				}
				catch
				{
					string text = "Error in ResetObjectRealChunk: ";
					ObjectReal objectReal2 = value.objectRealList[i];
					Debug.LogError(text + ((objectReal2 != null) ? objectReal2.ToString() : null) + " - " + keyValuePair.Key);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				this.ResetObjectRealStreamingExtras(list[j], value);
			}
		}
		this.resettingPoolObjectRealChunk = false;
	}

	public void ResetObjectRealStreamingExtras(ObjectReal myObjectReal, ObjectRealPool myPool)
	{
		myPool.objectRealList.Remove(myObjectReal);
		myPool.objectRealList.Insert(myPool.objectRealList.Count, myObjectReal);
		this.ResetObjectRealRemoveFromLists(myObjectReal);
	}

	public void ResetObjectRealRemoveFromLists(ObjectReal myObjectReal)
	{
		this.gc.playfieldObjectDic.Remove(myObjectReal.UID);
		this.gc.objectRealList.Remove(myObjectReal);
		this.gc.objectRealListActive.Remove(myObjectReal);
		this.gc.objectRealListAnimator.Remove(myObjectReal);
		this.gc.objectRealListAnimatedSprite.Remove(myObjectReal);
		this.gc.objectRealListUpdate.Remove(myObjectReal);
		this.gc.objectRealListLateUpdate.Remove(myObjectReal);
		this.gc.quests.RemoveObjectFromQuestLists(myObjectReal);
	}

	public void ResetPoolObjectRealClient()
	{
		foreach (KeyValuePair<string, ObjectRealPool> keyValuePair in this.objectRealPoolDic)
		{
			ObjectRealPool value = keyValuePair.Value;
			int objectIterator = value.objectIterator;
			bool flag = false;
			for (int i = 0; i < objectIterator; i++)
			{
				ObjectReal objectReal = value.objectRealList[i];
				flag = true;
				try
				{
					this.ResetObjectReal(objectReal, value);
				}
				catch
				{
					string text = "Error in ResetObjectRealClient: ";
					ObjectReal objectReal2 = objectReal;
					Debug.LogError(text + ((objectReal2 != null) ? objectReal2.ToString() : null));
				}
			}
			if (flag)
			{
				value.objectIterator = 0;
			}
		}
	}

	public void ResetObjectReal(ObjectReal myObjectReal, ObjectRealPool myPool)
	{
		if (!myObjectReal.dirtyObject)
		{
			return;
		}
		myObjectReal.dirtyObject = false;
		try
		{
			try
			{
				if (myObjectReal.graphUpdateScene.enabled && !this.resettingPoolObjectRealChunk)
				{
					myObjectReal.graphUpdateScene.Apply();
				}
			}
			catch
			{
			}
			myObjectReal.go.SetActive(false);
		}
		catch
		{
		}
		if (this.gc.streamingWorld)
		{
			if (myObjectReal.stateIndicator != null)
			{
				myObjectReal.stateIndicator.StateIndicatorOff();
			}
			if (myObjectReal.animator != null)
			{
				myObjectReal.animator.enabled = false;
			}
			if (myObjectReal.attachedParticleEffect != null)
			{
				try
				{
					myObjectReal.attachedParticleEffect.gameObject.Recycle();
				}
				catch
				{
				}
			}
			if (myObjectReal.questObjectMarker != null)
			{
				try
				{
					myObjectReal.questObjectMarker.StartCoroutine(myObjectReal.questObjectMarker.DestroyLate());
				}
				catch
				{
				}
			}
			if (myObjectReal.nonQuestObjectMarker != null)
			{
				if (this.gc.streamingWorld)
				{
					myObjectReal.nonQuestObjectMarker.DestroyStreaming(false);
				}
				else
				{
					Object.Destroy(myObjectReal.nonQuestObjectMarker);
				}
			}
			if (myObjectReal.talkText != null)
			{
				myObjectReal.talkText.DestroyMe();
			}
			try
			{
				myObjectReal.RemoveObjectAgent();
			}
			catch
			{
				string text = "Error Removing ObjectAgent: ";
				string text2 = ((myObjectReal != null) ? myObjectReal.ToString() : null);
				string text3 = " - ";
				Agent objectAgent = myObjectReal.objectAgent;
				Debug.LogError(text + text2 + text3 + ((objectAgent != null) ? objectAgent.ToString() : null));
			}
			if (myObjectReal.fire != null && !myObjectReal.fire.destroying)
			{
				myObjectReal.fire.timeLeft = 0f;
				myObjectReal.fire.DestroyMe();
			}
			if (myObjectReal.questObjectMarker != null)
			{
				Object.Destroy(myObjectReal.questObjectMarker);
			}
			if (myObjectReal.nonQuestObjectMarker != null)
			{
				Object.Destroy(myObjectReal.nonQuestObjectMarker);
			}
		}
		bool simpleObject = myObjectReal.simpleObject;
		if (myObjectReal.objectInvDatabase != null)
		{
			myObjectReal.objectInvDatabase.RevertAllVars();
		}
		if (myObjectReal.objectSprite != null)
		{
			myObjectReal.objectSprite.RevertAllVars();
		}
		myObjectReal.RevertAllVars();
		if (myObjectReal.objectMultObject != null)
		{
			myObjectReal.objectMultObject.playersObserving.Clear();
			myObjectReal.objectMultObject.clearObservers = true;
			if (this.gc.levelType != "HomeBase" && !this.gc.justCameFromHomeBase && myObjectReal.objectMultObject.networkIdentity.netId != 0U)
			{
				NetworkServer.RebuildObservers(myObjectReal.objectMultObject.networkIdentity, false);
			}
			myObjectReal.objectMultObject.clearObservers = false;
		}
		if (myObjectReal.pathingHelper != null && !this.resettingPoolObjectRealChunk && myObjectReal.pathingHelper.gameObject.activeSelf)
		{
			myObjectReal.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
			myObjectReal.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		}
		if (!this.gc.levelTransitioning)
		{
			myObjectReal.tr.position = new Vector3(-100f, -100f, myObjectReal.tr.position.z);
		}
		myObjectReal.StopAllCoroutines();
		if (!this.gc.levelTransitioning)
		{
			for (int i = 0; i < this.gc.loadLevel.levelChunks.Count; i++)
			{
				for (int j = 0; j < this.gc.loadLevel.levelChunks[i].importantObjects.Count; j++)
				{
					if (myObjectReal == this.gc.loadLevel.levelChunks[i].importantObjects[j])
					{
						this.gc.loadLevel.levelChunks[i].importantObjects.Remove(myObjectReal);
						break;
					}
				}
			}
		}
		if (this.gc.streamingWorld)
		{
			if (myObjectReal.objectShadow != null)
			{
				this.gc.streamingWorldController.shadowIterator--;
				this.gc.streamingWorldController.shadowList.Remove(myObjectReal.objectShadow);
				this.gc.streamingWorldController.shadowList.Insert(this.gc.streamingWorldController.shadowList.Count, myObjectReal.objectShadow);
				myObjectReal.objectShadow.gameObject.SetActive(false);
				myObjectReal.objectShadow = null;
			}
			if (myObjectReal.objectShadowCustom != null)
			{
				this.gc.streamingWorldController.shadowIterator--;
				this.gc.streamingWorldController.shadowList.Remove(myObjectReal.objectShadowCustom);
				this.gc.streamingWorldController.shadowList.Insert(this.gc.streamingWorldController.shadowList.Count, myObjectReal.objectShadowCustom);
				myObjectReal.objectShadowCustom.gameObject.SetActive(false);
				myObjectReal.objectShadowCustom = null;
			}
			if (myObjectReal.objectShadowMaterial != null)
			{
				this.gc.streamingWorldController.shadowMaterialIterator--;
				this.gc.streamingWorldController.shadowMaterialList.Remove(myObjectReal.objectShadowMaterial);
				this.gc.streamingWorldController.shadowMaterialList.Insert(this.gc.streamingWorldController.shadowMaterialList.Count, myObjectReal.objectShadowMaterial);
				myObjectReal.objectShadowMaterial = null;
			}
			if (myObjectReal.objectShadowCustomMaterial != null)
			{
				this.gc.streamingWorldController.shadowMaterialIterator--;
				this.gc.streamingWorldController.shadowMaterialList.Remove(myObjectReal.objectShadowCustomMaterial);
				this.gc.streamingWorldController.shadowMaterialList.Insert(this.gc.streamingWorldController.shadowMaterialList.Count, myObjectReal.objectShadowCustomMaterial);
				myObjectReal.objectShadowCustomMaterial = null;
			}
			if (myObjectReal.pathingHelper != null)
			{
				myObjectReal.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
				myObjectReal.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			}
			else if (this.tr.Find("PathingHelper") != null)
			{
				myObjectReal.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
				myObjectReal.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
				myObjectReal.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			}
			if (myObjectReal.ambientAudio != "" && myObjectReal.ambientAudio != null)
			{
				this.gc.audioHandler.StopSoundsOnDeath(myObjectReal);
			}
			if (myObjectReal.dangerHelper != null && myObjectReal.dangerHelper.danger != null)
			{
				myObjectReal.dangerHelper.danger.DestroyLate();
			}
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer && !simpleObject)
		{
			NetworkServer.UnSpawn(myObjectReal.go);
		}
		if (myPool.objectIterator > 0)
		{
			myPool.objectIterator--;
		}
	}

	public void RemoveObjectReal(ObjectReal myObjectReal)
	{
		ObjectRealPool objectRealPool = null;
		if (myObjectReal.objectName != "")
		{
			objectRealPool = this.objectRealPoolDic[myObjectReal.objectName];
		}
		else if (myObjectReal.savedName != "")
		{
			objectRealPool = this.objectRealPoolDic[myObjectReal.savedName];
		}
		this.ResetObjectReal(myObjectReal, objectRealPool);
		if (this.gc.streamingWorld)
		{
			this.ResetObjectRealStreamingExtras(myObjectReal, objectRealPool);
			return;
		}
		objectRealPool.objectRealList.Remove(myObjectReal);
		objectRealPool.objectRealList.Insert(objectRealPool.objectRealList.Count, myObjectReal);
	}

	public void TransferObjectRealPool(ObjectReal myObjectReal, string originalObjectType, string newObjectType)
	{
		if (originalObjectType != newObjectType)
		{
			ObjectRealPool objectRealPool = this.gc.poolsScene.objectRealPoolDic[originalObjectType];
			ObjectRealPool objectRealPool2 = this.gc.poolsScene.objectRealPoolDic[newObjectType];
			objectRealPool.objectCount--;
			objectRealPool.objectIterator--;
			objectRealPool.objectRealList.Remove(myObjectReal);
			objectRealPool2.objectCount++;
			objectRealPool2.objectIterator++;
			objectRealPool2.objectRealList.Insert(0, myObjectReal);
		}
	}

	public GameObject SpawnAgent(string agentName, Vector3 spawnPosition)
	{
		if (agentName == "ObjectAgent")
		{
			GameObject gameObject = null;
			bool flag = false;
			if (this.objectAgentIterator >= this.objectAgentCount)
			{
				gameObject = Object.Instantiate<GameObject>(this.gc.spawnerMain.objectAgentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
				this.objectAgentListGo.Add(gameObject);
				Agent component = gameObject.GetComponent<Agent>();
				component.dirtyObject = true;
				this.objectAgentList.Add(component);
				this.objectAgentCount++;
				flag = true;
				if (this.gc.loadComplete && this.gc.streamingWorld)
				{
					string text = "Instantiate ObjectAgent 1: ";
					Agent agent = component;
					Debug.LogError(text + ((agent != null) ? agent.ToString() : null) + " - " + agentName);
				}
			}
			if (!flag)
			{
				gameObject = this.objectAgentListGo[this.objectAgentIterator];
				if (gameObject == null)
				{
					gameObject = Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
					this.agentLocalListGo.Add(gameObject);
					Agent component2 = gameObject.GetComponent<Agent>();
					component2.dirtyObject = true;
					this.agentLocalList.Add(component2);
					this.agentLocalCount++;
					if (this.gc.loadComplete && this.gc.streamingWorld)
					{
						string text2 = "Instantiate ObjectAgent 2: ";
						Agent agent2 = component2;
						Debug.LogError(text2 + ((agent2 != null) ? agent2.ToString() : null) + " - " + agentName);
					}
				}
				else
				{
					gameObject.transform.position = spawnPosition;
					gameObject.SetActive(true);
					Agent agent3 = this.objectAgentList[this.objectAgentIterator];
					agent3.dirtyObject = true;
					agent3.agentName = agentName;
					agent3.recyclingAgent = true;
					agent3.RecycleAwake();
				}
			}
			this.objectAgentIterator++;
			return gameObject;
		}
		if (this.gc.multiplayerMode && (this.gc.levelType == "HomeBase" || this.gc.justCameFromHomeBase))
		{
			GameObject gameObject2 = null;
			bool flag2 = false;
			if (this.agentLocalIterator >= this.agentLocalCount)
			{
				gameObject2 = Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
				this.agentLocalListGo.Add(gameObject2);
				Agent component3 = gameObject2.GetComponent<Agent>();
				component3.dirtyObject = true;
				this.agentLocalList.Add(component3);
				this.agentLocalCount++;
				flag2 = true;
			}
			if (!flag2)
			{
				gameObject2 = this.agentLocalListGo[this.agentLocalIterator];
				if (gameObject2 == null)
				{
					gameObject2 = Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
					this.agentLocalListGo[this.agentLocalIterator] = gameObject2;
					Agent component4 = gameObject2.GetComponent<Agent>();
					component4.dirtyObject = true;
					this.agentLocalList[this.agentLocalIterator] = component4;
					string text3 = "Pool Agent Null, created new agent: ";
					Agent agent4 = component4;
					Debug.LogError(text3 + ((agent4 != null) ? agent4.ToString() : null));
				}
				else
				{
					gameObject2.transform.position = spawnPosition;
					gameObject2.transform.eulerAngles = new Vector3(0f, 0f, 270f);
					gameObject2.SetActive(true);
					Agent agent5 = this.agentLocalList[this.agentLocalIterator];
					agent5.dirtyObject = true;
					agent5.agentName = agentName;
					agent5.recyclingAgent = true;
					agent5.RecycleAwake();
				}
			}
			this.agentLocalIterator++;
			return gameObject2;
		}
		GameObject gameObject3 = null;
		bool flag3 = false;
		if (this.agentIterator >= this.agentCount)
		{
			gameObject3 = Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
			this.agentListGo.Add(gameObject3);
			Agent component5 = gameObject3.GetComponent<Agent>();
			component5.dirtyObject = true;
			this.agentList.Add(component5);
			this.agentCount++;
			flag3 = true;
			if (this.gc.multiplayerMode)
			{
				base.StartCoroutine(this.GetObjectNetID(component5));
			}
			if (this.gc.loadComplete && this.gc.streamingWorld)
			{
				string text4 = "Instantiate Agent: ";
				Agent agent6 = component5;
				Debug.LogError(text4 + ((agent6 != null) ? agent6.ToString() : null) + " - " + agentName);
			}
		}
		if (!flag3)
		{
			if (!this.gc.serverPlayer && !this.gc.clientControlling)
			{
				gameObject3 = this.agentListGo[this.agentIterator];
				Agent agent7 = this.agentList[this.agentIterator];
				agent7.dirtyObject = true;
				agent7.recyclingAgent = true;
				base.StartCoroutine(this.WaitToRecycleAgent(gameObject3, agent7));
			}
			else
			{
				gameObject3 = this.agentListGo[this.agentIterator];
				if (gameObject3 == null)
				{
					gameObject3 = Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
					this.agentLocalListGo[this.agentLocalIterator] = gameObject3;
					Agent component6 = gameObject3.GetComponent<Agent>();
					component6.dirtyObject = true;
					this.agentLocalList[this.agentLocalIterator] = component6;
					if (this.gc.multiplayerMode)
					{
						base.StartCoroutine(this.GetObjectNetID(component6));
					}
					string text5 = "Pool Agent Null, created new agent: ";
					Agent agent8 = component6;
					Debug.LogError(text5 + ((agent8 != null) ? agent8.ToString() : null));
				}
				else
				{
					gameObject3.transform.position = spawnPosition;
					gameObject3.transform.eulerAngles = new Vector3(0f, 0f, 270f);
					gameObject3.SetActive(true);
					Agent agent9 = this.agentList[this.agentIterator];
					agent9.dirtyObject = true;
					agent9.agentName = agentName;
					agent9.recyclingAgent = true;
					agent9.RecycleAwake();
				}
			}
		}
		this.agentIterator++;
		return gameObject3;
	}

	public IEnumerator GetObjectNetID(PlayfieldObject myObject)
	{
		yield return null;
		myObject.objectNetID = myObject.networkIdentity.netId;
		yield break;
	}

	private IEnumerator Testt(GameObject myObject)
	{
		yield return null;
		yield break;
	}

	private IEnumerator Testt2(Agent myAgent, GameObject myObject)
	{
		while (myAgent.GetComponent<NetworkIdentity>().netId.ToString() == "0")
		{
			yield return null;
		}
		Debug.LogError(string.Concat(new string[]
		{
			"GOT: ",
			myAgent.GetComponent<NetworkIdentity>().netId.ToString(),
			" - ",
			(myObject != null) ? myObject.ToString() : null,
			" - ",
			myAgent.agentName,
			" - ",
			myAgent.objectNetID.ToString()
		}));
		yield return null;
		yield break;
	}

	private IEnumerator WaitToRecycleAgent(GameObject myObject, Agent myAgent)
	{
		yield return new WaitForEndOfFrame();
		myObject.SetActive(true);
		myAgent.RecycleAwake();
		myAgent.recyclingAgent = false;
		myAgent.RecycleStart();
		yield break;
	}

	private IEnumerator CheckForPlayerAgent(GameObject myObject)
	{
		yield return new WaitForEndOfFrame();
		Agent component = myObject.GetComponent<Agent>();
		if (component.playerColor != 0)
		{
			this.agentList.Remove(component);
			this.agentListGo.Remove(myObject);
			if (this.agentIterator > 0)
			{
				this.agentIterator--;
			}
			if (this.agentCount > 0)
			{
				this.agentCount--;
			}
		}
		yield break;
	}

	private IEnumerator DoInstantiateAgents()
	{
		List<Agent> list = new List<Agent>();
		for (int i = 0; i < 50; i++)
		{
			Agent component = this.SpawnAgent("ObjectAgent", new Vector3(5f, 5f, 0f)).GetComponent<Agent>();
			component.initializingForPool = true;
			list.Add(component);
		}
		for (int j = 0; j < list.Count; j++)
		{
			this.ResetAgent(list[j]);
			this.gc.agentList.Remove(list[j]);
			this.gc.agentListWithBackups.Remove(list[j]);
			this.gc.agentDic.Remove(list[j].agentID);
			this.gc.agentDicWithBackups.Remove(list[j].agentID);
			this.gc.lastSawAgentList.Remove(list[j]);
			this.gc.deadAgentList.Remove(list[j]);
			this.gc.activeBrainAgentList.Remove(list[j]);
			this.gc.activeBrainAgentListIDs.Remove(list[j].agentID);
			this.gc.agentFixedUpdateList.Remove(list[j]);
			try
			{
				this.gc.loadLevel.AIOffsetGroups[list[j].myAIOffsetGroup].Remove(list[j]);
			}
			catch
			{
			}
		}
		yield return null;
		yield break;
	}

	public void RemoveObjectLateGeneral(PlayfieldObject myObject)
	{
		Debug.LogError("REMOOOOOOOOOOOOVE");
		if (myObject.isAgent)
		{
			this.ResetAgentRemoveFromLists(myObject.GetComponent<Agent>());
			if (this.gc.serverPlayer)
			{
				this.RemoveAgent(myObject.GetComponent<Agent>(), false);
				return;
			}
			myObject.gameObject.SetActive(false);
			return;
		}
		else
		{
			if (!myObject.isObjectReal)
			{
				if (myObject.isItem)
				{
					Item component = myObject.GetComponent<Item>();
					this.gc.playfieldObjectDic.Remove(component.UID);
					this.gc.itemDic.Remove(component.itemID);
					this.gc.itemList.Remove(component);
					this.gc.moneyList.Remove(component);
					this.gc.weaponList.Remove(component);
					if (this.gc.serverPlayer)
					{
						this.RemovePlayfieldObject(myObject.gameObject, false);
						return;
					}
					myObject.gameObject.SetActive(false);
				}
				return;
			}
			this.ResetObjectRealRemoveFromLists(myObject.GetComponent<ObjectReal>());
			if (this.gc.serverPlayer)
			{
				this.RemovePlayfieldObject(myObject.gameObject, false);
				return;
			}
			myObject.gameObject.SetActive(false);
			return;
		}
	}

	public void RemoveAgent(Agent myAgent, bool callClientToRemove)
	{
		if (!myAgent.dirtyObject)
		{
			return;
		}
		if (myAgent.objectAgent)
		{
			this.ResetAgent(myAgent);
			this.objectAgentList.Remove(myAgent);
			this.objectAgentList.Insert(this.objectAgentList.Count, myAgent);
			this.objectAgentListGo.Remove(myAgent.go);
			this.objectAgentListGo.Insert(this.objectAgentListGo.Count, myAgent.go);
			return;
		}
		if (this.gc.multiplayerMode && (this.gc.levelType == "HomeBase" || this.gc.justCameFromHomeBase))
		{
			this.ResetAgent(myAgent);
			this.agentLocalList.Remove(myAgent);
			this.agentLocalList.Insert(this.agentLocalList.Count, myAgent);
			this.agentLocalListGo.Remove(myAgent.go);
			this.agentLocalListGo.Insert(this.agentLocalListGo.Count, myAgent.go);
			return;
		}
		if (this.gc.serverPlayer && this.gc.multiplayerMode && this.gc.loadComplete)
		{
			if (!myAgent.waitingToRemove)
			{
				myAgent.waitingToRemove = true;
				if (callClientToRemove)
				{
					myAgent.statusEffects.Disappear(false, true);
					myAgent.objectMult.RpcDisappearWarZoneSpecial();
				}
				else
				{
					myAgent.go.SetActive(false);
				}
				base.StartCoroutine(this.WaitToRemoveAgent(myAgent));
				return;
			}
		}
		else if (!this.gc.multiplayerMode && !this.gc.levelTransitioning && this.gc.loadComplete)
		{
			if (!myAgent.waitingToRemove)
			{
				myAgent.waitingToRemove = true;
				myAgent.statusEffects.Disappear(false, true);
				base.StartCoroutine(this.WaitToRemoveAgentLocal(myAgent));
				return;
			}
		}
		else
		{
			this.RemoveAgent2(myAgent);
		}
	}

	private IEnumerator WaitToRemoveAgent(Agent myAgent)
	{
		Debug.Log("WaitToRemoveAgent: " + ((myAgent != null) ? myAgent.ToString() : null) + " - " + myAgent.isPlayer.ToString());
		int num;
		for (int i = 0; i < 10; i = num + 1)
		{
			yield return new WaitForSeconds(1f);
			if (!this.gc.loadComplete || this.gc.levelTransitioning)
			{
				break;
			}
			num = i;
		}
		if (this.gc.loadComplete && !this.gc.levelTransitioning && myAgent.waitingToRemove)
		{
			this.RemoveAgent2(myAgent);
		}
		yield break;
	}

	private IEnumerator WaitToRemoveAgentLocal(Agent myAgent)
	{
		int num;
		for (int i = 0; i < 5; i = num + 1)
		{
			yield return new WaitForSeconds(1f);
			if (!this.gc.loadComplete || this.gc.levelTransitioning)
			{
				break;
			}
			num = i;
		}
		if (this.gc.loadComplete && !this.gc.levelTransitioning && myAgent.waitingToRemove)
		{
			this.RemoveAgent2(myAgent);
		}
		yield break;
	}

	public void RemoveAgent2(Agent myAgent)
	{
		this.ResetAgent(myAgent);
		this.agentList.Remove(myAgent);
		this.agentList.Insert(this.agentList.Count, myAgent);
		this.agentListGo.Remove(myAgent.go);
		this.agentListGo.Insert(this.agentListGo.Count, myAgent.go);
	}

	public void ResetPoolAgent()
	{
		int num = this.agentIterator;
		for (int i = 0; i < num; i++)
		{
			try
			{
				this.ResetAgent(this.agentList[i]);
			}
			catch
			{
				string text = "Error in ResetPoolAgent: ";
				Agent agent = this.agentList[i];
				Debug.LogError(text + ((agent != null) ? agent.ToString() : null));
			}
		}
		num = this.objectAgentIterator;
		for (int j = 0; j < num; j++)
		{
			try
			{
				this.ResetAgent(this.objectAgentList[j]);
			}
			catch
			{
				string text2 = "Error in ResetPoolAgent2: ";
				Agent agent2 = this.objectAgentList[j];
				Debug.LogError(text2 + ((agent2 != null) ? agent2.ToString() : null));
			}
		}
		this.objectAgentIterator = 0;
	}

	public void ResetPoolAgentChunk(int chunkID)
	{
		this.resettingPoolAgentChunk = true;
		int num = this.agentIterator;
		List<Agent> list = new List<Agent>();
		for (int i = 0; i < this.agentList.Count; i++)
		{
			try
			{
				Agent agent = this.agentList[i];
				if (!agent.objectAgent)
				{
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					if (agent.startingChunkWander != 0 || agent.defaultGoalCode == goalType.WanderFar)
					{
						flag2 = true;
						if (this.gc.tileInfo.GetTileData(agent.curPosition).chunkID == chunkID)
						{
							if (agent.employer != null && (agent.jobCode != jobType.GoHere || agent.jobBigCode != jobType.GoHere))
							{
								agent.tr.position = this.gc.tileInfo.FindLocationNearLocation(agent.employer.tr.position, agent.employer, 0.32f, 0.96f, true, false);
								agent.SpawnParticleEffect("Spawn", agent.tr.position);
								this.gc.audioHandler.Play(agent, "SpawnOnClients");
								flag3 = true;
							}
							else
							{
								flag = true;
								agent.startingChunkWander = chunkID;
								agent.originalPosReal = agent.curPosition;
								TileData tileData = this.gc.tileInfo.GetTileData32(agent.curPosition);
								agent.originalSpawnerPos = new Vector2((float)tileData.posX, (float)tileData.posY);
							}
						}
					}
					if (!flag2 && agent.curTileData != null)
					{
						Vector2 chunkWorldDataPos = this.gc.saveLoadStreaming.GetChunkWorldDataPos(agent.curPosition);
						int num2 = (int)chunkWorldDataPos.x;
						int num3 = (int)chunkWorldDataPos.y;
						for (int j = 0; j < this.gc.streamingWorldController.tilemaps.Count; j++)
						{
							Vector2 worldChunkPos = this.gc.streamingWorldController.tilemaps[j].worldChunkPos;
							this.gc.streamingWorldController.tilemaps[j].chunk.transform.position;
							if (worldChunkPos == new Vector2((float)num2, (float)num3) && agent.startingChunk == chunkID && this.gc.streamingWorldController.tilemaps[j].chunkID != chunkID)
							{
								flag3 = true;
								string text = "Don't disappear: ";
								Agent agent2 = agent;
								Debug.LogError(text + ((agent2 != null) ? agent2.ToString() : null));
								break;
							}
						}
					}
					if (((agent.startingChunk == chunkID && !flag2) || flag) && !flag3 && !agent.StreamingDontDisappear(false))
					{
						agent.CheckSaveWorldData();
						agent.brainUpdate.TurnOnCollision();
						this.ResetAgent(agent);
						list.Add(agent);
					}
				}
			}
			catch
			{
				string text2 = "Error in ResetPoolAgentChunk: ";
				Agent agent3 = this.agentList[i];
				Debug.LogError(text2 + ((agent3 != null) ? agent3.ToString() : null));
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			this.agentList.Remove(list[k]);
			this.agentList.Insert(this.agentList.Count, list[k]);
			this.agentListGo.Remove(list[k].go);
			this.agentListGo.Insert(this.agentListGo.Count, list[k].go);
			if (this.gc.agentList.Contains(list[k]))
			{
				this.ResetAgentRemoveFromLists(list[k]);
			}
		}
		int num4 = this.objectAgentIterator;
		List<Agent> list2 = new List<Agent>();
		for (int l = 0; l < this.objectAgentList.Count; l++)
		{
			try
			{
				if (this.objectAgentList[l].startingChunk == chunkID)
				{
					this.ResetAgent(this.objectAgentList[l]);
					list2.Add(this.objectAgentList[l]);
				}
			}
			catch
			{
				string text3 = "Error in ResetPoolAgentChunk2: ";
				Agent agent4 = this.objectAgentList[l];
				Debug.LogError(text3 + ((agent4 != null) ? agent4.ToString() : null));
			}
		}
		for (int m = 0; m < list2.Count; m++)
		{
			this.objectAgentList.Remove(list2[m]);
			this.objectAgentList.Insert(this.objectAgentList.Count, list2[m]);
			this.objectAgentListGo.Remove(list2[m].go);
			this.objectAgentListGo.Insert(this.objectAgentListGo.Count, list2[m].go);
		}
		this.resettingPoolAgentChunk = false;
	}

	public void ResetAgentRemoveFromLists(Agent myAgent)
	{
		this.gc.playfieldObjectDic.Remove(myAgent.UID);
		this.gc.agentDic.Remove(myAgent.agentID);
		this.gc.agentList.Remove(myAgent);
		this.gc.activeBrainAgentList.Remove(myAgent);
		this.gc.activeBrainAgentListIDs.Remove(myAgent.agentID);
		this.gc.agentFixedUpdateList.Remove(myAgent);
		this.gc.lastSawAgentList.Remove(myAgent);
		this.gc.deadAgentList.Remove(myAgent);
		this.gc.quests.RemoveAgentFromQuestLists(myAgent);
		this.gc.quests.bigQuestObjectList.Remove(myAgent);
	}

	public void ResetLocalPoolAgent()
	{
		int num = this.agentLocalIterator;
		for (int i = 0; i < num; i++)
		{
			this.ResetAgent(this.agentLocalList[i]);
		}
	}

	public void ResetAgent(Agent myAgent)
	{
		myAgent.waitingToRemove = false;
		if (!myAgent.dirtyObject)
		{
			return;
		}
		myAgent.dirtyObject = false;
		if (myAgent.objectAgent)
		{
			myAgent.gameObject.SetActive(false);
			myAgent.RevertAllVars();
			if (this.objectAgentIterator > 0)
			{
				this.objectAgentIterator--;
				return;
			}
		}
		else
		{
			myAgent.revertingAgent = true;
			if (myAgent.isPlayer == 0)
			{
				if (myAgent.gameObject == null)
				{
					Debug.LogError("ResetAgent Null: " + ((myAgent != null) ? myAgent.ToString() : null));
					return;
				}
				myAgent.gameObject.SetActive(false);
			}
			if (this.gc.streamingWorld)
			{
				if (myAgent.fire != null && !myAgent.fire.destroying)
				{
					myAgent.fire.agentDestroyed = true;
					myAgent.fire.timeLeft = 0f;
					myAgent.fire.DestroyMe();
				}
				try
				{
					if (myAgent.danger != null)
					{
						myAgent.danger.DestroyLate();
					}
				}
				catch
				{
					Debug.LogError("Destroy Danger Error: " + ((myAgent != null) ? myAgent.ToString() : null));
				}
				if (myAgent.questObjectMarker != null)
				{
					try
					{
						myAgent.questObjectMarker.StartCoroutine(myAgent.questObjectMarker.DestroyLate());
					}
					catch
					{
					}
				}
				if (myAgent.nonQuestObjectMarker != null)
				{
					if (this.gc.streamingWorld)
					{
						myAgent.nonQuestObjectMarker.DestroyStreaming(false);
					}
					else
					{
						Object.Destroy(myAgent.nonQuestObjectMarker);
					}
				}
				if (myAgent.talkText != null)
				{
					myAgent.talkText.DestroyMe();
				}
				if (myAgent.stateIndicator != null)
				{
					myAgent.stateIndicator.StateIndicatorOff();
				}
				if (myAgent.agentHealthBar != null)
				{
					myAgent.agentHealthBar.DestroyMe();
				}
				for (int i = 0; i < this.gc.statusTextList.Count; i++)
				{
					if (this.gc.statusTextList[i].playfieldObject == myAgent)
					{
						this.gc.statusTextList[i].DestroyMe();
					}
				}
				for (int j = 0; j < this.gc.objectInfoList.Count; j++)
				{
					if (this.gc.objectInfoList[j].playfieldObject == myAgent)
					{
						this.gc.objectInfoList[j].DestroyMe();
					}
				}
				for (int k = 0; k < this.gc.agentList.Count; k++)
				{
					Agent agent = this.gc.agentList[k];
					if (agent.hasOpponent && agent.opponent.agentID == myAgent.agentID)
					{
						agent.SetOpponent(null);
					}
				}
				if (myAgent.extraLight != null)
				{
					Object.Destroy(myAgent.extraLight);
				}
				if (myAgent.hasProtector)
				{
					myAgent.protectingAgent.hasProtector = false;
				}
				if (myAgent.statusEffects.destroySoonCoroutine != null)
				{
					myAgent.statusEffects.StopCoroutine(myAgent.statusEffects.destroySoonCoroutine);
					myAgent.statusEffects.destroySoonCoroutine = null;
				}
				if (myAgent.questObjectMarker != null)
				{
					Object.Destroy(myAgent.questObjectMarker);
				}
				if (myAgent.nonQuestObjectMarker != null)
				{
					Object.Destroy(myAgent.nonQuestObjectMarker);
				}
			}
			myAgent.RevertAllVars();
			myAgent.gun.enabled = true;
			myAgent.melee.enabled = true;
			myAgent.bulletsCanPass = false;
			myAgent.meleeCanPass = false;
			myAgent.FindSpeed();
			if (myAgent.FellInHole())
			{
				myAgent.SetOverHole(false);
				myAgent.fellInHole = false;
				myAgent.fellInHoleLocal = false;
				myAgent.fellInHoleWhileDead = false;
				myAgent.agentHitboxScript.PlayWholeBodyAnim("Dead");
			}
			if (myAgent.lightReal != null)
			{
				myAgent.lightReal.tr.localPosition = new Vector3(0f, 0f, 1f);
				myAgent.lightReal.gameObject.SetActive(true);
			}
			myAgent.EnableColliderIfPossible();
			myAgent.EnableHitboxes(true);
			myAgent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
			if (!this.gc.consoleVersion)
			{
				myAgent.EnableMouseboxes(true);
			}
			myAgent.agentSpriteTransform.gameObject.SetActive(true);
			myAgent.agentHitboxScript.shadowGO.SetActive(true);
			ParticleEffect componentInChildren = myAgent.tr.GetComponentInChildren<ParticleEffect>();
			if (componentInChildren != null)
			{
				try
				{
					componentInChildren.gameObject.Recycle();
				}
				catch
				{
				}
			}
			if (!this.gc.levelTransitioning)
			{
				myAgent.tr.position = new Vector3(-100f, -100f, myAgent.tr.position.z);
			}
			this.gc.tileInfo.DirtyWalls();
			myAgent.agentHitboxScript.wholeBodyMode = 1;
			myAgent.StopAllCoroutines();
			myAgent.objectMult.StopAllCoroutines();
			myAgent.objectMultAgent.StopAllCoroutines();
			myAgent.inventory.StopAllCoroutines();
			myAgent.melee.StopAllCoroutines();
			if (myAgent.hasSpecialInvDatabase && myAgent.specialInvDatabase != null)
			{
				myAgent.specialInvDatabase.StopAllCoroutines();
			}
			myAgent.relationships.StopAllCoroutines();
			myAgent.movement.StopAllCoroutines();
			myAgent.brainUpdate.StopAllCoroutines();
			myAgent.agentHitboxScript.hasSetup = false;
			myAgent.agentHitboxScript.SetupBodyStrings();
			if (myAgent.isPlayer == 0)
			{
				myAgent.objectMultAgent.playersObserving.Clear();
				myAgent.objectMultAgent.clearObservers = true;
				if (myAgent.objectMultAgent.networkIdentity.netId != 0U)
				{
					NetworkServer.RebuildObservers(myAgent.objectMultAgent.networkIdentity, false);
				}
				myAgent.objectMultAgent.clearObservers = false;
			}
			if (!this.gc.levelTransitioning)
			{
				for (int l = 0; l < this.gc.loadLevel.levelChunks.Count; l++)
				{
					for (int m = 0; m < this.gc.loadLevel.levelChunks[l].importantObjects.Count; m++)
					{
						if (myAgent == this.gc.loadLevel.levelChunks[l].importantObjects[m])
						{
							this.gc.loadLevel.levelChunks[l].importantObjects.Remove(myAgent);
							break;
						}
					}
				}
			}
			if (myAgent.isPlayer == 0)
			{
				if (this.gc.multiplayerMode && (this.gc.levelType == "HomeBase" || this.gc.justCameFromHomeBase))
				{
					if (this.agentLocalIterator > 0)
					{
						this.agentLocalIterator--;
					}
				}
				else if (this.agentIterator > 0)
				{
					this.agentIterator--;
				}
			}
			bool flag = false;
			if (this.gc.multiplayerMode && this.gc.serverPlayer && myAgent.isPlayer == 0)
			{
				NetworkServer.UnSpawn(myAgent.go);
			}
			else if (!this.gc.serverPlayer || myAgent.isPlayer != 0)
			{
				flag = true;
			}
			if (this.gc.streamingWorld)
			{
				flag = true;
			}
			if (flag && this.gc.agentList.Contains(myAgent))
			{
				if (myAgent.melee != null)
				{
					this.gc.playfieldObjectDic.Remove(myAgent.melee.UID);
				}
				this.gc.agentDic.Remove(myAgent.agentID);
				this.gc.agentDicWithBackups.Remove(myAgent.agentID);
				this.gc.agentList.Remove(myAgent);
				this.gc.agentListWithBackups.Remove(myAgent);
				this.gc.activeBrainAgentList.Remove(myAgent);
				this.gc.activeBrainAgentListIDs.Remove(myAgent.agentID);
				this.gc.agentFixedUpdateList.Remove(myAgent);
				this.gc.deadAgentList.Remove(myAgent);
				this.gc.lastSawAgentList.Remove(myAgent);
				if (!this.gc.levelTransitioning)
				{
					this.gc.quests.RemoveAgentFromQuestLists(myAgent);
					this.gc.quests.bigQuestObjectList.Remove(myAgent);
				}
			}
			myAgent.revertingAgent = false;
		}
	}

	public void RemovePlayfieldObject(GameObject obj, bool callClientToRemove)
	{
		if (obj.CompareTag("Item"))
		{
			Item component = obj.GetComponent<Item>();
			component.spriteName = "Clear";
			component.itemImageReal.SetSprite("Clear");
			obj.SetActive(false);
			if (this.gc.serverPlayer && callClientToRemove)
			{
				obj.GetComponent<ObjectMultPlayfield>().RpcDisappearWarZoneSpecial();
			}
		}
		else if (obj.CompareTag("ObjectReal"))
		{
			obj.GetComponent<ObjectReal>();
			obj.SetActive(false);
			if (this.gc.serverPlayer && callClientToRemove)
			{
				obj.GetComponent<ObjectMultPlayfield>().RpcDisappearWarZoneSpecial();
			}
		}
		base.StartCoroutine(this.WaitToRemovePlayfieldObject(obj));
	}

	private IEnumerator WaitToRemovePlayfieldObject(GameObject obj)
	{
		int num;
		for (int i = 0; i < 10; i = num + 1)
		{
			yield return new WaitForSeconds(1f);
			if (!this.gc.loadComplete || this.gc.levelTransitioning)
			{
				break;
			}
			num = i;
		}
		try
		{
			if (obj.CompareTag("ObjectReal"))
			{
				obj.GetComponent<ObjectReal>().RemoveMe();
			}
			else
			{
				ObjectPool.RecycleLate(obj);
			}
			yield break;
		}
		catch
		{
			yield break;
		}
		yield break;
	}

	public GameObject SpawnAgentClient(Vector3 position, uint assetId)
	{
		if (this.gc.loadLevel.quittingToMainMenu || !this.gc.multiplayerMode)
		{
			Debug.LogError("Tried to spawn Agent after disconnect");
			return null;
		}
		return this.SpawnAgent("", position);
	}

	public void UnSpawnAgentClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu)
		{
			Agent component = spawned.GetComponent<Agent>();
			if (component.playerColor != 0)
			{
				Object.Destroy(spawned);
				return;
			}
			if (component.gameObject.activeSelf && !component.objectMultPlayfield.clientHadControl)
			{
				component.DestroyMe();
			}
		}
	}

	public GameObject SpawnItemClient(Vector3 position, uint assetId)
	{
		if (this.gc.loadLevel.quittingToMainMenu || !this.gc.multiplayerMode)
		{
			Debug.LogError("Tried to spawn Item after disconnect");
			return null;
		}
		GameObject gameObject = this.gc.spawnerMain.itemPrefab.Spawn(position).gameObject;
		Item component = gameObject.GetComponent<Item>();
		component.itemImageReal.SetSprite("Clear");
		base.StartCoroutine(this.SetupItem(component));
		return gameObject;
	}

	private IEnumerator SetupItem(Item myItem)
	{
		yield return new WaitForEndOfFrame();
		myItem.RecycleAwakeClient();
		yield break;
	}

	public void UnSpawnItemClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu && spawned.gameObject.activeSelf)
		{
			spawned.GetComponent<Item>().DestroyMe();
		}
	}

	public GameObject SpawnFactoryObjectClient(Vector3 position, uint assetId)
	{
		if (this.gc.loadLevel.quittingToMainMenu || !this.gc.multiplayerMode)
		{
			Debug.LogError("Tried to spawn FactoryObject after disconnect");
			return null;
		}
		GameObject gameObject = this.gc.spawnerMain.factoryObjectPrefab.Spawn(position).gameObject;
		Item component = gameObject.GetComponent<Item>();
		component.itemImageReal.SetSprite("Clear");
		base.StartCoroutine(this.SetupItem(component));
		return gameObject;
	}

	private IEnumerator Testt5(GameObject myObject)
	{
		yield return null;
		Debug.LogError("SPAWN ITEM: " + ((myObject != null) ? myObject.ToString() : null) + " - " + myObject.GetComponent<NetworkIdentity>().netId.ToString());
		yield break;
	}

	public void UnSpawnFactoryObjectClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu && spawned.gameObject.activeSelf)
		{
			spawned.GetComponent<Item>().DestroyMe();
		}
	}

	public GameObject SpawnFireClient(Vector3 position, uint assetId)
	{
		if (this.gc.loadLevel.quittingToMainMenu || !this.gc.multiplayerMode)
		{
			Debug.LogError("Tried to spawn Fire after disconnect");
			return null;
		}
		string text = "SpawnFireClient: ";
		Vector3 vector = position;
		Debug.Log(text + vector.ToString() + " - " + assetId.ToString());
		GameObject gameObject = this.gc.spawnerMain.firePrefab.Spawn(position).gameObject;
		Fire component = gameObject.GetComponent<Fire>();
		base.StartCoroutine(this.SetupFire(component));
		return gameObject;
	}

	private IEnumerator SetupFire(Fire myFire)
	{
		yield return new WaitForEndOfFrame();
		myFire.RecycleAwakeClient();
		yield break;
	}

	public void UnSpawnFireClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu)
		{
			spawned.GetComponent<Fire>().DestroyMe();
		}
	}

	public GameObject SpawnGasClient(Vector3 position, uint assetId)
	{
		if (this.gc.loadLevel.quittingToMainMenu || !this.gc.multiplayerMode)
		{
			Debug.LogError("Tried to spawn Gas after disconnect");
			return null;
		}
		GameObject gameObject = this.gc.spawnerMain.gasPrefab.Spawn(position).gameObject;
		Gas component = gameObject.GetComponent<Gas>();
		base.StartCoroutine(this.SetupGas(component));
		return gameObject;
	}

	private IEnumerator SetupGas(Gas myGas)
	{
		yield return new WaitForEndOfFrame();
		myGas.RecycleAwakeClient();
		yield break;
	}

	public void UnSpawnGasClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu)
		{
			spawned.GetComponent<Gas>().DestroyMe();
		}
	}

	public GameObject SpawnObjectRealClient(Vector3 position, uint assetId)
	{
		if (this.gc.loadLevel.quittingToMainMenu || !this.gc.multiplayerMode)
		{
			Debug.LogError("Tried to spawn ObjectReal after disconnect");
			return null;
		}
		GameObject gameObject = this.objectRealAssetIDDic[assetId.ToString()];
		if (this.clientLateEnableObjectLogs)
		{
			string text = "SpawnObjectRealClient: ";
			GameObject gameObject2 = gameObject;
			Debug.LogError(text + ((gameObject2 != null) ? gameObject2.ToString() : null));
		}
		return this.SpawnObjectReal(gameObject.name, gameObject, position);
	}

	public void UnSpawnObjectRealClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu)
		{
			ObjectReal component = spawned.GetComponent<ObjectReal>();
			if (component.gameObject.activeSelf && (component.objectName != "" || component.savedName != ""))
			{
				this.RemoveObjectReal(component);
			}
		}
	}

	public delegate GameObject SpawnDelegate(Vector3 position, uint assetId);

	public delegate void UnSpawnDelegate(GameObject spawned);
}
