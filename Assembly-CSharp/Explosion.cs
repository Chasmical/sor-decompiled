using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class Explosion : PlayfieldObject
{
	public Agent agent;

	public int explosionNetID;

	public string explosionType;

	public int damage;

	public List<GameObject> objectList = new List<GameObject>();

	public TileInfo tileInfo;

	private float timeLeft;

	private float canHit;

	public Transform explosionHelperTr;

	public bool spawnedNoise;

	public CircleCollider2D circleCollider2D;

	public bool initialBreak;

	public bool initialHitSteel;

	public bool initialHitGlass;

	public bool immediateHit;

	public bool mustHitOnServer;

	public bool mustSpawnOnClients;

	public bool playedSound;

	public bool destroySteel;

	public bool hasRecharged;

	public bool noOwnCheck;

	public bool playedMindControlSuccess;

	public PlayfieldObject realSource;

	public PlayfieldObject sourceObject;

	public AudioClip newClip;

	public LayerMask myLayerMask;

	public LayerMask myLayerMaskOther;

	public static bool exploTest;

	protected override void Awake()
	{
		base.Awake();
		this.playfieldObjectType = "Explosion";
		base.objectName = "Explosion";
		this.playfieldObjectExplosion = this;
		this.isExplosion = true;
	}

	public void DoEnable()
	{
		this.timeLeft = 2f;
		this.canHit = 0.2f;
		this.gc.explosionList.Add(this);
		this.agent = null;
		this.explosionNetID = -1;
		this.explosionType = "";
		this.damage = 0;
		this.objectList.Clear();
		this.explosionHelperTr = this.tr.GetChild(0).transform;
		this.explosionHelperTr.position = new Vector3(this.tr.position.x, this.tr.position.y, this.tr.position.z);
		this.tileInfo = GameController.gameController.tileInfo;
		this.spawnedNoise = false;
		this.initialBreak = false;
		this.initialHitSteel = false;
		this.initialHitGlass = false;
		this.circleCollider2D = base.GetComponent<CircleCollider2D>();
		this.immediateHit = false;
		this.mustHitOnServer = false;
		this.circleCollider2D.gameObject.SetActive(true);
		this.mustSpawnOnClients = false;
		this.playedSound = false;
		this.realSource = null;
		this.sourceObject = null;
		this.destroySteel = false;
		this.hasRecharged = false;
		this.noOwnCheck = false;
		this.playedMindControlSuccess = false;
	}

	private void OnDisable()
	{
	}

	public void SetupExplosion()
	{
		if (this.gc.serverPlayer || !this.mustHitOnServer)
		{
			this.gc.playerAgent.objectMult.SpawnExplosion(this);
		}
		string text = this.explosionType;
		uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
		if (num <= 2762380474U)
		{
			if (num <= 733101947U)
			{
				if (num != 295776207U)
				{
					if (num != 545708802U)
					{
						if (num == 733101947U)
						{
							if (text == "Slime")
							{
								base.StartCoroutine(this.SpawnNoiseLate());
								base.StartCoroutine(this.PlaySoundAfterTick());
								this.circleCollider2D.enabled = true;
								this.circleCollider2D.radius = 1.28f;
								this.gc.spawnerMain.SpawnParticleEffect("SlimeExplosion", this.tr.position, 0f);
								base.StartCoroutine(this.SpillLiquidLate());
							}
						}
					}
					else if (text == "MindControl")
					{
						base.StartCoroutine(this.SpawnNoiseLate());
						base.StartCoroutine(this.PlaySoundAfterTick());
						this.circleCollider2D.enabled = true;
						bool flag = false;
						if (this.agent != null && (this.agent.statusEffects.hasTrait("BiggerMindControlRadius") || (this.agent.oma.superSpecialAbility && this.agent.agentName == "Alien")))
						{
							flag = true;
						}
						if (flag)
						{
							this.circleCollider2D.radius = 2.4f;
						}
						else
						{
							this.circleCollider2D.radius = 1.92f;
						}
						this.gc.spawnerMain.SpawnParticleEffect("ExplosionMindControl", this.tr.position, 0f).transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
						this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "PowerSap");
						this.gc.FreezeFrames(1);
					}
				}
				else if (text == "Warp")
				{
					base.StartCoroutine(this.SpawnNoiseLate());
					base.StartCoroutine(this.PlaySoundAfterTick());
					this.circleCollider2D.enabled = true;
					this.circleCollider2D.radius = 1.92f;
					this.gc.spawnerMain.SpawnParticleEffect("ExplosionWarp", this.tr.position, 0f).transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
					this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
					this.gc.FreezeFrames(1);
				}
			}
			else if (num <= 1624700090U)
			{
				if (num != 1490954098U)
				{
					if (num == 1624700090U)
					{
						if (text == "Stomp")
						{
							base.StartCoroutine(this.SpawnNoiseLate());
							base.StartCoroutine(this.PlaySoundAfterTick());
							this.circleCollider2D.enabled = true;
							bool flag = false;
							if (this.agent != null && (this.agent.statusEffects.hasTrait("BiggerStompRadius") || (this.agent.oma.superSpecialAbility && this.agent.agentName == "Bouncer")))
							{
								flag = true;
							}
							if (flag)
							{
								this.circleCollider2D.radius = 3.4f;
							}
							else
							{
								this.circleCollider2D.radius = 2.6f;
							}
							this.gc.spawnerMain.SpawnParticleEffect("ExplosionStomp", this.tr.position, 0f).transform.localScale = new Vector3(2f, 2f, 2f);
							this.gc.FreezeFrames(1);
						}
					}
				}
				else if (text == "Normal")
				{
					base.StartCoroutine(this.SpawnNoiseLate());
					base.StartCoroutine(this.PlaySoundAfterTick());
					this.damage = 30;
					this.circleCollider2D.enabled = true;
					if (this.gc.levelType == "Tutorial")
					{
						if (this.gc.tutorial.tutorialPart == "ThrowItemAtTarget" || this.gc.tutorial.tutorialPart == "UseSpecialAbility")
						{
							this.circleCollider2D.radius = 0.96f;
						}
						else
						{
							this.circleCollider2D.radius = 1.4f;
						}
					}
					else
					{
						this.circleCollider2D.radius = 1.28f;
					}
					this.gc.spawnerMain.SpawnParticleEffect("Explosion", this.tr.position, 0f);
					this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
					this.gc.FreezeFrames(1);
					if (this.agent != null && (this.agent.statusEffects.hasTrait("ExplosionsBreakEverything") || (this.agent.oma.superSpecialAbility && this.agent.agentName == "Demolitionist")))
					{
						this.destroySteel = true;
					}
					if (!this.destroySteel && this.realSource != null && this.realSource.isAgent)
					{
						Agent playfieldObjectAgent = this.realSource.playfieldObjectAgent;
						if (playfieldObjectAgent.statusEffects.hasTrait("ExplosionsBreakEverything") || (playfieldObjectAgent.oma.superSpecialAbility && playfieldObjectAgent.agentName == "Demolitionist"))
						{
							this.destroySteel = true;
						}
					}
				}
			}
			else if (num != 2703190414U)
			{
				if (num == 2762380474U)
				{
					if (text == "Ooze")
					{
						base.StartCoroutine(this.SpawnNoiseLate());
						base.StartCoroutine(this.PlaySoundAfterTick());
						this.circleCollider2D.enabled = true;
						this.circleCollider2D.radius = 1.28f;
						this.gc.spawnerMain.SpawnParticleEffect("OozeExplosion", this.tr.position, 0f);
					}
				}
			}
			else if (text == "PowerSap")
			{
				base.StartCoroutine(this.SpawnNoiseLate());
				base.StartCoroutine(this.PlaySoundAfterTick());
				this.circleCollider2D.enabled = true;
				this.circleCollider2D.radius = 1.92f;
				this.gc.spawnerMain.SpawnParticleEffect("ExplosionPowerSap", this.tr.position, 0f).transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
				this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "PowerSap");
				this.gc.FreezeFrames(1);
			}
		}
		else if (num <= 3887788930U)
		{
			if (num <= 3100729689U)
			{
				if (num != 2965417524U)
				{
					if (num == 3100729689U)
					{
						if (text == "Big")
						{
							base.StartCoroutine(this.SpawnNoiseLate());
							base.StartCoroutine(this.PlaySoundAfterTick());
							if (this.gc.levelType == "Tutorial")
							{
								this.damage = 30;
							}
							else
							{
								this.damage = 50;
							}
							this.circleCollider2D.enabled = true;
							this.circleCollider2D.radius = 1.92f;
							this.gc.spawnerMain.SpawnParticleEffect("Explosion", this.tr.position, 0f).transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
							this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
							bool flag2 = false;
							if (!this.gc.multiplayerMode)
							{
								for (int i = 0; i < this.gc.playerAgentList.Count; i++)
								{
									if (Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.tr.position) < 13.44f)
									{
										flag2 = true;
									}
								}
								if (this.sourceObject != null && this.sourceObject.objectName == "RemoteBomb")
								{
									flag2 = false;
								}
							}
							if (flag2 && this.gc.sessionDataBig.slowMotionCinematic)
							{
								this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.5f, 0.8f));
							}
							this.gc.FreezeFrames(2);
							if (this.agent != null && (this.agent.statusEffects.hasTrait("ExplosionsBreakEverything") || (this.agent.oma.superSpecialAbility && this.agent.agentName == "Demolitionist")))
							{
								this.destroySteel = true;
							}
						}
					}
				}
				else if (text == "Knocker")
				{
					base.StartCoroutine(this.SpawnNoiseLate());
				}
			}
			else if (num != 3593819824U)
			{
				if (num == 3887788930U)
				{
					if (text == "Huge")
					{
						base.StartCoroutine(this.SpawnNoiseLate());
						base.StartCoroutine(this.PlaySoundAfterTick());
						this.damage = 200;
						this.circleCollider2D.enabled = true;
						this.circleCollider2D.radius = 5.12f;
						this.gc.spawnerMain.SpawnParticleEffect("Explosion", this.tr.position, 0f).transform.localScale = new Vector3(2f, 2f, 2f);
						this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
						bool flag2 = false;
						if (!this.gc.multiplayerMode)
						{
							for (int j = 0; j < this.gc.playerAgentList.Count; j++)
							{
								if (Vector2.Distance(this.gc.playerAgentList[j].tr.position, this.tr.position) < 13.44f)
								{
									flag2 = true;
								}
							}
						}
						if (flag2 && this.gc.sessionDataBig.slowMotionCinematic)
						{
							this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.8f));
						}
						this.gc.FreezeFrames(2);
						this.destroySteel = true;
					}
				}
			}
			else if (text == "Water")
			{
				base.StartCoroutine(this.SpawnNoiseLate());
				base.StartCoroutine(this.PlaySoundAfterTick());
				this.circleCollider2D.enabled = true;
				this.circleCollider2D.radius = 1.28f;
				this.gc.spawnerMain.SpawnParticleEffect("WaterExplosion", this.tr.position, 0f);
				base.StartCoroutine(this.SpillLiquidLate());
			}
		}
		else if (num <= 4111629937U)
		{
			if (num != 4057472965U)
			{
				if (num == 4111629937U)
				{
					if (text == "Dizzy")
					{
						base.StartCoroutine(this.SpawnNoiseLate());
						base.StartCoroutine(this.PlaySoundAfterTick());
						this.circleCollider2D.enabled = true;
						this.circleCollider2D.radius = 1.92f;
						this.gc.spawnerMain.SpawnParticleEffect("ExplosionDizzy", this.tr.position, 0f).transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
						this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
						this.gc.FreezeFrames(1);
					}
				}
			}
			else if (text == "FireBomb")
			{
				base.StartCoroutine(this.SpawnNoiseLate());
				base.StartCoroutine(this.PlaySoundAfterTick());
				this.circleCollider2D.enabled = true;
				this.circleCollider2D.radius = 1.28f;
				if (this.gc.serverPlayer)
				{
					base.StartCoroutine(this.SpawnFiresLate());
				}
			}
		}
		else if (num != 4114727333U)
		{
			if (num == 4237284970U)
			{
				if (text == "Ridiculous")
				{
					base.StartCoroutine(this.SpawnNoiseLate());
					base.StartCoroutine(this.PlaySoundAfterTick());
					this.circleCollider2D.enabled = false;
					this.gc.spawnerMain.SpawnParticleEffect("Explosion", this.tr.position, 0f).transform.localScale = new Vector3(15f, 15f, 15f);
					this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
					if (this.gc.sessionDataBig.slowMotionCinematic)
					{
						this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.2f, 0.8f));
					}
				}
			}
		}
		else if (text == "EMP")
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.92f;
			this.gc.spawnerMain.SpawnParticleEffect("ExplosionEMP", this.tr.position, 0f).transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
			this.gc.FreezeFrames(1);
		}
		if (!this.immediateHit)
		{
			this.immediateHit = true;
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				if (Vector2.Distance(this.tr.position, this.gc.playerAgentList[k].tr.position) < 15f)
				{
					this.immediateHit = false;
					break;
				}
			}
		}
		if (this.immediateHit)
		{
			for (int l = 0; l < this.gc.agentList.Count; l++)
			{
				if (Vector2.Distance(this.tr.position, this.gc.agentList[l].tr.position) <= this.circleCollider2D.radius && !this.gc.agentList[l].objectAgent && !this.gc.agentList[l].ghost && !this.gc.agentList[l].hologram)
				{
					this.ExplosionHit(this.gc.agentList[l].agentColliderNormalGo, false);
				}
			}
			for (int m = 0; m < this.gc.objectRealList.Count; m++)
			{
				if (!this.gc.objectRealList[m].notRealObject && this.gc.objectRealList[m].tr != null && Vector2.Distance(this.tr.position, this.gc.objectRealList[m].tr.position) <= this.circleCollider2D.radius && this.gc.objectRealList[m].objectHitbox != null)
				{
					this.ExplosionHit(this.gc.objectRealList[m].objectHitbox.gameObject, false);
				}
			}
		}
		else
		{
			bool flag3 = false;
			if (this.gc.challenges.Contains("RogueVision"))
			{
				flag3 = true;
			}
			for (int n = 0; n < this.gc.agentList.Count; n++)
			{
				if (Vector2.Distance(this.tr.position, this.gc.agentList[n].tr.position) <= this.circleCollider2D.radius && !this.gc.agentList[n].objectAgent && !this.gc.agentList[n].ghost && !this.gc.agentList[n].hologram && !this.gc.agentList[n].brainUpdate.collidersEnabled)
				{
					this.ExplosionHit(this.gc.agentList[n].agentColliderNormalGo, false);
				}
			}
			for (int num2 = 0; num2 < this.gc.objectRealList.Count; num2++)
			{
				if (!this.gc.objectRealList[num2].notRealObject && this.gc.objectRealList[num2].tr != null && (!this.gc.objectRealList[num2].activeObject || (flag3 && !this.rogueVisionSeen)) && Vector2.Distance(this.tr.position, this.gc.objectRealList[num2].tr.position) <= this.circleCollider2D.radius && this.gc.objectRealList[num2].objectHitbox != null)
				{
					this.ExplosionHit(this.gc.objectRealList[num2].objectHitbox.gameObject, false);
				}
			}
		}
		this.TileHit();
	}

	private IEnumerator SpillLiquidLate()
	{
		yield return new WaitForSeconds(0.2f);
		if (this.explosionType == "Water")
		{
			this.gc.tileInfo.SpillLiquidLarge(this.tr.position, "Water", true, 0, true);
		}
		else if (this.explosionType == "Slime")
		{
			bool serverPlayer = this.gc.serverPlayer;
		}
		yield break;
	}

	public void SpawnNoiseIfNotSpawned()
	{
		if (!this.spawnedNoise && this.gc.serverPlayer)
		{
			if (this.explosionType == "Huge")
			{
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 4f, null, null, this.agent);
			}
			else if (this.explosionType == "EMP" || this.explosionType == "Dizzy" || this.explosionType == "Warp" || this.explosionType == "PowerSap" || this.explosionType == "MindControl")
			{
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, null, null, this.agent);
			}
			else if (this.explosionType == "Water" || this.explosionType == "Slime" || this.explosionType == "Ooze" || this.explosionType == "FireBomb")
			{
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 2f, null, null, this.agent);
			}
			else
			{
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 3f, null, null, this.agent);
			}
			this.spawnedNoise = true;
		}
	}

	public IEnumerator PlaySoundAfterTick()
	{
		yield return null;
		if (this.explosionType != "Water" && this.explosionType != "Slime" && this.explosionType != "Ooze" && this.explosionType != "FireBomb")
		{
			yield return null;
			yield return null;
			yield return null;
		}
		if (this.explosionType == "EMP")
		{
			this.gc.audioHandler.Play(this, "ExplodeEMP");
		}
		else if (this.explosionType == "PowerSap")
		{
			this.gc.audioHandler.Play(this, "ExplodeEMP");
		}
		else if (this.explosionType == "Stomp")
		{
			this.gc.audioHandler.Play(this, "Stomp");
		}
		else if (this.explosionType == "MindControl")
		{
			this.gc.audioHandler.Play(this, "ExplodeMindControl");
		}
		else if (this.explosionType == "Dizzy")
		{
			this.gc.audioHandler.Play(this, "ExplodeDizzy");
		}
		else if (this.explosionType == "Warp")
		{
			this.gc.audioHandler.Play(this, "ExplodeWarp");
		}
		else if (this.explosionType == "Water")
		{
			this.gc.audioHandler.Play(this, "ExplodeWater");
		}
		else if (this.explosionType == "Slime")
		{
			this.gc.audioHandler.Play(this, "ExplodeSlime");
		}
		else if (this.explosionType == "Ooze")
		{
			this.gc.audioHandler.Play(this, "ExplodeSlime");
		}
		else if (this.explosionType == "FireBomb")
		{
			this.gc.audioHandler.Play(this, "MolotovCocktailBreak");
		}
		else if (this.initialBreak && (this.explosionType != "Normal" || !this.playedSound))
		{
			if (this.initialHitGlass && this.gc.audioHandler.newCraig)
			{
				if (this.explosionType == "Big")
				{
					this.gc.audioHandler.Play(this, "ExplodeBreakWallGlassBig");
				}
				else if (this.explosionType == "Huge")
				{
					this.gc.audioHandler.Play(this, "ExplodeBreakWallGlassHuge");
				}
				else if (this.explosionType == "Ridiculous")
				{
					this.gc.audioHandler.Play(this, "ExplodeBreakWallGlassRidiculous");
				}
				else
				{
					this.gc.audioHandler.Play(this, "ExplodeBreakWallGlass");
				}
			}
			else if (this.explosionType == "Big")
			{
				this.gc.audioHandler.Play(this, "ExplodeBreakWallBig");
			}
			else if (this.explosionType == "Huge")
			{
				this.gc.audioHandler.Play(this, "ExplodeBreakWallHuge");
			}
			else if (this.explosionType == "Ridiculous")
			{
				this.gc.audioHandler.Play(this, "ExplodeBreakWallRidiculous");
			}
			else
			{
				this.gc.audioHandler.Play(this, "ExplodeBreakWall");
			}
		}
		else if (this.initialHitSteel && !this.initialBreak && !this.destroySteel)
		{
			if (this.explosionType == "Big")
			{
				this.gc.audioHandler.Play(this, "ExplodeHitSteelBig");
			}
			else if (this.explosionType == "Huge")
			{
				this.gc.audioHandler.Play(this, "ExplodeHitSteelHuge");
			}
			else if (this.explosionType == "Ridiculous")
			{
				this.gc.audioHandler.Play(this, "ExplodeHitSteelRidiculous");
			}
			else
			{
				this.gc.audioHandler.Play(this, "ExplodeHitSteel");
			}
		}
		else if (!this.initialBreak)
		{
			if (this.explosionType == "Big")
			{
				this.gc.audioHandler.Play(this, "ExplodeBig");
			}
			else if (this.explosionType == "Huge")
			{
				this.gc.audioHandler.Play(this, "ExplodeHuge");
			}
			else if (this.explosionType == "Ridiculous")
			{
				this.gc.audioHandler.Play(this, "ExplodeRidiculous");
			}
			else
			{
				this.gc.audioHandler.Play(this, "Explode");
			}
		}
		this.playedSound = true;
		yield break;
	}

	public IEnumerator SpawnNoiseLate()
	{
		yield return new WaitForSeconds(0.1f);
		this.SpawnNoiseIfNotSpawned();
		yield break;
	}

	public IEnumerator SpawnFiresLate()
	{
		yield return null;
		List<Vector2> list = new List<Vector2>();
		List<Vector2> list2 = new List<Vector2>();
		list.Add(new Vector2(this.tr.position.x, this.tr.position.y));
		list.Add(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y));
		list.Add(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y + 0.64f));
		list.Add(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f));
		list.Add(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y + 0.64f));
		list.Add(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y));
		list.Add(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y - 0.64f));
		list.Add(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f));
		list.Add(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y - 0.64f));
		Collider2D[] array = new Collider2D[10];
		for (int i = 0; i < list.Count; i++)
		{
			if (this.HasLOSExplosion(list[i]))
			{
				int num = Physics2D.OverlapPointNonAlloc(list[i], array);
				bool flag = true;
				for (int j = 0; j < num; j++)
				{
					Collider2D collider2D = array[j];
					if (collider2D.CompareTag("Fire") || collider2D.CompareTag("ObjectReal") || collider2D.CompareTag("ObjectRealSprite") || collider2D.CompareTag("Hole") || collider2D.CompareTag("ConveyorBelt"))
					{
						flag = false;
						break;
					}
					if (collider2D.CompareTag("Wall"))
					{
						if (this.gc.tileInfo.GetTileData(collider2D.transform.position).wallMaterial != wallMaterialType.Wood)
						{
							flag = false;
							break;
						}
					}
					else if (collider2D.CompareTag("Water") && this.gc.tileInfo.GetTileData(list[i]).water)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list2.Add(list[i]);
				}
			}
		}
		for (int k = 0; k < list2.Count; k++)
		{
			Vector2 vector = list2[k];
			int num2 = Random.Range(k, list2.Count);
			list2[k] = list2[num2];
			list2[num2] = vector;
		}
		int num3 = 0;
		if (list2.Count < 5)
		{
			num3 = list2.Count;
		}
		else
		{
			num3 = Random.Range(4, list2.Count);
		}
		for (int l = 0; l < num3; l++)
		{
			try
			{
				this.gc.spawnerMain.SpawnFire(this, list2[l], true);
			}
			catch
			{
			}
		}
		yield break;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.ExplosionHit(other.gameObject, false);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		this.ExplosionHit(other.gameObject, false);
	}

	public bool HasLOSExplosion(GameObject otherGameObject)
	{
		return this.HasLOSExplosion(otherGameObject.transform.position);
	}

	public bool HasLOSExplosion(Vector3 myPosition)
	{
		if (this.explosionType == "EMP")
		{
			return true;
		}
		Vector2 vector = myPosition - this.explosionHelperTr.position;
		Vector2.Angle(vector, this.explosionHelperTr.right);
		RaycastHit2D[] array;
		if (this.damage > 0)
		{
			array = Physics2D.RaycastAll(this.explosionHelperTr.position, vector.normalized, 13.44f, this.myLayerMask);
		}
		else
		{
			array = Physics2D.RaycastAll(this.explosionHelperTr.position, vector.normalized, 13.44f, this.myLayerMaskOther);
		}
		float num = 1000000f;
		foreach (RaycastHit2D raycastHit2D in array)
		{
			bool flag = false;
			if (this.destroySteel && raycastHit2D.collider.name.Contains("Steel"))
			{
				flag = true;
			}
			if (raycastHit2D.collider.CompareTag("Wall") && ((raycastHit2D.collider.name.Contains("Steel") && !flag) || this.damage == 0) && Vector2.Distance(this.explosionHelperTr.position, raycastHit2D.collider.transform.position) < num)
			{
				num = Vector2.Distance(this.explosionHelperTr.position, raycastHit2D.collider.transform.position);
			}
			if (raycastHit2D.collider.CompareTag("ObjectReal"))
			{
				ObjectReal component = raycastHit2D.collider.GetComponent<ObjectReal>();
				bool flag2 = false;
				if (component.objectName == "Window" && !((Window)component).hitWindowOnce)
				{
					flag2 = true;
				}
				if (component.objectName == "Door")
				{
					flag2 = ((Door)component).doorType == "Hard" && this.explosionType != "EMP" && this.explosionType != "PowerSap" && this.explosionType != "Stomp" && this.explosionType != "Big" && this.explosionType != "Huge" && this.explosionType != "Ridiculous" && !this.destroySteel;
				}
				if (component.objectName == "LockdownWall")
				{
					flag2 = true;
				}
				if (flag2 && Vector2.Distance(this.explosionHelperTr.position, raycastHit2D.collider.transform.position) < num)
				{
					num = raycastHit2D.distance;
				}
			}
		}
		return Vector2.Distance(myPosition, this.explosionHelperTr.position) < num;
	}

	public void FakeHit(GameObject hitObject)
	{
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
			if (objectReal.damageAccumulates)
			{
				hitObject.GetComponent<ObjectSprite>().Flash();
				return;
			}
		}
		else if (hitObject.CompareTag("AgentSprite"))
		{
			hitObject.GetComponent<ObjectSprite>().Flash();
		}
	}

	public void ExplosionHit(GameObject hitObject, bool fromClient)
	{
		if (hitObject.CompareTag("AgentSprite"))
		{
			try
			{
				hitObject = hitObject.GetComponent<AgentColliderBox>().objectSprite.go;
			}
			catch
			{
				hitObject = hitObject.transform.Find("AgentHitboxColliders").transform.GetChild(0).GetComponent<AgentColliderBox>().objectSprite.go;
			}
		}
		if (!this.objectList.Contains(hitObject) && this.canHit > 0f)
		{
			this.objectList.Add(hitObject);
			bool flag = false;
			if (this.gc.multiplayerMode)
			{
				if (!this.gc.serverPlayer && this.mustSpawnOnClients)
				{
					bool flag2 = false;
					if (hitObject.CompareTag("AgentSprite") && hitObject.GetComponent<ObjectSprite>().agent.localPlayer)
					{
						flag2 = true;
					}
					if (!flag2)
					{
						return;
					}
				}
				if (this.agent != null)
				{
					if (hitObject.CompareTag("AgentSprite"))
					{
						Agent agent = hitObject.GetComponent<ObjectSprite>().agent;
						if (this.gc.serverPlayer && !this.agent.localPlayer && this.agent.isPlayer != 0 && agent.localPlayer)
						{
							flag = true;
						}
					}
					if (this.gc.serverPlayer && !this.agent.localPlayer && this.agent.isPlayer != 0 && !fromClient && !this.mustHitOnServer && !flag && !this.mustSpawnOnClients)
					{
						if (hitObject.CompareTag("Wall"))
						{
							if (hitObject.name.Contains("Steel") && !this.destroySteel)
							{
								this.initialHitSteel = true;
							}
							else if (hitObject.name.Contains("Glass"))
							{
								this.initialHitGlass = true;
							}
							else
							{
								bool flag3 = this.HasLOSExplosion(hitObject);
								if ((!hitObject.name.Contains("Steel") || this.destroySteel) && flag3)
								{
									this.initialBreak = true;
								}
							}
						}
						this.FakeHit(hitObject);
						return;
					}
				}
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
				if (this.agent != null && !this.gc.serverPlayer && !this.agent.localPlayer && !this.mustHitOnServer)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (this.HasLOSExplosion(objectReal.go) || this.explosionType == "PowerSap" || this.explosionType == "Stomp")
				{
					if (this.damage > 0)
					{
						if (!objectReal.notRealObject)
						{
							objectReal.damagerExplosion = this;
							int num = this.damage;
							if (this.destroySteel)
							{
								this.damage = 200;
							}
							objectReal.Damage(this, fromClient);
							this.damage = num;
							this.SpawnNoiseIfNotSpawned();
							if (this.agent != null && this.gc.serverPlayer && !this.noOwnCheck)
							{
								this.gc.OwnCheck(this.agent, hitObject, "Explosion", 0);
							}
						}
					}
					else if (this.explosionType == "EMP")
					{
						if (objectReal.objectName == "Door")
						{
							Door door = (Door)objectReal;
							if (door.hasDetonator)
							{
								this.gc.audioHandler.Play(objectReal, "Hack");
								door.Disarm();
								door.OpenDoor(this.agent);
							}
						}
						if (objectReal.electronic && objectReal.functional)
						{
							this.gc.audioHandler.Play(objectReal, "Hack");
							this.gc.spawnerMain.SpawnParticleEffect("Hack", objectReal.tr.position, 0f);
							objectReal.lastHitByAgent = this.agent;
							objectReal.MakeNonFunctional(this.agent);
						}
					}
					else if (this.explosionType == "PowerSap")
					{
						bool flag4 = false;
						if (objectReal.objectName == "Door")
						{
							Door door2 = (Door)objectReal;
							if (door2.hasDetonator)
							{
								this.gc.audioHandler.Play(objectReal, "Hack");
								door2.Disarm();
								door2.OpenDoor(this.agent);
								flag4 = true;
							}
						}
						if (objectReal.electronic && objectReal.functional)
						{
							this.gc.audioHandler.Play(objectReal, "Hack");
							this.gc.spawnerMain.SpawnParticleEffect("Hack", objectReal.tr.position, 0f);
							if (this.gc.serverPlayer)
							{
								objectReal.lastHitByAgent = this.agent;
								objectReal.MakeNonFunctional(this.agent);
							}
							else
							{
								this.agent.objectMult.CmdMakeNonFunctional(objectReal.objectNetID);
							}
							if (objectReal.canChargeRobot)
							{
								flag4 = true;
							}
						}
						if (flag4 && !this.hasRecharged)
						{
							this.hasRecharged = true;
							this.gc.spawnerMain.SpawnNoise(hitObject.transform.position, 1f, null, null, this.agent);
							if (!this.noOwnCheck)
							{
								this.gc.OwnCheck(this.agent, hitObject, "Explosion", 0);
							}
							this.agent.statusEffects.RechargeRechargeable();
						}
					}
					else if (this.explosionType == "FireBomb")
					{
						bool flag5 = false;
						if (objectReal.objectMultObject != null && objectReal.ora.onFire)
						{
							flag5 = true;
						}
						if (!objectReal.fireProof && !flag5)
						{
							this.gc.spawnerMain.SpawnFire(this, objectReal.gameObject);
						}
					}
					else if (this.explosionType == "Water" && objectReal.canStartFireInObject)
					{
						objectReal.StopFireInObject(this.agent);
					}
					if (this.agent != null && !this.gc.serverPlayer && this.agent.localPlayer)
					{
						this.agent.objectMult.CmdExplosionHitObject(objectReal.objectNetID, this.explosionNetID);
						return;
					}
				}
			}
			else if (hitObject.CompareTag("ItemImage"))
			{
				Item item = hitObject.GetComponent<ObjectSprite>().item;
				if (this.agent != null && !this.gc.serverPlayer && !this.agent.localPlayer && !this.mustHitOnServer)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (item != null && this.HasLOSExplosion(item.go) && !item.justSpilled)
				{
					if (this.agent != null && !this.gc.serverPlayer && this.agent.localPlayer)
					{
						this.agent.objectMultPlayfield.TempDisableNetworkTransform(item);
					}
					if (this.damage > 0)
					{
						if (item.containerExplosion != this)
						{
							item.Damage(this, fromClient);
						}
						if (!fromClient)
						{
							item.movement.KnockBack(base.gameObject, 300f, this);
						}
						if (item.justSpilled)
						{
							item.justSpilled = false;
						}
						if (this.agent != null)
						{
							if (item.startingOwner != 0 && this.gc.serverPlayer && !this.noOwnCheck)
							{
								this.gc.OwnCheck(this.agent, hitObject, "Explosion", 0);
							}
							item.thrower = this.agent;
						}
					}
					if (this.agent != null && !this.gc.serverPlayer && this.agent.localPlayer)
					{
						Quaternion rotation = item.tr.rotation;
						Vector3 vector = this.tr.position - item.tr.position;
						vector.Normalize();
						float num2 = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
						item.tr.rotation = Quaternion.Euler(0f, 0f, num2);
						item.itemHelperTr.localRotation = Quaternion.identity;
						item.itemHelperTr.localPosition = Vector3.zero;
						item.itemHelperTr.localPosition = new Vector3(-10f, 0f, 0f);
						Vector3 position = item.itemHelperTr.position;
						item.itemHelperTr.localPosition = Vector3.zero;
						item.tr.rotation = rotation;
						if (this.damage > 0)
						{
							this.agent.objectMult.CmdExplosionHitObject2(item.objectNetID, this.explosionNetID, position, 300, item.tr.position, item.rb.velocity);
							return;
						}
					}
				}
			}
			else if (hitObject.CompareTag("AgentSprite"))
			{
				Agent agent2 = hitObject.GetComponent<ObjectSprite>().agent;
				if (this.gc.levelType == "Tutorial" && this.realSource != null && this.realSource.objectName == "Television")
				{
					return;
				}
				if (this.gc.serverPlayer && this.agent == null && agent2.isPlayer > 0 && !agent2.localPlayer && !this.mustHitOnServer && !flag)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (this.gc.multiplayerMode && this.agent != null)
				{
					if (!this.mustHitOnServer && !flag)
					{
						if (this.gc.serverPlayer && this.agent.isPlayer > 0 && !this.agent.localPlayer && agent2.isPlayer > 0 && !agent2.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (this.gc.serverPlayer && this.agent.localPlayer && agent2.isPlayer > 0 && !agent2.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (this.gc.serverPlayer && this.agent.isPlayer == 0 && agent2.isPlayer > 0 && !agent2.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (!this.gc.serverPlayer && this.agent.isPlayer == 0 && !agent2.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (!this.gc.serverPlayer && this.agent.isPlayer > 0 && !this.agent.localPlayer && !agent2.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (!this.gc.serverPlayer && this.agent.localPlayer && agent2.isPlayer != 0 && !agent2.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
					}
					if (!this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer && agent2.isPlayer != 0 && !agent2.localPlayer)
					{
						this.FakeHit(hitObject);
						return;
					}
				}
				bool flag6 = false;
				if (this.agent != null && this.agent.oma.mindControlled && this.agent.mindControlAgent == agent2 && agent2.statusEffects.hasTrait("ExplosionsDontDamageCauser"))
				{
					flag6 = true;
				}
				if ((this.HasLOSExplosion(agent2.go) || this.explosionType == "Stomp") && !agent2.ghost && !this.gc.cinematic && (((!(this.agent == agent2) || !this.agent.statusEffects.hasTrait("ExplosionsDontDamageCauser")) && !flag6) || (!(this.explosionType == "Normal") && !(this.explosionType == "Big") && !(this.explosionType == "Huge") && !(this.explosionType == "Ridiculous"))))
				{
					if (this.damage > 0 && (this.explosionType == "Normal" || this.explosionType == "Big" || this.explosionType == "Huge" || this.explosionType == "Ridiculous"))
					{
						agent2.Damage(this, fromClient);
						if (!this.gc.serverPlayer && this.agent != null && this.agent.localPlayer && agent2.isPlayer == 0 && !fromClient)
						{
							this.agent.objectMultPlayfield.TempDisableNetworkTransform(agent2);
						}
						if (agent2.hitByRocket == Vector3.zero)
						{
							if (!fromClient)
							{
								agent2.movement.KnockBack(base.gameObject, 150f, this);
							}
						}
						else
						{
							if (!fromClient)
							{
								agent2.movement.KnockBackRocket(agent2.hitByRocket, 150f, this);
							}
							agent2.hitByRocket = Vector3.zero;
						}
					}
					else if (this.explosionType == "Dizzy")
					{
						if (!agent2.statusEffects.hasStatusEffect("ResistGas"))
						{
							if (!this.agent.invisible)
							{
								agent2.statusEffects.AddStatusEffect("Dizzy", this.agent, this.agent);
							}
							else
							{
								agent2.statusEffects.AddStatusEffect("Dizzy", null, this.agent);
							}
						}
					}
					else if (this.explosionType == "Warp")
					{
						if (!agent2.dead && !agent2.mechEmpty)
						{
							if (agent2.isPlayer == 0)
							{
								relStatus relCode = agent2.relationships.GetRelCode(this.agent);
								if ((relCode == relStatus.Neutral || relCode == relStatus.Friendly || relCode == relStatus.Annoyed) && agent2.movement.HasLOSAgent(this.agent) && Vector2.Distance(this.agent.tr.position, agent2.tr.position) <= agent2.LOSRange / this.agent.hardToSeeFromDistance && !this.agent.invisible)
								{
									agent2.relationships.SetRel(this.agent, "Hateful");
									agent2.relationships.AddRelHate(this.agent, 5);
								}
							}
							Vector3 vector2 = Vector3.zero;
							int num3 = 0;
							do
							{
								vector2 = this.gc.tileInfo.FindRandLocation(agent2, false, true);
								num3++;
							}
							while (Vector2.Distance(vector2, this.agent.tr.position) < 20f && num3 < 10);
							if (vector2 == Vector3.zero)
							{
								vector2 = agent2.tr.position;
							}
							if (vector2 == Vector3.zero)
							{
								num3 = 0;
								do
								{
									vector2 = this.gc.tileInfo.FindRandLocation(this.agent, false, true);
									num3++;
								}
								while (Vector2.Distance(vector2, this.agent.tr.position) < 10f && num3 < 10);
								if (vector2 == Vector3.zero)
								{
									num3 = 0;
									do
									{
										vector2 = this.gc.tileInfo.FindRandLocation(this.agent, false, true);
										num3++;
									}
									while (num3 < 10);
								}
							}
							agent2.SetRunBackToPosition(true);
							if (agent2.prisoner != 0 && agent2.startingChunk != 0)
							{
								for (int i = 0; i < this.gc.objectRealList.Count; i++)
								{
									ObjectReal objectReal2 = this.gc.objectRealList[i];
									if (objectReal2.startingChunk == agent2.startingChunk && objectReal2.prisonObject == agent2.prisoner && objectReal2.objectName == "Door")
									{
										objectReal2.GetComponent<Door>().FreeAgentNoOpen(agent2, this.agent);
										break;
									}
								}
							}
							agent2.Teleport(vector2);
							if (agent2.isPlayer != 0 && agent2.localPlayer)
							{
								agent2.agentCamera.fastLerpTime = 1f;
							}
							this.gc.audioHandler.Play(agent2, "SpawnOnClients");
						}
					}
					else if (!(this.explosionType == "Water"))
					{
						if (this.explosionType == "Slime")
						{
							agent2.statusEffects.AddStatusEffect("Poisoned", this.agent, this.agent);
						}
						else if (this.explosionType == "EMP")
						{
							if (agent2.killerRobot || agent2.copBot || agent2.electronic)
							{
								if (agent2.killerRobot)
								{
									agent2.statusEffects.AddStatusEffect("Paralyzed", true, true);
								}
								if (agent2.killerRobot)
								{
									this.damage = 100;
								}
								else
								{
									this.damage = 30;
								}
								agent2.Damage(this, fromClient);
								this.damage = 0;
							}
							else if (agent2.slaveOwners.Count > 0 && this.gc.serverPlayer)
							{
								if (agent2 != null && this.agent != null && agent2.relationships.GetRel(this.agent) != "Aligned" && agent2.isPlayer == 0)
								{
									agent2.relationships.SetRel(this.agent, "Loyal");
								}
								foreach (Agent agent3 in agent2.slaveOwners)
								{
									if (agent3.movement.HasLOSObjectNormal(this.agent))
									{
										agent3.relationships.SetRel(this.agent, "Hateful");
										agent3.relationships.SetRelHate(this.agent, 5);
									}
									agent3.gc.spawnerMain.SpawnDanger(agent3, "Targeted", "Huge", agent2);
									agent3.relationships.SetRel(agent2, "Hateful");
									agent3.relationships.SetRelHate(agent2, 5);
									agent2.relationships.SetRel(agent3, "Neutral");
								}
								agent2.agentInteractions.FreeSlave(agent2);
								for (int j = 0; j < agent2.inventory.InvItemList.Count; j++)
								{
									InvItem invItem = agent2.inventory.InvItemList[j];
									if (invItem.invItemName == "SlaveHelmet")
									{
										agent2.inventory.DestroyItem(invItem);
										break;
									}
								}
								this.gc.audioHandler.Play(agent2, "Hack");
								this.gc.spawnerMain.SpawnParticleEffect("Hack", agent2.tr.position, 0f);
							}
						}
						else if (this.explosionType == "PowerSap")
						{
							if (this.agent != agent2 && !fromClient && !agent2.dead)
							{
								if (agent2.slaveOwners.Count > 0)
								{
									if (this.gc.serverPlayer)
									{
										if (agent2 != null && this.agent != null && agent2.relationships.GetRel(this.agent) != "Aligned" && agent2.isPlayer == 0)
										{
											agent2.relationships.SetRel(this.agent, "Loyal");
										}
										foreach (Agent agent4 in agent2.slaveOwners)
										{
											if (this.agent.agentInteractions.SlaveFreeHostile(agent4, this.agent, true))
											{
												agent4.relationships.SetRel(this.agent, "Hateful");
												agent4.relationships.SetRelHate(this.agent, 5);
											}
											agent4.gc.spawnerMain.SpawnDanger(agent4, "Targeted", "Huge", agent2);
											agent4.relationships.SetRel(agent2, "Hateful");
											agent4.relationships.SetRelHate(agent2, 5);
											agent2.relationships.SetRel(agent4, "Neutral");
										}
										agent2.agentInteractions.FreeSlave(agent2);
										for (int k = 0; k < agent2.inventory.InvItemList.Count; k++)
										{
											InvItem invItem2 = agent2.inventory.InvItemList[k];
											if (invItem2.invItemName == "SlaveHelmet")
											{
												agent2.inventory.DestroyItem(invItem2);
												break;
											}
										}
										this.gc.audioHandler.Play(agent2, "Hack");
										this.gc.spawnerMain.SpawnParticleEffect("Hack", agent2.tr.position, 0f);
									}
									else if (this.agent.isPlayer != 0)
									{
										this.agent.objectMult.CmdFreeSlave(agent2.objectNetID);
									}
									if (this.agent.isPlayer == 0 || agent2.isPlayer == 0 || this.gc.pvp)
									{
										this.agent.statusEffects.RechargeRechargeable();
									}
								}
								else if (this.agent.DontHitAlignedCheck(agent2))
								{
									if (agent2.underWater)
									{
										this.damage = 200;
									}
									else if (agent2.curTileData.spillWater)
									{
										this.damage = 15;
									}
									else
									{
										this.damage = 8;
									}
									if ((agent2.killerRobot || agent2.copBot || agent2.electronic) && this.damage != 200)
									{
										if (agent2.killerRobot)
										{
											agent2.statusEffects.AddStatusEffect("Paralyzed", true, true);
										}
										if (agent2.killerRobot)
										{
											this.damage = 100;
										}
										else
										{
											this.damage = 30;
										}
										if (this.agent.isPlayer == 0 || agent2.isPlayer == 0 || this.gc.pvp)
										{
											this.agent.statusEffects.RechargeRechargeable();
										}
									}
									if ((this.agent.statusEffects.hasTrait("MoreDamagePowerSap") || (this.agent.agentName == "RobotPlayer" && this.agent.oma.superSpecialAbility)) && this.damage != 200)
									{
										this.damage *= 3;
									}
									if (this.agent.isPlayer == 0 || agent2.isPlayer == 0 || this.gc.pvp)
									{
										agent2.Damage(this, fromClient);
									}
									if (this.damage != 200)
									{
										if (!this.gc.serverPlayer && this.agent != null && this.agent.localPlayer && agent2.isPlayer == 0 && !fromClient)
										{
											this.agent.objectMultPlayfield.TempDisableNetworkTransform(agent2);
										}
										if (agent2.hitByRocket == Vector3.zero)
										{
											if (!fromClient)
											{
												agent2.movement.KnockBack(base.gameObject, 150f, this);
											}
										}
										else
										{
											if (!fromClient)
											{
												agent2.movement.KnockBackRocket(agent2.hitByRocket, 150f, this);
											}
											agent2.hitByRocket = Vector3.zero;
										}
										if (this.gc.serverPlayer)
										{
											if (this.gc.percentChance(25) && !agent2.preventStatusEffects)
											{
												if (!this.agent.invisible)
												{
													agent2.statusEffects.AddStatusEffect("Dizzy", this.agent, this.agent);
												}
												else
												{
													agent2.statusEffects.AddStatusEffect("Dizzy", null, this.agent);
												}
											}
										}
										else if (this.gc.percentChance(25) && !agent2.preventStatusEffects)
										{
											if (!this.agent.invisible)
											{
												this.gc.playerAgent.objectMultAgent.CmdAddStatusEffectNPC(agent2.objectNetID, "Dizzy", this.agent.objectNetID, true, false, -1);
											}
											else
											{
												this.gc.playerAgent.objectMultAgent.CmdAddStatusEffectNPC(agent2.objectNetID, "Dizzy", 0U, true, false, -1);
											}
										}
									}
									this.damage = 0;
								}
							}
						}
						else if (this.explosionType == "Stomp")
						{
							if (this.agent != agent2 && !fromClient && this.agent.DontHitAlignedCheck(agent2) && !agent2.jumped && !agent2.underWater && !agent2.fellInHole)
							{
								this.damage = 0;
								if (!this.gc.serverPlayer && this.agent != null && this.agent.localPlayer && agent2.isPlayer == 0 && !fromClient)
								{
									this.agent.objectMultPlayfield.TempDisableNetworkTransform(agent2);
								}
								if (agent2.hitByRocket == Vector3.zero)
								{
									if (!fromClient)
									{
										agent2.movement.KnockBack(base.gameObject, 150f, this);
									}
								}
								else
								{
									if (!fromClient)
									{
										agent2.movement.KnockBackRocket(agent2.hitByRocket, 150f, this);
									}
									agent2.hitByRocket = Vector3.zero;
								}
								if (this.agent.statusEffects.hasTrait("StompDamagesAgents") || (this.agent.agentName == "Bouncer" && this.agent.oma.superSpecialAbility))
								{
									this.damage = 10;
									if (this.agent.isPlayer == 0 || agent2.isPlayer == 0 || this.gc.pvp)
									{
										agent2.Damage(this, fromClient);
									}
								}
								if (this.gc.serverPlayer)
								{
									if (!agent2.preventStatusEffects)
									{
										if (!this.agent.invisible && agent2.movement.HasLOSAgent360(this.agent))
										{
											agent2.statusEffects.AddStatusEffect("Dizzy", this.agent, this.agent);
										}
										else
										{
											agent2.statusEffects.AddStatusEffect("Dizzy", null, this.agent);
										}
									}
								}
								else if (!agent2.preventStatusEffects)
								{
									if (!this.agent.invisible)
									{
										this.gc.playerAgent.objectMultAgent.CmdAddStatusEffectNPC(agent2.objectNetID, "Dizzy", this.agent.objectNetID, true, false, -1);
									}
									else
									{
										this.gc.playerAgent.objectMultAgent.CmdAddStatusEffectNPC(agent2.objectNetID, "Dizzy", 0U, true, false, -1);
									}
								}
								this.damage = 0;
							}
						}
						else if (this.explosionType == "MindControl")
						{
							if (this.agent != agent2 && !fromClient && this.agent.DontHitAlignedCheck(agent2))
							{
								agent2.relationships.MindControl(this.agent);
								if (!this.playedMindControlSuccess)
								{
									this.gc.audioHandler.Play(this, "MindControlSuccess");
									this.playedMindControlSuccess = true;
								}
							}
						}
						else if (this.explosionType == "FireBomb" && this.gc.serverPlayer && agent2.dead && !agent2.burnt && !agent2.disappeared && (agent2.isPlayer <= 0 || (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)) && !agent2.resurrect && !agent2.oma.bodyGuarded)
						{
							this.gc.spawnerMain.SpawnFire(agent2, agent2.go);
							agent2.statusEffects.ChangeHealth(0f);
						}
					}
					if (this.agent != null && !this.gc.serverPlayer && this.agent.localPlayer && agent2.isPlayer == 0)
					{
						this.agent.objectMultPlayfield.TempDisableNetworkTransform(agent2);
						if (agent2.hitByRocket == Vector3.zero)
						{
							Quaternion rotation2 = agent2.tr.rotation;
							Vector3 vector3 = this.tr.position - agent2.tr.position;
							vector3.Normalize();
							float num4 = Mathf.Atan2(vector3.y, vector3.x) * 57.29578f;
							agent2.tr.rotation = Quaternion.Euler(0f, 0f, num4);
							agent2.agentHelperTr.localRotation = Quaternion.identity;
							agent2.agentHelperTr.localPosition = Vector3.zero;
							agent2.agentHelperTr.localPosition = new Vector3(-10f, 0f, 0f);
							Vector3 position2 = agent2.agentHelperTr.position;
							agent2.agentHelperTr.localPosition = Vector3.zero;
							agent2.tr.rotation = rotation2;
							this.agent.objectMult.CmdExplosionHitObject2(agent2.objectNetID, this.explosionNetID, position2, 150, agent2.tr.position, agent2.rb.velocity);
							return;
						}
						Quaternion localRotation = this.explosionHelperTr.localRotation;
						this.explosionHelperTr.eulerAngles = agent2.hitByRocket;
						this.explosionHelperTr.localPosition = Vector3.zero;
						this.explosionHelperTr.localPosition = new Vector3(0f, 10f, 0f);
						Vector3 position3 = this.explosionHelperTr.position;
						this.explosionHelperTr.localPosition = Vector3.zero;
						this.explosionHelperTr.localRotation = localRotation;
						this.agent.objectMult.CmdExplosionHitObject2(agent2.objectNetID, this.explosionNetID, position3, 150, agent2.tr.position, agent2.rb.velocity);
						return;
					}
				}
			}
			else if (hitObject.CompareTag("Fire"))
			{
				Fire component = hitObject.GetComponent<Fire>();
				if (this.agent != null && !this.gc.serverPlayer && !this.agent.localPlayer && !this.mustHitOnServer)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (component != null && this.HasLOSExplosion(component.go) && this.explosionType == "Water")
				{
					component.DestroyMe();
					return;
				}
			}
			else if (hitObject.CompareTag("Wall"))
			{
				bool flag7 = this.HasLOSExplosion(hitObject);
				if (hitObject.name.Contains("Steel") && !this.destroySteel)
				{
					this.initialHitSteel = true;
				}
				else if ((!hitObject.name.Contains("Steel") || this.destroySteel) && flag7)
				{
					this.initialBreak = true;
					if (hitObject.name.Contains("Glass"))
					{
						this.initialHitGlass = true;
					}
				}
				if (this.agent != null && !this.gc.serverPlayer && !this.agent.localPlayer && !this.mustHitOnServer)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (this.explosionType == "FireBomb")
				{
					this.gc.tileInfo.GetTileData(hitObject.transform.position);
					if (hitObject.name.Contains("Wood"))
					{
						this.gc.spawnerMain.SpawnFire(this, hitObject);
					}
				}
				if (this.damage > 0)
				{
					if (hitObject.name.Contains("Steel") && !this.destroySteel)
					{
						this.initialHitSteel = true;
						return;
					}
					if ((!hitObject.name.Contains("Steel") || this.destroySteel) && flag7)
					{
						if (hitObject.name.Contains("Glass"))
						{
							this.initialHitGlass = true;
						}
						this.initialBreak = true;
						Door.freerAgent = this.agent;
						if (!this.mustSpawnOnClients)
						{
							this.tileInfo.DestroyWallTileAtPosition(hitObject.transform.position.x, hitObject.transform.position.y, true, this.agent);
						}
						else
						{
							this.tileInfo.DestroyWallTileAtPosition(hitObject.transform.position.x, hitObject.transform.position.y, true, this.gc.playerAgent);
						}
						if (this.explosionType == "Normal")
						{
							this.gc.audioHandler.Play(this, "WallDestroy");
							if (hitObject.name.Contains("Glass"))
							{
								this.gc.audioHandler.Play(this, "WallDestroyGlass");
							}
							this.playedSound = true;
						}
						hitObject.layer = 1;
						hitObject.GetComponent<GraphUpdateScene>().Apply();
						this.gc.spawnerMain.SpawnNoise(hitObject.transform.position, 1f, null, null, this.agent);
						this.SpawnNoiseIfNotSpawned();
						if (!hitObject.name.Contains("Border"))
						{
							this.gc.stats.AddDestructionQuestPoints();
						}
						if (this.agent != null)
						{
							if (!this.noOwnCheck)
							{
								this.gc.OwnCheck(this.agent, hitObject, "Explosion", 0);
							}
							if (this.agent.isPlayer > 0)
							{
								if (this.agent.localPlayer)
								{
									this.gc.stats.AddToStat(this.agent, "Destruction", 1);
									return;
								}
								if (this.sourceObject != null && this.sourceObject.isItem)
								{
									this.agent.objectMult.RpcAddToStatInt("Destruction", 1);
								}
							}
						}
					}
				}
			}
		}
	}

	private IEnumerator Testt(string myExplosionType)
	{
		Explosion.exploTest = true;
		yield return null;
		Explosion.exploTest = false;
		float num = 3.28f;
		if (myExplosionType == "Big")
		{
			num = 4.64f;
		}
		else if (myExplosionType == "Huge")
		{
			num = 11.04f;
		}
		Bounds bounds = new Bounds(this.tr.position, new Vector3(num, num, 0f));
		AstarPath.active.UpdateGraphs(bounds);
		yield break;
	}

	public void TileHit()
	{
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		int num = 0;
		if (this.explosionType == "Normal")
		{
			num = 8;
		}
		else if (this.explosionType == "Big")
		{
			num = 12;
		}
		else if (this.explosionType == "Huge")
		{
			num = 32;
		}
		if (num > 0)
		{
			for (int i = tileData.posX - num; i < tileData.posX + num; i++)
			{
				for (int j = tileData.posY - num; j < tileData.posY + num; j++)
				{
					if (this.gc.tileInfo.IsOverlapping(new Vector2((float)i * 0.64f, (float)j * 0.64f), "Explosion"))
					{
						this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3((float)i * 0.64f, (float)j * 0.64f, 0f)), this.agent);
					}
				}
			}
		}
	}

	private void Update()
	{
		this.timeLeft -= Time.deltaTime;
		if (this.timeLeft <= 0f)
		{
			this.DestroyMe();
		}
	}

	private void FixedUpdate()
	{
		if (this.canHit > 0f)
		{
			this.canHit -= Time.deltaTime;
		}
	}

	private void LateUpdate()
	{
		Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y, -2f + this.tr.position.y * 100f / 100000f);
		this.tr.position = vector;
	}
}
