using System;
using UnityEngine;

public class MeleeContainer : MonoBehaviour
{
	public Melee melee;

	private void Start()
	{
		this.melee = base.transform.GetChild(1).transform.GetChild(0).GetComponent<Melee>();
	}

	public void stopMeleeAnim()
	{
		if (!this.melee.successfullyBackstabbed)
		{
			if ((this.melee.agent.isPlayer == 0 || this.melee.agent.localPlayer) && !this.melee.agent.objectMultExtraVars.superSpecialAbility && !this.melee.agent.statusEffects.hasTrait("FailedAttacksDontEndCamouflage"))
			{
				this.melee.agent.statusEffects.RemoveInvisibleLimited();
			}
		}
		this.melee.meleeHitbox.SetDisabled();
	}

	public void SetCanDamage()
	{
		if (!this.melee.throwing)
		{
			this.melee.canDamage = true;
			this.melee.boxCollider2D.enabled = true;
		}
	}

	public void SetCantDamage()
	{
		this.melee.canDamage = false;
		this.melee.canMove = true;
		this.melee.specialLunge = false;
	}

	public void SetCanAttackAgain()
	{
		this.melee.agent.weaponCooldown = 0f;
		this.melee.canAttackAgain = true;
	}

	public void SetCanMove()
	{
		this.melee.canMove = true;
	}
}
