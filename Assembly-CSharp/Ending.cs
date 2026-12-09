using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Ending : MonoBehaviour
{
	private GameController gc;

	public string tutorialPart;

	public Agent agent;

	public Agent winnerAgent;

	public Agent tutorialAgent;

	public Agent randomCrowdPerson1;

	public Agent randomCrowdPerson2;

	public Agent randomCrowdPerson3;

	public float timeCheck;

	public int tutorialPeopleKilled;

	public bool noTeleport;

	public int endingState;

	public bool readyForDancing;

	public bool endingMusic;

	public bool startedEndingMusic;

	public bool badEnding;

	public List<Agent> crowdAgents = new List<Agent>();

	public List<Agent> crowdAgentsListening = new List<Agent>();

	public Coroutine endingCoroutine;

	public Coroutine endingCoroutine2;

	public Coroutine setDancingCoroutine;

	public Coroutine dialogueBoxCoroutine;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	private void Start()
	{
		base.StartCoroutine(this.WaitForPlayerAgent());
	}

	private IEnumerator WaitForPlayerAgent()
	{
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		while (this.gc.playerAgent.name == "TempPlayerAgent")
		{
			yield return null;
		}
		this.agent = this.gc.playerAgent;
		yield break;
	}

	public void SetDialogueBox(string boxType)
	{
		if (boxType == "Small")
		{
			this.gc.dialogueBox = this.gc.mainGUI.transform.Find("DialogueBox2").GetComponent<DialogueBox>();
			this.gc.mainGUI.dialogueBox = this.gc.dialogueBox.gameObject;
			this.gc.mainGUI.dialogueBoxScript = this.gc.dialogueBox.GetComponent<DialogueBox>();
			return;
		}
		this.gc.dialogueBox = this.gc.mainGUI.transform.Find("DialogueBox").GetComponent<DialogueBox>();
		this.gc.mainGUI.dialogueBox = this.gc.dialogueBox.gameObject;
		this.gc.mainGUI.dialogueBoxScript = this.gc.dialogueBox.GetComponent<DialogueBox>();
	}

	public void StartCinematicsClient(Agent myWinnerAgent)
	{
		Debug.Log("StartCinematicsClient " + ((myWinnerAgent != null) ? myWinnerAgent.ToString() : null) + " - " + myWinnerAgent.agentName);
		this.gc.playerAgent.stopTime = true;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].interactingAgent != null)
			{
				Agent interactingAgent = this.gc.objectRealList[i].interactingAgent;
				if (interactingAgent.localPlayer)
				{
					this.gc.objectRealList[i].StopInteraction();
					interactingAgent.mainGUI.invInterface.justPressedInteract = false;
				}
			}
		}
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			Agent agent = this.gc.playerAgentList[j];
			if (agent.localPlayer)
			{
				agent.mainGUI.HideEverything();
				agent.mainGUI.invInterface.HideTarget();
				agent.worldSpaceGUI.HideEverything();
				agent.mainGUI.invInterface.HideDraggedItem();
			}
		}
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		this.gc.cinematics.canSkip = false;
		this.gc.cinematics.StartCinematic();
		this.gc.cinematics.currentCinematic = "Ending";
		this.gc.cinematics.HideInterface();
		for (int k = 0; k < this.gc.playerAgentList.Count; k++)
		{
			if (this.gc.playerAgentList[k].localPlayer)
			{
				this.gc.playerAgentList[k].inventory.buffDisplay.RemoveSpecialAbility();
				this.gc.playerAgentList[k].inventory.buffDisplay.RemoveArmor("Armor");
				this.gc.playerAgentList[k].inventory.buffDisplay.RemoveArmor("ArmorHead");
			}
		}
		this.gc.cinematics.cameraFocus = myWinnerAgent.transform;
		Debug.Log("StartCinematicsClient2 " + ((myWinnerAgent != null) ? myWinnerAgent.ToString() : null) + " - " + myWinnerAgent.agentName);
	}

	public void StartCinematics(Agent myWinnerAgent)
	{
		Debug.Log("StartCinematics " + ((myWinnerAgent != null) ? myWinnerAgent.ToString() : null) + " - " + myWinnerAgent.agentName);
		this.gc.playerAgent.stopTime = true;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.playerAgent2.stopTime = true;
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.stopTime = true;
				this.gc.playerAgent4.stopTime = true;
			}
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent.localPlayer)
			{
				agent.mainGUI.HideEverything();
				agent.mainGUI.invInterface.HideTarget();
				agent.worldSpaceGUI.HideEverything();
				agent.mainGUI.invInterface.HideDraggedItem();
			}
		}
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			this.gc.audioHandler.StopSoundsOnDeath(this.gc.objectRealList[j]);
		}
		if (!this.gc.consoleVersion)
		{
			this.gc.saveGame.Invalidate(this.gc.multiplayerMode);
		}
		if (this.gc.serverPlayer && this.gc.multiplayerMode)
		{
			for (int k = 0; k < this.gc.networkManagerB.currentCharacter.Count; k++)
			{
				this.gc.networkManagerB.currentCharacter[k] = this.gc.networkManagerB.nextCharacter[k];
			}
		}
		this.endingCoroutine = base.StartCoroutine(this.EndingCinematicStart(myWinnerAgent));
		this.endingCoroutine2 = base.StartCoroutine(this.EndingCinematic(myWinnerAgent));
	}

	public IEnumerator EndingCinematicStart(Agent myWinnerAgent)
	{
		Debug.Log("EndingCinematicStart " + ((myWinnerAgent != null) ? myWinnerAgent.ToString() : null) + " - " + myWinnerAgent.agentName);
		if (!this.gc.loadComplete)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if (this.gc.musicOn)
		{
			this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["SpeechMain"];
			this.gc.audioHandler.MusicPlay();
		}
		this.winnerAgent = myWinnerAgent;
		base.StartCoroutine(this.CheckForWinnerAgentNull());
		this.endingState = 1;
		this.readyForDancing = false;
		this.endingMusic = false;
		this.startedEndingMusic = false;
		this.crowdAgents.Clear();
		this.crowdAgentsListening.Clear();
		this.setDancingCoroutine = null;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].localPlayer)
			{
				this.gc.playerAgentList[i].statusEffects.RemoveAllStatusEffects(false);
				this.gc.playerAgentList[i].statusEffects.ExitBox(false);
			}
		}
		int j = 0;
		while (j < this.gc.agentList.Count)
		{
			Agent agent = this.gc.agentList[j];
			if (agent.isMayor)
			{
				if (agent.slaveOwners.Count > 0 && !agent.dead)
				{
					this.SetMayorTurnover("Enslaved");
					break;
				}
				break;
			}
			else
			{
				j++;
			}
		}
		for (int k = 0; k < this.gc.agentList.Count; k++)
		{
			Agent agent2 = this.gc.agentList[k];
			try
			{
				if (agent2.oma.bodyGuarded && agent2.nonQuestObjectMarker != null)
				{
					agent2.nonQuestObjectMarker.DestroyMe();
				}
			}
			catch
			{
			}
		}
		if (this.gc.serverPlayer)
		{
			if (this.gc.multiplayerMode)
			{
				for (int l = 0; l < this.gc.playerAgentList.Count; l++)
				{
					if (this.gc.playerAgentList[l] != this.winnerAgent)
					{
						this.gc.playerAgentList[l].objectMultAgent.netAgent = this.winnerAgent;
					}
				}
			}
			for (int m = 0; m < this.gc.objectRealList.Count; m++)
			{
				ObjectReal objectReal = this.gc.objectRealList[m];
				if (objectReal.objectName == "SecurityCam" || objectReal.objectName == "LaserEmitter" || objectReal.objectName == "FireSpewer")
				{
					if (!objectReal.destroyed && objectReal.functional)
					{
						objectReal.MakeNonFunctional(null);
					}
				}
				else if (objectReal.objectName == "FireHydrant" && !objectReal.destroyed)
				{
					((FireHydrant)objectReal).MakeNonFunctional(null);
				}
			}
			while (this.gc.firesList.Count > 0)
			{
				Fire fire = this.gc.firesList[0];
				try
				{
					fire.DestroyMe();
				}
				catch
				{
				}
				this.gc.firesList.Remove(fire);
			}
			for (int n = 0; n < this.gc.itemList.Count; n++)
			{
				Item item = this.gc.itemList[n];
				if (item.stateIndicator != null)
				{
					item.stateIndicator.StateIndicatorOff();
				}
				item.StopItemAudio();
				item.objectSprite.flashingRepeatedly = false;
				item.objectSprite.dangerous = false;
			}
		}
		for (int num = 0; num < this.gc.agentList.Count; num++)
		{
			if (this.gc.agentList[num].interactingAgent != null)
			{
				Agent interactingAgent = this.gc.agentList[num].interactingAgent;
				if (interactingAgent.localPlayer)
				{
					this.gc.agentList[num].StopInteraction();
					interactingAgent.mainGUI.invInterface.justPressedInteract = false;
				}
			}
			this.gc.agentList[num].oma.mindControlled = false;
			if (this.gc.agentList[num].dizzy)
			{
				this.gc.agentList[num].statusEffects.RemoveStatusEffect("Dizzy");
			}
			if (this.gc.agentList[num].frozen)
			{
				this.gc.agentList[num].statusEffects.RemoveStatusEffect("Frozen");
			}
		}
		for (int num2 = 0; num2 < this.gc.objectRealList.Count; num2++)
		{
			if (this.gc.objectRealList[num2].interactingAgent != null)
			{
				Agent interactingAgent2 = this.gc.objectRealList[num2].interactingAgent;
				if (interactingAgent2.localPlayer)
				{
					this.gc.objectRealList[num2].StopInteraction();
					interactingAgent2.mainGUI.invInterface.justPressedInteract = false;
				}
			}
		}
		while (this.gc.bulletList.Count > 0)
		{
			Bullet bullet = this.gc.bulletList[0];
			try
			{
				bullet.DestroyMe();
			}
			catch
			{
			}
			this.gc.bulletList.Remove(bullet);
		}
		this.gc.cameraScript.playerAgent = this.winnerAgent;
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		this.gc.cinematics.canSkip = false;
		this.gc.cinematics.StartCinematic();
		this.gc.cinematics.currentCinematic = "Ending";
		this.gc.cinematics.HideInterface();
		for (int num3 = 0; num3 < this.gc.playerAgentList.Count; num3++)
		{
			if (this.gc.playerAgentList[num3].localPlayer)
			{
				this.gc.playerAgentList[num3].inventory.buffDisplay.RemoveSpecialAbility();
				this.gc.playerAgentList[num3].inventory.buffDisplay.RemoveArmor("Armor");
				this.gc.playerAgentList[num3].inventory.buffDisplay.RemoveArmor("ArmorHead");
			}
		}
		Debug.Log("EndingCinematicStart 2 " + ((myWinnerAgent != null) ? myWinnerAgent.ToString() : null) + " - " + myWinnerAgent.agentName);
		yield break;
	}

	public IEnumerator EndingCinematic(Agent myWinnerAgent)
	{
		Debug.Log("EndingCinematic " + ((myWinnerAgent != null) ? myWinnerAgent.ToString() : null) + " - " + myWinnerAgent.agentName);
		this.gc.cinematics.cameraFocus = myWinnerAgent.transform;
		if (!this.gc.loadComplete)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		this.gc.exitPoint.DoExitUnlocks();
		if (!this.gc.multiplayerMode)
		{
			yield return null;
			while (this.gc.mainGUI.questNotification.messageOnScreen)
			{
				yield return null;
			}
		}
		this.winnerAgent = myWinnerAgent;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.winnerAgent.objectMult.CallRpcStartEndingCinematic();
		}
		Podium podium = null;
		Vector3 myPodiumPos = Vector3.zero;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "Podium")
			{
				podium = (Podium)this.gc.objectRealList[i];
				myPodiumPos = podium.tr.position;
				break;
			}
		}
		if (this.winnerAgent.localPlayer)
		{
			this.winnerAgent.tr.position = new Vector3(myPodiumPos.x, myPodiumPos.y + 0.32f, this.winnerAgent.tr.position.z);
		}
		this.gc.cinematics.cameraFocus = podium.cameraFocus;
		if (this.gc.serverPlayer && this.winnerAgent.agentName == "Bouncer")
		{
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if (agent.agentName == "Musician" && agent.employer == this.winnerAgent)
				{
					bool flag = false;
					if (agent.dead)
					{
						agent.statusEffects.Resurrect(false);
						flag = true;
					}
					if (Vector2.Distance(agent.tr.position, this.winnerAgent.tr.position) > 14f)
					{
						agent.SpawnParticleEffect("Spawn", agent.tr.position);
						agent.tr.position = new Vector3(this.winnerAgent.tr.position.x + 1.28f, this.winnerAgent.tr.position.y - 4f, agent.tr.position.z);
						agent.SpawnParticleEffect("Spawn", agent.tr.position);
						this.gc.audioHandler.Play(agent, "SpawnOnClients");
						flag = true;
					}
					if (flag)
					{
						agent.brainUpdate.activeNextUpdate = true;
						agent.SetBrainActive(true);
						agent.AgentOnCamera();
						agent.AgentLateUpdate();
					}
				}
			}
		}
		yield return null;
		if (this.winnerAgent.localPlayer)
		{
			this.winnerAgent.movement.RotateToPosition(myPodiumPos);
		}
		float westPos = myPodiumPos.x - 2f;
		float eastPos = myPodiumPos.x + 2f;
		float northPos = myPodiumPos.y - 1f;
		float southPos = myPodiumPos.y - 5f;
		for (int k = 0; k < this.gc.agentList.Count; k++)
		{
			this.gc.agentList[k].movement.PathStop();
			this.gc.agentList[k].gang = 0;
		}
		yield return new WaitForSeconds(0.2f);
		if (this.gc.serverPlayer)
		{
			this.FindCrowdAgents(20f, westPos, eastPos, northPos, southPos);
			if (this.crowdAgents.Count < 3)
			{
				this.FindCrowdAgents(30f, westPos, eastPos, northPos, southPos);
			}
			if (this.crowdAgents.Count < 3)
			{
				this.FindCrowdAgents(40f, westPos, eastPos, northPos, southPos);
			}
			if (this.crowdAgents.Count < 3)
			{
				this.crowdAgents.Clear();
			}
			else
			{
				for (int l = 0; l < this.crowdAgents.Count; l++)
				{
					Agent agent2 = this.crowdAgents[l];
					Vector2 vector = new Vector2(global::UnityEngine.Random.Range(westPos, eastPos), global::UnityEngine.Random.Range(southPos, northPos));
					agent2.SetFinalDestPosition(vector);
					agent2.podiumPos = vector;
					agent2.SetFinalDestObject(null);
					agent2.pathing = 1;
					agent2.SetTraversable("AttackFlee");
					agent2.dontWalkGang = false;
					agent2.StartCoroutine(this.WalkToPodium(agent2));
					agent2.oma.endingCrowdAgent = 1;
				}
			}
		}
		else if (this.gc.playerAgent != this.winnerAgent)
		{
			Vector2 vector2 = new Vector2(global::UnityEngine.Random.Range(westPos, eastPos), global::UnityEngine.Random.Range(southPos, northPos));
			this.gc.playerAgent.tr.position = vector2;
			this.gc.playerAgent.movement.RotateToObject(this.winnerAgent.gameObject);
		}
		this.setDancingCoroutine = base.StartCoroutine(this.SetDancingWhenPossible());
		this.winnerAgent.SayDialogue(false, "Ahem");
		float timeWaiting = 0f;
		float timeLimitWaiting = 25f;
		if (this.gc.serverPlayer)
		{
			if (this.crowdAgents.Count != 0)
			{
				while (this.crowdAgentsListening.Count < 3)
				{
					if (timeWaiting >= timeLimitWaiting)
					{
						break;
					}
					timeWaiting += Time.deltaTime;
					yield return null;
				}
			}
			else
			{
				yield return new WaitForSeconds(3f);
			}
		}
		else
		{
			yield return new WaitForSeconds(3f);
			for (int m = 0; m < this.gc.agentList.Count; m++)
			{
				if (this.gc.agentList[m].oma.endingCrowdAgent > 0)
				{
					this.crowdAgents.Add(this.gc.agentList[m]);
				}
			}
			if (this.crowdAgents.Count != 0)
			{
				while (this.crowdAgentsListening.Count < 3 && timeWaiting < timeLimitWaiting)
				{
					this.crowdAgentsListening.Clear();
					for (int n = 0; n < this.gc.agentList.Count; n++)
					{
						if (this.gc.agentList[n].oma.endingCrowdAgent == 2)
						{
							this.crowdAgentsListening.Add(this.gc.agentList[n]);
						}
					}
					timeWaiting += Time.deltaTime;
					yield return null;
				}
			}
		}
		float dialogTime = 4.5f;
		float dialogTime2 = 5.5f;
		yield return new WaitForSeconds(2f);
		Debug.Log(string.Concat(new string[]
		{
			"EndingCinematic 2 ",
			(myWinnerAgent != null) ? myWinnerAgent.ToString() : null,
			" - ",
			myWinnerAgent.agentName,
			" - ",
			this.crowdAgents.Count.ToString(),
			" - ",
			timeWaiting.ToString()
		}));
		if (this.crowdAgents.Count > 0 && timeWaiting < timeLimitWaiting)
		{
			bool changedName = false;
			if (this.winnerAgent.agentName == "Cop2")
			{
				this.winnerAgent.agentName = "Cop";
				changedName = true;
			}
			else if (this.winnerAgent.agentName == "Guard2")
			{
				this.winnerAgent.agentName = "Guard";
				changedName = true;
			}
			else if (this.winnerAgent.agentName == "UpperCruster")
			{
				this.winnerAgent.agentName = "Hobo";
				changedName = true;
			}
			else if (this.winnerAgent.agentName == "MechFilled")
			{
				this.winnerAgent.agentName = "MechPilot";
				changedName = true;
			}
			string agentName = this.winnerAgent.agentName;
			Agent musicianAgent;
			if (agentName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(agentName);
				if (num <= 1470281313U)
				{
					if (num <= 571505763U)
					{
						if (num <= 151230708U)
						{
							if (num <= 99373740U)
							{
								if (num != 91979255U)
								{
									if (num == 99373740U)
									{
										if (agentName == "Alien")
										{
											this.winnerAgent.SayDialogue(false, "Win1");
											yield return new WaitForSeconds(dialogTime2);
											this.FindRandomCrowdPeople(1);
											if (this.randomCrowdPerson1 != null)
											{
												this.randomCrowdPerson1.SayDialogue(false, "AlienCrowdWin1");
											}
											yield return new WaitForSeconds(dialogTime2);
											this.winnerAgent.SayDialogue(false, "Win2");
											yield return new WaitForSeconds(dialogTime2);
											if (this.randomCrowdPerson1 != null)
											{
												this.randomCrowdPerson1.SayDialogue(false, "AlienCrowdWin2");
											}
											yield return new WaitForSeconds(dialogTime2);
											this.winnerAgent.SayDialogue(false, "Win3");
											yield return new WaitForSeconds(dialogTime2);
											if (this.randomCrowdPerson1 != null)
											{
												this.randomCrowdPerson1.SayDialogue(false, "AlienCrowdWin3");
											}
											yield return new WaitForSeconds(dialogTime2);
										}
									}
								}
								else if (agentName == "Gangbanger")
								{
									this.winnerAgent.SayDialogue(false, "Win1");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win2");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win3");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win4");
									yield return new WaitForSeconds(dialogTime2);
								}
							}
							else if (num != 106374267U)
							{
								if (num == 151230708U)
								{
									if (agentName == "Courier")
									{
										this.winnerAgent.SayDialogue(false, "Win1");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win2");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win3");
										yield return new WaitForSeconds(dialogTime2);
										this.FindRandomCrowdPeople(1);
										if (this.randomCrowdPerson1 != null)
										{
											this.randomCrowdPerson1.SayDialogue(false, "CourierCrowdWin1");
										}
										yield return new WaitForSeconds(dialogTime2);
										this.winnerAgent.SayDialogue(false, "Win4");
										yield return new WaitForSeconds(dialogTime2);
									}
								}
							}
							else if (agentName == "Shopkeeper")
							{
								this.winnerAgent.SayDialogue(false, "Win1");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win2");
								yield return new WaitForSeconds(dialogTime2);
								this.FindRandomCrowdPeople(3);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "ShopkeeperCrowdWin1");
								}
								yield return new WaitForSeconds(dialogTime);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "ShopkeeperCrowdWin2");
								}
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win3");
								yield return new WaitForSeconds(dialogTime2);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "ShopkeeperCrowdWin3");
								}
								if (this.randomCrowdPerson2 != null)
								{
									this.randomCrowdPerson2.SayDialogue(false, "ShopkeeperCrowdWin3");
								}
								if (this.randomCrowdPerson3 != null)
								{
									this.randomCrowdPerson3.SayDialogue(false, "ShopkeeperCrowdWin3");
								}
								yield return new WaitForSeconds(dialogTime);
							}
						}
						else if (num <= 346169229U)
						{
							if (num != 210446469U)
							{
								if (num == 346169229U)
								{
									if (agentName == "Vampire")
									{
										this.winnerAgent.SayDialogue(false, "Win1");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win2");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win3");
										yield return new WaitForSeconds(dialogTime);
										this.FindRandomCrowdPeople(3);
										if (this.randomCrowdPerson1 != null)
										{
											this.randomCrowdPerson1.SayDialogue(false, "VampireCrowdWin1");
										}
										yield return new WaitForSeconds(2f);
										if (this.randomCrowdPerson2 != null)
										{
											this.randomCrowdPerson2.SayDialogue(false, "VampireCrowdWin2");
										}
										yield return new WaitForSeconds(2f);
										if (this.randomCrowdPerson3 != null)
										{
											this.randomCrowdPerson3.SayDialogue(false, "VampireCrowdWin3");
										}
										yield return new WaitForSeconds(dialogTime);
									}
								}
							}
							else if (agentName == "Gorilla")
							{
								if (this.winnerAgent.inventory.HasItem("Translator") || !this.winnerAgent.statusEffects.hasTrait("CantSpeakEnglish"))
								{
									this.winnerAgent.SayDialogue(false, "Win1");
									yield return new WaitForSeconds(dialogTime);
									this.FindRandomCrowdPeople(3);
									if (this.randomCrowdPerson1 != null)
									{
										this.randomCrowdPerson1.SayDialogue(false, "GorillaCrowdWin1");
									}
									yield return new WaitForSeconds(dialogTime2);
									if (!this.winnerAgent.statusEffects.hasTrait("CantSpeakEnglish"))
									{
										this.winnerAgent.SayDialogue(false, "Win8");
									}
									else
									{
										this.winnerAgent.SayDialogue(false, "Win5");
									}
									yield return new WaitForSeconds(dialogTime2);
									if (this.randomCrowdPerson1 != null)
									{
										this.randomCrowdPerson1.SayDialogue(false, "GorillaCrowdWin2");
									}
									yield return new WaitForSeconds(dialogTime2);
									this.winnerAgent.SayDialogue(false, "Win6");
									yield return new WaitForSeconds(dialogTime2);
									if (this.randomCrowdPerson1 != null)
									{
										this.randomCrowdPerson1.SayDialogue(false, "GorillaCrowdWin3");
									}
									yield return new WaitForSeconds(dialogTime2);
									this.winnerAgent.SayDialogue(false, "Win7");
									yield return new WaitForSeconds(dialogTime2);
								}
								else
								{
									this.winnerAgent.SayDialogue(false, "Win1");
									yield return new WaitForSeconds(3f);
									this.FindRandomCrowdPeople(3);
									if (this.randomCrowdPerson1 != null && this.randomCrowdPerson1.agentName != "Gorilla")
									{
										this.randomCrowdPerson1.SayDialogue(false, "QuestionMarks");
									}
									if (this.randomCrowdPerson2 != null && this.randomCrowdPerson2.agentName != "Gorilla")
									{
										this.randomCrowdPerson2.SayDialogue(false, "QuestionMarks");
									}
									if (this.randomCrowdPerson3 != null && this.randomCrowdPerson3.agentName != "Gorilla")
									{
										this.randomCrowdPerson3.SayDialogue(false, "QuestionMarks");
									}
									yield return new WaitForSeconds(3f);
									this.winnerAgent.SayDialogue(false, "Win2");
									yield return new WaitForSeconds(dialogTime2);
									this.winnerAgent.SayDialogue(false, "Win3");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win4");
									yield return new WaitForSeconds(dialogTime2);
								}
							}
						}
						else if (num != 523596165U)
						{
							if (num == 571505763U)
							{
								if (agentName == "Thief")
								{
									this.winnerAgent.SayDialogue(false, "Win1");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win2");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win3");
									yield return new WaitForSeconds(dialogTime2);
								}
							}
						}
						else if (agentName == "Businessman")
						{
							this.winnerAgent.SayDialogue(false, "Win1");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win2");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win3");
							yield return new WaitForSeconds(dialogTime2);
							this.FindRandomCrowdPeople(1);
							if (this.randomCrowdPerson1 != null)
							{
								this.randomCrowdPerson1.SayDialogue(false, "BusinessmanCrowdWin1");
							}
							yield return new WaitForSeconds(dialogTime);
							if (this.randomCrowdPerson1 != null)
							{
								this.randomCrowdPerson1.SayDialogue(false, "BusinessmanCrowdWin2");
							}
							yield return new WaitForSeconds(dialogTime2);
							this.winnerAgent.SayDialogue(false, "Win4");
							yield return new WaitForSeconds(dialogTime2);
						}
					}
					else if (num <= 1166091524U)
					{
						if (num <= 799226801U)
						{
							if (num != 648649119U)
							{
								if (num == 799226801U)
								{
									if (agentName == "Mafia")
									{
										this.winnerAgent.SayDialogue(false, "Win1");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win2");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win3");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win4");
										yield return new WaitForSeconds(dialogTime2);
										this.FindRandomCrowdPeople(3);
										if (this.randomCrowdPerson1 != null)
										{
											this.randomCrowdPerson1.SayDialogue(false, "MafiaCrowdWin1");
										}
										yield return new WaitForSeconds(dialogTime2);
										this.winnerAgent.SayDialogue(false, "Win5");
										yield return new WaitForSeconds(dialogTime2);
									}
								}
							}
							else if (agentName == "Hacker")
							{
								this.winnerAgent.SayDialogue(false, "Win1");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win2");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win3");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win4");
								yield return new WaitForSeconds(7f);
								this.FindRandomCrowdPeople(3);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "HackerCrowdWin1");
								}
								if (this.randomCrowdPerson2 != null)
								{
									this.randomCrowdPerson2.SayDialogue(false, "HackerCrowdWin2");
								}
								if (this.randomCrowdPerson3 != null)
								{
									this.randomCrowdPerson3.SayDialogue(false, "HackerCrowdWin3");
								}
								yield return new WaitForSeconds(dialogTime);
							}
						}
						else if (num != 1126405965U)
						{
							if (num == 1166091524U)
							{
								if (agentName == "Assassin")
								{
									this.winnerAgent.SayDialogue(false, "Win1");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win2");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win3");
									yield return new WaitForSeconds(dialogTime2);
								}
							}
						}
						else if (agentName == "Demolitionist")
						{
							this.winnerAgent.SayDialogue(false, "Win1");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win2");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win3");
							yield return new WaitForSeconds(dialogTime2);
							this.FindRandomCrowdPeople(1);
							if (this.randomCrowdPerson1 != null)
							{
								this.randomCrowdPerson1.SayDialogue(false, "DemolitionistCrowdWin1");
							}
							yield return new WaitForSeconds(dialogTime2);
							this.winnerAgent.SayDialogue(false, "Win4");
							yield return new WaitForSeconds(dialogTime2);
						}
					}
					else if (num <= 1449583599U)
					{
						if (num != 1224854243U)
						{
							if (num == 1449583599U)
							{
								if (agentName == "GangbangerB")
								{
									this.winnerAgent.SayDialogue(false, "Win1");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win2");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win3");
									yield return new WaitForSeconds(dialogTime2);
								}
							}
						}
						else if (agentName == "Hobo")
						{
							this.winnerAgent.SayDialogue(false, "Win1");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win2");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win3");
							yield return new WaitForSeconds(dialogTime);
							yield return new WaitForSeconds(2f);
							this.winnerAgent.SayDialogue(false, "Win4");
							yield return new WaitForSeconds(dialogTime2);
						}
					}
					else if (num != 1462935646U)
					{
						if (num == 1470281313U)
						{
							if (agentName == "ShapeShifter")
							{
								this.winnerAgent.SayDialogue(false, "Win1");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win2");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win3");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win4");
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win5");
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win6");
								yield return new WaitForSeconds(dialogTime2);
							}
						}
					}
					else if (agentName == "RobotPlayer")
					{
						this.winnerAgent.SayDialogue(false, "Win1");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win2");
						yield return new WaitForSeconds(dialogTime2);
						this.FindRandomCrowdPeople(3);
						if (this.randomCrowdPerson1 != null)
						{
							this.randomCrowdPerson1.SayDialogue(false, "RobotPlayerCrowdWin1");
						}
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win3");
						yield return new WaitForSeconds(dialogTime2);
						if (this.randomCrowdPerson1 != null)
						{
							this.randomCrowdPerson1.SayDialogue(false, "RobotPlayerCrowdWin2");
						}
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win4");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win5");
						yield return new WaitForSeconds(dialogTime2);
					}
				}
				else if (num <= 2203525375U)
				{
					if (num <= 1710937162U)
					{
						if (num <= 1628995317U)
						{
							if (num != 1516942752U)
							{
								if (num == 1628995317U)
								{
									if (agentName == "Cop")
									{
										this.winnerAgent.SayDialogue(false, "Win1");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win2");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win3");
										yield return new WaitForSeconds(dialogTime);
										this.winnerAgent.SayDialogue(false, "Win4");
										yield return new WaitForSeconds(dialogTime2);
									}
								}
							}
							else if (agentName == "Athlete")
							{
								this.winnerAgent.SayDialogue(false, "Win1");
								yield return new WaitForSeconds(dialogTime);
								this.FindRandomCrowdPeople(2);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "AthleteCrowdWin1");
								}
								if (this.randomCrowdPerson2 != null)
								{
									this.randomCrowdPerson2.SayDialogue(false, "AthleteCrowdWin2");
								}
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win2");
								yield return new WaitForSeconds(dialogTime);
								this.FindRandomCrowdPeople(2);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "AthleteCrowdWin1");
								}
								if (this.randomCrowdPerson2 != null)
								{
									this.randomCrowdPerson2.SayDialogue(false, "AthleteCrowdWin2");
								}
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win3");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win4");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win5");
								yield return new WaitForSeconds(7f);
								this.FindRandomCrowdPeople(2);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "AthleteCrowdWin1");
								}
								if (this.randomCrowdPerson2 != null)
								{
									this.randomCrowdPerson2.SayDialogue(false, "AthleteCrowdWin2");
								}
								yield return new WaitForSeconds(dialogTime);
							}
						}
						else if (num != 1634587502U)
						{
							if (num == 1710937162U)
							{
								if (agentName == "MechPilot")
								{
									this.winnerAgent.SayDialogue(false, "Win1");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win2");
									yield return new WaitForSeconds(dialogTime2);
									this.FindRandomCrowdPeople(1);
									if (this.randomCrowdPerson1 != null)
									{
										this.randomCrowdPerson1.SayDialogue(false, "MechPilotCrowdWin1");
									}
									yield return new WaitForSeconds(dialogTime2);
									this.winnerAgent.SayDialogue(false, "Win3");
									yield return new WaitForSeconds(dialogTime2);
									this.randomCrowdPerson1.SayDialogue(false, "MechPilotCrowdWin2");
									yield return new WaitForSeconds(dialogTime2);
									this.winnerAgent.SayDialogue(false, "Win4");
									yield return new WaitForSeconds(dialogTime2);
									this.randomCrowdPerson1.SayDialogue(false, "MechPilotCrowdWin3");
									yield return new WaitForSeconds(dialogTime2);
									this.winnerAgent.SayDialogue(false, "Win5");
									yield return new WaitForSeconds(dialogTime2);
								}
							}
						}
						else if (agentName == "Firefighter")
						{
							this.winnerAgent.SayDialogue(false, "Win1");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win2");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win3");
							yield return new WaitForSeconds(dialogTime2);
						}
					}
					else if (num <= 1990038965U)
					{
						if (num != 1714463558U)
						{
							if (num == 1990038965U)
							{
								if (agentName == "Comedian")
								{
									this.winnerAgent.SayDialogue(false, "Win1");
									yield return new WaitForSeconds(dialogTime);
									this.winnerAgent.SayDialogue(false, "Win2");
									yield return new WaitForSeconds(dialogTime2);
									this.FindRandomCrowdPeople(3);
									if (this.randomCrowdPerson1 != null)
									{
										this.randomCrowdPerson1.SayDialogue(false, "ComedianCrowdWin1");
									}
									yield return new WaitForSeconds(dialogTime2);
									this.winnerAgent.SayDialogue(false, "Win3");
									yield return new WaitForSeconds(2f);
									for (int num2 = 0; num2 < this.crowdAgentsListening.Count; num2++)
									{
										this.crowdAgentsListening[num2].SayDialogue(false, "Laugh_" + this.gc.Choose<int>(1, 2, new int[] { 3, 4 }).ToString());
									}
									this.gc.audioHandler.Play(this.winnerAgent, "AgentLaugh");
									yield return new WaitForSeconds(dialogTime);
								}
							}
						}
						else if (agentName == "Slavemaster")
						{
							this.winnerAgent.SayDialogue(false, "Win1");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win2");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win3");
							yield return new WaitForSeconds(dialogTime2);
						}
					}
					else if (num != 2139093395U)
					{
						if (num == 2203525375U)
						{
							if (agentName == "Zombie")
							{
								this.winnerAgent.SayDialogue(false, "Win1");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win2");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win3");
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win4");
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win5");
								yield return new WaitForSeconds(dialogTime2);
								for (int num3 = 0; num3 < this.crowdAgentsListening.Count; num3++)
								{
									if (this.crowdAgentsListening[num3].agentName != "Zombie")
									{
										this.crowdAgentsListening[num3].SayDialogue(false, "ZombieCrowdWin" + this.gc.Choose<int>(1, 2, new int[] { 3 }).ToString());
									}
								}
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win6");
								yield return new WaitForSeconds(dialogTime2);
							}
						}
					}
					else if (agentName == "Cannibal")
					{
						this.winnerAgent.SayDialogue(false, "Win1");
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win2");
						yield return new WaitForSeconds(dialogTime2);
						this.FindRandomCrowdPeople(1);
						if (this.randomCrowdPerson1 != null)
						{
							this.randomCrowdPerson1.SayDialogue(false, "CannibalCrowdWin1");
						}
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win3");
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win4");
						yield return new WaitForSeconds(dialogTime2);
						if (this.randomCrowdPerson1 != null)
						{
							this.randomCrowdPerson1.SayDialogue(false, "CannibalCrowdWin2");
						}
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win5");
						yield return new WaitForSeconds(dialogTime2);
						if (this.randomCrowdPerson1 != null)
						{
							this.randomCrowdPerson1.SayDialogue(false, "CannibalCrowdWin3");
						}
						yield return new WaitForSeconds(dialogTime2);
					}
				}
				else if (num <= 3007604652U)
				{
					if (num <= 2502277006U)
					{
						if (num != 2445658930U)
						{
							if (num == 2502277006U)
							{
								if (!(agentName == "Custom"))
								{
								}
							}
						}
						else if (agentName == "Doctor")
						{
							this.winnerAgent.SayDialogue(false, "Win1");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win2");
							yield return new WaitForSeconds(dialogTime);
							this.winnerAgent.SayDialogue(false, "Win3");
							yield return new WaitForSeconds(dialogTime2);
							this.FindRandomCrowdPeople(3);
							if (this.randomCrowdPerson1 != null)
							{
								this.randomCrowdPerson1.SayDialogue(false, "DoctorCrowdWin1");
							}
							if (this.randomCrowdPerson2 != null)
							{
								this.randomCrowdPerson2.SayDialogue(false, "DoctorCrowdWin2");
							}
							if (this.randomCrowdPerson3 != null)
							{
								this.randomCrowdPerson3.SayDialogue(false, "DoctorCrowdWin3");
							}
							yield return new WaitForSeconds(dialogTime2);
							this.winnerAgent.SayDialogue(false, "Win4");
							yield return new WaitForSeconds(dialogTime2);
							if (this.randomCrowdPerson1 != null)
							{
								this.randomCrowdPerson1.SayDialogue(false, "DoctorCrowdWin4");
							}
							if (this.randomCrowdPerson2 != null)
							{
								this.randomCrowdPerson2.SayDialogue(false, "DoctorCrowdWin5");
							}
							if (this.randomCrowdPerson3 != null)
							{
								this.randomCrowdPerson3.SayDialogue(false, "DoctorCrowdWin6");
							}
							yield return new WaitForSeconds(dialogTime2);
							this.winnerAgent.SayDialogue(false, "Win5");
							yield return new WaitForSeconds(dialogTime2);
						}
					}
					else if (num != 2714643965U)
					{
						if (num == 3007604652U)
						{
							if (agentName == "Bartender")
							{
								this.winnerAgent.SayDialogue(false, "Win1");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win2");
								yield return new WaitForSeconds(3f);
								this.FindRandomCrowdPeople(2);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "BartenderCrowdWin1");
								}
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win3");
								yield return new WaitForSeconds(3f);
								if (this.randomCrowdPerson2 != null)
								{
									this.randomCrowdPerson2.SayDialogue(false, "BartenderCrowdWin2");
								}
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win4");
								yield return new WaitForSeconds(7f);
								this.winnerAgent.SayDialogue(false, "Win5");
								yield return new WaitForSeconds(dialogTime2);
							}
						}
					}
					else if (agentName == "Bouncer")
					{
						this.winnerAgent.SayDialogue(false, "Win1");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win2");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win3");
						yield return new WaitForSeconds(dialogTime2);
						musicianAgent = null;
						for (int num4 = 0; num4 < this.gc.agentList.Count; num4++)
						{
							if (this.gc.agentList[num4].agentName == "Musician" && this.gc.agentList[num4].employer == this.winnerAgent)
							{
								musicianAgent = this.gc.agentList[num4];
							}
						}
						if (musicianAgent == null)
						{
							for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
							{
								if (this.gc.agentList[num5].agentName == "Musician")
								{
									musicianAgent = this.gc.agentList[num5];
								}
							}
						}
						if (musicianAgent != null)
						{
							musicianAgent.SayDialogue(false, "Win1");
						}
						yield return new WaitForSeconds(dialogTime);
						if (musicianAgent != null)
						{
							musicianAgent.SayDialogue(false, "Win2");
						}
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win4");
						yield return new WaitForSeconds(dialogTime2);
					}
				}
				else if (num <= 3447164501U)
				{
					if (num != 3045026972U)
					{
						if (num == 3447164501U)
						{
							if (agentName == "Soldier")
							{
								this.winnerAgent.SayDialogue(false, "Win1");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win2");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win3");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win4");
								yield return new WaitForSeconds(dialogTime2);
							}
						}
					}
					else if (agentName == "Werewolf")
					{
						this.winnerAgent.SayDialogue(false, "Win1");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win2");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win3");
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win4");
						yield return new WaitForSeconds(dialogTime);
						for (int num6 = 0; num6 < this.crowdAgentsListening.Count; num6++)
						{
							this.crowdAgentsListening[num6].SayDialogue(false, "Laugh_" + this.gc.Choose<int>(1, 2, new int[] { 3, 4 }).ToString());
						}
						this.gc.audioHandler.Play(this.winnerAgent, "AgentLaugh");
						yield return new WaitForSeconds(3f);
						this.winnerAgent.SayDialogue(false, "Win5");
						yield return new WaitForSeconds(dialogTime);
					}
				}
				else if (num != 3515770382U)
				{
					if (num != 3705551377U)
					{
						if (num == 3843132479U)
						{
							if (agentName == "Wrestler")
							{
								this.winnerAgent.SayDialogue(false, "Win1");
								yield return new WaitForSeconds(dialogTime);
								this.winnerAgent.SayDialogue(false, "Win2");
								yield return new WaitForSeconds(dialogTime);
								this.FindRandomCrowdPeople(3);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "WrestlerCrowdWin1");
								}
								if (this.randomCrowdPerson2 != null)
								{
									this.randomCrowdPerson2.SayDialogue(false, "WrestlerCrowdWin1");
								}
								if (this.randomCrowdPerson3 != null)
								{
									this.randomCrowdPerson3.SayDialogue(false, "WrestlerCrowdWin1");
								}
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win3");
								yield return new WaitForSeconds(dialogTime);
								this.FindRandomCrowdPeople(3);
								if (this.randomCrowdPerson1 != null)
								{
									this.randomCrowdPerson1.SayDialogue(false, "WrestlerCrowdWin2");
								}
								if (this.randomCrowdPerson2 != null)
								{
									this.randomCrowdPerson2.SayDialogue(false, "WrestlerCrowdWin2");
								}
								if (this.randomCrowdPerson3 != null)
								{
									this.randomCrowdPerson3.SayDialogue(false, "WrestlerCrowdWin2");
								}
								yield return new WaitForSeconds(dialogTime2);
								this.winnerAgent.SayDialogue(false, "Win4");
								yield return new WaitForSeconds(dialogTime2);
							}
						}
					}
					else if (agentName == "Scientist")
					{
						this.winnerAgent.SayDialogue(false, "Win1");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win2");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win3");
						yield return new WaitForSeconds(dialogTime);
						this.winnerAgent.SayDialogue(false, "Win4");
						yield return new WaitForSeconds(dialogTime);
						this.FindRandomCrowdPeople(2);
						if (this.randomCrowdPerson1 != null)
						{
							this.randomCrowdPerson1.SayDialogue(false, "ScientistCrowdWin1");
						}
						if (this.randomCrowdPerson2 != null)
						{
							this.randomCrowdPerson2.SayDialogue(false, "ScientistCrowdWin2");
						}
						yield return new WaitForSeconds(dialogTime2);
						this.winnerAgent.SayDialogue(false, "Win5");
						yield return new WaitForSeconds(dialogTime2);
					}
				}
				else if (agentName == "Guard")
				{
					this.winnerAgent.SayDialogue(false, "Win1");
					yield return new WaitForSeconds(dialogTime);
					this.winnerAgent.SayDialogue(false, "Win2");
					yield return new WaitForSeconds(dialogTime);
					this.winnerAgent.SayDialogue(false, "Win3");
					yield return new WaitForSeconds(dialogTime2);
					this.FindRandomCrowdPeople(1);
					if (this.randomCrowdPerson1 != null)
					{
						this.randomCrowdPerson1.SayDialogue(false, "GuardCrowdWin1");
					}
					yield return new WaitForSeconds(dialogTime2);
					this.winnerAgent.SayDialogue(false, "Win4");
					yield return new WaitForSeconds(dialogTime2);
				}
			}
			musicianAgent = null;
			if (changedName)
			{
				if (this.winnerAgent.agentName == "Cop")
				{
					this.winnerAgent.agentName = "Cop2";
				}
				else if (this.winnerAgent.agentName == "Hobo")
				{
					this.winnerAgent.agentName = "UpperCruster";
				}
			}
		}
		this.SetDialogueBox("Large");
		this.gc.mainGUI.ShowDialogueBox();
		string text = this.winnerAgent.oma.convertIntToMayorTurnover(this.winnerAgent.oma.mayorTurnover);
		if (text != "" && text != null)
		{
			this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Ending" + text, "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		if (this.crowdAgents.Count == 0)
		{
			this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingNoOneNearby1", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		else if (timeWaiting >= timeLimitWaiting)
		{
			this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingNoOneNearby3", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		else if (this.winnerAgent.agentName == "Custom")
		{
			this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialogCustom", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		else
		{
			this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog1", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog3", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog4", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog5", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		if (this.gc.musicOn)
		{
			base.StartCoroutine(this.MusicEnd());
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog6", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog7", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		if (this.crowdAgents.Count == 0 || timeWaiting >= timeLimitWaiting)
		{
			this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingNoOneNearby2", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
			this.gc.mainGUI.HideDialogueBox();
			yield return new WaitForSeconds(1f);
		}
		else
		{
			this.gc.mainGUI.HideDialogueBox();
			if (this.gc.musicOn)
			{
				if (this.endingMusic)
				{
					while (this.endingMusic)
					{
						yield return null;
					}
				}
				else
				{
					yield return new WaitForSeconds(0.5f);
				}
			}
			else
			{
				yield return new WaitForSeconds(0.5f);
			}
			this.readyForDancing = true;
			yield return new WaitForSeconds(4f);
		}
		this.gc.mainGUI.ShowCreditsList();
		this.endingState = 2;
		yield break;
	}

	private IEnumerator CheckForWinnerAgentNull()
	{
		if (this.gc.multiplayerMode)
		{
			while (this.endingState < 2)
			{
				if (this.winnerAgent == null)
				{
					if (this.endingCoroutine != null)
					{
						base.StopCoroutine(this.endingCoroutine);
					}
					if (this.endingCoroutine2 != null)
					{
						base.StopCoroutine(this.endingCoroutine2);
					}
					this.gc.mainGUI.HideDialogueBox();
					Vector3 zero = Vector3.zero;
					for (int i = 0; i < this.gc.objectRealList.Count; i++)
					{
						if (this.gc.objectRealList[i].objectName == "Podium")
						{
							Podium podium = (Podium)this.gc.objectRealList[i];
							break;
						}
					}
					this.gc.cameraScript.playerAgent = this.gc.playerAgent;
					if (!this.startedEndingMusic && this.gc.musicOn)
					{
						base.StartCoroutine(this.MusicEnd());
					}
					if (this.gc.musicOn)
					{
						if (this.endingMusic)
						{
							while (this.endingMusic)
							{
								yield return null;
							}
						}
						else
						{
							yield return new WaitForSeconds(0.5f);
						}
					}
					else
					{
						yield return new WaitForSeconds(0.5f);
					}
					this.readyForDancing = true;
					this.gc.mainGUI.ShowCreditsList();
					break;
				}
				yield return null;
			}
		}
		yield break;
	}

	private IEnumerator MusicDrumTiming()
	{
		do
		{
			yield return new WaitForSeconds(3.933f);
		}
		while (!this.startedEndingMusic);
		yield break;
	}

	private IEnumerator MusicEnd()
	{
		this.startedEndingMusic = true;
		this.endingMusic = true;
		this.gc.musicPlayer.loop = false;
		while (this.gc.musicPlayer.isPlaying)
		{
			yield return null;
		}
		this.gc.audioHandler.MusicStop();
		this.gc.audioHandler.PlayMust(this.winnerAgent, "SpeechEnding");
		this.gc.musicPlayer.loop = false;
		yield return new WaitForSeconds(1.5f);
		this.endingMusic = false;
		while (!this.readyForDancing)
		{
			yield return null;
		}
		this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Credits"];
		this.gc.audioHandler.MusicPlay();
		yield break;
	}

	public void FindCrowdAgents(float myDist, float westPos, float eastPos, float southPos, float northPos)
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent != this.winnerAgent && !agent.dead && !agent.objectAgent && !agent.hologram && agent.prisoner == 0 && !agent.mechEmpty && !agent.slaveOwners.Contains(this.winnerAgent) && (agent.brain.active || (agent.isPlayer != 0 && agent.localPlayer)) && !this.crowdAgents.Contains(agent) && (Vector2.Distance(agent.tr.position, this.winnerAgent.tr.position) < myDist || (agent.isPlayer != 0 && agent.localPlayer)))
			{
				this.crowdAgents.Add(agent);
			}
		}
	}

	public void FindRandomCrowdPeople(int numPeople)
	{
		this.randomCrowdPerson1 = null;
		this.randomCrowdPerson2 = null;
		this.randomCrowdPerson3 = null;
		if (!this.gc.serverPlayer)
		{
			this.crowdAgentsListening.Clear();
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				if (this.gc.agentList[i].oma.endingCrowdAgent == 2)
				{
					this.crowdAgentsListening.Add(this.gc.agentList[i]);
				}
			}
		}
		List<Agent> list = new List<Agent>();
		for (int j = 0; j < this.crowdAgentsListening.Count; j++)
		{
			if (!this.crowdAgentsListening[j].statusEffects.hasTrait("CantSpeakEnglish") && !this.crowdAgentsListening[j].mechEmpty && !this.crowdAgentsListening[j].copBot && !this.crowdAgentsListening[j].hologram)
			{
				list.Add(this.crowdAgentsListening[j]);
			}
		}
		if (list.Count < numPeople)
		{
			list.Clear();
			for (int k = 0; k < this.crowdAgentsListening.Count; k++)
			{
				list.Add(this.crowdAgentsListening[k]);
			}
		}
		int num = 0;
		do
		{
			if (num > 25)
			{
				this.randomCrowdPerson1 = this.crowdAgentsListening[global::UnityEngine.Random.Range(0, this.crowdAgentsListening.Count)];
			}
			else
			{
				this.randomCrowdPerson1 = list[global::UnityEngine.Random.Range(0, list.Count)];
			}
			num++;
		}
		while (this.randomCrowdPerson1 == null && num < 50);
		num = 0;
		if (numPeople > 1)
		{
			do
			{
				if (num > 25)
				{
					this.randomCrowdPerson2 = this.crowdAgentsListening[global::UnityEngine.Random.Range(0, this.crowdAgentsListening.Count)];
				}
				else
				{
					this.randomCrowdPerson2 = list[global::UnityEngine.Random.Range(0, list.Count)];
				}
				if (this.randomCrowdPerson1 == this.randomCrowdPerson2)
				{
					this.randomCrowdPerson2 = null;
				}
				num++;
			}
			while (this.randomCrowdPerson2 == null && num < 50);
		}
		num = 0;
		if (numPeople > 2)
		{
			do
			{
				if (num > 25)
				{
					this.randomCrowdPerson3 = this.crowdAgentsListening[global::UnityEngine.Random.Range(0, this.crowdAgentsListening.Count)];
				}
				else
				{
					this.randomCrowdPerson3 = list[global::UnityEngine.Random.Range(0, list.Count)];
				}
				if (this.randomCrowdPerson1 == this.randomCrowdPerson3 || this.randomCrowdPerson2 == this.randomCrowdPerson3)
				{
					this.randomCrowdPerson3 = null;
				}
				num++;
			}
			while (this.randomCrowdPerson3 == null && num < 50);
		}
	}

	private IEnumerator SetDancingWhenPossible()
	{
		do
		{
			if (this.gc.serverPlayer)
			{
				for (int i = 0; i < this.crowdAgents.Count; i++)
				{
					if (this.readyForDancing)
					{
						if (this.crowdAgents[i].walking && this.crowdAgents[i].dancing)
						{
							this.crowdAgents[i].dancing = false;
						}
						else if (!this.crowdAgents[i].walking && !this.crowdAgents[i].dancing)
						{
							this.crowdAgents[i].dancing = true;
						}
					}
					else if (this.crowdAgents[i].dancing)
					{
						this.crowdAgents[i].dancing = false;
					}
				}
			}
			else
			{
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					if (this.gc.agentList[j].oma.endingCrowdAgent > 0)
					{
						if (this.readyForDancing)
						{
							if (this.gc.agentList[j].walking && this.gc.agentList[j].dancing)
							{
								this.gc.agentList[j].dancing = false;
							}
							else if (!this.gc.agentList[j].walking && !this.gc.agentList[j].dancing)
							{
								this.gc.agentList[j].dancing = true;
							}
						}
						else if (this.gc.agentList[j].dancing)
						{
							this.gc.agentList[j].dancing = false;
						}
					}
				}
			}
			yield return null;
		}
		while (this.gc.loadComplete);
		yield break;
	}

	private IEnumerator WalkToPodium(Agent myWalkingAgent)
	{
		while (!myWalkingAgent.walking)
		{
			myWalkingAgent.SetTraversable("AttackFlee");
			yield return null;
		}
		while (myWalkingAgent.walking)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.5f);
		if (Vector2.Distance(myWalkingAgent.tr.position, myWalkingAgent.podiumPos) > 1f)
		{
			myWalkingAgent.SetFinalDestPosition(myWalkingAgent.podiumPos);
			myWalkingAgent.SetFinalDestObject(null);
			myWalkingAgent.pathing = 1;
		}
		while (Vector2.Distance(myWalkingAgent.tr.position, myWalkingAgent.podiumPos) > 1f)
		{
			yield return null;
		}
		while (myWalkingAgent.walking)
		{
			yield return null;
		}
		int num;
		for (int i = 0; i < 10; i = num + 1)
		{
			myWalkingAgent.movement.RotateToObject(this.winnerAgent.gameObject);
			yield return null;
			num = i;
		}
		this.crowdAgentsListening.Add(myWalkingAgent);
		myWalkingAgent.oma.endingCrowdAgent = 2;
		yield break;
	}

	public void CreditsFinished()
	{
		this.endingState = 3;
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.CallRpcFinishLevelAll();
				return;
			}
		}
		else
		{
			if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				this.gc.exitPoint.FinishLevel(this.gc.playerAgent);
				return;
			}
			if (this.gc.coopMode)
			{
				this.gc.exitPoint.FinishLevel(this.gc.playerAgent);
				this.gc.exitPoint.FinishLevel(this.gc.playerAgent2);
				return;
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.exitPoint.FinishLevel(this.gc.playerAgent);
				this.gc.exitPoint.FinishLevel(this.gc.playerAgent2);
				this.gc.exitPoint.FinishLevel(this.gc.playerAgent3);
				if (!this.gc.sessionDataBig.threePlayer)
				{
					this.gc.exitPoint.FinishLevel(this.gc.playerAgent4);
				}
			}
		}
	}

	public void StartCinematics2(Agent myWinnerAgent)
	{
		this.gc.playerAgent.stopTime = true;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.playerAgent2.stopTime = true;
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.stopTime = true;
				this.gc.playerAgent4.stopTime = true;
			}
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent.localPlayer)
			{
				agent.mainGUI.HideEverything();
				agent.mainGUI.invInterface.HideTarget();
				agent.worldSpaceGUI.HideEverything();
				agent.mainGUI.invInterface.HideDraggedItem();
			}
		}
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			this.gc.audioHandler.StopSoundsOnDeath(this.gc.objectRealList[j]);
		}
		this.badEnding = true;
		if (!this.gc.consoleVersion)
		{
			this.gc.saveGame.Invalidate(this.gc.multiplayerMode);
		}
		if (this.gc.serverPlayer && this.gc.multiplayerMode)
		{
			for (int k = 0; k < this.gc.networkManagerB.currentCharacter.Count; k++)
			{
				this.gc.networkManagerB.currentCharacter[k] = this.gc.networkManagerB.nextCharacter[k];
			}
		}
		this.endingCoroutine = base.StartCoroutine(this.EndingCinematicStart(myWinnerAgent));
		this.endingCoroutine2 = base.StartCoroutine(this.EndingCinematic2(myWinnerAgent));
	}

	public IEnumerator EndingCinematic2(Agent myWinnerAgent)
	{
		this.gc.cinematics.cameraFocus = myWinnerAgent.transform;
		if (!this.gc.loadComplete)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		yield return null;
		this.gc.exitPoint.DoExitUnlocks();
		this.gc.mainGUI.fader2.GetComponent<Image>().color = new Color32(0, 0, 0, byte.MaxValue);
		this.gc.mainGUI.fader2.GetComponent<CanvasGroup>().alpha = 1f;
		this.winnerAgent = myWinnerAgent;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.winnerAgent.objectMult.CallRpcStartEndingCinematic2();
		}
		yield return null;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			this.gc.agentList[i].movement.PathStop();
		}
		this.SetDialogueBox("Large");
		this.gc.mainGUI.ShowDialogueBox();
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("HatGoneEndingDialog1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("HatGoneEndingDialog2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("HatGoneEndingDialog3", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.unlocks.DoUnlock("BadEnding", "Extra");
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("HatGoneEndingDialog4", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		if (this.gc.musicOn)
		{
			base.StartCoroutine(this.MusicEnd());
		}
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("HatGoneEndingDialog5", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		if (this.gc.musicOn)
		{
			if (this.endingMusic)
			{
				while (this.endingMusic)
				{
					yield return null;
				}
			}
			else
			{
				yield return new WaitForSeconds(0.5f);
			}
		}
		else
		{
			yield return new WaitForSeconds(0.5f);
		}
		this.gc.mainGUI.ShowCreditsList();
		this.endingState = 2;
		yield break;
	}

	public void SetMayorTurnover(string myTurnover)
	{
		Debug.Log("TURNOVER: " + myTurnover);
		if (this.gc.multiplayerMode && !this.gc.serverPlayer)
		{
			if (myTurnover == "BoughtHat")
			{
				this.gc.playerAgent.objectMult.CallCmdSetMayorTurnover(myTurnover);
				return;
			}
		}
		else
		{
			string text = myTurnover;
			string text2 = this.gc.playerAgentList[0].oma.convertIntToMayorTurnover(this.gc.playerAgentList[0].oma.mayorTurnover);
			if (myTurnover == "Dead" || myTurnover == "KnockedOut")
			{
				if (text2 == "StoleHat" || text2 == "WonElection" || text2 == "ThreatenedMayor" || text2 == "BoughtHat" || text2 == "Zombified" || text2 == "AskedForHat" || text2 == "PlayedEvidence")
				{
					text = text2;
				}
			}
			else if (myTurnover == "Zombified" && (text2 == "StoleHat" || text2 == "WonElection" || text2 == "ThreatenedMayor" || text2 == "BoughtHat" || text2 == "AskedForHat" || text2 == "PlayedEvidence"))
			{
				text = text2;
			}
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].oma.mayorTurnover = this.gc.playerAgentList[i].oma.convertMayorTurnoverToInt(text);
			}
		}
	}
}
