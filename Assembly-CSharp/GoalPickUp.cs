using System;

[Serializable]
public class GoalPickUp : Goal
{
	public Item item;

	public GoalPickUp()
	{
		this.goalName = "PickUp";
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
		this.item.Interact(this.agent);
		this.goalState = "Completed";
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
