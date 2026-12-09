using System;
using UnityEngine;

[Serializable]
public class GoalInvestigate : Goal
{
	public Vector3 investigatePosition;

	public GoalInvestigate()
	{
		this.goalName = "Investigate";
	}

	public override void Activate()
	{
		base.Activate();
		if (this.agent.investigation == 1)
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.investigatePosition;
			this.brain.AddSubgoal(this, goalPathTo);
			GoalRotateToPosition goalRotateToPosition = new GoalRotateToPosition();
			goalRotateToPosition.pos = this.investigatePosition;
			this.brain.AddSubgoal(this, goalRotateToPosition);
			GoalPause goalPause = new GoalPause();
			goalPause.pauseTime = global::UnityEngine.Random.Range(0.5f, 1.5f);
			this.brain.AddSubgoal(this, goalPause);
		}
		GoalPathTo goalPathTo2 = new GoalPathTo();
		goalPathTo2.pathToPosition = this.agent.startingPosition;
		this.brain.AddSubgoal(this, goalPathTo2);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 1 && this.agent.investigation == 1)
		{
			float num = Vector2.Distance(this.agent.tr.position, this.investigatePosition);
			if (num <= 1f && this.agent.movement.HasLOSPositionNormal(this.investigatePosition))
			{
				this.brain.TerminateSubgoalType(this, "PathTo");
				this.brain.RemoveSubgoalType(this, "PathTo");
				this.agent.investigation = 2;
			}
		}
		if (this.agent.investigationTarget != null && this.agent.investigation == 1 && this.agent.investigationTarget.dead && this.agent.relationships.RelDic[this.agent.investigationTarget.UID].HasLOS(string.Empty) && this.agent.movement.InVisionBounds(this.agent.investigationTarget))
		{
			this.brain.TerminateSubgoalType(this, "PathTo");
			this.brain.RemoveSubgoalType(this, "PathTo");
			this.agent.investigation = 2;
		}
		if (this.agent.investigation == 2 && Vector2.Distance(this.agent.tr.position, this.agent.startingPosition) <= 1f)
		{
			this.agent.investigation = 3;
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
