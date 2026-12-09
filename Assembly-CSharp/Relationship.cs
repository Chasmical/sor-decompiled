using System;
using UnityEngine;

[Serializable]
public class Relationship
{
	public Agent agent;

	public Agent thisAgent;

	public string relType;

	public string initialRelType;

	public string relBeforeRage;

	public string relBeforeRageOtherAgent;

	public relStatus relTypeCode;

	public relStatus initialRelTypeCode;

	public relStatus relBeforeRageCode;

	public relStatus relBeforeRageOtherAgentCode;

	public float relHate;

	public float relHateBeforeRage;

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

	public bool mechHate;

	public bool didCologne;

	public int hitNumberOfTimes;

	public int hitNumberOfTimesInCombat;

	public int waterHitNumberOfTimes;

	public int damageDone;

	public bool canBeSetBack = true;

	public int toldJoke;

	public bool randomPeopleAligned;

	public int lastSawTimer;

	public int brainCyclesSinceLastHomeCheck;

	public float lastHomeCheckDistance;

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

	public void SetRelType(string myRelType)
	{
		relStatus relStatus = this.relTypeCode;
		if (this.agent.dontChangeRelationships || this.thisAgent.dontChangeRelationships)
		{
			this.relType = "Neutral";
		}
		else
		{
			this.relType = myRelType;
		}
		string text = this.relType;
		switch (text)
		{
		case "Neutral":
			this.relTypeCode = relStatus.Neutral;
			if (relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal)
			{
				this.thisAgent.relationships.loyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal || relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedLoyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Hostile)
			{
				this.thisAgent.relationships.hateList.Remove(this.agent);
			}
			break;
		case "Aligned":
			this.relTypeCode = relStatus.Aligned;
			if (!this.thisAgent.relationships.alignedList.Contains(this.agent))
			{
				this.thisAgent.relationships.alignedList.Add(this.agent);
				this.thisAgent.relationships.alignedLoyalList.Add(this.agent);
			}
			if (relStatus == relStatus.Loyal)
			{
				this.thisAgent.relationships.loyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Hostile)
			{
				this.thisAgent.relationships.hateList.Remove(this.agent);
			}
			break;
		case "Loyal":
			this.relTypeCode = relStatus.Loyal;
			this.thisAgent.relationships.alignedList.Remove(this.agent);
			if (!this.thisAgent.relationships.loyalList.Contains(this.agent))
			{
				this.thisAgent.relationships.loyalList.Add(this.agent);
				this.thisAgent.relationships.alignedLoyalList.Add(this.agent);
			}
			if (relStatus == relStatus.Hostile)
			{
				this.thisAgent.relationships.hateList.Remove(this.agent);
			}
			break;
		case "Friendly":
			this.relTypeCode = relStatus.Friendly;
			if (relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal)
			{
				this.thisAgent.relationships.loyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal || relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedLoyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Hostile)
			{
				this.thisAgent.relationships.hateList.Remove(this.agent);
			}
			break;
		case "Annoyed":
			this.relTypeCode = relStatus.Annoyed;
			if (relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal)
			{
				this.thisAgent.relationships.loyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal || relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedLoyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Hostile)
			{
				this.thisAgent.relationships.hateList.Remove(this.agent);
			}
			break;
		case "Hateful":
			this.relTypeCode = relStatus.Hostile;
			if (relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal)
			{
				this.thisAgent.relationships.loyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal || relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedLoyalList.Remove(this.agent);
			}
			if (!this.thisAgent.relationships.hateList.Contains(this.agent))
			{
				this.thisAgent.relationships.hateList.Add(this.agent);
			}
			break;
		case "Submissive":
			this.relTypeCode = relStatus.Submissive;
			if (relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal)
			{
				this.thisAgent.relationships.loyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Loyal || relStatus == relStatus.Aligned)
			{
				this.thisAgent.relationships.alignedLoyalList.Remove(this.agent);
			}
			if (relStatus == relStatus.Hostile)
			{
				this.thisAgent.relationships.hateList.Remove(this.agent);
			}
			break;
		}
	}

	public void SetInitialRelType(string myRelType)
	{
		if (this.agent.dontChangeRelationships)
		{
			this.relType = "Neutral";
		}
		else
		{
			this.initialRelType = myRelType;
		}
		string text = this.initialRelType;
		switch (text)
		{
		case "Neutral":
			this.initialRelTypeCode = relStatus.Neutral;
			break;
		case "Aligned":
			this.initialRelTypeCode = relStatus.Aligned;
			if (!this.thisAgent.relationships.alignedList.Contains(this.agent))
			{
				this.thisAgent.relationships.alignedList.Add(this.agent);
				this.thisAgent.relationships.alignedLoyalList.Add(this.agent);
			}
			break;
		case "Loyal":
			this.initialRelTypeCode = relStatus.Loyal;
			if (!this.thisAgent.relationships.loyalList.Contains(this.agent))
			{
				this.thisAgent.relationships.loyalList.Add(this.agent);
				this.thisAgent.relationships.alignedLoyalList.Add(this.agent);
			}
			break;
		case "Friendly":
			this.initialRelTypeCode = relStatus.Friendly;
			break;
		case "Annoyed":
			this.initialRelTypeCode = relStatus.Annoyed;
			break;
		case "Hateful":
			this.initialRelTypeCode = relStatus.Hostile;
			if (!this.thisAgent.relationships.hateList.Contains(this.agent))
			{
				this.thisAgent.relationships.hateList.Add(this.agent);
			}
			break;
		case "Submissive":
			this.initialRelTypeCode = relStatus.Submissive;
			break;
		}
	}
}
