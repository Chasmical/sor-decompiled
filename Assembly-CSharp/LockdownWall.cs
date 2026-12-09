using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class LockdownWall : ObjectReal
{
	[SyncVar]
	public bool wallUp;

	private MeshRenderer meshRendererSprite1;

	private MeshRenderer meshRendererSprite2;

	protected override void Awake()
	{
		base.Awake();
		this.colliderSize = "Wide";
		base.NetworknoLight = true;
		base.Networkinteractable = false;
		this.blocksView = true;
		base.NetworkdamageAccumulates = false;
		base.NetworkdamageThreshold = 50;
		base.NetworkcantMakeFollowersAttack = true;
		base.NetworkfireProof = true;
		this.collidersDontDisappear = true;
		this.customShadow = true;
		this.mouseable = false;
		this.simpleObject = true;
		this.objectWall = true;
		this.noStrikesIfDestroyed = true;
		this.alwaysVisibleRogueVision = true;
		this.gc.lockdownWallList.Add(this);
		this.meshRendererSprite1 = this.tr.Find("Sprite1").GetComponent<MeshRenderer>();
		this.meshRendererSprite2 = this.tr.Find("Sprite2").GetComponent<MeshRenderer>();
	}

	protected override void Start()
	{
		base.Start();
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.Bars;
		int num = 0;
		int num2 = 0;
		this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num, out num2);
		GameObject gameObject = this.gc.tileInfo.IsOverlappingObject(this.tr.position, "ObjectReal", "LockdownWall");
		bool flag = false;
		if (gameObject != null && gameObject != base.gameObject)
		{
			flag = true;
			base.RemoveMe();
		}
		if (!flag)
		{
			this.objectCollider.offset = new Vector2(0f, -0.08f);
			this.objectCollider.size = new Vector2(0.24f, 0.88f);
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
			base.StartCoroutine(this.SetSpriteDelay());
		}
	}

	private IEnumerator SetSpriteDelay()
	{
		yield return null;
		this.SetLockdownSprite();
		yield return null;
		if (!this.gc.serverPlayer && this.wallUp)
		{
			this.SetWallUp();
		}
		else
		{
			this.SetWallDown();
		}
		yield break;
	}

	public void SetLockdownSprite()
	{
		if (this.direction == "E" || this.direction == "W")
		{
			base.SetObjectSprite("LockdownWallNS");
			this.meshRendererSprite1.GetComponent<tk2dSprite>().SetSprite("LockdownWallNS");
			this.meshRendererSprite2.GetComponent<tk2dSprite>().SetSprite("LockdownWallNS");
			if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "LockdownWall") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "LockdownWall"))
			{
				base.SetObjectSprite("LockdownWallNS2");
				this.meshRendererSprite1.GetComponent<tk2dSprite>().SetSprite("LockdownWallNS2");
				this.meshRendererSprite2.GetComponent<tk2dSprite>().SetSprite("LockdownWallNS2");
			}
			else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "LockdownWall"))
			{
				base.SetObjectSprite("LockdownWallNS3");
				this.meshRendererSprite1.GetComponent<tk2dSprite>().SetSprite("LockdownWallNS3");
				this.meshRendererSprite2.GetComponent<tk2dSprite>().SetSprite("LockdownWallNS3");
			}
			else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "LockdownWall"))
			{
				base.SetObjectSprite("LockdownWallNS");
				this.meshRendererSprite1.GetComponent<tk2dSprite>().SetSprite("LockdownWallNS");
				this.meshRendererSprite2.GetComponent<tk2dSprite>().SetSprite("LockdownWallNS");
			}
			this.objectSprite.objectHitbox.size = new Vector2(0.4f, 0.64f);
		}
		else
		{
			this.objectCollider.size = new Vector2(0.64f, 0.4f);
			this.objectCollider.offset = new Vector2(0f, 0.02f);
			this.objectSprite.objectHitbox.size = new Vector2(0.64f, 0.52f);
		}
		base.NetworkstartingBoxColliderOffset = this.objectCollider.offset;
		base.NetworkstartingBoxColliderSize = this.objectCollider.size;
		base.AdjustZ();
	}

	public void SetWallUp()
	{
		this.gc.lockdown = true;
		this.objectCollider.enabled = true;
		this.objectSprite.objectHitbox.enabled = true;
		this.objectSprite.meshRenderer.enabled = true;
		this.graphUpdateScene.Apply();
	}

	public void SetWallUpAnim()
	{
		this.gc.lockdown = true;
		this.objectCollider.enabled = true;
		this.objectSprite.objectHitbox.enabled = true;
		this.graphUpdateScene.Apply();
		base.StartCoroutine(this.SetWallUpAnim2());
	}

	private IEnumerator SetWallUpAnim2()
	{
		this.meshRendererSprite1.enabled = true;
		yield return new WaitForSeconds(0.05f);
		this.meshRendererSprite1.enabled = false;
		this.meshRendererSprite2.enabled = true;
		yield return new WaitForSeconds(0.05f);
		this.meshRendererSprite2.enabled = false;
		this.objectSprite.meshRenderer.enabled = true;
		yield break;
	}

	public void SetWallDown()
	{
		this.gc.lockdown = false;
		this.graphUpdateScene.Apply();
		this.objectCollider.enabled = false;
		this.objectSprite.objectHitbox.enabled = false;
		this.objectSprite.meshRenderer.enabled = false;
	}

	public void SetWallDownAnim()
	{
		this.gc.lockdown = false;
		this.graphUpdateScene.Apply();
		this.objectCollider.enabled = false;
		this.objectSprite.objectHitbox.enabled = false;
		base.StartCoroutine(this.SetWallDownAnim2());
	}

	private IEnumerator SetWallDownAnim2()
	{
		this.meshRendererSprite2.enabled = true;
		yield return new WaitForSeconds(0.05f);
		this.meshRendererSprite2.enabled = false;
		this.meshRendererSprite1.enabled = true;
		yield return new WaitForSeconds(0.05f);
		this.meshRendererSprite1.enabled = false;
		this.objectSprite.meshRenderer.enabled = false;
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

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallMaterial = wallMaterialType.None;
		this.gc.minimap.UpdateMiniMapTile(tileData.posX, tileData.posY);
		this.gc.tileInfo.DestroyDoorsWindowsNearWalls(this.tr.position.x, this.tr.position.y, this.lastHitByAgent);
		base.DestroyMe(damagerObject);
		foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
		{
			if (keyValuePair.Value.objectName == "Door")
			{
				Door door = (Door)keyValuePair.Value;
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

	public bool NetworkwallUp
	{
		get
		{
			return this.wallUp;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.wallUp, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.wallUp);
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
			writer.Write(this.wallUp);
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
			this.wallUp = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.wallUp = reader.ReadBoolean();
		}
	}
}
