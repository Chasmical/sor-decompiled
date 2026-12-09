using System;
using System.Collections;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Networking.Match;
using UnityEngine.Networking.Types;

public class NetworkManagerUWP : NetworkManager
{
	public static NetworkManagerUWP networkManagerUWP;

	public NetworkManagerB nmB;

	private GameController gc;

	public int playerNum;

	public int currentNum;

	protected Callback<LobbyCreated_t> Callback_lobbyCreated;

	protected Callback<LobbyMatchList_t> Callback_lobbyList;

	protected Callback<LobbyEnter_t> Callback_lobbyEnter;

	protected Callback<LobbyDataUpdate_t> Callback_lobbyInfo;

	private ulong current_lobbyID;

	private List<ulong> lobbyIDS;

	public List<Coroutine> myCoroutineList = new List<Coroutine>();

	public List<string> myCoroutineNames = new List<string>();

	public bool isServerTest;

	public float timeInLevel;

	public bool awoken;

	private bool addingPlayersNewLevel;

	private bool dontNeedVerification;

	private List<NetworkConnection> replacedDisconnects = new List<NetworkConnection>();

	private List<NetworkConnection> replacementConnections = new List<NetworkConnection>();

	private List<MatchInfoSnapshot> matchList = new List<MatchInfoSnapshot>();

	public MatchInfo currentCreatedMatchInfo;

	public int createMatchAttempt;

	private List<ulong> matchesSteam = new List<ulong>();

	public override void OnServerConnect(NetworkConnection conn)
	{
		base.OnServerConnect(conn);
		Debug.Log("*** SERVER CONNECTED ***");
	}

	public override void OnClientConnect(NetworkConnection conn)
	{
		base.OnClientConnect(conn);
		Debug.Log("ONCLIENTCONNECT " + ((conn != null) ? conn.ToString() : null));
		this.nmB.checkedFacilitator = true;
		Coroutine coroutine = base.StartCoroutine(this.CheckIfClientConnected());
		this.myCoroutineList.Add(coroutine);
		this.myCoroutineNames.Add("CheckIfClientConnected1");
	}

	public void RealAwake()
	{
		this.gc = GameObject.Find("GameController").GetComponent<GameController>();
		this.nmB = base.GetComponent<NetworkManagerB>();
		base.connectionConfig.MaxSentMessageQueueSize = 256;
		base.connectionConfig.NetworkDropThreshold = 20;
		base.connectionConfig.PacketSize = 1400;
		this.currentCreatedMatchInfo = null;
		this.gc.sessionDataBig.usingSteam = true;
		if (this.gc.freeVersion || this.gc.demoMode || this.gc.debugMode || this.gc.consoleVersion || this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
		{
			this.gc.sessionDataBig.usingSteam = false;
		}
		if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUWP && !this.gc.usingGDK && this.gc.steamGog.Initialized())
		{
			if (this.gc.usingGog)
			{
				Debug.Log("Galaxy Initialized");
			}
			else
			{
				Debug.Log("Steam Initialized");
			}
		}
		this.nmB.usingNATTraversal = true;
		if (!this.nmB.usingNATTraversal && !this.gc.consoleVersion && this.matchMaker == null && !this.gc.debugMode)
		{
			this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
		}
		bool flag = false;
		Debug.Log("NetworkManager: Awake (First)");
		if (!this.gc.debugMode && !this.gc.usingUWP && !this.gc.usingGDK && !this.gc.usingUNetMatchmaking)
		{
			base.GetComponent<NetworkManagerHUD>().showGUI = false;
		}
		if (!this.gc.multiplayerMode && (this.gc.sessionData.gotData || this.gc.debugMode || this.gc.sessionDataBig.startedGame))
		{
			Debug.Log("NetworkManager Destroy");
			flag = true;
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		if (NetworkManagerUWP.networkManagerUWP == null)
		{
			Debug.Log("NetworkManagerUWP Awake (Second)");
			NetworkManagerUWP.networkManagerUWP = this;
			this.gc.networkManagerUWP = this;
			this.nmB.colorsAvailable.Clear();
			this.nmB.agentListSolid.Clear();
			this.nmB.verifiedList.Clear();
			for (int i = 0; i < 4; i++)
			{
				this.nmB.colorsAvailable.Add(true);
				this.nmB.networkConnectionList.Add(null);
				this.nmB.agentListSolid.Add(null);
				this.nmB.verifiedList.Add(false);
				this.nmB.playerControllerIDList.Add(-1);
				this.nmB.timeSinceLastPing.Add(-1f);
				this.nmB.nextCharacter.Add("");
				this.nmB.currentCharacter.Add("");
				this.nmB.nextCharacterSuperSpecial.Add(false);
			}
			this.nmB.nextCharacter[0] = "";
			this.nmB.currentCharacter[0] = "";
			this.nmB.nextCharacterSuperSpecial[0] = false;
		}
		else if (NetworkManagerUWP.networkManagerUWP != this)
		{
			Debug.Log("NetworkManager Destroy");
			flag = true;
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		this.awoken = true;
		if (!flag)
		{
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.InitializeMultiplayer();
				return;
			}
			if (this.gc.sessionDataBig.usingSteam)
			{
				this.lobbyIDS = new List<ulong>();
			}
		}
	}

	public IEnumerator CheckIfClientConnected()
	{
		bool previousConnected = false;
		float myTimer = 0f;
		for (;;)
		{
			if (!this.gc.serverPlayer && this.client != null)
			{
				if (this.client.isConnected && !previousConnected)
				{
					Debug.Log("(Check) Client Connected");
					previousConnected = true;
					myTimer = 0f;
				}
				else if (!this.client.isConnected)
				{
					if (myTimer > 10f)
					{
						Debug.Log("(Check) Client Left");
						this.MyClientDisconnect();
					}
					else if (previousConnected)
					{
						Debug.LogError("(Check) Client Disconnected");
						previousConnected = false;
						myTimer += Time.deltaTime;
						if (Time.deltaTime == 0f)
						{
							myTimer += 0.01666f;
						}
					}
					else if (myTimer > 0f)
					{
						myTimer += Time.deltaTime;
						if (Time.deltaTime == 0f)
						{
							myTimer += 0.01666f;
						}
					}
				}
			}
			yield return null;
		}
		yield break;
	}

	public void StartNewLevel()
	{
		Debug.Log("NetworkManager: StartNewLevel");
		this.gc = GameController.gameController;
		this.nmB = base.GetComponent<NetworkManagerB>();
		this.playerNum = 0;
		this.currentNum = 0;
		this.nmB.waitingForClientsToExitLevel = false;
		this.nmB.agentList.Clear();
		for (int i = 0; i < this.nmB.timeSinceLastPing.Count; i++)
		{
			this.nmB.timeSinceLastPing[i] = 0f;
		}
		Debug.Log("Coroutines Running: " + this.myCoroutineList.Count.ToString() + " - " + this.myCoroutineNames.Count.ToString());
		try
		{
			for (int j = 0; j < this.myCoroutineNames.Count; j++)
			{
				if (this.myCoroutineList[j] != null)
				{
					Debug.Log(this.myCoroutineNames[j]);
				}
			}
		}
		catch
		{
			Debug.Log("Couldn't print all Coroutines");
		}
		for (int k = 0; k < this.myCoroutineList.Count; k++)
		{
			try
			{
				base.StopCoroutine(this.myCoroutineList[k]);
			}
			catch
			{
			}
		}
		this.myCoroutineList.Clear();
		this.myCoroutineNames.Clear();
		this.nmB.disconnectingIDs.Clear();
		this.nmB.dontDisconnectIDs.Clear();
	}

	public void AddPlayersNewLevel()
	{
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			NetworkConnection networkConnection = this.nmB.networkConnectionList[i];
			this.addingPlayersNewLevel = true;
			this.dontNeedVerification = true;
			this.OnServerAddPlayer(networkConnection, 0);
		}
	}

	public override void OnServerAddPlayer(NetworkConnection conn, short playerControllerId)
	{
		Debug.Log("OnServerAddPlayer: " + ((conn != null) ? conn.ToString() : null) + " - " + playerControllerId.ToString());
		bool flag = true;
		if (this.dontNeedVerification)
		{
			flag = false;
		}
		this.dontNeedVerification = false;
		this.gc = GameController.gameController;
		if (this.playerNum == 0 && this.gc.menuGUI.startingGame)
		{
			Coroutine coroutine = base.StartCoroutine(this.OnServerAddPlayer2(conn, playerControllerId, flag));
			if (coroutine != null)
			{
				this.myCoroutineList.Add(coroutine);
				this.myCoroutineNames.Add("OnServerAddPlayer2");
				return;
			}
		}
		else
		{
			Coroutine coroutine = base.StartCoroutine(this.OnServerAddPlayer3(conn, playerControllerId, flag));
			if (coroutine != null)
			{
				this.myCoroutineList.Add(coroutine);
				this.myCoroutineNames.Add("OnServerAddPlayer3");
			}
		}
	}

	private IEnumerator OnServerAddPlayer2(NetworkConnection conn, short playerControllerId, bool verifyPlayer)
	{
		Debug.Log("OnServerAddPlayer2: " + ((conn != null) ? conn.ToString() : null) + " - " + playerControllerId.ToString());
		while (!this.nmB.canAddPlayer)
		{
			yield return null;
		}
		this.nmB.canAddPlayer = false;
		this.OnServerAddPlayer2_2(conn, playerControllerId, verifyPlayer);
		yield break;
	}

	public void OnServerAddPlayer2_2(NetworkConnection conn, short playerControllerId, bool verifyPlayer)
	{
		Coroutine coroutine = base.StartCoroutine(this.OnServerAddPlayer3(conn, playerControllerId, verifyPlayer));
		this.myCoroutineList.Add(coroutine);
		this.myCoroutineNames.Add("OnServerAddPlayer3");
	}

	private IEnumerator OnServerAddPlayer3(NetworkConnection conn, short playerControllerId, bool verifyPlayer)
	{
		Debug.Log("OnServerAddPlayer3: " + ((conn != null) ? conn.ToString() : null) + " - " + playerControllerId.ToString());
		Debug.Log("ADDED PLAYER");
		Debug.Log(string.Concat(new string[]
		{
			this.playerNum.ToString(),
			" - ",
			playerControllerId.ToString(),
			" - ",
			(conn != null) ? conn.ToString() : null
		}));
		Debug.Log("networkConnectionList: - " + this.nmB.networkConnectionList.Count.ToString());
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			string text = "conn: ";
			NetworkConnection networkConnection = this.nmB.networkConnectionList[i];
			Debug.Log(text + ((networkConnection != null) ? networkConnection.ToString() : null));
		}
		bool flag = false;
		for (int j = 0; j < this.nmB.networkConnectionList.Count; j++)
		{
			if (conn == this.nmB.networkConnectionList[j])
			{
				this.playerNum = j;
				if (j != 0)
				{
					this.playerNum = j + 2;
				}
				Debug.Log("PLAYER NUM CHOSEN: " + this.playerNum.ToString());
				flag = true;
				break;
			}
		}
		this.gc.serverPlayer = true;
		this.isServerTest = true;
		if (this.playerNum == 0 && conn.hostId != -1)
		{
			Debug.LogError("CLIENT JOINED AT THE WRONG TIME");
			while (this.currentNum == 0)
			{
				yield return null;
			}
			yield return null;
			Debug.LogError("FIXING CLIENT");
			flag = false;
			for (int k = 0; k < this.nmB.networkConnectionList.Count; k++)
			{
				if (conn == this.nmB.networkConnectionList[k])
				{
					this.playerNum = k;
					if (k != 0)
					{
						this.playerNum = k + 2;
					}
					Debug.Log("PLAYER NUM CHOSEN: " + this.playerNum.ToString());
					flag = true;
					break;
				}
			}
		}
		if (this.playerNum == 0)
		{
			GameObject player = null;
			bool flag2 = false;
			if (this.nmB.agentListSolid[0] != null)
			{
				player = this.nmB.agentListSolid[0].gameObject;
				Agent component = player.GetComponent<Agent>();
				flag2 = true;
				component.transform.position = new Vector3(7f, 1f, 0f);
				player.SetActive(true);
				component.RecycleAwake();
				component.RecycleStart();
				component.tr.eulerAngles = new Vector3(0f, 0f, 270f);
			}
			else
			{
				player = global::UnityEngine.Object.Instantiate<GameObject>(base.playerPrefab, new Vector3(7f, 1f, 0f), Quaternion.Euler(0f, 0f, 270f));
			}
			this.gc.CreateMultPlayerAgent(player, 1);
			Agent myAgent = player.GetComponent<Agent>();
			myAgent.dirtyObject = true;
			this.playerNum += 3;
			myAgent.playerColor = 1;
			this.nmB.colorsAvailable[0] = false;
			string text2 = "IsPlayer (Host): ";
			Agent agent = myAgent;
			Debug.Log(text2 + ((agent != null) ? agent.ToString() : null) + " - " + myAgent.isPlayer.ToString());
			myAgent.agentName = this.nmB.nextCharacter[0];
			myAgent.agentRealName = this.gc.nameDB.GetName(myAgent.agentName, "Agent");
			myAgent.canHaveSuperSpecialAbility = this.nmB.nextCharacterSuperSpecial[0];
			myAgent.GetComponent<ObjectMultAgent>().hostPlayer = true;
			this.currentNum++;
			this.nmB.networkConnectionList[0] = conn;
			this.nmB.playerControllerIDList[0] = playerControllerId;
			this.nmB.agentList.Add(myAgent);
			this.nmB.agentListSolid[0] = myAgent;
			this.nmB.verifiedList[0] = true;
			if (!flag2)
			{
				NetworkServer.AddPlayerForConnection(conn, player, playerControllerId);
			}
			else
			{
				myAgent.objectMultAgent.OnStartLocalPlayer();
				myAgent.objectMultAgent.CallRpcDoOnStartHost();
			}
			if (!myAgent.startedLocalPlayer && !flag2)
			{
				if (this.addingPlayersNewLevel)
				{
					this.addingPlayersNewLevel = false;
				}
				else
				{
					Debug.LogError("DIDN'T START LOCALPLAYER PROPERLY 2");
				}
				yield return null;
				yield return new WaitForSeconds(1f);
				while (!myAgent.startedLocalPlayer)
				{
					NetworkServer.AddPlayerForConnection(conn, player, playerControllerId);
					yield return null;
					yield return new WaitForSeconds(1f);
				}
			}
			this.gc.findFloorName();
			bool usingUNetMatchmaking = this.gc.usingUNetMatchmaking;
			if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion)
			{
				this.SetLobbyData("levelName", this.gc.floorNameNum);
				if (this.gc.challenges.Count > 0)
				{
					this.SetLobbyData("mutator1", this.gc.challenges[0]);
				}
				else
				{
					this.SetLobbyData("mutator1", "");
				}
				if (this.gc.challenges.Count > 1)
				{
					this.SetLobbyData("mutator2", this.gc.challenges[1]);
				}
				else
				{
					this.SetLobbyData("mutator2", "");
				}
				if (this.gc.challenges.Count > 2)
				{
					this.SetLobbyData("mutator3", this.gc.challenges[2]);
				}
				else
				{
					this.SetLobbyData("mutator3", "");
				}
			}
			player = null;
			myAgent = null;
		}
		else if (this.gc.multiplayerMode)
		{
			this.OnServerAddPlayer3_2(conn, playerControllerId, flag, this.playerNum, verifyPlayer);
		}
		yield break;
	}

	public void OnServerAddPlayer3_2(NetworkConnection conn, short playerControllerId, bool foundPreviousConnection, int myPlayerNum, bool verifyPlayer)
	{
		Coroutine coroutine = base.StartCoroutine(this.WaitUntilLoadComplete(conn, playerControllerId, foundPreviousConnection, this.playerNum, verifyPlayer));
		this.myCoroutineList.Add(coroutine);
		this.myCoroutineNames.Add("WaitUntilLoadComplete");
	}

	private IEnumerator WaitUntilLoadComplete(NetworkConnection conn, short playerControllerId, bool foundPreviousConnection, int myPlayerNum, bool verifyPlayer)
	{
		string[] array = new string[8];
		array[0] = "Network WaitUntilLoadComplete: ";
		int num = 1;
		NetworkConnection networkConnection = conn;
		array[num] = ((networkConnection != null) ? networkConnection.ToString() : null);
		array[2] = " - ";
		array[3] = playerControllerId.ToString();
		array[4] = " - ";
		array[5] = foundPreviousConnection.ToString();
		array[6] = " - ";
		array[7] = myPlayerNum.ToString();
		Debug.Log(string.Concat(array));
		while (!this.gc.loadCompleteEarly || this.gc.playerAgent == null)
		{
			yield return null;
		}
		while (!this.gc.playerAgent.didStartReal || !this.gc.playerAgent.startedLocalPlayer)
		{
			yield return null;
		}
		Vector3 startingPosition = new Vector3(7f, 1f, 0f);
		if (this.gc.streamingWorld)
		{
			startingPosition = new Vector3(this.gc.playerAgent.tr.position.x + 1f, this.gc.playerAgent.tr.position.y, 0f);
		}
		if (this.gc.staticChunk == "")
		{
			if (this.gc.levelType == "HomeBase")
			{
				if (myPlayerNum == 3)
				{
					startingPosition = new Vector3(52.52f, 51.52f, 0f);
				}
				else if (myPlayerNum == 4)
				{
					startingPosition = new Vector3(51.52f, 52.52f, 0f);
				}
				else if (myPlayerNum >= 5)
				{
					startingPosition = new Vector3(52.52f, 52.52f, 0f);
				}
			}
			else
			{
				bool startingPointFound = false;
				while (!startingPointFound)
				{
					if (this.gc.startingPoint == null)
					{
						yield return null;
					}
					else
					{
						startingPosition = new Vector3(this.gc.startingPoint.tr.position.x + 0.8f * (float)(myPlayerNum - 2), this.gc.startingPoint.tr.position.y + 1.28f, 0f);
						startingPointFound = true;
					}
				}
			}
		}
		for (int i = 0; i < this.replacedDisconnects.Count; i++)
		{
			if (this.replacedDisconnects[i] == conn)
			{
				string text = "Replace with Punchthrough in WaitUntilLoadComplete: ";
				NetworkConnection networkConnection2 = conn;
				string text2 = ((networkConnection2 != null) ? networkConnection2.ToString() : null);
				string text3 = " - ";
				NetworkConnection networkConnection3 = this.replacementConnections[i];
				Debug.Log(text + text2 + text3 + ((networkConnection3 != null) ? networkConnection3.ToString() : null));
				conn = this.replacementConnections[i];
				this.replacedDisconnects.Remove(this.replacedDisconnects[i]);
				this.replacementConnections.Remove(this.replacementConnections[i]);
				break;
			}
		}
		string[] array2 = new string[8];
		array2[0] = "Network WaitUntilLoadComplete2: ";
		int num2 = 1;
		NetworkConnection networkConnection4 = conn;
		array2[num2] = ((networkConnection4 != null) ? networkConnection4.ToString() : null);
		array2[2] = " - ";
		array2[3] = playerControllerId.ToString();
		array2[4] = " - ";
		array2[5] = foundPreviousConnection.ToString();
		array2[6] = " - ";
		array2[7] = myPlayerNum.ToString();
		Debug.Log(string.Concat(array2));
		if (conn != null)
		{
			string agentType = "";
			bool startingPointFound = false;
			if (foundPreviousConnection && this.nmB.nextCharacter[myPlayerNum - 2] != "" && this.nmB.nextCharacter[myPlayerNum - 2] != null)
			{
				agentType = this.nmB.nextCharacter[myPlayerNum - 2];
				startingPointFound = this.nmB.nextCharacterSuperSpecial[myPlayerNum - 2];
			}
			else
			{
				agentType = "";
				if (this.currentNum == 2)
				{
					agentType = "";
				}
				else if (this.currentNum == 3)
				{
					agentType = "";
				}
			}
			if (this.currentNum < 4)
			{
				this.currentNum++;
			}
			int myPlayerColor = 0;
			if (foundPreviousConnection)
			{
				myPlayerColor = myPlayerNum - 1;
			}
			else
			{
				bool flag = false;
				for (int j = 0; j < this.nmB.colorsAvailable.Count; j++)
				{
					if (this.nmB.colorsAvailable[j])
					{
						myPlayerColor = j + 1;
						this.nmB.colorsAvailable[j] = false;
						this.nmB.networkConnectionList[j] = conn;
						string text4 = "Player ";
						string text5 = j.ToString();
						string text6 = " = ";
						NetworkConnection networkConnection5 = conn;
						Debug.Log(text4 + text5 + text6 + ((networkConnection5 != null) ? networkConnection5.ToString() : null));
						this.nmB.playerControllerIDList[j] = playerControllerId;
						this.nmB.timeSinceLastPing[j] = -1f;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					List<int> list = new List<int>();
					for (int k = 0; k < this.gc.playerAgentList.Count; k++)
					{
						list.Add(this.gc.playerAgentList[k].playerColor);
					}
					int num3 = 0;
					if (!list.Contains(2))
					{
						num3 = 2;
					}
					else if (!list.Contains(3))
					{
						num3 = 3;
					}
					else if (!list.Contains(4))
					{
						num3 = 4;
					}
					if (num3 != 0)
					{
						myPlayerColor = num3;
						this.nmB.colorsAvailable[num3 - 1] = false;
						this.nmB.networkConnectionList[num3 - 1] = conn;
						string text7 = "Player ";
						string text8 = (num3 - 1).ToString();
						string text9 = " = ";
						NetworkConnection networkConnection6 = conn;
						Debug.Log(text7 + text8 + text9 + ((networkConnection6 != null) ? networkConnection6.ToString() : null));
						this.nmB.playerControllerIDList[num3 - 1] = playerControllerId;
						this.nmB.timeSinceLastPing[num3 - 1] = -1f;
					}
				}
			}
			if (this.gc.levelType != "HomeBase" && !this.gc.debugMode && !this.gc.streamingWorld)
			{
				bool startingPointFound2 = false;
				while (!startingPointFound2)
				{
					if (this.gc.startingPoint == null)
					{
						yield return null;
					}
					else
					{
						startingPosition = new Vector3(this.gc.startingPoint.tr.position.x + 0.8f * (float)(myPlayerColor - 1), this.gc.startingPoint.tr.position.y + 1.28f, 0f);
						startingPointFound2 = true;
					}
				}
			}
			bool flag2 = false;
			if (this.nmB.agentListSolid[myPlayerColor - 1] != null)
			{
				flag2 = true;
			}
			Agent agent = this.gc.spawnerMain.SpawnAgent(startingPosition, agentType, myPlayerColor, startingPointFound);
			this.gc.AddMultPlayerDetails(agent.gameObject, agent.playerColor + 1);
			string[] array3 = new string[8];
			array3[0] = "IsPlayer (Client): ";
			int num4 = 1;
			Agent agent2 = agent;
			array3[num4] = ((agent2 != null) ? agent2.ToString() : null);
			array3[2] = " - ";
			array3[3] = agent.isPlayer.ToString();
			array3[4] = " - ";
			array3[5] = myPlayerColor.ToString();
			array3[6] = " - ";
			array3[7] = agent.UID.ToString();
			Debug.Log(string.Concat(array3));
			this.nmB.agentList.Add(agent);
			this.nmB.agentListSolid[myPlayerColor - 1] = agent;
			Relationships component = agent.GetComponent<Relationships>();
			for (int l = 0; l < this.gc.playerAgentList.Count; l++)
			{
				Agent agent3 = this.gc.playerAgentList[l];
				if (agent != agent3)
				{
					component.SetupRelationshipOriginal(agent3);
					agent3.relationships.SetupRelationshipOriginal(agent);
				}
			}
			agent.GetComponent<ObjectMultExtra>();
			agent.GetComponent<ObjectMultExtraVars>();
			ObjectMultAgent component2 = agent.GetComponent<ObjectMultAgent>();
			component2.NetworkrandomSeedLetter = this.gc.loadLevel.randomSeedLetter;
			component2.NetworkrandomSeedNum = this.gc.loadLevel.randomSeedNum;
			component2.clientDifficulty = this.gc.loadLevel.clientDifficulty;
			component2.curLevel = this.gc.sessionDataBig.curLevel;
			Debug.Log("CURLEVEL TO CLIENT_5: " + this.gc.sessionDataBig.curLevel.ToString());
			component2.curLevelEndless = this.gc.sessionDataBig.curLevelEndless;
			component2.levelFeeling = component2.convertLevelFeelingToInt(this.gc.levelFeeling);
			component2.hasTracks = this.gc.loadLevel.hasTracks;
			component2.levelType = component2.convertLevelTypeToInt(this.gc.levelType);
			component2.NetworkserverVersion = this.gc.version;
			if (this.gc.customCampaign)
			{
				if (this.gc.usingUNetMatchmaking)
				{
					ObjectMultAgent objectMultAgent = component2;
					objectMultAgent.NetworkserverVersion = string.Concat(new string[]
					{
						objectMultAgent.serverVersion,
						"#Cmp#",
						this.gc.loadLevel.customCampaign.campaignName,
						"#",
						this.gc.loadLevel.customCampaign.versionNum.ToString()
					});
				}
				else
				{
					ObjectMultAgent objectMultAgent = component2;
					objectMultAgent.NetworkserverVersion = string.Concat(new string[]
					{
						objectMultAgent.serverVersion,
						"^Cmp^",
						this.gc.loadLevel.customCampaign.campaignName,
						"^",
						this.gc.loadLevel.customCampaign.versionNum.ToString()
					});
				}
			}
			else if (this.gc.sessionDataBig.useCustomLevelChunks)
			{
				if (this.gc.usingUNetMatchmaking)
				{
					ObjectMultAgent objectMultAgent2 = component2;
					objectMultAgent2.NetworkserverVersion = objectMultAgent2.serverVersion + "#Cpk#";
					if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
					{
						ObjectMultAgent objectMultAgent3 = component2;
						objectMultAgent3.NetworkserverVersion = objectMultAgent3.serverVersion + "Y#";
					}
					else
					{
						ObjectMultAgent objectMultAgent4 = component2;
						objectMultAgent4.NetworkserverVersion = objectMultAgent4.serverVersion + "N#";
					}
					for (int m = 0; m < this.gc.loadLevel.chunkPacks.Count; m++)
					{
						ChunkPackData chunkPackData = this.gc.loadLevel.chunkPacks[m];
						if (m != 0)
						{
							ObjectMultAgent objectMultAgent5 = component2;
							objectMultAgent5.NetworkserverVersion = objectMultAgent5.serverVersion + "#";
						}
						ObjectMultAgent objectMultAgent6 = component2;
						objectMultAgent6.NetworkserverVersion = objectMultAgent6.serverVersion + chunkPackData.chunkPackName + "#" + chunkPackData.versionNum.ToString();
					}
				}
				else
				{
					ObjectMultAgent objectMultAgent7 = component2;
					objectMultAgent7.NetworkserverVersion = objectMultAgent7.serverVersion + "^Cpk^";
					if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
					{
						ObjectMultAgent objectMultAgent8 = component2;
						objectMultAgent8.NetworkserverVersion = objectMultAgent8.serverVersion + "Y^";
					}
					else
					{
						ObjectMultAgent objectMultAgent9 = component2;
						objectMultAgent9.NetworkserverVersion = objectMultAgent9.serverVersion + "N^";
					}
					for (int n = 0; n < this.gc.loadLevel.chunkPacks.Count; n++)
					{
						ChunkPackData chunkPackData2 = this.gc.loadLevel.chunkPacks[n];
						if (n != 0)
						{
							ObjectMultAgent objectMultAgent10 = component2;
							objectMultAgent10.NetworkserverVersion = objectMultAgent10.serverVersion + "^";
						}
						ObjectMultAgent objectMultAgent11 = component2;
						objectMultAgent11.NetworkserverVersion = objectMultAgent11.serverVersion + chunkPackData2.chunkPackName + "^" + chunkPackData2.versionNum.ToString();
					}
				}
			}
			component2.pvp = this.gc.sessionDataBig.pvp;
			component2.notReadyToEnterLevel = true;
			component2.levelTheme = this.gc.levelTheme;
			component2.NetworkgameCode = this.gc.sessionData.gameCode;
			component2.continues = this.gc.sessionData.continues;
			if (this.gc.challenges.Contains("QuickGame"))
			{
				component2.quickGame = true;
			}
			if (this.FindNumPlayers() > 4)
			{
				component2.serverInitiallyFull = true;
			}
			agent.SetInvisible(true);
			agent.statusEffects.Disappear(true);
			if (!flag2)
			{
				NetworkServer.AddPlayerForConnection(conn, agent.gameObject, playerControllerId);
			}
			else
			{
				agent.objectMultAgent.currentObjects.Clear();
				agent.objectMultAgent.currentObjectIDs.Clear();
				agent.objectMultAgent.currentAgents.Clear();
				agent.objectMultAgent.currentAgentIDs.Clear();
				agent.objectMultAgent.currentItems.Clear();
				agent.objectMultAgent.currentItemIDs.Clear();
				this.gc.playerAgent.objectMultAgent.RefreshAll();
				agent.objectMult.CallRpcDoOnStartClient(startingPosition);
			}
			Debug.Log(string.Concat(new string[]
			{
				"HOSTID: ",
				conn.hostId.ToString(),
				" - ",
				NetworkServer.connections.Count.ToString(),
				" - ",
				this.nmB.networkConnectionList.Count.ToString()
			}));
			List<NetworkConnection> list2 = new List<NetworkConnection>();
			try
			{
				for (int num5 = 0; num5 < NetworkServer.connections.Count; num5++)
				{
					if (!this.nmB.networkConnectionList.Contains(NetworkServer.connections[num5]))
					{
						list2.Add(NetworkServer.connections[num5]);
					}
				}
			}
			catch
			{
				Debug.LogError("ClearConnection List Error:");
			}
			for (int num6 = 0; num6 < list2.Count; num6++)
			{
				try
				{
					Debug.LogError("ClearConnection Disconnect: " + list2[num6].hostId.ToString());
				}
				catch
				{
					Debug.LogError("ClearConnection Disconnect Error: " + num6.ToString());
				}
			}
			if (verifyPlayer)
			{
				agent.dontRetrieveSessionData = true;
			}
			if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion)
			{
				this.SetLobbyData("curPlayers", this.FindNumPlayers().ToString() ?? "");
			}
			agent.objectMult.CheckTimeSinceLastPing();
			agentType = null;
		}
		yield break;
	}

	public void WaitForClientsToExitLevel()
	{
		Debug.Log("WaitForClientsToExitLevel");
		this.nmB.waitingForClientsToExitLevel = true;
		base.StartCoroutine(this.WaitForClientsToExitLevel2());
	}

	private IEnumerator WaitForClientsToExitLevel2()
	{
		bool everyoneExited = false;
		float myTimer = 0f;
		do
		{
			everyoneExited = true;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (!this.gc.playerAgentList[i].multExitedLevel)
				{
					everyoneExited = false;
				}
				myTimer += Time.deltaTime;
			}
			yield return null;
		}
		while (!everyoneExited && myTimer < 10f);
		Debug.Log("Clients All Exited Level");
		this.nmB.waitingForClientsToExitLevel = false;
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			if (this.gc.playerAgentList[j].oma.notReadyToEnterLevel)
			{
				string text = "Last minute kick: ";
				Agent agent = this.gc.playerAgentList[j];
				Debug.Log(text + ((agent != null) ? agent.ToString() : null) + " - " + this.gc.playerAgentList[j].playerColor.ToString());
				if (this.gc.playerAgentList[j].playerColor != 0)
				{
					this.nmB.networkConnectionList[this.gc.playerAgentList[j].playerColor - 1].Disconnect();
				}
			}
		}
		this.SceneChange();
		yield break;
	}

	public void SceneChange()
	{
		Debug.Log("ServerChangeScene");
		this.gc.sessionData.StopAllCoroutines();
		this.gc.sessionDataBig.StopAllCoroutines();
		if (this.gc.noSceneChanges && this.gc.awakenedObjects && !this.gc.mustDoSceneChange)
		{
			this.gc.levelTransition.ChangeLevel();
			return;
		}
		this.ServerChangeScene("MainGame");
	}

	public override void OnServerSceneChanged(string sceneName)
	{
		Debug.Log("SERVER SCENE CHANGED");
		this.timeInLevel = 0f;
		base.OnServerSceneChanged(sceneName);
		this.gc.serverPlayer = true;
	}

	public override void OnClientNotReady(NetworkConnection conn)
	{
		Debug.Log("CLIENT NOT READY");
		base.OnClientNotReady(conn);
	}

	public override void OnClientSceneChanged(NetworkConnection conn)
	{
		Debug.Log("CLIENT SCENE CHANGED");
		Coroutine coroutine = base.StartCoroutine(this.CheckIfClientConnected());
		this.myCoroutineList.Add(coroutine);
		this.myCoroutineNames.Add("CheckIfClientConnected2");
		if (this.gc.sessionDataBig.multGameType == "Internet")
		{
			Debug.Log("ClientSceneChanged Method 1");
			base.OnClientSceneChanged(conn);
		}
		else
		{
			Debug.Log("ClientSceneChanged Method 2");
			ClientScene.Ready(conn);
			bool flag = ClientScene.localPlayers.Count == 0;
			bool flag2 = false;
			using (List<PlayerController>.Enumerator enumerator = ClientScene.localPlayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.gameObject != null)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (!flag2)
			{
				flag = true;
			}
			if (flag)
			{
				ClientScene.AddPlayer(0);
			}
		}
		this.timeInLevel = 0f;
	}

	public override void OnServerDisconnect(NetworkConnection conn)
	{
		Debug.Log("OnServerDisconnect: " + ((conn != null) ? conn.ToString() : null));
		if (true)
		{
			Debug.Log("Start Disconnect: " + ((conn != null) ? conn.ToString() : null) + " - " + conn.ToString().Contains("channel count: 0").ToString());
			base.OnServerDisconnect(conn);
			Coroutine coroutine = base.StartCoroutine(this.DisconnectWait(conn));
			this.myCoroutineList.Add(coroutine);
			this.myCoroutineNames.Add("DisconnectWait");
		}
		this.gc.playerAgent.objectMultAgent.RefreshAll();
	}

	private IEnumerator DisconnectWait(NetworkConnection conn)
	{
		Debug.Log("DisconnectWait");
		Agent disconnectingAgent = null;
		string myPlayerUniqueID = "";
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			if (conn == this.nmB.networkConnectionList[i])
			{
				try
				{
					for (int j = 0; j < this.nmB.agentList.Count; j++)
					{
						Agent agent = this.nmB.agentList[j];
						if (!(agent == this.gc.playerAgent) && agent.playerColor == i + 1 && agent != this.gc.playerAgent)
						{
							disconnectingAgent = agent;
							this.gc.playerAgent.objectMult.CallRpcDisconnectNotify(disconnectingAgent.playerUniqueID);
							myPlayerUniqueID = disconnectingAgent.playerUniqueID;
							if (!this.nmB.disconnectingIDs.Contains(myPlayerUniqueID))
							{
								this.nmB.disconnectingIDs.Add(myPlayerUniqueID);
							}
						}
					}
				}
				catch
				{
				}
			}
		}
		string text = "Disconnecting Agent: ";
		Agent agent2 = disconnectingAgent;
		Debug.Log(text + ((agent2 != null) ? agent2.ToString() : null));
		float waitTime = 0f;
		bool didSecondCheck = false;
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		string text2 = "Disconnecting Agent (LoadCompleteEarly): ";
		Agent agent3 = disconnectingAgent;
		Debug.Log(text2 + ((agent3 != null) ? agent3.ToString() : null));
		while (waitTime < 4f)
		{
			yield return new WaitForFixedUpdate();
			if (this.nmB.dontDisconnectIDs.Contains(myPlayerUniqueID))
			{
				waitTime = 4f;
			}
			else if (waitTime > 2f && !didSecondCheck)
			{
				didSecondCheck = true;
				for (int k = 0; k < this.nmB.networkConnectionList.Count; k++)
				{
					if (conn == this.nmB.networkConnectionList[k])
					{
						try
						{
							for (int l = 0; l < this.nmB.agentList.Count; l++)
							{
								Agent agent4 = this.nmB.agentList[l];
								if (!(agent4 == this.gc.playerAgent) && agent4.playerColor == k + 1 && agent4 != this.gc.playerAgent)
								{
									disconnectingAgent = agent4;
									this.gc.playerAgent.objectMult.CallRpcDisconnectNotify2(disconnectingAgent.playerUniqueID);
									myPlayerUniqueID = disconnectingAgent.playerUniqueID;
									if (!this.nmB.disconnectingIDs.Contains(myPlayerUniqueID))
									{
										this.nmB.disconnectingIDs.Add(myPlayerUniqueID);
									}
								}
							}
						}
						catch
						{
						}
					}
				}
				string text3 = "Disconnecting Agent (2): ";
				Agent agent5 = disconnectingAgent;
				Debug.Log(text3 + ((agent5 != null) ? agent5.ToString() : null));
			}
			if (disconnectingAgent != null && disconnectingAgent.clientQuitting)
			{
				waitTime = 4f;
			}
			waitTime += Time.deltaTime;
		}
		string text4 = "Disconnecting Agent (Wait Time Over): ";
		Agent agent6 = disconnectingAgent;
		Debug.Log(text4 + ((agent6 != null) ? agent6.ToString() : null));
		if (false)
		{
			this.gc.playerAgent.objectMult.CallRpcSuccessfulReconnect(myPlayerUniqueID, 1);
		}
		else if (this.nmB.dontDisconnectIDs.Contains(myPlayerUniqueID))
		{
			Debug.Log("Reconnect: " + myPlayerUniqueID);
			if (disconnectingAgent != null)
			{
				this.gc.playerAgent.objectMult.CallRpcSuccessfulReconnect(myPlayerUniqueID, 2);
			}
			yield return null;
		}
		else
		{
			this.gc = GameController.gameController;
			bool flag = false;
			for (int m = 0; m < this.nmB.networkConnectionList.Count; m++)
			{
				if (conn == this.nmB.networkConnectionList[m])
				{
					Debug.Log("About to DisconnectReal: " + ((conn != null) ? conn.ToString() : null) + " - " + m.ToString());
					flag = true;
					this.DisconnectReal(conn);
					break;
				}
			}
			bool flag2 = false;
			if (!flag)
			{
				Debug.Log("Connection was null");
				for (int n = 0; n < this.nmB.networkConnectionList.Count; n++)
				{
					if (this.nmB.networkConnectionList[n] == null && !this.nmB.colorsAvailable[n])
					{
						this.DisconnectReal(conn);
						flag2 = true;
						break;
					}
				}
			}
			Debug.Log(string.Concat(new string[]
			{
				"Disconnect: ",
				myPlayerUniqueID,
				" - ",
				flag.ToString(),
				" - ",
				flag2.ToString()
			}));
		}
		this.nmB.dontDisconnectIDs.Remove(myPlayerUniqueID);
		this.nmB.disconnectingIDs.Remove(myPlayerUniqueID);
		if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion)
		{
			this.SetLobbyData("curPlayers", this.FindNumPlayers().ToString() ?? "");
		}
		yield break;
	}

	public void DisconnectReal(NetworkConnection myNetworkConnection)
	{
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			if (this.nmB.networkConnectionList[i] == myNetworkConnection)
			{
				this.DisconnectReal(i);
				return;
			}
		}
	}

	public void DisconnectReal(int i)
	{
		try
		{
			Agent agent = this.nmB.agentListSolid[i];
			string text = "DisconnectReal ";
			Agent agent2 = agent;
			Debug.Log(text + ((agent2 != null) ? agent2.ToString() : null) + " - " + i.ToString());
			if (agent == this.gc.playerAgent || agent.name == "Playerr" || agent.isPlayer == 1 || agent.localPlayer)
			{
				string[] array = new string[8];
				array[0] = "Host Disconnect Attempt? ";
				int num = 1;
				Agent agent3 = agent;
				array[num] = ((agent3 != null) ? agent3.ToString() : null);
				array[2] = " - ";
				int num2 = 3;
				Agent playerAgent = this.gc.playerAgent;
				array[num2] = ((playerAgent != null) ? playerAgent.ToString() : null);
				array[4] = " - ";
				array[5] = agent.isPlayer.ToString();
				array[6] = " - ";
				array[7] = agent.localPlayer.ToString();
				Debug.Log(string.Concat(array));
				List<int> list = new List<int>();
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					list.Add(this.gc.playerAgentList[i].playerColor);
				}
				if (!list.Contains(2))
				{
					this.nmB.colorsAvailable[1] = true;
					this.nmB.networkConnectionList[1] = null;
					this.nmB.agentListSolid[1] = null;
					this.nmB.verifiedList[1] = false;
					Debug.Log("Player " + 1.ToString() + " = null");
					this.nmB.playerControllerIDList[1] = -1;
					this.nmB.timeSinceLastPing[1] = -1f;
					this.gc.playerAgent.objectMult.CallRpcClearPlayerData(2);
				}
				if (!list.Contains(3))
				{
					this.nmB.colorsAvailable[2] = true;
					this.nmB.networkConnectionList[2] = null;
					this.nmB.agentListSolid[2] = null;
					this.nmB.verifiedList[2] = false;
					Debug.Log("Player " + 2.ToString() + " = null");
					this.nmB.playerControllerIDList[2] = -1;
					this.nmB.timeSinceLastPing[2] = -1f;
					this.gc.playerAgent.objectMult.CallRpcClearPlayerData(3);
				}
				if (!list.Contains(4))
				{
					this.nmB.colorsAvailable[3] = true;
					this.nmB.networkConnectionList[3] = null;
					this.nmB.agentListSolid[3] = null;
					this.nmB.verifiedList[3] = false;
					Debug.Log("Player " + 3.ToString() + " = null");
					this.nmB.playerControllerIDList[3] = -1;
					this.nmB.timeSinceLastPing[3] = -1f;
					this.gc.playerAgent.objectMult.CallRpcClearPlayerData(4);
				}
				return;
			}
			Debug.Log(agent.playerUniqueID + " - " + agent.playerColor.ToString() + " - Disconnected");
			NetworkConnection networkConnection = this.nmB.networkConnectionList[i];
			this.nmB.networkConnectionList[i] = null;
			this.nmB.agentListSolid[i] = null;
			this.nmB.verifiedList[i] = false;
			Debug.Log("Player " + i.ToString() + " = null");
			this.nmB.playerControllerIDList[i] = -1;
			this.nmB.timeSinceLastPing[i] = -1f;
			this.nmB.agentList.Remove(agent);
			this.gc.playerAgent.objectMult.CallRpcClearPlayerData(agent.playerColor);
			this.nmB.colorsAvailable[agent.playerColor - 1] = true;
			string text2 = "Destroy Agent: ";
			Agent agent4 = agent;
			Debug.Log(text2 + ((agent4 != null) ? agent4.ToString() : null));
			global::UnityEngine.Object.Destroy(agent.gameObject);
		}
		catch
		{
			try
			{
				this.nmB.networkConnectionList[i] = null;
				Debug.Log("Player " + i.ToString() + " = null");
			}
			catch
			{
				Debug.LogError("networkConnectionList error: " + i.ToString());
			}
			try
			{
				this.nmB.agentListSolid[i] = null;
				Debug.Log("Player " + i.ToString() + " = null");
			}
			catch
			{
				Debug.LogError("agentListSolid error: " + i.ToString());
			}
			try
			{
				this.nmB.verifiedList[i] = false;
				Debug.Log("verifiedList " + i.ToString() + " = false");
			}
			catch
			{
				Debug.LogError("verifiedList error: " + i.ToString());
			}
			try
			{
				this.nmB.playerControllerIDList[i] = -1;
			}
			catch
			{
				Debug.LogError("playerControllerIDList error: " + i.ToString());
			}
			try
			{
				this.nmB.timeSinceLastPing[i] = -1f;
			}
			catch
			{
				Debug.LogError("timeSinceLastPing error: " + i.ToString());
			}
			try
			{
				this.gc.playerAgent.objectMult.CallRpcClearPlayerData(i + 1);
			}
			catch
			{
				Debug.LogError("RpcClearPlayerData error: " + i.ToString());
			}
			try
			{
				this.nmB.colorsAvailable[i] = true;
			}
			catch
			{
				Debug.LogError("colorsAvailable error: " + i.ToString());
			}
			try
			{
				Debug.Log("Remove Null");
				Agent agent5 = this.nmB.agentListSolid[i];
				if (agent5 == null)
				{
					while (this.nmB.agentList.Contains(null))
					{
						for (int k = 0; k < this.nmB.agentList.Count; k++)
						{
							if (this.nmB.agentList[k] == null)
							{
								this.nmB.agentList.Remove(this.nmB.agentList[k]);
								Debug.Log("Remove " + k.ToString());
								break;
							}
						}
					}
				}
				else
				{
					string text3 = "Destroy Agent in DisconnectReal: ";
					Agent agent6 = agent5;
					Debug.Log(text3 + ((agent6 != null) ? agent6.ToString() : null) + " - " + agent5.playerColor.ToString());
					global::UnityEngine.Object.Destroy(agent5.gameObject);
				}
			}
			catch
			{
				Debug.LogError("agentList error: " + i.ToString());
			}
			Debug.Log((i + 1).ToString() + " - Disconnected on Catch");
		}
		base.StartCoroutine(this.ExceedCheckLate());
	}

	private IEnumerator ExceedCheckLate()
	{
		yield return null;
		bool flag = this.gc.unlocks.CharactersExceed();
		if (flag != this.gc.sessionData.charactersExceed)
		{
			this.gc.playerAgent.objectMult.CallRpcCharactersExceed(flag);
		}
		yield break;
	}

	public override void OnClientDisconnect(NetworkConnection conn)
	{
		Debug.Log("---------------------------OnClientDisconnect");
		base.OnClientDisconnect(conn);
		this.MyClientDisconnect();
	}

	public void MyClientDisconnect()
	{
		this.gc = GameController.gameController;
		if (this.gc.debugMode)
		{
			Debug.LogError("DISCONNECTED FROM SERVER");
			return;
		}
		Debug.Log("DISCONNECTED FROM SERVER");
		if (!this.gc.menuGUI.titleScreen)
		{
			if (this.nmB.clientVerified)
			{
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				return;
			}
			this.gc.loadLevel.QuitToMainMenu("WrongPassword");
		}
	}

	public int FindNumPlayers()
	{
		int num = 0;
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			if (this.nmB.networkConnectionList[i] != null)
			{
				num++;
			}
		}
		return num;
	}

	public int FindNumPlayersMethod2()
	{
		int num = 0;
		for (int i = 0; i < this.nmB.colorsAvailable.Count; i++)
		{
			if (!this.nmB.colorsAvailable[i])
			{
				num++;
			}
		}
		return num;
	}

	public void StopHostingExtra()
	{
		Debug.Log("StopHostingExtra");
		this.DestroyMatch();
		if (this.nmB.usingNATTraversal || this.gc.consoleVersion)
		{
			NetworkServer.SetAllClientsNotReady();
		}
		this.StopHost();
		if ((this.nmB.usingNATTraversal || this.gc.consoleVersion) && this.matchMaker == null && !this.gc.debugMode)
		{
			this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
		}
		this.DestroyNetworkManager(true);
	}

	public void StopClientingExtra()
	{
		Debug.Log("StopClientingExtra");
		this.StopClient();
		NetworkClient.ShutdownAll();
		if ((this.nmB.usingNATTraversal || this.gc.consoleVersion) && this.matchMaker == null && !this.gc.debugMode)
		{
			this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
		}
		try
		{
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.LeaveLobby();
			}
			else if (this.gc.sessionDataBig.usingSteam)
			{
				try
				{
					if (this.gc.steamGog.Initialized())
					{
						this.gc.steamGog.LeaveLobby(this.nmB.myLobby);
						this.nmB.myLobby = 0UL;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			try
			{
				if (!this.gc.playerAgentList[i].localPlayer)
				{
					global::UnityEngine.Object.Destroy(this.gc.playerAgentList[i].gameObject);
				}
			}
			catch
			{
			}
		}
		try
		{
			global::UnityEngine.Object.Destroy(this.gc.playerAgent.gameObject);
		}
		catch
		{
		}
		this.DestroyNetworkManager(false);
	}

	public void DestroyNetworkManager(bool managerIsHost)
	{
		Debug.Log("DestroyNetworkManager");
		if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion)
		{
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.LeaveLobby();
			}
			else if (managerIsHost)
			{
				try
				{
					if (this.gc.steamGog.Initialized())
					{
						this.gc.steamGog.LeaveLobby(this.nmB.myLobby);
						this.nmB.myLobby = 0UL;
					}
				}
				catch
				{
				}
			}
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.UnregisterLobby();
			}
		}
		base.dontDestroyOnLoad = false;
		NetworkManagerUWP.networkManagerUWP = null;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	public new void StopHost()
	{
		Debug.Log("StopHost");
		this.OnStopHost();
		this.StopServer();
		this.StopClient();
	}

	public new void StopServer()
	{
		Debug.Log("StopHost");
		if (!NetworkServer.active)
		{
			return;
		}
		Debug.Log("StopHost2");
		this.OnStopServer();
		if (LogFilter.logDebug)
		{
			Debug.Log("NetworkManager StopServer");
		}
		this.isNetworkActive = false;
		NetworkServer.Shutdown();
		base.StopMatchMaker();
	}

	public new void StopClient()
	{
		Debug.Log("StopClient");
		this.OnStopClient();
		if (LogFilter.logDebug)
		{
			Debug.Log("NetworkManager StopClient");
		}
		this.isNetworkActive = false;
		if (this.client != null)
		{
			this.client.Disconnect();
			this.client.Shutdown();
			this.client = null;
		}
		base.StopMatchMaker();
		ClientScene.DestroyAllClientObjects();
	}

	private void OnTestMessage(NetworkMessage netMsg)
	{
		Debug.Log("Received test message");
	}

	public override void OnServerReady(NetworkConnection conn)
	{
		base.OnServerReady(conn);
	}

	public void SetupNewNatHelper()
	{
	}

	public void CreateMatch(string matchName, string hostPlayerName, int matchSize, string matchPassword)
	{
		this.nmB.savedMatchName = matchName;
		this.nmB.savedHostPlayerName = hostPlayerName;
		this.nmB.savedMatchPassword = matchPassword;
		this.nmB.savedMatchSize = matchSize;
		if (this.nmB.usingNATTraversal)
		{
			this.SetupNewNatHelper();
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
			this.gc.multiplayerMode = true;
			if (this.createMatchAttempt == 0)
			{
				base.SetMatchHost("mm.unet.unity3d.com", base.matchPort, true);
			}
			else if (this.createMatchAttempt == 1)
			{
				base.SetMatchHost("us1-mm.unet.unity3d.com", base.matchPort, true);
			}
			else if (this.createMatchAttempt == 2)
			{
				base.SetMatchHost("eu1-mm.unet.unity3d.com", base.matchPort, true);
			}
			else if (this.createMatchAttempt == 3)
			{
				base.SetMatchHost("ap1-mm.unet.unity3d.com", base.matchPort, true);
			}
			this.createMatchAttempt++;
			if (this.matchMaker == null && !this.gc.debugMode)
			{
				this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
			}
			this.matchMaker.CreateMatch(matchName, (uint)matchSize, true, matchPassword, "", "", 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchCreate));
			return;
		}
		if (this.matchMaker == null && !this.gc.debugMode)
		{
			this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
		}
		this.matchMaker.CreateMatch(matchName, (uint)matchSize, true, matchPassword, "", "", 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchCreate));
	}

	public void CreateMatchSteam(string matchName, string hostPlayerName, int matchSize, string matchPassword)
	{
		this.nmB.savedMatchName = matchName;
		this.nmB.savedHostPlayerName = hostPlayerName;
		this.nmB.savedMatchPassword = matchPassword;
		this.nmB.savedMatchSize = matchSize;
		matchPassword = "";
		if (this.matchMaker == null && !this.gc.debugMode)
		{
			this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
		}
		this.matchMaker.CreateMatch(matchName, (uint)matchSize, true, matchPassword, "", "", 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchCreate));
	}

	public void CreateMatchConsole(string matchName, string hostPlayerName, int matchSize, string matchPassword)
	{
		this.nmB.savedMatchName = matchName;
		this.nmB.savedHostPlayerName = hostPlayerName;
		this.nmB.savedMatchPassword = matchPassword;
		this.nmB.savedMatchSize = matchSize;
		this.gc.consoleFunctions.StartHost(matchName, matchSize, matchPassword);
	}

	public void JoinMatch(MatchInfoSnapshot match, string xID)
	{
		this.gc.xID = xID;
		if (this.nmB.usingNATTraversal)
		{
			Debug.Log("JoinMatch");
			this.SetupNewNatHelper();
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
			this.gc.multiplayerMode = true;
			if (this.matchMaker == null && !this.gc.debugMode)
			{
				this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
			}
			this.matchMaker.JoinMatch(match.networkId, xID, "", "", 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchJoined));
			return;
		}
		if (this.matchMaker == null && !this.gc.debugMode)
		{
			this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
		}
		this.matchMaker.JoinMatch(match.networkId, xID, "", "", 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchJoined));
	}

	public void JoinMatchSteam(ulong matchSteam, string xID)
	{
		Debug.Log("JoinMatchSteam");
		NetworkID networkID = (NetworkID)Convert.ToUInt64(ulong.Parse(this.gc.steamGog.GetLobbyData(matchSteam, "matchID")));
		Debug.Log("MATCHID: " + networkID.ToString());
		this.gc.SetDTest();
		long.Parse(this.gc.steamGog.GetLobbyData(matchSteam, "guid"));
		this.gc.steamGog.GetLobbyData(matchSteam, "publicIP");
		this.gc.steamGog.GetLobbyData(matchSteam, "internalIP");
		this.gc.xID = xID;
		xID = "";
		if (this.matchMaker == null && !this.gc.debugMode)
		{
			this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
		}
		this.matchMaker.JoinMatch(networkID, xID, "", "", 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchJoined));
	}

	public void JoinMatchConsole(int matchConsoleID, string myPassword)
	{
		Debug.Log("JoinMatchSteam");
		NetworkID networkID = (NetworkID)Convert.ToUInt64(ulong.Parse(this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "matchID")));
		long.Parse(this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "guid"));
		this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "publicIP");
		this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "internalIP");
		this.gc.consoleFunctions.StartClient("", "", 0UL, networkID, "", "", myPassword);
	}

	public void ListMatches()
	{
		Debug.Log("ListMatches");
		if (this.gc.consoleVersion)
		{
			this.gc.consoleFunctions.RequestLobbyList(this.gc.sessionDataBig.regionSetting);
			return;
		}
		if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUWP && !this.gc.usingGDK && !this.gc.usingUNetMatchmaking)
		{
			if (this.gc.steamGog.Initialized())
			{
				if (!this.gc.usingGalaxy)
				{
					if (this.gc.sessionDataBig.regionSetting == "Far")
					{
						SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterFar);
					}
					else if (this.gc.sessionDataBig.regionSetting == "Worldwide")
					{
						SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide);
					}
					else if (this.gc.sessionDataBig.regionSetting == "Close")
					{
						SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterClose);
					}
				}
				this.gc.steamGog.RequestLobbyList();
				return;
			}
			this.gc.menuGUI.gameBrowserMessage.text = this.gc.nameDB.GetName("NotLoggedIntoSteam", "Interface");
			return;
		}
		else
		{
			if (base.GetComponent<NetworkMatch>() != null)
			{
				base.GetComponent<NetworkMatch>().ListMatches(0, 500, this.gc.menuGUI.multFilterSpecificTitle, false, 0, 0, new NetworkMatch.DataResponseDelegate<List<MatchInfoSnapshot>>(this.OnMatchList));
				return;
			}
			Coroutine coroutine = base.StartCoroutine(this.ListMatchesAfterTicks());
			this.myCoroutineList.Add(coroutine);
			this.myCoroutineNames.Add("ListMatchesAfterTicks");
			return;
		}
	}

	private IEnumerator ListMatchesAfterTicks()
	{
		Debug.Log("List Matches Late");
		while (base.GetComponent<NetworkMatch>() == null)
		{
			yield return null;
		}
		base.GetComponent<NetworkMatch>().ListMatches(0, 100, "", false, 0, 0, new NetworkMatch.DataResponseDelegate<List<MatchInfoSnapshot>>(this.OnMatchList));
		yield break;
	}

	public void DestroyMatch()
	{
		Debug.Log("DestroyMatch");
		if (this.currentCreatedMatchInfo != null)
		{
			Debug.Log("DestroyMatch2");
			base.GetComponent<NetworkMatch>().DestroyMatch(this.currentCreatedMatchInfo.networkId, 0, new NetworkMatch.BasicResponseDelegate(this.OnDestroyMatch));
			this.nmB.matchCreated = false;
			this.currentCreatedMatchInfo = null;
		}
	}

	public override void OnMatchCreate(bool success, string extendedInfo, MatchInfo myMatchInfo)
	{
		Debug.Log("OnMatchCreate: " + extendedInfo);
		if (this.nmB.usingNATTraversal || this.gc.consoleVersion)
		{
			base.OnMatchCreate(success, extendedInfo, myMatchInfo);
		}
		if (success)
		{
			Debug.Log("Create match succeeded");
			this.nmB.matchCreated = true;
			if (!this.nmB.usingNATTraversal && !this.gc.consoleVersion)
			{
				NetworkServer.Listen(myMatchInfo, 9000);
				Utility.SetAccessTokenForNetwork(myMatchInfo.networkId, myMatchInfo.accessToken);
			}
			this.currentCreatedMatchInfo = myMatchInfo;
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.CreateLobby(this.nmB.savedMatchSize);
			}
			else if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUNetMatchmaking)
			{
				this.gc.steamGog.CreateLobby(this.nmB.savedMatchSize);
			}
			this.gc.menuGUI.checkForHostStartedCoroutine = this.gc.menuGUI.StartCoroutine(this.gc.menuGUI.CheckForHostStarted());
			this.myCoroutineList.Add(this.gc.menuGUI.checkForHostStartedCoroutine);
			this.myCoroutineNames.Add("CheckForHostStarted");
			if (!this.nmB.usingNATTraversal && !this.gc.consoleVersion)
			{
				this.StartHost(myMatchInfo);
				return;
			}
		}
		else
		{
			if (this.createMatchAttempt < 4)
			{
				Debug.LogError("Create match failed: " + extendedInfo + " - Attempting option " + this.createMatchAttempt.ToString());
				this.CreateMatch(this.nmB.savedMatchName, this.nmB.savedHostPlayerName, this.nmB.savedMatchSize, this.nmB.savedMatchPassword);
				return;
			}
			Debug.LogError("Create match failed: " + extendedInfo);
			this.gc.menuGUI.CreateMatchFailed(extendedInfo);
		}
	}

	public void SetLobbyData(string myKey, string myVal)
	{
		if (this.gc.consoleVersion)
		{
			this.gc.consoleFunctions.SetLobbyData(myKey, myVal);
			return;
		}
		if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUNetMatchmaking)
		{
			this.gc.steamGog.SetLobbyData(this.nmB.myLobby, myKey, myVal);
		}
	}

	private void OnLobbyCreated(LobbyCreated_t result)
	{
		if (result.m_eResult == EResult.k_EResultOK)
		{
			Debug.Log("Lobby created -- SUCCESS!");
		}
		else
		{
			Debug.Log("Lobby created -- failure ...");
		}
		this.nmB.myLobby = result.m_ulSteamIDLobby;
		this.CreatedLobby();
	}

	public void OnLobbyCreatedGog(ulong id)
	{
		Debug.Log("OnLobbyCreatedGog " + id.ToString());
		this.nmB.myLobby = id;
		this.CreatedLobby();
	}

	public void CreatedLobby()
	{
		this.SetLobbyData("ping", this.gc.sessionDataBig.fakePing);
		this.SetLobbyData("port", base.networkPort.ToString());
		this.SetLobbyData("name", this.nmB.savedMatchName);
		this.SetLobbyData("hostName", this.nmB.savedHostPlayerName);
		this.SetLobbyData("version", this.gc.version);
		this.SetLobbyData("curPlayers", "1");
		this.SetLobbyData("maxPlayers", this.nmB.savedMatchSize.ToString());
		if (this.gc.consoleVersion)
		{
			this.SetLobbyData("password", this.nmB.savedMatchPassword);
		}
		else if (this.nmB.savedMatchPassword != "" && this.nmB.savedMatchPassword != null)
		{
			this.SetLobbyData("password", "x");
		}
		else
		{
			this.SetLobbyData("password", this.nmB.savedMatchPassword);
		}
		this.SetLobbyData("levelName", this.gc.floorNameNum);
		if (this.gc.challenges.Count > 0)
		{
			this.SetLobbyData("mutator1", this.gc.challenges[0]);
		}
		else
		{
			this.SetLobbyData("mutator1", "");
		}
		if (this.gc.challenges.Count > 1)
		{
			this.SetLobbyData("mutator2", this.gc.challenges[1]);
		}
		else
		{
			this.SetLobbyData("mutator2", "");
		}
		if (this.gc.challenges.Count > 2)
		{
			this.SetLobbyData("mutator3", this.gc.challenges[2]);
		}
		else
		{
			this.SetLobbyData("mutator3", "");
		}
		if (this.gc.usingUNetMatchmaking)
		{
			if (this.gc.customCampaign)
			{
				this.SetLobbyData("customContent", "Cmp#" + this.gc.loadLevel.customCampaign.campaignName + "#" + this.gc.loadLevel.customCampaign.versionNum.ToString());
			}
			else if (this.gc.sessionDataBig.useCustomLevelChunks)
			{
				string text = "Cpk#";
				if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
				{
					text += "Y#";
				}
				else
				{
					text += "N#";
				}
				for (int i = 0; i < this.gc.loadLevel.chunkPacks.Count; i++)
				{
					ChunkPackData chunkPackData = this.gc.loadLevel.chunkPacks[i];
					if (i != 0)
					{
						text += "#";
					}
					text = text + chunkPackData.chunkPackName + "#" + chunkPackData.versionNum.ToString();
				}
				this.SetLobbyData("customContent", text);
			}
		}
		else if (this.gc.customCampaign)
		{
			this.SetLobbyData("customContent", "Cmp^" + this.gc.loadLevel.customCampaign.campaignName + "^" + this.gc.loadLevel.customCampaign.versionNum.ToString());
		}
		else if (this.gc.sessionDataBig.useCustomLevelChunks)
		{
			string text2 = "Cpk^";
			if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
			{
				text2 += "Y^";
			}
			else
			{
				text2 += "N^";
			}
			for (int j = 0; j < this.gc.loadLevel.chunkPacks.Count; j++)
			{
				ChunkPackData chunkPackData2 = this.gc.loadLevel.chunkPacks[j];
				if (j != 0)
				{
					text2 += "^";
				}
				text2 = text2 + chunkPackData2.chunkPackName + "^" + chunkPackData2.versionNum.ToString();
			}
			this.SetLobbyData("customContent", text2);
		}
		this.SetLobbyData("matchID", this.currentCreatedMatchInfo.networkId.ToString());
	}

	public void SetDRunningTest()
	{
		base.StartCoroutine(this.SetDRunningTest2());
	}

	private IEnumerator SetDRunningTest2()
	{
		while (this.gc.didSetD)
		{
		}
		yield return null;
		yield break;
	}

	public new void OnMatchList(bool success, string extendedInfo, List<MatchInfoSnapshot> matches)
	{
		base.OnMatchList(success, extendedInfo, matches);
		if (success)
		{
			List<MatchInfoSnapshot> list = new List<MatchInfoSnapshot>();
			for (int i = 0; i < matches.Count; i++)
			{
				if (matches[i].name.Split(new char[] { '^' }).Length < 2)
				{
					list.Add(matches[i]);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				matches.Remove(list[j]);
			}
			this.gc.menuGUI.ListMatches(matches);
			return;
		}
		if (!success)
		{
			Debug.LogError("List match failed: " + extendedInfo);
			this.gc.menuGUI.ListMatchesFailed(extendedInfo);
		}
	}

	private void OnGetLobbiesList(LobbyMatchList_t result)
	{
		this.matchesSteam.Clear();
		this.lobbyIDS.Clear();
		Debug.Log("Listing Matches (Steam)...");
		Debug.Log("Found " + result.m_nLobbiesMatching.ToString() + " lobbies!");
		if (result.m_nLobbiesMatching == 0U)
		{
			this.gc.menuGUI.gameBrowserMessage.text = this.gc.nameDB.GetName("NoGamesFound", "Interface");
			return;
		}
		this.gc.menuGUI.gameBrowserMessage.text = "";
		int num = 0;
		while ((long)num < (long)((ulong)result.m_nLobbiesMatching))
		{
			ulong lobbyByIndex = this.gc.steamGog.GetLobbyByIndex(num);
			this.lobbyIDS.Add(lobbyByIndex);
			this.gc.steamGog.RequestLobbyData(lobbyByIndex);
			num++;
		}
	}

	public void OnGetLobbiesListGog(uint myCount)
	{
		this.matchesSteam.Clear();
		this.lobbyIDS.Clear();
		Debug.Log("Listing Matches (Steam)...");
		Debug.Log("Found " + myCount.ToString() + " lobbies!");
		if (myCount == 0U)
		{
			this.gc.menuGUI.gameBrowserMessage.text = this.gc.nameDB.GetName("NoGamesFound", "Interface");
			return;
		}
		this.gc.menuGUI.gameBrowserMessage.text = "";
		int num = 0;
		while ((long)num < (long)((ulong)myCount))
		{
			ulong lobbyByIndex = this.gc.steamGog.GetLobbyByIndex(num);
			this.lobbyIDS.Add(lobbyByIndex);
			this.gc.steamGog.RequestLobbyData(lobbyByIndex);
			num++;
		}
	}

	private void OnGetLobbyInfo(LobbyDataUpdate_t result)
	{
		for (int i = 0; i < this.lobbyIDS.Count; i++)
		{
			if (this.lobbyIDS[i] == result.m_ulSteamIDLobby && !this.matchesSteam.Contains(this.lobbyIDS[i]) && this.gc.steamGog.GetLobbyData(this.lobbyIDS[i], "version") != "")
			{
				this.matchesSteam.Add(this.lobbyIDS[i]);
				this.gc.menuGUI.ListIndividualMatchSteam(this.lobbyIDS[i], this.matchesSteam.Count - 1);
			}
		}
	}

	public void OnGetLobbyInfoGog(ulong id)
	{
		for (int i = 0; i < this.lobbyIDS.Count; i++)
		{
			if (this.lobbyIDS[i] == id && !this.matchesSteam.Contains(this.lobbyIDS[i]) && this.gc.steamGog.GetLobbyData(this.lobbyIDS[i], "version") != "")
			{
				this.matchesSteam.Add(this.lobbyIDS[i]);
				this.gc.menuGUI.ListIndividualMatchSteam(this.lobbyIDS[i], this.matchesSteam.Count - 1);
			}
		}
	}

	public new void OnMatchJoined(bool success, string extendedInfo, MatchInfo myMatchInfo)
	{
		if (this.nmB.usingNATTraversal || this.gc.consoleVersion || this.gc.usingUNetMatchmaking)
		{
			base.OnMatchJoined(success, extendedInfo, myMatchInfo);
		}
		if (success)
		{
			Debug.Log("Join match succeeded");
			if (this.nmB.matchCreated)
			{
				Debug.LogWarning("Match already set up, aborting...");
				return;
			}
			if (!this.nmB.usingNATTraversal && !this.gc.consoleVersion)
			{
				Utility.SetAccessTokenForNetwork(myMatchInfo.networkId, myMatchInfo.accessToken);
				new NetworkClient().RegisterHandler(32, new NetworkMessageDelegate(this.OnConnected));
				this.gc.menuGUI.checkForInternetConnectCoroutine = this.gc.menuGUI.StartCoroutine(this.gc.menuGUI.CheckForInternetConnect());
				this.myCoroutineList.Add(this.gc.menuGUI.checkForInternetConnectCoroutine);
				this.myCoroutineNames.Add("CheckForInternetConnect");
				base.StartClient(myMatchInfo);
				return;
			}
		}
		else
		{
			Debug.LogError("Join match failed " + extendedInfo);
			this.gc.menuGUI.JoinMatchFailed(extendedInfo);
		}
	}

	private void OnLobbyEntered(LobbyEnter_t result)
	{
		this.current_lobbyID = result.m_ulSteamIDLobby;
		this.nmB.myLobby = result.m_ulSteamIDLobby;
		if (result.m_EChatRoomEnterResponse == 1U)
		{
			Debug.Log("Lobby joined!");
			return;
		}
		Debug.Log("Failed to join lobby.");
	}

	public void OnLobbyEnteredGog(ulong id)
	{
		this.current_lobbyID = id;
		this.nmB.myLobby = id;
	}

	public new void OnDestroyMatch(bool success, string extendedInfo)
	{
		if (this.nmB.usingNATTraversal || this.gc.consoleVersion)
		{
			base.OnDestroyMatch(success, extendedInfo);
		}
		if (success)
		{
			Debug.Log("Destroy match succeeded");
			return;
		}
		Debug.LogError("Destroy match failed " + extendedInfo);
	}

	public void OnConnected(NetworkMessage msg)
	{
		Debug.Log("Connected!");
	}

	public void DisconnectEveryone()
	{
	}
}
