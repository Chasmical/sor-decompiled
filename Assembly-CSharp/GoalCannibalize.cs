using System;
using UnityEngine;

[Serializable]
public class GoalCannibalize : Goal
{
	public Agent cannibalizingTarget;

	public float attemptedCannibalizeTime;

	public GoalCannibalize()
	{
		this.goalName = "Cannibalize";
		this.goalCode = goalType.Cannibalize;
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("AttackFlee");
		if (Vector2.Distance(this.agent.tr.position, this.cannibalizingTarget.curPosition) > 0.64f)
		{
			GoalPathToAgent goalPathToAgent = new GoalPathToAgent();
			goalPathToAgent.pathToAgent = this.cannibalizingTarget;
			this.brain.AddSubgoal(this, goalPathToAgent);
			GoalCannibalizeReal goalCannibalizeReal = new GoalCannibalizeReal();
			this.brain.AddSubgoal(this, goalCannibalizeReal);
		}
		this.agent.needsCurAngle = true;
		this.agent.curAngle = this.agent.tr.eulerAngles.z;
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		Vector3 position = this.agent.tr.position;
		Vector3 position2 = this.cannibalizingTarget.tr.position;
		if (this.cannibalizingTarget.disappeared)
		{
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		}
		if (this.agent.pathing == 1)
		{
			float num = Vector2.Distance(this.agent.tr.position, this.cannibalizingTarget.tr.position);
			if (num <= 0.8f && this.agent.movement.HasLOSPositionNormal(this.cannibalizingTarget.tr.position))
			{
				this.brain.TerminateSubgoalType(this, "PathToAgent");
				this.brain.RemoveSubgoalType(this, "PathToAgent");
				this.agent.movement.RotateToAgent(this.cannibalizingTarget);
			}
		}
		if (!this.agent.currentlyCannibalizing)
		{
			this.attemptedCannibalizeTime += 1f;
			if (this.attemptedCannibalizeTime >= 50f)
			{
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		this.agent.needsCurAngle = false;
	}
}
