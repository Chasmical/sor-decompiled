using System;
using UnityEngine;

[Serializable]
public class GoalCannibalizeReal : Goal
{
	private bool currentlyCannibalizing;

	public GoalCannibalizeReal()
	{
		this.goalName = "CannibalizeReal";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.goalDetails.goalTimer = 10f;
	}

	public override void Process()
	{
		base.Process();
		this.agent.movement.RotateToAgent(this.agent.cannibalizingTarget);
		if (!this.currentlyCannibalizing)
		{
			if (this.agent.cannibalizingTarget.hasGettingBitByAgent || Vector2.Distance(this.agent.tr.position, this.agent.cannibalizingTarget.tr.position) > 0.8f)
			{
				this.brain.RemoveAllSubgoals(this);
				base.SetGoalState("Completed");
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			}
			else
			{
				this.agent.statusEffects.StartCannibalizing(this.agent.cannibalizingTarget);
				this.agent.StartCoroutine(this.agent.statusEffects.Cannibalize(this.agent.cannibalizingTarget));
				this.currentlyCannibalizing = true;
				this.agent.currentlyCannibalizing = true;
				this.agent.movement.PathStop();
			}
		}
		else if (this.currentlyCannibalizing && !this.agent.hasBitingAgent)
		{
			this.brain.RemoveAllSubgoals(this);
			base.SetGoalState("Completed");
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.currentlyCannibalizing = false;
	}
}
