using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 0, sendInterval = 0.1f)]
public class ObjectMultAgent : ObjectMult
{
	public Agent netAgent;

	public bool doRefresh;

	[SerializeField]
	private int visRadius = 18;

	[SerializeField]
	private float visUpdateInterval = 1000f;

	private CircleCollider2D myCollider;

	private List<ObjectMultPlayfield> changedObjects = new List<ObjectMultPlayfield>();

	private List<ObjectMultPlayfield> changedObjects2 = new List<ObjectMultPlayfield>();

	private float visUpdateTime;

	public List<ObjectReal> currentObjects = new List<ObjectReal>();

	public List<Agent> currentAgents = new List<Agent>();

	public List<Item> currentItems = new List<Item>();

	public List<Agent> currentPlayerAgents = new List<Agent>();

	public List<int> currentObjectIDs = new List<int>();

	public List<int> currentAgentIDs = new List<int>();

	public List<int> currentItemIDs = new List<int>();

	public bool doRebuildPlayerAgents;

	public static List<NetworkConnection> primaryObserversList = new List<NetworkConnection>();

	public bool primaryObserversListDirty;

	public NetworkConnection prevConnectionToClient;

	private bool checkingBadConnectionAgain;

	public bool _functional;

	public bool _hackable;

	public bool _interactable;

	public bool _someoneInteracting;

	public bool _noHighlighting;

	public int _questNum;

	public int _startingChunk;

	public int _startingSector;

	public int _hazardDamage;

	public bool _frozen;

	public bool _mindControlled;

	public bool _burnt;

	public bool _shrunk;

	public bool _hasMayorBadge;

	public bool _dancing;

	public bool _arrested;

	public bool _disappeared;

	public bool _underWater;

	public bool _sleeping;

	public bool _knockedOut;

	public bool _multWalking;

	public bool _dead;

	public bool _isOperating;

	public bool _tripped;

	public bool _fellInHole;

	public bool _hasKey;

	public bool _hasSafeCombination;

	public bool _hasQuestItem;

	public bool _hasAttacked;

	public bool _rescuingForQuest;

	public bool _mustBeGuilty;

	public bool _mustBeInnocent;

	public bool _rioter;

	public bool _effectsOnSpawn;

	public bool _hidden;

	public bool _didAsk;

	public bool _superSpecialAbility;

	public bool _diminutive;

	public bool _shirtless;

	public bool _pantsless;

	public bool _beamsEnabled;

	public bool _assassinTargetExtra;

	public bool _offeredOfficeDrone;

	public bool _cantDoMoreTasks;

	public bool _hasTracks;

	public bool _quickGame;

	public bool _pvp;

	public bool _serverInitiallyFull;

	public bool _notReadyToEnterLevel;

	public bool _finishedLevel;

	public bool _hostPlayer;

	public bool _combatInGunRange;

	public bool _combatCanSee;

	public bool _combatTookDrugs;

	public bool _secretWerewolf;

	public bool _assassinTarget;

	public bool _ghost;

	public bool _offeredDrink;

	public bool _defaultSwimming;

	public bool _networkTransformOff;

	public bool _secretShapeShifter;

	public bool _explosiveStimulatorRunning;

	public bool _emptyInventoryPickpocket;

	public bool _shookDown;

	public bool _bodyGuarded;

	public bool _hasCourierPackage;

	public bool _previouslyHadCourierPackage;

	public bool _guardTarget;

	public int _sittingDir;

	public int _healthMax;

	public int _continues;

	public int _syncAngle;

	public int _mostRecentGoalByte;

	public int _playerColor;

	public int _clockTime;

	public int _defaultGoalCode;

	public int _relPlayer2;

	public int _relPlayer3;

	public int _relPlayer4;

	public int _levelTheme;

	public int _bigQuestObjectCountTotal;

	public int _endingCrowdAgent;

	public int _clientDifficulty;

	public int _curLevel;

	public int _curLevelEndless;

	public int _modProtectsProperty;

	public int _influenceAngle;

	public int _skinColor;

	public int _hairColor;

	public int _facialHairType;

	public int _hairType;

	public int _questStatus1;

	public int _questStatus2;

	public int _questStatus3;

	public int _questStatus4;

	public int _bodyColor;

	public int _legsColor;

	public int _eyesColor;

	public int _eyesType;

	public int _mayorTurnover;

	public int _securityTargets;

	public int _securityType;

	public int _levelType;

	public int _levelFeeling;

	public int _prisoner;

	public int _combatMeleeOpponentNum;

	public int _ownerID;

	public int _job;

	public int _equippedArmorHead;

	public int _startingHeadPiece;

	public int _equippedArmor;

	public int _equippedSpecialAbility;

	private static int kCmdCmdTellServerMyIdentity = -332533900;

	private static int kTargetRpcTargetVerify;

	private static int kTargetRpcTargetGetOut;

	private static int kTargetRpcTargetCompletedRebuildChangedObjectsOverTime;

	protected override void Awake()
	{
		base.Awake();
		this.netAgent = base.GetComponent<Agent>();
		this.doRefresh = true;
	}

	public override void OnStartLocalPlayer()
	{
		if (!this.agent.startedLocalPlayer)
		{
			this.OnStartLocalPlayer2();
		}
	}

	public void OnStartLocalPlayer2()
	{
		Debug.Log("OnStartLocalPlayer " + this.agent.playerColor);
		this.GetNetIdentity();
		this.SetIdentity();
		if (!base.isServer)
		{
			this.gc.CreateMultPlayerAgent(base.gameObject, 1);
			base.PingServerRegularly();
		}
		this.agent.startedLocalPlayer = true;
		Debug.Log(string.Concat(new object[]
		{
			"Did OnStartLocalPlayer: ",
			this.agent,
			" - ",
			this.agent.playerUniqueID,
			" - ",
			base.isServer,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.agent.playerColor
		}));
		if (this.gc.clientRestoringCharacter)
		{
			if (!this.gc.loadedClientData)
			{
				this.gc.saveGame.LoadClient3();
			}
			this.agent.skillBar.RealStartB();
		}
		else
		{
			this.gc.loadedClientData = true;
		}
	}

	[Client]
	private void GetNetIdentity()
	{
		if (!NetworkClient.active)
		{
			Debug.LogWarning("[Client] function 'System.Void ObjectMultAgent::GetNetIdentity()' called on server");
			return;
		}
		this.agent.objectNetID = base.GetComponent<NetworkIdentity>().netId;
		this.agent.playerUniqueID = this.MakeUniqueIdentity();
		this.agent.playerUniqueIDLocal = this.agent.playerUniqueID;
		this.agent.playerUniqueNum = int.Parse(this.agent.objectNetID.ToString());
		Debug.Log("Client: CmdTellServerMyIdentity");
		if (this.gc.sessionDataBig.usingSteam)
		{
			try
			{
				this.CallCmdTellServerMyIdentity(this.agent.playerUniqueID, this.agent.playerUniqueNum, this.gc.xID, this.gc.steamGog.GetID());
			}
			catch
			{
				this.CallCmdTellServerMyIdentity(this.agent.playerUniqueID, this.agent.playerUniqueNum, this.gc.xID, 0UL);
			}
		}
		else
		{
			this.CallCmdTellServerMyIdentity(this.agent.playerUniqueID, this.agent.playerUniqueNum, this.gc.xID, 0UL);
		}
		if (!this.gc.serverPlayer)
		{
			this.gc.multFailSafes.StartCoroutine(this.gc.multFailSafes.RetryVerifyCheck(this.agent));
		}
	}

	public void SetIdentity()
	{
		if (!base.isLocalPlayer)
		{
			base.name = this.agent.playerUniqueID;
		}
		else
		{
			base.name = "Playerr";
		}
	}

	private string MakeUniqueIdentity()
	{
		if (this.gc.sessionDataBig.multPlayerName != string.Empty && this.gc.sessionDataBig.multPlayerName != null)
		{
			return this.gc.sessionDataBig.multPlayerName;
		}
		return "Playerr" + this.agent.objectNetID.ToString();
	}

	[Command]
	public void CmdTellServerMyIdentity(string myName, int myNum, string myX, ulong other)
	{
		Debug.Log("CmdTellServerMyIdentity " + this.agent);
		this.agent.playerUniqueID = myName;
		this.agent.playerUniqueIDLocal = myName;
		this.agent.playerUniqueNum = myNum;
		this.agent.steamID = other;
		bool flag = true;
		if (this.agent != this.gc.playerAgent)
		{
			if (this.gc.networkManagerExtra.savedMatchPassword != string.Empty && this.gc.networkManagerExtra.savedMatchPassword != null && this.gc.networkManagerExtra.savedMatchPassword.ToLower().Trim() != myX.ToLower().Trim() && !this.gc.consoleVersion)
			{
				base.connectionToClient.Disconnect();
				flag = false;
				Debug.Log(string.Concat(new object[]
				{
					"Password Disconnect: ",
					this.agent,
					" - ",
					this.gc.networkManagerExtra.savedMatchPassword.ToLower().Trim(),
					" - ",
					myX.ToLower().Trim()
				}));
			}
			else if (this.gc.sessionDataBig.banList.Contains(this.agent.playerUniqueID) || this.gc.sessionDataBig.banList.Contains(base.connectionToClient.address) || this.gc.sessionDataBig.banList2.Contains(this.agent.steamID))
			{
				base.connectionToClient.Disconnect();
				flag = false;
				Debug.Log("Ban Disconnect: " + this.agent);
			}
		}
		if (flag)
		{
			try
			{
				this.agent.verifiedAgent = true;
				this.gc.networkManagerExtra.verifiedList[this.agent.playerColor - 1] = true;
				if (this.agent != this.gc.playerAgent)
				{
					this.CallTargetVerify(base.connectionToClient);
				}
				Debug.Log(string.Concat(new object[]
				{
					"Player verified: ",
					this.agent,
					" - ",
					this.agent.playerColor - 1
				}));
			}
			catch
			{
				Debug.LogError("Error verifying player: " + this.agent.playerColor);
			}
			for (int i = 0; i < this.gc.networkManagerExtra.networkConnectionList.Count; i++)
			{
				if (this.gc.networkManagerExtra.networkConnectionList[i] == base.connectionToClient)
				{
					this.gc.networkManagerExtra.verifiedList[i] = true;
					Debug.Log("Player verified (list): " + i);
					break;
				}
			}
		}
	}

	private IEnumerator KickLate(bool doBan)
	{
		yield return new WaitForSeconds(1f);
		this.gc.playerAgent.objectMult.KickPlayer(this.agent.playerUniqueID, doBan);
		yield break;
	}

	[TargetRpc]
	public void TargetVerify(NetworkConnection targetConnection)
	{
		Debug.Log("Verified by host");
		this.gc.networkManagerExtra.clientVerified = true;
		base.CallCmdRetrieveLoadLevelStuff();
		if (!this.gc.serverPlayer)
		{
			this.gc.multFailSafes.StartCoroutine(this.gc.multFailSafes.RetryRetrieveLoadLevelStuffCheck(this.agent));
		}
	}

	[TargetRpc]
	public void TargetGetOut(NetworkConnection targetConnection, bool doBan)
	{
		Debug.LogError("GET OUT");
		base.StartCoroutine(this.GetOut2(doBan));
	}

	private IEnumerator GetOut2(bool doBan)
	{
		yield return new WaitForSeconds(5f);
		if (doBan)
		{
			this.gc.loadLevel.QuitToMainMenu("Kicked");
		}
		else
		{
			this.gc.loadLevel.QuitToMainMenu("WrongPassword");
		}
		yield break;
	}

	public void RefreshAll()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			this.gc.playerAgentList[i].objectMultAgent.doRefresh = true;
		}
	}

	public void UpdateNetworkVisibilityPlayer()
	{
		if (!NetworkServer.active || !this.gc.serverPlayer || !this.gc.loadCompleteEarly)
		{
			return;
		}
		if (Time.time * 1000f - this.visUpdateTime > this.visUpdateInterval)
		{
			if (base.connectionToClient != this.prevConnectionToClient)
			{
				this.RefreshAll();
				this.prevConnectionToClient = base.connectionToClient;
			}
			if ((!(this.netAgent == this.gc.playerAgent) || !(this.netAgent == base.GetComponent<Agent>())) && this.netAgent.readyForObjects && this.doRefresh)
			{
				this.doRefresh = false;
				List<ObjectReal> list = new List<ObjectReal>();
				List<int> list2 = new List<int>();
				for (int i = 0; i < this.gc.objectRealListWithDestroyed.Count; i++)
				{
					if (this.gc.objectRealListWithDestroyed[i] != null && this.netAgent.readyForObjects)
					{
						list.Add(this.gc.objectRealListWithDestroyed[i]);
						list2.Add(this.gc.objectRealListWithDestroyed[i].UID);
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (!this.currentObjectIDs.Contains(list[j].UID))
					{
						ObjectMultPlayfield objectMultPlayfield = list[j].objectMultPlayfield;
						if (objectMultPlayfield != null && base.connectionToClient != null)
						{
							objectMultPlayfield.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(objectMultPlayfield);
						}
					}
				}
				for (int k = 0; k < this.currentObjects.Count; k++)
				{
					if (!list2.Contains(this.currentObjectIDs[k]) && this.currentObjects[k] != null)
					{
						ObjectMultPlayfield objectMultPlayfield2 = this.currentObjects[k].objectMultPlayfield;
						if (objectMultPlayfield2 != null && base.connectionToClient != null)
						{
							objectMultPlayfield2.playersObserving.Remove(base.connectionToClient);
						}
					}
				}
				List<Agent> list3 = new List<Agent>();
				List<int> list4 = new List<int>();
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					if (this.gc.agentList[l] != null && this.netAgent.readyForObjects && !this.gc.agentList[l].objectAgent)
					{
						list3.Add(this.gc.agentList[l]);
						list4.Add(this.gc.agentList[l].UID);
					}
				}
				for (int m = 0; m < list3.Count; m++)
				{
					if (!this.currentAgentIDs.Contains(list4[m]))
					{
						ObjectMultPlayfield objectMultPlayfield3 = list3[m].objectMultPlayfield;
						if (objectMultPlayfield3 != null && base.connectionToClient != null && !objectMultPlayfield3.isPlayer)
						{
							objectMultPlayfield3.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(objectMultPlayfield3);
						}
					}
				}
				for (int n = 0; n < this.currentAgents.Count; n++)
				{
					if (!list4.Contains(this.currentAgentIDs[n]) && this.currentAgents[n] != null && this.currentAgents[n].playerColor == 0)
					{
						ObjectMultPlayfield objectMultPlayfield4 = this.currentAgents[n].objectMultPlayfield;
						if (objectMultPlayfield4 != null && base.connectionToClient != null && !objectMultPlayfield4.isPlayer)
						{
							objectMultPlayfield4.playersObserving.Remove(base.connectionToClient);
						}
					}
				}
				List<Item> list5 = new List<Item>();
				List<int> list6 = new List<int>();
				for (int num = 0; num < this.gc.itemList.Count; num++)
				{
					list5.Add(this.gc.itemList[num]);
					list6.Add(this.gc.itemList[num].UID);
				}
				for (int num2 = 0; num2 < list5.Count; num2++)
				{
					if (!this.currentItemIDs.Contains(list6[num2]))
					{
						ObjectMultPlayfield objectMultPlayfield5 = list5[num2].objectMultPlayfield;
						if (objectMultPlayfield5 != null && base.connectionToClient != null)
						{
							objectMultPlayfield5.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(objectMultPlayfield5);
						}
					}
				}
				for (int num3 = 0; num3 < this.currentItems.Count; num3++)
				{
					if (!list6.Contains(this.currentItemIDs[num3]) && this.currentItems[num3] != null)
					{
						ObjectMultPlayfield objectMultPlayfield6 = this.currentItems[num3].objectMultPlayfield;
						if (objectMultPlayfield6 != null && base.connectionToClient != null)
						{
							objectMultPlayfield6.playersObserving.Remove(base.connectionToClient);
						}
					}
				}
				this.currentObjects.Clear();
				this.currentObjects = list;
				this.currentObjectIDs.Clear();
				this.currentObjectIDs = list2;
				this.currentAgents.Clear();
				this.currentAgents = list3;
				this.currentAgentIDs.Clear();
				this.currentAgentIDs = list4;
				this.currentItems.Clear();
				this.currentItems = list5;
				this.currentItemIDs.Clear();
				this.currentItemIDs = list6;
				base.StartCoroutine("RebuildChangedObjectsOverTime");
			}
			try
			{
			}
			catch
			{
			}
			this.visUpdateTime = Time.time * 1000f;
		}
	}

	private IEnumerator CheckBadConnectionAgain(ObjectMultPlayfield net2, NetworkConnection netConnection)
	{
		if (!this.checkingBadConnectionAgain)
		{
			this.checkingBadConnectionAgain = true;
			yield return new WaitForSeconds(1f);
			foreach (NetworkConnection networkConnection in this.netAgent.networkIdentity.observers)
			{
				try
				{
					if ((networkConnection.playerControllers.Count == 0 || networkConnection.clientOwnedObjects.Count == 0) && net2 != null && netConnection != null)
					{
						Debug.Log("Removed PlayerController 0 Connection");
						if (ObjectMultAgent.primaryObserversList.Contains(netConnection))
						{
							ObjectMultAgent.primaryObserversList.Remove(netConnection);
							foreach (Agent agent in this.gc.playerAgentList)
							{
								for (int i = 0; i < ObjectMultAgent.primaryObserversList.Count; i++)
								{
									agent.objectMultPlayfield.playersObserving.Add(ObjectMultAgent.primaryObserversList[i]);
								}
								agent.networkIdentity.RebuildObservers(false);
							}
						}
					}
				}
				catch
				{
					Debug.LogError("CheckBadConnectionAgain Error - " + networkConnection);
				}
			}
			this.checkingBadConnectionAgain = false;
		}
		yield break;
	}

	private void RebuildChangedObjects()
	{
		foreach (ObjectMultPlayfield objectMultPlayfield in this.changedObjects)
		{
			objectMultPlayfield.networkIdentity.RebuildObservers(false);
		}
		this.changedObjects.Clear();
	}

	private IEnumerator RebuildChangedObjectsOverTime()
	{
		int batchSize = 10;
		bool isEndOfList = false;
		if (!this.gc.consoleVersion)
		{
			batchSize = 50;
		}
		while (this.changedObjects.Count > 0)
		{
			Debug.Log("RebuildChangedObjectsOverTime count = " + this.changedObjects.Count);
			for (int i = 0; i < batchSize; i++)
			{
				if (i >= this.changedObjects.Count)
				{
					isEndOfList = true;
					break;
				}
				try
				{
					this.changedObjects[i].networkIdentity.RebuildObservers(false);
				}
				catch
				{
					Debug.LogError("Couldn't do RebuildObservers for " + this.changedObjects[i]);
				}
			}
			if (isEndOfList)
			{
				this.changedObjects.Clear();
			}
			else
			{
				this.changedObjects.RemoveRange(0, batchSize);
			}
			yield return new WaitForSeconds(0.1f);
		}
		this.CallTargetCompletedRebuildChangedObjectsOverTime(base.connectionToClient);
		yield break;
	}

	[TargetRpc]
	public void TargetCompletedRebuildChangedObjectsOverTime(NetworkConnection targetConnection)
	{
		this.completedRebuildChangedObjectsOverTime = true;
	}

	public void HasEntered(Collider2D col)
	{
		if (col.transform.parent == null)
		{
			return;
		}
		ObjectMultPlayfield component = col.transform.parent.GetComponent<ObjectMultPlayfield>();
		if (component != null && base.connectionToClient != null)
		{
			component.playersObserving.Add(base.connectionToClient);
			this.changedObjects.Add(component);
		}
	}

	public void HasExited(Collider2D col)
	{
		if (col.transform.parent == null)
		{
			return;
		}
		ObjectMultPlayfield component = col.transform.parent.GetComponent<ObjectMultPlayfield>();
		if (component != null && base.connectionToClient != null)
		{
			component.playersObserving.Remove(base.connectionToClient);
		}
	}

	public void SetVisualRadius(int radius)
	{
		this.visRadius = radius;
		this.myCollider.radius = (float)radius;
	}

	public void SetUpdateInterval(float interval)
	{
		this.visUpdateInterval = interval;
	}

	public int convertColorToInt(string myColor)
	{
		switch (myColor)
		{

			return 0;
		case "PinkSkin":
			return 1;
		case "PaleSkin":
			return 2;
		case "SuperPaleSkin":
			return 3;
		case "MixedSkin":
			return 4;
		case "GoldSkin":
			return 5;
		case "LightBlackSkin":
			return 6;
		case "BlackSkin":
			return 7;
		case "GorillaSkin":
			return 8;
		case "RobotSkin":
			return 9;
		case "CopBotSkin":
			return 10;
		case "ButlerBotSkin":
			return 11;
		case "AlienSkin":
			return 12;
		case "WerewolfSkin":
			return 13;
		case "ZombieSkin1":
			return 14;
		case "ZombieSkin2":
			return 15;
		case "ZombieSkin3":
			return 16;
		case "ZombieSkin4":
			return 17;
		case "White":
			return 18;
		case "Black":
			return 19;
		case "Grey":
			return 20;
		case "Brown":
			return 21;
		case "Blonde":
			return 22;
		case "Orange":
			return 23;
		case "Red":
			return 24;
		case "Green":
			return 25;
		case "Blue":
			return 26;
		case "Purple":
			return 27;
		case "Pink":
			return 28;
		case "Yellow":
			return 29;
		case "WhiteSkin":
			return 30;
		case "X":
			return 31;
		case "RobotPlayerSkin":
			return 32;
		case "MechSkin":
			return 33;
		}
		return 0;
	}

	public string convertIntToColor(int myColor)
	{
		switch (myColor)
		{
		case 0:
			return string.Empty;
		case 1:
			return "PinkSkin";
		case 2:
			return "PaleSkin";
		case 3:
			return "SuperPaleSkin";
		case 4:
			return "MixedSkin";
		case 5:
			return "GoldSkin";
		case 6:
			return "LightBlackSkin";
		case 7:
			return "BlackSkin";
		case 8:
			return "GorillaSkin";
		case 9:
			return "RobotSkin";
		case 10:
			return "CopBotSkin";
		case 11:
			return "ButlerBotSkin";
		case 12:
			return "AlienSkin";
		case 13:
			return "WerewolfSkin";
		case 14:
			return "ZombieSkin1";
		case 15:
			return "ZombieSkin2";
		case 16:
			return "ZombieSkin3";
		case 17:
			return "ZombieSkin4";
		case 18:
			return "White";
		case 19:
			return "Black";
		case 20:
			return "Grey";
		case 21:
			return "Brown";
		case 22:
			return "Blonde";
		case 23:
			return "Orange";
		case 24:
			return "Red";
		case 25:
			return "Green";
		case 26:
			return "Blue";
		case 27:
			return "Purple";
		case 28:
			return "Pink";
		case 29:
			return "Yellow";
		case 30:
			return "WhiteSkin";
		case 31:
			return "X";
		case 32:
			return "RobotPlayerSkin";
		case 33:
			return "MechSkin";
		default:
			return string.Empty;
		}
	}

	public int convertHairTypeToInt(string myType)
	{
		switch (myType)
		{

			return 0;
		case "Afro":
			return 1;
		case "Bald":
			return 2;
		case "Balding":
			return 3;
		case "BangsLong":
			return 4;
		case "BangsMedium":
			return 5;
		case "Curtains":
			return 6;
		case "Cutoff":
			return 7;
		case "FlatLong":
			return 8;
		case "Leia":
			return 9;
		case "HoboBeard":
			return 10;
		case "MessyLong":
			return 11;
		case "Military":
			return 12;
		case "Mohawk":
			return 13;
		case "Normal":
			return 14;
		case "NormalHigh":
			return 15;
		case "Pompadour":
			return 16;
		case "Ponytail":
			return 17;
		case "PuffyLong":
			return 18;
		case "PuffyShort":
			return 19;
		case "Sidewinder":
			return 20;
		case "Spiky":
			return 21;
		case "SpikyShort":
			return 22;
		case "Suave":
			return 23;
		case "Wave":
			return 24;
		case "Hoodie":
			return 25;
		case "SlavemasterMask":
			return 26;
		case "AssassinMask":
			return 27;
		case "GorillaHead":
			return 28;
		case "RobotHead":
			return 29;
		case "HologramHead":
			return 30;
		case "WerewolfHead":
			return 31;
		case "ButlerBotHead":
			return 32;
		case "CopBotHead":
			return 33;
		case "AlienHead":
			return 34;
		case "None":
			return 35;
		case "RobotPlayerHead":
			return 36;
		}
		return 0;
	}

	public string convertIntToHairType(int myType)
	{
		switch (myType)
		{
		case 0:
			return string.Empty;
		case 1:
			return "Afro";
		case 2:
			return "Bald";
		case 3:
			return "Balding";
		case 4:
			return "BangsLong";
		case 5:
			return "BangsMedium";
		case 6:
			return "Curtains";
		case 7:
			return "Cutoff";
		case 8:
			return "FlatLong";
		case 9:
			return "Leia";
		case 10:
			return "HoboBeard";
		case 11:
			return "MessyLong";
		case 12:
			return "Military";
		case 13:
			return "Mohawk";
		case 14:
			return "Normal";
		case 15:
			return "NormalHigh";
		case 16:
			return "Pompadour";
		case 17:
			return "Ponytail";
		case 18:
			return "PuffyLong";
		case 19:
			return "PuffyShort";
		case 20:
			return "Sidewinder";
		case 21:
			return "Spiky";
		case 22:
			return "SpikyShort";
		case 23:
			return "Suave";
		case 24:
			return "Wave";
		case 25:
			return "Hoodie";
		case 26:
			return "SlavemasterMask";
		case 27:
			return "AssassinMask";
		case 28:
			return "GorillaHead";
		case 29:
			return "RobotHead";
		case 30:
			return "HologramHead";
		case 31:
			return "WerewolfHead";
		case 32:
			return "ButlerBotHead";
		case 33:
			return "CopBotHead";
		case 34:
			return "AlienHead";
		case 35:
			return "None";
		case 36:
			return "RobotPlayerHead";
		default:
			return "None";
		}
	}

	public int convertFacialHairTypeToInt(string myType)
	{
		if (myType != null)
		{
			if (myType == "None")
			{
				return 0;
			}
			if (myType == "Mustache")
			{
				return 1;
			}
			if (myType == "MustacheCircus")
			{
				return 2;
			}
			if (myType == "MustacheRedneck")
			{
				return 3;
			}
			if (myType == "Beard")
			{
				return 4;
			}
		}
		return 0;
	}

	public string convertIntToFacialHairType(int myType)
	{
		switch (myType)
		{
		case 0:
			return "None";
		case 1:
			return "Mustache";
		case 2:
			return "MustacheCircus";
		case 3:
			return "MustacheRedneck";
		case 4:
			return "Beard";
		default:
			return "None";
		}
	}

	public int convertQuestStatusToInt(string status)
	{
		if (status != null)
		{
			if (status == string.Empty)
			{
				return 0;
			}
			if (status == "NotAccepted")
			{
				return 1;
			}
			if (status == "Accepted")
			{
				return 2;
			}
			if (status == "Failed")
			{
				return 3;
			}
			if (status == "Done")
			{
				return 4;
			}
			if (status == "Completed")
			{
				return 5;
			}
		}
		return 0;
	}

	public string convertIntToQuestStatus(int status)
	{
		switch (status)
		{
		case 0:
			return string.Empty;
		case 1:
			return "NotAccepted";
		case 2:
			return "Accepted";
		case 3:
			return "Failed";
		case 4:
			return "Done";
		case 5:
			return "Completed";
		default:
			return string.Empty;
		}
	}

	public int convertEyesTypeToInt(string myColor)
	{
		switch (myColor)
		{

			return 0;
		case "Eyes":
			return 1;
		case "EyesWide":
			return 2;
		case "EyesNarrow":
			return 3;
		case "EyesCannibal":
			return 4;
		case "EyesZombie":
			return 5;
		case "EyesDead":
			return 6;
		}
		return 0;
	}

	public string convertIntToEyesType(int myColor)
	{
		switch (myColor)
		{
		case 0:
			return string.Empty;
		case 1:
			return "Eyes";
		case 2:
			return "EyesWide";
		case 3:
			return "EyesNarrow";
		case 4:
			return "EyesCannibal";
		case 5:
			return "EyesZombie";
		case 6:
			return "EyesDead";
		default:
			return string.Empty;
		}
	}

	public int convertMayorTurnoverToInt(string myColor)
	{
		switch (myColor)
		{

			return 0;
		case "StoleHat":
			return 1;
		case "Dead":
			return 2;
		case "Arrested":
			return 3;
		case "KnockedOut":
			return 4;
		case "Zombified":
			return 5;
		case "DeadWithResurrect":
			return 6;
		case "WonElection":
			return 7;
		case "ThreatenedMayor":
			return 8;
		case "AskedForHat":
			return 9;
		case "BoughtHat":
			return 10;
		case "Enslaved":
			return 11;
		}
		return 0;
	}

	public string convertIntToMayorTurnover(int myColor)
	{
		switch (myColor)
		{
		case 0:
			return string.Empty;
		case 1:
			return "StoleHat";
		case 2:
			return "Dead";
		case 3:
			return "Arrested";
		case 4:
			return "KnockedOut";
		case 5:
			return "Zombified";
		case 6:
			return "DeadWithResurrect";
		case 7:
			return "WonElection";
		case 8:
			return "ThreatenedMayor";
		case 9:
			return "AskedForHat";
		case 10:
			return "BoughtHat";
		case 11:
			return "Enslaved";
		default:
			return string.Empty;
		}
	}

	public int convertSecurityTypeToInt(string myType)
	{
		if (myType != null)
		{
			if (myType == string.Empty)
			{
				return 0;
			}
			if (myType == "Normal")
			{
				return 1;
			}
			if (myType == "ID")
			{
				return 2;
			}
			if (myType == "Weapons")
			{
				return 3;
			}
			if (myType == "Laptop")
			{
				return 4;
			}
			if (myType == "MayorTrigger")
			{
				return 5;
			}
		}
		return 0;
	}

	public string convertIntToSecurityType(int myType)
	{
		switch (myType)
		{
		case 0:
			return string.Empty;
		case 1:
			return "Normal";
		case 2:
			return "ID";
		case 3:
			return "Weapons";
		case 4:
			return "Laptop";
		case 5:
			return "MayorTrigger";
		default:
			return string.Empty;
		}
	}

	public int convertLevelTypeToInt(string myType)
	{
		if (myType != null)
		{
			if (myType == string.Empty)
			{
				return 0;
			}
			if (myType == "Normal")
			{
				return 1;
			}
			if (myType == "HomeBase")
			{
				return 2;
			}
			if (myType == "Tutorial")
			{
				return 3;
			}
			if (myType == "Attract")
			{
				return 4;
			}
		}
		return 0;
	}

	public string convertIntToLevelType(int myType)
	{
		switch (myType)
		{
		case 0:
			return string.Empty;
		case 1:
			return "Normal";
		case 2:
			return "HomeBase";
		case 3:
			return "Tutorial";
		case 4:
			return "Attract";
		default:
			return string.Empty;
		}
	}

	public int convertLevelFeelingToInt(string myFeeling)
	{
		switch (myFeeling)
		{

			return 0;
		case "Riot":
			return 1;
		case "Killer":
			return 2;
		case "HarmAtIntervals":
			return 3;
		case "DropBombs":
			return 4;
		case "FindBombs":
			return 5;
		case "Zombies":
			return 6;
		case "Ooze":
			return 7;
		case "WarZone":
			return 8;
		case "Bounty":
			return 9;
		case "Lockdown":
			return 10;
		case "StatusEffectChange":
			return 11;
		}
		return 0;
	}

	public string convertIntToLevelFeeling(int myFeeling)
	{
		switch (myFeeling)
		{
		case 0:
			return string.Empty;
		case 1:
			return "Riot";
		case 2:
			return "Killer";
		case 3:
			return "HarmAtIntervals";
		case 4:
			return "DropBombs";
		case 5:
			return "FindBombs";
		case 6:
			return "Zombies";
		case 7:
			return "Ooze";
		case 8:
			return "WarZone";
		case 9:
			return "Bounty";
		case 10:
			return "Lockdown";
		case 11:
			return "StatusEffectChange";
		default:
			return string.Empty;
		}
	}

	public int convertArmorHeadToInt(string myArmor)
	{
		switch (myArmor)
		{

			return 0;
		case "CopHat":
			return 1;
		case "Cop2Hat":
			return 2;
		case "DoctorHeadLamp":
			return 3;
		case "Fedora":
			return 4;
		case "FireHelmet":
			return 5;
		case "GasMask":
			return 6;
		case "HackerGlasses":
			return 7;
		case "HardHat":
			return 8;
		case "HatBlue":
			return 9;
		case "HatRed":
			return 10;
		case "Headphones":
			return 11;
		case "MayorHat":
			return 12;
		case "SlaveHelmet":
			return 13;
		case "SoldierHelmet":
			return 14;
		case "Sunglasses":
			return 15;
		case "ThiefHat":
			return 16;
		}
		return 0;
	}

	public string convertIntToArmorHead(int myArmor)
	{
		switch (myArmor)
		{
		case 0:
			return string.Empty;
		case 1:
			return "CopHat";
		case 2:
			return "Cop2Hat";
		case 3:
			return "DoctorHeadLamp";
		case 4:
			return "Fedora";
		case 5:
			return "FireHelmet";
		case 6:
			return "GasMask";
		case 7:
			return "HackerGlasses";
		case 8:
			return "HardHat";
		case 9:
			return "HatBlue";
		case 10:
			return "HatRed";
		case 11:
			return "Headphones";
		case 12:
			return "MayorHat";
		case 13:
			return "SlaveHelmet";
		case 14:
			return "SoldierHelmet";
		case 15:
			return "Sunglasses";
		case 16:
			return "ThiefHat";
		default:
			return string.Empty;
		}
	}

	public int convertArmorToInt(string myArmor)
	{
		switch (myArmor)
		{

			return 0;
		case "BraceletStrength":
			return 1;
		case "BulletproofVest":
			return 2;
		case "CodPiece":
			return 3;
		case "FireproofSuit":
			return 4;
		case "MayorBadge":
			return 5;
		case "MoodRing":
			return 6;
		}
		return 0;
	}

	public string convertIntToArmor(int myArmor)
	{
		switch (myArmor)
		{
		case 0:
			return string.Empty;
		case 1:
			return "BraceletStrength";
		case 2:
			return "BulletproofVest";
		case 3:
			return "CodPiece";
		case 4:
			return "FireproofSuit";
		case 5:
			return "MayorBadge";
		case 6:
			return "MoodRing";
		default:
			return string.Empty;
		}
	}

	public int convertSpecialAbilityToInt(string myAbility)
	{
		switch (myAbility)
		{

			return 0;
		case "Bite":
			return 1;
		case "Cannibalize":
			return 2;
		case "Charge":
			return 3;
		case "ChloroformHankie":
			return 4;
		case "Enslave":
			return 5;
		case "Handcuffs":
			return 6;
		case "InvisibleLimitedItem":
			return 7;
		case "Joke":
			return 8;
		case "Laptop":
			return 9;
		case "Lunge":
			return 10;
		case "Possess":
			return 11;
		case "StealingGlove":
			return 12;
		case "WaterCannon":
			return 13;
		case "Toss":
			return 14;
		case "TutorialAbility":
			return 15;
		case "WerewolfTransform":
			return 16;
		case "WerewolfLunge":
			return 17;
		case "ZombieSpit":
			return 18;
		case "PowerSap":
			return 19;
		case "ProtectiveShell":
			return 20;
		case "MindControl":
			return 21;
		case "Stomp":
			return 22;
		case "LaserGun":
			return 23;
		}
		return 0;
	}

	public string convertIntToSpecialAbility(int myAbility)
	{
		switch (myAbility)
		{
		case 0:
			return string.Empty;
		case 1:
			return "Bite";
		case 2:
			return "Cannibalize";
		case 3:
			return "Charge";
		case 4:
			return "ChloroformHankie";
		case 5:
			return "Enslave";
		case 6:
			return "Handcuffs";
		case 7:
			return "InvisibleLimitedItem";
		case 8:
			return "Joke";
		case 9:
			return "Laptop";
		case 10:
			return "Lunge";
		case 11:
			return "Possess";
		case 12:
			return "StealingGlove";
		case 13:
			return "WaterCannon";
		case 14:
			return "Toss";
		case 15:
			return "TutorialAbility";
		case 16:
			return "WerewolfTransform";
		case 17:
			return "WerewolfLunge";
		case 18:
			return "ZombieSpit";
		case 19:
			return "PowerSap";
		case 20:
			return "ProtectiveShell";
		case 21:
			return "MindControl";
		case 22:
			return "Stomp";
		case 23:
			return "LaserGun";
		default:
			return string.Empty;
		}
	}

	public bool functional
	{
		get
		{
			this._functional = (this.boolsPack2 & 1U) != 0U;
			return (this.boolsPack2 & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967294U) | Convert.ToUInt32(value));
			this._functional = value;
		}
	}

	public bool hackable
	{
		get
		{
			this._hackable = ((this.boolsPack2 >> 1) & 1U) != 0U;
			return ((this.boolsPack2 >> 1) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967293U) | (Convert.ToUInt32(value) << 1));
			this._hackable = value;
		}
	}

	public bool interactable
	{
		get
		{
			this._interactable = ((this.boolsPack2 >> 2) & 1U) != 0U;
			return ((this.boolsPack2 >> 2) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967291U) | (Convert.ToUInt32(value) << 2));
			this._interactable = value;
		}
	}

	public bool someoneInteracting
	{
		get
		{
			this._someoneInteracting = ((this.boolsPack2 >> 3) & 1U) != 0U;
			return ((this.boolsPack2 >> 3) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967287U) | (Convert.ToUInt32(value) << 3));
			this._someoneInteracting = value;
		}
	}

	public bool noHighlighting
	{
		get
		{
			this._noHighlighting = ((this.boolsPack2 >> 4) & 1U) != 0U;
			return ((this.boolsPack2 >> 4) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967279U) | (Convert.ToUInt32(value) << 4));
			this._noHighlighting = value;
		}
	}

	public int questNum
	{
		get
		{
			this._questNum = (int)(this.intsPack5 & 255UL);
			return (int)(this.intsPack5 & 255UL);
		}
		set
		{
			base.NetworkintsPack5 = (this.intsPack5 & 18446744073709551360UL) | (ulong)((long)value);
			this._questNum = value;
		}
	}

	public int startingChunk
	{
		get
		{
			this._startingChunk = (int)((this.intsPack5 >> 8) & 255UL);
			return (int)((this.intsPack5 >> 8) & 255UL);
		}
		set
		{
			base.NetworkintsPack5 = (this.intsPack5 & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._startingChunk = value;
		}
	}

	public int startingSector
	{
		get
		{
			this._startingSector = (int)((this.intsPack5 >> 16) & 255UL);
			return (int)(this.intsPack5 >> 16) & 255;
		}
		set
		{
			base.NetworkintsPack5 = (this.intsPack5 & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._startingSector = value;
		}
	}

	public int hazardDamage
	{
		get
		{
			this._hazardDamage = (int)((this.intsPack5 >> 24) & 255UL);
			return (int)(this.intsPack5 >> 24) & 255;
		}
		set
		{
			base.NetworkintsPack5 = (this.intsPack5 & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._hazardDamage = value;
		}
	}

	public bool frozen
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._frozen;
			}
			this._frozen = (this.boolsPack & 1U) != 0U;
			return (this.boolsPack & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967294U) | Convert.ToUInt32(value));
			}
			this._frozen = value;
		}
	}

	public bool mindControlled
	{
		get
		{
			this._mindControlled = ((this.boolsPack >> 1) & 1U) != 0U;
			return ((this.boolsPack >> 1) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967293U) | (Convert.ToUInt32(value) << 1));
			this._mindControlled = value;
		}
	}

	public bool burnt
	{
		get
		{
			this._burnt = ((this.boolsPack >> 2) & 1U) != 0U;
			return ((this.boolsPack >> 2) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967291U) | (Convert.ToUInt32(value) << 2));
			this._burnt = value;
		}
	}

	public bool shrunk
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._shrunk;
			}
			this._shrunk = ((this.boolsPack >> 3) & 1U) != 0U;
			return ((this.boolsPack >> 3) & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967287U) | (Convert.ToUInt32(value) << 3));
			}
			this._shrunk = value;
		}
	}

	public bool hasMayorBadge
	{
		get
		{
			this._hasMayorBadge = ((this.boolsPack >> 4) & 1U) != 0U;
			return ((this.boolsPack >> 4) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967279U) | (Convert.ToUInt32(value) << 4));
			this._hasMayorBadge = value;
		}
	}

	public bool dancing
	{
		get
		{
			this._dancing = ((this.boolsPack >> 5) & 1U) != 0U;
			return ((this.boolsPack >> 5) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967263U) | (Convert.ToUInt32(value) << 5));
			this._dancing = value;
		}
	}

	public bool arrested
	{
		get
		{
			this._arrested = ((this.boolsPack >> 6) & 1U) != 0U;
			return ((this.boolsPack >> 6) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967231U) | (Convert.ToUInt32(value) << 6));
			this._arrested = value;
		}
	}

	public bool disappeared
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._disappeared;
			}
			this._disappeared = ((this.boolsPack >> 7) & 1U) != 0U;
			return ((this.boolsPack >> 7) & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967167U) | (Convert.ToUInt32(value) << 7));
			}
			this._disappeared = value;
		}
	}

	public bool underWater
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._underWater;
			}
			this._underWater = ((this.boolsPack >> 8) & 1U) != 0U;
			return ((this.boolsPack >> 8) & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294967039U) | (Convert.ToUInt32(value) << 8));
			}
			this._underWater = value;
		}
	}

	public bool sleeping
	{
		get
		{
			this._sleeping = ((this.boolsPack >> 9) & 1U) != 0U;
			return ((this.boolsPack >> 9) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294966783U) | (Convert.ToUInt32(value) << 9));
			this._sleeping = value;
		}
	}

	public bool knockedOut
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._knockedOut;
			}
			this._knockedOut = ((this.boolsPack >> 10) & 1U) != 0U;
			return ((this.boolsPack >> 10) & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294966271U) | (Convert.ToUInt32(value) << 10));
			}
			this._knockedOut = value;
		}
	}

	public bool multWalking
	{
		get
		{
			this._multWalking = ((this.boolsPack >> 11) & 1U) != 0U;
			return ((this.boolsPack >> 11) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294965247U) | (Convert.ToUInt32(value) << 11));
			this._multWalking = value;
		}
	}

	public bool dead
	{
		get
		{
			if ((this.agent.localPlayer || this.agent.diedOnClient) && !this.gc.serverPlayer)
			{
				return this._dead;
			}
			this._dead = ((this.boolsPack >> 12) & 1U) != 0U;
			return ((this.boolsPack >> 12) & 1U) != 0U;
		}
		set
		{
			if ((!this.agent.localPlayer && !this.agent.diedOnClient) || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294963199U) | (Convert.ToUInt32(value) << 12));
			}
			this._dead = value;
		}
	}

	public bool isOperating
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._isOperating;
			}
			this._isOperating = ((this.boolsPack >> 13) & 1U) != 0U;
			return ((this.boolsPack >> 13) & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294959103U) | (Convert.ToUInt32(value) << 13));
			}
			this._isOperating = value;
		}
	}

	public bool tripped
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._tripped;
			}
			this._tripped = ((this.boolsPack >> 14) & 1U) != 0U;
			return ((this.boolsPack >> 14) & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294950911U) | (Convert.ToUInt32(value) << 14));
			}
			this._tripped = value;
		}
	}

	public bool fellInHole
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._fellInHole;
			}
			this._fellInHole = ((this.boolsPack >> 15) & 1U) != 0U;
			return ((this.boolsPack >> 15) & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294934527U) | (Convert.ToUInt32(value) << 15));
			}
			this._fellInHole = value;
		}
	}

	public bool hasKey
	{
		get
		{
			this._hasKey = ((this.boolsPack >> 16) & 1U) != 0U;
			return ((this.boolsPack >> 16) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294901759U) | (Convert.ToUInt32(value) << 16));
			this._hasKey = value;
		}
	}

	public bool hasSafeCombination
	{
		get
		{
			this._hasSafeCombination = ((this.boolsPack >> 17) & 1U) != 0U;
			return ((this.boolsPack >> 17) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294836223U) | (Convert.ToUInt32(value) << 17));
			this._hasSafeCombination = value;
		}
	}

	public bool hasQuestItem
	{
		get
		{
			this._hasQuestItem = ((this.boolsPack >> 18) & 1U) != 0U;
			return ((this.boolsPack >> 18) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294705151U) | (Convert.ToUInt32(value) << 18));
			this._hasQuestItem = value;
		}
	}

	public bool hasAttacked
	{
		get
		{
			this._hasAttacked = ((this.boolsPack >> 19) & 1U) != 0U;
			return ((this.boolsPack >> 19) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4294443007U) | (Convert.ToUInt32(value) << 19));
			this._hasAttacked = value;
		}
	}

	public bool rescuingForQuest
	{
		get
		{
			this._rescuingForQuest = ((this.boolsPack >> 20) & 1U) != 0U;
			return ((this.boolsPack >> 20) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4293918719U) | (Convert.ToUInt32(value) << 20));
			this._rescuingForQuest = value;
		}
	}

	public bool mustBeGuilty
	{
		get
		{
			this._mustBeGuilty = ((this.boolsPack >> 21) & 1U) != 0U;
			return ((this.boolsPack >> 21) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4292870143U) | (Convert.ToUInt32(value) << 21));
			this._mustBeGuilty = value;
		}
	}

	public bool mustBeInnocent
	{
		get
		{
			this._mustBeInnocent = ((this.boolsPack >> 22) & 1U) != 0U;
			return ((this.boolsPack >> 22) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4290772991U) | (Convert.ToUInt32(value) << 22));
			this._mustBeInnocent = value;
		}
	}

	public bool rioter
	{
		get
		{
			this._rioter = ((this.boolsPack >> 23) & 1U) != 0U;
			return ((this.boolsPack >> 23) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4286578687U) | (Convert.ToUInt32(value) << 23));
			this._rioter = value;
		}
	}

	public bool effectsOnSpawn
	{
		get
		{
			this._effectsOnSpawn = ((this.boolsPack >> 24) & 1U) != 0U;
			return ((this.boolsPack >> 24) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4278190079U) | (Convert.ToUInt32(value) << 24));
			this._effectsOnSpawn = value;
		}
	}

	public bool hidden
	{
		get
		{
			if (this.agent.localPlayer && !this.gc.serverPlayer)
			{
				return this._hidden;
			}
			this._hidden = ((this.boolsPack >> 25) & 1U) != 0U;
			return ((this.boolsPack >> 25) & 1U) != 0U;
		}
		set
		{
			if (!this.agent.localPlayer || this.gc.serverPlayer)
			{
				base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4261412863U) | (Convert.ToUInt32(value) << 25));
			}
			this._hidden = value;
		}
	}

	public bool didAsk
	{
		get
		{
			this._didAsk = ((this.boolsPack >> 26) & 1U) != 0U;
			return ((this.boolsPack >> 26) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4227858431U) | (Convert.ToUInt32(value) << 26));
			this._didAsk = value;
		}
	}

	public bool superSpecialAbility
	{
		get
		{
			this._superSpecialAbility = ((this.boolsPack >> 27) & 1U) != 0U;
			return ((this.boolsPack >> 27) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4160749567U) | (Convert.ToUInt32(value) << 27));
			this._superSpecialAbility = value;
		}
	}

	public bool diminutive
	{
		get
		{
			this._diminutive = ((this.boolsPack >> 28) & 1U) != 0U;
			return ((this.boolsPack >> 28) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 4026531839U) | (Convert.ToUInt32(value) << 28));
			this._diminutive = value;
		}
	}

	public bool shirtless
	{
		get
		{
			this._shirtless = ((this.boolsPack >> 29) & 1U) != 0U;
			return ((this.boolsPack >> 29) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 3758096383U) | (Convert.ToUInt32(value) << 29));
			this._shirtless = value;
		}
	}

	public bool pantsless
	{
		get
		{
			this._pantsless = ((this.boolsPack >> 30) & 1U) != 0U;
			return ((this.boolsPack >> 30) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 3221225471U) | (Convert.ToUInt32(value) << 30));
			this._pantsless = value;
		}
	}

	public bool beamsEnabled
	{
		get
		{
			this._beamsEnabled = ((this.boolsPack >> 31) & 1U) != 0U;
			return ((this.boolsPack >> 31) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack = Convert.ToUInt32((this.boolsPack & 2147483647U) | (Convert.ToUInt32(value) << 31));
			this._beamsEnabled = value;
		}
	}

	public bool assassinTargetExtra
	{
		get
		{
			this._assassinTargetExtra = ((this.boolsPack2 >> 5) & 1U) != 0U;
			return ((this.boolsPack2 >> 5) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967263U) | (Convert.ToUInt32(value) << 5));
			this._assassinTargetExtra = value;
		}
	}

	public bool offeredOfficeDrone
	{
		get
		{
			this._offeredOfficeDrone = ((this.boolsPack2 >> 6) & 1U) != 0U;
			return ((this.boolsPack2 >> 6) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967231U) | (Convert.ToUInt32(value) << 6));
			this._offeredOfficeDrone = value;
		}
	}

	public bool cantDoMoreTasks
	{
		get
		{
			this._cantDoMoreTasks = ((this.boolsPack2 >> 7) & 1U) != 0U;
			return ((this.boolsPack2 >> 7) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967167U) | (Convert.ToUInt32(value) << 7));
			this._cantDoMoreTasks = value;
		}
	}

	public bool hasTracks
	{
		get
		{
			this._hasTracks = ((this.boolsPack2 >> 8) & 1U) != 0U;
			return ((this.boolsPack2 >> 8) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967039U) | (Convert.ToUInt32(value) << 8));
			this._hasTracks = value;
		}
	}

	public bool quickGame
	{
		get
		{
			this._quickGame = ((this.boolsPack2 >> 9) & 1U) != 0U;
			return ((this.boolsPack2 >> 9) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294966783U) | (Convert.ToUInt32(value) << 9));
			this._quickGame = value;
		}
	}

	public bool pvp
	{
		get
		{
			this._pvp = ((this.boolsPack2 >> 10) & 1U) != 0U;
			return ((this.boolsPack2 >> 10) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294966271U) | (Convert.ToUInt32(value) << 10));
			this._pvp = value;
		}
	}

	public bool serverInitiallyFull
	{
		get
		{
			this._serverInitiallyFull = ((this.boolsPack2 >> 11) & 1U) != 0U;
			return ((this.boolsPack2 >> 11) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294965247U) | (Convert.ToUInt32(value) << 11));
			this._serverInitiallyFull = value;
		}
	}

	public bool notReadyToEnterLevel
	{
		get
		{
			this._notReadyToEnterLevel = ((this.boolsPack2 >> 12) & 1U) != 0U;
			return ((this.boolsPack2 >> 12) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294963199U) | (Convert.ToUInt32(value) << 12));
			this._notReadyToEnterLevel = value;
		}
	}

	public bool finishedLevel
	{
		get
		{
			this._finishedLevel = ((this.boolsPack2 >> 13) & 1U) != 0U;
			return ((this.boolsPack2 >> 13) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294959103U) | (Convert.ToUInt32(value) << 13));
			this._finishedLevel = value;
		}
	}

	public bool hostPlayer
	{
		get
		{
			this._hostPlayer = ((this.boolsPack2 >> 14) & 1U) != 0U;
			return ((this.boolsPack2 >> 14) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294950911U) | (Convert.ToUInt32(value) << 14));
			this._hostPlayer = value;
		}
	}

	public bool combatInGunRange
	{
		get
		{
			this._combatInGunRange = ((this.boolsPack2 >> 15) & 1U) != 0U;
			return ((this.boolsPack2 >> 15) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294934527U) | (Convert.ToUInt32(value) << 15));
			this._combatInGunRange = value;
		}
	}

	public bool combatCanSee
	{
		get
		{
			this._combatCanSee = ((this.boolsPack2 >> 16) & 1U) != 0U;
			return ((this.boolsPack2 >> 16) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294901759U) | (Convert.ToUInt32(value) << 16));
			this._combatCanSee = value;
		}
	}

	public bool combatTookDrugs
	{
		get
		{
			this._combatTookDrugs = ((this.boolsPack2 >> 17) & 1U) != 0U;
			return ((this.boolsPack2 >> 17) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294836223U) | (Convert.ToUInt32(value) << 17));
			this._combatTookDrugs = value;
		}
	}

	public bool secretWerewolf
	{
		get
		{
			this._secretWerewolf = ((this.boolsPack2 >> 18) & 1U) != 0U;
			return ((this.boolsPack2 >> 18) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294705151U) | (Convert.ToUInt32(value) << 18));
			this._secretWerewolf = value;
		}
	}

	public bool assassinTarget
	{
		get
		{
			this._assassinTarget = ((this.boolsPack2 >> 19) & 1U) != 0U;
			return ((this.boolsPack2 >> 19) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294443007U) | (Convert.ToUInt32(value) << 19));
			this._assassinTarget = value;
		}
	}

	public bool ghost
	{
		get
		{
			this._ghost = ((this.boolsPack2 >> 20) & 1U) != 0U;
			return ((this.boolsPack2 >> 20) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4293918719U) | (Convert.ToUInt32(value) << 20));
			this._ghost = value;
		}
	}

	public bool offeredDrink
	{
		get
		{
			this._offeredDrink = ((this.boolsPack2 >> 21) & 1U) != 0U;
			return ((this.boolsPack2 >> 21) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4292870143U) | (Convert.ToUInt32(value) << 21));
			this._offeredDrink = value;
		}
	}

	public bool defaultSwimming
	{
		get
		{
			this._defaultSwimming = ((this.boolsPack2 >> 22) & 1U) != 0U;
			return ((this.boolsPack2 >> 22) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4290772991U) | (Convert.ToUInt32(value) << 22));
			this._defaultSwimming = value;
		}
	}

	public bool networkTransformOff
	{
		get
		{
			this._networkTransformOff = ((this.boolsPack2 >> 23) & 1U) != 0U;
			return ((this.boolsPack2 >> 23) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4286578687U) | (Convert.ToUInt32(value) << 23));
			this._networkTransformOff = value;
		}
	}

	public bool secretShapeShifter
	{
		get
		{
			this._secretShapeShifter = ((this.boolsPack2 >> 24) & 1U) != 0U;
			return ((this.boolsPack2 >> 24) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4278190079U) | (Convert.ToUInt32(value) << 24));
			this._secretShapeShifter = value;
		}
	}

	public bool explosiveStimulatorRunning
	{
		get
		{
			this.explosiveStimulatorRunning = ((this.boolsPack2 >> 25) & 1U) != 0U;
			return ((this.boolsPack2 >> 25) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4261412863U) | (Convert.ToUInt32(value) << 25));
			this._explosiveStimulatorRunning = value;
		}
	}

	public bool emptyInventoryPickpocket
	{
		get
		{
			this.emptyInventoryPickpocket = ((this.boolsPack2 >> 26) & 1U) != 0U;
			return ((this.boolsPack2 >> 26) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4227858431U) | (Convert.ToUInt32(value) << 26));
			this._emptyInventoryPickpocket = value;
		}
	}

	public bool shookDown
	{
		get
		{
			this.shookDown = ((this.boolsPack2 >> 27) & 1U) != 0U;
			return ((this.boolsPack2 >> 27) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4160749567U) | (Convert.ToUInt32(value) << 27));
			this._shookDown = value;
		}
	}

	public bool bodyGuarded
	{
		get
		{
			this.bodyGuarded = ((this.boolsPack2 >> 28) & 1U) != 0U;
			return ((this.boolsPack2 >> 28) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4026531839U) | (Convert.ToUInt32(value) << 28));
			this._bodyGuarded = value;
		}
	}

	public bool hasCourierPackage
	{
		get
		{
			this.hasCourierPackage = ((this.boolsPack2 >> 29) & 1U) != 0U;
			return ((this.boolsPack2 >> 29) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 3758096383U) | (Convert.ToUInt32(value) << 29));
			this._hasCourierPackage = value;
		}
	}

	public bool previouslyHadCourierPackage
	{
		get
		{
			this.previouslyHadCourierPackage = ((this.boolsPack2 >> 30) & 1U) != 0U;
			return ((this.boolsPack2 >> 30) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 3221225471U) | (Convert.ToUInt32(value) << 30));
			this._previouslyHadCourierPackage = value;
		}
	}

	public bool guardTarget
	{
		get
		{
			this.guardTarget = ((this.boolsPack2 >> 31) & 1U) != 0U;
			return ((this.boolsPack2 >> 31) & 1U) != 0U;
		}
		set
		{
			base.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 2147483647U) | (Convert.ToUInt32(value) << 31));
			this._guardTarget = value;
		}
	}

	public int sittingDir
	{
		get
		{
			this._sittingDir = (int)(this.intsPack & 255UL);
			return (int)(this.intsPack & 255UL);
		}
		set
		{
			base.NetworkintsPack = (this.intsPack & 18446744073709551360UL) | (ulong)((long)value);
			this._sittingDir = value;
		}
	}

	public int healthMax
	{
		get
		{
			this._healthMax = (int)((this.intsPack >> 8) & 255UL);
			return (int)((this.intsPack >> 8) & 255UL);
		}
		set
		{
			base.NetworkintsPack = (this.intsPack & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._healthMax = value;
		}
	}

	public int continues
	{
		get
		{
			this._continues = (int)((this.intsPack >> 16) & 255UL);
			return (int)((this.intsPack >> 16) & 255UL);
		}
		set
		{
			base.NetworkintsPack = (this.intsPack & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._continues = value;
		}
	}

	public int syncAngle
	{
		get
		{
			this._syncAngle = (int)((this.intsPack >> 24) & 255UL);
			return (int)((this.intsPack >> 24) & 255UL);
		}
		set
		{
			base.NetworkintsPack = (this.intsPack & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._syncAngle = value;
		}
	}

	public int mostRecentGoalByte
	{
		get
		{
			this._mostRecentGoalByte = (int)((this.intsPack >> 32) & 255UL);
			return (int)((this.intsPack >> 32) & 255UL);
		}
		set
		{
			base.NetworkintsPack = (this.intsPack & 18446742978492891135UL) | (ulong)((ulong)((long)value) << 32);
			this._mostRecentGoalByte = value;
		}
	}

	public int playerColor
	{
		get
		{
			this._playerColor = (int)((this.intsPack >> 40) & 255UL);
			return (int)((this.intsPack >> 40) & 255UL);
		}
		set
		{
			base.NetworkintsPack = (this.intsPack & 18446463698244468735UL) | (ulong)((ulong)((long)value) << 40);
			this._playerColor = value;
		}
	}

	public int clockTime
	{
		get
		{
			this._clockTime = (int)((this.intsPack >> 48) & 255UL);
			return (int)((this.intsPack >> 48) & 255UL);
		}
		set
		{
			base.NetworkintsPack = (this.intsPack & 18374967954648334335UL) | (ulong)((ulong)((long)value) << 48);
			this._clockTime = value;
		}
	}

	public int defaultGoalCode
	{
		get
		{
			this._defaultGoalCode = (int)((this.intsPack >> 56) & 255UL);
			return (int)((this.intsPack >> 56) & 255UL);
		}
		set
		{
			base.NetworkintsPack = (this.intsPack & 72057594037927935UL) | (ulong)((ulong)((long)value) << 56);
			this._defaultGoalCode = value;
		}
	}

	public int relPlayer2
	{
		get
		{
			this._relPlayer2 = (int)(this.intsPack2 & 255UL);
			return (int)(this.intsPack2 & 255UL);
		}
		set
		{
			base.NetworkintsPack2 = (this.intsPack2 & 18446744073709551360UL) | (ulong)((long)value);
			this._relPlayer2 = value;
		}
	}

	public int relPlayer3
	{
		get
		{
			this._relPlayer3 = (int)((this.intsPack2 >> 8) & 255UL);
			return (int)((this.intsPack2 >> 8) & 255UL);
		}
		set
		{
			base.NetworkintsPack2 = (this.intsPack2 & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._relPlayer3 = value;
		}
	}

	public int relPlayer4
	{
		get
		{
			this._relPlayer4 = (int)((this.intsPack2 >> 16) & 255UL);
			return (int)((this.intsPack2 >> 16) & 255UL);
		}
		set
		{
			base.NetworkintsPack2 = (this.intsPack2 & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._relPlayer4 = value;
		}
	}

	public int levelTheme
	{
		get
		{
			this._levelTheme = (int)((this.intsPack2 >> 24) & 255UL);
			return (int)((this.intsPack2 >> 24) & 255UL);
		}
		set
		{
			base.NetworkintsPack2 = (this.intsPack2 & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._levelTheme = value;
		}
	}

	public int bigQuestObjectCountTotal
	{
		get
		{
			this._bigQuestObjectCountTotal = (int)((this.intsPack2 >> 32) & 255UL);
			return (int)((this.intsPack2 >> 32) & 255UL);
		}
		set
		{
			base.NetworkintsPack2 = (this.intsPack2 & 18446742978492891135UL) | (ulong)((ulong)((long)value) << 32);
			this._bigQuestObjectCountTotal = value;
		}
	}

	public int endingCrowdAgent
	{
		get
		{
			this._endingCrowdAgent = (int)((this.intsPack2 >> 40) & 255UL);
			return (int)((this.intsPack2 >> 40) & 255UL);
		}
		set
		{
			base.NetworkintsPack2 = (this.intsPack2 & 18446463698244468735UL) | (ulong)((ulong)((long)value) << 40);
			this._endingCrowdAgent = value;
		}
	}

	public int clientDifficulty
	{
		get
		{
			this._clientDifficulty = (int)((this.intsPack2 >> 48) & 255UL);
			return (int)((this.intsPack2 >> 48) & 255UL);
		}
		set
		{
			base.NetworkintsPack2 = (this.intsPack2 & 18374967954648334335UL) | (ulong)((ulong)((long)value) << 48);
			this._clientDifficulty = value;
		}
	}

	public int curLevel
	{
		get
		{
			this._curLevel = (int)((this.intsPack2 >> 56) & 255UL);
			return (int)((this.intsPack2 >> 56) & 255UL);
		}
		set
		{
			base.NetworkintsPack2 = (this.intsPack2 & 72057594037927935UL) | (ulong)((ulong)((long)value) << 56);
			this._curLevel = value;
		}
	}

	public int curLevelEndless
	{
		get
		{
			this._curLevelEndless = (int)(this.intsPack3 & 255UL);
			return (int)(this.intsPack3 & 255UL);
		}
		set
		{
			base.NetworkintsPack3 = (this.intsPack3 & 18446744073709551360UL) | (ulong)((long)value);
			this._curLevelEndless = value;
		}
	}

	public int modProtectsProperty
	{
		get
		{
			this._modProtectsProperty = (int)((this.intsPack3 >> 8) & 255UL);
			return (int)((this.intsPack3 >> 8) & 255UL);
		}
		set
		{
			base.NetworkintsPack3 = (this.intsPack3 & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._modProtectsProperty = value;
		}
	}

	public int influenceAngle
	{
		get
		{
			this._influenceAngle = (int)((this.intsPack3 >> 16) & 255UL);
			return (int)((this.intsPack3 >> 16) & 255UL);
		}
		set
		{
			base.NetworkintsPack3 = (this.intsPack3 & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._influenceAngle = value;
		}
	}

	public int skinColor
	{
		get
		{
			this._skinColor = (int)((this.intsPack3 >> 24) & 255UL);
			return (int)((this.intsPack3 >> 24) & 255UL);
		}
		set
		{
			base.NetworkintsPack3 = (this.intsPack3 & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._skinColor = value;
		}
	}

	public int hairColor
	{
		get
		{
			this._hairColor = (int)((this.intsPack3 >> 32) & 255UL);
			return (int)((this.intsPack3 >> 32) & 255UL);
		}
		set
		{
			base.NetworkintsPack3 = (this.intsPack3 & 18446742978492891135UL) | (ulong)((ulong)((long)value) << 32);
			this._hairColor = value;
		}
	}

	public int facialHairType
	{
		get
		{
			this._facialHairType = (int)((this.intsPack3 >> 40) & 255UL);
			return (int)((this.intsPack3 >> 40) & 255UL);
		}
		set
		{
			base.NetworkintsPack3 = (this.intsPack3 & 18446463698244468735UL) | (ulong)((ulong)((long)value) << 40);
			this._facialHairType = value;
		}
	}

	public int hairType
	{
		get
		{
			this._hairType = (int)((this.intsPack3 >> 48) & 255UL);
			return (int)((this.intsPack3 >> 48) & 255UL);
		}
		set
		{
			base.NetworkintsPack3 = (this.intsPack3 & 18374967954648334335UL) | (ulong)((ulong)((long)value) << 48);
			this._hairType = value;
		}
	}

	public int questStatus1
	{
		get
		{
			this._questStatus1 = (int)((this.intsPack3 >> 56) & 255UL);
			return (int)(this.intsPack3 >> 56) & 255;
		}
		set
		{
			base.NetworkintsPack3 = (this.intsPack3 & 72057594037927935UL) | (ulong)((ulong)((long)value) << 56);
			this._questStatus1 = value;
		}
	}

	public int questStatus2
	{
		get
		{
			this._questStatus2 = (int)(this.intsPack4 & 255UL);
			return (int)(this.intsPack4 & 255UL);
		}
		set
		{
			base.NetworkintsPack4 = (this.intsPack4 & 18446744073709551360UL) | (ulong)((long)value);
			this._questStatus2 = value;
		}
	}

	public int questStatus3
	{
		get
		{
			this._questStatus3 = (int)((this.intsPack4 >> 8) & 255UL);
			return (int)((this.intsPack4 >> 8) & 255UL);
		}
		set
		{
			base.NetworkintsPack4 = (this.intsPack4 & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._questStatus3 = value;
		}
	}

	public int questStatus4
	{
		get
		{
			this._questStatus4 = (int)((this.intsPack4 >> 16) & 255UL);
			return (int)((this.intsPack4 >> 16) & 255UL);
		}
		set
		{
			base.NetworkintsPack4 = (this.intsPack4 & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._questStatus4 = value;
		}
	}

	public int bodyColor
	{
		get
		{
			this._bodyColor = (int)((this.intsPack4 >> 24) & 255UL);
			return (int)((this.intsPack4 >> 24) & 255UL);
		}
		set
		{
			base.NetworkintsPack4 = (this.intsPack4 & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._bodyColor = value;
		}
	}

	public int legsColor
	{
		get
		{
			this._legsColor = (int)((this.intsPack4 >> 32) & 255UL);
			return (int)((this.intsPack4 >> 32) & 255UL);
		}
		set
		{
			base.NetworkintsPack4 = (this.intsPack4 & 18446742978492891135UL) | (ulong)((ulong)((long)value) << 32);
			this._legsColor = value;
		}
	}

	public int eyesColor
	{
		get
		{
			this._eyesColor = (int)((this.intsPack4 >> 40) & 255UL);
			return (int)((this.intsPack4 >> 40) & 255UL);
		}
		set
		{
			base.NetworkintsPack4 = (this.intsPack4 & 18446463698244468735UL) | (ulong)((ulong)((long)value) << 40);
			this._eyesColor = value;
		}
	}

	public int eyesType
	{
		get
		{
			this._eyesType = (int)((this.intsPack4 >> 48) & 255UL);
			return (int)((this.intsPack4 >> 48) & 255UL);
		}
		set
		{
			base.NetworkintsPack4 = (this.intsPack4 & 18374967954648334335UL) | (ulong)((ulong)((long)value) << 48);
			this._eyesType = value;
		}
	}

	public int mayorTurnover
	{
		get
		{
			this._mayorTurnover = (int)((this.intsPack4 >> 56) & 255UL);
			return (int)((this.intsPack4 >> 56) & 255UL);
		}
		set
		{
			base.NetworkintsPack4 = (this.intsPack4 & 72057594037927935UL) | (ulong)((ulong)((long)value) << 56);
			this._mayorTurnover = value;
		}
	}

	public int securityTargets
	{
		get
		{
			this._securityTargets = (int)((this.intsPack5 >> 32) & 255UL);
			return (int)((this.intsPack5 >> 32) & 255UL);
		}
		set
		{
			base.NetworkintsPack5 = (this.intsPack5 & 18446742978492891135UL) | (ulong)((ulong)((long)value) << 32);
			this._securityTargets = value;
		}
	}

	public int securityType
	{
		get
		{
			this._securityType = (int)((this.intsPack5 >> 40) & 255UL);
			return (int)((this.intsPack5 >> 40) & 255UL);
		}
		set
		{
			base.NetworkintsPack5 = (this.intsPack5 & 18446463698244468735UL) | (ulong)((ulong)((long)value) << 40);
			this._securityType = value;
		}
	}

	public int levelType
	{
		get
		{
			this._levelType = (int)((this.intsPack5 >> 48) & 255UL);
			return (int)((this.intsPack5 >> 48) & 255UL);
		}
		set
		{
			base.NetworkintsPack5 = (this.intsPack5 & 18374967954648334335UL) | (ulong)((ulong)((long)value) << 48);
			this._levelType = value;
		}
	}

	public int levelFeeling
	{
		get
		{
			this._levelFeeling = (int)((this.intsPack5 >> 56) & 255UL);
			return (int)((this.intsPack5 >> 56) & 255UL);
		}
		set
		{
			base.NetworkintsPack5 = (this.intsPack5 & 72057594037927935UL) | (ulong)((ulong)((long)value) << 56);
			this._levelFeeling = value;
		}
	}

	public int prisoner
	{
		get
		{
			this._prisoner = (int)(this.intsPack6 & 255UL);
			return (int)(this.intsPack6 & 255UL);
		}
		set
		{
			base.NetworkintsPack6 = (this.intsPack6 & 18446744073709551360UL) | (ulong)((long)value);
			this._prisoner = value;
		}
	}

	public int combatMeleeOpponentNum
	{
		get
		{
			this._combatMeleeOpponentNum = (int)((this.intsPack6 >> 8) & 255UL);
			return (int)((this.intsPack6 >> 8) & 255UL);
		}
		set
		{
			base.NetworkintsPack6 = (this.intsPack6 & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._combatMeleeOpponentNum = value;
		}
	}

	public int ownerID
	{
		get
		{
			this._ownerID = (int)((this.intsPack6 >> 16) & 255UL);
			return (int)((this.intsPack6 >> 16) & 255UL);
		}
		set
		{
			base.NetworkintsPack6 = (this.intsPack6 & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._ownerID = value;
		}
	}

	public int job
	{
		get
		{
			this._job = (int)((this.intsPack6 >> 24) & 255UL);
			return (int)((this.intsPack6 >> 24) & 255UL);
		}
		set
		{
			base.NetworkintsPack6 = (this.intsPack6 & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._job = value;
		}
	}

	public int equippedArmorHead
	{
		get
		{
			this._equippedArmorHead = (int)((this.intsPack6 >> 32) & 255UL);
			return (int)((this.intsPack6 >> 32) & 255UL);
		}
		set
		{
			base.NetworkintsPack6 = (this.intsPack6 & 18446742978492891135UL) | (ulong)((ulong)((long)value) << 32);
			this._equippedArmorHead = value;
		}
	}

	public int startingHeadPiece
	{
		get
		{
			this._startingHeadPiece = (int)((this.intsPack6 >> 40) & 255UL);
			return (int)((this.intsPack6 >> 40) & 255UL);
		}
		set
		{
			base.NetworkintsPack6 = (this.intsPack6 & 18446463698244468735UL) | (ulong)((ulong)((long)value) << 40);
			this._startingHeadPiece = value;
		}
	}

	public int equippedArmor
	{
		get
		{
			this._equippedArmor = (int)((this.intsPack6 >> 48) & 255UL);
			return (int)((this.intsPack6 >> 48) & 255UL);
		}
		set
		{
			base.NetworkintsPack6 = (this.intsPack6 & 18374967954648334335UL) | (ulong)((ulong)((long)value) << 48);
			this._equippedArmor = value;
		}
	}

	public int equippedSpecialAbility
	{
		get
		{
			this._equippedSpecialAbility = (int)((this.intsPack6 >> 56) & 255UL);
			return (int)((this.intsPack6 >> 56) & 255UL);
		}
		set
		{
			base.NetworkintsPack6 = (this.intsPack6 & 72057594037927935UL) | (ulong)((ulong)((long)value) << 56);
			this._equippedSpecialAbility = value;
		}
	}

	static ObjectMultAgent()
	{
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultAgent), ObjectMultAgent.kCmdCmdTellServerMyIdentity, new NetworkBehaviour.CmdDelegate(ObjectMultAgent.InvokeCmdCmdTellServerMyIdentity));
		ObjectMultAgent.kTargetRpcTargetVerify = -91104844;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultAgent), ObjectMultAgent.kTargetRpcTargetVerify, new NetworkBehaviour.CmdDelegate(ObjectMultAgent.InvokeRpcTargetVerify));
		ObjectMultAgent.kTargetRpcTargetGetOut = -520507053;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultAgent), ObjectMultAgent.kTargetRpcTargetGetOut, new NetworkBehaviour.CmdDelegate(ObjectMultAgent.InvokeRpcTargetGetOut));
		ObjectMultAgent.kTargetRpcTargetCompletedRebuildChangedObjectsOverTime = -1020001716;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultAgent), ObjectMultAgent.kTargetRpcTargetCompletedRebuildChangedObjectsOverTime, new NetworkBehaviour.CmdDelegate(ObjectMultAgent.InvokeRpcTargetCompletedRebuildChangedObjectsOverTime));
		NetworkCRC.RegisterBehaviour("ObjectMultAgent", 0);
	}

	private void UNetVersion()
	{
	}

	protected static void InvokeCmdCmdTellServerMyIdentity(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTellServerMyIdentity called on client.");
			return;
		}
		((ObjectMultAgent)obj).CmdTellServerMyIdentity(reader.ReadString(), (int)reader.ReadPackedUInt32(), reader.ReadString(), reader.ReadPackedUInt64());
	}

	public void CallCmdTellServerMyIdentity(string myName, int myNum, string myX, ulong other)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTellServerMyIdentity called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTellServerMyIdentity(myName, myNum, myX, other);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultAgent.kCmdCmdTellServerMyIdentity);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myName);
		networkWriter.WritePackedUInt32((uint)myNum);
		networkWriter.Write(myX);
		networkWriter.WritePackedUInt64(other);
		base.SendCommandInternal(networkWriter, 0, "CmdTellServerMyIdentity");
	}

	protected static void InvokeRpcTargetVerify(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetVerify called on server.");
			return;
		}
		((ObjectMultAgent)obj).TargetVerify(ClientScene.readyConnection);
	}

	protected static void InvokeRpcTargetGetOut(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetGetOut called on server.");
			return;
		}
		((ObjectMultAgent)obj).TargetGetOut(ClientScene.readyConnection, reader.ReadBoolean());
	}

	protected static void InvokeRpcTargetCompletedRebuildChangedObjectsOverTime(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetCompletedRebuildChangedObjectsOverTime called on server.");
			return;
		}
		((ObjectMultAgent)obj).TargetCompletedRebuildChangedObjectsOverTime(ClientScene.readyConnection);
	}

	public void CallTargetVerify(NetworkConnection targetConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetVerify called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetVerify called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultAgent.kTargetRpcTargetVerify);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetVerify");
	}

	public void CallTargetGetOut(NetworkConnection targetConnection, bool doBan)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetGetOut called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetGetOut called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultAgent.kTargetRpcTargetGetOut);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(doBan);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetGetOut");
	}

	public void CallTargetCompletedRebuildChangedObjectsOverTime(NetworkConnection targetConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetCompletedRebuildChangedObjectsOverTime called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetCompletedRebuildChangedObjectsOverTime called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultAgent.kTargetRpcTargetCompletedRebuildChangedObjectsOverTime);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetCompletedRebuildChangedObjectsOverTime");
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
