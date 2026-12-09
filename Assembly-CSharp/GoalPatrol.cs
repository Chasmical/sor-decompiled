using System;

[Serializable]
public class GoalPatrol : Goal
{
	public PatrolPointInterest patrolPointInterest;

	public PatrolPoint patrolPoint;

	public GoalPatrol()
	{
		this.goalName = "Patrol";
		this.goalCode = goalType.Patrol;
	}

	public override void Activate()
	{
		base.Activate();
		GoalPathTo goalPathTo = new GoalPathTo();
		goalPathTo.pathToPosition = this.patrolPoint.tr.position;
		this.brain.AddSubgoal(this, goalPathTo);
		GoalPause goalPause = new GoalPause();
		goalPause.pauseTime = 0.5f;
		this.brain.AddSubgoal(this, goalPause);
		this.agent.patrolPointInterest = this.patrolPointInterest;
		if (this.agent.runBackToPosition || this.agent.goBackToPosition)
		{
			this.agent.SetTraversable("IgnoreFireSpewer");
			return;
		}
		this.agent.SetTraversable("Normal");
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.movement.GetDistance(this.agent.go, this.patrolPoint.go) <= 0.72f)
		{
			if (this.agent.runBackToPosition || this.agent.goBackToPosition)
			{
				this.agent.SetTraversable("Normal");
			}
			this.agent.SetRunBackToPosition(false);
			this.agent.goBackToPosition = false;
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		if (this.agent.movement.GetDistance(this.agent.go, this.patrolPoint.go) <= 0.72f)
		{
			if (!this.agent.reversePatrol)
			{
				this.agent.curPatrolPoint++;
				if (this.agent.curPatrolPoint > this.agent.totalPatrolPoints)
				{
					this.agent.curPatrolPoint = 1;
					return;
				}
			}
			else
			{
				this.agent.curPatrolPoint--;
				if (this.agent.curPatrolPoint < 1)
				{
					this.agent.curPatrolPoint = this.agent.totalPatrolPoints;
				}
			}
		}
	}
}
