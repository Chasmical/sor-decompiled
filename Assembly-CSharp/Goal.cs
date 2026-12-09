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
			if (!(text == "Inactive"))
			{
				if (!(text == "Active"))
				{
					if (!(text == "Completed"))
					{
						if (text == "Failed")
						{
							this.goalStateCode = goalStatus.Failed;
						}
					}
					else
					{
						this.goalStateCode = goalStatus.Completed;
					}
				}
				else
				{
					this.goalStateCode = goalStatus.Active;
				}
			}
			else
			{
				this.goalStateCode = goalStatus.Inactive;
			}
		}
	}
}
