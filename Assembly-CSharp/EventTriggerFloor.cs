using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class EventTriggerFloor : ObjectReal
{
	public List<Agent> agentsOnEventTrigger = new List<Agent>();

	[SyncVar]
	public string triggerState;

	[SyncVar]
	public int triggerCount;

	[SyncVar]
	public bool triggerBool;

	[SyncVar]
	public int triggerInt;

	[SyncVar]
	public string triggerType;

	public Agent triggerAgent;

	public bool canEnter;

	public bool canExit;

	public bool wallsBroken;

	public void SetVars()
	{
		this.notRealObject = true;
		base.Networkinteractable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
		base.GetComponent<BoxCollider2D>().size = new Vector2(0.64f, 0.64f);
		this.objectSprite.GetComponent<BoxCollider2D>().size = new Vector2(0.4f, 0.52f);
		this.hasLateUpdate = true;
		this.canEnter = true;
		if (this.gc.serverPlayer)
		{
			this.NetworktriggerState = "Initial";
		}
		this.powerBoxShutDown = true;
		this.importantToClient = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		base.StopAllCoroutines();
		this.agentsOnEventTrigger = new List<Agent>();
		this.NetworktriggerState = string.Empty;
		this.NetworktriggerCount = 0;
		this.NetworktriggerBool = false;
		this.NetworktriggerInt = 0;
		this.NetworktriggerType = string.Empty;
		this.triggerAgent = null;
		this.canEnter = false;
		this.canExit = false;
		this.wallsBroken = false;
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
		if (this.startingChunkRealDescription == "Arena")
		{
			this.NetworktriggerType = "ArenaEnter";
			if (!this.gc.serverPlayer)
			{
				base.StartCoroutine(this.SetArenaWallsInitialState());
			}
		}
		else if (this.startingChunkRealDescription == "DeportationCenter")
		{
			this.NetworktriggerType = "DeportationCenter";
		}
		else if (this.startingChunkRealDescription == "ConfiscationCenter")
		{
			this.NetworktriggerType = "ConfiscationCenter";
			base.MinimapDisplay();
		}
		else if (this.startingChunkRealDescription == "DanceClub")
		{
			this.NetworktriggerType = "MayorDancePosition";
		}
		else if (this.startingChunkRealDescription == "Bathhouse")
		{
			this.NetworktriggerType = "MayorSwimPosition";
		}
		else if (this.startingChunkRealDescription == "MayorOffice")
		{
			this.NetworktriggerType = "MayorOfficePosition";
		}
		else if (this.startingChunkRealDescription == "PodiumPark" && this.gc.serverPlayer)
		{
			if (this.extraVar == 0)
			{
				this.NetworktriggerType = "MayorElectionResultsPosition";
			}
			else if (this.extraVar == 1)
			{
				this.NetworktriggerType = "ClerkElectionResultsPosition";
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
		string text = this.triggerType;
		if (text != null)
		{
			if (text == "ArenaEnter")
			{
				if (this.functional)
				{
					this.ArenaEnter(myAgent);
				}
			}
		}
	}

	public void DoTriggerExit(Agent myAgent)
	{
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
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
			if (objectReal.objectName == "LaserEmitter" && objectReal.startingChunk == this.startingChunk)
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
			this.NetworktriggerState = "FightStarted";
			this.NetworktriggerCount = list.Count;
			base.StartCoroutine(this.ArenaCoroutine(myAgent, list, list2, door));
		}
		else
		{
			myAgent.objectMult.ObjectAction(this.objectNetID, "ArenaEnter");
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
					if (agent2.startingChunk == this.startingChunk && agent2.ownerID == 0 && (agent2.mostRecentGoalCode == goalType.NoiseReact || agent2.mostRecentGoalCode == goalType.Idle))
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
			if (agent4.startingChunk == this.startingChunk && agent4.ownerID == 0 && (agent4.mostRecentGoalCode == goalType.NoiseReact || agent4.mostRecentGoalCode == goalType.Idle))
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
		}
		for (int num3 = 0; num3 < playerTeamList.Count; num3++)
		{
			playerTeamList[num3].arenaFighting = false;
			playerTeamList[num3].wallDestroyDetector.DisableIfPossible();
		}
		if (allDead && !this.wallsBroken)
		{
			this.NetworktriggerState = "NeedToPayOut";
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
			this.NetworktriggerState = "Cheated";
		}
		else
		{
			this.NetworktriggerState = "NoPayout";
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
		while (!this.gc.loadComplete)
		{
			yield return null;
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

	private void UNetVersion()
	{
	}

	public string NetworktriggerState
	{
		get
		{
			return this.triggerState;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.triggerState, 1048576U);
		}
	}

	public int NetworktriggerCount
	{
		get
		{
			return this.triggerCount;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.triggerCount, 2097152U);
		}
	}

	public bool NetworktriggerBool
	{
		get
		{
			return this.triggerBool;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.triggerBool, 4194304U);
		}
	}

	public int NetworktriggerInt
	{
		get
		{
			return this.triggerInt;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.triggerInt, 8388608U);
		}
	}

	public string NetworktriggerType
	{
		get
		{
			return this.triggerType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.triggerType, 16777216U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.triggerState);
			writer.WritePackedUInt32((uint)this.triggerCount);
			writer.Write(this.triggerBool);
			writer.WritePackedUInt32((uint)this.triggerInt);
			writer.Write(this.triggerType);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.triggerState);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.triggerCount);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.triggerBool);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.triggerInt);
		}
		if ((base.syncVarDirtyBits & 16777216U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.triggerType);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.triggerState = reader.ReadString();
			this.triggerCount = (int)reader.ReadPackedUInt32();
			this.triggerBool = reader.ReadBoolean();
			this.triggerInt = (int)reader.ReadPackedUInt32();
			this.triggerType = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.triggerState = reader.ReadString();
		}
		if ((num & 2097152) != 0)
		{
			this.triggerCount = (int)reader.ReadPackedUInt32();
		}
		if ((num & 4194304) != 0)
		{
			this.triggerBool = reader.ReadBoolean();
		}
		if ((num & 8388608) != 0)
		{
			this.triggerInt = (int)reader.ReadPackedUInt32();
		}
		if ((num & 16777216) != 0)
		{
			this.triggerType = reader.ReadString();
		}
	}
}
