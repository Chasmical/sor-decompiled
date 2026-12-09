using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallDestroyDetector : MonoBehaviour
{
	public GameController gc;

	public Agent agent;

	public Rigidbody2D rb;

	public bool wallsStop;

	public int numWallsBroken;

	public int breakSpeedModifier;

	public Vector3 previousPosition;

	public Vector3 previousPreviousPosition;

	public float previousMagnitude;

	public float previousPreviousMagnitude;

	private RaycastHit2D[] hitsAlloc;

	public CircleCollider2D circleCollider;

	public int curFrameCount;

	public CircleCollider2D mySmallerDetectorCollider;

	public List<ObjectReal> destroyedObjects = new List<ObjectReal>();

	public float revertingMagnitude;

	public Vector2 agentPosColliding;

	public TileData wallColliding;

	public bool tilesDestroyed;

	public Collider2D wallCollider;

	public LayerMask myLayerMask;

	public void RevertAllVars()
	{
		this.wallsStop = false;
		this.numWallsBroken = 0;
		this.breakSpeedModifier = 0;
		this.previousPosition = Vector3.zero;
		this.previousPreviousPosition = Vector3.zero;
		this.previousMagnitude = -1f;
		this.previousPreviousMagnitude = -1f;
		this.curFrameCount = 0;
		this.destroyedObjects.Clear();
		this.revertingMagnitude = 0f;
		this.agentPosColliding = Vector2.zero;
		this.wallColliding = null;
		this.tilesDestroyed = false;
		this.wallCollider = null;
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.transform.parent.GetComponent<Agent>();
		this.rb = base.GetComponent<Rigidbody2D>();
		this.hitsAlloc = new RaycastHit2D[10];
		this.circleCollider = base.GetComponent<CircleCollider2D>();
		this.previousMagnitude = -1f;
		this.previousPreviousMagnitude = -1f;
		this.mySmallerDetectorCollider = base.transform.parent.transform.Find("WallDestroyDetector2").GetComponent<CircleCollider2D>();
	}

	public void RaycastCollisions()
	{
		this.previousPosition = this.agent.knockBackFrom;
		Vector2 vector = this.previousPosition - this.agent.tr.position;
		int num = Physics2D.RaycastNonAlloc(this.agent.tr.position, vector.normalized, this.hitsAlloc, Vector2.Distance(this.previousPosition, this.agent.tr.position), this.myLayerMask);
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			if (raycastHit2D.collider.CompareTag("Wall") || raycastHit2D.collider.CompareTag("ObjectReal"))
			{
				this.collided(raycastHit2D.collider, true, false);
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.collided(other, false, false);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (this.agent.agentSpriteTransform.localScale.x != 3f || other.CompareTag("Wall"))
		{
			this.collided(other, false, false);
		}
	}

	public void SetBreakModifier(float magnitude)
	{
		this.breakSpeedModifier = 0;
		if (magnitude > 9f && this.agent.knockedByObject != null && this.agent.lastHitByAgent != null && this.agent.knockedByObject.isAgent && this.agent.lastHitByAgent.isPlayer > 0)
		{
			if (this.agent.lastHitByAgent.statusEffects.hasTrait("MoreKnockingThroughWalls2"))
			{
				this.breakSpeedModifier = 2;
				return;
			}
			if (this.agent.lastHitByAgent.statusEffects.hasTrait("MoreKnockingThroughWalls"))
			{
				this.breakSpeedModifier = 8;
			}
		}
	}

	public void collided(Collider2D other, bool isRaycast, bool isSmallerDetector)
	{
		if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
		{
			return;
		}
		if (!this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
		{
			return;
		}
		if (this.gc.loadComplete && !this.agent.ghost)
		{
			if (other.CompareTag("ExtraCollider"))
			{
				other = other.gameObject.transform.parent.GetComponent<Collider2D>();
				if (other == null)
				{
					return;
				}
			}
			bool flag = false;
			if (this.agent.oma.mindControlled && this.agent.mindControlAgent != null && (this.agent.mindControlAgent.statusEffects.hasTrait("MindControlledWalkThroughWalls") || (this.agent.mindControlAgent.oma.superSpecialAbility && this.agent.mindControlAgent.agentName == "Alien")))
			{
				flag = true;
			}
			if (other.CompareTag("Wall"))
			{
				float num = this.agent.rb.velocity.magnitude;
				if (isRaycast && this.previousPreviousMagnitude != -1f)
				{
					num = this.previousPreviousMagnitude;
				}
				if (isRaycast && this.previousMagnitude != -1f && this.previousMagnitude > num)
				{
					num = this.previousMagnitude;
				}
				else if (!isRaycast)
				{
					if (Time.frameCount == this.curFrameCount)
					{
						if (num > this.previousMagnitude)
						{
							this.previousMagnitude = num;
						}
					}
					else
					{
						this.curFrameCount = Time.frameCount;
						this.previousPreviousMagnitude = this.previousMagnitude;
						this.previousMagnitude = num;
					}
				}
				if (this.revertingMagnitude > num)
				{
					num = this.revertingMagnitude;
				}
				this.SetBreakModifier(num);
				if (!this.gc.serverPlayer)
				{
					int isPlayer = this.agent.isPlayer;
				}
				if (!this.gc.serverPlayer && this.agent.isPlayer == 0 && this.agent.recentlyKnockedBack <= 1.6f && !flag)
				{
					return;
				}
				if (this.agent.go.layer != 10 && this.agent.testingNewWallDestroy && this.agent.agentSpriteTransform.localScale.x != 3f && !this.agent.chargingForward && !flag)
				{
					num = this.agent.curWallDestroyVelocity.magnitude;
				}
				if (num > (float)(17 - this.breakSpeedModifier) || this.agent.agentSpriteTransform.localScale.x == 3f || this.agent.chargingForward || flag)
				{
					Vector3 position = other.transform.position;
					TileData tileData = this.gc.tileInfo.GetTileData(position);
					if ((((tileData.wallMaterial == wallMaterialType.Normal && num > (float)(22 - this.breakSpeedModifier)) || (tileData.wallMaterial == wallMaterialType.Wood && num > (float)(17 - this.breakSpeedModifier)) || (tileData.wallMaterial == wallMaterialType.Glass && num > (float)(17 - this.breakSpeedModifier))) && (!this.gc.tileInfo.WallExist(tileData.posX + 1, tileData.posY) || !this.gc.tileInfo.WallExist(tileData.posX, tileData.posY + 1) || !this.gc.tileInfo.WallExist(tileData.posX + 1, tileData.posY + 1)) && (!this.gc.tileInfo.WallExist(tileData.posX + 1, tileData.posY) || !this.gc.tileInfo.WallExist(tileData.posX, tileData.posY - 1) || !this.gc.tileInfo.WallExist(tileData.posX + 1, tileData.posY - 1)) && (!this.gc.tileInfo.WallExist(tileData.posX - 1, tileData.posY) || !this.gc.tileInfo.WallExist(tileData.posX, tileData.posY + 1) || !this.gc.tileInfo.WallExist(tileData.posX - 1, tileData.posY + 1)) && (!this.gc.tileInfo.WallExist(tileData.posX - 1, tileData.posY) || !this.gc.tileInfo.WallExist(tileData.posX, tileData.posY - 1) || !this.gc.tileInfo.WallExist(tileData.posX - 1, tileData.posY - 1)) && (this.agent.isPlayer <= 0 || this.agent.justHitByAgent.isPlayer <= 0) && (!this.agent.testingNewWallDestroy || !this.agent.arenaFighting) && this.gc.levelType != "Tutorial") || ((this.agent.agentSpriteTransform.localScale.x == 3f && tileData.wallMaterial != wallMaterialType.Steel) || (this.agent.chargingForward && (tileData.wallMaterial != wallMaterialType.Steel || this.agent.oma.superSpecialAbility || this.agent.statusEffects.hasTrait("ChargeMorePowerful")) && tileData.wallMaterial != wallMaterialType.Border)) || (flag && tileData.wallMaterial != wallMaterialType.Steel && tileData.wallMaterial != wallMaterialType.Border))
					{
						if (isRaycast || this.agent.agentSpriteTransform.localScale.x == 3f || this.agent.chargingForward || flag || isSmallerDetector)
						{
							GameObject gameObject = other.gameObject;
							if (this.agent.chargingForward || this.agent.agentSpriteTransform.localScale.x == 3f)
							{
								Door.freerAgent = this.agent;
							}
							else
							{
								Door.freerAgent = this.agent.lastHitByAgent;
							}
							this.gc.tileInfo.DestroyWallTileAtPosition(position.x, position.y, Vector3.zero, true, this.agent.lastHitByAgent, false, true, false, this.agent, false);
							if (this.agent.testingNewWallDestroy && this.agent.agentSpriteTransform.localScale.x != 3f && !this.agent.chargingForward && !flag && !isRaycast)
							{
								this.agent.rb.velocity = this.agent.curWallDestroyVelocity;
								bool simulated = this.rb.simulated;
							}
							this.tilesDestroyed = true;
							this.gc.audioHandler.Play(this.agent, "WallDestroy");
							if (tileData.wallMaterial == wallMaterialType.Glass)
							{
								this.gc.audioHandler.Play(this.agent, "WallDestroyGlass");
							}
							gameObject.layer = 1;
							if ((this.gc.serverPlayer || this.agent.objectMultPlayfield.clientHasControl || (!this.gc.serverPlayer && this.agent.isPlayer != 0 && this.agent.localPlayer)) && !this.agent.statusEffects.hasTrait("HitObjectsNoNoise"))
							{
								this.gc.spawnerMain.SpawnNoise(position, 1f, null, null, this.agent);
							}
							if (tileData.wallMaterial != wallMaterialType.Border)
							{
								this.gc.stats.AddDestructionQuestPoints();
							}
							if (this.agent.isPlayer > 0)
							{
								this.gc.stats.AddToStat(this.agent, "Destruction", 1);
							}
							if (this.agent.agentSpriteTransform.localScale.x == 3f || this.agent.chargingForward || flag)
							{
								this.gc.OwnCheck(this.agent, gameObject, "Normal", 0);
								this.gc.ScreenShake(0.25f, 80f, this.agent.tr.position, this.agent);
							}
							else
							{
								this.gc.OwnCheck(this.agent, gameObject, "AgentBody", 1);
								this.gc.ScreenShake(0.25f, 160f, this.agent.tr.position, this.agent);
								if (this.agent.knockedByObject != null && this.agent.knockedByObject.playfieldObjectType == "Agent" && this.agent.lastHitByAgent != null && this.agent.lastHitByAgent.isPlayer > 0)
								{
									this.gc.stats.AddToStat(this.agent.lastHitByAgent, "Destruction", 1);
								}
							}
							if (num > (float)(17 - this.breakSpeedModifier))
							{
								this.numWallsBroken++;
							}
							if (this.numWallsBroken == 5)
							{
								this.wallsStop = true;
								this.agent.go.layer = 20;
								this.DisableIfPossible();
								base.StartCoroutine(this.RevertWallDestroyDetector(true));
								return;
							}
						}
					}
					else if ((this.agent.agentSpriteTransform.localScale.x != 3f && !flag) || (tileData.wallMaterial == wallMaterialType.Steel && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("ChargeMorePowerful")))
					{
						this.agent.agentHelperTr.localPosition = new Vector3(-0.72f, 0f, 0f);
						TileData tileData2 = this.gc.tileInfo.GetTileData(this.agent.agentHelperTr.position);
						this.agent.agentHelperTr.localPosition = new Vector3(0.48f, 0f, 0f);
						TileData tileData3 = this.gc.tileInfo.GetTileData(this.agent.agentHelperTr.position);
						if (((tileData2.wallMaterial != wallMaterialType.Steel || this.agent.oma.superSpecialAbility || this.agent.statusEffects.hasTrait("ChargeMorePowerful")) && tileData2.wallMaterial != wallMaterialType.Border) || (tileData3.wallMaterial == wallMaterialType.Steel && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("ChargeMorePowerful")) || tileData3.wallMaterial == wallMaterialType.Border)
						{
							if (!this.agent.testingNewWallDestroy || !isSmallerDetector || this.agent.go.layer != 20)
							{
								this.wallsStop = true;
								this.agent.go.layer = 20;
							}
							this.DisableIfPossible();
							base.StartCoroutine(this.RevertWallDestroyDetector(false));
							if (this.agent.chargingForward)
							{
								this.agent.movement.StopChargingForward();
								this.agent.agentHelperTr.localPosition = new Vector3(0.32f, 0f, 0f);
								if (!this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("ChargeNoTrip"))
								{
									this.agent.movement.KnockBackCharge(this.agent.agentHelperTr.gameObject, num * 30f, null);
									this.agent.Trip(null);
								}
								this.gc.audioHandler.Play(this.agent, "ChargeIntoSolidWall");
								this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 1f, null, null, this.agent);
								this.gc.ScreenShake(0.25f, 120f, this.agent.tr.position, this.agent);
								return;
							}
						}
					}
				}
			}
			else if (other.CompareTag("ObjectReal") || other.CompareTag("ObjectRealSprite"))
			{
				float num2 = this.agent.rb.velocity.magnitude;
				this.SetBreakModifier(num2);
				ObjectReal objectReal = other.GetComponent<ObjectReal>();
				if (other.CompareTag("ObjectRealSprite"))
				{
					if (other.name.Contains("ExtraSprite"))
					{
						objectReal = other.transform.parent.transform.parent.GetComponent<ObjectReal>();
					}
					else
					{
						objectReal = other.GetComponent<ObjectSprite>().objectReal;
					}
					if (!objectReal.chargeSpecialDestroy)
					{
						return;
					}
				}
				bool flag2 = true;
				if (this.gc.levelType == "Tutorial")
				{
					flag2 = false;
				}
				else if (objectReal.objectName == "Door")
				{
					if (((Door)objectReal).doorType == "Hard")
					{
						flag2 = false;
					}
				}
				else if (objectReal.cantBeDestroyed)
				{
					flag2 = false;
				}
				else if (objectReal.damageThreshold > 30 && !objectReal.damageAccumulates && objectReal.objectName != "Window")
				{
					flag2 = false;
				}
				if (objectReal.OnFloor && this.agent.go.layer != 20)
				{
					flag2 = true;
					objectReal.ObjectCollide(this.agent, true);
				}
				if (!this.gc.serverPlayer && this.agent.isPlayer == 0 && this.agent.recentlyKnockedBack <= 1.6f && !flag)
				{
					return;
				}
				if (this.agent.go.layer != 10 && this.agent.testingNewWallDestroy && this.agent.agentSpriteTransform.localScale.x != 3f && !this.agent.chargingForward && !flag)
				{
					num2 = this.agent.curWallDestroyVelocity.magnitude;
				}
				if ((num2 > (float)(17 - this.breakSpeedModifier) || this.agent.agentSpriteTransform.localScale.x == 3f || this.agent.chargingForward || flag) && flag2)
				{
					if ((isRaycast || this.agent.agentSpriteTransform.localScale.x == 3f || this.agent.chargingForward || flag || isSmallerDetector) && !this.destroyedObjects.Contains(objectReal))
					{
						this.destroyedObjects.Add(objectReal);
						if (objectReal.damageOnTouch)
						{
							this.agent.Damage(objectReal);
						}
						if (this.agent.agentSpriteTransform.localScale.x == 3f || this.agent.chargingForward || flag)
						{
							objectReal.Damage(this.agent);
						}
						else if (this.agent.lastHitByAgent != null)
						{
							objectReal.Damage(this.agent.lastHitByAgent);
						}
						else
						{
							objectReal.Damage(this.agent);
						}
						if (this.agent.oma.mindControlled && (objectReal.destroyed || objectReal.destroying) && this.gc.multiplayerMode && !this.gc.serverPlayer)
						{
							this.gc.playerAgent.objectMult.CallCmdDestroyObjectSimple(objectReal.tr.position, false);
						}
						if (objectReal.destroying || objectReal.justDamaged)
						{
							if (!objectReal.noDestroyEffects)
							{
								if (this.agent.agentSpriteTransform.localScale.x == 3f || this.agent.chargingForward || flag)
								{
									this.gc.ScreenShake(0.25f, 80f, this.agent.tr.position, this.agent);
								}
								else
								{
									this.gc.ScreenShake(0.25f, 160f, this.agent.tr.position, this.agent);
								}
							}
							if (this.agent.testingNewWallDestroy && this.agent.agentSpriteTransform.localScale.x != 3f && !this.agent.chargingForward && !flag && !isRaycast)
							{
								this.agent.rb.velocity = this.agent.curWallDestroyVelocity;
							}
						}
						if (this.gc.serverPlayer && !objectReal.noDamageNoise && !this.agent.statusEffects.hasTrait("HitObjectsNoNoise"))
						{
							this.gc.spawnerMain.SpawnNoise(objectReal.FindDamageNoisePos(objectReal.tr.position), (float)objectReal.noiseHitVol, null, null, this.agent);
						}
						if (this.agent.rigidBody2D.velocity.magnitude > (float)(17 - this.breakSpeedModifier))
						{
							this.gc.OwnCheck(this.agent, other.gameObject, "AgentBody", 1);
							return;
						}
						this.gc.OwnCheck(this.agent, other.gameObject, "Normal", 0);
						return;
					}
				}
				else if (this.agent.agentSpriteTransform.localScale.x != 3f && !flag && !flag2)
				{
					this.agent.agentHelperTr.localPosition = new Vector3(-0.72f, 0f, 0f);
					this.gc.tileInfo.GetTileData(this.agent.agentHelperTr.position);
					this.agent.agentHelperTr.localPosition = new Vector3(0.48f, 0f, 0f);
					this.gc.tileInfo.GetTileData(this.agent.agentHelperTr.position);
					if (!this.agent.testingNewWallDestroy || !isSmallerDetector || this.agent.go.layer != 20)
					{
						this.wallsStop = true;
						this.agent.go.layer = 20;
					}
					this.DisableIfPossible();
					base.StartCoroutine(this.RevertWallDestroyDetector(false));
					if (this.agent.chargingForward)
					{
						this.agent.movement.StopChargingForward();
						this.agent.agentHelperTr.localPosition = new Vector3(0.32f, 0f, 0f);
						if (!this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("ChargeNoTrip"))
						{
							this.agent.movement.KnockBackCharge(this.agent.agentHelperTr.gameObject, num2 * 30f, null);
							this.agent.Trip(null);
						}
						this.gc.audioHandler.Play(this.agent, "ChargeIntoSolidWall");
						this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 1f, null, null, this.agent);
						this.gc.ScreenShake(0.25f, 120f, this.agent.tr.position, this.agent);
						return;
					}
				}
			}
			else if (other.CompareTag("Hole") && !this.gc.tileInfo.GetTileData(other.transform.position).conveyorBelt && this.agent.chargingForward)
			{
				this.agent.go.layer = 20;
				this.DisableIfPossible();
				base.StartCoroutine(this.RevertWallDestroyDetector(true));
				this.agent.movement.StopChargingForward();
			}
		}
	}

	public void EnableIfPossible()
	{
		if (!this.agent.oma.mindControlled)
		{
			this.circleCollider.enabled = true;
		}
		this.rb.simulated = true;
		this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
	}

	public void DisableIfPossible()
	{
	}

	public IEnumerator RevertWallDestroyDetector(bool isImmediate)
	{
		if (this.revertingMagnitude == 0f)
		{
			if (this.previousPreviousMagnitude > this.previousMagnitude)
			{
				this.revertingMagnitude = this.previousPreviousMagnitude;
			}
			else
			{
				this.revertingMagnitude = this.previousMagnitude;
			}
			if (this.agent.rb.velocity.magnitude > this.revertingMagnitude)
			{
				this.revertingMagnitude = this.agent.rb.velocity.magnitude;
			}
			if (!isImmediate)
			{
				yield return null;
				yield return null;
			}
			this.revertingMagnitude = 0f;
			this.agentPosColliding = Vector2.zero;
			this.wallColliding = null;
			this.tilesDestroyed = false;
			this.wallCollider = null;
			if (!this.agent.chargingForward && this.agent.agentSpriteTransform.localScale.x <= 1f)
			{
				this.circleCollider.enabled = false;
				if (!this.agent.oma.mindControlled)
				{
					this.rb.simulated = false;
					this.rb.Sleep();
					if (!this.agent.bouncy && !this.agent.arenaFighting)
					{
						this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
					}
				}
			}
			if (isImmediate)
			{
				yield return null;
				yield return null;
			}
			this.previousMagnitude = -1f;
			this.previousPreviousMagnitude = -1f;
			this.mySmallerDetectorCollider.enabled = false;
		}
		yield break;
	}
}
