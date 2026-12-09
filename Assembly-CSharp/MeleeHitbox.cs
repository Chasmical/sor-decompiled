using System;
using System.Collections.Generic;
using UnityEngine;

public class MeleeHitbox : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public Melee myMelee;

	public TileInfo tileInfo;

	public List<GameObject> objectList = new List<GameObject>();

	public tk2dSprite meleeSprite;

	public BoxCollider2D boxCollider2D;

	public float boxColliderDefaultSizeX;

	public float boxColliderDefaultSizeY;

	public float boxColliderDefaultOffsetX;

	public float boxColliderDefaultOffsetY;

	public bool hitWall;

	public int hitWall2;

	public bool canHitMore;

	public bool justHitWindow;

	private RaycastHit2D[] hitsAlloc;

	public MeleeColliderBox meleeColliderBox;

	public LayerMask myLayerMask;

	public void RevertAllVars()
	{
		this.objectList.Clear();
		this.hitWall = false;
		this.hitWall2 = 0;
		this.canHitMore = true;
		this.justHitWindow = false;
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.myMelee = base.transform.parent.transform.parent.GetComponent<Melee>();
		this.meleeSprite = base.GetComponent<tk2dSprite>();
		this.boxCollider2D = base.GetComponent<BoxCollider2D>();
		this.hitsAlloc = new RaycastHit2D[20];
	}

	private void Start()
	{
		this.gc = this.myMelee.gc;
		this.tr = base.transform;
		this.boxColliderDefaultSizeX = 0.16f;
		this.boxColliderDefaultSizeY = 0.16f;
		this.boxColliderDefaultOffsetX = 0f;
		this.boxColliderDefaultOffsetY = 0f;
		this.canHitMore = true;
		try
		{
			this.meleeColliderBox = this.myMelee.meleeContainer2Tr.Find("MeleeColliders").Find("Fist").Find("Size1")
				.GetComponent<MeleeColliderBox>();
			this.meleeColliderBox.meleeHitbox = this;
		}
		catch
		{
		}
	}

	public void SetDisabled()
	{
		this.myMelee.HideMelee();
		this.myMelee.attackAnimPlaying = false;
		this.myMelee.canMove = true;
		this.myMelee.specialLunge = false;
		this.myMelee.meshRendererMelee.enabled = false;
		this.myMelee.meshRendererMeleeH.enabled = false;
		this.myMelee.meleeColliders.go.SetActive(false);
		this.myMelee.depletedDuringThisAttack = false;
		this.myMelee.depletedDuringThisAttackAmount = 0;
		this.objectList.Clear();
		this.canHitMore = true;
		this.myMelee.agent.weaponCooldown = 0f;
		this.myMelee.canAttackAgain = true;
		this.myMelee.canDamage = false;
		this.myMelee.fakeHitAgent = false;
		this.hitWall = false;
		this.hitWall2 = 0;
		this.myMelee.successfullyBackstabbed = false;
		this.myMelee.successfullySleepKilled = false;
		if (this.myMelee.agent.inventory.equippedWeapon != null && this.myMelee.agent.inventory.equippedWeapon.itemType != "WeaponProjectile")
		{
			this.myMelee.agent.agentHitboxScript.arm1.GetComponent<Renderer>().enabled = true;
			bool flag = false;
			InvItem equippedSpecialAbility = this.myMelee.agent.inventory.equippedSpecialAbility;
			if (!flag)
			{
				this.myMelee.agent.agentHitboxScript.arm2.GetComponent<Renderer>().enabled = true;
			}
		}
		if (this.myMelee.particles != null)
		{
			this.myMelee.particles.GetComponent<ParticleSystem>().Stop();
			this.myMelee.particles.gameObject.Recycle();
			this.myMelee.particles = null;
		}
		if (!this.myMelee.didAttackAgain)
		{
			if (this.myMelee.agent.isPlayer > 0)
			{
				this.myMelee.agent.tr.eulerAngles = this.myMelee.meleeContainerTr.eulerAngles;
			}
			return;
		}
		if (this.myMelee.didAttackAgainSpecial)
		{
			this.myMelee.agent.melee.Attack(true);
			return;
		}
		this.myMelee.agent.melee.Attack(false);
	}

	public bool HasLOSMelee(PlayfieldObject playfieldObject)
	{
		Vector2 vector = playfieldObject.transform.position - this.myMelee.agent.tr.position;
		int num = Physics2D.RaycastNonAlloc(this.myMelee.agent.tr.position, vector.normalized, this.hitsAlloc, 13.44f, this.myLayerMask);
		float num2 = 1000000f;
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			if (raycastHit2D.collider.CompareTag("Wall"))
			{
				if (Vector2.Distance(this.myMelee.agent.tr.position, raycastHit2D.collider.transform.position) < num2)
				{
					num2 = Vector2.Distance(this.myMelee.agent.tr.position, raycastHit2D.collider.transform.position);
				}
			}
			else if (raycastHit2D.collider.CompareTag("ObjectReal"))
			{
				if (raycastHit2D.collider.name.Contains("Glass"))
				{
					num2 = Vector2.Distance(this.myMelee.agent.tr.position, raycastHit2D.collider.transform.position);
				}
				else
				{
					ObjectReal component = raycastHit2D.collider.GetComponent<ObjectReal>();
					if (component != playfieldObject)
					{
						bool flag = false;
						if (this.myMelee.invItem.invItemName == "StealingGlove" && component.objectName == "Window" && !((Window)component).hitWindowOnce)
						{
							flag = true;
						}
						if ((component.objectName == "Door" || component.objectWall || flag) && Vector2.Distance(this.myMelee.agent.tr.position, raycastHit2D.collider.transform.position) < num2)
						{
							num2 = Vector2.Distance(this.myMelee.agent.tr.position, raycastHit2D.collider.transform.position);
						}
					}
				}
			}
		}
		return Vector2.Distance(playfieldObject.tr.position, this.myMelee.agent.tr.position) < num2;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		GameObject gameObject = other.gameObject;
		if (other.CompareTag("AgentSprite"))
		{
			gameObject = other.GetComponent<AgentColliderBox>().objectSprite.go;
		}
		this.HitObject(gameObject, false);
	}

	public void MeleeHitEffect(GameObject hitObject)
	{
		InvItem invItem = null;
		try
		{
			invItem = this.myMelee.agent.inventory.equippedWeapon;
			if (this.myMelee.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
			{
				invItem = this.myMelee.agent.inventory.fist;
			}
		}
		catch
		{
		}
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
			if (this.myMelee.recentFakeHitObjects.Contains(objectReal.go))
			{
				return;
			}
			if (objectReal.damagedAmount < objectReal.damageThreshold && !objectReal.damageAccumulates)
			{
				if (objectReal.noMetallicSound)
				{
					this.gc.audioHandler.Play(objectReal, "BulletHitWall");
					return;
				}
				this.gc.audioHandler.Play(objectReal, "BulletHitIndestructibleObject");
				return;
			}
			else if (!objectReal.noDamageSound)
			{
				if (objectReal.specialDamageSound != "" && objectReal.specialDamageSound != null)
				{
					this.gc.audioHandler.Play(this.myMelee.agent, objectReal.specialDamageSound);
					return;
				}
				this.gc.audioHandler.Play(this.myMelee.agent, "BulletHitObject");
				return;
			}
		}
		else if (hitObject.CompareTag("AgentSprite"))
		{
			if (this.myMelee.fakeHitAgent)
			{
				return;
			}
			Agent agent = hitObject.GetComponent<ObjectSprite>().agent;
			if (this.myMelee.recentFakeHitObjects.Contains(agent.go))
			{
				return;
			}
			if (agent.ghost || agent.hologram || agent.objectAgent)
			{
				return;
			}
			bool flag = false;
			if (invItem.hitSoundType == "Cut")
			{
				if (agent.damagedAmount < 12)
				{
					this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentCutSmall");
				}
				else
				{
					this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentCutLarge");
				}
				flag = true;
			}
			if (agent.damagedAmount < 10)
			{
				if (!flag)
				{
					string text = invItem.hitSoundType;
					if (!(text == "Normal"))
					{
						if (!(text == "WerewolfSlash"))
						{
							this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentSmall");
						}
						else
						{
							this.gc.audioHandler.Play(this.myMelee.agent, "WerewolfSlash");
						}
					}
					else
					{
						this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentSmall");
					}
				}
				if (agent.damagedAmount > 0 || (!this.myMelee.agent.localPlayer && !agent.mechEmpty))
				{
					if (agent.inhuman || agent.mechFilled || agent.mechEmpty)
					{
						this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellow", agent.tr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
					}
					else
					{
						this.gc.spawnerMain.SpawnParticleEffect("BloodHit", agent.tr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
					}
				}
				else
				{
					this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", agent.tr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
				}
				if ((this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer) || (agent.isPlayer > 0 && agent.localPlayer))
				{
					this.gc.FreezeFrames(1);
					return;
				}
			}
			else if (agent.damagedAmount < 15)
			{
				if (!flag)
				{
					string text = invItem.hitSoundType;
					if (!(text == "Normal"))
					{
						if (!(text == "WerewolfSlash"))
						{
							this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentLarge");
						}
						else
						{
							this.gc.audioHandler.Play(this.myMelee.agent, "WerewolfSlash");
						}
					}
					else
					{
						this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentLarge");
					}
				}
				if (agent.inhuman || agent.mechFilled || agent.mechEmpty)
				{
					this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellowMed", agent.tr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
				}
				else
				{
					this.gc.spawnerMain.SpawnParticleEffect("BloodHitMed", agent.tr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
				}
				if ((this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer) || (agent.isPlayer > 0 && agent.localPlayer))
				{
					this.gc.FreezeFrames(2);
					return;
				}
			}
			else
			{
				if (!flag)
				{
					string text = invItem.hitSoundType;
					if (!(text == "Normal"))
					{
						if (!(text == "WerewolfSlash"))
						{
							this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentLarge");
						}
						else
						{
							this.gc.audioHandler.Play(this.myMelee.agent, "WerewolfSlash");
						}
					}
					else
					{
						this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentLarge");
					}
					this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitAgentLarge");
				}
				if (agent.inhuman || agent.mechFilled || agent.mechEmpty)
				{
					this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellowLarge", agent.tr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
				}
				else
				{
					this.gc.spawnerMain.SpawnParticleEffect("BloodHitLarge", agent.tr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
				}
				if ((this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer) || (agent.isPlayer > 0 && agent.localPlayer))
				{
					this.gc.FreezeFrames(3);
					return;
				}
			}
		}
		else if (hitObject.CompareTag("ItemImage"))
		{
			this.gc.audioHandler.Play(this.myMelee.agent, "BulletHitWall");
			if (this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer)
			{
				this.gc.ScreenShake(0.1f, 80f, this.myMelee.agent.tr.position, this.myMelee.agent);
				this.gc.FreezeFrames(0);
				return;
			}
		}
		else if (hitObject.CompareTag("MeleeHitbox"))
		{
			Agent agent2 = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee.agent;
			if (this.myMelee.recentFakeHitObjects.Contains(agent2.go))
			{
				return;
			}
			if (invItem.hitSoundType == "Cut" || agent2.inventory.equippedWeapon.hitSoundType == "Cut")
			{
				this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitMeleeBlade");
				return;
			}
			this.gc.audioHandler.Play(this.myMelee.agent, "MeleeHitMelee");
		}
	}

	public void FakeHit(GameObject hitObject)
	{
		InvItem invItem = null;
		try
		{
			invItem = this.myMelee.agent.inventory.equippedWeapon;
			if (this.myMelee.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
			{
				invItem = this.myMelee.agent.inventory.fist;
			}
		}
		catch
		{
		}
		if (!hitObject.CompareTag("ObjectRealSprite"))
		{
			if (!this.myMelee.fakeHitAgent)
			{
				if (hitObject.CompareTag("AgentSprite"))
				{
					Agent agent = hitObject.GetComponent<ObjectSprite>().agent;
					if (!agent.DontHitAlignedCheck(this.myMelee.agent))
					{
						return;
					}
					if (!this.HasLOSMelee(agent))
					{
						return;
					}
					if (this.myMelee.agent == agent)
					{
						return;
					}
					if (!this.myMelee.recentFakeHitObjects.Contains(agent.go) && this.myMelee.invItem.invItemName != "ChloroformHankie" && this.myMelee.invItem.invItemName != "StealingGlove")
					{
						hitObject.GetComponent<ObjectSprite>().Flash();
						this.MeleeHitEffect(hitObject);
					}
					this.myMelee.fakeHitAgent = true;
					this.myMelee.recentFakeHitObjects.Add(agent.go);
					this.myMelee.recentFakeHitObjectTimers.Add(0.15f);
					return;
				}
				else if (hitObject.CompareTag("MeleeHitbox"))
				{
					Agent agent2 = null;
					try
					{
						agent2 = hitObject.GetComponent<ObjectSprite>().agent;
					}
					catch
					{
						agent2 = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee.agent;
					}
					if (!this.HasLOSMelee(agent2))
					{
						return;
					}
					if (this.myMelee.agent == agent2)
					{
						return;
					}
					if (invItem.invItemName != "Fist" && agent2.inventory.equippedWeapon.invItemName == "Fist")
					{
						if (!this.myMelee.recentFakeHitObjects.Contains(agent2.go) && this.myMelee.invItem.invItemName != "ChloroformHankie" && this.myMelee.invItem.invItemName != "StealingGlove")
						{
							hitObject.GetComponent<ObjectSprite>().Flash();
							if (this.myMelee.hitParticlesTr != null && this.myMelee.meleeContainerTr != null)
							{
								this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.myMelee.hitParticlesTr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
							}
							this.MeleeHitEffect(hitObject);
						}
						this.myMelee.fakeHitAgent = true;
						this.myMelee.recentFakeHitObjects.Add(agent2.go);
						this.myMelee.recentFakeHitObjectTimers.Add(0.15f);
					}
				}
			}
			return;
		}
		ObjectReal objectReal;
		if (hitObject.name.Contains("ExtraSprite"))
		{
			objectReal = hitObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
		}
		else
		{
			objectReal = hitObject.GetComponent<ObjectSprite>().objectReal;
		}
		if (!this.HasLOSMelee(objectReal))
		{
			return;
		}
		if (!this.myMelee.recentFakeHitObjects.Contains(objectReal.go) && this.myMelee.invItem.invItemName != "ChloroformHankie" && this.myMelee.invItem.invItemName != "StealingGlove")
		{
			if (hitObject.GetComponent<ObjectSprite>().objectReal.damageAccumulates)
			{
				hitObject.GetComponent<ObjectSprite>().Flash();
			}
			if (this.myMelee.hitParticlesTr != null && this.myMelee.meleeContainerTr != null)
			{
				this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.myMelee.hitParticlesTr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
			}
			this.MeleeHitEffect(hitObject);
		}
		this.myMelee.recentFakeHitObjects.Add(objectReal.go);
		this.myMelee.recentFakeHitObjectTimers.Add(0.15f);
	}

	public void HitAftermath(GameObject hitObject, bool fromClient, Agent otherAgent, string meleeType)
	{
		if (!this.gc.serverPlayer && (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
		{
			this.myMelee.agent.objectMult.CmdMeleeHitAftermath(otherAgent.objectNetID, meleeType);
		}
		if (meleeType == "ChloroformHankie")
		{
			if (!otherAgent.statusEffects.hasStatusEffect("Invincible") && !otherAgent.inhuman && !otherAgent.mechEmpty && (otherAgent.isPlayer == 0 || this.gc.pvp) && !otherAgent.dead)
			{
				otherAgent.knockedOut = true;
				otherAgent.knockedOutLocal = true;
				if (this.gc.serverPlayer)
				{
					this.gc.tileInfo.DirtyWalls();
				}
				otherAgent.lastHitByAgent = this.myMelee.agent;
				otherAgent.justHitByAgent2 = this.myMelee.agent;
				otherAgent.healthBeforeKnockout = otherAgent.health;
				otherAgent.deathMethod = "Chloroform";
				otherAgent.deathKiller = this.myMelee.agent.agentName;
				if (this.gc.serverPlayer)
				{
					this.gc.audioHandler.Play(this.myMelee.agent, "ChloroformAgent");
				}
				if (this.gc.serverPlayer || otherAgent.localPlayer)
				{
					otherAgent.statusEffects.ChangeHealth(-200f);
				}
				this.gc.ScreenShake(0.25f, 160f, this.myMelee.agent.tr.position, this.myMelee.agent);
				this.gc.playerControl.Vibrate(this.myMelee.agent.isPlayer, 0.15f, 0.2f);
				this.gc.playerControl.Vibrate(otherAgent.isPlayer, 0.15f, 0.2f);
				if (this.myMelee.agent.localPlayer && !this.myMelee.agent.oma.superSpecialAbility && !this.myMelee.agent.statusEffects.hasTrait("NoChloroformCooldown"))
				{
					this.myMelee.agent.inventory.equippedSpecialAbility.invItemCount = 5;
					this.myMelee.agent.inventory.buffDisplay.specialAbilitySlot.MakeNotUsable();
				}
				if (this.gc.serverPlayer)
				{
					if (!otherAgent.zombified)
					{
						this.gc.EnforcerAlert(this.myMelee.agent, 0f, Vector2.zero, 0);
					}
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent = this.gc.agentList[i];
						if (Vector2.Distance(agent.tr.position, this.myMelee.agent.tr.position) < agent.LOSRange / this.myMelee.agent.hardToSeeFromDistance && agent != this.myMelee.agent && agent != otherAgent && !agent.zombified && !agent.ghost && !agent.oma.hidden && (!this.myMelee.agent.aboveTheLaw || !agent.enforcer || otherAgent.enforcer) && this.myMelee.agent.prisoner == agent.prisoner && !this.myMelee.agent.invisible && !otherAgent.noEnforcerAlert)
						{
							string rel = agent.relationships.GetRel(this.myMelee.agent);
							string rel2 = agent.relationships.GetRel(otherAgent);
							if (rel2 != "Hateful" && rel2 != "Annoyed")
							{
								if (rel == "Neutral" || rel == "Friendly")
								{
									if (agent.relationships.GetRelationship(this.myMelee.agent).hasLOS)
									{
										relStatus relCode = agent.relationships.GetRelCode(otherAgent);
										relStatus relCode2 = agent.relationships.GetRelCode(this.myMelee.agent);
										if ((relCode == relStatus.Aligned && relCode2 != relStatus.Aligned) || (relCode == relStatus.Loyal && relCode2 != relStatus.Aligned && relCode2 != relStatus.Loyal))
										{
											agent.sawBiteList.Add(otherAgent);
											agent.relationships.SetRelHate(this.myMelee.agent, 5);
										}
										else
										{
											agent.sawBiteList.Add(otherAgent);
											agent.relationships.SetStrikes(this.myMelee.agent, 2);
										}
									}
								}
								else if (rel == "Annoyed" && agent.relationships.GetRelationship(this.myMelee.agent).hasLOS)
								{
									agent.sawBiteList.Add(otherAgent);
									agent.relationships.SetRelHate(this.myMelee.agent, 5);
								}
							}
						}
					}
					return;
				}
			}
		}
		else if (meleeType == "StealingGlove")
		{
			otherAgent.agentHelperTr.localPosition = Vector3.zero;
			InvItem invItem = otherAgent.inventory.StealItem(this.myMelee.agent.isPlayer != 0, false);
			if ((this.myMelee.agent.isPlayer == 0 || otherAgent.isPlayer == 0 || this.gc.pvp) && !otherAgent.invisible && (this.gc.serverPlayer || otherAgent.localPlayer) && (this.myMelee.agent.isPlayer != 0 || !otherAgent.statusEffects.hasTrait("HonorAmongThieves")) && (this.myMelee.agent.isPlayer != 0 || !otherAgent.statusEffects.hasTrait("HonorAmongThieves2")))
			{
				if (invItem != null)
				{
					int num = invItem.invItemCount;
					if (invItem.invItemCount > 0 && otherAgent.isPlayer != 0 && invItem.weaponCode != weaponType.WeaponProjectile && invItem.weaponCode != weaponType.WeaponMelee && !invItem.isArmor && !invItem.isArmorHead)
					{
						num = Random.Range(1, invItem.invItemCount + 1);
					}
					if (!this.myMelee.agent.inventory.hasEmptySlotForItem(invItem) && this.gc.serverPlayer)
					{
						this.myMelee.agent.inventory.PlayerFullResponse(this.myMelee.agent);
					}
					else
					{
						if (!this.myMelee.agent.localPlayer && this.myMelee.agent.isPlayer != 0 && this.gc.serverPlayer)
						{
							this.myMelee.agent.objectMult.RpcMeleeHitAftermath(otherAgent.objectNetID, "StealingGloveClient");
						}
						else
						{
							this.gc.playerControl.Vibrate(this.myMelee.agent.isPlayer, 0.15f, 0.2f);
							this.gc.playerControl.Vibrate(otherAgent.isPlayer, 0.15f, 0.2f);
							this.myMelee.agent.inventory.PlayPickupSound(this.myMelee.agent, invItem);
							if (this.gc.percentChance(10))
							{
								this.myMelee.agent.SayDialogue("Yoink");
							}
							if (this.myMelee.agent.isPlayer == 0)
							{
								this.myMelee.agent.SetStealingFromAgent(otherAgent);
								if (this.myMelee.agent.relationships.GetRel(otherAgent) != "Hateful")
								{
									this.myMelee.agent.relationships.SetRel(otherAgent, "Hateful");
									this.myMelee.agent.relationships.AddRelHate(otherAgent, 5);
									if (otherAgent.isPlayer == 0 && otherAgent.movement.HasLOSAgent(this.myMelee.agent))
									{
										otherAgent.relationships.SetRel(this.myMelee.agent, "Hateful");
										otherAgent.relationships.AddRelHate(this.myMelee.agent, 5);
									}
								}
							}
						}
						this.myMelee.agent.inventory.DontPlayPickupSounds(true);
						if (invItem.isArmorHead && invItem.equipped)
						{
							otherAgent.inventory.UnequipArmorHead();
						}
						if (invItem.invItemName == "MayorHat" && otherAgent.isMayor)
						{
							this.gc.ending.SetMayorTurnover("StoleHat");
						}
						InvItem invItem2 = new InvItem();
						if (otherAgent.isPlayer == 0)
						{
							this.myMelee.agent.objectMult.TakeItemFromAgent(otherAgent, invItem.invItemName);
							this.myMelee.agent.inventory.AddItem(invItem);
							otherAgent.inventory.DestroyItem(invItem);
						}
						else
						{
							invItem2.invItemName = invItem.invItemName;
							invItem2.SetupDetails(false);
							invItem2.invItemCount = num;
							if (invItem.maxAmmo > invItem2.maxAmmo)
							{
								invItem2.maxAmmo = invItem.maxAmmo;
							}
							invItem2.contents.Clear();
							for (int j = 0; j < invItem.contents.Count; j++)
							{
								invItem2.contents.Add(invItem.contents[j]);
							}
							this.myMelee.agent.inventory.AddItem(invItem2).doSpill = true;
							otherAgent.inventory.SubtractFromItemCount(invItem, num);
						}
						this.myMelee.agent.inventory.DontPlayPickupSounds(false);
						if (otherAgent.isPlayer == 0)
						{
							otherAgent.didPickpocket = true;
						}
						if (otherAgent.relationships.GetRel(this.myMelee.agent) != "Aligned" && otherAgent.isPlayer == 0 && otherAgent.pickpocketedTimes < 3)
						{
							otherAgent.pickpocketedTimes++;
							this.gc.stats.AddToStat(this.myMelee.agent, "StoleItems", 1);
							this.myMelee.agent.skillPoints.AddPoints("PickpocketPoints");
						}
						if (otherAgent.isPlayer != 0 && otherAgent.localPlayer && (!this.gc.serverPlayer || this.myMelee.agent.isPlayer != 0) && this.gc.multiplayerMode)
						{
							otherAgent.objectMult.TakeItemFromPlayer(invItem, num, this.myMelee.agent);
						}
						else if (otherAgent.isPlayer == 0)
						{
							invItem.ShowPickingUpText(this.myMelee.agent);
						}
						else
						{
							invItem2.ShowPickingUpText(this.myMelee.agent);
						}
					}
				}
				else
				{
					if (otherAgent.isPlayer == 0)
					{
						otherAgent.didPickpocket = true;
					}
					otherAgent.inventory.MoneyCheck();
					this.myMelee.agent.gc.spawnerMain.SpawnStatusText(this.myMelee.agent, "ItemPickup", "Empty", "Item");
					if (this.myMelee.agent.isPlayer == 0)
					{
						this.myMelee.agent.SetStealingFromAgent(otherAgent);
						if (this.myMelee.agent.relationships.GetRel(otherAgent) != "Hateful")
						{
							this.myMelee.agent.relationships.SetRel(otherAgent, "Hateful");
							this.myMelee.agent.relationships.AddRelHate(otherAgent, 5);
							if (otherAgent.isPlayer == 0 && otherAgent.movement.HasLOSAgent(this.myMelee.agent))
							{
								otherAgent.relationships.SetRel(this.myMelee.agent, "Hateful");
								otherAgent.relationships.AddRelHate(this.myMelee.agent, 5);
							}
						}
						if (otherAgent.isPlayer != 0 && otherAgent.localPlayer && !this.gc.serverPlayer)
						{
							otherAgent.objectMult.CmdTakeItemFromPlayerFail(this.myMelee.agent.objectNetID);
						}
					}
				}
				if (this.myMelee.agent.isPlayer == 0)
				{
					this.myMelee.agent.SetFleeDontMakeNoise();
				}
				if (!this.myMelee.agent.oma.superSpecialAbility && !this.myMelee.agent.statusEffects.hasTrait("AgentsDontSeePickpocket"))
				{
					this.gc.EnforcerAlert(this.myMelee.agent, 0f, Vector2.zero, 0);
					if (this.myMelee.agent.relationships.HurtFriendCheck(otherAgent, false))
					{
						this.gc.spawnerMain.SpawnNoise(this.myMelee.agent.tr.position, 0f, null, null, this.myMelee.agent);
						return;
					}
				}
			}
		}
		else if (meleeType == "StealingGloveClient")
		{
			this.gc.audioHandler.Play(this.myMelee.agent, "SelectItem");
			this.gc.playerControl.Vibrate(this.myMelee.agent.isPlayer, 0.15f, 0.2f);
			this.gc.playerControl.Vibrate(otherAgent.isPlayer, 0.15f, 0.2f);
			if (this.gc.percentChance(10))
			{
				this.myMelee.agent.SayDialogue("Yoink");
				return;
			}
		}
		else
		{
			if (meleeType == "ChloroformHankieFail")
			{
				this.gc.tileInfo.DirtyWalls();
				if (otherAgent.pathing != 0)
				{
					otherAgent.finalDestPosition = this.myMelee.agent.tr.position;
					otherAgent.finalDestObject = this.myMelee.agent;
				}
				otherAgent.movement.RotateToPosition(this.myMelee.agent.curPosLateUpdate);
				otherAgent.relationships.SetRel(this.myMelee.agent, "Hateful");
				otherAgent.relationships.AddRelHate(this.myMelee.agent, 5);
				return;
			}
			if (meleeType == "StealingGloveFail")
			{
				this.gc.tileInfo.DirtyWalls();
				if (otherAgent.pathing != 0)
				{
					otherAgent.finalDestPosition = this.myMelee.agent.tr.position;
					otherAgent.finalDestObject = this.myMelee.agent;
				}
				this.gc.spawnerMain.SpawnNoise(this.myMelee.agent.tr.position, 0.8f, null, null, this.myMelee.agent);
				otherAgent.movement.RotateToPosition(this.myMelee.agent.curPosLateUpdate);
				otherAgent.relationships.SetRel(this.myMelee.agent, "Hateful");
				otherAgent.relationships.AddRelHate(this.myMelee.agent, 5);
			}
		}
	}

	public bool ObjectListContains(GameObject hitObject)
	{
		bool flag = false;
		try
		{
			if (hitObject.CompareTag("MeleeHitbox"))
			{
				hitObject = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.gameObject;
			}
		}
		catch
		{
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
		InvItem invItem = null;
		try
		{
			invItem = this.myMelee.agent.inventory.equippedWeapon;
			if (this.myMelee.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
			{
				invItem = this.myMelee.agent.inventory.fist;
			}
		}
		catch
		{
		}
		if ((!this.ObjectListContains(hitObject) && this.myMelee.canDamage && this.canHitMore) || fromClient)
		{
			if (this.gc.multiplayerMode && this.gc.serverPlayer && !this.myMelee.agent.localPlayer && !fromClient && this.myMelee.agent.isPlayer != 0)
			{
				bool flag = true;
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
					if (objectReal.objectName == "Window")
					{
						Window window = (Window)objectReal;
						if (window.FindDamage(this.myMelee, false, true, fromClient) >= 30)
						{
							this.justHitWindow = true;
						}
						else
						{
							if (window.hitWindowOnce)
							{
								return;
							}
							this.justHitWindow = true;
						}
					}
					if (!objectReal.objectSprite.meshRenderer.enabled || !objectReal.notRealObject || !objectReal.OnFloor || !objectReal.meleeCanPass || !objectReal.tempNoMeleeHits)
					{
						return;
					}
				}
				if (!hitObject.CompareTag("ObjectRealSprite") && !hitObject.CompareTag("AgentSprite") && !hitObject.CompareTag("ItemImage") && !hitObject.CompareTag("Wall"))
				{
					flag = false;
				}
				else if (hitObject.CompareTag("AgentSprite"))
				{
					Agent agent = hitObject.GetComponent<ObjectSprite>().agent;
					if (agent == this.myMelee.agent)
					{
						flag = false;
					}
					if (agent.localPlayer && this.myMelee.agent.isPlayer > 0 && !this.myMelee.agent.localPlayer)
					{
						flag = false;
					}
				}
				if (flag)
				{
					this.FakeHit(hitObject);
					return;
				}
			}
			if (hitObject.CompareTag("MeleeHitbox"))
			{
				if (this.myMelee.agent.statusEffects.hasTrait("BlocksSometimesHit2"))
				{
					if (this.gc.percentChance(60))
					{
						hitObject = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee.agent.agentHitboxScript.go;
					}
				}
				else if (this.myMelee.agent.statusEffects.hasTrait("BlocksSometimesHit"))
				{
					if (this.gc.percentChance(30))
					{
						hitObject = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee.agent.agentHitboxScript.go;
					}
				}
				else
				{
					Agent agent2 = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee.agent;
					if (agent2.statusEffects.hasTrait("BlocksSometimesHit2"))
					{
						if (this.gc.percentChance(60))
						{
							hitObject = this.myMelee.agent.agentHitboxScript.go;
						}
					}
					else if (agent2.statusEffects.hasTrait("BlocksSometimesHit") && this.gc.percentChance(30))
					{
						hitObject = this.myMelee.agent.agentHitboxScript.go;
					}
				}
			}
			if (hitObject.CompareTag("ObjectRealSprite") && !this.myMelee.invItem.meleeNoHit)
			{
				ObjectReal objectReal2;
				if (hitObject.name.Contains("ExtraSprite"))
				{
					objectReal2 = hitObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal2 = hitObject.GetComponent<ObjectSprite>().objectReal;
				}
				if (objectReal2.extraSprites.Count > 0)
				{
					for (int i = 0; i < objectReal2.extraSprites.Count; i++)
					{
						this.objectList.Add(objectReal2.extraSprites[i].gameObject);
					}
				}
				else
				{
					this.objectList.Add(hitObject);
				}
				if (!this.gc.serverPlayer && !this.myMelee.agent.localPlayer && this.myMelee.agent.mindControlAgent != this.gc.playerAgent && objectReal2.objectSprite.meshRenderer.enabled && !objectReal2.notRealObject && !objectReal2.OnFloor && !objectReal2.meleeCanPass && !objectReal2.tempNoMeleeHits)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (this.HasLOSMelee(objectReal2) && objectReal2.objectMeshRenderer.enabled)
				{
					bool flag2 = false;
					if (this.myMelee.agent.statusEffects.hasTrait("HitObjectsNoNoise"))
					{
						flag2 = true;
					}
					if (objectReal2.objectName == "Window")
					{
						if (objectReal2.FindDamage(this.myMelee, false, true, fromClient) >= 30)
						{
							this.justHitWindow = true;
						}
						if (flag2)
						{
							Window component = objectReal2.GetComponent<Window>();
							component.StartCoroutine(component.TempNoNoise());
						}
					}
					if (!objectReal2.notRealObject && !objectReal2.OnFloor && (!objectReal2.meleeCanPass || this.justHitWindow) && !objectReal2.tempNoMeleeHits)
					{
						objectReal2.Damage(this.myMelee, fromClient);
						if (!objectReal2.noDamageNoise && !this.myMelee.successfullySleepKilled && !flag2)
						{
							this.gc.spawnerMain.SpawnNoise(objectReal2.FindDamageNoisePos(objectReal2.tr.position), (float)objectReal2.noiseHitVol, null, null, this.myMelee.agent);
						}
						if (this.myMelee.agent != null && this.gc.serverPlayer)
						{
							this.gc.OwnCheck(this.myMelee.agent, hitObject, "Normal", 1);
						}
						if (this.justHitWindow)
						{
							this.justHitWindow = false;
						}
						if (this.myMelee.hitParticlesTr != null && this.myMelee.meleeContainerTr != null)
						{
							this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.myMelee.hitParticlesTr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
						}
						if (objectReal2.destroying || objectReal2.justDamaged)
						{
							if (this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer && !objectReal2.noDestroyEffects)
							{
								this.gc.ScreenShake(0.2f, 80f, this.myMelee.agent.tr.position, this.myMelee.agent);
								this.gc.FreezeFrames(1);
							}
						}
						else if (this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer)
						{
							this.gc.ScreenShake(0.1f, 80f, this.myMelee.agent.tr.position, this.myMelee.agent);
							this.gc.FreezeFrames(0);
						}
						this.gc.alienFX.HitObject(this.myMelee.agent);
						this.MeleeHitEffect(hitObject);
						this.gc.playerControl.Vibrate(this.myMelee.agent.isPlayer, Mathf.Clamp((float)objectReal2.damagedAmount / 100f + 0.05f, 0f, 0.25f), Mathf.Clamp((float)objectReal2.damagedAmount / 132f + 0.05f, 0f, 0.2f));
						if (!this.gc.serverPlayer && (this.myMelee.agent.isPlayer > 0 || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
						{
							if (this.myMelee.agent.isPlayer != 0)
							{
								this.myMelee.agent.objectMult.CmdMeleeHitObjectReal(objectReal2.objectNetID);
								return;
							}
							this.gc.playerAgent.objectMult.CmdMeleeHitObjectRealNPC(this.myMelee.agent.objectNetID, objectReal2.objectNetID);
							return;
						}
						else if (this.gc.serverPlayer && this.gc.multiplayerMode)
						{
							this.myMelee.agent.objectMult.RpcMeleeHitObjectFake(objectReal2.objectNetID);
							return;
						}
					}
				}
			}
			else if (hitObject.CompareTag("AgentSprite"))
			{
				this.objectList.Add(hitObject);
				Agent agent3 = hitObject.GetComponent<ObjectSprite>().agent;
				if (this.gc.multiplayerMode)
				{
					if (this.gc.serverPlayer && this.myMelee.agent.localPlayer && agent3.isPlayer > 0 && !agent3.localPlayer)
					{
						this.FakeHit(hitObject);
						return;
					}
					if (this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && agent3.isPlayer > 0 && !agent3.localPlayer)
					{
						this.FakeHit(hitObject);
						return;
					}
					if (this.gc.multiplayerMode && this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && agent3.isPlayer == 0 && this.myMelee.agent.mindControlAgent != null && this.myMelee.agent.mindControlAgent != this.gc.playerAgent && !agent3.dead)
					{
						this.FakeHit(hitObject);
						return;
					}
					if (this.gc.multiplayerMode && this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && agent3.isPlayer == 0 && agent3.mindControlAgent != null && agent3.mindControlAgent != this.gc.playerAgent && !agent3.dead)
					{
						this.FakeHit(hitObject);
						return;
					}
					if (!this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && !agent3.localPlayer && this.myMelee.agent != agent3 && ((this.myMelee.agent.mindControlAgent != this.gc.playerAgent && agent3.mindControlAgent != this.gc.playerAgent) || agent3.dead))
					{
						this.FakeHit(hitObject);
						return;
					}
					if (!this.gc.serverPlayer && this.myMelee.agent.isPlayer > 0 && !this.myMelee.agent.localPlayer && !agent3.localPlayer)
					{
						this.FakeHit(hitObject);
						return;
					}
					if (!this.gc.serverPlayer && (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent) && agent3.isPlayer > 0 && !agent3.localPlayer)
					{
						this.FakeHit(hitObject);
						return;
					}
					if (!this.gc.serverPlayer && this.myMelee.agent.isPlayer != 0 && !this.myMelee.agent.localPlayer && agent3.isPlayer != 0 && !agent3.localPlayer)
					{
						this.FakeHit(hitObject);
						return;
					}
				}
				if (this.myMelee.agent != agent3 && !agent3.ghost && !agent3.fellInHole && !this.gc.cinematic && this.HasLOSMelee(agent3))
				{
					this.objectList.Add(agent3.melee.meleeHitbox.gameObject);
					if (this.myMelee.invItem.meleeNoHit && !agent3.dead)
					{
						Relationship relationship = agent3.relationships.GetRelationship(this.myMelee.agent);
						if (!agent3.movement.HasLOSObjectBehind(this.myMelee.agent) || agent3.sleeping || this.myMelee.agent.isPlayer == 0 || this.myMelee.agent.invisible || (this.myMelee.invItem.invItemName == "StealingGlove" && this.myMelee.agent.oma.superSpecialAbility))
						{
							this.canHitMore = false;
							if (this.myMelee.invItem.invItemName == "ChloroformHankie")
							{
								if (!fromClient)
								{
									this.HitAftermath(hitObject, fromClient, agent3, this.myMelee.invItem.invItemName);
								}
							}
							else if (this.myMelee.invItem.invItemName == "StealingGlove")
							{
								if (this.myMelee.agent.oma.superSpecialAbility)
								{
									this.HitAftermath(hitObject, fromClient, agent3, this.myMelee.invItem.invItemName);
								}
								else if (this.myMelee.agent.movement.HasLOSObject(agent3, "360", false, true))
								{
									agent3.agentHelperTr.localPosition = new Vector3(-0.64f, 0f, 0f);
									if ((!this.gc.tileInfo.IsOverlapping(agent3.agentHelperTr.position, "Wall") || agent3.sleeping) && !fromClient)
									{
										this.HitAftermath(hitObject, fromClient, agent3, this.myMelee.invItem.invItemName);
									}
								}
							}
						}
						else
						{
							if (this.myMelee.invItem.invItemName == "StealingGlove" && relationship.relType != "Aligned" && relationship.relType != "Submissive" && this.myMelee.agent.movement.HasLOSObject(agent3, "360", false, true) && !fromClient)
							{
								this.HitAftermath(hitObject, fromClient, agent3, "StealingGloveFail");
							}
							if (this.gc.serverPlayer)
							{
								this.gc.spawnerMain.SpawnNoise(this.myMelee.agent.tr.position, 0f, null, null, this.myMelee.agent);
							}
						}
						if ((this.myMelee.invItem.invItemName == "ChloroformHankie" || this.myMelee.invItem.invItemName == "Handcuffs") && relationship.relType != "Aligned" && relationship.relType != "Submissive" && !fromClient)
						{
							this.HitAftermath(hitObject, fromClient, agent3, "ChloroformHankieFail");
						}
					}
					bool flag3 = !this.myMelee.invItem.meleeNoHit && this.myMelee.agent.DontHitAlignedCheck(agent3);
					if (flag3)
					{
						agent3.melee.meleeHitbox.objectList.Add(base.gameObject);
						agent3.melee.meleeHitbox.objectList.Add(this.myMelee.agent.sprTr.gameObject);
						if (this.myMelee.agent.zombified && agent3.isPlayer == 0 && !agent3.oma.bodyGuarded)
						{
							agent3.zombieWhenDead = true;
						}
						if (agent3.isPlayer == 0 && this.myMelee.agent.isPlayer != 0 && !agent3.dead && agent3.agentName != "Zombie" && !agent3.inhuman && !agent3.mechEmpty && !agent3.mechFilled && this.myMelee.agent.localPlayer && !agent3.statusEffects.hasStatusEffect("Invincible"))
						{
							if (this.myMelee.agent.statusEffects.hasTrait("FleshFeast2"))
							{
								this.myMelee.agent.statusEffects.ChangeHealth(6f);
							}
							else if (this.myMelee.agent.statusEffects.hasTrait("FleshFeast"))
							{
								this.myMelee.agent.statusEffects.ChangeHealth(3f);
							}
						}
						if (this.gc.serverPlayer || agent3.health > 0f || agent3.dead)
						{
							agent3.Damage(this.myMelee, fromClient);
						}
						this.myMelee.agent.relationships.FollowerAlert(agent3);
						if (agent3.statusEffects.hasTrait("AttacksDamageAttacker2") && !this.myMelee.agent.ghost)
						{
							int num = agent3.DetermineLuck(20, "AttacksDamageAttacker", true);
							if (this.gc.percentChance(num))
							{
								this.myMelee.agent.lastHitByAgent = agent3;
								this.myMelee.agent.justHitByAgent2 = agent3;
								this.myMelee.agent.lastHitByAgent = agent3;
								this.myMelee.agent.deathMethod = "AttacksDamageAttacker";
								this.myMelee.agent.deathKiller = agent3.agentName;
								this.myMelee.agent.statusEffects.ChangeHealth(-10f);
							}
						}
						else if (agent3.statusEffects.hasTrait("AttacksDamageAttacker") && !this.myMelee.agent.ghost)
						{
							int num2 = agent3.DetermineLuck(20, "AttacksDamageAttacker", true);
							if (this.gc.percentChance(num2))
							{
								this.myMelee.agent.lastHitByAgent = agent3;
								this.myMelee.agent.justHitByAgent2 = agent3;
								this.myMelee.agent.lastHitByAgent = agent3;
								this.myMelee.agent.deathMethod = "AttacksDamageAttacker";
								this.myMelee.agent.deathKiller = agent3.agentName;
								this.myMelee.agent.statusEffects.ChangeHealth(-5f);
							}
						}
						if (agent3.justDied && this.myMelee.agent.isPlayer > 0 && !this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionCinematic && this.gc.percentChance(25))
						{
							if (this.gc.challenges.Contains("LowHealth"))
							{
								if (this.gc.percentChance(50))
								{
									this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.1f, 0.13f));
								}
							}
							else
							{
								this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.1f, 0.13f));
							}
						}
						float num3 = 0f;
						if (this.myMelee.successfullySleepKilled || this.myMelee.successfullyBackstabbed)
						{
							num3 = 0f;
						}
						else if ((!agent3.dead || agent3.justDied) && !agent3.disappeared)
						{
							num3 = (float)Mathf.Clamp(agent3.damagedAmount * 20, 80, 9999);
						}
						else if (!agent3.disappeared)
						{
							num3 = 80f;
						}
						if (this.myMelee.agent.statusEffects.hasTrait("CauseBiggerKnockback"))
						{
							num3 *= 2f;
						}
						if (!this.gc.serverPlayer && (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
						{
							this.myMelee.agent.objectMultPlayfield.TempDisableNetworkTransform(agent3);
						}
						Vector3 position = agent3.tr.position;
						Vector2 velocity = agent3.rb.velocity;
						if (this.gc.multiplayerLogs)
						{
							string[] array = new string[10];
							array[0] = "CC-KNOCKBACK-A: ";
							int num4 = 1;
							Agent agent4 = this.myMelee.agent;
							array[num4] = ((agent4 != null) ? agent4.ToString() : null);
							array[2] = " - ";
							int num5 = 3;
							Agent agent5 = agent3;
							array[num5] = ((agent5 != null) ? agent5.ToString() : null);
							array[4] = " - ";
							array[5] = agent3.disappeared.ToString();
							array[6] = " - ";
							array[7] = fromClient.ToString();
							array[8] = " - ";
							array[9] = num3.ToString();
							Debug.LogError(string.Concat(array));
						}
						if (!agent3.disappeared && !fromClient)
						{
							agent3.movement.KnockBackBullet(this.myMelee.meleeContainerTr.gameObject, num3, true, this.myMelee.agent);
						}
						bool flag4 = false;
						if (agent3.hasEmployer && agent3.employer.statusEffects.hasSpecialAbility("ProtectiveShell") && agent3.employer.objectMult.chargingSpecialLunge)
						{
							flag4 = true;
						}
						if (agent3.statusEffects.hasSpecialAbility("ProtectiveShell") && agent3.objectMult.chargingSpecialLunge)
						{
							flag4 = true;
						}
						if (flag4)
						{
							bool flag5 = true;
							if (this.gc.multiplayerMode && this.gc.serverPlayer)
							{
								if (agent3.isPlayer != 0 && !agent3.localPlayer && this.myMelee.agent.isPlayer == 0)
								{
									flag5 = false;
								}
								if (this.myMelee.agent.isPlayer != 0 && !this.myMelee.agent.localPlayer && agent3.isPlayer == 0)
								{
									flag5 = false;
								}
							}
							if (flag5)
							{
								this.myMelee.agent.movement.KnockBackBullet(agent3.gameObject, 240f, true, agent3);
								if (this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && invItem.invItemName != "Fist" && !agent3.warZoneAgent)
								{
									int num6 = agent3.DetermineLuck(15, "ChanceToKnockWeapons", true);
									if (this.gc.percentChance(num6))
									{
										InvItem invItem2 = this.myMelee.agent.inventory.FindItem(invItem.invItemName);
										this.myMelee.agent.inventory.DestroyItem(invItem2);
										this.gc.spawnerMain.SpillItem(this.tr.position, invItem2);
										this.gc.spawnerMain.SpawnStatusText(this.myMelee.agent, "OutOfAmmo", invItem2.invItemName, "Item");
										if (!this.gc.serverPlayer && (this.myMelee.agent.isPlayer != 0 || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
										{
											this.myMelee.agent.objectMultPlayfield.SpawnStatusText("OutOfAmmo", invItem2.invItemName, "Item", this.myMelee.agent.objectNetID, "", "");
										}
										this.myMelee.agent.statusEffects.CreateBuffText("DroppedWeapon", this.myMelee.agent.objectNetID);
										this.myMelee.agent.dontPickUpWeapons = true;
									}
								}
							}
						}
						if (!this.gc.serverPlayer && (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
						{
							Quaternion localRotation = this.myMelee.meleeHelperTr.localRotation;
							this.myMelee.meleeHelperTr.rotation = this.myMelee.meleeContainerTr.rotation;
							this.myMelee.meleeHelperTr.position = this.myMelee.meleeContainerTr.position;
							this.myMelee.meleeHelperTr.localPosition = new Vector3(this.myMelee.meleeHelperTr.localPosition.x, this.myMelee.meleeHelperTr.localPosition.y + 10f, this.myMelee.meleeHelperTr.localPosition.z);
							Vector3 position2 = this.myMelee.meleeHelperTr.position;
							this.myMelee.meleeHelperTr.localPosition = Vector3.zero;
							this.myMelee.meleeHelperTr.localRotation = localRotation;
							if (!this.myMelee.agent.testingNewClientLerps)
							{
								if (this.myMelee.agent.isPlayer != 0)
								{
									this.myMelee.agent.objectMult.CmdMeleeHitAgent(agent3.objectNetID, position2, (int)num3, position, agent3.rb.velocity);
								}
								else
								{
									this.gc.playerAgent.objectMult.CmdMeleeHitAgentNPC(this.myMelee.agent.objectNetID, agent3.objectNetID, position2, (int)num3, position, agent3.rb.velocity);
								}
							}
						}
						else if (this.gc.multiplayerMode && this.gc.serverPlayer)
						{
							this.myMelee.agent.objectMult.RpcMeleeHitObjectFake(agent3.objectNetID);
						}
						if ((this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer) || (agent3.isPlayer > 0 && agent3.localPlayer))
						{
							if (agent3.justDied)
							{
								this.gc.ScreenShake(0.25f, (float)Mathf.Clamp(15 * agent3.damagedAmount, 160, 500), Vector2.zero, this.myMelee.agent);
							}
							else
							{
								this.gc.ScreenShake(0.2f, (float)Mathf.Clamp(15 * agent3.damagedAmount, 0, 500), Vector2.zero, this.myMelee.agent);
							}
						}
						this.gc.alienFX.PlayerHitEnemy(this.myMelee.agent);
						this.myMelee.agent.combat.meleeJustHitCooldown = this.myMelee.agent.combat.meleeJustHitTimeStart;
						this.myMelee.agent.combat.meleeJustHitCloseCooldown = this.myMelee.agent.combat.meleeJustHitCloseTimeStart;
						if (this.gc.serverPlayer)
						{
							if (this.myMelee.successfullyBackstabbed)
							{
								this.gc.spawnerMain.SpawnNoise(this.tr.position, 0.7f, null, null, this.myMelee.agent);
							}
							else if (!this.myMelee.successfullySleepKilled)
							{
								this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, null, null, this.myMelee.agent);
							}
						}
						this.MeleeHitEffect(hitObject);
						this.gc.playerControl.Vibrate(this.myMelee.agent.isPlayer, Mathf.Clamp((float)agent3.damagedAmount / 100f + 0.05f, 0f, 0.25f), Mathf.Clamp((float)agent3.damagedAmount / 132f + 0.05f, 0f, 0.2f));
						if (this.gc.levelType == "Tutorial")
						{
							this.gc.tutorial.MeleeTarget(agent3);
							return;
						}
					}
				}
			}
			else if (hitObject.CompareTag("ItemImage"))
			{
				this.objectList.Add(hitObject);
				Item component2 = hitObject.transform.parent.GetComponent<Item>();
				if (!this.gc.serverPlayer && !this.myMelee.agent.localPlayer && this.myMelee.agent.mindControlAgent != this.gc.playerAgent)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (!component2.justSpilled && !this.myMelee.invItem.meleeNoHit && component2.itemObject == null && this.HasLOSMelee(component2))
				{
					if (!this.gc.serverPlayer && (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
					{
						this.myMelee.agent.objectMultPlayfield.TempDisableNetworkTransform(component2);
					}
					Vector3 position3 = component2.tr.position;
					if (!fromClient)
					{
						component2.movement.KnockBackBullet(this.myMelee.meleeContainerTr.gameObject, 250f, true, this.myMelee.agent);
					}
					component2.Damage(this.myMelee, fromClient);
					if (component2.invItem.reactOnTouch)
					{
						component2.TouchMe(this.myMelee.agent, "MeleeHitbox");
					}
					component2.thrower = this.myMelee.agent;
					if (component2.go.activeSelf)
					{
						component2.StartCoroutine(component2.HitCauserCoroutine(this.myMelee.agent));
					}
					if (this.gc.serverPlayer && !this.myMelee.successfullySleepKilled && !this.myMelee.agent.statusEffects.hasTrait("HitObjectsNoNoise"))
					{
						this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, null, null, this.myMelee.agent);
					}
					if (component2.startingOwner != 0 && this.gc.serverPlayer && !this.myMelee.agent.statusEffects.hasTrait("NoStealPenalty"))
					{
						this.gc.OwnCheck(this.myMelee.agent, hitObject.transform.parent.gameObject, "Normal", 1);
					}
					Physics2D.IgnoreCollision(component2.myCollider2D, this.myMelee.agent.myCollider2D, true);
					Physics2D.IgnoreCollision(component2.myCollider2D, this.myMelee.agent.agentItemCollider, true);
					this.MeleeHitEffect(hitObject);
					this.gc.playerControl.Vibrate(this.myMelee.agent.isPlayer, Mathf.Clamp((float)this.myMelee.invItem.meleeDamage / 100f + 0.05f, 0f, 0.25f), Mathf.Clamp((float)this.myMelee.invItem.meleeDamage / 132f + 0.05f, 0f, 0.2f));
					if (!this.gc.serverPlayer && (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
					{
						Quaternion localRotation2 = this.myMelee.meleeHelperTr.localRotation;
						this.myMelee.meleeHelperTr.rotation = this.myMelee.meleeContainerTr.rotation;
						this.myMelee.meleeHelperTr.position = this.myMelee.meleeContainerTr.position;
						this.myMelee.meleeHelperTr.localPosition = new Vector3(this.myMelee.meleeHelperTr.localPosition.x, this.myMelee.meleeHelperTr.localPosition.y + 10f, this.myMelee.meleeHelperTr.localPosition.z);
						Vector3 position4 = this.myMelee.meleeHelperTr.position;
						this.myMelee.meleeHelperTr.localPosition = Vector3.zero;
						this.myMelee.meleeHelperTr.localRotation = localRotation2;
						if (this.myMelee.agent.isPlayer != 0)
						{
							this.myMelee.agent.objectMult.CmdMeleeHitItem(component2.objectNetID, position4, 250, position3, component2.rb.velocity);
							return;
						}
						this.gc.playerAgent.objectMult.CmdMeleeHitItemNPC(this.myMelee.agent.objectNetID, component2.objectNetID, position4, 250, position3, component2.rb.velocity);
						return;
					}
					else if (this.gc.multiplayerMode)
					{
						bool serverPlayer = this.gc.serverPlayer;
						return;
					}
				}
			}
			else if (hitObject.CompareTag("MeleeHitbox"))
			{
				Melee melee = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee;
				this.objectList.Add(melee.meleeHitbox.gameObject);
				if (this.myMelee.invItem.invItemName == "StealingGlove" || this.myMelee.invItem.invItemName == "ChloroformHankie")
				{
					return;
				}
				if (melee.invItem.invItemName == "StealingGlove" || melee.invItem.invItemName == "ChloroformHankie")
				{
					return;
				}
				Agent agent6 = hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee.agent;
				if (this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && agent6.isPlayer > 0 && !agent6.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && !agent6.localPlayer && this.myMelee.agent != agent6 && ((agent6.mindControlAgent != this.gc.playerAgent && this.myMelee.agent.mindControlAgent != this.gc.playerAgent) || agent6.dead))
				{
					return;
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && agent6.isPlayer == 0 && this.myMelee.agent.mindControlAgent != null && this.myMelee.agent.mindControlAgent != this.gc.playerAgent && !agent6.dead)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && agent6.isPlayer == 0 && agent6.mindControlAgent != null && agent6.mindControlAgent != this.gc.playerAgent && !agent6.dead)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (!this.gc.serverPlayer && this.myMelee.agent.isPlayer > 0 && !this.myMelee.agent.localPlayer && !agent6.localPlayer)
				{
					return;
				}
				if (!this.myMelee.agent.DontHitAlignedCheck(agent6))
				{
					return;
				}
				if (this.myMelee.agent != agent6 && this.myMelee.agent.agentSpriteTransform.localScale.x != 3f && agent6.agentSpriteTransform.localScale.x != 3f && this.myMelee.agent.agentSpriteTransform.localScale.x > 0.34f && agent6.agentSpriteTransform.localScale.x > 0.34f && !this.myMelee.invItem.meleeNoHit && this.HasLOSMelee(melee.agent))
				{
					melee.meleeHitbox.objectList.Add(base.gameObject);
					this.objectList.Add(agent6.sprTr.gameObject);
					melee.meleeHitbox.objectList.Add(this.myMelee.agent.sprTr.gameObject);
					int num7 = this.myMelee.agent.FindDamageTestOnly(hitObject.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee);
					int num8 = agent6.FindDamageTestOnly(this.myMelee);
					int num9 = 0;
					int num10;
					if (melee.specialLunge)
					{
						num10 = Mathf.Clamp(300, 100, 200);
					}
					else
					{
						num10 = Mathf.Clamp(num7 * 10, 100, 200);
					}
					if (this.myMelee.specialLunge && !fromClient)
					{
						num9 = Mathf.Clamp(300, 100, 200);
					}
					else if (!fromClient)
					{
						num9 = Mathf.Clamp(num8 * 10, 100, 200);
					}
					Agent agent7 = null;
					Agent agent8 = null;
					if (!this.gc.serverPlayer)
					{
						if (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent)
						{
							agent7 = this.myMelee.agent;
							agent8 = agent6;
						}
						else if (agent6.localPlayer || agent6.mindControlAgent == this.gc.playerAgent)
						{
							agent7 = agent6;
							agent8 = this.myMelee.agent;
						}
						if (agent7 != null)
						{
							agent7.objectMultPlayfield.TempDisableNetworkTransform(agent8);
						}
					}
					Vector3 position5 = agent6.tr.position;
					bool flag6 = true;
					if (this.gc.multiplayerMode && this.gc.serverPlayer)
					{
						if (agent6.isPlayer != 0 && !agent6.localPlayer && this.myMelee.agent.isPlayer == 0)
						{
							flag6 = false;
						}
						if (this.myMelee.agent.isPlayer != 0 && !this.myMelee.agent.localPlayer && agent6.isPlayer == 0)
						{
							flag6 = false;
						}
					}
					if (flag6)
					{
						this.myMelee.agent.movement.KnockBackBullet(melee.meleeContainerTr.gameObject, (float)num10, true, melee.agent);
						if (!fromClient)
						{
							agent6.movement.KnockBackBullet(this.myMelee.meleeContainerTr.gameObject, (float)num9, true, this.myMelee.agent);
						}
					}
					if (!this.gc.serverPlayer && agent7 != null)
					{
						Quaternion localRotation3 = agent7.melee.meleeHelperTr.localRotation;
						agent7.melee.meleeHelperTr.rotation = agent7.melee.meleeContainerTr.rotation;
						agent7.melee.meleeHelperTr.position = agent7.melee.meleeContainerTr.position;
						agent7.melee.meleeHelperTr.localPosition = new Vector3(agent7.melee.meleeHelperTr.localPosition.x, agent7.melee.meleeHelperTr.localPosition.y + 10f, agent7.melee.meleeHelperTr.localPosition.z);
						Vector3 position6 = agent7.melee.meleeHelperTr.position;
						string text = "MeleeHitMelee KnockToPosition: ";
						Vector3 vector = position6;
						string text2 = vector.ToString();
						string text3 = " - ";
						vector = position5;
						Debug.Log(text + text2 + text3 + vector.ToString());
						agent7.melee.meleeHelperTr.localPosition = Vector3.zero;
						agent7.melee.meleeHelperTr.localRotation = localRotation3;
						if (agent7.isPlayer != 0)
						{
							agent7.objectMult.CmdMeleeHitMelee(agent8.objectNetID, position6, num10, position5, agent8.rb.velocity);
						}
						else
						{
							this.gc.playerAgent.objectMult.CmdMeleeHitMeleeNPC(agent7.objectNetID, agent8.objectNetID, position6, num10, position5, agent8.rb.velocity);
						}
					}
					else if (this.gc.multiplayerMode && this.gc.serverPlayer)
					{
						this.myMelee.agent.objectMult.RpcMeleeHitObjectFake(agent6.objectNetID);
					}
					if (!this.myMelee.agent.ghost && !agent6.ghost)
					{
						if (invItem.invItemName != "Fist" && agent6.inventory.equippedWeapon.invItemName == "Fist")
						{
							agent6.lastHitByAgent = this.myMelee.agent;
							agent6.justHitByAgent2 = this.myMelee.agent;
							agent6.lastHitByAgent = this.myMelee.agent;
							agent6.deathMethodItem = invItem.invItemName;
							agent6.deathMethodObject = invItem.invItemName;
							agent6.deathMethod = invItem.invItemName;
							agent6.deathKiller = this.myMelee.agent.agentName;
							if (!this.gc.serverPlayer || this.myMelee.agent.localPlayer || this.myMelee.agent.isPlayer == 0)
							{
								if (this.myMelee.agent.zombified && agent6.isPlayer == 0 && !agent6.oma.bodyGuarded)
								{
									agent6.zombieWhenDead = true;
								}
								agent6.statusEffects.ChangeHealth(-1f);
							}
						}
						else if (invItem.invItemName == "Fist" && agent6.inventory.equippedWeapon.invItemName != "Fist")
						{
							this.myMelee.agent.lastHitByAgent = agent6;
							this.myMelee.agent.justHitByAgent2 = agent6;
							this.myMelee.agent.lastHitByAgent = agent6;
							agent6.deathMethodItem = invItem.invItemName;
							agent6.deathMethodObject = invItem.invItemName;
							this.myMelee.agent.deathMethod = agent6.inventory.equippedWeapon.invItemName;
							this.myMelee.agent.deathKiller = agent6.agentName;
							if (!this.gc.serverPlayer || this.myMelee.agent.localPlayer || this.myMelee.agent.isPlayer == 0)
							{
								if (agent6.zombified && this.myMelee.agent.isPlayer == 0 && !this.myMelee.agent.oma.bodyGuarded)
								{
									this.myMelee.agent.zombieWhenDead = true;
								}
								this.myMelee.agent.statusEffects.ChangeHealth(-1f);
							}
						}
					}
					this.myMelee.agent.inventory.DepleteMelee(5);
					agent6.inventory.DepleteMelee(5);
					this.MeleeHitEffect(hitObject);
					if ((this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer) || (melee.agent.isPlayer > 0 && melee.agent.localPlayer))
					{
						this.gc.ScreenShake(0.2f, 80f, this.myMelee.agent.tr.position, this.myMelee.agent);
						this.gc.FreezeFrames(1);
					}
					this.gc.alienFX.BlockAttack(this.myMelee.agent);
					this.gc.alienFX.BlockAttack(melee.agent);
					if (!this.myMelee.agent.killerRobot && !melee.agent.killerRobot)
					{
						this.gc.EnforcerAlertAttack(this.myMelee.agent, melee.agent, 7.4f);
						this.gc.EnforcerAlertAttack(melee.agent, this.myMelee.agent, 7.4f);
					}
					this.gc.playerControl.Vibrate(this.myMelee.agent.isPlayer, Mathf.Clamp((float)this.myMelee.invItem.meleeDamage / 100f + 0.05f, 0f, 0.25f), Mathf.Clamp((float)this.myMelee.invItem.meleeDamage / 132f + 0.05f, 0f, 0.2f));
					this.myMelee.agent.combat.meleeJustBlockedCooldown = this.myMelee.agent.combat.meleeJustBlockedTimeStart;
					agent6.combat.meleeJustBlockedCooldown = agent6.combat.meleeJustBlockedTimeStart;
					if (this.gc.serverPlayer)
					{
						this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, null, null, this.myMelee.agent);
					}
					if (this.myMelee.hitParticlesTr != null && this.myMelee.meleeContainerTr != null)
					{
						this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.myMelee.hitParticlesTr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
					}
					if ((this.myMelee.agent.statusEffects.hasTrait("ChanceToKnockWeapons") || this.myMelee.agent.statusEffects.hasTrait("KnockWeapons")) && this.gc.serverPlayer && agent6.isPlayer == 0 && agent6.inventory.equippedWeapon.invItemName != "Fist" && !agent6.warZoneAgent)
					{
						int num11 = 15;
						bool flag7 = this.myMelee.agent.statusEffects.hasTrait("KnockWeapons");
						if (!flag7)
						{
							num11 = this.myMelee.agent.DetermineLuck(15, "ChanceToKnockWeapons", true);
						}
						if (this.gc.percentChance(num11) || flag7)
						{
							InvItem invItem3 = agent6.inventory.FindItem(agent6.inventory.equippedWeapon.invItemName);
							agent6.inventory.DestroyItem(invItem3);
							this.gc.spawnerMain.SpillItem(this.tr.position, invItem3);
							this.gc.spawnerMain.SpawnStatusText(agent6, "OutOfAmmo", invItem3.invItemName, "Item");
							if (!this.gc.serverPlayer)
							{
								agent6.objectMultPlayfield.SpawnStatusText("OutOfAmmo", invItem3.invItemName, "Item", this.myMelee.agent.objectNetID, "", "");
							}
							agent6.statusEffects.CreateBuffText("DroppedWeapon");
							agent6.dontPickUpWeapons = true;
						}
					}
					if ((agent6.statusEffects.hasTrait("ChanceToKnockWeapons") || agent6.statusEffects.hasTrait("KnockWeapons")) && this.gc.serverPlayer && this.myMelee.agent.isPlayer == 0 && invItem.invItemName != "Fist" && !agent6.warZoneAgent)
					{
						int num12 = 15;
						if (!agent6.statusEffects.hasTrait("KnockWeapons"))
						{
							num12 = agent6.DetermineLuck(15, "ChanceToKnockWeapons", true);
						}
						if (this.gc.percentChance(num12) || agent6.statusEffects.hasTrait("KnockWeapons"))
						{
							InvItem invItem4 = this.myMelee.agent.inventory.FindItem(invItem.invItemName);
							this.myMelee.agent.inventory.DestroyItem(invItem4);
							this.gc.spawnerMain.SpillItem(this.tr.position, invItem4);
							this.gc.spawnerMain.SpawnStatusText(this.myMelee.agent, "OutOfAmmo", invItem4.invItemName, "Item");
							if (!this.gc.serverPlayer && (this.myMelee.agent.isPlayer != 0 || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
							{
								this.myMelee.agent.objectMultPlayfield.SpawnStatusText("OutOfAmmo", invItem4.invItemName, "Item", this.myMelee.agent.objectNetID, "", "");
							}
							this.myMelee.agent.statusEffects.CreateBuffText("DroppedWeapon", this.myMelee.agent.objectNetID);
							this.myMelee.agent.dontPickUpWeapons = true;
							return;
						}
					}
				}
			}
			else if (hitObject.CompareTag("BulletHitbox"))
			{
				this.objectList.Add(hitObject);
				if (this.myMelee.agent.isPlayer > 0)
				{
					bool localPlayer = this.myMelee.agent.localPlayer;
					return;
				}
			}
			else if (hitObject.CompareTag("Wall"))
			{
				this.objectList.Add(hitObject);
				if (!this.hitWall && !this.myMelee.invItem.meleeNoHit)
				{
					this.hitWall = true;
					bool flag8 = false;
					int num13 = this.myMelee.agent.FindDamage(this.myMelee, true, fromClient);
					if (this.myMelee.agent.agentSpriteTransform.localScale.x > 1f)
					{
						num13 = 200;
						TileData tileData = this.gc.tileInfo.GetTileData(hitObject.transform.position);
						if (tileData.wallMaterial != wallMaterialType.Steel && tileData.wallMaterial != wallMaterialType.Glass)
						{
							this.hitWall = false;
						}
						if (this.hitWall2 == 0)
						{
							this.hitWall2 = 1;
						}
					}
					bool streamingWorld = this.gc.streamingWorld;
					int num14 = 30;
					int num15 = 50;
					int num16 = 50;
					int num17 = 50;
					int num18 = 200;
					if (this.gc.challenges.Contains("WallsEasilySmashed"))
					{
						num14 = 5;
						num15 = 10;
						num16 = 50;
						num17 = 50;
						num18 = 200;
					}
					if (this.myMelee.agent.statusEffects.hasTrait("MeleeDestroysWalls2") && invItem.invItemName != "Fist")
					{
						num14 = 0;
						num15 = 0;
						num16 = 0;
						num17 = 0;
						num18 = 0;
					}
					else if (this.myMelee.agent.statusEffects.hasTrait("MeleeDestroysWalls") && invItem.invItemName != "Fist")
					{
						num14 = 0;
						num15 = 0;
						num16 = 0;
						num17 = 50;
						num18 = 200;
					}
					if (num13 >= num14)
					{
						TileData tileData2 = this.gc.tileInfo.GetTileData(hitObject.transform.position);
						if ((tileData2.wallMaterial == wallMaterialType.Wood && num13 >= num14) || (tileData2.wallMaterial == wallMaterialType.Normal && num13 >= num15) || (tileData2.wallMaterial == wallMaterialType.Steel && num13 >= num18) || (tileData2.wallMaterial == wallMaterialType.Border && num13 >= num17) || (tileData2.wallMaterial == wallMaterialType.Glass && num13 >= num16) || (num13 == num18 && tileData2.wallMaterial != wallMaterialType.Steel) || (num13 == num17 && tileData2.wallMaterial != wallMaterialType.Border && tileData2.wallMaterial != wallMaterialType.Steel && tileData2.wallMaterial != wallMaterialType.LockdownWall))
						{
							Door.freerAgent = this.myMelee.agent;
							this.gc.tileInfo.DestroyWallTileAtPosition(hitObject.transform.position.x, hitObject.transform.position.y, Vector3.zero, true, this.myMelee.agent, false, true, false, this.myMelee.agent, false);
							this.gc.audioHandler.Play(this.myMelee.agent, "WallDestroy");
							if (hitObject.name.Contains("Glass"))
							{
								this.gc.audioHandler.Play(this.myMelee.agent, "WallDestroyGlass");
							}
							hitObject.layer = 1;
							if (!hitObject.name.Contains("Border"))
							{
								this.gc.stats.AddDestructionQuestPoints();
							}
							if (this.myMelee.agent.isPlayer > 0 && this.myMelee.agent.localPlayer)
							{
								this.gc.stats.AddToStat(this.myMelee.agent, "Destruction", 1);
							}
							this.gc.ScreenShake(0.25f, 160f, this.myMelee.agent.tr.position, this.myMelee.agent);
							if (this.hitWall2 == 1)
							{
								this.gc.FreezeFrames(3);
								this.hitWall2 = 2;
							}
							else if (num13 != 200)
							{
								this.gc.FreezeFrames(3);
							}
							flag8 = true;
							if (invItem.invItemName != "Fist")
							{
								if (this.myMelee.depletedDuringThisAttack && invItem.invItemCount > 0)
								{
									this.myMelee.depletedDuringThisAttack = false;
									invItem.invItemCount += this.myMelee.depletedDuringThisAttackAmount;
								}
								if (this.myMelee.agent.statusEffects.hasTrait("MeleeDestroysWalls2"))
								{
									this.myMelee.agent.inventory.DepleteMelee(10);
								}
								else
								{
									this.myMelee.agent.inventory.DepleteMelee(20);
								}
							}
						}
					}
					if (this.myMelee.hitParticlesTr != null && this.myMelee.meleeContainerTr != null)
					{
						this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.myMelee.hitParticlesTr.position, this.myMelee.meleeContainerTr.eulerAngles.z - 90f);
					}
					if (!this.myMelee.successfullySleepKilled && !this.myMelee.agent.statusEffects.hasTrait("HitObjectsNoNoise") && (this.gc.serverPlayer || (!this.gc.serverPlayer && (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))))
					{
						this.gc.spawnerMain.SpawnNoise(this.myMelee.agent.tr.position, 1f, null, null, this.myMelee.agent);
						if (flag8)
						{
							this.gc.spawnerMain.SpawnNoise(hitObject.transform.position, 1f, null, null, this.myMelee.agent);
						}
					}
					if (flag8 && this.myMelee.agent != null)
					{
						this.gc.OwnCheck(this.myMelee.agent, hitObject, "Normal", 0);
					}
					this.gc.audioHandler.Play(this.myMelee.agent, "BulletHitWall");
					this.gc.playerControl.Vibrate(this.myMelee.agent.isPlayer, Mathf.Clamp((float)this.myMelee.invItem.meleeDamage / 100f + 0.05f, 0f, 0.25f), Mathf.Clamp((float)this.myMelee.invItem.meleeDamage / 132f + 0.05f, 0f, 0.2f));
					if (!this.gc.serverPlayer && (this.myMelee.agent.localPlayer || this.myMelee.agent.mindControlAgent == this.gc.playerAgent))
					{
						if (this.myMelee.agent.isPlayer != 0)
						{
							this.myMelee.agent.objectMult.CmdMeleeHitWall(hitObject.transform.position);
							return;
						}
						this.gc.playerAgent.objectMult.CmdMeleeHitWallNPC(this.myMelee.agent.objectNetID, hitObject.transform.position);
					}
				}
			}
		}
	}

	public void MeleeHitboxUpdate()
	{
		if (this.myMelee.attackAnimPlaying)
		{
			Vector3 localScale = this.myMelee.tr.localScale;
		}
		if (this.gc.multiplayerMode && this.myMelee.recentFakeHitObjects.Count > 0)
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < this.myMelee.recentFakeHitObjects.Count; i++)
			{
				List<float> recentFakeHitObjectTimers = this.myMelee.recentFakeHitObjectTimers;
				int num = i;
				recentFakeHitObjectTimers[num] -= Time.deltaTime;
				if (this.myMelee.recentFakeHitObjectTimers[i] <= 0f)
				{
					list.Add(this.myMelee.recentFakeHitObjects[i]);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				for (int k = 0; k < this.myMelee.recentFakeHitObjects.Count; k++)
				{
					if (list[j] == this.myMelee.recentFakeHitObjects[k])
					{
						this.myMelee.recentFakeHitObjects.RemoveAt(k);
						this.myMelee.recentFakeHitObjectTimers.RemoveAt(k);
						break;
					}
				}
			}
		}
	}
}
