using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Fire : PlayfieldObject
{
	public Agent agent;

	public bool hasAgent;

	public int fireID;

	public int fireNetID;

	public int damage;

	public List<GameObject> objectList = new List<GameObject>();

	public TileInfo tileInfo;

	public GameObject burningObject;

	[SyncVar]
	public NetworkInstanceId burningObjectID;

	public bool hasBurningObject;

	public bool itemFire;

	public ObjectReal objectReal;

	public float timeLeft;

	public float timeToOilSpreadBase;

	public float timeToOilSpread;

	public int oilFireTime;

	public bool fireHasSpread;

	public GameObject particles;

	[SyncVar]
	public bool destroying;

	public bool destroyingOnClient;

	public int generation;

	[SyncVar]
	public int timesDamaged;

	public bool noObject;

	public bool mustDestroy;

	public bool agentDestroyed;

	public bool destroyNow;

	[SyncVar]
	public Vector3 fireParticlesPosition;

	public bool clientDestroyed;

	public Transform ownCheckWallHelper;

	public bool neverGoOut;

	public PlayfieldObject pathingHelper;

	public bool canSpread;

	public PlayfieldObject sourceObject;

	public bool getOut;

	public static List<Agent> recentlyHitAgents;

	public int wallOwner;

	public int wallStartingChunk;

	public bool hasSpreadOil;

	public bool burningObjectAgent;

	public bool burningObjectItem;

	public bool burningObjectObjectReal;

	public bool burningObjectWall;

	public GameObject burningObjectWallGo;

	public bool puttingOutFire;

	public Agent objectAgent;

	public bool hasObjectAgent;

	public TileData curTileData;

	public int numOwnChecks;

	public static List<Agent> AgentCollisions = new List<Agent>();

	protected override void Awake()
	{
		base.Awake();
		this.playfieldObjectType = "Fire";
		base.NetworkobjectName = "Fire";
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		this.playfieldObjectFire = this;
		this.isFire = true;
	}

	public void RecycleAwakeClient()
	{
		this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
	}

	private void OnEnable()
	{
		if (!this.gc.serverPlayer)
		{
			this.DoEnable();
		}
	}

	public void DoEnable()
	{
		this.timeLeft = 10f;
		this.timeToOilSpreadBase = 0.25f;
		this.timeToOilSpread = this.timeToOilSpreadBase;
		this.go.layer = 23;
		this.agent = null;
		this.hasAgent = false;
		this.fireID = 0;
		this.fireNetID = -1;
		this.damage = 10;
		this.generation = 0;
		this.NetworktimesDamaged = 0;
		this.objectList.Clear();
		this.burningObject = null;
		this.NetworkburningObjectID = NetworkInstanceId.Invalid;
		this.hasBurningObject = false;
		this.itemFire = false;
		this.fireHasSpread = false;
		this.Networkdestroying = false;
		this.destroyingOnClient = false;
		this.particles = null;
		this.gc.firesList.Add(this);
		this.ownCheckWallHelper = this.tr.Find("OwnCheckWallHelper").transform;
		this.noObject = false;
		this.objectReal = null;
		this.mustDestroy = false;
		this.agentDestroyed = false;
		this.destroyNow = false;
		this.danger = null;
		this.clientDestroyed = false;
		this.neverGoOut = false;
		this.oilFireTime = 0;
		this.pathingHelper.gameObject.SetActive(false);
		this.canSpread = true;
		this.sourceObject = null;
		this.getOut = false;
		this.hasSpreadOil = false;
		this.burningObjectAgent = false;
		this.burningObjectItem = false;
		this.burningObjectObjectReal = false;
		this.burningObjectWall = false;
		this.burningObjectWallGo = null;
		this.puttingOutFire = false;
		base.NetworkstartingChunk = 0;
		this.startingChunkReal = null;
		this.hasStartingChunkReal = false;
		this.objectAgent = null;
		this.hasObjectAgent = false;
		this.wallOwner = -1;
		this.wallStartingChunk = -1;
		this.numOwnChecks = 0;
		Fire.recentlyHitAgents = new List<Agent>();
		this.curTileData = this.gc.tileInfo.GetTileData(this.tr.position);
		if (!this.gc.serverPlayer)
		{
			this.SetParticlesAndLight();
		}
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.SetBurningObject());
		}
	}

	private void OnDisable()
	{
		this.gc.firesList.Remove(this);
		this.burningObject = null;
		this.hasBurningObject = false;
		base.CancelInvoke();
	}

	private void Start()
	{
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		this.tileInfo = GameController.gameController.tileInfo;
		base.NetworkobjectName = "Fire";
		if (this.gc.multiplayerMode)
		{
			this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
		}
	}

	private IEnumerator SetBurningObject()
	{
		yield return null;
		if (this.burningObjectID != NetworkInstanceId.Invalid)
		{
			this.burningObject = ClientScene.FindLocalObject(this.burningObjectID);
			if (this.burningObject != null)
			{
				this.hasBurningObject = true;
				this.DetermineBurningObjectType();
			}
		}
		yield break;
	}

	public void DetermineBurningObjectType()
	{
		if (this.burningObject.CompareTag("Agent"))
		{
			this.burningObjectAgent = true;
		}
		else if (this.burningObject.CompareTag("Item"))
		{
			this.burningObjectItem = true;
			this.gc.audioHandler.Play(this, "ObjectOnFire");
		}
		else if (this.burningObject.CompareTag("ObjectReal"))
		{
			this.burningObjectObjectReal = true;
		}
		else if (this.burningObject.CompareTag("Wall"))
		{
			this.burningObjectWall = true;
		}
	}

	public void SetParticlesAndLight()
	{
		if (!this.destroying)
		{
			this.particles = this.tr.Find("P_Fire").gameObject;
			this.particles.GetComponent<ParticleSystem>().Play();
			this.gc.audioHandler.Play(this, "FirePersist");
			this.lightTemp = this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Fire");
		}
	}

	public IEnumerator DoOwnChecks()
	{
		while (!this.destroying)
		{
			if (this.hasBurningObject && this.hasAgent && (!this.agent.firefighter || (this.numOwnChecks <= 4 && this.generation == 0 && this.numOwnChecks != 0)))
			{
				this.gc.OwnCheck(this.agent, this.burningObject, "Fire", 0, this);
			}
			this.numOwnChecks++;
			yield return new WaitForSeconds(0.2f);
		}
		yield break;
	}

	public IEnumerator DoOwnCheckPositions()
	{
		while (!this.destroying)
		{
			if (this.hasAgent && (!this.agent.firefighter || (this.numOwnChecks <= 4 && this.generation == 0 && this.numOwnChecks != 0)))
			{
				this.gc.OwnCheckPosition(this.agent, this.curPosition, 0);
			}
			this.numOwnChecks++;
			yield return new WaitForSeconds(0.2f);
		}
		yield break;
	}

	public IEnumerator FireSpread()
	{
		Vector2 myPosition = this.tr.position;
		this.generation++;
		float spreadOffset = 0.48f;
		float spreadOffsetUp = 0.64f;
		float spreadOffsetUp2 = 0.8f;
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x + spreadOffset, myPosition.y)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x - spreadOffset, myPosition.y)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x, myPosition.y + spreadOffsetUp)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x, myPosition.y + spreadOffsetUp2)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x, myPosition.y + spreadOffset)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x, myPosition.y - spreadOffsetUp)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x, myPosition.y - spreadOffsetUp2)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x, myPosition.y - spreadOffset)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x + spreadOffset, myPosition.y + spreadOffsetUp)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x - spreadOffset, myPosition.y - spreadOffsetUp)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x + spreadOffset, myPosition.y - spreadOffsetUp)))
		{
			yield return null;
		}
		if (this.SpreadFireIfPossible(new Vector2(myPosition.x - spreadOffset, myPosition.y + spreadOffsetUp)))
		{
			yield return null;
		}
		yield break;
	}

	public bool SpreadFireIfPossible(Vector2 pos)
	{
		bool flag = false;
		GameObject gameObject = this.tileInfo.IsOverlapping(pos, "ObjectRealSprite");
		if (gameObject != null)
		{
			gameObject = gameObject.transform.parent.gameObject;
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			if (component.spr.GetComponent<MeshRenderer>().enabled && !component.destroyed && !component.destroying && component.fire == null && component.destroyedByFire == null && !component.fireProof)
			{
				Fire fire = this.gc.spawnerMain.SpawnFire(this, gameObject);
				if (fire != null)
				{
					fire.generation = this.generation;
				}
				return true;
			}
		}
		if (!flag)
		{
			GameObject gameObject2 = this.tileInfo.IsOverlapping(pos, "Wall");
			if (gameObject2 != null)
			{
				TileData tileData = this.gc.tileInfo.GetTileData(pos);
				TileData tileDataInt = this.gc.tileInfo.GetTileDataInt(tileData.posX + 1, tileData.posY);
				TileData tileDataInt2 = this.gc.tileInfo.GetTileDataInt(tileData.posX - 1, tileData.posY);
				TileData tileDataInt3 = this.gc.tileInfo.GetTileDataInt(tileData.posX, tileData.posY + 1);
				TileData tileDataInt4 = this.gc.tileInfo.GetTileDataInt(tileData.posX, tileData.posY - 1);
				if (tileDataInt.wallMaterial == wallMaterialType.None || tileDataInt.destroyedWall || tileDataInt2.wallMaterial == wallMaterialType.None || tileDataInt2.destroyedWall || tileDataInt3.wallMaterial == wallMaterialType.None || tileDataInt3.destroyedWall || tileDataInt4.wallMaterial == wallMaterialType.None || tileDataInt4.destroyedWall)
				{
					Fire fire2 = this.gc.spawnerMain.SpawnFire(this, gameObject2);
					if (fire2 != null)
					{
						fire2.generation = this.generation;
					}
					return true;
				}
			}
		}
		return false;
	}

	public void FireSpreadOil()
	{
		Vector2 vector = this.tr.position;
		this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(vector.x, vector.y + 0.64f, 0f)), this);
		this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(vector.x, vector.y - 0.64f, 0f)), this);
		this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(vector.x + 0.64f, vector.y, 0f)), this);
		this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(vector.x - 0.64f, vector.y, 0f)), this);
		this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(vector.x + 0.64f, vector.y + 0.64f, 0f)), this);
		this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(vector.x + 0.64f, vector.y - 0.64f, 0f)), this);
		this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(vector.x - 0.64f, vector.y + 0.64f, 0f)), this);
		this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(vector.x - 0.64f, vector.y - 0.64f, 0f)), this);
	}

	public Agent SpawnObjectAgent(bool isWallFire)
	{
		if (this.gc.serverPlayer)
		{
			Vector3 position = this.tr.position;
			this.objectAgent = this.gc.spawnerMain.SpawnAgent(position, this, "ObjectAgent", this);
			this.hasObjectAgent = true;
			this.objectAgent.hasObjectAgentFire = true;
			this.objectAgent.onFireServer = true;
			if (isWallFire)
			{
				this.objectAgent.hasWallFire = true;
			}
			this.objectAgent.objectAgentFire = this;
		}
		return this.objectAgent;
	}

	private IEnumerator SpawnObjectAgent2(Agent objectAgent)
	{
		yield return null;
		objectAgent.brainUpdate.TurnOffCollision();
		yield break;
	}

	public override void DestroyMe()
	{
		if (!this.gc.levelTransitioning)
		{
			if (this.destroying && this.gc.serverPlayer)
			{
				return;
			}
			if (this.destroyingOnClient && !this.gc.serverPlayer)
			{
				return;
			}
		}
		else
		{
			base.StopAllCoroutines();
			this.destroyNow = true;
		}
		if (this.danger != null && this.danger.dangerSize == "ChunkSize")
		{
			for (int i = 0; i < this.gc.firesList.Count; i++)
			{
				if (this.gc.firesList[i] != this && !this.gc.firesList[i].destroying && this.gc.firesList[i].getOut && this.gc.firesList[i].startingChunk == this.startingChunk)
				{
					this.danger.tr.SetParent(this.gc.firesList[i].tr);
					this.gc.firesList[i].danger = this.danger;
					this.danger.playfieldObject = this.gc.firesList[i];
					this.danger = null;
					break;
				}
			}
		}
		if (this.getOut)
		{
			bool flag = false;
			for (int j = 0; j < this.gc.firesList.Count; j++)
			{
				if (this.gc.firesList[j] != this && !this.gc.firesList[j].destroying && this.gc.firesList[j].startingChunk == this.startingChunk)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				for (int k = 0; k < this.gc.agentList.Count; k++)
				{
					if (this.gc.agentList[k].startingChunk == this.startingChunk)
					{
						this.gc.agentList[k].fireChunkTime = 15f;
					}
				}
			}
		}
		this.Networkdestroying = true;
		if (!this.gc.serverPlayer)
		{
			this.destroyingOnClient = true;
		}
		this.gc.audioHandler.Stop(this, "FirePersist");
		if (this.burningObject != null && this.gc.serverPlayer)
		{
			if (this.burningObjectItem || this.burningObjectAgent)
			{
				this.tr.SetParent(this.gc.firesNest.transform);
			}
			if (this.burningObjectObjectReal || this.burningObjectItem || this.burningObjectAgent || this.burningObjectWall)
			{
				if (this.burningObjectObjectReal)
				{
					ObjectReal component = this.burningObject.transform.GetComponent<ObjectReal>();
					component.destroyedByFire = this;
					component.fire = null;
					component.objectMultObject.NetworkonFire = false;
					if (this.puttingOutFire)
					{
						component.destroyedByFire = null;
						component.burnt = false;
						if (component.objectAgent != null)
						{
							component.objectAgent.onFireServer = false;
							for (int l = 0; l < this.gc.agentList.Count; l++)
							{
								if (this.gc.agentList[l].agentName == "Firefighter")
								{
									this.gc.agentList[l].relationships.SetRel(component.objectAgent, "Neutral");
									this.gc.agentList[l].relationships.SetRelHate(component.objectAgent, 0);
								}
							}
						}
					}
					else if (this.burningObject.transform.GetComponent<Window>() != null)
					{
						this.burningObject.transform.GetComponent<Window>().SpecialWindowDestroy(null);
					}
					else if (component.fireDoesntDestroy)
					{
						component.destroyedByFire = null;
					}
					else
					{
						component.DestroyMe();
						if (this.agent != null && this.gc.serverPlayer && this.agent.arsonist)
						{
							for (int m = 0; m < this.gc.playerAgentList.Count; m++)
							{
								this.gc.quests.AddBigQuestPoints(this.gc.playerAgentList[m], "FireDestroy");
							}
						}
					}
				}
				else if (this.burningObjectAgent)
				{
					this.burningObject.transform.GetComponent<PlayfieldObject>().destroyedByFire = this;
					this.burningObject.transform.GetComponent<PlayfieldObject>().fire = null;
				}
				if (this.burningObjectItem)
				{
					this.burningObject.transform.GetComponent<PlayfieldObject>().fire = null;
					Item component2 = this.burningObject.GetComponent<Item>();
					component2.destroyedByFire = this;
					component2.fire = null;
					if (!component2.fellInHole)
					{
						if (this.puttingOutFire)
						{
							component2.destroyedByFire = null;
						}
						else
						{
							component2.DestroyMe();
						}
					}
				}
				else if (this.burningObjectWall && !this.puttingOutFire)
				{
					Door.freerAgent = this.agent;
					this.tileInfo.DestroyWallTileAtPosition(this.burningObject.transform.position.x, this.burningObject.transform.position.y, true, this.agent, true);
					this.gc.audioHandler.Play(this, "WallDestroyOnClients");
					this.burningObject.gameObject.layer = 1;
					this.burningObject.GetComponent<GraphUpdateScene>().Apply();
					this.gc.spawnerMain.SpawnNoise(this.burningObject.transform.position, 1f, null, null, this.agent);
					if (this.agent != null)
					{
						if (this.agent.isPlayer > 0 && this.agent.localPlayer)
						{
							this.gc.stats.AddToStat(this.agent, "Destruction", 1);
						}
						if (this.gc.serverPlayer && this.agent.arsonist)
						{
							for (int n = 0; n < this.gc.playerAgentList.Count; n++)
							{
								this.gc.quests.AddBigQuestPoints(this.gc.playerAgentList[n], "FireDestroy");
							}
						}
					}
				}
			}
		}
		if (this.pathingHelper.gameObject.activeSelf)
		{
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
			this.pathingHelper.go.layer = 22;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			for (int num = 0; num < this.gc.activeBrainAgentList.Count; num++)
			{
				if (this.gc.activeBrainAgentList[num].pathing == 1)
				{
					this.gc.activeBrainAgentList[num].pathfindingAI.rePath = true;
				}
			}
		}
		if (this.gc.tileInfo.GetTileData(this.tr.position).spillOil)
		{
			this.gc.tileInfo.CleanUpLiquid(this.tr.position, "Oil");
		}
		if (this.particles != null)
		{
			this.particles.GetComponent<ParticleSystem>().Stop();
		}
		bool flag2 = false;
		if (this.lightTemp != null && this.lightTemp.gameObject != null && this.lightTemp.gameObject.activeSelf)
		{
			this.lightTemp.LightFade();
			try
			{
				base.StartCoroutine(this.ParticlesFaded());
				flag2 = true;
			}
			catch
			{
			}
		}
		if (this.objectAgent != null)
		{
			this.objectAgent.Networkdead = true;
			this.objectAgent.onFireServer = false;
			this.objectAgent.DestroyMe();
			this.objectAgent = null;
			this.hasObjectAgent = false;
		}
		this.burningObject = null;
		this.hasBurningObject = false;
		if (this.destroyNow || !flag2)
		{
			base.DestroyMe();
			this.gc.firesList.Remove(this);
			base.CancelInvoke();
		}
	}

	private IEnumerator ParticlesFaded()
	{
		if (!this.destroyNow)
		{
			if (!this.gc.levelTransitioning)
			{
				yield return new WaitForSeconds(1f);
			}
			base.DestroyMe();
			this.gc.firesList.Remove(this);
			base.CancelInvoke();
		}
		yield break;
	}

	private void OnDestroy()
	{
	}

	public void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Agent") && !this.destroying)
		{
			Agent component = other.GetComponent<Agent>();
			try
			{
				if (this.gc.serverPlayer && component.isPlayer > 0 && !component.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !component.localPlayer)
				{
					return;
				}
			}
			catch
			{
				Debug.LogError("Fire OnTriggerEnter Error in Agent: " + component);
			}
			try
			{
				if (component.dead && !component.burnt && !component.disappeared && (component.isPlayer <= 0 || (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)) && !component.resurrect)
				{
					this.gc.spawnerMain.SpawnFire(component, component.go);
					component.statusEffects.ChangeHealth(0f);
				}
				else if (!Fire.AgentCollisions.Contains(component) && !component.dead && !component.ghost && !component.objectAgent && !component.hologram && !this.gc.cinematic)
				{
					if ((component.objectMultExtraVars.superSpecialAbility || component.statusEffects.hasTrait("FireproofSkin2")) && component.agentName == "Firefighter")
					{
						this.gc.audioHandler.Play(component, "Singe");
						this.puttingOutFire = true;
						this.DestroyMe();
						if (!this.gc.serverPlayer)
						{
							component.objectMult.CallCmdDestroyFire(this.objectNetID, true);
						}
					}
					else
					{
						if (!Fire.recentlyHitAgents.Contains(component))
						{
							component.Damage(this);
							this.gc.StartCoroutine(this.gc.FireRecentlyHit(component));
						}
						this.gc.audioHandler.Play(component, "Singe");
						component.movement.KnockBackSameForEveryone(this.go, 75f, this);
						Fire.AgentCollisions.Add(component);
						if (this.objectReal != null && this.objectReal.objectName == "Door")
						{
							Door door = (Door)this.objectReal;
							door.OpenDoor(component);
						}
						this.gc.StartCoroutine(this.gc.FireAgentCollisionTimer(component));
						this.AddTimesDamaged(component, 1);
					}
				}
			}
			catch
			{
				Debug.LogError("Fire OnTriggerEnter Error in Agent 2: " + component);
			}
		}
		if (!other.CompareTag("ObjectRealSprite") || !this.destroying)
		{
		}
		if (other.CompareTag("ItemImage") && !this.destroying)
		{
			Item component2 = other.transform.parent.GetComponent<Item>();
			try
			{
				if (this.gc.serverPlayer)
				{
					if (component2.invItem.canCatchFire && !component2.destroying && component2.fire == null)
					{
						Fire fire = this.gc.spawnerMain.SpawnFire(this, component2.go, component2.tr.position, true);
						component2.StartCoroutine(component2.DestroyInSecond());
					}
					else if (component2.invItem.canCatchFire && !component2.destroying && component2.fire != this)
					{
						component2.StartCoroutine(component2.DestroyInSecond());
					}
				}
			}
			catch
			{
				Debug.LogError("Fire OnTriggerEnter Error in Item: " + component2);
			}
		}
	}

	public void AddTimesDamaged(Agent myAgent, int myTimesDamaged)
	{
		if (this.gc.serverPlayer)
		{
			this.NetworktimesDamaged = this.timesDamaged + myTimesDamaged;
			if (this.timesDamaged >= 2 && !this.neverGoOut)
			{
				this.DestroyMe();
			}
		}
		else
		{
			myAgent.objectMult.CallCmdFireAddTimesDamaged(this.objectNetID, myTimesDamaged);
		}
	}

	public void UpdateFire()
	{
		if (this.gc.serverPlayer)
		{
			if (!this.hasBurningObject && !this.noObject)
			{
				this.timeLeft = 0f;
				if (!this.destroying)
				{
					try
					{
						this.DestroyMe();
					}
					catch
					{
						Debug.LogError(string.Concat(new object[] { "Fire DestroyMe Error 1: ", this, " - ", this.UID }));
					}
				}
			}
			if (this.timeLeft > 0f)
			{
				this.timeLeft -= Time.deltaTime;
				this.timeToOilSpread -= Time.deltaTime;
				if (this.timeLeft <= 5f && !this.fireHasSpread && this.canSpread)
				{
					try
					{
						if (this.generation < 6 && this.gc.serverPlayer)
						{
							base.StartCoroutine(this.FireSpread());
						}
						this.fireHasSpread = true;
					}
					catch
					{
						Debug.LogError(string.Concat(new object[] { "Fire Spread Error 1: ", this, " - ", this.UID }));
					}
				}
				if (this.timeLeft <= 5f && this.neverGoOut)
				{
					this.timeLeft = 10f;
				}
				if (this.timeLeft <= 5f && this.oilFireTime > 0)
				{
					this.oilFireTime--;
					this.timeLeft = 10f;
				}
				if (this.timeLeft <= 0f && !this.destroying)
				{
					try
					{
						this.DestroyMe();
					}
					catch
					{
						Debug.LogError(string.Concat(new object[] { "Fire DestroyMe Error 2: ", this, " - ", this.UID }));
						if (this.particles != null)
						{
							this.particles.GetComponent<ParticleSystem>().Stop();
							this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
						}
						this.gc.firesList.Remove(this);
						global::UnityEngine.Object.Destroy(base.gameObject);
						return;
					}
				}
				else if (this.timeToOilSpread <= 0f && !this.hasSpreadOil)
				{
					try
					{
						this.timeToOilSpread = this.timeToOilSpreadBase;
						this.FireSpreadOil();
						this.hasSpreadOil = true;
					}
					catch
					{
						Debug.LogError(string.Concat(new object[] { "Fire Spread Error 2: ", this, " - ", this.UID }));
						if (this.particles != null)
						{
							this.particles.GetComponent<ParticleSystem>().Stop();
							this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
						}
						this.gc.firesList.Remove(this);
						global::UnityEngine.Object.Destroy(base.gameObject);
						return;
					}
				}
			}
		}
		else if (!this.clientDestroyed && this.destroying)
		{
			try
			{
				this.clientDestroyed = true;
				this.DestroyMe();
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "Fire DestroyMe Error 3: ", this, " - ", this.UID }));
			}
		}
		else if (!this.gc.serverPlayer && !this.destroying && this.burningObject != null)
		{
			try
			{
				if (this.burningObjectAgent || this.burningObjectItem)
				{
					this.tr.position = new Vector3(this.burningObject.transform.position.x, this.burningObject.transform.position.y - 0.1f, this.burningObject.transform.position.z);
				}
				else
				{
					this.tr.position = this.burningObject.transform.position;
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "Fire Transform Error: ", this, " - ", this.burningObject }));
			}
		}
		if (this.tr.eulerAngles != Vector3.zero)
		{
			this.tr.eulerAngles = Vector3.zero;
		}
	}

	private void UNetVersion()
	{
	}

	public NetworkInstanceId NetworkburningObjectID
	{
		get
		{
			return this.burningObjectID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.burningObjectID, 2048U);
		}
	}

	public bool Networkdestroying
	{
		get
		{
			return this.destroying;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.destroying, 4096U);
		}
	}

	public int NetworktimesDamaged
	{
		get
		{
			return this.timesDamaged;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.timesDamaged, 8192U);
		}
	}

	public Vector3 NetworkfireParticlesPosition
	{
		get
		{
			return this.fireParticlesPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.fireParticlesPosition, 16384U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.burningObjectID);
			writer.Write(this.destroying);
			writer.WritePackedUInt32((uint)this.timesDamaged);
			writer.Write(this.fireParticlesPosition);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.burningObjectID);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.destroying);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.timesDamaged);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.fireParticlesPosition);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.burningObjectID = reader.ReadNetworkId();
			this.destroying = reader.ReadBoolean();
			this.timesDamaged = (int)reader.ReadPackedUInt32();
			this.fireParticlesPosition = reader.ReadVector3();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 2048) != 0)
		{
			this.burningObjectID = reader.ReadNetworkId();
		}
		if ((num & 4096) != 0)
		{
			this.destroying = reader.ReadBoolean();
		}
		if ((num & 8192) != 0)
		{
			this.timesDamaged = (int)reader.ReadPackedUInt32();
		}
		if ((num & 16384) != 0)
		{
			this.fireParticlesPosition = reader.ReadVector3();
		}
	}
}
