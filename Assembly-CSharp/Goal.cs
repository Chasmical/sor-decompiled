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

	public bool baseGoal;

	public List<Goal> SubGoals = new List<Goal>();

	public Goal parentGoal;

	public virtual void Activate()
	{
		this.goalState = "Active";
	}

	public virtual void Process()
	{
		this.brain.ActivateIfInactive(this);
	}

	public virtual void Terminate()
	{
	}
}
