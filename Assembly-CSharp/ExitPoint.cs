using System;
using System.Collections;
using UnityEngine;

public class ExitPoint : ObjectReal
{
	public bool waitingForEveryoneFourPlayer;

	public void SetVars()
	{
		base.interactable = false;
		this.mouseable = false;
		this.gc.exitPoint = this;
		base.GetComponent<BoxCollider2D>().enabled = false;
		this.notRealObject = true;
		this.innerHelperObject = true;
		this.dontRecycleOrDestroy = true;
	}

	public override void RevertAllVars()
	{
		base.StopAllCoroutines();
		this.waitingForEveryoneFourPlayer = false;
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

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.CompareTag("Agent"))
		{
			this.TryToExit((Agent)collidingObject);
		}
	}

	public void DoExitUnlocks()
	{
		this.gc.unlocks.DoUnlock("CompleteLevel6", "Extra");
		this.gc.unlocks.DoUnlock("Endless", "Challenge");
		if (this.gc.challenges.Contains("TimeLimit"))
		{
			this.gc.unlocks.DoUnlock("TimeLimit2", "Challenge");
		}
		if (this.gc.challenges.Contains("NoMelee"))
		{
			this.gc.unlocks.DoUnlock("RocketLaunchers", "Challenge");
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].agentName == "Gorilla")
			{
				this.gc.unlocks.DoUnlock("GorillaTown", "Challenge");
				break;
			}
		}
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			ObjectReal objectReal = this.gc.objectRealList[j];
			if (objectReal.objectName == "EventTriggerFloor")
			{
				EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
				if (eventTriggerFloor.triggerType == "MayorElectionResultsPosition" && !eventTriggerFloor.triggerBool)
				{
					for (int k = 0; k < this.gc.agentList.Count; k++)
					{
						Agent agent = this.gc.agentList[k];
						if (agent.isMayor && !agent.dead && !agent.zombified && !this.gc.ending.badEnding)
						{
							this.gc.unlocks.DoUnlock("NonViolentWin", "Extra");
						}
					}
				}
			}
		}
		this.gc.sessionDataBig.totalWins++;
		this.gc.unlocks.SetPlayerStat("Wins", this.gc.sessionDataBig.totalDeaths);
		this.gc.sessionDataBig.totalGamesPlayed++;
		this.gc.unlocks.SetPlayerStat("GamesPlayed", this.gc.sessionDataBig.totalGamesPlayed);
	}

	public bool DetermineIfCanExit()
	{
		return this.gc.quests.floorComplete || this.gc.debugMode || this.gc.debugControls || this.gc.challenges.Contains("Sandbox") || this.gc.oneTimeVersion || (this.gc.customLevel && this.gc.quests.numQuests == 0);
	}

	public bool DetermineIfCanBodyguardExit(Agent myAgent)
	{
		if (myAgent.statusEffects.hasTrait("Bodyguard"))
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.employer == myAgent && agent.oma.bodyGuarded && (Vector2.Distance(agent.tr.position, myAgent.tr.position) > 5f || agent.dead))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void TryToExit(Agent myAgent)
	{
		if (myAgent.isPlayer > 0 && !myAgent.dead)
		{
			if (!this.DetermineIfCanBodyguardExit(myAgent))
			{
				myAgent.SayDialogue("ElevatorWontGoUpBodyguard");
				return;
			}
			if (this.DetermineIfCanExit())
			{
				if (((this.gc.freeVersion && this.gc.sessionDataBig.curLevel == 6) || (this.gc.arcadeMode && this.gc.sessionDataBig.curLevel == 15)) && !this.gc.menuGUI.endedGame)
				{
					if (this.gc.serverPlayer)
					{
						this.gc.menuGUI.endedGame = true;
						this.gc.menuGUI.demoOver = true;
						for (int i = 0; i < this.gc.playerAgentList.Count; i++)
						{
							if (this.gc.playerAgentList[i].localPlayer)
							{
								this.gc.mainGUI.statsScreenScript.DoStatsScreenUnlocks(this.gc.playerAgentList[i].isPlayer);
							}
						}
						this.DoExitUnlocks();
						this.gc.playerAgent.Suicide();
						return;
					}
					this.gc.playerAgent.objectMult.CmdDemoOver();
					return;
				}
				else if (!this.gc.menuGUI.endedGame)
				{
					myAgent.finishedLevelImmediate = true;
					if (myAgent.possessing)
					{
						if (this.gc.serverPlayer)
						{
							myAgent.statusEffects.DepossessStart(myAgent.inventory.FindItem("Depossessor"), false);
							myAgent.objectMult.SpecialAbility("Depossess", null);
						}
						else if (!myAgent.possessingChanging)
						{
							myAgent.objectMult.SpecialAbility("DepossessStart", null);
							myAgent.possessingChanging = true;
						}
					}
					if (myAgent.agentName == "MechFilled")
					{
						if (this.gc.serverPlayer)
						{
							myAgent.statusEffects.MechTransformBackStart(false);
							myAgent.objectMult.SpecialAbility("MechTransformBack", null);
						}
						else
						{
							myAgent.objectMult.SpecialAbility("MechTransformBackStartExit", null);
						}
					}
					else if (myAgent.agentName == "MechPilot")
					{
						myAgent.objectMult.MechDisappear();
					}
					myAgent.relationships.StopAgentsUnderMindControl();
					myAgent.mainGUI.HideEverything();
					myAgent.statusEffects.RechargeSpecialAbilityImmediate();
					myAgent.statusEffects.RemoveAllStatusEffectsNotBetweenLevels();
					myAgent.statusEffects.ExitBox(false);
					myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position, false);
					this.gc.audioHandler.Play(myAgent, "SpawnOnClients");
					if (!this.gc.multiplayerMode)
					{
						this.gc.minimap.SetPlayerMarkerInactiveLocal(myAgent.isPlayer);
						this.gc.minimapBig.SetPlayerMarkerInactiveLocal(myAgent.isPlayer);
					}
					myAgent.movement.Teleport(new Vector3(this.tr.position.x, this.tr.position.y, myAgent.tr.position.z));
					myAgent.GetComponent<CircleCollider2D>().enabled = false;
					myAgent.statusEffects.Disappear();
					myAgent.objectMult.DisappearEndOfLevel();
					if (this.gc.serverPlayer && myAgent.danger != null)
					{
						myAgent.danger.DestroyLate();
					}
					myAgent.inventory.RechargeItemsFully();
					myAgent.fakeDead = true;
					myAgent.stopTime = true;
					if (this.gc.serverPlayer)
					{
						this.EmployeesExit(myAgent);
					}
					this.FinishLevel(myAgent);
					return;
				}
			}
			else
			{
				myAgent.SayDialogue("ElevatorWontGoUp");
			}
		}
	}

	public void FinishLevel(Agent myAgent)
	{
		if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
		{
			if (this.gc.coopMode)
			{
				if (myAgent.isPlayer == 1)
				{
					if ((((this.gc.playerAgent2.dead || this.gc.playerAgent2.ghost) && !this.gc.playerAgent2.teleporting && !this.gc.playerAgent2.FellInHole() && !this.gc.playerAgent2.KnockedOut()) || this.gc.ending.endingState != 0 || this.gc.playerAgent2.finishedLevel) && !this.gc.playerAgent2.suicided)
					{
						myAgent.finishedLevel = true;
						myAgent.finishedLevelImmediate = true;
						this.gc.finishedLevelPlayer = myAgent;
						if (this.gc.playerAgent2.ghost && this.gc.ending.endingState == 0)
						{
							this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.gc.playerAgent2.tr.position, 0f);
							this.gc.audioHandler.Play(this.gc.playerAgent2, "Spawn");
							myAgent.movement.Teleport(new Vector3(this.tr.position.x, this.tr.position.y, myAgent.tr.position.z));
							this.gc.playerAgent2.GetComponent<CircleCollider2D>().enabled = false;
							this.gc.playerAgent2.statusEffects.Disappear();
							myAgent.objectMult.Disappear();
							if (this.gc.serverPlayer && myAgent.danger != null)
							{
								myAgent.danger.DestroyLate();
							}
							this.gc.playerAgent2.stopTime = true;
						}
						base.StartCoroutine(myAgent.mainGUI.ShowStatsScreenDelayed());
						base.StartCoroutine(this.gc.playerAgent2.mainGUI.ShowStatsScreenDelayed());
						return;
					}
					base.StartCoroutine(this.SwitchCamera(myAgent));
					return;
				}
				else if (myAgent.isPlayer == 2)
				{
					if ((((this.gc.playerAgent.dead || this.gc.playerAgent.ghost) && !this.gc.playerAgent.teleporting && !this.gc.playerAgent.FellInHole() && !this.gc.playerAgent.KnockedOut()) || this.gc.ending.endingState != 0 || this.gc.playerAgent.finishedLevel) && !this.gc.playerAgent.suicided)
					{
						myAgent.finishedLevel = true;
						myAgent.finishedLevelImmediate = true;
						this.gc.finishedLevelPlayer = myAgent;
						if (this.gc.playerAgent.ghost && this.gc.ending.endingState == 0)
						{
							this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.gc.playerAgent.tr.position, 0f);
							this.gc.audioHandler.Play(this.gc.playerAgent, "Spawn");
							myAgent.movement.Teleport(new Vector3(this.tr.position.x, this.tr.position.y, myAgent.tr.position.z));
							this.gc.playerAgent.GetComponent<CircleCollider2D>().enabled = false;
							this.gc.playerAgent.statusEffects.Disappear();
							myAgent.objectMult.Disappear();
							if (this.gc.serverPlayer && myAgent.danger != null)
							{
								myAgent.danger.DestroyLate();
							}
							this.gc.playerAgent.stopTime = true;
						}
						base.StartCoroutine(myAgent.mainGUI.ShowStatsScreenDelayed());
						base.StartCoroutine(this.gc.playerAgent.mainGUI.ShowStatsScreenDelayed());
						return;
					}
					base.StartCoroutine(this.SwitchCamera(myAgent));
					return;
				}
			}
			else if (this.gc.fourPlayerMode)
			{
				base.StartCoroutine(this.SwitchCameraFourPlayer(myAgent));
				if (!this.waitingForEveryoneFourPlayer)
				{
					base.StartCoroutine(this.FourPlayerWaitForEveryoneToFinishLevel());
					return;
				}
			}
			else if (this.gc.multiplayerMode)
			{
				myAgent.objectMult.FinishLevel();
				if (!this.checkAllAgentsHaveLeft(myAgent))
				{
					base.StartCoroutine(this.SwitchCamera(myAgent));
				}
			}
			return;
		}
		myAgent.finishedLevel = true;
		myAgent.finishedLevelImmediate = true;
		this.gc.finishedLevelPlayer = myAgent;
		if (this.gc.levelType == "Tutorial")
		{
			base.StartCoroutine(this.ExitTutorialDelayed());
			return;
		}
		base.StartCoroutine(myAgent.mainGUI.ShowStatsScreenDelayed());
	}

	private IEnumerator FourPlayerWaitForEveryoneToFinishLevel()
	{
		if (this.gc.ending.endingState == 0)
		{
			this.waitingForEveryoneFourPlayer = true;
			bool everyoneFinished = false;
			bool atLeastOneFinished = false;
			bool canExit = false;
			do
			{
				everyoneFinished = true;
				atLeastOneFinished = false;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					Agent agent = this.gc.playerAgentList[i];
					if (agent.finishedLevel)
					{
						atLeastOneFinished = true;
					}
					if (this.gc.arcadeMode)
					{
						if (((!agent.inactivePlayer || agent.teleporting || agent.FellInHole() || agent.KnockedOut()) && !agent.finishedLevel) || agent.suicided)
						{
							everyoneFinished = false;
						}
					}
					else if (((((!agent.dead || agent.resurrect) && !agent.ghost && !agent.inactivePlayer) || agent.teleporting || agent.FellInHole() || agent.KnockedOut()) && !agent.finishedLevel) || agent.suicided)
					{
						everyoneFinished = false;
					}
				}
				yield return new WaitForSeconds(0.1f);
				if (everyoneFinished && atLeastOneFinished)
				{
					canExit = true;
				}
			}
			while (!canExit);
		}
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			Agent agent2 = this.gc.playerAgentList[j];
			agent2.finishedLevel = true;
			agent2.finishedLevelImmediate = true;
			if ((agent2.ghost || agent2.KnockedOut()) && this.gc.ending.endingState == 0)
			{
				this.gc.spawnerMain.SpawnParticleEffect("Spawn", agent2.tr.position, 0f);
				this.gc.audioHandler.Play(agent2, "Spawn");
				this.gc.spawnerMain.SpawnStateIndicator(agent2, "NoAnim");
				if (agent2.localPlayer)
				{
					agent2.movement.Teleport(new Vector3(this.gc.exitPoint.tr.position.x, this.gc.exitPoint.tr.position.y, agent2.tr.position.z));
				}
				agent2.GetComponent<CircleCollider2D>().enabled = false;
				agent2.statusEffects.Disappear();
				if (this.gc.serverPlayer && agent2.danger != null)
				{
					agent2.danger.DestroyLate();
				}
				agent2.stopTime = true;
			}
		}
		if (this.gc.arcadeMode)
		{
			this.gc.mainGUI.statsScreenScript.NextStep();
		}
		else
		{
			base.StartCoroutine(this.gc.playerAgent.mainGUI.ShowStatsScreenDelayed());
			base.StartCoroutine(this.gc.playerAgent2.mainGUI.ShowStatsScreenDelayed());
			base.StartCoroutine(this.gc.playerAgent3.mainGUI.ShowStatsScreenDelayed());
			if (!this.gc.sessionDataBig.threePlayer)
			{
				base.StartCoroutine(this.gc.playerAgent4.mainGUI.ShowStatsScreenDelayed());
			}
		}
		yield break;
	}

	public bool checkAllAgentsHaveLeft(Agent myAgent)
	{
		bool flag = true;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent != myAgent && (((!agent.dead || agent.resurrect) && !agent.ghost && !agent.finishedLevel) || agent.teleporting || agent.FellInHole()))
			{
				flag = false;
			}
		}
		return flag;
	}

	public void EmployeesExit(Agent myAgent)
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent != myAgent && agent.employer == myAgent)
			{
				if (myAgent.isPlayer == 0)
				{
					agent.agentInteractions.LetGo(agent, agent.employer);
				}
				else if (agent.canGoBetweenLevels || myAgent.statusEffects.hasTrait("AgentsFollowToNextLevel"))
				{
					agent.wantsToExit = true;
				}
				else
				{
					agent.SayDialogue("CantCome");
					agent.agentInteractions.LetGo(agent, agent.employer);
				}
			}
		}
	}

	private IEnumerator SwitchCamera(Agent myAgent)
	{
		myAgent.finishedLevelImmediate = true;
		yield return new WaitForSeconds(1f);
		myAgent.finishedLevel = true;
		this.gc.finishedLevelPlayer = myAgent;
		if (!this.gc.multiplayerMode)
		{
			bool flag = false;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent != myAgent && !flag)
				{
					this.gc.cameraScript.playerAgent = agent;
					flag = true;
				}
			}
		}
		else
		{
			this.SwitchCameraMult(myAgent);
		}
		yield break;
	}

	private IEnumerator SwitchCameraFourPlayer(Agent myAgent)
	{
		myAgent.finishedLevelImmediate = true;
		yield return new WaitForSeconds(1f);
		myAgent.finishedLevel = true;
		Agent agent = myAgent.mainGUI.arcadeGUIScript.CanGiveCamera();
		if (agent != null)
		{
			this.gc.cameraScript.playerAgent = agent;
		}
		yield break;
	}

	public void SwitchCameraMult(Agent myAgent)
	{
		bool flag = false;
		if (!this.checkAllAgentsHaveLeft(myAgent))
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (!agent.finishedLevel && (!agent.dead || agent.resurrect) && !agent.ghost)
				{
					this.gc.cameraScript.playerAgent = agent;
					myAgent.objectMult.SwitchCameraAtExit();
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			this.gc.cameraScript.playerAgent = this.gc.playerAgent;
		}
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CmdSwitchCameraForNetworkVisibility(this.gc.cameraScript.playerAgent.playerColor);
		}
	}

	private IEnumerator ExitTutorialDelayed()
	{
		this.gc.unlocks.DoUnlock("CompleteTutorial", "Extra");
		yield return new WaitForSeconds(1f);
		this.gc.sessionDataBig.justFinishedTutorial = true;
		if (!this.gc.playerAgent.gc.sessionDataBig.finishedTutorial)
		{
			this.gc.playerAgent.gc.sessionDataBig.finishedTutorial = true;
			this.gc.unlocks.SaveUnlockData(true);
		}
		this.gc.playerAgent.gc.loadLevel.RestartGame(0);
		yield break;
	}
}
