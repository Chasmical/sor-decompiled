using System;
using UnityEngine;

[Serializable]
public class GoalCommitArson : Goal
{
	public ObjectReal arsonObject;

	public GoalCommitArson()
	{
		this.goalName = "CommitArson";
		this.goalCode = goalType.CommitArson;
		this.baseGoal = true;
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.SetTraversable("AttackFlee");
		GoalPathTo goalPathTo = new GoalPathTo();
		goalPathTo.pathToPosition = this.arsonObject.tr.position;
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
		if (this.arsonObject != null && Vector2.Distance(this.agent.tr.position, this.arsonObject.tr.position) < 4f && this.agent.movement.HasLOSPosition(this.arsonObject.curPosition, "360"))
		{
			this.brain.RemoveAllSubgoals(this);
			if (this.agent.inventory.HasItem("MolotovCocktail"))
			{
				bool flag = true;
				if (this.agent.inventory.equippedWeapon != null && this.agent.inventory.equippedWeapon.invItemName == "MolotovCocktail")
				{
					flag = false;
				}
				if (flag)
				{
					this.agent.inventory.EquipWeapon(this.agent.inventory.FindItem("MolotovCocktail"), false);
				}
				this.agent.opponent = this.arsonObject.objectAgent;
				this.agent.gun.CheckAttack(false);
				this.agent.didArson = true;
				this.agent.curArsonTarget = null;
				this.arsonObject = null;
				this.agent.movement.PathStop();
			}
		}
		if (this.agent.pathing == 2 || this.gc.wanderersNeedRepath)
		{
			this.agent.curArsonTarget = null;
			this.brain.RemoveAllSubgoals(this);
		}
		if (this.arsonObject != null)
		{
			this.agent.SetFinalDestPosition(this.arsonObject.curPosition);
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
	}
}
