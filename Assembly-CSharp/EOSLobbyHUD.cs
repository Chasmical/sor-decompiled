using System;
using System.Collections.Generic;
using Epic.OnlineServices.Lobby;
using EpicTransport;
using Mirror;
using UnityEngine;

[RequireComponent(typeof(EOSLobby))]
public class EOSLobbyHUD : MonoBehaviour
{
	private EOSLobby _eosLobby;

	[Header("Network Manager")]
	public NetworkManager manager;

	[Header("Lobby Settings")]
	public string lobbyName = "My Lobby";

	private bool _showLobbyList;

	private bool _showPlayerList;

	private List<LobbyDetails> _foundLobbies = new List<LobbyDetails>();

	private List<Attribute> _lobbyData = new List<Attribute>();

	private const string LobbyNameKey = "LobbyName";

	private void Awake()
	{
		this._eosLobby = base.GetComponent<EOSLobby>();
	}

	private void OnEnable()
	{
		this._eosLobby.CreateLobbySucceeded += this.OnCreateLobbySuccess;
		this._eosLobby.JoinLobbySucceeded += this.OnJoinLobbySuccess;
		this._eosLobby.FindLobbiesSucceeded += this.OnFindLobbiesSuccess;
		this._eosLobby.LeaveLobbySucceeded += this.OnLeaveLobbySuccess;
	}

	private void OnDisable()
	{
		this._eosLobby.CreateLobbySucceeded -= this.OnCreateLobbySuccess;
		this._eosLobby.JoinLobbySucceeded -= this.OnJoinLobbySuccess;
		this._eosLobby.FindLobbiesSucceeded -= this.OnFindLobbiesSuccess;
		this._eosLobby.LeaveLobbySucceeded -= this.OnLeaveLobbySuccess;
	}

	private void OnCreateLobbySuccess(List<Attribute> attributes)
	{
		this._lobbyData = attributes;
		this._showPlayerList = true;
		this._showLobbyList = false;
		this.manager.StartHost();
	}

	private void OnJoinLobbySuccess(List<Attribute> attributes)
	{
		this._lobbyData = attributes;
		this._showPlayerList = true;
		this._showLobbyList = false;
		Attribute attribute = attributes.Find((Attribute x) => x.Data != null && x.Data.Value.Key == "host_address");
		if (attribute.Data == null)
		{
			Debug.LogError("Host address not found in lobby attributes. Cannot connect to host.");
			return;
		}
		this.manager.networkAddress = attribute.Data.Value.Value.AsUtf8;
		this.manager.StartClient();
	}

	private void OnFindLobbiesSuccess(List<LobbyDetails> lobbiesFound)
	{
		this._foundLobbies = lobbiesFound;
		this._showPlayerList = false;
		this._showLobbyList = true;
	}

	private void OnLeaveLobbySuccess()
	{
		this.manager.StopHost();
		this.manager.StopClient();
	}

	private void OnGUI()
	{
		if (!EOSSDKComponent.Initialized)
		{
			return;
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.DrawMenuButtons();
		GUILayout.BeginScrollView(Vector2.zero, new GUILayoutOption[] { GUILayout.MaxHeight(400f) });
		if (this._showLobbyList && !this._showPlayerList)
		{
			this.DrawLobbyList();
		}
		else if (!this._showLobbyList && this._showPlayerList && this._eosLobby.ConnectedToLobby)
		{
			this.DrawLobbyMenu();
		}
		GUILayout.EndScrollView();
		GUILayout.EndHorizontal();
	}

	private void DrawMenuButtons()
	{
		GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
		GUI.enabled = !this._eosLobby.ConnectedToLobby;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Create Lobby", Array.Empty<GUILayoutOption>()))
		{
			this._eosLobby.CreateLobby(4U, LobbyPermissionLevel.Publicadvertised, false, new AttributeData[]
			{
				new AttributeData
				{
					Key = "LobbyName",
					Value = this.lobbyName
				}
			});
		}
		this.lobbyName = GUILayout.TextField(this.lobbyName, 40, new GUILayoutOption[] { GUILayout.Width(200f) });
		GUILayout.EndHorizontal();
		if (GUILayout.Button("Find Lobbies", Array.Empty<GUILayoutOption>()))
		{
			this._eosLobby.FindLobbies(100U, null);
		}
		GUI.enabled = this._eosLobby.ConnectedToLobby;
		if (GUILayout.Button("Leave Lobby", Array.Empty<GUILayoutOption>()))
		{
			this._eosLobby.LeaveLobby();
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
		foreach (LobbyDetails lobbyDetails in this._foundLobbies)
		{
			Attribute? attribute = new Attribute?(default(Attribute));
			LobbyDetailsCopyAttributeByKeyOptions lobbyDetailsCopyAttributeByKeyOptions = new LobbyDetailsCopyAttributeByKeyOptions
			{
				AttrKey = "LobbyName"
			};
			lobbyDetails.CopyAttributeByKey(ref lobbyDetailsCopyAttributeByKeyOptions, out attribute);
			GUILayout.BeginHorizontal(new GUILayoutOption[]
			{
				GUILayout.Width(400f),
				GUILayout.MaxWidth(400f)
			});
			if (attribute != null && attribute.Value.Data != null)
			{
				AttributeData value = attribute.Value.Data.Value;
				GUILayout.Label((value.Value.AsUtf8.Length > 30) ? (value.Value.AsUtf8.ToString().Substring(0, 27).Trim() + "...") : value.Value.AsUtf8, new GUILayoutOption[] { GUILayout.Width(175f) });
				GUILayout.Space(75f);
			}
			LobbyDetailsGetMemberCountOptions lobbyDetailsGetMemberCountOptions = default(LobbyDetailsGetMemberCountOptions);
			GUILayout.Label(lobbyDetails.GetMemberCount(ref lobbyDetailsGetMemberCountOptions).ToString(), Array.Empty<GUILayoutOption>());
			GUILayout.Space(75f);
			if (GUILayout.Button("Join", new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
			{
				this._eosLobby.JoinLobby(lobbyDetails, new string[] { "LobbyName" }, false);
			}
			GUILayout.EndHorizontal();
		}
	}

	private void DrawLobbyMenu()
	{
		Attribute attribute = this._lobbyData.Find((Attribute x) => x.Data != null && x.Data.Value.Key == "LobbyName");
		if (attribute.Data == null)
		{
			return;
		}
		GUILayout.Label("Name: " + attribute.Data.Value.Value.AsUtf8, Array.Empty<GUILayoutOption>());
		LobbyDetailsGetMemberCountOptions lobbyDetailsGetMemberCountOptions = default(LobbyDetailsGetMemberCountOptions);
		uint memberCount = this._eosLobby.ConnectedLobbyDetails.GetMemberCount(ref lobbyDetailsGetMemberCountOptions);
		int num = 0;
		while ((long)num < (long)((ulong)memberCount))
		{
			GUILayout.Label("Player " + num.ToString(), Array.Empty<GUILayoutOption>());
			num++;
		}
	}
}
