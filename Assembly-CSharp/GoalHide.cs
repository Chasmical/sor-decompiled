using System;
using System.Collections.Generic;

[Serializable]
public class GoalHide : Goal
{
	public Agent fleeingAgent;

	public GoalHide()
	{
		this.goalName = "Hide";
		this.goalCode = goalType.Hide;
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("Normal");
	}

	public override void Process()
	{
		base.Process();
		List<Agent> hateList = this.agent.relationships.hateList;
		for (int i = 0; i < hateList.Count; i++)
		{
			Agent agent = hateList[i];
			if (agent.curTileData.prison == this.agent.curTileData.prison && agent.curTileData.chunkID == this.agent.curTileData.chunkID)
			{
				base.SetGoalState("Completed");
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
