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

	private static int kRpcRpcSetSteamID;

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
		Debug.Log("OnStartLocalPlayer " + this.agent.playerColor.ToString());
		this.GetNetIdentity();
		this.SetIdentity();
		if (!base.isServer)
		{
			this.gc.CreateMultPlayerAgent(base.gameObject, 1);
			base.PingServerRegularly();
		}
		this.agent.startedLocalPlayer = true;
		string[] array = new string[10];
		array[0] = "Did OnStartLocalPlayer: ";
		int num = 1;
		Agent agent = this.agent;
		array[num] = ((agent != null) ? agent.ToString() : null);
		array[2] = " - ";
		array[3] = this.agent.playerUniqueID;
		array[4] = " - ";
		array[5] = base.isServer.ToString();
		array[6] = " - ";
		array[7] = this.agent.localPlayer.ToString();
		array[8] = " - ";
		array[9] = this.agent.playerColor.ToString();
		Debug.Log(string.Concat(array));
		if (this.gc.clientRestoringCharacter)
		{
			if (!this.gc.loadedClientData)
			{
				this.gc.saveGame.LoadClient3();
			}
			this.agent.skillBar.RealStartB();
			return;
		}
		this.gc.loadedClientData = true;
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
		if (this.gc.sessionDataBig.usingSteam || this.gc.usingGDK)
		{
			try
			{
				this.agent.steamID = this.gc.steamGog.GetID();
				this.agent.gdkPlayer = this.gc.usingGDK;
				this.CallCmdTellServerMyIdentity(this.agent.playerUniqueID, this.agent.playerUniqueNum, this.gc.xID, this.agent.steamID, this.gc.usingGDK);
				goto IL_0176;
			}
			catch
			{
				this.CallCmdTellServerMyIdentity(this.agent.playerUniqueID, this.agent.playerUniqueNum, this.gc.xID, 0UL, this.gc.usingGDK);
				goto IL_0176;
			}
		}
		this.CallCmdTellServerMyIdentity(this.agent.playerUniqueID, this.agent.playerUniqueNum, this.gc.xID, 0UL, false);
		IL_0176:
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
			return;
		}
		base.name = "Playerr";
	}

	private string MakeUniqueIdentity()
	{
		if (this.gc.sessionDataBig.multPlayerName != "" && this.gc.sessionDataBig.multPlayerName != null)
		{
			return this.gc.sessionDataBig.multPlayerName;
		}
		return "Playerr" + this.agent.objectNetID.ToString();
	}

	[Command]
	public void CmdTellServerMyIdentity(string myName, int myNum, string myX, ulong other, bool usingGDK)
	{
		string[] array = new string[8];
		array[0] = "CmdTellServerMyIdentity ";
		int num = 1;
		Agent agent = this.agent;
		array[num] = ((agent != null) ? agent.ToString() : null);
		array[2] = " - ";
		array[3] = myName;
		array[4] = " - ";
		array[5] = myNum.ToString();
		array[6] = " - ";
		array[7] = other.ToString();
		Debug.Log(string.Concat(array));
		this.agent.playerUniqueID = myName;
		this.agent.playerUniqueIDLocal = myName;
		this.agent.playerUniqueNum = myNum;
		this.agent.steamID = other;
		this.agent.gdkPlayer = usingGDK;
		bool flag = true;
		if (this.agent != this.gc.playerAgent)
		{
			if (this.gc.networkManagerB.savedMatchPassword != "" && this.gc.networkManagerB.savedMatchPassword != null && this.gc.networkManagerB.savedMatchPassword.ToLower().Trim() != myX.ToLower().Trim() && !this.gc.consoleVersion)
			{
				base.connectionToClient.Disconnect();
				flag = false;
				string[] array2 = new string[6];
				array2[0] = "Password Disconnect: ";
				int num2 = 1;
				Agent agent2 = this.agent;
				array2[num2] = ((agent2 != null) ? agent2.ToString() : null);
				array2[2] = " - ";
				array2[3] = this.gc.networkManagerB.savedMatchPassword.ToLower().Trim();
				array2[4] = " - ";
				array2[5] = myX.ToLower().Trim();
				Debug.Log(string.Concat(array2));
			}
			else if (this.gc.sessionDataBig.banList.Contains(this.agent.playerUniqueID) || this.gc.sessionDataBig.banList.Contains(base.connectionToClient.address) || this.gc.sessionDataBig.banList2.Contains(this.agent.steamID))
			{
				base.connectionToClient.Disconnect();
				flag = false;
				string text = "Ban Disconnect: ";
				Agent agent3 = this.agent;
				Debug.Log(text + ((agent3 != null) ? agent3.ToString() : null));
			}
		}
		if (flag)
		{
			try
			{
				this.agent.verifiedAgent = true;
				this.gc.networkManagerB.verifiedList[this.agent.playerColor - 1] = true;
				if (this.agent != this.gc.playerAgent)
				{
					this.CallTargetVerify(base.connectionToClient);
				}
				string text2 = "Player verified: ";
				Agent agent4 = this.agent;
				Debug.Log(text2 + ((agent4 != null) ? agent4.ToString() : null) + " - " + (this.agent.playerColor - 1).ToString());
			}
			catch
			{
				Debug.LogError("Error verifying player: " + this.agent.playerColor.ToString());
			}
			for (int i = 0; i < this.gc.networkManagerB.networkConnectionList.Count; i++)
			{
				if (this.gc.networkManagerB.networkConnectionList[i] == base.connectionToClient)
				{
					this.gc.networkManagerB.verifiedList[i] = true;
					Debug.Log("Player verified (list): " + i.ToString());
					break;
				}
			}
		}
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			if (this.gc.playerAgentList[j].steamID != 0UL)
			{
				this.gc.playerAgentList[j].objectMultAgent.CallRpcSetSteamID(this.gc.playerAgentList[j].steamID, usingGDK);
			}
		}
	}

	[ClientRpc]
	public void RpcSetSteamID(ulong other, bool usingGDK)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			Debug.Log("Set Multiplayer ID: " + ((this != null) ? this.ToString() : null) + " - " + other.ToString());
			this.agent.steamID = other;
			this.agent.gdkPlayer = usingGDK;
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
		this.gc.networkManagerB.clientVerified = true;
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
					string text = "CheckBadConnectionAgain Error - ";
					NetworkConnection networkConnection2 = networkConnection;
					Debug.LogError(text + ((networkConnection2 != null) ? networkConnection2.ToString() : null));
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
			Debug.Log("RebuildChangedObjectsOverTime count = " + this.changedObjects.Count.ToString());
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
					string text = "Couldn't do RebuildObservers for ";
					ObjectMultPlayfield objectMultPlayfield = this.changedObjects[i];
					Debug.LogError(text + ((objectMultPlayfield != null) ? objectMultPlayfield.ToString() : null));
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
		if (myColor != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myColor);
			if (num <= 2344092557U)
			{
				if (num <= 1859367309U)
				{
					if (num <= 851310790U)
					{
						if (num <= 655783576U)
						{
							if (num != 45660623U)
							{
								if (num == 655783576U)
								{
									if (myColor == "GorillaSkin")
									{
										return 8;
									}
								}
							}
							else if (myColor == "Brown")
							{
								return 21;
							}
						}
						else if (num != 721696580U)
						{
							if (num == 851310790U)
							{
								if (myColor == "Grey")
								{
									return 20;
								}
							}
						}
						else if (myColor == "Black")
						{
							return 19;
						}
					}
					else if (num <= 1769400016U)
					{
						if (num != 1055669224U)
						{
							if (num == 1769400016U)
							{
								if (myColor == "PinkSkin")
								{
									return 1;
								}
							}
						}
						else if (myColor == "PaleSkin")
						{
							return 2;
						}
					}
					else if (num != 1827351814U)
					{
						if (num == 1859367309U)
						{
							if (myColor == "ButlerBotSkin")
							{
								return 11;
							}
						}
					}
					else if (myColor == "White")
					{
						return 18;
					}
				}
				else if (num <= 2091880013U)
				{
					if (num <= 1920678155U)
					{
						if (num != 1897638649U)
						{
							if (num == 1920678155U)
							{
								if (myColor == "Orange")
								{
									return 23;
								}
							}
						}
						else if (myColor == "Blonde")
						{
							return 22;
						}
					}
					else if (num != 2086290502U)
					{
						if (num == 2091880013U)
						{
							if (myColor == "WerewolfSkin")
							{
								return 13;
							}
						}
					}
					else if (myColor == "ZombieSkin4")
					{
						return 17;
					}
				}
				else if (num <= 2136623359U)
				{
					if (num != 2119845740U)
					{
						if (num == 2136623359U)
						{
							if (myColor == "ZombieSkin3")
							{
								return 16;
							}
						}
					}
					else if (myColor == "ZombieSkin2")
					{
						return 15;
					}
				}
				else if (num != 2166136261U)
				{
					if (num != 2170178597U)
					{
						if (num == 2344092557U)
						{
							if (myColor == "Pink")
							{
								return 28;
							}
						}
					}
					else if (myColor == "ZombieSkin1")
					{
						return 14;
					}
				}
				else if (myColor != null)
				{
					if (myColor.Length == 0)
					{
						return 0;
					}
				}
			}
			else if (num <= 3080402321U)
			{
				if (num <= 3041473597U)
				{
					if (num <= 2840840028U)
					{
						if (num != 2743015548U)
						{
							if (num == 2840840028U)
							{
								if (myColor == "Green")
								{
									return 25;
								}
							}
						}
						else if (myColor == "Red")
						{
							return 24;
						}
					}
					else if (num != 3030100443U)
					{
						if (num == 3041473597U)
						{
							if (myColor == "AlienSkin")
							{
								return 12;
							}
						}
					}
					else if (myColor == "CopBotSkin")
					{
						return 10;
					}
				}
				else if (num <= 3072329842U)
				{
					if (num != 3062020639U)
					{
						if (num == 3072329842U)
						{
							if (myColor == "GoldSkin")
							{
								return 5;
							}
						}
					}
					else if (myColor == "Purple")
					{
						return 27;
					}
				}
				else if (num != 3080343741U)
				{
					if (num == 3080402321U)
					{
						if (myColor == "MixedSkin")
						{
							return 4;
						}
					}
				}
				else if (myColor == "SuperPaleSkin")
				{
					return 3;
				}
			}
			else if (num <= 3713311123U)
			{
				if (num <= 3654151273U)
				{
					if (num != 3269103069U)
					{
						if (num == 3654151273U)
						{
							if (myColor == "Yellow")
							{
								return 29;
							}
						}
					}
					else if (myColor == "MechSkin")
					{
						return 33;
					}
				}
				else if (num != 3708558887U)
				{
					if (num == 3713311123U)
					{
						if (myColor == "LightBlackSkin")
						{
							return 6;
						}
					}
				}
				else if (myColor == "X")
				{
					return 31;
				}
			}
			else if (num <= 3923582957U)
			{
				if (num != 3868773078U)
				{
					if (num == 3923582957U)
					{
						if (myColor == "Blue")
						{
							return 26;
						}
					}
				}
				else if (myColor == "RobotSkin")
				{
					return 9;
				}
			}
			else if (num != 3990898019U)
			{
				if (num != 4009631243U)
				{
					if (num == 4072484357U)
					{
						if (myColor == "BlackSkin")
						{
							return 7;
						}
					}
				}
				else if (myColor == "RobotPlayerSkin")
				{
					return 32;
				}
			}
			else if (myColor == "WhiteSkin")
			{
				return 30;
			}
		}
		return 0;
	}

	public string convertIntToColor(int myColor)
	{
		switch (myColor)
		{
		case 0:
			return "";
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
			return "";
		}
	}

	public int convertHairTypeToInt(string myType)
	{
		if (myType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myType);
			if (num <= 1910690632U)
			{
				if (num <= 810547195U)
				{
					if (num <= 218066241U)
					{
						if (num <= 45920094U)
						{
							if (num != 2881694U)
							{
								if (num == 45920094U)
								{
									if (myType == "BangsLong")
									{
										return 4;
									}
								}
							}
							else if (myType == "ButlerBotHead")
							{
								return 32;
							}
						}
						else if (num != 214514339U)
						{
							if (num == 218066241U)
							{
								if (myType == "Suave")
								{
									return 23;
								}
							}
						}
						else if (myType == "GorillaHead")
						{
							return 28;
						}
					}
					else if (num <= 671606740U)
					{
						if (num != 260489172U)
						{
							if (num == 671606740U)
							{
								if (myType == "AssassinMask")
								{
									return 27;
								}
							}
						}
						else if (myType == "FlatLong")
						{
							return 8;
						}
					}
					else if (num != 681580982U)
					{
						if (num != 748080372U)
						{
							if (num == 810547195U)
							{
								if (myType == "None")
								{
									return 35;
								}
							}
						}
						else if (myType == "Wave")
						{
							return 24;
						}
					}
					else if (myType == "Military")
					{
						return 12;
					}
				}
				else if (num <= 1199174097U)
				{
					if (num <= 1011228113U)
					{
						if (num != 922030435U)
						{
							if (num == 1011228113U)
							{
								if (myType == "Spiky")
								{
									return 21;
								}
							}
						}
						else if (myType == "Sidewinder")
						{
							return 20;
						}
					}
					else if (num != 1196351158U)
					{
						if (num == 1199174097U)
						{
							if (myType == "PuffyShort")
							{
								return 19;
							}
						}
					}
					else if (myType == "SlavemasterMask")
					{
						return 26;
					}
				}
				else if (num <= 1381153148U)
				{
					if (num != 1346730186U)
					{
						if (num == 1381153148U)
						{
							if (myType == "Mohawk")
							{
								return 13;
							}
						}
					}
					else if (myType == "NormalHigh")
					{
						return 15;
					}
				}
				else if (num != 1490954098U)
				{
					if (num != 1747333957U)
					{
						if (num == 1910690632U)
						{
							if (myType == "CopBotHead")
							{
								return 33;
							}
						}
					}
					else if (myType == "RobotHead")
					{
						return 29;
					}
				}
				else if (myType == "Normal")
				{
					return 14;
				}
			}
			else if (num <= 3185011468U)
			{
				if (num <= 2470631870U)
				{
					if (num <= 2222636279U)
					{
						if (num != 2166136261U)
						{
							if (num == 2222636279U)
							{
								if (myType == "PuffyLong")
								{
									return 18;
								}
							}
						}
						else if (myType != null)
						{
							if (myType.Length == 0)
							{
								return 0;
							}
						}
					}
					else if (num != 2440564721U)
					{
						if (num == 2470631870U)
						{
							if (myType == "Curtains")
							{
								return 6;
							}
						}
					}
					else if (myType == "Afro")
					{
						return 1;
					}
				}
				else if (num <= 2551345343U)
				{
					if (num != 2473603308U)
					{
						if (num == 2551345343U)
						{
							if (myType == "BangsMedium")
							{
								return 5;
							}
						}
					}
					else if (myType == "Bald")
					{
						return 2;
					}
				}
				else if (num != 2942410728U)
				{
					if (num != 3071950201U)
					{
						if (num == 3185011468U)
						{
							if (myType == "Balding")
							{
								return 3;
							}
						}
					}
					else if (myType == "SpikyShort")
					{
						return 22;
					}
				}
				else if (myType == "Leia")
				{
					return 9;
				}
			}
			else if (num <= 4015815790U)
			{
				if (num <= 3677384175U)
				{
					if (num != 3569569777U)
					{
						if (num == 3677384175U)
						{
							if (myType == "HoboBeard")
							{
								return 10;
							}
						}
					}
					else if (myType == "Hoodie")
					{
						return 25;
					}
				}
				else if (num != 3719658560U)
				{
					if (num != 3909386412U)
					{
						if (num == 4015815790U)
						{
							if (myType == "AlienHead")
							{
								return 34;
							}
						}
					}
					else if (myType == "HologramHead")
					{
						return 30;
					}
				}
				else if (myType == "Cutoff")
				{
					return 7;
				}
			}
			else if (num <= 4052904778U)
			{
				if (num != 4035992024U)
				{
					if (num == 4052904778U)
					{
						if (myType == "MessyLong")
						{
							return 11;
						}
					}
				}
				else if (myType == "RobotPlayerHead")
				{
					return 36;
				}
			}
			else if (num != 4055169558U)
			{
				if (num != 4106007390U)
				{
					if (num == 4288360759U)
					{
						if (myType == "Ponytail")
						{
							return 17;
						}
					}
				}
				else if (myType == "WerewolfHead")
				{
					return 31;
				}
			}
			else if (myType == "Pompadour")
			{
				return 16;
			}
		}
		return 0;
	}

	public string convertIntToHairType(int myType)
	{
		switch (myType)
		{
		case 0:
			return "";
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
			if (status != null && status.Length == 0)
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
			return "";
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
			return "";
		}
	}

	public int convertEyesTypeToInt(string myColor)
	{
		if (myColor != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myColor);
			if (num <= 2166136261U)
			{
				if (num != 1481387412U)
				{
					if (num != 1503483753U)
					{
						if (num == 2166136261U)
						{
							if (myColor != null)
							{
								if (myColor.Length == 0)
								{
									return 0;
								}
							}
						}
					}
					else if (myColor == "EyesCannibal")
					{
						return 4;
					}
				}
				else if (myColor == "EyesWide")
				{
					return 2;
				}
			}
			else if (num <= 3342558140U)
			{
				if (num != 2865582955U)
				{
					if (num == 3342558140U)
					{
						if (myColor == "EyesNarrow")
						{
							return 3;
						}
					}
				}
				else if (myColor == "Eyes")
				{
					return 1;
				}
			}
			else if (num != 3554551101U)
			{
				if (num == 4065758777U)
				{
					if (myColor == "EyesZombie")
					{
						return 5;
					}
				}
			}
			else if (myColor == "EyesDead")
			{
				return 6;
			}
		}
		return 0;
	}

	public string convertIntToEyesType(int myColor)
	{
		switch (myColor)
		{
		case 0:
			return "";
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
			return "";
		}
	}

	public int convertMayorTurnoverToInt(string myColor)
	{
		if (myColor != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myColor);
			if (num <= 2113176473U)
			{
				if (num <= 775589497U)
				{
					if (num != 273252225U)
					{
						if (num != 482366791U)
						{
							if (num == 775589497U)
							{
								if (myColor == "StoleHat")
								{
									return 1;
								}
							}
						}
						else if (myColor == "Dead")
						{
							return 2;
						}
					}
					else if (myColor == "ThreatenedMayor")
					{
						return 8;
					}
				}
				else if (num != 1231239266U)
				{
					if (num != 2027294136U)
					{
						if (num == 2113176473U)
						{
							if (myColor == "Arrested")
							{
								return 3;
							}
						}
					}
					else if (myColor == "Zombified")
					{
						return 5;
					}
				}
				else if (myColor == "DeadWithResurrect")
				{
					return 6;
				}
			}
			else if (num <= 2663160151U)
			{
				if (num != 2166136261U)
				{
					if (num != 2488895426U)
					{
						if (num == 2663160151U)
						{
							if (myColor == "BoughtHat")
							{
								return 10;
							}
						}
					}
					else if (myColor == "KnockedOut")
					{
						return 4;
					}
				}
				else if (myColor != null)
				{
					if (myColor.Length == 0)
					{
						return 0;
					}
				}
			}
			else if (num != 2972945247U)
			{
				if (num != 3386175456U)
				{
					if (num == 4183465247U)
					{
						if (myColor == "Enslaved")
						{
							return 11;
						}
					}
				}
				else if (myColor == "WonElection")
				{
					return 7;
				}
			}
			else if (myColor == "AskedForHat")
			{
				return 9;
			}
		}
		return 0;
	}

	public string convertIntToMayorTurnover(int myColor)
	{
		switch (myColor)
		{
		case 0:
			return "";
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
			return "";
		}
	}

	public int convertSecurityTypeToInt(string myType)
	{
		if (myType != null)
		{
			if (myType != null && myType.Length == 0)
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
			return "";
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
			return "";
		}
	}

	public int convertLevelTypeToInt(string myType)
	{
		if (myType != null)
		{
			if (myType != null && myType.Length == 0)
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
			return "";
		case 1:
			return "Normal";
		case 2:
			return "HomeBase";
		case 3:
			return "Tutorial";
		case 4:
			return "Attract";
		default:
			return "";
		}
	}

	public int convertLevelFeelingToInt(string myFeeling)
	{
		if (myFeeling != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myFeeling);
			if (num <= 1758578471U)
			{
				if (num <= 659772966U)
				{
					if (num != 233907666U)
					{
						if (num != 252685982U)
						{
							if (num == 659772966U)
							{
								if (myFeeling == "Bounty")
								{
									return 9;
								}
							}
						}
						else if (myFeeling == "StatusEffectChange")
						{
							return 11;
						}
					}
					else if (myFeeling == "Killer")
					{
						return 2;
					}
				}
				else if (num != 1311259748U)
				{
					if (num != 1658784058U)
					{
						if (num == 1758578471U)
						{
							if (myFeeling == "FindBombs")
							{
								return 5;
							}
						}
					}
					else if (myFeeling == "Lockdown")
					{
						return 10;
					}
				}
				else if (myFeeling == "Zombies")
				{
					return 6;
				}
			}
			else if (num <= 2372821917U)
			{
				if (num != 1988723855U)
				{
					if (num != 2166136261U)
					{
						if (num == 2372821917U)
						{
							if (myFeeling == "DropBombs")
							{
								return 4;
							}
						}
					}
					else if (myFeeling != null)
					{
						if (myFeeling.Length == 0)
						{
							return 0;
						}
					}
				}
				else if (myFeeling == "Riot")
				{
					return 1;
				}
			}
			else if (num != 2762380474U)
			{
				if (num != 3268034183U)
				{
					if (num == 3598340588U)
					{
						if (myFeeling == "HarmAtIntervals")
						{
							return 3;
						}
					}
				}
				else if (myFeeling == "WarZone")
				{
					return 8;
				}
			}
			else if (myFeeling == "Ooze")
			{
				return 7;
			}
		}
		return 0;
	}

	public string convertIntToLevelFeeling(int myFeeling)
	{
		switch (myFeeling)
		{
		case 0:
			return "";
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
			return "";
		}
	}

	public int convertArmorHeadToInt(string myArmor)
	{
		if (myArmor != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myArmor);
			if (num <= 2166136261U)
			{
				if (num <= 849300266U)
				{
					if (num <= 436851568U)
					{
						if (num != 72888551U)
						{
							if (num == 436851568U)
							{
								if (myArmor == "SoldierHelmet")
								{
									return 14;
								}
							}
						}
						else if (myArmor == "Sunglasses")
						{
							return 15;
						}
					}
					else if (num != 574889604U)
					{
						if (num == 849300266U)
						{
							if (myArmor == "GasMask")
							{
								return 6;
							}
						}
					}
					else if (myArmor == "MayorHat")
					{
						return 12;
					}
				}
				else if (num <= 1681508420U)
				{
					if (num != 971298057U)
					{
						if (num == 1681508420U)
						{
							if (myArmor == "Fedora")
							{
								return 4;
							}
						}
					}
					else if (myArmor == "HardHat")
					{
						return 8;
					}
				}
				else if (num != 2124422114U)
				{
					if (num == 2166136261U)
					{
						if (myArmor != null)
						{
							if (myArmor.Length == 0)
							{
								return 0;
							}
						}
					}
				}
				else if (myArmor == "Cop2Hat")
				{
					return 2;
				}
			}
			else if (num <= 2828311116U)
			{
				if (num <= 2721012369U)
				{
					if (num != 2309156678U)
					{
						if (num == 2721012369U)
						{
							if (myArmor == "HatRed")
							{
								return 10;
							}
						}
					}
					else if (myArmor == "Headphones")
					{
						return 11;
					}
				}
				else if (num != 2776971666U)
				{
					if (num == 2828311116U)
					{
						if (myArmor == "ThiefHat")
						{
							return 16;
						}
					}
				}
				else if (myArmor == "CopHat")
				{
					return 1;
				}
			}
			else if (num <= 3871876529U)
			{
				if (num != 3523006162U)
				{
					if (num == 3871876529U)
					{
						if (myArmor == "HackerGlasses")
						{
							return 7;
						}
					}
				}
				else if (myArmor == "HatBlue")
				{
					return 9;
				}
			}
			else if (num != 4020828622U)
			{
				if (num != 4056824405U)
				{
					if (num == 4093727948U)
					{
						if (myArmor == "FireHelmet")
						{
							return 5;
						}
					}
				}
				else if (myArmor == "SlaveHelmet")
				{
					return 13;
				}
			}
			else if (myArmor == "DoctorHeadLamp")
			{
				return 3;
			}
		}
		return 0;
	}

	public string convertIntToArmorHead(int myArmor)
	{
		switch (myArmor)
		{
		case 0:
			return "";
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
			return "";
		}
	}

	public int convertArmorToInt(string myArmor)
	{
		if (myArmor != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myArmor);
			if (num <= 587132852U)
			{
				if (num != 65411720U)
				{
					if (num != 154522027U)
					{
						if (num == 587132852U)
						{
							if (myArmor == "MoodRing")
							{
								return 6;
							}
						}
					}
					else if (myArmor == "BulletproofVest")
					{
						return 2;
					}
				}
				else if (myArmor == "BraceletStrength")
				{
					return 1;
				}
			}
			else if (num <= 2166136261U)
			{
				if (num != 790870769U)
				{
					if (num == 2166136261U)
					{
						if (myArmor != null)
						{
							if (myArmor.Length == 0)
							{
								return 0;
							}
						}
					}
				}
				else if (myArmor == "CodPiece")
				{
					return 3;
				}
			}
			else if (num != 3057370298U)
			{
				if (num == 3590182600U)
				{
					if (myArmor == "FireproofSuit")
					{
						return 4;
					}
				}
			}
			else if (myArmor == "MayorBadge")
			{
				return 5;
			}
		}
		return 0;
	}

	public string convertIntToArmor(int myArmor)
	{
		switch (myArmor)
		{
		case 0:
			return "";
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
			return "";
		}
	}

	public int convertSpecialAbilityToInt(string myAbility)
	{
		if (myAbility != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myAbility);
			if (num <= 2056724609U)
			{
				if (num <= 687721318U)
				{
					if (num <= 459617651U)
					{
						if (num != 213595888U)
						{
							if (num != 375072429U)
							{
								if (num == 459617651U)
								{
									if (myAbility == "TutorialAbility")
									{
										return 15;
									}
								}
							}
							else if (myAbility == "WaterCannon")
							{
								return 13;
							}
						}
						else if (myAbility == "ChloroformHankie")
						{
							return 4;
						}
					}
					else if (num != 498879471U)
					{
						if (num != 545708802U)
						{
							if (num == 687721318U)
							{
								if (myAbility == "Joke")
								{
									return 8;
								}
							}
						}
						else if (myAbility == "MindControl")
						{
							return 21;
						}
					}
					else if (myAbility == "Bite")
					{
						return 1;
					}
				}
				else if (num <= 1624700090U)
				{
					if (num != 897408417U)
					{
						if (num != 1183256710U)
						{
							if (num == 1624700090U)
							{
								if (myAbility == "Stomp")
								{
									return 22;
								}
							}
						}
						else if (myAbility == "LaserGun")
						{
							return 23;
						}
					}
					else if (myAbility == "Enslave")
					{
						return 5;
					}
				}
				else if (num != 1741773036U)
				{
					if (num != 1933255657U)
					{
						if (num == 2056724609U)
						{
							if (myAbility == "ZombieSpit")
							{
								return 18;
							}
						}
					}
					else if (myAbility == "Handcuffs")
					{
						return 6;
					}
				}
				else if (myAbility == "Lunge")
				{
					return 10;
				}
			}
			else if (num <= 3200209426U)
			{
				if (num <= 2288292173U)
				{
					if (num != 2061591163U)
					{
						if (num != 2166136261U)
						{
							if (num == 2288292173U)
							{
								if (myAbility == "Laptop")
								{
									return 9;
								}
							}
						}
						else if (myAbility != null)
						{
							if (myAbility.Length == 0)
							{
								return 0;
							}
						}
					}
					else if (myAbility == "Cannibalize")
					{
						return 2;
					}
				}
				else if (num != 2391385820U)
				{
					if (num != 2703190414U)
					{
						if (num == 3200209426U)
						{
							if (myAbility == "Toss")
							{
								return 14;
							}
						}
					}
					else if (myAbility == "PowerSap")
					{
						return 19;
					}
				}
				else if (myAbility == "ProtectiveShell")
				{
					return 20;
				}
			}
			else if (num <= 3474116847U)
			{
				if (num != 3293489385U)
				{
					if (num != 3329130761U)
					{
						if (num == 3474116847U)
						{
							if (myAbility == "Possess")
							{
								return 11;
							}
						}
					}
					else if (myAbility == "StealingGlove")
					{
						return 12;
					}
				}
				else if (myAbility == "InvisibleLimitedItem")
				{
					return 7;
				}
			}
			else if (num != 3863828683U)
			{
				if (num != 3985696913U)
				{
					if (num == 4245105032U)
					{
						if (myAbility == "WerewolfTransform")
						{
							return 16;
						}
					}
				}
				else if (myAbility == "Charge")
				{
					return 3;
				}
			}
			else if (myAbility == "WerewolfLunge")
			{
				return 17;
			}
		}
		return 0;
	}

	public string convertIntToSpecialAbility(int myAbility)
	{
		switch (myAbility)
		{
		case 0:
			return "";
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
			return "";
		}
	}

	public bool functional
	{
		get
		{
			this._functional = (this.boolsPack2 & 1U) > 0U;
			return (this.boolsPack2 & 1U) > 0U;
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
			this._hackable = ((this.boolsPack2 >> 1) & 1U) > 0U;
			return ((this.boolsPack2 >> 1) & 1U) > 0U;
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
			this._interactable = ((this.boolsPack2 >> 2) & 1U) > 0U;
			return ((this.boolsPack2 >> 2) & 1U) > 0U;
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
			this._someoneInteracting = ((this.boolsPack2 >> 3) & 1U) > 0U;
			return ((this.boolsPack2 >> 3) & 1U) > 0U;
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
			this._noHighlighting = ((this.boolsPack2 >> 4) & 1U) > 0U;
			return ((this.boolsPack2 >> 4) & 1U) > 0U;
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
			this._frozen = (this.boolsPack & 1U) > 0U;
			return (this.boolsPack & 1U) > 0U;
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
			this._mindControlled = ((this.boolsPack >> 1) & 1U) > 0U;
			return ((this.boolsPack >> 1) & 1U) > 0U;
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
			this._burnt = ((this.boolsPack >> 2) & 1U) > 0U;
			return ((this.boolsPack >> 2) & 1U) > 0U;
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
			this._shrunk = ((this.boolsPack >> 3) & 1U) > 0U;
			return ((this.boolsPack >> 3) & 1U) > 0U;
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
			this._hasMayorBadge = ((this.boolsPack >> 4) & 1U) > 0U;
			return ((this.boolsPack >> 4) & 1U) > 0U;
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
			this._dancing = ((this.boolsPack >> 5) & 1U) > 0U;
			return ((this.boolsPack >> 5) & 1U) > 0U;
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
			this._arrested = ((this.boolsPack >> 6) & 1U) > 0U;
			return ((this.boolsPack >> 6) & 1U) > 0U;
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
			this._disappeared = ((this.boolsPack >> 7) & 1U) > 0U;
			return ((this.boolsPack >> 7) & 1U) > 0U;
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
			this._underWater = ((this.boolsPack >> 8) & 1U) > 0U;
			return ((this.boolsPack >> 8) & 1U) > 0U;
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
			this._sleeping = ((this.boolsPack >> 9) & 1U) > 0U;
			return ((this.boolsPack >> 9) & 1U) > 0U;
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
			this._knockedOut = ((this.boolsPack >> 10) & 1U) > 0U;
			return ((this.boolsPack >> 10) & 1U) > 0U;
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
			this._multWalking = ((this.boolsPack >> 11) & 1U) > 0U;
			return ((this.boolsPack >> 11) & 1U) > 0U;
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
			this._dead = ((this.boolsPack >> 12) & 1U) > 0U;
			return ((this.boolsPack >> 12) & 1U) > 0U;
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
			this._isOperating = ((this.boolsPack >> 13) & 1U) > 0U;
			return ((this.boolsPack >> 13) & 1U) > 0U;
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
			this._tripped = ((this.boolsPack >> 14) & 1U) > 0U;
			return ((this.boolsPack >> 14) & 1U) > 0U;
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
			this._fellInHole = ((this.boolsPack >> 15) & 1U) > 0U;
			return ((this.boolsPack >> 15) & 1U) > 0U;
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
			this._hasKey = ((this.boolsPack >> 16) & 1U) > 0U;
			return ((this.boolsPack >> 16) & 1U) > 0U;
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
			this._hasSafeCombination = ((this.boolsPack >> 17) & 1U) > 0U;
			return ((this.boolsPack >> 17) & 1U) > 0U;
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
			this._hasQuestItem = ((this.boolsPack >> 18) & 1U) > 0U;
			return ((this.boolsPack >> 18) & 1U) > 0U;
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
			this._hasAttacked = ((this.boolsPack >> 19) & 1U) > 0U;
			return ((this.boolsPack >> 19) & 1U) > 0U;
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
			this._rescuingForQuest = ((this.boolsPack >> 20) & 1U) > 0U;
			return ((this.boolsPack >> 20) & 1U) > 0U;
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
			this._mustBeGuilty = ((this.boolsPack >> 21) & 1U) > 0U;
			return ((this.boolsPack >> 21) & 1U) > 0U;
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
			this._mustBeInnocent = ((this.boolsPack >> 22) & 1U) > 0U;
			return ((this.boolsPack >> 22) & 1U) > 0U;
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
			this._rioter = ((this.boolsPack >> 23) & 1U) > 0U;
			return ((this.boolsPack >> 23) & 1U) > 0U;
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
			this._effectsOnSpawn = ((this.boolsPack >> 24) & 1U) > 0U;
			return ((this.boolsPack >> 24) & 1U) > 0U;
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
			this._hidden = ((this.boolsPack >> 25) & 1U) > 0U;
			return ((this.boolsPack >> 25) & 1U) > 0U;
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
			this._didAsk = ((this.boolsPack >> 26) & 1U) > 0U;
			return ((this.boolsPack >> 26) & 1U) > 0U;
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
			this._superSpecialAbility = ((this.boolsPack >> 27) & 1U) > 0U;
			return ((this.boolsPack >> 27) & 1U) > 0U;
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
			this._diminutive = ((this.boolsPack >> 28) & 1U) > 0U;
			return ((this.boolsPack >> 28) & 1U) > 0U;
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
			this._shirtless = ((this.boolsPack >> 29) & 1U) > 0U;
			return ((this.boolsPack >> 29) & 1U) > 0U;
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
			this._pantsless = ((this.boolsPack >> 30) & 1U) > 0U;
			return ((this.boolsPack >> 30) & 1U) > 0U;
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
			this._beamsEnabled = ((this.boolsPack >> 31) & 1U) > 0U;
			return ((this.boolsPack >> 31) & 1U) > 0U;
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
			this._assassinTargetExtra = ((this.boolsPack2 >> 5) & 1U) > 0U;
			return ((this.boolsPack2 >> 5) & 1U) > 0U;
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
			this._offeredOfficeDrone = ((this.boolsPack2 >> 6) & 1U) > 0U;
			return ((this.boolsPack2 >> 6) & 1U) > 0U;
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
			this._cantDoMoreTasks = ((this.boolsPack2 >> 7) & 1U) > 0U;
			return ((this.boolsPack2 >> 7) & 1U) > 0U;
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
			this._hasTracks = ((this.boolsPack2 >> 8) & 1U) > 0U;
			return ((this.boolsPack2 >> 8) & 1U) > 0U;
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
			this._quickGame = ((this.boolsPack2 >> 9) & 1U) > 0U;
			return ((this.boolsPack2 >> 9) & 1U) > 0U;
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
			this._pvp = ((this.boolsPack2 >> 10) & 1U) > 0U;
			return ((this.boolsPack2 >> 10) & 1U) > 0U;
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
			this._serverInitiallyFull = ((this.boolsPack2 >> 11) & 1U) > 0U;
			return ((this.boolsPack2 >> 11) & 1U) > 0U;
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
			this._notReadyToEnterLevel = ((this.boolsPack2 >> 12) & 1U) > 0U;
			return ((this.boolsPack2 >> 12) & 1U) > 0U;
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
			this._finishedLevel = ((this.boolsPack2 >> 13) & 1U) > 0U;
			return ((this.boolsPack2 >> 13) & 1U) > 0U;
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
			this._hostPlayer = ((this.boolsPack2 >> 14) & 1U) > 0U;
			return ((this.boolsPack2 >> 14) & 1U) > 0U;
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
			this._combatInGunRange = ((this.boolsPack2 >> 15) & 1U) > 0U;
			return ((this.boolsPack2 >> 15) & 1U) > 0U;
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
			this._combatCanSee = ((this.boolsPack2 >> 16) & 1U) > 0U;
			return ((this.boolsPack2 >> 16) & 1U) > 0U;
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
			this._combatTookDrugs = ((this.boolsPack2 >> 17) & 1U) > 0U;
			return ((this.boolsPack2 >> 17) & 1U) > 0U;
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
			this._secretWerewolf = ((this.boolsPack2 >> 18) & 1U) > 0U;
			return ((this.boolsPack2 >> 18) & 1U) > 0U;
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
			this._assassinTarget = ((this.boolsPack2 >> 19) & 1U) > 0U;
			return ((this.boolsPack2 >> 19) & 1U) > 0U;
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
			this._ghost = ((this.boolsPack2 >> 20) & 1U) > 0U;
			return ((this.boolsPack2 >> 20) & 1U) > 0U;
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
			this._offeredDrink = ((this.boolsPack2 >> 21) & 1U) > 0U;
			return ((this.boolsPack2 >> 21) & 1U) > 0U;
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
			this._defaultSwimming = ((this.boolsPack2 >> 22) & 1U) > 0U;
			return ((this.boolsPack2 >> 22) & 1U) > 0U;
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
			this._networkTransformOff = ((this.boolsPack2 >> 23) & 1U) > 0U;
			return ((this.boolsPack2 >> 23) & 1U) > 0U;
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
			this._secretShapeShifter = ((this.boolsPack2 >> 24) & 1U) > 0U;
			return ((this.boolsPack2 >> 24) & 1U) > 0U;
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
			this.explosiveStimulatorRunning = ((this.boolsPack2 >> 25) & 1U) > 0U;
			return ((this.boolsPack2 >> 25) & 1U) > 0U;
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
			this.emptyInventoryPickpocket = ((this.boolsPack2 >> 26) & 1U) > 0U;
			return ((this.boolsPack2 >> 26) & 1U) > 0U;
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
			this.shookDown = ((this.boolsPack2 >> 27) & 1U) > 0U;
			return ((this.boolsPack2 >> 27) & 1U) > 0U;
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
			this.bodyGuarded = ((this.boolsPack2 >> 28) & 1U) > 0U;
			return ((this.boolsPack2 >> 28) & 1U) > 0U;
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
			this.hasCourierPackage = ((this.boolsPack2 >> 29) & 1U) > 0U;
			return ((this.boolsPack2 >> 29) & 1U) > 0U;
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
			this.previouslyHadCourierPackage = ((this.boolsPack2 >> 30) & 1U) > 0U;
			return ((this.boolsPack2 >> 30) & 1U) > 0U;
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
			this.guardTarget = ((this.boolsPack2 >> 31) & 1U) > 0U;
			return ((this.boolsPack2 >> 31) & 1U) > 0U;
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
		ObjectMultAgent.kRpcRpcSetSteamID = -1172227339;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultAgent), ObjectMultAgent.kRpcRpcSetSteamID, new NetworkBehaviour.CmdDelegate(ObjectMultAgent.InvokeRpcRpcSetSteamID));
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
		((ObjectMultAgent)obj).CmdTellServerMyIdentity(reader.ReadString(), (int)reader.ReadPackedUInt32(), reader.ReadString(), reader.ReadPackedUInt64(), reader.ReadBoolean());
	}

	public void CallCmdTellServerMyIdentity(string myName, int myNum, string myX, ulong other, bool usingGDK)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTellServerMyIdentity called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTellServerMyIdentity(myName, myNum, myX, other, usingGDK);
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
		networkWriter.Write(usingGDK);
		base.SendCommandInternal(networkWriter, 0, "CmdTellServerMyIdentity");
	}

	protected static void InvokeRpcRpcSetSteamID(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetSteamID called on server.");
			return;
		}
		((ObjectMultAgent)obj).RpcSetSteamID(reader.ReadPackedUInt64(), reader.ReadBoolean());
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

	public void CallRpcSetSteamID(ulong other, bool usingGDK)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetSteamID called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultAgent.kRpcRpcSetSteamID);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt64(other);
		networkWriter.Write(usingGDK);
		this.SendRPCInternal(networkWriter, 0, "RpcSetSteamID");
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

	public override void PreStartClient()
	{
		base.PreStartClient();
	}
}
