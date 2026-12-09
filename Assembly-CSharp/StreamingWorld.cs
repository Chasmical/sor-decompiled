using System;
using UnityEngine;

public class StreamingWorld : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	private float timeToSpawn;

	private bool didSpawn;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = GameResources.gameResources;
		this.timeToSpawn = 3f;
	}

	private void Update()
	{
		this.timeToSpawn -= Time.deltaTime;
		if (this.timeToSpawn <= 0f)
		{
			this.timeToSpawn = 1f;
			if (!this.didSpawn)
			{
				Vector3 vector = new Vector3((float)global::UnityEngine.Random.Range(0, 60), (float)global::UnityEngine.Random.Range(0, 60));
				this.gc.poolsScene.SpawnObjectReal("Tree", this.gr.objectPrefabDic["Tree"], vector);
				this.didSpawn = true;
			}
			else
			{
				GameObject.Find("Tree(Clone)").transform.position = new Vector3((float)global::UnityEngine.Random.Range(0, 60), (float)global::UnityEngine.Random.Range(0, 60));
			}
		}
	}
}
