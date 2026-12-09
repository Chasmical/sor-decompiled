using System;

[Serializable]
public class GoalFlee : Goal
{
	public Agent fleeingAgent;

	public GoalFlee()
	{
		this.goalName = "Flee";
	}

	public override void Activate()
	{
		base.Activate();
		bool flag = false;
		string empty = string.Empty;
		this.agent.inFleeCombat = true;
		this.agent.opponent = this.fleeingAgent;
		if (!flag)
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.gc.tileInfo.FindFleeAgentLocation(this.agent, this.fleeingAgent);
			this.brain.AddSubgoal(this, goalPathTo);
			GoalRotate180 goalRotate = new GoalRotate180();
			this.brain.AddSubgoal(this, goalRotate);
		}
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Flee");
		this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, "Flee", this.fleeingAgent);
		this.agent.SetTraversable("AttackFlee");
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		string empty = string.Empty;
		this.agent.inFleeCombat = true;
		this.agent.opponent = this.fleeingAgent;
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.SetTraversable("Normal");
		this.agent.inFleeCombat = false;
		this.agent.opponent = null;
	}
}
