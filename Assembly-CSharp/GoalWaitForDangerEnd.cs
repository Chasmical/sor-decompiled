using System;

[Serializable]
public class GoalWaitForDangerEnd : Goal
{
	public Danger danger;

	public GoalWaitForDangerEnd()
	{
		this.goalName = "WaitForDangerEnd";
		this.goalCode = goalType.WaitForDangerEnd;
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
		this.agent.movement.RotateToPosition(this.danger.transform.position);
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
