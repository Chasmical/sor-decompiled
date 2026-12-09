using System;

[Serializable]
public class GoalRotate180 : Goal
{
	public GoalRotate180()
	{
		this.goalName = "Rotate180";
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
		this.agent.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 180f);
		base.SetGoalState("Completed");
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
