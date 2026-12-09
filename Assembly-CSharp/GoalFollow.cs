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
	}

	public override void Activate()
	{
		base.Activate();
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
		if (Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) > this.followDistance)
		{
			GoalPathToObject goalPathToObject = new GoalPathToObject();
			goalPathToObject.pathToObject = this.followingAgent;
			this.brain.AddSubgoal(this, goalPathToObject);
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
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
		if (Vector2.Distance(this.agent.tr.position, this.followingAgent.tr.position) <= this.followDistance && this.agent.relationships.RelDic[this.followingAgent.UID].HasLOS(string.Empty))
		{
			this.agent.movement.PathStop();
			this.brain.RemoveAllSubgoals(this);
			this.agent.agentInteractions.QuitEmploymentCheck(this.agent);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
