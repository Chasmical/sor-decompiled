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

	public Dictionary<string, List<GameObject>> objectRealsPool = new Dictionary<string, List<GameObject>>();

	public bool poolLoaded;

	private Transform tr;

	private Transform wallsPoolTr;

	private Transform objectRealsPoolTr;

	private void Awake()
	{
		Debug.LogError("FIRST AWAKE");
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		if (this.gc.loadPoolsScene)
		{
			if (PoolsScene.poolsScene != this && PoolsScene.poolsScene != null)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				Debug.LogError("AWAKE");
				PoolsScene.poolsScene = this;
				this.tr = base.transform;
				this.wallsPoolTr = this.tr.Find("WallsPool").transform;
				this.objectRealsPoolTr = this.tr.Find("ObjectRealsPool").transform;
				base.StartCoroutine(this.DoInstantiate());
			}
		}
	}

	private IEnumerator DoInstantiate()
	{
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		int countInThisFrame = 0;
		Vector3 spawnPosition = new Vector3(-100f, -100f, 0f);
		for (int i = 0; i < 1500; i++)
		{
			this.wallBorderList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallBorderPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallBorderFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallBorderFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallBorderList[i].SetActive(false);
			this.wallBorderFrontList[i].SetActive(false);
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
		for (int j = 0; j < 1000; j++)
		{
			this.wallNormalList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallNormalPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallNormalFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallNormalFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallNormalList[j].SetActive(false);
			this.wallNormalFrontList[j].SetActive(false);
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
		for (int k = 0; k < 500; k++)
		{
			this.wallWoodList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallWoodPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallWoodFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallWoodFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallSteelList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallSteelPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallSteelFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallSteelFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallGlassList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallGlassPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallGlassFrontList.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.wallGlassFrontPrefab, spawnPosition, Quaternion.identity, this.wallsPoolTr));
			this.wallWoodList[k].SetActive(false);
			this.wallWoodFrontList[k].SetActive(false);
			this.wallSteelList[k].SetActive(false);
			this.wallSteelFrontList[k].SetActive(false);
			this.wallGlassList[k].SetActive(false);
			this.wallGlassFrontList[k].SetActive(false);
			countInThisFrame++;
			float currentTime3 = Time.realtimeSinceStartup;
			if (currentTime3 - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
				countInThisFrame = 0;
			}
		}
		List<GameObject> myList = new List<GameObject>();
		for (int l = 0; l < 20; l++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gr.objectPrefabList[9], spawnPosition, Quaternion.identity, this.objectRealsPoolTr);
			myList.Add(gameObject);
			gameObject.SetActive(false);
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			this.gc.objectRealDic.Remove(component.objectRealID);
			this.gc.objectRealList.Remove(component);
			this.gc.objectRealListWithDestroyed.Remove(component);
		}
		this.objectRealsPool.Add("Bars", myList);
		this.poolLoaded = true;
		yield break;
	}

	public GameObject SpawnWall(bool isFront, wallMaterialType myWallMaterial, Vector3 myPos)
	{
		if (isFront)
		{
			GameObject gameObject;
			if (myWallMaterial == wallMaterialType.None)
			{
				gameObject = this.wallNormalFrontList[this.wallNormalFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallNormalFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Normal)
			{
				gameObject = this.wallNormalFrontList[this.wallNormalFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallNormalFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Wood)
			{
				gameObject = this.wallWoodFrontList[this.wallWoodFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallWoodFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Border)
			{
				gameObject = this.wallBorderFrontList[this.wallBorderFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallBorderFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Steel)
			{
				gameObject = this.wallSteelFrontList[this.wallSteelFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallSteelFrontIterator++;
				return gameObject;
			}
			if (myWallMaterial == wallMaterialType.Glass)
			{
				gameObject = this.wallGlassFrontList[this.wallGlassFrontIterator];
				gameObject.transform.position = myPos;
				gameObject.SetActive(true);
				this.wallGlassFrontIterator++;
				return gameObject;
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
			if (myWallMaterial == wallMaterialType.None)
			{
				gameObject2 = this.wallNormalList[this.wallNormalIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallNormalIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Normal)
			{
				gameObject2 = this.wallNormalList[this.wallNormalIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallNormalIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Wood)
			{
				gameObject2 = this.wallWoodList[this.wallWoodIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallWoodIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Border)
			{
				gameObject2 = this.wallBorderList[this.wallBorderIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallBorderIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Steel)
			{
				gameObject2 = this.wallSteelList[this.wallSteelIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallSteelIterator++;
				return gameObject2;
			}
			if (myWallMaterial == wallMaterialType.Glass)
			{
				gameObject2 = this.wallGlassList[this.wallGlassIterator];
				gameObject2.transform.position = myPos;
				gameObject2.SetActive(true);
				this.wallGlassIterator++;
				return gameObject2;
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
		for (int i = 0; i < 1500; i++)
		{
			this.wallBorderList[i].SetActive(false);
			this.wallBorderFrontList[i].SetActive(false);
		}
		for (int j = 0; j < 1000; j++)
		{
			this.wallNormalList[j].SetActive(false);
			this.wallNormalFrontList[j].SetActive(false);
		}
		for (int k = 0; k < 500; k++)
		{
			this.wallWoodList[k].SetActive(false);
			this.wallWoodFrontList[k].SetActive(false);
			this.wallSteelList[k].SetActive(false);
			this.wallSteelFrontList[k].SetActive(false);
			this.wallGlassList[k].SetActive(false);
			this.wallGlassFrontList[k].SetActive(false);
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
