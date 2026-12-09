using System;

[Serializable]
public class GoalDoNothing : Goal
{
	public GoalDoNothing()
	{
		this.goalName = "DoNothing";
		this.goalCode = goalType.DoNothing;
	}

	public override void Activate()
	{
		base.Activate();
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
