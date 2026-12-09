using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class BarbedWire : ObjectReal
{
	public static List<Agent> recentlyHitAgents;

	public void SetVars()
	{
		this.colliderSize = "Wide";
		base.NetworknoLight = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		base.NetworkdamageAccumulates = true;
		base.NetworkdamageThreshold = 15;
		base.NetworkhazardDamage = 5;
		this.damageOnTouch = true;
		base.NetworkcantMakeFollowersAttack = true;
		base.NetworkfireProof = true;
		this.collidersDontDisappear = true;
		this.mouseable = false;
		this.simpleObject = true;
		this.objectWall = true;
		BarbedWire.recentlyHitAgents = new List<Agent>();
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
		while (!this.gc.loadLevel.startedSetupMore4)
		{
			yield return null;
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.Bars;
		int xPosition = 0;
		int yPosition = 0;
		this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out xPosition, out yPosition);
		this.gc.tileInfo.tileArray[xPosition, yPosition].wallMaterial = wallMaterialType.BarbedWire;
		GameObject otherObject = this.gc.tileInfo.IsOverlappingObject(this.tr.position, "ObjectReal", "BarbedWire");
		bool justRemoved = false;
		if (otherObject != null && otherObject != base.gameObject)
		{
			justRemoved = true;
			base.RemoveMe();
		}
		if (!justRemoved)
		{
			if ((!this.gc.serverPlayer && this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "Wall")) || this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "Wall"))
			{
				base.SetObjectSprite("BarbedWireNS20");
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.24f, 0.64f);
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
			}
			else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "BarbedWire") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "BarbedWire"))
			{
				base.SetObjectSprite("BarbedWireNS20");
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.24f, 0.64f);
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
			}
			else if (this.direction == "E" || this.direction == "W")
			{
				base.SetObjectSprite("BarbedWireNS20");
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.24f, 0.64f);
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
			}
			else
			{
				this.objectCollider.size = new Vector2(0.64f, 0.2f);
				this.objectCollider.offset = new Vector2(0f, 0.02f);
			}
			base.NetworkstartingBoxColliderOffset = this.objectCollider.offset;
			base.NetworkstartingBoxColliderSize = this.objectCollider.size;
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
			base.AdjustZ();
		}
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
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
			if (BarbedWire.recentlyHitAgents.Contains(agent))
			{
				return;
			}
			if (this.gc.serverPlayer && agent.isPlayer > 0 && !agent.localPlayer)
			{
				return;
			}
			if (!this.gc.serverPlayer && !agent.localPlayer)
			{
				return;
			}
			if (!agent.objectAgent && !agent.disappeared && !agent.ghost && !agent.dead && !agent.hologram && (agent.isPlayer != 0 || agent.bouncy))
			{
				agent.Damage(this);
				if (!agent.bouncy)
				{
					agent.movement.KnockBack(base.gameObject, 40f, this);
				}
				this.gc.audioHandler.Play(agent, "MeleeHitAgentCutSmallClients");
				base.StartCoroutine(this.RecentlyHit(agent));
			}
		}
	}

	private IEnumerator RecentlyHit(Agent myAgent)
	{
		BarbedWire.recentlyHitAgents.Add(myAgent);
		yield return new WaitForSeconds(0.1f);
		BarbedWire.recentlyHitAgents.Remove(myAgent);
		yield break;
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
				if (door.locked && door.prisonDoor == this.prisonObject && door.startingChunk == this.startingChunk)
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

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
