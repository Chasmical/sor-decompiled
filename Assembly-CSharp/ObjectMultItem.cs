using System;
using System.Runtime.InteropServices;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;

public class ObjectMultItem : ObjectMultPlayfield
{
	[SyncVar]
	public Vector3 multPos;

	[SyncVar]
	public string itemName;

	[SyncVar]
	public bool cantPickUp;

	[SyncVar]
	public int itemCount;

	[SyncVar]
	public string firstContents;

	[SyncVar]
	public bool justSpilled;

	[SyncVar]
	public bool dangerous;

	[SyncVar]
	public bool flashingRepeatedly;

	[SyncVar]
	public bool shaking;

	[SyncVar]
	public bool airborne;

	[SyncVar]
	public uint ownerID;

	[SyncVar]
	public string spriteName;

	[SyncVar]
	public bool clientActionsAfterDrop;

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

	protected override void Awake()
	{
		base.Awake();
		this.syncInterval = 0f;
	}

	[ClientRpc]
	public void RpcFallInHole()
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		this.SendRPCInternal("System.Void ObjectMultItem::RpcFallInHole()", 435928342, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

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

	public Vector3 NetworkmultPos
	{
		get
		{
			return this.multPos;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector3>(value, ref this.multPos, 1UL, null);
		}
	}

	public string NetworkitemName
	{
		get
		{
			return this.itemName;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.itemName, 2UL, null);
		}
	}

	public bool NetworkcantPickUp
	{
		get
		{
			return this.cantPickUp;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<bool>(value, ref this.cantPickUp, 4UL, null);
		}
	}

	public int NetworkitemCount
	{
		get
		{
			return this.itemCount;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<int>(value, ref this.itemCount, 8UL, null);
		}
	}

	public string NetworkfirstContents
	{
		get
		{
			return this.firstContents;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.firstContents, 16UL, null);
		}
	}

	public bool NetworkjustSpilled
	{
		get
		{
			return this.justSpilled;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<bool>(value, ref this.justSpilled, 32UL, null);
		}
	}

	public bool Networkdangerous
	{
		get
		{
			return this.dangerous;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<bool>(value, ref this.dangerous, 64UL, null);
		}
	}

	public bool NetworkflashingRepeatedly
	{
		get
		{
			return this.flashingRepeatedly;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<bool>(value, ref this.flashingRepeatedly, 128UL, null);
		}
	}

	public bool Networkshaking
	{
		get
		{
			return this.shaking;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<bool>(value, ref this.shaking, 256UL, null);
		}
	}

	public bool Networkairborne
	{
		get
		{
			return this.airborne;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<bool>(value, ref this.airborne, 512UL, null);
		}
	}

	public uint NetworkownerID
	{
		get
		{
			return this.ownerID;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<uint>(value, ref this.ownerID, 1024UL, null);
		}
	}

	public string NetworkspriteName
	{
		get
		{
			return this.spriteName;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.spriteName, 2048UL, null);
		}
	}

	public bool NetworkclientActionsAfterDrop
	{
		get
		{
			return this.clientActionsAfterDrop;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<bool>(value, ref this.clientActionsAfterDrop, 4096UL, null);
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
			base.GeneratedSyncVarSetter<ulong>(value, ref this.intsPack, 8192UL, null);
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
			base.GeneratedSyncVarSetter<ulong>(value, ref this.intsPack5, 16384UL, null);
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
			base.GeneratedSyncVarSetter<uint>(value, ref this.boolsPack2, 32768UL, null);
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
			base.GeneratedSyncVarSetter<string>(value, ref this.objectName, 65536UL, null);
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
			base.GeneratedSyncVarSetter<string>(value, ref this.startingChunkRealDescription, 131072UL, null);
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
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.startingPosition, 262144UL, null);
		}
	}

	protected void UserCode_RpcFallInHole()
	{
		if (!this.gc.serverPlayer)
		{
			this.item.FallInHole(null);
		}
	}

	protected static void InvokeUserCode_RpcFallInHole(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFallInHole called on server.");
			return;
		}
		((ObjectMultItem)obj).UserCode_RpcFallInHole();
	}

	static ObjectMultItem()
	{
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultItem), "System.Void ObjectMultItem::RpcFallInHole()", new RemoteCallDelegate(ObjectMultItem.InvokeUserCode_RpcFallInHole));
	}

	public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
	{
		base.SerializeSyncVars(writer, forceAll);
		if (forceAll)
		{
			writer.WriteVector3(this.multPos);
			writer.WriteString(this.itemName);
			writer.WriteBool(this.cantPickUp);
			writer.WriteVarInt(this.itemCount);
			writer.WriteString(this.firstContents);
			writer.WriteBool(this.justSpilled);
			writer.WriteBool(this.dangerous);
			writer.WriteBool(this.flashingRepeatedly);
			writer.WriteBool(this.shaking);
			writer.WriteBool(this.airborne);
			writer.WriteVarUInt(this.ownerID);
			writer.WriteString(this.spriteName);
			writer.WriteBool(this.clientActionsAfterDrop);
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
			writer.WriteVector3(this.multPos);
		}
		if ((this.syncVarDirtyBits & 2UL) != 0UL)
		{
			writer.WriteString(this.itemName);
		}
		if ((this.syncVarDirtyBits & 4UL) != 0UL)
		{
			writer.WriteBool(this.cantPickUp);
		}
		if ((this.syncVarDirtyBits & 8UL) != 0UL)
		{
			writer.WriteVarInt(this.itemCount);
		}
		if ((this.syncVarDirtyBits & 16UL) != 0UL)
		{
			writer.WriteString(this.firstContents);
		}
		if ((this.syncVarDirtyBits & 32UL) != 0UL)
		{
			writer.WriteBool(this.justSpilled);
		}
		if ((this.syncVarDirtyBits & 64UL) != 0UL)
		{
			writer.WriteBool(this.dangerous);
		}
		if ((this.syncVarDirtyBits & 128UL) != 0UL)
		{
			writer.WriteBool(this.flashingRepeatedly);
		}
		if ((this.syncVarDirtyBits & 256UL) != 0UL)
		{
			writer.WriteBool(this.shaking);
		}
		if ((this.syncVarDirtyBits & 512UL) != 0UL)
		{
			writer.WriteBool(this.airborne);
		}
		if ((this.syncVarDirtyBits & 1024UL) != 0UL)
		{
			writer.WriteVarUInt(this.ownerID);
		}
		if ((this.syncVarDirtyBits & 2048UL) != 0UL)
		{
			writer.WriteString(this.spriteName);
		}
		if ((this.syncVarDirtyBits & 4096UL) != 0UL)
		{
			writer.WriteBool(this.clientActionsAfterDrop);
		}
		if ((this.syncVarDirtyBits & 8192UL) != 0UL)
		{
			writer.WriteVarULong(this.intsPack);
		}
		if ((this.syncVarDirtyBits & 16384UL) != 0UL)
		{
			writer.WriteVarULong(this.intsPack5);
		}
		if ((this.syncVarDirtyBits & 32768UL) != 0UL)
		{
			writer.WriteVarUInt(this.boolsPack2);
		}
		if ((this.syncVarDirtyBits & 65536UL) != 0UL)
		{
			writer.WriteString(this.objectName);
		}
		if ((this.syncVarDirtyBits & 131072UL) != 0UL)
		{
			writer.WriteString(this.startingChunkRealDescription);
		}
		if ((this.syncVarDirtyBits & 262144UL) != 0UL)
		{
			writer.WriteVector2(this.startingPosition);
		}
	}

	public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
	{
		base.DeserializeSyncVars(reader, initialState);
		if (initialState)
		{
			base.GeneratedSyncVarDeserialize<Vector3>(ref this.multPos, null, reader.ReadVector3());
			base.GeneratedSyncVarDeserialize<string>(ref this.itemName, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<bool>(ref this.cantPickUp, null, reader.ReadBool());
			base.GeneratedSyncVarDeserialize<int>(ref this.itemCount, null, reader.ReadVarInt());
			base.GeneratedSyncVarDeserialize<string>(ref this.firstContents, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<bool>(ref this.justSpilled, null, reader.ReadBool());
			base.GeneratedSyncVarDeserialize<bool>(ref this.dangerous, null, reader.ReadBool());
			base.GeneratedSyncVarDeserialize<bool>(ref this.flashingRepeatedly, null, reader.ReadBool());
			base.GeneratedSyncVarDeserialize<bool>(ref this.shaking, null, reader.ReadBool());
			base.GeneratedSyncVarDeserialize<bool>(ref this.airborne, null, reader.ReadBool());
			base.GeneratedSyncVarDeserialize<uint>(ref this.ownerID, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<string>(ref this.spriteName, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<bool>(ref this.clientActionsAfterDrop, null, reader.ReadBool());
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
			base.GeneratedSyncVarDeserialize<Vector3>(ref this.multPos, null, reader.ReadVector3());
		}
		if ((num & 2L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.itemName, null, reader.ReadString());
		}
		if ((num & 4L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<bool>(ref this.cantPickUp, null, reader.ReadBool());
		}
		if ((num & 8L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<int>(ref this.itemCount, null, reader.ReadVarInt());
		}
		if ((num & 16L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.firstContents, null, reader.ReadString());
		}
		if ((num & 32L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<bool>(ref this.justSpilled, null, reader.ReadBool());
		}
		if ((num & 64L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<bool>(ref this.dangerous, null, reader.ReadBool());
		}
		if ((num & 128L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<bool>(ref this.flashingRepeatedly, null, reader.ReadBool());
		}
		if ((num & 256L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<bool>(ref this.shaking, null, reader.ReadBool());
		}
		if ((num & 512L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<bool>(ref this.airborne, null, reader.ReadBool());
		}
		if ((num & 1024L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.ownerID, null, reader.ReadVarUInt());
		}
		if ((num & 2048L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.spriteName, null, reader.ReadString());
		}
		if ((num & 4096L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<bool>(ref this.clientActionsAfterDrop, null, reader.ReadBool());
		}
		if ((num & 8192L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack, null, reader.ReadVarULong());
		}
		if ((num & 16384L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack5, null, reader.ReadVarULong());
		}
		if ((num & 32768L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.boolsPack2, null, reader.ReadVarUInt());
		}
		if ((num & 65536L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.objectName, null, reader.ReadString());
		}
		if ((num & 131072L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.startingChunkRealDescription, null, reader.ReadString());
		}
		if ((num & 262144L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingPosition, null, reader.ReadVector2());
		}
	}
}
