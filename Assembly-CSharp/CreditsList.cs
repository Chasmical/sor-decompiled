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
			this.instructionText.gameObject.SetActive(true);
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
			this.instructionText.gameObject.SetActive(true);
			this.instructionText1.text = this.gc.nameDB.GetName("ScrollFaster", "Interface");
			Vector3 localPosition2 = this.instructionText1.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(0f, localPosition2.y, localPosition2.z);
			this.instructionTextImage1.gameObject.SetActive(true);
		}
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
		}
		this.myText.text = "Line\nLine\nLine\nLine\nLine\nLine\nLine\nLine\nLine\nLine\nLine\nLine\nLine\nLine\nLine\n";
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
		while (this.rollingCredits)
		{
			float newY = this.textTr.localPosition.y + this.textSpeed * Time.deltaTime;
			this.textTr.localPosition = new Vector3(this.textTr.localPosition.x, newY, this.textTr.localPosition.z);
			if (this.textTr.localPosition.y > -500f && this.gc.ending.endingState > 0)
			{
				this.rollingCredits = false;
			}
			else
			{
				yield return null;
			}
		}
		this.gc.mainGUI.HideCreditsList();
		this.gc.ending.CreditsFinished();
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
			if (this.gc.playerControl.rewiredPlayer[0].GetButton("InteractK") || this.gc.playerControl.rewiredPlayer[0].GetButton("InteractJ"))
			{
				this.textSpeed = 400f;
			}
			else
			{
				this.textSpeed = 80f;
			}
		}
		else if (this.gc.mainGUI.openedCreditsList && this.creditsCanvasGroup.alpha > 0f)
		{
			this.creditsCanvasGroup.alpha -= Time.deltaTime;
			if (this.creditsCanvasGroup.alpha <= 0f)
			{
				this.creditsCanvasGroup.alpha = 0f;
				this.gc.mainGUI.openedCreditsList = false;
				this.creditsCanvas.enabled = false;
			}
		}
	}
}
