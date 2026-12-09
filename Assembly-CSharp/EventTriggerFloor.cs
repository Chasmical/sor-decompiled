using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventTriggerFloor : ObjectReal
{
	public List<Agent> agentsOnEventTrigger = new List<Agent>();

	public Agent triggerAgent;

	public bool canEnter;

	public bool canExit;

	public bool wallsBroken;

	public string triggerState
	{
		get
		{
			return this.ora.objectString1;
		}
		set
		{
			this.ora.NetworkobjectString1 = value;
		}
	}

	public int triggerCount
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public bool triggerBool
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public int triggerInt
	{
		get
		{
			return this.ora.objectInt2;
		}
		set
		{
			this.ora.objectInt2 = value;
		}
	}

	public string triggerType
	{
		get
		{
			return this.ora.objectString2;
		}
		set
		{
			this.ora.NetworkobjectString2 = value;
		}
	}

	public void SetVars()
	{
		this.notRealObject = true;
		base.interactable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
		if (!this.gc.streamingWorld)
		{
			base.GetComponent<BoxCollider2D>().size = new Vector2(0.64f, 0.64f);
			this.objectSprite.GetComponent<BoxCollider2D>().size = new Vector2(0.4f, 0.52f);
		}
		this.hasLateUpdate = true;
		this.canEnter = true;
		this.powerBoxShutDown = true;
		this.importantToClient = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		base.StopAllCoroutines();
		this.agentsOnEventTrigger = new List<Agent>();
		if (this.triggerState != string.Empty)
		{
			this.triggerState = string.Empty;
		}
		if (this.triggerCount != 0)
		{
			this.triggerCount = 0;
		}
		if (this.triggerBool)
		{
			this.triggerBool = false;
		}
		if (this.triggerInt != 0)
		{
			this.triggerInt = 0;
		}
		if (this.triggerType != string.Empty)
		{
			this.triggerType = string.Empty;
		}
		this.triggerAgent = null;
		this.canEnter = false;
		this.canExit = false;
		this.wallsBroken = false;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.triggerState != string.Empty || this.triggerBool || this.triggerCount != 0 || this.triggerInt != 0)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
		}
		else
		{
			base.CheckSaveWorldData();
		}
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.stringList[elementPosition] = this.triggerState;
		worldData.boolList[elementPosition] = this.triggerBool;
		worldData.intList[elementPosition] = this.triggerCount;
		worldData.intList2[elementPosition] = this.triggerInt;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.triggerState = worldData.stringList[elementPosition];
		this.triggerBool = worldData.boolList[elementPosition];
		this.triggerCount = worldData.intList[elementPosition];
		this.triggerInt = worldData.intList2[elementPosition];
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.serverPlayer)
		{
			this.triggerState = "Initial";
		}
		if (base.startingChunkRealDescription == "Arena")
		{
			this.triggerType = "ArenaEnter";
			if (!this.gc.serverPlayer)
			{
				base.StartCoroutine(this.SetArenaWallsInitialState());
			}
		}
		else if (base.startingChunkRealDescription == "DeportationCenter")
		{
			this.triggerType = "DeportationCenter";
		}
		else if (base.startingChunkRealDescription == "ConfiscationCenter")
		{
			this.triggerType = "ConfiscationCenter";
			base.MinimapDisplay();
		}
		else if (base.startingChunkRealDescription == "DanceClub")
		{
			this.triggerType = "MayorDancePosition";
		}
		else if (base.startingChunkRealDescription == "Bathhouse")
		{
			this.triggerType = "MayorSwimPosition";
		}
		else if (base.startingChunkRealDescription == "MayorOffice")
		{
			this.triggerType = "MayorOfficePosition";
		}
		else if (base.startingChunkRealDescription == "PodiumPark" && this.gc.serverPlayer)
		{
			if (this.extraVar == 0)
			{
				this.triggerType = "MayorElectionResultsPosition";
			}
			else if (this.extraVar == 1)
			{
				this.triggerType = "ClerkElectionResultsPosition";
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (this.canEnter && other.CompareTag("Agent"))
		{
			Agent component = other.GetComponent<Agent>();
			this.agentsOnEventTrigger.Add(component);
			this.DoTriggerEnter(component);
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (this.canExit && other.CompareTag("Agent"))
		{
			Agent component = other.GetComponent<Agent>();
			this.agentsOnEventTrigger.Remove(component);
			this.DoTriggerExit(component);
		}
	}

	public void DoTriggerEnter(Agent myAgent)
	{
		string triggerType = this.triggerType;
		if (triggerType != null)
		{
			if (triggerType == "ArenaEnter")
			{
				if (base.functional)
				{
					this.ArenaEnter(myAgent);
				}
			}
		}
	}

	public void DoTriggerExit(Agent myAgent)
	{
		string triggerType = this.triggerType;
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
		}
	}

	public Door FindArenaDoor()
	{
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "Door")
			{
				Door door = (Door)this.gc.objectRealList[i];
				if (door.startingChunkReal == this.startingChunkReal)
				{
					TileData tileData = this.gc.tileInfo.GetTileData(door.tr.position);
					if (tileData.arenaFloor)
					{
						return door;
					}
				}
			}
		}
		return null;
	}

	public void ArenaEnter(Agent myAgent)
	{
		if (this.triggerState != "FightSignedUp")
		{
			return;
		}
		this.canEnter = false;
		this.canExit = false;
		Door door = this.FindArenaDoor();
		door.CloseDoor(myAgent);
		this.SetArenaWallsHard();
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (objectReal.objectName == "LaserEmitter" && objectReal.startingChunk == base.startingChunk)
			{
				LaserEmitter laserEmitter = (LaserEmitter)objectReal;
				if (!laserEmitter.isOtherEmitter)
				{
					laserEmitter.LaserOff();
				}
			}
		}
		if (this.gc.serverPlayer)
		{
			myAgent.objectMult.ObjectAction(this.objectNetID, "SetArenaWallsHard");
			List<Agent> list = new List<Agent>();
			List<Agent> list2 = new List<Agent>();
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if (agent.arenaBattler)
				{
					if (agent.startingChunkReal == this.startingChunkReal)
					{
						agent.relationships.SetRel(myAgent, "Hateful");
						agent.relationships.SetRelHate(myAgent, 5);
						myAgent.relationships.SetRel(agent, "Hateful");
						myAgent.relationships.SetRelHate(agent, 5);
						agent.wontFlee = true;
						agent.oma.mustBeGuilty = true;
						list.Add(agent);
					}
					agent.arenaFighting = true;
				}
				else if (agent.curTileData.arenaFloor)
				{
					list2.Add(agent);
					agent.arenaFighting = true;
				}
			}
			if (!list2.Contains(myAgent))
			{
				list2.Add(myAgent);
			}
			this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, myAgent, "Normal", myAgent);
			this.triggerState = "FightStarted";
			this.triggerCount = list.Count;
			base.StartCoroutine(this.ArenaCoroutine(myAgent, list, list2, door));
		}
		else
		{
			myAgent.objectMult.ObjectAction(this.objectNetID, "ArenaEnter");
			myAgent.arenaFighting = true;
		}
	}

	private IEnumerator ArenaCoroutine(Agent myAgent, List<Agent> arenaAgentList, List<Agent> playerTeamList, Door myDoor)
	{
		bool allDead = false;
		bool playerTeamDead = false;
		int testCount = 0;
		float timeToCheer = 0f;
		do
		{
			allDead = true;
			playerTeamDead = true;
			for (int i = 0; i < arenaAgentList.Count; i++)
			{
				if (!arenaAgentList[i].dead && !arenaAgentList[i].zombified)
				{
					allDead = false;
					break;
				}
			}
			for (int j = 0; j < playerTeamList.Count; j++)
			{
				if (!playerTeamList[j].dead)
				{
					playerTeamDead = false;
					break;
				}
			}
			testCount++;
			if (testCount == 20)
			{
				playerTeamList.Clear();
				for (int k = 0; k < this.gc.agentList.Count; k++)
				{
					Agent agent = this.gc.agentList[k];
					if (agent.curTileData.arenaFloor && !agent.arenaBattler)
					{
						playerTeamList.Add(agent);
						agent.arenaFighting = true;
					}
				}
			}
			timeToCheer -= Time.deltaTime;
			if (timeToCheer <= 0f)
			{
				timeToCheer = (float)global::UnityEngine.Random.Range(3, 6);
				List<Agent> list = new List<Agent>();
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					Agent agent2 = this.gc.agentList[l];
					if (agent2.startingChunk == base.startingChunk && agent2.ownerID == 0 && (agent2.mostRecentGoalCode == goalType.NoiseReact || agent2.mostRecentGoalCode == goalType.Idle))
					{
						list.Add(agent2);
					}
				}
				if (list.Count > 0)
				{
					Agent agent3 = list[global::UnityEngine.Random.Range(0, list.Count)];
					int num = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
					agent3.SayDialogue("CheerFight_" + num);
				}
			}
			yield return null;
		}
		while (!allDead && !playerTeamDead);
		yield return new WaitForSeconds(0.3f);
		myDoor.OpenDoor(myAgent);
		this.SetArenaWallsNormal();
		myAgent.objectMult.ObjectAction(this.objectNetID, "SetArenaWallsNormal");
		for (int m = 0; m < this.gc.agentList.Count; m++)
		{
			Agent agent4 = this.gc.agentList[m];
			if (agent4.startingChunk == base.startingChunk && agent4.ownerID == 0 && (agent4.mostRecentGoalCode == goalType.NoiseReact || agent4.mostRecentGoalCode == goalType.Idle))
			{
				int num2 = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
				agent4.SayDialogue("CheerFightOver_" + num2);
				if (agent4.relationships.GetRelCode(myAgent) == relStatus.Neutral)
				{
					agent4.relationships.SetRel(myAgent, "Friendly");
				}
			}
		}
		for (int n = 0; n < arenaAgentList.Count; n++)
		{
			arenaAgentList[n].arenaFighting = false;
			arenaAgentList[n].wallDestroyDetector.DisableIfPossible();
			base.StartCoroutine(arenaAgentList[n].wallDestroyDetector.RevertWallDestroyDetector(true));
		}
		for (int num3 = 0; num3 < playerTeamList.Count; num3++)
		{
			playerTeamList[num3].arenaFighting = false;
			playerTeamList[num3].wallDestroyDetector.DisableIfPossible();
			base.StartCoroutine(playerTeamList[num3].wallDestroyDetector.RevertWallDestroyDetector(true));
		}
		if (allDead && !this.wallsBroken)
		{
			this.triggerState = "NeedToPayOut";
			for (int num4 = 0; num4 < playerTeamList.Count; num4++)
			{
				Agent agent5 = playerTeamList[num4];
				if (agent5.localPlayer)
				{
					this.gc.unlocks.DoUnlockEarly("WinArenaFight", "Extra");
				}
				else if (this.gc.multiplayerMode)
				{
					agent5.objectMult.CallRpcUnlockEarly("WinArenaFight", "Extra");
				}
			}
		}
		else if (playerTeamList.Count > 1 || this.wallsBroken)
		{
			this.triggerState = "Cheated";
		}
		else
		{
			this.triggerState = "NoPayout";
			for (int num5 = 0; num5 < arenaAgentList.Count; num5++)
			{
				if (!arenaAgentList[num5].dead)
				{
					for (int num6 = 0; num6 < this.gc.agentList.Count; num6++)
					{
						Agent agent6 = this.gc.agentList[num6];
						if (arenaAgentList[num5].relationships.GetRelCode(agent6) == relStatus.Hostile)
						{
							arenaAgentList[num5].relationships.SetRel(agent6, "Neutral");
							arenaAgentList[num5].relationships.SetRelHate(agent6, 0);
							agent6.relationships.SetRel(arenaAgentList[num5], "Neutral");
							agent6.relationships.SetRelHate(arenaAgentList[num5], 0);
						}
					}
				}
			}
		}
		yield break;
	}

	private IEnumerator SetArenaWallsInitialState()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if (this.triggerState == "FightStarted")
		{
			this.SetArenaWallsHard();
		}
		yield break;
	}

	public void SetArenaWallsHard()
	{
		for (int i = 0; i < this.gc.wallsList.Count; i++)
		{
			if (this.gc.wallsList[i].layer == 21 && this.gc.tileInfo.GetTileData(this.gc.wallsList[i].transform.position).arenaFloor)
			{
				this.gc.wallsList[i].layer = 9;
			}
		}
	}

	public void SetArenaWallsNormal()
	{
		for (int i = 0; i < this.gc.wallsList.Count; i++)
		{
			if (this.gc.wallsList[i].layer == 9 && this.gc.tileInfo.GetTileData(this.gc.wallsList[i].transform.position).arenaFloor && this.gc.wallsList[i].name.Contains("Glass"))
			{
				this.gc.wallsList[i].layer = 21;
			}
		}
		this.gc.playerAgent.arenaFighting = false;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "ArenaEnter"))
			{
				if (!(myAction == "SetArenaWallsHard"))
				{
					if (myAction == "SetArenaWallsNormal")
					{
						if (!this.gc.serverPlayer)
						{
							this.SetArenaWallsNormal();
						}
					}
				}
				else if (!this.gc.serverPlayer)
				{
					this.SetArenaWallsHard();
				}
			}
			else
			{
				this.ArenaEnter(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}
}
