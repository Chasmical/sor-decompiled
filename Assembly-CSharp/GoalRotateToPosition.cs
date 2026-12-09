using System;
using UnityEngine;

[Serializable]
public class GoalRotateToPosition : Goal
{
	public Vector3 pos;

	public GoalRotateToPosition()
	{
		this.goalName = "RotateToPosition";
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
		this.agent.turning = true;
		this.agent.movement.RotateToPosition(this.pos);
		base.SetGoalState("Completed");
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.turning = false;
	}
}
