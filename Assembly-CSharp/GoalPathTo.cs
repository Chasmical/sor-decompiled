using System;
using UnityEngine;

[Serializable]
public class GoalPathTo : Goal
{
	public Vector3 pathToPosition;

	public GoalPathTo()
	{
		this.goalName = "PathTo";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetFinalDestPosition(this.pathToPosition);
		this.agent.SetFinalDestObject(null);
		this.agent.pathing = 1;
	}

	public override void Process()
	{
		base.Process();
		if (this.agent.pathing != 2)
		{
			this.agent.pathing = 1;
		}
		if (Vector2.Distance(this.agent.tr.position, this.pathToPosition) <= 0.72f)
		{
			base.SetGoalState("Completed");
			if (this.agent.wanderFarDest != Vector3.zero && Vector2.Distance(this.agent.tr.position, this.agent.wanderFarDest) <= 0.72f)
			{
				this.agent.wanderFarDest = Vector3.zero;
				return;
			}
		}
		else if (this.agent.pathing == 2)
		{
			base.SetGoalState("Failed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
		this.agent.investigatingCrime = false;
	}
}
