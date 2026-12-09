using System;
using System.Collections;
using Epic.OnlineServices.Lobby;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonHelper : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IComparable<MenuButtonHelper>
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

	public ulong myMatchSteam;

	public LobbyDetails lobbyDetailsEos;

	public int myMatchConsoleID;

	public string myMatchPassword;

	public string myMatchVersionNum;

	public string myLobbyID;

	public ulong myHostID;

	public string myMatchIpAddress;

	public string myMatchPort;

	public string myCustomContent;

	public bool isRed;

	public ScrollingMenu scrollingMenu;

	public int scrollingButtonNum;

	public string scrollingButtonType;

	public Unlock scrollingButtonUnlock;

	public bool scrollingHighlighted;

	public InvItem scrollingButtonItem;

	public Trait scrollingButtonTrait;

	public string scrollingButtonAgentName;

	public string scrollingButtonConfigName;

	public string scrollingButtonLevelFeeling;

	public bool isCharacterCreation;

	public bool isChunkPack;

	public bool downloadsDir;

	public CampaignData campaignData;

	public ChunkPackData chunkPackData;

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
		this.mouseEnteredSlot = false;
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
		while (this.gc.playerAgent.name == "TempPlayerAgent")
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
			if (this.gc.consoleVersion)
			{
				return this.gc.consoleFunctions.GetLobbyData(this.myMatchConsoleID, "password").CompareTo(this.gc.consoleFunctions.GetLobbyData(otherMenuButtonHelper.myMatchConsoleID, "password"));
			}
			return base.transform.Find("PasswordProtected").GetComponent<Text>().text.CompareTo(otherMenuButtonHelper.transform.Find("PasswordProtected").GetComponent<Text>().text);
		}
		else if (this.gc.menuGUI.multFilter == "Friends")
		{
			if (this.gc.consoleFunctions.LobbyHasFriends(this.myMatchConsoleID) > this.gc.consoleFunctions.LobbyHasFriends(otherMenuButtonHelper.myMatchConsoleID))
			{
				return 0;
			}
			return 1;
		}
		else if (this.gc.menuGUI.multFilter == "NumPlayers")
		{
			if (this.gc.consoleVersion)
			{
				return this.gc.consoleFunctions.GetLobbyData(this.myMatchConsoleID, "curPlayers").CompareTo(this.gc.consoleFunctions.GetLobbyData(otherMenuButtonHelper.myMatchConsoleID, "curPlayers"));
			}
			return base.transform.Find("NumPlayers").GetComponent<Text>().text.CompareTo(otherMenuButtonHelper.transform.Find("NumPlayers").GetComponent<Text>().text);
		}
		else if (this.gc.menuGUI.multFilter == "GameName")
		{
			if (this.gc.consoleVersion)
			{
				return this.gc.consoleFunctions.GetLobbyData(this.myMatchConsoleID, "name").CompareTo(this.gc.consoleFunctions.GetLobbyData(otherMenuButtonHelper.myMatchConsoleID, "name"));
			}
			return base.transform.Find("GameName").GetComponent<Text>().text.CompareTo(otherMenuButtonHelper.transform.Find("GameName").GetComponent<Text>().text);
		}
		else if (this.gc.menuGUI.multFilter == "HostName")
		{
			if (this.gc.consoleVersion)
			{
				return this.gc.consoleFunctions.GetLobbyData(this.myMatchConsoleID, "hostName").CompareTo(this.gc.consoleFunctions.GetLobbyData(otherMenuButtonHelper.myMatchConsoleID, "hostName"));
			}
			return base.transform.Find("HostName").GetComponent<Text>().text.CompareTo(otherMenuButtonHelper.transform.Find("HostName").GetComponent<Text>().text);
		}
		else if (this.gc.menuGUI.multFilter == "LevelName")
		{
			if (this.gc.consoleVersion)
			{
				return this.gc.consoleFunctions.GetLobbyData(this.myMatchConsoleID, "levelName").CompareTo(this.gc.consoleFunctions.GetLobbyData(otherMenuButtonHelper.myMatchConsoleID, "levelName"));
			}
			return this.gc.steamGog.GetLobbyData(this.myMatchSteam, "levelName").CompareTo(this.gc.steamGog.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "levelName"));
		}
		else if (this.gc.menuGUI.multFilter == "Mutators")
		{
			if (this.gc.consoleVersion)
			{
				return this.gc.consoleFunctions.GetLobbyData(this.myMatchConsoleID, "mutator1").CompareTo(this.gc.consoleFunctions.GetLobbyData(otherMenuButtonHelper.myMatchConsoleID, "mutator1"));
			}
			return this.gc.steamGog.GetLobbyData(this.myMatchSteam, "mutator1").CompareTo(this.gc.steamGog.GetLobbyData(otherMenuButtonHelper.myMatchSteam, "mutator1"));
		}
		else
		{
			if (!(this.gc.menuGUI.multFilter == "VersionNum"))
			{
				return 0;
			}
			if (this.gc.consoleVersion)
			{
				return this.gc.consoleFunctions.GetLobbyData(this.myMatchConsoleID, "version").CompareTo(this.gc.consoleFunctions.GetLobbyData(otherMenuButtonHelper.myMatchConsoleID, "version"));
			}
			if (this.gc.usingGalaxy && !this.gc.usingUWP && !this.gc.usingGDK && !this.gc.usingUNetMatchmaking)
			{
				return this.gc.steamGog.GetPingWith(this.myMatchSteam).CompareTo(this.gc.steamGog.GetPingWith(otherMenuButtonHelper.myMatchSteam));
			}
			return base.transform.Find("VersionNum").GetComponent<Text>().text.CompareTo(otherMenuButtonHelper.transform.Find("VersionNum").GetComponent<Text>().text);
		}
	}

	public void FindMatchPing()
	{
		if (this.myMatchIpAddress != "" && this.myMatchIpAddress != null)
		{
			this.FindPingCoroutine = base.StartCoroutine(this.FindMatchPing2());
		}
	}

	private IEnumerator FindMatchPing2()
	{
		Ping myPing = new Ping(this.myMatchIpAddress);
		while (!myPing.isDone)
		{
			yield return null;
		}
		yield break;
	}

	public void PushButton()
	{
		if (base.name == "ItemButton1")
		{
			this.mainGUI.invInterface.PressedItemButton(1);
		}
	}

	public void PressedJoinMatch()
	{
		if (this.gc.consoleVersion)
		{
			this.gc.menuGUI.PressedJoinMatchConsole(this.myMatchConsoleID, this.myMatchPassword, base.transform.Find("VersionNum").GetComponent<Text>().text);
			return;
		}
		if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUNetMatchmaking)
		{
			if (this.gc.usingGalaxy)
			{
				this.gc.menuGUI.PressedJoinMatchSteam(this.myMatchSteam, this.myMatchPassword, this.gc.steamGog.GetLobbyData(this.myMatchSteam, "version"), this.myCustomContent);
				return;
			}
			this.gc.menuGUI.PressedJoinMatchSteam(this.myMatchSteam, this.myMatchPassword, base.transform.Find("VersionNum").GetComponent<Text>().text, this.myCustomContent);
			return;
		}
		else
		{
			if (true)
			{
				this.gc.menuGUI.PressedJoinMatchEos(this.lobbyDetailsEos, this.myMatchPassword, base.transform.Find("VersionNum").GetComponent<Text>().text, this.myCustomContent);
				return;
			}
			this.gc.menuGUI.PressedJoinMatchUnet(this.myMatch, this.myMatchPassword, base.transform.Find("VersionNum").GetComponent<Text>().text, this.myCustomContent, this.myLobbyID, this.myHostID);
			return;
		}
	}

	public void PressedLoadCampaign()
	{
		CampaignData campaignData = this.gc.menuGUI.LoadFileCampaign(base.transform.Find("CampaignName").GetComponent<Text>().text, this.downloadsDir);
		this.gc.menuGUI.PressedLoadCampaignReal(campaignData);
	}

	public void PressedLoadChunkPack()
	{
		ChunkPackData chunkPackData = this.gc.menuGUI.LoadFileChunkPack(base.transform.Find("ChunkPackName").GetComponent<Text>().text, this.downloadsDir);
		this.gc.menuGUI.PressedLoadChunkPackReal(chunkPackData);
	}

	public void ChangeLanguage()
	{
		this.SetupText();
	}

	public void SetupText()
	{
		if (!this.gc.nameDB.setupNameDB)
		{
			this.gc.StartCoroutine(this.SetupText2());
			return;
		}
		this.SetupText3();
	}

	public IEnumerator SetupText2()
	{
		while (!this.gc.nameDB.setupNameDB)
		{
			yield return null;
		}
		this.SetupText3();
		yield break;
	}

	public void SetupText3()
	{
		if (this.gc.demoMode)
		{
			if (base.name.Contains("Done"))
			{
				this.myText.text = this.gc.nameDB.GetName("Done", "Interface");
				return;
			}
			if (base.name == "StartNewGame")
			{
				this.myText.text = "Resume Game";
				return;
			}
			if (base.name == "SettingsButton")
			{
				this.myText.text = "Player Leave Game";
				return;
			}
			if (base.name == "ReadThisButton")
			{
				this.myText.text = "Restart Game";
				return;
			}
			if (base.name == "GiveFeedback")
			{
				base.gameObject.SetActive(false);
				return;
			}
			if (base.name == "Quit")
			{
				base.gameObject.SetActive(false);
				return;
			}
		}
		else
		{
			if (base.name.Contains("Done"))
			{
				this.myText.text = this.gc.nameDB.GetName("Done", "Interface");
				return;
			}
			if (base.name.Contains("GoBack"))
			{
				this.myText.text = this.gc.nameDB.GetName("GoBack", "Interface");
				return;
			}
			if (base.name.Contains("ResetDefaults"))
			{
				this.myText.text = this.gc.nameDB.GetName("ResetDefaults", "Interface");
				return;
			}
			if (base.name == "ControlBindingsButton" && this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.myText.text = this.gc.nameDB.GetName("ControlSetup2Button", "Interface");
				return;
			}
			if (base.name == "ControlBindingsButton" && this.gc.playerAgent.controllerType == "Gamepad")
			{
				this.myText.text = this.gc.nameDB.GetName("ControlSetup3Button", "Interface");
				return;
			}
			if (base.name == "ResumeGame" && this.gc.menuGUI.titleScreen)
			{
				this.myText.text = this.gc.nameDB.GetName("ResumeSavedGame", "Interface");
				return;
			}
			if (base.name == "StartNewGame" && this.gc.levelType == "Tutorial")
			{
				this.myText.text = this.gc.nameDB.GetName("SkipTutorial", "Interface");
				return;
			}
			if (base.name == "StartNewGame" && this.gc.cinematic && this.gc.cinematics.currentCinematic == "Ending")
			{
				this.myText.text = this.gc.nameDB.GetName("SkipEnding", "Interface");
				return;
			}
			if (base.name == "StartNewGame" && !this.gc.menuGUI.titleScreen)
			{
				this.myText.text = this.gc.nameDB.GetName("EndGameButton", "Interface");
				return;
			}
			if (base.name == "SettingsButton" && !this.gc.menuGUI.titleScreen)
			{
				this.myText.text = this.gc.nameDB.GetName("QuitToMainMenuButton", "Interface");
				return;
			}
			if (base.name == "ReadThisButton" && !this.gc.menuGUI.titleScreen)
			{
				this.myText.text = this.gc.nameDB.GetName("SettingsButton", "Interface");
				return;
			}
			if (base.name == "ReadThisButton" && !this.gc.freeVersion)
			{
				this.myText.text = this.gc.nameDB.GetName("GameCredits", "Interface");
				return;
			}
			if (base.name == "GiveFeedback" && this.gc.xboxVersion)
			{
				string userName = this.gc.consoleFunctions.GetUserName();
				if (userName != "")
				{
					this.myText.text = userName;
					return;
				}
				if (this.gc.menuGUI.titleScreen)
				{
					this.myText.text = this.gc.nameDB.GetName("ChangeUser", "Interface");
					return;
				}
				this.myText.text = "";
				return;
			}
			else if (base.name == "MultCustomContentMenuButton")
			{
				if (!this.gc.allowLevelEditor)
				{
					Text text = this.myText;
					text.text = text.text + " (" + this.gc.nameDB.GetName("Soon", "Interface") + ")";
					return;
				}
				if (this.gc.sessionDataBig.multCampaignData != null || this.gc.sessionDataBig.multChunkPackData != null)
				{
					this.myText.text = this.gc.nameDB.GetName("RemoveCustomContent", "Interface");
					return;
				}
				this.myText.text = this.gc.nameDB.GetName("MultCustomContentMenuButton", "Interface");
				return;
			}
			else
			{
				if (base.name == "HomeBaseButton" && this.gc.freeVersion)
				{
					this.myText.text = this.gc.nameDB.GetName("HomeBaseButton", "Interface") + " (" + this.gc.nameDB.GetName("SteamOnly", "Interface") + ")";
					return;
				}
				if (base.name == "MultiplayerMenuButton" && this.gc.freeVersion)
				{
					this.myText.text = this.gc.nameDB.GetName("MultiplayerMenuButton", "Interface") + " (" + this.gc.nameDB.GetName("SteamOnly", "Interface") + ")";
					return;
				}
				if (base.name == "LevelHostButton" || base.name == "LevelLANButton")
				{
					this.myText.text = this.gc.nameDB.GetName("Level", "Interface");
					return;
				}
				if (base.name == "DailyRunButton" && this.gc.freeVersion)
				{
					this.myText.text = this.gc.nameDB.GetName("DailyRunButton", "Interface") + " (" + this.gc.nameDB.GetName("SteamOnly", "Interface") + ")";
					return;
				}
				if (base.name == "DailyRunLeaderboardsButton")
				{
					this.myText.text = this.gc.nameDB.GetName("Leaderboards", "Interface") + " (" + this.gc.nameDB.GetName("ComingSoon", "Interface") + ")";
					return;
				}
				if (base.name == "StartDailyRunButton")
				{
					this.myText.text = this.gc.nameDB.GetName("StartNewGame", "Interface");
					return;
				}
				if (base.name == "CameraSpeedG1Button")
				{
					if (this.gc.ps4Version || this.gc.switchVersion)
					{
						this.myText.text = this.gc.nameDB.GetName("CameraSpeedB1Button", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					return;
				}
				else if (base.name == "CameraSpeedG2Button")
				{
					if (this.gc.ps4Version || this.gc.switchVersion)
					{
						this.myText.text = this.gc.nameDB.GetName("CameraSpeedB2Button", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					return;
				}
				else if (base.name == "CameraSpeedG3Button")
				{
					if (this.gc.ps4Version || this.gc.switchVersion)
					{
						this.myText.text = this.gc.nameDB.GetName("CameraSpeedB3Button", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					return;
				}
				else if (base.name == "CameraSpeedG4Button")
				{
					if (this.gc.ps4Version || this.gc.switchVersion)
					{
						this.myText.text = this.gc.nameDB.GetName("CameraSpeedB4Button", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					return;
				}
				else if (base.name == "VibrationG1Button")
				{
					if (this.gc.ps4Version || this.gc.switchVersion)
					{
						this.myText.text = this.gc.nameDB.GetName("VibrationB1Button", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					return;
				}
				else if (base.name == "VibrationG2Button")
				{
					if (this.gc.ps4Version || this.gc.switchVersion)
					{
						this.myText.text = this.gc.nameDB.GetName("VibrationB2Button", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					return;
				}
				else if (base.name == "VibrationG3Button")
				{
					if (this.gc.ps4Version || this.gc.switchVersion)
					{
						this.myText.text = this.gc.nameDB.GetName("VibrationB3Button", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					return;
				}
				else if (base.name == "VibrationG4Button")
				{
					if (this.gc.ps4Version || this.gc.switchVersion)
					{
						this.myText.text = this.gc.nameDB.GetName("VibrationB4Button", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					return;
				}
				else if (base.name == "CustomContentMenuButton")
				{
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
					if (!this.gc.allowLevelEditor)
					{
						Text text2 = this.myText;
						text2.text = text2.text + " (" + this.gc.nameDB.GetName("Soon", "Interface") + ")";
						return;
					}
				}
				else
				{
					if (base.name == "EnglishButton")
					{
						this.myText.text = "English";
						return;
					}
					if (base.name == "ChineseButton")
					{
						this.myText.text = "中文";
						return;
					}
					if (base.name == "GermanButton")
					{
						this.myText.text = "Deutsch";
						return;
					}
					if (base.name == "SpanishButton")
					{
						this.myText.text = "Español";
						return;
					}
					if (base.name == "BrazilianButton")
					{
						this.myText.text = "Português (Brasil)";
						return;
					}
					if (base.name == "RussianButton")
					{
						this.myText.text = "русский";
						return;
					}
					if (base.name == "FrenchButton")
					{
						this.myText.text = "français";
						return;
					}
					if (base.name == "KoreanButton")
					{
						this.myText.text = "한국어";
						return;
					}
					if (base.name == "ResumeHostMatchButton")
					{
						this.myText.text = this.gc.nameDB.GetName("ResumeGame", "Interface");
						return;
					}
					if (base.name == "ResumeLANHostButton")
					{
						this.myText.text = this.gc.nameDB.GetName("ResumeGame", "Interface");
						return;
					}
					if (base.name == "FacialHair")
					{
						this.myText.text = this.gc.nameDB.GetName("FacialHairType", "Interface");
						return;
					}
					if (base.name == "StartingHeadPiece")
					{
						this.myText.text = this.gc.nameDB.GetName("Accessory", "Interface");
						return;
					}
					this.myText.text = this.gc.nameDB.GetName(base.name, "Interface");
				}
			}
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
		else if (this.isChunkPack)
		{
			if (this.gc.menuGUI.selectedChunkPacks.Contains(base.transform.Find("ChunkPackName").GetComponent<Text>().text))
			{
				this.image.color = new Color32(80, 76, 224, (byte)this.gc.menuGUI.selectionBoxBrightness);
			}
			else
			{
				this.image.color = new Color32(60, 56, 204, (byte)this.gc.menuGUI.selectionBoxBrightness);
			}
		}
		else
		{
			this.image.color = new Color32(60, 56, 204, (byte)this.gc.menuGUI.selectionBoxBrightness);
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
					else if (this.isChunkPack)
					{
						if (this.gc.menuGUI.selectedChunkPacks.Contains(base.transform.Find("ChunkPackName").GetComponent<Text>().text))
						{
							this.image.color = new Color32(80, 76, 224, (byte)this.gc.menuGUI.selectionBoxBrightness);
						}
						else
						{
							this.image.color = new Color32(60, 56, 204, (byte)this.gc.menuGUI.selectionBoxBrightness);
						}
					}
					else
					{
						this.image.color = new Color32(60, 56, 204, (byte)this.gc.menuGUI.selectionBoxBrightness);
					}
					if (this.agent.controllerType != "Keyboard")
					{
						this.EnteredSlot();
					}
					if (this.gc.playerControl.pressButtonDown("Interact", this.agent) && !GameController.gameController.playerAgent.mainGUI.questSheetScript.canvasEnabled)
					{
						this.PushButton();
						return;
					}
				}
				else if (this.mouseEnteredSlot)
				{
					if (this.isRed)
					{
						this.image.color = new Color32(197, 0, 94, byte.MaxValue);
						return;
					}
					if (!this.isChunkPack)
					{
						this.image.color = new Color32(60, 56, 204, (byte)this.gc.menuGUI.selectionBoxBrightness);
						return;
					}
					if (this.gc.menuGUI.selectedChunkPacks.Contains(base.transform.Find("ChunkPackName").GetComponent<Text>().text))
					{
						this.image.color = new Color32(80, 76, 224, (byte)this.gc.menuGUI.selectionBoxBrightness);
						return;
					}
					this.image.color = new Color32(60, 56, 204, (byte)this.gc.menuGUI.selectionBoxBrightness);
					return;
				}
				else if (!this.mouseEnteredSlot)
				{
					if (this.isRed)
					{
						this.image.color = new Color32(135, 0, 64, byte.MaxValue);
						return;
					}
					if (!this.isChunkPack)
					{
						this.image.color = new Color32(1, 0, 30, 0);
						return;
					}
					if (this.gc.menuGUI.selectedChunkPacks.Contains(base.transform.Find("ChunkPackName").GetComponent<Text>().text))
					{
						this.image.color = new Color32(60, 56, 204, 170);
						return;
					}
					this.image.color = new Color32(1, 0, 30, 0);
					return;
				}
			}
			else if (this.mouseEnteredSlot)
			{
				if (this.isRed)
				{
					this.image.color = new Color32(197, 0, 94, byte.MaxValue);
					return;
				}
				if (!this.isChunkPack)
				{
					this.image.color = new Color32(60, 56, 204, (byte)this.gc.menuGUI.selectionBoxBrightness);
					return;
				}
				if (this.gc.menuGUI.selectedChunkPacks.Contains(base.transform.Find("ChunkPackName").GetComponent<Text>().text))
				{
					this.image.color = new Color32(80, 76, 224, (byte)this.gc.menuGUI.selectionBoxBrightness);
					return;
				}
				this.image.color = new Color32(60, 56, 204, (byte)this.gc.menuGUI.selectionBoxBrightness);
				return;
			}
			else if (!this.mouseEnteredSlot)
			{
				if (this.isRed)
				{
					this.image.color = new Color32(135, 0, 64, byte.MaxValue);
					return;
				}
				if (!this.isChunkPack)
				{
					this.image.color = new Color32(1, 0, 30, 0);
					return;
				}
				if (this.gc.menuGUI.selectedChunkPacks.Contains(base.transform.Find("ChunkPackName").GetComponent<Text>().text))
				{
					this.image.color = new Color32(60, 56, 204, 170);
					return;
				}
				this.image.color = new Color32(1, 0, 30, 0);
				return;
			}
		}
		else
		{
			this.agent = this.gc.playerAgent;
		}
	}
}
