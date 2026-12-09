using System;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

[NetworkSettings(channel = 4, sendInterval = 0.1f)]
public class ObjectMultExtraVars : NetworkBehaviour
{
	[SyncVar]
	public string gameCode;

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

	[SyncVar]
	public int continues;

	[SyncVar]
	public string originalName;

	public void RevertAllVars()
	{
		this.NetworkgameCode = string.Empty;
		this.NetworklevelTheme = -1;
		this.NetworkbigQuestObjectCount = 0;
		this.NetworkbigQuestObjectCountTotal = 0;
		this.NetworkbigQuestTarget1 = string.Empty;
		this.NetworkbigQuestTarget2 = string.Empty;
		this.Networkcontinues = 0;
		this.NetworkoriginalName = string.Empty;
	}

	private void UNetVersion()
	{
	}

	public string NetworkgameCode
	{
		get
		{
			return this.gameCode;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.gameCode, 1U);
		}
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
			base.SetSyncVar<int>(value, ref this.levelTheme, 2U);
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
			base.SetSyncVar<int>(value, ref this.bigQuestObjectCount, 4U);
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
			base.SetSyncVar<int>(value, ref this.bigQuestObjectCountTotal, 8U);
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
			base.SetSyncVar<string>(value, ref this.bigQuestTarget1, 16U);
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
			base.SetSyncVar<string>(value, ref this.bigQuestTarget2, 32U);
		}
	}

	public int Networkcontinues
	{
		get
		{
			return this.continues;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.continues, 64U);
		}
	}

	public string NetworkoriginalName
	{
		get
		{
			return this.originalName;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.originalName, 128U);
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
			writer.Write(this.gameCode);
			writer.WritePackedUInt32((uint)this.levelTheme);
			writer.WritePackedUInt32((uint)this.bigQuestObjectCount);
			writer.WritePackedUInt32((uint)this.bigQuestObjectCountTotal);
			writer.Write(this.bigQuestTarget1);
			writer.Write(this.bigQuestTarget2);
			writer.WritePackedUInt32((uint)this.continues);
			writer.Write(this.originalName);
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
			writer.Write(this.gameCode);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.levelTheme);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.bigQuestObjectCount);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.bigQuestObjectCountTotal);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.bigQuestTarget1);
		}
		if ((base.syncVarDirtyBits & 32U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.bigQuestTarget2);
		}
		if ((base.syncVarDirtyBits & 64U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.continues);
		}
		if ((base.syncVarDirtyBits & 128U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.originalName);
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
			this.gameCode = reader.ReadString();
			this.levelTheme = (int)reader.ReadPackedUInt32();
			this.bigQuestObjectCount = (int)reader.ReadPackedUInt32();
			this.bigQuestObjectCountTotal = (int)reader.ReadPackedUInt32();
			this.bigQuestTarget1 = reader.ReadString();
			this.bigQuestTarget2 = reader.ReadString();
			this.continues = (int)reader.ReadPackedUInt32();
			this.originalName = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.gameCode = reader.ReadString();
		}
		if ((num & 2) != 0)
		{
			this.levelTheme = (int)reader.ReadPackedUInt32();
		}
		if ((num & 4) != 0)
		{
			this.bigQuestObjectCount = (int)reader.ReadPackedUInt32();
		}
		if ((num & 8) != 0)
		{
			this.bigQuestObjectCountTotal = (int)reader.ReadPackedUInt32();
		}
		if ((num & 16) != 0)
		{
			this.bigQuestTarget1 = reader.ReadString();
		}
		if ((num & 32) != 0)
		{
			this.bigQuestTarget2 = reader.ReadString();
		}
		if ((num & 64) != 0)
		{
			this.continues = (int)reader.ReadPackedUInt32();
		}
		if ((num & 128) != 0)
		{
			this.originalName = reader.ReadString();
		}
	}
}
