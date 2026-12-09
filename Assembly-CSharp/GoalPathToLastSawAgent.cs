using System;
using UnityEngine;

[Serializable]
public class GoalPathToLastSawAgent : Goal
{
	public Agent pathToAgent;

	private Relationship rel;

	public GoalPathToLastSawAgent()
	{
		this.goalName = "PathToLastSawAgent";
	}

	public override void Activate()
	{
		base.Activate();
		this.rel = this.agent.relationships.RelList2[this.pathToAgent.agentID];
		this.agent.SetFinalDestPosition(this.rel.lastSawPosition);
		this.agent.pathing = 1;
	}

	public override void Process()
	{
		base.Process();
		try
		{
			this.agent.SetFinalDestPosition(this.rel.lastSawPosition);
		}
		catch
		{
			this.rel.lastSawPosition = this.pathToAgent.tr.position;
			this.agent.SetFinalDestPosition(this.rel.lastSawPosition);
		}
		if (this.agent.pathing != 2)
		{
			this.agent.pathing = 1;
		}
		if (Vector2.Distance(this.agent.tr.position, this.rel.lastSawPosition) <= 0.96f)
		{
			base.SetGoalState("Completed");
		}
		else if (this.agent.pathing == 2)
		{
			base.SetGoalState("Failed");
		}
		if (this.agent.pathing == 1 && this.rel.HasLOS(string.Empty))
		{
			this.brain.TerminateSubgoalType(this.parentGoal, "PathToLastSawAgent");
			this.brain.RemoveSubgoalType(this.parentGoal, "PathToLastSawAgent");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
	}
}
