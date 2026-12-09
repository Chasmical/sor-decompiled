using System;
using UnityEngine;

[Serializable]
public class GoalFindFire : Goal
{
	public Fire fire;

	public GoalFindFire()
	{
		this.goalName = "FindFire";
		this.goalCode = goalType.FindFire;
		this.baseGoal = true;
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("Normal");
		GoalPathTo goalPathTo = new GoalPathTo();
		goalPathTo.pathToPosition = this.fire.tr.position;
		this.brain.AddSubgoal(this, goalPathTo);
		GoalPause goalPause = new GoalPause();
		goalPause.pauseTime = global::UnityEngine.Random.Range(1f, 1.5f);
		this.brain.AddSubgoal(this, goalPause);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (Vector2.Distance(this.agent.tr.position, this.fire.tr.position) < 0.96f && (this.agent.movement.HasLOSObject(this.fire, "360") || this.fire.curTileData.wallMaterial != wallMaterialType.None))
		{
			this.brain.RemoveAllSubgoals(this);
		}
		if (this.agent.pathing == 2 || this.gc.wanderersNeedRepath)
		{
			this.brain.RemoveAllSubgoals(this);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
