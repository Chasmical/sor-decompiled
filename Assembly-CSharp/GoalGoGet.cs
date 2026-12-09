using System;
using UnityEngine;

[Serializable]
public class GoalGoGet : Goal
{
	public Item item;

	public InvItem invItem;

	public GoalGoGet()
	{
		this.goalName = "GoGet";
		this.goalCode = goalType.GoGet;
	}

	public override void Activate()
	{
		base.Activate();
		this.invItem = this.item.invItem;
		GoalPathToObject goalPathToObject = new GoalPathToObject();
		goalPathToObject.pathToObject = this.item;
		this.brain.AddSubgoal(this, goalPathToObject);
		GoalPickUp goalPickUp = new GoalPickUp();
		goalPickUp.item = this.item;
		this.brain.AddSubgoal(this, goalPickUp);
		this.agent.SetTraversable("AttackFlee");
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.item == null)
		{
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		}
		else if (this.item.fellInHole || !this.item.go.activeSelf)
		{
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		}
		if (this.agent.pathing == 1 && Vector2.Distance(this.agent.tr.position, this.item.tr.position) < 0.64f)
		{
			this.brain.TerminateSubgoalType(this, "PathToObject");
			this.brain.RemoveSubgoalType(this, "PathToObject");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		this.agent.SetTraversable("Normal");
	}
}
