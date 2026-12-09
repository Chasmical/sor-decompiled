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
		if (this.cleaningObject.isAgent)
		{
			if (!this.cleaningObject.playfieldObjectAgent.warZoneAgent)
			{
				this.cleaningObject.playfieldObjectAgent.statusEffects.Disappear();
			}
			else
			{
				this.cleaningObject.DestroyMe();
			}
		}
		else
		{
			this.cleaningObject.DestroyMe();
		}
		base.SetGoalState("Completed");
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
