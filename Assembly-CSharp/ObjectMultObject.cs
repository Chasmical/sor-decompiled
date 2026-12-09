using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 4, sendInterval = 0.1f)]
public class ObjectMultObject : NetworkBehaviour
{
	[SyncVar]
	public bool hasParticleEffect;

	[SyncVar]
	public bool onFire;

	[SyncVar]
	public string chestItem1;

	[SyncVar]
	public string chestItem2;

	[SyncVar]
	public string chestItem3;

	private GameController gc;

	private PlayfieldObject playfieldObject;

	private ObjectReal objectReal;

	private static int kRpcRpcDestroyLightReal = 1497763198;

	private static int kRpcRpcPlayObjectSpriteEffect;

	private static int kRpcRpcSetObjectSprite;

	private static int kRpcRpcAddAttachmentImage;

	private static int kRpcRpcRemoveAttachmentImage;

	private static int kRpcRpcSayDialogueObject;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.playfieldObject = base.GetComponent<PlayfieldObject>();
		this.objectReal = base.GetComponent<ObjectReal>();
	}

	public void RevertAllVars()
	{
		this.NetworkhasParticleEffect = false;
		this.NetworkonFire = false;
		this.NetworkchestItem1 = string.Empty;
		this.NetworkchestItem2 = string.Empty;
		this.NetworkchestItem3 = string.Empty;
	}

	[ClientRpc]
	public void RpcDestroyLightReal()
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.DestroyLightReal();
		}
	}

	public void PlayObjectSpriteEffect(string effectType)
	{
		int num = 0;
		if (effectType != null)
		{
			if (effectType == "FlashingRepeatedly")
			{
				num = 0;
			}
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcPlayObjectSpriteEffect(num);
		}
	}

	[ClientRpc]
	public void RpcPlayObjectSpriteEffect(int effectNum)
	{
		bool flag = false;
		string text = string.Empty;
		if (effectNum == 0)
		{
			text = "FlashingRepeatedly";
		}
		if (!this.gc.serverPlayer && !flag && this.objectReal != null)
		{
			this.objectReal.PlayObjectSpriteEffect(text);
		}
	}

	public void SetObjectSprite(string newSprite)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.gc.loadComplete)
		{
			this.CallRpcSetObjectSprite(newSprite);
		}
	}

	[ClientRpc]
	public void RpcSetObjectSprite(string newSprite)
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.SetObjectSprite(newSprite);
		}
	}

	public void AddAttachmentImage(string newSprite, Vector3 pos)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcAddAttachmentImage(newSprite, pos);
		}
	}

	[ClientRpc]
	public void RpcAddAttachmentImage(string newSprite, Vector3 pos)
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.AddAttachmentImage(newSprite, pos);
		}
	}

	public void RemoveAttachmentImage()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcRemoveAttachmentImage();
		}
	}

	[ClientRpc]
	public void RpcRemoveAttachmentImage()
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.RemoveAttachmentImage();
		}
	}

	[ClientRpc]
	public void RpcSayDialogueObject(string type, bool importantText)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnTalkText(this.objectReal, this.gc.nameDB.GetName(type, "Dialogue"), importantText);
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkhasParticleEffect
	{
		get
		{
			return this.hasParticleEffect;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hasParticleEffect, 1U);
		}
	}

	public bool NetworkonFire
	{
		get
		{
			return this.onFire;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.onFire, 2U);
		}
	}

	public string NetworkchestItem1
	{
		get
		{
			return this.chestItem1;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.chestItem1, 4U);
		}
	}

	public string NetworkchestItem2
	{
		get
		{
			return this.chestItem2;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.chestItem2, 8U);
		}
	}

	public string NetworkchestItem3
	{
		get
		{
			return this.chestItem3;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.chestItem3, 16U);
		}
	}

	protected static void InvokeRpcRpcDestroyLightReal(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyLightReal called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcDestroyLightReal();
	}

	protected static void InvokeRpcRpcPlayObjectSpriteEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayObjectSpriteEffect called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcPlayObjectSpriteEffect((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetObjectSprite(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetObjectSprite called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcSetObjectSprite(reader.ReadString());
	}

	protected static void InvokeRpcRpcAddAttachmentImage(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddAttachmentImage called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcAddAttachmentImage(reader.ReadString(), reader.ReadVector3());
	}

	protected static void InvokeRpcRpcRemoveAttachmentImage(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRemoveAttachmentImage called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcRemoveAttachmentImage();
	}

	protected static void InvokeRpcRpcSayDialogueObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSayDialogueObject called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcSayDialogueObject(reader.ReadString(), reader.ReadBoolean());
	}

	public void CallRpcDestroyLightReal()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyLightReal called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcDestroyLightReal);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyLightReal");
	}

	public void CallRpcPlayObjectSpriteEffect(int effectNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcPlayObjectSpriteEffect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcPlayObjectSpriteEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)effectNum);
		this.SendRPCInternal(networkWriter, 0, "RpcPlayObjectSpriteEffect");
	}

	public void CallRpcSetObjectSprite(string newSprite)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetObjectSprite called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcSetObjectSprite);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(newSprite);
		this.SendRPCInternal(networkWriter, 0, "RpcSetObjectSprite");
	}

	public void CallRpcAddAttachmentImage(string newSprite, Vector3 pos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddAttachmentImage called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcAddAttachmentImage);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(newSprite);
		networkWriter.Write(pos);
		this.SendRPCInternal(networkWriter, 0, "RpcAddAttachmentImage");
	}

	public void CallRpcRemoveAttachmentImage()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRemoveAttachmentImage called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcRemoveAttachmentImage);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcRemoveAttachmentImage");
	}

	public void CallRpcSayDialogueObject(string type, bool importantText)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSayDialogueObject called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcSayDialogueObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(type);
		networkWriter.Write(importantText);
		this.SendRPCInternal(networkWriter, 0, "RpcSayDialogueObject");
	}

	public override int GetNetworkChannel()
	{
		return 4;
	}

	static ObjectMultObject()
	{
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcDestroyLightReal, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcDestroyLightReal));
		ObjectMultObject.kRpcRpcPlayObjectSpriteEffect = -195793555;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcPlayObjectSpriteEffect, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcPlayObjectSpriteEffect));
		ObjectMultObject.kRpcRpcSetObjectSprite = -802674846;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcSetObjectSprite, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcSetObjectSprite));
		ObjectMultObject.kRpcRpcAddAttachmentImage = -1068629349;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcAddAttachmentImage, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcAddAttachmentImage));
		ObjectMultObject.kRpcRpcRemoveAttachmentImage = -1074443568;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcRemoveAttachmentImage, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcRemoveAttachmentImage));
		ObjectMultObject.kRpcRpcSayDialogueObject = 1973902334;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcSayDialogueObject, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcSayDialogueObject));
		NetworkCRC.RegisterBehaviour("ObjectMultObject", 4);
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		if (forceAll)
		{
			writer.Write(this.hasParticleEffect);
			writer.Write(this.onFire);
			writer.Write(this.chestItem1);
			writer.Write(this.chestItem2);
			writer.Write(this.chestItem3);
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
			writer.Write(this.hasParticleEffect);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.onFire);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.chestItem1);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.chestItem2);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.chestItem3);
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
			this.hasParticleEffect = reader.ReadBoolean();
			this.onFire = reader.ReadBoolean();
			this.chestItem1 = reader.ReadString();
			this.chestItem2 = reader.ReadString();
			this.chestItem3 = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.hasParticleEffect = reader.ReadBoolean();
		}
		if ((num & 2) != 0)
		{
			this.onFire = reader.ReadBoolean();
		}
		if ((num & 4) != 0)
		{
			this.chestItem1 = reader.ReadString();
		}
		if ((num & 8) != 0)
		{
			this.chestItem2 = reader.ReadString();
		}
		if ((num & 16) != 0)
		{
			this.chestItem3 = reader.ReadString();
		}
	}
}
