using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

public class BridgeObject : ObjectReal
{
	private tk2dSprite mySprite;

	[SyncVar]
	public bool hasDir;

	[SyncVar]
	public bool facingNS;

	public void SetVars()
	{
		this.notRealObject = true;
		this.mustDestroyNotRecycle = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.mySprite = null;
		this.NetworkhasDir = false;
		this.NetworkfacingNS = false;
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.mySprite = base.GetComponent<tk2dSprite>();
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
			if (this.startingChunkReal.name.Contains("NS"))
			{
				if (this.gc.canalHoles)
				{
					this.mySprite.SetSprite("B_BridgeHoleNS");
				}
				else
				{
					this.mySprite.SetSprite("B_BridgeNS");
				}
				this.NetworkfacingNS = true;
			}
			else
			{
				this.mySprite.SetSprite("B_Bridge");
			}
			this.NetworkhasDir = true;
		}
		else
		{
			base.StartCoroutine(this.StartInASec());
		}
	}

	private IEnumerator StartInASec()
	{
		while (!this.hasDir || !this.gc.loadComplete)
		{
			yield return null;
		}
		if (this.facingNS)
		{
			if (this.gc.canalHoles)
			{
				this.mySprite.SetSprite("B_BridgeHoleNS");
			}
			else
			{
				this.mySprite.SetSprite("B_BridgeNS");
			}
		}
		else
		{
			this.mySprite.SetSprite("B_Bridge");
		}
		yield break;
	}

	private void UNetVersion()
	{
	}

	public bool NetworkhasDir
	{
		get
		{
			return this.hasDir;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hasDir, 1048576U);
		}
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
			base.SetSyncVar<bool>(value, ref this.facingNS, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.hasDir);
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
			writer.Write(this.hasDir);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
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
			this.hasDir = reader.ReadBoolean();
			this.facingNS = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.hasDir = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.facingNS = reader.ReadBoolean();
		}
	}
}
