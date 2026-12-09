using System;
using UnityEngine;

[Serializable]
public class GoalRobotClean : Goal
{
	public PlayfieldObject cleaningObject;

	public GoalRobotClean()
	{
		this.goalName = "RobotClean";
		this.goalCode = goalType.RobotClean;
	}

	public override void Activate()
	{
		base.Activate();
		if (this.cleaningObject != null)
		{
			this.agent.SetTraversable("TraverseAll");
			GoalPathToObject goalPathToObject = new GoalPathToObject();
			goalPathToObject.pathToObject = this.cleaningObject;
			this.brain.AddSubgoal(this, goalPathToObject);
			GoalRobotCleanObject goalRobotCleanObject = new GoalRobotCleanObject();
			goalRobotCleanObject.cleaningObject = this.cleaningObject;
			this.brain.AddSubgoal(this, goalRobotCleanObject);
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.cleaningObject != null)
		{
			if (this.agent.pathing == 1)
			{
				float num = Vector2.Distance(this.agent.tr.position, this.cleaningObject.tr.position);
				if (num <= 1.28f)
				{
					this.brain.TerminateSubgoalType(this, "PathToObject");
					this.brain.RemoveSubgoalType(this, "PathToObject");
				}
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
		this.brain.RemoveAllSubgoals(this);
		this.cleaningObject = null;
		this.agent.mostRecentCleaningFocus = null;
	}
}
