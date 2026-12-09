using System;
using UnityEngine;

[Serializable]
public class GoalLockpickDoorReal : Goal
{
	public GoalLockpickDoorReal()
	{
		this.goalName = "LockpickDoorReal";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.goalDetails.goalTimer = 0f;
		this.agent.goalDetails.goalTimer2 = 0f;
	}

	public override void Process()
	{
		base.Process();
		this.agent.goalDetails.LockpickDoorReal();
		if (Vector2.Distance(this.agent.curPosition, this.agent.assignedPos) > 0.92f)
		{
			this.gc.audioHandler.StopOnClients(this.agent, "Operating");
			this.agent.NetworkisOperating = false;
			base.SetGoalState("Failed");
		}
		else if (this.agent.goalDetails.goalTimer <= 0f)
		{
			base.SetGoalState("Completed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.gc.audioHandler.StopOnClients(this.agent, "Operating");
		this.agent.NetworkisOperating = false;
	}
}
