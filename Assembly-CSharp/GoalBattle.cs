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

	public int timeInCombat;

	public int takeDrugsThreshold;

	public GoalBattle()
	{
		this.goalName = "Battle";
		this.goalCode = goalType.Battle;
	}

	public override void Activate()
	{
		base.Activate();
		bool flag = false;
		string empty = string.Empty;
		this.relationship = this.agent.relationships.GetRelationship(this.battlingAgent);
		if (!flag)
		{
			this.agent.relationships.GetRelationship(this.battlingAgent).hasLOS360 = true;
			GoalCombatEngage goalCombatEngage = new GoalCombatEngage();
			goalCombatEngage.battlingAgent = this.battlingAgent;
			this.brain.AddSubgoal(this, goalCombatEngage);
		}
		this.agent.SetTraversable("AttackFlee");
		if (this.battlingAgent.objectAgent && this.battlingAgent.assignedObjectReal != null && this.battlingAgent.assignedObjectReal.dangerousAttackable)
		{
			this.agent.SetTraversable("AttackingDangerousObject");
		}
		this.takeDrugsThreshold = global::UnityEngine.Random.Range(5, 16);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		this.agent.isBattling = true;
		if (this.SubGoals.Count > 0)
		{
			bool flag = false;
			bool flag2 = false;
			if (this.gc.multiplayerMode && this.agent.opponent != null && this.agent.opponent.isPlayer != 0 && !this.agent.opponent.localPlayer && !this.agent.opponent.invisible)
			{
				flag2 = true;
				flag = false;
				if (this.agent.combat.clientSaysStop)
				{
					flag = true;
				}
			}
			if (this.gc.levelTheme == 4 && this.agent.enforcer && this.agent.curTileData.lockdownZone == this.battlingAgent.curTileData.lockdownZone && !this.agent.curTileData.lockdownWall && !this.agent.curTileData.dangerousToWalk && (AlarmButton.lockdownTimer < 10f || !this.gc.lockdown))
			{
				this.agent.CauseLockdown();
			}
			if (this.agent.combat.canTakeDrugs)
			{
				this.timeInCombat++;
				if (!this.agent.combat.tookDrugs && this.timeInCombat > this.takeDrugsThreshold)
				{
					string text = this.agent.statusEffects.ChooseRandomDrugDealerStatusEffect();
					this.agent.statusEffects.AddStatusEffect(text);
					this.gc.spawnerMain.SpawnStatusText(this.agent, "UseItem", "Syringe");
					this.gc.audioHandler.Play(this.agent, "UseSyringe");
					this.agent.combat.NetworktookDrugs = true;
				}
			}
			if ((Vector2.Distance(this.agent.tr.position, this.relationship.lastSawPosition) <= 0.64f && !this.relationship.HasLOS("360") && this.numSearches > 0 && !flag2) || (flag2 && flag))
			{
				if (this.onSearch)
				{
					this.onSearch = false;
					this.agent.combat.onSearch = false;
				}
				this.brain.TerminateSubgoalType(this, "CombatEngage");
				this.brain.RemoveSubgoalType(this, "CombatEngage");
				int num = 0;
				int num2 = 0;
				Vector3 vector;
				do
				{
					if (this.numSearches == 3)
					{
						vector = this.gc.tileInfo.FindSearchLocation(this.agent, this.battlingAgent);
					}
					else
					{
						vector = this.gc.tileInfo.FindWanderLocation(this.agent, false);
					}
					num++;
				}
				while (Vector2.Distance(this.agent.tr.position, vector) < 6f && num < 10);
				if (num == 10)
				{
					do
					{
						vector = this.gc.tileInfo.FindWanderLocation(this.agent, false);
						num2++;
					}
					while (Vector2.Distance(this.agent.tr.position, vector) < 6f && num2 < 10);
				}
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
					if (value.state == 0 && value.searchAgentSource == this.battlingAgent && !value.dontAttract && value.type != "WindowHelper" && value.type != "DoorHelper")
					{
						bool flag3 = true;
						if (this.gc.lockdown && (this.gc.tileInfo.DifferentLockdownZones(value.curTileData, this.agent.curTileData) || this.gc.tileInfo.DifferentLockdownZones(this.battlingAgent.curTileData, this.agent.curTileData)))
						{
							flag3 = false;
						}
						if (Vector2.Distance(this.agent.tr.position, value.tr.position) < Mathf.Clamp(value.noiseDistance, 0f, this.agent.hearingRange) && !this.agent.statusEffects.hasStatusEffect("HearingBlocked") && flag3)
						{
							this.numSearches = 3;
							this.relationship.lastSawPosition = value.tr.position;
							break;
						}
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
		this.agent.isBattling = false;
		this.agent.combat.onSearch = false;
		this.agent.combat.clientSaysStop = false;
		this.agent.SetTraversable("Normal");
	}
}
