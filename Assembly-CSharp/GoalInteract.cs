using System;
using UnityEngine;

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
		if (this.gc.multiplayerMode && this.gc.serverPlayer && !this.interactingAgent.localPlayer && this.agent.interactingAgent == this.interactingAgent && Vector2.Distance(this.agent.tr.position, this.interactingAgent.tr.position) > 4f)
		{
			this.interactingAgent.objectMult.CallRpcStopInteract();
			this.agent.StopInteraction();
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathfindingAI.DoMustChangeDirection();
	}
}
