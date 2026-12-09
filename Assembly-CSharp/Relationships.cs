using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Relationships : MonoBehaviour
{
	private GameController gc;

	private Agent agent;

	public List<Relationship> RelList = new List<Relationship>();

	public List<Relationship> RelList2 = new List<Relationship>();

	public List<Agent> hateList = new List<Agent>();

	public List<Agent> alignedList = new List<Agent>();

	public List<Agent> loyalList = new List<Agent>();

	public List<Agent> alignedLoyalList = new List<Agent>();

	public List<int> alignedStreamingList = new List<int>();

	public List<int> loyalStreamingList = new List<int>();

	public List<int> friendlyStreamingList = new List<int>();

	public List<int> submissiveStreamingList = new List<int>();

	public List<int> neutralStreamingList = new List<int>();

	public List<int> annoyedStreamingList = new List<int>();

	public List<int> hostileStreamingList = new List<int>();

	public bool resettingAllRelationships;

	private Agent cantAddStrikesAgent;

	public bool joiningParty;

	public bool lastSawGoalSpecial;

	public int curTeamSize;

	public float timeSinceLastTeamSizeCheck;

	private int protectOwnedNoiseNum;

	private Coroutine recentMindControlAgentCoroutine;

	private Coroutine recentMindControlAgentInHoleCoroutine;

	private bool checkedDefaultGoal;

	private bool defaultGoalCuriousObject;

	public void RevertAllVars()
	{
		if (!this.gc.streamingWorld)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				try
				{
					Agent agent = this.gc.agentList[i];
					for (int j = 0; j < agent.relationships.RelList.Count; j++)
					{
						Relationship relationship = agent.relationships.RelList[j];
						if (relationship.agent.agentID == this.agent.agentID)
						{
							agent.relationships.RelList.Remove(relationship);
						}
					}
				}
				catch
				{
				}
			}
		}
		this.RelList.Clear();
		if (!this.gc.streamingWorld)
		{
			this.RelList2.Clear();
			for (int k = 0; k < 150; k++)
			{
				this.RelList2.Add(new Relationship());
			}
		}
		else
		{
			for (int l = 0; l < this.RelList2.Count; l++)
			{
				this.RelList2[l].RevertRelationship(false);
			}
		}
		this.hateList.Clear();
		this.loyalList.Clear();
		this.alignedList.Clear();
		this.alignedLoyalList.Clear();
		this.lastSawGoalSpecial = false;
		this.curTeamSize = 0;
		this.timeSinceLastTeamSizeCheck = 0f;
		this.protectOwnedNoiseNum = 0;
		this.checkedDefaultGoal = false;
		this.defaultGoalCuriousObject = false;
		this.alignedStreamingList.Clear();
		this.loyalStreamingList.Clear();
		this.friendlyStreamingList.Clear();
		this.submissiveStreamingList.Clear();
		this.neutralStreamingList.Clear();
		this.annoyedStreamingList.Clear();
		this.hostileStreamingList.Clear();
	}

	public void SaveWorldDataRels(WorldDataAgent worldData, int elementPosition)
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (this.agent.streamingChunkObjectID != agent.streamingChunkObjectID && (agent.streamingChunkLoaded || agent.isPlayer != 0 || agent.hasEmployer))
			{
				Relationship relationship = this.GetRelationship(agent);
				if (relationship.relTypeCode != relationship.initialRelTypeCode)
				{
					switch (relationship.relTypeCode)
					{
					case relStatus.Neutral:
						if (!worldData.relsList[elementPosition].neutralList.Contains(agent.streamingChunkObjectID))
						{
							worldData.relsList[elementPosition].neutralList.Add(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].alignedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].loyalList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].friendlyList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].submissiveList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].annoyedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].hostileList.Remove(agent.streamingChunkObjectID);
						}
						break;
					case relStatus.Aligned:
						if (!worldData.relsList[elementPosition].alignedList.Contains(agent.streamingChunkObjectID))
						{
							worldData.relsList[elementPosition].alignedList.Add(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].loyalList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].friendlyList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].submissiveList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].neutralList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].annoyedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].hostileList.Remove(agent.streamingChunkObjectID);
						}
						break;
					case relStatus.Loyal:
						if (!worldData.relsList[elementPosition].loyalList.Contains(agent.streamingChunkObjectID))
						{
							worldData.relsList[elementPosition].loyalList.Add(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].alignedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].friendlyList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].submissiveList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].neutralList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].annoyedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].hostileList.Remove(agent.streamingChunkObjectID);
						}
						break;
					case relStatus.Friendly:
						if (!worldData.relsList[elementPosition].friendlyList.Contains(agent.streamingChunkObjectID))
						{
							worldData.relsList[elementPosition].friendlyList.Add(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].alignedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].loyalList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].submissiveList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].neutralList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].annoyedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].hostileList.Remove(agent.streamingChunkObjectID);
						}
						break;
					case relStatus.Annoyed:
						if (!worldData.relsList[elementPosition].annoyedList.Contains(agent.streamingChunkObjectID))
						{
							worldData.relsList[elementPosition].annoyedList.Add(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].alignedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].loyalList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].friendlyList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].submissiveList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].neutralList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].hostileList.Remove(agent.streamingChunkObjectID);
						}
						break;
					case relStatus.Hostile:
						if (!worldData.relsList[elementPosition].hostileList.Contains(agent.streamingChunkObjectID))
						{
							worldData.relsList[elementPosition].hostileList.Add(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].alignedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].loyalList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].friendlyList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].submissiveList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].neutralList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].annoyedList.Remove(agent.streamingChunkObjectID);
						}
						break;
					case relStatus.Submissive:
						if (!worldData.relsList[elementPosition].submissiveList.Contains(agent.streamingChunkObjectID))
						{
							worldData.relsList[elementPosition].submissiveList.Add(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].alignedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].loyalList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].friendlyList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].neutralList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].annoyedList.Remove(agent.streamingChunkObjectID);
							worldData.relsList[elementPosition].hostileList.Remove(agent.streamingChunkObjectID);
						}
						break;
					}
				}
				if (this.agent.startingChunk != agent.startingChunk && agent.isPlayer == 0)
				{
					Relationship relationship2 = agent.relationships.GetRelationship(this.agent);
					if (relationship2.relTypeCode != relationship2.initialRelTypeCode)
					{
						switch (relationship2.relTypeCode)
						{
						case relStatus.Neutral:
							if (!agent.relationships.neutralStreamingList.Contains(agent.streamingChunkObjectID))
							{
								agent.relationships.neutralStreamingList.Add(this.agent.streamingChunkObjectID);
							}
							break;
						case relStatus.Aligned:
							if (!agent.relationships.alignedStreamingList.Contains(agent.streamingChunkObjectID))
							{
								agent.relationships.alignedStreamingList.Add(this.agent.streamingChunkObjectID);
							}
							break;
						case relStatus.Loyal:
							if (!agent.relationships.loyalStreamingList.Contains(agent.streamingChunkObjectID))
							{
								agent.relationships.loyalStreamingList.Add(this.agent.streamingChunkObjectID);
							}
							break;
						case relStatus.Friendly:
							if (!agent.relationships.friendlyStreamingList.Contains(agent.streamingChunkObjectID))
							{
								agent.relationships.friendlyStreamingList.Add(this.agent.streamingChunkObjectID);
							}
							break;
						case relStatus.Annoyed:
							if (!agent.relationships.annoyedStreamingList.Contains(agent.streamingChunkObjectID))
							{
								agent.relationships.annoyedStreamingList.Add(this.agent.streamingChunkObjectID);
							}
							break;
						case relStatus.Hostile:
							if (!agent.relationships.hostileStreamingList.Contains(agent.streamingChunkObjectID))
							{
								agent.relationships.hostileStreamingList.Add(this.agent.streamingChunkObjectID);
							}
							break;
						case relStatus.Submissive:
							if (!agent.relationships.submissiveStreamingList.Contains(agent.streamingChunkObjectID))
							{
								agent.relationships.submissiveStreamingList.Add(this.agent.streamingChunkObjectID);
							}
							break;
						}
					}
				}
			}
		}
		for (int j = 0; j < this.alignedStreamingList.Count; j++)
		{
			if (!worldData.relsList[elementPosition].alignedList.Contains(this.alignedStreamingList[j]))
			{
				worldData.relsList[elementPosition].alignedList.Add(this.alignedStreamingList[j]);
			}
		}
		for (int k = 0; k < this.loyalStreamingList.Count; k++)
		{
			if (!worldData.relsList[elementPosition].loyalList.Contains(this.loyalStreamingList[k]))
			{
				worldData.relsList[elementPosition].loyalList.Add(this.loyalStreamingList[k]);
			}
		}
		for (int l = 0; l < this.friendlyStreamingList.Count; l++)
		{
			if (!worldData.relsList[elementPosition].friendlyList.Contains(this.friendlyStreamingList[l]))
			{
				worldData.relsList[elementPosition].friendlyList.Add(this.friendlyStreamingList[l]);
			}
		}
		for (int m = 0; m < this.submissiveStreamingList.Count; m++)
		{
			if (!worldData.relsList[elementPosition].submissiveList.Contains(this.submissiveStreamingList[m]))
			{
				worldData.relsList[elementPosition].submissiveList.Add(this.submissiveStreamingList[m]);
			}
		}
		for (int n = 0; n < this.neutralStreamingList.Count; n++)
		{
			if (!worldData.relsList[elementPosition].neutralList.Contains(this.neutralStreamingList[n]))
			{
				worldData.relsList[elementPosition].neutralList.Add(this.neutralStreamingList[n]);
			}
		}
		for (int num = 0; num < this.annoyedStreamingList.Count; num++)
		{
			if (!worldData.relsList[elementPosition].annoyedList.Contains(this.annoyedStreamingList[num]))
			{
				worldData.relsList[elementPosition].annoyedList.Add(this.annoyedStreamingList[num]);
			}
		}
		for (int num2 = 0; num2 < this.hostileStreamingList.Count; num2++)
		{
			if (!worldData.relsList[elementPosition].hostileList.Contains(this.hostileStreamingList[num2]))
			{
				worldData.relsList[elementPosition].hostileList.Add(this.hostileStreamingList[num2]);
			}
		}
	}

	public void LoadWorldDataRels(WorldDataAgent worldData, int elementPosition)
	{
		for (int i = 0; i < worldData.relsList[elementPosition].alignedList.Count; i++)
		{
			this.alignedStreamingList.Add(worldData.relsList[elementPosition].alignedList[i]);
		}
		for (int j = 0; j < worldData.relsList[elementPosition].loyalList.Count; j++)
		{
			this.loyalStreamingList.Add(worldData.relsList[elementPosition].loyalList[j]);
		}
		for (int k = 0; k < worldData.relsList[elementPosition].friendlyList.Count; k++)
		{
			this.friendlyStreamingList.Add(worldData.relsList[elementPosition].friendlyList[k]);
		}
		for (int l = 0; l < worldData.relsList[elementPosition].submissiveList.Count; l++)
		{
			this.neutralStreamingList.Add(worldData.relsList[elementPosition].submissiveList[l]);
		}
		for (int m = 0; m < worldData.relsList[elementPosition].neutralList.Count; m++)
		{
			this.submissiveStreamingList.Add(worldData.relsList[elementPosition].neutralList[m]);
		}
		for (int n = 0; n < worldData.relsList[elementPosition].annoyedList.Count; n++)
		{
			this.annoyedStreamingList.Add(worldData.relsList[elementPosition].annoyedList[n]);
		}
		for (int num = 0; num < worldData.relsList[elementPosition].hostileList.Count; num++)
		{
			this.hostileStreamingList.Add(worldData.relsList[elementPosition].hostileList[num]);
		}
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
		for (int i = 0; i < 150; i++)
		{
			this.RelList2.Add(new Relationship());
		}
	}

	private void Start()
	{
	}

	public void SetupInterests()
	{
		bool flag = this.gc.percentChance(50);
		foreach (ObjectReal objectReal in this.gc.objectRealList)
		{
			bool flag2 = false;
			if (this.gc.levelType == "HomeBase")
			{
				if (objectReal.extraVar == this.agent.extraVar && objectReal.extraVar != 0)
				{
					flag2 = true;
				}
			}
			else
			{
				if (!objectReal.noInterest && this.agent.prisoner == objectReal.prisonObject && (!objectReal.objectWall || this.agent.prisoner != 0))
				{
					TileData tileData = this.gc.tileInfo.GetTileData(this.agent.tr.position);
					TileData tileData2 = this.gc.tileInfo.GetTileData(objectReal.tr.position);
					if (objectReal.owner > 0 && objectReal.owner != this.agent.ownerID)
					{
						if ((tileData2.owner != 0 || tileData.owner <= 0 || this.agent.ownerID != 0) && tileData.owner == objectReal.owner && objectReal.startingChunk == this.agent.startingChunk)
						{
							flag2 = true;
						}
					}
					else if ((objectReal.owner <= 0 || objectReal.owner != this.agent.ownerID || this.agent.startingChunk == objectReal.startingChunk) && (objectReal.owner != 0 || this.agent.ownerID <= 0) && (objectReal.owner != 0 || tileData.owner <= 0) && (tileData2.owner != 0 || tileData.owner <= 0 || this.agent.ownerID != 0) && objectReal.startingChunk == this.agent.startingChunk)
					{
						flag2 = true;
					}
				}
				if (flag2 && !this.gc.tileInfo.IsIndoors(objectReal.tr.position) && (this.agent.oma.modProtectsProperty != 0 || this.gc.levelFeeling == "Lockdown" || this.gc.levelFeeling == "Riot" || this.gc.levelFeeling == "HarmAtIntervals" || this.gc.levelFeeling == "Ooze"))
				{
					flag2 = false;
				}
				if (flag2 && this.agent.startingChunkReal != null && !flag && this.agent.startingChunkReal.chunkSize != "Normal" && Vector2.Distance(objectReal.tr.position, this.agent.tr.position) > 10.24f)
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				Interest interest = new Interest();
				interest.interestValue = 50f;
				interest.interestValueMax = 50f;
				interest.playfieldObject = objectReal;
				interest.playfieldObjectID = objectReal.objectRealID;
				this.agent.interests.Add(interest);
			}
		}
		if (this.agent.patrolNum == 0 && this.agent.defaultGoalCode == goalType.Patrol)
		{
			PatrolPoint patrolPoint = null;
			float num = 9999f;
			for (int i = 0; i < this.gc.patrolPointList.Count; i++)
			{
				PatrolPoint patrolPoint2 = this.gc.patrolPointList[i];
				float num2 = Vector2.Distance(this.agent.tr.position, patrolPoint2.tr.position);
				if (num2 < num && patrolPoint2.startingChunk == this.agent.startingChunk)
				{
					patrolPoint = patrolPoint2;
					num = num2;
				}
			}
			if (patrolPoint != null)
			{
				this.agent.patrolNum = patrolPoint.patrolNum;
			}
		}
		foreach (PatrolPoint patrolPoint3 in this.gc.patrolPointList)
		{
			if (this.agent.patrolNum == patrolPoint3.patrolNum && this.agent.startingChunk == patrolPoint3.startingChunk && this.agent.curPatrolPoint == -1)
			{
				float num3 = 999999f;
				PatrolPoint patrolPoint4 = null;
				foreach (PatrolPoint patrolPoint5 in this.gc.patrolPointList)
				{
					if (this.agent.patrolNum == patrolPoint5.patrolNum && this.agent.startingChunk == patrolPoint5.startingChunk)
					{
						PatrolPointInterest patrolPointInterest = new PatrolPointInterest();
						patrolPointInterest.patrolPoint = patrolPoint5;
						this.agent.patrolPointInterests.Add(patrolPointInterest);
						this.agent.totalPatrolPoints++;
						if (Vector2.Distance(this.agent.tr.position, patrolPoint5.tr.position) < num3)
						{
							num3 = Vector2.Distance(this.agent.tr.position, patrolPoint5.tr.position);
							patrolPoint4 = patrolPoint5;
						}
					}
				}
				this.agent.curPatrolPoint = patrolPoint4.pointNum;
			}
		}
		if (this.agent.interests.Count == 0 && this.agent.defaultGoal == "CuriousObject" && this.agent.ownerID > 0)
		{
			if (this.gc.tileInfo.IsIndoors(this.agent.startingPosition))
			{
				this.agent.SetDefaultGoal("WanderInOwnedProperty");
				return;
			}
			this.agent.SetDefaultGoal("Wander");
		}
	}

	public void IncrementInterests()
	{
		List<Interest> interests = this.agent.interests;
		for (int i = 0; i < interests.Count; i++)
		{
			Interest interest = this.agent.interests[i];
			if (interest.interestValue < interest.interestValueMax)
			{
				interest.interestValue += Time.deltaTime;
			}
		}
		List<PatrolPointInterest> patrolPointInterests = this.agent.patrolPointInterests;
		for (int j = 0; j < patrolPointInterests.Count; j++)
		{
			PatrolPointInterest patrolPointInterest = this.agent.patrolPointInterests[j];
			if (patrolPointInterest.interestValue < patrolPointInterest.interestValueMax)
			{
				patrolPointInterest.interestValue += Time.deltaTime;
			}
		}
	}

	public void AddToRelList2(Agent myAgent, Relationship newRel)
	{
		if (myAgent.agentID >= 150 && myAgent.agentID >= this.RelList2.Count)
		{
			int num = myAgent.agentID - this.RelList2.Count + 1;
			for (int i = 0; i < num; i++)
			{
				this.RelList2.Add(new Relationship());
			}
		}
		this.RelList2[myAgent.agentID] = newRel;
	}

	public void SetupRelationshipList()
	{
		for (int i = 0; i < this.gc.agentListWithBackups.Count; i++)
		{
			if (this.gc.agentListWithBackups[i].agentID != this.agent.agentID)
			{
				bool flag = true;
				Relationship relationship = null;
				bool flag2 = false;
				if (!this.agent.objectAgent)
				{
					for (int j = 0; j < this.RelList.Count; j++)
					{
						try
						{
							if (this.gc.streamingWorld)
							{
								if (this.RelList[j].agent.UID == this.gc.agentListWithBackups[i].UID)
								{
									if (this.RelList[j].agent.agentID == this.gc.agentListWithBackups[i].agentID)
									{
										flag = false;
									}
									else
									{
										relationship = this.RelList[j];
										flag2 = true;
									}
									break;
								}
							}
							else if (this.RelList[j].agent.agentID == this.gc.agentListWithBackups[i].agentID)
							{
								flag = false;
								break;
							}
						}
						catch
						{
							string text = "SetupRelationshipList Error: ";
							Agent agent = this.agent;
							string text2 = ((agent != null) ? agent.ToString() : null);
							string text3 = " - ";
							Agent agent2 = this.RelList[j].agent;
							Debug.LogError(text + text2 + text3 + ((agent2 != null) ? agent2.ToString() : null));
						}
					}
				}
				if (flag)
				{
					Relationship relationship2;
					if (flag2)
					{
						relationship2 = relationship;
						relationship2.RevertRelationship(false);
					}
					else
					{
						relationship2 = new Relationship();
					}
					relationship2.agent = this.gc.agentListWithBackups[i];
					relationship2.thisAgent = this.agent;
					if (!flag2)
					{
						this.RelList.Add(relationship2);
					}
					this.AddToRelList2(relationship2.agent, relationship2);
					if (!this.agent.objectAgent)
					{
						if (this.gc.loadComplete && !this.gc.serverPlayer && (this.agent.playerColor != 0 || relationship2.agent.playerColor != 0))
						{
							if (this.agent.playerColor != 0 && relationship2.agent.playerColor != 0)
							{
								relationship2.SetRelType("Aligned");
								relationship2.SetInitialRelType("Aligned");
								relationship2.relHate = 0f;
							}
							else
							{
								Agent agent3 = this.agent;
								Agent agent4 = relationship2.agent;
								if (relationship2.agent.playerColor != 0)
								{
									agent3 = relationship2.agent;
									agent4 = this.agent;
								}
								if (agent3.playerColor == 2)
								{
									relationship2.SetRelType(agent4.objectMult.GetRelFromInt(agent4.oma.relPlayer2));
								}
								if (agent3.playerColor == 3)
								{
									relationship2.SetRelType(agent4.objectMult.GetRelFromInt(agent4.oma.relPlayer3));
								}
								if (agent3.playerColor == 4)
								{
									relationship2.SetRelType(agent4.objectMult.GetRelFromInt(agent4.oma.relPlayer4));
								}
								relationship2.SetInitialRelType(relationship2.relType);
								if (relationship2.relType == "Hateful")
								{
									relationship2.relHate = 5f;
								}
								else
								{
									relationship2.relHate = 0f;
								}
							}
						}
						else
						{
							relationship2.SetRelType("Neutral");
							relationship2.SetInitialRelType("Neutral");
							relationship2.relHate = 0f;
						}
						this.agent.objectMult.SetRel(relationship2.agent, relationship2.relType);
					}
				}
			}
		}
	}

	public void SetupRelationshipList2()
	{
		for (int i = 0; i < this.RelList.Count; i++)
		{
			Relationship relationship = this.RelList[i];
			try
			{
				if (relationship.agent.agentID != this.agent.agentID)
				{
					bool flag = true;
					Relationship relationship2 = null;
					bool flag2 = false;
					if (!this.agent.objectAgent)
					{
						for (int j = 0; j < relationship.agent.relationships.RelList.Count; j++)
						{
							try
							{
								if (this.gc.streamingWorld)
								{
									if (relationship.agent.relationships.RelList[j].agent.UID == this.agent.UID)
									{
										if (relationship.agent.agentID == this.agent.agentID)
										{
											flag = false;
										}
										else
										{
											relationship2 = relationship.agent.relationships.RelList[j];
											flag2 = true;
										}
										break;
									}
								}
								else if (relationship.agent.relationships.RelList[j].agent.agentID == this.agent.agentID)
								{
									flag = false;
									break;
								}
							}
							catch
							{
								string text = "Error adding relationship x: ";
								Agent agent = this.agent;
								string text2 = ((agent != null) ? agent.ToString() : null);
								string text3 = " - ";
								Agent agent2 = relationship.agent;
								Debug.LogError(text + text2 + text3 + ((agent2 != null) ? agent2.ToString() : null));
							}
						}
					}
					if (flag)
					{
						Relationship relationship3 = null;
						if (flag2)
						{
							relationship3 = relationship2;
							relationship3.RevertRelationship(false);
						}
						else
						{
							relationship3 = new Relationship();
						}
						relationship3.agent = this.agent;
						relationship3.thisAgent = relationship.agent;
						if (!this.agent.objectAgent)
						{
							if (this.gc.loadComplete && !this.gc.serverPlayer && (this.agent.playerColor != 0 || relationship.agent.playerColor != 0))
							{
								if (this.agent.playerColor != 0 && relationship.agent.playerColor != 0)
								{
									relationship3.SetRelType("Aligned");
									relationship3.SetInitialRelType("Aligned");
									relationship3.relHate = 0f;
								}
								else
								{
									Agent agent3 = this.agent;
									Agent agent4 = relationship.agent;
									if (relationship.agent.playerColor != 0)
									{
										agent3 = relationship.agent;
										agent4 = this.agent;
									}
									if (agent3.playerColor == 2)
									{
										relationship3.SetRelType(agent4.objectMult.GetRelFromInt(agent4.oma.relPlayer2));
									}
									if (agent3.playerColor == 3)
									{
										relationship3.SetRelType(agent4.objectMult.GetRelFromInt(agent4.oma.relPlayer3));
									}
									if (agent3.playerColor == 4)
									{
										relationship3.SetRelType(agent4.objectMult.GetRelFromInt(agent4.oma.relPlayer4));
									}
									relationship3.SetInitialRelType(relationship3.relType);
									if (relationship3.relType == "Hateful")
									{
										relationship3.relHate = 5f;
									}
									else
									{
										relationship3.relHate = 0f;
									}
								}
							}
							else
							{
								relationship3.SetRelType("Neutral");
								relationship3.SetInitialRelType("Neutral");
								relationship3.relHate = 0f;
							}
						}
						try
						{
							if (!flag2)
							{
								relationship.agent.relationships.RelList.Add(relationship3);
							}
						}
						catch
						{
							string text4 = "Error adding relationship: ";
							Agent agent5 = this.agent;
							string text5 = ((agent5 != null) ? agent5.ToString() : null);
							string text6 = " - ";
							Agent agent6 = relationship.agent;
							Debug.LogError(text4 + text5 + text6 + ((agent6 != null) ? agent6.ToString() : null));
						}
						try
						{
							relationship.agent.relationships.AddToRelList2(this.agent, relationship3);
						}
						catch
						{
							string text7 = "Error adding relationship 2: ";
							Agent agent7 = this.agent;
							string text8 = ((agent7 != null) ? agent7.ToString() : null);
							string text9 = " - ";
							Agent agent8 = relationship.agent;
							Debug.LogError(text7 + text8 + text9 + ((agent8 != null) ? agent8.ToString() : null));
						}
						if (!this.agent.objectAgent)
						{
							try
							{
								relationship.agent.objectMult.SetRel(this.agent, relationship3.relType);
							}
							catch
							{
								string text10 = "Error adding relationship 4: ";
								Agent agent9 = this.agent;
								string text11 = ((agent9 != null) ? agent9.ToString() : null);
								string text12 = " - ";
								Agent agent10 = relationship.agent;
								Debug.LogError(text10 + text11 + text12 + ((agent10 != null) ? agent10.ToString() : null));
							}
						}
					}
				}
			}
			catch
			{
				string text13 = "Error adding relationship 0: ";
				Agent agent11 = this.agent;
				string text14 = ((agent11 != null) ? agent11.ToString() : null);
				string text15 = " - ";
				Agent agent12 = relationship.agent;
				Debug.LogError(text13 + text14 + text15 + ((agent12 != null) ? agent12.ToString() : null));
			}
		}
	}

	public void ResetAllRelationships()
	{
		this.resettingAllRelationships = true;
		for (int i = 0; i < this.gc.agentListWithBackups.Count; i++)
		{
			Agent agent = this.gc.agentListWithBackups[i];
			for (int j = 0; j < agent.relationships.RelList.Count; j++)
			{
				Relationship relationship = agent.relationships.RelList[j];
				if (relationship.agent == this.agent)
				{
					agent.relationships.RelList.Remove(relationship);
					Relationship relationship2 = new Relationship();
					relationship2.agent = this.agent;
					relationship2.thisAgent = agent;
					relationship2.SetRelType("Neutral");
					relationship2.SetInitialRelType("Neutral");
					relationship2.relHate = 0f;
					agent.relationships.RelList.Add(relationship2);
					agent.relationships.AddToRelList2(this.agent, relationship2);
					agent.relationships.GetRelationship(this.agent).relStrikes = 0;
					agent.objectMult.SetRel(this.agent, relationship2.relType);
					this.SetRel(agent, "Neutral");
					this.SetRelHate(agent, 0);
				}
			}
		}
		base.StartCoroutine(this.ResetAllRelationships2());
	}

	private IEnumerator ResetAllRelationships2()
	{
		yield return new WaitForSeconds(0.1f);
		this.resettingAllRelationships = false;
		yield break;
	}

	public void CopyRelationships(Agent otherAgent)
	{
		Agent agent = null;
		if (otherAgent != null)
		{
			agent = otherAgent.myBackupAgent;
		}
		try
		{
			if (this.agent.isPlayer > 0)
			{
				if (!this.gc.multiplayerMode)
				{
					if (this.agent.isPlayer == 0)
					{
						agent.relationships.RelList.Clear();
						using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Relationship relationship = enumerator.Current;
								Relationship relationship2 = relationship.CopyRelationship();
								agent.relationships.RelList.Add(relationship2);
								agent.relationships.RelList2[relationship.agent.agentID] = relationship2;
							}
							goto IL_0698;
						}
					}
					if (this.agent.isPlayer == 1)
					{
						this.gc.backupAgent1.relationships.RelList.Clear();
						using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Relationship relationship3 = enumerator.Current;
								Relationship relationship4 = relationship3.CopyRelationship();
								this.gc.backupAgent1.relationships.RelList.Add(relationship4);
								this.gc.backupAgent1.relationships.RelList2[relationship3.agent.agentID] = relationship4;
							}
							goto IL_0698;
						}
					}
					if (this.agent.isPlayer == 2)
					{
						this.gc.backupAgent2.relationships.RelList.Clear();
						using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Relationship relationship5 = enumerator.Current;
								Relationship relationship6 = relationship5.CopyRelationship();
								this.gc.backupAgent2.relationships.RelList.Add(relationship6);
								this.gc.backupAgent2.relationships.RelList2[relationship5.agent.agentID] = relationship6;
							}
							goto IL_0698;
						}
					}
					if (this.agent.isPlayer == 3)
					{
						this.gc.backupAgent3.relationships.RelList.Clear();
						using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Relationship relationship7 = enumerator.Current;
								Relationship relationship8 = relationship7.CopyRelationship();
								this.gc.backupAgent3.relationships.RelList.Add(relationship8);
								this.gc.backupAgent3.relationships.RelList2[relationship7.agent.agentID] = relationship8;
							}
							goto IL_0698;
						}
					}
					if (this.agent.isPlayer != 4)
					{
						goto IL_0698;
					}
					this.gc.backupAgent4.relationships.RelList.Clear();
					using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship9 = enumerator.Current;
							Relationship relationship10 = relationship9.CopyRelationship();
							this.gc.backupAgent4.relationships.RelList.Add(relationship10);
							this.gc.backupAgent4.relationships.RelList2[relationship9.agent.agentID] = relationship10;
						}
						goto IL_0698;
					}
				}
				if (this.agent.isPlayer == 0)
				{
					agent.relationships.RelList.Clear();
					using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship11 = enumerator.Current;
							Relationship relationship12 = relationship11.CopyRelationship();
							agent.relationships.RelList.Add(relationship12);
							agent.relationships.RelList2[relationship11.agent.agentID] = relationship12;
						}
						goto IL_0698;
					}
				}
				if (this.agent.playerColor == 1)
				{
					this.gc.backupAgent1.relationships.RelList.Clear();
					using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship13 = enumerator.Current;
							Relationship relationship14 = relationship13.CopyRelationship();
							this.gc.backupAgent1.relationships.RelList.Add(relationship14);
							this.gc.backupAgent1.relationships.RelList2[relationship13.agent.agentID] = relationship14;
						}
						goto IL_0698;
					}
				}
				if (this.agent.playerColor == 2)
				{
					this.gc.backupAgent2.relationships.RelList.Clear();
					using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship15 = enumerator.Current;
							Relationship relationship16 = relationship15.CopyRelationship();
							this.gc.backupAgent2.relationships.RelList.Add(relationship16);
							this.gc.backupAgent2.relationships.RelList2[relationship15.agent.agentID] = relationship16;
						}
						goto IL_0698;
					}
				}
				if (this.agent.playerColor == 3)
				{
					this.gc.backupAgent3.relationships.RelList.Clear();
					using (List<Relationship>.Enumerator enumerator = this.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship17 = enumerator.Current;
							Relationship relationship18 = relationship17.CopyRelationship();
							this.gc.backupAgent3.relationships.RelList.Add(relationship18);
							this.gc.backupAgent3.relationships.RelList2[relationship17.agent.agentID] = relationship18;
						}
						goto IL_0698;
					}
				}
				if (this.agent.playerColor == 4)
				{
					this.gc.backupAgent4.relationships.RelList.Clear();
					foreach (Relationship relationship19 in this.RelList)
					{
						Relationship relationship20 = relationship19.CopyRelationship();
						this.gc.backupAgent4.relationships.RelList.Add(relationship20);
						this.gc.backupAgent4.relationships.RelList2[relationship19.agent.agentID] = relationship20;
					}
				}
			}
			IL_0698:;
		}
		catch
		{
		}
		this.RelList.Clear();
		bool flag = false;
		if (this.agent.name.Contains("Backup"))
		{
			flag = true;
		}
		foreach (Relationship relationship21 in otherAgent.relationships.RelList)
		{
			try
			{
				if (flag)
				{
					relationship21.thisAgent = otherAgent;
				}
				else
				{
					relationship21.thisAgent = this.agent;
				}
				Relationship relationship22 = relationship21.CopyRelationship();
				this.RelList.Add(relationship22);
				this.RelList2[relationship21.agent.agentID] = relationship22;
				if (this.agent.isPlayer > 0 && this.agent != relationship21.agent && (relationship21.agent.isPlayer != 0 || relationship21.agent.employer != null))
				{
					this.RelList.Remove(relationship21);
					if (!this.gc.multiplayerMode)
					{
						if (this.agent.isPlayer == 0)
						{
							relationship22 = agent.relationships.GetRelationship(relationship21.agent).CopyRelationship();
							this.RelList.Add(relationship22);
							this.RelList2[relationship21.agent.agentID] = relationship22;
						}
						else if (this.agent.isPlayer == 1)
						{
							relationship22 = this.gc.backupAgent1.relationships.GetRelationship(relationship21.agent).CopyRelationship();
							this.RelList.Add(relationship22);
							this.RelList2[relationship21.agent.agentID] = relationship22;
						}
						else if (this.agent.isPlayer == 2)
						{
							relationship22 = this.gc.backupAgent2.relationships.GetRelationship(relationship21.agent).CopyRelationship();
							this.RelList.Add(relationship22);
							this.RelList2[relationship21.agent.agentID] = relationship22;
						}
						else if (this.agent.isPlayer == 3)
						{
							relationship22 = this.gc.backupAgent3.relationships.GetRelationship(relationship21.agent).CopyRelationship();
							this.RelList.Add(relationship22);
							this.RelList2[relationship21.agent.agentID] = relationship22;
						}
						else if (this.agent.isPlayer == 4)
						{
							relationship22 = this.gc.backupAgent4.relationships.GetRelationship(relationship21.agent).CopyRelationship();
							this.RelList.Add(relationship22);
							this.RelList2[relationship21.agent.agentID] = relationship22;
						}
					}
					else if (this.agent.isPlayer == 0)
					{
						relationship22 = agent.relationships.GetRelationship(relationship21.agent).CopyRelationship();
						this.RelList.Add(relationship22);
						this.RelList2[relationship21.agent.agentID] = relationship22;
					}
					else if (this.agent.playerColor == 1)
					{
						relationship22 = this.gc.backupAgent1.relationships.GetRelationship(relationship21.agent).CopyRelationship();
						this.RelList.Add(relationship22);
						this.RelList2[relationship21.agent.agentID] = relationship22;
					}
					else if (this.agent.playerColor == 2)
					{
						relationship22 = this.gc.backupAgent2.relationships.GetRelationship(relationship21.agent).CopyRelationship();
						this.RelList.Add(relationship22);
						this.RelList2[relationship21.agent.agentID] = relationship22;
					}
					else if (this.agent.playerColor == 3)
					{
						relationship22 = this.gc.backupAgent3.relationships.GetRelationship(relationship21.agent).CopyRelationship();
						this.RelList.Add(relationship22);
						this.RelList2[relationship21.agent.agentID] = relationship22;
					}
					else if (this.agent.playerColor == 4)
					{
						relationship22 = this.gc.backupAgent4.relationships.GetRelationship(relationship21.agent).CopyRelationship();
						this.RelList.Add(relationship22);
						this.RelList2[relationship21.agent.agentID] = relationship22;
					}
				}
			}
			catch
			{
			}
		}
		foreach (Agent agent2 in this.gc.agentListWithBackups)
		{
			try
			{
				bool flag2;
				if (this.agent.isPlayer > 0)
				{
					flag2 = !(agent2.employer == this.agent) && agent2.isPlayer <= 0;
				}
				else if (agent2.isPlayer == 0 && !agent2.hasEmployer)
				{
					flag2 = true;
				}
				else
				{
					flag2 = false;
					if (this.agent != this.gc.backupAgent1 && this.agent != this.gc.backupAgent2 && this.agent != this.gc.backupAgent3 && this.agent != this.gc.backupAgent4 && this.agent != agent && !agent2.finishedLevel && !agent2.finishedLevelImmediate && !agent2.oma.superSpecialAbility)
					{
						bool flag3 = false;
						if (Vector2.Distance(this.agent.tr.position, agent2.tr.position) < this.agent.LOSRange / agent2.hardToSeeFromDistance && this.agent.movement.HasLOSPosition360(agent2.tr.position))
						{
							flag3 = true;
							if (!agent2.statusEffects.hasTrait("NoPossessHate") && !otherAgent.statusEffects.hasTrait("NoPossessHate"))
							{
								this.agent.relationships.SetRel(agent2, "Hateful");
								this.agent.relationships.AddRelHate(agent2, 5);
								agent2.relationships.SetRel(this.agent, "Hateful");
								agent2.relationships.AddRelHate(this.agent, 5);
							}
							else
							{
								this.agent.relationships.SetRel(agent2, "Neutral");
								this.agent.relationships.SetRelHate(agent2, 0);
								agent2.relationships.SetRel(this.agent, "Neutral");
								agent2.relationships.SetRelHate(this.agent, 0);
							}
						}
						if (!flag3)
						{
							this.agent.relationships.SetRel(agent2, "Neutral");
							this.agent.relationships.SetRelHate(agent2, 0);
							agent2.relationships.SetRel(this.agent, "Neutral");
							agent2.relationships.SetRelHate(this.agent, 0);
						}
					}
				}
				if (agent2 != this.agent && agent2 != otherAgent && flag2 && agent2 != this.gc.backupAgent1 && agent2 != this.gc.backupAgent2 && agent2 != this.gc.backupAgent3 && agent2 != this.gc.backupAgent4 && agent2 != agent && agent2.rescueForQuest == null)
				{
					Relationship relationship23 = agent2.relationships.GetRelationship(this.agent);
					Relationship relationship24 = agent2.relationships.GetRelationship(otherAgent);
					agent2.objectMult.SetRel(this.agent, relationship24.relType);
					relationship23.relType = relationship24.relType;
					relationship23.relTypeCode = relationship24.relTypeCode;
					if (relationship23.relTypeCode == relStatus.Hostile)
					{
						if (!agent2.relationships.hateList.Contains(this.agent))
						{
							agent2.relationships.hateList.Add(this.agent);
						}
					}
					else if (agent2.relationships.hateList.Contains(this.agent))
					{
						agent2.relationships.hateList.Remove(this.agent);
					}
					if (relationship23.relTypeCode == relStatus.Aligned)
					{
						if (!agent2.relationships.alignedList.Contains(this.agent))
						{
							agent2.relationships.alignedList.Add(this.agent);
							agent2.relationships.alignedLoyalList.Add(this.agent);
						}
					}
					else if (agent2.relationships.alignedList.Contains(this.agent))
					{
						agent2.relationships.alignedList.Remove(this.agent);
						agent2.relationships.alignedLoyalList.Remove(this.agent);
					}
					if (relationship23.relTypeCode == relStatus.Loyal)
					{
						if (!agent2.relationships.loyalList.Contains(this.agent))
						{
							agent2.relationships.loyalList.Add(this.agent);
							agent2.relationships.alignedLoyalList.Add(this.agent);
						}
					}
					else if (agent2.relationships.loyalList.Contains(this.agent))
					{
						agent2.relationships.loyalList.Remove(this.agent);
						agent2.relationships.alignedLoyalList.Remove(this.agent);
					}
					relationship23.initialRelType = relationship24.initialRelType;
					relationship23.initialRelTypeCode = relationship24.initialRelTypeCode;
					relationship23.relBeforeRage = relationship24.relBeforeRage;
					relationship23.relBeforeRageCode = relationship24.relBeforeRageCode;
					relationship23.relHate = relationship24.relHate;
					relationship23.relHateBeforeRage = relationship24.relHateBeforeRage;
					relationship23.relBeforeRageOtherAgent = relationship24.relBeforeRageOtherAgent;
					relationship23.relBeforeRageOtherAgentCode = relationship24.relBeforeRageOtherAgentCode;
					relationship23.relStrikes = relationship24.relStrikes;
					relationship23.lastSawPosition = relationship24.lastSawPosition;
					relationship23.lastSawAngle = relationship24.lastSawAngle;
					relationship23.annoyedCountdown = relationship24.annoyedCountdown;
					relationship23.distance = relationship24.distance;
					relationship23.hasLOS = relationship24.hasLOS;
					relationship23.hasLOS360 = relationship24.hasLOS360;
					relationship23.checkedLOS = relationship24.checkedLOS;
					relationship23.checkedLOS360 = relationship24.checkedLOS360;
					relationship23.didLOS360Check = relationship24.didLOS360Check;
					relationship23.LOS360CheckResult = relationship24.LOS360CheckResult;
					relationship23.didDeadBodySearch = relationship24.didDeadBodySearch;
					relationship23.sawProjectileWeapon = relationship24.sawProjectileWeapon;
					relationship23.saidStrike1 = relationship24.saidStrike1;
					relationship23.saidStrike2 = relationship24.saidStrike2;
					relationship23.didAnger = relationship24.didAnger;
					relationship23.didHostile = relationship24.didHostile;
					relationship23.sawUnderBox = relationship24.sawUnderBox;
					relationship23.sawBecomeHidden = relationship24.sawBecomeHidden;
					relationship23.secretHate = relationship24.secretHate;
					relationship23.mechHate = relationship24.mechHate;
					relationship23.didCologne = relationship24.didCologne;
					relationship23.hitNumberOfTimes = relationship24.hitNumberOfTimes;
					relationship23.hitNumberOfTimesInCombat = relationship24.hitNumberOfTimesInCombat;
					relationship23.waterHitNumberOfTimes = relationship24.waterHitNumberOfTimes;
					relationship23.damageDone = relationship24.damageDone;
					relationship23.canBeSetBack = relationship24.canBeSetBack;
					relationship23.toldJoke = relationship24.toldJoke;
					relationship23.randomPeopleAligned = relationship24.randomPeopleAligned;
					relationship23.lastSawTimer = relationship24.lastSawTimer;
					relationship23.brainCyclesSinceLastHomeCheck = relationship24.brainCyclesSinceLastHomeCheck;
					relationship23.lastHomeCheckDistance = relationship24.lastHomeCheckDistance;
					relationship23.blockedFromPathing = relationship24.blockedFromPathing;
				}
			}
			catch
			{
				string text = "CopyRelationships Error 3: ";
				Agent agent3 = agent2;
				Debug.LogError(text + ((agent3 != null) ? agent3.ToString() : null));
			}
		}
	}

	public void RestoreBackupRelationships(Agent otherAgent)
	{
		Agent agent = null;
		if (otherAgent != null)
		{
			agent = otherAgent.myBackupAgent;
		}
		this.RelList.Clear();
		try
		{
			if (!this.gc.multiplayerMode)
			{
				if (this.agent.isPlayer == 0)
				{
					using (List<Relationship>.Enumerator enumerator = agent.relationships.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship = enumerator.Current;
							Relationship relationship2 = relationship.CopyRelationship();
							this.RelList.Add(relationship2);
							this.RelList2[relationship.agent.agentID] = relationship2;
						}
						goto IL_0507;
					}
				}
				if (this.agent.isPlayer == 1)
				{
					using (List<Relationship>.Enumerator enumerator = this.gc.backupAgent1.relationships.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship3 = enumerator.Current;
							Relationship relationship4 = relationship3.CopyRelationship();
							this.RelList.Add(relationship4);
							this.RelList2[relationship3.agent.agentID] = relationship4;
						}
						goto IL_0507;
					}
				}
				if (this.agent.isPlayer == 2)
				{
					using (List<Relationship>.Enumerator enumerator = this.gc.backupAgent2.relationships.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship5 = enumerator.Current;
							Relationship relationship6 = relationship5.CopyRelationship();
							this.RelList.Add(relationship6);
							this.RelList2[relationship5.agent.agentID] = relationship6;
						}
						goto IL_0507;
					}
				}
				if (this.agent.isPlayer == 3)
				{
					using (List<Relationship>.Enumerator enumerator = this.gc.backupAgent3.relationships.RelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Relationship relationship7 = enumerator.Current;
							Relationship relationship8 = relationship7.CopyRelationship();
							this.RelList.Add(relationship8);
							this.RelList2[relationship7.agent.agentID] = relationship8;
						}
						goto IL_0507;
					}
				}
				if (this.agent.isPlayer != 4)
				{
					goto IL_0507;
				}
				using (List<Relationship>.Enumerator enumerator = this.gc.backupAgent4.relationships.RelList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Relationship relationship9 = enumerator.Current;
						Relationship relationship10 = relationship9.CopyRelationship();
						this.RelList.Add(relationship10);
						this.RelList2[relationship9.agent.agentID] = relationship10;
					}
					goto IL_0507;
				}
			}
			if (this.agent.isPlayer == 0)
			{
				using (List<Relationship>.Enumerator enumerator = agent.relationships.RelList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Relationship relationship11 = enumerator.Current;
						Relationship relationship12 = relationship11.CopyRelationship();
						this.RelList.Add(relationship12);
						this.RelList2[relationship11.agent.agentID] = relationship12;
					}
					goto IL_0507;
				}
			}
			if (this.agent.playerColor == 1)
			{
				using (List<Relationship>.Enumerator enumerator = this.gc.backupAgent1.relationships.RelList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Relationship relationship13 = enumerator.Current;
						Relationship relationship14 = relationship13.CopyRelationship();
						this.RelList.Add(relationship14);
						this.RelList2[relationship13.agent.agentID] = relationship14;
					}
					goto IL_0507;
				}
			}
			if (this.agent.playerColor == 2)
			{
				using (List<Relationship>.Enumerator enumerator = this.gc.backupAgent2.relationships.RelList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Relationship relationship15 = enumerator.Current;
						Relationship relationship16 = relationship15.CopyRelationship();
						this.RelList.Add(relationship16);
						this.RelList2[relationship15.agent.agentID] = relationship16;
					}
					goto IL_0507;
				}
			}
			if (this.agent.playerColor == 3)
			{
				using (List<Relationship>.Enumerator enumerator = this.gc.backupAgent3.relationships.RelList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Relationship relationship17 = enumerator.Current;
						Relationship relationship18 = relationship17.CopyRelationship();
						this.RelList.Add(relationship18);
						this.RelList2[relationship17.agent.agentID] = relationship18;
					}
					goto IL_0507;
				}
			}
			if (this.agent.playerColor == 4)
			{
				foreach (Relationship relationship19 in this.gc.backupAgent4.relationships.RelList)
				{
					Relationship relationship20 = relationship19.CopyRelationship();
					this.RelList.Add(relationship20);
					this.RelList2[relationship19.agent.agentID] = relationship20;
				}
			}
			IL_0507:;
		}
		catch
		{
		}
		foreach (Agent agent2 in this.gc.agentListWithBackups)
		{
			try
			{
				if (agent2 != this.agent && agent2 != otherAgent && agent2 != this.gc.backupAgent1 && agent2 != this.gc.backupAgent2 && agent2 != this.gc.backupAgent3 && agent2 != this.gc.backupAgent4 && agent2 != agent && agent2.employer != this.agent && agent2.isPlayer == 0 && agent2.rescueForQuest == null)
				{
					Relationship relationship21 = agent2.relationships.GetRelationship(this.agent);
					Relationship relationship22;
					if (!this.gc.multiplayerMode)
					{
						if (this.agent.isPlayer == 0)
						{
							relationship22 = agent2.relationships.GetRelationship(agent);
						}
						else if (this.agent.isPlayer == 1)
						{
							relationship22 = agent2.relationships.GetRelationship(this.gc.backupAgent1);
						}
						else
						{
							relationship22 = agent2.relationships.GetRelationship(this.gc.backupAgent2);
						}
					}
					else if (this.agent.playerColor == 0)
					{
						relationship22 = agent2.relationships.GetRelationship(agent);
					}
					else if (this.agent.playerColor == 1)
					{
						relationship22 = agent2.relationships.GetRelationship(this.gc.backupAgent1);
					}
					else if (this.agent.playerColor == 2)
					{
						relationship22 = agent2.relationships.GetRelationship(this.gc.backupAgent2);
					}
					else if (this.agent.playerColor == 3)
					{
						relationship22 = agent2.relationships.GetRelationship(this.gc.backupAgent3);
					}
					else
					{
						relationship22 = agent2.relationships.GetRelationship(this.gc.backupAgent4);
					}
					agent2.objectMult.SetRel(this.agent, relationship22.relType);
					relationship21.relType = relationship22.relType;
					relationship21.relTypeCode = relationship22.relTypeCode;
					if (relationship21.relTypeCode == relStatus.Hostile)
					{
						if (!agent2.relationships.hateList.Contains(this.agent))
						{
							agent2.relationships.hateList.Add(this.agent);
						}
					}
					else if (agent2.relationships.hateList.Contains(this.agent))
					{
						agent2.relationships.hateList.Remove(this.agent);
					}
					if (relationship21.relTypeCode == relStatus.Aligned)
					{
						if (!agent2.relationships.alignedList.Contains(this.agent))
						{
							agent2.relationships.alignedList.Add(this.agent);
							agent2.relationships.alignedLoyalList.Add(this.agent);
						}
					}
					else if (agent2.relationships.alignedList.Contains(this.agent))
					{
						agent2.relationships.alignedList.Remove(this.agent);
						agent2.relationships.alignedLoyalList.Remove(this.agent);
					}
					if (relationship21.relTypeCode == relStatus.Loyal)
					{
						if (!agent2.relationships.loyalList.Contains(this.agent))
						{
							agent2.relationships.loyalList.Add(this.agent);
							agent2.relationships.alignedLoyalList.Add(this.agent);
						}
					}
					else if (agent2.relationships.loyalList.Contains(this.agent))
					{
						agent2.relationships.loyalList.Remove(this.agent);
						agent2.relationships.alignedLoyalList.Remove(this.agent);
					}
					relationship21.initialRelType = relationship22.initialRelType;
					relationship21.initialRelTypeCode = relationship22.initialRelTypeCode;
					relationship21.relBeforeRage = relationship22.relBeforeRage;
					relationship21.relBeforeRageCode = relationship22.relBeforeRageCode;
					relationship21.relHate = relationship22.relHate;
					relationship21.relHateBeforeRage = relationship22.relHateBeforeRage;
					relationship21.relBeforeRageOtherAgent = relationship22.relBeforeRageOtherAgent;
					relationship21.relBeforeRageOtherAgentCode = relationship22.relBeforeRageOtherAgentCode;
					relationship21.relStrikes = relationship22.relStrikes;
					relationship21.lastSawPosition = relationship22.lastSawPosition;
					relationship21.lastSawAngle = relationship22.lastSawAngle;
					relationship21.annoyedCountdown = relationship22.annoyedCountdown;
					relationship21.distance = relationship22.distance;
					relationship21.hasLOS = relationship22.hasLOS;
					relationship21.hasLOS360 = relationship22.hasLOS360;
					relationship21.checkedLOS = relationship22.checkedLOS;
					relationship21.checkedLOS360 = relationship22.checkedLOS360;
					relationship21.didLOS360Check = relationship22.didLOS360Check;
					relationship21.LOS360CheckResult = relationship22.LOS360CheckResult;
					relationship21.didDeadBodySearch = relationship22.didDeadBodySearch;
					relationship21.sawProjectileWeapon = relationship22.sawProjectileWeapon;
					relationship21.saidStrike1 = relationship22.saidStrike1;
					relationship21.saidStrike2 = relationship22.saidStrike2;
					relationship21.didAnger = relationship22.didAnger;
					relationship21.didHostile = relationship22.didHostile;
					relationship21.sawUnderBox = relationship22.sawUnderBox;
					relationship21.sawBecomeHidden = relationship22.sawBecomeHidden;
					relationship21.secretHate = relationship22.secretHate;
					relationship21.mechHate = relationship22.mechHate;
					relationship21.didCologne = relationship22.didCologne;
					relationship21.hitNumberOfTimes = relationship22.hitNumberOfTimes;
					relationship21.hitNumberOfTimesInCombat = relationship22.hitNumberOfTimesInCombat;
					relationship21.waterHitNumberOfTimes = relationship22.waterHitNumberOfTimes;
					relationship21.damageDone = relationship22.damageDone;
					relationship21.canBeSetBack = relationship22.canBeSetBack;
					relationship21.toldJoke = relationship22.toldJoke;
					relationship21.randomPeopleAligned = relationship22.randomPeopleAligned;
					relationship21.lastSawTimer = relationship22.lastSawTimer;
					relationship21.brainCyclesSinceLastHomeCheck = relationship22.brainCyclesSinceLastHomeCheck;
					relationship21.lastHomeCheckDistance = relationship22.lastHomeCheckDistance;
					relationship21.blockedFromPathing = relationship22.blockedFromPathing;
				}
			}
			catch
			{
			}
		}
	}

	public void CopyImportantStats(Agent otherAgent)
	{
		this.CopyImportantStats(otherAgent, true);
	}

	public void CopyImportantStats(Agent otherAgent, bool changeHealth)
	{
		try
		{
			this.agent.customCharacterData = otherAgent.customCharacterData;
			this.agent.ownerID = otherAgent.ownerID;
			this.agent.prisonEscape = otherAgent.prisonEscape;
			this.agent.startingChunk = otherAgent.startingChunk;
			this.agent.startingChunkReal = otherAgent.startingChunkReal;
			this.agent.hasStartingChunkReal = otherAgent.hasStartingChunkReal;
			this.agent.startingChunkRealDescription = otherAgent.startingChunkRealDescription;
			this.agent.startingSector = otherAgent.startingSector;
			this.agent.startingPosition = otherAgent.startingPosition;
			this.agent.startingAngle = otherAgent.startingAngle;
			this.agent.spawnedInChunk = otherAgent.spawnedInChunk;
			this.agent.defaultGoal = otherAgent.defaultGoal;
			this.agent.defaultGoalCode = otherAgent.defaultGoalCode;
			this.agent.curPatrolPoint = otherAgent.curPatrolPoint;
			this.agent.startingDir = otherAgent.startingDir;
			this.agent.sitAndListenToJoke = otherAgent.sitAndListenToJoke;
			this.agent.oma.mustBeGuilty = otherAgent.oma.mustBeGuilty;
			this.agent.oma.mustBeInnocent = otherAgent.oma.mustBeInnocent;
			this.agent.oma.rioter = otherAgent.oma.rioter;
			this.agent.swimWaterID = otherAgent.swimWaterID;
			this.agent.strengthStatMod = otherAgent.strengthStatMod;
			this.agent.speedStatMod = otherAgent.speedStatMod;
			this.agent.enduranceStatMod = otherAgent.enduranceStatMod;
			this.agent.accuracyStatMod = otherAgent.accuracyStatMod;
			this.agent.SetStrength(this.agent.strengthStatMod);
			this.agent.SetSpeed(this.agent.speedStatMod);
			this.agent.SetEndurance(this.agent.enduranceStatMod);
			this.agent.SetAccuracy(this.agent.accuracyStatMod);
			this.agent.patrolNum = otherAgent.patrolNum;
			this.agent.totalPatrolPoints = otherAgent.totalPatrolPoints;
			this.agent.oma.shookDown = otherAgent.oma.shookDown;
			this.agent.shookDownAgent = otherAgent.shookDownAgent;
			this.agent.shakedownAmount = otherAgent.shakedownAmount;
			this.agent.chunkFunctionType = otherAgent.chunkFunctionType;
			this.agent.originalPosReal = otherAgent.originalPosReal;
			this.agent.scenarioChoice = otherAgent.scenarioChoice;
			this.agent.extraVar = otherAgent.extraVar;
			this.agent.oma.modProtectsProperty = otherAgent.oma.modProtectsProperty;
			this.agent.important = otherAgent.important;
			this.agent.interests.Clear();
			for (int i = 0; i < otherAgent.interests.Count; i++)
			{
				this.agent.interests.Add(otherAgent.interests[i]);
			}
			this.agent.patrolPointInterests.Clear();
			for (int j = 0; j < otherAgent.patrolPointInterests.Count; j++)
			{
				this.agent.patrolPointInterests.Add(otherAgent.patrolPointInterests[j]);
			}
			this.CopyLooks(otherAgent);
			this.agent.agentHitboxScript.hasSetup = true;
			if (changeHealth)
			{
				this.agent.health = otherAgent.health;
				if (this.agent.isPlayer > 0 && this.agent.localPlayer)
				{
					this.agent.healthBar.StartChange();
				}
			}
		}
		catch
		{
			string text = "CopyImportantStats Error: ";
			Agent agent = this.agent;
			Debug.LogError(text + ((agent != null) ? agent.ToString() : null) + " - " + ((otherAgent != null) ? otherAgent.ToString() : null));
		}
	}

	public void CopyLooks(Agent otherAgent)
	{
		this.agent.agentHitboxScript.skinColorName = otherAgent.agentHitboxScript.skinColorName;
		this.agent.agentHitboxScript.hairColorName = otherAgent.agentHitboxScript.hairColorName;
		this.agent.agentHitboxScript.facialHairColorName = otherAgent.agentHitboxScript.facialHairColorName;
		this.agent.agentHitboxScript.skinColor = otherAgent.agentHitboxScript.skinColor;
		this.agent.agentHitboxScript.hairColor = otherAgent.agentHitboxScript.hairColor;
		this.agent.agentHitboxScript.facialHairColor = otherAgent.agentHitboxScript.facialHairColor;
		this.agent.agentHitboxScript.bodyColor = otherAgent.agentHitboxScript.bodyColor;
		this.agent.agentHitboxScript.legsColor = otherAgent.agentHitboxScript.legsColor;
		this.agent.agentHitboxScript.hairType = otherAgent.agentHitboxScript.hairType;
		this.agent.agentHitboxScript.facialHairType = otherAgent.agentHitboxScript.facialHairType;
		this.agent.agentHitboxScript.headPieceType = otherAgent.agentHitboxScript.headPieceType;
		this.agent.agentHitboxScript.canHaveFacialHair = otherAgent.agentHitboxScript.canHaveFacialHair;
		this.agent.agentHitboxScript.cantShowHairUnderHeadPiece = otherAgent.agentHitboxScript.cantShowHairUnderHeadPiece;
		this.agent.inventory.defaultArmorHead = otherAgent.inventory.defaultArmorHead;
		this.agent.agentHitboxScript.facialHair.gameObject.SetActive(otherAgent.agentHitboxScript.facialHair.gameObject.activeSelf);
		this.agent.agentHitboxScript.facialHairWB.gameObject.SetActive(otherAgent.agentHitboxScript.facialHairWB.gameObject.activeSelf);
		this.agent.agentOriginalName = otherAgent.agentOriginalName;
		this.agent.agentHitboxScript.SetupBodyStrings();
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		this.agent.melee.realArm2.enabled = true;
	}

	public void CopySpecialInvDatabase(Agent otherAgent)
	{
		try
		{
			if (this.agent.specialInvDatabase != null && otherAgent.specialInvDatabase != null)
			{
				if (!this.agent.specialInvDatabase.createdInventory)
				{
					this.agent.specialInvDatabase.CreateInventory();
				}
				for (int i = 0; i < otherAgent.specialInvDatabase.InvItemList.Count; i++)
				{
					this.agent.specialInvDatabase.InvItemList[i] = otherAgent.specialInvDatabase.InvItemList[i];
				}
				this.agent.specialInvDatabase.filledSpecialInv = true;
			}
		}
		catch
		{
			string text = "CopySpecialInvDatabase Error: ";
			Agent agent = this.agent;
			Debug.LogError(text + ((agent != null) ? agent.ToString() : null) + " - " + ((otherAgent != null) ? otherAgent.ToString() : null));
		}
	}

	public void SetRel(Agent otherAgent, string newRel)
	{
		this.SetRel(otherAgent, newRel, false);
	}

	public void SetRel(Agent otherAgent, string newRel, bool cameFromServer)
	{
		if (this.gc.serverPlayer || cameFromServer)
		{
			foreach (Relationship relationship in this.RelList)
			{
				try
				{
					if (relationship.agent.agentID == otherAgent.agentID)
					{
						try
						{
							if (newRel == "Hateful" && ((((this.agent.zombified && (!(this.agent.agentName == "Custom") || !this.agent.statusEffects.hasTrait("Zombify"))) || this.agent.agentName == "Zombie") && ((otherAgent.zombified && (!(otherAgent.agentName == "Custom") || !otherAgent.statusEffects.hasTrait("Zombify"))) || otherAgent.agentName == "Zombie") && !this.agent.justHitByAgent3) || otherAgent.mechEmpty || otherAgent.butlerBot))
							{
								break;
							}
						}
						catch
						{
						}
						this.agent.objectMult.SetRel(otherAgent, newRel);
						if (otherAgent.isPlayer > 0 && newRel == "Hateful" && relationship.relType != newRel && this.gc.loadComplete && !relationship.didHostile && !this.agent.dead)
						{
							this.gc.stats.AddToStat(otherAgent, "Hostiled", 1);
							relationship.didHostile = true;
						}
						if (otherAgent.isPlayer > 0 && (newRel == "Hateful" || newRel == "Annoyed") && (relationship.relType != newRel || relationship.initialRelType == newRel) && this.gc.loadComplete && !relationship.didAnger && !this.agent.enraged)
						{
							this.AddToAngerStat(otherAgent, relationship);
						}
						if (newRel == "Hateful" && relationship.relType != newRel)
						{
							this.gc.tileInfo.DirtyWalls();
							if (this.agent.isPlayer == 0)
							{
								base.StartCoroutine(this.JustWentHostileLOS(otherAgent, relationship));
							}
							relationship.secretHate = false;
							relationship.mechHate = false;
						}
						if ((newRel == "Hateful" || newRel == "Annoyed") && this.agent.interactingAgent == otherAgent && !otherAgent.interactionHelper.interactingFar && !this.agent.hasGettingArrestedByAgent && !this.agent.hasGettingBitByAgent)
						{
							this.agent.StopInteraction();
						}
						relationship.SetRelType(newRel);
						if (!this.agent.oma.bodyGuarded)
						{
							this.CancelJob(otherAgent, newRel);
						}
						break;
					}
				}
				catch
				{
					string text = "SetRel Error: ";
					Agent agent = this.agent;
					Debug.LogError(text + ((agent != null) ? agent.ToString() : null) + " - " + ((otherAgent != null) ? otherAgent.ToString() : null));
				}
			}
		}
	}

	private IEnumerator JustWentHostileLOS(Agent otherAgent, Relationship rel)
	{
		if (!otherAgent.invisible)
		{
			bool flag = false;
			if (rel.hasLOS || rel.hasLOS360)
			{
				flag = true;
			}
			else if (this.agent.movement.HasLOSAgent360(otherAgent))
			{
				flag = true;
			}
			if (flag)
			{
				rel.justWentHostileLOS = true;
				rel.lastSawPosition = otherAgent.tr.position;
				yield return new WaitForSeconds(0.2f);
				rel.justWentHostileLOS = false;
			}
		}
		yield break;
	}

	public void SetRelInitial(Agent otherAgent, string newRel)
	{
		this.SetRelInitial(otherAgent, newRel, false);
	}

	public void SetRelInitial(Agent otherAgent, string newRel, bool mustSendToClient)
	{
		foreach (Relationship relationship in this.RelList)
		{
			if (relationship.agent == otherAgent && !otherAgent.mechEmpty && !otherAgent.butlerBot)
			{
				this.agent.objectMult.SetRel(otherAgent, newRel, mustSendToClient);
				relationship.SetRelType(newRel);
				relationship.SetInitialRelType(newRel);
			}
		}
	}

	public void SetSecretHate(Agent otherAgent, bool isHate)
	{
		foreach (Relationship relationship in this.RelList)
		{
			if (relationship.agent == otherAgent)
			{
				relationship.secretHate = isHate;
			}
		}
	}

	public void AddToAngerStat(Agent otherAgent, Relationship rel)
	{
		if (!this.agent.dead && !rel.didAnger && otherAgent.localPlayer)
		{
			rel.didAnger = true;
			this.gc.stats.AddToStat(otherAgent, "Angered", 1);
			Quest currentQuest = this.agent.GetCurrentQuest();
			if (currentQuest != null && currentQuest != null && this.agent.isPlayer == 0 && otherAgent.isPlayer != 0 && !this.agent.KnockedOut() && currentQuest.questType != "")
			{
				currentQuest.angeredOnQuest[otherAgent.isPlayer] = true;
			}
		}
	}

	public void AddToKillStat(Agent otherAgent)
	{
		Quest currentQuest = this.agent.GetCurrentQuest();
		if (currentQuest != null && this.agent.isPlayer == 0 && currentQuest.questType != "")
		{
			currentQuest.killedOnQuest[otherAgent.isPlayer] = true;
		}
	}

	public void SetAllRel(string newRel)
	{
		if (this.gc.serverPlayer)
		{
			foreach (Relationship relationship in this.RelList)
			{
				if (relationship.agent != this.agent && !this.agent.dead)
				{
					relationship.SetRelType(newRel);
					relationship.SetInitialRelType(newRel);
					this.CancelJob(relationship.agent, newRel);
					this.agent.objectMult.SetRel(relationship.agent, newRel);
				}
			}
		}
	}

	public void SetAllRel2(string newRel)
	{
		if (this.gc.serverPlayer)
		{
			foreach (Relationship relationship in this.RelList)
			{
				if (relationship.agent != this.agent && !this.agent.dead)
				{
					foreach (Relationship relationship2 in relationship.agent.relationships.RelList)
					{
						if (relationship2.agent == this.agent)
						{
							relationship2.agent.objectMult.SetRel(this.agent, newRel);
							relationship2.SetRelType(newRel);
							relationship2.SetInitialRelType(newRel);
							this.CancelJob(relationship2.agent, newRel);
						}
					}
				}
			}
		}
	}

	public string GetRel(Agent otherAgent)
	{
		if (!this.gc.loadComplete)
		{
			for (int i = 0; i < this.RelList.Count; i++)
			{
				if (this.RelList[i].agent == otherAgent)
				{
					return this.RelList[i].relType;
				}
			}
			return null;
		}
		if (otherAgent != null)
		{
			if (this.agent.UID != otherAgent.UID)
			{
				try
				{
					return this.RelList2[otherAgent.agentID].relType;
				}
				catch
				{
					for (int j = 0; j < this.RelList.Count; j++)
					{
						if (this.RelList[j].agent == otherAgent)
						{
							return this.RelList[j].relType;
						}
					}
					return null;
				}
			}
			return null;
		}
		return null;
	}

	public relStatus GetRelCode(Agent otherAgent)
	{
		if (!this.gc.loadComplete)
		{
			for (int i = 0; i < this.RelList.Count; i++)
			{
				if (this.RelList[i].agent == otherAgent)
				{
					return this.RelList[i].relTypeCode;
				}
			}
			return relStatus.Neutral;
		}
		relStatus relStatus;
		try
		{
			if (this.agent.UID != otherAgent.UID && !this.agent.isDummy)
			{
				relStatus = this.RelList2[otherAgent.agentID].relTypeCode;
			}
			else
			{
				relStatus = relStatus.Neutral;
			}
		}
		catch
		{
			for (int j = 0; j < this.RelList.Count; j++)
			{
				if (this.RelList[j].agent == otherAgent)
				{
					return this.RelList[j].relTypeCode;
				}
			}
			relStatus = relStatus.Neutral;
		}
		return relStatus;
	}

	public Relationship GetRelationship(Agent otherAgent)
	{
		Relationship relationship;
		try
		{
			relationship = this.RelList2[otherAgent.agentID];
		}
		catch
		{
			string[] array = new string[8];
			array[0] = "GetRelationship Error: ";
			int num = 1;
			Agent agent = this.agent;
			array[num] = ((agent != null) ? agent.ToString() : null);
			array[2] = " - ";
			array[3] = ((otherAgent != null) ? otherAgent.ToString() : null);
			array[4] = " - ";
			array[5] = this.agent.tr.position.ToString();
			array[6] = " - ";
			array[7] = otherAgent.tr.position.ToString();
			Debug.LogError(string.Concat(array));
			for (int i = 0; i < this.RelList.Count; i++)
			{
				if (this.RelList[i].agent == otherAgent)
				{
					return this.RelList[i];
				}
			}
			relationship = new Relationship();
		}
		return relationship;
	}

	public void SetRelHate(Agent otherAgent, int newHate)
	{
		if (!this.agent.dead && this.gc.levelType != "HomeBase" && !this.agent.butlerBot && !this.agent.mechEmpty && (!this.agent.oma.mindControlled || this.agent.justHypnotized))
		{
			Relationship relationship = null;
			try
			{
				relationship = this.RelList2[otherAgent.agentID];
			}
			catch
			{
				return;
			}
			if (relationship.relHate < 5f || (float)newHate >= relationship.relHate)
			{
				if (otherAgent.isPlayer != 0 && this.gc.loadComplete && relationship.relHate == 0f)
				{
					string text = "SETRELHATE: ";
					Agent agent = this.agent;
					Debug.Log(text + ((agent != null) ? agent.ToString() : null) + " - " + ((otherAgent != null) ? otherAgent.ToString() : null));
				}
				relationship.relHate = (float)newHate;
				if (newHate == 0)
				{
					relationship.relStrikes = 0;
				}
				this.DetermineRel(otherAgent, relationship);
			}
		}
	}

	public void AddRelHate(Agent otherAgent, int addedHate)
	{
		if (!this.agent.dead && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase" && !this.agent.butlerBot && !this.agent.mechEmpty && (!this.agent.oma.mindControlled || this.agent.justHypnotized))
		{
			Relationship relationship = null;
			try
			{
				relationship = this.RelList2[otherAgent.agentID];
			}
			catch
			{
				return;
			}
			if (otherAgent.isPlayer != 0 && this.gc.loadComplete && relationship.relHate == 0f)
			{
				string text = "ADDRELHATE: ";
				Agent agent = this.agent;
				Debug.Log(text + ((agent != null) ? agent.ToString() : null) + " - " + ((otherAgent != null) ? otherAgent.ToString() : null));
			}
			int num = addedHate;
			try
			{
				Relationship relationship2 = otherAgent.relationships.RelList2[this.agent.agentID];
				if (relationship.relTypeCode == relStatus.Loyal || relationship2.relTypeCode == relStatus.Loyal)
				{
					if (this.agent.isPlayer != 0 || otherAgent.isPlayer != 0)
					{
						num /= 3;
					}
					else if (relationship.relTypeCode != relStatus.Hostile && relationship2.relTypeCode != relStatus.Hostile)
					{
						num /= 4;
					}
				}
				if (relationship2.relTypeCode != relStatus.Hostile && this.agent.isPlayer > 0)
				{
					num = 0;
				}
				relationship.relHate += (float)num;
				this.DetermineRel(otherAgent, relationship);
			}
			catch
			{
				string[] array = new string[6];
				array[0] = "Error in AddRelHate: ";
				array[1] = ((otherAgent != null) ? otherAgent.ToString() : null);
				array[2] = " - ";
				int num2 = 3;
				Agent agent2 = this.agent;
				array[num2] = ((agent2 != null) ? agent2.ToString() : null);
				array[4] = " - ";
				array[5] = this.agent.agentID.ToString();
				Debug.LogError(string.Concat(array));
			}
		}
	}

	public void SetAllRelHate(int newHate)
	{
		foreach (Relationship relationship in this.RelList)
		{
			if (relationship.agent != this.agent && !this.agent.dead)
			{
				relationship.relHate = (float)newHate;
				this.DetermineRel(relationship.agent, relationship);
			}
		}
	}

	public void SetAllRelHate2(int newHate)
	{
		foreach (Relationship relationship in this.RelList)
		{
			if (relationship.agent != this.agent && !this.agent.dead)
			{
				foreach (Relationship relationship2 in relationship.agent.relationships.RelList)
				{
					relationship2.relHate = (float)newHate;
					this.DetermineRel(relationship.agent, relationship);
				}
			}
		}
	}

	public void SetStrikes(Agent otherAgent, int newStrikes)
	{
		if (!this.agent.dead && (newStrikes == 0 || !(this.agent.employer == otherAgent)) && !this.agent.butlerBot && !this.agent.mechEmpty && !this.agent.oma.mindControlled)
		{
			try
			{
				Relationship relationship = this.RelList2[otherAgent.agentID];
				relationship.relStrikes = newStrikes;
				if (newStrikes == 0)
				{
					relationship.saidStrike1 = false;
					relationship.saidStrike2 = false;
				}
				this.DetermineRel(otherAgent, relationship);
			}
			catch
			{
			}
		}
	}

	public void AddStrikes(Agent otherAgent, int numStrikes)
	{
		if (!this.agent.dead && this.cantAddStrikesAgent != otherAgent && (numStrikes == 0 || !(this.agent.employer == otherAgent)) && !this.agent.butlerBot && !this.agent.mechEmpty && (!this.agent.oma.mindControlled || this.agent.justHypnotized))
		{
			try
			{
				Relationship relationship = this.RelList2[otherAgent.agentID];
				int num = numStrikes;
				if (relationship.relTypeCode == relStatus.Loyal)
				{
					num /= 2;
				}
				if (!(this.gc.levelType == "Tutorial") || relationship.relStrikes < 1)
				{
					relationship.relStrikes += num;
				}
				this.DetermineRel(otherAgent, relationship);
				base.StartCoroutine(this.CantAddStrikes(otherAgent));
			}
			catch
			{
			}
		}
	}

	private IEnumerator CantAddStrikes(Agent myAgent)
	{
		this.cantAddStrikesAgent = myAgent;
		yield return null;
		this.cantAddStrikesAgent = null;
		yield break;
	}

	public float GetRelHate(Agent otherAgent)
	{
		float num;
		try
		{
			num = this.RelList2[otherAgent.agentID].relHate;
		}
		catch
		{
			num = 0f;
		}
		return num;
	}

	public float GetStrikes(Agent otherAgent)
	{
		float num;
		try
		{
			num = (float)this.RelList2[otherAgent.agentID].relStrikes;
		}
		catch
		{
			num = 0f;
		}
		return num;
	}

	public bool QuestInvolvement(Agent otherAgent)
	{
		return this.agent.questGiverQuest != null || this.agent.questEnderQuest != null || this.agent.rescueForQuest != null || otherAgent.questGiverQuest != null || otherAgent.questEnderQuest != null || otherAgent.rescueForQuest != null;
	}

	public void SetupRelationshipOriginal(Agent otherAgent)
	{
		if (this.gc.levelType == "HomeBase")
		{
			return;
		}
		if ((this.agent.isPlayer > 0 || this.agent.playerColor != 0) && (otherAgent.isPlayer > 0 || otherAgent.playerColor != 0))
		{
			this.SetRelInitial(otherAgent, "Aligned");
			otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			return;
		}
		if (this.gc.streamingWorld)
		{
			for (int i = 0; i < this.alignedStreamingList.Count; i++)
			{
				if (otherAgent.streamingChunkObjectID == this.alignedStreamingList[i])
				{
					this.SetRelInitial(otherAgent, "Aligned");
					return;
				}
			}
			for (int j = 0; j < this.loyalStreamingList.Count; j++)
			{
				if (otherAgent.streamingChunkObjectID == this.loyalStreamingList[j])
				{
					this.SetRelInitial(otherAgent, "Loyal");
					return;
				}
			}
			for (int k = 0; k < this.friendlyStreamingList.Count; k++)
			{
				if (otherAgent.streamingChunkObjectID == this.friendlyStreamingList[k])
				{
					this.SetRelInitial(otherAgent, "Friendly");
					return;
				}
			}
			for (int l = 0; l < this.submissiveStreamingList.Count; l++)
			{
				if (otherAgent.streamingChunkObjectID == this.submissiveStreamingList[l])
				{
					this.SetRelInitial(otherAgent, "Submissive");
					return;
				}
			}
			for (int m = 0; m < this.neutralStreamingList.Count; m++)
			{
				if (otherAgent.streamingChunkObjectID == this.neutralStreamingList[m])
				{
					this.SetRelInitial(otherAgent, "Neutral");
					return;
				}
			}
			for (int n = 0; n < this.annoyedStreamingList.Count; n++)
			{
				if (otherAgent.streamingChunkObjectID == this.annoyedStreamingList[n])
				{
					this.SetRelInitial(otherAgent, "Annoyed");
					return;
				}
			}
			for (int num = 0; num < this.hostileStreamingList.Count; num++)
			{
				if (otherAgent.streamingChunkObjectID == this.hostileStreamingList[num])
				{
					this.SetRelInitial(otherAgent, "Hateful");
					this.SetRelHate(otherAgent, 5);
					return;
				}
			}
		}
		if ((this.agent.employer != null || this.agent.relationships.joiningParty || this.agent.isPlayer != 0) && (otherAgent.employer != null || (otherAgent.isPlayer != 0 && otherAgent != this.agent.employer)) && this.agent.relationships.GetRel(otherAgent) != "Aligned" && otherAgent.relationships.GetRel(this.agent) != "Aligned")
		{
			if (otherAgent.isPlayer != 0)
			{
				if (this.agent.relationships.GetRel(otherAgent) == "Aligned" || this.agent.relationships.GetRel(otherAgent) == "Loyal")
				{
					this.agent.relationships.SetRelHate(otherAgent, 0);
					otherAgent.relationships.SetRelHate(this.agent, 0);
					this.agent.relationships.SetRel(otherAgent, "Loyal");
					otherAgent.relationships.SetRel(this.agent, "Loyal");
					return;
				}
				if (this.agent.relationships.GetRel(otherAgent) == "Submissive")
				{
					this.agent.relationships.SetRelHate(otherAgent, 0);
					otherAgent.relationships.SetRelHate(this.agent, 0);
					this.agent.relationships.SetRel(otherAgent, "Submissive");
					otherAgent.relationships.SetRel(this.agent, "Submissive");
				}
				return;
			}
			else if (otherAgent.employer != null)
			{
				if (otherAgent.relationships.GetRel(otherAgent.employer) == "Submissive")
				{
					this.agent.relationships.SetRelHate(otherAgent, 0);
					otherAgent.relationships.SetRelHate(this.agent, 0);
					this.agent.relationships.SetRel(otherAgent, "Submissive");
					otherAgent.relationships.SetRel(this.agent, "Submissive");
				}
				if (otherAgent.relationships.GetRel(otherAgent.employer) == "Loyal")
				{
					this.agent.relationships.SetRelHate(otherAgent, 0);
					otherAgent.relationships.SetRelHate(this.agent, 0);
					this.agent.relationships.SetRel(otherAgent, "Loyal");
					otherAgent.relationships.SetRel(this.agent, "Loyal");
				}
				if (otherAgent.relationships.GetRel(otherAgent.employer) == "Aligned")
				{
					this.agent.relationships.SetRelHate(otherAgent, 0);
					otherAgent.relationships.SetRelHate(this.agent, 0);
					this.agent.relationships.SetRel(otherAgent, "Loyal");
					otherAgent.relationships.SetRel(this.agent, "Loyal");
				}
				return;
			}
		}
		if (this.agent.agentName == "Bartender" && (otherAgent.statusEffects.hasTrait("Unlikeable") || otherAgent.statusEffects.hasTrait("Naked")) && !otherAgent.statusEffects.hasTrait("Likeable") && !otherAgent.statusEffects.hasTrait("Likeable2") && !otherAgent.transforming && !otherAgent.oma.notReadyToEnterLevel && !this.QuestInvolvement(otherAgent))
		{
			this.SetStrikes(otherAgent, 2);
		}
		if (this.agent.agentName == "Cop" && this.agent.enforcer)
		{
			if (otherAgent.agentName == "Cop" && otherAgent.enforcer)
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.agentName == "Cop2" && otherAgent.enforcer)
			{
				if (this.agent.isPlayer == 0 && !this.agent.canGoBetweenLevels)
				{
					this.SetRelInitial(otherAgent, "Aligned");
					otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
				}
				else
				{
					this.SetRelInitial(otherAgent, "Friendly");
					otherAgent.relationships.SetRelInitial(this.agent, "Friendly");
				}
			}
			else if (otherAgent.agentName == "CopBot" && this.agent.isPlayer == 0)
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.enforcer && otherAgent.agentName == "Custom")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.agentName == "UpperCruster" && this.agent.isPlayer == 0)
			{
				this.SetRelInitial(otherAgent, "Loyal");
			}
			else
			{
				int ownerID = otherAgent.ownerID;
			}
		}
		if (this.agent.agentName == "Cop2" && this.agent.enforcer)
		{
			if (otherAgent.agentName == "Cop2" && otherAgent.enforcer)
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.agentName == "Cop" && otherAgent.enforcer)
			{
				if (otherAgent.isPlayer == 0 && !otherAgent.canGoBetweenLevels)
				{
					this.SetRelInitial(otherAgent, "Aligned");
					otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
				}
				else
				{
					this.SetRelInitial(otherAgent, "Friendly");
					otherAgent.relationships.SetRelInitial(this.agent, "Friendly");
				}
			}
			else if (otherAgent.agentName == "CopBot")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.enforcer && otherAgent.agentName == "Custom")
			{
				this.SetRelInitial(otherAgent, "Friendly");
				otherAgent.relationships.SetRelInitial(this.agent, "Friendly");
			}
			else if (otherAgent.agentName == "UpperCruster" && this.agent.isPlayer == 0)
			{
				this.SetRelInitial(otherAgent, "Loyal");
			}
			else if (otherAgent.agentName == "Mayor")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
		}
		if (this.agent.agentName == "CopBot")
		{
			if (otherAgent.agentName == "Cop2" && otherAgent.enforcer)
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.agentName == "Cop" && otherAgent.isPlayer == 0 && !otherAgent.canGoBetweenLevels && otherAgent.enforcer)
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.agentName == "CopBot")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.agentName == "UpperCruster" && this.agent.isPlayer == 0)
			{
				this.SetRelInitial(otherAgent, "Loyal");
			}
			else if (otherAgent.agentName == "Mayor")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
		}
		if (this.agent.agentName == "Firefighter" && otherAgent.agentName == "Firefighter")
		{
			this.SetRelInitial(otherAgent, "Aligned");
			otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
		}
		if ((this.agent.agentName == "Shopkeeper" || (this.agent.startingChunkRealDescription == "Mall" && this.agent.ownerID != 0)) && (otherAgent.statusEffects.hasTrait("Unlikeable") || otherAgent.statusEffects.hasTrait("Naked")) && !otherAgent.statusEffects.hasTrait("Likeable") && !otherAgent.statusEffects.hasTrait("Likeable2") && !otherAgent.transforming && !this.QuestInvolvement(otherAgent))
		{
			this.SetStrikes(otherAgent, 2);
		}
		if (this.agent.agentName == "OfficeDrone" && this.agent.ownerID != 0 && (otherAgent.statusEffects.hasTrait("Unlikeable") || otherAgent.statusEffects.hasTrait("Naked")) && !otherAgent.statusEffects.hasTrait("Likeable") && !otherAgent.statusEffects.hasTrait("Likeable2") && !otherAgent.transforming && !otherAgent.oma.notReadyToEnterLevel && !this.QuestInvolvement(otherAgent))
		{
			this.SetStrikes(otherAgent, 2);
		}
		if (this.agent.agentName == "Clerk" && this.agent.ownerID != otherAgent.ownerID && (otherAgent.statusEffects.hasTrait("Unlikeable") || otherAgent.statusEffects.hasTrait("Naked")) && this.agent.startingChunkRealDescription != "DeportationCenter" && !otherAgent.statusEffects.hasTrait("Likeable") && !otherAgent.statusEffects.hasTrait("Likeable2") && !otherAgent.transforming && !otherAgent.oma.notReadyToEnterLevel && !this.QuestInvolvement(otherAgent))
		{
			this.SetStrikes(otherAgent, 2);
		}
		if (this.agent.agentName == "Scientist" && otherAgent.statusEffects.hasTrait("HatesScientist") && !otherAgent.transforming && !this.QuestInvolvement(otherAgent))
		{
			this.SetRelInitial(otherAgent, "Hateful");
			this.SetRelHate(otherAgent, 5);
		}
		if (this.agent.agentName == "Gorilla")
		{
			if (otherAgent.agentName == "Gorilla")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			if (otherAgent.statusEffects.hasTrait("HatesGorilla") && !otherAgent.transforming && !this.QuestInvolvement(otherAgent))
			{
				this.SetRelInitial(otherAgent, "Hateful");
				this.SetRelHate(otherAgent, 5);
			}
		}
		if (this.agent.agentName == "Vampire" && otherAgent.agentName == "WerewolfB" && !otherAgent.transforming && !this.QuestInvolvement(otherAgent))
		{
			this.SetRelInitial(otherAgent, "Hateful");
			otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
			this.SetRelHate(otherAgent, 5);
			otherAgent.relationships.SetRelHate(this.agent, 5);
		}
		if (this.agent.agentName == "WerewolfB" && otherAgent.agentName == "Vampire" && !otherAgent.transforming && !this.QuestInvolvement(otherAgent))
		{
			this.SetRelInitial(otherAgent, "Hateful");
			otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
			this.SetRelHate(otherAgent, 5);
			otherAgent.relationships.SetRelHate(this.agent, 5);
		}
		this.agent.agentName == "Janitor";
		if (this.agent.agentName == "Slave" && otherAgent.agentName == "Slave" && otherAgent.startingChunk == this.agent.startingChunk && this.agent.startingChunk != 0)
		{
			this.SetRelInitial(otherAgent, "Aligned");
			otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
		}
		if (this.agent.agentName == "Slave" && otherAgent.agentName == "Slavemaster" && otherAgent.startingChunk == this.agent.startingChunk && this.agent.startingChunk != 0)
		{
			bool flag = false;
			if (this.agent.inventory.equippedArmorHead != null && this.agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
			{
				flag = true;
			}
			if (flag)
			{
				this.SetRelInitial(otherAgent, "Submissive");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
				if (!this.agent.slaveOwners.Contains(otherAgent) && this.gc.serverPlayer)
				{
					this.agent.slaveOwners.Add(otherAgent);
					otherAgent.slavesOwned.Add(this.agent);
				}
			}
		}
		if (this.agent.agentName == "Slavemaster" && otherAgent.agentName == "Slave" && otherAgent.startingChunk == this.agent.startingChunk && this.agent.startingChunk != 0)
		{
			bool flag2 = false;
			if (otherAgent.inventory.equippedArmorHead != null && otherAgent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
			{
				flag2 = true;
			}
			if (flag2)
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Submissive");
				if (!otherAgent.slaveOwners.Contains(this.agent) && this.gc.serverPlayer)
				{
					otherAgent.slaveOwners.Add(this.agent);
					this.agent.slavesOwned.Add(otherAgent);
				}
			}
		}
		if (this.agent.agentName == "Gangbanger")
		{
			if (otherAgent.agentName == "Gangbanger")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			if (otherAgent.statusEffects.hasTrait("HatesCrepes"))
			{
				if (!otherAgent.transforming && !this.QuestInvolvement(otherAgent))
				{
					if (otherAgent.oma.superSpecialAbility || this.agent.oma.superSpecialAbility)
					{
						this.SetRelInitial(otherAgent, "Friendly");
						otherAgent.relationships.SetRelInitial(this.agent, "Friendly");
					}
					else
					{
						this.SetRelInitial(otherAgent, "Hateful");
						this.SetRelHate(otherAgent, 5);
					}
				}
			}
			else
			{
				otherAgent.agentName != "GangbangerB";
			}
		}
		if (this.agent.agentName == "GangbangerB")
		{
			if (otherAgent.agentName == "GangbangerB")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			if (otherAgent.statusEffects.hasTrait("HatesBlahds"))
			{
				if (!otherAgent.transforming && !this.QuestInvolvement(otherAgent))
				{
					if (otherAgent.oma.superSpecialAbility || this.agent.oma.superSpecialAbility)
					{
						this.SetRelInitial(otherAgent, "Friendly");
						otherAgent.relationships.SetRelInitial(this.agent, "Friendly");
					}
					else
					{
						this.SetRelInitial(otherAgent, "Hateful");
						this.SetRelHate(otherAgent, 5);
					}
				}
			}
			else
			{
				otherAgent.agentName != "GangbangerB";
			}
		}
		if (this.agent.agentName == "Mafia" && otherAgent.agentName == "Mafia")
		{
			this.SetRelInitial(otherAgent, "Aligned");
			otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
		}
		if (this.agent.agentName == "Bouncer" && otherAgent.startingChunk == this.agent.startingChunk && this.agent.startingChunk != 0)
		{
			if (otherAgent.ownerID == this.agent.ownerID && otherAgent.ownerID != 0)
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (this.agent.ownerID == 99 && otherAgent.ownerID != 0)
			{
				this.SetRelInitial(otherAgent, "Aligned");
			}
			else if (otherAgent.prisoner == 0 && !this.gc.tileInfo.IsIndoors(this.agent.tr.position))
			{
				this.SetRelInitial(otherAgent, "Friendly");
				otherAgent.relationships.SetRelInitial(this.agent, "Friendly");
			}
		}
		if (this.agent.agentName == "Guard" || this.agent.agentName == "Guard2")
		{
			if (otherAgent.startingChunk == this.agent.startingChunk && this.agent.startingChunk != 0 && otherAgent.ownerID == this.agent.ownerID && otherAgent.ownerID != 0)
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.startingChunk == this.agent.startingChunk && this.agent.startingChunk != 0 && this.agent.ownerID == 99 && otherAgent.ownerID != 0)
			{
				this.SetRelInitial(otherAgent, "Aligned");
			}
		}
		if (this.agent.agentName == "Robot" && otherAgent.isPlayer > 0)
		{
			this.SetRelInitial(otherAgent, "Hateful");
			otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
			this.SetRelHate(otherAgent, 5);
			otherAgent.relationships.SetRelHate(this.agent, 5);
		}
		if (this.agent.agentName == "Cannibal")
		{
			if (otherAgent.agentName == "Cannibal")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			else if (otherAgent.statusEffects.hasTrait("CannibalsNeutral"))
			{
				this.SetRelHate(otherAgent, 0);
				this.SetRelInitial(otherAgent, "Neutral", true);
				otherAgent.relationships.SetRelHate(this.agent, 0);
				otherAgent.relationships.SetRelInitial(this.agent, "Neutral");
			}
			else if ((otherAgent.isPlayer > 0 || (this.agent.warZoneAgent && !otherAgent.objectAgent) || (otherAgent.canGoBetweenLevels && otherAgent.startingChunk == 0)) && !this.gc.challenges.Contains("CannibalsDontAttack") && !otherAgent.statusEffects.hasTrait("CannibalsNeutral"))
			{
				this.SetRelInitial(otherAgent, "Hateful");
				this.SetRelHate(otherAgent, 5);
			}
		}
		if (this.agent.agentName == "Soldier")
		{
			if (otherAgent.agentName == "Soldier")
			{
				this.SetRelInitial(otherAgent, "Aligned");
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			}
			if (otherAgent.agentName == "Cannibal" && !this.gc.challenges.Contains("CannibalsDontAttack") && !this.agent.statusEffects.hasTrait("CannibalsNeutral") && !otherAgent.statusEffects.hasTrait("Likeable") && !otherAgent.statusEffects.hasTrait("Likeable2") && !otherAgent.transforming && !this.QuestInvolvement(otherAgent))
			{
				this.SetRelInitial(otherAgent, "Hateful");
				otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
				this.SetRelHate(otherAgent, 5);
				otherAgent.relationships.SetRelHate(this.agent, 5);
			}
		}
		if (this.agent.agentName == "DrugDealer" && otherAgent.startingChunk == this.agent.startingChunk && this.agent.startingChunk != 0 && this.agent.ownerID == otherAgent.ownerID && otherAgent.ownerID != 0)
		{
			otherAgent.oma.mustBeGuilty = true;
		}
		if (otherAgent.agentName == "DrugDealer" && this.agent.startingChunk == otherAgent.startingChunk && otherAgent.startingChunk != 0 && this.agent.ownerID == otherAgent.ownerID && this.agent.ownerID != 0)
		{
			this.agent.oma.mustBeGuilty = true;
		}
		if (this.agent.statusEffects.hasTrait("Naked") && otherAgent.enforcer && !this.agent.statusEffects.hasTrait("Likeable") && !this.agent.statusEffects.hasTrait("Likeable2") && !this.agent.transforming && (this.agent.localPlayer || otherAgent.playerColor == 0) && !this.QuestInvolvement(otherAgent))
		{
			this.SetRelInitial(otherAgent, "Hateful");
			otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
			this.SetRelHate(otherAgent, 5);
			otherAgent.relationships.SetRelHate(this.agent, 5);
		}
		if (this.gc.serverPlayer && this.agent.statusEffects.hasTrait("MustPayCops") && !this.agent.localPlayer && this.agent.isPlayer != 0)
		{
			int num2 = 0;
			while (num2 < this.gc.playerAgentList.Count)
			{
				Agent agent = this.gc.playerAgentList[num2];
				if (agent.statusEffects.hasTrait("MustPayCops") && agent.isPlayer != this.agent.isPlayer)
				{
					if (agent.statusEffects.hasStatusEffect("OweCops1"))
					{
						if (this.agent.statusEffects.hasStatusEffect("OweCops2"))
						{
							this.agent.statusEffects.RemoveStatusEffect("OweCops2", false, false);
						}
						if (!this.agent.statusEffects.hasStatusEffect("OweCops1"))
						{
							this.agent.statusEffects.AddStatusEffect("OweCops1", false, true);
							break;
						}
						break;
					}
					else if (agent.statusEffects.hasStatusEffect("OweCops2"))
					{
						if (this.agent.statusEffects.hasStatusEffect("OweCops1"))
						{
							this.agent.statusEffects.RemoveStatusEffect("OweCops1", false, false);
						}
						if (!this.agent.statusEffects.hasStatusEffect("OweCops2"))
						{
							this.agent.statusEffects.AddStatusEffect("OweCops2", false, true);
							break;
						}
						break;
					}
					else
					{
						if (this.agent.statusEffects.hasStatusEffect("OweCops1"))
						{
							this.agent.statusEffects.RemoveStatusEffect("OweCops1", false, false);
						}
						if (this.agent.statusEffects.hasStatusEffect("OweCops2"))
						{
							this.agent.statusEffects.RemoveStatusEffect("OweCops2", false, false);
							break;
						}
						break;
					}
				}
				else
				{
					num2++;
				}
			}
		}
		if (this.agent.statusEffects.hasStatusEffect("OweCops2") && otherAgent.enforcer && !this.agent.transforming && (this.agent.localPlayer || otherAgent.playerColor == 0) && !this.QuestInvolvement(otherAgent))
		{
			this.SetRelInitial(otherAgent, "Hateful");
			otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
			this.SetRelHate(otherAgent, 5);
			otherAgent.relationships.SetRelHate(this.agent, 5);
		}
		if (this.agent.agentName == "Hologram" && otherAgent.isPlayer == 0)
		{
			bool flag3 = true;
			List<Agent> playerAgentList = this.gc.playerAgentList;
			for (int num3 = 0; num3 < playerAgentList.Count; num3++)
			{
				string rel = otherAgent.relationships.GetRel(playerAgentList[num3]);
				if (rel == "Aligned" || rel == "Loyal" || rel == "Submissive")
				{
					flag3 = false;
				}
			}
			if (flag3)
			{
				this.SetRelInitial(otherAgent, "Hateful");
				otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
				this.SetRelHate(otherAgent, 25);
				otherAgent.relationships.SetRelHate(this.agent, 25);
			}
		}
		if (this.agent.agentName == "ObjectAgent" && this.agent.assignedObjectReal != null && this.agent.assignedObjectReal.owner == otherAgent.ownerID && otherAgent.ownerID != 0 && !this.agent.assignedObjectReal.ora.onFire)
		{
			this.SetRelInitial(otherAgent, "Aligned");
			otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
		}
		if (this.agent.ownerID == otherAgent.ownerID && otherAgent.ownerID > 0 && !this.agent.zombified && !otherAgent.zombified && (!this.agent.ghost || otherAgent.ghost) && (!otherAgent.ghost || this.agent.ghost) && ((this.agent.startingChunk == otherAgent.startingChunk && this.agent.startingChunk != 0) || (this.agent.startingSector == otherAgent.startingSector && this.agent.startingSector != 0)) && this.GetRel(otherAgent) != "Hateful")
		{
			this.SetRelInitial(otherAgent, "Aligned");
			otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
			if (!this.agent.wasPossessed)
			{
				List<Agent> playerAgentList2 = this.gc.playerAgentList;
				for (int num4 = 0; num4 < playerAgentList2.Count; num4++)
				{
					Agent agent2 = playerAgentList2[num4];
					string rel2 = otherAgent.relationships.GetRel(agent2);
					if (rel2 == "" || rel2 == "Neutral")
					{
						Relationship relationship = this.GetRelationship(agent2);
						relStatus relTypeCode = relationship.relTypeCode;
						if (relTypeCode == relStatus.Aligned || relTypeCode == relStatus.Hostile)
						{
							if (relTypeCode == relStatus.Aligned && !relationship.randomPeopleAligned)
							{
								otherAgent.relationships.SetRelInitial(agent2, "Aligned");
							}
							if (relTypeCode == relStatus.Hostile)
							{
								otherAgent.relationships.SetRelInitial(agent2, "Annoyed");
							}
						}
					}
				}
			}
		}
		if (this.agent.arenaBattler && otherAgent.arenaBattler)
		{
			this.SetRelInitial(otherAgent, "Aligned");
			otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
		}
		if (this.agent.statusEffects.hasTrait("GenericAgentsAligned") && otherAgent.agentName == "Hobo" && !otherAgent.guardSequence)
		{
			otherAgent.relationships.SetRelInitial(this.agent, "Loyal");
		}
		if (this.agent.statusEffects.hasTrait("MafiaAligned") && otherAgent.agentName == "Mafia")
		{
			otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
		}
		bool flag4 = false;
		bool flag5 = true;
		if (this.agent.agentName == "Custom" && this.agent.agentRealName != otherAgent.agentRealName)
		{
			flag5 = false;
		}
		if (flag5 && this.agent.statusEffects.hasTrait("DontHitOwnKind") && otherAgent.agentName == this.agent.agentName && otherAgent.relationships.GetRelCode(this.agent) == relStatus.Neutral)
		{
			otherAgent.relationships.SetRelInitial(this.agent, "Friendly");
			flag4 = true;
		}
		if (this.GetRel(otherAgent) == "Neutral" && (this.agent.oma.modProtectsProperty != 1 || this.agent.dontLeavePost) && (otherAgent.statusEffects.hasTrait("Likeable") || otherAgent.statusEffects.hasTrait("Likeable2")) && !this.agent.inhuman && !this.agent.mechEmpty && !this.agent.zombified)
		{
			if ((otherAgent.agentName == "Bartender" && otherAgent.oma.superSpecialAbility) || otherAgent.statusEffects.hasTrait("Likeable2"))
			{
				this.SetRelInitial(otherAgent, "Loyal");
			}
			else
			{
				this.SetRelInitial(otherAgent, "Friendly");
			}
		}
		else if (this.GetRel(otherAgent) == "Neutral" && otherAgent.statusEffects.hasTrait("Unlikeable") && !this.agent.inhuman && !this.agent.mechEmpty && !this.agent.zombified && (!this.QuestInvolvement(this.agent) || otherAgent.isPlayer == 0))
		{
			this.SetStrikes(otherAgent, 1);
		}
		else if ((this.agent.agentName == "Shopkeeper" || this.agent.agentName == "Bartender" || (this.agent.agentName == "OfficeDrone" && this.agent.startingChunkRealDescription == "OfficeBuilding") || this.agent.agentName == "Clerk" || (this.agent.startingChunkRealDescription == "Mall" && this.agent.ownerID != 0)) && this.agent.startingChunkRealDescription != "DeportationCenter" && this.GetRel(otherAgent) == "Neutral" && otherAgent.statusEffects.hasTrait("Suspicious") && this.agent.ownerID > 0 && (!this.QuestInvolvement(this.agent) || otherAgent.isPlayer == 0))
		{
			this.SetStrikes(otherAgent, 2);
		}
		if (otherAgent.bountyHunter && (this.agent.isPlayer > 0 || this.agent.playerColor != 0))
		{
			otherAgent.relationships.SetSecretHate(this.agent, true);
		}
		if (this.agent.oma.rioter && otherAgent.isPlayer != 0)
		{
			string rel3 = this.agent.relationships.GetRel(otherAgent);
			if (otherAgent != this.agent && (rel3 == "Neutral" || rel3 == "Annoyed" || rel3 == "Friendly") && this.agent.agentName != "Slave" && (!otherAgent.statusEffects.hasTrait("GenericAgentsAligned") || !(this.agent.agentName == "Hobo")) && (!otherAgent.statusEffects.hasTrait("MafiaAligned") || !(this.agent.agentName == "Mafia")) && (!otherAgent.statusEffects.hasTrait("CannibalsNeutral") || !(this.agent.agentName == "Cannibal")))
			{
				this.SetRelInitial(otherAgent, "Hateful");
				otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
				this.SetRelHate(otherAgent, 5);
				otherAgent.relationships.SetRelHate(this.agent, 5);
			}
		}
		if ((this.agent.statusEffects.hasTrait("RandomPeopleAligned") || this.agent.statusEffects.hasTrait("RandomPeopleAligned2")) && this.gc.levelType == "Normal" && (this.agent.isPlayer > 0 || this.agent.playerColor != 0) && !otherAgent.choseRandomAligned && !otherAgent.noRandomPeopleAligned && !this.agent.wasPossessing && !otherAgent.guardSequence)
		{
			otherAgent.choseRandomAligned = true;
			int num5 = 7;
			if (this.agent.statusEffects.hasTrait("RandomPeopleAligned2"))
			{
				num5 = 14;
			}
			if (this.gc.percentChance(num5) && otherAgent.isPlayer == 0 && otherAgent.questGiverQuest == null && otherAgent.questEnderQuest == null && otherAgent.rescueForQuest == null && otherAgent.relationships.GetRel(this.agent) != "Aligned" && otherAgent.agentName != "ButlerBot" && otherAgent.agentName != "MechEmpty" && otherAgent.agentName != "Assassin" && !otherAgent.arenaBattler && !otherAgent.oma.hidden && (!(this.agent.agentName == "Slavemaster") || (!(otherAgent.agentName == "Slavemaster") && !otherAgent.statusEffects.hasSpecialAbility("Enslave") && !(otherAgent.agentName == "Slave"))))
			{
				if (this.agent.isPlayer == 0)
				{
					this.SetRelInitial(otherAgent, "Aligned");
				}
				otherAgent.relationships.SetRelInitial(this.agent, "Aligned");
				otherAgent.relationships.GetRelationship(this.agent).randomPeopleAligned = true;
			}
		}
		if (this.agent.statusEffects.hasTrait("MechHateTrait") && this.gc.levelType == "Normal" && (otherAgent.agentName == "Gangbanger" || otherAgent.agentName == "GangbangerB" || otherAgent.agentName == "Mafia" || otherAgent.agentName == "DrugDealer" || otherAgent.agentName == "Cannibal" || otherAgent.agentName == "Slavemaster" || otherAgent.agentName == "Thief" || otherAgent.agentName == "Vampire") && !otherAgent.cannotSecretHate && !otherAgent.warZoneAgent)
		{
			otherAgent.relationships.GetRelationship(this.agent).mechHate = true;
			otherAgent.oma.mustBeGuilty = true;
		}
		if (this.agent.statusEffects.hasTrait("RandomPeopleSecretHate") && this.gc.levelType == "Normal" && (this.agent.isPlayer > 0 || this.agent.playerColor != 0))
		{
			bool flag6 = false;
			if (otherAgent.choseSecretHate && otherAgent.hasSecretHate)
			{
				flag6 = true;
			}
			else if (otherAgent.choseSecretHate && !otherAgent.hasSecretHate)
			{
				flag6 = false;
			}
			else if (!otherAgent.choseSecretHate && this.gc.percentChance(7))
			{
				flag6 = true;
			}
			if (otherAgent.cannotSecretHate)
			{
				flag6 = false;
			}
			if (flag6 && otherAgent.isPlayer == 0 && otherAgent.questGiverQuest == null && otherAgent.questEnderQuest == null && otherAgent.rescueForQuest == null && otherAgent.relationships.GetRel(this.agent) != "Aligned" && otherAgent.relationships.GetRel(this.agent) != "Loyal" && otherAgent.relationships.GetRel(this.agent) != "Friendly" && !otherAgent.ghost && otherAgent.gang == 0 && otherAgent.agentName != "UpperCruster" && otherAgent.agentName != "ButlerBot" && otherAgent.agentName != "CopBot" && otherAgent.agentName != "RobotPlayer" && otherAgent.agentName != "Alien" && !otherAgent.enforcer && !otherAgent.cantBeBountyHunter && !otherAgent.arenaBattler && (!(this.agent.agentName == "Slavemaster") || (!(otherAgent.agentName == "Slavemaster") && !otherAgent.statusEffects.hasSpecialAbility("Enslave") && !(otherAgent.agentName == "Slave"))))
			{
				bool flag7 = true;
				if (this.agent.statusEffects.hasTrait("Bodyguard") && (otherAgent.agentName == "Shopkeeper" || otherAgent.agentName == "DrugDealer" || otherAgent.agentName == "Bartender"))
				{
					flag7 = false;
					for (int num6 = 0; num6 < this.gc.agentList.Count; num6++)
					{
						Agent agent3 = this.gc.agentList[num6];
						if (agent3.startingChunk == otherAgent.startingChunk && agent3.ownerID == otherAgent.ownerID && agent3.startingChunk != 0)
						{
							agent3.cantBeBountyHunter = true;
						}
					}
				}
				if (flag7)
				{
					otherAgent.relationships.SetSecretHate(this.agent, true);
					otherAgent.choseSecretHate = true;
					otherAgent.hasSecretHate = true;
				}
			}
		}
		if (this.agent.statusEffects.hasTrait("EveryoneHatesZombie") && this.gc.levelType == "Normal" && !otherAgent.objectAgent && (!this.agent.statusEffects.hasTrait("EveryoneHatesZombie") || !otherAgent.statusEffects.hasTrait("EveryoneHatesZombie") || !(this.agent.agentName != "Zombie") || !(otherAgent.agentName != "Zombie") || this.agent.zombified || otherAgent.zombified))
		{
			if (this.agent.isPlayer == 0 && otherAgent.zombified)
			{
				if (!flag4)
				{
					this.agent.relationships.SetRelInitial(otherAgent, "Neutral");
					otherAgent.relationships.SetRelInitial(this.agent, "Neutral");
					this.agent.relationships.SetRelHate(otherAgent, 0);
					otherAgent.relationships.SetRelHate(this.agent, 0);
				}
			}
			else if (this.agent.isPlayer == 0 && !otherAgent.zombified && otherAgent.agentName != "Zombie")
			{
				string text = "DontCare";
				if (otherAgent.zombieReaction == "Scared")
				{
					text = "Scared";
				}
				else if (otherAgent.zombieReaction == "Hateful")
				{
					text = "Hateful";
				}
				else if (otherAgent.zombieReaction == "" || otherAgent.zombieReaction == null)
				{
					if (this.gc.percentChance(80) && !otherAgent.warZoneHero)
					{
						text = "Scared";
					}
					else
					{
						text = "Hateful";
					}
				}
				if (otherAgent.mechEmpty || otherAgent.ghost || otherAgent.inhuman || (otherAgent.rescueForQuest != null && this.gc.levelFeeling != "Zombies"))
				{
					if (!flag4)
					{
						this.agent.relationships.SetRelInitial(otherAgent, "Neutral");
						otherAgent.relationships.SetRelInitial(this.agent, "Neutral");
					}
				}
				else
				{
					this.agent.relationships.SetRelInitial(otherAgent, "Hateful");
					this.agent.relationships.SetRelHate(otherAgent, 25);
					if (text == "Hateful")
					{
						otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
						otherAgent.relationships.SetRelHate(this.agent, 5);
					}
					else if (!flag4)
					{
						otherAgent.relationships.SetRelInitial(this.agent, "Neutral");
					}
				}
			}
			else
			{
				string text2 = "DontCare";
				if (otherAgent.zombieReaction == "Scared")
				{
					text2 = "Scared";
				}
				else if (otherAgent.zombieReaction == "Hateful")
				{
					text2 = "Hateful";
				}
				else if (otherAgent.zombieReaction == "" || otherAgent.zombieReaction == null)
				{
					if (otherAgent.warZoneHero)
					{
						text2 = "Neutral";
					}
					else if (this.gc.percentChance(80) && otherAgent.killForQuest == null)
					{
						text2 = "Scared";
					}
					else
					{
						text2 = "Hateful";
					}
				}
				if (otherAgent.cannotSecretHate)
				{
					text2 = "Scared";
				}
				if (text2 == "Hateful" || text2 == "Scared")
				{
					this.SetupZombieReaction(text2, otherAgent);
				}
			}
		}
		if (this.gc.challenges.Contains("EveryoneHatesYou") && this.gc.levelType == "Normal" && (this.agent.isPlayer > 0 || this.agent.playerColor != 0) && otherAgent.isPlayer == 0 && otherAgent.questGiverQuest == null && otherAgent.questEnderQuest == null && otherAgent.rescueForQuest == null && otherAgent.relationships.GetRel(this.agent) != "Aligned" && otherAgent.relationships.GetRel(this.agent) != "Loyal" && !otherAgent.zombified && !otherAgent.mechEmpty && !otherAgent.hologram && !otherAgent.butlerBot && !otherAgent.ghost)
		{
			otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
			otherAgent.relationships.SetRelHate(this.agent, 5);
			otherAgent.oma.mustBeGuilty = true;
		}
		if (this.agent.killerRobot)
		{
			this.agent.relationships.SetRelInitial(otherAgent, "Hateful");
			this.agent.relationships.SetRelHate(otherAgent, 5);
		}
		if (otherAgent.killerRobot)
		{
			otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
			otherAgent.relationships.SetRelHate(this.agent, 5);
		}
	}

	public void SetupZombieReaction(string zombieReaction, Agent otherAgent)
	{
		if (otherAgent.isPlayer == 0 && otherAgent.questGiverQuest == null && otherAgent.questEnderQuest == null && otherAgent.rescueForQuest == null && otherAgent.relationships.GetRel(this.agent) != "Aligned" && otherAgent.relationships.GetRel(this.agent) != "Loyal" && otherAgent.relationships.GetRel(this.agent) != "Friendly" && !otherAgent.ghost && !otherAgent.inhuman && !otherAgent.mechEmpty && !otherAgent.zombified && otherAgent.agentName != "Zombie" && this.agent.statusEffects.hasTrait("EveryoneHatesZombie"))
		{
			if (zombieReaction == "Hateful")
			{
				otherAgent.zombieReaction = "Hateful";
				if (this.agent.isPlayer != 0)
				{
					otherAgent.relationships.SetSecretHate(this.agent, true);
					otherAgent.choseSecretHate = true;
					otherAgent.hasSecretHate = true;
					return;
				}
				otherAgent.relationships.SetRelInitial(this.agent, "Hateful");
				otherAgent.relationships.SetRelHate(this.agent, 5);
				return;
			}
			else
			{
				otherAgent.zombieReaction = "Scared";
			}
		}
	}

	public bool RelForRescueQuestOkay(Agent otherAgent)
	{
		return (!this.agent.statusEffects.hasTrait("HatesBlahds") || !(otherAgent.agentName == "GangbangerB")) && (!otherAgent.statusEffects.hasTrait("HatesBlahds") || !(this.agent.agentName == "GangbangerB")) && (!this.agent.statusEffects.hasTrait("HatesCrepes") || !(otherAgent.agentName == "Gangbanger")) && (!otherAgent.statusEffects.hasTrait("HatesCrepes") || !(this.agent.agentName == "Gangbanger")) && (!this.agent.statusEffects.hasTrait("HatesScientist") || !(otherAgent.agentName == "Scientist")) && (!otherAgent.statusEffects.hasTrait("HatesScientist") || !(this.agent.agentName == "Scientist")) && (!this.agent.statusEffects.hasTrait("HatesGorilla") || !(otherAgent.agentName == "Gorilla")) && (!otherAgent.statusEffects.hasTrait("HatesGorilla") || !(this.agent.agentName == "Gorilla"));
	}

	public bool RelForRescueQuestOkayMult(string otherAgentName)
	{
		return (!(this.agent.agentName == "Gangbanger") || !(otherAgentName == "GangbangerB")) && (!(otherAgentName == "Gangbanger") || !(this.agent.agentName == "GangbangerB")) && (!(this.agent.agentName == "GangbangerB") || !(otherAgentName == "Gangbanger")) && (!(otherAgentName == "GangbangerB") || !(this.agent.agentName == "Gangbanger")) && (!(this.agent.agentName == "Gorilla") || !(otherAgentName == "Scientist")) && (!(otherAgentName == "Gorilla") || !(this.agent.agentName == "Scientist")) && (!(this.agent.agentName == "Scientist") || !(otherAgentName == "Gorilla")) && (!(otherAgentName == "Scientist") || !(this.agent.agentName == "Gorilla"));
	}

	public void DetermineRel(Agent otherAgent, Relationship myRel)
	{
		relStatus relTypeCode = myRel.relTypeCode;
		float num = myRel.relHate;
		float num2 = (float)myRel.relStrikes;
		if (relTypeCode == relStatus.Neutral || relTypeCode == relStatus.Friendly || relTypeCode == relStatus.Annoyed)
		{
			if (num2 >= 3f)
			{
				myRel.relHate += 5f;
				num = myRel.relHate;
			}
			else if (num2 == 1f && !myRel.saidStrike1)
			{
				myRel.saidStrike1 = true;
				if (this.gc.loadComplete && this.agent.isPlayer == 0 && !otherAgent.justSpawned && !this.agent.justSpawned && !this.agent.objectAgent && !otherAgent.settingRelsLate && !this.agent.justHypnotized && this.agent.mostRecentGoalCode != goalType.Battle)
				{
					if (!this.agent.SomeoneSaying("Strike1") && !this.agent.currentlySettingUpStats && !otherAgent.currentlySettingUpStats && !this.resettingAllRelationships && this.gc.serverPlayer)
					{
						if (!this.agent.inhuman)
						{
							this.agent.SayDialogue("Strike1");
						}
						this.gc.audioHandler.Play(this.agent, "AgentAnnoyed");
					}
					this.agent.movement.RotateToObject(otherAgent.go);
					if (this.agent.stateIndicator != null)
					{
						if (this.agent.stateIndicator.curAnim == "SearchStatic")
						{
							this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
						}
						else if (this.agent.stateIndicator.curAnim == "Search")
						{
							this.agent.stateIndicator.setSearchToNoAnim = true;
						}
					}
				}
			}
			else if (num2 == 2f)
			{
				if (relTypeCode != relStatus.Annoyed)
				{
					this.SetRel(otherAgent, "Annoyed");
				}
				if (this.gc.loadComplete && !this.agent.memoryErasing && myRel.annoyedCountdown == 10f && !myRel.saidStrike2)
				{
					myRel.saidStrike2 = true;
					if (this.agent.isPlayer == 0 && !otherAgent.justSpawned && !this.agent.justSpawned && !this.agent.objectAgent && !otherAgent.settingRelsLate && !this.agent.justHypnotized && this.agent.mostRecentGoalCode != goalType.Battle)
					{
						if (!this.agent.SomeoneSaying("Strike2") && !this.agent.SomeoneSaying("Strike2Owner") && !this.agent.SomeoneSaying("AnnoyedGetOut") && !this.agent.currentlySettingUpStats && !otherAgent.currentlySettingUpStats && !this.resettingAllRelationships && !this.agent.oma.hidden && this.gc.serverPlayer)
						{
							if (!this.agent.inhuman)
							{
								if (this.agent.ownerID > 0 && !this.agent.hasFled)
								{
									this.agent.SayDialogue("Strike2Owner");
								}
								else
								{
									this.agent.SayDialogue("Strike2");
								}
							}
							this.gc.audioHandler.Play(this.agent, "AgentAnnoyed");
						}
						this.agent.movement.RotateToObject(otherAgent.go);
						this.agent.cantSleep = true;
						if (this.agent.stateIndicator != null)
						{
							if (this.agent.stateIndicator.curAnim == "SearchStatic")
							{
								this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
							}
							else if (this.agent.stateIndicator.curAnim == "Search")
							{
								this.agent.stateIndicator.setSearchToNoAnim = true;
							}
						}
					}
				}
			}
		}
		switch (relTypeCode)
		{
		case relStatus.Neutral:
			if (num < 0f)
			{
				this.SetRel(otherAgent, "Friendly");
				return;
			}
			if (num >= 5f)
			{
				this.SetRel(otherAgent, "Hateful");
				return;
			}
			if (num > 0f)
			{
				this.SetRel(otherAgent, "Annoyed");
				return;
			}
			break;
		case relStatus.Aligned:
		case relStatus.Hostile:
		case relStatus.Submissive:
			break;
		case relStatus.Loyal:
			if (num >= 5f)
			{
				this.SetRel(otherAgent, "Hateful");
			}
			break;
		case relStatus.Friendly:
			if (num < 0f)
			{
				this.SetRel(otherAgent, "Friendly");
				return;
			}
			if (num >= 5f)
			{
				this.SetRel(otherAgent, "Hateful");
				return;
			}
			if (num > 0f)
			{
				this.SetRel(otherAgent, "Annoyed");
				return;
			}
			break;
		case relStatus.Annoyed:
			if (num < 0f)
			{
				this.SetRel(otherAgent, "Neutral");
			}
			else if (num >= 5f)
			{
				this.SetRel(otherAgent, "Hateful");
			}
			if (num2 < 1f)
			{
				this.SetStrikes(otherAgent, 1);
				return;
			}
			break;
		default:
			return;
		}
	}

	public void CancelJob(Agent otherAgent, string relType)
	{
		if ((this.agent.job != "" || this.agent.employer == otherAgent) && otherAgent.isPlayer > 0 && relType == "Hateful")
		{
			this.agent.job = "";
			this.agent.jobCode = jobType.None;
			this.agent.jobBig = "";
			this.agent.jobBigCode = jobType.None;
			if (this.agent.following == otherAgent)
			{
				this.agent.SetFollowing(null);
			}
			if (this.agent.employer == otherAgent)
			{
				this.agent.SetEmployer(null);
			}
			this.agent.SetTraversable("");
			this.LeaveParty(this.agent);
		}
	}

	public IEnumerator joinPartyDelay(Agent otherAgent, string joinType)
	{
		this.joiningParty = true;
		yield return null;
		this.joiningParty = false;
		if (otherAgent.playerColor != 0 && otherAgent.oma.notReadyToEnterLevel)
		{
			while (otherAgent.oma.notReadyToEnterLevel)
			{
				yield return null;
			}
		}
		if (this.CanJoinParty(otherAgent))
		{
			this.agent.job = "Follow";
			this.agent.jobCode = jobType.Follow;
			this.agent.SetFollowing(otherAgent);
			this.agent.SetEmployer(otherAgent);
			this.agent.SetTraversable("");
			this.agent.SetFormerEmployer(otherAgent);
			this.agent.challengedToFight = 0;
			this.agent.challengedToFightAgentID = 0;
			this.agent.challengedToFightAgent = null;
			this.JoinParty(otherAgent, joinType);
			if (joinType == "HireAsProtection")
			{
				if (this.agent.relationships.GetRel(otherAgent) != "Aligned")
				{
					this.agent.relationships.SetRel(otherAgent, "Loyal");
				}
				this.agent.killsForEmployer = 0;
			}
			else if (joinType == "HireUnofficially")
			{
				otherAgent.GetComponent<Relationships>().SetRel(this.agent, "Aligned");
				this.agent.relationships.SetRel(otherAgent, "Aligned");
			}
			else if (joinType == "GetZombie")
			{
				otherAgent.GetComponent<Relationships>().SetRel(this.agent, "Aligned");
				this.agent.relationships.SetRel(otherAgent, "Aligned");
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent != otherAgent && agent != this.agent && (agent.isPlayer != 0 || agent.employer != null))
					{
						this.agent.relationships.SetRel(agent, "Aligned");
						agent.relationships.SetRel(this.agent, "Aligned");
					}
				}
			}
			else if (joinType == "GetSlave")
			{
				if (!this.agent.zombified)
				{
					if (this.agent.relationships.GetRel(otherAgent) != "Aligned")
					{
						this.agent.relationships.SetRel(otherAgent, "Submissive");
					}
					List<Agent> playerAgentList = this.gc.playerAgentList;
					for (int j = 0; j < playerAgentList.Count; j++)
					{
						Agent agent2 = playerAgentList[j];
						if (agent2 != otherAgent)
						{
							this.agent.relationships.SetRel(agent2, "Neutral");
						}
					}
					for (int k = 0; k < this.gc.agentList.Count; k++)
					{
						Agent agent3 = this.gc.agentList[k];
						if (agent3.slaveOwners.Contains(otherAgent) && agent3 != this.agent && agent3 != otherAgent)
						{
							this.agent.relationships.SetRel(agent3, "Loyal");
							agent3.relationships.SetRel(this.agent, "Loyal");
						}
						else if (Vector2.Distance(agent3.tr.position, this.agent.tr.position) < agent3.LOSRange / this.agent.hardToSeeFromDistance && agent3 != this.agent && agent3 != otherAgent && agent3.relationships.GetRel(this.agent) == "Hateful")
						{
							this.agent.relationships.SetRel(agent3, "Neutral");
							agent3.relationships.SetRel(this.agent, "Neutral");
						}
					}
				}
				this.agent.ClearSlaveOwners();
				this.agent.slaveOwners.Add(otherAgent);
				otherAgent.slavesOwned.Add(this.agent);
				this.agent.canGoBetweenLevels = true;
				this.agent.gc.playerAgent.objectMult.ChangeSlaveOwners(this.agent);
				this.agent.SetGettingArrestedByAgent(null);
				if (this.gc.multiplayerMode && this.gc.serverPlayer)
				{
					this.agent.objectMult.SpecialAbility("StopArresting", this.agent);
				}
			}
			for (int l = 0; l < this.gc.agentList.Count; l++)
			{
				Agent agent4 = this.gc.agentList[l];
				if (agent4 != this.agent && agent4 != otherAgent && (agent4.employer != null || (agent4.isPlayer != 0 && agent4 != this.agent.employer)) && this.agent.relationships.GetRelCode(agent4) != relStatus.Aligned && agent4.relationships.GetRelCode(this.agent) != relStatus.Aligned && (this.agent.relationships.GetRelCode(otherAgent) == relStatus.Aligned || this.agent.relationships.GetRelCode(otherAgent) == relStatus.Loyal || this.agent.relationships.GetRel(otherAgent) == "Submissive"))
				{
					if (this.agent.relationships.GetRel(otherAgent) == "Submissive")
					{
						this.agent.relationships.SetRelHate(agent4, 0);
						agent4.relationships.SetRelHate(this.agent, 0);
						this.agent.relationships.SetRel(agent4, "Submissive");
						agent4.relationships.SetRel(this.agent, "Submissive");
					}
					else if (agent4.relationships.GetRelCode(otherAgent) == relStatus.Loyal)
					{
						this.agent.relationships.SetRelHate(agent4, 0);
						agent4.relationships.SetRelHate(this.agent, 0);
						this.agent.relationships.SetRel(agent4, "Loyal");
						agent4.relationships.SetRel(this.agent, "Loyal");
					}
					else if (agent4.relationships.GetRelCode(otherAgent) == relStatus.Aligned)
					{
						this.agent.relationships.SetRelHate(agent4, 0);
						agent4.relationships.SetRelHate(this.agent, 0);
						if (this.agent.oma.bodyGuarded && otherAgent.isPlayer != 0)
						{
							this.agent.relationships.SetRel(agent4, "Aligned");
							agent4.relationships.SetRel(this.agent, "Aligned");
						}
						else
						{
							this.agent.relationships.SetRel(agent4, "Loyal");
							agent4.relationships.SetRel(this.agent, "Loyal");
						}
					}
				}
				if (otherAgent.oma.superSpecialAbility)
				{
					if (otherAgent.agentName == "Gangbanger" && this.agent.agentName == "GangbangerB" && agent4.agentName == "Gangbanger")
					{
						for (int m = 0; m < this.gc.agentList.Count; m++)
						{
							Agent agent5 = this.gc.agentList[m];
							if (agent5.agentName == "GangbangerB" && agent4.relationships.GetRelCode(agent5) == relStatus.Hostile)
							{
								agent5.relationships.SetRelHate(agent4, 0);
								agent4.relationships.SetRelHate(agent5, 0);
								agent5.relationships.SetRel(agent4, "Loyal");
								agent4.relationships.SetRel(agent5, "Loyal");
							}
						}
					}
					else if (otherAgent.agentName == "GangbangerB" && this.agent.agentName == "Gangbanger" && agent4.agentName == "GangbangerB")
					{
						for (int n = 0; n < this.gc.agentList.Count; n++)
						{
							Agent agent6 = this.gc.agentList[n];
							if (agent6.agentName == "Gangbanger" && agent4.relationships.GetRelCode(agent6) == relStatus.Hostile)
							{
								agent6.relationships.SetRelHate(agent4, 0);
								agent4.relationships.SetRelHate(agent6, 0);
								agent6.relationships.SetRel(agent4, "Loyal");
								agent4.relationships.SetRel(agent6, "Loyal");
							}
						}
					}
				}
			}
			for (int num = 0; num < this.gc.agentList.Count; num++)
			{
				Agent agent7 = this.gc.agentList[num];
				if (agent7.slaveOwners.Contains(this.agent) && agent7.slaveOwners.Count == 1)
				{
					agent7.SetFollowing(this.agent);
				}
			}
		}
		yield break;
	}

	public bool CanJoinParty(Agent interactingAgent)
	{
		relStatus relCode = this.GetRelCode(interactingAgent);
		if ((relCode != relStatus.Hostile && (relCode != relStatus.Annoyed || interactingAgent.statusEffects.hasTrait("Mugger") || interactingAgent.statusEffects.hasTrait("Mugger2"))) || this.agent.enslavedByPlayer)
		{
			return true;
		}
		this.SetRelHate(interactingAgent, 0);
		this.SetRel(interactingAgent, "Aligned");
		return true;
	}

	public void JoinParty(Agent interactingAgent)
	{
		this.JoinParty(interactingAgent, "");
	}

	public void JoinParty(Agent interactingAgent, string joinType)
	{
		if (this.CanJoinParty(interactingAgent))
		{
			if (this.agent.npcFromPreviousLevel <= 0 || this.gc.timeSinceLoad >= 5f)
			{
				this.agent.settingNewHealth = true;
				if (interactingAgent != null)
				{
					if (interactingAgent.statusEffects.hasTrait("FollowersExtraHealth"))
					{
						if (!this.gc.challenges.Contains("HalfHealth"))
						{
							this.agent.halfEndurancePlus = true;
						}
						else
						{
							this.agent.halfEndurancePlus2 = true;
						}
					}
					else if (interactingAgent.statusEffects.hasTrait("FollowersExtraHealth2"))
					{
						if (!this.gc.challenges.Contains("HalfHealth"))
						{
							this.agent.halfEndurancePlus2 = true;
						}
						else
						{
							this.agent.halfEndurancePlus3 = true;
						}
					}
					else
					{
						this.agent.halfEndurance = true;
					}
				}
				else
				{
					this.agent.halfEndurance = true;
				}
				this.agent.SetEndurance(this.agent.enduranceStatMod);
				if (joinType != "GetSlave")
				{
					this.agent.StartCoroutine(this.agent.SetHealthDelay(this.agent.healthMax));
				}
			}
			if (interactingAgent.aboveTheLaw)
			{
				this.agent.statusEffects.AddStatusEffect("AboveTheLaw", true, true);
			}
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (this.agent.relationships.GetRel(agent) != "Hateful" && agent.relationships.GetRel(this.agent) != "Hateful" && this.agent.relationships.GetRel(agent) != "Aligned" && agent.relationships.GetRel(this.agent) != "Aligned")
				{
					if (this.agent.questGiverQuest != null && (this.agent.relationships.GetRel(agent) == "Annoyed" || agent.relationships.GetRel(this.agent) == "Annoyed"))
					{
						this.agent.relationships.SetRel(agent, "Neutral");
						agent.relationships.SetRel(this.agent, "Neutral");
					}
					if (agent.relationships.GetRel(interactingAgent) == "Friendly")
					{
						this.agent.relationships.SetRel(agent, "Friendly");
						agent.relationships.SetRel(this.agent, "Friendly");
					}
					if (agent.relationships.GetRel(interactingAgent) == "Submissive")
					{
						this.agent.relationships.SetRel(agent, "Loyal");
						agent.relationships.SetRel(this.agent, "Submissive");
					}
					if (this.agent.relationships.GetRel(interactingAgent) == "Aligned" || this.agent.relationships.GetRel(interactingAgent) == "Loyal")
					{
						if (agent.relationships.GetRel(interactingAgent) == "Loyal")
						{
							if (agent.employer == interactingAgent || this.agent.employer == interactingAgent)
							{
								this.agent.relationships.SetRel(agent, "Loyal");
								agent.relationships.SetRel(this.agent, "Loyal");
							}
							else
							{
								this.agent.relationships.SetRel(agent, "Friendly");
								agent.relationships.SetRel(this.agent, "Friendly");
							}
						}
						if (agent.relationships.GetRel(interactingAgent) == "Aligned")
						{
							if (agent.employer == interactingAgent || this.agent.employer == interactingAgent)
							{
								this.agent.relationships.SetRel(agent, "Loyal");
								agent.relationships.SetRel(this.agent, "Loyal");
							}
							else
							{
								this.agent.relationships.SetRel(agent, "Friendly");
								agent.relationships.SetRel(this.agent, "Friendly");
							}
						}
					}
				}
			}
		}
	}

	public void LeaveParty(Agent interactingAgent)
	{
		if (!this.gc.challenges.Contains("HalfHealth"))
		{
			this.agent.halfEndurance = false;
		}
		this.agent.halfEndurancePlus = false;
		this.agent.halfEndurancePlus2 = false;
		this.agent.halfEndurancePlus3 = false;
		this.agent.SetEndurance(this.agent.enduranceStatMod);
		if (this.agent.agentHealthBar != null)
		{
			this.agent.agentHealthBar.ChangeHealth();
		}
		if (this.agent.aboveTheLaw)
		{
			this.agent.statusEffects.RemoveStatusEffect("AboveTheLaw");
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (this.agent.relationships.GetRel(agent) == "Loyal" || this.agent.relationships.GetRel(agent) == "Submissive")
			{
				string initialRelType = this.agent.relationships.GetRelationship(agent).initialRelType;
				string initialRelType2 = agent.relationships.GetRelationship(this.agent).initialRelType;
				if (agent.finishedLevel || agent.finishedLevelImmediate)
				{
					this.SetRelHate(agent, 0);
					agent.relationships.SetRelHate(this.agent, 0);
					this.agent.relationships.SetRel(agent, "Friendly");
					agent.relationships.SetRel(this.agent, "Friendly");
				}
				else if (initialRelType != "Annoyed" && initialRelType != "Hateful")
				{
					this.SetRelHate(agent, 0);
					agent.relationships.SetRelHate(this.agent, 0);
					this.agent.relationships.SetRel(agent, initialRelType);
					agent.relationships.SetRel(this.agent, initialRelType2);
				}
				else
				{
					this.SetRelHate(agent, 0);
					agent.relationships.SetRelHate(this.agent, 0);
					this.agent.relationships.SetRel(agent, "Neutral");
					agent.relationships.SetRel(this.agent, "Neutral");
				}
			}
		}
	}

	public void LeavePartyAfterSeconds(float mySeconds)
	{
		base.StartCoroutine(this.LeavePartyAfterSeconds2(mySeconds));
	}

	private IEnumerator LeavePartyAfterSeconds2(float mySeconds)
	{
		yield return null;
		yield return null;
		if (this.agent.employer != null)
		{
			while (Vector2.Distance(this.agent.tr.position, this.agent.employer.tr.position) > 4f)
			{
				yield return null;
			}
		}
		yield return new WaitForSeconds(mySeconds);
		while (this.agent.mostRecentGoalCode != goalType.Follow)
		{
			yield return null;
		}
		this.agent.job = "";
		this.agent.jobCode = jobType.None;
		this.agent.jobBig = "";
		this.agent.jobBigCode = jobType.None;
		this.agent.SetFollowing(null);
		this.agent.SetEmployer(null);
		this.agent.SetTraversable("");
		this.agent.killsForEmployer = 0;
		yield break;
	}

	public IEnumerator RescueFollowFailSafe(Agent rescuer, Quest quest)
	{
		yield return new WaitForSeconds(0.1f);
		if (!this.agent.dead && quest.questStatusCode != questStatusType.Failed)
		{
			this.agent.job = "Follow";
			this.agent.jobCode = jobType.Follow;
			this.agent.SetEmployer(rescuer);
			this.agent.SetTraversable("");
			this.agent.SetFollowing(rescuer);
		}
		yield return new WaitForSeconds(0.1f);
		if (!this.agent.dead && quest.questStatusCode != questStatusType.Failed)
		{
			this.agent.job = "Follow";
			this.agent.jobCode = jobType.Follow;
			this.agent.SetEmployer(rescuer);
			this.agent.SetTraversable("");
			this.agent.SetFollowing(rescuer);
		}
		yield return new WaitForSeconds(0.1f);
		if (!this.agent.dead && quest.questStatusCode != questStatusType.Failed)
		{
			this.agent.job = "Follow";
			this.agent.jobCode = jobType.Follow;
			this.agent.SetEmployer(rescuer);
			this.agent.SetTraversable("");
			this.agent.SetFollowing(rescuer);
		}
		yield break;
	}

	public void GetRelationship2(Agent otherAgent, Relationship[] arrayToFill)
	{
		for (int i = 0; i < this.RelList.Count; i++)
		{
			if (this.RelList[i].agent == otherAgent)
			{
				arrayToFill[0] = this.RelList[i];
				return;
			}
		}
	}

	public void LastSaw(Agent otherAgent)
	{
		if (!otherAgent.brain.active && !otherAgent.objectMultAgent._dead && !otherAgent.oma._frozen)
		{
			return;
		}
		if ((otherAgent.prisoner == 0 && this.agent.prisoner == 0) || (otherAgent.prisoner == this.agent.prisoner && (otherAgent.isPlayer > 0 || otherAgent.startingChunk == this.agent.startingChunk)) || (otherAgent.prisoner == this.agent.prisoner && otherAgent.isPlayer == 0 && (otherAgent.startingChunk == 0 || this.agent.startingChunk == 0) && otherAgent.prisoner != 0))
		{
			bool flag = false;
			Relationship relationship = this.RelList2[otherAgent.agentID];
			if (otherAgent.objectMultAgent._dead && (relationship.didDeadBodySearch || relationship.relTypeCode != relStatus.Aligned))
			{
				return;
			}
			relationship.lastSawTimer++;
			if (relationship.justWentHostileLOS)
			{
				relationship.lastSawTimer = 0;
			}
			else if (otherAgent.isPlayer == 0 && (this.agent.isBattling || this.agent.inCombat || this.agent.inFleeCombat) && this.agent.hasOpponent && this.agent.opponentID != otherAgent.agentID)
			{
				if (relationship.lastSawTimer >= 6)
				{
					relationship.lastSawTimer = 0;
				}
			}
			else if (relationship.lastSawTimer >= 3)
			{
				relationship.lastSawTimer = 0;
			}
			relationship.didLOS360Check = false;
			relationship.LOS360CheckResult = false;
			bool flag2 = false;
			if (otherAgent.underBox && !relationship.sawUnderBox && (!otherAgent.walking || otherAgent.curOwnerTile != this.agent.ownerID || this.agent.ownerID == 0) && (!otherAgent.walking || !this.agent.enforcer || this.agent.oma.modProtectsProperty != 1))
			{
				flag2 = true;
			}
			if ((!otherAgent.invisible || relationship.sawBecomeHidden) && !otherAgent.ghost && !flag2)
			{
				if (this.agent.movement.InVisionBoundsAgent(otherAgent))
				{
					if ((relationship.relTypeCode == relStatus.Hostile || (relationship.relTypeCode == relStatus.Annoyed && (otherAgent.curOwnerTile == this.agent.ownerID || this.agent.ownerID == 99) && otherAgent.curChunk == this.agent.startingChunk) || this.agent.followingNum == otherAgent.agentID || (this.agent.agentActive && (otherAgent.mostRecentGoalCode == goalType.Battle || otherAgent.mostRecentGoalCode == goalType.Flee || otherAgent.hasEmployer) && this.agent.mostRecentGoalCode != goalType.Battle && (otherAgent.curOwnerTile == this.agent.ownerID || this.agent.ownerID == 99 || otherAgent.curChunk == this.agent.startingChunk)) || (this.agent.oma._modProtectsProperty != 0 && (((otherAgent.curOwnerTile == this.agent.ownerID || this.agent.ownerID == 99) && otherAgent.curChunk == this.agent.startingChunk) || (this.agent.enforcer && this.gc.policeLockdown))) || ((relationship.relTypeCode == relStatus.Aligned || relationship.relTypeCode == relStatus.Loyal) && ((otherAgent.objectMultAgent._dead && !otherAgent.bodyVanished && otherAgent.deadTime < 8f) || otherAgent.hasJustHitByAgent)) || this.agent.losCheckAtIntervalsTime == 9 || otherAgent.oma._frozen || this.agent.haterated || otherAgent.hasGettingArrestedByAgent || otherAgent.hasGettingBitByAgent || relationship.justWentHostileLOS || otherAgent.isPlayer != 0) && (!this.agent.notMovedSinceLastAIUpdate || !otherAgent.notMovedSinceLastAIUpdate || this.gc.tileInfo.wallsDirtied || !this.agent.previousActiveState || this.agent.haterated || this.agent.objectMultAgent._dead || this.agent.followingNum == otherAgent.agentID || relationship.justWentHostileLOS) && (relationship.lastSawTimer == 0 || otherAgent.isPlayer != 0 || this.agent.isBattling || this.agent.inCombat || this.agent.inFleeCombat) && (relationship.lastSawTimer == 0 || otherAgent.isPlayer != 0 || (!this.agent.isBattling && !this.agent.inCombat && !this.agent.inFleeCombat) || !this.agent.hasOpponent || this.agent.opponentID == otherAgent.agentID) && (relationship.lastSawTimer == 0 || otherAgent.isPlayer != 0 || this.agent.mostRecentGoalCode != goalType.NoiseReact || otherAgent.mostRecentGoalCode != goalType.Battle || relationship.relTypeCode != relStatus.Neutral || this.agent.investigatingCrime))
					{
						relationship.distance = Vector2.Distance(this.agent.curPosition, otherAgent.curPosition);
						if (relationship.distance < this.agent.LOSRange / otherAgent.hardToSeeFromDistance)
						{
							if (this.lastSawGoalSpecial)
							{
								bool flag3 = false;
								Relationship relationship2 = otherAgent.relationships.RelList2[this.agent.agentID];
								if (relationship2.didLOS360Check && relationship2.LOS360CheckResult)
								{
									flag3 = true;
								}
								else if (relationship2.didLOS360Check && !relationship2.LOS360CheckResult)
								{
									flag3 = false;
								}
								else if (this.agent.movement.HasLOSAgent360(otherAgent))
								{
									flag3 = true;
									relationship.didLOS360Check = true;
									relationship.LOS360CheckResult = true;
								}
								else
								{
									relationship.didLOS360Check = true;
									relationship.LOS360CheckResult = false;
								}
								if (flag3)
								{
									flag = true;
									relationship.hasLOS = true;
									relationship.hasLOS360 = true;
									if (this.agent.haterated && !otherAgent.objectMultAgent._dead && !otherAgent.objectAgent)
									{
										this.SetRel(otherAgent, "Hateful");
										this.SetRelHate(otherAgent, 5);
										otherAgent.relationships.SetRel(this.agent, "Hateful");
										otherAgent.relationships.SetRelHate(this.agent, 5);
										this.agent.haterated = false;
									}
								}
							}
							else if (this.agent.movement.HasLOSAgent(otherAgent))
							{
								flag = true;
								relationship.hasLOS = true;
								relationship.hasLOS360 = false;
								if (this.agent.haterated && !otherAgent.objectMultAgent._dead && !otherAgent.objectAgent)
								{
									this.SetRel(otherAgent, "Hateful");
									this.SetRelHate(otherAgent, 5);
									otherAgent.relationships.SetRel(this.agent, "Hateful");
									otherAgent.relationships.SetRelHate(this.agent, 5);
									this.agent.haterated = false;
								}
								if ((relationship.relTypeCode == relStatus.Hostile || (relationship.relTypeCode == relStatus.Annoyed && this.agent.mostRecentGoalCode == goalType.Follow)) && otherAgent.curOwnerTile == this.agent.ownerID && this.agent.ownerID != 0 && otherAgent.underBox)
								{
									relationship.sawUnderBox = true;
								}
								if (otherAgent.oma._hidden)
								{
									relationship.sawBecomeHidden = true;
								}
								if (this.agent.losCheckAtIntervalsTime == 9)
								{
									this.agent.losCheckAtIntervalsList.Add(otherAgent);
								}
							}
							if (otherAgent.objectAgent)
							{
								if (otherAgent.hasObjectAgentFire)
								{
									if (relationship.relTypeCode == relStatus.Hostile)
									{
										if (otherAgent.hasWallFire)
										{
											if (this.agent.movement.HasLOSPosition360FourDirection(otherAgent.tr.position))
											{
												flag = true;
												relationship.hasLOS = true;
												relationship.hasLOS360 = false;
											}
										}
										else if (this.agent.movement.HasLOSObject(otherAgent, "Normal"))
										{
											flag = true;
											relationship.hasLOS = true;
											relationship.hasLOS360 = false;
										}
									}
								}
								else if (relationship.relTypeCode == relStatus.Hostile && (otherAgent.assignedObjectReal.blocksView || otherAgent.assignedObjectReal.objectName == "Door") && this.agent.movement.HasLOSObject(otherAgent, "Normal"))
								{
									flag = true;
									relationship.hasLOS = true;
									relationship.hasLOS360 = false;
								}
							}
							if (flag)
							{
								Vector3 lastSawPosition = relationship.lastSawPosition;
								relationship.lastSawPosition = otherAgent.curPosition;
								relationship.lastSawAngle = otherAgent.curAngle;
								if (((!this.agent.oma._rioter || this.agent.isPlayer != 0) && (!this.agent.warZoneAgent && !this.agent.zombified && (!otherAgent.oma._rioter || otherAgent.isPlayer != 0)) && !otherAgent.warZoneAgent && (!otherAgent.zombified || otherAgent.isPlayer != 0)) || otherAgent.hasGettingArrestedByAgent || otherAgent.hasGettingBitByAgent)
								{
									this.AlignmentCheck(otherAgent, relationship, false);
									this.DeadBodyCheck(otherAgent, relationship);
									bool flag4 = false;
									if (otherAgent.hasEmployer && otherAgent.employer.ownersNotHostile)
									{
										flag4 = true;
									}
									if (!otherAgent.objectMultAgent._dead && ((this.agent.oma._modProtectsProperty == 1 && ((!otherAgent.ownersNotHostile && !flag4) || this.agent.startingChunk == 0)) || (otherAgent.curTileData.prison > 0 && (!otherAgent.curTileData.panicRoom || this.agent.mostRecentGoalCode == goalType.Follow) && otherAgent.startingChunk != this.agent.startingChunk && ((!otherAgent.ownersNotHostile && !flag4) || this.agent.startingChunk == 0))))
									{
										this.ProtectOwned(otherAgent, relationship);
									}
								}
								if ((relationship.secretHate || relationship.mechHate) && (relationship.relTypeCode == relStatus.Neutral || relationship.relTypeCode == relStatus.Annoyed || relationship.relTypeCode == relStatus.Friendly || relationship.relTypeCode == relStatus.Loyal || lastSawPosition == Vector3.zero))
								{
									bool flag5 = true;
									if (this.agent.bountyHunter)
									{
										if (this.agent.bountyHunterProjectileWeapon && relationship.distance > 5.12f)
										{
											flag5 = false;
										}
										else if (!this.agent.bountyHunterProjectileWeapon && relationship.distance > 2.56f)
										{
											flag5 = false;
										}
									}
									if (this.agent.zombified)
									{
										flag5 = false;
									}
									if (flag5)
									{
										if (relationship.mechHate)
										{
											this.agent.wontFlee = true;
											this.agent.oma.mustBeGuilty = true;
										}
										relationship.secretHate = false;
										this.agent.relationships.SetRel(otherAgent, "Hateful");
										this.agent.relationships.SetRelHate(otherAgent, 5);
										if (!this.agent.oma._mustBeGuilty)
										{
											this.agent.oma.mustBeGuilty = true;
										}
										bool flag6 = false;
										if (otherAgent.statusEffects.hasTrait("RandomPeopleSecretHate") || relationship.mechHate)
										{
											this.agent.noEnforcerAlert = true;
											if (!this.agent.oma._mustBeGuilty)
											{
												this.agent.oma.mustBeGuilty = true;
											}
											flag6 = true;
										}
										for (int i = 0; i < this.gc.agentList.Count; i++)
										{
											Agent agent = this.gc.agentList[i];
											relStatus relCode = this.agent.relationships.GetRelCode(agent);
											if ((relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Submissive) && (agent.startingChunk == this.agent.startingChunk || Vector2.Distance(this.agent.tr.position, agent.tr.position) < 10.8f))
											{
												if (!agent.oma._mustBeGuilty)
												{
													agent.oma.mustBeGuilty = true;
												}
												if (flag6)
												{
													agent.noEnforcerAlert = true;
												}
											}
										}
										if (this.agent.bountyHunter && !this.gc.challenges.Contains("RocketLaunchers"))
										{
											this.agent.inventory.ChooseWeapon();
										}
									}
								}
							}
						}
					}
				}
				else
				{
					relationship.distance = 30f;
				}
			}
			if ((this.agent.ModProtectsProperty2Check(otherAgent) || (this.agent.gangLeader && !this.agent.isMayor && !this.agent.hasMugged && !otherAgent.enforcer) || this.agent.copBot || (this.agent.guardingMayor && otherAgent.distanceFromMayor < 3f && otherAgent.hasLosMayor)) && !otherAgent.objectMultAgent._dead && (!otherAgent.invisible || (otherAgent.oma._hidden && relationship.sawBecomeHidden)) && !otherAgent.ghost && !this.agent.angryAtMayor)
			{
				if (flag || this.agent.brain.Goals[0].goalCode == goalType.Follow || (this.agent.answeringDoor && flag))
				{
					this.ProtectOwnedLight(otherAgent, relationship);
				}
			}
			else if (this.agent.oma._modProtectsProperty == 0 && !otherAgent.objectMultAgent._dead && (!otherAgent.invisible || (otherAgent.oma._hidden && relationship.sawBecomeHidden)) && !otherAgent.ghost && relationship.relTypeCode == relStatus.Annoyed && relationship.relStrikes > 1 && !this.agent.isMayor && !this.agent.guardingMayor && !this.agent.angryAtMayor)
			{
				if (flag || this.agent.brain.Goals[0].goalCode == goalType.Follow || (this.agent.answeringDoor && flag))
				{
					this.ProtectOwnedLight(otherAgent, relationship);
				}
			}
			else if (this.agent.justWarnedID == otherAgent.agentID)
			{
				if (this.agent.talkText != null)
				{
					if (this.agent.gangLeader)
					{
						if (this.agent.talkText.myText.text == this.gc.nameDB.GetName(this.agent.agentName + "_Mug", "Dialogue") || this.agent.talkText.myText.text == this.gc.nameDB.GetName("NA_Mug", "Dialogue"))
						{
							this.agent.Say("");
						}
					}
					else if (this.agent.copBot)
					{
						if (this.agent.talkText.myText.text == this.gc.nameDB.GetName("CopBot_Mug", "Dialogue"))
						{
							this.agent.Say("");
						}
					}
					else if (this.agent.talkText.myText.text == this.gc.nameDB.GetName(this.agent.agentName + "_AnnoyedGetOut", "Dialogue") || this.agent.talkText.myText.text == this.gc.nameDB.GetName("NA_AnnoyedGetOut", "Dialogue"))
					{
						this.agent.Say("");
					}
				}
				this.agent.justWarnedID = -1;
			}
			if (!flag)
			{
				relationship.hasLOS = false;
				relationship.hasLOS360 = false;
			}
		}
	}

	public void PotentialAlignmentCheck(relStatus myRel)
	{
		bool flag = false;
		Agent agent = this.agent;
		if (myRel != relStatus.Hostile && myRel != relStatus.Aligned)
		{
			flag = true;
		}
		if (flag)
		{
			List<Agent> agentList = this.gc.agentList;
			for (int i = 0; i < agentList.Count; i++)
			{
				Agent agent2 = agentList[i];
				if ((agent2.brain.active || agent2.isPlayer > 0) && agent.agentID != agent2.agentID && !agent2.objectMultAgent._dead && !agent2.ghost && agent.prisoner == agent2.prisoner && Vector2.Distance(agent.curPosition, agent2.curPosition) < agent2.LOSRange / agent.hardToSeeFromDistance)
				{
					relStatus relCode = agent.relationships.GetRelCode(agent2);
					if (relCode == relStatus.Aligned || relCode == relStatus.Loyal)
					{
						try
						{
							agent2.relationships.AlignmentCheck(agent);
						}
						catch
						{
						}
					}
				}
			}
		}
	}

	public void AlignmentCheck(Agent otherAgent)
	{
		Relationship relationship = this.RelList2[otherAgent.agentID];
		relationship.didLOS360Check = false;
		relationship.LOS360CheckResult = false;
		this.AlignmentCheck(otherAgent, relationship, false);
	}

	public void AlignmentCheck(Agent otherAgent, Relationship myRelationship, bool needsLOSCheck)
	{
		if ((otherAgent.mostRecentGoalCode == goalType.Battle || otherAgent.mostRecentGoalCode == goalType.Flee || otherAgent.isPlayer != 0 || otherAgent.oma.mindControlled || (otherAgent.objectMultAgent._dead && otherAgent.deadTime < 8f) || otherAgent.oma._frozen || otherAgent.hasGettingArrestedByAgent || otherAgent.hasGettingBitByAgent) && this.agent != otherAgent && (!otherAgent.objectMultAgent._dead || (otherAgent.objectMultAgent._dead && !otherAgent.bodyVanished && otherAgent.deadTime < 8f)))
		{
			relStatus relTypeCode = myRelationship.relTypeCode;
			if (relTypeCode == relStatus.Aligned || relTypeCode == relStatus.Loyal || (relTypeCode == relStatus.Submissive && otherAgent.isPlayer != 0 && this.agent.enslavedByPlayer))
			{
				bool flag = true;
				if (needsLOSCheck)
				{
					flag = false;
					Relationship relationship = otherAgent.relationships.RelList2[this.agent.agentID];
					if ((!relationship.didLOS360Check || !relationship.LOS360CheckResult) && (!relationship.didLOS360Check || relationship.LOS360CheckResult))
					{
						if (this.agent.movement.HasLOSObject360(otherAgent))
						{
							flag = true;
							myRelationship.didLOS360Check = true;
							myRelationship.LOS360CheckResult = true;
						}
						else
						{
							myRelationship.didLOS360Check = true;
							myRelationship.LOS360CheckResult = false;
						}
					}
				}
				if (flag)
				{
					List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
					List<int> activeBrainAgentListIDs = this.gc.activeBrainAgentListIDs;
					for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
					{
						if (this.gc.activeBrainAgentListIDs[i] != this.agent.agentID && Vector2.Distance(this.agent.curPosition, activeBrainAgentList[i].curPosition) <= this.agent.LOSRange / activeBrainAgentList[i].hardToSeeFromDistance)
						{
							Agent agent = activeBrainAgentList[i];
							bool flag2 = true;
							if (agent.objectAgent)
							{
								if (agent.hasObjectAgentFire)
								{
									flag2 = false;
								}
								else if (agent.assignedObjectReal.ora.onFire)
								{
									flag2 = false;
								}
							}
							if (otherAgent.isPlayer != 0 && agent.isPlayer != 0)
							{
								flag2 = false;
							}
							if (flag2)
							{
								Relationship relationship2 = this.RelList2[agent.agentID];
								relStatus relTypeCode2 = relationship2.relTypeCode;
								if (relTypeCode2 != relStatus.Hostile && this.agent != agent && otherAgent != agent && (this.agent.slaveOwners.Count <= 0 || this.agent.rescueForQuest == null))
								{
									relStatus relStatus = agent.relationships.RelList2[otherAgent.agentID].relTypeCode;
									if (agent.isPlayer != 0 && !agent.enraged && relStatus == relStatus.Hostile)
									{
										relStatus = relStatus.Neutral;
									}
									relStatus relTypeCode3 = otherAgent.relationships.RelList2[agent.agentID].relTypeCode;
									if ((relTypeCode3 == relStatus.Hostile || relStatus == relStatus.Hostile || (relTypeCode3 == relStatus.Submissive && otherAgent.enslavedByPlayer)) && relationship2.distance <= this.agent.LOSRange / agent.hardToSeeFromDistance && this.agent.movement.InVisionBoundsAgent(agent) && (!agent.invisible || relationship2.sawBecomeHidden) && !agent.ghost && (otherAgent.challengedToFightAgentID != agent.UID || otherAgent.challengedToFight != 2) && (agent.challengedToFightAgentID != otherAgent.UID || agent.challengedToFight != 2) && (!(this.agent.challengedToFightAgent == agent.employer) || this.agent.challengedToFight != 2) && agent.deadTime < 8f && !agent.oma.bodyGuarded && ((relTypeCode2 != relStatus.Aligned && relTypeCode2 != relStatus.Loyal && relTypeCode2 != relStatus.Submissive) || !otherAgent.oma.bodyGuarded || agent.isPlayer == 0) && (relTypeCode != relStatus.Loyal || (!agent.aboveTheLaw && !agent.upperCrusty) || !this.agent.enforcer) && (relTypeCode2 != relStatus.Submissive || agent.isPlayer != 0) && (!this.agent.enforcer || otherAgent.statusEffects.IsInnocent(this.agent) || otherAgent.isMayor) && this.agent.movement.HasLOSObject360(agent))
									{
										this.SetRelHate(agent, 5);
									}
								}
							}
						}
					}
					return;
				}
			}
			else if (relTypeCode == relStatus.Hostile)
			{
				bool flag3 = true;
				if (needsLOSCheck)
				{
					flag3 = false;
					Relationship relationship3 = otherAgent.relationships.RelList2[this.agent.agentID];
					if ((!relationship3.didLOS360Check || !relationship3.LOS360CheckResult) && (!relationship3.didLOS360Check || relationship3.LOS360CheckResult))
					{
						if (this.agent.movement.HasLOSObject360(otherAgent))
						{
							flag3 = true;
							myRelationship.didLOS360Check = true;
							myRelationship.LOS360CheckResult = true;
						}
						else
						{
							myRelationship.didLOS360Check = true;
							myRelationship.LOS360CheckResult = false;
						}
					}
				}
				if (flag3)
				{
					List<Agent> activeBrainAgentList2 = this.gc.activeBrainAgentList;
					List<int> activeBrainAgentListIDs2 = this.gc.activeBrainAgentListIDs;
					for (int j = 0; j < activeBrainAgentList2.Count; j++)
					{
						if (activeBrainAgentListIDs2[j] != this.agent.agentID && Vector2.Distance(this.agent.curPosition, activeBrainAgentList2[j].curPosition) <= this.agent.LOSRange / activeBrainAgentList2[j].hardToSeeFromDistance)
						{
							Agent agent2 = activeBrainAgentList2[j];
							Relationship relationship4 = this.RelList2[agent2.agentID];
							relStatus relTypeCode4 = relationship4.relTypeCode;
							if (relTypeCode4 != relStatus.Hostile && this.agent != agent2 && otherAgent != agent2 && (agent2.slaveOwners.Count <= 0 || agent2.rescueForQuest == null) && (otherAgent.isPlayer == 0 || agent2.isPlayer == 0))
							{
								Relationship relationship5 = agent2.relationships.RelList2[otherAgent.agentID];
								relStatus relStatus2 = relationship5.relTypeCode;
								if (agent2.isPlayer != 0 && !agent2.enraged && relStatus2 == relStatus.Hostile)
								{
									relStatus2 = relStatus.Neutral;
								}
								Relationship relationship6 = otherAgent.relationships.RelList2[agent2.agentID];
								relStatus relTypeCode5 = relationship6.relTypeCode;
								if (((relTypeCode5 == relStatus.Aligned && relStatus2 != relStatus.Submissive && !relationship6.randomPeopleAligned && (agent2.employer == otherAgent || otherAgent.employer == agent2 || (otherAgent.isPlayer == 0 && agent2.isPlayer == 0) || otherAgent.mindControlAgent == agent2)) || (relStatus2 == relStatus.Aligned && !relationship5.randomPeopleAligned) || (relTypeCode5 == relStatus.Loyal && relStatus2 != relStatus.Submissive && (agent2.employer == otherAgent || otherAgent.employer == agent2 || (otherAgent.isPlayer == 0 && agent2.isPlayer == 0) || otherAgent.mindControlAgent == agent2))) && relationship4.distance <= this.agent.LOSRange / agent2.hardToSeeFromDistance && this.agent.movement.InVisionBoundsAgent(agent2) && (!agent2.invisible || relationship4.sawBecomeHidden) && !agent2.ghost && (otherAgent.challengedToFightAgentID != agent2.UID || otherAgent.challengedToFight != 2) && (agent2.challengedToFightAgentID != otherAgent.UID || agent2.challengedToFight != 2) && (!(this.agent.challengedToFightAgent == agent2.employer) || this.agent.challengedToFight != 2) && ((this.agent.rescueForQuest == null && this.agent.questGiverQuest == null) || agent2.isPlayer == 0) && ((relTypeCode4 != relStatus.Aligned && relTypeCode4 != relStatus.Loyal && relTypeCode4 != relStatus.Submissive) || !otherAgent.oma.bodyGuarded || agent2.isPlayer == 0) && agent2.deadTime < 8f && this.agent.movement.HasLOSObject360(agent2))
								{
									this.SetRelHate(agent2, 5);
								}
							}
						}
					}
				}
			}
		}
	}

	public void DeadBodyCheck(Agent otherAgent, Relationship myRelationship)
	{
		if (this.agent != otherAgent && otherAgent.objectMultAgent._dead && !otherAgent.bodyVanished && !otherAgent.sleepKnockedOut && !otherAgent.hasSecretKiller)
		{
			if (myRelationship == null)
			{
				myRelationship = this.RelList2[otherAgent.agentID];
				myRelationship.didLOS360Check = false;
				myRelationship.LOS360CheckResult = false;
			}
			if (myRelationship.relTypeCode == relStatus.Aligned && !myRelationship.didDeadBodySearch && otherAgent.killedByAgent != null && this.agent != otherAgent.killedByAgent)
			{
				if ((otherAgent.challengedToFightAgentID == otherAgent.killedByAgent.UID && otherAgent.challengedToFight == 2) || (otherAgent.killedByAgent.challengedToFightAgentID == otherAgent.UID && otherAgent.killedByAgent.challengedToFight == 2))
				{
					return;
				}
				Relationship relationship = this.RelList2[otherAgent.killedByAgent.agentID];
				if (relationship != null && relationship.relTypeCode != relStatus.Aligned && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) < 7.4f)
				{
					myRelationship.didDeadBodySearch = true;
					this.gc.spawnerMain.SpawnNoise(otherAgent.curPosition, 3f, null, null, otherAgent.killedByAgent, false, this.agent);
					List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
					for (int i = 0; i < activeBrainAgentList.Count; i++)
					{
						Agent agent = activeBrainAgentList[i];
						if (agent != this.agent && agent != otherAgent && Vector2.Distance(agent.curPosition, this.agent.curPosition) < 7.4f)
						{
							Relationship relationship2 = agent.relationships.RelList2[this.agent.agentID];
							Relationship relationship3 = agent.relationships.RelList2[otherAgent.agentID];
							if (relationship2 == null || relationship3 == null)
							{
								string[] array = new string[10];
								int num = 0;
								Agent agent2 = agent;
								array[num] = ((agent2 != null) ? agent2.ToString() : null);
								array[1] = " - ";
								int num2 = 2;
								Relationship relationship4 = relationship2;
								array[num2] = ((relationship4 != null) ? relationship4.ToString() : null);
								array[3] = "(";
								int num3 = 4;
								Agent agent3 = this.agent;
								array[num3] = ((agent3 != null) ? agent3.ToString() : null);
								array[5] = ") - ";
								int num4 = 6;
								Relationship relationship5 = relationship3;
								array[num4] = ((relationship5 != null) ? relationship5.ToString() : null);
								array[7] = "(";
								array[8] = ((otherAgent != null) ? otherAgent.ToString() : null);
								array[9] = ")";
								Debug.LogError(string.Concat(array));
							}
							else if (relationship2.relTypeCode == relStatus.Aligned && relationship3.relTypeCode == relStatus.Aligned && !relationship3.didDeadBodySearch)
							{
								this.gc.spawnerMain.SpawnNoise(otherAgent.curPosition, 3f, null, null, otherAgent.killedByAgent, false, agent);
							}
						}
					}
					if (otherAgent.deadTime < 8f)
					{
						this.gc.OwnCheck(otherAgent.killedByAgent, otherAgent.gameObject, "Agent", 0);
						return;
					}
					this.gc.OwnCheck(this.gc.dummyAgent, otherAgent.gameObject, "Agent", 0);
				}
			}
		}
	}

	public bool HurtFriendCheck(Agent hurtAgent, bool moreSpecific)
	{
		bool flag = false;
		if (!this.agent.ghost && !this.agent.invisible && (this.agent.challengedToFightAgentID != hurtAgent.UID || this.agent.challengedToFight != 2) && (hurtAgent.challengedToFightAgentID != this.agent.UID || hurtAgent.challengedToFight != 2))
		{
			List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
			for (int i = 0; i < activeBrainAgentList.Count; i++)
			{
				Agent agent = activeBrainAgentList[i];
				if (agent != this.agent && agent != hurtAgent && agent.relationships.GetRelCode(hurtAgent) == relStatus.Aligned)
				{
					Relationship relationship = agent.relationships.GetRelationship(this.agent);
					if (moreSpecific)
					{
						if (relationship.relTypeCode != relStatus.Aligned && relationship.relTypeCode != relStatus.Submissive && ((agent.movement.HasLOSAgent360(hurtAgent) && Vector2.Distance(agent.curPosition, hurtAgent.curPosition) <= agent.LOSRange / hurtAgent.hardToSeeFromDistance) || (agent.movement.HasLOSAgent360(this.agent) && Vector2.Distance(agent.curPosition, this.agent.curPosition) <= agent.LOSRange / this.agent.hardToSeeFromDistance)))
						{
							if (this.agent.isPlayer != 0)
							{
								string[] array = new string[6];
								array[0] = "HurtFriendCheck1_1: ";
								int num = 1;
								Agent agent2 = agent;
								array[num] = ((agent2 != null) ? agent2.ToString() : null);
								array[2] = " - ";
								array[3] = ((hurtAgent != null) ? hurtAgent.ToString() : null);
								array[4] = " - ";
								int num2 = 5;
								Agent agent3 = this.agent;
								array[num2] = ((agent3 != null) ? agent3.ToString() : null);
								Debug.Log(string.Concat(array));
							}
							agent.relationships.SetRel(this.agent, "Hateful");
							agent.relationships.SetRelHate(this.agent, 5);
							hurtAgent.relationships.SetRel(this.agent, "Hateful");
							hurtAgent.relationships.SetRelHate(this.agent, 5);
							flag = true;
						}
					}
					else if (relationship.relTypeCode != relStatus.Aligned && relationship.relTypeCode != relStatus.Submissive && relationship.hasLOS)
					{
						if (this.agent.isPlayer != 0)
						{
							string[] array2 = new string[6];
							array2[0] = "HurtFriendCheck1_2: ";
							int num3 = 1;
							Agent agent4 = agent;
							array2[num3] = ((agent4 != null) ? agent4.ToString() : null);
							array2[2] = " - ";
							array2[3] = ((hurtAgent != null) ? hurtAgent.ToString() : null);
							array2[4] = " - ";
							int num4 = 5;
							Agent agent5 = this.agent;
							array2[num4] = ((agent5 != null) ? agent5.ToString() : null);
							Debug.Log(string.Concat(array2));
						}
						agent.relationships.SetRel(this.agent, "Hateful");
						agent.relationships.SetRelHate(this.agent, 5);
						hurtAgent.relationships.SetRel(this.agent, "Hateful");
						hurtAgent.relationships.SetRelHate(this.agent, 5);
						flag = true;
					}
				}
			}
		}
		return flag;
	}

	public void HurtFriendCheck2(Agent battlingAgent)
	{
		List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
		if (!battlingAgent.ghost && !battlingAgent.invisible && !battlingAgent.oma.bodyGuarded && (battlingAgent.challengedToFightAgentID != this.agent.UID || battlingAgent.challengedToFight != 2) && (this.agent.challengedToFightAgentID != battlingAgent.UID || this.agent.challengedToFight != 2))
		{
			for (int i = 0; i < activeBrainAgentList.Count; i++)
			{
				Agent agent = activeBrainAgentList[i];
				if (!agent.agentActive || agent.mostRecentGoalCode == goalType.NoiseReact)
				{
					relStatus relCode = agent.relationships.GetRelCode(this.agent);
					relStatus relCode2 = agent.relationships.GetRelCode(battlingAgent);
					if (((relCode == relStatus.Aligned && relCode2 != relStatus.Aligned) || (relCode == relStatus.Loyal && relCode2 != relStatus.Aligned && relCode2 != relStatus.Loyal)) && (relCode != relStatus.Aligned || relCode2 != relStatus.Submissive || battlingAgent.isPlayer != 0) && Vector2.Distance(agent.curPosition, battlingAgent.curPosition) <= agent.LOSRange / battlingAgent.hardToSeeFromDistance && agent.movement.HasLOSObject360(battlingAgent) && agent.agentID != battlingAgent.agentID)
					{
						if (battlingAgent.isPlayer != 0)
						{
							string[] array = new string[6];
							array[0] = "HurtFriendCheck2: ";
							int num = 1;
							Agent agent2 = this.agent;
							array[num] = ((agent2 != null) ? agent2.ToString() : null);
							array[2] = " - ";
							int num2 = 3;
							Agent agent3 = agent;
							array[num2] = ((agent3 != null) ? agent3.ToString() : null);
							array[4] = " - ";
							array[5] = ((battlingAgent != null) ? battlingAgent.ToString() : null);
							Debug.Log(string.Concat(array));
						}
						agent.relationships.SetRel(battlingAgent, "Hateful");
						agent.relationships.SetRelHate(battlingAgent, 5);
						agent.movement.RotateToPosition(battlingAgent.curPosLateUpdate);
					}
				}
			}
		}
	}

	public float AssessBattle(Agent otherAgent, int teamSize, int otherTeamSize, float dist, float relHate, Relationship rel)
	{
		float num = this.agent.health * 2f;
		if (dist == 0f)
		{
			dist = 1f;
		}
		return (float)teamSize * relHate * num * (float)(1 + this.agent.modToughness * 4) / (dist * 100f / 40f * (float)otherTeamSize);
	}

	public float AssessFlee(Agent otherAgent, int teamSize, int otherTeamSize, float dist, float relHate, Relationship rel)
	{
		float num = Mathf.Clamp(this.agent.healthMax - this.agent.health, 1f, 1000f);
		float num2 = 1f;
		if (rel.sawProjectileWeapon && this.agent.inventory.equippedWeapon.itemType != "WeaponProjectile")
		{
			num2 = 0.5f;
		}
		float num3 = 1f;
		if (otherAgent.scary)
		{
			num3 = 2.5f;
		}
		else if (otherAgent.scary2)
		{
			num3 = 4f;
		}
		if (dist == 0f)
		{
			dist = 1f;
		}
		return num3 * (float)otherTeamSize * relHate * num * (float)(1 - this.agent.modToughness / 4) / (dist * 100f / 40f * (float)teamSize * num2);
	}

	public int GetTeamSize(bool inBattle)
	{
		if (this.timeSinceLastTeamSizeCheck <= 0f || !inBattle)
		{
			this.timeSinceLastTeamSizeCheck = 0.4f;
			int num = 1;
			int num2 = 1;
			for (int i = 0; i < this.alignedLoyalList.Count; i++)
			{
				Agent agent = this.alignedLoyalList[i];
				if (agent.brain.Goals.Count > 0)
				{
					bool flag = agent.objectMultAgent._dead;
					if (!this.gc.serverPlayer)
					{
						flag = agent.dead;
					}
					if ((agent.brain.active || agent.isPlayer > 0) && this.agent.agentID != agent.agentID && !flag && !agent.ghost && !agent.objectAgent && (!inBattle || agent.mostRecentGoalCode == goalType.Battle || agent.oma.bodyGuarded || agent.isPlayer > 0) && this.agent.prisoner == agent.prisoner && this.agent.curPosX > agent.curPosX - 10f && this.agent.curPosX < agent.curPosX + 10f && this.agent.curPosY > agent.curPosY - 10f && this.agent.curPosY < agent.curPosY + 10f)
					{
						if (agent.isPlayer != 0)
						{
							num2++;
							if (num2 <= 2)
							{
								num++;
							}
						}
						else
						{
							num++;
						}
					}
				}
			}
			this.curTeamSize = num;
			return num;
		}
		return this.curTeamSize;
	}

	public int FindThreat(Agent otherAgent, bool doingCalculation)
	{
		float num = 0f;
		float num2 = 1f;
		int num3 = this.GetTeamSize(false);
		int num4 = otherAgent.relationships.GetTeamSize(false);
		if (!this.gc.serverPlayer)
		{
			num3 = this.agent.clientTeamSize;
			num4 = this.agent.clientOtherTeamSize;
		}
		float num5 = 1.5f;
		float num6 = 1.5f;
		if (otherAgent.statusEffects.hasTrait("Mugger"))
		{
			num6 = 3.5f;
		}
		if (otherAgent.statusEffects.hasTrait("Mugger2") || (otherAgent.agentName == "Mafia" && otherAgent.oma.superSpecialAbility))
		{
			num6 = 5.5f;
		}
		num2 += (float)num3 * num5;
		num += (float)num4 * num6;
		if (this.agent.inventory.equippedWeapon != null && !this.agent.inventory.equippedWeapon.Categories.Contains("NotRealWeapon"))
		{
			float num7 = (float)this.agent.inventory.equippedWeapon.itemValue / 100f;
			num2 += Mathf.Clamp(num7, 0f, 1.5f);
		}
		if (otherAgent.inventory.equippedWeapon != null && !otherAgent.inventory.equippedWeapon.Categories.Contains("NotRealWeapon"))
		{
			float num8 = (float)otherAgent.inventory.equippedWeapon.itemValue / 100f;
			num += Mathf.Clamp(num8, 0f, 1.5f);
		}
		float num9 = num + num2;
		int num10 = (int)(num / num9 * 100f);
		return otherAgent.DetermineLuck(num10, "FindThreat", doingCalculation);
	}

	public int FindAskPercentage(Agent otherAgent, bool doingCalculation)
	{
		float num = 0f;
		switch (this.GetRelCode(otherAgent))
		{
		case relStatus.Aligned:
			num = 100f;
			break;
		case relStatus.Loyal:
			num = 70f;
			break;
		case relStatus.Friendly:
			num = 50f;
			break;
		case relStatus.Submissive:
			if (this.agent.slaveOwners.Count > 0)
			{
				num = 0f;
			}
			else
			{
				num = 100f;
			}
			break;
		}
		int num2 = (int)num;
		return otherAgent.DetermineLuck(num2, "FindAskPercentage", doingCalculation);
	}

	public int FindAskMayorHatPercentage(Agent otherAgent, bool doingCalculation)
	{
		float num = 0f;
		switch (this.GetRelCode(otherAgent))
		{
		case relStatus.Aligned:
			num = 30f;
			break;
		case relStatus.Loyal:
			num = 20f;
			break;
		case relStatus.Friendly:
			num = 10f;
			break;
		case relStatus.Submissive:
			num = 100f;
			break;
		}
		int num2 = (int)num;
		return otherAgent.DetermineLuck(num2, "FindAskMayorHatPercentage", doingCalculation);
	}

	public void ProtectOwned(Agent otherAgent, Relationship myRelationship)
	{
		relStatus relTypeCode = myRelationship.relTypeCode;
		TileData curTileData = otherAgent.curTileData;
		if (relTypeCode != relStatus.Aligned && relTypeCode != relStatus.Loyal && relTypeCode != relStatus.Friendly && relTypeCode != relStatus.Submissive && relTypeCode != relStatus.Hostile && (((curTileData.owner == this.agent.ownerID || (this.agent.ownerID == 99 && curTileData.owner != 0)) && (curTileData.wallMaterial != wallMaterialType.Glass || curTileData.destroyedWall) && curTileData.chunkID == this.agent.startingChunk) || this.gc.levelShape == 2 || (this.agent.enforcer && !this.gc.tileInfo.IsIndoors(otherAgent.curPosition) && this.gc.policeLockdown)) && !otherAgent.objectAgent && (!otherAgent.enforcer || otherAgent.isPlayer != 0 || otherAgent.hasEmployer) && (!otherAgent.firefighter || otherAgent.isPlayer != 0 || otherAgent.hasEmployer) && (!otherAgent.fightsFires || this.agent.fireChunkTime <= 0f || otherAgent.hasEmployer) && ((!otherAgent.copsDontCare && !otherAgent.aboveTheLaw) || !this.agent.enforcer || this.agent.startingChunk != 0 || !this.gc.policeLockdown) && !otherAgent.mechEmpty && !otherAgent.inventory.HasItem("PropertyDeed") && curTileData.wallSide == wallSideType.None)
		{
			this.SetRelHate(otherAgent, 5);
		}
	}

	public void ProtectOwnedLight(Agent otherAgent, Relationship myRelationship)
	{
		relStatus relTypeCode = myRelationship.relTypeCode;
		TileData curTileData = otherAgent.curTileData;
		bool flag = false;
		if (this.agent.gangLeader && this.agent.doingMugging != -1 && otherAgent.agentID != this.agent.doingMugging)
		{
			return;
		}
		if (this.agent.copBot)
		{
			if (this.agent.doingMugging == -1 && otherAgent.copBotAccosting == -1)
			{
				if (!this.agent.agentSecurityBeams.CheckAccost(otherAgent))
				{
					return;
				}
			}
			else if (otherAgent.copBotAccosting != this.agent.agentID)
			{
				return;
			}
			if (otherAgent.copsDontCare && otherAgent.copBotAccosting == this.agent.agentID)
			{
				otherAgent.copBotAccosting = -1;
				this.agent.objectMult.SetCopBotAccostingOff();
				this.agent.doingMugging = -1;
				return;
			}
		}
		if ((relTypeCode == relStatus.Neutral || (relTypeCode == relStatus.Annoyed && !this.agent.hasMugged) || (relTypeCode == relStatus.Friendly && this.agent.copBot)) && ((this.agent.ownerID != 0 && (((curTileData.owner == this.agent.ownerID || (this.agent.ownerID == 99 && curTileData.owner != 0)) && (curTileData.wallMaterial != wallMaterialType.Glass || curTileData.destroyedWall) && curTileData.chunkID == this.agent.startingChunk) || this.gc.levelShape == 2)) || (this.agent.gangLeader && otherAgent.isPlayer != 0 && (curTileData.owner == 0 || otherAgent.gangMugging == this.agent.gang)) || this.agent.copBot || (this.agent.guardingMayor && this.agent.oma._modProtectsProperty == 0)) && !this.agent.hasEmployer && !otherAgent.objectAgent && (!otherAgent.enforcer || otherAgent.isPlayer != 0) && (!otherAgent.firefighter || otherAgent.isPlayer != 0) && (!otherAgent.fightsFires || this.agent.fireChunkTime <= 0f) && !otherAgent.mechEmpty && !this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, otherAgent.curTileData) && (this.agent.brain.Goals[0].goalCode == goalType.Follow || myRelationship.distance > 0f) && ((!this.agent.gangLeader && !this.agent.copBot) || Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) <= this.agent.LOSRange / otherAgent.hardToSeeFromDistance))
		{
			bool flag2 = true;
			bool flag3 = false;
			bool flag4 = false;
			if (this.agent.guardingMayor && otherAgent.inventory.equippedArmor != null && otherAgent.inventory.equippedArmor.invItemName == "MayorBadge")
			{
				flag4 = true;
			}
			if (((!otherAgent.inventory.HasItem("PropertyDeed") && !this.agent.gangLeader && !this.agent.copBot && !this.agent.guardingMayor) || this.agent.gangLeader || this.agent.copBot || (this.agent.guardingMayor && !flag4)) && (!this.agent.gangLeader || !otherAgent.statusEffects.hasTrait("CantSpeakEnglish")) && (!this.agent.gangLeader || !otherAgent.inCombatRecently) && (!this.agent.gangLeader || !otherAgent.hasProtector))
			{
				if (!this.agent.gangLeader && !this.agent.copBot && !this.agent.guardingMayor)
				{
					if (relTypeCode != relStatus.Annoyed)
					{
						this.SetRel(otherAgent, "Annoyed");
					}
					if (myRelationship.relStrikes != 2)
					{
						myRelationship.relStrikes = 2;
					}
					this.gc.spawnerMain.SpawnDanger(this.agent, "Targeted", "AnnoyedAgent", otherAgent);
				}
				else if (this.agent.gangLeader)
				{
					if (!this.agent.guardingMayor)
					{
						for (int i = 0; i < this.gc.playerAgentList.Count; i++)
						{
							this.gc.playerAgentList[i].gangMugging = this.agent.gang;
						}
						for (int j = 0; j < this.agent.gangMembers.Count; j++)
						{
							Agent agent = this.agent.gangMembers[j];
							if (!agent.hasEmployer)
							{
								agent.objectMult.SetGangMugging();
								if (agent.gang == this.agent.gang)
								{
									if (agent.agentID != this.agent.agentID)
									{
										agent.SetFollowing(this.agent);
									}
									if (agent.someoneInteracting)
									{
										flag2 = false;
										flag3 = true;
									}
									if (!agent.oma.mustBeGuilty)
									{
										agent.oma.mustBeGuilty = true;
									}
								}
							}
						}
					}
				}
				else if (this.agent.copBot)
				{
					this.agent.objectMult.SetCopBotAccosting();
				}
				if (flag2)
				{
					if (myRelationship.annoyedCountdown > 0f)
					{
						myRelationship.annoyedCountdown -= 0.1f;
					}
					if (this.agent.listeningToAgentsJoke == null && this.agent.mostRecentGoalCode != goalType.DoNothing)
					{
						if (this.agent.gangLeader)
						{
							if (!this.agent.SomeoneSaying("Mug") && myRelationship.annoyedCountdown > 0f && this.agent.challengedToFight == 0)
							{
								this.agent.SayDialogue("Mug");
							}
						}
						else if (this.agent.copBot)
						{
							if (myRelationship.annoyedCountdown > 0f && this.agent.challengedToFight == 0)
							{
								string text = this.agent.oma.convertIntToSecurityType(this.agent.oma.securityType);
								if (text == "Normal")
								{
									this.agent.SayDialogue("Mug");
								}
								else if (text == "ID")
								{
									this.agent.SayDialogue("MugID");
								}
								else if (text == "Weapons")
								{
									this.agent.SayDialogue("MugWeapons");
								}
							}
						}
						else if (this.agent.guardingMayor && this.agent.oma._modProtectsProperty == 0)
						{
							if (!this.agent.SomeoneSaying("MugMayor") && myRelationship.annoyedCountdown > 0f)
							{
								this.agent.SayDialogue("MugMayor");
							}
						}
						else if (!this.agent.SomeoneSaying("AnnoyedGetOut"))
						{
							this.agent.SayDialogue("AnnoyedGetOut");
						}
					}
				}
				this.agent.cantSleep = true;
				if (this.protectOwnedNoiseNum == 0)
				{
					this.gc.spawnerMain.SpawnNoise(otherAgent.curPosLateUpdate, 1f, null, "Trespassing", otherAgent);
					this.protectOwnedNoiseNum++;
				}
				else
				{
					this.protectOwnedNoiseNum++;
					if (this.protectOwnedNoiseNum == 4)
					{
						this.protectOwnedNoiseNum = 0;
					}
				}
				if (myRelationship.distance < this.agent.canWarnBestDist)
				{
					this.agent.canWarnBestDist = myRelationship.distance;
					this.agent.canWarn = otherAgent;
					if (this.agent.gangLeader)
					{
						this.agent.doingMugging = otherAgent.agentID;
					}
					else if (this.agent.copBot)
					{
						this.agent.doingMugging = otherAgent.agentID;
						this.agent.agentSecurityBeams.DoAccost(otherAgent);
					}
					this.agent.justWarnedID = otherAgent.agentID;
					if (myRelationship.annoyedCountdown <= 0f && this.agent.listeningToAgentsJoke == null)
					{
						bool flag5 = true;
						if (this.agent.gangLeader)
						{
							if (this.EnforcerCheck() != null)
							{
								flag5 = false;
								if (myRelationship.annoyedCountdown != -5f)
								{
									this.agent.SayDialogue("CopsNearby");
									myRelationship.annoyedCountdown = -5f;
								}
							}
							if (flag3)
							{
								flag5 = false;
							}
						}
						else if (this.agent.copBot && this.agent.someoneInteracting)
						{
							flag5 = false;
						}
						if (flag5)
						{
							this.agent.Say("");
							this.SetRelHate(otherAgent, 5);
							if (this.agent.gangLeader)
							{
								for (int k = 0; k < this.agent.gangMembers.Count; k++)
								{
									if (this.agent.gangMembers[k] != this.agent)
									{
										this.agent.gangMembers[k].relationships.SetRelHate(otherAgent, 5);
									}
									this.agent.gangMembers[k].hasMugged = true;
								}
								for (int l = 0; l < this.agent.gc.playerAgentList.Count; l++)
								{
									this.agent.gc.playerAgentList[l].gangMugging = 0;
								}
								this.agent.objectMult.SetGangMuggingOff();
								this.agent.doingMugging = -1;
								if (myRelationship.hasLOS360)
								{
									this.agent.SetJustHitByAgent(otherAgent);
								}
							}
							else if (this.agent.copBot)
							{
								otherAgent.copBotAccosting = -1;
								myRelationship.annoyedCountdown = 10f;
								this.agent.objectMult.SetCopBotAccostingOff();
								this.agent.doingMugging = -1;
							}
							else
							{
								this.agent.SetJustHitByAgent(otherAgent);
							}
						}
					}
				}
			}
			else
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag && this.agent.justWarnedID == otherAgent.agentID)
		{
			if (this.agent.talkText != null)
			{
				if (this.agent.gangLeader)
				{
					if (this.agent.talkText.myText.text == this.gc.nameDB.GetName(this.agent.agentName + "_Mug", "Dialogue") || this.agent.talkText.myText.text == this.gc.nameDB.GetName("NA_Mug", "Dialogue"))
					{
						this.agent.Say("");
					}
				}
				else if (this.agent.copBot)
				{
					if (this.agent.talkText.myText.text == this.gc.nameDB.GetName("CopBot_Mug", "Dialogue"))
					{
						this.agent.Say("");
					}
				}
				else if (this.agent.guardingMayor)
				{
					if (this.agent.talkText.myText.text == this.gc.nameDB.GetName("NA_MugMayor", "Dialogue"))
					{
						this.agent.Say("");
					}
				}
				else if (this.agent.talkText.myText.text == this.gc.nameDB.GetName(this.agent.agentName + "_AnnoyedGetOut", "Dialogue") || this.agent.talkText.myText.text == this.gc.nameDB.GetName("NA_AnnoyedGetOut", "Dialogue"))
				{
					this.agent.Say("");
				}
			}
			this.agent.justWarnedID = -1;
		}
	}

	public void StopMugging()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.copBotAccosting == this.agent.agentID)
			{
				agent.copBotAccosting = -1;
				this.GetRelationship(agent).annoyedCountdown = 10f;
				this.agent.objectMult.SetCopBotAccostingOff();
				this.agent.doingMugging = -1;
			}
		}
	}

	public void OwnCheckPosition(Agent otherAgent, Vector2 myPosition, int myOwner, int myStartingChunk, int strikes)
	{
		if (((this.agent.ownerID != 0 && (this.agent.ownerID == myOwner || this.agent.ownerID == 99) && this.agent.startingChunk == myStartingChunk) || (this.agent.enforcer && !otherAgent.aboveTheLaw && !otherAgent.upperCrusty)) && this.GetRelCode(otherAgent) != relStatus.Aligned && this.GetRelCode(otherAgent) != relStatus.Loyal)
		{
			bool flag = false;
			bool flag2 = false;
			if (otherAgent.invisible || otherAgent.ghost)
			{
				flag2 = true;
			}
			if (!flag2 && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) <= this.agent.LOSRange / otherAgent.hardToSeeFromDistance && this.agent.movement.InVisionBoundsAgent(otherAgent) && this.agent.movement.InVisionBoundsPos(myPosition) && this.agent.movement.HasLOSObjectNormal(otherAgent))
			{
				flag = true;
			}
			List<Noise> noiseList = this.gc.noiseList;
			int i = 0;
			while (i < noiseList.Count)
			{
				Noise noise = this.gc.noiseList[i];
				if ((Vector2.Distance(this.agent.curPosition, noise.curPosition) < noise.noiseDistance || (noise.bulletMadeNoise && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) < 10.8f) || (Vector2.Distance(this.agent.curPosition, otherAgent.curPosLateUpdate) < noise.noiseDistance && Vector2.Distance(otherAgent.curPosition, noise.curPosition) < 0.96f)) && Vector2.Distance(myPosition, noise.curPosition) < 0.512f && noise.timeTotal == 0f)
				{
					if (this.agent.movement.HasLOSObject360(otherAgent) && !flag2 && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) <= this.agent.LOSRange / otherAgent.hardToSeeFromDistance && this.agent.movement.HasLOSPosition360(myPosition) && this.agent.movement.InVisionBoundsAgent(otherAgent) && !this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
					{
						flag = true;
						break;
					}
					bool flag3 = false;
					if (this.agent.enforcer)
					{
						this.gc.EnforcerAlert(otherAgent, noise.noiseDistance, noise.curPosition, strikes);
						if (this.GetRelCode(otherAgent) == relStatus.Hostile || this.agent.ownerID == 0 || this.agent.ownerID == 99 || (this.agent.startingChunk != myStartingChunk && this.agent.startingChunk != 0))
						{
							flag3 = true;
						}
					}
					if (flag3)
					{
						break;
					}
					noise.timeLeft = 5f;
					NoiseCrime noiseCrime = new NoiseCrime();
					noiseCrime.criminal = otherAgent;
					if (otherAgent != null)
					{
						noiseCrime.hasCriminal = true;
					}
					noiseCrime.victim = this.agent;
					this.agent.brainUpdate.slowAIWait = 0;
					if (this.gc.levelType == "Tutorial")
					{
						noiseCrime.strikes = 1;
					}
					else
					{
						noiseCrime.strikes = strikes;
					}
					noise.noiseCrimes.Add(noiseCrime);
					noise.state = 0;
					noise.initialPause = noise.standardInitialPause;
					if (noise.bulletMadeNoise)
					{
						noise.curPosition = otherAgent.curPosLateUpdate;
					}
					if (strikes == 0)
					{
						this.agent.cantSleep = true;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			if (flag)
			{
				bool flag4 = true;
				if (this.agent.enforcer)
				{
					relStatus relCode = this.GetRelCode(otherAgent);
					if ((relCode != relStatus.Neutral && relCode != relStatus.Annoyed && relCode != relStatus.Friendly) || otherAgent.enforcer)
					{
						flag4 = false;
					}
				}
				if (flag4)
				{
					if (strikes == 0)
					{
						this.SetRelHate(otherAgent, 5);
						return;
					}
					if (strikes > 0)
					{
						this.AddStrikes(otherAgent, strikes);
					}
				}
			}
		}
	}

	public void OwnCheck(Agent otherAgent, GameObject affectedGameObject, int tagType, string ownCheckType, bool extraSprite, int strikes, Fire fire)
	{
		bool flag = true;
		int num = 0;
		int num2 = 0;
		ObjectReal objectReal = null;
		Agent agent = null;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		switch (tagType)
		{
		case 1:
			flag3 = true;
			break;
		case 2:
			flag4 = true;
			break;
		case 3:
			flag5 = true;
			break;
		case 4:
			flag6 = true;
			break;
		case 5:
			flag7 = true;
			break;
		case 6:
			flag8 = true;
			break;
		}
		if (flag4 || flag3)
		{
			if (flag4)
			{
				if (extraSprite)
				{
					objectReal = affectedGameObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal = affectedGameObject.transform.parent.GetComponent<ObjectReal>();
				}
			}
			else if (flag3)
			{
				objectReal = affectedGameObject.GetComponent<ObjectReal>();
			}
			num = objectReal.owner;
			num2 = objectReal.startingChunk;
			if (objectReal.prisonObject > 0 && objectReal.objectName != "Door" && objectReal.objectName != "Window" && objectReal.objectName != "SecurityCam" && objectReal.objectName != "LaserEmitter" && objectReal.objectName != "Safe" && ownCheckType != "Operating")
			{
				flag = false;
			}
			if (objectReal.noOwnCheck)
			{
				flag = false;
			}
			if (objectReal.objectName == "Door" && ((Door)objectReal).openingOwnCheck)
			{
				relStatus relCode = this.GetRelCode(otherAgent);
				if (relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Friendly || relCode == relStatus.Submissive)
				{
					flag = false;
				}
			}
			if (objectReal.objectName == "Window" && ownCheckType != "AgentBody" && ((Window)objectReal).reallyDestroyedWindow)
			{
				strikes = 0;
			}
			if (objectReal.destroyForQuest != null || objectReal.useForQuest != null || this.agent.oma._modProtectsProperty == 1)
			{
				strikes = 0;
			}
			else if (objectReal.noStrikesIfDestroyed && objectReal.destroying && ownCheckType != "AgentBody")
			{
				strikes = 0;
			}
			else if (objectReal.noStrikesIfHit && ownCheckType != "AgentBody")
			{
				strikes = 0;
			}
			else if (!objectReal.strikeOnHit && !objectReal.destroying && strikes != 0 && objectReal != otherAgent.hoistingObject && !objectReal.tempCanOwnCheck)
			{
				flag = false;
			}
			if (otherAgent.statusEffects.hasTrait("NoOwnCheckOnBreak") && ownCheckType != "Operating" && ownCheckType != "Security" && (!(objectReal.objectName == "Door") || objectReal.destroying))
			{
				flag = false;
			}
			if (objectReal.objectName == "Door" && ownCheckType != "AgentBody" && !this.agent.hasEmployer)
			{
				flag2 = true;
			}
		}
		else if (flag5)
		{
			Item component = affectedGameObject.GetComponent<Item>();
			num = component.startingOwner;
			num2 = component.startingChunk;
			if (component.prisonObject > 0)
			{
				flag = false;
			}
			if (this.agent.canStealProperty)
			{
				flag = false;
			}
		}
		else if (flag6)
		{
			if (ownCheckType == "Fire")
			{
				num = fire.wallOwner;
				num2 = fire.wallStartingChunk;
			}
			else
			{
				TileData tileData = this.gc.tileInfo.GetTileData(affectedGameObject.transform.position);
				num = tileData.owner;
				num2 = tileData.chunkID;
			}
			if (this.agent.oma._modProtectsProperty == 1)
			{
				strikes = 0;
			}
			if (otherAgent.statusEffects.hasTrait("NoOwnCheckOnBreak"))
			{
				flag = false;
			}
		}
		else if (flag7)
		{
			agent = affectedGameObject.GetComponent<Agent>();
		}
		else if (flag8)
		{
			agent = affectedGameObject.transform.parent.transform.parent.GetComponent<Agent>();
		}
		if (flag)
		{
			if (ownCheckType == "Agent")
			{
				bool flag9 = false;
				bool flag10 = false;
				if (otherAgent.invisible || otherAgent.ghost)
				{
					flag10 = true;
				}
				else if (otherAgent.underBox && !this.GetRelationship(otherAgent).sawUnderBox)
				{
					flag10 = true;
				}
				int relCode2 = (int)this.GetRelCode(agent);
				relStatus relCode3 = this.GetRelCode(otherAgent);
				if (relCode2 == 1 && relCode3 != relStatus.Aligned && relCode3 != relStatus.Loyal)
				{
					if (this.agent.movement.HasLOSObjectNormal(otherAgent) && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) <= this.agent.LOSRange / otherAgent.hardToSeeFromDistance && !flag10 && this.agent.movement.InVisionBoundsAgent(otherAgent))
					{
						flag9 = true;
					}
					Vector2 vector = affectedGameObject.transform.position;
					List<Noise> noiseList = this.gc.noiseList;
					for (int i = 0; i < noiseList.Count; i++)
					{
						Noise noise = this.gc.noiseList[i];
						if (Vector2.Distance(this.agent.curPosition, noise.curPosition) < 7.4f && Vector2.Distance(vector, noise.curPosition) < 0.512f)
						{
							if (this.agent.movement.HasLOSObject360(otherAgent) && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) <= this.agent.LOSRange / otherAgent.hardToSeeFromDistance && !flag10 && this.agent.movement.HasLOSPosition360(vector) && this.agent.movement.InVisionBoundsAgent(otherAgent) && !this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
							{
								flag9 = true;
							}
							else
							{
								noise.timeLeft = 5f;
								NoiseCrime noiseCrime = new NoiseCrime();
								noiseCrime.criminal = otherAgent;
								if (otherAgent != null)
								{
									noiseCrime.hasCriminal = true;
								}
								noiseCrime.victim = this.agent;
								noiseCrime.playfieldObject = agent;
								this.agent.brainUpdate.slowAIWait = 0;
								noise.noiseCrimes.Add(noiseCrime);
								noise.noiseDistance = 7.4f;
								noise.volume = 1f;
								noise.initialPause = noise.standardInitialPause;
								if (strikes == 0)
								{
									this.agent.cantSleep = true;
								}
							}
						}
					}
					if (flag9)
					{
						this.SetRelHate(otherAgent, 5);
						return;
					}
				}
			}
			else if (ownCheckType != "Door")
			{
				relStatus relCode4 = this.GetRelCode(otherAgent);
				bool flag11 = false;
				if (otherAgent.hasArrestingAgent && otherAgent.arrestingAgent.enforcer)
				{
					flag11 = true;
				}
				if ((((this.agent.ownerID != 0 && (this.agent.ownerID == num || this.agent.ownerID == 99) && (this.agent.startingChunk == num2 || this.agent.ownerID == 255)) || (this.agent.enforcer && !otherAgent.aboveTheLaw && !otherAgent.upperCrusty && (otherAgent.ownerID == 0 || otherAgent.ownerID != num || otherAgent.startingChunk == 0 || otherAgent.startingChunk != num2)) || (this.agent.enforcer && num == 888)) && relCode4 != relStatus.Aligned && relCode4 != relStatus.Loyal) || (this.agent.enforcer && flag11))
				{
					bool flag12 = false;
					bool flag13 = false;
					if (otherAgent.invisible || otherAgent.ghost)
					{
						flag13 = true;
					}
					else if (otherAgent.underBox && !this.GetRelationship(otherAgent).sawUnderBox)
					{
						flag13 = true;
					}
					Vector2 vector2 = affectedGameObject.transform.position;
					if (ownCheckType == "Fire")
					{
						if (fire.ownCheckWallHelper != null && this.agent.movement.HasLOSObjectNormal(otherAgent) && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) <= this.agent.LOSRange / otherAgent.hardToSeeFromDistance && !flag13 && this.agent.movement.HasLOSPositionNormal(fire.ownCheckWallHelper.position) && this.agent.movement.InVisionBoundsAgent(otherAgent))
						{
							flag12 = true;
						}
						if (this.agent.enforcer && !flag12)
						{
							return;
						}
					}
					else if (this.agent.movement.HasLOSObjectNormal(otherAgent) && !flag13 && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) <= this.agent.LOSRange / otherAgent.hardToSeeFromDistance && this.agent.movement.InVisionBoundsAgent(otherAgent) && this.agent.movement.InVisionBoundsPos(vector2))
					{
						flag12 = true;
					}
					if (this.agent.movement.HasLOSObjectNormal(otherAgent) && !flag13 && this.agent.movement.InVisionBoundsAgent(otherAgent))
					{
						try
						{
							if (affectedGameObject.GetComponent<ObjectReal>().objectName == "Door")
							{
								flag12 = true;
							}
						}
						catch
						{
						}
					}
					List<Noise> noiseList2 = this.gc.noiseList;
					for (int j = 0; j < noiseList2.Count; j++)
					{
						Noise noise2 = this.gc.noiseList[j];
						if ((Vector2.Distance(this.agent.curPosition, noise2.curPosition) < noise2.noiseDistance || (noise2.bulletMadeNoise && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) < 10.8f) || (Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) < noise2.noiseDistance && Vector2.Distance(otherAgent.curPosition, noise2.curPosition) < 0.96f)) && (Vector2.Distance(vector2, noise2.curPosition) < 0.512f || (ownCheckType == "Explosion" && noise2.volume == 3f && Vector2.Distance(vector2, noise2.curPosition) < 2.048f) || (flag6 && Vector2.Distance(vector2, noise2.curPosition) < 0.768f) || ownCheckType == "Security") && noise2.timeTotal == 0f)
						{
							if (this.agent.movement.HasLOSObject360(otherAgent) && !flag13 && Vector2.Distance(this.agent.curPosition, otherAgent.curPosition) <= this.agent.LOSRange / otherAgent.hardToSeeFromDistance && this.agent.movement.HasLOSPosition360(vector2) && this.agent.movement.InVisionBoundsAgent(otherAgent) && !this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
							{
								flag12 = true;
							}
							else
							{
								bool flag14 = false;
								if (this.agent.enforcer && this.agent.guardingSomething && objectReal != null && (objectReal.objectName == "PowerBox" || objectReal.objectName == "ATMMachine"))
								{
									flag14 = true;
								}
								bool flag15 = false;
								if (this.agent.enforcer && !flag14 && (!flag6 || this.agent.modVigilant != 3))
								{
									this.gc.EnforcerAlert(otherAgent, noise2.noiseDistance, noise2.curPosition, strikes);
									if (this.GetRelCode(otherAgent) == relStatus.Hostile || this.agent.ownerID == 0 || this.agent.ownerID == 99 || (this.agent.startingChunk != num2 && this.agent.startingChunk != 0))
									{
										flag15 = true;
									}
								}
								if (!flag15)
								{
									noise2.timeLeft = 5f;
									NoiseCrime noiseCrime2 = new NoiseCrime();
									noiseCrime2.criminal = otherAgent;
									if (otherAgent != null)
									{
										noiseCrime2.hasCriminal = true;
									}
									noiseCrime2.victim = this.agent;
									noiseCrime2.playfieldObject = objectReal;
									this.agent.brainUpdate.slowAIWait = 0;
									if (this.gc.levelType == "Tutorial")
									{
										noiseCrime2.strikes = 1;
									}
									else
									{
										noiseCrime2.strikes = strikes;
									}
									noise2.noiseCrimes.Add(noiseCrime2);
									noise2.state = 0;
									noise2.initialPause = noise2.standardInitialPause;
									if (noise2.bulletMadeNoise)
									{
										noise2.curPosition = otherAgent.curPosLateUpdate;
									}
									if (strikes == 0 && !this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
									{
										this.agent.cantSleep = true;
									}
									if (ownCheckType == "AgentBody")
									{
										if (strikes > 0 && !otherAgent.objectMultAgent._dead)
										{
											noiseCrime2.strikes = 2;
										}
										if (otherAgent.hasJustHitByAgent && otherAgent.justHitByAgent != this.agent && !otherAgent.justHitByAgent.invisible && !otherAgent.justHitByAgent.isDummy)
										{
											noiseCrime2.criminal2 = otherAgent.justHitByAgent;
											noiseCrime2.hasCriminal2 = true;
										}
										if (noiseCrime2.criminal2 == null && otherAgent.opponent != null && otherAgent.opponent != this.agent && !otherAgent.opponent.invisible)
										{
											noiseCrime2.criminal2 = otherAgent.opponent;
											noiseCrime2.hasCriminal2 = true;
										}
									}
								}
							}
							if (!flag2 || otherAgent.statusEffects.hasStatusEffect("Invisible") || (!flag12 && this.agent.statusEffects.hasStatusEffect("HearingBlocked")) || this.agent.haunted)
							{
								break;
							}
							TileData tileData2 = this.gc.tileInfo.GetTileData(otherAgent.tr.position);
							if (tileData2 != null && this.gc.tileInfo.IsIndoors(otherAgent.tr.position) && num2 == tileData2.chunkID)
							{
								this.agent.job = "Follow";
								this.agent.jobCode = jobType.Follow;
								this.agent.SetFollowing(otherAgent);
								base.StartCoroutine(this.StopFollowing("Door", otherAgent));
							}
							try
							{
								if (this.agent.brain.Goals[0].goalCode != goalType.Battle && this.agent.brain.Goals[0].goalCode != goalType.Flee)
								{
									base.StartCoroutine(this.SpawnSearchIndicatorLate());
								}
								break;
							}
							catch
							{
								base.StartCoroutine(this.SpawnSearchIndicatorLate());
								break;
							}
						}
					}
					if (flag12)
					{
						bool flag16 = true;
						if (this.agent.enforcer && !flag11 && ((relCode4 != relStatus.Neutral && relCode4 != relStatus.Annoyed && relCode4 != relStatus.Friendly) || otherAgent.enforcer || otherAgent.copsDontCare))
						{
							flag16 = false;
						}
						if (flag16)
						{
							if (ownCheckType == "AgentBody")
							{
								if (strikes > 0 && !otherAgent.objectMultAgent._dead && !otherAgent.statusEffects.hasTrait("NoOwnCheckOnBreak"))
								{
									this.SetStrikes(otherAgent, 2);
								}
								bool flag17 = false;
								if (otherAgent.hasJustHitByAgent && otherAgent.justHitByAgent != this.agent && !otherAgent.justHitByAgent.invisible && !otherAgent.justHitByAgent.isDummy && !otherAgent.justHitByAgent.statusEffects.hasTrait("NoOwnCheckOnBreak"))
								{
									bool flag18 = true;
									if (this.agent.enforcer && !flag11 && (otherAgent.justHitByAgent.enforcer || otherAgent.justHitByAgent.copsDontCare))
									{
										flag18 = false;
									}
									if (flag18)
									{
										this.SetStrikes(otherAgent.justHitByAgent, 2);
										flag17 = true;
									}
								}
								if (!flag17 && otherAgent.opponent != null && otherAgent.opponent != this.agent && !otherAgent.opponent.invisible && !otherAgent.opponent.statusEffects.hasTrait("NoOwnCheckOnBreak"))
								{
									bool flag19 = true;
									if (this.agent.enforcer && !flag11 && (otherAgent.opponent.enforcer || otherAgent.opponent.copsDontCare))
									{
										flag19 = false;
									}
									if (flag19)
									{
										this.SetStrikes(otherAgent.opponent, 2);
										return;
									}
								}
							}
							else
							{
								if (strikes == 0)
								{
									if (this.agent.enforcer && flag11)
									{
										this.SetRel(otherAgent, "Hateful");
									}
									this.SetRelHate(otherAgent, 5);
									return;
								}
								if (strikes > 0)
								{
									this.AddStrikes(otherAgent, strikes);
									return;
								}
							}
						}
					}
				}
			}
			else
			{
				TileData curTileData = otherAgent.curTileData;
				relStatus relCode5 = this.GetRelCode(otherAgent);
				Door door = (Door)objectReal;
				bool flag20 = false;
				if (otherAgent.hasEmployer && otherAgent.employer.ownersNotHostile)
				{
					flag20 = true;
				}
				bool flag21 = false;
				if (otherAgent.startingChunkRealDescription == "DeportationCenter" && otherAgent.isPlayer == 0)
				{
					flag21 = true;
				}
				if (this.agent.ownerID != 0 && (this.agent.ownerID == num || this.agent.ownerID == 99) && this.agent.startingChunk == num2 && !door.canComeIn && (relCode5 != relStatus.Friendly || flag21) && relCode5 != relStatus.Aligned && relCode5 != relStatus.Loyal && this.GetRelHate(otherAgent) < 5f && relCode5 != relStatus.Submissive && (!door.outsideDoor || otherAgent.startingChunk != this.agent.startingChunk || flag21) && (!otherAgent.enforcer || otherAgent.isPlayer != 0) && (!otherAgent.firefighter || otherAgent.isPlayer != 0) && (!otherAgent.fightsFires || this.agent.fireChunkTime <= 0f) && (((this.agent.oma._modProtectsProperty == 1 || objectReal.extraVar == 2) && !otherAgent.ownersNotHostile && !flag20) || (objectReal.prisonObject > 0 && otherAgent.startingChunk != this.agent.startingChunk)) && !this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
				{
					if (this.agent.mostRecentGoalCode == goalType.Guard)
					{
						bool flag22 = false;
						if (otherAgent.invisible || otherAgent.ghost)
						{
							flag22 = true;
						}
						else if (otherAgent.underBox && !this.GetRelationship(otherAgent).sawUnderBox)
						{
							flag22 = true;
						}
						if ((Vector2.Distance(this.agent.curPosition, affectedGameObject.transform.position) < 1.92f || this.agent.movement.HasLOSAgent(otherAgent)) && !flag22 && this.agent.following == null)
						{
							TileData tileData3 = this.gc.tileInfo.GetTileData(otherAgent.tr.position);
							if (tileData3 != null)
							{
								if (this.gc.tileInfo.IsIndoors(otherAgent.tr.position) && num2 == tileData3.chunkID)
								{
									this.agent.job = "Follow";
									this.agent.jobCode = jobType.Follow;
									this.agent.SetFollowing(otherAgent);
									base.StartCoroutine(this.StopFollowing("DoorSetHate", otherAgent));
									return;
								}
								if (this.agent.movement.HasLOSObject(otherAgent, "Normal") && !flag22 && this.agent.movement.InVisionBoundsAgent(otherAgent))
								{
									this.SetRelHate(otherAgent, 5);
									return;
								}
							}
						}
					}
					else
					{
						bool flag23 = false;
						if (otherAgent.invisible || otherAgent.ghost)
						{
							flag23 = true;
						}
						else if (otherAgent.underBox && !this.GetRelationship(otherAgent).sawUnderBox)
						{
							flag23 = true;
						}
						if (this.agent.movement.HasLOSObject(otherAgent, "Normal") && !flag23 && this.agent.movement.InVisionBoundsAgent(otherAgent))
						{
							this.SetRelHate(otherAgent, 5);
						}
					}
				}
			}
		}
	}

	public IEnumerator StopFollowing(string followType, Agent followingAgent)
	{
		this.agent.doorFollow = true;
		int myTime = 0;
		bool gettingHacked = false;
		if (followType == "Hack")
		{
			gettingHacked = true;
		}
		do
		{
			if (this.agent.following == null)
			{
				this.agent.doorFollow = false;
			}
			else if (followType == "Hack")
			{
				if (this.agent.following.isOperating || this.agent.interactingAgent != null || this.agent.following.isPlayer == 0)
				{
					gettingHacked = true;
					if (this.agent.movement.HasLOSAgent(this.agent.following))
					{
						this.agent.relationships.AddRelHate(this.agent.following, 5);
						gettingHacked = false;
					}
				}
				else
				{
					gettingHacked = false;
				}
				yield return null;
			}
			else if (followType == "DoorSetHate")
			{
				if (this.agent.following.invisible || this.agent.underBox)
				{
					this.agent.doorFollow = false;
				}
				else
				{
					if (this.agent.movement.HasLOSAgent(followingAgent))
					{
						this.SetRelHate(followingAgent, 5);
					}
					yield return new WaitForSeconds(0.1f);
				}
			}
			else if (this.agent.following.invisible)
			{
				this.agent.doorFollow = false;
			}
			else
			{
				yield return new WaitForSeconds(0.5f);
			}
			int num = myTime;
			myTime = num + 1;
		}
		while (this.agent.doorFollow && ((followType == "Door" && myTime < 8) || (followType == "DoorSetHate" && myTime < 40) || (followType == "Hack" && gettingHacked)));
		this.agent.SetFollowing(null);
		this.agent.doorFollow = false;
		if (this.agent.job == "Follow")
		{
			this.agent.job = "";
			this.agent.jobCode = jobType.None;
		}
		yield break;
	}

	public IEnumerator SpawnSearchIndicatorLate()
	{
		yield return new WaitForSeconds(0.1f);
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Search");
		yield break;
	}

	public Agent EnforcerCheck()
	{
		float num = 1000000f;
		Agent agent = null;
		List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
		for (int i = 0; i < activeBrainAgentList.Count; i++)
		{
			if (this.gc.activeBrainAgentList[i].enforcer)
			{
				Agent agent2 = this.gc.activeBrainAgentList[i];
				if (agent2.agentID != this.agent.agentID && !this.agent.enforcer && !agent2.invisible && !agent2.ghost && !agent2.objectMultAgent._dead && this.agent.movement.InVisionBoundsAgent(agent2))
				{
					float num2 = Vector2.Distance(this.agent.curPosition, agent2.curPosition);
					if (num2 <= this.agent.LOSRange / agent2.hardToSeeFromDistance && num2 < num && this.agent.movement.HasLOSObject360(agent2))
					{
						num = num2;
						agent = agent2;
					}
				}
			}
		}
		return agent;
	}

	public void EnforcerAlert(Agent criminal, float noiseDist, Vector2 noisePos, int numStrikes, Agent victim)
	{
		bool flag = false;
		if (victim != null && victim.statusEffects.hasTrait("CopsDontCare"))
		{
			flag = true;
		}
		if (!criminal.aboveTheLaw && !criminal.upperCrusty && !flag && !criminal.statusEffects.hasTrait("CopsDontCare") && !criminal.invisible && !criminal.ghost)
		{
			bool flag2 = false;
			if (noiseDist == 0f && this.agent.movement.InVisionBoundsAgent(criminal) && Vector2.Distance(criminal.curPosition, this.agent.curPosition) <= this.agent.LOSRange / criminal.hardToSeeFromDistance && this.agent.movement.HasLOSObjectNormal(criminal))
			{
				flag2 = true;
			}
			if (!flag2 && this.agent.movement.InVisionBoundsAgent(criminal))
			{
				float num = Vector2.Distance(criminal.curPosition, this.agent.curPosition);
				float num2 = Vector2.Distance(noisePos, this.agent.curPosition);
				if (num < noiseDist && (num2 < noiseDist || noisePos == Vector2.zero) && num <= this.agent.LOSRange / criminal.hardToSeeFromDistance && this.agent.movement.HasLOSObject360(criminal))
				{
					flag2 = !(victim != null) || this.agent.movement.HasLOSObject360(victim);
				}
			}
			if (flag2)
			{
				TileData curTileData = criminal.curTileData;
				relStatus relCode = this.agent.relationships.GetRelCode(criminal);
				if (criminal.ownerID == 0 && !criminal.inventory.HasItem("PropertyDeed") && (relCode == relStatus.Neutral || relCode == relStatus.Annoyed || relCode == relStatus.Friendly) && !criminal.enforcer && !criminal.copsDontCare)
				{
					if (numStrikes != 0)
					{
						this.AddStrikes(criminal, 1);
						return;
					}
					this.agent.relationships.SetRelHate(criminal, 5);
				}
			}
		}
	}

	public void FollowerAlert(Agent otherAgent)
	{
		if (otherAgent.isPlayer != 0 || this.agent.isPlayer != 0)
		{
			for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
			{
				Agent agent = this.gc.activeBrainAgentList[i];
				if (agent.hasEmployer)
				{
					if (agent.employer == otherAgent)
					{
						if (agent.relationships.GetRelationship(otherAgent).relTypeCode != relStatus.Submissive && agent.rescueForQuest == null && agent.jobCode != jobType.GoHere)
						{
							float num = Vector2.Distance(agent.curPosition, otherAgent.curPosition);
							if (num < 7.4f)
							{
								Relationship relationship = agent.relationships.GetRelationship(this.agent);
								if (relationship.relTypeCode != relStatus.Aligned && relationship.relTypeCode != relStatus.Loyal)
								{
									if (agent.mostRecentGoalCode != goalType.Battle)
									{
										agent.SetJustHitByAgent(this.agent);
									}
									relationship.lastSawPosition = this.agent.curPosition;
									relationship.distance = num;
									if (!this.gc.serverPlayer && agent.mostRecentGoalByte != 1)
									{
										if (this.agent.isPlayer != 0 && this.agent.localPlayer)
										{
											this.agent.objectMult.CallCmdFollowerAlert(otherAgent.objectNetID);
											return;
										}
										if (otherAgent.isPlayer != 0 && otherAgent.localPlayer)
										{
											otherAgent.objectMult.CallCmdFollowerAlert(this.agent.objectNetID);
											return;
										}
										break;
									}
									else if (relationship.relTypeCode != relStatus.Hostile && (this.agent.challengedToFightAgentID != otherAgent.UID || this.agent.challengedToFight != 2))
									{
										agent.relationships.SetRel(this.agent, "Hateful");
										agent.relationships.AddRelHate(this.agent, 5);
									}
								}
							}
						}
					}
					else if (agent.employer == this.agent && agent.relationships.GetRelationship(this.agent).relTypeCode != relStatus.Submissive && agent.rescueForQuest == null && agent.jobCode != jobType.GoHere)
					{
						float num2 = Vector2.Distance(agent.curPosition, this.agent.curPosition);
						if (num2 < 7.4f)
						{
							Relationship relationship2 = agent.relationships.GetRelationship(otherAgent);
							if (relationship2.relTypeCode != relStatus.Aligned && relationship2.relTypeCode != relStatus.Loyal)
							{
								if (agent.mostRecentGoalCode != goalType.Battle)
								{
									agent.SetJustHitByAgent(otherAgent);
								}
								relationship2.lastSawPosition = otherAgent.curPosition;
								relationship2.distance = num2;
								if (relationship2.relTypeCode != relStatus.Hostile && (otherAgent.challengedToFightAgentID != this.agent.UID || otherAgent.challengedToFight != 2))
								{
									agent.relationships.SetRel(otherAgent, "Hateful");
									agent.relationships.AddRelHate(otherAgent, 5);
								}
							}
						}
					}
				}
			}
		}
	}

	public void MindControl(Agent myPlayer)
	{
		Debug.Log(string.Concat(new string[]
		{
			"MC0: ",
			this.agent.statusEffects.hasSpecialAbility("MindControl").ToString(),
			" - ",
			this.agent.statusEffects.hasStatusEffect("MindControlled").ToString(),
			" - ",
			this.agent.preventsMindControl.ToString()
		}));
		if (this.agent.dead)
		{
			this.agent.oma.mindControlled = false;
			if (this.recentMindControlAgentCoroutine != null)
			{
				base.StopCoroutine(this.recentMindControlAgentCoroutine);
				this.agent.recentMindControlAgent = null;
			}
			this.agent.mindControlAgent = null;
			return;
		}
		if (this.agent.isPlayer != 0 || this.agent.statusEffects.hasSpecialAbility("MindControl") || this.agent.statusEffects.hasStatusEffect("MindControlled") || this.agent.preventsMindControl || this.agent.oma.bodyGuarded)
		{
			this.gc.spawnerMain.SpawnStatusText(this.agent, "Buff", "NoEffect", "StatusEffect");
			return;
		}
		string text = "MC ";
		Agent agent = this.agent;
		Debug.Log(text + ((agent != null) ? agent.ToString() : null) + " - " + ((myPlayer != null) ? myPlayer.ToString() : null));
		bool flag = false;
		if (this.gc.serverPlayer && this.agent.challengedToFight > 0)
		{
			this.agent.SayDialogue("NotFair", true);
			flag = true;
		}
		if (!flag)
		{
			this.agent.Say("");
		}
		this.agent.oma.mindControlled = true;
		if (this.recentMindControlAgentCoroutine != null)
		{
			base.StopCoroutine(this.recentMindControlAgentCoroutine);
			this.agent.recentMindControlAgent = null;
		}
		this.agent.mindControlAgent = myPlayer;
		this.agent.pathing = 0;
		this.agent.movement.PathStop();
		this.agent.brainUpdate.slowAIWait = 0;
		if (this.agent.brain.Goals.Count > 0)
		{
			this.agent.brain.RemoveAllSubgoals(this.agent.brain.Goals[0]);
		}
		if (this.agent.brain.Goals.Count > 0)
		{
			this.agent.brain.Goals[0].Terminate();
		}
		this.agent.brain.Goals.Clear();
		this.agent.mostRecentGoal = "DoNothing";
		this.agent.mostRecentGoalCode = goalType.DoNothing;
		this.agent.inCombat = false;
		this.agent.inFleeCombat = false;
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
		this.agent.melee.attackObject = null;
		base.StartCoroutine(this.agent.wallDestroyDetector.RevertWallDestroyDetector(true));
		if (this.gc.serverPlayer)
		{
			this.agent.statusEffects.AddStatusEffect("MindControlled");
			if (this.agent.employer != null)
			{
				this.agent.relationships.LeaveParty(this.agent.employer);
			}
			this.agent.job = "";
			this.agent.jobCode = jobType.None;
			this.agent.jobBig = "";
			this.agent.jobBigCode = jobType.None;
			this.agent.SetFollowing(null);
			this.agent.SetEmployer(null);
			this.agent.SetTraversable("");
			this.agent.killsForEmployer = 0;
			this.agent.challengedToFight = 0;
			this.agent.challengedToFightAgentID = 0;
			this.agent.challengedToFightAgent = null;
			this.agent.statusEffects.RemoveStatusEffect("Dizzy", false);
			this.agent.statusEffects.RemoveStatusEffect("DizzyB", false);
			this.agent.statusEffects.RemoveStatusEffect("Frozen", false);
			this.agent.statusEffects.RemoveStatusEffect("Confused", false);
			this.agent.statusEffects.RemoveStatusEffect("Electrocuted", false);
			this.agent.statusEffects.RemoveStatusEffect("Paralyzed", false);
			this.agent.statusEffects.RemoveStatusEffect("Fast", false);
			this.agent.statusEffects.RemoveStatusEffect("Slow", false);
			if (this.agent.oma.hidden)
			{
				this.agent.statusEffects.BecomeNotHidden();
			}
			this.agent.SpawnParticleEffect("Hack2", this.agent.tr.position);
			this.agent.mindControlRel = this.GetRel(myPlayer);
			this.agent.mindControlHate = this.GetRelHate(myPlayer);
			this.SetRel(myPlayer, "Aligned");
			List<Agent> list = new List<Agent>();
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent2 = this.gc.agentList[i];
				if (Vector2.Distance(agent2.tr.position, this.agent.tr.position) < agent2.LOSRange / this.agent.hardToSeeFromDistance && agent2 != this.agent && agent2 != this.agent && !myPlayer.invisible)
				{
					Relationship relationship = agent2.relationships.GetRelationship(this.agent);
					if (relationship != null && agent2.movement.HasLOSAgent360(this.agent) && agent2.movement.HasLOSAgent360(myPlayer))
					{
						relStatus relTypeCode = relationship.relTypeCode;
						relStatus relTypeCode2 = this.agent.relationships.GetRelationship(agent2).relTypeCode;
						if (relTypeCode == relStatus.Aligned || relTypeCode == relStatus.Loyal)
						{
							list.Add(agent2);
						}
					}
				}
			}
			this.gc.EnforcerAlert(myPlayer, 7.4f, this.agent.tr.position, 0);
			base.StartCoroutine(this.MindControl2(myPlayer, list));
			if (!myPlayer.statusEffects.hasStatusEffect("MindControlling"))
			{
				myPlayer.statusEffects.AddStatusEffect("MindControlling", true, true);
				return;
			}
		}
		else
		{
			myPlayer.objectMult.CallCmdMindControl(this.agent.objectNetID);
		}
	}

	private IEnumerator MindControl2(Agent myPlayer, List<Agent> haters)
	{
		yield return new WaitForSeconds(0.1f);
		for (int i = 0; i < haters.Count; i++)
		{
			if (haters[i].relationships.GetRelCode(myPlayer) != relStatus.Aligned)
			{
				haters[i].relationships.SetRel(myPlayer, "Hateful");
				haters[i].relationships.AddRelHate(myPlayer, 5);
			}
		}
		yield break;
	}

	public void StopMindControl()
	{
		if (this.gc.dcContentReady)
		{
			string[] array = new string[6];
			array[0] = "MC2 ";
			int num = 1;
			Agent agent = this.agent;
			array[num] = ((agent != null) ? agent.ToString() : null);
			array[2] = " - ";
			array[3] = this.agent.oma.mindControlled.ToString();
			array[4] = " - ";
			int num2 = 5;
			Agent mindControlAgent = this.agent.mindControlAgent;
			array[num2] = ((mindControlAgent != null) ? mindControlAgent.ToString() : null);
			Debug.Log(string.Concat(array));
		}
		if (this.agent.statusEffects.hasStatusEffect("MindControlled"))
		{
			this.agent.statusEffects.RemoveStatusEffect("MindControlled");
			return;
		}
		if (this.agent.oma.mindControlled)
		{
			Agent mindControlAgent2 = this.agent.mindControlAgent;
			if (this.gc.serverPlayer)
			{
				this.agent.oma.NetworkmultPos = this.agent.tr.position;
				this.agent.SpawnParticleEffect("Hack2", this.agent.tr.position);
				if (this.agent.mindControlAgent != null && !this.agent.mindControlAgent.localPlayer && this.agent.objectMult.clientHasControl)
				{
					base.StartCoroutine(this.StopGiveClientMindControlWait());
				}
				this.agent.justHypnotized = true;
				if (this.agent.mindControlRel != "Loyal" && this.agent.mindControlRel != "Aligned" && this.agent.mindControlRel != "Submissive")
				{
					this.SetRel(this.agent.mindControlAgent, "Hateful");
					this.SetRelHate(this.agent.mindControlAgent, 5);
				}
				else
				{
					this.SetRel(this.agent.mindControlAgent, this.agent.mindControlRel);
					this.SetRelHate(this.agent.mindControlAgent, (int)this.agent.mindControlHate);
				}
				this.agent.justHypnotized = false;
				this.gc.audioHandler.Play(this.agent, "MindControlEnd");
				this.agent.statusEffects.AddStatusEffect("Dizzy", false);
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcStopMindControl(this.agent.objectNetID);
				}
			}
			else if (this.agent.mindControlAgent != null && this.agent.mindControlAgent.localPlayer)
			{
				this.gc.playerAgent.objectMult.CallCmdStopMindControl(this.agent.objectNetID);
			}
			this.agent.oma.mindControlled = false;
			if (this.gc.serverPlayer)
			{
				bool flag = false;
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].oma.mindControlled && this.gc.agentList[i].mindControlAgent == this.agent.mindControlAgent)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					this.agent.mindControlAgent.statusEffects.RemoveStatusEffect("MindControlling", true, false);
				}
			}
			if (this.recentMindControlAgentCoroutine != null)
			{
				base.StopCoroutine(this.recentMindControlAgentCoroutine);
				this.agent.recentMindControlAgent = null;
			}
			this.recentMindControlAgentCoroutine = base.StartCoroutine(this.SetRecentMindControlAgent());
			if (this.agent.FellInHole())
			{
				this.recentMindControlAgentInHoleCoroutine = base.StartCoroutine(this.SetRecentMindControlAgentInHole());
			}
			this.agent.mindControlAgent = null;
			base.StartCoroutine(this.agent.wallDestroyDetector.RevertWallDestroyDetector(true));
			if (!this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMultPlayfield.TempDisableNetworkTransform(this.agent);
				return;
			}
			base.StartCoroutine(this.JustUnderMindControl(mindControlAgent2));
		}
	}

	public void StopMindControlLight()
	{
		Agent mindControlAgent = this.agent.mindControlAgent;
		this.agent.oma.mindControlled = false;
		if (this.recentMindControlAgentCoroutine != null)
		{
			base.StopCoroutine(this.recentMindControlAgentCoroutine);
			this.agent.recentMindControlAgent = null;
		}
		this.recentMindControlAgentCoroutine = base.StartCoroutine(this.SetRecentMindControlAgent());
		if (this.agent.FellInHole())
		{
			this.recentMindControlAgentInHoleCoroutine = base.StartCoroutine(this.SetRecentMindControlAgentInHole());
		}
		this.agent.mindControlAgent = null;
		base.StartCoroutine(this.agent.wallDestroyDetector.RevertWallDestroyDetector(true));
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMultPlayfield.TempDisableNetworkTransform(this.agent);
			return;
		}
		base.StartCoroutine(this.JustUnderMindControl(mindControlAgent));
	}

	private IEnumerator JustUnderMindControl(Agent justMindControlling)
	{
		this.agent.justUnderMindControl = true;
		this.agent.justUnderMindControlAgent = justMindControlling;
		yield return null;
		this.agent.justUnderMindControl = false;
		this.agent.justUnderMindControlAgent = null;
		yield break;
	}

	private IEnumerator StopGiveClientMindControlWait()
	{
		yield return new WaitForSeconds(0.2f);
		if (!this.agent.dead)
		{
			this.agent.objectMult.StopGiveClientControl(false);
		}
		yield break;
	}

	private IEnumerator SetRecentMindControlAgent()
	{
		this.agent.recentMindControlAgent = this.agent.mindControlAgent;
		yield return new WaitForSeconds(5f);
		if (!this.agent.oma.mindControlled)
		{
			this.agent.recentMindControlAgent = null;
		}
		yield break;
	}

	private IEnumerator SetRecentMindControlAgentInHole()
	{
		this.agent.recentMindControlAgentInHole = this.agent.mindControlAgent;
		yield return new WaitForSeconds(5f);
		this.agent.recentMindControlAgentInHole = null;
		yield break;
	}

	public void StopAgentsUnderMindControl()
	{
		if (this.agent.statusEffects.hasSpecialAbility("MindControl"))
		{
			if (this.gc.dcContentReady)
			{
				Debug.Log("MC3");
			}
			if (this.gc.serverPlayer)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.oma.mindControlled && agent.mindControlAgent == this.agent)
					{
						agent.relationships.StopMindControl();
					}
				}
				return;
			}
			if (this.agent.localPlayer)
			{
				this.agent.objectMult.CallCmdStopAgentsUnderMindControl();
			}
		}
	}

	public bool MindControlPause()
	{
		return this.agent.fellInHole || this.agent.tripped || this.agent.frozen || this.agent.dizzy || this.agent.electrocuted || this.agent.hasGettingArrestedByAgent || this.agent.hasGettingBitByAgent || !this.agent.melee.canMove;
	}

	public void UpdateRelationships()
	{
		if (!this.checkedDefaultGoal && this.gc.loadComplete)
		{
			if (this.agent.defaultGoal == "CuriousObject")
			{
				this.defaultGoalCuriousObject = true;
			}
			this.checkedDefaultGoal = true;
		}
		if (this.defaultGoalCuriousObject)
		{
			this.IncrementInterests();
		}
		if (this.timeSinceLastTeamSizeCheck > 0f)
		{
			this.timeSinceLastTeamSizeCheck -= Time.deltaTime;
		}
	}
}
