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

	public Agent beatUpAgent;

	public Agent shopkeeperAgent;

	public Agent tutorialAgent2;

	public float timeCheck;

	public int tutorialPeopleKilled;

	public bool noTeleport;

	public int endingState;

	public bool readyForDancing;

	public List<Agent> crowdAgents = new List<Agent>();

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
		}
		else
		{
			this.gc.dialogueBox = this.gc.mainGUI.transform.Find("DialogueBox").GetComponent<DialogueBox>();
			this.gc.mainGUI.dialogueBox = this.gc.dialogueBox.gameObject;
			this.gc.mainGUI.dialogueBoxScript = this.gc.dialogueBox.GetComponent<DialogueBox>();
		}
	}

	public void StartCinematics(Agent myWinnerAgent)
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
		this.endingCoroutine = base.StartCoroutine(this.EndingCinematicStart(myWinnerAgent));
		this.endingCoroutine2 = base.StartCoroutine(this.EndingCinematic(myWinnerAgent));
	}

	public IEnumerator EndingCinematicStart(Agent myWinnerAgent)
	{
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
		this.endingState = 1;
		this.readyForDancing = false;
		this.crowdAgents.Clear();
		this.setDancingCoroutine = null;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i] != this.winnerAgent)
				{
					this.gc.playerAgentList[i].networkVisibilityPlayer.agent = this.winnerAgent;
				}
			}
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				ObjectReal objectReal = this.gc.objectRealList[j];
				if (objectReal.objectName == "SecurityCam" || objectReal.objectName == "LaserEmitter" || objectReal.objectName == "FireSpewer")
				{
					if (!objectReal.destroyed && objectReal.functional)
					{
						objectReal.MakeNonFunctional(null);
					}
				}
				else if (objectReal.objectName == "FireHydrant" && !objectReal.destroyed)
				{
					FireHydrant fireHydrant = (FireHydrant)objectReal;
					fireHydrant.Networkstate = 0;
				}
			}
			for (int k = 0; k < this.gc.itemList.Count; k++)
			{
				Item item = this.gc.itemList[k];
				if (item.stateIndicator != null)
				{
					item.stateIndicator.StateIndicatorOff();
				}
				item.StopItemAudio();
				item.objectSprite.flashingRepeatedly = false;
				item.objectSprite.dangerous = false;
			}
		}
		for (int l = 0; l < this.gc.agentList.Count; l++)
		{
			if (this.gc.agentList[l].interactingAgent != null)
			{
				Agent interactingAgent = this.gc.agentList[l].interactingAgent;
				if (interactingAgent.localPlayer)
				{
					this.gc.agentList[l].StopInteraction();
					interactingAgent.mainGUI.invInterface.justPressedInteract = false;
				}
			}
		}
		for (int m = 0; m < this.gc.objectRealList.Count; m++)
		{
			if (this.gc.objectRealList[m].interactingAgent != null)
			{
				Agent interactingAgent2 = this.gc.objectRealList[m].interactingAgent;
				if (interactingAgent2.localPlayer)
				{
					this.gc.objectRealList[m].StopInteraction();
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
		for (int n = 0; n < this.gc.playerAgentList.Count; n++)
		{
			if (this.gc.playerAgentList[n].localPlayer)
			{
				this.gc.playerAgentList[n].inventory.buffDisplay.RemoveSpecialAbility();
				this.gc.playerAgentList[n].inventory.buffDisplay.RemoveArmor("Armor");
				this.gc.playerAgentList[n].inventory.buffDisplay.RemoveArmor("ArmorHead");
			}
		}
		yield break;
	}

	public IEnumerator EndingCinematic(Agent myWinnerAgent)
	{
		this.gc.cinematics.cameraFocus = myWinnerAgent.transform;
		if (!this.gc.loadComplete)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		this.winnerAgent = myWinnerAgent;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.winnerAgent.objectMult.CallRpcStartEndingCinematic();
		}
		Podium myPodium = null;
		Vector3 myPodiumPos = Vector3.zero;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "Podium")
			{
				myPodium = (Podium)this.gc.objectRealList[i];
				myPodiumPos = myPodium.tr.position;
				break;
			}
		}
		if (this.winnerAgent.localPlayer)
		{
			this.winnerAgent.tr.position = new Vector3(myPodiumPos.x, myPodiumPos.y + 0.32f, this.winnerAgent.tr.position.z);
		}
		this.gc.cinematics.cameraFocus = myPodium.cameraFocus;
		yield return null;
		if (this.winnerAgent.localPlayer)
		{
			this.winnerAgent.movement.RotateToPosition(myPodiumPos);
		}
		float westPos = myPodiumPos.x - 2f;
		float eastPos = myPodiumPos.x + 2f;
		float northPos = myPodiumPos.y - 1f;
		float southPos = myPodiumPos.y - 5f;
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			this.gc.agentList[j].movement.PathStop();
		}
		yield return new WaitForSeconds(0.2f);
		if (this.gc.serverPlayer)
		{
			for (int k = 0; k < this.gc.agentList.Count; k++)
			{
				Agent agent = this.gc.agentList[k];
				if (agent != this.winnerAgent && !agent.dead && !agent.objectAgent && (agent.brain.active || (agent.isPlayer != 0 && agent.localPlayer)) && (Vector2.Distance(agent.tr.position, this.winnerAgent.tr.position) < 20f || (agent.isPlayer != 0 && agent.localPlayer)))
				{
					Vector2 vector = new Vector2(global::UnityEngine.Random.Range(westPos, eastPos), global::UnityEngine.Random.Range(southPos, northPos));
					agent.SetFinalDestPosition(vector);
					agent.SetFinalDestObject(null);
					agent.pathing = 1;
					this.crowdAgents.Add(agent);
					agent.StartCoroutine(this.WalkToPodium(agent));
					agent.objectMultExtraVars.NetworkdancingEndingAgent = true;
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
		this.winnerAgent.SayDialogue(false, "Dialog1");
		yield return new WaitForSeconds(4f);
		this.winnerAgent.SayDialogue(false, "Dialog2");
		yield return new WaitForSeconds(4f);
		this.winnerAgent.SayDialogue(false, "Dialog3");
		yield return new WaitForSeconds(4f);
		this.gc.mainGUI.ShowDialogueBox();
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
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
		this.gc.mainGUI.HideDialogueBox();
		if (this.gc.musicOn)
		{
			this.gc.musicPlayer.loop = false;
			while (this.gc.musicPlayer.isPlaying)
			{
				yield return null;
			}
			this.gc.audioHandler.MusicStop();
			this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["SpeechEnding"];
			this.gc.audioHandler.MusicPlay();
			this.gc.musicPlayer.loop = false;
			yield return new WaitForSeconds(1.5f);
			this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Credits"];
			this.gc.audioHandler.MusicPlay();
		}
		else
		{
			yield return new WaitForSeconds(0.5f);
		}
		this.readyForDancing = true;
		yield return new WaitForSeconds(4f);
		this.gc.mainGUI.ShowCreditsList();
		this.endingState = 2;
		yield break;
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
							this.crowdAgents[i].Networkdancing = false;
						}
						else if (!this.crowdAgents[i].walking && !this.crowdAgents[i].dancing)
						{
							this.crowdAgents[i].Networkdancing = true;
						}
					}
					else if (this.crowdAgents[i].dancing)
					{
						this.crowdAgents[i].Networkdancing = false;
					}
				}
			}
			else
			{
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					if (this.gc.agentList[j].objectMultExtraVars.dancingEndingAgent)
					{
						if (this.readyForDancing)
						{
							if (this.gc.agentList[j].walking && this.gc.agentList[j].dancing)
							{
								this.gc.agentList[j].Networkdancing = false;
							}
							else if (!this.gc.agentList[j].walking && !this.gc.agentList[j].dancing)
							{
								this.gc.agentList[j].Networkdancing = true;
							}
						}
						else if (this.gc.agentList[j].dancing)
						{
							this.gc.agentList[j].Networkdancing = false;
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
			yield return null;
		}
		while (myWalkingAgent.walking)
		{
			yield return null;
		}
		for (int i = 0; i < 10; i++)
		{
			myWalkingAgent.movement.RotateToObject(this.winnerAgent.gameObject);
		}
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
			}
		}
		else if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			this.gc.exitPoint.FinishLevel(this.gc.playerAgent);
		}
		else if (this.gc.coopMode)
		{
			this.gc.exitPoint.FinishLevel(this.gc.playerAgent);
			this.gc.exitPoint.FinishLevel(this.gc.playerAgent2);
		}
		else if (this.gc.fourPlayerMode)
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
		this.gc.mainGUI.ShowDialogueBox();
		this.dialogueBoxCoroutine = base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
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
		this.gc.mainGUI.HideDialogueBox();
		if (this.gc.musicOn)
		{
			this.gc.musicPlayer.loop = false;
			while (this.gc.musicPlayer.isPlaying)
			{
				yield return null;
			}
			this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["SpeechEnding"];
			this.gc.audioHandler.MusicPlay();
			this.gc.musicPlayer.loop = false;
			yield return new WaitForSeconds(1.5f);
			this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Credits"];
			this.gc.audioHandler.MusicPlay();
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
		Debug.LogError("TURNOVER: " + myTurnover);
		if (this.gc.multiplayerMode && !this.gc.serverPlayer)
		{
			if (myTurnover == "BoughtHat")
			{
				this.gc.playerAgent.objectMult.CallCmdSetMayorTurnover(myTurnover);
			}
		}
		else
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].objectMultExtraVars.NetworkmayorTurnover = myTurnover;
			}
		}
	}
}
