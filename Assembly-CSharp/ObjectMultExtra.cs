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
	public bool hasTracks;

	[SyncVar]
	public bool quickGame;

	[SyncVar]
	public string serverVersion;

	[SyncVar]
	public bool pvp;

	[SyncVar]
	public bool serverInitiallyFull;

	[SyncVar]
	public bool notReadyToEnterLevel;

	[SyncVar]
	public bool finishedLevel;

	[SyncVar]
	public Vector2 multPos;

	[SyncVar]
	public Vector2 finalDest;

	[SyncVar]
	public bool hidden;

	[SyncVar]
	public int sittingDir;

	[SyncVar]
	public bool didAsk;

	[SyncVar]
	public int clockTime;

	[SyncVar]
	public int relPlayer2;

	[SyncVar]
	public int relPlayer3;

	[SyncVar]
	public int relPlayer4;

	[SyncVar]
	public string bodyColor;

	[SyncVar]
	public string bodyType;

	[SyncVar]
	public string legsColor;

	[SyncVar]
	public string eyesType;

	[SyncVar]
	public string eyesColor;

	[SyncVar]
	public string startingHeadPiece;

	[SyncVar]
	public string realName;

	[SyncVar]
	public bool effectsOnSpawn;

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

	public void RevertAllVars()
	{
		this.NetworkrandomSeedLetter = string.Empty;
		this.NetworkrandomSeedNum = 0;
		this.NetworkclientDifficulty = 0;
		this.NetworkcurLevel = 0;
		this.NetworkcurLevelEndless = 0;
		this.NetworklevelFeeling = string.Empty;
		this.NetworklevelType = string.Empty;
		this.NetworkhasTracks = false;
		this.NetworkquickGame = false;
		this.NetworkserverVersion = string.Empty;
		this.Networkpvp = false;
		this.NetworkserverInitiallyFull = false;
		this.NetworknotReadyToEnterLevel = false;
		this.NetworkfinishedLevel = false;
		this.NetworkmultPos = Vector2.zero;
		this.NetworkfinalDest = Vector2.zero;
		this.Networkhidden = false;
		this.NetworksittingDir = 0;
		this.NetworkdidAsk = false;
		this.NetworkclockTime = 0;
		this.NetworkrelPlayer2 = 0;
		this.NetworkrelPlayer3 = 0;
		this.NetworkrelPlayer4 = 0;
		this.NetworkbodyColor = string.Empty;
		this.NetworkbodyType = string.Empty;
		this.NetworklegsColor = string.Empty;
		this.NetworkeyesType = string.Empty;
		this.NetworkeyesColor = string.Empty;
		this.NetworkstartingHeadPiece = string.Empty;
		this.NetworkrealName = string.Empty;
		this.NetworkeffectsOnSpawn = false;
		this.didSetRelPlayer2 = false;
		this.didSetRelPlayer3 = false;
		this.didSetRelPlayer4 = false;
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

	public bool NetworkhasTracks
	{
		get
		{
			return this.hasTracks;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hasTracks, 128U);
		}
	}

	public bool NetworkquickGame
	{
		get
		{
			return this.quickGame;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.quickGame, 256U);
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
			base.SetSyncVar<string>(value, ref this.serverVersion, 512U);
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
			base.SetSyncVar<bool>(value, ref this.pvp, 1024U);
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
			base.SetSyncVar<bool>(value, ref this.serverInitiallyFull, 2048U);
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
			base.SetSyncVar<bool>(value, ref this.notReadyToEnterLevel, 4096U);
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
			base.SetSyncVar<bool>(value, ref this.finishedLevel, 8192U);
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
			base.SetSyncVar<Vector2>(value, ref this.multPos, 16384U);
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
			base.SetSyncVar<Vector2>(value, ref this.finalDest, 32768U);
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
			base.SetSyncVar<bool>(value, ref this.hidden, 65536U);
		}
	}

	public int NetworksittingDir
	{
		get
		{
			return this.sittingDir;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.sittingDir, 131072U);
		}
	}

	public bool NetworkdidAsk
	{
		get
		{
			return this.didAsk;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.didAsk, 262144U);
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
			base.SetSyncVar<int>(value, ref this.clockTime, 524288U);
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
			base.SetSyncVar<int>(value, ref this.relPlayer2, 1048576U);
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
			base.SetSyncVar<int>(value, ref this.relPlayer3, 2097152U);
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
			base.SetSyncVar<int>(value, ref this.relPlayer4, 4194304U);
		}
	}

	public string NetworkbodyColor
	{
		get
		{
			return this.bodyColor;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.bodyColor, 8388608U);
		}
	}

	public string NetworkbodyType
	{
		get
		{
			return this.bodyType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.bodyType, 16777216U);
		}
	}

	public string NetworklegsColor
	{
		get
		{
			return this.legsColor;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.legsColor, 33554432U);
		}
	}

	public string NetworkeyesType
	{
		get
		{
			return this.eyesType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.eyesType, 67108864U);
		}
	}

	public string NetworkeyesColor
	{
		get
		{
			return this.eyesColor;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.eyesColor, 134217728U);
		}
	}

	public string NetworkstartingHeadPiece
	{
		get
		{
			return this.startingHeadPiece;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.startingHeadPiece, 268435456U);
		}
	}

	public string NetworkrealName
	{
		get
		{
			return this.realName;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.realName, 536870912U);
		}
	}

	public bool NetworkeffectsOnSpawn
	{
		get
		{
			return this.effectsOnSpawn;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.effectsOnSpawn, 1073741824U);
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
			writer.Write(this.hasTracks);
			writer.Write(this.quickGame);
			writer.Write(this.serverVersion);
			writer.Write(this.pvp);
			writer.Write(this.serverInitiallyFull);
			writer.Write(this.notReadyToEnterLevel);
			writer.Write(this.finishedLevel);
			writer.Write(this.multPos);
			writer.Write(this.finalDest);
			writer.Write(this.hidden);
			writer.WritePackedUInt32((uint)this.sittingDir);
			writer.Write(this.didAsk);
			writer.WritePackedUInt32((uint)this.clockTime);
			writer.WritePackedUInt32((uint)this.relPlayer2);
			writer.WritePackedUInt32((uint)this.relPlayer3);
			writer.WritePackedUInt32((uint)this.relPlayer4);
			writer.Write(this.bodyColor);
			writer.Write(this.bodyType);
			writer.Write(this.legsColor);
			writer.Write(this.eyesType);
			writer.Write(this.eyesColor);
			writer.Write(this.startingHeadPiece);
			writer.Write(this.realName);
			writer.Write(this.effectsOnSpawn);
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
			writer.Write(this.hasTracks);
		}
		if ((base.syncVarDirtyBits & 256U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.quickGame);
		}
		if ((base.syncVarDirtyBits & 512U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.serverVersion);
		}
		if ((base.syncVarDirtyBits & 1024U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.pvp);
		}
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.serverInitiallyFull);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.notReadyToEnterLevel);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.finishedLevel);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.multPos);
		}
		if ((base.syncVarDirtyBits & 32768U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.finalDest);
		}
		if ((base.syncVarDirtyBits & 65536U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.hidden);
		}
		if ((base.syncVarDirtyBits & 131072U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.sittingDir);
		}
		if ((base.syncVarDirtyBits & 262144U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.didAsk);
		}
		if ((base.syncVarDirtyBits & 524288U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.clockTime);
		}
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.relPlayer2);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.relPlayer3);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.relPlayer4);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.bodyColor);
		}
		if ((base.syncVarDirtyBits & 16777216U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.bodyType);
		}
		if ((base.syncVarDirtyBits & 33554432U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.legsColor);
		}
		if ((base.syncVarDirtyBits & 67108864U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.eyesType);
		}
		if ((base.syncVarDirtyBits & 134217728U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.eyesColor);
		}
		if ((base.syncVarDirtyBits & 268435456U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.startingHeadPiece);
		}
		if ((base.syncVarDirtyBits & 536870912U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.realName);
		}
		if ((base.syncVarDirtyBits & 1073741824U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.effectsOnSpawn);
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
			this.hasTracks = reader.ReadBoolean();
			this.quickGame = reader.ReadBoolean();
			this.serverVersion = reader.ReadString();
			this.pvp = reader.ReadBoolean();
			this.serverInitiallyFull = reader.ReadBoolean();
			this.notReadyToEnterLevel = reader.ReadBoolean();
			this.finishedLevel = reader.ReadBoolean();
			this.multPos = reader.ReadVector2();
			this.finalDest = reader.ReadVector2();
			this.hidden = reader.ReadBoolean();
			this.sittingDir = (int)reader.ReadPackedUInt32();
			this.didAsk = reader.ReadBoolean();
			this.clockTime = (int)reader.ReadPackedUInt32();
			this.relPlayer2 = (int)reader.ReadPackedUInt32();
			this.relPlayer3 = (int)reader.ReadPackedUInt32();
			this.relPlayer4 = (int)reader.ReadPackedUInt32();
			this.bodyColor = reader.ReadString();
			this.bodyType = reader.ReadString();
			this.legsColor = reader.ReadString();
			this.eyesType = reader.ReadString();
			this.eyesColor = reader.ReadString();
			this.startingHeadPiece = reader.ReadString();
			this.realName = reader.ReadString();
			this.effectsOnSpawn = reader.ReadBoolean();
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
			this.hasTracks = reader.ReadBoolean();
		}
		if ((num & 256) != 0)
		{
			this.quickGame = reader.ReadBoolean();
		}
		if ((num & 512) != 0)
		{
			this.serverVersion = reader.ReadString();
		}
		if ((num & 1024) != 0)
		{
			this.pvp = reader.ReadBoolean();
		}
		if ((num & 2048) != 0)
		{
			this.serverInitiallyFull = reader.ReadBoolean();
		}
		if ((num & 4096) != 0)
		{
			this.notReadyToEnterLevel = reader.ReadBoolean();
		}
		if ((num & 8192) != 0)
		{
			this.finishedLevel = reader.ReadBoolean();
		}
		if ((num & 16384) != 0)
		{
			this.multPos = reader.ReadVector2();
		}
		if ((num & 32768) != 0)
		{
			this.finalDest = reader.ReadVector2();
		}
		if ((num & 65536) != 0)
		{
			this.hidden = reader.ReadBoolean();
		}
		if ((num & 131072) != 0)
		{
			this.sittingDir = (int)reader.ReadPackedUInt32();
		}
		if ((num & 262144) != 0)
		{
			this.didAsk = reader.ReadBoolean();
		}
		if ((num & 524288) != 0)
		{
			this.clockTime = (int)reader.ReadPackedUInt32();
		}
		if ((num & 1048576) != 0)
		{
			this.relPlayer2 = (int)reader.ReadPackedUInt32();
		}
		if ((num & 2097152) != 0)
		{
			this.relPlayer3 = (int)reader.ReadPackedUInt32();
		}
		if ((num & 4194304) != 0)
		{
			this.relPlayer4 = (int)reader.ReadPackedUInt32();
		}
		if ((num & 8388608) != 0)
		{
			this.bodyColor = reader.ReadString();
		}
		if ((num & 16777216) != 0)
		{
			this.bodyType = reader.ReadString();
		}
		if ((num & 33554432) != 0)
		{
			this.legsColor = reader.ReadString();
		}
		if ((num & 67108864) != 0)
		{
			this.eyesType = reader.ReadString();
		}
		if ((num & 134217728) != 0)
		{
			this.eyesColor = reader.ReadString();
		}
		if ((num & 268435456) != 0)
		{
			this.startingHeadPiece = reader.ReadString();
		}
		if ((num & 536870912) != 0)
		{
			this.realName = reader.ReadString();
		}
		if ((num & 1073741824) != 0)
		{
			this.effectsOnSpawn = reader.ReadBoolean();
		}
	}
}
