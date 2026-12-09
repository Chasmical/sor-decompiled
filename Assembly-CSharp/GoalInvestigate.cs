using System;
using UnityEngine;

[Serializable]
public class GoalInvestigate : Goal
{
	public Vector3 investigatePosition;

	public Vector3 searchPosition;

	public int numSearches = 3;

	public bool onSearch;

	public GoalInvestigate()
	{
		this.goalName = "Investigate";
		this.goalCode = goalType.Investigate;
		this.baseGoal = true;
	}

	public override void Activate()
	{
		base.Activate();
		if (this.agent.investigation == 1)
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.investigatePosition;
			this.brain.AddSubgoal(this, goalPathTo);
			GoalRotateToPosition goalRotateToPosition = new GoalRotateToPosition();
			goalRotateToPosition.pos = this.investigatePosition;
			this.brain.AddSubgoal(this, goalRotateToPosition);
			GoalPause goalPause = new GoalPause();
			goalPause.pauseTime = global::UnityEngine.Random.Range(0.5f, 1.5f);
			this.brain.AddSubgoal(this, goalPause);
		}
		else if (this.agent.investigation == 2)
		{
			GoalPathTo goalPathTo2 = new GoalPathTo();
			goalPathTo2.pathToPosition = this.agent.startingPosition;
			this.brain.AddSubgoal(this, goalPathTo2);
		}
		else if (this.agent.investigation == 3)
		{
			GoalPathTo goalPathTo3 = new GoalPathTo();
			goalPathTo3.pathToPosition = this.agent.startingPosition;
			this.brain.AddSubgoal(this, goalPathTo3);
		}
		else if (this.agent.investigation == 9)
		{
			GoalPathToAgent goalPathToAgent = new GoalPathToAgent();
			goalPathToAgent.pathToAgent = this.agent.assignedAgent;
			this.brain.AddSubgoal(this, goalPathToAgent);
		}
		this.agent.SetTraversable("AttackFlee");
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 1 && this.agent.investigation == 1)
		{
			float num = Vector2.Distance(this.agent.tr.position, this.investigatePosition);
			if (num <= 1f)
			{
				this.brain.TerminateSubgoalType(this, "PathTo");
				this.brain.RemoveSubgoalType(this, "PathTo");
				this.agent.investigation = 2;
				this.searchPosition = this.agent.tr.position;
			}
			if (this.gc.lockdown && this.agent.investigation == 1 && this.gc.tileInfo.DifferentLockdownZones(this.gc.tileInfo.GetTileData(this.agent.finalDestPosition), this.agent.curTileData))
			{
				this.brain.TerminateSubgoalType(this, "PathTo");
				this.brain.RemoveSubgoalType(this, "PathTo");
				this.agent.investigation = 2;
				this.searchPosition = this.agent.tr.position;
			}
		}
		if (this.agent.investigation == 2 && (Vector2.Distance(this.agent.tr.position, this.searchPosition) <= 0.64f || this.searchPosition == Vector3.zero) && this.numSearches > 0)
		{
			Vector3 vector;
			if (this.agent.guardSequence)
			{
				vector = this.gc.tileInfo.FindWanderLocation(this.agent, false, true);
			}
			else
			{
				vector = this.gc.tileInfo.FindWanderLocation(this.agent, false, this.investigatePosition);
			}
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = vector;
			this.brain.AddSubgoal(this, goalPathTo);
			GoalPause goalPause = new GoalPause();
			goalPause.pauseTime = global::UnityEngine.Random.Range(0.5f, 0.8f);
			this.brain.AddSubgoal(this, goalPause);
			this.searchPosition = vector;
			if (!this.agent.guardSequence)
			{
				this.numSearches--;
			}
			this.onSearch = true;
		}
		else if ((this.agent.investigation == 2 && this.numSearches == 0) || this.agent.investigation == 5 || this.agent.investigation == 6)
		{
			if (this.agent.investigation == 6)
			{
				this.brain.TerminateSubgoalType(this, "PathTo");
				this.brain.RemoveSubgoalType(this, "PathTo");
			}
			this.agent.investigation = 3;
			if (this.agent.copBot)
			{
				this.agent.SetDefaultGoal("WanderFar");
			}
			else
			{
				GoalPathTo goalPathTo2 = new GoalPathTo();
				goalPathTo2.pathToPosition = this.agent.startingPosition;
				this.brain.AddSubgoal(this, goalPathTo2);
			}
		}
		if (this.agent.investigationTarget != null && (this.agent.investigation == 1 || this.agent.investigation == 2) && this.agent.investigationTarget.dead && !this.agent.guardSequence && this.agent.relationships.GetRelationship(this.agent.investigationTarget).HasLOS(string.Empty) && this.agent.movement.InVisionBoundsAgent(this.agent.investigationTarget))
		{
			this.brain.TerminateSubgoalType(this, "PathTo");
			this.brain.RemoveSubgoalType(this, "PathTo");
			this.agent.investigation = 3;
			if (this.agent.copBot)
			{
				this.agent.SetDefaultGoal("WanderFar");
			}
			else
			{
				GoalPathTo goalPathTo3 = new GoalPathTo();
				goalPathTo3.pathToPosition = this.agent.startingPosition;
				this.brain.AddSubgoal(this, goalPathTo3);
			}
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.searchPosition);
		if (this.agent.investigation == 3 && Vector2.Distance(this.agent.tr.position, this.agent.startingPosition) <= 0.64f)
		{
			this.agent.investigation = 4;
			base.SetGoalState("Completed");
			this.agent.SpawnParticleEffect("Spawn", this.agent.tr.position);
			this.gc.audioHandler.Play(this.agent, "SpawnOnClients");
			this.agent.GetComponent<CircleCollider2D>().enabled = false;
			this.agent.statusEffects.Disappear();
			this.agent.objectMult.Disappear();
			if (this.gc.serverPlayer && this.agent.danger != null)
			{
				this.agent.danger.DestroyLate();
			}
			if (this.agent.protectingAgent != null)
			{
				this.agent.protectingAgent.hasProtector = false;
			}
			this.agent.fakeDead = true;
			this.agent.DestroyLate();
		}
		if (this.agent.investigation == 9 && this.agent.assignedAgent.dead)
		{
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathfindingAI.DoMustChangeDirection();
		this.brain.RemoveAllSubgoals(this);
	}
}
