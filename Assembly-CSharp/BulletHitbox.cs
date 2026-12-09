using System;
using System.Collections.Generic;
using UnityEngine;

public class BulletHitbox : MonoBehaviour
{
	public GameController gc;

	public Bullet myBullet;

	public TileInfo tileInfo;

	private RaycastHit2D[] hitsAlloc;

	public List<GameObject> objectList = new List<GameObject>();

	public LayerMask myLayerMask;

	private void Awake()
	{
		this.myBullet = base.transform.parent.GetComponent<Bullet>();
		this.tileInfo = this.myBullet.tileInfo;
		this.gc = this.myBullet.gc;
		this.hitsAlloc = new RaycastHit2D[20];
	}

	public bool HasLOSBullet(PlayfieldObject playfieldObject)
	{
		this.myBullet.dirHelper.localPosition = new Vector3(0f, -0.16f, 0f);
		Vector3 position = this.myBullet.dirHelper.transform.position;
		Vector2 vector = playfieldObject.transform.position - position;
		int num = Physics2D.RaycastNonAlloc(position, vector.normalized, this.hitsAlloc, 13.44f, this.myLayerMask);
		float num2 = 1000000f;
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			if (raycastHit2D.collider.CompareTag("Wall") && Vector2.Distance(position, raycastHit2D.collider.transform.position) < num2)
			{
				num2 = Vector2.Distance(position, raycastHit2D.collider.transform.position);
			}
		}
		this.myBullet.dirHelper.localPosition = new Vector3(0f, -0.32f, 0f);
		return Vector2.Distance(playfieldObject.tr.position, position) < num2;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!this.myBullet.destroying)
		{
			if (other.CompareTag("Wall") && this.myBullet.bulletType != bulletStatus.LeafBlower)
			{
				this.CollideWithWall(other);
				return;
			}
			if (other.CompareTag("AgentSprite") && other != this.myBullet.cameFromCollider)
			{
				this.HitObject(other.GetComponent<AgentColliderBox>().objectSprite.go, false);
				return;
			}
			if ((other.CompareTag("ObjectRealSprite") || other.CompareTag("ItemImage") || other.CompareTag("Fire") || other.CompareTag("MeleeHitbox")) && other != this.myBullet.cameFromCollider)
			{
				this.HitObject(other.gameObject, false);
				return;
			}
			if (this.gc.loadComplete)
			{
				if (!this.myBullet.streamBullet)
				{
					if (other.CompareTag("BulletHitbox"))
					{
						this.HitObject(other.gameObject, false);
						return;
					}
				}
				else if (this.myBullet.bulletType == bulletStatus.Fire && other.CompareTag("BulletHitbox"))
				{
					Bullet bullet = other.GetComponent<BulletHitbox>().myBullet;
					if (bullet.bulletType == bulletStatus.Water || bullet.bulletType == bulletStatus.Water2 || bullet.bulletType == bulletStatus.FireExtinguisher)
					{
						this.HitObject(other.gameObject, false);
					}
				}
			}
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (!this.myBullet.destroying)
		{
			if (this.myBullet.bulletType == bulletStatus.LeafBlower)
			{
				if (!other.CompareTag("Wall"))
				{
					this.CollideWithWall(other);
					return;
				}
			}
			else
			{
				this.CollideWithWall(other);
			}
		}
	}

	public void DestroyBullet(GameObject hitObject)
	{
		if (this.myBullet.doingFakeHit)
		{
			this.FakeHit(hitObject);
			return;
		}
		this.myBullet.DestroyMe();
	}

	public void FakeHit(GameObject hitObject)
	{
		if (!this.myBullet.fakeDestroyed)
		{
			this.myBullet.FakeDestroyMe();
			this.myBullet.fakeDestroyed = true;
			if (hitObject.CompareTag("ObjectRealSprite"))
			{
				ObjectReal objectReal;
				if (hitObject.name.Contains("ExtraSprite"))
				{
					objectReal = hitObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal = hitObject.GetComponent<ObjectSprite>().objectReal;
				}
				if (objectReal.damageAccumulates && this.myBullet.bulletType != bulletStatus.Water && this.myBullet.bulletType != bulletStatus.Water2 && this.myBullet.bulletType != bulletStatus.FireExtinguisher && ((this.myBullet.bulletType != bulletStatus.Fire && this.myBullet.bulletType != bulletStatus.Fireball) || (!objectReal.fireProof && !objectReal.fireDoesntDamage)))
				{
					hitObject.GetComponent<ObjectSprite>().Flash();
					return;
				}
			}
			else if (hitObject.CompareTag("AgentSprite") && this.myBullet.bulletType != bulletStatus.Water && this.myBullet.bulletType != bulletStatus.Water2 && this.myBullet.bulletType != bulletStatus.FireExtinguisher)
			{
				hitObject.GetComponent<ObjectSprite>().Flash();
			}
		}
	}

	public void HitAftermath(Agent agent, int bulletPlayerNum, bool bulletLocalPlayer, bool fromClient)
	{
		if (this.gc.cinematic)
		{
			return;
		}
		bool flag = true;
		bool flag2 = false;
		if (this.myBullet.agent != null)
		{
			if (agent != null && agent.isPlayer != 0 && this.myBullet.agent.isPlayer != 0 && !this.gc.pvp)
			{
				flag = false;
			}
			if (this.CanCauseFire())
			{
				flag2 = true;
			}
		}
		if ((this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball || flag2) && agent.dead)
		{
			if (!this.myBullet.doingFakeHit && this.gc.serverPlayer && !agent.burnt && !agent.disappeared && (agent.isPlayer <= 0 || (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)) && !agent.resurrect && !agent.oma.bodyGuarded)
			{
				this.gc.spawnerMain.SpawnFire(agent, agent.go);
				agent.statusEffects.ChangeHealth(0f);
				return;
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.Water)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (!this.gc.serverPlayer)
				{
					bool localPlayer = agent.localPlayer;
				}
				bool serverPlayer = this.gc.serverPlayer;
				agent.movement.KnockBackBullet(this.myBullet.go, 7f, false, this.myBullet);
				agent.SetTempRun(true, 1f);
				agent.SetJustHitByAgent(this.myBullet.agent);
				agent.justHitByAgent2 = this.myBullet.agent;
				agent.lastHitByAgent = this.myBullet.agent;
				if (agent.isPlayer != 0 && agent.statusEffects.hasSpecialAbility("WaterCannon"))
				{
					InvItem equippedSpecialAbility = agent.inventory.equippedSpecialAbility;
					if (equippedSpecialAbility.invItemCount < equippedSpecialAbility.initCount)
					{
						equippedSpecialAbility.invItemCount++;
					}
				}
				if ((agent.copBot || agent.killerRobot || agent.electronic) && (this.gc.serverPlayer || agent.health > 0f) && !agent.dead)
				{
					agent.Damage(this.myBullet, fromClient);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.Water2)
		{
			if (!this.myBullet.doingFakeHit && !agent.dead)
			{
				bool flag3 = false;
				if (this.myBullet.agent != null && (this.myBullet.agent.oma.superSpecialAbility || this.myBullet.agent.statusEffects.hasTrait("StrongerWaterCannon")))
				{
					flag3 = true;
				}
				if (this.gc.serverPlayer)
				{
					if (this.myBullet.agent != null && this.myBullet.agent.isPlayer != 0)
					{
						Relationship relationship = agent.relationships.GetRelationship(this.myBullet.agent);
						if (!this.myBullet.agent.invisible)
						{
							relationship.waterHitNumberOfTimes++;
						}
						if (relationship.waterHitNumberOfTimes > 20 || (flag3 && relationship.waterHitNumberOfTimes > 5) || agent.oma.hidden)
						{
							if (agent.oma.hidden)
							{
								agent.statusEffects.BecomeNotHidden();
							}
							if (!this.myBullet.agent.invisible)
							{
								agent.relationships.AddRelHate(this.myBullet.agent, 5);
								this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 7.4f);
							}
						}
					}
					Noise noise = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
					noise.transform.eulerAngles = this.myBullet.tr.eulerAngles;
					noise.transform.Translate(Vector3.up * -0.32f, Space.Self);
					this.gc.tileInfo.DirtyWalls();
				}
				if (flag3)
				{
					agent.movement.KnockBackBullet(this.myBullet.go, 150f, false, this.myBullet);
				}
				else
				{
					agent.movement.KnockBackBullet(this.myBullet.go, 30f, false, this.myBullet);
				}
				agent.justHitByAgent2 = this.myBullet.agent;
				agent.lastHitByAgent = this.myBullet.agent;
				if (agent.isPlayer != 0 && agent.statusEffects.hasSpecialAbility("WaterCannon"))
				{
					InvItem equippedSpecialAbility2 = agent.inventory.equippedSpecialAbility;
					if (equippedSpecialAbility2.invItemCount < equippedSpecialAbility2.initCount)
					{
						equippedSpecialAbility2.invItemCount++;
					}
				}
				if ((agent.copBot || agent.killerRobot || agent.electronic) && (this.gc.serverPlayer || agent.health > 0f) && !agent.dead)
				{
					agent.Damage(this.myBullet, fromClient);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.FireExtinguisher)
		{
			if (!this.myBullet.doingFakeHit && !agent.dead)
			{
				if (this.gc.serverPlayer)
				{
					if (this.myBullet.agent != null && this.myBullet.agent.isPlayer != 0)
					{
						Relationship relationship2 = agent.relationships.GetRelationship(this.myBullet.agent);
						if (!this.myBullet.agent.invisible)
						{
							relationship2.waterHitNumberOfTimes++;
						}
						if (relationship2.waterHitNumberOfTimes > 20 || agent.oma.hidden)
						{
							if (agent.oma.hidden)
							{
								agent.statusEffects.BecomeNotHidden();
							}
							if (!this.myBullet.agent.invisible)
							{
								agent.relationships.AddRelHate(this.myBullet.agent, 5);
								this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 7.4f);
							}
						}
					}
					Noise noise2 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
					noise2.transform.eulerAngles = this.myBullet.tr.eulerAngles;
					noise2.transform.Translate(Vector3.up * -0.32f, Space.Self);
					this.gc.tileInfo.DirtyWalls();
				}
				agent.movement.KnockBackBullet(this.myBullet.go, 7f, false, this.myBullet);
				agent.justHitByAgent2 = this.myBullet.agent;
				agent.lastHitByAgent = this.myBullet.agent;
				return;
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.Tranquilizer)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (flag)
				{
					if (this.gc.serverPlayer || agent.localPlayer)
					{
						agent.statusEffects.AddStatusEffect("Tranquilized");
					}
					if (this.gc.serverPlayer)
					{
						agent.tranqer = this.myBullet.agent;
						if (agent.movement.HasLOSObjectNormal(this.myBullet.agent) && this.myBullet.agent != null && !this.myBullet.agent.invisible)
						{
							agent.movement.RotateToPosition(this.myBullet.agent.curPosLateUpdate);
							agent.relationships.AddRelHate(this.myBullet.agent, 5);
						}
						if (this.myBullet.agent != null && this.myBullet.agent.relationships.HurtFriendCheck(agent, false))
						{
							Noise noise3 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
							noise3.transform.eulerAngles = this.myBullet.tr.eulerAngles;
							noise3.transform.Translate(Vector3.up * -0.32f, Space.Self);
						}
						this.gc.tileInfo.DirtyWalls();
					}
				}
				this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, agent);
				if ((agent.isPlayer > 0 && agent.localPlayer) || (bulletPlayerNum > 0 && bulletLocalPlayer))
				{
					this.gc.FreezeFrames(1);
				}
				this.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.1f);
				if (!this.myBullet.agent.killerRobot && !agent.killerRobot)
				{
					this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 0f);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.Taser)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (flag)
				{
					if (this.gc.serverPlayer || agent.localPlayer)
					{
						agent.statusEffects.AddStatusEffectSpecial("Electrocuted", this.myBullet.agent, this.myBullet.agent, true);
					}
					if (this.gc.serverPlayer)
					{
						if (this.myBullet.agent != null && !this.myBullet.agent.invisible)
						{
							agent.relationships.AddRelHate(this.myBullet.agent, 5);
						}
						this.gc.tileInfo.DirtyWalls();
						Noise noise4 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
						noise4.transform.eulerAngles = this.myBullet.tr.eulerAngles;
						noise4.transform.Translate(Vector3.up * -0.32f, Space.Self);
					}
				}
				this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, agent);
				if ((agent.isPlayer > 0 && agent.localPlayer) || (bulletPlayerNum > 0 && bulletLocalPlayer))
				{
					this.gc.FreezeFrames(1);
				}
				this.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.1f);
				if (!this.myBullet.agent.killerRobot && !agent.killerRobot && (!(this.myBullet.agent.agentName == "Slavemaster") || !this.myBullet.agent.oma.superSpecialAbility) && !this.myBullet.agent.statusEffects.hasTrait("LegalEnslavement"))
				{
					this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 7.4f);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.Dart)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (flag)
				{
					if (this.gc.serverPlayer || agent.localPlayer)
					{
						if (this.myBullet.objectReal != null)
						{
							if (this.gc.streamingWorld)
							{
								global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.myBullet.objectReal.streamingChunkObjectID);
							}
							else
							{
								global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.myBullet.objectReal.objectRealID);
							}
						}
						agent.statusEffects.GiveRandomDartStatusEffect();
					}
					if (this.gc.serverPlayer)
					{
						if (this.myBullet.agent != null)
						{
							agent.tranqer = this.myBullet.agent;
							if (agent.movement.HasLOSObjectNormal(this.myBullet.agent) && !this.myBullet.agent.invisible)
							{
								agent.relationships.AddRelHate(this.myBullet.agent, 5);
							}
							if (this.myBullet.agent != null && this.myBullet.agent.relationships.HurtFriendCheck(agent, false))
							{
								Noise noise5 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
								noise5.transform.eulerAngles = this.myBullet.tr.eulerAngles;
								noise5.transform.Translate(Vector3.up * -0.32f, Space.Self);
							}
						}
						this.gc.tileInfo.DirtyWalls();
					}
				}
				this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, agent);
				if (agent.isPlayer > 0 && agent.localPlayer)
				{
					this.gc.FreezeFrames(1);
				}
				else if (this.myBullet.agent != null && (bulletPlayerNum > 0 && bulletLocalPlayer))
				{
					this.gc.FreezeFrames(1);
				}
				this.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.1f);
				if (agent != null && this.myBullet.agent != null && !this.myBullet.agent.killerRobot && !agent.killerRobot)
				{
					this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 0f);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.Shrink)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (flag)
				{
					if (this.gc.serverPlayer || agent.localPlayer)
					{
						agent.statusEffects.AddStatusEffect("Shrunk");
					}
					if (this.gc.serverPlayer)
					{
						if (this.myBullet.agent != null && !this.myBullet.agent.invisible)
						{
							agent.relationships.AddRelHate(this.myBullet.agent, 5);
						}
						this.gc.tileInfo.DirtyWalls();
						Noise noise6 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
						noise6.transform.eulerAngles = this.myBullet.tr.eulerAngles;
						noise6.transform.Translate(Vector3.up * -0.32f, Space.Self);
					}
				}
				this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, agent);
				if ((agent.isPlayer > 0 && agent.localPlayer) || (bulletPlayerNum > 0 && bulletLocalPlayer))
				{
					this.gc.FreezeFrames(1);
				}
				this.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.1f);
				if (!this.myBullet.agent.killerRobot && !agent.killerRobot)
				{
					this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 7.4f);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.FreezeRay)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (flag)
				{
					if (this.gc.serverPlayer || agent.localPlayer)
					{
						agent.statusEffects.AddStatusEffect("Frozen");
					}
					if (this.gc.serverPlayer)
					{
						if (this.myBullet.agent != null && !this.myBullet.agent.invisible)
						{
							agent.relationships.AddRelHate(this.myBullet.agent, 5);
						}
						this.myBullet.agent.relationships.HurtFriendCheck(agent, true);
						this.gc.tileInfo.DirtyWalls();
						Noise noise7 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 1f, agent, null, this.myBullet.agent);
						noise7.transform.eulerAngles = this.myBullet.tr.eulerAngles;
						noise7.transform.Translate(Vector3.up * -0.32f, Space.Self);
					}
				}
				this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, agent);
				if ((agent.isPlayer > 0 && agent.localPlayer) || (bulletPlayerNum > 0 && bulletLocalPlayer))
				{
					this.gc.FreezeFrames(1);
				}
				this.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.1f);
				if (!this.myBullet.agent.killerRobot && !agent.killerRobot)
				{
					this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 7.4f);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.WaterPistol)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (flag)
				{
					if (this.gc.serverPlayer || agent.localPlayer)
					{
						agent.statusEffects.AddStatusEffectSpecial(this.myBullet.statusEffect, this.myBullet.agent, this.myBullet.agent, true);
						this.myBullet.agent.statusEffects.IdentifySyringe(this.myBullet.statusEffect);
					}
					if (this.gc.serverPlayer)
					{
						Noise noise8 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
						noise8.transform.eulerAngles = this.myBullet.tr.eulerAngles;
						noise8.transform.Translate(Vector3.up * -0.32f, Space.Self);
						this.gc.tileInfo.DirtyWalls();
					}
				}
				this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, agent);
				if ((agent.isPlayer > 0 && agent.localPlayer) || (bulletPlayerNum > 0 && bulletLocalPlayer))
				{
					this.gc.FreezeFrames(1);
				}
				this.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.1f);
				if (!this.myBullet.agent.killerRobot && !agent.killerRobot && !this.myBullet.agent.statusEffects.isPositiveStatusEffect(this.myBullet.statusEffect))
				{
					this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 7.4f);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.LeafBlower)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (this.gc.serverPlayer)
				{
					if (this.myBullet.agent != null && !this.myBullet.agent.invisible)
					{
						agent.relationships.AddRelHate(this.myBullet.agent, 5);
					}
					Noise noise9 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
					noise9.transform.eulerAngles = this.myBullet.tr.eulerAngles;
					noise9.transform.Translate(Vector3.up * -0.32f, Space.Self);
					this.gc.tileInfo.DirtyWalls();
				}
				if (agent.oma.hidden)
				{
					agent.statusEffects.BecomeNotHidden();
				}
				agent.movement.KnockBackBullet(this.myBullet.go, 200f, false, this.myBullet);
				agent.SetJustHitByAgent(this.myBullet.agent);
				agent.justHitByAgent2 = this.myBullet.agent;
				agent.lastHitByAgent = this.myBullet.agent;
				if (!this.myBullet.agent.killerRobot && !agent.killerRobot)
				{
					this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 7.4f);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.ResearchGun)
		{
			if (this.gc.serverPlayer && (this.myBullet.agent.oma.superSpecialAbility || this.myBullet.agent.statusEffects.hasTrait("ResearchGunStatusEffects")) && this.gc.serverPlayer && !agent.researchedStatusEffect)
			{
				agent.researchedStatusEffect = true;
				if (this.myBullet.agent != null && !this.myBullet.agent.invisible)
				{
					agent.relationships.AddRelHate(this.myBullet.agent, 5);
				}
				agent.statusEffects.AddStatusEffectSpecial(agent.statusEffects.ChooseRandomBadStatusEffect(), this.myBullet.agent, this.myBullet.agent, true);
				Noise noise10 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
				noise10.transform.eulerAngles = this.myBullet.tr.eulerAngles;
				noise10.transform.Translate(Vector3.up * -0.32f, Space.Self);
				this.gc.tileInfo.DirtyWalls();
			}
			if (!this.myBullet.doingFakeHit && this.myBullet.agent.localPlayer && !agent.researchedFully && this.myBullet.agent.localPlayer && agent.agentName == this.myBullet.agent.oma.bigQuestTarget1 && this.myBullet.agent.oma.bigQuestObjectCount == 0 && agent.statusEffects.hasStatusEffect(this.myBullet.agent.oma.bigQuestTarget2))
			{
				agent.researchedAmount++;
				if (agent.researchedAmount > 15)
				{
					agent.researchedFully = true;
					if (this.gc.serverPlayer)
					{
						this.gc.quests.AddBigQuestPoints(this.myBullet.agent, agent, "Research");
					}
					else
					{
						this.gc.playerAgent.objectMult.CallCmdAddBigQuestPoints("Research");
					}
					this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickup", "Researched", "Interface");
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.ZombieSpit)
		{
			if (!this.myBullet.doingFakeHit)
			{
				if (flag)
				{
					if (agent.agentName == "Alien" && this.myBullet.agent != null)
					{
						agent.statusEffects.CreateBuffText("NoEffect", agent.objectMult.IsFromClient());
					}
					else if ((this.gc.serverPlayer || agent.localPlayer) && agent.isPlayer == 0 && !agent.oma.bodyGuarded && !agent.zombified && !fromClient)
					{
						agent.statusEffects.AddStatusEffect("ZombieSpirit", true, this.myBullet.agent);
						agent.zombieWhenDead = true;
					}
					else if (!this.gc.serverPlayer && agent.isPlayer == 0 && this.myBullet.agent != null && this.myBullet.agent.isPlayer != 0)
					{
						this.gc.playerAgent.objectMultAgent.CallCmdAddStatusEffectNPC(agent.objectNetID, "ZombieSpirit", this.myBullet.agent.objectNetID, true, false, -1);
					}
					if (this.gc.serverPlayer || agent.health > 0f)
					{
						agent.Damage(this.myBullet, fromClient);
					}
					if (this.gc.serverPlayer)
					{
						if (this.myBullet.agent != null && !this.myBullet.agent.invisible)
						{
							agent.relationships.AddRelHate(this.myBullet.agent, 5);
						}
						this.gc.tileInfo.DirtyWalls();
						Noise noise11 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
						noise11.transform.eulerAngles = this.myBullet.tr.eulerAngles;
						noise11.transform.Translate(Vector3.up * -0.32f, Space.Self);
					}
				}
				this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, agent);
				if ((agent.isPlayer > 0 && agent.localPlayer) || (bulletPlayerNum > 0 && bulletLocalPlayer))
				{
					this.gc.FreezeFrames(1);
				}
				this.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.1f);
				if (!this.myBullet.agent.killerRobot && !agent.killerRobot)
				{
					this.gc.EnforcerAlertAttack(this.myBullet.agent, agent, 7.4f);
					return;
				}
			}
		}
		else if (this.myBullet.bulletType == bulletStatus.Normal || this.myBullet.bulletType == bulletStatus.Shotgun || this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball || this.myBullet.bulletType == bulletStatus.Revolver || this.myBullet.bulletType == bulletStatus.Laser)
		{
			if (this.gc.serverPlayer || agent.health > 0f)
			{
				agent.Damage(this.myBullet, fromClient);
			}
			if (!agent.justDied && agent.tickEndDamage == 0 && !fromClient && !agent.statusEffects.hasTrait("KnockbackLess2"))
			{
				int num = 30;
				if (agent.statusEffects.hasTrait("ResistBulletsTrait"))
				{
					num = 10;
				}
				if (this.myBullet.agent != null && this.myBullet.agent.statusEffects.hasTrait("CauseBiggerKnockback"))
				{
					num *= 2;
				}
				agent.movement.KnockBackBullet(this.myBullet.go, (float)num, false, this.myBullet);
			}
			if (this.gc.serverPlayer)
			{
				Noise noise12 = this.gc.spawnerMain.SpawnNoise(agent.FindDamageNoisePos(base.transform.position), 0f, null, "BulletHitAgent", this.myBullet.agent, true);
				noise12.transform.eulerAngles = this.myBullet.tr.eulerAngles;
				noise12.transform.Translate(Vector3.up * -0.32f, Space.Self);
			}
			if (agent.justDied && agent.tickEndDamage == 0)
			{
				bool flag4 = false;
				if (agent.isPlayer > 0 && agent.localPlayer)
				{
					flag4 = true;
				}
				else if (this.myBullet.agent != null && (bulletPlayerNum > 0 && bulletLocalPlayer))
				{
					flag4 = true;
				}
				if (flag4)
				{
					this.gc.ScreenShake(0.25f, 160f, this.myBullet.tr.position, this.myBullet.agent);
					this.gc.FreezeFrames(1);
				}
			}
			bool flag5 = false;
			if (this.myBullet.agent != null)
			{
				if (bulletPlayerNum > 0 && bulletLocalPlayer)
				{
					flag5 = true;
				}
				this.myBullet.agent.relationships.FollowerAlert(agent);
			}
			if (agent.justDied && ((agent.isPlayer > 0 && agent.localPlayer) || flag5) && agent.tickEndDamage == 0)
			{
				this.gc.ScreenShake(0.25f, 160f, this.myBullet.tr.position, this.myBullet.agent);
				this.gc.FreezeFrames(1);
			}
			else if (agent.isPlayer > 0 && agent.localPlayer && agent.tickEndDamage == 0)
			{
				this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, agent);
				if (this.myBullet.bulletType != bulletStatus.Fire && this.myBullet.bulletType != bulletStatus.Water && this.myBullet.bulletType != bulletStatus.Water2 && this.myBullet.bulletType != bulletStatus.FireExtinguisher)
				{
					this.gc.FreezeFrames(1);
				}
			}
			else if (this.myBullet.agent != null && bulletPlayerNum > 0 && agent.localPlayer && agent.tickEndDamage == 0)
			{
				this.gc.ScreenShake(0.1f, 80f, this.myBullet.tr.position, agent);
				if (this.myBullet.bulletType != bulletStatus.Fire && this.myBullet.bulletType != bulletStatus.Water && this.myBullet.bulletType != bulletStatus.Water2 && this.myBullet.bulletType != bulletStatus.FireExtinguisher)
				{
					this.gc.FreezeFrames(0);
				}
			}
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.ShootTarget(agent);
			}
		}
	}

	public bool ObjectListContains(GameObject hitObject)
	{
		bool flag = false;
		if (hitObject.CompareTag("MeleeHitbox"))
		{
			hitObject = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.gameObject;
		}
		for (int i = 0; i < this.objectList.Count; i++)
		{
			if (this.objectList[i] == hitObject)
			{
				flag = true;
				break;
			}
		}
		return flag;
	}

	public void HitObject(GameObject hitObject, bool fromClient)
	{
		this.myBullet.doingFakeHit = false;
		bool flag = false;
		int num = 0;
		if (this.myBullet.agent != null)
		{
			if (this.myBullet.agent.localPlayer || (!this.gc.serverPlayer && this.myBullet.agent.mindControlAgent == this.gc.playerAgent))
			{
				flag = true;
			}
			num = this.myBullet.agent.isPlayer;
			if (this.myBullet.agent.mindControlAgent != null && this.myBullet.agent.mindControlAgent != this.gc.playerAgent)
			{
				num = -1;
			}
		}
		if (fromClient && hitObject.CompareTag("AgentSprite"))
		{
			Agent agent = hitObject.GetComponent<ObjectSprite>().agent;
			this.HitAftermath(agent, num, flag, fromClient);
		}
		if (this.myBullet.fakeDestroyed)
		{
			return;
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer && !flag && num != 0 && !fromClient)
		{
			bool flag2 = true;
			if (!hitObject.CompareTag("ObjectRealSprite") && !hitObject.CompareTag("AgentSprite") && !hitObject.CompareTag("ItemImage") && !hitObject.CompareTag("BulletHitbox"))
			{
				return;
			}
			if (hitObject.CompareTag("AgentSprite"))
			{
				Agent agent2 = hitObject.GetComponent<ObjectSprite>().agent;
				if (agent2 == this.myBullet.agent)
				{
					flag2 = false;
				}
				if (agent2.localPlayer && num != 0 && !flag)
				{
					flag2 = false;
				}
			}
			else if (hitObject.CompareTag("BulletHitbox"))
			{
				flag2 = this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2 || this.myBullet.bulletType == bulletStatus.FireExtinguisher;
			}
			if (flag2)
			{
				this.myBullet.doingFakeHit = true;
			}
		}
		if (!this.ObjectListContains(hitObject))
		{
			this.objectList.Add(hitObject);
			if (this.myBullet.bulletType != bulletStatus.GhostBlaster)
			{
				if (hitObject.CompareTag("ObjectRealSprite") && this.myBullet.bulletType != bulletStatus.LeafBlower && this.myBullet.bulletType != bulletStatus.ResearchGun)
				{
					ObjectReal objectReal;
					if (hitObject.name.Contains("ExtraSprite"))
					{
						objectReal = hitObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
					}
					else
					{
						objectReal = hitObject.GetComponent<ObjectSprite>().objectReal;
					}
					if (!this.gc.serverPlayer && !flag)
					{
						this.myBullet.doingFakeHit = true;
					}
					if ((this.HasLOSBullet(objectReal) || objectReal.isDoor || objectReal.isWindow) && objectReal.spr.GetComponent<MeshRenderer>().enabled && objectReal != this.myBullet.objectReal)
					{
						bool flag3 = false;
						if (objectReal.objectName == "Window")
						{
							Window window = (Window)objectReal;
							if (!window.hitWindowOnce)
							{
								bool flag4 = true;
								if (this.myBullet.agent != null && this.myBullet.agent.statusEffects.hasTrait("BulletsPassThroughObjects") && this.myBullet.bulletType != bulletStatus.Rocket && this.myBullet.bulletType != bulletStatus.MindControl)
								{
									flag4 = false;
								}
								if (this.myBullet.bulletType == bulletStatus.Tranquilizer)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.Taser)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.Dart)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.Shrink)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.FreezeRay)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.WaterPistol)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.Water2)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.FireExtinguisher)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.LeafBlower)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.ResearchGun)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (this.myBullet.bulletType == bulletStatus.ZombieSpit)
								{
									this.myBullet.BulletHitEffect(hitObject);
									if (flag4)
									{
										this.DestroyBullet(hitObject);
									}
								}
								else if (!this.myBullet.doingFakeHit)
								{
									flag3 = true;
									window.hitWindowOnce = true;
								}
							}
						}
						bool flag5 = true;
						bool flag6 = true;
						if (objectReal.bulletsCanPass && !flag3)
						{
							flag5 = false;
						}
						if (objectReal.bulletsCanPass && this.myBullet.bulletType != bulletStatus.Fire)
						{
							flag6 = false;
						}
						if (!objectReal.notRealObject && !objectReal.OnFloor && (flag5 || flag6))
						{
							if (this.myBullet.bulletType == bulletStatus.Tranquilizer)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Taser)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Dart)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Shrink)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.FreezeRay)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.WaterPistol)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Water)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Water2)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.FireExtinguisher)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.LeafBlower)
							{
								this.myBullet.BulletHitEffect(hitObject);
							}
							else if (this.myBullet.bulletType == bulletStatus.ResearchGun)
							{
								this.myBullet.BulletHitEffect(hitObject);
							}
							else if (this.myBullet.bulletType == bulletStatus.ZombieSpit)
							{
								this.myBullet.BulletHitEffect(hitObject);
								if (this.gc.serverPlayer)
								{
									objectReal.DamagedObject(null, 0f);
								}
							}
							else if (this.myBullet.bulletType != bulletStatus.Fire || !objectReal.fireDoesntDamage)
							{
								if (!this.myBullet.doingFakeHit)
								{
									objectReal.Damage(this.myBullet, fromClient);
									if (this.myBullet.gun != null && !objectReal.noDamageNoise && this.myBullet.gun.invItemName != "TranquilizerGun")
									{
										this.gc.spawnerMain.SpawnNoise(objectReal.FindDamageNoisePos(objectReal.tr.position), (float)objectReal.noiseHitVol, null, null, this.myBullet.agent, true).bulletMadeNoise = true;
									}
									if (this.myBullet.agent != null)
									{
										if (this.myBullet.bulletType == bulletStatus.Fire)
										{
											if (objectReal.fireProof)
											{
												this.gc.OwnCheck(this.myBullet.agent, hitObject, "Normal", 1);
											}
											else
											{
												this.gc.OwnCheck(this.myBullet.agent, hitObject, "Normal", 0);
											}
										}
										else if (this.myBullet.bulletType == bulletStatus.Shotgun)
										{
											if (!objectReal.shotgunHitsThisTick)
											{
												objectReal.shotgunHitsThisTick = true;
												objectReal.tickEndBullet = this.myBullet;
											}
										}
										else
										{
											this.gc.OwnCheck(this.myBullet.agent, hitObject, "Normal", 1);
										}
									}
									if ((objectReal.destroying || objectReal.justDamaged) && this.myBullet.agent != null && (num != 0 && flag))
									{
										this.gc.ScreenShake(0.2f, 80f, this.myBullet.tr.position, this.myBullet.agent);
										if (objectReal.destroying && !objectReal.noDestroyEffects)
										{
											this.gc.FreezeFrames(1);
										}
									}
									if (objectReal.destroying && (this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball) && !objectReal.fireProof)
									{
										objectReal.burnt = true;
									}
								}
								this.myBullet.BulletHitEffect(hitObject);
							}
						}
						if (!objectReal.bulletsCanPass)
						{
							if (!this.myBullet.doingFakeHit)
							{
								bool flag7 = false;
								if (this.myBullet.agent != null && this.CanCauseFire())
								{
									flag7 = true;
								}
								if ((this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball || flag7) && !objectReal.fireProof && !objectReal.ora.onFire)
								{
									this.gc.spawnerMain.SpawnFire(this.myBullet, objectReal.gameObject);
								}
							}
							if ((this.myBullet.bulletType == bulletStatus.Normal || this.myBullet.bulletType == bulletStatus.Shotgun || this.myBullet.bulletType == bulletStatus.Revolver || this.myBullet.bulletType == bulletStatus.Laser) && !this.myBullet.fakeDestroyed && !this.myBullet.playedBulletHitEffect)
							{
								if (this.myBullet.bulletType == bulletStatus.Laser)
								{
									this.gc.spawnerMain.SpawnParticleEffect("BulletHitLaser", this.myBullet.tr.position, this.myBullet.tr.eulerAngles.z);
								}
								else
								{
									this.gc.spawnerMain.SpawnParticleEffect("BulletHit", this.myBullet.tr.position, this.myBullet.tr.eulerAngles.z);
								}
							}
							bool flag8 = true;
							if (this.myBullet.agent != null && this.myBullet.agent.statusEffects.hasTrait("BulletsPassThroughObjects") && this.myBullet.bulletType != bulletStatus.Rocket && this.myBullet.bulletType != bulletStatus.MindControl && objectReal.damageAccumulates)
							{
								flag8 = false;
							}
							if ((this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2 || this.myBullet.bulletType == bulletStatus.FireExtinguisher) && objectReal.objectName != "Door" && objectReal.objectName != "Window")
							{
								flag8 = false;
							}
							if (flag8)
							{
								this.DestroyBullet(hitObject);
							}
						}
						if (!this.myBullet.doingFakeHit && flag6)
						{
							bool flag9 = false;
							if (this.myBullet.agent != null && this.CanCauseFire())
							{
								flag9 = true;
							}
							if ((this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball || flag9) && !objectReal.fireProof && !objectReal.ora.onFire)
							{
								this.gc.spawnerMain.SpawnFire(this.myBullet, objectReal.gameObject);
							}
						}
						if (this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2 || this.myBullet.bulletType == bulletStatus.FireExtinguisher || this.myBullet.bulletType == bulletStatus.FreezeRay)
						{
							if (objectReal.canStartFireInObject)
							{
								objectReal.StopFireInObject(this.myBullet.agent);
							}
							else if (objectReal.fire != null)
							{
								this.PutOutFire(objectReal.fire, flag);
							}
						}
						if (!this.gc.serverPlayer && flag)
						{
							if (this.myBullet.agent.localPlayer)
							{
								this.myBullet.agent.objectMult.CallCmdBulletHitObjectReal(objectReal.objectNetID, this.myBullet.bulletNetID);
								return;
							}
							this.gc.playerAgent.objectMult.CallCmdBulletHitObjectRealNPC(this.myBullet.agent.objectNetID, objectReal.objectNetID, this.myBullet.bulletNetID);
							return;
						}
					}
				}
				else if (hitObject.CompareTag("AgentSprite"))
				{
					Agent agent3 = hitObject.GetComponent<ObjectSprite>().agent;
					if (this.HasLOSBullet(agent3) && (!agent3.bulletsCanPass || this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2 || this.myBullet.bulletType == bulletStatus.FireExtinguisher || this.myBullet.bulletType == bulletStatus.LeafBlower || this.myBullet.bulletType == bulletStatus.ResearchGun) && !agent3.ghost && !agent3.fellInHole)
					{
						bool flag10 = true;
						if (this.myBullet.agent != null && this.myBullet.bulletType != bulletStatus.ResearchGun)
						{
							flag10 = this.myBullet.agent.DontHitAlignedCheck(agent3, this.myBullet.bulletType, this.myBullet.statusEffect);
						}
						if (agent3 != this.myBullet.agent && flag10)
						{
							if (this.gc.multiplayerMode)
							{
								if (this.gc.serverPlayer && flag && agent3.isPlayer > 0 && !agent3.localPlayer && agent3 != this.myBullet.agent)
								{
									this.myBullet.doingFakeHit = true;
								}
								if (this.gc.serverPlayer && num == 0 && agent3.isPlayer > 0 && !agent3.localPlayer && agent3 != this.myBullet.agent)
								{
									this.myBullet.doingFakeHit = true;
								}
								if (this.myBullet.agent != null)
								{
									if (!this.gc.serverPlayer && num == 0 && !agent3.localPlayer && this.myBullet.agent.mindControlAgent != this.gc.playerAgent && agent3 != this.myBullet.agent)
									{
										this.myBullet.doingFakeHit = true;
									}
									if (!this.gc.serverPlayer && num != 0 && !flag && !agent3.localPlayer && this.myBullet.agent.mindControlAgent != this.gc.playerAgent && agent3 != this.myBullet.agent)
									{
										this.myBullet.doingFakeHit = true;
									}
									if (!this.gc.serverPlayer && flag && agent3.isPlayer > 0 && !agent3.localPlayer && this.myBullet.agent.mindControlAgent != this.gc.playerAgent && agent3 != this.myBullet.agent)
									{
										this.myBullet.doingFakeHit = true;
									}
									if (!this.gc.serverPlayer && num != 0 && !flag && agent3.isPlayer != 0 && !agent3.localPlayer && this.myBullet.agent.mindControlAgent != this.gc.playerAgent && agent3 != this.myBullet.agent)
									{
										this.myBullet.doingFakeHit = true;
									}
								}
							}
							if ((this.myBullet.bulletType == bulletStatus.Rocket || this.myBullet.bulletType == bulletStatus.MindControl) && !this.myBullet.doingFakeHit)
							{
								agent3.hitByRocket = new Vector3(this.myBullet.tr.eulerAngles.x, this.myBullet.tr.eulerAngles.y, this.myBullet.tr.eulerAngles.z);
								if (this.gc.serverPlayer && agent3.localPlayer)
								{
									this.myBullet.mustExplode = true;
								}
								else if (!this.gc.serverPlayer && agent3.localPlayer && !flag)
								{
									this.myBullet.mustExplode = true;
									this.myBullet.explosionFromNonLocalPlayer = true;
								}
								else if (this.gc.serverPlayer && !agent3.localPlayer && agent3.isPlayer != 0 && !flag && num != 0)
								{
									this.myBullet.mustExplode = true;
								}
							}
							bool flag11 = false;
							if ((this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2 || this.myBullet.bulletType == bulletStatus.FireExtinguisher || this.myBullet.bulletType == bulletStatus.Fireball) && agent3.dead)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Tranquilizer)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
								if (!this.myBullet.fakeDestroyed)
								{
									this.gc.audioHandler.Play(agent3, "TranquilizerHitAgent");
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Taser)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
								if (!this.myBullet.fakeDestroyed)
								{
									this.gc.audioHandler.Play(agent3, "TaserHitAgent");
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Dart)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
								if (!this.myBullet.fakeDestroyed)
								{
									this.gc.audioHandler.Play(agent3, "TranquilizerHitAgent");
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Shrink)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
								if (!this.myBullet.fakeDestroyed)
								{
									this.gc.audioHandler.Play(agent3, "BulletHitAgent");
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.FreezeRay)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
								if (!this.myBullet.fakeDestroyed)
								{
									if (agent3.preventStatusEffects)
									{
										this.gc.audioHandler.Play(agent3, "BulletHitAgent");
									}
									else
									{
										this.gc.audioHandler.Play(agent3, "Freeze");
									}
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.WaterPistol)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
								if (!this.myBullet.fakeDestroyed)
								{
									this.gc.audioHandler.Play(agent3, "WaterPistolHitAgent");
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.LeafBlower)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.ResearchGun)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Water2)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.FireExtinguisher)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.ZombieSpit)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									this.HitAftermath(agent3, num, flag, fromClient);
								}
								if (!this.myBullet.fakeDestroyed)
								{
									this.gc.audioHandler.Play(agent3, "BulletHitAgent");
								}
							}
							else if (this.myBullet.bulletType == bulletStatus.Normal || this.myBullet.bulletType == bulletStatus.Shotgun || this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2 || this.myBullet.bulletType == bulletStatus.FireExtinguisher || this.myBullet.bulletType == bulletStatus.Fireball || this.myBullet.bulletType == bulletStatus.Revolver || this.myBullet.bulletType == bulletStatus.Laser)
							{
								if (!this.myBullet.doingFakeHit && !fromClient)
								{
									if (agent3.statusEffects.hasTrait("MeleeHoldDeflectsBullets") && agent3.inventory.equippedWeapon != agent3.inventory.fist && agent3.inventory.equippedWeapon.weaponCode == weaponType.WeaponMelee)
									{
										agent3.inventory.DepleteMelee(5);
										if (agent3.movement.HasLOSPositionNormal(this.myBullet.tr.position))
										{
											flag11 = true;
											if (this.myBullet.bulletType == bulletStatus.Laser)
											{
												this.gc.spawnerMain.SpawnParticleEffect("BulletHitLaser", agent3.tr.position, this.myBullet.tr.eulerAngles.z);
											}
											else
											{
												this.gc.spawnerMain.SpawnParticleEffect("BulletHit", agent3.tr.position, this.myBullet.tr.eulerAngles.z);
											}
											if (agent3.inventory.equippedWeapon.hitSoundType == "Cut")
											{
												this.gc.audioHandler.Play(agent3, "MeleeHitMeleeBlade");
											}
											else
											{
												this.gc.audioHandler.Play(agent3, "MeleeHitMelee");
											}
										}
									}
									if (!flag11)
									{
										this.HitAftermath(agent3, num, flag, fromClient);
									}
								}
								if (!this.myBullet.fakeDestroyed && !flag11)
								{
									if (this.myBullet.bulletType == bulletStatus.Fire)
									{
										this.gc.audioHandler.Play(agent3, "FireHitShort");
									}
									else if (this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2)
									{
										this.gc.audioHandler.Play(agent3, "WaterHit");
									}
									else if (this.myBullet.bulletType == bulletStatus.FireExtinguisher)
									{
										this.gc.audioHandler.Play(agent3, "FireHitShort");
									}
									else if (this.myBullet.bulletType == bulletStatus.Fireball)
									{
										this.gc.audioHandler.Play(agent3, "FireballHitAgent");
									}
									else
									{
										this.gc.audioHandler.Play(agent3, "BulletHitAgent");
									}
								}
							}
							if ((this.myBullet.bulletType == bulletStatus.Normal || this.myBullet.bulletType == bulletStatus.Shotgun || this.myBullet.bulletType == bulletStatus.Revolver || this.myBullet.bulletType == bulletStatus.Laser) && agent3.tickEndDamage == 0 && !this.myBullet.fakeDestroyed && !flag11)
							{
								if (agent3.inhuman || agent3.mechFilled || agent3.mechEmpty)
								{
									this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellow", agent3.tr.position, this.myBullet.tr.eulerAngles.z);
								}
								else
								{
									this.gc.spawnerMain.SpawnParticleEffect("BloodHit", agent3.tr.position, this.myBullet.tr.eulerAngles.z);
								}
							}
							if (this.myBullet.bulletType != bulletStatus.Fire && (!agent3.dead || (this.myBullet.bulletType != bulletStatus.FireExtinguisher && this.myBullet.bulletType != bulletStatus.Water2)) && this.myBullet.bulletType != bulletStatus.ResearchGun)
							{
								bool flag12 = true;
								if (this.myBullet.agent != null && this.myBullet.agent.statusEffects.hasTrait("BulletsPassThroughObjects") && this.myBullet.bulletType != bulletStatus.Rocket && this.myBullet.bulletType != bulletStatus.MindControl)
								{
									flag12 = false;
								}
								if (flag12)
								{
									this.DestroyBullet(hitObject);
								}
							}
							if (!this.gc.serverPlayer && flag && !this.myBullet.doingFakeHit && !flag11)
							{
								if (this.myBullet.bulletType != bulletStatus.ResearchGun)
								{
									this.myBullet.agent.objectMultPlayfield.TempDisableNetworkTransform(agent3);
								}
								this.myBullet.dirHelper.localPosition = Vector3.zero;
								this.myBullet.dirHelper.localPosition = new Vector3(0f, 10f, 0f);
								Vector3 position = this.myBullet.dirHelper.position;
								this.myBullet.dirHelper.localPosition = Vector3.zero;
								int num2 = 30;
								if (agent3.dead && this.myBullet.bulletType == bulletStatus.Fire)
								{
									num2 = 0;
								}
								else if (this.myBullet.bulletType != bulletStatus.Normal && this.myBullet.bulletType != bulletStatus.Shotgun && this.myBullet.bulletType != bulletStatus.Fire && this.myBullet.bulletType != bulletStatus.Fireball && this.myBullet.bulletType != bulletStatus.Revolver && this.myBullet.bulletType != bulletStatus.Laser)
								{
									num2 = 0;
								}
								else if (agent3.statusEffects.hasTrait("KnockbackLess2"))
								{
									num2 = 0;
								}
								else if (this.myBullet.bulletType == bulletStatus.Shotgun)
								{
									num2 = 0;
								}
								else if (this.myBullet.bulletType == bulletStatus.ResearchGun)
								{
									num2 = 0;
								}
								else if (agent3.justDied)
								{
									num2 = Mathf.Abs(agent3.lastDamageVal) * 30;
								}
								if (this.myBullet.agent.statusEffects.hasTrait("CauseBiggerKnockback"))
								{
									num2 *= 2;
								}
								if (this.myBullet.agent.localPlayer)
								{
									this.myBullet.agent.objectMult.CallCmdBulletHitAgent(agent3.objectNetID, this.myBullet.bulletNetID, position, num2, agent3.tr.position, agent3.rb.velocity);
									return;
								}
								this.gc.playerAgent.objectMult.CallCmdBulletHitAgentNPC(this.myBullet.agent.objectNetID, agent3.objectNetID, this.myBullet.bulletNetID, position, num2, agent3.tr.position, agent3.rb.velocity);
								return;
							}
						}
					}
				}
				else if (hitObject.CompareTag("ItemImage"))
				{
					Item item = hitObject.GetComponent<ItemHitbox>().item;
					if (this.myBullet.bulletType == bulletStatus.LeafBlower || ((this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball || this.myBullet.bulletType == bulletStatus.ResearchGun) && item.invItem.canCatchFire))
					{
						if (!this.gc.serverPlayer && !flag)
						{
							this.myBullet.doingFakeHit = true;
						}
						if (!this.myBullet.doingFakeHit)
						{
							if (this.myBullet.bulletType == bulletStatus.LeafBlower)
							{
								if (item.startingOwner != 0)
								{
									this.gc.OwnCheck(this.myBullet.agent, item.go, "Normal", 1);
								}
								item.thrower = this.myBullet.agent;
								item.StartCoroutine(item.HitCauserCoroutine(this.myBullet.agent));
								if (this.HasLOSBullet(item))
								{
									item.movement.KnockBackBullet(this.myBullet.go, 200f, false, this.myBullet);
								}
							}
							else if ((this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball) && item.invItem.canCatchFire)
							{
								if (item.startingOwner != 0)
								{
									this.gc.OwnCheck(this.myBullet.agent, item.go, "Normal", 1);
								}
								if (!item.burnt)
								{
									this.gc.spawnerMain.SpawnFire(this.myBullet, item.go, item.tr.position, true);
								}
							}
						}
						if (!this.gc.serverPlayer && flag)
						{
							if (this.myBullet.agent.localPlayer)
							{
								this.myBullet.agent.objectMult.CallCmdBulletHitItem(item.objectNetID, this.myBullet.bulletNetID);
								return;
							}
							this.gc.playerAgent.objectMult.CallCmdBulletHitItemNPC(this.myBullet.agent.objectNetID, item.objectNetID, this.myBullet.bulletNetID);
							return;
						}
					}
				}
				else if (hitObject.CompareTag("Fire"))
				{
					if (this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2 || this.myBullet.bulletType == bulletStatus.FireExtinguisher || this.myBullet.bulletType == bulletStatus.FreezeRay)
					{
						this.PutOutFire(hitObject.GetComponent<Fire>(), flag);
						return;
					}
				}
				else if (hitObject.CompareTag("MeleeHitbox"))
				{
					if (hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee.agent.statusEffects.hasTrait("MeleeDestroysBullets"))
					{
						this.myBullet.BulletHitEffect(hitObject);
						this.DestroyBullet(hitObject);
						return;
					}
				}
				else if (hitObject.CompareTag("BulletHitbox"))
				{
					Bullet bullet = hitObject.GetComponent<BulletHitbox>().myBullet;
					if (!this.myBullet.streamBullet)
					{
						if (this.myBullet.agent != null && this.myBullet.agent.statusEffects.hasTrait("BulletsDestroyOtherBullets") && this.myBullet.agent != bullet.agent && !bullet.streamBullet)
						{
							bool flag13 = false;
							if (bullet.agent != null && bullet.agent.statusEffects.hasTrait("BulletsDestroyOtherBullets"))
							{
								flag13 = true;
							}
							if (this.myBullet.bulletType != bulletStatus.Rocket || flag13)
							{
								this.myBullet.BulletHitEffect(hitObject);
								this.DestroyBullet(hitObject);
							}
							bullet.BulletHitEffect(base.gameObject);
							bullet.bulletHitboxScript.DestroyBullet(base.gameObject);
						}
					}
					else if (this.myBullet.bulletType == bulletStatus.LeafBlower)
					{
						if (!bullet.alteredSpeed && this.myBullet.agent != bullet.agent && !bullet.streamBullet)
						{
							bullet.speed /= 2;
							bullet.alteredSpeed = true;
						}
					}
					else if (this.myBullet.bulletType == bulletStatus.Water2 && (this.myBullet.agent.statusEffects.hasTrait("StrongerWaterCannon") || this.myBullet.agent.oma.superSpecialAbility || bullet.bulletType == bulletStatus.Fire || bullet.bulletType == bulletStatus.Fireball) && this.myBullet.agent != bullet.agent)
					{
						bullet.BulletHitEffect(base.gameObject);
						bullet.bulletHitboxScript.DestroyBullet(base.gameObject);
					}
					if (bullet.bulletType == bulletStatus.Water2 && (bullet.agent.statusEffects.hasTrait("StrongerWaterCannon") || bullet.agent.oma.superSpecialAbility || this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball) && bullet.agent != this.myBullet.agent)
					{
						this.myBullet.BulletHitEffect(base.gameObject);
						this.myBullet.bulletHitboxScript.DestroyBullet(base.gameObject);
					}
					if ((this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.FireExtinguisher) && (bullet.bulletType == bulletStatus.Fire || bullet.bulletType == bulletStatus.Fireball))
					{
						bullet.BulletHitEffect(base.gameObject);
						bullet.bulletHitboxScript.DestroyBullet(base.gameObject);
					}
					if ((bullet.bulletType == bulletStatus.Water || bullet.bulletType == bulletStatus.FireExtinguisher) && (this.myBullet.bulletType == bulletStatus.Fire || this.myBullet.bulletType == bulletStatus.Fireball))
					{
						this.myBullet.BulletHitEffect(base.gameObject);
						this.myBullet.bulletHitboxScript.DestroyBullet(base.gameObject);
					}
					if (bullet.bulletType == bulletStatus.LeafBlower && !this.myBullet.alteredSpeed && this.myBullet.agent != bullet.agent && !bullet.streamBullet)
					{
						this.myBullet.speed /= 2;
						this.myBullet.alteredSpeed = true;
					}
				}
			}
			return;
		}
	}

	public bool CanCauseFire()
	{
		return this.myBullet.agent.statusEffects.hasTrait("BulletsCauseFire") && this.myBullet.bulletType != bulletStatus.LeafBlower && this.myBullet.bulletType != bulletStatus.ResearchGun && this.myBullet.bulletType != bulletStatus.Water && this.myBullet.bulletType != bulletStatus.Water2 && this.myBullet.bulletType != bulletStatus.FireExtinguisher;
	}

	public void PutOutFire(Fire myFire, bool bulletLocalPlayer)
	{
		if (myFire != null)
		{
			if (!this.gc.serverPlayer && !bulletLocalPlayer)
			{
				this.myBullet.doingFakeHit = true;
			}
			if (!myFire.puttingOutFire && !myFire.destroying && this.myBullet.agent != null && this.myBullet.agent.localPlayer)
			{
				this.gc.sessionData.firesExtinguished[this.myBullet.agent.isPlayer]++;
				if (this.gc.sessionData.firesExtinguished[this.myBullet.agent.isPlayer] == this.gc.unlocks.fireUnlockAmount)
				{
					this.gc.unlocks.DoUnlock("Firefighter", "Agent");
				}
				if (myFire.agent != this.myBullet.agent && !myFire.itemFire && myFire.canSpread && this.myBullet.agent.statusEffects.hasTrait("FireExtinguishXP"))
				{
					this.myBullet.agent.skillPoints.AddPoints("FireExtinguishPoints");
				}
			}
			myFire.puttingOutFire = true;
			bool flag = false;
			if (!myFire.destroyingOnClient)
			{
				flag = true;
			}
			myFire.DestroyMe();
			if (!this.gc.serverPlayer && bulletLocalPlayer && flag)
			{
				if (this.myBullet.agent.localPlayer)
				{
					this.myBullet.agent.objectMult.CallCmdBulletHitFire(myFire.objectNetID, this.myBullet.bulletNetID);
					return;
				}
				this.gc.playerAgent.objectMult.CallCmdBulletHitFireNPC(this.myBullet.agent.objectNetID, myFire.objectNetID, this.myBullet.bulletNetID);
			}
		}
	}

	public void CollideWithWall(Collider2D other)
	{
		if (!this.myBullet.fakeDestroyed && ((other.CompareTag("Wall") && this.myBullet.bulletType != bulletStatus.GhostBlaster) || (other.CompareTag("ObjectRealSprite") && this.myBullet.bulletType == bulletStatus.LeafBlower)))
		{
			bool flag = true;
			if (other.transform.position.y > this.myBullet.tr.position.y && other.name.Contains("Front") && this.myBullet.bulletType != bulletStatus.Fire && this.myBullet.bulletType != bulletStatus.Revolver && this.myBullet.bulletType != bulletStatus.Laser)
			{
				flag = false;
			}
			if (this.myBullet.bulletType == bulletStatus.LeafBlower && other.CompareTag("ObjectRealSprite"))
			{
				ObjectReal objectReal = other.GetComponent<ObjectSprite>().objectReal;
				flag = objectReal.blocksView;
				if (objectReal.objectName == "Door")
				{
					flag = !((Door)objectReal).open;
				}
				else if (objectReal.objectName == "Window")
				{
					flag = !((Window)objectReal).broken;
				}
			}
			if (flag)
			{
				this.myBullet.BulletHitEffect(other.gameObject);
				bool flag2 = false;
				if (this.myBullet.agent != null && this.CanCauseFire())
				{
					flag2 = true;
				}
				if ((this.myBullet.bulletType == bulletStatus.Fire || flag2) && this.gc.tileInfo.GetTileData(other.transform.position).wallMaterial == wallMaterialType.Wood && (this.gc.serverPlayer || !this.myBullet.agent.localPlayer))
				{
					this.gc.spawnerMain.SpawnFire(this.myBullet, other.gameObject);
				}
				if ((this.myBullet.bulletType == bulletStatus.Water || this.myBullet.bulletType == bulletStatus.Water2 || this.myBullet.bulletType == bulletStatus.FireExtinguisher || this.myBullet.bulletType == bulletStatus.FreezeRay) && this.gc.tileInfo.GetTileData(other.transform.position).wallMaterial == wallMaterialType.Wood)
				{
					for (int i = 0; i < this.gc.firesList.Count; i++)
					{
						if (this.gc.firesList[i].burningObjectWallGo == other.gameObject)
						{
							this.PutOutFire(this.gc.firesList[i], true);
						}
					}
				}
				this.myBullet.DestroyMe();
			}
		}
	}
}
