using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class QuestSheet : MonoBehaviour
{
	private GameController gc;

	public GameObject go;

	public QuestSlot[] questSlot;

	public QuestSlotBig questSlotBig;

	public int numQuestSlots;

	public InvInterface invInterface;

	public Agent agent;

	public Quest quest;

	public Agent otherAgent;

	public Quests quests;

	public GameObject blocker;

	public Text questTitle;

	public Text questDescription;

	public Text questInstruction1;

	public Text questInstruction2;

	public Text questInstruction3;

	public Image questImage1;

	public Image questImage2;

	public Image questImage3;

	public InvSlot questInstructionItem1;

	public GameObject questInstructionItem1Go;

	public InvSlot questInstructionItem2;

	public GameObject questInstructionItem2Go;

	public Text questStartingItems;

	public InvSlot questStartingItem1;

	public GameObject questStartingItem1Go;

	public InvSlot questStartingItem2;

	public GameObject questStartingItem2Go;

	public Text questRewards;

	public InvSlot questReward1;

	public GameObject questReward1Go;

	public InvSlot questReward2;

	public GameObject questReward2Go;

	public GameObject[] slotAgent;

	public bool[] setSlotAgent;

	public Text questStatus;

	public Text buttonText;

	public Button questActionButton;

	public GameObject questActionButtonGo;

	public List<ChooseQuestButton> chooseQuestButtonList = new List<ChooseQuestButton>();

	public Quest myQuest;

	public Agent openedByPlayer;

	public Agent lastOpenedByPlayer;

	public CanvasGroup canvasGroup;

	public Canvas canvas;

	public bool showIconText;

	public Transform instructionText;

	public Text instructionText1;

	public Text instructionText2;

	public Text instructionText3;

	public Image instructionTextImage1;

	public Image instructionTextImage2;

	public Image instructionTextImage3;

	public Transform levelNumtr;

	public Text levelNumText;

	public string teleportMessage;

	public int clientsShowingQuestSheet;

	public bool canvasEnabled;

	public Transform lineObjectNest;

	public int timeOnQuestSheet;

	public bool flashingTeleportMessage;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.numQuestSlots = 4;
		this.questSlot = new QuestSlot[this.numQuestSlots];
		for (int i = 0; i < this.numQuestSlots; i++)
		{
			this.questSlot[i] = base.transform.Find("QuestSlot" + (i + 1)).GetComponent<QuestSlot>();
		}
		this.questSlotBig = base.transform.Find("QuestSlotBig").GetComponent<QuestSlotBig>();
		this.quests = this.gc.scriptObject.GetComponent<Quests>();
		this.invInterface = GameObject.FindGameObjectWithTag("Inventory").GetComponent<InvInterface>();
		this.agent = this.gc.playerAgent;
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.canvas = base.GetComponent<Canvas>();
		this.blocker = base.transform.Find("Blocker").gameObject;
		this.instructionText = base.transform.Find("InstructionText").transform;
		this.instructionText1 = this.instructionText.Find("InstructionText1").GetComponent<Text>();
		this.instructionText2 = this.instructionText.Find("InstructionText2").GetComponent<Text>();
		this.instructionText3 = this.instructionText.Find("InstructionText3").GetComponent<Text>();
		this.instructionTextImage1 = this.instructionText.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage2 = this.instructionText.Find("InstructionTextImage2").GetComponent<Image>();
		this.instructionTextImage3 = this.instructionText.Find("InstructionTextImage3").GetComponent<Image>();
		this.levelNumtr = base.transform.Find("LevelNumText").transform;
		this.levelNumText = this.levelNumtr.transform.Find("Text").GetComponent<Text>();
		if (this.gc.sessionDataBig.gameLanguage != "english" && this.gc.sessionDataBig.gameLanguage != string.Empty && this.gc.sessionDataBig.gameLanguage != "schinese" && this.gc.sessionDataBig.gameLanguage != "koreana" && this.gc.sessionDataBig.gameLanguage != "russian" && !this.gc.sessionDataBig.usePolishCharacters)
		{
			this.levelNumText.rectTransform.localPosition = new Vector3(this.levelNumText.rectTransform.localPosition.x, this.levelNumText.rectTransform.localPosition.y - 30f, this.levelNumText.rectTransform.localPosition.z);
		}
		this.lineObjectNest = base.transform.Find("LineObjectNest").transform;
	}

	public void StartRealB()
	{
		this.agent = this.gc.playerAgent;
	}

	public void SetupInstructionText()
	{
		if (this.gc.arcadeMode && !this.gc.splitScreen)
		{
			this.teleportMessage = "No";
		}
		else
		{
			this.teleportMessage = this.openedByPlayer.CanTeleport(false);
		}
		if (this.otherAgent != null)
		{
			this.instructionText.gameObject.SetActive(false);
		}
		else
		{
			this.instructionText.gameObject.SetActive(true);
		}
		if (this.gc.levelType == "Tutorial")
		{
			if ((this.gc.tutorial.tutorialPart == "Teleport" || this.gc.tutorial.tutorialPart == "QuickTeleport" || this.gc.tutorial.tutorialPart == "CompleteMission") && !this.gc.tutorial.noTeleport)
			{
				this.teleportMessage = this.openedByPlayer.CanTeleport(false);
				this.instructionText.gameObject.SetActive(true);
			}
			else
			{
				this.teleportMessage = "No";
				this.instructionText.gameObject.SetActive(false);
			}
		}
		if (this.teleportMessage != "Yes")
		{
			if (this.gc.arcadeMode && !this.gc.splitScreen)
			{
				this.instructionText1.text = string.Empty;
				this.instructionText.gameObject.SetActive(false);
			}
			else if (this.teleportMessage == "CantTeleportDangerousLevel")
			{
				this.instructionText1.text = this.gc.nameDB.GetName(this.teleportMessage, "Interface") + " (" + this.gc.nameDB.GetName("LevelFeeling" + this.gc.levelFeeling + "_Name", "Interface") + ")";
			}
			else
			{
				this.instructionText1.text = this.gc.nameDB.GetName(this.teleportMessage, "Interface");
			}
			this.instructionText1.color = Color.red;
			this.instructionText2.text = string.Empty;
			this.instructionText3.text = string.Empty;
			Vector3 localPosition = this.instructionText1.rectTransform.localPosition;
			Vector3 localPosition2 = this.instructionText2.rectTransform.localPosition;
			Vector3 localPosition3 = this.instructionText3.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(0f, localPosition.y, localPosition.z);
			this.instructionText2.rectTransform.localPosition = new Vector3(0f, localPosition2.y, localPosition2.z);
			this.instructionText3.rectTransform.localPosition = new Vector3(0f, localPosition3.y, localPosition3.z);
			this.instructionText1.rectTransform.sizeDelta = new Vector2(1080f, 70f);
			this.instructionText1.rectTransform.localPosition = new Vector2(0f, 68f);
			this.instructionText1.alignment = TextAnchor.UpperCenter;
			this.instructionTextImage1.enabled = false;
			this.instructionTextImage2.enabled = false;
			this.instructionTextImage3.enabled = false;
		}
		else if (this.openedByPlayer.controllerType != "Keyboard")
		{
			this.instructionText.gameObject.SetActive(true);
			this.instructionText1.text = this.gc.nameDB.GetName("TeleportInstrGamepad", "Interface");
			this.instructionText1.color = Color.white;
			this.instructionText2.text = string.Empty;
			this.instructionText3.text = string.Empty;
			Vector3 localPosition4 = this.instructionText1.rectTransform.localPosition;
			Vector3 localPosition5 = this.instructionText2.rectTransform.localPosition;
			Vector3 localPosition6 = this.instructionText3.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(15f, localPosition4.y, localPosition4.z);
			this.instructionText2.rectTransform.localPosition = new Vector3(15f, localPosition5.y, localPosition5.z);
			this.instructionText3.rectTransform.localPosition = new Vector3(15f, localPosition6.y, localPosition6.z);
			this.instructionText1.rectTransform.sizeDelta = new Vector2(880f, 70f);
			this.instructionText1.rectTransform.localPosition = new Vector2(46f, 68f);
			this.instructionText1.alignment = TextAnchor.UpperLeft;
			this.instructionTextImage1.enabled = true;
			this.instructionTextImage2.enabled = false;
			this.instructionTextImage3.enabled = false;
			ControllerMap controllerMap;
			if (this.openedByPlayer.isPlayer == 1)
			{
				controllerMap = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, this.gc.sessionDataBig.joystickAssignments[0], "Gamepad");
			}
			else if ((this.gc.debugMode && this.gc.playerAgent.controllerTypeSpecific == "Keyboard") || this.gc.sessionDataBig.player1Controller == "Keyboard")
			{
				controllerMap = this.gc.playerControl.rewiredPlayer[1].controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, this.gc.sessionDataBig.joystickAssignments[1], "Gamepad");
			}
			else
			{
				controllerMap = this.gc.playerControl.rewiredPlayer[1].controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, this.gc.sessionDataBig.joystickAssignments[1], "Gamepad");
			}
			List<string> list = new List<string>();
			try
			{
				if (controllerMap != null)
				{
					foreach (ActionElementMap actionElementMap in controllerMap.AllMaps)
					{
						list.Add(actionElementMap.elementIdentifierName);
					}
				}
			}
			catch
			{
				Debug.LogError("Failed to load buttons");
			}
			this.instructionTextImage1.sprite = this.gc.playerControl.buttonA;
			if (this.gc.levelFeeling != string.Empty && this.gc.levelFeeling != null)
			{
				Text text = this.instructionText1;
				string text2 = text.text;
				text.text = string.Concat(new string[]
				{
					text2,
					" (",
					this.gc.nameDB.GetName("Disaster", "Interface"),
					": ",
					this.gc.nameDB.GetName("LevelFeeling" + this.gc.levelFeeling + "_Name", "Interface"),
					")"
				});
			}
		}
		else
		{
			this.instructionText.gameObject.SetActive(true);
			this.instructionText1.text = this.gc.nameDB.GetName("TeleportInstrKeyboard", "Interface");
			this.instructionText1.color = Color.white;
			this.instructionText2.text = string.Empty;
			this.instructionText3.text = string.Empty;
			Vector3 localPosition7 = this.instructionText1.rectTransform.localPosition;
			Vector3 localPosition8 = this.instructionText2.rectTransform.localPosition;
			Vector3 localPosition9 = this.instructionText3.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(0f, localPosition7.y, localPosition7.z);
			this.instructionText2.rectTransform.localPosition = new Vector3(0f, localPosition8.y, localPosition8.z);
			this.instructionText3.rectTransform.localPosition = new Vector3(0f, localPosition9.y, localPosition9.z);
			this.instructionText1.rectTransform.sizeDelta = new Vector2(1080f, 70f);
			this.instructionText1.rectTransform.localPosition = new Vector2(0f, 68f);
			this.instructionText1.alignment = TextAnchor.UpperCenter;
			this.instructionTextImage1.enabled = false;
			this.instructionTextImage2.enabled = false;
			this.instructionTextImage3.enabled = false;
			if (this.gc.levelFeeling != string.Empty && this.gc.levelFeeling != null)
			{
				Text text3 = this.instructionText1;
				string text2 = text3.text;
				text3.text = string.Concat(new string[]
				{
					text2,
					" (",
					this.gc.nameDB.GetName("Disaster", "Interface"),
					": ",
					this.gc.nameDB.GetName("LevelFeeling" + this.gc.levelFeeling + "_Name", "Interface"),
					")"
				});
			}
		}
	}

	public void FlashTeleportMessage()
	{
		this.flashingTeleportMessage = true;
		this.instructionText1.color = Color.white;
		base.StartCoroutine(this.FlashTeleportMessage2());
	}

	private IEnumerator FlashTeleportMessage2()
	{
		yield return null;
		yield return null;
		yield return null;
		this.flashingTeleportMessage = false;
		this.instructionText1.color = Color.red;
		this.SetupInstructionText();
		yield break;
	}

	public IEnumerator UpdateQuestRealTime()
	{
		yield return new WaitForSeconds(0.1f);
		while (this.gc.mainGUI.openedQuestSheet)
		{
			this.UpdateQuest();
			this.questSlotBig.GetQuestInfo();
			if (!this.flashingTeleportMessage)
			{
				this.SetupInstructionText();
			}
			yield return new WaitForSeconds(0.3f);
		}
		yield break;
	}

	public void UpdateQuest()
	{
		for (int i = 0; i < this.numQuestSlots; i++)
		{
			this.questSlot[i].UpdateQuest();
		}
	}

	public void HideSlotAgent()
	{
		for (int i = 0; i < this.numQuestSlots; i++)
		{
			this.questSlot[i].HideSlotAgent();
		}
	}

	public Selectable SelectActionButton()
	{
		return this.questSlot[0].fakeSlot.GetComponent<Selectable>();
	}

	public IEnumerator questSheetCoroutine()
	{
		bool canContinue = false;
		if (this.gc.playerAgent.mainGUI.openedQuestSheet)
		{
			canContinue = true;
		}
		else
		{
			if (this.gc.playerAgent2 != null && this.gc.playerAgent2.mainGUI.openedQuestSheet)
			{
				canContinue = true;
			}
			if (this.gc.playerAgent3 != null && this.gc.playerAgent3.mainGUI.openedQuestSheet)
			{
				canContinue = true;
			}
			if (this.gc.playerAgent4 != null && this.gc.playerAgent4.mainGUI.openedQuestSheet)
			{
				canContinue = true;
			}
		}
		while (canContinue)
		{
			if (!this.gc.chatLog.chatting)
			{
				if (Input.GetButtonDown("Menu") || this.gc.playerControl.pressButtonDown(this.gc.playerControl.menuJStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer) || this.gc.playerControl.pressButtonDown(this.gc.playerControl.questsStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer) || this.gc.playerControl.pressButtonDown(this.gc.playerControl.inventoryStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer) || this.gc.playerControl.pressButtonDown(this.gc.playerControl.statsStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer))
				{
					if (Time.timeScale == 0f || (this.gc.multiplayerMode && this.lastOpenedByPlayer.controllerType != "Keyboard" && this.timeOnQuestSheet > 0))
					{
						Agent agent = this.lastOpenedByPlayer;
						this.lastOpenedByPlayer.mainGUI.HideQuestSheet();
						if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.inventoryStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer))
						{
							agent.mainGUI.ShowInventory();
						}
						if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.statsStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer))
						{
							agent.mainGUI.ShowCharacterSheet();
						}
					}
				}
				else if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.cancelStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer))
				{
					if (this.questSlot[3].quest != null && this.questSlot[3].quest.questStatus == "NotAccepted")
					{
						this.questSlot[3].quest = null;
					}
					if (this.lastOpenedByPlayer.mainGUI.curSelected != this.questSlot[0].transform.Find("FakeSlot").GetComponent<Selectable>())
					{
						this.gc.playerAgent.mainGUI.invInterface.HideTooltip();
						this.lastOpenedByPlayer.mainGUI.curSelected = this.questSlot[0].fakeSlot.GetComponent<Selectable>();
					}
					else if (Time.timeScale == 0f || (this.gc.multiplayerMode && this.lastOpenedByPlayer.controllerType != "Keyboard" && this.timeOnQuestSheet > 0))
					{
						if (this.openedByPlayer != null)
						{
							this.openedByPlayer.mainGUI.HideQuestSheet();
						}
						else
						{
							this.lastOpenedByPlayer.mainGUI.HideQuestSheet();
						}
					}
				}
				else if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.interactStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer) && this.questSlot[3].quest != null)
				{
					MainGUI mainGUI = this.lastOpenedByPlayer.mainGUI;
					if (this.questSlot[3].quest.questStatus == "NotAccepted" && (Time.timeScale == 0f || (this.gc.multiplayerMode && !this.gc.mainGUI.interfaceAnimPlaying)))
					{
						this.quests.AddQuest(this.lastOpenedByPlayer, this.questSlot[3].quest);
						this.lastOpenedByPlayer.objectMult.AcceptQuest();
						mainGUI.HideQuestSheet();
					}
					else if (this.questSlot[3].quest.questStatus == "Completed" && this.questSlot[3].questActionButtonGo.activeSelf && (Time.timeScale == 0f || (this.gc.multiplayerMode && !this.gc.mainGUI.interfaceAnimPlaying)))
					{
						if (!this.gc.serverPlayer)
						{
							this.lastOpenedByPlayer.objectMult.CompleteQuest();
						}
						else
						{
							this.quests.CompleteQuest(this.quest.player, this.questSlot[3].quest);
						}
						this.gc.audioHandler.Play(this.gc.playerAgent, "OpenMenu");
						mainGUI.HideQuestSheet();
					}
				}
				else if (!this.gc.playerControl.pressButtonDown(this.gc.playerControl.statsStr[this.lastOpenedByPlayer.isPlayer - 1], this.lastOpenedByPlayer) || this.lastOpenedByPlayer.controllerType != "Keyboard")
				{
				}
			}
			this.levelNumText.text = this.gc.floorName;
			yield return null;
			canContinue = false;
			if (this.gc.playerAgent.mainGUI.openedQuestSheet)
			{
				canContinue = true;
			}
			else
			{
				if (this.gc.playerAgent2 != null && this.gc.playerAgent2.mainGUI.openedQuestSheet)
				{
					canContinue = true;
				}
				if (this.gc.playerAgent3 != null && this.gc.playerAgent3.mainGUI.openedQuestSheet)
				{
					canContinue = true;
				}
				if (this.gc.playerAgent4 != null && this.gc.playerAgent4.mainGUI.openedQuestSheet)
				{
					canContinue = true;
				}
			}
			this.timeOnQuestSheet++;
		}
		yield break;
	}
}
