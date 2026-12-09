using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 4, sendInterval = 0.1f)]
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
	public NetworkInstanceId ownerID;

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

	private static int kRpcRpcFallInHole = -1754822408;

	protected override void Awake()
	{
		base.Awake();
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			foreach (NetworkConnection networkConnection in NetworkServer.connections)
			{
				if (networkConnection != null)
				{
					this.playersObserving.Add(networkConnection);
					this.networkIdentity.RebuildObservers(true);
				}
			}
		}
	}

	[ClientRpc]
	public void RpcFallInHole()
	{
		if (!this.gc.serverPlayer)
		{
			this.item.FallInHole(null);
		}
	}

	public override bool OnRebuildObservers(HashSet<NetworkConnection> observers, bool initial)
	{
		return base.DoRebuildObservers(observers, initial);
	}

	public override bool OnCheckObserver(NetworkConnection newObserver)
	{
		return base.DoCheckObserver(newObserver);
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

	private void UNetVersion()
	{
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
			base.SetSyncVar<Vector3>(value, ref this.multPos, 1U);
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
			base.SetSyncVar<string>(value, ref this.itemName, 2U);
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
			base.SetSyncVar<bool>(value, ref this.cantPickUp, 4U);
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
			base.SetSyncVar<int>(value, ref this.itemCount, 8U);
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
			base.SetSyncVar<string>(value, ref this.firstContents, 16U);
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
			base.SetSyncVar<bool>(value, ref this.justSpilled, 32U);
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
			base.SetSyncVar<bool>(value, ref this.dangerous, 64U);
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
			base.SetSyncVar<bool>(value, ref this.flashingRepeatedly, 128U);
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
			base.SetSyncVar<bool>(value, ref this.shaking, 256U);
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
			base.SetSyncVar<bool>(value, ref this.airborne, 512U);
		}
	}

	public NetworkInstanceId NetworkownerID
	{
		get
		{
			return this.ownerID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.ownerID, 1024U);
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
			base.SetSyncVar<string>(value, ref this.spriteName, 2048U);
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
			base.SetSyncVar<bool>(value, ref this.clientActionsAfterDrop, 4096U);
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
			base.SetSyncVar<ulong>(value, ref this.intsPack, 8192U);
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
			base.SetSyncVar<ulong>(value, ref this.intsPack5, 16384U);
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
			base.SetSyncVar<uint>(value, ref this.boolsPack2, 32768U);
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
			base.SetSyncVar<string>(value, ref this.objectName, 65536U);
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
			base.SetSyncVar<string>(value, ref this.startingChunkRealDescription, 131072U);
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
			base.SetSyncVar<Vector2>(value, ref this.startingPosition, 262144U);
		}
	}

	protected static void InvokeRpcRpcFallInHole(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFallInHole called on server.");
			return;
		}
		((ObjectMultItem)obj).RpcFallInHole();
	}

	public void CallRpcFallInHole()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFallInHole called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultItem.kRpcRpcFallInHole);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcFallInHole");
	}

	public override int GetNetworkChannel()
	{
		return 4;
	}

	static ObjectMultItem()
	{
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultItem), ObjectMultItem.kRpcRpcFallInHole, new NetworkBehaviour.CmdDelegate(ObjectMultItem.InvokeRpcRpcFallInHole));
		NetworkCRC.RegisterBehaviour("ObjectMultItem", 4);
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.multPos);
			writer.Write(this.itemName);
			writer.Write(this.cantPickUp);
			writer.WritePackedUInt32((uint)this.itemCount);
			writer.Write(this.firstContents);
			writer.Write(this.justSpilled);
			writer.Write(this.dangerous);
			writer.Write(this.flashingRepeatedly);
			writer.Write(this.shaking);
			writer.Write(this.airborne);
			writer.Write(this.ownerID);
			writer.Write(this.spriteName);
			writer.Write(this.clientActionsAfterDrop);
			writer.WritePackedUInt64(this.intsPack);
			writer.WritePackedUInt64(this.intsPack5);
			writer.WritePackedUInt32(this.boolsPack2);
			writer.Write(this.objectName);
			writer.Write(this.startingChunkRealDescription);
			writer.Write(this.startingPosition);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.multPos);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.itemName);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.cantPickUp);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.itemCount);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.firstContents);
		}
		if ((base.syncVarDirtyBits & 32U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.justSpilled);
		}
		if ((base.syncVarDirtyBits & 64U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.dangerous);
		}
		if ((base.syncVarDirtyBits & 128U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.flashingRepeatedly);
		}
		if ((base.syncVarDirtyBits & 256U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.shaking);
		}
		if ((base.syncVarDirtyBits & 512U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.airborne);
		}
		if ((base.syncVarDirtyBits & 1024U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.ownerID);
		}
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.spriteName);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.clientActionsAfterDrop);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack5);
		}
		if ((base.syncVarDirtyBits & 32768U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32(this.boolsPack2);
		}
		if ((base.syncVarDirtyBits & 65536U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectName);
		}
		if ((base.syncVarDirtyBits & 131072U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingChunkRealDescription);
		}
		if ((base.syncVarDirtyBits & 262144U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingPosition);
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
			this.multPos = reader.ReadVector3();
			this.itemName = reader.ReadString();
			this.cantPickUp = reader.ReadBoolean();
			this.itemCount = (int)reader.ReadPackedUInt32();
			this.firstContents = reader.ReadString();
			this.justSpilled = reader.ReadBoolean();
			this.dangerous = reader.ReadBoolean();
			this.flashingRepeatedly = reader.ReadBoolean();
			this.shaking = reader.ReadBoolean();
			this.airborne = reader.ReadBoolean();
			this.ownerID = reader.ReadNetworkId();
			this.spriteName = reader.ReadString();
			this.clientActionsAfterDrop = reader.ReadBoolean();
			this.intsPack = reader.ReadPackedUInt64();
			this.intsPack5 = reader.ReadPackedUInt64();
			this.boolsPack2 = reader.ReadPackedUInt32();
			this.objectName = reader.ReadString();
			this.startingChunkRealDescription = reader.ReadString();
			this.startingPosition = reader.ReadVector2();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.multPos = reader.ReadVector3();
		}
		if ((num & 2) != 0)
		{
			this.itemName = reader.ReadString();
		}
		if ((num & 4) != 0)
		{
			this.cantPickUp = reader.ReadBoolean();
		}
		if ((num & 8) != 0)
		{
			this.itemCount = (int)reader.ReadPackedUInt32();
		}
		if ((num & 16) != 0)
		{
			this.firstContents = reader.ReadString();
		}
		if ((num & 32) != 0)
		{
			this.justSpilled = reader.ReadBoolean();
		}
		if ((num & 64) != 0)
		{
			this.dangerous = reader.ReadBoolean();
		}
		if ((num & 128) != 0)
		{
			this.flashingRepeatedly = reader.ReadBoolean();
		}
		if ((num & 256) != 0)
		{
			this.shaking = reader.ReadBoolean();
		}
		if ((num & 512) != 0)
		{
			this.airborne = reader.ReadBoolean();
		}
		if ((num & 1024) != 0)
		{
			this.ownerID = reader.ReadNetworkId();
		}
		if ((num & 2048) != 0)
		{
			this.spriteName = reader.ReadString();
		}
		if ((num & 4096) != 0)
		{
			this.clientActionsAfterDrop = reader.ReadBoolean();
		}
		if ((num & 8192) != 0)
		{
			this.intsPack = reader.ReadPackedUInt64();
		}
		if ((num & 16384) != 0)
		{
			this.intsPack5 = reader.ReadPackedUInt64();
		}
		if ((num & 32768) != 0)
		{
			this.boolsPack2 = reader.ReadPackedUInt32();
		}
		if ((num & 65536) != 0)
		{
			this.objectName = reader.ReadString();
		}
		if ((num & 131072) != 0)
		{
			this.startingChunkRealDescription = reader.ReadString();
		}
		if ((num & 262144) != 0)
		{
			this.startingPosition = reader.ReadVector2();
		}
	}

	public override void PreStartClient()
	{
		base.PreStartClient();
	}
}
