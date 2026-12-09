using System;

[Serializable]
public class GoalCinematic : Goal
{
	public GoalCinematic()
	{
		this.goalName = "Cinematic";
		this.goalCode = goalType.Cinematic;
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
