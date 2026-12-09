using System;

[Serializable]
public class GoalRotate : Goal
{
	public float rotateAngle;

	public GoalRotate()
	{
		this.goalName = "Rotate";
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
		this.agent.movement.RotateToAngleTransform(this.rotateAngle);
		base.SetGoalState("Completed");
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
