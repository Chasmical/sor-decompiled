using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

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
		this.explosionType = string.Empty;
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
		switch (text)
		{
		case "Normal":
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
			break;
		case "Big":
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
			GameObject gameObject = this.gc.spawnerMain.SpawnParticleEffect("Explosion", this.tr.position, 0f);
			gameObject.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
			bool flag = false;
			if (!this.gc.multiplayerMode)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.tr.position) < 13.44f)
					{
						flag = true;
					}
				}
				if (this.sourceObject != null && this.sourceObject.objectName == "RemoteBomb")
				{
					flag = false;
				}
			}
			if (flag && this.gc.sessionDataBig.slowMotionCinematic)
			{
				this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.5f, 0.8f));
			}
			this.gc.FreezeFrames(2);
			if (this.agent != null && (this.agent.statusEffects.hasTrait("ExplosionsBreakEverything") || (this.agent.oma.superSpecialAbility && this.agent.agentName == "Demolitionist")))
			{
				this.destroySteel = true;
			}
			break;
		}
		case "Huge":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.damage = 200;
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 5.12f;
			GameObject gameObject2 = this.gc.spawnerMain.SpawnParticleEffect("Explosion", this.tr.position, 0f);
			gameObject2.transform.localScale = new Vector3(2f, 2f, 2f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
			bool flag = false;
			if (!this.gc.multiplayerMode)
			{
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					if (Vector2.Distance(this.gc.playerAgentList[j].tr.position, this.tr.position) < 13.44f)
					{
						flag = true;
					}
				}
			}
			if (flag && this.gc.sessionDataBig.slowMotionCinematic)
			{
				this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.8f));
			}
			this.gc.FreezeFrames(2);
			this.destroySteel = true;
			break;
		}
		case "Ridiculous":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = false;
			GameObject gameObject3 = this.gc.spawnerMain.SpawnParticleEffect("Explosion", this.tr.position, 0f);
			gameObject3.transform.localScale = new Vector3(15f, 15f, 15f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
			if (this.gc.sessionDataBig.slowMotionCinematic)
			{
				this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.2f, 0.8f));
			}
			break;
		}
		case "EMP":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.92f;
			GameObject gameObject4 = this.gc.spawnerMain.SpawnParticleEffect("ExplosionEMP", this.tr.position, 0f);
			gameObject4.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
			this.gc.FreezeFrames(1);
			break;
		}
		case "Knocker":
			base.StartCoroutine(this.SpawnNoiseLate());
			break;
		case "Dizzy":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.92f;
			GameObject gameObject5 = this.gc.spawnerMain.SpawnParticleEffect("ExplosionDizzy", this.tr.position, 0f);
			gameObject5.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
			this.gc.FreezeFrames(1);
			break;
		}
		case "Warp":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.92f;
			GameObject gameObject6 = this.gc.spawnerMain.SpawnParticleEffect("ExplosionWarp", this.tr.position, 0f);
			gameObject6.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Explosion");
			this.gc.FreezeFrames(1);
			break;
		}
		case "Water":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.28f;
			GameObject gameObject7 = this.gc.spawnerMain.SpawnParticleEffect("WaterExplosion", this.tr.position, 0f);
			base.StartCoroutine(this.SpillLiquidLate());
			break;
		}
		case "Slime":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.28f;
			GameObject gameObject8 = this.gc.spawnerMain.SpawnParticleEffect("SlimeExplosion", this.tr.position, 0f);
			base.StartCoroutine(this.SpillLiquidLate());
			break;
		}
		case "Ooze":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.28f;
			GameObject gameObject9 = this.gc.spawnerMain.SpawnParticleEffect("OozeExplosion", this.tr.position, 0f);
			break;
		}
		case "FireBomb":
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.28f;
			if (this.gc.serverPlayer)
			{
				base.StartCoroutine(this.SpawnFiresLate());
			}
			break;
		case "PowerSap":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			this.circleCollider2D.radius = 1.92f;
			GameObject gameObject10 = this.gc.spawnerMain.SpawnParticleEffect("ExplosionPowerSap", this.tr.position, 0f);
			gameObject10.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "PowerSap");
			this.gc.FreezeFrames(1);
			break;
		}
		case "Stomp":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			bool flag2 = false;
			if (this.agent != null && (this.agent.statusEffects.hasTrait("BiggerStompRadius") || (this.agent.oma.superSpecialAbility && this.agent.agentName == "Bouncer")))
			{
				flag2 = true;
			}
			if (flag2)
			{
				this.circleCollider2D.radius = 3.4f;
			}
			else
			{
				this.circleCollider2D.radius = 2.6f;
			}
			GameObject gameObject11 = this.gc.spawnerMain.SpawnParticleEffect("ExplosionStomp", this.tr.position, 0f);
			gameObject11.transform.localScale = new Vector3(2f, 2f, 2f);
			this.gc.FreezeFrames(1);
			break;
		}
		case "MindControl":
		{
			base.StartCoroutine(this.SpawnNoiseLate());
			base.StartCoroutine(this.PlaySoundAfterTick());
			this.circleCollider2D.enabled = true;
			bool flag2 = false;
			if (this.agent != null && (this.agent.statusEffects.hasTrait("BiggerMindControlRadius") || (this.agent.oma.superSpecialAbility && this.agent.agentName == "Alien")))
			{
				flag2 = true;
			}
			if (flag2)
			{
				this.circleCollider2D.radius = 2.4f;
			}
			else
			{
				this.circleCollider2D.radius = 1.92f;
			}
			GameObject gameObject12 = this.gc.spawnerMain.SpawnParticleEffect("ExplosionMindControl", this.tr.position, 0f);
			gameObject12.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "PowerSap");
			this.gc.FreezeFrames(1);
			break;
		}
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
		else if (!(this.explosionType == "Slime") || this.gc.serverPlayer)
		{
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
		List<Vector2> firePositions = new List<Vector2>();
		List<Vector2> firePositions2 = new List<Vector2>();
		firePositions.Add(new Vector2(this.tr.position.x, this.tr.position.y));
		firePositions.Add(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y));
		firePositions.Add(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y + 0.64f));
		firePositions.Add(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f));
		firePositions.Add(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y + 0.64f));
		firePositions.Add(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y));
		firePositions.Add(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y - 0.64f));
		firePositions.Add(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f));
		firePositions.Add(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y - 0.64f));
		Collider2D[] hitsAlloc = new Collider2D[10];
		for (int i = 0; i < firePositions.Count; i++)
		{
			if (this.HasLOSExplosion(firePositions[i]))
			{
				int num = Physics2D.OverlapPointNonAlloc(firePositions[i], hitsAlloc);
				bool flag = true;
				for (int j = 0; j < num; j++)
				{
					Collider2D collider2D = hitsAlloc[j];
					if (collider2D.CompareTag("Fire") || collider2D.CompareTag("ObjectReal") || collider2D.CompareTag("ObjectRealSprite") || collider2D.CompareTag("Hole") || collider2D.CompareTag("ConveyorBelt") || collider2D.CompareTag("Water"))
					{
						flag = false;
						break;
					}
					if (collider2D.CompareTag("Wall"))
					{
						TileData tileData = this.gc.tileInfo.GetTileData(collider2D.transform.position);
						if (tileData.wallMaterial != wallMaterialType.Wood)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					firePositions2.Add(firePositions[i]);
				}
			}
		}
		for (int k = 0; k < firePositions2.Count; k++)
		{
			Vector2 vector = firePositions2[k];
			int num2 = global::UnityEngine.Random.Range(k, firePositions2.Count);
			firePositions2[k] = firePositions2[num2];
			firePositions2[num2] = vector;
		}
		int numFires = 0;
		if (firePositions2.Count < 5)
		{
			numFires = firePositions2.Count;
		}
		else
		{
			numFires = global::UnityEngine.Random.Range(4, firePositions2.Count);
		}
		for (int l = 0; l < numFires; l++)
		{
			try
			{
				this.gc.spawnerMain.SpawnFire(this, firePositions2[l], true);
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
		float num = Vector2.Angle(vector, this.explosionHelperTr.right);
		RaycastHit2D[] array;
		if (this.damage > 0)
		{
			array = Physics2D.RaycastAll(this.explosionHelperTr.position, vector.normalized, 13.44f, this.myLayerMask);
		}
		else
		{
			array = Physics2D.RaycastAll(this.explosionHelperTr.position, vector.normalized, 13.44f, this.myLayerMaskOther);
		}
		float num2 = 1000000f;
		foreach (RaycastHit2D raycastHit2D in array)
		{
			bool flag = false;
			if (this.destroySteel && raycastHit2D.collider.name.Contains("Steel"))
			{
				flag = true;
			}
			if (raycastHit2D.collider.CompareTag("Wall") && ((raycastHit2D.collider.name.Contains("Steel") && !flag) || this.damage == 0) && Vector2.Distance(this.explosionHelperTr.position, raycastHit2D.collider.transform.position) < num2)
			{
				num2 = Vector2.Distance(this.explosionHelperTr.position, raycastHit2D.collider.transform.position);
			}
			if (raycastHit2D.collider.CompareTag("ObjectReal"))
			{
				ObjectReal component = raycastHit2D.collider.GetComponent<ObjectReal>();
				bool flag2 = false;
				if (component.objectName == "Window")
				{
					Window window = (Window)component;
					if (!window.hitWindowOnce)
					{
						flag2 = true;
					}
				}
				if (component.objectName == "Door")
				{
					Door door = (Door)component;
					flag2 = door.doorType == "Hard" && this.explosionType != "EMP" && this.explosionType != "PowerSap" && this.explosionType != "Stomp" && this.explosionType != "Big" && this.explosionType != "Huge" && this.explosionType != "Ridiculous" && !this.destroySteel;
				}
				if (component.objectName == "LockdownWall")
				{
					flag2 = true;
				}
				if (flag2 && Vector2.Distance(this.explosionHelperTr.position, raycastHit2D.collider.transform.position) < num2)
				{
					num2 = raycastHit2D.distance;
				}
			}
		}
		return Vector2.Distance(myPosition, this.explosionHelperTr.position) < num2;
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
					if (hitObject.CompareTag("AgentSprite"))
					{
						Agent agent = hitObject.GetComponent<ObjectSprite>().agent;
						if (agent.localPlayer)
						{
							flag2 = true;
						}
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
						Agent agent2 = hitObject.GetComponent<ObjectSprite>().agent;
						if (this.gc.serverPlayer && !this.agent.localPlayer && this.agent.isPlayer != 0 && agent2.localPlayer)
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
								this.agent.objectMult.CallCmdMakeNonFunctional(objectReal.objectNetID);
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
							if (this.agent.statusEffects.hasTrait("Rechargeable") || this.agent.statusEffects.hasTrait("Rechargeable2"))
							{
								this.agent.statusEffects.AddStatusEffect("ChargeLevel4", true, true);
							}
							if (this.agent.electronic)
							{
								if (this.agent.statusEffects.hasTrait("MoreHealthFromPowerSap") || (this.agent.agentName == "RobotPlayer" && this.agent.oma.superSpecialAbility))
								{
									this.agent.statusEffects.ChangeHealth(40f);
								}
								else
								{
									this.agent.statusEffects.ChangeHealth(25f);
								}
							}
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
						this.agent.objectMult.CallCmdExplosionHitObject(objectReal.objectNetID, this.explosionNetID);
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
						this.agent.objectMultPlayfield.TempDisableNetworkTransform(item);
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
						this.agent.objectMult.CallCmdExplosionHitObject2(item.objectNetID, this.explosionNetID, position, 300, item.tr.position);
					}
				}
			}
			else if (hitObject.CompareTag("AgentSprite"))
			{
				Agent agent3 = hitObject.GetComponent<ObjectSprite>().agent;
				if (this.gc.levelType == "Tutorial" && this.realSource != null && this.realSource.objectName == "Television")
				{
					return;
				}
				if (this.gc.serverPlayer && this.agent == null && agent3.isPlayer > 0 && !agent3.localPlayer && !this.mustHitOnServer && !flag)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (this.gc.multiplayerMode && this.agent != null)
				{
					if (!this.mustHitOnServer && !flag)
					{
						if (this.gc.serverPlayer && this.agent.isPlayer > 0 && !this.agent.localPlayer && agent3.isPlayer > 0 && !agent3.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (this.gc.serverPlayer && this.agent.localPlayer && agent3.isPlayer > 0 && !agent3.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (this.gc.serverPlayer && this.agent.isPlayer == 0 && agent3.isPlayer > 0 && !agent3.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (!this.gc.serverPlayer && this.agent.isPlayer == 0 && !agent3.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (!this.gc.serverPlayer && this.agent.isPlayer > 0 && !this.agent.localPlayer && !agent3.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
						if (!this.gc.serverPlayer && this.agent.localPlayer && agent3.isPlayer != 0 && !agent3.localPlayer)
						{
							this.FakeHit(hitObject);
							return;
						}
					}
					if (!this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer && agent3.isPlayer != 0 && !agent3.localPlayer)
					{
						this.FakeHit(hitObject);
						return;
					}
				}
				if ((this.HasLOSExplosion(agent3.go) || this.explosionType == "Stomp") && !agent3.ghost && !this.gc.cinematic && (!(this.agent == agent3) || !this.agent.statusEffects.hasTrait("ExplosionsDontDamageCauser") || (!(this.explosionType == "Normal") && !(this.explosionType == "Big") && !(this.explosionType == "Huge") && !(this.explosionType == "Ridiculous"))))
				{
					if (this.damage > 0 && (this.explosionType == "Normal" || this.explosionType == "Big" || this.explosionType == "Huge" || this.explosionType == "Ridiculous"))
					{
						agent3.Damage(this, fromClient);
						if (agent3.hitByRocket == Vector3.zero)
						{
							if (!fromClient)
							{
								agent3.movement.KnockBack(base.gameObject, 150f, this);
							}
						}
						else
						{
							if (!fromClient)
							{
								agent3.movement.KnockBackRocket(agent3.hitByRocket, 150f, this);
							}
							agent3.hitByRocket = Vector3.zero;
						}
					}
					else if (this.explosionType == "Dizzy")
					{
						if (!agent3.statusEffects.hasStatusEffect("ResistGas"))
						{
							if (!this.agent.invisible)
							{
								agent3.statusEffects.AddStatusEffect("Dizzy", this.agent, this.agent);
							}
							else
							{
								agent3.statusEffects.AddStatusEffect("Dizzy", null, this.agent);
							}
						}
					}
					else if (this.explosionType == "Warp")
					{
						if (!agent3.dead)
						{
							if (agent3.isPlayer == 0)
							{
								relStatus relCode = agent3.relationships.GetRelCode(this.agent);
								if ((relCode == relStatus.Neutral || relCode == relStatus.Friendly || relCode == relStatus.Annoyed) && agent3.movement.HasLOSAgent(this.agent) && Vector2.Distance(this.agent.tr.position, agent3.tr.position) <= agent3.LOSRange / this.agent.hardToSeeFromDistance && !this.agent.invisible)
								{
									agent3.relationships.SetRel(this.agent, "Hateful");
									agent3.relationships.AddRelHate(this.agent, 5);
								}
							}
							Vector3 vector2 = Vector3.zero;
							int num3 = 0;
							do
							{
								vector2 = this.gc.tileInfo.FindRandLocation(agent3, false, true);
								num3++;
							}
							while (Vector2.Distance(vector2, this.agent.tr.position) < 20f && num3 < 10);
							if (vector2 == Vector3.zero)
							{
								vector2 = agent3.tr.position;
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
							agent3.SetRunBackToPosition(true);
							if (agent3.prisoner != 0 && agent3.startingChunk != 0)
							{
								for (int i = 0; i < this.gc.objectRealList.Count; i++)
								{
									ObjectReal objectReal2 = this.gc.objectRealList[i];
									if (objectReal2.startingChunk == agent3.startingChunk && objectReal2.prisonObject == agent3.prisoner && objectReal2.objectName == "Door")
									{
										Door component = objectReal2.GetComponent<Door>();
										component.FreeAgentNoOpen(agent3, this.agent);
										break;
									}
								}
							}
							agent3.Teleport(vector2);
							if (agent3.isPlayer != 0 && agent3.localPlayer)
							{
								agent3.agentCamera.fastLerpTime = 1f;
							}
							this.gc.audioHandler.Play(agent3, "SpawnOnClients");
						}
					}
					else if (!(this.explosionType == "Water"))
					{
						if (this.explosionType == "Slime")
						{
							agent3.statusEffects.AddStatusEffect("Poisoned", this.agent, this.agent);
						}
						else if (this.explosionType == "EMP")
						{
							if (agent3.killerRobot || agent3.copBot || agent3.electronic)
							{
								if (agent3.killerRobot)
								{
									agent3.statusEffects.AddStatusEffect("Paralyzed", true, true);
								}
								if (agent3.killerRobot)
								{
									this.damage = 100;
								}
								else
								{
									this.damage = 30;
								}
								agent3.Damage(this, fromClient);
								this.damage = 0;
							}
							else if (agent3.slaveOwners.Count > 0 && this.gc.serverPlayer)
							{
								if (agent3 != null && this.agent != null && agent3.relationships.GetRel(this.agent) != "Aligned" && agent3.isPlayer == 0)
								{
									agent3.relationships.SetRel(this.agent, "Loyal");
								}
								foreach (Agent agent4 in agent3.slaveOwners)
								{
									if (agent4.movement.HasLOSObjectNormal(this.agent))
									{
										agent4.relationships.SetRel(this.agent, "Hateful");
										agent4.relationships.SetRelHate(this.agent, 5);
									}
									agent4.gc.spawnerMain.SpawnDanger(agent4, "Targeted", "Huge", agent3);
									agent4.relationships.SetRel(agent3, "Hateful");
									agent4.relationships.SetRelHate(agent3, 5);
									agent3.relationships.SetRel(agent4, "Neutral");
								}
								agent3.agentInteractions.FreeSlave(agent3);
								foreach (InvItem invItem in agent3.inventory.InvItemList)
								{
									if (invItem.invItemName == "SlaveHelmet")
									{
										agent3.inventory.DestroyItem(invItem);
										break;
									}
								}
								this.gc.audioHandler.Play(agent3, "Hack");
								this.gc.spawnerMain.SpawnParticleEffect("Hack", agent3.tr.position, 0f);
							}
						}
						else if (this.explosionType == "PowerSap")
						{
							if (this.agent != agent3 && !fromClient)
							{
								if (agent3.slaveOwners.Count > 0)
								{
									if (this.gc.serverPlayer)
									{
										if (agent3 != null && this.agent != null && agent3.relationships.GetRel(this.agent) != "Aligned" && agent3.isPlayer == 0)
										{
											agent3.relationships.SetRel(this.agent, "Loyal");
										}
										foreach (Agent agent5 in agent3.slaveOwners)
										{
											if (this.agent.agentInteractions.SlaveFreeHostile(agent5, this.agent, true))
											{
												agent5.relationships.SetRel(this.agent, "Hateful");
												agent5.relationships.SetRelHate(this.agent, 5);
											}
											agent5.gc.spawnerMain.SpawnDanger(agent5, "Targeted", "Huge", agent3);
											agent5.relationships.SetRel(agent3, "Hateful");
											agent5.relationships.SetRelHate(agent3, 5);
											agent3.relationships.SetRel(agent5, "Neutral");
										}
										agent3.agentInteractions.FreeSlave(agent3);
										foreach (InvItem invItem2 in agent3.inventory.InvItemList)
										{
											if (invItem2.invItemName == "SlaveHelmet")
											{
												agent3.inventory.DestroyItem(invItem2);
												break;
											}
										}
										this.gc.audioHandler.Play(agent3, "Hack");
										this.gc.spawnerMain.SpawnParticleEffect("Hack", agent3.tr.position, 0f);
									}
									else if (this.agent.isPlayer != 0)
									{
										this.agent.objectMult.CallCmdFreeSlave(agent3.objectNetID);
									}
									if (this.agent.isPlayer == 0 || agent3.isPlayer == 0 || this.gc.pvp)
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
											}
											else
											{
												this.agent.statusEffects.ChangeHealth(25f);
											}
										}
									}
								}
								else if (this.agent.DontHitAlignedCheck(agent3))
								{
									if (agent3.underWater)
									{
										this.damage = 200;
									}
									else if (agent3.curTileData.spillWater)
									{
										this.damage = 15;
									}
									else
									{
										this.damage = 8;
									}
									if ((agent3.killerRobot || agent3.copBot || agent3.electronic) && this.damage != 200)
									{
										if (agent3.killerRobot)
										{
											agent3.statusEffects.AddStatusEffect("Paralyzed", true, true);
										}
										if (agent3.killerRobot)
										{
											this.damage = 100;
										}
										else
										{
											this.damage = 30;
										}
										if (this.agent.isPlayer == 0 || agent3.isPlayer == 0 || this.gc.pvp)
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
												}
												else
												{
													this.agent.statusEffects.ChangeHealth(25f);
												}
											}
										}
									}
									if ((this.agent.statusEffects.hasTrait("MoreDamagePowerSap") || (this.agent.agentName == "RobotPlayer" && this.agent.oma.superSpecialAbility)) && this.damage != 200)
									{
										this.damage *= 3;
									}
									if (this.agent.isPlayer == 0 || agent3.isPlayer == 0 || this.gc.pvp)
									{
										agent3.Damage(this, fromClient);
									}
									if (this.damage != 200)
									{
										if (agent3.hitByRocket == Vector3.zero)
										{
											if (!fromClient)
											{
												agent3.movement.KnockBack(base.gameObject, 150f, this);
											}
										}
										else
										{
											if (!fromClient)
											{
												agent3.movement.KnockBackRocket(agent3.hitByRocket, 150f, this);
											}
											agent3.hitByRocket = Vector3.zero;
										}
										if (this.gc.serverPlayer)
										{
											if (this.gc.percentChance(25) && !agent3.preventStatusEffects)
											{
												if (!this.agent.invisible)
												{
													agent3.statusEffects.AddStatusEffect("Dizzy", this.agent, this.agent);
												}
												else
												{
													agent3.statusEffects.AddStatusEffect("Dizzy", null, this.agent);
												}
											}
										}
										else if (this.gc.percentChance(25) && !agent3.preventStatusEffects)
										{
											if (!this.agent.invisible)
											{
												this.gc.playerAgent.objectMultAgent.CallCmdAddStatusEffectNPC(agent3.objectNetID, "Dizzy", this.agent.objectNetID, true, false, -1);
											}
											else
											{
												this.gc.playerAgent.objectMultAgent.CallCmdAddStatusEffectNPC(agent3.objectNetID, "Dizzy", NetworkInstanceId.Invalid, true, false, -1);
											}
										}
									}
									this.damage = 0;
								}
							}
						}
						else if (this.explosionType == "Stomp")
						{
							if (this.agent != agent3 && !fromClient && this.agent.DontHitAlignedCheck(agent3) && !agent3.jumped && !agent3.underWater && !agent3.fellInHole)
							{
								this.damage = 0;
								if (agent3.hitByRocket == Vector3.zero)
								{
									if (!fromClient)
									{
										agent3.movement.KnockBack(base.gameObject, 150f, this);
									}
								}
								else
								{
									if (!fromClient)
									{
										agent3.movement.KnockBackRocket(agent3.hitByRocket, 150f, this);
									}
									agent3.hitByRocket = Vector3.zero;
								}
								if (this.agent.statusEffects.hasTrait("StompDamagesAgents") || (this.agent.agentName == "Bouncer" && this.agent.oma.superSpecialAbility))
								{
									this.damage = 10;
									if (this.agent.isPlayer == 0 || agent3.isPlayer == 0 || this.gc.pvp)
									{
										agent3.Damage(this, fromClient);
									}
								}
								if (this.gc.serverPlayer)
								{
									if (!agent3.preventStatusEffects)
									{
										if (!this.agent.invisible && agent3.movement.HasLOSAgent360(this.agent))
										{
											agent3.statusEffects.AddStatusEffect("Dizzy", this.agent, this.agent);
										}
										else
										{
											agent3.statusEffects.AddStatusEffect("Dizzy", null, this.agent);
										}
									}
								}
								else if (!agent3.preventStatusEffects)
								{
									if (!this.agent.invisible)
									{
										this.gc.playerAgent.objectMultAgent.CallCmdAddStatusEffectNPC(agent3.objectNetID, "Dizzy", this.agent.objectNetID, true, false, -1);
									}
									else
									{
										this.gc.playerAgent.objectMultAgent.CallCmdAddStatusEffectNPC(agent3.objectNetID, "Dizzy", NetworkInstanceId.Invalid, true, false, -1);
									}
								}
								this.damage = 0;
							}
						}
						else if (this.explosionType == "MindControl")
						{
							if (this.agent != agent3 && !fromClient)
							{
								agent3.relationships.MindControl(this.agent);
								if (!this.playedMindControlSuccess)
								{
									this.gc.audioHandler.Play(this, "MindControlSuccess");
									this.playedMindControlSuccess = true;
								}
							}
						}
						else if (this.explosionType == "FireBomb" && this.gc.serverPlayer && agent3.dead && !agent3.burnt && !agent3.disappeared && (agent3.isPlayer <= 0 || (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)) && !agent3.resurrect && !agent3.oma.bodyGuarded)
						{
							this.gc.spawnerMain.SpawnFire(agent3, agent3.go);
							agent3.statusEffects.ChangeHealth(0f);
						}
					}
					if (this.agent != null && !this.gc.serverPlayer && this.agent.localPlayer && agent3.isPlayer == 0)
					{
						this.agent.objectMultPlayfield.TempDisableNetworkTransform(agent3);
						if (agent3.hitByRocket == Vector3.zero)
						{
							Quaternion rotation2 = agent3.tr.rotation;
							Vector3 vector3 = this.tr.position - agent3.tr.position;
							vector3.Normalize();
							float num4 = Mathf.Atan2(vector3.y, vector3.x) * 57.29578f;
							agent3.tr.rotation = Quaternion.Euler(0f, 0f, num4);
							agent3.agentHelperTr.localRotation = Quaternion.identity;
							agent3.agentHelperTr.localPosition = Vector3.zero;
							agent3.agentHelperTr.localPosition = new Vector3(-10f, 0f, 0f);
							Vector3 position2 = agent3.agentHelperTr.position;
							agent3.agentHelperTr.localPosition = Vector3.zero;
							agent3.tr.rotation = rotation2;
							this.agent.objectMult.CallCmdExplosionHitObject2(agent3.objectNetID, this.explosionNetID, position2, 150, agent3.tr.position);
						}
						else
						{
							Quaternion localRotation = this.explosionHelperTr.localRotation;
							this.explosionHelperTr.eulerAngles = agent3.hitByRocket;
							this.explosionHelperTr.localPosition = Vector3.zero;
							this.explosionHelperTr.localPosition = new Vector3(0f, 10f, 0f);
							Vector3 position3 = this.explosionHelperTr.position;
							this.explosionHelperTr.localPosition = Vector3.zero;
							this.explosionHelperTr.localRotation = localRotation;
							this.agent.objectMult.CallCmdExplosionHitObject2(agent3.objectNetID, this.explosionNetID, position3, 150, agent3.tr.position);
						}
					}
				}
			}
			else if (hitObject.CompareTag("Fire"))
			{
				Fire component2 = hitObject.GetComponent<Fire>();
				if (this.agent != null && !this.gc.serverPlayer && !this.agent.localPlayer && !this.mustHitOnServer)
				{
					this.FakeHit(hitObject);
					return;
				}
				if (component2 != null && this.HasLOSExplosion(component2.go) && this.explosionType == "Water")
				{
					component2.DestroyMe();
				}
			}
			else if (hitObject.CompareTag("Wall"))
			{
				bool flag6 = this.HasLOSExplosion(hitObject);
				if (hitObject.name.Contains("Steel") && !this.destroySteel)
				{
					this.initialHitSteel = true;
				}
				else if ((!hitObject.name.Contains("Steel") || this.destroySteel) && flag6)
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
					TileData tileData = this.gc.tileInfo.GetTileData(hitObject.transform.position);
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
					}
					else if ((!hitObject.name.Contains("Steel") || this.destroySteel) && flag6)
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
								}
								else if (this.sourceObject != null && this.sourceObject.isItem)
								{
									this.agent.objectMult.CallRpcAddToStatInt("Destruction", 1);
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
		float myBounds = 3.28f;
		if (myExplosionType == "Big")
		{
			myBounds = 4.64f;
		}
		else if (myExplosionType == "Huge")
		{
			myBounds = 11.04f;
		}
		Bounds bounds = new Bounds(this.tr.position, new Vector3(myBounds, myBounds, 0f));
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
