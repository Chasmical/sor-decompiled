using System;
using System.Collections.Generic;
using Epic.OnlineServices.Lobby;
using Mirror;
using UnityEngine;

public class EOSLobbyExtra : EOSLobby
{
	public string lobbyName = "My Lobby";

	private bool showLobbyList;

	private bool showPlayerList;

	private List<LobbyDetails> foundLobbies = new List<LobbyDetails>();

	private List<Attribute> lobbyData = new List<Attribute>();

	private void OnEnable()
	{
		base.CreateLobbySucceeded += this.OnCreateLobbySuccess;
		base.JoinLobbySucceeded += this.OnJoinLobbySuccess;
		base.FindLobbiesSucceeded += this.OnFindLobbiesSuccess;
		base.LeaveLobbySucceeded += this.OnLeaveLobbySuccess;
	}

	private void OnDisable()
	{
		base.CreateLobbySucceeded -= this.OnCreateLobbySuccess;
		base.JoinLobbySucceeded -= this.OnJoinLobbySuccess;
		base.FindLobbiesSucceeded -= this.OnFindLobbiesSuccess;
		base.LeaveLobbySucceeded -= this.OnLeaveLobbySuccess;
	}

	private void OnCreateLobbySuccess(List<Attribute> attributes)
	{
		Debug.LogError("OnCreateLobbySuccess");
		this.lobbyData = attributes;
		this.showPlayerList = true;
		this.showLobbyList = false;
		base.GetComponent<NetworkManager>().StartHost();
	}

	private void OnJoinLobbySuccess(List<Attribute> attributes)
	{
		Debug.LogError("OnJoinLobbySuccess");
		this.lobbyData = attributes;
		this.showPlayerList = true;
		this.showLobbyList = false;
		Attribute attribute = attributes.Find((Attribute x) => x.Data != null && x.Data.Value.Key == "host_address");
		if (attribute.Data == null)
		{
			Debug.LogError("Host address not found in lobby attributes. Cannot connect to host.");
			return;
		}
		base.GetComponent<NetworkManager>().networkAddress = attribute.Data.Value.Value.AsUtf8;
		base.GetComponent<NetworkManagerUWP>().OnMatchJoinedEos();
	}

	private void OnFindLobbiesSuccess(List<LobbyDetails> lobbiesFound)
	{
		Debug.LogError("OnFindLobbiesSuccess");
		base.GetComponent<NetworkManagerUWP>().OnFoundLobbiesEos(lobbiesFound);
		this.foundLobbies = lobbiesFound;
		this.showPlayerList = false;
		this.showLobbyList = true;
	}

	private void OnLeaveLobbySuccess()
	{
		Debug.LogError("OnLeaveLobbySuccess");
		NetworkManager component = base.GetComponent<NetworkManager>();
		component.StopHost();
		component.StopClient();
	}

	private void OnGUI()
	{
	}

	private void DrawMenuButtons()
	{
		GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
		GUI.enabled = !base.ConnectedToLobby;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		string version = GameController.gameController.version;
		GUILayout.Button("Create Lobby", Array.Empty<GUILayoutOption>());
		this.lobbyName = GUILayout.TextField(this.lobbyName, 40, new GUILayoutOption[] { GUILayout.Width(200f) });
		GUILayout.EndHorizontal();
		if (GUILayout.Button("Find Lobbies", Array.Empty<GUILayoutOption>()))
		{
			this.FindLobbies(100U, null);
		}
		GUI.enabled = base.ConnectedToLobby;
		if (GUILayout.Button("Leave Lobby", Array.Empty<GUILayoutOption>()))
		{
			this.LeaveLobby();
		}
		GUI.enabled = true;
		GUILayout.EndVertical();
	}

	private void DrawLobbyList()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Lobby Name", new GUILayoutOption[] { GUILayout.Width(220f) });
		GUILayout.Label("Player Count", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		foreach (LobbyDetails lobbyDetails in this.foundLobbies)
		{
		}
	}

	private void DrawLobbyMenu()
	{
	}
}
