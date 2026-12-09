using System;

[Serializable]
public class GoalRobotCleanObject : Goal
{
	public PlayfieldObject cleaningObject;

	public GoalRobotCleanObject()
	{
		this.goalName = "RobotCleanObject";
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
		this.agent.timeSinceCleaned = 0f;
		this.agent.melee.Attack(this.cleaningObject);
		this.gc.spawnerMain.SpawnParticleEffect("WallDestroyed", this.cleaningObject.tr.position, 0f);
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.CallRpcSpawnParticleEffect("WallDestroyed", this.cleaningObject.tr.position);
		}
		this.cleaningObject.DestroyMe();
		base.SetGoalState("Completed");
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
