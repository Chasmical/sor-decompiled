using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Bars : ObjectReal
{
	public NetworkInstanceId counterAgentID
	{
		get
		{
			return this.ora.networkInstanceId1;
		}
		set
		{
			this.ora.NetworknetworkInstanceId1 = value;
		}
	}

	public void SetVars()
	{
		this.colliderSize = "Wide";
		base.noLight = true;
		base.interactable = false;
		this.bulletsCanPass = true;
		base.damageAccumulates = false;
		base.damageThreshold = 30;
		base.cantMakeFollowersAttack = true;
		base.fireProof = true;
		this.collidersDontDisappear = true;
		this.customShadow = true;
		this.mouseable = false;
		this.simpleObject = true;
		this.objectWall = true;
		this.noStrikesIfDestroyed = true;
		this.alwaysVisibleRogueVision = true;
		this.customShadowLate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.counterAgentID != NetworkInstanceId.Invalid)
		{
			this.counterAgentID = NetworkInstanceId.Invalid;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadLevel.startedSetupMore4)
			{
				yield return null;
			}
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.Bars;
		this.gc.tileInfo.GetTileData(this.tr.position).wallMaterial = wallMaterialType.Bars;
		GameObject otherObject = this.gc.tileInfo.IsOverlappingObject(this.tr.position, "ObjectReal", "Bars");
		bool justRemoved = false;
		if (otherObject != null && otherObject != base.gameObject)
		{
			justRemoved = true;
			base.RemoveMe();
		}
		if (!justRemoved)
		{
			if (base.direction != "E" && base.direction != "W")
			{
				base.StartCoroutine(this.RemoveShadowNearHole());
			}
			if (!this.gc.streamingWorld)
			{
				if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Bars"))
				{
					base.SetObjectSprite("BarsNS20");
					if (this.objectCollider.offset != Vector2.zero)
					{
						this.objectCollider.offset = Vector2.zero;
					}
					if (this.objectCollider.size != new Vector2(0.24f, 0.64f))
					{
						this.objectCollider.size = new Vector2(0.24f, 0.64f);
					}
					if (!this.gc.streamingWorld)
					{
						base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
					}
				}
				else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Bars"))
				{
					if (this.objectCollider.offset != new Vector2(0f, 0.02f))
					{
					}
					this.objectCollider.offset = new Vector2(0f, 0.02f);
					if (this.objectCollider.size != new Vector2(0.64f, 0.2f))
					{
						this.objectCollider.size = new Vector2(0.64f, 0.2f);
					}
				}
				else if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "Wall") || this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "Wall"))
				{
					base.SetObjectSprite("BarsNS20");
					if (this.objectCollider.offset != Vector2.zero)
					{
						this.objectCollider.offset = Vector2.zero;
					}
					if (this.objectCollider.size != new Vector2(0.24f, 0.64f))
					{
						this.objectCollider.size = new Vector2(0.24f, 0.64f);
					}
					if (!this.gc.streamingWorld)
					{
						base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
					}
				}
				else if (base.direction == "E" || base.direction == "W")
				{
					base.SetObjectSprite("BarsNS20");
					if (this.objectCollider.offset != Vector2.zero)
					{
						this.objectCollider.offset = Vector2.zero;
					}
					if (this.objectCollider.size != new Vector2(0.24f, 0.64f))
					{
						this.objectCollider.size = new Vector2(0.24f, 0.64f);
					}
					if (!this.gc.streamingWorld)
					{
						base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
					}
				}
				else
				{
					if (this.objectCollider.offset != new Vector2(0f, 0.02f))
					{
						this.objectCollider.offset = new Vector2(0f, 0.02f);
					}
					if (this.objectCollider.size != new Vector2(0.64f, 0.2f))
					{
						this.objectCollider.size = new Vector2(0.64f, 0.2f);
					}
				}
			}
			if (base.startingBoxColliderOffset != this.objectCollider.offset)
			{
				base.startingBoxColliderOffset = this.objectCollider.offset;
			}
			if (base.startingBoxColliderSize != this.objectCollider.size)
			{
				base.startingBoxColliderSize = this.objectCollider.size;
			}
			this.counterAgent = null;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (Vector2.Distance(this.tr.position, agent.tr.position) < 0.74f)
				{
					this.counterAgent = agent;
					this.counterAgentID = agent.GetComponent<NetworkIdentity>().netId;
					break;
				}
			}
			if (!this.gc.serverPlayer && this.counterAgentID != NetworkInstanceId.Invalid)
			{
				base.StartCoroutine(this.WaitForCounterAgentSpawn());
			}
			if (!this.gc.streamingWorld)
			{
				base.AdjustZ();
			}
		}
		yield break;
	}

	private IEnumerator RemoveShadowNearHole()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if (this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x, this.tr.position.y - 0.64f, 0f)).hole && this.objectShadowCustom != null)
		{
			global::UnityEngine.Object.Destroy(this.objectShadowCustom.gameObject);
		}
		yield break;
	}

	private IEnumerator WaitForCounterAgentSpawn()
	{
		bool counterAgentSpawned = false;
		do
		{
			GameObject counterAgentGo = ClientScene.FindLocalObject(this.counterAgentID);
			if (counterAgentGo != null)
			{
				this.counterAgent = counterAgentGo.GetComponent<Agent>();
				counterAgentSpawned = true;
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (!counterAgentSpawned);
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (this.counterAgent != null)
		{
			if (Vector2.Distance(this.tr.position, this.counterAgent.tr.position) < 0.84f)
			{
				base.StopInteraction();
				Agent counterAgent = this.counterAgent;
				if (agent.interactionHelper.CanInteractWithAgent(counterAgent))
				{
					agent.interactionHelper.interactionObject = counterAgent.objectSprite.gameObject;
					agent.interactionHelper.interactingFar = true;
					agent.interactionHelper.interactingCounter = true;
					agent.interactionHelper.clientInteracting = true;
					counterAgent.Interact(agent);
				}
			}
			else
			{
				base.StopInteraction();
			}
		}
		else
		{
			base.StopInteraction();
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallMaterial = wallMaterialType.None;
		this.gc.minimap.UpdateMiniMapTile(tileData.posX, tileData.posY);
		this.gc.tileInfo.DestroyDoorsWindowsNearWalls(this.tr.position.x, this.tr.position.y, this.lastHitByAgent);
		base.DestroyMe(damagerObject);
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (objectReal.objectName == "Door")
			{
				Door door = (Door)objectReal;
				if (door.locked && door.prisonDoor == base.prisonObject && door.startingChunk == base.startingChunk)
				{
					if (door.prisonObject > 0 && !door.prisonWallDown)
					{
						Door.freerAgent = this.lastHitByAgent;
						door.FreeFromPrison("Wall");
					}
					door.prisonWallDown = true;
				}
			}
		}
	}
}
