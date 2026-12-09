using System;
using UnityEngine;

[Serializable]
public class GoalWalkToExit : Goal
{
	public PlayfieldObject myObject;

	public Vector3 myFinalDestPosition;

	public bool escorting;

	public GoalWalkToExit()
	{
		this.goalName = "WalkToExit";
		this.goalCode = goalType.WalkToExit;
	}

	public override void Activate()
	{
		base.Activate();
		this.myFinalDestPosition = new Vector3(this.myObject.tr.position.x, this.myObject.tr.position.y - 0.32f, this.myObject.tr.position.z);
		this.agent.SetFinalDestPosition(this.myFinalDestPosition);
		this.agent.SetFinalDestObject(this.myObject);
		this.agent.pathing = 1;
		this.agent.SetTraversable("AttackFlee");
	}

	public override void Process()
	{
		base.Process();
		this.agent.SetFinalDestPosition(this.myFinalDestPosition);
		this.agent.SetFinalDestObject(this.myObject);
		if (this.agent.pathing != 2)
		{
			this.agent.pathing = 1;
		}
		if (Vector2.Distance(this.agent.tr.position, this.myFinalDestPosition) <= 0.64f)
		{
			base.SetGoalState("Completed");
			for (int i = 0; i < this.agent.inventory.InvItemList.Count; i++)
			{
				InvItem invItem = this.agent.inventory.InvItemList[i];
				if (invItem.questItem || invItem.invItemName == "Key" || invItem.invItemName == "KeyCard" || invItem.invItemName == "SafeCombination")
				{
					this.agent.inventory.DropItem(invItem);
				}
			}
			this.agent.reachedExit = true;
			this.agent.statusEffects.RemoveAllStatusEffectsNotBetweenLevels();
			this.agent.SpawnParticleEffect("Spawn", this.agent.tr.position);
			this.gc.audioHandler.Play(this.agent, "SpawnOnClients");
			this.agent.GetComponent<CircleCollider2D>().enabled = false;
			this.agent.statusEffects.Disappear();
			this.agent.objectMult.Disappear();
			if (this.gc.serverPlayer && this.agent.danger != null)
			{
				this.agent.danger.DestroyLate();
			}
			this.agent.fakeDead = true;
			if (this.escorting)
			{
				this.agent.SetFollowing(null);
				this.agent.SetEmployer(null);
				this.agent.slaveOwners.Clear();
				this.gc.playerAgent.objectMult.ChangeSlaveOwners(this.agent);
				this.agent.inventory.ClearInventory(true);
			}
		}
		else if (this.agent.pathing == 2)
		{
			base.SetGoalState("Failed");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
		this.agent.SetTraversable("Normal");
	}
}
