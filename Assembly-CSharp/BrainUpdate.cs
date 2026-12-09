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

	public bool startedBrain;

	private GoalBattle tempGoalBattle = new GoalBattle();

	private GoalFlee tempGoalFlee = new GoalFlee();

	private GoalFleeDanger tempGoalFleeDanger = new GoalFleeDanger();

	private GoalFollow tempGoalFollow = new GoalFollow();

	private GoalInteract tempGoalInteract = new GoalInteract();

	private GoalWalkToExit tempGoalWalkToExit = new GoalWalkToExit();

	private GoalDoJob tempGoalDoJob = new GoalDoJob();

	private GoalNoiseReact tempGoalNoiseReact = new GoalNoiseReact();

	private GoalWaitForDangerEnd tempGoalWaitForDangerEnd = new GoalWaitForDangerEnd();

	private GoalPatrol tempGoalPatrol = new GoalPatrol();

	private GoalCuriousObject tempGoalCuriousObject = new GoalCuriousObject();

	private GoalInvestigate tempGoalInvestigate = new GoalInvestigate();

	private GoalRobotFollow tempGoalRobotFollow = new GoalRobotFollow();

	public bool collidersEnabled;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
		this.brain = base.GetComponent<Brain>();
		this.tileInfo = this.gc.tileInfo;
		this.go = base.gameObject;
		this.tr = base.transform;
		this.collidersEnabled = true;
	}

	public IEnumerator BeginWhenLoaded()
	{
		this.startedBrain = true;
		while (!this.gc.loadComplete)
		{
			yield return new WaitForSeconds(0.1f);
		}
		if (this.gc.loadComplete)
		{
			base.InvokeRepeating("MyUpdate", 0.01f, 0.1f);
		}
		yield break;
	}

	public IEnumerator StartBrain(float AIOffset)
	{
		this.startedBrain = true;
		yield return new WaitForSeconds(0.1f);
		this.gc.tileInfo.DirtyWalls();
		base.InvokeRepeating("MyUpdate", AIOffset, 0.1f);
		yield break;
	}

	public void MyUpdate()
	{
		if (this.agent.isPlayer == 1)
		{
			this.agent.nearbyChunks.Clear();
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.nearbyChunks.Clear();
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.nearbyChunks.Clear();
					this.gc.playerAgent4.nearbyChunks.Clear();
				}
			}
			else if (this.gc.multiplayerMode)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i] != this.agent)
					{
						this.gc.playerAgentList[i].nearbyChunks.Clear();
					}
				}
			}
			this.nearbyChunksObjects.Clear();
			this.DoObjectChecks(this.agent);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.DoObjectChecks(this.gc.playerAgent2);
				if (this.gc.fourPlayerMode)
				{
					this.DoObjectChecks(this.gc.playerAgent3);
					this.DoObjectChecks(this.gc.playerAgent4);
				}
			}
			else if (this.gc.multiplayerMode)
			{
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					if (this.gc.playerAgentList[j] != this.agent)
					{
						this.DoObjectChecks(this.gc.playerAgentList[j]);
					}
				}
			}
			for (int k = 0; k < this.gc.firesList.Count; k++)
			{
				Fire fire = this.gc.firesList[k];
				if (fire.objectReal != null)
				{
					this.nearbyChunksObjects.Add(fire.objectReal.startingChunk);
				}
				else if (fire.agent != null)
				{
					this.nearbyChunksObjects.Add(fire.agent.curChunk);
				}
			}
			for (int l = 0; l < this.gc.objectRealList.Count; l++)
			{
				ObjectReal objectReal = this.gc.objectRealList[l];
				if (!objectReal.collidersDontDisappear && !objectReal.destroyed)
				{
					if (this.nearbyChunksObjects.Contains(objectReal.startingChunk) || this.gc.staticChunk != string.Empty || this.gc.levelType != "Normal")
					{
						if (objectReal.objectHitbox != null)
						{
							objectReal.objectHitbox.enabled = true;
						}
						if (objectReal.myParticleSystem != null)
						{
							objectReal.myParticleSystem.emission.enabled = true;
						}
						objectReal.activeObject = true;
					}
					else
					{
						if (objectReal.objectHitbox != null)
						{
							objectReal.objectHitbox.enabled = false;
						}
						if (objectReal.myParticleSystem != null)
						{
							objectReal.myParticleSystem.emission.enabled = false;
						}
						objectReal.activeObject = false;
					}
				}
			}
			if (this.gc.challenges.Contains("RogueVision") && this.gc.levelType != "HomeBase" && this.gc.loadComplete)
			{
				this.RogueVisionChecks();
			}
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			bool flag = true;
			if (this.gc.playerAgentList.Count > 1)
			{
				for (int m = 0; m < this.gc.playerAgentList.Count; m++)
				{
					Agent agent = this.gc.playerAgentList[m];
					if (agent != this.gc.playerAgent && Vector2.Distance(agent.networkVisibilityPlayer.agent.tr.position, this.tr.position) <= 16f)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				float num = 1f;
				if (this.agent.questObjectMarker != null)
				{
					num = 1f;
				}
				else if (this.agent.nonQuestObjectMarker != null && this.gc.mainGUI.questSheetScript.clientsShowingQuestSheet > 0)
				{
					num = 1f;
				}
				if (this.agent.networkTransform.sendInterval != num)
				{
					if (this.agent.objectMultPlayfield.usingNetworkTransform)
					{
						this.agent.networkTransform.sendInterval = num;
					}
					else if (this.agent.objectMultPlayfield.usingNetworkTransformMod)
					{
						this.agent.networkTransformMod.sendInterval = num;
					}
					else
					{
						this.agent.objectMultUnreliable.sendInterval = num;
						this.agent.objectMultUnreliable.stopSendingPos = true;
					}
				}
			}
			else
			{
				float num2 = 0.125f;
				if (this.agent.networkTransform.sendInterval != num2)
				{
					if (this.agent.objectMultPlayfield.usingNetworkTransform)
					{
						this.agent.networkTransform.sendInterval = num2;
					}
					else if (this.agent.objectMultPlayfield.usingNetworkTransformMod)
					{
						this.agent.networkTransformMod.sendInterval = num2;
					}
					else
					{
						this.agent.objectMultUnreliable.sendInterval = num2;
						this.agent.objectMultUnreliable.stopSendingPos = false;
					}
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
			this.agent.mostRecentLandPos = this.agent.tr.position;
		}
		if (this.agent.isPlayer > 0 && !this.agent.outOfControl)
		{
			this.brain.active = true;
			TileData tileData = this.gc.tileInfo.GetTileData(this.agent.tr.position);
			if (!tileData.prisonOpened)
			{
				this.agent.prisoner = tileData.prison;
			}
			else
			{
				this.agent.prisoner = 0;
			}
		}
		else if (!this.gc.serverPlayer && !this.gc.clientControlling && !this.gc.clientControlling)
		{
			this.brain.active = true;
			if (this.gc.playerAgent != null)
			{
				if (Vector2.Distance(this.gc.playerAgent.tr.position, this.agent.tr.position) > 18f)
				{
					if (this.collidersEnabled)
					{
						this.TurnOffCollision();
					}
				}
				else if (!this.collidersEnabled)
				{
					this.TurnOnCollision();
				}
			}
		}
		else if (this.agent.objectAgent || this.agent.hologram)
		{
			this.brain.active = true;
		}
		else
		{
			bool flag2 = false;
			if (this.gc.multiplayerMode)
			{
				flag2 = true;
				for (int n = 0; n < this.gc.playerAgentList.Count; n++)
				{
					Agent agent2 = this.gc.playerAgentList[n];
					if (agent2.movement.GetDistance(this.go, agent2.go) <= 13.44f || this.agent.agentActive || agent2.nearbyChunks.Contains(this.agent.curChunk))
					{
						flag2 = false;
						break;
					}
				}
			}
			else if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				if (this.gc.playerAgent.movement.GetDistance(this.go, this.gc.playerAgent.go) > 13.44f && !this.agent.agentActive && !this.gc.playerAgent.nearbyChunks.Contains(this.agent.curChunk))
				{
					flag2 = true;
				}
			}
			else if (this.gc.coopMode)
			{
				if (this.gc.playerAgent.movement.GetDistance(this.go, this.gc.playerAgent.go) > 13.44f && !this.agent.agentActive && !this.gc.playerAgent.nearbyChunks.Contains(this.agent.curChunk) && this.gc.playerAgent2.movement.GetDistance(this.go, this.gc.playerAgent2.go) > 13.44f && !this.agent.agentActive && !this.gc.playerAgent2.nearbyChunks.Contains(this.agent.curChunk))
				{
					flag2 = true;
				}
			}
			else if (this.gc.fourPlayerMode && this.gc.playerAgent.movement.GetDistance(this.go, this.gc.playerAgent.go) > 13.44f && !this.agent.agentActive && !this.gc.playerAgent.nearbyChunks.Contains(this.agent.curChunk) && this.gc.playerAgent2.movement.GetDistance(this.go, this.gc.playerAgent2.go) > 13.44f && !this.agent.agentActive && !this.gc.playerAgent2.nearbyChunks.Contains(this.agent.curChunk) && this.gc.playerAgent3.movement.GetDistance(this.go, this.gc.playerAgent3.go) > 13.44f && !this.agent.agentActive && !this.gc.playerAgent3.nearbyChunks.Contains(this.agent.curChunk) && this.gc.playerAgent4.movement.GetDistance(this.go, this.gc.playerAgent4.go) > 13.44f && !this.agent.agentActive && !this.gc.playerAgent4.nearbyChunks.Contains(this.agent.curChunk))
			{
				flag2 = true;
			}
			if (flag2 && this.agent.agentName != "Robot" && !this.agent.outOfControl && this.gc.staticChunk == string.Empty && this.agent.pathing == 0)
			{
				this.brain.active = false;
				if (this.collidersEnabled && this.agent.rb.velocity.magnitude <= 17f && !this.agent.frozen)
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
				if (!this.agent.dead && !this.agent.frozen && this.agent.objectMult.gettingBitByAgent == null && !this.agent.objectMultExtra.hidden)
				{
					this.brain.active = true;
					this.agent.canWarn = null;
					this.agent.canWarnBestDist = 100000f;
					TileData tileData2 = this.gc.tileInfo.GetTileData(this.agent.tr.position);
					this.agent.curChunk = tileData2.chunkID;
					if (this.brain.Goals.Count == 0)
					{
						Goal goal = new Goal();
						this.brain.Goals.Add(goal);
					}
					for (int num3 = 0; num3 < this.gc.agentList.Count; num3++)
					{
						if (this.gc.agentList[num3] != this.agent)
						{
							this.agent.relationships.LastSaw(this.gc.agentList[num3]);
						}
					}
					this.GoalArbitrate();
					this.brain.Goals[0].Process();
				}
				else if (this.agent.objectMultExtra.hidden)
				{
					this.brain.active = true;
					if (this.brain.Goals.Count == 0)
					{
						Goal goal2 = new Goal();
						this.brain.Goals.Add(goal2);
					}
					for (int num4 = 0; num4 < this.gc.agentList.Count; num4++)
					{
						if (this.gc.agentList[num4] != this.agent)
						{
							this.agent.relationships.LastSaw(this.gc.agentList[num4]);
						}
					}
				}
			}
		}
		if (this.brain.active)
		{
			if (this.agent.statusEffects.hasTrait("Loud") && !this.agent.ghost && this.agent.rb.velocity.magnitude > 2f && this.gc.serverPlayer)
			{
				this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 0.5f, this.agent, "Normal", this.agent);
			}
			if (this.gc.serverPlayer && this.agent.objectMultExtra.hidden && this.agent.isPlayer == 0)
			{
				for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
				{
					Agent agent3 = this.gc.agentList[num5];
					if (agent3.brain.active && this.agent != agent3 && !agent3.dead && !agent3.ghost && this.agent.prisoner == agent3.prisoner)
					{
						Relationship relationship = this.agent.relationships.RelDic[agent3.UID];
						if (relationship.relType == "Hateful" && Vector2.Distance(agent3.tr.position, this.agent.tr.position) < 3f && this.agent.movement.HasLOSObject360(agent3))
						{
							this.agent.statusEffects.BecomeNotHidden();
							this.agent.relationships.AddRelHate(agent3, 5);
							this.agent.movement.RotateToObject(agent3);
						}
					}
				}
			}
		}
		if (this.agent.slaveOwners.Count > 0 && !this.agent.teleporting && !this.agent.fellInHole)
		{
			float num6 = 10000f;
			for (int num7 = 0; num7 < this.agent.slaveOwners.Count; num7++)
			{
				if (this.agent.tr != null && this.agent.slaveOwners[num7].tr != null)
				{
					float num8 = Vector2.Distance(this.agent.tr.position, this.agent.slaveOwners[num7].tr.position);
					if (num8 < num6 && !this.agent.slaveOwners[num7].teleporting)
					{
						num6 = num8;
					}
				}
			}
			if (num6 > 17f && num6 != 10000f)
			{
				if (this.agent.inventory.FindItem("SlaveHelmet") != null)
				{
					this.agent.DestroySlaveHelmetRemote(this.agent.inventory.FindItem("SlaveHelmet").tiedToItemCode);
					this.agent.inventory.DestroyItem(this.agent.inventory.FindItem("SlaveHelmet"));
				}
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
						this.gc.spawnerMain.SpawnExplosion(this.agent.slaveOwners[0], this.agent.tr.position, "Normal", true);
					}
					this.agent.slaveOwners.Clear();
					this.gc.playerAgent.objectMult.ChangeSlaveOwners(this.agent);
				}
			}
		}
		this.agent.previousActiveState = this.agent.brain.active;
		this.agent.previousPosition = this.agent.tr.position;
		this.agent.previousPreviousAngle = this.agent.previousAngle;
		this.agent.previousAngle = this.agent.tr.eulerAngles.z;
		this.agent.justGotUp = false;
	}

	public void RogueVisionChecks()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			bool flag = false;
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				if (this.gc.playerAgentList[j].localPlayer)
				{
					if (this.gc.agentList[i].dead)
					{
						if (this.gc.agentList[i].isPlayer == 0)
						{
							if (this.gc.playerAgentList[j].movement.HasLOSObject360(this.gc.agentList[i]))
							{
								this.gc.agentList[i].rogueVisionSeenDead = true;
								this.gc.agentList[i].rogueVisionSeen = true;
								flag = true;
								this.gc.agentList[i].brainUpdate.RogueVisionVisible();
							}
							else if (!this.gc.agentList[i].rogueVisionSeenDead && !flag)
							{
								this.gc.agentList[i].brainUpdate.RogueVisionInvisible();
							}
						}
					}
					else if (this.gc.agentList[i].isPlayer == 0 && this.gc.agentList[i].brain.active)
					{
						if (this.gc.playerAgentList[j].movement.HasLOSObject360(this.gc.agentList[i]))
						{
							flag = true;
							this.gc.agentList[i].rogueVisionSeen = true;
							this.gc.agentList[i].brainUpdate.RogueVisionVisible();
						}
						else if (!flag)
						{
							this.gc.agentList[i].brainUpdate.RogueVisionInvisible();
						}
					}
				}
			}
		}
		for (int k = 0; k < this.gc.itemList.Count; k++)
		{
			bool flag2 = false;
			for (int l = 0; l < this.gc.playerAgentList.Count; l++)
			{
				if (this.gc.playerAgentList[l].localPlayer)
				{
					Item item = this.gc.itemList[k];
					if (this.gc.playerAgentList[l].movement.HasLOSObject360(item))
					{
						flag2 = true;
						this.gc.itemList[k].rogueVisionSeen = true;
						if (item.rogueVisionInvisible)
						{
							item.rogueVisionInvisible = false;
							item.itemImageReal.GetComponent<MeshRenderer>().enabled = true;
							item.shadowTr.GetComponent<MeshRenderer>().enabled = true;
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
					else if (!flag2 && !item.rogueVisionInvisible)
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
		for (int m = 0; m < this.gc.bulletList.Count; m++)
		{
			bool flag3 = false;
			for (int n = 0; n < this.gc.playerAgentList.Count; n++)
			{
				if (this.gc.playerAgentList[n].localPlayer)
				{
					Bullet bullet = this.gc.bulletList[m];
					bool flag4 = false;
					if (bullet.agent != null && !bullet.agent.rogueVisionInvisible)
					{
						flag4 = true;
					}
					if (!(bullet.bulletType == "Fire"))
					{
						if (((this.gc.playerAgentList[n].movement.HasLOSObject360(bullet) && !flag3) || flag4) && !bullet.fakeDestroyed)
						{
							flag3 = true;
							this.gc.bulletList[m].rogueVisionSeen = true;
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
						else if (!flag3 && !bullet.rogueVisionSeen && !bullet.rogueVisionInvisible)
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
		for (int num = 0; num < this.gc.objectRealList.Count; num++)
		{
			if (!this.gc.objectRealList[num].notRealObject && this.gc.objectRealList[num].objectSprite != null)
			{
				bool flag5 = false;
				for (int num2 = 0; num2 < this.gc.playerAgentList.Count; num2++)
				{
					if (this.gc.playerAgentList[num2].localPlayer)
					{
						ObjectReal objectReal = this.gc.objectRealList[num];
						if (this.gc.playerAgentList[num2].movement.HasLOSObject360(objectReal) || objectReal.alwaysVisibleRogueVision)
						{
							flag5 = true;
							this.gc.objectRealList[num].rogueVisionSeen = true;
							if (objectReal.rogueVisionInvisible && !objectReal.objectSpriteNotActive)
							{
								objectReal.rogueVisionInvisible = false;
								objectReal.objectSprite.go.SetActive(true);
								if (!this.gc.serverPlayer)
								{
									this.gc.spawnerMain.SetLighting(objectReal);
								}
								if (objectReal.lightSprite != null)
								{
									objectReal.lightSprite.gameObject.SetActive(true);
								}
								if (objectReal.lightTemp != null && !objectReal.destroyed)
								{
									objectReal.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = true;
									objectReal.lightTemp.SetupLight();
								}
								if (objectReal.lightReal != null && !objectReal.destroyed)
								{
									objectReal.lightReal.gameObject.SetActive(true);
								}
								if (objectReal.attachedParticleEffect != null)
								{
									objectReal.attachedParticleEffect.gameObject.SetActive(true);
								}
							}
						}
						else if (!flag5 && !objectReal.rogueVisionInvisible && !objectReal.rogueVisionSeen)
						{
							objectReal.rogueVisionInvisible = true;
							objectReal.objectSprite.go.SetActive(false);
							if (objectReal.lightSprite != null)
							{
								objectReal.lightSprite.gameObject.SetActive(false);
							}
							if (objectReal.lightTemp != null && !objectReal.destroyed)
							{
								objectReal.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = false;
							}
							if (objectReal.lightReal != null && !objectReal.destroyed)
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

	public void RogueVisionInvisible()
	{
		if (!this.agent.rogueVisionInvisible)
		{
			this.agent.rogueVisionInvisible = true;
			this.agent.objectSprite.SetRenderer("Off");
			if (this.agent.lightReal != null)
			{
				this.agent.lightReal.gameObject.SetActive(false);
			}
			this.agent.agentHitboxScript.shadowGO.SetActive(false);
			for (int i = 0; i < this.gc.objectInfoList.Count; i++)
			{
				if (this.gc.objectInfoList[i].playfieldObject == this.agent)
				{
					this.gc.objectInfoList[i].isActive = false;
				}
			}
			this.agent.objectSprite.RefreshRenderer();
		}
	}

	public void RogueVisionVisible()
	{
		if (this.agent.rogueVisionInvisible)
		{
			this.agent.rogueVisionInvisible = false;
			this.agent.objectSprite.SetRenderer("Off");
			if (this.agent.lightReal != null && !this.agent.objectMultExtra.hidden)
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
				this.agent.questObjectMarker.questMarkerText.myText.gameObject.SetActive(true);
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

	public void TurnOffCollision()
	{
		if (this.gc.levelType != "HomeBase" && this.gc.levelType != "Tutorial")
		{
			this.collidersEnabled = false;
			this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
			this.agent.wallDestroyDetector.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
			this.agent.agentCollider.enabled = false;
			this.agent.agentHitbox.enabled = false;
			this.agent.agentItemCollider.enabled = false;
			this.agent.dangerDetector.enabled = false;
			this.agent.wallDestroyDetectorCollider.enabled = false;
			this.agent.wallDestroyDetector.mySmallerDetectorCollider.enabled = false;
		}
	}

	public void TurnOnCollision()
	{
		this.collidersEnabled = true;
		this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
		this.agent.wallDestroyDetector.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
		if (!this.agent.ghost && !this.agent.objectAgent && !this.agent.hologram)
		{
			this.agent.EnableColliderIfPossible();
			this.agent.agentHitbox.enabled = true;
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
			}
			this.agent.wallDestroyDetector.mySmallerDetectorCollider.enabled = false;
		}
		else if (this.agent.ghost)
		{
			this.agent.agentHitbox.enabled = true;
			this.agent.dangerDetector.enabled = true;
		}
	}

	public void DoObjectChecks(Agent myAgent)
	{
		for (int i = 0; i < this.gc.loadLevel.levelChunks.Count; i++)
		{
			Chunk chunk = this.gc.loadLevel.levelChunks[i];
			bool flag = false;
			bool flag2 = false;
			if (chunk.chunkLeash1 != null && Vector2.Distance(myAgent.tr.position, chunk.chunkLeash1Tr) <= 13.44f)
			{
				flag = true;
				myAgent.nearbyChunks.Add(chunk.chunkID);
			}
			if (!flag && chunk.chunkLeash2 != null && Vector2.Distance(myAgent.tr.position, chunk.chunkLeash2Tr) <= 13.44f)
			{
				flag = true;
				myAgent.nearbyChunks.Add(chunk.chunkID);
			}
			if (!flag && chunk.chunkLeash3 != null && Vector2.Distance(myAgent.tr.position, chunk.chunkLeash3Tr) <= 13.44f)
			{
				flag = true;
				myAgent.nearbyChunks.Add(chunk.chunkID);
			}
			if (!flag && chunk.chunkLeash4 != null && Vector2.Distance(myAgent.tr.position, chunk.chunkLeash4Tr) <= 13.44f)
			{
				myAgent.nearbyChunks.Add(chunk.chunkID);
			}
			if (chunk.chunkLeash1 != null && Vector2.Distance(myAgent.tr.position, chunk.chunkLeash1Tr) <= 18f)
			{
				flag2 = true;
				this.nearbyChunksObjects.Add(chunk.chunkID);
			}
			if (!flag2 && chunk.chunkLeash2 != null && Vector2.Distance(myAgent.tr.position, chunk.chunkLeash2Tr) <= 18f)
			{
				flag2 = true;
				this.nearbyChunksObjects.Add(chunk.chunkID);
			}
			if (!flag2 && chunk.chunkLeash3 != null && Vector2.Distance(myAgent.tr.position, chunk.chunkLeash3Tr) <= 18f)
			{
				flag2 = true;
				this.nearbyChunksObjects.Add(chunk.chunkID);
			}
			if (!flag2 && chunk.chunkLeash4 != null && Vector2.Distance(myAgent.tr.position, chunk.chunkLeash4Tr) <= 18f)
			{
				this.nearbyChunksObjects.Add(chunk.chunkID);
			}
			for (int j = 0; j < this.gc.objectModifyEnvironmentList.Count; j++)
			{
				PlayfieldObject playfieldObject = this.gc.objectModifyEnvironmentList[j];
				bool flag3 = false;
				if (playfieldObject.makeObjectsHaveColliders)
				{
					if (chunk.chunkLeash1 != null && Vector2.Distance(playfieldObject.tr.position, chunk.chunkLeash1Tr) <= 13.44f)
					{
						flag3 = true;
						this.nearbyChunksObjects.Add(chunk.chunkID);
						myAgent.nearbyChunks.Add(chunk.chunkID);
					}
					if (!flag3 && chunk.chunkLeash2 != null && Vector2.Distance(playfieldObject.tr.position, chunk.chunkLeash2Tr) <= 13.44f)
					{
						flag3 = true;
						this.nearbyChunksObjects.Add(chunk.chunkID);
						myAgent.nearbyChunks.Add(chunk.chunkID);
					}
					if (!flag3 && chunk.chunkLeash3 != null && Vector2.Distance(playfieldObject.tr.position, chunk.chunkLeash3Tr) <= 13.44f)
					{
						flag3 = true;
						this.nearbyChunksObjects.Add(chunk.chunkID);
						myAgent.nearbyChunks.Add(chunk.chunkID);
					}
					if (!flag3 && chunk.chunkLeash4 != null && Vector2.Distance(playfieldObject.tr.position, chunk.chunkLeash4Tr) <= 13.44f)
					{
						this.nearbyChunksObjects.Add(chunk.chunkID);
						myAgent.nearbyChunks.Add(chunk.chunkID);
					}
				}
			}
		}
	}

	public void GoalArbitrate()
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		string text = string.Empty;
		this.tempGoalBattle.battlingAgent = null;
		this.tempGoalFlee.fleeingAgent = null;
		this.tempGoalFleeDanger.danger = null;
		this.tempGoalFleeDanger.dangerPos = Vector3.zero;
		this.tempGoalFleeDanger.dangerType = string.Empty;
		this.tempGoalFollow.followingAgent = null;
		this.tempGoalInteract.interactingAgent = null;
		this.tempGoalWalkToExit.myObject = null;
		this.tempGoalDoJob.curJob = string.Empty;
		this.tempGoalDoJob.workingForAgent = null;
		this.tempGoalDoJob.assignedPos = Vector3.zero;
		this.tempGoalDoJob.assignedAgent = null;
		this.tempGoalNoiseReact.noise = null;
		this.tempGoalNoiseReact.noisePosition = Vector3.zero;
		this.tempGoalWaitForDangerEnd.danger = null;
		this.tempGoalPatrol.patrolPoint = null;
		this.tempGoalPatrol.patrolPointInterest = null;
		this.tempGoalCuriousObject.interest = null;
		this.tempGoalCuriousObject.playfieldObject = null;
		this.tempGoalInvestigate.investigatePosition = Vector3.zero;
		this.tempGoalRobotFollow.followingAgent = null;
		if (this.brain.Goals[0].goalState == "Completed")
		{
			this.brain.Goals[0].Terminate();
			this.brain.Goals.RemoveAt(0);
		}
		if (this.brain.Goals.Count == 0)
		{
			Goal goal = new Goal();
			this.brain.Goals.Add(goal);
		}
		if (num3 < 100000f)
		{
			int num4 = 1;
			int num5 = 1;
			float num6 = 0f;
			float num7 = 0f;
			Agent agent = null;
			Agent agent2 = null;
			bool flag = false;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent3 = this.gc.agentList[i];
				if (agent3.brain.active && this.agent != agent3 && !agent3.dead && !agent3.ghost && this.agent.prisoner == agent3.prisoner)
				{
					Relationship relationship = this.agent.relationships.RelDic[agent3.UID];
					if (relationship.relType == "Hateful" && (relationship.lastSawPosition != Vector3.zero || this.agent.justHitByAgent == agent3))
					{
						if (!flag)
						{
							flag = true;
							num4 = this.agent.relationships.GetTeamSize(true);
							num5 = agent3.relationships.GetTeamSize(true);
						}
						if (this.agent.justHitByAgent == agent3)
						{
							relationship.lastSawPosition = agent3.tr.position;
						}
						float distance = relationship.distance;
						float relHate = relationship.relHate;
						float num8 = 0f;
						float num9 = this.agent.relationships.AssessBattle(agent3, num4, num5, distance, relHate, relationship);
						float num10 = this.agent.relationships.AssessFlee(agent3, num4, num5, distance, relHate, relationship);
						if (this.agent.mustFlee)
						{
							num10 = 999999f;
						}
						if (this.agent.wontFlee)
						{
							num10 = 0f;
						}
						if (this.agent.zombified)
						{
							num10 = 0f;
						}
						if (this.agent.modLeashes == 1)
						{
							float num11 = 0f;
							if (this.agent.startingChunkReal != null)
							{
								if (this.agent.startingChunkReal.chunkLeash1 != null)
								{
									num11 = Vector2.Distance(agent3.tr.position, this.agent.startingChunkReal.chunkLeash1Tr);
								}
								if (this.agent.startingChunkReal.chunkLeash2 != null)
								{
									float num12 = Vector2.Distance(agent3.tr.position, this.agent.startingChunkReal.chunkLeash2Tr);
									if (num12 < num11)
									{
										num11 = num12;
									}
								}
								if (this.agent.startingChunkReal.chunkLeash3 != null)
								{
									float num13 = Vector2.Distance(agent3.tr.position, this.agent.startingChunkReal.chunkLeash3Tr);
									if (num13 < num11)
									{
										num11 = num13;
									}
								}
								if (this.agent.startingChunkReal.chunkLeash4 != null)
								{
									float num14 = Vector2.Distance(agent3.tr.position, this.agent.startingChunkReal.chunkLeash4Tr);
									if (num14 < num11)
									{
										num11 = num14;
									}
								}
							}
							if (num11 == 0f)
							{
								num11 = Vector2.Distance(agent3.tr.position, this.agent.startingPosition);
							}
							num8 = num11;
						}
						if (this.agent.employer != null && !agent3.objectAgent && agent3.isPlayer == 0)
						{
							if (agent3.brain.Goals[0].goalName == "Flee")
							{
								num8 = Vector2.Distance(this.agent.tr.position, this.agent.employer.tr.position);
							}
							if (agent3.brain.Goals[0].goalName != "Battle" && agent3.brain.Goals[0].goalName != "Flee" && agent3 != this.agent.assignedAgent)
							{
								num9 = 0f;
								num10 = 0f;
							}
						}
						if (this.agent.zombified && !agent3.objectAgent && this.agent.employer == null && distance > 6.72f)
						{
							num9 = 0f;
						}
						if (num9 >= num6 && distance < 21.6f)
						{
							if (this.brain.Goals[0].goalName != "Battle" && (relationship.HasLOS(string.Empty) || this.agent.justHitByAgent == agent3) && distance < 13.44f)
							{
								num = num9;
								num6 = num9;
								agent = agent3;
							}
							else if (this.brain.Goals[0].goalName == "Battle" || this.agent.doorFollow)
							{
								num = num9;
								num6 = num9;
								agent = agent3;
							}
							else if (this.agent.attackCooldown > 0f)
							{
								num = num9;
								num6 = num9;
								agent = agent3;
							}
						}
						if (num10 >= num7 && distance < 21.6f)
						{
							if (this.brain.Goals[0].goalName != "Flee" && (relationship.HasLOS(string.Empty) || this.agent.justHitByAgent == agent3) && distance < 13.44f)
							{
								num2 = num10;
								num7 = num10;
								agent2 = agent3;
							}
							else if (this.brain.Goals[0].goalName == "Flee")
							{
								num2 = num10;
								num7 = num10;
								agent2 = agent3;
							}
							else if (this.agent.attackCooldown > 0f)
							{
								num2 = num10;
								num7 = num10;
								agent2 = agent3;
							}
						}
						if (this.agent.statusEffects.hasStatusEffect("Enraged") && (num > 0f || num2 > 0f))
						{
							num = 100f;
							num2 = 0f;
						}
						if (this.agent.shrunk && !agent3.shrunk && (num > 0f || num2 > 0f))
						{
							num = 0f;
							num2 = 100f;
						}
						if (!this.agent.shrunk && agent3.shrunk && (num > 0f || num2 > 0f))
						{
							num = 100f;
							num2 = 0f;
						}
						if (this.agent.rescueForQuest != null && agent3.objectAgent)
						{
							num = 100f;
							num2 = 0f;
						}
						if (this.agent.prisoner > 0)
						{
							num = 100f;
							num2 = 0f;
						}
						string agentName = agent3.agentName;
						if (agentName == "Robot")
						{
							num = 0f;
							num2 = 100f;
						}
						if (agent3.gettingArrestedByAgent != null || agent3.objectMult.gettingBitByAgent != null)
						{
							num = 0f;
							num2 = 0f;
						}
						if (num >= num3)
						{
							bool flag2 = false;
							if (num8 < 20f)
							{
								flag2 = true;
							}
							if (this.agent.employer != null)
							{
								flag2 = true;
								if (num8 > 8f && agent3.mostRecentGoal == "Flee")
								{
									flag2 = false;
								}
							}
							if (this.agent.attackCooldown > 0f)
							{
								flag2 = true;
							}
							if (this.agent.job == "Follow" && this.agent.following != null && Vector2.Distance(this.agent.tr.position, this.agent.following.tr.position) > 8f)
							{
								flag2 = false;
							}
							if (flag2 && agent != null)
							{
								num3 = num;
								this.tempGoalBattle.battlingAgent = agent;
								text = "Battle";
							}
						}
						if (num2 >= num3 && num2 >= num)
						{
							bool flag3 = true;
							if (this.agent.job == "Follow" && this.agent.following != null && Vector2.Distance(this.agent.tr.position, this.agent.following.tr.position) > 8f)
							{
								flag3 = false;
							}
							if (num2 == 100f)
							{
								flag3 = true;
								agent2 = agent3;
							}
							if (flag3 && agent2 != null)
							{
								num3 = num2;
								this.tempGoalFlee.fleeingAgent = agent2;
								text = "Flee";
							}
						}
					}
				}
			}
		}
		if ((this.agent.dangers.Count > 0 || this.brain.Goals[0].goalName == "FleeDanger") && (this.agent.prisoner == 0 || this.agent.ownerID > 0) && !this.agent.sleeping && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase" && !this.agent.zombified)
		{
			num = 0f;
			bool flag4 = false;
			if (this.brain.Goals[0].goalName == "FleeDanger")
			{
				GoalFleeDanger goalFleeDanger = (GoalFleeDanger)this.brain.Goals[0];
				if ((goalFleeDanger.dangerType == "Minor" || goalFleeDanger.dangerType == "MajorMinor") && Vector2.Distance(this.agent.tr.position, goalFleeDanger.dangerPos) < 21.6f)
				{
					bool flag5 = false;
					if (goalFleeDanger.danger.agent != null && goalFleeDanger.danger.agent.isPlayer != 0)
					{
						flag5 = true;
					}
					if (goalFleeDanger.dangerType == "MajorMinor" && ((this.agent.employer != null && (this.agent.employer == goalFleeDanger.danger.agent || flag5)) || this.agent.questGiverQuest != null || this.agent.questEnderQuest != null || this.agent.rescueForQuest != null))
					{
						num = 0f;
						flag4 = true;
					}
					else
					{
						num = 20f;
					}
					if (goalFleeDanger.danger.agent != null && goalFleeDanger.agent.invisible)
					{
						num = 0f;
						flag4 = true;
					}
				}
				if (goalFleeDanger.dangerType == "Prison")
				{
					if (this.agent.agentName == "Gorilla")
					{
						num = 20f;
					}
					else
					{
						num = 250f;
					}
				}
			}
			Danger danger = null;
			for (int j = 0; j < this.agent.dangers.Count; j++)
			{
				Danger danger2 = this.agent.dangers[j];
				bool flag6 = false;
				for (int k = 0; k < this.agent.dangerRels.Count; k++)
				{
					DangerRel dangerRel = this.agent.dangerRels[k];
					if (dangerRel.myDanger == danger2 && dangerRel.seen)
					{
						flag6 = true;
					}
				}
				if (!flag6)
				{
					if (danger2.dangerType == "Prison" || danger2.dangerType == "Gas" || danger2.dangerType == "Fire" || danger2.dangerType == "Targeted")
					{
						flag6 = true;
					}
					else if (this.agent.movement.HasLOSPositionNormal(danger2.tr.position))
					{
						for (int l = 0; l < this.agent.dangerRels.Count; l++)
						{
							DangerRel dangerRel2 = this.agent.dangerRels[l];
							if (dangerRel2.myDanger == danger2)
							{
								if (!dangerRel2.seen && danger2.agent != null && danger2.dangerHate > 0)
								{
									this.agent.relationships.AddRelHate(danger2.agent, danger2.dangerHate);
								}
								dangerRel2.seen = true;
							}
						}
						flag6 = true;
					}
				}
				if ((danger2.dangerType == "Gas" || danger2.dangerType == "Fire") && (danger2.startingChunk != this.agent.startingChunk || this.agent.employer != null) && !this.tileInfo.IsIndoors(this.agent.tr.position))
				{
					flag6 = false;
				}
				if (danger2.dangerType == "Gas" && this.agent.statusEffects.hasStatusEffect("ResistGas"))
				{
					flag6 = false;
				}
				if (danger2.dangerType == "Fire" && danger2.playfieldObject != null && !this.tileInfo.IsIndoors(danger2.playfieldObject.tr.position))
				{
					flag6 = false;
				}
				if (danger2.noFlee)
				{
					flag6 = false;
				}
				if (danger2.dangerType == "Hole")
				{
					flag6 = false;
				}
				if (danger2.dangerType == "Water")
				{
					flag6 = false;
				}
				bool flag7 = false;
				if (danger2.agent != null)
				{
					if (danger2.agent.isPlayer != 0)
					{
						flag7 = true;
					}
					if (danger2.dangerType == "MajorMinor")
					{
						Relationship relationship2 = this.agent.relationships.GetRelationship(danger2.agent);
						if (relationship2 != null && (relationship2.relType == "Hateful" || (danger2.agent.hiddenInObject != null && !relationship2.sawBecomeHidden) || (danger2.agent.underBox && !relationship2.sawUnderBox) || danger2.agent.invisible))
						{
							flag6 = false;
						}
					}
				}
				if (danger2.dangerType == "MajorMinor" && ((this.agent.employer != null && (this.agent.employer == danger2.agent || flag7)) || this.agent.questGiverQuest != null || this.agent.questEnderQuest != null || this.agent.rescueForQuest != null))
				{
					num = 0f;
					flag4 = true;
				}
				if (danger2.prison != this.agent.prisoner && danger2.prison != this.agent.prisonEscape && this.agent.ownerID == 0)
				{
					flag6 = false;
				}
				if (danger2.dangerType == "Targeted" && !danger2.dangerTargets.Contains(this.agent))
				{
					flag6 = false;
				}
				if (flag6)
				{
					if ((danger2.dangerType == "Minor" || danger2.dangerType == "ReallyMinor") && danger == null && num == 0f)
					{
						bool flag8 = true;
						if (danger2.agent != null && (danger2.agent.invisible || danger2.agent.ghost))
						{
							flag8 = false;
						}
						if (flag8)
						{
							danger = danger2;
						}
					}
					else if (danger2.dangerType != "Minor" && danger2.dangerType != "ReallyMinor" && (!(danger2.dangerType == "Prison") || num == 0f))
					{
						danger = danger2;
					}
				}
			}
			if (danger != null)
			{
				if (danger.dangerType == "Prison" && danger.prison == this.agent.prisonEscape && danger.startingChunk == this.agent.startingChunk && this.agent.prisoner == 0 && this.brain.Goals[0].goalName != "Follow" && this.agent.employer == null && this.agent.rescueForQuest == null)
				{
					if (this.agent.agentName == "Gorilla")
					{
						num = 20f;
					}
					else
					{
						num = 250f;
					}
					for (int m = 0; m < this.gc.quests.mainQuestList.Count; m++)
					{
						Quest quest = this.gc.quests.mainQuestList[m];
						if (quest.questStatus != "NotAccepted" && quest.questType == "Rescue" && quest.questTarget1 == this.agent)
						{
							num = 7f;
						}
					}
				}
				else if (danger.dangerSize == "AnnoyedAgent")
				{
					if (this.agent.employer != null)
					{
						num = 7f;
					}
					else
					{
						num = 30f;
					}
				}
				else if (danger.dangerType != "Prison" && danger.dangerType != "Minor" && danger.dangerType != "ReallyMinor" && danger.dangerSize != "AnnoyedAgent")
				{
					num = 30f;
				}
				else if ((danger.dangerType == "Minor" || danger.dangerType == "ReallyMinor") && danger.agent != null && this.agent.modToughness == 0 && this.agent.slaveOwners.Count == 0 && this.agent.relationships.GetRel(danger.agent) != "Aligned" && this.agent.relationships.GetRel(danger.agent) != "Loyal" && this.agent.relationships.GetRel(danger.agent) != "Hateful" && this.agent.questGiverQuest == null && this.agent.questEnderQuest == null && this.agent.killForQuest == null && this.agent.rescueForQuest == null && this.brain.Goals[0].goalName != "Follow" && this.agent.employer == null)
				{
					TileData tileData = this.gc.tileInfo.GetTileData(this.agent.tr.position);
					if (tileData.chunkID == this.agent.startingChunk && tileData.owner > 0)
					{
						tileData = this.gc.tileInfo.GetTileData(danger.agent.tr.position);
						if (tileData.owner > 0 && this.agent.prisoner == danger.agent.prisoner)
						{
							num = 15f;
						}
					}
					else
					{
						num = 15f;
					}
				}
			}
			if (flag4)
			{
				num = 0f;
			}
			if (num >= num3)
			{
				num3 = num;
				if (danger != null)
				{
					this.tempGoalFleeDanger.danger = danger;
					this.tempGoalFleeDanger.dangerType = danger.dangerType;
					this.tempGoalFleeDanger.dangerPos = danger.tr.position;
				}
				else if (this.brain.Goals[0].goalName == "FleeDanger")
				{
					GoalFleeDanger goalFleeDanger2 = (GoalFleeDanger)this.brain.Goals[0];
					this.tempGoalFleeDanger.danger = goalFleeDanger2.danger;
					this.tempGoalFleeDanger.dangerType = goalFleeDanger2.dangerType;
					this.tempGoalFleeDanger.dangerPos = goalFleeDanger2.dangerPos;
				}
				text = "FleeDanger";
			}
		}
		if (this.agent.canWarn != null && num3 < 10f)
		{
			num = 10f;
			if (num >= num3)
			{
				num3 = num;
				this.tempGoalFollow.followingAgent = this.agent.canWarn;
				text = "Follow";
			}
		}
		if (this.agent.listeningToAgentsJoke != null && num3 < 10f)
		{
			num = 10f;
			if (num >= num3)
			{
				num3 = num;
				this.tempGoalFollow.followingAgent = this.agent.listeningToAgentsJoke;
				text = "Follow";
			}
		}
		for (int n = 0; n < this.gc.playerAgentList.Count; n++)
		{
			Agent agent4 = this.gc.playerAgentList[n];
			bool flag9 = false;
			if (this.gc.multiplayerMode && this.agent.interactingAgent == agent4 && !agent4.localPlayer)
			{
				flag9 = true;
			}
			if (agent4.interactionHelper.interactionObject == this.agent.agentSprite.gameObject || flag9)
			{
				if (this.agent.questGiverQuest != null)
				{
					num = 1000f;
				}
				else
				{
					num = 9.2f;
				}
				if (num >= num3)
				{
					num3 = num;
					this.tempGoalInteract.interactingAgent = agent4;
					text = "Interact";
				}
			}
		}
		if (this.agent.wantsToExit && num3 < 200f)
		{
			num = 200f;
			if (num >= num3)
			{
				num3 = num;
				if (this.agent.rescueForQuest != null)
				{
					this.tempGoalWalkToExit.myObject = this.gc.startingPoint;
				}
				else
				{
					this.tempGoalWalkToExit.myObject = this.gc.exitPoint;
				}
				text = "WalkToExit";
			}
		}
		if ((this.agent.job == "Follow" || this.agent.job == string.Empty) && this.agent.jobBig == string.Empty && this.agent.following != null && num3 < 200f && this.agent.following.prisoner == this.agent.prisoner)
		{
			if (this.agent.rescueForQuest != null)
			{
				num = 200f;
			}
			else if (this.agent.relationships.GetRel(this.agent.following) == "Hateful")
			{
				num = 10f;
			}
			else
			{
				num = 8f;
			}
			if (num >= num3)
			{
				num3 = num;
				this.tempGoalFollow.followingAgent = this.agent.following;
				text = "Follow";
			}
		}
		if ((this.agent.job != string.Empty || (this.agent.jobBig != string.Empty && this.agent.job == string.Empty)) && num3 < 10f)
		{
			num = 10f;
			if (this.agent.job == string.Empty)
			{
				this.agent.job = this.agent.jobBig;
			}
			if (num >= num3)
			{
				num3 = num;
				this.tempGoalDoJob.workingForAgent = this.agent.employer;
				this.tempGoalDoJob.curJob = this.agent.job;
				this.tempGoalDoJob.assignedPos = this.agent.assignedPos;
				this.tempGoalDoJob.assignedAgent = this.agent.assignedAgent;
				text = "DoJob";
			}
		}
		if (num3 < 9.5f)
		{
			float num15 = 0f;
			float num16 = 9999f;
			Noise noise = null;
			float num17 = 0f;
			bool flag10 = false;
			Noise noise2 = null;
			bool flag11 = false;
			if (this.brain.Goals[0].goalName == "NoiseReact")
			{
				noise2 = this.agent.mostRecentNoise;
				flag11 = true;
			}
			else if (this.agent.mostRecentGoal == "NoiseReact" && this.agent.mostRecentNoise.distraction)
			{
				noise2 = this.agent.mostRecentNoise;
			}
			if (noise2 != null && (noise2.isActiveAndEnabled || flag11))
			{
				float num18 = this.agent.movement.GetDistance(this.go, noise2.go);
				float num19 = num18 * 100f * Mathf.Pow(this.agent.curNoiseVol + 1f, 1.5f);
				bool flag12 = false;
				for (int num20 = 0; num20 < noise2.noiseCrimes.Count; num20++)
				{
					NoiseCrime noiseCrime = noise2.noiseCrimes[num20];
					if (noiseCrime.victim == this.agent)
					{
						num19 = num18 * 100f * Mathf.Pow(this.agent.curNoiseVol + 1f, 1.5f);
						num19 *= 200f;
						num16 = num18;
						flag12 = true;
					}
				}
				if (noise2.type == "DoorHelper" || noise2.type == "Alarm")
				{
					num19 *= 10f;
				}
				if (flag12)
				{
					num = 9.5f;
				}
				else
				{
					num = 9f;
				}
				noise = noise2;
				num15 = num19;
				num17 = this.agent.curNoiseVol;
			}
			foreach (KeyValuePair<int, Noise> keyValuePair in this.gc.noiseDic)
			{
				Noise value = keyValuePair.Value;
				float num18 = this.agent.movement.GetDistance(this.go, value.go);
				if (value.agent != this.agent && this.brain.Goals[0].goalName != "Battle" && value.state == 0 && this.agent.following == null)
				{
					bool flag13 = true;
					if (this.agent.pathing == 1)
					{
						if ((value.volume == 0f || value.volume == 0.2f || value.volume == 0.5f) && value.type != "BulletHitAgent")
						{
							flag13 = false;
						}
						if (this.agent.job == "Follow")
						{
							flag13 = false;
						}
						if (this.agent.canWarn != null)
						{
							flag13 = false;
						}
					}
					if (value.agentsHeard.Contains(this.agent))
					{
						flag13 = false;
					}
					if ((value.volume == 0f || value.type != "BulletHitAgent") && this.agent.statusEffects.hasStatusEffect("HearingBlocked"))
					{
						flag13 = false;
					}
					if (value.volume == 0.2f && this.agent.mostRecentGoal != "Guard")
					{
						flag13 = false;
					}
					if (value.type == "Trespassing" && this.agent.job == "Follow")
					{
						flag13 = false;
					}
					if (value.targetAgent != null && value.targetAgent != this.agent)
					{
						flag13 = false;
					}
					if (value.type == "LoudGuy" && value.playfieldObject != null && this.agent.job == "Follow" && value.playfieldObject.playfieldObjectType == "Agent")
					{
						Agent agent5 = (Agent)value.playfieldObject;
						if (agent5.isPlayer > 0)
						{
							flag13 = false;
						}
					}
					if (value.type == "Flee" && this.agent.zombified)
					{
						flag13 = false;
					}
					if (value.type == "Joke")
					{
						TileData tileData2 = this.gc.tileInfo.GetTileData(this.agent.tr.position);
						TileData tileData3 = this.gc.tileInfo.GetTileData(value.tr.position);
						if (((tileData2.chunkID != tileData3.chunkID && tileData3.owner != 0) || tileData2.owner != tileData3.owner) && !this.agent.answeringDoor)
						{
							flag13 = false;
						}
					}
					bool flag14 = false;
					if (value.type == "DoorHelper")
					{
						TileData tileData4 = this.gc.tileInfo.GetTileData(this.agent.tr.position);
						TileData tileData5 = this.gc.tileInfo.GetTileData(value.tr.position);
						if (tileData4.chunkID != tileData5.chunkID || tileData4.owner != tileData5.owner || value.doorHelperAgent != this.agent)
						{
							flag13 = false;
							flag14 = true;
						}
					}
					else if (value.type == "WindowHelper")
					{
						TileData tileData6 = this.gc.tileInfo.GetTileData(this.agent.tr.position);
						TileData tileData7 = this.gc.tileInfo.GetTileData(value.tr.position);
						if (!this.gc.tileInfo.IsIndoors(this.agent.tr.position) && value.windowHelperAgent != this.agent)
						{
							flag13 = false;
						}
						else if ((tileData6.chunkID != tileData7.chunkID || tileData6.owner != tileData7.owner) && value.windowHelperAgent != this.agent)
						{
							flag13 = false;
						}
						else if (value.windowHelperAgent != this.agent)
						{
							flag13 = false;
						}
						else if (value.windowHelperAgent == this.agent && value.outsideWindowNoise != null)
						{
							Noise outsideWindowNoise = value.outsideWindowNoise;
							float distance2 = this.agent.movement.GetDistance(this.go, outsideWindowNoise.go);
							float noiseDistance = value.noiseDistance;
							if (distance2 >= noiseDistance)
							{
								flag13 = false;
							}
						}
					}
					else if (value.type == "Alarm")
					{
						TileData tileData8 = this.gc.tileInfo.GetTileData(value.tr.position);
						if (this.agent.startingChunk != value.playfieldObject.startingChunk || this.agent.ownerID != tileData8.owner || (this.agent.startingSector != 0 && this.agent.startingSector != value.playfieldObject.startingSector))
						{
							flag13 = false;
						}
					}
					if (this.agent.sleeping && value.type != "WindowHelper" && (!(value.type == "DoorHelper") || !flag14) && value.volume < 3f)
					{
						if (value.tr.position.x < 4999f)
						{
							TileData tileData9 = this.gc.tileInfo.GetTileData(value.tr.position);
							flag13 = tileData9.owner > 0;
						}
						else
						{
							flag13 = false;
						}
					}
					else if (this.agent.sleeping && value.type == "WindowHelper" && value.type2 != "RapOnWindow" && value.volume < 3f)
					{
						flag13 = false;
					}
					if (flag13 && (num18 < Mathf.Clamp(value.noiseDistance, 0f, this.agent.hearingRange) || (value.bulletMadeNoise && num18 < 10.8f)))
					{
						float num19 = num18 * 100f * Mathf.Pow(value.volume + 1f, 1.5f);
						bool flag15 = false;
						for (int num21 = 0; num21 < value.noiseCrimes.Count; num21++)
						{
							NoiseCrime noiseCrime2 = value.noiseCrimes[num21];
							if (noiseCrime2.victim == this.agent && (!this.agent.investigatingCrime || num18 != num16))
							{
								num19 *= 10f;
								flag15 = true;
							}
						}
						if (value.type == "DoorHelper")
						{
							num19 *= 10f;
							if (noise != null && noise.type == "Joke")
							{
								num19 = 0f;
							}
						}
						if (value.type == "Alarm")
						{
							num19 *= 10f;
							if (noise != null && noise.type == "Joke")
							{
								num19 = 0f;
							}
						}
						if (value.type == "Joke")
						{
							num19 *= 10f;
							if (noise != null && noise.type == "DoorHelper")
							{
								num19 = num15 + 1f;
							}
						}
						if (num19 >= num15)
						{
							if (flag15)
							{
								num = 9.5f;
							}
							else
							{
								num = 9f;
							}
							noise = value;
							num15 = num19;
							num17 = value.volume;
						}
						if (value.type == "WindowHelper" && value.windowHelperAgent == this.agent && !flag10 && this.brain.Goals[0].goalName != "NoiseReact")
						{
							num = 9f;
							noise = value;
							num15 = 9999999f;
							num17 = value.volume;
						}
						if (value.type == "WindowHelper" && value.windowHelperAgent == this.agent && value.closestWindow != null && !flag10 && this.brain.Goals[0].goalName != "NoiseReact")
						{
							num = 9f;
							noise = value;
							num15 = 99999990f;
							flag10 = true;
							num17 = value.volume;
						}
					}
				}
			}
			if (num >= num3 && noise != null)
			{
				num3 = num;
				this.tempGoalNoiseReact.noise = noise;
				this.tempGoalNoiseReact.noisePosition = noise.tr.position;
				text = "NoiseReact";
				this.agent.curNoiseVol = num17;
				this.agent.mostRecentNoise = noise;
			}
		}
		if (this.gc.dangerList.Count > 0)
		{
			num = 0f;
			Danger danger3 = null;
			for (int num22 = 0; num22 < this.gc.dangerList.Count; num22++)
			{
				Danger danger4 = this.gc.dangerList[num22];
				if ((danger4.dangerType == "Gas" || danger4.dangerType == "Fire") && danger4.startingChunk == this.agent.startingChunk)
				{
					bool flag16 = true;
					if (danger4.dangerType == "Fire" && danger4.playfieldObject != null && !this.tileInfo.IsIndoors(danger4.playfieldObject.tr.position))
					{
						flag16 = false;
					}
					if (danger4.dangerType == "Gas" && this.agent.statusEffects.hasStatusEffect("ResistGas"))
					{
						flag16 = false;
					}
					if (flag16)
					{
						num = 6f;
						danger3 = danger4;
					}
				}
			}
			if (num >= num3)
			{
				num3 = num;
				this.tempGoalWaitForDangerEnd.danger = danger3;
				text = "WaitForDangerEnd";
			}
		}
		if (this.agent.defaultGoal == "Guard" && !this.agent.hasFled && num3 < 5f)
		{
			num = 5f;
			if (num >= num3)
			{
				num3 = num;
				text = "Guard";
			}
		}
		if (this.agent.defaultGoal == "Patrol" && !this.agent.hasFled && num3 < 5f)
		{
			num = 5f;
			PatrolPointInterest patrolPointInterest = null;
			for (int num23 = 0; num23 < this.agent.patrolPointInterests.Count; num23++)
			{
				PatrolPointInterest patrolPointInterest2 = this.agent.patrolPointInterests[num23];
				if (patrolPointInterest2.patrolPoint.pointNum == this.agent.curPatrolPoint)
				{
					patrolPointInterest = patrolPointInterest2;
				}
			}
			if (num >= num3 && patrolPointInterest != null && patrolPointInterest.patrolPoint != null)
			{
				num3 = num;
				this.tempGoalPatrol.patrolPointInterest = patrolPointInterest;
				this.tempGoalPatrol.patrolPoint = patrolPointInterest.patrolPoint;
				text = "Patrol";
			}
		}
		if ((this.agent.defaultGoal == string.Empty || this.agent.defaultGoal == "CuriousObject") && this.agent.interests.Count > 0)
		{
			num = 0f;
			float num24 = 0f;
			Interest interest = null;
			if (this.agent.interest == null)
			{
				if (num3 < 3f)
				{
					for (int num25 = 0; num25 < this.agent.interests.Count; num25++)
					{
						Interest interest2 = this.agent.interests[num25];
						bool flag17 = true;
						if (interest2.playfieldObject.CompareTag("Agent"))
						{
							Agent agent6 = (Agent)interest2.playfieldObject;
							if (!agent6.dead)
							{
								flag17 = false;
							}
						}
						if (flag17)
						{
							float distance3 = this.agent.movement.GetDistance(this.go, interest2.playfieldObject.go);
							float num26 = 30f * interest2.interestValue / (distance3 * 100f);
							if (num26 > num24)
							{
								num = Mathf.Clamp(num26, 0f, 3f);
								interest = interest2;
								num24 = num26;
							}
						}
					}
				}
			}
			else
			{
				num = 3f;
				interest = this.agent.interest;
			}
			if (num >= num3 && interest != null && interest.playfieldObject != null)
			{
				num3 = num;
				this.tempGoalCuriousObject.interest = interest;
				this.tempGoalCuriousObject.playfieldObject = interest.playfieldObject;
				text = "CuriousObject";
			}
		}
		if (this.agent.investigation > 0 && num3 < 0.9f)
		{
			num = 0.9f;
			if (num >= num3)
			{
				num3 = num;
				this.tempGoalInvestigate.investigatePosition = this.agent.investigatePosition;
				text = "Investigate";
			}
		}
		if (this.agent.defaultGoal == "Wander" && num3 < 2f)
		{
			num = 2f;
			if (num >= num3)
			{
				num3 = num;
				text = "Wander";
			}
		}
		if ((this.agent.defaultGoal == "WanderFar" && num3 < 2f) || (this.agent.enraged && num < 7f))
		{
			if (this.agent.enraged)
			{
				num = 7f;
			}
			else
			{
				num = 2f;
			}
			if (num >= num3)
			{
				num3 = num;
				text = "WanderFar";
			}
		}
		if (this.agent.defaultGoal == "WanderInOwnedProperty" && num3 < 2f)
		{
			num = 2f;
			if (num >= num3)
			{
				num3 = num;
				text = "WanderInOwnedProperty";
			}
		}
		if (this.agent.defaultGoal == "Sleep" && num3 < 1.1f)
		{
			if (this.agent.cantSleep && this.agent.modLeashes == 1)
			{
				this.agent.defaultGoal = "Guard";
			}
			else if (!this.agent.cantSleep)
			{
				num = 1.1f;
				if (num >= num3)
				{
					num3 = num;
					text = "Sleep";
				}
			}
		}
		if (this.agent.tripped || this.agent.dizzy || this.agent.electrocuted || this.agent.gettingArrestedByAgent != null || this.agent.relationships.joiningParty)
		{
			num = 1000000f;
			if (num >= num3)
			{
				num3 = num;
				text = "DoNothing";
			}
		}
		if (this.agent.agentName == "Robot")
		{
			num = 10000000f;
			if (num >= num3)
			{
				num3 = num;
				this.tempGoalRobotFollow.followingAgent = null;
				this.tempGoalRobotFollow.followingAgent = this.gc.playerAgent;
				if (this.gc.playerAgentList.Count > 1)
				{
					float num27 = 1000000f;
					Agent agent7 = this.gc.playerAgent;
					for (int num28 = 0; num28 < this.gc.playerAgentList.Count; num28++)
					{
						if (Vector2.Distance(this.gc.playerAgentList[num28].tr.position, this.agent.tr.position) < num27 && !this.gc.playerAgentList[num28].dead && !this.gc.playerAgentList[num28].ghost)
						{
							agent7 = this.gc.playerAgentList[num28];
							num27 = Vector2.Distance(agent7.tr.position, this.agent.tr.position);
							this.tempGoalRobotFollow.followingAgent = agent7;
						}
					}
				}
				for (int num29 = 0; num29 < this.gc.agentList.Count; num29++)
				{
					if (this.gc.agentList[num29].hologram && !this.gc.agentList[num29].disappeared)
					{
						if (Vector2.Distance(this.gc.agentList[num29].tr.position, this.tr.position) < Vector2.Distance(this.tempGoalRobotFollow.followingAgent.tr.position, this.tr.position))
						{
							this.tempGoalRobotFollow.followingAgent = this.gc.agentList[num29];
						}
						break;
					}
				}
				if (this.tempGoalRobotFollow.followingAgent != null)
				{
					this.agent.opponent = this.tempGoalRobotFollow.followingAgent;
					text = "RobotFollow";
				}
			}
		}
		if (num3 == 0f)
		{
			num = 1f;
			if (num >= num3)
			{
				num3 = num;
				text = "Idle";
			}
		}
		if (this.gc.cinematic || this.agent.cinematic || (this.gc.levelType == "Tutorial" && this.agent.agentName == "ResistanceLeader"))
		{
			num = 1000000f;
			if (num >= num3)
			{
				num3 = num;
				text = "Cinematic";
			}
		}
		if ((this.agent.mostRecentGoal == "NoiseReact" && text != "NoiseReact") || (this.agent.mostRecentGoal == "DoJob" && text != "DoJob"))
		{
			this.CancelSearchStaticStateIndicator();
		}
		if (this.agent.mostRecentGoal == "Battle" && text != "Battle")
		{
			if (!this.agent.dead && this.agent.agentName == "Assassin" && this.agent.gang > 0)
			{
				this.agent.countdownToInvisible = 10;
			}
		}
		else if (this.agent.countdownToInvisible > 0)
		{
			this.agent.countdownToInvisible--;
			if (this.agent.countdownToInvisible == 0 && !this.agent.dead && text != "Battle")
			{
				this.agent.statusEffects.AddStatusEffect("InvisiblePermanent", false);
			}
		}
		switch (text)
		{
		case "Battle":
			if (text != this.brain.Goals[0].goalName)
			{
				if (this.agent.mostRecentGoal != "Battle" && this.agent.mostRecentGoal != "Flee")
				{
					if (!this.tempGoalBattle.battlingAgent.objectAgent && (!this.agent.justGotUp || !this.agent.battlingBeforeTrip) && !this.agent.zombified)
					{
						this.gc.spawnerMain.SpawnStateIndicator(this.agent, "StartBattle");
					}
					this.agent.battlingBeforeTrip = false;
					this.agent.relationships.RelDic[this.tempGoalBattle.battlingAgent.UID].canBeSetBack = false;
					if (this.agent.isPlayer == 0 && !this.tempGoalBattle.battlingAgent.objectAgent && (!this.agent.justGotUp || !this.agent.battlingBeforeTrip) && this.agent.SayDialogue("StartBattle") == string.Empty)
					{
						this.agent.Say(string.Empty);
					}
					if (this.agent.agentName == "Assassin" && this.agent.gang > 0)
					{
						this.agent.statusEffects.RemoveStatusEffect("InvisiblePermanent", false);
					}
					if (this.tempGoalBattle.battlingAgent.isPlayer > 0)
					{
						Relationship relationship3 = this.agent.relationships.RelDic[this.tempGoalBattle.battlingAgent.UID];
						if (!relationship3.didAnger)
						{
							relationship3.didAnger = true;
							this.gc.stats.AddToStat(this.tempGoalBattle.battlingAgent, "Angered", 1);
						}
						if (!relationship3.didHostile)
						{
							relationship3.didHostile = true;
							this.gc.stats.AddToStat(this.tempGoalBattle.battlingAgent, "Hostiled", 1);
						}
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
			else
			{
				GoalBattle goalBattle = (GoalBattle)this.brain.Goals[0];
				if (goalBattle.battlingAgent != this.tempGoalBattle.battlingAgent)
				{
					this.SwitchGoal(new GoalBattle
					{
						battlingAgent = this.tempGoalBattle.battlingAgent
					});
				}
			}
			break;
		case "Flee":
			if (text != this.brain.Goals[0].goalName)
			{
				if (this.agent.mostRecentGoal != "Flee" && this.agent.isPlayer == 0 && !this.tempGoalFlee.fleeingAgent.objectAgent && this.agent.SayDialogue("FleeBattle") == string.Empty)
				{
					this.agent.Say(string.Empty);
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
			}
			else
			{
				GoalFlee goalFlee = (GoalFlee)this.brain.Goals[0];
				if (goalFlee.fleeingAgent != this.tempGoalFlee.fleeingAgent)
				{
					this.SwitchGoal(new GoalFlee
					{
						fleeingAgent = this.tempGoalFlee.fleeingAgent
					});
				}
			}
			break;
		case "FleeDanger":
			if (text != this.brain.Goals[0].goalName)
			{
				if (this.agent.mostRecentGoal != "FleeDanger" && this.agent.isPlayer == 0 && this.agent.SayDialogue("FleeDanger") == string.Empty)
				{
					this.agent.Say(string.Empty);
				}
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalFleeDanger
				{
					danger = this.tempGoalFleeDanger.danger,
					dangerType = this.tempGoalFleeDanger.dangerType,
					dangerPos = this.tempGoalFleeDanger.dangerPos
				});
				this.agent.agentActive = true;
				this.agent.cantSleep = true;
				this.agent.SetRunBackToPosition(true);
			}
			else
			{
				GoalFleeDanger goalFleeDanger3 = (GoalFleeDanger)this.brain.Goals[0];
				if (goalFleeDanger3.danger != this.tempGoalFleeDanger.danger)
				{
					this.SwitchGoal(new GoalFleeDanger
					{
						danger = this.tempGoalFleeDanger.danger,
						dangerType = this.tempGoalFleeDanger.dangerType,
						dangerPos = this.tempGoalFleeDanger.dangerPos
					});
				}
			}
			break;
		case "WaitForDangerEnd":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalWaitForDangerEnd
				{
					danger = this.tempGoalWaitForDangerEnd.danger
				});
				this.agent.agentActive = true;
			}
			break;
		case "Wander":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				GoalWander goalWander = new GoalWander();
				this.SwitchGoal(goalWander);
				this.agent.agentActive = false;
			}
			break;
		case "WanderFar":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				GoalWanderFar goalWanderFar = new GoalWanderFar();
				this.SwitchGoal(goalWanderFar);
				if (this.agent.killForQuest == null && this.agent.rescueForQuest == null && (!(this.agent.agentName == "Assassin") || this.agent.gang <= 0))
				{
					this.agent.agentActive = false;
				}
				else
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case "WanderInOwnedProperty":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				GoalWanderInOwnedProperty goalWanderInOwnedProperty = new GoalWanderInOwnedProperty();
				this.SwitchGoal(goalWanderInOwnedProperty);
				this.agent.agentActive = false;
			}
			break;
		case "WalkToExit":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalWalkToExit
				{
					myObject = this.tempGoalWalkToExit.myObject
				});
				this.agent.agentActive = false;
			}
			break;
		case "Follow":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalFollow
				{
					followingAgent = this.tempGoalFollow.followingAgent
				});
				this.agent.agentActive = true;
				this.agent.SetRunBackToPosition(true);
			}
			else
			{
				GoalFollow goalFollow = (GoalFollow)this.brain.Goals[0];
				if (goalFollow.followingAgent != this.tempGoalFollow.followingAgent)
				{
					this.SwitchGoal(new GoalFollow
					{
						followingAgent = this.tempGoalFollow.followingAgent
					});
				}
			}
			break;
		case "DoJob":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalDoJob
				{
					workingForAgent = this.tempGoalDoJob.workingForAgent,
					curJob = this.tempGoalDoJob.curJob,
					assignedPos = this.tempGoalDoJob.assignedPos,
					assignedAgent = this.tempGoalDoJob.assignedAgent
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
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent
					});
				}
				else if (goalDoJob.curJob != this.tempGoalDoJob.curJob)
				{
					this.SwitchGoal(new GoalDoJob
					{
						workingForAgent = this.tempGoalDoJob.workingForAgent,
						curJob = this.tempGoalDoJob.curJob,
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent
					});
				}
				else if (goalDoJob.assignedPos != this.tempGoalDoJob.assignedPos)
				{
					this.SwitchGoal(new GoalDoJob
					{
						workingForAgent = this.tempGoalDoJob.workingForAgent,
						curJob = this.tempGoalDoJob.curJob,
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent
					});
				}
				else if (goalDoJob.assignedAgent != this.tempGoalDoJob.assignedAgent)
				{
					this.SwitchGoal(new GoalDoJob
					{
						workingForAgent = this.tempGoalDoJob.workingForAgent,
						curJob = this.tempGoalDoJob.curJob,
						assignedPos = this.tempGoalDoJob.assignedPos,
						assignedAgent = this.tempGoalDoJob.assignedAgent
					});
				}
			}
			break;
		case "NoiseReact":
			if (text != this.brain.Goals[0].goalName)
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
			else
			{
				GoalNoiseReact goalNoiseReact = (GoalNoiseReact)this.brain.Goals[0];
				if (goalNoiseReact.noise != this.tempGoalNoiseReact.noise)
				{
					this.SwitchGoal(new GoalNoiseReact
					{
						noise = this.tempGoalNoiseReact.noise,
						noisePosition = this.tempGoalNoiseReact.noisePosition
					});
				}
			}
			break;
		case "CuriousObject":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalCuriousObject
				{
					interest = this.tempGoalCuriousObject.interest,
					playfieldObject = this.tempGoalCuriousObject.playfieldObject
				});
				this.agent.agentActive = false;
			}
			else
			{
				GoalCuriousObject goalCuriousObject = (GoalCuriousObject)this.brain.Goals[0];
				if (goalCuriousObject.interest != this.tempGoalCuriousObject.interest)
				{
					this.SwitchGoal(new GoalCuriousObject
					{
						interest = this.tempGoalCuriousObject.interest,
						playfieldObject = this.tempGoalCuriousObject.playfieldObject
					});
				}
			}
			break;
		case "Investigate":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalInvestigate
				{
					investigatePosition = this.tempGoalInvestigate.investigatePosition
				});
				this.agent.agentActive = true;
			}
			else
			{
				GoalInvestigate goalInvestigate = (GoalInvestigate)this.brain.Goals[0];
				if (goalInvestigate.investigatePosition != this.tempGoalInvestigate.investigatePosition)
				{
					this.SwitchGoal(new GoalInvestigate
					{
						investigatePosition = this.tempGoalInvestigate.investigatePosition
					});
				}
			}
			break;
		case "Guard":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				GoalGuard goalGuard = new GoalGuard();
				this.SwitchGoal(goalGuard);
				this.agent.agentActive = false;
				if (Vector2.Distance(this.agent.tr.position, this.agent.startingPosition) > 0.4f)
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case "Patrol":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalPatrol
				{
					patrolPoint = this.tempGoalPatrol.patrolPoint,
					patrolPointInterest = this.tempGoalPatrol.patrolPointInterest
				});
				this.agent.agentActive = false;
			}
			else
			{
				GoalPatrol goalPatrol = (GoalPatrol)this.brain.Goals[0];
				if (goalPatrol.patrolPointInterest != this.tempGoalPatrol.patrolPointInterest)
				{
					this.SwitchGoal(new GoalPatrol
					{
						patrolPoint = this.tempGoalPatrol.patrolPoint,
						patrolPointInterest = this.tempGoalPatrol.patrolPointInterest
					});
				}
			}
			break;
		case "Interact":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalInteract
				{
					interactingAgent = this.tempGoalInteract.interactingAgent
				});
				this.agent.agentActive = true;
			}
			else
			{
				GoalInteract goalInteract = (GoalInteract)this.brain.Goals[0];
				if (goalInteract.interactingAgent != this.tempGoalInteract.interactingAgent)
				{
					this.SwitchGoal(new GoalInteract
					{
						interactingAgent = this.tempGoalInteract.interactingAgent
					});
				}
			}
			break;
		case "Idle":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				GoalIdle goalIdle = new GoalIdle();
				this.SwitchGoal(goalIdle);
				this.agent.agentActive = false;
			}
			break;
		case "Cinematic":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				GoalCinematic goalCinematic = new GoalCinematic();
				this.SwitchGoal(goalCinematic);
				this.agent.agentActive = false;
			}
			break;
		case "Sleep":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				GoalSleep goalSleep = new GoalSleep();
				this.SwitchGoal(goalSleep);
				this.agent.agentActive = false;
				if (Vector2.Distance(this.agent.tr.position, this.agent.startingPosition) > 0.4f)
				{
					this.agent.agentActive = true;
				}
			}
			break;
		case "DoNothing":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				GoalDoNothing goalDoNothing = new GoalDoNothing();
				this.SwitchGoal(goalDoNothing);
				this.agent.agentActive = true;
			}
			break;
		case "RobotFollow":
			if (text != this.brain.Goals[0].goalName)
			{
				this.CancelSearchStaticStateIndicator();
				this.SwitchGoal(new GoalRobotFollow
				{
					followingAgent = this.tempGoalRobotFollow.followingAgent
				});
				this.agent.agentActive = true;
			}
			else
			{
				GoalRobotFollow goalRobotFollow = (GoalRobotFollow)this.brain.Goals[0];
				if (goalRobotFollow.followingAgent != this.tempGoalRobotFollow.followingAgent)
				{
					this.SwitchGoal(new GoalRobotFollow
					{
						followingAgent = this.tempGoalRobotFollow.followingAgent
					});
				}
			}
			break;
		}
		this.agent.justHitByAgent = null;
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
		if (this.gc.multiplayerMode)
		{
			this.SendMostRecentGoalByte();
		}
	}

	public void CancelSearchStaticStateIndicator()
	{
		if (this.agent.stateIndicator != null && this.agent.stateIndicator.curAnim == "SearchStatic")
		{
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
		}
	}

	public void SendMostRecentGoalByte()
	{
		string mostRecentGoal = this.agent.mostRecentGoal;
		switch (mostRecentGoal)
		{

			this.agent.NetworkmostRecentGoalByte = 0;
			return;
		case "Battle":
			this.agent.NetworkmostRecentGoalByte = 1;
			return;
		case "Flee":
			this.agent.NetworkmostRecentGoalByte = 2;
			return;
		case "FleeDanger":
			this.agent.NetworkmostRecentGoalByte = 3;
			return;
		case "Follow":
			this.agent.NetworkmostRecentGoalByte = 4;
			return;
		case "Interact":
			this.agent.NetworkmostRecentGoalByte = 5;
			return;
		case "WalkToExit":
			this.agent.NetworkmostRecentGoalByte = 6;
			return;
		case "DoJob":
			this.agent.NetworkmostRecentGoalByte = 7;
			return;
		case "NoiseReact":
			this.agent.NetworkmostRecentGoalByte = 8;
			return;
		case "WaitForDangerEnd":
			this.agent.NetworkmostRecentGoalByte = 9;
			return;
		case "Guard":
			this.agent.NetworkmostRecentGoalByte = 10;
			return;
		case "Patrol":
			this.agent.NetworkmostRecentGoalByte = 11;
			return;
		case "CuriousObject":
			this.agent.NetworkmostRecentGoalByte = 12;
			return;
		case "Investigate":
			this.agent.NetworkmostRecentGoalByte = 13;
			return;
		case "Wander":
			this.agent.NetworkmostRecentGoalByte = 14;
			return;
		case "WanderFar":
			this.agent.NetworkmostRecentGoalByte = 15;
			return;
		case "Sleep":
			this.agent.NetworkmostRecentGoalByte = 16;
			return;
		case "DoNothing":
			this.agent.NetworkmostRecentGoalByte = 17;
			return;
		case "RobotFollow":
			this.agent.NetworkmostRecentGoalByte = 18;
			return;
		case "Idle":
			this.agent.NetworkmostRecentGoalByte = 19;
			return;
		case "Cinematic":
			this.agent.NetworkmostRecentGoalByte = 20;
			return;
		case "WanderInOwnedProperty":
			this.agent.NetworkmostRecentGoalByte = 21;
			return;
		}
		this.agent.NetworkmostRecentGoalByte = 0;
	}

	public void RetrieveMostRecentGoalByte()
	{
		switch (this.agent.mostRecentGoalByte)
		{
		case 0:
			this.agent.mostRecentGoal = string.Empty;
			break;
		case 1:
			this.agent.mostRecentGoal = "Battle";
			break;
		case 2:
			this.agent.mostRecentGoal = "Flee";
			break;
		case 3:
			this.agent.mostRecentGoal = "FleeDanger";
			break;
		case 4:
			this.agent.mostRecentGoal = "Follow";
			break;
		case 5:
			this.agent.mostRecentGoal = "Interact";
			break;
		case 6:
			this.agent.mostRecentGoal = "WalkToExit";
			break;
		case 7:
			this.agent.mostRecentGoal = "DoJob";
			break;
		case 8:
			this.agent.mostRecentGoal = "NoiseReact";
			break;
		case 9:
			this.agent.mostRecentGoal = "WaitForDangerEnd";
			break;
		case 10:
			this.agent.mostRecentGoal = "Guard";
			break;
		case 11:
			this.agent.mostRecentGoal = "Patrol";
			break;
		case 12:
			this.agent.mostRecentGoal = "CuriousObject";
			break;
		case 13:
			this.agent.mostRecentGoal = "Investigate";
			break;
		case 14:
			this.agent.mostRecentGoal = "Wander";
			break;
		case 15:
			this.agent.mostRecentGoal = "WanderFar";
			break;
		case 16:
			this.agent.mostRecentGoal = "Sleep";
			break;
		case 17:
			this.agent.mostRecentGoal = "DoNothing";
			break;
		case 18:
			this.agent.mostRecentGoal = "RobotFollow";
			break;
		case 19:
			this.agent.mostRecentGoal = "Idle";
			break;
		case 20:
			this.agent.mostRecentGoal = "Cinematic";
			break;
		case 21:
			this.agent.mostRecentGoal = "WanderInOwnedProperty";
			break;
		default:
			this.agent.mostRecentGoal = string.Empty;
			break;
		}
	}
}
