using System;
using UnityEngine;

[Serializable]
public class GoalPathToObject : Goal
{
	public PlayfieldObject pathToObject;

	public GoalPathToObject()
	{
		this.goalName = "PathToObject";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetFinalDestPosition(this.pathToObject.curPosition);
		this.agent.SetFinalDestObject(this.pathToObject);
		this.agent.pathing = 1;
	}

	public override void Process()
	{
		base.Process();
		this.agent.SetFinalDestPosition(this.pathToObject.curPosition);
		this.agent.SetFinalDestObject(this.pathToObject);
		if (this.agent.pathing != 2)
		{
			this.agent.pathing = 1;
		}
		if (this.pathToObject != null)
		{
			if (Vector2.Distance(this.agent.tr.position, this.pathToObject.tr.position) <= 0.96f)
			{
				base.SetGoalState("Completed");
				return;
			}
			if (this.agent.pathing == 2)
			{
				base.SetGoalState("Failed");
				return;
			}
		}
		else
		{
			base.SetGoalState("Completed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
	}
}
