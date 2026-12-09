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

	public bool checkedFacilitator;

	public bool canAddPlayer;

	public bool isServerTest;

	public float timeInLevel;

	public bool clientVerified;

	public bool awoken;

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

	private bool addingPlayersNewLevel;

	private bool dontNeedVerification;

	public bool waitingForClientsToExitLevel;

	private List<NetworkConnection> replacedDisconnects = new List<NetworkConnection>();

	private List<NetworkConnection> replacementConnections = new List<NetworkConnection>();

	private List<MatchInfoSnapshot> matchList = new List<MatchInfoSnapshot>();

	public bool matchCreated;

	public MatchInfo currentCreatedMatchInfo;

	public bool usingNATTraversal;

	public string savedMatchName;

	public string savedHostPlayerName;

	public string savedMatchPassword;

	public int savedMatchSize;

	public ulong myLobby;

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
		this.checkedFacilitator = true;
		conn.RegisterHandler(global::MsgType.OtherTestMessage, new NetworkMessageDelegate(this.OnTestMessage));
		Coroutine coroutine = base.StartCoroutine(this.CheckIfClientConnected());
		this.myCoroutineList.Add(coroutine);
		this.myCoroutineNames.Add("CheckIfClientConnected1");
	}

	public void RealAwake()
	{
		this.gc = GameObject.Find("GameController").GetComponent<GameController>();
		base.connectionConfig.MaxSentMessageQueueSize = 256;
		base.connectionConfig.NetworkDropThreshold = 20;
		base.connectionConfig.PacketSize = 1400;
		this.currentCreatedMatchInfo = null;
		this.gc.sessionDataBig.usingSteam = true;
		this.useUnityMatchmaking = true;
		if (this.gc.freeVersion || this.gc.demoMode || this.gc.debugMode || this.gc.consoleVersion)
		{
			this.gc.sessionDataBig.usingSteam = false;
			if (!this.gc.consoleVersion)
			{
				this.useUnityMatchmaking = true;
			}
		}
		if (this.gc.sessionDataBig.usingSteam && this.gc.steamGog.Initialized())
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
		this.usingNATTraversal = true;
		if (!this.usingNATTraversal && !this.gc.consoleVersion && this.matchMaker == null && !this.gc.debugMode)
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
			this.colorsAvailable.Clear();
			this.agentListSolid.Clear();
			this.verifiedList.Clear();
			for (int i = 0; i < 4; i++)
			{
				this.colorsAvailable.Add(true);
				this.networkConnectionList.Add(null);
				this.agentListSolid.Add(null);
				this.verifiedList.Add(false);
				this.playerControllerIDList.Add(-1);
				this.timeSinceLastPing.Add(-1f);
				this.nextCharacter.Add(string.Empty);
				this.currentCharacter.Add(string.Empty);
				this.nextCharacterSuperSpecial.Add(false);
			}
			this.nextCharacter[0] = string.Empty;
			this.currentCharacter[0] = string.Empty;
			this.nextCharacterSuperSpecial[0] = false;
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
		this.playerNum = 0;
		this.currentNum = 0;
		this.waitingForClientsToExitLevel = false;
		this.agentList.Clear();
		for (int i = 0; i < this.timeSinceLastPing.Count; i++)
		{
			this.timeSinceLastPing[i] = 0f;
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
		this.disconnectingIDs.Clear();
		this.dontDisconnectIDs.Clear();
	}

	public void AddPlayersNewLevel()
	{
		foreach (NetworkConnection networkConnection in this.networkConnectionList)
		{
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
		while (!this.canAddPlayer)
		{
			yield return null;
		}
		this.canAddPlayer = false;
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
		Debug.Log("networkConnectionList: - " + this.networkConnectionList.Count);
		for (int i = 0; i < this.networkConnectionList.Count; i++)
		{
			Debug.Log("conn: " + this.networkConnectionList[i]);
		}
		bool foundPreviousConnection = false;
		for (int j = 0; j < this.networkConnectionList.Count; j++)
		{
			if (conn == this.networkConnectionList[j])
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
			for (int k = 0; k < this.networkConnectionList.Count; k++)
			{
				if (conn == this.networkConnectionList[k])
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
			if (this.agentListSolid[0] != null)
			{
				player = this.agentListSolid[0].gameObject;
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
			this.colorsAvailable[0] = false;
			Debug.Log(string.Concat(new object[] { "IsPlayer (Host): ", myAgent, " - ", myAgent.isPlayer }));
			myAgent.agentName = this.nextCharacter[0];
			myAgent.agentRealName = this.gc.nameDB.GetName(myAgent.agentName, "Agent");
			myAgent.canHaveSuperSpecialAbility = this.nextCharacterSuperSpecial[0];
			myAgent.GetComponent<ObjectMultAgent>().hostPlayer = true;
			this.currentNum++;
			this.networkConnectionList[0] = conn;
			this.playerControllerIDList[0] = playerControllerId;
			this.agentList.Add(myAgent);
			this.agentListSolid[0] = myAgent;
			this.verifiedList[0] = true;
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
			if (foundPreviousConnection && this.nextCharacter[myPlayerNum - 2] != string.Empty && this.nextCharacter[myPlayerNum - 2] != null)
			{
				agentType = this.nextCharacter[myPlayerNum - 2];
				superSpecial = this.nextCharacterSuperSpecial[myPlayerNum - 2];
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
				for (int j = 0; j < this.colorsAvailable.Count; j++)
				{
					if (this.colorsAvailable[j])
					{
						myPlayerColor = j + 1;
						this.colorsAvailable[j] = false;
						this.networkConnectionList[j] = conn;
						Debug.Log(string.Concat(new object[] { "Player ", j, " = ", conn }));
						this.playerControllerIDList[j] = playerControllerId;
						this.timeSinceLastPing[j] = -1f;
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
						this.colorsAvailable[num - 1] = false;
						this.networkConnectionList[num - 1] = conn;
						Debug.Log(string.Concat(new object[]
						{
							"Player ",
							num - 1,
							" = ",
							conn
						}));
						this.playerControllerIDList[num - 1] = playerControllerId;
						this.timeSinceLastPing[num - 1] = -1f;
					}
				}
			}
			if (this.gc.levelType != "HomeBase")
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
			if (this.agentListSolid[myPlayerColor - 1] != null)
			{
				usingOldPlayer = true;
			}
			Agent myAgent = this.gc.spawnerMain.SpawnAgent(startingPosition, agentType, myPlayerColor, superSpecial);
			this.gc.AddMultPlayerDetails(myAgent.gameObject, myAgent.playerColor + 1);
			Debug.Log(string.Concat(new object[] { "IsPlayer (Client): ", myAgent, " - ", myAgent.isPlayer, " - ", myPlayerColor, " - ", myAgent.UID }));
			this.agentList.Add(myAgent);
			this.agentListSolid[myPlayerColor - 1] = myAgent;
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
				ObjectMultAgent objectMultAgent = oma;
				string text = objectMultAgent.serverVersion;
				objectMultAgent.NetworkserverVersion = string.Concat(new object[]
				{
					text,
					"_Cmp_",
					this.gc.loadLevel.customCampaign.campaignName,
					"_",
					this.gc.loadLevel.customCampaign.versionNum
				});
			}
			else if (this.gc.sessionDataBig.useCustomLevelChunks)
			{
				ObjectMultAgent objectMultAgent2 = oma;
				objectMultAgent2.NetworkserverVersion = objectMultAgent2.serverVersion + "_Cpk_";
				if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
				{
					ObjectMultAgent objectMultAgent3 = oma;
					objectMultAgent3.NetworkserverVersion = objectMultAgent3.serverVersion + "Y_";
				}
				else
				{
					ObjectMultAgent objectMultAgent4 = oma;
					objectMultAgent4.NetworkserverVersion = objectMultAgent4.serverVersion + "N_";
				}
				for (int m = 0; m < this.gc.loadLevel.chunkPacks.Count; m++)
				{
					ChunkPackData chunkPackData = this.gc.loadLevel.chunkPacks[m];
					if (m != 0)
					{
						ObjectMultAgent objectMultAgent5 = oma;
						objectMultAgent5.NetworkserverVersion = objectMultAgent5.serverVersion + "_";
					}
					ObjectMultAgent objectMultAgent6 = oma;
					string text = objectMultAgent6.serverVersion;
					objectMultAgent6.NetworkserverVersion = string.Concat(new object[] { text, chunkPackData.chunkPackName, "_", chunkPackData.versionNum });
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
				this.networkConnectionList.Count
			}));
			List<NetworkConnection> clearConnections = new List<NetworkConnection>();
			try
			{
				for (int n = 0; n < NetworkServer.connections.Count; n++)
				{
					if (!this.networkConnectionList.Contains(NetworkServer.connections[n]))
					{
						clearConnections.Add(NetworkServer.connections[n]);
					}
				}
			}
			catch
			{
				Debug.LogError("ClearConnection List Error:");
			}
			for (int num2 = 0; num2 < clearConnections.Count; num2++)
			{
				try
				{
					Debug.LogError("ClearConnection Disconnect: " + clearConnections[num2].hostId);
				}
				catch
				{
					Debug.LogError("ClearConnection Disconnect Error: " + num2);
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
		this.waitingForClientsToExitLevel = true;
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
		this.waitingForClientsToExitLevel = false;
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
					this.networkConnectionList[this.gc.playerAgentList[j].playerColor - 1].Disconnect();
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
		for (int i = 0; i < this.networkConnectionList.Count; i++)
		{
			if (this.networkConnectionList[i] == oldConnection)
			{
				this.networkConnectionList[i] = newConnection;
				Debug.LogError(string.Concat(new object[] { "Replace with Punchthrough: ", i, " = ", newConnection }));
			}
		}
	}

	public override void OnServerDisconnect(NetworkConnection conn)
	{
		Debug.Log("OnServerDisconnect: " + conn);
		bool flag = true;
		if (this.usingNATTraversal)
		{
			NetworkConnection networkConnection = this.checkForAnotherConnectionFromTheSameClient(conn, ConnectionType.ANY);
			if (networkConnection != null)
			{
				flag = false;
				bool flag2 = false;
				for (int i = 0; i < this.networkConnectionList.Count; i++)
				{
					if (this.networkConnectionList[i] == conn)
					{
						this.networkConnectionList[i] = networkConnection;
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
		for (int i = 0; i < this.networkConnectionList.Count; i++)
		{
			if (conn == this.networkConnectionList[i])
			{
				try
				{
					foreach (Agent agent in this.agentList)
					{
						if (!(agent == this.gc.playerAgent))
						{
							if (agent.playerColor == i + 1 && agent != this.gc.playerAgent)
							{
								disconnectingAgent = agent;
								this.gc.playerAgent.objectMult.CallRpcDisconnectNotify(disconnectingAgent.playerUniqueID);
								myPlayerUniqueID = disconnectingAgent.playerUniqueID;
								if (!this.disconnectingIDs.Contains(myPlayerUniqueID))
								{
									this.disconnectingIDs.Add(myPlayerUniqueID);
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
			if (this.dontDisconnectIDs.Contains(myPlayerUniqueID))
			{
				waitTime = 4f;
			}
			else if (waitTime > 2f && !didSecondCheck)
			{
				didSecondCheck = true;
				for (int j = 0; j < this.networkConnectionList.Count; j++)
				{
					if (conn == this.networkConnectionList[j])
					{
						try
						{
							foreach (Agent agent2 in this.agentList)
							{
								if (!(agent2 == this.gc.playerAgent))
								{
									if (agent2.playerColor == j + 1 && agent2 != this.gc.playerAgent)
									{
										disconnectingAgent = agent2;
										this.gc.playerAgent.objectMult.CallRpcDisconnectNotify2(disconnectingAgent.playerUniqueID);
										myPlayerUniqueID = disconnectingAgent.playerUniqueID;
										if (!this.disconnectingIDs.Contains(myPlayerUniqueID))
										{
											this.disconnectingIDs.Add(myPlayerUniqueID);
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
		else if (this.dontDisconnectIDs.Contains(myPlayerUniqueID))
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
			for (int k = 0; k < this.networkConnectionList.Count; k++)
			{
				if (conn == this.networkConnectionList[k])
				{
					Debug.Log(string.Concat(new object[] { "About to DisconnectReal: ", conn, " - ", k }));
					flag = true;
					this.DisconnectReal(conn);
					break;
				}
			}
			bool flag2 = false;
			if (!flag)
			{
				Debug.Log("Connection was null");
				for (int l = 0; l < this.networkConnectionList.Count; l++)
				{
					if (this.networkConnectionList[l] == null && !this.colorsAvailable[l])
					{
						this.DisconnectReal(conn);
						flag2 = true;
						break;
					}
				}
			}
			Debug.Log(string.Concat(new object[] { "Disconnect: ", myPlayerUniqueID, " - ", flag, " - ", flag2 }));
		}
		this.dontDisconnectIDs.Remove(myPlayerUniqueID);
		this.disconnectingIDs.Remove(myPlayerUniqueID);
		if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion)
		{
			this.SetLobbyData("curPlayers", string.Empty + this.FindNumPlayers());
		}
		yield break;
	}

	public void DisconnectReal(NetworkConnection myNetworkConnection)
	{
		for (int i = 0; i < this.networkConnectionList.Count; i++)
		{
			if (this.networkConnectionList[i] == myNetworkConnection)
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
			Agent agent = this.agentListSolid[i];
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
					this.colorsAvailable[1] = true;
					this.networkConnectionList[1] = null;
					this.agentListSolid[1] = null;
					this.verifiedList[1] = false;
					Debug.Log("Player " + 1 + " = null");
					this.playerControllerIDList[1] = -1;
					this.timeSinceLastPing[1] = -1f;
					this.gc.playerAgent.objectMult.CallRpcClearPlayerData(2);
				}
				if (!list.Contains(3))
				{
					this.colorsAvailable[2] = true;
					this.networkConnectionList[2] = null;
					this.agentListSolid[2] = null;
					this.verifiedList[2] = false;
					Debug.Log("Player " + 2 + " = null");
					this.playerControllerIDList[2] = -1;
					this.timeSinceLastPing[2] = -1f;
					this.gc.playerAgent.objectMult.CallRpcClearPlayerData(3);
				}
				if (!list.Contains(4))
				{
					this.colorsAvailable[3] = true;
					this.networkConnectionList[3] = null;
					this.agentListSolid[3] = null;
					this.verifiedList[3] = false;
					Debug.Log("Player " + 3 + " = null");
					this.playerControllerIDList[3] = -1;
					this.timeSinceLastPing[3] = -1f;
					this.gc.playerAgent.objectMult.CallRpcClearPlayerData(4);
				}
				return;
			}
			Debug.Log(string.Concat(new object[] { agent.playerUniqueID, " - ", agent.playerColor, " - Disconnected" }));
			if (this.networkConnectionList[i] != null)
			{
			}
			this.networkConnectionList[i] = null;
			this.agentListSolid[i] = null;
			this.verifiedList[i] = false;
			Debug.Log("Player " + i + " = null");
			this.playerControllerIDList[i] = -1;
			this.timeSinceLastPing[i] = -1f;
			this.agentList.Remove(agent);
			this.gc.playerAgent.objectMult.CallRpcClearPlayerData(agent.playerColor);
			this.colorsAvailable[agent.playerColor - 1] = true;
			Debug.Log("Destroy Agent: " + agent);
			global::UnityEngine.Object.Destroy(agent.gameObject);
		}
		catch
		{
			try
			{
				this.networkConnectionList[i] = null;
				Debug.Log("Player " + i + " = null");
			}
			catch
			{
				Debug.LogError("networkConnectionList error: " + i);
			}
			try
			{
				this.agentListSolid[i] = null;
				Debug.Log("Player " + i + " = null");
			}
			catch
			{
				Debug.LogError("agentListSolid error: " + i);
			}
			try
			{
				this.verifiedList[i] = false;
				Debug.Log("verifiedList " + i + " = false");
			}
			catch
			{
				Debug.LogError("verifiedList error: " + i);
			}
			try
			{
				this.playerControllerIDList[i] = -1;
			}
			catch
			{
				Debug.LogError("playerControllerIDList error: " + i);
			}
			try
			{
				this.timeSinceLastPing[i] = -1f;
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
				this.colorsAvailable[i] = true;
			}
			catch
			{
				Debug.LogError("colorsAvailable error: " + i);
			}
			try
			{
				Debug.Log("Remove Null");
				Agent agent2 = this.agentListSolid[i];
				if (agent2 == null)
				{
					while (this.agentList.Contains(null))
					{
						for (int k = 0; k < this.agentList.Count; k++)
						{
							if (this.agentList[k] == null)
							{
								this.agentList.Remove(this.agentList[k]);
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
				if (this.clientVerified)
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
		for (int i = 0; i < this.networkConnectionList.Count; i++)
		{
			if (this.networkConnectionList[i] != null)
			{
				num++;
			}
		}
		return num;
	}

	public int FindNumPlayersMethod2()
	{
		int num = 0;
		for (int i = 0; i < this.colorsAvailable.Count; i++)
		{
			if (!this.colorsAvailable[i])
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
		if (this.usingNATTraversal || this.gc.consoleVersion)
		{
			NetworkServer.SetAllClientsNotReady();
		}
		this.StopHost();
		if ((this.usingNATTraversal || this.gc.consoleVersion) && this.matchMaker == null && !this.gc.debugMode)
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
		if ((this.usingNATTraversal || this.gc.consoleVersion) && this.matchMaker == null && !this.gc.debugMode)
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
						this.gc.steamGog.LeaveLobby(this.myLobby);
						this.myLobby = 0UL;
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
						this.gc.steamGog.LeaveLobby(this.myLobby);
						this.myLobby = 0UL;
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
		if (guid == 0UL)
		{
			Debug.Log("Failed to connect to Facilitator");
		}
		else
		{
			Debug.Log("Facilitator connected");
		}
	}

	public void SetupNewNatHelper()
	{
	}

	public void CreateMatch(string matchName, int matchSize, string matchPassword)
	{
		if (this.usingNATTraversal)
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
		this.savedMatchName = matchName;
		this.savedHostPlayerName = hostPlayerName;
		this.savedMatchPassword = matchPassword;
		this.savedMatchSize = matchSize;
		matchPassword = string.Empty;
		this.StartHostAll(matchName, (uint)matchSize, true, matchPassword, 0, 0, 0);
	}

	public void CreateMatchConsole(string matchName, string hostPlayerName, int matchSize, string matchPassword)
	{
		this.savedMatchName = matchName;
		this.savedHostPlayerName = hostPlayerName;
		this.savedMatchPassword = matchPassword;
		this.savedMatchSize = matchSize;
		this.gc.consoleFunctions.StartHost(matchName, matchSize, matchPassword);
	}

	public void JoinMatch(MatchInfoSnapshot match, string xID)
	{
		this.gc.xID = xID;
		if (this.usingNATTraversal)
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
		else if (this.gc.sessionDataBig.usingSteam)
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
			base.GetComponent<NetworkMatch>().ListMatches(0, 100, string.Empty, false, 0, 0, new NetworkMatch.DataResponseDelegate<List<MatchInfoSnapshot>>(this.OnMatchList));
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
			this.matchCreated = false;
			this.currentCreatedMatchInfo = null;
		}
	}

	public override void OnMatchCreate(bool success, string extendedInfo, MatchInfo myMatchInfo)
	{
		Debug.Log("OnMatchCreate: " + extendedInfo);
		if (this.usingNATTraversal || this.gc.consoleVersion)
		{
			base.OnMatchCreate(success, extendedInfo, myMatchInfo);
		}
		if (success)
		{
			Debug.Log("Create match succeeded");
			this.matchCreated = true;
			if (!this.usingNATTraversal && !this.gc.consoleVersion)
			{
				NetworkServer.Listen(myMatchInfo, 9000);
				Utility.SetAccessTokenForNetwork(myMatchInfo.networkId, myMatchInfo.accessToken);
			}
			this.currentCreatedMatchInfo = myMatchInfo;
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.CreateLobby(this.savedMatchSize);
			}
			else if (this.gc.sessionDataBig.usingSteam)
			{
				this.gc.steamGog.CreateLobby(this.savedMatchSize);
			}
			this.gc.menuGUI.checkForHostStartedCoroutine = this.gc.menuGUI.StartCoroutine(this.gc.menuGUI.CheckForHostStarted());
			this.myCoroutineList.Add(this.gc.menuGUI.checkForHostStartedCoroutine);
			this.myCoroutineNames.Add("CheckForHostStarted");
			if (!this.usingNATTraversal && !this.gc.consoleVersion)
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
		else if (this.gc.sessionDataBig.usingSteam)
		{
			this.gc.steamGog.SetLobbyData(this.myLobby, myKey, myVal);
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
		this.myLobby = result.m_ulSteamIDLobby;
		this.CreatedLobby();
	}

	public void OnLobbyCreatedGog(ulong id)
	{
		Debug.Log("OnLobbyCreatedGog " + id);
		this.myLobby = id;
		this.CreatedLobby();
	}

	public void CreatedLobby()
	{
		Debug.Log("OnLobbyCreated: " + this.externalIP);
		this.SetLobbyData("ping", this.gc.sessionDataBig.fakePing);
		this.SetLobbyData("port", base.networkPort.ToString());
		this.SetLobbyData("name", this.savedMatchName);
		this.SetLobbyData("hostName", this.savedHostPlayerName);
		this.SetLobbyData("version", this.gc.version);
		this.SetLobbyData("curPlayers", "1");
		this.SetLobbyData("maxPlayers", this.savedMatchSize.ToString());
		if (this.gc.consoleVersion)
		{
			this.SetLobbyData("password", this.savedMatchPassword);
		}
		else if (this.savedMatchPassword != string.Empty && this.savedMatchPassword != null)
		{
			this.SetLobbyData("password", "x");
		}
		else
		{
			this.SetLobbyData("password", this.savedMatchPassword);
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
		if (this.gc.customCampaign)
		{
			this.SetLobbyData("customContent", string.Concat(new object[]
			{
				"Cmp_",
				this.gc.loadLevel.customCampaign.campaignName,
				"_",
				this.gc.loadLevel.customCampaign.versionNum
			}));
		}
		else if (this.gc.sessionDataBig.useCustomLevelChunks)
		{
			string text = "Cpk_";
			if (this.gc.sessionDataBig.useOnlyChunkPackChunks)
			{
				text += "Y_";
			}
			else
			{
				text += "N_";
			}
			for (int i = 0; i < this.gc.loadLevel.chunkPacks.Count; i++)
			{
				ChunkPackData chunkPackData = this.gc.loadLevel.chunkPacks[i];
				if (i != 0)
				{
					text += "_";
				}
				string text2 = text;
				text = string.Concat(new object[] { text2, chunkPackData.chunkPackName, "_", chunkPackData.versionNum });
			}
			this.SetLobbyData("customContent", text);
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
		if (this.usingNATTraversal || this.gc.consoleVersion)
		{
			base.OnMatchJoined(success, extendedInfo, myMatchInfo);
		}
		if (success)
		{
			Debug.Log("Join match succeeded");
			if (this.matchCreated)
			{
				Debug.LogWarning("Match already set up, aborting...");
				return;
			}
			if (!this.usingNATTraversal && !this.gc.consoleVersion)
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
		this.myLobby = result.m_ulSteamIDLobby;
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
		this.myLobby = id;
	}

	public new void OnDestroyMatch(bool success, string extendedInfo)
	{
		if (this.usingNATTraversal || this.gc.consoleVersion)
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
