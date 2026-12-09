using System;
using UnityEngine;

[Serializable]
public class GoalJoke : Goal
{
	public GoalJoke()
	{
		this.goalName = "Joke";
		this.goalCode = goalType.Joke;
	}

	public override void Activate()
	{
		base.Activate();
		this.baseGoal = true;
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
			GoalIdle goalIdle = new GoalIdle();
			this.brain.AddSubgoal(this, goalIdle);
		}
		this.agent.needsCurAngle = true;
		this.agent.curAngle = this.agent.tr.eulerAngles.z;
		this.agent.goalDetails.goalTimer = 0f;
		this.agent.goalDetails.goalTimer2 = 0f;
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 0)
		{
			this.agent.agentActive = false;
			if ((float)this.agent.startingAngle != this.agent.curAngle)
			{
				this.agent.movement.RotateToAngleTransform((float)this.agent.startingAngle);
			}
			this.agent.goalDetails.JokeReal();
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.needsCurAngle = false;
	}
}
