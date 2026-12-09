using System;
using System.Collections;
using Steamworks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking.Match;
using UnityEngine.UI;

public class MenuButtonHelper : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IComparable<MenuButtonHelper>, IEventSystemHandler
{
	public GameController gc;

	public Selectable selectable;

	public Button button;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public Agent agent;

	public Image image;

	public Text myText;

	public RectTransform buttonEdgesRect;

	public RectTransform myRect;

	public RectTransform myTextRect;

	public static float biggestSize;

	public static bool revertBiggestSize;

	public static float biggestSize2;

	public static bool revertBiggestSize2;

	public bool isItemButton;

	public bool justOpened;

	public bool mouseEnteredSlot;

	public MatchInfoSnapshot myMatch;

	public CSteamID myMatchSteam;

	public string myMatchPassword;

	public string myMatchIpAddress;

	public string myMatchPort;

	public bool isRed;

	public ScrollingMenu scrollingMenu;

	public int scrollingButtonNum;

	public string scrollingButtonType;

	public Unlock scrollingButtonUnlock;

	public bool scrollingHighlighted;

	public InvItem scrollingButtonItem;

	public string scrollingButtonAgentName;

	public string scrollingButtonLevelFeeling;

	public bool isCharacterCreation;

	private Coroutine FindPingCoroutine;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.selectable = base.GetComponent<Selectable>();
		this.button = base.GetComponent<Button>();
		this.image = base.GetComponent<Image>();
		this.myText = base.transform.Find("Text").GetComponent<Text>();
		this.myRect = base.GetComponent<RectTransform>();
		this.myTextRect = this.myText.GetComponent<RectTransform>();
		if (base.transform.parent != null && (base.transform.parent.name == "CharacterCreation" || base.transform.parent.name == "LoadSelection"))
		{
			this.isCharacterCreation = true;
		}
		this.gc.menuButtonHelpersList.Add(this);
	}

	private void Start()
	{
		if (this.mainGUI == null)
		{
			this.mainGUI = this.gc.mainGUI;
		}
		this.agent = this.gc.playerAgent;
		if (this.agent == null)
		{
			base.StartCoroutine(this.GetAgentInitial());
		}
		this.SetupText();
	}

	private IEnumerator GetAgentInitial()
	{
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		this.agent = this.gc.playerAgent;
		yield break;
	}

	private void OnEnable()
	{
		this.agent = this.gc.playerAgent;
	}

	public int CompareTo(MenuButtonHelper otherMenuButtonHelper)
	{
		if (this.gc.menuGUI.multFilter == "PasswordProtected")
		{
			return SteamMatchmaking.GetLobbyData(this.myMatchSteam, "password").CompareTo(SteamMatchmaking.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "password"));
		}
		if (this.gc.menuGUI.multFilter == "NumPlayers")
		{
			return SteamMatchmaking.GetLobbyData(this.myMatchSteam, "curPlayers").CompareTo(SteamMatchmaking.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "curPlayers"));
		}
		if (this.gc.menuGUI.multFilter == "GameName")
		{
			return SteamMatchmaking.GetLobbyData(this.myMatchSteam, "name").CompareTo(SteamMatchmaking.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "name"));
		}
		if (this.gc.menuGUI.multFilter == "HostName")
		{
			return SteamMatchmaking.GetLobbyData(this.myMatchSteam, "hostName").CompareTo(SteamMatchmaking.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "hostName"));
		}
		if (this.gc.menuGUI.multFilter == "LevelName")
		{
			return SteamMatchmaking.GetLobbyData(this.myMatchSteam, "levelName").CompareTo(SteamMatchmaking.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "levelName"));
		}
		if (this.gc.menuGUI.multFilter == "Mutators")
		{
			return SteamMatchmaking.GetLobbyData(this.myMatchSteam, "mutator1").CompareTo(SteamMatchmaking.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "mutator1"));
		}
		if (this.gc.menuGUI.multFilter == "VersionNum")
		{
			return SteamMatchmaking.GetLobbyData(this.myMatchSteam, "version").CompareTo(SteamMatchmaking.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "version"));
		}
		return 0;
	}

	public void FindMatchPing()
	{
		if (this.myMatchIpAddress != string.Empty && this.myMatchIpAddress != null)
		{
			this.FindPingCoroutine = base.StartCoroutine(this.FindMatchPing2());
		}
	}

	private IEnumerator FindMatchPing2()
	{
		Debug.Log("Finding Ping: " + SteamMatchmaking.GetLobbyData(this.myMatchSteam, "hostName") + " - " + this.myMatchIpAddress);
		Ping myPing = new Ping(this.myMatchIpAddress);
		while (!myPing.isDone)
		{
			yield return null;
		}
		Debug.Log(string.Concat(new object[]
		{
			"Match ping: ",
			SteamMatchmaking.GetLobbyData(this.myMatchSteam, "hostName"),
			" - ",
			myPing.time
		}));
		yield break;
	}

	public void PushButton()
	{
		string name = base.name;
		if (name != null)
		{
			if (name == "ItemButton1")
			{
				this.mainGUI.invInterface.PressedItemButton(1);
			}
		}
	}

	public void PressedJoinMatch()
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			this.gc.menuGUI.PressedJoinMatchSteam(this.myMatchSteam, this.myMatchPassword, base.transform.Find("VersionNum").GetComponent<Text>().text);
		}
		else
		{
			this.gc.menuGUI.PressedJoinMatchUnet(this.myMatch, this.myMatchPassword, base.transform.Find("VersionNum").GetComponent<Text>().text);
		}
	}

	public void ChangeLanguage()
	{
		this.SetupText();
	}

	public void SetupText()
	{
		if (this.gc.demoMode)
		{
			if (base.name.Contains("Done"))
			{
				this.myText.text = this.gc.nameDB.GetName("Done", "Interface");
			}
			else if (base.name == "StartNewGame")
			{
				this.myText.text = "Resume Game";
			}
			else if (base.name == "SettingsButton")
			{
				this.myText.text = "Player Leave Game";
			}
			else if (base.name == "ReadThisButton")
			{
				this.myText.text = "Restart Game";
			}
			else if (base.name == "GiveFeedback")
			{
				base.gameObject.SetActive(false);
			}
			else if (base.name == "Quit")
			{
				base.gameObject.SetActive(false);
			}
		}
		else if (base.name.Contains("Done"))
		{
			this.myText.text = this.gc.nameDB.GetName("Done", "Interface");
		}
		else if (base.name.Contains("GoBack"))
		{
			this.myText.text = this.gc.nameDB.GetName("GoBack", "Interface");
		}
		else if (base.name.Contains("ResetDefaults"))
		{
			this.myText.text = this.gc.nameDB.GetName("ResetDefaults", "Interface");
		}
		else if (base.name == "ControlBindingsButton" && this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.myText.text = this.gc.nameDB.GetName("ControlSetup2Button", "Interface");
		}
		else if (base.name == "ControlBindingsButton" && this.gc.playerAgent.controllerType == "Gamepad")
		{
			this.myText.text = this.gc.nameDB.GetName("ControlSetup3Button", "Interface");
		}
		else if (base.name == "ResumeGame" && this.gc.menuGUI.titleScreen)
		{
			this.myText.text = this.gc.nameDB.GetName("ResumeSavedGame", "Interface");
		}
		else if (base.name == "StartNewGame" && this.gc.levelType == "Tutorial")
		{
			this.myText.text = this.gc.nameDB.GetName("SkipTutorial", "Interface");
		}
		else if (base.name == "StartNewGame" && this.gc.cinematic)
		{
			this.myText.text = this.gc.nameDB.GetName("SkipCutscene", "Interface");
		}
		else if (base.name == "StartNewGame" && !this.gc.menuGUI.titleScreen)
		{
			this.myText.text = this.gc.nameDB.GetName("EndGameButton", "Interface");
		}
		else if (base.name == "SettingsButton" && !this.gc.menuGUI.titleScreen)
		{
			this.myText.text = this.gc.nameDB.GetName("QuitToMainMenuButton", "Interface");
		}
		else if (base.name == "ReadThisButton" && !this.gc.menuGUI.titleScreen)
		{
			this.myText.text = this.gc.nameDB.GetName("SettingsButton", "Interface");
		}
		else if (base.name == "HomeBaseButton" && this.gc.freeVersion)
		{
			this.myText.text = this.gc.nameDB.GetName("HomeBaseButton", "Interface") + " (" + this.gc.nameDB.GetName("SteamOnly", "Interface") + ")";
		}
		else if (base.name == "MultiplayerMenuButton" && this.gc.freeVersion)
		{
			this.myText.text = this.gc.nameDB.GetName("MultiplayerMenuButton", "Interface") + " (" + this.gc.nameDB.GetName("SteamOnly", "Interface") + ")";
		}
		else if (base.name == "LevelHostButton" || base.name == "LevelLANButton")
		{
			this.myText.text = this.gc.nameDB.GetName("Level", "Interface");
		}
		else if (base.name == "DailyRunButton" && this.gc.freeVersion)
		{
			this.myText.text = this.gc.nameDB.GetName("DailyRunButton", "Interface") + " (" + this.gc.nameDB.GetName("SteamOnly", "Interface") + ")";
		}
		else if (base.name == "DailyRunLeaderboardsButton")
		{
			this.myText.text = this.gc.nameDB.GetName("Leaderboards", "Interface") + " (" + this.gc.nameDB.GetName("ComingSoon", "Interface") + ")";
		}
		else if (base.name == "StartDailyRunButton")
		{
			this.myText.text = this.gc.nameDB.GetName("StartNewGame", "Interface");
		}
		else if (base.name == "ButtonImagesG1Button")
		{
			this.myText.text = this.gc.nameDB.GetName("ButtonImagesG1Button", "Interface") + " (" + this.gc.nameDB.GetName("Soon", "Interface") + ")";
		}
		else if (base.name == "ButtonImagesG2Button")
		{
			this.myText.text = this.gc.nameDB.GetName("ButtonImagesG2Button", "Interface") + " (" + this.gc.nameDB.GetName("Soon", "Interface") + ")";
		}
		else if (base.name == "ButtonImagesG3Button")
		{
			this.myText.text = this.gc.nameDB.GetName("ButtonImagesG3Button", "Interface") + " (" + this.gc.nameDB.GetName("Soon", "Interface") + ")";
		}
		else if (base.name == "ButtonImagesG4Button")
		{
			this.myText.text = this.gc.nameDB.GetName("ButtonImagesG4Button", "Interface") + " (" + this.gc.nameDB.GetName("Soon", "Interface") + ")";
		}
		else if (base.name == "EnglishButton")
		{
			this.myText.text = "English";
		}
		else if (base.name == "ChineseButton")
		{
			this.myText.text = "中文";
		}
		else if (base.name == "GermanButton")
		{
			this.myText.text = "Deutsch";
		}
		else if (base.name == "SpanishButton")
		{
			this.myText.text = "Español";
		}
		else if (base.name == "BrazilianButton")
		{
			this.myText.text = "Português (Brasil)";
		}
		else if (base.name == "RussianButton")
		{
			this.myText.text = "русский";
		}
		else if (base.name == "FrenchButton")
		{
			this.myText.text = "français";
		}
		else if (base.name == "KoreanButton")
		{
			this.myText.text = "한국어";
		}
		else if (base.name == "ResumeHostMatchButton")
		{
			this.myText.text = this.gc.nameDB.GetName("ResumeGame", "Interface");
		}
		else if (base.name == "ResumeLANHostButton")
		{
			this.myText.text = this.gc.nameDB.GetName("ResumeGame", "Interface");
		}
		else
		{
			this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
		}
	}

	public void OnPointerEnter(PointerEventData data)
	{
		if (!this.gc.audioHandler.JustStartedPlaying(this.gc.playerAgent, "OpenMenu") && !this.gc.audioHandler.JustStartedPlaying(this.gc.playerAgent, "CloseMenu"))
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "MenuMove");
		}
		this.EnteredSlot();
	}

	public void OnPointerExit(PointerEventData data)
	{
		this.ExitSlot();
	}

	public void EnteredSlot()
	{
		if (this.isRed)
		{
			this.image.color = new Color32(197, 0, 94, byte.MaxValue);
		}
		else
		{
			this.image.color = new Color32(60, 56, 204, byte.MaxValue);
		}
		this.mouseEnteredSlot = true;
	}

	public void ExitSlot()
	{
		this.mouseEnteredSlot = false;
	}

	public void TriggerInstructions()
	{
		if (this.agent != null)
		{
			this.agent.mainGUI.menuGUI.MousedOverInstructionText(base.name);
		}
	}

	private void LateUpdate()
	{
		bool flag = false;
		if (this.gc.mainGUI.openedCharacterCreation)
		{
			if (this.gc.mainGUI.characterSelectScript.agent != null && this.gc.mainGUI.characterCreationScript.agent.controllerType == "Gamepad")
			{
				flag = true;
			}
		}
		else if (this.isCharacterCreation)
		{
			return;
		}
		if (this.agent != null)
		{
			if (this.gc.menuGUI.curSelected != null && (this.agent.controllerType == "Gamepad" || flag))
			{
				if (this.gc.menuGUI.curSelected == this.selectable)
				{
					if (this.isRed)
					{
						this.image.color = new Color32(197, 0, 94, byte.MaxValue);
					}
					else
					{
						this.image.color = new Color32(60, 56, 204, byte.MaxValue);
					}
					if (this.agent.controllerType != "Keyboard")
					{
						this.EnteredSlot();
					}
					if (this.gc.playerControl.pressButtonDown("Interact", this.agent) && !GameController.gameController.playerAgent.mainGUI.questSheetScript.canvas.enabled)
					{
						this.PushButton();
					}
				}
				else if (!this.mouseEnteredSlot)
				{
					if (this.isRed)
					{
						this.image.color = new Color32(135, 0, 64, byte.MaxValue);
					}
					else
					{
						this.image.color = new Color32(1, 0, 30, 0);
					}
				}
			}
			else if (!this.mouseEnteredSlot)
			{
				if (this.isRed)
				{
					this.image.color = new Color32(135, 0, 64, byte.MaxValue);
				}
				else
				{
					this.image.color = new Color32(1, 0, 30, 0);
				}
			}
		}
		else
		{
			this.agent = this.gc.playerAgent;
		}
	}
}
