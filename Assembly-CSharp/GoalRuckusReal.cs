using System;

[Serializable]
public class GoalRuckusReal : Goal
{
	public GoalRuckusReal()
	{
		this.goalName = "RuckusReal";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.goalDetails.goalTimer = 10f;
		this.agent.gc.audioHandler.Play(this.agent, "AgentRuckus");
	}

	public override void Process()
	{
		base.Process();
		this.agent.goalDetails.RuckusReal();
		if (this.agent.goalDetails.goalTimer <= 0f)
		{
			base.SetGoalState("Completed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
