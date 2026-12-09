using System;

[Serializable]
public class GoalInteract : Goal
{
	public Agent interactingAgent;

	public GoalInteract()
	{
		this.goalName = "Interact";
		this.goalCode = goalType.Interact;
	}

	public override void Activate()
	{
		base.Activate();
	}

	public override void Process()
	{
		base.Process();
		this.agent.movement.RotateToObject(this.interactingAgent.go);
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathfindingAI.DoMustChangeDirection();
	}
}
