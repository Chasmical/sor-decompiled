using System;
using UnityEngine;

[Serializable]
public class GoalWanderInOwnedProperty : Goal
{
	private Vector3 myPos;

	public GoalWanderInOwnedProperty()
	{
		this.goalName = "WanderInOwnedProperty";
		this.goalCode = goalType.WanderInOwnedProperty;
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
		if (this.agent.doingMugging != -1)
		{
			this.agent.relationships.StopMugging();
		}
		GoalPathTo goalPathTo = new GoalPathTo();
		if (this.agent.agentName == "Cop" && !this.agent.retreatedIndoors)
		{
			goalPathTo.pathToPosition = this.gc.tileInfo.FindWanderLocationCop(this.agent, false);
		}
		else
		{
			goalPathTo.pathToPosition = this.gc.tileInfo.FindWanderLocation(this.agent, true, true);
		}
		this.myPos = goalPathTo.pathToPosition;
		this.brain.AddSubgoal(this, goalPathTo);
		GoalPause goalPause = new GoalPause();
		goalPause.pauseTime = global::UnityEngine.Random.Range(1f, 1.5f);
		this.brain.AddSubgoal(this, goalPause);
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
