using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
	private GameController gc;

	public string tutorialPart;

	public Agent agent;

	public Agent tutorialAgent;

	public Agent beatUpAgent;

	public Agent shopkeeperAgent;

	public Agent tutorialAgent2;

	public float timeCheck;

	public int tutorialPeopleKilled;

	public bool noTeleport;

	private Vector3 agentInitialPosition;

	private bool firstDoorDestroyed;

	private bool didCombustionCinematic;

	private bool spawnedMoney;

	private bool killedShopkeeper;

	private bool warnedAboutBreaking;

	private bool showedOpenQuestSheetDialogue;

	private bool showedOpenObjectInfoDialogue;

	private bool spawnedWallBypasserInitial;

	private bool didMeetBeatUpAgent;

	private bool gaveBaseballBat;

	private bool gaveTranquilizerGun;

	private bool lostHealthGenerator;

	private bool spawnedBaconCheeseburger;

	private bool didQuickHealth;

	private bool enteringTutorialQuickHealth;

	private bool spawnedRock;

	private bool pickedUpRocks;

	private bool droppedRocks;

	public bool gaveSpecialAbility;

	private bool steppedNearLaser;

	private bool steppedNearLaserAlready;

	private bool tranquilizedResistanceLeaderAlready;

	private bool rockedResistanceLeaderAlready;

	private bool bananaPeeledResistanceLeaderAlready;

	private bool gaveKey;

	private bool didExitTutorialCinematic;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.tutorialPart = "Move";
		this.tutorialPeopleKilled = 0;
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

	public void StartCinematics()
	{
		this.gc.cinematics.currentCinematic = "Tutorial";
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.agentName == "ResistanceLeader")
			{
				if (this.tutorialAgent != null)
				{
					if (this.tutorialAgent.tr.position.x < agent.tr.position.x)
					{
						this.tutorialAgent2 = this.tutorialAgent;
						this.tutorialAgent = agent;
					}
					else
					{
						this.tutorialAgent2 = agent;
					}
				}
				else
				{
					this.tutorialAgent = agent;
				}
			}
		}
		base.StartCoroutine(this.ResistanceLeaderFacePlayer());
		base.StartCoroutine(this.TutorialCinematic1());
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
		InvItem invItem = new InvItem();
		invItem.invItemName = "HardHat";
		invItem.SetupDetails(false);
		invItem.invItemCount = invItem.initCount;
		this.beatUpAgent.inventory.AddItem(invItem);
		InvItem invItem2 = new InvItem();
		invItem2.invItemName = "Key";
		invItem2.invItemCount = 1;
		invItem2.invInterface = this.gc.mainGUI.invInterface;
		invItem2.specificChunk = 0;
		invItem2.specificSector = 0;
		invItem2.chunks.Add(0);
		invItem2.sectors.Add(0);
		invItem2.contents.Add("ResistanceBase");
		this.beatUpAgent.inventory.AddItem(invItem2);
		this.beatUpAgent.relationships.SetRelHate(this.gc.playerAgent, 5);
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			if (this.gc.agentList[j].agentName == "Shopkeeper" && this.gc.agentList[j].isPlayer == 0)
			{
				this.shopkeeperAgent = this.gc.agentList[j];
			}
		}
		new InvItem();
		invItem.invItemName = "HackingTool";
		invItem.SetupDetails(false);
		invItem.invItemCount = 1;
		this.shopkeeperAgent.inventory.AddItem(invItem);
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
		this.gc.minimap.playerMarker.gameObject.SetActive(true);
		this.gc.minimapBig.playerMarker.gameObject.SetActive(true);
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
		introText.text = "";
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
		if (this.gc.levelType == "Tutorial")
		{
			this.gc.mainGUI.transform.Find("AnimatedLogo").gameObject.SetActive(false);
			base.StartCoroutine(this.LogoFinished2());
		}
	}

	private IEnumerator LogoFinished2()
	{
		yield return new WaitForSeconds(0.5f);
		this.tutorialPart = "LogoFinished";
		this.gc.cinematics.HideInterface();
		this.gc.playerAgent.statusEffects.Disappear();
		yield return new WaitForSeconds(0.2f);
		this.gc.SetVersionText();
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
		this.tutorialAgent.interactable = false;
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
		else if (this.gc.switchVersion)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_MoveAroundJ_1_NS", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_MoveAround_2", "Dialogue")));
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

	public void InteractedDoor()
	{
		if (this.tutorialPart == "InteractDoor")
		{
			base.StartCoroutine(this.TutorialInteractDoor());
			return;
		}
		if (this.tutorialPart == "OpenRedDoor")
		{
			this.OpenedRedDoor();
		}
	}

	public void DestroyedDoor()
	{
		if (this.tutorialPart == "InteractDoor" || this.tutorialPart == "OpenDoor" || this.tutorialPart == "RetrieveFromChest" || this.tutorialPart == "OpenRedDoor")
		{
			if (this.tutorialPart == "InteractDoor" || this.tutorialPart == "RetrieveFromChest")
			{
				this.firstDoorDestroyed = true;
				if (this.tutorialPart == "InteractDoor")
				{
					base.StartCoroutine(this.TutorialInteractDoor());
					return;
				}
			}
			else if (this.tutorialPart == "OpenRedDoor")
			{
				this.OpenedRedDoor();
			}
		}
	}

	private IEnumerator DestroyedDoor2()
	{
		if (this.tutorialPart == "InteractDoor")
		{
			this.tutorialPart = "RetrieveFromChest";
		}
		else if (this.tutorialPart == "OpenDoor" || this.tutorialPart == "RetrieveFromChest")
		{
			this.tutorialPart = "PurchaseItem";
		}
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.6f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Knocked down a door!"));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public IEnumerator TutorialInteractDoor()
	{
		this.tutorialPart = "RetrieveFromChest";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (!this.firstDoorDestroyed)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_RetrieveItemA_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_RetrieveItem_2", "Dialogue")));
			}
			else
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_RetrieveItemA_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_RetrieveItem_2", "Dialogue")));
			}
		}
		else if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_RetrieveItemB_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_RetrieveItem_2", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_RetrieveItemB_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_RetrieveItem_2", "Dialogue")));
		}
		this.tutorialPart = "RetrieveFromChest";
		this.tutorialAgent.SetFinalDestPosition(new Vector2(55.5f, 38.6f));
		this.tutorialAgent.SetFinalDestObject(null);
		this.tutorialAgent.pathing = 1;
		yield break;
	}

	public void RetrieveFromChest()
	{
		if (this.tutorialPart == "RetrieveFromChest")
		{
			base.StartCoroutine(this.TutorialRetrieveFromChest());
		}
	}

	public IEnumerator TutorialRetrieveFromChest()
	{
		this.tutorialPart = "OpenDoor";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenDoor", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenDoor", "Dialogue")));
		}
		this.tutorialPart = "OpenDoor";
		this.tutorialAgent.SetFinalDestPosition(new Vector2(55.5f, 40.5f));
		this.tutorialAgent.SetFinalDestObject(null);
		this.tutorialAgent.pathing = 1;
		yield break;
	}

	public void CombustionCinematic()
	{
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		this.gc.cinematics.canSkip = false;
		this.gc.cinematics.StartCinematic();
		this.gc.cinematics.currentCinematic = "Combustion";
		base.StartCoroutine(this.CombustionCinematic2());
		this.gc.cinematics.HideInterface();
	}

	public IEnumerator CombustionCinematic2()
	{
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		this.gc.mainGUI.HideDialogueBox();
		this.tutorialAgent.movement.RotateToAngleTransform(270f);
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		this.tutorialAgent.aboutToCombust = true;
		yield return new WaitForSeconds(0.2f);
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		this.SetDialogueBox("Large");
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		yield return new WaitForSeconds(0.2f);
		this.tutorialAgent.statusEffects.ChangeHealth(-200f);
		this.gc.ScreenShake(0.5f, 40f, this.tutorialAgent.tr.position, null);
		this.tutorialAgent.aboutToCombust = false;
		this.tutorialAgent = this.tutorialAgent2;
		this.tutorialAgent.interactable = false;
		this.tutorialAgent.preventStatusEffects = true;
		this.gc.musicPlayer.Pause();
		this.tutorialAgent.statusEffects.Disappear();
		this.tutorialAgent.tr.position = new Vector3(48.4f, 40.5f, this.tutorialAgent.tr.position.z);
		this.tutorialAgent.movement.RotateToObject(this.gc.playerAgent.gameObject);
		yield return new WaitForSeconds(2.5f);
		this.tutorialAgent.statusEffects.Reappear();
		this.tutorialAgent.SpawnParticleEffect("Spawn", this.tutorialAgent.tr.position, false);
		this.gc.audioHandler.Play(this.tutorialAgent, "SpawnOnClients");
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent);
		yield return new WaitForSeconds(0.5f);
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		this.tutorialAgent.movement.RotateToObject(this.gc.playerAgent.gameObject);
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_3", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		if (this.gc.sessionDataBig.bloodEnabled)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_4B", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_4A", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_5", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_6", "Dialogue")));
		this.gc.playerAgent.SetFinalDestPosition(new Vector2(50f, 40.5f));
		this.gc.playerAgent.SetFinalDestObject(null);
		this.gc.playerAgent.pathing = 1;
		base.StartCoroutine(this.PlayerWalkDuringCombustion());
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "............"));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_7", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.musicPlayer.UnPause();
		this.gc.audioHandler.MusicFadeIn();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_Combustion_8", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.EndCinematic();
		this.tutorialAgent.StopInteraction();
		this.didCombustionCinematic = true;
		base.StartCoroutine(this.TutorialOpenDoor());
		yield break;
	}

	private IEnumerator PlayerWalkDuringCombustion()
	{
		yield return new WaitForSeconds(0.3f);
		while (this.gc.playerAgent.walking)
		{
			yield return null;
		}
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		yield break;
	}

	public void OpenedDoor()
	{
		if (this.tutorialPart == "OpenDoor")
		{
			if (this.didCombustionCinematic)
			{
				base.StartCoroutine(this.TutorialOpenDoor());
				return;
			}
			this.CombustionCinematic();
		}
	}

	public IEnumerator TutorialOpenDoor()
	{
		this.tutorialPart = "PurchaseItem";
		yield return new WaitForSeconds(0.5f);
		this.SetDialogueBox("Small");
		this.gc.mainGUI.ShowDialogueBox();
		if (!this.killedShopkeeper)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
				{
					this.gc.nameDB.GetName("Tut_PurchaseItemA_1", "Dialogue"),
					" ",
					this.gc.nameDB.GetName("HackingTool", "Item"),
					" ",
					this.gc.nameDB.GetName("Tut_PurchaseItemA_2", "Dialogue")
				})));
			}
			else
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
				{
					this.gc.nameDB.GetName("Tut_PurchaseItemA_1", "Dialogue"),
					" ",
					this.gc.nameDB.GetName("HackingTool", "Item"),
					" ",
					this.gc.nameDB.GetName("Tut_PurchaseItemA_2", "Dialogue")
				})));
			}
		}
		else if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_PurchaseItemB_1", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("HackingTool", "Item"),
				" ",
				this.gc.nameDB.GetName("Tut_PurchaseItemB_2", "Dialogue")
			})));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_PurchaseItemB_1", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("HackingTool", "Item"),
				" ",
				this.gc.nameDB.GetName("Tut_PurchaseItemB_2", "Dialogue")
			})));
		}
		if (!this.spawnedMoney)
		{
			yield return new WaitForSeconds(0.2f);
			while (this.gc.dialogueBox.writingText)
			{
				yield return null;
			}
			yield return new WaitForSeconds(0.2f);
			this.SpawnTutorialItem("Money", 50);
			this.spawnedMoney = true;
		}
		this.tutorialPart = "PurchaseItem";
		yield break;
	}

	public IEnumerator TutorialKilledShopkeeper()
	{
		this.killedShopkeeper = true;
		string tempTutorialPart = this.tutorialPart;
		if (this.killedShopkeeper)
		{
			this.KilledShopkeeperCinematic();
		}
		else if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Killed Shopkeeper"));
			if (tempTutorialPart == "PurchaseItem")
			{
				tempTutorialPart = "TargetSomething";
				this.tutorialPart = "TargetSomething";
			}
			yield return new WaitForSeconds(5f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield return new WaitForSeconds(0.1f);
		yield break;
	}

	public void KilledShopkeeperCinematic()
	{
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		this.gc.cinematics.canSkip = false;
		this.gc.cinematics.StartCinematic();
		this.gc.cinematics.currentCinematic = "Combustion";
		base.StartCoroutine(this.KilledShopkeeperCinematic2());
		this.gc.cinematics.HideInterface();
	}

	public IEnumerator KilledShopkeeperCinematic2()
	{
		this.gc.mainGUI.HideDialogueBox();
		yield return new WaitForSeconds(0.2f);
		this.tutorialAgent.movement.RotateToObject(this.gc.playerAgent.gameObject);
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		this.SetDialogueBox("Large");
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_KilledShopkeeper_1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_KilledShopkeeper_2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.EndCinematic();
		this.tutorialAgent.StopInteraction();
		this.didCombustionCinematic = true;
		this.SetDialogueBox("Small");
		this.StartCurrentPart();
		yield break;
	}

	public void BreakOwned()
	{
	}

	public IEnumerator TutorialBreakOwned()
	{
		this.warnedAboutBreaking = true;
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.6f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Broke something!"));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void PurchaseItem()
	{
		if (this.tutorialPart == "PurchaseItem")
		{
			base.StartCoroutine(this.TutorialPurchaseItem());
		}
	}

	public IEnumerator TutorialPurchaseItem()
	{
		this.tutorialPart = "TargetSomething";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_TargetSomething_1", "Dialogue"),
				" ",
				this.gc.cinematics.inventoryText,
				".  ",
				this.gc.nameDB.GetName("Tut_TargetSomethingK_2", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("HackingTool", "Item"),
				" ",
				this.gc.nameDB.GetName("Tut_TargetSomethingK_3", "Dialogue")
			})));
		}
		else if (this.gc.switchVersion)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_TargetSomething_1", "Dialogue"),
				" ",
				this.gc.cinematics.inventoryText,
				".  ",
				this.gc.nameDB.GetName("Tut_TargetSomethingJ_2", "Dialogue"),
				" ",
				this.gc.cinematics.interactText,
				" ",
				this.gc.nameDB.GetName("Tut_TargetSomethingJ_3", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("HackingTool", "Item"),
				".  ",
				this.gc.nameDB.GetName("Tut_TargetSomethingJ_4_NS", "Dialogue"),
				" ",
				this.gc.cinematics.interactText
			})));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_TargetSomething_1", "Dialogue"),
				" ",
				this.gc.cinematics.inventoryText,
				".  ",
				this.gc.nameDB.GetName("Tut_TargetSomethingJ_2", "Dialogue"),
				" ",
				this.gc.cinematics.interactText,
				" ",
				this.gc.nameDB.GetName("Tut_TargetSomethingJ_3", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("HackingTool", "Item"),
				".  ",
				this.gc.nameDB.GetName("Tut_TargetSomethingJ_4", "Dialogue"),
				" ",
				this.gc.cinematics.interactText
			})));
		}
		this.tutorialPart = "TargetSomething";
		yield break;
	}

	public IEnumerator TutorialOpenInventory()
	{
		this.tutorialPart = "TargetSomething";
		yield return new WaitForSeconds(0.15f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Use the computer to unlock the door"));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Use the computer to unlock the door"));
		}
		this.tutorialPart = "TargetSomething";
		yield break;
	}

	public void BlewUpTV()
	{
		base.StartCoroutine(this.TutorialBlewUpTV());
	}

	public IEnumerator TutorialBlewUpTV()
	{
		yield return new WaitForSeconds(0.6f);
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_BlewUpTV", "Dialogue")));
		yield return new WaitForSeconds(2f);
		this.tutorialPart = "OpenQuestSheet";
		if (this.gc.playerAgent.tr.position.x <= 45f)
		{
			this.showedOpenQuestSheetDialogue = false;
		}
		this.StartCurrentPart();
		yield break;
	}

	public void TargetSomething()
	{
		if (this.tutorialPart == "TargetSomething")
		{
			base.StartCoroutine(this.TutorialTargetSomething());
		}
	}

	public IEnumerator TutorialTargetSomething()
	{
		this.tutorialPart = "OpenQuestSheet";
		yield return new WaitForSeconds(0.5f);
		while (this.gc.playerAgent.tr.position.x > 45f)
		{
			yield return null;
		}
		if (!this.showedOpenQuestSheetDialogue)
		{
			this.showedOpenQuestSheetDialogue = true;
			this.gc.mainGUI.ShowDialogueBox();
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenQuestSheet", "Dialogue") + " " + this.gc.cinematics.questSheetText));
			}
			else
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenQuestSheet", "Dialogue") + " " + this.gc.cinematics.questSheetText));
			}
			this.tutorialPart = "OpenQuestSheet";
			if (this.tutorialAgent.tr.position.x != 32.4f)
			{
				this.tutorialAgent.SpawnParticleEffect("Spawn", this.tutorialAgent.tr.position, false);
				this.tutorialAgent.tr.position = new Vector3(32.4f, 53f, this.tutorialAgent.tr.position.z);
				this.tutorialAgent.SpawnParticleEffect("Spawn", this.tutorialAgent.tr.position, false);
				this.gc.audioHandler.Play(this.tutorialAgent, "SpawnOnClients");
			}
		}
		yield break;
	}

	public void OpenedQuestSheet()
	{
		if (this.tutorialPart == "OpenQuestSheet")
		{
			base.StartCoroutine(this.TutorialOpenQuestSheet());
		}
	}

	public IEnumerator TutorialOpenQuestSheet()
	{
		this.tutorialPart = "OpenObjectInfo";
		yield return new WaitForSeconds(0.15f);
		while (this.gc.playerAgent.tr.position.x > 38.5f)
		{
			yield return null;
		}
		if (!this.showedOpenObjectInfoDialogue)
		{
			this.showedOpenObjectInfoDialogue = true;
			this.gc.mainGUI.ShowDialogueBox();
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenObjectInfo", "Dialogue") + " " + this.gc.cinematics.extraInfoText));
			}
			else
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenObjectInfo", "Dialogue") + " " + this.gc.cinematics.extraInfoText));
			}
			this.tutorialPart = "OpenObjectInfo";
		}
		yield break;
	}

	public IEnumerator TutorialOpenObjectInfo()
	{
		this.tutorialPart = "UseItemInToolbar";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_UseItemInToolbar_1", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("WallBypasser", "Item"),
				".  ",
				this.gc.nameDB.GetName("Tut_UseItemInToolbarK_2", "Dialogue")
			})));
		}
		else if (this.gc.xboxVersion)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_UseItemInToolbar_1", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("WallBypasser", "Item"),
				".  ",
				this.gc.nameDB.GetName("Tut_UseItemInToolbarJ_2", "Dialogue")
			})));
		}
		else if (this.gc.ps4Version)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_UseItemInToolbar_1", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("WallBypasser", "Item"),
				".  ",
				this.gc.nameDB.GetName("Tut_UseItemInToolbarJDirectional_3", "Dialogue")
			})));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_UseItemInToolbar_1", "Dialogue"),
				" ",
				this.gc.nameDB.GetName("WallBypasser", "Item"),
				".  ",
				this.gc.nameDB.GetName("Tut_UseItemInToolbarJDirectional_2", "Dialogue")
			})));
		}
		yield return new WaitForSeconds(0.2f);
		while (this.gc.dialogueBox.writingText)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.2f);
		if (!this.spawnedWallBypasserInitial)
		{
			this.spawnedWallBypasserInitial = true;
			this.SpawnTutorialItem("WallBypasser", 1);
		}
		this.tutorialPart = "UseItemInToolbar";
		yield break;
	}

	public void UseItemInToolbar()
	{
		if (this.tutorialPart == "UseItemInToolbar")
		{
			base.StartCoroutine(this.TutorialUseItemInToolbar());
		}
	}

	public IEnumerator TutorialUseItemInToolbar()
	{
		this.tutorialPart = "OpenRedDoor";
		yield return new WaitForSeconds(0.5f);
		if (this.tutorialPart == "OpenRedDoor")
		{
			this.gc.mainGUI.ShowDialogueBox();
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenRedDoor", "Dialogue")));
			}
			else
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenRedDoor", "Dialogue")));
			}
			this.tutorialPart = "OpenRedDoor";
			this.tutorialAgent.SetFinalDestPosition(new Vector2(32.1f, 55.9f));
			this.tutorialAgent.SetFinalDestObject(null);
			this.tutorialAgent.pathing = 1;
		}
		yield break;
	}

	public void OutOfWallBypassers()
	{
		if (this.tutorialPart == "UseItemInToolbar")
		{
			base.StartCoroutine(this.TutorialOutOfWallBypassers());
		}
	}

	public IEnumerator TutorialOutOfWallBypassers()
	{
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.6f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OutOfWallBypassers", "Dialogue")));
			yield return new WaitForSeconds(1f);
			this.SpawnTutorialItem("WallBypasser", 1);
			yield return new WaitForSeconds(1f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void MeetBeatUpAgentCinematic()
	{
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		this.gc.cinematics.canSkip = false;
		this.gc.cinematics.StartCinematic();
		this.gc.cinematics.currentCinematic = "BeatUpAgent";
		base.StartCoroutine(this.MeetBeatUpAgentCinematic2());
		this.gc.cinematics.HideInterface();
		this.tutorialPart = "MeleeTarget";
	}

	public IEnumerator MeetBeatUpAgentCinematic2()
	{
		this.gc.mainGUI.HideDialogueBox();
		yield return new WaitForSeconds(0.2f);
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		this.tutorialAgent.movement.RotateToObject(this.gc.playerAgent.gameObject);
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		this.beatUpAgent.movement.RotateToObject(this.gc.playerAgent.gameObject);
		this.SetDialogueBox("Large");
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.beatUpAgent.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.beatUpAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_3", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.beatUpAgent.tr;
		this.tutorialAgent.movement.RotateToObject(this.beatUpAgent.gameObject);
		this.beatUpAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.beatUpAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_4", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.beatUpAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_5", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_6", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.beatUpAgent.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.beatUpAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_10", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_11", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.beatUpAgent.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.beatUpAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_12", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_13", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_14", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.cinematics.cameraFocus = this.beatUpAgent.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.beatUpAgent, this.gc.nameDB.GetName("Tut_BeatUpAgent_15", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.EndCinematic();
		this.tutorialAgent.StopInteraction();
		this.didMeetBeatUpAgent = true;
		base.StartCoroutine(this.TutorialOpenRedDoor());
		yield break;
	}

	public void OpenedRedDoor()
	{
		if (this.tutorialPart == "OpenRedDoor")
		{
			if (this.didMeetBeatUpAgent)
			{
				base.StartCoroutine(this.TutorialOpenRedDoor());
				return;
			}
			this.MeetBeatUpAgentCinematic();
		}
	}

	public IEnumerator TutorialOpenRedDoor()
	{
		this.tutorialPart = "MeleeTarget";
		yield return new WaitForSeconds(0.5f);
		this.SetDialogueBox("Small");
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_MeleeTargetK", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_MeleeTargetJ", "Dialogue") + " " + this.gc.cinematics.attackText));
		}
		this.tutorialPart = "MeleeTarget";
		yield break;
	}

	public void MeleeTarget(Agent myAgent)
	{
		if (this.tutorialPart == "MeleeTarget" && myAgent.agentName == "Bouncer")
		{
			base.StartCoroutine(this.TutorialMeleeTarget());
			return;
		}
		if (this.tutorialPart == "MeleeTargetWithWeapon" && this.agent.inventory.equippedWeapon.invItemName == "BaseballBat" && myAgent.agentName == "Bouncer")
		{
			base.StartCoroutine(this.TutorialMeleeTargetWithWeapon());
		}
	}

	public IEnumerator TutorialMeleeTarget()
	{
		this.tutorialPart = "MeleeTargetWithWeapon";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_MeleeTargetWithWeapon", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_MeleeTargetWithWeapon", "Dialogue")));
		}
		if (!this.gaveBaseballBat)
		{
			this.gaveBaseballBat = true;
			this.SpawnTutorialItem("BaseballBat", 100);
		}
		this.tutorialPart = "MeleeTargetWithWeapon";
		yield return new WaitForSeconds(0.5f);
		this.beatUpAgent.Say(this.gc.nameDB.GetName("Tut_BeatUpAgentLine_1", "Dialogue"));
		yield break;
	}

	public IEnumerator TutorialMeleeTargetWithWeapon()
	{
		this.tutorialPart = "CycleWeapon";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_CycleWeaponK", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_CycleWeaponJ", "Dialogue"),
				" ",
				this.gc.cinematics.cycleWeapon1Text,
				", ",
				this.gc.cinematics.cycleWeapon2Text
			})));
		}
		if (!this.gaveTranquilizerGun)
		{
			this.gaveTranquilizerGun = true;
			this.SpawnTutorialItem("TranquilizerGun", 10);
		}
		this.tutorialPart = "CycleWeapon";
		this.beatUpAgent.Say(this.gc.nameDB.GetName("Tut_BeatUpAgentLine_2", "Dialogue"));
		this.beatUpAgent.mustFlee = true;
		yield break;
	}

	public void CycleWeapon()
	{
		if (this.tutorialPart == "CycleWeapon" && this.agent.inventory.HasItem("TranquilizerGun"))
		{
			base.StartCoroutine(this.TutorialCycleWeapon());
		}
	}

	public IEnumerator TutorialCycleWeapon()
	{
		this.tutorialPart = "TranquilizeTarget";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_TranquilizeTargetK", "Dialogue")));
		}
		else if (this.gc.switchVersion)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_TranquilizeTargetJ_NS", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_TranquilizeTargetJ", "Dialogue")));
		}
		this.tutorialPart = "TranquilizeTarget";
		yield break;
	}

	public void ShootTarget(Agent myAgent)
	{
		if (this.tutorialPart == "ShootTarget" && myAgent.agentName == "Bouncer")
		{
			base.StartCoroutine(this.TutorialShootTarget());
		}
	}

	public IEnumerator TutorialShootTarget()
	{
		this.tutorialPart = "TranquilizeTarget";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "test"));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "test2"));
		}
		this.SpawnTutorialItem("TranquilizerGun", 10);
		this.tutorialPart = "TranquilizeTarget";
		yield return new WaitForSeconds(0.5f);
		yield break;
	}

	public void TranquilizeTarget(Agent myAgent)
	{
		if (myAgent.agentName == "Bouncer")
		{
			base.StartCoroutine(this.TutorialTranquilizeTarget());
		}
	}

	public IEnumerator TutorialTranquilizeTarget()
	{
		this.tutorialPart = "UseKeyOnDoor";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.beatUpAgent.KnockedOut())
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_UseKeyOnDoorA_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_UseKeyOnDoor_2", "Dialogue")));
			}
			else
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_UseKeyOnDoorA_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_UseKeyOnDoor_2", "Dialogue")));
			}
		}
		else if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_UseKeyOnDoorB_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_UseKeyOnDoor_2", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_UseKeyOnDoorB_1", "Dialogue") + "  " + this.gc.nameDB.GetName("Tut_UseKeyOnDoor_2", "Dialogue")));
		}
		this.tutorialPart = "UseKeyOnDoor";
		this.beatUpAgent.SayDialogue("BeatUpAgentFinished");
		this.tutorialAgent.SetFinalDestPosition(new Vector2(41.7f, 61.6f));
		this.tutorialAgent.SetFinalDestObject(null);
		this.tutorialAgent.pathing = 1;
		yield break;
	}

	public IEnumerator TutorialKilledBouncer()
	{
		string text = this.tutorialPart;
		yield return null;
		this.TranquilizeTarget(this.beatUpAgent);
		yield break;
	}

	public void UseKeyOnDoor()
	{
		if (this.tutorialPart == "UseKeyOnDoor")
		{
			base.StartCoroutine(this.TutorialUseKeyOnDoor());
		}
	}

	public IEnumerator TutorialUseKeyOnDoor()
	{
		this.tutorialPart = "LoseHealth";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_LoseHealth", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_LoseHealth", "Dialogue")));
		}
		this.tutorialPart = "LoseHealth";
		this.tutorialAgent.SetFinalDestPosition(new Vector2(43.4f, 62.9f));
		this.tutorialAgent.SetFinalDestObject(null);
		this.tutorialAgent.pathing = 1;
		yield break;
	}

	public void LoseHealth()
	{
		if (this.tutorialPart == "LoseHealth")
		{
			this.steppedNearLaser = true;
			base.StartCoroutine(this.TutorialLoseHealth());
			return;
		}
		if (this.tutorialPart == "CompleteMission" || this.tutorialPart == "ExitTutorial")
		{
			this.lostHealthGenerator = true;
		}
	}

	public IEnumerator TutorialLoseHealth()
	{
		this.tutorialPart = "QuickHealth";
		yield return new WaitForSeconds(0.5f);
		if (this.steppedNearLaser)
		{
			this.steppedNearLaser = false;
			this.gc.mainGUI.ShowDialogueBox();
			this.gc.audioHandler.Play(this.tutorialAgent, "AgentLaugh");
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_UseQuickHealth", "Dialogue") + " " + this.gc.cinematics.useHealthText));
			}
			else
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_UseQuickHealth", "Dialogue") + " " + this.gc.cinematics.useHealthText));
			}
			this.tutorialPart = "QuickHealth";
			if (!this.spawnedBaconCheeseburger)
			{
				this.spawnedBaconCheeseburger = true;
				yield return new WaitForSeconds(0.2f);
				while (this.gc.dialogueBox.writingText)
				{
					yield return null;
				}
				yield return new WaitForSeconds(0.2f);
				this.SpawnTutorialItem("BaconCheeseburger", 1);
			}
		}
		yield break;
	}

	public void QuickHealth()
	{
		if (!this.didQuickHealth)
		{
			this.steppedNearLaser = true;
			this.didQuickHealth = true;
			this.enteringTutorialQuickHealth = true;
			base.StartCoroutine(this.TutorialQuickHealth());
		}
	}

	public IEnumerator TutorialQuickHealth()
	{
		this.tutorialPart = "ThrowItemAtTarget";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.steppedNearLaser || this.enteringTutorialQuickHealth)
		{
			this.steppedNearLaser = false;
			this.enteringTutorialQuickHealth = false;
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ThrowItemAtTarget", "Dialogue")));
			}
			else
			{
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ThrowItemAtTarget", "Dialogue")));
			}
			if (!this.spawnedRock)
			{
				this.spawnedRock = true;
				yield return new WaitForSeconds(0.2f);
				while (this.gc.dialogueBox.writingText)
				{
					yield return null;
				}
				yield return new WaitForSeconds(0.2f);
				this.SpawnTutorialItem("Rock", 10);
			}
			this.tutorialPart = "ThrowItemAtTarget";
		}
		yield break;
	}

	public IEnumerator TutorialDidntTakeLaserDamage()
	{
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(1f);
		if (this.gc.playerAgent.health >= 70f && tempTutorialPart == this.tutorialPart)
		{
			bool flag = true;
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "Laser")
				{
					Laser laser = (Laser)this.gc.objectRealList[i];
					if (laser.destroyed || laser.destroying)
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				this.gc.mainGUI.ShowDialogueBox();
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_DidntTakeLaserDamage", "Dialogue")));
				if (tempTutorialPart == "LoseHealth")
				{
					tempTutorialPart = "UseSpecialAbility";
					this.tutorialPart = "UseSpecialAbility";
					for (int j = 0; j < this.gc.objectRealList.Count; j++)
					{
						if (this.gc.objectRealList[j].objectName == "Laser")
						{
							Laser laser2 = (Laser)this.gc.objectRealList[j];
							if (!laser2.destroyed)
							{
								laser2.laserEmitter.TripLaser(this.gc.playerAgent, false);
							}
						}
					}
				}
				yield return new WaitForSeconds(4f);
				if (tempTutorialPart == this.tutorialPart)
				{
					this.StartCurrentPart();
				}
			}
		}
		yield break;
	}

	public void ThrowItemAtTarget()
	{
		if (this.tutorialPart == "LoseHealth")
		{
			base.StartCoroutine(this.TutorialDidntTakeLaserDamage());
			return;
		}
		if (this.tutorialPart == "ThrowItemAtTarget")
		{
			base.StartCoroutine(this.TutorialThrowItemAtTarget());
		}
	}

	public IEnumerator TutorialThrowItemAtTarget()
	{
		this.tutorialPart = "UseSpecialAbility";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_UseSpecialAbilityK", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_UseSpecialAbilityJ", "Dialogue") + " " + this.gc.cinematics.specialAbilityText));
		}
		while (this.gc.dialogueBox.writingText)
		{
			yield return null;
		}
		if (!this.gaveSpecialAbility)
		{
			this.gaveSpecialAbility = true;
			this.gc.playerAgent.statusEffects.GiveSpecialAbility("TutorialAbility");
			yield return new WaitForSeconds(0.2f);
			this.gc.playerAgent.inventory.buffDisplay.AddSpecialAbility();
		}
		this.tutorialPart = "UseSpecialAbility";
		yield break;
	}

	public IEnumerator TutorialDroppedRocks()
	{
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(1f);
		if (tempTutorialPart == this.tutorialPart)
		{
			bool flag = true;
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "Laser")
				{
					Laser laser = (Laser)this.gc.objectRealList[i];
					if (laser.destroyed || laser.destroying)
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				this.gc.mainGUI.ShowDialogueBox();
				base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_DroppedRocks", "Dialogue")));
				if (tempTutorialPart == "ThrowItemAtTarget")
				{
					tempTutorialPart = "UseSpecialAbility";
					this.tutorialPart = "UseSpecialAbility";
					for (int j = 0; j < this.gc.objectRealList.Count; j++)
					{
						if (this.gc.objectRealList[j].objectName == "Laser")
						{
							Laser laser2 = (Laser)this.gc.objectRealList[j];
							if (!laser2.destroyed)
							{
								laser2.laserEmitter.TripLaser(this.gc.playerAgent, false);
							}
						}
					}
				}
				yield return new WaitForSeconds(4f);
				if (tempTutorialPart == this.tutorialPart)
				{
					this.StartCurrentPart();
				}
			}
		}
		yield break;
	}

	public void SteppedNearLaser()
	{
		if (this.tutorialPart == "QuickHealth" || this.tutorialPart == "ThrowItemAtTarget")
		{
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
			this.agent.Teleport(new Vector3(47.4f, 61.7f, this.agent.tr.position.z), false, true);
			this.agent.agentCamera.fastLerpTime = 0.3f;
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
			this.gc.audioHandler.Play(this.agent, "Spawn");
			if (!this.steppedNearLaserAlready)
			{
				base.StartCoroutine(this.TutorialSteppedNearLaser());
			}
		}
	}

	public void ItemNearLaser(Item myItem)
	{
		if ((this.tutorialPart == "QuickHealth" || this.tutorialPart == "ThrowItemAtTarget") && !this.pickedUpRocks)
		{
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", myItem.tr.position, 0f);
			myItem.tr.position = new Vector3(47.4f, 61.7f, this.agent.tr.position.z);
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", myItem.tr.position, 0f);
			this.gc.audioHandler.Play(this.agent, "Spawn");
			myItem.rb.velocity = Vector3.zero;
		}
	}

	public IEnumerator TutorialSteppedNearLaser()
	{
		this.steppedNearLaser = true;
		this.steppedNearLaserAlready = true;
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.6f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_SteppedNearLaser", "Dialogue")));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void TranquilizedResistanceLeader(Agent myAgent)
	{
		if (myAgent.agentName == "ResistanceLeader" && !this.tranquilizedResistanceLeaderAlready)
		{
			base.StartCoroutine(this.TutorialTranquilizedResistanceLeader());
		}
	}

	public IEnumerator TutorialTranquilizedResistanceLeader()
	{
		this.tranquilizedResistanceLeaderAlready = true;
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.6f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_TranquilizedResistanceLeader", "Dialogue")));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void RockedResistanceLeader(Agent myAgent)
	{
		if (myAgent.agentName == "ResistanceLeader" && !this.rockedResistanceLeaderAlready)
		{
			base.StartCoroutine(this.TutorialRockedResistanceLeader());
		}
	}

	public IEnumerator TutorialRockedResistanceLeader()
	{
		this.rockedResistanceLeaderAlready = true;
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.2f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_RockedResistanceLeader", "Dialogue")));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void BananaPeeledResistanceLeader(Agent myAgent)
	{
		if (myAgent.agentName == "ResistanceLeader" && !this.bananaPeeledResistanceLeaderAlready)
		{
			base.StartCoroutine(this.TutorialBananaPeeledResistanceLeader());
		}
	}

	public IEnumerator TutorialBananaPeeledResistanceLeader()
	{
		this.bananaPeeledResistanceLeaderAlready = true;
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.2f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_BananaPeeledResistanceLeader", "Dialogue")));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void UsedSpecialAbility()
	{
		if (this.tutorialPart == "UseSpecialAbility")
		{
			base.StartCoroutine(this.TutorialUseSpecialAbility());
		}
	}

	public IEnumerator TutorialUseSpecialAbility()
	{
		this.tutorialPart = "OpenCharacterSheet";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		this.gc.audioHandler.Play(this.tutorialAgent, "AgentLaugh");
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenCharacterSheet", "Dialogue") + " " + this.gc.cinematics.characterSheetText));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_OpenCharacterSheet", "Dialogue") + " " + this.gc.cinematics.characterSheetText));
		}
		this.tutorialPart = "OpenCharacterSheet";
		yield break;
	}

	public IEnumerator TutorialOpenCharacterSheet()
	{
		this.tutorialPart = "Teleport";
		yield return new WaitForSeconds(0.15f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_Teleport_1", "Dialogue"),
				" ",
				this.gc.cinematics.questSheetText,
				".  ",
				this.gc.nameDB.GetName("Tut_TeleportK_2", "Dialogue")
			})));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_Teleport_1", "Dialogue"),
				" ",
				this.gc.cinematics.questSheetText,
				".  ",
				this.gc.nameDB.GetName("Tut_TeleportJ_2", "Dialogue"),
				" ",
				this.gc.cinematics.interactText,
				"."
			})));
		}
		if (!this.gaveKey)
		{
			this.gaveKey = true;
			this.SpawnTutorialItem("Key", 1);
		}
		this.tutorialPart = "Teleport";
		yield break;
	}

	public void CombineItems()
	{
		if (this.tutorialPart == "CombineItems")
		{
			base.StartCoroutine(this.TutorialCombineItems());
		}
	}

	public IEnumerator TutorialCombineItems()
	{
		this.tutorialPart = "OpenQuestSheet";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Open your quest sheet"));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Open your quest sheet"));
		}
		this.tutorialPart = "OpenQuestSheet";
		yield break;
	}

	public void Teleported()
	{
		if (this.tutorialPart == "Teleport")
		{
			base.StartCoroutine(this.TutorialTeleported());
		}
	}

	public IEnumerator TutorialTeleported()
	{
		this.tutorialPart = "QuickTeleport";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_QuickTeleportK_1", "Dialogue"),
				" ",
				this.gc.cinematics.quickTeleportText,
				". ",
				this.gc.nameDB.GetName("Tut_QuickTeleport_2", "Dialogue")
			})));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Tut_QuickTeleportJ_1", "Dialogue"),
				" ",
				this.gc.cinematics.quickTeleportText,
				". ",
				this.gc.nameDB.GetName("Tut_QuickTeleport_2", "Dialogue")
			})));
		}
		this.tutorialPart = "QuickTeleport";
		yield break;
	}

	public void QuickTeleported()
	{
		if (this.tutorialPart == "QuickTeleport")
		{
			base.StartCoroutine(this.TutorialQuickTeleported());
		}
	}

	public IEnumerator TutorialQuickTeleported()
	{
		this.tutorialPart = "CompleteMission";
		yield return new WaitForSeconds(0.5f);
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_CompleteMission", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_CompleteMission", "Dialogue")));
		}
		this.tutorialPart = "CompleteMission";
		this.tutorialAgent.SetFinalDestPosition(new Vector2(43.4f, 70.4f));
		this.tutorialAgent.SetFinalDestObject(null);
		this.tutorialAgent.pathing = 1;
		yield break;
	}

	public void ExitTutorialCinematic()
	{
		this.gc.cinematics.cinematicPlayer = this.gc.playerAgent;
		this.gc.cinematics.canSkip = false;
		this.gc.cinematics.StartCinematic();
		this.gc.cinematics.currentCinematic = "ExitTutorial";
		base.StartCoroutine(this.ExitTutorialCinematic2());
		this.gc.cinematics.HideInterface();
		this.tutorialPart = "ExitTutorial";
	}

	public IEnumerator ExitTutorialCinematic2()
	{
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.cameraFocus = this.tutorialAgent.tr;
		yield return new WaitForSeconds(0.2f);
		this.tutorialAgent.movement.RotateToObject(this.gc.playerAgent.gameObject);
		this.gc.playerAgent.movement.RotateToObject(this.tutorialAgent.gameObject);
		this.SetDialogueBox("Large");
		this.gc.mainGUI.ShowDialogueBox();
		if (this.lostHealthGenerator)
		{
			this.gc.audioHandler.Play(this.tutorialAgent, "AgentLaugh");
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_1A", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_1B", "Dialogue")));
		}
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_1C", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		if (this.tutorialPeopleKilled == 1)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_3A", "Dialogue")));
		}
		if (this.tutorialPeopleKilled == 2)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_3B", "Dialogue")));
		}
		if (this.tutorialPeopleKilled == 3)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_3C", "Dialogue")));
		}
		if (this.tutorialPeopleKilled == 4)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_3D", "Dialogue")));
		}
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		if (this.spawnedBaconCheeseburger)
		{
			this.gc.sessionDataBig.tutorialSeeDoctor = true;
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_4", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.EndCinematic();
		this.tutorialAgent.StopInteraction();
		this.didExitTutorialCinematic = true;
		this.CompleteMission();
		yield break;
	}

	public void CompleteMission()
	{
		if (this.tutorialPart == "CompleteMission" || this.tutorialPart == "ExitTutorial")
		{
			if (this.didExitTutorialCinematic)
			{
				base.StartCoroutine(this.TutorialCompletedMission());
				return;
			}
			this.ExitTutorialCinematic();
		}
	}

	public IEnumerator TutorialCompletedMission()
	{
		this.tutorialPart = "ExitTutorial";
		yield return new WaitForSeconds(0.5f);
		this.SetDialogueBox("Small");
		this.gc.mainGUI.ShowDialogueBox();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_7", "Dialogue")));
		}
		else
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, this.gc.nameDB.GetName("Tut_ExitTutorial_7", "Dialogue")));
		}
		this.tutorialPart = "ExitTutorial";
		yield break;
	}

	public void OpenedInterface(string interfaceType)
	{
		if (this.gc.mainGUI.openedInventory && interfaceType == "Inventory" && this.tutorialPart == "OpenInventory")
		{
			base.StartCoroutine(this.TutorialOpenInventory());
			return;
		}
		if (this.gc.mainGUI.openedCharacterSheet && interfaceType == "CharacterSheet" && this.tutorialPart == "OpenCharacterSheet")
		{
			base.StartCoroutine(this.TutorialOpenCharacterSheet());
			return;
		}
		if (this.gc.mainGUI.openedQuestSheet && interfaceType == "QuestSheet" && this.tutorialPart == "OpenQuestSheet")
		{
			base.StartCoroutine(this.TutorialOpenQuestSheet());
			return;
		}
		if (interfaceType == "ObjectInfo" && this.tutorialPart == "OpenObjectInfo")
		{
			base.StartCoroutine(this.TutorialOpenObjectInfo());
		}
	}

	public void KillAgent(Agent myAgent)
	{
		if (myAgent.isPlayer <= 0 && !(myAgent.agentName == "ResistanceLeader"))
		{
			if (myAgent.agentName == "Shopkeeper")
			{
				base.StartCoroutine(this.TutorialKilledShopkeeper());
				return;
			}
			if (myAgent.agentName == "Bouncer")
			{
				base.StartCoroutine(this.TutorialKilledBouncer());
			}
		}
	}

	public void OutOfMelee()
	{
		if (this.tutorialPart == "MeleeTargetWithWeapon")
		{
			base.StartCoroutine(this.TutorialOutOfMelee());
		}
	}

	public IEnumerator TutorialOutOfMelee()
	{
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.6f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Broke melee!"));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void OutOfBullets()
	{
		if (this.tutorialPart == "ShootTarget")
		{
			base.StartCoroutine(this.TutorialOutOfBullets());
		}
	}

	public IEnumerator TutorialOutOfBullets()
	{
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.6f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Out of bullets!"));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void OutOfMeds()
	{
		if (this.tutorialPart == "QuickHealth")
		{
			base.StartCoroutine(this.TutorialOutOfMeds());
		}
	}

	public IEnumerator TutorialOutOfMeds()
	{
		string tempTutorialPart = this.tutorialPart;
		yield return new WaitForSeconds(0.6f);
		if (tempTutorialPart == this.tutorialPart)
		{
			this.gc.mainGUI.ShowDialogueBox();
			base.StartCoroutine(this.gc.dialogueBox.ShowText(this.tutorialAgent, "Out of meds!"));
			yield return new WaitForSeconds(2f);
			if (tempTutorialPart == this.tutorialPart)
			{
				this.StartCurrentPart();
			}
		}
		yield break;
	}

	public void StartCurrentPart()
	{
		string text = this.tutorialPart;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1738977305U)
			{
				if (num <= 1265762528U)
				{
					if (num <= 870334970U)
					{
						if (num != 242945914U)
						{
							if (num != 266265444U)
							{
								if (num != 870334970U)
								{
									return;
								}
								if (!(text == "MeleeTargetWithWeapon"))
								{
									return;
								}
								base.StartCoroutine(this.TutorialMeleeTarget());
								return;
							}
							else
							{
								if (!(text == "CompleteMission"))
								{
									return;
								}
								base.StartCoroutine(this.TutorialQuickTeleported());
								return;
							}
						}
						else
						{
							if (!(text == "TranquilizeTarget"))
							{
								return;
							}
							base.StartCoroutine(this.TutorialCycleWeapon());
							return;
						}
					}
					else if (num != 910964324U)
					{
						if (num != 1251838166U)
						{
							if (num != 1265762528U)
							{
								return;
							}
							if (!(text == "FirstMove"))
							{
								return;
							}
							base.StartCoroutine(this.TutorialCinematic1());
							return;
						}
						else
						{
							if (!(text == "OpenObjectInfo"))
							{
								return;
							}
							this.showedOpenObjectInfoDialogue = false;
							base.StartCoroutine(this.TutorialOpenQuestSheet());
							return;
						}
					}
					else
					{
						if (!(text == "OpenQuestSheet"))
						{
							return;
						}
						this.showedOpenQuestSheetDialogue = false;
						base.StartCoroutine(this.TutorialTargetSomething());
						return;
					}
				}
				else if (num <= 1456527635U)
				{
					if (num != 1325541890U)
					{
						if (num != 1449946681U)
						{
							if (num != 1456527635U)
							{
								return;
							}
							if (!(text == "UseItemInToolbar"))
							{
								return;
							}
							base.StartCoroutine(this.TutorialOpenObjectInfo());
							return;
						}
						else
						{
							if (!(text == "PurchaseItem"))
							{
								return;
							}
							base.StartCoroutine(this.TutorialOpenDoor());
							return;
						}
					}
					else
					{
						if (!(text == "UseKeyOnDoor"))
						{
							return;
						}
						base.StartCoroutine(this.TutorialTranquilizeTarget());
						return;
					}
				}
				else if (num != 1472417607U)
				{
					if (num != 1697539806U)
					{
						if (num != 1738977305U)
						{
							return;
						}
						if (!(text == "ShootTarget"))
						{
							return;
						}
						base.StartCoroutine(this.TutorialCycleWeapon());
						return;
					}
					else
					{
						if (!(text == "Teleport"))
						{
							return;
						}
						base.StartCoroutine(this.TutorialOpenCharacterSheet());
						return;
					}
				}
				else
				{
					if (!(text == "InteractDoor"))
					{
						return;
					}
					base.StartCoroutine(this.TutorialFirstMove());
					return;
				}
			}
			else if (num <= 2433040879U)
			{
				if (num <= 2297060047U)
				{
					if (num != 2267920520U)
					{
						if (num != 2284543831U)
						{
							if (num != 2297060047U)
							{
								return;
							}
							if (!(text == "OpenCharacterSheet"))
							{
								return;
							}
							base.StartCoroutine(this.TutorialUseSpecialAbility());
							return;
						}
						else
						{
							if (!(text == "QuickTeleport"))
							{
								return;
							}
							base.StartCoroutine(this.TutorialTeleported());
							return;
						}
					}
					else
					{
						if (!(text == "OpenRedDoor"))
						{
							return;
						}
						base.StartCoroutine(this.TutorialUseItemInToolbar());
						return;
					}
				}
				else if (num != 2330285466U)
				{
					if (num != 2363684269U)
					{
						if (num != 2433040879U)
						{
							return;
						}
						if (!(text == "ExitTutorial"))
						{
							return;
						}
						base.StartCoroutine(this.TutorialCompletedMission());
					}
					else
					{
						if (!(text == "CycleWeapon"))
						{
							return;
						}
						base.StartCoroutine(this.TutorialMeleeTargetWithWeapon());
						return;
					}
				}
				else
				{
					if (!(text == "RetrieveFromChest"))
					{
						return;
					}
					base.StartCoroutine(this.TutorialInteractDoor());
					return;
				}
			}
			else if (num <= 3378140090U)
			{
				if (num != 2708452629U)
				{
					if (num != 3048851740U)
					{
						if (num != 3378140090U)
						{
							return;
						}
						if (!(text == "QuickHealth"))
						{
							return;
						}
						this.steppedNearLaser = true;
						base.StartCoroutine(this.TutorialLoseHealth());
						return;
					}
					else
					{
						if (!(text == "TargetSomething"))
						{
							return;
						}
						base.StartCoroutine(this.TutorialPurchaseItem());
						return;
					}
				}
				else
				{
					if (!(text == "OpenDoor"))
					{
						return;
					}
					base.StartCoroutine(this.TutorialRetrieveFromChest());
					return;
				}
			}
			else if (num <= 3833280048U)
			{
				if (num != 3480482206U)
				{
					if (num != 3833280048U)
					{
						return;
					}
					if (!(text == "ThrowItemAtTarget"))
					{
						return;
					}
					this.steppedNearLaser = true;
					base.StartCoroutine(this.TutorialQuickHealth());
					return;
				}
				else
				{
					if (!(text == "MeleeTarget"))
					{
						return;
					}
					base.StartCoroutine(this.TutorialOpenRedDoor());
					return;
				}
			}
			else if (num != 3839258542U)
			{
				if (num != 4249728411U)
				{
					return;
				}
				if (!(text == "UseSpecialAbility"))
				{
					return;
				}
				base.StartCoroutine(this.TutorialThrowItemAtTarget());
				return;
			}
			else
			{
				if (!(text == "LoseHealth"))
				{
					return;
				}
				base.StartCoroutine(this.TutorialUseKeyOnDoor());
				return;
			}
		}
	}

	public void SpawnTutorialItem(string itemName, int numItems)
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = itemName;
		invItem.invItemCount = numItems;
		Vector2 vector = this.gc.tileInfo.FindLocationNearLocation(this.agent.tr.position, this.agent, 0.32f, 0.96f, true, false);
		if (itemName == "Key")
		{
			invItem.invItemCount = 1;
			invItem.invInterface = this.gc.mainGUI.invInterface;
			invItem.specificChunk = 0;
			invItem.specificSector = 0;
			invItem.chunks.Add(0);
			invItem.sectors.Add(0);
			invItem.contents.Add("ResistanceBase");
			vector = new Vector2(55.3f, 32.8f);
		}
		else if (itemName == "Rock")
		{
			vector = new Vector2(47f, 62f);
		}
		else if (itemName == "BaconCheeseburger")
		{
			vector = new Vector2(48f, 62f);
		}
		invItem.SetupDetails(false);
		Item item = this.gc.spawnerMain.SpawnItem(vector, invItem);
		item.SetCantPickUp(false);
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", item.tr.position, 0f);
		this.gc.audioHandler.Play(item, "Spawn");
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
				if (!(text == "FirstMove"))
				{
					if (!(text == "RetrieveFromChest"))
					{
						if (!(text == "PurchaseItem"))
						{
							if (!(text == "UseItemInToolbar"))
							{
								if (!(text == "Teleport"))
								{
									if (text == "QuickTeleport")
									{
										if (this.agent.tr.position.x >= 45f && this.agent.tr.position.y >= 62f && this.agent.inventory.HasItem("Key"))
										{
											this.QuickTeleported();
										}
									}
								}
								else if (this.agent.tr.position.x >= 52f && this.agent.tr.position.y <= 35f)
								{
									this.Teleported();
								}
							}
							else if (this.agent.tr.position.x <= 41f && this.agent.tr.position.y >= 50.5f)
							{
								this.UseItemInToolbar();
							}
						}
						else if (this.agent.inventory.HasItem("HackingTool"))
						{
							this.PurchaseItem();
						}
					}
					else if (this.agent.inventory.HasItem("Lockpick"))
					{
						this.RetrieveFromChest();
					}
				}
				else if (Vector2.Distance(this.agent.tr.position, this.agentInitialPosition) > 2.56f && this.agentInitialPosition != Vector3.zero)
				{
					this.FirstMove();
				}
			}
			if ((double)this.agent.tr.position.y > 63.26)
			{
				this.SteppedNearLaser();
			}
			for (int i = 0; i < this.gc.itemList.Count; i++)
			{
				if ((double)this.gc.itemList[i].tr.position.y > 63.26)
				{
					this.ItemNearLaser(this.gc.itemList[i]);
				}
			}
			if (this.tutorialPart == "ThrowItemAtTarget")
			{
				if (this.gc.playerAgent.inventory.HasItem("Rock"))
				{
					this.pickedUpRocks = true;
				}
				else if (!this.droppedRocks && this.pickedUpRocks)
				{
					this.droppedRocks = true;
					base.StartCoroutine(this.TutorialDroppedRocks());
				}
			}
			if (this.tutorialAgent != null)
			{
				this.tutorialAgent.onCamera = true;
				if (!this.tutorialAgent.brain.active)
				{
					this.tutorialAgent.AgentLateUpdate();
				}
			}
		}
	}
}
