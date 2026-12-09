using System;
using UnityEngine;

[Serializable]
public class GoalPathToAgent : Goal
{
	public Agent pathToAgent;

	public GoalPathToAgent()
	{
		this.goalName = "PathToAgent";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.finalDestPosition = this.pathToAgent.tr.position;
		this.agent.finalDestObject = this.pathToAgent;
		this.agent.pathing = 1;
	}

	public override void Process()
	{
		base.Process();
		this.agent.finalDestPosition = this.pathToAgent.tr.position;
		this.agent.finalDestObject = this.pathToAgent;
		if (this.agent.pathing != 2)
		{
			this.agent.pathing = 1;
		}
		if (Vector2.Distance(this.agent.tr.position, this.pathToAgent.tr.position) <= 0.32f)
		{
			base.SetGoalState("Completed");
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
	}
}
