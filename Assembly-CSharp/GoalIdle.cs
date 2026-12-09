using System;
using UnityEngine;

[Serializable]
public class GoalIdle : Goal
{
	public GoalIdle()
	{
		this.goalName = "Idle";
		this.goalCode = goalType.Idle;
		this.baseGoal = true;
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
		if (this.agent.prisoner == 0 && this.agent.prisonEscape == 0 && Vector2.Distance(this.agent.tr.position, this.agent.startingPosition) > 0.2f)
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.agent.startingPosition;
			this.brain.AddSubgoal(this, goalPathTo);
		}
		this.agent.needsCurAngle = true;
		this.agent.curAngle = this.agent.tr.eulerAngles.z;
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 0)
		{
			this.agent.agentActive = false;
			if (this.agent.prisoner == 0 && this.agent.prisonEscape == 0 && (float)this.agent.startingAngle != this.agent.curAngle)
			{
				this.agent.movement.RotateToAngleTransform((float)this.agent.startingAngle);
			}
		}
		if (this.gc.justEndedLockdown)
		{
			base.SetGoalState("Completed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.needsCurAngle = false;
	}
}
