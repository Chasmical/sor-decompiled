using System;

[Serializable]
public class GoalCombatEngage : Goal
{
	public PlayfieldObject battlingAgent;

	public GoalCombatEngage()
	{
		this.goalName = "CombatEngage";
	}

	public override void Activate()
	{
		base.Activate();
		this.agent.inCombat = true;
		this.agent.opponent = (Agent)this.battlingAgent;
		this.agent.hasOpponent = true;
		this.agent.combat.inMeleeRange = false;
		this.agent.combat.advanceRetreat = 0;
		this.agent.combat.avoidDanger = null;
	}

	public override void Process()
	{
		base.Process();
		this.agent.inCombat = true;
		this.agent.opponent = (Agent)this.battlingAgent;
		this.agent.hasOpponent = true;
		if (!this.agent.hasDanger)
		{
			this.gc.spawnerMain.SpawnDanger(this.agent, "ReallyMinor", "Large");
		}
		if (!this.battlingAgent.hasDanger)
		{
			this.gc.spawnerMain.SpawnDanger(this.battlingAgent, "ReallyMinor", "Large");
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.agent.inCombat = false;
		this.agent.opponent = null;
		this.agent.hasOpponent = false;
		this.agent.combat.inMeleeRange = false;
		this.agent.combat.NetworkinGunRange = false;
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
