using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Networking.Match;

public class NetworkManagerB : MonoBehaviour
{
	private GameController gc;

	public List<NetworkConnection> networkConnectionList = new List<NetworkConnection>();

	public List<short> playerControllerIDList = new List<short>();

	public List<Agent> agentList = new List<Agent>();

	public List<Agent> agentListSolid = new List<Agent>();

	public List<bool> colorsAvailable = new List<bool>();

	public List<string> nextCharacter = new List<string>();

	public List<string> currentCharacter = new List<string>();

	public List<bool> nextCharacterSuperSpecial = new List<bool>();

	public List<float> timeSinceLastPing = new List<float>();

	public List<bool> verifiedList = new List<bool>();

	public List<string> disconnectingIDs = new List<string>();

	public List<string> dontDisconnectIDs = new List<string>();

	public bool matchCreated;

	public bool usingNATTraversal;

	public string savedMatchName;

	public string savedHostPlayerName;

	public string savedMatchPassword;

	public int savedMatchSize;

	public ulong myLobby;

	public bool checkedFacilitator;

	public bool canAddPlayer;

	public bool waitingForClientsToExitLevel;

	public bool clientVerified;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void StopHostingExtra()
	{
		this.gc.networkManagerExtra.StopHostingExtra();
	}

	public void StopClientingExtra()
	{
		this.gc.networkManagerExtra.StopClientingExtra();
	}

	public void DestroyNetworkManager(bool managerIsHost)
	{
		this.gc.networkManagerExtra.DestroyNetworkManager(managerIsHost);
	}

	public int FindNumPlayers()
	{
		return this.gc.networkManagerExtra.FindNumPlayers();
	}

	public void StartHost()
	{
		this.gc.networkManagerExtra.StartHost();
	}

	public void StartClient()
	{
		this.gc.networkManagerExtra.StartClient();
	}

	public void StopHost()
	{
		this.gc.networkManagerExtra.StopHost();
	}

	public void StopClient()
	{
		this.gc.networkManagerExtra.StopClient();
	}

	public void JoinMatch(MatchInfoSnapshot match, string xID)
	{
		this.gc.networkManagerExtra.JoinMatch(match, xID);
	}

	public void JoinMatchSteam(ulong matchSteam, string xID)
	{
		this.gc.networkManagerExtra.JoinMatchSteam(matchSteam, xID);
	}

	public void SetMatchHost(string newHost, int port, bool https)
	{
		this.gc.networkManagerExtra.SetMatchHost(newHost, port, https);
	}

	public bool IsClientConnected()
	{
		return this.gc.networkManagerExtra.IsClientConnected();
	}

	public void ListMatches()
	{
		this.gc.networkManagerExtra.ListMatches();
	}

	public void CreateMatch(string matchName, string hostName, int matchSize, string matchPassword)
	{
		this.gc.networkManagerExtra.CreateMatch(matchName, hostName, matchSize, matchPassword);
	}

	public void CreateMatchSteam(string matchName, string hostPlayerName, int matchSize, string matchPassword)
	{
		this.gc.networkManagerExtra.CreateMatchSteam(matchName, hostPlayerName, matchSize, matchPassword);
	}

	public void DisconnectReal(int i)
	{
		this.gc.networkManagerExtra.DisconnectReal(i);
	}

	public void DisconnectEveryone()
	{
		this.gc.networkManagerExtra.DisconnectEveryone();
	}

	public void WaitForClientsToExitLevel()
	{
		this.gc.networkManagerExtra.WaitForClientsToExitLevel();
	}

	public void StartNewLevel()
	{
		this.gc.networkManagerExtra.StartNewLevel();
	}

	public void AddPlayersNewLevel()
	{
		this.gc.networkManagerExtra.AddPlayersNewLevel();
	}
}
