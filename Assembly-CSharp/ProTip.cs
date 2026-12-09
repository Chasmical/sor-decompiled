using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ProTip : MonoBehaviour
{
	private GameController gc;

	private Transform tr;

	public Text myText;

	public float textTimer;

	public Animator animator;

	public bool messageOnScreen;

	public List<string> proTips = new List<string>();

	public List<string> earlyProTips = new List<string>();

	public Text protipEscText;

	public Text protipEscTextJ;

	public Image protipEscImage;

	public bool protipOnScreen;

	public float loadTotal;

	public float loadAmount;

	public bool startingClient;

	public bool noPercentage;

	private Coroutine waitingForHostCoroutine;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.animator = this.tr.GetChild(0).GetComponent<Animator>();
		this.myText = this.tr.GetChild(0).transform.GetChild(0).GetComponent<Text>();
		this.proTips = this.gc.sessionDataBig.proTips;
		this.protipEscText = this.tr.GetChild(0).Find("ProTipEscText").GetComponent<Text>();
		this.protipEscTextJ = this.tr.GetChild(0).Find("ProTipEscTextJ").GetComponent<Text>();
		this.protipEscImage = this.tr.GetChild(0).Find("ProTipEscImage").GetComponent<Image>();
		if (!this.gc.sessionDataBig.finishedEarlyProTips && !this.gc.debugMode)
		{
			this.proTips = this.gc.sessionDataBig.earlyProTips;
		}
		else
		{
			this.proTips = this.gc.sessionDataBig.proTips;
		}
		if (this.proTips == null)
		{
			this.gc.sessionDataBig.earlyProTips = new List<string>();
			this.proTips = this.gc.sessionDataBig.earlyProTips;
		}
	}

	private void Start()
	{
		base.StartCoroutine(this.SetProTipLevelStart());
	}

	public IEnumerator SetProTipLevelStart()
	{
		if (this.gc.sessionDataBig.fanTranslationsOn && this.proTips.Count == 0)
		{
			while (!NameDB.gotFanTranslations)
			{
				yield return null;
			}
			yield return null;
		}
		this.protipOnScreen = true;
		this.SetupProtips();
		if ((this.gc.sessionDataBig.generatingFloorText == string.Empty || this.gc.sessionDataBig.generatingFloorText == null || !this.gc.sessionDataBig.startedGame) && !this.gc.debugMode && !this.gc.levelEditing && !this.gc.wasLevelEditing)
		{
			if (this.gc.sessionDataBig.gameLanguage != string.Empty && this.gc.sessionDataBig.gameLanguage != null && this.gc.sessionDataBig.generatingFloorText == string.Empty && this.gc.consoleVersion)
			{
				this.myText.text = this.gc.nameDB.GetName("Loading", "Interface");
			}
			else
			{
				base.gameObject.SetActive(false);
			}
		}
		else
		{
			base.gameObject.SetActive(true);
			this.myText.text = this.gc.sessionDataBig.generatingFloorText;
			if ((this.gc.multiplayerMode && this.gc.levelType != "HomeBase") || (this.gc.sessionDataBig.proTipText != string.Empty && this.gc.sessionDataBig.proTipText != null))
			{
				this.loadTotal = 8f;
				this.loadAmount = 1f;
				this.IncreaseLoadAmount();
			}
			else
			{
				Text text = this.myText;
				text.text = text.text + "\n\n" + this.gc.sessionDataBig.proTipText;
			}
		}
		if (this.gc.multiplayerMode)
		{
			this.SetupEscText();
		}
		yield break;
	}

	public void SetupProtips()
	{
		if (this.proTips.Count == 0 && !this.gc.sessionDataBig.finishedEarlyProTips && !this.gc.debugMode)
		{
			for (int i = 1; i < 1000; i++)
			{
				string text = "Protip_Early_" + i;
				string name = this.gc.nameDB.GetName(text, "Dialogue");
				if (!name.Contains("E_") && (!this.gc.consoleVersion || !(text == "Protip_Early_4")))
				{
					this.proTips.Add(text);
				}
			}
		}
		if (this.proTips.Count == 0)
		{
			for (int j = 1; j < 1000; j++)
			{
				string text2 = "Protip_" + j;
				string name2 = this.gc.nameDB.GetName(text2, "Dialogue");
				if (!name2.Contains("E_") && (!this.gc.consoleVersion || (!(text2 == "Protip_4") && !(text2 == "Protip_31"))))
				{
					this.proTips.Add(text2);
				}
			}
		}
	}

	public void ClearProTip()
	{
		base.gameObject.SetActive(false);
		this.gc.sessionDataBig.proTipText = string.Empty;
		this.protipEscText.gameObject.SetActive(false);
		this.protipEscTextJ.gameObject.SetActive(false);
		this.protipEscImage.gameObject.SetActive(false);
		this.protipOnScreen = false;
		this.gc.sessionDataBig.generatingFloorText = string.Empty;
		this.gc.sessionDataBig.proTipText = string.Empty;
	}

	public void SetProTipEscText()
	{
		if (this.gc.sessionDataBig.player1Controller == "Keyboard")
		{
			this.gc.sessionDataBig.proTipEscText = this.gc.nameDB.GetName("Esc", "Interface") + " - " + this.gc.nameDB.GetName("Menu", "Interface");
		}
		else
		{
			this.gc.sessionDataBig.proTipEscText = this.gc.nameDB.GetName("Menu", "Interface");
		}
	}

	public void SetupEscText()
	{
		if (this.gc.sessionDataBig.player1Controller == "Keyboard")
		{
			this.protipEscText.text = this.gc.sessionDataBig.proTipEscText;
			this.protipEscText.gameObject.SetActive(true);
		}
		else
		{
			this.protipEscTextJ.text = this.gc.sessionDataBig.proTipEscText;
			this.protipEscTextJ.gameObject.SetActive(true);
			if (!this.gc.debugMode)
			{
				this.protipEscImage.sprite = this.gc.playerControl.buttonBack;
				this.protipEscImage.gameObject.SetActive(true);
			}
		}
	}

	public void IncreaseLoadAmount()
	{
		if (this.waitingForHostCoroutine != null)
		{
			base.StopCoroutine(this.waitingForHostCoroutine);
		}
		if ((this.gc.multiplayerMode && this.gc.levelType != "HomeBase") || (this.gc.sessionDataBig.proTipText != string.Empty && this.gc.sessionDataBig.proTipText != null) || this.gc.levelEditing || this.gc.wasLevelEditing)
		{
			this.loadAmount += 1f;
			this.myText.text = this.gc.sessionDataBig.generatingFloorText;
			if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.gameLanguage == "koreana" || this.gc.sessionDataBig.specialCharacterSizeFitting)
			{
				Text text = this.myText;
				text.text += "\n";
			}
			if (this.gc.levelEditing || this.gc.wasLevelEditing)
			{
				this.myText.text = string.Empty;
			}
			if (this.loadTotal == 0f)
			{
				this.loadTotal = 8f;
			}
			if ((int)(this.loadAmount / this.loadTotal * 100f) > 100 && !this.gc.loadLevel.waitingForCompletedRebuildChangedObjectsOverTime)
			{
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
			}
			else if (this.loadAmount <= 2f && (!this.gc.serverPlayer || this.startingClient) && this.gc.multiplayerMode)
			{
				if (this.startingClient)
				{
					this.waitingForHostCoroutine = base.StartCoroutine(this.WaitingForHost(true));
					this.startingClient = false;
				}
				else
				{
					this.waitingForHostCoroutine = base.StartCoroutine(this.WaitingForHost(false));
				}
			}
			else if (!this.noPercentage)
			{
				if (this.gc.loadLevel.waitingForCompletedRebuildChangedObjectsOverTime)
				{
					Text text2 = this.myText;
					text2.text = text2.text + "\n" + this.gc.nameDB.GetName("WaitingForHost", "Interface");
				}
				else if (this.gc.levelEditing || this.gc.wasLevelEditing)
				{
					Text text3 = this.myText;
					text3.text = text3.text + (int)(this.loadAmount / this.loadTotal * 100f) + "%";
				}
				else
				{
					Text text4 = this.myText;
					string text5 = text4.text;
					text4.text = string.Concat(new object[]
					{
						text5,
						"\n",
						(int)(this.loadAmount / this.loadTotal * 100f),
						"%"
					});
				}
				if (this.gc.sessionDataBig.proTipText != string.Empty && this.gc.sessionDataBig.proTipText != null)
				{
					Text text6 = this.myText;
					text6.text = text6.text + "\n\n" + this.gc.sessionDataBig.proTipText;
				}
			}
		}
	}

	private IEnumerator WaitingForHost(bool isInitial)
	{
		int numDots = 1;
		for (;;)
		{
			if (isInitial)
			{
				this.myText.text = string.Empty;
				Text text = this.myText;
				text.text = text.text + "\n" + this.gc.nameDB.GetName("WaitingForHost", "Interface");
			}
			else
			{
				this.myText.text = this.gc.sessionDataBig.generatingFloorText;
				if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.gameLanguage == "koreana" || this.gc.sessionDataBig.specialCharacterSizeFitting)
				{
					Text text2 = this.myText;
					text2.text += "\n";
				}
				Text text3 = this.myText;
				text3.text = text3.text + "\n" + this.gc.nameDB.GetName("WaitingForHostGenerateFloor", "Interface");
			}
			for (int i = 0; i < numDots; i++)
			{
				Text text4 = this.myText;
				text4.text += ".";
			}
			if (isInitial)
			{
				this.gc.sessionDataBig.generatingFloorText = this.gc.nameDB.GetName("Loading", "Interface");
			}
			else if (this.gc.sessionDataBig.proTipText != string.Empty && this.gc.sessionDataBig.proTipText != null)
			{
				Text text5 = this.myText;
				text5.text = text5.text + "\n\n" + this.gc.sessionDataBig.proTipText;
			}
			numDots++;
			if (numDots == 4)
			{
				numDots = 1;
			}
			yield return new WaitForSeconds(0.5f);
		}
		yield break;
	}

	public IEnumerator SetProTipLevelEnd()
	{
		Debug.Log("SetProTipLevelEnd");
		this.SetActualText();
		Resources.UnloadUnusedAssets();
		yield return null;
		if (!this.gc.multiplayerMode)
		{
			if (this.gc.noSceneChanges && this.gc.awakenedObjects && !this.gc.mustDoSceneChange)
			{
				this.gc.levelTransition.ChangeLevel();
			}
			else
			{
				if (this.gc.mustDoSceneChange)
				{
					this.gc.dialogueBox.gameObject.SetActive(false);
					this.gc.mainGUI.transform.Find("IntroText").gameObject.SetActive(false);
					this.gc.mainGUI.transform.Find("AnimatedLogo").gameObject.SetActive(false);
				}
				SceneManager.LoadSceneAsync("MainGame");
			}
		}
		else
		{
			Debug.Log("Multiplayer Scene Change");
			if (this.gc.serverPlayer)
			{
				this.gc.sessionDataBig.multiplayerMode = true;
				this.gc.networkManagerExtra.WaitForClientsToExitLevel();
			}
			else
			{
				this.gc.sessionDataBig.multiplayerMode = true;
				this.gc.playerAgent.objectMult.CallCmdExitLevel();
			}
		}
		yield break;
	}

	public void SetActualText()
	{
		try
		{
			base.gameObject.SetActive(true);
			this.protipOnScreen = true;
			this.noPercentage = false;
			string text;
			string text2;
			if (this.gc.sessionDataBig.nextLevelType == "HomeBase")
			{
				if (this.gc.demoMode)
				{
					text = "Get Psyched!";
				}
				else if (this.gc.loadLevel.switchLevelMessage == "CoopMode")
				{
					text = this.gc.nameDB.GetName("GeneratingHomeCoop", "Interface") + "\n" + this.gc.nameDB.GetName("Loading", "Interface");
				}
				else if (this.gc.loadLevel.switchLevelMessage == "NoCoop")
				{
					text = this.gc.nameDB.GetName("GeneratingHomeNoCoop", "Interface") + "\n" + this.gc.nameDB.GetName("Loading", "Interface");
				}
				else if (this.gc.loadLevel.switchLevelMessage == "SwitchedToKeyboard")
				{
					text = this.gc.nameDB.GetName("GeneratingHomeKeyboard", "Interface") + "\n" + this.gc.nameDB.GetName("Loading", "Interface");
				}
				else if (this.gc.loadLevel.switchLevelMessage == "SwitchedToGamepad")
				{
					text = this.gc.nameDB.GetName("GeneratingHomeGamepad", "Interface") + "\n" + this.gc.nameDB.GetName("Loading", "Interface");
				}
				else if (this.gc.levelType == "Tutorial")
				{
					text = this.gc.nameDB.GetName("Loading", "Interface");
				}
				else
				{
					text = this.gc.nameDB.GetName("GeneratingHome", "Interface");
					this.noPercentage = true;
				}
				text2 = string.Empty;
			}
			else if (this.gc.sessionDataBig.nextLevelType == "Attract")
			{
				text = "Get Psyched!";
				text2 = string.Empty;
			}
			else if (this.gc.sessionDataBig.nextLevelType == "Tutorial")
			{
				text = this.gc.nameDB.GetName("Loading", "Interface");
				text2 = string.Empty;
			}
			else if (this.gc.loadLevel.quittingToMainMenu)
			{
				text = this.gc.nameDB.GetName("Loading", "Interface");
				text2 = string.Empty;
			}
			else if (!this.gc.sessionDataBig.startedGame && !this.gc.debugMode)
			{
				text = string.Empty;
				text2 = string.Empty;
			}
			else
			{
				if (this.gc.noSceneChanges)
				{
					this.SetupProtips();
				}
				int num = global::UnityEngine.Random.Range(0, this.proTips.Count);
				this.gc.findFloorName();
				text = this.gc.nameDB.GetName("GeneratingFloor", "Interface");
				string name = this.gc.nameDB.GetName("Protip", "Interface");
				if (this.gc.floorNameNum != "0")
				{
					text = text + " " + this.gc.floorNameNum;
				}
				if (this.gc.debugMode)
				{
					text2 = " ";
				}
				else
				{
					try
					{
						text2 = name + ": " + this.gc.nameDB.GetName(this.proTips[num], "Dialogue");
					}
					catch
					{
						text2 = " ";
						this.proTips.Clear();
					}
				}
				try
				{
					this.proTips.Remove(this.proTips[num]);
				}
				catch
				{
				}
				if (this.proTips.Count == 0 && !this.gc.sessionDataBig.finishedEarlyProTips && !this.gc.demoMode && !this.gc.debugMode)
				{
					this.gc.sessionDataBig.finishedEarlyProTips = true;
				}
			}
			this.myText.text = text;
			if (this.gc.sessionDataBig.nextLevelType != "HomeBase" && this.gc.sessionDataBig.nextLevelType != "Tutorial" && !this.gc.loadLevel.quittingToMainMenu)
			{
				if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.gameLanguage == "koreana" || this.gc.sessionDataBig.specialCharacterSizeFitting)
				{
					Text text3 = this.myText;
					text3.text += "\n";
				}
				if (this.gc.levelEditing || this.gc.wasLevelEditing)
				{
					Text text4 = this.myText;
					text4.text += "0%";
				}
				else
				{
					Text text5 = this.myText;
					text5.text += "\n0%";
				}
			}
			if (!this.noPercentage && !this.gc.levelEditing && !this.gc.wasLevelEditing)
			{
				Text text6 = this.myText;
				text6.text += "\n\n";
			}
			Text text7 = this.myText;
			text7.text += text2;
			this.gc.sessionDataBig.generatingFloorText = text;
			this.gc.sessionDataBig.proTipText = text2;
			base.GetComponent<Canvas>().sortingOrder = 9;
			if (this.gc.multiplayerMode)
			{
				this.SetupEscText();
			}
		}
		catch
		{
			this.myText.text = string.Empty;
			Debug.LogError("SetActualText Error");
		}
	}

	private IEnumerator QuitLate()
	{
		yield return null;
		yield return null;
		yield return null;
		yield return null;
		if (this.gc.serverPlayer)
		{
			this.gc.networkManagerExtra.DisconnectEveryone();
		}
		if (this.gc.sessionDataBig.multGameType == "LAN")
		{
			this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultLAN");
		}
		else if (this.gc.serverPlayer)
		{
			this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultHost");
		}
		else
		{
			this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultJoin");
		}
		yield break;
	}

	private void Update()
	{
		if (this.textTimer > 0f)
		{
			this.textTimer -= Time.deltaTime;
			if (this.textTimer <= 0f)
			{
				base.gameObject.SetActive(false);
			}
		}
		if (this.protipOnScreen && this.gc.multiplayerMode)
		{
			try
			{
				if (Input.GetKeyDown(KeyCode.Escape) || this.gc.playerControl.rewiredPlayer[0].GetButtonDown("StatsJ"))
				{
					base.StartCoroutine(this.QuitLate());
				}
			}
			catch
			{
			}
		}
	}
}
