using System;
using UnityEngine;

[Serializable]
public class GoalDoJob : Goal
{
	public Agent workingForAgent;

	public string curJob;

	public jobType curJobCode;

	public Vector3 assignedPos;

	public Agent assignedAgent;

	public ObjectReal assignedObject;

	public GoalDoJob()
	{
		this.goalName = "DoJob";
		this.goalCode = goalType.DoJob;
	}

	public override void Activate()
	{
		base.Activate();
		if (!this.agent.jobTransitioning)
		{
			this.agent.job = this.curJob;
			this.agent.jobCode = this.curJobCode;
		}
		if (this.curJob == "Follow")
		{
			this.agent.SetTraversable("Normal");
			GoalFollow goalFollow = new GoalFollow();
			if (this.workingForAgent != null)
			{
				goalFollow.followingAgent = this.workingForAgent;
			}
			else
			{
				goalFollow.followingAgent = this.agent.following;
			}
			this.brain.AddSubgoal(this, goalFollow);
		}
		else if (this.curJob == "Ruckus")
		{
			GoalRuckus goalRuckus = new GoalRuckus();
			this.brain.AddSubgoal(this, goalRuckus);
		}
		else if (this.curJob == "LockpickDoor")
		{
			GoalLockpickDoor goalLockpickDoor = new GoalLockpickDoor();
			this.brain.AddSubgoal(this, goalLockpickDoor);
		}
		else if (this.curJob == "HackSomething")
		{
			GoalHackSomething goalHackSomething = new GoalHackSomething();
			this.brain.AddSubgoal(this, goalHackSomething);
		}
		else if (this.curJob == "UseToilet" || this.curJob == "GetSupplies" || this.curJob == "GetDrugs" || this.curJob == "GetDrink" || this.curJob == "UseATM")
		{
			GoalBodyguardedDesire goalBodyguardedDesire = new GoalBodyguardedDesire();
			this.brain.AddSubgoal(this, goalBodyguardedDesire);
		}
		else if (this.curJob == "GoHere")
		{
			if (this.agent.slaveOwners.Count > 0)
			{
				this.agent.SetTraversable("NoDoors");
			}
			GoalPathTo goalPathTo = new GoalPathTo();
			goalPathTo.pathToPosition = this.assignedPos;
			this.brain.AddSubgoal(this, goalPathTo);
			GoalPause goalPause = new GoalPause();
			goalPause.pauseTime = 9999999f;
			this.brain.AddSubgoal(this, goalPause);
		}
		else if (this.curJob == "Attack")
		{
			this.agent.relationships.SetRel(this.agent.assignedAgent, "Hateful");
			this.agent.relationships.SetRelHate(this.agent.assignedAgent, 25);
			if (this.agent.assignedAgent.relationships.GetRel(this.agent) == "Aligned")
			{
				this.agent.assignedAgent.relationships.SetRel(this.agent, "Hateful");
				this.agent.assignedAgent.relationships.SetRelHate(this.agent, 25);
			}
			this.agent.SetTraversable("NoDoors");
			if (this.agent.assignedAgent.objectAgent)
			{
				if (this.agent.assignedAgent.assignedObjectReal != null && this.agent.assignedAgent.assignedObjectReal.dangerousAttackable)
				{
					this.agent.SetTraversable("AttackingDangerousObject");
				}
				GoalPathToObject goalPathToObject = new GoalPathToObject();
				goalPathToObject.pathToObject = this.agent.assignedAgent.assignedObjectReal.objectAgent;
				this.brain.AddSubgoal(this, goalPathToObject);
			}
			else
			{
				GoalPathToAgent goalPathToAgent = new GoalPathToAgent();
				goalPathToAgent.pathToAgent = this.agent.assignedAgent;
				this.brain.AddSubgoal(this, goalPathToAgent);
			}
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 2 && (this.curJob == "Attack" || this.curJob == "Ruckus" || this.curJob == "GoHere"))
		{
			this.brain.RemoveAllSubgoals(this);
			this.agent.job = string.Empty;
			this.agent.jobCode = jobType.None;
			this.agent.jobBig = string.Empty;
			this.agent.jobBigCode = jobType.None;
			this.agent.SayDialogue("CantPath");
			if (this.agent.assignedAgent != null && this.agent.assignedAgent.objectAgent)
			{
				this.agent.relationships.SetRel(this.agent.assignedAgent, "Neutral");
				this.agent.relationships.SetRelHate(this.agent.assignedAgent, 0);
			}
		}
		else if (this.assignedPos != Vector3.zero && this.agent.blockedByDoor == null && this.agent.finalDestPosition == Vector3.zero)
		{
			this.agent.SetFinalDestPosition(this.assignedPos);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		if (this.curJob == "Ruckus" || this.curJob == "HackSomething" || this.curJob == "LockpickDoor" || this.curJob == "UseToilet" || this.curJob == "GetSupplies" || this.curJob == "GetDrugs" || this.curJob == "GetDrink" || this.curJob == "UseATM")
		{
			this.agent.StartCoroutine(this.agent.JobTransition());
		}
		if (this.agent.following != null && this.agent.job == string.Empty)
		{
			this.agent.job = "Follow";
			this.agent.jobCode = jobType.Follow;
		}
		else
		{
			this.agent.job = string.Empty;
			this.agent.jobCode = jobType.None;
		}
		if (this.curJob == "Attack" && this.agent.curTraversable != "Normal")
		{
			this.agent.SetTraversable("Normal");
		}
	}
}
