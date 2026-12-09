using System;
using UnityEngine;

[Serializable]
public class GoalSitReal : Goal
{
	public GoalSitReal()
	{
		this.goalName = "SitReal";
	}

	public override void Activate()
	{
		base.Activate();
		if (Vector2.Distance(this.agent.startingPosition, this.agent.tr.position) < 0.64f)
		{
			this.agent.needsCurAngle = true;
			this.agent.curAngle = this.agent.tr.eulerAngles.z;
			this.agent.tr.position = this.agent.startingPosition;
			this.agent.rb.velocity = Vector2.zero;
			string startingDir = this.agent.startingDir;
			if (startingDir != null)
			{
				if (!(startingDir == "N"))
				{
					if (!(startingDir == "S"))
					{
						if (!(startingDir == "E"))
						{
							if (startingDir == "W")
							{
								this.agent.objectMultExtra.NetworksittingDir = 4;
							}
						}
						else
						{
							this.agent.objectMultExtra.NetworksittingDir = 3;
						}
					}
					else
					{
						this.agent.objectMultExtra.NetworksittingDir = 2;
					}
				}
				else
				{
					this.agent.objectMultExtra.NetworksittingDir = 1;
				}
			}
		}
	}

	public override void Process()
	{
		base.Process();
		if (this.agent.pathing == 0 && (float)this.agent.startingAngle != this.agent.curAngle)
		{
			this.agent.movement.RotateToAngleTransform((float)this.agent.startingAngle);
			this.agent.agentActive = false;
		}
		if (this.gc.justEndedLockdown)
		{
			base.SetGoalState("Completed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		if (!this.agent.dead)
		{
			this.agent.objectMultExtra.NetworksittingDir = 0;
		}
		this.agent.needsCurAngle = false;
	}
}
