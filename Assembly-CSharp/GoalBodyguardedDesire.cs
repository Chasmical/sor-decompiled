using System;
using UnityEngine;

[Serializable]
public class GoalBodyguardedDesire : Goal
{
	public Agent workingForAgent;

	public GoalBodyguardedDesire()
	{
		this.goalName = "BodyguardedDesire";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("AttackFlee");
		if (this.agent.assignedObject != null)
		{
			GoalPathToObject goalPathToObject = new GoalPathToObject();
			goalPathToObject.pathToObject = this.agent.assignedObject;
			this.brain.AddSubgoal(this, goalPathToObject);
		}
		else if (this.agent.assignedAgent != null)
		{
			GoalPathToAgent goalPathToAgent = new GoalPathToAgent();
			goalPathToAgent.pathToAgent = this.agent.assignedAgent;
			this.brain.AddSubgoal(this, goalPathToAgent);
		}
		else
		{
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.agent.assignedPos;
			this.brain.AddSubgoal(this, goalPathTo);
		}
		GoalRotateToObject goalRotateToObject = new GoalRotateToObject();
		if (this.agent.assignedAgent != null)
		{
			goalRotateToObject.playfieldObject = this.agent.assignedAgent;
		}
		else if (this.agent.assignedObject != null)
		{
			goalRotateToObject.playfieldObject = this.agent.assignedObject;
		}
		this.brain.AddSubgoal(this, goalRotateToObject);
		GoalBodyguardedDesireReal goalBodyguardedDesireReal = new GoalBodyguardedDesireReal();
		this.brain.AddSubgoal(this, goalBodyguardedDesireReal);
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 1)
		{
			if (this.agent.assignedAgent != null)
			{
				relStatus relCode = this.agent.relationships.GetRelCode(this.agent.assignedAgent);
				relStatus relCode2 = this.agent.employer.relationships.GetRelCode(this.agent.assignedAgent);
				if (this.agent.assignedAgent.dead || relCode == relStatus.Annoyed || relCode == relStatus.Hostile || relCode2 == relStatus.Annoyed || relCode2 == relStatus.Hostile)
				{
					base.SetGoalState("Completed");
					this.agent.bodyguardedNeedTime = 0f;
				}
				else
				{
					float num = Vector2.Distance(this.agent.tr.position, this.agent.assignedAgent.tr.position);
					if (num <= 1.28f && this.agent.movement.HasLOSPosition360(this.agent.assignedAgent.tr.position))
					{
						this.brain.TerminateSubgoalType(this, "PathToAgent");
						this.brain.RemoveSubgoalType(this, "PathToAgent");
						this.agent.movement.RotateToAgent(this.agent.assignedAgent);
					}
				}
			}
			else if (this.agent.assignedObject != null)
			{
				if (this.agent.assignedObject.destroyed || !this.agent.assignedObject.functional)
				{
					base.SetGoalState("Completed");
					this.agent.bodyguardedNeedTime = 0f;
				}
				else
				{
					Debug.LogError("D");
					float num2 = Vector2.Distance(this.agent.tr.position, this.agent.assignedObject.tr.position);
					if (num2 <= 0.8f && this.agent.movement.HasLOSPosition360(this.agent.assignedObject.tr.position))
					{
						this.brain.TerminateSubgoalType(this, "PathToObject");
						this.brain.RemoveSubgoalType(this, "PathToObject");
						this.agent.movement.RotateToObject(this.agent.assignedObject);
					}
				}
			}
			else
			{
				float num3 = Vector2.Distance(this.agent.tr.position, this.agent.assignedPos);
				if (num3 <= 1.28f && this.agent.movement.HasLOSPosition360(this.agent.assignedPos))
				{
					this.brain.TerminateSubgoalType(this, "PathTo");
					this.brain.RemoveSubgoalType(this, "PathTo");
					this.agent.movement.RotateToPosition(this.agent.assignedPos);
				}
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.SetTraversable("Normal");
	}
}
