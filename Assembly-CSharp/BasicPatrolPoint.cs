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

	public void Spawn(SpawnerBasic spawner, string unused, Vector2 myPos, Vector2 myScale, Chunk startingChunkReal)
	{
		if (!this.gc.serverPlayer)
		{
			spawner.spawned = true;
			return;
		}
		if (this.gc.streamingWorld)
		{
			myPos = new Vector2(myPos.x - 0.64f, myPos.y - 0.64f);
		}
		Vector3 vector = new Vector3(myPos.x, myPos.y, -0.7f);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.loadLevel.patrolPointPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.patrolPointsNest.transform);
		PatrolPoint component = gameObject.GetComponent<PatrolPoint>();
		gameObject.name = "PatrolPoint (" + component.UID.ToString() + ")";
		component.patrolNum = spawner.patrolNum;
		component.pointNum = spawner.pointNum;
		component.startingChunk = spawner.startingChunk;
		component.scenarioChoice = spawner.scenarioChoice;
		component.startingPosition = myPos;
		spawner.spawned = true;
	}
}
