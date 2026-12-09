using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 4, sendInterval = 0.1f)]
public class Combat : NetworkBehaviour
{
	private GameController gc;

	private Agent agent;

	public Transform tr;

	public GameObject go;

	public bool inMeleeRange;

	[SyncVar]
	public bool inGunRange;

	public int advanceRetreat;

	public int strafe;

	public Danger avoidDanger;

	public Agent moveAwayFromAgent;

	public Agent moveAwayFromInCombatAgent;

	public float holdingAttack;

	public float AIHold;

	public int meleeStrength;

	public bool canChangeDirection;

	public int forwardBackChoice;

	[SyncVar]
	public bool canSee;

	public float personalCooldown;

	public float meleeJustHitCooldown;

	public float meleeJustHitTimeStart;

	public float meleeJustHitCloseCooldown;

	public float meleeJustHitCloseTimeStart;

	public float meleeJustBlockedCooldown;

	public float meleeJustBlockedTimeStart;

	public float rapidFireTime;

	public InvItem rapidFireWeapon;

	public float distOffset;

	public float gunPercentMod;

	public bool choseMeleeForLowObject;

	[SyncVar]
	public int meleeOpponentNum;

	public Agent previousMeleeOpponent;

	public bool clientMelee;

	public bool clientBattle;

	public bool clientCanSee;

	public Vector3 clientLastSawPosition;

	public bool onSearch;

	public bool clientSaysStop;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
	}

	private void Start()
	{
		this.go = base.gameObject;
		this.tr = base.transform;
		base.InvokeRepeating("CombatCheck", 0.01f, 0.1f);
		if (this.gc.scaledDown)
		{
			this.distOffset = 0.42624f;
		}
		else
		{
			this.distOffset = 0.79999995f;
		}
		if (this.agent.modMeleeSkill == 0)
		{
			this.meleeJustHitTimeStart = 0.5f;
			this.meleeJustHitCloseTimeStart = 0.5f;
			this.meleeJustBlockedTimeStart = 1f;
		}
		else if (this.agent.modMeleeSkill == 1)
		{
			this.meleeJustHitTimeStart = 0.5f;
			this.meleeJustHitCloseTimeStart = 0.3f;
			this.meleeJustBlockedTimeStart = 0.8f;
		}
		else if (this.agent.modMeleeSkill == 2)
		{
			this.meleeJustHitTimeStart = 0.5f;
			this.meleeJustHitCloseTimeStart = 0.3f;
			this.meleeJustBlockedTimeStart = 0.8f;
		}
	}

	public void ClientMelee()
	{
		if (!this.clientMelee && this.agent.isPlayer == 0)
		{
			this.clientMelee = true;
			this.inMeleeRange = false;
			if (this.agent.opponent != null)
			{
				this.clientLastSawPosition = this.agent.opponent.tr.position;
			}
			base.StartCoroutine(this.ClientMelee2());
		}
	}

	public IEnumerator ClientMelee2()
	{
		do
		{
			if (this.agent.mostRecentGoal == "Flee")
			{
				if (this.clientBattle)
				{
					this.agent.agentCollider.enabled = false;
					this.agent.StartCoroutine(this.agent.objectMultPlayfield.StartLerpingPosition(true));
				}
				this.clientBattle = false;
				bool flag = false;
				float num = Vector2.Distance(this.agent.objectSprite.tr.position, this.agent.opponent.objectSprite.tr.position);
				bool flag2 = this.agent.movement.HasLOSObject360(this.agent.opponent);
				if (num > this.distOffset * 3f && !this.inMeleeRange)
				{
					this.inMeleeRange = false;
				}
				else if (num > this.distOffset * 4f && this.inMeleeRange)
				{
					this.inMeleeRange = false;
				}
				else
				{
					this.inMeleeRange = true;
				}
				if ((this.agent.mostRecentGoal == "Battle" || this.agent.mostRecentGoal == "Flee") && !this.agent.dead && flag2 && this.inMeleeRange)
				{
					Agent agent = null;
					float num2 = 1000000f;
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent2 = this.gc.agentList[i];
						if (agent2.brain.active && !agent2.dead && agent2 != this.agent && agent2 != this.agent.opponent)
						{
							float num3 = Vector2.Distance(agent2.objectSprite.tr.position, this.agent.objectSprite.tr.position);
							if (num3 < num2 && num3 < 0.96f && this.agent.relationships.GetRel(agent2) != "Hateful")
							{
								agent = agent2;
								num2 = Vector2.Distance(agent2.objectSprite.tr.position, this.agent.objectSprite.tr.position);
							}
						}
					}
					if (agent != null)
					{
						this.moveAwayFromAgent = agent;
					}
					else
					{
						this.moveAwayFromAgent = null;
					}
					bool flag3 = false;
					if (this.agent.opponent.isPlayer == 0 && !this.agent.opponent.dead && this.agent.opponent.mostRecentGoal == "Flee")
					{
						if (this.agent.modMeleeSkill == 0)
						{
							flag = this.gc.percentChance(50);
						}
						else if (this.agent.modMeleeSkill == 1)
						{
							flag = this.gc.percentChance(65);
						}
						else
						{
							flag = this.gc.percentChance(75);
						}
						flag3 = true;
					}
					if ((this.agent.opponent.inventory.equippedWeapon.itemType == "WeaponProjectile" || this.agent.opponent.inventory.equippedWeapon.itemType == "WeaponThrown" || this.agent.opponent.objectAgent) && !flag3)
					{
						if (this.meleeJustHitCloseCooldown <= 0f)
						{
							if (this.agent.modMeleeSkill == 0)
							{
								flag = this.gc.percentChance(20);
							}
							else if (this.agent.modMeleeSkill == 1)
							{
								flag = this.gc.percentChance(30);
							}
							else
							{
								flag = this.gc.percentChance(40);
							}
							flag3 = true;
						}
						else
						{
							flag = false;
							flag3 = true;
						}
					}
					if (!flag3)
					{
						if (this.meleeJustBlockedCooldown <= 0f && this.meleeJustHitCooldown <= 0f)
						{
							if (this.agent.modMeleeSkill == 0)
							{
								flag = this.gc.percentChance(20);
							}
							else if (this.agent.modMeleeSkill == 1)
							{
								flag = this.gc.percentChance(30);
							}
							else
							{
								flag = this.gc.percentChance(40);
							}
						}
						else
						{
							flag = false;
						}
					}
					if (this.agent.dead || this.agent.frozen)
					{
						flag = false;
					}
					if (this.agent.opponent.gettingArrestedByAgent != null || this.agent.opponent.objectMult.gettingBitByAgent != null)
					{
						flag = false;
					}
					if (flag && !this.agent.bouncy && !this.moveAwayFromAgent)
					{
						this.agent.melee.Attack(this.agent.opponent);
					}
				}
			}
			else
			{
				this.clientBattle = true;
				this.agent.networkTransform.enabled = false;
				this.gc.playerAgent.objectMultPlayfield.CallCmdSetMultPos(this.agent.objectNetID, this.agent.tr.position);
				this.clientCanSee = this.agent.movement.HasLOSObject360(this.agent.opponent);
				this.CombatEngage();
				if (Vector2.Distance(this.agent.objectSprite.tr.position, this.clientLastSawPosition) <= 0.4f && !this.clientCanSee)
				{
					this.agent.opponent = null;
					this.gc.playerAgent.objectMultPlayfield.CallCmdStopCombat(this.agent.objectNetID);
				}
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (this.agent.opponent != null && !this.agent.dead);
		if (this.clientBattle)
		{
			if (!this.agent.dead)
			{
				this.agent.agentCollider.enabled = false;
			}
			this.clientBattle = false;
			if (!this.agent.dead)
			{
				this.agent.StartCoroutine(this.agent.objectMultPlayfield.StartLerpingPosition(true));
			}
		}
		this.clientMelee = false;
		this.inMeleeRange = false;
		yield break;
	}

	public void CombatCheck()
	{
		if (!this.agent.dead && this.agent.opponent != null)
		{
			if (this.agent.inCombat && this.agent.opponent)
			{
				this.CombatEngage();
			}
			else if (this.agent.inFleeCombat && this.agent.opponent.agentName != "Robot")
			{
				this.FleeCombatEngage();
			}
		}
	}

	public void CombatEngage()
	{
		Agent opponent = this.agent.opponent;
		Relationship relationship = this.agent.relationships.RelDic[opponent.UID];
		Relationship relationship2 = opponent.relationships.RelDic[this.agent.UID];
		float num = Vector2.Distance(this.agent.objectSprite.tr.position, opponent.objectSprite.tr.position);
		if (this.gc.serverPlayer && this.agent.objectMultPlayfield.clientHasControl)
		{
			this.agent.movement.PathStop();
			this.agent.pathing = 0;
			this.inMeleeRange = true;
			if (relationship.HasLOS(string.Empty))
			{
				this.agent.movement.RotateToObject(this.agent.opponent.go);
			}
			return;
		}
		if (this.gc.serverPlayer)
		{
			this.NetworkcanSee = relationship.HasLOS(string.Empty);
		}
		else
		{
			this.NetworkcanSee = this.clientCanSee;
		}
		bool flag = false;
		this.SetSawProjectileWeapon(opponent, relationship);
		if (!this.canSee)
		{
			if (this.gc.serverPlayer)
			{
				this.agent.finalDestPosition = relationship.lastSawPosition;
			}
			else
			{
				this.agent.finalDestPosition = this.clientLastSawPosition;
			}
			this.agent.finalDestObject = null;
			if (this.agent.pathing != 2)
			{
				this.agent.pathing = 1;
			}
			this.advanceRetreat = 0;
			this.strafe = 0;
			this.avoidDanger = null;
			this.moveAwayFromAgent = null;
			this.moveAwayFromInCombatAgent = null;
			if (opponent.isPlayer > 0 && !opponent.outOfControl)
			{
				for (int i = 0; i < this.gc.objectRealList.Count; i++)
				{
					ObjectReal objectReal = this.gc.objectRealList[i];
					if (objectReal.objectName == "CornerCombatHelper" && (double)Vector2.Distance(objectReal.tr.position, opponent.objectSprite.tr.position) < 1.28)
					{
						float num2 = Vector2.Distance(objectReal.tr.position, this.agent.objectSprite.tr.position);
						if ((double)num2 < 0.96)
						{
							this.agent.pathing = 0;
							this.advanceRetreat = 2;
						}
						else if (num2 < 1.28f)
						{
							this.agent.pathing = 0;
						}
					}
				}
			}
		}
		else
		{
			if (opponent.objectAgent && opponent.assignedObjectReal.bulletsCanPass)
			{
				this.agent.inventory.ChooseWeapon(true);
				this.choseMeleeForLowObject = true;
			}
			if (!this.gc.serverPlayer)
			{
				this.clientLastSawPosition = opponent.tr.position;
			}
		}
		if (this.choseMeleeForLowObject)
		{
			if (!opponent.objectAgent)
			{
				this.choseMeleeForLowObject = false;
			}
			else if (opponent.objectAgent && !opponent.assignedObjectReal.bulletsCanPass)
			{
				this.choseMeleeForLowObject = false;
			}
			if (!this.choseMeleeForLowObject)
			{
				this.agent.inventory.ChooseWeapon();
			}
		}
		if (this.agent.inventory.equippedWeapon.itemType == "WeaponMelee" && this.canSee)
		{
			bool flag2 = false;
			if ((opponent.isPlayer == 0 || opponent.outOfControl) && relationship2.relType != "Hateful" && !opponent.objectAgent)
			{
				this.agent.finalDestObject = opponent;
				this.agent.finalDestPosition = opponent.tr.position;
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				flag2 = true;
			}
			bool flag3 = true;
			if (this.agent.movement.HasShotLineGlassWall(opponent))
			{
				flag3 = false;
			}
			if (((num > this.distOffset * 3f && !this.inMeleeRange) || flag3) && !flag2)
			{
				this.agent.finalDestObject = opponent;
				this.agent.finalDestPosition = opponent.tr.position;
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
			}
			else if (((num > this.distOffset * 4f && this.inMeleeRange) || flag3) && !flag2)
			{
				this.inMeleeRange = false;
				this.agent.finalDestObject = opponent;
				this.agent.finalDestPosition = opponent.tr.position;
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
			}
			else if (((!this.agent.movement.HasLOSCombat(opponent) && num > this.distOffset) || flag3) && !flag2)
			{
				this.inMeleeRange = false;
				this.agent.finalDestObject = opponent;
				this.agent.finalDestPosition = opponent.tr.position;
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
			}
			else
			{
				if (!flag2)
				{
					this.agent.movement.PathStop();
					this.agent.pathing = 0;
					this.inMeleeRange = true;
					this.agent.movement.RotateToObject(opponent.go);
				}
				if (this.agent.dangersAvoid.Count > 0)
				{
					Danger danger = null;
					float num3 = 1000000f;
					for (int j = 0; j < this.agent.dangersAvoid.Count; j++)
					{
						Danger danger2 = this.agent.dangersAvoid[j];
						if (danger2.avoidInCombat && Vector2.Distance(danger2.tr.position, this.agent.tr.position) < num3)
						{
							danger = danger2;
							num3 = Vector2.Distance(danger2.tr.position, this.agent.tr.position);
						}
					}
					this.avoidDanger = danger;
					if (this.avoidDanger != null && this.strafe == 0)
					{
						this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
					}
				}
				else
				{
					this.avoidDanger = null;
				}
				Agent agent = null;
				Agent agent2 = null;
				float num4 = 1000000f;
				float num5 = 1000000f;
				for (int k = 0; k < this.gc.agentList.Count; k++)
				{
					Agent agent3 = this.gc.agentList[k];
					if (agent3.brain.active && !agent3.dead && agent3 != this.agent && agent3 != opponent)
					{
						float num6 = Vector2.Distance(agent3.objectSprite.tr.position, this.agent.objectSprite.tr.position);
						if (num6 < num4 && num6 < 0.96f && this.agent.relationships.GetRel(agent3) != "Hateful")
						{
							agent = agent3;
							num4 = Vector2.Distance(agent3.objectSprite.tr.position, this.agent.objectSprite.tr.position);
						}
						else if (num6 < num5 && num6 < 2.4f && agent3.mostRecentGoal == "Battle")
						{
							agent2 = agent3;
							num5 = Vector2.Distance(agent3.objectSprite.tr.position, this.agent.objectSprite.tr.position);
						}
					}
				}
				if (agent != null)
				{
					this.moveAwayFromAgent = agent;
				}
				else
				{
					this.moveAwayFromAgent = null;
				}
				if (agent2 != null)
				{
					this.moveAwayFromInCombatAgent = agent2;
				}
				else
				{
					this.moveAwayFromInCombatAgent = null;
				}
				if (this.moveAwayFromAgent != null && this.agent.opponent.mostRecentGoal == "Flee" && this.moveAwayFromAgent.relationships.GetRel(this.agent) == "Aligned" && (this.moveAwayFromAgent.isPlayer == 0 || this.moveAwayFromAgent.outOfControl))
				{
					this.moveAwayFromAgent = null;
				}
				if (this.moveAwayFromInCombatAgent != null && this.agent.opponent.mostRecentGoal == "Flee" && this.moveAwayFromInCombatAgent.relationships.GetRel(this.agent) == "Aligned" && (this.moveAwayFromInCombatAgent.isPlayer == 0 || this.moveAwayFromAgent.outOfControl))
				{
					this.moveAwayFromInCombatAgent = null;
				}
				if (agent != null && this.strafe == 0)
				{
					this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
				}
				if ((opponent.inventory.equippedWeapon.itemType == "WeaponProjectile" || opponent.inventory.equippedWeapon.itemType == "WeaponThrown" || opponent.objectAgent) && this.avoidDanger == null)
				{
					if (num < this.distOffset)
					{
						this.forwardBackChoice = 2;
					}
					else
					{
						this.forwardBackChoice = 1;
					}
				}
				else if (num < this.distOffset)
				{
					this.forwardBackChoice = 2;
				}
				else if (num >= this.distOffset && num < this.distOffset * 3f && this.canChangeDirection)
				{
					if (this.agent.modMeleeSkill == 0)
					{
						this.forwardBackChoice = this.gc.Choose<int>(0, 0, new int[] { 0, 0, 1, 1 });
					}
					else
					{
						this.forwardBackChoice = this.gc.Choose<int>(1, 1, new int[] { 1, 1, 2 });
					}
				}
				else if (num >= this.distOffset * 3f)
				{
					this.forwardBackChoice = 1;
				}
				if (this.agent.weaponCooldown > 0f && opponent.inventory.equippedWeapon.itemType != "WeaponProjectile" && opponent.inventory.equippedWeapon.itemType != "WeaponThrown" && !opponent.objectAgent)
				{
					this.forwardBackChoice = 2;
				}
				if (!opponent.dead && opponent.mostRecentGoal == "Flee")
				{
					this.forwardBackChoice = 1;
				}
				if (this.forwardBackChoice == 0)
				{
					this.advanceRetreat = 0;
				}
				else if (this.forwardBackChoice == 1)
				{
					this.advanceRetreat = 1;
				}
				else if (this.forwardBackChoice == 2)
				{
					this.advanceRetreat = 2;
				}
				if ((opponent.inventory.equippedWeapon.itemType == "WeaponProjectile" || opponent.inventory.equippedWeapon.itemType == "WeaponThrown" || opponent.objectAgent) && this.avoidDanger == null && this.moveAwayFromAgent == null && this.moveAwayFromInCombatAgent == null)
				{
					this.strafe = 0;
				}
				else if (this.strafe > 0 && this.canChangeDirection)
				{
					GameController gameController = this.gc;
					int num7 = 1;
					int num8 = 1;
					int[] array = new int[2];
					array[0] = 1;
					if (gameController.Choose<int>(num7, num8, array) == 0)
					{
						this.strafe = 0;
					}
				}
				else if (this.canChangeDirection)
				{
					int num9;
					if (this.agent.modMeleeSkill == 0)
					{
						num9 = 0;
					}
					else
					{
						num9 = this.gc.Choose<int>(0, 0, new int[] { 0, 0, 1 });
					}
					if (num9 == 1)
					{
						this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
					}
				}
				if (!opponent.dead && opponent.mostRecentGoal == "Flee")
				{
					this.strafe = 0;
				}
				this.CollideCheck();
				float num10 = 0f;
				if (opponent.isPlayer > 0 && !opponent.outOfControl)
				{
					num10 = this.distOffset;
				}
				if (num < this.distOffset * 2f + num10)
				{
					bool flag4 = false;
					bool flag5 = true;
					if (opponent.isPlayer == 0 && !opponent.dead && opponent.mostRecentGoal == "Flee")
					{
						if (this.agent.modMeleeSkill == 0)
						{
							flag = this.gc.percentChance(50);
						}
						else if (this.agent.modMeleeSkill == 1)
						{
							flag = this.gc.percentChance(65);
						}
						else
						{
							flag = this.gc.percentChance(75);
						}
						flag4 = true;
					}
					if ((opponent.inventory.equippedWeapon.itemType == "WeaponProjectile" || opponent.inventory.equippedWeapon.itemType == "WeaponThrown" || opponent.objectAgent) && !flag4)
					{
						if (this.meleeJustHitCloseCooldown <= 0f)
						{
							if (opponent.objectAgent && this.agent.assignedAgent != null && this.agent.assignedAgent.assignedObjectReal != null && this.agent.assignedAgent.assignedObjectReal.dangerousAttackable)
							{
								this.agent.SetTraversable("AttackingDangerousObject");
								if (this.agent.modMeleeSkill == 0)
								{
									flag = this.gc.percentChance(40);
								}
								else if (this.agent.modMeleeSkill == 1)
								{
									flag = this.gc.percentChance(60);
								}
								else
								{
									flag = this.gc.percentChance(80);
								}
								flag4 = true;
							}
							if (!flag4)
							{
								if (this.agent.modMeleeSkill == 0)
								{
									flag = this.gc.percentChance(20);
								}
								else if (this.agent.modMeleeSkill == 1)
								{
									flag = this.gc.percentChance(30);
								}
								else
								{
									flag = this.gc.percentChance(40);
								}
								flag4 = true;
							}
						}
						else
						{
							flag = false;
							this.advanceRetreat = 0;
							flag4 = true;
						}
					}
					if (!flag4)
					{
						if (this.meleeJustBlockedCooldown <= 0f && this.meleeJustHitCooldown <= 0f)
						{
							if (this.agent.modMeleeSkill == 0)
							{
								flag = this.gc.percentChance(20);
							}
							else if (this.agent.modMeleeSkill == 1)
							{
								flag = this.gc.percentChance(30);
							}
							else
							{
								flag = this.gc.percentChance(40);
							}
							if (opponent.isPlayer != 0 && !opponent.localPlayer)
							{
								flag5 = false;
							}
						}
						else
						{
							flag = false;
							flag5 = false;
						}
					}
					if (opponent.gettingArrestedByAgent != null || opponent.objectMult.gettingBitByAgent != null)
					{
						flag = false;
					}
					if (this.moveAwayFromAgent != null && !this.agent.DontHitAlignedCheck(this.moveAwayFromAgent))
					{
						this.moveAwayFromAgent = null;
					}
					if (((flag && !this.agent.bouncy && !this.moveAwayFromAgent) || this.agent.justKnocked > 0f || (relationship2.relType != "Hateful" && !opponent.objectAgent)) && flag5 && this.gc.levelType != "Tutorial")
					{
						this.meleeStrength = 0;
						this.agent.melee.Attack(opponent);
						this.AIHold = 0.1f;
					}
				}
			}
		}
		if ((this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile" || this.agent.inventory.equippedWeapon.itemType == "WeaponThrown") && this.canSee)
		{
			bool flag6 = true;
			if (this.agent.movement.HasShotLineGlassWall(opponent))
			{
				flag6 = false;
			}
			if ((num > this.distOffset * 10f && !this.inGunRange) || flag6)
			{
				this.agent.finalDestObject = opponent;
				this.agent.finalDestPosition = opponent.tr.position;
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				this.ShootFar(relationship, num);
			}
			else if (num > this.distOffset * 8f && this.inGunRange)
			{
				this.NetworkinGunRange = false;
				this.agent.finalDestObject = opponent;
				this.agent.finalDestPosition = opponent.tr.position;
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				this.ShootFar(relationship, num);
			}
			else
			{
				this.agent.movement.PathStop();
				this.agent.pathing = 0;
				this.NetworkinGunRange = true;
				this.agent.movement.RotateToObject(opponent.go);
				if (this.agent.dangersAvoid.Count > 0)
				{
					Danger danger3 = null;
					float num11 = 1000000f;
					for (int l = 0; l < this.agent.dangersAvoid.Count; l++)
					{
						Danger danger4 = this.agent.dangersAvoid[l];
						if (danger4.avoidInCombat && Vector2.Distance(danger4.tr.position, this.agent.tr.position) < num11)
						{
							danger3 = danger4;
							num11 = Vector2.Distance(danger4.tr.position, this.agent.tr.position);
						}
					}
					this.avoidDanger = danger3;
					if (this.avoidDanger != null && this.strafe == 0)
					{
						this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
					}
				}
				else
				{
					this.avoidDanger = null;
				}
				if (num >= this.distOffset * 6f)
				{
					this.forwardBackChoice = 1;
				}
				else if (num >= this.distOffset * 4f && num < this.distOffset * 6f && this.canChangeDirection)
				{
					if (this.agent.modGunSkill == 0)
					{
						this.forwardBackChoice = 0;
					}
					else if (this.agent.modGunSkill == 1)
					{
						this.forwardBackChoice = this.gc.Choose<int>(0, 0, new int[] { 2, 2, 1 });
					}
					else
					{
						this.forwardBackChoice = this.gc.Choose<int>(2, 2, new int[] { 2, 1 });
					}
				}
				else if (num < this.distOffset * 4f)
				{
					if (this.agent.modGunSkill == 0)
					{
						this.forwardBackChoice = 0;
					}
					else if (this.agent.modGunSkill == 1)
					{
						this.forwardBackChoice = this.gc.Choose<int>(2, 2, new int[2]);
					}
					else
					{
						this.forwardBackChoice = 2;
					}
				}
				if (this.forwardBackChoice == 0)
				{
					this.advanceRetreat = 0;
				}
				else if (this.forwardBackChoice == 1)
				{
					this.advanceRetreat = 1;
				}
				else if (this.forwardBackChoice == 2)
				{
					this.advanceRetreat = 2;
				}
				bool flag7 = false;
				if (this.agent.weaponCooldown <= 0f && this.personalCooldown <= 0f && this.rapidFireTime <= 0f)
				{
					if (this.agent.inventory.equippedWeapon.rapidFire)
					{
						if (this.agent.modGunSkill == 0)
						{
							flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
						}
						else if (this.agent.modGunSkill == 1)
						{
							flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
						}
						else if (this.agent.modGunSkill == 2)
						{
							flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
						}
					}
					else if (this.agent.modGunSkill == 0)
					{
						flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
					}
					else if (this.agent.modGunSkill == 1)
					{
						flag = this.gc.percentChance((int)(50f * this.gunPercentMod));
					}
					else if (this.agent.modGunSkill == 2)
					{
						flag = this.gc.percentChance((int)(75f * this.gunPercentMod));
					}
					if (opponent.gettingArrestedByAgent != null || opponent.objectMult.gettingBitByAgent != null)
					{
						flag = false;
					}
					if (flag && !this.agent.bouncy)
					{
						if (this.agent.movement.HasShotLine(opponent))
						{
							if (this.agent.inventory.equippedWeapon.rapidFire)
							{
								this.DoRapidFire();
							}
							else
							{
								this.agent.gun.CheckAttack(false);
							}
							this.SetPersonalCooldown();
						}
						else
						{
							flag7 = true;
							if (this.strafe == 0)
							{
								this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
							}
						}
					}
				}
				if (!flag7)
				{
					if (this.strafe > 0 && this.canChangeDirection)
					{
						GameController gameController2 = this.gc;
						int num12 = 1;
						int num13 = 1;
						int[] array2 = new int[2];
						array2[0] = 1;
						if (gameController2.Choose<int>(num12, num13, array2) == 0)
						{
							this.strafe = 0;
						}
					}
					else if (this.canChangeDirection)
					{
						int num9;
						if (this.agent.modGunSkill == 0)
						{
							num9 = 0;
						}
						else if (this.agent.modGunSkill == 1)
						{
							num9 = 0;
						}
						else
						{
							num9 = this.gc.Choose<int>(0, 0, new int[] { 0, 1 });
						}
						if (num9 == 1)
						{
							this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
						}
					}
					this.CollideCheck();
				}
			}
		}
		if (!this.canChangeDirection)
		{
			this.canChangeDirection = true;
		}
		else
		{
			this.canChangeDirection = false;
		}
	}

	public void FleeCombatEngage()
	{
		Agent opponent = this.agent.opponent;
		Relationship relationship = this.agent.relationships.RelDic[opponent.UID];
		float num = Vector2.Distance(this.agent.objectSprite.tr.position, opponent.objectSprite.tr.position);
		this.NetworkcanSee = relationship.HasLOS("360");
		bool flag = false;
		this.SetSawProjectileWeapon(opponent, relationship);
		if (this.agent.inventory.equippedWeapon.itemType == "WeaponMelee" && this.canSee)
		{
			if (num < this.distOffset * 1.5f)
			{
				if (this.agent.modMeleeSkill == 0)
				{
					flag = this.gc.percentChance(25);
				}
				else if (this.agent.modMeleeSkill == 1)
				{
					flag = this.gc.percentChance(40);
				}
				else
				{
					flag = this.gc.percentChance(60);
				}
				if (opponent.gettingArrestedByAgent != null || opponent.objectMult.gettingBitByAgent != null)
				{
					flag = false;
				}
				if (flag && !this.agent.bouncy && !this.moveAwayFromAgent && this.gc.levelType != "Tutorial")
				{
					this.meleeStrength = 0;
					this.agent.melee.Attack(opponent);
					this.AIHold = 0.1f;
				}
			}
			if (flag && !this.agent.bouncy && !this.moveAwayFromAgent && this.gc.levelType != "Tutorial")
			{
				this.meleeStrength = 0;
				this.agent.melee.Attack(opponent);
				this.AIHold = 0.1f;
			}
		}
		if ((this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile" || this.agent.inventory.equippedWeapon.itemType == "WeaponThrown") && this.canSee)
		{
			if (num <= this.distOffset * 8f)
			{
				this.NetworkinGunRange = true;
				if (this.agent.weaponCooldown <= 0f && this.personalCooldown <= 0f && this.rapidFireTime <= 0f)
				{
					if (this.agent.inventory.equippedWeapon.rapidFire)
					{
						if (this.agent.modGunSkill == 0)
						{
							flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
						}
						else if (this.agent.modGunSkill == 1)
						{
							flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
						}
						else if (this.agent.modGunSkill == 2)
						{
							flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
						}
					}
					else if (this.agent.modGunSkill == 0)
					{
						flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
					}
					else if (this.agent.modGunSkill == 1)
					{
						flag = this.gc.percentChance((int)(50f * this.gunPercentMod));
					}
					else if (this.agent.modGunSkill == 2)
					{
						flag = this.gc.percentChance((int)(75f * this.gunPercentMod));
					}
					if (opponent.gettingArrestedByAgent != null || opponent.objectMult.gettingBitByAgent != null)
					{
						flag = false;
					}
					if (flag && !this.agent.bouncy && this.agent.movement.HasShotLine(opponent))
					{
						if (this.agent.inventory.equippedWeapon.rapidFire)
						{
							this.DoRapidFire();
						}
						else
						{
							this.agent.gun.CheckAttack(false);
						}
						this.SetPersonalCooldown();
					}
				}
			}
			else
			{
				this.NetworkinGunRange = false;
			}
		}
	}

	public void ShootFar(Relationship rel, float dist)
	{
		Agent opponent = this.agent.opponent;
		this.NetworkcanSee = rel.HasLOS("360");
		bool flag = false;
		if ((this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile" || this.agent.inventory.equippedWeapon.itemType == "WeaponThrown") && this.canSee && ((this.agent.accuracyStatMod == 1 && dist <= this.distOffset * 12f) || (this.agent.accuracyStatMod == 2 && dist <= this.distOffset * 14f) || (this.agent.accuracyStatMod == 3 && dist <= this.distOffset * 16f)))
		{
			this.NetworkinGunRange = true;
			if (this.agent.weaponCooldown <= 0f && this.personalCooldown <= 0f && this.rapidFireTime <= 0f)
			{
				if (this.agent.inventory.equippedWeapon.rapidFire)
				{
					if (this.agent.modGunSkill == 0)
					{
						flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
					}
					else if (this.agent.modGunSkill == 1)
					{
						flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
					}
					else if (this.agent.modGunSkill == 2)
					{
						flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
					}
				}
				else if (this.agent.modGunSkill == 0)
				{
					flag = this.gc.percentChance((int)(25f * this.gunPercentMod));
				}
				else if (this.agent.modGunSkill == 1)
				{
					flag = this.gc.percentChance((int)(50f * this.gunPercentMod));
				}
				else if (this.agent.modGunSkill == 2)
				{
					flag = this.gc.percentChance((int)(75f * this.gunPercentMod));
				}
				if (opponent.gettingArrestedByAgent != null || opponent.objectMult.gettingBitByAgent != null)
				{
					flag = false;
				}
				if (flag && !this.agent.bouncy && this.agent.movement.HasShotLine(opponent))
				{
					if (this.agent.inventory.equippedWeapon.rapidFire)
					{
						this.DoRapidFire();
					}
					else
					{
						this.agent.gun.CheckAttack(false);
					}
					this.SetPersonalCooldown();
				}
			}
		}
	}

	public void SetSawProjectileWeapon(Agent opponent, Relationship rel)
	{
		this.gunPercentMod = 1f;
		if (opponent.inventory.equippedWeapon.itemType == "WeaponProjectile" || opponent.inventory.equippedWeapon.itemType == "WeaponThrown")
		{
			if (!rel.sawProjectileWeapon)
			{
				rel.sawProjectileWeapon = true;
			}
		}
		else
		{
			this.gunPercentMod = 0.75f;
		}
	}

	public void DoRapidFire()
	{
		this.rapidFireWeapon = this.agent.inventory.equippedWeapon;
		if (this.agent.modGunSkill == 0)
		{
			this.rapidFireTime = global::UnityEngine.Random.Range(0.1f, 0.25f);
		}
		else if (this.agent.modGunSkill == 1)
		{
			this.rapidFireTime = global::UnityEngine.Random.Range(0.1f, 0.25f);
		}
		else if (this.agent.modGunSkill == 2)
		{
			this.rapidFireTime = global::UnityEngine.Random.Range(0.1f, 0.25f);
		}
	}

	public void SetPersonalCooldown()
	{
		if (this.agent.inventory.equippedWeapon.itemType == "WeaponThrown")
		{
			this.personalCooldown = 1f;
		}
		else if (this.agent.inventory.equippedWeapon.invItemName == "RocketLauncher")
		{
			if (this.agent.modGunSkill == 0)
			{
				this.personalCooldown = 1.5f;
			}
			else if (this.agent.modGunSkill == 1)
			{
				this.personalCooldown = 1.2f;
			}
			else if (this.agent.modGunSkill == 2)
			{
				this.personalCooldown = 0.8f;
			}
		}
		else if (this.agent.modGunSkill == 0)
		{
			this.personalCooldown = 0.5f;
		}
		else if (this.agent.modGunSkill == 1)
		{
			this.personalCooldown = 0.3f;
		}
		else if (this.agent.modGunSkill == 2)
		{
			this.personalCooldown = 0.2f;
		}
	}

	public void CollideCheck()
	{
		this.agent.agentHelperTr.localPosition = new Vector3(0f, -0.32f, 0f);
		Vector3 position = this.agent.agentHelperTr.position;
		this.agent.agentHelperTr.localPosition = new Vector3(0f, 0.32f, 0f);
		Vector3 position2 = this.agent.agentHelperTr.position;
		this.agent.agentHelperTr.localPosition = new Vector3(-0.32f, 0f, 0f);
		Vector3 position3 = this.agent.agentHelperTr.position;
		this.agent.agentHelperTr.localPosition = new Vector3(0.32f, 0f, 0f);
		Vector3 position4 = this.agent.agentHelperTr.position;
		if (this.strafe == 1)
		{
			if (this.gc.tileInfo.IsOverlapping(position2, "Anything"))
			{
				this.strafe = 0;
			}
		}
		else if (this.strafe == 2 && this.gc.tileInfo.IsOverlapping(position, "Anything"))
		{
			this.strafe = 0;
		}
		if (this.advanceRetreat == 2)
		{
			if (this.gc.tileInfo.IsOverlapping(position3, "Anything"))
			{
				this.advanceRetreat = 0;
			}
		}
		else if (this.advanceRetreat == 1 && this.gc.tileInfo.IsOverlapping(position4, "Anything"))
		{
			this.advanceRetreat = 0;
			this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
		}
	}

	public void UpdateCombat()
	{
		if (this.personalCooldown > 0f)
		{
			this.personalCooldown -= Time.deltaTime;
		}
		if (this.meleeJustHitCooldown > 0f)
		{
			this.meleeJustHitCooldown -= Time.deltaTime;
		}
		if (this.meleeJustHitCloseCooldown > 0f)
		{
			this.meleeJustHitCloseCooldown -= Time.deltaTime;
		}
		if (this.meleeJustBlockedCooldown > 0f)
		{
			this.meleeJustBlockedCooldown -= Time.deltaTime;
		}
		if (this.rapidFireTime > 0f)
		{
			if (this.agent.opponent != null)
			{
				if (!this.agent.opponent.dead)
				{
					this.rapidFireTime -= Time.deltaTime;
					if (this.agent.inventory.equippedWeapon == this.rapidFireWeapon)
					{
						this.agent.gun.CheckAttack(false);
					}
					else
					{
						this.rapidFireTime = 0f;
					}
				}
				else
				{
					this.rapidFireTime = 0f;
				}
			}
			else
			{
				this.rapidFireTime = 0f;
			}
		}
	}

	public void LateUpdateCombat()
	{
		if (!this.gc.loadComplete || this.agent.objectAgent)
		{
			return;
		}
		if (this.agent.jumped)
		{
			this.agent.agentHitboxScript.shadowTr.position = new Vector3(this.agent.agentSpriteContainer.position.x, this.agent.agentSpriteContainer.position.y - 0.32f * this.agent.agentSpriteTransform.localScale.x, this.agent.agentHitboxScript.shadowTr.position.z);
			this.agent.playerIdentifierTr.position = new Vector3(this.agent.agentSpriteContainer.position.x, this.agent.agentSpriteContainer.position.y - 0.3f * this.agent.agentSpriteTransform.localScale.x, this.agent.playerIdentifierTr.position.z);
		}
		else
		{
			this.agent.agentHitboxScript.shadowTr.localPosition = new Vector3(0f, -0.32f, 0f);
			if (this.agent.underWater)
			{
				if (this.agent.agentSpriteTransform.localScale.x > 1f)
				{
					this.agent.playerIdentifierTr.position = new Vector3(this.agent.agentSpriteContainer.position.x, this.agent.agentSpriteContainer.position.y - 0.34f * this.agent.agentSpriteTransform.localScale.x, this.agent.playerIdentifierTr.position.z);
				}
				else
				{
					this.agent.playerIdentifierTr.position = new Vector3(this.agent.agentSpriteContainer.position.x, this.agent.agentSpriteContainer.position.y - 0.34f, this.agent.playerIdentifierTr.position.z);
				}
			}
			else
			{
				try
				{
					this.agent.playerIdentifierTr.localPosition = new Vector3(0f, -0.3f, 0f);
				}
				catch
				{
					Debug.LogError("ddsadsa " + this.agent);
				}
			}
		}
	}

	public void FixedUpdateCombat()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && this.meleeOpponentNum != 0)
			{
				this.agent.walking = true;
				return;
			}
			if (!this.gc.serverPlayer && !this.clientBattle)
			{
				return;
			}
		}
		if (((this.agent.inCombat && !this.agent.objectMultPlayfield.clientHasControl) || this.clientBattle) && this.agent.pathing == 0 && this.agent.opponent != null)
		{
			Vector2 vector = this.tr.eulerAngles;
			bool flag = false;
			switch (this.advanceRetreat)
			{
			case 1:
				vector += Vector2.right;
				flag = true;
				break;
			case 2:
				vector -= Vector2.right;
				flag = true;
				break;
			}
			switch (this.strafe)
			{
			case 1:
				vector += Vector2.up;
				flag = true;
				break;
			case 2:
				vector -= Vector2.up;
				flag = true;
				break;
			}
			if (this.avoidDanger != null)
			{
				this.agent.movement.RotateToObject(this.avoidDanger.go);
				vector -= Vector2.right;
				flag = true;
			}
			else if (this.moveAwayFromAgent != null)
			{
				this.agent.movement.RotateToObject(this.moveAwayFromAgent.go);
				vector -= Vector2.right;
				flag = true;
			}
			else if (this.moveAwayFromInCombatAgent != null)
			{
				this.agent.movement.RotateToObject(this.moveAwayFromInCombatAgent.go);
				vector -= Vector2.right;
				flag = true;
			}
			if (flag)
			{
				if (!this.agent.walking)
				{
					this.agent.walking = true;
				}
			}
			else if (this.agent.walking)
			{
				this.agent.walking = false;
			}
			if (this.agent.melee.canMove)
			{
				if (this.agent.confused)
				{
					vector = new Vector2(this.agent.pathfindingAI.confusedDir.x, this.agent.pathfindingAI.confusedDir.y);
				}
				this.agent.rb.AddRelativeForce(vector.normalized * this.agent.GetCurSpeed());
			}
			if (this.avoidDanger != null)
			{
				this.agent.movement.RotateToObject(this.agent.opponent.go);
			}
			else if (this.moveAwayFromAgent != null)
			{
				this.agent.movement.RotateToObject(this.agent.opponent.go);
			}
			else if (this.moveAwayFromInCombatAgent != null)
			{
				this.agent.movement.RotateToObject(this.agent.opponent.go);
			}
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkinGunRange
	{
		get
		{
			return this.inGunRange;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.inGunRange, 1U);
		}
	}

	public bool NetworkcanSee
	{
		get
		{
			return this.canSee;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.canSee, 2U);
		}
	}

	public int NetworkmeleeOpponentNum
	{
		get
		{
			return this.meleeOpponentNum;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.meleeOpponentNum, 4U);
		}
	}

	public override int GetNetworkChannel()
	{
		return 4;
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		if (forceAll)
		{
			writer.Write(this.inGunRange);
			writer.Write(this.canSee);
			writer.WritePackedUInt32((uint)this.meleeOpponentNum);
			return true;
		}
		bool flag = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.inGunRange);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.canSee);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.meleeOpponentNum);
		}
		if (!flag)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			this.inGunRange = reader.ReadBoolean();
			this.canSee = reader.ReadBoolean();
			this.meleeOpponentNum = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.inGunRange = reader.ReadBoolean();
		}
		if ((num & 2) != 0)
		{
			this.canSee = reader.ReadBoolean();
		}
		if ((num & 4) != 0)
		{
			this.meleeOpponentNum = (int)reader.ReadPackedUInt32();
		}
	}
}
