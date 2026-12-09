using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class VendorCart : ObjectReal
{
	[SyncVar]
	public int hacked;

	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.NetworkdamageThreshold = 30;
		this.pickUppable = false;
		this.customShadow = true;
		this.noStrikesIfDestroyed = true;
		base.Networkinteractable = false;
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
		this.spr.transform.position = new Vector3(this.spr.transform.position.x, this.spr.transform.position.y + 0.16f, this.spr.transform.position.z);
		this.objectCollider.offset = new Vector2(0f, 0.04f);
		this.objectCollider.size = new Vector2(0.96f, 0.32f);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
		else if (damageAmount >= 15f)
		{
		}
	}

	private void UNetVersion()
	{
	}

	public int Networkhacked
	{
		get
		{
			return this.hacked;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.hacked, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.hacked);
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
			writer.WritePackedUInt32((uint)this.hacked);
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
			this.hacked = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.hacked = (int)reader.ReadPackedUInt32();
		}
	}
}
