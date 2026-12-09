using System;
using System.Runtime.InteropServices;
using Mirror;
using UnityEngine;

public class ObjectMultFire : ObjectMultPlayfield
{
	[SyncVar]
	public uint burningObjectID;

	[SyncVar]
	public bool destroying;

	[SyncVar]
	public int timesDamaged;

	[SyncVar]
	public Vector3 fireParticlesPosition;

	[SyncVar]
	public ulong intsPack;

	[SyncVar]
	public ulong intsPack5;

	[SyncVar]
	public uint boolsPack2;

	[SyncVar]
	public string objectName;

	[SyncVar]
	public string startingChunkRealDescription;

	[SyncVar]
	public Vector2 startingPosition;

	public bool _functional;

	public bool _hackable;

	public bool _interactable;

	public bool _someoneInteracting;

	public bool _noHighlighting;

	public int _questNum;

	public int _startingChunk;

	public int _startingSector;

	public int _hazardDamage;

	public bool functional
	{
		get
		{
			this._functional = (this.boolsPack2 & 1U) > 0U;
			return (this.boolsPack2 & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967294U) | Convert.ToUInt32(value));
			this._functional = value;
		}
	}

	public bool hackable
	{
		get
		{
			this._hackable = ((this.boolsPack2 >> 1) & 1U) > 0U;
			return ((this.boolsPack2 >> 1) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967293U) | (Convert.ToUInt32(value) << 1));
			this._hackable = value;
		}
	}

	public bool interactable
	{
		get
		{
			this._interactable = ((this.boolsPack2 >> 2) & 1U) > 0U;
			return ((this.boolsPack2 >> 2) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967291U) | (Convert.ToUInt32(value) << 2));
			this._interactable = value;
		}
	}

	public bool someoneInteracting
	{
		get
		{
			this._someoneInteracting = ((this.boolsPack2 >> 3) & 1U) > 0U;
			return ((this.boolsPack2 >> 3) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967287U) | (Convert.ToUInt32(value) << 3));
			this._someoneInteracting = value;
		}
	}

	public bool noHighlighting
	{
		get
		{
			this._noHighlighting = ((this.boolsPack2 >> 4) & 1U) > 0U;
			return ((this.boolsPack2 >> 4) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967279U) | (Convert.ToUInt32(value) << 4));
			this._noHighlighting = value;
		}
	}

	public int questNum
	{
		get
		{
			this._questNum = (int)(this.intsPack5 & 255UL);
			return (int)(this.intsPack5 & 255UL);
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446744073709551360UL) | (ulong)((long)value);
			this._questNum = value;
		}
	}

	public int startingChunk
	{
		get
		{
			this._startingChunk = (int)((this.intsPack5 >> 8) & 255UL);
			return (int)((this.intsPack5 >> 8) & 255UL);
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._startingChunk = value;
		}
	}

	public int startingSector
	{
		get
		{
			this._startingSector = (int)((this.intsPack5 >> 16) & 255UL);
			return (int)(this.intsPack5 >> 16) & 255;
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._startingSector = value;
		}
	}

	public int hazardDamage
	{
		get
		{
			this._hazardDamage = (int)((this.intsPack5 >> 24) & 255UL);
			return (int)(this.intsPack5 >> 24) & 255;
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._hazardDamage = value;
		}
	}

	public override bool Weaved()
	{
		return true;
	}

	public uint NetworkburningObjectID
	{
		get
		{
			return this.burningObjectID;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<uint>(value, ref this.burningObjectID, 1UL, null);
		}
	}

	public bool Networkdestroying
	{
		get
		{
			return this.destroying;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<bool>(value, ref this.destroying, 2UL, null);
		}
	}

	public int NetworktimesDamaged
	{
		get
		{
			return this.timesDamaged;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<int>(value, ref this.timesDamaged, 4UL, null);
		}
	}

	public Vector3 NetworkfireParticlesPosition
	{
		get
		{
			return this.fireParticlesPosition;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector3>(value, ref this.fireParticlesPosition, 8UL, null);
		}
	}

	public ulong NetworkintsPack
	{
		get
		{
			return this.intsPack;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<ulong>(value, ref this.intsPack, 16UL, null);
		}
	}

	public ulong NetworkintsPack5
	{
		get
		{
			return this.intsPack5;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<ulong>(value, ref this.intsPack5, 32UL, null);
		}
	}

	public uint NetworkboolsPack2
	{
		get
		{
			return this.boolsPack2;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<uint>(value, ref this.boolsPack2, 64UL, null);
		}
	}

	public string NetworkobjectName
	{
		get
		{
			return this.objectName;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.objectName, 128UL, null);
		}
	}

	public string NetworkstartingChunkRealDescription
	{
		get
		{
			return this.startingChunkRealDescription;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.startingChunkRealDescription, 256UL, null);
		}
	}

	public Vector2 NetworkstartingPosition
	{
		get
		{
			return this.startingPosition;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.startingPosition, 512UL, null);
		}
	}

	public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
	{
		base.SerializeSyncVars(writer, forceAll);
		if (forceAll)
		{
			writer.WriteVarUInt(this.burningObjectID);
			writer.WriteBool(this.destroying);
			writer.WriteVarInt(this.timesDamaged);
			writer.WriteVector3(this.fireParticlesPosition);
			writer.WriteVarULong(this.intsPack);
			writer.WriteVarULong(this.intsPack5);
			writer.WriteVarUInt(this.boolsPack2);
			writer.WriteString(this.objectName);
			writer.WriteString(this.startingChunkRealDescription);
			writer.WriteVector2(this.startingPosition);
			return;
		}
		writer.WriteVarULong(this.syncVarDirtyBits);
		if ((this.syncVarDirtyBits & 1UL) != 0UL)
		{
			writer.WriteVarUInt(this.burningObjectID);
		}
		if ((this.syncVarDirtyBits & 2UL) != 0UL)
		{
			writer.WriteBool(this.destroying);
		}
		if ((this.syncVarDirtyBits & 4UL) != 0UL)
		{
			writer.WriteVarInt(this.timesDamaged);
		}
		if ((this.syncVarDirtyBits & 8UL) != 0UL)
		{
			writer.WriteVector3(this.fireParticlesPosition);
		}
		if ((this.syncVarDirtyBits & 16UL) != 0UL)
		{
			writer.WriteVarULong(this.intsPack);
		}
		if ((this.syncVarDirtyBits & 32UL) != 0UL)
		{
			writer.WriteVarULong(this.intsPack5);
		}
		if ((this.syncVarDirtyBits & 64UL) != 0UL)
		{
			writer.WriteVarUInt(this.boolsPack2);
		}
		if ((this.syncVarDirtyBits & 128UL) != 0UL)
		{
			writer.WriteString(this.objectName);
		}
		if ((this.syncVarDirtyBits & 256UL) != 0UL)
		{
			writer.WriteString(this.startingChunkRealDescription);
		}
		if ((this.syncVarDirtyBits & 512UL) != 0UL)
		{
			writer.WriteVector2(this.startingPosition);
		}
	}

	public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
	{
		base.DeserializeSyncVars(reader, initialState);
		if (initialState)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.burningObjectID, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<bool>(ref this.destroying, null, reader.ReadBool());
			base.GeneratedSyncVarDeserialize<int>(ref this.timesDamaged, null, reader.ReadVarInt());
			base.GeneratedSyncVarDeserialize<Vector3>(ref this.fireParticlesPosition, null, reader.ReadVector3());
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack, null, reader.ReadVarULong());
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack5, null, reader.ReadVarULong());
			base.GeneratedSyncVarDeserialize<uint>(ref this.boolsPack2, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<string>(ref this.objectName, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<string>(ref this.startingChunkRealDescription, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingPosition, null, reader.ReadVector2());
			return;
		}
		long num = (long)reader.ReadVarULong();
		if ((num & 1L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.burningObjectID, null, reader.ReadVarUInt());
		}
		if ((num & 2L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<bool>(ref this.destroying, null, reader.ReadBool());
		}
		if ((num & 4L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<int>(ref this.timesDamaged, null, reader.ReadVarInt());
		}
		if ((num & 8L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector3>(ref this.fireParticlesPosition, null, reader.ReadVector3());
		}
		if ((num & 16L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack, null, reader.ReadVarULong());
		}
		if ((num & 32L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack5, null, reader.ReadVarULong());
		}
		if ((num & 64L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.boolsPack2, null, reader.ReadVarUInt());
		}
		if ((num & 128L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.objectName, null, reader.ReadString());
		}
		if ((num & 256L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.startingChunkRealDescription, null, reader.ReadString());
		}
		if ((num & 512L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingPosition, null, reader.ReadVector2());
		}
	}
}
