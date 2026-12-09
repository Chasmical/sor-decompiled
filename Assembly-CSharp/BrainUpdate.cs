using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrainUpdate : MonoBehaviour
{
	public GameController gc;

	private Agent agent;

	private Brain brain;

	private TileInfo tileInfo;

	public Transform tr;

	public GameObject go;

	public List<int> nearbyChunksObjects = new List<int>();

	private int nearbyChunksObjects1;

	private int nearbyChunksObjects2;

	private int nearbyChunksObjects3;

	private int nearbyChunksObjects4;

	private int nearbyChunksObjects5;

	private int nearbyChunksObjects6;

	private int nearbyChunksObjects7;

	private int nearbyChunksObjects8;

	private int nearbyChunksObjects9;

	private int nearbyChunksObjects10;

	private int nearbyChunksObjects11;

	private int nearbyChunksObjects12;

	private int nearbyChunksObjects13;

	private int nearbyChunksObjects14;

	private int nearbyChunksObjects15;

	private int nearbyChunksObjects16;

	private int nearbyChunksObjects17;

	private int nearbyChunksObjects18;

	public bool startedBrain;

	private List<Danger> dangerCombinedList = new List<Danger>();

	public bool chunkStatic;

	public bool levelTypeNormal;

	public int slowAIWait;

	public bool activeNextUpdate;

	public bool noCowards;

	public bool thiefNoSteal;

	private GoalBattle tempGoalBattle = new GoalBattle();

	private GoalFlee tempGoalFlee = new GoalFlee();

	private GoalFleeDanger tempGoalFleeDanger = new GoalFleeDanger();

	private GoalTattle tempGoalTattle = new GoalTattle();

	private GoalFollow tempGoalFollow = new GoalFollow();

	private GoalInteract tempGoalInteract = new GoalInteract();

	private GoalWalkToExit tempGoalWalkToExit = new GoalWalkToExit();

	private GoalDoJob tempGoalDoJob = new GoalDoJob();

	private GoalNoiseReact tempGoalNoiseReact = new GoalNoiseReact();

	private GoalWaitForDangerEnd tempGoalWaitForDangerEnd = new GoalWaitForDangerEnd();

	private GoalPatrol tempGoalPatrol = new GoalPatrol();

	private GoalCuriousObject tempGoalCuriousObject = new GoalCuriousObject();

	private GoalInvestigate tempGoalInvestigate = new GoalInvestigate();

	private GoalSteal tempGoalSteal = new GoalSteal();

	private GoalBite tempGoalBite = new GoalBite();

	private GoalCannibalize tempGoalCannibalize = new GoalCannibalize();

	private GoalGoGet tempGoalGoGet = new GoalGoGet();

	private GoalRobotFollow tempGoalRobotFollow = new GoalRobotFollow();

	private GoalRobotClean tempGoalRobotClean = new GoalRobotClean();

	private GoalFindFire tempGoalFindFire = new GoalFindFire();

	private GoalCommitArson tempGoalCommitArson = new GoalCommitArson();

	private GoalGetElectionResults tempGoalGetElectionResults = new GoalGetElectionResults();

	public bool collidersEnabled;

	private bool doingNearbyChecks;

	private float curDesirability;

	private float curDesirability2;

	private float highestDesirability;

	private Danger topDanger;

	private bool mustBeZero;

	public void RevertAllVars()
	{
		this.startedBrain = false;
		this.chunkStatic = false;
		this.levelTypeNormal = false;
		this.slowAIWait = 0;
		this.doingNearbyChecks = false;
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
		this.brain = base.GetComponent<Brain>();
		this.tileInfo = this.gc.tileInfo;
		this.go = base.gameObject;
		this.tr = base.transform;
		if (!this.gc.streamingWorld)
		{
			this.collidersEnabled = true;
		}
		if (this.gc.staticChunk != "" && !this.gc.streamingWorld)
		{
			this.chunkStatic = true;
		}
		if (this.gc.levelType == "Normal")
		{
			this.levelTypeNormal = true;
		}
	}

	public void RecycleStart()
	{
		if (!this.gc.streamingWorld)
		{
			this.collidersEnabled = true;
		}
		if (this.gc.staticChunk != "" && !this.gc.streamingWorld)
		{
			this.chunkStatic = true;
		}
		if (this.gc.levelType == "Normal")
		{
			this.levelTypeNormal = true;
		}
	}

	public IEnumerator BeginWhenLoaded()
	{
		this.startedBrain = true;
		while (!this.gc.loadComplete)
		{
			yield return new WaitForSeconds(0.1f);
		}
		if (this.gc.loadComplete && this.agent.isPlayer == 1 && !this.doingNearbyChecks)
		{
			base.StartCoroutine(this.NearbyChecks());
			this.doingNearbyChecks = true;
		}
		yield break;
	}

	public IEnumerator StartBrain(float AIOffset)
	{
		this.gc = GameController.gameController;
		if (this.gc.challenges.Contains("NoCowards"))
		{
			this.noCowards = true;
		}
		else
		{
			this.noCowards = false;
		}
		if (this.gc.challenges.Contains("ThiefNoSteal"))
		{
			this.thiefNoSteal = true;
		}
		else
		{
			this.thiefNoSteal = false;
		}
		this.gc.loadLevel.totalAISpeedOffset += 0.016f;
		this.startedBrain = true;
		while (!this.gc.loadCompleteReally && (this.agent.dirtyObject || this.gc.streamingWorld))
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.1f);
		if (this.gc.agentList.Contains(this.agent))
		{
			this.gc = GameController.gameController;
			if (this.agent != null && this.agent.gameObject.activeSelf)
			{
				this.gc.loadLevel.AIOffsetGroups[this.gc.loadLevel.curAIOffsetGroup].Add(this.agent);
				this.agent.myAIOffsetGroup = this.gc.loadLevel.curAIOffsetGroup;
				this.gc.loadLevel.curAIOffsetGroup++;
				if (this.gc.loadLevel.curAIOffsetGroup >= 6)
				{
					this.gc.loadLevel.curAIOffsetGroup = 0;
				}
				this.gc.tileInfo.DirtyWalls();
				if (this.agent.isPlayer == 1 && !this.doingNearbyChecks)
				{
					base.StartCoroutine(this.NearbyChecks());
					this.doingNearbyChecks = true;
				}
			}
		}
		yield break;
	}

	public void MyUpdate()
	{
		if (this.slowAIWait > 0 && !this.agent.dead)
		{
			this.slowAIWait--;
			if (this.brain.Goals.Count > 0)
			{
				this.brain.Goals[0].Process();
			}
		}
		else
		{
			int num = 4;
			if (!this.agent.agentActive)
			{
				num = 10;
			}
			if (this.agent.onCamera || this.agent.needsCurAngle || (this.gc.multiplayerMode && this.brain.active))
			{
				this.agent.curAngle = this.agent.tr.eulerAngles.z;
			}
			if (this.brain.active)
			{
				this.agent.curRightAngle = this.tr.right;
			}
			try
			{
				this.agent.curPosition = this.agent.tr.position;
				this.agent.curPosX = this.agent.curPosition.x;
				this.agent.curPosY = this.agent.curPosition.y;
			}
			catch
			{
				Debug.Log("ERROR GETTING POSITION");
				this.agent.curPosition = this.agent.transform.position;
				this.agent.curPosX = this.agent.curPosition.x;
				this.agent.curPosY = this.agent.curPosition.y;
			}
			if (this.gc.tileInfo.wallsDirtied || !this.agent.previousActiveState || this.agent.haterated || this.agent.dead)
			{
				this.agent.notMovedSinceLastAIUpdate = false;
			}
			else if (this.agent.previousPosition == this.agent.curPosition)
			{
				if (this.agent.previousAngle == this.agent.curAngle)
				{
					if (this.agent.previousPreviousAngle == this.agent.curAngle)
					{
						this.agent.notMovedSinceLastAIUpdate = true;
					}
					else
					{
						this.agent.notMovedSinceLastAIUpdate = false;
					}
				}
				else
				{
					this.agent.notMovedSinceLastAIUpdate = false;
				}
			}
			else
			{
				this.agent.notMovedSinceLastAIUpdate = false;
			}
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				bool flag = true;
				List<Agent> playerAgentList = this.gc.playerAgentList;
				if (playerAgentList.Count > 1)
				{
					for (int i = 0; i < playerAgentList.Count; i++)
					{
						Agent agent = playerAgentList[i];
						if (agent.agentID != this.gc.playerAgent.agentID && Vector2.Distance(agent.objectMultAgent.netAgent.curPosition, this.agent.curPosition) <= 16f)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					float num2 = 1f;
					if (this.agent.networkTransform.sendInterval != num2)
					{
						this.agent.networkTransform.sendInterval = num2;
					}
				}
				else
				{
					float num3 = 0.125f;
					if (this.agent.networkTransform.sendInterval != num3)
					{
						this.agent.networkTransform.sendInterval = num3;
					}
				}
			}
			if (this.gc.multiplayerMode && this.agent != this.gc.playerAgent && this.gc.playerAgent != null && this.agent.networkTransform != null)
			{
				if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
				{
					this.agent.networkTransform.interpolateMovement = Mathf.Clamp(1f - (float)this.agent.clientPing / 1000f * 2f, 0.2f, 1f);
				}
				else if (!this.gc.serverPlayer)
				{
					this.agent.networkTransform.interpolateMovement = Mathf.Clamp(1f - (float)this.gc.playerAgent.clientPing / 1000f * 2f, 0.2f, 1f);
				}
			}
			if (!this.agent.overHole && !this.agent.overWall && !this.agent.overDanger)
			{
				this.agent.mostRecentLandPos2 = this.agent.mostRecentLandPos;
				this.agent.mostRecentLandPos = this.agent.curPosition;
			}
			if (!this.agent.overHole && !this.agent.overWall)
			{
				this.agent.mostRecentLandPosLight2 = this.agent.mostRecentLandPosLight;
				this.agent.mostRecentLandPosLight = this.agent.curPosition;
			}
			if (this.agent.isPlayer > 0 && !this.agent.outOfControl)
			{
				this.agent.SetBrainActive(true);
				if (!this.agent.curTileData.prisonOpened)
				{
					this.agent.prisoner = this.agent.curTileData.prison;
				}
				else
				{
					this.agent.prisoner = 0;
				}
			}
			else if (!this.gc.serverPlayer && !this.gc.clientControlling && !this.agent.clientOutOfControl)
			{
				this.agent.SetBrainActive(true);
				if (Vector2.Distance(this.gc.cameraScript.playerAgent.curPosition, this.agent.curPosition) > 16f)
				{
					if (!this.agent.killerRobot && !this.agent.outOfControl && !this.chunkStatic && this.collidersEnabled && this.agent.rb.velocity.magnitude <= 17f && !this.agent.frozen)
					{
						this.TurnOffCollision();
					}
				}
				else if (!this.collidersEnabled)
				{
					this.TurnOnCollision();
				}
			}
			else if (this.agent.objectAgent || this.agent.hologram || this.agent.mechEmpty)
			{
				this.agent.SetBrainActive(true);
			}
			else
			{
				bool flag2 = false;
				if (this.gc.multiplayerMode)
				{
					flag2 = true;
					List<Agent> playerAgentList2 = this.gc.playerAgentList;
					for (int j = 0; j < playerAgentList2.Count; j++)
					{
						Agent agent2 = playerAgentList2[j];
						if (this.agent.agentActive)
						{
							flag2 = false;
							break;
						}
						if (Vector2.Distance(this.agent.curPosition, agent2.curPosition) <= 16f)
						{
							flag2 = false;
							break;
						}
						if (!this.gc.testMe && this.ContainsNearbyChunksAgents(agent2))
						{
							flag2 = false;
							break;
						}
					}
					if (!flag2)
					{
						bool flag3 = false;
						for (int k = 0; k < playerAgentList2.Count; k++)
						{
							Agent agent3 = playerAgentList2[k];
							if (this.InFastAIBounds(agent3))
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3)
						{
							this.slowAIWait = num;
						}
					}
				}
				else if (!this.gc.coopMode && !this.gc.fourPlayerMode)
				{
					if (this.agent.agentActive)
					{
						flag2 = false;
					}
					else if (Vector2.Distance(this.agent.curPosition, this.gc.playerAgent.curPosition) > 16f)
					{
						if (this.gc.testMe)
						{
							flag2 = true;
						}
						else if (!this.ContainsNearbyChunksAgents(this.gc.playerAgent))
						{
							flag2 = true;
						}
					}
					if (!flag2 && !this.InFastAIBounds(this.gc.playerAgent))
					{
						this.slowAIWait = num;
					}
				}
				else if (this.gc.coopMode && this.gc.loadComplete)
				{
					if (this.agent.agentActive)
					{
						flag2 = false;
					}
					else
					{
						flag2 = true;
						if (flag2)
						{
							flag2 = Vector2.Distance(this.agent.curPosition, this.gc.playerAgent.curPosition) > 16f && (this.gc.testMe || !this.ContainsNearbyChunksAgents(this.gc.playerAgent));
						}
						if (flag2)
						{
							flag2 = Vector2.Distance(this.agent.curPosition, this.gc.playerAgent2.curPosition) > 16f && (this.gc.testMe || !this.ContainsNearbyChunksAgents(this.gc.playerAgent2));
						}
					}
					if (!flag2 && !this.InFastAIBounds(this.gc.playerAgent) && !this.InFastAIBounds(this.gc.playerAgent2))
					{
						this.slowAIWait = num;
					}
				}
				else if (this.gc.fourPlayerMode && this.gc.loadComplete)
				{
					if (this.agent.agentActive)
					{
						flag2 = false;
					}
					else
					{
						flag2 = true;
						if (flag2)
						{
							flag2 = Vector2.Distance(this.agent.curPosition, this.gc.playerAgent.curPosition) > 16f && (this.gc.testMe || !this.ContainsNearbyChunksAgents(this.gc.playerAgent));
						}
						if (flag2)
						{
							flag2 = Vector2.Distance(this.agent.curPosition, this.gc.playerAgent2.curPosition) > 16f && (this.gc.testMe || !this.ContainsNearbyChunksAgents(this.gc.playerAgent2));
						}
						if (flag2)
						{
							flag2 = Vector2.Distance(this.agent.curPosition, this.gc.playerAgent3.curPosition) > 16f && (this.gc.testMe || !this.ContainsNearbyChunksAgents(this.gc.playerAgent3));
						}
						if (flag2 && !this.gc.sessionDataBig.threePlayer)
						{
							flag2 = Vector2.Distance(this.agent.curPosition, this.gc.playerAgent4.curPosition) > 16f && (this.gc.testMe || !this.ContainsNearbyChunksAgents(this.gc.playerAgent4));
						}
						if (!flag2 && !this.InFastAIBounds(this.gc.playerAgent) && !this.InFastAIBounds(this.gc.playerAgent2) && !this.InFastAIBounds(this.gc.playerAgent3) && !this.gc.sessionDataBig.threePlayer && !this.InFastAIBounds(this.gc.playerAgent4))
						{
							this.slowAIWait = num;
						}
					}
				}
				if (flag2 && this.agent.gang != 0 && this.gc.loadCompleteReally)
				{
					for (int l = 0; l < this.agent.gangMembers.Count; l++)
					{
						Agent agent4 = this.agent.gangMembers[l];
						if (agent4.agentID != this.agent.agentID && agent4.brain.active && agent4.gang == this.agent.gang)
						{
							flag2 = false;
							break;
						}
					}
				}
				if (flag2 && this.agent.defaultGoalCode == goalType.Investigate)
				{
					flag2 = false;
				}
				if (this.activeNextUpdate)
				{
					this.activeNextUpdate = false;
					flag2 = false;
				}
				if (this.agent.attackTarget)
				{
					bool flag4 = false;
					for (int m = 0; m < this.gc.agentList.Count; m++)
					{
						Agent agent5 = this.gc.agentList[m];
						if ((agent5.jobCode == jobType.Attack || agent5.mostRecentGoalCode == goalType.Battle || agent5.mostRecentGoalCode == goalType.Flee) && agent5.assignedAgent == this.agent)
						{
							flag2 = false;
							flag4 = true;
							break;
						}
					}
					if (!flag4)
					{
						this.agent.attackTarget = false;
					}
				}
				if (this.gc.streamingWorld && this.gc.streamingWorldController.quickLoadChunks)
				{
					flag2 = true;
				}
				if (this.agent.fakeNotActiveStreaming)
				{
					flag2 = true;
				}
				if (flag2 && !this.agent.killerRobot && !this.agent.outOfControl && !this.chunkStatic && this.agent.pathing == 0 && !this.agent.mechEmpty)
				{
					this.agent.SetBrainActive(false);
					this.slowAIWait = 0;
					if (this.gc.serverPlayer && this.collidersEnabled && this.agent.rb.velocity.magnitude <= 17f && !this.agent.frozen)
					{
						this.TurnOffCollision();
					}
				}
				else
				{
					if (!this.collidersEnabled)
					{
						this.TurnOnCollision();
					}
					if (!this.agent.dead && !this.agent.frozen && !this.agent.hasGettingBitByAgent && !this.agent.chargingForward && !this.agent.oma.hidden && !this.agent.oma.mindControlled)
					{
						this.agent.SetBrainActive(true);
						this.agent.canWarn = null;
						this.agent.canWarnBestDist = 100000f;
						this.agent.curChunk = this.agent.curTileData.chunkID;
						this.agent.curOwnerTile = this.agent.curTileData.owner;
						if (this.slowAIWait > 0 && !this.agent.notMovedSinceLastAIUpdate)
						{
							this.agent.curTileData = this.gc.tileInfo.GetTileDataAndNearWater(this.agent, this.agent.curPosition);
						}
						if (this.brain.Goals.Count == 0)
						{
							Goal goal = new Goal();
							this.brain.Goals.Add(goal);
						}
						if (!this.gc.cinematic)
						{
							try
							{
								List<Agent> lastSawAgentList = this.gc.lastSawAgentList;
								for (int n = 0; n < lastSawAgentList.Count; n++)
								{
									Agent agent6 = lastSawAgentList[n];
									if (agent6.agentID != this.agent.agentID)
									{
										this.agent.relationships.LastSaw(agent6);
									}
								}
							}
							catch
							{
							}
						}
						if (this.agent.losCheckAtIntervals && this.agent.isPlayer == 0)
						{
							this.agent.losCheckAtIntervalsTime++;
							if (this.agent.losCheckAtIntervalsTime > 8)
							{
								if (this.agent.agentName == "Hobo")
								{
									this.agent.losCheckAtIntervalsTime = 0;
									if (!this.agent.hasEmployer)
									{
										List<Item> moneyList = this.gc.moneyList;
										for (int num4 = 0; num4 < moneyList.Count; num4++)
										{
											Item item = moneyList[num4];
											if (!item.fellInHole && item.curTileData.prison == this.agent.curTileData.prison && !item.dontStealFromGround && (this.agent.curTileData.prison <= 0 || this.agent.curTileData.chunkID == item.curTileData.chunkID) && !this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, item.curTileData) && this.agent.curPosX - 5f < item.curPosition.x && this.agent.curPosX + 5f > item.curPosition.x && this.agent.curPosY - 5f < item.curPosition.y && this.agent.curPosY + 5f > item.curPosition.y && this.agent.movement.HasLOSObjectNormal(item))
											{
												this.agent.SetPreviousDefaultGoal(this.agent.defaultGoal);
												this.agent.SetDefaultGoal("GoGet");
												this.agent.SetGoGettingTarget(item);
												this.agent.stoleStuff = true;
												break;
											}
										}
									}
								}
								else if (this.agent.agentName == "Cannibal")
								{
									this.agent.losCheckAtIntervalsTime = 0;
									if (!this.agent.hasEmployer || this.agent.health <= 15f)
									{
										List<Agent> deadAgentList = this.gc.deadAgentList;
										for (int num5 = 0; num5 < deadAgentList.Count; num5++)
										{
											Agent agent7 = deadAgentList[num5];
											try
											{
												if (agent7.dead && !agent7.resurrect && !agent7.ghost && !agent7.disappeared && !agent7.inhuman && !agent7.cantCannibalize && !agent7.hasGettingBitByAgent && this.agent.prisoner == agent7.prisoner && this.agent.slaveOwners.Count == 0 && (this.agent.prisoner <= 0 || this.agent.curTileData.chunkID == agent7.curTileData.chunkID) && (!(agent7.agentName == "Cannibal") || !agent7.KnockedOut()) && !agent7.arrested && !agent7.invisible && !this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, agent7.curTileData) && this.agent.curPosX - 5f < agent7.curPosX && this.agent.curPosX + 5f > agent7.curPosX && this.agent.curPosY - 5f < agent7.curPosY && this.agent.curPosY + 5f > agent7.curPosY && this.agent.movement.HasLOSAgent(agent7) && agent7.fire == null)
												{
													this.agent.SetPreviousDefaultGoal(this.agent.defaultGoal);
													this.agent.SetDefaultGoal("Cannibalize");
													this.agent.SetCannibalizingTarget(agent7);
													this.agent.losCheckAtIntervals = false;
													break;
												}
											}
											catch
											{
												string text = "Cannibalize Error: ";
												Agent agent8 = this.agent;
												string text2 = ((agent8 != null) ? agent8.ToString() : null);
												string text3 = " - ";
												Agent agent9 = agent7;
												Debug.LogError(text + text2 + text3 + ((agent9 != null) ? agent9.ToString() : null));
											}
										}
									}
								}
							}
							if (this.agent.losCheckAtIntervalsTime > 9)
							{
								if (this.agent.agentName == "Thief" && !this.thiefNoSteal)
								{
									this.agent.losCheckAtIntervalsTime = 0;
									if (!this.agent.hasEmployer)
									{
										List<Agent> lastSawAgentList2 = this.gc.lastSawAgentList;
										for (int num6 = 0; num6 < this.agent.losCheckAtIntervalsList.Count; num6++)
										{
											Agent agent10 = this.agent.losCheckAtIntervalsList[num6];
											Relationship relationship = this.agent.relationships.GetRelationship(agent10);
											if (relationship.distance < 4f && !agent10.statusEffects.hasTrait("HonorAmongThieves") && !agent10.statusEffects.hasTrait("HonorAmongThieves2") && !agent10.mechEmpty && !agent10.killerRobot && !agent10.butlerBot && !agent10.objectAgent && relationship.relTypeCode != relStatus.Aligned && relationship.relTypeCode != relStatus.Loyal && relationship.relTypeCode != relStatus.Friendly && relationship.relTypeCode != relStatus.Hostile && this.agent.slaveOwners.Count == 0 && this.agent.prisoner == agent10.prisoner && !agent10.invisible && !agent10.disappeared && (this.agent.prisoner <= 0 || this.agent.curTileData.chunkID == agent10.curTileData.chunkID) && !agent10.hasGettingArrestedByAgent && !this.agent.hectoredAgents.Contains(agent10.agentID) && !this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, agent10.curTileData))
											{
												this.agent.SetDefaultGoal("Steal");
												this.agent.SetStealingFromAgent(agent10);
												this.agent.hectoredAgents.Add(agent10.agentID);
												this.agent.losCheckAtIntervals = false;
												this.agent.noEnforcerAlert = true;
												this.agent.oma.mustBeGuilty = true;
												break;
											}
										}
									}
								}
								else if (this.agent.agentName == "Vampire")
								{
									this.agent.losCheckAtIntervalsTime = 0;
									if (!this.agent.hasEmployer || this.agent.health <= 15f)
									{
										List<Agent> lastSawAgentList3 = this.gc.lastSawAgentList;
										for (int num7 = 0; num7 < this.agent.losCheckAtIntervalsList.Count; num7++)
										{
											Agent agent11 = this.agent.losCheckAtIntervalsList[num7];
											Relationship relationship2 = this.agent.relationships.GetRelationship(agent11);
											if (relationship2.distance < 5f && relationship2.relTypeCode != relStatus.Aligned && relationship2.relTypeCode != relStatus.Loyal && relationship2.relTypeCode != relStatus.Friendly && relationship2.relTypeCode != relStatus.Hostile && agent11.agentName != "Vampire" && !agent11.hasGettingBitByAgent && !agent11.mechEmpty && !agent11.mechFilled && !agent11.objectAgent && !agent11.dizzy && (agent11.localPlayer || agent11.isPlayer == 0) && this.agent.prisoner == agent11.prisoner && !agent11.invisible && this.agent.slaveOwners.Count == 0 && (this.agent.prisoner <= 0 || this.agent.curTileData.chunkID == agent11.curTileData.chunkID) && !agent11.hasGettingArrestedByAgent && !this.agent.hectoredAgents.Contains(agent11.agentID) && !this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, agent11.curTileData) && !agent11.dead && !agent11.ghost && !agent11.hologram && !agent11.disappeared && !agent11.inhuman && !agent11.beast && !agent11.zombified)
											{
												this.agent.SetPreviousDefaultGoal(this.agent.defaultGoal);
												this.agent.SetDefaultGoal("Bite");
												this.agent.hectoredAgents.Add(agent11.agentID);
												this.agent.SetBitingTarget(agent11);
												this.agent.losCheckAtIntervals = false;
												this.agent.noEnforcerAlert = true;
												this.agent.oma.mustBeGuilty = true;
												this.agent.oma.hasAttacked = true;
												break;
											}
										}
									}
								}
								this.agent.losCheckAtIntervalsList.Clear();
							}
						}
						if (this.gc.loadComplete)
						{
							this.GoalArbitrate();
							this.brain.Goals[0].Process();
						}
					}
					else if (this.agent.oma.hidden)
					{
						this.agent.SetBrainActive(true);
						if (this.brain.Goals.Count == 0)
						{
							Goal goal2 = new Goal();
							this.brain.Goals.Add(goal2);
						}
						try
						{
							List<Agent> lastSawAgentList4 = this.gc.lastSawAgentList;
							for (int num8 = 0; num8 < lastSawAgentList4.Count; num8++)
							{
								Agent agent12 = lastSawAgentList4[num8];
								if (agent12.agentID != this.agent.agentID)
								{
									this.agent.relationships.LastSaw(agent12);
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			if (!this.agent.fakeNotActiveStreaming)
			{
				if (this.brain.active && !this.gc.cinematic)
				{
					if (this.agent.loud && !this.agent.ghost && this.agent.rb.velocity.magnitude > 2f && this.gc.serverPlayer)
					{
						this.gc.spawnerMain.SpawnNoise(this.agent.curPosition, 0.5f, this.agent, "Normal", this.agent);
					}
					if (this.agent.isMayor)
					{
						List<Agent> playerAgentList3 = this.gc.playerAgentList;
						for (int num9 = 0; num9 < playerAgentList3.Count; num9++)
						{
							Agent agent13 = playerAgentList3[num9];
							agent13.distanceFromMayor = Vector2.Distance(agent13.curPosition, this.agent.curPosition);
							agent13.hasLosMayor = agent13.movement.HasLOSAgent360(this.agent);
						}
					}
					if (this.gc.serverPlayer && this.agent.oma.hidden && this.agent.isPlayer == 0)
					{
						List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
						for (int num10 = 0; num10 < activeBrainAgentList.Count; num10++)
						{
							Agent agent14 = activeBrainAgentList[num10];
							if (this.agent.agentID != agent14.agentID && !agent14.dead && !agent14.ghost && !agent14.invisible && this.agent.prisoner == agent14.prisoner)
							{
								Relationship relationship3 = this.agent.relationships.GetRelationship(agent14);
								if (agent14.isPlayer != 0 && Vector2.Distance(agent14.curPosition, this.agent.curPosition) < 3f && this.agent.movement.HasLOSObject360(agent14) && (agent14.bigQuest == "MechPilot" || ((!(this.agent.agentName == "Thief") || !agent14.statusEffects.hasTrait("HonorAmongThieves")) && (!(this.agent.agentName == "Thief") || !agent14.statusEffects.hasTrait("HonorAmongThieves2")) && (!(this.agent.agentName == "Cannibal") || relationship3.relTypeCode == relStatus.Hostile) && relationship3.relTypeCode != relStatus.Aligned && relationship3.relTypeCode != relStatus.Loyal && relationship3.relTypeCode != relStatus.Friendly)))
								{
									Manhole manhole = (Manhole)this.agent.hiddenInObject;
									this.agent.statusEffects.BecomeNotHidden();
									if (agent14.underBox)
									{
										relationship3.sawUnderBox = true;
									}
									if (this.agent.agentName == "Thief")
									{
										this.agent.SetDefaultGoal("Steal");
										this.agent.SetStealingFromAgent(agent14);
									}
									else
									{
										this.agent.relationships.AddRelHate(agent14, 5);
									}
									this.agent.movement.RotateToObjectTr(agent14);
									if (manhole != null)
									{
										this.agent.jumpDirection = agent14.tr.position - this.tr.position;
										this.agent.jumpSpeed = 8f;
										this.agent.pathing = 1;
										this.agent.SetFinalDestPosition(agent14.curPosition);
										this.agent.SetFinalDestObject(agent14);
										this.agent.noEnforcerAlert = true;
										this.agent.oma.mustBeGuilty = true;
										this.agent.Jump();
										manhole.HoleAppear();
									}
								}
							}
						}
					}
				}
				if (this.agent.oma.mindControlled && this.agent.mindControlAgent != null && this.agent.mindControlAgent.localPlayer && Vector2.Distance(this.agent.tr.position, this.agent.mindControlAgent.tr.position) > 13.44f)
				{
					this.agent.relationships.StopMindControl();
				}
				if (this.agent.slaveOwners.Count > 0 && !this.agent.teleporting && !this.agent.justTeleportedLonger && !this.agent.FellInHole() && !this.gc.cinematic)
				{
					float num11 = 10000f;
					List<Agent> slaveOwners = this.agent.slaveOwners;
					for (int num12 = 0; num12 < slaveOwners.Count; num12++)
					{
						Agent agent15 = slaveOwners[num12];
						if (this.agent.tr != null && agent15.tr != null)
						{
							float num13 = Vector2.Distance(this.agent.tr.position, agent15.tr.position);
							if (num13 < num11 && !agent15.teleporting && !agent15.justTeleportedLonger)
							{
								num11 = num13;
							}
						}
					}
					if (num11 > 17f && num11 != 10000f)
					{
						if (this.agent.inventory.HasItem("SlaveHelmet"))
						{
							if (this.agent.statusEffects.hasStatusEffect("Resurrection"))
							{
								for (int num14 = 0; num14 < slaveOwners.Count; num14++)
								{
									this.agent.relationships.SetRel(slaveOwners[num14], "Hateful");
									this.agent.relationships.SetRelHate(slaveOwners[num14], 5);
								}
								if (this.agent.agentName == "Slave")
								{
									this.agent.SetDefaultGoal("WanderFar");
								}
							}
							this.agent.DestroySlaveHelmetRemote(this.agent.inventory.FindItem("SlaveHelmet").tiedToItemCode);
							this.agent.inventory.DestroyItem(this.agent.inventory.FindItem("SlaveHelmet"));
						}
						if (slaveOwners.Count > 0)
						{
							this.agent.lastHitByAgent = slaveOwners[0];
							this.agent.justHitByAgent2 = slaveOwners[0];
							this.agent.deathKiller = slaveOwners[0].agentName;
						}
						this.agent.zombieWhenDead = false;
						if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
						{
							this.agent.objectMult.CallRpcChangeHealthFromServer(-200);
						}
						else
						{
							this.agent.statusEffects.ChangeHealth(-200f);
						}
						if (this.agent.slaveOwners.Count > 0)
						{
							if (this.agent.statusEffects.hasStatusEffect("Resurrection"))
							{
								this.agent.relationships.SetRel(this.agent.slaveOwners[0], "Hateful");
								this.agent.relationships.SetRelHate(this.agent.slaveOwners[0], 5);
								this.agent.inventory.UnequipArmorHead();
							}
							else
							{
								string text4 = "Slave Helmet Explosion 1: ";
								Agent agent16 = this.agent;
								string text5 = ((agent16 != null) ? agent16.ToString() : null);
								string text6 = " - ";
								Agent agent17 = this.agent.slaveOwners[0];
								Debug.Log(text4 + text5 + text6 + ((agent17 != null) ? agent17.ToString() : null));
								if (this.agent.slaveOwners[0].statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (this.agent.slaveOwners[0].oma.superSpecialAbility && this.agent.slaveOwners[0].agentName == "Slavemaster"))
								{
									this.gc.spawnerMain.SpawnExplosion(this.agent.slaveOwners[0], this.agent.tr.position, "Big", true);
								}
								else
								{
									this.gc.spawnerMain.SpawnExplosion(this.agent.slaveOwners[0], this.agent.tr.position, "Normal", true);
								}
							}
							this.agent.ClearSlaveOwners();
							this.gc.playerAgent.objectMult.ChangeSlaveOwners(this.agent);
						}
					}
				}
			}
		}
		this.agent.previousActiveState = this.agent.brain.active;
		this.agent.previousPosition = this.agent.curPosition;
		this.agent.previousPreviousAngle = this.agent.previousAngle;
		this.agent.previousAngle = this.agent.curAngle;
		this.agent.justGotUp = false;
	}

	public IEnumerator NearbyChecks()
	{
		for (;;)
		{
			if (this.gc.loadComplete)
			{
				this.agent.nearbyChunks.Clear();
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					this.gc.playerAgent2.nearbyChunks.Clear();
					if (this.gc.fourPlayerMode)
					{
						this.gc.playerAgent3.nearbyChunks.Clear();
						if (!this.gc.sessionDataBig.threePlayer)
						{
							this.gc.playerAgent4.nearbyChunks.Clear();
						}
					}
				}
				else if (this.gc.multiplayerMode)
				{
					List<Agent> playerAgentList = this.gc.playerAgentList;
					for (int i = 0; i < playerAgentList.Count; i++)
					{
						Agent agent = playerAgentList[i];
						if (agent != null && agent.agentID != this.agent.agentID)
						{
							agent.nearbyChunks.Clear();
						}
					}
				}
				this.nearbyChunksObjects.Clear();
				if (!this.gc.testMe)
				{
					this.nearbyChunksObjects1 = -1;
					this.nearbyChunksObjects2 = -1;
					this.nearbyChunksObjects3 = -1;
					this.nearbyChunksObjects4 = -1;
					this.nearbyChunksObjects5 = -1;
					this.nearbyChunksObjects6 = -1;
					this.nearbyChunksObjects7 = -1;
					this.nearbyChunksObjects8 = -1;
					this.nearbyChunksObjects9 = -1;
					this.nearbyChunksObjects10 = -1;
					this.nearbyChunksObjects11 = -1;
					this.nearbyChunksObjects12 = -1;
					this.nearbyChunksObjects13 = -1;
					this.nearbyChunksObjects14 = -1;
					this.nearbyChunksObjects15 = -1;
					this.nearbyChunksObjects16 = -1;
					this.nearbyChunksObjects17 = -1;
					this.nearbyChunksObjects18 = -1;
					this.DoObjectChecks(this.agent);
					if (this.gc.coopMode || this.gc.fourPlayerMode)
					{
						this.DoObjectChecks(this.gc.playerAgent2);
						if (this.gc.fourPlayerMode)
						{
							this.DoObjectChecks(this.gc.playerAgent3);
							if (!this.gc.sessionDataBig.threePlayer)
							{
								this.DoObjectChecks(this.gc.playerAgent4);
							}
						}
					}
					else if (this.gc.multiplayerMode)
					{
						if (this.gc.serverPlayer)
						{
							List<Agent> playerAgentList2 = this.gc.playerAgentList;
							for (int j = 0; j < playerAgentList2.Count; j++)
							{
								Agent agent2 = this.gc.playerAgentList[j];
								if (agent2 != null && agent2.agentID != this.agent.agentID)
								{
									this.DoObjectChecks(agent2);
								}
							}
						}
						else if (this.gc.playerAgent.finishedLevel)
						{
							this.DoObjectChecks(this.gc.cameraScript.playerAgent);
						}
						else
						{
							this.DoObjectChecks(this.gc.playerAgent);
						}
					}
					for (int k = 0; k < this.gc.firesList.Count; k++)
					{
						Fire fire = this.gc.firesList[k];
						try
						{
							if (fire.objectReal != null)
							{
								this.SetNearbyChunksObjects(fire.objectReal.startingChunk);
							}
							else if (fire.agent != null)
							{
								this.SetNearbyChunksObjects(fire.agent.curChunk);
							}
						}
						catch
						{
							string text = "NearbyChecks error updating fire: ";
							Fire fire2 = fire;
							Debug.LogError(text + ((fire2 != null) ? fire2.ToString() : null));
						}
					}
				}
				if (this.gc.loadCompleteReally)
				{
					List<ObjectReal> objectRealList = this.gc.objectRealList;
					for (int l = 0; l < objectRealList.Count; l++)
					{
						ObjectReal objectReal = objectRealList[l];
						try
						{
							bool flag = objectReal.ora._destroyed;
							if (!this.gc.serverPlayer)
							{
								flag = objectReal.destroyed;
							}
							if (!objectReal.collidersDontDisappear && !flag)
							{
								if (this.ContainsNearbyChunksObjects(objectReal) || this.chunkStatic || !this.levelTypeNormal || objectReal.isQuestObject)
								{
									if (!objectReal.activeObject || !objectReal.setInitialActiveness)
									{
										if (objectReal.hasHitbox)
										{
											objectReal.objectHitbox.enabled = true;
										}
										if (objectReal.lightTemp != null)
										{
											objectReal.lightTemp.animator.enabled = true;
										}
										if (objectReal.rb != null)
										{
											objectReal.activeObject = true;
											if (objectReal.simulatedRb)
											{
												objectReal.SimulateRb(true, false);
											}
											else
											{
												objectReal.SimulateRb(false, false);
											}
										}
										if (objectReal.hasDanger)
										{
											objectReal.danger.dangerCollider.enabled = true;
										}
										if (objectReal.dangerHelper != null && objectReal.dangerHelper.hasDanger)
										{
											objectReal.dangerHelper.danger.dangerCollider.enabled = true;
										}
										if (objectReal.myParticleSystem != null && objectReal.ora.hasParticleEffect)
										{
											objectReal.myParticleSystem.emission.enabled = true;
										}
										objectReal.setInitialActiveness = true;
										this.gc.objectRealListActive.Add(objectReal);
									}
									objectReal.activeObject = true;
								}
								else
								{
									if (objectReal.activeObject || !objectReal.setInitialActiveness)
									{
										if (objectReal.hasHitbox && !objectReal.beingAttacked)
										{
											objectReal.objectHitbox.enabled = false;
										}
										if (objectReal.lightTemp != null)
										{
											objectReal.lightTemp.animator.enabled = false;
										}
										if (objectReal.rb != null)
										{
											objectReal.activeObject = false;
											objectReal.SimulateRb(false, false);
										}
										if (objectReal.hasDanger)
										{
											objectReal.danger.dangerCollider.enabled = false;
										}
										if (objectReal.dangerHelper != null && objectReal.dangerHelper.hasDanger)
										{
											objectReal.dangerHelper.danger.dangerCollider.enabled = false;
										}
										if (objectReal.myParticleSystem != null)
										{
											objectReal.myParticleSystem.emission.enabled = false;
										}
										objectReal.setInitialActiveness = true;
										objectReal.onCamera = false;
										this.gc.objectRealListActive.Remove(objectReal);
									}
									objectReal.activeObject = false;
								}
							}
							else if (objectReal.collidersDontDisappear)
							{
								if (!flag)
								{
									if (this.ContainsNearbyChunksObjects(objectReal) || this.chunkStatic || !this.levelTypeNormal || objectReal.isQuestObject)
									{
										if (!objectReal.collidersDontDisappearActiveObject)
										{
											objectReal.collidersDontDisappearActiveObject = true;
											if (objectReal.simulatedRb)
											{
												objectReal.SimulateRb(true, false);
											}
											else
											{
												objectReal.SimulateRb(false, false);
											}
											if (objectReal.hasDanger)
											{
												objectReal.danger.dangerCollider.enabled = true;
											}
											if (objectReal.dangerHelper != null && objectReal.dangerHelper.hasDanger)
											{
												objectReal.dangerHelper.danger.dangerCollider.enabled = true;
											}
											this.gc.objectRealListActive.Add(objectReal);
										}
									}
									else if (objectReal.collidersDontDisappearActiveObject)
									{
										objectReal.collidersDontDisappearActiveObject = false;
										if (objectReal.rb != null)
										{
											objectReal.SimulateRb(false, false);
										}
										if (objectReal.hasDanger)
										{
											objectReal.danger.dangerCollider.enabled = false;
										}
										if (objectReal.dangerHelper != null && objectReal.dangerHelper.hasDanger)
										{
											objectReal.dangerHelper.danger.dangerCollider.enabled = false;
										}
										objectReal.onCamera = false;
										this.gc.objectRealListActive.Remove(objectReal);
									}
									if (!objectReal.activeObject)
									{
										objectReal.activeObject = true;
									}
								}
								else if (objectReal.activeObject)
								{
									objectReal.activeObject = false;
								}
							}
						}
						catch
						{
							string text2 = "NearbyChecks error updating object: ";
							ObjectReal objectReal2 = objectReal;
							Debug.LogError(text2 + ((objectReal2 != null) ? objectReal2.ToString() : null));
						}
					}
				}
				if (!this.agent.checkedRogueVision && this.gc.loadComplete)
				{
					if (this.gc.challenges.Contains("RogueVision") && this.gc.levelType != "HomeBase")
					{
						this.agent.hasRogueVision = true;
					}
					this.agent.checkedRogueVision = true;
				}
				if (this.agent.hasRogueVision)
				{
					try
					{
						this.RogueVisionChecks();
					}
					catch
					{
						Debug.LogError("RogueVisionChecks Error");
					}
					yield return new WaitForSeconds(0.1f);
				}
				else
				{
					yield return new WaitForSeconds(0.4f);
				}
			}
			else
			{
				yield return null;
			}
		}
		yield break;
	}

	public bool ContainsNearbyChunksAgents(Agent otherAgent)
	{
		List<int> nearbyChunks = otherAgent.nearbyChunks;
		for (int i = 0; i < nearbyChunks.Count; i++)
		{
			if (nearbyChunks[i] == this.agent.curChunk)
			{
				return true;
			}
		}
		return false;
	}

	public bool InFastAIBounds(Agent myPlayer)
	{
		return myPlayer.curPosX > this.agent.curPosX - 13f && myPlayer.curPosX < this.agent.curPosX + 13f && myPlayer.curPosY > this.agent.curPosY - 10f && myPlayer.curPosY < this.agent.curPosY + 10f;
	}

	public void SetNearbyChunksObjects(int myChunkID)
	{
		if (this.nearbyChunksObjects1 == -1 || this.nearbyChunksObjects1 == myChunkID)
		{
			this.nearbyChunksObjects1 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects2 == -1 || this.nearbyChunksObjects2 == myChunkID)
		{
			this.nearbyChunksObjects2 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects3 == -1 || this.nearbyChunksObjects3 == myChunkID)
		{
			this.nearbyChunksObjects3 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects4 == -1 || this.nearbyChunksObjects4 == myChunkID)
		{
			this.nearbyChunksObjects4 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects5 == -1 || this.nearbyChunksObjects5 == myChunkID)
		{
			this.nearbyChunksObjects5 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects6 == -1 || this.nearbyChunksObjects6 == myChunkID)
		{
			this.nearbyChunksObjects6 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects7 == -1 || this.nearbyChunksObjects7 == myChunkID)
		{
			this.nearbyChunksObjects7 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects8 == -1 || this.nearbyChunksObjects8 == myChunkID)
		{
			this.nearbyChunksObjects8 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects9 == -1 || this.nearbyChunksObjects9 == myChunkID)
		{
			this.nearbyChunksObjects9 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects10 == -1 || this.nearbyChunksObjects10 == myChunkID)
		{
			this.nearbyChunksObjects10 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects11 == -1 || this.nearbyChunksObjects11 == myChunkID)
		{
			this.nearbyChunksObjects11 = myChunkID;
			return;
		}
		if (this.nearbyChunksObjects12 == -1 || this.nearbyChunksObjects12 == myChunkID)
		{
			this.nearbyChunksObjects12 = myChunkID;
			return;
		}
		if (this.gc.fourPlayerMode)
		{
			if (this.nearbyChunksObjects13 == -1 || this.nearbyChunksObjects13 == myChunkID)
			{
				this.nearbyChunksObjects13 = myChunkID;
				return;
			}
			if (this.nearbyChunksObjects14 == -1 || this.nearbyChunksObjects14 == myChunkID)
			{
				this.nearbyChunksObjects14 = myChunkID;
				return;
			}
			if (this.nearbyChunksObjects15 == -1 || this.nearbyChunksObjects15 == myChunkID)
			{
				this.nearbyChunksObjects15 = myChunkID;
				return;
			}
			if (this.nearbyChunksObjects16 == -1 || this.nearbyChunksObjects16 == myChunkID)
			{
				this.nearbyChunksObjects16 = myChunkID;
				return;
			}
			if (this.nearbyChunksObjects17 == -1 || this.nearbyChunksObjects17 == myChunkID)
			{
				this.nearbyChunksObjects17 = myChunkID;
				return;
			}
			if (this.nearbyChunksObjects18 == -1 || this.nearbyChunksObjects18 == myChunkID)
			{
				this.nearbyChunksObjects18 = myChunkID;
				return;
			}
		}
	}

	public bool ContainsNearbyChunksObjects(PlayfieldObject myObject)
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].curPosX <= myObject.curPosition.x + 16f && this.gc.playerAgentList[i].curPosX >= myObject.curPosition.x - 16f && this.gc.playerAgentList[i].curPosY <= myObject.curPosition.y + 16f && this.gc.playerAgentList[i].curPosY >= myObject.curPosition.y - 16f)
			{
				return true;
			}
		}
		return false;
	}

	public void RogueVisionChecks()
	{
		List<Agent> agentList = this.gc.agentList;
		List<Agent> list = new List<Agent>();
		bool flag = false;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			list.Add(this.gc.playerAgentList[i]);
			if (this.gc.playerAgentList[i].mindControlling && this.gc.playerAgentList[i].localPlayer)
			{
				flag = true;
			}
		}
		if (flag)
		{
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				if (this.gc.agentList[j].oma.mindControlled && this.gc.agentList[j].mindControlAgent != null && this.gc.agentList[j].mindControlAgent.localPlayer)
				{
					list.Add(this.gc.agentList[j]);
				}
			}
		}
		int num = 0;
		if (this.gc.multiplayerMode && this.gc.playerAgent.finishedLevel)
		{
			int k = 0;
			while (k < list.Count)
			{
				if (this.gc.cameraScript.playerAgent == list[k])
				{
					num = k;
					if (!list[k].hasRogueVision)
					{
						if (this.gc.lightingType == "Full")
						{
							list[k].rogueLight.gameObject.SetActive(true);
						}
						list[k].hasRogueVision = true;
						break;
					}
					break;
				}
				else
				{
					k++;
				}
			}
		}
		for (int l = 0; l < agentList.Count; l++)
		{
			try
			{
				if (agentList[l].onCamera)
				{
					bool flag2 = false;
					for (int m = 0; m < list.Count; m++)
					{
						if (list[m].localPlayer || list[m].oma.mindControlled || (num == m && this.gc.playerAgent.finishedLevel))
						{
							if (agentList[l].dead)
							{
								if (agentList[l].isPlayer == 0)
								{
									if (list[m].movement.HasLOSObject360(agentList[l]) || agentList[l].oma.mindControlled)
									{
										agentList[l].rogueVisionSeenDead = true;
										agentList[l].rogueVisionSeen = true;
										flag2 = true;
										agentList[l].brainUpdate.RogueVisionVisible();
									}
									else if (!agentList[l].rogueVisionSeenDead && !flag2)
									{
										agentList[l].brainUpdate.RogueVisionInvisible();
									}
								}
							}
							else if (agentList[l].isPlayer == 0 && agentList[l].brain.active)
							{
								if (list[m].movement.HasLOSObject360(agentList[l]) || agentList[l].oma.mindControlled)
								{
									flag2 = true;
									agentList[l].rogueVisionSeen = true;
									agentList[l].brainUpdate.RogueVisionVisible();
								}
								else if (!flag2)
								{
									agentList[l].brainUpdate.RogueVisionInvisible();
								}
							}
						}
					}
				}
			}
			catch
			{
				string text = "RogueVisionChecks agent error: ";
				Agent agent = agentList[l];
				Debug.LogError(text + ((agent != null) ? agent.ToString() : null));
			}
		}
		List<Item> itemList = this.gc.itemList;
		for (int n = 0; n < itemList.Count; n++)
		{
			try
			{
				Item item = itemList[n];
				if (item.onCamera)
				{
					bool flag3 = false;
					for (int num2 = 0; num2 < list.Count; num2++)
					{
						if (list[num2].localPlayer || list[num2].oma.mindControlled || num == num2)
						{
							if (list[num2].movement.HasLOSObject360(item))
							{
								flag3 = true;
								itemList[n].rogueVisionSeen = true;
								if (item.rogueVisionInvisible)
								{
									item.rogueVisionInvisible = false;
									item.itemImageReal.GetComponent<MeshRenderer>().enabled = true;
									if (!item.invItem.noShadow)
									{
										item.shadowTr.GetComponent<MeshRenderer>().enabled = true;
									}
									if (item.lightTemp != null)
									{
										item.lightTemp.GetComponent<MeshRenderer>().enabled = true;
									}
									if (item.lightReal != null)
									{
										item.lightReal.gameObject.SetActive(true);
									}
								}
							}
							else if (!flag3 && !item.rogueVisionInvisible)
							{
								item.rogueVisionInvisible = true;
								item.itemImageReal.GetComponent<MeshRenderer>().enabled = false;
								item.shadowTr.GetComponent<MeshRenderer>().enabled = false;
								if (item.lightTemp != null)
								{
									item.lightTemp.GetComponent<MeshRenderer>().enabled = false;
								}
								if (item.lightReal != null)
								{
									item.lightReal.gameObject.SetActive(false);
								}
							}
						}
					}
				}
			}
			catch
			{
				string text2 = "RogueVisionChecks item error: ";
				Item item2 = itemList[n];
				Debug.LogError(text2 + ((item2 != null) ? item2.ToString() : null));
			}
		}
		List<Bullet> bulletList = this.gc.bulletList;
		for (int num3 = 0; num3 < bulletList.Count; num3++)
		{
			try
			{
				bool flag4 = false;
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					if (list[num4].localPlayer || list[num4].oma.mindControlled || num == num4)
					{
						Bullet bullet = bulletList[num3];
						bool flag5 = false;
						if (bullet.agent != null && !bullet.agent.rogueVisionInvisible)
						{
							flag5 = true;
						}
						if (bullet.bulletType != bulletStatus.Fire)
						{
							if (((list[num4].movement.HasLOSObject360(bullet) && !flag4) || flag5) && !bullet.fakeDestroyed)
							{
								flag4 = true;
								bulletList[num3].rogueVisionSeen = true;
								bullet.rogueVisionInvisible = false;
								bullet.spr.GetComponent<MeshRenderer>().enabled = true;
								if (bullet.lightTemp != null)
								{
									bullet.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = true;
								}
								if (bullet.lightReal != null)
								{
									bullet.lightReal.gameObject.SetActive(true);
								}
								if (bullet.particles != null)
								{
									bullet.particles.gameObject.SetActive(true);
								}
							}
							else if (!flag4 && !bullet.rogueVisionSeen && !bullet.rogueVisionInvisible)
							{
								bullet.rogueVisionInvisible = true;
								bullet.spr.GetComponent<MeshRenderer>().enabled = false;
								if (bullet.lightTemp != null)
								{
									bullet.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = false;
								}
								if (bullet.lightReal != null)
								{
									bullet.lightReal.gameObject.SetActive(false);
								}
								if (bullet.particles != null)
								{
									bullet.particles.gameObject.SetActive(false);
								}
							}
						}
					}
				}
			}
			catch
			{
				string text3 = "RogueVisionChecks bullet error: ";
				Bullet bullet2 = bulletList[num3];
				Debug.LogError(text3 + ((bullet2 != null) ? bullet2.ToString() : null));
			}
		}
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int num5 = 0; num5 < objectRealList.Count; num5++)
		{
			try
			{
				ObjectReal objectReal = objectRealList[num5];
				if (!objectReal.notRealObject && !objectReal.notRealObject && objectReal.onCamera && (!objectReal.rogueVisionSeen || objectReal.rogueVisionInvisible))
				{
					bool flag6 = false;
					for (int num6 = 0; num6 < list.Count; num6++)
					{
						if (list[num6].localPlayer || list[num6].oma.mindControlled || num == num6)
						{
							if (list[num6].movement.HasLOSObject360(objectReal) || objectReal.alwaysVisibleRogueVision)
							{
								flag6 = true;
								objectReal.rogueVisionSeen = true;
								if (objectReal.rogueVisionInvisible && !objectReal.objectSpriteNotActive)
								{
									objectReal.rogueVisionInvisible = false;
									objectReal.rogueVisionUseFar = false;
									objectReal.objectSprite.go.SetActive(true);
									for (int num7 = 0; num7 < objectReal.extraSprites.Count; num7++)
									{
										objectReal.extraSprites[num7].go.SetActive(true);
									}
									if (objectReal.lightSprite != null)
									{
										objectReal.lightSprite.gameObject.SetActive(true);
									}
									bool destroyed = objectReal.destroyed;
									if (objectReal.lightTemp != null && !destroyed)
									{
										objectReal.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = true;
										objectReal.lightTemp.SetupLight();
									}
									if (objectReal.lightReal != null && !destroyed)
									{
										objectReal.lightReal.gameObject.SetActive(true);
									}
									if (objectReal.attachedParticleEffect != null)
									{
										objectReal.attachedParticleEffect.gameObject.SetActive(true);
									}
								}
							}
							else if (!flag6)
							{
								bool flag7 = false;
								for (int num8 = 0; num8 < 4; num8++)
								{
									try
									{
										if (objectReal.objectSprite.useWithItem2[num8] && Vector2.Distance(this.gc.playerAgentList[num8].curPosition, objectReal.curPosition) < 13.44f)
										{
											flag7 = true;
											objectReal.rogueVisionUseFar = true;
											objectReal.objectSprite.go.SetActive(true);
											for (int num9 = 0; num9 < objectReal.extraSprites.Count; num9++)
											{
												objectReal.extraSprites[num9].go.SetActive(true);
											}
											if (!this.gc.serverPlayer)
											{
												this.gc.spawnerMain.SetLighting(objectReal);
											}
											if (objectReal.lightSprite != null)
											{
												objectReal.lightSprite.gameObject.SetActive(true);
											}
											bool destroyed2 = objectReal.destroyed;
											if (objectReal.lightTemp != null && !destroyed2)
											{
												objectReal.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = true;
												objectReal.lightTemp.SetupLight();
											}
											if (objectReal.lightReal != null && !destroyed2)
											{
												objectReal.lightReal.gameObject.SetActive(true);
											}
											if (objectReal.attachedParticleEffect != null)
											{
												objectReal.attachedParticleEffect.gameObject.SetActive(true);
											}
											break;
										}
									}
									catch
									{
									}
								}
								if ((!objectReal.rogueVisionInvisible && !objectReal.rogueVisionSeen && !flag7) || (objectReal.rogueVisionUseFar && !flag7 && !objectReal.rogueVisionSeen))
								{
									objectReal.rogueVisionInvisible = true;
									objectReal.rogueVisionUseFar = false;
									if (!objectReal.objectSprite.didSetMaterials)
									{
										objectReal.objectSprite.StartLater();
									}
									objectReal.objectSprite.go.SetActive(false);
									for (int num10 = 0; num10 < objectReal.extraSprites.Count; num10++)
									{
										objectReal.extraSprites[num10].go.SetActive(false);
									}
									if (objectReal.lightSprite != null)
									{
										objectReal.lightSprite.gameObject.SetActive(false);
									}
									bool destroyed3 = objectReal.destroyed;
									if (objectReal.lightTemp != null && !destroyed3)
									{
										objectReal.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = false;
									}
									if (objectReal.lightReal != null && !destroyed3)
									{
										objectReal.lightReal.gameObject.SetActive(false);
									}
									if (objectReal.attachedParticleEffect != null)
									{
										objectReal.attachedParticleEffect.gameObject.SetActive(false);
									}
								}
							}
						}
					}
				}
			}
			catch
			{
				string text4 = "RogueVisionChecks object error: ";
				ObjectReal objectReal2 = objectRealList[num5];
				Debug.LogError(text4 + ((objectReal2 != null) ? objectReal2.ToString() : null));
			}
		}
	}

	public void RogueVisionInvisible()
	{
		try
		{
			if (!this.agent.rogueVisionInvisible && !this.agent.objectAgent)
			{
				this.agent.SetRogueVisionInvisible(true);
				this.agent.objectSprite.SetRenderer("Off");
				if (this.agent.lightReal != null)
				{
					this.agent.lightReal.gameObject.SetActive(false);
				}
				this.agent.agentHitboxScript.shadowGO.SetActive(false);
				List<ObjectInfo> objectInfoList = this.gc.objectInfoList;
				for (int i = 0; i < objectInfoList.Count; i++)
				{
					ObjectInfo objectInfo = this.gc.objectInfoList[i];
					if (objectInfo.playfieldObject == this.agent)
					{
						objectInfo.isActive = false;
					}
				}
				this.agent.objectSprite.RefreshRenderer();
			}
		}
		catch
		{
			Debug.LogError("ROGUE VISION INVISIBLE FAIL");
		}
	}

	public void RogueVisionVisible()
	{
		try
		{
			if (this.agent.rogueVisionInvisible && !this.agent.objectAgent)
			{
				this.agent.SetRogueVisionInvisible(false);
				this.agent.objectSprite.SetRenderer("Off");
				if (this.agent.lightReal != null && !this.agent.oma.hidden)
				{
					this.agent.lightReal.gameObject.SetActive(true);
				}
				if (!this.agent.underWater)
				{
					this.agent.agentHitboxScript.shadowGO.SetActive(true);
				}
				if (this.agent.questObjectMarker != null)
				{
					this.agent.questObjectMarker.mySprite.gameObject.SetActive(true);
					if (this.agent.questObjectMarker.questMarkerText != null)
					{
						this.agent.questObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
					}
				}
				if (this.agent.nonQuestObjectMarker != null)
				{
					this.agent.nonQuestObjectMarker.mySprite.gameObject.SetActive(true);
					if (this.agent.nonQuestObjectMarker.questMarkerText != null)
					{
						this.agent.nonQuestObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
					}
				}
				this.agent.objectSprite.RefreshRenderer();
			}
		}
		catch
		{
			string text = "ROGUE VISION ERROR: ";
			Agent agent = this.agent;
			Debug.LogError(text + ((agent != null) ? agent.ToString() : null));
		}
	}

	public void TurnOffCollision()
	{
		if (this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial")
		{
			if (this.gc.multiplayerMode && this.gc.serverPlayer && this.agent.isPlayer == 0)
			{
				this.agent.oma.networkTransformOff = true;
			}
			this.collidersEnabled = false;
			this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
			this.agent.wallDestroyDetector.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
			this.agent.agentCollider.enabled = false;
			this.agent.EnableHitboxes(false);
			this.agent.agentItemCollider.enabled = false;
			this.agent.dangerDetector.enabled = false;
			this.agent.wallDestroyDetectorCollider.enabled = false;
			this.agent.wallDestroyDetector.mySmallerDetectorCollider.enabled = false;
			if (this.gc.serverPlayer)
			{
				this.agent.rb.simulated = false;
			}
			this.agent.agentColliderNormalRb.simulated = false;
			this.agent.agentColliderDeadRb.simulated = false;
			this.agent.agentItemColliderRb.simulated = false;
			this.agent.wallDestroyDetector.rb.simulated = false;
			if (!this.gc.consoleVersion)
			{
				this.agent.SimulateMouseboxesRb(false);
			}
			if (this.gc.streamingWorld && !this.agent.gameObject.activeSelf)
			{
				this.TurnOffCollisionLate2();
				return;
			}
			base.StartCoroutine(this.TurnOffCollisionLate());
		}
	}

	private IEnumerator TurnOffCollisionLate()
	{
		yield return new WaitForSeconds(1f);
		this.TurnOffCollisionLate2();
		yield break;
	}

	private void TurnOffCollisionLate2()
	{
		if (!this.collidersEnabled)
		{
			this.agent.rb.Sleep();
			this.agent.agentColliderNormalRb.Sleep();
			this.agent.agentColliderDeadRb.Sleep();
			this.agent.agentItemColliderRb.Sleep();
			this.agent.wallDestroyDetector.rb.Sleep();
			if (!this.gc.consoleVersion)
			{
				this.agent.agentMouseBoxNormalRb.Sleep();
				this.agent.agentMouseBoxDeadRb.Sleep();
			}
		}
	}

	public void TurnOnCollision()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.agent.isPlayer == 0)
		{
			this.agent.oma.networkTransformOff = false;
		}
		this.collidersEnabled = true;
		this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
		this.agent.wallDestroyDetector.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
		if (!this.agent.ghost && !this.agent.objectAgent && !this.agent.hologram)
		{
			this.agent.EnableColliderIfPossible();
			if (this.agent.oma.hidden)
			{
				if (this.agent.hiddenInObject != null)
				{
					if (this.agent.hiddenInObject.objectName == "Manhole")
					{
						this.agent.EnableHitboxes(false);
					}
					else
					{
						this.agent.EnableHitboxes(true);
					}
				}
				else
				{
					this.agent.EnableHitboxes(true);
				}
			}
			else
			{
				this.agent.EnableHitboxes(true);
			}
			if (!this.agent.dead)
			{
				this.agent.agentItemCollider.enabled = true;
			}
			this.agent.dangerDetector.enabled = true;
			if (this.agent.statusEffects.hasStatusEffect("Giant"))
			{
				this.agent.statusEffects.BecomeGiantLight();
			}
			else
			{
				this.agent.wallDestroyDetectorCollider.enabled = false;
				this.agent.wallDestroyDetector.rb.simulated = false;
			}
			this.agent.wallDestroyDetector.mySmallerDetectorCollider.enabled = false;
			this.agent.rb.simulated = true;
			this.agent.agentColliderNormalRb.simulated = true;
			this.agent.agentColliderDeadRb.simulated = true;
			this.agent.agentItemColliderRb.simulated = true;
			if (!this.gc.consoleVersion)
			{
				this.agent.SimulateMouseboxesRb(true);
				return;
			}
		}
		else if (this.agent.ghost)
		{
			this.agent.EnableHitboxes(true);
			this.agent.dangerDetector.enabled = true;
			this.agent.rb.simulated = true;
			this.agent.agentColliderNormalRb.simulated = true;
			this.agent.agentColliderDeadRb.simulated = true;
			this.agent.agentItemColliderRb.simulated = true;
			if (!this.gc.consoleVersion)
			{
				this.agent.SimulateMouseboxesRb(true);
			}
		}
	}

	public void DoObjectChecks(Agent myAgent)
	{
		try
		{
			List<Chunk> levelChunks = this.gc.loadLevel.levelChunks;
			for (int i = 0; i < levelChunks.Count; i++)
			{
				Chunk chunk = levelChunks[i];
				bool flag = false;
				bool flag2 = false;
				if (Vector2.Distance(myAgent.curPosition, chunk.chunkLeash1Tr) <= 16f)
				{
					flag = true;
					myAgent.nearbyChunks.Add(chunk.chunkID);
				}
				if (!flag && (chunk.shape == 5 || chunk.shape == 6) && Vector2.Distance(myAgent.curPosition, chunk.chunkLeash2Tr) <= 16f)
				{
					flag = true;
					myAgent.nearbyChunks.Add(chunk.chunkID);
				}
				if (!flag && (chunk.shape == 5 || chunk.shape == 6) && Vector2.Distance(myAgent.curPosition, chunk.chunkLeash3Tr) <= 16f)
				{
					flag = true;
					myAgent.nearbyChunks.Add(chunk.chunkID);
				}
				if (!flag && chunk.shape == 6 && Vector2.Distance(myAgent.curPosition, chunk.chunkLeash4Tr) <= 16f)
				{
					myAgent.nearbyChunks.Add(chunk.chunkID);
				}
				if (Vector2.Distance(myAgent.curPosition, chunk.chunkPos) <= 18f)
				{
					flag2 = true;
					this.SetNearbyChunksObjects(chunk.chunkID);
				}
				if (!flag2 && Vector2.Distance(myAgent.curPosition, chunk.chunkLeash1Tr) <= 18f)
				{
					flag2 = true;
					this.SetNearbyChunksObjects(chunk.chunkID);
				}
				if (!flag2 && (chunk.shape == 5 || chunk.shape == 6) && Vector2.Distance(myAgent.curPosition, chunk.chunkLeash2Tr) <= 18f)
				{
					flag2 = true;
					this.SetNearbyChunksObjects(chunk.chunkID);
				}
				if (!flag2 && (chunk.shape == 5 || chunk.shape == 6) && Vector2.Distance(myAgent.curPosition, chunk.chunkLeash3Tr) <= 18f)
				{
					flag2 = true;
					this.SetNearbyChunksObjects(chunk.chunkID);
				}
				if (!flag2 && chunk.shape == 6 && Vector2.Distance(myAgent.curPosition, chunk.chunkLeash4Tr) <= 18f)
				{
					this.SetNearbyChunksObjects(chunk.chunkID);
				}
				List<PlayfieldObject> objectModifyEnvironmentList = this.gc.objectModifyEnvironmentList;
				for (int j = 0; j < objectModifyEnvironmentList.Count; j++)
				{
					PlayfieldObject playfieldObject = objectModifyEnvironmentList[j];
					bool flag3 = false;
					try
					{
						if (playfieldObject.makeObjectsHaveColliders)
						{
							if (Vector2.Distance(myAgent.curPosition, chunk.chunkPos) <= 18f)
							{
								flag3 = true;
								this.SetNearbyChunksObjects(chunk.chunkID);
								myAgent.nearbyChunks.Add(chunk.chunkID);
							}
							if (!flag3 && Vector2.Distance(playfieldObject.curPosition, chunk.chunkLeash1Tr) <= 13.44f)
							{
								flag3 = true;
								this.SetNearbyChunksObjects(chunk.chunkID);
								myAgent.nearbyChunks.Add(chunk.chunkID);
							}
							if (!flag3 && (chunk.shape == 5 || chunk.shape == 6) && Vector2.Distance(playfieldObject.curPosition, chunk.chunkLeash2Tr) <= 13.44f)
							{
								flag3 = true;
								this.SetNearbyChunksObjects(chunk.chunkID);
								myAgent.nearbyChunks.Add(chunk.chunkID);
							}
							if (!flag3 && (chunk.shape == 5 || chunk.shape == 6) && Vector2.Distance(playfieldObject.curPosition, chunk.chunkLeash3Tr) <= 13.44f)
							{
								flag3 = true;
								this.SetNearbyChunksObjects(chunk.chunkID);
								myAgent.nearbyChunks.Add(chunk.chunkID);
							}
							if (!flag3 && chunk.shape == 6 && Vector2.Distance(playfieldObject.curPosition, chunk.chunkLeash4Tr) <= 13.44f)
							{
								this.SetNearbyChunksObjects(chunk.chunkID);
								myAgent.nearbyChunks.Add(chunk.chunkID);
							}
						}
					}
					catch
					{
						string text = "DoObjectChecks object error: ";
						PlayfieldObject playfieldObject2 = playfieldObject;
						Debug.LogError(text + ((playfieldObject2 != null) ? playfieldObject2.ToString() : null));
					}
				}
			}
		}
		catch
		{
			Debug.LogError("DoObjectChecks Error");
		}
	}

	public void GoalArbitrate()
	{
		this.curDesirability = 0f;
		this.curDesirability2 = 0f;
		this.highestDesirability = 0f;
		goalType goalType = goalType.None;
		this.tempGoalBattle.battlingAgent = null;
		this.tempGoalFlee.fleeingAgent = null;
		this.tempGoalFleeDanger.danger = null;
		this.tempGoalFleeDanger.dangerPos = Vector3.zero;
		this.tempGoalFleeDanger.dangerType = "";
		this.tempGoalFleeDanger.dangerTypeCode = dangerStatus.None;
		this.tempGoalTattle.agent = null;
		this.tempGoalFollow.followingAgent = null;
		this.tempGoalInteract.interactingAgent = null;
		this.tempGoalWalkToExit.myObject = null;
		this.tempGoalDoJob.curJob = "";
		this.tempGoalDoJob.curJobCode = jobType.None;
		this.tempGoalDoJob.workingForAgent = null;
		this.tempGoalDoJob.assignedPos = Vector3.zero;
		this.tempGoalDoJob.assignedAgent = null;
		this.tempGoalDoJob.assignedObject = null;
		this.tempGoalNoiseReact.noise = null;
		this.tempGoalNoiseReact.noisePosition = Vector3.zero;
		this.tempGoalWaitForDangerEnd.danger = null;
		this.tempGoalPatrol.patrolPoint = null;
		this.tempGoalPatrol.patrolPointInterest = null;
		this.tempGoalCuriousObject.interest = null;
		this.tempGoalCuriousObject.playfieldObject = null;
		this.tempGoalInvestigate.investigatePosition = Vector3.zero;
		this.tempGoalFindFire.fire = null;
		this.tempGoalCommitArson.arsonObject = null;
		this.tempGoalSteal.stealingFromAgent = null;
		this.tempGoalBite.bitingTarget = null;
		this.tempGoalCannibalize.cannibalizingTarget = null;
		this.tempGoalGoGet.item = null;
		this.tempGoalGoGet.invItem = null;
		this.tempGoalRobotFollow.followingAgent = null;
		this.tempGoalRobotClean.cleaningObject = null;
		if (this.brain.Goals[0].goalStateCode == goalStatus.Completed)
		{
			this.brain.Goals[0].Terminate();
			this.brain.Goals.RemoveAt(0);
		}
		if (this.brain.Goals.Count == 0)
		{
			Goal goal = new Goal();
			this.brain.Goals.Add(goal);
		}
		if (this.highestDesirability < 100000f)
		{
			int num = 1;
			int num2 = 1;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			bool flag = false;
			Relationship relationship = null;
			Agent agent = null;
			float num8 = 0f;
			float num9 = 0f;
			List<Agent> hateList = this.agent.relationships.hateList;
			int count = hateList.Count;
			for (int i = 0; i < count; i++)
			{
				agent = hateList[i];
				if (agent.brain.active && agent.go.activeSelf && this.agent.agentID != agent.agentID && !agent.objectMultAgent._dead && !agent.ghost && this.agent.prisoner == agent.prisoner)
				{
					relationship = this.agent.relationships.GetRelationship(agent);
					if (relationship.relTypeCode == relStatus.Hostile && !relationship.blockedFromPathing && (relationship.lastSawPosition != Vector3.zero || this.agent.justHitByAgent.agentID == agent.agentID))
					{
						if (!flag)
						{
							flag = true;
							num = this.agent.relationships.GetTeamSize(true);
							num2 = agent.relationships.GetTeamSize(true);
						}
						if (this.agent.justHitByAgent.agentID == agent.agentID)
						{
							relationship.lastSawPosition = agent.curPosition;
						}
						if (agent.prisoner == this.agent.prisoner && agent.startingChunk == this.agent.startingChunk && agent.brainUpdate.slowAIWait > 0)
						{
							agent.brainUpdate.slowAIWait = 0;
						}
						num7 = relationship.distance;
						num8 = relationship.relHate;
						num9 = 0f;
						num3 = this.agent.relationships.AssessBattle(agent, num, num2, num7, num8, relationship);
						num4 = this.agent.relationships.AssessFlee(agent, num, num2, num7, num8, relationship);
						if (this.agent.mustFlee && this.agent.slaveOwners.Count == 0 && !this.agent.angryAtMayor)
						{
							num4 = 999999f;
						}
						if (this.agent.wontFlee && !this.agent.shrunk)
						{
							num4 = 0f;
						}
						if (this.agent.zombified)
						{
							num4 = 0f;
						}
						if (agent.objectAgent)
						{
							num4 = 0f;
						}
						if (this.agent.hasStealingFromAgent && agent.agentID == this.agent.stealingFromAgent.agentID && num8 < 15f)
						{
							if (this.agent.defaultGoalCode == goalType.Steal)
							{
								this.agent.SetDefaultGoal("WanderFar");
								this.agent.stoleStuff = true;
							}
							num4 = 999999f;
						}
						if (this.agent.modLeashes == 1 && relationship.brainCyclesSinceLastHomeCheck > 10)
						{
							relationship.brainCyclesSinceLastHomeCheck = 0;
							float num10 = 0f;
							if (this.agent.hasStartingChunkReal)
							{
								if (this.levelTypeNormal)
								{
									num10 = Vector2.Distance(agent.curPosition, this.agent.startingChunkReal.chunkLeash1Tr);
								}
								if (this.agent.startingChunkReal.shape == 5 || this.agent.startingChunkReal.shape == 6)
								{
									float num11 = Vector2.Distance(agent.curPosition, this.agent.startingChunkReal.chunkLeash2Tr);
									if (num11 < num10)
									{
										num10 = num11;
									}
								}
								if (this.agent.startingChunkReal.shape == 5 || this.agent.startingChunkReal.shape == 6)
								{
									float num12 = Vector2.Distance(agent.curPosition, this.agent.startingChunkReal.chunkLeash3Tr);
									if (num12 < num10)
									{
										num10 = num12;
									}
								}
								if (this.agent.startingChunkReal.shape == 6)
								{
									float num13 = Vector2.Distance(agent.curPosition, this.agent.startingChunkReal.chunkLeash4Tr);
									if (num13 < num10)
									{
										num10 = num13;
									}
								}
							}
							if (num10 == 0f)
							{
								num10 = Vector2.Distance(agent.curPosition, this.agent.startingPosition);
							}
							if (this.chunkStatic)
							{
								num10 = 0f;
							}
							relationship.lastHomeCheckDistance = num10;
							num9 = num10;
						}
						else
						{
							num9 = relationship.lastHomeCheckDistance;
							relationship.brainCyclesSinceLastHomeCheck++;
						}
						if (this.agent.hasEmployer && !agent.objectAgent && agent.isPlayer == 0)
						{
							try
							{
								if (agent.brain.Goals[0].goalCode == goalType.Flee)
								{
									num9 = Vector2.Distance(this.agent.curPosition, this.agent.employer.curPosition);
								}
								if (((agent.brain.Goals[0].goalCode != goalType.Battle && agent.brain.Goals[0].goalCode != goalType.Flee && agent.brain.Goals[0].goalCode != goalType.Bite && agent.brain.Goals[0].goalCode != goalType.CommitArson && agent.brain.Goals[0].goalCode != goalType.Tattle) || agent.frozen || agent.electrocuted || agent.dizzy) && agent != this.agent.assignedAgent && this.agent.justHitByAgent.agentID != agent.agentID)
								{
									num3 = 0f;
									num4 = 0f;
								}
								if (this.agent.oma.bodyGuarded)
								{
									if (agent.brain.Goals[0].goalCode != goalType.Battle)
									{
										num3 = 0f;
										num4 = 0f;
									}
									else if (this.agent.relationships.GetRelationship(agent).relHate <= 5f)
									{
										num3 = 0f;
									}
								}
							}
							catch
							{
								try
								{
									if ((agent.frozen || agent.electrocuted || agent.dizzy) && agent != this.agent.assignedAgent && this.agent.justHitByAgent.agentID != agent.agentID)
									{
										num3 = 0f;
										num4 = 0f;
									}
								}
								catch
								{
								}
							}
						}
						if (this.agent.zombified && !agent.objectAgent && !this.agent.hasEmployer && num7 > 6.72f)
						{
							num3 = 0f;
						}
						if (agent.objectAgent && agent.assignedObjectReal != null && (agent.assignedObjectReal.meleeCanPass || agent.assignedObjectReal.destroyed))
						{
							num3 = 0f;
							num4 = 0f;
						}
						if (this.gc.lockdown && this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, agent.curTileData))
						{
							num3 = 0f;
							num4 = 0f;
						}
						bool flag2 = false;
						this.curDesirability = 0f;
						this.curDesirability2 = 0f;
						if (num3 >= num5 && num7 < 21.6f)
						{
							if (this.brain.Goals[0].goalCode != goalType.Battle && (relationship.HasLOS("") || relationship.justWentHostileLOS || this.agent.justHitByAgent.agentID == agent.agentID) && num7 < 13.44f)
							{
								this.curDesirability = num3;
								flag2 = true;
							}
							else if (this.brain.Goals[0].goalCode == goalType.Battle || this.agent.doorFollow)
							{
								this.curDesirability = num3;
								flag2 = true;
							}
							else if (this.agent.attackCooldown > 0f)
							{
								this.curDesirability = num3;
								flag2 = true;
							}
						}
						if (num4 >= num6 && num7 < 21.6f)
						{
							if (this.brain.Goals[0].goalCode != goalType.Flee && (relationship.HasLOS("") || relationship.justWentHostileLOS || this.agent.justHitByAgent.agentID == agent.agentID) && num7 < 13.44f)
							{
								this.curDesirability2 = num4;
							}
							else if (this.brain.Goals[0].goalCode == goalType.Flee)
							{
								this.curDesirability2 = num4;
							}
							else if (this.agent.attackCooldown > 0f)
							{
								this.curDesirability2 = num4;
							}
							else if (this.agent.hasStealingFromAgent && agent.agentID == this.agent.stealingFromAgent.agentID && num8 < 15f)
							{
								this.curDesirability2 = num4;
							}
						}
						if (relationship.justWentHostileLOS)
						{
							relationship.justWentHostileLOS = false;
						}
						if (this.agent.enraged && (this.curDesirability > 0f || this.curDesirability2 > 0f))
						{
							this.curDesirability = 100f;
							this.curDesirability2 = 0f;
						}
						if (this.agent.shrunk && !agent.shrunk && (this.curDesirability > 0f || this.curDesirability2 > 0f))
						{
							this.curDesirability = 0f;
							this.curDesirability2 = 100f;
						}
						if (!this.agent.shrunk && agent.shrunk && (this.curDesirability > 0f || this.curDesirability2 > 0f) && flag2)
						{
							this.curDesirability = 100f;
							this.curDesirability2 = 0f;
						}
						if (this.agent.rescueForQuest != null && agent.objectAgent && flag2)
						{
							this.curDesirability = 100f;
							this.curDesirability2 = 0f;
						}
						if (this.agent.prisoner > 0)
						{
							this.curDesirability = 100f;
							this.curDesirability2 = 0f;
						}
						string agentName = agent.agentName;
						if (agent.killerRobot && !this.agent.mechEmpty && !this.agent.butlerBot && !this.agent.copBot && !this.agent.killerRobot)
						{
							this.curDesirability = 0f;
							this.curDesirability2 = 100f;
						}
						if (agent.hasGettingArrestedByAgent || agent.hasGettingBitByAgent)
						{
							this.curDesirability = 0f;
							this.curDesirability2 = 0f;
						}
						if (this.noCowards)
						{
							bool flag3 = false;
							if (this.agent.upperCrusty && !this.agent.usedAlarmButton)
							{
								flag3 = true;
								bool flag4 = false;
								for (int j = 0; j < this.gc.objectRealListActive.Count; j++)
								{
									if (this.gc.objectRealListActive[j].objectName == "AlarmButton")
									{
										flag4 = true;
										break;
									}
								}
								if (!flag4)
								{
									flag3 = false;
								}
							}
							if (!flag3)
							{
								this.curDesirability2 = 0f;
							}
						}
						if (this.curDesirability >= this.highestDesirability)
						{
							bool flag5 = false;
							if (num9 < 20f || this.agent.guardingMayor)
							{
								flag5 = true;
							}
							if (this.agent.hasEmployer)
							{
								flag5 = true;
								if (num9 > 8f && agent.mostRecentGoalCode == goalType.Flee)
								{
									flag5 = false;
								}
							}
							if (this.agent.attackCooldown > 0f)
							{
								flag5 = true;
							}
							if (this.agent.jobCode == jobType.Follow && this.agent.hasFollowing && Vector2.Distance(this.agent.curPosition, this.agent.following.curPosition) > 8f)
							{
								flag5 = false;
							}
							if (agent.onFireServer)
							{
								flag5 = true;
							}
							if (flag5 && num3 > num5)
							{
								num5 = num3;
								Agent agent2 = agent;
								this.highestDesirability = this.curDesirability;
								this.tempGoalBattle.battlingAgent = agent2;
								goalType = goalType.Battle;
							}
						}
						if (this.curDesirability2 >= this.highestDesirability && this.curDesirability2 >= this.curDesirability)
						{
							bool flag6 = true;
							if (this.agent.jobCode == jobType.Follow && this.agent.hasFollowing && Vector2.Distance(this.agent.curPosition, this.agent.following.curPosition) > 8f)
							{
								flag6 = false;
							}
							if (this.curDesirability2 == 100f)
							{
								flag6 = true;
							}
							if (flag6 && num4 > num6)
							{
								num6 = num4;
								Agent agent3 = agent;
								this.highestDesirability = this.curDesirability2;
								this.tempGoalFlee.fleeingAgent = agent3;
								goalType = goalType.Flee;
							}
						}
					}
				}
			}
		}
		if ((this.agent.prisoner == 0 || this.agent.ownerID > 0) && !this.agent.sleeping && this.levelTypeNormal && !this.agent.zombified && !this.agent.ghost && !this.agent.hasDangerMajorMinor && !this.agent.oma.bodyGuarded)
		{
			this.curDesirability = 0f;
			this.mustBeZero = false;
			if (this.brain.Goals[0].goalCode == goalType.FleeDanger)
			{
				GoalFleeDanger goalFleeDanger = (GoalFleeDanger)this.brain.Goals[0];
				if ((goalFleeDanger.dangerTypeCode == dangerStatus.Minor || goalFleeDanger.dangerTypeCode == dangerStatus.MajorMinor || goalFleeDanger.dangerTypeCode == dangerStatus.Major) && Vector2.Distance(this.agent.curPosition, goalFleeDanger.dangerPos) < 21.6f)
				{
					bool flag7 = false;
					bool flag8 = false;
					if (goalFleeDanger.danger.agent != null)
					{
						if (goalFleeDanger.danger.agent.isPlayer != 0)
						{
							flag7 = true;
						}
						else if (goalFleeDanger.danger.agent.hasEmployer)
						{
							flag8 = true;
						}
					}
					if (goalFleeDanger.dangerTypeCode == dangerStatus.MajorMinor && ((this.agent.hasEmployer && (this.agent.employer == goalFleeDanger.danger.agent || flag7 || flag8)) || this.agent.questGiverQuest != null || this.agent.questEnderQuest != null || this.agent.rescueForQuest != null))
					{
						this.curDesirability = 0f;
						this.mustBeZero = true;
					}
					else
					{
						this.curDesirability = 20f;
					}
					if (goalFleeDanger.danger.agent != null && goalFleeDanger.agent.invisible)
					{
						this.curDesirability = 0f;
						this.mustBeZero = true;
					}
				}
				if ((goalFleeDanger.dangerTypeCode == dangerStatus.Prison || goalFleeDanger.dangerTypeCode == dangerStatus.Haunting) && !this.agent.retreatedIndoors)
				{
					if (this.agent.agentName == "Gorilla")
					{
						this.curDesirability = 20f;
					}
					else
					{
						this.curDesirability = 250f;
					}
				}
				if (goalFleeDanger.danger.dangerSizeCode == dangerSizeType.Spooked)
				{
					this.curDesirability = 20f;
				}
			}
			this.topDanger = null;
			List<Danger> dangerListNoCollider = this.gc.dangerListNoCollider;
			for (int k = 0; k < dangerListNoCollider.Count; k++)
			{
				Danger danger = dangerListNoCollider[k];
				if (danger.usingBox)
				{
					if (this.agent.curPosX > danger.curPosition.x - danger.dangerHalfWidth && this.agent.curPosX < danger.curPosition.x + danger.dangerHalfWidth && this.agent.curPosY > danger.curPosition.y - danger.dangerHalfHeight && this.agent.curPosY < danger.curPosition.y + danger.dangerHalfHeight)
					{
						this.AssessDanger(danger);
					}
				}
				else
				{
					try
					{
						if (Vector2.Distance(this.agent.curPosition, danger.playfieldObject.curPosition) < danger.dangerRadius / 2f)
						{
							this.AssessDanger(danger);
						}
					}
					catch
					{
					}
				}
			}
			List<Danger> list = this.dangerCombinedList;
			for (int l = 0; l < list.Count; l++)
			{
				Danger danger2 = list[l];
				this.AssessDanger(danger2);
			}
			if (this.topDanger != null)
			{
				if (this.topDanger.dangerTypeCode == dangerStatus.Prison && this.topDanger.prison == this.agent.prisonEscape && this.topDanger.startingChunk == this.agent.startingChunk && this.agent.prisoner == 0 && this.brain.Goals[0].goalCode != goalType.Follow && !this.agent.hasEmployer && this.agent.rescueForQuest == null)
				{
					if (this.agent.agentName == "Gorilla")
					{
						this.curDesirability = 20f;
					}
					else
					{
						this.curDesirability = 250f;
					}
					List<Quest> mainQuestList = this.gc.quests.mainQuestList;
					for (int m = 0; m < mainQuestList.Count; m++)
					{
						Quest quest = mainQuestList[m];
						if (quest.questStatus != "NotAccepted" && quest.questType == "Rescue" && quest.questTarget1 == this.agent)
						{
							this.curDesirability = 7f;
						}
					}
					if (this.agent.retreatedIndoors)
					{
						this.curDesirability = 0f;
					}
				}
				else if (this.topDanger.dangerTypeCode == dangerStatus.Haunting && this.topDanger.startingChunk == this.agent.startingChunk && this.agent.prisoner == 0 && this.brain.Goals[0].goalCode != goalType.Follow && !this.agent.hasEmployer && this.agent.rescueForQuest == null)
				{
					if (this.agent.agentName == "Gorilla")
					{
						this.curDesirability = 20f;
					}
					else
					{
						this.curDesirability = 250f;
					}
					if (this.agent.defaultGoalCode != goalType.WanderFar)
					{
						this.agent.SetDefaultGoal("WanderFar");
						this.agent.SetPreviousDefaultGoal(this.agent.defaultGoal);
					}
					this.agent.haunted = true;
					List<Quest> mainQuestList2 = this.gc.quests.mainQuestList;
					for (int n = 0; n < mainQuestList2.Count; n++)
					{
						Quest quest2 = mainQuestList2[n];
						if (quest2.questStatus != "NotAccepted" && quest2.questType == "Rescue" && quest2.questTarget1 == this.agent)
						{
							this.curDesirability = 7f;
						}
					}
				}
				else if (this.topDanger.dangerSizeCode == dangerSizeType.AnnoyedAgent)
				{
					if (this.agent.hasEmployer)
					{
						this.curDesirability = 7f;
					}
					else
					{
						this.curDesirability = 30f;
					}
				}
				else if (this.topDanger.dangerSizeCode == dangerSizeType.Spooked)
				{
					this.curDesirability = 20f;
				}
				else if (this.topDanger.dangerTypeCode != dangerStatus.Prison && this.topDanger.dangerTypeCode != dangerStatus.Haunting && this.topDanger.dangerTypeCode != dangerStatus.Minor && this.topDanger.dangerTypeCode != dangerStatus.ReallyMinor && this.topDanger.dangerSizeCode != dangerSizeType.AnnoyedAgent)
				{
					this.curDesirability = 30f;
				}
				else if ((this.topDanger.dangerTypeCode == dangerStatus.Minor || this.topDanger.dangerTypeCode == dangerStatus.ReallyMinor) && this.topDanger.agent != null && this.agent.modToughness == 0 && this.agent.slaveOwners.Count == 0 && this.agent.relationships.GetRelCode(this.topDanger.agent) != relStatus.Aligned && this.agent.relationships.GetRelCode(this.topDanger.agent) != relStatus.Loyal && this.agent.relationships.GetRelCode(this.topDanger.agent) != relStatus.Hostile && this.agent.relationships.GetRelCode(this.topDanger.agent) != relStatus.Submissive && this.agent.questGiverQuest == null && this.agent.questEnderQuest == null && this.agent.killForQuest == null && this.agent.rescueForQuest == null && this.brain.Goals[0].goalCode != goalType.Follow && !this.agent.hasEmployer)
				{
					TileData tileData = this.agent.curTileData;
					if (tileData.chunkID == this.agent.startingChunk && tileData.owner > 0)
					{
						tileData = this.topDanger.agent.curTileData;
						if (tileData.owner > 0 && this.agent.prisoner == this.topDanger.agent.prisoner)
						{
							this.curDesirability = 15f;
						}
					}
					else
					{
						this.curDesirability = 15f;
					}
				}
			}
			if (this.mustBeZero)
			{
				this.curDesirability = 0f;
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				if (this.topDanger != null)
				{
					this.tempGoalFleeDanger.danger = this.topDanger;
					this.tempGoalFleeDanger.dangerType = this.topDanger.dangerType;
					this.tempGoalFleeDanger.dangerTypeCode = this.topDanger.dangerTypeCode;
					this.tempGoalFleeDanger.dangerPos = this.topDanger.tr.position;
				}
				else if (this.brain.Goals[0].goalCode == goalType.FleeDanger)
				{
					GoalFleeDanger goalFleeDanger2 = (GoalFleeDanger)this.brain.Goals[0];
					this.tempGoalFleeDanger.danger = goalFleeDanger2.danger;
					this.tempGoalFleeDanger.dangerType = goalFleeDanger2.dangerType;
					this.tempGoalFleeDanger.dangerTypeCode = goalFleeDanger2.dangerTypeCode;
					this.tempGoalFleeDanger.dangerPos = goalFleeDanger2.dangerPos;
				}
				goalType = goalType.FleeDanger;
			}
		}
		if (this.agent.gang != 0 && this.agent.doingMugging == -1 && !this.agent.hasEmployer)
		{
			float num14 = 9999f;
			Agent agent4 = null;
			List<Agent> gangMembers = this.agent.gangMembers;
			Agent agent5 = null;
			float num15 = 0f;
			for (int num16 = 0; num16 < gangMembers.Count; num16++)
			{
				Agent agent6 = gangMembers[num16];
				if (agent6.gang == this.agent.gang && !agent6.objectMultAgent._dead && agent6.agentID != this.agent.agentID && !agent6.hasEmployer)
				{
					float num17 = Vector2.Distance(this.agent.curPosition, agent6.curPosition);
					if (agent6.isMayor)
					{
						agent5 = agent6;
						num15 = num17;
					}
					if (num17 < num14)
					{
						num14 = num17;
						agent4 = agent6;
					}
				}
			}
			if (num14 != 9999f && this.agent.challengedToFight == 0)
			{
				float num18 = 3f;
				if (this.agent.mostRecentGoalCode == goalType.Follow)
				{
					num18 = 2f;
				}
				if (num14 > num18)
				{
					this.agent.canWarn = agent4;
				}
				if (num15 > 5f)
				{
					this.agent.canWarn = agent5;
				}
			}
		}
		if (this.agent.canWarn != null && this.highestDesirability < 10f)
		{
			this.curDesirability = 10f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalFollow.followingAgent = this.agent.canWarn;
				goalType = goalType.Follow;
			}
		}
		if (this.agent.listeningToAgentsJoke != null && this.highestDesirability < 10f)
		{
			this.curDesirability = 10f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalFollow.followingAgent = this.agent.listeningToAgentsJoke;
				goalType = goalType.Follow;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Steal && this.highestDesirability < 10f)
		{
			this.curDesirability = 10f;
			relStatus relCode = this.agent.relationships.GetRelCode(this.agent.stealingFromAgent);
			if (this.agent.stealingFromAgent.invisible || this.agent.stealingFromAgent.disappeared || this.agent.slaveOwners.Count > 0 || this.agent.hasEmployer || relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Friendly || this.agent.hasGettingArrestedByAgent || this.agent.hasGettingBitByAgent)
			{
				this.curDesirability = 0f;
				this.agent.SetDefaultGoal("WanderFar");
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalSteal.stealingFromAgent = this.agent.stealingFromAgent;
				goalType = goalType.Steal;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Bite && this.highestDesirability < 10f)
		{
			this.curDesirability = 10f;
			relStatus relCode2 = this.agent.relationships.GetRelCode(this.agent.bitingTarget);
			if (this.agent.bitingTarget.invisible || this.agent.bitingTarget.disappeared || this.agent.slaveOwners.Count > 0 || relCode2 == relStatus.Aligned || relCode2 == relStatus.Loyal || relCode2 == relStatus.Friendly || this.agent.hasGettingArrestedByAgent)
			{
				this.curDesirability = 0f;
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalBite.bitingTarget = this.agent.bitingTarget;
				goalType = goalType.Bite;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Cannibalize && this.highestDesirability < 10f)
		{
			this.curDesirability = 10f;
			if (this.agent.cannibalizingTarget.disappeared || this.agent.slaveOwners.Count > 0)
			{
				this.curDesirability = 0f;
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalCannibalize.cannibalizingTarget = this.agent.cannibalizingTarget;
				goalType = goalType.Cannibalize;
			}
		}
		if (this.agent.defaultGoalCode == goalType.GoGet && this.highestDesirability < 10f)
		{
			this.curDesirability = 10f;
			if (this.agent.goGettingTarget == null)
			{
				this.curDesirability = 0f;
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			}
			else if (this.agent.goGettingTarget.fellInHole || !this.agent.goGettingTarget.go.activeSelf)
			{
				this.curDesirability = 0f;
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalGoGet.item = this.agent.goGettingTarget;
				goalType = goalType.GoGet;
			}
		}
		List<Agent> playerAgentList = this.gc.playerAgentList;
		for (int num19 = 0; num19 < playerAgentList.Count; num19++)
		{
			Agent agent7 = playerAgentList[num19];
			bool flag9 = false;
			if (this.gc.multiplayerMode && this.agent.interactingAgent == agent7 && !agent7.localPlayer)
			{
				flag9 = true;
			}
			bool flag10 = false;
			if (this.agent.gang != 0)
			{
				for (int num20 = 0; num20 < this.agent.gangMembers.Count; num20++)
				{
					Agent agent8 = this.agent.gangMembers[num20];
					if (agent8.agentID != this.agent.agentID && agent8.interactingAgent != null && !agent8.objectMultAgent._dead)
					{
						flag10 = true;
						agent7 = agent8.interactingAgent;
					}
				}
			}
			if (agent7.interactionHelper.interactionObject == this.agent.agentSpriteTransform.gameObject || flag9 || flag10)
			{
				if (this.agent.questGiverQuest != null)
				{
					this.curDesirability = 1000f;
				}
				else
				{
					this.curDesirability = 9.2f;
				}
				if (this.curDesirability >= this.highestDesirability)
				{
					this.highestDesirability = this.curDesirability;
					this.tempGoalInteract.interactingAgent = agent7;
					goalType = goalType.Interact;
				}
			}
		}
		if (this.agent.wantsToExit && this.highestDesirability < 2000f)
		{
			this.curDesirability = 2000f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				if (this.agent.rescueForQuest != null)
				{
					if (this.agent.rescueForQuest.extraVar == 0)
					{
						this.tempGoalWalkToExit.myObject = this.gc.startingPoint;
					}
					else
					{
						this.tempGoalWalkToExit.myObject = this.gc.exitPoint;
					}
					this.tempGoalWalkToExit.escorting = true;
				}
				else if (this.agent.slaveWantsToExit)
				{
					float num21 = Vector2.Distance(this.agent.transform.position, this.gc.startingPoint.tr.position);
					float num22 = Vector2.Distance(this.agent.transform.position, this.gc.exitPoint.tr.position);
					if (num21 < num22)
					{
						this.tempGoalWalkToExit.myObject = this.gc.startingPoint;
					}
					else
					{
						this.tempGoalWalkToExit.myObject = this.gc.exitPoint;
					}
					this.tempGoalWalkToExit.escorting = true;
				}
				else if (this.agent.killForQuest != null)
				{
					if (this.agent.killForQuest.questStatusCode == questStatusType.Done)
					{
						this.tempGoalWalkToExit.myObject = this.gc.exitPoint;
						this.tempGoalWalkToExit.escorting = false;
					}
					else
					{
						if (this.agent.wantsToExitLocation == null)
						{
							this.tempGoalWalkToExit.myObject = this.gc.startingPoint;
						}
						else
						{
							this.tempGoalWalkToExit.myObject = this.agent.wantsToExitLocation;
						}
						this.tempGoalWalkToExit.escorting = true;
					}
				}
				else
				{
					this.tempGoalWalkToExit.myObject = this.gc.exitPoint;
					this.tempGoalWalkToExit.escorting = false;
				}
				goalType = goalType.WalkToExit;
			}
		}
		bool flag11 = false;
		if (this.agent.slaveOwners.Count == 1 && this.agent.challengedToFight == 0)
		{
			Agent agent9 = this.agent.slaveOwners[0];
			if (agent9.isPlayer == 0)
			{
				if ((agent9.mostRecentGoalCode == goalType.Flee || agent9.mostRecentGoalCode == goalType.FleeDanger) && !agent9.objectMultAgent._dead)
				{
					flag11 = true;
					this.agent.SetFollowing(agent9);
				}
				else if (this.agent.hasFollowing && agent9 != this.agent.following)
				{
					this.agent.SetFollowing(null);
				}
			}
		}
		if ((this.agent.jobCode == jobType.Follow || this.agent.jobCode == jobType.None || flag11) && this.agent.jobBigCode == jobType.None && this.agent.hasFollowing && this.highestDesirability < 200f && (this.agent.following.prisoner == this.agent.prisoner || this.agent.prisonEscape != 0))
		{
			if (this.agent.rescueForQuest != null)
			{
				this.curDesirability = 200f;
			}
			else if (this.agent.relationships.GetRelCode(this.agent.following) == relStatus.Hostile)
			{
				this.curDesirability = 10f;
			}
			else
			{
				this.curDesirability = 8f;
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalFollow.followingAgent = this.agent.following;
				goalType = goalType.Follow;
			}
		}
		if ((this.agent.jobCode != jobType.None || (this.agent.jobBigCode != jobType.None && this.agent.jobCode == jobType.None)) && this.highestDesirability < 10f)
		{
			this.curDesirability = 10f;
			if (this.agent.jobCode == jobType.None)
			{
				this.agent.job = this.agent.jobBig;
				this.agent.jobCode = this.agent.jobBigCode;
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalDoJob.workingForAgent = this.agent.employer;
				this.tempGoalDoJob.curJob = this.agent.job;
				this.tempGoalDoJob.curJobCode = this.agent.jobCode;
				this.tempGoalDoJob.assignedPos = this.agent.assignedPos;
				this.tempGoalDoJob.assignedAgent = this.agent.assignedAgent;
				this.tempGoalDoJob.assignedObject = this.agent.assignedObject;
				goalType = goalType.DoJob;
			}
		}
		if (this.agent.firefighter && !this.agent.retreatedIndoors && this.highestDesirability < 9.8f)
		{
			this.curDesirability = 0f;
			Fire fire = null;
			float num23 = 10000f;
			if (this.gc.firesList.Count > 0)
			{
				InvItem equippedSpecialAbility = this.agent.inventory.equippedSpecialAbility;
				if (equippedSpecialAbility != null && equippedSpecialAbility.invItemCount != 0)
				{
					for (int num24 = 0; num24 < this.gc.firesList.Count; num24++)
					{
						Fire fire2 = this.gc.firesList[num24];
						if (!fire2.neverGoOut && !fire2.itemFire && !fire2.destroying)
						{
							float num25 = Vector2.Distance(fire2.tr.position, this.agent.tr.position);
							if (num25 < num23 && !this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, fire2.curTileData))
							{
								num23 = num25;
								fire = fire2;
								this.curDesirability = 9.8f;
							}
						}
					}
				}
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalFindFire.fire = fire;
				goalType = goalType.FindFire;
			}
		}
		if (this.agent.arsonist && !this.agent.retreatedIndoors)
		{
			this.curDesirability = 0f;
			if (false || this.agent.activeArsonist)
			{
				bool flag12 = false;
				if (this.agent.inventory.HasItem("MolotovCocktail"))
				{
					if (this.agent.curArsonTarget != null)
					{
						if (this.agent.curArsonTarget.ora._destroyed)
						{
							this.agent.curArsonTarget = null;
						}
						else
						{
							flag12 = true;
						}
					}
					Agent agent10 = null;
					float num26 = 10000f;
					for (int num27 = 0; num27 < this.gc.playerAgentList.Count; num27++)
					{
						if (this.gc.playerAgentList[num27].bigQuest == "Firefighter")
						{
							Agent agent11 = this.gc.playerAgentList[num27];
							float num28 = Vector2.Distance(this.agent.curPosition, agent11.curPosition);
							if (num28 < num26)
							{
								num26 = num28;
								agent10 = agent11;
							}
						}
					}
					if (!flag12)
					{
						List<ObjectReal> list2 = new List<ObjectReal>();
						for (int num29 = 0; num29 < this.gc.objectRealListActive.Count; num29++)
						{
							ObjectReal objectReal = this.gc.objectRealListActive[num29];
							if (!objectReal.fireProof && !objectReal.cantBeDestroyed && objectReal.damageAccumulates && !objectReal.notRealObject && !this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, objectReal.curTileData) && objectReal.objectName != "Door" && objectReal.objectName != "Window" && !objectReal.blocksView && objectReal.prisonObject == 0 && objectReal.curTileData.privateProperty2 == 0 && !objectReal.canStartFireInObject && !this.agent.arsonTargets.Contains(objectReal))
							{
								bool flag13 = false;
								if (this.agent.arsonTargets.Count > 0 && this.agent.arsonTargets[this.agent.arsonTargets.Count - 1].objectName == objectReal.objectName)
								{
									flag13 = true;
								}
								if (!flag13 && Vector2.Distance(this.agent.curPosition, objectReal.curPosition) > 1.28f && objectReal.fire == null)
								{
									bool flag14 = false;
									if (!this.agent.didArson)
									{
										if (Vector2.Distance(objectReal.curPosition, agent10.curPosition) < 8f)
										{
											flag14 = true;
										}
									}
									else
									{
										flag14 = true;
									}
									if (objectReal.owner != 0 && objectReal.startingChunk != 0)
									{
										bool flag15 = false;
										for (int num30 = 0; num30 < this.gc.agentList.Count; num30++)
										{
											Agent agent12 = this.gc.agentList[num30];
											if (agent12.ownerID == objectReal.owner && agent12.startingChunk == objectReal.owner && !agent12.objectMultAgent._dead)
											{
												flag15 = true;
												break;
											}
										}
										if (!flag15)
										{
											flag14 = false;
										}
									}
									if (flag14)
									{
										list2.Add(objectReal);
									}
								}
							}
						}
						if (list2.Count > 0)
						{
							flag12 = true;
							this.agent.curArsonTarget = list2[global::UnityEngine.Random.Range(0, list2.Count)];
							this.agent.arsonTargets.Add(this.agent.curArsonTarget);
							if (this.agent.curArsonTarget.objectAgent == null)
							{
								this.agent.curArsonTarget.SpawnObjectAgent();
							}
							string text = "Molotov Target: ";
							Agent agent13 = this.agent;
							string text2 = ((agent13 != null) ? agent13.ToString() : null);
							string text3 = " - ";
							ObjectReal curArsonTarget = this.agent.curArsonTarget;
							Debug.Log(text + text2 + text3 + ((curArsonTarget != null) ? curArsonTarget.ToString() : null));
						}
					}
				}
				if (flag12)
				{
					this.curDesirability = 10000f;
				}
				if (this.curDesirability >= this.highestDesirability)
				{
					this.highestDesirability = this.curDesirability;
					this.tempGoalCommitArson.arsonObject = this.agent.curArsonTarget;
					goalType = goalType.CommitArson;
				}
			}
		}
		if (this.highestDesirability < 9.5f)
		{
			float num31 = 0f;
			float num32 = 9999f;
			Noise noise = null;
			float num33 = 0f;
			bool flag16 = false;
			Noise noise2 = null;
			bool flag17 = false;
			if (this.brain.Goals[0].goalCode == goalType.NoiseReact)
			{
				noise2 = this.agent.mostRecentNoise;
				flag17 = true;
			}
			else if (this.agent.mostRecentGoalCode == goalType.NoiseReact && this.agent.mostRecentNoise.distraction)
			{
				noise2 = this.agent.mostRecentNoise;
			}
			if (noise2 != null && (noise2.isActiveAndEnabled || flag17))
			{
				float num34 = Vector2.Distance(this.agent.curPosition, noise2.curPosition);
				float num35 = num34 * 100f * Mathf.Pow(this.agent.curNoiseVol + 1f, 1.5f);
				bool flag18 = false;
				List<NoiseCrime> noiseCrimes = noise2.noiseCrimes;
				for (int num36 = 0; num36 < noiseCrimes.Count; num36++)
				{
					if (noiseCrimes[num36].victim == this.agent)
					{
						num35 = num34 * 100f * Mathf.Pow(this.agent.curNoiseVol + 1f, 1.5f);
						num35 *= 200f;
						num32 = num34;
						flag18 = true;
					}
				}
				if (noise2.type == "DoorHelper" || noise2.type == "Alarm")
				{
					num35 *= 10f;
				}
				if (flag18)
				{
					this.curDesirability = 9.5f;
				}
				else
				{
					this.curDesirability = 9f;
				}
				noise = noise2;
				num31 = num35;
				num33 = this.agent.curNoiseVol;
			}
			List<Noise> noiseList = this.gc.noiseList;
			for (int num37 = 0; num37 < noiseList.Count; num37++)
			{
				Noise noise3 = noiseList[num37];
				float num34 = Vector2.Distance(this.agent.curPosition, noise3.curPosition);
				if (noise3.agent != this.agent && this.brain.Goals[0].goalCode != goalType.Battle && noise3.state == 0 && !this.agent.hasFollowing)
				{
					bool flag19 = true;
					if (this.agent.pathing == 1)
					{
						if ((noise3.volume == 0f || noise3.volume == 0.2f || noise3.volume == 0.5f) && noise3.type != "BulletHitAgent")
						{
							flag19 = false;
						}
						if (this.agent.jobCode == jobType.Follow)
						{
							flag19 = false;
						}
						if (this.agent.canWarn != null)
						{
							flag19 = false;
						}
						if (this.agent.curTileData.tracks && noise3.volume <= 1f)
						{
							flag19 = false;
						}
					}
					if (noise3.agentsHeard.Contains(this.agent))
					{
						flag19 = false;
					}
					if ((noise3.volume == 0f || noise3.type != "BulletHitAgent") && this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
					{
						flag19 = false;
					}
					if (noise3.volume == 0.2f && this.agent.mostRecentGoalCode != goalType.Guard)
					{
						flag19 = false;
					}
					if (noise3.type == "Trespassing" && this.agent.jobCode == jobType.Follow)
					{
						flag19 = false;
					}
					if (noise3.targetAgent != null && noise3.targetAgent != this.agent)
					{
						flag19 = false;
					}
					if (noise3.type == "LoudGuy" && noise3.playfieldObject != null && this.agent.jobCode == jobType.Follow && noise3.playfieldObject.playfieldObjectType == "Agent" && ((Agent)noise3.playfieldObject).isPlayer > 0)
					{
						flag19 = false;
					}
					if (this.agent.dancing && noise3.volume <= 1f && noise3.type != "BulletHitAgent")
					{
						flag19 = false;
					}
					if (this.agent.investigation == 1)
					{
						flag19 = false;
					}
					if (this.agent.angryAtMayor)
					{
						bool flag20 = false;
						for (int num38 = 0; num38 < this.gc.agentList.Count; num38++)
						{
							if (this.gc.agentList[num38].isMayor && this.gc.agentList[num38].dead)
							{
								flag20 = true;
								break;
							}
						}
						if (!flag20)
						{
							flag19 = false;
						}
					}
					if (this.agent.arenaBattler)
					{
						flag19 = false;
					}
					if (noise3.type == "Flee" && this.agent.zombified)
					{
						flag19 = false;
					}
					if (noise3.type == "Joke" && ((this.agent.curTileData.chunkID != noise3.curTileData.chunkID && noise3.curTileData.owner != 0) || this.agent.curTileData.owner != noise3.curTileData.owner || (this.agent.prisoner != noise3.curTileData.prison && !noise3.curTileData.prisonOpened)) && !this.agent.answeringDoor)
					{
						flag19 = false;
					}
					bool flag21 = false;
					if (noise3.type == "DoorHelper")
					{
						if (this.agent.curTileData.chunkID != noise3.curTileData.chunkID || this.agent.curTileData.owner != noise3.curTileData.owner || noise3.doorHelperAgent != this.agent || this.agent.prisoner != 0)
						{
							flag19 = false;
							flag21 = true;
						}
					}
					else if (noise3.type == "WindowHelper")
					{
						if (!this.gc.tileInfo.IsIndoors(this.agent.curPosition) && noise3.windowHelperAgent != this.agent)
						{
							flag19 = false;
						}
						else if ((this.agent.curTileData.chunkID != noise3.curTileData.chunkID || this.agent.curTileData.owner != noise3.curTileData.owner) && noise3.windowHelperAgent != this.agent)
						{
							flag19 = false;
						}
						else if (noise3.windowHelperAgent != this.agent)
						{
							flag19 = false;
						}
						else if (noise3.windowHelperAgent == this.agent && noise3.outsideWindowNoise != null)
						{
							Noise outsideWindowNoise = noise3.outsideWindowNoise;
							float num39 = Vector2.Distance(this.agent.curPosition, outsideWindowNoise.curPosition);
							float noiseDistance = noise3.noiseDistance;
							if (num39 >= noiseDistance)
							{
								flag19 = false;
							}
						}
					}
					else if (noise3.type == "Alarm" && (this.agent.startingChunk != noise3.playfieldObject.startingChunk || (this.agent.ownerID != noise3.curTileData.owner && this.agent.ownerID != 99) || (this.agent.startingSector != 0 && this.agent.startingSector != noise3.playfieldObject.startingSector)))
					{
						flag19 = false;
					}
					if (this.agent.sleeping && noise3.type != "WindowHelper" && (!(noise3.type == "DoorHelper") || !flag21) && noise3.volume < 3f && !this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
					{
						flag19 = noise3.curPosition.x < 4999f && noise3.curTileData.owner > 0;
					}
					else if (this.agent.sleeping && noise3.type == "WindowHelper" && noise3.type2 != "RapOnWindow" && noise3.volume < 3f)
					{
						flag19 = false;
					}
					if (flag19 && (num34 < Mathf.Clamp(noise3.noiseDistance, 0f, this.agent.hearingRange) || (noise3.bulletMadeNoise && num34 < 10.8f)))
					{
						float num35 = num34 * 100f * Mathf.Pow(noise3.volume + 1f, 1.5f);
						bool flag22 = false;
						List<NoiseCrime> noiseCrimes2 = noise3.noiseCrimes;
						for (int num40 = 0; num40 < noiseCrimes2.Count; num40++)
						{
							if (noiseCrimes2[num40].victim == this.agent && (!this.agent.investigatingCrime || num34 != num32))
							{
								num35 *= 10f;
								flag22 = true;
							}
						}
						if (noise3.type == "DoorHelper")
						{
							num35 *= 10f;
							if (noise != null && noise.type == "Joke")
							{
								num35 = 0f;
							}
						}
						if (noise3.type == "Alarm")
						{
							num35 *= 10f;
							if (noise != null && noise.type == "Joke")
							{
								num35 = 0f;
							}
						}
						if (noise3.type == "Joke")
						{
							num35 *= 10f;
							if (noise != null && noise.type == "DoorHelper")
							{
								num35 = num31 + 1f;
							}
						}
						if (num35 >= num31)
						{
							if (flag22)
							{
								this.curDesirability = 9.5f;
							}
							else
							{
								this.curDesirability = 9f;
							}
							noise = noise3;
							num31 = num35;
							num33 = noise3.volume;
						}
						if (noise3.type == "WindowHelper" && noise3.windowHelperAgent == this.agent && !flag16 && this.brain.Goals[0].goalCode != goalType.NoiseReact)
						{
							this.curDesirability = 9f;
							noise = noise3;
							num31 = 9999999f;
							num33 = noise3.volume;
						}
						if (noise3.type == "WindowHelper" && noise3.windowHelperAgent == this.agent && noise3.closestWindow != null && !flag16 && this.brain.Goals[0].goalCode != goalType.NoiseReact)
						{
							this.curDesirability = 9f;
							noise = noise3;
							num31 = 99999990f;
							flag16 = true;
							num33 = noise3.volume;
						}
					}
				}
			}
			if (this.curDesirability >= this.highestDesirability && noise != null)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalNoiseReact.noise = noise;
				this.tempGoalNoiseReact.noisePosition = noise.curPosition;
				goalType = goalType.NoiseReact;
				this.agent.curNoiseVol = num33;
				this.agent.mostRecentNoise = noise;
			}
		}
		if (this.gc.dangerList.Count > 0)
		{
			this.curDesirability = 0f;
			Danger danger3 = null;
			List<Danger> dangerList = this.gc.dangerList;
			for (int num41 = 0; num41 < dangerList.Count; num41++)
			{
				Danger danger4 = dangerList[num41];
				if ((danger4.dangerTypeCode == dangerStatus.Gas || danger4.dangerTypeCode == dangerStatus.Fire || danger4.dangerTypeCode == dangerStatus.BadMusic1 || danger4.dangerTypeCode == dangerStatus.BadMusic2 || danger4.dangerTypeCode == dangerStatus.Water) && danger4.startingChunk == this.agent.startingChunk)
				{
					bool flag23 = true;
					if (danger4.dangerTypeCode == dangerStatus.Fire && danger4.playfieldObject != null && !this.tileInfo.IsIndoors(danger4.playfieldObject.tr.position))
					{
						flag23 = false;
					}
					if (danger4.dangerTypeCode == dangerStatus.Gas && (this.agent.statusEffects.hasStatusEffect("ResistGas") || this.agent.preventStatusEffects || this.agent.hasEmployer || (this.agent.firefighter && (this.agent.mostRecentGoalCode == goalType.FindFire || this.agent.mostRecentGoalCode == goalType.Battle))))
					{
						flag23 = false;
					}
					if (danger4.dangerTypeCode == dangerStatus.Water && this.agent.hasEmployer)
					{
						flag23 = false;
					}
					if (danger4.dangerTypeCode == dangerStatus.BadMusic1)
					{
						if (this.agent.ownerID != 0)
						{
							flag23 = false;
						}
					}
					else if (danger4.dangerTypeCode == dangerStatus.BadMusic2 && this.agent.ownerID != 0)
					{
						flag23 = false;
					}
					if (flag23)
					{
						this.curDesirability = 6f;
						danger3 = danger4;
					}
				}
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalWaitForDangerEnd.danger = danger3;
				goalType = goalType.WaitForDangerEnd;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Guard && !this.agent.hasFled && this.highestDesirability < 5f)
		{
			this.curDesirability = 5f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.Guard;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Patrol && !this.agent.hasFled && this.highestDesirability < 5f)
		{
			this.curDesirability = 5f;
			PatrolPointInterest patrolPointInterest = null;
			List<PatrolPointInterest> patrolPointInterests = this.agent.patrolPointInterests;
			for (int num42 = 0; num42 < patrolPointInterests.Count; num42++)
			{
				PatrolPointInterest patrolPointInterest2 = patrolPointInterests[num42];
				if (patrolPointInterest2.patrolPoint.pointNum == this.agent.curPatrolPoint)
				{
					patrolPointInterest = patrolPointInterest2;
				}
			}
			if (this.curDesirability >= this.highestDesirability && patrolPointInterest != null && patrolPointInterest.patrolPoint != null)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalPatrol.patrolPointInterest = patrolPointInterest;
				this.tempGoalPatrol.patrolPoint = patrolPointInterest.patrolPoint;
				goalType = goalType.Patrol;
			}
		}
		if ((this.agent.defaultGoalCode == goalType.None || this.agent.defaultGoalCode == goalType.CuriousObject) && this.agent.interests.Count > 0)
		{
			this.curDesirability = 0f;
			float num43 = 0f;
			Interest interest = null;
			if (this.agent.interest == null)
			{
				if (this.highestDesirability < 3f)
				{
					List<Interest> interests = this.agent.interests;
					for (int num44 = 0; num44 < interests.Count; num44++)
					{
						Interest interest2 = interests[num44];
						bool flag24 = true;
						if (interest2.playfieldObject.CompareTag("Agent") && !((Agent)interest2.playfieldObject).objectMultAgent._dead)
						{
							flag24 = false;
						}
						if (flag24)
						{
							float num45 = Vector2.Distance(this.agent.curPosition, interest2.playfieldObject.curPosition);
							if (interests.Count == 1)
							{
								interest2.interestValue = interest2.interestValueMax;
							}
							float num46 = 30f * interest2.interestValue / (num45 * 100f);
							if (num46 > num43)
							{
								this.curDesirability = Mathf.Clamp(num46, 0f, 3f);
								interest = interest2;
								num43 = num46;
							}
						}
					}
				}
			}
			else
			{
				this.curDesirability = 3f;
				interest = this.agent.interest;
			}
			if (this.curDesirability >= this.highestDesirability && interest != null && interest.playfieldObject != null)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalCuriousObject.interest = interest;
				this.tempGoalCuriousObject.playfieldObject = interest.playfieldObject;
				goalType = goalType.CuriousObject;
			}
		}
		if (this.agent.investigation > 0 && this.highestDesirability < 0.9f)
		{
			this.curDesirability = 0.9f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalInvestigate.investigatePosition = this.agent.investigatePosition;
				goalType = goalType.Investigate;
			}
		}
		if (this.agent.defaultGoalCode == goalType.GetElectionResults && this.highestDesirability < 2f)
		{
			this.curDesirability = 2f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.GetElectionResults;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Wander && this.highestDesirability < 2f)
		{
			this.curDesirability = 2f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.Wander;
			}
		}
		this.agent.dontWalkGang = false;
		if ((this.agent.defaultGoalCode == goalType.WanderFar && this.highestDesirability < 2f) || (this.agent.enraged && this.curDesirability < 7f))
		{
			if (this.agent.enraged)
			{
				this.curDesirability = 7f;
			}
			else
			{
				this.curDesirability = 2f;
			}
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.WanderFar;
			}
		}
		if (this.agent.defaultGoalCode == goalType.WanderInOwnedProperty && this.highestDesirability < 2f)
		{
			this.curDesirability = 2f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.WanderInOwnedProperty;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Sleep && this.highestDesirability < 1.1f && !this.agent.hasTalkText)
		{
			if (this.agent.cantSleep && this.agent.modLeashes == 1)
			{
				this.agent.SetDefaultGoal("WanderInOwnedProperty");
			}
			else if (this.agent.cantSleep)
			{
				this.agent.SetDefaultGoal("WanderInOwnedProperty");
			}
			else
			{
				this.curDesirability = 1.1f;
				if (this.curDesirability >= this.highestDesirability)
				{
					this.highestDesirability = this.curDesirability;
					goalType = goalType.Sleep;
				}
			}
		}
		if (this.agent.defaultGoalCode == goalType.Sit && this.highestDesirability < 1.1f)
		{
			this.curDesirability = 1.1f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.Sit;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Dance && this.highestDesirability < 1.1f)
		{
			this.curDesirability = 1.1f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.Dance;
			}
		}
		if (this.agent.defaultGoalCode == goalType.IceSkate && this.highestDesirability < 1.1f)
		{
			this.curDesirability = 1.1f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.IceSkate;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Swim && this.highestDesirability < 1.1f)
		{
			this.curDesirability = 1.1f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.Swim;
			}
		}
		if (this.agent.defaultGoalCode == goalType.Joke && this.highestDesirability < 1.1f)
		{
			this.curDesirability = 1.1f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.Joke;
			}
		}
		if (this.agent.defaultGoalCode == goalType.ListenToJokeNPC && this.highestDesirability < 1.1f)
		{
			this.curDesirability = 1.1f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.ListenToJokeNPC;
			}
		}
		if (this.agent.Tripped() || this.agent.dizzy || this.agent.electrocuted || this.agent.hasGettingArrestedByAgent || this.agent.relationships.joiningParty)
		{
			this.curDesirability = 1000000f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.DoNothing;
			}
		}
		if (this.agent.killerRobot)
		{
			this.curDesirability = 10000000f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalRobotFollow.followingAgent = null;
				this.tempGoalRobotFollow.followingAgent = this.gc.playerAgent;
				if (playerAgentList.Count > 1)
				{
					float num47 = 1000000f;
					Agent agent14 = this.gc.playerAgent;
					for (int num48 = 0; num48 < playerAgentList.Count; num48++)
					{
						Agent agent15 = playerAgentList[num48];
						if (Vector2.Distance(agent15.curPosition, this.agent.curPosition) < num47 && !agent15.objectMultAgent._dead && !agent15.ghost && !agent15.finishedLevel)
						{
							agent14 = agent15;
							num47 = Vector2.Distance(agent14.curPosition, this.agent.curPosition);
							this.tempGoalRobotFollow.followingAgent = agent14;
						}
					}
				}
				List<Agent> agentList = this.gc.agentList;
				int num49 = 0;
				while (num49 < agentList.Count)
				{
					Agent agent16 = agentList[num49];
					if (agent16.hologram && !agent16.disappeared)
					{
						if (Vector2.Distance(agent16.curPosition, this.agent.curPosition) < Vector2.Distance(this.tempGoalRobotFollow.followingAgent.curPosition, this.agent.curPosition))
						{
							this.tempGoalRobotFollow.followingAgent = agent16;
							break;
						}
						break;
					}
					else
					{
						num49++;
					}
				}
				if (this.tempGoalRobotFollow.followingAgent != null)
				{
					this.agent.SetOpponent(this.tempGoalRobotFollow.followingAgent);
					goalType = goalType.RobotFollow;
				}
			}
		}
		if (this.agent.butlerBot)
		{
			this.curDesirability = 10000000f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				this.tempGoalRobotClean.cleaningObject = null;
				bool flag25 = true;
				if (this.agent.mostRecentCleaningFocus != null && this.agent.mostRecentCleaningFocus.isAgent)
				{
					Agent playfieldObjectAgent = this.agent.mostRecentCleaningFocus.playfieldObjectAgent;
					flag25 = !playfieldObjectAgent.objectMultAgent._dead || playfieldObjectAgent.resurrect || playfieldObjectAgent.FellInHole() || playfieldObjectAgent.disappeared || playfieldObjectAgent.deadTime < 3f || playfieldObjectAgent.oma.bodyGuarded || this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, playfieldObjectAgent.curTileData) || this.gc.tileInfo.IsIndoors(playfieldObjectAgent.curPosition, false);
				}
				if (flag25)
				{
					float num50 = 1000000f;
					Agent agent17 = null;
					for (int num51 = 0; num51 < this.gc.agentList.Count; num51++)
					{
						Agent agent18 = this.gc.agentList[num51];
						if (agent18.isPlayer == 0 && !agent18.resurrect && agent18.objectMultAgent._dead && !agent18.FellInHole() && !agent18.disappeared && agent18.deadTime >= 3f && !agent18.oma.bodyGuarded && !this.gc.tileInfo.DifferentLockdownZones(this.agent.curTileData, agent18.curTileData) && !this.gc.tileInfo.IsIndoors(agent18.curPosition, false))
						{
							float num52 = Vector2.Distance(agent18.curPosition, this.agent.curPosition);
							if (num52 < num50)
							{
								bool flag26 = true;
								if (this.gc.butlerBotList.Count > 1)
								{
									for (int num53 = 0; num53 < this.gc.butlerBotList.Count; num53++)
									{
										if (this.gc.butlerBotList[num53].mostRecentCleaningFocus == agent18)
										{
											flag26 = false;
										}
									}
								}
								if (agent18.QuestInvolvementFull())
								{
									flag26 = false;
								}
								if (flag26)
								{
									num50 = num52;
									agent17 = agent18;
								}
							}
						}
					}
					if (agent17 != null)
					{
						this.agent.mostRecentCleaningFocus = agent17;
						this.tempGoalRobotClean.cleaningObject = agent17;
					}
				}
				else
				{
					this.tempGoalRobotClean.cleaningObject = this.agent.mostRecentCleaningFocus;
				}
				goalType = goalType.RobotClean;
			}
		}
		if (this.highestDesirability == 0f)
		{
			this.curDesirability = 1f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.Idle;
			}
		}
		if (this.gc.cinematic || this.agent.cinematic || (this.gc.levelType == "Tutorial" && this.agent.agentName == "ResistanceLeader"))
		{
			this.curDesirability = 1000000f;
			if (this.curDesirability >= this.highestDesirability)
			{
				this.highestDesirability = this.curDesirability;
				goalType = goalType.Cinematic;
			}
		}
		if ((this.agent.mostRecentGoalCode == goalType.NoiseReact && goalType != goalType.NoiseReact) || (this.agent.mostRecentGoalCode == goalType.DoJob && goalType != goalType.DoJob))
		{
			this.CancelSearchStaticStateIndicator();
		}
		if (this.agent.mostRecentGoalCode == goalType.Battle && goalType != goalType.Battle)
		{
			if (!this.agent.objectMultAgent._dead && this.agent.agentName == "Assassin" && this.agent.gang > 0)
			{
				this.agent.countdownToInvisible = 10;
			}
		}
		else if (this.agent.countdownToInvisible > 0)
		{
			this.agent.countdownToInvisible--;
			if (this.agent.countdownToInvisible == 0)
			{
				if (!this.agent.objectMultAgent._dead && !this.agent.zombified && goalType != goalType.Battle && goalType != goalType.DoNothing && goalType != goalType.Interact && goalType != goalType.Cinematic && this.agent.slaveOwners.Count == 0)
				{
					this.agent.statusEffects.AddStatusEffect("InvisiblePermanent", false);
				}
				else if (!this.agent.objectMultAgent._dead)
				{
					this.agent.countdownToInvisible = 1;
				}
			}
		}
		switch (goalType)
		{
		case goalType.Battle:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				if (this.agent.mostRecentGoalCode != goalType.Battle && this.agent.mostRecentGoalCode != goalType.Flee)
				{
					if (!this.tempGoalBattle.battlingAgent.objectAgent && (!this.agent.justGotUp || !this.agent.battlingBeforeTrip) && (((!this.agent.oma.rioter || this.agent.isPlayer != 0) && !this.agent.warZoneAgent) || this.tempGoalBattle.battlingAgent.isPlayer != 0) && (((!this.tempGoalBattle.battlingAgent.oma.rioter || this.tempGoalBattle.battlingAgent.isPlayer != 0) && !this.tempGoalBattle.battlingAgent.warZoneAgent) || this.agent.isPlayer != 0))
					{
						bool flag27 = true;
						if (this.agent.zombified)
						{
							flag27 = false;
							if (this.agent.agentName == "Zombie" && this.gc.challenges.Contains("ZombiesWelcome"))
							{
								flag27 = true;
							}
						}
						if (flag27)
						{
							this.gc.spawnerMain.SpawnStateIndicator(this.agent, "StartBattle");
							if (this.tempGoalBattle.battlingAgent != null)
							{
								this.agent.relationships.HurtFriendCheck2(this.tempGoalBattle.battlingAgent);
							}
						}
					}
					this.agent.battlingBeforeTrip = false;
					this.agent.relationships.GetRelationship(this.tempGoalBattle.battlingAgent).canBeSetBack = false;
					if (this.agent.isPlayer == 0 && !this.tempGoalBattle.battlingAgent.objectAgent && (!this.agent.justGotUp || !this.agent.battlingBeforeTrip) && this.agent.SayDialogue("StartBattle") == "")
					{
						this.agent.Say("");
					}
					if (this.agent.agentName == "Assassin" && this.agent.gang > 0)
					{
						this.agent.statusEffects.RemoveStatusEffect("InvisiblePermanent", false);
					}
					if (this.agent.relationships.GetRelationship(this.tempGoalBattle.battlingAgent).hasLOS360)
					{
						this.gc.spawnerMain.SpawnNoise(this.tempGoalBattle.battlingAgent.tr.position, 1f, this.agent, null, this.tempGoalBattle.battlingAgent).playfieldObject = this.agent;
					}
					if (this.tempGoalBattle.battlingAgent.isPlayer > 0)
					{
						Relationship relationship2 = this.agent.relationships.GetRelationship(this.tempGoalBattle.battlingAgent);
						if (!relationship2.didAnger)
						{
							this.agent.relationships.AddToAngerStat(this.tempGoalBattle.battlingAgent, relationship2);
						}
						if (!relationship2.didHostile)
						{
							relationship2.didHostile = true;
							this.gc.stats.AddToStat(this.tempGoalBattle.battlingAgent, "Hostiled", 1);
						}
					}
				}
				if ((this.agent.oma.secretWerewolf || this.agent.originalWerewolf) && this.agent.isPlayer == 0 && (this.agent.agentName != "WerewolfB" || this.agent.specialAbility == "WerewolfTransform") && (!this.agent.zombified || !(this.agent.agentOriginalName != "Zombie") || this.agent.originalWerewolf))
				{
					bool flag28 = false;
					if (this.agent.inventory.equippedSpecialAbility != null)
					{
						if (this.agent.oma.secretWerewolf)
						{
							flag28 = true;
						}
						else if (this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
						{
							flag28 = true;
						}
					}
					else
					{
						flag28 = true;
					}
					if (flag28)
					{
						this.agent.statusEffects.WerewolfTransformStart();
						this.agent.objectMult.SpecialAbility("WerewolfTransform", null);
					}
				}
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalBattle
				{
					battlingAgent = this.tempGoalBattle.battlingAgent
				});
				this.agent.agentActive = true;
				this.agent.cantSleep = true;
				this.agent.SetRunBackToPosition(true);
			}
			else if (((GoalBattle)this.brain.Goals[0]).battlingAgent != this.tempGoalBattle.battlingAgent)
			{
				this.SwitchGoal(new GoalBattle
				{
					battlingAgent = this.tempGoalBattle.battlingAgent
				});
			}
			break;
		case goalType.Flee:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				if (this.agent.mostRecentGoalCode != goalType.Flee && this.agent.isPlayer == 0 && !this.tempGoalFlee.fleeingAgent.objectAgent && !this.agent.hasStealingFromAgent && this.agent.SayDialogue("FleeBattle") == "")
				{
					this.agent.Say("");
				}
				if ((this.agent.oma.secretWerewolf || this.agent.originalWerewolf) && this.agent.isPlayer == 0 && (this.agent.agentName != "WerewolfB" || this.agent.specialAbility == "WerewolfTransform") && (!this.agent.zombified || !(this.agent.agentOriginalName != "Zombie") || this.agent.originalWerewolf) && this.agent.inventory.equippedSpecialAbility.invItemCount == 0)
				{
					this.agent.statusEffects.WerewolfTransformStart();
					this.agent.objectMult.SpecialAbility("WerewolfTransform", null);
				}
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalFlee
				{
					fleeingAgent = this.tempGoalFlee.fleeingAgent
				});
				this.agent.agentActive = true;
				this.agent.cantSleep = true;
				this.agent.SetRunBackToPosition(true);
				this.agent.hasFled = true;
				if (this.agent.defaultGoalCode != goalType.WanderFar && this.agent.ownerID != 0 && !this.agent.shrunk && !this.agent.oma.shookDown && (!this.tempGoalFlee.fleeingAgent.statusEffects.hasTrait("Shakedowner") || !this.agent.CanShakeDown()))
				{
					this.agent.SetDefaultGoal("WanderFar");
				}
			}
			else if (((GoalFlee)this.brain.Goals[0]).fleeingAgent != this.tempGoalFlee.fleeingAgent)
			{
				this.SwitchGoal(new GoalFlee
				{
					fleeingAgent = this.tempGoalFlee.fleeingAgent
				});
			}
			break;
		case goalType.FleeDanger:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				if (this.agent.mostRecentGoalCode != goalType.FleeDanger && this.agent.isPlayer == 0 && this.agent.SayDialogue("FleeDanger") == "")
				{
					this.agent.Say("");
				}
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalFleeDanger
				{
					danger = this.tempGoalFleeDanger.danger,
					dangerType = this.tempGoalFleeDanger.dangerType,
					dangerTypeCode = this.tempGoalFleeDanger.dangerTypeCode,
					dangerPos = this.tempGoalFleeDanger.dangerPos
				});
				this.agent.agentActive = true;
				this.agent.cantSleep = true;
				this.agent.SetRunBackToPosition(true);
			}
			else if (((GoalFleeDanger)this.brain.Goals[0]).danger != this.tempGoalFleeDanger.danger)
			{
				this.SwitchGoal(new GoalFleeDanger
				{
					danger = this.tempGoalFleeDanger.danger,
					dangerType = this.tempGoalFleeDanger.dangerType,
					dangerTypeCode = this.tempGoalFleeDanger.dangerTypeCode,
					dangerPos = this.tempGoalFleeDanger.dangerPos
				});
			}
			break;
		case goalType.Follow:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalFollow
				{
					followingAgent = this.tempGoalFollow.followingAgent
				});
				this.agent.agentActive = true;
				this.agent.SetRunBackToPosition(true);
			}
			else if (((GoalFollow)this.brain.Goals[0]).followingAgent != this.tempGoalFollow.followingAgent)
			{
				this.SwitchGoal(new GoalFollow
				{
					followingAgent = this.tempGoalFollow.followingAgent
				});
			}
			break;
		case goalType.Interact:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalInteract
				{
					interactingAgent = this.tempGoalInteract.interactingAgent
				});
				this.agent.agentActive = true;
			}
			else if (((GoalInteract)this.brain.Goals[0]).interactingAgent != this.tempGoalInteract.interactingAgent)
			{
				this.SwitchGoal(new GoalInteract
				{
					interactingAgent = this.tempGoalInteract.interactingAgent
				});
			}
			break;
		case goalType.WalkToExit:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalWalkToExit
				{
					myObject = this.tempGoalWalkToExit.myObject,
					escorting = this.tempGoalWalkToExit.escorting,
					myFinalDestPosition = this.tempGoalWalkToExit.myFinalDestPosition
				});
				this.agent.agentActive = false;
			}
			break;
		case goalType.DoJob:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalDoJob
				{
					workingForAgent = this.tempGoalDoJob.workingForAgent,
					curJob = this.tempGoalDoJob.curJob,
					curJobCode = this.tempGoalDoJob.curJobCode,
					assignedPos = this.tempGoalDoJob.assignedPos,
					assignedAgent = this.tempGoalDoJob.assignedAgent,
					assignedObject = this.tempGoalDoJob.assignedObject
				});
				this.agent.agentActive = true;
				this.agent.SetRunBackToPosition(true);
			}
			else
			{
				GoalDoJob goalDoJob = (GoalDoJob)this.brain.Goals[0];
				if (goalDoJob.workingForAgent != this.tempGoalDoJob.workingForAgent)
				{
					this.SwitchGoal(new GoalDoJob
					{
						workingForAgent = this.tempGoalDoJob.workingForAgent,
						curJob = this.tempGoalDoJob.curJob,
						curJobCode = this.tempGoalDoJob.curJobCode,
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent,
						assignedObject = this.tempGoalDoJob.assignedObject
					});
				}
				else if (goalDoJob.curJobCode != this.tempGoalDoJob.curJobCode)
				{
					this.SwitchGoal(new GoalDoJob
					{
						workingForAgent = this.tempGoalDoJob.workingForAgent,
						curJob = this.tempGoalDoJob.curJob,
						curJobCode = this.tempGoalDoJob.curJobCode,
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent,
						assignedObject = this.tempGoalDoJob.assignedObject
					});
				}
				else if (goalDoJob.assignedPos != this.tempGoalDoJob.assignedPos)
				{
					this.SwitchGoal(new GoalDoJob
					{
						workingForAgent = this.tempGoalDoJob.workingForAgent,
						curJob = this.tempGoalDoJob.curJob,
						curJobCode = this.tempGoalDoJob.curJobCode,
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent,
						assignedObject = this.tempGoalDoJob.assignedObject
					});
				}
				else if (goalDoJob.assignedAgent != this.tempGoalDoJob.assignedAgent)
				{
					this.SwitchGoal(new GoalDoJob
					{
						workingForAgent = this.tempGoalDoJob.workingForAgent,
						curJob = this.tempGoalDoJob.curJob,
						curJobCode = this.tempGoalDoJob.curJobCode,
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent,
						assignedObject = this.tempGoalDoJob.assignedObject
					});
				}
				else if (goalDoJob.assignedObject != this.tempGoalDoJob.assignedObject)
				{
					this.SwitchGoal(new GoalDoJob
					{
						workingForAgent = this.tempGoalDoJob.workingForAgent,
						curJob = this.tempGoalDoJob.curJob,
						curJobCode = this.tempGoalDoJob.curJobCode,
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent,
						assignedObject = this.tempGoalDoJob.assignedObject
					});
				}
			}
			break;
		case goalType.NoiseReact:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalNoiseReact
				{
					noise = this.tempGoalNoiseReact.noise,
					noisePosition = this.tempGoalNoiseReact.noisePosition
				});
				this.agent.agentActive = true;
				this.agent.goBackToPosition = true;
			}
			else if (((GoalNoiseReact)this.brain.Goals[0]).noise != this.tempGoalNoiseReact.noise)
			{
				this.SwitchGoal(new GoalNoiseReact
				{
					noise = this.tempGoalNoiseReact.noise,
					noisePosition = this.tempGoalNoiseReact.noisePosition
				});
			}
			if (this.agent.gang != 0)
			{
				List<Agent> gangMembers2 = this.agent.gangMembers;
				for (int num54 = 0; num54 < gangMembers2.Count; num54++)
				{
					Agent agent19 = gangMembers2[num54];
					if (agent19.gang == this.agent.gang && !agent19.objectMultAgent._dead && agent19 != this.agent && (agent19.mostRecentGoalCode == goalType.WanderFar || agent19.mostRecentGoalCode == goalType.GetElectionResults) && !this.agent.investigatingCrime)
					{
						this.agent.dontWalkGang = true;
					}
				}
			}
			break;
		case goalType.WaitForDangerEnd:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalWaitForDangerEnd
				{
					danger = this.tempGoalWaitForDangerEnd.danger
				});
				this.agent.agentActive = true;
			}
			break;
		case goalType.Patrol:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalPatrol
				{
					patrolPoint = this.tempGoalPatrol.patrolPoint,
					patrolPointInterest = this.tempGoalPatrol.patrolPointInterest
				});
				this.agent.agentActive = false;
			}
			else if (((GoalPatrol)this.brain.Goals[0]).patrolPointInterest != this.tempGoalPatrol.patrolPointInterest)
			{
				this.SwitchGoal(new GoalPatrol
				{
					patrolPoint = this.tempGoalPatrol.patrolPoint,
					patrolPointInterest = this.tempGoalPatrol.patrolPointInterest
				});
			}
			break;
		case goalType.CuriousObject:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalCuriousObject
				{
					interest = this.tempGoalCuriousObject.interest,
					playfieldObject = this.tempGoalCuriousObject.playfieldObject
				});
				this.agent.agentActive = false;
			}
			else if (((GoalCuriousObject)this.brain.Goals[0]).interest != this.tempGoalCuriousObject.interest)
			{
				this.SwitchGoal(new GoalCuriousObject
				{
					interest = this.tempGoalCuriousObject.interest,
					playfieldObject = this.tempGoalCuriousObject.playfieldObject
				});
			}
			break;
		case goalType.Investigate:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalInvestigate
				{
					investigatePosition = this.tempGoalInvestigate.investigatePosition
				});
				this.agent.agentActive = true;
			}
			else if (((GoalInvestigate)this.brain.Goals[0]).investigatePosition != this.tempGoalInvestigate.investigatePosition)
			{
				this.SwitchGoal(new GoalInvestigate
				{
					investigatePosition = this.tempGoalInvestigate.investigatePosition
				});
			}
			break;
		case goalType.Wander:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalWander goalWander = new GoalWander();
				this.SwitchGoal(goalWander);
				this.agent.agentActive = false;
			}
			break;
		case goalType.Sleep:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalSleep goalSleep = new GoalSleep();
				this.SwitchGoal(goalSleep);
				this.agent.agentActive = false;
				if (Vector2.Distance(this.agent.curPosition, this.agent.originalLocation) > 0.4f)
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case goalType.DoNothing:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalDoNothing goalDoNothing = new GoalDoNothing();
				this.SwitchGoal(goalDoNothing);
				this.agent.agentActive = true;
			}
			break;
		case goalType.RobotFollow:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalRobotFollow
				{
					followingAgent = this.tempGoalRobotFollow.followingAgent
				});
				this.agent.agentActive = true;
			}
			else if (((GoalRobotFollow)this.brain.Goals[0]).followingAgent != this.tempGoalRobotFollow.followingAgent)
			{
				this.SwitchGoal(new GoalRobotFollow
				{
					followingAgent = this.tempGoalRobotFollow.followingAgent
				});
			}
			break;
		case goalType.Idle:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalIdle goalIdle = new GoalIdle();
				this.SwitchGoal(goalIdle);
				this.agent.agentActive = false;
			}
			break;
		case goalType.Cinematic:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalCinematic goalCinematic = new GoalCinematic();
				this.SwitchGoal(goalCinematic);
				this.agent.agentActive = false;
			}
			break;
		case goalType.Guard:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalGuard goalGuard = new GoalGuard();
				this.SwitchGoal(goalGuard);
				this.agent.agentActive = false;
				if (Vector2.Distance(this.agent.curPosition, this.agent.startingPosition) > 0.4f)
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case goalType.WanderInOwnedProperty:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalWanderInOwnedProperty goalWanderInOwnedProperty = new GoalWanderInOwnedProperty();
				this.SwitchGoal(goalWanderInOwnedProperty);
				this.agent.agentActive = false;
			}
			break;
		case goalType.WanderFar:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				if (this.agent.gangLeader)
				{
					for (int num55 = 0; num55 < this.agent.gangMembers.Count; num55++)
					{
						Agent agent20 = this.agent.gangMembers[num55];
						if (agent20.gang == this.agent.gang && agent20.agentID != this.agent.agentID && !agent20.hasEmployer)
						{
							agent20.SetFollowing(null);
						}
					}
				}
				GoalWanderFar goalWanderFar = new GoalWanderFar();
				this.SwitchGoal(goalWanderFar);
				if (this.agent.killForQuest == null && this.agent.rescueForQuest == null && (!(this.agent.agentName == "Assassin") || this.agent.gang <= 0) && !this.agent.alwaysActiveWanderFar)
				{
					this.agent.agentActive = false;
				}
				else
				{
					this.agent.agentActive = true;
				}
			}
			if (this.agent.gang != 0)
			{
				List<Agent> gangMembers3 = this.agent.gangMembers;
				for (int num56 = 0; num56 < gangMembers3.Count; num56++)
				{
					Agent agent21 = gangMembers3[num56];
					if (agent21.gang == this.agent.gang && !agent21.objectMultAgent._dead && agent21 != this.agent && agent21.mostRecentGoalCode == goalType.NoiseReact && !agent21.investigatingCrime)
					{
						this.agent.dontWalkGang = true;
					}
				}
			}
			break;
		case goalType.Dance:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalDance goalDance = new GoalDance();
				this.SwitchGoal(goalDance);
				this.agent.agentActive = false;
				if (Vector2.Distance(this.agent.curPosition, this.agent.startingPosition) > 0.4f)
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case goalType.Joke:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalJoke goalJoke = new GoalJoke();
				this.SwitchGoal(goalJoke);
				this.agent.agentActive = false;
				if (Vector2.Distance(this.agent.curPosition, this.agent.startingPosition) > 0.4f)
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case goalType.ListenToJokeNPC:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalListenToJokeNPC goalListenToJokeNPC = new GoalListenToJokeNPC();
				this.SwitchGoal(goalListenToJokeNPC);
				this.agent.agentActive = false;
				if (Vector2.Distance(this.agent.curPosition, this.agent.startingPosition) > 0.4f)
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case goalType.Sit:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalSit goalSit = new GoalSit();
				this.SwitchGoal(goalSit);
				this.agent.agentActive = false;
				if (Vector2.Distance(this.agent.curPosition, this.agent.originalLocation) > 0.4f)
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case goalType.Steal:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalSteal
				{
					stealingFromAgent = this.tempGoalSteal.stealingFromAgent
				});
				this.agent.agentActive = true;
			}
			break;
		case goalType.IceSkate:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalIceSkate goalIceSkate = new GoalIceSkate();
				this.SwitchGoal(goalIceSkate);
				this.agent.agentActive = false;
			}
			break;
		case goalType.Swim:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalSwim goalSwim = new GoalSwim();
				this.SwitchGoal(goalSwim);
				this.agent.agentActive = false;
			}
			break;
		case goalType.FindFire:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalFindFire
				{
					fire = this.tempGoalFindFire.fire
				});
				this.agent.agentActive = true;
			}
			else if (((GoalFindFire)this.brain.Goals[0]).fire != this.tempGoalFindFire.fire)
			{
				this.SwitchGoal(new GoalFindFire
				{
					fire = this.tempGoalFindFire.fire
				});
			}
			break;
		case goalType.RobotClean:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalRobotClean
				{
					cleaningObject = this.tempGoalRobotClean.cleaningObject
				});
				this.agent.agentActive = true;
			}
			else
			{
				if (((GoalRobotClean)this.brain.Goals[0]).cleaningObject != this.tempGoalRobotClean.cleaningObject)
				{
					this.SwitchGoal(new GoalRobotClean
					{
						cleaningObject = this.tempGoalRobotClean.cleaningObject
					});
				}
				this.agent.agentActive = true;
			}
			break;
		case goalType.Bite:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalBite
				{
					bitingTarget = this.tempGoalBite.bitingTarget
				});
				this.agent.agentActive = true;
			}
			break;
		case goalType.Cannibalize:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalCannibalize
				{
					cannibalizingTarget = this.tempGoalCannibalize.cannibalizingTarget
				});
				this.agent.agentActive = true;
			}
			break;
		case goalType.GoGet:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalGoGet
				{
					item = this.tempGoalGoGet.item
				});
				this.agent.agentActive = true;
			}
			break;
		case goalType.GetElectionResults:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				GoalGetElectionResults goalGetElectionResults = new GoalGetElectionResults();
				this.SwitchGoal(goalGetElectionResults);
				this.agent.agentActive = true;
			}
			if (this.agent.gang != 0)
			{
				List<Agent> gangMembers4 = this.agent.gangMembers;
				for (int num57 = 0; num57 < gangMembers4.Count; num57++)
				{
					Agent agent22 = gangMembers4[num57];
					if (agent22.gang == this.agent.gang && !agent22.objectMultAgent._dead && agent22 != this.agent && agent22.mostRecentGoalCode == goalType.NoiseReact && !agent22.investigatingCrime)
					{
						this.agent.dontWalkGang = true;
					}
				}
			}
			break;
		case goalType.CommitArson:
			if (goalType != this.brain.Goals[0].goalCode)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalCommitArson
				{
					arsonObject = this.tempGoalCommitArson.arsonObject
				});
				this.agent.agentActive = true;
			}
			else if (((GoalCommitArson)this.brain.Goals[0]).arsonObject != this.tempGoalCommitArson.arsonObject)
			{
				this.SwitchGoal(new GoalCommitArson
				{
					arsonObject = this.tempGoalCommitArson.arsonObject
				});
			}
			break;
		}
		this.agent.justHitByAgent = this.gc.dummyAgent;
		this.agent.hasJustHitByAgent = false;
	}

	public void SwitchGoal(Goal newGoal)
	{
		this.brain.Goals[0].Terminate();
		this.brain.Goals.RemoveAt(0);
		newGoal.gc = this.gc;
		newGoal.agent = this.agent;
		newGoal.brain = this.brain;
		this.brain.Goals.Insert(0, newGoal);
		this.agent.mostRecentGoal = newGoal.goalName;
		string mostRecentGoal = this.agent.mostRecentGoal;
		if (mostRecentGoal != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(mostRecentGoal);
			if (num <= 1907784964U)
			{
				if (num <= 1148330256U)
				{
					if (num <= 506378735U)
					{
						if (num <= 345883730U)
						{
							if (num != 218537937U)
							{
								if (num == 345883730U)
								{
									if (mostRecentGoal == "IceSkate")
									{
										this.agent.mostRecentGoalCode = goalType.IceSkate;
										goto IL_084D;
									}
								}
							}
							else if (mostRecentGoal == "WaitForDangerEnd")
							{
								this.agent.mostRecentGoalCode = goalType.WaitForDangerEnd;
								goto IL_084D;
							}
						}
						else if (num != 498879471U)
						{
							if (num == 506378735U)
							{
								if (mostRecentGoal == "Interact")
								{
									this.agent.mostRecentGoalCode = goalType.Interact;
									goto IL_084D;
								}
							}
						}
						else if (mostRecentGoal == "Bite")
						{
							this.agent.mostRecentGoalCode = goalType.Bite;
							goto IL_084D;
						}
					}
					else if (num <= 687721318U)
					{
						if (num != 683420671U)
						{
							if (num == 687721318U)
							{
								if (mostRecentGoal == "Joke")
								{
									this.agent.mostRecentGoalCode = goalType.Joke;
									goto IL_084D;
								}
							}
						}
						else if (mostRecentGoal == "Sit")
						{
							this.agent.mostRecentGoalCode = goalType.Sit;
							goto IL_084D;
						}
					}
					else if (num != 799419560U)
					{
						if (num != 1019379486U)
						{
							if (num == 1148330256U)
							{
								if (mostRecentGoal == "NoiseReact")
								{
									this.agent.mostRecentGoalCode = goalType.NoiseReact;
									goto IL_084D;
								}
							}
						}
						else if (mostRecentGoal == "FindFire")
						{
							this.agent.mostRecentGoalCode = goalType.FindFire;
							goto IL_084D;
						}
					}
					else if (mostRecentGoal == "Sleep")
					{
						this.agent.mostRecentGoalCode = goalType.Sleep;
						goto IL_084D;
					}
				}
				else if (num <= 1611542561U)
				{
					if (num <= 1323004386U)
					{
						if (num != 1168775091U)
						{
							if (num == 1323004386U)
							{
								if (mostRecentGoal == "RobotFollow")
								{
									this.agent.mostRecentGoalCode = goalType.RobotFollow;
									goto IL_084D;
								}
							}
						}
						else if (mostRecentGoal == "Idle")
						{
							this.agent.mostRecentGoalCode = goalType.Idle;
							goto IL_084D;
						}
					}
					else if (num != 1328214101U)
					{
						if (num == 1611542561U)
						{
							if (mostRecentGoal == "Flee")
							{
								this.agent.mostRecentGoalCode = goalType.Flee;
								goto IL_084D;
							}
						}
					}
					else if (mostRecentGoal == "WanderInOwnedProperty")
					{
						this.agent.mostRecentGoalCode = goalType.WanderInOwnedProperty;
						goto IL_084D;
					}
				}
				else if (num <= 1733076351U)
				{
					if (num != 1728706612U)
					{
						if (num == 1733076351U)
						{
							if (mostRecentGoal == "ListenToJokeNPC")
							{
								this.agent.mostRecentGoalCode = goalType.ListenToJokeNPC;
								goto IL_084D;
							}
						}
					}
					else if (mostRecentGoal == "Wander")
					{
						this.agent.mostRecentGoalCode = goalType.Wander;
						goto IL_084D;
					}
				}
				else if (num != 1777000705U)
				{
					if (num != 1899504005U)
					{
						if (num == 1907784964U)
						{
							if (mostRecentGoal == "RobotClean")
							{
								this.agent.mostRecentGoalCode = goalType.RobotClean;
								goto IL_084D;
							}
						}
					}
					else if (mostRecentGoal == "GoGet")
					{
						this.agent.mostRecentGoalCode = goalType.GoGet;
						goto IL_084D;
					}
				}
				else if (mostRecentGoal == "Tattle")
				{
					this.agent.mostRecentGoalCode = goalType.Tattle;
					goto IL_084D;
				}
			}
			else if (num <= 2895700795U)
			{
				if (num <= 2115708535U)
				{
					if (num <= 2061591163U)
					{
						if (num != 2051115897U)
						{
							if (num == 2061591163U)
							{
								if (mostRecentGoal == "Cannibalize")
								{
									this.agent.mostRecentGoalCode = goalType.Cannibalize;
									goto IL_084D;
								}
							}
						}
						else if (mostRecentGoal == "WalkToExit")
						{
							this.agent.mostRecentGoalCode = goalType.WalkToExit;
							goto IL_084D;
						}
					}
					else if (num != 2093736698U)
					{
						if (num == 2115708535U)
						{
							if (mostRecentGoal == "DoJob")
							{
								this.agent.mostRecentGoalCode = goalType.DoJob;
								goto IL_084D;
							}
						}
					}
					else if (mostRecentGoal == "FleeDanger")
					{
						this.agent.mostRecentGoalCode = goalType.FleeDanger;
						goto IL_084D;
					}
				}
				else if (num <= 2508183895U)
				{
					if (num != 2326625680U)
					{
						if (num == 2508183895U)
						{
							if (mostRecentGoal == "Battle")
							{
								this.agent.mostRecentGoalCode = goalType.Battle;
								goto IL_084D;
							}
						}
					}
					else if (mostRecentGoal == "Follow")
					{
						this.agent.mostRecentGoalCode = goalType.Follow;
						goto IL_084D;
					}
				}
				else if (num != 2710493437U)
				{
					if (num != 2781077588U)
					{
						if (num == 2895700795U)
						{
							if (mostRecentGoal == "Patrol")
							{
								this.agent.mostRecentGoalCode = goalType.Patrol;
								goto IL_084D;
							}
						}
					}
					else if (mostRecentGoal == "Investigate")
					{
						this.agent.mostRecentGoalCode = goalType.Investigate;
						goto IL_084D;
					}
				}
				else if (mostRecentGoal == "CommitArson")
				{
					this.agent.mostRecentGoalCode = goalType.CommitArson;
					goto IL_084D;
				}
			}
			else if (num <= 3515770382U)
			{
				if (num <= 3226267150U)
				{
					if (num != 3040901632U)
					{
						if (num == 3226267150U)
						{
							if (mostRecentGoal == "Cinematic")
							{
								this.agent.mostRecentGoalCode = goalType.Cinematic;
								goto IL_084D;
							}
						}
					}
					else if (mostRecentGoal == "Steal")
					{
						this.agent.mostRecentGoalCode = goalType.Steal;
						goto IL_084D;
					}
				}
				else if (num != 3390024508U)
				{
					if (num == 3515770382U)
					{
						if (mostRecentGoal == "Guard")
						{
							this.agent.mostRecentGoalCode = goalType.Guard;
							goto IL_084D;
						}
					}
				}
				else if (mostRecentGoal == "Dance")
				{
					this.agent.mostRecentGoalCode = goalType.Dance;
					goto IL_084D;
				}
			}
			else if (num <= 4060504109U)
			{
				if (num != 3743428946U)
				{
					if (num == 4060504109U)
					{
						if (mostRecentGoal == "Swim")
						{
							this.agent.mostRecentGoalCode = goalType.Swim;
							goto IL_084D;
						}
					}
				}
				else if (mostRecentGoal == "CuriousObject")
				{
					this.agent.mostRecentGoalCode = goalType.CuriousObject;
					goto IL_084D;
				}
			}
			else if (num != 4062457541U)
			{
				if (num != 4067749446U)
				{
					if (num == 4126991905U)
					{
						if (mostRecentGoal == "DoNothing")
						{
							this.agent.mostRecentGoalCode = goalType.DoNothing;
							goto IL_084D;
						}
					}
				}
				else if (mostRecentGoal == "GetElectionResults")
				{
					this.agent.mostRecentGoalCode = goalType.GetElectionResults;
					goto IL_084D;
				}
			}
			else if (mostRecentGoal == "WanderFar")
			{
				this.agent.mostRecentGoalCode = goalType.WanderFar;
				goto IL_084D;
			}
		}
		this.agent.mostRecentGoalCode = goalType.None;
		IL_084D:
		if (this.agent.mostRecentGoalCode == goalType.Battle || this.agent.mostRecentGoalCode == goalType.Flee || this.agent.mostRecentGoalCode == goalType.DoJob || this.agent.mostRecentGoalCode == goalType.RobotFollow)
		{
			this.agent.relationships.lastSawGoalSpecial = true;
		}
		else
		{
			this.agent.relationships.lastSawGoalSpecial = false;
		}
		if (this.gc.multiplayerMode)
		{
			this.SendMostRecentGoalByte();
		}
	}

	public void CancelSearchStaticStateIndicator()
	{
		if (this.agent.stateIndicator != null)
		{
			if (this.agent.stateIndicator.curAnim == "SearchStatic")
			{
				this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
				return;
			}
			if (this.agent.stateIndicator.curAnim == "Search")
			{
				this.agent.stateIndicator.setSearchToNoAnim = true;
			}
		}
	}

	public void SendMostRecentGoalByte()
	{
		string mostRecentGoal = this.agent.mostRecentGoal;
		if (mostRecentGoal != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(mostRecentGoal);
			if (num <= 1907784964U)
			{
				if (num <= 1148330256U)
				{
					if (num <= 506378735U)
					{
						if (num <= 345883730U)
						{
							if (num != 218537937U)
							{
								if (num == 345883730U)
								{
									if (mostRecentGoal == "IceSkate")
									{
										this.agent.mostRecentGoalByte = 28;
										return;
									}
								}
							}
							else if (mostRecentGoal == "WaitForDangerEnd")
							{
								this.agent.mostRecentGoalByte = 9;
								return;
							}
						}
						else if (num != 498879471U)
						{
							if (num == 506378735U)
							{
								if (mostRecentGoal == "Interact")
								{
									this.agent.mostRecentGoalByte = 5;
									return;
								}
							}
						}
						else if (mostRecentGoal == "Bite")
						{
							this.agent.mostRecentGoalByte = 32;
							return;
						}
					}
					else if (num <= 687721318U)
					{
						if (num != 683420671U)
						{
							if (num == 687721318U)
							{
								if (mostRecentGoal == "Joke")
								{
									this.agent.mostRecentGoalByte = 24;
									return;
								}
							}
						}
						else if (mostRecentGoal == "Sit")
						{
							this.agent.mostRecentGoalByte = 26;
							return;
						}
					}
					else if (num != 799419560U)
					{
						if (num != 1019379486U)
						{
							if (num == 1148330256U)
							{
								if (mostRecentGoal == "NoiseReact")
								{
									this.agent.mostRecentGoalByte = 8;
									return;
								}
							}
						}
						else if (mostRecentGoal == "FindFire")
						{
							this.agent.mostRecentGoalByte = 30;
							return;
						}
					}
					else if (mostRecentGoal == "Sleep")
					{
						this.agent.mostRecentGoalByte = 16;
						return;
					}
				}
				else if (num <= 1611542561U)
				{
					if (num <= 1323004386U)
					{
						if (num != 1168775091U)
						{
							if (num == 1323004386U)
							{
								if (mostRecentGoal == "RobotFollow")
								{
									this.agent.mostRecentGoalByte = 18;
									return;
								}
							}
						}
						else if (mostRecentGoal == "Idle")
						{
							this.agent.mostRecentGoalByte = 19;
							return;
						}
					}
					else if (num != 1328214101U)
					{
						if (num == 1611542561U)
						{
							if (mostRecentGoal == "Flee")
							{
								this.agent.mostRecentGoalByte = 2;
								return;
							}
						}
					}
					else if (mostRecentGoal == "WanderInOwnedProperty")
					{
						this.agent.mostRecentGoalByte = 21;
						return;
					}
				}
				else if (num <= 1733076351U)
				{
					if (num != 1728706612U)
					{
						if (num == 1733076351U)
						{
							if (mostRecentGoal == "ListenToJokeNPC")
							{
								this.agent.mostRecentGoalByte = 25;
								return;
							}
						}
					}
					else if (mostRecentGoal == "Wander")
					{
						this.agent.mostRecentGoalByte = 14;
						return;
					}
				}
				else if (num != 1777000705U)
				{
					if (num != 1899504005U)
					{
						if (num == 1907784964U)
						{
							if (mostRecentGoal == "RobotClean")
							{
								this.agent.mostRecentGoalByte = 31;
								return;
							}
						}
					}
					else if (mostRecentGoal == "GoGet")
					{
						this.agent.mostRecentGoalByte = 34;
						return;
					}
				}
				else if (mostRecentGoal == "Tattle")
				{
					this.agent.mostRecentGoalByte = 22;
					return;
				}
			}
			else if (num <= 2781077588U)
			{
				if (num <= 2115708535U)
				{
					if (num <= 2061591163U)
					{
						if (num != 2051115897U)
						{
							if (num == 2061591163U)
							{
								if (mostRecentGoal == "Cannibalize")
								{
									this.agent.mostRecentGoalByte = 33;
									return;
								}
							}
						}
						else if (mostRecentGoal == "WalkToExit")
						{
							this.agent.mostRecentGoalByte = 6;
							return;
						}
					}
					else if (num != 2093736698U)
					{
						if (num == 2115708535U)
						{
							if (mostRecentGoal == "DoJob")
							{
								this.agent.mostRecentGoalByte = 7;
								return;
							}
						}
					}
					else if (mostRecentGoal == "FleeDanger")
					{
						this.agent.mostRecentGoalByte = 3;
						return;
					}
				}
				else if (num <= 2326625680U)
				{
					if (num != 2166136261U)
					{
						if (num == 2326625680U)
						{
							if (mostRecentGoal == "Follow")
							{
								this.agent.mostRecentGoalByte = 4;
								return;
							}
						}
					}
					else if (mostRecentGoal != null)
					{
						if (mostRecentGoal.Length == 0)
						{
							this.agent.mostRecentGoalByte = 0;
							return;
						}
					}
				}
				else if (num != 2508183895U)
				{
					if (num != 2710493437U)
					{
						if (num == 2781077588U)
						{
							if (mostRecentGoal == "Investigate")
							{
								this.agent.mostRecentGoalByte = 13;
								return;
							}
						}
					}
					else if (mostRecentGoal == "CommitArson")
					{
						this.agent.mostRecentGoalByte = 36;
						return;
					}
				}
				else if (mostRecentGoal == "Battle")
				{
					this.agent.mostRecentGoalByte = 1;
					return;
				}
			}
			else if (num <= 3515770382U)
			{
				if (num <= 3040901632U)
				{
					if (num != 2895700795U)
					{
						if (num == 3040901632U)
						{
							if (mostRecentGoal == "Steal")
							{
								this.agent.mostRecentGoalByte = 27;
								return;
							}
						}
					}
					else if (mostRecentGoal == "Patrol")
					{
						this.agent.mostRecentGoalByte = 11;
						return;
					}
				}
				else if (num != 3226267150U)
				{
					if (num != 3390024508U)
					{
						if (num == 3515770382U)
						{
							if (mostRecentGoal == "Guard")
							{
								this.agent.mostRecentGoalByte = 10;
								return;
							}
						}
					}
					else if (mostRecentGoal == "Dance")
					{
						this.agent.mostRecentGoalByte = 23;
						return;
					}
				}
				else if (mostRecentGoal == "Cinematic")
				{
					this.agent.mostRecentGoalByte = 20;
					return;
				}
			}
			else if (num <= 4060504109U)
			{
				if (num != 3743428946U)
				{
					if (num == 4060504109U)
					{
						if (mostRecentGoal == "Swim")
						{
							this.agent.mostRecentGoalByte = 29;
							return;
						}
					}
				}
				else if (mostRecentGoal == "CuriousObject")
				{
					this.agent.mostRecentGoalByte = 12;
					return;
				}
			}
			else if (num != 4062457541U)
			{
				if (num != 4067749446U)
				{
					if (num == 4126991905U)
					{
						if (mostRecentGoal == "DoNothing")
						{
							this.agent.mostRecentGoalByte = 17;
							return;
						}
					}
				}
				else if (mostRecentGoal == "GetElectionResults")
				{
					this.agent.mostRecentGoalByte = 35;
					return;
				}
			}
			else if (mostRecentGoal == "WanderFar")
			{
				this.agent.mostRecentGoalByte = 15;
				return;
			}
		}
		this.agent.mostRecentGoalByte = 0;
	}

	public void RetrieveMostRecentGoalByte()
	{
		switch (this.agent.mostRecentGoalByte)
		{
		case 0:
			this.agent.mostRecentGoal = "";
			this.agent.mostRecentGoalCode = goalType.None;
			return;
		case 1:
			this.agent.mostRecentGoal = "Battle";
			this.agent.mostRecentGoalCode = goalType.Battle;
			return;
		case 2:
			this.agent.mostRecentGoal = "Flee";
			this.agent.mostRecentGoalCode = goalType.Flee;
			return;
		case 3:
			this.agent.mostRecentGoal = "FleeDanger";
			this.agent.mostRecentGoalCode = goalType.FleeDanger;
			return;
		case 4:
			this.agent.mostRecentGoal = "Follow";
			this.agent.mostRecentGoalCode = goalType.Follow;
			return;
		case 5:
			this.agent.mostRecentGoal = "Interact";
			this.agent.mostRecentGoalCode = goalType.Interact;
			return;
		case 6:
			this.agent.mostRecentGoal = "WalkToExit";
			this.agent.mostRecentGoalCode = goalType.WalkToExit;
			return;
		case 7:
			this.agent.mostRecentGoal = "DoJob";
			this.agent.mostRecentGoalCode = goalType.DoJob;
			return;
		case 8:
			this.agent.mostRecentGoal = "NoiseReact";
			this.agent.mostRecentGoalCode = goalType.NoiseReact;
			return;
		case 9:
			this.agent.mostRecentGoal = "WaitForDangerEnd";
			this.agent.mostRecentGoalCode = goalType.WaitForDangerEnd;
			return;
		case 10:
			this.agent.mostRecentGoal = "Guard";
			this.agent.mostRecentGoalCode = goalType.Guard;
			return;
		case 11:
			this.agent.mostRecentGoal = "Patrol";
			this.agent.mostRecentGoalCode = goalType.Patrol;
			return;
		case 12:
			this.agent.mostRecentGoal = "CuriousObject";
			this.agent.mostRecentGoalCode = goalType.CuriousObject;
			return;
		case 13:
			this.agent.mostRecentGoal = "Investigate";
			this.agent.mostRecentGoalCode = goalType.Investigate;
			return;
		case 14:
			this.agent.mostRecentGoal = "Wander";
			this.agent.mostRecentGoalCode = goalType.Wander;
			return;
		case 15:
			this.agent.mostRecentGoal = "WanderFar";
			this.agent.mostRecentGoalCode = goalType.WanderFar;
			return;
		case 16:
			this.agent.mostRecentGoal = "Sleep";
			this.agent.mostRecentGoalCode = goalType.Sleep;
			return;
		case 17:
			this.agent.mostRecentGoal = "DoNothing";
			this.agent.mostRecentGoalCode = goalType.DoNothing;
			return;
		case 18:
			this.agent.mostRecentGoal = "RobotFollow";
			this.agent.mostRecentGoalCode = goalType.RobotFollow;
			return;
		case 19:
			this.agent.mostRecentGoal = "Idle";
			this.agent.mostRecentGoalCode = goalType.Idle;
			return;
		case 20:
			this.agent.mostRecentGoal = "Cinematic";
			this.agent.mostRecentGoalCode = goalType.Cinematic;
			return;
		case 21:
			this.agent.mostRecentGoal = "WanderInOwnedProperty";
			this.agent.mostRecentGoalCode = goalType.WanderInOwnedProperty;
			return;
		case 22:
			this.agent.mostRecentGoal = "Tattle";
			this.agent.mostRecentGoalCode = goalType.Tattle;
			return;
		case 23:
			this.agent.mostRecentGoal = "Dance";
			this.agent.mostRecentGoalCode = goalType.Dance;
			return;
		case 24:
			this.agent.mostRecentGoal = "Joke";
			this.agent.mostRecentGoalCode = goalType.Joke;
			return;
		case 25:
			this.agent.mostRecentGoal = "ListenToJokeNPC";
			this.agent.mostRecentGoalCode = goalType.Joke;
			return;
		case 26:
			this.agent.mostRecentGoal = "Sit";
			this.agent.mostRecentGoalCode = goalType.Sit;
			return;
		case 27:
			this.agent.mostRecentGoal = "Steal";
			this.agent.mostRecentGoalCode = goalType.Steal;
			return;
		case 28:
			this.agent.mostRecentGoal = "IceSkate";
			this.agent.mostRecentGoalCode = goalType.IceSkate;
			return;
		case 29:
			this.agent.mostRecentGoal = "Swim";
			this.agent.mostRecentGoalCode = goalType.Swim;
			return;
		case 30:
			this.agent.mostRecentGoal = "FindFire";
			this.agent.mostRecentGoalCode = goalType.FindFire;
			return;
		case 31:
			this.agent.mostRecentGoal = "RobotClean";
			this.agent.mostRecentGoalCode = goalType.RobotClean;
			return;
		case 32:
			this.agent.mostRecentGoal = "Bite";
			this.agent.mostRecentGoalCode = goalType.Bite;
			return;
		case 33:
			this.agent.mostRecentGoal = "Cannibalize";
			this.agent.mostRecentGoalCode = goalType.Cannibalize;
			return;
		case 34:
			this.agent.mostRecentGoal = "GoGet";
			this.agent.mostRecentGoalCode = goalType.GoGet;
			return;
		case 35:
			this.agent.mostRecentGoal = "GetElectionResults";
			this.agent.mostRecentGoalCode = goalType.GetElectionResults;
			return;
		case 36:
			this.agent.mostRecentGoal = "CommitArson";
			this.agent.mostRecentGoalCode = goalType.CommitArson;
			return;
		default:
			this.agent.mostRecentGoal = "";
			this.agent.mostRecentGoalCode = goalType.None;
			return;
		}
	}

	public void AssessDanger(Danger danger)
	{
		bool flag = false;
		List<DangerRel> dangerRels = this.agent.dangerRels;
		for (int i = 0; i < dangerRels.Count; i++)
		{
			DangerRel dangerRel = dangerRels[i];
			if (dangerRel.myDanger == danger && dangerRel.seen)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if ((danger.dangerTypeCode == dangerStatus.Prison && !this.agent.retreatedIndoors) || danger.dangerTypeCode == dangerStatus.Gas || danger.dangerTypeCode == dangerStatus.Fire || danger.dangerTypeCode == dangerStatus.Targeted || danger.dangerTypeCode == dangerStatus.BadMusic1 || danger.dangerTypeCode == dangerStatus.BadMusic2 || danger.dangerTypeCode == dangerStatus.Water || danger.dangerTypeCode == dangerStatus.Haunting)
			{
				flag = true;
			}
			else if (this.agent.movement.HasLOSPositionNormal(danger.tr.position))
			{
				List<DangerRel> dangerRels2 = this.agent.dangerRels;
				for (int j = 0; j < dangerRels2.Count; j++)
				{
					DangerRel dangerRel2 = dangerRels2[j];
					if (dangerRel2.myDanger == danger)
					{
						if (!dangerRel2.seen && danger.agent != null && danger.dangerHate > 0)
						{
							this.agent.relationships.AddRelHate(danger.agent, danger.dangerHate);
						}
						dangerRel2.seen = true;
					}
				}
				flag = true;
			}
		}
		if ((danger.dangerTypeCode == dangerStatus.Gas || danger.dangerTypeCode == dangerStatus.Fire || danger.dangerTypeCode == dangerStatus.BadMusic1 || danger.dangerTypeCode == dangerStatus.BadMusic2 || danger.dangerTypeCode == dangerStatus.Water) && (danger.startingChunk != this.agent.startingChunk || this.agent.hasEmployer) && !this.tileInfo.IsIndoors(this.agent.curPosition))
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.Gas && (this.agent.statusEffects.hasStatusEffect("ResistGas") || this.agent.preventStatusEffects || this.agent.hasEmployer || (this.agent.firefighter && (this.agent.mostRecentGoalCode == goalType.FindFire || this.agent.mostRecentGoalCode == goalType.Battle))))
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.Water && (this.agent.defaultGoalCode != goalType.Swim || this.agent.hasEmployer))
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.BadMusic1)
		{
			if (this.agent.ownerID != 0 || this.agent.statusEffects.hasTrait("HearingBlocked"))
			{
				flag = false;
			}
		}
		else if (danger.dangerTypeCode == dangerStatus.BadMusic2 && (this.agent.ownerID != 0 || this.agent.statusEffects.hasTrait("HearingBlocked")))
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.Fire && danger.playfieldObject != null && !this.tileInfo.IsIndoors(danger.playfieldObject.tr.position))
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.Fire && (this.agent.agentName == "Firefighter" || this.agent.hasEmployer))
		{
			flag = false;
		}
		if (this.agent.transforming)
		{
			flag = false;
		}
		if (danger.noFlee)
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.Hole)
		{
			flag = false;
		}
		bool flag2 = false;
		bool flag3 = false;
		if (danger.agent != null)
		{
			if (danger.agent.isPlayer != 0)
			{
				flag2 = true;
			}
			else if (danger.agent.hasEmployer)
			{
				flag3 = true;
			}
			if (danger.dangerTypeCode == dangerStatus.MajorMinor)
			{
				Relationship relationship = this.agent.relationships.GetRelationship(danger.agent);
				if (relationship != null)
				{
					if (relationship.relTypeCode == relStatus.Hostile || (danger.agent.hiddenInObject != null && !relationship.sawBecomeHidden) || (danger.agent.underBox && !relationship.sawUnderBox) || danger.agent.invisible)
					{
						flag = false;
					}
					else if (danger.agent.hasDangerMajorMinor && (relationship.relTypeCode == relStatus.Friendly || relationship.relTypeCode == relStatus.Loyal || relationship.relTypeCode == relStatus.Submissive || relationship.relTypeCode == relStatus.Aligned))
					{
						flag = false;
					}
				}
			}
		}
		if (danger.dangerTypeCode == dangerStatus.MajorMinor && ((this.agent.hasEmployer && (this.agent.employer == danger.agent || flag2 || flag3)) || this.agent.questGiverQuest != null || this.agent.questEnderQuest != null || this.agent.rescueForQuest != null || this.agent.copBot || this.agent.electronic || this.agent.agentName == "WerewolfB" || this.agent.warZoneAgent))
		{
			this.curDesirability = 0f;
			this.mustBeZero = true;
		}
		if (danger.prison != this.agent.prisoner && danger.prison != this.agent.prisonEscape && this.agent.ownerID == 0)
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.MajorMinor && danger.prison != this.agent.prisoner)
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.ReallyMinor && this.noCowards)
		{
			flag = false;
		}
		if (danger.dangerTypeCode == dangerStatus.Targeted && !danger.dangerTargets.Contains(this.agent))
		{
			flag = false;
		}
		if (flag)
		{
			if ((danger.dangerTypeCode == dangerStatus.Minor || danger.dangerTypeCode == dangerStatus.ReallyMinor) && this.topDanger == null && this.curDesirability == 0f)
			{
				bool flag4 = true;
				if (danger.agent != null && (danger.agent.invisible || danger.agent.ghost))
				{
					flag4 = false;
				}
				if (flag4)
				{
					this.topDanger = danger;
					return;
				}
			}
			else if (danger.dangerTypeCode != dangerStatus.Minor && danger.dangerTypeCode != dangerStatus.ReallyMinor && ((danger.dangerTypeCode != dangerStatus.Prison && danger.dangerTypeCode != dangerStatus.Haunting) || this.curDesirability == 0f))
			{
				this.topDanger = danger;
			}
		}
	}
}
