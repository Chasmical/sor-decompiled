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

	public bool justWentHostileLOS;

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

	public bool blockedFromPathing;

	public void RevertRelationship(bool revertLight)
	{
		if (!revertLight)
		{
			this.agent = null;
			this.thisAgent = null;
			this.relType = "";
			this.initialRelType = "";
		}
		else
		{
			this.relType = "Neutral";
			this.initialRelType = "Neutral";
		}
		this.relBeforeRage = "Neutral";
		this.relBeforeRageOtherAgent = "Neutral";
		this.relTypeCode = relStatus.Neutral;
		this.initialRelTypeCode = relStatus.Neutral;
		this.relBeforeRageCode = relStatus.Neutral;
		this.relBeforeRageOtherAgentCode = relStatus.Neutral;
		this.relHate = 0f;
		this.relHateBeforeRage = 0f;
		this.relStrikes = 0;
		this.lastSawPosition = Vector3.zero;
		this.lastSawAngle = 0f;
		this.annoyedCountdown = 10f;
		this.distance = 0f;
		this.hasLOS = false;
		this.hasLOS360 = false;
		this.checkedLOS = true;
		this.checkedLOS360 = true;
		this.didLOS360Check = false;
		this.LOS360CheckResult = false;
		this.didDeadBodySearch = false;
		this.sawProjectileWeapon = false;
		this.saidStrike1 = false;
		this.saidStrike2 = false;
		this.didAnger = false;
		this.didHostile = false;
		this.sawUnderBox = false;
		this.sawBecomeHidden = false;
		this.secretHate = false;
		this.mechHate = false;
		this.justWentHostileLOS = false;
		this.didCologne = false;
		this.hitNumberOfTimes = 0;
		this.hitNumberOfTimesInCombat = 0;
		this.waterHitNumberOfTimes = 0;
		this.damageDone = 0;
		this.canBeSetBack = true;
		this.toldJoke = 0;
		this.randomPeopleAligned = false;
		this.lastSawTimer = 0;
		this.brainCyclesSinceLastHomeCheck = 0;
		this.lastHomeCheckDistance = 0f;
		this.blockedFromPathing = false;
	}

	public Relationship CopyRelationship()
	{
		return new Relationship
		{
			agent = this.agent,
			thisAgent = this.thisAgent,
			relType = this.relType,
			initialRelType = this.initialRelType,
			relBeforeRage = this.relBeforeRage,
			relBeforeRageOtherAgent = this.relBeforeRageOtherAgent,
			relTypeCode = this.relTypeCode,
			initialRelTypeCode = this.initialRelTypeCode,
			relBeforeRageCode = this.relBeforeRageCode,
			relBeforeRageOtherAgentCode = this.relBeforeRageOtherAgentCode,
			relHate = this.relHate,
			relHateBeforeRage = this.relHateBeforeRage,
			relStrikes = this.relStrikes,
			lastSawPosition = this.lastSawPosition,
			lastSawAngle = this.lastSawAngle,
			annoyedCountdown = this.annoyedCountdown,
			distance = this.distance,
			hasLOS = this.hasLOS,
			hasLOS360 = this.hasLOS360,
			checkedLOS = this.checkedLOS,
			checkedLOS360 = this.checkedLOS360,
			didLOS360Check = this.didLOS360Check,
			LOS360CheckResult = this.LOS360CheckResult,
			didDeadBodySearch = this.didDeadBodySearch,
			sawProjectileWeapon = this.sawProjectileWeapon,
			saidStrike1 = this.saidStrike1,
			saidStrike2 = this.saidStrike2,
			didAnger = this.didAnger,
			didHostile = this.didHostile,
			sawUnderBox = this.sawUnderBox,
			sawBecomeHidden = this.sawBecomeHidden,
			secretHate = this.secretHate,
			mechHate = this.mechHate,
			didCologne = this.didCologne,
			hitNumberOfTimes = this.hitNumberOfTimes,
			hitNumberOfTimesInCombat = this.hitNumberOfTimesInCombat,
			waterHitNumberOfTimes = this.waterHitNumberOfTimes,
			damageDone = this.damageDone,
			canBeSetBack = this.canBeSetBack,
			toldJoke = this.toldJoke,
			randomPeopleAligned = this.randomPeopleAligned,
			lastSawTimer = this.lastSawTimer,
			brainCyclesSinceLastHomeCheck = this.brainCyclesSinceLastHomeCheck,
			lastHomeCheckDistance = this.lastHomeCheckDistance,
			blockedFromPathing = this.blockedFromPathing
		};
	}

	public bool HasLOS(string LOStype)
	{
		if (LOStype == "360")
		{
			bool flag = this.checkedLOS360;
			return this.hasLOS360;
		}
		if (this.checkedLOS)
		{
			return this.hasLOS;
		}
		return this.hasLOS360;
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
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1010043477U)
			{
				if (num != 349383493U)
				{
					if (num != 496911006U)
					{
						if (num != 1010043477U)
						{
							return;
						}
						if (!(text == "Annoyed"))
						{
							return;
						}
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
							return;
						}
					}
					else
					{
						if (!(text == "Friendly"))
						{
							return;
						}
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
							return;
						}
					}
				}
				else
				{
					if (!(text == "Submissive"))
					{
						return;
					}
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
				}
			}
			else if (num <= 2585414354U)
			{
				if (num != 1601273208U)
				{
					if (num != 2585414354U)
					{
						return;
					}
					if (!(text == "Loyal"))
					{
						return;
					}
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
						return;
					}
				}
				else
				{
					if (!(text == "Hateful"))
					{
						return;
					}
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
						return;
					}
				}
			}
			else if (num != 3912435576U)
			{
				if (num != 4158382975U)
				{
					return;
				}
				if (!(text == "Aligned"))
				{
					return;
				}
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
					return;
				}
			}
			else
			{
				if (!(text == "Neutral"))
				{
					return;
				}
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
					return;
				}
			}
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
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1010043477U)
			{
				if (num != 349383493U)
				{
					if (num != 496911006U)
					{
						if (num != 1010043477U)
						{
							return;
						}
						if (!(text == "Annoyed"))
						{
							return;
						}
						this.initialRelTypeCode = relStatus.Annoyed;
						return;
					}
					else
					{
						if (!(text == "Friendly"))
						{
							return;
						}
						this.initialRelTypeCode = relStatus.Friendly;
						return;
					}
				}
				else
				{
					if (!(text == "Submissive"))
					{
						return;
					}
					this.initialRelTypeCode = relStatus.Submissive;
				}
			}
			else if (num <= 2585414354U)
			{
				if (num != 1601273208U)
				{
					if (num != 2585414354U)
					{
						return;
					}
					if (!(text == "Loyal"))
					{
						return;
					}
					this.initialRelTypeCode = relStatus.Loyal;
					if (!this.thisAgent.relationships.loyalList.Contains(this.agent))
					{
						this.thisAgent.relationships.loyalList.Add(this.agent);
						this.thisAgent.relationships.alignedLoyalList.Add(this.agent);
						return;
					}
				}
				else
				{
					if (!(text == "Hateful"))
					{
						return;
					}
					this.initialRelTypeCode = relStatus.Hostile;
					if (!this.thisAgent.relationships.hateList.Contains(this.agent))
					{
						this.thisAgent.relationships.hateList.Add(this.agent);
						return;
					}
				}
			}
			else if (num != 3912435576U)
			{
				if (num != 4158382975U)
				{
					return;
				}
				if (!(text == "Aligned"))
				{
					return;
				}
				this.initialRelTypeCode = relStatus.Aligned;
				if (!this.thisAgent.relationships.alignedList.Contains(this.agent))
				{
					this.thisAgent.relationships.alignedList.Add(this.agent);
					this.thisAgent.relationships.alignedLoyalList.Add(this.agent);
					return;
				}
			}
			else
			{
				if (!(text == "Neutral"))
				{
					return;
				}
				this.initialRelTypeCode = relStatus.Neutral;
				return;
			}
		}
	}

	public void SetBlockedFromPathing()
	{
		this.blockedFromPathing = true;
		this.thisAgent.checkBlockedFromPathing = true;
	}
}
