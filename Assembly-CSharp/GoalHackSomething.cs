using System;

[Serializable]
public class GoalHackSomething : Goal
{
	public Agent workingForAgent;

	public GoalHackSomething()
	{
		this.goalName = "HackSomething";
	}

	public override void Activate()
	{
		base.Activate();
		GoalHackSomethingReal goalHackSomethingReal = new GoalHackSomethingReal();
		this.brain.AddSubgoal(this, goalHackSomethingReal);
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
