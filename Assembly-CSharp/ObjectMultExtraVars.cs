using System;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

[NetworkSettings(channel = 4, sendInterval = 0.1f)]
public class ObjectMultExtraVars : NetworkBehaviour
{
	[SyncVar]
	public int levelTheme;

	[SyncVar]
	public int bigQuestObjectCount;

	[SyncVar]
	public int bigQuestObjectCountTotal;

	public void RevertAllVars()
	{
		this.NetworklevelTheme = -1;
		this.NetworkbigQuestObjectCount = 0;
		this.NetworkbigQuestObjectCountTotal = 0;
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

	public int NetworkbigQuestObjectCount
	{
		get
		{
			return this.bigQuestObjectCount;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.bigQuestObjectCount, 2U);
		}
	}

	public int NetworkbigQuestObjectCountTotal
	{
		get
		{
			return this.bigQuestObjectCountTotal;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.bigQuestObjectCountTotal, 4U);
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
			writer.WritePackedUInt32((uint)this.bigQuestObjectCount);
			writer.WritePackedUInt32((uint)this.bigQuestObjectCountTotal);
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
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.bigQuestObjectCount);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.bigQuestObjectCountTotal);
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
			this.bigQuestObjectCount = (int)reader.ReadPackedUInt32();
			this.bigQuestObjectCountTotal = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.levelTheme = (int)reader.ReadPackedUInt32();
		}
		if ((num & 2) != 0)
		{
			this.bigQuestObjectCount = (int)reader.ReadPackedUInt32();
		}
		if ((num & 4) != 0)
		{
			this.bigQuestObjectCountTotal = (int)reader.ReadPackedUInt32();
		}
	}
}
