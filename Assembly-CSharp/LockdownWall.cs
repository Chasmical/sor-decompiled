using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class LockdownWall : ObjectReal
{
	private MeshRenderer meshRendererSprite1;

	private MeshRenderer meshRendererSprite2;

	private MeshRenderer meshRendererSprite3;

	public bool doingAnim;

	public GameObject lightObstacle;

	public bool wallUp
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public void SetVars()
	{
		this.colliderSize = "Wide";
		base.noLight = true;
		base.interactable = false;
		this.blocksView = true;
		base.damageAccumulates = false;
		base.damageThreshold = 50;
		base.cantMakeFollowersAttack = true;
		base.fireProof = true;
		this.collidersDontDisappear = true;
		this.customShadow = true;
		this.noShadow = true;
		this.mouseable = false;
		this.simpleObject = true;
		this.objectWall = true;
		this.noStrikesIfDestroyed = true;
		this.alwaysVisibleRogueVision = true;
		this.gc.lockdownWallList.Add(this);
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.wallUp = false;
		this.doingAnim = false;
		base.StopAllCoroutines();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.meshRendererSprite1 = this.tr.Find("Sprite1").GetComponent<MeshRenderer>();
		this.meshRendererSprite2 = this.tr.Find("Sprite2").GetComponent<MeshRenderer>();
		this.meshRendererSprite3 = this.tr.Find("Sprite3").GetComponent<MeshRenderer>();
		this.lightObstacle = this.tr.Find("LightObstacle").gameObject;
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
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
		if (!this.gc.serverPlayer)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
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
		if (base.direction == "E" || base.direction == "W")
		{
			this.objectCollider.offset = new Vector2(0f, -0.08f);
			this.objectCollider.size = new Vector2(0.64f, 0.88f);
			this.objectSprite.objectHitbox.size = new Vector2(0.4f, 0.64f);
		}
		else
		{
			this.objectCollider.size = new Vector2(0.96f, 0.4f);
			this.objectCollider.offset = new Vector2(0f, 0.02f);
			this.objectSprite.objectHitbox.size = new Vector2(0.64f, 0.52f);
		}
		base.startingBoxColliderOffset = this.objectCollider.offset;
		base.startingBoxColliderSize = this.objectCollider.size;
		base.AdjustZ();
	}

	public void SetWallUp()
	{
		if (base.destroyed || this.destroying)
		{
			return;
		}
		this.gc.lockdown = true;
		this.objectCollider.enabled = true;
		this.objectSprite.objectHitbox.enabled = true;
		this.objectSprite.objectRenderer.enabled = true;
		this.graphUpdateScene.Apply();
		if (this.objectShadowCustom != null)
		{
			this.objectShadowCustom.gameObject.SetActive(true);
		}
		base.StartCoroutine(this.SetWallJustWentUp());
	}

	public void SetWallUpAnim()
	{
		if (base.destroyed || this.destroying)
		{
			return;
		}
		this.gc.lockdown = true;
		try
		{
			this.objectCollider.enabled = true;
		}
		catch
		{
			Debug.LogError("GRR: " + this);
		}
		this.objectSprite.objectHitbox.enabled = true;
		this.graphUpdateScene.Apply();
		base.StartCoroutine(this.SetWallJustWentUp());
		base.StartCoroutine(this.SetWallUpAnim2());
	}

	private IEnumerator SetWallUpAnim2()
	{
		while (this.doingAnim)
		{
			yield return null;
		}
		if (!base.destroyed && !this.destroying)
		{
			this.doingAnim = true;
			if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.gameObject.SetActive(true);
			}
			this.meshRendererSprite1.enabled = false;
			this.meshRendererSprite2.enabled = true;
		}
		yield return new WaitForSeconds(0.05f);
		if (!base.destroyed && !this.destroying)
		{
			this.meshRendererSprite2.enabled = false;
			this.meshRendererSprite3.enabled = true;
		}
		yield return new WaitForSeconds(0.05f);
		if (!base.destroyed && !this.destroying)
		{
			this.meshRendererSprite3.enabled = false;
			this.objectSprite.objectRenderer.enabled = true;
		}
		this.doingAnim = false;
		yield break;
	}

	private IEnumerator SetWallJustWentUp()
	{
		this.curTileData.lockdownWallJustWentUp = true;
		for (int i = 0; i < 6; i++)
		{
			yield return null;
		}
		this.curTileData.lockdownWallJustWentUp = false;
		yield break;
	}

	public void SetWallDown()
	{
		if (base.destroyed || this.destroying)
		{
			return;
		}
		this.gc.lockdown = false;
		this.graphUpdateScene.Apply();
		this.objectCollider.enabled = false;
		this.objectSprite.objectHitbox.enabled = false;
		this.objectSprite.objectRenderer.enabled = false;
		this.meshRendererSprite1.enabled = true;
		this.meshRendererSprite2.enabled = false;
		this.meshRendererSprite3.enabled = false;
		if (this.objectShadowCustom != null)
		{
			this.objectShadowCustom.gameObject.SetActive(false);
		}
	}

	public void SetWallDownAnim()
	{
		if (base.destroyed || this.destroying)
		{
			return;
		}
		this.gc.lockdown = false;
		this.graphUpdateScene.Apply();
		this.objectCollider.enabled = false;
		this.objectSprite.objectHitbox.enabled = false;
		base.StartCoroutine(this.SetWallDownAnim2());
	}

	private IEnumerator SetWallDownAnim2()
	{
		while (this.doingAnim)
		{
			yield return null;
		}
		if (!base.destroyed && !this.destroying)
		{
			this.doingAnim = true;
			this.objectSprite.objectRenderer.enabled = false;
			this.meshRendererSprite3.enabled = true;
		}
		yield return new WaitForSeconds(0.05f);
		if (!base.destroyed && !this.destroying)
		{
			this.meshRendererSprite3.enabled = false;
			this.meshRendererSprite2.enabled = true;
		}
		yield return new WaitForSeconds(0.05f);
		if (!base.destroyed && !this.destroying)
		{
			this.meshRendererSprite2.enabled = false;
			this.meshRendererSprite1.enabled = true;
			if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.gameObject.SetActive(false);
			}
		}
		this.doingAnim = false;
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
