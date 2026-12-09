using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour
{
	private GameController gc;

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

	public Transform instructionText;

	public Text instructionText1;

	public Image instructionTextImage1;

	private Coroutine dialogueCrawlSoundCoroutine;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.myText = base.transform.FindChild("Text").GetComponent<Text>();
		this.textNormal = base.transform.FindChild("Text").GetComponent<Text>();
		this.textFull = base.transform.FindChild("TextFull").GetComponent<Text>();
		this.bigSlot = base.transform.FindChild("BigSlot").gameObject;
		this.slotAgent = this.bigSlot.transform.FindChild("SlotAgent").gameObject;
		this.slotAgentText = this.bigSlot.transform.FindChild("Text").GetComponent<Text>();
		this.instructionText = base.transform.FindChild("InstructionText").transform;
		this.instructionText1 = this.instructionText.FindChild("InstructionText1").GetComponent<Text>();
		this.instructionTextImage1 = this.instructionText.FindChild("InstructionTextImage1").GetComponent<Image>();
		if (this.gc.sessionDataBig.gameLanguage == "schinese")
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
		this.textNormal.text = string.Empty;
		this.textFull.text = string.Empty;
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
		for (int i = 0; i <= myDialog.Length; i++)
		{
			int numLetters = (int)Mathf.Ceil(Time.deltaTime * 60f);
			for (int j = 0; j < numLetters; j++)
			{
				this.myText.text = myDialog.Substring(0, i);
				if (j < numLetters - 1 && i < myDialog.Length)
				{
					i++;
				}
			}
			if (this.moveTextToEnd || this.interrupted)
			{
				break;
			}
			yield return new WaitForSeconds(textSpeed * Time.timeScale);
		}
		if (!this.interrupted)
		{
			this.myText.text = myDialog;
		}
		this.gc.StopCoroutine(this.dialogueCrawlSoundCoroutine);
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
	}

	public void ShowSlotAgent(Agent myAgent)
	{
		this.slotAgent.gameObject.SetActive(true);
		this.slotAgent.transform.FindChild("Body").GetComponent<Image>().sprite = Resources.Load<Sprite>(myAgent.agentName + "SE");
		Color32 skinColor = myAgent.agentHitboxScript.skinColor;
		if (myAgent.shirtless)
		{
			this.slotAgent.transform.FindChild("Body").GetComponent<Image>().color = skinColor;
		}
		else
		{
			this.slotAgent.transform.FindChild("Body").GetComponent<Image>().color = Color.white;
		}
		this.slotAgent.transform.FindChild("Head").transform.FindChild("Head").GetComponent<Image>().color = skinColor;
		string hairType = myAgent.agentHitboxScript.hairType;
		Color32 hairColor = myAgent.agentHitboxScript.hairColor;
		this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>(hairType + "SE");
		this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").GetComponent<Image>().color = hairColor;
		Vector2 vector = new Vector2((float)Resources.Load<Texture>(hairType + "SE").width, (float)Resources.Load<Texture>(hairType + "SE").height);
		this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").GetComponent<RectTransform>().sizeDelta = vector;
		string facialHairType = myAgent.agentHitboxScript.facialHairType;
		if (facialHairType == string.Empty || facialHairType == "None")
		{
			this.slotAgent.transform.FindChild("Head").transform.FindChild("FacialHair").gameObject.SetActive(false);
		}
		else
		{
			this.slotAgent.transform.FindChild("Head").transform.FindChild("FacialHair").gameObject.SetActive(true);
			this.slotAgent.transform.FindChild("Head").transform.FindChild("FacialHair").GetComponent<Image>().sprite = Resources.Load<Sprite>(facialHairType + "SE");
		}
		this.slotAgent.transform.FindChild("Head").transform.FindChild("FacialHair").GetComponent<Image>().color = myAgent.agentHitboxScript.facialHairColor;
		this.slotAgent.transform.FindChild("Arms").transform.FindChild("Arm1").GetComponent<Image>().color = skinColor;
		this.slotAgent.transform.FindChild("Arm2").GetComponent<Image>().color = skinColor;
		if (myAgent.pantsless)
		{
			this.slotAgent.transform.FindChild("Legs").transform.FindChild("Leg1").GetComponent<Image>().color = skinColor;
			this.slotAgent.transform.FindChild("Legs").transform.FindChild("Leg2").GetComponent<Image>().color = skinColor;
		}
		else
		{
			this.slotAgent.transform.FindChild("Legs").transform.FindChild("Leg1").GetComponent<Image>().color = myAgent.agentHitboxScript.legsColor;
			this.slotAgent.transform.FindChild("Legs").transform.FindChild("Leg2").GetComponent<Image>().color = myAgent.agentHitboxScript.legsColor;
		}
		bool flag = false;
		foreach (RandomElement randomElement in myAgent.agentHitboxScript.agent.gc.GetComponent<RandomSelection>().randomListTable["CantShowUnderHeadPiece"].elementList)
		{
			if (randomElement.rName == myAgent.agentHitboxScript.hairType)
			{
				flag = true;
				break;
			}
		}
		this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").gameObject.SetActive(true);
		if (myAgent.inventory.equippedArmorHead == null && myAgent.inventory.defaultArmorHead == null)
		{
			this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").gameObject.SetActive(false);
		}
		else if (myAgent.inventory.equippedArmorHead == null && myAgent.inventory.defaultArmorHead != null)
		{
			this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").gameObject.SetActive(true);
			this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").GetComponent<Image>().sprite = Resources.Load<Sprite>(myAgent.inventory.defaultArmorHead.invItemName + "S");
			if (myAgent.inventory.defaultArmorHead.behindHair)
			{
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Head").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Head").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Eyes").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Eyes").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("HeadPiece").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Hair").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("FacialHair").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("FacialHair").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
			}
			else
			{
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Head").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Head").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Eyes").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Eyes").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Hair").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("FacialHair").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("FacialHair").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("HeadPiece").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
			}
			if (myAgent.inventory.defaultArmorHead.cantShowHairAtAll)
			{
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>("Clear");
			}
			else if (flag && myAgent.inventory.defaultArmorHead.cantShowHair)
			{
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>(myAgent.agentHitboxScript.hairType + "S_U");
			}
		}
		else
		{
			this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").gameObject.SetActive(true);
			this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").GetComponent<Image>().sprite = Resources.Load<Sprite>(myAgent.inventory.equippedArmorHead.invItemName + "S");
			if (myAgent.inventory.equippedArmorHead.behindHair)
			{
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Head").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Head").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Eyes").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Eyes").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("HeadPiece").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Hair").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("FacialHair").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("FacialHair").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
			}
			else
			{
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Head").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Head").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Eyes").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Eyes").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("Hair").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("FacialHair").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("FacialHair").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
				this.slotAgent.transform.FindChild("Head").transform.FindChild("HeadPiece").transform.SetParent(this.slotAgent.transform.FindChild("Body").transform);
				this.slotAgent.transform.FindChild("Body").transform.FindChild("HeadPiece").transform.SetParent(this.slotAgent.transform.FindChild("Head").transform);
			}
			if (myAgent.inventory.equippedArmorHead.cantShowHairAtAll)
			{
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>("Clear");
			}
			else if (flag && myAgent.inventory.equippedArmorHead.cantShowHair)
			{
				this.slotAgent.transform.FindChild("Head").transform.FindChild("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>(myAgent.agentHitboxScript.hairType + "S_U");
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
		}
		else
		{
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
				if (controllerMap != null)
				{
					foreach (ActionElementMap actionElementMap2 in controllerMap.AllMaps)
					{
						list2.Add(actionElementMap2.elementIdentifierName);
					}
					if (controllerMap.GetFirstButtonMapWithAction("InteractJ") != null)
					{
						this.instructionTextImage1.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("InteractJ").elementIdentifierName);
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
	}

	private void Update()
	{
		if (this.gc.cinematic && !this.gc.menuGUI.onMenu)
		{
			if (this.gc.cinematics.cinematicPlayer == this.gc.playerAgent)
			{
				if (this.gc.playerControl.rewiredPlayer[0].GetButtonDown("InteractK") || this.gc.playerControl.rewiredPlayer[0].GetButtonDown("InteractJ") || Input.GetMouseButtonDown(0) || (Input.GetMouseButtonDown(1) && !this.gc.playerControl.cantRightClick))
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
		}
	}

	private void FixedUpdate()
	{
		if (this.agentZoom)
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
