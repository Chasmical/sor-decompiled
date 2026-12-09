using System;
using System.Collections;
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

	private Vector3 agentInitialPosition;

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
		base.StartCoroutine(this.EndingCinematic(myWinnerAgent));
	}

	public IEnumerator EndingCinematic(Agent myWinnerAgent)
	{
		if (!this.gc.loadComplete)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		this.winnerAgent = myWinnerAgent;
		this.endingState = 1;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.winnerAgent.objectMult.CallRpcStartEndingCinematic();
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
		Podium myPodium = null;
		Vector3 myPodiumPos = Vector3.zero;
		for (int num = 0; num < this.gc.objectRealList.Count; num++)
		{
			if (this.gc.objectRealList[num].objectName == "Podium")
			{
				myPodium = (Podium)this.gc.objectRealList[num];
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
		float westPos = myPodiumPos.x - 1f;
		float eastPos = myPodiumPos.x + 1f;
		float northPos = myPodiumPos.y - 1f;
		float southPos = myPodiumPos.y - 5f;
		if (this.gc.serverPlayer)
		{
			for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
			{
				Agent agent = this.gc.agentList[num2];
				if (agent != this.winnerAgent && !agent.dead && !agent.objectAgent && (agent.brain.active || (agent.isPlayer != 0 && agent.localPlayer)) && (Vector2.Distance(agent.tr.position, this.winnerAgent.tr.position) < 20f || (agent.isPlayer != 0 && agent.localPlayer)))
				{
					Vector2 vector = new Vector2(global::UnityEngine.Random.Range(westPos, eastPos), global::UnityEngine.Random.Range(southPos, northPos));
					agent.SetFinalDestPosition(vector);
					agent.SetFinalDestObject(null);
					agent.pathing = 1;
					base.StartCoroutine(this.WalkToPodium(agent));
				}
			}
		}
		else if (this.gc.playerAgent != this.winnerAgent)
		{
			Vector2 vector2 = new Vector2(global::UnityEngine.Random.Range(westPos, eastPos), global::UnityEngine.Random.Range(southPos, northPos));
			this.gc.playerAgent.tr.position = vector2;
			this.gc.playerAgent.movement.RotateToObject(this.winnerAgent.gameObject);
		}
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("EndingDialog2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowCreditsList();
		this.endingState = 2;
		yield break;
	}

	private IEnumerator WalkToPodium(Agent myWalkingAgent)
	{
		yield return new WaitForSeconds(0.1f);
		while (myWalkingAgent.walking)
		{
			yield return null;
		}
		myWalkingAgent.movement.RotateToObject(this.winnerAgent.gameObject);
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

	public IEnumerator TutorialCinematic1()
	{
		this.gc.versionText2.gameObject.SetActive(false);
		this.gc.SetCursorVisible(false);
		this.gc.hideCursor = true;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (this.gc.agentList[i].agentName == "Bouncer" && this.gc.agentList[i].isPlayer == 0)
			{
				this.beatUpAgent = this.gc.agentList[i];
			}
		}
		InvItem hardHat = new InvItem();
		hardHat.invItemName = "HardHat";
		hardHat.SetupDetails(false);
		hardHat.invItemCount = hardHat.initCount;
		this.beatUpAgent.inventory.AddItem(hardHat);
		InvItem newKey = new InvItem();
		newKey.invItemName = "Key";
		newKey.invItemCount = 1;
		newKey.invInterface = this.gc.mainGUI.invInterface;
		newKey.specificChunk = 0;
		newKey.specificSector = 0;
		newKey.chunks.Add(0);
		newKey.sectors.Add(0);
		newKey.contents.Add("ResistanceBase");
		this.beatUpAgent.inventory.AddItem(newKey);
		this.beatUpAgent.relationships.SetRelHate(this.gc.playerAgent, 5);
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			if (this.gc.agentList[j].agentName == "Shopkeeper" && this.gc.agentList[j].isPlayer == 0)
			{
				this.shopkeeperAgent = this.gc.agentList[j];
			}
		}
		InvItem hackingTool = new InvItem();
		hardHat.invItemName = "HackingTool";
		hardHat.SetupDetails(false);
		hardHat.invItemCount = 1;
		this.shopkeeperAgent.inventory.AddItem(hardHat);
		this.gc.playerAgent.agentHitboxScript.hairType = this.gc.rnd.RandomSelect("ShortStyles", "HairTypes");
		this.gc.sessionData.hairType[1] = this.gc.playerAgent.agentHitboxScript.hairType;
		this.gc.playerAgent.agentHitboxScript.hairColorName = this.gc.rnd.RandomSelect("NormalColorsNoGrey", "HairTypes");
		this.gc.playerAgent.agentHitboxScript.GetColorFromString(this.gc.playerAgent.agentHitboxScript.hairColorName, "Hair");
		this.gc.sessionData.hairColorName[1] = this.gc.playerAgent.agentHitboxScript.hairColorName;
		this.gc.sessionData.hairColor[1] = this.gc.playerAgent.agentHitboxScript.hairColor;
		this.gc.playerAgent.agentHitboxScript.canHaveFacialHair = false;
		this.gc.playerAgent.agentHitboxScript.facialHair.gameObject.SetActive(false);
		this.gc.playerAgent.agentHitboxScript.facialHairWB.gameObject.SetActive(false);
		this.gc.playerAgent.agentHitboxScript.facialHairType = "None";
		this.gc.sessionData.skinColorName[1] = this.gc.playerAgent.agentHitboxScript.skinColorName;
		this.gc.sessionData.skinColor[1] = this.gc.playerAgent.agentHitboxScript.skinColor;
		this.gc.playerAgent.agentHitboxScript.MustRefresh();
		this.gc.playerAgent.agentHitboxScript.UpdateAnim();
		this.tutorialAgent.agentHitboxScript.canHaveFacialHair = true;
		this.tutorialAgent.agentHitboxScript.facialHair.gameObject.SetActive(true);
		this.tutorialAgent.agentHitboxScript.facialHairWB.gameObject.SetActive(true);
		this.tutorialAgent.agentHitboxScript.hairType = "Sidewinder";
		this.tutorialAgent.agentHitboxScript.facialHairType = "Beard";
		this.tutorialAgent.agentHitboxScript.hairColorName = "Orange";
		this.tutorialAgent.agentHitboxScript.facialHairColorName = "Orange";
		this.tutorialAgent.agentHitboxScript.skinColorName = "PaleSkin";
		this.tutorialAgent.agentHitboxScript.GetColorFromString("Orange", "Hair");
		this.tutorialAgent.agentHitboxScript.facialHairColor = this.tutorialAgent.agentHitboxScript.hairColor;
		this.tutorialAgent.agentHitboxScript.GetColorFromString("PaleSkin", "Skin");
		this.tutorialAgent.agentHitboxScript.MustRefresh();
		this.tutorialAgent.agentHitboxScript.UpdateAnim();
		this.tutorialAgent2.agentHitboxScript.canHaveFacialHair = true;
		this.tutorialAgent2.agentHitboxScript.facialHair.gameObject.SetActive(true);
		this.tutorialAgent2.agentHitboxScript.facialHairWB.gameObject.SetActive(true);
		this.tutorialAgent2.agentHitboxScript.hairType = "Curtains";
		this.tutorialAgent2.agentHitboxScript.facialHairType = "MustacheRedneck";
		this.tutorialAgent2.agentHitboxScript.hairColorName = "Brown";
		this.tutorialAgent2.agentHitboxScript.facialHairColorName = "Brown";
		this.tutorialAgent2.agentHitboxScript.skinColorName = "WhiteSkin";
		this.tutorialAgent2.agentHitboxScript.GetColorFromString("Brown", "Hair");
		this.tutorialAgent2.agentHitboxScript.facialHairColor = this.tutorialAgent.agentHitboxScript.hairColor;
		this.tutorialAgent2.agentHitboxScript.GetColorFromString("WhiteSkin", "Skin");
		this.tutorialAgent2.agentHitboxScript.MustRefresh();
		this.tutorialAgent2.agentHitboxScript.UpdateAnim();
		yield return new WaitForSeconds(0.5f);
		this.BlackScreenDialogue();
		yield break;
	}

	private IEnumerator ResistanceLeaderFacePlayer()
	{
		for (;;)
		{
			if (this.tutorialAgent != null && !this.tutorialAgent.walking && !this.tutorialAgent.dead && !this.gc.cinematic)
			{
				this.tutorialAgent.movement.RotateToObject(this.gc.playerAgent);
			}
			yield return new WaitForSeconds(0.1f);
		}
		yield break;
	}

	public void BlackScreenDialogue()
	{
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		this.gc.cinematics.canSkip = false;
		this.gc.cinematics.StartCinematic();
		this.gc.cinematics.currentCinematic = "BlackScreenDialogue";
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		base.StartCoroutine(this.BlackScreenDialogue2());
	}

	public IEnumerator BlackScreenDialogue2()
	{
		this.gc.cinematics.cameraFocus = this.gc.playerAgent.tr;
		Text introText = this.gc.mainGUI.transform.Find("IntroText").GetComponent<Text>();
		introText.gameObject.SetActive(true);
		introText.text = this.gc.nameDB.GetName("TinyBuildPresents", "Interface");
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "Intro_Hit");
		yield return new WaitForSeconds(1.7f);
		introText.text = string.Empty;
		yield return new WaitForSeconds(0.3f);
		introText.text = this.gc.nameDB.GetName("AGameBy", "Interface");
		Text text = introText;
		text.text += "\nMatt Dabrowski";
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "Intro_Hit");
		yield return new WaitForSeconds(1.7f);
		introText.gameObject.SetActive(false);
		yield return new WaitForSeconds(0.3f);
		this.gc.audioHandler.MusicPlay();
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "Intro_Hit");
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.gc.SetCursorVisible(true);
		}
		this.gc.hideCursor = false;
		this.gc.mainGUI.ShowDialogueBox();
		this.gc.dialogueBox.GetComponent<Canvas>().overrideSorting = true;
		this.gc.dialogueBox.GetComponent<Canvas>().sortingOrder = 8;
		this.gc.dialogueBox.SetupInstructionText();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_3", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_4", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_5", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_6", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_7", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_8", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_9", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_10", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(null, this.gc.nameDB.GetName("Intro_11", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.SetCursorVisible(false);
		this.gc.hideCursor = true;
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "Intro_Whoosh");
		yield return new WaitForSeconds(1.1f);
		if (!this.gc.debugMode)
		{
			this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Track_A_Tutorial_Start"];
		}
		this.gc.audioHandler.MusicPlay();
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "Intro_Hit");
		this.gc.mainGUI.transform.Find("AnimatedLogo").gameObject.SetActive(true);
		this.gc.mainGUI.transform.Find("AnimatedLogo").GetComponent<Animator>().Play("AnimatedLogo", 0, 0f);
		yield break;
	}

	public void LogoFinished()
	{
		this.gc.mainGUI.transform.Find("AnimatedLogo").gameObject.SetActive(false);
		base.StartCoroutine(this.LogoFinished2());
	}

	private IEnumerator LogoFinished2()
	{
		yield return new WaitForSeconds(0.5f);
		this.tutorialPart = "LogoFinished";
		this.gc.cinematics.HideInterface();
		this.gc.playerAgent.statusEffects.Disappear();
		yield return new WaitForSeconds(0.2f);
		this.gc.versionText2.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.3f);
		this.FirstDialogue();
		yield break;
	}

	public void FirstDialogue()
	{
		this.gc.cinematics.currentCinematic = "FirstDialogue";
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		this.gc.cinematics.canSkip = false;
		this.gc.cinematics.StartCinematic();
		base.StartCoroutine(this.FirstDialogue2());
		this.tutorialPart = "FirstMove";
	}

	public IEnumerator FirstDialogue2()
	{
		yield return new WaitForSeconds(1f);
		this.gc.playerAgent.SpawnParticleEffect("Spawn", this.gc.playerAgent.tr.position, false);
		this.gc.audioHandler.Play(this.gc.playerAgent, "SpawnOnClients");
		this.gc.playerAgent.statusEffects.Reappear();
		yield return new WaitForSeconds(1f);
		this.tutorialAgent.Networkinteractable = false;
		this.tutorialAgent.SetFinalDestPosition(new Vector2(56.4f, 37.5f));
		this.tutorialAgent.SetFinalDestObject(null);
		this.tutorialAgent.pathing = 1;
		this.gc.playerAgent.pathfindingAI.DoMustChangeDirection();
		this.gc.playerAgent.SetFinalDestPosition(new Vector2(56.4f, 36.2f));
		this.gc.playerAgent.SetFinalDestObject(null);
		this.gc.playerAgent.pathing = 1;
		yield return new WaitForSeconds(0.5f);
		base.StartCoroutine(this.FirstDialogue2AgentWalkAfter());
		while (this.tutorialAgent.walking)
		{
			yield return null;
		}
		this.tutorialAgent.movement.RotateToObject(this.gc.playerAgent.gameObject);
		yield return new WaitForSeconds(0.5f);
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		this.tutorialAgent.movement.RotateToObject(this.gc.playerAgent.gameObject);
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.gc.SetCursorVisible(true);
		}
		this.gc.hideCursor = false;
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_FirstDialogue_1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_FirstDialogue_2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_FirstDialogue_3", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.EndCinematic();
		this.tutorialAgent.StopInteraction();
		yield return new WaitForSeconds(0.5f);
		this.SetDialogueBox("Small");
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_MoveAroundK_1", "Dialogue"),
				" ",
				this.gc.cinematics.upText,
				", ",
				this.gc.cinematics.downText,
				", ",
				this.gc.cinematics.leftText,
				", ",
				this.gc.cinematics.rightText,
				" ! ",
				this.gc.nameDB.GetName("Tut_MoveAround_2", "Dialogue")
			})));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_MoveAroundJ_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_MoveAround_2", "Dialogue")));
		}
		this.agentInitialPosition = this.gc.playerAgent.tr.position;
		yield break;
	}

	private IEnumerator FirstDialogue2AgentWalkAfter()
	{
		while (this.gc.playerAgent.walking)
		{
			yield return null;
		}
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		yield break;
	}

	public void FirstMove()
	{
		if (this.tutorialPart == "FirstMove")
		{
			base.StartCoroutine(this.TutorialFirstMove());
		}
	}

	public IEnumerator TutorialFirstMove()
	{
		this.tutorialPart = "InteractDoor";
		yield return null;
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_InteractDoor", "Dialogue") + " " + this.gc.cinematics.interactText));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_InteractDoor", "Dialogue") + " " + this.gc.cinematics.interactText));
		}
		this.tutorialPart = "InteractDoor";
		yield break;
	}

	public void StartCurrentPart()
	{
		string text = this.tutorialPart;
		if (text != null)
		{
			if (!(text == "FirstMove"))
			{
				if (text == "InteractDoor")
				{
					base.StartCoroutine(this.TutorialFirstMove());
				}
			}
			else
			{
				base.StartCoroutine(this.TutorialCinematic1());
			}
		}
	}

	private void Update()
	{
		if (this.agent == null)
		{
			return;
		}
		if (this.gc.levelType == "Tutorial")
		{
			string text = this.tutorialPart;
			if (text != null)
			{
				if (text == "FirstMove")
				{
					if (Vector2.Distance(this.agent.tr.position, this.agentInitialPosition) > 2.56f && this.agentInitialPosition != Vector3.zero)
					{
						this.FirstMove();
					}
				}
			}
		}
	}
}
