using System;
using UnityEngine;

[Serializable]
public class GoalCuriousObject : Goal
{
	public Interest interest;

	public PlayfieldObject playfieldObject;

	public GoalCuriousObject()
	{
		this.goalName = "CuriousObject";
		this.goalCode = goalType.CuriousObject;
	}

	public override void Activate()
	{
		base.Activate();
		if (this.agent.runBackToPosition || this.agent.goBackToPosition)
		{
			this.agent.SetTraversable("IgnoreFireSpewer");
		}
		else
		{
			this.agent.SetTraversable("Normal");
		}
		Vector2 vector = this.gc.tileInfo.FindCuriousObjectLocation(this.playfieldObject);
		GoalPathTo goalPathTo = new GoalPathTo();
		goalPathTo.pathToPosition = vector;
		this.brain.AddSubgoal(this, goalPathTo);
		GoalRotateToObject goalRotateToObject = new GoalRotateToObject();
		goalRotateToObject.playfieldObject = this.playfieldObject;
		this.brain.AddSubgoal(this, goalRotateToObject);
		GoalPause goalPause = new GoalPause();
		goalPause.pauseTime = global::UnityEngine.Random.Range(0.5f, 1.5f);
		this.brain.AddSubgoal(this, goalPause);
		this.agent.interest = this.interest;
	}

	public override void Process()
	{
		base.Process();
		if (this.gc.timeSinceLoad < 2f)
		{
			return;
		}
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 1)
		{
			float num;
			if (this.playfieldObject.observeDistance == 0f)
			{
				num = 1.2f;
			}
			else
			{
				num = this.playfieldObject.observeDistance;
			}
			if (Vector2.Distance(this.agent.tr.position, this.playfieldObject.tr.position) <= num)
			{
				if (this.agent.movement.HasLOSObject360(this.playfieldObject) || this.playfieldObject.blocksView)
				{
					this.brain.TerminateSubgoalType(this, "PathTo");
					this.brain.RemoveSubgoalType(this, "PathTo");
				}
				if (this.agent.runBackToPosition || this.agent.goBackToPosition)
				{
					this.agent.SetTraversable("Normal");
				}
				this.agent.SetRunBackToPosition(false);
				this.agent.goBackToPosition = false;
				return;
			}
		}
		else if (this.agent.pathing == 2)
		{
			this.brain.RemoveAllSubgoals(this);
			this.agent.interests.Remove(this.interest);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.interest.interestValue = 0f;
		this.agent.interest = null;
	}
}
