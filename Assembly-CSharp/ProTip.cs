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
		if ((this.gc.sessionDataBig.generatingFloorText == string.Empty || this.gc.sessionDataBig.generatingFloorText == null || !this.gc.sessionDataBig.startedGame) && !this.gc.debugMode)
		{
			base.gameObject.SetActive(false);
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
				if (!name.Contains("E_"))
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
				if (!name2.Contains("E_"))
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
				this.protipEscImage.gameObject.SetActive(true);
			}
		}
	}

	public void IncreaseLoadAmount()
	{
		if ((this.gc.multiplayerMode && this.gc.levelType != "HomeBase") || (this.gc.sessionDataBig.proTipText != string.Empty && this.gc.sessionDataBig.proTipText != null))
		{
			this.loadAmount += 1f;
			this.myText.text = this.gc.sessionDataBig.generatingFloorText;
			if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.gameLanguage == "koreana" || this.gc.sessionDataBig.specialCharacterSizeFitting)
			{
				Text text = this.myText;
				text.text += "\n";
			}
			if (this.loadTotal == 0f)
			{
				this.loadTotal = 8f;
			}
			Text text2 = this.myText;
			string text3 = text2.text;
			text2.text = string.Concat(new object[]
			{
				text3,
				"\n",
				(int)(this.loadAmount / this.loadTotal * 100f),
				"%"
			});
			if (this.gc.sessionDataBig.proTipText != string.Empty && this.gc.sessionDataBig.proTipText != null)
			{
				Text text4 = this.myText;
				text4.text = text4.text + "\n\n" + this.gc.sessionDataBig.proTipText;
			}
		}
	}

	public IEnumerator SetProTipLevelEnd()
	{
		Debug.Log("SetProTipLevelEnd");
		base.gameObject.SetActive(true);
		this.protipOnScreen = true;
		string generatingFloorText;
		string proTipText;
		if (this.gc.sessionDataBig.nextLevelType == "HomeBase")
		{
			if (this.gc.demoMode)
			{
				generatingFloorText = "Get Psyched!";
			}
			else if (this.gc.loadLevel.switchLevelMessage == "CoopMode")
			{
				generatingFloorText = this.gc.nameDB.GetName("GeneratingHomeCoop", "Interface");
			}
			else if (this.gc.loadLevel.switchLevelMessage == "NoCoop")
			{
				generatingFloorText = this.gc.nameDB.GetName("GeneratingHomeNoCoop", "Interface");
			}
			else if (this.gc.loadLevel.switchLevelMessage == "SwitchedToKeyboard")
			{
				generatingFloorText = this.gc.nameDB.GetName("GeneratingHomeKeyboard", "Interface");
			}
			else if (this.gc.loadLevel.switchLevelMessage == "SwitchedToGamepad")
			{
				generatingFloorText = this.gc.nameDB.GetName("GeneratingHomeGamepad", "Interface");
			}
			else if (this.gc.levelType == "Tutorial")
			{
				generatingFloorText = this.gc.nameDB.GetName("GeneratingHomeFromTutorial", "Interface");
			}
			else
			{
				generatingFloorText = this.gc.nameDB.GetName("GeneratingHome", "Interface");
			}
			proTipText = string.Empty;
		}
		else if (this.gc.sessionDataBig.nextLevelType == "Attract")
		{
			generatingFloorText = "Get Psyched!";
			proTipText = string.Empty;
		}
		else if (this.gc.sessionDataBig.nextLevelType == "Tutorial")
		{
			generatingFloorText = string.Empty;
			proTipText = string.Empty;
		}
		else if (!this.gc.sessionDataBig.startedGame && !this.gc.debugMode)
		{
			generatingFloorText = string.Empty;
			proTipText = string.Empty;
		}
		else
		{
			if (this.gc.noSceneChanges)
			{
				this.SetupProtips();
			}
			int num = global::UnityEngine.Random.Range(0, this.proTips.Count);
			this.gc.findFloorName();
			generatingFloorText = this.gc.nameDB.GetName("GeneratingFloor", "Interface");
			string name = this.gc.nameDB.GetName("Protip", "Interface");
			if (this.gc.floorNameNum != "0")
			{
				generatingFloorText = generatingFloorText + " " + this.gc.floorNameNum;
			}
			if (this.gc.debugMode)
			{
				proTipText = " ";
			}
			else
			{
				try
				{
					proTipText = name + ": " + this.gc.nameDB.GetName(this.proTips[num], "Dialogue");
				}
				catch
				{
					proTipText = " ";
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
		this.myText.text = generatingFloorText;
		if (this.gc.sessionDataBig.nextLevelType != "HomeBase" && this.gc.sessionDataBig.nextLevelType != "Tutorial")
		{
			if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.gameLanguage == "koreana" || this.gc.sessionDataBig.specialCharacterSizeFitting)
			{
				Text text = this.myText;
				text.text += "\n";
			}
			Text text2 = this.myText;
			text2.text += "\n0%";
		}
		Text text3 = this.myText;
		text3.text = text3.text + "\n\n" + proTipText;
		this.gc.sessionDataBig.generatingFloorText = generatingFloorText;
		this.gc.sessionDataBig.proTipText = proTipText;
		base.GetComponent<Canvas>().sortingOrder = 9;
		if (this.gc.multiplayerMode)
		{
			this.SetupEscText();
		}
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

	private IEnumerator QuitLate()
	{
		yield return null;
		yield return null;
		yield return null;
		yield return null;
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
		if (this.protipOnScreen && this.gc.multiplayerMode && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Joystick1Button6)))
		{
			base.StartCoroutine(this.QuitLate());
		}
	}
}
