using System;
using UnityEngine;

[Serializable]
public class GoalPathToAgent : Goal
{
	public Agent pathToAgent;

	public GoalPathToAgent()
	{
		this.goalName = "PathToAgent";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetFinalDestPosition(this.pathToAgent.curPosition);
		this.agent.SetFinalDestObject(this.pathToAgent);
		this.agent.pathing = 1;
	}

	public override void Process()
	{
		base.Process();
		if (this.agent.oma.bodyGuarded && this.pathToAgent.isPlayer == 0)
		{
			ObjectReal objectReal = null;
			float num = 9999f;
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal2 = this.gc.objectRealList[i];
				if (objectReal2.objectName == "Counter")
				{
					float num2 = Vector2.Distance(objectReal2.tr.position, this.pathToAgent.tr.position);
					if (num2 < 0.84f && num2 < num)
					{
						objectReal = objectReal2;
						num = num2;
					}
				}
			}
			if (objectReal != null)
			{
				this.agent.SetFinalDestPosition(objectReal.tr.position);
				this.agent.SetFinalDestObject(objectReal);
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				if (Vector2.Distance(this.agent.tr.position, objectReal.tr.position) <= 0.32f)
				{
					base.SetGoalState("Completed");
					return;
				}
				if (this.agent.pathing == 2)
				{
					base.SetGoalState("Failed");
					return;
				}
			}
			else
			{
				this.agent.SetFinalDestPosition(this.pathToAgent.curPosition);
				this.agent.SetFinalDestObject(this.pathToAgent);
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				if (Vector2.Distance(this.agent.tr.position, this.pathToAgent.tr.position) <= 0.32f)
				{
					base.SetGoalState("Completed");
					return;
				}
				if (this.agent.pathing == 2)
				{
					base.SetGoalState("Failed");
					return;
				}
			}
		}
		else
		{
			this.agent.SetFinalDestPosition(this.pathToAgent.curPosition);
			this.agent.SetFinalDestObject(this.pathToAgent);
			if (this.agent.pathing != 2)
			{
				this.agent.pathing = 1;
			}
			if (Vector2.Distance(this.agent.tr.position, this.pathToAgent.tr.position) <= 0.32f)
			{
				base.SetGoalState("Completed");
				return;
			}
			if (this.agent.pathing == 2)
			{
				base.SetGoalState("Failed");
			}
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
	}
}
