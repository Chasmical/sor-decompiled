using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Shelf : ObjectReal
{
	public void SetVars()
	{
		this.colliderSize = "Wide";
		this.faceAwayFromWalls = true;
		this.shiftTowardWallsExclusive = true;
		base.Networkinteractable = false;
		this.blocksView = true;
		base.NetworknoLight = true;
		this.shiftAmountEW = 0.32f;
		this.shiftAmountN = 0.48f;
		this.shiftAmountS = 0.12f;
		base.NetworkdamageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		this.customShadowLate = true;
		this.alwaysVisibleRogueVision = true;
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
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	private IEnumerator SetShelfDelay()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		this.SetShelfSprite();
		yield break;
	}

	private IEnumerator SetShelfDelayClient()
	{
		while (!this.gc.loadLevel.startedSetupMore4)
		{
			yield return null;
		}
		this.SetShelfSprite();
		yield break;
	}

	public void SetShelfSprite()
	{
		if (this.direction == "E" || this.direction == "W")
		{
			base.SetObjectSprite("ShelfNS");
			if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Shelf") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Shelf"))
			{
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.24f, 0.64f);
				this.objectSprite.objectHitbox.size = new Vector2(0.24f, 0.64f);
			}
			else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Shelf"))
			{
				this.objectCollider.offset = new Vector2(0f, 0.12f);
				this.objectCollider.size = new Vector2(0.24f, 0.4f);
				this.objectSprite.objectHitbox.size = new Vector2(0.24f, 0.64f);
			}
			else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Shelf"))
			{
				this.objectCollider.offset = new Vector2(0f, -0.13f);
				this.objectCollider.size = new Vector2(0.24f, 0.38f);
				this.objectSprite.objectHitbox.size = new Vector2(0.24f, 0.64f);
			}
			else
			{
				this.objectCollider.offset = new Vector2(0f, 0.04f);
				this.objectCollider.size = new Vector2(0.24f, 0.16f);
				this.objectSprite.objectHitbox.size = new Vector2(0.24f, 0.64f);
			}
			base.NetworkstartingBoxColliderOffset = this.objectCollider.offset;
			base.NetworkstartingBoxColliderSize = this.objectCollider.size;
			base.NetworkstartingSpriteBoxColliderSize = this.objectSprite.objectHitbox.size;
			base.StartCoroutine(this.ReverseDirection());
		}
		else
		{
			base.SetObjectSprite("ShelfEW");
		}
		if (this.direction == "S")
		{
			this.observeLocation = new Vector3(this.tr.position.x, this.tr.position.y - 0.16f, this.tr.position.z);
		}
		else if (this.direction == "N")
		{
			this.observeLocation = new Vector3(this.tr.position.x, this.tr.position.y + 0.16f, this.tr.position.z);
		}
		else if (this.direction == "E")
		{
			this.observeLocation = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y, this.tr.position.z);
		}
		else if (this.direction == "W")
		{
			this.observeLocation = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y, this.tr.position.z);
		}
		this.observeDistance = 0.8f;
	}

	private IEnumerator ReverseDirection()
	{
		yield return new WaitForSeconds(0.1f);
		int xPosition;
		int yPosition;
		this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out xPosition, out yPosition);
		if (this.gc.tileInfo.tileArray[xPosition, yPosition].wallMaterial != wallMaterialType.None)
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
