using System;
using UnityEngine;

[Serializable]
public class GoalFollow : Goal
{
	public Agent followingAgent;

	public float followDistance;

	public GoalFollow()
	{
		this.goalName = "Follow";
		this.goalCode = goalType.Follow;
	}

	public override void Activate()
	{
		base.Activate();
		string rel = this.agent.relationships.GetRel(this.followingAgent);
		if (rel == "Hateful")
		{
			this.followDistance = 0f;
		}
		else if (this.agent.isMayor && this.agent.defaultGoalCode == goalType.WanderFar)
		{
			this.followDistance = 9f;
		}
		else if (rel == "Annoyed")
		{
			this.followDistance = 1.6f;
		}
		else
		{
			this.followDistance = 2.2f;
		}
		if (this.followingAgent != null)
		{
			if ((Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) > this.followDistance || (!this.agent.relationships.GetRelationship(this.followingAgent).HasLOS(string.Empty) && !this.followingAgent.ghost) || this.gc.tileInfo.GetTileData(this.agent.tr.position).dangerousToWalk) && !this.agent.tempDontMove && (Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) >= 5f || this.gc.tileInfo.GetTileData(this.agent.tr.position).dangerousToWalk || !this.gc.tileInfo.GetTileData(this.followingAgent.tr.position).dangerousToWalk))
			{
				if (Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) > this.followDistance || !this.agent.relationships.GetRelationship(this.followingAgent).HasLOS("360") || this.gc.tileInfo.GetTileData(this.agent.tr.position).dangerousToWalk)
				{
					GoalPathToObject goalPathToObject = new GoalPathToObject();
					goalPathToObject.pathToObject = this.followingAgent;
					this.brain.AddSubgoal(this, goalPathToObject);
				}
			}
		}
		if (this.agent.gang != 0 || this.agent.copBot || this.agent.guardingMayor)
		{
			this.agent.SetTraversable("NoDoors");
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.followingAgent != null)
		{
			string rel = this.agent.relationships.GetRel(this.followingAgent);
			if (rel == "Hateful")
			{
				this.followDistance = 0f;
			}
			else if (rel == "Annoyed")
			{
				this.followDistance = 1.6f;
			}
			else
			{
				this.followDistance = 2.2f;
			}
			if (this.agent.pathing == 0)
			{
				this.agent.movement.RotateToObject(this.followingAgent.go);
			}
			if (this.agent.pathing == 2)
			{
				if (this.followingAgent.isPlayer != 0)
				{
					this.agent.SetTraversable("AttackFlee");
				}
			}
			else if (this.agent.curTraversable == "AttackFlee")
			{
				if (this.agent.gang != 0 || this.agent.copBot || this.agent.guardingMayor)
				{
					this.agent.SetTraversable("NoDoors");
				}
				else
				{
					this.agent.SetTraversable("Normal");
				}
			}
			if ((Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) <= this.followDistance && (this.agent.relationships.GetRelationship(this.followingAgent).HasLOS(string.Empty) || this.followingAgent.ghost) && !this.gc.tileInfo.GetTileData(this.agent.tr.position).dangerousToWalk) || this.agent.tempDontMove || (Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) < 5f && !this.gc.tileInfo.GetTileData(this.agent.tr.position).dangerousToWalk && this.gc.tileInfo.GetTileData(this.followingAgent.tr.position).dangerousToWalk))
			{
				this.agent.movement.PathStop();
				this.brain.RemoveAllSubgoals(this);
				this.agent.agentInteractions.QuitEmploymentCheck(this.agent);
			}
			else if (this.agent.pathing == 0 && this.gc.tileInfo.GetTileData(this.agent.tr.position).dangerousToWalk && !this.agent.tempDontMove && !this.agent.relationships.GetRelationship(this.followingAgent).HasLOS("360"))
			{
				this.brain.RemoveAllSubgoals(this);
				this.agent.agentInteractions.QuitEmploymentCheck(this.agent);
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathfindingAI.DoMustChangeDirection();
		this.brain.RemoveAllSubgoals(this);
	}
}
