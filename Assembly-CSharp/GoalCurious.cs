using System;
using UnityEngine;

[Serializable]
public class GoalCurious : Goal
{
	public Vector3 curiousPosition;

	public GoalCurious()
	{
		this.goalName = "Curious";
	}

	public override void Activate()
	{
		base.Activate();
		GoalPathTo goalPathTo = new GoalPathTo();
		goalPathTo.pathToPosition = this.curiousPosition;
		this.brain.AddSubgoal(this, goalPathTo);
		GoalRotateToPosition goalRotateToPosition = new GoalRotateToPosition();
		goalRotateToPosition.pos = this.curiousPosition;
		this.brain.AddSubgoal(this, goalRotateToPosition);
		GoalPause goalPause = new GoalPause();
		goalPause.pauseTime = global::UnityEngine.Random.Range(0.5f, 1.5f);
		this.brain.AddSubgoal(this, goalPause);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 1)
		{
			float num = Vector2.Distance(this.agent.tr.position, this.curiousPosition);
			if (num <= 1f && this.agent.movement.HasLOSPositionNormal(this.curiousPosition))
			{
				this.brain.TerminateSubgoalType(this, "PathTo");
				this.brain.RemoveSubgoalType(this, "PathTo");
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathfindingAI.DoMustChangeDirection();
		this.brain.RemoveAllSubgoals(this);
	}
}
