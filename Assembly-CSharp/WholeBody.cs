using System;
using UnityEngine;

public class WholeBody : MonoBehaviour
{
	public GameController gc;

	public Agent agent;

	public Item damagerItem;

	private void Awake()
	{
	}

	public void FallOnGround()
	{
		if (this.damagerItem == null)
		{
			if (this.agent.localPlayer || (this.gc.serverPlayer && this.agent.isPlayer == 0))
			{
				this.agent.deathMethod = "Charge";
				this.agent.deathKiller = "Self";
				this.damagerItem.otherDamageMode = true;
				this.agent.Damage(this.agent);
				this.damagerItem.otherDamageMode = false;
			}
			this.gc.audioHandler.Play(this.agent, "ChargeLand");
		}
		else
		{
			if (this.agent.localPlayer || (this.gc.serverPlayer && this.agent.isPlayer == 0))
			{
				this.agent.slippedOnBananaPeel = true;
				this.damagerItem.otherDamageMode = true;
				this.agent.Damage(this.damagerItem);
				this.damagerItem.otherDamageMode = false;
			}
			if (this.gc.tutorial)
			{
				this.gc.tutorial.BananaPeeledResistanceLeader(this.agent);
			}
			this.gc.audioHandler.Play(this.agent, "SlipLand");
		}
	}

	public void GetUpFromGround()
	{
		this.agent.Networktripped = false;
		this.agent.justGotUp = true;
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.gc.playerControl.cantPressGameplayButtonsP[this.agent.isPlayer - 1] = 0;
		}
	}
}
