using System;

[Serializable]
public class GoalRuckus : Goal
{
	public Agent workingForAgent;

	public GoalRuckus()
	{
		this.goalName = "Ruckus";
	}

	public override void Activate()
	{
		base.Activate();
		GoalPathTo goalPathTo = new GoalPathTo();
		goalPathTo.pathToPosition = this.agent.assignedPos;
		this.brain.AddSubgoal(this, goalPathTo);
		GoalRuckusReal goalRuckusReal = new GoalRuckusReal();
		this.brain.AddSubgoal(this, goalRuckusReal);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
