using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class CreditsList : MonoBehaviour
{
	public GameController gc;

	public Image myImage;

	public Text myText;

	public Transform textTr;

	public PlayfieldObject otherObject;

	public RectTransform rectTransform;

	public Agent agent;

	private Image backgroundImage;

	private Image panelEdges;

	public Transform instructionText;

	public Text instructionText1;

	public Image instructionTextImage1;

	public float initialTextPos;

	public Coroutine rollCreditsCoroutine;

	public Canvas creditsCanvas;

	public CanvasGroup creditsCanvasGroup;

	public bool rollingCredits;

	public float textSpeed;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.myText = base.transform.Find("Text").GetComponent<Text>();
		this.myImage = base.transform.Find("Image").GetComponent<Image>();
		this.myText.text = string.Empty;
		this.textTr = this.myText.transform;
		this.initialTextPos = this.myText.transform.localPosition.y;
		this.creditsCanvas = base.GetComponent<Canvas>();
		this.creditsCanvasGroup = base.GetComponent<CanvasGroup>();
		this.instructionText = base.transform.Find("InstructionText").transform;
		this.instructionText1 = this.instructionText.Find("InstructionText1").GetComponent<Text>();
		this.instructionTextImage1 = this.instructionText.Find("InstructionTextImage1").GetComponent<Image>();
	}

	public void RealStart()
	{
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
		this.backgroundImage = base.transform.Find("Background").GetComponent<Image>();
		this.panelEdges = base.transform.Find("PanelEdges").GetComponent<Image>();
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			ControllerMap firstMapInCategory = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Keyboard, 0, "Keyboard");
			List<string> list = new List<string>();
			foreach (ActionElementMap actionElementMap in firstMapInCategory.AllMaps)
			{
				list.Add(actionElementMap.elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("InteractK") != null)
			{
				this.instructionText1.text = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("InteractK").elementIdentifierName) + " - " + this.gc.nameDB.GetName("ScrollFaster", "Interface");
			}
			Vector3 localPosition = this.instructionText1.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(-40f, localPosition.y, localPosition.z);
			this.instructionTextImage1.gameObject.SetActive(false);
		}
		else
		{
			ControllerMap controllerMap;
			if (this.gc.playerAgent.isPlayer == 1)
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
			this.instructionText1.text = this.gc.nameDB.GetName("ScrollFaster", "Interface");
			Vector3 localPosition2 = this.instructionText1.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(0f, localPosition2.y, localPosition2.z);
			this.instructionTextImage1.gameObject.SetActive(true);
		}
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
		}
		this.myText.text = "<color=cyan>- STREETS OF ROGUE -</color>";
		Text text = this.myText;
		text.text = text.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("GameDevelopment", "Interface") + "</color>";
		Text text2 = this.myText;
		text2.text += "\nMatt Dabrowski";
		Text text3 = this.myText;
		text3.text = text3.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("MusicAndSoundDesign", "Interface") + "</color>";
		Text text4 = this.myText;
		text4.text += "\nCraig Barnes";
		Text text5 = this.myText;
		text5.text = text5.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("EnvironmentalArt", "Interface") + "</color>";
		Text text6 = this.myText;
		text6.text += "\nMatthew Weekes";
		Text text7 = this.myText;
		text7.text += "\n\n\n<color=lime>- tinyBuild -</color>";
		Text text8 = this.myText;
		text8.text = text8.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("CEO", "Interface") + "</color>";
		Text text9 = this.myText;
		text9.text += "\nAlex Nichiporchik";
		Text text10 = this.myText;
		text10.text = text10.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("COO", "Interface") + "</color>";
		Text text11 = this.myText;
		text11.text += "\nLuke Burtis";
		Text text12 = this.myText;
		text12.text = text12.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("CTO", "Interface") + "</color>";
		Text text13 = this.myText;
		text13.text += "\nJohn Comes";
		Text text14 = this.myText;
		text14.text = text14.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("CreativeDirector", "Interface") + "</color>";
		Text text15 = this.myText;
		text15.text += "\nTom Brien";
		Text text16 = this.myText;
		text16.text = text16.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("PublicRelationsDirector", "Interface") + "</color>";
		Text text17 = this.myText;
		text17.text += "\nYulia Vakhrusheva";
		Text text18 = this.myText;
		text18.text = text18.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("DirectorOfMarketing", "Interface") + "</color>";
		Text text19 = this.myText;
		text19.text += "\nMichael Kuzmin";
		Text text20 = this.myText;
		text20.text = text20.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("Producer", "Interface") + "</color>";
		Text text21 = this.myText;
		text21.text += "\nKarrie Wnuk";
		Text text22 = this.myText;
		text22.text = text22.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("AssistantProducer", "Interface") + "</color>";
		Text text23 = this.myText;
		text23.text += "\nChris Lavina";
		Text text24 = this.myText;
		text24.text = text24.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("QualityAssurance", "Interface") + "</color>";
		Text text25 = this.myText;
		text25.text += "\nDiederik Vastenhout";
		Text text26 = this.myText;
		text26.text += "\nFloris Vastenhout";
		Text text27 = this.myText;
		text27.text += "\n\n\n<color=lime>- PlayEveryWare -</color>";
		Text text28 = this.myText;
		text28.text = text28.text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("ConsoleDevelopment", "Interface") + "</color>";
		Text text29 = this.myText;
		text29.text += "\nCallie Hendrix";
		Text text30 = this.myText;
		text30.text += "\nConor Maloney";
		Text text31 = this.myText;
		text31.text += "\nDominic Laurenti";
		Text text32 = this.myText;
		text32.text += "\nEvan Teichgraeber";
		Text text33 = this.myText;
		text33.text += "\nRyan Meyer";
		Text text34 = this.myText;
		text34.text += "\nThomas O'Connor";
		if (this.gc.sessionDataBig.gameLanguage == "english")
		{
			Text text35 = this.myText;
			text35.text = text35.text + "\n\n\n<color=lime>- " + this.gc.nameDB.GetName("SpecialThanks", "Interface") + " -</color>";
			Text text36 = this.myText;
			text36.text += "\n\nComing Soon!";
		}
	}

	public void RollCredits()
	{
		Debug.Log("Roll Credits");
		this.textTr.localPosition = new Vector3(this.textTr.localPosition.x, this.initialTextPos, this.textTr.localPosition.z);
		this.rollCreditsCoroutine = base.StartCoroutine(this.RollCredits2());
	}

	private IEnumerator RollCredits2()
	{
		yield return null;
		this.creditsCanvasGroup.alpha = 0f;
		this.rollingCredits = true;
		RectTransform myRectTransform = this.textTr.GetComponent<RectTransform>();
		while (this.rollingCredits)
		{
			float newY = this.textTr.localPosition.y + this.textSpeed * Time.deltaTime;
			this.textTr.localPosition = new Vector3(this.textTr.localPosition.x, newY, this.textTr.localPosition.z);
			if ((myRectTransform.localPosition.y - myRectTransform.sizeDelta.y / 2f > 560f && this.gc.ending.endingState > 0) || !this.gc.loadComplete || this.gc.levelTransitioning)
			{
				this.rollingCredits = false;
			}
			else
			{
				yield return null;
			}
		}
		this.gc.mainGUI.HideCreditsList();
		if (this.gc.loadComplete && !this.gc.levelTransitioning)
		{
			this.gc.ending.CreditsFinished();
		}
		yield break;
	}

	public void TextResize()
	{
		try
		{
			this.myText.resizeTextForBestFit = false;
		}
		catch
		{
		}
	}

	public void RealStartB()
	{
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
	}

	private void Update()
	{
		if (this.creditsCanvas.enabled && this.rollCreditsCoroutine == null && this.gc.loadComplete)
		{
			this.gc.mainGUI.ShowCreditsList();
		}
		if (this.rollingCredits)
		{
			if (this.creditsCanvasGroup.alpha < 1f)
			{
				this.creditsCanvasGroup.alpha += Time.deltaTime;
				if (this.creditsCanvasGroup.alpha >= 1f)
				{
					this.creditsCanvasGroup.alpha = 1f;
				}
			}
			if (this.gc.playerControl.rewiredPlayer[0].GetButton("InteractK") || this.gc.playerControl.rewiredPlayer[0].GetButton("InteractJ") || this.gc.playerControl.rewiredPlayer[0].GetButton("ExtraInfo"))
			{
				this.textSpeed = 360f;
			}
			else
			{
				this.textSpeed = 60f;
			}
		}
		else if (this.gc.mainGUI.openedCreditsList && this.creditsCanvasGroup.alpha > 0f)
		{
			if (this.gc.loadComplete && !this.gc.levelTransitioning)
			{
				this.creditsCanvasGroup.alpha -= Time.deltaTime;
			}
			else
			{
				this.creditsCanvasGroup.alpha = 0f;
			}
			if (this.creditsCanvasGroup.alpha <= 0f)
			{
				this.creditsCanvasGroup.alpha = 0f;
				this.gc.mainGUI.openedCreditsList = false;
				this.creditsCanvas.enabled = false;
			}
		}
	}
}
