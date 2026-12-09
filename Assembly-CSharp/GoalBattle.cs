using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GoalBattle : Goal
{
	public Agent battlingAgent;

	public int numSearches = 3;

	public bool onSearch;

	public Relationship relationship;

	public GoalBattle()
	{
		this.goalName = "Battle";
	}

	public override void Activate()
	{
		base.Activate();
		bool flag = false;
		string empty = string.Empty;
		this.relationship = this.agent.relationships.RelDic[this.battlingAgent.UID];
		if (!flag && Vector2.Distance(this.agent.tr.position, this.battlingAgent.tr.position) > 0.2f)
		{
			if (this.agent.relationships.RelDic[this.battlingAgent.UID].hasLOS360)
			{
				Noise noise = this.gc.spawnerMain.SpawnNoise(this.battlingAgent.tr.position, 1f, this.agent, null, this.battlingAgent);
				noise.playfieldObject = this.agent;
			}
			this.agent.relationships.RelDic[this.battlingAgent.UID].hasLOS360 = true;
			GoalCombatEngage goalCombatEngage = new GoalCombatEngage();
			goalCombatEngage.battlingAgent = this.battlingAgent;
			this.brain.AddSubgoal(this, goalCombatEngage);
		}
		this.agent.SetTraversable("AttackFlee");
		if (this.battlingAgent.objectAgent && this.battlingAgent.assignedObjectReal != null && this.battlingAgent.assignedObjectReal.dangerousAttackable)
		{
			this.agent.SetTraversable("AttackingDangerousObject");
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.SubGoals.Count > 0)
		{
			bool flag = false;
			bool flag2 = false;
			if (this.gc.multiplayerMode && this.agent.opponent != null && this.agent.opponent.isPlayer != 0 && !this.agent.opponent.localPlayer)
			{
				flag2 = true;
				flag = false;
				if (this.agent.combat.clientSaysStop)
				{
					flag = true;
				}
			}
			if ((Vector2.Distance(this.agent.tr.position, this.relationship.lastSawPosition) <= 0.4f && !this.relationship.HasLOS("360") && this.numSearches > 0 && !flag2) || (flag2 && flag))
			{
				if (this.onSearch)
				{
					this.onSearch = false;
					this.agent.combat.onSearch = false;
				}
				this.brain.TerminateSubgoalType(this, "CombatEngage");
				this.brain.RemoveSubgoalType(this, "CombatEngage");
				int num = 0;
				Vector3 vector;
				do
				{
					if (this.numSearches == 3)
					{
						vector = this.gc.tileInfo.FindSearchLocation(this.agent, this.battlingAgent);
					}
					else
					{
						vector = this.gc.tileInfo.FindWanderLocation(this.agent);
					}
					num++;
				}
				while (Vector2.Distance(vector, vector) < 6f && num < 10);
				GoalPathToLastSawAgent goalPathToLastSawAgent = new GoalPathToLastSawAgent();
				goalPathToLastSawAgent.pathToAgent = this.battlingAgent;
				this.brain.AddSubgoal(this, goalPathToLastSawAgent);
				this.relationship.lastSawPosition = vector;
				this.numSearches--;
				this.onSearch = true;
				this.agent.combat.onSearch = true;
			}
			if (!this.relationship.HasLOS("360"))
			{
				foreach (KeyValuePair<int, Noise> keyValuePair in this.gc.noiseDic)
				{
					Noise value = keyValuePair.Value;
					if (value.state == 0 && value.searchAgentSource == this.battlingAgent && !value.dontAttract && value.type != "WindowHelper" && value.type != "DoorHelper" && Vector2.Distance(this.agent.tr.position, value.tr.position) < Mathf.Clamp(value.noiseDistance, 0f, this.agent.hearingRange) && !this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
					{
						this.numSearches = 3;
						this.relationship.lastSawPosition = value.tr.position;
						break;
					}
				}
			}
			else
			{
				this.numSearches = 3;
				this.onSearch = false;
				this.agent.combat.onSearch = false;
				this.agent.combat.clientSaysStop = false;
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.combat.onSearch = false;
		this.agent.combat.clientSaysStop = false;
		this.agent.SetTraversable("Normal");
	}
}
