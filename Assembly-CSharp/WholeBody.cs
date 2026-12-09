using System;
using System.Collections;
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
			if (this.agent.localPlayer || !this.gc.serverPlayer || this.agent.isPlayer == 0)
			{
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
		this.agent.tripped = false;
		this.agent.trippedLocal = false;
		this.agent.justGotUp = true;
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Trip", 0, this.agent.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("Charge", 0, this.agent.isPlayer - 1);
			base.StartCoroutine(this.GetUpFromGround2());
		}
	}

	private IEnumerator GetUpFromGround2()
	{
		yield return null;
		this.gc.playerControl.SetCantPressGameplayButtons("Trip", 0, this.agent.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Charge", 0, this.agent.isPlayer - 1);
		yield break;
	}

	public void StopWholeBodyAnim()
	{
		this.agent.agentHitboxScript.wholeBodyAnim.enabled = false;
	}

	public void EndFall()
	{
		this.agent.agentHitboxScript.wholeBodyAnim.enabled = false;
		this.agent.agentHitboxScript.wholeBodyGo.SetActive(false);
	}
}
