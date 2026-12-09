using System;

[Serializable]
public class GoalLockpickDoor : Goal
{
	public Agent workingForAgent;

	public GoalLockpickDoor()
	{
		this.goalName = "LockpickDoor";
	}

	public override void Activate()
	{
		base.Activate();
		GoalPathTo goalPathTo = new GoalPathTo();
		goalPathTo.pathToPosition = this.agent.assignedPos;
		this.brain.AddSubgoal(this, goalPathTo);
		GoalRotateToObject goalRotateToObject = new GoalRotateToObject();
		goalRotateToObject.playfieldObject = this.agent.assignedObject;
		this.brain.AddSubgoal(this, goalRotateToObject);
		GoalLockpickDoorReal goalLockpickDoorReal = new GoalLockpickDoorReal();
		this.brain.AddSubgoal(this, goalLockpickDoorReal);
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
	}
}
