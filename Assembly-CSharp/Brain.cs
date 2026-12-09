using System;
using System.Collections.Generic;
using UnityEngine;

public class Brain : MonoBehaviour
{
	private GameController gc;

	private Agent agent;

	public List<Goal> Goals = new List<Goal>();

	public bool active;

	public void RevertAllVars()
	{
		this.Goals.Clear();
		this.active = false;
		base.StopAllCoroutines();
		base.CancelInvoke();
	}

	private void Start()
	{
		Goal goal = new Goal();
		goal.goalName = "InitialGoal";
		goal.goalCode = goalType.InitialGoal;
		goal.brain = this;
		this.Goals.Add(goal);
	}

	public void RecycleStart()
	{
		this.Start();
	}

	public void ProcessSubgoals(Goal goal)
	{
		if (goal.SubGoals.Count != 0)
		{
			if (goal.SubGoals[0].goalStateCode == goalStatus.Failed || goal.SubGoals[0].goalStateCode == goalStatus.Completed)
			{
				goal.SubGoals[0].Terminate();
				this.RemoveSubgoal(goal, goal.SubGoals[0]);
			}
			if (goal.SubGoals.Count > 0)
			{
				goal.SubGoals[0].Process();
			}
		}
		if (goal.SubGoals.Count == 0 && !goal.baseGoal)
		{
			if (goal.parentGoal == null)
			{
			}
			goal.goalState = "Completed";
			goal.goalStateCode = goalStatus.Completed;
		}
		else
		{
			goal.goalState = "Active";
			goal.goalStateCode = goalStatus.Active;
		}
	}

	public void AddSubgoal(Goal goal, Goal subGoal)
	{
		goal.SubGoals.Add(subGoal);
		subGoal.goalState = "Inactive";
		subGoal.goalStateCode = goalStatus.Inactive;
		subGoal.parentGoal = goal;
		subGoal.gc = goal.gc;
		subGoal.agent = goal.agent;
		subGoal.brain = goal.brain;
	}

	public void RemoveSubgoal(Goal goal, Goal subGoal)
	{
		goal.SubGoals.Remove(subGoal);
	}

	public void RemoveSubgoalType(Goal goal, string type)
	{
		for (int i = 0; i < goal.SubGoals.Count; i++)
		{
			Goal goal2 = goal.SubGoals[i];
			if (goal2.goalName == type)
			{
				goal.SubGoals.Remove(goal2);
				break;
			}
		}
	}

	public void RemoveAllSubgoals(Goal goal)
	{
		if (goal.SubGoals.Count > 0)
		{
			if (goal.SubGoals[0] != null)
			{
				this.TerminateSubgoal(goal.SubGoals[0]);
			}
			goal.SubGoals.Clear();
		}
	}

	public void TerminateSubgoal(Goal subGoal)
	{
		subGoal.Terminate();
	}

	public void TerminateSubgoalType(Goal goal, string type)
	{
		for (int i = 0; i < goal.SubGoals.Count; i++)
		{
			Goal goal2 = goal.SubGoals[i];
			if (goal2.goalName == type)
			{
				goal2.Terminate();
			}
		}
	}

	public void ReactivateIfFailed(Goal goal)
	{
		if (goal.SubGoals.Count > 0 && goal.SubGoals[0].goalStateCode == goalStatus.Failed)
		{
			goal.Activate();
		}
	}

	public void ActivateIfInactive(Goal goal)
	{
		if (goal.goalStateCode == goalStatus.Inactive)
		{
			goal.Activate();
		}
	}

	public bool HasGoal(Goal goal, string goalName)
	{
		return goal.goalName == goalName || (goal.SubGoals.Count > 0 && (goal.SubGoals[0].goalName == goalName || this.HasGoal(goal.SubGoals[0], goalName)));
	}

	public bool HasGoalDeep(Goal goal, string goalName)
	{
		if (goal.goalName == goalName)
		{
			return true;
		}
		if (goal.SubGoals.Count > 0)
		{
			for (int i = 0; i < goal.SubGoals.Count; i++)
			{
				Goal goal2 = goal.SubGoals[i];
				if (this.HasGoalDeep(goal2, goalName))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public string ProcessSubgoals2(List<Goal> myGoals)
	{
		if (myGoals.Count == 0 || myGoals[0].goalStateCode == goalStatus.Failed || myGoals[0].goalStateCode == goalStatus.Completed)
		{
		}
		if (myGoals.Count == 0)
		{
			return "Completed";
		}
		return "Active";
	}

	public void AddSubgoal2(List<Goal> myGoals, string goalName)
	{
		Goal goal = new Goal();
		myGoals.Add(goal);
		goal.goalName = goalName;
		goal.goalState = "Inactive";
		goal.goalStateCode = goalStatus.Inactive;
	}

	public void RemoveSubgoal2(List<Goal> myGoals, string goalName)
	{
		for (int i = 0; i < myGoals.Count; i++)
		{
			Goal goal = myGoals[i];
			if (goal.goalName == goalName)
			{
				myGoals.Remove(goal);
				break;
			}
		}
	}

	public void RemoveAllSubgoals2(List<Goal> myGoals)
	{
		this.TerminateSubgoal2(myGoals[0].SubGoals);
		myGoals.Clear();
	}

	public void TerminateSubgoal2(List<Goal> myGoals)
	{
	}

	public void ReactivateIfFailed2(List<Goal> myGoals)
	{
		if (myGoals[0].goalStateCode == goalStatus.Failed)
		{
		}
	}

	public void ActivateIfInactive2(List<Goal> myGoals)
	{
		if (myGoals[0].goalStateCode == goalStatus.Inactive)
		{
		}
	}

	public void CreateSubgoalArray2(List<Goal> myGoals)
	{
	}

	public void DestroySubgoalArray2(List<Goal> myGoals)
	{
	}

	public string GetSubgoal2(List<Goal> myGoals)
	{
		return myGoals[0].goalName;
	}

	public bool HasGoal2(List<Goal> myGoals, string goalName)
	{
		return myGoals[0].goalName == goalName || (myGoals.Count != 0 && this.HasGoal2(myGoals, goalName));
	}
}
