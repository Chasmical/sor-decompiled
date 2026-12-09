using System;

[Serializable]
public class GoalTattle : Goal
{
	public AlarmButton alarmButton;

	public Agent fleeingAgent;

	public GoalTattle()
	{
		this.goalName = "Tattle";
	}

	public override void Activate()
	{
		base.Activate();
		GoalPathToObject goalPathToObject = new GoalPathToObject();
		goalPathToObject.pathToObject = this.alarmButton;
		this.brain.AddSubgoal(this, goalPathToObject);
		GoalUseObject goalUseObject = new GoalUseObject();
		goalUseObject.objectReal = this.alarmButton;
		goalUseObject.extraObject = this.fleeingAgent;
		this.brain.AddSubgoal(this, goalUseObject);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.alarmButton.switchOn)
		{
			this.goalState = "Completed";
			this.agent.tattledOnAgents.Add(this.fleeingAgent);
		}
		else if (this.alarmButton.destroyed)
		{
			this.goalState = "Failed";
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
