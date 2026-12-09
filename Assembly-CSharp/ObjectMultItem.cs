using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 4, sendInterval = 0.1f)]
public class ObjectMultItem : NetworkBehaviour
{
	private GameController gc;

	private PlayfieldObject playfieldObject;

	private Item item;

	[SyncVar]
	public Vector3 multPos;

	private static int kRpcRpcFallInHole = -1754822408;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.playfieldObject = base.GetComponent<PlayfieldObject>();
		this.item = base.GetComponent<Item>();
	}

	[ClientRpc]
	public void RpcFallInHole()
	{
		if (!this.gc.serverPlayer)
		{
			this.item.FallInHole(null);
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
		if (forceAll)
		{
			writer.Write(this.multPos);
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
			writer.Write(this.multPos);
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
			this.multPos = reader.ReadVector3();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.multPos = reader.ReadVector3();
		}
	}
}
