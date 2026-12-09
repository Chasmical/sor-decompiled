using System;

[Serializable]
public class GoalPause : Goal
{
	public float pauseTime;

	public GoalPause()
	{
		this.goalName = "Pause";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.pause = this.pauseTime;
	}

	public override void Process()
	{
		base.Process();
		if (this.agent.pause <= 0f)
		{
			base.SetGoalState("Completed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pause = 0f;
	}
}
