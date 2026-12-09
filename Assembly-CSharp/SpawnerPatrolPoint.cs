using System;
using System.Collections;
using UnityEngine;

public class SpawnerPatrolPoint : Spawner
{
	public int patrolNum;

	public int pointNum;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "PatrolPoint";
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

	public override void spawn(string unused)
	{
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.7f);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.loadLevel.patrolPointPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		PatrolPoint component = gameObject.GetComponent<PatrolPoint>();
		gameObject.name = "PatrolPoint (" + component.UID + ")";
		component.patrolNum = this.patrolNum;
		component.pointNum = this.pointNum;
		component.NetworkstartingChunk = this.startingChunk;
		component.scenarioChoice = this.scenarioChoice;
		component.NetworkstartingPosition = base.transform.position;
		component.transform.parent = this.gc.patrolPointsNest.transform;
		this.spawned = true;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
