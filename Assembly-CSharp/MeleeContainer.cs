using System;
using UnityEngine;

public class MeleeContainer : MonoBehaviour
{
	public Melee melee;

	public MeleeColliders meleeColliders;

	private void Awake()
	{
		this.melee = base.transform.GetChild(1).transform.GetChild(0).GetComponent<Melee>();
		this.meleeColliders = base.transform.GetChild(1).transform.GetChild(1).GetComponent<MeleeColliders>();
	}

	public void stopMeleeAnim()
	{
		if (!this.melee.successfullyBackstabbed && !this.melee.successfullySleepKilled)
		{
			if ((this.melee.agent.isPlayer == 0 || this.melee.agent.localPlayer) && !this.melee.agent.oma.superSpecialAbility && !this.melee.agent.statusEffects.hasTrait("FailedAttacksDontEndCamouflage"))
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
			this.meleeColliders.go.SetActive(true);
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
