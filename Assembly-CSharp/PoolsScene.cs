using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PoolsScene : MonoBehaviour
{
	public static PoolsScene poolsScene;

	private GameController gc;

	private GameResources gr;

	public Sprite LightObstacle;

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

	public Dictionary<string, ObjectRealPool> objectRealPoolDic = new Dictionary<string, ObjectRealPool>();

	public List<GameObject> agentListGo = new List<GameObject>();

	public List<Agent> agentList = new List<Agent>();

	public int agentIterator;

	public int agentCount;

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
	}

	private IEnumerator DoInstantiate()
	{
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		int countInThisFrame = 0;
		Vector3 spawnPosition = new Vector3(-100f, -100f, 0f);
		for (int i = 0; i < this.wallNormalInitial; i++)
		{
			this.wallNormalList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallNormalPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallNormalList[i].SetActive(false);
			this.wallNormalCount++;
			countInThisFrame++;
			float currentTime = Time.realtimeSinceStartup;
			if (currentTime - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int j = 0; j < this.wallNormalFrontInitial; j++)
		{
			this.wallNormalFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallNormalFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallNormalFrontList[j].SetActive(false);
			this.wallNormalFrontCount++;
			countInThisFrame++;
			float currentTime2 = Time.realtimeSinceStartup;
			if (currentTime2 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int k = 0; k < this.wallBorderInitial; k++)
		{
			this.wallBorderList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallBorderPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallBorderList[k].SetActive(false);
			this.wallBorderCount++;
			countInThisFrame++;
			float currentTime3 = Time.realtimeSinceStartup;
			if (currentTime3 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int l = 0; l < this.wallBorderFrontInitial; l++)
		{
			this.wallBorderFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallBorderFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallBorderFrontList[l].SetActive(false);
			this.wallBorderFrontCount++;
			countInThisFrame++;
			float currentTime4 = Time.realtimeSinceStartup;
			if (currentTime4 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int m = 0; m < this.wallWoodInitial; m++)
		{
			this.wallWoodList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallWoodPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallWoodList[m].SetActive(false);
			this.wallWoodCount++;
			countInThisFrame++;
			float currentTime5 = Time.realtimeSinceStartup;
			if (currentTime5 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int n = 0; n < this.wallWoodFrontInitial; n++)
		{
			this.wallWoodFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallWoodFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallWoodFrontList[n].SetActive(false);
			this.wallWoodFrontCount++;
			countInThisFrame++;
			float currentTime6 = Time.realtimeSinceStartup;
			if (currentTime6 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int i2 = 0; i2 < this.wallSteelInitial; i2++)
		{
			this.wallSteelList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallSteelPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallSteelList[i2].SetActive(false);
			this.wallSteelCount++;
			countInThisFrame++;
			float currentTime7 = Time.realtimeSinceStartup;
			if (currentTime7 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int i3 = 0; i3 < this.wallSteelFrontInitial; i3++)
		{
			this.wallSteelFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallSteelFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallSteelFrontList[i3].SetActive(false);
			this.wallSteelFrontCount++;
			countInThisFrame++;
			float currentTime8 = Time.realtimeSinceStartup;
			if (currentTime8 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int i4 = 0; i4 < this.wallGlassInitial; i4++)
		{
			this.wallGlassList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallGlassPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallGlassList[i4].SetActive(false);
			this.wallGlassCount++;
			countInThisFrame++;
			float currentTime9 = Time.realtimeSinceStartup;
			if (currentTime9 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		for (int i5 = 0; i5 < this.wallGlassFrontInitial; i5++)
		{
			this.wallGlassFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallGlassFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallGlassFrontList[i5].SetActive(false);
			this.wallGlassFrontCount++;
			countInThisFrame++;
			float currentTime10 = Time.realtimeSinceStartup;
			if (currentTime10 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		countInThisFrame = 0;
		this.poolLoaded = true;
		yield break;
	}

	public GameObject SpawnWall(bool isFront, wallMaterialType myWallMaterial, Vector3 myPos)
	{
		if (isFront)
		{
			GameObject gameObject;
			if (myWallMaterial == wallMaterialType.None || myWallMaterial == wallMaterialType.Normal)
			{
				if (this.wallNormalFrontIterator >= this.wallNormalFrontCount)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.wallNormalFrontPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallNormalFrontList.Add(gameObject);
					this.wallNormalLightObstacleFrontList.Add(gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallNormalFrontCount++;
				}
				gameObject = this.wallNormalFrontList[this.wallNormalFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallNormalFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Wood)
			{
				if (this.wallWoodFrontIterator >= this.wallWoodFrontCount)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.wallWoodFrontPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallWoodFrontList.Add(gameObject);
					this.wallWoodLightObstacleFrontList.Add(gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallWoodFrontCount++;
				}
				gameObject = this.wallWoodFrontList[this.wallWoodFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallWoodFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Border)
			{
				if (this.wallBorderFrontIterator >= this.wallBorderFrontCount)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.wallBorderFrontPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallBorderFrontList.Add(gameObject);
					this.wallBorderLightObstacleFrontList.Add(gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallBorderFrontCount++;
				}
				gameObject = this.wallBorderFrontList[this.wallBorderFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallBorderFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Steel)
			{
				if (this.wallSteelFrontIterator >= this.wallSteelFrontCount)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.wallSteelFrontPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallSteelFrontList.Add(gameObject);
					this.wallSteelLightObstacleFrontList.Add(gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallSteelFrontCount++;
				}
				gameObject = this.wallSteelFrontList[this.wallSteelFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallSteelFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Glass)
			{
				if (this.wallGlassFrontIterator >= this.wallGlassFrontCount)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.wallGlassFrontPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallGlassFrontList.Add(gameObject);
					this.wallGlassLightObstacleFrontList.Add(gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallGlassFrontCount++;
				}
				gameObject = this.wallGlassFrontList[this.wallGlassFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallGlassFrontIterator++;
				return gameObject;
			}
			if (this.wallNormalFrontIterator >= this.wallNormalFrontCount)
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.wallNormalFrontPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
				this.wallNormalFrontList.Add(gameObject);
				this.wallNormalLightObstacleFrontList.Add(gameObject.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
				this.wallNormalFrontCount++;
			}
			gameObject = this.wallNormalFrontList[this.wallNormalFrontIterator];
			gameObject.transform.position = myPos;
			gameObject.SetActive(true);
			this.wallNormalFrontIterator++;
			return gameObject;
		}
		else
		{
			GameObject gameObject2;
			if (myWallMaterial == wallMaterialType.None || myWallMaterial == wallMaterialType.Normal)
			{
				if (this.wallNormalIterator >= this.wallNormalCount)
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.wallNormalPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallNormalList.Add(gameObject2);
					this.wallNormalLightObstacleList.Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallNormalCount++;
				}
				gameObject2 = this.wallNormalList[this.wallNormalIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallNormalIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Wood)
			{
				if (this.wallWoodIterator >= this.wallWoodCount)
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.wallWoodPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallWoodList.Add(gameObject2);
					this.wallWoodLightObstacleList.Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallWoodCount++;
				}
				gameObject2 = this.wallWoodList[this.wallWoodIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallWoodIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Border)
			{
				if (this.wallBorderIterator >= this.wallBorderCount)
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.wallBorderPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallBorderList.Add(gameObject2);
					this.wallBorderLightObstacleList.Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallBorderCount++;
				}
				gameObject2 = this.wallBorderList[this.wallBorderIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallBorderIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Steel)
			{
				if (this.wallSteelIterator >= this.wallSteelCount)
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.wallSteelPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallSteelList.Add(gameObject2);
					this.wallSteelLightObstacleList.Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallSteelCount++;
				}
				gameObject2 = this.wallSteelList[this.wallSteelIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallSteelIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Glass)
			{
				if (this.wallGlassIterator >= this.wallGlassCount)
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.wallGlassPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
					this.wallGlassList.Add(gameObject2);
					this.wallGlassLightObstacleList.Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
					this.wallGlassCount++;
				}
				gameObject2 = this.wallGlassList[this.wallGlassIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallGlassIterator++;
				return gameObject2;
			}
			if (this.wallNormalIterator >= this.wallNormalCount)
			{
				gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.wallNormalPrefab, myPos, Quaternion.identity, this.wallsPoolTr);
				this.wallNormalList.Add(gameObject2);
				this.wallNormalLightObstacleList.Add(gameObject2.transform.Find("LightObstacle").GetComponent<SpriteRenderer>());
				this.wallNormalCount++;
			}
			gameObject2 = this.wallNormalList[this.wallNormalIterator];
			gameObject2.transform.position = myPos;
			gameObject2.SetActive(true);
			this.wallNormalIterator++;
			return gameObject2;
		}
	}

	public void ResetPool()
	{
		Vector2 vector = new Vector2(0.641f, 0.44f);
		Vector2 vector2 = new Vector2(0.641f, 0.641f);
		Vector2 vector3 = new Vector2(0f, 0.1f);
		Vector2 zero = Vector2.zero;
		Vector2 vector4 = new Vector2(0f, 0.56f);
		for (int i = 0; i < this.wallNormalFrontIterator; i++)
		{
			this.wallNormalFrontList[i].SetActive(false);
			BoxCollider2D component = this.wallNormalFrontList[i].GetComponent<BoxCollider2D>();
			component.size = vector;
			component.offset = vector3;
			this.wallNormalLightObstacleFrontList[i].sprite = this.LightObstacle;
			this.wallNormalLightObstacleFrontList[i].transform.localPosition = vector4;
			this.wallNormalFrontList[i].layer = 8;
		}
		for (int j = 0; j < this.wallNormalIterator; j++)
		{
			this.wallNormalList[j].SetActive(false);
			BoxCollider2D component2 = this.wallNormalList[j].GetComponent<BoxCollider2D>();
			component2.size = vector2;
			component2.offset = zero;
			this.wallNormalLightObstacleList[j].sprite = this.LightObstacle;
			this.wallNormalLightObstacleList[j].transform.localPosition = vector4;
			this.wallNormalList[j].layer = 8;
		}
		for (int k = 0; k < this.wallBorderFrontIterator; k++)
		{
			this.wallBorderFrontList[k].SetActive(false);
			BoxCollider2D component3 = this.wallBorderFrontList[k].GetComponent<BoxCollider2D>();
			component3.size = vector;
			component3.offset = vector3;
			this.wallBorderLightObstacleFrontList[k].sprite = this.LightObstacle;
			this.wallBorderLightObstacleFrontList[k].transform.localPosition = vector4;
			this.wallBorderFrontList[k].layer = 8;
		}
		for (int l = 0; l < this.wallBorderIterator; l++)
		{
			this.wallBorderList[l].SetActive(false);
			BoxCollider2D component4 = this.wallBorderList[l].GetComponent<BoxCollider2D>();
			component4.size = vector2;
			component4.offset = zero;
			this.wallBorderLightObstacleList[l].sprite = this.LightObstacle;
			this.wallBorderLightObstacleList[l].transform.localPosition = vector4;
			this.wallBorderList[l].layer = 8;
		}
		for (int m = 0; m < this.wallWoodFrontIterator; m++)
		{
			this.wallWoodFrontList[m].SetActive(false);
			BoxCollider2D component5 = this.wallWoodFrontList[m].GetComponent<BoxCollider2D>();
			component5.size = vector;
			component5.offset = vector3;
			this.wallWoodLightObstacleFrontList[m].sprite = this.LightObstacle;
			this.wallWoodLightObstacleFrontList[m].transform.localPosition = vector4;
			this.wallWoodFrontList[m].layer = 8;
		}
		for (int n = 0; n < this.wallWoodIterator; n++)
		{
			this.wallWoodList[n].SetActive(false);
			BoxCollider2D component6 = this.wallWoodList[n].GetComponent<BoxCollider2D>();
			component6.size = vector2;
			component6.offset = zero;
			this.wallWoodLightObstacleList[n].sprite = this.LightObstacle;
			this.wallWoodLightObstacleList[n].transform.localPosition = vector4;
			this.wallWoodList[n].layer = 8;
		}
		for (int num = 0; num < this.wallSteelFrontIterator; num++)
		{
			this.wallSteelFrontList[num].SetActive(false);
			BoxCollider2D component7 = this.wallSteelFrontList[num].GetComponent<BoxCollider2D>();
			component7.size = vector;
			component7.offset = vector3;
			this.wallSteelLightObstacleFrontList[num].sprite = this.LightObstacle;
			this.wallSteelLightObstacleFrontList[num].transform.localPosition = vector4;
			this.wallSteelFrontList[num].layer = 8;
		}
		for (int num2 = 0; num2 < this.wallSteelIterator; num2++)
		{
			this.wallSteelList[num2].SetActive(false);
			BoxCollider2D component8 = this.wallSteelList[num2].GetComponent<BoxCollider2D>();
			component8.size = vector2;
			component8.offset = zero;
			this.wallSteelLightObstacleList[num2].sprite = this.LightObstacle;
			this.wallSteelLightObstacleList[num2].transform.localPosition = vector4;
			this.wallSteelList[num2].layer = 8;
		}
		for (int num3 = 0; num3 < this.wallGlassFrontIterator; num3++)
		{
			this.wallGlassFrontList[num3].SetActive(false);
			BoxCollider2D component9 = this.wallGlassFrontList[num3].GetComponent<BoxCollider2D>();
			component9.size = vector;
			component9.offset = vector3;
			this.wallGlassLightObstacleFrontList[num3].sprite = this.LightObstacle;
			this.wallGlassLightObstacleFrontList[num3].transform.localPosition = vector4;
			this.wallGlassFrontList[num3].layer = 21;
		}
		for (int num4 = 0; num4 < this.wallGlassIterator; num4++)
		{
			this.wallGlassList[num4].SetActive(false);
			BoxCollider2D component10 = this.wallGlassList[num4].GetComponent<BoxCollider2D>();
			component10.size = vector2;
			component10.offset = zero;
			this.wallGlassLightObstacleList[num4].sprite = this.LightObstacle;
			this.wallGlassLightObstacleList[num4].transform.localPosition = vector4;
			this.wallGlassList[num4].layer = 21;
		}
		this.wallNormalFrontIterator = 0;
		this.wallNormalIterator = 0;
		this.wallBorderFrontIterator = 0;
		this.wallBorderIterator = 0;
		this.wallWoodFrontIterator = 0;
		this.wallWoodIterator = 0;
		this.wallSteelFrontIterator = 0;
		this.wallSteelIterator = 0;
		this.wallGlassFrontIterator = 0;
		this.wallGlassIterator = 0;
	}

	public bool CanPoolObject(string objectRealName)
	{
		return objectRealName == "Bars" || objectRealName == "BarbedWire" || objectRealName == "TrashCan" || objectRealName == "Counter" || objectRealName == "LockdownWall" || objectRealName == "Shelf" || objectRealName == "Chair" || objectRealName == "Table" || objectRealName == "TableBig" || objectRealName == "Plant" || objectRealName == "Tree" || objectRealName == "Bush" || objectRealName == "Gravestone" || objectRealName == "Stove" || objectRealName == "Television" || objectRealName == "Bed" || objectRealName == "BarStool" || objectRealName == "Bathtub" || objectRealName == "Lamp" || objectRealName == "Toilet" || objectRealName == "PoolTable" || objectRealName == "SlotMachine" || objectRealName == "ArcadeGame" || objectRealName == "AirConditioner" || objectRealName == "GasVent" || objectRealName == "Refrigerator" || objectRealName == "Door" || objectRealName == "Window" || objectRealName == "AmmoDispenser" || objectRealName == "PawnShopMachine" || objectRealName == "CloneMachine" || objectRealName == "CapsuleMachine" || objectRealName == "LoadoutMachine" || objectRealName == "WasteBasket" || objectRealName == "FlamingBarrel" || objectRealName == "Altar" || objectRealName == "ATMMachine" || objectRealName == "AugmentationBooth" || objectRealName == "Barbecue" || objectRealName == "Bench" || objectRealName == "Billboard" || objectRealName == "Boulder" || objectRealName == "BoulderSmall" || objectRealName == "Fireplace" || objectRealName == "VendorCart" || objectRealName == "SlimeBarrel" || objectRealName == "Mine" || objectRealName == "Generator" || objectRealName == "Generator2" || objectRealName == "BridgeObject" || objectRealName == "Campfire" || objectRealName == "ChestBasic" || objectRealName == "Safe" || objectRealName == "Computer" || objectRealName == "CornStalk" || objectRealName == "Crate" || objectRealName == "DartTrap" || objectRealName == "Elevator" || objectRealName == "EventTriggerFloor" || objectRealName == "ExitPoint" || objectRealName == "ExplodingBarrel" || objectRealName == "Fountain" || objectRealName == "FlameGrate" || objectRealName == "Manhole" || objectRealName == "MovieScreen" || objectRealName == "PoliceBox" || objectRealName == "PowerBox" || objectRealName == "SatelliteDish" || objectRealName == "SecurityBot" || objectRealName == "Sign" || objectRealName == "SlimePuddle" || objectRealName == "Speaker" || objectRealName == "StartingPoint" || objectRealName == "SwitchBasic" || objectRealName == "SwitchFloor" || objectRealName == "Turntables" || objectRealName == "Turret" || objectRealName == "FireSpewer" || objectRealName == "FireHydrant" || objectRealName == "FireballSpitter" || objectRealName == "Tube" || objectRealName == "Pipe" || objectRealName == "Jukebox" || objectRealName == "Turntables" || objectRealName == "Crusher" || objectRealName == "WaterPump" || objectRealName == "LaserEmitter" || objectRealName == "Laser" || objectRealName == "MineCart" || objectRealName == "Train" || objectRealName == "SawBlade" || objectRealName == "Manhole" || objectRealName == "Well" || objectRealName == "TrapDoor" || objectRealName == "KillerPlant" || objectRealName == "SecurityCam" || objectRealName == "Podium";
	}

	public GameObject SpawnObjectReal(string objectRealName, GameObject objectRealPrefab, Vector3 spawnPosition)
	{
		if (this.CanPoolObject(objectRealName))
		{
			ObjectRealPool objectRealPool = null;
			try
			{
				objectRealPool = this.objectRealPoolDic[objectRealName];
			}
			catch
			{
				objectRealPool = new ObjectRealPool();
				this.objectRealPoolDic.Add(objectRealName, objectRealPool);
			}
			bool flag = false;
			ObjectReal objectReal = null;
			GameObject gameObject;
			if (objectRealPool.objectIterator >= objectRealPool.objectCount)
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(objectRealPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
				objectRealPool.objectGoList.Add(gameObject);
				objectReal = gameObject.GetComponent<ObjectReal>();
				objectRealPool.objectRealList.Add(objectReal);
				objectRealPool.objectCount++;
				flag = true;
			}
			gameObject = objectRealPool.objectGoList[objectRealPool.objectIterator];
			gameObject.transform.position = spawnPosition;
			gameObject.SetActive(true);
			if (!flag)
			{
				objectReal = objectRealPool.objectRealList[objectRealPool.objectIterator];
				objectReal.RecycleAwake();
				objectReal.RecycleStart();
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

	public void ResetPoolObjectReal()
	{
		foreach (KeyValuePair<string, ObjectRealPool> keyValuePair in this.objectRealPoolDic)
		{
			ObjectRealPool value = keyValuePair.Value;
			for (int i = 0; i < value.objectIterator; i++)
			{
				value.objectGoList[i].SetActive(false);
				if (value.objectRealList[i].objectInvDatabase != null)
				{
					value.objectRealList[i].objectInvDatabase.RevertAllVars();
				}
				if (value.objectRealList[i].objectSprite != null)
				{
					value.objectRealList[i].objectSprite.RevertAllVars();
				}
				value.objectRealList[i].RevertAllVars();
			}
			value.objectIterator = 0;
		}
	}

	public GameObject SpawnAgent(string agentName, Vector3 spawnPosition)
	{
		bool flag = false;
		GameObject gameObject;
		if (this.agentIterator >= this.agentCount)
		{
			Debug.LogError(string.Concat(new object[] { "INSTANTIATE: ", this.agentIterator, " - ", this.agentCount }));
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
			this.agentListGo.Add(gameObject);
			Agent component = gameObject.GetComponent<Agent>();
			this.agentList.Add(component);
			this.agentCount++;
			flag = true;
		}
		else
		{
			Debug.LogError(string.Concat(new object[] { "RECYCLE: ", this.agentIterator, " - ", this.agentCount }));
		}
		gameObject = this.agentListGo[this.agentIterator];
		gameObject.transform.position = spawnPosition;
		gameObject.SetActive(true);
		if (!flag)
		{
			Agent agent = this.agentList[this.agentIterator];
			agent.NetworkagentName = agentName;
			agent.recyclingAgent = true;
			agent.RecycleAwake();
		}
		this.agentIterator++;
		return gameObject;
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
		this.agentIterator--;
	}

	public void ResetPoolAgent()
	{
		for (int i = 0; i < this.agentIterator; i++)
		{
			this.ResetAgent(this.agentList[i]);
		}
		this.agentIterator = 0;
	}

	public void ResetAgent(Agent myAgent)
	{
		myAgent.gameObject.SetActive(false);
		myAgent.RevertAllVars();
		myAgent.gun.enabled = true;
		myAgent.melee.enabled = true;
		myAgent.bulletsCanPass = false;
		myAgent.meleeCanPass = false;
		myAgent.FindSpeed();
		if (myAgent.fellInHole)
		{
			myAgent.SetOverHole(false);
			myAgent.NetworkfellInHole = false;
			myAgent.agentHitboxScript.PlayWholeBodyAnim("Dead");
		}
		if (myAgent.lightReal != null)
		{
			myAgent.lightReal.tr.localPosition = new Vector3(0f, 0f, 1f);
			myAgent.lightReal.gameObject.SetActive(true);
		}
		myAgent.EnableColliderIfPossible();
		myAgent.spr.GetComponent<BoxCollider2D>().enabled = true;
		myAgent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
		myAgent.agentMouseBox.GetComponent<BoxCollider2D>().enabled = true;
		myAgent.agentSprite.gameObject.SetActive(true);
		myAgent.agentHitboxScript.shadowGO.SetActive(true);
		this.gc.tileInfo.DirtyWalls();
		myAgent.agentHitboxScript.wholeBodyMode = 1;
		myAgent.agentHitboxScript.hasSetup = false;
		myAgent.agentHitboxScript.SetupBodyStrings();
		this.agentIterator--;
	}

	public void SwitchScene()
	{
		base.StartCoroutine(this.SwitchScene2());
	}

	private IEnumerator SwitchScene2()
	{
		yield return SceneManager.UnloadSceneAsync("MainGame");
		yield return SceneManager.LoadSceneAsync("MainGame", LoadSceneMode.Additive);
		yield break;
	}
}
