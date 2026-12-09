using System;
using System.Collections;
using System.Collections.Generic;
using NATTraversal;
using Steamworks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Networking.Match;
using UnityEngine.Networking.Types;

public class NetworkManagerExtra : global::NATTraversal.NetworkManager
{
	public static NetworkManagerExtra networkManagerExtra;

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

	private List<ulong> matchesSteam = new List<ulong>();

	public override void OnServerConnect(NetworkConnection conn)
	{
		base.OnServerConnect(conn);
		Debug.Log("*** SERVER CONNECTED ***");
		NetworkServer.RegisterHandler(global::MsgType.OtherTestMessage, new NetworkMessageDelegate(this.OnTestMessage));
	}

	public override void OnClientConnect(NetworkConnection conn)
	{
		base.OnClientConnect(conn);
		Debug.Log("ONCLIENTCONNECT " + conn);
		this.nmB.checkedFacilitator = true;
		conn.RegisterHandler(global::MsgType.OtherTestMessage, new NetworkMessageDelegate(this.OnTestMessage));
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
		this.useUnityMatchmaking = true;
		if (this.gc.freeVersion || this.gc.demoMode || this.gc.debugMode || this.gc.consoleVersion || this.gc.usingUWP || this.gc.usingUWPFake)
		{
			this.gc.sessionDataBig.usingSteam = false;
			if (!this.gc.consoleVersion)
			{
				this.useUnityMatchmaking = true;
			}
		}
		if (this.gc.usingUNetMatchmaking)
		{
			this.useUnityMatchmaking = true;
		}
		if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUWP && this.gc.steamGog.Initialized())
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
		if (this.gc.usingUWP)
		{
			this.nmB.usingNATTraversal = false;
		}
		if (!this.nmB.usingNATTraversal && !this.gc.consoleVersion && this.matchMaker == null && !this.gc.debugMode)
		{
			this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
		}
		bool flag = false;
		Debug.Log("NetworkManager: Awake (First)");
		if (!this.gc.debugMode)
		{
			base.GetComponent<NetworkManagerHUD>().showGUI = false;
		}
		if (!this.gc.multiplayerMode && (this.gc.sessionData.gotData || this.gc.debugMode || this.gc.sessionDataBig.startedGame))
		{
			Debug.Log("NetworkManager Destroy");
			flag = true;
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		if (NetworkManagerExtra.networkManagerExtra == null)
		{
			Debug.Log("NetworkManagerExtra Awake (Second)");
			NetworkManagerExtra.networkManagerExtra = this;
			this.gc.networkManagerExtra = this;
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
				this.nmB.nextCharacter.Add(string.Empty);
				this.nmB.currentCharacter.Add(string.Empty);
				this.nmB.nextCharacterSuperSpecial.Add(false);
			}
			this.nmB.nextCharacter[0] = string.Empty;
			this.nmB.currentCharacter[0] = string.Empty;
			this.nmB.nextCharacterSuperSpecial[0] = false;
		}
		else if (NetworkManagerExtra.networkManagerExtra != this)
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
			}
			else if (this.gc.sessionDataBig.usingSteam)
			{
				this.lobbyIDS = new List<ulong>();
				this.Callback_lobbyCreated = Callback<LobbyCreated_t>.Create(new Callback<LobbyCreated_t>.DispatchDelegate(this.OnLobbyCreated));
				this.Callback_lobbyList = Callback<LobbyMatchList_t>.Create(new Callback<LobbyMatchList_t>.DispatchDelegate(this.OnGetLobbiesList));
				this.Callback_lobbyEnter = Callback<LobbyEnter_t>.Create(new Callback<LobbyEnter_t>.DispatchDelegate(this.OnLobbyEntered));
				this.Callback_lobbyInfo = Callback<LobbyDataUpdate_t>.Create(new Callback<LobbyDataUpdate_t>.DispatchDelegate(this.OnGetLobbyInfo));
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
		Debug.Log(string.Concat(new object[]
		{
			"Coroutines Running: ",
			this.myCoroutineList.Count,
			" - ",
			this.myCoroutineNames.Count
		}));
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
		Debug.Log(string.Concat(new object[] { "OnServerAddPlayer: ", conn, " - ", playerControllerId }));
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
		Debug.Log(string.Concat(new object[] { "OnServerAddPlayer2: ", conn, " - ", playerControllerId }));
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
		Debug.Log(string.Concat(new object[] { "OnServerAddPlayer3: ", conn, " - ", playerControllerId }));
		Debug.Log("ADDED PLAYER");
		Debug.Log(string.Concat(new object[] { this.playerNum, " - ", playerControllerId, " - ", conn }));
		Debug.Log("networkConnectionList: - " + this.nmB.networkConnectionList.Count);
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			Debug.Log("conn: " + this.nmB.networkConnectionList[i]);
		}
		bool foundPreviousConnection = false;
		for (int j = 0; j < this.nmB.networkConnectionList.Count; j++)
		{
			if (conn == this.nmB.networkConnectionList[j])
			{
				this.playerNum = j;
				if (j != 0)
				{
					this.playerNum = j + 2;
				}
				Debug.Log("PLAYER NUM CHOSEN: " + this.playerNum);
				foundPreviousConnection = true;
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
			foundPreviousConnection = false;
			for (int k = 0; k < this.nmB.networkConnectionList.Count; k++)
			{
				if (conn == this.nmB.networkConnectionList[k])
				{
					this.playerNum = k;
					if (k != 0)
					{
						this.playerNum = k + 2;
					}
					Debug.Log("PLAYER NUM CHOSEN: " + this.playerNum);
					foundPreviousConnection = true;
					break;
				}
			}
		}
		if (this.playerNum == 0)
		{
			GameObject player = null;
			bool usingOldPlayer = false;
			if (this.nmB.agentListSolid[0] != null)
			{
				player = this.nmB.agentListSolid[0].gameObject;
				Agent component = player.GetComponent<Agent>();
				usingOldPlayer = true;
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
			Debug.Log(string.Concat(new object[] { "IsPlayer (Host): ", myAgent, " - ", myAgent.isPlayer }));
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
			if (!usingOldPlayer)
			{
				NetworkServer.AddPlayerForConnection(conn, player, playerControllerId);
			}
			else
			{
				myAgent.objectMultAgent.OnStartLocalPlayer();
				myAgent.objectMultAgent.CallRpcDoOnStartHost();
			}
			if (!myAgent.startedLocalPlayer && !usingOldPlayer)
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
			if (!this.gc.usingUNetMatchmaking)
			{
				if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion)
				{
					this.SetLobbyData("levelName", this.gc.floorNameNum);
					if (this.gc.challenges.Count > 0)
					{
						this.SetLobbyData("mutator1", this.gc.challenges[0]);
					}
					else
					{
						this.SetLobbyData("mutator1", string.Empty);
					}
					if (this.gc.challenges.Count > 1)
					{
						this.SetLobbyData("mutator2", this.gc.challenges[1]);
					}
					else
					{
						this.SetLobbyData("mutator2", string.Empty);
					}
					if (this.gc.challenges.Count > 2)
					{
						this.SetLobbyData("mutator3", this.gc.challenges[2]);
					}
					else
					{
						this.SetLobbyData("mutator3", string.Empty);
					}
				}
			}
		}
		else if (this.gc.multiplayerMode)
		{
			this.OnServerAddPlayer3_2(conn, playerControllerId, foundPreviousConnection, this.playerNum, verifyPlayer);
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
		Debug.Log(string.Concat(new object[] { "Network WaitUntilLoadComplete: ", conn, " - ", playerControllerId, " - ", foundPreviousConnection, " - ", myPlayerNum }));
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
		if (this.gc.staticChunk == string.Empty)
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
				Debug.Log(string.Concat(new object[]
				{
					"Replace with Punchthrough in WaitUntilLoadComplete: ",
					conn,
					" - ",
					this.replacementConnections[i]
				}));
				conn = this.replacementConnections[i];
				this.replacedDisconnects.Remove(this.replacedDisconnects[i]);
				this.replacementConnections.Remove(this.replacementConnections[i]);
				break;
			}
		}
		Debug.Log(string.Concat(new object[] { "Network WaitUntilLoadComplete2: ", conn, " - ", playerControllerId, " - ", foundPreviousConnection, " - ", myPlayerNum }));
		if (conn != null)
		{
			string agentType = string.Empty;
			bool superSpecial = false;
			if (foundPreviousConnection && this.nmB.nextCharacter[myPlayerNum - 2] != string.Empty && this.nmB.nextCharacter[myPlayerNum - 2] != null)
			{
				agentType = this.nmB.nextCharacter[myPlayerNum - 2];
				superSpecial = this.nmB.nextCharacterSuperSpecial[myPlayerNum - 2];
			}
			else
			{
				agentType = string.Empty;
				if (this.currentNum == 2)
				{
					agentType = string.Empty;
				}
				else if (this.currentNum == 3)
				{
					agentType = string.Empty;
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
						Debug.Log(string.Concat(new object[] { "Player ", j, " = ", conn }));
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
					int num = 0;
					if (!list.Contains(2))
					{
						num = 2;
					}
					else if (!list.Contains(3))
					{
						num = 3;
					}
					else if (!list.Contains(4))
					{
						num = 4;
					}
					if (num != 0)
					{
						myPlayerColor = num;
						this.nmB.colorsAvailable[num - 1] = false;
						this.nmB.networkConnectionList[num - 1] = conn;
						Debug.Log(string.Concat(new object[]
						{
							"Player ",
							num - 1,
							" = ",
							conn
						}));
						this.nmB.playerControllerIDList[num - 1] = playerControllerId;
						this.nmB.timeSinceLastPing[num - 1] = -1f;
					}
				}
			}
			if (this.gc.levelType != "HomeBase" && !this.gc.debugMode)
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
			bool usingOldPlayer = false;
			if (this.nmB.agentListSolid[myPlayerColor - 1] != null)
			{
				usingOldPlayer = true;
			}
			Agent myAgent = this.gc.spawnerMain.SpawnAgent(startingPosition, agentType, myPlayerColor, superSpecial);
			this.gc.AddMultPlayerDetails(myAgent.gameObject, myAgent.playerColor + 1);
			Debug.Log(string.Concat(new object[] { "IsPlayer (Client): ", myAgent, " - ", myAgent.isPlayer, " - ", myPlayerColor, " - ", myAgent.UID }));
			this.nmB.agentList.Add(myAgent);
			this.nmB.agentListSolid[myPlayerColor - 1] = myAgent;
			Relationships rel = myAgent.GetComponent<Relationships>();
			for (int l = 0; l < this.gc.playerAgentList.Count; l++)
			{
				Agent agent = this.gc.playerAgentList[l];
				if (myAgent != agent)
				{
					rel.SetupRelationshipOriginal(agent);
					agent.relationships.SetupRelationshipOriginal(myAgent);
				}
			}
			ObjectMultExtra myObjectMultExtra = myAgent.GetComponent<ObjectMultExtra>();
			ObjectMultExtraVars myObjectMultExtraVars = myAgent.GetComponent<ObjectMultExtraVars>();
			ObjectMultAgent oma = myAgent.GetComponent<ObjectMultAgent>();
			oma.NetworkrandomSeedLetter = this.gc.loadLevel.randomSeedLetter;
			oma.NetworkrandomSeedNum = this.gc.loadLevel.randomSeedNum;
			oma.clientDifficulty = this.gc.loadLevel.clientDifficulty;
			oma.curLevel = this.gc.sessionDataBig.curLevel;
			Debug.Log("CURLEVEL TO CLIENT_5: " + this.gc.sessionDataBig.curLevel);
			oma.curLevelEndless = this.gc.sessionDataBig.curLevelEndless;
			oma.levelFeeling = oma.convertLevelFeelingToInt(this.gc.levelFeeling);
			oma.hasTracks = this.gc.loadLevel.hasTracks;
			oma.levelType = oma.convertLevelTypeToInt(this.gc.levelType);
			oma.NetworkserverVersion = this.gc.version;
			if (this.gc.customCampaign)
			{
				if (this.gc.usingUNetMatchmaking)
				{
					ObjectMultAgent objectMultAgent = oma;
					string text = objectMultAgent.serverVersion;
					objectMultAgent.NetworkserverVersion = string.Concat(new object[]
					{
						text,
						"#Cmp#",
						this.gc.loadLevel.customCampaign.campaignName,
						"#",
						this.gc.loadLevel.customCampaign.versionNum
					});
				}
				else
				{
					ObjectMultAgent objectMultAgent2 = oma;
					string text = objectMultAgent2.serverVersion;
					objectMultAgent2.NetworkserverVersion = string.Concat(new object[]
					{
						text,
						"^Cmp^",
						this.gc.loadLevel.customCampaign.campaignName,
						"^",
						this.gc.loadLevel.customCampaign.versionNum
					});
				}
			}
			else if (this.gc.sessionDataBig.useCustomLevelChunks)
			{
				if (this.gc.usingUNetMatchmaking)
				{
					ObjectMultAgent objectMultAgent3 = oma;
					objectMultAgent3.NetworkserverVersion = objectMultAgent3.serverVersion + "#Cpk#";
					if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
					{
						ObjectMultAgent objectMultAgent4 = oma;
						objectMultAgent4.NetworkserverVersion = objectMultAgent4.serverVersion + "Y#";
					}
					else
					{
						ObjectMultAgent objectMultAgent5 = oma;
						objectMultAgent5.NetworkserverVersion = objectMultAgent5.serverVersion + "N#";
					}
					for (int m = 0; m < this.gc.loadLevel.chunkPacks.Count; m++)
					{
						ChunkPackData chunkPackData = this.gc.loadLevel.chunkPacks[m];
						if (m != 0)
						{
							ObjectMultAgent objectMultAgent6 = oma;
							objectMultAgent6.NetworkserverVersion = objectMultAgent6.serverVersion + "#";
						}
						ObjectMultAgent objectMultAgent7 = oma;
						string text = objectMultAgent7.serverVersion;
						objectMultAgent7.NetworkserverVersion = string.Concat(new object[] { text, chunkPackData.chunkPackName, "#", chunkPackData.versionNum });
					}
				}
				else
				{
					ObjectMultAgent objectMultAgent8 = oma;
					objectMultAgent8.NetworkserverVersion = objectMultAgent8.serverVersion + "^Cpk^";
					if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
					{
						ObjectMultAgent objectMultAgent9 = oma;
						objectMultAgent9.NetworkserverVersion = objectMultAgent9.serverVersion + "Y^";
					}
					else
					{
						ObjectMultAgent objectMultAgent10 = oma;
						objectMultAgent10.NetworkserverVersion = objectMultAgent10.serverVersion + "N^";
					}
					for (int n = 0; n < this.gc.loadLevel.chunkPacks.Count; n++)
					{
						ChunkPackData chunkPackData2 = this.gc.loadLevel.chunkPacks[n];
						if (n != 0)
						{
							ObjectMultAgent objectMultAgent11 = oma;
							objectMultAgent11.NetworkserverVersion = objectMultAgent11.serverVersion + "^";
						}
						ObjectMultAgent objectMultAgent12 = oma;
						string text = objectMultAgent12.serverVersion;
						objectMultAgent12.NetworkserverVersion = string.Concat(new object[] { text, chunkPackData2.chunkPackName, "^", chunkPackData2.versionNum });
					}
				}
			}
			oma.pvp = this.gc.sessionDataBig.pvp;
			oma.notReadyToEnterLevel = true;
			oma.levelTheme = this.gc.levelTheme;
			oma.NetworkgameCode = this.gc.sessionData.gameCode;
			oma.continues = this.gc.sessionData.continues;
			if (this.gc.challenges.Contains("QuickGame"))
			{
				oma.quickGame = true;
			}
			if (this.FindNumPlayers() > 4)
			{
				oma.serverInitiallyFull = true;
			}
			myAgent.SetInvisible(true);
			myAgent.statusEffects.Disappear(true);
			if (!usingOldPlayer)
			{
				NetworkServer.AddPlayerForConnection(conn, myAgent.gameObject, playerControllerId);
			}
			else
			{
				myAgent.objectMultAgent.currentObjects.Clear();
				myAgent.objectMultAgent.currentObjectIDs.Clear();
				myAgent.objectMultAgent.currentAgents.Clear();
				myAgent.objectMultAgent.currentAgentIDs.Clear();
				myAgent.objectMultAgent.currentItems.Clear();
				myAgent.objectMultAgent.currentItemIDs.Clear();
				this.gc.playerAgent.objectMultAgent.RefreshAll();
				myAgent.objectMult.CallRpcDoOnStartClient(startingPosition);
			}
			Debug.Log(string.Concat(new object[]
			{
				"HOSTID: ",
				conn.hostId,
				" - ",
				NetworkServer.connections.Count,
				" - ",
				this.nmB.networkConnectionList.Count
			}));
			List<NetworkConnection> clearConnections = new List<NetworkConnection>();
			try
			{
				for (int num2 = 0; num2 < NetworkServer.connections.Count; num2++)
				{
					if (!this.nmB.networkConnectionList.Contains(NetworkServer.connections[num2]))
					{
						clearConnections.Add(NetworkServer.connections[num2]);
					}
				}
			}
			catch
			{
				Debug.LogError("ClearConnection List Error:");
			}
			for (int num3 = 0; num3 < clearConnections.Count; num3++)
			{
				try
				{
					Debug.LogError("ClearConnection Disconnect: " + clearConnections[num3].hostId);
				}
				catch
				{
					Debug.LogError("ClearConnection Disconnect Error: " + num3);
				}
			}
			if (verifyPlayer)
			{
				myAgent.dontRetrieveSessionData = true;
			}
			if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion)
			{
				this.SetLobbyData("curPlayers", string.Empty + this.FindNumPlayers());
			}
			myAgent.objectMult.CheckTimeSinceLastPing();
		}
		yield break;
	}

	public void WaitForClientsToExitLevel()
	{
		Debug.Log("WaitForClientsToExitLevel");
		this.nmB.waitingForClientsToExitLevel = true;
		Coroutine coroutine = base.StartCoroutine(this.WaitForClientsToExitLevel2());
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
				Debug.Log(string.Concat(new object[]
				{
					"Last minute kick: ",
					this.gc.playerAgentList[j],
					" - ",
					this.gc.playerAgentList[j].playerColor
				}));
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
		}
		else
		{
			this.ServerChangeScene("MainGame");
		}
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
			foreach (PlayerController playerController in ClientScene.localPlayers)
			{
				if (playerController.gameObject != null)
				{
					flag2 = true;
					break;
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

	public override void OnConnectionReplacedServer(NetworkConnection oldConnection, NetworkConnection newConnection)
	{
		base.OnConnectionReplacedServer(oldConnection, newConnection);
		Debug.Log(string.Concat(new object[] { "OnConnectionReplacedServer - ", oldConnection, " - ", newConnection }));
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			if (this.nmB.networkConnectionList[i] == oldConnection)
			{
				this.nmB.networkConnectionList[i] = newConnection;
				Debug.LogError(string.Concat(new object[] { "Replace with Punchthrough: ", i, " = ", newConnection }));
			}
		}
	}

	public override void OnServerDisconnect(NetworkConnection conn)
	{
		Debug.Log("OnServerDisconnect: " + conn);
		bool flag = true;
		if (this.nmB.usingNATTraversal)
		{
			NetworkConnection networkConnection = this.checkForAnotherConnectionFromTheSameClient(conn, ConnectionType.ANY);
			if (networkConnection != null)
			{
				flag = false;
				bool flag2 = false;
				for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
				{
					if (this.nmB.networkConnectionList[i] == conn)
					{
						this.nmB.networkConnectionList[i] = networkConnection;
						Debug.Log(i + " = " + networkConnection);
						flag2 = true;
						Debug.Log(string.Concat(new object[] { "Replace with Punchthrough in Disconnect: ", i, " = ", networkConnection }));
					}
				}
				if (!flag2)
				{
					Debug.Log(string.Concat(new object[] { "ReplacementConnections: ", conn, " -> ", networkConnection }));
					this.replacedDisconnects.Add(conn);
					this.replacementConnections.Add(networkConnection);
				}
				Debug.Log("New Connection Found: " + networkConnection);
				base.OnServerDisconnect(conn);
			}
		}
		if (flag)
		{
			Debug.Log(string.Concat(new object[]
			{
				"Start Disconnect: ",
				conn,
				" - ",
				conn.ToString().Contains("channel count: 0")
			}));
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
		string myPlayerUniqueID = string.Empty;
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			if (conn == this.nmB.networkConnectionList[i])
			{
				try
				{
					for (int j = 0; j < this.nmB.agentList.Count; j++)
					{
						Agent agent = this.nmB.agentList[j];
						if (!(agent == this.gc.playerAgent))
						{
							if (agent.playerColor == i + 1 && agent != this.gc.playerAgent)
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
				}
				catch
				{
				}
			}
		}
		Debug.Log("Disconnecting Agent: " + disconnectingAgent);
		float waitTime = 0f;
		bool didSecondCheck = false;
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		Debug.Log("Disconnecting Agent (LoadCompleteEarly): " + disconnectingAgent);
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
								Agent agent2 = this.nmB.agentList[l];
								if (!(agent2 == this.gc.playerAgent))
								{
									if (agent2.playerColor == k + 1 && agent2 != this.gc.playerAgent)
									{
										disconnectingAgent = agent2;
										this.gc.playerAgent.objectMult.CallRpcDisconnectNotify2(disconnectingAgent.playerUniqueID);
										myPlayerUniqueID = disconnectingAgent.playerUniqueID;
										if (!this.nmB.disconnectingIDs.Contains(myPlayerUniqueID))
										{
											this.nmB.disconnectingIDs.Add(myPlayerUniqueID);
										}
									}
								}
							}
						}
						catch
						{
						}
					}
				}
				Debug.Log("Disconnecting Agent (2): " + disconnectingAgent);
			}
			if (disconnectingAgent != null && disconnectingAgent.clientQuitting)
			{
				waitTime = 4f;
			}
			waitTime += Time.deltaTime;
		}
		Debug.Log("Disconnecting Agent (Wait Time Over): " + disconnectingAgent);
		bool doReconnectMethod = false;
		if (doReconnectMethod)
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
					Debug.Log(string.Concat(new object[] { "About to DisconnectReal: ", conn, " - ", m }));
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
			Debug.Log(string.Concat(new object[] { "Disconnect: ", myPlayerUniqueID, " - ", flag, " - ", flag2 }));
		}
		this.nmB.dontDisconnectIDs.Remove(myPlayerUniqueID);
		this.nmB.disconnectingIDs.Remove(myPlayerUniqueID);
		if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion)
		{
			this.SetLobbyData("curPlayers", string.Empty + this.FindNumPlayers());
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
				break;
			}
		}
	}

	public void DisconnectReal(int i)
	{
		try
		{
			Agent agent = this.nmB.agentListSolid[i];
			Debug.Log(string.Concat(new object[] { "DisconnectReal ", agent, " - ", i }));
			if (agent == this.gc.playerAgent || agent.name == "Playerr" || agent.isPlayer == 1 || agent.localPlayer)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Host Disconnect Attempt? ",
					agent,
					" - ",
					this.gc.playerAgent,
					" - ",
					agent.isPlayer,
					" - ",
					agent.localPlayer
				}));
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
					Debug.Log("Player " + 1 + " = null");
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
					Debug.Log("Player " + 2 + " = null");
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
					Debug.Log("Player " + 3 + " = null");
					this.nmB.playerControllerIDList[3] = -1;
					this.nmB.timeSinceLastPing[3] = -1f;
					this.gc.playerAgent.objectMult.CallRpcClearPlayerData(4);
				}
				return;
			}
			Debug.Log(string.Concat(new object[] { agent.playerUniqueID, " - ", agent.playerColor, " - Disconnected" }));
			if (this.nmB.networkConnectionList[i] != null)
			{
			}
			this.nmB.networkConnectionList[i] = null;
			this.nmB.agentListSolid[i] = null;
			this.nmB.verifiedList[i] = false;
			Debug.Log("Player " + i + " = null");
			this.nmB.playerControllerIDList[i] = -1;
			this.nmB.timeSinceLastPing[i] = -1f;
			this.nmB.agentList.Remove(agent);
			this.gc.playerAgent.objectMult.CallRpcClearPlayerData(agent.playerColor);
			this.nmB.colorsAvailable[agent.playerColor - 1] = true;
			Debug.Log("Destroy Agent: " + agent);
			global::UnityEngine.Object.Destroy(agent.gameObject);
		}
		catch
		{
			try
			{
				this.nmB.networkConnectionList[i] = null;
				Debug.Log("Player " + i + " = null");
			}
			catch
			{
				Debug.LogError("networkConnectionList error: " + i);
			}
			try
			{
				this.nmB.agentListSolid[i] = null;
				Debug.Log("Player " + i + " = null");
			}
			catch
			{
				Debug.LogError("agentListSolid error: " + i);
			}
			try
			{
				this.nmB.verifiedList[i] = false;
				Debug.Log("verifiedList " + i + " = false");
			}
			catch
			{
				Debug.LogError("verifiedList error: " + i);
			}
			try
			{
				this.nmB.playerControllerIDList[i] = -1;
			}
			catch
			{
				Debug.LogError("playerControllerIDList error: " + i);
			}
			try
			{
				this.nmB.timeSinceLastPing[i] = -1f;
			}
			catch
			{
				Debug.LogError("timeSinceLastPing error: " + i);
			}
			try
			{
				this.gc.playerAgent.objectMult.CallRpcClearPlayerData(i + 1);
			}
			catch
			{
				Debug.LogError("RpcClearPlayerData error: " + i);
			}
			try
			{
				this.nmB.colorsAvailable[i] = true;
			}
			catch
			{
				Debug.LogError("colorsAvailable error: " + i);
			}
			try
			{
				Debug.Log("Remove Null");
				Agent agent2 = this.nmB.agentListSolid[i];
				if (agent2 == null)
				{
					while (this.nmB.agentList.Contains(null))
					{
						for (int k = 0; k < this.nmB.agentList.Count; k++)
						{
							if (this.nmB.agentList[k] == null)
							{
								this.nmB.agentList.Remove(this.nmB.agentList[k]);
								Debug.Log("Remove " + k);
								break;
							}
						}
					}
				}
				else
				{
					Debug.Log(string.Concat(new object[] { "Destroy Agent in DisconnectReal: ", agent2, " - ", agent2.playerColor }));
					global::UnityEngine.Object.Destroy(agent2.gameObject);
				}
			}
			catch
			{
				Debug.LogError("agentList error: " + i);
			}
			Debug.Log(i + 1 + " - Disconnected on Catch");
		}
		base.StartCoroutine(this.ExceedCheckLate());
	}

	private IEnumerator ExceedCheckLate()
	{
		yield return null;
		bool doesExceed = this.gc.unlocks.CharactersExceed();
		if (doesExceed != this.gc.sessionData.charactersExceed)
		{
			this.gc.playerAgent.objectMult.CallRpcCharactersExceed(doesExceed);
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
		}
		else
		{
			Debug.Log("DISCONNECTED FROM SERVER");
			if (!this.gc.menuGUI.titleScreen)
			{
				if (this.nmB.clientVerified)
				{
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					this.gc.loadLevel.QuitToMainMenu("WrongPassword");
				}
			}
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
			else
			{
				this.Callback_lobbyCreated.Unregister();
				this.Callback_lobbyList.Unregister();
				this.Callback_lobbyEnter.Unregister();
				this.Callback_lobbyInfo.Unregister();
			}
		}
		base.dontDestroyOnLoad = false;
		NetworkManagerExtra.networkManagerExtra = null;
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

	public override void OnDoneConnectingToFacilitator(ulong guid)
	{
		if (guid != 0UL)
		{
			Debug.Log("Facilitator connected");
		}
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
			this.StartHostAll(matchName, (uint)matchSize, true, matchPassword, 0, 0, 0);
		}
		else
		{
			if (this.matchMaker == null && !this.gc.debugMode)
			{
				this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
			}
			this.matchMaker.CreateMatch(matchName, (uint)matchSize, true, matchPassword, string.Empty, string.Empty, 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchCreate));
		}
	}

	public void CreateMatchSteam(string matchName, string hostPlayerName, int matchSize, string matchPassword)
	{
		this.nmB.savedMatchName = matchName;
		this.nmB.savedHostPlayerName = hostPlayerName;
		this.nmB.savedMatchPassword = matchPassword;
		this.nmB.savedMatchSize = matchSize;
		matchPassword = string.Empty;
		this.StartHostAll(matchName, (uint)matchSize, true, matchPassword, 0, 0, 0);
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
			this.StartClientAll(match, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchJoined), xID, 0, 0);
		}
		else
		{
			if (this.matchMaker == null && !this.gc.debugMode)
			{
				this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
			}
			this.matchMaker.JoinMatch(match.networkId, xID, string.Empty, string.Empty, 0, 0, new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchJoined));
		}
	}

	public void JoinMatchSteam(ulong matchSteam, string xID)
	{
		Debug.Log("JoinMatchSteam");
		ulong num = ulong.Parse(this.gc.steamGog.GetLobbyData(matchSteam, "matchID"));
		NetworkID networkID = (NetworkID)Convert.ToUInt64(num);
		Debug.Log("MATCHID: " + networkID);
		this.gc.SetDTest();
		ulong num2 = (ulong)long.Parse(this.gc.steamGog.GetLobbyData(matchSteam, "guid"));
		string lobbyData = this.gc.steamGog.GetLobbyData(matchSteam, "publicIP");
		string lobbyData2 = this.gc.steamGog.GetLobbyData(matchSteam, "internalIP");
		this.gc.xID = xID;
		xID = string.Empty;
		this.StartClientAll(lobbyData, lobbyData2, 0, num2, networkID, this.externalIPv6, base.getLocalIPv6(), new NetworkMatch.DataResponseDelegate<MatchInfo>(this.OnMatchJoined), xID, 0, 0);
	}

	public void JoinMatchConsole(int matchConsoleID, string myPassword)
	{
		Debug.Log("JoinMatchSteam");
		ulong num = ulong.Parse(this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "matchID"));
		NetworkID networkID = (NetworkID)Convert.ToUInt64(num);
		ulong num2 = (ulong)long.Parse(this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "guid"));
		string lobbyData = this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "publicIP");
		string lobbyData2 = this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "internalIP");
		this.gc.consoleFunctions.StartClient(lobbyData, lobbyData2, num2, networkID, this.externalIPv6, base.getLocalIPv6(), myPassword);
	}

	public void ListMatches()
	{
		Debug.Log("ListMatches");
		if (this.gc.consoleVersion)
		{
			this.gc.consoleFunctions.RequestLobbyList(this.gc.sessionDataBig.regionSetting);
		}
		else if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUWP && !this.gc.usingUNetMatchmaking)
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
			}
			else
			{
				this.gc.menuGUI.gameBrowserMessage.text = this.gc.nameDB.GetName("NotLoggedIntoSteam", "Interface");
			}
		}
		else if (base.GetComponent<NetworkMatch>() != null)
		{
			base.GetComponent<NetworkMatch>().ListMatches(0, 500, this.gc.menuGUI.multFilterSpecificTitle, false, 0, 0, new NetworkMatch.DataResponseDelegate<List<MatchInfoSnapshot>>(this.OnMatchList));
		}
		else
		{
			Coroutine coroutine = base.StartCoroutine(this.ListMatchesAfterTicks());
			this.myCoroutineList.Add(coroutine);
			this.myCoroutineNames.Add("ListMatchesAfterTicks");
		}
	}

	private IEnumerator ListMatchesAfterTicks()
	{
		Debug.Log("List Matches Late");
		while (base.GetComponent<NetworkMatch>() == null)
		{
			yield return null;
		}
		base.GetComponent<NetworkMatch>().ListMatches(0, 100, string.Empty, false, 0, 0, new NetworkMatch.DataResponseDelegate<List<MatchInfoSnapshot>>(this.OnMatchList));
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
			}
		}
		else
		{
			Debug.LogError("Create match failed: " + extendedInfo);
			this.gc.menuGUI.CreateMatchFailed(extendedInfo);
		}
	}

	public void SetLobbyData(string myKey, string myVal)
	{
		if (this.gc.consoleVersion)
		{
			this.gc.consoleFunctions.SetLobbyData(myKey, myVal);
		}
		else if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUNetMatchmaking)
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
		Debug.Log("OnLobbyCreatedGog " + id);
		this.nmB.myLobby = id;
		this.CreatedLobby();
	}

	public void CreatedLobby()
	{
		Debug.Log("OnLobbyCreated: " + this.externalIP);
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
		else if (this.nmB.savedMatchPassword != string.Empty && this.nmB.savedMatchPassword != null)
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
			this.SetLobbyData("mutator1", string.Empty);
		}
		if (this.gc.challenges.Count > 1)
		{
			this.SetLobbyData("mutator2", this.gc.challenges[1]);
		}
		else
		{
			this.SetLobbyData("mutator2", string.Empty);
		}
		if (this.gc.challenges.Count > 2)
		{
			this.SetLobbyData("mutator3", this.gc.challenges[2]);
		}
		else
		{
			this.SetLobbyData("mutator3", string.Empty);
		}
		if (this.gc.usingUNetMatchmaking)
		{
			if (this.gc.customCampaign)
			{
				this.SetLobbyData("customContent", string.Concat(new object[]
				{
					"Cmp#",
					this.gc.loadLevel.customCampaign.campaignName,
					"#",
					this.gc.loadLevel.customCampaign.versionNum
				}));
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
					string text2 = text;
					text = string.Concat(new object[] { text2, chunkPackData.chunkPackName, "#", chunkPackData.versionNum });
				}
				this.SetLobbyData("customContent", text);
			}
		}
		else if (this.gc.customCampaign)
		{
			this.SetLobbyData("customContent", string.Concat(new object[]
			{
				"Cmp^",
				this.gc.loadLevel.customCampaign.campaignName,
				"^",
				this.gc.loadLevel.customCampaign.versionNum
			}));
		}
		else if (this.gc.sessionDataBig.useCustomLevelChunks)
		{
			string text3 = "Cpk^";
			if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
			{
				text3 += "Y^";
			}
			else
			{
				text3 += "N^";
			}
			for (int j = 0; j < this.gc.loadLevel.chunkPacks.Count; j++)
			{
				ChunkPackData chunkPackData2 = this.gc.loadLevel.chunkPacks[j];
				if (j != 0)
				{
					text3 += "^";
				}
				string text2 = text3;
				text3 = string.Concat(new object[] { text2, chunkPackData2.chunkPackName, "^", chunkPackData2.versionNum });
			}
			this.SetLobbyData("customContent", text3);
		}
		Debug.Log("MATCHID: " + this.matchID);
		this.SetLobbyData("matchID", this.currentCreatedMatchInfo.networkId.ToString());
		this.SetLobbyData("guid", this.natHelper.guid.ToString());
		this.SetLobbyData("publicIP", this.externalIP);
		this.SetLobbyData("internalIP", this.hostInternalIP);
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
				string[] array = matches[i].name.Split(new char[] { '^' });
				if (array.Length < 2)
				{
					list.Add(matches[i]);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				matches.Remove(list[j]);
			}
			this.gc.menuGUI.ListMatches(matches);
		}
		else if (!success)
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
		Debug.Log("Found " + result.m_nLobbiesMatching + " lobbies!");
		if (result.m_nLobbiesMatching == 0U)
		{
			this.gc.menuGUI.gameBrowserMessage.text = this.gc.nameDB.GetName("NoGamesFound", "Interface");
		}
		else
		{
			this.gc.menuGUI.gameBrowserMessage.text = string.Empty;
			int num = 0;
			while ((long)num < (long)((ulong)result.m_nLobbiesMatching))
			{
				ulong lobbyByIndex = this.gc.steamGog.GetLobbyByIndex(num);
				this.lobbyIDS.Add(lobbyByIndex);
				this.gc.steamGog.RequestLobbyData(lobbyByIndex);
				num++;
			}
		}
	}

	public void OnGetLobbiesListGog(uint myCount)
	{
		this.matchesSteam.Clear();
		this.lobbyIDS.Clear();
		Debug.Log("Listing Matches (Steam)...");
		Debug.Log("Found " + myCount + " lobbies!");
		if (myCount == 0U)
		{
			this.gc.menuGUI.gameBrowserMessage.text = this.gc.nameDB.GetName("NoGamesFound", "Interface");
		}
		else
		{
			this.gc.menuGUI.gameBrowserMessage.text = string.Empty;
			int num = 0;
			while ((long)num < (long)((ulong)myCount))
			{
				ulong lobbyByIndex = this.gc.steamGog.GetLobbyByIndex(num);
				this.lobbyIDS.Add(lobbyByIndex);
				this.gc.steamGog.RequestLobbyData(lobbyByIndex);
				num++;
			}
		}
	}

	private void OnGetLobbyInfo(LobbyDataUpdate_t result)
	{
		for (int i = 0; i < this.lobbyIDS.Count; i++)
		{
			if (this.lobbyIDS[i] == result.m_ulSteamIDLobby && !this.matchesSteam.Contains(this.lobbyIDS[i]) && this.gc.steamGog.GetLobbyData(this.lobbyIDS[i], "version") != string.Empty)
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
			if (this.lobbyIDS[i] == id && !this.matchesSteam.Contains(this.lobbyIDS[i]) && this.gc.steamGog.GetLobbyData(this.lobbyIDS[i], "version") != string.Empty)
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
				NetworkClient networkClient = new NetworkClient();
				networkClient.RegisterHandler(32, new NetworkMessageDelegate(this.OnConnected));
				this.gc.menuGUI.checkForInternetConnectCoroutine = this.gc.menuGUI.StartCoroutine(this.gc.menuGUI.CheckForInternetConnect());
				this.myCoroutineList.Add(this.gc.menuGUI.checkForInternetConnectCoroutine);
				this.myCoroutineNames.Add("CheckForInternetConnect");
				base.StartClient(myMatchInfo);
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
		}
		else
		{
			Debug.Log("Failed to join lobby.");
		}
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
		}
		else
		{
			Debug.LogError("Destroy match failed " + extendedInfo);
		}
	}

	public void OnConnected(NetworkMessage msg)
	{
		Debug.Log("Connected!");
	}

	public void DisconnectEveryone()
	{
	}
}
