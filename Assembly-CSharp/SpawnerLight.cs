using System;
using System.Collections;
using UnityEngine;

public class SpawnerLight : Spawner
{
	public int lightSize;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Light";
		if (!this.gc.serverPlayer)
		{
			this.spawned = true;
			base.StartCoroutine(this.WaitToDestroy());
		}
	}

	private IEnumerator WaitToDestroy()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	public override void spawn(string lightRealName)
	{
		Chunk chunk = base.transform.parent.GetComponent<Chunk>();
		if (chunk == null)
		{
			chunk = base.transform.parent.transform.parent.GetComponent<Chunk>();
		}
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.5f);
		bool flag = false;
		if (flag)
		{
			this.objectRealPrefab = this.gr.objectPrefabDic["LightObject"];
			GameObject gameObject = this.gc.poolsScene.SpawnObjectReal("LightObject", this.objectRealPrefab, vector);
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			gameObject.name = "LightObject (" + component.UID + ")";
			component.objectName = "LightObject";
			component.startingChunk = this.startingChunk;
			component.startingChunkReal = chunk;
			component.GetComponent<LightObject>().lightColor = lightRealName;
			component.GetComponent<LightObject>().lightSize = this.lightSize;
		}
		else if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2Prefab, vector, Quaternion.Euler(0f, 0f, 0f));
			LightReal component2 = gameObject2.GetComponent<LightReal>();
			this.gc.spawnerMain.SetLightRealDetails(component2, gameObject2, this.startingChunk, chunk, this.lightSize, lightRealName);
		}
		if (this.gc.multiplayerMode)
		{
		}
		this.spawned = true;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
