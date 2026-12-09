using System;
using UnityEngine;

[Serializable]
public class GoalSleep : Goal
{
	public GoalSleep()
	{
		this.goalName = "Sleep";
		this.goalCode = goalType.Sleep;
	}

	public override void Activate()
	{
		base.Activate();
		if (this.agent.runBackToPosition || this.agent.goBackToPosition)
		{
			this.agent.SetTraversable("IgnoreFireSpewer");
		}
		else
		{
			this.agent.SetTraversable("Normal");
		}
		if (Vector2.Distance(this.agent.tr.position, this.agent.startingPosition) > 0.2f)
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.agent.startingPosition;
			this.brain.AddSubgoal(this, goalPathTo);
		}
		GoalSleepReal goalSleepReal = new GoalSleepReal();
		this.brain.AddSubgoal(this, goalSleepReal);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		if (this.agent.stateIndicator != null && this.agent.stateIndicator.curAnim == "Sleep")
		{
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
		}
	}
}
