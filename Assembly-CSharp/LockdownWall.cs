using System;
using System.Collections;
using UnityEngine;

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
		if (this.wallUp)
		{
			this.wallUp = false;
		}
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
		this.gc.tileInfo.GetTileData(this.tr.position).wallSide = wallSideType.Bars;
		GameObject gameObject = this.gc.tileInfo.IsOverlappingObject(this.tr.position, "ObjectReal", "LockdownWall");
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
				this.objectCollider.offset = new Vector2(0f, -0.08f);
				this.objectCollider.size = new Vector2(0.24f, 0.88f);
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, base.transform.position.z);
			}
			base.StartCoroutine(this.SetSpriteDelay());
		}
	}

	private IEnumerator SetSpriteDelay()
	{
		if (!this.gc.serverPlayer)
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
			if (!this.gc.streamingWorld)
			{
				this.objectCollider.offset = new Vector2(0f, -0.08f);
				this.objectCollider.size = new Vector2(0.64f, 0.88f);
				this.objectSprite.objectHitbox.size = new Vector2(0.4f, 0.64f);
			}
		}
		else if (!this.gc.streamingWorld)
		{
			this.objectCollider.size = new Vector2(0.96f, 0.4f);
			this.objectCollider.offset = new Vector2(0f, 0.02f);
			this.objectSprite.objectHitbox.size = new Vector2(0.64f, 0.52f);
		}
		base.startingBoxColliderOffset = this.objectCollider.offset;
		base.startingBoxColliderSize = this.objectCollider.size;
		if (!this.gc.streamingWorld)
		{
			base.AdjustZ();
		}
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
			Debug.LogError("GRR: " + ((this != null) ? this.ToString() : null));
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
		int num;
		for (int i = 0; i < 6; i = num + 1)
		{
			yield return null;
			num = i;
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
		if (!this.destroying)
		{
			TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
			tileData.wallMaterial = wallMaterialType.None;
			this.gc.minimap.UpdateMiniMapTile(tileData.posX, tileData.posY);
			this.gc.tileInfo.DestroyDoorsWindowsNearWalls(this.tr.position.x, this.tr.position.y, this.lastHitByAgent);
			base.DestroyMe(damagerObject);
		}
	}
}
