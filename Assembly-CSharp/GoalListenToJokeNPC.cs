using System;
using UnityEngine;

[Serializable]
public class GoalListenToJokeNPC : Goal
{
	public GoalListenToJokeNPC()
	{
		this.goalName = "ListenToJokeNPC";
		this.goalCode = goalType.ListenToJokeNPC;
	}

	public override void Activate()
	{
		base.Activate();
		this.baseGoal = true;
		if (this.agent.runBackToPosition || this.agent.goBackToPosition)
		{
			this.agent.SetTraversable("IgnoreFireSpewer");
		}
		else
		{
			this.agent.SetTraversable("Normal");
		}
		if (Vector2.Distance(this.agent.tr.position, this.agent.startingPosition) > 0.2f)
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.agent.startingPosition;
			this.brain.AddSubgoal(this, goalPathTo);
			if (this.agent.sitAndListenToJoke)
			{
				GoalSitReal goalSitReal = new GoalSitReal();
				this.brain.AddSubgoal(this, goalSitReal);
			}
			else
			{
				GoalIdle goalIdle = new GoalIdle();
				this.brain.AddSubgoal(this, goalIdle);
			}
		}
		else if (this.agent.sitAndListenToJoke)
		{
			GoalSitReal goalSitReal2 = new GoalSitReal();
			this.brain.AddSubgoal(this, goalSitReal2);
		}
		this.agent.needsCurAngle = true;
		this.agent.curAngle = this.agent.tr.eulerAngles.z;
		int i = 0;
		while (i < this.gc.agentList.Count)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.startingChunk == this.agent.startingChunk && agent.defaultGoalCode == goalType.Joke)
			{
				this.agent.listeningToAgentsJokeNPC = agent;
				if (agent.dead)
				{
					this.agent.SetDefaultGoal("WanderFar");
					return;
				}
				break;
			}
			else
			{
				i++;
			}
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 0)
		{
			this.agent.agentActive = false;
			if ((float)this.agent.startingAngle != this.agent.curAngle && !this.agent.sitAndListenToJoke)
			{
				this.agent.movement.RotateToAngleTransform((float)this.agent.startingAngle);
			}
		}
		if (this.agent.listeningToAgentsJokeNPC == null)
		{
			this.agent.SetDefaultGoal("WanderFar");
			return;
		}
		if (this.agent.listeningToAgentsJokeNPC.dead)
		{
			if (this.agent.sitAndListenToJoke)
			{
				this.agent.SetDefaultGoal("Sit");
				return;
			}
			this.agent.SetDefaultGoal("WanderFar");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.needsCurAngle = false;
		this.agent.listeningToAgentsJokeNPC = null;
	}
}
