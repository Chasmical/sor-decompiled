using System;
using System.Collections;
using System.Collections.Generic;
using Epic.OnlineServices.Lobby;
using kcp2k;
using Mirror;
using Steamworks;
using UnityEngine;

public class NetworkManagerUWP : NetworkManager
{
	public static NetworkManagerUWP networkManagerUWP;

	public NetworkManagerB nmB;

	private GameController gc;

	public int playerNum;

	public int currentNum;

	public EOSLobbyExtra eosLobby;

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

	private List<LobbyDetails> matchesEos = new List<LobbyDetails>();

	private List<ulong> matchesSteam = new List<ulong>();

	public override void OnServerConnect(NetworkConnectionToClient conn)
	{
		base.OnServerConnect(conn);
		Debug.Log("*** SERVER CONNECTED ***");
		Debug.Log("Create match succeeded");
		this.nmB.matchCreated = true;
		if (!this.nmB.usingNATTraversal)
		{
			bool consoleVersion = this.gc.consoleVersion;
		}
		if (this.gc.consoleVersion)
		{
			this.gc.consoleFunctions.CreateLobby(this.nmB.savedMatchSize);
		}
		else if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUNetMatchmaking)
		{
			this.gc.steamGog.CreateLobby(this.nmB.savedMatchSize);
		}
		if (this.gc.sessionDataBig.multGameType == "Internet")
		{
			this.gc.menuGUI.checkForHostStartedCoroutine = this.gc.StartCoroutine(this.gc.menuGUI.CheckForHostStarted());
			this.myCoroutineList.Add(this.gc.menuGUI.checkForHostStartedCoroutine);
			this.myCoroutineNames.Add("CheckForHostStarted");
		}
		if (!this.nmB.usingNATTraversal)
		{
			bool consoleVersion2 = this.gc.consoleVersion;
		}
	}

	public override void OnClientConnect()
	{
		base.OnClientConnect();
		Debug.Log("ONCLIENTCONNECT");
		this.nmB.checkedFacilitator = true;
		Coroutine coroutine = base.StartCoroutine(this.CheckIfClientConnected());
		this.myCoroutineList.Add(coroutine);
		this.myCoroutineNames.Add("CheckIfClientConnected1");
	}

	public void RealAwake()
	{
		this.gc = GameObject.Find("GameController").GetComponent<GameController>();
		this.eosLobby = base.GetComponent<EOSLobbyExtra>();
		this.nmB = base.GetComponent<NetworkManagerB>();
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
		bool flag = false;
		Debug.Log("NetworkManager: Awake (First)");
		if (!this.gc.debugMode && !this.gc.usingUWP && !this.gc.usingGDK)
		{
			bool usingUNetMatchmaking = this.gc.usingUNetMatchmaking;
		}
		if (!this.gc.multiplayerMode && (this.gc.sessionData.gotData || this.gc.debugMode || this.gc.sessionDataBig.startedGame))
		{
			Debug.Log("NetworkManager Destroy");
			flag = true;
			Object.Destroy(base.gameObject);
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
				this.nmB.playerControllerIDList.Add(0U);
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
			Object.Destroy(base.gameObject);
		}
		this.awoken = true;
		if (!flag)
		{
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.InitializeMultiplayer();
				return;
			}
			if (this.gc.sessionDataBig.usingSteam || this.gc.usingGDK)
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
			if (!this.gc.serverPlayer && NetworkClient.active)
			{
				if (NetworkClient.isConnected && !previousConnected)
				{
					Debug.Log("(Check) Client Connected");
					previousConnected = true;
					myTimer = 0f;
				}
				else if (!NetworkClient.isConnected)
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

	public void SetPort(string myPort)
	{
		if (this.gc.useKCPTransport || this.gc.useKCPTransportSim)
		{
			base.GetComponent<KcpTransport>().Port = (ushort)int.Parse(myPort);
		}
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
			NetworkConnectionToClient networkConnectionToClient = this.nmB.networkConnectionList[i];
			this.addingPlayersNewLevel = true;
			this.dontNeedVerification = true;
			this.OnServerAddPlayer(networkConnectionToClient);
		}
	}

	public override void OnServerAddPlayer(NetworkConnectionToClient conn)
	{
		Debug.Log("OnServerAddPlayer: " + ((conn != null) ? conn.ToString() : null));
		bool flag = true;
		if (this.dontNeedVerification)
		{
			flag = false;
		}
		this.dontNeedVerification = false;
		this.gc = GameController.gameController;
		if (this.playerNum == 0 && this.gc.menuGUI.startingGame)
		{
			Coroutine coroutine = base.StartCoroutine(this.OnServerAddPlayer2(conn, flag));
			if (coroutine != null)
			{
				this.myCoroutineList.Add(coroutine);
				this.myCoroutineNames.Add("OnServerAddPlayer2");
				return;
			}
		}
		else
		{
			Coroutine coroutine = base.StartCoroutine(this.OnServerAddPlayer3(conn, flag));
			if (coroutine != null)
			{
				this.myCoroutineList.Add(coroutine);
				this.myCoroutineNames.Add("OnServerAddPlayer3");
			}
		}
	}

	private IEnumerator OnServerAddPlayer2(NetworkConnectionToClient conn, bool verifyPlayer)
	{
		Debug.Log("OnServerAddPlayer2: " + ((conn != null) ? conn.ToString() : null));
		while (!this.nmB.canAddPlayer)
		{
			yield return null;
		}
		this.nmB.canAddPlayer = false;
		this.OnServerAddPlayer2_2(conn, verifyPlayer);
		yield break;
	}

	public void OnServerAddPlayer2_2(NetworkConnectionToClient conn, bool verifyPlayer)
	{
		Coroutine coroutine = base.StartCoroutine(this.OnServerAddPlayer3(conn, verifyPlayer));
		this.myCoroutineList.Add(coroutine);
		this.myCoroutineNames.Add("OnServerAddPlayer3");
	}

	private IEnumerator OnServerAddPlayer3(NetworkConnectionToClient conn, bool verifyPlayer)
	{
		Debug.Log("OnServerAddPlayer3: " + ((conn != null) ? conn.ToString() : null));
		Debug.Log("ADDED PLAYER");
		Debug.Log(this.playerNum.ToString() + " - " + ((conn != null) ? conn.ToString() : null));
		Debug.Log("networkConnectionList: - " + this.nmB.networkConnectionList.Count.ToString());
		for (int i = 0; i < this.nmB.networkConnectionList.Count; i++)
		{
			string text = "conn: ";
			NetworkConnectionToClient networkConnectionToClient = this.nmB.networkConnectionList[i];
			Debug.Log(text + ((networkConnectionToClient != null) ? networkConnectionToClient.ToString() : null));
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
		if (this.playerNum == 0 && conn.GetType() == typeof(NetworkConnection))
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
				player = Object.Instantiate<GameObject>(this.playerPrefab, new Vector3(7f, 1f, 0f), Quaternion.Euler(0f, 0f, 270f));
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
			if (!usingOldPlayer)
			{
				NetworkServer.AddPlayerForConnection(conn, player);
				yield return null;
			}
			else
			{
				myAgent.objectMultAgent.OnStartLocalPlayer();
				myAgent.objectMultAgent.RpcDoOnStartHost();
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
					NetworkServer.AddPlayerForConnection(conn, player);
					yield return null;
					yield return new WaitForSeconds(1f);
				}
			}
			this.nmB.networkConnectionList[0] = conn;
			this.nmB.playerControllerIDList[0] = conn.identity.assetId;
			this.nmB.agentList.Add(myAgent);
			this.nmB.agentListSolid[0] = myAgent;
			this.nmB.verifiedList[0] = true;
			this.gc.findFloorName();
			bool usingUNetMatchmaking = this.gc.usingUNetMatchmaking;
			if (this.gc.sessionDataBig.usingSteam || this.gc.usingGDK || this.gc.consoleVersion)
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
			this.OnServerAddPlayer3_2(conn, flag, this.playerNum, verifyPlayer);
		}
		yield break;
	}

	public void OnServerAddPlayer3_2(NetworkConnectionToClient conn, bool foundPreviousConnection, int myPlayerNum, bool verifyPlayer)
	{
		Coroutine coroutine = base.StartCoroutine(this.WaitUntilLoadComplete(conn, foundPreviousConnection, this.playerNum, verifyPlayer));
		this.myCoroutineList.Add(coroutine);
		this.myCoroutineNames.Add("WaitUntilLoadComplete");
	}

	private IEnumerator WaitUntilLoadComplete(NetworkConnectionToClient conn, bool foundPreviousConnection, int myPlayerNum, bool verifyPlayer)
	{
		Debug.Log(string.Concat(new string[]
		{
			"Network WaitUntilLoadComplete: ",
			(conn != null) ? conn.ToString() : null,
			" - ",
			foundPreviousConnection.ToString(),
			" - ",
			myPlayerNum.ToString()
		}));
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
				string text2 = ((conn != null) ? conn.ToString() : null);
				string text3 = " - ";
				NetworkConnection networkConnection = this.replacementConnections[i];
				Debug.Log(text + text2 + text3 + ((networkConnection != null) ? networkConnection.ToString() : null));
				this.replacedDisconnects.Remove(this.replacedDisconnects[i]);
				this.replacementConnections.Remove(this.replacementConnections[i]);
				break;
			}
		}
		Debug.Log(string.Concat(new string[]
		{
			"Network WaitUntilLoadComplete2: ",
			(conn != null) ? conn.ToString() : null,
			" - ",
			foundPreviousConnection.ToString(),
			" - ",
			myPlayerNum.ToString()
		}));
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
			int setIdentityLate = -1;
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
						Debug.Log("Player " + j.ToString() + " = " + ((conn != null) ? conn.ToString() : null));
						setIdentityLate = j;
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
						Debug.Log("Player " + (num - 1).ToString() + " = " + ((conn != null) ? conn.ToString() : null));
						setIdentityLate = num - 1;
						this.nmB.timeSinceLastPing[num - 1] = -1f;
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
			string[] array = new string[8];
			array[0] = "IsPlayer (Client): ";
			int num2 = 1;
			Agent agent2 = agent;
			array[num2] = ((agent2 != null) ? agent2.ToString() : null);
			array[2] = " - ";
			array[3] = agent.isPlayer.ToString();
			array[4] = " - ";
			array[5] = myPlayerColor.ToString();
			array[6] = " - ";
			array[7] = agent.UID.ToString();
			Debug.Log(string.Concat(array));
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
				NetworkServer.AddPlayerForConnection(conn, agent.gameObject);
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
				agent.objectMult.RpcDoOnStartClient(startingPosition);
			}
			if (setIdentityLate != -1)
			{
				this.nmB.playerControllerIDList[setIdentityLate] = conn.identity.assetId;
			}
			Debug.Log("HOSTID: " + NetworkServer.connections.Count.ToString() + " - " + this.nmB.networkConnectionList.Count.ToString());
			if (verifyPlayer)
			{
				agent.dontRetrieveSessionData = true;
			}
			if (this.gc.sessionDataBig.usingSteam || this.gc.usingGDK || this.gc.consoleVersion)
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

	public override void OnClientNotReady()
	{
		Debug.Log("CLIENT NOT READY");
		base.OnClientNotReady();
	}

	public override void OnClientSceneChanged()
	{
		Debug.Log("CLIENT SCENE CHANGED");
	}

	public override void OnServerDisconnect(NetworkConnectionToClient conn)
	{
		Debug.Log("OnServerDisconnect: " + ((conn != null) ? conn.ToString() : null));
		if (true)
		{
			string[] array = new string[6];
			array[0] = "Start Disconnect: ";
			array[1] = ((conn != null) ? conn.ToString() : null);
			array[2] = " - ";
			array[3] = conn.ToString().Contains("channel count: 0").ToString();
			array[4] = " - ";
			int num = 5;
			NetworkIdentity identity = conn.identity;
			array[num] = ((identity != null) ? identity.ToString() : null);
			Debug.Log(string.Concat(array));
			if (conn.identity != null)
			{
				Agent component = conn.identity.GetComponent<Agent>();
				if (component != null)
				{
					component.playerDisconnecting = true;
					component.objectMultPlayfield.StopAllGiveClientControl();
				}
			}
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
							this.gc.playerAgent.objectMult.RpcDisconnectNotify(disconnectingAgent.playerUniqueID);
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
									this.gc.playerAgent.objectMult.RpcDisconnectNotify2(disconnectingAgent.playerUniqueID);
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
			this.gc.playerAgent.objectMult.RpcSuccessfulReconnect(myPlayerUniqueID, 1);
		}
		else if (this.nmB.dontDisconnectIDs.Contains(myPlayerUniqueID))
		{
			Debug.Log("Reconnect: " + myPlayerUniqueID);
			if (disconnectingAgent != null)
			{
				disconnectingAgent.playerDisconnecting = false;
				this.gc.playerAgent.objectMult.RpcSuccessfulReconnect(myPlayerUniqueID, 2);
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
		if (this.gc.sessionDataBig.usingSteam || this.gc.usingGDK || this.gc.consoleVersion)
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
					this.nmB.playerControllerIDList[1] = 0U;
					this.nmB.timeSinceLastPing[1] = -1f;
					this.gc.playerAgent.objectMult.RpcClearPlayerData(2);
				}
				if (!list.Contains(3))
				{
					this.nmB.colorsAvailable[2] = true;
					this.nmB.networkConnectionList[2] = null;
					this.nmB.agentListSolid[2] = null;
					this.nmB.verifiedList[2] = false;
					Debug.Log("Player " + 2.ToString() + " = null");
					this.nmB.playerControllerIDList[2] = 0U;
					this.nmB.timeSinceLastPing[2] = -1f;
					this.gc.playerAgent.objectMult.RpcClearPlayerData(3);
				}
				if (!list.Contains(4))
				{
					this.nmB.colorsAvailable[3] = true;
					this.nmB.networkConnectionList[3] = null;
					this.nmB.agentListSolid[3] = null;
					this.nmB.verifiedList[3] = false;
					Debug.Log("Player " + 3.ToString() + " = null");
					this.nmB.playerControllerIDList[3] = 0U;
					this.nmB.timeSinceLastPing[3] = -1f;
					this.gc.playerAgent.objectMult.RpcClearPlayerData(4);
				}
				return;
			}
			Debug.Log(agent.playerUniqueID + " - " + agent.playerColor.ToString() + " - Disconnected");
			NetworkConnectionToClient networkConnectionToClient = this.nmB.networkConnectionList[i];
			this.nmB.networkConnectionList[i] = null;
			this.nmB.agentListSolid[i] = null;
			this.nmB.verifiedList[i] = false;
			Debug.Log("Player " + i.ToString() + " = null");
			this.nmB.playerControllerIDList[i] = 0U;
			this.nmB.timeSinceLastPing[i] = -1f;
			this.nmB.agentList.Remove(agent);
			this.gc.playerAgent.objectMult.RpcClearPlayerData(agent.playerColor);
			this.nmB.colorsAvailable[agent.playerColor - 1] = true;
			string text2 = "Destroy Agent: ";
			Agent agent4 = agent;
			Debug.Log(text2 + ((agent4 != null) ? agent4.ToString() : null));
			Object.Destroy(agent.gameObject);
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
				this.nmB.playerControllerIDList[i] = 0U;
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
				this.gc.playerAgent.objectMult.RpcClearPlayerData(i + 1);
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
					Object.Destroy(agent5.gameObject);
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
			this.gc.playerAgent.objectMult.RpcCharactersExceed(flag);
		}
		yield break;
	}

	public override void OnClientDisconnect()
	{
		Debug.Log("---------------------------OnClientDisconnect");
		base.OnClientDisconnect();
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
		if (!this.gc.menuGUI.titleScreen && !this.gc.menuGUI.quittingGame)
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
		base.StopHost();
		this.DestroyNetworkManager(true);
	}

	public void StopClientingExtra()
	{
		Debug.Log("StopClientingExtra");
		NetworkClient.Shutdown();
		try
		{
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.LeaveLobby();
			}
			else if (this.gc.sessionDataBig.usingSteam || this.gc.usingGDK)
			{
				try
				{
					if (this.gc.usingEosMatchmaking)
					{
						string text = "LeaveLobby: ";
						EOSLobbyExtra eoslobbyExtra = this.eosLobby;
						Debug.LogError(text + ((eoslobbyExtra != null) ? eoslobbyExtra.ToString() : null));
						if (this.eosLobby != null)
						{
							this.eosLobby.LeaveLobby();
						}
						this.nmB.myLobby = 0UL;
					}
					else if (this.gc.steamGog.Initialized())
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
					Object.Destroy(this.gc.playerAgentList[i].gameObject);
				}
			}
			catch
			{
			}
		}
		try
		{
			Object.Destroy(this.gc.playerAgent.gameObject);
		}
		catch
		{
		}
		this.DestroyNetworkManager(false);
	}

	public void DestroyNetworkManager(bool managerIsHost)
	{
		Debug.Log("DestroyNetworkManager");
		if (this.gc.sessionDataBig.usingSteam || this.gc.usingGDK || this.gc.consoleVersion)
		{
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.LeaveLobby();
			}
			else if (managerIsHost)
			{
				try
				{
					if (this.gc.usingEosMatchmaking)
					{
						if (this.eosLobby != null)
						{
							this.eosLobby.LeaveLobby();
						}
						this.nmB.myLobby = 0UL;
					}
					else if (this.gc.steamGog.Initialized())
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
		this.dontDestroyOnLoad = false;
		NetworkManagerUWP.networkManagerUWP = null;
		Object.Destroy(base.gameObject);
	}

	public void StopHost_Old()
	{
		Debug.Log("StopHost");
		this.OnStopHost();
		base.StopClient();
		base.StopServer();
	}

	public void StopServer_Old()
	{
		Debug.Log("StopHost");
		if (!NetworkServer.active)
		{
			return;
		}
		Debug.Log("StopHost2");
		this.OnStopServer();
		NetworkServer.Shutdown();
	}

	public void StopClient_Old()
	{
		Debug.Log("StopClient");
		this.OnStopClient();
		if (NetworkClient.active)
		{
			NetworkClient.Disconnect();
			NetworkClient.Shutdown();
		}
		NetworkClient.DestroyAllClientObjects();
	}

	private void OnTestMessage(NetworkMessage netMsg)
	{
		Debug.Log("Received test message");
	}

	public override void OnServerReady(NetworkConnectionToClient conn)
	{
		base.OnServerReady(conn);
	}

	public void SetupNewNatHelper()
	{
	}

	public void CreateMatch(string matchName, string hostPlayerName, int matchSize, string matchPassword, string customCampaign)
	{
		Debug.LogError(string.Concat(new string[]
		{
			"CreateMatch: matchName: ",
			matchName,
			" - hostPlayerName: ",
			hostPlayerName,
			" - matchSize: ",
			matchSize.ToString(),
			" - matchPassword: ",
			matchPassword,
			" - customCampaign: ",
			customCampaign
		}));
		this.nmB.savedMatchName = matchName;
		this.nmB.savedHostPlayerName = hostPlayerName;
		this.nmB.savedMatchPassword = matchPassword;
		this.nmB.savedMatchSize = matchSize;
		this.nmB.savedCustomCampaign = customCampaign;
		if (this.nmB.usingNATTraversal)
		{
			this.SetupNewNatHelper();
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
			this.gc.multiplayerMode = true;
			this.createMatchAttempt++;
			if (matchPassword == "" || matchPassword == null)
			{
				matchPassword = "o";
			}
			else
			{
				matchPassword = "x";
			}
			if (customCampaign == "" || customCampaign == "")
			{
				customCampaign = "o";
			}
			this.eosLobby.CreateLobby((uint)matchSize, LobbyPermissionLevel.Publicadvertised, false, new AttributeData[]
			{
				new AttributeData
				{
					Key = "hostPlayerName",
					Value = hostPlayerName
				},
				new AttributeData
				{
					Key = "matchName",
					Value = matchName
				},
				new AttributeData
				{
					Key = "matchPassword",
					Value = matchPassword
				},
				new AttributeData
				{
					Key = "gameCode",
					Value = "123"
				},
				new AttributeData
				{
					Key = "customCampaign",
					Value = customCampaign
				},
				new AttributeData
				{
					Key = "versionNum",
					Value = this.gc.version
				}
			});
		}
	}

	public void CreateMatchSteam(string matchName, string hostPlayerName, int matchSize, string matchPassword)
	{
		this.nmB.savedMatchName = matchName;
		this.nmB.savedHostPlayerName = hostPlayerName;
		this.nmB.savedMatchPassword = matchPassword;
		this.nmB.savedMatchSize = matchSize;
		matchPassword = "";
		base.StartHost();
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
			base.StartClient();
		}
	}

	public void JoinMatchEos(LobbyDetails matchEos, string xID)
	{
		Debug.Log("JoinMatchEos");
		this.gc.xID = xID;
		this.eosLobby.JoinLobby(matchEos, null, false);
	}

	public void JoinMatchSteam(ulong matchSteam, string xID)
	{
		Debug.Log("JoinMatchSteam");
		ulong.Parse(this.gc.steamGog.GetLobbyData(matchSteam, "matchID"));
		this.gc.SetDTest();
		long.Parse(this.gc.steamGog.GetLobbyData(matchSteam, "guid"));
		this.gc.steamGog.GetLobbyData(matchSteam, "publicIP");
		this.gc.steamGog.GetLobbyData(matchSteam, "internalIP");
		this.gc.xID = xID;
		xID = "";
	}

	public void JoinMatchConsole(int matchConsoleID, string myPassword)
	{
		Debug.Log("JoinMatchSteam");
		ulong.Parse(this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "matchID"));
		long.Parse(this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "guid"));
		this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "publicIP");
		this.gc.consoleFunctions.GetLobbyData(matchConsoleID, "internalIP");
		this.gc.consoleFunctions.StartClient("", "", 0UL, "", "", myPassword);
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
			if (this.gc.usingEosMatchmaking)
			{
				this.eosLobby.FindLobbies(100U, null);
				return;
			}
			if (!(base.GetComponent<global::NetworkMatch>() != null))
			{
				Coroutine coroutine = base.StartCoroutine(this.ListMatchesAfterTicks());
				this.myCoroutineList.Add(coroutine);
				this.myCoroutineNames.Add("ListMatchesAfterTicks");
			}
			return;
		}
	}

	private IEnumerator ListMatchesAfterTicks()
	{
		Debug.Log("List Matches Late");
		while (base.GetComponent<global::NetworkMatch>() == null)
		{
			yield return null;
		}
		yield break;
	}

	public void DestroyMatch()
	{
		Debug.Log("DestroyMatch");
		if (this.gc.usingEosMatchmaking)
		{
			if (this.eosLobby != null)
			{
				this.eosLobby.LeaveLobby();
				Debug.Log("DestroyMatch2");
				return;
			}
		}
		else if (this.currentCreatedMatchInfo != null)
		{
			Debug.Log("DestroyMatch2");
			this.nmB.matchCreated = false;
			this.currentCreatedMatchInfo = null;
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

	public void OnFoundLobbiesEos(List<LobbyDetails> foundLobbies)
	{
		this.matchesEos.Clear();
		this.gc.menuGUI.findingMatches = false;
		Debug.Log("Listing Matches (Eos)...");
		Debug.Log("Found " + foundLobbies.Count.ToString() + " lobbies!");
		if (foundLobbies.Count == 0)
		{
			this.gc.menuGUI.gameBrowserMessage.text = this.gc.nameDB.GetName("NoGamesFound", "Interface");
			return;
		}
		this.gc.menuGUI.gameBrowserMessage.text = "";
		bool flag = false;
		for (int i = 0; i < foundLobbies.Count; i++)
		{
			this.matchesEos.Add(foundLobbies[i]);
			if (this.gc.menuGUI.ListIndividualMatchEos(foundLobbies[i], this.matchesEos.Count - 1))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			this.gc.menuGUI.gameBrowserMessage.text = this.gc.nameDB.GetName("NoGamesFound", "Interface");
		}
	}

	public void OnMatchList(bool success, string extendedInfo, List<MatchInfoSnapshot> matches)
	{
		if (success)
		{
			List<MatchInfoSnapshot> list = new List<MatchInfoSnapshot>();
			for (int i = 0; i < matches.Count; i++)
			{
				if (matches[i].name.Split('^', StringSplitOptions.None).Length < 2)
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
		this.gc.menuGUI.findingMatches = false;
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
		this.gc.menuGUI.findingMatches = false;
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

	public void OnMatchJoined(bool success, string extendedInfo, MatchInfo myMatchInfo)
	{
	}

	public void OnMatchJoinedEos()
	{
		Debug.Log("Join match succeeded");
		this.nmB.checkedFacilitator = true;
		if (this.gc.sessionDataBig.multGameType == "Internet")
		{
			this.gc.menuGUI.checkForInternetConnectCoroutine = this.gc.StartCoroutine(this.gc.menuGUI.CheckForInternetConnect());
			this.myCoroutineList.Add(this.gc.menuGUI.checkForInternetConnectCoroutine);
			this.myCoroutineNames.Add("CheckForInternetConnect");
		}
		base.StartClient();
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

	public void OnDestroyMatch(bool success, string extendedInfo)
	{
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
