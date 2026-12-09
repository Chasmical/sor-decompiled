using System;
using UnityEngine;

[Serializable]
public class GoalBiteReal : Goal
{
	private bool currentlyBiting;

	public GoalBiteReal()
	{
		this.goalName = "BiteReal";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.goalDetails.goalTimer = 10f;
	}

	public override void Process()
	{
		base.Process();
		this.agent.movement.RotateToAgent(this.agent.bitingTarget);
		if (!this.currentlyBiting)
		{
			if (this.agent.bitingTarget.hasGettingBitByAgent || Vector2.Distance(this.agent.tr.position, this.agent.bitingTarget.tr.position) > 0.8f)
			{
				this.brain.RemoveAllSubgoals(this);
				base.SetGoalState("Completed");
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			}
			else
			{
				this.agent.statusEffects.StartBiting(this.agent.bitingTarget);
				this.agent.StartCoroutine(this.agent.statusEffects.Bite(this.agent.bitingTarget));
				this.currentlyBiting = true;
				this.agent.movement.PathStop();
			}
		}
		else if (this.currentlyBiting && !this.agent.hasBitingAgent)
		{
			this.brain.RemoveAllSubgoals(this);
			base.SetGoalState("Completed");
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
	}
}
