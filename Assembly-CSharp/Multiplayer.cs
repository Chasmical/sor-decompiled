using System;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;

public class Multiplayer : NetworkBehaviour
{
	private GameController gc;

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
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteString(myMessage);
		base.SendCommandInternal("System.Void Multiplayer::CmdSendChatMessage(System.String)", -1487857346, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[Command]
	private void CmdAttack()
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		base.SendCommandInternal("System.Void Multiplayer::CmdAttack()", -1974177565, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[Command]
	private void CmdSpecialAbility()
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		base.SendCommandInternal("System.Void Multiplayer::CmdSpecialAbility()", 1754465344, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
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

	public override bool Weaved()
	{
		return true;
	}

	protected void UserCode_CmdSendChatMessage__String(string myMessage)
	{
		float value = this.gc.chatLog.scrollBar.value;
		this.gc.chatLog.AddChatlogText(myMessage, true);
	}

	protected static void InvokeUserCode_CmdSendChatMessage__String(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSendChatMessage called on client.");
			return;
		}
		((Multiplayer)obj).UserCode_CmdSendChatMessage__String(reader.ReadString());
	}

	protected void UserCode_CmdAttack()
	{
	}

	protected static void InvokeUserCode_CmdAttack(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAttack called on client.");
			return;
		}
		((Multiplayer)obj).UserCode_CmdAttack();
	}

	protected void UserCode_CmdSpecialAbility()
	{
	}

	protected static void InvokeUserCode_CmdSpecialAbility(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpecialAbility called on client.");
			return;
		}
		((Multiplayer)obj).UserCode_CmdSpecialAbility();
	}

	static Multiplayer()
	{
		RemoteProcedureCalls.RegisterCommand(typeof(Multiplayer), "System.Void Multiplayer::CmdSendChatMessage(System.String)", new RemoteCallDelegate(Multiplayer.InvokeUserCode_CmdSendChatMessage__String), true);
		RemoteProcedureCalls.RegisterCommand(typeof(Multiplayer), "System.Void Multiplayer::CmdAttack()", new RemoteCallDelegate(Multiplayer.InvokeUserCode_CmdAttack), true);
		RemoteProcedureCalls.RegisterCommand(typeof(Multiplayer), "System.Void Multiplayer::CmdSpecialAbility()", new RemoteCallDelegate(Multiplayer.InvokeUserCode_CmdSpecialAbility), true);
	}
}
