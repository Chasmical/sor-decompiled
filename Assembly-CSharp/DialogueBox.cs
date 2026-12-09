using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour
{
	private GameController gc;

	public GameResources gr;

	public Text myText;

	public Text textNormal;

	public Text textFull;

	public bool writingText;

	public bool moveTextToEnd;

	public GameObject slotAgent;

	public GameObject bigSlot;

	public Text slotAgentText;

	public Agent talkingAgent;

	public Agent previousTalkingAgent;

	public bool finished;

	public bool interrupted;

	public bool agentZoom;

	public bool chatLogShifted;

	public Canvas canvas;

	public Transform instructionText;

	public Text instructionText1;

	public Image instructionTextImage1;

	private Coroutine dialogueCrawlSoundCoroutine;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.canvas = base.GetComponent<Canvas>();
		this.myText = base.transform.Find("Text").GetComponent<Text>();
		this.textNormal = base.transform.Find("Text").GetComponent<Text>();
		this.textFull = base.transform.Find("TextFull").GetComponent<Text>();
		this.bigSlot = base.transform.Find("BigSlot").gameObject;
		this.slotAgent = this.bigSlot.transform.Find("SlotAgent").gameObject;
		this.slotAgentText = this.bigSlot.transform.Find("Text").GetComponent<Text>();
		this.instructionText = base.transform.Find("InstructionText").transform;
		this.instructionText1 = this.instructionText.Find("InstructionText1").GetComponent<Text>();
		this.instructionTextImage1 = this.instructionText.Find("InstructionTextImage1").GetComponent<Image>();
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			this.myText.resizeTextForBestFit = false;
			this.textNormal.resizeTextForBestFit = false;
			this.textFull.resizeTextForBestFit = false;
		}
		base.StartCoroutine(this.WaitForPlayerAgent());
	}

	private IEnumerator WaitForPlayerAgent()
	{
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		yield return null;
		yield break;
	}

	public IEnumerator ShowText(Agent myAgent, string myDialog)
	{
		float textSpeed = 0.015f;
		this.interrupted = true;
		this.finished = false;
		yield return new WaitForSeconds(textSpeed * Time.timeScale);
		this.interrupted = false;
		this.textNormal.text = "";
		this.textFull.text = "";
		if (myAgent == null)
		{
			this.bigSlot.SetActive(false);
			this.myText = this.textFull;
		}
		else
		{
			this.myText = this.textNormal;
			this.bigSlot.SetActive(true);
			this.talkingAgent = myAgent;
			this.ShowSlotAgent(myAgent);
			this.slotAgentText.text = this.talkingAgent.agentRealName;
			if (this.previousTalkingAgent != this.talkingAgent && this.previousTalkingAgent != null)
			{
				this.slotAgent.transform.localScale = Vector3.zero;
				this.agentZoom = true;
			}
		}
		this.writingText = true;
		this.dialogueCrawlSoundCoroutine = this.gc.StartCoroutine(this.PlayDialogueCrawlSound());
		int num2;
		for (int i = 0; i <= myDialog.Length; i = num2 + 1)
		{
			int num = (int)Mathf.Ceil(Time.deltaTime * 60f);
			for (int j = 0; j < num; j++)
			{
				this.myText.text = myDialog.Substring(0, i);
				if (j < num - 1 && i < myDialog.Length)
				{
					num2 = i;
					i = num2 + 1;
				}
			}
			if (this.moveTextToEnd || this.interrupted)
			{
				break;
			}
			yield return new WaitForSeconds(textSpeed * Time.timeScale);
			num2 = i;
		}
		if (!this.interrupted)
		{
			this.myText.text = myDialog;
		}
		try
		{
			this.gc.StopCoroutine(this.dialogueCrawlSoundCoroutine);
		}
		catch
		{
		}
		this.moveTextToEnd = false;
		this.writingText = false;
		this.previousTalkingAgent = this.talkingAgent;
		this.talkingAgent = null;
		yield break;
	}

	private IEnumerator PlayDialogueCrawlSound()
	{
		bool doSound = true;
		for (;;)
		{
			if (doSound)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "DialogueTextCrawl");
				doSound = false;
			}
			else
			{
				doSound = true;
			}
			if (this.moveTextToEnd || this.interrupted)
			{
				break;
			}
			yield return new WaitForSeconds(0.02f * Time.timeScale);
		}
		yield break;
	}

	public void CloseDialogueBox()
	{
		this.moveTextToEnd = false;
		this.writingText = false;
		this.previousTalkingAgent = this.talkingAgent;
		this.talkingAgent = null;
		if (this.gc.levelTransitioning || this.gc.loadLevel.restartingGame)
		{
			try
			{
				if (this.dialogueCrawlSoundCoroutine != null)
				{
					base.StopCoroutine(this.dialogueCrawlSoundCoroutine);
				}
				this.dialogueCrawlSoundCoroutine = null;
			}
			catch
			{
			}
			base.StopAllCoroutines();
		}
	}

	public void ShowSlotAgent(Agent myAgent)
	{
		this.slotAgent.gameObject.SetActive(true);
		if (myAgent.oma.defaultSwimming)
		{
			this.slotAgent.transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic["ShapeShifterSE"];
		}
		else
		{
			this.slotAgent.transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic[myAgent.agentName + "SE"];
		}
		Color32 skinColor = myAgent.agentHitboxScript.skinColor;
		if (myAgent.shirtless)
		{
			this.slotAgent.transform.Find("Body").GetComponent<Image>().color = skinColor;
		}
		else
		{
			this.slotAgent.transform.Find("Body").GetComponent<Image>().color = Color.white;
		}
		this.slotAgent.transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = skinColor;
		string hairType = myAgent.agentHitboxScript.hairType;
		Color32 hairColor = myAgent.agentHitboxScript.hairColor;
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[hairType + "SE"];
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = hairColor;
		Vector2 vector = new Vector2(this.gr.hairDic[hairType + "SE"].bounds.size.x * 100f, this.gr.hairDic[hairType + "SE"].bounds.size.y * 100f);
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector;
		string facialHairType = myAgent.agentHitboxScript.facialHairType;
		if (facialHairType == "" || facialHairType == "None")
		{
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
		}
		else
		{
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[facialHairType + "SE"];
		}
		this.slotAgent.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = myAgent.agentHitboxScript.facialHairColor;
		this.slotAgent.transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = skinColor;
		this.slotAgent.transform.Find("Arm2").GetComponent<Image>().color = skinColor;
		if (myAgent.pantsless)
		{
			this.slotAgent.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = skinColor;
			this.slotAgent.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = skinColor;
		}
		else
		{
			this.slotAgent.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = myAgent.agentHitboxScript.legsColor;
			this.slotAgent.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = myAgent.agentHitboxScript.legsColor;
		}
		bool flag = false;
		using (List<RandomElement>.Enumerator enumerator = myAgent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.rName == myAgent.agentHitboxScript.hairType)
				{
					flag = true;
					break;
				}
			}
		}
		this.slotAgent.transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
		if (myAgent.inventory.equippedArmorHead == null && myAgent.inventory.defaultArmorHead == null)
		{
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
			return;
		}
		if (myAgent.inventory.equippedArmorHead == null && myAgent.inventory.defaultArmorHead != null)
		{
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = this.gr.headPiecesDic[myAgent.inventory.defaultArmorHead.invItemName + "S"];
			if (myAgent.inventory.defaultArmorHead.behindHair)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
			}
			else
			{
				this.slotAgent.transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
			}
			if (myAgent.inventory.defaultArmorHead.cantShowHairAtAll)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
				return;
			}
			if (flag && myAgent.inventory.defaultArmorHead.cantShowHair)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[myAgent.agentHitboxScript.hairType + "S_U"];
				return;
			}
		}
		else
		{
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = this.gr.headPiecesDic[myAgent.inventory.equippedArmorHead.invItemName + "S"];
			if (myAgent.inventory.equippedArmorHead.behindHair)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
			}
			else
			{
				this.slotAgent.transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
			}
			if (myAgent.inventory.equippedArmorHead.cantShowHairAtAll)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
				return;
			}
			if (flag && myAgent.inventory.equippedArmorHead.cantShowHair)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[myAgent.agentHitboxScript.hairType + "S_U"];
			}
		}
	}

	public void SetupInstructionText()
	{
		if (this.gc.cinematics.cinematicPlayer.controllerType == "Keyboard")
		{
			ControllerMap firstMapInCategory = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Keyboard, 0, "Keyboard");
			List<string> list = new List<string>();
			foreach (ActionElementMap actionElementMap in firstMapInCategory.AllMaps)
			{
				list.Add(actionElementMap.elementIdentifierName);
			}
			this.instructionText.gameObject.SetActive(true);
			if (firstMapInCategory.GetFirstButtonMapWithAction("InteractK") != null)
			{
				this.instructionText1.text = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("InteractK").elementIdentifierName) + " - " + this.gc.nameDB.GetName("Continue", "Interface");
			}
			Vector3 localPosition = this.instructionText1.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(-214f, localPosition.y, localPosition.z);
			this.instructionText1.alignment = TextAnchor.UpperRight;
			this.instructionTextImage1.gameObject.SetActive(false);
			return;
		}
		ControllerMap controllerMap;
		if (this.gc.cinematics.cinematicPlayer.isPlayer == 1)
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
		List<string> list2 = new List<string>();
		try
		{
			this.instructionTextImage1.sprite = this.gc.playerControl.buttonA;
			if (controllerMap != null)
			{
				foreach (ActionElementMap actionElementMap2 in controllerMap.AllMaps)
				{
					list2.Add(actionElementMap2.elementIdentifierName);
				}
			}
		}
		catch
		{
			Debug.LogError("Failed to load buttons");
		}
		this.instructionText.gameObject.SetActive(true);
		this.instructionText1.text = this.gc.nameDB.GetName("Continue", "Interface");
		Vector3 localPosition2 = this.instructionText1.rectTransform.localPosition;
		this.instructionText1.rectTransform.localPosition = new Vector3(-258f, localPosition2.y, localPosition2.z);
		this.instructionText1.alignment = TextAnchor.UpperRight;
		this.instructionTextImage1.gameObject.SetActive(true);
	}

	private void Update()
	{
		if (!this.canvas.enabled)
		{
			return;
		}
		if (this.gc.cinematic && !this.gc.menuGUI.onMenu)
		{
			if (this.gc.cinematics.cinematicPlayer == this.gc.playerAgent)
			{
				if ((this.gc.playerControl.rewiredPlayer[0].GetButtonDown("InteractK") && !this.gc.chatLog.chatting) || this.gc.playerControl.rewiredPlayer[0].GetButtonDown("InteractJ") || Input.GetMouseButtonDown(0) || (Input.GetMouseButtonDown(1) && !this.gc.playerControl.cantRightClick))
				{
					if (this.writingText)
					{
						this.moveTextToEnd = true;
					}
					else
					{
						this.finished = true;
					}
				}
			}
			else if (this.gc.cinematics.cinematicPlayer == this.gc.playerAgent2)
			{
				if (this.gc.playerControl.rewiredPlayer[1].GetButtonDown("InteractJ"))
				{
					if (this.writingText)
					{
						this.moveTextToEnd = true;
					}
					else
					{
						this.finished = true;
					}
				}
			}
			else if (this.gc.cinematics.cinematicPlayer == this.gc.playerAgent3)
			{
				if (this.gc.playerControl.rewiredPlayer[2].GetButtonDown("InteractJ"))
				{
					if (this.writingText)
					{
						this.moveTextToEnd = true;
					}
					else
					{
						this.finished = true;
					}
				}
			}
			else if (this.gc.cinematics.cinematicPlayer == this.gc.playerAgent4 && this.gc.playerControl.rewiredPlayer[3].GetButtonDown("InteractJ"))
			{
				if (this.writingText)
				{
					this.moveTextToEnd = true;
				}
				else
				{
					this.finished = true;
				}
			}
			if (this.gc.multiplayerMode)
			{
				if (this.gc.chatLog.scrollView.activeSelf && !this.chatLogShifted)
				{
					base.transform.localPosition = new Vector3(-306f, base.transform.localPosition.y, base.transform.localPosition.z);
					this.chatLogShifted = true;
					return;
				}
				if (!this.gc.chatLog.scrollView.activeSelf && this.chatLogShifted)
				{
					base.transform.localPosition = new Vector3(0f, base.transform.localPosition.y, base.transform.localPosition.z);
					this.chatLogShifted = false;
				}
			}
		}
	}

	private void FixedUpdate()
	{
		if (this.agentZoom && this.canvas.enabled)
		{
			this.slotAgent.transform.localScale = new Vector3(this.slotAgent.transform.localScale.x + 0.15f, this.slotAgent.transform.localScale.y + 0.15f, 1f);
			if (this.slotAgent.transform.localScale.x >= 1f)
			{
				this.slotAgent.transform.localScale = Vector3.one;
				this.agentZoom = false;
			}
		}
	}
}
