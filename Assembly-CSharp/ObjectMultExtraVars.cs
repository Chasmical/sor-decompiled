using System;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

[NetworkSettings(channel = 4, sendInterval = 0.1f)]
public class ObjectMultExtraVars : NetworkBehaviour
{
	[SyncVar]
	public int levelTheme;

	public void RevertAllVars()
	{
		this.NetworklevelTheme = -1;
	}

	private void UNetVersion()
	{
	}

	public int NetworklevelTheme
	{
		get
		{
			return this.levelTheme;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.levelTheme, 1U);
		}
	}

	public override int GetNetworkChannel()
	{
		return 4;
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.levelTheme);
			return true;
		}
		bool flag = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.levelTheme);
		}
		if (!flag)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			this.levelTheme = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.levelTheme = (int)reader.ReadPackedUInt32();
		}
	}
}
