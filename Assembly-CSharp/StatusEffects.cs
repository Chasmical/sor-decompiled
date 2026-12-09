using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.Networking;

public class StatusEffects : MonoBehaviour
{
	private GameController gc;

	public GameResources gr;

	public Agent agent;

	private HealthBar healthBar;

	private HealthBar healthBar2;

	public StatusEffectDisplay myStatusEffectDisplay;

	public StatusEffectDisplay myTraitDisplay;

	public List<StatusEffect> StatusEffectList = new List<StatusEffect>();

	public List<Trait> TraitList = new List<Trait>();

	public bool playedPlayerDeath;

	public bool ignoreInvincible;

	public bool hadSuperSpecialAbilityPossess;

	public bool clientMechTransforming;

	public int savedLaserAmmo = -1;

	public string previousChargeLevel;

	public int previousChargeTime;

	public int previousAddictTime = -10;

	public GameObject electrocutionParticles;

	public Coroutine destroySoonCoroutine;

	public bool dontDoBloodExplosion;

	public bool slaveHelmetGonnaBlow;

	private Coroutine respawnAsGhostCoroutine;

	public bool justRevived;

	public bool killProfiterActivated;

	public int killProfiterCharges;

	public int killProfiterAmmoCount;

	private bool removeStatusEffectOnUpdate;

	public float timeSinceLastDamaged;

	public float timeSinceLastShot;

	public bool removingAllStatusEffects;

	public bool removingAllTraits;

	public bool justExitedBox;

	public bool justTempExitedBox;

	private Coroutine biteCoroutine;

	private Coroutine cannibalizeCoroutine;

	private Coroutine biteCannibalizeCancelCheckCoroutine;

	public bool makingJoke;

	public List<Agent> jokeAgents = new List<Agent>();

	public int numPeopleToldJoke;

	public int numPeopleJokeBeforeJoin = -1;

	public List<Agent> haters = new List<Agent>();

	public List<Agent> annoyeders = new List<Agent>();

	public bool customShapeShifter;

	public string customShapeShifterOriginalName;

	public List<Trait> tempTraitList = new List<Trait>();

	public List<Trait> tempTraitListPossessed1 = new List<Trait>();

	public List<Trait> tempTraitListPossessed2 = new List<Trait>();

	public bool tempTraitListFilled;

	public string agentInMech;

	public SaveCharacterData agentInMechCustomCharacterData;

	public bool recentlyPossessed;

	public bool recentlyDepossessed;

	public float storedTransformHealth;

	private int mechTiedToPlayerTemp;

	public bool zombieResurrecting;

	public PlayfieldObject specialAttackAimObject;

	public bool startedSpecialAbilityInterfaceCheck;

	public bool startedRechargeSpecialAbility;

	public bool rechargesSpecialAbility;

	public void RevertAllVars()
	{
		this.StatusEffectList.Clear();
		this.TraitList.Clear();
		this.playedPlayerDeath = false;
		this.dontDoBloodExplosion = false;
		this.slaveHelmetGonnaBlow = false;
		this.justRevived = false;
		this.killProfiterActivated = false;
		this.killProfiterCharges = 0;
		this.timeSinceLastDamaged = 0f;
		this.timeSinceLastShot = 0f;
		this.removingAllStatusEffects = false;
		this.removingAllTraits = false;
		this.justExitedBox = false;
		this.justTempExitedBox = false;
		this.makingJoke = false;
		this.jokeAgents.Clear();
		this.numPeopleToldJoke = 0;
		this.numPeopleJokeBeforeJoin = 0;
		this.tempTraitList.Clear();
		this.tempTraitListFilled = false;
		this.agentInMech = "";
		this.agentInMechCustomCharacterData = null;
		this.tempTraitListPossessed1.Clear();
		this.tempTraitListPossessed2.Clear();
		this.recentlyPossessed = false;
		this.recentlyDepossessed = false;
		this.storedTransformHealth = 0f;
		this.zombieResurrecting = false;
		this.specialAttackAimObject = null;
		this.haters.Clear();
		this.annoyeders.Clear();
		this.startedSpecialAbilityInterfaceCheck = false;
		this.rechargesSpecialAbility = false;
		this.startedRechargeSpecialAbility = false;
		this.hadSuperSpecialAbilityPossess = false;
		this.customShapeShifter = false;
		this.customShapeShifterOriginalName = "";
		this.killProfiterAmmoCount = 0;
		this.respawnAsGhostCoroutine = null;
		this.destroySoonCoroutine = null;
		this.biteCoroutine = null;
		this.cannibalizeCoroutine = null;
		this.biteCannibalizeCancelCheckCoroutine = null;
		this.clientMechTransforming = false;
		this.previousChargeLevel = "";
		this.previousChargeTime = 0;
		this.previousAddictTime = -10;
		this.mechTiedToPlayerTemp = 0;
		this.savedLaserAmmo = -1;
		base.StopAllCoroutines();
		base.CancelInvoke();
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.agent = base.GetComponent<Agent>();
	}

	private void Start()
	{
		if (this.agent == this.gc.playerAgent)
		{
			this.healthBar = this.gc.nonClickableGUI.GetComponentInChildren<HealthBar>();
			this.myStatusEffectDisplay = this.gc.nonClickableGUI.transform.Find("StatusEffectDisplay").GetComponentInChildren<StatusEffectDisplay>();
			this.myTraitDisplay = this.gc.nonClickableGUI.transform.Find("TraitDisplay").GetComponent<StatusEffectDisplay>();
		}
		else if (this.agent == this.gc.playerAgent2)
		{
			this.healthBar = this.gc.nonClickableGUI2.GetComponentInChildren<HealthBar>();
			this.myStatusEffectDisplay = this.gc.nonClickableGUI2.transform.Find("StatusEffectDisplay").GetComponentInChildren<StatusEffectDisplay>();
			this.myTraitDisplay = this.gc.nonClickableGUI2.transform.Find("TraitDisplay").GetComponentInChildren<StatusEffectDisplay>();
		}
		else if (this.agent == this.gc.playerAgent3)
		{
			this.healthBar = this.gc.nonClickableGUI3.GetComponentInChildren<HealthBar>();
			this.myStatusEffectDisplay = this.gc.nonClickableGUI3.transform.Find("StatusEffectDisplay").GetComponentInChildren<StatusEffectDisplay>();
			this.myTraitDisplay = this.gc.nonClickableGUI3.transform.Find("TraitDisplay").GetComponentInChildren<StatusEffectDisplay>();
		}
		else if (this.agent == this.gc.playerAgent4)
		{
			this.healthBar = this.gc.nonClickableGUI4.GetComponentInChildren<HealthBar>();
			this.myStatusEffectDisplay = this.gc.nonClickableGUI4.transform.Find("StatusEffectDisplay").GetComponentInChildren<StatusEffectDisplay>();
			this.myTraitDisplay = this.gc.nonClickableGUI4.transform.Find("TraitDisplay").GetComponentInChildren<StatusEffectDisplay>();
		}
		base.StartCoroutine(this.RetrieveStatusEffects());
	}

	public void RecycleStart()
	{
		base.StartCoroutine(this.RetrieveStatusEffects());
	}

	public IEnumerator RetrieveStatusEffects()
	{
		if (!this.gc.serverPlayer && this.agent.playerColor == 1)
		{
			while (this.agent.playerColor == 1 && (!this.gc.loadLevel.creatingMultPlayerAgent || !this.gc.loadLevel.passedFirstLevelClient))
			{
				yield return null;
			}
		}
		if (this.gc.multiplayerMode && this.agent.playerColor != 0 && (this.gc.sessionData.gotData || (this.gc.clientRestoringCharacter && this.agent == this.gc.playerAgent)) && this.gc.sessionData.filled[this.agent.playerColor])
		{
			this.gc.sessionData.RetrieveStatusEffects(this.agent.playerColor, this.agent);
		}
		else if (this.agent.isPlayer > 0 && this.gc.sessionData.gotData && this.agent.localPlayer && (!this.gc.fourPlayerMode || this.gc.sessionData.fourPlayerActive[this.agent.isPlayer - 1]))
		{
			this.gc.sessionData.RetrieveStatusEffects(this.agent.isPlayer, null);
		}
		else if (this.agent.npcFromPreviousLevel > 0)
		{
			this.gc.sessionData.RetrieveStatusEffects(this.agent.npcFromPreviousLevel, this.agent);
		}
		yield break;
	}

	public void ChangeHealth(float healthNum)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.ChangeHealth(healthNum, null, networkInstanceId, -999f, "", 0);
	}

	public void ChangeHealth(float healthNum, PlayfieldObject damagerObject)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.ChangeHealth(healthNum, damagerObject, networkInstanceId, -999f, damagerObject.objectName, 0);
	}

	public void ChangeHealth(float healthNum, PlayfieldObject damagerObject, NetworkInstanceId cameFromClient, float clientFinalHealthNum, string damagerObjectName, byte extraVar)
	{
		if (this.agent.teleporting && !this.agent.skillPoints.justGainedLevel)
		{
			return;
		}
		if (this.agent.ghost && this.agent.skillPoints.justGainedLevel)
		{
			return;
		}
		if (this.agent.dead && this.agent.skillPoints.justGainedLevel && !this.agent.teleporting && !this.agent.suicided && !this.agent.finishedLevel && !this.agent.finishedLevelImmediate && !this.agent.finishedLevelImmediateMult && !this.agent.finishedLevelRealMult && !this.agent.oma.finishedLevel)
		{
			return;
		}
		if ((this.agent.finishedLevel || this.agent.finishedLevelImmediate || this.agent.finishedLevelImmediateMult || this.agent.finishedLevelRealMult || this.agent.oma.finishedLevel) && !this.agent.suicided && healthNum < 0f)
		{
			return;
		}
		if (this.agent.butlerBot || this.agent.hologram || (this.agent.mechEmpty && healthNum < 0f))
		{
			return;
		}
		if (this.gc.cinematic && this.gc.loadLevel.LevelContainsMayor())
		{
			return;
		}
		float num = healthNum;
		bool flag = false;
		bool flag2 = false;
		if (healthNum < 0f)
		{
			float num2 = 0f;
			if (this.hasStatusEffect("Invincible") && !this.ignoreInvincible)
			{
				if (this.gc.debugMode)
				{
					num2 = healthNum;
				}
				healthNum = 0f;
			}
			if ((this.agent.oma.superSpecialAbility || this.hasTrait("ChargeNoHealthLoss")) && this.agent.chargingForward && !this.agent.suiciding && !this.agent.suicided)
			{
				healthNum = (float)((int)(healthNum * 0.4f));
			}
			if (this.agent.oma.hidden && !this.GotStatusEffectDamage())
			{
				this.BecomeNotHidden();
			}
			if (damagerObject != null)
			{
				flag2 = true;
				this.ExitBox(true);
				if (!this.agent.oma.superSpecialAbility && !this.hasTrait("BumpsDontEndCamouflage"))
				{
					this.RemoveInvisibleLimited();
				}
			}
			if (this.agent.isPlayer > 0)
			{
				this.gc.playerControl.Vibrate(this.agent.isPlayer, Mathf.Clamp(-healthNum / 100f + 0.05f, 0f, 0.25f), Mathf.Clamp(-healthNum / 132f + 0.05f, 0f, 0.2f));
			}
			if (this.agent.justHitByAgent2 != null && this.agent.justHitByAgent2 != this.agent)
			{
				Relationship relationship = this.agent.relationships.GetRelationship(this.agent.justHitByAgent2);
				Relationship relationship2 = this.agent.justHitByAgent2.relationships.GetRelationship(this.agent);
				if (relationship != null && relationship2 != null)
				{
					if (!this.agent.justHitByAgent2.objectAgent && this.agent.deathMethod != "Bite" && !this.agent.oma.mindControlled && !this.agent.justHitByAgent2.oma.mindControlled)
					{
						bool flag3 = false;
						bool flag4 = true;
						if (flag2)
						{
							if (damagerObject.playfieldObjectType == "Explosion")
							{
								if (((Explosion)damagerObject).explosionType != "Normal")
								{
									flag4 = false;
								}
							}
							else if (damagerObject.playfieldObjectType == "Fire")
							{
								flag4 = false;
							}
						}
						if (flag4 && healthNum < 0f)
						{
							if (this.agent.isPlayer > 0 && this.agent.justHitByAgent2.isPlayer > 0 && !this.gc.pvp)
							{
								healthNum = 0f;
								flag = true;
							}
							else
							{
								if ((relationship.relTypeCode == relStatus.Aligned || relationship.relTypeCode == relStatus.Loyal) && this.agent.isPlayer == 0 && !this.agent.dead && healthNum != -200f)
								{
									healthNum = (float)Mathf.Clamp((int)(healthNum / 3f), -1000, -1);
									flag3 = true;
								}
								if ((relationship2.relTypeCode == relStatus.Aligned || relationship2.relTypeCode == relStatus.Loyal) && this.agent.justHitByAgent2.isPlayer == 0 && !this.agent.dead && healthNum != -200f && !flag3)
								{
									healthNum = (float)Mathf.Clamp((int)(healthNum / 3f), -1000, -1);
								}
							}
						}
					}
					if (!this.agent.suicided)
					{
						if (this.hasTrait("ChanceAttacksDoZeroDamage2"))
						{
							int num3 = this.agent.DetermineLuck(10, "ChanceAttacksDoZeroDamage", true);
							if (this.gc.percentChance(num3))
							{
								healthNum = 0f;
							}
						}
						else if (this.hasTrait("ChanceAttacksDoZeroDamage"))
						{
							int num4 = this.agent.DetermineLuck(5, "ChanceAttacksDoZeroDamage", true);
							if (this.gc.percentChance(num4))
							{
								healthNum = 0f;
							}
						}
					}
					if (this.gc.serverPlayer)
					{
						if (this.agent.hasStealingFromAgent && this.agent.justHitByAgent2 == this.agent.stealingFromAgent)
						{
							this.agent.SetDefaultGoal("WanderFar");
						}
						if (healthNum < 0f && (relationship.relTypeCode == relStatus.Aligned || relationship.relTypeCode == relStatus.Submissive || (relationship.relTypeCode == relStatus.Loyal && this.agent.hasEmployer)) && !this.agent.oma.bodyGuarded && this.agent.deathMethod != "Poison")
						{
							relationship.damageDone += -(int)healthNum;
							if (!this.agent.justHitByAgent2.objectAgent)
							{
								if (this.agent.justHitByAgent2.mostRecentGoalCode == goalType.Battle)
								{
									relationship.hitNumberOfTimesInCombat++;
								}
								else
								{
									relationship.hitNumberOfTimes++;
								}
							}
							if ((relationship.damageDone >= 10 && (relationship.hitNumberOfTimes > 4 || relationship.hitNumberOfTimesInCombat > 12) && this.agent.isPlayer == 0 && (this.agent.isPlayer != 0 || this.agent.justHitByAgent2.isPlayer != 0)) || ((this.agent.killForQuest != null && this.agent.isPlayer == 0 && (this.agent.justHitByAgent2.isPlayer != 0 || this.agent.justHitByAgent2.hasEmployer)) || (this.agent.isBigQuestObject && (this.agent.bigQuestType == "Gangbanger" || this.agent.bigQuestType == "GangbangerB" || this.agent.bigQuestType == "Vampire" || this.agent.bigQuestType == "Assassin" || this.agent.bigQuestType == "MechPilot") && (this.agent.justHitByAgent2.isPlayer != 0 || this.agent.justHitByAgent2.hasEmployer))) || (this.agent.oma.didAsk && (this.agent.justHitByAgent2.isPlayer != 0 || this.agent.justHitByAgent2.hasEmployer)) || this.agent.justHitByAgent2.oma.mindControlled)
							{
								this.agent.relationships.SetRel(this.agent.justHitByAgent2, "Hateful");
								this.agent.relationships.SetRelHate(this.agent.justHitByAgent2, 5);
								if (this.agent.justHitByAgent2.oma.mindControlled)
								{
									this.agent.justHitByAgent2.relationships.SetRel(this.agent, "Hateful");
									this.agent.justHitByAgent2.relationships.SetRelHate(this.agent, 5);
								}
								if (this.agent.justHitByAgent2.isPlayer > 0)
								{
									this.agent.justHitByAgent2.relationships.SetRel(this.agent, "Hateful");
								}
								if (!this.agent.isMayor)
								{
									List<Agent> agentList = this.gc.agentList;
									for (int i = 0; i < agentList.Count; i++)
									{
										Agent agent = agentList[i];
										if (Vector2.Distance(agent.curPosition, this.agent.curPosition) < agent.LOSRange / this.agent.hardToSeeFromDistance)
										{
											relStatus relCode = agent.relationships.GetRelCode(this.agent);
											if (relCode == relStatus.Aligned && agent.movement.HasLOSObject360(this.agent))
											{
												agent.relationships.SetRel(this.agent.justHitByAgent2, "Hateful");
												agent.relationships.SetRelHate(this.agent.justHitByAgent2, 5);
												if (this.agent.justHitByAgent2.isPlayer > 0)
												{
													this.agent.justHitByAgent2.relationships.SetRel(agent, "Hateful");
												}
											}
											if (relCode == relStatus.Loyal)
											{
												relStatus relCode2 = agent.relationships.GetRelCode(this.agent.justHitByAgent2);
												if (relCode2 != relStatus.Aligned && relCode2 != relStatus.Loyal && agent.movement.HasLOSObject360(this.agent))
												{
													agent.relationships.SetRel(this.agent.justHitByAgent2, "Hateful");
													agent.relationships.SetRelHate(this.agent.justHitByAgent2, 5);
													if (this.agent.justHitByAgent2.isPlayer > 0)
													{
														this.agent.justHitByAgent2.relationships.SetRel(agent, "Hateful");
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			if (healthNum != -200f && healthNum != -2000f && !flag)
			{
				if (this.agent.isPlayer > 0 && this.agent.localPlayer)
				{
					float num5 = healthNum;
					if (num2 != 0f)
					{
						num5 = num2;
					}
					this.gc.alienFX.PlayerHurt(this.agent);
					if (this.agent.critted && (!this.agent.dead || this.agent.fakeDead))
					{
						this.gc.spawnerMain.SpawnStatusText(this.agent, "PlayerHealthDownCrit", Mathf.Abs(num5).ToString(), cameFromClient);
					}
					else if (!this.agent.dead || this.agent.fakeDead)
					{
						this.gc.spawnerMain.SpawnStatusText(this.agent, "PlayerHealthDown", Mathf.Abs(num5).ToString(), cameFromClient);
					}
				}
				else
				{
					float num6 = healthNum;
					if (clientFinalHealthNum != -999f)
					{
						num6 = clientFinalHealthNum;
					}
					if (this.agent.critted && (!this.agent.dead || this.agent.fakeDead))
					{
						this.gc.spawnerMain.SpawnStatusText(this.agent, "NPCHealthDownCrit", Mathf.Abs(num6).ToString(), cameFromClient);
					}
					else if (!this.agent.dead || this.agent.fakeDead)
					{
						this.gc.spawnerMain.SpawnStatusText(this.agent, "NPCHealthDown", Mathf.Abs(num6).ToString(), cameFromClient);
					}
				}
			}
			this.agent.critted = false;
			if (this.agent.health + healthNum > 0f || this.agent.dead)
			{
				bool flag5 = false;
				if (flag2 && damagerObject.bulletType == bulletStatus.GhostBlaster)
				{
					this.agent.objectSprite.Flash("GhostBlaster");
					flag5 = true;
				}
				if (!flag5)
				{
					this.agent.objectSprite.Flash();
					if (this.gc.multiplayerMode && flag2 && damagerObjectName != "Bullet" && damagerObjectName != "Melee" && damagerObjectName != "Explosion")
					{
						this.agent.objectMult.AgentFlash();
					}
				}
			}
			if (this.gc.levelType == "Tutorial" && this.agent.isPlayer > 0)
			{
				this.gc.tutorial.LoseHealth();
				if (this.agent.health < 0f)
				{
					this.agent.health = 1f;
				}
			}
			if (this.agent.isPlayer > 0)
			{
				this.timeSinceLastDamaged = 0f;
			}
			if (this.agent.arenaBattler && !this.agent.arenaBattleStarted && this.gc.serverPlayer)
			{
				this.agent.arenaBattleStarted = true;
				for (int j = 0; j < this.agent.gc.objectRealList.Count; j++)
				{
					ObjectReal objectReal = this.agent.gc.objectRealList[j];
					if (objectReal.startingChunk == this.agent.startingChunk && objectReal.objectName == "EventTriggerFloor")
					{
						EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
						if (eventTriggerFloor.triggerState == "Initial")
						{
							eventTriggerFloor.triggerState = "FightsOver";
						}
					}
				}
			}
			if (this.agent.challengedToFight > 0 && this.agent.justHitByAgent2 != null)
			{
				if (this.agent.justHitByAgent2.isPlayer != 0)
				{
					if (this.agent.challengedToFight == 1 || (this.agent.challengedToFight == 2 && (damagerObjectName == "Bullet" || damagerObjectName == "Explosion" || damagerObjectName == "Fire")))
					{
						this.agent.challengedToFight = 0;
						this.agent.challengedToFightAgentID = 0;
						this.agent.challengedToFightAgent = null;
						this.agent.SetFollowing(null);
						this.agent.SayDialogue("NotFair", true);
					}
				}
				else
				{
					relStatus relCode3 = this.agent.justHitByAgent2.relationships.GetRelCode(this.agent.challengedToFightAgent);
					if (relCode3 == relStatus.Aligned || relCode3 == relStatus.Loyal)
					{
						this.agent.challengedToFight = 0;
						this.agent.challengedToFightAgentID = 0;
						this.agent.challengedToFightAgent = null;
						this.agent.SetFollowing(null);
						this.agent.SayDialogue("NotFair", true);
					}
				}
			}
			if (this.agent.localPlayer && this.agent.isPlayer != 0)
			{
				if (this.agent.inventory.HasItem("CourierPackage") && !this.hasTrait("NoBrokenPackages") && (!this.agent.oma.superSpecialAbility || !(this.agent.agentName == "Courier")) && !this.GotNonHitDamage() && this.agent.deathMethod != "FellInHole")
				{
					this.agent.courierPackageDamage -= healthNum;
					if (this.agent.courierPackageDamage >= 20f)
					{
						this.agent.inventory.DestroyItem(this.agent.inventory.FindItem("CourierPackage"));
						InvItem invItem = new InvItem();
						invItem.invItemName = "CourierPackageBroken";
						invItem.SetupDetails(false);
						this.gc.audioHandler.Play(this.agent, "CourierPackageBreak");
						this.gc.spawnerMain.SpawnStatusText(this.agent, "OutOfAmmo", "CourierPackage", "Item");
						this.agent.inventory.DontPlayPickupSounds(true);
						this.agent.inventory.AddItemOrDrop(invItem);
						this.agent.inventory.DontPlayPickupSounds(false);
					}
				}
				if (this.agent.mindControlling && !this.GotNonHitDamage())
				{
					this.agent.relationships.StopAgentsUnderMindControl();
				}
			}
		}
		else if (healthNum > 0f)
		{
			if (this.zombieResurrecting || healthNum == 1000f)
			{
				flag = true;
			}
			if (!flag)
			{
				if (healthNum == this.agent.healthMax && !this.agent.finishedLevel)
				{
					if (this.agent.skillPoints.justGainedLevel)
					{
						this.gc.spawnerMain.SpawnStatusText(this.agent, "HealthUpSlower", "FullHealth", "StatusEffect", cameFromClient);
					}
					else
					{
						this.gc.alienFX.GainHealth(this.agent);
						this.gc.spawnerMain.SpawnStatusText(this.agent, "HealthUp", "FullHealth", "StatusEffect", cameFromClient);
					}
				}
				else if (!this.agent.finishedLevel)
				{
					this.gc.alienFX.GainHealth(this.agent);
					this.gc.spawnerMain.SpawnStatusText(this.agent, "HealthUp", healthNum.ToString(), cameFromClient);
				}
			}
		}
		if (healthNum <= 0f && (!this.GotStatusEffectDamage() || this.agent.health + healthNum <= 0f))
		{
			if (this.agent.isPlayer == 0 && this.agent.interactingAgent != null)
			{
				this.agent.StopInteraction();
			}
			if (this.hasStatusEffect("Dizzy"))
			{
				this.RemoveStatusEffect("Dizzy");
			}
			if (this.hasStatusEffect("Electrocuted"))
			{
				this.RemoveStatusEffect("Electrocuted");
			}
		}
		if (clientFinalHealthNum != -999f)
		{
			if (clientFinalHealthNum > 0f && this.agent.health < 0f)
			{
				this.agent.health = 0f;
			}
			this.agent.health += clientFinalHealthNum;
		}
		else
		{
			this.agent.health += healthNum;
		}
		bool flag6 = false;
		if (this.agent.oma.bodyGuarded && this.agent.employer != null && this.agent.employer.oma.superSpecialAbility && this.agent.employer.agentName == "Bouncer")
		{
			flag6 = true;
		}
		if (this.agent.oma.bodyGuarded && this.agent.bodyguardedWantsRevenge && (this.agent.health <= this.agent.healthMax * 0.3f || flag6) && this.agent.health > 0f && this.agent.isPlayer == 0 && this.gc.serverPlayer && this.agent.justHitByAgent2 != null && (this.agent.justHitByAgent2.isPlayer != 0 || this.agent.justHitByAgent2.hasEmployer))
		{
			this.agent.BodyguardedSorryMutiny();
		}
		if (this.agent.health <= this.agent.healthMax * 0.4f && this.agent.health > 0f && this.agent.isPlayer == 0 && this.gc.serverPlayer && this.agent.CanShakeDown() && this.agent.justHitByAgent2 != null && (this.agent.justHitByAgent2.isPlayer != 0 || this.agent.justHitByAgent2.hasEmployer))
		{
			int k = 0;
			while (k < this.gc.playerAgentList.Count)
			{
				Agent agent2 = this.gc.playerAgentList[k];
				bool flag7 = false;
				if (this.agent.justHitByAgent2.isPlayer != 0 && this.agent.justHitByAgent2 != agent2 && !this.agent.justHitByAgent2.statusEffects.hasTrait("Shakedowner") && !this.agent.justHitByAgent2.statusEffects.hasTrait("Shakedowner2") && Vector2.Distance(agent2.tr.position, this.agent.justHitByAgent2.tr.position) < 13.44f)
				{
					flag7 = true;
				}
				else if (this.agent.justHitByAgent2.isPlayer == 0 && !this.agent.justHitByAgent2.hasEmployer)
				{
					relStatus relCode4 = this.agent.justHitByAgent2.relationships.GetRelCode(agent2);
					if ((relCode4 == relStatus.Aligned || relCode4 == relStatus.Loyal) && Vector2.Distance(agent2.tr.position, this.agent.justHitByAgent2.tr.position) < 13.44f)
					{
						flag7 = true;
					}
				}
				if ((agent2 == this.agent.justHitByAgent2 || agent2 == this.agent.justHitByAgent2.employer || flag7) && (agent2.statusEffects.hasTrait("Shakedowner") || agent2.statusEffects.hasTrait("Shakedowner2")))
				{
					Relationship relationship3 = this.agent.relationships.GetRelationship(agent2);
					this.agent.relationships.SetRelHate(agent2, 0);
					relationship3.hitNumberOfTimes = 0;
					relationship3.hitNumberOfTimesInCombat = 0;
					this.agent.relationships.SetRel(agent2, "Submissive");
					this.agent.agentInteractions.BecomeSubmissiveWithAlliesAllInChunk(this.agent, agent2);
					int num7 = 0;
					for (int l = 0; l < this.gc.agentList.Count; l++)
					{
						if (this.gc.agentList[l].oma.shookDown)
						{
							num7++;
						}
					}
					int num8 = agent2.objectMult.FindShakedownAmount(num7);
					agent2.objectMult.AddShakedownPerson(this.agent, num8, true);
					this.agent.oma.shookDown = true;
					this.agent.shookDownAgent = agent2;
					if (num7 >= 3)
					{
						this.agent.SayDialogue("ThreatenedShakedownLowCash", true);
						break;
					}
					this.agent.SayDialogue("SubmitShakedowner", true);
					break;
				}
				else
				{
					k++;
				}
			}
		}
		bool flag8 = false;
		if (cameFromClient != NetworkInstanceId.Invalid && healthNum < 0f && this.agent.isPlayer == 0)
		{
			Agent component = NetworkServer.FindLocalObject(cameFromClient).GetComponent<Agent>();
			this.agent.justHitByAgent3 = true;
			if (!component.invisible)
			{
				this.agent.relationships.AddRelHate(component, Mathf.Clamp((int)Mathf.Abs(healthNum), 5, 200));
			}
			this.agent.justHitByAgent3 = false;
			if (extraVar == 1)
			{
				flag8 = true;
			}
		}
		if (this.agent.deathMethod == "Cyanide")
		{
		}
		if (!flag || healthNum != 0f)
		{
			this.agent.objectMult.ChangeHealth(num, damagerObject, cameFromClient, healthNum);
		}
		this.agent.SetBrainActive(true);
		if (this.hasTrait("FastWhenHealthLow") || this.hasTrait("FastWhenHealthLow2"))
		{
			this.agent.FindSpeed();
		}
		if (this.agent.health > this.agent.healthMax && !this.hasTrait("Supercharge"))
		{
			this.agent.health = this.agent.healthMax;
		}
		if (this.agent.health <= this.agent.healthMax && this.hasTrait("Supercharge"))
		{
			this.RemoveTrait("Supercharge");
		}
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.healthBar.StartChange();
		}
		if (this.agent.mechEmpty)
		{
			try
			{
				this.gc.sessionData.mechHealth[this.agent.mechTiedToPlayer] = (int)this.agent.health;
			}
			catch
			{
			}
		}
		if ((this.agent.isPlayer == 0 || !this.agent.localPlayer) && this.agent.agentHealthBar != null)
		{
			this.agent.agentHealthBar.ChangeHealth();
		}
		if (this.agent.isPlayer > 0 && this.agent.localPlayer && (!this.agent.dead || this.agent.fakeDead) && healthNum != -200f && healthNum < 0f)
		{
			this.gc.stats.AddToStat(this.agent, "DamageTaken", -(int)healthNum);
		}
		if (healthNum < 0f)
		{
			this.UseQuickEscapeTeleporter(false);
		}
		bool flag9 = true;
		bool flag10 = false;
		if (this.gc.multiplayerMode)
		{
			if (this.agent.isPlayer != 0 && !this.agent.localPlayer)
			{
				flag9 = false;
			}
			if (!this.gc.serverPlayer && this.agent.isPlayer == 0)
			{
				flag9 = true;
				flag10 = true;
			}
		}
		bool flag11 = false;
		bool flag12 = false;
		if (flag9)
		{
			if (this.agent.dead && this.agent.fakeDead)
			{
				flag11 = false;
			}
			else if (this.agent.dead)
			{
				flag11 = true;
			}
			if (this.agent.ghost && this.agent.isPlayer > 0 && this.agent.health > -40f)
			{
				flag11 = true;
			}
		}
		if (this.agent.sleepKnockedOut && this.agent.agentHitboxScript.wholeBodyAnimType == "Sleep")
		{
			this.agent.agentHitboxScript.PlayWholeBodyAnim("Dead");
		}
		if (this.agent.health <= 0f && !flag11 && flag9 && !this.agent.mechEmpty && this.agent.agentName != "MechEmpty")
		{
			if (this.agent.mechFilled && !this.agent.suiciding && !this.agent.suicided)
			{
				if (!this.agent.fellInHole && !this.clientMechTransforming)
				{
					if (this.gc.serverPlayer)
					{
						this.MechTransformBackStart(true);
						this.agent.objectMult.SpecialAbility("MechTransformBackDead", null);
						return;
					}
					this.agent.objectMult.SpecialAbility("MechTransformBackStartDead", null);
					this.clientMechTransforming = true;
				}
				return;
			}
			bool flag13 = false;
			if (flag2 && damagerObject.isBullet && damagerObject.playfieldObjectBullet.rubber)
			{
				flag13 = true;
			}
			if (extraVar == 2 || flag13)
			{
				this.agent.knockedOut = true;
				this.agent.knockedOutLocal = true;
				flag13 = true;
			}
			if (this.agent.oma.bodyGuarded)
			{
				this.agent.zombified = false;
				this.agent.zombieWhenDead = false;
				if (!this.hasStatusEffect("Resurrection") && !this.agent.fellInHoleWhileDead)
				{
					this.gc.quests.AddBigQuestPoints(this.agent.employer, this.agent, "BodyguardKill");
				}
			}
			if ((this.agent.KnockedOut() || this.agent.arrested || (this.agent.FellInHole() && !this.agent.oma.bodyGuarded)) && this.hasStatusEffect("Resurrection") && this.agent.isPlayer == 0)
			{
				if (this.agent.FellInHole())
				{
					this.RemoveStatusEffect("Resurrection", false);
				}
				else
				{
					this.RemoveStatusEffect("Resurrection");
				}
			}
			if (this.hasStatusEffect("Resurrection") && this.agent.possessing)
			{
				for (int m = 0; m < this.StatusEffectList.Count; m++)
				{
					if (this.StatusEffectList[m].statusEffectName == "Resurrection" && !this.StatusEffectList[m].infiniteTime)
					{
						this.RemoveStatusEffect("Resurrection");
						break;
					}
				}
			}
			if ((this.hasStatusEffect("Resurrection") || this.hasStatusEffect("ExtraLife") || this.agent.possessing) && !this.gc.mainGUI.menuGUI.endedGame && !flag10 && !this.agent.suicided)
			{
				this.agent.resurrect = true;
			}
			if (!this.agent.resurrect)
			{
				if (!this.agent.zombified && !this.agent.customZombified && this.agent.zombieWhenDead && this.agent.isPlayer == 0 && !this.agent.inhuman && this.agent.agentName != "Alien" && !this.agent.FellInHole())
				{
					if (this.agent.justHitByAgent2 != null && this.agent.justHitByAgent2.zombified)
					{
						this.agent.zombifiedByAgent = this.agent.justHitByAgent2;
					}
					this.agent.zombified = true;
					this.agent.resurrect = true;
					if (this.agent.nonQuestObjectMarker != null)
					{
						bool flag14 = true;
						for (int n = 0; n < this.gc.playerAgentList.Count; n++)
						{
							if (this.gc.playerAgentList[n].agentName == "Zombie")
							{
								flag14 = false;
							}
						}
						if (flag14)
						{
							global::UnityEngine.Object.Destroy(this.agent.nonQuestObjectMarker.gameObject);
						}
					}
				}
				if (this.agent.zombified && this.agent.isPlayer != 0 && !this.agent.suicided)
				{
					if (false)
					{
						Agent agent3 = null;
						float num9 = 0f;
						for (int num10 = 0; num10 < this.gc.agentList.Count; num10++)
						{
							Agent agent4 = this.gc.agentList[num10];
							if (agent4.agentName == "Zombie" && agent4.employer == this.agent && !agent4.dead && agent4.health >= num9 && agent4.zombieSpiritAgent != null)
							{
								agent3 = agent4;
								num9 = agent4.health;
							}
						}
						if (agent3 != null)
						{
							if (this.gc.serverPlayer)
							{
								this.ZombieSwitchStart(agent3);
								this.agent.objectMult.SpecialAbility("ZombieSwitch", agent3, agent3.agentName);
								return;
							}
							this.agent.objectMult.SpecialAbility("ZombieSwitchStart", agent3);
							return;
						}
						else
						{
							agent3 = null;
							num9 = 0f;
							for (int num11 = 0; num11 < this.gc.agentList.Count; num11++)
							{
								Agent agent5 = this.gc.agentList[num11];
								if (agent5.agentName == "Zombie" && agent5.employer != null && !agent5.dead && agent5.health >= num9 && agent5.zombieSpiritAgent != null)
								{
									agent3 = agent5;
									num9 = agent5.health;
								}
							}
							if (agent3 != null)
							{
								if (this.gc.serverPlayer)
								{
									this.ZombieSwitchStart(agent3);
									this.agent.objectMult.SpecialAbility("ZombieSwitch", agent3, agent3.agentName);
									return;
								}
								this.agent.objectMult.SpecialAbility("ZombieSwitchStart", agent3);
								return;
							}
							else
							{
								agent3 = null;
								num9 = 0f;
								for (int num12 = 0; num12 < this.gc.agentList.Count; num12++)
								{
									Agent agent6 = this.gc.agentList[num12];
									if (agent6.agentName == "Zombie" && agent6.employer == null && !agent6.dead && agent6.health >= num9 && agent6.zombieSpiritAgent != null)
									{
										agent3 = agent6;
										num9 = agent6.health;
									}
								}
								if (agent3 != null)
								{
									if (this.gc.serverPlayer)
									{
										this.ZombieSwitchStart(agent3);
										this.agent.objectMult.SpecialAbility("ZombieSwitch", agent3, agent3.agentName);
										return;
									}
									this.agent.objectMult.SpecialAbility("ZombieSwitchStart", agent3);
									return;
								}
							}
						}
					}
					if (!this.agent.resurrect && this.agent.justHitByAgent2 != null && !this.agent.zombified && this.agent.justHitByAgent2.statusEffects.hasTrait("ResurrectionAllies") && !this.agent.justHitByAgent2.zombified && this.gc.percentChance(30))
					{
						this.agent.resurrect = true;
					}
				}
			}
			else if (this.agent.zombified && this.agent.employer != null)
			{
				this.agent.zombifiedByAgent = this.agent.employer;
			}
			if (this.agent.transforming && this.agent.isPlayer > 0 && !flag10 && !this.agent.mechFilled && !this.hasSpecialAbility("MechTransform") && !this.agent.wasTransforming)
			{
				Debug.Log("Remove Werewolf (Dead)");
				if (this.gc.serverPlayer)
				{
					this.RemoveStatusEffect("WerewolfEffect");
					this.agent.objectMult.SpecialAbility("WerewolfTransformBackDead", null);
				}
				else
				{
					this.agent.objectMult.SpecialAbility("WerewolfTransformBackStartDead", null);
				}
			}
			if (!flag2 && !this.agent.dead && !this.agent.KnockedOut() && this.agent.deathMethod == "" && this.agent.deathKiller == "")
			{
				this.agent.deathMethod = "";
				this.agent.deathKiller = "";
			}
			this.agent.movement.StopChargingForward();
			if (this.agent.isPlayer > 0)
			{
				this.RechargeSpecialAbilityImmediate();
			}
			if (this.agent.KnockedOut())
			{
				if (!this.gc.audioHandler.soundsPlaying.Contains("ChloroformAgent") && !this.agent.arrested)
				{
					if (flag13)
					{
						this.gc.audioHandler.Play(this.agent, "AgentDie");
					}
					else
					{
						this.gc.audioHandler.Play(this.agent, "AgentKnockOut");
					}
				}
				if (!this.agent.arrested && !flag10 && !this.agent.FellInHole() && !this.agent.disappeared)
				{
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "DizzyStars");
				}
				this.agent.health = 0f;
				if (this.agent.sleeping)
				{
					this.agent.sleepKnockedOut = true;
				}
				if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.agent.isPlayer > 0)
				{
					for (int num13 = 0; num13 < this.gc.playerAgentList.Count; num13++)
					{
						Agent agent7 = this.gc.playerAgentList[num13];
						if (!(agent7 != this.agent) || (agent7.dead && !agent7.resurrect) || agent7.ghost || !agent7.fakeDead)
						{
						}
					}
				}
			}
			else
			{
				if (this.agent.agentName == "Robot")
				{
					this.gc.audioHandler.Play(this.agent, "RobotDeath");
				}
				else if (!this.agent.FellInHole() || this.agent.oma.bodyGuarded)
				{
					this.gc.audioHandler.Play(this.agent, "AgentDie");
				}
				if (this.agent.isPlayer != 0)
				{
					this.gc.audioHandler.Play(this.agent, "PlayerDeath");
					this.playedPlayerDeath = true;
				}
			}
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.KillAgent(this.agent);
			}
			if (cameFromClient == NetworkInstanceId.Invalid && flag2 && damagerObject.CompareTag("Bullet") && !damagerObject.nonLethal && this.agent.tickEndDamage == 0)
			{
				this.agent.rb.velocity = Vector2.zero;
				this.agent.rb.angularVelocity = 0f;
				this.agent.movement.KnockBackBullet(damagerObject.go, Mathf.Abs(healthNum) * 30f, false, damagerObject);
			}
			this.ExitBox(true);
			this.RemoveInvisibleLimited();
			bool flag15 = false;
			if (this.agent.justHitByAgent2 && this.agent.justHitByAgent2.agentName == "Custom")
			{
				this.agent.deathKiller = this.agent.justHitByAgent2.agentRealName;
				flag15 = true;
			}
			if (!flag15 && this.agent.killedByAgentIndirect != null && this.agent.killedByAgentIndirect.agentName == "Custom")
			{
				this.agent.deathKiller = this.agent.killedByAgentIndirect.agentRealName;
			}
			Agent agent8 = null;
			if (this.agent.oma.mindControlled)
			{
				agent8 = this.agent.mindControlAgent;
			}
			if (this.agent.FellInHole())
			{
				agent8 = this.agent.recentMindControlAgentInHole;
			}
			if ((!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode) || this.agent.isPlayer == 0 || this.agent.resurrect)
			{
				if (!this.gc.serverPlayer)
				{
					this.agent.killedOnClient = true;
				}
				this.SetupDeath(damagerObject, flag10);
				this.agent.pathing = 0;
				this.agent.movement.PathStop();
				this.agent.SetBrainActive(false);
				this.agent.brainUpdate.slowAIWait = 0;
				if (this.gc.serverPlayer)
				{
					if (this.agent.brain.Goals.Count > 0)
					{
						this.agent.brain.RemoveAllSubgoals(this.agent.brain.Goals[0]);
					}
					if (this.agent.brain.Goals.Count > 0)
					{
						this.agent.brain.Goals[0].Terminate();
					}
					this.agent.brain.Goals.Clear();
				}
				this.agent.inCombat = false;
				this.agent.inFleeCombat = false;
				if (this.agent.isPlayer > 0)
				{
					this.agent.interactionHelper.gameObject.SetActive(false);
				}
				if (!this.agent.KnockedOut())
				{
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
				}
				this.agent.relationships.SetAllRel2("Dead");
				if (!this.agent.oma.bodyGuarded)
				{
					this.agent.job = "";
					this.agent.jobCode = jobType.None;
					this.agent.jobBig = "";
					this.agent.jobBigCode = jobType.None;
					this.agent.SetFollowing(null);
					if (!this.agent.resurrect)
					{
						this.agent.SetEmployerNullLate();
					}
				}
				this.agent.SetTraversable("");
				if (this.agent.lightReal != null)
				{
					this.agent.lightReal.tr.localPosition = new Vector3(0f, -0.2f, 0f);
				}
				bool flag16 = true;
				if (this.agent.justHitByAgent2 || this.agent.killedByAgentIndirect)
				{
					if (this.agent.justHitByAgent2)
					{
						this.agent.killedByAgent = this.agent.justHitByAgent2;
					}
					else if (this.agent.killedByAgentIndirect)
					{
						this.agent.killedByAgent = this.agent.killedByAgentIndirect;
					}
					Agent agent9 = null;
					if (this.agent.killedByAgent.isPlayer > 0)
					{
						agent9 = this.agent.killedByAgent;
					}
					else if (this.agent.killedByAgent.employer != null)
					{
						if (this.agent.killedByAgent.employer.isPlayer > 0)
						{
							agent9 = this.agent.killedByAgent.employer;
						}
					}
					else if (this.agent.recentMindControlAgent != null)
					{
						agent8 = this.agent.recentMindControlAgent;
					}
					flag16 = this.IsInnocent(agent9);
				}
				if (!flag10)
				{
					bool flag17 = false;
					if (agent8 != null)
					{
						this.gc.stats.AddToStat(agent8, "IndirectlyKilled", 1);
						if (this.AgentIsRival(agent8))
						{
							agent8.skillPoints.AddPoints("IndirectlyKillRival");
						}
						else if (flag16)
						{
							agent8.skillPoints.AddPoints("IndirectlyKillInnocent");
						}
						else
						{
							agent8.skillPoints.AddPoints("IndirectlyKill");
						}
					}
					else if (this.agent.killedByAgentIndirect != null && this.agent.killedByAgentIndirect != this.agent)
					{
						if (this.agent.killedByAgentIndirect.zombified && this.agent.agentName == "Zombie")
						{
							flag17 = true;
						}
						this.agent.killedByAgent = this.agent.killedByAgentIndirect;
						if (this.agent.isPlayer == 0 && this.agent.killedByAgent.isPlayer != 0 && !flag17)
						{
							this.gc.stats.AddToStat(this.agent.killedByAgent, "IndirectlyKilled", 1);
							if (flag16)
							{
								this.gc.stats.AddToStat(this.agent.killedByAgent, "InnocentsKilled", 1);
							}
							this.agent.relationships.AddToKillStat(this.agent.killedByAgent);
						}
						if (this.agent.isPlayer == 0 && (!this.agent.resurrect || this.agent.zombified) && !flag17 && !this.agent.playersReceivedPoints.Contains(this.agent.killedByAgent) && this.agent.relationships.GetRel(this.agent.killedByAgent) != "Aligned")
						{
							this.agent.playersReceivedPoints.Add(this.agent.killedByAgent);
							if (this.AgentIsRival(this.agent.killedByAgent))
							{
								this.agent.killedByAgent.skillPoints.AddPoints("IndirectlyKillRival");
							}
							else if (flag16)
							{
								this.agent.killedByAgent.skillPoints.AddPoints("IndirectlyKillInnocent");
							}
							else
							{
								this.agent.killedByAgent.skillPoints.AddPoints("IndirectlyKill");
							}
						}
					}
					else if (this.agent.justHitByAgent2 != null && this.agent.justHitByAgent2 != this.agent)
					{
						this.agent.killedByAgent = this.agent.justHitByAgent2;
						if (this.agent.killedByAgent.zombified && this.agent.agentName == "Zombie")
						{
							flag17 = true;
						}
						if (this.agent.isPlayer == 0 && this.agent.killedByAgent.isPlayer != 0 && !flag17 && !this.agent.arrested)
						{
							if (this.agent.KnockedOut())
							{
								this.gc.stats.AddToStat(this.agent.killedByAgent, "KnockedOut", 1);
							}
							else
							{
								this.gc.stats.AddToStat(this.agent.killedByAgent, "Killed", 1);
								if (flag16)
								{
									this.gc.stats.AddToStat(this.agent.killedByAgent, "InnocentsKilled", 1);
								}
								this.agent.relationships.AddToKillStat(this.agent.killedByAgent);
							}
						}
						if (this.agent.isPlayer == 0 && (!this.agent.resurrect || this.agent.zombified) && !flag17 && !this.agent.playersReceivedPoints.Contains(this.agent.killedByAgent))
						{
							this.agent.playersReceivedPoints.Add(this.agent.killedByAgent);
							if (this.agent.KnockedOut())
							{
								if (this.agent.deathMethod == "Arrested")
								{
									if (flag16)
									{
										this.agent.killedByAgent.skillPoints.AddPoints("ArrestedPointsInnocent");
										this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, "ArrestInnocent");
										this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Neutralize");
									}
									else
									{
										if (this.agent.relationships.GetRel(this.agent.killedByAgent) != "Aligned")
										{
											this.agent.killedByAgent.skillPoints.AddPoints("ArrestedPoints");
										}
										this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, "ArrestGuilty");
										this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Neutralize");
									}
								}
								else if (this.AgentIsRival(this.agent.killedByAgent))
								{
									if (this.agent.relationships.GetRel(this.agent.killedByAgent) != "Aligned")
									{
										this.agent.killedByAgent.skillPoints.AddPoints("KnockOutPointsRival");
									}
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, "KillGuilty");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Neutralize");
								}
								else if (flag16)
								{
									if (this.agent.relationships.GetRel(this.agent.killedByAgent) != "Aligned")
									{
										this.agent.killedByAgent.skillPoints.AddPoints("KnockOutPointsInnocent");
									}
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, "KillInnocent");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Neutralize");
								}
								else
								{
									if (this.agent.relationships.GetRel(this.agent.killedByAgent) != "Aligned")
									{
										this.agent.killedByAgent.skillPoints.AddPoints("KnockOutPoints");
									}
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, "KillGuilty");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Neutralize");
								}
							}
							else
							{
								this.agent.deathMethod == "Bite";
								if (this.AgentIsRival(this.agent.killedByAgent))
								{
									if (this.agent.relationships.GetRel(this.agent.killedByAgent) != "Aligned")
									{
										this.agent.killedByAgent.skillPoints.AddPoints("KillPointsRival");
									}
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, "KillGuilty");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Dead");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Neutralize");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "BloodlustKill");
								}
								else if (flag16)
								{
									if (this.agent.relationships.GetRel(this.agent.killedByAgent) != "Aligned")
									{
										this.agent.killedByAgent.skillPoints.AddPoints("KillPointsInnocent");
									}
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, "KillInnocent");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Dead");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Neutralize");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "BloodlustKill");
								}
								else
								{
									if (this.agent.relationships.GetRel(this.agent.killedByAgent) != "Aligned")
									{
										this.agent.killedByAgent.skillPoints.AddPoints("KillPoints");
									}
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, "KillGuilty");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Dead");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "Neutralize");
									this.gc.quests.AddBigQuestPoints(this.agent.killedByAgent, this.agent, "BloodlustKill");
								}
							}
						}
					}
					if (this.agent.killForQuest != null && this.agent.justHitByAgent2 != null && this.agent.justHitByAgent2.isPlayer > 0)
					{
						try
						{
							this.agent.killForQuest.playerTally[this.agent.justHitByAgent2.isPlayer - 1]++;
						}
						catch
						{
							string[] array = new string[6];
							array[0] = "Agent killForQuest playerTally Error: ";
							int num14 = 1;
							Agent agent10 = this.agent;
							array[num14] = ((agent10 != null) ? agent10.ToString() : null);
							array[2] = " - ";
							int num15 = 3;
							Quest killForQuest = this.agent.killForQuest;
							array[num15] = ((killForQuest != null) ? killForQuest.ToString() : null);
							array[4] = " - ";
							int num16 = 5;
							Agent justHitByAgent = this.agent.justHitByAgent2;
							array[num16] = ((justHitByAgent != null) ? justHitByAgent.ToString() : null);
							Debug.LogError(string.Concat(array));
						}
					}
					if (this.agent.justHitByAgent2 != null && this.agent.isPlayer == 0 && (!this.agent.justHitByAgent2.resurrect || this.agent.justHitByAgent2.zombified) && !flag17)
					{
						if (this.agent.justHitByAgent2.zombified && this.agent.agentName == "Zombie")
						{
							flag17 = true;
						}
						if (!flag17)
						{
							Agent agent11 = null;
							Agent agent12 = null;
							if (this.agent.justHitByAgent2.mindControlAgent != null)
							{
								agent11 = this.agent.justHitByAgent2.mindControlAgent;
								if (this.agent.killedByAgent != null && this.agent.killedByAgent.mindControlAgent != null)
								{
									agent12 = this.agent.killedByAgent.mindControlAgent;
								}
							}
							else if (this.agent.justHitByAgent2.employer != null)
							{
								this.agent.justHitByAgent2.killsForEmployer++;
								agent11 = this.agent.justHitByAgent2.employer;
								if (this.agent.killedByAgent != null && this.agent.killedByAgent.employer != null)
								{
									agent12 = this.agent.killedByAgent.employer;
								}
							}
							if (agent11 != null)
							{
								this.gc.stats.AddToStat(agent11, "IndirectlyKilled", 1);
								if (this.AgentIsRival(this.agent.killedByAgent))
								{
									if (agent12 != null && !this.agent.playersReceivedPoints.Contains(agent12))
									{
										agent12.skillPoints.AddPoints("IndirectlyKillRival");
										this.agent.playersReceivedPoints.Add(agent12);
									}
								}
								else if (flag16)
								{
									if (!this.agent.playersReceivedPoints.Contains(agent11))
									{
										agent11.skillPoints.AddPoints("IndirectlyKillInnocent");
										this.agent.playersReceivedPoints.Add(agent11);
									}
								}
								else if (!this.agent.playersReceivedPoints.Contains(agent11))
								{
									agent11.skillPoints.AddPoints("IndirectlyKill");
									this.agent.playersReceivedPoints.Add(agent11);
								}
								this.agent.relationships.AddToKillStat(agent11);
							}
						}
						this.ActivateKillProfiter();
					}
					if (!this.agent.KnockedOut())
					{
						this.RealKillRepercussions(flag10);
					}
					if (this.gc.serverPlayer)
					{
						if (this.agent.agentName == "Gangbanger" && this.agent.killedByAgent != null)
						{
							if (this.agent.killedByAgent.isPlayer != 0)
							{
								this.gc.sessionData.gangbangersKilled++;
								if (this.gc.sessionData.gangbangersKilled >= this.gc.unlocks.gangbangerUnlockAmount)
								{
									this.gc.unlocks.DoUnlock("GangbangerB", "Agent");
								}
								if (this.gc.multiplayerMode)
								{
									this.gc.playerAgent.objectMult.CallRpcUnlockProgressAll("GangbangerB", "Agent");
								}
							}
						}
						else if (this.agent.agentName == "Ghost")
						{
							this.gc.unlocks.DoUnlock("Werewolf", "Agent");
							if (this.gc.multiplayerMode)
							{
								this.gc.playerAgent.objectMult.CallRpcUnlockAll("Werewolf", "Agent");
							}
						}
						else if (this.agent.agentName == "Assassin")
						{
							if (this.agent.isPlayer == 0)
							{
								this.gc.unlocks.DoUnlock("AssassinsEveryLevel", "Challenge");
								if (this.gc.multiplayerMode)
								{
									this.gc.playerAgent.objectMult.CallRpcUnlockAll("AssassinsEveryLevel", "Challenge");
								}
							}
						}
						else if ((this.agent.originalWerewolf || this.agent.oma.secretWerewolf) && this.agent.killedByAgent != null)
						{
							if (this.agent.killedByAgent.isPlayer != 0)
							{
								this.gc.unlocks.DoUnlockProgress("ManyWerewolf", "Challenge", 1);
								if (this.gc.multiplayerMode)
								{
									this.gc.playerAgent.objectMult.CallRpcUnlockProgressAll("ManyWerewolf", "Challenge");
								}
							}
						}
						else if (this.agent.agentName == "OfficeDrone")
						{
							if (this.agent.oma.offeredOfficeDrone)
							{
								this.gc.ChangeStockPrice("Negative2");
							}
							else
							{
								this.gc.ChangeStockPrice("Negative");
							}
						}
					}
				}
				this.agent.killedByAgent != null;
				if (this.agent.protectingAgent != null)
				{
					this.agent.protectingAgent.hasProtector = false;
				}
			}
			else
			{
				string text = "SETUPDEATH ";
				Agent agent13 = this.agent;
				Debug.Log(text + ((agent13 != null) ? agent13.ToString() : null));
				this.SetupDeath(damagerObject, flag10);
				if (!this.agent.KnockedOut())
				{
					if (this.gc.arcadeMode)
					{
						base.StartCoroutine(this.WaitForArcadeContinue());
					}
					else
					{
						base.StartCoroutine(this.WaitForGhostRespawn());
					}
				}
			}
		}
		else if (((this.agent.KnockedOut() && this.agent.health <= -10f) || (this.agent.FellInHole() && this.agent.health <= 0f) || this.agent.burnt) && flag9)
		{
			string text2 = "Death Type 2: ";
			Agent agent14 = this.agent;
			Debug.Log(text2 + ((agent14 != null) ? agent14.ToString() : null));
			if (!this.gc.serverPlayer && this.agent.isPlayer != 0 && this.agent.localPlayer)
			{
				this.agent.objectMult.CallCmdDieAfterKnockout();
			}
			if (this.agent.KnockedOut() && this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.tutorialPeopleKilled++;
			}
			this.agent.knockedOut = false;
			this.agent.knockedOutLocal = false;
			this.agent.sleepKnockedOut = false;
			this.agent.arrested = false;
			if (this.agent.oma.bodyGuarded)
			{
				this.agent.zombified = false;
				this.agent.zombieWhenDead = false;
			}
			if (this.gc.levelType == "Tutorial")
			{
				flag12 = true;
			}
			if (!this.agent.dead)
			{
				this.RealKillRepercussions(flag10);
			}
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
			this.agent.relationships.SetAllRel2("Dead");
			if (!this.agent.oma.bodyGuarded)
			{
				this.agent.job = "";
				this.agent.jobCode = jobType.None;
				this.agent.jobBig = "";
				this.agent.jobBigCode = jobType.None;
				this.agent.SetFollowing(null);
				if (!this.agent.resurrect)
				{
					this.agent.SetEmployerNullLate();
				}
			}
			if (this.agent.isMayor)
			{
				this.gc.ending.SetMayorTurnover("Dead");
			}
			this.agent.SetTraversable("");
			this.agent.agentHitboxScript.eyesWBGO.SetActive(true);
			if (this.agent.isPlayer > 0)
			{
				if (this.agent.possessing)
				{
					this.agent.resurrect = true;
				}
				this.SetupDeath(damagerObject, flag10);
				if (!this.agent.resurrect)
				{
					if (this.gc.coopMode || this.gc.multiplayerMode || (this.gc.fourPlayerMode && !this.gc.arcadeMode))
					{
						if (this.agent.FellInHole())
						{
							this.RespawnAsGhost();
						}
						else
						{
							base.StartCoroutine(this.WaitForGhostRespawn());
						}
					}
					else if (this.gc.arcadeMode)
					{
						string text3 = "SETUPDEATH 2";
						Agent agent15 = this.agent;
						Debug.Log(text3 + ((agent15 != null) ? agent15.ToString() : null));
						base.StartCoroutine(this.WaitForArcadeContinue());
					}
				}
			}
			else
			{
				this.agent.Say("", true);
				if (!this.agent.zombified && this.agent.zombieWhenDead && this.agent.isPlayer == 0 && !this.agent.inhuman && this.agent.agentName != "Alien" && !this.agent.FellInHole() && !this.agent.burnt)
				{
					if (this.agent.justHitByAgent2 != null && this.agent.justHitByAgent2.zombified)
					{
						this.agent.zombifiedByAgent = this.agent.justHitByAgent2;
					}
					this.agent.zombified = true;
					this.agent.resurrect = true;
					if (this.agent.nonQuestObjectMarker != null)
					{
						bool flag18 = true;
						for (int num17 = 0; num17 < this.gc.playerAgentList.Count; num17++)
						{
							if (this.gc.playerAgentList[num17].agentName == "Zombie")
							{
								flag18 = false;
							}
						}
						if (flag18)
						{
							global::UnityEngine.Object.Destroy(this.agent.nonQuestObjectMarker.gameObject);
						}
					}
					base.StartCoroutine(this.ResurrectSequence());
				}
				else if (this.agent.resurrect && this.agent.isPlayer == 0 && !this.agent.FellInHole())
				{
					base.StartCoroutine(this.ResurrectSequence());
				}
			}
			this.agent.agentHitboxScript.wholeBodyMode = 0;
			this.agent.agentHitboxScript.SetWBSprites();
		}
		if (flag9)
		{
			if (this.agent.frozen && !this.agent.dead && healthNum <= 0f && this.agent.deathMethod != "Poison" && this.agent.deathMethod != "Nicotine" && this.agent.deathMethod != "Acid" && this.agent.deathMethod != "Cyanide")
			{
				this.RemoveStatusEffect("Frozen");
			}
			if (this.agent.frozen && this.agent.resurrect)
			{
				this.RemoveStatusEffect("Frozen");
				this.agent.frozen = false;
				this.agent.objectSprite.agentColorDirty = true;
			}
			if (this.agent.ghost && this.agent.dead)
			{
				if (this.gc.multiplayerMode)
				{
					this.agent.objectMult.Gib(2);
				}
				this.GhostGib();
			}
			else if (this.agent.frozen && this.agent.dead && !this.agent.KnockedOut() && !this.agent.FellInHole() && !this.agent.disappeared && !this.agent.resurrect && !this.agent.inhuman && !this.agent.oma.bodyGuarded)
			{
				if (this.gc.serverPlayer || (!this.gc.serverPlayer && (this.agent.localPlayer || flag10)))
				{
					if (this.gc.multiplayerMode)
					{
						this.agent.objectMult.Gib(1);
					}
					this.IceGib();
				}
			}
			else if ((this.agent.health <= -20f || healthNum <= -20f || (num <= -20f && healthNum <= 0f) || ((this.gc.levelType == "Tutorial" && healthNum <= -10f) || flag12) || this.agent.bloodyMessed) && this.agent.dead && !this.agent.KnockedOut() && !this.agent.resurrect && !this.agent.FellInHole() && !this.agent.inhuman && !this.agent.disappeared && !flag8 && !this.agent.oma.bodyGuarded)
			{
				bool flag19 = true;
				if (this.agent.justHitByAgent2 != null && this.agent.justHitByAgent2.melee != null && (this.agent.justHitByAgent2.melee.successfullyBackstabbed || this.agent.justHitByAgent2.melee.successfullySleepKilled) && !this.agent.justHitByAgent2.statusEffects.hasTrait("BloodyMess"))
				{
					flag19 = false;
					this.agent.health = 0f;
				}
				if (flag19 && (this.gc.serverPlayer || (!this.gc.serverPlayer && (this.agent.localPlayer || flag10) && !this.hasTrait("Resurrection"))))
				{
					if (this.gc.multiplayerMode && !this.dontDoBloodExplosion)
					{
						this.agent.objectMult.Gib(0);
					}
					this.NormalGib();
				}
			}
			if (this.agent.frozen && this.agent.dead)
			{
				this.agent.frozen = false;
				this.agent.objectSprite.agentColorDirty = true;
			}
		}
		this.agent.bloodyMessed = false;
		this.agent.slippedOnBananaPeel = false;
		this.agent.justHitByAgent2 = null;
		this.agent.justHitByAgentClientMindControl = null;
	}

	public bool AgentIsRival(Agent myAgent)
	{
		return (myAgent.statusEffects.hasTrait("HatesCrepes") && this.agent.agentName == "Gangbanger") || (myAgent.statusEffects.hasTrait("HatesBlahds") && this.agent.agentName == "GangbangerB") || (myAgent.statusEffects.hasTrait("HatesGorilla") && this.agent.agentName == "Gorilla") || (myAgent.statusEffects.hasTrait("HatesScientist") && this.agent.agentName == "Scientist") || (myAgent.agentName == "Vampire" && this.agent.originalWerewolf) || (myAgent.originalWerewolf && this.agent.agentName == "Vampire") || (myAgent.agentName == "Vampire" && this.agent.oma.secretWerewolf) || (myAgent.oma.secretWerewolf && this.agent.agentName == "Vampire") || (myAgent.agentName == "Cannibal" && this.agent.agentName == "Soldier") || (myAgent.agentName == "Soldier" && this.agent.agentName == "Cannibal");
	}

	public void RealKillRepercussions(bool killedOnClient)
	{
		this.gc.tutorial.tutorialPeopleKilled++;
		if (this.agent.lastHitByAgent != null && !killedOnClient && this.agent.lastHitByAgent != this.agent && !this.agent.lastHitByAgent.dead)
		{
			if (this.agent.lastHitByAgent.statusEffects.hasTrait("Bloodlust"))
			{
				if (this.gc.serverPlayer && !this.agent.lastHitByAgent.localPlayer)
				{
					this.agent.lastHitByAgent.objectMult.SpecialAbility("Bloodlust", null);
					return;
				}
				this.agent.lastHitByAgent.statusEffects.ActivateBloodlust(10);
				return;
			}
			else if (this.agent.lastHitByAgent.statusEffects.hasTrait("Bloodlust2"))
			{
				if (this.gc.serverPlayer && !this.agent.lastHitByAgent.localPlayer)
				{
					this.agent.lastHitByAgent.objectMult.SpecialAbility("Bloodlust2", null);
					return;
				}
				this.agent.lastHitByAgent.statusEffects.ActivateBloodlust(15);
			}
		}
	}

	public bool GotStatusEffectDamage()
	{
		return !(this.agent.deathMethod != "Poison") || !(this.agent.deathMethod != "Nicotine") || !(this.agent.deathMethod != "Acid") || !(this.agent.deathMethod != "Cyanide") || !(this.agent.deathMethod != "Withdrawal") || !(this.agent.deathMethod != "ChargeLevel3") || !(this.agent.deathMethod != "ChargeLevel2") || !(this.agent.deathMethod != "ChargeLevel1");
	}

	public bool GotNonHitDamage()
	{
		return !(this.agent.deathMethod != "Poison") || !(this.agent.deathMethod != "Nicotine") || !(this.agent.deathMethod != "Acid") || !(this.agent.deathMethod != "Cyanide") || !(this.agent.deathMethod != "Revival") || !(this.agent.deathMethod != "Withdrawal") || !(this.agent.deathMethod != "GaveBlood") || !(this.agent.deathMethod != "GaveBlood") || !(this.agent.deathMethod != "ZombieSpit") || !(this.agent.deathMethod != "RadiationBlast") || !(this.agent.deathMethod != "BrokenGlass") || !(this.agent.deathMethod != "ChargeLevel3") || !(this.agent.deathMethod != "ChargeLevel2") || !(this.agent.deathMethod != "ChargeLevel1") || !(this.agent.deathMethod != "TransfuseBlood");
	}

	public bool IsInnocent(Agent playerGettingPoints)
	{
		bool flag = true;
		if ((this.agent.oma.mustBeInnocent && (!this.agent.zombified || this.gc.challenges.Contains("ZombiesWelcome"))) || this.agent.isPlayer != 0)
		{
			return true;
		}
		if (this.agent.oma.rioter || (this.agent.zombified && !this.gc.challenges.Contains("ZombiesWelcome") && !this.agent.enforcer) || this.agent.noEnforcerAlert || this.agent.oma.secretWerewolf)
		{
			return false;
		}
		if (this.agent.enforcer || this.agent.warZoneHero)
		{
			return !this.agent.oma.mustBeGuilty;
		}
		if (this.agent.prisonEscape != 0 && (this.agent.startingChunkRealDescription == "PoliceStation" || this.agent.startingChunkRealDescription == "Prison") && !this.agent.relationships.QuestInvolvement(this.agent))
		{
			return false;
		}
		if (this.agent.isBigQuestObject && (this.agent.bigQuestType == "Gangbanger" || this.agent.bigQuestType == "GangbangerB" || this.agent.bigQuestType == "Vampire" || this.agent.bigQuestType == "Assassin"))
		{
			return false;
		}
		if (this.agent.mechPilotTarget && this.agent.bigQuestType == "MechPilot")
		{
			return false;
		}
		if (this.agent.isPlayer == 0)
		{
			if (playerGettingPoints != null)
			{
				Relationship relationship = this.agent.relationships.GetRelationship(playerGettingPoints);
				if ((this.agent.oma.hasAttacked && this.agent.ownerID == 0) || relationship.initialRelTypeCode == relStatus.Hostile)
				{
					flag = false;
				}
				else if (this.agent.oma.mustBeGuilty)
				{
					flag = false;
				}
			}
			else
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					Agent agent = this.gc.playerAgentList[i];
					Relationship relationship2 = this.agent.relationships.GetRelationship(agent);
					if ((this.agent.oma.hasAttacked && this.agent.ownerID == 0) || relationship2.initialRelTypeCode == relStatus.Hostile)
					{
						flag = false;
					}
					else if (this.agent.oma.mustBeGuilty)
					{
						flag = false;
					}
					if (!flag)
					{
						break;
					}
				}
			}
		}
		return flag;
	}

	public void Vanish()
	{
		if (!this.agent.invisible)
		{
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
			this.gc.audioHandler.Play(this.agent, "Spawn");
		}
		this.Disappear();
	}

	public IEnumerator DisappearOnClient()
	{
		yield return null;
		this.Disappear();
		yield break;
	}

	public void Disappear()
	{
		this.Disappear(false, false);
	}

	public void Disappear(bool noDead)
	{
		this.Disappear(noDead, false);
	}

	public void Disappear(bool noDead, bool warZoneSpecialDisappear)
	{
		this.agent.Say("", true);
		this.agent.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
		this.agent.EnableHitboxes(false);
		this.agent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = false;
		if (!this.gc.consoleVersion)
		{
			this.agent.EnableMouseboxes(false);
		}
		this.agent.disappeared = true;
		this.agent.objectSprite.flashingRepeatedly = false;
		this.agent.agentSpriteTransform.gameObject.SetActive(false);
		this.agent.agentHitboxScript.wholeBodyAnim.gameObject.SetActive(false);
		this.agent.agentHitboxScript.shadowGO.SetActive(false);
		if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
		{
			this.agent.playerIdentifier.gameObject.SetActive(false);
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
		{
			this.agent.playerIdentifier.SetActive(false);
		}
		if (this.agent.lightReal != null)
		{
			this.agent.lightReal.gameObject.SetActive(false);
		}
		if (this.agent.stateIndicator != null)
		{
			this.agent.stateIndicator.StateIndicatorOff();
		}
		if (this.agent.isPlayer > 0)
		{
			this.agent.interactionHelper.ExitRangeAll();
		}
		if (this.agent.fire != null)
		{
			this.agent.fire.DestroyMe();
		}
		if ((this.agent.warZoneAgent || this.agent.butlerBot) && !warZoneSpecialDisappear && this.destroySoonCoroutine == null)
		{
			this.destroySoonCoroutine = base.StartCoroutine(this.DestroySoon());
		}
		if (!noDead)
		{
			this.agent.dead = true;
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent.localPlayer && agent.interactionHelper.go.activeSelf && agent.interactionHelper.isActiveAndEnabled)
			{
				agent.interactionHelper.StartCoroutine(agent.interactionHelper.RefreshMe());
			}
		}
	}

	public IEnumerator DestroySoon()
	{
		yield return null;
		if (!this.agent.teleporting)
		{
			yield return new WaitForSeconds(1.5f);
			this.agent.DestroyMe();
		}
		yield break;
	}

	public IEnumerator RemoveFromTriggerListAgain(Agent myPlayerAgent)
	{
		yield return null;
		myPlayerAgent.interactionHelper.TriggerList.Remove(this.agent.objectSprite.go);
		yield break;
	}

	public void Reappear()
	{
		base.GetComponent<Rigidbody2D>().isKinematic = false;
		this.agent.EnableColliderIfPossible();
		this.agent.EnableHitboxes(true);
		this.agent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
		if (!this.gc.consoleVersion)
		{
			this.agent.EnableMouseboxes(true);
		}
		this.agent.disappeared = false;
		this.agent.agentSpriteTransform.gameObject.SetActive(true);
		this.agent.agentHitboxScript.wholeBodyAnim.gameObject.SetActive(false);
		this.agent.agentHitboxScript.shadowGO.SetActive(true);
		if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
		{
			this.agent.playerIdentifier.gameObject.SetActive(true);
		}
		if (this.agent.lightReal != null)
		{
			this.agent.lightReal.gameObject.SetActive(true);
		}
		this.agent.dead = false;
		this.agent.objectSprite.SetRenderer("Off");
		this.agent.objectSprite.RefreshRenderer();
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		base.StartCoroutine(this.UpdateAnim());
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent.localPlayer && agent.interactionHelper.isActiveAndEnabled)
			{
				agent.interactionHelper.StartCoroutine(agent.interactionHelper.RefreshMe());
			}
		}
	}

	public void BecomeHidden(ObjectReal hiddenInObject)
	{
		this.agent.oma.hidden = true;
		if (hiddenInObject != null)
		{
			this.agent.hiddenInObject = hiddenInObject;
			hiddenInObject.agentHiding = this.agent;
			this.agent.tr.position = new Vector2(hiddenInObject.tr.position.x, hiddenInObject.tr.position.y + 0.24f);
			this.agent.rb.velocity = Vector2.zero;
			if (hiddenInObject.objectName == "Manhole")
			{
				this.agent.EnableHitboxes(false);
				this.agent.agentItemColliderTr.gameObject.SetActive(false);
			}
		}
		if (!this.gc.consoleVersion)
		{
			this.agent.EnableMouseboxes(false);
		}
		this.agent.agentHitboxScript.shadow.GetComponent<MeshRenderer>().enabled = false;
		this.agent.SetInvisible(true);
		this.agent.objectSprite.RefreshRenderer();
		this.agent.objectMult.BecomeHidden();
		this.gc.audioHandler.Play(this.agent, "Hide");
		if (this.gc.loadComplete)
		{
			for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
			{
				Agent agent = this.gc.activeBrainAgentList[i];
				if (agent != this.agent)
				{
					Relationship relationship = agent.relationships.GetRelationship(this.agent);
					if (relationship.HasLOS(""))
					{
						relationship.sawBecomeHidden = true;
					}
				}
			}
		}
		if (this.agent.isPlayer != 0 && this.agent.localPlayer)
		{
			this.agent.blockWalking = true;
			base.StartCoroutine(this.WaitForAgentUnhide());
		}
	}

	private IEnumerator WaitForAgentUnhide()
	{
		Vector2 playerPos = new Vector2(this.agent.tr.position.x, this.agent.tr.position.y + 0.16f);
		bool closeToPlayerPos = true;
		do
		{
			if (Vector2.Distance(this.agent.tr.position, playerPos) > 0.32f)
			{
				closeToPlayerPos = false;
			}
			else
			{
				yield return null;
			}
		}
		while (closeToPlayerPos && this.agent.oma.hidden);
		if (this.agent.oma.hidden)
		{
			this.BecomeNotHidden();
		}
		yield break;
	}

	public void BecomeNotHidden()
	{
		this.agent.oma.hidden = false;
		this.agent.objectMult.BecomeNotHidden();
		if (this.gc.levelTheme == 2)
		{
			this.gc.audioHandler.Play(this.agent, "UnHide");
		}
		if (this.agent.hiddenInObject != null)
		{
			if (this.agent.hiddenInObject.objectName == "Manhole")
			{
				this.agent.EnableHitboxes(true);
			}
			this.agent.hiddenInObject.agentHiding = null;
			this.agent.hiddenInObject = null;
		}
		if (this.agent.hiddenInBush != null)
		{
			this.agent.hiddenInBush.GetComponent<Bush>().TurnOffShake();
			this.agent.hiddenInBush = null;
		}
		if (!this.gc.consoleVersion)
		{
			this.agent.EnableMouseboxes(true);
		}
		this.agent.agentItemColliderTr.gameObject.SetActive(true);
		this.agent.agentHitboxScript.shadow.GetComponent<MeshRenderer>().enabled = true;
		if (!this.hasStatusEffect("Invisible") && !this.hasStatusEffect("InvisibleLimited") && !this.hasStatusEffect("InvisiblePermanent"))
		{
			this.agent.SetInvisible(false);
		}
		if (this.agent.lightReal != null)
		{
			this.agent.lightReal.gameObject.SetActive(true);
		}
		this.agent.SetDefaultGoal("WanderFar");
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		this.agent.objectSprite.SetRenderer("Off");
		this.agent.objectSprite.RefreshRenderer();
		if (this.gc.loadComplete)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent != this.agent)
				{
					agent.relationships.GetRelationship(this.agent).sawBecomeHidden = false;
				}
			}
		}
	}

	public void SetInvisibleGraphics()
	{
		if (this.agent.isPlayer == 0)
		{
			try
			{
				if (this.agent.lightReal != null)
				{
					this.agent.lightReal.gameObject.SetActive(false);
				}
				this.agent.agentHitboxScript.shadowGO.SetActive(false);
			}
			catch
			{
				Debug.LogError("Error in SetInvisibleGraphics 1");
			}
			try
			{
				if (this.agent.questObjectMarker != null)
				{
					this.agent.questObjectMarker.mySprite.gameObject.SetActive(false);
					if (this.agent.questObjectMarker.questMarkerText != null)
					{
						this.agent.questObjectMarker.questMarkerText.myText.gameObject.SetActive(false);
					}
				}
			}
			catch
			{
				Debug.LogError("Error in SetInvisibleGraphics 2");
			}
			try
			{
				if (this.agent.nonQuestObjectMarker != null)
				{
					this.agent.nonQuestObjectMarker.mySprite.gameObject.SetActive(false);
					if (this.agent.nonQuestObjectMarker.questMarkerText != null)
					{
						this.agent.nonQuestObjectMarker.questMarkerText.myText.gameObject.SetActive(false);
					}
				}
				goto IL_0189;
			}
			catch
			{
				Debug.LogError("Error in SetInvisibleGraphics 3");
				goto IL_0189;
			}
		}
		try
		{
			this.agent.agentHitboxScript.shadow.SetSprite(this.agent.agentHitboxScript.shadow.GetSpriteIdByName("Shadow14-Invis"));
		}
		catch
		{
			Debug.LogError("Error in SetInvisibleGraphics 4");
		}
		IL_0189:
		this.agent.objectSprite.RefreshRenderer();
	}

	private IEnumerator UpdateAnim()
	{
		yield return new WaitForEndOfFrame();
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		yield break;
	}

	public void SetupDeath(PlayfieldObject damagerObject, bool killedOnClient)
	{
		this.SetupDeath(damagerObject, killedOnClient, false);
	}

	public void SetupDeath(PlayfieldObject damagerObject, bool killedOnClient, bool noSFX)
	{
		if (this.agent.isPlayer != 0)
		{
			string[] array = new string[8];
			array[0] = "SetupDeath: ";
			int num = 1;
			Agent agent = this.agent;
			array[num] = ((agent != null) ? agent.ToString() : null);
			array[2] = " - ";
			array[3] = ((damagerObject != null) ? damagerObject.ToString() : null);
			array[4] = " - ";
			array[5] = killedOnClient.ToString();
			array[6] = " - ";
			array[7] = noSFX.ToString();
			Debug.Log(string.Concat(array));
		}
		if (this.gc.multiplayerMode)
		{
			this.agent.objectMult.SetupDeath(this.agent.KnockedOut(), this.agent.arrested, this.agent.resurrect, noSFX);
		}
		this.agent.Say("", true);
		this.agent.dead = true;
		this.agent.justDied = true;
		this.agent.justDied2 = true;
		this.agent.fakeDead = false;
		if (!this.gc.serverPlayer && this.agent.isPlayer == 0)
		{
			this.agent.diedOnClient = true;
			this.agent.objectMultAgent._dead = true;
		}
		base.StartCoroutine(this.JustDiedChange());
		this.agent.agentHitboxScript.MustRefresh();
		this.gc.audioHandler.StopSoundsOnDeath(this.agent);
		base.StartCoroutine(this.EndJustHitByAgent());
		this.agent.bulletsCanPass = true;
		this.agent.gun.gunContainerTr.transform.Find("GunContainer2").transform.localPosition = Vector3.zero;
		this.agent.gun.HideGun();
		if (this.agent.gun.thrownItemTarget != null)
		{
			this.agent.gun.thrownItemTarget.SetActive(false);
		}
		if (this.agent.inventory.equippedArmorHead != null && this.agent.zombified && this.agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
		{
			this.agent.resurrect = false;
			this.agent.zombified = false;
		}
		this.agent.relationships.StopAgentsUnderMindControl();
		if (this.agent.oma.secretShapeShifter)
		{
			this.agent.resurrect = false;
			this.agent.zombified = false;
		}
		bool flag = false;
		if (!this.agent.resurrect)
		{
			this.agent.inventory.UnequipArmor();
			this.ExplodeAfterDeathChecks();
			this.agent.inventory.UnequipWeapon(false);
			if (this.agent.isPlayer == 0)
			{
				this.gc.deadAgentList.Add(this.agent);
			}
			if (this.agent.secretShapeShifter && !this.agent.fellInHole)
			{
				if (this.gc.serverPlayer)
				{
					this.gc.spawnerMain.SpawnAgent(this.agent.tr.position, this.agent, "ShapeShifter", "SecretShapeshifter", this.agent);
				}
				this.agent.agentHitboxScript.GetColorFromString("White", "Eyes");
				this.agent.objectSprite.agentColorDirty = true;
				this.agent.agentHitboxScript.MustRefresh();
				this.agent.agentHitboxScript.UpdateAnim();
				this.agent.secretShapeShifter = false;
				flag = true;
			}
		}
		if (this.agent.resurrect && this.agent.zombified && this.agent.agentName != "Zombie")
		{
			this.agent.inventory.UnequipWeapon(false);
			this.agent.inventory.UnequipArmor(false);
			this.agent.inventory.UnequipArmorHead(false);
			this.agent.oma.hasQuestItem = false;
		}
		if ((!this.agent.resurrect || this.agent.zombified) && this.gc.serverPlayer && this.agent.oma.shookDown)
		{
			this.agent.oma.shookDown = false;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent2 = this.gc.playerAgentList[i];
				if (this.agent.shookDownAgent == agent2)
				{
					this.agent.agentInteractions.BecomeHatefulWithAlliesAllInChunk(this.agent, agent2);
				}
			}
			if (this.agent.shookDownAgent != null)
			{
				this.agent.shookDownAgent.objectMult.RemoveShakedownPerson(this.agent, this.agent.shakedownAmount);
				this.agent.shookDownAgent = null;
			}
		}
		this.agent.melee.meleeHitbox.SetDisabled();
		this.agent.agentItemColliderTr.gameObject.SetActive(false);
		this.agent.UnTrip();
		this.agent.UnJump();
		this.agent.walking = false;
		this.agent.combat.specialAttackTime = 0f;
		if (this.agent.objectMult.chargingSpecialLunge)
		{
			this.agent.objectMult.chargingSpecialLunge = false;
			this.gc.audioHandler.FadeOnClients(this.agent, "LungePrepare");
			this.gc.audioHandler.FadeOnClients(this.agent, "ZombieSpitCharge");
			this.gc.audioHandler.FadeOnClients(this.agent, "ProtectiveShell");
		}
		if (this.agent.objectMult.chargingSpecialCharge)
		{
			this.agent.objectMult.chargingSpecialCharge = false;
			this.gc.audioHandler.StopOnClients(this.agent, "ChargePrepare");
		}
		this.agent.electrocuted = false;
		if (this.agent.underWater)
		{
			this.agent.agentSpriteAnimator.enabled = true;
			this.agent.agentSpriteAnimator.Play("AgentSpriteFloatDead", -1, 0f);
		}
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Dead", 0, this.agent.isPlayer - 1);
		}
		this.agent.SetOpponent(null);
		this.agent.isBattling = false;
		this.agent.inCombat = false;
		this.agent.inFleeCombat = false;
		this.agent.inCombatRecently = false;
		this.RemoveAllStatusEffects(false);
		if (flag)
		{
			this.agent.oma.secretShapeShifter = false;
		}
		if (this.agent.localPlayer)
		{
			for (int j = 0; j < this.StatusEffectList.Count; j++)
			{
				if (this.StatusEffectList[j].statusEffectName == "WerewolfEffect")
				{
					try
					{
						this.RemoveStatusEffect("WerewolfEffect");
						Debug.LogError("Remove Werewolf Status Effect Failsafe 1");
						break;
					}
					catch
					{
						this.StatusEffectList.RemoveAt(j);
						Debug.LogError("Remove Werewolf Status Effect Failsafe 2");
						break;
					}
				}
			}
			for (int k = 0; k < this.TraitList.Count; k++)
			{
				if (this.TraitList[k].traitName == "WerewolfEffect")
				{
					try
					{
						this.RemoveTrait("WerewolfEffect");
						Debug.LogError("Remove Werewolf Trait Failsafe 1");
						break;
					}
					catch
					{
						this.TraitList.RemoveAt(k);
						Debug.LogError("Remove Werewolf Trait Failsafe 2");
						break;
					}
				}
			}
			for (int l = 0; l < this.StatusEffectList.Count; l++)
			{
				if (this.StatusEffectList[l].statusEffectName == "Enraged")
				{
					try
					{
						this.RemoveStatusEffect("Enraged");
						Debug.LogError("Remove Enraged Status Effect Failsafe 1");
						break;
					}
					catch
					{
						this.StatusEffectList.RemoveAt(l);
						Debug.LogError("Remove Enraged Status Effect Failsafe 2");
						break;
					}
				}
			}
			for (int m = 0; m < this.TraitList.Count; m++)
			{
				if (this.TraitList[m].traitName == "Enraged")
				{
					try
					{
						this.RemoveTrait("Enraged");
						Debug.LogError("Remove Enraged Trait Failsafe 1");
						break;
					}
					catch
					{
						this.TraitList.RemoveAt(m);
						Debug.LogError("Remove Enraged Trait Failsafe 2");
						break;
					}
				}
			}
		}
		if (!this.agent.resurrect)
		{
			this.StopInteractionsDead();
		}
		if (this.agent.isPlayer > 0)
		{
			this.agent.interactionHelper.ExitRangeAll();
		}
		for (int n = 0; n < this.gc.playerAgentList.Count; n++)
		{
			Agent agent3 = this.gc.playerAgentList[n];
			if (agent3.localPlayer && agent3.interactionHelper.isActiveAndEnabled)
			{
				agent3.interactionHelper.StartCoroutine(agent3.interactionHelper.RefreshMe());
			}
		}
		if (this.agent.slippedOnBananaPeel)
		{
			if (this.gc.serverPlayer && this.agent.lastHitByAgent != null && this.agent.dead)
			{
				if (this.agent.lastHitByAgent.localPlayer)
				{
					this.gc.unlocks.DoUnlock("Comedian", "Agent");
				}
				else if (!this.agent.lastHitByAgent.localPlayer && this.agent.lastHitByAgent.isPlayer != 0)
				{
					this.agent.lastHitByAgent.objectMult.CallRpcUnlock("Comedian", "Agent");
				}
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.gc.unlocks.DoUnlock("Comedian", "Agent");
			}
		}
		if (this.agent.killerRobot)
		{
			this.gc.unlocks.DoUnlockEarly("KilledKillerRobot", "Extra");
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.CallRpcUnlockAllEarly("KilledKillerRobot", "Extra");
			}
			if (this.agent.extraLight != null)
			{
				if (this.gc.multiplayerMode && this.gc.serverPlayer)
				{
					this.agent.objectMult.CallRpcDestroyExtraLight();
				}
				global::UnityEngine.Object.Destroy(this.agent.extraLight);
			}
		}
		if (this.agent.justHitByAgent2 != null)
		{
			if (this.agent.agentName == "Vampire" && (this.agent.justHitByAgent2.agentName == "Werewolf" || this.agent.justHitByAgent2.agentName == "WerewolfB") && this.agent.justHitByAgent2.isPlayer != 0 && this.agent.justHitByAgent2.localPlayer)
			{
				this.gc.unlocks.DoUnlockEarly("KillVampireAsWerewolf", "Extra");
			}
			if (this.gc.multiplayerMode && this.gc.serverPlayer && (this.agent.justHitByAgent2.isPlayer != 0 || (this.agent.justHitByAgent2.mindControlAgent != null && this.agent.justHitByAgent2.mindControlAgent != this.gc.playerAgent)) && !this.agent.justHitByAgent2.localPlayer && !this.agent.objectMult.clientHasControl && !this.agent.objectMult.givingClientControl && this.agent.isPlayer == 0)
			{
				this.agent.objectMult.giveClientControlCoroutine = this.agent.objectMult.StartCoroutine(this.agent.objectMult.GiveClientControl(this.agent.justHitByAgent2));
			}
		}
		bool flag2 = false;
		for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
		{
			Agent agent4 = this.gc.agentList[num2];
			if (!agent4.warZoneAgent && agent4.isPlayer == 0 && !agent4.objectAgent && !agent4.ghost && !agent4.hologram && !agent4.dead)
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			this.gc.unlocks.DoUnlockEarly("KillEveryoneInLevel", "Extra");
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.CallRpcUnlockAllEarly("KillEveryoneInLevel", "Extra");
			}
		}
		if (this.agent.copBot)
		{
			for (int num3 = 0; num3 < this.gc.agentList.Count; num3++)
			{
				if (this.gc.agentList[num3].copBotAccosting == this.agent.agentID)
				{
					this.gc.agentList[num3].copBotAccosting = -1;
				}
			}
		}
		if (this.agent.hoistingObject != null && !this.agent.FellInHole())
		{
			this.agent.hoistingObject.tr.position = this.agent.tr.position;
			if (this.gc.serverPlayer)
			{
				this.agent.hoistingObject.DestroyMe();
			}
			else
			{
				this.agent.objectMult.CallCmdDestroyHoistingObject(this.agent.hoistingObject.objectNetID, false);
			}
			this.agent.inventory.DontPlayPickupSounds(true);
			this.agent.inventory.EquipWeapon(this.agent.inventory.fist);
			this.agent.inventory.DontPlayPickupSounds(false);
			this.agent.hoistingObject = null;
			this.agent.isHoisting = false;
		}
		int num4 = 0;
		if (this.agent.isPlayer == 0 && !this.agent.FellInHole() && (!this.agent.resurrect || (this.agent.zombified && this.agent.agentName != "Zombie") || this.agent.KnockedOut()) && this.gc.serverPlayer && !killedOnClient)
		{
			if (this.gc.levelType == "Tutorial")
			{
				List<int> list = new List<int>();
				if (this.gc.tutorial.tutorialPart == "PurchaseItem" && this.agent.agentName == "Shopkeeper")
				{
					foreach (InvItem invItem in this.agent.inventory.InvItemList)
					{
						if (invItem.invItemName == "HackingTool")
						{
							Item item = this.gc.spawnerMain.SpillItem(this.agent.tr.position, invItem);
							item.SetCantPickUp(false);
							item.source = this.agent;
							list.Add(num4);
						}
						num4++;
					}
				}
				if (this.agent.agentName == "Bouncer")
				{
					foreach (InvItem invItem2 in this.agent.inventory.InvItemList)
					{
						if (invItem2.invItemName == "Key")
						{
							Item item2 = this.gc.spawnerMain.SpillItem(this.agent.tr.position, invItem2);
							item2.SetCantPickUp(false);
							item2.source = this.agent;
							list.Add(num4);
						}
						num4++;
					}
				}
				using (List<int>.Enumerator enumerator2 = list.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						int num5 = enumerator2.Current;
						this.agent.inventory.InvItemList[num5] = new InvItem();
					}
					goto IL_19CC;
				}
			}
			List<int> list2 = new List<int>();
			foreach (InvItem invItem3 in this.agent.inventory.InvItemList)
			{
				bool flag3 = true;
				if (invItem3.invItemName == "Money" && !this.agent.hasEmployer && !this.agent.hasFormerEmployer && !this.agent.hasPreviousEmployer && !this.agent.stoleStuff && !this.agent.shapeShifter && !this.agent.ghost && !this.agent.mustSpillMoney)
				{
					if (this.gc.streamingWorld)
					{
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.agent.streamingChunkObjectID);
					}
					else
					{
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.agent.agentID);
					}
					if (this.gc.rnd.RandomSelect("MoneySpillChance", "Items") == "No" && !(this.agent.extraVarString == "Money") && !(this.agent.extraVarString2 == "Money") && !(this.agent.extraVarString3 == "Money"))
					{
						flag3 = false;
					}
				}
				if (invItem3.invItemName != null && invItem3.doSpill && (!(invItem3.invItemName == "SlaveHelmet") || !this.slaveHelmetGonnaBlow) && ((!this.agent.arsonist && !this.agent.formerArsonist) || !(invItem3.invItemName == "MolotovCocktail")) && flag3 && (!this.agent.warZoneAgent || !invItem3.cantDropNPC))
				{
					if (invItem3.itemType == "WeaponProjectile" && !invItem3.noRefills)
					{
						invItem3.canHaveExtraAmmo = true;
					}
					Item item3 = this.gc.spawnerMain.SpillItem(this.agent.tr.position, invItem3);
					item3.SetCantPickUp(false);
					item3.source = this.agent;
					item3.canCleanUp = true;
					list2.Add(num4);
				}
				num4++;
			}
			foreach (int num6 in list2)
			{
				this.agent.inventory.InvItemList[num6] = new InvItem();
			}
			if (this.agent.hasSpecialInvDatabase && this.agent.justHitByAgent2 != null && (this.agent.justHitByAgent2.statusEffects.hasTrait("VendorsDropShopItem") || this.agent.justHitByAgent2.statusEffects.hasTrait("VendorsDropShopItem2")) && !this.agent.didShopDrops && this.agent.specialInvDatabase != null)
			{
				this.agent.didShopDrops = true;
				List<InvItem> list3 = new List<InvItem>();
				for (int num7 = 0; num7 < this.agent.specialInvDatabase.InvItemList.Count; num7++)
				{
					InvItem invItem4 = this.agent.specialInvDatabase.InvItemList[num7];
					if (invItem4.invItemName != null && invItem4.doSpill)
					{
						list3.Add(invItem4);
					}
				}
				if (list3.Count > 0)
				{
					if (this.gc.streamingWorld)
					{
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.agent.streamingChunkObjectID);
					}
					else
					{
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.agent.agentID);
					}
					InvItem invItem5 = list3[global::UnityEngine.Random.Range(0, list3.Count)];
					Item item4 = this.gc.spawnerMain.SpillItem(this.agent.tr.position, invItem5);
					item4.SetCantPickUp(false);
					item4.source = this.agent;
					item4.canCleanUp = true;
					if (this.agent.justHitByAgent2.statusEffects.hasTrait("VendorsDropShopItem2"))
					{
						list3 = new List<InvItem>();
						for (int num8 = 0; num8 < this.agent.specialInvDatabase.InvItemList.Count; num8++)
						{
							InvItem invItem6 = this.agent.specialInvDatabase.InvItemList[num8];
							if (invItem6.invItemName != null && invItem6.doSpill && invItem6 != invItem5)
							{
								list3.Add(invItem6);
							}
						}
						if (list3.Count > 0)
						{
							invItem5 = list3[global::UnityEngine.Random.Range(0, list3.Count)];
							Item item5 = this.gc.spawnerMain.SpillItem(this.agent.tr.position, invItem5);
							item5.SetCantPickUp(false);
							item5.source = this.agent;
							item5.canCleanUp = true;
						}
					}
				}
			}
		}
		else if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && !this.gc.mainGUI.menuGUI.endedGame && !this.agent.resurrect && !this.agent.KnockedOut() && !this.agent.suicided)
		{
			List<InvItem> list4 = new List<InvItem>();
			for (int num9 = 0; num9 < this.agent.inventory.InvItemList.Count; num9++)
			{
				try
				{
					if (this.gc.serverPlayer)
					{
						Vector2 vector = this.agent.tr.position;
						if (this.agent.FellInHole())
						{
							vector = this.gc.tileInfo.FindLocationNearLocation(this.agent.mostRecentLandPos2, null, 0.96f, 1.6f, false, false);
						}
						InvItem invItem7 = this.agent.inventory.InvItemList[num9];
						if (invItem7.invItemName != "" && invItem7.invItemName != null && !invItem7.CantDrop(this.agent) && (!(invItem7.invItemName == "SlaveHelmet") || !this.slaveHelmetGonnaBlow))
						{
							Item item6 = this.gc.spawnerMain.SpillItem(vector, invItem7, null, false);
							item6.SetCantPickUp(false);
							item6.source = this.agent;
							item6.dontStealFromGround = true;
						}
					}
					else if (!this.agent.inventory.InvItemList[num9].CantDrop(this.agent))
					{
						list4.Add(this.agent.inventory.InvItemList[num9]);
					}
				}
				catch
				{
					string text = "SpillItem Error: ";
					InvItem invItem8 = this.agent.inventory.InvItemList[num9];
					Debug.LogError(text + ((invItem8 != null) ? invItem8.ToString() : null));
				}
			}
			if (this.agent.mainGUI.invInterface.draggedInvItem != null)
			{
				if (this.gc.serverPlayer)
				{
					Vector2 vector2 = this.agent.tr.position;
					if (this.agent.FellInHole())
					{
						vector2 = this.gc.tileInfo.FindLocationNearLocation(this.agent.mostRecentLandPos2, null, 0.96f, 1.6f, false, false);
					}
					Item item7 = this.gc.spawnerMain.SpillItem(vector2, this.agent.mainGUI.invInterface.draggedInvItem, null, false);
					item7.SetCantPickUp(false);
					item7.source = this.agent;
					item7.dontStealFromGround = true;
				}
				else
				{
					list4.Add(this.agent.mainGUI.invInterface.draggedInvItem);
				}
			}
			string text2 = "Set Money Empty: ";
			Agent agent5 = this.agent;
			Debug.Log(text2 + ((agent5 != null) ? agent5.ToString() : null));
			this.agent.inventory.money = this.agent.inventory.moneyEmpty;
			if (!this.gc.serverPlayer && list4.Count > 0)
			{
				this.agent.objectMult.SpillMultipleItems(list4);
			}
		}
		IL_19CC:
		if (this.agent.isPlayer > 0)
		{
			this.agent.mainGUI.HideEverything();
			this.agent.mainGUI.invInterface.HideTarget();
			this.agent.worldSpaceGUI.HideEverything();
			this.agent.mainGUI.invInterface.HideDraggedItem();
		}
		if (this.gc.coopMode && this.agent.isPlayer > 0)
		{
			string[] array2 = new string[8];
			array2[0] = "Coop Dead Check 1: ";
			int num10 = 1;
			Agent agent6 = this.agent;
			array2[num10] = ((agent6 != null) ? agent6.ToString() : null);
			array2[2] = " - ";
			array2[3] = this.agent.resurrect.ToString();
			array2[4] = " - ";
			array2[5] = this.agent.KnockedOut().ToString();
			array2[6] = " - ";
			array2[7] = this.agent.fellInHole.ToString();
			Debug.Log(string.Concat(array2));
		}
		if (this.agent.isPlayer > 0 && !this.agent.resurrect)
		{
			if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && !this.agent.KnockedOut())
			{
				base.StartCoroutine(this.gc.mainGUI.questNotification.Dead());
				this.agent.stopTime = true;
			}
			else if (this.gc.coopMode)
			{
				string[] array3 = new string[22];
				array3[0] = "Coop Dead Check 2: ";
				int num11 = 1;
				Agent agent7 = this.agent;
				array3[num11] = ((agent7 != null) ? agent7.ToString() : null);
				array3[2] = " - ";
				array3[3] = this.gc.playerAgent.fakeDead.ToString();
				array3[4] = " - ";
				array3[5] = this.gc.playerAgent2.fakeDead.ToString();
				array3[6] = " - ";
				array3[7] = this.gc.playerAgent.finishedLevelImmediate.ToString();
				array3[8] = " - ";
				array3[9] = this.gc.playerAgent2.finishedLevelImmediate.ToString();
				array3[10] = " - ";
				array3[11] = this.gc.playerAgent.health.ToString();
				array3[12] = " - ";
				array3[13] = this.gc.playerAgent2.health.ToString();
				array3[14] = " - ";
				array3[15] = this.gc.playerAgent.KnockedOut().ToString();
				array3[16] = " - ";
				array3[17] = this.gc.playerAgent2.KnockedOut().ToString();
				array3[18] = " - ";
				array3[19] = this.gc.playerAgent.suicided.ToString();
				array3[20] = " - ";
				array3[21] = this.gc.playerAgent2.suicided.ToString();
				Debug.Log(string.Concat(array3));
				if ((this.gc.playerAgent.dead || this.gc.playerAgent.ghost) && (this.gc.playerAgent2.dead || this.gc.playerAgent2.ghost) && !this.gc.playerAgent.resurrect && !this.gc.playerAgent2.resurrect && !this.gc.playerAgent.teleporting && !this.gc.playerAgent2.teleporting)
				{
					string text3 = "Coop Dead Check 3: ";
					Agent agent8 = this.agent;
					Debug.Log(text3 + ((agent8 != null) ? agent8.ToString() : null));
					if ((((!this.gc.playerAgent.fakeDead && !this.gc.playerAgent2.fakeDead) || (this.gc.playerAgent.suicided || this.gc.playerAgent2.suicided || (!this.gc.playerAgent.finishedLevelImmediate && !this.gc.playerAgent2.finishedLevelImmediate)) || (this.gc.playerAgent.health <= 0f && this.gc.playerAgent2.health <= 0f)) && !this.gc.playerAgent.finishedLevelImmediate && !this.gc.playerAgent2.finishedLevelImmediate && this.gc.playerAgent.health <= 0f && this.gc.playerAgent2.health <= 0f && !this.gc.playerAgent.KnockedOut() && !this.gc.playerAgent2.KnockedOut()) || this.gc.playerAgent.suicided || this.gc.playerAgent2.suicided)
					{
						string text4 = "Coop Dead Check 4: ";
						Agent agent9 = this.agent;
						Debug.Log(text4 + ((agent9 != null) ? agent9.ToString() : null));
						if (this.gc.playerAgent.ghost && !this.gc.playerAgent.suicided)
						{
							this.gc.playerAgent.statusEffects.GhostGib();
							this.gc.ScreenShake(0.5f, 40f, this.gc.playerAgent.tr.position, null);
						}
						if (this.gc.coopMode && this.gc.playerAgent2.ghost && !this.gc.playerAgent2.suicided)
						{
							this.gc.playerAgent2.statusEffects.GhostGib();
							this.gc.ScreenShake(0.5f, 40f, this.gc.playerAgent2.tr.position, null);
						}
						base.StartCoroutine(this.gc.mainGUI.questNotification.Dead());
						this.gc.playerAgent.stopTime = true;
						this.gc.playerAgent2.stopTime = true;
						this.gc.playerAgent.fakeDead = false;
						this.gc.playerAgent2.fakeDead = false;
					}
					else if ((this.gc.playerAgent.finishedLevelImmediate || this.gc.playerAgent2.finishedLevelImmediate) && !this.gc.playerAgent.KnockedOut() && !this.gc.playerAgent2.KnockedOut())
					{
						this.agent.finishedLevel = true;
						this.agent.finishedLevelImmediate = true;
						this.agent.stopTime = true;
						base.StartCoroutine(this.EndLevelDeadWait());
						base.StartCoroutine(this.gc.playerAgent.mainGUI.ShowStatsScreenDelayed());
						base.StartCoroutine(this.gc.playerAgent2.mainGUI.ShowStatsScreenDelayed());
					}
				}
			}
			else if (this.gc.fourPlayerMode && !this.gc.arcadeMode && (this.gc.playerAgent.dead || this.gc.playerAgent.ghost || this.gc.playerAgent.inactivePlayer) && (this.gc.playerAgent2.dead || this.gc.playerAgent2.ghost || this.gc.playerAgent2.inactivePlayer) && (this.gc.playerAgent3.dead || this.gc.playerAgent3.ghost || this.gc.playerAgent3.inactivePlayer) && (this.gc.playerAgent4.dead || this.gc.playerAgent4.ghost || this.gc.playerAgent4.inactivePlayer) && !this.gc.playerAgent.resurrect && !this.gc.playerAgent2.resurrect && !this.gc.playerAgent3.resurrect && !this.gc.playerAgent4.resurrect && !this.gc.playerAgent.teleporting && !this.gc.playerAgent2.teleporting && !this.gc.playerAgent3.teleporting && !this.gc.playerAgent4.teleporting)
			{
				if ((((!this.gc.playerAgent.fakeDead && !this.gc.playerAgent2.fakeDead && !this.gc.playerAgent3.fakeDead && !this.gc.playerAgent4.fakeDead) || (this.gc.playerAgent.suicided || this.gc.playerAgent2.suicided || this.gc.playerAgent3.suicided || this.gc.playerAgent4.suicided || (!this.gc.playerAgent.finishedLevelImmediate && !this.gc.playerAgent2.finishedLevelImmediate && !this.gc.playerAgent3.finishedLevelImmediate && !this.gc.playerAgent4.finishedLevelImmediate)) || (this.gc.playerAgent.health <= 0f && this.gc.playerAgent2.health <= 0f && this.gc.playerAgent3.health <= 0f && this.gc.playerAgent4.health <= 0f)) && (!this.gc.playerAgent.finishedLevelImmediate && !this.gc.playerAgent2.finishedLevelImmediate && !this.gc.playerAgent3.finishedLevelImmediate && !this.gc.playerAgent4.finishedLevelImmediate && !this.gc.playerAgent.KnockedOut() && !this.gc.playerAgent2.KnockedOut() && !this.gc.playerAgent3.KnockedOut() && !this.gc.playerAgent4.KnockedOut() && (this.gc.playerAgent.health <= 0f || !this.gc.playerAgent.agentActive)) && (this.gc.playerAgent2.health <= 0f || !this.gc.playerAgent2.agentActive) && (this.gc.playerAgent3.health <= 0f || !this.gc.playerAgent3.agentActive) && (this.gc.playerAgent4.health <= 0f || !this.gc.playerAgent4.agentActive)) || this.gc.playerAgent.suicided || this.gc.playerAgent2.suicided || this.gc.playerAgent3.suicided || this.gc.playerAgent4.suicided)
				{
					for (int num12 = 0; num12 < this.gc.playerAgentList.Count; num12++)
					{
						if (this.gc.playerAgentList[num12].ghost && !this.gc.playerAgentList[num12].suicided)
						{
							this.gc.playerAgentList[num12].statusEffects.GhostGib();
							this.gc.ScreenShake(0.5f, 40f, this.gc.playerAgentList[num12].tr.position, null);
						}
					}
					base.StartCoroutine(this.gc.mainGUI.questNotification.Dead());
					this.gc.playerAgent.stopTime = true;
					this.gc.playerAgent2.stopTime = true;
					this.gc.playerAgent3.stopTime = true;
					this.gc.playerAgent4.stopTime = true;
					this.gc.playerAgent.fakeDead = false;
					this.gc.playerAgent2.fakeDead = false;
					this.gc.playerAgent3.fakeDead = false;
					this.gc.playerAgent4.fakeDead = false;
				}
				else if ((this.gc.playerAgent.finishedLevelImmediate || this.gc.playerAgent2.finishedLevelImmediate || this.gc.playerAgent3.finishedLevelImmediate || this.gc.playerAgent4.finishedLevelImmediate) && !this.gc.playerAgent.KnockedOut() && !this.gc.playerAgent2.KnockedOut() && !this.gc.playerAgent3.KnockedOut() && !this.gc.playerAgent4.KnockedOut())
				{
					this.agent.finishedLevel = true;
					this.agent.finishedLevelImmediate = true;
					this.agent.stopTime = true;
					base.StartCoroutine(this.EndLevelDeadWait());
					base.StartCoroutine(this.gc.playerAgent.mainGUI.ShowStatsScreenDelayed());
					base.StartCoroutine(this.gc.playerAgent2.mainGUI.ShowStatsScreenDelayed());
					base.StartCoroutine(this.gc.playerAgent3.mainGUI.ShowStatsScreenDelayed());
					base.StartCoroutine(this.gc.playerAgent4.mainGUI.ShowStatsScreenDelayed());
				}
			}
			if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && !this.agent.resurrect && !this.agent.KnockedOut())
			{
				this.agent.inventory.ClearInventory(false);
			}
		}
		if (this.agent.resurrect && !killedOnClient && !this.agent.KnockedOut())
		{
			base.StartCoroutine(this.ResurrectSequence());
		}
		this.FreeSlavesOnDeath();
		this.agent.SetGangMuggingOff();
		if (this.agent.isMayor)
		{
			for (int num13 = 0; num13 < this.gc.agentList.Count; num13++)
			{
				if (this.gc.agentList[num13].guardingMayor)
				{
					this.gc.agentList[num13].guardingMayor = false;
					this.gc.agentList[num13].SetFollowing(null);
				}
			}
			if (!this.agent.resurrect)
			{
				this.gc.unlocks.DoUnlock("KillMayor", "Extra");
				if (this.gc.serverPlayer && this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcUnlockAll("KillMayor", "Extra");
				}
				if (this.agent.arrested)
				{
					this.gc.ending.SetMayorTurnover("Arrested");
				}
				else if (this.agent.KnockedOut())
				{
					this.gc.ending.SetMayorTurnover("KnockedOut");
				}
				else
				{
					this.gc.ending.SetMayorTurnover("Dead");
				}
			}
			if (this.agent.zombified)
			{
				this.gc.unlocks.DoUnlock("KillMayor", "Extra");
				if (this.gc.serverPlayer && this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcUnlockAll("KillMayor", "Extra");
				}
				this.gc.ending.SetMayorTurnover("Zombified");
			}
			else if (this.agent.resurrect)
			{
				this.gc.ending.SetMayorTurnover("DeadWithResurrect");
			}
		}
		this.agent.guardingMayor = false;
		if (this.agent.oma.assassinTarget && this.gc.serverPlayer && this.agent.agentName != "Zombie")
		{
			List<Agent> list5 = new List<Agent>();
			for (int num14 = 0; num14 < this.agent.gangMembers.Count; num14++)
			{
				list5.Add(this.agent.gangMembers[num14]);
			}
			if (this.agent.justHitByAgent2 != null && (this.agent.justHitByAgent2.isPlayer != 0 || this.agent.justHitByAgent2.employer != null))
			{
				Agent justHitByAgent = this.agent.justHitByAgent2;
				base.StartCoroutine(this.CheckAssassinTargets(justHitByAgent));
			}
			for (int num15 = 0; num15 < list5.Count; num15++)
			{
				Agent agent10 = list5[num15];
				agent10.gang = 0;
				agent10.gangLeader = false;
				agent10.gangMembers.Clear();
				this.gc.tileInfo.DoWandererRepathSpecific(agent10);
			}
		}
		if (this.gc.serverPlayer && this.agent.danger != null)
		{
			this.agent.danger.DestroyLate();
		}
		if (this.agent.bodyguardedNeed != "")
		{
			this.agent.bodyguardedFilledNeed = true;
			this.agent.bodyguardedNeed = "";
		}
		bool flag4 = false;
		if (damagerObject != null && damagerObject.bulletType != bulletStatus.None && this.agent.justHitByAgent2 != null)
		{
			Agent justHitByAgent2 = this.agent.justHitByAgent2;
			if (justHitByAgent2 != null && justHitByAgent2.statusEffects.hasTrait("BulletsCauseFire") && damagerObject.bulletType != bulletStatus.LeafBlower && damagerObject.bulletType != bulletStatus.ResearchGun && damagerObject.bulletType != bulletStatus.Water && damagerObject.bulletType != bulletStatus.Water2 && damagerObject.bulletType != bulletStatus.FireExtinguisher)
			{
				flag4 = true;
			}
		}
		if ((this.agent.deathMethod == "Fire" || this.agent.deathMethod == "Flamethrower" || this.agent.deathMethod == "FireSpewer" || flag4) && !killedOnClient && !this.agent.burnt && !this.agent.disappeared && (this.agent.isPlayer <= 0 || (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)) && !this.agent.resurrect && !this.agent.oma.bodyGuarded)
		{
			this.gc.spawnerMain.SpawnFire(this.agent, this.agent.go);
		}
		if (this.gc.multiplayerMode && this.agent.localPlayer && !this.agent.resurrect && !this.agent.suicided)
		{
			string text5 = "DeathMethod_" + this.agent.deathMethod;
			string text6 = this.gc.nameDB.GetName("DeathMethod_" + this.agent.deathMethod, "Interface");
			int num16 = 0;
			if (text6.Contains("E_"))
			{
				text5 = this.agent.deathMethodItem;
				text6 = this.gc.nameDB.GetName(this.agent.deathMethodItem, "Item");
				num16 = 1;
			}
			if (text6.Contains("E_"))
			{
				text5 = this.agent.deathMethodObject;
				text6 = this.gc.nameDB.GetName(this.agent.deathMethodObject, "Object");
				num16 = 2;
			}
			string text7;
			if (this.agent.deathKiller.Contains("Playerr") || this.agent.deathKiller == "Nature" || this.agent.deathKiller == "Self" || this.agent.deathKiller == "")
			{
				text7 = "";
			}
			else
			{
				text7 = this.gc.nameDB.GetName(this.agent.deathKiller, "Agent");
			}
			bool flag5 = false;
			if (this.agent.lastHitByAgent != null && this.agent.lastHitByAgent.isPlayer != 0)
			{
				if (this.agent.lastHitByAgent != this.agent)
				{
					if (this.agent.KnockedOut())
					{
						this.agent.objectMult.SendChatAnnouncement("KnockedOutPlayer", this.agent.lastHitByAgent.playerUniqueID, text5, num16);
					}
					else
					{
						this.agent.objectMult.SendChatAnnouncement("DiedPlayer", this.agent.lastHitByAgent.playerUniqueID, text5, num16);
					}
					flag5 = true;
				}
				else
				{
					if (this.agent.KnockedOut())
					{
						this.agent.objectMult.SendChatAnnouncement("KnockedOutSelf", text5, "", num16);
					}
					else
					{
						this.agent.objectMult.SendChatAnnouncement("DiedSelf", text5, "", num16);
					}
					flag5 = true;
				}
			}
			if (text7 != "" && !flag5)
			{
				if (this.agent.KnockedOut())
				{
					this.agent.objectMult.SendChatAnnouncement("KnockedOutAgent", this.agent.deathKiller, text5, num16);
				}
				else
				{
					this.agent.objectMult.SendChatAnnouncement("DiedAgent", this.agent.deathKiller, text5, num16);
				}
				flag5 = true;
			}
			if (text7 == "" && !flag5)
			{
				if (this.agent.KnockedOut())
				{
					this.agent.objectMult.SendChatAnnouncement("KnockedOutOther", text5, "", num16);
				}
				else
				{
					this.agent.objectMult.SendChatAnnouncement("DiedOther", text5, "", num16);
				}
			}
		}
	}

	public IEnumerator CheckAssassinTargets(Agent myHitter)
	{
		List<Agent> agentList = this.gc.activeBrainAgentList;
		this.agent.formerGang = this.agent.gang;
		for (int j = 0; j < agentList.Count; j++)
		{
			agentList[j].formerGang = agentList[j].gang;
		}
		int num;
		for (int i = 0; i < 150; i = num + 1)
		{
			for (int k = 0; k < agentList.Count; k++)
			{
				Agent agent = agentList[k];
				if (agent != myHitter && !agent.dead && !agent.isBigQuestObject)
				{
					Relationship relationship = agent.relationships.GetRelationship(myHitter);
					if ((i < 10 || (agent.formerGang == this.agent.formerGang && this.agent.formerGang != 0 && relationship.relTypeCode == relStatus.Hostile)) && (((agent.movement.HasLOSObject360(myHitter) || (agent.formerGang == this.agent.formerGang && this.agent.formerGang != 0)) && Vector2.Distance(agent.curPosition, myHitter.curPosition) <= agent.LOSRange / myHitter.hardToSeeFromDistance && relationship.relTypeCode != relStatus.Aligned && relationship.relTypeCode != relStatus.Loyal && !myHitter.invisible && !myHitter.disappeared && !myHitter.teleporting && agent.isPlayer == 0 && !agent.isBigQuestObject && !agent.ghost && !agent.objectAgent && !agent.zombified && !agent.inhuman && !agent.oma.hidden && !agent.oma.bodyGuarded && !agent.dead && this.agent.deathMethod != "Tranquilized" && !agent.mechEmpty) || (agent.formerGang == this.agent.formerGang && this.agent.formerGang != 0 && relationship.relTypeCode == relStatus.Hostile && !agent.dead && this.agent.deathMethod != "Tranquilized")) && !agent.QuestInvolvementFull())
					{
						if (agent.formerGang == this.agent.formerGang && this.agent.formerGang != 0 && relationship.relTypeCode != relStatus.Hostile)
						{
							agent.relationships.SetRel(myHitter, "Hateful");
							agent.relationships.AddRelHate(myHitter, 5);
						}
						agent.oma.assassinTargetExtra = true;
						if (!this.gc.quests.bigQuestObjectList.Contains(agent))
						{
							this.gc.quests.bigQuestObjectList.Add(agent);
						}
						agent.isBigQuestObject = true;
						agent.bigQuestType = "Assassin";
						bool flag = false;
						for (int l = 0; l < this.gc.playerAgentList.Count; l++)
						{
							if (this.gc.playerAgentList[l].bigQuest == "Assassin" && this.gc.playerAgentList[l].localPlayer)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							agent.showBigQuestMarker = true;
							agent.bigQuestMarkerAlwaysSeen = true;
							agent.SpawnNewMapMarker();
						}
						agent.bigQuestObjectCountTotalTemp++;
						if (this.gc.multiplayerMode)
						{
							this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent.objectNetID, "Assassin", false);
						}
					}
				}
			}
			yield return new WaitForSeconds(0.1f);
			num = i;
		}
		yield break;
	}

	public void ExplodeAfterDeathChecks()
	{
		bool flag = false;
		if (this.agent.inventory.equippedArmorHead != null && this.agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
		{
			if (this.agent.isPlayer == 0 && !this.agent.disappeared)
			{
				this.agent.objectSprite.flashingRepeatedly = true;
			}
			if (this.gc.serverPlayer)
			{
				base.StartCoroutine(this.UnequipSlaveHelmetLate());
			}
			flag = true;
		}
		if (this.agent.copBot || this.agent.killerRobot)
		{
			if (!this.agent.disappeared)
			{
				this.agent.objectSprite.flashingRepeatedly = true;
			}
			if (this.gc.serverPlayer)
			{
				base.StartCoroutine(this.ExplodeBody());
			}
		}
		if (!flag && !this.agent.copBot && !this.agent.killerRobot)
		{
			if (this.gc.serverPlayer || this.agent.localPlayer)
			{
				this.agent.inventory.UnequipArmorHead(false);
			}
			if (this.gc.challenges.Contains("ExplodingBodies"))
			{
				if (!this.agent.disappeared)
				{
					this.agent.objectSprite.flashingRepeatedly = true;
				}
				if (this.gc.serverPlayer)
				{
					base.StartCoroutine(this.ExplodeBody());
				}
			}
		}
	}

	public void StopInteractionsDead()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (!this.gc.agentList[i].oma.bodyGuarded && this.gc.agentList[i].employer == this.agent)
			{
				string text = "Employed: ";
				Agent agent = this.gc.agentList[i];
				Debug.Log(text + ((agent != null) ? agent.ToString() : null));
				this.agent.agentInteractions.LetGo(this.gc.agentList[i], this.agent);
				if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.gc.agentList[i].rescueForQuest != null)
				{
					string text2 = "Rescue: ";
					Agent agent2 = this.gc.agentList[i];
					Debug.Log(text2 + ((agent2 != null) ? agent2.ToString() : null));
					Agent agent3 = null;
					bool flag = false;
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						Agent agent4 = this.gc.playerAgentList[j];
						if (agent4 != this.agent && (!agent4.dead || agent4.resurrect) && !agent4.ghost && !agent4.fakeDead && !flag)
						{
							flag = true;
							agent3 = agent4;
						}
					}
					if (agent3 != null && !agent3.ghost && (!agent3.dead || agent3.fakeDead))
					{
						this.gc.agentList[i].relationships.JoinParty(agent3);
						this.gc.agentList[i].job = "Follow";
						this.gc.agentList[i].jobCode = jobType.Follow;
						this.gc.agentList[i].SetEmployer(agent3);
						this.gc.agentList[i].SetTraversable("");
						this.gc.agentList[i].SetFollowing(agent3);
					}
				}
			}
			if (this.gc.agentList[i].challengedToFightAgent == this.agent)
			{
				this.gc.agentList[i].challengedToFight = 0;
				this.gc.agentList[i].challengedToFightAgentID = 0;
				this.gc.agentList[i].challengedToFightAgent = null;
				this.gc.agentList[i].SetFollowing(null);
				this.gc.agentList[i].relationships.SetRelHate(this.agent, 0);
				this.gc.agentList[i].relationships.SetRel(this.agent, "Neutral");
			}
		}
	}

	public void FreeSlavesOnDeath()
	{
		if (this.gc.serverPlayer)
		{
			int num = 0;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.slaveOwners.Contains(this.agent) && !agent.dead)
				{
					if (agent.slaveOwners.Count > 1)
					{
						agent.slaveOwners.Remove(this.agent);
						this.agent.slavesOwned.Remove(agent);
						this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
					}
					else
					{
						agent.agentInteractions.FreeSlave(agent);
						for (int j = 0; j < agent.inventory.InvItemList.Count; j++)
						{
							InvItem invItem = agent.inventory.InvItemList[j];
							if (invItem.invItemName == "SlaveHelmet")
							{
								agent.inventory.DestroyItem(invItem);
							}
						}
						if (agent.formerSlaveOwners.Count > 0)
						{
							Agent agent2 = agent.formerSlaveOwners[agent.formerSlaveOwners.Count - 1];
							if (agent2.isPlayer == 0 && agent2.lastHitByAgent != null && agent2.lastHitByAgent.isPlayer != 0)
							{
								if (agent.relationships.GetRelCode(agent2.lastHitByAgent) != relStatus.Aligned)
								{
									agent.relationships.SetRel(agent2.lastHitByAgent, "Loyal");
								}
								for (int k = 0; k < this.gc.agentList.Count; k++)
								{
									if (this.gc.agentList[k].hasEmployer)
									{
										if (this.gc.agentList[k].employer == agent2.lastHitByAgent && this.gc.agentList[k] != this.agent)
										{
											if (agent.relationships.GetRelCode(this.gc.agentList[k]) != relStatus.Aligned)
											{
												agent.relationships.SetRel(this.gc.agentList[k], "Loyal");
											}
											if (this.gc.agentList[k].relationships.GetRelCode(agent) != relStatus.Aligned)
											{
												this.gc.agentList[k].relationships.SetRel(agent, "Loyal");
											}
										}
									}
									else if (this.gc.agentList[k].isPlayer != 0 && this.gc.agentList[k] != agent2.lastHitByAgent && agent.relationships.GetRelCode(this.gc.agentList[k]) != relStatus.Aligned && Vector2.Distance(agent.tr.position, this.gc.agentList[k].tr.position) < 13.44f)
									{
										agent.relationships.SetRel(this.gc.agentList[k], "Loyal");
									}
								}
							}
						}
						if (!this.agent.possessing)
						{
							agent.relationships.SetRel(this.agent, "Hateful");
							agent.relationships.AddRelHate(this.agent, 5);
						}
						num++;
					}
				}
			}
			if (num > 0 && this.agent.isPlayer == 0 && this.agent.lastHitByAgent != null)
			{
				this.agent.lastHitByAgent.skillPoints.AddPoints("FreedSlave", num);
			}
		}
	}

	public void NormalGib()
	{
		if (this.slaveHelmetGonnaBlow)
		{
			this.SlaveHelmetBlow();
			return;
		}
		if ((this.gc.serverPlayer && !this.agent.disappeared) || (!this.gc.serverPlayer && !this.agent.gibbed && !this.agent.fellInHole))
		{
			this.agent.gibbed = true;
			this.Disappear();
			if (this.gc.bloodEnabled)
			{
				if ((!this.agent.overHole || this.agent.underWater) && (!this.agent.warZoneAgent || !this.agent.underWater))
				{
					InvItem invItem = new InvItem();
					invItem.invItemName = "Giblet";
					invItem.SetupDetails(false);
					this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
					invItem.LoadItemSprite("Giblet2");
					this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
					invItem.LoadItemSprite("Giblet3");
					this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
					invItem.LoadItemSprite("Giblet4");
					this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
					invItem.LoadItemSprite("Giblet5");
					this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
					if (!this.agent.underWater)
					{
						this.gc.spawnerMain.SpawnFloorDecal(this.agent.tr.position, "BloodExplosion");
					}
				}
				if (!this.dontDoBloodExplosion)
				{
					this.gc.spawnerMain.SpawnParticleEffect("BloodExplosion", this.agent.tr.position, 0f);
					this.gc.audioHandler.Play(this.agent, "AgentGib");
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CannibalFinish");
				}
			}
			else
			{
				this.gc.spawnerMain.SpawnParticleEffect("WallDestroyed", this.agent.tr.position, 0f);
				if (this.agent.agentName == "Robot")
				{
					this.gc.audioHandler.Play(this.agent, "RobotDeath");
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "AgentDie");
				}
			}
			if (this.agent.isPlayer != 0 && !this.playedPlayerDeath)
			{
				this.gc.audioHandler.Play(this.agent, "PlayerDeath");
			}
		}
	}

	public void IceGib()
	{
		if (this.slaveHelmetGonnaBlow)
		{
			this.SlaveHelmetBlow();
			return;
		}
		if ((this.gc.serverPlayer && !this.agent.disappeared) || (!this.gc.serverPlayer && !this.agent.gibbed && !this.agent.fellInHole))
		{
			this.agent.gibbed = true;
			this.Disappear();
			if ((!this.agent.overHole || this.agent.underWater) && (!this.agent.warZoneAgent || !this.agent.underWater) && this.gc.bloodEnabled)
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = "Giblet";
				invItem.SetupDetails(false);
				invItem.LoadItemSprite("GibletIce1");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				invItem.LoadItemSprite("GibletIce2");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				invItem.LoadItemSprite("GibletIce1");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				invItem.LoadItemSprite("GibletIce2");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				invItem.LoadItemSprite("GibletIce1");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
			}
			this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyedSmoke", this.agent.tr.position, 0f);
			this.gc.audioHandler.Play(this.agent, "IceBreak");
			if (this.agent.isPlayer != 0 && !this.playedPlayerDeath)
			{
				this.gc.audioHandler.Play(this.agent, "PlayerDeath");
			}
		}
	}

	public void GhostGib()
	{
		if ((this.gc.serverPlayer && !this.agent.disappeared) || (!this.gc.serverPlayer && !this.agent.gibbed && !this.agent.fellInHole))
		{
			this.agent.gibbed = true;
			this.Disappear();
			if (this.gc.bloodEnabled && !this.gc.tileInfo.IsOverlappingObject(this.agent.tr.position, "Hole", "Any") && (!this.agent.warZoneAgent || !this.agent.underWater))
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = "Giblet";
				invItem.SetupDetails(false);
				invItem.LoadItemSprite("GibletGhost1");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				invItem.LoadItemSprite("GibletGhost2");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				invItem.LoadItemSprite("GibletGhost3");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				invItem.LoadItemSprite("GibletGhost4");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				invItem.LoadItemSprite("GibletGhost5");
				this.gc.spawnerMain.SpawnWreckage(this.agent.tr.position, invItem, this.agent, null, false);
				if (!this.gc.tileInfo.IsOverlappingObject(this.agent.tr.position, "Water", "Any"))
				{
					this.gc.spawnerMain.SpawnFloorDecal(this.agent.tr.position, "BloodExplosionGhost");
				}
			}
			this.gc.spawnerMain.SpawnParticleEffect("BloodExplosionGhost", this.agent.tr.position, 0f);
			this.gc.audioHandler.Play(this.agent, "AgentGib");
			if (this.agent.isPlayer != 0 && !this.playedPlayerDeath)
			{
				this.gc.audioHandler.Play(this.agent, "PlayerDeath");
			}
			this.gc.ScreenShake(0.25f, 250f, this.agent.tr.position, this.agent);
		}
	}

	public IEnumerator EndJustHitByAgent()
	{
		yield return new WaitForSeconds(0.1f);
		this.agent.SetJustHitByAgent(this.gc.dummyAgent);
		yield break;
	}

	public IEnumerator JustDiedChange()
	{
		yield return null;
		this.agent.justDied = false;
		yield return new WaitForSeconds(0.1f);
		this.agent.justDied2 = false;
		yield break;
	}

	public IEnumerator WaitForGhostRespawn()
	{
		Debug.Log("WaitForGhostRespawn");
		yield return new WaitForSeconds(2f);
		this.RespawnAsGhost();
		yield break;
	}

	public IEnumerator WaitForArcadeContinue()
	{
		if (this.agent.suicided)
		{
			yield return new WaitForSeconds(0.5f);
		}
		else
		{
			yield return new WaitForSeconds(2f);
		}
		this.agent.mainGUI.arcadeGUIScript.EndGame();
		yield break;
	}

	public IEnumerator EndLevelDeadWait()
	{
		yield return null;
		this.agent.fakeDead = false;
		yield break;
	}

	private IEnumerator UnequipSlaveHelmetLate()
	{
		this.slaveHelmetGonnaBlow = true;
		yield return new WaitForSeconds(1.5f);
		if (!this.agent.FellInHole())
		{
			this.SlaveHelmetBlow();
		}
		yield break;
	}

	private IEnumerator ExplodeBody()
	{
		yield return new WaitForSeconds(1.5f);
		if (!this.agent.spawnedExplosion)
		{
			this.agent.spawnedExplosion = true;
			if (!this.agent.FellInHole() && !this.agent.disappeared)
			{
				this.agent.brainUpdate.TurnOnCollision();
				this.gc.spawnerMain.SpawnExplosion(this.agent.lastHitByAgent, this.agent.tr.position, "Normal", false, -1, false, true).noOwnCheck = true;
				if (this.agent.copBot || this.agent.killerRobot || this.agent.electronic)
				{
					this.Disappear();
					if (this.gc.multiplayerMode)
					{
						this.agent.objectMult.Disappear();
					}
				}
			}
		}
		yield break;
	}

	private void SlaveHelmetBlow()
	{
		if (this.slaveHelmetGonnaBlow)
		{
			this.agent.brainUpdate.TurnOnCollision();
			this.slaveHelmetGonnaBlow = false;
			this.agent.inventory.UnequipArmorHead(false);
		}
	}

	public void RespawnAsGhost()
	{
		this.RespawnAsGhost(false);
	}

	public void RespawnAsGhost(bool mustRespawn)
	{
		this.RespawnAsGhost(mustRespawn, false);
	}

	public void RespawnAsGhost(bool mustRespawn, bool startingLevel)
	{
		if (this.respawnAsGhostCoroutine == null)
		{
			this.respawnAsGhostCoroutine = base.StartCoroutine(this.RespawnAsGhost2(mustRespawn, startingLevel));
		}
	}

	public void RestartRespawnAsGhost()
	{
		string text = "RestartRespawnAsGhost ";
		Agent agent = this.agent;
		Debug.Log(text + ((agent != null) ? agent.ToString() : null));
		this.StopRespawnAsGhost();
		base.StartCoroutine(this.RestartRespawnAsGhost2());
	}

	private IEnumerator RestartRespawnAsGhost2()
	{
		yield return null;
		this.RespawnAsGhost(true, true);
		yield break;
	}

	public void StopRespawnAsGhost()
	{
		if (this.respawnAsGhostCoroutine != null)
		{
			string text = "StopRespawnAsGhost ";
			Agent agent = this.agent;
			Debug.Log(text + ((agent != null) ? agent.ToString() : null));
			base.StopCoroutine(this.respawnAsGhostCoroutine);
			this.respawnAsGhostCoroutine = null;
		}
	}

	private IEnumerator RespawnAsGhost2(bool mustRespawn, bool startingLevel)
	{
		int respawnTries = 0;
		bool didRespawn = false;
		do
		{
			if (this.agent.ghost && this.agent.isPlayer > 0)
			{
				this.agent.ghost = false;
				this.agent.objectSprite.agentColorDirty = true;
				this.gc.ghostPlayer = null;
			}
			bool flag = false;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (this.gc.playerAgentList[i] != this.agent)
				{
					string[] array = new string[16];
					array[0] = "Can Respawn Check: ";
					int num = 1;
					Agent agent2 = agent;
					array[num] = ((agent2 != null) ? agent2.ToString() : null);
					array[2] = " - ";
					array[3] = agent.dead.ToString();
					array[4] = " - ";
					array[5] = agent.fakeDead.ToString();
					array[6] = " - ";
					array[7] = agent.KnockedOut().ToString();
					array[8] = " - ";
					array[9] = agent.resurrect.ToString();
					array[10] = " - ";
					array[11] = agent.finishedLevelImmediate.ToString();
					array[12] = " - ";
					array[13] = this.gc.menuGUI.endedGame.ToString();
					array[14] = " - ";
					array[15] = (agent.dead && !agent.fakeDead && !agent.KnockedOut() && !agent.resurrect).ToString();
					Debug.Log(string.Concat(array));
					if ((!agent.dead || agent.fakeDead || agent.KnockedOut() || agent.resurrect) && !agent.finishedLevelImmediate && !this.gc.menuGUI.endedGame)
					{
						flag = true;
					}
				}
			}
			string[] array2 = new string[14];
			array2[0] = "RESPAWN? ";
			array2[1] = respawnTries.ToString();
			array2[2] = " - ";
			int num2 = 3;
			Agent agent3 = this.agent;
			array2[num2] = ((agent3 != null) ? agent3.ToString() : null);
			array2[4] = " - ";
			int num3 = 5;
			Agent ghostPlayer = this.gc.ghostPlayer;
			array2[num3] = ((ghostPlayer != null) ? ghostPlayer.ToString() : null);
			array2[6] = " - ";
			array2[7] = flag.ToString();
			array2[8] = " - ";
			array2[9] = this.agent.ghost.ToString();
			array2[10] = " - ";
			array2[11] = mustRespawn.ToString();
			array2[12] = " - ";
			array2[13] = this.agent.suicided.ToString();
			Debug.Log(string.Concat(array2));
			if (mustRespawn)
			{
				flag = true;
			}
			if (this.agent.suicided)
			{
				flag = false;
			}
			bool flag2 = false;
			if (this.gc.coopMode)
			{
				if (this.gc.ghostPlayer == null)
				{
					flag2 = true;
				}
			}
			else if (this.gc.fourPlayerMode || this.gc.multiplayerMode)
			{
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					if (this.gc.playerAgentList[j] != this.agent && !this.gc.playerAgentList[j].ghost)
					{
						flag2 = true;
					}
				}
			}
			if (startingLevel && this.gc.serverPlayer)
			{
				flag = true;
				flag2 = true;
			}
			if (this.agent.oma.notReadyToEnterLevel && this.agent.isPlayer != 0 && !this.agent.localPlayer)
			{
				flag = false;
			}
			string[] array3 = new string[18];
			array3[0] = "RESPAWN2? ";
			array3[1] = respawnTries.ToString();
			array3[2] = " - ";
			int num4 = 3;
			Agent agent4 = this.agent;
			array3[num4] = ((agent4 != null) ? agent4.ToString() : null);
			array3[4] = " - ";
			int num5 = 5;
			Agent ghostPlayer2 = this.gc.ghostPlayer;
			array3[num5] = ((ghostPlayer2 != null) ? ghostPlayer2.ToString() : null);
			array3[6] = " - ";
			array3[7] = flag.ToString();
			array3[8] = " - ";
			array3[9] = this.agent.ghost.ToString();
			array3[10] = " - ";
			array3[11] = mustRespawn.ToString();
			array3[12] = " - ";
			array3[13] = this.agent.suicided.ToString();
			array3[14] = " - ";
			array3[15] = flag2.ToString();
			array3[16] = " - ";
			array3[17] = this.gc.mainGUI.questNotification.gameIsOver.ToString();
			Debug.Log(string.Concat(array3));
			if (((flag2 && flag) || (mustRespawn && this.agent.localPlayer)) && !this.gc.mainGUI.questNotification.gameIsOver)
			{
				if (this.gc.multiplayerMode)
				{
					this.agent.objectMult.RespawnAsGhost();
				}
				didRespawn = true;
				this.agent.dead = false;
				this.agent.fakeDead = false;
				this.agent.deadFiveSeconds = false;
				this.agent.bodyVanished = false;
				this.agent.bulletsCanPass = true;
				this.agent.meleeCanPass = true;
				this.agent.knockedOut = false;
				this.agent.knockedOutLocal = false;
				this.agent.arrested = false;
				this.agent.gibbed = false;
				this.agent.gun.enabled = true;
				this.agent.melee.enabled = true;
				this.agent.SetOverHole(false);
				this.agent.fellInHole = false;
				this.agent.fellInHoleLocal = false;
				this.agent.fellInHoleWhileDead = false;
				this.agent.agentHitboxScript.dontHitItems = true;
				this.agent.burnt = false;
				this.agent.ghost = true;
				this.agent.objectSprite.flashingRepeatedly = false;
				this.RemoveAllStatusEffects(false);
				this.AddStatusEffect("Ghost", false);
				this.agent.objectSprite.agentColorDirty = true;
				this.agent.health = 0f;
				this.agent.interactingAgent = null;
				this.agent.agentHitboxScript.ExitWater(false);
				if (!this.gc.challenges.Contains("RogueVision") || !this.agent.rogueVisionInvisible)
				{
					this.agent.agentHitboxScript.shadowGO.SetActive(true);
				}
				this.agent.FindSpeed();
				if (this.agent.onIce)
				{
					this.agent.movement.SetPhysics("Ice");
				}
				else
				{
					this.agent.movement.SetPhysics("Normal");
				}
				this.agent.objectSprite.SetRenderer("Off");
				if (this.gc.coopMode)
				{
					if (this.agent.isPlayer == 1)
					{
						this.gc.cameraScript.playerAgent = this.gc.playerAgent2;
					}
					else if (this.agent.isPlayer == 2)
					{
						this.gc.cameraScript.playerAgent = this.gc.playerAgent;
					}
				}
				else if (this.gc.fourPlayerMode)
				{
					Agent agent5 = this.agent.mainGUI.arcadeGUIScript.CanGiveCamera();
					if (agent5 != null)
					{
						this.gc.cameraScript.playerAgent = agent5;
					}
				}
				if (this.gc.coopMode)
				{
					this.gc.ghostPlayer = this.agent;
				}
				if (this.gc.multiplayerMode && this.agent.agentCamera != null)
				{
					this.agent.agentCamera.fastLerpTime = 1f;
				}
				if (this.agent.fire != null)
				{
					this.agent.fire.DestroyMe();
				}
				if (this.agent.lightReal != null)
				{
					this.agent.lightReal.tr.localPosition = new Vector3(0f, 0f, 1f);
				}
				this.agent.go.layer = 17;
				this.agent.agentItemColliderTr.gameObject.SetActive(false);
				this.agent.GetComponent<Rigidbody2D>().isKinematic = false;
				this.agent.EnableColliderIfPossible();
				this.agent.EnableHitboxes(true);
				this.agent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
				if (!this.gc.consoleVersion)
				{
					this.agent.EnableMouseboxes(true);
				}
				this.agent.disappeared = false;
				this.agent.agentSpriteTransform.gameObject.SetActive(true);
				this.agent.agentHitboxScript.shadowGO.SetActive(true);
				if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
				{
					this.agent.playerIdentifier.SetActive(true);
				}
				if (this.agent.lightReal != null)
				{
					this.agent.lightReal.gameObject.SetActive(true);
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.gc.splitScreen)
					{
						this.agent.TeleportToOtherPlayer();
					}
					else
					{
						this.gc.audioHandler.Play(this.agent, "Spawn");
						this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
						base.StartCoroutine(this.agent.DisplayPlayerIndicator(3f));
					}
				}
				else
				{
					this.agent.TeleportToOtherPlayer();
				}
				this.agent.agentHitboxScript.UpdateAnim();
				if (this.agent.hoistingObject != null)
				{
					this.agent.hoistingObject.tr.position = this.agent.tr.position;
					this.agent.hoistingObject.destroyingDisappear = true;
					if (this.gc.serverPlayer)
					{
						this.agent.hoistingObject.DestroyMe();
					}
					else
					{
						this.agent.objectMult.CallCmdDestroyHoistingObject(this.agent.hoistingObject.objectNetID, true);
					}
					this.agent.inventory.DontPlayPickupSounds(true);
					this.agent.inventory.EquipWeapon(this.agent.inventory.fist);
					this.agent.inventory.DontPlayPickupSounds(false);
					this.agent.hoistingObject = null;
					this.agent.isHoisting = false;
				}
				if (this.agent.agentName == "WerewolfB")
				{
					if (this.gc.serverPlayer)
					{
						if (this.agent.isPlayer == 0 || this.agent.localPlayer)
						{
							this.WerewolfTransformBackStart(false);
							this.agent.objectMult.SpecialAbility("WerewolfTransformBack", null);
						}
					}
					else
					{
						this.agent.objectMult.SpecialAbility("WerewolfTransformBackStart", null);
					}
				}
				this.agent.RemoveTypicalCantPressGameplayButtons();
			}
			int num6 = respawnTries;
			respawnTries = num6 + 1;
			Debug.Log(string.Concat(new string[]
			{
				"RESPAWN3? ",
				this.gc.multiplayerMode.ToString(),
				" - ",
				didRespawn.ToString(),
				" - ",
				respawnTries.ToString()
			}));
			yield return new WaitForSeconds(1f);
		}
		while (this.gc.multiplayerMode && !didRespawn && respawnTries < 30 && this.agent != null && !this.gc.finishedLevel);
		this.respawnAsGhostCoroutine = null;
		yield break;
	}

	public void ReturnFromGhost(int myHealth)
	{
		string[] array = new string[8];
		array[0] = "ReturnFromGhost: ";
		int num = 1;
		Agent agent = this.agent;
		array[num] = ((agent != null) ? agent.ToString() : null);
		array[2] = " - ";
		array[3] = this.agent.localPlayer.ToString();
		array[4] = " - ";
		array[5] = this.gc.serverPlayer.ToString();
		array[6] = " - ";
		array[7] = myHealth.ToString();
		Debug.Log(string.Concat(array));
		if (this.agent.localPlayer || (this.gc.serverPlayer && this.agent.isPlayer == 0))
		{
			this.agent.bulletsCanPass = false;
			this.agent.meleeCanPass = false;
			this.agent.ghost = false;
			this.agent.objectSprite.agentColorDirty = true;
			this.gc.audioHandler.Play(this.agent, "AgentRevive");
			this.agent.objectSprite.SetRenderer("Off");
			this.gc.ghostPlayer = null;
			this.agent.go.layer = 20;
			this.agent.agentItemColliderTr.gameObject.SetActive(true);
			this.RemoveStatusEffect("Ghost", false);
			this.agent.agentCamera.RevertTarget(this.agent);
			if (this.gc.serverPlayer && this.agent.hasDangerMajorMinor)
			{
				this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
			}
			this.agent.health = 0f;
			this.ChangeHealth((float)myHealth);
			base.StartCoroutine(this.ReturnFromGhost2());
			this.agent.RemoveTypicalCantPressGameplayButtons();
			if (this.agent.agentName == "WerewolfB")
			{
				if (this.gc.serverPlayer)
				{
					if (this.agent.isPlayer == 0 || this.agent.localPlayer)
					{
						this.WerewolfTransformBackStart(false);
						this.agent.objectMult.SpecialAbility("WerewolfTransformBack", null);
						return;
					}
				}
				else
				{
					this.agent.objectMult.SpecialAbility("WerewolfTransformBackStart", null);
				}
			}
		}
	}

	public IEnumerator ReturnFromGhost2()
	{
		this.agent.statusEffects.justRevived = true;
		yield return null;
		this.agent.statusEffects.justRevived = false;
		yield break;
	}

	public IEnumerator ResurrectSequence()
	{
		yield return null;
		if (this.agent.quickResurrect)
		{
			yield return new WaitForSeconds(0.2f);
		}
		else if (this.agent.zombieWhenDead)
		{
			yield return new WaitForSeconds(2f);
		}
		else
		{
			yield return new WaitForSeconds(2f);
		}
		if (this.gc.mainGUI.questNotification.gameIsOver || (this.agent.isPlayer == 0 && this.agent.zombieWhenDead && this.agent.fellInHole) || (this.agent.isPlayer == 0 && this.agent.resurrect && this.agent.fellInHole))
		{
			this.agent.resurrect = false;
		}
		else
		{
			this.Resurrect(false);
		}
		yield break;
	}

	public void Resurrect(bool wasKnockedOut)
	{
		if (this.agent.finishedLevel || (this.agent.isPlayer != 0 && this.gc.mainGUI.questNotification.gameIsOver))
		{
			return;
		}
		string text = "Resurrect ";
		Agent agent = this.agent;
		Debug.Log(text + ((agent != null) ? agent.ToString() : null) + " - " + wasKnockedOut.ToString());
		this.agent.dead = false;
		this.agent.deadFiveSeconds = false;
		this.agent.bodyVanished = false;
		this.agent.resurrect = false;
		this.agent.gibbed = false;
		this.agent.knockedOutTime = 0f;
		this.agent.deadTime = 0f;
		this.agent.gun.enabled = true;
		this.agent.melee.enabled = true;
		this.agent.bulletsCanPass = false;
		this.agent.meleeCanPass = false;
		this.agent.objectSprite.flashingRepeatedly = false;
		this.playedPlayerDeath = false;
		bool flag = false;
		if (!this.gc.agentFixedUpdateList.Contains(this.agent))
		{
			this.gc.agentFixedUpdateList.Add(this.agent);
		}
		if (this.agent.possessing && !wasKnockedOut)
		{
			if (this.gc.serverPlayer)
			{
				this.agent.statusEffects.DepossessStart(this.agent.inventory.FindItem("Depossessor"), true);
				this.agent.objectMult.SpecialAbility("DepossessDead", null);
			}
			else if (!this.agent.possessingChanging)
			{
				this.agent.objectMult.SpecialAbility("DepossessStartDead", null);
				this.agent.possessingChanging = true;
			}
			flag = true;
		}
		if (this.agent.FellInHole())
		{
			this.agent.SetOverHole(false);
			this.agent.fellInHole = false;
			this.agent.fellInHoleLocal = false;
			this.agent.fellInHoleWhileDead = false;
			this.agent.tr.position = this.agent.mostRecentLandPos2;
			this.agent.agentHitboxScript.PlayWholeBodyAnim("Dead");
			this.agent.wholeBody.transform.Find("WholeBodyContainer").transform.localScale = Vector3.one;
			if (flag)
			{
				this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
			}
		}
		if (this.agent.underWater)
		{
			this.agent.agentSpriteAnimator.enabled = true;
			this.agent.agentSpriteAnimator.Play("AgentSpriteFloat", -1, 0f);
			if (this.agent.depthMask.activeSelf)
			{
				this.agent.depthMask.SetActive(false);
				this.agent.depthMask.SetActive(true);
			}
		}
		if (this.agent.zombified && this.agent.agentName != "Zombie")
		{
			this.gc.audioHandler.Play(this.agent, "AgentReviveZombie");
			this.CreateBuffText("Zombify", this.agent.objectNetID);
		}
		else
		{
			this.gc.audioHandler.Play(this.agent, "AgentRevive");
		}
		this.agent.cantShowHealthBar = 1f;
		if (this.agent.oma.bodyGuarded && !this.hasStatusEffect("Resurrection"))
		{
			if (this.gc.challenges.Contains("LowHealth"))
			{
				this.agent.health = 15f;
			}
			else
			{
				this.agent.health = 30f;
			}
			if ((this.agent.isPlayer == 0 || !this.agent.localPlayer) && this.agent.agentHealthBar != null)
			{
				this.agent.agentHealthBar.ChangeHealth();
			}
		}
		if (this.agent.fullHealthAfterResurrect)
		{
			this.agent.health = (float)((int)this.agent.healthMax);
			this.agent.fullHealthAfterResurrect = false;
		}
		else if (!flag)
		{
			if (this.hasStatusEffect("Resurrection"))
			{
				int num = (int)(this.agent.healthMax / 3f);
				if (num < 25)
				{
					if (this.agent.healthMax < 25f)
					{
						num = (int)this.agent.healthMax;
					}
					else
					{
						num = 25;
					}
				}
				this.agent.health = (float)num;
			}
			else if (this.hasStatusEffect("ExtraLife"))
			{
				this.agent.health = this.agent.healthMax;
			}
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.healthBar.StartChange();
			}
			if ((this.agent.isPlayer == 0 || !this.agent.localPlayer) && this.agent.agentHealthBar != null)
			{
				this.agent.agentHealthBar.ChangeHealth();
			}
		}
		this.agent.objectSprite.SetRenderer("Off");
		this.agent.pathfindingAI.DoMustChangeDirection();
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
		if (this.agent.lightReal != null)
		{
			this.agent.lightReal.tr.localPosition = new Vector3(0f, 0f, 1f);
		}
		if (this.gc.serverPlayer && this.agent.hasDangerMajorMinor)
		{
			this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
		}
		this.agent.EnableColliderIfPossible();
		this.agent.EnableHitboxes(true);
		this.agent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
		this.agent.agentItemColliderTr.gameObject.SetActive(true);
		if (!this.gc.consoleVersion)
		{
			this.agent.EnableMouseboxes(true);
		}
		this.agent.disappeared = false;
		this.agent.agentSpriteTransform.gameObject.SetActive(true);
		if (this.agent.RogueVisionCheck())
		{
			if (!this.agent.underWater)
			{
				this.agent.agentHitboxScript.shadowGO.SetActive(true);
			}
			if (this.agent.lightReal != null)
			{
				this.agent.lightReal.gameObject.SetActive(true);
			}
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
		{
			this.agent.playerIdentifier.SetActive(true);
		}
		this.agent.mostRecentGoal = "";
		this.agent.mostRecentGoalCode = goalType.None;
		this.agent.mostRecentGoalByte = 0;
		Goal goal = new Goal();
		goal.goalName = "InitialGoal";
		goal.goalCode = goalType.InitialGoal;
		goal.brain = this.agent.brain;
		this.agent.brain.Goals.Add(goal);
		this.agent.cantShowHealthBar = 1f;
		if (this.agent.agentHealthBar != null)
		{
			this.agent.agentHealthBar.ChangeHealth();
		}
		if (this.agent.isPlayer > 0)
		{
			this.agent.interactionHelper.gameObject.SetActive(true);
		}
		this.agent.SetJustHitByAgent(this.gc.dummyAgent);
		if (this.agent.stateIndicator != null && this.agent.stateIndicator.curAnim == "Sleep")
		{
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
		}
		if (!this.agent.KnockedOut() && !flag)
		{
			if (this.hasStatusEffect("Resurrection"))
			{
				this.RemoveStatusEffect("Resurrection");
			}
			else if (this.hasStatusEffect("ExtraLife"))
			{
				this.RemoveStatusEffect("ExtraLife");
			}
		}
		this.agent.knockedOut = false;
		this.agent.knockedOutLocal = false;
		this.agent.arrested = false;
		if (flag)
		{
			if (this.gc.challenges.Contains("SuperSpecialCharacters") && ((this.gc.unlocks.isBigQuestCompleted("ShapeShifter") && this.agent.localPlayer) || this.agent.canHaveSuperSpecialAbility) && this.agent.bigQuest == "ShapeShifter")
			{
				this.agent.oma.superSpecialAbility = true;
				if (!this.gc.serverPlayer)
				{
					this.agent.objectMult.CallCmdSetSuperSpecial(true);
				}
			}
			if (!this.agent.oma.superSpecialAbility && !this.hasTrait("NoDepossessHealthLoss"))
			{
				base.StartCoroutine(this.ChangeHealthAfterPossessing());
			}
		}
		this.gc.tileInfo.DirtyWalls();
		if (wasKnockedOut)
		{
			this.agent.health = 0f;
			this.ChangeHealth(this.agent.healthBeforeKnockout);
		}
		if (this.agent.zombified && this.agent.isPlayer == 0)
		{
			this.zombieResurrecting = true;
			if (this.agent.agentName != "Zombie")
			{
				this.agent.relationships.ResetAllRelationships();
			}
			if (this.agent.agentOriginalName == "Gorilla")
			{
				this.agent.agentHitboxScript.SetShirtless(true);
				this.agent.agentHitboxScript.SetPantsless(true);
			}
			if (!this.agent.oma.bodyGuarded)
			{
				this.agent.SetEmployer(null);
				this.agent.SetFollowing(null);
			}
			this.agent.initialOwnerID = this.agent.ownerID;
			this.agent.ownerID = 0;
			bool flag2 = false;
			if (this.agent.zombieSpiritAgent != null)
			{
				if (this.agent.zombieSpiritAgent.CanHaveMoreFollowers(false))
				{
					if (!this.agent.zombieSpiritAgent.dead && !this.agent.zombieSpiritAgent.ghost)
					{
						this.agent.relationships.StartCoroutine(this.agent.relationships.joinPartyDelay(this.agent.zombieSpiritAgent, "GetZombie"));
					}
				}
				else
				{
					flag2 = true;
				}
			}
			if (this.agent.zombifiedByAgent != null)
			{
				Agent agent2 = null;
				if (this.agent.zombifiedByAgent.isPlayer == 0)
				{
					if (this.agent.zombifiedByAgent.employer != null)
					{
						agent2 = this.agent.zombifiedByAgent.employer;
					}
				}
				else
				{
					agent2 = this.agent.zombifiedByAgent;
				}
				if (agent2 != null)
				{
					agent2.CanHaveMoreFollowers(false);
				}
			}
			if (this.agent.agentName != "Zombie")
			{
				bool flag3 = false;
				if (this.hasTrait("Diminutive"))
				{
					flag3 = true;
				}
				this.agent.transforming = true;
				this.agent.agentHitboxScript.hasSetup = false;
				this.gc.spawnerMain.TransformAgent(this.agent, "Zombie");
				if (flag3)
				{
					this.AddTrait("Diminutive", true);
				}
				this.agent.melee.realArm2.enabled = true;
				this.agent.agentHitboxScript.SetupBodyStrings();
				this.agent.transforming = false;
			}
			if (this.agent.zombified)
			{
				this.agent.objectSprite.agentColorDirty = true;
			}
			this.agent.SetDefaultGoal("WanderFar");
			this.agent.statusEffects.ChangeHealth(this.agent.healthMax);
			this.agent.initialStartingChunk = this.agent.startingChunk;
			if (this.agent.prisoner == 0)
			{
				this.agent.startingChunk = 0;
			}
			this.agent.gang = 0;
			this.agent.gangLeader = false;
			this.agent.gangMembers.Clear();
			this.agent.enforcer = false;
			this.agent.shapeShifter = false;
			this.agent.arsonist = false;
			this.agent.formerArsonist = true;
			this.agent.combat.canTakeDrugs = false;
			this.agent.combat.specialAttackTime = 0f;
			if (flag2)
			{
				this.agent.relationships.SetRel(this.agent.zombieSpiritAgent, "Aligned");
			}
			if (this.agent.isPlayer == 0)
			{
				this.agent.agentHealthBar.ChangeHealth();
			}
			if (this.agent.inventory.equippedWeapon != null && this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
			{
				this.agent.inventory.UnequipWeapon(false);
			}
			this.zombieResurrecting = false;
			this.agent.objectSprite.SetRenderer("Off");
		}
		if (this.gc.multiplayerMode)
		{
			this.agent.objectMult.Resurrect();
		}
		this.agent.FindSpeed();
		if (this.agent.onIce)
		{
			this.agent.movement.SetPhysics("Ice");
		}
		else
		{
			this.agent.movement.SetPhysics("Normal");
		}
		if (this.agent.employer != null)
		{
			this.agent.SetFollowing(this.agent.employer);
		}
		if (this.agent.barrelMonkey)
		{
			this.agent.statusEffects.AddTrait("Enraged");
		}
		if (this.agent.oma.bodyGuarded)
		{
			this.agent.BodyguardedSorryMutiny();
		}
		this.agent.agentHitboxScript.wholeBodyMode = 1;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent3 = this.gc.playerAgentList[i];
			if (agent3.localPlayer && agent3.interactionHelper.isActiveAndEnabled)
			{
				agent3.interactionHelper.StartCoroutine(agent3.interactionHelper.RefreshMe());
			}
		}
	}

	private IEnumerator ChangeHealthAfterPossessing()
	{
		while (this.agent.possessing)
		{
			yield return null;
		}
		if (this.agent.health > 15f)
		{
			this.ChangeHealth(-15f);
		}
		else
		{
			this.ChangeHealth(-this.agent.health + 1f);
		}
		yield break;
	}

	public void UseQuickEscapeTeleporter(bool isEndOfFrame)
	{
		if (this.agent.health <= 15f && this.agent.health > 0f && !this.agent.possessing && this.agent.localPlayer && this.agent.inventory.HasItem("QuickEscapeTeleporter"))
		{
			bool flag = true;
			if (this.gc.challenges.Contains("LowHealth"))
			{
				flag = false;
				if (this.agent.health <= 10f)
				{
					flag = true;
				}
			}
			if (flag && !this.GotNonHitDamage() && !this.hasTrait("CantTeleport"))
			{
				if (isEndOfFrame)
				{
					this.agent.inventory.FindItem("QuickEscapeTeleporter").UseItem();
					return;
				}
				this.agent.useQuickEscapeTeleporter = true;
			}
		}
	}

	public void ActivateKillProfiter()
	{
		if (!this.agent.KnockedOut() && this.agent.isPlayer == 0 && this.agent.lastHitByAgent != null && !this.killProfiterActivated)
		{
			this.killProfiterActivated = true;
			if (this.agent.lastHitByAgent.inventory.HasItem("KillProfiter") && this.gc.loadCompleteReally && (this.agent.lastHitByAgent.statusEffects.killProfiterCharges < 20 || this.gc.challenges.Contains("NoLimits")))
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = "Money";
				invItem.invItemCount = 5;
				invItem.SetupDetails(false);
				this.gc.spawnerMain.SpawnStatusText(this.agent.lastHitByAgent, "ItemPickup", invItem.invItemName, "", "ItemPickUp", invItem.invItemCount.ToString());
				this.agent.lastHitByAgent.inventory.AddItem(invItem);
				this.agent.lastHitByAgent.statusEffects.killProfiterCharges++;
			}
			if (this.agent.lastHitByAgent.inventory.HasItem("KillProfiterAmmo"))
			{
				if (this.gc.serverPlayer && !this.agent.lastHitByAgent.localPlayer && this.gc.multiplayerMode)
				{
					this.agent.lastHitByAgent.objectMult.CallRpcItemFunction("KillProfiterAmmo");
				}
				this.agent.lastHitByAgent.statusEffects.ActivateKillProfiterAmmo();
			}
			if (this.agent.lastHitByAgent.inventory.HasItem("KillProfiterHealth"))
			{
				if (this.gc.serverPlayer && !this.agent.lastHitByAgent.localPlayer && this.gc.multiplayerMode)
				{
					this.agent.lastHitByAgent.objectMult.CallRpcItemFunction("KillProfiterHealth");
					return;
				}
				this.agent.lastHitByAgent.statusEffects.ActivateKillProfiterHealth();
			}
		}
	}

	public void ActivateKillProfiterAmmo()
	{
		this.killProfiterAmmoCount++;
		if (this.killProfiterAmmoCount >= 3)
		{
			this.killProfiterAmmoCount = 0;
			List<InvItem> list = new List<InvItem>();
			foreach (InvItem invItem in this.agent.agentInvDatabase.InvItemList)
			{
				if (invItem.itemType == "WeaponProjectile" && invItem.invItemCount < invItem.maxAmmo && !invItem.noRefills && !invItem.Categories.Contains("NotRealWeapons"))
				{
					list.Add(invItem);
				}
			}
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					InvItem invItem2 = list[i];
					int num = (int)((float)invItem2.maxAmmo * 0.15f);
					if (this.gc.challenges.Contains("LowHealth"))
					{
						num /= 3;
					}
					else if (this.gc.challenges.Contains("EveryoneHatesYou"))
					{
						num /= 2;
					}
					if (num == 0)
					{
						num = 1;
					}
					this.gc.mainGUI.invInterface.DirtySlots();
					invItem2.invItemCount += num;
					if (invItem2.invItemCount > invItem2.maxAmmo)
					{
						invItem2.invItemCount = invItem2.maxAmmo;
					}
					this.gc.spawnerMain.SpawnStatusText(this.agent, "ItemPickup", invItem2.invItemName, "", "ItemPickUp", num.ToString());
				}
			}
		}
	}

	public void ActivateKillProfiterHealth()
	{
		if (this.agent.health > 0f)
		{
			this.agent.statusEffects.ChangeHealth(5f);
		}
	}

	public void ActivateBloodlust(int healthNum)
	{
		if (this.agent.health > 0f)
		{
			this.agent.statusEffects.ChangeHealth((float)healthNum);
		}
	}

	public void CreateBuffText(string buffText)
	{
		this.CreateBuffText(buffText, NetworkInstanceId.Invalid);
	}

	public void CreateBuffText(string buffText, NetworkInstanceId cameFromClient)
	{
		if (!this.agent.finishedLevelImmediate)
		{
			this.gc.spawnerMain.SpawnStatusText(this.agent, "Buff", buffText, "StatusEffect", cameFromClient);
		}
	}

	public void CreateDebuffText(string debuffText)
	{
		this.CreateDebuffText(debuffText, NetworkInstanceId.Invalid);
	}

	public void CreateDebuffText(string debuffText, NetworkInstanceId cameFromClient)
	{
		if (!this.agent.finishedLevelImmediate)
		{
			this.gc.spawnerMain.SpawnStatusText(this.agent, "Debuff", debuffText, "StatusEffect", cameFromClient);
		}
	}

	public string GiveRandomStatusEffect(Agent otherAgent, Agent causingAgent)
	{
		string text = this.GiveRandomStatusEffect();
		if (this.agent != otherAgent && otherAgent != null)
		{
			this.agent.relationships.AddRelHate(otherAgent, this.GetStatusEffectHate(text));
		}
		this.AddStatusEffect(text, true, causingAgent);
		return text;
	}

	public string GiveRandomStatusEffect()
	{
		string text = this.gc.Choose<string>("Poisoned", "Slow", new string[] { "Fast", "Strength", "Weak", "Paralyzed", "Accurate", "RenerateHealth", "Confused" });
		this.AddStatusEffect(text);
		return text;
	}

	public string ChooseRandomStatusEffectLake()
	{
		return this.gc.Choose<string>("Poisoned", "Slow", new string[]
		{
			"Weak", "Confused", "Shrunk", "Fast", "Strength", "Accurate", "RegenerateHealth", "AlwaysCrit", "Giant", "Invincible",
			"Invisible", "Resurrection"
		});
	}

	public string ChooseRandomBadStatusEffect()
	{
		return this.gc.Choose<string>("Poisoned", "Slow", new string[] { "Paralyzed", "Acid", "Weak", "Confused" });
	}

	public string ChooseRandomDartStatusEffect()
	{
		return this.gc.Choose<string>("Poisoned", "Slow", new string[] { "Acid", "Weak", "Confused" });
	}

	public string ChooseRandomDrugDealerStatusEffect()
	{
		if (this.agent.oma.assassinTarget)
		{
			return this.gc.Choose<string>("Fast", "Strength", new string[] { "RegenerateHealth", "AlwaysCrit", "Invisible" });
		}
		return this.gc.Choose<string>("Fast", "Strength", new string[] { "RegenerateHealth", "AlwaysCrit", "Invisible", "Resurrection" });
	}

	public string GiveRandomBadStatusEffect()
	{
		string text = this.ChooseRandomBadStatusEffect();
		this.AddStatusEffectSpecial(text, null, null, false);
		return text;
	}

	public string GiveRandomDartStatusEffect()
	{
		string text = this.ChooseRandomDartStatusEffect();
		this.AddStatusEffectSpecial(text, null, null, false);
		return text;
	}

	public bool isPositiveStatusEffect(string statusEffectName)
	{
		return statusEffectName == "Fast" || statusEffectName == "Strength" || statusEffectName == "RegenerateHealth" || statusEffectName == "AlwaysCrit" || statusEffectName == "Invisible" || statusEffectName == "Resurrection" || statusEffectName == "ElectroTouch" || statusEffectName == "Accurate" || statusEffectName == "Giant" || statusEffectName == "Invincible";
	}

	public bool IsAntidoteEffect(string statusEffectName)
	{
		return statusEffectName == "Acid" || statusEffectName == "BadVision" || statusEffectName == "Confused" || statusEffectName == "Cyanide" || statusEffectName == "DecreaseAllStats" || statusEffectName == "Dizzy" || statusEffectName == "DizzyB" || statusEffectName == "Enraged" || statusEffectName == "FeelingUnlucky" || statusEffectName == "Slow" || statusEffectName == "Frozen" || statusEffectName == "HearingBlocked" || statusEffectName == "Nicotine" || statusEffectName == "Paralyzed" || statusEffectName == "Shrunk" || statusEffectName == "Tranquilized" || statusEffectName == "Poisoned" || statusEffectName == "Electrocuted" || statusEffectName == "Weak";
	}

	public int GetStatusEffectTime(string statusEffectName)
	{
		int num = 30;
		bool flag = false;
		if (this.hasTrait("Euphoric"))
		{
			flag = true;
		}
		else if (this.hasTrait("FeelingGood") && this.agent.oma.superSpecialAbility)
		{
			flag = true;
		}
		if (statusEffectName != null)
		{
			uint num2 = <PrivateImplementationDetails>.ComputeStringHash(statusEffectName);
			if (num2 <= 2139919008U)
			{
				if (num2 <= 1158887720U)
				{
					if (num2 <= 616893583U)
					{
						if (num2 <= 396980566U)
						{
							if (num2 != 326459U)
							{
								if (num2 != 240024604U)
								{
									if (num2 == 396980566U)
									{
										if (statusEffectName == "Resurrection")
										{
											num = 9999;
											goto IL_0CD3;
										}
									}
								}
								else if (statusEffectName == "Electrocuted")
								{
									num = 4;
									goto IL_0CD3;
								}
							}
							else if (statusEffectName == "Revenue")
							{
								num = 9999;
								goto IL_0CD3;
							}
						}
						else if (num2 <= 600115964U)
						{
							if (num2 != 582491671U)
							{
								if (num2 == 600115964U)
								{
									if (statusEffectName == "InDebt3")
									{
										num = 9999;
										goto IL_0CD3;
									}
								}
							}
							else if (statusEffectName == "IncreaseAllStats")
							{
								num = 60;
								goto IL_0CD3;
							}
						}
						else if (num2 != 611416086U)
						{
							if (num2 == 616893583U)
							{
								if (statusEffectName == "InDebt2")
								{
									num = 9999;
									goto IL_0CD3;
								}
							}
						}
						else if (statusEffectName == "MindControlling")
						{
							num = 30;
							goto IL_0CD3;
						}
					}
					else if (num2 <= 890391646U)
					{
						if (num2 <= 696556238U)
						{
							if (num2 != 657798949U)
							{
								if (num2 == 696556238U)
								{
									if (statusEffectName == "DeliverPackage")
									{
										goto IL_0CD3;
									}
								}
							}
							else if (statusEffectName == "HearingBlocked")
							{
								num = 30;
								goto IL_0CD3;
							}
						}
						else if (num2 != 856836408U)
						{
							if (num2 == 890391646U)
							{
								if (statusEffectName == "ChargeLevel3")
								{
									if (this.hasTrait("Rechargeable2") || (this.agent.agentName == "RobotPlayer" && this.agent.oma.superSpecialAbility))
									{
										num = 30;
										goto IL_0CD3;
									}
									num = 20;
									goto IL_0CD3;
								}
							}
						}
						else if (statusEffectName == "ChargeLevel1")
						{
							num = 9999;
							goto IL_0CD3;
						}
					}
					else if (num2 <= 940724503U)
					{
						if (num2 != 907169265U)
						{
							if (num2 == 940724503U)
							{
								if (statusEffectName == "ChargeLevel4")
								{
									if (this.hasTrait("Rechargeable2") || (this.agent.agentName == "RobotPlayer" && this.agent.oma.superSpecialAbility))
									{
										num = 30;
										goto IL_0CD3;
									}
									num = 20;
									goto IL_0CD3;
								}
							}
						}
						else if (statusEffectName == "ChargeLevel2")
						{
							if (this.hasTrait("Rechargeable2") || (this.agent.agentName == "RobotPlayer" && this.agent.oma.superSpecialAbility))
							{
								num = 30;
								goto IL_0CD3;
							}
							num = 20;
							goto IL_0CD3;
						}
					}
					else if (num2 != 1051963710U)
					{
						if (num2 == 1158887720U)
						{
							if (statusEffectName == "Poisoned")
							{
								num = 15;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "InvisiblePermanent")
					{
						num = 9999;
						goto IL_0CD3;
					}
				}
				else if (num2 <= 1630177826U)
				{
					if (num2 <= 1392515978U)
					{
						if (num2 != 1253248699U)
						{
							if (num2 != 1353575455U)
							{
								if (num2 == 1392515978U)
								{
									if (statusEffectName == "Withdrawal")
									{
										num = 9999;
										goto IL_0CD3;
									}
								}
							}
							else if (statusEffectName == "Accurate")
							{
								if (flag)
								{
									num = 9999;
									goto IL_0CD3;
								}
								num = 30;
								goto IL_0CD3;
							}
						}
						else if (statusEffectName == "DecreaseAllStats")
						{
							num = 30;
							goto IL_0CD3;
						}
					}
					else if (num2 <= 1530526007U)
					{
						if (num2 != 1402585142U)
						{
							if (num2 == 1530526007U)
							{
								if (statusEffectName == "AboveTheLaw")
								{
									num = 9999;
									goto IL_0CD3;
								}
							}
						}
						else if (statusEffectName == "Cyanide")
						{
							num = 2;
							goto IL_0CD3;
						}
					}
					else if (num2 != 1576624146U)
					{
						if (num2 == 1630177826U)
						{
							if (statusEffectName == "NumbToPain")
							{
								num = 30;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "FeelingGood")
					{
						num = 40;
						goto IL_0CD3;
					}
				}
				else if (num2 <= 2026650957U)
				{
					if (num2 <= 1843952361U)
					{
						if (num2 != 1699695570U)
						{
							if (num2 == 1843952361U)
							{
								if (statusEffectName == "Weak")
								{
									num = 20;
									goto IL_0CD3;
								}
							}
						}
						else if (statusEffectName == "InvisibleLimited")
						{
							num = 10;
							goto IL_0CD3;
						}
					}
					else if (num2 != 1956743933U)
					{
						if (num2 == 2026650957U)
						{
							if (statusEffectName == "Loud")
							{
								num = 30;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "BlockDebuffs")
					{
						num = 30;
						goto IL_0CD3;
					}
				}
				else if (num2 <= 2035761893U)
				{
					if (num2 != 2029889515U)
					{
						if (num2 == 2035761893U)
						{
							if (statusEffectName == "FeelingLucky")
							{
								num = 60;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "ExtraLife")
					{
						num = 9999;
						goto IL_0CD3;
					}
				}
				else if (num2 != 2124726453U)
				{
					if (num2 == 2139919008U)
					{
						if (statusEffectName == "BadVision")
						{
							num = 30;
							goto IL_0CD3;
						}
					}
				}
				else if (statusEffectName == "Enraged")
				{
					if (this.agent.barrelMonkey)
					{
						num = 9999;
						goto IL_0CD3;
					}
					num = 30;
					goto IL_0CD3;
				}
			}
			else if (num2 <= 3656869589U)
			{
				if (num2 <= 2663544814U)
				{
					if (num2 <= 2235217871U)
					{
						if (num2 != 2150197828U)
						{
							if (num2 != 2221174919U)
							{
								if (num2 == 2235217871U)
								{
									if (statusEffectName == "Fast")
									{
										if (flag)
										{
											num = 9999;
											goto IL_0CD3;
										}
										num = 30;
										goto IL_0CD3;
									}
								}
							}
							else if (statusEffectName == "Wet")
							{
								num = 30;
								goto IL_0CD3;
							}
						}
						else if (statusEffectName == "FeelingUnlucky")
						{
							num = 60;
							goto IL_0CD3;
						}
					}
					else if (num2 <= 2555950606U)
					{
						if (num2 != 2376350253U)
						{
							if (num2 == 2555950606U)
							{
								if (statusEffectName == "Confused")
								{
									num = 30;
									goto IL_0CD3;
								}
							}
						}
						else if (statusEffectName == "Drunk")
						{
							num = 30;
							goto IL_0CD3;
						}
					}
					else if (num2 != 2596344995U)
					{
						if (num2 == 2663544814U)
						{
							if (statusEffectName == "Giant")
							{
								if (this.hasTrait("ActualGiant"))
								{
									num = 9999;
									goto IL_0CD3;
								}
								num = 15;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "Frozen")
					{
						num = 10;
						goto IL_0CD3;
					}
				}
				else if (num2 <= 3220392660U)
				{
					if (num2 <= 3132299312U)
					{
						if (num2 != 2872988422U)
						{
							if (num2 == 3132299312U)
							{
								if (statusEffectName == "Invisible")
								{
									num = 15;
									goto IL_0CD3;
								}
							}
						}
						else if (statusEffectName == "ElectroTouch")
						{
							num = 30;
							goto IL_0CD3;
						}
					}
					else if (num2 != 3189461236U)
					{
						if (num2 == 3220392660U)
						{
							if (statusEffectName == "OnFire")
							{
								num = 30;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "Shrunk")
					{
						num = 20;
						goto IL_0CD3;
					}
				}
				else if (num2 <= 3428532393U)
				{
					if (num2 != 3291582400U)
					{
						if (num2 == 3428532393U)
						{
							if (statusEffectName == "NiceSmelling")
							{
								num = 9999;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "AlwaysCrit")
					{
						num = 20;
						goto IL_0CD3;
					}
				}
				else if (num2 != 3576877000U)
				{
					if (num2 == 3656869589U)
					{
						if (statusEffectName == "KillerThrower")
						{
							if (flag)
							{
								num = 9999;
								goto IL_0CD3;
							}
							num = 30;
							goto IL_0CD3;
						}
					}
				}
				else if (statusEffectName == "Acid")
				{
					num = 2;
					goto IL_0CD3;
				}
			}
			else if (num2 <= 3847422896U)
			{
				if (num2 <= 3720654300U)
				{
					if (num2 != 3662480336U)
					{
						if (num2 != 3704133287U)
						{
							if (num2 == 3720654300U)
							{
								if (statusEffectName == "OweCops1")
								{
									num = 9999;
									goto IL_0CD3;
								}
							}
						}
						else if (statusEffectName == "InDebt")
						{
							num = 9999;
							goto IL_0CD3;
						}
					}
					else if (statusEffectName == "Strength")
					{
						num = 30;
						goto IL_0CD3;
					}
				}
				else if (num2 <= 3770987157U)
				{
					if (num2 != 3737199180U)
					{
						if (num2 == 3770987157U)
						{
							if (statusEffectName == "OweCops2")
							{
								num = 9999;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "Invincible")
					{
						num = 15;
						goto IL_0CD3;
					}
				}
				else if (num2 != 3785341371U)
				{
					if (num2 == 3847422896U)
					{
						if (statusEffectName == "Nicotine")
						{
							num = 20;
							goto IL_0CD3;
						}
					}
				}
				else if (statusEffectName == "Paralyzed")
				{
					if (this.agent.agentName == "Robot")
					{
						num = 30;
						goto IL_0CD3;
					}
					num = 15;
					goto IL_0CD3;
				}
			}
			else if (num2 <= 4108025481U)
			{
				if (num2 <= 4025943177U)
				{
					if (num2 != 3988885208U)
					{
						if (num2 == 4025943177U)
						{
							if (statusEffectName == "Tranquilized")
							{
								if (this.hasStatusEffect("Tranquilized"))
								{
									this.agent.tranqTime = Mathf.Clamp(this.agent.tranqTime + 4, 0, 10);
								}
								num = 9999;
								goto IL_0CD3;
							}
						}
					}
					else if (statusEffectName == "Slow")
					{
						num = 20;
						goto IL_0CD3;
					}
				}
				else if (num2 != 4037658778U)
				{
					if (num2 == 4108025481U)
					{
						if (statusEffectName == "RegenerateHealth")
						{
							num = 15;
							goto IL_0CD3;
						}
					}
				}
				else if (statusEffectName == "ZombieSpirit")
				{
					num = 9999;
					goto IL_0CD3;
				}
			}
			else if (num2 <= 4111629937U)
			{
				if (num2 != 4109944165U)
				{
					if (num2 == 4111629937U)
					{
						if (statusEffectName == "Dizzy")
						{
							num = 7;
							goto IL_0CD3;
						}
					}
				}
				else if (statusEffectName == "WerewolfEffect")
				{
					if (this.agent.isPlayer == 0 && this.agent.oma.secretWerewolf)
					{
						num = 9999;
						goto IL_0CD3;
					}
					if (this.agent.oma.superSpecialAbility || this.hasTrait("WerewolfLastLonger"))
					{
						num = 20;
						goto IL_0CD3;
					}
					num = 15;
					goto IL_0CD3;
				}
			}
			else if (num2 != 4129270715U)
			{
				if (num2 == 4280068681U)
				{
					if (statusEffectName == "DizzyB")
					{
						num = 5;
						goto IL_0CD3;
					}
				}
			}
			else if (statusEffectName == "MindControlled")
			{
				num = 9999;
				goto IL_0CD3;
			}
		}
		num = 9999;
		IL_0CD3:
		if (this.hasTrait("StatusEffectsLonger2") && num != 9999)
		{
			num = (int)((float)num * 2f);
		}
		else if (this.hasTrait("StatusEffectsLonger") && num != 9999)
		{
			num = (int)((float)num * 1.5f);
		}
		if (this.hasTrait("StatusEffectsShorter") && num != 9999)
		{
			num = (int)((float)num * 0.5f);
		}
		if (num == 0)
		{
			num = 9999;
		}
		return num;
	}

	public void ChangeStatusEffectTime(string statusEffectName, int timeChange)
	{
		int i = 0;
		while (i < this.StatusEffectList.Count)
		{
			StatusEffect statusEffect = this.StatusEffectList[i];
			if (statusEffect.statusEffectName == statusEffectName)
			{
				statusEffect.curTime += timeChange;
				if (this.agent.isPlayer != 0 && this.agent.localPlayer)
				{
					this.myStatusEffectDisplay.RefreshStatusEffectText();
				}
				if (statusEffect.curTime <= 0)
				{
					this.RemoveStatusEffect(statusEffectName);
					return;
				}
				break;
			}
			else
			{
				i++;
			}
		}
	}

	public void AddictCheck()
	{
		if (((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer)) && this.hasTrait("Addict"))
		{
			if (this.hasStatusEffect("FeelingGood"))
			{
				this.AddStatusEffect("FeelingGood", false, true);
				return;
			}
			if (this.hasStatusEffect("Withdrawal"))
			{
				this.RemoveStatusEffect("Withdrawal", false);
			}
		}
	}

	public void AddStatusEffect(string statusEffectName, Agent otherAgent)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, otherAgent, otherAgent, networkInstanceId, false, -1);
	}

	public void AddStatusEffect(string statusEffectName, Agent otherAgent, Agent causingAgent)
	{
		this.AddStatusEffect(statusEffectName, otherAgent, causingAgent, 0);
	}

	public void AddStatusEffect(string statusEffectName, Agent otherAgent, Agent causingAgent, int dontAddHate)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, true, causingAgent, networkInstanceId, false, -1);
		if (this.agent != otherAgent && otherAgent != null && dontAddHate == 0)
		{
			this.agent.relationships.AddRelHate(otherAgent, this.GetStatusEffectHate(statusEffectName));
		}
	}

	public void AddStatusEffect(string statusEffectName)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, true, null, networkInstanceId, false, -1);
	}

	public void AddStatusEffect(string statusEffectName, int specificTime)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, true, null, networkInstanceId, false, specificTime);
	}

	public void AddStatusEffect(string statusEffectName, bool showText)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, showText, null, networkInstanceId, false, -1);
	}

	public void AddStatusEffect(string statusEffectName, bool showText, bool dontPrevent)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, showText, null, networkInstanceId, dontPrevent, -1);
	}

	public void AddStatusEffect(string statusEffectName, bool showText, bool dontPrevent, int specificTime)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, showText, null, networkInstanceId, dontPrevent, specificTime);
	}

	public void AddStatusEffect(string statusEffectName, Agent otherAgent, Agent causingAgent, bool dontPrevent)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, true, causingAgent, networkInstanceId, dontPrevent, -1);
		if (this.agent != otherAgent && otherAgent != null)
		{
			this.agent.relationships.AddRelHate(otherAgent, this.GetStatusEffectHate(statusEffectName));
		}
	}

	public void AddStatusEffect(string statusEffectName, bool showText, Agent causingAgent)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.AddStatusEffect(statusEffectName, showText, causingAgent, networkInstanceId, false, -1);
	}

	public void AddStatusEffect(string statusEffectName, bool showText, Agent causingAgent, NetworkInstanceId cameFromClient)
	{
		this.AddStatusEffect(statusEffectName, showText, causingAgent, cameFromClient, false, -1);
	}

	public void AddStatusEffect(string statusEffectName, bool showText, Agent causingAgent, NetworkInstanceId cameFromClient, bool dontPrevent)
	{
		this.AddStatusEffect(statusEffectName, showText, causingAgent, cameFromClient, dontPrevent, -1);
	}

	public void AddStatusEffect(string statusEffectName, bool showText, Agent causingAgent, NetworkInstanceId cameFromClient, bool dontPrevent, int specificTime)
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer && (this.agent.dead || this.agent.ghost) && cameFromClient == NetworkInstanceId.Invalid)
		{
			return;
		}
		if (this.agent.preventStatusEffects && !dontPrevent)
		{
			this.CreateBuffText("NoEffect", cameFromClient);
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.TranquilizedResistanceLeader(this.agent);
				return;
			}
		}
		else
		{
			if (this.agent.mechFilled && statusEffectName == "Tranquilized")
			{
				this.CreateBuffText("NoEffect", cameFromClient);
				return;
			}
			if (!this.agent.dead && !this.agent.objectAgent && (!this.agent.ghost || !(statusEffectName == "Resurrection")) && (!(statusEffectName == "Dizzy") || !this.hasStatusEffect("DizzyB")) && (!(statusEffectName == "DizzyB") || !this.hasStatusEffect("Dizzy")))
			{
				this.agent.objectMult.AddStatusEffect(statusEffectName, showText, causingAgent, cameFromClient, dontPrevent, specificTime);
				int num = 0;
				bool flag = true;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				if (statusEffectName != null)
				{
					uint num2 = <PrivateImplementationDetails>.ComputeStringHash(statusEffectName);
					if (num2 <= 2124726453U)
					{
						if (num2 <= 1051963710U)
						{
							if (num2 <= 616893583U)
							{
								if (num2 <= 396980566U)
								{
									if (num2 != 326459U)
									{
										if (num2 != 240024604U)
										{
											if (num2 == 396980566U)
											{
												if (statusEffectName == "Resurrection")
												{
													this.AddictCheck();
												}
											}
										}
										else if (statusEffectName == "Electrocuted")
										{
											this.AddictCheck();
										}
									}
									else if (statusEffectName == "Revenue")
									{
										flag3 = true;
									}
								}
								else if (num2 <= 600115964U)
								{
									if (num2 != 582491671U)
									{
										if (num2 == 600115964U)
										{
											if (statusEffectName == "InDebt3")
											{
												flag3 = true;
											}
										}
									}
									else if (statusEffectName == "IncreaseAllStats")
									{
										this.AddictCheck();
										flag = false;
									}
								}
								else if (num2 != 611416086U)
								{
									if (num2 == 616893583U)
									{
										if (statusEffectName == "InDebt2")
										{
											flag3 = true;
										}
									}
								}
								else if (statusEffectName == "MindControlling")
								{
									flag = false;
								}
							}
							else if (num2 <= 856836408U)
							{
								if (num2 != 657798949U)
								{
									if (num2 != 696556238U)
									{
										if (num2 == 856836408U)
										{
											if (statusEffectName == "ChargeLevel1")
											{
												if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
												{
													flag = false;
												}
												if (!this.agent.wasPossessing && !this.agent.wasTransforming && !this.agent.possessing && !this.agent.transforming)
												{
													this.gc.audioHandler.Play(this.agent, "WithdrawalStart");
												}
											}
										}
									}
									else if (statusEffectName == "DeliverPackage")
									{
										flag = false;
									}
								}
								else if (statusEffectName == "HearingBlocked")
								{
									this.AddictCheck();
								}
							}
							else if (num2 <= 907169265U)
							{
								if (num2 != 890391646U)
								{
									if (num2 == 907169265U)
									{
										if (statusEffectName == "ChargeLevel2")
										{
											if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
											{
												flag = false;
											}
											if (!this.agent.wasPossessing && !this.agent.wasTransforming && !this.agent.possessing && !this.agent.transforming)
											{
												this.gc.audioHandler.Play(this.agent, "WithdrawalStart");
											}
										}
									}
								}
								else if (statusEffectName == "ChargeLevel3")
								{
									if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
									{
										flag = false;
									}
									if (!this.agent.wasPossessing && !this.agent.wasTransforming && !this.agent.possessing && !this.agent.transforming)
									{
										this.gc.audioHandler.Play(this.agent, "WithdrawalStart");
									}
								}
							}
							else if (num2 != 940724503U)
							{
								if (num2 == 1051963710U)
								{
									if (!(statusEffectName == "InvisiblePermanent"))
									{
									}
								}
							}
							else if (statusEffectName == "ChargeLevel4")
							{
								if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
								{
									flag = false;
								}
							}
						}
						else if (num2 <= 1576624146U)
						{
							if (num2 <= 1353575455U)
							{
								if (num2 != 1158887720U)
								{
									if (num2 != 1253248699U)
									{
										if (num2 == 1353575455U)
										{
											if (statusEffectName == "Accurate")
											{
												this.AddictCheck();
											}
										}
									}
									else if (statusEffectName == "DecreaseAllStats")
									{
										this.AddictCheck();
										flag = false;
									}
								}
								else if (statusEffectName == "Poisoned")
								{
									this.AddictCheck();
								}
							}
							else if (num2 <= 1402585142U)
							{
								if (num2 != 1392515978U)
								{
									if (num2 == 1402585142U)
									{
										if (statusEffectName == "Cyanide")
										{
											this.AddictCheck();
											flag = false;
											flag4 = true;
										}
									}
								}
								else if (statusEffectName == "Withdrawal")
								{
									if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
									{
										flag = false;
									}
									if (!this.agent.wasPossessing && !this.agent.wasTransforming && !this.agent.possessing && !this.agent.transforming)
									{
										this.gc.audioHandler.Play(this.agent, "WithdrawalStart");
										this.gc.quests.AddBigQuestPoints(this.agent, "Withdrawal");
									}
								}
							}
							else if (num2 != 1530526007U)
							{
								if (num2 == 1576624146U)
								{
									if (statusEffectName == "FeelingGood")
									{
										if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
										{
											flag = false;
										}
									}
								}
							}
							else if (statusEffectName == "AboveTheLaw")
							{
								flag = false;
							}
						}
						else if (num2 <= 1956743933U)
						{
							if (num2 <= 1699695570U)
							{
								if (num2 != 1630177826U)
								{
									if (num2 == 1699695570U)
									{
										if (statusEffectName == "InvisibleLimited")
										{
											flag = false;
											flag4 = true;
										}
									}
								}
								else if (statusEffectName == "NumbToPain")
								{
									this.AddictCheck();
								}
							}
							else if (num2 != 1843952361U)
							{
								if (num2 == 1956743933U)
								{
									if (statusEffectName == "BlockDebuffs")
									{
										this.AddictCheck();
									}
								}
							}
							else if (statusEffectName == "Weak")
							{
								this.AddictCheck();
							}
						}
						else if (num2 <= 2029889515U)
						{
							if (num2 != 2026650957U)
							{
								if (num2 == 2029889515U)
								{
									if (!(statusEffectName == "ExtraLife"))
									{
									}
								}
							}
							else if (statusEffectName == "Loud")
							{
								this.AddictCheck();
							}
						}
						else if (num2 != 2035761893U)
						{
							if (num2 == 2124726453U)
							{
								if (statusEffectName == "Enraged")
								{
									this.AddictCheck();
									flag4 = true;
								}
							}
						}
						else if (!(statusEffectName == "FeelingLucky"))
						{
						}
					}
					else if (num2 <= 3576877000U)
					{
						if (num2 <= 2663544814U)
						{
							if (num2 <= 2235217871U)
							{
								if (num2 != 2139919008U)
								{
									if (num2 != 2150197828U)
									{
										if (num2 == 2235217871U)
										{
											if (statusEffectName == "Fast")
											{
												this.AddictCheck();
											}
										}
									}
									else if (!(statusEffectName == "FeelingUnlucky"))
									{
									}
								}
								else if (statusEffectName == "BadVision")
								{
									flag = false;
									this.AddictCheck();
								}
							}
							else if (num2 <= 2555950606U)
							{
								if (num2 != 2376350253U)
								{
									if (num2 == 2555950606U)
									{
										if (statusEffectName == "Confused")
										{
											flag = false;
											this.AddictCheck();
										}
									}
								}
								else if (statusEffectName == "Drunk")
								{
									this.AddictCheck();
								}
							}
							else if (num2 != 2596344995U)
							{
								if (num2 == 2663544814U)
								{
									if (statusEffectName == "Giant")
									{
										this.AddictCheck();
										flag = false;
										flag4 = true;
									}
								}
							}
							else if (!(statusEffectName == "Frozen"))
							{
							}
						}
						else if (num2 <= 3189461236U)
						{
							if (num2 != 2872988422U)
							{
								if (num2 != 3132299312U)
								{
									if (num2 == 3189461236U)
									{
										if (statusEffectName == "Shrunk")
										{
											this.AddictCheck();
											flag = false;
											flag4 = true;
										}
									}
								}
								else if (statusEffectName == "Invisible")
								{
									this.AddictCheck();
									flag = false;
									flag4 = true;
								}
							}
							else if (statusEffectName == "ElectroTouch")
							{
								this.AddictCheck();
							}
						}
						else if (num2 <= 3291582400U)
						{
							if (num2 != 3220392660U)
							{
								if (num2 == 3291582400U)
								{
									if (statusEffectName == "AlwaysCrit")
									{
										this.AddictCheck();
									}
								}
							}
							else if (!(statusEffectName == "OnFire"))
							{
							}
						}
						else if (num2 != 3428532393U)
						{
							if (num2 == 3576877000U)
							{
								if (statusEffectName == "Acid")
								{
									this.AddictCheck();
									flag = false;
									flag4 = true;
								}
							}
						}
						else if (statusEffectName == "NiceSmelling")
						{
							flag = false;
						}
					}
					else if (num2 <= 3785341371U)
					{
						if (num2 <= 3704133287U)
						{
							if (num2 != 3656869589U)
							{
								if (num2 != 3662480336U)
								{
									if (num2 == 3704133287U)
									{
										if (statusEffectName == "InDebt")
										{
											flag3 = true;
										}
									}
								}
								else if (statusEffectName == "Strength")
								{
									this.AddictCheck();
								}
							}
							else if (statusEffectName == "KillerThrower")
							{
								this.AddictCheck();
							}
						}
						else if (num2 <= 3737199180U)
						{
							if (num2 != 3720654300U)
							{
								if (num2 == 3737199180U)
								{
									if (statusEffectName == "Invincible")
									{
										this.AddictCheck();
										flag4 = true;
									}
								}
							}
							else if (statusEffectName == "OweCops1")
							{
								flag3 = true;
							}
						}
						else if (num2 != 3770987157U)
						{
							if (num2 == 3785341371U)
							{
								if (statusEffectName == "Paralyzed")
								{
									this.AddictCheck();
								}
							}
						}
						else if (statusEffectName == "OweCops2")
						{
							flag3 = true;
						}
					}
					else if (num2 <= 4037658778U)
					{
						if (num2 <= 3988885208U)
						{
							if (num2 != 3847422896U)
							{
								if (num2 == 3988885208U)
								{
									if (statusEffectName == "Slow")
									{
										this.AddictCheck();
									}
								}
							}
							else if (!(statusEffectName == "Nicotine"))
							{
							}
						}
						else if (num2 != 4025943177U)
						{
							if (num2 == 4037658778U)
							{
								if (statusEffectName == "ZombieSpirit")
								{
									this.agent.zombieSpiritAgent = causingAgent;
								}
							}
						}
						else if (statusEffectName == "Tranquilized")
						{
							this.AddictCheck();
							if (this.hasStatusEffect("Tranquilized"))
							{
								this.agent.tranqTime = Mathf.Clamp(this.agent.tranqTime + 4, 0, 10);
							}
							flag = false;
							flag4 = true;
						}
					}
					else if (num2 <= 4109944165U)
					{
						if (num2 != 4108025481U)
						{
							if (num2 == 4109944165U)
							{
								if (statusEffectName == "WerewolfEffect")
								{
									flag = false;
									flag4 = true;
								}
							}
						}
						else if (statusEffectName == "RegenerateHealth")
						{
							this.AddictCheck();
						}
					}
					else if (num2 != 4111629937U)
					{
						if (num2 == 4280068681U)
						{
							if (statusEffectName == "DizzyB")
							{
								flag4 = true;
							}
						}
					}
					else if (statusEffectName == "Dizzy")
					{
						flag4 = true;
					}
				}
				if (this.hasStatusEffect("BlockDebuffs") && this.IsAntidoteEffect(statusEffectName))
				{
					this.CreateDebuffText(statusEffectName, cameFromClient);
					return;
				}
				if (specificTime == -1)
				{
					num = this.GetStatusEffectTime(statusEffectName);
				}
				else
				{
					num = specificTime;
				}
				if (num == 9999)
				{
					flag2 = true;
					num = 1;
				}
				if (this.agent.oma.hidden)
				{
					this.BecomeNotHidden();
				}
				if (showText)
				{
					this.CreateBuffText(statusEffectName, cameFromClient);
				}
				bool flag5 = false;
				if (this.StatusEffectList != null)
				{
					foreach (StatusEffect statusEffect in this.StatusEffectList)
					{
						if (statusEffect != null && statusEffect.statusEffectName == statusEffectName)
						{
							flag5 = true;
							statusEffect.curTime = num;
						}
					}
				}
				if (!flag5 && this.StatusEffectList != null)
				{
					StatusEffect statusEffect2 = new StatusEffect();
					statusEffect2.statusEffectName = statusEffectName;
					statusEffect2.curTime = num;
					statusEffect2.startTime = num;
					statusEffect2.infiniteTime = flag2;
					statusEffect2.keepBetweenLevels = flag;
					statusEffect2.dontRemoveOnDeath = flag3;
					statusEffect2.removeOnKnockout = flag4;
					statusEffect2.causingAgent = causingAgent;
					if (!this.gc.serverPlayer && this.agent.localPlayer && this.agent.isPlayer != 0 && !this.agent.clientSpawnedAssassins && statusEffect2.statusEffectName == "InDebt3" && !this.gc.challenges.Contains("AssassinsEveryLevel"))
					{
						this.agent.objectMult.SpawnAssassins();
					}
					this.StatusEffectList.Add(statusEffect2);
					if (this.StatusEffectList.Count >= 4 && this.agent.isPlayer != 0 && this.agent.localPlayer)
					{
						this.agent.gc.unlocks.DoUnlockEarly("HaveFourStatusEffects", "Extra");
					}
					if (this.agent.isPlayer > 0 && this.agent.localPlayer)
					{
						this.myStatusEffectDisplay.AddDisplayPiece(statusEffect2, null);
					}
					if (this.gc.levelType != "HomeBase")
					{
						if (specificTime == -1)
						{
							statusEffect2.effectCoroutine = base.StartCoroutine(this.UpdateStatusEffect(statusEffect2, true));
						}
						else
						{
							statusEffect2.effectCoroutine = base.StartCoroutine(this.UpdateStatusEffect(statusEffect2, false));
						}
					}
					this.AddTrait(statusEffectName);
				}
				if (this.agent.isPlayer > 0 && this.agent.localPlayer)
				{
					this.myStatusEffectDisplay.RefreshStatusEffectText();
				}
			}
		}
	}

	public IEnumerator UpdateStatusEffect(StatusEffect myStatusEffect, bool showTextOnRemoval)
	{
		float countSpeed = 1f;
		bool firstTick = true;
		bool flag = true;
		if (this.gc.multiplayerMode && ((this.gc.serverPlayer && this.agent.isPlayer > 0 && !this.agent.localPlayer) || (!this.gc.serverPlayer && !this.agent.localPlayer)))
		{
			flag = false;
		}
		if (flag && this.StatusEffectList != null)
		{
			string text;
			while ((myStatusEffect.curTime > 0 && this.hasStatusEffect(myStatusEffect.statusEffectName) && (!this.agent.disappeared || this.agent.oma.notReadyToEnterLevel || this.agent.FellInHole() || this.agent.teleporting)) || this.agent.FellInHole() || this.agent.teleporting || this.agent.KnockedOut())
			{
				if (!this.agent.FellInHole() && !this.agent.teleporting && !this.agent.KnockedOut() && this.gc.loadComplete && !this.gc.cinematic)
				{
					if (!myStatusEffect.infiniteTime)
					{
						myStatusEffect.prevTime = myStatusEffect.curTime;
						myStatusEffect.curTime--;
					}
					text = myStatusEffect.statusEffectName;
					if (text != null)
					{
						uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
						if (num <= 1158887720U)
						{
							if (num <= 856836408U)
							{
								if (num != 611416086U)
								{
									if (num != 696556238U)
									{
										if (num == 856836408U)
										{
											if (text == "ChargeLevel1")
											{
												countSpeed = 2f;
												int num2 = 20;
												if (this.gc.challenges.Contains("LowHealth"))
												{
													num2 = 10;
												}
												if (this.agent.health > (float)num2 && !firstTick && !this.hasStatusEffect("BlockDebuffs"))
												{
													this.gc.audioHandler.Play(this.agent, "WithdrawalDamage");
													this.agent.deathMethod = "ChargeLevel1";
													this.ChangeHealth(-1f);
												}
											}
										}
									}
									else if (text == "DeliverPackage")
									{
										if (myStatusEffect.curTime <= 4)
										{
											this.gc.spawnerMain.SpawnStatusText(this.agent, "PrivateBuff", (myStatusEffect.curTime + 1).ToString());
										}
										showTextOnRemoval = true;
									}
								}
								else if (!(text == "MindControlling"))
								{
								}
							}
							else if (num <= 907169265U)
							{
								if (num != 890391646U)
								{
									if (num == 907169265U)
									{
										if (text == "ChargeLevel2")
										{
											showTextOnRemoval = false;
										}
									}
								}
								else if (text == "ChargeLevel3")
								{
									showTextOnRemoval = false;
								}
							}
							else if (num != 940724503U)
							{
								if (num == 1158887720U)
								{
									if (text == "Poisoned")
									{
										this.agent.hasSecretKiller = true;
										this.agent.lastHitByAgent = myStatusEffect.causingAgent;
										this.agent.justHitByAgent2 = myStatusEffect.causingAgent;
										this.agent.deathMethod = "Poison";
										if (myStatusEffect.causingAgent != null)
										{
											this.agent.deathKiller = myStatusEffect.causingAgent.agentName;
										}
										if (myStatusEffect.curTime != myStatusEffect.startTime - 1)
										{
											this.gc.audioHandler.Play(this.agent, "WithdrawalDamage");
										}
										if (this.gc.challenges.Contains("LowHealth"))
										{
											this.ChangeHealth(-1f);
										}
										else
										{
											this.ChangeHealth(-2f);
										}
									}
								}
							}
							else if (text == "ChargeLevel4")
							{
								showTextOnRemoval = false;
							}
						}
						else if (num <= 1699695570U)
						{
							if (num != 1392515978U)
							{
								if (num != 1576624146U)
								{
									if (num == 1699695570U)
									{
										if (text == "InvisibleLimited")
										{
											if (myStatusEffect.curTime <= 4)
											{
												this.gc.spawnerMain.SpawnStatusText(this.agent, "PrivateBuff", (myStatusEffect.curTime + 1).ToString());
											}
										}
									}
								}
								else if (text == "FeelingGood")
								{
									showTextOnRemoval = false;
									if (this.hasStatusEffect("Nicotine"))
									{
										myStatusEffect.curTime++;
									}
									else if (myStatusEffect.curTime <= 9)
									{
										this.gc.spawnerMain.SpawnStatusText(this.agent, "PrivateBuff", (myStatusEffect.curTime + 1).ToString());
									}
								}
							}
							else if (text == "Withdrawal")
							{
								countSpeed = 2f;
								int num2 = 20;
								if (this.gc.challenges.Contains("LowHealth"))
								{
									num2 = 10;
								}
								if (this.agent.health > (float)num2 && !firstTick && !this.hasStatusEffect("Nicotine") && !this.hasStatusEffect("BlockDebuffs"))
								{
									this.gc.audioHandler.Play(this.agent, "WithdrawalDamage");
									this.agent.deathMethod = "Withdrawal";
									this.ChangeHealth(-1f);
								}
							}
						}
						else if (num <= 4025943177U)
						{
							if (num != 3220392660U)
							{
								if (num == 4025943177U)
								{
									if (text == "Tranquilized")
									{
										if (this.agent.tranqTime > 0 && this.agent.tranqTime < 10)
										{
											if (this.agent.isPlayer == 0)
											{
												this.gc.spawnerMain.SpawnStatusText(this.agent, "Buff", (10 - this.agent.tranqTime).ToString() ?? "");
											}
											else
											{
												this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSend", (10 - this.agent.tranqTime).ToString() ?? "", this.agent.objectNetID);
											}
										}
										this.agent.tranqTime++;
									}
								}
							}
							else if (text == "OnFire")
							{
								this.agent.lastHitByAgent = myStatusEffect.causingAgent;
								this.agent.justHitByAgent2 = myStatusEffect.causingAgent;
								this.agent.deathMethod = "Fire";
								if (myStatusEffect.causingAgent != null)
								{
									this.agent.deathKiller = myStatusEffect.causingAgent.agentName;
								}
								this.ChangeHealth(-5f);
							}
						}
						else if (num != 4108025481U)
						{
							if (num == 4109944165U)
							{
								if (text == "WerewolfEffect")
								{
									if (myStatusEffect.curTime <= 4 && !this.agent.oma.secretWerewolf)
									{
										this.gc.spawnerMain.SpawnStatusText(this.agent, "PrivateBuff", (myStatusEffect.curTime + 1).ToString());
									}
								}
							}
						}
						else if (text == "RegenerateHealth")
						{
							if (this.gc.challenges.Contains("LowHealth"))
							{
								this.ChangeHealth(1f);
							}
							else
							{
								this.ChangeHealth(2f);
							}
							if (this.hasTrait("HealthItemsGiveFollowersExtraHealth") || this.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
							{
								if (this.gc.serverPlayer)
								{
									for (int i = 0; i < this.gc.agentList.Count; i++)
									{
										Agent agent = this.gc.agentList[i];
										if (agent.employer == this.agent && !agent.dead && Vector2.Distance(agent.employer.tr.position, agent.tr.position) < 10.24f)
										{
											agent.statusEffects.ChangeHealth(1f);
										}
									}
								}
								else
								{
									this.agent.objectMult.CallCmdGiveFollowersHealth(1);
								}
							}
						}
					}
					if (this.agent.tranqTime > 10)
					{
						if (!this.agent.statusEffects.hasStatusEffect("Invincible") && !this.agent.dead)
						{
							this.agent.knockedOut = true;
							this.agent.knockedOutLocal = true;
							this.gc.tileInfo.DirtyWalls();
							this.agent.lastHitByAgent = this.agent.tranqer;
							this.agent.justHitByAgent2 = this.agent.tranqer;
							this.agent.healthBeforeKnockout = this.agent.health;
							this.agent.deathMethod = "Tranquilized";
							this.agent.hasSecretKiller = true;
							if (this.agent.tranqer != null)
							{
								this.agent.deathKiller = this.agent.tranqer.agentName;
							}
							this.ChangeHealth(-200f);
							this.agent.tranqTime = 0;
							string rel = this.agent.relationships.GetRel(this.agent.tranqer);
							if (rel != "Aligned" && rel != "Submissive")
							{
								this.agent.relationships.SetRel(this.agent.tranqer, "Hateful");
								this.agent.dead = false;
								this.agent.relationships.SetRelHate(this.agent.tranqer, 5);
								this.agent.dead = true;
							}
						}
						else
						{
							this.agent.tranqTime = 0;
							this.RemoveStatusEffect("Tranquilized");
						}
					}
				}
				if (this.agent.isPlayer > 0 && this.agent.localPlayer && !myStatusEffect.infiniteTime)
				{
					this.myStatusEffectDisplay.RefreshStatusEffectText();
				}
				firstTick = false;
				yield return new WaitForSeconds(countSpeed);
				text = myStatusEffect.statusEffectName;
				if (text != null)
				{
					if (!(text == "FeelingGood"))
					{
						if (!(text == "ChargeLevel4"))
						{
							if (!(text == "ChargeLevel3"))
							{
								if (text == "ChargeLevel2")
								{
									showTextOnRemoval = false;
								}
							}
							else
							{
								showTextOnRemoval = false;
							}
						}
						else
						{
							showTextOnRemoval = false;
						}
					}
					else
					{
						showTextOnRemoval = false;
						if (this.hasStatusEffect("Nicotine") && myStatusEffect.curTime == 0)
						{
							myStatusEffect.curTime++;
						}
					}
				}
			}
			text = myStatusEffect.statusEffectName;
			if (text != null)
			{
				if (!(text == "ChargeLevel4"))
				{
					if (!(text == "ChargeLevel3"))
					{
						if (text == "ChargeLevel2")
						{
							if (this.hasStatusEffect("ChargeLevel2"))
							{
								this.AddStatusEffect("ChargeLevel1", true, true);
							}
						}
					}
					else if (this.hasStatusEffect("ChargeLevel3"))
					{
						this.AddStatusEffect("ChargeLevel2", true, true);
					}
				}
				else if (this.hasStatusEffect("ChargeLevel4"))
				{
					this.AddStatusEffect("ChargeLevel3", true, true);
				}
			}
			if (!myStatusEffect.infiniteTime && (!this.agent.disappeared || this.agent.FellInHole() || this.agent.teleporting) && (!this.agent.dead || !(myStatusEffect.statusEffectName == "Resurrection")))
			{
				this.removeStatusEffectOnUpdate = true;
				this.RemoveStatusEffect(myStatusEffect.statusEffectName, showTextOnRemoval);
				this.removeStatusEffectOnUpdate = false;
			}
		}
		yield break;
	}

	public IEnumerator UpdateTrait(Trait myTrait)
	{
		float countSpeed = 1f;
		bool flag = true;
		if (this.gc.multiplayerMode && ((this.gc.serverPlayer && this.agent.isPlayer > 0 && !this.agent.localPlayer) || (!this.gc.serverPlayer && !this.agent.localPlayer)))
		{
			flag = false;
		}
		if (flag && this.TraitList != null)
		{
			while (this.TraitList.Contains(myTrait))
			{
				if (this.gc.loadComplete && !this.gc.mainGUI.questNotification.gameIsOver && !this.agent.disappearedArcade)
				{
					string traitName = myTrait.traitName;
					if (traitName != null)
					{
						if (!(traitName == "RegenerateHealthWhenLow"))
						{
							if (!(traitName == "RegenerateHealthWhenLow2"))
							{
								if (!(traitName == "Bodyguard"))
								{
									if (!(traitName == "Addict"))
									{
										if (!(traitName == "Rechargeable"))
										{
											if (!(traitName == "Rechargeable2"))
											{
												goto IL_0717;
											}
											if (!this.hasStatusEffect("ChargeLevel1") && !this.hasStatusEffect("ChargeLevel2") && !this.hasStatusEffect("ChargeLevel3") && !this.hasStatusEffect("ChargeLevel4") && !this.agent.dead && !this.agent.ghost)
											{
												if (this.previousChargeLevel != "")
												{
													this.AddStatusEffect(this.previousChargeLevel, false, true);
													using (List<StatusEffect>.Enumerator enumerator = this.StatusEffectList.GetEnumerator())
													{
														while (enumerator.MoveNext())
														{
															StatusEffect statusEffect = enumerator.Current;
															if (statusEffect != null && statusEffect.statusEffectName.Contains("ChargeLevel") && statusEffect.statusEffectName != "ChargeLevel1")
															{
																statusEffect.curTime = Mathf.Clamp(this.previousChargeTime, 1, 1000);
																this.myStatusEffectDisplay.RefreshStatusEffectText();
															}
														}
														goto IL_0717;
													}
												}
												this.AddStatusEffect("ChargeLevel4", false, true);
												goto IL_0717;
											}
											goto IL_0717;
										}
									}
									else
									{
										if (this.hasStatusEffect("Withdrawal") || this.hasStatusEffect("FeelingGood") || this.agent.dead || this.agent.ghost)
										{
											goto IL_0717;
										}
										if (this.previousAddictTime == -5)
										{
											this.AddStatusEffect("Withdrawal", false, true);
										}
										else
										{
											this.AddStatusEffect("FeelingGood", false, true);
										}
										if (this.previousAddictTime == -5 || this.previousAddictTime == -10)
										{
											goto IL_0717;
										}
										using (List<StatusEffect>.Enumerator enumerator = this.StatusEffectList.GetEnumerator())
										{
											while (enumerator.MoveNext())
											{
												StatusEffect statusEffect2 = enumerator.Current;
												if (statusEffect2 != null && statusEffect2.statusEffectName == "FeelingGood")
												{
													statusEffect2.curTime = Mathf.Clamp(this.previousAddictTime, 1, 1000);
													this.myStatusEffectDisplay.RefreshStatusEffectText();
												}
											}
											goto IL_0717;
										}
									}
									if (!this.hasStatusEffect("ChargeLevel1") && !this.hasStatusEffect("ChargeLevel2") && !this.hasStatusEffect("ChargeLevel3") && !this.hasStatusEffect("ChargeLevel4") && !this.agent.dead && !this.agent.ghost)
									{
										if (this.previousChargeLevel != "")
										{
											this.AddStatusEffect(this.previousChargeLevel, false, true);
											using (List<StatusEffect>.Enumerator enumerator = this.StatusEffectList.GetEnumerator())
											{
												while (enumerator.MoveNext())
												{
													StatusEffect statusEffect3 = enumerator.Current;
													if (statusEffect3 != null && statusEffect3.statusEffectName.Contains("ChargeLevel") && statusEffect3.statusEffectName != "ChargeLevel1")
													{
														statusEffect3.curTime = Mathf.Clamp(this.previousChargeTime, 1, 1000);
														this.myStatusEffectDisplay.RefreshStatusEffectText();
													}
												}
												goto IL_0717;
											}
										}
										this.AddStatusEffect("ChargeLevel4", false, true);
									}
								}
								else
								{
									countSpeed = 1f;
									for (int i = 0; i < this.gc.agentList.Count; i++)
									{
										Agent agent = this.gc.agentList[i];
										if (agent.oma.bodyGuarded && agent.employer == this.agent && Vector2.Distance(this.agent.tr.position, agent.tr.position) > 13.44f)
										{
											int num = 20;
											if (this.gc.challenges.Contains("LowHealth"))
											{
												num = 10;
											}
											if (this.agent.health > (float)num && !this.hasStatusEffect("BlockDebuffs"))
											{
												this.gc.audioHandler.Play(this.agent, "WithdrawalDamage");
												this.agent.deathMethod = "Bodyguard";
												this.ChangeHealth(-1f);
											}
										}
									}
								}
							}
							else
							{
								int num2 = 40;
								if (this.gc.challenges.Contains("LowHealth") || this.agent.isPlayer == 0)
								{
									num2 = 30;
								}
								if (this.agent.health < (float)num2 && this.agent.health < this.agent.healthMax && !this.agent.dead && !this.agent.ghost && this.timeSinceLastDamaged > 4f)
								{
									if (this.hasTrait("RegenerateHealthFaster2"))
									{
										this.ChangeHealth(4f);
									}
									else if (this.hasTrait("RegenerateHealthFaster"))
									{
										this.ChangeHealth(2f);
									}
									else
									{
										this.ChangeHealth(1f);
									}
								}
							}
						}
						else
						{
							int num3 = 20;
							if (this.gc.challenges.Contains("LowHealth") || this.agent.isPlayer == 0)
							{
								num3 = 15;
							}
							if (this.agent.health < (float)num3 && this.agent.health < this.agent.healthMax && !this.agent.dead && !this.agent.ghost && this.timeSinceLastDamaged > 4f)
							{
								if (this.hasTrait("RegenerateHealthFaster2"))
								{
									this.ChangeHealth(4f);
								}
								else if (this.hasTrait("RegenerateHealthFaster"))
								{
									this.ChangeHealth(2f);
								}
								else
								{
									this.ChangeHealth(1f);
								}
							}
						}
					}
				}
				IL_0717:
				yield return new WaitForSeconds(countSpeed);
			}
		}
		yield break;
	}

	public void RemoveStatusEffect(string statusEffectName)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.RemoveStatusEffect(statusEffectName, true, networkInstanceId, true);
	}

	public void RemoveStatusEffect(string statusEffectName, bool showText)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.RemoveStatusEffect(statusEffectName, showText, networkInstanceId, true);
	}

	public void RemoveStatusEffect(string statusEffectName, bool showText, bool playSound)
	{
		NetworkInstanceId networkInstanceId = this.agent.objectMult.IsFromClient();
		this.RemoveStatusEffect(statusEffectName, showText, networkInstanceId, playSound);
	}

	public void RemoveStatusEffect(string statusEffectName, bool showText, NetworkInstanceId cameFromClient)
	{
		this.RemoveStatusEffect(statusEffectName, showText, cameFromClient, true);
	}

	public void RemoveStatusEffect(string statusEffectName, bool showText, NetworkInstanceId cameFromClient, bool playSound)
	{
		this.agent.objectMult.RemoveStatusEffect(statusEffectName, showText, cameFromClient);
		if (this.StatusEffectList != null)
		{
			foreach (StatusEffect statusEffect in this.StatusEffectList)
			{
				if (statusEffect.statusEffectName == statusEffectName)
				{
					if (statusEffect.effectCoroutine != null)
					{
						base.StopCoroutine(statusEffect.effectCoroutine);
						statusEffect.effectCoroutine = null;
					}
					this.StatusEffectList.Remove(statusEffect);
					this.RemoveTrait(statusEffectName);
					if (this.agent.isPlayer > 0 && this.agent.localPlayer)
					{
						this.myStatusEffectDisplay.RemoveDisplayPiece(statusEffect, null);
						this.myStatusEffectDisplay.RefreshStatusEffectText();
					}
					if ((this.agent.dead && !(statusEffectName == "Resurrection")) || !(statusEffectName != "WerewolfEffect") || !showText)
					{
						break;
					}
					if (this.gc.serverPlayer || this.agent.localPlayer)
					{
						this.CreateDebuffText(statusEffectName, cameFromClient);
					}
					if (this.agent.isPlayer > 0 && this.agent.localPlayer && playSound)
					{
						this.gc.audioHandler.Play(this.agent, "LoseStatusEffect");
						break;
					}
					break;
				}
			}
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.myStatusEffectDisplay.RefreshStatusEffectText();
			}
		}
	}

	public void RemoveAllStatusEffects()
	{
		this.RemoveAllStatusEffects(true);
	}

	public void RemoveAllStatusEffects(bool showText)
	{
		this.removingAllStatusEffects = true;
		if (this.StatusEffectList != null)
		{
			bool flag;
			do
			{
				flag = false;
				foreach (StatusEffect statusEffect in this.StatusEffectList)
				{
					try
					{
						if (((!(statusEffect.statusEffectName == "Resurrection") || this.agent.oma.secretShapeShifter) && !(statusEffect.statusEffectName == "ExtraLife") && !statusEffect.dontRemoveOnDeath && (statusEffect.removeOnKnockout || !this.agent.KnockedOut() || this.agent.isPlayer == 0)) || (!this.agent.dead && !this.agent.ghost))
						{
							bool flag2 = true;
							if (this.agent.resurrect)
							{
								if (this.agent.inventory.equippedArmor != null && this.agent.inventory.equippedArmor.contents.Contains(statusEffect.statusEffectName))
								{
									flag2 = false;
								}
								if (this.agent.inventory.equippedArmorHead != null && this.agent.inventory.equippedArmorHead.contents.Contains(statusEffect.statusEffectName))
								{
									flag2 = false;
								}
							}
							if (statusEffect.statusEffectName == "AboveTheLaw" && !this.gc.finishedLevel)
							{
								flag2 = false;
							}
							if (flag2)
							{
								this.RemoveStatusEffect(statusEffect.statusEffectName, showText);
								flag = true;
							}
							break;
						}
					}
					catch
					{
						Debug.LogError("Error removing status effect");
						try
						{
							this.RemoveStatusEffect(statusEffect.statusEffectName, showText);
						}
						catch
						{
							Debug.LogError("Error removing status effect 2");
						}
					}
				}
			}
			while (flag);
		}
		this.removingAllStatusEffects = false;
	}

	public void RemoveAllStatusEffectsNotBetweenLevels()
	{
		this.removingAllStatusEffects = true;
		if (this.StatusEffectList != null)
		{
			bool flag;
			do
			{
				flag = false;
				foreach (StatusEffect statusEffect in this.StatusEffectList)
				{
					if (!statusEffect.keepBetweenLevels || statusEffect.curTime == 0)
					{
						this.RemoveStatusEffect(statusEffect.statusEffectName);
						flag = true;
						break;
					}
				}
			}
			while (flag);
		}
		this.removingAllStatusEffects = false;
	}

	public void RemoveAllTraits()
	{
		this.removingAllTraits = true;
		if (this.TraitList != null)
		{
			bool flag;
			do
			{
				flag = false;
				foreach (Trait trait in this.TraitList)
				{
					if (!this.hasStatusEffect(trait.traitName))
					{
						this.RemoveTrait(trait.traitName);
						flag = true;
						break;
					}
				}
			}
			while (flag);
		}
		this.removingAllTraits = false;
	}

	public void RemoveOriginalTraits()
	{
		if (this.TraitList != null)
		{
			List<Trait> list = new List<Trait>();
			foreach (Trait trait in this.TraitList)
			{
				if ((!trait.addedInGame || trait.upgradedOriginalTrait) && trait.traitName != "IncreaseStatEvery2Levels" && trait.traitName != "Bodyguard")
				{
					list.Add(trait);
				}
			}
			bool flag;
			do
			{
				flag = false;
				foreach (Trait trait2 in list)
				{
					if (!this.hasStatusEffect(trait2.traitName))
					{
						this.RemoveTrait(trait2.traitName);
						list.Remove(trait2);
						flag = true;
						break;
					}
				}
			}
			while (flag);
		}
	}

	public int GetStatusEffectHate(string statusEffectName)
	{
		this.agent.dontHate = false;
		if (statusEffectName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(statusEffectName);
			if (num <= 2596344995U)
			{
				if (num <= 1402585142U)
				{
					if (num <= 657798949U)
					{
						if (num <= 396980566U)
						{
							if (num != 240024604U)
							{
								if (num != 396980566U)
								{
									return 0;
								}
								if (!(statusEffectName == "Resurrection"))
								{
									return 0;
								}
								this.agent.dontHate = true;
							}
							else
							{
								if (!(statusEffectName == "Electrocuted"))
								{
									return 0;
								}
								return 5;
							}
						}
						else if (num != 582491671U)
						{
							if (num != 657798949U)
							{
								return 0;
							}
							if (!(statusEffectName == "HearingBlocked"))
							{
								return 0;
							}
							return 5;
						}
						else
						{
							if (!(statusEffectName == "IncreaseAllStats"))
							{
								return 0;
							}
							this.agent.dontHate = true;
						}
					}
					else if (num <= 1253248699U)
					{
						if (num != 1158887720U)
						{
							if (num != 1253248699U)
							{
								return 0;
							}
							if (!(statusEffectName == "DecreaseAllStats"))
							{
								return 0;
							}
							return 5;
						}
						else
						{
							if (!(statusEffectName == "Poisoned"))
							{
								return 0;
							}
							return 5;
						}
					}
					else if (num != 1353575455U)
					{
						if (num != 1402585142U)
						{
							return 0;
						}
						if (!(statusEffectName == "Cyanide"))
						{
							return 0;
						}
						return 5;
					}
					else
					{
						if (!(statusEffectName == "Accurate"))
						{
							return 0;
						}
						this.agent.dontHate = true;
					}
				}
				else if (num <= 2139919008U)
				{
					if (num <= 1843952361U)
					{
						if (num != 1630177826U)
						{
							if (num != 1843952361U)
							{
								return 0;
							}
							if (!(statusEffectName == "Weak"))
							{
								return 0;
							}
							return 5;
						}
						else
						{
							if (!(statusEffectName == "NumbToPain"))
							{
								return 0;
							}
							this.agent.dontHate = true;
						}
					}
					else if (num != 2026650957U)
					{
						if (num != 2139919008U)
						{
							return 0;
						}
						if (!(statusEffectName == "BadVision"))
						{
							return 0;
						}
						return 5;
					}
					else
					{
						if (!(statusEffectName == "Loud"))
						{
							return 0;
						}
						return 5;
					}
				}
				else if (num <= 2235217871U)
				{
					if (num != 2221174919U)
					{
						if (num != 2235217871U)
						{
							return 0;
						}
						if (!(statusEffectName == "Fast"))
						{
							return 0;
						}
						this.agent.dontHate = true;
					}
					else
					{
						if (!(statusEffectName == "Wet"))
						{
							return 0;
						}
						return 5;
					}
				}
				else if (num != 2376350253U)
				{
					if (num != 2555950606U)
					{
						if (num != 2596344995U)
						{
							return 0;
						}
						if (!(statusEffectName == "Frozen"))
						{
							return 0;
						}
						return 5;
					}
					else
					{
						if (!(statusEffectName == "Confused"))
						{
							return 0;
						}
						return 5;
					}
				}
				else
				{
					if (!(statusEffectName == "Drunk"))
					{
						return 0;
					}
					return 5;
				}
			}
			else if (num <= 3737199180U)
			{
				if (num <= 3291582400U)
				{
					if (num <= 3189461236U)
					{
						if (num != 3132299312U)
						{
							if (num != 3189461236U)
							{
								return 0;
							}
							if (!(statusEffectName == "Shrunk"))
							{
								return 0;
							}
							return 5;
						}
						else
						{
							if (!(statusEffectName == "Invisible"))
							{
								return 0;
							}
							this.agent.dontHate = true;
						}
					}
					else if (num != 3220392660U)
					{
						if (num != 3291582400U)
						{
							return 0;
						}
						if (!(statusEffectName == "AlwaysCrit"))
						{
							return 0;
						}
						this.agent.dontHate = true;
					}
					else
					{
						if (!(statusEffectName == "OnFire"))
						{
							return 0;
						}
						return 5;
					}
				}
				else if (num <= 3576877000U)
				{
					if (num != 3428532393U)
					{
						if (num != 3576877000U)
						{
							return 0;
						}
						if (!(statusEffectName == "Acid"))
						{
							return 0;
						}
						return 5;
					}
					else
					{
						if (!(statusEffectName == "NiceSmelling"))
						{
							return 0;
						}
						this.agent.dontHate = true;
					}
				}
				else if (num != 3656869589U)
				{
					if (num != 3662480336U)
					{
						if (num != 3737199180U)
						{
							return 0;
						}
						if (!(statusEffectName == "Invincible"))
						{
							return 0;
						}
						this.agent.dontHate = true;
					}
					else
					{
						if (!(statusEffectName == "Strength"))
						{
							return 0;
						}
						this.agent.dontHate = true;
					}
				}
				else
				{
					if (!(statusEffectName == "KillerThrower"))
					{
						return 0;
					}
					this.agent.dontHate = true;
				}
			}
			else if (num <= 4025943177U)
			{
				if (num <= 3847422896U)
				{
					if (num != 3785341371U)
					{
						if (num != 3847422896U)
						{
							return 0;
						}
						if (!(statusEffectName == "Nicotine"))
						{
							return 0;
						}
						return 5;
					}
					else
					{
						if (!(statusEffectName == "Paralyzed"))
						{
							return 0;
						}
						return 5;
					}
				}
				else if (num != 3988885208U)
				{
					if (num != 4025943177U)
					{
						return 0;
					}
					if (!(statusEffectName == "Tranquilized"))
					{
						return 0;
					}
					return 5;
				}
				else
				{
					if (!(statusEffectName == "Slow"))
					{
						return 0;
					}
					return 5;
				}
			}
			else if (num <= 4108025481U)
			{
				if (num != 4037658778U)
				{
					if (num != 4108025481U)
					{
						return 0;
					}
					if (!(statusEffectName == "RegenerateHealth"))
					{
						return 0;
					}
					this.agent.dontHate = true;
				}
				else
				{
					if (!(statusEffectName == "ZombieSpirit"))
					{
						return 0;
					}
					return 5;
				}
			}
			else if (num != 4109944165U)
			{
				if (num != 4111629937U)
				{
					if (num != 4280068681U)
					{
						return 0;
					}
					if (!(statusEffectName == "DizzyB"))
					{
						return 0;
					}
					return 5;
				}
				else
				{
					if (!(statusEffectName == "Dizzy"))
					{
						return 0;
					}
					return 5;
				}
			}
			else
			{
				if (!(statusEffectName == "WerewolfEffect"))
				{
					return 0;
				}
				return 5;
			}
			return 0;
		}
		return 0;
	}

	public void AddTrait(string traitName)
	{
		this.AddTrait(traitName, false, false);
	}

	public void AddTrait(string traitName, bool isStarting)
	{
		this.AddTrait(traitName, isStarting, false);
	}

	public void AddTrait(string traitName, bool isStarting, bool justRefresh)
	{
		bool flag = true;
		if (this.TraitList == null)
		{
			flag = false;
		}
		else if (!justRefresh)
		{
			foreach (Trait trait in this.TraitList)
			{
				if (trait.traitName == traitName || trait.traitName == traitName + "2")
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			Unlock unlock = this.gc.unlocks.GetUnlock(traitName, "Trait");
			bool flag2 = false;
			if (unlock != null)
			{
				if (unlock.isUpgrade)
				{
					for (int i = 0; i < this.TraitList.Count; i++)
					{
						Unlock unlock2 = this.gc.unlocks.GetUnlock(this.TraitList[i].traitName, "Trait");
						if (unlock2 != null && unlock2.upgrade == traitName)
						{
							if (!this.TraitList[i].addedInGame)
							{
								flag2 = true;
							}
							this.RemoveTrait(unlock2.unlockName);
							break;
						}
					}
				}
				if (unlock.replacing != "" && unlock.replacing != null)
				{
					Unlock unlock3 = this.gc.unlocks.GetUnlock(unlock.replacing, "Trait");
					if (!unlock3.removal)
					{
						bool flag3 = true;
						for (int j = 0; j < this.TraitList.Count; j++)
						{
							if (this.TraitList[j].traitName == unlock3.unlockName || this.TraitList[j].traitName == unlock3.unlockName + "2")
							{
								flag3 = false;
								break;
							}
						}
						if (!flag3)
						{
							return;
						}
						traitName = unlock.replacing;
					}
				}
				else if (unlock.removal)
				{
					return;
				}
			}
			Trait trait2 = new Trait();
			trait2.traitName = traitName;
			if (flag2)
			{
				trait2.upgradedOriginalTrait = true;
			}
			if (!justRefresh)
			{
				this.TraitList.Add(trait2);
				if (this.gc.loadComplete && !isStarting && (!this.gc.fourPlayerMode || !this.agent.justSpawnedFourPlayer) && !this.agent.justStartedGameClient && !this.agent.currentlySettingUpStats)
				{
					trait2.addedInGame = true;
				}
				else if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
				{
					if (this.agent.localPlayer)
					{
						trait2.justAddedForNewCharacterEveryLevel = true;
					}
					else if (!this.agent.localPlayer && this.gc.serverPlayer && (this.agent.isPlayer != 0 || this.agent.playerColor != 0))
					{
						trait2.justAddedForNewCharacterEveryLevel = true;
					}
				}
				if (this.agent.isPlayer > 0 && this.agent.localPlayer && !this.hasStatusEffect(traitName) && (this.gc.sessionDataBig.curLevelEndless != 1 || this.gc.loadComplete) && trait2.addedInGame && !this.gc.loadLevel.restartingGame)
				{
					this.myTraitDisplay.AddDisplayPiece(null, trait2);
					this.myTraitDisplay.RefreshStatusEffectText();
					if (!isStarting)
					{
						this.agent.objectMult.AddTrait(traitName);
					}
				}
			}
			if (traitName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(traitName);
				if (num <= 2291693891U)
				{
					if (num <= 1152516010U)
					{
						if (num <= 589294115U)
						{
							if (num <= 274317332U)
							{
								if (num <= 148365502U)
								{
									if (num <= 59952277U)
									{
										if (num == 326459U)
										{
											traitName == "Revenue";
											return;
										}
										if (num != 31161807U)
										{
											if (num != 59952277U)
											{
												return;
											}
											traitName == "StrongLunge";
											return;
										}
										else
										{
											if (!(traitName == "Diminutive"))
											{
												return;
											}
											if (!this.hasStatusEffect("Giant") && !this.hasStatusEffect("Shrunk"))
											{
												this.agent.agentSpriteTransform.localScale = new Vector3(0.666666f, 0.666666f, this.agent.agentSpriteTransform.localScale.z);
											}
											this.agent.diminutive = true;
											this.agent.oma.diminutive = true;
											return;
										}
									}
									else if (num <= 141788183U)
									{
										if (num == 131215655U)
										{
											traitName == "BulletsDestroyOtherBullets";
											return;
										}
										if (num != 141788183U)
										{
											return;
										}
										traitName == "GoodThrower";
										return;
									}
									else
									{
										if (num == 142289359U)
										{
											traitName == "ServeDrinks";
											return;
										}
										if (num != 148365502U)
										{
											return;
										}
										traitName == "CannibalizeRestoresHealth";
										return;
									}
								}
								else if (num <= 196877271U)
								{
									if (num == 164786905U)
									{
										traitName == "ScienceExpert";
										return;
									}
									if (num == 191997054U)
									{
										traitName == "NoOwnCheckOnBreak";
										return;
									}
									if (num != 196877271U)
									{
										return;
									}
									if (!(traitName == "Electronic"))
									{
										return;
									}
									this.agent.preventsMindControl = true;
									this.agent.preventStatusEffects = true;
									this.agent.electronic = true;
									this.agent.inhuman = true;
									return;
								}
								else if (num <= 240024604U)
								{
									if (num == 217167222U)
									{
										traitName == "StatusEffectsLonger";
										return;
									}
									if (num != 240024604U)
									{
										return;
									}
									if (!(traitName == "Electrocuted"))
									{
										return;
									}
									this.agent.electrocuted = true;
									this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Electrocuted");
									this.CantDoAnything("Electrocuted");
									this.agent.Say("", true);
									this.agent.agentHitboxScript.MustRefresh();
									this.agent.agentHitboxScript.UpdateAnim();
									return;
								}
								else
								{
									if (num == 256486528U)
									{
										traitName == "BulletsPassThroughObjects";
										return;
									}
									if (num != 274317332U)
									{
										return;
									}
									traitName == "AgentsFollowToNextLevel";
									return;
								}
							}
							else if (num <= 405333482U)
							{
								if (num <= 341328153U)
								{
									if (num == 295540731U)
									{
										traitName == "ResistBulletsSmall";
										return;
									}
									if (num != 313003242U)
									{
										if (num != 341328153U)
										{
											return;
										}
										traitName == "CantInteract";
										return;
									}
									else
									{
										if (!(traitName == "DecreaseEndurance"))
										{
											return;
										}
										this.agent.SetEndurance(this.agent.enduranceStatMod - 1);
										return;
									}
								}
								else if (num <= 384203614U)
								{
									if (num != 343390170U)
									{
										if (num != 384203614U)
										{
											return;
										}
										if (!(traitName == "Bodyguard"))
										{
											return;
										}
										if (this.agent.name != "DummyAgent" && !this.agent.name.Contains("Backup"))
										{
											base.StartCoroutine(this.UpdateTrait(trait2));
										}
										trait2.requiresUpdates = true;
										return;
									}
									else
									{
										if (!(traitName == "Euphoric"))
										{
											return;
										}
										this.AddStatusEffect("Fast", false);
										this.AddStatusEffect("KillerThrower", false);
										this.AddStatusEffect("ResistDamageMed", false);
										this.AddStatusEffect("Accurate", false);
										return;
									}
								}
								else
								{
									if (num == 396980566U)
									{
										traitName == "Resurrection";
										return;
									}
									if (num != 405333482U)
									{
										return;
									}
									traitName == "VendorsDropShopItem";
									return;
								}
							}
							else if (num <= 503018864U)
							{
								if (num != 456517129U)
								{
									if (num == 459380568U)
									{
										traitName == "GunKnockback";
										return;
									}
									if (num != 503018864U)
									{
										return;
									}
									traitName == "Ghost";
									return;
								}
								else
								{
									if (!(traitName == "KnockbackMore"))
									{
										return;
									}
									this.RemoveTrait("KnockbackLess");
									this.RemoveTrait("KnockbackLess2");
									return;
								}
							}
							else if (num <= 529769609U)
							{
								if (num == 529302965U)
								{
									traitName == "TechExpert";
									return;
								}
								if (num != 529769609U)
								{
									return;
								}
								traitName == "DontTriggerFloorHazards";
								return;
							}
							else if (num != 582491671U)
							{
								if (num != 589294115U)
								{
									return;
								}
								if (!(traitName == "IncreasedCritChance2"))
								{
									return;
								}
								this.agent.critChance += 10;
								return;
							}
							else
							{
								if (!(traitName == "IncreaseAllStats"))
								{
									return;
								}
								this.agent.SetStrength(this.agent.strengthStatMod + 1);
								this.agent.SetEndurance(this.agent.enduranceStatMod + 1);
								this.agent.SetAccuracy(this.agent.accuracyStatMod + 1);
								this.agent.SetSpeed(this.agent.speedStatMod + 1);
								return;
							}
						}
						else if (num <= 868826351U)
						{
							if (num <= 723247211U)
							{
								if (num <= 616893583U)
								{
									if (num == 600115964U)
									{
										traitName == "InDebt3";
										return;
									}
									if (num != 611416086U)
									{
										if (num != 616893583U)
										{
											return;
										}
										traitName == "InDebt2";
										return;
									}
									else
									{
										if (!(traitName == "MindControlling"))
										{
											return;
										}
										this.agent.mindControlling = true;
									}
								}
								else if (num <= 684109297U)
								{
									if (num == 657798949U)
									{
										traitName == "HearingBlocked";
										return;
									}
									if (num != 684109297U)
									{
										return;
									}
									if (!(traitName == "Unlikeable"))
									{
										return;
									}
									for (int k = 0; k < this.gc.agentList.Count; k++)
									{
										Agent agent = this.gc.agentList[k];
										if ((agent.agentName == "Shopkeeper" || agent.agentName == "Bartender" || agent.agentName == "OfficeDrone" || agent.agentName == "Clerk" || (agent.startingChunkRealDescription == "Mall" && agent.ownerID != 0)) && agent != this.agent && agent.relationships.GetRel(this.agent) == "Neutral" && agent.ownerID > 0 && !agent.relationships.QuestInvolvement(agent) && !agent.transforming)
										{
											agent.relationships.SetStrikes(this.agent, 2);
										}
										else if (agent != this.agent && agent.relationships.GetRel(this.agent) == "Neutral" && !agent.inhuman && !agent.mechEmpty && !agent.zombified && !agent.relationships.QuestInvolvement(agent) && !agent.transforming && agent.isPlayer == 0)
										{
											agent.relationships.SetStrikes(this.agent, 1);
										}
									}
									return;
								}
								else if (num != 696556238U)
								{
									if (num != 723247211U)
									{
										return;
									}
									traitName == "MedicalProfessional";
									return;
								}
								else
								{
									if (!(traitName == "DeliverPackage"))
									{
										return;
									}
									this.agent.startedDeliveries = true;
									return;
								}
							}
							else if (num <= 810537786U)
							{
								if (num != 747097594U)
								{
									if (num == 802753129U)
									{
										traitName == "OperateQuickly";
										return;
									}
									if (num != 810537786U)
									{
										return;
									}
									traitName == "MoreKnockingThroughWalls";
									return;
								}
								else
								{
									if (!(traitName == "Likeable"))
									{
										return;
									}
									for (int l = 0; l < this.gc.agentList.Count; l++)
									{
										Agent agent2 = this.gc.agentList[l];
										if (!agent2.inhuman && !agent2.mechEmpty)
										{
											if (this.agent.agentName == "Bartender" && this.agent.oma.superSpecialAbility)
											{
												if (agent2 != this.agent && (agent2.relationships.GetRel(this.agent) == "Neutral" || agent2.relationships.GetRel(this.agent) == "Friendly") && (agent2.oma.modProtectsProperty != 1 || agent2.dontLeavePost) && !agent2.beingPossessed)
												{
													agent2.relationships.SetRel(this.agent, "Loyal");
												}
											}
											else if (agent2 != this.agent && agent2.relationships.GetRel(this.agent) == "Neutral" && (agent2.oma.modProtectsProperty != 1 || agent2.dontLeavePost))
											{
												agent2.relationships.SetRel(this.agent, "Friendly");
											}
										}
									}
									return;
								}
							}
							else if (num <= 828016874U)
							{
								if (num == 814384921U)
								{
									traitName == "BulletsCauseFire";
									return;
								}
								if (num != 828016874U)
								{
									return;
								}
								if (!(traitName == "RollerSkates"))
								{
									return;
								}
								this.agent.SetSpeed(0);
								this.agent.movement.SetPhysics("Normal");
								this.agent.GetComponent<CircleCollider2D>().sharedMaterial = this.agent.movement.bouncyLightPhysics;
								this.agent.agentHitboxScript.footwear1.gameObject.SetActive(true);
								this.agent.agentHitboxScript.footwear2.gameObject.SetActive(true);
								this.agent.agentHitboxScript.footwear1WB.gameObject.SetActive(true);
								this.agent.agentHitboxScript.footwear2WB.gameObject.SetActive(true);
								this.agent.agentHitboxScript.gotRollerSkating = false;
								return;
							}
							else if (num != 856836408U)
							{
								if (num != 868826351U)
								{
									return;
								}
								traitName == "BigMelee";
								return;
							}
							else
							{
								if (!(traitName == "ChargeLevel1"))
								{
									return;
								}
								this.RemoveStatusEffect("ChargeLevel2", false, false);
								this.RemoveStatusEffect("ChargeLevel3", false, false);
								this.RemoveStatusEffect("ChargeLevel4", false, false);
								this.agent.SetStrength(0);
								this.agent.SetAccuracy(0);
								this.agent.SetSpeed(0);
								return;
							}
						}
						else if (num <= 1026728191U)
						{
							if (num <= 913496523U)
							{
								if (num != 890391646U)
								{
									if (num != 907169265U)
									{
										if (num != 913496523U)
										{
											return;
										}
										if (!(traitName == "EveryoneHatesZombie"))
										{
											return;
										}
										this.agent.hasDangerMajorMinor = true;
										return;
									}
									else
									{
										if (!(traitName == "ChargeLevel2"))
										{
											return;
										}
										this.RemoveStatusEffect("ChargeLevel1", false, false);
										this.RemoveStatusEffect("ChargeLevel3", false, false);
										this.RemoveStatusEffect("ChargeLevel4", false, false);
										this.agent.SetStrength(1);
										this.agent.SetAccuracy(1);
										this.agent.SetSpeed(1);
										return;
									}
								}
								else
								{
									if (!(traitName == "ChargeLevel3"))
									{
										return;
									}
									this.RemoveStatusEffect("ChargeLevel1", false, false);
									this.RemoveStatusEffect("ChargeLevel2", false, false);
									this.RemoveStatusEffect("ChargeLevel4", false, false);
									this.agent.SetStrength(2);
									this.agent.SetAccuracy(2);
									this.agent.SetSpeed(2);
									return;
								}
							}
							else if (num <= 985289598U)
							{
								if (num != 940724503U)
								{
									if (num != 985289598U)
									{
										return;
									}
									traitName == "LongLunge";
									return;
								}
								else
								{
									if (!(traitName == "ChargeLevel4"))
									{
										return;
									}
									this.RemoveStatusEffect("ChargeLevel1", false, false);
									this.RemoveStatusEffect("ChargeLevel2", false, false);
									this.RemoveStatusEffect("ChargeLevel3", false, false);
									this.agent.SetStrength(3);
									this.agent.SetAccuracy(3);
									this.agent.SetSpeed(3);
									return;
								}
							}
							else if (num != 1007114116U)
							{
								if (num != 1026728191U)
								{
									return;
								}
								traitName == "Backstabber";
								return;
							}
							else
							{
								if (!(traitName == "DecreaseStrength"))
								{
									return;
								}
								this.agent.SetStrength(this.agent.strengthStatMod - 1);
								return;
							}
						}
						else if (num <= 1076623345U)
						{
							if (num <= 1050134921U)
							{
								if (num == 1036325024U)
								{
									traitName == "ChanceAttacksDoZeroDamage";
									return;
								}
								if (num != 1050134921U)
								{
									return;
								}
								traitName == "MeleeDestroysBullets";
								return;
							}
							else if (num != 1051963710U)
							{
								if (num != 1076623345U)
								{
									return;
								}
								if (!(traitName == "Zombify"))
								{
									return;
								}
								this.agent.zombified = true;
								if (this.agent.agentName == "Custom")
								{
									this.agent.customZombified = true;
									return;
								}
							}
							else
							{
								if (!(traitName == "InvisiblePermanent"))
								{
									return;
								}
								if (this.gc.loadComplete)
								{
									this.gc.audioHandler.Play(this.agent, "GoInvisible");
									this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
								}
								this.RemoveStatusEffect("Invisible", false);
								this.agent.objectSprite.SetRenderer("Off");
								this.agent.SetInvisible(true);
								this.SetInvisibleGraphics();
								return;
							}
						}
						else if (num <= 1120064699U)
						{
							if (num == 1091648541U)
							{
								traitName == "ExplosionsBreakEverything";
								return;
							}
							if (num != 1120064699U)
							{
								return;
							}
							if (!(traitName == "CantAttack"))
							{
								return;
							}
							if (this.agent.inventory.equippedWeapon != null && !this.agent.inventory.DetermineIfCanUseWeapon(this.agent.inventory.equippedWeapon))
							{
								this.agent.inventory.UnequipWeapon();
								return;
							}
						}
						else
						{
							if (num == 1144975676U)
							{
								traitName == "BadTrader";
								return;
							}
							if (num != 1152516010U)
							{
								return;
							}
							traitName == "GoodTrader2";
							return;
						}
					}
					else if (num <= 1930451627U)
					{
						if (num <= 1420389374U)
						{
							if (num <= 1336515956U)
							{
								if (num <= 1228637903U)
								{
									if (num == 1158887720U)
									{
										traitName == "Poisoned";
										return;
									}
									if (num == 1183218158U)
									{
										traitName == "MoreSkillPoints";
										return;
									}
									if (num != 1228637903U)
									{
										return;
									}
									traitName == "IncreaseStatEvery2Levels";
									return;
								}
								else if (num <= 1253248699U)
								{
									if (num == 1245877263U)
									{
										traitName == "CannibalsNeutral";
										return;
									}
									if (num != 1253248699U)
									{
										return;
									}
									if (!(traitName == "DecreaseAllStats"))
									{
										return;
									}
									this.agent.SetStrength(this.agent.strengthStatMod - 1);
									this.agent.SetEndurance(this.agent.enduranceStatMod - 1);
									this.agent.SetAccuracy(this.agent.accuracyStatMod - 1);
									this.agent.SetSpeed(this.agent.speedStatMod - 1);
									return;
								}
								else if (num != 1316559947U)
								{
									if (num != 1336515956U)
									{
										return;
									}
									if (!(traitName == "Attractive"))
									{
										return;
									}
									for (int m = 0; m < this.gc.agentList.Count; m++)
									{
										Agent agent3 = this.gc.agentList[m];
										if (agent3 != this.agent && agent3.relationships.GetRel(this.agent) == "Neutral")
										{
											if (agent3.gender == this.agent.gender)
											{
												agent3.relationships.SetRel(this.agent, "Annoyed");
												agent3.relationships.SetStrikes(this.agent, 2);
											}
											else
											{
												agent3.relationships.SetRel(this.agent, "Friendly");
											}
										}
									}
									return;
								}
								else
								{
									if (!(traitName == "HardToSeeFromDistance2"))
									{
										return;
									}
									if (this.agent.hardToSeeFromDistance < 2.5f)
									{
										this.agent.hardToSeeFromDistance = 2.5f;
										return;
									}
								}
							}
							else if (num <= 1353575455U)
							{
								if (num != 1344223252U)
								{
									if (num == 1349679834U)
									{
										traitName == "MeleeMobility";
										return;
									}
									if (num != 1353575455U)
									{
										return;
									}
									traitName == "Accurate";
									return;
								}
								else
								{
									if (!(traitName == "HatesGorilla"))
									{
										return;
									}
									if (this.gc.loadCompleteReally || justRefresh)
									{
										for (int n = 0; n < this.gc.agentList.Count; n++)
										{
											Agent agent4 = this.gc.agentList[n];
											if (agent4.agentName == "Gorilla" && agent4 != this.agent && agent4.relationships.GetRelCode(this.agent) != relStatus.Hostile)
											{
												agent4.relationships.SetRelHate(this.agent, 5);
												agent4.relationships.SetRel(this.agent, "Hateful");
											}
										}
										return;
									}
								}
							}
							else if (num <= 1392515978U)
							{
								if (num == 1383627680U)
								{
									traitName == "ResistBulletsTrait";
									return;
								}
								if (num != 1392515978U)
								{
									return;
								}
								if (!(traitName == "Withdrawal"))
								{
									return;
								}
								this.agent.FindSpeed();
								return;
							}
							else
							{
								if (num == 1415636522U)
								{
									traitName == "StartWithFollowers";
									return;
								}
								if (num != 1420389374U)
								{
									return;
								}
								if (!(traitName == "IncreaseEndurance"))
								{
									return;
								}
								this.agent.SetEndurance(this.agent.enduranceStatMod + 1);
								return;
							}
						}
						else if (num <= 1563784531U)
						{
							if (num <= 1478055135U)
							{
								if (num != 1431423612U)
								{
									if (num != 1471059593U)
									{
										if (num != 1478055135U)
										{
											return;
										}
										traitName == "MoreDamageWhenHealthLow2";
										return;
									}
									else
									{
										if (!(traitName == "CantUseGuns"))
										{
											return;
										}
										if (this.agent.inventory.equippedWeapon != null && !this.agent.inventory.DetermineIfCanUseWeapon(this.agent.inventory.equippedWeapon))
										{
											this.agent.inventory.UnequipWeapon();
											return;
										}
									}
								}
								else
								{
									if (!(traitName == "OwnersNotHostile"))
									{
										return;
									}
									this.agent.ownersNotHostile = true;
									return;
								}
							}
							else if (num <= 1520214483U)
							{
								if (num != 1492472785U)
								{
									if (num != 1520214483U)
									{
										return;
									}
									if (!(traitName == "FightsFires"))
									{
										return;
									}
									this.agent.fightsFires = true;
									return;
								}
								else
								{
									if (!(traitName == "FastWhenHealthLow"))
									{
										return;
									}
									this.agent.FindSpeed();
									return;
								}
							}
							else if (num != 1530526007U)
							{
								if (num != 1563784531U)
								{
									return;
								}
								traitName == "ResistFire";
								return;
							}
							else
							{
								if (!(traitName == "AboveTheLaw"))
								{
									return;
								}
								this.agent.aboveTheLaw = true;
								return;
							}
						}
						else if (num <= 1670243246U)
						{
							if (num <= 1612093737U)
							{
								if (num != 1576624146U)
								{
									if (num != 1612093737U)
									{
										return;
									}
									traitName == "ChanceToKnockWeapons";
									return;
								}
								else
								{
									if (!(traitName == "FeelingGood"))
									{
										return;
									}
									if (this.agent.oma.superSpecialAbility && this.agent.agentName == "Businessman")
									{
										this.AddStatusEffect("Fast", false);
										this.AddStatusEffect("KillerThrower", false);
										this.AddStatusEffect("ResistDamageMed", false);
										this.AddStatusEffect("Accurate", false);
										return;
									}
								}
							}
							else
							{
								if (num == 1630177826U)
								{
									traitName == "NumbToPain";
									return;
								}
								if (num != 1670243246U)
								{
									return;
								}
								traitName == "MoreFollowersCauseMoreDamage";
								return;
							}
						}
						else if (num <= 1843952361U)
						{
							if (num != 1699695570U)
							{
								if (num != 1843952361U)
								{
									return;
								}
								traitName == "Weak";
								return;
							}
							else
							{
								if (!(traitName == "InvisibleLimited"))
								{
									return;
								}
								this.gc.audioHandler.Play(this.agent, "GoInvisible");
								this.RemoveStatusEffect("Invisible");
								this.agent.objectSprite.SetRenderer("Off");
								this.ExitBox(false);
								this.RemoveInvisibleLimited();
								this.agent.SetInvisible(true);
								this.SetInvisibleGraphics();
								if (this.gc.serverPlayer && this.agent.isPlayer != 0)
								{
									for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
									{
										Agent agent5 = this.gc.agentList[num2];
										if (agent5.hasEmployer && agent5.employer == this.agent && agent5.specialAbility == "InvisibleLimitedItem" && agent5.jobCode != jobType.GoHere && agent5.inventory.equippedSpecialAbility.invItemCount <= 0)
										{
											agent5.statusEffects.StartInvisibleLimited();
										}
									}
									return;
								}
							}
						}
						else if (num != 1908926131U)
						{
							if (num != 1930451627U)
							{
								return;
							}
							traitName == "Bloodlust2";
							return;
						}
						else
						{
							if (!(traitName == "CantUseWeapons2"))
							{
								return;
							}
							if (this.agent.inventory.equippedWeapon != null && !this.agent.inventory.DetermineIfCanUseWeapon(this.agent.inventory.equippedWeapon))
							{
								this.agent.inventory.UnequipWeapon();
								return;
							}
						}
					}
					else if (num <= 2090369513U)
					{
						if (num <= 2022881855U)
						{
							if (num <= 1954538120U)
							{
								if (num != 1938558299U)
								{
									if (num != 1947072192U)
									{
										if (num != 1954538120U)
										{
											return;
										}
										if (!(traitName == "Addict"))
										{
											return;
										}
										if (this.agent.isPlayer != 0)
										{
											if (this.agent.name != "DummyAgent" && !this.agent.name.Contains("Backup"))
											{
												base.StartCoroutine(this.UpdateTrait(trait2));
											}
											trait2.requiresUpdates = true;
											return;
										}
									}
									else
									{
										if (!(traitName == "ScareEnemiesEasier"))
										{
											return;
										}
										this.agent.scary = true;
										return;
									}
								}
								else
								{
									if (!(traitName == "HardToSeeFromDistance"))
									{
										return;
									}
									if (this.agent.hardToSeeFromDistance < 1.7f)
									{
										this.agent.hardToSeeFromDistance = 1.7f;
										return;
									}
								}
							}
							else if (num <= 1971431888U)
							{
								if (num != 1956743933U)
								{
									if (num != 1971431888U)
									{
										return;
									}
									if (!(traitName == "HatesBlahds"))
									{
										return;
									}
									if (this.gc.loadCompleteReally || justRefresh)
									{
										for (int num3 = 0; num3 < this.gc.agentList.Count; num3++)
										{
											Agent agent6 = this.gc.agentList[num3];
											if (agent6.agentName == "GangbangerB" && agent6 != this.agent && agent6.relationships.GetRelCode(this.agent) != relStatus.Hostile)
											{
												agent6.relationships.SetRelHate(this.agent, 5);
												agent6.relationships.SetRel(this.agent, "Hateful");
											}
										}
										return;
									}
								}
								else
								{
									if (!(traitName == "BlockDebuffs"))
									{
										return;
									}
									List<string> list = new List<string>();
									for (int num4 = 0; num4 < this.StatusEffectList.Count; num4++)
									{
										string statusEffectName = this.StatusEffectList[num4].statusEffectName;
										if (this.IsAntidoteEffect(statusEffectName))
										{
											list.Add(statusEffectName);
										}
									}
									for (int num5 = 0; num5 < list.Count; num5++)
									{
										this.RemoveStatusEffect(list[num5]);
									}
									return;
								}
							}
							else
							{
								if (num == 1976251257U)
								{
									traitName == "TouchDamage";
									return;
								}
								if (num != 2022881855U)
								{
									return;
								}
								if (!(traitName == "AttacksOneDamage"))
								{
									return;
								}
								if (this.agent.inventory.equippedWeapon != null && !this.agent.inventory.DetermineIfCanUseWeapon(this.agent.inventory.equippedWeapon))
								{
									this.agent.inventory.UnequipWeapon();
									return;
								}
							}
						}
						else if (num <= 2035761893U)
						{
							if (num != 2026650957U)
							{
								if (num == 2029889515U)
								{
									traitName == "ExtraLife";
									return;
								}
								if (num != 2035761893U)
								{
									return;
								}
								if (!(traitName == "FeelingLucky"))
								{
									return;
								}
								this.RemoveStatusEffect("FeelingUnlucky");
								this.agent.feelingLucky = true;
								return;
							}
							else
							{
								if (!(traitName == "Loud"))
								{
									return;
								}
								if (this.gc.levelType != "HomeBase")
								{
									this.agent.loud = true;
									return;
								}
							}
						}
						else if (num <= 2057367578U)
						{
							if (num == 2046457237U)
							{
								traitName == "ResistDamageSmall";
								return;
							}
							if (num != 2057367578U)
							{
								return;
							}
							traitName == "FastLunge";
							return;
						}
						else if (num != 2082228569U)
						{
							if (num != 2090369513U)
							{
								return;
							}
							if (!(traitName == "BigCollider"))
							{
								return;
							}
							this.agent.bigCollider = true;
							if (this.agent.interactionHelper != null)
							{
								for (int num6 = 0; num6 < this.agent.interactionHelper.TriggerList.Count; num6++)
								{
									GameObject gameObject = this.agent.interactionHelper.TriggerList[num6];
									if (gameObject.CompareTag("ObjectRealSprite"))
									{
										try
										{
											ObjectReal objectReal = gameObject.GetComponent<ObjectSprite>().objectReal;
											if (objectReal.isDoor || objectReal.isWindow)
											{
												float num7 = Vector2.Distance(this.agent.tr.position, objectReal.tr.position);
												this.agent.interactionHelper.doorStuckList.Add(objectReal);
												if (num7 < this.agent.interactionHelper.doorStuckDist)
												{
													this.agent.interactionHelper.doorStuck = objectReal;
													this.agent.interactionHelper.doorStuckDist = num7;
												}
											}
										}
										catch
										{
										}
									}
								}
								return;
							}
						}
						else
						{
							if (!(traitName == "KnockbackLess2"))
							{
								return;
							}
							this.RemoveTrait("KnockbackMore");
							return;
						}
					}
					else if (num <= 2167293701U)
					{
						if (num <= 2139919008U)
						{
							if (num == 2123366731U)
							{
								traitName == "RandomPeopleAligned";
								return;
							}
							if (num != 2124726453U)
							{
								if (num != 2139919008U)
								{
									return;
								}
								if (!(traitName == "BadVision"))
								{
									return;
								}
								this.agent.LOSRange = 1.68f;
								return;
							}
							else
							{
								if (!(traitName == "Enraged"))
								{
									return;
								}
								this.agent.enraged = true;
								if (this.agent.isPlayer > 0)
								{
									this.agent.outOfControl = true;
									if (!this.gc.serverPlayer && this.agent.localPlayer)
									{
										this.agent.clientOutOfControl = true;
									}
									if (this.agent.localPlayer)
									{
										bool flag4 = false;
										if (this.agent.mainGUI.openedQuestSheet)
										{
											flag4 = true;
											this.agent.mainGUI.openedQuestSheet = false;
										}
										this.agent.mainGUI.HideEverything();
										if (flag4)
										{
											this.agent.mainGUI.openedQuestSheet = true;
										}
										this.agent.worldSpaceGUI.HideEverything();
										this.agent.mainGUI.invInterface.HideTarget();
										this.gc.playerControl.SetCantPressGameplayButtons("Enraged", 1, this.agent.isPlayer - 1);
										if (this.agent.inventory.equippedWeapon != null && this.agent.inventory.equippedWeapon.Categories.Contains("NotRealWeapons"))
										{
											this.agent.inventory.UnequipWeapon();
										}
									}
								}
								for (int num8 = 0; num8 < this.gc.agentList.Count; num8++)
								{
									Agent agent7 = this.gc.agentList[num8];
									if (agent7 != this.agent)
									{
										Relationship relationship = this.agent.relationships.GetRelationship(agent7);
										relationship.relBeforeRage = relationship.relType;
										relationship.relBeforeRageCode = relationship.relTypeCode;
										relationship.relHateBeforeRage = relationship.relHate;
										this.agent.relationships.SetRel(agent7, "Hateful");
										this.agent.relationships.SetRelHate(agent7, 5);
										string rel = agent7.relationships.GetRel(this.agent);
										relStatus relCode = agent7.relationships.GetRelCode(this.agent);
										agent7.relationships.GetRelationship(this.agent).relBeforeRageOtherAgent = rel;
										agent7.relationships.GetRelationship(this.agent).relBeforeRageOtherAgentCode = relCode;
										if ((rel == "Aligned" || rel == "Submissive") && agent7.isPlayer == 0)
										{
											agent7.relationships.SetRel(this.agent, "Friendly");
										}
									}
								}
								return;
							}
						}
						else if (num <= 2150197828U)
						{
							if (num != 2143382148U)
							{
								if (num != 2150197828U)
								{
									return;
								}
								if (!(traitName == "FeelingUnlucky"))
								{
									return;
								}
								this.RemoveStatusEffect("FeelingLucky");
								this.agent.feelingUnlucky = true;
								return;
							}
							else
							{
								if (!(traitName == "CopsDontCare"))
								{
									return;
								}
								this.agent.aboveTheLaw = true;
								this.agent.copsDontCare = true;
								return;
							}
						}
						else
						{
							if (num == 2161206428U)
							{
								traitName == "ExplosionsDontDamageCauser";
								return;
							}
							if (num != 2167293701U)
							{
								return;
							}
							traitName == "OperateSlowly";
							return;
						}
					}
					else if (num <= 2221174919U)
					{
						if (num <= 2194844866U)
						{
							if (num != 2191607809U)
							{
								if (num != 2194844866U)
								{
									return;
								}
								if (!(traitName == "Rechargeable2"))
								{
									return;
								}
								if (this.agent.isPlayer != 0)
								{
									if (this.agent.name != "DummyAgent" && !this.agent.name.Contains("Backup"))
									{
										base.StartCoroutine(this.UpdateTrait(trait2));
									}
									trait2.requiresUpdates = true;
									return;
								}
							}
							else
							{
								if (!(traitName == "RegenerateHealthWhenLow"))
								{
									return;
								}
								if (this.agent.name != "DummyAgent" && !this.agent.name.Contains("Backup"))
								{
									base.StartCoroutine(this.UpdateTrait(trait2));
								}
								trait2.requiresUpdates = true;
								return;
							}
						}
						else
						{
							if (num == 2199275628U)
							{
								traitName == "LowCostJobs";
								return;
							}
							if (num != 2221174919U)
							{
								return;
							}
							traitName == "Wet";
							return;
						}
					}
					else if (num <= 2235217871U)
					{
						if (num != 2222754524U)
						{
							if (num != 2235217871U)
							{
								return;
							}
							if (!(traitName == "Fast"))
							{
								return;
							}
							this.agent.FindSpeed();
							this.agent.movement.SetPhysics(this.agent.movement.curPhysicsType);
							return;
						}
						else
						{
							if (!(traitName == "IncreaseAccuracy"))
							{
								return;
							}
							this.agent.SetAccuracy(this.agent.accuracyStatMod + 1);
							return;
						}
					}
					else
					{
						if (num == 2260746950U)
						{
							traitName == "NoStealPenalty";
							return;
						}
						if (num != 2291693891U)
						{
							return;
						}
						traitName == "LessDamageAligned";
						return;
					}
				}
				else if (num <= 3299361084U)
				{
					if (num <= 2700158824U)
					{
						if (num <= 2453246323U)
						{
							if (num <= 2368097660U)
							{
								if (num <= 2316453378U)
								{
									if (num == 2306834692U)
									{
										traitName == "MoreTraitChoices";
										return;
									}
									if (num != 2307222536U)
									{
										if (num != 2316453378U)
										{
											return;
										}
										if (!(traitName == "ZombieArmy"))
										{
											return;
										}
										this.RemoveTrait("NoFollowers");
										return;
									}
									else
									{
										if (!(traitName == "RollerSkates2"))
										{
											return;
										}
										this.agent.SetSpeed(0);
										this.agent.movement.SetPhysics("Normal");
										this.agent.GetComponent<CircleCollider2D>().sharedMaterial = this.agent.movement.bouncyLightPhysics;
										this.agent.agentHitboxScript.footwear1.gameObject.SetActive(true);
										this.agent.agentHitboxScript.footwear2.gameObject.SetActive(true);
										this.agent.agentHitboxScript.footwear1WB.gameObject.SetActive(true);
										this.agent.agentHitboxScript.footwear2WB.gameObject.SetActive(true);
										this.agent.agentHitboxScript.gotRollerSkating = false;
										return;
									}
								}
								else if (num <= 2340153444U)
								{
									if (num == 2333065816U)
									{
										traitName == "StatusEffectsShorter";
										return;
									}
									if (num != 2340153444U)
									{
										return;
									}
									traitName == "CanBorrowMoney";
									return;
								}
								else if (num != 2364398715U)
								{
									if (num != 2368097660U)
									{
										return;
									}
									traitName == "CantTeleport";
									return;
								}
								else
								{
									if (!(traitName == "MafiaAligned"))
									{
										return;
									}
									for (int num9 = 0; num9 < this.gc.agentList.Count; num9++)
									{
										Agent agent8 = this.gc.agentList[num9];
										if (agent8 != this.agent && agent8.agentName == "Mafia" && agent8.isPlayer == 0)
										{
											agent8.relationships.SetRel(this.agent, "Aligned");
										}
									}
									return;
								}
							}
							else if (num <= 2391431641U)
							{
								if (num == 2376350253U)
								{
									traitName == "Drunk";
									return;
								}
								if (num != 2377729501U)
								{
									if (num != 2391431641U)
									{
										return;
									}
									traitName == "TeleportAnytime";
									return;
								}
								else
								{
									if (!(traitName == "NoFollowers"))
									{
										return;
									}
									this.RemoveTrait("MoreFollowers");
									this.RemoveTrait("ZombieArmy");
									return;
								}
							}
							else if (num <= 2438429893U)
							{
								if (num == 2432911238U)
								{
									traitName == "FollowersExtraHealth2";
									return;
								}
								if (num != 2438429893U)
								{
									return;
								}
								traitName == "DontHitAligned";
								return;
							}
							else
							{
								if (num == 2448353955U)
								{
									traitName == "DestructionXP";
									return;
								}
								if (num != 2453246323U)
								{
									return;
								}
								traitName == "InvisibleToCameras";
								return;
							}
						}
						else if (num <= 2548190452U)
						{
							if (num <= 2499710013U)
							{
								if (num != 2470095416U)
								{
									if (num == 2493229063U)
									{
										traitName == "StrengthSmall";
										return;
									}
									if (num != 2499710013U)
									{
										return;
									}
									traitName == "HealthItemsGiveFollowersExtraHealth";
									return;
								}
								else
								{
									if (!(traitName == "Naked"))
									{
										return;
									}
									for (int num10 = 0; num10 < this.gc.agentList.Count; num10++)
									{
										Agent agent9 = this.gc.agentList[num10];
										if ((agent9.agentName == "Shopkeeper" || agent9.agentName == "Bartender" || agent9.agentName == "OfficeDrone" || agent9.agentName == "Clerk" || (agent9.startingChunkRealDescription == "Mall" && agent9.ownerID != 0)) && agent9 != this.agent && agent9.relationships.GetRel(this.agent) == "Neutral" && agent9.ownerID > 0 && !agent9.relationships.QuestInvolvement(agent9) && !agent9.transforming)
										{
											agent9.relationships.SetStrikes(this.agent, 2);
										}
										if (agent9.enforcer && agent9 != this.agent && agent9.relationships.GetRelCode(this.agent) != relStatus.Hostile)
										{
											agent9.relationships.SetRelHate(this.agent, 5);
											agent9.relationships.SetRel(this.agent, "Hateful");
										}
									}
									return;
								}
							}
							else if (num <= 2518839909U)
							{
								if (num == 2513934195U)
								{
									traitName == "FailedAttacksDontEndCamouflage";
									return;
								}
								if (num != 2518839909U)
								{
									return;
								}
								traitName == "RandomPeopleSecretHate";
								return;
							}
							else
							{
								if (num == 2538907236U)
								{
									traitName == "ChanceFreeShopItem";
									return;
								}
								if (num != 2548190452U)
								{
									return;
								}
								traitName == "BulletForceField";
								return;
							}
						}
						else if (num <= 2596344995U)
						{
							if (num <= 2558268447U)
							{
								if (num != 2555950606U)
								{
									if (num != 2558268447U)
									{
										return;
									}
									traitName == "IgnoreLasers";
									return;
								}
								else
								{
									if (!(traitName == "Confused"))
									{
										return;
									}
									this.agent.confused = true;
									return;
								}
							}
							else
							{
								if (num == 2569451099U)
								{
									traitName == "MeleeHoldDeflectsBullets";
									return;
								}
								if (num != 2596344995U)
								{
									return;
								}
								if (!(traitName == "Frozen"))
								{
									return;
								}
								this.agent.frozen = true;
								this.agent.objectSprite.frozen = true;
								this.agent.objectSprite.agentColorDirty = true;
								this.CantDoAnything("Frozen");
								this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
								this.agent.Say("", true);
								return;
							}
						}
						else if (num <= 2611618116U)
						{
							if (num != 2604995175U)
							{
								if (num != 2611618116U)
								{
									return;
								}
								if (!(traitName == "Rechargeable"))
								{
									return;
								}
								if (this.agent.isPlayer != 0)
								{
									if (this.agent.name != "DummyAgent" && !this.agent.name.Contains("Backup"))
									{
										base.StartCoroutine(this.UpdateTrait(trait2));
									}
									trait2.requiresUpdates = true;
									return;
								}
							}
							else
							{
								if (!(traitName == "MoreFollowers"))
								{
									return;
								}
								this.RemoveTrait("NoFollowers");
								return;
							}
						}
						else if (num != 2663544814U)
						{
							if (num != 2700158824U)
							{
								return;
							}
							traitName == "OperateSecretly";
							return;
						}
						else
						{
							if (!(traitName == "Giant"))
							{
								return;
							}
							this.RemoveStatusEffect("Shrunk");
							base.StartCoroutine(this.BecomeGiant());
							return;
						}
					}
					else if (num <= 2905711936U)
					{
						if (num <= 2848082244U)
						{
							if (num <= 2761855456U)
							{
								if (num != 2707700307U)
								{
									if (num != 2751184630U)
									{
										if (num != 2761855456U)
										{
											return;
										}
										traitName == "HardToShoot";
										return;
									}
									else
									{
										if (!(traitName == "ScareEnemiesEasier2"))
										{
											return;
										}
										this.agent.scary2 = true;
										this.RemoveTrait("ScareEnemiesEasier");
										return;
									}
								}
								else
								{
									if (!(traitName == "CantUseWeapons"))
									{
										return;
									}
									if (this.agent.inventory.equippedWeapon != null && !this.agent.inventory.DetermineIfCanUseWeapon(this.agent.inventory.equippedWeapon))
									{
										this.agent.inventory.UnequipWeapon();
										return;
									}
								}
							}
							else if (num <= 2807341660U)
							{
								if (num == 2780626752U)
								{
									traitName == "HighCostJobs";
									return;
								}
								if (num != 2807341660U)
								{
									return;
								}
								if (!(traitName == "HatesScientist"))
								{
									return;
								}
								if (this.gc.loadCompleteReally || justRefresh)
								{
									for (int num11 = 0; num11 < this.gc.agentList.Count; num11++)
									{
										Agent agent10 = this.gc.agentList[num11];
										if (agent10.agentName == "Scientist" && agent10 != this.agent && agent10.relationships.GetRelCode(this.agent) != relStatus.Hostile)
										{
											agent10.relationships.SetRelHate(this.agent, 5);
											agent10.relationships.SetRel(this.agent, "Hateful");
										}
									}
									return;
								}
							}
							else if (num != 2830110744U)
							{
								if (num != 2848082244U)
								{
									return;
								}
								traitName == "MoneyAtLevelStart";
								return;
							}
							else
							{
								if (!(traitName == "IncreaseSpeed"))
								{
									return;
								}
								this.agent.SetSpeed(this.agent.speedStatMod + 1);
								return;
							}
						}
						else if (num <= 2855293371U)
						{
							if (num == 2849986962U)
							{
								traitName == "BigBullets";
								return;
							}
							if (num == 2853180945U)
							{
								traitName == "HitObjectsNoNoise";
								return;
							}
							if (num != 2855293371U)
							{
								return;
							}
							traitName == "Bloodlust";
							return;
						}
						else if (num <= 2872988422U)
						{
							if (num != 2866286339U)
							{
								if (num != 2872988422U)
								{
									return;
								}
								traitName == "ElectroTouch";
								return;
							}
							else
							{
								if (!(traitName == "IncreasedCritChance"))
								{
									return;
								}
								this.agent.critChance += 5;
								return;
							}
						}
						else
						{
							if (num == 2874565150U)
							{
								traitName == "OilRestoresHealth";
								return;
							}
							if (num != 2905711936U)
							{
								return;
							}
							if (!(traitName == "MechHateTrait"))
							{
								return;
							}
							if (this.gc.levelType == "Normal")
							{
								for (int num12 = 0; num12 < this.gc.agentList.Count; num12++)
								{
									Agent agent11 = this.gc.agentList[num12];
									if ((agent11.agentName == "Gangbanger" || agent11.agentName == "GangbangerB" || agent11.agentName == "Mafia" || agent11.agentName == "DrugDealer" || agent11.agentName == "Cannibal" || agent11.agentName == "Slavemaster" || agent11.agentName == "Thief" || agent11.agentName == "Vampire") && !agent11.cannotSecretHate && !agent11.warZoneAgent)
									{
										agent11.relationships.GetRelationship(this.agent).mechHate = true;
										agent11.oma.mustBeGuilty = true;
									}
								}
								return;
							}
						}
					}
					else if (num <= 3161667411U)
					{
						if (num <= 3076713798U)
						{
							if (num == 2949022015U)
							{
								traitName == "CauseBiggerKnockback";
								return;
							}
							if (num == 2962999167U)
							{
								traitName == "SleepKiller";
								return;
							}
							if (num != 3076713798U)
							{
								return;
							}
							traitName == "BananaLover";
							return;
						}
						else if (num <= 3132299312U)
						{
							if (num == 3121867770U)
							{
								traitName == "LowCostJobs2";
								return;
							}
							if (num != 3132299312U)
							{
								return;
							}
							if (!(traitName == "Invisible"))
							{
								return;
							}
							this.gc.audioHandler.Play(this.agent, "GoInvisible");
							this.RemoveStatusEffect("InvisibleLimited");
							this.agent.objectSprite.SetRenderer("Off");
							this.ExitBox(false);
							this.RemoveInvisibleLimited();
							this.agent.SetInvisible(true);
							this.SetInvisibleGraphics();
							return;
						}
						else
						{
							if (num == 3153501028U)
							{
								traitName == "KnockWeapons";
								return;
							}
							if (num != 3161667411U)
							{
								return;
							}
							traitName == "HonorAmongThieves";
							return;
						}
					}
					else if (num <= 3220392660U)
					{
						if (num <= 3189461236U)
						{
							if (num != 3165493855U)
							{
								if (num != 3189461236U)
								{
									return;
								}
								if (!(traitName == "Shrunk"))
								{
									return;
								}
								this.RemoveStatusEffect("Giant");
								base.StartCoroutine(this.BecomeShrunk());
								return;
							}
							else
							{
								if (!(traitName == "DontHitOwnKind"))
								{
									return;
								}
								for (int num13 = 0; num13 < this.gc.agentList.Count; num13++)
								{
									Agent agent12 = this.gc.agentList[num13];
									bool flag5 = true;
									if (this.agent.agentName == "Custom" && this.agent.agentRealName != agent12.agentRealName)
									{
										flag5 = false;
									}
									if (flag5 && agent12.agentName == this.agent.agentName && agent12 != this.agent && agent12.relationships.GetRel(this.agent) == "Neutral")
									{
										agent12.relationships.SetRel(this.agent, "Friendly");
									}
								}
								return;
							}
						}
						else if (num != 3194529917U)
						{
							if (num != 3220392660U)
							{
								return;
							}
							traitName == "OnFire";
							return;
						}
						else
						{
							if (!(traitName == "MapFilled"))
							{
								return;
							}
							for (int num14 = 0; num14 < this.gc.questMarkerList.Count; num14++)
							{
								try
								{
									this.gc.questMarkerList[num14].playerSeen = true;
								}
								catch
								{
								}
							}
							return;
						}
					}
					else if (num <= 3277497163U)
					{
						if (num != 3273777280U)
						{
							if (num != 3277497163U)
							{
								return;
							}
							traitName == "ChanceToSlowEnemies";
							return;
						}
						else
						{
							if (!(traitName == "BadHearing"))
							{
								return;
							}
							this.agent.hearingRange = 3f;
							return;
						}
					}
					else if (num != 3291582400U)
					{
						if (num != 3299361084U)
						{
							return;
						}
						if (!(traitName == "DecreaseSpeed"))
						{
							return;
						}
						this.agent.SetSpeed(this.agent.speedStatMod - 1);
						return;
					}
					else
					{
						if (!(traitName == "AlwaysCrit"))
						{
							return;
						}
						this.agent.critChance += 100;
						return;
					}
				}
				else if (num <= 3788042712U)
				{
					if (num <= 3618400194U)
					{
						if (num <= 3435482736U)
						{
							if (num <= 3412503528U)
							{
								if (num == 3342814393U)
								{
									traitName == "FireExtinguishXP";
									return;
								}
								if (num != 3352825041U)
								{
									if (num != 3412503528U)
									{
										return;
									}
									if (!(traitName == "DecreaseAccuracy"))
									{
										return;
									}
									this.agent.SetAccuracy(this.agent.accuracyStatMod - 1);
									return;
								}
								else
								{
									if (!(traitName == "KnockbackLess"))
									{
										return;
									}
									this.RemoveTrait("KnockbackMore");
									return;
								}
							}
							else if (num <= 3428532393U)
							{
								if (num == 3417718110U)
								{
									traitName == "BloodyMess";
									return;
								}
								if (num != 3428532393U)
								{
									return;
								}
								if (!(traitName == "NiceSmelling"))
								{
									return;
								}
								this.ApplyNiceSmelling();
								return;
							}
							else if (num != 3434863192U)
							{
								if (num != 3435482736U)
								{
									return;
								}
								traitName == "ResistGas";
								return;
							}
							else
							{
								if (!(traitName == "GenericAgentsAligned"))
								{
									return;
								}
								for (int num15 = 0; num15 < this.gc.agentList.Count; num15++)
								{
									Agent agent13 = this.gc.agentList[num15];
									if (agent13 != this.agent && agent13.agentName == "Hobo" && agent13.isPlayer == 0)
									{
										agent13.relationships.SetRel(this.agent, "Loyal");
									}
								}
								return;
							}
						}
						else if (num <= 3555342213U)
						{
							if (num == 3442664390U)
							{
								traitName == "MeleeLastLonger";
								return;
							}
							if (num != 3465141966U)
							{
								if (num != 3555342213U)
								{
									return;
								}
								traitName == "IdentifyScience";
								return;
							}
							else
							{
								if (!(traitName == "HatesCrepes"))
								{
									return;
								}
								if (this.gc.loadCompleteReally || justRefresh)
								{
									for (int num16 = 0; num16 < this.gc.agentList.Count; num16++)
									{
										Agent agent14 = this.gc.agentList[num16];
										if (agent14.agentName == "Gangbanger" && agent14 != this.agent && agent14.relationships.GetRelCode(this.agent) != relStatus.Hostile)
										{
											agent14.relationships.SetRelHate(this.agent, 5);
											agent14.relationships.SetRel(this.agent, "Hateful");
										}
									}
									return;
								}
							}
						}
						else if (num <= 3576877000U)
						{
							if (num != 3575353592U)
							{
								if (num != 3576877000U)
								{
									return;
								}
								traitName == "Acid";
								return;
							}
							else
							{
								if (!(traitName == "IncreaseStrength"))
								{
									return;
								}
								this.agent.SetStrength(this.agent.strengthStatMod + 1);
								return;
							}
						}
						else if (num != 3605309513U)
						{
							if (num != 3618400194U)
							{
								return;
							}
							traitName == "BloodRestoresHealth";
							return;
						}
						else
						{
							if (!(traitName == "RegenerateHealthWhenLow2"))
							{
								return;
							}
							if (this.agent.name != "DummyAgent" && !this.agent.name.Contains("Backup"))
							{
								base.StartCoroutine(this.UpdateTrait(trait2));
							}
							trait2.requiresUpdates = true;
							return;
						}
					}
					else if (num <= 3713460364U)
					{
						if (num <= 3662480336U)
						{
							if (num == 3650645504U)
							{
								traitName == "RegenerateHealthFaster";
								return;
							}
							if (num == 3656869589U)
							{
								traitName == "KillerThrower";
								return;
							}
							if (num != 3662480336U)
							{
								return;
							}
							traitName == "Strength";
							return;
						}
						else if (num <= 3704133287U)
						{
							if (num == 3662953451U)
							{
								traitName == "MoreFollowersLessDamageToPlayer";
								return;
							}
							if (num != 3704133287U)
							{
								return;
							}
							traitName == "InDebt";
							return;
						}
						else
						{
							if (num == 3712414684U)
							{
								traitName == "GoodTrader";
								return;
							}
							if (num != 3713460364U)
							{
								return;
							}
							traitName == "ThiefToolsMayNotSubtract";
							return;
						}
					}
					else if (num <= 3749088529U)
					{
						if (num <= 3737199180U)
						{
							if (num == 3720654300U)
							{
								traitName == "OweCops1";
								return;
							}
							if (num != 3737199180U)
							{
								return;
							}
							traitName == "Invincible";
							return;
						}
						else
						{
							if (num == 3747846801U)
							{
								traitName == "ResistDamageLarge";
								return;
							}
							if (num != 3749088529U)
							{
								return;
							}
							traitName == "StrongFists";
							return;
						}
					}
					else if (num <= 3785341371U)
					{
						if (num == 3770987157U)
						{
							traitName == "OweCops2";
							return;
						}
						if (num != 3785341371U)
						{
							return;
						}
						if (!(traitName == "Paralyzed"))
						{
							return;
						}
						this.agent.FindSpeed();
						return;
					}
					else
					{
						if (num == 3786528084U)
						{
							traitName == "MoreSkillPoints2";
							return;
						}
						if (num != 3788042712U)
						{
							return;
						}
						if (!(traitName == "Likeable2"))
						{
							return;
						}
						for (int num17 = 0; num17 < this.gc.agentList.Count; num17++)
						{
							Agent agent15 = this.gc.agentList[num17];
							if (!agent15.inhuman && !agent15.mechEmpty && agent15 != this.agent && (agent15.relationships.GetRel(this.agent) == "Neutral" || agent15.relationships.GetRel(this.agent) == "Friendly") && (agent15.oma.modProtectsProperty != 1 || agent15.dontLeavePost))
							{
								agent15.relationships.SetRel(this.agent, "Loyal");
							}
						}
						return;
					}
				}
				else if (num <= 4025943177U)
				{
					if (num <= 3912449505U)
					{
						if (num <= 3848648162U)
						{
							if (num == 3802937255U)
							{
								traitName == "InvisibleToHumans";
								return;
							}
							if (num != 3811774310U)
							{
								if (num != 3848648162U)
								{
									return;
								}
								if (!(traitName == "Suspicious"))
								{
									return;
								}
								for (int num18 = 0; num18 < this.gc.agentList.Count; num18++)
								{
									Agent agent16 = this.gc.agentList[num18];
									if ((agent16.agentName == "Shopkeeper" || agent16.agentName == "Bartender" || agent16.agentName == "OfficeDrone" || agent16.agentName == "Clerk" || (agent16.startingChunkRealDescription == "Mall" && agent16.ownerID != 0)) && agent16.startingChunkRealDescription != "DeportationCenter" && agent16 != this.agent && agent16.relationships.GetRel(this.agent) == "Neutral" && agent16.ownerID > 0 && !agent16.relationships.QuestInvolvement(agent16) && !agent16.transforming)
									{
										agent16.relationships.SetStrikes(this.agent, 2);
									}
								}
								return;
							}
							else
							{
								if (!(traitName == "SuperchargeHealth"))
								{
									return;
								}
								this.ChangeHealth(this.agent.healthMax - this.agent.health + this.agent.healthMax);
								return;
							}
						}
						else if (num <= 3870497944U)
						{
							if (num == 3863941978U)
							{
								traitName == "Pickpocket";
								return;
							}
							if (num != 3870497944U)
							{
								return;
							}
							traitName == "ResistDamageMed";
							return;
						}
						else
						{
							if (num == 3891505172U)
							{
								traitName == "ResistBullets";
								return;
							}
							if (num != 3912449505U)
							{
								return;
							}
							traitName == "FastMelee";
							return;
						}
					}
					else if (num <= 3968481224U)
					{
						if (num == 3921258641U)
						{
							traitName == "CantSpeakEnglish";
							return;
						}
						if (num == 3949191666U)
						{
							traitName == "MoreAmmoInDroppedWeapons";
							return;
						}
						if (num != 3968481224U)
						{
							return;
						}
						traitName == "StartWithFollowers2";
						return;
					}
					else if (num <= 3988885208U)
					{
						if (num != 3979546201U)
						{
							if (num != 3988885208U)
							{
								return;
							}
							if (!(traitName == "Slow"))
							{
								return;
							}
							this.agent.FindSpeed();
							this.agent.movement.SetPhysics(this.agent.movement.curPhysicsType);
							return;
						}
						else
						{
							if (!(traitName == "FastWhenHealthLow2"))
							{
								return;
							}
							this.agent.FindSpeed();
							return;
						}
					}
					else
					{
						if (num == 4023670603U)
						{
							traitName == "CanSpeakAllLanguages";
							return;
						}
						if (num != 4025943177U)
						{
							return;
						}
						traitName == "Tranquilized";
						return;
					}
				}
				else if (num <= 4111629937U)
				{
					if (num <= 4097851043U)
					{
						if (num == 4037658778U)
						{
							traitName == "ZombieSpirit";
							return;
						}
						if (num != 4058969020U)
						{
							if (num != 4097851043U)
							{
								return;
							}
							traitName == "NoCostJobs";
							return;
						}
						else
						{
							if (!(traitName == "TheLaw"))
							{
								return;
							}
							this.agent.enforcer = true;
							if (this.gc.loadCompleteReally || justRefresh)
							{
								for (int num19 = 0; num19 < this.gc.agentList.Count; num19++)
								{
									Agent agent17 = this.gc.agentList[num19];
									if (agent17.agentName == "Cop")
									{
										if (agent17 != this.agent && agent17.enforcer && agent17.relationships.GetRelCode(this.agent) != relStatus.Hostile)
										{
											agent17.relationships.SetRelHate(this.agent, 0);
											agent17.relationships.SetRel(this.agent, "Aligned");
										}
									}
									else if (agent17.agentName == "Cop2" && agent17 != this.agent && agent17.enforcer && agent17.relationships.GetRelCode(this.agent) != relStatus.Hostile && agent17.relationships.GetRelCode(this.agent) != relStatus.Aligned && agent17.relationships.GetRelCode(this.agent) != relStatus.Loyal)
									{
										agent17.relationships.SetRelHate(this.agent, 0);
										agent17.relationships.SetRel(this.agent, "Friendly");
									}
								}
								return;
							}
						}
					}
					else if (num <= 4108025481U)
					{
						if (num == 4106592055U)
						{
							traitName == "MoreDamageWhenHealthLow";
							return;
						}
						if (num != 4108025481U)
						{
							return;
						}
						traitName == "RegenerateHealth";
						return;
					}
					else
					{
						if (num == 4109944165U)
						{
							traitName == "WerewolfEffect";
							return;
						}
						if (num != 4111629937U)
						{
							return;
						}
						if (!(traitName == "Dizzy"))
						{
							return;
						}
						this.agent.dizzy = true;
						this.agent.movement.dizzyCountdown = 60f;
						this.CantDoAnything("Dizzy");
						this.gc.spawnerMain.SpawnStateIndicator(this.agent, "DizzyStarsHigh");
						if (!this.gc.serverPlayer && this.agent.localPlayer)
						{
							this.agent.clientOutOfControl = true;
							return;
						}
					}
				}
				else if (num <= 4233069625U)
				{
					if (num <= 4130490933U)
					{
						if (num != 4129270715U)
						{
							if (num != 4130490933U)
							{
								return;
							}
							traitName == "MeleeDestroysWalls";
							return;
						}
						else
						{
							if (!(traitName == "MindControlled"))
							{
								return;
							}
							this.agent.agentHitboxScript.GetColorFromString("Pink", "Eyes");
							this.agent.objectSprite.agentColorDirty = true;
							this.agent.agentHitboxScript.MustRefresh();
							this.agent.agentHitboxScript.UpdateAnim();
							return;
						}
					}
					else
					{
						if (num == 4154428822U)
						{
							traitName == "HardToShoot2";
							return;
						}
						if (num != 4233069625U)
						{
							return;
						}
						if (!(traitName == "UpperCrusty"))
						{
							return;
						}
						this.agent.upperCrusty = true;
						return;
					}
				}
				else if (num <= 4264759645U)
				{
					if (num == 4254744335U)
					{
						traitName == "NoTechSkill";
						return;
					}
					if (num != 4264759645U)
					{
						return;
					}
					traitName == "ReloadWeaponsNewLevel";
					return;
				}
				else if (num != 4280068681U)
				{
					if (num != 4288931344U)
					{
						return;
					}
					traitName == "FollowersExtraHealth";
					return;
				}
				else
				{
					if (!(traitName == "DizzyB"))
					{
						return;
					}
					this.agent.dizzy = true;
					this.agent.movement.dizzyCountdown = 60f;
					this.CantDoAnything("DizzyB");
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "DizzyBStarsHigh");
					if (!this.gc.serverPlayer && this.agent.localPlayer)
					{
						this.agent.clientOutOfControl = true;
						return;
					}
				}
			}
		}
	}

	public void RemoveTrait(string traitName)
	{
		this.RemoveTrait(traitName, false);
	}

	public void RemoveTrait(string traitName, bool onlyLocal)
	{
		bool flag = true;
		if (this.TraitList == null)
		{
			flag = false;
		}
		else
		{
			foreach (Trait trait in this.TraitList)
			{
				if (trait.traitName == traitName)
				{
					flag = true;
					this.TraitList.Remove(trait);
					if (this.agent.isPlayer <= 0 || !this.agent.localPlayer)
					{
						break;
					}
					this.myTraitDisplay.RemoveDisplayPiece(null, trait);
					this.myTraitDisplay.RefreshStatusEffectText();
					if (!onlyLocal)
					{
						this.agent.objectMult.RemoveTrait(traitName);
						break;
					}
					break;
				}
			}
		}
		if (flag && traitName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(traitName);
			if (num <= 2306834692U)
			{
				if (num <= 1228637903U)
				{
					if (num <= 611416086U)
					{
						if (num <= 274317332U)
						{
							if (num <= 148365502U)
							{
								if (num <= 59952277U)
								{
									if (num == 326459U)
									{
										traitName == "Revenue";
										return;
									}
									if (num != 31161807U)
									{
										if (num != 59952277U)
										{
											return;
										}
										traitName == "StrongLunge";
										return;
									}
									else
									{
										if (!(traitName == "Diminutive"))
										{
											return;
										}
										this.agent.agentSpriteTransform.localScale = Vector3.one;
										this.agent.oma.diminutive = false;
										this.agent.diminutive = false;
										return;
									}
								}
								else if (num <= 141788183U)
								{
									if (num == 131215655U)
									{
										traitName == "BulletsDestroyOtherBullets";
										return;
									}
									if (num != 141788183U)
									{
										return;
									}
									traitName == "GoodThrower";
									return;
								}
								else
								{
									if (num == 142289359U)
									{
										traitName == "ServeDrinks";
										return;
									}
									if (num != 148365502U)
									{
										return;
									}
									traitName == "CannibalizeRestoresHealth";
									return;
								}
							}
							else if (num <= 196877271U)
							{
								if (num == 164786905U)
								{
									traitName == "ScienceExpert";
									return;
								}
								if (num == 191997054U)
								{
									traitName == "NoOwnCheckOnBreak";
									return;
								}
								if (num != 196877271U)
								{
									return;
								}
								if (!(traitName == "Electronic"))
								{
									return;
								}
								this.agent.preventsMindControl = false;
								this.agent.preventStatusEffects = false;
								this.agent.electronic = false;
								this.agent.inhuman = false;
								return;
							}
							else if (num <= 240024604U)
							{
								if (num == 217167222U)
								{
									traitName == "StatusEffectsLonger";
									return;
								}
								if (num != 240024604U)
								{
									return;
								}
								if (!(traitName == "Electrocuted"))
								{
									return;
								}
								this.agent.electrocuted = false;
								if (this.electrocutionParticles != null)
								{
									this.electrocutionParticles.GetComponent<ParticleSystem>().Stop();
								}
								this.gc.spawnerMain.SpawnStateIndicator(this.agent, "");
								if (this.agent.isPlayer > 0 && this.agent.localPlayer)
								{
									this.gc.playerControl.SetCantPressGameplayButtons("Electrocuted", 0, this.agent.isPlayer - 1);
								}
								this.gc.tileInfo.DirtyWalls();
								this.agent.SetRunBackToPosition(true);
								if (this.agent.lastHitByAgent != null && this.agent.movement.HasLOSObject360(this.agent.lastHitByAgent))
								{
									this.agent.SetJustHitByAgent(this.agent.lastHitByAgent);
									this.agent.attackCooldown = 2f;
								}
								this.agent.agentHitboxScript.MustRefresh();
								this.agent.agentHitboxScript.UpdateAnim();
								return;
							}
							else
							{
								if (num == 256486528U)
								{
									traitName == "BulletsPassThroughObjects";
									return;
								}
								if (num != 274317332U)
								{
									return;
								}
								traitName == "AgentsFollowToNextLevel";
								return;
							}
						}
						else if (num <= 456517129U)
						{
							if (num <= 341328153U)
							{
								if (num == 295540731U)
								{
									traitName == "ResistBulletsSmall";
									return;
								}
								if (num != 313003242U)
								{
									if (num != 341328153U)
									{
										return;
									}
									traitName == "CantInteract";
									return;
								}
								else
								{
									if (!(traitName == "DecreaseEndurance"))
									{
										return;
									}
									this.agent.SetEndurance(this.agent.enduranceStatMod + 1);
									return;
								}
							}
							else if (num <= 396980566U)
							{
								if (num != 343390170U)
								{
									if (num != 396980566U)
									{
										return;
									}
									traitName == "Resurrection";
									return;
								}
								else
								{
									if (!(traitName == "Euphoric"))
									{
										return;
									}
									this.RemoveStatusEffect("Fast", false);
									this.RemoveStatusEffect("KillerThrower", false);
									this.RemoveStatusEffect("ResistDamageMed", false);
									this.RemoveStatusEffect("Accurate", false);
									return;
								}
							}
							else
							{
								if (num == 405333482U)
								{
									traitName == "VendorsDropShopItem";
									return;
								}
								if (num != 456517129U)
								{
									return;
								}
								traitName == "KnockbackMore";
								return;
							}
						}
						else if (num <= 529302965U)
						{
							if (num == 459380568U)
							{
								traitName == "GunKnockback";
								return;
							}
							if (num == 503018864U)
							{
								traitName == "Ghost";
								return;
							}
							if (num != 529302965U)
							{
								return;
							}
							traitName == "TechExpert";
							return;
						}
						else if (num <= 582491671U)
						{
							if (num == 529769609U)
							{
								traitName == "DontTriggerFloorHazards";
								return;
							}
							if (num != 582491671U)
							{
								return;
							}
							if (!(traitName == "IncreaseAllStats"))
							{
								return;
							}
							this.agent.SetStrength(this.agent.strengthStatMod - 1);
							this.agent.SetEndurance(this.agent.enduranceStatMod - 1);
							this.agent.SetAccuracy(this.agent.accuracyStatMod - 1);
							this.agent.SetSpeed(this.agent.speedStatMod - 1);
							return;
						}
						else if (num != 589294115U)
						{
							if (num != 611416086U)
							{
								return;
							}
							if (!(traitName == "MindControlling"))
							{
								return;
							}
							this.agent.relationships.StopAgentsUnderMindControl();
							this.agent.mindControlling = false;
						}
						else
						{
							if (!(traitName == "IncreasedCritChance2"))
							{
								return;
							}
							this.agent.critChance -= 10;
							return;
						}
					}
					else if (num <= 913496523U)
					{
						if (num <= 810537786U)
						{
							if (num <= 696556238U)
							{
								if (num == 657798949U)
								{
									traitName == "HearingBlocked";
									return;
								}
								if (num != 684109297U)
								{
									if (num != 696556238U)
									{
										return;
									}
									if (!(traitName == "DeliverPackage"))
									{
										return;
									}
									for (int i = 0; i < this.gc.agentList.Count; i++)
									{
										Agent agent = this.gc.agentList[i];
										for (int j = 0; j < agent.inventory.InvItemList.Count; j++)
										{
											InvItem invItem = agent.inventory.InvItemList[j];
											if (invItem.invItemName == "CourierPackage")
											{
												agent.inventory.DestroyItem(invItem);
											}
										}
										for (int k = 0; k < agent.inventory.InvItemList.Count; k++)
										{
											InvItem invItem2 = agent.inventory.InvItemList[k];
											if (invItem2.invItemName == "CourierPackageBroken")
											{
												agent.inventory.DestroyItem(invItem2);
											}
										}
									}
									if (this.gc.serverPlayer)
									{
										for (int l = 0; l < this.gc.itemList.Count; l++)
										{
											Item item = this.gc.itemList[l];
											if (item.itemName == "CourierPackage")
											{
												item.DestroyMe();
											}
										}
										for (int m = 0; m < this.gc.itemList.Count; m++)
										{
											Item item2 = this.gc.itemList[m];
											if (item2.itemName == "CourierPackageBroken")
											{
												item2.DestroyMe();
											}
										}
										for (int n = 0; n < this.gc.objectRealList.Count; n++)
										{
											ObjectReal objectReal = this.gc.objectRealList[n];
											if (objectReal.objectName == "ATMMachine")
											{
												objectReal.GetComponent<ATMMachine>().EndDelivery(false);
											}
										}
										return;
									}
								}
								else
								{
									if (!(traitName == "Unlikeable"))
									{
										return;
									}
									for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
									{
										Agent agent2 = this.gc.agentList[num2];
										if (agent2 != this.agent && agent2.relationships.GetRel(this.agent) == "Annoyed" && !agent2.inhuman && !agent2.mechEmpty)
										{
											agent2.relationships.SetRel(this.agent, "Neutral");
											agent2.relationships.SetStrikes(this.agent, 0);
										}
									}
									return;
								}
							}
							else if (num <= 747097594U)
							{
								if (num == 723247211U)
								{
									traitName == "MedicalProfessional";
									return;
								}
								if (num != 747097594U)
								{
									return;
								}
								traitName == "Likeable";
								return;
							}
							else
							{
								if (num == 802753129U)
								{
									traitName == "OperateQuickly";
									return;
								}
								if (num != 810537786U)
								{
									return;
								}
								traitName == "MoreKnockingThroughWalls";
								return;
							}
						}
						else if (num <= 856836408U)
						{
							if (num == 814384921U)
							{
								traitName == "BulletsCauseFire";
								return;
							}
							if (num != 828016874U)
							{
								if (num != 856836408U)
								{
									return;
								}
								traitName == "ChargeLevel1";
								return;
							}
							else
							{
								if (!(traitName == "RollerSkates"))
								{
									return;
								}
								this.agent.movement.SetPhysics("Normal");
								this.agent.GetComponent<CircleCollider2D>().sharedMaterial = this.agent.movement.normalPhysics;
								this.agent.agentHitboxScript.footwear1.gameObject.SetActive(false);
								this.agent.agentHitboxScript.footwear2.gameObject.SetActive(false);
								this.agent.agentHitboxScript.footwear1WB.gameObject.SetActive(false);
								this.agent.agentHitboxScript.footwear2WB.gameObject.SetActive(false);
								this.agent.agentHitboxScript.gotRollerSkating = false;
								return;
							}
						}
						else if (num <= 890391646U)
						{
							if (num == 868826351U)
							{
								traitName == "BigMelee";
								return;
							}
							if (num != 890391646U)
							{
								return;
							}
							traitName == "ChargeLevel3";
							return;
						}
						else
						{
							if (num == 907169265U)
							{
								traitName == "ChargeLevel2";
								return;
							}
							if (num != 913496523U)
							{
								return;
							}
							if (!(traitName == "EveryoneHatesZombie"))
							{
								return;
							}
							this.agent.hasDangerMajorMinor = false;
							return;
						}
					}
					else if (num <= 1051963710U)
					{
						if (num <= 1007114116U)
						{
							if (num == 940724503U)
							{
								traitName == "ChargeLevel4";
								return;
							}
							if (num == 985289598U)
							{
								traitName == "LongLunge";
								return;
							}
							if (num != 1007114116U)
							{
								return;
							}
							if (!(traitName == "DecreaseStrength"))
							{
								return;
							}
							this.agent.SetStrength(this.agent.strengthStatMod + 1);
							return;
						}
						else if (num <= 1036325024U)
						{
							if (num == 1026728191U)
							{
								traitName == "Backstabber";
								return;
							}
							if (num != 1036325024U)
							{
								return;
							}
							traitName == "ChanceAttacksDoZeroDamage";
							return;
						}
						else
						{
							if (num == 1050134921U)
							{
								traitName == "MeleeDestroysBullets";
								return;
							}
							if (num != 1051963710U)
							{
								return;
							}
							if (!(traitName == "InvisiblePermanent"))
							{
								return;
							}
							if (!this.agent.oma.hidden)
							{
								this.gc.audioHandler.Play(this.agent, "GoInvisible");
								this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
								this.agent.objectSprite.SetRenderer("Off");
								foreach (Danger danger in this.gc.dangerList)
								{
									if (danger.playfieldObject == this.agent && danger.dangerSize == "Spooked")
									{
										danger.timer = 0.01f;
									}
								}
								this.agent.SetInvisible(false);
								if (this.agent.RogueVisionCheck())
								{
									if (!this.agent.underWater)
									{
										this.agent.agentHitboxScript.shadowGO.SetActive(true);
									}
									if (this.agent.lightReal != null)
									{
										this.agent.lightReal.gameObject.SetActive(true);
									}
								}
								if (this.agent.questObjectMarker != null)
								{
									this.agent.questObjectMarker.mySprite.gameObject.SetActive(true);
									this.agent.questObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
								}
								if (this.agent.nonQuestObjectMarker != null)
								{
									this.agent.nonQuestObjectMarker.mySprite.gameObject.SetActive(true);
									if (this.agent.nonQuestObjectMarker.questMarkerText != null)
									{
										this.agent.nonQuestObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
									}
								}
								this.agent.objectSprite.RefreshRenderer();
								this.gc.tileInfo.DirtyWalls();
								return;
							}
						}
					}
					else if (num <= 1144975676U)
					{
						if (num <= 1091648541U)
						{
							if (num != 1076623345U)
							{
								if (num != 1091648541U)
								{
									return;
								}
								traitName == "ExplosionsBreakEverything";
								return;
							}
							else
							{
								if (!(traitName == "Zombify"))
								{
									return;
								}
								this.agent.zombified = false;
								return;
							}
						}
						else
						{
							if (num == 1120064699U)
							{
								traitName == "CantAttack";
								return;
							}
							if (num != 1144975676U)
							{
								return;
							}
							traitName == "BadTrader";
							return;
						}
					}
					else if (num <= 1158887720U)
					{
						if (num == 1152516010U)
						{
							traitName == "GoodTrader2";
							return;
						}
						if (num != 1158887720U)
						{
							return;
						}
						traitName == "Poisoned";
						return;
					}
					else
					{
						if (num == 1183218158U)
						{
							traitName == "MoreSkillPoints";
							return;
						}
						if (num != 1228637903U)
						{
							return;
						}
						traitName == "IncreaseStatEvery2Levels";
						return;
					}
				}
				else if (num <= 1947072192U)
				{
					if (num <= 1478055135U)
					{
						if (num <= 1353575455U)
						{
							if (num <= 1316559947U)
							{
								if (num == 1245877263U)
								{
									traitName == "CannibalsNeutral";
									return;
								}
								if (num != 1253248699U)
								{
									if (num != 1316559947U)
									{
										return;
									}
									if (!(traitName == "HardToSeeFromDistance2"))
									{
										return;
									}
									if ((!(this.agent.agentName == "Guard") && !(this.agent.agentName == "Guard2")) || !this.agent.oma.superSpecialAbility)
									{
										this.agent.hardToSeeFromDistance = 1f;
										return;
									}
								}
								else
								{
									if (!(traitName == "DecreaseAllStats"))
									{
										return;
									}
									this.agent.SetStrength(this.agent.strengthStatMod + 1);
									this.agent.SetEndurance(this.agent.enduranceStatMod + 1);
									this.agent.SetAccuracy(this.agent.accuracyStatMod + 1);
									this.agent.SetSpeed(this.agent.speedStatMod + 1);
									return;
								}
							}
							else if (num <= 1344223252U)
							{
								if (num == 1336515956U)
								{
									traitName == "Attractive";
									return;
								}
								if (num != 1344223252U)
								{
									return;
								}
								if (!(traitName == "HatesGorilla"))
								{
									return;
								}
								for (int num3 = 0; num3 < this.gc.agentList.Count; num3++)
								{
									Agent agent3 = this.gc.agentList[num3];
									if (agent3.agentName == "Gorilla" && agent3 != this.agent && agent3.relationships.GetRelCode(this.agent) == relStatus.Hostile && agent3.relationships.GetRelationship(this.agent).relHate <= 5f)
									{
										agent3.relationships.SetRelHate(this.agent, 0);
										agent3.relationships.SetRel(this.agent, "Neutral");
									}
								}
								return;
							}
							else
							{
								if (num == 1349679834U)
								{
									traitName == "MeleeMobility";
									return;
								}
								if (num != 1353575455U)
								{
									return;
								}
								traitName == "Accurate";
								return;
							}
						}
						else if (num <= 1415636522U)
						{
							if (num == 1383627680U)
							{
								traitName == "ResistBulletsTrait";
								return;
							}
							if (num != 1392515978U)
							{
								if (num != 1415636522U)
								{
									return;
								}
								traitName == "StartWithFollowers";
								return;
							}
							else
							{
								if (!(traitName == "Withdrawal"))
								{
									return;
								}
								if (!this.removingAllStatusEffects && !this.agent.wasPossessing && this.hasTrait("Addict") && ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer)))
								{
									this.AddStatusEffect("FeelingGood", true, true);
								}
								this.agent.FindSpeed();
								return;
							}
						}
						else if (num <= 1431423612U)
						{
							if (num != 1420389374U)
							{
								if (num != 1431423612U)
								{
									return;
								}
								if (!(traitName == "OwnersNotHostile"))
								{
									return;
								}
								this.agent.ownersNotHostile = false;
								return;
							}
							else
							{
								if (!(traitName == "IncreaseEndurance"))
								{
									return;
								}
								this.agent.SetEndurance(this.agent.enduranceStatMod - 1);
								return;
							}
						}
						else
						{
							if (num == 1471059593U)
							{
								traitName == "CantUseGuns";
								return;
							}
							if (num != 1478055135U)
							{
								return;
							}
							traitName == "MoreDamageWhenHealthLow2";
							return;
						}
					}
					else if (num <= 1630177826U)
					{
						if (num <= 1530526007U)
						{
							if (num != 1492472785U)
							{
								if (num != 1520214483U)
								{
									if (num != 1530526007U)
									{
										return;
									}
									if (!(traitName == "AboveTheLaw"))
									{
										return;
									}
									this.agent.aboveTheLaw = false;
									return;
								}
								else
								{
									if (!(traitName == "FightsFires"))
									{
										return;
									}
									this.agent.fightsFires = false;
									return;
								}
							}
							else
							{
								if (!(traitName == "FastWhenHealthLow"))
								{
									return;
								}
								this.agent.FindSpeed();
								return;
							}
						}
						else if (num <= 1576624146U)
						{
							if (num == 1563784531U)
							{
								traitName == "ResistFire";
								return;
							}
							if (num != 1576624146U)
							{
								return;
							}
							if (!(traitName == "FeelingGood"))
							{
								return;
							}
							if (!this.removingAllStatusEffects && (this.hasTrait("Addict") || this.agent.wasPossessing) && ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer)) && this.gc.levelType != "HomeBase")
							{
								if (!this.agent.wasPossessing)
								{
									this.AddStatusEffect("Withdrawal", true, true);
								}
								if (this.agent.oma.superSpecialAbility && (this.agent.agentName == "Businessman" || this.agent.wasPossessing))
								{
									this.RemoveStatusEffect("Fast", false);
									this.RemoveStatusEffect("KillerThrower", false);
									this.RemoveStatusEffect("ResistDamageMed", false);
									this.RemoveStatusEffect("Accurate", false);
									return;
								}
							}
						}
						else
						{
							if (num == 1612093737U)
							{
								traitName == "ChanceToKnockWeapons";
								return;
							}
							if (num != 1630177826U)
							{
								return;
							}
							traitName == "NumbToPain";
							return;
						}
					}
					else if (num <= 1843952361U)
					{
						if (num == 1670243246U)
						{
							traitName == "MoreFollowersCauseMoreDamage";
							return;
						}
						if (num != 1699695570U)
						{
							if (num != 1843952361U)
							{
								return;
							}
							traitName == "Weak";
							return;
						}
						else
						{
							if (!(traitName == "InvisibleLimited"))
							{
								return;
							}
							if (!this.agent.oma.hidden)
							{
								this.agent.objectSprite.SetRenderer("Off");
								foreach (Danger danger2 in this.gc.dangerList)
								{
									if (danger2.playfieldObject == this.agent && danger2.dangerSize == "Spooked")
									{
										danger2.timer = 0.01f;
									}
								}
								this.agent.SetInvisible(false);
								if (this.agent.isPlayer == 0)
								{
									if (this.agent.RogueVisionCheck())
									{
										if (!this.agent.underWater)
										{
											this.agent.agentHitboxScript.shadowGO.SetActive(true);
										}
										if (this.agent.lightReal != null)
										{
											this.agent.lightReal.gameObject.SetActive(true);
										}
									}
									if (this.agent.questObjectMarker != null)
									{
										this.agent.questObjectMarker.mySprite.gameObject.SetActive(true);
										this.agent.questObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
									}
									if (this.agent.nonQuestObjectMarker != null)
									{
										this.agent.nonQuestObjectMarker.mySprite.gameObject.SetActive(true);
										if (this.agent.nonQuestObjectMarker.questMarkerText != null)
										{
											this.agent.nonQuestObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
										}
									}
								}
								else
								{
									this.agent.agentHitboxScript.shadow.SetSprite(this.agent.agentHitboxScript.shadow.GetSpriteIdByName("Shadow14"));
								}
								this.agent.objectSprite.RefreshRenderer();
								this.gc.tileInfo.DirtyWalls();
								return;
							}
						}
					}
					else if (num <= 1930451627U)
					{
						if (num == 1908926131U)
						{
							traitName == "CantUseWeapons2";
							return;
						}
						if (num != 1930451627U)
						{
							return;
						}
						traitName == "Bloodlust2";
						return;
					}
					else if (num != 1938558299U)
					{
						if (num != 1947072192U)
						{
							return;
						}
						if (!(traitName == "ScareEnemiesEasier"))
						{
							return;
						}
						this.agent.scary = false;
						return;
					}
					else
					{
						if (!(traitName == "HardToSeeFromDistance"))
						{
							return;
						}
						if ((!(this.agent.agentName == "Guard") && !(this.agent.agentName == "Guard2")) || !this.agent.oma.superSpecialAbility)
						{
							this.agent.hardToSeeFromDistance = 1f;
							return;
						}
					}
				}
				else if (num <= 2123366731U)
				{
					if (num <= 2026650957U)
					{
						if (num <= 1971431888U)
						{
							if (num != 1954538120U)
							{
								if (num == 1956743933U)
								{
									traitName == "BlockDebuffs";
									return;
								}
								if (num != 1971431888U)
								{
									return;
								}
								if (!(traitName == "HatesBlahds"))
								{
									return;
								}
								for (int num4 = 0; num4 < this.gc.agentList.Count; num4++)
								{
									Agent agent4 = this.gc.agentList[num4];
									if (agent4.agentName == "GangbangerB" && agent4 != this.agent && agent4.relationships.GetRelCode(this.agent) == relStatus.Hostile && agent4.relationships.GetRelationship(this.agent).relHate <= 5f)
									{
										agent4.relationships.SetRelHate(this.agent, 0);
										agent4.relationships.SetRel(this.agent, "Neutral");
									}
								}
								return;
							}
							else
							{
								if (!(traitName == "Addict"))
								{
									return;
								}
								if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
								{
									this.RemoveStatusEffect("FeelingGood", false, false);
									this.RemoveStatusEffect("Withdrawal", false, false);
									return;
								}
							}
						}
						else if (num <= 2011731876U)
						{
							if (num == 1976251257U)
							{
								traitName == "TouchDamage";
								return;
							}
							if (num != 2011731876U)
							{
								return;
							}
							traitName == "AttacksDamageAttacker";
							return;
						}
						else
						{
							if (num == 2022881855U)
							{
								traitName == "AttacksOneDamage";
								return;
							}
							if (num != 2026650957U)
							{
								return;
							}
							if (!(traitName == "Loud"))
							{
								return;
							}
							this.agent.loud = false;
							return;
						}
					}
					else if (num <= 2046457237U)
					{
						if (num == 2029889515U)
						{
							traitName == "ExtraLife";
							return;
						}
						if (num != 2035761893U)
						{
							if (num != 2046457237U)
							{
								return;
							}
							traitName == "ResistDamageSmall";
							return;
						}
						else
						{
							if (!(traitName == "FeelingLucky"))
							{
								return;
							}
							this.agent.feelingLucky = false;
							return;
						}
					}
					else if (num <= 2082228569U)
					{
						if (num == 2057367578U)
						{
							traitName == "FastLunge";
							return;
						}
						if (num != 2082228569U)
						{
							return;
						}
						traitName == "KnockbackLess2";
						return;
					}
					else if (num != 2090369513U)
					{
						if (num != 2123366731U)
						{
							return;
						}
						traitName == "RandomPeopleAligned";
						return;
					}
					else
					{
						if (!(traitName == "BigCollider"))
						{
							return;
						}
						this.agent.bigCollider = false;
						this.agent.doorStuck = 0;
						return;
					}
				}
				else if (num <= 2191607809U)
				{
					if (num <= 2143382148U)
					{
						if (num != 2124726453U)
						{
							if (num != 2139919008U)
							{
								if (num != 2143382148U)
								{
									return;
								}
								if (!(traitName == "CopsDontCare"))
								{
									return;
								}
								this.agent.aboveTheLaw = false;
								this.agent.copsDontCare = false;
								return;
							}
							else
							{
								if (!(traitName == "BadVision"))
								{
									return;
								}
								this.agent.LOSRange = 13.44f;
								return;
							}
						}
						else
						{
							if (!(traitName == "Enraged"))
							{
								return;
							}
							this.agent.enraged = false;
							if (this.agent.isPlayer > 0)
							{
								this.agent.outOfControl = false;
								if (!this.gc.serverPlayer && this.agent.localPlayer)
								{
									this.agent.clientOutOfControl = false;
								}
								if (this.agent.localPlayer)
								{
									this.gc.playerControl.SetCantPressGameplayButtons("Enraged", 0, this.agent.isPlayer - 1);
								}
								this.agent.pathing = 0;
								this.agent.movement.PathStop();
								this.agent.SetBrainActive(false);
								this.agent.brainUpdate.slowAIWait = 0;
								if (this.gc.serverPlayer)
								{
									if (this.agent.brain.Goals.Count > 0)
									{
										this.agent.brain.RemoveAllSubgoals(this.agent.brain.Goals[0]);
									}
									if (this.agent.brain.Goals.Count > 0)
									{
										this.agent.brain.Goals[0].Terminate();
									}
									this.agent.brain.Goals.Clear();
								}
								this.agent.mostRecentGoal = "";
								this.agent.mostRecentGoalCode = goalType.None;
								this.agent.mostRecentGoalByte = 0;
								Goal goal = new Goal();
								goal.goalName = "InitialGoal";
								goal.goalCode = goalType.InitialGoal;
								goal.brain = this.agent.brain;
								this.agent.brain.Goals.Add(goal);
								this.agent.inCombat = false;
								this.agent.inFleeCombat = false;
							}
							if (this.agent.objectMult.chargingSpecialLunge || this.agent.objectMult.chargingSpecialCharge)
							{
								this.ReleasedSpecialAbility();
								this.agent.combat.specialAttackTime = 0f;
							}
							for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
							{
								Agent agent5 = this.gc.agentList[num5];
								if (agent5 != this.agent)
								{
									Relationship relationship = this.agent.relationships.GetRelationship(agent5);
									Relationship relationship2 = agent5.relationships.GetRelationship(this.agent);
									if (relationship2.canBeSetBack)
									{
										this.agent.relationships.SetRel(agent5, relationship.relBeforeRage);
										this.agent.relationships.SetRelHate(agent5, (int)relationship.relHateBeforeRage);
										agent5.relationships.SetRel(this.agent, relationship2.relBeforeRageOtherAgent);
									}
								}
							}
							if (this.agent.isPlayer != 0 && this.agent.localPlayer)
							{
								this.agent.mainGUI.invInterface.slotsDirty = true;
								return;
							}
						}
					}
					else if (num <= 2161206428U)
					{
						if (num != 2150197828U)
						{
							if (num != 2161206428U)
							{
								return;
							}
							traitName == "ExplosionsDontDamageCauser";
							return;
						}
						else
						{
							if (!(traitName == "FeelingUnlucky"))
							{
								return;
							}
							this.agent.feelingUnlucky = false;
							return;
						}
					}
					else
					{
						if (num == 2167293701U)
						{
							traitName == "OperateSlowly";
							return;
						}
						if (num != 2191607809U)
						{
							return;
						}
						traitName == "RegenerateHealthWhenLow";
						return;
					}
				}
				else if (num <= 2222754524U)
				{
					if (num <= 2199275628U)
					{
						if (num != 2194844866U)
						{
							if (num != 2199275628U)
							{
								return;
							}
							traitName == "LowCostJobs";
							return;
						}
						else
						{
							if (!(traitName == "Rechargeable2"))
							{
								return;
							}
							if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
							{
								this.RemoveStatusEffect("ChargeLevel1", false, false);
								this.RemoveStatusEffect("ChargeLevel2", false, false);
								this.RemoveStatusEffect("ChargeLevel3", false, false);
								this.RemoveStatusEffect("ChargeLevel4", false, false);
								return;
							}
						}
					}
					else
					{
						if (num == 2221174919U)
						{
							traitName == "Wet";
							return;
						}
						if (num != 2222754524U)
						{
							return;
						}
						if (!(traitName == "IncreaseAccuracy"))
						{
							return;
						}
						this.agent.SetAccuracy(this.agent.accuracyStatMod - 1);
						return;
					}
				}
				else if (num <= 2260746950U)
				{
					if (num != 2235217871U)
					{
						if (num != 2260746950U)
						{
							return;
						}
						traitName == "NoStealPenalty";
						return;
					}
					else
					{
						if (!(traitName == "Fast"))
						{
							return;
						}
						this.agent.FindSpeed();
						this.agent.movement.SetPhysics(this.agent.movement.curPhysicsType);
						return;
					}
				}
				else
				{
					if (num == 2291693891U)
					{
						traitName == "LessDamageAligned";
						return;
					}
					if (num != 2306834692U)
					{
						return;
					}
					traitName == "MoreTraitChoices";
					return;
				}
			}
			else if (num <= 3299361084U)
			{
				if (num <= 2700158824U)
				{
					if (num <= 2470095416U)
					{
						if (num <= 2376350253U)
						{
							if (num <= 2333065816U)
							{
								if (num != 2307222536U)
								{
									if (num == 2316453378U)
									{
										traitName == "ZombieArmy";
										return;
									}
									if (num != 2333065816U)
									{
										return;
									}
									traitName == "StatusEffectsShorter";
									return;
								}
								else
								{
									if (!(traitName == "RollerSkates2"))
									{
										return;
									}
									this.agent.movement.SetPhysics("Normal");
									this.agent.GetComponent<CircleCollider2D>().sharedMaterial = this.agent.movement.normalPhysics;
									this.agent.agentHitboxScript.footwear1.gameObject.SetActive(false);
									this.agent.agentHitboxScript.footwear2.gameObject.SetActive(false);
									this.agent.agentHitboxScript.footwear1WB.gameObject.SetActive(false);
									this.agent.agentHitboxScript.footwear2WB.gameObject.SetActive(false);
									this.agent.agentHitboxScript.gotRollerSkating = false;
									return;
								}
							}
							else if (num <= 2364398715U)
							{
								if (num == 2340153444U)
								{
									traitName == "CanBorrowMoney";
									return;
								}
								if (num != 2364398715U)
								{
									return;
								}
								traitName == "MafiaAligned";
								return;
							}
							else
							{
								if (num == 2368097660U)
								{
									traitName == "CantTeleport";
									return;
								}
								if (num != 2376350253U)
								{
									return;
								}
								traitName == "Drunk";
								return;
							}
						}
						else if (num <= 2432911238U)
						{
							if (num == 2377729501U)
							{
								traitName == "NoFollowers";
								return;
							}
							if (num == 2391431641U)
							{
								traitName == "TeleportAnytime";
								return;
							}
							if (num != 2432911238U)
							{
								return;
							}
							traitName == "FollowersExtraHealth2";
							return;
						}
						else if (num <= 2448353955U)
						{
							if (num == 2438429893U)
							{
								traitName == "DontHitAligned";
								return;
							}
							if (num != 2448353955U)
							{
								return;
							}
							traitName == "DestructionXP";
							return;
						}
						else
						{
							if (num == 2453246323U)
							{
								traitName == "InvisibleToCameras";
								return;
							}
							if (num != 2470095416U)
							{
								return;
							}
							if (!(traitName == "Naked"))
							{
								return;
							}
							if (this.gc.loadCompleteReally)
							{
								for (int num6 = 0; num6 < this.gc.agentList.Count; num6++)
								{
									Agent agent6 = this.gc.agentList[num6];
									if ((agent6.agentName == "Shopkeeper" || agent6.agentName == "Bartender" || agent6.agentName == "OfficeDrone" || agent6.agentName == "Clerk" || (agent6.startingChunkRealDescription == "Mall" && agent6.ownerID != 0)) && agent6 != this.agent && agent6.relationships.GetRel(this.agent) == "Annoyed" && agent6.ownerID > 0)
									{
										agent6.relationships.SetRel(this.agent, "Neutral");
										agent6.relationships.SetStrikes(this.agent, 0);
									}
									if (agent6.enforcer && agent6 != this.agent && agent6.relationships.GetRelCode(this.agent) == relStatus.Hostile && agent6.relationships.GetRelationship(this.agent).relHate <= 5f)
									{
										agent6.relationships.SetRelHate(this.agent, 0);
										agent6.relationships.SetRel(this.agent, "Neutral");
									}
								}
								return;
							}
						}
					}
					else if (num <= 2555950606U)
					{
						if (num <= 2513934195U)
						{
							if (num == 2493229063U)
							{
								traitName == "StrengthSmall";
								return;
							}
							if (num == 2499710013U)
							{
								traitName == "HealthItemsGiveFollowersExtraHealth";
								return;
							}
							if (num != 2513934195U)
							{
								return;
							}
							traitName == "FailedAttacksDontEndCamouflage";
							return;
						}
						else if (num <= 2538907236U)
						{
							if (num == 2518839909U)
							{
								traitName == "RandomPeopleSecretHate";
								return;
							}
							if (num != 2538907236U)
							{
								return;
							}
							traitName == "ChanceFreeShopItem";
							return;
						}
						else
						{
							if (num == 2548190452U)
							{
								traitName == "BulletForceField";
								return;
							}
							if (num != 2555950606U)
							{
								return;
							}
							if (!(traitName == "Confused"))
							{
								return;
							}
							this.agent.confused = false;
							return;
						}
					}
					else if (num <= 2596344995U)
					{
						if (num == 2558268447U)
						{
							traitName == "IgnoreLasers";
							return;
						}
						if (num == 2569451099U)
						{
							traitName == "MeleeHoldDeflectsBullets";
							return;
						}
						if (num != 2596344995U)
						{
							return;
						}
						if (!(traitName == "Frozen"))
						{
							return;
						}
						if (!this.agent.dead)
						{
							this.agent.frozen = false;
						}
						if (this.agent.isPlayer > 0 && this.agent.localPlayer)
						{
							this.gc.playerControl.SetCantPressGameplayButtons("Frozen", 0, this.agent.isPlayer - 1);
						}
						this.agent.objectSprite.frozen = false;
						this.agent.objectSprite.agentColorDirty = true;
						this.agent.objectSprite.SetRenderer("Off");
						this.gc.tileInfo.DirtyWalls();
						return;
					}
					else if (num <= 2611618116U)
					{
						if (num == 2604995175U)
						{
							traitName == "MoreFollowers";
							return;
						}
						if (num != 2611618116U)
						{
							return;
						}
						if (!(traitName == "Rechargeable"))
						{
							return;
						}
						if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
						{
							this.RemoveStatusEffect("ChargeLevel1", false, false);
							this.RemoveStatusEffect("ChargeLevel2", false, false);
							this.RemoveStatusEffect("ChargeLevel3", false, false);
							this.RemoveStatusEffect("ChargeLevel4", false, false);
							return;
						}
					}
					else if (num != 2663544814U)
					{
						if (num != 2700158824U)
						{
							return;
						}
						traitName == "OperateSecretly";
						return;
					}
					else
					{
						if (!(traitName == "Giant"))
						{
							return;
						}
						base.StartCoroutine(this.BecomeNormal());
						return;
					}
				}
				else if (num <= 2905711936U)
				{
					if (num <= 2848082244U)
					{
						if (num <= 2761855456U)
						{
							if (num == 2707700307U)
							{
								traitName == "CantUseWeapons";
								return;
							}
							if (num != 2751184630U)
							{
								if (num != 2761855456U)
								{
									return;
								}
								traitName == "HardToShoot";
								return;
							}
							else
							{
								if (!(traitName == "ScareEnemiesEasier2"))
								{
									return;
								}
								this.agent.scary2 = false;
								return;
							}
						}
						else if (num <= 2807341660U)
						{
							if (num == 2780626752U)
							{
								traitName == "HighCostJobs";
								return;
							}
							if (num != 2807341660U)
							{
								return;
							}
							if (!(traitName == "HatesScientist"))
							{
								return;
							}
							for (int num7 = 0; num7 < this.gc.agentList.Count; num7++)
							{
								Agent agent7 = this.gc.agentList[num7];
								if (agent7.agentName == "Scientist" && agent7 != this.agent && agent7.relationships.GetRelCode(this.agent) == relStatus.Hostile && agent7.relationships.GetRelationship(this.agent).relHate <= 5f)
								{
									agent7.relationships.SetRelHate(this.agent, 0);
									agent7.relationships.SetRel(this.agent, "Neutral");
								}
							}
							return;
						}
						else if (num != 2830110744U)
						{
							if (num != 2848082244U)
							{
								return;
							}
							traitName == "MoneyAtLevelStart";
							return;
						}
						else
						{
							if (!(traitName == "IncreaseSpeed"))
							{
								return;
							}
							this.agent.SetSpeed(this.agent.speedStatMod - 1);
							return;
						}
					}
					else if (num <= 2855293371U)
					{
						if (num == 2849986962U)
						{
							traitName == "BigBullets";
							return;
						}
						if (num == 2853180945U)
						{
							traitName == "HitObjectsNoNoise";
							return;
						}
						if (num != 2855293371U)
						{
							return;
						}
						traitName == "Bloodlust";
						return;
					}
					else if (num <= 2872988422U)
					{
						if (num != 2866286339U)
						{
							if (num != 2872988422U)
							{
								return;
							}
							traitName == "ElectroTouch";
							return;
						}
						else
						{
							if (!(traitName == "IncreasedCritChance"))
							{
								return;
							}
							this.agent.critChance -= 5;
							return;
						}
					}
					else
					{
						if (num == 2874565150U)
						{
							traitName == "OilRestoresHealth";
							return;
						}
						if (num != 2905711936U)
						{
							return;
						}
						if (!(traitName == "MechHateTrait"))
						{
							return;
						}
						if (this.gc.levelType == "Normal")
						{
							for (int num8 = 0; num8 < this.gc.agentList.Count; num8++)
							{
								Agent agent8 = this.gc.agentList[num8];
								if ((agent8.agentName == "Gangbanger" || agent8.agentName == "GangbangerB" || agent8.agentName == "Mafia" || agent8.agentName == "DrugDealer" || agent8.agentName == "Cannibal" || agent8.agentName == "Slavemaster" || agent8.agentName == "Thief" || agent8.agentName == "Vampire") && !agent8.cannotSecretHate && !agent8.warZoneAgent)
								{
									agent8.relationships.GetRelationship(this.agent).mechHate = false;
								}
							}
							return;
						}
					}
				}
				else if (num <= 3161667411U)
				{
					if (num <= 3076713798U)
					{
						if (num == 2949022015U)
						{
							traitName == "CauseBiggerKnockback";
							return;
						}
						if (num == 2962999167U)
						{
							traitName == "SleepKiller";
							return;
						}
						if (num != 3076713798U)
						{
							return;
						}
						traitName == "BananaLover";
						return;
					}
					else if (num <= 3132299312U)
					{
						if (num == 3121867770U)
						{
							traitName == "LowCostJobs2";
							return;
						}
						if (num != 3132299312U)
						{
							return;
						}
						if (!(traitName == "Invisible"))
						{
							return;
						}
						if (!this.agent.oma.hidden)
						{
							this.agent.objectSprite.SetRenderer("Off");
							foreach (Danger danger3 in this.gc.dangerList)
							{
								if (danger3.playfieldObject == this.agent && danger3.dangerSize == "Spooked")
								{
									danger3.timer = 0.01f;
								}
							}
							this.agent.SetInvisible(false);
							if (!this.agent.rogueVisionInvisible)
							{
								if (this.agent.isPlayer == 0)
								{
									if (this.agent.RogueVisionCheck())
									{
										if (!this.agent.underWater)
										{
											this.agent.agentHitboxScript.shadowGO.SetActive(true);
										}
										if (this.agent.lightReal != null)
										{
											this.agent.lightReal.gameObject.SetActive(true);
										}
									}
									if (this.agent.questObjectMarker != null)
									{
										this.agent.questObjectMarker.mySprite.gameObject.SetActive(true);
										if (this.agent.questObjectMarker.questMarkerText != null)
										{
											this.agent.questObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
										}
									}
									if (this.agent.nonQuestObjectMarker != null)
									{
										this.agent.nonQuestObjectMarker.mySprite.gameObject.SetActive(true);
										if (this.agent.nonQuestObjectMarker.questMarkerText != null)
										{
											this.agent.nonQuestObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
										}
									}
								}
								else
								{
									this.agent.agentHitboxScript.shadow.SetSprite(this.agent.agentHitboxScript.shadow.GetSpriteIdByName("Shadow14"));
								}
								this.agent.objectSprite.RefreshRenderer();
								if (this.hasStatusEffect("Dizzy"))
								{
									this.gc.spawnerMain.SpawnStateIndicator(this.agent, "DizzyStarsHigh");
								}
								else if (this.hasStatusEffect("DizzyB"))
								{
									this.gc.spawnerMain.SpawnStateIndicator(this.agent, "DizzyBStarsHigh");
								}
								else if (this.hasStatusEffect("Electrocuted"))
								{
									this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Electrocuted");
								}
							}
							this.gc.tileInfo.DirtyWalls();
							return;
						}
					}
					else
					{
						if (num == 3153501028U)
						{
							traitName == "KnockWeapons";
							return;
						}
						if (num != 3161667411U)
						{
							return;
						}
						traitName == "HonorAmongThieves";
						return;
					}
				}
				else if (num <= 3220392660U)
				{
					if (num <= 3189461236U)
					{
						if (num != 3165493855U)
						{
							if (num != 3189461236U)
							{
								return;
							}
							if (!(traitName == "Shrunk"))
							{
								return;
							}
							base.StartCoroutine(this.BecomeNormal());
							this.agent.hasFled = false;
							return;
						}
						else
						{
							if (!(traitName == "DontHitOwnKind"))
							{
								return;
							}
							for (int num9 = 0; num9 < this.gc.agentList.Count; num9++)
							{
								Agent agent9 = this.gc.agentList[num9];
								bool flag2 = true;
								if (this.agent.agentName == "Custom" && this.agent.agentRealName != agent9.agentRealName)
								{
									flag2 = false;
								}
								if (flag2 && agent9.agentName == this.agent.agentName && agent9 != this.agent && agent9.relationships.GetRelCode(this.agent) == relStatus.Friendly)
								{
									agent9.relationships.SetRel(this.agent, "Neutral");
								}
							}
							return;
						}
					}
					else
					{
						if (num == 3194529917U)
						{
							traitName == "MapFilled";
							return;
						}
						if (num != 3220392660U)
						{
							return;
						}
						traitName == "OnFire";
						return;
					}
				}
				else if (num <= 3277497163U)
				{
					if (num != 3273777280U)
					{
						if (num != 3277497163U)
						{
							return;
						}
						traitName == "ChanceToSlowEnemies";
						return;
					}
					else
					{
						if (!(traitName == "BadHearing"))
						{
							return;
						}
						this.agent.hearingRange = 100f;
						return;
					}
				}
				else if (num != 3291582400U)
				{
					if (num != 3299361084U)
					{
						return;
					}
					if (!(traitName == "DecreaseSpeed"))
					{
						return;
					}
					this.agent.SetSpeed(this.agent.speedStatMod + 1);
					return;
				}
				else
				{
					if (!(traitName == "AlwaysCrit"))
					{
						return;
					}
					this.agent.critChance -= 100;
					return;
				}
			}
			else if (num <= 3786528084U)
			{
				if (num <= 3618400194U)
				{
					if (num <= 3435482736U)
					{
						if (num <= 3412503528U)
						{
							if (num == 3342814393U)
							{
								traitName == "FireExtinguishXP";
								return;
							}
							if (num == 3352825041U)
							{
								traitName == "KnockbackLess";
								return;
							}
							if (num != 3412503528U)
							{
								return;
							}
							if (!(traitName == "DecreaseAccuracy"))
							{
								return;
							}
							this.agent.SetAccuracy(this.agent.accuracyStatMod + 1);
							return;
						}
						else if (num <= 3428532393U)
						{
							if (num == 3417718110U)
							{
								traitName == "BloodyMess";
								return;
							}
							if (num != 3428532393U)
							{
								return;
							}
							traitName == "NiceSmelling";
							return;
						}
						else
						{
							if (num == 3434863192U)
							{
								traitName == "GenericAgentsAligned";
								return;
							}
							if (num != 3435482736U)
							{
								return;
							}
							traitName == "ResistGas";
							return;
						}
					}
					else if (num <= 3555342213U)
					{
						if (num == 3442664390U)
						{
							traitName == "MeleeLastLonger";
							return;
						}
						if (num != 3465141966U)
						{
							if (num != 3555342213U)
							{
								return;
							}
							traitName == "IdentifyScience";
							return;
						}
						else
						{
							if (!(traitName == "HatesCrepes"))
							{
								return;
							}
							for (int num10 = 0; num10 < this.gc.agentList.Count; num10++)
							{
								Agent agent10 = this.gc.agentList[num10];
								if (agent10.agentName == "Gangbanger" && agent10 != this.agent && agent10.relationships.GetRelCode(this.agent) == relStatus.Hostile && agent10.relationships.GetRelationship(this.agent).relHate <= 5f)
								{
									agent10.relationships.SetRelHate(this.agent, 0);
									agent10.relationships.SetRel(this.agent, "Neutral");
								}
							}
							return;
						}
					}
					else if (num <= 3576877000U)
					{
						if (num != 3575353592U)
						{
							if (num != 3576877000U)
							{
								return;
							}
							traitName == "Acid";
							return;
						}
						else
						{
							if (!(traitName == "IncreaseStrength"))
							{
								return;
							}
							this.agent.SetStrength(this.agent.strengthStatMod - 1);
							return;
						}
					}
					else
					{
						if (num == 3605309513U)
						{
							traitName == "RegenerateHealthWhenLow2";
							return;
						}
						if (num != 3618400194U)
						{
							return;
						}
						traitName == "BloodRestoresHealth";
						return;
					}
				}
				else if (num <= 3713460364U)
				{
					if (num <= 3662480336U)
					{
						if (num == 3650645504U)
						{
							traitName == "RegenerateHealthFaster";
							return;
						}
						if (num == 3656869589U)
						{
							traitName == "KillerThrower";
							return;
						}
						if (num != 3662480336U)
						{
							return;
						}
						traitName == "Strength";
						return;
					}
					else if (num <= 3704133287U)
					{
						if (num == 3662953451U)
						{
							traitName == "MoreFollowersLessDamageToPlayer";
							return;
						}
						if (num != 3704133287U)
						{
							return;
						}
						traitName == "InDebt";
						return;
					}
					else
					{
						if (num == 3712414684U)
						{
							traitName == "GoodTrader";
							return;
						}
						if (num != 3713460364U)
						{
							return;
						}
						traitName == "ThiefToolsMayNotSubtract";
						return;
					}
				}
				else if (num <= 3747846801U)
				{
					if (num == 3720654300U)
					{
						traitName == "OweCops1";
						return;
					}
					if (num == 3737199180U)
					{
						traitName == "Invincible";
						return;
					}
					if (num != 3747846801U)
					{
						return;
					}
					traitName == "ResistDamageLarge";
					return;
				}
				else if (num <= 3770987157U)
				{
					if (num == 3749088529U)
					{
						traitName == "StrongFists";
						return;
					}
					if (num != 3770987157U)
					{
						return;
					}
					if (!(traitName == "OweCops2"))
					{
						return;
					}
					for (int num11 = 0; num11 < this.gc.agentList.Count; num11++)
					{
						Agent agent11 = this.gc.agentList[num11];
						if (agent11.enforcer && agent11 != this.agent && agent11.relationships.GetRelCode(this.agent) == relStatus.Hostile && agent11.relationships.GetRelationship(this.agent).relHate <= 5f)
						{
							agent11.relationships.SetRelHate(this.agent, 0);
							agent11.relationships.SetRel(this.agent, "Neutral");
						}
					}
					return;
				}
				else if (num != 3785341371U)
				{
					if (num != 3786528084U)
					{
						return;
					}
					traitName == "MoreSkillPoints2";
					return;
				}
				else
				{
					if (!(traitName == "Paralyzed"))
					{
						return;
					}
					this.agent.FindSpeed();
					return;
				}
			}
			else if (num <= 4025943177U)
			{
				if (num <= 3912449505U)
				{
					if (num <= 3848648162U)
					{
						if (num == 3802937255U)
						{
							traitName == "InvisibleToHumans";
							return;
						}
						if (num == 3811774310U)
						{
							traitName == "SuperchargeHealth";
							return;
						}
						if (num != 3848648162U)
						{
							return;
						}
						if (!(traitName == "Suspicious"))
						{
							return;
						}
						for (int num12 = 0; num12 < this.gc.agentList.Count; num12++)
						{
							Agent agent12 = this.gc.agentList[num12];
							if ((agent12.agentName == "Shopkeeper" || agent12.agentName == "Bartender" || agent12.agentName == "OfficeDrone" || agent12.agentName == "Clerk" || (agent12.startingChunkRealDescription == "Mall" && agent12.ownerID != 0)) && agent12 != this.agent && agent12.relationships.GetRel(this.agent) == "Annoyed" && agent12.ownerID > 0)
							{
								agent12.relationships.SetRel(this.agent, "Neutral");
								agent12.relationships.SetStrikes(this.agent, 0);
							}
						}
						return;
					}
					else if (num <= 3870497944U)
					{
						if (num == 3863941978U)
						{
							traitName == "Pickpocket";
							return;
						}
						if (num != 3870497944U)
						{
							return;
						}
						traitName == "ResistDamageMed";
						return;
					}
					else
					{
						if (num == 3891505172U)
						{
							traitName == "ResistBullets";
							return;
						}
						if (num != 3912449505U)
						{
							return;
						}
						traitName == "FastMelee";
						return;
					}
				}
				else if (num <= 3968481224U)
				{
					if (num == 3921258641U)
					{
						traitName == "CantSpeakEnglish";
						return;
					}
					if (num == 3949191666U)
					{
						traitName == "MoreAmmoInDroppedWeapons";
						return;
					}
					if (num != 3968481224U)
					{
						return;
					}
					traitName == "StartWithFollowers2";
					return;
				}
				else if (num <= 3988885208U)
				{
					if (num != 3979546201U)
					{
						if (num != 3988885208U)
						{
							return;
						}
						if (!(traitName == "Slow"))
						{
							return;
						}
						this.agent.FindSpeed();
						this.agent.movement.SetPhysics(this.agent.movement.curPhysicsType);
						return;
					}
					else
					{
						if (!(traitName == "FastWhenHealthLow2"))
						{
							return;
						}
						this.agent.FindSpeed();
						return;
					}
				}
				else
				{
					if (num == 4023670603U)
					{
						traitName == "CanSpeakAllLanguages";
						return;
					}
					if (num != 4025943177U)
					{
						return;
					}
					traitName == "Tranquilized";
					return;
				}
			}
			else if (num <= 4111629937U)
			{
				if (num <= 4097851043U)
				{
					if (num == 4037658778U)
					{
						traitName == "ZombieSpirit";
						return;
					}
					if (num != 4058969020U)
					{
						if (num != 4097851043U)
						{
							return;
						}
						traitName == "NoCostJobs";
						return;
					}
					else
					{
						if (!(traitName == "TheLaw"))
						{
							return;
						}
						this.agent.enforcer = false;
						for (int num13 = 0; num13 < this.gc.agentList.Count; num13++)
						{
							Agent agent13 = this.gc.agentList[num13];
							if ((agent13.agentName == "Cop" || agent13.agentName == "Cop2") && agent13 != this.agent && agent13.relationships.GetRelCode(this.agent) != relStatus.Hostile)
							{
								agent13.relationships.SetRelHate(this.agent, 0);
								agent13.relationships.SetRel(this.agent, "Neutral");
							}
						}
						return;
					}
				}
				else if (num <= 4108025481U)
				{
					if (num == 4106592055U)
					{
						traitName == "MoreDamageWhenHealthLow";
						return;
					}
					if (num != 4108025481U)
					{
						return;
					}
					traitName == "RegenerateHealth";
					return;
				}
				else if (num != 4109944165U)
				{
					if (num != 4111629937U)
					{
						return;
					}
					if (!(traitName == "Dizzy"))
					{
						return;
					}
					this.agent.dizzy = false;
					if (this.agent.isPlayer > 0 && this.agent.localPlayer)
					{
						this.gc.playerControl.SetCantPressGameplayButtons("Dizzy", 0, this.agent.isPlayer - 1);
					}
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "");
					this.gc.tileInfo.DirtyWalls();
					this.agent.SetRunBackToPosition(true);
					if (this.agent.formerPossessor != null)
					{
						if (this.agent.movement.HasLOSObject360(this.agent.formerPossessor))
						{
							this.agent.SetJustHitByAgent(this.agent.formerPossessor);
							this.agent.attackCooldown = 2f;
						}
						this.agent.formerPossessor = null;
					}
					if (!this.gc.serverPlayer && this.agent.localPlayer)
					{
						this.agent.clientOutOfControl = false;
						return;
					}
				}
				else
				{
					if (!(traitName == "WerewolfEffect"))
					{
						return;
					}
					Debug.Log("Remove WerewolfEffect: " + this.agent.health.ToString());
					if (this.agent.health <= 0f)
					{
						if (!this.gc.serverPlayer)
						{
							if (this.agent.localPlayer)
							{
								this.WerewolfTransformBackStart(true);
							}
							this.agent.objectMult.SpecialAbility("WerewolfTransformBackStartDead", null);
							return;
						}
						if (this.agent.isPlayer == 0 || this.agent.localPlayer)
						{
							this.WerewolfTransformBackStart(true);
							this.agent.objectMult.SpecialAbility("WerewolfTransformBackDead", null);
							return;
						}
					}
					else
					{
						if (!this.gc.serverPlayer)
						{
							this.agent.objectMult.SpecialAbility("WerewolfTransformBackStart", null);
							return;
						}
						if (this.agent.isPlayer == 0 || this.agent.localPlayer)
						{
							this.WerewolfTransformBackStart(false);
							this.agent.objectMult.SpecialAbility("WerewolfTransformBack", null);
							return;
						}
					}
				}
			}
			else if (num <= 4233069625U)
			{
				if (num <= 4130490933U)
				{
					if (num != 4129270715U)
					{
						if (num != 4130490933U)
						{
							return;
						}
						traitName == "MeleeDestroysWalls";
						return;
					}
					else
					{
						if (!(traitName == "MindControlled"))
						{
							return;
						}
						if (this.agent.oma.secretShapeShifter || this.agent.shapeShifter)
						{
							this.agent.agentHitboxScript.GetColorFromString("Red", "Eyes");
						}
						else if (this.agent.agentName == "Custom")
						{
							this.agent.agentHitboxScript.GetColorFromString(this.agent.customCharacterData.eyesColorName, "Eyes");
						}
						else if (this.agent.zombified)
						{
							this.agent.agentHitboxScript.GetColorFromString("Yellow", "Eyes");
						}
						else
						{
							this.agent.agentHitboxScript.GetColorFromString(this.agent.customCharacterData.eyesColorName, "Eyes");
						}
						this.agent.objectSprite.agentColorDirty = true;
						this.agent.agentHitboxScript.MustRefresh();
						this.agent.agentHitboxScript.UpdateAnim();
						this.agent.relationships.StopMindControl();
						return;
					}
				}
				else
				{
					if (num == 4154428822U)
					{
						traitName == "HardToShoot2";
						return;
					}
					if (num != 4233069625U)
					{
						return;
					}
					if (!(traitName == "UpperCrusty"))
					{
						return;
					}
					this.agent.upperCrusty = false;
					return;
				}
			}
			else if (num <= 4264759645U)
			{
				if (num == 4254744335U)
				{
					traitName == "NoTechSkill";
					return;
				}
				if (num != 4264759645U)
				{
					return;
				}
				traitName == "ReloadWeaponsNewLevel";
				return;
			}
			else if (num != 4280068681U)
			{
				if (num != 4288931344U)
				{
					return;
				}
				traitName == "FollowersExtraHealth";
				return;
			}
			else
			{
				if (!(traitName == "DizzyB"))
				{
					return;
				}
				this.agent.dizzy = false;
				if (this.agent.isPlayer > 0 && this.agent.localPlayer)
				{
					this.gc.playerControl.SetCantPressGameplayButtons("DizzyB", 0, this.agent.isPlayer - 1);
				}
				this.gc.spawnerMain.SpawnStateIndicator(this.agent, "");
				this.gc.tileInfo.DirtyWalls();
				this.agent.SetRunBackToPosition(true);
				if (this.agent.formerPossessor != null)
				{
					if (this.agent.movement.HasLOSObject360(this.agent.formerPossessor))
					{
						this.agent.SetJustHitByAgent(this.agent.formerPossessor);
						this.agent.attackCooldown = 2f;
					}
					this.agent.formerPossessor = null;
				}
				if (!this.gc.serverPlayer && this.agent.localPlayer)
				{
					this.agent.clientOutOfControl = false;
					return;
				}
			}
		}
	}

	public bool hasTrait(string traitName)
	{
		if (this.TraitList != null)
		{
			for (int i = 0; i < this.TraitList.Count; i++)
			{
				if (this.TraitList[i].traitName == traitName)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool hasSpecialAbility(string specialAbilityName)
	{
		return this.agent.inventory.equippedSpecialAbility != null && this.agent.inventory.equippedSpecialAbility.invItemName == specialAbilityName;
	}

	public bool hasStatusEffect(string statusEffectName)
	{
		if (this.StatusEffectList != null)
		{
			for (int i = 0; i < this.StatusEffectList.Count; i++)
			{
				if (this.StatusEffectList[i].statusEffectName == statusEffectName)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void IdentifySyringe(string syringeContents)
	{
		if (this.agent.isPlayer != 0 && !this.agent.localPlayer && this.gc.serverPlayer)
		{
			this.agent.objectMult.CallRpcIdentifySyringe(syringeContents);
			return;
		}
		if (this.agent.isPlayer != 0)
		{
			this.gc.syringesIdentified.Add(syringeContents);
		}
	}

	public IEnumerator AddStatusEffectDelayed(string myStatusEffect, Agent myAgent)
	{
		yield return new WaitForSeconds(5f);
		if (!this.agent.fellInHole)
		{
			if (!this.agent.teleporting)
			{
				goto IL_00CC;
			}
		}
		while (this.agent.fellInHole || this.agent.teleporting)
		{
			yield return null;
		}
		yield return null;
		yield return null;
		IL_00CC:
		if (!this.agent.dead)
		{
			this.AddStatusEffectSpecial(myStatusEffect, myAgent, myAgent, false);
			if (this.agent.dontHate)
			{
				string rel = this.agent.relationships.GetRel(myAgent);
				if (rel == "Annoyed")
				{
					this.agent.relationships.SetRel(myAgent, "Neutral");
					this.agent.relationships.SetStrikes(myAgent, 0);
				}
				else if (rel == "Neutral")
				{
					this.agent.relationships.SetRel(myAgent, "Friendly");
					this.agent.relationships.SetStrikes(myAgent, 0);
				}
				else if (rel == "Friendly")
				{
					this.agent.relationships.SetRel(myAgent, "Loyal");
					this.agent.relationships.SetStrikes(myAgent, 0);
				}
				else if (rel == "Loyal")
				{
					this.agent.relationships.SetRel(myAgent, "Aligned");
					this.agent.relationships.SetStrikes(myAgent, 0);
				}
			}
			myAgent.statusEffects.IdentifySyringe(myStatusEffect);
		}
		yield break;
	}

	public string AddStatusEffectSpecial(string effect, Agent damagerAgent, Agent causingAgent, bool shooting)
	{
		string text = effect;
		if (!this.agent.dead)
		{
			if (effect == "Acid" && (!this.hasStatusEffect("Acid") || shooting))
			{
				if (!this.hasStatusEffect("Acid"))
				{
					this.agent.statusEffects.AddStatusEffect("Acid");
				}
				if (!shooting)
				{
					this.agent.hasSecretKiller = true;
				}
				this.agent.lastHitByAgent = causingAgent;
				this.agent.justHitByAgent2 = causingAgent;
				if (!this.agent.preventStatusEffects && !this.hasStatusEffect("BlockDebuffs"))
				{
					this.agent.deathMethod = "Acid";
					if (causingAgent != null)
					{
						if (causingAgent == this.agent)
						{
							this.agent.deathKiller = "Playerr";
						}
						else
						{
							this.agent.deathKiller = causingAgent.agentName;
						}
					}
					if (this.gc.challenges.Contains("LowHealth"))
					{
						this.agent.statusEffects.ChangeHealth(-10f);
					}
					else
					{
						this.agent.statusEffects.ChangeHealth(-20f);
					}
					if (damagerAgent != this.agent && damagerAgent != null && (!shooting || !damagerAgent.invisible))
					{
						this.agent.relationships.AddRelHate(damagerAgent, 5);
					}
				}
			}
			else if (effect == "Electrocuted")
			{
				this.agent.lastHitByAgent = causingAgent;
				if ((this.agent.underWater || this.gc.tileInfo.GetTileData(this.agent.tr.position).spillWater) && !this.hasStatusEffect("BlockDebuffs"))
				{
					this.agent.deathMethod = "Electrocuted";
					if (this.agent.lastHitByAgent != null)
					{
						this.agent.justHitByAgent2 = this.agent.lastHitByAgent;
						this.agent.deathKiller = this.agent.lastHitByAgent.agentName;
						if (this.gc.serverPlayer)
						{
							if (this.agent.lastHitByAgent.localPlayer && this.agent.lastHitByAgent.isPlayer != 0)
							{
								this.gc.unlocks.DoUnlockEarly("ElectrocuteInWater", "Extra");
							}
							else if (this.gc.multiplayerMode && this.agent.lastHitByAgent.isPlayer != 0)
							{
								this.agent.lastHitByAgent.objectMult.CallRpcUnlockEarly("ElectrocuteInWater", "Extra");
							}
						}
					}
					if (this.agent.underWater)
					{
						if (this.gc.challenges.Contains("LowHealth"))
						{
							this.agent.statusEffects.ChangeHealth(-15f);
						}
						else
						{
							this.agent.statusEffects.ChangeHealth(-30f);
						}
					}
					else if (this.gc.challenges.Contains("LowHealth"))
					{
						this.agent.statusEffects.ChangeHealth(-10f);
					}
					else
					{
						this.agent.statusEffects.ChangeHealth(-20f);
					}
				}
				if (!this.hasStatusEffect("Electrocuted"))
				{
					this.agent.statusEffects.AddStatusEffect("Electrocuted");
				}
			}
			else if (effect == "Cyanide" && (!this.hasStatusEffect("Cyanide") || shooting))
			{
				if (!this.hasStatusEffect("Cyanide"))
				{
					this.agent.statusEffects.AddStatusEffect("Cyanide");
				}
				if (!shooting)
				{
					this.agent.hasSecretKiller = true;
				}
				this.agent.lastHitByAgent = causingAgent;
				this.agent.justHitByAgent2 = causingAgent;
				if (!this.agent.preventStatusEffects && !this.hasStatusEffect("BlockDebuffs"))
				{
					this.agent.deathMethod = "Cyanide";
					if (causingAgent != null)
					{
						this.agent.deathKiller = causingAgent.agentName;
					}
					this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 1f, null, null, this.agent);
					this.agent.statusEffects.ChangeHealth(-200f);
					if (damagerAgent != this.agent && damagerAgent != null && (!shooting || !damagerAgent.invisible))
					{
						this.agent.relationships.AddRelHate(damagerAgent, 5);
					}
				}
			}
			else if (effect == "Nicotine" && (!this.hasStatusEffect("Nicotine") || shooting))
			{
				if (!this.hasStatusEffect("Nicotine"))
				{
					this.agent.statusEffects.AddStatusEffect("Nicotine");
				}
				if (!shooting)
				{
					this.agent.hasSecretKiller = true;
				}
				this.agent.lastHitByAgent = causingAgent;
				this.agent.justHitByAgent2 = causingAgent;
				if (!this.agent.preventStatusEffects && !this.hasStatusEffect("BlockDebuffs"))
				{
					this.agent.deathMethod = "Nicotine";
					if (causingAgent != null)
					{
						this.agent.deathKiller = causingAgent.agentName;
					}
					this.agent.statusEffects.ChangeHealth(-5f);
					if (damagerAgent != this.agent && damagerAgent != null && (!shooting || !damagerAgent.invisible))
					{
						this.agent.relationships.AddRelHate(damagerAgent, 5);
					}
				}
			}
			else if (effect == "Mystery")
			{
				text = this.agent.statusEffects.GiveRandomStatusEffect(damagerAgent, causingAgent);
			}
			else if (damagerAgent != this.agent && damagerAgent != null)
			{
				if (!shooting || !damagerAgent.invisible)
				{
					this.agent.statusEffects.AddStatusEffect(effect, damagerAgent, causingAgent);
				}
				else
				{
					this.agent.statusEffects.AddStatusEffect(effect, damagerAgent, causingAgent, 1);
				}
			}
			else
			{
				this.agent.statusEffects.AddStatusEffect(effect, damagerAgent, causingAgent, 1);
			}
		}
		return text;
	}

	public void ApplyNiceSmelling()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent != this.agent && (agent.relationships.GetRel(this.agent) == "Neutral" || agent.relationships.GetRel(this.agent) == "Annoyed") && !agent.inhuman && !agent.mechEmpty && (agent.oma.modProtectsProperty != 1 || agent.dontLeavePost))
			{
				agent.relationships.SetRel(this.agent, "Friendly");
				agent.relationships.SetStrikes(this.agent, 0);
				agent.relationships.GetRelationship(this.agent).didCologne = true;
				if (agent.agentName == "Bouncer")
				{
					for (int j = 0; j < this.agent.gc.agentList.Count; j++)
					{
						Agent agent2 = this.agent.gc.agentList[j];
						if ((agent2.isPlayer > 0 || agent2.employer != null) && agent != agent2 && this.agent != agent2 && (agent.relationships.GetRel(agent2) == "Neutral" || agent.relationships.GetRel(agent2) == "Annoyed"))
						{
							agent.relationships.SetStrikes(agent2, 0);
							agent.relationships.SetRel(agent2, "Friendly");
							if (agent2.relationships.GetRel(agent) == "Neutral" || agent2.relationships.GetRel(agent) == "Annoyed")
							{
								agent2.relationships.SetStrikes(agent, 0);
								agent2.relationships.SetRel(agent, "Friendly");
							}
						}
					}
				}
			}
		}
	}

	public IEnumerator BecomeGiant()
	{
		if (this.agent.hoistingObject != null)
		{
			this.agent.hoistingObject.tr.position = this.agent.tr.position;
			if (this.gc.serverPlayer)
			{
				this.agent.hoistingObject.DestroyMe();
			}
			else
			{
				this.agent.objectMult.CallCmdDestroyHoistingObject(this.agent.hoistingObject.objectNetID, false);
			}
			this.agent.hoistingObject = null;
			this.agent.isHoisting = false;
			this.agent.inventory.EquipWeapon(this.agent.inventory.lastEquippedWeapon, false);
		}
		if (this.agent.oma.hidden)
		{
			this.BecomeNotHidden();
		}
		if (this.agent.agentName == "MechFilled")
		{
			this.PressedSpecialAbility();
		}
		this.agent.shrunk = false;
		this.agent.wallDestroyDetector.EnableIfPossible();
		this.gc.audioHandler.Play(this.agent, "AgentGiant");
		float growthMax = 3f;
		Transform spriteTr = this.agent.agentSpriteTransform;
		Vector3 localPosition = this.agent.depthMask.transform.localPosition;
		this.agent.depthMask.transform.localPosition = new Vector3(localPosition.x, -1.44f, localPosition.z);
		if (!this.agent.underWater)
		{
			foreach (tk2dSprite tk2dSprite in this.agent.objectSprite.agentHitbox.agentSpriteList)
			{
				tk2dSprite.gameObject.layer = 5;
			}
			this.agent.melee.arm1Sprite.gameObject.layer = 5;
			this.agent.melee.arm2Sprite.gameObject.layer = 5;
			this.agent.melee.meleeSprite.gameObject.layer = 5;
			this.agent.gun.arm1Sprite.gameObject.layer = 5;
			this.agent.gun.arm2Sprite.gameObject.layer = 5;
			this.agent.gun.gunSprite.gameObject.layer = 5;
			this.agent.melee.meleeHitbox.gameObject.layer = 23;
		}
		Vector3 originalSize = spriteTr.localScale;
		Vector3 newSize = new Vector3(growthMax, growthMax, 1f);
		float elapsedTime = 0f;
		float totalTime = 0.3f;
		do
		{
			spriteTr.localScale = Vector3.Lerp(originalSize, newSize, elapsedTime / totalTime);
			if (Time.timeScale != 0f)
			{
				elapsedTime += Time.deltaTime;
			}
			this.agent.agentCollider.radius = 0.24f + Mathf.Abs(1f - spriteTr.localScale.x) * 0.12f;
			yield return null;
		}
		while (elapsedTime < totalTime && this.hasStatusEffect("Giant"));
		if (this.hasStatusEffect("Giant"))
		{
			spriteTr.localScale = new Vector3(growthMax, growthMax, spriteTr.localScale.z);
			this.agent.agentCollider.radius = 0.48f;
			this.agent.wallDestroyDetector.circleCollider.radius = 0.64f;
			this.agent.wallDestroyDetector.EnableIfPossible();
		}
		yield break;
	}

	public void BecomeGiantLight()
	{
		this.agent.wallDestroyDetector.EnableIfPossible();
		Transform agentSpriteTransform = this.agent.agentSpriteTransform;
		Vector3 localPosition = this.agent.depthMask.transform.localPosition;
		this.agent.depthMask.transform.localPosition = new Vector3(localPosition.x, -1.44f, localPosition.z);
		if (!this.agent.underWater)
		{
			foreach (tk2dSprite tk2dSprite in this.agent.objectSprite.agentHitbox.agentSpriteList)
			{
				tk2dSprite.gameObject.layer = 5;
			}
			this.agent.melee.arm1Sprite.gameObject.layer = 5;
			this.agent.melee.arm2Sprite.gameObject.layer = 5;
			this.agent.melee.meleeSprite.gameObject.layer = 5;
			this.agent.gun.arm1Sprite.gameObject.layer = 5;
			this.agent.gun.arm2Sprite.gameObject.layer = 5;
			this.agent.gun.gunSprite.gameObject.layer = 5;
			this.agent.melee.meleeHitbox.gameObject.layer = 23;
		}
	}

	public IEnumerator BecomeShrunk()
	{
		if (this.agent.hoistingObject != null)
		{
			this.agent.hoistingObject.tr.position = this.agent.tr.position;
			if (this.gc.serverPlayer)
			{
				this.agent.hoistingObject.DestroyMe();
			}
			else
			{
				this.agent.objectMult.CallCmdDestroyHoistingObject(this.agent.hoistingObject.objectNetID, false);
			}
			this.agent.hoistingObject = null;
			this.agent.isHoisting = false;
			this.agent.inventory.EquipWeapon(this.agent.inventory.lastEquippedWeapon, false);
		}
		if (this.agent.oma.hidden)
		{
			this.BecomeNotHidden();
		}
		if (this.agent.agentName == "MechFilled")
		{
			this.PressedSpecialAbility();
		}
		this.gc.audioHandler.Play(this.agent, "AgentShrink");
		this.agent.shrunk = true;
		float growthMax = 0.333333f;
		Transform spriteTr = this.agent.agentSpriteTransform;
		Vector3 originalSize = spriteTr.localScale;
		Vector3 newSize = new Vector3(growthMax, growthMax, 1f);
		float elapsedTime = 0f;
		float totalTime = 0.3f;
		do
		{
			spriteTr.localScale = Vector3.Lerp(originalSize, newSize, elapsedTime / totalTime);
			if (Time.timeScale != 0f)
			{
				elapsedTime += Time.deltaTime;
			}
			yield return null;
		}
		while (elapsedTime < totalTime && this.hasStatusEffect("Shrunk"));
		if (this.hasStatusEffect("Shrunk"))
		{
			spriteTr.localScale = new Vector3(growthMax, growthMax, spriteTr.localScale.z);
		}
		yield break;
	}

	public IEnumerator BecomeNormal()
	{
		this.agent.shrunk = false;
		float growthMax = 1f;
		Transform spriteTr = this.agent.agentSpriteTransform;
		Vector3 originalSize = spriteTr.localScale;
		Vector3 newSize = Vector3.one;
		float elapsedTime = 0f;
		float totalTime = 0.3f;
		float radiusSize = 0.24f;
		float circleColliderRadiusSize = 0.96f;
		if (this.agent.oma.hidden)
		{
			this.BecomeNotHidden();
		}
		if (this.hasTrait("Diminutive"))
		{
			growthMax = 0.666666f;
			newSize = new Vector3(0.666666f, 0.666666f, 1f);
		}
		if (spriteTr.localScale.x > 1f)
		{
			do
			{
				spriteTr.localScale = Vector3.Lerp(originalSize, newSize, elapsedTime / totalTime);
				if (Time.timeScale != 0f)
				{
					elapsedTime += Time.deltaTime;
				}
				if (spriteTr.localScale.x > 1f)
				{
					this.agent.agentCollider.radius = radiusSize + Mathf.Abs(1f - spriteTr.localScale.x) * 0.12f;
				}
				else
				{
					this.agent.agentCollider.radius = radiusSize - Mathf.Abs(1f - spriteTr.localScale.x) * 0.12f;
				}
				yield return null;
			}
			while (elapsedTime < totalTime && !this.hasStatusEffect("Giant"));
			if (!this.hasStatusEffect("Giant"))
			{
				spriteTr.localScale = new Vector3(growthMax, growthMax, spriteTr.localScale.z);
				this.agent.agentCollider.radius = radiusSize;
				this.agent.wallDestroyDetector.circleCollider.radius = circleColliderRadiusSize;
				if (this.agent.chargingForward)
				{
					this.agent.wallDestroyDetector.circleCollider.radius = radiusSize;
				}
				Vector3 localPosition = this.agent.depthMask.transform.localPosition;
				this.agent.depthMask.transform.localPosition = new Vector3(localPosition.x, -0.82f, localPosition.z);
			}
		}
		else
		{
			do
			{
				spriteTr.localScale = Vector3.Lerp(originalSize, newSize, elapsedTime / totalTime);
				if (Time.timeScale != 0f)
				{
					elapsedTime += Time.deltaTime;
				}
				if (spriteTr.localScale.x > 1f)
				{
					this.agent.agentCollider.radius = radiusSize + Mathf.Abs(1f - spriteTr.localScale.x) * 0.12f;
				}
				else
				{
					this.agent.agentCollider.radius = radiusSize - Mathf.Abs(1f - spriteTr.localScale.x) * 0.12f;
				}
				yield return null;
			}
			while (elapsedTime < totalTime && !this.hasStatusEffect("Shrunk"));
			if (!this.hasStatusEffect("Shrunk"))
			{
				spriteTr.localScale = new Vector3(growthMax, growthMax, spriteTr.localScale.z);
				this.agent.agentCollider.radius = radiusSize;
				this.agent.wallDestroyDetector.circleCollider.radius = circleColliderRadiusSize;
				if (this.agent.chargingForward)
				{
					this.agent.wallDestroyDetector.circleCollider.radius = radiusSize;
				}
			}
		}
		foreach (tk2dSprite tk2dSprite in this.agent.objectSprite.agentHitbox.agentSpriteList)
		{
			tk2dSprite.gameObject.layer = 25;
		}
		this.agent.melee.arm1Sprite.gameObject.layer = 25;
		this.agent.melee.arm2Sprite.gameObject.layer = 25;
		this.agent.melee.meleeSprite.gameObject.layer = 25;
		this.agent.gun.arm1Sprite.gameObject.layer = 25;
		this.agent.gun.arm2Sprite.gameObject.layer = 25;
		this.agent.gun.gunSprite.gameObject.layer = 25;
		this.agent.melee.meleeHitbox.gameObject.layer = 23;
		this.agent.wallDestroyDetector.DisableIfPossible();
		base.StartCoroutine(this.agent.wallDestroyDetector.RevertWallDestroyDetector(false));
		yield break;
	}

	public void EnterBox()
	{
		if (!this.agent.underBox)
		{
			this.agent.objectMult.EnterBox();
			this.agent.underBox = true;
			this.agent.agentHitboxScript.attachmentImage.gameObject.SetActive(true);
			this.agent.agentHitboxScript.attachmentImage.SetSprite(this.agent.agentHitboxScript.attachmentImage.GetSpriteIdByName("CardboardBox"));
			this.agent.agentHitboxScript.attachmentImage.transform.localPosition = new Vector3(0f, -0.08f, 0f);
			if (this.hasTrait("Diminutive"))
			{
				this.agent.agentHitboxScript.attachmentImage.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
			}
			else
			{
				this.agent.agentHitboxScript.attachmentImage.transform.localScale = Vector3.one;
			}
			if (this.agent.gun.visibleGun != null)
			{
				this.agent.gun.HideGun();
			}
			for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
			{
				Agent agent = this.gc.activeBrainAgentList[i];
				if (agent != this.agent)
				{
					Relationship relationship = agent.relationships.GetRelationship(this.agent);
					if (relationship.HasLOS("") && (relationship.relType == "Hateful" || (relationship.relType == "Annoyed" && agent.mostRecentGoal == "Follow")))
					{
						relationship.sawUnderBox = true;
					}
				}
			}
		}
	}

	public void ExitBox(bool destroyBox)
	{
		if (this.agent.oma.hidden)
		{
			this.BecomeNotHidden();
		}
		if (this.agent.underBox || this.justTempExitedBox)
		{
			this.agent.objectMult.ExitBox();
			this.agent.underBox = false;
			this.agent.agentHitboxScript.attachmentImage.gameObject.SetActive(false);
			if (destroyBox)
			{
				this.agent.inventory.SubtractFromItemCount(this.agent.inventory.FindItem("CardboardBox"), 1);
			}
			base.StartCoroutine(this.ExitBox2());
		}
	}

	public void RemoveInvisibleLimited()
	{
		if (this.agent.invisible)
		{
			this.RemoveStatusEffect("InvisibleLimited");
		}
	}

	private IEnumerator ExitBox2()
	{
		this.justExitedBox = true;
		yield return new WaitForSeconds(0.1f);
		this.justExitedBox = false;
		yield break;
	}

	public void TempExitBox()
	{
		if (this.agent.underBox)
		{
			base.StartCoroutine(this.TempExitBox2());
		}
	}

	private IEnumerator TempExitBox2()
	{
		this.agent.underBox = false;
		this.justTempExitedBox = true;
		yield return new WaitForSeconds(0.1f);
		if (!this.justExitedBox)
		{
			this.agent.underBox = true;
		}
		this.justTempExitedBox = false;
		yield break;
	}

	public void RechargeRechargeable()
	{
		if (this.agent.statusEffects.hasTrait("Rechargeable") || this.agent.statusEffects.hasTrait("Rechargeable2"))
		{
			this.agent.statusEffects.AddStatusEffect("ChargeLevel4", true, true);
		}
		if (this.agent.electronic)
		{
			if (this.agent.statusEffects.hasTrait("MoreHealthFromPowerSap") || (this.agent.agentName == "RobotPlayer" && this.agent.oma.superSpecialAbility))
			{
				this.agent.statusEffects.ChangeHealth(40f);
				return;
			}
			this.agent.statusEffects.ChangeHealth(25f);
		}
	}

	public void CantDoAnything(string cantPressButtonsType)
	{
		this.agent.movement.StopChargingForward();
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			bool flag = false;
			if (this.agent.mainGUI.openedQuestSheet)
			{
				flag = true;
				this.agent.mainGUI.openedQuestSheet = false;
			}
			this.agent.mainGUI.HideEverything();
			if (flag)
			{
				this.agent.mainGUI.openedQuestSheet = true;
			}
			this.agent.worldSpaceGUI.HideEverything();
			this.agent.mainGUI.invInterface.HideTarget();
			this.gc.playerControl.SetCantPressGameplayButtons(cantPressButtonsType, 1, this.agent.isPlayer - 1);
		}
		if (!this.agent.dead && (this.agent.isPlayer == 0 || this.agent.outOfControl))
		{
			this.agent.pathing = 0;
			this.agent.movement.PathStop();
			Goal goal = null;
			if (this.agent.brain.Goals.Count > 0)
			{
				goal = this.agent.brain.Goals[0];
				this.agent.brain.Goals[0].Terminate();
			}
			this.agent.brainUpdate.slowAIWait = 0;
			if (this.gc.serverPlayer)
			{
				if (this.agent.brain.Goals.Count > 0)
				{
					this.agent.brain.RemoveAllSubgoals(this.agent.brain.Goals[0]);
				}
				if (this.agent.brain.Goals.Count > 0 && this.agent.brain.Goals[0] != goal)
				{
					this.agent.brain.Goals[0].Terminate();
				}
				this.agent.brain.Goals.Clear();
				if (this.agent.stateIndicator != null && this.agent.stateIndicator.curAnim == "Sleep")
				{
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
				}
			}
			this.agent.inCombat = false;
			this.agent.inFleeCombat = false;
		}
		if (this.agent.isPlayer != 0 && this.agent.localPlayer)
		{
			this.agent.mainGUI.invInterface.PutDraggedItemBack();
		}
		if (this.agent.gun.visibleGun != null)
		{
			this.agent.gun.HideGun();
		}
	}

	public void StartInvisibleLimited()
	{
		bool flag = true;
		for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
		{
			Agent agent = this.gc.activeBrainAgentList[i];
			if (agent != this.agent && !agent.dead && !agent.objectAgent)
			{
				Relationship relationship = agent.relationships.GetRelationship(this.agent);
				if (Vector2.Distance(agent.curPosition, this.agent.curPosition) <= agent.LOSRange / this.agent.hardToSeeFromDistance && relationship.relType != "Aligned" && relationship.relType != "Loyal" && agent.employer != this.agent && !agent.oma.hidden && agent.movement.HasLOSAgent(this.agent))
				{
					flag = false;
					string[] array = new string[16];
					array[0] = "Can't Go Invisible: ";
					int num = 1;
					Agent agent2 = agent;
					array[num] = ((agent2 != null) ? agent2.ToString() : null);
					array[2] = " - ";
					array[3] = relationship.HasLOS("").ToString();
					array[4] = " - ";
					array[5] = relationship.relType;
					array[6] = " - ";
					int num2 = 7;
					Agent employer = agent.employer;
					array[num2] = ((employer != null) ? employer.ToString() : null);
					array[8] = " - ";
					array[9] = relationship.checkedLOS.ToString();
					array[10] = " - ";
					array[11] = relationship.hasLOS.ToString();
					array[12] = " - ";
					array[13] = relationship.hasLOS360.ToString();
					array[14] = " - ";
					array[15] = agent.brain.active.ToString();
					Debug.Log(string.Concat(array));
					if (this.agent.localPlayer || this.agent.isPlayer == 0)
					{
						this.CantGoInvisible();
						break;
					}
					this.agent.objectMult.SpecialAbility("CantGoInvisible", null);
					break;
				}
			}
		}
		if (flag)
		{
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				if (this.gc.objectRealList[j].objectName == "SecurityCam")
				{
					SecurityCam securityCam = (SecurityCam)this.gc.objectRealList[j];
					if (securityCam.agentsInView.Contains(this.agent) && !securityCam.destroyed && securityCam.functional)
					{
						flag = false;
						string text = "Can't Go Invisible 2: ";
						SecurityCam securityCam2 = securityCam;
						Debug.Log(text + ((securityCam2 != null) ? securityCam2.ToString() : null) + " - " + securityCam.functional.ToString());
						if (this.agent.localPlayer || this.agent.isPlayer == 0)
						{
							this.CantGoInvisible();
							break;
						}
						this.agent.objectMult.SpecialAbility("CantGoInvisible", null);
						break;
					}
				}
			}
		}
		if (flag)
		{
			if (this.agent.localPlayer || this.agent.isPlayer == 0)
			{
				this.CanGoInvisible();
				return;
			}
			this.agent.objectMult.SpecialAbility("CanGoInvisible", null);
		}
	}

	public void CantGoInvisible()
	{
		if (this.agent.localPlayer || this.agent.isPlayer == 0)
		{
			if (this.agent.localPlayer)
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
			}
			this.agent.SayDialogue("CantGoInvisible");
		}
	}

	public void CanGoInvisible()
	{
		if (this.agent.localPlayer || this.agent.isPlayer == 0)
		{
			this.AddStatusEffect("InvisibleLimited", true, true);
			this.agent.inventory.equippedSpecialAbility.invItemCount = 15;
			if (this.agent.localPlayer)
			{
				this.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
			}
		}
	}

	public void StartArrest(Agent chosenAgent)
	{
		chosenAgent.StopInteraction(true);
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.agent.objectMult.SpecialAbility("StartArrest", chosenAgent);
		}
		chosenAgent.interactingAgent = this.agent;
		chosenAgent.someoneInteracting = true;
		this.agent.interactionHelper.interactionObject = chosenAgent.go;
		if (this.agent.localPlayer)
		{
			this.agent.worldSpaceGUI.ShowObjectNameDisplay();
			this.agent.worldSpaceGUI.objectNameDisplayText.text = chosenAgent.agentRealName;
			this.agent.StartCoroutine(chosenAgent.Operating(this.agent, null, 2f, true, "Arresting"));
		}
		if (this.gc.multiplayerMode)
		{
			this.agent.interactionHelper.boxCollider2D.size = new Vector2(1.7f, 1.7f);
		}
		if (!this.agent.invisible)
		{
			chosenAgent.relationships.SetRel(this.agent, "Hateful");
			chosenAgent.relationships.SetRelHate(this.agent, 15);
		}
		this.agent.SetArrestingAgent(chosenAgent);
		chosenAgent.SetGettingArrestedByAgent(this.agent);
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
		chosenAgent.pathing = 0;
		chosenAgent.movement.PathStop();
		chosenAgent.rb.velocity = Vector2.zero;
		chosenAgent.agentHitboxScript.MustRefresh();
		chosenAgent.sleeping = false;
		chosenAgent.oma.sittingDir = 0;
		chosenAgent.cantSleep = true;
		chosenAgent.agentHitboxScript.UpdateAnim();
	}

	public IEnumerator Arrest()
	{
		int myTime = 0;
		do
		{
			if (myTime == 0 && this.agent.arrestingAgent != null)
			{
				this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 1f, this.agent.arrestingAgent, "Normal", this.agent.arrestingAgent);
				myTime = 5;
			}
			int num = myTime;
			myTime = num - 1;
			if (this.agent.arrestingAgent != null)
			{
				if (!this.agent.invisible)
				{
					this.agent.arrestingAgent.relationships.SetRel(this.agent, "Hateful");
					this.agent.arrestingAgent.relationships.SetRelHate(this.agent, 15);
				}
				yield return new WaitForSeconds(0.1f);
			}
		}
		while (this.agent.arrestingAgent != null);
		yield break;
	}

	public void StartEnslave(Agent chosenAgent)
	{
		chosenAgent.StopInteraction(true);
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.agent.objectMult.SpecialAbility("StartEnslave", chosenAgent);
		}
		chosenAgent.interactingAgent = this.agent;
		chosenAgent.someoneInteracting = true;
		this.agent.interactionHelper.interactionObject = chosenAgent.go;
		if (this.agent.localPlayer)
		{
			this.agent.worldSpaceGUI.ShowObjectNameDisplay();
			this.agent.worldSpaceGUI.objectNameDisplayText.text = chosenAgent.agentRealName;
			this.agent.StartCoroutine(chosenAgent.Operating(this.agent, null, 2f, true, "Enslaving"));
		}
		if (this.gc.multiplayerMode)
		{
			this.agent.interactionHelper.boxCollider2D.size = new Vector2(1.7f, 1.7f);
		}
		if (!this.agent.invisible)
		{
			chosenAgent.relationships.SetRel(this.agent, "Hateful");
			chosenAgent.relationships.SetRelHate(this.agent, 15);
		}
		this.agent.SetArrestingAgent(chosenAgent);
		chosenAgent.SetGettingArrestedByAgent(this.agent);
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
		chosenAgent.pathing = 0;
		chosenAgent.movement.PathStop();
		chosenAgent.agentHitboxScript.MustRefresh();
		chosenAgent.sleeping = false;
		chosenAgent.oma.sittingDir = 0;
		chosenAgent.cantSleep = true;
		if (this.gc.serverPlayer)
		{
			chosenAgent.statusEffects.RemoveStatusEffect("Electrocuted");
		}
		chosenAgent.agentHitboxScript.UpdateAnim();
	}

	public IEnumerator Enslave()
	{
		int myTime = 0;
		do
		{
			if (myTime == 0 && this.agent.arrestingAgent != null)
			{
				this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 1f, this.agent.arrestingAgent, "Normal", this.agent.arrestingAgent);
				myTime = 5;
			}
			int num = myTime;
			myTime = num - 1;
			if (this.agent.arrestingAgent != null)
			{
				if (!this.agent.invisible)
				{
					this.agent.arrestingAgent.relationships.SetRel(this.agent, "Hateful");
					this.agent.arrestingAgent.relationships.SetRelHate(this.agent, 15);
				}
				yield return new WaitForSeconds(0.1f);
			}
		}
		while (this.agent.arrestingAgent != null);
		yield break;
	}

	public void StartBiting(Agent chosenAgent)
	{
		chosenAgent.StopInteraction(true);
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.agent.objectMult.SpecialAbility("StartBiting", chosenAgent);
		}
		this.agent.SetBitingAgent(chosenAgent);
		chosenAgent.lastHitByAgent = this.agent;
		chosenAgent.justHitByAgent2 = this.agent;
		chosenAgent.deathMethod = "Bite";
		chosenAgent.deathKiller = this.agent.agentName;
		chosenAgent.SetGettingBitByAgent(this.agent);
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
		this.agent.gun.HideGun();
		chosenAgent.rb.velocity = Vector2.zero;
		if (!this.agent.localPlayer)
		{
			this.gc.audioHandler.Play(this.agent, "Bite");
		}
	}

	public void StopBitingLocal(Agent myBitingAgent)
	{
		if (myBitingAgent.isPlayer > 0)
		{
			if (myBitingAgent.localPlayer)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("Bite", 0, myBitingAgent.isPlayer - 1);
			}
			else
			{
				myBitingAgent.objectMult.CallRpcCantPressGameplayButtons(false, "Bite");
			}
		}
		if (!myBitingAgent.dead)
		{
			myBitingAgent.SetJustHitByAgent(this.agent);
		}
		if (!myBitingAgent.dead)
		{
			myBitingAgent.statusEffects.AddStatusEffect("Dizzy");
		}
		this.StopBiting(myBitingAgent);
		if (myBitingAgent != null)
		{
			myBitingAgent.agentHitboxScript.MustRefresh();
			myBitingAgent.agentHitboxScript.UpdateAnim();
		}
	}

	public void StopBiting(Agent chosenAgent)
	{
		if (this.agent.localPlayer)
		{
			if (this.biteCannibalizeCancelCheckCoroutine != null)
			{
				base.StopCoroutine(this.biteCannibalizeCancelCheckCoroutine);
				this.biteCannibalizeCancelCheckCoroutine = null;
			}
			this.agent.isOperating = false;
		}
		this.biteCoroutine = null;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.agent.objectMult.SpecialAbility("StopBiting", chosenAgent);
		}
		if (this.agent.health >= this.agent.healthMax && this.agent.isPlayer != 0 && !this.agent.oma.superSpecialAbility && !this.hasTrait("BiteFullHealth"))
		{
			this.agent.SayDialogue("FullOfBlood");
		}
		if (this.agent.bitingAgent != null)
		{
			this.agent.bitingAgent.SetGettingBitByAgent(null);
			this.agent.SetBitingAgent(null);
		}
		else
		{
			chosenAgent.SetGettingBitByAgent(null);
		}
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
	}

	private IEnumerator BiteCannibalizeCancelCheck(Agent myBitingAgent, int biteType)
	{
		int numTicks = 0;
		float timeBiting = 0f;
		this.agent.isOperating = true;
		for (;;)
		{
			yield return null;
			if (timeBiting > 0.2f && numTicks > 2 && (this.gc.playerControl.keyCheck(buttonType.Cancel, this.agent) || this.gc.playerControl.keyCheck(buttonType.SpecialAbility, this.agent) || this.gc.playerControl.keyCheck(buttonType.Attack, this.agent)))
			{
				if (biteType == 0)
				{
					if (this.biteCoroutine != null)
					{
						base.StopCoroutine(this.biteCoroutine);
					}
					this.StopBitingLocal(myBitingAgent);
				}
				else if (biteType == 1)
				{
					if (this.cannibalizeCoroutine != null)
					{
						base.StopCoroutine(this.cannibalizeCoroutine);
					}
					this.StopCannibalizing(myBitingAgent, false);
				}
			}
			timeBiting += Time.deltaTime;
			int num = numTicks;
			numTicks = num + 1;
		}
		yield break;
	}

	public IEnumerator Bite(Agent chosenAgent)
	{
		if (this.agent.localPlayer)
		{
			this.biteCannibalizeCancelCheckCoroutine = base.StartCoroutine(this.BiteCannibalizeCancelCheck(chosenAgent, 0));
		}
		this.agent.SetBitingAgent(chosenAgent);
		relStatus relCode = chosenAgent.relationships.GetRelCode(this.agent);
		if (!this.agent.invisible && relCode != relStatus.Aligned && relCode != relStatus.Loyal && relCode != relStatus.Submissive)
		{
			chosenAgent.relationships.SetRel(this.agent, "Hateful");
			chosenAgent.relationships.SetRelHate(this.agent, 15);
		}
		chosenAgent.SetGettingBitByAgent(this.agent);
		Agent myBitingAgent = this.agent.bitingAgent;
		Vector3 agentPosition = Vector3.zero;
		Vector3 myBitingAgentPosition = Vector3.zero;
		int myTime = 0;
		bool foundPositions = false;
		float maxDist = 0.64f;
		if ((this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer) || !this.gc.serverPlayer)
		{
			maxDist = 1.28f;
		}
		int numBites = 0;
		int npcBiteLimit = 6;
		try
		{
			myBitingAgent.agentHitboxScript.MustRefresh();
			myBitingAgent.agentHitboxScript.UpdateAnim();
			myBitingAgent.pathing = 0;
			myBitingAgent.movement.PathStop();
			if (myBitingAgent.isPlayer > 0)
			{
				if (myBitingAgent.localPlayer)
				{
					myBitingAgent.mainGUI.HideEverything();
					myBitingAgent.worldSpaceGUI.HideEverything();
					myBitingAgent.mainGUI.invInterface.HideTarget();
					this.gc.playerControl.SetCantPressGameplayButtons("Bite", 1, myBitingAgent.isPlayer - 1);
				}
				else
				{
					myBitingAgent.objectMult.CallRpcCantPressGameplayButtons(true, "Bite");
				}
			}
			if (myBitingAgent.isPlayer == 0)
			{
				npcBiteLimit = 8;
			}
			myBitingAgent.SetBitingAgent(null);
		}
		catch
		{
			if (this.agent.isPlayer == 0)
			{
				string text = "Error in NPC Bite 1: ";
				Agent agent = this.agent;
				Debug.LogError(text + ((agent != null) ? agent.ToString() : null));
				if (this.agent.defaultGoalCode == goalType.Bite)
				{
					this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
				}
			}
		}
		for (;;)
		{
			int num;
			try
			{
				if (myTime == 0 && this.agent.bitingAgent == myBitingAgent && ((Vector2.Distance(this.agent.tr.position, agentPosition) < maxDist && Vector2.Distance(myBitingAgent.tr.position, myBitingAgentPosition) < maxDist) || !foundPositions))
				{
					num = numBites;
					numBites = num + 1;
					int num2;
					if (this.gc.challenges.Contains("LowHealth"))
					{
						num2 = 1;
						if (this.agent.oma.superSpecialAbility || this.hasTrait("BiteGainMoreHealth"))
						{
							num2 = this.gc.Choose<int>(1, 1, new int[] { 1, 2, 2 });
						}
					}
					else
					{
						num2 = this.gc.Choose<int>(1, 1, new int[] { 1, 2, 2 });
						if (this.agent.oma.superSpecialAbility || this.hasTrait("BiteGainMoreHealth"))
						{
							num2 = this.gc.Choose<int>(2, 2, new int[] { 3, 3, 4 });
						}
					}
					if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
					{
						this.agent.objectMult.CallRpcChangeHealthFromServer(num2);
					}
					else
					{
						this.ChangeHealth((float)num2);
					}
					myBitingAgent.lastHitByAgent = this.agent;
					myBitingAgent.justHitByAgent2 = this.agent;
					myBitingAgent.deathMethod = "Bite";
					myBitingAgent.deathKiller = this.agent.agentName;
					if (this.gc.serverPlayer)
					{
						myBitingAgent.relationships.PotentialAlignmentCheck(myBitingAgent.relationships.GetRelCode(this.agent));
						this.agent.relationships.FollowerAlert(myBitingAgent);
					}
					if (this.gc.serverPlayer && myBitingAgent.isPlayer != 0 && !myBitingAgent.localPlayer)
					{
						if (this.gc.challenges.Contains("LowHealth"))
						{
							myBitingAgent.objectMult.CallRpcChangeHealthFromServer(-2);
						}
						else
						{
							myBitingAgent.objectMult.CallRpcChangeHealthFromServer(-3);
						}
					}
					else
					{
						if (this.agent.statusEffects.hasTrait("BloodyMess"))
						{
							myBitingAgent.bloodyMessed = true;
						}
						if (this.gc.challenges.Contains("LowHealth"))
						{
							myBitingAgent.statusEffects.ChangeHealth(-2f);
						}
						else
						{
							myBitingAgent.statusEffects.ChangeHealth(-3f);
						}
						if (this.agent.zombified && myBitingAgent.isPlayer == 0 && !myBitingAgent.oma.bodyGuarded)
						{
							myBitingAgent.zombieWhenDead = true;
						}
					}
					this.gc.audioHandler.Play(myBitingAgent, "BloodSuck");
					myBitingAgent.SpawnParticleEffect("BloodHit", myBitingAgent.tr.position, this.agent.tr.eulerAngles.z + 90f);
					if (this.gc.serverPlayer)
					{
						this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 0.8f, myBitingAgent, "Normal", myBitingAgent);
					}
					if (!this.agent.oma.superSpecialAbility && !this.hasTrait("BiteNoAnnoy"))
					{
						this.gc.EnforcerAlertAttack(this.agent, myBitingAgent, 7.4f);
					}
					if (this.agent.oma.superSpecialAbility || this.hasTrait("BiteFaster"))
					{
						myTime = 2;
					}
					else
					{
						myTime = 3;
					}
					if (!this.agent.oma.superSpecialAbility && !this.hasTrait("BiteNoAnnoy") && !this.agent.invisible && !myBitingAgent.noEnforcerAlert && myBitingAgent.isPlayer == 0)
					{
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							Agent agent2 = this.gc.agentList[i];
							if (Vector2.Distance(agent2.tr.position, this.agent.tr.position) < agent2.LOSRange / this.agent.hardToSeeFromDistance && agent2 != this.agent && agent2 != myBitingAgent && !agent2.zombified && !agent2.ghost && !agent2.oma.hidden && (!this.agent.aboveTheLaw || !agent2.enforcer || myBitingAgent.enforcer) && !agent2.enforcer && agent2.prisoner == this.agent.prisoner && agent2.isPlayer == 0 && !agent2.sawBiteList.Contains(myBitingAgent) && !agent2.statusEffects.hasSpecialAbility("Bite"))
							{
								string rel = agent2.relationships.GetRel(this.agent);
								string rel2 = agent2.relationships.GetRel(myBitingAgent);
								if (rel2 != "Hateful" && rel2 != "Annoyed")
								{
									if (rel == "Neutral" || rel == "Friendly")
									{
										if ((agent2.movement.HasLOSAgent360(this.agent) && Vector2.Distance(agent2.tr.position, this.agent.tr.position) < 4.7f) || agent2.movement.HasLOSAgent(this.agent))
										{
											relStatus relCode2 = agent2.relationships.GetRelCode(myBitingAgent);
											relStatus relCode3 = agent2.relationships.GetRelCode(this.agent);
											if ((relCode2 == relStatus.Aligned && relCode3 != relStatus.Aligned) || (relCode2 == relStatus.Loyal && relCode3 != relStatus.Aligned && relCode3 != relStatus.Loyal))
											{
												agent2.sawBiteList.Add(myBitingAgent);
												agent2.relationships.SetRelHate(this.agent, 5);
											}
											else
											{
												agent2.sawBiteList.Add(myBitingAgent);
												agent2.relationships.SetStrikes(this.agent, 2);
											}
										}
									}
									else if (rel == "Annoyed" && ((agent2.movement.HasLOSAgent360(this.agent) && Vector2.Distance(agent2.tr.position, this.agent.tr.position) < 4.7f) || agent2.movement.HasLOSAgent(this.agent)))
									{
										agent2.sawBiteList.Add(myBitingAgent);
										agent2.relationships.SetRelHate(this.agent, 5);
									}
								}
							}
						}
					}
				}
			}
			catch
			{
				if (this.agent.isPlayer == 0)
				{
					string text2 = "Error in NPC Bite 2: ";
					Agent agent3 = this.agent;
					Debug.LogError(text2 + ((agent3 != null) ? agent3.ToString() : null));
					if (this.agent.defaultGoalCode == goalType.Bite)
					{
						this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
					}
				}
				goto IL_0F80;
			}
			if (!(myBitingAgent != null))
			{
				break;
			}
			if (myBitingAgent.health > 0f && this.agent.bitingAgent == myBitingAgent && (this.agent.health < this.agent.healthMax || this.agent.isPlayer == 0 || this.agent.oma.superSpecialAbility || this.hasTrait("BiteFullHealth")) && !this.agent.dead && (this.agent.isPlayer != 0 || numBites <= npcBiteLimit) && !myBitingAgent.oma.finishedLevel && !myBitingAgent.disappeared && !this.agent.hasGettingBitByAgent && !this.agent.hasGettingArrestedByAgent && ((Vector2.Distance(this.agent.tr.position, agentPosition) < maxDist && Vector2.Distance(myBitingAgent.tr.position, myBitingAgentPosition) < maxDist) || !foundPositions) && !this.agent.statusEffects.hasStatusEffect("Electrocuted") && !this.agent.statusEffects.hasStatusEffect("Frozen") && !this.agent.statusEffects.hasStatusEffect("Dizzy") && !this.agent.statusEffects.hasStatusEffect("DizzyB"))
			{
				relStatus relCode4 = myBitingAgent.relationships.GetRelCode(this.agent);
				if (!this.agent.invisible && relCode4 != relStatus.Aligned && relCode4 != relStatus.Loyal && relCode4 != relStatus.Submissive)
				{
					myBitingAgent.relationships.SetRel(this.agent, "Hateful");
					myBitingAgent.relationships.SetRelHate(this.agent, 15);
				}
				yield return new WaitForSeconds(0.1f);
			}
			if (!foundPositions)
			{
				agentPosition = this.agent.tr.position;
				myBitingAgentPosition = myBitingAgent.tr.position;
				foundPositions = true;
			}
			num = myTime;
			myTime = num - 1;
			if (myBitingAgent.health <= 0f || !(this.agent.bitingAgent == myBitingAgent) || (this.agent.health >= this.agent.healthMax && this.agent.isPlayer != 0 && !this.agent.oma.superSpecialAbility && !this.hasTrait("BiteFullHealth")) || (this.agent.dead || (this.agent.isPlayer == 0 && numBites > npcBiteLimit)) || myBitingAgent.oma.finishedLevel || myBitingAgent.disappeared || this.agent.hasGettingBitByAgent || this.agent.hasGettingArrestedByAgent || Vector2.Distance(this.agent.tr.position, agentPosition) >= maxDist || Vector2.Distance(myBitingAgent.tr.position, myBitingAgentPosition) >= maxDist || this.agent.statusEffects.hasStatusEffect("Electrocuted") || this.agent.statusEffects.hasStatusEffect("Frozen") || this.agent.statusEffects.hasStatusEffect("Dizzy") || this.agent.statusEffects.hasStatusEffect("DizzyB"))
			{
				goto IL_0F80;
			}
		}
		yield return new WaitForSeconds(0.1f);
		if (this.agent.isPlayer == 0)
		{
			string text3 = "Error in NPC Bite 3: ";
			Agent agent4 = this.agent;
			Debug.LogError(text3 + ((agent4 != null) ? agent4.ToString() : null));
			if (this.agent.defaultGoalCode == goalType.Bite)
			{
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			}
		}
		IL_0F80:
		this.StopBitingLocal(myBitingAgent);
		yield break;
	}

	public void StartCannibalizing(Agent chosenAgent)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.agent.objectMult.SpecialAbility("StartCannibalizing", chosenAgent);
		}
		this.agent.SetBitingAgent(chosenAgent);
		chosenAgent.SetGettingBitByAgent(this.agent);
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
		this.agent.gun.HideGun();
		if (!this.agent.localPlayer)
		{
			this.gc.audioHandler.Play(this.agent, "BiteCannibal");
		}
	}

	public void StopCannibalizing(Agent chosenAgent, bool doGibs)
	{
		if (this.agent.localPlayer)
		{
			if (this.biteCannibalizeCancelCheckCoroutine != null)
			{
				base.StopCoroutine(this.biteCannibalizeCancelCheckCoroutine);
				this.biteCannibalizeCancelCheckCoroutine = null;
			}
			this.agent.isOperating = false;
		}
		this.cannibalizeCoroutine = null;
		if (doGibs)
		{
			chosenAgent.statusEffects.dontDoBloodExplosion = true;
			chosenAgent.statusEffects.ChangeHealth(-20f);
			this.gc.quests.AddBigQuestPoints(this.agent, chosenAgent, "Cannibalize");
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				this.agent.objectMult.SpecialAbility("StopCannibalizing", chosenAgent);
			}
		}
		else if (this.agent.health >= this.agent.healthMax)
		{
			this.agent.SayDialogue("CannibalizeFull");
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				this.agent.objectMult.SpecialAbility("StopCannibalizingNoGibs", chosenAgent);
			}
		}
		else if (!this.agent.dead && this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.agent.objectMult.SpecialAbility("StopCannibalizingNoGibs", chosenAgent);
		}
		if (this.agent.bitingAgent != null)
		{
			this.agent.bitingAgent.SetGettingBitByAgent(null);
			this.agent.SetBitingAgent(null);
		}
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
	}

	public IEnumerator Cannibalize(Agent chosenAgent)
	{
		if (this.agent.localPlayer)
		{
			this.biteCannibalizeCancelCheckCoroutine = base.StartCoroutine(this.BiteCannibalizeCancelCheck(chosenAgent, 1));
		}
		this.agent.SetBitingAgent(chosenAgent);
		chosenAgent.SetGettingBitByAgent(this.agent);
		Agent myBitingAgent = this.agent.bitingAgent;
		Vector3 agentPosition = Vector3.zero;
		Vector3 myBitingAgentPosition = Vector3.zero;
		int myTime = 0;
		bool foundPositions = false;
		float maxDist = 0.64f;
		for (;;)
		{
			try
			{
				if (myTime == 0 && this.agent.bitingAgent == myBitingAgent && ((Vector2.Distance(this.agent.tr.position, agentPosition) < maxDist && Vector2.Distance(myBitingAgent.tr.position, myBitingAgentPosition) < maxDist) || !foundPositions) && !myBitingAgent.disappeared)
				{
					int num = 2;
					if (this.agent.oma.superSpecialAbility || this.hasTrait("CannibalizeMoreHealth"))
					{
						num = 4;
					}
					if (myBitingAgent.burnt)
					{
						num = 4;
						if (this.agent.oma.superSpecialAbility || this.hasTrait("CannibalizeMoreHealth"))
						{
							num = 6;
						}
					}
					if (myBitingAgent.zombified)
					{
						num /= 2;
					}
					if (this.gc.challenges.Contains("LowHealth"))
					{
						num /= 2;
					}
					if (num == 0)
					{
						num = 1;
					}
					if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
					{
						this.agent.objectMult.CallRpcChangeHealthFromServer(num);
					}
					else
					{
						this.ChangeHealth((float)num);
					}
					myBitingAgent.lastHitByAgent = this.agent;
					myBitingAgent.justHitByAgent2 = this.agent;
					this.gc.audioHandler.Play(myBitingAgent, "BiteCannibal");
					myBitingAgent.SpawnParticleEffect("BloodHit", myBitingAgent.tr.position, this.agent.tr.eulerAngles.z + 90f);
					if (this.gc.serverPlayer)
					{
						this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 0f, myBitingAgent, "Normal", myBitingAgent);
					}
					if (!this.agent.oma.superSpecialAbility && !this.hasTrait("CannibalizeNoAnnoy"))
					{
						this.gc.EnforcerAlertAttack(this.agent, myBitingAgent, 7.4f);
					}
					if (this.agent.oma.superSpecialAbility || this.hasTrait("CannibalizeFaster"))
					{
						myTime = 2;
					}
					else
					{
						myTime = 3;
					}
					if (!this.agent.oma.superSpecialAbility && !this.hasTrait("CannibalizeNoAnnoy") && !this.agent.invisible && !myBitingAgent.noEnforcerAlert)
					{
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							Agent agent = this.gc.agentList[i];
							if (Vector2.Distance(agent.tr.position, this.agent.tr.position) < agent.LOSRange / this.agent.hardToSeeFromDistance && agent != this.agent && agent != myBitingAgent && !agent.zombified && !agent.ghost && !agent.oma.hidden && (!this.agent.aboveTheLaw || !agent.enforcer || myBitingAgent.enforcer) && !agent.enforcer && agent.prisoner == this.agent.prisoner && agent.isPlayer == 0 && !agent.sawBiteList.Contains(myBitingAgent))
							{
								string rel = agent.relationships.GetRel(this.agent);
								string rel2 = agent.relationships.GetRel(myBitingAgent);
								if (rel2 != "Hateful" && rel2 != "Annoyed")
								{
									if (rel == "Neutral" || rel == "Friendly")
									{
										if ((agent.movement.HasLOSAgent360(this.agent) && Vector2.Distance(agent.tr.position, this.agent.tr.position) < 1.28f) || agent.movement.HasLOSAgent(this.agent))
										{
											agent.sawBiteList.Add(myBitingAgent);
											agent.relationships.SetStrikes(this.agent, 2);
										}
									}
									else if (rel == "Annoyed" && ((agent.movement.HasLOSAgent360(this.agent) && Vector2.Distance(agent.tr.position, this.agent.tr.position) < 1.28f) || agent.movement.HasLOSAgent(this.agent)))
									{
										agent.sawBiteList.Add(myBitingAgent);
										agent.relationships.SetRelHate(this.agent, 5);
									}
								}
							}
						}
					}
				}
			}
			catch
			{
				if (this.agent.isPlayer == 0)
				{
					string text = "Error in NPC Cannibalize: ";
					Agent agent2 = this.agent;
					Debug.LogError(text + ((agent2 != null) ? agent2.ToString() : null));
					if (this.agent.defaultGoalCode == goalType.Cannibalize)
					{
						this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
					}
				}
				goto IL_0A91;
			}
			if (!(this.agent.bitingAgent != null))
			{
				break;
			}
			if (this.agent.bitingAgent == myBitingAgent && (this.agent.health < this.agent.healthMax || this.agent.isPlayer == 0 || (this.agent.bitingAgent.agentName == this.agent.oma.bigQuestTarget1 && this.agent.oma.bigQuestObjectCount == 0)) && !this.agent.dead && myBitingAgent.cannibalizedAmount < 7 && ((Vector2.Distance(this.agent.tr.position, agentPosition) < maxDist && Vector2.Distance(myBitingAgent.tr.position, myBitingAgentPosition) < maxDist) || !foundPositions) && !myBitingAgent.disappeared && !this.agent.hasGettingBitByAgent && !this.agent.hasGettingArrestedByAgent && !this.agent.statusEffects.hasStatusEffect("Electrocuted") && !this.agent.statusEffects.hasStatusEffect("Frozen") && !this.agent.statusEffects.hasStatusEffect("Dizzy") && !this.agent.statusEffects.hasStatusEffect("DizzyB"))
			{
				yield return new WaitForSeconds(0.1f);
			}
			if (!foundPositions)
			{
				agentPosition = this.agent.tr.position;
				myBitingAgentPosition = myBitingAgent.tr.position;
				foundPositions = true;
			}
			int num2 = myTime;
			myTime = num2 - 1;
			if (!(this.agent.bitingAgent == myBitingAgent) || (this.agent.health >= this.agent.healthMax && this.agent.isPlayer != 0 && (!(this.agent.bitingAgent.agentName == this.agent.oma.bigQuestTarget1) || this.agent.oma.bigQuestObjectCount != 0)) || this.agent.dead || myBitingAgent.cannibalizedAmount >= 7 || Vector2.Distance(this.agent.tr.position, agentPosition) >= maxDist || Vector2.Distance(myBitingAgent.tr.position, myBitingAgentPosition) >= maxDist || myBitingAgent.disappeared || this.agent.hasGettingBitByAgent || this.agent.hasGettingArrestedByAgent || this.agent.statusEffects.hasStatusEffect("Electrocuted") || this.agent.statusEffects.hasStatusEffect("Frozen") || this.agent.statusEffects.hasStatusEffect("Dizzy") || this.agent.statusEffects.hasStatusEffect("DizzyB"))
			{
				goto IL_0A91;
			}
		}
		yield return new WaitForSeconds(0.1f);
		string text2 = "Error in NPC Cannibalize 2: ";
		Agent agent3 = this.agent;
		Debug.LogError(text2 + ((agent3 != null) ? agent3.ToString() : null));
		if (this.agent.defaultGoalCode == goalType.Cannibalize)
		{
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
		}
		IL_0A91:
		if (myBitingAgent.cannibalizedAmount >= 7)
		{
			this.StopCannibalizing(myBitingAgent, true);
		}
		else
		{
			this.StopCannibalizing(myBitingAgent, false);
		}
		yield break;
	}

	public IEnumerator Joke()
	{
		if (this.numPeopleJokeBeforeJoin == -1)
		{
			this.numPeopleJokeBeforeJoin = global::UnityEngine.Random.Range(2, 7);
		}
		this.gc.audioHandler.Play(this.agent, "AgentJoke");
		int num = this.gc.Choose<int>(1, 2, new int[] { 3, 4, 5 });
		this.agent.SayDialogue(true, "Joke_" + num.ToString());
		this.makingJoke = true;
		this.jokeAgents.Clear();
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 1f, this.agent, "Joke", this.agent).distraction = true;
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.canWarn)
			{
				this.jokeAgents.Add(agent);
				agent.listeningToAgentsJoke = this.agent;
				agent.Say("");
				if (agent.gangLeader)
				{
					for (int j = 0; j < agent.gangMembers.Count; j++)
					{
						Agent agent2 = agent.gangMembers[j];
						if (!agent2.dead && !this.jokeAgents.Contains(agent2))
						{
							this.jokeAgents.Add(agent2);
							agent2.listeningToAgentsJoke = this.agent;
							agent2.Say("");
						}
					}
				}
			}
		}
		yield return new WaitForSeconds(2.5f);
		this.agent.Say("", true);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		int num2 = 50;
		int num3 = 0;
		if (this.hasTrait("JokesMoreSuccessful"))
		{
			num2 = 75;
		}
		if (!this.agent.oma.superSpecialAbility && !this.hasTrait("JokesAlwaysSuccessful"))
		{
			num2 = this.agent.DetermineLuck(num2, "Joke", true);
		}
		if (this.gc.percentChance(num2) || this.agent.oma.superSpecialAbility || this.hasTrait("JokesAlwaysSuccessful"))
		{
			flag = true;
		}
		for (int k = 0; k < this.gc.agentList.Count; k++)
		{
			Agent agent3 = this.gc.agentList[k];
			if ((this.jokeAgents.Contains(agent3) && (agent3.mostRecentGoal == "NoiseReact" || agent3.canWarn || agent3.listeningToAgentsJoke == this.agent)) || agent3.employer == this.agent)
			{
				bool flag5 = true;
				if (Vector2.Distance(agent3.tr.position, this.agent.tr.position) > 7.4f)
				{
					flag5 = false;
				}
				if (agent3.statusEffects.hasTrait("CantSpeakEnglish") && flag5 && !agent3.CanUnderstandEachOther(this.agent, true, false))
				{
					agent3.SayDialogue("QuestionMarks");
					flag5 = false;
				}
				if (agent3.copBot || agent3.electronic)
				{
					agent3.SayDialogue("RobotNoJoke", true);
					flag5 = false;
				}
				if (!agent3.movement.HasLOSAgent360(this.agent))
				{
					flag5 = false;
				}
				if (flag5)
				{
					Relationship relationship = agent3.relationships.GetRelationship(this.agent);
					if (!(relationship.relType == "Hateful"))
					{
						if (relationship.toldJoke == 0)
						{
							if (flag || relationship.relType == "Aligned" || relationship.relType == "Loyal" || relationship.relType == "Submissive" || agent3.employer == this.agent)
							{
								relationship.toldJoke = 1;
								agent3.SayDialogue("Laugh_" + this.gc.Choose<int>(1, 2, new int[] { 3, 4 }).ToString());
								num3++;
								flag2 = true;
								if (!flag4 && this.agent.prisoner == agent3.prisoner && !agent3.ghost && agent3.questGiverQuest == null && agent3.questEnderQuest == null && agent3.rescueForQuest == null && !agent3.isMayor && agent3.employer == null && agent3.slaveOwners.Count == 0 && !agent3.inhuman && !agent3.mechEmpty && !agent3.ghost && relationship.relType != "Annoyed" && relationship.relType != "Hateful")
								{
									this.numPeopleToldJoke++;
									if (this.numPeopleToldJoke >= this.numPeopleJokeBeforeJoin)
									{
										if (this.agent.CanHaveMoreFollowers(false))
										{
											agent3.relationships.StartCoroutine(agent3.relationships.joinPartyDelay(this.agent, ""));
											flag4 = true;
										}
										this.numPeopleToldJoke = 0;
										this.numPeopleJokeBeforeJoin = global::UnityEngine.Random.Range(2, 7);
									}
								}
								if (agent3.agentInteractions.CanBribeEntrance(agent3, this.agent))
								{
									agent3.agentInteractions.SuccessfulBribe(agent3, this.agent);
								}
								agent3.SetGangMuggingOff();
								string text = "";
								if (relationship.relType == "Annoyed")
								{
									agent3.relationships.SetRel(this.agent, "Loyal");
									agent3.relationships.SetStrikes(this.agent, 0);
									text = "Loyal";
								}
								else if (relationship.relType == "Neutral")
								{
									if (this.gc.percentChance(10))
									{
										agent3.relationships.SetRel(this.agent, "Aligned");
										text = "Aligned";
									}
									else
									{
										agent3.relationships.SetRel(this.agent, "Loyal");
										text = "Loyal";
									}
								}
								else if (relationship.relType == "Friendly")
								{
									if (this.gc.percentChance(20))
									{
										agent3.relationships.SetRel(this.agent, "Aligned");
										text = "Aligned";
									}
									else
									{
										agent3.relationships.SetRel(this.agent, "Loyal");
										text = "Loyal";
									}
								}
								else if (relationship.relType == "Loyal" && agent3.employer == null && this.gc.percentChance(30))
								{
									agent3.relationships.SetRel(this.agent, "Aligned");
									text = "Aligned";
								}
								if (text != "")
								{
									for (int l = 0; l < this.gc.agentList.Count; l++)
									{
										Agent agent4 = this.gc.agentList[l];
										if (agent4.hasEmployer && agent4.employer == this.agent && agent4 != agent3)
										{
											relStatus relCode = agent3.relationships.GetRelCode(agent4);
											if (relCode != relStatus.Hostile && relCode != relStatus.Aligned && relCode != relStatus.Loyal)
											{
												agent3.relationships.SetRel(agent4, "Friendly");
												agent3.relationships.SetStrikes(agent4, 0);
											}
										}
									}
									for (int m = 0; m < this.gc.playerAgentList.Count; m++)
									{
										Agent agent5 = this.gc.playerAgentList[m];
										if (agent5 != agent3 && agent5 != this.agent && Vector2.Distance(agent3.tr.position, agent5.tr.position) < 13.44f)
										{
											relStatus relCode2 = agent3.relationships.GetRelCode(agent5);
											if (relCode2 != relStatus.Hostile && relCode2 != relStatus.Aligned && relCode2 != relStatus.Loyal)
											{
												agent3.relationships.SetRel(agent5, "Friendly");
												agent3.relationships.SetStrikes(agent5, 0);
											}
										}
									}
								}
							}
							else
							{
								relationship.toldJoke = 2;
								int num4 = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
								if (agent3.ownerID == 0)
								{
									agent3.SayDialogue("JokeFail_" + num4.ToString(), true);
								}
								else
								{
									agent3.SayDialogue("JokeFailOwner_" + num4.ToString(), true);
								}
								flag3 = true;
								if (relationship.relType == "Annoyed")
								{
									if (this.gc.percentChance(50) && !this.hasTrait("JokesNeverCauseHate"))
									{
										agent3.relationships.SetRelHate(this.agent, 5);
									}
								}
								else if (relationship.relType == "Neutral")
								{
									if (this.gc.percentChance(3) && !this.hasTrait("JokesNeverCauseHate"))
									{
										agent3.relationships.SetRelHate(this.agent, 5);
									}
									else
									{
										agent3.relationships.SetStrikes(this.agent, 2);
									}
								}
								else if (relationship.relType == "Friendly")
								{
									agent3.relationships.SetStrikes(this.agent, 2);
								}
							}
						}
						else if (relationship.toldJoke == 1 || relationship.relType == "Aligned" || relationship.relType == "Loyal" || relationship.relType == "Submissive" || agent3.employer == this.agent)
						{
							agent3.SayDialogue("Laugh_" + this.gc.Choose<int>(1, 2, new int[] { 3, 4 }).ToString());
							flag2 = true;
						}
						else
						{
							int num5 = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
							if (agent3.ownerID == 0)
							{
								agent3.SayDialogue("JokeFail_" + num5.ToString(), true);
							}
							else
							{
								agent3.SayDialogue("JokeFailOwner_" + num5.ToString(), true);
							}
							flag3 = true;
						}
					}
				}
			}
			if (this.jokeAgents.Contains(agent3))
			{
				agent3.listeningToAgentsJoke = null;
			}
		}
		if (num3 > 0)
		{
			this.agent.skillPoints.AddPoints("Joke", num3);
		}
		if (flag2)
		{
			this.gc.audioHandler.Play(this.agent, "AgentLaugh");
		}
		if (flag3)
		{
			this.gc.audioHandler.Play(this.agent, "AgentAnnoyed");
		}
		this.makingJoke = false;
		yield break;
	}

	public void Toss(ObjectReal chosenObject)
	{
		if (this.gc.serverPlayer && this.gc.multiplayerMode)
		{
			this.agent.objectMult.SpecialAbility("Toss", chosenObject);
		}
		if (this.gc.serverPlayer)
		{
			chosenObject.TossObjectPickUp();
		}
		this.agent.hoistingObject = chosenObject;
		this.agent.isHoisting = true;
		chosenObject.objectBeingThrown = true;
		this.gc.audioHandler.Play(this.agent, "Hoist");
		InvItem invItem = new InvItem();
		invItem.invItemName = "TossItem";
		invItem.invItemCount = 1;
		invItem.SetupDetails(false);
		try
		{
			invItem.itemIcon = this.gr.objectDic[chosenObject.objectName];
		}
		catch
		{
		}
		invItem.spriteName = chosenObject.objectName;
		this.agent.agentHitboxScript.heldItem2Renderer.sharedMaterial = this.gc.spawnerMain.objectRealsMaterial;
		this.agent.agentHitboxScript.heldItem2.SetSprite(this.gc.spawnerMain.objectSprites, this.agent.melee.meleeSprite.GetSpriteIdByName(invItem.spriteName));
		this.agent.inventory.EquipWeapon(invItem, false);
		chosenObject.notInOriginalLocation = true;
		chosenObject.tossedBy = this.agent;
		chosenObject.lastHitByAgent = this.agent;
		this.gc.OwnCheck(this.agent, chosenObject.go, "Normal", 1);
		if (chosenObject.myParticleSystem != null && chosenObject.ora.hasParticleEffect)
		{
			Vector3 vector = chosenObject.myParticleSystem.transform.position - chosenObject.tr.position;
			chosenObject.myParticleSystem.transform.SetParent(this.agent.agentHitboxScript.heldItem2TR);
			chosenObject.myParticleSystem.transform.localPosition = vector;
			chosenObject.myParticleSystem.transform.localEulerAngles = Vector3.zero;
			invItem.particleSystem = chosenObject.myParticleSystem;
			base.StartCoroutine(this.ReEnableTossItemParticles(invItem));
		}
		chosenObject.MakeNonFunctional(this.agent);
		chosenObject.RemoveMeLight();
		chosenObject.StopInteraction();
		this.agent.interactionHelper.TriggerList.Clear();
	}

	private IEnumerator ReEnableTossItemParticles(InvItem tossItem)
	{
		yield return null;
		tossItem.particleSystem.emission.enabled = true;
		yield break;
	}

	public void Stomp()
	{
		this.gc.spawnerMain.SpawnExplosion(this.agent, this.agent.tr.position, "Stomp");
		float num = 8f;
		if (this.gc.challenges.Contains("LowHealth"))
		{
			num = 4f;
		}
		if (this.hasTrait("StompLessDamage") || (this.agent.agentName == "Bouncer" && this.agent.oma.superSpecialAbility))
		{
			num *= 0.5f;
		}
		if (this.agent.health <= num)
		{
			num = this.agent.health - 1f;
		}
		this.agent.statusEffects.ChangeHealth(-num);
		base.StartCoroutine(this.Stomp2());
	}

	private IEnumerator Stomp2()
	{
		this.agent.stomping2 = true;
		yield return new WaitForSeconds(0.5f);
		this.agent.stomping2 = false;
		yield break;
	}

	public void CantPossess()
	{
		this.agent.SayDialogue("TooImportantToPossess");
		this.gc.audioHandler.Play(this.agent, "CantDo");
	}

	public void PossessStart(Agent chosenAgent)
	{
		if (!this.agent.localPlayer && (chosenAgent.killForQuest != null || chosenAgent.rescueForQuest != null || chosenAgent.questGiverQuest != null || chosenAgent.questEnderQuest != null))
		{
			this.agent.objectMult.SpecialAbility("CantPossess", chosenAgent);
			return;
		}
		this.haters.Clear();
		this.annoyeders.Clear();
		this.tempTraitList.Clear();
		for (int i = 0; i < this.TraitList.Count; i++)
		{
			if (!this.hasStatusEffect(this.TraitList[i].traitName))
			{
				this.tempTraitList.Add(this.TraitList[i]);
			}
		}
		this.tempTraitListFilled = true;
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			Agent agent = this.gc.agentList[j];
			if (Vector2.Distance(agent.tr.position, this.agent.tr.position) < agent.LOSRange / this.agent.hardToSeeFromDistance)
			{
				string rel = agent.relationships.GetRel(chosenAgent);
				string rel2 = agent.relationships.GetRel(this.agent);
				if (rel2 == "Hateful" && agent.relationships.GetRelationship(this.agent).hasLOS)
				{
					this.haters.Add(agent);
				}
				if (!(rel == "Submissive"))
				{
					if (rel2 == "Neutral")
					{
						if (!this.agent.oma.superSpecialAbility && !this.hasTrait("NoPossessHate") && agent.relationships.GetRelationship(this.agent).hasLOS && !agent.zombified && !agent.ghost && !agent.oma.hidden)
						{
							agent.relationships.SetRel(this.agent, "Annoyed");
							agent.relationships.SetStrikes(this.agent, 2);
							this.annoyeders.Add(agent);
						}
					}
					else if (rel2 == "Annoyed" && agent.relationships.GetRelationship(this.agent).hasLOS)
					{
						this.annoyeders.Add(agent);
					}
				}
				if (rel == "Aligned" && agent != this.agent && !this.agent.oma.superSpecialAbility && !this.hasTrait("NoPossessHate") && agent.relationships.GetRel(this.agent) != "Aligned" && agent.relationships.GetRelationship(this.agent).hasLOS)
				{
					this.haters.Add(agent);
				}
				if (rel == "Loyal" && agent != this.agent && !this.agent.oma.superSpecialAbility && !this.hasTrait("NoPossessHate"))
				{
					string rel3 = agent.relationships.GetRel(this.agent);
					if (rel3 != "Aligned" && rel3 != "Loyal" && agent.relationships.GetRelationship(this.agent).hasLOS)
					{
						this.haters.Add(agent);
					}
				}
			}
			if (agent.slaveOwners.Contains(chosenAgent))
			{
				agent.slaveOwners.Remove(chosenAgent);
				chosenAgent.slavesOwned.Remove(agent);
				agent.slaveOwners.Add(this.agent);
				this.agent.slavesOwned.Add(agent);
				base.StartCoroutine(agent.relationships.joinPartyDelay(this.agent, ""));
				this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
			}
		}
		bool flag = false;
		for (int k = 0; k < chosenAgent.slaveOwners.Count; k++)
		{
			this.agent.slaveOwners.Add(chosenAgent.slaveOwners[k]);
			chosenAgent.slaveOwners[k].slavesOwned.Add(this.agent);
		}
		if (flag)
		{
			this.gc.playerAgent.objectMult.ChangeSlaveOwners(this.agent);
		}
		if (this.gc.serverPlayer)
		{
			this.Possess(chosenAgent);
		}
		this.agent.objectMult.SpecialAbility("Possess", chosenAgent, chosenAgent.agentName);
	}

	public void Possess(Agent chosenAgent)
	{
		Debug.Log("POSSESS");
		chosenAgent.beingPossessed = true;
		if (this.agent.agentName == "Custom")
		{
			this.customShapeShifter = true;
			this.customShapeShifterOriginalName = this.agent.agentRealName;
		}
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			this.tempTraitList.Clear();
			for (int i = 0; i < this.TraitList.Count; i++)
			{
				if (!this.hasStatusEffect(this.TraitList[i].traitName))
				{
					this.tempTraitList.Add(this.TraitList[i]);
				}
			}
			this.tempTraitListFilled = true;
		}
		this.tempTraitListPossessed1.Clear();
		for (int j = 0; j < this.TraitList.Count; j++)
		{
			if (!this.hasStatusEffect(this.TraitList[j].traitName))
			{
				this.tempTraitListPossessed1.Add(this.TraitList[j]);
			}
		}
		bool flag = false;
		if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
		{
			flag = true;
		}
		bool flag2 = false;
		if (this.hasStatusEffect("Giant"))
		{
			flag2 = true;
		}
		if (chosenAgent.oma.mindControlled)
		{
			chosenAgent.relationships.StopMindControl();
		}
		if (this.agent.localPlayer)
		{
			this.gc.playerControl.player[this.agent.isPlayer - 1].statusEffects.ReleasedSpecialAbility();
		}
		this.ExitBox(false);
		this.RemoveInvisibleLimited();
		this.agent.agentHitboxScript.SetShirtless(false);
		this.agent.agentHitboxScript.SetPantsless(false);
		if (this.agent.localPlayer)
		{
			this.agent.specialAbilityIndicator.Revert();
			this.agent.mainGUI.characterSheetScript.ResetScrollBar();
		}
		if (chosenAgent.interactingAgent != null)
		{
			chosenAgent.StopInteraction();
		}
		if (chosenAgent.inventory.equippedArmor != null)
		{
			chosenAgent.inventory.equippedArmor.equipped = false;
		}
		if (chosenAgent.inventory.equippedArmorHead != null)
		{
			chosenAgent.inventory.equippedArmorHead.equipped = false;
		}
		chosenAgent.inventory.equippedWeapon.invItemName != "Fist";
		if (chosenAgent.oma.defaultSwimming)
		{
			this.agent.oma.defaultSwimming = true;
		}
		if (this.hasStatusEffect("ChargeLevel4"))
		{
			this.previousChargeLevel = "ChargeLevel4";
		}
		else if (this.hasStatusEffect("ChargeLevel3"))
		{
			this.previousChargeLevel = "ChargeLevel3";
		}
		else if (this.hasStatusEffect("ChargeLevel2"))
		{
			this.previousChargeLevel = "ChargeLevel2";
		}
		else if (this.hasStatusEffect("ChargeLevel1"))
		{
			this.previousChargeLevel = "ChargeLevel1";
		}
		if (this.previousChargeLevel != "")
		{
			foreach (StatusEffect statusEffect in this.StatusEffectList)
			{
				if (statusEffect != null && statusEffect.statusEffectName.Contains("ChargeLevel"))
				{
					this.previousChargeTime = statusEffect.curTime;
				}
			}
		}
		if (this.hasStatusEffect("FeelingGood"))
		{
			using (List<StatusEffect>.Enumerator enumerator = this.StatusEffectList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					StatusEffect statusEffect2 = enumerator.Current;
					if (statusEffect2 != null && statusEffect2.statusEffectName.Contains("FeelingGood"))
					{
						this.previousAddictTime = statusEffect2.curTime;
					}
				}
				goto IL_03E0;
			}
		}
		if (this.hasStatusEffect("Withdrawal"))
		{
			this.previousAddictTime = -5;
		}
		IL_03E0:
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
		this.gc.spawnerMain.SpawnParticleEffect("Hack2", chosenAgent.tr.position, 0f);
		this.agent.tr.position = chosenAgent.tr.position;
		this.agent.tr.eulerAngles = chosenAgent.tr.eulerAngles;
		this.gc.audioHandler.Play(this.agent, "Possess");
		if (this.agent.localPlayer)
		{
			this.agent.inventory.buffDisplay.RemoveSpecialAbility();
		}
		this.agent.inventory.equippedSpecialAbility = null;
		this.agent.specialAbility = "";
		this.agent.possessing = true;
		if (!this.gc.multiplayerMode)
		{
			if (this.agent.isPlayer == 1)
			{
				this.gc.backupAgent1.relationships.CopyImportantStats(this.agent);
				this.gc.backupAgent1.relationships.CopyRelationships(this.agent);
				this.gc.backupAgent1.healthMax = this.agent.healthMax;
				this.gc.backupAgent1.relationships.CopySpecialInvDatabase(chosenAgent);
			}
			else if (this.agent.isPlayer == 2)
			{
				this.gc.backupAgent2.relationships.CopyImportantStats(this.agent);
				this.gc.backupAgent2.relationships.CopyRelationships(this.agent);
				this.gc.backupAgent2.healthMax = this.agent.healthMax;
				this.gc.backupAgent2.relationships.CopySpecialInvDatabase(chosenAgent);
			}
			else if (this.agent.isPlayer == 3)
			{
				this.gc.backupAgent3.relationships.CopyImportantStats(this.agent);
				this.gc.backupAgent3.relationships.CopyRelationships(this.agent);
				this.gc.backupAgent3.healthMax = this.agent.healthMax;
				this.gc.backupAgent3.relationships.CopySpecialInvDatabase(chosenAgent);
			}
			else if (this.agent.isPlayer == 4)
			{
				this.gc.backupAgent4.relationships.CopyImportantStats(this.agent);
				this.gc.backupAgent4.relationships.CopyRelationships(this.agent);
				this.gc.backupAgent4.healthMax = this.agent.healthMax;
				this.gc.backupAgent4.relationships.CopySpecialInvDatabase(chosenAgent);
			}
		}
		else if (this.agent.playerColor == 1)
		{
			this.gc.backupAgent1.relationships.CopyImportantStats(this.agent);
			this.gc.backupAgent1.relationships.CopyRelationships(this.agent);
			this.gc.backupAgent1.healthMax = this.agent.healthMax;
			this.gc.backupAgent1.relationships.CopySpecialInvDatabase(chosenAgent);
		}
		else if (this.agent.playerColor == 2)
		{
			this.gc.backupAgent2.relationships.CopyImportantStats(this.agent);
			this.gc.backupAgent2.relationships.CopyRelationships(this.agent);
			this.gc.backupAgent2.healthMax = this.agent.healthMax;
			this.gc.backupAgent2.relationships.CopySpecialInvDatabase(chosenAgent);
		}
		else if (this.agent.playerColor == 3)
		{
			this.gc.backupAgent3.relationships.CopyImportantStats(this.agent);
			this.gc.backupAgent3.relationships.CopyRelationships(this.agent);
			this.gc.backupAgent3.healthMax = this.agent.healthMax;
			this.gc.backupAgent3.relationships.CopySpecialInvDatabase(chosenAgent);
		}
		else if (this.agent.playerColor == 4)
		{
			this.gc.backupAgent4.relationships.CopyImportantStats(this.agent);
			this.gc.backupAgent4.relationships.CopyRelationships(this.agent);
			this.gc.backupAgent4.healthMax = this.agent.healthMax;
			this.gc.backupAgent4.relationships.CopySpecialInvDatabase(chosenAgent);
		}
		this.RemoveTrait("Diminutive");
		this.RemoveTrait("Naked");
		this.RemoveTrait("NoFollowers");
		if (this.agent.agentOriginalName == "Custom")
		{
			if (this.agent.localPlayer)
			{
				this.RemoveOriginalTraits();
			}
			else
			{
				List<Trait> list = new List<Trait>();
				for (int k = 0; k < this.TraitList.Count; k++)
				{
					Unlock unlock = this.gc.unlocks.GetUnlock(this.TraitList[k].traitName, "Trait");
					if (unlock != null && unlock.onlyInCharacterCreation)
					{
						list.Add(this.TraitList[k]);
					}
				}
				while (list.Count > 0)
				{
					this.RemoveTrait(list[0].traitName);
					list.Remove(list[0]);
				}
			}
		}
		bool flag3 = false;
		bool flag4 = false;
		if (this.agent.invisible)
		{
			flag3 = true;
		}
		if (this.agent.confused)
		{
			flag4 = true;
		}
		if (this.hasStatusEffect("Giant"))
		{
			this.RemoveStatusEffect("Giant");
		}
		if (this.hasStatusEffect("Shrunk"))
		{
			this.RemoveStatusEffect("Shrunk");
		}
		if (this.agent.oma.superSpecialAbility)
		{
			this.hadSuperSpecialAbilityPossess = true;
			this.agent.oma.superSpecialAbility = false;
		}
		if (chosenAgent.agentName == "Custom" && this.agent.localPlayer)
		{
			this.agent.customCharacterData = chosenAgent.customCharacterData;
		}
		this.gc.spawnerMain.TransformAgent(this.agent, chosenAgent.agentName, "Possessing");
		if (flag3)
		{
			this.agent.SetInvisible(true);
		}
		if (this.gc.serverPlayer)
		{
			this.agent.relationships.CopyRelationships(chosenAgent);
		}
		this.agent.relationships.CopyImportantStats(chosenAgent);
		if (this.agent.health == 0f)
		{
			string[] array = new string[8];
			array[0] = "POSSESS 0 HEALTH ";
			int num = 1;
			Agent agent = this.agent;
			array[num] = ((agent != null) ? agent.ToString() : null);
			array[2] = " - ";
			array[3] = this.agent.healthMax.ToString();
			array[4] = " - ";
			array[5] = this.agent.isPlayer.ToString();
			array[6] = " - ";
			array[7] = this.agent.localPlayer.ToString();
			Debug.LogError(string.Concat(array));
			this.agent.health = this.agent.healthMax;
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.agent.healthBar.StartChange();
			}
		}
		string text = "";
		this.tempTraitListPossessed2.Clear();
		for (int l = 0; l < this.TraitList.Count; l++)
		{
			if (!this.hasStatusEffect(this.TraitList[l].traitName) && !this.tempTraitListPossessed1.Contains(this.TraitList[l]))
			{
				this.tempTraitListPossessed2.Add(this.TraitList[l]);
				text = text + this.TraitList[l].traitName + ", ";
			}
		}
		Debug.Log(string.Concat(new string[]
		{
			"Possession Check: ",
			this.tempTraitListFilled.ToString(),
			" - ",
			this.tempTraitListPossessed2.Count.ToString(),
			" - ",
			text
		}));
		new InvItem();
		if (this.gc.serverPlayer)
		{
			this.agent.inventory.CopyAllFromOtherAgent(chosenAgent);
		}
		chosenAgent.possessingAndDestroying = true;
		if (this.gc.serverPlayer)
		{
			chosenAgent.DestroyMe();
		}
		if (flag)
		{
			if (this.agent.isPlayer != 0)
			{
				this.agent.mainGUI.invInterface.justPressedAttackOnInterface = true;
			}
			this.agent.SetEndurance(this.agent.enduranceStatMod);
		}
		if (this.gc.serverPlayer)
		{
			for (int m = 0; m < this.haters.Count; m++)
			{
				this.haters[m].relationships.SetRel(this.agent, "Hateful");
				this.haters[m].relationships.AddRelHate(this.agent, 5);
				this.agent.relationships.SetRel(this.haters[m], "Hateful");
				this.agent.relationships.AddRelHate(this.haters[m], 5);
			}
			for (int n = 0; n < this.annoyeders.Count; n++)
			{
				this.annoyeders[n].relationships.SetRel(this.agent, "Annoyed");
				this.annoyeders[n].relationships.SetStrikes(this.agent, 2);
			}
			bool enforcer = this.agent.enforcer;
			for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
			{
				Agent agent2 = this.gc.agentList[num2];
				if (agent2.isPlayer == 0)
				{
					if (this.hasTrait("GenericAgentsAligned") && agent2.agentName == "Hobo" && agent2.relationships.GetRel(this.agent) != "Aligned" && !this.haters.Contains(agent2) && !this.annoyeders.Contains(agent2))
					{
						agent2.relationships.SetRel(this.agent, "Loyal");
						agent2.relationships.SetStrikes(this.agent, 0);
					}
					if (this.hasTrait("MafiaAligned") && agent2.agentName == "Mafia")
					{
						if (!this.haters.Contains(agent2) && !this.annoyeders.Contains(agent2))
						{
							agent2.relationships.SetRel(this.agent, "Aligned");
							agent2.relationships.SetStrikes(this.agent, 0);
						}
					}
					else if (this.hasTrait("CannibalsNeutral") && agent2.agentName == "Cannibal" && this.agent.agentName != "Cannibal" && !this.haters.Contains(agent2) && !this.annoyeders.Contains(agent2))
					{
						agent2.relationships.SetRel(this.agent, "Neutral");
						agent2.relationships.SetStrikes(this.agent, 0);
					}
				}
			}
		}
		if (this.agent.slaveOwners.Count > 0)
		{
			InvItem invItem = this.agent.inventory.FindItem("SlaveHelmet");
			if (invItem != null)
			{
				invItem.equipped = false;
				this.agent.inventory.EquipArmorHead(invItem, false);
			}
		}
		else if (!this.gc.serverPlayer && chosenAgent.slaveOwners.Count > 0)
		{
			InvItem invItem2 = this.agent.inventory.FindItem("SlaveHelmet");
			if (invItem2 != null)
			{
				this.agent.inventory.equippedArmorHead = invItem2;
			}
		}
		if (this.hasTrait("CantUseWeapons") && this.agent.inventory.equippedWeapon != null && !this.agent.inventory.equippedWeapon.Categories.Contains("NonViolent"))
		{
			this.agent.inventory.UnequipWeapon();
		}
		if (this.hasTrait("CantUseWeapons2") && this.agent.inventory.equippedWeapon != null)
		{
			this.agent.inventory.UnequipWeapon();
		}
		if (this.hasTrait("CantAttack") && this.agent.inventory.equippedWeapon != null)
		{
			this.agent.inventory.UnequipWeapon();
		}
		if (this.hasTrait("AttacksOneDamage") && this.agent.inventory.equippedWeapon != null)
		{
			this.agent.inventory.UnequipWeapon();
		}
		if (this.hasTrait("CantUseGuns") && this.agent.inventory.equippedWeapon != null && this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
		{
			this.agent.inventory.UnequipWeapon();
		}
		if (flag2)
		{
			base.StartCoroutine(this.BecomeNormal());
		}
		if (flag4)
		{
			this.agent.confused = true;
		}
		this.agent.agentHitboxScript.SetUsesNewHead();
		this.agent.agentHitboxScript.GetColorFromString("Red", "Eyes");
		this.agent.FindSpeed();
		this.agent.objectSprite.agentColorDirty = true;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		if (this.gc.serverPlayer && this.agent.hasDanger)
		{
			this.agent.danger.DestroyMe(false);
		}
		if (this.gc.serverPlayer && this.agent.hasDangerMajorMinor)
		{
			this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
		}
		if (this.agent.localPlayer)
		{
			base.StartCoroutine(this.Possess2());
		}
		this.agent.possessingChanging = false;
	}

	private IEnumerator Possess2()
	{
		this.recentlyPossessed = true;
		yield return new WaitForSeconds(0.4f);
		this.recentlyPossessed = false;
		yield break;
	}

	private IEnumerator RecentlyDepossessed()
	{
		this.recentlyDepossessed = true;
		yield return new WaitForSeconds(0.2f);
		this.recentlyDepossessed = false;
		yield break;
	}

	public void DepossessStart(InvItem item, bool isDead)
	{
		this.haters.Clear();
		this.annoyeders.Clear();
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (Vector2.Distance(agent.tr.position, this.agent.tr.position) < agent.LOSRange / this.agent.hardToSeeFromDistance && agent != this.agent)
			{
				string rel = agent.relationships.GetRel(this.agent);
				if (rel == "Hateful" && agent.relationships.GetRelationship(this.agent).hasLOS)
				{
					this.haters.Add(agent);
				}
				if (rel == "Annoyed" && agent.relationships.GetRelationship(this.agent).hasLOS)
				{
					this.annoyeders.Add(agent);
				}
			}
			if (agent.slaveOwners.Contains(this.agent) && !agent.gotSlaveLegit)
			{
				agent.relationships.LeaveParty(this.agent);
				agent.job = "";
				agent.jobCode = jobType.None;
				agent.jobBig = "";
				agent.jobBigCode = jobType.None;
				agent.SetFollowing(null);
				agent.SetTraversable("");
				agent.killsForEmployer = 0;
			}
		}
		Debug.Log("HATERS: " + this.haters.Count.ToString());
		if (this.gc.serverPlayer)
		{
			this.Depossess(item, isDead);
		}
	}

	public void Depossess(InvItem item, bool isDead)
	{
		Debug.Log("DEPOSSESS");
		if ((!this.gc.serverPlayer || (this.agent.isPlayer != 0 && !this.agent.localPlayer)) && !this.gc.serverPlayer)
		{
			bool localPlayer = this.agent.localPlayer;
		}
		string agentName = this.agent.agentName;
		this.agent.enforcer = false;
		if (!this.customShapeShifter)
		{
			this.agent.agentHitboxScript.SetShirtless(true);
			this.agent.agentHitboxScript.SetPantsless(true);
			this.agent.agentHitboxScript.GetColorFromString("Red", "Eyes");
		}
		if (this.agent.localPlayer)
		{
			this.agent.specialAbilityIndicator.Revert();
			this.agent.mainGUI.characterSheetScript.ResetScrollBar();
		}
		if (this.agent.localPlayer)
		{
			this.gc.playerControl.player[this.agent.isPlayer - 1].statusEffects.ReleasedSpecialAbility();
		}
		bool flag = false;
		if (this.hasStatusEffect("Giant"))
		{
			flag = true;
		}
		InvItem invItem = null;
		if (this.agent.slaveOwners.Count > 0)
		{
			invItem = this.agent.inventory.FindItem("SlaveHelmet");
		}
		bool flag2 = false;
		if (this.agent.agentRealName == this.agent.gc.nameDB.GetName("FormerSlave", "Agent"))
		{
			flag2 = true;
		}
		Agent agent = null;
		if (this.gc.serverPlayer && !this.agent.FellInHole())
		{
			if (this.agent.agentName == "Custom")
			{
				agent = this.gc.spawnerMain.SpawnAgent(this.agent.tr.position, this.agent, this.agent.agentName, "DepossessedAgent", this.agent);
			}
			else
			{
				agent = this.gc.spawnerMain.SpawnAgent(this.agent.tr.position, this.agent, this.agent.agentName, "DepossessedAgent", this.agent);
			}
			agent.relationships.CopyImportantStats(this.agent);
			agent.formerPossessor = this.agent;
		}
		if (!this.agent.FellInHole())
		{
			this.agent.tr.position = this.gc.tileInfo.FindLocationNearLocation(this.agent.tr.position, this.agent, 0.32f, 0.96f, true, false);
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
		}
		if (agent != null)
		{
			agent.wasPossessed = true;
			this.gc.spawnerMain.SpawnParticleEffect("Hack2", agent.tr.position, 0f);
		}
		if (this.agent.oma.defaultSwimming)
		{
			this.agent.oma.defaultSwimming = false;
			this.agent.agentHitboxScript.SetupBodyStrings();
		}
		this.gc.audioHandler.Play(this.agent, "Depossess");
		if (this.agent.localPlayer)
		{
			this.agent.inventory.buffDisplay.RemoveSpecialAbility();
		}
		this.agent.inventory.equippedSpecialAbility = null;
		this.agent.specialAbility = "";
		this.agent.possessing = false;
		this.agent.wasPossessing = true;
		bool flag3 = false;
		bool flag4 = false;
		if (this.agent.invisible)
		{
			flag3 = true;
		}
		if (this.agent.confused)
		{
			flag4 = true;
		}
		if (this.hadSuperSpecialAbilityPossess)
		{
			this.hadSuperSpecialAbilityPossess = false;
			this.agent.oma.superSpecialAbility = true;
			if (!this.gc.serverPlayer)
			{
				this.agent.objectMult.CallCmdSetSuperSpecial(true);
			}
		}
		else
		{
			this.agent.oma.superSpecialAbility = false;
			if (!this.gc.serverPlayer)
			{
				this.agent.objectMult.CallCmdSetSuperSpecial(false);
			}
		}
		if (this.customShapeShifter)
		{
			this.agent.oma.superSpecialAbility = false;
			if (!this.gc.serverPlayer)
			{
				this.agent.objectMult.CallCmdSetSuperSpecial(false);
			}
		}
		if (this.customShapeShifter)
		{
			this.gc.spawnerMain.TransformAgent(this.agent, "Custom", "Possessing");
			if (this.agent.localPlayer)
			{
				this.agent.inventory.buffDisplay.AddSpecialAbility();
			}
			this.agent.statusEffects.GiveSpecialAbility("Possess");
		}
		else
		{
			this.gc.spawnerMain.TransformAgent(this.agent, "ShapeShifter", "Possessing");
		}
		if (flag3)
		{
			this.agent.SetInvisible(true);
		}
		base.StartCoroutine(this.Depossess2(agent));
		if (agent != null)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent2 = this.gc.agentList[i];
				if (agent2.slaveOwners.Contains(this.agent) && !agent2.gotSlaveLegit)
				{
					agent2.SetEmployer(null);
				}
			}
		}
		if (agent != null)
		{
			try
			{
				agent.relationships.CopyRelationships(this.agent);
			}
			catch
			{
				string text = "CopyRelationships Error in Depossess function: ";
				Agent agent3 = this.agent;
				string text2 = ((agent3 != null) ? agent3.ToString() : null);
				string text3 = " - ";
				Agent agent4 = agent;
				Debug.LogError(text + text2 + text3 + ((agent4 != null) ? agent4.ToString() : null));
			}
		}
		if (!this.gc.multiplayerMode)
		{
			this.agent.relationships.RestoreBackupRelationships(agent);
			if (this.agent.isPlayer == 1)
			{
				if (this.customShapeShifter)
				{
					this.gc.backupAgent1.agentName = "Custom";
				}
				else
				{
					this.gc.backupAgent1.agentName = "ShapeShifter";
				}
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent1);
				if (agent != null)
				{
					agent.relationships.CopySpecialInvDatabase(this.gc.backupAgent1);
				}
			}
			else if (this.agent.isPlayer == 2)
			{
				if (this.customShapeShifter)
				{
					this.gc.backupAgent2.agentName = "Custom";
				}
				else
				{
					this.gc.backupAgent2.agentName = "ShapeShifter";
				}
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent2);
				if (agent != null)
				{
					agent.relationships.CopySpecialInvDatabase(this.gc.backupAgent2);
				}
			}
			else if (this.agent.isPlayer == 3)
			{
				if (this.customShapeShifter)
				{
					this.gc.backupAgent3.agentName = "Custom";
				}
				else
				{
					this.gc.backupAgent3.agentName = "ShapeShifter";
				}
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent3);
				if (agent != null)
				{
					agent.relationships.CopySpecialInvDatabase(this.gc.backupAgent3);
				}
			}
			else if (this.agent.isPlayer == 4)
			{
				if (this.customShapeShifter)
				{
					this.gc.backupAgent4.agentName = "Custom";
				}
				else
				{
					this.gc.backupAgent4.agentName = "ShapeShifter";
				}
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent4);
				if (agent != null)
				{
					agent.relationships.CopySpecialInvDatabase(this.gc.backupAgent4);
				}
			}
		}
		else
		{
			if (agent != null)
			{
				this.agent.relationships.RestoreBackupRelationships(agent);
			}
			if (this.agent.playerColor == 1)
			{
				if (this.customShapeShifter)
				{
					this.gc.backupAgent1.agentName = "Custom";
				}
				else
				{
					this.gc.backupAgent1.agentName = "ShapeShifter";
				}
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent1);
				if (agent != null)
				{
					agent.relationships.CopySpecialInvDatabase(this.gc.backupAgent1);
				}
			}
			else if (this.agent.playerColor == 2)
			{
				if (this.customShapeShifter)
				{
					this.gc.backupAgent2.agentName = "Custom";
				}
				else
				{
					this.gc.backupAgent2.agentName = "ShapeShifter";
				}
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent2);
				if (agent != null)
				{
					agent.relationships.CopySpecialInvDatabase(this.gc.backupAgent2);
				}
			}
			else if (this.agent.playerColor == 3)
			{
				if (this.customShapeShifter)
				{
					this.gc.backupAgent3.agentName = "Custom";
				}
				else
				{
					this.gc.backupAgent3.agentName = "ShapeShifter";
				}
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent3);
				if (agent != null)
				{
					agent.relationships.CopySpecialInvDatabase(this.gc.backupAgent3);
				}
			}
			else if (this.agent.playerColor == 4)
			{
				if (this.customShapeShifter)
				{
					this.gc.backupAgent4.agentName = "Custom";
				}
				else
				{
					this.gc.backupAgent4.agentName = "ShapeShifter";
				}
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent4);
				if (agent != null)
				{
					agent.relationships.CopySpecialInvDatabase(this.gc.backupAgent4);
				}
			}
		}
		if (this.agent.localPlayer)
		{
			this.agent.mainGUI.HideInventory();
		}
		if (isDead && agent != null)
		{
			agent.health = 0f;
			if (this.agent.agentHitboxScript.wholeBodyAnim.transform.localScale.x == -1f)
			{
				agent.tr.eulerAngles = new Vector3(0f, 0f, 180f);
			}
			else
			{
				agent.tr.eulerAngles = new Vector3(0f, 0f, 0f);
			}
			try
			{
				agent.statusEffects.SetupDeath(null, false, true);
			}
			catch
			{
				string text4 = "SetupDeath Error in Depossess(): ";
				Agent agent5 = this.agent;
				string text5 = ((agent5 != null) ? agent5.ToString() : null);
				string text6 = " - ";
				Agent agent6 = agent;
				Debug.LogError(text4 + text5 + text6 + ((agent6 != null) ? agent6.ToString() : null));
			}
			agent.agentHitboxScript.UpdateAnim();
			if (agent.lightReal != null)
			{
				agent.lightReal.tr.localPosition = new Vector3(0f, -0.2f, 0f);
			}
		}
		if (agent != null)
		{
			agent.agentHitboxScript.headAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			agent.agentHitboxScript.bodyAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			agent.agentHitboxScript.armsAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			agent.agentHitboxScript.legsAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			if (!this.gc.ending.enabled)
			{
				agent.statusEffects.AddStatusEffect("Dizzy");
			}
			agent.agentHitboxScript.MustRefresh();
			agent.SetImageAngle();
			agent.AgentLateUpdate();
			agent.melee.MeleeLateUpdate();
			agent.gun.GunLateUpdate();
			agent.objectSprite.MouseExitAgent();
			agent.curPosition = agent.tr.position;
		}
		if (agent != null && !this.agent.oma.superSpecialAbility && !this.hasTrait("NoPossessHate"))
		{
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent7 = this.gc.agentList[j];
				if (Vector2.Distance(agent7.tr.position, this.agent.tr.position) < agent7.LOSRange / this.agent.hardToSeeFromDistance && agent7 != this.agent && agent7 != agent)
				{
					Relationship relationship = agent7.relationships.GetRelationship(agent);
					if (relationship != null && (agent7.movement.HasLOSAgent(agent) || (agent7.movement.HasLOSAgent360(agent) && agent7.inCombat)))
					{
						string initialRelType = relationship.initialRelType;
						if (agent != null)
						{
							string initialRelType2 = agent.relationships.GetRelationship(agent7).initialRelType;
							if (agent7.employer == this.agent)
							{
								base.StartCoroutine(this.EmployerDepossess(agent7, agent));
							}
							if (initialRelType == "Aligned" || initialRelType == "Loyal")
							{
								agent7.relationships.SetRelHate(agent, 0);
								agent.relationships.SetRelHate(agent7, 0);
								if (initialRelType == "Aligned")
								{
									agent7.relationships.SetRel(agent, "Aligned");
									agent.relationships.SetRel(agent7, "Aligned");
								}
								else if (initialRelType == "Loyal")
								{
									agent7.relationships.SetRel(agent, "Loyal");
									agent.relationships.SetRel(agent7, "Loyal");
								}
								this.haters.Add(agent7);
							}
							else
							{
								if (initialRelType != "Submissive" && initialRelType != "Hateful")
								{
									agent7.relationships.SetRelHate(agent, 0);
									agent7.relationships.SetRel(agent, initialRelType);
								}
								if (initialRelType2 != "Submissive" && initialRelType2 != "Hateful")
								{
									agent.relationships.SetRelHate(agent7, 0);
									agent.relationships.SetRel(agent7, initialRelType2);
								}
							}
						}
					}
				}
			}
		}
		if (this.gc.serverPlayer)
		{
			for (int k = 0; k < this.haters.Count; k++)
			{
				this.haters[k].relationships.SetRel(this.agent, "Hateful");
				this.haters[k].relationships.AddRelHate(this.agent, 5);
				this.agent.relationships.SetRel(this.haters[k], "Hateful");
				this.agent.relationships.AddRelHate(this.haters[k], 5);
			}
			for (int l = 0; l < this.annoyeders.Count; l++)
			{
				this.annoyeders[l].relationships.SetRel(this.agent, "Annoyed");
				this.annoyeders[l].relationships.SetStrikes(this.agent, 2);
			}
		}
		Debug.Log("Possession Check 2: " + this.tempTraitListFilled.ToString() + " - " + this.tempTraitListPossessed2.Count.ToString());
		if (this.tempTraitListFilled)
		{
			string text7 = "";
			while (this.tempTraitListPossessed2.Count > 0)
			{
				text7 = text7 + this.tempTraitListPossessed2[0].traitName + ", ";
				this.RemoveTrait(this.tempTraitListPossessed2[0].traitName, true);
				this.tempTraitListPossessed2.Remove(this.tempTraitListPossessed2[0]);
			}
			Debug.Log(string.Concat(new string[]
			{
				"Possession Check 3: ",
				this.TraitList.Count.ToString(),
				" - ",
				this.tempTraitListFilled.ToString(),
				" - ",
				this.tempTraitListPossessed2.Count.ToString(),
				" - ",
				text7
			}));
			if (this.TraitList.Count > 0)
			{
				int num = 0;
				while (this.TraitList.Count > 0 && num < 50)
				{
					this.RemoveTrait(this.TraitList[0].traitName);
					num++;
				}
			}
			this.TraitList.Clear();
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.myTraitDisplay.RefreshStatusEffectText();
			}
			string text8 = "";
			for (int m = 0; m < this.tempTraitList.Count; m++)
			{
				if (this.tempTraitList[m].addedInGame)
				{
					this.AddTrait(this.tempTraitList[m].traitName);
				}
				else
				{
					this.AddTrait(this.tempTraitList[m].traitName, true);
				}
				text8 = text8 + this.tempTraitList[m].traitName + ", ";
			}
			Debug.Log("Possession Check 4: " + this.tempTraitList.Count.ToString() + " - " + text8);
			this.tempTraitList.Clear();
			this.tempTraitListFilled = false;
			if (this.hasStatusEffect("Giant"))
			{
				this.RemoveStatusEffect("Giant");
			}
			if (this.hasStatusEffect("Shrunk"))
			{
				this.RemoveStatusEffect("Shrunk");
			}
			if (this.hasStatusEffect("AboveTheLaw") && this.hasTrait("Naked"))
			{
				this.RemoveStatusEffect("AboveTheLaw");
			}
			if (this.hasStatusEffect("Withdrawal"))
			{
				this.RemoveStatusEffect("Withdrawal", false);
			}
			if (this.hasStatusEffect("FeelingGood"))
			{
				this.RemoveStatusEffect("FeelingGood", false);
			}
			if (this.hasStatusEffect("ChargeLevel4"))
			{
				this.RemoveStatusEffect("ChargeLevel4", false);
			}
			if (this.hasStatusEffect("ChargeLevel3"))
			{
				this.RemoveStatusEffect("ChargeLevel3", false);
			}
			if (this.hasStatusEffect("ChargeLevel2"))
			{
				this.RemoveStatusEffect("ChargeLevel2", false);
			}
			if (this.hasStatusEffect("ChargeLevel1"))
			{
				this.RemoveStatusEffect("ChargeLevel1", false);
			}
			if (this.hasTrait("UpperCrusty"))
			{
				this.RemoveTrait("UpperCrusty");
			}
		}
		if (agent != null)
		{
			for (int n = 0; n < this.gc.agentList.Count; n++)
			{
				Agent agent8 = this.gc.agentList[n];
				bool enforcer = agent.enforcer;
				if (agent8.slaveOwners.Contains(this.agent) && !agent8.gotSlaveLegit)
				{
					agent8.slaveOwners.Remove(this.agent);
					this.agent.slavesOwned.Remove(agent8);
					agent8.slaveOwners.Add(agent);
					agent.slavesOwned.Add(agent8);
					agent8.SetEmployer(null);
					agent8.SetFollowing(agent);
					this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent8);
				}
			}
			if (flag2)
			{
				agent.agentRealName = this.agent.gc.nameDB.GetName("FormerSlave", "Agent");
			}
		}
		if (this.gc.serverPlayer)
		{
			if (agent != null)
			{
				if (invItem != null)
				{
					base.StartCoroutine(this.ExchangeSlaveHelmet(agent, invItem));
				}
				bool flag5 = false;
				for (int num2 = 0; num2 < this.agent.slaveOwners.Count; num2++)
				{
					agent.slaveOwners.Add(this.agent.slaveOwners[num2]);
					this.agent.slaveOwners[num2].slavesOwned.Add(agent);
				}
				if (flag5)
				{
					this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
				}
			}
			if (this.agent.slaveOwners.Count > 0)
			{
				this.agent.ClearSlaveOwners();
				this.gc.playerAgent.objectMult.ChangeSlaveOwners(this.agent);
			}
		}
		else if (!this.gc.serverPlayer && this.agent.inventory.equippedArmorHead != null && this.agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
		{
			this.agent.inventory.equippedArmorHead = null;
		}
		if (this.agent.localPlayer && !this.agent.inventory.DetermineIfCanUseWeapon(this.agent.inventory.equippedWeapon))
		{
			this.agent.inventory.EquipWeapon(this.agent.inventory.fist);
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && agent != null && !agent.zombified)
		{
			for (int num3 = 0; num3 < this.gc.playerAgentList.Count; num3++)
			{
				try
				{
					if (Vector2.Distance(agent.tr.position, this.gc.playerAgentList[num3].tr.position) < agent.LOSRange / this.gc.playerAgentList[num3].hardToSeeFromDistance && agent.movement.HasLOSPosition360(this.gc.playerAgentList[num3].tr.position))
					{
						if (!this.agent.statusEffects.hasTrait("NoPossessHate") && !this.agent.oma.superSpecialAbility)
						{
							this.gc.playerAgentList[num3].relationships.GetRelationship(agent).SetRelType("Hateful");
							this.gc.playerAgentList[num3].relationships.AddRelHate(agent, 5);
							agent.relationships.GetRelationship(this.gc.playerAgentList[num3]).SetRelType("Hateful");
							agent.relationships.AddRelHate(this.gc.playerAgentList[num3], 5);
						}
						else
						{
							this.gc.playerAgentList[num3].relationships.GetRelationship(agent).SetRelType("Neutral");
							this.gc.playerAgentList[num3].relationships.SetRelHate(agent, 0);
							agent.relationships.GetRelationship(this.gc.playerAgentList[num3]).SetRelType("Neutral");
							agent.relationships.SetRelHate(this.gc.playerAgentList[num3], 0);
						}
					}
				}
				catch
				{
					string text9 = "Error setting Depossessed Hate: ";
					Agent agent9 = this.gc.playerAgentList[num3];
					string text10 = ((agent9 != null) ? agent9.ToString() : null);
					string text11 = " - ";
					Agent agent10 = agent;
					Debug.LogError(text9 + text10 + text11 + ((agent10 != null) ? agent10.ToString() : null));
				}
			}
		}
		if (this.agent.oma.superSpecialAbility || this.hasTrait("PossessShorterCooldown"))
		{
			this.agent.inventory.equippedSpecialAbility.invItemCount = 2;
		}
		else
		{
			this.agent.inventory.equippedSpecialAbility.invItemCount = 5;
		}
		this.agent.FindSpeed();
		if (agentName == "Zombie" && this.gc.serverPlayer && this.agent.danger != null && !this.agent.hasDangerMajorMinor)
		{
			this.agent.danger.DestroyLate();
		}
		if (this.gc.serverPlayer && this.agent.hasDangerMajorMinor)
		{
			this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
		}
		if (flag)
		{
			base.StartCoroutine(this.BecomeNormal());
		}
		if (flag4)
		{
			this.agent.confused = true;
		}
		if (this.customShapeShifter)
		{
			this.agent.agentHitboxScript.GetColorFromString(this.agent.customCharacterData.eyesColorName, "Eyes");
		}
		this.agent.usesNewHead = false;
		this.agent.objectSprite.agentColorDirty = true;
		this.agent.gun.arm2Sprite.SetSprite("Arm");
		this.agent.melee.arm2Sprite.SetSprite("Arm");
		this.agent.melee.realArm2Sprite.SetSprite("Arm");
		this.agent.melee.realArm2HSprite.SetSprite("Arm");
		this.agent.hasSpecialAbilityArm2 = false;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		if (agent != null && !agent.dead)
		{
			agent.agentSpriteContainer.rotation = Quaternion.identity;
			agent.agentSpriteTransform.rotation = Quaternion.identity;
			agent.agentItemColliderTr.rotation = Quaternion.identity;
			if (!this.gc.consoleVersion)
			{
				agent.agentMouseBoxTr.rotation = Quaternion.identity;
			}
			if (this.agent.isPlayer > 0)
			{
				agent.interactionHelper.tr.rotation = Quaternion.identity;
			}
		}
		if (this.agent.localPlayer)
		{
			base.StartCoroutine(this.RecentlyDepossessed());
		}
		this.agent.possessingChanging = false;
	}

	private IEnumerator Depossess2(Agent depossessedAgent)
	{
		yield return null;
		this.agent.wasPossessing = false;
		if (depossessedAgent != null)
		{
			depossessedAgent.agentHitboxScript.headAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			depossessedAgent.agentHitboxScript.bodyAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			depossessedAgent.agentHitboxScript.armsAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			depossessedAgent.agentHitboxScript.legsAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			if (this.customShapeShifter && !this.agent.oma.superSpecialAbility && !this.hasTrait("NoPossessHate"))
			{
				depossessedAgent.relationships.SetRel(this.agent, "Hateful");
				depossessedAgent.relationships.AddRelHate(this.agent, 5);
			}
		}
		yield return new WaitForSeconds(1f);
		if (!this.agent.possessing)
		{
			this.previousChargeLevel = "";
			this.previousChargeTime = 0;
			this.previousAddictTime = -10;
		}
		yield break;
	}

	private IEnumerator EmployerDepossess(Agent curAgent, Agent depossessedAgent)
	{
		yield return null;
		try
		{
			string initialRelType = curAgent.relationships.GetRelationship(depossessedAgent).initialRelType;
			if (initialRelType == "Aligned" || initialRelType == "Loyal")
			{
				curAgent.relationships.SetRel(this.agent, "Hateful");
				curAgent.relationships.AddRelHate(this.agent, 5);
				this.agent.relationships.SetRel(curAgent, "Hateful");
				this.agent.relationships.AddRelHate(curAgent, 5);
			}
			yield break;
		}
		catch
		{
			yield break;
		}
		yield break;
	}

	public void PossessClientLight(string agentType)
	{
		this.RemoveTrait("Diminutive");
		this.RemoveTrait("Naked");
		this.RemoveTrait("NoFollowers");
		if (this.agent.agentOriginalName == "Custom")
		{
			this.RemoveOriginalTraits();
		}
		this.agent.agentHitboxScript.SetShirtless(false);
		this.agent.agentHitboxScript.SetPantsless(false);
		this.agent.possessing = true;
		this.gc.spawnerMain.TransformAgent(this.agent, agentType, "Possessing");
		this.agent.agentHitboxScript.SetupBodyStrings();
		this.agent.agentHitboxScript.GetColorFromString("Red", "Eyes");
		this.agent.objectSprite.agentColorDirty = true;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
	}

	public void WerewolfTransformStart()
	{
		this.haters.Clear();
		this.annoyeders.Clear();
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (Vector2.Distance(agent.tr.position, this.agent.tr.position) < agent.LOSRange / this.agent.hardToSeeFromDistance)
			{
				string rel = agent.relationships.GetRel(this.agent);
				if (rel == "Hateful")
				{
					if (agent.relationships.GetRelationship(this.agent).hasLOS)
					{
						this.haters.Add(agent);
					}
				}
				else if (rel == "Annoyed" && agent.relationships.GetRelationship(this.agent).hasLOS)
				{
					this.annoyeders.Add(agent);
				}
			}
		}
		if ((this.agent.dead && !this.agent.teleporting && !this.agent.FellInHole()) || this.agent.ghost)
		{
			Debug.Log("CANCEL WEREWOLF TRANSFORM 1");
			return;
		}
		if (this.gc.serverPlayer)
		{
			this.WerewolfTransform();
		}
		this.agent.objectMult.SpecialAbility("WerewolfTransform", null);
	}

	public void WerewolfTransform()
	{
		if ((this.agent.dead && !this.agent.teleporting && !this.agent.FellInHole()) || this.agent.ghost)
		{
			Debug.Log("CANCEL WEREWOLF TRANSFORM 2");
			return;
		}
		string text = "WEREWOLF TRANSFORM: ";
		Agent agent = this.agent;
		Debug.Log(text + ((agent != null) ? agent.ToString() : null));
		bool flag = false;
		if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
		{
			flag = true;
		}
		this.ExitBox(false);
		this.storedTransformHealth = this.agent.health;
		if (this.agent.localPlayer)
		{
			this.gc.playerControl.player[this.agent.isPlayer - 1].statusEffects.ReleasedSpecialAbility();
		}
		if (this.hasStatusEffect("ChargeLevel4"))
		{
			this.previousChargeLevel = "ChargeLevel4";
		}
		else if (this.hasStatusEffect("ChargeLevel3"))
		{
			this.previousChargeLevel = "ChargeLevel3";
		}
		else if (this.hasStatusEffect("ChargeLevel2"))
		{
			this.previousChargeLevel = "ChargeLevel2";
		}
		else if (this.hasStatusEffect("ChargeLevel1"))
		{
			this.previousChargeLevel = "ChargeLevel1";
		}
		if (this.previousChargeLevel != "")
		{
			foreach (StatusEffect statusEffect in this.StatusEffectList)
			{
				if (statusEffect != null && statusEffect.statusEffectName.Contains("ChargeLevel"))
				{
					this.previousChargeTime = statusEffect.curTime;
				}
			}
		}
		if (this.hasStatusEffect("FeelingGood"))
		{
			using (List<StatusEffect>.Enumerator enumerator = this.StatusEffectList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					StatusEffect statusEffect2 = enumerator.Current;
					if (statusEffect2 != null && statusEffect2.statusEffectName.Contains("FeelingGood"))
					{
						this.previousAddictTime = statusEffect2.curTime;
					}
				}
				goto IL_0236;
			}
		}
		if (this.hasStatusEffect("Withdrawal"))
		{
			this.previousAddictTime = -5;
		}
		IL_0236:
		int enduranceStatMod = this.agent.enduranceStatMod;
		float z = this.agent.tr.eulerAngles.z;
		if (this.agent.localPlayer)
		{
			this.agent.mainGUI.characterSheetScript.ResetScrollBar();
		}
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
		this.gc.audioHandler.Play(this.agent, "WerewolfTransform");
		if (this.agent.localPlayer)
		{
			this.agent.inventory.buffDisplay.RemoveSpecialAbility();
		}
		this.agent.inventory.equippedSpecialAbility = null;
		this.agent.specialAbility = "";
		this.tempTraitList.Clear();
		for (int i = 0; i < this.TraitList.Count; i++)
		{
			if (!this.hasStatusEffect(this.TraitList[i].traitName))
			{
				this.tempTraitList.Add(this.TraitList[i]);
			}
		}
		this.tempTraitListFilled = true;
		this.RemoveTrait("KnockbackMore");
		if (!this.agent.transforming)
		{
			this.agent.transforming = true;
			if (!this.gc.multiplayerMode)
			{
				if (this.agent.isPlayer == 0)
				{
					for (int j = 0; j < this.gc.backupAgent0.Count; j++)
					{
						if (this.gc.backupAgent0[j].availableBackupAgent)
						{
							this.gc.backupAgent0[j].availableBackupAgent = false;
							this.agent.myBackupAgent = this.gc.backupAgent0[j];
							break;
						}
					}
					this.agent.myBackupAgent.relationships.CopyImportantStats(this.agent);
					this.agent.myBackupAgent.relationships.CopyRelationships(this.agent);
				}
				else if (this.agent.isPlayer == 1)
				{
					this.gc.backupAgent1.relationships.CopyImportantStats(this.agent);
					this.gc.backupAgent1.relationships.CopyRelationships(this.agent);
				}
				else if (this.agent.isPlayer == 2)
				{
					this.gc.backupAgent2.relationships.CopyImportantStats(this.agent);
					this.gc.backupAgent2.relationships.CopyRelationships(this.agent);
				}
				else if (this.agent.isPlayer == 3)
				{
					this.gc.backupAgent3.relationships.CopyImportantStats(this.agent);
					this.gc.backupAgent3.relationships.CopyRelationships(this.agent);
				}
				else if (this.agent.isPlayer == 4)
				{
					this.gc.backupAgent4.relationships.CopyImportantStats(this.agent);
					this.gc.backupAgent4.relationships.CopyRelationships(this.agent);
				}
			}
			else if (this.agent.isPlayer == 0)
			{
				for (int k = 0; k < this.gc.backupAgent0.Count; k++)
				{
					if (this.gc.backupAgent0[k].availableBackupAgent)
					{
						this.gc.backupAgent0[k].availableBackupAgent = false;
						this.agent.myBackupAgent = this.gc.backupAgent0[k];
						break;
					}
				}
				this.agent.myBackupAgent.relationships.CopyImportantStats(this.agent);
				this.agent.myBackupAgent.relationships.CopyRelationships(this.agent);
			}
			else if (this.agent.playerColor == 1)
			{
				this.gc.backupAgent1.relationships.CopyImportantStats(this.agent);
				this.gc.backupAgent1.relationships.CopyRelationships(this.agent);
			}
			else if (this.agent.playerColor == 2)
			{
				this.gc.backupAgent2.relationships.CopyImportantStats(this.agent);
				this.gc.backupAgent2.relationships.CopyRelationships(this.agent);
			}
			else if (this.agent.playerColor == 3)
			{
				this.gc.backupAgent3.relationships.CopyImportantStats(this.agent);
				this.gc.backupAgent3.relationships.CopyRelationships(this.agent);
			}
			else if (this.agent.playerColor == 4)
			{
				this.gc.backupAgent4.relationships.CopyImportantStats(this.agent);
				this.gc.backupAgent4.relationships.CopyRelationships(this.agent);
			}
		}
		bool flag2 = false;
		bool flag3 = false;
		if (this.agent.invisible)
		{
			flag2 = true;
		}
		if (this.agent.confused)
		{
			flag3 = true;
		}
		if (this.agent.agentOriginalName == "Custom")
		{
			if (this.agent.localPlayer)
			{
				this.RemoveOriginalTraits();
			}
			else
			{
				List<Trait> list = new List<Trait>();
				for (int l = 0; l < this.TraitList.Count; l++)
				{
					Unlock unlock = this.gc.unlocks.GetUnlock(this.TraitList[l].traitName, "Trait");
					if (unlock != null && unlock.onlyInCharacterCreation)
					{
						list.Add(this.TraitList[l]);
					}
				}
				while (list.Count > 0)
				{
					this.RemoveTrait(list[0].traitName);
					list.Remove(list[0]);
				}
			}
		}
		if (this.gc.serverPlayer)
		{
			this.agent.oma.NetworkoriginalName = this.agent.agentName;
		}
		this.gc.spawnerMain.TransformAgent(this.agent, "WerewolfB", "Transforming");
		this.agent.agentHitboxScript.GetColorFromString("White", "Body");
		this.agent.agentHitboxScript.hasSetup = false;
		this.agent.agentHitboxScript.StartSetup2();
		this.agent.agentHitboxScript.prevDir = "";
		this.agent.agentHitboxScript.SetupFeatures();
		if (flag2)
		{
			this.agent.SetInvisible(true);
		}
		if (flag)
		{
			if (this.agent.isPlayer != 0)
			{
				this.agent.mainGUI.invInterface.justPressedAttackOnInterface = true;
			}
			this.agent.SetEndurance(this.agent.enduranceStatMod);
		}
		if (this.gc.serverPlayer)
		{
			for (int m = 0; m < this.haters.Count; m++)
			{
				this.haters[m].relationships.SetRel(this.agent, "Hateful");
				this.haters[m].relationships.AddRelHate(this.agent, 5);
				this.agent.relationships.SetRel(this.haters[m], "Hateful");
				this.agent.relationships.AddRelHate(this.haters[m], 5);
			}
			for (int n = 0; n < this.annoyeders.Count; n++)
			{
				this.annoyeders[n].relationships.SetRel(this.agent, "Annoyed");
				this.annoyeders[n].relationships.SetStrikes(this.agent, 2);
			}
		}
		if (flag)
		{
			this.AddStatusEffect("WerewolfEffect");
		}
		if (flag)
		{
			if (this.agent.inventory.equippedWeapon.invItemName != "Fist")
			{
				this.agent.inventory.ChooseWeapon();
			}
			this.agent.SetEndurance(enduranceStatMod);
		}
		this.agent.health = this.storedTransformHealth;
		this.agent.cantShowHealthBar = 1f;
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.agent.healthBar.StartChange();
		}
		else if (this.agent.isPlayer > 0 && !this.agent.localPlayer && this.agent.agentHealthBar != null)
		{
			this.agent.agentHealthBar.ChangeHealth();
		}
		this.agent.inventory.fist.hitSoundType = "WerewolfSlash";
		if (flag && this.agent.isPlayer != 0)
		{
			this.gc.loadLevel.SetNewLightingRenderer(1f, 0f, 0f, 1f, 0.1f);
			this.gc.loadLevel.SetNewLightingAmbient(66, 0, 0, byte.MaxValue);
			for (int num = 0; num < this.gc.lightRealsAmbientList.Count; num++)
			{
				LightReal lightReal = this.gc.lightRealsAmbientList[num];
				lightReal.originalColor = lightReal.lightReal2Color;
				Color32 color = lightReal.fancyLight.Color;
				lightReal.lightReal2Color = new Color32(159, 0, 0, color.a);
				lightReal.fancyLight.Color = lightReal.lightReal2Color;
				lightReal.fancyLight.mustForceUpdate = true;
			}
		}
		if (this.gc.serverPlayer && this.agent.hasDanger)
		{
			this.agent.danger.DestroyMe(false);
		}
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
		}
		base.StartCoroutine(this.WerewolfTransform2(z));
		this.agent.FindSpeed();
		this.agent.noEnforcerAlert = true;
		this.agent.oma.mustBeGuilty = true;
		this.agent.combat.canTakeDrugs = false;
		if (this.gc.serverPlayer && this.agent.isPlayer == 0)
		{
			this.ChangeHealth(1000f);
			this.agent.modLeashes = 0;
		}
		if (this.agent.oma.secretWerewolf && this.gc.serverPlayer)
		{
			this.agent.SetDefaultGoal("WanderFar");
		}
		if (flag3)
		{
			this.agent.confused = true;
		}
		this.agent.objectSprite.agentColorDirty = true;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		bool flag4 = false;
		for (int num2 = 0; num2 < this.gc.playerAgentList.Count; num2++)
		{
			if (this.gc.playerAgentList[num2].bigQuest == "Vampire")
			{
				flag4 = true;
			}
		}
		if (flag4)
		{
			this.agent.noBigQuestMarker = false;
			this.agent.isBigQuestObject = true;
			this.agent.SpawnNewMapMarker();
			return;
		}
		if (this.agent.oma.secretWerewolf && this.agent.nonQuestObjectMarker != null && !this.agent.nonQuestObjectMarker.isBigQuestMarker)
		{
			global::UnityEngine.Object.Destroy(this.agent.nonQuestObjectMarker.gameObject);
		}
	}

	private IEnumerator WerewolfTransform2(float myAngle)
	{
		yield return null;
		this.agent.tr.eulerAngles = new Vector3(0f, 0f, myAngle);
		this.agent.playerDir = this.agent.movement.FindAngle8Dir(myAngle);
		this.agent.agentHitboxScript.UpdateAnim();
		yield return null;
		this.agent.tr.eulerAngles = new Vector3(0f, 0f, myAngle);
		this.agent.playerDir = this.agent.movement.FindAngle8Dir(myAngle);
		this.agent.agentHitboxScript.UpdateAnim();
		yield break;
	}

	public void WerewolfTransformBackStart(bool isDead)
	{
		this.haters.Clear();
		this.annoyeders.Clear();
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (Vector2.Distance(agent.tr.position, this.agent.tr.position) < agent.LOSRange / this.agent.hardToSeeFromDistance && agent != this.agent)
			{
				string rel = agent.relationships.GetRel(this.agent);
				if (rel == "Hateful" && agent.relationships.GetRelationship(this.agent).hasLOS)
				{
					this.haters.Add(agent);
				}
				if (rel == "Annoyed" && agent.relationships.GetRelationship(this.agent).hasLOS)
				{
					this.annoyeders.Add(agent);
				}
			}
		}
		if (this.gc.serverPlayer || (isDead && this.agent.localPlayer))
		{
			this.WerewolfTransformBack(isDead);
		}
	}

	public void WerewolfTransformBack(bool isDead)
	{
		Debug.Log("WEREWOLF TRANSFORM BACK");
		bool flag = false;
		if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
		{
			flag = true;
		}
		if (flag)
		{
			this.ExitBox(false);
		}
		this.storedTransformHealth = this.agent.health;
		if (this.agent.localPlayer)
		{
			this.gc.playerControl.player[this.agent.isPlayer - 1].statusEffects.ReleasedSpecialAbility();
		}
		float z = this.agent.tr.eulerAngles.z;
		if (this.agent.localPlayer)
		{
			this.agent.mainGUI.characterSheetScript.ResetScrollBar();
		}
		this.agent.usesNewHead = false;
		this.agent.beast = false;
		this.agent.preventsMindControl = false;
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
		this.gc.audioHandler.Play(this.agent, "WerewolfTransformBack");
		if (this.agent.localPlayer)
		{
			this.agent.inventory.buffDisplay.RemoveSpecialAbility();
		}
		bool flag2 = false;
		bool flag3 = false;
		if (this.agent.invisible)
		{
			flag2 = true;
		}
		if (this.agent.confused)
		{
			flag3 = true;
		}
		if (this.agent.isPlayer == 0)
		{
			this.agent.agentName = this.agent.oma.originalName;
			this.gc.spawnerMain.TransformAgent(this.agent, this.agent.oma.originalName, "Possessing");
			this.agent.usesNewHead = false;
			this.agent.agentHitboxScript.SetWBSprites();
		}
		else if (this.agent.oma.originalName == "Custom")
		{
			if (!this.gc.multiplayerMode)
			{
				if (this.agent.isPlayer == 0)
				{
					this.agent.customCharacterData = this.agent.myBackupAgent.customCharacterData;
				}
				else if (this.agent.isPlayer == 1)
				{
					this.agent.customCharacterData = this.gc.backupAgent1.customCharacterData;
				}
				else if (this.agent.isPlayer == 2)
				{
					this.agent.customCharacterData = this.gc.backupAgent2.customCharacterData;
				}
				else if (this.agent.isPlayer == 3)
				{
					this.agent.customCharacterData = this.gc.backupAgent3.customCharacterData;
				}
				else if (this.agent.isPlayer == 4)
				{
					this.agent.customCharacterData = this.gc.backupAgent4.customCharacterData;
				}
			}
			else if (this.agent.playerColor == 0)
			{
				this.agent.customCharacterData = this.agent.myBackupAgent.customCharacterData;
			}
			else if (this.agent.playerColor == 1)
			{
				this.agent.customCharacterData = this.gc.backupAgent1.customCharacterData;
			}
			else if (this.agent.playerColor == 2)
			{
				this.agent.customCharacterData = this.gc.backupAgent2.customCharacterData;
			}
			else if (this.agent.playerColor == 3)
			{
				this.agent.customCharacterData = this.gc.backupAgent3.customCharacterData;
			}
			else if (this.agent.playerColor == 4)
			{
				this.agent.customCharacterData = this.gc.backupAgent4.customCharacterData;
			}
			this.gc.spawnerMain.TransformAgent(this.agent, "Custom", "Possessing");
			this.agent.statusEffects.GiveSpecialAbility("WerewolfTransform");
		}
		else
		{
			this.gc.spawnerMain.TransformAgent(this.agent, "Werewolf", "Possessing");
		}
		if (flag2)
		{
			this.agent.SetInvisible(true);
		}
		if (!this.gc.multiplayerMode)
		{
			this.agent.relationships.RestoreBackupRelationships(this.agent);
			if (this.agent.isPlayer == 0)
			{
				this.agent.relationships.CopyImportantStats(this.agent.myBackupAgent, false);
				this.agent.myBackupAgent.availableBackupAgent = true;
				this.agent.myBackupAgent = null;
			}
			else if (this.agent.isPlayer == 1)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent1, false);
			}
			else if (this.agent.isPlayer == 2)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent2, false);
			}
			else if (this.agent.isPlayer == 3)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent3, false);
			}
			else if (this.agent.isPlayer == 4)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent4, false);
			}
		}
		else
		{
			this.agent.relationships.RestoreBackupRelationships(this.agent);
			if (this.agent.playerColor == 0)
			{
				if (this.agent.myBackupAgent != null)
				{
					this.agent.relationships.CopyImportantStats(this.agent.myBackupAgent, false);
					this.agent.myBackupAgent.availableBackupAgent = true;
					this.agent.myBackupAgent = null;
				}
			}
			else if (this.agent.playerColor == 1)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent1, false);
			}
			else if (this.agent.playerColor == 2)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent2, false);
			}
			else if (this.agent.playerColor == 3)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent3, false);
			}
			else if (this.agent.playerColor == 4)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent4, false);
			}
		}
		this.agent.agentHitboxScript.SetupBodyStrings();
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.haters.Count; i++)
			{
				this.haters[i].relationships.SetRel(this.agent, "Hateful");
				this.haters[i].relationships.AddRelHate(this.agent, 5);
				this.agent.relationships.SetRel(this.haters[i], "Hateful");
				this.agent.relationships.AddRelHate(this.haters[i], 5);
			}
			for (int j = 0; j < this.annoyeders.Count; j++)
			{
				this.annoyeders[j].relationships.SetRel(this.agent, "Annoyed");
				this.annoyeders[j].relationships.SetStrikes(this.agent, 2);
			}
		}
		if (this.tempTraitListFilled)
		{
			this.RemoveStatusEffect("ResistDamageLarge");
			this.RemoveTrait("Bloodlust", true);
			this.RemoveTrait("LongLunge", true);
			this.RemoveTrait("CantInteract", true);
			this.RemoveTrait("CantSpeakEnglish", true);
			this.RemoveTrait("Unlikeable", true);
			this.RemoveTrait("CantUseWeapons2", true);
			this.RemoveTrait("KnockbackLess2", true);
			this.RemoveTrait("KnockWeapons", true);
			for (int k = 0; k < this.tempTraitList.Count; k++)
			{
				if (this.tempTraitList[k].addedInGame)
				{
					this.AddTrait(this.tempTraitList[k].traitName);
				}
				else
				{
					this.AddTrait(this.tempTraitList[k].traitName, true);
				}
			}
			this.tempTraitList.Clear();
			this.tempTraitListFilled = false;
		}
		if (!isDead)
		{
			this.agent.health = this.storedTransformHealth;
			this.agent.cantShowHealthBar = 1f;
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.agent.healthBar.StartChange();
			}
			else if (this.agent.isPlayer > 0 && !this.agent.localPlayer && this.agent.agentHealthBar != null)
			{
				this.agent.agentHealthBar.ChangeHealth();
			}
			base.StartCoroutine(this.WerewolfTransformBack2(z));
		}
		else
		{
			this.agent.health = 0f;
			this.agent.transforming = false;
			if (this.agent.isPlayer == 0 && this.agent.dead && !this.gc.serverPlayer)
			{
				base.StartCoroutine(this.WerewolfTransformBack2(z));
			}
		}
		this.agent.wasTransforming = true;
		if (flag3)
		{
			this.agent.confused = true;
		}
		this.agent.inventory.fist.hitSoundType = "Normal";
		bool flag4 = true;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			for (int l = 0; l < this.gc.playerAgentList.Count; l++)
			{
				if (this.gc.playerAgentList[l].agentName == "WerewolfB")
				{
					flag4 = false;
					break;
				}
			}
		}
		if (flag && this.agent.isPlayer != 0 && flag4)
		{
			this.gc.loadLevel.SetNewLightingRenderer(-1f, -1f, -1f, -1f, 0.1f);
			this.gc.loadLevel.SetNewLightingAmbient(99, 99, 99, 99);
			for (int m = 0; m < this.gc.lightRealsAmbientList.Count; m++)
			{
				LightReal lightReal = this.gc.lightRealsAmbientList[m];
				lightReal.lightReal2Color = lightReal.originalColor;
				lightReal.fancyLight.Color = lightReal.lightReal2Color;
				lightReal.fancyLight.mustForceUpdate = true;
			}
		}
		if (this.gc.serverPlayer)
		{
			if (this.agent.danger != null && !this.agent.hasDangerMajorMinor)
			{
				this.agent.danger.DestroyLate();
			}
			if (this.gc.serverPlayer && this.agent.hasDangerMajorMinor)
			{
				this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
			}
		}
		this.agent.FindSpeed();
		this.agent.noEnforcerAlert = false;
		this.previousChargeLevel = "";
		this.previousChargeTime = 0;
		this.previousAddictTime = -10;
		this.agent.objectSprite.agentColorDirty = true;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
	}

	public IEnumerator WerewolfTransformBack2(float myAngle)
	{
		yield return null;
		this.agent.transforming = false;
		this.agent.wasTransforming = false;
		if (!this.agent.finishedLevel && !this.agent.dead && !this.agent.FellInHole() && (this.agent.localPlayer || (this.gc.serverPlayer && this.agent.isPlayer == 0)))
		{
			if (!this.agent.oma.superSpecialAbility && !this.hasTrait("WerewolfNoDizzy") && !this.gc.ending.enabled)
			{
				this.AddStatusEffect("DizzyB", true, true);
			}
			if (this.agent.oma.superSpecialAbility || this.hasTrait("WerewolfShorterCooldown"))
			{
				this.agent.inventory.equippedSpecialAbility.invItemCount = 10;
			}
			else
			{
				this.agent.inventory.equippedSpecialAbility.invItemCount = 20;
			}
			if (this.agent.localPlayer && this.agent.inventory.buffDisplay != null && this.agent.localPlayer && this.agent.inventory.buffDisplay.specialAbilitySlot != null)
			{
				this.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
			}
		}
		if (this.agent.isPlayer == 0 && this.agent.dead && !this.gc.serverPlayer)
		{
			while (this.agent.agentHitboxScript.hairType == "WerewolfHead")
			{
				yield return null;
			}
			this.agent.usesNewHead = false;
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.SetWBSprites();
			this.agent.objectSprite.SetRenderer("Off");
			this.agent.objectSprite.RefreshRenderer();
			this.agent.agentSpriteContainer.rotation = Quaternion.identity;
			this.agent.agentSpriteTransform.rotation = Quaternion.identity;
			this.agent.agentItemColliderTr.rotation = Quaternion.identity;
			if (!this.gc.consoleVersion)
			{
				this.agent.agentMouseBoxTr.rotation = Quaternion.identity;
			}
			if (this.agent.isPlayer > 0)
			{
				this.agent.interactionHelper.tr.rotation = Quaternion.identity;
			}
		}
		else if (!this.gc.serverPlayer)
		{
			while (this.agent.agentHitboxScript.hairType == "WerewolfHead")
			{
				yield return null;
			}
			this.agent.usesNewHead = false;
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.SetWBSprites();
			this.agent.objectSprite.SetRenderer("Off");
			this.agent.objectSprite.RefreshRenderer();
		}
		this.agent.tr.eulerAngles = new Vector3(0f, 0f, myAngle);
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		this.gc.quests.AddBigQuestPoints(this.agent, "BloodlustRevert");
		yield break;
	}

	public void MechTransformStart(Agent chosenMech)
	{
		if ((this.agent.dead && !this.agent.teleporting && !this.agent.FellInHole()) || this.agent.ghost)
		{
			Debug.Log("CANCEL MECH TRANSFORM 1");
			return;
		}
		if (this.gc.serverPlayer)
		{
			this.MechTransform(chosenMech);
		}
		this.agent.objectMult.SpecialAbility("MechTransform", chosenMech);
	}

	public void MechTransform(Agent chosenMech)
	{
		if ((this.agent.dead && !this.agent.teleporting && !this.agent.FellInHole()) || this.agent.ghost)
		{
			Debug.Log("CANCEL MECH TRANSFORM 2");
			return;
		}
		string text = "MECH TRANSFORM: ";
		Agent agent = this.agent;
		Debug.Log(text + ((agent != null) ? agent.ToString() : null));
		if (this.agent.agentName == "Custom")
		{
			this.customShapeShifter = true;
			this.customShapeShifterOriginalName = this.agent.agentRealName;
		}
		bool flag = false;
		if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
		{
			flag = true;
		}
		this.ExitBox(false);
		this.storedTransformHealth = this.agent.health;
		if (this.agent.localPlayer)
		{
			this.gc.playerControl.player[this.agent.isPlayer - 1].statusEffects.ReleasedSpecialAbility();
		}
		int enduranceStatMod = this.agent.enduranceStatMod;
		float z = this.agent.tr.eulerAngles.z;
		if (this.agent.localPlayer)
		{
			this.agent.mainGUI.characterSheetScript.ResetScrollBar();
		}
		if (this.hasStatusEffect("ChargeLevel4"))
		{
			this.previousChargeLevel = "ChargeLevel4";
		}
		else if (this.hasStatusEffect("ChargeLevel3"))
		{
			this.previousChargeLevel = "ChargeLevel3";
		}
		else if (this.hasStatusEffect("ChargeLevel2"))
		{
			this.previousChargeLevel = "ChargeLevel2";
		}
		else if (this.hasStatusEffect("ChargeLevel1"))
		{
			this.previousChargeLevel = "ChargeLevel1";
		}
		if (this.previousChargeLevel != "")
		{
			foreach (StatusEffect statusEffect in this.StatusEffectList)
			{
				if (statusEffect != null && statusEffect.statusEffectName.Contains("ChargeLevel"))
				{
					this.previousChargeTime = statusEffect.curTime;
				}
			}
		}
		if (this.hasStatusEffect("FeelingGood"))
		{
			using (List<StatusEffect>.Enumerator enumerator = this.StatusEffectList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					StatusEffect statusEffect2 = enumerator.Current;
					if (statusEffect2 != null && statusEffect2.statusEffectName.Contains("FeelingGood"))
					{
						this.previousAddictTime = statusEffect2.curTime;
					}
				}
				goto IL_02A9;
			}
		}
		if (this.hasStatusEffect("Withdrawal"))
		{
			this.previousAddictTime = -5;
		}
		IL_02A9:
		this.gc.audioHandler.Play(this.agent, "EnterMech");
		if (this.agent.localPlayer)
		{
			this.agent.inventory.buffDisplay.RemoveSpecialAbility();
			this.agent.specialAbilityIndicator.Revert();
		}
		this.agent.inventory.equippedSpecialAbility = null;
		this.agent.specialAbility = "";
		this.tempTraitList.Clear();
		for (int i = 0; i < this.TraitList.Count; i++)
		{
			if (!this.hasStatusEffect(this.TraitList[i].traitName))
			{
				this.tempTraitList.Add(this.TraitList[i]);
			}
		}
		this.tempTraitListFilled = true;
		this.agentInMech = this.agent.agentName;
		this.agentInMechCustomCharacterData = this.agent.customCharacterData;
		this.RemoveTrait("KnockbackMore");
		Color32 eyesColor = this.agent.agentHitboxScript.eyesColor;
		bool diminutive = this.agent.diminutive;
		if (!this.agent.transforming)
		{
			this.agent.transforming = true;
			if (!this.gc.multiplayerMode)
			{
				if (this.agent.isPlayer == 0)
				{
					for (int j = 0; j < this.gc.backupAgent0.Count; j++)
					{
						if (this.gc.backupAgent0[j].availableBackupAgent)
						{
							this.gc.backupAgent0[j].availableBackupAgent = false;
							this.agent.myBackupAgent = this.gc.backupAgent0[j];
							break;
						}
					}
					this.agent.myBackupAgent.relationships.CopyImportantStats(this.agent);
				}
				else if (this.agent.isPlayer == 1)
				{
					this.gc.backupAgent1.relationships.CopyImportantStats(this.agent);
				}
				else if (this.agent.isPlayer == 2)
				{
					this.gc.backupAgent2.relationships.CopyImportantStats(this.agent);
				}
				else if (this.agent.isPlayer == 3)
				{
					this.gc.backupAgent3.relationships.CopyImportantStats(this.agent);
				}
				else if (this.agent.isPlayer == 4)
				{
					this.gc.backupAgent4.relationships.CopyImportantStats(this.agent);
				}
			}
			else if (this.agent.isPlayer == 0)
			{
				for (int k = 0; k < this.gc.backupAgent0.Count; k++)
				{
					if (this.gc.backupAgent0[k].availableBackupAgent)
					{
						this.gc.backupAgent0[k].availableBackupAgent = false;
						this.agent.myBackupAgent = this.gc.backupAgent0[k];
						break;
					}
				}
				this.agent.myBackupAgent.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.playerColor == 1)
			{
				this.gc.backupAgent1.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.playerColor == 2)
			{
				this.gc.backupAgent2.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.playerColor == 3)
			{
				this.gc.backupAgent3.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.playerColor == 4)
			{
				this.gc.backupAgent4.relationships.CopyImportantStats(this.agent);
			}
		}
		if (this.agent.localPlayer)
		{
			this.agent.mainGUI.HideInventory();
		}
		bool flag2 = false;
		bool flag3 = false;
		if (this.agent.invisible)
		{
			flag2 = true;
		}
		if (this.agent.confused)
		{
			flag3 = true;
		}
		if (this.agent.agentOriginalName == "Custom")
		{
			if (this.agent.localPlayer)
			{
				List<Trait> list = new List<Trait>();
				for (int l = 0; l < this.TraitList.Count; l++)
				{
					Trait trait = this.TraitList[l];
					Unlock unlock = this.gc.unlocks.GetUnlock(trait.traitName, "Trait");
					if (unlock != null && unlock.removeInMech)
					{
						list.Add(trait);
					}
				}
				for (int m = 0; m < list.Count; m++)
				{
					this.RemoveTrait(list[m].traitName);
				}
			}
			else
			{
				List<Trait> list2 = new List<Trait>();
				for (int n = 0; n < this.TraitList.Count; n++)
				{
					Unlock unlock2 = this.gc.unlocks.GetUnlock(this.TraitList[n].traitName, "Trait");
					if (unlock2 != null && unlock2.removeInMech)
					{
						list2.Add(this.TraitList[n]);
					}
				}
				while (list2.Count > 0)
				{
					this.RemoveTrait(list2[0].traitName);
					list2.Remove(list2[0]);
				}
			}
		}
		if (this.gc.serverPlayer)
		{
			this.agent.oma.NetworkoriginalName = this.agent.agentName;
		}
		this.gc.spawnerMain.TransformAgent(this.agent, "MechFilled", "Transforming");
		Agent agent2 = null;
		if (!this.gc.multiplayerMode)
		{
			if (this.agent.isPlayer == 1)
			{
				agent2 = this.gc.backupAgent1;
			}
			else if (this.agent.isPlayer == 2)
			{
				agent2 = this.gc.backupAgent2;
			}
			else if (this.agent.isPlayer == 3)
			{
				agent2 = this.gc.backupAgent3;
			}
			else if (this.agent.isPlayer == 4)
			{
				agent2 = this.gc.backupAgent4;
			}
		}
		else if (this.agent.playerColor == 1)
		{
			agent2 = this.gc.backupAgent1;
		}
		else if (this.agent.playerColor == 2)
		{
			agent2 = this.gc.backupAgent2;
		}
		else if (this.agent.playerColor == 3)
		{
			agent2 = this.gc.backupAgent3;
		}
		else if (this.agent.playerColor == 4)
		{
			agent2 = this.gc.backupAgent4;
		}
		float num = 100f;
		int num2 = 15;
		if (chosenMech != null)
		{
			num = chosenMech.health;
			this.mechTiedToPlayerTemp = chosenMech.mechTiedToPlayer;
		}
		if (chosenMech != null && this.gc.serverPlayer && chosenMech.laserAmmo != -1)
		{
			num2 = chosenMech.laserAmmo;
		}
		if (!this.gc.serverPlayer)
		{
			if (this.savedLaserAmmo == -1)
			{
				this.savedLaserAmmo = 15;
			}
			num2 = this.savedLaserAmmo;
		}
		if (this.gc.serverPlayer && chosenMech != null)
		{
			chosenMech.DestroyMe();
		}
		this.agent.agentHitboxScript.GetColorFromString("White", "Body");
		this.agent.agentHitboxScript.hasSetup = false;
		this.agent.agentHitboxScript.StartSetup2();
		this.agent.agentHitboxScript.prevDir = "";
		this.agent.agentHitboxScript.SetupFeatures();
		if (flag2)
		{
			this.agent.SetInvisible(true);
		}
		if (flag)
		{
			if (this.agent.isPlayer != 0)
			{
				this.agent.mainGUI.invInterface.justPressedAttackOnInterface = true;
			}
			this.agent.SetEndurance(this.agent.enduranceStatMod);
		}
		this.agent.health = num;
		if (flag && this.agent.inventory.equippedSpecialAbility != null)
		{
			this.agent.inventory.equippedSpecialAbility.invItemCount = num2;
		}
		this.agent.cantShowHealthBar = 1f;
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.agent.healthBar.StartChange();
		}
		else if (this.agent.isPlayer > 0 && !this.agent.localPlayer && this.agent.agentHealthBar != null)
		{
			this.agent.agentHealthBar.ChangeHealth();
		}
		if (this.gc.serverPlayer && this.agent.hasDanger)
		{
			this.agent.danger.DestroyMe(false);
		}
		if (flag3)
		{
			this.agent.confused = true;
		}
		base.StartCoroutine(this.MechTransform2(z));
		this.agent.FindSpeed();
		this.agent.hasSpecialAbilityArm2 = true;
		this.agent.melee.realArm2Sprite.SetSprite(this.agent.melee.realArm2Sprite.GetSpriteIdByName("LaserGunMelee"));
		this.agent.melee.realArm2HSprite.SetSprite(this.agent.melee.realArm2HSprite.GetSpriteIdByName("LaserGunMelee"));
		if (agent2 != null)
		{
			this.agent.agentHitboxScript.skinColorName = agent2.agentHitboxScript.skinColorName;
			this.agent.agentHitboxScript.hairColorName = agent2.agentHitboxScript.hairColorName;
			this.agent.agentHitboxScript.facialHairColorName = agent2.agentHitboxScript.facialHairColorName;
			this.agent.agentHitboxScript.skinColor = agent2.agentHitboxScript.skinColor;
			this.agent.agentHitboxScript.hairColor = agent2.agentHitboxScript.hairColor;
			this.agent.agentHitboxScript.facialHairColor = agent2.agentHitboxScript.facialHairColor;
			this.agent.agentHitboxScript.hairType = agent2.agentHitboxScript.hairType;
			this.agent.agentHitboxScript.facialHairType = agent2.agentHitboxScript.facialHairType;
			this.agent.agentHitboxScript.headPieceType = agent2.agentHitboxScript.headPieceType;
			this.agent.agentHitboxScript.canHaveFacialHair = agent2.agentHitboxScript.canHaveFacialHair;
			this.agent.agentHitboxScript.cantShowHairUnderHeadPiece = agent2.agentHitboxScript.cantShowHairUnderHeadPiece;
			this.agent.inventory.defaultArmorHead = agent2.inventory.defaultArmorHead;
			this.agent.agentHitboxScript.facialHair.gameObject.SetActive(agent2.agentHitboxScript.facialHair.gameObject.activeSelf);
			this.agent.agentHitboxScript.facialHairWB.gameObject.SetActive(agent2.agentHitboxScript.facialHairWB.gameObject.activeSelf);
			this.agent.agentHitboxScript.eyesColor = eyesColor;
			if (diminutive)
			{
				this.agent.agentHeadTransform.localScale = new Vector3(0.666666f, 0.666666f, this.agent.agentHeadTransform.localScale.z);
				this.agent.agentHeadTransformWB.localScale = new Vector3(0.666666f, 0.666666f, this.agent.agentHeadTransform.localScale.z);
			}
		}
		if (this.agent.localPlayer)
		{
			if (this.agent.inventory.equippedWeapon.invItemName == "OilContainer")
			{
				this.agent.inventory.DontPlayPickupSounds(true);
				this.agent.inventory.UnequipWeapon();
				this.agent.inventory.DontPlayPickupSounds(false);
			}
			this.agent.inventory.SwitchOilContainer();
		}
		this.agent.objectSprite.agentColorDirty = true;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		if (this.agent.localPlayer)
		{
			base.StartCoroutine(this.Possess2());
		}
	}

	private IEnumerator MechTransform2(float myAngle)
	{
		yield return null;
		this.agent.tr.eulerAngles = new Vector3(0f, 0f, myAngle);
		this.agent.playerDir = this.agent.movement.FindAngle8Dir(myAngle);
		this.agent.agentHitboxScript.UpdateAnim();
		yield return null;
		this.agent.tr.eulerAngles = new Vector3(0f, 0f, myAngle);
		this.agent.playerDir = this.agent.movement.FindAngle8Dir(myAngle);
		this.agent.agentHitboxScript.UpdateAnim();
		yield break;
	}

	public void MechTransformBackStart(bool isDead)
	{
		if (this.gc.serverPlayer || (isDead && this.agent.localPlayer))
		{
			this.MechTransformBack(isDead);
		}
	}

	public void MechTransformBack(bool isDead)
	{
		Debug.Log("MECH TRANSFORM BACK");
		if (!this.agent.mechFilled)
		{
			Debug.LogError("Agent already out of mech");
			return;
		}
		bool flag = false;
		if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
		{
			flag = true;
		}
		if (flag)
		{
			this.ExitBox(false);
		}
		float num = this.agent.health;
		try
		{
			this.gc.sessionData.mechHealth[this.mechTiedToPlayerTemp] = (int)this.agent.health;
		}
		catch
		{
		}
		int num2 = 15;
		if (flag && this.agent.inventory.equippedSpecialAbility != null)
		{
			num2 = this.agent.inventory.equippedSpecialAbility.invItemCount;
		}
		this.savedLaserAmmo = num2;
		if (this.agent.localPlayer)
		{
			this.gc.playerControl.player[this.agent.isPlayer - 1].statusEffects.ReleasedSpecialAbility();
		}
		float z = this.agent.tr.eulerAngles.z;
		if (this.agent.localPlayer)
		{
			this.agent.mainGUI.characterSheetScript.ResetScrollBar();
		}
		Agent agent = null;
		if (this.gc.serverPlayer)
		{
			int num3 = 1;
			int num4 = 0;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent2 = this.gc.playerAgentList[i];
				if (agent2.statusEffects.hasSpecialAbility("MechTransform") && agent2 != this.agent)
				{
					num3++;
				}
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				if (this.gc.agentList[j].mechEmpty)
				{
					num4++;
				}
			}
			if (num4 < num3 && !this.agent.finishedLevelImmediate && !this.agent.finishedLevel)
			{
				Vector3 vector = this.gc.tileInfo.FindLocationNearLocation(this.agent.tr.position, this.agent, 0.32f, 0.64f, true, false);
				if (this.agent.doorStuck != 0)
				{
					vector = this.gc.tileInfo.FindLocationNearLocation(this.agent.tr.position, this.agent, 0.64f, 1.12f, true, true);
				}
				agent = this.gc.spawnerMain.SpawnAgent(vector, this.agent, "MechEmpty", "LeftMech", this.agent);
				agent.usesNewHead = true;
				agent.objectSprite.agentColorDirty = true;
				agent.agentHitboxScript.MustRefresh();
				agent.agentHitboxScript.UpdateAnim();
				agent.agentHitboxScript.hair.SetSprite("Clear");
			}
		}
		if (!this.agent.finishedLevel && !this.agent.finishedLevelImmediate)
		{
			this.gc.audioHandler.Play(this.agent, "ExitMech");
		}
		if (this.agent.localPlayer)
		{
			this.agent.inventory.buffDisplay.RemoveSpecialAbility();
		}
		bool flag2 = false;
		bool flag3 = false;
		if (this.agent.invisible)
		{
			flag2 = true;
		}
		if (this.agent.confused)
		{
			flag3 = true;
		}
		if (this.agent.isPlayer == 0)
		{
			this.agent.agentName = this.agent.oma.originalName;
			this.gc.spawnerMain.TransformAgent(this.agent, this.agent.oma.originalName, "Possessing");
			this.agent.agentHitboxScript.SetWBSprites();
		}
		else if (this.agent.oma.originalName == "Custom")
		{
			if (!this.gc.multiplayerMode)
			{
				if (this.agent.isPlayer == 0)
				{
					this.agent.customCharacterData = this.agent.myBackupAgent.customCharacterData;
				}
				else if (this.agent.isPlayer == 1)
				{
					this.agent.customCharacterData = this.gc.backupAgent1.customCharacterData;
				}
				else if (this.agent.isPlayer == 2)
				{
					this.agent.customCharacterData = this.gc.backupAgent2.customCharacterData;
				}
				else if (this.agent.isPlayer == 3)
				{
					this.agent.customCharacterData = this.gc.backupAgent3.customCharacterData;
				}
				else if (this.agent.isPlayer == 4)
				{
					this.agent.customCharacterData = this.gc.backupAgent4.customCharacterData;
				}
			}
			else if (this.agent.playerColor == 0)
			{
				this.agent.customCharacterData = this.agent.myBackupAgent.customCharacterData;
			}
			else if (this.agent.playerColor == 1)
			{
				this.agent.customCharacterData = this.gc.backupAgent1.customCharacterData;
			}
			else if (this.agent.playerColor == 2)
			{
				this.agent.customCharacterData = this.gc.backupAgent2.customCharacterData;
			}
			else if (this.agent.playerColor == 3)
			{
				this.agent.customCharacterData = this.gc.backupAgent3.customCharacterData;
			}
			else if (this.agent.playerColor == 4)
			{
				this.agent.customCharacterData = this.gc.backupAgent4.customCharacterData;
			}
			this.gc.spawnerMain.TransformAgent(this.agent, "Custom", "Possessing");
			this.agent.statusEffects.GiveSpecialAbility("MechTransform");
		}
		else
		{
			this.gc.spawnerMain.TransformAgent(this.agent, "MechPilot", "Possessing");
		}
		if (flag2)
		{
			this.agent.SetInvisible(true);
		}
		if (this.agent.localPlayer)
		{
			this.agent.mainGUI.HideInventory();
		}
		if (!this.gc.multiplayerMode)
		{
			if (this.agent.isPlayer == 0)
			{
				this.agent.relationships.CopyImportantStats(this.agent.myBackupAgent, false);
				this.agent.myBackupAgent.availableBackupAgent = true;
				this.agent.myBackupAgent = null;
			}
			else if (this.agent.isPlayer == 1)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent1, false);
			}
			else if (this.agent.isPlayer == 2)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent2, false);
			}
			else if (this.agent.isPlayer == 3)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent3, false);
			}
			else if (this.agent.isPlayer == 4)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent4, false);
			}
		}
		else if (this.agent.playerColor == 0)
		{
			if (this.agent.myBackupAgent != null)
			{
				this.agent.relationships.CopyImportantStats(this.agent.myBackupAgent, false);
				this.agent.myBackupAgent.availableBackupAgent = true;
				this.agent.myBackupAgent = null;
			}
		}
		else if (this.agent.playerColor == 1)
		{
			this.agent.relationships.CopyImportantStats(this.gc.backupAgent1, false);
		}
		else if (this.agent.playerColor == 2)
		{
			this.agent.relationships.CopyImportantStats(this.gc.backupAgent2, false);
		}
		else if (this.agent.playerColor == 3)
		{
			this.agent.relationships.CopyImportantStats(this.gc.backupAgent3, false);
		}
		else if (this.agent.playerColor == 4)
		{
			this.agent.relationships.CopyImportantStats(this.gc.backupAgent4, false);
		}
		this.agent.agentHitboxScript.SetupBodyStrings();
		if (this.tempTraitListFilled)
		{
			this.RemoveTrait("OilRestoresHealth", true);
			this.RemoveTrait("BigCollider", true);
			this.RemoveTrait("MechHateTrait", true);
			this.RemoveTrait("CopsDontCare", true);
			this.RemoveTrait("CantTeleport", true);
			this.RemoveTrait("KnockbackLess", true);
			this.RemoveTrait("Loud", true);
			for (int k = 0; k < this.tempTraitList.Count; k++)
			{
				if (this.tempTraitList[k].addedInGame)
				{
					this.AddTrait(this.tempTraitList[k].traitName);
				}
				else
				{
					this.AddTrait(this.tempTraitList[k].traitName, true);
				}
			}
			this.tempTraitList.Clear();
			this.tempTraitListFilled = false;
		}
		if (!isDead)
		{
			this.agent.health = this.storedTransformHealth;
			this.agent.cantShowHealthBar = 1f;
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.agent.healthBar.StartChange();
			}
			else if (this.agent.isPlayer > 0 && !this.agent.localPlayer && this.agent.agentHealthBar != null)
			{
				this.agent.agentHealthBar.ChangeHealth();
			}
			if (agent != null)
			{
				agent.health = num;
				agent.laserAmmo = num2;
				agent.mechTiedToPlayer = this.mechTiedToPlayerTemp;
			}
			base.StartCoroutine(this.MechTransformBack2(z, agent, num));
		}
		else
		{
			this.agent.health = this.storedTransformHealth;
			this.agent.cantShowHealthBar = 1f;
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.agent.healthBar.StartChange();
			}
			else if (this.agent.isPlayer > 0 && !this.agent.localPlayer && this.agent.agentHealthBar != null)
			{
				this.agent.agentHealthBar.ChangeHealth();
			}
			if (agent != null)
			{
				agent.health = 1f;
				num = 1f;
				agent.mechTiedToPlayer = this.mechTiedToPlayerTemp;
			}
			base.StartCoroutine(this.MechTransformBack2(z, agent, num));
		}
		this.agent.wasTransforming = true;
		if (this.gc.serverPlayer)
		{
			if (this.agent.danger != null && !this.agent.hasDangerMajorMinor)
			{
				this.agent.danger.DestroyLate();
			}
			if (this.gc.serverPlayer && this.agent.hasDangerMajorMinor)
			{
				this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
			}
		}
		this.agent.FindSpeed();
		this.agent.hasSpecialAbilityArm2 = false;
		this.agent.melee.realArm2Sprite.SetSprite(this.agent.melee.realArm2Sprite.GetSpriteIdByName("Arm"));
		this.agent.melee.realArm2HSprite.SetSprite(this.agent.melee.realArm2HSprite.GetSpriteIdByName("Arm"));
		this.agent.noEnforcerAlert = false;
		this.agent.inventory.DontPlayPickupSounds(true);
		this.agent.inventory.DestroyItem(this.agent.inventory.FindItem(this.agent.inventory.mechWeapon.invItemName));
		this.agent.inventory.DontPlayPickupSounds(false);
		if (this.agent.localPlayer)
		{
			this.agent.inventory.SwitchOilContainer();
		}
		this.agent.gun.HideGun();
		this.previousChargeLevel = "";
		this.previousChargeTime = 0;
		this.previousAddictTime = -10;
		if (this.agent.diminutive)
		{
			this.agent.agentHeadTransform.localScale = Vector3.one;
			this.agent.agentHeadTransformWB.localScale = Vector3.one;
		}
		if (flag3)
		{
			this.agent.confused = true;
		}
		this.agent.doorStuck = 0;
		if (this.agent.interactionHelper != null)
		{
			this.agent.interactionHelper.doorStuckDist = 9999f;
			this.agent.interactionHelper.doorStuck = null;
		}
		this.agent.objectSprite.agentColorDirty = true;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		if (this.agent.localPlayer)
		{
			base.StartCoroutine(this.RecentlyDepossessed());
		}
	}

	public IEnumerator MechTransformBack2(float myAngle, Agent mechEmpty, float mechHealth)
	{
		yield return null;
		this.agent.transforming = false;
		this.agent.wasTransforming = false;
		this.clientMechTransforming = false;
		if (mechEmpty != null)
		{
			mechEmpty.health = mechHealth;
			if (mechEmpty.agentHealthBar != null)
			{
				mechEmpty.agentHealthBar.ChangeHealth();
				if (this.gc.multiplayerMode)
				{
					mechEmpty.objectMult.ChangePlayerHealthBar();
				}
			}
		}
		if (this.agent.isPlayer == 0 && this.agent.dead && !this.gc.serverPlayer)
		{
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.SetWBSprites();
			this.agent.objectSprite.SetRenderer("Off");
			this.agent.objectSprite.RefreshRenderer();
			this.agent.agentSpriteContainer.rotation = Quaternion.identity;
			this.agent.agentSpriteTransform.rotation = Quaternion.identity;
			this.agent.agentItemColliderTr.rotation = Quaternion.identity;
			if (!this.gc.consoleVersion)
			{
				this.agent.agentMouseBoxTr.rotation = Quaternion.identity;
			}
			if (this.agent.isPlayer > 0)
			{
				this.agent.interactionHelper.tr.rotation = Quaternion.identity;
			}
		}
		else if (!this.gc.serverPlayer)
		{
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.SetWBSprites();
			this.agent.objectSprite.SetRenderer("Off");
			this.agent.objectSprite.RefreshRenderer();
		}
		this.agent.tr.eulerAngles = new Vector3(0f, 0f, myAngle);
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		yield break;
	}

	public void SupercopTransformStart()
	{
		if (this.gc.serverPlayer)
		{
			this.SupercopTransform();
		}
		this.agent.objectMult.SpecialAbility("SupercopTransform", null);
	}

	public void SupercopTransform()
	{
		Debug.Log("SUPERCOP TRANSFORM");
		if ((!this.gc.serverPlayer || (this.agent.isPlayer != 0 && !this.agent.localPlayer)) && !this.gc.serverPlayer)
		{
			bool localPlayer = this.agent.localPlayer;
		}
		this.ExitBox(false);
		float z = this.agent.tr.eulerAngles.z;
		if (this.agent.localPlayer)
		{
			this.agent.mainGUI.characterSheetScript.ResetScrollBar();
		}
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
		this.gc.audioHandler.Play(this.agent, "Spawn");
		this.agent.transforming = true;
		if (!this.gc.multiplayerMode)
		{
			if (this.agent.isPlayer == 1)
			{
				this.gc.backupAgent1.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.isPlayer == 2)
			{
				this.gc.backupAgent2.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.isPlayer == 3)
			{
				this.gc.backupAgent3.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.isPlayer == 4)
			{
				this.gc.backupAgent4.relationships.CopyImportantStats(this.agent);
			}
		}
		else
		{
			if (this.agent.playerColor == 1)
			{
				this.gc.backupAgent1.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.playerColor == 2)
			{
				this.gc.backupAgent2.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.playerColor == 3)
			{
				this.gc.backupAgent3.relationships.CopyImportantStats(this.agent);
			}
			else if (this.agent.playerColor == 4)
			{
				this.gc.backupAgent4.relationships.CopyImportantStats(this.agent);
			}
			if (this.gc.serverPlayer)
			{
				this.gc.networkManagerB.nextCharacter[this.agent.playerColor - 1] = "Cop2";
			}
		}
		bool flag = false;
		bool flag2 = false;
		if (this.agent.invisible)
		{
			flag = true;
		}
		if (this.agent.confused)
		{
			flag2 = true;
		}
		this.gc.spawnerMain.TransformAgent(this.agent, "Cop2", "Transforming");
		if (!this.gc.multiplayerMode)
		{
			if (this.agent.isPlayer == 1)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent1);
			}
			else if (this.agent.isPlayer == 2)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent2);
			}
			else if (this.agent.isPlayer == 3)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent3);
			}
			else if (this.agent.isPlayer == 4)
			{
				this.agent.relationships.CopyImportantStats(this.gc.backupAgent4);
			}
		}
		else if (this.agent.playerColor == 1)
		{
			this.agent.relationships.CopyImportantStats(this.gc.backupAgent1);
		}
		else if (this.agent.playerColor == 2)
		{
			this.agent.relationships.CopyImportantStats(this.gc.backupAgent2);
		}
		else if (this.agent.playerColor == 3)
		{
			this.agent.relationships.CopyImportantStats(this.gc.backupAgent3);
		}
		else if (this.agent.playerColor == 4)
		{
			this.agent.relationships.CopyImportantStats(this.gc.backupAgent4);
		}
		this.agent.inventory.AddStartingHeadPiece(this.agent.inventory.startingHeadPiece, true);
		if (flag)
		{
			this.agent.SetInvisible(true);
		}
		if (flag2)
		{
			this.agent.confused = true;
		}
		this.agent.cantShowHealthBar = 1f;
		base.StartCoroutine(this.SupercopTransform2(z));
		this.agent.objectSprite.agentColorDirty = true;
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
	}

	private IEnumerator SupercopTransform2(float myAngle)
	{
		yield return null;
		this.agent.transforming = false;
		this.agent.tr.eulerAngles = new Vector3(0f, 0f, myAngle);
		this.agent.playerDir = this.agent.movement.FindAngle8Dir(myAngle);
		this.agent.agentHitboxScript.UpdateAnim();
		yield return null;
		this.agent.tr.eulerAngles = new Vector3(0f, 0f, myAngle);
		this.agent.playerDir = this.agent.movement.FindAngle8Dir(myAngle);
		this.agent.agentHitboxScript.UpdateAnim();
		yield break;
	}

	public IEnumerator ExchangeSlaveHelmet(Agent depossessedAgent, InvItem mySlaveHelmet)
	{
		yield return null;
		this.agent.wasPossessing = true;
		this.agent.inventory.UnequipArmorHead(false);
		this.agent.wasPossessing = false;
		depossessedAgent.inventory.AddItem(mySlaveHelmet);
		this.agent.inventory.DestroyItem(mySlaveHelmet);
		yield break;
	}

	public void ZombieSwitchStart(Agent chosenAgent)
	{
		this.haters.Clear();
		this.annoyeders.Clear();
		this.tempTraitList.Clear();
		for (int i = 0; i < this.TraitList.Count; i++)
		{
			if (!this.hasStatusEffect(this.TraitList[i].traitName))
			{
				this.tempTraitList.Add(this.TraitList[i]);
			}
		}
		this.tempTraitListFilled = true;
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			Agent agent = this.gc.agentList[j];
			if (agent.slaveOwners.Contains(chosenAgent))
			{
				agent.slaveOwners.Remove(chosenAgent);
				chosenAgent.slavesOwned.Remove(agent);
				agent.slaveOwners.Add(this.agent);
				this.agent.slavesOwned.Add(agent);
				base.StartCoroutine(agent.relationships.joinPartyDelay(this.agent, ""));
				this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
			}
		}
		bool flag = false;
		for (int k = 0; k < chosenAgent.slaveOwners.Count; k++)
		{
			this.agent.slaveOwners.Add(chosenAgent.slaveOwners[k]);
			chosenAgent.slaveOwners[k].slavesOwned.Add(this.agent);
		}
		if (flag)
		{
			this.gc.playerAgent.objectMult.ChangeSlaveOwners(this.agent);
		}
		if (this.gc.serverPlayer)
		{
			this.ZombieSwitch(chosenAgent);
		}
		if (!this.gc.multiplayerMode)
		{
			this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.55f));
		}
		this.agent.objectMult.SpecialAbility("ZombieSwitch", chosenAgent, chosenAgent.agentName);
	}

	public void ZombieSwitch(Agent chosenAgent)
	{
		Debug.Log("ZombieSwitch");
		bool flag = false;
		if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
		{
			flag = true;
		}
		this.ExitBox(false);
		this.RemoveInvisibleLimited();
		if (this.agent.localPlayer)
		{
			this.agent.specialAbilityIndicator.Revert();
			this.RemoveAllStatusEffects();
		}
		if (chosenAgent.interactingAgent != null)
		{
			chosenAgent.StopInteraction();
		}
		if (this.gc.serverPlayer && !this.agent.FellInHole())
		{
			Agent agent = this.gc.spawnerMain.SpawnAgent(this.agent.tr.position, this.agent, this.agent.agentName);
			agent.relationships.CopyImportantStats(this.agent);
			agent.health = 0f;
			if (this.agent.agentHitboxScript.wholeBodyAnim.transform.localScale.x == -1f)
			{
				agent.tr.eulerAngles = new Vector3(0f, 0f, 180f);
			}
			else
			{
				agent.tr.eulerAngles = new Vector3(0f, 0f, 0f);
			}
			agent.statusEffects.SetupDeath(null, false);
			agent.agentHitboxScript.UpdateAnim();
			if (agent.lightReal != null)
			{
				agent.lightReal.tr.localPosition = new Vector3(0f, -0.2f, 0f);
			}
		}
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
		this.gc.spawnerMain.SpawnParticleEffect("Hack2", chosenAgent.tr.position, 0f);
		this.agent.tr.position = chosenAgent.tr.position;
		this.agent.tr.eulerAngles = chosenAgent.tr.eulerAngles;
		this.gc.audioHandler.Play(this.agent, "Possess");
		bool flag2 = false;
		bool flag3 = false;
		if (this.agent.invisible)
		{
			flag2 = true;
		}
		if (this.agent.confused)
		{
			flag3 = true;
		}
		if (this.hasStatusEffect("Giant"))
		{
			this.RemoveStatusEffect("Giant");
		}
		if (this.hasStatusEffect("Shrunk"))
		{
			this.RemoveStatusEffect("Shrunk");
		}
		if (flag2)
		{
			this.agent.SetInvisible(true);
		}
		if (flag3)
		{
			this.agent.confused = true;
		}
		this.agent.health = 0f;
		this.agent.statusEffects.ChangeHealth(this.agent.healthMax * (chosenAgent.health / chosenAgent.healthMax));
		new InvItem();
		chosenAgent.possessingAndDestroying = true;
		this.agent.agentOriginalName = chosenAgent.agentOriginalName;
		this.agent.relationships.CopyLooks(chosenAgent);
		if (this.gc.serverPlayer)
		{
			this.agent.inventory.CopyAllFromOtherAgent(chosenAgent);
			chosenAgent.DestroyMe();
		}
		if (flag && this.agent.isPlayer != 0)
		{
			this.agent.mainGUI.invInterface.justPressedAttackOnInterface = true;
		}
		if (this.agent.slaveOwners.Count > 0)
		{
			InvItem invItem = this.agent.inventory.FindItem("SlaveHelmet");
			if (invItem != null)
			{
				invItem.equipped = false;
				this.agent.inventory.EquipArmorHead(invItem, false);
			}
		}
		else if (!this.gc.serverPlayer && chosenAgent.slaveOwners.Count > 0)
		{
			InvItem invItem2 = this.agent.inventory.FindItem("SlaveHelmet");
			if (invItem2 != null)
			{
				this.agent.inventory.equippedArmorHead = invItem2;
			}
		}
		if (this.gc.multiplayerMode)
		{
			this.agent.StartCoroutine(this.agent.DisplayPlayerIndicator(3f));
			return;
		}
		this.agent.StartCoroutine(this.agent.DisplayPlayerIndicator(0.8f));
	}

	public void GiveSpecialAbility(string abilityName)
	{
		if (this.gc.levelType == "HomeBase" && !this.agent.isDummy && this.agent.agentName != "MechEmpty")
		{
			return;
		}
		InvItem invItem = new InvItem();
		invItem.invItemName = abilityName;
		invItem.SetupDetails(false);
		invItem.invItemCount = invItem.initCount;
		invItem.agent = this.agent;
		invItem.invInterface = this.agent.mainGUI.invInterface;
		this.agent.inventory.equippedSpecialAbility = invItem;
		if (this.gc.serverPlayer)
		{
			this.agent.oma.equippedSpecialAbility = this.agent.oma.convertSpecialAbilityToInt(abilityName);
		}
		this.agent.specialAbility = abilityName;
		if (this.agent.isPlayer != 0 && !this.gc.serverPlayer && this.agent.localPlayer && this.agent.agentName == "Custom")
		{
			this.agent.objectMult.CallCmdAddSpecialAbility(abilityName);
		}
		if (this.agent.name != "DummyAgent" && !this.agent.name.Contains("BackupAgent"))
		{
			if (abilityName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(abilityName);
				if (num <= 2056724609U)
				{
					if (num <= 687721318U)
					{
						if (num <= 459617651U)
						{
							if (num != 213595888U)
							{
								if (num != 375072429U)
								{
									if (num != 459617651U)
									{
										return;
									}
									abilityName == "TutorialAbility";
									return;
								}
								else
								{
									if (!(abilityName == "WaterCannon"))
									{
										return;
									}
									try
									{
										this.agent.melee.realArm2.enabled = false;
									}
									catch
									{
									}
									this.agent.hasSpecialAbilityArm2 = true;
									return;
								}
							}
							else
							{
								if (!(abilityName == "ChloroformHankie"))
								{
									return;
								}
								this.RechargeSpecialAbility(abilityName);
								this.SpecialAbilityInterfaceCheck();
								this.agent.hasSpecialAbilityArm2 = true;
								return;
							}
						}
						else if (num != 498879471U)
						{
							if (num != 545708802U)
							{
								if (num != 687721318U)
								{
									return;
								}
								abilityName == "Joke";
								return;
							}
							else
							{
								if (!(abilityName == "MindControl"))
								{
									return;
								}
								this.agent.hasMindControl = true;
								if (this.agent.isPlayer != 0)
								{
									this.RechargeSpecialAbility(abilityName);
								}
								this.SpecialAbilityInterfaceCheck();
								return;
							}
						}
						else
						{
							if (!(abilityName == "Bite"))
							{
								return;
							}
							this.SpecialAbilityInterfaceCheck();
							return;
						}
					}
					else if (num <= 1624700090U)
					{
						if (num != 897408417U)
						{
							if (num != 1183256710U)
							{
								if (num != 1624700090U)
								{
									return;
								}
								abilityName == "Stomp";
								return;
							}
							else
							{
								if (!(abilityName == "LaserGun"))
								{
									return;
								}
								try
								{
									this.agent.melee.realArm2.enabled = false;
								}
								catch
								{
								}
								this.RechargeSpecialAbility(abilityName);
								return;
							}
						}
						else
						{
							if (!(abilityName == "Enslave"))
							{
								return;
							}
							this.SpecialAbilityInterfaceCheck();
							return;
						}
					}
					else if (num != 1741773036U)
					{
						if (num != 1933255657U)
						{
							if (num != 2056724609U)
							{
								return;
							}
							abilityName == "ZombieSpit";
							return;
						}
						else
						{
							if (!(abilityName == "Handcuffs"))
							{
								return;
							}
							this.SpecialAbilityInterfaceCheck();
							return;
						}
					}
					else
					{
						if (!(abilityName == "Lunge"))
						{
							return;
						}
						this.agent.specialAbilityAttack = true;
						return;
					}
				}
				else if (num <= 3293489385U)
				{
					if (num <= 2391385820U)
					{
						if (num != 2061591163U)
						{
							if (num == 2288292173U)
							{
								abilityName == "Laptop";
								return;
							}
							if (num != 2391385820U)
							{
								return;
							}
							if (!(abilityName == "ProtectiveShell"))
							{
								return;
							}
							this.RechargeSpecialAbility(abilityName);
							return;
						}
						else
						{
							if (!(abilityName == "Cannibalize"))
							{
								return;
							}
							this.SpecialAbilityInterfaceCheck();
							return;
						}
					}
					else if (num != 2703190414U)
					{
						if (num != 3200209426U)
						{
							if (num != 3293489385U)
							{
								return;
							}
							if (!(abilityName == "InvisibleLimitedItem"))
							{
								return;
							}
							this.RechargeSpecialAbility(abilityName);
							this.SpecialAbilityInterfaceCheck();
							return;
						}
						else
						{
							if (!(abilityName == "Toss"))
							{
								return;
							}
							this.SpecialAbilityInterfaceCheck();
							return;
						}
					}
					else
					{
						if (!(abilityName == "PowerSap"))
						{
							return;
						}
						this.RechargeSpecialAbility(abilityName);
						return;
					}
				}
				else if (num <= 3474116847U)
				{
					if (num != 3329130761U)
					{
						if (num != 3428428504U)
						{
							if (num != 3474116847U)
							{
								return;
							}
							if (!(abilityName == "Possess"))
							{
								return;
							}
							this.RechargeSpecialAbility(abilityName);
							this.SpecialAbilityInterfaceCheck();
							return;
						}
						else
						{
							if (!(abilityName == "MechTransform"))
							{
								return;
							}
							if (this.agent.isPlayer != 0)
							{
								this.RechargeSpecialAbility(abilityName);
							}
							this.SpecialAbilityInterfaceCheck();
							return;
						}
					}
					else
					{
						if (!(abilityName == "StealingGlove"))
						{
							return;
						}
						this.agent.hasSpecialAbilityArm2 = true;
						return;
					}
				}
				else
				{
					if (num == 3863828683U)
					{
						abilityName == "WerewolfLunge";
						return;
					}
					if (num != 3985696913U)
					{
						if (num != 4245105032U)
						{
							return;
						}
						if (!(abilityName == "WerewolfTransform"))
						{
							return;
						}
						if (this.agent.isPlayer != 0 || !this.agent.oma.secretWerewolf)
						{
							this.RechargeSpecialAbility(abilityName);
						}
						if (this.agent.isPlayer == 0)
						{
							this.agent.originalWerewolf = true;
							return;
						}
					}
					else
					{
						if (!(abilityName == "Charge"))
						{
							return;
						}
						this.agent.specialAbilityAttack = true;
						return;
					}
				}
			}
		}
		else if (abilityName != null)
		{
			if (abilityName == "ChloroformHankie")
			{
				this.agent.hasSpecialAbilityArm2 = true;
				return;
			}
			if (abilityName == "StealingGlove")
			{
				this.agent.hasSpecialAbilityArm2 = true;
				return;
			}
			if (abilityName == "WaterCannon")
			{
				this.agent.hasSpecialAbilityArm2 = true;
				return;
			}
			if (!(abilityName == "LaserGun"))
			{
				return;
			}
			this.agent.hasSpecialAbilityArm2 = true;
		}
	}

	public Agent CanSpecialAttack(bool doAttack)
	{
		string specialAbility = this.agent.specialAbility;
		if (specialAbility != null)
		{
			if (!(specialAbility == "ChloroformHankie"))
			{
				if (!(specialAbility == "StealingGlove"))
				{
					goto IL_0290;
				}
			}
			else
			{
				try
				{
					bool flag = false;
					if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
					{
						for (int i = 0; i < this.agent.interactionHelper.TriggerList.Count; i++)
						{
							if (this.agent.interactionHelper.TriggerList[i].CompareTag("AgentSprite"))
							{
								Agent agent = this.agent.interactionHelper.TriggerList[i].GetComponent<ObjectSprite>().agent;
								bool flag2 = false;
								if (agent.inventory.equippedArmorHead != null && agent.inventory.equippedArmorHead.invItemName == "GasMask")
								{
									flag2 = true;
								}
								if (!agent.dead && !agent.ghost && !this.agent.ghost && !agent.hologram && !agent.inhuman && !agent.mechFilled && !agent.mechEmpty && (!agent.movement.HasLOSObjectBehind(this.agent) || agent.sleeping) && (agent.isPlayer == 0 || this.gc.pvp) && !flag2 && this.agent.movement.HasLOSObject(agent, "360", false, true))
								{
									agent.agentHelperTr.localPosition = new Vector3(-0.64f, 0f, 0f);
									if (!this.gc.tileInfo.IsOverlapping(agent.agentHelperTr.position, "Wall") || agent.sleeping)
									{
										agent.agentHelperTr.localPosition = Vector3.zero;
										if (doAttack)
										{
											this.specialAttackAimObject = agent;
										}
										return agent;
									}
									agent.agentHelperTr.localPosition = Vector3.zero;
								}
							}
						}
					}
					if (!flag && !this.agent.mainGUI.invInterface.justClosedInterface && !this.agent.mainGUI.showingInterface && doAttack)
					{
						this.gc.audioHandler.Play(this.agent, "CantDo");
					}
					goto IL_0290;
				}
				catch
				{
					Debug.LogError("ChloroformHankie error");
					goto IL_0290;
				}
			}
			this.specialAttackAimObject = this.agent;
			return this.agent;
		}
		IL_0290:
		return null;
	}

	public PlayfieldObject FindSpecialAbilityObject()
	{
		Agent agent = null;
		float num = 10000f;
		ObjectReal objectReal = null;
		float num2 = 10000f;
		float num3 = 0.8f;
		string specialAbility = this.agent.specialAbility;
		if (specialAbility != null)
		{
			uint num4 = <PrivateImplementationDetails>.ComputeStringHash(specialAbility);
			if (num4 <= 1933255657U)
			{
				if (num4 != 498879471U)
				{
					if (num4 != 897408417U)
					{
						if (num4 != 1933255657U)
						{
							goto IL_0FFF;
						}
						if (!(specialAbility == "Handcuffs"))
						{
							goto IL_0FFF;
						}
						goto IL_07DA;
					}
					else
					{
						if (!(specialAbility == "Enslave"))
						{
							goto IL_0FFF;
						}
						goto IL_05A1;
					}
				}
				else
				{
					if (!(specialAbility == "Bite"))
					{
						goto IL_0FFF;
					}
					try
					{
						for (int i = 0; i < this.agent.interactionHelper.TriggerList.Count; i++)
						{
							if (this.agent.interactionHelper.TriggerList[i].CompareTag("AgentSprite"))
							{
								Agent agent2 = this.agent.interactionHelper.TriggerList[i].GetComponent<ObjectSprite>().agent;
								if (!agent2.dead && !agent2.ghost && !this.agent.ghost && !agent2.hologram && agent2.go.activeSelf && (!agent2.movement.HasLOSObjectBehind(this.agent) || agent2.sleeping) && (!(agent2.mostRecentGoal == "Battle") || !(agent2.opponent == this.agent)) && !agent2.melee.attackAnimPlaying && !agent2.inhuman && !agent2.zombified && !agent2.mechFilled && !agent2.mechEmpty && (agent2.isPlayer == 0 || this.gc.pvp) && this.agent.movement.HasLOSObject(agent2, "360", false, true))
								{
									agent2.agentHelperTr.localPosition = new Vector3(-0.64f, 0f, 0f);
									if (!this.gc.tileInfo.IsOverlapping(agent2.agentHelperTr.position, "Wall") || agent2.sleeping)
									{
										agent2.agentHelperTr.localPosition = Vector3.zero;
										string rel = agent2.relationships.GetRel(this.agent);
										float num5 = Vector2.Distance(this.agent.tr.position, agent2.tr.position);
										if (agent2.go == this.agent.interactionHelper.highlightedObject && (rel == "Hateful" || rel == "Annoyed"))
										{
											agent = agent2;
											break;
										}
										if (num5 < num)
										{
											agent = agent2;
											num = num5;
										}
									}
									agent2.agentHelperTr.localPosition = Vector3.zero;
								}
							}
						}
						return agent;
					}
					catch
					{
						Debug.LogError("Bite error");
						goto IL_1001;
					}
				}
			}
			else if (num4 <= 3200209426U)
			{
				if (num4 != 2061591163U)
				{
					if (num4 != 3200209426U)
					{
						goto IL_0FFF;
					}
					if (!(specialAbility == "Toss"))
					{
						goto IL_0FFF;
					}
					try
					{
						for (int j = 0; j < this.agent.interactionHelper.TriggerList.Count; j++)
						{
							if (this.agent.interactionHelper.TriggerList[j].CompareTag("ObjectRealSprite"))
							{
								ObjectReal objectReal2;
								if (this.agent.interactionHelper.TriggerList[j].name.Contains("ExtraSprite"))
								{
									objectReal2 = this.agent.interactionHelper.TriggerList[j].transform.parent.transform.parent.GetComponent<ObjectReal>();
								}
								else
								{
									objectReal2 = this.agent.interactionHelper.TriggerList[j].transform.parent.GetComponent<ObjectReal>();
								}
								if (objectReal2.pickUppable && objectReal2.fire == null && !objectReal2.destroying && !objectReal2.tempNoInteractions && this.agent.agentSpriteTransform.localScale.x == 1f && objectReal2.go.activeSelf)
								{
									float num6 = Vector2.Distance(this.agent.tr.position, objectReal2.tr.position);
									if (num6 < num2 && this.agent.movement.HasLOSObjectInteract(objectReal2.objectSprite.go))
									{
										objectReal = objectReal2;
										num2 = num6;
									}
								}
							}
						}
						return objectReal;
					}
					catch
					{
						Debug.LogError("Toss error");
						goto IL_1001;
					}
					goto IL_0FFF;
				}
				else if (!(specialAbility == "Cannibalize"))
				{
					goto IL_0FFF;
				}
			}
			else if (num4 != 3428428504U)
			{
				if (num4 != 3474116847U)
				{
					goto IL_0FFF;
				}
				if (!(specialAbility == "Possess"))
				{
					goto IL_0FFF;
				}
				goto IL_0B82;
			}
			else
			{
				if (!(specialAbility == "MechTransform"))
				{
					goto IL_0FFF;
				}
				goto IL_0A4E;
			}
			try
			{
				for (int k = 0; k < this.agent.interactionHelper.TriggerList.Count; k++)
				{
					if (this.agent.interactionHelper.TriggerList[k].CompareTag("AgentSprite"))
					{
						Agent agent3 = this.agent.interactionHelper.TriggerList[k].GetComponent<ObjectSprite>().agent;
						if (agent3.dead && !this.agent.ghost && !agent3.disappeared && agent3.isPlayer == 0 && this.agent.movement.HasLOSObject(agent3, "360", false, true) && !agent3.inhuman && !agent3.mechEmpty && !agent3.preventsMindControl && !agent3.cantCannibalize && agent3.fire == null && !agent3.resurrect && (!agent3.arrested || !agent3.knockedOut) && agent3.go.activeSelf && !agent3.oma.bodyGuarded)
						{
							agent3.relationships.GetRel(this.agent);
							float num7 = Vector2.Distance(this.agent.tr.position, agent3.tr.position);
							if (num7 < num3)
							{
								if (agent3.go == this.agent.interactionHelper.highlightedObject)
								{
									agent = agent3;
									break;
								}
								if (num7 < num)
								{
									agent = agent3;
									num = num7;
								}
							}
						}
					}
				}
				return agent;
			}
			catch
			{
				Debug.LogError("Cannibalize error");
				goto IL_1001;
			}
			IL_05A1:
			try
			{
				for (int l = 0; l < this.agent.interactionHelper.TriggerList.Count; l++)
				{
					if (this.agent.interactionHelper.TriggerList[l].CompareTag("AgentSprite"))
					{
						Agent agent4 = this.agent.interactionHelper.TriggerList[l].GetComponent<ObjectSprite>().agent;
						if (!agent4.dead && !agent4.ghost && !this.agent.ghost && !agent4.hologram && (!(agent4.mostRecentGoal == "Battle") || !(agent4.opponent == this.agent)) && agent4.isPlayer == 0 && !agent4.inhuman && !agent4.mechEmpty && (agent4.statusEffects.hasStatusEffect("Electrocuted") || agent4.statusEffects.hasStatusEffect("Dizzy") || agent4.statusEffects.hasStatusEffect("DizzyB") || agent4.statusEffects.hasStatusEffect("Frozen")) && this.agent.movement.HasLOSObject(agent4, "360", false, true) && agent4.slaveOwners.Count == 0 && !agent4.oma.bodyGuarded && agent4.go.activeSelf)
						{
							string rel2 = agent4.relationships.GetRel(this.agent);
							float num8 = Vector2.Distance(this.agent.tr.position, agent4.tr.position);
							if (agent4.go == this.agent.interactionHelper.highlightedObject && (rel2 == "Hateful" || rel2 == "Annoyed"))
							{
								agent = agent4;
								break;
							}
							if (num8 < num)
							{
								agent = agent4;
								num = num8;
							}
						}
					}
				}
				return agent;
			}
			catch
			{
				Debug.LogError("Enslave error");
				goto IL_1001;
			}
			IL_07DA:
			try
			{
				for (int m = 0; m < this.agent.interactionHelper.TriggerList.Count; m++)
				{
					if (this.agent.interactionHelper.TriggerList[m].CompareTag("AgentSprite"))
					{
						Agent agent5 = this.agent.interactionHelper.TriggerList[m].GetComponent<ObjectSprite>().agent;
						if (!agent5.dead && !agent5.ghost && !this.agent.ghost && !agent5.hologram && !agent5.mechEmpty && !agent5.butlerBot && (!(agent5.mostRecentGoal == "Battle") || !(agent5.opponent == this.agent)) && agent5.isPlayer == 0 && (!agent5.enforcer || !this.hasTrait("TheLaw") || !agent5.statusEffects.IsInnocent(this.agent)) && !agent5.inhuman && (!agent5.zombified || this.gc.challenges.Contains("ZombiesWelcome")) && !agent5.melee.attackAnimPlaying && !agent5.statusEffects.hasStatusEffect("Invincible") && !agent5.hasGettingBitByAgent && !agent5.hasGettingArrestedByAgent && !agent5.oma.bodyGuarded && this.agent.movement.HasLOSObject(agent5, "360", false, true) && agent5.go.activeSelf)
						{
							string rel3 = agent5.relationships.GetRel(this.agent);
							float num9 = Vector2.Distance(this.agent.tr.position, agent5.tr.position);
							if (agent5.go == this.agent.interactionHelper.highlightedObject && (rel3 == "Hateful" || rel3 == "Annoyed"))
							{
								agent = agent5;
								break;
							}
							if (num9 < num)
							{
								agent = agent5;
								num = num9;
							}
						}
					}
				}
				return agent;
			}
			catch
			{
				Debug.LogError("Handcuffs error");
				goto IL_1001;
			}
			IL_0A4E:
			try
			{
				for (int n = 0; n < this.agent.interactionHelper.TriggerList.Count; n++)
				{
					if (this.agent.interactionHelper.TriggerList[n].CompareTag("AgentSprite"))
					{
						Agent agent6 = this.agent.interactionHelper.TriggerList[n].GetComponent<ObjectSprite>().agent;
						if (agent6.mechEmpty && !agent6.fellInHole && !agent6.jumped && this.agent.movement.HasLOSObject(agent6, "360", false, true) && agent6.go.activeSelf)
						{
							float num10 = Vector2.Distance(this.agent.tr.position, agent6.tr.position);
							if (agent6.go == this.agent.interactionHelper.highlightedObject)
							{
								agent = agent6;
								break;
							}
							if (num10 < num)
							{
								agent = agent6;
								num = num10;
							}
						}
					}
				}
				return agent;
			}
			catch
			{
				Debug.LogError("MechTransform error");
				goto IL_1001;
			}
			IL_0B82:
			for (int num11 = 0; num11 < this.agent.interactionHelper.TriggerList.Count; num11++)
			{
				if (this.agent.interactionHelper.TriggerList[num11].CompareTag("AgentSprite"))
				{
					Agent agent7 = this.agent.interactionHelper.TriggerList[num11].GetComponent<ObjectSprite>().agent;
					if (!agent7.dead && !agent7.ghost && !this.agent.ghost && !agent7.hologram && !agent7.inhuman && !agent7.mechEmpty && !agent7.preventsMindControl && (!agent7.movement.HasLOSObjectBehind(this.agent) || agent7.sleeping) && agent7.isPlayer == 0 && agent7.bitingAgent == null && agent7.agentName != "WerewolfB" && (!(agent7.agentName == "Gorilla") || !agent7.statusEffects.hasTrait("Diminutive")) && !agent7.shapeShifter && !agent7.oma.bodyGuarded && agent7.go.activeSelf && (!(agent7.mostRecentGoal == "Battle") || !(agent7.opponent == this.agent)) && (this.agent.movement.HasLOSObject(agent7, "360", false, true) || agent7.sleeping || agent7.oma.sittingDir != 0))
					{
						agent7.agentHelperTr.localPosition = new Vector3(-0.64f, 0f, 0f);
						if (!this.gc.tileInfo.IsOverlapping(agent7.agentHelperTr.position, "Wall") || agent7.sleeping)
						{
							agent7.agentHelperTr.localPosition = Vector3.zero;
							string rel4 = agent7.relationships.GetRel(this.agent);
							float num12 = Vector2.Distance(this.agent.tr.position, agent7.tr.position);
							if (agent7.go == this.agent.interactionHelper.highlightedObject && (rel4 == "Hateful" || rel4 == "Annoyed"))
							{
								agent = agent7;
								break;
							}
							if (num12 < num)
							{
								agent = agent7;
								num = num12;
							}
						}
						agent7.agentHelperTr.localPosition = Vector3.zero;
					}
				}
			}
			return agent;
			IL_1001:
			return null;
		}
		IL_0FFF:
		return null;
	}

	public bool CanShowSpecialAbilityIndicator()
	{
		return !this.agent.mainGUI.showingInterface && !this.agent.dead && !this.agent.isOperating && this.gc.playerControl.cantPressGameplayButtonsP[this.agent.isPlayer - 1] == 0 && this.gc.playerControl.cantPressGameplayButtonsPB[this.agent.isPlayer - 1] == 0 && !this.gc.playerControl.cantPressButtons;
	}

	public void SpecialAbilityInterfaceCheck()
	{
		if (!this.startedSpecialAbilityInterfaceCheck && this.agent.isPlayer > 0)
		{
			base.StartCoroutine(this.SpecialAbilityInterfaceCheck2());
		}
	}

	private IEnumerator SpecialAbilityInterfaceCheck2()
	{
		this.startedSpecialAbilityInterfaceCheck = true;
		if (this.startedSpecialAbilityInterfaceCheck)
		{
			do
			{
				if (this.gc.loadComplete && this.agent.specialAbilityIndicator != null && !this.agent.disappearedArcade && this.agent.inventory.buffDisplay.specialAbilitySlot != null && !this.agent.ghost)
				{
					string specialAbility = this.agent.specialAbility;
					if (specialAbility != null)
					{
						uint num = <PrivateImplementationDetails>.ComputeStringHash(specialAbility);
						if (num <= 1933255657U)
						{
							if (num <= 498879471U)
							{
								if (num != 213595888U)
								{
									if (num == 498879471U)
									{
										if (specialAbility == "Bite")
										{
											bool flag = false;
											if ((this.agent.health < this.agent.healthMax || this.agent.oma.superSpecialAbility || this.hasTrait("BiteFullHealth")) && this.agent.bitingAgent == null && this.CanShowSpecialAbilityIndicator())
											{
												Agent agent = (Agent)this.FindSpecialAbilityObject();
												if (agent != null)
												{
													this.agent.specialAbilityIndicator.ShowIndicator(agent, "Bite");
													flag = true;
												}
											}
											if (!flag)
											{
												this.agent.specialAbilityIndicator.Revert();
											}
										}
									}
								}
								else if (specialAbility == "ChloroformHankie")
								{
									bool flag2 = false;
									if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0 && this.CanShowSpecialAbilityIndicator())
									{
										Agent agent2 = this.CanSpecialAttack(false);
										if (agent2 != null)
										{
											this.agent.specialAbilityIndicator.ShowIndicator(agent2, "Chloroform");
											flag2 = true;
										}
										this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
									}
									if (!flag2)
									{
										this.agent.specialAbilityIndicator.Revert();
									}
								}
							}
							else if (num != 897408417U)
							{
								if (num == 1933255657U)
								{
									if (specialAbility == "Handcuffs")
									{
										bool flag3 = false;
										if (this.agent.arrestingAgent == null && this.CanShowSpecialAbilityIndicator())
										{
											Agent agent3 = (Agent)this.FindSpecialAbilityObject();
											if (agent3 != null)
											{
												if (agent3.statusEffects.IsInnocent(this.agent) && !this.agent.oma.superSpecialAbility)
												{
													this.agent.specialAbilityIndicator.ShowIndicator(agent3, "Handcuffs", "Innocent");
												}
												else
												{
													this.agent.specialAbilityIndicator.ShowIndicator(agent3, "Handcuffs", "Guilty");
												}
												flag3 = true;
											}
										}
										if (!flag3)
										{
											this.agent.specialAbilityIndicator.Revert();
										}
									}
								}
							}
							else if (specialAbility == "Enslave")
							{
								bool flag4 = false;
								if (this.agent.arrestingAgent == null && this.CanShowSpecialAbilityIndicator())
								{
									Agent agent4 = (Agent)this.FindSpecialAbilityObject();
									if (agent4 != null)
									{
										this.agent.specialAbilityIndicator.ShowIndicator(agent4, "Enslave");
										flag4 = true;
									}
								}
								if (!flag4)
								{
									this.agent.specialAbilityIndicator.Revert();
								}
							}
						}
						else if (num <= 3200209426U)
						{
							if (num != 2061591163U)
							{
								if (num == 3200209426U)
								{
									if (specialAbility == "Toss")
									{
										bool flag5 = false;
										if (this.agent.hoistingObject == null && this.CanShowSpecialAbilityIndicator())
										{
											ObjectReal objectReal = (ObjectReal)this.FindSpecialAbilityObject();
											if (objectReal != null)
											{
												flag5 = true;
												this.agent.specialAbilityIndicator.ShowIndicator(objectReal, "Toss");
											}
										}
										if (!flag5)
										{
											this.agent.specialAbilityIndicator.Revert();
										}
									}
								}
							}
							else if (specialAbility == "Cannibalize")
							{
								bool flag6 = false;
								if (this.agent.bitingAgent == null && this.CanShowSpecialAbilityIndicator())
								{
									Agent agent5 = (Agent)this.FindSpecialAbilityObject();
									if (agent5 != null && (this.agent.health < this.agent.healthMax || (agent5.agentName == this.agent.oma.bigQuestTarget1 && this.agent.oma.bigQuestObjectCount == 0)))
									{
										this.agent.specialAbilityIndicator.ShowIndicator(agent5, "Cannibalize");
										flag6 = true;
									}
								}
								if (!flag6)
								{
									this.agent.specialAbilityIndicator.Revert();
								}
							}
						}
						else if (num != 3293489385U)
						{
							if (num != 3428428504U)
							{
								if (num == 3474116847U)
								{
									if (specialAbility == "Possess")
									{
										bool flag7 = false;
										if (!this.agent.possessing && this.CanShowSpecialAbilityIndicator())
										{
											Agent agent6 = (Agent)this.FindSpecialAbilityObject();
											if (agent6 != null)
											{
												flag7 = true;
												this.agent.specialAbilityIndicator.ShowIndicator(agent6, "Possess");
											}
										}
										if (!flag7)
										{
											this.agent.specialAbilityIndicator.Revert();
										}
									}
								}
							}
							else if (specialAbility == "MechTransform")
							{
								bool flag8 = false;
								if (this.agent.arrestingAgent == null && this.agent.inventory.equippedSpecialAbility.invItemCount == 0 && this.CanShowSpecialAbilityIndicator())
								{
									Agent agent7 = (Agent)this.FindSpecialAbilityObject();
									if (agent7 != null)
									{
										this.agent.specialAbilityIndicator.ShowIndicator(agent7, "MechTransform");
										flag8 = true;
									}
								}
								if (!flag8)
								{
									this.agent.specialAbilityIndicator.Revert();
								}
							}
						}
						else if (specialAbility == "InvisibleLimitedItem")
						{
							if (this.agent.invisible)
							{
								this.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
							}
							else if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
							{
								this.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
							}
							else if (this.CanShowSpecialAbilityIndicator())
							{
								bool flag9 = true;
								for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
								{
									Agent agent8 = this.gc.activeBrainAgentList[i];
									if (agent8 != this.agent && !agent8.dead)
									{
										Relationship relationship = agent8.relationships.GetRelationship(this.agent);
										if (relationship.HasLOS("") && relationship.relType != "Aligned" && relationship.relType != "Loyal" && agent8.employer != this.agent && !agent8.oma.hidden)
										{
											this.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
											flag9 = false;
											break;
										}
									}
								}
								if (flag9)
								{
									for (int j = 0; j < this.gc.objectRealList.Count; j++)
									{
										if (this.gc.objectRealList[j].objectName == "SecurityCam")
										{
											SecurityCam securityCam = (SecurityCam)this.gc.objectRealList[j];
											if (securityCam.agentsInView.Contains(this.agent) && !securityCam.destroyed && securityCam.functional)
											{
												this.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
												flag9 = false;
												break;
											}
										}
									}
								}
								if (flag9)
								{
									this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
								}
							}
						}
					}
				}
				yield return new WaitForSeconds(0.1f);
			}
			while (this.startedSpecialAbilityInterfaceCheck);
		}
		yield break;
	}

	public bool PressedSpecialAbility()
	{
		if (!this.agent.ghost && !this.agent.teleporting)
		{
			string specialAbility = this.agent.specialAbility;
			if (specialAbility != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(specialAbility);
				if (num <= 2061591163U)
				{
					if (num <= 897408417U)
					{
						if (num <= 498879471U)
						{
							if (num != 459617651U)
							{
								if (num == 498879471U)
								{
									if (specialAbility == "Bite")
									{
										if (this.agent.bitingAgent == null)
										{
											Agent agent = (Agent)this.FindSpecialAbilityObject();
											if (agent != null)
											{
												if (this.agent.health >= this.agent.healthMax && !this.agent.oma.superSpecialAbility && !this.hasTrait("BiteFullHealth"))
												{
													this.agent.SayDialogue("FullOfBlood");
													this.gc.audioHandler.Play(this.agent, "CantDo");
												}
												else
												{
													if (agent.gettingArrestedByAgent == null && agent.objectMult.gettingBitByAgent == null)
													{
														this.ExitBox(false);
														this.RemoveInvisibleLimited();
														this.agent.movement.RotateToObject(agent);
														this.agent.SetBitingAgent(agent);
														this.gc.audioHandler.Play(this.agent, "Bite");
														this.StartBiting(agent);
														if (this.gc.serverPlayer)
														{
															this.biteCoroutine = base.StartCoroutine(this.Bite(agent));
														}
														else
														{
															this.agent.objectMult.SpecialAbility("Bite", agent);
														}
														return true;
													}
													this.gc.audioHandler.Play(this.agent, "CantDo");
												}
											}
											else
											{
												this.gc.audioHandler.Play(this.agent, "CantDo");
											}
										}
									}
								}
							}
							else if (specialAbility == "TutorialAbility")
							{
								this.gc.audioHandler.Play(this.agent, "AgentAnnoyed");
								this.agent.SayDialogue("TutorialAbility");
								this.gc.tutorial.UsedSpecialAbility();
								return true;
							}
						}
						else if (num != 545708802U)
						{
							if (num != 687721318U)
							{
								if (num == 897408417U)
								{
									if (specialAbility == "Enslave")
									{
										if (this.agent.arrestingAgent == null)
										{
											Agent agent2 = (Agent)this.FindSpecialAbilityObject();
											if (agent2 != null)
											{
												if (agent2.gettingArrestedByAgent == null && agent2.objectMult.gettingBitByAgent == null)
												{
													bool flag = true;
													if (agent2.employer != this.agent && !this.agent.CanHaveMoreFollowers(true, true))
													{
														flag = false;
													}
													if (flag)
													{
														this.ExitBox(false);
														this.StartEnslave(agent2);
														if (this.gc.serverPlayer)
														{
															base.StartCoroutine(this.Enslave());
														}
														else
														{
															this.agent.objectMult.SpecialAbility("Enslave", agent2);
														}
														return true;
													}
													this.gc.audioHandler.Play(this.agent, "CantDo");
												}
												else
												{
													this.gc.audioHandler.Play(this.agent, "CantDo");
												}
											}
											else
											{
												this.gc.audioHandler.Play(this.agent, "CantDo");
											}
										}
									}
								}
							}
							else if (specialAbility == "Joke")
							{
								if (!this.makingJoke)
								{
									if (this.gc.serverPlayer)
									{
										base.StartCoroutine(this.Joke());
									}
									else
									{
										this.agent.objectMult.SpecialAbility("Joke", null);
									}
									return true;
								}
							}
						}
						else if (specialAbility == "MindControl")
						{
							if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
							{
								this.agent.inventory.equippedSpecialAbility.invItemCount = 4;
								this.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
								bool flag2 = true;
								for (int i = 0; i < this.gc.agentList.Count; i++)
								{
									if (this.gc.agentList[i].oma.mindControlled && this.gc.agentList[i].mindControlAgent == this.agent)
									{
										flag2 = false;
										break;
									}
								}
								if (flag2)
								{
									this.gc.audioHandler.Play(this.agent, "MindControlFire");
									this.agent.gun.spawnBullet(bulletStatus.MindControl, null, -1, true);
									this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
									if (this.agent.isPlayer > 0 && this.agent.localPlayer)
									{
										this.gc.ScreenBump(2f, 30, this.agent);
									}
									this.gc.alienFX.FireGun(this.agent);
									this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.25f, 0.2f);
									if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
									{
										this.agent.melee.meleeContainerMovement.RotateToMouseTrOffset(this.agent.agentCamera.actualCamera);
										this.agent.tr.eulerAngles = this.agent.melee.tr.eulerAngles;
									}
									else if (this.agent.target.AttackTowardTarget())
									{
										this.agent.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.target.tr.eulerAngles.z + 90f);
									}
								}
								else
								{
									this.agent.relationships.StopAgentsUnderMindControl();
								}
								return true;
							}
							this.gc.audioHandler.Play(this.agent, "CantDo");
						}
					}
					else if (num <= 1741773036U)
					{
						if (num != 1624700090U)
						{
							if (num == 1741773036U)
							{
								if (specialAbility == "Lunge")
								{
									if (!this.agent.objectMult.chargingSpecialLunge)
									{
										this.agent.objectMult.chargingSpecialLunge = true;
										this.agent.gun.HideGun();
										this.gc.audioHandler.Play(this.agent, "LungePrepare");
										return true;
									}
								}
							}
						}
						else if (specialAbility == "Stomp")
						{
							if (this.agent.underWater)
							{
								this.gc.audioHandler.Play(this.agent, "CantDo");
							}
							else if (!this.agent.jumped && !this.agent.melee.attackAnimPlaying)
							{
								this.agent.stomping = true;
								this.agent.Jump();
								return true;
							}
						}
					}
					else if (num != 1933255657U)
					{
						if (num != 2056724609U)
						{
							if (num == 2061591163U)
							{
								if (specialAbility == "Cannibalize")
								{
									if (this.agent.bitingAgent == null)
									{
										Agent agent3 = (Agent)this.FindSpecialAbilityObject();
										if (agent3 != null)
										{
											if (this.agent.health >= this.agent.healthMax && (!(agent3.agentName == this.agent.oma.bigQuestTarget1) || this.agent.oma.bigQuestObjectCount != 0))
											{
												this.agent.SayDialogue("CannibalizeFull");
												this.gc.audioHandler.Play(this.agent, "CantDo");
											}
											else
											{
												if (agent3.objectMult.gettingBitByAgent == null)
												{
													this.ExitBox(false);
													this.RemoveInvisibleLimited();
													this.agent.movement.RotateToObject(agent3);
													this.agent.SetBitingAgent(agent3);
													this.gc.audioHandler.Play(this.agent, "BiteCannibal");
													this.StartCannibalizing(agent3);
													if (this.gc.serverPlayer)
													{
														this.cannibalizeCoroutine = base.StartCoroutine(this.Cannibalize(agent3));
													}
													else
													{
														this.agent.objectMult.SpecialAbility("Cannibalize", agent3);
													}
													return true;
												}
												this.gc.audioHandler.Play(this.agent, "CantDo");
											}
										}
										else
										{
											this.gc.audioHandler.Play(this.agent, "CantDo");
										}
									}
								}
							}
						}
						else if (specialAbility == "ZombieSpit")
						{
							if (!this.agent.objectMult.chargingSpecialLunge)
							{
								this.agent.objectMult.chargingSpecialLunge = true;
								this.agent.gun.HideGun();
								this.gc.audioHandler.Play(this.agent, "ZombieSpitCharge");
								return true;
							}
						}
					}
					else if (specialAbility == "Handcuffs")
					{
						if (this.agent.arrestingAgent == null)
						{
							Agent agent4 = (Agent)this.FindSpecialAbilityObject();
							if (agent4 != null)
							{
								if (agent4.gettingArrestedByAgent == null && agent4.objectMult.gettingBitByAgent == null)
								{
									this.ExitBox(false);
									this.StartArrest(agent4);
									if (this.gc.serverPlayer)
									{
										base.StartCoroutine(this.Arrest());
									}
									else
									{
										this.agent.objectMult.SpecialAbility("Arrest", agent4);
									}
									return true;
								}
								this.gc.audioHandler.Play(this.agent, "CantDo");
							}
							else
							{
								this.gc.audioHandler.Play(this.agent, "CantDo");
							}
						}
					}
				}
				else if (num <= 3293489385U)
				{
					if (num <= 2391385820U)
					{
						if (num != 2288292173U)
						{
							if (num == 2391385820U)
							{
								if (specialAbility == "ProtectiveShell")
								{
									if (!this.agent.objectMult.chargingSpecialLunge && this.agent.inventory.equippedSpecialAbility.invItemCount > 15)
									{
										this.agent.objectMult.chargingSpecialLunge = true;
										this.gc.audioHandler.Play(this.agent, "ProtectiveShell");
										return true;
									}
									this.gc.audioHandler.Play(this.agent, "CantDo");
								}
							}
						}
						else if (specialAbility == "Laptop")
						{
							if (this.agent.mainGUI.targetItem != null && this.agent.controllerType != "Keyboard")
							{
								if (this.agent.mainGUI.targetItem.invItemName == "Laptop")
								{
									this.agent.mainGUI.invInterface.HideTarget();
									this.gc.audioHandler.Play(this.agent, "BeginCombine");
								}
								else
								{
									this.agent.inventory.equippedSpecialAbility.UseItem();
								}
							}
							else
							{
								this.agent.inventory.equippedSpecialAbility.UseItem();
							}
							return true;
						}
					}
					else if (num != 2703190414U)
					{
						if (num != 3200209426U)
						{
							if (num == 3293489385U)
							{
								if (specialAbility == "InvisibleLimitedItem")
								{
									if (this.agent.invisible)
									{
										this.gc.audioHandler.Play(this.agent, "CantDo");
									}
									else
									{
										if (this.agent.inventory.equippedSpecialAbility.invItemCount <= 0)
										{
											if (!this.gc.serverPlayer)
											{
												this.agent.objectMult.SpecialAbility("InvisibleLimited", null);
											}
											else
											{
												this.StartInvisibleLimited();
											}
											return true;
										}
										this.gc.audioHandler.Play(this.agent, "CantDo");
									}
								}
							}
						}
						else if (specialAbility == "Toss")
						{
							if (!(this.agent.hoistingObject == null))
							{
								this.agent.gun.CheckAttack(false);
								return true;
							}
							ObjectReal objectReal = (ObjectReal)this.FindSpecialAbilityObject();
							if (objectReal != null)
							{
								this.ExitBox(false);
								this.agent.movement.RotateToObject(objectReal);
								if (this.gc.serverPlayer)
								{
									this.Toss(objectReal);
								}
								else
								{
									this.agent.objectMult.SpecialAbility("Toss", objectReal);
								}
								return true;
							}
							this.gc.audioHandler.Play(this.agent, "CantDo");
						}
					}
					else if (specialAbility == "PowerSap")
					{
						if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
						{
							this.agent.inventory.equippedSpecialAbility.invItemCount = 8;
							this.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
							this.gc.spawnerMain.SpawnExplosion(this.agent, this.agent.tr.position, "PowerSap");
							return true;
						}
						this.gc.audioHandler.Play(this.agent, "CantDo");
					}
				}
				else if (num <= 3474116847U)
				{
					if (num != 3428428504U)
					{
						if (num == 3474116847U)
						{
							if (specialAbility == "Possess")
							{
								if (this.agent.isPlayer > 0 && !this.recentlyDepossessed)
								{
									Agent agent5 = (Agent)this.FindSpecialAbilityObject();
									if (agent5 != null && !this.agent.wasPossessing)
									{
										if ((agent5.killForQuest != null || agent5.rescueForQuest != null || agent5.questGiverQuest != null || agent5.questEnderQuest != null || agent5.oma.bodyGuarded || agent5.oma.guardTarget || agent5.guardSequence || agent5.oma.assassinTarget) && !agent5.zombified)
										{
											this.agent.SayDialogue("TooImportantToPossess");
											this.gc.audioHandler.Play(this.agent, "CantDo");
										}
										else if (this.agent.possessing || agent5.secretShapeShifter)
										{
											this.agent.SayDialogue("PossessionCeption");
											this.gc.audioHandler.Play(this.agent, "CantDo");
										}
										else if (this.agent.agentName == "WerewolfB")
										{
											this.gc.audioHandler.Play(this.agent, "CantDo");
										}
										else if (agent5.gettingArrestedByAgent != null || agent5.objectMult.gettingBitByAgent != null)
										{
											this.gc.audioHandler.Play(this.agent, "CantDo");
										}
										else if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
										{
											if (this.gc.serverPlayer)
											{
												this.PossessStart(agent5);
												return true;
											}
											if (!this.agent.possessingChanging)
											{
												this.agent.objectMult.SpecialAbility("PossessStart", agent5);
												this.agent.possessingChanging = true;
												return true;
											}
										}
										else
										{
											this.gc.audioHandler.Play(this.agent, "CantDo");
										}
									}
									else
									{
										this.gc.audioHandler.Play(this.agent, "CantDo");
									}
								}
							}
						}
					}
					else if (specialAbility == "MechTransform")
					{
						if (!this.recentlyDepossessed)
						{
							this.PressedMechTransform();
							return true;
						}
					}
				}
				else if (num != 3863828683U)
				{
					if (num != 3985696913U)
					{
						if (num == 4245105032U)
						{
							if (specialAbility == "WerewolfTransform")
							{
								if (!this.agent.transforming && this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
								{
									if (!this.agent.possessing)
									{
										if (this.gc.serverPlayer)
										{
											this.WerewolfTransformStart();
											this.agent.objectMult.SpecialAbility("WerewolfTransform", null);
										}
										else
										{
											this.agent.objectMult.SpecialAbility("WerewolfTransformStart", null);
										}
										return true;
									}
									this.agent.SayDialogue("CantTransformWerewolf");
									this.gc.audioHandler.Play(this.agent, "CantDo");
								}
								else
								{
									this.gc.audioHandler.Play(this.agent, "CantDo");
								}
							}
						}
					}
					else if (specialAbility == "Charge")
					{
						if (!this.agent.objectMult.chargingSpecialCharge && !this.hasStatusEffect("Paralyzed") && !this.agent.jumped)
						{
							this.agent.objectMult.chargingSpecialCharge = true;
							this.agent.gun.HideGun();
							this.gc.audioHandler.Play(this.agent, "ChargePrepare");
							return true;
						}
					}
				}
				else if (specialAbility == "WerewolfLunge")
				{
					if (this.agent.melee.visibleMelee == null)
					{
						this.agent.melee.specialLunge = true;
						this.agent.melee.CheckAttack(false);
						this.agent.melee.meleeContainer.SetCanDamage();
						this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
						this.gc.audioHandler.Play(this.agent, "LungeSwing");
						return true;
					}
				}
			}
		}
		return false;
	}

	public void PressedMechTransform()
	{
		bool flag = true;
		if (this.agent.possessing)
		{
			this.gc.audioHandler.Play(this.agent, "CantDo");
			this.agent.SayDialogue("CantMechTransformPossessing");
			return;
		}
		if (!this.agent.transforming || flag)
		{
			if (this.agent.agentName != "MechFilled")
			{
				Agent agent = (Agent)this.FindSpecialAbilityObject();
				if (!(agent != null) || this.hasStatusEffect("Giant") || this.hasStatusEffect("Shrunk"))
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
					return;
				}
				if (agent.health <= 1f)
				{
					this.agent.SayDialogue("MechNeedsOil");
					this.gc.audioHandler.Play(this.agent, "CantDo");
					return;
				}
				if ((!this.gc.tileInfo.IsIndoors(agent.tr.position) && this.gc.tileInfo.IsIndoors(this.agent.tr.position)) || (this.gc.tileInfo.IsIndoors(agent.tr.position) && !this.gc.tileInfo.IsIndoors(this.agent.tr.position)))
				{
					for (int i = 0; i < this.agent.interactionHelper.TriggerList.Count; i++)
					{
						if (this.agent.interactionHelper.TriggerList[i].CompareTag("ObjectRealSprite"))
						{
							try
							{
								ObjectReal objectReal = this.agent.interactionHelper.TriggerList[i].GetComponent<ObjectSprite>().objectReal;
								if (objectReal.isDoor || objectReal.isWindow)
								{
									this.gc.audioHandler.Play(this.agent, "CantDo");
									this.agent.SayDialogue("CantMechTransformOnDoor");
									return;
								}
							}
							catch
							{
							}
						}
					}
				}
				if (this.gc.serverPlayer)
				{
					this.MechTransformStart(agent);
					return;
				}
				this.agent.objectMult.SpecialAbility("MechTransformStart", agent);
				return;
			}
			else
			{
				if (this.gc.serverPlayer)
				{
					this.MechTransformBackStart(false);
					this.agent.objectMult.SpecialAbility("MechTransformBack", null);
					return;
				}
				this.agent.objectMult.SpecialAbility("MechTransformBackStart", null);
				return;
			}
		}
		else
		{
			this.gc.audioHandler.Play(this.agent, "CantDo");
		}
	}

	public void HeldSpecialAbility()
	{
		if (!this.agent.ghost && !this.agent.teleporting)
		{
			string specialAbility = this.agent.specialAbility;
			if (specialAbility != null)
			{
				if (!(specialAbility == "Charge"))
				{
					if (!(specialAbility == "Lunge"))
					{
						if (!(specialAbility == "ProtectiveShell") && !(specialAbility == "WerewolfLunge"))
						{
							if (!(specialAbility == "ZombieSpit"))
							{
								return;
							}
							float num = 0.6f;
							if (this.agent.oma.superSpecialAbility || this.hasTrait("FasterZombieSpitCharge"))
							{
								num = 0.3f;
							}
							if (this.gc.playerControl.pressedSpecialAbilityTime[this.agent.isPlayer - 1] > num)
							{
								this.gc.audioHandler.Play(this.agent, "ZombieSpitFire");
								this.agent.objectMult.chargingSpecialLunge = false;
								this.gc.playerControl.pressedSpecialAbilityTime[this.agent.isPlayer - 1] = 0f;
								this.agent.gun.spawnBullet(bulletStatus.ZombieSpit, null, -1, true);
								this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
								if (this.agent.isPlayer > 0 && this.agent.localPlayer)
								{
									this.gc.ScreenBump(2f, 30, this.agent);
								}
								this.gc.alienFX.FireGun(this.agent);
								this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.25f, 0.2f);
								if (this.agent.health != 1f && !this.agent.oma.superSpecialAbility && !this.hasTrait("NoZombieSpitHealthLoss"))
								{
									float num2 = 3f;
									if (this.gc.challenges.Contains("LowHealth"))
									{
										num2 = 2f;
									}
									if (this.agent.health <= num2)
									{
										num2 = this.agent.health - 1f;
									}
									this.agent.deathMethod = "ZombieSpit";
									this.ChangeHealth(-num2);
								}
								this.gc.audioHandler.Stop(this.agent, "ZombieSpitCharge");
								this.agent.tr.eulerAngles = this.agent.melee.tr.eulerAngles;
								return;
							}
							if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
							{
								this.agent.movement.RotateToMouseOffset(this.agent.agentCamera.actualCamera);
							}
						}
					}
					else
					{
						bool flag = false;
						float num3 = 0.7f;
						if (this.agent.oma.superSpecialAbility || this.hasTrait("FasterLunge"))
						{
							num3 = 0.35f;
						}
						if (this.agent.isPlayer == 0 || this.agent.enraged)
						{
							if (this.agent.combat.specialAttackTime2 > num3)
							{
								flag = true;
								this.agent.combat.specialAttackTime = 0f;
								this.agent.combat.specialAttackTime2 = 0f;
							}
						}
						else if (this.gc.playerControl.pressedSpecialAbilityTime[this.agent.isPlayer - 1] > num3)
						{
							flag = true;
							this.gc.playerControl.pressedSpecialAbilityTime[this.agent.isPlayer - 1] = 0f;
						}
						if (flag)
						{
							this.agent.melee.specialLunge = true;
							this.agent.objectMult.chargingSpecialLunge = false;
							this.agent.melee.CheckAttack(false);
							this.agent.melee.meleeContainer.SetCanDamage();
							this.gc.audioHandler.Play(this.agent, "LungeSwing");
							this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
							return;
						}
					}
				}
				else
				{
					bool flag2 = false;
					float num4 = 0.7f;
					if (this.agent.oma.superSpecialAbility || this.hasTrait("FasterCharge"))
					{
						num4 = 0.35f;
					}
					if (this.agent.isPlayer == 0 || this.agent.enraged)
					{
						if (this.agent.combat.specialAttackTime2 > num4)
						{
							flag2 = true;
							this.agent.combat.specialAttackTime = 0f;
							this.agent.combat.specialAttackTime2 = 0f;
						}
					}
					else if (this.gc.playerControl.pressedSpecialAbilityTime[this.agent.isPlayer - 1] > num4)
					{
						flag2 = true;
						this.gc.playerControl.pressedSpecialAbilityTime[this.agent.isPlayer - 1] = 0f;
					}
					if (flag2)
					{
						this.gc.audioHandler.Play(this.agent, "ChargeLaunch");
						this.agent.gun.HideGun();
						this.agent.wallDestroyDetector.EnableIfPossible();
						this.agent.movement.StartChargingForward();
						this.agent.objectMult.chargingSpecialCharge = false;
						return;
					}
					if (this.agent.isPlayer != 0 && !this.agent.enraged && this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
					{
						this.agent.movement.RotateToMouseOffset(this.agent.agentCamera.actualCamera);
						return;
					}
				}
			}
		}
	}

	public void ReleasedSpecialAbility()
	{
		if (!this.agent.ghost)
		{
			string specialAbility = this.agent.specialAbility;
			if (specialAbility != null)
			{
				if (!(specialAbility == "Charge"))
				{
					if (!(specialAbility == "Lunge"))
					{
						if (!(specialAbility == "ProtectiveShell"))
						{
							if (!(specialAbility == "WerewolfLunge"))
							{
								if (!(specialAbility == "ZombieSpit"))
								{
									return;
								}
								if (this.agent.objectMult.chargingSpecialLunge)
								{
									this.agent.objectMult.chargingSpecialLunge = false;
									this.gc.audioHandler.FadeOnClients(this.agent, "ZombieSpitCharge");
									this.agent.tr.eulerAngles = this.agent.melee.tr.eulerAngles;
								}
							}
						}
						else if (this.agent.objectMult.chargingSpecialLunge)
						{
							this.agent.objectMult.chargingSpecialLunge = false;
							if (!this.agent.melee.specialLunge)
							{
								this.gc.audioHandler.FadeOnClients(this.agent, "ProtectiveShell");
								if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
								{
									this.agent.tr.eulerAngles = this.agent.melee.tr.eulerAngles;
									return;
								}
							}
						}
					}
					else if (this.agent.objectMult.chargingSpecialLunge)
					{
						this.agent.objectMult.chargingSpecialLunge = false;
						if (!this.agent.melee.specialLunge)
						{
							this.gc.audioHandler.FadeOnClients(this.agent, "LungePrepare");
							if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
							{
								this.agent.tr.eulerAngles = this.agent.melee.tr.eulerAngles;
								return;
							}
						}
					}
				}
				else if (this.agent.objectMult.chargingSpecialCharge)
				{
					this.agent.objectMult.chargingSpecialCharge = false;
					if (!this.agent.chargingForward)
					{
						this.gc.audioHandler.StopOnClients(this.agent, "ChargePrepare");
						if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
						{
							this.agent.tr.eulerAngles = this.agent.melee.tr.eulerAngles;
							return;
						}
					}
				}
			}
		}
	}

	public void RechargeSpecialAbilityImmediate()
	{
		if (this.rechargesSpecialAbility && this.agent.inventory.equippedSpecialAbility != null)
		{
			this.agent.inventory.equippedSpecialAbility.invItemCount = 0;
			if (this.agent.inventory.buffDisplay != null)
			{
				this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
			}
		}
	}

	public void RechargeSpecialAbility(string abilityName)
	{
		if (!this.startedRechargeSpecialAbility)
		{
			base.StartCoroutine(this.RechargeSpecialAbility2(abilityName));
		}
	}

	public bool CanRecharge()
	{
		return !this.agent.teleporting && !this.agent.dead && !this.agent.disappeared && !this.gc.cinematic;
	}

	private IEnumerator RechargeSpecialAbility2(string abilityName)
	{
		bool doStop = false;
		this.startedRechargeSpecialAbility = true;
		this.rechargesSpecialAbility = true;
		do
		{
			bool waited = false;
			if (this.agent.inventory.equippedSpecialAbility != null)
			{
				string invItemName = this.agent.inventory.equippedSpecialAbility.invItemName;
				if (invItemName == null)
				{
					goto IL_0C43;
				}
				uint num = <PrivateImplementationDetails>.ComputeStringHash(invItemName);
				InvItem myItem;
				if (num <= 2391385820U)
				{
					if (num <= 545708802U)
					{
						if (num != 213595888U)
						{
							if (num != 545708802U)
							{
								goto IL_0C43;
							}
							if (!(invItemName == "MindControl"))
							{
								goto IL_0C43;
							}
							if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
							{
								waited = true;
								yield return new WaitForSeconds(1f);
								if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0 && this.CanRecharge())
								{
									this.agent.inventory.equippedSpecialAbility.invItemCount--;
									if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
									{
										this.CreateBuffText("Recharged", this.agent.objectNetID);
										this.gc.audioHandler.Play(this.agent, "Recharge");
										if (this.agent.inventory.buffDisplay != null)
										{
											this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
										}
									}
								}
							}
						}
						else
						{
							if (!(invItemName == "ChloroformHankie"))
							{
								goto IL_0C43;
							}
							if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
							{
								waited = true;
								yield return new WaitForSeconds(1f);
								if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0 && this.CanRecharge())
								{
									this.agent.inventory.equippedSpecialAbility.invItemCount--;
									if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
									{
										this.CreateBuffText("Recharged", this.agent.objectNetID);
										this.gc.audioHandler.Play(this.agent, "Recharge");
									}
								}
							}
						}
					}
					else if (num != 1183256710U)
					{
						if (num != 2391385820U)
						{
							goto IL_0C43;
						}
						if (!(invItemName == "ProtectiveShell"))
						{
							goto IL_0C43;
						}
						int protectiveShellAmt = 50;
						if (this.agent.objectMult.chargingSpecialLunge)
						{
							yield return new WaitForSeconds(0.03f);
							if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
							{
								this.agent.inventory.equippedSpecialAbility.invItemCount--;
								if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0 && this.agent.objectMult.chargingSpecialLunge)
								{
									this.agent.objectMult.chargingSpecialLunge = false;
									if (!this.agent.melee.specialLunge)
									{
										this.gc.audioHandler.FadeOnClients(this.agent, "ProtectiveShell");
										if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
										{
											this.agent.tr.eulerAngles = this.agent.melee.tr.eulerAngles;
										}
										this.agent.objectMult.chargingSpecialLunge = false;
									}
								}
							}
						}
						else if (this.agent.inventory.equippedSpecialAbility.invItemCount < protectiveShellAmt)
						{
							waited = true;
							yield return new WaitForSeconds(0.1f);
							if (this.agent.inventory.equippedSpecialAbility.invItemCount < protectiveShellAmt && this.CanRecharge())
							{
								this.agent.inventory.equippedSpecialAbility.invItemCount++;
								if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0 && this.agent.inventory.buffDisplay != null)
								{
									this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
								}
							}
						}
					}
					else
					{
						if (!(invItemName == "LaserGun"))
						{
							goto IL_0C43;
						}
						myItem = this.agent.inventory.equippedSpecialAbility;
						float timeSinceLastShotThreshold = 2f;
						float num2 = 0.25f;
						if (this.hasTrait("LaserGunChargesFaster") || this.agent.oma.superSpecialAbility)
						{
							timeSinceLastShotThreshold = 1.25f;
							num2 = 0.15f;
						}
						if (myItem.invItemCount < myItem.rechargeAmountInverse)
						{
							yield return new WaitForSeconds(num2);
							if (!this.agent.dead && !this.agent.FellInHole() && !this.agent.teleporting && !this.agent.KnockedOut() && this.gc.loadComplete && !this.agent.finishedLevel && !this.agent.finishedLevelImmediate && !this.agent.finishedLevelRealMult && this.timeSinceLastShot > timeSinceLastShotThreshold && myItem.invItemCount < myItem.rechargeAmountInverse)
							{
								this.gc.mainGUI.invInterface.DirtySlots();
								myItem.invItemCount++;
							}
						}
					}
				}
				else if (num <= 3293489385U)
				{
					if (num != 2703190414U)
					{
						if (num != 3293489385U)
						{
							goto IL_0C43;
						}
						if (!(invItemName == "InvisibleLimitedItem"))
						{
							goto IL_0C43;
						}
						if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
						{
							waited = true;
							yield return new WaitForSeconds(1f);
							if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0 && this.CanRecharge())
							{
								this.agent.inventory.equippedSpecialAbility.invItemCount--;
								if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
								{
									this.CreateBuffText("Recharged", this.agent.objectNetID);
									this.gc.audioHandler.Play(this.agent, "Recharge");
								}
							}
						}
					}
					else
					{
						if (!(invItemName == "PowerSap"))
						{
							goto IL_0C43;
						}
						if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
						{
							waited = true;
							yield return new WaitForSeconds(1f);
							if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0 && this.CanRecharge())
							{
								this.agent.inventory.equippedSpecialAbility.invItemCount--;
								if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
								{
									this.CreateBuffText("Recharged", this.agent.objectNetID);
									this.gc.audioHandler.Play(this.agent, "Recharge");
									if (this.agent.inventory.buffDisplay != null)
									{
										this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
									}
								}
							}
						}
					}
				}
				else if (num != 3428428504U)
				{
					if (num != 3474116847U)
					{
						if (num != 4245105032U)
						{
							goto IL_0C43;
						}
						if (!(invItemName == "WerewolfTransform"))
						{
							goto IL_0C43;
						}
						if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
						{
							waited = true;
							yield return new WaitForSeconds(1f);
							if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0 && this.CanRecharge())
							{
								this.agent.inventory.equippedSpecialAbility.invItemCount--;
								if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
								{
									this.CreateBuffText("Recharged", this.agent.objectNetID);
									this.gc.audioHandler.Play(this.agent, "Recharge");
									if (this.agent.isPlayer != 0)
									{
										this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
									}
									if (this.agent.isPlayer == 0 && this.gc.serverPlayer)
									{
										base.StartCoroutine(this.RechargedWerewolfNPC());
									}
								}
							}
						}
					}
					else
					{
						if (!(invItemName == "Possess"))
						{
							goto IL_0C43;
						}
						if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
						{
							waited = true;
							yield return new WaitForSeconds(1f);
							if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0 && this.CanRecharge())
							{
								this.agent.inventory.equippedSpecialAbility.invItemCount--;
								if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
								{
									this.CreateBuffText("Recharged", this.agent.objectNetID);
									this.gc.audioHandler.Play(this.agent, "Recharge");
									if (this.agent.inventory.buffDisplay != null)
									{
										this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
									}
								}
							}
						}
					}
				}
				else
				{
					if (!(invItemName == "MechTransform"))
					{
						goto IL_0C43;
					}
					if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0)
					{
						waited = true;
						yield return new WaitForSeconds(1f);
						if (this.agent.inventory.equippedSpecialAbility.invItemCount > 0 && this.CanRecharge())
						{
							this.agent.inventory.equippedSpecialAbility.invItemCount--;
							if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0 && this.agent.inventory.buffDisplay != null)
							{
								this.agent.inventory.buffDisplay.specialAbilitySlot.MakeUsable();
							}
						}
					}
				}
				IL_0C64:
				myItem = null;
				goto IL_0C6B;
				IL_0C43:
				yield return new WaitForSeconds(0.1f);
				goto IL_0C64;
			}
			IL_0C6B:
			if (!waited)
			{
				yield return null;
			}
		}
		while (!doStop);
		yield break;
	}

	private IEnumerator RechargedWerewolfNPC()
	{
		yield return new WaitForSeconds(0.7f);
		if (this.agent.mostRecentGoalCode == goalType.Battle || (this.agent.mostRecentGoalCode == goalType.Flee && !this.agent.dead))
		{
			this.agent.statusEffects.WerewolfTransformStart();
			this.agent.objectMult.SpecialAbility("WerewolfTransform", null);
		}
		yield break;
	}

	public void StatusEffectsUpdate()
	{
		this.agent.killedByAgentIndirect = null;
		if (this.agent.attackCooldown > 0f)
		{
			this.agent.attackCooldown -= Time.deltaTime;
		}
		if (this.agent.objectMultAgent._dead)
		{
			if (this.agent.deadTime < 8f)
			{
				this.agent.deadTime += Time.deltaTime;
				if (this.agent.deadTime >= 5f && !this.agent.deadFiveSeconds)
				{
					this.agent.deadFiveSeconds = true;
					if (this.agent.isPlayer == 0)
					{
						this.gc.agentFixedUpdateList.Remove(this.agent);
					}
				}
			}
		}
		else
		{
			this.agent.deadTime = 0f;
		}
		if (this.agent.localPlayer)
		{
			if (this.agent.KnockedOut() && this.agent.knockedOutTime < 10f)
			{
				if (this.agent.isPlayer > 0)
				{
					this.agent.knockedOutTime += Time.deltaTime;
				}
				if (this.agent.knockedOutTime >= 10f)
				{
					this.Resurrect(true);
				}
			}
			this.timeSinceLastShot += Time.deltaTime;
		}
		if (this.agent.hasBitingAgent && this.agent.localPlayer)
		{
			Player player = this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1];
			if (player.GetButtonDown(this.gc.playerControl.attackStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.interactStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.cancelStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.inventoryStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.questsStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.statsStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.selectLeftStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.selectRightStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.selectUpStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.selectDownStr[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.item1Str[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.item2Str[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.item3Str[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.item4Str[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.item5Str[this.agent.isPlayer - 1]) || player.GetButtonDown(this.gc.playerControl.useHealthStr[this.agent.isPlayer - 1]) || player.GetButtonDown("TeleportToObjective"))
			{
				this.agent.bitingAgent.SetGettingBitByAgent(null);
				this.agent.SetBitingAgent(null);
			}
		}
		this.timeSinceLastDamaged += Time.deltaTime;
	}
}
