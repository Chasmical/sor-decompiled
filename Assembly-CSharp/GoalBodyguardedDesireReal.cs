using System;

[Serializable]
public class GoalBodyguardedDesireReal : Goal
{
	private bool leaveEmployer;

	public GoalBodyguardedDesireReal()
	{
		this.goalName = "BodyguardedDesireReal";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.goalDetails.goalTimer = 0f;
		this.agent.goalDetails.goalTimer2 = 0f;
	}

	public override void Process()
	{
		base.Process();
		this.agent.goalDetails.BodyguardedDesireReal();
		if (this.agent.goalDetails.goalTimer <= 0f)
		{
			base.SetGoalState("Completed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.gc.audioHandler.StopOnClients(this.agent, "Operating");
		this.agent.isOperating = false;
	}
}
