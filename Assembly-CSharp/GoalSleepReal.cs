using System;
using UnityEngine;

[Serializable]
public class GoalSleepReal : Goal
{
	public GoalSleepReal()
	{
		this.goalName = "SleepReal";
	}

	public override void Activate()
	{
		base.Activate();
		if (Vector2.Distance(this.agent.startingPosition, this.agent.tr.position) > 0.8f)
		{
			base.SetGoalState("Completed");
			return;
		}
		this.agent.LOSRange = 0f;
		this.agent.LOSCone = 0f;
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Sleep");
		this.agent.needsCurAngle = true;
		this.agent.curAngle = this.agent.tr.eulerAngles.z;
		this.agent.tr.position = this.agent.startingPosition;
		this.agent.rb.velocity = Vector2.zero;
	}

	public override void Process()
	{
		base.Process();
		if (Vector2.Distance(this.agent.originalLocation, this.agent.tr.position) < 0.64f)
		{
			if (this.agent.pathing == 0 && (float)this.agent.startingAngle != this.agent.curAngle)
			{
				this.agent.movement.RotateToAngleTransform((float)this.agent.startingAngle);
				this.agent.agentActive = false;
			}
			if (!this.agent.sleeping)
			{
				this.agent.sleeping = true;
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.LOSRange = 13.44f;
		this.agent.LOSCone = 96f;
		if (this.agent.sleeping)
		{
			this.agent.sleeping = false;
		}
		this.agent.needsCurAngle = false;
	}
}
