using System;
using UnityEngine;

[Serializable]
public class GoalFlee : Goal
{
	public Agent fleeingAgent;

	public GoalFlee()
	{
		this.goalName = "Flee";
		this.goalCode = goalType.Flee;
	}

	public override void Activate()
	{
		base.Activate();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		string empty = string.Empty;
		this.agent.inFleeCombat = true;
		this.agent.SetOpponent(this.fleeingAgent);
		if (this.agent.agentName == "UpperCruster" && !this.fleeingAgent.enforcer && this.agent.slaveOwners.Count == 0 && !this.agent.tattledOnAgents.Contains(this.fleeingAgent) && !this.agent.usedAlarmButton)
		{
			AlarmButton alarmButton = null;
			float num = 99999f;
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "AlarmButton")
				{
					float num2 = Vector2.Distance(this.agent.tr.position, this.gc.objectRealList[i].tr.position);
					AlarmButton alarmButton2 = (AlarmButton)this.gc.objectRealList[i];
					if (num2 < num && num2 < 20f && !alarmButton2.switchOn && alarmButton2.prisonObject == this.agent.prisoner && alarmButton2.functional)
					{
						num = num2;
						alarmButton = alarmButton2;
					}
				}
			}
			if (alarmButton != null)
			{
				flag2 = true;
				GoalTattle goalTattle = new GoalTattle();
				goalTattle.alarmButton = alarmButton;
				goalTattle.fleeingAgent = this.fleeingAgent;
				this.brain.AddSubgoal(this, goalTattle);
			}
		}
		if (this.agent.isMayor)
		{
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				if (this.gc.agentList[j].guardingMayor)
				{
					this.gc.agentList[j].SetFollowing(this.agent);
				}
			}
		}
		if (!flag && !flag2 && !flag3)
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.gc.tileInfo.FindFleeAgentLocation(this.agent, this.fleeingAgent);
			this.brain.AddSubgoal(this, goalPathTo);
			GoalRotate180 goalRotate = new GoalRotate180();
			this.brain.AddSubgoal(this, goalRotate);
		}
		this.agent.pathfindingAI.DoMustChangeDirection();
		if (!this.agent.fleeDontMakeNoise)
		{
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Flee");
			this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, "Flee", this.fleeingAgent);
		}
		this.agent.SetTraversable("AttackFlee");
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		string empty = string.Empty;
		this.agent.inFleeCombat = true;
		this.agent.SetOpponent(this.fleeingAgent);
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.SetTraversable("Normal");
		this.agent.inFleeCombat = false;
		this.agent.SetOpponent(null);
	}
}
