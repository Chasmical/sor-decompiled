using System;
using System.Collections;
using UnityEngine;

public class Shelf : ObjectReal
{
	public bool setFirstSprite;

	public void SetVars()
	{
		this.colliderSize = "Wide";
		this.faceAwayFromWalls = true;
		this.shiftTowardWallsExclusive = true;
		base.interactable = false;
		this.blocksView = true;
		base.noLight = true;
		this.shiftAmountEW = 0.32f;
		this.shiftAmountN = 0.48f;
		this.shiftAmountS = 0.12f;
		base.damageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		this.customShadowLate = true;
		this.alwaysVisibleRogueVision = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.setFirstSprite = false;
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
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.SetShelfDelay());
		}
		else
		{
			base.StartCoroutine(this.SetShelfDelayClient());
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

	private IEnumerator SetShelfDelay()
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
			while (!this.gc.loadLevel.startedSetupMore)
			{
				yield return null;
			}
		}
		this.SetShelfSprite();
		yield break;
	}

	private IEnumerator SetShelfDelayClient()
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
		this.SetShelfSprite();
		yield break;
	}

	public void RePoolObject(Vector2 originalOffset, Vector2 originalSize, Vector2 newOffset, Vector2 newSize)
	{
		string text = "Shelf";
		string text2 = "Shelf";
		if (originalOffset == new Vector2(0f, 0f) && originalSize == new Vector2(0.56f, 0.64f))
		{
			text = "Shelf";
		}
		else if (originalOffset == new Vector2(0f, 0f) && originalSize == new Vector2(0.24f, 0.64f))
		{
			text = "ShelfB";
		}
		else if (originalOffset == new Vector2(0f, 0.12f) && originalSize == new Vector2(0.24f, 0.4f))
		{
			text = "ShelfC";
		}
		else if (originalOffset == new Vector2(0f, -0.13f) && originalSize == new Vector2(0.24f, 0.38f))
		{
			text = "ShelfD";
		}
		else if (originalOffset == new Vector2(0f, 0.04f) && originalSize == new Vector2(0.24f, 0.16f))
		{
			text = "ShelfE";
		}
		if (newOffset == new Vector2(0f, 0f) && newSize == new Vector2(0.56f, 0.64f))
		{
			text2 = "Shelf";
		}
		else if (newOffset == new Vector2(0f, 0f) && newSize == new Vector2(0.24f, 0.64f))
		{
			text2 = "ShelfB";
		}
		else if (newOffset == new Vector2(0f, 0.12f) && newSize == new Vector2(0.24f, 0.4f))
		{
			text2 = "ShelfC";
		}
		else if (newOffset == new Vector2(0f, -0.13f) && newSize == new Vector2(0.24f, 0.38f))
		{
			text2 = "ShelfD";
		}
		else if (newOffset == new Vector2(0f, 0.04f) && newSize == new Vector2(0.24f, 0.16f))
		{
			text2 = "ShelfE";
		}
		this.gc.poolsScene.TransferObjectRealPool(this, text, text2);
	}

	public void SetShelfSprite()
	{
		if (base.direction == "E" || base.direction == "W")
		{
			base.SetObjectSprite("ShelfNS");
			if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Shelf") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Shelf"))
			{
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0f), new Vector2(0.24f, 0.64f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0f))
					{
						this.objectCollider.offset = new Vector2(0f, 0f);
					}
					if (this.objectCollider.size != new Vector2(0.24f, 0.64f))
					{
						this.objectCollider.size = new Vector2(0.24f, 0.64f);
					}
					if (this.objectSprite.objectHitbox.size != new Vector2(0.24f, 0.64f))
					{
						this.objectSprite.objectHitbox.size = new Vector2(0.24f, 0.64f);
					}
				}
			}
			else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Shelf"))
			{
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.12f), new Vector2(0.24f, 0.4f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0.12f))
					{
						this.objectCollider.offset = new Vector2(0f, 0.12f);
					}
					if (this.objectCollider.size != new Vector2(0.24f, 0.4f))
					{
						this.objectCollider.size = new Vector2(0.24f, 0.4f);
					}
					if (this.objectSprite.objectHitbox.size != new Vector2(0.24f, 0.64f))
					{
						this.objectSprite.objectHitbox.size = new Vector2(0.24f, 0.64f);
					}
				}
			}
			else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Shelf"))
			{
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, -0.13f), new Vector2(0.24f, 0.38f));
					}
					if (this.objectCollider.offset != new Vector2(0f, -0.13f))
					{
						this.objectCollider.offset = new Vector2(0f, -0.13f);
					}
					if (this.objectCollider.size != new Vector2(0.24f, 0.38f))
					{
						this.objectCollider.size = new Vector2(0.24f, 0.38f);
					}
					if (this.objectSprite.objectHitbox.size != new Vector2(0.24f, 0.64f))
					{
						this.objectSprite.objectHitbox.size = new Vector2(0.24f, 0.64f);
					}
				}
			}
			else if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.04f), new Vector2(0.24f, 0.16f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0.04f))
				{
					this.objectCollider.offset = new Vector2(0f, 0.04f);
				}
				if (this.objectCollider.size != new Vector2(0.24f, 0.16f))
				{
					this.objectCollider.size = new Vector2(0.24f, 0.16f);
				}
				if (this.objectSprite.objectHitbox.size != new Vector2(0.24f, 0.64f))
				{
					this.objectSprite.objectHitbox.size = new Vector2(0.24f, 0.64f);
				}
			}
			base.startingBoxColliderOffset = this.objectCollider.offset;
			base.startingBoxColliderSize = this.objectCollider.size;
			base.startingSpriteBoxColliderSize = this.objectSprite.objectHitbox.size;
			base.StartCoroutine(this.ReverseDirection());
		}
		else
		{
			base.SetObjectSprite("ShelfEW");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0f), new Vector2(0.56f, 0.64f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0f))
				{
					this.objectCollider.offset = new Vector2(0f, 0f);
				}
				if (this.objectCollider.size != new Vector2(0.56f, 0.64f))
				{
					this.objectCollider.size = new Vector2(0.56f, 0.64f);
				}
			}
		}
		if (base.direction == "S")
		{
			this.observeLocation = new Vector3(this.tr.position.x, this.tr.position.y - 0.16f, this.tr.position.z);
		}
		else if (base.direction == "N")
		{
			this.observeLocation = new Vector3(this.tr.position.x, this.tr.position.y + 0.16f, this.tr.position.z);
		}
		else if (base.direction == "E")
		{
			this.observeLocation = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y, this.tr.position.z);
		}
		else if (base.direction == "W")
		{
			this.observeLocation = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y, this.tr.position.z);
		}
		this.observeDistance = 0.8f;
		this.setFirstSprite = true;
	}

	private IEnumerator ReverseDirection()
	{
		yield return new WaitForSeconds(0.1f);
		if (this.gc.tileInfo.GetTileData(base.transform.position).wallMaterial != wallMaterialType.None)
		{
			this.objectSprite.tr.localScale = new Vector3(-1f, 1f, 1f);
			if (this.objectShadow != null)
			{
				this.objectShadow.transform.localScale = new Vector3(-1f, 1f, 1f);
				this.objectShadow.transform.localPosition = new Vector3(-0.04f, 0.04f, 0f);
			}
			if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.transform.localScale = new Vector3(-1f, 1f, 1f);
				this.objectShadowCustom.transform.localPosition = new Vector3(-0.04f, 0.04f, 0f);
			}
		}
		yield break;
	}

	public override void DestroyMe3()
	{
		GameObject gameObject = this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Shelf");
		if (gameObject)
		{
			gameObject.GetComponent<Shelf>().SetShelfSprite();
		}
		GameObject gameObject2 = this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Shelf");
		if (gameObject2)
		{
			gameObject2.GetComponent<Shelf>().SetShelfSprite();
		}
	}
}
