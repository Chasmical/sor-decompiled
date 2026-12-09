using System;
using System.Collections.Generic;
using NATTraversal;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Networking.Match;
using UnityEngine.Networking.NetworkSystem;

[HelpURL("http://grabblesgame.com/nat-traversal/docs/class_n_a_t_traversal_1_1_network_manager.html")]
public class ExampleNetworkManager : global::NATTraversal.NetworkManager
{
	public override void OnMatchList(bool success, string extendedInfo, List<MatchInfoSnapshot> matchList)
	{
		int count = matchList.Count;
		MatchInfoSnapshot matchInfoSnapshot = null;
		if (!success)
		{
			Debug.Log("Failed to retrieve match list");
			return;
		}
		if (count == 0)
		{
			Debug.Log("Match list is empty");
			return;
		}
		if (this.natHelper.guid != 0UL)
		{
			foreach (MatchInfoSnapshot matchInfoSnapshot2 in matchList)
			{
				string[] array = matchInfoSnapshot2.name.Split(new char[] { '|' });
				ulong num;
				ulong.TryParse(array[array.Length - 1], out num);
				if (num != this.natHelper.guid)
				{
					matchInfoSnapshot = matchInfoSnapshot2;
					break;
				}
				Debug.Log("Not joining old match");
			}
		}
		else
		{
			matchInfoSnapshot = matchList[0];
		}
		if (matchInfoSnapshot == null)
		{
			Debug.Log("Match list is empty");
			return;
		}
		Debug.Log("Found a match, joining");
		this.matchID = matchInfoSnapshot.networkId;
		this.StartClientAll(matchInfoSnapshot, null, string.Empty, 0, 0, false);
	}

	public new void OnMatchCreate(bool success, string extendedInfo, MatchInfo myMatchInfo)
	{
		base.OnMatchCreate(success, extendedInfo, myMatchInfo);
		Debug.Log("SUCCESS: " + success);
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(10f, 10f, 150f, 100f), "Host"))
		{
			if (this.matchMaker == null)
			{
				this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
			}
			Debug.Log("STARTHOSTALL");
			this.StartHostAll(this.matchName, 6U, true, string.Empty, 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchCreate));
		}
		if (GUI.Button(new Rect(10f, 110f, 150f, 100f), "Join"))
		{
			if (this.matchMaker == null)
			{
				this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
			}
			this.matchMaker.ListMatches(0, 10, string.Empty, true, 0, 0, new NetworkMatch.DataResponseDelegate<List<MatchInfoSnapshot>>(this.OnMatchList));
		}
		if (GUI.Button(new Rect(10f, 210f, 150f, 100f), "Disconnect"))
		{
			if (NetworkServer.active)
			{
				NetworkServer.SetAllClientsNotReady();
				this.StopHost();
			}
			else
			{
				this.StopClient();
			}
		}
		if (NetworkServer.active && GUI.Button(new Rect(10f, 310f, 150f, 100f), "Send To All"))
		{
			NetworkServer.SendToAll(global::MsgType.OtherTestMessage, new EmptyMessage());
		}
		GUI.Label(new Rect(10f, 410f, 300f, 30f), "Is connected to Facilitator: " + this.natHelper.isConnectedToFacilitator);
		if (NetworkClient.active && !NetworkServer.active)
		{
			if (this.directClient != null && this.directClient.isConnected)
			{
				GUI.Label(new Rect(10f, 450f, 300f, 30f), "Client connected directly");
			}
			else if (this.punchthroughClient != null && this.punchthroughClient.isConnected)
			{
				GUI.Label(new Rect(10f, 450f, 300f, 30f), "Client connected via punchthrough");
			}
			else if (this.relayClient != null && this.relayClient.isConnected)
			{
				GUI.Label(new Rect(10f, 450f, 300f, 30f), "Client connected via relay");
			}
		}
	}

	public override void OnDoneConnectingToFacilitator(ulong guid)
	{
		if (guid == 0UL)
		{
			Debug.Log("Failed to connect to Facilitator");
		}
		else
		{
			Debug.Log("Facilitator connected");
		}
	}

	private void OnTestMessage(NetworkMessage netMsg)
	{
		Debug.Log("Received test message");
	}

	public override void OnServerReady(NetworkConnection conn)
	{
		base.OnServerReady(conn);
	}

	public override void OnServerAddPlayer(NetworkConnection conn, short playerControllerId)
	{
		Debug.Log("on server add player: " + playerControllerId);
		base.OnServerAddPlayer(conn, playerControllerId);
	}

	public override void OnServerConnect(NetworkConnection conn)
	{
		base.OnServerConnect(conn);
		NetworkServer.RegisterHandler(global::MsgType.OtherTestMessage, new NetworkMessageDelegate(this.OnTestMessage));
	}

	public override void OnClientConnect(NetworkConnection conn)
	{
		base.OnClientConnect(conn);
		this.RegisterHandlerClient(global::MsgType.OtherTestMessage, new NetworkMessageDelegate(this.OnTestMessage));
	}
}
