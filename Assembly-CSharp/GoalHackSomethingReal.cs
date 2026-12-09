using System;

[Serializable]
public class GoalHackSomethingReal : Goal
{
	private bool leaveEmployer;

	public GoalHackSomethingReal()
	{
		this.goalName = "HackSomethingReal";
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
		this.agent.goalDetails.HackSomethingReal();
		if (this.agent.goalDetails.goalTimer <= 0f)
		{
			bool flag = false;
			if (this.agent.employer != null)
			{
				if (this.agent.employer.interactionHelper != null && this.agent.employer.interactionHelper.interactionObject != null)
				{
					flag = true;
					this.leaveEmployer = true;
				}
				if (!this.agent.employer.localPlayer)
				{
					flag = false;
					this.leaveEmployer = true;
				}
			}
			if (!flag)
			{
				base.SetGoalState("Completed");
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		if (this.leaveEmployer)
		{
			this.agent.job = "Follow";
			this.agent.jobCode = jobType.Follow;
			bool flag = true;
			if (this.agent.employer != null && (this.agent.relationships.GetRel(this.agent.employer) == "Aligned" || this.agent.relationships.GetRel(this.agent.employer) == "Submissive"))
			{
				flag = false;
			}
			if (flag)
			{
				this.agent.SetEmployer(null);
				this.agent.SetTraversable(string.Empty);
				this.agent.SetFollowing(null);
				this.agent.objectMultExtraVars.NetworkcantDoMoreTasks = false;
			}
			else
			{
				this.agent.job = "Follow";
				this.agent.jobCode = jobType.Follow;
				this.agent.StartCoroutine(this.agent.ChangeJobBig(string.Empty));
				this.agent.objectMultExtraVars.NetworkcantDoMoreTasks = true;
			}
		}
		this.agent.goalDetails.goalTimer2 = 0f;
		this.gc.audioHandler.StopOnClients(this.agent, "Operating");
		this.agent.NetworkisOperating = false;
	}
}
