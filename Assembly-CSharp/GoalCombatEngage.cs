using System;

[Serializable]
public class GoalCombatEngage : Goal
{
	public Agent battlingAgent;

	public GoalCombatEngage()
	{
		this.goalName = "CombatEngage";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.inCombat = true;
		this.agent.SetOpponent(this.battlingAgent);
		this.agent.combat.inMeleeRange = false;
		this.agent.combat.advanceRetreat = 0;
		this.agent.combat.avoidDanger = null;
	}

	public override void Process()
	{
		base.Process();
		this.agent.inCombat = true;
		this.agent.SetOpponent(this.battlingAgent);
		if (!this.agent.curTileData.arenaFloor)
		{
			if (!this.agent.hasDanger && !this.agent.warZoneAgent)
			{
				this.gc.spawnerMain.SpawnDanger(this.agent, "ReallyMinor", "Large");
			}
			if (!this.battlingAgent.hasDanger && !this.agent.warZoneAgent)
			{
				this.gc.spawnerMain.SpawnDanger(this.battlingAgent, "ReallyMinor", "Large");
			}
		}
		if ((this.gc.levelTheme == 4 || this.gc.loadLevel.hasLockdownWalls) && this.agent.enforcer && this.agent.curTileData.lockdownZone == this.battlingAgent.curTileData.lockdownZone && !this.agent.curTileData.lockdownWall && !this.agent.curTileData.dangerousToWalk && (AlarmButton.lockdownTimer < 5f || !this.gc.lockdown) && this.battlingAgent.isPlayer != 0)
		{
			this.agent.CauseLockdown();
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.inCombat = false;
		this.agent.SetOpponent(null);
		this.agent.combat.inMeleeRange = false;
		this.agent.oma.combatInGunRange = false;
		this.agent.combat.advanceRetreat = 0;
		this.agent.combat.avoidDanger = null;
		this.agent.combat.strafe = 0;
		this.agent.combat.holdingAttack = 0f;
		this.agent.combat.AIHold = 0f;
		this.agent.combat.meleeStrength = 0;
		this.agent.combat.meleeJustHitCooldown = 0f;
		this.agent.combat.meleeJustHitCloseCooldown = 0f;
		this.agent.combat.meleeJustBlockedCooldown = 0f;
		this.agent.pathing = 0;
		this.agent.SetFinalDestObject(null);
	}
}
