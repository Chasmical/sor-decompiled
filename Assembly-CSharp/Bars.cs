using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Bars : ObjectReal
{
	[SyncVar]
	public NetworkInstanceId counterAgentID;

	public void SetVars()
	{
		this.colliderSize = "Wide";
		base.NetworknoLight = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		base.NetworkdamageAccumulates = false;
		base.NetworkdamageThreshold = 30;
		base.NetworkcantMakeFollowersAttack = true;
		base.NetworkfireProof = true;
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
		this.NetworkcounterAgentID = NetworkInstanceId.Invalid;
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
		this.gc.tileInfo.tileArray[xPosition, yPosition].wallMaterial = wallMaterialType.Bars;
		GameObject otherObject = this.gc.tileInfo.IsOverlappingObject(this.tr.position, "ObjectReal", "Bars");
		bool justRemoved = false;
		if (otherObject != null && otherObject != base.gameObject)
		{
			justRemoved = true;
			base.RemoveMe();
		}
		if (!justRemoved)
		{
			if (this.direction != "E" && this.direction != "W")
			{
				base.StartCoroutine(this.RemoveShadowNearHole());
			}
			if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Bars"))
			{
				base.SetObjectSprite("BarsNS20");
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.24f, 0.64f);
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
			}
			else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Bars"))
			{
				this.objectCollider.size = new Vector2(0.64f, 0.2f);
				this.objectCollider.offset = new Vector2(0f, 0.02f);
			}
			else if ((!this.gc.serverPlayer && this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "Wall")) || this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "Wall"))
			{
				base.SetObjectSprite("BarsNS20");
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.24f, 0.64f);
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
			}
			else if (this.direction == "E" || this.direction == "W")
			{
				base.SetObjectSprite("BarsNS20");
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
					this.NetworkcounterAgentID = agent.GetComponent<NetworkIdentity>().netId;
					break;
				}
			}
			if (!this.gc.serverPlayer && this.counterAgentID != NetworkInstanceId.Invalid)
			{
				base.StartCoroutine(this.WaitForCounterAgentSpawn());
			}
			base.AdjustZ();
		}
		yield break;
	}

	private IEnumerator RemoveShadowNearHole()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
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
		if (damageAmount >= (float)this.damageThreshold)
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

	public NetworkInstanceId NetworkcounterAgentID
	{
		get
		{
			return this.counterAgentID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.counterAgentID, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.counterAgentID);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.counterAgentID);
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
			this.counterAgentID = reader.ReadNetworkId();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.counterAgentID = reader.ReadNetworkId();
		}
	}
}
