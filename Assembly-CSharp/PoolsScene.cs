using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class PoolsScene : MonoBehaviour
{
	public static PoolsScene poolsScene;

	private GameController gc;

	private GameResources gr;

	public Sprite LightObstacle;

	private int numWallTypes;

	public int[] wallInitial;

	public int[] wallCount;

	public int[] wallIterator;

	public Vector2[] wallSize;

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

	public NetworkHash128[] objectRealAssetId;

	public Dictionary<string, GameObject> objectRealAssetIDDic = new Dictionary<string, GameObject>();

	public bool NLWalls;

	public Dictionary<string, ObjectRealPool> objectRealPoolDic = new Dictionary<string, ObjectRealPool>();

	public Dictionary<string, ObjectRealPool> objectRealLocalPoolDic = new Dictionary<string, ObjectRealPool>();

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

	public NetworkHash128 agentAssetId { get; set; }

	public NetworkHash128 itemAssetID { get; set; }

	public NetworkHash128 factoryObjectAssetID { get; set; }

	public NetworkHash128 fireAssetID { get; set; }

	public NetworkHash128 gasAssetID { get; set; }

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
		if (this.gc.loadPoolsScene)
		{
			if (PoolsScene.poolsScene != this && PoolsScene.poolsScene != null)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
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
		this.numWallTypes = 10;
		this.wallInitial = new int[this.numWallTypes];
		this.wallCount = new int[this.numWallTypes];
		this.wallIterator = new int[this.numWallTypes];
		this.wallSize = new Vector2[this.numWallTypes];
		this.wallList = new List<GameObject>[this.numWallTypes];
		this.wallLightObstacleList = new List<SpriteRenderer>[this.numWallTypes];
		for (int i = 0; i < this.numWallTypes; i++)
		{
			this.wallList[i] = new List<GameObject>();
			this.wallLightObstacleList[i] = new List<SpriteRenderer>();
			switch (i)
			{
			case 0:
				this.wallSize[i] = new Vector2(0.641f, 0.44f);
				this.wallInitial[i] = 1000;
				break;
			case 1:
				this.wallSize[i] = new Vector2(0.52f, 0.44f);
				this.wallInitial[i] = 400;
				break;
			case 2:
				this.wallSize[i] = new Vector2(0.641f, 0.72f);
				this.wallInitial[i] = 600;
				break;
			case 3:
				this.wallSize[i] = new Vector2(0.52f, 0.72f);
				this.wallInitial[i] = 1000;
				break;
			case 4:
				this.wallSize[i] = new Vector2(0.52f, 0.88f);
				this.wallInitial[i] = 100;
				break;
			case 5:
				this.wallSize[i] = new Vector2(0.4f, 0.72f);
				this.wallInitial[i] = 700;
				break;
			case 6:
				this.wallSize[i] = new Vector2(0.4f, 0.64f);
				this.wallInitial[i] = 100;
				break;
			case 7:
				this.wallSize[i] = new Vector2(0.4f, 0.88f);
				this.wallInitial[i] = 300;
				break;
			case 8:
				this.wallSize[i] = new Vector2(0.4f, 0.44f);
				this.wallInitial[i] = 100;
				break;
			case 9:
				this.wallSize[i] = new Vector2(0.4f, 0.48f);
				this.wallInitial[i] = 10;
				break;
			}
		}
	}

	private void Start()
	{
		this.agentAssetId = this.gc.spawnerMain.agentPrefab.GetComponent<NetworkIdentity>().assetId;
		ClientScene.RegisterSpawnHandler(this.agentAssetId, new global::UnityEngine.Networking.SpawnDelegate(this.SpawnAgentClient), new global::UnityEngine.Networking.UnSpawnDelegate(this.UnSpawnAgentClient));
		this.itemAssetID = this.gc.spawnerMain.itemPrefab.GetComponent<NetworkIdentity>().assetId;
		ClientScene.RegisterSpawnHandler(this.itemAssetID, new global::UnityEngine.Networking.SpawnDelegate(this.SpawnItemClient), new global::UnityEngine.Networking.UnSpawnDelegate(this.UnSpawnItemClient));
		this.factoryObjectAssetID = this.gc.spawnerMain.factoryObjectPrefab.GetComponent<NetworkIdentity>().assetId;
		ClientScene.RegisterSpawnHandler(this.factoryObjectAssetID, new global::UnityEngine.Networking.SpawnDelegate(this.SpawnFactoryObjectClient), new global::UnityEngine.Networking.UnSpawnDelegate(this.UnSpawnFactoryObjectClient));
		this.fireAssetID = this.gc.spawnerMain.firePrefab.GetComponent<NetworkIdentity>().assetId;
		ClientScene.RegisterSpawnHandler(this.fireAssetID, new global::UnityEngine.Networking.SpawnDelegate(this.SpawnFireClient), new global::UnityEngine.Networking.UnSpawnDelegate(this.UnSpawnFireClient));
		this.gasAssetID = this.gc.spawnerMain.gasPrefab.GetComponent<NetworkIdentity>().assetId;
		ClientScene.RegisterSpawnHandler(this.gasAssetID, new global::UnityEngine.Networking.SpawnDelegate(this.SpawnGasClient), new global::UnityEngine.Networking.UnSpawnDelegate(this.UnSpawnGasClient));
		this.objectRealAssetId = new NetworkHash128[this.gc.gameResources.objectPrefabList.Count];
		for (int i = 0; i < this.gc.gameResources.objectPrefabList.Count; i++)
		{
			GameObject gameObject = this.gc.gameResources.objectPrefabList[i];
			NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
			if (component != null)
			{
				this.objectRealAssetId[i] = component.assetId;
				this.objectRealAssetIDDic.Add(component.assetId.ToString(), gameObject);
				ClientScene.RegisterSpawnHandler(this.objectRealAssetId[i], new global::UnityEngine.Networking.SpawnDelegate(this.SpawnObjectRealClient), new global::UnityEngine.Networking.UnSpawnDelegate(this.UnSpawnObjectRealClient));
			}
		}
	}

	private IEnumerator DoInstantiate()
	{
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		int countInThisFrame = 0;
		Vector3 spawnPosition = new Vector3(-100f, -100f, 0f);
		for (int i = 0; i < this.numWallTypes; i++)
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
			for (int j = 0; j < this.wallInitial[i]; j++)
			{
				this.wallList[i].Add(global::UnityEngine.Object.Instantiate<GameObject>(myPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
				this.wallList[i][j].SetActive(false);
				this.wallCount[i]++;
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
		yield return null;
		this.poolLoaded = true;
		yield break;
	}

	public GameObject SpawnWall(bool isFront, wallMaterialType myWallMaterial, Vector3 myPos, TileData myTileData)
	{
		Vector2 vector = myTileData.wallSize;
		GameObject gameObject;
		int num;
		if (vector == this.wallSize[0])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab1_NL;
			}
			else
			{
				gameObject = this.wallPrefab1;
			}
			num = 0;
		}
		else if (vector == this.wallSize[3])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab4_NL;
			}
			else
			{
				gameObject = this.wallPrefab4;
			}
			num = 3;
		}
		else if (vector == this.wallSize[5])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab6_NL;
			}
			else
			{
				gameObject = this.wallPrefab6;
			}
			num = 5;
		}
		else if (vector == this.wallSize[2])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab3_NL;
			}
			else
			{
				gameObject = this.wallPrefab3;
			}
			num = 2;
		}
		else if (vector == this.wallSize[1])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab2_NL;
			}
			else
			{
				gameObject = this.wallPrefab2;
			}
			num = 1;
		}
		else if (vector == this.wallSize[7])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab8_NL;
			}
			else
			{
				gameObject = this.wallPrefab8;
			}
			num = 7;
		}
		else if (vector == this.wallSize[4])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab5_NL;
			}
			else
			{
				gameObject = this.wallPrefab5;
			}
			num = 4;
		}
		else if (vector == this.wallSize[6])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab7_NL;
			}
			else
			{
				gameObject = this.wallPrefab7;
			}
			num = 6;
		}
		else if (vector == this.wallSize[8])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab9_NL;
			}
			else
			{
				gameObject = this.wallPrefab9;
			}
			num = 8;
		}
		else if (vector == this.wallSize[9])
		{
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab10_NL;
			}
			else
			{
				gameObject = this.wallPrefab10;
			}
			num = 9;
		}
		else
		{
			Debug.LogError("NEW WALL: " + vector);
			if (this.gc.consoleVersion || this.NLWalls)
			{
				gameObject = this.wallPrefab1_NL;
			}
			else
			{
				gameObject = this.wallPrefab1;
			}
			num = 0;
		}
		GameObject gameObject2;
		if (this.wallIterator[num] >= this.wallCount[num])
		{
			gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, myPos, Quaternion.identity, this.wallsPoolTr);
			this.wallList[num].Add(gameObject2);
			if (!this.gc.consoleVersion && !this.NLWalls)
			{
				this.wallLightObstacleList[num].Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
			}
			this.wallCount[num]++;
		}
		gameObject2 = this.wallList[num][this.wallIterator[num]];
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
		gameObject2.GetComponent<GraphUpdateScene>().Apply();
		this.wallIterator[num]++;
		return gameObject2;
	}

	public void ResetPool()
	{
		Vector2 vector = new Vector2(0f, 0.56f);
		for (int i = 0; i < this.numWallTypes; i++)
		{
			for (int j = 0; j < this.wallIterator[i]; j++)
			{
				this.wallList[i][j].GetComponent<GraphUpdateScene>().Apply();
				this.wallList[i][j].SetActive(false);
				if (!this.gc.consoleVersion && !this.NLWalls)
				{
					this.wallLightObstacleList[i][j].sprite = this.LightObstacle;
					this.wallLightObstacleList[i][j].transform.localPosition = vector;
				}
			}
			this.wallIterator[i] = 0;
		}
	}

	public bool CanPoolObject(string objectRealName)
	{
		return true;
	}

	public GameObject SpawnObjectReal(string objectRealName, GameObject objectRealPrefab, Vector3 spawnPosition)
	{
		GameObject gameObject = null;
		if (this.CanPoolObject(objectRealName))
		{
			ObjectRealPool objectRealPool = null;
			if (this.gc.multiplayerMode)
			{
				if (!(this.gc.levelType == "HomeBase"))
				{
					if (!this.gc.justCameFromHomeBase)
					{
						goto IL_007A;
					}
				}
				try
				{
					objectRealPool = this.objectRealLocalPoolDic[objectRealName];
				}
				catch
				{
					objectRealPool = new ObjectRealPool();
					this.objectRealLocalPoolDic.Add(objectRealName, objectRealPool);
				}
				goto IL_00A5;
			}
			try
			{
				IL_007A:
				objectRealPool = this.objectRealPoolDic[objectRealName];
			}
			catch
			{
				objectRealPool = new ObjectRealPool();
				this.objectRealPoolDic.Add(objectRealName, objectRealPool);
			}
			IL_00A5:
			bool flag = false;
			ObjectReal objectReal = null;
			if (objectRealPool.objectIterator >= objectRealPool.objectCount)
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(objectRealPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
				objectRealPool.objectGoList.Add(gameObject);
				objectReal = gameObject.GetComponent<ObjectReal>();
				objectRealPool.objectRealList.Add(objectReal);
				objectRealPool.objectCount++;
				flag = true;
			}
			if (!flag)
			{
				if (!this.gc.serverPlayer && !this.gc.clientControlling)
				{
					gameObject = objectRealPool.objectGoList[objectRealPool.objectIterator];
					if (gameObject == null)
					{
						gameObject = global::UnityEngine.Object.Instantiate<GameObject>(objectRealPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
						objectRealPool.objectGoList[objectRealPool.objectIterator] = gameObject;
						objectReal = gameObject.GetComponent<ObjectReal>();
						objectRealPool.objectRealList[objectRealPool.objectIterator] = objectReal;
						Debug.LogError("Pool Object Null, created new object: " + objectReal);
					}
					else
					{
						objectReal = objectRealPool.objectRealList[objectRealPool.objectIterator];
						gameObject.SetActive(true);
						objectReal.RecycleAwake();
						objectReal.RecycleStart();
						if (!this.gc.serverPlayer && !this.gc.clientControlling && objectReal.simpleObject)
						{
							gameObject.transform.position = spawnPosition;
						}
					}
				}
				else
				{
					gameObject = objectRealPool.objectGoList[objectRealPool.objectIterator];
					if (gameObject == null)
					{
						gameObject = global::UnityEngine.Object.Instantiate<GameObject>(objectRealPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
						objectRealPool.objectGoList[objectRealPool.objectIterator] = gameObject;
						objectReal = gameObject.GetComponent<ObjectReal>();
						objectRealPool.objectRealList[objectRealPool.objectIterator] = objectReal;
						Debug.LogError("Pool Object Null, created new object: " + objectReal);
					}
					else
					{
						gameObject.transform.position = spawnPosition;
						gameObject.SetActive(true);
						objectReal = objectRealPool.objectRealList[objectRealPool.objectIterator];
						objectReal.RecycleAwake();
						objectReal.RecycleStart();
					}
				}
			}
			objectRealPool.objectIterator++;
			if (objectReal.dontRecycleOrDestroy || objectReal.mustDestroyNotRecycle)
			{
				objectRealPool.objectGoList.Remove(gameObject);
				objectRealPool.objectRealList.Remove(objectReal);
				objectRealPool.objectCount--;
				objectRealPool.objectIterator--;
			}
			return gameObject;
		}
		return global::UnityEngine.Object.Instantiate<GameObject>(objectRealPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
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
					Debug.LogError(string.Concat(new object[]
					{
						"Error in ResetObjectReal: ",
						value.objectRealList[i],
						" - ",
						keyValuePair.Key
					}));
				}
			}
			value.objectIterator = 0;
		}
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
					Debug.LogError("Error in ResetObjectRealClient: " + objectReal);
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
		try
		{
			try
			{
				if (myObjectReal.graphUpdateScene.enabled)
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
			myObjectReal.objectMultObject.networkIdentity.RebuildObservers(true);
			myObjectReal.objectMultObject.clearObservers = false;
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
		ObjectRealPool objectRealPool = this.objectRealPoolDic[myObjectReal.objectName];
		this.ResetObjectReal(myObjectReal, objectRealPool);
		objectRealPool.objectRealList.Remove(myObjectReal);
		objectRealPool.objectRealList.Insert(objectRealPool.objectRealList.Count, myObjectReal);
		objectRealPool.objectGoList.Remove(myObjectReal.go);
		objectRealPool.objectGoList.Insert(objectRealPool.objectGoList.Count, myObjectReal.go);
	}

	public GameObject SpawnAgent(string agentName, Vector3 spawnPosition)
	{
		if (agentName == "ObjectAgent")
		{
			GameObject gameObject = null;
			bool flag = false;
			if (this.objectAgentIterator >= this.objectAgentCount)
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.objectAgentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
				this.objectAgentListGo.Add(gameObject);
				Agent component = gameObject.GetComponent<Agent>();
				this.objectAgentList.Add(component);
				this.objectAgentCount++;
				flag = true;
			}
			if (!flag)
			{
				gameObject = this.objectAgentListGo[this.objectAgentIterator];
				if (gameObject == null)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
					this.agentLocalListGo.Add(gameObject);
					Agent component2 = gameObject.GetComponent<Agent>();
					this.agentLocalList.Add(component2);
					this.agentLocalCount++;
				}
				else
				{
					gameObject.transform.position = spawnPosition;
					gameObject.SetActive(true);
					Agent agent = this.objectAgentList[this.objectAgentIterator];
					agent.agentName = agentName;
					agent.recyclingAgent = true;
					agent.RecycleAwake();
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
				gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
				this.agentLocalListGo.Add(gameObject2);
				Agent component3 = gameObject2.GetComponent<Agent>();
				this.agentLocalList.Add(component3);
				this.agentLocalCount++;
				flag2 = true;
			}
			if (!flag2)
			{
				gameObject2 = this.agentLocalListGo[this.agentLocalIterator];
				if (gameObject2 == null)
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
					this.agentLocalListGo[this.agentLocalIterator] = gameObject2;
					Agent component4 = gameObject2.GetComponent<Agent>();
					this.agentLocalList[this.agentLocalIterator] = component4;
					Debug.LogError("Pool Agent Null, created new agent: " + component4);
				}
				else
				{
					gameObject2.transform.position = spawnPosition;
					gameObject2.transform.eulerAngles = new Vector3(0f, 0f, 270f);
					gameObject2.SetActive(true);
					Agent agent2 = this.agentLocalList[this.agentLocalIterator];
					agent2.agentName = agentName;
					agent2.recyclingAgent = true;
					agent2.RecycleAwake();
				}
			}
			this.agentLocalIterator++;
			return gameObject2;
		}
		GameObject gameObject3 = null;
		bool flag3 = false;
		if (this.agentIterator >= this.agentCount)
		{
			gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
			this.agentListGo.Add(gameObject3);
			Agent component5 = gameObject3.GetComponent<Agent>();
			this.agentList.Add(component5);
			this.agentCount++;
			flag3 = true;
		}
		if (!flag3)
		{
			if (!this.gc.serverPlayer && !this.gc.clientControlling)
			{
				gameObject3 = this.agentListGo[this.agentIterator];
				Agent agent3 = this.agentList[this.agentIterator];
				agent3.recyclingAgent = true;
				base.StartCoroutine(this.WaitToRecycleAgent(gameObject3, agent3));
			}
			else
			{
				gameObject3 = this.agentListGo[this.agentIterator];
				if (gameObject3 == null)
				{
					gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 270f));
					this.agentLocalListGo[this.agentLocalIterator] = gameObject3;
					Agent component6 = gameObject3.GetComponent<Agent>();
					this.agentLocalList[this.agentLocalIterator] = component6;
					Debug.LogError("Pool Agent Null, created new agent: " + component6);
				}
				else
				{
					gameObject3.transform.position = spawnPosition;
					gameObject3.transform.eulerAngles = new Vector3(0f, 0f, 270f);
					gameObject3.SetActive(true);
					Agent agent4 = this.agentList[this.agentIterator];
					agent4.agentName = agentName;
					agent4.recyclingAgent = true;
					agent4.RecycleAwake();
				}
			}
		}
		this.agentIterator++;
		return gameObject3;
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
		Debug.LogError(string.Concat(new object[]
		{
			"GOT: ",
			myAgent.GetComponent<NetworkIdentity>().netId,
			" - ",
			myObject,
			" - ",
			myAgent.agentName,
			" - ",
			myAgent.objectNetID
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
		Agent myAgent = myObject.GetComponent<Agent>();
		if (myAgent.playerColor != 0)
		{
			this.agentList.Remove(myAgent);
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
		List<Agent> initialAgentList = new List<Agent>();
		for (int i = 0; i < 50; i++)
		{
			GameObject gameObject = this.SpawnAgent("ObjectAgent", new Vector3(5f, 5f, 0f));
			Agent component = gameObject.GetComponent<Agent>();
			component.initializingForPool = true;
			initialAgentList.Add(component);
		}
		for (int j = 0; j < initialAgentList.Count; j++)
		{
			this.ResetAgent(initialAgentList[j]);
			this.gc.agentList.Remove(initialAgentList[j]);
			this.gc.agentListWithBackups.Remove(initialAgentList[j]);
			this.gc.agentDic.Remove(initialAgentList[j].agentID);
			this.gc.agentDicWithBackups.Remove(initialAgentList[j].agentID);
			this.gc.lastSawAgentList.Remove(initialAgentList[j]);
			this.gc.deadAgentList.Remove(initialAgentList[j]);
			this.gc.activeBrainAgentList.Remove(initialAgentList[j]);
			this.gc.activeBrainAgentListIDs.Remove(initialAgentList[j].agentID);
			this.gc.agentFixedUpdateList.Remove(initialAgentList[j]);
			try
			{
				this.gc.loadLevel.AIOffsetGroups[initialAgentList[j].myAIOffsetGroup].Remove(initialAgentList[j]);
			}
			catch
			{
			}
		}
		yield return null;
		yield break;
	}

	public void RemoveAgent(Agent myAgent)
	{
		if (myAgent.objectAgent)
		{
			this.ResetAgent(myAgent);
			this.objectAgentList.Remove(myAgent);
			this.objectAgentList.Insert(this.objectAgentList.Count, myAgent);
			this.objectAgentListGo.Remove(myAgent.go);
			this.objectAgentListGo.Insert(this.objectAgentListGo.Count, myAgent.go);
		}
		else if (this.gc.multiplayerMode && (this.gc.levelType == "HomeBase" || this.gc.justCameFromHomeBase))
		{
			this.ResetAgent(myAgent);
			this.agentLocalList.Remove(myAgent);
			this.agentLocalList.Insert(this.agentLocalList.Count, myAgent);
			this.agentLocalListGo.Remove(myAgent.go);
			this.agentLocalListGo.Insert(this.agentLocalListGo.Count, myAgent.go);
		}
		else if (this.gc.serverPlayer && this.gc.multiplayerMode && this.gc.loadComplete)
		{
			myAgent.statusEffects.Disappear(false, true);
			myAgent.objectMult.CallRpcDisappearWarZoneSpecial();
			base.StartCoroutine(this.WaitToRemoveAgent(myAgent));
		}
		else if (!this.gc.multiplayerMode && !this.gc.levelTransitioning && this.gc.loadComplete)
		{
			myAgent.statusEffects.Disappear(false, true);
			base.StartCoroutine(this.WaitToRemoveAgentLocal(myAgent));
		}
		else
		{
			this.RemoveAgent2(myAgent);
		}
	}

	private IEnumerator WaitToRemoveAgent(Agent myAgent)
	{
		for (int i = 0; i < 10; i++)
		{
			yield return new WaitForSeconds(1f);
			if (!this.gc.loadComplete || this.gc.levelTransitioning)
			{
				break;
			}
		}
		if (this.gc.loadComplete && !this.gc.levelTransitioning)
		{
			this.RemoveAgent2(myAgent);
		}
		yield break;
	}

	private IEnumerator WaitToRemoveAgentLocal(Agent myAgent)
	{
		for (int i = 0; i < 5; i++)
		{
			yield return new WaitForSeconds(1f);
			if (!this.gc.loadComplete || this.gc.levelTransitioning)
			{
				break;
			}
		}
		if (this.gc.loadComplete && !this.gc.levelTransitioning)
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
				Debug.LogError("Error in ResetPoolAgent: " + this.agentList[i]);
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
				Debug.LogError("Error in ResetPoolAgent2: " + this.objectAgentList[j]);
			}
		}
		this.objectAgentIterator = 0;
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
		if (myAgent.objectAgent)
		{
			myAgent.gameObject.SetActive(false);
			myAgent.RevertAllVars();
			if (this.objectAgentIterator > 0)
			{
				this.objectAgentIterator--;
			}
		}
		else
		{
			myAgent.revertingAgent = true;
			if (myAgent.isPlayer == 0)
			{
				myAgent.gameObject.SetActive(false);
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
				myAgent.agentHitboxScript.PlayWholeBodyAnim("Dead");
			}
			if (myAgent.lightReal != null)
			{
				myAgent.lightReal.tr.localPosition = new Vector3(0f, 0f, 1f);
				myAgent.lightReal.gameObject.SetActive(true);
			}
			myAgent.EnableColliderIfPossible();
			myAgent.sprTr.GetComponent<BoxCollider2D>().enabled = true;
			myAgent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
			myAgent.agentMouseBox.GetComponent<BoxCollider2D>().enabled = true;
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
			myAgent.objectMultAgent.StopAllCoroutines();
			myAgent.inventory.StopAllCoroutines();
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
				myAgent.objectMultAgent.networkIdentity.RebuildObservers(true);
				myAgent.objectMultAgent.clearObservers = false;
			}
			if (!this.gc.levelTransitioning)
			{
				for (int i = 0; i < this.gc.loadLevel.levelChunks.Count; i++)
				{
					for (int j = 0; j < this.gc.loadLevel.levelChunks[i].importantObjects.Count; j++)
					{
						if (myAgent == this.gc.loadLevel.levelChunks[i].importantObjects[j])
						{
							this.gc.loadLevel.levelChunks[i].importantObjects.Remove(myAgent);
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
			if (this.gc.multiplayerMode && this.gc.serverPlayer && myAgent.isPlayer == 0)
			{
				NetworkServer.UnSpawn(myAgent.go);
			}
			else if (!this.gc.serverPlayer || myAgent.isPlayer != 0)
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
			}
			myAgent.revertingAgent = false;
		}
	}

	public void RemovePlayfieldObject(GameObject obj)
	{
		if (obj.CompareTag("Item"))
		{
			Item component = obj.GetComponent<Item>();
			component.spriteName = "Clear";
			component.itemImageReal.SetSprite("Clear");
			obj.SetActive(false);
			if (this.gc.serverPlayer)
			{
				obj.GetComponent<ObjectMultPlayfield>().CallRpcDisappearWarZoneSpecial();
			}
		}
		base.StartCoroutine(this.WaitToRemovePlayfieldObject(obj));
	}

	private IEnumerator WaitToRemovePlayfieldObject(GameObject obj)
	{
		for (int i = 0; i < 10; i++)
		{
			yield return new WaitForSeconds(1f);
			if (!this.gc.loadComplete || this.gc.levelTransitioning)
			{
				break;
			}
		}
		try
		{
			ObjectPool.RecycleLate(obj);
		}
		catch
		{
		}
		yield break;
	}

	public GameObject SpawnAgentClient(Vector3 position, NetworkHash128 assetId)
	{
		return this.SpawnAgent(string.Empty, position);
	}

	public void UnSpawnAgentClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu)
		{
			Agent component = spawned.GetComponent<Agent>();
			if (component.playerColor != 0)
			{
				global::UnityEngine.Object.Destroy(spawned);
			}
			else if (component.gameObject.activeSelf)
			{
				component.DestroyMe();
			}
		}
	}

	public GameObject SpawnItemClient(Vector3 position, NetworkHash128 assetId)
	{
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

	public GameObject SpawnFactoryObjectClient(Vector3 position, NetworkHash128 assetId)
	{
		GameObject gameObject = this.gc.spawnerMain.factoryObjectPrefab.Spawn(position).gameObject;
		Item component = gameObject.GetComponent<Item>();
		component.itemImageReal.SetSprite("Clear");
		base.StartCoroutine(this.SetupItem(component));
		return gameObject;
	}

	private IEnumerator Testt5(GameObject myObject)
	{
		yield return null;
		Debug.LogError(string.Concat(new object[]
		{
			"SPAWN ITEM: ",
			myObject,
			" - ",
			myObject.GetComponent<NetworkIdentity>().netId
		}));
		yield break;
	}

	public void UnSpawnFactoryObjectClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu && spawned.gameObject.activeSelf)
		{
			spawned.GetComponent<Item>().DestroyMe();
		}
	}

	public GameObject SpawnFireClient(Vector3 position, NetworkHash128 assetId)
	{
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

	public GameObject SpawnGasClient(Vector3 position, NetworkHash128 assetId)
	{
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

	public GameObject SpawnObjectRealClient(Vector3 position, NetworkHash128 assetId)
	{
		GameObject gameObject = this.objectRealAssetIDDic[assetId.ToString()];
		return this.SpawnObjectReal(gameObject.name, gameObject, position);
	}

	public void UnSpawnObjectRealClient(GameObject spawned)
	{
		if (!this.gc.loadLevel.quittingToMainMenu)
		{
			ObjectReal component = spawned.GetComponent<ObjectReal>();
			if (component.objectName != string.Empty)
			{
				this.RemoveObjectReal(component);
			}
		}
	}

	public delegate GameObject SpawnDelegate(Vector3 position, NetworkHash128 assetId);

	public delegate void UnSpawnDelegate(GameObject spawned);
}
