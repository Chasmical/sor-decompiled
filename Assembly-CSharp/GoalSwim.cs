using System;
using UnityEngine;

[Serializable]
public class GoalSwim : Goal
{
	private Vector3 myPos;

	public GoalSwim()
	{
		this.goalName = "Swim";
		this.goalCode = goalType.Swim;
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
		GoalPathTo goalPathTo = new GoalPathTo();
		goalPathTo.pathToPosition = this.gc.tileInfo.FindWanderLocation(this.agent, true);
		this.myPos = goalPathTo.pathToPosition;
		this.brain.AddSubgoal(this, goalPathTo);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (Vector2.Distance(this.agent.tr.position, this.myPos) <= 0.6f)
		{
			if (this.agent.runBackToPosition || this.agent.goBackToPosition)
			{
				this.agent.SetTraversable("Normal");
			}
			this.agent.SetRunBackToPosition(false);
			this.agent.goBackToPosition = false;
		}
		if (this.agent.pathing == 2)
		{
			this.brain.RemoveAllSubgoals(this);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
