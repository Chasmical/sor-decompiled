using System;
using UnityEngine;

public class VendorCart : ObjectReal
{
	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	public int hacked
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 30;
		this.pickUppable = false;
		this.customShadow = true;
		this.noStrikesIfDestroyed = true;
		base.interactable = false;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.hacked != 0)
		{
			this.hacked = 0;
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
		if (!this.gc.streamingWorld)
		{
			this.spr.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			this.objectCollider.offset = new Vector2(0f, 0.04f);
			this.objectCollider.size = new Vector2(0.96f, 0.32f);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
		else if (damageAmount >= 15f)
		{
		}
	}
}
