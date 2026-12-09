using System;
using UnityEngine;

[Serializable]
public class GoalSteal : Goal
{
	public Agent stealingFromAgent;

	public GoalSteal()
	{
		this.goalName = "Steal";
		this.goalCode = goalType.Steal;
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("AttackFlee");
		if (Vector2.Distance(this.agent.tr.position, this.stealingFromAgent.curPosition) > 0.64f)
		{
			GoalPathToAgent goalPathToAgent = new GoalPathToAgent();
			goalPathToAgent.pathToAgent = this.stealingFromAgent;
			this.brain.AddSubgoal(this, goalPathToAgent);
		}
		this.agent.needsCurAngle = true;
		this.agent.curAngle = this.agent.tr.eulerAngles.z;
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		Vector3 position = this.agent.tr.position;
		Vector3 position2 = this.stealingFromAgent.tr.position;
		if (this.stealingFromAgent.dead || this.stealingFromAgent.disappeared)
		{
			this.agent.SetDefaultGoal("WanderFar");
			return;
		}
		if (Vector2.Distance(position, position2) < 1f)
		{
			this.agent.melee.attackObject = this.stealingFromAgent;
			this.agent.melee.CheckAttack(true);
			this.agent.movement.PathStop();
			this.brain.RemoveAllSubgoals(this);
			this.agent.stealAttempts++;
			if (this.agent.stealAttempts >= 3)
			{
				this.agent.SetDefaultGoal("WanderFar");
				return;
			}
		}
		else if (Vector2.Distance(position, position2) > 13.44f)
		{
			this.agent.SetDefaultGoal("WanderFar");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.needsCurAngle = false;
	}
}
