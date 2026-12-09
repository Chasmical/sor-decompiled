using System;

[Serializable]
public class GoalGoGet : Goal
{
	public Item item;

	public InvItem invItem;

	public GoalGoGet()
	{
		this.goalName = "GoGet";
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
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.item == null)
		{
			if (this.agent.inventory.InvItemList.Contains(this.invItem))
			{
				base.SetGoalState("Completed");
			}
			else
			{
				base.SetGoalState("Failed");
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
