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

	[SyncVar]
	public bool hasMayorBadge;

	[SyncVar]
	public bool secretWerewolf;

	[SyncVar]
	public bool assassinTarget;

	[SyncVar]
	public bool assassinTargetExtra;

	[SyncVar]
	public bool offeredOfficeDrone;

	[SyncVar]
	public bool cantDoMoreTasks;

	[SyncVar]
	public int endingCrowdAgent;

	[SyncVar]
	public string mayorTurnover;

	[SyncVar]
	public goalType defaultGoalCode;

	[SyncVar]
	public bool superSpecialAbility;

	[SyncVar]
	public string equippedSpecialAbility;

	[SyncVar]
	public bool diminutive;

	public bool previousDiminutive;

	[SyncVar]
	public bool shirtless;

	public bool previousShirtless;

	[SyncVar]
	public bool pantsless;

	public bool previousPantsless;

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
		this.NetworkhasMayorBadge = false;
		this.NetworksecretWerewolf = false;
		this.NetworkassassinTarget = false;
		this.NetworkassassinTargetExtra = false;
		this.NetworkofferedOfficeDrone = false;
		this.NetworkcantDoMoreTasks = false;
		this.NetworkendingCrowdAgent = 0;
		this.NetworkmayorTurnover = string.Empty;
		this.NetworkdefaultGoalCode = goalType.None;
		this.NetworksuperSpecialAbility = false;
		this.NetworkequippedSpecialAbility = string.Empty;
		this.Networkdiminutive = false;
		this.previousDiminutive = false;
		this.Networkshirtless = false;
		this.previousShirtless = false;
		this.Networkpantsless = false;
		this.previousPantsless = false;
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

	public bool NetworkhasMayorBadge
	{
		get
		{
			return this.hasMayorBadge;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hasMayorBadge, 256U);
		}
	}

	public bool NetworksecretWerewolf
	{
		get
		{
			return this.secretWerewolf;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.secretWerewolf, 512U);
		}
	}

	public bool NetworkassassinTarget
	{
		get
		{
			return this.assassinTarget;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.assassinTarget, 1024U);
		}
	}

	public bool NetworkassassinTargetExtra
	{
		get
		{
			return this.assassinTargetExtra;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.assassinTargetExtra, 2048U);
		}
	}

	public bool NetworkofferedOfficeDrone
	{
		get
		{
			return this.offeredOfficeDrone;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.offeredOfficeDrone, 4096U);
		}
	}

	public bool NetworkcantDoMoreTasks
	{
		get
		{
			return this.cantDoMoreTasks;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.cantDoMoreTasks, 8192U);
		}
	}

	public int NetworkendingCrowdAgent
	{
		get
		{
			return this.endingCrowdAgent;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.endingCrowdAgent, 16384U);
		}
	}

	public string NetworkmayorTurnover
	{
		get
		{
			return this.mayorTurnover;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.mayorTurnover, 32768U);
		}
	}

	public goalType NetworkdefaultGoalCode
	{
		get
		{
			return this.defaultGoalCode;
		}
		[param: In]
		set
		{
			base.SetSyncVar<goalType>(value, ref this.defaultGoalCode, 65536U);
		}
	}

	public bool NetworksuperSpecialAbility
	{
		get
		{
			return this.superSpecialAbility;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.superSpecialAbility, 131072U);
		}
	}

	public string NetworkequippedSpecialAbility
	{
		get
		{
			return this.equippedSpecialAbility;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.equippedSpecialAbility, 262144U);
		}
	}

	public bool Networkdiminutive
	{
		get
		{
			return this.diminutive;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.diminutive, 524288U);
		}
	}

	public bool Networkshirtless
	{
		get
		{
			return this.shirtless;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.shirtless, 1048576U);
		}
	}

	public bool Networkpantsless
	{
		get
		{
			return this.pantsless;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.pantsless, 2097152U);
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
			writer.Write(this.hasMayorBadge);
			writer.Write(this.secretWerewolf);
			writer.Write(this.assassinTarget);
			writer.Write(this.assassinTargetExtra);
			writer.Write(this.offeredOfficeDrone);
			writer.Write(this.cantDoMoreTasks);
			writer.WritePackedUInt32((uint)this.endingCrowdAgent);
			writer.Write(this.mayorTurnover);
			writer.Write((int)this.defaultGoalCode);
			writer.Write(this.superSpecialAbility);
			writer.Write(this.equippedSpecialAbility);
			writer.Write(this.diminutive);
			writer.Write(this.shirtless);
			writer.Write(this.pantsless);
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
		if ((base.syncVarDirtyBits & 256U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.hasMayorBadge);
		}
		if ((base.syncVarDirtyBits & 512U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.secretWerewolf);
		}
		if ((base.syncVarDirtyBits & 1024U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.assassinTarget);
		}
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.assassinTargetExtra);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.offeredOfficeDrone);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.cantDoMoreTasks);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.endingCrowdAgent);
		}
		if ((base.syncVarDirtyBits & 32768U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.mayorTurnover);
		}
		if ((base.syncVarDirtyBits & 65536U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write((int)this.defaultGoalCode);
		}
		if ((base.syncVarDirtyBits & 131072U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.superSpecialAbility);
		}
		if ((base.syncVarDirtyBits & 262144U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.equippedSpecialAbility);
		}
		if ((base.syncVarDirtyBits & 524288U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.diminutive);
		}
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.shirtless);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.pantsless);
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
			this.hasMayorBadge = reader.ReadBoolean();
			this.secretWerewolf = reader.ReadBoolean();
			this.assassinTarget = reader.ReadBoolean();
			this.assassinTargetExtra = reader.ReadBoolean();
			this.offeredOfficeDrone = reader.ReadBoolean();
			this.cantDoMoreTasks = reader.ReadBoolean();
			this.endingCrowdAgent = (int)reader.ReadPackedUInt32();
			this.mayorTurnover = reader.ReadString();
			this.defaultGoalCode = (goalType)reader.ReadInt32();
			this.superSpecialAbility = reader.ReadBoolean();
			this.equippedSpecialAbility = reader.ReadString();
			this.diminutive = reader.ReadBoolean();
			this.shirtless = reader.ReadBoolean();
			this.pantsless = reader.ReadBoolean();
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
		if ((num & 256) != 0)
		{
			this.hasMayorBadge = reader.ReadBoolean();
		}
		if ((num & 512) != 0)
		{
			this.secretWerewolf = reader.ReadBoolean();
		}
		if ((num & 1024) != 0)
		{
			this.assassinTarget = reader.ReadBoolean();
		}
		if ((num & 2048) != 0)
		{
			this.assassinTargetExtra = reader.ReadBoolean();
		}
		if ((num & 4096) != 0)
		{
			this.offeredOfficeDrone = reader.ReadBoolean();
		}
		if ((num & 8192) != 0)
		{
			this.cantDoMoreTasks = reader.ReadBoolean();
		}
		if ((num & 16384) != 0)
		{
			this.endingCrowdAgent = (int)reader.ReadPackedUInt32();
		}
		if ((num & 32768) != 0)
		{
			this.mayorTurnover = reader.ReadString();
		}
		if ((num & 65536) != 0)
		{
			this.defaultGoalCode = (goalType)reader.ReadInt32();
		}
		if ((num & 131072) != 0)
		{
			this.superSpecialAbility = reader.ReadBoolean();
		}
		if ((num & 262144) != 0)
		{
			this.equippedSpecialAbility = reader.ReadString();
		}
		if ((num & 524288) != 0)
		{
			this.diminutive = reader.ReadBoolean();
		}
		if ((num & 1048576) != 0)
		{
			this.shirtless = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.pantsless = reader.ReadBoolean();
		}
	}
}
