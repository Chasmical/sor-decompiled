using System;
using UnityEngine;

[Serializable]
public class GoalSearch : Goal
{
	public PlayfieldObject searchObject;

	public string searchType;

	public GoalSearch()
	{
		this.goalName = "Search";
	}

	public override void Activate()
	{
		base.Activate();
		GoalPathTo goalPathTo = new GoalPathTo();
		if (this.searchType != "Whodunit")
		{
			goalPathTo.pathToPosition = this.gc.tileInfo.FindSearchLocation(this.agent, (Agent)this.searchObject);
			this.brain.AddSubgoal(this, goalPathTo);
		}
		GoalPathTo goalPathTo2 = new GoalPathTo();
		int num = 0;
		do
		{
			goalPathTo2.pathToPosition = this.gc.tileInfo.FindWanderLocation(this.agent, false);
			num++;
		}
		while (Vector2.Distance(goalPathTo2.pathToPosition, goalPathTo.pathToPosition) < 6f && num < 2);
		this.brain.AddSubgoal(this, goalPathTo2);
		GoalPathTo goalPathTo3 = new GoalPathTo();
		num = 0;
		do
		{
			goalPathTo3.pathToPosition = this.gc.tileInfo.FindWanderLocation(this.agent, false);
			num++;
		}
		while (Vector2.Distance(goalPathTo3.pathToPosition, goalPathTo.pathToPosition) < 6f && Vector2.Distance(goalPathTo3.pathToPosition, goalPathTo2.pathToPosition) < 6f && num < 2);
		this.brain.AddSubgoal(this, goalPathTo3);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 1)
		{
			if (this.searchObject.CompareTag("Agent"))
			{
				if (this.agent.relationships.GetRelationship(this.searchObject.playfieldObjectAgent).HasLOS(""))
				{
					this.brain.TerminateSubgoalType(this.parentGoal, "Search");
					this.brain.RemoveSubgoalType(this.parentGoal, "Search");
					return;
				}
			}
			else if (this.agent.movement.HasLOSObjectNormal(this.searchObject))
			{
				this.brain.TerminateSubgoalType(this.parentGoal, "Search");
				this.brain.RemoveSubgoalType(this.parentGoal, "Search");
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
