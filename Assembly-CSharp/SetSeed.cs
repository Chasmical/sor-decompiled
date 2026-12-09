using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SetSeed : MonoBehaviour
{
	public GameController gc;

	public Text myText;

	public PlayfieldObject otherObject;

	public RectTransform rectTransform;

	public Agent agent;

	private Image backgroundImage;

	private Image panelEdges;

	private Vector2 backgroundImageSize;

	private Vector2 panelEdgesSize;

	private Vector2 backgroundImagePos;

	private Vector2 textPos;

	private Vector2 textPivot;

	private Vector2 panelEdgesPos;

	private Vector2 originalPos;

	public InputField setSeedInputField;

	public MainGUI myMainGUI;

	private Text instructionText1;

	private Text instructionText2;

	private Image instructionTextImage1;

	private Image instructionTextImage2;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.myText = base.transform.Find("Text").GetComponent<Text>();
		this.myText.text = string.Empty;
		this.setSeedInputField = base.transform.Find("SetSeedEntryField").GetComponent<InputField>();
		this.backgroundImage = base.transform.Find("Background").GetComponent<Image>();
		this.panelEdges = base.transform.Find("PanelEdges").GetComponent<Image>();
		this.backgroundImageSize = this.backgroundImage.GetComponent<RectTransform>().sizeDelta;
		this.panelEdgesSize = this.panelEdges.GetComponent<RectTransform>().sizeDelta;
		this.backgroundImagePos = this.backgroundImage.GetComponent<RectTransform>().localPosition;
		this.textPos = this.myText.transform.localPosition;
		this.textPivot = this.myText.GetComponent<RectTransform>().pivot;
		this.backgroundImagePos = this.backgroundImage.rectTransform.localPosition;
		this.panelEdgesPos = this.panelEdges.rectTransform.localPosition;
		this.originalPos = base.transform.localPosition;
		this.instructionText1 = base.transform.Find("InstructionText").transform.Find("InstructionText1").GetComponent<Text>();
		this.instructionText2 = base.transform.Find("InstructionText").transform.Find("InstructionText2").GetComponent<Text>();
		this.instructionTextImage1 = base.transform.Find("InstructionText").transform.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage2 = base.transform.Find("InstructionText").transform.Find("InstructionTextImage2").GetComponent<Image>();
	}

	public void RealStart()
	{
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
		this.myText.text = string.Empty;
		this.myText = base.transform.Find("Text").GetComponent<Text>();
		this.backgroundImage.GetComponent<RectTransform>().sizeDelta = this.backgroundImageSize;
		this.panelEdges.GetComponent<RectTransform>().sizeDelta = this.panelEdgesSize;
		this.backgroundImage.GetComponent<RectTransform>().localPosition = this.backgroundImagePos;
		this.myText.transform.localPosition = this.textPos;
		this.myText.GetComponent<RectTransform>().pivot = this.textPivot;
		this.backgroundImage.rectTransform.localPosition = this.backgroundImagePos;
		this.panelEdges.rectTransform.localPosition = this.panelEdgesPos;
		base.transform.localPosition = this.originalPos;
		this.myText.text = this.gc.nameDB.GetName("SetSeedInstr", "Interface");
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			this.myText.resizeTextForBestFit = false;
		}
	}

	public void FinishedEntry()
	{
		this.myMainGUI.HideSetSeed();
	}

	public void RealStartB()
	{
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
	}

	public IEnumerator SetSeedCoroutine()
	{
		if (this.gc.consoleVersion)
		{
			base.transform.Find("InstructionText").gameObject.SetActive(true);
			this.instructionText1.text = this.gc.nameDB.GetName("SetSeed", "Interface");
			this.instructionText2.text = this.gc.nameDB.GetName("Close", "Interface");
			this.instructionTextImage1.sprite = this.gc.playerControl.buttonA;
			this.instructionTextImage2.sprite = this.gc.playerControl.buttonB;
		}
		else
		{
			base.transform.Find("InstructionText").gameObject.SetActive(false);
		}
		bool justStarted = true;
		while (this.gc.mainGUI.openedSetSeed)
		{
			if (this.gc.playerControl.pressButtonDown("UISubmit", this.gc.playerAgent) && !justStarted)
			{
				this.gc.menuGUI.virtualKeyboardType = "SetSeed";
				this.gc.menuGUI.AccessVirtualKeyboard();
			}
			justStarted = false;
			yield return null;
		}
		yield break;
	}

	public void TextChanged()
	{
		if (this.gc.linuxVersion)
		{
			this.setSeedInputField.text = this.gc.linuxFixString(this.setSeedInputField.text);
		}
	}
}
