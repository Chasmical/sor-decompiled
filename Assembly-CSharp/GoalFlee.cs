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
		string empty = string.Empty;
		this.agent.inFleeCombat = true;
		this.agent.opponent = this.fleeingAgent;
		this.agent.hasOpponent = true;
		if (this.agent.agentName == "UpperCruster" && !this.fleeingAgent.enforcer && !this.agent.tattledOnAgents.Contains(this.fleeingAgent))
		{
			AlarmButton alarmButton = null;
			float num = 99999f;
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "AlarmButton")
				{
					float num2 = Vector2.Distance(this.agent.tr.position, this.gc.objectRealList[i].tr.position);
					AlarmButton alarmButton2 = (AlarmButton)this.gc.objectRealList[i];
					if (num2 < num && num2 < 20f && !alarmButton2.switchOn)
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
		if (!flag && !flag2)
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.gc.tileInfo.FindFleeAgentLocation(this.agent, this.fleeingAgent);
			this.brain.AddSubgoal(this, goalPathTo);
			GoalRotate180 goalRotate = new GoalRotate180();
			this.brain.AddSubgoal(this, goalRotate);
		}
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Flee");
		this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, "Flee", this.fleeingAgent);
		this.agent.SetTraversable("AttackFlee");
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		string empty = string.Empty;
		this.agent.inFleeCombat = true;
		this.agent.opponent = this.fleeingAgent;
		this.agent.hasOpponent = true;
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.SetTraversable("Normal");
		this.agent.inFleeCombat = false;
		this.agent.opponent = null;
		this.agent.hasOpponent = false;
	}
}
