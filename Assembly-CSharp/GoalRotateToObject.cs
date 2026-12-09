using System;

[Serializable]
public class GoalRotateToObject : Goal
{
	public PlayfieldObject playfieldObject;

	public GoalRotateToObject()
	{
		this.goalName = "RotateToObject";
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
		try
		{
			this.agent.movement.RotateToObject(this.playfieldObject.gameObject);
		}
		catch
		{
		}
		base.SetGoalState("Completed");
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
