using System;

[Serializable]
public class GoalIdle : Goal
{
	public GoalIdle()
	{
		this.goalName = "Idle";
		this.baseGoal = true;
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
