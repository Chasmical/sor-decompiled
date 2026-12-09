using System;
using UnityEngine;

[Serializable]
public class GoalWanderFar : Goal
{
	public GoalWanderFar()
	{
		this.goalName = "WanderFar";
		this.goalCode = goalType.WanderFar;
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("Normal");
		GoalPathTo goalPathTo = new GoalPathTo();
		Vector3 vector = Vector3.zero;
		bool flag = true;
		if (this.agent.wanderFarDest == Vector3.zero)
		{
			if (this.agent.gang != 0)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.gang == this.agent.gang && !agent.dead && agent != this.agent && Vector2.Distance(agent.tr.position, this.agent.tr.position) > 1.92f)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				if (this.agent.enraged)
				{
					vector = this.gc.tileInfo.FindRandLocation(this.agent, true);
				}
				else
				{
					vector = this.gc.tileInfo.FindRandLocation(this.agent, false);
				}
				this.agent.wanderFarDest = vector;
				if (this.agent.gang != 0)
				{
					for (int j = 0; j < this.gc.agentList.Count; j++)
					{
						Agent agent2 = this.gc.agentList[j];
						if (agent2.gang == this.agent.gang && !agent2.dead && agent2 != this.agent)
						{
							agent2.wanderFarDest = vector;
						}
					}
				}
			}
		}
		else
		{
			vector = this.agent.wanderFarDest;
		}
		if (flag)
		{
			goalPathTo.pathToPosition = vector;
			this.brain.AddSubgoal(this, goalPathTo);
			GoalPause goalPause = new GoalPause();
			goalPause.pauseTime = global::UnityEngine.Random.Range(1f, 1.5f);
			this.brain.AddSubgoal(this, goalPause);
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 2 || this.gc.justDidLockdown)
		{
			this.brain.RemoveAllSubgoals(this);
			Vector3 vector = Vector3.zero;
			if (this.agent.enraged)
			{
				vector = this.gc.tileInfo.FindRandLocation(this.agent, true);
			}
			else
			{
				vector = this.gc.tileInfo.FindRandLocation(this.agent, false);
			}
			this.agent.wanderFarDest = vector;
			if (this.agent.gang != 0)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (this.agent.agentName == "Slave" && agent.agentName == "Mafia")
					{
						Debug.LogError(string.Concat(new object[] { "HERE 2 ", this.agent, " - ", agent }));
					}
					if (agent.gang == this.agent.gang && !agent.dead && agent != this.agent)
					{
						agent.wanderFarDest = vector;
					}
				}
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
