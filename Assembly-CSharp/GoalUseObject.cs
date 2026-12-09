using System;

[Serializable]
public class GoalUseObject : Goal
{
	public ObjectReal objectReal;

	public PlayfieldObject extraObject;

	public GoalUseObject()
	{
		this.goalName = "UseObject";
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
		this.objectReal.NPCUseObject(this.agent, this.extraObject);
		this.goalState = "Completed";
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
