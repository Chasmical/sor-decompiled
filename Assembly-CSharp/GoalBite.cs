using System;
using UnityEngine;

[Serializable]
public class GoalBite : Goal
{
	public Agent bitingTarget;

	public GoalBite()
	{
		this.goalName = "Bite";
		this.goalCode = goalType.Bite;
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("AttackFlee");
		if (Vector2.Distance(this.agent.tr.position, this.bitingTarget.curPosition) > 0.64f)
		{
			GoalPathToAgent goalPathToAgent = new GoalPathToAgent();
			goalPathToAgent.pathToAgent = this.bitingTarget;
			this.brain.AddSubgoal(this, goalPathToAgent);
			GoalBiteReal goalBiteReal = new GoalBiteReal();
			this.brain.AddSubgoal(this, goalBiteReal);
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
		Vector3 position2 = this.bitingTarget.tr.position;
		if (this.bitingTarget.dead || this.bitingTarget.disappeared)
		{
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		}
		if (this.agent.pathing == 1)
		{
			float num = Vector2.Distance(this.agent.tr.position, this.bitingTarget.tr.position);
			if (num <= 0.8f && this.agent.movement.HasLOSPositionNormal(this.bitingTarget.tr.position))
			{
				this.brain.TerminateSubgoalType(this, "PathToAgent");
				this.brain.RemoveSubgoalType(this, "PathToAgent");
				this.agent.movement.RotateToAgent(this.bitingTarget);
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
