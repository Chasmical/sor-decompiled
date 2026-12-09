using System;
using System.Collections;
using UnityEngine;

public class BarbedWire : ObjectReal
{
	public void SetVars()
	{
		this.colliderSize = "Wide";
		base.noLight = true;
		base.interactable = false;
		this.bulletsCanPass = true;
		base.damageAccumulates = true;
		base.damageThreshold = 15;
		base.hazardDamage = 5;
		this.damageOnTouch = true;
		base.cantMakeFollowersAttack = true;
		base.fireProof = true;
		this.collidersDontDisappear = true;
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
		this.gc.tileInfo.GetTileData(this.tr.position).wallSide = wallSideType.Bars;
		this.gc.tileInfo.GetTileData(this.tr.position).wallMaterial = wallMaterialType.BarbedWire;
		GameObject gameObject = this.gc.tileInfo.IsOverlappingObject(this.tr.position, "ObjectReal", "BarbedWire");
		bool flag = false;
		if (gameObject != null && gameObject != base.gameObject)
		{
			flag = true;
			base.RemoveMe();
		}
		if (!flag)
		{
			if (!this.gc.streamingWorld)
			{
				if ((!this.gc.serverPlayer && this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "Wall")) || this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "Wall"))
				{
					base.SetObjectSprite("BarbedWireNS20");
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
				else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "BarbedWire") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "BarbedWire"))
				{
					base.SetObjectSprite("BarbedWireNS20");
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
					base.SetObjectSprite("BarbedWireNS20");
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
			base.startingBoxColliderOffset = this.objectCollider.offset;
			base.startingBoxColliderSize = this.objectCollider.size;
			this.counterAgent = null;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (Vector2.Distance(this.tr.position, agent.tr.position) < 0.74f)
				{
					this.counterAgent = agent;
					break;
				}
			}
			if (!this.gc.streamingWorld)
			{
				base.AdjustZ();
			}
		}
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		this.MyCollision(collidingObject);
	}

	public void MyCollision(PlayfieldObject collidingObject)
	{
		if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (this.gc.recentlyHitAgents.Contains(agent))
			{
				return;
			}
			if (agent.oma.mindControlled)
			{
				if (agent.mindControlAgent != null && !agent.mindControlAgent.localPlayer)
				{
					return;
				}
			}
			else
			{
				if (this.gc.serverPlayer && agent.isPlayer > 0 && !agent.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !agent.localPlayer)
				{
					return;
				}
			}
			if (!agent.objectAgent && !agent.disappeared && !agent.ghost && !agent.dead && !agent.hologram && (agent.isPlayer != 0 || agent.bouncy || agent.oma.mindControlled || agent.confused))
			{
				if (!this.gc.serverPlayer && agent.oma.mindControlled)
				{
					agent.justHitByAgentClientMindControl = this.gc.playerAgent;
				}
				agent.Damage(this);
				if (!agent.bouncy)
				{
					agent.movement.KnockBack(base.gameObject, 40f, this);
				}
				this.gc.audioHandler.Play(agent, "MeleeHitAgentCutSmallClients");
				this.gc.StartCoroutine(this.gc.RecentlyHitAgent(agent, 0.1f));
			}
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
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
}
