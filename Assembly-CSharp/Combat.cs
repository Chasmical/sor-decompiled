using System;
using System.Collections;
using System.Collections.Generic;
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

	public bool hasAvoidDanger;

	public bool hasMoveAwayFromAgent;

	public bool hasMoveAwayFromInCombatAgent;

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

	public float rapidFireTimeAfter;

	public InvItem rapidFireWeapon;

	public float specialAttackTime;

	public float specialAttackTime2;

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

	public float chargingAngle;

	public bool canTakeDrugs;

	[SyncVar]
	public bool tookDrugs;

	public bool usingSpecialAbilityWeapon;

	public bool wasUsingSpecialAbilityWeapon;

	public void RevertAllVars()
	{
		this.inMeleeRange = false;
		this.NetworkinGunRange = false;
		this.advanceRetreat = 0;
		this.strafe = 0;
		this.avoidDanger = null;
		this.moveAwayFromAgent = null;
		this.moveAwayFromInCombatAgent = null;
		this.hasAvoidDanger = false;
		this.hasMoveAwayFromAgent = false;
		this.hasMoveAwayFromInCombatAgent = false;
		this.holdingAttack = 0f;
		this.AIHold = 0f;
		this.meleeStrength = 0;
		this.canChangeDirection = false;
		this.forwardBackChoice = 0;
		this.NetworkcanSee = false;
		this.personalCooldown = 0f;
		this.meleeJustHitCooldown = 0f;
		this.meleeJustHitTimeStart = 0f;
		this.meleeJustHitCloseCooldown = 0f;
		this.meleeJustHitCloseTimeStart = 0f;
		this.meleeJustBlockedCooldown = 0f;
		this.meleeJustBlockedTimeStart = 0f;
		this.rapidFireTime = 0f;
		this.rapidFireTimeAfter = 0f;
		this.rapidFireWeapon = null;
		this.specialAttackTime = 0f;
		this.specialAttackTime2 = 0f;
		this.distOffset = 0f;
		this.gunPercentMod = 0f;
		this.choseMeleeForLowObject = false;
		this.NetworkmeleeOpponentNum = 0;
		this.previousMeleeOpponent = null;
		this.clientMelee = false;
		this.clientBattle = false;
		this.clientCanSee = false;
		this.clientLastSawPosition = Vector3.zero;
		this.onSearch = false;
		this.clientSaysStop = false;
		this.chargingAngle = 0f;
		this.canTakeDrugs = false;
		this.NetworktookDrugs = false;
		this.usingSpecialAbilityWeapon = false;
		this.wasUsingSpecialAbilityWeapon = false;
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
	}

	private void Start()
	{
		this.go = base.gameObject;
		this.tr = base.transform;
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

	public void RecycleStart()
	{
		this.Start();
	}

	public void ClientMelee()
	{
		if (!this.clientMelee && this.agent.isPlayer == 0)
		{
			this.clientMelee = true;
			this.inMeleeRange = false;
			if (this.agent.hasOpponent)
			{
				this.clientLastSawPosition = this.agent.opponent.curPosLateUpdate;
			}
			base.StartCoroutine(this.ClientMelee2());
		}
	}

	public IEnumerator ClientMelee2()
	{
		do
		{
			if (this.agent.mostRecentGoalCode == goalType.Flee)
			{
				if (this.clientBattle)
				{
					this.agent.agentCollider.enabled = false;
					this.agent.StartCoroutine(this.agent.objectMultPlayfield.StartLerpingPosition(true));
				}
				this.clientBattle = false;
				bool flag = false;
				float num = Vector2.Distance(this.agent.curPosLateUpdate, this.agent.opponent.curPosLateUpdate);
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
				if ((this.agent.mostRecentGoalCode == goalType.Battle || this.agent.mostRecentGoalCode == goalType.Flee) && !this.agent.dead && flag2 && this.inMeleeRange)
				{
					Agent agent = null;
					float num2 = 1000000f;
					bool flag3 = false;
					List<Agent> agentList = this.gc.agentList;
					for (int i = 0; i < agentList.Count; i++)
					{
						Agent agent2 = agentList[i];
						if (agent2.brain.active && !agent2.dead && agent2.agentID != this.agent.agentID && agent2.agentID != this.agent.opponent.agentID)
						{
							float num3 = Vector2.Distance(agent2.curPosLateUpdate, this.agent.curPosLateUpdate);
							if (num3 < num2 && num3 < 0.96f && this.agent.relationships.GetRelCode(agent2) != relStatus.Hostile)
							{
								agent = agent2;
								num2 = num3;
								flag3 = true;
							}
						}
					}
					if (flag3)
					{
						this.moveAwayFromAgent = agent;
						this.hasMoveAwayFromAgent = true;
					}
					else
					{
						this.moveAwayFromAgent = null;
						this.hasMoveAwayFromAgent = false;
					}
					bool flag4 = false;
					if (this.agent.opponent.isPlayer == 0 && !this.agent.opponent.dead && this.agent.opponent.mostRecentGoalCode == goalType.Flee)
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
					if ((this.agent.opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile || this.agent.opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown || this.agent.opponent.objectAgent) && !flag4)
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
							flag4 = true;
						}
						else
						{
							flag = false;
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
						}
						else
						{
							flag = false;
						}
					}
					if (this.agent.dead || this.agent.frozen || this.agent.chargingForward)
					{
						flag = false;
					}
					if (this.agent.opponent.hasGettingArrestedByAgent || this.agent.opponent.hasGettingBitByAgent)
					{
						flag = false;
					}
					if (flag && this.agent.stunLocked != 1 && !this.moveAwayFromAgent)
					{
						this.agent.melee.Attack(this.agent.opponent);
					}
				}
			}
			else
			{
				this.clientBattle = true;
				this.agent.networkTransform.enabled = false;
				if (this.agent.doSmoothSync)
				{
					this.agent.smoothSync.enabled = false;
				}
				this.gc.playerAgent.objectMultPlayfield.CallCmdSetMultPos(this.agent.objectNetID, this.agent.curPosLateUpdate);
				this.clientCanSee = this.agent.movement.HasLOSObject360(this.agent.opponent);
				this.CombatEngage();
				if (Vector2.Distance(this.agent.curPosLateUpdate, this.clientLastSawPosition) <= 0.4f && !this.clientCanSee)
				{
					this.agent.SetOpponent(null);
					this.gc.playerAgent.objectMultPlayfield.CallCmdStopCombat(this.agent.objectNetID);
				}
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (this.agent.hasOpponent && !this.agent.dead);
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
		if (!this.agent.dead && this.agent.hasOpponent && !this.agent.hasGettingBitByAgent && !this.agent.hasGettingArrestedByAgent)
		{
			if (this.agent.inCombat && this.agent.opponent)
			{
				this.CombatEngage();
			}
			else if (this.agent.inFleeCombat && !this.agent.opponent.killerRobot)
			{
				this.FleeCombatEngage();
			}
		}
	}

	public void CombatEngage()
	{
		Agent opponent = this.agent.opponent;
		Relationship relationship = this.agent.relationships.GetRelationship(opponent);
		Relationship relationship2 = opponent.relationships.GetRelationship(this.agent);
		if (relationship == null || relationship2 == null)
		{
			if (relationship == null)
			{
				this.agent.SetOpponent(null);
			}
			return;
		}
		float num = Vector2.Distance(this.agent.curPosLateUpdate, opponent.curPosLateUpdate);
		if (this.gc.serverPlayer && this.agent.objectMultPlayfield.clientHasControl && !this.agent.clientOutOfControl)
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
		if (this.gc.serverPlayer || this.agent.clientOutOfControl)
		{
			this.NetworkcanSee = relationship.HasLOS(string.Empty);
		}
		else
		{
			this.NetworkcanSee = this.clientCanSee;
		}
		bool flag = false;
		this.SetSawProjectileWeapon(opponent, relationship);
		InvItem invItem = this.agent.inventory.equippedWeapon;
		this.usingSpecialAbilityWeapon = false;
		if (!this.canSee)
		{
			if (this.gc.serverPlayer || this.agent.clientOutOfControl)
			{
				this.agent.SetFinalDestPosition(relationship.lastSawPosition);
			}
			else
			{
				this.agent.SetFinalDestPosition(this.clientLastSawPosition);
			}
			this.agent.SetFinalDestObject(null);
			if (this.agent.pathing != 2)
			{
				this.agent.pathing = 1;
			}
			this.advanceRetreat = 0;
			this.strafe = 0;
			this.avoidDanger = null;
			this.moveAwayFromAgent = null;
			this.moveAwayFromInCombatAgent = null;
			this.hasAvoidDanger = false;
			this.hasMoveAwayFromAgent = false;
			this.hasMoveAwayFromInCombatAgent = false;
			if (opponent.isPlayer > 0 && !opponent.outOfControl)
			{
				List<ObjectReal> objectRealList = this.gc.objectRealList;
				for (int i = 0; i < objectRealList.Count; i++)
				{
					ObjectReal objectReal = objectRealList[i];
					if (objectReal.objectName == "CornerCombatHelper" && !this.agent.zombified && (double)Vector2.Distance(objectReal.tr.position, opponent.curPosLateUpdate) < 1.28)
					{
						float num2 = Vector2.Distance(objectReal.tr.position, this.agent.curPosLateUpdate);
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
			if (opponent.objectAgent)
			{
				bool flag2 = false;
				if (opponent.hasObjectAgentFire)
				{
					InvItem invItem2 = this.agent.inventory.FindItem("FireExtinguisher");
					if (invItem2 != null)
					{
						this.agent.inventory.EquipWeapon(invItem2);
						invItem = this.agent.inventory.equippedWeapon;
						this.usingSpecialAbilityWeapon = false;
					}
					else if (this.agent.firefighter)
					{
						invItem = this.agent.inventory.equippedSpecialAbility;
						this.usingSpecialAbilityWeapon = true;
					}
				}
				else if (opponent.hasObjectAgentFire)
				{
					InvItem invItem3 = this.agent.inventory.FindItem("FireExtinguisher");
					if (invItem3 != null)
					{
						this.agent.inventory.EquipWeapon(invItem3);
						invItem = this.agent.inventory.equippedWeapon;
						this.usingSpecialAbilityWeapon = false;
					}
					else if (this.agent.firefighter)
					{
						invItem = this.agent.inventory.equippedSpecialAbility;
						this.usingSpecialAbilityWeapon = true;
					}
				}
				else if (opponent.assignedObjectReal != null)
				{
					if (opponent.assignedObjectReal.objectMultObject.onFire)
					{
						InvItem invItem4 = this.agent.inventory.FindItem("FireExtinguisher");
						if (invItem4 != null)
						{
							this.agent.inventory.EquipWeapon(invItem4);
							invItem = this.agent.inventory.equippedWeapon;
							this.usingSpecialAbilityWeapon = false;
							flag2 = true;
						}
						else if (this.agent.firefighter)
						{
							invItem = this.agent.inventory.equippedSpecialAbility;
							this.usingSpecialAbilityWeapon = true;
							flag2 = true;
						}
					}
					if (!flag2 && opponent.assignedObjectReal.bulletsCanPass && this.agent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile)
					{
						this.agent.inventory.ChooseWeapon(true);
						invItem = this.agent.inventory.equippedWeapon;
						this.usingSpecialAbilityWeapon = false;
						this.choseMeleeForLowObject = true;
					}
				}
			}
			else if (this.agent.inventory.equippedWeapon.dontSelectNPC)
			{
				this.agent.inventory.ChooseWeapon();
				invItem = this.agent.inventory.equippedWeapon;
				this.usingSpecialAbilityWeapon = false;
			}
			if (!this.gc.serverPlayer && !this.agent.clientOutOfControl)
			{
				this.clientLastSawPosition = opponent.curPosLateUpdate;
			}
		}
		if (this.choseMeleeForLowObject)
		{
			if (!opponent.objectAgent || opponent.hasObjectAgentFire)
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
		bool flag3 = false;
		if (invItem.weaponCode == weaponType.WeaponMelee && this.canSee)
		{
			if (this.gc.weaponList.Count > 0 && invItem.invItemName == "Fist" && !this.agent.ghost && !this.agent.zombified && this.gc.levelType != "Tutorial" && !this.agent.dontPickUpWeapons)
			{
				List<Item> weaponList = this.gc.weaponList;
				for (int j = 0; j < weaponList.Count; j++)
				{
					Item item = weaponList[j];
					if (!item.fellInHole && this.agent.curPosX - 3f < item.curPosition.x && this.agent.curPosX + 3f > item.curPosition.x && this.agent.curPosY - 3f < item.curPosition.y && this.agent.curPosY + 3f > item.curPosition.y && this.agent.movement.HasLOSObject360(item) && this.agent.inventory.DetermineIfCanUseWeapon(item.invItem))
					{
						flag3 = true;
						this.agent.SetFinalDestObject(item);
						this.agent.SetFinalDestPosition(item.curPosition);
						if (this.agent.pathing != 2)
						{
							this.agent.pathing = 1;
						}
						this.advanceRetreat = 0;
						this.strafe = 0;
						this.avoidDanger = null;
						this.moveAwayFromAgent = null;
						this.moveAwayFromInCombatAgent = null;
						this.hasAvoidDanger = false;
						this.hasMoveAwayFromAgent = false;
						this.hasMoveAwayFromInCombatAgent = false;
						if (Vector2.Distance(this.agent.curPosition, item.curPosition) < 0.64f)
						{
							if (this.gc.serverPlayer)
							{
								item.Interact(this.agent);
							}
							else
							{
								this.gc.playerAgent.objectMult.CallCmdNPCPickUp(this.agent.objectNetID, item.objectNetID);
							}
						}
						break;
					}
				}
			}
			bool flag4 = false;
			if ((opponent.isPlayer == 0 || opponent.outOfControl) && relationship2.relTypeCode != relStatus.Hostile && !opponent.objectAgent && !flag3)
			{
				this.agent.SetFinalDestObject(opponent);
				this.agent.SetFinalDestPosition(opponent.curPosLateUpdate);
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				this.hasAvoidDanger = false;
				this.hasMoveAwayFromAgent = false;
				this.hasMoveAwayFromInCombatAgent = false;
				flag4 = true;
			}
			bool flag5 = true;
			if (this.gc.levelHasGlassWall)
			{
				if (this.agent.movement.HasShotLineGlassWall(opponent))
				{
					flag5 = false;
				}
			}
			else
			{
				flag5 = false;
			}
			if (((num > this.distOffset * 3f && !this.inMeleeRange) || flag5) && !flag4 && !flag3)
			{
				this.agent.SetFinalDestObject(opponent);
				this.agent.SetFinalDestPosition(opponent.curPosLateUpdate);
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				this.hasAvoidDanger = false;
				this.hasMoveAwayFromAgent = false;
				this.hasMoveAwayFromInCombatAgent = false;
			}
			else if (((num > this.distOffset * 4f && this.inMeleeRange) || flag5) && !flag4 && !flag3)
			{
				this.inMeleeRange = false;
				this.agent.SetFinalDestObject(opponent);
				this.agent.SetFinalDestPosition(opponent.curPosLateUpdate);
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				this.hasAvoidDanger = false;
				this.hasMoveAwayFromAgent = false;
				this.hasMoveAwayFromInCombatAgent = false;
			}
			else if (((!this.agent.movement.HasLOSCombat(opponent) && num > this.distOffset) || flag5) && !flag4 && !flag3)
			{
				this.inMeleeRange = false;
				this.agent.SetFinalDestObject(opponent);
				this.agent.SetFinalDestPosition(opponent.curPosLateUpdate);
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				this.hasAvoidDanger = false;
				this.hasMoveAwayFromAgent = false;
				this.hasMoveAwayFromInCombatAgent = false;
			}
			else if (!flag3)
			{
				if (!flag4 && !flag3)
				{
					this.agent.movement.PathStop();
					this.agent.pathing = 0;
					this.inMeleeRange = true;
					this.agent.movement.RotateToObject(opponent.go);
				}
				this.hasAvoidDanger = false;
				if (this.agent.dangersAvoid.Count > 0)
				{
					Danger danger = null;
					float num3 = 1000000f;
					List<Danger> dangersAvoid = this.agent.dangersAvoid;
					for (int k = 0; k < dangersAvoid.Count; k++)
					{
						Danger danger2 = dangersAvoid[k];
						if (danger2.avoidInCombat)
						{
							float num4 = Vector2.Distance(danger2.tr.position, this.agent.curPosLateUpdate);
							if (num4 < num3)
							{
								danger = danger2;
								num3 = num4;
								this.hasAvoidDanger = true;
							}
						}
					}
					this.avoidDanger = danger;
					if (this.hasAvoidDanger && this.strafe == 0)
					{
						this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
					}
				}
				else
				{
					this.avoidDanger = null;
					this.hasAvoidDanger = false;
				}
				Agent agent = null;
				Agent agent2 = null;
				float num5 = 1000000f;
				float num6 = 1000000f;
				bool flag6 = false;
				bool flag7 = false;
				List<Agent> agentList = this.gc.agentList;
				for (int l = 0; l < agentList.Count; l++)
				{
					Agent agent3 = agentList[l];
					if (agent3.brain.active && !agent3.dead && agent3.agentID != this.agent.agentID && agent3.agentID != opponent.agentID)
					{
						float num7 = Vector2.Distance(agent3.curPosLateUpdate, this.agent.curPosLateUpdate);
						if (num7 < num5 && num7 < 0.96f && this.agent.relationships.GetRelCode(agent3) != relStatus.Hostile)
						{
							agent = agent3;
							num5 = num7;
							flag6 = true;
						}
						else if (num7 < num6 && num7 < 2.4f && agent3.mostRecentGoalCode == goalType.Battle)
						{
							agent2 = agent3;
							num6 = num7;
							flag7 = true;
						}
					}
				}
				this.hasMoveAwayFromAgent = false;
				this.hasMoveAwayFromInCombatAgent = false;
				if (flag6)
				{
					this.moveAwayFromAgent = agent;
					this.hasMoveAwayFromAgent = true;
				}
				else
				{
					this.moveAwayFromAgent = null;
					this.hasMoveAwayFromAgent = false;
				}
				if (flag7)
				{
					this.moveAwayFromInCombatAgent = agent2;
					this.hasMoveAwayFromInCombatAgent = true;
				}
				else
				{
					this.moveAwayFromInCombatAgent = null;
					this.hasMoveAwayFromInCombatAgent = false;
				}
				if (this.hasMoveAwayFromAgent && this.agent.opponent.mostRecentGoalCode == goalType.Flee && this.moveAwayFromAgent.relationships.GetRelCode(this.agent) == relStatus.Aligned && (this.moveAwayFromAgent.isPlayer == 0 || this.moveAwayFromAgent.outOfControl))
				{
					this.moveAwayFromAgent = null;
					this.hasMoveAwayFromAgent = false;
				}
				if (this.hasMoveAwayFromInCombatAgent && this.agent.opponent.mostRecentGoalCode == goalType.Flee && this.moveAwayFromInCombatAgent.relationships.GetRelCode(this.agent) == relStatus.Aligned && (this.moveAwayFromInCombatAgent.isPlayer == 0 || this.moveAwayFromAgent.outOfControl))
				{
					this.moveAwayFromInCombatAgent = null;
					this.hasMoveAwayFromInCombatAgent = false;
				}
				if (flag6 && this.strafe == 0)
				{
					this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
				}
				if ((opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile || opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown || opponent.objectAgent) && this.avoidDanger == null)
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
				if (this.agent.weaponCooldown > 0f && opponent.inventory.equippedWeapon.weaponCode != weaponType.WeaponProjectile && opponent.inventory.equippedWeapon.weaponCode != weaponType.WeaponThrown && !opponent.objectAgent)
				{
					this.forwardBackChoice = 2;
				}
				if (!opponent.dead && opponent.mostRecentGoalCode == goalType.Flee)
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
				if ((opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile || opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown || opponent.objectAgent) && this.avoidDanger == null && this.moveAwayFromAgent == null && this.moveAwayFromInCombatAgent == null)
				{
					this.strafe = 0;
				}
				else if (this.strafe > 0 && this.canChangeDirection)
				{
					GameController gameController = this.gc;
					int num8 = 1;
					int num9 = 1;
					int[] array = new int[2];
					array[0] = 1;
					if (gameController.Choose<int>(num8, num9, array) == 0)
					{
						this.strafe = 0;
					}
				}
				else if (this.canChangeDirection)
				{
					int num10;
					if (this.agent.modMeleeSkill == 0)
					{
						num10 = 0;
					}
					else
					{
						num10 = this.gc.Choose<int>(0, 0, new int[] { 0, 0, 1 });
					}
					if (num10 == 1)
					{
						this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
					}
				}
				if (!opponent.dead && opponent.mostRecentGoalCode == goalType.Flee)
				{
					this.strafe = 0;
				}
				this.CollideCheck();
				float num11 = 0f;
				if (opponent.isPlayer > 0 && !opponent.outOfControl)
				{
					num11 = this.distOffset;
				}
				if (num < this.distOffset * 2f + num11)
				{
					bool flag8 = false;
					bool flag9 = true;
					bool flag10 = false;
					if (opponent.isPlayer == 0 && !opponent.dead && opponent.mostRecentGoalCode == goalType.Flee)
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
						flag8 = true;
					}
					if ((opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile || opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown || opponent.objectAgent) && !flag8)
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
								flag8 = true;
							}
							if (!flag8)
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
								flag8 = true;
								if (this.agent.specialAbilityAttack && !this.agent.zombified && ((flag && this.gc.percentChance(20)) || this.specialAttackTime > 0f) && !this.agent.melee.attackAnimPlaying && (!(this.agent.agentName == "Athlete") || this.gc.serverPlayer))
								{
									flag = true;
									flag10 = true;
								}
							}
						}
						else
						{
							flag = false;
							this.advanceRetreat = 0;
							flag8 = true;
						}
					}
					if (!flag8)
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
							if (this.agent.specialAbilityAttack && ((flag && this.gc.percentChance(20)) || this.specialAttackTime > 0f) && !this.agent.melee.attackAnimPlaying && (!(this.agent.agentName == "Athlete") || this.gc.serverPlayer))
							{
								flag = true;
								flag10 = true;
							}
							if (opponent.isPlayer != 0 && !opponent.localPlayer)
							{
								flag9 = false;
							}
						}
						else
						{
							flag = false;
							flag9 = false;
						}
					}
					if (opponent.hasGettingArrestedByAgent || opponent.hasGettingBitByAgent)
					{
						flag = false;
					}
					if (this.hasMoveAwayFromAgent && !this.agent.DontHitAlignedCheck(this.moveAwayFromAgent))
					{
						this.moveAwayFromAgent = null;
						this.hasMoveAwayFromAgent = false;
					}
					if (((flag && this.agent.stunLocked != 1 && !this.moveAwayFromAgent) || this.agent.justKnocked > 0f || (opponent.isPlayer == 0 && relationship2.relTypeCode != relStatus.Hostile && !opponent.objectAgent && this.agent.stunLocked != 1)) && flag9 && this.gc.levelType != "Tutorial")
					{
						if (flag10)
						{
							if (this.specialAttackTime <= 0f)
							{
								this.specialAttackTime = 1f;
								this.specialAttackTime2 = 0f;
								this.agent.movement.RotateToAgentTr(opponent);
								this.chargingAngle = this.tr.eulerAngles.z;
								this.agent.statusEffects.PressedSpecialAbility();
							}
						}
						else
						{
							if (this.specialAttackTime > 0f)
							{
								this.agent.statusEffects.ReleasedSpecialAbility();
								this.specialAttackTime = 0f;
							}
							this.meleeStrength = 0;
							this.agent.melee.Attack(opponent);
							this.AIHold = 0.1f;
						}
					}
					else if (this.specialAttackTime > 0f)
					{
						this.agent.statusEffects.ReleasedSpecialAbility();
						this.specialAttackTime = 0f;
					}
				}
			}
		}
		if ((invItem.weaponCode == weaponType.WeaponProjectile || invItem.weaponCode == weaponType.WeaponThrown) && this.canSee)
		{
			bool flag11 = true;
			if (this.agent.movement.HasShotLineGlassWall(opponent))
			{
				flag11 = false;
			}
			int num12 = 4;
			int num13 = 6;
			int num14 = 8;
			int num15 = 10;
			if (invItem.shortRangeProjectile)
			{
				num12 = 3;
				num13 = 4;
				num14 = 5;
				num15 = 7;
			}
			if ((num > this.distOffset * (float)num15 && !this.inGunRange) || flag11)
			{
				this.agent.SetFinalDestObject(opponent);
				this.agent.SetFinalDestPosition(opponent.curPosLateUpdate);
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				this.hasAvoidDanger = false;
				this.hasMoveAwayFromAgent = false;
				this.hasMoveAwayFromInCombatAgent = false;
				if (!invItem.shortRangeProjectile)
				{
					this.ShootFar(relationship, num);
				}
			}
			else if (num > this.distOffset * (float)num14 && this.inGunRange)
			{
				this.NetworkinGunRange = false;
				this.agent.SetFinalDestObject(opponent);
				this.agent.SetFinalDestPosition(opponent.curPosLateUpdate);
				if (this.agent.pathing != 2)
				{
					this.agent.pathing = 1;
				}
				this.advanceRetreat = 0;
				this.strafe = 0;
				this.avoidDanger = null;
				this.moveAwayFromAgent = null;
				this.moveAwayFromInCombatAgent = null;
				this.hasAvoidDanger = false;
				this.hasMoveAwayFromAgent = false;
				this.hasMoveAwayFromInCombatAgent = false;
				if (!invItem.shortRangeProjectile)
				{
					this.ShootFar(relationship, num);
				}
			}
			else
			{
				this.agent.movement.PathStop();
				this.agent.pathing = 0;
				this.NetworkinGunRange = true;
				this.agent.movement.RotateToObject(opponent.go);
				this.hasAvoidDanger = false;
				if (this.agent.dangersAvoid.Count > 0)
				{
					bool flag12 = false;
					Danger danger3 = null;
					float num16 = 1000000f;
					List<Danger> dangersAvoid2 = this.agent.dangersAvoid;
					for (int m = 0; m < dangersAvoid2.Count; m++)
					{
						Danger danger4 = dangersAvoid2[m];
						if (danger4.avoidInCombat)
						{
							float num17 = Vector2.Distance(danger4.tr.position, this.agent.curPosLateUpdate);
							if (num17 < num16)
							{
								danger3 = danger4;
								num16 = num17;
								flag12 = true;
							}
						}
					}
					this.avoidDanger = danger3;
					if (flag12 && this.strafe == 0)
					{
						this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
					}
				}
				else
				{
					this.avoidDanger = null;
					this.hasAvoidDanger = false;
				}
				if (num >= this.distOffset * (float)num13)
				{
					this.forwardBackChoice = 1;
				}
				else if (num >= this.distOffset * (float)num12 && num < this.distOffset * (float)num13 && this.canChangeDirection)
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
				else if (num < this.distOffset * (float)num12)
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
				bool flag13 = false;
				if (this.agent.weaponCooldown <= 0f && this.personalCooldown <= 0f && this.rapidFireTime <= 0f)
				{
					if (invItem.rapidFire)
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
					if (opponent.hasGettingArrestedByAgent || opponent.hasGettingBitByAgent)
					{
						flag = false;
					}
					if (flag && this.agent.stunLocked != 1)
					{
						PlayfieldObject playfieldObject = opponent;
						if (opponent.objectAgent && !opponent.hasObjectAgentFire)
						{
							playfieldObject = opponent.assignedObjectReal;
						}
						if (this.agent.movement.HasShotLine(playfieldObject) || playfieldObject.hasObjectAgentFire)
						{
							if (invItem.rapidFire)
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
							flag13 = true;
							if (this.strafe == 0)
							{
								this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
							}
						}
					}
				}
				if (!flag13)
				{
					if (this.strafe > 0 && this.canChangeDirection)
					{
						GameController gameController2 = this.gc;
						int num18 = 1;
						int num19 = 1;
						int[] array2 = new int[2];
						array2[0] = 1;
						if (gameController2.Choose<int>(num18, num19, array2) == 0)
						{
							this.strafe = 0;
						}
					}
					else if (this.canChangeDirection)
					{
						int num10;
						if (this.agent.modGunSkill == 0)
						{
							num10 = 0;
						}
						else if (this.agent.modGunSkill == 1)
						{
							num10 = 0;
						}
						else
						{
							num10 = this.gc.Choose<int>(0, 0, new int[] { 0, 1 });
						}
						if (num10 == 1)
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
		Relationship relationship = this.agent.relationships.GetRelationship(opponent);
		float num = Vector2.Distance(this.agent.curPosLateUpdate, opponent.curPosLateUpdate);
		this.NetworkcanSee = relationship.HasLOS("360");
		bool flag = false;
		this.SetSawProjectileWeapon(opponent, relationship);
		InvItem invItem = this.agent.inventory.equippedWeapon;
		if (this.usingSpecialAbilityWeapon)
		{
			invItem = this.agent.inventory.equippedSpecialAbility;
		}
		if (invItem.weaponCode == weaponType.WeaponMelee && this.canSee)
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
				if (opponent.hasGettingArrestedByAgent || opponent.hasGettingBitByAgent)
				{
					flag = false;
				}
				if (flag && this.agent.stunLocked != 1 && !this.moveAwayFromAgent && this.gc.levelType != "Tutorial")
				{
					this.meleeStrength = 0;
					this.agent.melee.Attack(opponent);
					this.AIHold = 0.1f;
				}
			}
			if (flag && this.agent.stunLocked != 1 && !this.moveAwayFromAgent && this.gc.levelType != "Tutorial")
			{
				this.meleeStrength = 0;
				this.agent.melee.Attack(opponent);
				this.AIHold = 0.1f;
			}
		}
		if ((invItem.weaponCode == weaponType.WeaponProjectile || invItem.weaponCode == weaponType.WeaponThrown) && this.canSee)
		{
			if (num <= this.distOffset * 8f)
			{
				this.NetworkinGunRange = true;
				if (this.agent.weaponCooldown <= 0f && this.personalCooldown <= 0f && this.rapidFireTime <= 0f)
				{
					if (invItem.rapidFire)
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
					if (opponent.hasGettingArrestedByAgent || opponent.hasGettingBitByAgent)
					{
						flag = false;
					}
					if (flag && this.agent.stunLocked != 1)
					{
						PlayfieldObject playfieldObject = opponent;
						if (opponent.objectAgent && !opponent.hasObjectAgentFire)
						{
							playfieldObject = opponent.assignedObjectReal;
						}
						if (this.agent.movement.HasShotLine(playfieldObject) || playfieldObject.hasObjectAgentFire)
						{
							if (invItem.rapidFire)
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
		InvItem invItem = this.agent.inventory.equippedWeapon;
		if (this.usingSpecialAbilityWeapon)
		{
			invItem = this.agent.inventory.equippedSpecialAbility;
		}
		if ((invItem.weaponCode == weaponType.WeaponProjectile || invItem.weaponCode == weaponType.WeaponThrown) && this.canSee && ((this.agent.accuracyStatMod == 1 && dist <= this.distOffset * 12f) || (this.agent.accuracyStatMod == 2 && dist <= this.distOffset * 14f) || (this.agent.accuracyStatMod == 3 && dist <= this.distOffset * 16f)))
		{
			this.NetworkinGunRange = true;
			if (this.agent.weaponCooldown <= 0f && this.personalCooldown <= 0f && this.rapidFireTime <= 0f)
			{
				if (invItem.rapidFire)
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
				if (opponent.hasGettingArrestedByAgent || opponent.hasGettingBitByAgent)
				{
					flag = false;
				}
				if (flag && this.agent.stunLocked != 1)
				{
					PlayfieldObject playfieldObject = opponent;
					if (opponent.objectAgent && !opponent.hasObjectAgentFire)
					{
						playfieldObject = opponent.assignedObjectReal;
					}
					if (this.agent.movement.HasShotLine(playfieldObject) || playfieldObject.hasObjectAgentFire)
					{
						if (invItem.rapidFire)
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
	}

	public void SetSawProjectileWeapon(Agent opponent, Relationship rel)
	{
		this.gunPercentMod = 1f;
		if (opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile || opponent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown)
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
		InvItem invItem = this.agent.inventory.equippedWeapon;
		if (this.usingSpecialAbilityWeapon)
		{
			invItem = this.agent.inventory.equippedSpecialAbility;
		}
		this.rapidFireWeapon = invItem;
		if (this.rapidFireWeapon.longerRapidFire)
		{
			if (this.agent.modGunSkill == 0)
			{
				this.rapidFireTime = global::UnityEngine.Random.Range(1f, 2f);
			}
			else if (this.agent.modGunSkill == 1)
			{
				this.rapidFireTime = global::UnityEngine.Random.Range(1f, 2f);
			}
			else if (this.agent.modGunSkill == 2)
			{
				this.rapidFireTime = global::UnityEngine.Random.Range(1f, 2f);
			}
		}
		else if (this.agent.modGunSkill == 0)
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
		InvItem invItem = this.agent.inventory.equippedWeapon;
		if (this.usingSpecialAbilityWeapon)
		{
			invItem = this.agent.inventory.equippedSpecialAbility;
		}
		if (invItem.weaponCode == weaponType.WeaponThrown)
		{
			this.personalCooldown = 1f;
		}
		else if (invItem.invItemName == "RocketLauncher")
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
		if (this.strafe == 1)
		{
			Vector3 position = this.agent.agentHelperTr.position;
			this.agent.agentHelperTr.localPosition = new Vector3(-0.32f, 0f, 0f);
			if (this.gc.tileInfo.IsOverlappingBattlingAgent(position))
			{
				this.strafe = 0;
			}
		}
		else if (this.strafe == 2)
		{
			this.agent.agentHelperTr.localPosition = new Vector3(0f, -0.32f, 0f);
			Vector3 position2 = this.agent.agentHelperTr.position;
			if (this.gc.tileInfo.IsOverlappingBattlingAgent(position2))
			{
				this.strafe = 0;
			}
		}
		if (this.advanceRetreat == 2)
		{
			this.agent.agentHelperTr.localPosition = new Vector3(0f, 0.32f, 0f);
			Vector3 position3 = this.agent.agentHelperTr.position;
			if (this.gc.tileInfo.IsOverlappingBattlingAgent(position3))
			{
				this.advanceRetreat = 0;
			}
		}
		else if (this.advanceRetreat == 1)
		{
			this.agent.agentHelperTr.localPosition = new Vector3(0.32f, 0f, 0f);
			Vector3 position4 = this.agent.agentHelperTr.position;
			if (this.gc.tileInfo.IsOverlappingBattlingAgent(position4))
			{
				this.advanceRetreat = 0;
				this.strafe = this.gc.Choose<int>(1, 2, new int[0]);
			}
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
			if (this.agent.hasOpponent)
			{
				if (!this.agent.opponent.dead)
				{
					this.rapidFireTime -= Time.deltaTime;
					InvItem invItem = this.agent.inventory.equippedWeapon;
					if (this.usingSpecialAbilityWeapon)
					{
						invItem = this.agent.inventory.equippedSpecialAbility;
						this.wasUsingSpecialAbilityWeapon = true;
						this.rapidFireTimeAfter = 0f;
					}
					if (invItem == this.rapidFireWeapon)
					{
						this.agent.gun.CheckAttack(this.usingSpecialAbilityWeapon);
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
		if (this.rapidFireTime <= 0f && this.wasUsingSpecialAbilityWeapon && this.rapidFireTimeAfter < 0.6f)
		{
			this.rapidFireTimeAfter += Time.deltaTime;
			if (this.rapidFireTimeAfter >= 0.6f)
			{
				this.agent.gun.HideGun();
				this.wasUsingSpecialAbilityWeapon = false;
			}
		}
		if (this.specialAttackTime > 0f)
		{
			if (this.agent.hasOpponent)
			{
				if (!this.agent.opponent.dead)
				{
					this.specialAttackTime -= Time.deltaTime;
					this.specialAttackTime2 += Time.deltaTime;
					this.agent.melee.AttackSpecial(this.agent.opponent);
				}
				else
				{
					this.agent.statusEffects.ReleasedSpecialAbility();
					this.specialAttackTime = 0f;
				}
			}
			else
			{
				this.agent.statusEffects.ReleasedSpecialAbility();
				this.specialAttackTime = 0f;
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
					if (this.agent.isPlayer != 0)
					{
						this.agent.playerIdentifierTr.localPosition = new Vector3(0f, -0.3f, 0f);
					}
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
			if ((this.gc.serverPlayer || this.agent.clientOutOfControl) && this.meleeOpponentNum != 0)
			{
				this.agent.walking = true;
				return;
			}
			if (!this.gc.serverPlayer && !this.clientBattle && !this.agent.clientOutOfControl)
			{
				return;
			}
		}
		if (((this.agent.inCombat && !this.agent.objectMultPlayfield.clientHasControl) || this.clientBattle) && this.agent.pathing == 0 && this.agent.hasOpponent && !this.agent.chargingForward)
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
			if (this.hasAvoidDanger)
			{
				this.agent.movement.RotateToObject(this.avoidDanger.go);
				vector -= Vector2.right;
				flag = true;
			}
			else if (this.hasMoveAwayFromAgent)
			{
				this.agent.movement.RotateToAgent(this.moveAwayFromAgent);
				vector -= Vector2.right;
				flag = true;
			}
			else if (this.hasMoveAwayFromInCombatAgent)
			{
				this.agent.movement.RotateToAgent(this.moveAwayFromInCombatAgent);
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
			if (this.hasAvoidDanger)
			{
				this.agent.movement.RotateToAgent(this.agent.opponent);
			}
			else if (this.hasMoveAwayFromAgent)
			{
				this.agent.movement.RotateToAgent(this.agent.opponent);
			}
			else if (this.hasMoveAwayFromInCombatAgent)
			{
				this.agent.movement.RotateToAgent(this.agent.opponent);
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

	public bool NetworktookDrugs
	{
		get
		{
			return this.tookDrugs;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.tookDrugs, 8U);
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
			writer.Write(this.tookDrugs);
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
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.tookDrugs);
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
			this.tookDrugs = reader.ReadBoolean();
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
		if ((num & 8) != 0)
		{
			this.tookDrugs = reader.ReadBoolean();
		}
	}
}
