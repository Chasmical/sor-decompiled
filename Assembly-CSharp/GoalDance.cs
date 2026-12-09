using System;
using UnityEngine;

[Serializable]
public class GoalDance : Goal
{
	public GoalDance()
	{
		this.goalName = "Dance";
		this.goalCode = goalType.Dance;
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
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 0 && !this.agent.jumped)
		{
			this.agent.agentActive = false;
			if (this.agent.curAngle != 270f)
			{
				this.agent.movement.RotateToAngleTransform(270f);
			}
			if (!this.agent.dancing)
			{
				this.agent.dancing = true;
				return;
			}
		}
		else if (this.agent.dancing)
		{
			this.agent.dancing = false;
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.needsCurAngle = false;
		if (!this.agent.dead && this.agent.dancing)
		{
			this.agent.dancing = false;
		}
	}
}
