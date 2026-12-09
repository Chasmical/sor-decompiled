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
		this.myText.text = "";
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
		if (!(this.gc.sessionDataBig.gameLanguage == "schinese"))
		{
			bool specialCharacterSizeFitting = this.gc.sessionDataBig.specialCharacterSizeFitting;
		}
		this.myText.text = this.GetCreditsList();
	}

	public string GetCreditsList()
	{
		string text = "<color=cyan>- STREETS OF ROGUE -</color>";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("GameDevelopment", "Interface") + "</color>";
		text += "\nMatt Dabrowski";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("MusicAndSoundDesign", "Interface") + "</color>";
		text += "\nCraig Barnes";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("EnvironmentalArt", "Interface") + "</color>";
		text += "\nMatthew Weekes";
		text += "\n\n\n<color=lime>- tinyBuild -</color>";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("CEO", "Interface") + "</color>";
		text += "\nAlex Nichiporchik";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("COO", "Interface") + "</color>";
		text += "\nLuke Burtis";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("CTO", "Interface") + "</color>";
		text += "\nJohn Comes";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("CreativeDirector", "Interface") + "</color>";
		text += "\nTom Brien";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("PublicRelationsDirector", "Interface") + "</color>";
		text += "\nYulia Vakhrusheva";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("DirectorOfMarketing", "Interface") + "</color>";
		text += "\nMichael Kuzmin";
		text += "\n\n<color=yellow>Jon Carnage</color>";
		text += "\nJon Carnage";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("HRAccountingDirector", "Interface") + "</color>";
		text += "\nAntonio Assenza";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("ExecutiveProducer", "Interface") + "</color>";
		text += "\nAndrei Podoprigora";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("SeniorProducer", "Interface") + "</color>";
		text += "\nMike Rafiienko";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("AssociateProducer", "Interface") + "</color>";
		text += "\nChris Lavina";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("AudioProducer", "Interface") + "</color>";
		text += "\nRessa Schwarzwald";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("VideoProducer", "Interface") + "</color>";
		text += "\nIgor Surov";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("PortingProducer", "Interface") + "</color>";
		text += "\nQuinten Alflen";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("PortingDevelopers", "Interface") + "</color>";
		text += "\nWytze de Groot";
		text += "\nNicky van de Groep";
		text += "\nMarcel Missler";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("CommunityManagers", "Interface") + "</color>";
		text += "\nKeith Muelas";
		text += "\nDaniel Lyozov";
		text += "\nLucas Fernandes";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("QualityAssurance", "Interface") + "</color>";
		text += "\nEsteban Johnson-Vindiola";
		text += "\nShe'Bria Heidelberg";
		text += "\nDiederik Vastenhout";
		text += "\nFloris Vastenhout";
		text += "\n\n\n<color=lime>- PlayEveryWare -</color>";
		text = text + "\n\n<color=yellow>" + this.gc.nameDB.GetName("ConsoleDevelopment", "Interface") + "</color>";
		text += "\nCallie Hendrix";
		text += "\nConor Maloney";
		text += "\nDominic Laurenti";
		text += "\nEvan Teichgraeber";
		text += "\nJason Jorgenson";
		text += "\nMatthew Endsley";
		text += "\nRyan Meyer";
		text += "\nThomas O'Connor";
		text += "\n\n\n<color=lime>- Discord -</color>";
		text += "\n\n<color=yellow>Community Manager</color>";
		text += "\nAlette - @CSomeoneH";
		text += "\n\n<color=yellow>Community Moderators</color>";
		text += "\nBen - @uwumacaronitime";
		text += "\nFinn - @plaguedoccy";
		text += "\nCatalin - @shotshock";
		text += "\nGonçalo - @OxyTheMoron";
		text += "\nMohammed - @Sikorz";
		text += "\n@Bonzaibier";
		text += "\n@Eroing";
		text += "\n@aFranchCoder";
		bool flag = false;
		bool consoleVersion = this.gc.consoleVersion;
		if (!this.gc.consoleVersion || this.gc.sessionDataBig.gameLanguage == "english" || flag)
		{
			text = text + "\n\n\n<color=lime>- " + this.gc.nameDB.GetName("SpecialThanks", "Interface") + " -</color>";
			text += "\n\nLauren, my muse";
			text += "\n\nIndiecade, for featuring Streets of Rogue at their GameTasting event at IndieCade 2015";
			text += "\n\nIndie Megabooth, for featuring Streets of Rogue at GDC 2016";
			text += "\n\nTaco Bell and Dean Forthun, for showing my game at TwitchCon 2016, and providing me with sustenance and brain fuel";
			text += "\n\nAlienware, for the fancy free laptop with blinky lights";
			text += "\n\nRazer, for all the fancy sleek peripherals with blinky lights";
			text += "\n\nGamePedia, for getting my wiki started";
			text += "\n\nAnd of course, a MASSIVE thanks to the many fans who have provided me with feedback on Streets of Rogue during its years of development.  The game could not exist without you.";
		}
		return text;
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
		this.myText.text = this.GetCreditsList();
		Text text = this.myText;
		text.text += "\n";
		this.creditsCanvasGroup.alpha = 0f;
		this.rollingCredits = true;
		RectTransform myRectTransform = this.textTr.GetComponent<RectTransform>();
		while (this.rollingCredits)
		{
			float num = this.textTr.localPosition.y + this.textSpeed * Time.deltaTime;
			this.textTr.localPosition = new Vector3(this.textTr.localPosition.x, num, this.textTr.localPosition.z);
			if ((myRectTransform.localPosition.y - myRectTransform.sizeDelta.y / 2f > 540f && this.gc.ending.endingState > 0) || !this.gc.loadComplete || this.gc.levelTransitioning)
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
		if (!this.rollingCredits)
		{
			if (this.gc.mainGUI.openedCreditsList && this.creditsCanvasGroup.alpha > 0f)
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
			return;
		}
		if (this.creditsCanvasGroup.alpha < 1f)
		{
			this.creditsCanvasGroup.alpha += Time.deltaTime;
			if (this.creditsCanvasGroup.alpha >= 1f)
			{
				this.creditsCanvasGroup.alpha = 1f;
			}
		}
		if ((this.gc.playerControl.rewiredPlayer[0].GetButton("InteractK") || this.gc.playerControl.rewiredPlayer[0].GetButton("InteractJ") || this.gc.playerControl.rewiredPlayer[0].GetButton("ExtraInfo")) && !this.gc.menuGUI.onMenu && !this.gc.chatLog.chatting)
		{
			this.textSpeed = 360f;
			return;
		}
		this.textSpeed = 60f;
	}
}
