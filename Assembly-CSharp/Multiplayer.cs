using System;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 0, sendInterval = 0.1f)]
public class Multiplayer : NetworkBehaviour
{
	private GameController gc;

	private static int kCmdCmdSendChatMessage = -403886835;

	private static int kCmdCmdAttack;

	private static int kCmdCmdSpecialAbility;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void StartHost()
	{
		NetworkManager.singleton.StartHost();
	}

	public void StartClient()
	{
		NetworkManager.singleton.StartClient();
	}

	[Command]
	public void CmdSendChatMessage(string myMessage)
	{
		float value = this.gc.chatLog.scrollBar.value;
		this.gc.chatLog.AddChatlogText(myMessage, true);
	}

	[Command]
	private void CmdAttack()
	{
	}

	[Command]
	private void CmdSpecialAbility()
	{
	}

	private void Interact()
	{
	}

	private void SpawnBullet()
	{
	}

	private void SpawnItem()
	{
	}

	private void SpawnObjectReal()
	{
	}

	private void SpawnAgent()
	{
	}

	private void SpawnExplosion()
	{
	}

	private void SpawnFire()
	{
	}

	private void SpawnGas()
	{
	}

	private void Update()
	{
	}

	private void UNetVersion()
	{
	}

	protected static void InvokeCmdCmdSendChatMessage(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSendChatMessage called on client.");
			return;
		}
		((Multiplayer)obj).CmdSendChatMessage(reader.ReadString());
	}

	protected static void InvokeCmdCmdAttack(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAttack called on client.");
			return;
		}
		((Multiplayer)obj).CmdAttack();
	}

	protected static void InvokeCmdCmdSpecialAbility(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpecialAbility called on client.");
			return;
		}
		((Multiplayer)obj).CmdSpecialAbility();
	}

	public void CallCmdSendChatMessage(string myMessage)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSendChatMessage called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSendChatMessage(myMessage);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)Multiplayer.kCmdCmdSendChatMessage);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myMessage);
		base.SendCommandInternal(networkWriter, 0, "CmdSendChatMessage");
	}

	public void CallCmdAttack()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAttack called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAttack();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)Multiplayer.kCmdCmdAttack);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdAttack");
	}

	public void CallCmdSpecialAbility()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpecialAbility called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpecialAbility();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)Multiplayer.kCmdCmdSpecialAbility);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdSpecialAbility");
	}

	static Multiplayer()
	{
		NetworkBehaviour.RegisterCommandDelegate(typeof(Multiplayer), Multiplayer.kCmdCmdSendChatMessage, new NetworkBehaviour.CmdDelegate(Multiplayer.InvokeCmdCmdSendChatMessage));
		Multiplayer.kCmdCmdAttack = -1654373534;
		NetworkBehaviour.RegisterCommandDelegate(typeof(Multiplayer), Multiplayer.kCmdCmdAttack, new NetworkBehaviour.CmdDelegate(Multiplayer.InvokeCmdCmdAttack));
		Multiplayer.kCmdCmdSpecialAbility = 1615205707;
		NetworkBehaviour.RegisterCommandDelegate(typeof(Multiplayer), Multiplayer.kCmdCmdSpecialAbility, new NetworkBehaviour.CmdDelegate(Multiplayer.InvokeCmdCmdSpecialAbility));
		NetworkCRC.RegisterBehaviour("Multiplayer", 0);
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag;
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
	}

	public override void PreStartClient()
	{
	}
}
