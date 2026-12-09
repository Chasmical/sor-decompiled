using System;
using UnityEngine;

[Serializable]
public class GoalRobotFollow : Goal
{
	public Agent followingAgent;

	public float followDistance;

	public GoalRobotFollow()
	{
		this.goalName = "RobotFollow";
		this.goalCode = goalType.RobotFollow;
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("TraverseAll");
		GoalPathToAgent goalPathToAgent = new GoalPathToAgent();
		goalPathToAgent.pathToAgent = this.followingAgent;
		this.brain.AddSubgoal(this, goalPathToAgent);
		this.followDistance = 7f;
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		float num = 1000000f;
		Agent agent = this.gc.playerAgent;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.agent.tr.position) < num && !this.gc.playerAgentList[i].dead && !this.gc.playerAgentList[i].ghost)
			{
				agent = this.gc.playerAgentList[i];
				num = Vector2.Distance(agent.tr.position, this.agent.tr.position);
				this.followingAgent = agent;
				this.agent.opponent = agent;
				this.agent.hasOpponent = true;
			}
		}
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			if (this.gc.agentList[j].hologram && !this.gc.agentList[j].disappeared)
			{
				if (Vector2.Distance(this.gc.agentList[j].tr.position, this.agent.tr.position) < Vector2.Distance(this.followingAgent.tr.position, this.agent.tr.position))
				{
					this.followingAgent = this.gc.agentList[j];
					this.agent.opponent = this.gc.agentList[j];
					this.agent.hasOpponent = true;
				}
				break;
			}
		}
		if (this.agent.pathing == 0)
		{
			this.agent.movement.RotateToObject(this.followingAgent.gameObject);
		}
		if (this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
		{
			if (Vector2.Distance(this.agent.opponent.tr.position, this.agent.tr.position) < 13.44f && this.agent.relationships.RelList2[this.followingAgent.agentID].HasLOS("360") && !this.followingAgent.dead)
			{
				this.agent.gun.StartCoroutine(this.agent.gun.CheckAttackDelay());
			}
			if (Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) <= this.followDistance && this.agent.relationships.RelList2[this.followingAgent.agentID].HasLOS(string.Empty))
			{
				this.agent.movement.PathStop();
				this.brain.RemoveAllSubgoals(this);
			}
		}
		else
		{
			if (Vector2.Distance(this.agent.opponent.tr.position, this.agent.tr.position) < 1.28f && this.agent.relationships.RelList2[this.followingAgent.agentID].HasLOS("360") && !this.followingAgent.dead)
			{
				this.agent.melee.Attack(this.followingAgent);
			}
			if (Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) <= 0.64f && this.agent.relationships.RelList2[this.followingAgent.agentID].HasLOS(string.Empty))
			{
				this.agent.movement.PathStop();
				this.brain.RemoveAllSubgoals(this);
			}
		}
		bool flag = true;
		for (int k = 0; k < this.gc.playerAgentList.Count; k++)
		{
			if (!this.gc.playerAgentList[k].finishedLevel)
			{
				flag = false;
			}
		}
		if (flag)
		{
			this.agent.movement.PathStop();
			this.brain.RemoveAllSubgoals(this);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.followingAgent = null;
	}
}
