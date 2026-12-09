using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 4, sendInterval = 0.1f)]
public class ObjectMultExtra : NetworkBehaviour
{
	[SyncVar]
	public string randomSeedLetter;

	[SyncVar]
	public int randomSeedNum;

	[SyncVar]
	public int clientDifficulty;

	[SyncVar]
	public int curLevel;

	[SyncVar]
	public int curLevelEndless;

	[SyncVar]
	public string levelFeeling;

	[SyncVar]
	public string levelType;

	[SyncVar]
	public Vector2 multPos;

	[SyncVar]
	public Vector2 finalDest;

	[SyncVar]
	public bool hidden;

	[SyncVar]
	public int clockTime;

	[SyncVar]
	public string serverVersion;

	[SyncVar]
	public bool pvp;

	[SyncVar]
	public bool serverInitiallyFull;

	[SyncVar]
	public bool notReadyToEnterLevel;

	[SyncVar]
	public int relPlayer2;

	[SyncVar]
	public int relPlayer3;

	[SyncVar]
	public int relPlayer4;

	[SyncVar]
	public bool finishedLevel;

	public bool didSetRelPlayer2;

	public bool didSetRelPlayer3;

	public bool didSetRelPlayer4;

	public void SetRelPlayer(int myPlayerNum, int myRel)
	{
		if (myPlayerNum == 2)
		{
			this.NetworkrelPlayer2 = myRel;
			this.didSetRelPlayer2 = true;
		}
		if (myPlayerNum == 3)
		{
			this.NetworkrelPlayer3 = myRel;
			this.didSetRelPlayer3 = true;
		}
		if (myPlayerNum == 4)
		{
			this.NetworkrelPlayer4 = myRel;
			this.didSetRelPlayer4 = true;
		}
	}

	private void UNetVersion()
	{
	}

	public string NetworkrandomSeedLetter
	{
		get
		{
			return this.randomSeedLetter;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.randomSeedLetter, 1U);
		}
	}

	public int NetworkrandomSeedNum
	{
		get
		{
			return this.randomSeedNum;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.randomSeedNum, 2U);
		}
	}

	public int NetworkclientDifficulty
	{
		get
		{
			return this.clientDifficulty;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.clientDifficulty, 4U);
		}
	}

	public int NetworkcurLevel
	{
		get
		{
			return this.curLevel;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.curLevel, 8U);
		}
	}

	public int NetworkcurLevelEndless
	{
		get
		{
			return this.curLevelEndless;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.curLevelEndless, 16U);
		}
	}

	public string NetworklevelFeeling
	{
		get
		{
			return this.levelFeeling;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.levelFeeling, 32U);
		}
	}

	public string NetworklevelType
	{
		get
		{
			return this.levelType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.levelType, 64U);
		}
	}

	public Vector2 NetworkmultPos
	{
		get
		{
			return this.multPos;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.multPos, 128U);
		}
	}

	public Vector2 NetworkfinalDest
	{
		get
		{
			return this.finalDest;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.finalDest, 256U);
		}
	}

	public bool Networkhidden
	{
		get
		{
			return this.hidden;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hidden, 512U);
		}
	}

	public int NetworkclockTime
	{
		get
		{
			return this.clockTime;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.clockTime, 1024U);
		}
	}

	public string NetworkserverVersion
	{
		get
		{
			return this.serverVersion;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.serverVersion, 2048U);
		}
	}

	public bool Networkpvp
	{
		get
		{
			return this.pvp;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.pvp, 4096U);
		}
	}

	public bool NetworkserverInitiallyFull
	{
		get
		{
			return this.serverInitiallyFull;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.serverInitiallyFull, 8192U);
		}
	}

	public bool NetworknotReadyToEnterLevel
	{
		get
		{
			return this.notReadyToEnterLevel;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.notReadyToEnterLevel, 16384U);
		}
	}

	public int NetworkrelPlayer2
	{
		get
		{
			return this.relPlayer2;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.relPlayer2, 32768U);
		}
	}

	public int NetworkrelPlayer3
	{
		get
		{
			return this.relPlayer3;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.relPlayer3, 65536U);
		}
	}

	public int NetworkrelPlayer4
	{
		get
		{
			return this.relPlayer4;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.relPlayer4, 131072U);
		}
	}

	public bool NetworkfinishedLevel
	{
		get
		{
			return this.finishedLevel;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.finishedLevel, 262144U);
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
			writer.Write(this.randomSeedLetter);
			writer.WritePackedUInt32((uint)this.randomSeedNum);
			writer.WritePackedUInt32((uint)this.clientDifficulty);
			writer.WritePackedUInt32((uint)this.curLevel);
			writer.WritePackedUInt32((uint)this.curLevelEndless);
			writer.Write(this.levelFeeling);
			writer.Write(this.levelType);
			writer.Write(this.multPos);
			writer.Write(this.finalDest);
			writer.Write(this.hidden);
			writer.WritePackedUInt32((uint)this.clockTime);
			writer.Write(this.serverVersion);
			writer.Write(this.pvp);
			writer.Write(this.serverInitiallyFull);
			writer.Write(this.notReadyToEnterLevel);
			writer.WritePackedUInt32((uint)this.relPlayer2);
			writer.WritePackedUInt32((uint)this.relPlayer3);
			writer.WritePackedUInt32((uint)this.relPlayer4);
			writer.Write(this.finishedLevel);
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
			writer.Write(this.randomSeedLetter);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.randomSeedNum);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.clientDifficulty);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.curLevel);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.curLevelEndless);
		}
		if ((base.syncVarDirtyBits & 32U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.levelFeeling);
		}
		if ((base.syncVarDirtyBits & 64U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.levelType);
		}
		if ((base.syncVarDirtyBits & 128U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.multPos);
		}
		if ((base.syncVarDirtyBits & 256U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.finalDest);
		}
		if ((base.syncVarDirtyBits & 512U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.hidden);
		}
		if ((base.syncVarDirtyBits & 1024U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.clockTime);
		}
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.serverVersion);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.pvp);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.serverInitiallyFull);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.notReadyToEnterLevel);
		}
		if ((base.syncVarDirtyBits & 32768U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.relPlayer2);
		}
		if ((base.syncVarDirtyBits & 65536U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.relPlayer3);
		}
		if ((base.syncVarDirtyBits & 131072U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.relPlayer4);
		}
		if ((base.syncVarDirtyBits & 262144U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.finishedLevel);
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
			this.randomSeedLetter = reader.ReadString();
			this.randomSeedNum = (int)reader.ReadPackedUInt32();
			this.clientDifficulty = (int)reader.ReadPackedUInt32();
			this.curLevel = (int)reader.ReadPackedUInt32();
			this.curLevelEndless = (int)reader.ReadPackedUInt32();
			this.levelFeeling = reader.ReadString();
			this.levelType = reader.ReadString();
			this.multPos = reader.ReadVector2();
			this.finalDest = reader.ReadVector2();
			this.hidden = reader.ReadBoolean();
			this.clockTime = (int)reader.ReadPackedUInt32();
			this.serverVersion = reader.ReadString();
			this.pvp = reader.ReadBoolean();
			this.serverInitiallyFull = reader.ReadBoolean();
			this.notReadyToEnterLevel = reader.ReadBoolean();
			this.relPlayer2 = (int)reader.ReadPackedUInt32();
			this.relPlayer3 = (int)reader.ReadPackedUInt32();
			this.relPlayer4 = (int)reader.ReadPackedUInt32();
			this.finishedLevel = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.randomSeedLetter = reader.ReadString();
		}
		if ((num & 2) != 0)
		{
			this.randomSeedNum = (int)reader.ReadPackedUInt32();
		}
		if ((num & 4) != 0)
		{
			this.clientDifficulty = (int)reader.ReadPackedUInt32();
		}
		if ((num & 8) != 0)
		{
			this.curLevel = (int)reader.ReadPackedUInt32();
		}
		if ((num & 16) != 0)
		{
			this.curLevelEndless = (int)reader.ReadPackedUInt32();
		}
		if ((num & 32) != 0)
		{
			this.levelFeeling = reader.ReadString();
		}
		if ((num & 64) != 0)
		{
			this.levelType = reader.ReadString();
		}
		if ((num & 128) != 0)
		{
			this.multPos = reader.ReadVector2();
		}
		if ((num & 256) != 0)
		{
			this.finalDest = reader.ReadVector2();
		}
		if ((num & 512) != 0)
		{
			this.hidden = reader.ReadBoolean();
		}
		if ((num & 1024) != 0)
		{
			this.clockTime = (int)reader.ReadPackedUInt32();
		}
		if ((num & 2048) != 0)
		{
			this.serverVersion = reader.ReadString();
		}
		if ((num & 4096) != 0)
		{
			this.pvp = reader.ReadBoolean();
		}
		if ((num & 8192) != 0)
		{
			this.serverInitiallyFull = reader.ReadBoolean();
		}
		if ((num & 16384) != 0)
		{
			this.notReadyToEnterLevel = reader.ReadBoolean();
		}
		if ((num & 32768) != 0)
		{
			this.relPlayer2 = (int)reader.ReadPackedUInt32();
		}
		if ((num & 65536) != 0)
		{
			this.relPlayer3 = (int)reader.ReadPackedUInt32();
		}
		if ((num & 131072) != 0)
		{
			this.relPlayer4 = (int)reader.ReadPackedUInt32();
		}
		if ((num & 262144) != 0)
		{
			this.finishedLevel = reader.ReadBoolean();
		}
	}
}
