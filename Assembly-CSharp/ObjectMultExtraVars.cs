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

	[SyncVar]
	public string bigQuestTarget1;

	[SyncVar]
	public string bigQuestTarget2;

	public void RevertAllVars()
	{
		this.NetworklevelTheme = -1;
		this.NetworkbigQuestObjectCount = 0;
		this.NetworkbigQuestObjectCountTotal = 0;
		this.NetworkbigQuestTarget1 = string.Empty;
		this.NetworkbigQuestTarget2 = string.Empty;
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

	public string NetworkbigQuestTarget1
	{
		get
		{
			return this.bigQuestTarget1;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.bigQuestTarget1, 8U);
		}
	}

	public string NetworkbigQuestTarget2
	{
		get
		{
			return this.bigQuestTarget2;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.bigQuestTarget2, 16U);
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
			writer.Write(this.bigQuestTarget1);
			writer.Write(this.bigQuestTarget2);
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
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.bigQuestTarget1);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.bigQuestTarget2);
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
			this.bigQuestTarget1 = reader.ReadString();
			this.bigQuestTarget2 = reader.ReadString();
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
		if ((num & 8) != 0)
		{
			this.bigQuestTarget1 = reader.ReadString();
		}
		if ((num & 16) != 0)
		{
			this.bigQuestTarget2 = reader.ReadString();
		}
	}
}
