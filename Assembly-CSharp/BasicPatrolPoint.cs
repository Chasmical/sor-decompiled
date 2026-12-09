using System;
using UnityEngine;

public class BasicPatrolPoint : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	public RandomSelection rnd;

	public GameObject chunkPrefab;

	public LoadLevel loadLevel;

	public TileInfo tileInfo;

	public tk2dTileMap tilemapWalls;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
	}

	public void Spawn(SpawnerBasic spawner, string unused, Vector2 myPos, Vector2 myScale)
	{
		if (!this.gc.serverPlayer)
		{
			spawner.spawned = true;
			return;
		}
		Vector3 vector = new Vector3(myPos.x, myPos.y, -0.7f);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.loadLevel.patrolPointPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.patrolPointsNest.transform);
		PatrolPoint component = gameObject.GetComponent<PatrolPoint>();
		gameObject.name = "PatrolPoint (" + component.UID + ")";
		component.patrolNum = spawner.patrolNum;
		component.pointNum = spawner.pointNum;
		component.NetworkstartingChunk = spawner.startingChunk;
		component.scenarioChoice = spawner.scenarioChoice;
		component.NetworkstartingPosition = myPos;
		spawner.spawned = true;
	}
}
