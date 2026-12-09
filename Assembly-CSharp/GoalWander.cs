using System;
using UnityEngine;

[Serializable]
public class GoalWander : Goal
{
	private Vector3 myPos;

	public GoalWander()
	{
		this.goalName = "Wander";
		this.goalCode = goalType.Wander;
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
		if ((this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "CopBot" || this.agent.agentName == "RobotPlayer") && !this.agent.retreatedIndoors)
		{
			if (this.agent.guardingSomething)
			{
				goalPathTo.pathToPosition = this.gc.tileInfo.FindWanderLocationCop(this.agent, true);
				if (goalPathTo.pathToPosition.x == this.agent.curPosition.x && goalPathTo.pathToPosition.y == this.agent.curPosition.y)
				{
					goalPathTo.pathToPosition = this.gc.tileInfo.FindWanderLocationCop(this.agent, false);
				}
			}
			else
			{
				goalPathTo.pathToPosition = this.gc.tileInfo.FindWanderLocationCop(this.agent, false);
			}
		}
		else
		{
			goalPathTo.pathToPosition = this.gc.tileInfo.FindWanderLocation(this.agent, false);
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
		if (this.agent.pathing == 2 || this.gc.wanderersNeedRepath)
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
