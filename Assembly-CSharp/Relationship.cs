using System;
using UnityEngine;

[Serializable]
public class Relationship
{
	public Agent agent;

	public string relType;

	public string initialRelType;

	public string relBeforeRage;

	public float relHate;

	public float relHateBeforeRage;

	public string relBeforeRageOtherAgent;

	public int relStrikes;

	public Vector3 lastSawPosition;

	public float lastSawAngle;

	public float annoyedCountdown = 10f;

	public float distance;

	public bool hasLOS;

	public bool hasLOS360;

	public bool checkedLOS = true;

	public bool checkedLOS360 = true;

	public bool didLOS360Check;

	public bool LOS360CheckResult;

	public bool didDeadBodySearch;

	public bool sawProjectileWeapon;

	public bool saidStrike1;

	public bool saidStrike2;

	public bool didAnger;

	public bool didHostile;

	public bool sawUnderBox;

	public bool sawBecomeHidden;

	public bool secretHate;

	public int hitNumberOfTimes;

	public int hitNumberOfTimesInCombat;

	public int damageDone;

	public bool canBeSetBack = true;

	public int toldJoke;

	public bool HasLOS(string LOStype)
	{
		if (LOStype == "360")
		{
			if (this.checkedLOS360)
			{
				return this.hasLOS360;
			}
			return this.hasLOS360;
		}
		else
		{
			if (this.checkedLOS)
			{
				return this.hasLOS;
			}
			return this.hasLOS360;
		}
	}
}
