using System;
using UnityEngine;

[Serializable]
public class GoalFleeDanger : Goal
{
	public Danger danger;

	public string dangerType;

	public dangerStatus dangerTypeCode;

	public Vector3 dangerPos;

	public GoalFleeDanger()
	{
		this.goalName = "FleeDanger";
		this.goalCode = goalType.FleeDanger;
	}

	public override void Activate()
	{
		base.Activate();
		GoalPathTo goalPathTo = new GoalPathTo();
		if (this.dangerType == "Gas")
		{
			this.agent.SetTraversable("NoLasers");
		}
		else if (this.agent.prisoner == 0 && this.agent.curTileData.floorMaterial != floorMaterialType.None)
		{
			this.agent.SetTraversable("IgnoreFireSpewer");
		}
		else if (this.dangerType == "Prison")
		{
			this.agent.SetTraversable("IgnoreFireSpewer");
		}
		if (this.dangerType != "Prison" && this.dangerType != "Gas" && this.dangerType != "Fire")
		{
			goalPathTo.pathToPosition = this.gc.tileInfo.FindFleeDangerLocation(this.agent, this.danger, false);
		}
		else
		{
			goalPathTo.pathToPosition = this.gc.tileInfo.FindFleeDangerLocation(this.agent, this.danger, true);
		}
		if (goalPathTo.pathToPosition == this.agent.tr.position && (this.dangerType == "Gas" || this.dangerType == "Prison" || this.dangerType == "Fire"))
		{
			goalPathTo.pathToPosition = this.gc.tileInfo.FindWanderLocation(this.agent, false, true, false);
		}
		this.brain.AddSubgoal(this, goalPathTo);
		GoalRotate180 goalRotate = new GoalRotate180();
		this.brain.AddSubgoal(this, goalRotate);
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Flee");
		bool flag = false;
		if (this.danger.agent != null && this.agent.agentName == "Slave" && this.danger.agent.agentName == "Slavemaster")
		{
			flag = true;
		}
		if (this.danger.dangerType == "Prison")
		{
			flag = true;
		}
		else if (this.danger.dangerType == "Targeted" && this.agent.ownerID == 0 && this.agent.startingChunk == this.danger.startingChunk && this.gc.levelShape == 0 && (this.agent.defaultGoal == "Idle" || this.agent.defaultGoal == "CuriousObject" || this.agent.defaultGoal == "Guard" || this.agent.defaultGoal == string.Empty || this.agent.defaultGoal == "Sit" || this.agent.defaultGoal == "Sleep" || this.agent.defaultGoal == "WanderInOwnedProperty" || this.agent.defaultGoal == "DoNothing" || this.agent.defaultGoal == "Swim"))
		{
			this.agent.SetDefaultGoal("WanderFar");
		}
		if (!flag)
		{
			this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, "Flee", this.agent);
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.dangerType = "Stop";
		this.dangerTypeCode = dangerStatus.Stop;
		for (int i = 0; i < this.agent.dangerRels.Count; i++)
		{
			DangerRel dangerRel = this.agent.dangerRels[i];
			if (dangerRel.myDanger == this.danger && dangerRel.seen)
			{
				dangerRel.seen = false;
			}
		}
		if (this.dangerType == "Gas" || this.dangerType == "Prison")
		{
			this.agent.SetTraversable("Normal");
		}
	}
}
