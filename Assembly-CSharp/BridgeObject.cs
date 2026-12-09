using System;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

public class BridgeObject : ObjectReal
{
	private tk2dSprite mySprite;

	[SyncVar]
	private bool facingNS;

	protected override void Awake()
	{
		base.Awake();
		this.notRealObject = true;
		this.mySprite = base.GetComponent<tk2dSprite>();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.serverPlayer)
		{
			if (this.startingChunkReal.name.Contains("NS"))
			{
				this.mySprite.SetSprite("B_BridgeNS");
				this.NetworkfacingNS = true;
			}
			else
			{
				this.mySprite.SetSprite("B_Bridge");
			}
		}
		else if (this.facingNS)
		{
			this.mySprite.SetSprite("B_BridgeNS");
		}
		else
		{
			this.mySprite.SetSprite("B_Bridge");
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkfacingNS
	{
		get
		{
			return this.facingNS;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.facingNS, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.facingNS);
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
			writer.Write(this.facingNS);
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
			this.facingNS = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.facingNS = reader.ReadBoolean();
		}
	}
}
