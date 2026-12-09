using System;
using System.Collections.Generic;

[Serializable]
public class Goal
{
	public GameController gc;

	public Agent agent;

	public Brain brain;

	public string goalName;

	public string goalState = "Inactive";

	public goalType goalCode;

	public goalStatus goalStateCode;

	public bool baseGoal;

	public List<Goal> SubGoals = new List<Goal>();

	public Goal parentGoal;

	public virtual void Activate()
	{
		this.goalState = "Active";
		this.goalStateCode = goalStatus.Active;
	}

	public virtual void Process()
	{
		this.brain.ActivateIfInactive(this);
	}

	public virtual void Terminate()
	{
	}

	public void SetGoalState(string myGoalState)
	{
		this.goalState = myGoalState;
		string text = this.goalState;
		if (text != null)
		{
			if (text == "Inactive")
			{
				this.goalStateCode = goalStatus.Inactive;
				return;
			}
			if (text == "Active")
			{
				this.goalStateCode = goalStatus.Active;
				return;
			}
			if (text == "Completed")
			{
				this.goalStateCode = goalStatus.Completed;
				return;
			}
			if (!(text == "Failed"))
			{
				return;
			}
			this.goalStateCode = goalStatus.Failed;
		}
	}
}
