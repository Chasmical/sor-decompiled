using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Crosstales.BWF;
using Rewired;
using Rewired.UI.ControlMapper;
using Steamworks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Networking.Match;
using UnityEngine.UI;

public class MenuGUI : MonoBehaviour
{
	private GameController gc;

	public bool onMenu;

	public bool onMenuReal;

	public bool titleScreen;

	public GameObject startNewGame;

	public GameObject readThis;

	public GameObject feedbackInfo;

	public GameObject characterSelect;

	public GameObject gameTypeSelect;

	public GameObject blackScreen;

	public GameObject gameStartMenu;

	public GameObject gameStartMenuContent;

	public GameObject dailyRunScreen;

	public GameObject dailyRunScreenContent;

	public GameObject creditsMenu;

	public GameObject creditsMenuContent;

	public GameObject customContentMenu;

	public GameObject customContentMenuContent;

	public GameObject campaignMenu;

	public GameObject campaignMenuContent;

	public GameObject chunkPackMenu;

	public GameObject chunkPackMenuContent;

	public GameObject multiplayerMenu;

	public GameObject multiplayerMenuContent;

	public GameObject multiplayerHost;

	public GameObject multiplayerHostContent;

	public GameObject multiplayerJoin;

	public GameObject multiplayerJoinContent;

	public GameObject multiplayerLAN;

	public GameObject multiplayerLANContent;

	public GameObject multiplayerSettings;

	public GameObject multiplayerSettingsContent;

	public GameObject settings;

	public GameObject settingsContent;

	public GameObject settingsGraphics;

	public GameObject settingsGraphicsContent;

	public GameObject settingsAudio;

	public GameObject settingsAudioContent;

	public GameObject settingsGameplay;

	public GameObject settingsGameplayContent;

	public GameObject settingsLanguages;

	public GameObject settingsLanguagesContent;

	public GameObject settingsTwitch;

	public GameObject settingsTwitchContent;

	public GameObject yesNoScreen;

	public GameObject notification;

	public GameObject multBetaNotification;

	public GameObject passwordEntry;

	public GameObject connecting;

	public GameObject twitchSignIn;

	public GameObject firstSaveNotification;

	public GameObject firstControllerSelect;

	public GameObject firstControllerSelectConsole;

	public GameObject firstGraphicsSelect;

	public GameObject firstLanguageSelect;

	public GameObject firstUserSelect;

	public GameObject controlSetup;

	public GameObject controlSetupContent;

	public GameObject controlSetupOld;

	public GameObject screenBlocker;

	public Transform scrollHelperS;

	public Transform scrollHelperN;

	public ControlMapper controlMapper;

	public ControlMapper controlMapper2;

	public Transform controlMapperCanvas;

	public Transform controlMapper2Canvas;

	public GameObject feedbackFormGo;

	public FeedbackForm feedbackForm;

	public MailingList mailingList;

	public GameObject websiteCTA;

	public GameObject websiteCTABeta;

	public GameObject steamButton;

	public GameObject soundtrackButton;

	public GameObject creditsTitle;

	public GameObject creditsTitle2;

	public GameObject creditsTitle3;

	public GameObject creditsTitle4;

	public GameObject creditsTitle5;

	public GameObject creditsTitle6;

	public GameObject copyrightText;

	public GameObject devlogCTA;

	public GameObject latestDevlogButton;

	public GameObject tinyBuildLogo;

	public GameObject resumeGame;

	public GameObject followButtons;

	public GameObject pressInteractConsole;

	public Text pressInteractConsoleText;

	public Image pressInteractConsoleImage;

	public Text instructionText;

	public Scrollbar curScrollBar;

	public float curNumChoices;

	public GameObject gameBrowser;

	public GameObject gameBrowserContent;

	public GameObject campaignBrowser;

	public GameObject campaignBrowserContent;

	public GameObject chunkPackBrowser;

	public GameObject chunkPackBrowserContent;

	public Text gameBrowserMessage;

	public GameObject gameListingPrefab;

	public GameObject campaignListingPrefab;

	public GameObject chunkPackListingPrefab;

	public GameObject nuggetSlot;

	public Text mutatorList;

	public CanvasGroup blackScreenCanvasGroup;

	public Transform mainInstructionText;

	public Text mainInstructionText1;

	public Text mainInstructionText2;

	public Text mainInstructionText3;

	public Image mainInstructionTextImage1;

	public Image mainInstructionTextImage2;

	public Image mainInstructionTextImage3;

	public Text controllerSelectText1;

	public Text controllerSelectText2;

	public Text characterSelectText1;

	public Text characterSelectText2;

	public Text lightingSelectText;

	public LogoMenu logoMenu;

	public string player1Controller = "Keyboard";

	private string player2Controller = "None";

	private string lightingType = "Full";

	private string fontSelection = "NormalFont";

	private bool coopMode;

	private bool fourPlayerMode;

	private string newCharacter;

	private string newCharacter2;

	public bool endedGame;

	public bool demoOver;

	public bool firstStartup;

	public bool onFirstUserSelect;

	public string yesNoType;

	public string notificationType;

	public bool controlMapperWasJustOpen;

	public bool controlMapperJustClosed;

	public bool controlMapperWasJustOpen2;

	public bool controlMapperJustClosed2;

	public bool controlMapperWindowWasJustOpen;

	public bool controlMapper2WindowWasJustOpen;

	public bool genericJustClosed;

	public float previousTimeScale;

	public bool startingGame;

	public bool canResumeSavedGame;

	public bool canResumeSavedMultGame;

	protected Callback<GamepadTextInputDismissed_t> gamepadTextInputDismissed;

	private bool devCheat;

	public int offlineSaveValid;

	public int onlineHostSaveValid;

	public int onlineClientSaveValid;

	private bool forNow;

	public bool awoken;

	public bool blockSelect;

	public bool blockSelect2;

	public bool blockSelect3;

	public bool blockSelect4;

	public float selectionBoxBrightnessStart;

	public float selectionBoxBrightness;

	public float timePassed;

	public float creditsSize;

	public bool noTitleMusic;

	public bool accessingVirtualKeyboard;

	public string virtualKeyboardType;

	private string dailyRunSeed;

	private string dailyRunCharacter;

	private string dailyRunMutator;

	private string dailyRunMutator2;

	private string dailyRunMutator3;

	private int dailyRunMutatorCount;

	private string dailyRunDate;

	private Coroutine dailyRunClockCoroutine;

	private bool customContentFromMultiplayer;

	public List<string> selectedChunkPacks = new List<string>();

	public List<ChunkPackData> selectedChunkPacksReal = new List<ChunkPackData>();

	public bool chunkPackMode;

	public bool chunkPackModeMult;

	private bool findingExternalIP;

	private bool multFilterSpecificIsHost;

	public string multFilterSpecificTitle;

	public List<GameObject> matchesGo = new List<GameObject>();

	public List<MenuButtonHelper> matchHelpers = new List<MenuButtonHelper>();

	public List<MenuButtonHelper> campaignHelpers = new List<MenuButtonHelper>();

	public List<MenuButtonHelper> chunkPackHelpers = new List<MenuButtonHelper>();

	private int matchListingYOffset = -30;

	private bool translatedControlMapper;

	private bool translatedControlMapper2;

	private bool enteredGamepadBindingsScreen;

	private string charSelectType;

	private CampaignData curCampaignData;

	private List<ChunkPackData> curChunkPackData = new List<ChunkPackData>();

	private string gameTypeChunkPacks;

	public Selectable previousCurSelected;

	public Selectable previousCurSelected2;

	private bool dontRevertResolution;

	private Coroutine resolutionRevertCountdownCoroutine;

	private bool openedCharacterCreationDisconnect;

	public bool closingAllMenus;

	private bool resumingMultGame;

	private MatchInfoSnapshot myCurrentMatch;

	private string myCurrentPassword;

	private string myCurrentLobbyID;

	private string myRealPassword;

	private ulong myCurrentMatchSteam;

	private int myCurrentMatchConsole;

	private int tryAnotherRegion;

	private string currentConnectingType;

	public Coroutine checkForHostStartedCoroutine;

	public Coroutine checkForLANConnectCoroutine;

	public Coroutine checkForInternetConnectCoroutine;

	private string matchRegion = "ClosestRegion";

	public string multFilter = "None";

	public string prevMultFilter = "None";

	public bool justFilteredReverse;

	public int playerLimitSetting = 4;

	public string levelSettingHost = "NewGame";

	public string levelSettingLAN = "NewGame";

	private int resolutionWidth;

	private int resolutionHeight;

	private Resolution[] resolutions;

	private Resolution myResolution;

	private int resNum;

	public List<string> resolutionList = new List<string>();

	public FullScreenMode fullScreen;

	public int musicVol = 100;

	public int SFXVol = 100;

	public string startingFontSelection;

	public int startingSaveSlotSetting;

	public int saveSlotSetting;

	public string startingLightingType;

	public string startingButtonImagesG1Setting;

	public string buttonImagesG1Setting;

	public string startingButtonImagesG2Setting;

	public string buttonImagesG2Setting;

	public string startingButtonImagesG3Setting;

	public string buttonImagesG3Setting;

	public string startingButtonImagesG4Setting;

	public string buttonImagesG4Setting;

	public bool stoppedModifyingTwitchField;

	public bool changingKey;

	private int playerNum = 1;

	private bool justChangedControllerType;

	private bool okWithNoSplitScreen;

	private Coroutine fadeInCoroutine;

	public string previousUserName;

	private bool changingUserMidGame;

	public Selectable curSelected;

	public Selectable prevSelected;

	public void RealAwake()
	{
		if (this.awoken)
		{
			return;
		}
		this.awoken = true;
		this.gc = GameController.gameController;
		if (this.titleScreen && this.gc.demoMode)
		{
			this.gc.StartCoroutine(this.StartDemoInitial());
		}
		this.forNow = false;
		this.startNewGame = base.transform.Find("StartNewGame").gameObject;
		this.readThis = base.transform.Find("ReadThis").gameObject;
		this.feedbackInfo = base.transform.Find("FeedbackInfo").gameObject;
		this.settings = base.transform.Find("Settings").gameObject;
		this.settingsContent = this.settings.transform.Find("ScrollView").transform.Find("Content").gameObject;
		this.selectionBoxBrightnessStart = 215f;
		if (!this.gc.demoMode)
		{
			this.gameStartMenu = base.transform.Find("GameStartMenu").gameObject;
			this.gameStartMenuContent = this.gameStartMenu.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.dailyRunScreen = base.transform.Find("DailyRunScreen").gameObject;
			this.dailyRunScreenContent = this.dailyRunScreen.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.creditsMenu = base.transform.Find("CreditsMenu").gameObject;
			this.creditsMenuContent = this.creditsMenu.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.customContentMenu = base.transform.Find("CustomContentMenu").gameObject;
			this.customContentMenuContent = this.customContentMenu.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.campaignMenu = base.transform.Find("CampaignMenu").gameObject;
			this.campaignMenuContent = this.campaignMenu.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.chunkPackMenu = base.transform.Find("ChunkPackMenu").gameObject;
			this.chunkPackMenuContent = this.chunkPackMenu.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.multiplayerMenu = base.transform.Find("MultiplayerMenu").gameObject;
			this.multiplayerMenuContent = this.multiplayerMenu.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.multiplayerHost = base.transform.Find("MultiplayerHost").gameObject;
			this.multiplayerHostContent = this.multiplayerHost.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.multiplayerJoin = base.transform.Find("MultiplayerJoin").gameObject;
			this.multiplayerJoinContent = this.multiplayerJoin.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.multiplayerLAN = base.transform.Find("MultiplayerLAN").gameObject;
			this.multiplayerLANContent = this.multiplayerLAN.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.multiplayerSettings = base.transform.Find("MultiplayerSettings").gameObject;
			this.multiplayerSettingsContent = this.multiplayerSettings.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.gameBrowser = this.multiplayerJoinContent.transform.Find("GameBrowser").gameObject;
			this.gameBrowserContent = this.gameBrowser.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.gameBrowserMessage = this.gameBrowser.transform.Find("GameBrowserMessage").GetComponent<Text>();
			this.campaignBrowser = this.campaignMenuContent.transform.Find("CampaignBrowser").gameObject;
			this.campaignBrowserContent = this.campaignBrowser.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.chunkPackBrowser = this.chunkPackMenuContent.transform.Find("ChunkPackBrowser").gameObject;
			this.chunkPackBrowserContent = this.chunkPackBrowser.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.multBetaNotification = base.transform.Find("MultBetaNotification").gameObject;
			this.passwordEntry = base.transform.Find("PasswordEntry").gameObject;
			this.connecting = base.transform.Find("Connecting").gameObject;
			this.firstLanguageSelect = base.transform.Find("FirstLanguageSelect").gameObject;
			this.mailingList = base.transform.Find("MailingList").transform.Find("MailChimpBlob").GetComponent<MailingList>();
			this.twitchSignIn = base.transform.Find("TwitchSignIn").gameObject;
			this.firstGraphicsSelect = base.transform.Find("FirstGraphicsSelect").gameObject;
			this.firstUserSelect = base.transform.Find("FirstUserSelect").gameObject;
			this.nuggetSlot = base.transform.Find("NuggetSlot").gameObject;
			this.mutatorList = base.transform.Find("MutatorList").GetComponent<Text>();
			this.scrollHelperS = this.gc.menuGUI.transform.Find("ScrollHelperS").transform;
			this.scrollHelperN = this.gc.menuGUI.transform.Find("ScrollHelperN").transform;
			this.logoMenu = base.transform.Find("GameLogo").GetComponent<LogoMenu>();
			if (!this.gc.logoAnimationOn || this.gc.sessionDataBig.playedLogoMenuAnimation)
			{
				this.logoMenu.finishedAnimation = true;
			}
			this.firstSaveNotification = base.transform.Find("FirstSaveNotification").gameObject;
			this.firstControllerSelectConsole = base.transform.Find("FirstControllerSelectConsole").gameObject;
		}
		this.settingsGraphics = base.transform.Find("SettingsGraphics").gameObject;
		this.settingsGraphicsContent = this.settingsGraphics.transform.Find("ScrollView").transform.Find("Content").gameObject;
		this.settingsAudio = base.transform.Find("SettingsAudio").gameObject;
		this.settingsAudioContent = this.settingsAudio.transform.Find("ScrollView").transform.Find("Content").gameObject;
		this.settingsGameplay = base.transform.Find("SettingsGameplay").gameObject;
		this.settingsGameplayContent = this.settingsGameplay.transform.Find("ScrollView").transform.Find("Content").gameObject;
		this.settingsLanguages = base.transform.Find("SettingsLanguages").gameObject;
		this.settingsLanguagesContent = this.settingsLanguages.transform.Find("ScrollView").transform.Find("Content").gameObject;
		this.settingsTwitch = base.transform.Find("SettingsTwitch").gameObject;
		this.settingsTwitchContent = this.settingsTwitch.transform.Find("ScrollView").transform.Find("Content").gameObject;
		this.yesNoScreen = base.transform.Find("YesNoScreen").gameObject;
		this.notification = base.transform.Find("Notification").gameObject;
		this.firstControllerSelect = base.transform.Find("FirstControllerSelect").gameObject;
		this.controlSetup = base.transform.Find("ControlSetup").gameObject;
		this.controlSetupContent = this.controlSetup.transform.Find("ScrollView").transform.Find("Content").gameObject;
		this.controlSetupOld = base.transform.Find("ControlSetup-Old").gameObject;
		this.screenBlocker = this.controlSetupOld.transform.Find("ScreenBlocker").gameObject;
		this.characterSelect = base.transform.Find("CharacterSelect").gameObject;
		this.gameTypeSelect = base.transform.Find("GameTypeSelect").gameObject;
		this.blackScreen = base.transform.Find("BlackScreen").gameObject;
		this.blackScreenCanvasGroup = this.blackScreen.GetComponent<CanvasGroup>();
		this.feedbackFormGo = base.transform.Find("Feedback").gameObject;
		this.feedbackForm = base.transform.Find("Feedback").GetComponent<FeedbackForm>();
		if (!this.gc.demoMode)
		{
			this.mailingList.transform.parent.gameObject.SetActive(false);
			this.websiteCTA = base.transform.Find("Website CTA").gameObject;
			this.websiteCTABeta = base.transform.Find("Website CTA Beta").gameObject;
			this.devlogCTA = base.transform.Find("Devlog CTA").gameObject;
			this.soundtrackButton = base.transform.Find("GetSoundtrack").gameObject;
			this.creditsTitle = base.transform.Find("CreditsTitle").gameObject;
			this.creditsTitle2 = base.transform.Find("Credits").transform.Find("CreditsTitle2").gameObject;
			this.creditsTitle3 = base.transform.Find("Credits").transform.Find("CreditsTitle3").gameObject;
			this.creditsTitle4 = base.transform.Find("Credits").transform.Find("CreditsTitle4").gameObject;
			this.creditsTitle5 = base.transform.Find("Credits").transform.Find("CreditsTitle5").gameObject;
			this.creditsTitle6 = base.transform.Find("Credits").transform.Find("CreditsTitle6").gameObject;
			this.copyrightText = base.transform.Find("CopyrightText").gameObject;
			this.tinyBuildLogo = base.transform.Find("tinyBuildLogo").gameObject;
			this.followButtons = base.transform.Find("FollowButtons").gameObject;
			this.steamButton = this.followButtons.transform.Find("SteamButton").gameObject;
			if (!this.gc.freeVersion)
			{
				this.steamButton.transform.localPosition = new Vector3(this.steamButton.transform.localPosition.x, 70f, this.steamButton.transform.localPosition.z);
				this.steamButton.transform.GetChild(0).GetComponent<Text>().text = "Wishlist Streets of Rogue 2!";
			}
			this.pressInteractConsole = base.transform.Find("PressInteractConsole").gameObject;
			this.pressInteractConsoleText = this.pressInteractConsole.transform.Find("PressInteractConsoleText").GetComponent<Text>();
			this.pressInteractConsoleImage = this.pressInteractConsole.transform.Find("PressInteractConsoleImage").GetComponent<Image>();
			this.pressInteractConsoleImage.sprite = this.gc.playerControl.buttonA;
			if (this.gc.freeVersion)
			{
				this.followButtons.transform.localPosition = new Vector2(this.followButtons.transform.localPosition.x, -32f);
			}
			else
			{
				this.followButtons.transform.localPosition = new Vector2(this.followButtons.transform.localPosition.x, -99f);
			}
			this.settingsLanguagesContent.transform.Find("EnglishButton").GetChild(0).GetComponent<Text>()
				.font = this.gc.munroFont;
			this.settingsLanguagesContent.transform.Find("GermanButton").GetChild(0).GetComponent<Text>()
				.font = this.gc.munroExpandedFont;
			this.settingsLanguagesContent.transform.Find("SpanishButton").GetChild(0).GetComponent<Text>()
				.font = this.gc.munroExpandedFont;
			this.settingsLanguagesContent.transform.Find("BrazilianButton").GetChild(0).GetComponent<Text>()
				.font = this.gc.munroExpandedFont;
			this.settingsLanguagesContent.transform.Find("RussianButton").GetChild(0).GetComponent<Text>()
				.font = this.gc.russianFont;
			this.settingsLanguagesContent.transform.Find("FrenchButton").GetChild(0).GetComponent<Text>()
				.font = this.gc.munroExpandedFont;
			this.settingsLanguagesContent.transform.Find("ChineseButton").GetChild(0).GetComponent<Text>()
				.font = this.gc.munroFont;
			this.settingsLanguagesContent.transform.Find("KoreanButton").GetChild(0).GetComponent<Text>()
				.font = this.gc.munroFont;
		}
		if (!this.gc.freeVersion && !this.gc.demoMode)
		{
			this.websiteCTA.SetActive(false);
			this.websiteCTABeta.SetActive(false);
			this.steamButton.SetActive(false);
			this.creditsTitle.SetActive(false);
			this.creditsTitle2.SetActive(true);
			this.creditsTitle3.SetActive(true);
			this.creditsTitle4.SetActive(true);
			this.creditsTitle5.SetActive(true);
			this.creditsTitle6.SetActive(true);
			this.devlogCTA.transform.localPosition = new Vector2(this.devlogCTA.transform.localPosition.x, -157f);
			this.soundtrackButton.SetActive(false);
			this.soundtrackButton.transform.localPosition = new Vector2(657f, -200f);
			this.copyrightText.transform.localPosition = new Vector2(928f, this.copyrightText.transform.localPosition.y);
			this.tinyBuildLogo.transform.localPosition = new Vector2(634f, -362f);
			try
			{
				this.latestDevlogButton = this.devlogCTA.transform.Find("LatestDevlogButton").gameObject;
				this.devlogCTA.transform.localPosition = new Vector2(-1312f, -157f);
				this.latestDevlogButton.transform.SetParent(this.followButtons.transform);
			}
			catch
			{
			}
			if (!this.titleScreen && !this.gc.levelEditing && !this.gc.wasLevelEditing)
			{
				this.nuggetSlot.SetActive(true);
				this.mutatorList.gameObject.SetActive(true);
			}
		}
		else if (!this.gc.demoMode)
		{
			this.soundtrackButton.transform.localPosition = new Vector2(this.soundtrackButton.transform.localPosition.x, -500f);
			this.creditsTitle2.SetActive(false);
			this.creditsTitle3.SetActive(false);
			this.creditsTitle4.SetActive(false);
			this.creditsTitle5.SetActive(false);
			this.creditsTitle6.SetActive(false);
			if (!this.gc.betaBranch)
			{
				this.websiteCTABeta.SetActive(false);
			}
			this.creditsTitle.SetActive(false);
			this.creditsTitle2.SetActive(true);
			this.creditsTitle3.SetActive(true);
			this.creditsTitle4.SetActive(true);
			this.creditsTitle5.SetActive(true);
			this.creditsTitle6.SetActive(true);
			this.soundtrackButton.SetActive(false);
			this.copyrightText.transform.localPosition = new Vector2(928f, this.copyrightText.transform.localPosition.y);
			this.tinyBuildLogo.transform.localPosition = new Vector2(634f, -362f);
		}
		if (this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
		{
			this.followButtons.transform.Find("Forums").gameObject.SetActive(false);
			this.followButtons.transform.Find("TwitterButton").transform.localPosition = new Vector2(0.1087799f, -6f);
			this.followButtons.transform.Find("WikiButton").transform.localPosition = new Vector2(0.1087799f, -26f);
			this.followButtons.transform.Find("Discord").transform.localPosition = new Vector2(0.1087799f, -46f);
			this.followButtons.transform.Find("Troubleshooting").transform.localPosition = new Vector2(0.1087799f, -66f);
			this.followButtons.transform.Find("DLCBannerButton").transform.localPosition = new Vector2(0.1087799f, 54f);
			this.followButtons.transform.Find("SequelBannerButton").transform.localPosition = new Vector2(0.1087799f, 54f);
			this.followButtons.transform.Find("SurveyButton").transform.localPosition = new Vector2(0.1087799f, -66f);
			this.followButtons.transform.Find("NewsletterButton").transform.localPosition = new Vector2(0.1087799f, -66f);
		}
		this.resumeGame = base.transform.Find("ResumeGame").gameObject;
		this.mainInstructionText = base.transform.Find("InstructionText").transform;
		this.mainInstructionText1 = this.mainInstructionText.Find("InstructionText1").GetComponent<Text>();
		this.mainInstructionText2 = this.mainInstructionText.Find("InstructionText2").GetComponent<Text>();
		this.mainInstructionText3 = this.mainInstructionText.Find("InstructionText3").GetComponent<Text>();
		this.mainInstructionTextImage1 = this.mainInstructionText.Find("InstructionTextImage1").GetComponent<Image>();
		this.mainInstructionTextImage2 = this.mainInstructionText.Find("InstructionTextImage2").GetComponent<Image>();
		this.mainInstructionTextImage3 = this.mainInstructionText.Find("InstructionTextImage3").GetComponent<Image>();
		if (this.gc.sessionDataBig.player1Controller != "")
		{
			this.player1Controller = this.gc.sessionDataBig.player1Controller;
		}
		if (this.gc.sessionDataBig.player2Controller != "")
		{
			this.player2Controller = this.gc.sessionDataBig.player2Controller;
		}
		if (this.gc.sessionDataBig.lightingType != "")
		{
			this.lightingType = this.gc.sessionDataBig.lightingType;
		}
		if (this.gc.sessionDataBig.fontSelection != "")
		{
			this.fontSelection = this.gc.sessionDataBig.fontSelection;
		}
		if (!this.gc.debugMode)
		{
			this.musicVol = this.gc.sessionDataBig.musicVolume;
			this.SFXVol = this.gc.sessionDataBig.SFXVolume;
		}
		this.controlMapper = GameObject.Find("ControlMapper").GetComponent<ControlMapper>();
		this.controlMapper2 = GameObject.Find("ControlMapper2").GetComponent<ControlMapper>();
		this.controlMapperCanvas = this.controlMapper.transform.Find("Canvas").transform;
		this.controlMapper2Canvas = this.controlMapper2.transform.Find("Canvas").transform;
		this.SetupMenuText();
		this.newCharacter = "Hobo";
		this.newCharacter2 = "Soldier";
		if (this.gc.chineseVersion)
		{
			base.transform.Find("GiveFeedback").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").gameObject.SetActive(false);
			if (!this.gc.consoleVersion)
			{
				if (this.titleScreen)
				{
					foreach (object obj in base.transform)
					{
						Transform transform = (Transform)obj;
						if (transform.GetComponent<MenuButtonHelper>())
						{
							transform.transform.localPosition = new Vector2(transform.transform.localPosition.x, transform.transform.localPosition.y - 35f);
						}
					}
					base.transform.Find("Quit").transform.localPosition = new Vector2(base.transform.Find("Quit").transform.localPosition.x, base.transform.Find("Quit").transform.localPosition.y + 70f);
					base.transform.Find("MainButtons").Find("Image").GetComponent<RectTransform>()
						.sizeDelta = new Vector2(500f, 355f);
					base.transform.Find("MainButtons").Find("PanelEdges").GetComponent<RectTransform>()
						.sizeDelta = new Vector2(510f, 365f);
				}
				else
				{
					foreach (object obj2 in base.transform)
					{
						Transform transform2 = (Transform)obj2;
						if (transform2.GetComponent<MenuButtonHelper>())
						{
							transform2.transform.localPosition = new Vector2(transform2.transform.localPosition.x, transform2.transform.localPosition.y - 35f);
						}
					}
					base.transform.Find("Quit").transform.localPosition = new Vector2(base.transform.Find("Quit").transform.localPosition.x, base.transform.Find("Quit").transform.localPosition.y + 70f);
					base.transform.Find("MainButtons").Find("Image").GetComponent<RectTransform>()
						.sizeDelta = new Vector2(500f, 355f);
					base.transform.Find("MainButtons").Find("PanelEdges").GetComponent<RectTransform>()
						.sizeDelta = new Vector2(510f, 365f);
				}
			}
			this.settingsContent.transform.Find("TwitchButton").gameObject.SetActive(false);
			this.settingsContent.transform.Find("LanguagesButton").gameObject.SetActive(false);
			if (!this.gc.consoleVersion)
			{
				this.settingsContent.transform.Find("TwitchButton").gameObject.SetActive(false);
				this.settingsContent.transform.Find("LanguagesButton").gameObject.SetActive(false);
				this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition = new Vector2(this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition.x, this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition.y + 160f);
				foreach (object obj3 in this.settingsContent.transform)
				{
					Transform transform3 = (Transform)obj3;
					if (transform3.GetComponent<MenuButtonHelper>())
					{
						transform3.transform.localPosition = new Vector2(transform3.transform.localPosition.x, transform3.transform.localPosition.y - 80f);
					}
				}
			}
			this.settingsGameplayContent.transform.Find("BloodButton").gameObject.SetActive(false);
			if (!this.gc.consoleVersion)
			{
				bool flag = false;
				foreach (object obj4 in this.settingsGameplayContent.transform)
				{
					Transform transform4 = (Transform)obj4;
					if (transform4.name == "AlienFXButton" || transform4.name == "ProfanityFilterButton")
					{
						flag = true;
					}
					if (transform4.GetComponent<MenuButtonHelper>() && flag)
					{
						transform4.transform.localPosition = new Vector2(transform4.transform.localPosition.x, transform4.transform.localPosition.y + 80f);
					}
				}
			}
		}
		if (this.gc.consoleVersion)
		{
			base.transform.Find("FollowButtons").transform.Find("SteamButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("WebsiteButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("Forums").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("TwitterButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("WikiButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("Discord").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("FacebookButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("DevlogButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("Troubleshooting").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("LatestDevlogButton").gameObject.SetActive(false);
			if (!this.gc.xboxVersion)
			{
				base.transform.Find("GiveFeedback").gameObject.SetActive(false);
			}
			base.transform.Find("Quit").gameObject.SetActive(false);
			if (this.gc.xboxVersion)
			{
				foreach (object obj5 in base.transform)
				{
					Transform transform5 = (Transform)obj5;
					if (transform5.GetComponent<MenuButtonHelper>())
					{
						transform5.transform.localPosition = new Vector2(transform5.transform.localPosition.x, transform5.transform.localPosition.y - 35f);
					}
				}
				base.transform.Find("MainButtons").Find("Image").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(500f, 425f);
				base.transform.Find("MainButtons").Find("PanelEdges").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(510f, 435f);
			}
			else
			{
				foreach (object obj6 in base.transform)
				{
					Transform transform6 = (Transform)obj6;
					if (transform6.GetComponent<MenuButtonHelper>())
					{
						transform6.transform.localPosition = new Vector2(transform6.transform.localPosition.x, transform6.transform.localPosition.y - 70f);
					}
				}
				base.transform.Find("MainButtons").Find("Image").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(500f, 355f);
				base.transform.Find("MainButtons").Find("PanelEdges").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(510f, 365f);
			}
			this.settingsContent.transform.Find("GraphicsButton").gameObject.SetActive(false);
			this.settingsContent.transform.Find("TwitchButton").gameObject.SetActive(false);
			this.settingsContent.transform.Find("AudioButton").transform.localPosition = new Vector2(this.settingsContent.transform.Find("AudioButton").transform.localPosition.x, this.settingsContent.transform.Find("AudioButton").transform.localPosition.y + 80f);
			this.settingsContent.transform.Find("LanguagesButton").transform.localPosition = new Vector2(this.settingsContent.transform.Find("LanguagesButton").transform.localPosition.x, this.settingsContent.transform.Find("LanguagesButton").transform.localPosition.y + 160f);
			if (this.gc.chineseVersion)
			{
				this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition = new Vector2(this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition.x, this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition.y + 240f);
			}
			else
			{
				this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition = new Vector2(this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition.x, this.settingsContent.transform.Find("DoneButtonSettings").transform.localPosition.y + 160f);
			}
			foreach (object obj7 in this.settingsContent.transform)
			{
				Transform transform7 = (Transform)obj7;
				if (transform7.GetComponent<MenuButtonHelper>())
				{
					if (this.gc.chineseVersion)
					{
						transform7.transform.localPosition = new Vector2(transform7.transform.localPosition.x, transform7.transform.localPosition.y - 120f);
					}
					else
					{
						transform7.transform.localPosition = new Vector2(transform7.transform.localPosition.x, transform7.transform.localPosition.y - 80f);
					}
				}
			}
			this.settingsGameplayContent.transform.Find("AlienFXButton").gameObject.SetActive(false);
			this.settingsGameplayContent.transform.Find("ProfanityFilterButton").gameObject.SetActive(false);
			if (this.gc.switchVersion)
			{
				this.settingsGameplayContent.transform.Find("ChangeSaveSlotButton").gameObject.SetActive(false);
				this.settingsGameplayContent.transform.Find("DeleteSaveDataButton").gameObject.SetActive(false);
			}
			bool flag2 = false;
			bool flag3 = false;
			foreach (object obj8 in this.settingsGameplayContent.transform)
			{
				Transform transform8 = (Transform)obj8;
				if (transform8.name == "FontSelectionButton")
				{
					flag2 = true;
				}
				if (transform8.GetComponent<MenuButtonHelper>() && flag2)
				{
					if (this.gc.chineseVersion)
					{
						transform8.transform.localPosition = new Vector2(transform8.transform.localPosition.x, transform8.transform.localPosition.y + 240f);
					}
					else
					{
						transform8.transform.localPosition = new Vector2(transform8.transform.localPosition.x, transform8.transform.localPosition.y + 160f);
					}
				}
				if (this.gc.switchVersion)
				{
					if (transform8.name == "ResetDefaultsButtonGameplay")
					{
						flag3 = true;
					}
					if (transform8.GetComponent<MenuButtonHelper>() && flag3)
					{
						transform8.transform.localPosition = new Vector2(transform8.transform.localPosition.x, transform8.transform.localPosition.y + 240f);
					}
				}
			}
			this.multiplayerMenuContent.transform.Find("MultiplayerLANButton").gameObject.SetActive(false);
			this.multiplayerMenuContent.transform.Find("MultCustomContentMenuButton").gameObject.SetActive(false);
			Transform transform9 = this.multiplayerMenuContent.transform.Find("MultiplayerHostButton").transform;
			transform9.localPosition = new Vector2(transform9.localPosition.x, transform9.localPosition.y - 80f);
			transform9 = this.multiplayerMenuContent.transform.Find("MultiplayerJoinButton").transform;
			transform9.localPosition = new Vector2(transform9.localPosition.x, transform9.localPosition.y - 80f);
			transform9 = this.multiplayerMenuContent.transform.Find("GoBackButtonMultiplayerMenu").transform;
			transform9.localPosition = new Vector2(transform9.localPosition.x, transform9.localPosition.y + 80f);
			this.controlSetupContent.transform.Find("ControllerTypeButton").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("ControlSetup2Button").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("TrackpadModeButton").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("CameraSpeedKeyboardButton").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("ButtonImagesG1Button").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("ButtonImagesG2Button").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("ButtonImagesG3Button").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("ButtonImagesG4Button").gameObject.SetActive(false);
			int num = 0;
			foreach (object obj9 in this.controlSetupContent.transform)
			{
				Transform transform10 = (Transform)obj9;
				if (transform10.GetComponent<MenuButtonHelper>())
				{
					if (transform10.name == "ControlSetup3Button")
					{
						num = 0;
					}
					else if (transform10.name == "TrackpadModeButton")
					{
						num = 1;
					}
					else if (transform10.name == "CameraSpeedG1Button")
					{
						num = 2;
					}
					else if (transform10.name == "CameraSpeedG2Button")
					{
						num = 3;
					}
					else if (transform10.name == "CameraSpeedG3Button")
					{
						num = 4;
					}
					else if (transform10.name == "CameraSpeedG4Button")
					{
						num = 5;
					}
					else if (transform10.name == "ResetDefaultsButtonControlSetup")
					{
						num = 6;
					}
					if (num == 0)
					{
						transform10.transform.localPosition = new Vector2(transform10.transform.localPosition.x, transform10.transform.localPosition.y + 160f);
					}
					else if (num == 1)
					{
						transform10.transform.localPosition = new Vector2(transform10.transform.localPosition.x, transform10.transform.localPosition.y + 240f);
					}
					else if (num == 2)
					{
						transform10.transform.localPosition = new Vector2(transform10.transform.localPosition.x, transform10.transform.localPosition.y + 320f);
					}
					else if (num == 3)
					{
						transform10.transform.localPosition = new Vector2(transform10.transform.localPosition.x, transform10.transform.localPosition.y + 400f);
					}
					else if (num == 4)
					{
						transform10.transform.localPosition = new Vector2(transform10.transform.localPosition.x, transform10.transform.localPosition.y + 480f);
					}
					else if (num == 5)
					{
						transform10.transform.localPosition = new Vector2(transform10.transform.localPosition.x, transform10.transform.localPosition.y + 560f);
					}
					else if (num == 6)
					{
						transform10.transform.localPosition = new Vector2(transform10.transform.localPosition.x, transform10.transform.localPosition.y + 640f);
					}
				}
			}
			this.settingsLanguagesContent.transform.Find("FanTranslationsOnButton").gameObject.SetActive(false);
			this.settingsLanguagesContent.transform.Find("FanTranslationsInstructions").gameObject.SetActive(false);
			this.settingsLanguagesContent.transform.Find("DoneButtonLanguages").transform.localPosition = new Vector2(this.settingsLanguagesContent.transform.Find("DoneButtonLanguages").transform.localPosition.x, this.settingsLanguagesContent.transform.Find("DoneButtonLanguages").transform.localPosition.y + 80f);
			this.settingsAudioContent.transform.Find("SoundWhenUnfocusedButton").gameObject.SetActive(false);
		}
		else if (!this.gc.demoMode)
		{
			this.gameStartMenuContent.transform.Find("CustomContentMenuButton").gameObject.SetActive(true);
			this.gameStartMenuContent.transform.Find("QuickStartButton").transform.localPosition = new Vector3(0f, 280f, -100f);
			this.gameStartMenuContent.transform.Find("HomeBaseButton").transform.localPosition = new Vector3(0f, 200f, -100f);
			this.gameStartMenuContent.transform.Find("MultiplayerMenuButton").transform.localPosition = new Vector3(0f, 120f, -100f);
			this.gameStartMenuContent.transform.Find("DailyRunButton").transform.localPosition = new Vector3(0f, 40f, -100f);
			this.gameStartMenuContent.transform.Find("CustomContentMenuButton").transform.localPosition = new Vector3(0f, -40f, -100f);
			this.gameStartMenuContent.transform.Find("GoBackButtonGameStartMenu").transform.localPosition = new Vector3(0f, -120f, -100f);
			this.controlSetupContent.transform.Find("ButtonImagesG2Button").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("ButtonImagesG3Button").gameObject.SetActive(false);
			this.controlSetupContent.transform.Find("ButtonImagesG4Button").gameObject.SetActive(false);
			int num2 = 0;
			foreach (object obj10 in this.controlSetupContent.transform)
			{
				Transform transform11 = (Transform)obj10;
				if (transform11.GetComponent<MenuButtonHelper>())
				{
					if (transform11.name == "CameraSpeedKeyboardButton")
					{
						num2 = 1;
					}
					else if (transform11.name == "CameraSpeedG2Button")
					{
						num2 = 2;
					}
					else if (transform11.name == "CameraSpeedG3Button")
					{
						num2 = 3;
					}
					else if (transform11.name == "CameraSpeedG4Button")
					{
						num2 = 4;
					}
					else if (transform11.name == "ResetDefaultsButtonControlSetup")
					{
						num2 = 5;
					}
					if (num2 == 0)
					{
						transform11.transform.localPosition = new Vector2(transform11.transform.localPosition.x, transform11.transform.localPosition.y);
					}
					else if (num2 == 1)
					{
						transform11.transform.localPosition = new Vector2(transform11.transform.localPosition.x, transform11.transform.localPosition.y + 80f);
					}
					else if (num2 == 2)
					{
						transform11.transform.localPosition = new Vector2(transform11.transform.localPosition.x, transform11.transform.localPosition.y + 160f);
					}
					else if (num2 == 3)
					{
						transform11.transform.localPosition = new Vector2(transform11.transform.localPosition.x, transform11.transform.localPosition.y + 240f);
					}
					else if (num2 == 4)
					{
						transform11.transform.localPosition = new Vector2(transform11.transform.localPosition.x, transform11.transform.localPosition.y + 320f);
					}
					else if (num2 == 5)
					{
						transform11.transform.localPosition = new Vector2(transform11.transform.localPosition.x, transform11.transform.localPosition.y + 400f);
					}
					else if (num2 == 6)
					{
						transform11.transform.localPosition = new Vector2(transform11.transform.localPosition.x, transform11.transform.localPosition.y + 480f);
					}
					if (num2 > 0)
					{
						transform11.transform.localPosition = new Vector2(transform11.transform.localPosition.x, transform11.transform.localPosition.y - 160f);
					}
				}
			}
			Transform transform12 = this.controlSetupContent.transform.Find("ButtonImagesG1Button").transform;
			transform12.localPosition = new Vector2(transform12.localPosition.x, transform12.localPosition.y + 320f);
			Transform transform13 = this.settingsAudioContent.transform.Find("MusicVolumeButton").transform;
			Transform transform14 = this.settingsAudioContent.transform.Find("SFXVolumeButton").transform;
			Transform transform15 = this.settingsAudioContent.transform.Find("SoundWhenUnfocusedButton").transform;
			Transform transform16 = this.settingsAudioContent.transform.Find("ResetDefaultsButtonAudio").transform;
			Transform transform17 = this.settingsAudioContent.transform.Find("DoneButtonAudio").transform;
			transform13.localPosition = new Vector3(transform13.localPosition.x, transform13.localPosition.y + 40f, transform13.localPosition.z);
			transform14.localPosition = new Vector3(transform14.localPosition.x, transform14.localPosition.y + 40f, transform14.localPosition.z);
			transform15.localPosition = new Vector3(transform15.localPosition.x, transform14.localPosition.y - 80f, transform15.localPosition.z);
			transform16.localPosition = new Vector3(transform16.localPosition.x, transform15.localPosition.y - 80f, transform16.localPosition.z);
			transform17.localPosition = new Vector3(transform17.localPosition.x, transform16.localPosition.y - 80f, transform17.localPosition.z);
		}
		if (this.gc.chineseVersion)
		{
			base.transform.Find("GameLogo").transform.Find("LogoSprite").gameObject.SetActive(false);
			base.transform.Find("GameLogo").transform.Find("LogoChinese").gameObject.SetActive(true);
			this.gc.mainGUI.transform.Find("AnimatedLogo").GetComponent<Image>().sprite = this.gc.mainGUI.transform.Find("AnimatedLogo").GetComponent<AnimatedLogo>().logoChinese;
		}
	}

	public void SetupMenuText()
	{
		this.gc.StartCoroutine(this.SetTextLate());
	}

	public void SetupMenuText2()
	{
		if (!this.gc.demoMode)
		{
			this.gameStartMenu.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("GameStartMenu", "Interface") + " -";
			this.dailyRunScreen.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("DailyRun", "Interface") + " -";
			this.creditsMenu.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("CreditsMenu", "Interface") + " -";
			this.customContentMenu.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("CustomContentMenu", "Interface") + " -";
			this.campaignMenu.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("CampaignMenu", "Interface") + " -";
			this.chunkPackMenu.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("ChunkPackMenu", "Interface") + " -";
			this.multiplayerMenu.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("MultiplayerMenu", "Interface") + " -";
			this.multiplayerHost.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("MultiplayerHost", "Interface") + " -";
			this.multiplayerJoin.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("MultiplayerJoin", "Interface") + " -";
			this.multiplayerLAN.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("MultiplayerLAN", "Interface") + " -";
			this.multiplayerSettings.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("MultiplayerSettings", "Interface") + " -";
			this.firstSaveNotification.transform.Find("Text1").GetComponent<Text>().text = this.gc.nameDB.GetName("FirstSaveNotification", "Interface");
			this.firstControllerSelect.transform.Find("Text1").GetComponent<Text>().text = this.gc.nameDB.GetName("FirstControllerSelect", "Interface");
			this.firstLanguageSelect.transform.Find("Text1").GetComponent<Text>().text = this.gc.nameDB.GetName("FirstLanguageSelect", "Interface");
			this.soundtrackButton.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("GetSoundtrack", "Interface");
			this.pressInteractConsole.transform.Find("PressInteractConsoleText").GetComponent<Text>().text = this.gc.nameDB.GetName("StatsInstr1", "Interface");
			this.controlSetup.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("ControlSetup", "Interface") + " -";
		}
		this.settings.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("Settings", "Interface") + " -";
		this.settingsGraphics.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("Graphics", "Interface") + " -";
		this.settingsAudio.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("Audio", "Interface") + " -";
		this.settingsGameplay.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("Gameplay", "Interface") + " -";
		this.settingsLanguages.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("Languages", "Interface") + " -";
		this.settingsTwitch.transform.Find("TitleText").GetComponent<Text>().text = "- " + this.gc.nameDB.GetName("Twitch", "Interface") + " -";
		if (this.gc.sessionDataBig.gameLanguage != "english" && this.gc.sessionDataBig.gameLanguage != "")
		{
			this.creditsTitle2.GetComponent<Text>().font = this.gc.altFont;
			this.creditsTitle3.GetComponent<Text>().font = this.gc.altFont;
			this.creditsTitle4.GetComponent<Text>().font = this.gc.altFont;
			this.creditsTitle5.GetComponent<Text>().font = this.gc.altFont;
			this.creditsTitle6.GetComponent<Text>().font = this.gc.altFont;
		}
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.gameLanguage == "koreana" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			this.creditsTitle2.GetComponent<Text>().font = this.gc.aansaFont;
			this.creditsTitle3.GetComponent<Text>().font = this.gc.aansaFont;
			this.creditsTitle4.GetComponent<Text>().font = this.gc.aansaFont;
			this.creditsTitle5.GetComponent<Text>().font = this.gc.aansaFont;
			this.creditsTitle6.GetComponent<Text>().font = this.gc.aansaFont;
			this.creditsTitle2.transform.localPosition = new Vector2(this.creditsTitle2.transform.localPosition.x, -40f);
			this.creditsTitle3.transform.localPosition = new Vector2(this.creditsTitle2.transform.localPosition.x, -160f);
			this.creditsTitle4.transform.localPosition = new Vector2(this.creditsTitle2.transform.localPosition.x, -280f);
			this.creditsTitle5.transform.localPosition = new Vector2(this.creditsTitle2.transform.localPosition.x, -400f);
			if (this.gc.chineseVersion)
			{
				if (this.gc.consoleVersion)
				{
					this.creditsTitle2.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("GameDevelopment", "Interface") + "</color>\n\nMatt Dabrowski";
					this.creditsTitle3.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("MusicAndSoundDesign", "Interface") + "</color>\n\nCraig Barnes";
					this.creditsTitle4.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("EnvironmentalArt", "Interface") + "</color>\n\nMatthew Weekes";
					this.creditsTitle5.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("ConsoleDevelopment", "Interface") + "</color>\n\nPlayEveryWare";
					this.creditsTitle6.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("PublishedBy", "Interface") + "</color>";
				}
				else
				{
					this.creditsTitle2.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("GameDevelopment", "Interface") + "</color>\n\nMatt Dabrowski";
					this.creditsTitle3.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("MusicAndSoundDesign", "Interface") + "</color>\n\nCraig Barnes";
					this.creditsTitle4.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("EnvironmentalArt", "Interface") + "</color>\n\nMatthew Weekes";
					this.creditsTitle5.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("ConsoleDevelopment", "Interface") + "</color>\n\nPlayEveryWare";
					this.creditsTitle6.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("PublishedBy", "Interface") + "</color>";
				}
			}
			else if (this.gc.consoleVersion)
			{
				this.creditsTitle2.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("GameDevelopment", "Interface") + "</color>\n\nMatt Dabrowski\n<color=orange>@madguy90</color>";
				this.creditsTitle3.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("MusicAndSoundDesign", "Interface") + "</color>\n\nCraig Barnes\n<color=orange>cb-sound.com</color>";
				this.creditsTitle4.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("EnvironmentalArt", "Interface") + "</color>\n\nMatthew Weekes\n<color=orange>@matwekpixel</color>";
				this.creditsTitle5.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("ConsoleDevelopment", "Interface") + "</color>\n\nPlayEveryWare";
				this.creditsTitle6.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("PublishedBy", "Interface") + "</color>";
			}
			else
			{
				this.creditsTitle2.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("GameDevelopment", "Interface") + "</color>\n\nMatt Dabrowski\n<color=orange>@madguy90</color>";
				this.creditsTitle3.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("MusicAndSoundDesign", "Interface") + "</color>\n\nCraig Barnes\n<color=orange>cb-sound.com</color>";
				this.creditsTitle4.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("EnvironmentalArt", "Interface") + "</color>\n\nMatthew Weekes\n<color=orange>@matwekpixel</color>";
				this.creditsTitle5.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("ConsoleDevelopment", "Interface") + "</color>\n\nPlayEveryWare";
				this.creditsTitle6.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("PublishedBy", "Interface") + "</color>";
			}
		}
		else if (!this.gc.demoMode)
		{
			this.creditsTitle2.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("GameDevelopment", "Interface") + "</color>\nMatt Dabrowski\n<color=orange>@madguy90</color>";
			this.creditsTitle3.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("MusicAndSoundDesign", "Interface") + "</color>\nCraig Barnes\n<color=orange>cb-sound.com</color>";
			this.creditsTitle4.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("EnvironmentalArt", "Interface") + "</color>\nMatthew Weekes\n<color=orange>@matwekpixel</color>";
			this.creditsTitle5.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("ConsoleDevelopment", "Interface") + "</color>\nPlayEveryWare";
			this.creditsTitle6.GetComponent<Text>().text = "<color=yellow>" + this.gc.nameDB.GetName("PublishedBy", "Interface") + "</color>";
		}
		Text component = base.transform.Find("FollowButtons").transform.Find("SequelBannerButton").transform.Find("Text").GetComponent<Text>();
		component.text = "Wishlist!";
		Text component2 = base.transform.Find("FollowButtons").transform.Find("SurveyButton").transform.Find("Text").GetComponent<Text>();
		component2.text = "SOR2 Survey";
		Text component3 = base.transform.Find("FollowButtons").transform.Find("NewsletterButton").transform.Find("Text").GetComponent<Text>();
		component3.text = "Newsletter";
		string gameLanguage = this.gc.sessionDataBig.gameLanguage;
		if (gameLanguage != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(gameLanguage);
			if (num <= 2499415067U)
			{
				if (num <= 505713757U)
				{
					if (num != 380651494U)
					{
						if (num == 505713757U)
						{
							if (gameLanguage == "brazilian")
							{
								component.text = "+ Lista de desejos!";
								component2.text = "Enquete";
								component3.text = "Boletim de Notícias";
								return;
							}
						}
					}
					else if (gameLanguage == "russian")
					{
						component.text = "В желаемое!";
						component2.text = "Опрос";
						component3.text = "Новостная рассылка";
						return;
					}
				}
				else if (num != 599131013U)
				{
					if (num == 2499415067U)
					{
						if (gameLanguage == "english")
						{
							component.text = "Wishlist!";
							component2.text = "Survey";
							component3.text = "Newsletter";
							return;
						}
					}
				}
				else if (gameLanguage == "french")
				{
					component.text = "Ajouter à la liste de souhaits!";
					component2.text = "Enquête";
					component3.text = "Bulletin";
					return;
				}
			}
			else if (num <= 3210859552U)
			{
				if (num != 2805355685U)
				{
					if (num == 3210859552U)
					{
						if (gameLanguage == "koreana")
						{
							component.text = "찜하기";
							component2.text = "조사";
							component3.text = "뉴스 레터";
							return;
						}
					}
				}
				else if (gameLanguage == "schinese")
				{
					component.text = "添加至您的愿望单";
					component2.text = "察勘";
					component3.text = "通讯";
					return;
				}
			}
			else if (num != 3405445907U)
			{
				if (num == 3719199419U)
				{
					if (gameLanguage == "spanish")
					{
						component.text = "¡Añadir a tu lista de deseados!";
						component2.text = "Encuesta";
						component3.text = "Boletin informativo";
						return;
					}
				}
			}
			else if (gameLanguage == "german")
			{
				component.text = "+ Wunschliste!";
				component2.text = "Umfrage";
				component3.text = "Newsletter";
				return;
			}
		}
		component.text = "Wishlist!";
		component2.text = "Survey";
		component3.text = "Newsletter";
	}

	private IEnumerator SetTextLate()
	{
		this.SetupMenuText2();
		yield return null;
		this.SetupMenuText2();
		yield break;
	}

	private void Start()
	{
		if (!this.gc.demoMode && this.gc.freeVersion && this.gc.sessionDataBig.checkedNewBuildBeta == "" && !this.gc.consoleVersion)
		{
			base.StartCoroutine(this.GetNewBuildBeta());
		}
		else if (this.gc.sessionDataBig.checkedNewBuildBeta == "xx")
		{
			this.DisplayNoNewBuildBeta();
		}
		else if (this.gc.sessionDataBig.checkedNewBuildBeta != "")
		{
			this.DisplayNewBuildBeta();
		}
		if (!this.gc.demoMode && !this.gc.freeVersion && this.gc.sessionDataBig.latestDevlog == "" && !this.gc.consoleVersion && !this.gc.usingUWP && !this.gc.usingUWPFake && !this.gc.usingGDK)
		{
			base.StartCoroutine(this.GetLatestDevlog());
		}
		else if (this.gc.sessionDataBig.latestDevlog != "")
		{
			this.DisplayLatestDevlog();
		}
		if (this.gc.freeVersion)
		{
			this.DisplayNoNewBuild();
		}
		if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUWP && !this.gc.usingGDK)
		{
			this.gamepadTextInputDismissed = Callback<GamepadTextInputDismissed_t>.Create(new Callback<GamepadTextInputDismissed_t>.DispatchDelegate(this.OnGamepadTextInputDismissed));
		}
	}

	private IEnumerator StartDemoInitial()
	{
		yield return null;
		this.PressedStartGame(1);
		yield break;
	}

	private IEnumerator GetNewBuild()
	{
		Text ctaText = this.websiteCTA.transform.Find("CTAtext").GetComponent<Text>();
		ctaText.text = "Checking for new versions...";
		WWW www = new WWW("http://streetsofrogue.com/currentBuild.html");
		new WWW("http://streetsofrogue.com/currentBuildBeta.html");
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			Debug.Log(www.error);
			ctaText.text = "Error retrieving version info";
		}
		else if (!this.gc.betaBranch && www.text == this.gc.version)
		{
			this.DisplayNoNewBuild();
			this.gc.sessionDataBig.checkedNewBuild = 1;
		}
		else if (this.gc.betaBranch && this.gc.version.Contains(www.text))
		{
			this.DisplayNoNewBuild();
			this.gc.sessionDataBig.checkedNewBuild = 1;
		}
		else
		{
			this.DisplayNewBuild();
			this.gc.sessionDataBig.checkedNewBuild = 2;
		}
		yield break;
	}

	private IEnumerator GetNewBuildBeta()
	{
		Text ctaText = this.websiteCTABeta.transform.Find("CTAtext").GetComponent<Text>();
		ctaText.text = "Checking for new dev builds...";
		WWW www = new WWW("http://streetsofrogue.com/currentBuildBeta.html");
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			Debug.Log(www.error);
			ctaText.text = "Error retrieving dev build info";
		}
		else if (this.gc.betaBranch && www.text == this.gc.version)
		{
			this.DisplayNoNewBuildBeta();
			this.gc.sessionDataBig.checkedNewBuildBeta = "xx";
		}
		else
		{
			this.gc.sessionDataBig.checkedNewBuildBeta = www.text;
			this.DisplayNewBuildBeta();
		}
		yield break;
	}

	public void DisplayNoNewBuild()
	{
		if (this.gc.freeVersion)
		{
			this.websiteCTA.transform.Find("CTAtext").GetComponent<Text>().text = "";
			return;
		}
		if (!this.gc.betaBranch)
		{
			this.websiteCTA.transform.Find("CTAtext").GetComponent<Text>().text = "Your version is up-to-date";
			return;
		}
		this.websiteCTA.transform.Find("CTAtext").GetComponent<Text>().text = "No new stable versions available";
	}

	public void DisplayNewBuild()
	{
		if (!this.gc.betaBranch)
		{
			this.websiteCTA.transform.Find("CTAtext").GetComponent<Text>().text = "New version available!";
		}
		else
		{
			this.websiteCTA.transform.Find("CTAtext").GetComponent<Text>().text = "New stable version available!";
		}
		this.websiteCTA.transform.Find("DownloadButton").gameObject.SetActive(true);
		this.latestDevlogButton.gameObject.SetActive(false);
	}

	public void DisplayNoNewBuildBeta()
	{
		this.websiteCTABeta.transform.Find("CTAtext").GetComponent<Text>().text = "No new dev builds available";
	}

	public void DisplayNewBuildBeta()
	{
		this.websiteCTABeta.transform.Find("CTAtext").GetComponent<Text>().text = "Current Dev Build:\n" + this.gc.sessionDataBig.checkedNewBuildBeta;
		this.websiteCTABeta.transform.Find("DownloadBetaButton").gameObject.SetActive(true);
	}

	private IEnumerator GetLatestDevlog()
	{
		WWW www = new WWW("http://streetsofrogue.com/currentDevlog.html");
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			Debug.Log(www.error);
		}
		else if (www.text.Contains("*"))
		{
			string text = "";
			foreach (char c in www.text)
			{
				if (c != '*')
				{
					text += c.ToString();
				}
			}
			this.gc.sessionDataBig.latestDevlog = text;
			this.DisplayLatestDevlog();
		}
		yield break;
	}

	public void DisplayLatestDevlog()
	{
		if (this.gc.sessionDataBig.checkedNewBuild != 2)
		{
			this.latestDevlogButton.gameObject.SetActive(true);
			this.latestDevlogButton.transform.Find("Text").GetComponent<Text>().text = "Devlog Updated " + this.gc.sessionDataBig.latestDevlog;
		}
	}

	public void SetInstructionText()
	{
		this.mainInstructionTextImage1.sprite = this.gc.playerControl.buttonA;
		this.mainInstructionTextImage2.sprite = this.gc.playerControl.buttonB;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.mainInstructionText1.text = this.gc.nameDB.GetName("MainMenuInstr1", "Interface");
			this.mainInstructionText2.text = this.gc.nameDB.GetName("MainMenuInstr2", "Interface");
			this.mainInstructionText3.text = "";
			this.mainInstructionTextImage1.gameObject.SetActive(false);
			this.mainInstructionTextImage2.gameObject.SetActive(false);
			this.mainInstructionTextImage3.gameObject.SetActive(false);
			this.mainInstructionText.gameObject.SetActive(false);
			return;
		}
		this.mainInstructionText.gameObject.SetActive(true);
		this.mainInstructionText1.text = this.gc.nameDB.GetName("MainMenuInstr3", "Interface");
		this.mainInstructionText2.text = this.gc.nameDB.GetName("MainMenuInstr4", "Interface");
		this.mainInstructionText3.text = this.gc.nameDB.GetName("MainMenuInstr5", "Interface");
		Vector3 localPosition = this.mainInstructionText1.rectTransform.localPosition;
		Vector3 localPosition2 = this.mainInstructionText2.rectTransform.localPosition;
		Vector3 localPosition3 = this.mainInstructionText3.rectTransform.localPosition;
		this.mainInstructionText1.rectTransform.localPosition = new Vector3(-100f, localPosition.y, localPosition.z);
		this.mainInstructionText2.rectTransform.localPosition = new Vector3(-100f, localPosition2.y, localPosition2.z);
		this.mainInstructionText3.rectTransform.localPosition = new Vector3(-100f, localPosition3.y, localPosition3.z);
		this.mainInstructionTextImage1.gameObject.SetActive(true);
		this.mainInstructionTextImage2.gameObject.SetActive(true);
		this.mainInstructionText3.enabled = false;
		this.mainInstructionTextImage3.enabled = false;
	}

	public void OpenMainMenu()
	{
		base.gameObject.SetActive(true);
		if (this.gc.demoMode && this.titleScreen)
		{
			base.GetComponent<CanvasGroup>().alpha = 0f;
		}
		if (!this.gc.demoMode)
		{
			this.firstUserSelect.SetActive(false);
		}
		if (this.gc.mainGUI.invInterface != null && !this.titleScreen)
		{
			this.gc.mainGUI.invInterface.HideCursorText();
			this.gc.mainGUI.invInterface.HideTooltip();
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.mainGUI2.invInterface.HideCursorText();
				this.gc.mainGUI2.invInterface.HideTooltip();
				if (this.gc.fourPlayerMode)
				{
					this.gc.mainGUI3.invInterface.HideCursorText();
					this.gc.mainGUI3.invInterface.HideTooltip();
					this.gc.mainGUI4.invInterface.HideCursorText();
					this.gc.mainGUI4.invInterface.HideTooltip();
				}
			}
		}
		this.onMenu = true;
		this.onMenuReal = true;
		if (this.gc.mainGUI.openedCharacterSelect)
		{
			this.gc.mainGUI.HideCharacterSelect();
		}
		this.gc.nonClickableGUI.GetComponent<CanvasGroup>().alpha = 0f;
		if (this.gc.gameEventsStarted)
		{
			this.gc.mainGUI.toolbar.GetComponent<CanvasGroup>().alpha = 0f;
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.nonClickableGUI2 != null)
		{
			try
			{
				this.gc.nonClickableGUI2.GetComponent<CanvasGroup>().alpha = 0f;
				this.gc.mainGUI2.toolbar.GetComponent<CanvasGroup>().alpha = 0f;
				this.gc.coopMinimapSpot.GetComponent<CanvasGroup>().alpha = 0f;
				if (this.gc.fourPlayerMode)
				{
					this.gc.nonClickableGUI3.GetComponent<CanvasGroup>().alpha = 0f;
					this.gc.mainGUI3.toolbar.GetComponent<CanvasGroup>().alpha = 0f;
					if (!this.gc.sessionDataBig.threePlayer)
					{
						this.gc.nonClickableGUI4.GetComponent<CanvasGroup>().alpha = 0f;
						this.gc.mainGUI4.toolbar.GetComponent<CanvasGroup>().alpha = 0f;
					}
				}
			}
			catch
			{
			}
		}
		if (this.gc.versionText.gameObject.activeSelf)
		{
			this.gc.versionText.gameObject.SetActive(false);
			this.gc.versionText.gameObject.SetActive(true);
		}
		else if (this.gc.versionText2.gameObject.activeSelf)
		{
			this.gc.versionText2.gameObject.SetActive(false);
			this.gc.versionText2.gameObject.SetActive(true);
		}
		this.gc.dailyRunText.gameObject.SetActive(false);
		base.StartCoroutine(this.PauseCoroutine());
		this.previousTimeScale = this.gc.mainTimeScale;
		if (this.gc.mainTimeScale == 0f)
		{
			this.previousTimeScale = 1f;
		}
		if (!this.gc.multiplayerMode && (this.gc.sessionDataBig.startedGame || this.gc.debugMode || this.gc.wasLevelEditing))
		{
			this.gc.SetTimeScaleZero();
		}
		else
		{
			try
			{
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 1, 0);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 1, 1);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 1, 2);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 1, 3);
				this.gc.mainGUI.StartCoroutine(this.gc.mainGUI.JustOpenedClosedMenuYield(true));
			}
			catch
			{
			}
		}
		if (this.gc.demoMode && this.resumeGame != null)
		{
			this.resumeGame.SetActive(false);
		}
		else if (this.titleScreen)
		{
			if (this.gc.streamingWorld)
			{
				this.canResumeSavedGame = true;
				this.canResumeSavedMultGame = true;
			}
			else if ((this.offlineSaveValid == 1 || this.gc.freeVersion) && !this.gc.demoMode)
			{
				this.resumeGame.GetComponent<Button>().interactable = false;
				Color color = this.resumeGame.transform.Find("Text").GetComponent<Text>().color;
				this.resumeGame.transform.Find("Text").GetComponent<Text>().color = new Color(color.r, color.g, color.b, 0.5f);
				this.startNewGame.GetComponent<Button>().interactable = true;
				this.startNewGame.transform.Find("Text").GetComponent<Text>().color = new Color(color.r, color.g, color.b, 1f);
			}
			else
			{
				this.canResumeSavedGame = true;
			}
			if (this.onlineHostSaveValid == 2)
			{
				this.canResumeSavedMultGame = true;
			}
			this.gc.sessionDataBig.ClearLoadouts();
		}
		else
		{
			this.resumeGame.SetActive(true);
			if (this.gc.levelType == "HomeBase" || !this.gc.serverPlayer || this.gc.questNotification.gameIsOver || this.gc.finishedLevel || this.gc.levelEditing)
			{
				this.startNewGame.GetComponent<Button>().interactable = false;
				Color color2 = this.startNewGame.transform.Find("Text").GetComponent<Text>().color;
				this.startNewGame.transform.Find("Text").GetComponent<Text>().color = new Color(color2.r, color2.g, color2.b, 0.5f);
			}
			else
			{
				this.startNewGame.GetComponent<Button>().interactable = true;
				Color color3 = this.startNewGame.transform.Find("Text").GetComponent<Text>().color;
				this.startNewGame.transform.Find("Text").GetComponent<Text>().color = new Color(color3.r, color3.g, color3.b, 1f);
			}
			base.transform.Find("FollowButtons").transform.Find("DLCBannerButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("SequelBannerButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("SurveyButton").gameObject.SetActive(false);
			base.transform.Find("FollowButtons").transform.Find("NewsletterButton").gameObject.SetActive(false);
		}
		if (!this.gc.multiplayerMode)
		{
			this.gc.audioHandler.PauseAllSounds();
		}
		if (this.gc.mainGUI.questNotification != null)
		{
			this.gc.mainGUI.questNotification.GetComponent<CanvasGroup>().alpha = 0f;
		}
		if (this.gc.playerAgent.mainGUI.statsScreen != null)
		{
			this.gc.playerAgent.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
					this.gc.playerAgent4.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
				}
			}
		}
		this.gc.SetCursorVisible(true);
		if ((!this.firstStartup && (this.gc.sessionDataBig.finishedTutorial || this.gc.freeVersion)) || this.gc.demoMode || this.gc.sessionDataBig.startedGame || this.gc.debugMode)
		{
			if ((this.titleScreen || this.gc.demoMode) && !this.canResumeSavedGame)
			{
				this.curSelected = base.transform.Find("StartNewGame").GetComponent<Selectable>();
			}
			else
			{
				this.curSelected = base.transform.Find("ResumeGame").GetComponent<Selectable>();
			}
		}
		this.resumeGame.GetComponent<MenuButtonHelper>().SetupText();
		this.startNewGame.GetComponent<MenuButtonHelper>().SetupText();
		this.SetInstructionText();
		this.gc.proTip.SetProTipEscText();
		string text = "";
		try
		{
			if (ReInput.controllers.joystickCount > 0)
			{
				text = "Joy";
			}
		}
		catch
		{
		}
		try
		{
			text = Input.GetJoystickNames()[0];
		}
		catch
		{
		}
		if ((this.firstStartup || (!this.gc.sessionDataBig.finishedTutorial && !this.gc.freeVersion)) && !this.gc.demoMode && !this.gc.sessionDataBig.startedGame && !this.gc.debugMode)
		{
			this.gc.sessionDataBig.playedLogoMenuAnimation = true;
			this.noTitleMusic = true;
			if (this.gc.consoleVersion)
			{
				if (this.gc.sessionDataBig.player1Controller != "Gamepad")
				{
					this.IncreaseControllerType();
				}
				if (this.gc.xboxVersion)
				{
					if (this.gc.consoleFunctions.GetUserName() == "")
					{
						this.onFirstUserSelect = true;
						this.OpenFirstUserSelect();
					}
					else
					{
						this.OpenFirstControllerSelectConsole();
					}
				}
				else
				{
					this.gc.saveLoad.SaveSettings();
					this.gc.saveLoad.SaveTechSettings(true);
					if (!this.gc.sessionDataBig.finishedTutorial)
					{
						this.blackScreen.SetActive(true);
						this.blackScreenCanvasGroup.alpha = 1f;
					}
					base.StartCoroutine(this.CloseFirstControllerSelectConsole2());
				}
			}
			else if (this.gc.saveLoad.couldNotCreateFile >= 5)
			{
				this.OpenFirstSaveNotification();
			}
			else if (text != "")
			{
				if (this.gc.usingSteamDeck)
				{
					if (this.gc.sessionDataBig.player1Controller != "Gamepad")
					{
						this.IncreaseControllerType();
						this.gc.saveLoad.SaveSettings();
						this.gc.saveLoad.SaveTechSettings(true);
						if (!this.gc.sessionDataBig.finishedTutorial)
						{
							this.blackScreen.SetActive(true);
							this.blackScreenCanvasGroup.alpha = 1f;
						}
						base.StartCoroutine(this.CloseFirstControllerSelectConsole2());
					}
				}
				else
				{
					this.OpenFirstControllerSelect();
				}
			}
			else
			{
				if (this.gc.sessionDataBig.player1Controller == "Gamepad")
				{
					this.IncreaseControllerType();
				}
				this.OpenFirstGraphicsSelect();
			}
		}
		else if (!this.gc.sessionDataBig.viewedReadThis && this.gc.sessionDataBig.quitToMainMenuReason != "InvitedToMatch" && this.titleScreen && !this.gc.demoMode && !this.gc.consoleVersion)
		{
			this.gc.sessionDataBig.viewedReadThis = true;
			this.gc.playerAgent.gc.unlocks.SaveUnlockData();
		}
		if (this.nuggetSlot != null)
		{
			if (this.titleScreen || this.gc.freeVersion || this.gc.demoMode || this.gc.levelEditing || this.gc.wasLevelEditing)
			{
				this.nuggetSlot.SetActive(false);
				this.mutatorList.gameObject.SetActive(false);
			}
			else
			{
				this.nuggetSlot.GetComponent<NuggetSlot>().UpdateNuggetText();
			}
		}
		if (this.gc.sessionDataBig.quitToMainMenuReason != "" && this.gc.sessionDataBig.quitToMainMenuReason != null)
		{
			if (this.gc.sessionDataBig.quitToMainMenuReason == "CancelFromCharacterSelect")
			{
				this.OpenGameStartMenu();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "OpenOnline")
			{
				this.OpenGameStartMenu();
				this.OpenMultiplayerMenu();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "CancelFromCharacterSelectMultHost")
			{
				this.gc.loadLevel.QuitToMainMenuClearStuff();
				this.OpenGameStartMenu();
				this.OpenMultiplayerMenu();
				this.OpenMultiplayerHost();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "CancelFromCharacterSelectMultJoin")
			{
				this.gc.loadLevel.QuitToMainMenuClearStuff();
				this.OpenGameStartMenu();
				this.OpenMultiplayerMenu();
				this.OpenMultiplayerJoin();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "CancelFromCharacterSelectMultLAN")
			{
				this.gc.loadLevel.QuitToMainMenuClearStuff();
				this.OpenGameStartMenu();
				this.OpenMultiplayerMenu();
				this.OpenMultiplayerLAN();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "DidDailyRun")
			{
				this.OpenGameStartMenu();
				this.OpenDailyRunScreen();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "CustomCampaign")
			{
				this.OpenGameStartMenu();
				this.OpenCustomContentMenu();
				this.OpenCampaignMenu();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "ChangedLanguage")
			{
				this.OpenSettings();
				this.OpenSettingsLanguages();
				this.gc.saveLoad.SaveSettings();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "ChangedControllerType")
			{
				this.OpenSettings();
				this.OpenControlSetup();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "ChangeButtonImages")
			{
				this.OpenSettings();
				this.gc.saveLoad.SaveSettings();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "ChangeLightingType")
			{
				this.OpenSettings();
				this.gc.saveLoad.SaveSettings();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "ChangeFontSelection")
			{
				this.OpenSettings();
				this.gc.saveLoad.SaveSettings();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "Disconnected")
			{
				if (this.gc.sessionDataBig.multGameType == "Internet")
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerJoin();
				}
				else
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerLAN();
				}
				this.notificationType = "Disconnected";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "ServerQuit")
			{
				if (this.gc.sessionDataBig.multGameType == "Internet")
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerJoin();
				}
				else
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerLAN();
				}
				this.notificationType = "ServerQuit";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "Kicked")
			{
				if (this.gc.sessionDataBig.multGameType == "Internet")
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerJoin();
				}
				else
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerLAN();
				}
				this.notificationType = "Kicked";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "WrongPassword")
			{
				this.OpenGameStartMenu();
				this.OpenMultiplayerMenu();
				this.OpenMultiplayerJoin();
				this.notificationType = "WrongPassword";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "Banned")
			{
				if (this.gc.sessionDataBig.multGameType == "Internet")
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerJoin();
				}
				else
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerLAN();
				}
				this.notificationType = "Banned";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "WrongVersion")
			{
				if (this.gc.sessionDataBig.multGameType == "Internet")
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerJoin();
				}
				else
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerLAN();
				}
				this.notificationType = "DifferentVersions";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "NotEnoughChunkPack")
			{
				this.OpenGameStartMenu();
				this.notificationType = "NotEnoughChunkPack";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "NotEnoughChunkPackMult")
			{
				this.OpenGameStartMenu();
				this.OpenMultiplayerMenu();
				this.notificationType = "NotEnoughChunkPack";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "WrongCustomContent")
			{
				if (this.gc.sessionDataBig.multGameType == "Internet")
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerJoin();
				}
				else
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerLAN();
				}
				this.notificationType = "DifferentCustomContent";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "ServerFull")
			{
				if (this.gc.sessionDataBig.multGameType == "Internet")
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerJoin();
				}
				else
				{
					this.OpenGameStartMenu();
					this.OpenMultiplayerMenu();
					this.OpenMultiplayerLAN();
				}
				this.notificationType = "ServerFull";
				this.OpenNotification();
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "InvitedToMatch")
			{
				this.OpenGameStartMenu();
				this.OpenMultiplayerMenu();
				this.OpenMultiplayerJoin();
				if (this.gc.consoleVersion)
				{
					string lobbyData = this.gc.consoleFunctions.GetLobbyData(-99, "password");
					string lobbyData2 = this.gc.consoleFunctions.GetLobbyData(-99, "version");
					this.PressedJoinMatchConsole(-99, lobbyData, lobbyData2);
				}
				else
				{
					ulong inviteLobby = this.gc.sessionDataBig.inviteLobby;
					string lobbyData3 = this.gc.steamGog.GetLobbyData(this.gc.sessionDataBig.inviteLobby, "password");
					string lobbyData4 = this.gc.steamGog.GetLobbyData(this.gc.sessionDataBig.inviteLobby, "version");
					string lobbyData5 = this.gc.steamGog.GetLobbyData(this.gc.sessionDataBig.inviteLobby, "customContent");
					this.gc.sessionDataBig.inviteLobby = 0UL;
					this.PressedJoinMatchSteam(inviteLobby, lobbyData3, lobbyData4, lobbyData5);
				}
			}
			else if (this.gc.sessionDataBig.quitToMainMenuReason == "InvitedToMatchGalaxy")
			{
				this.OpenGameStartMenu();
				this.OpenMultiplayerMenu();
				this.OpenMultiplayerJoin();
				if (this.gc.consoleVersion)
				{
					string lobbyData6 = this.gc.consoleFunctions.GetLobbyData(-99, "password");
					string lobbyData7 = this.gc.consoleFunctions.GetLobbyData(-99, "version");
					this.PressedJoinMatchConsole(-99, lobbyData6, lobbyData7);
				}
				else
				{
					base.StartCoroutine(this.JoinMatchGalaxyInvite());
				}
			}
			if (!this.gc.loadLevel.quittingToMainMenu)
			{
				this.gc.sessionDataBig.quitToMainMenuReason = "";
			}
		}
		if (this.titleScreen && !this.gc.demoMode)
		{
			Text component = base.transform.Find("CreditsTextFake").GetComponent<Text>();
			component.text = GameObject.Find("CreditsList").GetComponent<CreditsList>().GetCreditsList();
			base.StartCoroutine(this.GetCreditsTextSize(component));
		}
		try
		{
			if (this.gc.playerControl.GetAnalogNEWS(1) != "None")
			{
				this.blockSelect = true;
			}
			else
			{
				this.blockSelect = false;
			}
			if (this.gc.playerControl.GetAnalogNEWS(2) != "None")
			{
				this.blockSelect2 = true;
			}
			else
			{
				this.blockSelect2 = false;
			}
			if (this.gc.playerControl.GetAnalogNEWS(3) != "None")
			{
				this.blockSelect3 = true;
			}
			else
			{
				this.blockSelect3 = false;
			}
			if (this.gc.playerControl.GetAnalogNEWS(4) != "None")
			{
				this.blockSelect4 = true;
			}
			else
			{
				this.blockSelect4 = false;
			}
		}
		catch
		{
		}
	}

	private IEnumerator JoinMatchGalaxyInvite()
	{
		ulong mySteamID = this.gc.sessionDataBig.inviteLobby;
		bool canConnect = false;
		int numTries = 0;
		while (!canConnect && numTries < 50)
		{
			if (this.gc.usingUNetMatchmaking)
			{
				string text = this.gc.sessionDataBig.inviteLobby.ToString();
				for (int i = 0; i < this.matchHelpers.Count; i++)
				{
					if (this.matchHelpers[i].myMatch.name.Contains(text))
					{
						canConnect = true;
						break;
					}
				}
			}
			else if (this.gc.steamGog.GetLobbyData(this.gc.sessionDataBig.inviteLobby, "password") != "")
			{
				canConnect = true;
			}
			yield return new WaitForSeconds(0.1f);
			int num = numTries;
			numTries = num + 1;
		}
		if (canConnect)
		{
			string text2 = this.gc.steamGog.GetLobbyData(this.gc.sessionDataBig.inviteLobby, "password");
			string text3 = this.gc.steamGog.GetLobbyData(this.gc.sessionDataBig.inviteLobby, "version");
			string text4 = this.gc.steamGog.GetLobbyData(this.gc.sessionDataBig.inviteLobby, "customContent");
			if (this.gc.usingUNetMatchmaking)
			{
				string text5 = this.gc.sessionDataBig.inviteLobby.ToString();
				for (int j = 0; j < this.matchHelpers.Count; j++)
				{
					if (this.matchHelpers[j].myMatch.name.Contains(text5))
					{
						text2 = this.matchHelpers[j].myMatchPassword;
						text3 = this.matchHelpers[j].myMatchVersionNum;
						text4 = this.matchHelpers[j].myCustomContent;
						this.PressedJoinMatchUnet(this.matchHelpers[j].myMatch, text2, text3, text4, this.matchHelpers[j].myLobbyID, 0UL);
						break;
					}
				}
			}
			this.gc.sessionDataBig.inviteLobby = 0UL;
			if (!this.gc.usingUNetMatchmaking)
			{
				this.PressedJoinMatchSteam(mySteamID, text2, text3, text4);
			}
		}
		yield break;
	}

	public void CloseMainMenu()
	{
		if (!this.gc.demoMode || !this.gc.mainGUI.questNotification.deathSequenceBegan)
		{
			this.onMenuReal = false;
			this.gc.mainTimeScale = this.previousTimeScale;
			base.gameObject.SetActive(false);
			if (this.gc.mainGUI.questNotification != null)
			{
				this.gc.mainGUI.questNotification.GetComponent<CanvasGroup>().alpha = 1f;
			}
			if (this.gc.mainGUI.statsScreen != null)
			{
				this.gc.playerAgent.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 1f;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					this.gc.playerAgent2.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 1f;
					if (this.gc.fourPlayerMode)
					{
						this.gc.playerAgent3.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 1f;
						this.gc.playerAgent4.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 1f;
					}
				}
			}
			if (!this.gc.levelEditing)
			{
				this.gc.dailyRunText.gameObject.SetActive(true);
				this.gc.nonClickableGUI.GetComponent<CanvasGroup>().alpha = 1f;
				if (this.gc.gameEventsStarted)
				{
					this.gc.mainGUI.toolbar.GetComponent<CanvasGroup>().alpha = 1f;
				}
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					this.gc.nonClickableGUI2.GetComponent<CanvasGroup>().alpha = 1f;
					this.gc.mainGUI2.toolbar.GetComponent<CanvasGroup>().alpha = 1f;
					this.gc.coopMinimapSpot.GetComponent<CanvasGroup>().alpha = 1f;
					if (this.gc.fourPlayerMode)
					{
						this.gc.nonClickableGUI3.GetComponent<CanvasGroup>().alpha = 1f;
						this.gc.mainGUI3.toolbar.GetComponent<CanvasGroup>().alpha = 1f;
						if (!this.gc.sessionDataBig.threePlayer)
						{
							this.gc.nonClickableGUI4.GetComponent<CanvasGroup>().alpha = 1f;
							this.gc.mainGUI4.toolbar.GetComponent<CanvasGroup>().alpha = 1f;
						}
					}
				}
			}
			if (this.gc.mainGUI.invInterface != null)
			{
				this.gc.playerAgent.mainGUI.invInterface.justClosedMainMenu = true;
			}
			base.transform.Find("ResumeGame").GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			base.transform.Find("StartNewGame").GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			base.transform.Find("SettingsButton").GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			base.transform.Find("Quit").GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			base.transform.Find("ReadThisButton").GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			base.transform.Find("GiveFeedback").GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			if (this.gc.playerAgent != null && ((this.gc.playerAgent.controllerType != "Keyboard" && !this.gc.debugMode) || this.gc.hideCursor))
			{
				this.gc.SetCursorVisible(false);
			}
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.debugMode && this.gc.sessionDataBig.startedGame)
			{
				this.SetSplitScreen(false);
			}
			if (!this.gc.multiplayerMode && !this.gc.levelEditing)
			{
				this.gc.audioHandler.UnPauseAllSounds();
				return;
			}
			if (!this.gc.cinematic)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 0);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 1);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 2);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 3);
			}
			this.gc.mainGUI.StartCoroutine(this.gc.mainGUI.JustOpenedClosedMenuYield(false));
		}
	}

	private IEnumerator GetCreditsTextSize(Text creditsTextFake)
	{
		yield return null;
		this.creditsSize = creditsTextFake.GetComponent<RectTransform>().sizeDelta.y;
		Text component = this.creditsMenuContent.transform.Find("CreditsText").GetComponent<Text>();
		this.creditsMenuContent.GetComponent<RectTransform>().sizeDelta = creditsTextFake.GetComponent<RectTransform>().sizeDelta / 2f;
		component.rectTransform.localPosition = new Vector2(0f, creditsTextFake.GetComponent<RectTransform>().sizeDelta.y / 4f);
		creditsTextFake.enabled = false;
		yield break;
	}

	public void AccessVirtualKeyboard(string myType)
	{
		this.virtualKeyboardType = myType;
		this.AccessVirtualKeyboard();
	}

	public void AccessVirtualKeyboard()
	{
		string text = "";
		uint num = 9999U;
		try
		{
			if ((this.gc.sessionDataBig.usingSteam && !this.gc.usingGog) || this.gc.consoleVersion)
			{
				string text2 = this.virtualKeyboardType;
				if (text2 != null)
				{
					uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text2);
					if (num2 <= 2421891546U)
					{
						if (num2 <= 1564349129U)
						{
							if (num2 <= 971800864U)
							{
								if (num2 != 903452078U)
								{
									if (num2 == 971800864U)
									{
										if (text2 == "ClientPlayerNameButton")
										{
											text = this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text;
										}
									}
								}
								else if (text2 == "SetSeed")
								{
									text = this.gc.mainGUI.setSeedScript.setSeedInputField.text;
								}
							}
							else if (num2 != 1000499801U)
							{
								if (num2 != 1414124761U)
								{
									if (num2 == 1564349129U)
									{
										if (text2 == "FeedbackName")
										{
											text = GameObject.Find("FeedbackName").GetComponent<InputField>().text;
										}
									}
								}
								else if (text2 == "LANHostPortButton")
								{
									text = GameObject.Find("LANHostPortField").GetComponent<InputField>().text;
								}
							}
							else if (text2 == "HostPlayerNameButton")
							{
								text = GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text;
							}
						}
						else if (num2 <= 1903248944U)
						{
							if (num2 != 1814357638U)
							{
								if (num2 == 1903248944U)
								{
									if (text2 == "EnterPassword")
									{
										text = GameObject.Find("PasswordEntryField").GetComponent<InputField>().text;
									}
								}
							}
							else if (text2 == "LANPlayerNameButton")
							{
								text = GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text;
							}
						}
						else if (num2 != 2218020976U)
						{
							if (num2 != 2249787657U)
							{
								if (num2 == 2421891546U)
								{
									if (text2 == "CharacterDescription")
									{
										text = GameObject.Find("CharacterDescriptionField").GetComponent<InputField>().text;
									}
								}
							}
							else if (text2 == "TwitchChannelButton")
							{
								text = GameObject.Find("TwitchChannelField").GetComponent<InputField>().text;
							}
						}
						else if (text2 == "EnterFileName")
						{
							text = GameObject.Find("ConfigEntryField").GetComponent<InputField>().text;
						}
					}
					else if (num2 <= 3075642492U)
					{
						if (num2 <= 2578947817U)
						{
							if (num2 != 2532811085U)
							{
								if (num2 == 2578947817U)
								{
									if (text2 == "LANClientAddressButton")
									{
										text = GameObject.Find("LANClientAddressField").GetComponent<InputField>().text;
									}
								}
							}
							else if (text2 == "TwitchOAuthButton")
							{
								text = GameObject.Find("TwitchOAuthField").GetComponent<InputField>().text;
							}
						}
						else if (num2 != 2837665157U)
						{
							if (num2 != 3075376038U)
							{
								if (num2 == 3075642492U)
								{
									if (text2 == "LANClientPortButton")
									{
										text = GameObject.Find("LANClientPortField").GetComponent<InputField>().text;
									}
								}
							}
							else if (text2 == "FeedbackInput")
							{
								text = GameObject.Find("FeedbackInput").GetComponent<InputField>().text;
							}
						}
						else if (text2 == "TwitchNameButton")
						{
							text = GameObject.Find("TwitchNameField").GetComponent<InputField>().text;
						}
					}
					else if (num2 <= 3702818845U)
					{
						if (num2 != 3480861574U)
						{
							if (num2 == 3702818845U)
							{
								if (text2 == "MultFilterSpecific")
								{
									text = this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text;
								}
							}
						}
						else if (text2 == "HostPasswordButton")
						{
							text = GameObject.Find("HostPasswordField").GetComponent<InputField>().text;
						}
					}
					else if (num2 != 4036419470U)
					{
						if (num2 != 4213885000U)
						{
							if (num2 == 4236958739U)
							{
								if (text2 == "CharacterName")
								{
									text = GameObject.Find("CharacterNameField").GetComponent<InputField>().text;
								}
							}
						}
						else if (text2 == "HostNameButton")
						{
							text = GameObject.Find("HostNameField").GetComponent<InputField>().text;
							num = 12U;
						}
					}
					else if (text2 == "FeedbackEmail")
					{
						text = GameObject.Find("FeedbackEmail").GetComponent<InputField>().text;
					}
				}
			}
			bool flag = false;
			if (this.gc.consoleVersion)
			{
				flag = this.gc.consoleFunctions.AccessVirtualKeyboard(this.gc.nameDB.GetName(this.virtualKeyboardType, "Interface"), num, text);
			}
			else if (!this.gc.usingUWP && !this.gc.usingGDK && this.gc.sessionDataBig.usingSteam && !this.gc.usingGog && !this.gc.usingUWP && !this.gc.usingGDK && SteamManager.Initialized)
			{
				flag = SteamUtils.ShowGamepadTextInput(EGamepadTextInputMode.k_EGamepadTextInputModeNormal, EGamepadTextInputLineMode.k_EGamepadTextInputLineModeSingleLine, this.gc.nameDB.GetName(this.virtualKeyboardType, "Interface"), num, text);
			}
			if (flag)
			{
				this.accessingVirtualKeyboard = true;
			}
		}
		catch
		{
		}
	}

	private void OnGamepadTextInputDismissed(GamepadTextInputDismissed_t pCallback)
	{
		bool flag = false;
		string text = "";
		if (pCallback.m_bSubmitted)
		{
			SteamUtils.GetEnteredGamepadTextLength();
			SteamUtils.GetEnteredGamepadTextInput(out text, 32U);
			flag = true;
		}
		this.DismissVirtualKeyboard(flag, text);
	}

	public void DismissVirtualKeyboard(bool submitted, string returnedText)
	{
		try
		{
			if (submitted)
			{
				string text = this.virtualKeyboardType;
				if (text != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
					if (num <= 2421891546U)
					{
						if (num <= 1564349129U)
						{
							if (num <= 971800864U)
							{
								if (num != 903452078U)
								{
									if (num == 971800864U)
									{
										if (text == "ClientPlayerNameButton")
										{
											this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = returnedText;
										}
									}
								}
								else if (text == "SetSeed")
								{
									this.gc.mainGUI.setSeedScript.setSeedInputField.text = returnedText;
								}
							}
							else if (num != 1000499801U)
							{
								if (num != 1414124761U)
								{
									if (num == 1564349129U)
									{
										if (text == "FeedbackName")
										{
											GameObject.Find("FeedbackName").GetComponent<InputField>().text = returnedText;
										}
									}
								}
								else if (text == "LANHostPortButton")
								{
									GameObject.Find("LANHostPortField").GetComponent<InputField>().text = returnedText;
								}
							}
							else if (text == "HostPlayerNameButton")
							{
								GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text = returnedText;
							}
						}
						else if (num <= 1903248944U)
						{
							if (num != 1814357638U)
							{
								if (num == 1903248944U)
								{
									if (text == "EnterPassword")
									{
										GameObject.Find("PasswordEntryField").GetComponent<InputField>().text = returnedText;
										this.PressedSubmitPasswordButtonA();
									}
								}
							}
							else if (text == "LANPlayerNameButton")
							{
								GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text = returnedText;
							}
						}
						else if (num != 2218020976U)
						{
							if (num != 2249787657U)
							{
								if (num == 2421891546U)
								{
									if (text == "CharacterDescription")
									{
										GameObject.Find("CharacterDescriptionField").GetComponent<InputField>().text = returnedText;
									}
								}
							}
							else if (text == "TwitchChannelButton")
							{
								GameObject.Find("TwitchChannelField").GetComponent<InputField>().text = returnedText;
							}
						}
						else if (text == "EnterFileName")
						{
							GameObject.Find("ConfigEntryField").GetComponent<InputField>().text = returnedText;
						}
					}
					else if (num <= 3075642492U)
					{
						if (num <= 2578947817U)
						{
							if (num != 2532811085U)
							{
								if (num == 2578947817U)
								{
									if (text == "LANClientAddressButton")
									{
										GameObject.Find("LANClientAddressField").GetComponent<InputField>().text = returnedText;
									}
								}
							}
							else if (text == "TwitchOAuthButton")
							{
								GameObject.Find("TwitchOAuthField").GetComponent<InputField>().text = returnedText;
							}
						}
						else if (num != 2837665157U)
						{
							if (num != 3075376038U)
							{
								if (num == 3075642492U)
								{
									if (text == "LANClientPortButton")
									{
										GameObject.Find("LANClientPortField").GetComponent<InputField>().text = returnedText;
									}
								}
							}
							else if (text == "FeedbackInput")
							{
								GameObject.Find("FeedbackInput").GetComponent<InputField>().text = returnedText;
							}
						}
						else if (text == "TwitchNameButton")
						{
							GameObject.Find("TwitchNameField").GetComponent<InputField>().text = returnedText;
						}
					}
					else if (num <= 3702818845U)
					{
						if (num != 3480861574U)
						{
							if (num == 3702818845U)
							{
								if (text == "MultFilterSpecific")
								{
									this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = returnedText;
								}
							}
						}
						else if (text == "HostPasswordButton")
						{
							GameObject.Find("HostPasswordField").GetComponent<InputField>().text = returnedText;
						}
					}
					else if (num != 4036419470U)
					{
						if (num != 4213885000U)
						{
							if (num == 4236958739U)
							{
								if (text == "CharacterName")
								{
									GameObject.Find("CharacterNameField").GetComponent<InputField>().text = returnedText;
								}
							}
						}
						else if (text == "HostNameButton")
						{
							GameObject.Find("HostNameField").GetComponent<InputField>().text = returnedText;
						}
					}
					else if (text == "FeedbackEmail")
					{
						GameObject.Find("FeedbackEmail").GetComponent<InputField>().text = returnedText;
					}
				}
			}
			else
			{
				string text = this.virtualKeyboardType;
				if (text != null && text == "EnterPassword")
				{
					this.ClosePasswordEntry();
				}
			}
		}
		catch
		{
		}
		this.gc.StartCoroutine(this.StopAccessingVirtualKeyboard());
	}

	private IEnumerator StopAccessingVirtualKeyboard()
	{
		yield return null;
		this.accessingVirtualKeyboard = false;
		yield break;
	}

	private void SetSplitScreen(bool startingGame)
	{
		if (!startingGame)
		{
			if (this.gc.splitScreen)
			{
				this.gc.cameraScript.gameObject.SetActive(true);
			}
			if (this.gc.cameraScript.originalCamera.aspect < 1.7f || this.gc.cameraScript.originalCamera.aspect > 1.8f)
			{
				this.gc.splitScreenMode = "Full";
				this.gc.splitScreenModeFourPlayer = "Full";
			}
			else
			{
				this.gc.splitScreenMode = this.gc.sessionDataBig.splitScreenMode;
				this.gc.splitScreenModeFourPlayer = this.gc.sessionDataBig.splitScreenModeFourPlayer;
			}
			if (this.gc.splitScreen)
			{
				this.gc.cameraScript.gameObject.SetActive(false);
			}
			return;
		}
		if (this.gc.cameraScript.GetComponent<Camera>().aspect < 1.7f || this.gc.cameraScript.GetComponent<Camera>().aspect > 1.8f)
		{
			this.gc.splitScreenMode = "Full";
			this.gc.splitScreenModeFourPlayer = "Full";
			return;
		}
		this.gc.splitScreenMode = this.gc.sessionDataBig.splitScreenMode;
		this.gc.splitScreenModeFourPlayer = this.gc.sessionDataBig.splitScreenModeFourPlayer;
	}

	public void OpenReadThis()
	{
		if (this.gc.demoMode)
		{
			this.gc.sessionDataBig.player1Controller = "Gamepad";
			this.gc.sessionDataBig.player2Controller = "Gamepad";
			this.PressedStartGame(2);
			return;
		}
		if (!this.gc.freeVersion)
		{
			this.OpenCreditsMenu();
			return;
		}
		this.readThis.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.readThis.transform.Find("ReadThisCloseButton").GetComponent<Selectable>();
		if (this.gc.freeVersion)
		{
			this.readThis.transform.Find("FreeText").gameObject.SetActive(true);
			return;
		}
		this.readThis.transform.Find("SteamText").gameObject.SetActive(true);
	}

	public void CloseReadThis()
	{
		this.readThis.SetActive(false);
		this.yesNoScreen.gameObject.SetActive(false);
		foreach (object obj in this.characterSelect.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = base.transform.Find("ReadThisButton").GetComponent<Selectable>();
	}

	public void OpenFeedbackInfo()
	{
		this.feedbackInfo.SetActive(true);
	}

	public void CloseFeedbackInfo()
	{
		this.feedbackInfo.SetActive(false);
	}

	public void OpenGameStartMenu()
	{
		if (this.gc.demoMode)
		{
			return;
		}
		this.gameStartMenu.SetActive(true);
		this.instructionText = this.gameStartMenu.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.gameStartMenuContent.transform.Find("QuickStartButton").GetComponent<Selectable>();
	}

	public void CloseGameStartMenu()
	{
		if (this.gameStartMenu != null)
		{
			this.gameStartMenu.SetActive(false);
			foreach (object obj in this.gameStartMenuContent.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		this.curSelected = base.transform.Find("StartNewGame").GetComponent<Selectable>();
	}

	public void FindRandomMutators()
	{
		List<Unlock> list = new List<Unlock>();
		list.Add(this.gc.unlocks.GetUnlock("NoGuns", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("NoMelee", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("RocketLaunchers", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("InfiniteAmmo", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("InfiniteAmmoNormalWeapons", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("InfiniteMeleeDurability", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("HalfHealth", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("FullHealth", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("EveryoneHatesYou", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("SpeedUp", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("ZombieMutator", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("RogueVision", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("ExplodingBodies", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("NoCops", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("MixedUpLevels", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("SupercopsReplaceCops", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("ManyWerewolf", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("HighCost", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("AssassinsEveryLevel", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("DoctorsMoreImportant", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("BigKnockbackForAll", "Challenge"));
		list.Add(this.gc.unlocks.GetUnlock("NoCowards", "Challenge"));
		if (this.gc.levelFeeling != "FindBombs" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.sessionData.nextLevelFeeling != "FindBombs" && this.gc.sessionData.nextLevelFeeling != "HarmAtIntervals")
		{
			list.Add(this.gc.unlocks.GetUnlock("TimeLimit", "Challenge"));
			list.Add(this.gc.unlocks.GetUnlock("TimeLimitQuestsGiveMoreTime", "Challenge"));
		}
		int num = this.gc.Choose<int>(1, 1, new int[] { 1, 2, 2 });
		string text = "";
		string text2 = "";
		int num2 = 0;
		string unlockName;
		do
		{
			unlockName = list[global::UnityEngine.Random.Range(0, list.Count)].unlockName;
			num2++;
		}
		while (this.gc.challenges.Contains(unlockName) && num2 < 100);
		num2 = 0;
		if (num > 1)
		{
			Unlock unlock;
			do
			{
				unlock = list[global::UnityEngine.Random.Range(0, list.Count)];
				text = unlock.unlockName;
				num2++;
			}
			while ((text == unlockName || unlock.cancellations.Contains(unlockName) || this.gc.challenges.Contains(text)) && num2 < 100);
		}
		if (this.gc.serverPlayer)
		{
			List<string> list2 = new List<string>();
			for (int i = 0; i < this.gc.challenges.Count; i++)
			{
				list2.Add(this.gc.challenges[i]);
			}
			bool flag;
			do
			{
				flag = false;
				for (int j = 0; j < this.gc.challenges.Count; j++)
				{
					string text3 = this.gc.challenges[j];
					if (!(text3 == "RandomMutators") && !(text3 == "NoSlums") && !(text3 == "NoIndustrial") && !(text3 == "NoPark") && !(text3 == "NoDowntown") && !(text3 == "NoUptown") && !(text3 == "Endless") && !(text3 == "Sandbox") && !(text3 == "RandomLevelThemes") && !(text3 == "NewCharacterEveryLevel") && !(text3 == "LevelFeelingsEveryLevel") && !(text3 == "NoLevelFeelings") && !(text3 == "ContinuesMode") && !(text3 == "QuickGame") && !text3.Contains("NoD_") && !this.gc.originalChallenges.Contains(text3))
					{
						this.gc.challenges.Remove(text3);
						flag = true;
						break;
					}
				}
			}
			while (flag);
			this.gc.challenges.Add(unlockName);
			if (text != "" && text != null)
			{
				this.gc.challenges.Add(text);
			}
			if (text2 != "" && text2 != null)
			{
				this.gc.challenges.Add(text2);
			}
			this.gc.sessionDataBig.challenges = this.gc.challenges;
			this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
			this.gc.SetDailyRunText();
		}
	}

	public void OpenDailyRunScreen()
	{
		this.dailyRunScreen.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.dailyRunScreenContent.transform.Find("StartDailyRunButton").GetComponent<Selectable>();
		this.instructionText = this.dailyRunScreen.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.dailyRunDate = DateTime.UtcNow.ToUniversalTime().ToString("yyyy-MM-dd");
		this.dailyRunSeed = this.dailyRunDate;
		global::UnityEngine.Random.InitState(this.dailyRunSeed.GetHashCode());
		List<string> slotAgentTypes = GameObject.Find("CharacterSelectMenu").GetComponent<CharacterSelect>().slotAgentTypes;
		this.dailyRunCharacter = slotAgentTypes[global::UnityEngine.Random.Range(0, slotAgentTypes.Count - 1)];
		List<Unlock> list = new List<Unlock>();
		for (int i = 0; i < this.gc.sessionDataBig.challengeUnlocks.Count; i++)
		{
			if (!this.gc.sessionDataBig.challengeUnlocks[i].unavailable)
			{
				list.Add(this.gc.sessionDataBig.challengeUnlocks[i]);
			}
		}
		this.dailyRunMutatorCount = this.gc.Choose<int>(1, 1, new int[] { 1, 2, 2, 3 });
		this.dailyRunMutator = "";
		this.dailyRunMutator2 = "";
		this.dailyRunMutator3 = "";
		Unlock unlock = null;
		Unlock unlock2 = null;
		Unlock unlock3 = list[global::UnityEngine.Random.Range(0, list.Count)];
		this.dailyRunMutator = unlock3.unlockName;
		if (this.dailyRunMutatorCount > 1)
		{
			do
			{
				unlock = list[global::UnityEngine.Random.Range(0, list.Count)];
				this.dailyRunMutator2 = unlock.unlockName;
			}
			while (this.dailyRunMutator2 == this.dailyRunMutator || unlock.cancellations.Contains(this.dailyRunMutator));
		}
		if (this.dailyRunMutatorCount > 2)
		{
			do
			{
				unlock2 = list[global::UnityEngine.Random.Range(0, list.Count)];
				this.dailyRunMutator3 = unlock2.unlockName;
			}
			while (this.dailyRunMutator3 == this.dailyRunMutator || unlock2.cancellations.Contains(this.dailyRunMutator) || this.dailyRunMutator3 == this.dailyRunMutator2 || unlock2.cancellations.Contains(this.dailyRunMutator2));
		}
		this.dailyRunClockCoroutine = base.StartCoroutine(this.DailyRunClock());
		Text component = this.dailyRunScreenContent.transform.Find("DailyRunInfoText").GetComponent<Text>();
		Text component2 = this.dailyRunScreenContent.transform.Find("DailyRunMutatorDetailsText").GetComponent<Text>();
		component.text = string.Concat(new string[]
		{
			this.gc.nameDB.GetName("Date", "Interface"),
			": <color=yellow>",
			this.dailyRunDate,
			"</color>\n",
			this.gc.nameDB.GetName("Class", "Interface"),
			": <color=yellow>",
			this.gc.nameDB.GetName(this.dailyRunCharacter, "Agent"),
			"</color>"
		});
		component2.text = "<color=yellow>" + this.gc.nameDB.GetName(this.dailyRunMutator, "Unlock") + "</color>: " + this.gc.nameDB.GetName("D_" + this.dailyRunMutator, "Unlock");
		if (unlock != null)
		{
			Text text = component2;
			text.text = string.Concat(new string[]
			{
				text.text,
				"\n<color=yellow>",
				this.gc.nameDB.GetName(this.dailyRunMutator2, "Unlock"),
				"</color>: ",
				this.gc.nameDB.GetName("D_" + this.dailyRunMutator2, "Unlock")
			});
		}
		if (unlock2 != null)
		{
			Text text = component2;
			text.text = string.Concat(new string[]
			{
				text.text,
				"\n<color=yellow>",
				this.gc.nameDB.GetName(this.dailyRunMutator3, "Unlock"),
				"</color>: ",
				this.gc.nameDB.GetName("D_" + this.dailyRunMutator3, "Unlock")
			});
		}
	}

	private IEnumerator DailyRunClock()
	{
		string myText = this.gc.nameDB.GetName("NextDailyRun", "Interface") + ": <color=yellow>";
		Text dailyRunClockText = this.dailyRunScreenContent.transform.Find("DailyRunClockText").GetComponent<Text>();
		do
		{
			string text = (23 - DateTime.UtcNow.ToUniversalTime().Hour).ToString("00");
			string text2 = (59 - DateTime.UtcNow.ToUniversalTime().Minute).ToString("00");
			string text3 = (59 - DateTime.UtcNow.ToUniversalTime().Second).ToString("00");
			dailyRunClockText.text = string.Concat(new string[] { myText, text, ":", text2, ":", text3, "</color>" });
			if (this.dailyRunDate != DateTime.UtcNow.ToUniversalTime().ToString("yyyy-MM-dd"))
			{
				this.RestartDailyRun();
			}
			yield return null;
		}
		while (this.dailyRunSeed != "");
		yield break;
	}

	public void RestartDailyRun()
	{
		Debug.Log("RestartDailyRun");
		this.CloseDailyRunScreen();
		this.OpenDailyRunScreen();
	}

	public void CloseDailyRunScreen()
	{
		this.dailyRunScreen.SetActive(false);
		foreach (object obj in this.dailyRunScreenContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		if (this.gameStartMenuContent != null)
		{
			this.curSelected = this.gameStartMenuContent.transform.Find("DailyRunButton").GetComponent<Selectable>();
		}
		base.StopCoroutine(this.dailyRunClockCoroutine);
	}

	public void OpenCreditsMenu()
	{
		this.creditsMenu.SetActive(true);
		this.instructionText = this.creditsMenu.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		Text component = this.creditsMenuContent.transform.Find("CreditsText").GetComponent<Text>();
		component.text = GameObject.Find("CreditsList").GetComponent<CreditsList>().GetCreditsList();
		component.text += "\n";
		this.curNumChoices = 20f;
		this.curScrollBar = this.creditsMenu.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.creditsMenu.transform.Find("DoneButtonCreditsMenu").GetComponent<Selectable>();
	}

	private IEnumerator OpenCreditsMenu2()
	{
		yield return new WaitForEndOfFrame();
		Text component = this.creditsMenuContent.transform.Find("CreditsText").GetComponent<Text>();
		this.creditsMenuContent.GetComponent<RectTransform>().sizeDelta = component.GetComponent<RectTransform>().sizeDelta / 2f;
		component.rectTransform.localPosition = new Vector2(0f, component.GetComponent<RectTransform>().sizeDelta.y / 4f);
		this.curScrollBar = this.creditsMenu.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		yield return null;
		this.curScrollBar.value = 1f;
		yield return null;
		this.curScrollBar.value = 1f;
		yield break;
	}

	public void CloseCreditsMenu()
	{
		if (this.creditsMenu != null)
		{
			this.creditsMenu.SetActive(false);
			this.creditsMenu.transform.Find("DoneButtonCreditsMenu").GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		}
		if (this.gameStartMenuContent != null)
		{
			this.curSelected = (this.curSelected = base.transform.Find("ReadThisButton").GetComponent<Selectable>());
		}
	}

	public void OpenCustomContentMenu()
	{
		if (this.multiplayerMenu.activeSelf)
		{
			this.customContentFromMultiplayer = true;
		}
		this.customContentMenu.SetActive(true);
		this.instructionText = this.customContentMenu.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.customContentMenuContent.transform.Find("LoadCampaignButton").GetComponent<Selectable>();
		if (this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK || this.gc.usingGDK)
		{
			this.customContentMenu.transform.Find("WorkshopButtonButton").gameObject.SetActive(false);
		}
	}

	public void CloseCustomContentMenu()
	{
		if (this.customContentMenu != null)
		{
			this.customContentMenu.SetActive(false);
			foreach (object obj in this.customContentMenuContent.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		if (this.customContentFromMultiplayer)
		{
			this.customContentFromMultiplayer = false;
			if (this.multiplayerMenuContent != null)
			{
				this.curSelected = this.multiplayerMenuContent.transform.Find("MultCustomContentMenuButton").GetComponent<Selectable>();
				return;
			}
		}
		else if (this.gameStartMenuContent != null)
		{
			this.curSelected = this.gameStartMenuContent.transform.Find("CustomContentMenuButton").GetComponent<Selectable>();
		}
	}

	public string GetCustomContentDir(string dirType)
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		return text + "/" + dirType + "/";
	}

	public void OpenCampaignMenu()
	{
		this.campaignMenu.SetActive(true);
		this.instructionText = this.campaignMenu.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.campaignHelpers.Clear();
		for (int i = 0; i < this.matchesGo.Count; i++)
		{
			global::UnityEngine.Object.Destroy(this.matchesGo[i]);
		}
		this.matchesGo.Clear();
		RectTransform component = this.campaignBrowserContent.GetComponent<RectTransform>();
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		List<string> fullCampaignFileList = this.gc.menuGUI.GetFullCampaignFileList();
		for (int j = 0; j < fullCampaignFileList.Count; j++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.campaignListingPrefab, Vector3.zero, Quaternion.Euler(0f, 0f, 0f), this.campaignBrowserContent.transform);
			gameObject.GetComponent<RectTransform>().localScale = Vector3.one;
			gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 1f);
			gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 1f);
			gameObject.GetComponent<RectTransform>().localPosition = new Vector2(-20f, (float)(j * -60 + this.matchListingYOffset));
			gameObject.name = "CampaignListing" + j.ToString();
			if (fullCampaignFileList[j].Contains("_xxD"))
			{
				fullCampaignFileList[j] = fullCampaignFileList[j].Replace("_xxD", "");
				gameObject.GetComponent<MenuButtonHelper>().downloadsDir = true;
			}
			else
			{
				gameObject.GetComponent<MenuButtonHelper>().downloadsDir = false;
			}
			gameObject.transform.Find("CampaignName").GetComponent<Text>().text = fullCampaignFileList[j];
			this.matchesGo.Add(gameObject);
			this.campaignHelpers.Add(gameObject.GetComponent<MenuButtonHelper>());
			component.sizeDelta = new Vector2(component.rect.width, (float)((j + 1) * 60 + 10));
		}
		if (this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
		{
			this.campaignMenu.transform.Find("CampaignMenuInstructions").GetComponent<Text>().text = this.gc.nameDB.GetName("CampaignMenuInstructions", "Interface") + " " + text + "/Campaigns/";
		}
		else
		{
			this.campaignMenu.transform.Find("CampaignMenuInstructions").GetComponent<Text>().text = string.Concat(new string[]
			{
				this.gc.nameDB.GetName("CampaignMenuInstructions", "Interface"),
				" ",
				text,
				"/Campaigns/ + ",
				text,
				"/CampaignDownloads/"
			});
		}
		if (fullCampaignFileList.Count > 0)
		{
			this.campaignBrowser.transform.Find("CampaignBrowserMessage").GetComponent<Text>().text = "";
			this.curSelected = this.campaignHelpers[0].GetComponent<Selectable>();
		}
		else
		{
			this.campaignBrowser.transform.Find("CampaignBrowserMessage").GetComponent<Text>().text = this.gc.nameDB.GetName("NoCampaigns", "Interface");
			this.curSelected = this.campaignMenuContent.transform.Find("GoBackCampaignMenu").GetComponent<Selectable>();
		}
		base.StartCoroutine(this.SetCampaignListingScrolling(true));
	}

	public void CloseCampaignMenu()
	{
		if (this.campaignMenu != null)
		{
			this.campaignMenu.SetActive(false);
			foreach (object obj in this.campaignMenuContent.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		this.campaignHelpers.Clear();
		if (this.gameStartMenuContent != null)
		{
			this.curSelected = this.customContentMenuContent.transform.Find("LoadCampaignButton").GetComponent<Selectable>();
			this.instructionText = this.customContentMenu.transform.Find("InstructionText").GetComponent<Text>();
		}
	}

	public void OpenChunkPackMenu()
	{
		this.chunkPackMenu.SetActive(true);
		this.instructionText = this.chunkPackMenu.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.chunkPackHelpers.Clear();
		for (int i = 0; i < this.matchesGo.Count; i++)
		{
			global::UnityEngine.Object.Destroy(this.matchesGo[i]);
		}
		this.matchesGo.Clear();
		RectTransform component = this.chunkPackBrowserContent.GetComponent<RectTransform>();
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		List<string> fullChunkPackFileList = this.gc.menuGUI.GetFullChunkPackFileList();
		for (int j = 0; j < fullChunkPackFileList.Count; j++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.chunkPackListingPrefab, Vector3.zero, Quaternion.Euler(0f, 0f, 0f), this.chunkPackBrowserContent.transform);
			gameObject.GetComponent<RectTransform>().localScale = Vector3.one;
			gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 1f);
			gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 1f);
			gameObject.GetComponent<RectTransform>().localPosition = new Vector2(-20f, (float)(j * -60 + this.matchListingYOffset));
			gameObject.name = "ChunkPackListing" + j.ToString();
			gameObject.GetComponent<MenuButtonHelper>().isChunkPack = true;
			if (fullChunkPackFileList[j].Contains("_xxD"))
			{
				fullChunkPackFileList[j] = fullChunkPackFileList[j].Replace("_xxD", "");
				gameObject.GetComponent<MenuButtonHelper>().downloadsDir = true;
			}
			else
			{
				gameObject.GetComponent<MenuButtonHelper>().downloadsDir = false;
			}
			gameObject.transform.Find("ChunkPackName").GetComponent<Text>().text = fullChunkPackFileList[j];
			this.matchesGo.Add(gameObject);
			this.chunkPackHelpers.Add(gameObject.GetComponent<MenuButtonHelper>());
			component.sizeDelta = new Vector2(component.rect.width, (float)((j + 1) * 60 + 10));
		}
		if (this.customContentFromMultiplayer)
		{
			this.chunkPackMenuContent.transform.Find("StartChunkPackGame").gameObject.SetActive(false);
			this.chunkPackMenuContent.transform.Find("ChunkPackModeButton").localPosition = new Vector2(0f, 25f);
			this.chunkPackMenuContent.transform.Find("GoBackChunkPackMenu").localPosition = new Vector2(0f, -25f);
		}
		else
		{
			this.chunkPackMenuContent.transform.Find("StartChunkPackGame").gameObject.SetActive(true);
			this.chunkPackMenuContent.transform.Find("ChunkPackModeButton").localPosition = new Vector2(0f, 0f);
			this.chunkPackMenuContent.transform.Find("GoBackChunkPackMenu").localPosition = new Vector2(0f, -50f);
		}
		if (this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
		{
			this.chunkPackMenu.transform.Find("ChunkPackMenuInstructions").GetComponent<Text>().text = this.gc.nameDB.GetName("ChunkPackMenuInstructions", "Interface") + " " + text + "/ChunkPacks/";
		}
		else
		{
			this.chunkPackMenu.transform.Find("ChunkPackMenuInstructions").GetComponent<Text>().text = string.Concat(new string[]
			{
				this.gc.nameDB.GetName("ChunkPackMenuInstructions", "Interface"),
				" ",
				text,
				"/ChunkPacks/ + ",
				text,
				"/ChunkPackDownloads/"
			});
		}
		if (fullChunkPackFileList.Count > 0)
		{
			this.chunkPackBrowser.transform.Find("ChunkPackBrowserMessage").GetComponent<Text>().text = "";
			this.curSelected = this.chunkPackHelpers[0].GetComponent<Selectable>();
		}
		else
		{
			this.chunkPackBrowser.transform.Find("ChunkPackBrowserMessage").GetComponent<Text>().text = this.gc.nameDB.GetName("NoChunkPacks", "Interface");
			this.curSelected = this.chunkPackMenuContent.transform.Find("GoBackChunkPackMenu").GetComponent<Selectable>();
		}
		this.SetChunkPackModeText();
		base.StartCoroutine(this.SetChunkPackListingScrolling(true));
		if (this.customContentFromMultiplayer && this.gc.sessionDataBig.multChunkPackData != null)
		{
			this.selectedChunkPacksReal = this.gc.sessionDataBig.multChunkPackData;
		}
	}

	public void CloseChunkPackMenu()
	{
		if (this.chunkPackMenu != null)
		{
			this.chunkPackMenu.SetActive(false);
			foreach (object obj in this.chunkPackMenuContent.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		this.chunkPackHelpers.Clear();
		this.selectedChunkPacks.Clear();
		this.selectedChunkPacksReal.Clear();
		this.chunkPackMode = false;
		if (this.gameStartMenuContent != null)
		{
			this.curSelected = this.customContentMenuContent.transform.Find("LoadChunkPackButton").GetComponent<Selectable>();
			this.instructionText = this.customContentMenu.transform.Find("InstructionText").GetComponent<Text>();
		}
		if (this.customContentFromMultiplayer && this.gc.sessionDataBig.multChunkPackData != null && this.gc.sessionDataBig.multChunkPackData.Count > 0)
		{
			this.CloseCustomContentMenu();
		}
	}

	public CampaignData LoadFileCampaign(string fileName, bool fromDownloads)
	{
		string text = "/Campaigns/";
		if (fromDownloads)
		{
			text = "/CampaignDownloads/";
		}
		string text2 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		Directory.Exists(string.Concat(new string[] { text2, text, "/", fileName, "/" }));
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(string.Concat(new string[] { text2, text, "/", fileName, "/", fileName, ".dat" }), FileMode.Open);
		CampaignData campaignData = (CampaignData)binaryFormatter.Deserialize(fileStream);
		fileStream.Close();
		return campaignData;
	}

	public ChunkPackData LoadFileChunkPack(string fileName, bool fromDownloads)
	{
		string text = "/ChunkPacks/";
		if (fromDownloads)
		{
			text = "/ChunkPackDownloads/";
		}
		string text2 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		Directory.Exists(string.Concat(new string[] { text2, text, "/", fileName, "/" }));
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(string.Concat(new string[] { text2, text, "/", fileName, "/", fileName, ".dat" }), FileMode.Open);
		ChunkPackData chunkPackData = (ChunkPackData)binaryFormatter.Deserialize(fileStream);
		fileStream.Close();
		return chunkPackData;
	}

	public List<string> GetFullCampaignFileList()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Campaigns/"))
		{
			Directory.CreateDirectory(text + "/Campaigns/");
		}
		if (!Directory.Exists(text + "/CampaignDownloads/"))
		{
			Directory.CreateDirectory(text + "/CampaignDownloads/");
		}
		DirectoryInfo[] array = new DirectoryInfo(text + "/Campaigns/").GetDirectories();
		int num = array.Length;
		List<string> list = new List<string>();
		for (int i = 0; i < num; i++)
		{
			string text2 = array[i].Name.ToString();
			if (!text2.Contains("Backup") && Directory.Exists(text + "/Campaigns/" + text2) && File.Exists(string.Concat(new string[] { text, "/Campaigns/", text2, "/", text2, ".dat" })))
			{
				try
				{
					list.Add(text2);
				}
				catch
				{
					Debug.LogError("Couldn't load campaign data!");
				}
			}
		}
		array = new DirectoryInfo(text + "/CampaignDownloads/").GetDirectories();
		num = array.Length;
		for (int j = 0; j < num; j++)
		{
			string text3 = array[j].Name.ToString();
			if (!text3.Contains("Backup") && Directory.Exists(text + "/CampaignDownloads/" + text3) && File.Exists(string.Concat(new string[] { text, "/CampaignDownloads/", text3, "/", text3, ".dat" })))
			{
				try
				{
					list.Add(text3 + "_xxD");
				}
				catch
				{
					Debug.LogError("Couldn't load campaign data!");
				}
			}
		}
		return list;
	}

	public List<string> GetFullChunkPackFileList()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/ChunkPacks/"))
		{
			Directory.CreateDirectory(text + "/ChunkPacks/");
		}
		if (!Directory.Exists(text + "/ChunkPackDownloads/"))
		{
			Directory.CreateDirectory(text + "/ChunkPackDownloads/");
		}
		DirectoryInfo[] array = new DirectoryInfo(text + "/ChunkPacks/").GetDirectories();
		int num = array.Length;
		List<string> list = new List<string>();
		for (int i = 0; i < num; i++)
		{
			string text2 = array[i].Name.ToString();
			if (!text2.Contains("Backup") && Directory.Exists(text + "/ChunkPacks/" + text2) && File.Exists(string.Concat(new string[] { text, "/ChunkPacks/", text2, "/", text2, ".dat" })))
			{
				try
				{
					list.Add(text2);
				}
				catch
				{
					Debug.LogError("Couldn't load chunk pack data!");
				}
			}
		}
		array = new DirectoryInfo(text + "/ChunkPackDownloads/").GetDirectories();
		num = array.Length;
		for (int j = 0; j < num; j++)
		{
			string text3 = array[j].Name.ToString();
			if (!text3.Contains("Backup") && Directory.Exists(text + "/ChunkPackDownloads/" + text3) && File.Exists(string.Concat(new string[] { text, "/ChunkPackDownloads/", text3, "/", text3, ".dat" })))
			{
				try
				{
					list.Add(text3 + "_xxD");
				}
				catch
				{
					Debug.LogError("Couldn't load chunk pack data!");
				}
			}
		}
		return list;
	}

	public void SetMultCustomContentText()
	{
		if (!this.gc.consoleVersion)
		{
			if (this.gc.sessionDataBig.multCampaignData != null)
			{
				base.transform.Find("MultCustomContentText").GetComponent<Text>().text = this.gc.nameDB.GetName("MultCustomCampaign", "Interface") + ":\n" + this.gc.sessionDataBig.multCampaignData.campaignName;
				this.multiplayerMenuContent.transform.Find("MultCustomContentMenuButton").GetComponent<MenuButtonHelper>().myText.text = this.gc.nameDB.GetName("RemoveCustomContent", "Interface");
				return;
			}
			if (this.gc.sessionDataBig.multChunkPackData != null)
			{
				if (this.gc.sessionDataBig.multChunkPackData.Count > 0)
				{
					string text = this.gc.nameDB.GetName("MultChunkPack", "Interface") + ":\n";
					for (int i = 0; i < this.gc.sessionDataBig.multChunkPackData.Count; i++)
					{
						if (i != 0)
						{
							text += "\n";
						}
						text += this.gc.sessionDataBig.multChunkPackData[i].chunkPackName;
					}
					base.transform.Find("MultCustomContentText").GetComponent<Text>().text = text;
					this.multiplayerMenuContent.transform.Find("MultCustomContentMenuButton").GetComponent<MenuButtonHelper>().myText.text = this.gc.nameDB.GetName("RemoveCustomContent", "Interface");
					return;
				}
				base.transform.Find("MultCustomContentText").GetComponent<Text>().text = "";
				this.multiplayerMenuContent.transform.Find("MultCustomContentMenuButton").GetComponent<MenuButtonHelper>().myText.text = this.gc.nameDB.GetName("MultCustomContentMenuButton", "Interface");
				return;
			}
			else
			{
				base.transform.Find("MultCustomContentText").GetComponent<Text>().text = "";
				this.multiplayerMenuContent.transform.Find("MultCustomContentMenuButton").GetComponent<MenuButtonHelper>().myText.text = this.gc.nameDB.GetName("MultCustomContentMenuButton", "Interface");
			}
		}
	}

	public void OpenMultiplayerMenu()
	{
		this.multiplayerMenu.SetActive(true);
		this.instructionText = this.multiplayerMenu.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.multiplayerMenuContent.transform.Find("MultiplayerHostButton").GetComponent<Selectable>();
		this.SetMultCustomContentText();
	}

	public void CloseMultiplayerMenu()
	{
		if (this.multiplayerMenu != null)
		{
			this.multiplayerMenu.SetActive(false);
			foreach (object obj in this.multiplayerMenuContent.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		if (this.gameStartMenuContent != null)
		{
			this.curSelected = this.gameStartMenuContent.transform.Find("MultiplayerMenuButton").GetComponent<Selectable>();
		}
		base.transform.Find("MultCustomContentText").GetComponent<Text>().text = "";
	}

	private IEnumerator FindExternalIP()
	{
		yield return null;
		yield break;
	}

	private IEnumerator FindFakePing()
	{
		yield return null;
		yield break;
	}

	public void OpenMultiplayerHost()
	{
		if (this.gc.sessionDataBig.externalIP == "" || this.gc.sessionDataBig.externalIP == null || this.gc.sessionDataBig.externalIP == "UNASSIGNED_SYSTEM_ADDRESS")
		{
			base.StartCoroutine(this.FindExternalIP());
		}
		this.multiplayerHost.SetActive(true);
		this.instructionText = this.multiplayerHost.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		if (this.gc.sessionDataBig.multGameTitle == "" || this.gc.sessionDataBig.multGameTitle == null)
		{
			GameObject.Find("HostNameField").GetComponent<InputField>().text = "";
		}
		else
		{
			GameObject.Find("HostNameField").GetComponent<InputField>().text = this.gc.sessionDataBig.multGameTitle;
		}
		GameObject.Find("HostNameField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("HostNamePlaceholder", "Interface");
		if (this.gc.sessionDataBig.multPlayerName == "" || this.gc.sessionDataBig.multPlayerName == null)
		{
			GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text = "";
		}
		else if (!this.gc.sessionDataBig.usingSteam && !this.gc.usingUWP && !this.gc.usingUWPFake && !this.gc.usingGDK)
		{
			GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text = this.gc.sessionDataBig.multPlayerName;
		}
		GameObject.Find("HostPlayerNameField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("HostPlayerNamePlaceholder", "Interface");
		if (this.gc.sessionDataBig.multPassword == "" || this.gc.sessionDataBig.multPassword == null)
		{
			GameObject.Find("HostPasswordField").GetComponent<InputField>().text = "";
		}
		else
		{
			GameObject.Find("HostPasswordField").GetComponent<InputField>().text = this.gc.sessionDataBig.multPassword;
		}
		GameObject.Find("HostPasswordField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("HostPasswordPlaceholder", "Interface");
		if (GameObject.Find("HostNameField").GetComponent<InputField>().text == "")
		{
			GameObject.Find("HostNameField").GetComponent<InputField>().text = "Game " + global::UnityEngine.Random.Range(0, 1000).ToString();
		}
		if (this.gc.sessionDataBig.multPlayerLimit != 0)
		{
			this.playerLimitSetting = this.gc.sessionDataBig.multPlayerLimit;
		}
		else
		{
			this.playerLimitSetting = 4;
		}
		this.SetPlayerLimitText();
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.multiplayerHostContent.transform.Find("HostNameButton").GetComponent<Selectable>();
		if (!this.canResumeSavedMultGame)
		{
			this.levelSettingHost = "NewGame";
		}
		else
		{
			this.levelSettingHost = "ResumeSavedGame";
		}
		this.SetLevelTextHost();
		bool freeVersion = this.gc.freeVersion;
		this.SetMultCustomContentText();
		if (GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text == "")
		{
			if (this.gc.consoleVersion)
			{
				if (this.gc.consoleFunctions.CanPlayOnline())
				{
					GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text = this.gc.consoleFunctions.GetUserName();
				}
				else
				{
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
					if (this.gc.xboxVersion)
					{
						this.notificationType = "NotLoggedIntoXbox";
					}
					else if (this.gc.ps4Version)
					{
						this.notificationType = "NotLoggedIntoPS4";
					}
					else if (this.gc.switchVersion)
					{
						this.notificationType = "NotLoggedIntoSwitch";
					}
					this.OpenNotification();
				}
				GameObject.Find("HostPlayerNameField").GetComponent<InputField>().interactable = false;
				return;
			}
			if (this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
			{
				if (this.gc.steamGog.LoggedOn())
				{
					GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text = this.gc.steamGog.GetPersonaName();
					return;
				}
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
				this.notificationType = "NotLoggedIntoUWP";
				this.OpenNotification();
				return;
			}
			else if (this.gc.sessionDataBig.usingSteam)
			{
				if (this.gc.steamGog.LoggedOn())
				{
					GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text = this.gc.steamGog.GetPersonaName();
				}
				else
				{
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
					if (this.gc.usingGog)
					{
						this.notificationType = "NotLoggedIntoGog";
					}
					else
					{
						this.notificationType = "NotLoggedIntoSteam";
					}
					this.OpenNotification();
				}
				GameObject.Find("HostPlayerNameField").GetComponent<InputField>().interactable = false;
			}
		}
	}

	public void CloseMultiplayerHost()
	{
		this.multiplayerHost.SetActive(false);
		foreach (object obj in this.multiplayerHostContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.multiplayerMenuContent.transform.Find("MultiplayerHostButton").GetComponent<Selectable>();
	}

	public void AddMultFilterSpecific()
	{
		string text = this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text;
		if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
		{
			this.multFilterSpecificTitle = text;
			return;
		}
		if (this.multFilterSpecificIsHost)
		{
			this.gc.steamGog.AddRequestLobbyListStringFilter("hostName", text);
			return;
		}
		this.gc.steamGog.AddRequestLobbyListStringFilter("name", text);
	}

	public void PressedIncreaseMultFilterSpecific()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		bool flag = false;
		if (this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text != "")
		{
			flag = true;
		}
		this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = "";
		if (!this.multFilterSpecificIsHost)
		{
			this.multFilterSpecificIsHost = true;
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").Find("Placeholder").GetComponent<Text>()
				.text = this.gc.nameDB.GetName("HostNameHeading", "Interface");
		}
		else
		{
			this.multFilterSpecificIsHost = false;
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").Find("Placeholder").GetComponent<Text>()
				.text = this.gc.nameDB.GetName("GameNameHeading", "Interface");
		}
		if (flag)
		{
			this.AddMultFilterSpecific();
			this.RefreshMatches();
		}
	}

	public void OpenMultiplayerJoin()
	{
		this.multiplayerJoin.SetActive(true);
		this.instructionText = this.multiplayerJoin.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		if (this.gc.freeVersion)
		{
			this.SetRegionText();
			this.multiplayerJoinContent.transform.Find("FilterButton").gameObject.SetActive(false);
		}
		else
		{
			if (this.gc.usingGalaxy && !this.gc.usingUWP && !this.gc.usingGDK && !this.gc.usingUNetMatchmaking)
			{
				this.multFilter = this.gc.sessionDataBig.multFilter;
				try
				{
					this.SetFilterText();
					goto IL_01F7;
				}
				catch
				{
					goto IL_01F7;
				}
			}
			this.multFilter = this.gc.sessionDataBig.multFilter;
			try
			{
				this.SetFilterText();
			}
			catch
			{
			}
			this.matchRegion = this.gc.sessionDataBig.regionSetting;
			if ((this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking) && (this.matchRegion == "Far" || this.matchRegion == "Close" || this.matchRegion == "Worldwide"))
			{
				this.matchRegion = "ClosestRegion";
			}
			if (this.matchRegion == "" || this.matchRegion == null)
			{
				if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
				{
					this.matchRegion = "ClosestRegion";
					this.gc.sessionDataBig.regionSetting = "ClosestRegion";
				}
				else
				{
					this.matchRegion = "Far";
					this.gc.sessionDataBig.regionSetting = "Far";
				}
			}
			this.SetRegionText();
		}
		IL_01F7:
		this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("ClientPlayerNamePlaceholder", "Interface");
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		if (this.gc.freeVersion)
		{
			this.curSelected = this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").GetComponent<Selectable>();
		}
		else if (this.gc.switchVersion || this.forNow)
		{
			this.curSelected = this.multiplayerJoinContent.transform.Find("FilterButton").GetComponent<Selectable>();
			this.multiplayerJoinContent.transform.Find("RegionButton").gameObject.SetActive(false);
			RectTransform rectTransform = this.multiplayerJoinContent.transform.Find("FilterButton").GetComponent<RectTransform>();
			rectTransform.localPosition = new Vector3(rectTransform.localPosition.x, 200f, rectTransform.localPosition.z);
			rectTransform = this.multiplayerJoinContent.transform.Find("RefreshGamesButton").GetComponent<RectTransform>();
			rectTransform.localPosition = new Vector3(rectTransform.localPosition.x, 120f, rectTransform.localPosition.z);
		}
		else if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
		{
			this.curSelected = this.multiplayerJoinContent.transform.Find("RegionButton").GetComponent<Selectable>();
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").gameObject.SetActive(true);
			this.multFilterSpecificIsHost = false;
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = "";
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").Find("Placeholder").GetComponent<Text>()
				.text = this.gc.nameDB.GetName("GameNameHeading", "Interface");
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").Find("Button").gameObject.SetActive(false);
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").Find("Button2").gameObject.SetActive(false);
			this.AddMultFilterSpecific();
			this.multiplayerJoinContent.transform.Find("RegionButton").GetComponent<RectTransform>().sizeDelta = new Vector2(900f, 60f);
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").GetComponent<RectTransform>().sizeDelta = new Vector2(900f, 60f);
			this.multiplayerJoinContent.transform.Find("FilterButton").GetComponent<RectTransform>().sizeDelta = new Vector2(900f, 60f);
			this.multiplayerJoinContent.transform.Find("RefreshGamesButton").GetComponent<RectTransform>().sizeDelta = new Vector2(900f, 60f);
			this.multiplayerJoinContent.transform.Find("RegionButton").transform.localPosition = new Vector3(0f, 260f, 0f);
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.localPosition = new Vector3(0f, 200f, 0f);
			this.multiplayerJoinContent.transform.Find("FilterButton").transform.localPosition = new Vector3(0f, 140f, 0f);
			this.multiplayerJoinContent.transform.Find("RefreshGamesButton").transform.localPosition = new Vector3(0f, 80f, 0f);
			Transform transform = this.gameBrowser.transform.Find("GameBrowserHeadings").transform;
			transform.Find("LevelNameHeading").gameObject.SetActive(false);
			transform.Find("MutatorsHeading").gameObject.SetActive(false);
			transform.Find("NumPlayersHeading").transform.localPosition = new Vector3(-360f, 0f, 0f);
			transform.Find("GameNameHeading").transform.localPosition = new Vector3(-80f, 0f, 0f);
			transform.Find("HostNameHeading").transform.localPosition = new Vector3(260f, 0f, 0f);
		}
		else if (this.gc.usingGalaxy)
		{
			this.curSelected = this.multiplayerJoinContent.transform.Find("FilterButton").GetComponent<Selectable>();
			this.multFilterSpecificIsHost = false;
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = "";
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.Find("ClientPlayerNameField").Find("Placeholder").GetComponent<Text>()
				.text = this.gc.nameDB.GetName("GameNameHeading", "Interface");
			Vector3 localPosition = this.multiplayerJoinContent.transform.Find("FilterButton").transform.localPosition;
			this.multiplayerJoinContent.transform.Find("FilterButton").transform.localPosition = this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.localPosition;
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").transform.localPosition = localPosition;
			this.AddMultFilterSpecific();
			this.multiplayerJoinContent.transform.Find("RegionButton").gameObject.SetActive(false);
			this.multiplayerJoinContent.transform.Find("MultFilterSpecific").gameObject.SetActive(true);
		}
		else
		{
			this.curSelected = this.multiplayerJoinContent.transform.Find("RegionButton").GetComponent<Selectable>();
		}
		Transform transform2 = this.gameBrowser.transform.Find("GameBrowserHeadings").transform;
		transform2.Find("PasswordProtectedHeading").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PasswordProtectedHeading", "Interface");
		transform2.Find("NumPlayersHeading").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("NumPlayersHeading", "Interface");
		transform2.Find("GameNameHeading").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("GameNameHeading", "Interface");
		transform2.Find("HostNameHeading").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HostNameHeading", "Interface");
		transform2.Find("LevelNameHeading").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("LevelNameHeading", "Interface");
		transform2.Find("MutatorsHeading").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Mutators", "Interface");
		if (this.gc.usingGalaxy && !this.gc.usingUNetMatchmaking)
		{
			transform2.Find("VersionNumHeading").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PingNumHeading", "Interface");
		}
		else
		{
			transform2.Find("VersionNumHeading").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("VersionNumHeading", "Interface");
		}
		base.StartCoroutine(this.SetGameBrowserHeadingsSize(transform2));
		this.RefreshMatches();
		this.SetMultCustomContentText();
		if (this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text == "" && (this.gc.sessionDataBig.usingSteam || this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK))
		{
			if (this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
			{
				if (this.gc.steamGog.LoggedOn())
				{
					this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = this.gc.steamGog.GetPersonaName();
				}
				else
				{
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
					this.notificationType = "NotLoggedIntoUWP";
					this.OpenNotification();
				}
			}
			else if (this.gc.steamGog.LoggedOn())
			{
				this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = this.gc.steamGog.GetPersonaName();
			}
			else
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
				if (this.gc.usingGog)
				{
					this.notificationType = "NotLoggedIntoGog";
				}
				else
				{
					this.notificationType = "NotLoggedIntoSteam";
				}
				this.OpenNotification();
			}
			this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().interactable = false;
		}
	}

	private IEnumerator SetGameBrowserHeadingsSize(Transform gameBrowserHeadings)
	{
		yield return null;
		RectTransform rectTransform = gameBrowserHeadings.Find("PasswordProtectedHeading").GetComponent<RectTransform>();
		rectTransform.sizeDelta = new Vector2(rectTransform.transform.Find("Text").GetComponent<RectTransform>().sizeDelta.x * 0.5f + 20f, rectTransform.sizeDelta.y);
		rectTransform = gameBrowserHeadings.Find("NumPlayersHeading").GetComponent<RectTransform>();
		rectTransform.sizeDelta = new Vector2(rectTransform.transform.Find("Text").GetComponent<RectTransform>().sizeDelta.x * 0.5f + 20f, rectTransform.sizeDelta.y);
		rectTransform = gameBrowserHeadings.Find("GameNameHeading").GetComponent<RectTransform>();
		rectTransform.sizeDelta = new Vector2(rectTransform.transform.Find("Text").GetComponent<RectTransform>().sizeDelta.x * 0.5f + 20f, rectTransform.sizeDelta.y);
		rectTransform = gameBrowserHeadings.Find("HostNameHeading").GetComponent<RectTransform>();
		rectTransform.sizeDelta = new Vector2(rectTransform.transform.Find("Text").GetComponent<RectTransform>().sizeDelta.x * 0.5f + 20f, rectTransform.sizeDelta.y);
		rectTransform = gameBrowserHeadings.Find("LevelNameHeading").GetComponent<RectTransform>();
		rectTransform.sizeDelta = new Vector2(rectTransform.transform.Find("Text").GetComponent<RectTransform>().sizeDelta.x * 0.5f + 20f, rectTransform.sizeDelta.y);
		rectTransform = gameBrowserHeadings.Find("MutatorsHeading").GetComponent<RectTransform>();
		rectTransform.sizeDelta = new Vector2(rectTransform.transform.Find("Text").GetComponent<RectTransform>().sizeDelta.x * 0.5f + 20f, rectTransform.sizeDelta.y);
		rectTransform = gameBrowserHeadings.Find("VersionNumHeading").GetComponent<RectTransform>();
		rectTransform.sizeDelta = new Vector2(rectTransform.transform.Find("Text").GetComponent<RectTransform>().sizeDelta.x * 0.5f + 20f, rectTransform.sizeDelta.y);
		yield break;
	}

	public void RefreshMatches()
	{
		if ((!this.gc.sessionDataBig.usingSteam || this.gc.usingUNetMatchmaking) && !this.gc.consoleVersion)
		{
			string text = "";
			string text2 = this.matchRegion;
			if (text2 != null)
			{
				if (!(text2 == "ClosestRegion"))
				{
					if (!(text2 == "US"))
					{
						if (!(text2 == "EU"))
						{
							if (text2 == "AP")
							{
								text = "ap1-mm.unet.unity3d.com";
							}
						}
						else
						{
							text = "eu1-mm.unet.unity3d.com";
						}
					}
					else
					{
						text = "us1-mm.unet.unity3d.com";
					}
				}
				else
				{
					text = "mm.unet.unity3d.com";
				}
			}
			Debug.Log("REGION: " + this.matchRegion + " - " + text);
			if (text != "mm.unet.unity3d.com" && text != "us1-mm.unet.unity3d.com" && text != "eu1-mm.unet.unity3d.com" && text != "ap1-mm.unet.unity3d.com")
			{
				text = "mm.unet.unity3d.com";
			}
			this.gc.networkManagerUWP.SetMatchHost(text, this.gc.networkManagerUWP.matchPort, true);
		}
		this.gameBrowserMessage.text = this.gc.nameDB.GetName("SearchingForGames", "Interface");
		for (int i = 0; i < this.matchesGo.Count; i++)
		{
			global::UnityEngine.Object.Destroy(this.matchesGo[i]);
		}
		this.matchesGo.Clear();
		this.matchHelpers.Clear();
		if (!false)
		{
			this.gc.networkManagerB.ListMatches();
			return;
		}
		RectTransform component = this.gameBrowserContent.GetComponent<RectTransform>();
		for (int j = 0; j < 40; j++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gameListingPrefab, Vector3.zero, Quaternion.Euler(0f, 0f, 0f), this.gameBrowserContent.transform);
			gameObject.GetComponent<RectTransform>().localScale = Vector3.one;
			gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 1f);
			gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 1f);
			gameObject.GetComponent<RectTransform>().localPosition = new Vector2(-20f, (float)(j * -60 + this.matchListingYOffset));
			gameObject.name = "GameListing" + j.ToString();
			this.matchesGo.Add(gameObject);
			this.matchHelpers.Add(gameObject.GetComponent<MenuButtonHelper>());
			component.sizeDelta = new Vector2(component.rect.width, (float)((j + 1) * 60 + 10));
		}
		base.StartCoroutine(this.SetGameListingScrolling(true));
	}

	public void ListMatches(List<MatchInfoSnapshot> matches)
	{
		Debug.Log("Listing Matches...");
		this.gameBrowserContent.GetComponent<RectTransform>();
		if (matches.Count == 0 || matches == null)
		{
			this.gameBrowserMessage.text = this.gc.nameDB.GetName("NoGamesFound", "Interface");
			return;
		}
		this.gameBrowserMessage.text = "";
		for (int i = 0; i < matches.Count; i++)
		{
			try
			{
				this.ListIndividualMatchUnet(matches[i], i);
			}
			catch
			{
				Debug.LogError("ERROR LISTING MATCH: " + matches[i].name + " - " + matches[i].networkId.ToString());
			}
		}
		try
		{
			base.StartCoroutine(this.SetGameListingScrolling(true));
		}
		catch
		{
			Debug.LogError("Error doing list scrolling");
		}
	}

	public void ListMatchesSteam(List<ulong> matchesSteam)
	{
		Debug.Log("Listing Matches (Steam)...");
		this.gameBrowserContent.GetComponent<RectTransform>();
		if (matchesSteam.Count == 0 || matchesSteam == null)
		{
			this.gameBrowserMessage.text = this.gc.nameDB.GetName("NoGamesFound", "Interface");
			return;
		}
		this.gameBrowserMessage.text = "";
		for (int i = 0; i < matchesSteam.Count; i++)
		{
		}
		try
		{
			base.StartCoroutine(this.SetGameListingScrolling(true));
		}
		catch
		{
			Debug.LogError("Error doing list scrolling");
		}
	}

	public void ListIndividualMatchUnet(MatchInfoSnapshot myMatch, int i)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gameListingPrefab, Vector3.zero, Quaternion.Euler(0f, 0f, 0f));
		gameObject.GetComponent<MenuButtonHelper>().myMatch = myMatch;
		gameObject.transform.Find("LevelName").gameObject.SetActive(false);
		gameObject.transform.Find("MutatorName").gameObject.SetActive(false);
		gameObject.transform.Find("NumPlayers").transform.localPosition = new Vector3(-360f, 0f, 0f);
		gameObject.transform.Find("GameName").transform.localPosition = new Vector3(-80f, 0f, 0f);
		gameObject.transform.Find("HostName").transform.localPosition = new Vector3(260f, 0f, 0f);
		gameObject.transform.Find("GameName").GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 80f);
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = myMatch.currentSize.ToString();
		string text7 = myMatch.maxSize.ToString();
		string text8 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		try
		{
			string[] array = myMatch.name.Split(new char[] { '^' });
			text = array[0];
			text2 = array[1];
			text4 = array[2];
			text10 = array[3];
			if (myMatch.isPrivate)
			{
				text5 = "x";
			}
			text3 = array[5];
			text8 = array[6];
			if (text8 == "0")
			{
				text8 = this.gc.nameDB.GetName("Home", "Interface");
			}
			else if (text8 == "")
			{
				text8 = "-";
			}
			text9 = "-";
			if (array[7] != "")
			{
				text9 = this.gc.unlocks.GetChallengeName(array[6]);
				if (array[8] != "")
				{
					text9 = text9 + ", " + this.gc.unlocks.GetChallengeName(array[7]);
					if (array[9] != "")
					{
						text9 += "...";
					}
				}
			}
			text11 += array[10];
		}
		catch
		{
		}
		this.ListIndividualMatch(gameObject, i, "", text, text2, text3, text5, text6, text7, text8, text9, text10, text11, text4);
		try
		{
			base.StartCoroutine(this.SetGameListingScrolling(true));
		}
		catch
		{
			Debug.LogError("Error doing list scrolling");
		}
	}

	public void ListIndividualMatchSteam(ulong myMatch, int i)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gameListingPrefab, Vector3.zero, Quaternion.Euler(0f, 0f, 0f));
		gameObject.GetComponent<MenuButtonHelper>().myMatchSteam = myMatch;
		string lobbyData = this.gc.steamGog.GetLobbyData(myMatch, "port");
		string lobbyData2 = this.gc.steamGog.GetLobbyData(myMatch, "name");
		string lobbyData3 = this.gc.steamGog.GetLobbyData(myMatch, "hostName");
		string lobbyData4 = this.gc.steamGog.GetLobbyData(myMatch, "password");
		string lobbyData5 = this.gc.steamGog.GetLobbyData(myMatch, "curPlayers");
		string lobbyData6 = this.gc.steamGog.GetLobbyData(myMatch, "maxPlayers");
		string text = this.gc.steamGog.GetLobbyData(myMatch, "levelName");
		string lobbyData7 = this.gc.steamGog.GetLobbyData(myMatch, "customContent");
		if (false)
		{
			Debug.Log(this.gc.steamGog.GetLobbyData(myMatch, "ping"));
		}
		if (text == "0")
		{
			text = this.gc.nameDB.GetName("Home", "Interface");
		}
		string text2 = "-";
		if (this.gc.steamGog.GetLobbyData(myMatch, "mutator1") != "")
		{
			text2 = this.gc.unlocks.GetChallengeName(this.gc.steamGog.GetLobbyData(myMatch, "mutator1"));
			if (this.gc.steamGog.GetLobbyData(myMatch, "mutator2") != "")
			{
				text2 = text2 + ", " + this.gc.unlocks.GetChallengeName(this.gc.steamGog.GetLobbyData(myMatch, "mutator2"));
				if (this.gc.steamGog.GetLobbyData(myMatch, "mutator3") != "")
				{
					text2 += "...";
				}
			}
		}
		string text3;
		if (this.gc.usingGalaxy && !this.gc.usingUNetMatchmaking)
		{
			text3 = this.gc.steamGog.GetPingWith(myMatch).ToString();
		}
		else
		{
			text3 = this.gc.steamGog.GetLobbyData(myMatch, "version");
		}
		this.ListIndividualMatch(gameObject, i, lobbyData, lobbyData2, lobbyData3, "", lobbyData4, lobbyData5, lobbyData6, text, text2, text3, lobbyData7);
		try
		{
			base.StartCoroutine(this.SetGameListingScrolling(true));
		}
		catch
		{
			Debug.LogError("Error doing list scrolling");
		}
	}

	public void ListIndividualMatchConsole(int myMatchID, int i)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gameListingPrefab, Vector3.zero, Quaternion.Euler(0f, 0f, 0f));
		gameObject.GetComponent<MenuButtonHelper>().myMatchConsoleID = myMatchID;
		string lobbyData = this.gc.consoleFunctions.GetLobbyData(myMatchID, "port");
		string lobbyData2 = this.gc.consoleFunctions.GetLobbyData(myMatchID, "name");
		string lobbyData3 = this.gc.consoleFunctions.GetLobbyData(myMatchID, "hostName");
		string lobbyData4 = this.gc.consoleFunctions.GetLobbyData(myMatchID, "password");
		string lobbyData5 = this.gc.consoleFunctions.GetLobbyData(myMatchID, "curPlayers");
		string lobbyData6 = this.gc.consoleFunctions.GetLobbyData(myMatchID, "maxPlayers");
		string text = this.gc.consoleFunctions.GetLobbyData(myMatchID, "levelName");
		if (text == "0")
		{
			text = this.gc.nameDB.GetName("Home", "Interface");
		}
		string text2 = "-";
		if (this.gc.consoleFunctions.GetLobbyData(myMatchID, "mutator1") != "")
		{
			text2 = this.gc.unlocks.GetChallengeName(this.gc.consoleFunctions.GetLobbyData(myMatchID, "mutator1"));
			if (this.gc.consoleFunctions.GetLobbyData(myMatchID, "mutator2") != "")
			{
				text2 = text2 + ", " + this.gc.unlocks.GetChallengeName(this.gc.consoleFunctions.GetLobbyData(myMatchID, "mutator2"));
				if (this.gc.consoleFunctions.GetLobbyData(myMatchID, "mutator3") != "")
				{
					text2 += "...";
				}
			}
		}
		string lobbyData7 = this.gc.consoleFunctions.GetLobbyData(myMatchID, "version");
		this.ListIndividualMatch(gameObject, i, lobbyData, lobbyData2, lobbyData3, "", lobbyData4, lobbyData5, lobbyData6, text, text2, lobbyData7, "");
		try
		{
			base.StartCoroutine(this.SetGameListingScrolling(true));
		}
		catch
		{
			Debug.LogError("Error doing list scrolling");
		}
	}

	public void ListIndividualMatch(GameObject gameListingInstance, int i, string myPort, string myGameName, string myHostName, string myHostID, string myPassword, string myCurrentSize, string myMaxSize, string myLevelName, string myMutators, string myVersionNum, string myCustomContent)
	{
		this.ListIndividualMatch(gameListingInstance, i, myPort, myGameName, myHostName, myPassword, myCurrentSize, myMaxSize, myLevelName, myMutators, myVersionNum, myCustomContent, "");
	}

	public void ListIndividualMatch(GameObject gameListingInstance, int i, string myPort, string myGameName, string myHostName, string myHostID, string myPassword, string myCurrentSize, string myMaxSize, string myLevelName, string myMutators, string myVersionNum, string myCustomContent, string myLobbyID)
	{
		RectTransform component = this.gameBrowserContent.GetComponent<RectTransform>();
		gameListingInstance.transform.SetParent(this.gameBrowserContent.transform);
		RectTransform component2 = gameListingInstance.GetComponent<RectTransform>();
		component2.localScale = Vector3.one;
		component2.localPosition = new Vector2(-20f, (float)(i * -60 + this.matchListingYOffset));
		component2.anchorMax = new Vector2(0.5f, 1f);
		component2.anchorMin = new Vector2(0.5f, 1f);
		gameListingInstance.name = "GameListing" + i.ToString();
		this.matchesGo.Add(gameListingInstance);
		this.matchHelpers.Add(gameListingInstance.GetComponent<MenuButtonHelper>());
		component.sizeDelta = new Vector2(component.rect.width, (float)((i + 1) * 60 + 10));
		Text component3 = gameListingInstance.transform.Find("PasswordProtected").GetComponent<Text>();
		Text component4 = gameListingInstance.transform.Find("NumPlayers").GetComponent<Text>();
		Text component5 = gameListingInstance.transform.Find("GameName").GetComponent<Text>();
		Text component6 = gameListingInstance.transform.Find("HostName").GetComponent<Text>();
		Text component7 = gameListingInstance.transform.Find("LevelName").GetComponent<Text>();
		Text component8 = gameListingInstance.transform.Find("MutatorName").GetComponent<Text>();
		Text component9 = gameListingInstance.transform.Find("VersionNum").GetComponent<Text>();
		if (myPassword != "")
		{
			component3.text = this.gc.nameDB.GetName("YesButton", "Interface");
		}
		else
		{
			component3.text = this.gc.nameDB.GetName("NoButton", "Interface");
		}
		component4.text = myCurrentSize + "/" + myMaxSize;
		if (this.gc.consoleVersion)
		{
			component5.text = myGameName;
			component6.text = myHostName;
		}
		else
		{
			component5.text = BWFManager.ReplaceAll(myGameName, this.gc.bwfMask, this.gc.bwfSources);
			component6.text = BWFManager.ReplaceAll(myHostName, this.gc.bwfMask, this.gc.bwfSources);
		}
		component7.text = myLevelName;
		component8.text = myMutators;
		component9.text = myVersionNum;
		gameListingInstance.GetComponent<MenuButtonHelper>().myMatchPassword = myPassword;
		gameListingInstance.GetComponent<MenuButtonHelper>().myMatchVersionNum = myVersionNum;
		gameListingInstance.GetComponent<MenuButtonHelper>().myMatchPort = myPort;
		gameListingInstance.GetComponent<MenuButtonHelper>().myCustomContent = myCustomContent;
		gameListingInstance.GetComponent<MenuButtonHelper>().myLobbyID = myLobbyID;
		if (myHostID != "" && myHostID != null)
		{
			gameListingInstance.GetComponent<MenuButtonHelper>().myHostID = ulong.Parse(myHostID);
		}
		else
		{
			gameListingInstance.GetComponent<MenuButtonHelper>().myHostID = 0UL;
		}
		if (this.gc.sessionDataBig.usingSteam || this.gc.consoleVersion || this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
		{
			if (false)
			{
				gameListingInstance.GetComponent<MenuButtonHelper>().FindMatchPing();
			}
			this.FilterMatches();
		}
	}

	public void ListMatchesFailed(string failReason)
	{
		this.gameBrowserMessage.text = this.gc.nameDB.GetName("ListMatchesFailed", "Interface");
	}

	private IEnumerator SetGameListingScrolling(bool doYield)
	{
		if (doYield)
		{
			yield return null;
		}
		this.curScrollBar = this.gameBrowser.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		yield break;
	}

	private IEnumerator SetCampaignListingScrolling(bool doYield)
	{
		if (doYield)
		{
			yield return null;
		}
		this.curScrollBar = this.campaignBrowser.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		yield break;
	}

	private IEnumerator SetChunkPackListingScrolling(bool doYield)
	{
		if (doYield)
		{
			yield return null;
		}
		this.curScrollBar = this.chunkPackBrowser.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		yield break;
	}

	public void CloseMultiplayerJoin()
	{
		this.justFilteredReverse = false;
		this.prevMultFilter = "None";
		if (this.multiplayerJoin != null)
		{
			this.multiplayerJoin.SetActive(false);
			foreach (object obj in this.multiplayerJoinContent.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		if (this.multiplayerMenuContent != null)
		{
			this.curSelected = this.multiplayerMenuContent.transform.Find("MultiplayerJoinButton").GetComponent<Selectable>();
		}
	}

	public void OpenMultiplayerLAN()
	{
		this.multiplayerLAN.SetActive(true);
		this.instructionText = this.multiplayerLAN.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		GameObject.Find("LANHostText").GetComponent<Text>().text = this.gc.nameDB.GetName("LANHostText", "Interface");
		GameObject.Find("LANJoinText").GetComponent<Text>().text = this.gc.nameDB.GetName("LANJoinText", "Interface");
		if (this.gc.sessionDataBig.multHostPort == "" || this.gc.sessionDataBig.multHostPort == null)
		{
			GameObject.Find("LANHostPortField").GetComponent<InputField>().text = "7777";
		}
		else
		{
			GameObject.Find("LANHostPortField").GetComponent<InputField>().text = this.gc.sessionDataBig.multHostPort;
		}
		if (this.gc.sessionDataBig.multClientPort == "" || this.gc.sessionDataBig.multClientPort == null)
		{
			GameObject.Find("LANClientPortField").GetComponent<InputField>().text = "7777";
		}
		else
		{
			GameObject.Find("LANClientPortField").GetComponent<InputField>().text = this.gc.sessionDataBig.multClientPort;
		}
		GameObject.Find("LANClientAddressField").GetComponent<InputField>().text = this.gc.saveLoad.FindIPAddress();
		if (this.gc.sessionDataBig.multLANPlayerName == "" || this.gc.sessionDataBig.multLANPlayerName == null)
		{
			GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text = "";
		}
		else
		{
			GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text = this.gc.sessionDataBig.multLANPlayerName;
		}
		this.SetPlayerLimitText();
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.multiplayerLANContent.transform.Find("LANPlayerNameButton").GetComponent<Selectable>();
		if (!this.canResumeSavedMultGame)
		{
			this.levelSettingLAN = "NewGame";
		}
		else
		{
			this.levelSettingLAN = "ResumeSavedGame";
		}
		this.SetLevelTextLAN();
		bool freeVersion = this.gc.freeVersion;
		this.SetMultCustomContentText();
	}

	public void CloseMultiplayerLAN()
	{
		this.multiplayerLAN.SetActive(false);
		foreach (object obj in this.multiplayerLANContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.multiplayerMenuContent.transform.Find("MultiplayerLANButton").GetComponent<Selectable>();
	}

	public void OpenMultiplayerSettings()
	{
		this.multiplayerSettings.SetActive(true);
		this.instructionText = this.multiplayerSettings.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.multiplayerSettingsContent.transform.Find("GameplayButton").GetComponent<Selectable>();
	}

	public void CloseMultiplayerSettings()
	{
		this.multiplayerSettings.SetActive(false);
		foreach (object obj in this.multiplayerSettingsContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.multiplayerMenuContent.transform.Find("MultiplayerSettingsButton").GetComponent<Selectable>();
	}

	public void OpenSettings()
	{
		if (this.gc.demoMode)
		{
			this.gc.sessionDataBig.player1Controller = "Gamepad";
			this.gc.sessionDataBig.player2Controller = "Gamepad";
			this.PressedStartGame(2);
			return;
		}
		this.settings.SetActive(true);
		this.instructionText = this.settings.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.settingsContent.transform.Find("GameplayButton").GetComponent<Selectable>();
	}

	public void CloseSettings()
	{
		this.settings.SetActive(false);
		foreach (object obj in this.settingsContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		if (this.titleScreen)
		{
			this.curSelected = base.transform.Find("SettingsButton").GetComponent<Selectable>();
			return;
		}
		this.curSelected = base.transform.Find("ReadThisButton").GetComponent<Selectable>();
	}

	public void OpenSettingsGraphics()
	{
		this.settingsGraphics.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.settingsGraphicsContent.transform.Find("ResolutionButton").GetComponent<Selectable>();
		this.instructionText = this.settingsGraphics.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curNumChoices = 8f;
		this.settingsGraphicsContent.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, this.curNumChoices * 80f);
		this.curScrollBar = this.settingsGraphics.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		this.SetLightingTypeText();
		this.SetVSyncText();
		this.SetSoftwareCursorText();
		this.SetMonitorNumText();
		this.fullScreen = this.gc.sessionDataBig.fullScreenMode;
		this.SetFullScreenText();
		this.resolutions = Screen.resolutions;
		int num = 0;
		foreach (Resolution resolution in this.resolutions)
		{
			if (resolution.width == Screen.width && resolution.height == Screen.height)
			{
				this.resNum = num;
				this.gc.sessionDataBig.resNum = this.resNum;
			}
			num++;
		}
		this.SetResolutionText();
		this.startingLightingType = this.lightingType;
	}

	public void CloseSettingsGraphics()
	{
		if (!this.gc.debugMode)
		{
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings();
			if (this.resNum != this.gc.sessionDataBig.resNum || this.fullScreen != this.gc.sessionDataBig.fullScreenMode)
			{
				this.SetResolution(this.resolutions[this.resNum].width, this.resolutions[this.resNum].height, this.gc.sessionDataBig.fullScreenMode);
			}
		}
		this.settingsGraphics.SetActive(false);
		foreach (object obj in this.settingsGraphicsContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.settingsContent.transform.Find("GraphicsButton").GetComponent<Selectable>();
		this.instructionText = this.settings.transform.Find("InstructionText").GetComponent<Text>();
		if (this.lightingType != this.startingLightingType)
		{
			if (this.closingAllMenus)
			{
				this.lightingType = this.startingLightingType;
				return;
			}
			if (this.titleScreen)
			{
				this.gc.loadLevel.QuitToMainMenu("ChangeLightingType");
			}
		}
	}

	public void ResetDefaultsGraphics()
	{
		this.gc.sessionDataBig.fullScreen = true;
		this.SetFullScreenText();
		if (this.gc.consoleVersion)
		{
			this.lightingType = "Med";
		}
		else
		{
			this.lightingType = "Full";
		}
		this.SetLightingTypeText();
		QualitySettings.vSyncCount = 1;
		this.gc.sessionDataBig.vSyncEnabled = true;
		this.SetVSyncText();
		if (this.gc.usingUWP)
		{
			this.gc.sessionDataBig.softwareCursor = true;
		}
		else
		{
			this.gc.sessionDataBig.softwareCursor = false;
		}
		this.SetSoftwareCursorText();
		this.gc.mouseCursorSet.SetupCursors();
	}

	public void SetResolution(int width, int height, FullScreenMode fullScreen)
	{
		Screen.SetResolution(width, height, fullScreen);
		if (!this.gc.debugMode)
		{
			base.StartCoroutine(this.SetResolutionAspectWait());
		}
	}

	private IEnumerator SetResolutionAspectWait()
	{
		yield return null;
		this.SetResolutionAspect();
		yield break;
	}

	public void SetResolutionAspect()
	{
		this.gc = GameController.gameController;
		if (this.gc.cameraScript.GetComponent<Camera>().aspect > 1.8f)
		{
			this.gc.mainGUI.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			if (this.gc.mainGUI2 != null)
			{
				this.gc.mainGUI2.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			}
			if (this.gc.mainGUI3 != null)
			{
				this.gc.mainGUI3.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			}
			if (this.gc.mainGUI4 != null)
			{
				this.gc.mainGUI4.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			}
			this.gc.nonClickableGUI.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			if (this.gc.nonClickableGUI2 != null)
			{
				this.gc.nonClickableGUI2.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			}
			if (this.gc.nonClickableGUI3 != null)
			{
				this.gc.nonClickableGUI3.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			}
			if (this.gc.nonClickableGUI4 != null)
			{
				this.gc.nonClickableGUI4.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			}
			if (this.gc.nuggetDisplay != null)
			{
				this.gc.nuggetDisplay.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;
			}
			if (this.gc.loadComplete)
			{
				this.gc.mainGUI.fader.GetComponent<Fader>().RemoveLetterboxSides();
			}
		}
		else
		{
			this.gc.mainGUI.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			if (this.gc.mainGUI2 != null)
			{
				this.gc.mainGUI2.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			}
			if (this.gc.mainGUI3 != null)
			{
				this.gc.mainGUI3.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			}
			if (this.gc.mainGUI4 != null)
			{
				this.gc.mainGUI4.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			}
			this.gc.nonClickableGUI.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			if (this.gc.nonClickableGUI2 != null)
			{
				this.gc.nonClickableGUI2.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			}
			if (this.gc.nonClickableGUI3 != null)
			{
				this.gc.nonClickableGUI3.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			}
			if (this.gc.nonClickableGUI4 != null)
			{
				this.gc.nonClickableGUI4.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			}
			if (this.gc.nuggetDisplay != null)
			{
				this.gc.nuggetDisplay.GetComponent<CanvasScaler>().matchWidthOrHeight = 0f;
			}
		}
		this.gc.mouseCursorSet.SetupCursors();
	}

	public void OpenSettingsAudio()
	{
		this.settingsAudio.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.settingsAudioContent.transform.Find("MusicVolumeButton").GetComponent<Selectable>();
		this.instructionText = this.settingsAudio.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		this.curNumChoices = 4f;
		this.curScrollBar = this.settingsAudio.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		this.SetMusicVolText();
		this.SetSFXVolText();
		if (!this.gc.consoleVersion)
		{
			this.SetSoundWhenUnfocusedText();
		}
	}

	public void CloseSettingsAudio()
	{
		if (!this.gc.debugMode)
		{
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings();
		}
		this.settingsAudio.SetActive(false);
		foreach (object obj in this.settingsAudioContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.settingsContent.transform.Find("AudioButton").GetComponent<Selectable>();
		this.instructionText = this.settingsAudio.transform.Find("InstructionText").GetComponent<Text>();
	}

	public void ResetDefaultsAudio()
	{
		this.musicVol = 60;
		this.gc.sessionDataBig.musicVolume = this.musicVol;
		this.gc.musicVolume = (float)this.musicVol;
		this.gc.audioHandler.SetMusicVol();
		this.SetMusicVolText();
		this.SFXVol = 70;
		this.gc.sessionDataBig.SFXVolume = this.SFXVol;
		this.gc.SFXVolume = (float)this.SFXVol;
		this.gc.audioHandler.ChangeAllSoundVolumes();
		this.SetSFXVolText();
		if (!this.gc.consoleVersion)
		{
			this.gc.sessionDataBig.soundWhenUnfocused = false;
			this.gc.soundWhenUnfocused = false;
			this.SetSoundWhenUnfocusedText();
		}
	}

	public void OpenSettingsGameplay()
	{
		this.settingsGameplay.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.settingsGameplayContent.transform.Find("ScreenShakeButton").GetComponent<Selectable>();
		this.instructionText = this.settingsGameplay.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		if (this.gc.consoleVersion)
		{
			if (this.gc.chineseVersion)
			{
				if (this.gc.switchVersion)
				{
					this.curNumChoices = 20f;
				}
				else
				{
					this.curNumChoices = 22f;
				}
			}
			else if (this.gc.switchVersion)
			{
				this.curNumChoices = 21f;
			}
			else
			{
				this.curNumChoices = 23f;
			}
		}
		else if (this.gc.chineseVersion)
		{
			this.curNumChoices = 24f;
		}
		else
		{
			this.curNumChoices = 25f;
		}
		this.settingsGameplayContent.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, this.curNumChoices * 80f);
		this.curScrollBar = this.settingsGameplay.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		this.SetScreenShakeText();
		this.SetBloodTypeText();
		this.SetAlienFXText();
		this.SetFontSelectionText();
		this.SetEndLevelTimerText();
		this.Set2PlayerCameraText();
		this.Set4PlayerCameraText();
		this.SetFreezeFrameText();
		this.SetDamageNumbersText();
		this.SetObjectGlowText();
		this.SetMinimapText();
		this.SetAutoAimText();
		this.SetAutoSortInventoryText();
		this.SetAutoEquipWeaponsText();
		this.SetPvpText();
		this.SetSlowMotionMenusText();
		this.SetSlowMotionCinematicText();
		this.SetShowPlayerIdentifierText();
		this.SetShowNPCIdentifierText();
		this.SetTimerOnText();
		this.SetProfanityFilterText();
		this.saveSlotSetting = this.gc.sessionDataBig.saveSlot;
		this.startingSaveSlotSetting = this.saveSlotSetting;
		this.SetSaveSlotText();
		this.startingFontSelection = this.fontSelection;
	}

	public void CloseSettingsGameplay()
	{
		if (!this.gc.debugMode)
		{
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings();
		}
		this.settingsGameplay.SetActive(false);
		foreach (object obj in this.settingsGameplayContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.settingsContent.transform.Find("GameplayButton").GetComponent<Selectable>();
		this.instructionText = this.settings.transform.Find("InstructionText").GetComponent<Text>();
		if (this.saveSlotSetting == this.startingSaveSlotSetting)
		{
			if (this.fontSelection != this.startingFontSelection)
			{
				if (this.closingAllMenus)
				{
					this.fontSelection = this.startingFontSelection;
					return;
				}
				if (this.titleScreen)
				{
					this.gc.loadLevel.QuitToMainMenu("ChangeFontSelection");
				}
			}
			return;
		}
		if (this.closingAllMenus)
		{
			this.saveSlotSetting = this.startingSaveSlotSetting;
			return;
		}
		this.yesNoType = "SaveSlotWarning";
		this.OpenYesNoScreen();
	}

	public void ResetDefaultsGameplay()
	{
		this.gc.screenShakeDisabled = false;
		this.gc.screenShakeHalved = false;
		this.gc.sessionDataBig.screenShakeDisabled = this.gc.screenShakeDisabled;
		this.gc.sessionDataBig.screenShakeHalved = this.gc.screenShakeHalved;
		this.SetScreenShakeText();
		if (this.gc.chineseVersion)
		{
			this.gc.bloodEnabled = false;
		}
		else
		{
			this.gc.bloodEnabled = true;
		}
		this.gc.sessionDataBig.bloodEnabled = this.gc.bloodEnabled;
		this.SetBloodTypeText();
		this.gc.sessionDataBig.alienFXEnabled = true;
		this.SetAlienFXText();
		this.gc.sessionDataBig.splitScreenMode = "FullAndSplit";
		this.Set2PlayerCameraText();
		this.gc.sessionDataBig.splitScreenModeFourPlayer = "Full";
		this.Set4PlayerCameraText();
		this.gc.freezeFramesDisabled = false;
		this.gc.sessionDataBig.freezeFramesDisabled = this.gc.freezeFramesDisabled;
		this.SetFreezeFrameText();
		this.gc.damageNumbersDisabled = false;
		this.gc.sessionDataBig.damageNumbersDisabled = this.gc.damageNumbersDisabled;
		this.SetDamageNumbersText();
		this.gc.objectGlowDisabled = false;
		this.gc.sessionDataBig.objectGlowDisabled = this.gc.objectGlowDisabled;
		this.SetObjectGlowText();
		this.gc.sessionDataBig.minimapSetting = "AlwaysOn";
		this.SetMinimapText();
		if (!this.gc.sessionDataBig.startedGame || !(this.gc.levelType != "HomeBase"))
		{
			this.gc.autoSortInventory = true;
			this.gc.sessionDataBig.autoSortInventory = this.gc.autoSortInventory;
			this.SetAutoSortInventoryText();
		}
		this.gc.sessionDataBig.autoAim = "On";
		this.SetAutoAimText();
		this.gc.sessionDataBig.autoEquipWeapons = true;
		this.SetAutoEquipWeaponsText();
		this.gc.sessionDataBig.pvp = true;
		this.SetPvpText();
		this.gc.sessionDataBig.slowMotionMenus = true;
		this.SetSlowMotionMenusText();
		this.gc.sessionDataBig.slowMotionCinematic = true;
		this.SetSlowMotionCinematicText();
		this.gc.sessionDataBig.showPlayerIdentifier = false;
		this.SetShowPlayerIdentifierText();
		this.gc.sessionDataBig.noShowNPCIdentifier = false;
		this.SetShowNPCIdentifierText();
		this.gc.sessionDataBig.timerOn = false;
		this.SetTimerOnText();
		this.gc.sessionDataBig.profanityFilter = false;
		this.SetProfanityFilterText();
		this.fontSelection = "NormalFont";
		this.gc.sessionDataBig.fontSelection = "NormalFont";
		this.SetFontSelectionText();
		this.gc.sessionDataBig.endLevelTimer = false;
		this.SetEndLevelTimerText();
	}

	public void DeleteSaveData()
	{
		this.yesNoType = "DeleteSaveDataWarning";
		this.OpenYesNoScreen();
	}

	public void OpenSettingsLanguages()
	{
		this.settingsLanguages.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.settingsLanguagesContent.transform.Find("EnglishButton").GetComponent<Selectable>();
		this.instructionText = this.settingsLanguages.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
		if (this.gc.consoleVersion)
		{
			this.curNumChoices = 9f;
		}
		else
		{
			this.curNumChoices = 10f;
		}
		this.settingsLanguagesContent.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, this.curNumChoices * 80f);
		this.curScrollBar = this.settingsLanguages.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		this.settingsLanguagesContent.transform.Find("FanTranslationsOnButton").transform.Find("Text3").GetComponent<Text>().text = "(" + this.gc.nameDB.GetName("FanTranslationsOnButton2", "Interface") + ")";
		this.SetFanTranslationsOnText();
	}

	public void CloseSettingsLanguages()
	{
		if (!this.gc.debugMode)
		{
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings();
		}
		this.settingsLanguages.SetActive(false);
		foreach (object obj in this.settingsLanguagesContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.settingsContent.transform.Find("LanguagesButton").GetComponent<Selectable>();
		this.instructionText = this.settings.transform.Find("InstructionText").GetComponent<Text>();
		this.gc.proTip.SetProTipEscText();
	}

	public void OpenSettingsTwitch()
	{
		this.settingsTwitch.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.settingsTwitchContent.transform.Find("TwitchOnButton").GetComponent<Selectable>();
		this.instructionText = this.settingsTwitch.transform.Find("InstructionText").GetComponent<Text>();
		GameObject.Find("TwitchNameField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("TwitchName", "Interface");
		GameObject.Find("TwitchChannelField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("TwitchChannel", "Interface");
		GameObject.Find("TwitchOAuthField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("TwitchOAuth", "Interface");
		if (this.gc.sessionDataBig.twitchName != "")
		{
			GameObject.Find("TwitchNameField").GetComponent<InputField>().text = this.gc.sessionDataBig.twitchName;
		}
		if (this.gc.sessionDataBig.twitchChannel != "")
		{
			GameObject.Find("TwitchChannelField").GetComponent<InputField>().text = this.gc.sessionDataBig.twitchChannel;
		}
		if (this.gc.sessionDataBig.twitchOAuth != "")
		{
			GameObject.Find("TwitchOAuthField").GetComponent<InputField>().text = this.gc.sessionDataBig.twitchOAuth;
		}
		this.settingsTwitchContent.transform.Find("ResetDefaultsButtonTwitch").transform.Find("Text3").GetComponent<Text>().text = "(" + this.gc.nameDB.GetName("OfflineOnly", "Interface") + ")";
		this.instructionText.text = "";
		this.curNumChoices = 10f;
		this.curScrollBar = this.settingsTwitch.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		this.SetTwitchOnText();
		this.SetTwitchVoteDurationText();
		this.SetTwitchTraitsText();
		this.SetTwitchLevelFeelingsText();
		this.SetTwitchRewardsText();
	}

	public void CloseSettingsTwitch()
	{
		string text = GameObject.Find("TwitchNameField").GetComponent<InputField>().text;
		string text2 = GameObject.Find("TwitchChannelField").GetComponent<InputField>().text;
		string text3 = GameObject.Find("TwitchOAuthField").GetComponent<InputField>().text;
		text = text.ToLower();
		text2 = text2.ToLower();
		this.gc.sessionDataBig.twitchName = text;
		this.gc.sessionDataBig.twitchChannel = text2;
		this.gc.sessionDataBig.twitchOAuth = text3;
		if (this.gc.sessionDataBig.twitchOn && text != "" && text2 != "" && text3 != "")
		{
			this.gc.twitchFunctions.SignIn(text, text2, text3);
		}
		if (!this.gc.debugMode)
		{
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings();
		}
		this.settingsTwitch.SetActive(false);
		foreach (object obj in this.settingsTwitchContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.settingsContent.transform.Find("TwitchButton").GetComponent<Selectable>();
		this.instructionText = this.settings.transform.Find("InstructionText").GetComponent<Text>();
	}

	public void ResetDefaultsTwitch()
	{
		this.gc.sessionDataBig.twitchOn = false;
		this.SetTwitchOnText();
		this.gc.sessionDataBig.twitchName = "";
		this.gc.sessionDataBig.twitchChannel = "";
		this.gc.sessionDataBig.twitchOAuth = "";
		this.gc.sessionDataBig.twitchVoteDuration = 30;
		this.SetTwitchVoteDurationText();
		this.gc.sessionDataBig.twitchTraits = true;
		this.SetTwitchTraitsText();
		this.gc.sessionDataBig.twitchLevelFeelings = true;
		this.SetTwitchLevelFeelingsText();
		this.gc.sessionDataBig.twitchRewards = true;
		this.SetTwitchRewardsText();
	}

	public void OpenControlSetup()
	{
		this.controlSetup.SetActive(true);
		this.SetControllerTypeText();
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		if (this.gc.consoleVersion)
		{
			this.curSelected = this.controlSetupContent.transform.Find("ControlSetup3Button").GetComponent<Selectable>();
		}
		else
		{
			this.curSelected = this.controlSetupContent.transform.Find("ControllerTypeButton").GetComponent<Selectable>();
		}
		this.controlSetupContent.transform.Find("ControlSetup2Button").transform.Find("Text3").GetComponent<Text>().text = "(" + this.gc.nameDB.GetName("P2MustUseGamepad", "Interface") + ")";
		this.instructionText = this.controlSetup.transform.Find("InstructionText").GetComponent<Text>();
		if (this.gc.consoleVersion)
		{
			this.curNumChoices = 11f;
		}
		else
		{
			this.curNumChoices = 16f;
		}
		this.controlSetupContent.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, this.curNumChoices * 80f);
		this.curScrollBar = this.controlSetup.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.curScrollBar.value = 1f;
		this.instructionText.text = "";
		this.SetTrackpadModeText();
		this.SetCameraSpeedKeyboardText();
		this.SetCameraSpeedG1Text();
		this.SetCameraSpeedG2Text();
		this.SetCameraSpeedG3Text();
		this.SetCameraSpeedG4Text();
		this.SetVibrationG1Text();
		this.SetVibrationG2Text();
		this.SetVibrationG3Text();
		this.SetVibrationG4Text();
		this.SetButtonImagesG1Text();
		this.SetButtonImagesG2Text();
		this.SetButtonImagesG3Text();
		this.SetButtonImagesG4Text();
		this.startingButtonImagesG1Setting = this.buttonImagesG1Setting;
		this.startingButtonImagesG2Setting = this.buttonImagesG2Setting;
		this.startingButtonImagesG3Setting = this.buttonImagesG3Setting;
		this.startingButtonImagesG4Setting = this.buttonImagesG4Setting;
	}

	public void OpenControlSetupOld()
	{
		this.controlSetup.SetActive(true);
		this.SetPlayerNumText();
		this.SetControllerTypeText();
		this.SetControlText();
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.controlSetup.transform.Find("ControllerTypeButton").GetComponent<Selectable>();
		this.instructionText = this.controlSetup.transform.Find("InstructionText").GetComponent<Text>();
		this.instructionText.text = "";
	}

	public void OpenControlSetup2()
	{
		this.controlMapper.Open();
		this.controlSetup.transform.Find("ControlSetup2").gameObject.SetActive(true);
		if (!this.translatedControlMapper)
		{
			this.translatedControlMapper = true;
			foreach (Text text in this.controlMapper.GetComponentsInChildren<Text>(true))
			{
				if (text.name.Contains("InputGridLabel"))
				{
					text.text = this.gc.nameDB.GetName(text.text, "Interface");
				}
			}
		}
	}

	public void OpenControlSetup3()
	{
		if (this.gc.sessionDataBig.startedGame && (this.gc.coopMode || this.gc.fourPlayerMode))
		{
			this.notificationType = "CantChangeControls2";
			this.OpenNotification();
			return;
		}
		this.enteredGamepadBindingsScreen = true;
		this.controlMapper2.Open();
		this.controlSetup.transform.Find("ControlSetup2").gameObject.SetActive(true);
		if (!this.translatedControlMapper2)
		{
			this.translatedControlMapper2 = true;
			foreach (Text text in this.controlMapper2.GetComponentsInChildren<Text>(true))
			{
				if (text.name.Contains("InputGridLabel"))
				{
					text.text = this.gc.nameDB.GetName(text.text, "Interface");
				}
			}
		}
		if (this.player1Controller == "Keyboard")
		{
			GameObject gameObject = this.controlMapper2.transform.Find("Canvas").transform.Find("MainPageGroup").transform.Find("MainContent").transform.Find("MainContentInner").transform.Find("PlayersGroup").transform.Find("ButtonLayoutGroup").transform.Find("Player0Button").gameObject;
			GameObject gameObject2 = this.controlMapper2.transform.Find("Canvas").transform.Find("MainPageGroup").transform.Find("MainContent").transform.Find("MainContentInner").transform.Find("PlayersGroup").transform.Find("ButtonLayoutGroup").transform.Find("Player1Button").gameObject;
			GameObject gameObject3 = this.controlMapper2.transform.Find("Canvas").transform.Find("MainPageGroup").transform.Find("MainContent").transform.Find("MainContentInner").transform.Find("PlayersGroup").transform.Find("ButtonLayoutGroup").transform.Find("Player2Button").gameObject;
			GameObject gameObject4 = this.controlMapper2.transform.Find("Canvas").transform.Find("MainPageGroup").transform.Find("MainContent").transform.Find("MainContentInner").transform.Find("PlayersGroup").transform.Find("ButtonLayoutGroup").transform.Find("Player3Button").gameObject;
			gameObject2.GetComponent<CustomButton>().onClick.Invoke();
			gameObject.SetActive(false);
			gameObject4.transform.position = gameObject3.transform.position;
			gameObject3.transform.position = gameObject2.transform.position;
			gameObject2.transform.position = gameObject.transform.position;
		}
		else
		{
			this.controlMapper2.transform.Find("Canvas").transform.Find("MainPageGroup").transform.Find("MainContent").transform.Find("MainContentInner").transform.Find("PlayersGroup").transform.Find("ButtonLayoutGroup").transform.Find("Player0Button").GetComponent<CustomButton>().onClick.Invoke();
		}
		if (this.gc.consoleVersion)
		{
			this.controlMapper2.transform.Find("Canvas").transform.Find("MainPageGroup").transform.Find("MainContent").transform.Find("MainContentInner").transform.Find("ControllerGroup").transform.Find("ControllerSettingsGroup").transform.Find("ButtonLayoutGroup").transform.Find("AssignControllerButton").gameObject.SetActive(false);
			GameObject gameObject5 = this.controlMapper2.transform.Find("Canvas").transform.Find("MainPageGroup").transform.Find("MainContent").transform.Find("MainContentInner").transform.Find("ControllerGroup").transform.Find("ControllerSettingsGroup").transform.Find("ButtonLayoutGroup").transform.Find("CalibrateButton").gameObject;
			GameObject gameObject6 = this.controlMapper2.transform.Find("Canvas").transform.Find("MainPageGroup").transform.Find("MainContent").transform.Find("MainContentInner").transform.Find("ControllerGroup").transform.Find("ControllerSettingsGroup").transform.Find("ButtonLayoutGroup").transform.Find("RemoveButton").gameObject;
			gameObject5.transform.position = gameObject6.transform.position;
			gameObject6.SetActive(false);
			gameObject5.SetActive(false);
		}
	}

	public void CloseControlSetup()
	{
		this.SetJoystickAssignments();
		this.gc.saveLoad.SaveSettings();
		this.gc.saveLoad.SaveTechSettings();
		this.controlSetup.SetActive(false);
		foreach (object obj in this.controlSetupContent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.settingsContent.transform.Find("ControlSetupButton").GetComponent<Selectable>();
		this.instructionText = this.settings.transform.Find("InstructionText").GetComponent<Text>();
		this.gc.proTip.SetProTipEscText();
		if (this.enteredGamepadBindingsScreen && this.titleScreen)
		{
			this.gc.loadLevel.QuitToMainMenu("ChangeButtonImages");
			return;
		}
		if (this.buttonImagesG1Setting != this.startingButtonImagesG1Setting || this.buttonImagesG2Setting != this.startingButtonImagesG2Setting || this.buttonImagesG3Setting != this.startingButtonImagesG3Setting || this.buttonImagesG4Setting != this.startingButtonImagesG4Setting)
		{
			if (this.closingAllMenus)
			{
				this.buttonImagesG1Setting = this.startingButtonImagesG1Setting;
				this.buttonImagesG2Setting = this.startingButtonImagesG2Setting;
				this.buttonImagesG3Setting = this.startingButtonImagesG3Setting;
				this.buttonImagesG4Setting = this.startingButtonImagesG4Setting;
				return;
			}
			if (this.titleScreen && this.gc.playerAgent.controllerType != "Keyboard")
			{
				this.gc.loadLevel.QuitToMainMenu("ChangeButtonImages");
			}
		}
	}

	public void SetJoystickAssignments()
	{
		for (int i = 0; i < 4; i++)
		{
			if (this.gc.playerControl.rewiredPlayer[i].controllers.Joysticks.Count > 0)
			{
				for (int j = 0; j < ReInput.controllers.Joysticks.Count; j++)
				{
					if (this.gc.playerControl.rewiredPlayer[i].controllers.Joysticks[0] == ReInput.controllers.Joysticks[j])
					{
						this.gc.sessionDataBig.joystickAssignments[i] = j;
					}
				}
			}
		}
		List<int> list = new List<int>();
		for (int k = 0; k < 4; k++)
		{
			if (list.Contains(this.gc.sessionDataBig.joystickAssignments[k]) && (!(this.player1Controller == "Keyboard") || k != 1))
			{
				this.gc.sessionDataBig.joystickAssignments[k] = 5;
			}
			else
			{
				list.Add(this.gc.sessionDataBig.joystickAssignments[k]);
			}
		}
	}

	public void ResetDefaultsControlSetup()
	{
		this.gc.sessionDataBig.trackpadMode = false;
		this.SetTrackpadModeText();
		this.gc.sessionDataBig.cameraSpeedKeyboard = 0.1f;
		this.SetCameraSpeedKeyboardText();
		this.gc.sessionDataBig.cameraSpeedG1 = 0.025f;
		this.SetCameraSpeedG1Text();
		this.gc.sessionDataBig.cameraSpeedG2 = 0.025f;
		this.SetCameraSpeedG2Text();
		this.gc.sessionDataBig.cameraSpeedG3 = 0.025f;
		this.SetCameraSpeedG3Text();
		this.gc.sessionDataBig.cameraSpeedG4 = 0.025f;
		this.SetCameraSpeedG4Text();
		this.gc.sessionDataBig.vibrationG1 = 100;
		this.SetVibrationG1Text();
		this.gc.sessionDataBig.vibrationG2 = 100;
		this.SetVibrationG2Text();
		this.gc.sessionDataBig.vibrationG3 = 100;
		this.SetVibrationG3Text();
		this.gc.sessionDataBig.vibrationG4 = 100;
		this.SetVibrationG4Text();
		this.gc.sessionDataBig.buttonImagesG1 = "Recommended";
		this.SetButtonImagesG1Text();
		this.gc.sessionDataBig.buttonImagesG2 = "Recommended";
		this.SetButtonImagesG2Text();
		this.gc.sessionDataBig.buttonImagesG3 = "Recommended";
		this.SetButtonImagesG3Text();
		this.gc.sessionDataBig.buttonImagesG4 = "Recommended";
		this.SetButtonImagesG4Text();
	}

	public void CloseControlSetupOld()
	{
	}

	public void CloseControlSetup2()
	{
		this.controlMapper.Close(true);
		this.controlSetup.transform.Find("ControlSetup2").gameObject.SetActive(false);
		if (this.firstGraphicsSelect.activeSelf)
		{
			this.curSelected = this.firstGraphicsSelect.transform.Find("ControlBindings").GetComponent<Selectable>();
			return;
		}
		this.curSelected = this.controlSetupContent.transform.Find("ControlSetup2Button").GetComponent<Selectable>();
		this.instructionText = this.controlSetup.transform.Find("InstructionText").GetComponent<Text>();
	}

	public void CloseControlSetup3()
	{
		this.controlMapper2.Close(true);
		this.controlSetup.transform.Find("ControlSetup2").gameObject.SetActive(false);
		if (this.firstGraphicsSelect.activeSelf)
		{
			this.curSelected = this.firstGraphicsSelect.transform.Find("ControlBindings").GetComponent<Selectable>();
			return;
		}
		this.curSelected = this.controlSetupContent.transform.Find("ControlSetup3Button").GetComponent<Selectable>();
		this.instructionText = this.controlSetup.transform.Find("InstructionText").GetComponent<Text>();
	}

	public void OpenCharSelect(string menuType)
	{
		this.OpenCharSelect(menuType, null, null);
	}

	public void OpenCharSelect(string menuType, CampaignData myCampaignData)
	{
		this.OpenCharSelect(menuType, myCampaignData, null);
	}

	public void OpenCharSelect(string menuType, List<ChunkPackData> myChunkPackData)
	{
		this.OpenCharSelect(menuType, null, myChunkPackData);
	}

	public void OpenCharSelect(string menuType, CampaignData myCampaignData, List<ChunkPackData> myChunkPackData)
	{
		this.characterSelect.SetActive(true);
		this.charSelectType = menuType;
		this.curCampaignData = myCampaignData;
		this.curChunkPackData = myChunkPackData;
		this.previousCurSelected = this.curSelected;
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.controllerSelectText1 = this.characterSelect.transform.Find("ControllerSelect1").GetComponentInChildren<Text>();
		this.controllerSelectText2 = this.characterSelect.transform.Find("ControllerSelect2").GetComponentInChildren<Text>();
		this.characterSelectText1 = this.characterSelect.transform.Find("CharacterSelectText1").GetComponent<Text>();
		this.characterSelectText2 = this.characterSelect.transform.Find("CharacterSelectText2").GetComponent<Text>();
		this.characterSelectText1.text = this.newCharacter;
		if (this.player2Controller != "None")
		{
			this.characterSelectText2.text = this.newCharacter2;
		}
		else
		{
			this.characterSelectText2.text = this.gc.nameDB.GetName("None", "Interface");
		}
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.characterSelect.transform.Find("StartButton").GetComponent<Selectable>();
		if (this.gc.freeVersion)
		{
			GameObject gameObject = this.characterSelect.transform.Find("StartButton3").gameObject;
			GameObject gameObject2 = this.characterSelect.transform.Find("StartButton4").gameObject;
			gameObject.GetComponent<Selectable>().interactable = false;
			gameObject2.GetComponent<Selectable>().interactable = false;
			gameObject.transform.Find("Text").GetComponent<Text>().color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 90);
			gameObject2.transform.Find("Text").GetComponent<Text>().color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 90);
			GameObject gameObject3 = this.characterSelect.transform.Find("SteamOnlyText3").gameObject;
			GameObject gameObject4 = this.characterSelect.transform.Find("SteamOnlyText4").gameObject;
			gameObject3.SetActive(true);
			gameObject4.SetActive(true);
			gameObject3.GetComponent<Text>().text = this.gc.nameDB.GetName("Steam", "Interface");
			gameObject4.GetComponent<Text>().text = this.gc.nameDB.GetName("Steam", "Interface");
		}
	}

	public void PressedCloseCharSelect()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseCharSelect();
	}

	public void CloseCharSelect()
	{
		this.characterSelect.SetActive(false);
		this.yesNoScreen.gameObject.SetActive(false);
		foreach (object obj in this.characterSelect.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.previousCurSelected;
		this.curCampaignData = null;
		if (this.curChunkPackData != null)
		{
			this.curChunkPackData.Clear();
		}
		if (this.chunkPackMenu.activeSelf && !this.gc.sessionDataBig.startedGame)
		{
			this.gameTypeSelect.SetActive(true);
		}
	}

	public void OpenGameTypeSelect(string menuType)
	{
		this.OpenGameTypeSelect(menuType, null, null);
	}

	public void OpenGameTypeSelect(string menuType, CampaignData myCampaignData)
	{
		this.OpenGameTypeSelect(menuType, myCampaignData, null);
	}

	public void OpenGameTypeSelect(string menuType, List<ChunkPackData> myChunkPackData)
	{
		this.OpenGameTypeSelect(menuType, null, myChunkPackData);
	}

	public void OpenGameTypeSelect(string menuType, CampaignData myCampaignData, List<ChunkPackData> myChunkPackData)
	{
		this.gameTypeSelect.SetActive(true);
		this.charSelectType = menuType;
		this.curCampaignData = myCampaignData;
		this.curChunkPackData = myChunkPackData;
		this.previousCurSelected2 = this.curSelected;
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.gameTypeSelect.transform.Find("StartButtonGameType").GetComponent<Selectable>();
	}

	public void PressedCloseGameTypeSelect()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseGameTypeSelect();
	}

	public void CloseGameTypeSelect()
	{
		this.gameTypeSelect.SetActive(false);
		this.yesNoScreen.gameObject.SetActive(false);
		foreach (object obj in this.gameTypeSelect.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.previousCurSelected2;
		this.curCampaignData = null;
		if (this.curChunkPackData != null)
		{
			this.curChunkPackData.Clear();
		}
		this.gameTypeChunkPacks = "";
	}

	public void OpenFeedbackForm()
	{
		if (this.gc.freeVersion && !this.gc.betaBranch)
		{
			this.feedbackForm.gameObject.SetActive(true);
			base.transform.Find("FeedbackFree").gameObject.SetActive(true);
		}
		else
		{
			this.feedbackForm.gameObject.SetActive(true);
		}
		if (this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
		{
			this.feedbackForm.transform.Find("FeedbackForumButton").gameObject.SetActive(false);
			this.feedbackForm.transform.Find("FeedbackInfoButton2").gameObject.SetActive(false);
			this.feedbackForm.transform.Find("FeedbackInstruction").transform.localPosition = new Vector2(0f, 276f);
		}
		this.feedbackForm.JustOpened();
	}

	public void CloseFeedbackForm()
	{
		if (this.gc.freeVersion && !this.gc.betaBranch)
		{
			this.feedbackForm.gameObject.SetActive(false);
			base.transform.Find("FeedbackFree").gameObject.SetActive(false);
			return;
		}
		this.feedbackForm.gameObject.SetActive(false);
	}

	public void OpenYesNoScreen()
	{
		this.previousCurSelected = this.curSelected;
		this.yesNoScreen.gameObject.SetActive(true);
		try
		{
			this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		}
		catch
		{
		}
		this.yesNoScreen.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName(this.yesNoType, "Interface");
		this.curSelected = this.yesNoScreen.transform.Find("NoButton").GetComponent<Selectable>();
	}

	public void CloseYesNoScreen()
	{
		this.yesNoScreen.gameObject.SetActive(false);
		foreach (object obj in this.yesNoScreen.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		if (this.yesNoType == "EndGame")
		{
			this.curSelected = base.transform.Find("StartNewGame").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "QuitGame" || this.yesNoType == "QuitGameDemo" || this.yesNoType == "QuitGameClient")
		{
			this.curSelected = this.previousCurSelected;
		}
		else if (this.yesNoType == "QuitGameNoSave")
		{
			this.curSelected = this.previousCurSelected;
		}
		else if (this.yesNoType == "QuitToMainMenu" || this.yesNoType == "QuitToMainMenuDemo" || this.yesNoType == "QuitToMainMenuTutorial" || this.yesNoType == "QuitToMainMenuClient")
		{
			this.curSelected = base.transform.Find("SettingsButton").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "SkipTutorialPrompt")
		{
			this.curSelected = base.transform.Find("StartNewGame").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "SkipEndingPrompt")
		{
			this.curSelected = base.transform.Find("StartNewGame").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "RestartDemo")
		{
			this.curSelected = base.transform.Find("ReadThisButton").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "PlayerLeave")
		{
			this.curSelected = base.transform.Find("SettingsButton").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "ControllerTypeWarning")
		{
			if (this.gc.consoleVersion)
			{
				this.curSelected = this.controlSetupContent.transform.Find("ControlSetup3Button").GetComponent<Selectable>();
			}
			else
			{
				this.curSelected = this.controlSetupContent.transform.Find("ControllerTypeButton").GetComponent<Selectable>();
			}
		}
		else if (this.yesNoType == "ResetControlsWarning")
		{
			this.curSelected = this.controlSetupContent.transform.Find("ResetControlsButton").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "ChangeControlsWarning")
		{
			if (this.gc.consoleVersion)
			{
				this.curSelected = this.controlSetupContent.transform.Find("ControlSetup3Button").GetComponent<Selectable>();
			}
			else
			{
				this.curSelected = this.controlSetupContent.transform.Find("ControllerTypeButton").GetComponent<Selectable>();
			}
		}
		else if (this.yesNoType == "ResolutionRevert")
		{
			base.StopCoroutine(this.resolutionRevertCountdownCoroutine);
			this.yesNoScreen.transform.Find("CountdownText").GetComponent<Text>().text = "";
			if (!this.dontRevertResolution)
			{
				this.SetResolution(1024, 768, FullScreenMode.Windowed);
			}
			this.dontRevertResolution = false;
			this.curSelected = this.firstGraphicsSelect.transform.Find("DoneButtonGraphics").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "CantDoSplitScreen")
		{
			this.CloseCharSelect();
			if (this.charSelectType.Contains("HomeBase"))
			{
				this.curSelected = this.gameStartMenuContent.transform.Find("HomeBaseButton").GetComponent<Selectable>();
			}
			else
			{
				this.curSelected = this.gameStartMenuContent.transform.Find("QuickStartButton").GetComponent<Selectable>();
			}
		}
		else if (this.yesNoType == "DeleteSaveDataWarning")
		{
			this.curSelected = this.settingsGameplayContent.transform.Find("DeleteSaveDataButton").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "DeleteSaveDataWarning2")
		{
			this.curSelected = this.settingsGameplayContent.transform.Find("DeleteSaveDataButton").GetComponent<Selectable>();
		}
		else if (this.yesNoType == "SaveSlotWarning")
		{
			this.curSelected = this.settingsContent.transform.Find("GameplayButton").GetComponent<Selectable>();
		}
		this.yesNoType = "";
	}

	public void OpenNotification()
	{
		this.OpenNotification("");
	}

	public void OpenNotification(string extraVar)
	{
		if (this.notificationType != "JoinMatchFailed")
		{
			this.previousCurSelected = this.curSelected;
		}
		this.notification.gameObject.SetActive(true);
		if (this.curSelected != null)
		{
			this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		}
		if (this.notificationType == "TakesEffectNextLevel")
		{
			this.notification.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("FanTranslationsOnButton2", "Interface");
		}
		else if (this.notificationType == "DifferentVersions" && extraVar != "")
		{
			this.notification.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName(this.notificationType, "Interface") + " (" + extraVar + ")";
		}
		else if (this.notificationType == "DifferentCustomContent" && extraVar != "")
		{
			this.notification.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName(this.notificationType, "Interface") + " (" + extraVar + ")";
		}
		else
		{
			this.notification.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName(this.notificationType, "Interface");
		}
		this.curSelected = this.notification.transform.Find("OKButton").GetComponent<Selectable>();
	}

	public void CloseNotification()
	{
		this.notification.gameObject.SetActive(false);
		foreach (object obj in this.notification.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		if (this.notificationType == "CantChangeControls")
		{
			if (this.gc.consoleVersion)
			{
				this.curSelected = this.controlSetupContent.transform.Find("ControlSetup3Button").GetComponent<Selectable>();
			}
			else
			{
				this.curSelected = this.controlSetupContent.transform.Find("ControllerTypeButton").GetComponent<Selectable>();
			}
		}
		else if (this.notificationType == "CantChangeControls2")
		{
			if (this.gc.consoleVersion)
			{
				this.curSelected = this.controlSetupContent.transform.Find("ControlSetup3Button").GetComponent<Selectable>();
			}
			else
			{
				this.curSelected = this.controlSetupContent.transform.Find("ControlSetup3Button").GetComponent<Selectable>();
			}
		}
		else if (this.notificationType == "CantChangeControlsSpecific")
		{
			this.curSelected = this.controlSetupContent.transform.Find("PlayerNumButton").GetComponent<Selectable>();
		}
		else if (this.notificationType == "CantChangeControlsBroken")
		{
			this.curSelected = this.controlSetupContent.transform.Find("PlayerNumButton").GetComponent<Selectable>();
		}
		else if (this.notificationType == "CantChangeAutoSort")
		{
			this.curSelected = this.settingsGameplayContent.transform.Find("AutoSortInventoryButton").GetComponent<Selectable>();
		}
		else if (this.notificationType == "CantChangeFontSelection")
		{
			this.curSelected = this.settingsGameplayContent.transform.Find("FontSelectionButton").GetComponent<Selectable>();
		}
		else if (this.notificationType == "JoinMatchFailed")
		{
			this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultJoin");
		}
		else if (this.notificationType == "NotLoggedIntoSteam" || this.notificationType == "NotLoggedIntoGog" || this.notificationType == "NotLoggedIntoXbox" || this.notificationType == "NotLoggedIntoUWP" || this.notificationType == "NotLoggedIntoPS4" || this.notificationType == "NotLoggedIntoSwitch" || this.notificationType == "PirateVersion")
		{
			if (this.multiplayerHost.activeSelf)
			{
				this.PressedCloseMultiplayerHost();
			}
			else if (this.multiplayerJoin.activeSelf)
			{
				this.PressedCloseMultiplayerJoin();
			}
		}
		else if (this.notificationType == "NoUserSelected")
		{
			if (this.onFirstUserSelect)
			{
				this.gc.saveLoad.SaveSettings();
				this.gc.saveLoad.SaveTechSettings(true);
				this.FirstStartStuff();
			}
			else
			{
				this.gc.loadLevel.QuitToMainMenu();
			}
		}
		else if (this.notificationType == "ControllerDisconnected")
		{
			if (this.openedCharacterCreationDisconnect)
			{
				this.CloseMainMenu();
				this.openedCharacterCreationDisconnect = false;
			}
			this.firstUserSelect.gameObject.SetActive(false);
			this.curSelected = this.previousCurSelected;
		}
		else
		{
			this.curSelected = this.previousCurSelected;
		}
		this.notificationType = "";
	}

	public void OpenPasswordEntry()
	{
		this.gc.sessionDataBig.passwordProtection = true;
		this.previousCurSelected = this.curSelected;
		this.passwordEntry.gameObject.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.passwordEntry.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("EnterPassword", "Interface");
		this.curSelected = this.passwordEntry.transform.Find("SubmitPasswordButton").GetComponent<Selectable>();
		this.passwordEntry.transform.Find("PasswordEntryField").GetComponent<InputField>().Select();
		this.virtualKeyboardType = "EnterPassword";
		this.AccessVirtualKeyboard();
	}

	public void ClosePasswordEntry()
	{
		this.passwordEntry.gameObject.SetActive(false);
		foreach (object obj in this.notification.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.previousCurSelected;
		this.gc.sessionDataBig.quitToMainMenuReason = "";
	}

	public void OpenMultBetaNotification()
	{
		this.previousCurSelected = this.curSelected;
		this.multBetaNotification.gameObject.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.curSelected = this.multBetaNotification.transform.Find("NoThanksButton").GetComponent<Selectable>();
	}

	public void CloseMultBetaNotification()
	{
		this.multBetaNotification.gameObject.SetActive(false);
		foreach (object obj in this.notification.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.curSelected = this.previousCurSelected;
	}

	public void OpenConnecting()
	{
		this.previousCurSelected = this.curSelected;
		this.connecting.gameObject.SetActive(true);
		if (this.curSelected != null)
		{
			this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		}
		this.connecting.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Connecting", "Interface");
		this.curSelected = this.connecting.transform.Find("CancelConnectingButton").GetComponent<Selectable>();
		if (this.gc.switchVersion)
		{
			this.connecting.transform.Find("CancelConnectingButton").gameObject.SetActive(false);
			this.connecting.transform.Find("Text").GetComponent<Text>().transform.localPosition = new Vector3(0f, -48f, 0f);
		}
	}

	public void CloseConnecting()
	{
		if (this.connecting != null)
		{
			this.connecting.gameObject.SetActive(false);
			foreach (object obj in this.connecting.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		this.curSelected = this.previousCurSelected;
	}

	public void OpenTwitchSignIn()
	{
		this.twitchSignIn.gameObject.SetActive(true);
		this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		this.twitchSignIn.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("TwitchSignIn", "Interface");
		GameObject.Find("TwitchNameField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("TwitchName", "Interface");
		GameObject.Find("TwitchChannelField").transform.Find("Placeholder").GetComponent<Text>().text = this.gc.nameDB.GetName("TwitchChannel", "Interface");
	}

	public void CloseTwitchSignIn()
	{
		this.twitchSignIn.gameObject.SetActive(false);
		foreach (object obj in this.notification.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.OpenReadThis();
	}

	public void OpenFirstSaveNotification()
	{
		this.firstSaveNotification.gameObject.SetActive(true);
		this.firstSaveNotification.transform.Find("OKButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("OKButton", "Interface");
		this.gc.ChangeFont();
	}

	public void CloseFirstSaveNotification()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.firstSaveNotification.gameObject.SetActive(false);
		foreach (object obj in this.firstControllerSelect.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.OpenFirstControllerSelect();
	}

	public void OpenFirstControllerSelect()
	{
		if (this.gc.linuxVersion)
		{
			this.SetResolution(1024, 768, FullScreenMode.Windowed);
		}
		this.firstControllerSelect.gameObject.SetActive(true);
		this.firstControllerSelect.transform.Find("KeyboardButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Keyboard", "Interface");
		this.firstControllerSelect.transform.Find("GamepadButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Gamepad", "Interface");
		this.gc.ChangeFont();
	}

	public void CloseFirstControllerSelect()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.firstControllerSelect.gameObject.SetActive(false);
		foreach (object obj in this.firstControllerSelect.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.gc.proTip.SetProTipEscText();
		this.OpenFirstGraphicsSelect();
	}

	public void OpenFirstControllerSelectConsole()
	{
		this.firstControllerSelectConsole.transform.Find("PressInteractConsoleText").GetComponent<Text>().text = this.gc.nameDB.GetName("StatsInstr1", "Interface");
		this.firstControllerSelectConsole.transform.Find("PressInteractConsoleTextInstr").GetComponent<Text>().text = this.gc.nameDB.GetName("PressInteractConsoleTextInstr", "Interface");
		this.firstControllerSelectConsole.gameObject.SetActive(true);
		this.firstControllerSelectConsole.transform.Find("GamepadButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Gamepad", "Interface");
		this.gc.ChangeFont();
	}

	public void CloseFirstControllerSelectConsole()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.firstControllerSelectConsole.gameObject.SetActive(false);
		this.gc.proTip.SetProTipEscText();
		this.gc.saveLoad.SaveSettings();
		this.gc.saveLoad.SaveTechSettings(true);
		if (!this.gc.sessionDataBig.finishedTutorial)
		{
			this.blackScreen.SetActive(true);
			this.blackScreenCanvasGroup.alpha = 1f;
		}
		base.StartCoroutine(this.CloseFirstControllerSelectConsole2());
	}

	private IEnumerator CloseFirstControllerSelectConsole2()
	{
		yield return new WaitForSeconds(1f);
		this.FirstStartStuff();
		yield break;
	}

	public void OpenFirstGraphicsSelect()
	{
		this.firstGraphicsSelect.gameObject.SetActive(true);
		if (this.curSelected != null)
		{
			this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
		}
		this.curSelected = this.firstGraphicsSelect.transform.Find("ControlBindingsButton").GetComponent<Selectable>();
		this.SetMonitorNumText();
		this.fullScreen = this.gc.sessionDataBig.fullScreenMode;
		this.SetFullScreenText();
		this.resolutions = Screen.resolutions;
		int num = 0;
		foreach (Resolution resolution in this.resolutions)
		{
			if (resolution.width == Screen.width && resolution.height == Screen.height)
			{
				this.resNum = num;
				this.gc.sessionDataBig.resNum = this.resNum;
			}
			num++;
		}
		this.resNum = Screen.resolutions.Length - 1;
		this.gc.sessionDataBig.resNum = this.resNum;
		this.gc.sessionDataBig.fullScreen = true;
		this.SetResolutionText();
	}

	public void CloseFirstGraphicsSelect()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.SetResolution(this.resolutions[this.resNum].width, this.resolutions[this.resNum].height, this.gc.sessionDataBig.fullScreenMode);
		this.yesNoType = "ResolutionRevert";
		this.OpenYesNoScreen();
		this.resolutionRevertCountdownCoroutine = base.StartCoroutine(this.ResolutionRevertCountdown());
	}

	private IEnumerator ResolutionRevertCountdown()
	{
		int countdownNumber = 10;
		while (countdownNumber > 0)
		{
			this.yesNoScreen.transform.Find("CountdownText").GetComponent<Text>().text = countdownNumber.ToString() ?? "";
			int num = countdownNumber;
			countdownNumber = num - 1;
			yield return new WaitForSeconds(1f);
		}
		this.PressedNoButton();
		yield break;
	}

	private IEnumerator CloseFirstGraphicsSelect2()
	{
		this.gc.saveLoad.SaveSettings();
		this.gc.saveLoad.SaveTechSettings(true);
		if (!this.gc.sessionDataBig.finishedTutorial)
		{
			this.blackScreen.SetActive(true);
		}
		yield return null;
		this.firstGraphicsSelect.gameObject.SetActive(false);
		foreach (object obj in this.firstGraphicsSelect.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.FirstStartStuff();
		yield break;
	}

	public void OpenFirstUserSelect()
	{
		this.firstUserSelect.gameObject.SetActive(true);
		this.yesNoType = "UserNotFound";
		this.OpenYesNoScreen();
		this.gc.ChangeFont();
	}

	public void NoUserSelected()
	{
		this.notificationType = "NoUserSelected";
		this.OpenNotification();
	}

	public void ControllerDisconnected()
	{
		if (!this.onMenu)
		{
			this.OpenMainMenu();
			if (!this.gc.multiplayerMode || !this.gc.mainGUI.justOpenedClosedMenuMult)
			{
				this.gc.StartCoroutine(this.gc.mainGUI.ClosingMenu());
			}
		}
		if (this.gc.mainGUI.openedCharacterCreation)
		{
			this.openedCharacterCreationDisconnect = true;
			this.gc.mainGUI.characterCreationScript.CloseAll();
		}
		this.firstUserSelect.gameObject.SetActive(true);
		this.notificationType = "ControllerDisconnected";
		this.OpenNotification();
	}

	public void FirstStartStuff()
	{
		if (this.gc.freeVersion)
		{
			this.OpenReadThis();
			return;
		}
		if (!this.gc.sessionDataBig.finishedTutorial)
		{
			this.charSelectType = "Tutorial";
			this.PressedStartGame(1);
			return;
		}
		base.StartCoroutine(this.JustCreatedTechSettingsReload());
	}

	public void ChangedUser()
	{
		string userName = this.gc.consoleFunctions.GetUserName();
		if ((userName == "" && !this.changingUserMidGame) || userName == this.previousUserName)
		{
			if (this.changingUserMidGame)
			{
				this.firstUserSelect.gameObject.SetActive(false);
				this.CloseYesNoScreen();
				if (this.previousCurSelected == null)
				{
					this.previousCurSelected = base.transform.Find("ResumeGame").GetComponent<Selectable>();
				}
				this.curSelected = this.previousCurSelected;
			}
		}
		else if (this.onFirstUserSelect)
		{
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings(true);
			this.FirstStartStuff();
		}
		else
		{
			this.gc.loadLevel.QuitToMainMenu();
		}
		this.changingUserMidGame = false;
	}

	private IEnumerator GenericJustClosed()
	{
		yield return null;
		this.genericJustClosed = false;
		yield break;
	}

	public void OpenFirstLanguageSelect()
	{
		this.firstLanguageSelect.gameObject.SetActive(true);
		this.firstLanguageSelect.transform.Find("EnglishButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("English", "Interface");
		this.firstLanguageSelect.transform.Find("TranslationFilesButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("TranslationFiles", "Interface");
	}

	public void CloseFirstLanguageSelect()
	{
		base.StartCoroutine(this.CloseFirstLanguageSelect2());
	}

	private IEnumerator CloseFirstLanguageSelect2()
	{
		yield return null;
		this.firstLanguageSelect.gameObject.SetActive(false);
		foreach (object obj in this.firstLanguageSelect.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.OpenFirstControllerSelect();
		yield break;
	}

	private IEnumerator PauseCoroutine()
	{
		bool justOpenedMenu = true;
		while (this.onMenu)
		{
			if (!justOpenedMenu)
			{
				if (this.controlMapper.isOpen || this.controlMapper2.isOpen)
				{
					this.controlMapperWasJustOpen2 = true;
				}
				else
				{
					if (this.controlMapperWasJustOpen2)
					{
						this.controlMapperJustClosed2 = true;
						this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
						if (!this.firstGraphicsSelect.activeSelf)
						{
							this.controlSetup.transform.Find("ControlSetup2").gameObject.SetActive(false);
						}
						this.SetJoystickAssignments();
					}
					this.controlMapperWasJustOpen2 = false;
				}
				if (this.notification.activeSelf && Input.GetKeyDown(KeyCode.Return))
				{
					this.PressedOKButton();
				}
				if (!this.gc.demoMode)
				{
					if (this.passwordEntry.activeSelf && Input.GetKeyDown(KeyCode.Return))
					{
						this.PressedSubmitPasswordButtonA();
					}
					if (this.settingsTwitch.activeSelf && Input.GetKeyDown(KeyCode.Tab))
					{
						if (GameObject.Find("TwitchNameField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("TwitchChannelField").GetComponent<InputField>().ActivateInputField();
						}
						else if (GameObject.Find("TwitchChannelField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("TwitchOAuthField").GetComponent<InputField>().ActivateInputField();
						}
						else if (GameObject.Find("TwitchOAuthField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("TwitchOAuthField").GetComponent<InputField>().DeactivateInputField();
						}
					}
					if (this.multiplayerHost.activeSelf && Input.GetKeyDown(KeyCode.Tab))
					{
						if (GameObject.Find("HostNameField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("HostPlayerNameField").GetComponent<InputField>().ActivateInputField();
						}
						else if (GameObject.Find("HostPlayerNameField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("HostPasswordField").GetComponent<InputField>().ActivateInputField();
						}
						else if (GameObject.Find("HostPasswordField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("HostPasswordField").GetComponent<InputField>().DeactivateInputField();
						}
					}
					if (this.multiplayerJoin.activeSelf && Input.GetKeyDown(KeyCode.Tab) && this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().isFocused)
					{
						this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().DeactivateInputField();
					}
					if (this.multiplayerLAN.activeSelf && Input.GetKeyDown(KeyCode.Tab))
					{
						if (GameObject.Find("LANPlayerNameField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("LANHostPortField").GetComponent<InputField>().ActivateInputField();
						}
						else if (GameObject.Find("LANHostPortField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("LANClientAddressField").GetComponent<InputField>().ActivateInputField();
						}
						else if (GameObject.Find("LANClientAddressField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("LANClientPortField").GetComponent<InputField>().ActivateInputField();
						}
						else if (GameObject.Find("LANClientPortField").GetComponent<InputField>().isFocused)
						{
							GameObject.Find("LANClientPortField").GetComponent<InputField>().DeactivateInputField();
						}
					}
				}
				bool flag = false;
				if (this.firstControllerSelectConsole != null && this.firstControllerSelectConsole.activeSelf)
				{
					flag = true;
				}
				bool flag2 = false;
				if (this.pressInteractConsole != null && this.pressInteractConsole.activeSelf)
				{
					flag2 = true;
				}
				if (this.firstControllerSelect.activeSelf)
				{
					if (this.gc.usingUWP)
					{
						try
						{
							if (this.gc.playerControl.rewiredPlayer[0].GetButtonDown("UISubmit"))
							{
								this.PressedFirstControllerSelectGamepad();
							}
							else if (this.gc.playerControl.rewiredPlayer[1].GetButtonDown("UISubmit"))
							{
								this.PressedFirstControllerSelectGamepad();
							}
							else if (this.gc.playerControl.rewiredPlayer[2].GetButtonDown("UISubmit"))
							{
								this.PressedFirstControllerSelectGamepad();
							}
							else if (this.gc.playerControl.rewiredPlayer[3].GetButtonDown("UISubmit"))
							{
								this.PressedFirstControllerSelectGamepad();
							}
							goto IL_0827;
						}
						catch
						{
							goto IL_0827;
						}
					}
					if (Input.GetKeyDown("joystick 1 button 0"))
					{
						this.PressedFirstControllerSelectGamepad();
					}
					else if (Input.GetKeyDown("joystick 2 button 0"))
					{
						this.PressedFirstControllerSelectGamepad();
					}
					else if (Input.GetKeyDown("joystick 3 button 0"))
					{
						this.PressedFirstControllerSelectGamepad();
					}
					else if (Input.GetKeyDown("joystick 4 button 0"))
					{
						this.PressedFirstControllerSelectGamepad();
					}
				}
				else if (flag)
				{
					if (Input.GetKeyDown("joystick 1 button 0"))
					{
						this.PressedFirstControllerSelectConsole();
					}
					else if (Input.GetKeyDown("joystick 2 button 0"))
					{
						this.PressedFirstControllerSelectConsole();
					}
					else if (Input.GetKeyDown("joystick 3 button 0"))
					{
						this.PressedFirstControllerSelectConsole();
					}
					else if (Input.GetKeyDown("joystick 4 button 0"))
					{
						this.PressedFirstControllerSelectConsole();
					}
				}
				else if (flag2)
				{
					this.pressInteractConsoleText.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)this.gc.menuGUI.selectionBoxBrightness);
					this.pressInteractConsoleImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)this.gc.menuGUI.selectionBoxBrightness);
					if (Input.GetKeyDown("joystick 1 button 0"))
					{
						this.logoMenu.FinishAnimationConsole();
					}
					else if (Input.GetKeyDown("joystick 2 button 0"))
					{
						this.logoMenu.FinishAnimationConsole();
					}
					else if (Input.GetKeyDown("joystick 3 button 0"))
					{
						this.logoMenu.FinishAnimationConsole();
					}
					else if (Input.GetKeyDown("joystick 4 button 0"))
					{
						this.logoMenu.FinishAnimationConsole();
					}
				}
				else if (((Input.GetButtonDown("Menu") && !this.controlMapper.isOpen && !this.controlMapper2.isOpen && !this.controlMapperJustClosed2) || ((this.gc.playerControl.rewiredPlayer[0].GetButtonDown("UICancel") || (!this.titleScreen && this.gc.playerControl.rewiredPlayer[1].GetButtonDown("UICancel")) || (!this.titleScreen && this.gc.playerControl.rewiredPlayer[2].GetButtonDown("UICancel")) || (!this.titleScreen && this.gc.playerControl.rewiredPlayer[3].GetButtonDown("UICancel"))) && this.gc.playerAgent.controllerType == "Gamepad" && !this.controlMapperWindowWasJustOpen && !this.controlMapper2WindowWasJustOpen && !this.controlMapperJustClosed2) || ((this.gc.playerControl.rewiredPlayer[1].GetButtonDown("MenuJJ") || this.gc.playerControl.rewiredPlayer[2].GetButtonDown("MenuJJ") || this.gc.playerControl.rewiredPlayer[3].GetButtonDown("MenuJJ")) && this.gc.playerAgent.controllerType == "Keyboard" && !this.settings.activeSelf)) && !this.stoppedModifyingTwitchField && !this.accessingVirtualKeyboard && !this.blackScreenCanvasGroup.blocksRaycasts)
				{
					if (Time.timeScale == 0f || this.gc.multiplayerMode || !this.gc.sessionDataBig.startedGame)
					{
						this.CloseCurrentMenu();
					}
					else if (!this.gc.multiplayerMode && this.gc.sessionDataBig.startedGame)
					{
						this.gc.SetTimeScaleZero();
					}
				}
				IL_0827:
				this.gc.mainGUI.CheckMouseOver();
				this.controlMapperJustClosed2 = false;
			}
			justOpenedMenu = false;
			this.stoppedModifyingTwitchField = false;
			yield return null;
		}
		yield break;
	}

	public void CloseAllMenus()
	{
		this.closingAllMenus = true;
		int num = 0;
		while (this.closingAllMenus && num < 30)
		{
			try
			{
				this.CloseCurrentMenu();
			}
			catch
			{
			}
			num++;
		}
		this.closingAllMenus = false;
	}

	public void CloseCurrentMenu()
	{
		bool flag = true;
		if (this.yesNoScreen.activeSelf)
		{
			this.CloseYesNoScreen();
		}
		else if (this.gc.demoMode)
		{
			this.CloseMainMenu();
		}
		else if (this.notification.activeSelf)
		{
			this.CloseNotification();
		}
		else if (this.passwordEntry.activeSelf)
		{
			this.ClosePasswordEntry();
		}
		else if (this.multBetaNotification.activeSelf)
		{
			this.CloseMultBetaNotification();
		}
		else if (this.connecting.activeSelf)
		{
			this.PressedCancelConnectingButton();
		}
		else if (this.readThis.activeSelf)
		{
			this.CloseReadThis();
		}
		else if (this.feedbackInfo.activeSelf)
		{
			this.CloseFeedbackInfo();
		}
		else if (this.screenBlocker.activeSelf)
		{
			this.screenBlocker.SetActive(false);
		}
		else if (this.controlMapper.isOpen)
		{
			this.CloseControlSetup2();
		}
		else if (this.controlMapper2.isOpen)
		{
			this.CloseControlSetup3();
		}
		else if (this.controlSetup.activeSelf && !this.changingKey)
		{
			this.CloseControlSetup();
		}
		else if (this.settingsGraphics.activeSelf)
		{
			this.CloseSettingsGraphics();
		}
		else if (this.settingsAudio.activeSelf)
		{
			this.CloseSettingsAudio();
		}
		else if (this.settingsGameplay.activeSelf)
		{
			this.CloseSettingsGameplay();
		}
		else if (this.settingsLanguages.activeSelf)
		{
			this.CloseSettingsLanguages();
		}
		else if (this.settingsTwitch.activeSelf)
		{
			this.CloseSettingsTwitch();
		}
		else if (this.settings.activeSelf)
		{
			this.CloseSettings();
		}
		else if (this.characterSelect.gameObject.activeSelf)
		{
			this.CloseCharSelect();
		}
		else if (this.gameTypeSelect.gameObject.activeSelf)
		{
			this.CloseGameTypeSelect();
		}
		else if (this.campaignMenu.activeSelf)
		{
			this.CloseCampaignMenu();
		}
		else if (this.chunkPackMenu.activeSelf)
		{
			this.CloseChunkPackMenu();
		}
		else if (this.customContentMenu.activeSelf)
		{
			this.CloseCustomContentMenu();
		}
		else if (this.multiplayerHost.activeSelf)
		{
			this.CloseMultiplayerHost();
		}
		else if (this.multiplayerJoin.activeSelf)
		{
			this.CloseMultiplayerJoin();
		}
		else if (this.multiplayerLAN.activeSelf)
		{
			this.CloseMultiplayerLAN();
		}
		else if (this.multiplayerSettings.activeSelf)
		{
			this.CloseMultiplayerSettings();
		}
		else if (this.multiplayerMenu.activeSelf)
		{
			this.CloseMultiplayerMenu();
		}
		else if (this.creditsMenu.activeSelf)
		{
			this.CloseCreditsMenu();
		}
		else if (this.dailyRunScreen.activeSelf)
		{
			this.CloseDailyRunScreen();
		}
		else if (this.gameStartMenu.activeSelf)
		{
			this.CloseGameStartMenu();
		}
		else if (this.feedbackForm.gameObject.activeSelf)
		{
			if (!this.feedbackForm.isRunning)
			{
				this.CloseFeedbackForm();
			}
		}
		else if (this.closingAllMenus)
		{
			this.closingAllMenus = false;
		}
		else if (!this.titleScreen)
		{
			this.CloseMainMenu();
		}
		else if (!this.gc.consoleVersion)
		{
			this.PressedQuitGame();
			flag = false;
		}
		if (flag)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
		}
	}

	public void PressedReadThis()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.titleScreen)
		{
			this.OpenReadThis();
			return;
		}
		if (this.gc.demoMode)
		{
			this.gc.sessionDataBig.player1Controller = "Gamepad";
			this.PressedRestartDemo();
			return;
		}
		this.OpenSettings();
	}

	public void PressedFeedbackInfo()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenFeedbackInfo();
	}

	public void PressedFeedbackInfo2()
	{
		Application.OpenURL("https://steamcommunity.com/app/512900/discussions/1/350544200754984690/");
	}

	public void PressedGameStartMenu()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenGameStartMenu();
	}

	public void PressedQuickStart()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenCharSelect("QuickStart");
	}

	public void PressedHomeBase()
	{
		if (!this.gc.freeVersion)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
			this.OpenCharSelect("HomeBase");
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
	}

	public void PressedDailyRunScreen()
	{
		if (!this.gc.freeVersion)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
			this.OpenDailyRunScreen();
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
	}

	public void PressedCreditsMenu()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenCreditsMenu();
	}

	public void PressedCustomContentMenu()
	{
		if (!this.gc.freeVersion && this.gc.allowLevelEditor)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		}
		if (this.gc.freeVersion || !this.gc.allowLevelEditor)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			return;
		}
		if (this.multiplayerMenu.activeSelf && (this.gc.sessionDataBig.multCampaignData != null || this.gc.sessionDataBig.multChunkPackData != null))
		{
			this.gc.sessionDataBig.multCampaignData = null;
			this.gc.sessionDataBig.multChunkPackData = null;
			this.chunkPackModeMult = false;
			this.SetMultCustomContentText();
			return;
		}
		this.OpenCustomContentMenu();
	}

	public void PressedMultiplayerMenu()
	{
		if (!this.gc.freeVersion)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		}
		if (this.gc.betaBranch || !this.gc.freeVersion)
		{
			this.OpenMultiplayerMenu();
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
	}

	public void PressedMultiplayerHost()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenMultiplayerHost();
	}

	public void PressedMultiplayerJoin()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenMultiplayerJoin();
	}

	public void PressedMultiplayerLAN()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenMultiplayerLAN();
	}

	public void PressedMultiplayerSettings()
	{
	}

	public void PressedOpenLevelEditor()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.gc.loadLevel.QuitToMainMenu();
		this.gc.sessionDataBig.levelEditing = true;
	}

	public void PressedLoadCampaign()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenCampaignMenu();
	}

	public void PressedLoadCampaignReal(CampaignData myCampaign)
	{
		if (!this.gc.dcContent && (myCampaign.character == "Guard" || myCampaign.character == "Bouncer" || myCampaign.character == "Alien" || myCampaign.character == "Courier" || myCampaign.character == "MechPilot" || myCampaign.character == "Demolitionist" || myCampaign.character2 == "Guard" || myCampaign.character2 == "Bouncer" || myCampaign.character2 == "Alien" || myCampaign.character2 == "Courier" || myCampaign.character2 == "MechPilot" || myCampaign.character2 == "Demolitionist" || myCampaign.character3 == "Guard" || myCampaign.character3 == "Bouncer" || myCampaign.character3 == "Alien" || myCampaign.character3 == "Courier" || myCampaign.character3 == "MechPilot" || myCampaign.character3 == "Demolitionist" || myCampaign.character4 == "Guard" || myCampaign.character4 == "Bouncer" || myCampaign.character4 == "Alien" || myCampaign.character4 == "Courier" || myCampaign.character4 == "MechPilot" || myCampaign.character4 == "Demolitionist"))
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "RequiresCharacterDLC";
			this.OpenNotification();
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.customContentFromMultiplayer)
		{
			this.gc.sessionDataBig.multChunkPackData = null;
			this.gc.sessionDataBig.multCampaignData = myCampaign;
			this.SetMultCustomContentText();
			this.CloseCampaignMenu();
			this.CloseCustomContentMenu();
			return;
		}
		this.OpenCharSelect("QuickStart", myCampaign);
	}

	public void PressedLoadChunkPack()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenChunkPackMenu();
	}

	public void PressedLoadChunkPackReal(ChunkPackData myChunkPack)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		new List<ChunkPackData>().Add(myChunkPack);
		if (this.customContentFromMultiplayer)
		{
			bool flag = false;
			for (int i = 0; i < this.selectedChunkPacksReal.Count; i++)
			{
				if (this.selectedChunkPacksReal[i].chunkPackName == myChunkPack.chunkPackName && this.selectedChunkPacksReal[i].versionNum == myChunkPack.versionNum)
				{
					flag = true;
					this.selectedChunkPacks.Remove(this.selectedChunkPacksReal[i].chunkPackName);
					this.selectedChunkPacksReal.Remove(this.selectedChunkPacksReal[i]);
				}
			}
			if (!flag)
			{
				this.selectedChunkPacks.Add(myChunkPack.chunkPackName);
				this.selectedChunkPacksReal.Add(myChunkPack);
			}
			this.gc.sessionDataBig.multCampaignData = null;
			if (this.gc.sessionDataBig.multChunkPackData == null)
			{
				this.gc.sessionDataBig.multChunkPackData = new List<ChunkPackData>();
			}
			if (this.gc.sessionDataBig.multChunkPackData != null)
			{
				this.gc.sessionDataBig.multChunkPackData.Clear();
				if (this.selectedChunkPacksReal != null)
				{
					for (int j = 0; j < this.selectedChunkPacksReal.Count; j++)
					{
						this.gc.sessionDataBig.multChunkPackData.Add(this.selectedChunkPacksReal[j]);
					}
				}
			}
			this.SetMultCustomContentText();
			return;
		}
		bool flag2 = false;
		for (int k = 0; k < this.selectedChunkPacksReal.Count; k++)
		{
			if (this.selectedChunkPacksReal[k].chunkPackName == myChunkPack.chunkPackName && this.selectedChunkPacksReal[k].versionNum == myChunkPack.versionNum)
			{
				flag2 = true;
				this.selectedChunkPacks.Remove(this.selectedChunkPacksReal[k].chunkPackName);
				this.selectedChunkPacksReal.Remove(this.selectedChunkPacksReal[k]);
			}
		}
		if (!flag2)
		{
			this.selectedChunkPacks.Add(myChunkPack.chunkPackName);
			this.selectedChunkPacksReal.Add(myChunkPack);
		}
	}

	public void PressedStartChunkPackGame()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenGameTypeSelect("QuickStartCustomChunks", this.selectedChunkPacksReal);
	}

	public void PressedQuickStartCustom()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenChunkPackMenu();
	}

	public void PressedHomeBaseCustom()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenCharSelect("HomeBaseCustomChunks");
	}

	public void PressedSettings()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.titleScreen)
		{
			this.OpenSettings();
			return;
		}
		if (this.gc.demoMode)
		{
			this.PressedPlayerLeave();
			return;
		}
		if (this.gc.demoMode || this.gc.levelEditing || this.gc.wasLevelEditing)
		{
			this.yesNoType = "QuitToMainMenuDemo";
		}
		else if (this.gc.levelType == "Tutorial")
		{
			this.yesNoType = "QuitToMainMenuTutorial";
		}
		else if (!this.gc.serverPlayer)
		{
			this.yesNoType = "QuitToMainMenuClient";
		}
		else
		{
			this.yesNoType = "QuitToMainMenu";
		}
		this.OpenYesNoScreen();
	}

	public void PressedSettingsGraphics()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenSettingsGraphics();
	}

	public void PressedSettingsAudio()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenSettingsAudio();
	}

	public void PressedSettingsGameplay()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenSettingsGameplay();
	}

	public void PressedSettingsLanguages()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenSettingsLanguages();
	}

	public void PressedSettingsTwitch()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenSettingsTwitch();
	}

	public void PressedControlSetup()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenControlSetup();
	}

	public void PressedControlSetup2()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenControlSetup2();
	}

	public void PressedControlSetup3()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.OpenControlSetup3();
	}

	public void PressedControlBindings()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.OpenControlSetup2();
			return;
		}
		this.OpenControlSetup3();
	}

	public void PressedReturnToGame()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.titleScreen && this.canResumeSavedGame)
		{
			this.RestoreGame();
			return;
		}
		this.CloseMainMenu();
	}

	public void PressedFirstControllerSelectKeyboard()
	{
		this.gc.sessionDataBig.player1Controller = "Gamepad";
		if (this.gc.sessionDataBig.player1Controller == "Gamepad")
		{
			this.IncreaseControllerType();
		}
		this.genericJustClosed = true;
		base.StartCoroutine(this.GenericJustClosed());
		this.CloseFirstControllerSelect();
	}

	public void PressedFirstControllerSelectGamepad()
	{
		if (this.gc.sessionDataBig.player1Controller != "Gamepad")
		{
			this.IncreaseControllerType();
		}
		this.CloseControlSetup();
		this.CloseFirstControllerSelect();
	}

	public void PressedFirstControllerSelectConsole()
	{
		this.CloseFirstControllerSelectConsole();
	}

	public void PressedFirstLanguageSelectEnglish()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseFirstLanguageSelect();
	}

	public void PressedFirstLanguageSelectTranslationFiles()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.IncreaseFanTranslationsOn();
		this.CloseFirstLanguageSelect();
	}

	public void PressedRestartGame()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.titleScreen)
		{
			this.PressedGameStartMenu();
			return;
		}
		if (this.gc.demoMode)
		{
			this.PressedReturnToGame();
			return;
		}
		if (this.gc.levelType == "HomeBase")
		{
			this.CloseMainMenu();
			return;
		}
		if (this.gc.levelType == "Tutorial")
		{
			if (!this.gc.sessionDataBig.finishedTutorial)
			{
				this.gc.sessionDataBig.finishedTutorial = true;
				this.gc.unlocks.SaveUnlockData(true);
			}
			this.yesNoType = "SkipTutorialPrompt";
			this.OpenYesNoScreen();
			return;
		}
		if (this.gc.cinematic && this.gc.cinematics.currentCinematic == "Ending")
		{
			this.yesNoType = "SkipEndingPrompt";
			this.OpenYesNoScreen();
			return;
		}
		if (!this.endedGame)
		{
			if (this.gc.wasLevelEditing)
			{
				this.CloseMainMenu();
				this.gc.levelEditor.ReturnToLevelEditor();
				return;
			}
			if (!this.gc.mainGUI.openedCharacterSelect && !this.gc.mainGUI.questNotification.gameIsOver && !this.gc.finishedLevel && !this.gc.levelEditing)
			{
				this.yesNoType = "EndGame";
				this.OpenYesNoScreen();
			}
		}
	}

	public void PressedRestartDemo()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.yesNoType = "RestartDemo";
		this.OpenYesNoScreen();
	}

	public void PressedPlayerLeave()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.yesNoType = "PlayerLeave";
		this.OpenYesNoScreen();
	}

	public void PressedQuitGame()
	{
		if (this.gc.demoMode)
		{
			this.gc.sessionDataBig.player1Controller = "Keyboard";
			this.gc.sessionDataBig.player2Controller = "Gamepad";
			this.PressedStartGame(2);
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.titleScreen)
		{
			this.yesNoType = "QuitGameNoSave";
		}
		else if (this.gc.demoMode || this.gc.levelEditing || this.gc.wasLevelEditing)
		{
			this.yesNoType = "QuitGameDemo";
		}
		else if (!this.gc.serverPlayer)
		{
			this.yesNoType = "QuitGameClient";
		}
		else
		{
			this.yesNoType = "QuitGame";
		}
		this.OpenYesNoScreen();
	}

	public void PressedStartDailyRun()
	{
		this.gc.sessionDataBig.dailyRun = true;
		this.gc.sessionDataBig.dailyRunSeed = this.dailyRunSeed;
		this.gc.sessionDataBig.dailyRunDate = this.dailyRunDate;
		this.gc.sessionDataBig.newCharacter = this.dailyRunCharacter;
		this.gc.sessionDataBig.dailyRunInitialCharacter = this.dailyRunCharacter;
		this.gc.challenges.Add(this.dailyRunMutator);
		this.gc.originalChallenges.Add(this.dailyRunMutator);
		if (this.dailyRunMutator2 != "" && this.dailyRunMutator2 != null)
		{
			this.gc.challenges.Add(this.dailyRunMutator2);
			this.gc.originalChallenges.Add(this.dailyRunMutator2);
		}
		if (this.dailyRunMutator3 != "" && this.dailyRunMutator3 != null)
		{
			this.gc.challenges.Add(this.dailyRunMutator3);
			this.gc.originalChallenges.Add(this.dailyRunMutator3);
		}
		this.gc.sessionDataBig.challenges = this.gc.challenges;
		this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
		this.gc.SetDailyRunText();
		this.gc.minimap.playerMarker.gameObject.SetActive(true);
		this.gc.minimapBig.playerMarker.gameObject.SetActive(true);
		this.PressedStartGame(1);
	}

	public void PressedDailyRunLeaderboards()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
	}

	public void PressedResumeHostMatch()
	{
		this.resumingMultGame = true;
		this.PressedStartHostMatch();
	}

	public void PressedStartHostMatch()
	{
		if (this.gc.usingGDK)
		{
			base.StartCoroutine(this.PressedStartHostMatchPrivilegeCheck());
			return;
		}
		this.PressedStartHostMatch1();
	}

	private IEnumerator PressedStartHostMatchPrivilegeCheck()
	{
		this.gc.gdkFunctions.hasMultiplayerPrivilege = true;
		yield return null;
		Debug.LogError("PressedStartHostMatchPrivilegeCheck");
		this.gc.gdkFunctions.CheckMultiplayerPrivilege(0UL);
		while (this.gc.gdkFunctions.gettingMultiplayerPrivilege != 0)
		{
			yield return null;
		}
		if (!this.gc.gdkFunctions.hasMultiplayerPrivilege || !this.gc.gdkFunctions.hasMultiplayerPrivilegeMajorNelson)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "JoinXboxLiveMultiplayerBlocked";
			this.OpenNotification();
		}
		else
		{
			this.PressedStartHostMatch1();
		}
		yield break;
	}

	public void PressedStartHostMatch1()
	{
		if (this.levelSettingHost == "ResumeSavedGame")
		{
			this.resumingMultGame = true;
		}
		string text = GameObject.Find("HostNameField").GetComponent<InputField>().text;
		string text2 = GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text;
		string text3 = GameObject.Find("HostPasswordField").GetComponent<InputField>().text;
		if (text3 == null)
		{
			text3 = "";
		}
		if (!this.gc.sessionDataBig.usingSteam && !this.gc.consoleVersion && !this.gc.usingUNetMatchmaking)
		{
			if (text2.Length > 20)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
				this.notificationType = "PlayerNameTooLong";
				this.OpenNotification();
				this.resumingMultGame = false;
				return;
			}
			if (text2.Length == 0)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
				this.notificationType = "PlayerNameBlank";
				this.OpenNotification();
				this.resumingMultGame = false;
				return;
			}
			if (text.Contains("^") || text2.Contains("^") || text.Contains("|") || text2.Contains("|") || text.Contains(":") || text2.Contains(":") || text2.Contains("#"))
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
				this.notificationType = "NamesCantContainChar";
				this.OpenNotification();
				this.resumingMultGame = false;
				return;
			}
		}
		if (text.Length > 20)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "GameNameTooLong";
			this.OpenNotification();
			this.resumingMultGame = false;
			return;
		}
		if (text.Length == 0)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "GameNameBlank";
			this.OpenNotification();
			this.resumingMultGame = false;
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		base.StartCoroutine(this.PressedStartHostMatch2(text2, text, text3));
	}

	private IEnumerator PressedStartHostMatch2(string myHostPlayerName, string myHostName, string myHostPassword)
	{
		this.currentConnectingType = "Host";
		if (this.gc.networkManagerB.usingNATTraversal)
		{
			this.OpenConnecting();
		}
		else
		{
			this.OpenConnecting();
		}
		if (this.gc.logoAnimationOn)
		{
			this.gc.audioHandler.MusicFade();
			while (this.gc.audioHandler.musicFadeCoroutine != null)
			{
				yield return null;
			}
		}
		if (this.gc.streamingWorld)
		{
			if (this.resumingMultGame)
			{
				this.gc.saveLoadStreaming.LoadTiles();
				Debug.LogError("LOAD STREAMING WORLD");
			}
			this.gc.sessionDataBig.nextLevelType = "Normal";
			this.gc.loadLevel.IncreaseLevel();
		}
		else if (this.resumingMultGame)
		{
			this.gc.sessionDataBig.restoringGame = true;
			this.gc.saveGame.Load(false, true);
			this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = true;
			this.gc.sessionDataBig.generatingFloorText = "";
			if (!this.gc.consoleVersion && !this.gc.usingUWP)
			{
				if (!this.gc.usingGDK)
				{
					goto IL_019B;
				}
			}
			while (!this.gc.saveGame.loadedGame)
			{
				yield return null;
			}
			IL_019B:
			this.gc.saveGame.loadedGame = false;
			this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.gc.sessionDataBig.nextLevelType = "Normal";
			this.gc.sessionData.gotData = true;
			this.gc.loadLevel.IncreaseLevel();
		}
		if (this.gc.consoleVersion)
		{
			myHostPlayerName = this.gc.consoleFunctions.GetUserName();
		}
		else if (this.gc.sessionDataBig.usingSteam || this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
		{
			myHostPlayerName = this.gc.steamGog.GetPersonaName();
			if (!this.gc.usingUWP && !this.gc.usingUWPFake)
			{
				bool usingGDK = this.gc.usingGDK;
			}
		}
		this.gc.sessionDataBig.multPlayerName = myHostPlayerName;
		this.gc.sessionDataBig.multGameType = "Internet";
		string text = "";
		if (myHostPassword != "" && myHostPassword != null)
		{
			this.gc.sessionDataBig.passwordProtection = true;
			text = "x";
		}
		else
		{
			this.gc.sessionDataBig.passwordProtection = false;
		}
		string text2 = myHostName;
		this.gc.networkManagerB.myLobby = (ulong)((long)global::UnityEngine.Random.Range(0, 9999999));
		if ((!this.gc.sessionDataBig.usingSteam || this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking) && !this.gc.consoleVersion)
		{
			myHostName = string.Concat(new string[]
			{
				myHostName,
				"^",
				myHostPlayerName,
				"^",
				this.gc.networkManagerB.myLobby.ToString(),
				"^",
				this.gc.version,
				"^",
				text,
				"^",
				this.gc.steamGog.GetID().ToString(),
				"^",
				this.gc.floorNameNum,
				"^"
			});
			if (this.gc.challenges.Count > 0)
			{
				myHostName = myHostName + this.gc.challenges[0] + "^";
			}
			else
			{
				myHostName += "^";
			}
			if (this.gc.challenges.Count > 1)
			{
				myHostName = myHostName + this.gc.challenges[1] + "^";
			}
			else
			{
				myHostName += "^";
			}
			if (this.gc.challenges.Count > 2)
			{
				myHostName = myHostName + this.gc.challenges[2] + "^";
			}
			else
			{
				myHostName += "^";
			}
			bool flag = false;
			bool flag2 = false;
			if (this.gc.sessionDataBig.multCampaignData != null)
			{
				flag = true;
			}
			else if (this.gc.sessionDataBig.multChunkPackData != null)
			{
				flag2 = true;
			}
			if (flag)
			{
				myHostName = string.Concat(new string[]
				{
					myHostName,
					"Cmp#",
					this.gc.sessionDataBig.multCampaignData.campaignName,
					"#",
					this.gc.sessionDataBig.multCampaignData.versionNum.ToString(),
					"#"
				});
			}
			else if (flag2)
			{
				string text3 = "Cpk#";
				if (this.chunkPackModeMult)
				{
					text3 += "Y#";
				}
				else
				{
					text3 += "N#";
				}
				for (int i = 0; i < this.gc.sessionDataBig.multChunkPackData.Count; i++)
				{
					ChunkPackData chunkPackData = this.gc.sessionDataBig.multChunkPackData[i];
					if (i != 0)
					{
						text3 += "#";
					}
					text3 = text3 + chunkPackData.chunkPackName + "#" + chunkPackData.versionNum.ToString();
				}
				myHostName = myHostName + text3 + "#";
			}
		}
		this.gc.sessionDataBig.multInternetLevelSetting = this.levelSettingHost;
		if (text2.Contains("Game "))
		{
			this.gc.sessionDataBig.multGameTitle = "";
		}
		else
		{
			this.gc.sessionDataBig.multGameTitle = text2;
		}
		this.gc.sessionDataBig.multPassword = myHostPassword;
		this.gc.sessionDataBig.multPlayerLimit = this.playerLimitSetting;
		this.gc.saveLoad.SaveSettings();
		this.startingGame = true;
		this.gc.multiplayerMode = true;
		this.gc.networkManagerUWP.createMatchAttempt = 0;
		if (!this.gc.consoleVersion)
		{
			if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUNetMatchmaking)
			{
				this.gc.networkManagerB.CreateMatchSteam(myHostName, myHostPlayerName, this.playerLimitSetting, myHostPassword);
			}
			else
			{
				this.gc.networkManagerB.CreateMatch(myHostName, myHostPlayerName, this.playerLimitSetting, myHostPassword);
			}
		}
		yield break;
	}

	public void PressedResumeLANHostButton()
	{
		this.resumingMultGame = true;
		this.PressedStartLANHostButton();
	}

	public void PressedStartLANHostButton()
	{
		if (this.levelSettingLAN == "ResumeSavedGame")
		{
			this.resumingMultGame = true;
		}
		string text = GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text;
		string text2 = GameObject.Find("LANHostPortField").GetComponent<InputField>().text;
		if (text.Length > 20)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "PlayerNameTooLong";
			this.OpenNotification();
			this.resumingMultGame = false;
			return;
		}
		if (text.Length == 0)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "PlayerNameBlank";
			this.OpenNotification();
			this.resumingMultGame = false;
			return;
		}
		if (text2.Length == 0)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "PortBlank";
			this.OpenNotification();
			this.resumingMultGame = false;
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		base.StartCoroutine(this.PressedStartLANHostButton2(text, text2));
	}

	private IEnumerator PressedStartLANHostButton2(string myHostPlayerName, string myHostPort)
	{
		if (this.gc.logoAnimationOn)
		{
			this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = true;
			this.gc.sessionDataBig.generatingFloorText = "";
			if (this.fadeInCoroutine != null)
			{
				base.StopCoroutine(this.fadeInCoroutine);
			}
			this.gc.audioHandler.MusicFade();
			float fadeTime = this.blackScreenCanvasGroup.alpha;
			while (fadeTime < 1f)
			{
				fadeTime += Time.deltaTime * 6f;
				this.blackScreenCanvasGroup.alpha = Mathf.Clamp(fadeTime, 0f, 1f);
				yield return null;
			}
			this.blackScreenCanvasGroup.alpha = 1f;
			while (this.gc.audioHandler.musicFadeCoroutine != null)
			{
				yield return null;
			}
			this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = false;
		}
		else
		{
			this.blackScreenCanvasGroup.alpha = 1f;
		}
		if (this.gc.streamingWorld)
		{
			if (this.resumingMultGame)
			{
				this.gc.saveLoadStreaming.LoadTiles();
				Debug.LogError("LOAD STREAMING WORLD");
			}
			this.gc.sessionDataBig.nextLevelType = "Normal";
			this.gc.loadLevel.IncreaseLevel();
		}
		else if (this.resumingMultGame)
		{
			this.gc.sessionDataBig.restoringGame = true;
			this.gc.saveGame.Load(false, true);
			this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = true;
			this.gc.sessionDataBig.generatingFloorText = "";
			if (!this.gc.consoleVersion && !this.gc.usingUWP)
			{
				if (!this.gc.usingGDK)
				{
					goto IL_0253;
				}
			}
			while (!this.gc.saveGame.loadedGame)
			{
				yield return null;
			}
			IL_0253:
			this.gc.saveGame.loadedGame = false;
			this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.gc.sessionDataBig.nextLevelType = "Normal";
			this.gc.sessionData.gotData = true;
			this.gc.loadLevel.IncreaseLevel();
		}
		this.gc.sessionDataBig.multPlayerName = myHostPlayerName;
		this.gc.sessionDataBig.multGameType = "LAN";
		this.gc.sessionDataBig.passwordProtection = true;
		this.gc.networkManagerUWP.networkPort = int.Parse(myHostPort);
		this.gc.sessionDataBig.multLANPlayerName = myHostPlayerName;
		this.gc.sessionDataBig.multLANLevelSetting = this.levelSettingLAN;
		this.gc.sessionDataBig.multHostPort = myHostPort;
		this.gc.saveLoad.SaveSettings();
		this.BeginLANHostMatch();
		this.gc.networkManagerB.StartHost();
		this.blackScreen.GetComponent<CanvasGroup>().alpha = 0f;
		yield break;
	}

	public IEnumerator CheckForHostStarted()
	{
		Debug.Log("WAITING FOR SERVER ACTIVE");
		while (!NetworkServer.active)
		{
			yield return null;
		}
		this.gc.mainTimeScale = this.gc.selectedTimeScale;
		Debug.Log("WAITING FOR FACILITOR");
		if (this.gc.networkManagerB.usingNATTraversal)
		{
			while (!this.gc.networkManagerB.checkedFacilitator)
			{
				yield return null;
			}
			Debug.Log("STOP WAITING FOR FACILITATOR");
			this.gc.networkManagerB.checkedFacilitator = false;
		}
		this.BeginHostMatch();
		yield break;
	}

	public void BeginHostMatch()
	{
		this.CloseConnecting();
		this.CloseMultiplayerHost();
		this.CloseMultiplayerMenu();
		this.CloseGameStartMenu();
		this.CloseMainMenu();
		this.BeginHostMatch2();
	}

	public void BeginLANHostMatch()
	{
		this.CloseMultiplayerLAN();
		this.CloseMultiplayerMenu();
		this.CloseGameStartMenu();
		this.CloseMainMenu();
		this.BeginHostMatch2();
	}

	public void BeginHostMatch2()
	{
		this.onMenu = false;
		this.onMenuReal = false;
		this.titleScreen = false;
		this.gc.multiplayerMode = true;
		this.gc.sessionDataBig.multiplayerMode = true;
		this.gc.pathStreaming.SetAstarGraphs(false);
		this.gc.proTip.gameObject.SetActive(true);
		if ((this.levelSettingHost == "HomeBase" && this.gc.sessionDataBig.multGameType == "Internet") || (this.levelSettingLAN == "HomeBase" && this.gc.sessionDataBig.multGameType == "LAN"))
		{
			this.gc.proTip.noPercentage = true;
		}
		this.gc.proTip.myText.text = this.gc.nameDB.GetName("StartingGame", "Interface");
		this.gc.sessionDataBig.generatingFloorText = this.gc.proTip.myText.text;
		this.gc.proTip.loadTotal = 8f;
		this.gc.proTip.loadAmount = 1f;
		Debug.Log("25%");
		this.gc.proTip.IncreaseLoadAmount();
		this.gc.proTip.SetupEscText();
		this.resumeGame.GetComponent<Button>().interactable = true;
		Color color = this.resumeGame.transform.Find("Text").GetComponent<Text>().color;
		this.resumeGame.transform.Find("Text").GetComponent<Text>().color = new Color(color.r, color.g, color.b, 1f);
		this.resumeGame.SetActive(true);
		if (!this.gc.sessionDataBig.restoringGame)
		{
			this.gc.sessionData.ClearData();
			this.gc.sessionData.ClearNPCData();
			this.gc.sessionData.gotData = false;
			this.gc.sessionData.usedChunks.Clear();
		}
		if (!this.gc.sessionDataBig.restoringGame)
		{
			this.gc.sessionDataBig.curLevel = 1;
			Debug.Log("CURLEVEL_1: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelEndless = 1;
			this.gc.sessionDataBig.curLevelActual = 1;
			this.gc.saveGame.Invalidate(true);
		}
		if (!this.gc.sessionDataBig.restoringGame)
		{
			this.gc.sessionDataBig.newCharacter = "";
			this.gc.sessionDataBig.newCharacter2 = "";
			this.gc.sessionDataBig.customData1 = null;
			this.gc.sessionDataBig.customData2 = null;
			this.gc.sessionDataBig.customData3 = null;
			this.gc.sessionDataBig.customData4 = null;
		}
		for (int i = 0; i < this.gc.networkManagerB.nextCharacter.Count; i++)
		{
			this.gc.networkManagerB.nextCharacter[i] = "";
		}
		for (int j = 0; j < this.gc.networkManagerB.nextCharacterSuperSpecial.Count; j++)
		{
			this.gc.networkManagerB.nextCharacterSuperSpecial[j] = false;
		}
		for (int k = 0; k < this.gc.networkManagerB.colorsAvailable.Count; k++)
		{
			this.gc.networkManagerB.colorsAvailable[k] = true;
		}
		bool flag = false;
		if (this.gc.sessionDataBig.multCampaignData != null)
		{
			this.gc.customLevel = true;
			this.gc.customCampaign = true;
			this.gc.loadLevel.customCampaign = this.gc.sessionDataBig.multCampaignData;
			if (this.gc.sessionDataBig.multCampaignData.customCharacterData != null)
			{
				if (!this.gc.sessionDataBig.restoringGame)
				{
					this.gc.sessionDataBig.newCharacter = "Custom";
					this.gc.networkManagerB.nextCharacter[0] = "Custom";
					this.gc.sessionDataBig.customData1 = this.gc.sessionDataBig.multCampaignData.customCharacterData;
				}
				flag = true;
			}
			else if (this.gc.sessionDataBig.multCampaignData.character == "None" || this.gc.sessionDataBig.multCampaignData.character == "" || this.gc.sessionDataBig.multCampaignData.character == null || this.gc.sessionDataBig.multCampaignData.character == "PlayerChooses")
			{
				if (!this.gc.sessionDataBig.restoringGame)
				{
					this.gc.sessionDataBig.newCharacter = "";
					this.gc.networkManagerB.nextCharacter[0] = "";
				}
				flag = false;
			}
			else
			{
				if (!this.gc.sessionDataBig.restoringGame)
				{
					this.gc.sessionDataBig.newCharacter = this.gc.sessionDataBig.multCampaignData.character;
					this.gc.networkManagerB.nextCharacter[0] = this.gc.sessionDataBig.multCampaignData.character;
				}
				flag = true;
			}
			try
			{
				if (this.gc.sessionDataBig.multCampaignData.chunkPackToCampaignList.Count > 0)
				{
					this.gc.sessionDataBig.useCustomLevelChunks = true;
					if (this.gc.sessionDataBig.multCampaignData.useOnlyChunkPacks)
					{
						this.gc.sessionDataBig.useOnlyChunkPackChunks = true;
					}
					for (int l = 0; l < this.gc.sessionDataBig.multCampaignData.chunkPackToCampaignList.Count; l++)
					{
						this.gc.loadLevel.chunkPacks.Add(this.gc.sessionDataBig.multCampaignData.chunkPackToCampaignList[l]);
					}
					this.gc.loadLevel.LoadChunkListBasic();
				}
			}
			catch
			{
			}
			this.gc.usingCustomCampaignCharacters = flag;
			this.gc.sessionDataBig.multChunkPackData = null;
		}
		else if (this.gc.sessionDataBig.multChunkPackData != null)
		{
			this.gc.sessionDataBig.useCustomLevelChunks = true;
			if (this.chunkPackModeMult)
			{
				this.gc.sessionDataBig.useOnlyChunkPackChunks = true;
			}
			for (int m = 0; m < this.gc.sessionDataBig.multChunkPackData.Count; m++)
			{
				this.gc.loadLevel.chunkPacks.Add(this.gc.sessionDataBig.multChunkPackData[m]);
			}
			this.gc.loadLevel.LoadChunkListBasic();
			this.gc.sessionDataBig.multCampaignData = null;
		}
		else
		{
			this.gc.sessionDataBig.multCampaignData = null;
			this.gc.sessionDataBig.multChunkPackData = null;
		}
		this.gc.sessionDataBig.startedGame = true;
		this.gc.SetControllersAndLighting();
		if ((this.levelSettingHost == "HomeBase" && this.gc.sessionDataBig.multGameType == "Internet") || (this.levelSettingLAN == "HomeBase" && this.gc.sessionDataBig.multGameType == "LAN"))
		{
			this.gc.levelType = "HomeBase";
			this.gc.sessionDataBig.curLevel = 0;
			Debug.Log("CURLEVEL_2: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelActual = 0;
		}
		else if ((this.levelSettingHost == "Floor2" && this.gc.sessionDataBig.multGameType == "Internet") || (this.levelSettingLAN == "Floor2" && this.gc.sessionDataBig.multGameType == "LAN"))
		{
			this.gc.sessionDataBig.curLevel = 4;
			Debug.Log("CURLEVEL_2: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelEndless = 4;
			this.gc.sessionDataBig.curLevelActual = 1;
			this.gc.sessionDataBig.comingFromElevator = true;
		}
		else if ((this.levelSettingHost == "Floor3" && this.gc.sessionDataBig.multGameType == "Internet") || (this.levelSettingLAN == "Floor3" && this.gc.sessionDataBig.multGameType == "LAN"))
		{
			this.gc.sessionDataBig.curLevel = 7;
			Debug.Log("CURLEVEL_15: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelEndless = 7;
			this.gc.sessionDataBig.curLevelActual = 1;
			this.gc.sessionDataBig.comingFromElevator = true;
		}
		else if ((this.levelSettingHost == "Floor4" && this.gc.sessionDataBig.multGameType == "Internet") || (this.levelSettingLAN == "Floor4" && this.gc.sessionDataBig.multGameType == "LAN"))
		{
			this.gc.sessionDataBig.curLevel = 10;
			Debug.Log("CURLEVEL_16: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelEndless = 10;
			this.gc.sessionDataBig.curLevelActual = 1;
			this.gc.sessionDataBig.comingFromElevator = true;
		}
		else if ((this.levelSettingHost == "Floor5" && this.gc.sessionDataBig.multGameType == "Internet") || (this.levelSettingLAN == "Floor5" && this.gc.sessionDataBig.multGameType == "LAN"))
		{
			this.gc.sessionDataBig.curLevel = 13;
			Debug.Log("CURLEVEL_17: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelEndless = 13;
			this.gc.sessionDataBig.curLevelActual = 1;
			this.gc.sessionDataBig.comingFromElevator = true;
		}
		this.gc.sessionDataBig.coopMode = this.coopMode;
		this.gc.sessionDataBig.fourPlayerMode = this.fourPlayerMode;
		Debug.Log("STARTING MATCH ");
		this.gc.networkManagerUWP.gameObject.SetActive(true);
		this.gc.sessionDataBig.startedFirstGame = true;
		base.transform.Find("SettingsButton").GetComponent<MenuButtonHelper>().SetupText();
		base.transform.Find("ReadThisButton").GetComponent<MenuButtonHelper>().SetupText();
		if (!this.gc.freeVersion && !this.gc.demoMode)
		{
			this.nuggetSlot.SetActive(true);
			this.mutatorList.gameObject.SetActive(true);
		}
		this.gc.SetVersionText();
		this.gc.StartCoroutine(this.BeginHostMatch3());
	}

	private IEnumerator BeginHostMatch3()
	{
		yield return null;
		this.gc.networkManagerB.canAddPlayer = true;
		yield break;
	}

	public void CreateMatchFailed(string failReason)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
		this.CloseConnecting();
		this.notificationType = "CreateMatchFailed";
		this.OpenNotification();
	}

	public void PressedJoinMatchUnet(MatchInfoSnapshot myMatch, string myMatchPassword, string myMatchVersion, string myCustomContent, string myLobbyID, ulong myHostID)
	{
		if (this.gc.usingGDK)
		{
			base.StartCoroutine(this.PressedJoinMatchUnet2(myMatch, myMatchPassword, myMatchVersion, myCustomContent, myLobbyID, myHostID));
			return;
		}
		this.PressedJoinMatchUnet3(myMatch, myMatchPassword, myMatchVersion, myCustomContent, myLobbyID);
	}

	private IEnumerator PressedJoinMatchUnet2(MatchInfoSnapshot myMatch, string myMatchPassword, string myMatchVersion, string myCustomContent, string myLobbyID, ulong myHostID)
	{
		this.gc.gdkFunctions.hasMultiplayerPrivilege = true;
		yield return null;
		Debug.LogError("CHECK HOST ID: " + myHostID.ToString());
		this.gc.gdkFunctions.CheckMultiplayerPrivilege(myHostID);
		while (this.gc.gdkFunctions.gettingMultiplayerPrivilege != 0)
		{
			yield return null;
		}
		if (!this.gc.gdkFunctions.hasMultiplayerPrivilege || !this.gc.gdkFunctions.hasMultiplayerPrivilegeMajorNelson)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "JoinXboxLiveMultiplayerBlocked";
			this.OpenNotification();
		}
		else
		{
			this.PressedJoinMatchUnet3(myMatch, myMatchPassword, myMatchVersion, myCustomContent, myLobbyID);
		}
		yield break;
	}

	public void PressedJoinMatchUnet3(MatchInfoSnapshot myMatch, string myMatchPassword, string myMatchVersion, string myCustomContent, string myLobbyID)
	{
		string text = this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text;
		this.myCurrentMatch = myMatch;
		this.myCurrentLobbyID = myLobbyID;
		if (!myMatch.isPrivate)
		{
			myMatchPassword = "";
		}
		this.previousCurSelected = this.curSelected;
		this.PressedJoinMatch(myMatchPassword, myMatchVersion, myCustomContent);
	}

	public void PressedJoinMatchSteam(ulong myMatch, string myMatchPassword, string myMatchVersion, string myCustomContent)
	{
		string text = this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text;
		this.myCurrentMatchSteam = myMatch;
		this.previousCurSelected = this.curSelected;
		this.PressedJoinMatch(myMatchPassword, myMatchVersion, myCustomContent);
	}

	public void PressedJoinMatchConsole(int myMatch, string myMatchPassword, string myMatchVersion)
	{
		string text = this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text;
		this.myCurrentMatchConsole = myMatch;
		this.previousCurSelected = this.curSelected;
		this.PressedJoinMatch(myMatchPassword, myMatchVersion, "");
	}

	public void PressedJoinMatch(string myMatchPassword, string myMatchVersion, string myCustomContent)
	{
		string text = this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text;
		this.myCurrentPassword = myMatchPassword;
		if (!this.gc.sessionDataBig.usingSteam && !this.gc.consoleVersion && !this.gc.usingUNetMatchmaking)
		{
			if (text.Length > 20)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
				this.notificationType = "PlayerNameTooLong";
				this.OpenNotification();
				return;
			}
			if (text.Length == 0)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
				this.notificationType = "PlayerNameBlank";
				this.OpenNotification();
				return;
			}
			if (text.Contains("^") || text.Contains("|") || text.Contains(":") || text.Contains("#"))
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
				this.notificationType = "NamesCantContainChar";
				this.OpenNotification();
				return;
			}
		}
		if (this.gc.version != myMatchVersion)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "DifferentVersions";
			this.OpenNotification(myMatchVersion);
			return;
		}
		if (myCustomContent != "" && myCustomContent != null)
		{
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string[] array = myCustomContent.Split(new char[] { '^' });
			if (this.gc.usingUNetMatchmaking)
			{
				array = myCustomContent.Split(new char[] { '#' });
			}
			text2 = array[0];
			try
			{
				text3 = array[1];
			}
			catch
			{
			}
			try
			{
				text4 = array[2];
			}
			catch
			{
			}
			if (text3 != "")
			{
				if (text2 == "Cmp")
				{
					List<string> fullCampaignFileList = this.gc.menuGUI.GetFullCampaignFileList();
					bool flag = false;
					for (int i = 0; i < fullCampaignFileList.Count; i++)
					{
						if (fullCampaignFileList[i].Contains("_xxD"))
						{
							fullCampaignFileList[i] = fullCampaignFileList[i].Replace("_xxD", "");
						}
						if (text3 == fullCampaignFileList[i])
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
						this.notificationType = "DifferentCustomContent";
						this.OpenNotification(text3 + " v" + text4);
						return;
					}
				}
				else if (text2 == "Cpk")
				{
					List<string> list = new List<string>();
					List<string> list2 = new List<string>();
					if (array[1] == "Y")
					{
						this.gc.sessionDataBig.useOnlyChunkPackChunks = true;
					}
					else
					{
						this.gc.sessionDataBig.useOnlyChunkPackChunks = false;
					}
					try
					{
						for (int j = 2; j < 999; j += 2)
						{
							list.Add(array[j]);
							try
							{
								list2.Add(array[j + 1]);
							}
							catch
							{
								list.Remove(list[list.Count - 1]);
							}
						}
					}
					catch
					{
					}
					List<string> fullChunkPackFileList = this.gc.menuGUI.GetFullChunkPackFileList();
					bool flag2 = true;
					string text5 = "";
					string text6 = "";
					for (int k = 0; k < list.Count; k++)
					{
						bool flag3 = false;
						for (int l = 0; l < fullChunkPackFileList.Count; l++)
						{
							if (fullChunkPackFileList[l].Contains("_xxD"))
							{
								fullChunkPackFileList[l] = fullChunkPackFileList[l].Replace("_xxD", "");
							}
							if (list[k] == fullChunkPackFileList[l])
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3)
						{
							flag2 = false;
							text5 = list[k];
							text6 = list2[k];
							break;
						}
					}
					if (!flag2)
					{
						this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
						this.notificationType = "DifferentCustomContent";
						this.OpenNotification(text5 + " v" + text6);
						return;
					}
				}
			}
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.gc.consoleVersion)
		{
			text = this.gc.consoleFunctions.GetUserName();
		}
		else if (this.gc.sessionDataBig.usingSteam || this.gc.usingUWP || this.gc.usingUWPFake || this.gc.usingGDK)
		{
			text = this.gc.steamGog.GetPersonaName();
			if (!this.gc.usingUWP && !this.gc.usingUWPFake)
			{
				bool usingGDK = this.gc.usingGDK;
			}
		}
		this.gc.sessionDataBig.multPlayerName = text;
		this.gc.sessionDataBig.multGameType = "Internet";
		if (myMatchPassword != "")
		{
			this.gc.sessionDataBig.passwordProtection = true;
			this.OpenPasswordEntry();
			return;
		}
		this.gc.sessionDataBig.passwordProtection = false;
		this.PressedJoinMatch2("");
	}

	public void PressedSubmitPasswordButtonA()
	{
		string text = GameObject.Find("PasswordEntryField").GetComponent<InputField>().text;
		this.myRealPassword = text;
		this.gc.sessionDataBig.quitToMainMenuReason = "";
		if (!this.gc.consoleVersion)
		{
			this.PressedJoinMatch2(text);
			return;
		}
		if (text == this.myCurrentPassword)
		{
			this.PressedJoinMatch2(text);
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
		this.ClosePasswordEntry();
		this.notificationType = "PasswordIncorrect";
		this.OpenNotification();
	}

	public void PressedStartLANClientButton()
	{
		string text = GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text;
		string text2 = GameObject.Find("LANClientPortField").GetComponent<InputField>().text;
		string text3 = GameObject.Find("LANClientAddressField").GetComponent<InputField>().text;
		if (text.Length > 20)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "PlayerNameTooLong";
			this.OpenNotification();
			return;
		}
		if (text.Length == 0)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "PlayerNameBlank";
			this.OpenNotification();
			return;
		}
		if (text2.Length == 0)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "PortBlank";
			this.OpenNotification();
			return;
		}
		if (text3.Length == 0)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.notificationType = "IPAddressBlank";
			this.OpenNotification();
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.gc.sessionDataBig.multPlayerName = text;
		this.gc.sessionDataBig.multGameType = "LAN";
		this.gc.sessionDataBig.passwordProtection = true;
		this.gc.networkManagerUWP.networkAddress = text3;
		this.gc.networkManagerUWP.networkPort = int.Parse(text2);
		this.gc.sessionDataBig.multLANPlayerName = text;
		this.gc.sessionDataBig.multIPAddress = text3;
		this.gc.sessionDataBig.multClientPort = text2;
		this.gc.saveLoad.SaveSettings();
		this.currentConnectingType = "Client";
		this.OpenConnecting();
		this.checkForLANConnectCoroutine = base.StartCoroutine(this.CheckForLANConnect());
		this.gc.networkManagerB.StartClient();
	}

	public IEnumerator CheckForLANConnect()
	{
		while (!this.gc.networkManagerB.IsClientConnected())
		{
			yield return null;
		}
		this.BeginLANJoinMatch();
		yield break;
	}

	public IEnumerator CheckForInternetConnect()
	{
		Debug.Log("WAITING FOR CLIENT CONNECT");
		while (!this.gc.networkManagerB.IsClientConnected())
		{
			yield return null;
		}
		this.gc.mainTimeScale = this.gc.selectedTimeScale;
		if (this.gc.networkManagerB.usingNATTraversal)
		{
			Debug.Log("WAITING FOR FACILITOR");
			while (!this.gc.networkManagerB.checkedFacilitator)
			{
				yield return null;
			}
			Debug.Log("STOP WAITING FOR FACILITATOR");
			this.gc.networkManagerB.checkedFacilitator = false;
		}
		this.BeginJoinMatch();
		yield break;
	}

	public void PressedJoinMatch2(string myPassword)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.ClosePasswordEntry();
		this.currentConnectingType = "Client";
		if (this.gc.networkManagerB.usingNATTraversal)
		{
			this.OpenConnecting();
			base.StartCoroutine(this.CheckForInternetConnect());
		}
		else
		{
			this.OpenConnecting();
		}
		if (!this.gc.consoleVersion)
		{
			if (this.gc.sessionDataBig.usingSteam && !this.gc.usingUNetMatchmaking)
			{
				this.gc.networkManagerB.JoinMatchSteam(this.myCurrentMatchSteam, this.myRealPassword);
				return;
			}
			this.gc.networkManagerB.myLobby = ulong.Parse(this.myCurrentLobbyID);
			if (this.myRealPassword == null)
			{
				this.myRealPassword = "";
			}
			this.gc.networkManagerB.JoinMatch(this.myCurrentMatch, this.myRealPassword);
		}
	}

	public void BeginJoinMatch()
	{
		this.CloseConnecting();
		this.CloseMultiplayerJoin();
		this.CloseMultiplayerMenu();
		this.CloseGameStartMenu();
		this.CloseMainMenu();
		this.BeginJoinMatch2();
	}

	public void BeginLANJoinMatch()
	{
		this.CloseConnecting();
		this.CloseMultiplayerLAN();
		this.CloseMultiplayerMenu();
		this.CloseGameStartMenu();
		this.CloseMainMenu();
		this.BeginJoinMatch2();
	}

	public void BeginJoinMatch2()
	{
		this.gc.audioHandler.MusicStop();
		this.onMenu = false;
		this.onMenuReal = false;
		this.titleScreen = false;
		this.gc.multiplayerMode = true;
		this.gc.sessionDataBig.multiplayerMode = true;
		this.gc.pathStreaming.SetAstarGraphs(true);
		this.gc.proTip.gameObject.SetActive(true);
		this.gc.proTip.myText.text = this.gc.nameDB.GetName("WaitingForHost", "Interface");
		this.gc.sessionDataBig.generatingFloorText = this.gc.proTip.myText.text;
		this.gc.proTip.loadTotal = 8f;
		this.gc.proTip.loadAmount = 1f;
		Debug.Log("25%");
		this.gc.proTip.startingClient = true;
		this.gc.proTip.IncreaseLoadAmount();
		this.gc.proTip.SetupEscText();
		this.resumeGame.GetComponent<Button>().interactable = true;
		Color color = this.resumeGame.transform.Find("Text").GetComponent<Text>().color;
		this.resumeGame.transform.Find("Text").GetComponent<Text>().color = new Color(color.r, color.g, color.b, 1f);
		this.resumeGame.SetActive(true);
		this.gc.sessionData.ClearData();
		this.gc.sessionData.ClearNPCData();
		this.gc.sessionData.gotData = false;
		this.gc.sessionData.usedChunks.Clear();
		this.gc.clientRestoringCharacter = false;
		if (this.onlineClientSaveValid == 2)
		{
			this.gc.clientRestoringCharacter = true;
		}
		else
		{
			this.gc.saveGame.CreateSavedGameClient();
		}
		this.gc.sessionDataBig.multCampaignData = null;
		this.gc.sessionDataBig.multChunkPackData = null;
		this.gc.sessionDataBig.curLevel = 1;
		Debug.Log("CURLEVEL_3: " + this.gc.sessionDataBig.curLevel.ToString());
		this.gc.sessionDataBig.curLevelEndless = 1;
		this.gc.sessionDataBig.curLevelActual = 1;
		this.gc.sessionDataBig.startedGame = true;
		this.gc.SetControllersAndLighting();
		this.gc.sessionDataBig.coopMode = this.coopMode;
		this.gc.sessionDataBig.fourPlayerMode = this.fourPlayerMode;
		this.gc.sessionDataBig.newCharacter = "";
		this.gc.sessionDataBig.newCharacter2 = "";
		this.gc.sessionDataBig.customData1 = null;
		this.gc.sessionDataBig.customData2 = null;
		this.gc.sessionDataBig.customData3 = null;
		this.gc.sessionDataBig.customData4 = null;
		for (int i = 0; i < this.gc.networkManagerB.nextCharacter.Count; i++)
		{
			this.gc.networkManagerB.nextCharacter[i] = "";
		}
		for (int j = 0; j < this.gc.networkManagerB.nextCharacterSuperSpecial.Count; j++)
		{
			this.gc.networkManagerB.nextCharacterSuperSpecial[j] = false;
		}
		for (int k = 0; k < this.gc.networkManagerB.colorsAvailable.Count; k++)
		{
			this.gc.networkManagerB.colorsAvailable[k] = true;
		}
		if (this.myCurrentMatch == null)
		{
			Debug.Log("JOINING MATCH");
		}
		else
		{
			Debug.Log("JOINING MATCH " + this.myCurrentMatch.name);
		}
		this.gc.networkManagerUWP.gameObject.SetActive(true);
		this.gc.sessionDataBig.startedFirstGame = true;
		this.gc.serverPlayer = false;
		base.transform.Find("SettingsButton").GetComponent<MenuButtonHelper>().SetupText();
		base.transform.Find("ReadThisButton").GetComponent<MenuButtonHelper>().SetupText();
		if (!this.gc.freeVersion && !this.gc.demoMode)
		{
			this.nuggetSlot.SetActive(true);
			this.mutatorList.gameObject.SetActive(true);
		}
		this.gc.SetVersionText();
	}

	public void JoinMatchFailed(string failReason)
	{
		Debug.Log("JoinMatchFailed " + failReason);
		if (this.tryAnotherRegion < 3 && (this.gc.sessionDataBig.usingSteam || this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking || this.gc.consoleVersion))
		{
			this.tryAnotherRegion++;
			string text = "";
			if (this.tryAnotherRegion == 1)
			{
				text = "us1-mm.unet.unity3d.com";
			}
			else if (this.tryAnotherRegion == 2)
			{
				text = "eu1-mm.unet.unity3d.com";
			}
			else if (this.tryAnotherRegion == 3)
			{
				text = "ap1-mm.unet.unity3d.com";
			}
			Debug.Log("Retrying connect on " + text);
			if (this.gc.usingUWP || this.gc.usingGDK)
			{
				this.gc.networkManagerUWP.SetMatchHost(text, this.gc.networkManagerUWP.matchPort, true);
			}
			if (!this.gc.consoleVersion)
			{
				if (this.gc.usingUNetMatchmaking)
				{
					this.gc.networkManagerB.JoinMatch(this.myCurrentMatch, this.myRealPassword);
					return;
				}
				this.gc.networkManagerB.JoinMatchSteam(this.myCurrentMatchSteam, this.myRealPassword);
				return;
			}
		}
		else
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			this.CloseConnecting();
			this.notificationType = "JoinMatchFailed";
			if (failReason.Contains("match is already full"))
			{
				this.notificationType = "ServerFull";
			}
			this.OpenNotification();
			this.tryAnotherRegion = 0;
		}
	}

	public void PressedCancelConnectingButton()
	{
		this.CloseConnecting();
		if (this.currentConnectingType == "Host")
		{
			this.gc.networkManagerB.StopHost();
			if (this.checkForHostStartedCoroutine != null)
			{
				base.StopCoroutine(this.checkForHostStartedCoroutine);
			}
			this.gc.multiplayerMode = false;
			this.startingGame = false;
			this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultHost");
			return;
		}
		if (this.currentConnectingType == "Client")
		{
			this.gc.networkManagerB.StopClient();
			if (this.checkForLANConnectCoroutine != null)
			{
				base.StopCoroutine(this.checkForLANConnectCoroutine);
			}
			if (this.checkForInternetConnectCoroutine != null)
			{
				base.StopCoroutine(this.checkForInternetConnectCoroutine);
			}
			if (this.gc.sessionDataBig.multGameType == "LAN")
			{
				this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultLAN");
				return;
			}
			this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultJoin");
		}
	}

	public void PressedRefreshMatches()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		this.RefreshMatches();
	}

	public void SetRegionText()
	{
		Text component = this.multiplayerJoinContent.transform.Find("RegionButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.freeVersion || this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
		{
			string text = this.matchRegion;
			if (text != null)
			{
				if (text == "ClosestRegion")
				{
					component.text = this.gc.nameDB.GetName("ClosestRegion", "Interface");
					return;
				}
				if (text == "US")
				{
					component.text = "US";
					return;
				}
				if (text == "EU")
				{
					component.text = "EU";
					return;
				}
				if (!(text == "AP"))
				{
					return;
				}
				component.text = "AP";
				return;
			}
		}
		else
		{
			string text = this.matchRegion;
			if (text != null)
			{
				if (text == "Far")
				{
					component.text = this.gc.nameDB.GetName("RegionFar", "Interface");
					return;
				}
				if (text == "Worldwide")
				{
					component.text = this.gc.nameDB.GetName("RegionWorldwide", "Interface");
					return;
				}
				if (!(text == "Close"))
				{
					return;
				}
				component.text = this.gc.nameDB.GetName("RegionClose", "Interface");
			}
		}
	}

	public void PressedIncreaseRegion()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.freeVersion || this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
		{
			if (this.matchRegion == "ClosestRegion")
			{
				this.matchRegion = "US";
			}
			else if (this.matchRegion == "US")
			{
				this.matchRegion = "EU";
			}
			else if (this.matchRegion == "EU")
			{
				this.matchRegion = "AP";
			}
			else if (this.matchRegion == "AP")
			{
				this.matchRegion = "ClosestRegion";
			}
		}
		else if (this.matchRegion == "Far")
		{
			this.matchRegion = "Worldwide";
		}
		else if (this.matchRegion == "Worldwide")
		{
			this.matchRegion = "Close";
		}
		else if (this.matchRegion == "Close")
		{
			this.matchRegion = "Far";
		}
		this.gc.sessionDataBig.regionSetting = this.matchRegion;
		this.SetRegionText();
		this.gc.saveLoad.SaveSettings();
	}

	public void PressedDecreaseRegion()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.freeVersion || this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
		{
			if (this.matchRegion == "ClosestRegion")
			{
				this.matchRegion = "AP";
			}
			else if (this.matchRegion == "AP")
			{
				this.matchRegion = "EU";
			}
			else if (this.matchRegion == "EU")
			{
				this.matchRegion = "US";
			}
			else if (this.matchRegion == "US")
			{
				this.matchRegion = "ClosestRegion";
			}
		}
		else if (this.matchRegion == "Far")
		{
			this.matchRegion = "Close";
		}
		else if (this.matchRegion == "Worldwide")
		{
			this.matchRegion = "Far";
		}
		else if (this.matchRegion == "Close")
		{
			this.matchRegion = "Worldwide";
		}
		this.gc.sessionDataBig.regionSetting = this.matchRegion;
		this.SetRegionText();
		this.gc.saveLoad.SaveSettings();
	}

	public void SetFilterText()
	{
		Text component = this.multiplayerJoinContent.transform.Find("FilterButton").transform.Find("Text2").GetComponent<Text>();
		if (this.multFilter == "" || this.multFilter == null)
		{
			this.multFilter = "None";
		}
		if (this.multFilter == "None" || this.multFilter == "Mutators")
		{
			component.text = this.gc.nameDB.GetName(this.multFilter, "Interface");
		}
		else if (this.multFilter == "VersionNum" && this.gc.usingGalaxy && !this.gc.usingUNetMatchmaking)
		{
			component.text = this.gc.nameDB.GetName("PingNumHeading", "Interface");
		}
		else
		{
			component.text = this.gc.nameDB.GetName(this.multFilter + "Heading", "Interface");
		}
		this.FilterMatches();
		this.gc.sessionDataBig.multFilter = this.multFilter;
		this.gc.saveLoad.SaveSettings();
	}

	public void FilterMatches()
	{
		if (this.multFilter != "None")
		{
			this.matchHelpers.Sort();
		}
		if (this.multFilter == "NumPlayers" || this.multFilter == "LevelName" || this.multFilter == "Mutators")
		{
			if (this.multFilter != this.prevMultFilter)
			{
				this.matchHelpers.Reverse();
			}
			else if (!this.justFilteredReverse)
			{
				this.justFilteredReverse = true;
			}
			else
			{
				this.justFilteredReverse = false;
				this.matchHelpers.Reverse();
			}
		}
		else if (!(this.multFilter != this.prevMultFilter))
		{
			if (!this.justFilteredReverse)
			{
				this.matchHelpers.Reverse();
				this.justFilteredReverse = true;
			}
			else
			{
				this.justFilteredReverse = false;
			}
		}
		int num = 0;
		foreach (MenuButtonHelper menuButtonHelper in this.matchHelpers)
		{
			menuButtonHelper.transform.localPosition = new Vector2(-20f, (float)(num * -60 + this.matchListingYOffset));
			num++;
		}
		base.StartCoroutine(this.SetGameListingScrolling(false));
	}

	public void PressedIncreaseFilter()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		this.prevMultFilter = this.multFilter;
		this.justFilteredReverse = false;
		if (this.multFilter == "None" || this.multFilter == "" || this.multFilter == null)
		{
			this.multFilter = "PasswordProtected";
		}
		else if (this.multFilter == "PasswordProtected")
		{
			if (this.gc.consoleVersion)
			{
				this.multFilter = "Friends";
			}
			else
			{
				this.multFilter = "NumPlayers";
			}
		}
		else if (this.multFilter == "Friends")
		{
			this.multFilter = "NumPlayers";
		}
		else if (this.multFilter == "NumPlayers")
		{
			this.multFilter = "GameName";
		}
		else if (this.multFilter == "GameName")
		{
			this.multFilter = "HostName";
		}
		else if (this.multFilter == "HostName")
		{
			if (this.gc.usingUNetMatchmaking)
			{
				this.multFilter = "VersionNum";
			}
			else
			{
				this.multFilter = "LevelName";
			}
		}
		else if (this.multFilter == "LevelName")
		{
			this.multFilter = "Mutators";
		}
		else if (this.multFilter == "Mutators")
		{
			this.multFilter = "VersionNum";
		}
		else if (this.multFilter == "VersionNum")
		{
			this.multFilter = "None";
		}
		this.SetFilterText();
	}

	public void PressedDecreaseFilter()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		this.prevMultFilter = this.multFilter;
		this.justFilteredReverse = false;
		if (this.multFilter == "None" || this.multFilter == "" || this.multFilter == null)
		{
			this.multFilter = "VersionNum";
		}
		else if (this.multFilter == "PasswordProtected")
		{
			this.multFilter = "None";
		}
		else if (this.multFilter == "NumPlayers")
		{
			if (this.gc.consoleVersion)
			{
				this.multFilter = "Friends";
			}
			else
			{
				this.multFilter = "PasswordProtected";
			}
		}
		else if (this.multFilter == "Friends")
		{
			this.multFilter = "PasswordProtected";
		}
		else if (this.multFilter == "GameName")
		{
			this.multFilter = "NumPlayers";
		}
		else if (this.multFilter == "HostName")
		{
			this.multFilter = "GameName";
		}
		else if (this.multFilter == "LevelName")
		{
			this.multFilter = "HostName";
		}
		else if (this.multFilter == "Mutators")
		{
			this.multFilter = "LevelName";
		}
		else if (this.multFilter == "VersionNum")
		{
			if (this.gc.usingUNetMatchmaking)
			{
				this.multFilter = "HostName";
			}
			else
			{
				this.multFilter = "Mutators";
			}
		}
		this.SetFilterText();
	}

	public void PressedFilterHeading(string filterType)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.prevMultFilter != this.multFilter)
		{
			this.justFilteredReverse = false;
		}
		this.prevMultFilter = this.multFilter;
		this.multFilter = filterType;
		this.SetFilterText();
	}

	public void PressedMusicSetting()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.musicOn)
		{
			this.gc.musicOn = false;
			this.gc.sessionDataBig.musicOn = false;
			this.gc.musicPlayer.Stop();
			base.transform.Find("MusicSetting").GetComponentInChildren<Text>().text = "Music: Off";
			return;
		}
		this.gc.musicOn = true;
		this.gc.sessionDataBig.musicOn = true;
		this.gc.audioHandler.MusicPlay();
		base.transform.Find("MusicSetting").GetComponentInChildren<Text>().text = "Music: On";
	}

	public void SetPlayerLimitText()
	{
		this.multiplayerHostContent.transform.Find("PlayerLimitButton").transform.Find("Text2").GetComponent<Text>().text = this.playerLimitSetting.ToString() ?? "";
	}

	public void PressedIncreasePlayerLimit()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.playerLimitSetting < 4)
		{
			this.playerLimitSetting++;
		}
		this.SetPlayerLimitText();
	}

	public void PressedDecreasePlayerLimit()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.playerLimitSetting > 2)
		{
			this.playerLimitSetting--;
		}
		this.SetPlayerLimitText();
	}

	public void SetLevelTextGeneral(Text myText, string mySetting)
	{
		if (mySetting == "NewGame")
		{
			if (this.gc.sessionDataBig.multCampaignData != null)
			{
				myText.text = "1";
				return;
			}
			myText.text = "1-1";
			return;
		}
		else
		{
			if (mySetting == "Floor2")
			{
				myText.text = "2-1";
				return;
			}
			if (mySetting == "Floor3")
			{
				myText.text = "3-1";
				return;
			}
			if (mySetting == "Floor4")
			{
				myText.text = "4-1";
				return;
			}
			if (mySetting == "Floor5")
			{
				myText.text = "5-1";
				return;
			}
			myText.text = this.gc.nameDB.GetName(mySetting, "Interface");
			return;
		}
	}

	public void SetLevelTextHost()
	{
		Text component = this.multiplayerHostContent.transform.Find("LevelHostButton").transform.Find("Text2").GetComponent<Text>();
		this.SetLevelTextGeneral(component, this.levelSettingHost);
	}

	public void PressedIncreaseLevelHost()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (!this.gc.freeVersion)
		{
			if (this.gc.sessionDataBig.multCampaignData != null)
			{
				if (this.levelSettingHost == "NewGame")
				{
					if (!this.canResumeSavedMultGame)
					{
						this.levelSettingHost = "NewGame";
					}
					else
					{
						this.levelSettingHost = "ResumeSavedGame";
					}
				}
				else if (this.levelSettingHost == "ResumeSavedGame")
				{
					this.levelSettingHost = "NewGame";
				}
			}
			else if (this.levelSettingHost == "NewGame")
			{
				if (this.gc.unlocks.GetUnlock("Floor2", "Floor").unlocked)
				{
					this.levelSettingHost = "Floor2";
				}
				else
				{
					this.levelSettingHost = "HomeBase";
				}
			}
			else if (this.levelSettingHost == "Floor2")
			{
				if (this.gc.unlocks.GetUnlock("Floor3", "Floor").unlocked)
				{
					this.levelSettingHost = "Floor3";
				}
				else
				{
					this.levelSettingHost = "HomeBase";
				}
			}
			else if (this.levelSettingHost == "Floor3")
			{
				if (this.gc.unlocks.GetUnlock("Floor4", "Floor").unlocked)
				{
					this.levelSettingHost = "Floor4";
				}
				else
				{
					this.levelSettingHost = "HomeBase";
				}
			}
			else if (this.levelSettingHost == "Floor4")
			{
				if (this.gc.unlocks.GetUnlock("Floor5", "Floor").unlocked)
				{
					this.levelSettingHost = "Floor5";
				}
				else
				{
					this.levelSettingHost = "HomeBase";
				}
			}
			else if (this.levelSettingHost == "Floor5")
			{
				this.levelSettingHost = "HomeBase";
			}
			else if (this.levelSettingHost == "HomeBase")
			{
				if (!this.canResumeSavedMultGame)
				{
					this.levelSettingHost = "NewGame";
				}
				else
				{
					this.levelSettingHost = "ResumeSavedGame";
				}
			}
			else if (this.levelSettingHost == "ResumeSavedGame")
			{
				this.levelSettingHost = "NewGame";
			}
		}
		this.SetLevelTextHost();
	}

	public void PressedDecreaseLevelHost()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (!this.gc.freeVersion)
		{
			if (this.gc.sessionDataBig.multCampaignData != null)
			{
				if (this.levelSettingHost == "NewGame")
				{
					if (!this.canResumeSavedMultGame)
					{
						this.levelSettingHost = "NewGame";
					}
					else
					{
						this.levelSettingHost = "ResumeSavedGame";
					}
				}
				else if (this.levelSettingHost == "ResumeSavedGame")
				{
					this.levelSettingHost = "NewGame";
				}
			}
			else if (this.levelSettingHost == "NewGame")
			{
				if (!this.canResumeSavedMultGame)
				{
					this.levelSettingHost = "HomeBase";
				}
				else
				{
					this.levelSettingHost = "ResumeSavedGame";
				}
			}
			else if (this.levelSettingHost == "HomeBase")
			{
				if (this.gc.unlocks.GetUnlock("Floor5", "Floor").unlocked)
				{
					this.levelSettingHost = "Floor5";
				}
				else if (this.gc.unlocks.GetUnlock("Floor4", "Floor").unlocked)
				{
					this.levelSettingHost = "Floor4";
				}
				else if (this.gc.unlocks.GetUnlock("Floor3", "Floor").unlocked)
				{
					this.levelSettingHost = "Floor3";
				}
				else if (this.gc.unlocks.GetUnlock("Floor2", "Floor").unlocked)
				{
					this.levelSettingHost = "Floor2";
				}
				else
				{
					this.levelSettingHost = "NewGame";
				}
			}
			else if (this.levelSettingHost == "Floor2")
			{
				this.levelSettingHost = "NewGame";
			}
			else if (this.levelSettingHost == "Floor3")
			{
				this.levelSettingHost = "Floor2";
			}
			else if (this.levelSettingHost == "Floor4")
			{
				this.levelSettingHost = "Floor3";
			}
			else if (this.levelSettingHost == "Floor5")
			{
				this.levelSettingHost = "Floor4";
			}
			else if (this.levelSettingHost == "ResumeSavedGame")
			{
				this.levelSettingHost = "HomeBase";
			}
		}
		this.SetLevelTextHost();
	}

	public void SetLevelTextLAN()
	{
		Text component = this.multiplayerLANContent.transform.Find("LevelLANButton").transform.Find("Text2").GetComponent<Text>();
		this.SetLevelTextGeneral(component, this.levelSettingLAN);
	}

	public void PressedIncreaseLevelLAN()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (!this.gc.freeVersion)
		{
			if (this.gc.sessionDataBig.multCampaignData != null)
			{
				if (this.levelSettingLAN == "NewGame")
				{
					if (!this.canResumeSavedMultGame)
					{
						this.levelSettingLAN = "NewGame";
					}
					else
					{
						this.levelSettingLAN = "ResumeSavedGame";
					}
				}
				else if (this.levelSettingLAN == "ResumeSavedGame")
				{
					this.levelSettingLAN = "NewGame";
				}
			}
			else if (this.levelSettingLAN == "NewGame")
			{
				if (this.gc.unlocks.GetUnlock("Floor2", "Floor").unlocked)
				{
					this.levelSettingLAN = "Floor2";
				}
				else
				{
					this.levelSettingLAN = "HomeBase";
				}
			}
			else if (this.levelSettingLAN == "Floor2")
			{
				if (this.gc.unlocks.GetUnlock("Floor3", "Floor").unlocked)
				{
					this.levelSettingLAN = "Floor3";
				}
				else
				{
					this.levelSettingLAN = "HomeBase";
				}
			}
			else if (this.levelSettingLAN == "Floor3")
			{
				if (this.gc.unlocks.GetUnlock("Floor4", "Floor").unlocked)
				{
					this.levelSettingLAN = "Floor4";
				}
				else
				{
					this.levelSettingLAN = "HomeBase";
				}
			}
			else if (this.levelSettingLAN == "Floor4")
			{
				if (this.gc.unlocks.GetUnlock("Floor5", "Floor").unlocked)
				{
					this.levelSettingLAN = "Floor5";
				}
				else
				{
					this.levelSettingLAN = "HomeBase";
				}
			}
			else if (this.levelSettingLAN == "Floor5")
			{
				this.levelSettingLAN = "HomeBase";
			}
			else if (this.levelSettingLAN == "HomeBase")
			{
				if (!this.canResumeSavedMultGame)
				{
					this.levelSettingLAN = "NewGame";
				}
				else
				{
					this.levelSettingLAN = "ResumeSavedGame";
				}
			}
			else if (this.levelSettingLAN == "ResumeSavedGame")
			{
				this.levelSettingLAN = "NewGame";
			}
		}
		this.SetLevelTextLAN();
	}

	public void PressedDecreaseLevelLAN()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (!this.gc.freeVersion)
		{
			if (this.gc.sessionDataBig.multCampaignData != null)
			{
				if (this.levelSettingLAN == "NewGame")
				{
					if (!this.canResumeSavedMultGame)
					{
						this.levelSettingLAN = "NewGame";
					}
					else
					{
						this.levelSettingLAN = "ResumeSavedGame";
					}
				}
				else if (this.levelSettingLAN == "ResumeSavedGame")
				{
					this.levelSettingLAN = "NewGame";
				}
			}
			else if (this.levelSettingLAN == "NewGame")
			{
				if (!this.canResumeSavedMultGame)
				{
					this.levelSettingLAN = "HomeBase";
				}
				else
				{
					this.levelSettingLAN = "ResumeSavedGame";
				}
			}
			else if (this.levelSettingLAN == "HomeBase")
			{
				if (this.gc.unlocks.GetUnlock("Floor5", "Floor").unlocked)
				{
					this.levelSettingLAN = "Floor5";
				}
				else if (this.gc.unlocks.GetUnlock("Floor4", "Floor").unlocked)
				{
					this.levelSettingLAN = "Floor4";
				}
				else if (this.gc.unlocks.GetUnlock("Floor3", "Floor").unlocked)
				{
					this.levelSettingLAN = "Floor3";
				}
				else if (this.gc.unlocks.GetUnlock("Floor2", "Floor").unlocked)
				{
					this.levelSettingLAN = "Floor2";
				}
				else
				{
					this.levelSettingLAN = "NewGame";
				}
			}
			else if (this.levelSettingLAN == "Floor2")
			{
				this.levelSettingLAN = "NewGame";
			}
			else if (this.levelSettingLAN == "Floor3")
			{
				this.levelSettingLAN = "Floor2";
			}
			else if (this.levelSettingLAN == "Floor4")
			{
				this.levelSettingLAN = "Floor3";
			}
			else if (this.levelSettingLAN == "Floor5")
			{
				this.levelSettingLAN = "Floor4";
			}
			else if (this.levelSettingLAN == "ResumeSavedGame")
			{
				this.levelSettingLAN = "HomeBase";
			}
		}
		this.SetLevelTextLAN();
	}

	public void SetResolutionText()
	{
		Text text = this.settingsGraphicsContent.transform.Find("ResolutionButton").transform.Find("Text2").GetComponent<Text>();
		if (this.firstGraphicsSelect.activeSelf)
		{
			text = this.firstGraphicsSelect.transform.Find("ResolutionButton").transform.Find("Text2").GetComponent<Text>();
		}
		text.text = this.resolutions[this.resNum].width.ToString() + "x" + this.resolutions[this.resNum].height.ToString();
	}

	public void PressedIncreaseResolution()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		this.resNum++;
		if (this.resNum >= this.resolutions.Length)
		{
			this.resNum = 0;
		}
		this.SetResolutionText();
	}

	public void PressedDecreaseResolution()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		this.resNum--;
		if (this.resNum < 0)
		{
			this.resNum = this.resolutions.Length - 1;
		}
		this.SetResolutionText();
	}

	public void SetFullScreenText()
	{
		Text text = this.settingsGraphicsContent.transform.Find("FullScreenButton").transform.Find("Text2").GetComponent<Text>();
		if (this.firstGraphicsSelect.activeSelf)
		{
			text = this.firstGraphicsSelect.transform.Find("FullScreenButton").transform.Find("Text2").GetComponent<Text>();
		}
		if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.ExclusiveFullScreen)
		{
			text.text = this.gc.nameDB.GetName("ExclusiveFullScreen", "Interface");
			string text2 = this.gc.sessionDataBig.gameLanguage;
			if (text2 != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num <= 2499415067U)
				{
					if (num <= 505713757U)
					{
						if (num != 380651494U)
						{
							if (num == 505713757U)
							{
								if (text2 == "brazilian")
								{
									text.text = "Tela cheia";
									return;
								}
							}
						}
						else if (text2 == "russian")
						{
							text.text = "Во весь экран";
							return;
						}
					}
					else if (num != 599131013U)
					{
						if (num == 2499415067U)
						{
							if (text2 == "english")
							{
								text.text = "Full Screen";
								return;
							}
						}
					}
					else if (text2 == "french")
					{
						text.text = "Plein écran";
						return;
					}
				}
				else if (num <= 3210859552U)
				{
					if (num != 2805355685U)
					{
						if (num == 3210859552U)
						{
							if (text2 == "koreana")
							{
								text.text = "전체화면";
								return;
							}
						}
					}
					else if (text2 == "schinese")
					{
						text.text = "全屏";
						return;
					}
				}
				else if (num != 3405445907U)
				{
					if (num == 3719199419U)
					{
						if (text2 == "spanish")
						{
							text.text = "Pantalla completa";
							return;
						}
					}
				}
				else if (text2 == "german")
				{
					text.text = "Vollbild";
					return;
				}
			}
			text.text = "Full Screen";
			return;
		}
		if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.FullScreenWindow)
		{
			text.text = this.gc.nameDB.GetName("FullScreenWindow", "Interface");
			string text2 = this.gc.sessionDataBig.gameLanguage;
			if (text2 != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num <= 2499415067U)
				{
					if (num <= 505713757U)
					{
						if (num != 380651494U)
						{
							if (num == 505713757U)
							{
								if (text2 == "brazilian")
								{
									text.text = "Janela de tela cheia";
									return;
								}
							}
						}
						else if (text2 == "russian")
						{
							text.text = "Полноэкранное окно";
							return;
						}
					}
					else if (num != 599131013U)
					{
						if (num == 2499415067U)
						{
							if (text2 == "english")
							{
								text.text = "Full Screen Window";
								return;
							}
						}
					}
					else if (text2 == "french")
					{
						text.text = "Fenêtre plein écran";
						return;
					}
				}
				else if (num <= 3210859552U)
				{
					if (num != 2805355685U)
					{
						if (num == 3210859552U)
						{
							if (text2 == "koreana")
							{
								text.text = "전체 화면 창";
								return;
							}
						}
					}
					else if (text2 == "schinese")
					{
						text.text = "全屏窗口";
						return;
					}
				}
				else if (num != 3405445907U)
				{
					if (num == 3719199419U)
					{
						if (text2 == "spanish")
						{
							text.text = "Ventana de pantalla completa";
							return;
						}
					}
				}
				else if (text2 == "german")
				{
					text.text = "Vollbildfenster";
					return;
				}
			}
			text.text = "Full Screen Window";
			return;
		}
		if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.MaximizedWindow)
		{
			text.text = this.gc.nameDB.GetName("MaximizedWindow", "Interface");
			string text2 = this.gc.sessionDataBig.gameLanguage;
			if (text2 != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num <= 2499415067U)
				{
					if (num <= 505713757U)
					{
						if (num != 380651494U)
						{
							if (num == 505713757U)
							{
								if (text2 == "brazilian")
								{
									text.text = "Janela maximizada";
									return;
								}
							}
						}
						else if (text2 == "russian")
						{
							text.text = "Развернутое окно";
							return;
						}
					}
					else if (num != 599131013U)
					{
						if (num == 2499415067U)
						{
							if (text2 == "english")
							{
								text.text = "Maximized Window";
								return;
							}
						}
					}
					else if (text2 == "french")
					{
						text.text = "Fenêtre maximisée";
						return;
					}
				}
				else if (num <= 3210859552U)
				{
					if (num != 2805355685U)
					{
						if (num == 3210859552U)
						{
							if (text2 == "koreana")
							{
								text.text = "최대화된 창";
								return;
							}
						}
					}
					else if (text2 == "schinese")
					{
						text.text = "最大化窗口";
						return;
					}
				}
				else if (num != 3405445907U)
				{
					if (num == 3719199419U)
					{
						if (text2 == "spanish")
						{
							text.text = "Ventana maximizada";
							return;
						}
					}
				}
				else if (text2 == "german")
				{
					text.text = "Maximiertes Fenster";
					return;
				}
			}
			text.text = "Maximized Window";
			return;
		}
		if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.Windowed)
		{
			text.text = this.gc.nameDB.GetName("Windowed", "Interface");
			string text2 = this.gc.sessionDataBig.gameLanguage;
			if (text2 != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num <= 2499415067U)
				{
					if (num <= 505713757U)
					{
						if (num != 380651494U)
						{
							if (num == 505713757U)
							{
								if (text2 == "brazilian")
								{
									text.text = "Janela";
									return;
								}
							}
						}
						else if (text2 == "russian")
						{
							text.text = "Оконный режим";
							return;
						}
					}
					else if (num != 599131013U)
					{
						if (num == 2499415067U)
						{
							if (text2 == "english")
							{
								text.text = "Windowed";
								return;
							}
						}
					}
					else if (text2 == "french")
					{
						text.text = "Fenêtré";
						return;
					}
				}
				else if (num <= 3210859552U)
				{
					if (num != 2805355685U)
					{
						if (num == 3210859552U)
						{
							if (text2 == "koreana")
							{
								text.text = "창 모드";
								return;
							}
						}
					}
					else if (text2 == "schinese")
					{
						text.text = "窗口模式";
						return;
					}
				}
				else if (num != 3405445907U)
				{
					if (num == 3719199419U)
					{
						if (text2 == "spanish")
						{
							text.text = "Ventana";
							return;
						}
					}
				}
				else if (text2 == "german")
				{
					text.text = "Fenstermodus";
					return;
				}
			}
			text.text = "Windowed";
		}
	}

	public void PressedIncreaseFullScreen()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.ExclusiveFullScreen)
		{
			this.gc.sessionDataBig.fullScreenMode = FullScreenMode.FullScreenWindow;
		}
		else if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.FullScreenWindow)
		{
			this.gc.sessionDataBig.fullScreenMode = FullScreenMode.MaximizedWindow;
		}
		else if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.MaximizedWindow)
		{
			this.gc.sessionDataBig.fullScreenMode = FullScreenMode.Windowed;
		}
		else if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.Windowed)
		{
			this.gc.sessionDataBig.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		}
		this.SetFullScreenText();
	}

	public void PressedDecreaseFullScreen()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.ExclusiveFullScreen)
		{
			this.gc.sessionDataBig.fullScreenMode = FullScreenMode.Windowed;
		}
		else if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.FullScreenWindow)
		{
			this.gc.sessionDataBig.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		}
		else if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.MaximizedWindow)
		{
			this.gc.sessionDataBig.fullScreenMode = FullScreenMode.FullScreenWindow;
		}
		else if (this.gc.sessionDataBig.fullScreenMode == FullScreenMode.Windowed)
		{
			this.gc.sessionDataBig.fullScreenMode = FullScreenMode.MaximizedWindow;
		}
		this.SetFullScreenText();
	}

	public void SetMusicVolText()
	{
		this.settingsAudioContent.transform.Find("MusicVolumeButton").transform.Find("Text2").GetComponent<Text>().text = this.musicVol.ToString() ?? "";
	}

	public void PressedIncreaseMusicVolume()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.musicVol < 100)
		{
			this.musicVol += 5;
		}
		this.gc.sessionDataBig.musicVolume = this.musicVol;
		this.gc.musicVolume = (float)this.musicVol;
		this.gc.audioHandler.SetMusicVol();
		this.SetMusicVolText();
	}

	public void PressedDecreaseMusicVolume()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.musicVol > 0)
		{
			this.musicVol -= 5;
		}
		this.gc.sessionDataBig.musicVolume = this.musicVol;
		this.gc.musicVolume = (float)this.musicVol;
		this.gc.audioHandler.SetMusicVol();
		this.SetMusicVolText();
	}

	public void SetSFXVolText()
	{
		this.settingsAudioContent.transform.Find("SFXVolumeButton").transform.Find("Text2").GetComponent<Text>().text = this.SFXVol.ToString() ?? "";
	}

	public void PressedIncreaseSFXVolume()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.SFXVol < 100)
		{
			this.SFXVol += 5;
		}
		this.gc.sessionDataBig.SFXVolume = this.SFXVol;
		this.gc.SFXVolume = (float)this.SFXVol;
		this.gc.audioHandler.ChangeAllSoundVolumes();
		this.SetSFXVolText();
	}

	public void PressedDecreaseSFXVolume()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.SFXVol > 0)
		{
			this.SFXVol -= 5;
		}
		this.gc.sessionDataBig.SFXVolume = this.SFXVol;
		this.gc.SFXVolume = (float)this.SFXVol;
		this.gc.audioHandler.ChangeAllSoundVolumes();
		this.SetSFXVolText();
	}

	public void SetSoundWhenUnfocusedText()
	{
		Text component = this.settingsAudioContent.transform.Find("SoundWhenUnfocusedButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.soundWhenUnfocused)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseSoundWhenUnfocused()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.soundWhenUnfocused)
		{
			this.gc.soundWhenUnfocused = false;
		}
		else
		{
			this.gc.soundWhenUnfocused = true;
		}
		this.gc.sessionDataBig.soundWhenUnfocused = this.gc.soundWhenUnfocused;
		this.SetSoundWhenUnfocusedText();
	}

	public void SetScreenShakeText()
	{
		Text component = this.settingsGameplayContent.transform.Find("ScreenShakeButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.screenShakeDisabled)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
			return;
		}
		if (this.gc.screenShakeHalved)
		{
			component.text = this.gc.nameDB.GetName("Low", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("High", "Interface");
	}

	public void PressedIncreaseScreenShake()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.screenShakeDisabled)
		{
			this.gc.screenShakeDisabled = false;
			this.gc.screenShakeHalved = true;
		}
		else if (this.gc.screenShakeHalved)
		{
			this.gc.screenShakeDisabled = false;
			this.gc.screenShakeHalved = false;
		}
		else
		{
			this.gc.screenShakeDisabled = true;
			this.gc.screenShakeHalved = false;
		}
		this.gc.sessionDataBig.screenShakeDisabled = this.gc.screenShakeDisabled;
		this.gc.sessionDataBig.screenShakeHalved = this.gc.screenShakeHalved;
		this.SetScreenShakeText();
	}

	public void PressedDecreaseScreenShake()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.screenShakeDisabled)
		{
			this.gc.screenShakeDisabled = false;
			this.gc.screenShakeHalved = false;
		}
		else if (this.gc.screenShakeHalved)
		{
			this.gc.screenShakeDisabled = true;
			this.gc.screenShakeHalved = false;
		}
		else
		{
			this.gc.screenShakeDisabled = false;
			this.gc.screenShakeHalved = true;
		}
		this.gc.sessionDataBig.screenShakeDisabled = this.gc.screenShakeDisabled;
		this.gc.sessionDataBig.screenShakeHalved = this.gc.screenShakeHalved;
		this.SetScreenShakeText();
	}

	public void SetBloodTypeText()
	{
		Text component = this.settingsGameplayContent.transform.Find("BloodButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.bloodEnabled)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseBloodType()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.bloodEnabled)
		{
			this.gc.bloodEnabled = false;
		}
		else
		{
			this.gc.bloodEnabled = true;
		}
		this.gc.sessionDataBig.bloodEnabled = this.gc.bloodEnabled;
		this.SetBloodTypeText();
	}

	public void PressedDecreaseBloodType()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.bloodEnabled)
		{
			this.gc.bloodEnabled = false;
		}
		else
		{
			this.gc.bloodEnabled = true;
		}
		this.gc.sessionDataBig.bloodEnabled = this.gc.bloodEnabled;
		this.SetBloodTypeText();
	}

	public void SetAlienFXText()
	{
		Text component = this.settingsGameplayContent.transform.Find("AlienFXButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.alienFXEnabled)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseAlienFX()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.alienFXEnabled)
		{
			this.gc.sessionDataBig.alienFXEnabled = false;
		}
		else
		{
			this.gc.sessionDataBig.alienFXEnabled = true;
			this.gc.alienFX.InitializeAlienFX();
		}
		this.SetAlienFXText();
	}

	public void PressedDecreaseAlienFX()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.alienFXEnabled)
		{
			this.gc.sessionDataBig.alienFXEnabled = false;
		}
		else
		{
			this.gc.sessionDataBig.alienFXEnabled = true;
			this.gc.alienFX.InitializeAlienFX();
		}
		this.SetAlienFXText();
	}

	public void SetFontSelectionText()
	{
		Text component = this.settingsGameplayContent.transform.Find("FontSelectionButton").transform.Find("Text2").GetComponent<Text>();
		string text = this.gc.sessionDataBig.fontSelection;
		if (text != null)
		{
			if (text == "NormalFont")
			{
				component.text = this.gc.nameDB.GetName("NormalFont", "Interface");
				return;
			}
			if (text == "AlternateFont")
			{
				component.text = this.gc.nameDB.GetName("AlternateFont", "Interface");
				return;
			}
		}
		component.text = this.gc.nameDB.GetName("NormalFont", "Interface");
		this.gc.sessionDataBig.fontSelection = "NormalFont";
	}

	public void PressedIncreaseFontSelection()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.startedGame || this.gc.levelEditing)
		{
			this.notificationType = "CantChangeFontSelection";
			this.OpenNotification();
			return;
		}
		if (this.gc.sessionDataBig.fontSelection == "NormalFont")
		{
			this.gc.sessionDataBig.fontSelection = "AlternateFont";
		}
		else
		{
			this.gc.sessionDataBig.fontSelection = "NormalFont";
		}
		this.fontSelection = this.gc.sessionDataBig.fontSelection;
		this.SetFontSelectionText();
	}

	public void PressedDecreaseFontSelection()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.startedGame || this.gc.levelEditing)
		{
			this.notificationType = "CantChangeFontSelection";
			this.OpenNotification();
			return;
		}
		if (this.gc.sessionDataBig.fontSelection == "NormalFont")
		{
			this.gc.sessionDataBig.fontSelection = "AlternateFont";
		}
		else
		{
			this.gc.sessionDataBig.fontSelection = "NormalFont";
		}
		this.fontSelection = this.gc.sessionDataBig.fontSelection;
		this.SetFontSelectionText();
	}

	public void SetEndLevelTimerText()
	{
		Text component = this.settingsGameplayContent.transform.Find("EndLevelTimerButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.endLevelTimer)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseEndLevelTimer()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.endLevelTimer)
		{
			this.gc.sessionDataBig.endLevelTimer = false;
		}
		else
		{
			this.gc.sessionDataBig.endLevelTimer = true;
		}
		this.SetEndLevelTimerText();
	}

	public void Set2PlayerCameraText()
	{
		Text component = this.settingsGameplayContent.transform.Find("CoopCameraButton").transform.Find("Text2").GetComponent<Text>();
		string splitScreenMode = this.gc.sessionDataBig.splitScreenMode;
		if (splitScreenMode != null)
		{
			if (splitScreenMode == "FullAndSplit")
			{
				component.text = this.gc.nameDB.GetName("FullAndSplit", "Interface");
				return;
			}
			if (splitScreenMode == "Full")
			{
				component.text = this.gc.nameDB.GetName("Full", "Interface");
				return;
			}
			if (!(splitScreenMode == "Split"))
			{
				return;
			}
			component.text = this.gc.nameDB.GetName("Split", "Interface");
			if (this.gc.coopMode)
			{
				this.gc.cameraContainerS1.transform.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y, -10f);
				this.gc.cameraContainerS2.transform.position = new Vector3(this.gc.playerAgent2.tr.position.x, this.gc.playerAgent2.tr.position.y, -10f);
			}
		}
	}

	public void PressedIncrease2PlayerCamera()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.splitScreenMode == "FullAndSplit")
		{
			this.gc.sessionDataBig.splitScreenMode = "Full";
		}
		else if (this.gc.sessionDataBig.splitScreenMode == "Full")
		{
			this.gc.sessionDataBig.splitScreenMode = "Split";
		}
		else if (this.gc.sessionDataBig.splitScreenMode == "Split")
		{
			this.gc.sessionDataBig.splitScreenMode = "FullAndSplit";
		}
		this.gc.noCameraSwitch = false;
		this.Set2PlayerCameraText();
	}

	public void PressedDecrease2PlayerCamera()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.splitScreenMode == "FullAndSplit")
		{
			this.gc.sessionDataBig.splitScreenMode = "Split";
		}
		else if (this.gc.sessionDataBig.splitScreenMode == "Split")
		{
			this.gc.sessionDataBig.splitScreenMode = "Full";
		}
		else if (this.gc.sessionDataBig.splitScreenMode == "Full")
		{
			this.gc.sessionDataBig.splitScreenMode = "FullAndSplit";
		}
		this.gc.noCameraSwitch = false;
		this.Set2PlayerCameraText();
	}

	public void Set4PlayerCameraText()
	{
		Text component = this.settingsGameplayContent.transform.Find("FourPlayerCameraButton").transform.Find("Text2").GetComponent<Text>();
		string splitScreenModeFourPlayer = this.gc.sessionDataBig.splitScreenModeFourPlayer;
		if (splitScreenModeFourPlayer != null)
		{
			if (splitScreenModeFourPlayer == "Full")
			{
				component.text = this.gc.nameDB.GetName("Full", "Interface");
				return;
			}
			if (!(splitScreenModeFourPlayer == "Split"))
			{
				return;
			}
			component.text = this.gc.nameDB.GetName("Split", "Interface");
			if (this.gc.fourPlayerMode)
			{
				this.gc.cameraContainerS1.transform.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y, -10f);
				this.gc.cameraContainerS2.transform.position = new Vector3(this.gc.playerAgent2.tr.position.x, this.gc.playerAgent2.tr.position.y, -10f);
				this.gc.cameraContainerS3.transform.position = new Vector3(this.gc.playerAgent3.tr.position.x, this.gc.playerAgent3.tr.position.y, -10f);
				if (!this.gc.sessionDataBig.threePlayer)
				{
					this.gc.cameraContainerS4.transform.position = new Vector3(this.gc.playerAgent4.tr.position.x, this.gc.playerAgent4.tr.position.y, -10f);
				}
			}
		}
	}

	public void PressedIncrease4PlayerCamera()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.splitScreenModeFourPlayer == "Full")
		{
			this.gc.sessionDataBig.splitScreenModeFourPlayer = "Split";
		}
		else if (this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split")
		{
			this.gc.sessionDataBig.splitScreenModeFourPlayer = "Full";
		}
		this.gc.noCameraSwitch = false;
		this.Set4PlayerCameraText();
	}

	public void PressedDecrease4PlayerCamera()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split")
		{
			this.gc.sessionDataBig.splitScreenModeFourPlayer = "Full";
		}
		else if (this.gc.sessionDataBig.splitScreenModeFourPlayer == "Full")
		{
			this.gc.sessionDataBig.splitScreenModeFourPlayer = "Split";
		}
		this.gc.noCameraSwitch = false;
		this.Set4PlayerCameraText();
	}

	public void SetFreezeFrameText()
	{
		Text component = this.settingsGameplayContent.transform.Find("FreezeFrameButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.freezeFramesDisabled)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("On", "Interface");
	}

	public void PressedIncreaseFreezeFrame()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.freezeFramesDisabled)
		{
			this.gc.freezeFramesDisabled = false;
		}
		else
		{
			this.gc.freezeFramesDisabled = true;
		}
		this.gc.sessionDataBig.freezeFramesDisabled = this.gc.freezeFramesDisabled;
		this.SetFreezeFrameText();
	}

	public void PressedDecreaseFreezeFrames()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.freezeFramesDisabled)
		{
			this.gc.freezeFramesDisabled = false;
		}
		else
		{
			this.gc.freezeFramesDisabled = true;
		}
		this.gc.sessionDataBig.freezeFramesDisabled = this.gc.freezeFramesDisabled;
		this.SetFreezeFrameText();
	}

	public void SetDamageNumbersText()
	{
		Text component = this.settingsGameplayContent.transform.Find("DamageNumbersButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.damageNumbersDisabled)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("On", "Interface");
	}

	public void PressedIncreaseDamageNumbers()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.damageNumbersDisabled)
		{
			this.gc.damageNumbersDisabled = false;
		}
		else
		{
			this.gc.damageNumbersDisabled = true;
		}
		this.gc.sessionDataBig.damageNumbersDisabled = this.gc.damageNumbersDisabled;
		this.SetDamageNumbersText();
	}

	public void PressedDecreaseDamageNumbers()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.damageNumbersDisabled)
		{
			this.gc.damageNumbersDisabled = false;
		}
		else
		{
			this.gc.damageNumbersDisabled = true;
		}
		this.gc.sessionDataBig.damageNumbersDisabled = this.gc.damageNumbersDisabled;
		this.SetDamageNumbersText();
	}

	public void SetObjectGlowText()
	{
		Text component = this.settingsGameplayContent.transform.Find("ObjectGlowButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.objectGlowDisabled)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
			this.gc.playerAgent.checkUseWithItemsAgain = true;
			if (this.gc.loadComplete)
			{
				for (int i = 0; i < this.gc.objectRealList.Count; i++)
				{
					if (this.gc.objectRealList[i].objectSprite != null && !this.gc.objectRealList[i].destroyed)
					{
						this.gc.objectRealList[i].objectSprite.useWithItem[0] = false;
						this.gc.objectRealList[i].objectSprite.useWithItemB[0] = false;
						this.gc.objectRealList[i].objectSprite.useWithItem[1] = false;
						this.gc.objectRealList[i].objectSprite.useWithItemB[1] = false;
						this.gc.objectRealList[i].objectSprite.useWithItem[2] = false;
						this.gc.objectRealList[i].objectSprite.useWithItemB[2] = false;
						this.gc.objectRealList[i].objectSprite.useWithItem[3] = false;
						this.gc.objectRealList[i].objectSprite.useWithItemB[3] = false;
						if (this.gc.objectRealList[i].objectSprite.curShader[0] == "UseWithItem" || this.gc.objectRealList[i].objectSprite.curShader[0] == "UseWithItemB")
						{
							this.gc.objectRealList[i].objectSprite.curShader[0] = "Off";
							this.gc.objectRealList[i].objectSprite.RefreshRenderer();
						}
						if (this.gc.objectRealList[i].objectSprite.curShader[1] == "UseWithItem" || this.gc.objectRealList[i].objectSprite.curShader[1] == "UseWithItemB")
						{
							this.gc.objectRealList[i].objectSprite.curShader[1] = "Off";
							this.gc.objectRealList[i].objectSprite.RefreshRenderer();
						}
						if (this.gc.objectRealList[i].objectSprite.curShader[2] == "UseWithItem" || this.gc.objectRealList[i].objectSprite.curShader[2] == "UseWithItemB")
						{
							this.gc.objectRealList[i].objectSprite.curShader[2] = "Off";
							this.gc.objectRealList[i].objectSprite.RefreshRenderer();
						}
						if (this.gc.objectRealList[i].objectSprite.curShader[3] == "UseWithItem" || this.gc.objectRealList[i].objectSprite.curShader[3] == "UseWithItemB")
						{
							this.gc.objectRealList[i].objectSprite.curShader[3] = "Off";
							this.gc.objectRealList[i].objectSprite.RefreshRenderer();
						}
					}
				}
			}
			for (int j = 0; j < this.gc.itemList.Count; j++)
			{
				this.gc.itemList[j].objectSprite.useWithItemB[0] = false;
				this.gc.itemList[j].objectSprite.useWithItemB[1] = false;
				this.gc.itemList[j].objectSprite.useWithItemB[2] = false;
				this.gc.itemList[j].objectSprite.useWithItemB[3] = false;
				this.gc.itemList[j].objectSprite.curShader[0] = "Off";
				this.gc.itemList[j].objectSprite.RefreshRenderer();
			}
			return;
		}
		component.text = this.gc.nameDB.GetName("On", "Interface");
		for (int k = 0; k < this.gc.itemList.Count; k++)
		{
			if (!this.gc.itemList[k].cantPickUp)
			{
				this.gc.itemList[k].objectSprite.useWithItemB[0] = true;
				this.gc.itemList[k].objectSprite.useWithItemB[1] = true;
				this.gc.itemList[k].objectSprite.useWithItemB[2] = true;
				this.gc.itemList[k].objectSprite.useWithItemB[3] = true;
			}
		}
	}

	public void PressedIncreaseObjectGlow()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.objectGlowDisabled)
		{
			this.gc.objectGlowDisabled = false;
		}
		else
		{
			this.gc.objectGlowDisabled = true;
		}
		this.gc.sessionDataBig.objectGlowDisabled = this.gc.objectGlowDisabled;
		this.SetObjectGlowText();
	}

	public void PressedDecreaseObjectGlow()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.objectGlowDisabled)
		{
			this.gc.objectGlowDisabled = false;
		}
		else
		{
			this.gc.objectGlowDisabled = true;
		}
		this.gc.sessionDataBig.objectGlowDisabled = this.gc.objectGlowDisabled;
		this.SetObjectGlowText();
	}

	public void SetMinimapText()
	{
		Text component = this.settingsGameplayContent.transform.Find("MinimapButton").transform.Find("Text2").GetComponent<Text>();
		string minimapSetting = this.gc.sessionDataBig.minimapSetting;
		if (minimapSetting != null)
		{
			if (!(minimapSetting == "AlwaysOn"))
			{
				if (!(minimapSetting == "Off"))
				{
					return;
				}
				component.text = this.gc.nameDB.GetName("Off", "Interface");
				if (this.gc.loadComplete)
				{
					this.gc.mainGUI.openedMinimap = false;
					this.gc.minimap.go.SetActive(false);
					this.gc.mainGUI.StartCoroutine(this.gc.mainGUI.HideInterfaceAnim("Minimap"));
				}
			}
			else
			{
				component.text = this.gc.nameDB.GetName("On", "Interface");
				if (this.gc.loadComplete && !this.gc.coopMode && !this.gc.fourPlayerMode)
				{
					this.gc.mainGUI.openedMinimap = true;
					this.gc.minimap.go.SetActive(true);
					this.gc.mainGUI.StartCoroutine(this.gc.mainGUI.ShowInterfaceAnim("Minimap"));
					return;
				}
			}
		}
	}

	public void PressedIncreaseMinimap()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
		{
			this.gc.sessionDataBig.minimapSetting = "Off";
		}
		else
		{
			this.gc.sessionDataBig.minimapSetting = "AlwaysOn";
		}
		this.SetMinimapText();
	}

	public void PressedDecreaseMinimap()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
		{
			this.gc.sessionDataBig.minimapSetting = "Off";
		}
		else
		{
			this.gc.sessionDataBig.minimapSetting = "AlwaysOn";
		}
		this.SetMinimapText();
	}

	public void SetAutoSortInventoryText()
	{
		Text component = this.settingsGameplayContent.transform.Find("AutoSortInventoryButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.autoSortInventory)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			InvSlot.autoSort = true;
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
		InvSlot.autoSort = false;
	}

	public void PressedIncreaseAutoSortInventory()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.startedGame && this.gc.levelType != "HomeBase")
		{
			this.notificationType = "CantChangeAutoSort";
			this.OpenNotification();
			return;
		}
		if (this.gc.autoSortInventory)
		{
			this.gc.autoSortInventory = false;
		}
		else
		{
			this.gc.autoSortInventory = true;
		}
		this.gc.sessionDataBig.autoSortInventory = this.gc.autoSortInventory;
		this.SetAutoSortInventoryText();
	}

	public void PressedDecreaseAutoSortInventory()
	{
		if (this.gc.sessionDataBig.startedGame && this.gc.levelType != "HomeBase")
		{
			this.notificationType = "CantChangeAutoSort";
			this.OpenNotification();
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.autoSortInventory)
		{
			this.gc.autoSortInventory = false;
		}
		else
		{
			this.gc.autoSortInventory = true;
		}
		this.gc.sessionDataBig.autoSortInventory = this.gc.autoSortInventory;
		this.SetAutoSortInventoryText();
	}

	public void SetAutoAimText()
	{
		Text component = this.settingsGameplayContent.transform.Find("AutoAimButton").transform.Find("Text2").GetComponent<Text>();
		string autoAim = this.gc.sessionDataBig.autoAim;
		if (autoAim != null)
		{
			if (autoAim == "On")
			{
				component.text = this.gc.nameDB.GetName("On", "Interface");
				return;
			}
			if (!(autoAim == "Off"))
			{
				return;
			}
			component.text = this.gc.nameDB.GetName("Off", "Interface");
		}
	}

	public void PressedIncreaseAutoAim()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.autoAim == "On")
		{
			this.gc.sessionDataBig.autoAim = "Off";
		}
		else
		{
			this.gc.sessionDataBig.autoAim = "On";
		}
		this.SetAutoAimText();
	}

	public void SetAutoEquipWeaponsText()
	{
		Text component = this.settingsGameplayContent.transform.Find("AutoEquipWeaponsButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.autoEquipWeapons)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseAutoEquipWeapons()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.autoEquipWeapons)
		{
			this.gc.sessionDataBig.autoEquipWeapons = false;
		}
		else
		{
			this.gc.sessionDataBig.autoEquipWeapons = true;
		}
		this.SetAutoEquipWeaponsText();
	}

	public void SetPvpText()
	{
		Text component = this.settingsGameplayContent.transform.Find("PvpButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.pvp)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreasePvp()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.pvp)
		{
			this.gc.sessionDataBig.pvp = false;
		}
		else
		{
			this.gc.sessionDataBig.pvp = true;
		}
		this.SetPvpText();
		if ((this.gc.multiplayerMode && this.gc.serverPlayer) || !this.gc.multiplayerMode)
		{
			this.gc.pvp = this.gc.sessionDataBig.pvp;
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				Text component = this.settingsGameplayContent.transform.Find("PvpButton").transform.Find("Text2").GetComponent<Text>();
				this.gc.playerAgent.objectMult.SendChatAnnouncement("ChangedPVPMode", component.text, "");
			}
		}
	}

	public void SetSlowMotionMenusText()
	{
		Text component = this.settingsGameplayContent.transform.Find("SlowMotionMenus1PButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.slowMotionMenus)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseSlowMotionMenus()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.slowMotionMenus)
		{
			this.gc.sessionDataBig.slowMotionMenus = false;
		}
		else
		{
			this.gc.sessionDataBig.slowMotionMenus = true;
		}
		this.SetSlowMotionMenusText();
	}

	public void SetSlowMotionCinematicText()
	{
		Text component = this.settingsGameplayContent.transform.Find("SlowMotionCinematic1PButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.slowMotionCinematic)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseSlowMotionCinematic()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.slowMotionCinematic)
		{
			this.gc.sessionDataBig.slowMotionCinematic = false;
		}
		else
		{
			this.gc.sessionDataBig.slowMotionCinematic = true;
		}
		this.SetSlowMotionCinematicText();
	}

	public void SetSaveSlotText()
	{
		this.settingsGameplayContent.transform.Find("ChangeSaveSlotButton").transform.Find("Text2").GetComponent<Text>().text = this.saveSlotSetting.ToString() ?? "";
	}

	public void PressedIncreaseSaveSlot()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.titleScreen)
		{
			if (this.saveSlotSetting < 5)
			{
				this.saveSlotSetting++;
			}
			else
			{
				this.saveSlotSetting = 1;
			}
			this.SetSaveSlotText();
			return;
		}
		this.notificationType = "SaveSlotCantChange";
		this.OpenNotification();
	}

	public void PressedDecreaseSaveSlot()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.titleScreen)
		{
			if (this.saveSlotSetting > 1)
			{
				this.saveSlotSetting--;
			}
			else
			{
				this.saveSlotSetting = 5;
			}
			this.SetSaveSlotText();
			return;
		}
		this.notificationType = "SaveSlotCantChange";
		this.OpenNotification();
	}

	public void SetShowPlayerIdentifierText()
	{
		Text component = this.settingsGameplayContent.transform.Find("ShowPlayerIdentifierButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.showPlayerIdentifier)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseShowPlayerIdentifier()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.showPlayerIdentifier)
		{
			this.gc.sessionDataBig.showPlayerIdentifier = false;
			if (!this.titleScreen && !this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
			{
				this.gc.playerAgent.playerIdentifier.GetComponent<tk2dSprite>().gameObject.SetActive(false);
			}
		}
		else
		{
			this.gc.sessionDataBig.showPlayerIdentifier = true;
			if (!this.titleScreen && !this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
			{
				tk2dSprite component = this.gc.playerAgent.playerIdentifier.GetComponent<tk2dSprite>();
				component.gameObject.SetActive(true);
				component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier1"));
			}
		}
		this.SetShowPlayerIdentifierText();
	}

	public void SetShowNPCIdentifierText()
	{
		Text component = this.settingsGameplayContent.transform.Find("ShowNPCIdentifierButton").transform.Find("Text2").GetComponent<Text>();
		if (!this.gc.sessionDataBig.noShowNPCIdentifier)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseShowNPCIdentifier()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (!this.gc.sessionDataBig.noShowNPCIdentifier)
		{
			this.gc.sessionDataBig.noShowNPCIdentifier = true;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.isPlayer == 0 && !agent.objectAgent)
				{
					try
					{
						if (agent.playerIdentifier.activeSelf)
						{
							agent.identifierRel = relStatus.Neutral;
							agent.playerIdentifier.SetActive(false);
						}
					}
					catch
					{
					}
				}
			}
		}
		else
		{
			this.gc.sessionDataBig.noShowNPCIdentifier = false;
		}
		this.SetShowNPCIdentifierText();
	}

	public void SetTimerOnText()
	{
		Text component = this.settingsGameplayContent.transform.Find("TimerOnButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.timerOn)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseTimerOn()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.timerOn)
		{
			this.gc.sessionDataBig.timerOn = false;
			if (this.gc.levelType == "Normal" && !this.titleScreen)
			{
				this.gc.timer.myText.text = "";
			}
		}
		else
		{
			this.gc.sessionDataBig.timerOn = true;
		}
		this.SetTimerOnText();
	}

	public void SetProfanityFilterText()
	{
		Text component = this.settingsGameplayContent.transform.Find("ProfanityFilterButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.profanityFilter)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseProfanityFilter()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.profanityFilter)
		{
			this.gc.sessionDataBig.profanityFilter = false;
		}
		else
		{
			this.gc.sessionDataBig.profanityFilter = true;
		}
		this.SetProfanityFilterText();
	}

	public void SetLightingTypeText()
	{
		Text component = this.settingsGraphicsContent.transform.Find("LightingButton").transform.Find("Text2").GetComponent<Text>();
		string text = this.lightingType;
		if (text != null)
		{
			if (!(text == "Full"))
			{
				if (!(text == "Med"))
				{
					if (text == "None")
					{
						component.text = this.gc.nameDB.GetName("None", "Interface");
					}
				}
				else
				{
					component.text = this.gc.nameDB.GetName("Medium", "Interface");
				}
			}
			else
			{
				component.text = this.gc.nameDB.GetName("Full", "Interface");
			}
		}
		this.gc.sessionDataBig.lightingType = this.lightingType;
	}

	public void PressedIncreaseLightingType()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.lightingType == "Full")
		{
			this.lightingType = "Med";
		}
		else if (this.lightingType == "Med")
		{
			this.lightingType = "None";
		}
		else if (this.lightingType == "None")
		{
			this.lightingType = "Full";
		}
		this.SetLightingTypeText();
	}

	public void PressedDecreaseLightingType()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.lightingType == "Full")
		{
			this.lightingType = "None";
		}
		else if (this.lightingType == "Med")
		{
			this.lightingType = "Full";
		}
		else if (this.lightingType == "None")
		{
			this.lightingType = "Med";
		}
		this.SetLightingTypeText();
	}

	public void SetVSyncText()
	{
		Text component = this.settingsGraphicsContent.transform.Find("VSyncButton").transform.Find("Text2").GetComponent<Text>();
		int vSyncCount = QualitySettings.vSyncCount;
		if (vSyncCount != 0)
		{
			if (vSyncCount == 1)
			{
				component.text = this.gc.nameDB.GetName("On", "Interface");
				return;
			}
		}
		else
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
		}
	}

	public void PressedIncreaseVSync()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (QualitySettings.vSyncCount == 1)
		{
			QualitySettings.vSyncCount = 0;
			this.gc.sessionDataBig.vSyncEnabled = false;
		}
		else
		{
			QualitySettings.vSyncCount = 1;
			this.gc.sessionDataBig.vSyncEnabled = true;
		}
		this.SetVSyncText();
	}

	public void SetSoftwareCursorText()
	{
		Text component = this.settingsGraphicsContent.transform.Find("SoftwareCursorButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.softwareCursor)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("On", "Interface");
	}

	public void PressedIncreaseSoftwareCursor()
	{
		if (this.gc.usingUWP)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.softwareCursor)
		{
			this.gc.sessionDataBig.softwareCursor = false;
		}
		else
		{
			this.gc.sessionDataBig.softwareCursor = true;
		}
		this.SetSoftwareCursorText();
		this.gc.mouseCursorSet.SetupCursors();
	}

	public void SetMonitorNumText()
	{
		Text text = this.settingsGraphicsContent.transform.Find("MonitorNumButton").transform.Find("Text2").GetComponent<Text>();
		if (this.firstGraphicsSelect.activeSelf)
		{
			text = this.firstGraphicsSelect.transform.Find("MonitorNumButton").transform.Find("Text2").GetComponent<Text>();
		}
		text.text = (this.gc.sessionDataBig.monitorNum + 1).ToString() ?? "";
	}

	public void PressedIncreaseMonitorNum()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (Display.displays.Length > 1)
		{
			this.gc.sessionDataBig.monitorNum++;
			if (this.gc.sessionDataBig.monitorNum > Display.displays.Length - 1)
			{
				this.gc.sessionDataBig.monitorNum = 0;
			}
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings();
			PlayerPrefs.SetInt("UnitySelectMonitor", this.gc.sessionDataBig.monitorNum);
			Display display = Display.displays[this.gc.sessionDataBig.monitorNum];
			int systemWidth = display.systemWidth;
			int systemHeight = display.systemHeight;
			this.SetResolution(800, 600, FullScreenMode.ExclusiveFullScreen);
			base.StartCoroutine(this.SwitchMonitor(systemWidth, systemHeight));
		}
		this.SetMonitorNumText();
	}

	public void PressedDecreaseMonitorNum()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (Display.displays.Length > 1)
		{
			this.gc.sessionDataBig.monitorNum--;
			if (this.gc.sessionDataBig.monitorNum < 0)
			{
				this.gc.sessionDataBig.monitorNum = Display.displays.Length - 1;
			}
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings();
			PlayerPrefs.SetInt("UnitySelectMonitor", this.gc.sessionDataBig.monitorNum);
			Display display = Display.displays[this.gc.sessionDataBig.monitorNum];
			int systemWidth = display.systemWidth;
			int systemHeight = display.systemHeight;
			this.SetResolution(800, 600, FullScreenMode.ExclusiveFullScreen);
			base.StartCoroutine(this.SwitchMonitor(systemWidth, systemHeight));
		}
		this.SetMonitorNumText();
	}

	private IEnumerator SwitchMonitor(int resWidth, int resHeight)
	{
		yield return null;
		this.SetResolution(resWidth, resHeight, FullScreenMode.ExclusiveFullScreen);
		yield break;
	}

	public void SetChunkPackModeText()
	{
		Text component = this.chunkPackMenuContent.transform.Find("ChunkPackModeButton").transform.Find("Text2").GetComponent<Text>();
		if (this.customContentFromMultiplayer)
		{
			if (this.chunkPackModeMult)
			{
				component.text = this.gc.nameDB.GetName("On", "Interface");
				return;
			}
			component.text = this.gc.nameDB.GetName("Off", "Interface");
			return;
		}
		else
		{
			if (this.chunkPackMode)
			{
				component.text = this.gc.nameDB.GetName("On", "Interface");
				return;
			}
			component.text = this.gc.nameDB.GetName("Off", "Interface");
			return;
		}
	}

	public void PressedIncreaseChunkPackMode()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.customContentFromMultiplayer)
		{
			if (this.chunkPackModeMult)
			{
				this.chunkPackModeMult = false;
			}
			else
			{
				this.chunkPackModeMult = true;
			}
		}
		else if (this.chunkPackMode)
		{
			this.chunkPackMode = false;
		}
		else
		{
			this.chunkPackMode = true;
		}
		this.SetChunkPackModeText();
	}

	public void SetTrackpadModeText()
	{
		Text component = this.controlSetupContent.transform.Find("TrackpadModeButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.trackpadMode)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseTrackpadMode()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.trackpadMode)
		{
			this.gc.sessionDataBig.trackpadMode = false;
		}
		else
		{
			this.gc.sessionDataBig.trackpadMode = true;
		}
		this.SetTrackpadModeText();
	}

	public void SetCameraSpeedKeyboardText()
	{
		Text component = this.controlSetupContent.transform.Find("CameraSpeedKeyboardButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.3f)
		{
			component.text = this.gc.nameDB.GetName("Fast", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.1f)
		{
			component.text = this.gc.nameDB.GetName("Normal", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.025f)
		{
			component.text = this.gc.nameDB.GetName("Slow", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0f)
		{
			component.text = this.gc.nameDB.GetName("DontFollowTarget", "Interface");
		}
	}

	public void PressedIncreaseCameraSpeedKeyboard()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedKeyboard = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedKeyboard = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedKeyboard = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedKeyboard = 0.3f;
		}
		this.SetCameraSpeedKeyboardText();
	}

	public void PressedDecreaseCameraSpeedKeyboard()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedKeyboard = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedKeyboard = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedKeyboard = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedKeyboard == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedKeyboard = 0.3f;
		}
		this.SetCameraSpeedKeyboardText();
	}

	public void SetCameraSpeedG1Text()
	{
		Text component = this.controlSetupContent.transform.Find("CameraSpeedG1Button").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.cameraSpeedG1 == 0.3f)
		{
			component.text = this.gc.nameDB.GetName("Fast", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG1 == 0.1f)
		{
			component.text = this.gc.nameDB.GetName("Normal", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG1 == 0.025f)
		{
			component.text = this.gc.nameDB.GetName("Slow", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG1 == 0f)
		{
			component.text = this.gc.nameDB.GetName("DontFollowTarget", "Interface");
		}
	}

	public void PressedIncreaseCameraSpeedG1()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedG1 == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedG1 = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG1 == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedG1 = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG1 == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedG1 = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG1 == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedG1 = 0.3f;
		}
		this.SetCameraSpeedG1Text();
	}

	public void PressedDecreaseCameraSpeedG1()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedG1 == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedG1 = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG1 == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedG1 = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG1 == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedG1 = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG1 == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedG1 = 0.3f;
		}
		this.SetCameraSpeedG1Text();
	}

	public void SetCameraSpeedG2Text()
	{
		Text component = this.controlSetupContent.transform.Find("CameraSpeedG2Button").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.cameraSpeedG2 == 0.3f)
		{
			component.text = this.gc.nameDB.GetName("Fast", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG2 == 0.1f)
		{
			component.text = this.gc.nameDB.GetName("Normal", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG2 == 0.025f)
		{
			component.text = this.gc.nameDB.GetName("Slow", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG2 == 0f)
		{
			component.text = this.gc.nameDB.GetName("DontFollowTarget", "Interface");
		}
	}

	public void PressedIncreaseCameraSpeedG2()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedG2 == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedG2 = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG2 == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedG2 = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG2 == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedG2 = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG2 == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedG2 = 0.3f;
		}
		this.SetCameraSpeedG2Text();
	}

	public void PressedDecreaseCameraSpeedG2()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedG2 == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedG2 = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG2 == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedG2 = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG2 == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedG2 = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG2 == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedG2 = 0.3f;
		}
		this.SetCameraSpeedG2Text();
	}

	public void SetCameraSpeedG3Text()
	{
		Text component = this.controlSetupContent.transform.Find("CameraSpeedG3Button").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.cameraSpeedG3 == 0.3f)
		{
			component.text = this.gc.nameDB.GetName("Fast", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG3 == 0.1f)
		{
			component.text = this.gc.nameDB.GetName("Normal", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG3 == 0.025f)
		{
			component.text = this.gc.nameDB.GetName("Slow", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG3 == 0f)
		{
			component.text = this.gc.nameDB.GetName("DontFollowTarget", "Interface");
		}
	}

	public void PressedIncreaseCameraSpeedG3()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedG3 == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedG3 = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG3 == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedG3 = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG3 == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedG3 = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG3 == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedG3 = 0.3f;
		}
		this.SetCameraSpeedG3Text();
	}

	public void PressedDecreaseCameraSpeedG3()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedG3 == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedG3 = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG3 == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedG3 = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG3 == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedG3 = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG3 == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedG3 = 0.3f;
		}
		this.SetCameraSpeedG3Text();
	}

	public void SetCameraSpeedG4Text()
	{
		Text component = this.controlSetupContent.transform.Find("CameraSpeedG4Button").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.cameraSpeedG4 == 0.3f)
		{
			component.text = this.gc.nameDB.GetName("Fast", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG4 == 0.1f)
		{
			component.text = this.gc.nameDB.GetName("Normal", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG4 == 0.025f)
		{
			component.text = this.gc.nameDB.GetName("Slow", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.cameraSpeedG4 == 0f)
		{
			component.text = this.gc.nameDB.GetName("DontFollowTarget", "Interface");
		}
	}

	public void PressedIncreaseCameraSpeedG4()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedG4 == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedG4 = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG4 == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedG4 = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG4 == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedG4 = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG4 == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedG4 = 0.3f;
		}
		this.SetCameraSpeedG4Text();
	}

	public void PressedDecreaseCameraSpeedG4()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.cameraSpeedG4 == 0.3f)
		{
			this.gc.sessionDataBig.cameraSpeedG4 = 0.1f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG4 == 0.1f)
		{
			this.gc.sessionDataBig.cameraSpeedG4 = 0.025f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG4 == 0.025f)
		{
			this.gc.sessionDataBig.cameraSpeedG4 = 0f;
		}
		else if (this.gc.sessionDataBig.cameraSpeedG4 == 0f)
		{
			this.gc.sessionDataBig.cameraSpeedG4 = 0.3f;
		}
		this.SetCameraSpeedG4Text();
	}

	public void SetVibrationG1Text()
	{
		Text component = this.controlSetupContent.transform.Find("VibrationG1Button").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.vibrationG1 == 100)
		{
			component.text = this.gc.nameDB.GetName("High", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.vibrationG1 == 50)
		{
			component.text = this.gc.nameDB.GetName("Low", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.vibrationG1 == 0)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
		}
	}

	public void PressedIncreaseVibrationG1()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.vibrationG1 < 100)
		{
			this.gc.sessionDataBig.vibrationG1 += 50;
		}
		else
		{
			this.gc.sessionDataBig.vibrationG1 = 0;
		}
		this.SetVibrationG1Text();
	}

	public void PressedDecreaseVibrationG1()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.vibrationG1 > 0)
		{
			this.gc.sessionDataBig.vibrationG1 -= 50;
		}
		else
		{
			this.gc.sessionDataBig.vibrationG1 = 100;
		}
		this.SetVibrationG1Text();
	}

	public void SetVibrationG2Text()
	{
		Text component = this.controlSetupContent.transform.Find("VibrationG2Button").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.vibrationG2 == 100)
		{
			component.text = this.gc.nameDB.GetName("High", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.vibrationG2 == 50)
		{
			component.text = this.gc.nameDB.GetName("Low", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.vibrationG2 == 0)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
		}
	}

	public void PressedIncreaseVibrationG2()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.vibrationG2 < 100)
		{
			this.gc.sessionDataBig.vibrationG2 += 50;
		}
		else
		{
			this.gc.sessionDataBig.vibrationG2 = 0;
		}
		this.SetVibrationG2Text();
	}

	public void PressedDecreaseVibrationG2()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.vibrationG2 > 0)
		{
			this.gc.sessionDataBig.vibrationG2 -= 50;
		}
		else
		{
			this.gc.sessionDataBig.vibrationG2 = 100;
		}
		this.SetVibrationG2Text();
	}

	public void SetVibrationG3Text()
	{
		Text component = this.controlSetupContent.transform.Find("VibrationG3Button").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.vibrationG3 == 100)
		{
			component.text = this.gc.nameDB.GetName("High", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.vibrationG3 == 50)
		{
			component.text = this.gc.nameDB.GetName("Low", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.vibrationG3 == 0)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
		}
	}

	public void PressedIncreaseVibrationG3()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.vibrationG3 < 100)
		{
			this.gc.sessionDataBig.vibrationG3 += 50;
		}
		else
		{
			this.gc.sessionDataBig.vibrationG3 = 0;
		}
		this.SetVibrationG3Text();
	}

	public void PressedDecreaseVibrationG3()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.vibrationG3 > 0)
		{
			this.gc.sessionDataBig.vibrationG3 -= 50;
		}
		else
		{
			this.gc.sessionDataBig.vibrationG3 = 100;
		}
		this.SetVibrationG3Text();
	}

	public void SetVibrationG4Text()
	{
		Text component = this.controlSetupContent.transform.Find("VibrationG4Button").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.vibrationG4 == 100)
		{
			component.text = this.gc.nameDB.GetName("High", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.vibrationG4 == 50)
		{
			component.text = this.gc.nameDB.GetName("Low", "Interface");
			return;
		}
		if (this.gc.sessionDataBig.vibrationG4 == 0)
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
		}
	}

	public void PressedIncreaseVibrationG4()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.vibrationG4 < 100)
		{
			this.gc.sessionDataBig.vibrationG4 += 50;
		}
		else
		{
			this.gc.sessionDataBig.vibrationG4 = 0;
		}
		this.SetVibrationG4Text();
	}

	public void PressedDecreaseVibrationG4()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.vibrationG4 > 0)
		{
			this.gc.sessionDataBig.vibrationG4 -= 50;
		}
		else
		{
			this.gc.sessionDataBig.vibrationG4 = 100;
		}
		this.SetVibrationG4Text();
	}

	public void SetButtonImagesG1Text()
	{
		Text component = this.controlSetupContent.transform.Find("ButtonImagesG1Button").transform.Find("Text2").GetComponent<Text>();
		string buttonImagesG = this.gc.sessionDataBig.buttonImagesG1;
		if (buttonImagesG != null)
		{
			if (!(buttonImagesG == "Recommended"))
			{
				if (!(buttonImagesG == "Xbox"))
				{
					if (!(buttonImagesG == "Xbox360"))
					{
						if (!(buttonImagesG == "XboxOne"))
						{
							if (!(buttonImagesG == "PlayStation"))
							{
								if (buttonImagesG == "NintendoSwitch")
								{
									component.text = this.gc.nameDB.GetName("NintendoSwitch", "Interface");
								}
							}
							else
							{
								component.text = this.gc.nameDB.GetName("PlayStation", "Interface");
							}
						}
						else
						{
							component.text = this.gc.nameDB.GetName("XboxOne", "Interface");
						}
					}
					else
					{
						component.text = this.gc.nameDB.GetName("Xbox360", "Interface");
					}
				}
				else
				{
					component.text = this.gc.nameDB.GetName("Xbox", "Interface");
				}
			}
			else
			{
				component.text = this.gc.nameDB.GetName("Recommended", "Interface");
			}
		}
		this.buttonImagesG1Setting = this.gc.sessionDataBig.buttonImagesG1;
	}

	public void PressedIncreaseButtonImagesG1()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.buttonImagesG1 == "Recommended")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "Xbox360";
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "Xbox360")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "XboxOne";
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "XboxOne")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "PlayStation";
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "PlayStation")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "NintendoSwitch";
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "NintendoSwitch")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "Recommended";
		}
		else
		{
			this.gc.sessionDataBig.buttonImagesG1 = "Recommended";
		}
		this.SetButtonImagesG1Text();
	}

	public void PressedDecreaseButtonImagesG1()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.buttonImagesG1 == "Recommended")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "NintendoSwitch";
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "NintendoSwitch")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "PlayStation";
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "PlayStation")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "XboxOne";
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "XboxOne")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "Xbox360";
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "Xbox360")
		{
			this.gc.sessionDataBig.buttonImagesG1 = "Recommended";
		}
		else
		{
			this.gc.sessionDataBig.buttonImagesG1 = "Recommended";
		}
		this.SetButtonImagesG1Text();
	}

	public void SetButtonImagesG2Text()
	{
		Text component = this.controlSetupContent.transform.Find("ButtonImagesG2Button").transform.Find("Text2").GetComponent<Text>();
		string buttonImagesG = this.gc.sessionDataBig.buttonImagesG2;
		if (buttonImagesG != null)
		{
			if (!(buttonImagesG == "Recommended"))
			{
				if (!(buttonImagesG == "Xbox"))
				{
					if (!(buttonImagesG == "Xbox360"))
					{
						if (!(buttonImagesG == "XboxOne"))
						{
							if (!(buttonImagesG == "PlayStation"))
							{
								if (buttonImagesG == "NintendoSwitch")
								{
									component.text = this.gc.nameDB.GetName("NintendoSwitch", "Interface");
								}
							}
							else
							{
								component.text = this.gc.nameDB.GetName("PlayStation", "Interface");
							}
						}
						else
						{
							component.text = this.gc.nameDB.GetName("XboxOne", "Interface");
						}
					}
					else
					{
						component.text = this.gc.nameDB.GetName("Xbox360", "Interface");
					}
				}
				else
				{
					component.text = this.gc.nameDB.GetName("Xbox", "Interface");
				}
			}
			else
			{
				component.text = this.gc.nameDB.GetName("Recommended", "Interface");
			}
		}
		this.buttonImagesG2Setting = this.gc.sessionDataBig.buttonImagesG2;
	}

	public void PressedIncreaseButtonImagesG2()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.buttonImagesG2 == "Recommended")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "Xbox360";
		}
		else if (this.gc.sessionDataBig.buttonImagesG2 == "Xbox360")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "XboxOne";
		}
		else if (this.gc.sessionDataBig.buttonImagesG2 == "XboxOne")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "PlayStation";
		}
		else if (this.gc.sessionDataBig.buttonImagesG2 == "PlayStation")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "NintendoSwitch";
		}
		else if (this.gc.sessionDataBig.buttonImagesG2 == "NintendoSwitch")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "Recommended";
		}
		else
		{
			this.gc.sessionDataBig.buttonImagesG2 = "Recommended";
		}
		this.SetButtonImagesG2Text();
	}

	public void PressedDecreaseButtonImagesG2()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.buttonImagesG2 == "Recommended")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "NintendoSwitch";
		}
		else if (this.gc.sessionDataBig.buttonImagesG2 == "NintendoSwitch")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "PlayStation";
		}
		else if (this.gc.sessionDataBig.buttonImagesG2 == "PlayStation")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "XboxOne";
		}
		else if (this.gc.sessionDataBig.buttonImagesG2 == "XboxOne")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "Xbox360";
		}
		else if (this.gc.sessionDataBig.buttonImagesG2 == "Xbox360")
		{
			this.gc.sessionDataBig.buttonImagesG2 = "Recommended";
		}
		else
		{
			this.gc.sessionDataBig.buttonImagesG2 = "Recommended";
		}
		this.SetButtonImagesG2Text();
	}

	public void SetButtonImagesG3Text()
	{
		Text component = this.controlSetupContent.transform.Find("ButtonImagesG3Button").transform.Find("Text2").GetComponent<Text>();
		string buttonImagesG = this.gc.sessionDataBig.buttonImagesG3;
		if (buttonImagesG != null)
		{
			if (!(buttonImagesG == "Recommended"))
			{
				if (!(buttonImagesG == "Xbox"))
				{
					if (!(buttonImagesG == "Xbox360"))
					{
						if (!(buttonImagesG == "XboxOne"))
						{
							if (!(buttonImagesG == "PlayStation"))
							{
								if (buttonImagesG == "NintendoSwitch")
								{
									component.text = this.gc.nameDB.GetName("NintendoSwitch", "Interface");
								}
							}
							else
							{
								component.text = this.gc.nameDB.GetName("PlayStation", "Interface");
							}
						}
						else
						{
							component.text = this.gc.nameDB.GetName("XboxOne", "Interface");
						}
					}
					else
					{
						component.text = this.gc.nameDB.GetName("Xbox360", "Interface");
					}
				}
				else
				{
					component.text = this.gc.nameDB.GetName("Xbox", "Interface");
				}
			}
			else
			{
				component.text = this.gc.nameDB.GetName("Recommended", "Interface");
			}
		}
		this.buttonImagesG3Setting = this.gc.sessionDataBig.buttonImagesG3;
	}

	public void PressedIncreaseButtonImagesG3()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.buttonImagesG3 == "Recommended")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "Xbox360";
		}
		else if (this.gc.sessionDataBig.buttonImagesG3 == "Xbox360")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "XboxOne";
		}
		else if (this.gc.sessionDataBig.buttonImagesG3 == "XboxOne")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "PlayStation";
		}
		else if (this.gc.sessionDataBig.buttonImagesG3 == "PlayStation")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "NintendoSwitch";
		}
		else if (this.gc.sessionDataBig.buttonImagesG3 == "NintendoSwitch")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "Recommended";
		}
		else
		{
			this.gc.sessionDataBig.buttonImagesG3 = "Recommended";
		}
		this.SetButtonImagesG3Text();
	}

	public void PressedDecreaseButtonImagesG3()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.buttonImagesG3 == "Recommended")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "NintendoSwitch";
		}
		else if (this.gc.sessionDataBig.buttonImagesG3 == "NintendoSwitch")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "PlayStation";
		}
		else if (this.gc.sessionDataBig.buttonImagesG3 == "PlayStation")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "XboxOne";
		}
		else if (this.gc.sessionDataBig.buttonImagesG3 == "XboxOne")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "Xbox360";
		}
		else if (this.gc.sessionDataBig.buttonImagesG3 == "Xbox360")
		{
			this.gc.sessionDataBig.buttonImagesG3 = "Recommended";
		}
		else
		{
			this.gc.sessionDataBig.buttonImagesG3 = "Recommended";
		}
		this.SetButtonImagesG3Text();
	}

	public void SetButtonImagesG4Text()
	{
		Text component = this.controlSetupContent.transform.Find("ButtonImagesG4Button").transform.Find("Text2").GetComponent<Text>();
		string buttonImagesG = this.gc.sessionDataBig.buttonImagesG4;
		if (buttonImagesG != null)
		{
			if (!(buttonImagesG == "Recommended"))
			{
				if (!(buttonImagesG == "Xbox"))
				{
					if (!(buttonImagesG == "Xbox360"))
					{
						if (!(buttonImagesG == "XboxOne"))
						{
							if (!(buttonImagesG == "PlayStation"))
							{
								if (buttonImagesG == "NintendoSwitch")
								{
									component.text = this.gc.nameDB.GetName("NintendoSwitch", "Interface");
								}
							}
							else
							{
								component.text = this.gc.nameDB.GetName("PlayStation", "Interface");
							}
						}
						else
						{
							component.text = this.gc.nameDB.GetName("XboxOne", "Interface");
						}
					}
					else
					{
						component.text = this.gc.nameDB.GetName("Xbox360", "Interface");
					}
				}
				else
				{
					component.text = this.gc.nameDB.GetName("Xbox", "Interface");
				}
			}
			else
			{
				component.text = this.gc.nameDB.GetName("Recommended", "Interface");
			}
		}
		this.buttonImagesG4Setting = this.gc.sessionDataBig.buttonImagesG4;
	}

	public void PressedIncreaseButtonImagesG4()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.buttonImagesG4 == "Recommended")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "Xbox360";
		}
		else if (this.gc.sessionDataBig.buttonImagesG4 == "Xbox360")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "XboxOne";
		}
		else if (this.gc.sessionDataBig.buttonImagesG4 == "XboxOne")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "PlayStation";
		}
		else if (this.gc.sessionDataBig.buttonImagesG4 == "PlayStation")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "NintendoSwitch";
		}
		else if (this.gc.sessionDataBig.buttonImagesG4 == "NintendoSwitch")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "Recommended";
		}
		else
		{
			this.gc.sessionDataBig.buttonImagesG4 = "Recommended";
		}
		this.SetButtonImagesG4Text();
	}

	public void PressedDecreaseButtonImagesG4()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.buttonImagesG4 == "Recommended")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "NintendoSwitch";
		}
		else if (this.gc.sessionDataBig.buttonImagesG4 == "NintendoSwitch")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "PlayStation";
		}
		else if (this.gc.sessionDataBig.buttonImagesG4 == "PlayStation")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "XboxOne";
		}
		else if (this.gc.sessionDataBig.buttonImagesG4 == "XboxOne")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "Xbox360";
		}
		else if (this.gc.sessionDataBig.buttonImagesG4 == "Xbox360")
		{
			this.gc.sessionDataBig.buttonImagesG4 = "Recommended";
		}
		else
		{
			this.gc.sessionDataBig.buttonImagesG4 = "Recommended";
		}
		this.SetButtonImagesG4Text();
	}

	public void PressedChangeLanguage(string myLanguage)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.gc.ChangeLanguage(myLanguage);
		if (this.titleScreen)
		{
			this.gc.loadLevel.QuitToMainMenu("ChangedLanguage");
			return;
		}
		this.notificationType = "TakesEffectNextLevel";
		this.OpenNotification();
		this.gc.saveLoad.SaveSettings();
	}

	public void PressedIncreaseFanTranslationsOn()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		this.IncreaseFanTranslationsOn();
	}

	public void IncreaseFanTranslationsOn()
	{
		if (this.gc.sessionDataBig.fanTranslationsOn)
		{
			this.gc.sessionDataBig.fanTranslationsOn = false;
		}
		else
		{
			this.gc.sessionDataBig.fanTranslationsOn = true;
			this.gc.nameDB.GetTranslations();
		}
		base.StartCoroutine(this.IncreaseFanTranslationsOn2());
	}

	private IEnumerator IncreaseFanTranslationsOn2()
	{
		yield return null;
		this.gc.sessionDataBig.newLanguageNextLevel = true;
		this.SetFanTranslationsOnText();
		if (this.titleScreen)
		{
			this.gc.loadLevel.QuitToMainMenu("ChangedLanguage");
		}
		else
		{
			this.notificationType = "TakesEffectNextLevel";
			this.OpenNotification();
			this.gc.saveLoad.SaveSettings();
		}
		yield break;
	}

	public void SetFanTranslationsOnText()
	{
		base.StartCoroutine(this.SetFanTranslationsOnText2());
	}

	public IEnumerator SetFanTranslationsOnText2()
	{
		yield return null;
		Text component = this.settingsLanguagesContent.transform.Find("FanTranslationsOnButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.fanTranslationsOn)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
		}
		else
		{
			component.text = this.gc.nameDB.GetName("Off", "Interface");
		}
		this.SetupMenuText();
		base.BroadcastMessage("ChangeLanguage");
		yield break;
	}

	public void PressedFanTranslationsButton()
	{
		Application.OpenURL("http://steamcommunity.com/app/512900/discussions/");
	}

	public void StoppedModifyingTwitchField()
	{
		this.stoppedModifyingTwitchField = true;
	}

	public void PressedIncreaseTwitchOn()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.twitchOn)
		{
			this.gc.sessionDataBig.twitchOn = false;
		}
		else
		{
			this.gc.sessionDataBig.twitchOn = true;
		}
		this.SetTwitchOnText();
	}

	public void SetTwitchOnText()
	{
		Text component = this.settingsTwitchContent.transform.Find("TwitchOnButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.twitchOn)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedTwitchOAuthButton()
	{
		Application.OpenURL("http://twitchapps.com/tmi");
	}

	public void PressedIncreaseTwitchVoteDuration()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.twitchVoteDuration < 180)
		{
			this.gc.sessionDataBig.twitchVoteDuration += 10;
		}
		this.SetTwitchVoteDurationText();
	}

	public void PressedDecreaseTwitchVoteDuration()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.twitchVoteDuration > 10)
		{
			this.gc.sessionDataBig.twitchVoteDuration -= 10;
		}
		this.SetTwitchVoteDurationText();
	}

	public void SetTwitchVoteDurationText()
	{
		this.settingsTwitchContent.transform.Find("TwitchVoteDurationButton").transform.Find("Text2").GetComponent<Text>().text = this.gc.sessionDataBig.twitchVoteDuration.ToString() ?? "";
	}

	public void PressedIncreaseTwitchTraits()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.twitchTraits)
		{
			this.gc.sessionDataBig.twitchTraits = false;
		}
		else
		{
			this.gc.sessionDataBig.twitchTraits = true;
		}
		this.SetTwitchTraitsText();
	}

	public void SetTwitchTraitsText()
	{
		Text component = this.settingsTwitchContent.transform.Find("TwitchTraitsButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.twitchTraits)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseTwitchLevelFeelings()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.twitchLevelFeelings)
		{
			this.gc.sessionDataBig.twitchLevelFeelings = false;
		}
		else
		{
			this.gc.sessionDataBig.twitchLevelFeelings = true;
		}
		this.SetTwitchLevelFeelingsText();
	}

	public void SetTwitchLevelFeelingsText()
	{
		Text component = this.settingsTwitchContent.transform.Find("TwitchLevelFeelingsButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.twitchLevelFeelings)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void PressedIncreaseTwitchRewards()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.gc.sessionDataBig.twitchRewards)
		{
			this.gc.sessionDataBig.twitchRewards = false;
		}
		else
		{
			this.gc.sessionDataBig.twitchRewards = true;
		}
		this.SetTwitchRewardsText();
	}

	public void SetTwitchRewardsText()
	{
		Text component = this.settingsTwitchContent.transform.Find("TwitchRewardsButton").transform.Find("Text2").GetComponent<Text>();
		if (this.gc.sessionDataBig.twitchRewards)
		{
			component.text = this.gc.nameDB.GetName("On", "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName("Off", "Interface");
	}

	public void MousedOverInstructionText(string type)
	{
		if (this.gc.mainGUI.openedCharacterCreation)
		{
			if (this.gc.mainGUI.characterCreationScript.selectedSpace == "Attributes" && type != "MenuSelector")
			{
				this.gc.mainGUI.characterCreationScript.detailsTitleAttributes.text = this.gc.nameDB.GetName(type, "Interface");
				this.gc.mainGUI.characterCreationScript.detailsTextAttributes.text = this.gc.nameDB.GetName(type + "_D", "Interface");
				return;
			}
		}
		else if (this.instructionText)
		{
			if (type == "MinimapButton" && this.gc.consoleVersion)
			{
				this.instructionText.text = this.gc.nameDB.GetName("MinimapButtonConsole_Instr", "Interface");
			}
			else
			{
				this.instructionText.text = this.gc.nameDB.GetName(type + "_Instr", "Interface");
			}
			if (this.instructionText.text.Contains("E_"))
			{
				this.instructionText.text = "";
			}
		}
	}

	public void MousedOffInstructionText()
	{
		if (this.instructionText != null)
		{
			this.instructionText.text = "";
			if (this.instructionText && this.curSelected)
			{
				if (this.gc.playerAgent.controllerType != "Keyboard")
				{
					if (this.curSelected.name == "MinimapButton" && this.gc.consoleVersion)
					{
						this.instructionText.text = this.gc.nameDB.GetName("MinimapButtonConsole_Instr", "Interface");
					}
					else
					{
						this.instructionText.text = this.gc.nameDB.GetName(this.curSelected.name + "_Instr", "Interface");
					}
				}
				if (this.instructionText.text.Contains("E_"))
				{
					this.instructionText.text = "";
				}
			}
		}
	}

	public void PressedChangeKey(string keyName)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if ((keyName == "Attack" || keyName == "UseHealth") && this.gc.sessionDataBig.player1Controller == "Gamepad")
		{
			this.notificationType = "CantChangeControlsSpecific";
			this.OpenNotification();
			return;
		}
		int num = this.playerNum;
		this.changingKey = true;
		this.screenBlocker.SetActive(true);
		if (this.playerNum == 1 && this.player1Controller == "Keyboard")
		{
			this.screenBlocker.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("ChangeKey", "Interface");
			return;
		}
		if (this.playerNum == 2 && this.player1Controller == "Keyboard")
		{
			this.screenBlocker.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("ChangeButton1", "Interface");
			return;
		}
		if (this.playerNum == 1)
		{
			this.screenBlocker.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("ChangeButton1", "Interface");
			return;
		}
		if (this.playerNum == 2)
		{
			this.screenBlocker.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("ChangeButton2", "Interface");
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public string FixText(string myText)
	{
		if (myText != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myText);
			if (num <= 1966458442U)
			{
				if (num <= 873720002U)
				{
					if (num <= 233757719U)
					{
						if (num <= 30068993U)
						{
							if (num != 13291374U)
							{
								if (num == 30068993U)
								{
									if (myText == "Joystick1Button9")
									{
										myText = "Right Stick";
									}
								}
							}
							else if (myText == "Joystick1Button8")
							{
								myText = "Left Stick";
							}
						}
						else if (num != 89819852U)
						{
							if (num != 200202481U)
							{
								if (num == 233757719U)
								{
									if (myText == "Joy2 Axis 6-")
									{
										myText = "D-Pad Left";
									}
								}
							}
							else if (myText == "Joy2 Axis 6+")
							{
								myText = "D-Pad Right";
							}
						}
						else if (myText == "Joy2 Axis 10+")
						{
							myText = "RT";
						}
					}
					else if (num <= 809700120U)
					{
						if (num != 721726075U)
						{
							if (num != 737233384U)
							{
								if (num == 809700120U)
								{
									if (myText == "Left Shoulder")
									{
										myText = "LB";
									}
								}
							}
							else if (myText == "Joy2 Axis 7+")
							{
								myText = "D-Pad Up";
							}
						}
						else if (myText == "Right Shoulder")
						{
							myText = "RB";
						}
					}
					else if (num != 837899098U)
					{
						if (num != 865830204U)
						{
							if (num == 873720002U)
							{
								if (myText == "Joy2 Axis 9+")
								{
									myText = "LT";
								}
							}
						}
						else if (myText == "Mouse0")
						{
							myText = "Left Mouse";
						}
					}
					else if (myText == "Joy2 Axis 7-")
					{
						myText = "D-Pad Down";
					}
				}
				else if (num <= 1798682252U)
				{
					if (num <= 1748349395U)
					{
						if (num != 882607823U)
						{
							if (num != 1731571776U)
							{
								if (num == 1748349395U)
								{
									if (myText == "Joystick2Button6")
									{
										myText = "Back";
									}
								}
							}
							else if (myText == "Joystick2Button7")
							{
								myText = "Start";
							}
						}
						else if (myText == "Mouse1")
						{
							myText = "Right Mouse";
						}
					}
					else if (num != 1765127014U)
					{
						if (num != 1781904633U)
						{
							if (num == 1798682252U)
							{
								if (myText == "Joystick2Button3")
								{
									myText = "Y";
								}
							}
						}
						else if (myText == "Joystick2Button4")
						{
							myText = "LB";
						}
					}
					else if (myText == "Joystick2Button5")
					{
						myText = "RB";
					}
				}
				else if (num <= 1849015109U)
				{
					if (num != 1815459871U)
					{
						if (num != 1832237490U)
						{
							if (num == 1849015109U)
							{
								if (myText == "Joystick2Button0")
								{
									myText = "A";
								}
							}
						}
						else if (myText == "Joystick2Button1")
						{
							myText = "B";
						}
					}
					else if (myText == "Joystick2Button2")
					{
						myText = "X";
					}
				}
				else if (num != 1854466456U)
				{
					if (num != 1955132170U)
					{
						if (num == 1966458442U)
						{
							if (myText == "Joystick2Button9")
							{
								myText = "Right Stick";
							}
						}
					}
					else if (myText == "Joy1 Axis 6-")
					{
						myText = "D-Pad Left";
					}
				}
				else if (myText == "Joy1 Axis 6+")
				{
					myText = "D-Pad Right";
				}
			}
			else if (num <= 2802596148U)
			{
				if (num <= 2634819958U)
				{
					if (num <= 2391203169U)
					{
						if (num != 1983236061U)
						{
							if (num == 2391203169U)
							{
								if (myText == "Joy1 Axis 7+")
								{
									myText = "D-Pad Up";
								}
							}
						}
						else if (myText == "Joystick2Button8")
						{
							myText = "Left Stick";
						}
					}
					else if (num != 2393468835U)
					{
						if (num != 2424758407U)
						{
							if (num == 2634819958U)
							{
								if (myText == "Alpha9")
								{
									myText = "9";
								}
							}
						}
						else if (myText == "Joy1 Axis 7-")
						{
							myText = "D-Pad Down";
						}
					}
					else if (myText == "Joy1 Axis 9+")
					{
						myText = "LT";
					}
				}
				else if (num <= 2752263291U)
				{
					if (num != 2651597577U)
					{
						if (num != 2735485672U)
						{
							if (num == 2752263291U)
							{
								if (myText == "Alpha2")
								{
									myText = "2";
								}
							}
						}
						else if (myText == "Alpha3")
						{
							myText = "3";
						}
					}
					else if (myText == "Alpha8")
					{
						myText = "8";
					}
				}
				else if (num != 2769040910U)
				{
					if (num != 2785818529U)
					{
						if (num == 2802596148U)
						{
							if (myText == "Alpha7")
							{
								myText = "7";
							}
						}
					}
					else if (myText == "Alpha0")
					{
						myText = "0";
					}
				}
				else if (myText == "Alpha1")
				{
					myText = "1";
				}
			}
			else if (num <= 4157260099U)
			{
				if (num <= 2852929005U)
				{
					if (num != 2819373767U)
					{
						if (num != 2836151386U)
						{
							if (num == 2852929005U)
							{
								if (myText == "Alpha4")
								{
									myText = "4";
								}
							}
						}
						else if (myText == "Alpha5")
						{
							myText = "5";
						}
					}
					else if (myText == "Alpha6")
					{
						myText = "6";
					}
				}
				else if (num != 3720540199U)
				{
					if (num != 4140482480U)
					{
						if (num == 4157260099U)
						{
							if (myText == "Joystick1Button3")
							{
								myText = "Y";
							}
						}
					}
					else if (myText == "Joystick1Button2")
					{
						myText = "X";
					}
				}
				else if (myText == "Joy1 Axis 10+")
				{
					myText = "RT";
				}
			}
			else if (num <= 4207592956U)
			{
				if (num != 4174037718U)
				{
					if (num != 4190815337U)
					{
						if (num == 4207592956U)
						{
							if (myText == "Joystick1Button6")
							{
								myText = "Back";
							}
						}
					}
					else if (myText == "Joystick1Button1")
					{
						myText = "B";
					}
				}
				else if (myText == "Joystick1Button0")
				{
					myText = "A";
				}
			}
			else if (num != 4224370575U)
			{
				if (num != 4241148194U)
				{
					if (num == 4257925813U)
					{
						if (myText == "Joystick1Button5")
						{
							myText = "RB";
						}
					}
				}
				else if (myText == "Joystick1Button4")
				{
					myText = "LB";
				}
			}
			else if (myText == "Joystick1Button7")
			{
				myText = "Start";
			}
		}
		return myText;
	}

	public Sprite GetButtonSprite(string myText)
	{
		this.gc = GameController.gameController;
		if (myText != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myText);
			if (num <= 1952455559U)
			{
				if (num <= 975611470U)
				{
					if (num <= 212546706U)
					{
						if (num <= 92962743U)
						{
							if (num <= 13291374U)
							{
								if (num != 12978010U)
								{
									if (num == 13291374U)
									{
										if (myText == "Joystick1Button8")
										{
											return this.gc.playerControl.buttonAnalogL;
										}
									}
								}
								else if (myText == "Menu")
								{
									return this.gc.playerControl.buttonStart;
								}
							}
							else if (num != 30068993U)
							{
								if (num != 89819852U)
								{
									if (num == 92962743U)
									{
										if (myText == "touch pad button")
										{
											return this.gc.playerControl.buttonBack;
										}
									}
								}
								else if (myText == "Joy2 Axis 10+")
								{
									return this.gc.playerControl.buttonRT;
								}
							}
							else if (myText == "Joystick1Button9")
							{
								return this.gc.playerControl.buttonAnalogR;
							}
						}
						else if (num <= 182978943U)
						{
							if (num != 157827993U)
							{
								if (num == 182978943U)
								{
									if (myText == "Start")
									{
										return this.gc.playerControl.buttonStart;
									}
								}
							}
							else if (myText == "start button")
							{
								return this.gc.playerControl.buttonStart;
							}
						}
						else if (num != 187429308U)
						{
							if (num != 200202481U)
							{
								if (num == 212546706U)
								{
									if (myText == "L1 button")
									{
										return this.gc.playerControl.buttonLB;
									}
								}
							}
							else if (myText == "Joy2 Axis 6+")
							{
								return this.gc.playerControl.buttonDPad;
							}
						}
						else if (myText == "view button")
						{
							return this.gc.playerControl.buttonBack;
						}
					}
					else if (num <= 721726075U)
					{
						if (num <= 541598376U)
						{
							if (num != 233757719U)
							{
								if (num == 541598376U)
								{
									if (myText == "Right Trigger +")
									{
										return this.gc.playerControl.buttonRT;
									}
								}
							}
							else if (myText == "Joy2 Axis 6-")
							{
								return this.gc.playerControl.buttonDPad;
							}
						}
						else if (num != 555218067U)
						{
							if (num != 606090953U)
							{
								if (num == 721726075U)
								{
									if (myText == "Right Shoulder")
									{
										return this.gc.playerControl.buttonRB;
									}
								}
							}
							else if (myText == "Minus button")
							{
								return this.gc.playerControl.buttonBack;
							}
						}
						else if (myText == "ZL")
						{
							return this.gc.playerControl.buttonLT;
						}
					}
					else if (num <= 809700120U)
					{
						if (num != 730684821U)
						{
							if (num != 737233384U)
							{
								if (num == 809700120U)
								{
									if (myText == "Left Shoulder")
									{
										return this.gc.playerControl.buttonLB;
									}
								}
							}
							else if (myText == "Joy2 Axis 7+")
							{
								return this.gc.playerControl.buttonDPad;
							}
						}
						else if (myText == "Plus")
						{
							return this.gc.playerControl.buttonStart;
						}
					}
					else if (num != 837899098U)
					{
						if (num != 873720002U)
						{
							if (num == 975611470U)
							{
								if (myText == "menu button")
								{
									return this.gc.playerControl.buttonStart;
								}
							}
						}
						else if (myText == "Joy2 Axis 9+")
						{
							return this.gc.playerControl.buttonLT;
						}
					}
					else if (myText == "Joy2 Axis 7-")
					{
						return this.gc.playerControl.buttonDPad;
					}
				}
				else if (num <= 1707603225U)
				{
					if (num <= 1395240954U)
					{
						if (num <= 1058546637U)
						{
							if (num != 1040376710U)
							{
								if (num == 1058546637U)
								{
									if (myText == "ZR")
									{
										return this.gc.playerControl.buttonRT;
									}
								}
							}
							else if (myText == "Back button")
							{
								return this.gc.playerControl.buttonBack;
							}
						}
						else if (num != 1187421356U)
						{
							if (num != 1318709614U)
							{
								if (num == 1395240954U)
								{
									if (myText == "square button")
									{
										return this.gc.playerControl.buttonX;
									}
								}
							}
							else if (myText == "Menu button")
							{
								return this.gc.playerControl.buttonStart;
							}
						}
						else if (myText == "Left Trigger")
						{
							return this.gc.playerControl.buttonLT;
						}
					}
					else if (num <= 1649127391U)
					{
						if (num != 1538531746U)
						{
							if (num != 1582017048U)
							{
								if (num == 1649127391U)
								{
									if (myText == "plus button")
									{
										return this.gc.playerControl.buttonStart;
									}
								}
							}
							else if (myText == "View")
							{
								return this.gc.playerControl.buttonBack;
							}
						}
						else if (myText == "back")
						{
							return this.gc.playerControl.buttonBack;
						}
					}
					else if (num != 1690825606U)
					{
						if (num != 1697318111U)
						{
							if (num == 1707603225U)
							{
								if (myText == "Right Stick X")
								{
									return this.gc.playerControl.buttonLT;
								}
							}
						}
						else if (myText == "start")
						{
							return this.gc.playerControl.buttonStart;
						}
					}
					else if (myText == "Right Stick Y")
					{
						return this.gc.playerControl.buttonRT;
					}
				}
				else if (num <= 1798682252U)
				{
					if (num <= 1748349395U)
					{
						if (num != 1731571776U)
						{
							if (num == 1748349395U)
							{
								if (myText == "Joystick2Button6")
								{
									return this.gc.playerControl.buttonBack;
								}
							}
						}
						else if (myText == "Joystick2Button7")
						{
							return this.gc.playerControl.buttonStart;
						}
					}
					else if (num != 1765127014U)
					{
						if (num != 1781904633U)
						{
							if (num == 1798682252U)
							{
								if (myText == "Joystick2Button3")
								{
									return this.gc.playerControl.buttonY;
								}
							}
						}
						else if (myText == "Joystick2Button4")
						{
							return this.gc.playerControl.buttonLB;
						}
					}
					else if (myText == "Joystick2Button5")
					{
						return this.gc.playerControl.buttonRB;
					}
				}
				else if (num <= 1849015109U)
				{
					if (num != 1815459871U)
					{
						if (num != 1832237490U)
						{
							if (num == 1849015109U)
							{
								if (myText == "Joystick2Button0")
								{
									return this.gc.playerControl.buttonA;
								}
							}
						}
						else if (myText == "Joystick2Button1")
						{
							return this.gc.playerControl.buttonB;
						}
					}
					else if (myText == "Joystick2Button2")
					{
						return this.gc.playerControl.buttonX;
					}
				}
				else if (num != 1854466456U)
				{
					if (num != 1895938415U)
					{
						if (num == 1952455559U)
						{
							if (myText == "ZR button")
							{
								return this.gc.playerControl.buttonRT;
							}
						}
					}
					else if (myText == "triangle button")
					{
						return this.gc.playerControl.buttonY;
					}
				}
				else if (myText == "Joy1 Axis 6+")
				{
					return this.gc.playerControl.buttonDPad;
				}
			}
			else if (num <= 3358936469U)
			{
				if (num <= 2424758407U)
				{
					if (num <= 2129980089U)
					{
						if (num <= 1966458442U)
						{
							if (num != 1955132170U)
							{
								if (num == 1966458442U)
								{
									if (myText == "Joystick2Button9")
									{
										return this.gc.playerControl.buttonAnalogR;
									}
								}
							}
							else if (myText == "Joy1 Axis 6-")
							{
								return this.gc.playerControl.buttonDPad;
							}
						}
						else if (num != 1983236061U)
						{
							if (num != 2066131493U)
							{
								if (num == 2129980089U)
								{
									if (myText == "Start button")
									{
										return this.gc.playerControl.buttonStart;
									}
								}
							}
							else if (myText == "L button")
							{
								return this.gc.playerControl.buttonLB;
							}
						}
						else if (myText == "Joystick2Button8")
						{
							return this.gc.playerControl.buttonAnalogL;
						}
					}
					else if (num <= 2265245141U)
					{
						if (num != 2222795484U)
						{
							if (num == 2265245141U)
							{
								if (myText == "cross button")
								{
									return this.gc.playerControl.buttonA;
								}
							}
						}
						else if (myText == "View button")
						{
							return this.gc.playerControl.buttonBack;
						}
					}
					else if (num != 2391203169U)
					{
						if (num != 2393468835U)
						{
							if (num == 2424758407U)
							{
								if (myText == "Joy1 Axis 7-")
								{
									return this.gc.playerControl.buttonDPad;
								}
							}
						}
						else if (myText == "Joy1 Axis 9+")
						{
							return this.gc.playerControl.buttonLT;
						}
					}
					else if (myText == "Joy1 Axis 7+")
					{
						return this.gc.playerControl.buttonDPad;
					}
				}
				else if (num <= 2670716128U)
				{
					if (num <= 2581912890U)
					{
						if (num != 2463952051U)
						{
							if (num == 2581912890U)
							{
								if (myText == "menu")
								{
									return this.gc.playerControl.buttonStart;
								}
							}
						}
						else if (myText == "circle button")
						{
							return this.gc.playerControl.buttonB;
						}
					}
					else if (num != 2586365021U)
					{
						if (num != 2663315615U)
						{
							if (num == 2670716128U)
							{
								if (myText == "R1 button")
								{
									return this.gc.playerControl.buttonRB;
								}
							}
						}
						else if (myText == "R button")
						{
							return this.gc.playerControl.buttonRB;
						}
					}
					else if (myText == "Left Trigger +")
					{
						return this.gc.playerControl.buttonLT;
					}
				}
				else if (num <= 3289118412U)
				{
					if (num != 2862628385U)
					{
						if (num != 3264564162U)
						{
							if (num == 3289118412U)
							{
								if (myText == "A")
								{
									return this.gc.playerControl.buttonA;
								}
							}
						}
						else if (myText == "Back")
						{
							return this.gc.playerControl.buttonBack;
						}
					}
					else if (myText == "Right Trigger")
					{
						return this.gc.playerControl.buttonRT;
					}
				}
				else if (num != 3299722869U)
				{
					if (num != 3339451269U)
					{
						if (num == 3358936469U)
						{
							if (myText == "L2 button")
							{
								return this.gc.playerControl.buttonLT;
							}
						}
					}
					else if (myText == "B")
					{
						return this.gc.playerControl.buttonB;
					}
				}
				else if (myText == "plus")
				{
					return this.gc.playerControl.buttonStart;
				}
			}
			else if (num <= 4157260099U)
			{
				if (num <= 3691781268U)
				{
					if (num <= 3388260431U)
					{
						if (num != 3373006507U)
						{
							if (num == 3388260431U)
							{
								if (myText == "Minus")
								{
									return this.gc.playerControl.buttonBack;
								}
							}
						}
						else if (myText == "L")
						{
							return this.gc.playerControl.buttonLB;
						}
					}
					else if (num != 3607893173U)
					{
						if (num != 3685020920U)
						{
							if (num == 3691781268U)
							{
								if (myText == "Y")
								{
									return this.gc.playerControl.buttonY;
								}
							}
						}
						else if (myText == "view")
						{
							return this.gc.playerControl.buttonBack;
						}
					}
					else if (myText == "R")
					{
						return this.gc.playerControl.buttonRB;
					}
				}
				else if (num <= 3720540199U)
				{
					if (num != 3705287951U)
					{
						if (num != 3708558887U)
						{
							if (num == 3720540199U)
							{
								if (myText == "Joy1 Axis 10+")
								{
									return this.gc.playerControl.buttonRT;
								}
							}
						}
						else if (myText == "X")
						{
							return this.gc.playerControl.buttonX;
						}
					}
					else if (myText == "options button")
					{
						return this.gc.playerControl.buttonStart;
					}
				}
				else if (num != 4116737373U)
				{
					if (num != 4140482480U)
					{
						if (num == 4157260099U)
						{
							if (myText == "Joystick1Button3")
							{
								return this.gc.playerControl.buttonY;
							}
						}
					}
					else if (myText == "Joystick1Button2")
					{
						return this.gc.playerControl.buttonX;
					}
				}
				else if (myText == "ZL button")
				{
					return this.gc.playerControl.buttonLT;
				}
			}
			else if (num <= 4203760486U)
			{
				if (num <= 4174037718U)
				{
					if (num != 4160372143U)
					{
						if (num == 4174037718U)
						{
							if (myText == "Joystick1Button0")
							{
								return this.gc.playerControl.buttonA;
							}
						}
					}
					else if (myText == "minus")
					{
						return this.gc.playerControl.buttonBack;
					}
				}
				else if (num != 4176984431U)
				{
					if (num != 4190815337U)
					{
						if (num == 4203760486U)
						{
							if (myText == "back button")
							{
								return this.gc.playerControl.buttonBack;
							}
						}
					}
					else if (myText == "Joystick1Button1")
					{
						return this.gc.playerControl.buttonB;
					}
				}
				else if (myText == "R2 button")
				{
					return this.gc.playerControl.buttonRT;
				}
			}
			else if (num <= 4241148194U)
			{
				if (num != 4207592956U)
				{
					if (num != 4224370575U)
					{
						if (num == 4241148194U)
						{
							if (myText == "Joystick1Button4")
							{
								return this.gc.playerControl.buttonLB;
							}
						}
					}
					else if (myText == "Joystick1Button7")
					{
						return this.gc.playerControl.buttonStart;
					}
				}
				else if (myText == "Joystick1Button6")
				{
					return this.gc.playerControl.buttonBack;
				}
			}
			else if (num != 4257925813U)
			{
				if (num != 4274641961U)
				{
					if (num == 4275368959U)
					{
						if (myText == "Plus button")
						{
							return this.gc.playerControl.buttonStart;
						}
					}
				}
				else if (myText == "minus button")
				{
					return this.gc.playerControl.buttonBack;
				}
			}
			else if (myText == "Joystick1Button5")
			{
				return this.gc.playerControl.buttonRB;
			}
		}
		return this.gc.playerControl.buttonClear;
	}

	public void SetControlText()
	{
		foreach (InputAction inputAction in ReInput.mapping.ActionsInCategory(0))
		{
			Debug.Log(string.Concat(new string[] { inputAction.positiveDescriptiveName, " - ", inputAction.negativeDescriptiveName, " - ", inputAction.name }));
		}
		Transform transform = this.controlSetup.transform.Find("KeyboardControls").transform;
		Transform transform2 = this.controlSetup.transform.Find("GamepadControls").transform;
		if (this.playerNum == 1)
		{
			if (this.gc.sessionDataBig.player1Controller == "Keyboard")
			{
				transform.gameObject.SetActive(true);
				transform2.gameObject.SetActive(false);
			}
			else
			{
				transform.gameObject.SetActive(false);
				transform2.gameObject.SetActive(true);
			}
		}
		else
		{
			transform.gameObject.SetActive(false);
			transform2.gameObject.SetActive(true);
		}
		if (transform.gameObject.activeSelf)
		{
			ControllerMap firstMapInCategory = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Keyboard, 0, "Keyboard");
			List<string> list = new List<string>();
			foreach (ActionElementMap actionElementMap in firstMapInCategory.AllMaps)
			{
				list.Add(actionElementMap.elementIdentifierName);
			}
			transform.Find("KeyUp").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[3]);
			transform.Find("KeyDown").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[2]);
			transform.Find("KeyLeft").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[0]);
			transform.Find("KeyRight").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[1]);
			transform.Find("KeyInteract").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[10]);
			transform.Find("KeyUseHealth").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[9]);
			transform.Find("KeyInventory").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[11]);
			transform.Find("KeyQuests").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[12]);
			transform.Find("KeyStats").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[13]);
			transform.Find("KeyItem1").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[4]);
			transform.Find("KeyItem2").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[5]);
			transform.Find("KeyItem3").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[6]);
			transform.Find("KeyItem4").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[7]);
			transform.Find("KeyItem5").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[8]);
			ControllerMap firstMapInCategory2 = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Mouse, 0, 0);
			list.Clear();
			foreach (ActionElementMap actionElementMap2 in firstMapInCategory2.AllMaps)
			{
				list.Add(actionElementMap2.elementIdentifierName);
			}
			transform.Find("KeyAttack").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[0]);
			transform.Find("KeyCancel").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[1]);
			transform.Find("KeySelectPrev").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[2]);
			transform.Find("KeySelectNext").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list[3]);
		}
		else if (this.playerNum == 1)
		{
			ControllerMap firstMapInCategory3 = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, 0, 0);
			List<string> list2 = new List<string>();
			foreach (ActionElementMap actionElementMap3 in firstMapInCategory3.AllMaps)
			{
				list2.Add(actionElementMap3.elementIdentifierName);
			}
			transform2.Find("KeyAttack").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[18]);
			transform2.Find("KeyCancel").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[7]);
			transform2.Find("KeyInteract").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[6]);
			transform2.Find("KeyUseHealth").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[17]);
			transform2.Find("KeyInventory").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[8]);
			transform2.Find("KeyQuests").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[9]);
			transform2.Find("KeyStats").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[10]);
			transform2.Find("KeySelectUp").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[0]);
			transform2.Find("KeySelectDown").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[1]);
			transform2.Find("KeySelectLeft").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[2]);
			transform2.Find("KeySelectRight").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[3]);
			transform2.Find("KeyMenuJ").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[11]);
			transform2.Find("KeySelectPrev").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[4]);
			transform2.Find("KeySelectNext").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list2[5]);
		}
		else
		{
			ControllerMap firstMapInCategory4 = this.gc.playerControl.rewiredPlayer[1].controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, 1, 0);
			List<string> list3 = new List<string>();
			foreach (ActionElementMap actionElementMap4 in firstMapInCategory4.AllMaps)
			{
				list3.Add(actionElementMap4.elementIdentifierName);
			}
			transform2.Find("KeyAttack").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[18]);
			transform2.Find("KeyCancel").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[7]);
			transform2.Find("KeyInteract").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[6]);
			transform2.Find("KeyUseHealth").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[17]);
			transform2.Find("KeyInventory").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[8]);
			transform2.Find("KeyQuests").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[9]);
			transform2.Find("KeyStats").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[10]);
			transform2.Find("KeySelectUp").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[0]);
			transform2.Find("KeySelectDown").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[1]);
			transform2.Find("KeySelectLeft").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[2]);
			transform2.Find("KeySelectRight").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[3]);
			transform2.Find("KeyMenuJ").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[11]);
			transform2.Find("KeySelectPrev").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[4]);
			transform2.Find("KeySelectNext").transform.Find("Text2").GetComponent<Text>().text = this.FixText(list3[5]);
		}
		this.changingKey = false;
		this.screenBlocker.SetActive(false);
		this.MousedOffInstructionText();
	}

	public void PressedResetControls()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.yesNoType = "ResetControlsWarning";
		this.OpenYesNoScreen();
	}

	public void ResetControls()
	{
		if (this.gc.sessionDataBig.player1Controller == "Keyboard")
		{
			this.player1Controller = "Keyboard";
			this.gc.sessionDataBig.player1Controller = "Keyboard";
			this.gc.playerControl.ChangeKeys(1, "Keyboard", true);
			this.gc.sessionDataBig.player2Gamepad = this.gc.playerControl.TransferToMyScheme(this.gc.playerControl.xbox1);
			this.gc.playerControl.ChangeKeys(2, "Xbox", true);
		}
		else
		{
			this.player1Controller = "Gamepad";
			this.gc.sessionDataBig.player2Gamepad = this.gc.playerControl.TransferToMyScheme(this.gc.playerControl.xbox1);
			this.gc.sessionDataBig.player1Controller = "Gamepad";
			this.gc.playerControl.ChangeKeys(1, "Xbox", true);
			this.gc.sessionDataBig.player2Gamepad = this.gc.playerControl.TransferToMyScheme(this.gc.playerControl.xbox2);
			this.gc.playerControl.ChangeKeys(2, "Xbox", true);
		}
		this.SetControlText();
	}

	public void SetPlayerNumText()
	{
		this.controlSetup.transform.Find("PlayerNumButton").transform.Find("Text2").GetComponent<Text>().text = this.playerNum.ToString() ?? "";
		GameObject gameObject = this.controlSetup.transform.Find("ControllerTypeButton").transform.Find("Button").gameObject;
		GameObject gameObject2 = this.controlSetup.transform.Find("ControllerTypeButton").transform.Find("Button2").gameObject;
		if (this.playerNum == 1)
		{
			gameObject.SetActive(true);
			gameObject2.SetActive(true);
			return;
		}
		gameObject.SetActive(false);
		gameObject2.SetActive(false);
	}

	public void PressedIncreasePlayerNum()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (this.playerNum == 1)
		{
			this.playerNum = 2;
		}
		else
		{
			this.playerNum = 1;
		}
		this.SetPlayerNumText();
		this.SetControllerTypeText();
		this.SetControlText();
	}

	public void SetControllerTypeText()
	{
		Text component = this.controlSetupContent.transform.Find("ControllerTypeButton").transform.Find("Text2").GetComponent<Text>();
		if (this.playerNum == 1)
		{
			component.text = this.gc.nameDB.GetName(this.gc.sessionDataBig.player1Controller, "Interface");
			return;
		}
		component.text = this.gc.nameDB.GetName(this.gc.sessionDataBig.player2Controller, "Interface");
	}

	public void PressedIncreaseControllerType()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		this.IncreaseControllerType();
	}

	public void IncreaseControllerType()
	{
		Debug.Log("INCREASE");
		if ((!this.gc.sessionDataBig.startedGame && !this.gc.levelEditing) || this.justChangedControllerType)
		{
			if (this.playerNum == 1)
			{
				if (this.gc.sessionDataBig.player1Controller == "Keyboard")
				{
					this.player1Controller = "Gamepad";
					this.player2Controller = "Gamepad";
					this.gc.sessionDataBig.player1Controller = "Gamepad";
					this.gc.sessionDataBig.player2Controller = "Gamepad";
					this.gc.sessionDataBig.player1Gamepad = this.gc.playerControl.TransferToMyScheme(this.gc.playerControl.xbox1);
					this.gc.playerControl.ChangeKeys(1, "Xbox", false);
					this.gc.sessionDataBig.player2Gamepad = this.gc.playerControl.TransferToMyScheme(this.gc.playerControl.xbox2);
					this.gc.playerControl.ChangeKeys(2, "Xbox", false);
				}
				else
				{
					this.player1Controller = "Keyboard";
					this.player2Controller = "Gamepad";
					this.gc.sessionDataBig.player1Controller = "Keyboard";
					this.gc.sessionDataBig.player2Controller = "Gamepad";
					this.gc.sessionDataBig.player1Keyboard = this.gc.playerControl.TransferToMyScheme(this.gc.playerControl.keyboard);
					this.gc.sessionDataBig.player1Gamepad = this.gc.playerControl.TransferToMyScheme(this.gc.playerControl.xbox1);
					this.gc.playerControl.ChangeKeys(1, "Keyboard", false);
					this.gc.playerControl.ChangeKeys(2, "Xbox", false);
				}
			}
			foreach (object obj in this.controlSetup.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
			if (this.player1Controller == "Keyboard")
			{
				if (this.gc.sessionDataBig.finishedTutorial)
				{
					this.gc.sessionDataBig.joystickAssignments[4] = this.gc.sessionDataBig.joystickAssignments[3];
					this.gc.sessionDataBig.joystickAssignments[3] = this.gc.sessionDataBig.joystickAssignments[2];
					this.gc.sessionDataBig.joystickAssignments[2] = this.gc.sessionDataBig.joystickAssignments[1];
					this.gc.sessionDataBig.joystickAssignments[1] = this.gc.sessionDataBig.joystickAssignments[0];
					this.gc.sessionDataBig.joystickAssignments[0] = 0;
				}
			}
			else
			{
				this.gc.sessionDataBig.joystickAssignments[0] = this.gc.sessionDataBig.joystickAssignments[1];
				this.gc.sessionDataBig.joystickAssignments[1] = this.gc.sessionDataBig.joystickAssignments[2];
				this.gc.sessionDataBig.joystickAssignments[2] = this.gc.sessionDataBig.joystickAssignments[3];
				this.gc.sessionDataBig.joystickAssignments[3] = this.gc.sessionDataBig.joystickAssignments[4];
			}
			this.gc.playerControl.changingKeyboardGamepad = true;
			this.gc.playerControl.SetInGameControllers();
			this.gc.playerControl.changingKeyboardGamepad = false;
			this.SetInstructionText();
			this.SetControllerTypeText();
			ReInput.userDataStore.Save();
			this.gc.saveLoad.SaveSettings();
			this.gc.saveLoad.SaveTechSettings();
			if ((this.gc.sessionDataBig.finishedTutorial || this.gc.freeVersion) && this.gc.levelType != "HomeBase" && !this.firstStartup)
			{
				base.StartCoroutine(this.ChangeControllerTypeReload());
			}
			return;
		}
		if (this.gc.levelType == "HomeBase" && !this.gc.multiplayerMode)
		{
			this.notificationType = "CantChangeControls";
			this.OpenNotification();
			return;
		}
		this.notificationType = "CantChangeControls";
		this.OpenNotification();
	}

	private IEnumerator JustCreatedTechSettingsReload()
	{
		yield return null;
		this.gc.loadLevel.QuitToMainMenu("");
		yield break;
	}

	private IEnumerator ChangeControllerTypeReload()
	{
		yield return null;
		this.gc.loadLevel.QuitToMainMenu("ChangedControllerType");
		yield break;
	}

	public void PressedCharSelected(string charName)
	{
		this.newCharacter = charName;
		this.characterSelectText1.text = this.newCharacter;
	}

	public void PressedCharSelected2(string charName)
	{
		if (this.player2Controller != "None")
		{
			this.newCharacter2 = charName;
			this.characterSelectText2.text = this.newCharacter2;
		}
	}

	public void PressedControllerSelect(int playerNum)
	{
		if (playerNum == 2)
		{
			if (this.player2Controller == "None" && this.player1Controller == "Keyboard")
			{
				this.player2Controller = "Gamepad";
			}
			else if (this.player2Controller == "None" && this.player1Controller == "Gamepad")
			{
				this.player2Controller = "Keyboard";
			}
			else if (this.player2Controller != "None")
			{
				this.player2Controller = "None";
			}
		}
		else if (playerNum == 1)
		{
			if (this.player1Controller == "Keyboard")
			{
				this.player1Controller = "Gamepad";
				if (this.player2Controller == "Gamepad")
				{
					this.player2Controller = "Keyboard";
				}
			}
			else if (this.player1Controller == "Gamepad")
			{
				this.player1Controller = "Keyboard";
				if (this.player2Controller == "Keyboard")
				{
					this.player2Controller = "Gamepad";
				}
			}
		}
		this.controllerSelectText1.text = this.gc.nameDB.GetName(this.player1Controller, "Interface");
		this.controllerSelectText2.text = this.gc.nameDB.GetName(this.player2Controller, "Interface");
		if (this.player2Controller == "None")
		{
			this.characterSelectText2.text = this.gc.nameDB.GetName("None", "Interface");
			return;
		}
		this.characterSelectText2.text = this.newCharacter2;
	}

	public void PressedLightingSelect()
	{
		if (this.lightingType == "Full")
		{
			this.lightingType = "Med";
		}
		else if (this.lightingType == "Med")
		{
			this.lightingType = "None";
		}
		else if (this.lightingType == "None")
		{
			this.lightingType = "Full";
		}
		this.lightingSelectText.text = this.gc.nameDB.GetName(this.lightingType, "Interface");
	}

	public void PressedGameTypeQuick()
	{
		this.gameTypeChunkPacks = "Quick";
		this.OpenCharSelect("QuickStartCustomChunks", this.curCampaignData, this.curChunkPackData);
		this.gameTypeSelect.SetActive(false);
	}

	public void PressedGameTypeHomeBase()
	{
		this.gameTypeChunkPacks = "HomeBase";
		this.OpenCharSelect("HomeBaseCustomChunks", this.curCampaignData, this.curChunkPackData);
		this.gameTypeSelect.SetActive(false);
	}

	public void PressedStartGame(int numPlayers)
	{
		if (this.gc.noSceneChangeMainMenu)
		{
			base.StartCoroutine(this.PressedStartOfflineButton(numPlayers));
			return;
		}
		if (!this.firstStartup && this.gc.sessionDataBig.finishedTutorial)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		}
		if (numPlayers == 2 && (this.gc.cameraScript.GetComponent<Camera>().aspect < 1.7f || this.gc.cameraScript.GetComponent<Camera>().aspect > 1.8f) && (this.gc.sessionDataBig.splitScreenMode == "FullAndSplit" || this.gc.sessionDataBig.splitScreenMode == "Split") && !this.okWithNoSplitScreen)
		{
			this.yesNoType = "CantDoSplitScreen";
			this.OpenYesNoScreen();
			return;
		}
		if (numPlayers >= 3 && (this.gc.cameraScript.GetComponent<Camera>().aspect < 1.7f || this.gc.cameraScript.GetComponent<Camera>().aspect > 1.8f) && this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split" && !this.okWithNoSplitScreen)
		{
			this.yesNoType = "CantDoSplitScreen";
			this.OpenYesNoScreen();
			return;
		}
		if (numPlayers == 1)
		{
			this.coopMode = false;
			this.fourPlayerMode = false;
		}
		else if (numPlayers == 2)
		{
			this.coopMode = true;
			this.fourPlayerMode = false;
		}
		else if (numPlayers > 2)
		{
			this.coopMode = false;
			this.fourPlayerMode = true;
		}
		if (this.gc.demoMode)
		{
			if (this.gc.sessionDataBig.startedGame)
			{
				this.gc.sessionDataBig.coopMode = this.coopMode;
				this.gc.sessionDataBig.fourPlayerMode = this.fourPlayerMode;
			}
			else
			{
				this.gc.sessionDataBig.coopMode = false;
				this.gc.sessionDataBig.fourPlayerMode = false;
				this.gc.sessionDataBig.threePlayer = false;
				this.gc.sessionDataBig.player1Controller = "Keyboard";
			}
			this.gc.sessionDataBig.fourPlayerMode = true;
			this.gc.sessionDataBig.player1Controller = "Gamepad";
			this.gc.sessionDataBig.startedGame = true;
			this.gc.sessionDataBig.nextLevelType = "HomeBase";
			base.transform.Find("BlackScreen").GetComponent<CanvasGroup>().alpha = 1f;
			base.transform.Find("BlackScreen").GetComponent<CanvasGroup>().blocksRaycasts = true;
			if (this.gc.sessionData != null)
			{
				global::UnityEngine.Object.Destroy(this.gc.sessionData.gameObject);
			}
			this.gc.sessionDataBig.curLevel = 0;
			Debug.Log("CURLEVEL_4: " + this.gc.sessionDataBig.curLevel.ToString());
			this.gc.sessionDataBig.curLevelEndless = 0;
			this.gc.sessionDataBig.curLevelActual = 0;
			if (!this.gc.sessionDataBig.passedAttract)
			{
				this.gc.sessionDataBig.player1Controller = "Gamepad";
				this.gc.sessionDataBig.player2Controller = "Gamepad";
				this.gc.sessionDataBig.nextLevelType = "Attract";
				this.gc.sessionDataBig.passedAttract = true;
			}
			this.gc.mainGUI.proTip = this.gc.mainGUI.transform.Find("ProTip").GetComponent<ProTip>();
			if (this.gc.levelType == "Attract")
			{
				this.gc.loadLevel.RestartGame(1);
				return;
			}
			this.gc.StartCoroutine(this.gc.mainGUI.proTip.SetProTipLevelEnd());
			return;
		}
		else
		{
			if (this.gc.debugMode && !this.gc.sessionDataBig.startedGame && !this.coopMode && !this.fourPlayerMode && this.player1Controller == "Keyboard")
			{
				this.gc.playerControl.pressedMenu[0] = true;
				this.gc.sessionDataBig.startedGame = true;
				this.gc.sessionDataBig.player1Controller = this.player1Controller;
				this.gc.sessionDataBig.player2Controller = this.player2Controller;
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent, this.newCharacter);
				this.CloseCharSelect();
				this.CloseMainMenu();
				return;
			}
			this.gc.sessionDataBig.startedGame = true;
			this.gc.sessionDataBig.coopMode = this.coopMode;
			this.gc.sessionDataBig.fourPlayerMode = this.fourPlayerMode;
			if (numPlayers == 3)
			{
				this.gc.sessionDataBig.threePlayer = true;
			}
			if (this.gc.sessionDataBig.dailyRun)
			{
				this.gc.sessionDataBig.nextLevelType = "Normal";
				this.gc.sessionDataBig.curLevel = 1;
				Debug.Log("CURLEVEL_18: " + this.gc.sessionDataBig.curLevel.ToString());
				this.gc.sessionDataBig.curLevelEndless = 1;
				this.gc.sessionDataBig.curLevelActual = 1;
			}
			else
			{
				this.gc.sessionDataBig.nextLevelType = "HomeBase";
				if (this.charSelectType == "Tutorial")
				{
					this.gc.sessionDataBig.mustSelectCharacter = false;
					this.gc.sessionDataBig.nextLevelType = "Tutorial";
				}
				else if (this.charSelectType.Contains("HomeBase"))
				{
					this.gc.sessionDataBig.mustSelectCharacter = false;
				}
				else
				{
					this.gc.sessionDataBig.mustSelectCharacter = true;
				}
				this.gc.sessionDataBig.newCharacter = "Hobo";
				this.gc.sessionDataBig.newCharacter2 = "Soldier";
				this.gc.sessionDataBig.newCharacter3 = "Gangbanger";
				this.gc.sessionDataBig.newCharacter4 = "Thief";
			}
			this.gc.sessionDataBig.player2Controller = "Gamepad";
			this.blackScreen.GetComponent<CanvasGroup>().alpha = 1f;
			this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = true;
			if (this.gc.sessionData != null)
			{
				global::UnityEngine.Object.Destroy(this.gc.sessionData.gameObject);
			}
			this.gc.sessionDataBig.generatingFloorText = "";
			this.gc.sessionDataBig.ResetCharacterLooks();
			this.gc.saveGame.Invalidate(false);
			if (!(NetworkManagerUWP.networkManagerUWP != null))
			{
				this.gc.loadLevel.LoadScene("BetweenLevels");
				return;
			}
			global::UnityEngine.Object.Destroy(NetworkManagerUWP.networkManagerUWP.gameObject);
			NetworkManagerUWP.networkManagerUWP = null;
			if (this.gc.sessionDataBig.dailyRun)
			{
				this.gc.StartCoroutine(this.gc.mainGUI.transform.Find("ProTip").GetComponent<ProTip>().SetProTipLevelEnd());
				return;
			}
			this.gc.loadLevel.LoadScene("BetweenLevels");
			return;
		}
	}

	public void RestoreGame()
	{
		this.gc.sessionDataBig.restoringGame = true;
		if (this.gc.noSceneChangeMainMenu)
		{
			base.StartCoroutine(this.PressedStartOfflineButton(-1));
			return;
		}
		this.gc.saveGame.Load(false, false);
		this.blackScreen.GetComponent<CanvasGroup>().alpha = 1f;
		this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.gc.sessionDataBig.generatingFloorText = "";
		base.StartCoroutine(this.RestoreGame2());
	}

	private IEnumerator RestoreGame2()
	{
		if (!this.gc.consoleVersion && !this.gc.usingUWP)
		{
			if (!this.gc.usingGDK)
			{
				goto IL_0070;
			}
		}
		while (!this.gc.saveGame.loadedGame)
		{
			yield return null;
		}
		IL_0070:
		this.gc.saveGame.loadedGame = false;
		this.gc.sessionDataBig.nextLevelType = "Normal";
		this.gc.sessionData.gotData = true;
		this.gc.loadLevel.IncreaseLevel();
		this.gc.sessionDataBig.startedGame = true;
		if (NetworkManagerUWP.networkManagerUWP != null)
		{
			global::UnityEngine.Object.Destroy(NetworkManagerUWP.networkManagerUWP.gameObject);
			NetworkManagerUWP.networkManagerUWP = null;
		}
		this.gc.StartCoroutine(this.gc.mainGUI.transform.Find("ProTip").GetComponent<ProTip>().SetProTipLevelEnd());
		yield break;
	}

	private IEnumerator PressedStartOfflineButton(int numPlayers)
	{
		if (!this.firstStartup && this.gc.sessionDataBig.finishedTutorial)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		}
		if (numPlayers == 2 && (this.gc.cameraScript.GetComponent<Camera>().aspect < 1.7f || this.gc.cameraScript.GetComponent<Camera>().aspect > 1.8f) && (this.gc.sessionDataBig.splitScreenMode == "FullAndSplit" || this.gc.sessionDataBig.splitScreenMode == "Split") && !this.okWithNoSplitScreen)
		{
			this.yesNoType = "CantDoSplitScreen";
			this.OpenYesNoScreen();
		}
		else if (numPlayers >= 3 && (this.gc.cameraScript.GetComponent<Camera>().aspect < 1.7f || this.gc.cameraScript.GetComponent<Camera>().aspect > 1.8f) && this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split" && !this.okWithNoSplitScreen)
		{
			this.yesNoType = "CantDoSplitScreen";
			this.OpenYesNoScreen();
		}
		else
		{
			if (numPlayers == 1)
			{
				this.coopMode = false;
				this.fourPlayerMode = false;
			}
			else if (numPlayers == 2)
			{
				this.coopMode = true;
				this.fourPlayerMode = false;
			}
			else if (numPlayers > 2)
			{
				this.coopMode = false;
				this.fourPlayerMode = true;
			}
			bool usingCustomCampaignCharacters = false;
			bool flag = false;
			if (this.curCampaignData != null)
			{
				this.gc.customLevel = true;
				this.gc.customCampaign = true;
				this.gc.loadLevel.customCampaign = this.curCampaignData;
				if (this.curCampaignData.customCharacterData != null)
				{
					this.gc.sessionDataBig.newCharacter = "Custom";
					this.gc.sessionDataBig.customData1 = this.curCampaignData.customCharacterData;
					usingCustomCampaignCharacters = true;
				}
				else if (this.curCampaignData.character == "None" || this.curCampaignData.character == "" || this.curCampaignData.character == null || this.curCampaignData.character == "PlayerChooses")
				{
					this.gc.sessionDataBig.newCharacter = "";
					flag = true;
					usingCustomCampaignCharacters = false;
				}
				else
				{
					this.gc.sessionDataBig.newCharacter = this.curCampaignData.character;
					usingCustomCampaignCharacters = true;
				}
				if (this.coopMode || this.fourPlayerMode)
				{
					if (this.curCampaignData.customCharacterData2 != null && !flag)
					{
						this.gc.sessionDataBig.newCharacter2 = "Custom";
						this.gc.sessionDataBig.customData2 = this.curCampaignData.customCharacterData2;
						usingCustomCampaignCharacters = true;
					}
					else if (this.curCampaignData.character2 == "None" || this.curCampaignData.character2 == "" || this.curCampaignData.character2 == null || this.curCampaignData.character2 == "PlayerChooses" || flag)
					{
						this.gc.sessionDataBig.newCharacter = "";
						this.gc.sessionDataBig.newCharacter2 = "";
						flag = true;
						usingCustomCampaignCharacters = false;
					}
					else
					{
						this.gc.sessionDataBig.newCharacter2 = this.curCampaignData.character2;
						usingCustomCampaignCharacters = true;
					}
				}
				if (this.fourPlayerMode)
				{
					if (this.curCampaignData.customCharacterData3 != null && !flag)
					{
						this.gc.sessionDataBig.newCharacter3 = "Custom";
						this.gc.sessionDataBig.customData3 = this.curCampaignData.customCharacterData3;
						usingCustomCampaignCharacters = true;
					}
					else if (this.curCampaignData.character3 == "None" || this.curCampaignData.character3 == "" || this.curCampaignData.character3 == null || this.curCampaignData.character3 == "PlayerChooses" || flag)
					{
						this.gc.sessionDataBig.newCharacter = "";
						this.gc.sessionDataBig.newCharacter2 = "";
						this.gc.sessionDataBig.newCharacter3 = "";
						flag = true;
						usingCustomCampaignCharacters = false;
					}
					else
					{
						this.gc.sessionDataBig.newCharacter3 = this.curCampaignData.character3;
						usingCustomCampaignCharacters = true;
					}
					if (numPlayers > 3)
					{
						if (this.curCampaignData.customCharacterData4 != null && !flag)
						{
							this.gc.sessionDataBig.newCharacter4 = "Custom";
							this.gc.sessionDataBig.customData4 = this.curCampaignData.customCharacterData4;
							usingCustomCampaignCharacters = true;
						}
						else if (this.curCampaignData.character4 == "None" || this.curCampaignData.character4 == "" || this.curCampaignData.character4 == null || this.curCampaignData.character4 == "PlayerChooses" || flag)
						{
							this.gc.sessionDataBig.newCharacter = "";
							this.gc.sessionDataBig.newCharacter2 = "";
							this.gc.sessionDataBig.newCharacter3 = "";
							this.gc.sessionDataBig.newCharacter4 = "";
							usingCustomCampaignCharacters = false;
						}
						else
						{
							this.gc.sessionDataBig.newCharacter4 = this.curCampaignData.character4;
							usingCustomCampaignCharacters = true;
						}
					}
				}
				this.gc.usingCustomCampaignCharacters = usingCustomCampaignCharacters;
				try
				{
					if (this.curCampaignData.chunkPackToCampaignList.Count > 0)
					{
						this.gc.sessionDataBig.useCustomLevelChunks = true;
						if (this.curCampaignData.useOnlyChunkPacks)
						{
							this.gc.sessionDataBig.useOnlyChunkPackChunks = true;
						}
						for (int i = 0; i < this.curCampaignData.chunkPackToCampaignList.Count; i++)
						{
							this.gc.loadLevel.chunkPacks.Add(this.curCampaignData.chunkPackToCampaignList[i]);
						}
						this.gc.loadLevel.LoadChunkListBasic();
					}
				}
				catch
				{
				}
				this.curCampaignData = null;
			}
			if (this.charSelectType != "" && this.charSelectType != null && this.charSelectType.Contains("CustomChunks"))
			{
				this.gc.sessionDataBig.useCustomLevelChunks = true;
				if (this.chunkPackMode)
				{
					this.gc.sessionDataBig.useOnlyChunkPackChunks = true;
				}
				for (int j = 0; j < this.curChunkPackData.Count; j++)
				{
					this.gc.loadLevel.chunkPacks.Add(this.curChunkPackData[j]);
				}
				this.gc.loadLevel.LoadChunkListBasic();
			}
			this.gc.sessionDataBig.startedGame = true;
			this.gc.sessionDataBig.coopMode = this.coopMode;
			this.gc.sessionDataBig.fourPlayerMode = this.fourPlayerMode;
			if (!this.gc.sessionDataBig.restoringGame && !this.gc.sessionDataBig.dailyRun && !usingCustomCampaignCharacters)
			{
				this.gc.sessionDataBig.newCharacter = "";
				this.gc.sessionDataBig.newCharacter2 = "";
				this.gc.sessionDataBig.customData1 = null;
				this.gc.sessionDataBig.customData2 = null;
				this.gc.sessionDataBig.customData3 = null;
				this.gc.sessionDataBig.customData4 = null;
			}
			if (numPlayers == 3)
			{
				this.gc.sessionDataBig.threePlayer = true;
			}
			CanvasGroup blackScreenCanvasGroup = this.blackScreen.GetComponent<CanvasGroup>();
			blackScreenCanvasGroup.blocksRaycasts = true;
			if (this.gc.logoAnimationOn && this.charSelectType != "Tutorial")
			{
				if (this.fadeInCoroutine != null)
				{
					base.StopCoroutine(this.fadeInCoroutine);
				}
				this.gc.audioHandler.MusicFade();
				float fadeTime = blackScreenCanvasGroup.alpha;
				while (fadeTime < 1f)
				{
					fadeTime += Time.deltaTime * 6f;
					blackScreenCanvasGroup.alpha = Mathf.Clamp(fadeTime, 0f, 1f);
					yield return null;
				}
				blackScreenCanvasGroup.alpha = 1f;
				while (this.gc.audioHandler.musicFadeCoroutine != null)
				{
					yield return null;
				}
			}
			else
			{
				blackScreenCanvasGroup.alpha = 1f;
			}
			yield return null;
			this.gc.pathStreaming.SetAstarGraphs(false);
			if (this.gc.streamingWorld)
			{
				if (numPlayers == -1)
				{
					this.gc.saveLoadStreaming.LoadTiles();
					Debug.LogError("LOAD STREAMING WORLD");
				}
				this.gc.sessionDataBig.nextLevelType = "Normal";
				this.gc.loadLevel.IncreaseLevel();
				this.gc.sessionDataBig.newCharacter = "Soldier";
				this.gc.sessionDataBig.newCharacter2 = "Hobo";
				this.gc.sessionDataBig.newCharacter3 = "Thief";
				this.gc.sessionDataBig.newCharacter4 = "Doctor";
				this.gc.proTip.myText.text = this.gc.nameDB.GetName("GeneratingFloor", "Interface");
				this.gc.sessionDataBig.generatingFloorText = this.gc.proTip.myText.text;
				this.gc.proTip.SetActualText();
			}
			else if (numPlayers == -1)
			{
				this.gc.sessionDataBig.restoringGame = true;
				this.gc.saveGame.Load(false, false);
				if (!this.gc.consoleVersion && !this.gc.usingUWP)
				{
					if (!this.gc.usingGDK)
					{
						goto IL_0B73;
					}
				}
				while (!this.gc.saveGame.loadedGame)
				{
					yield return null;
				}
				IL_0B73:
				this.gc.saveGame.loadedGame = false;
				if (this.gc.sessionDataBig.useCustomLevelChunks)
				{
					this.gc.loadLevel.LoadChunkListBasic();
				}
				this.gc.sessionDataBig.nextLevelType = "Normal";
				this.gc.sessionData.gotData = true;
				this.fourPlayerMode = this.gc.sessionDataBig.fourPlayerMode;
				this.gc.loadLevel.IncreaseLevel();
				this.gc.proTip.myText.text = this.gc.nameDB.GetName("GeneratingFloor", "Interface");
				this.gc.sessionDataBig.generatingFloorText = this.gc.proTip.myText.text;
				this.gc.proTip.SetActualText();
			}
			else if (usingCustomCampaignCharacters)
			{
				this.gc.sessionDataBig.nextLevelType = "Normal";
				this.gc.levelType = "Normal";
				this.gc.sessionDataBig.curLevel = 1;
				Debug.Log("CURLEVEL_18: " + this.gc.sessionDataBig.curLevel.ToString());
				this.gc.sessionDataBig.curLevelEndless = 1;
				this.gc.sessionDataBig.curLevelActual = 1;
				this.gc.saveGame.Invalidate(false);
				this.gc.proTip.myText.text = this.gc.nameDB.GetName("GeneratingFloor", "Interface");
				this.gc.sessionDataBig.generatingFloorText = this.gc.proTip.myText.text;
				this.gc.proTip.SetActualText();
			}
			else if (this.gc.sessionDataBig.dailyRun)
			{
				this.gc.sessionDataBig.nextLevelType = "Normal";
				this.gc.levelType = "Normal";
				this.gc.sessionDataBig.curLevel = 1;
				Debug.Log("CURLEVEL_18: " + this.gc.sessionDataBig.curLevel.ToString());
				this.gc.sessionDataBig.curLevelEndless = 1;
				this.gc.sessionDataBig.curLevelActual = 1;
				this.gc.saveGame.Invalidate(false);
				this.gc.proTip.myText.text = this.gc.nameDB.GetName("GeneratingFloor", "Interface");
				this.gc.sessionDataBig.generatingFloorText = this.gc.proTip.myText.text;
				this.gc.proTip.SetActualText();
			}
			else
			{
				this.gc.levelType = "HomeBase";
				this.gc.sessionDataBig.curLevel = 0;
				this.gc.sessionDataBig.curLevelActual = 0;
				this.gc.sessionDataBig.nextLevelType = "HomeBase";
				if (this.charSelectType == "Tutorial")
				{
					this.gc.sessionDataBig.mustSelectCharacter = false;
					this.gc.sessionDataBig.nextLevelType = "Tutorial";
					this.gc.proTip.myText.text = "";
				}
				else if (this.charSelectType.Contains("HomeBase"))
				{
					this.gc.sessionDataBig.mustSelectCharacter = false;
					this.gc.proTip.myText.text = this.gc.nameDB.GetName("Loading", "Interface");
				}
				else
				{
					this.gc.sessionDataBig.mustSelectCharacter = true;
					this.gc.proTip.myText.text = this.gc.nameDB.GetName("Loading", "Interface");
				}
				this.gc.sessionDataBig.newCharacter = "Hobo";
				this.gc.sessionDataBig.newCharacter2 = "Soldier";
				this.gc.sessionDataBig.newCharacter3 = "Gangbanger";
				this.gc.sessionDataBig.newCharacter4 = "Thief";
				this.gc.saveGame.Invalidate(false);
				this.gc.sessionDataBig.generatingFloorText = "";
			}
			this.gc.sessionDataBig.player2Controller = "Gamepad";
			this.gc.sessionDataBig.ResetCharacterLooks();
			if (NetworkManagerUWP.networkManagerUWP != null)
			{
				global::UnityEngine.Object.Destroy(NetworkManagerUWP.networkManagerUWP.gameObject);
				NetworkManagerUWP.networkManagerUWP = null;
			}
			this.gc.saveLoad.SaveSettings();
			if (this.gc.sessionDataBig.dailyRun)
			{
				this.CloseDailyRunScreen();
				this.CloseGameStartMenu();
				this.CloseMainMenu();
			}
			else
			{
				this.CloseCharSelect();
				if (this.campaignMenu.activeSelf)
				{
					this.CloseCampaignMenu();
				}
				if (this.chunkPackMenu.activeSelf)
				{
					this.CloseChunkPackMenu();
				}
				if (this.customContentMenu.activeSelf)
				{
					this.CloseCustomContentMenu();
				}
				this.CloseGameStartMenu();
				this.CloseMainMenu();
			}
			this.onMenu = false;
			this.onMenuReal = false;
			this.titleScreen = false;
			if (this.fourPlayerMode && (this.gc.sessionDataBig.restoringGame || (this.gc.levelType == "HomeBase" && !this.gc.sessionDataBig.mustSelectCharacter && !this.gc.alphasMode && !this.gc.demoMode)))
			{
				this.gc.sessionData.fourPlayerActive[0] = true;
				this.gc.sessionData.fourPlayerActive[1] = true;
				this.gc.sessionData.fourPlayerActive[2] = true;
				if (!this.gc.sessionDataBig.threePlayer)
				{
					this.gc.sessionData.fourPlayerActive[3] = true;
				}
			}
			this.gc.proTip.gameObject.SetActive(true);
			this.gc.proTip.loadTotal = 8f;
			this.gc.proTip.loadAmount = 1f;
			Debug.Log("25%");
			this.gc.proTip.IncreaseLoadAmount();
			this.resumeGame.GetComponent<Button>().interactable = true;
			Color color = this.resumeGame.transform.Find("Text").GetComponent<Text>().color;
			this.resumeGame.transform.Find("Text").GetComponent<Text>().color = new Color(color.r, color.g, color.b, 1f);
			this.resumeGame.SetActive(true);
			this.gc.SetControllersAndLighting();
			Debug.Log("CURLEVEL_2: " + this.gc.sessionDataBig.curLevel.ToString());
			Debug.Log("STARTING GAME");
			this.gc.sessionDataBig.startedFirstGame = true;
			base.transform.Find("SettingsButton").GetComponent<MenuButtonHelper>().SetupText();
			base.transform.Find("ReadThisButton").GetComponent<MenuButtonHelper>().SetupText();
			if (!this.gc.freeVersion && !this.gc.demoMode && !this.gc.levelEditing && !this.gc.wasLevelEditing)
			{
				this.nuggetSlot.SetActive(true);
				this.mutatorList.gameObject.SetActive(true);
			}
			this.gc.SetVersionText();
			if ((this.coopMode || this.fourPlayerMode) && !this.gc.debugMode)
			{
				this.SetSplitScreen(true);
			}
			this.gc.offlineGameStarting = true;
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.agentPrefab, new Vector3(7f, 1f, 0f), Quaternion.Euler(0f, 0f, 270f));
			this.gc.CreateMultPlayerAgent(gameObject, 1);
			this.gc.StartCoroutine(this.PressedStartOfflineButton2());
			blackScreenCanvasGroup = null;
		}
		yield break;
	}

	private IEnumerator PressedStartOfflineButton2()
	{
		yield return null;
		this.gc.offlineGameStarting = false;
		this.blackScreen.GetComponent<CanvasGroup>().alpha = 0f;
		this.blackScreen.GetComponent<CanvasGroup>().blocksRaycasts = false;
		yield break;
	}

	public void FadeIn()
	{
		this.fadeInCoroutine = base.StartCoroutine(this.FadeIn2());
	}

	private IEnumerator FadeIn2()
	{
		if (this.gc.logoAnimationOn)
		{
			float fadeTime = 1f;
			this.blackScreenCanvasGroup.alpha = 1f;
			while (fadeTime > 0f)
			{
				fadeTime -= Time.deltaTime * 3f;
				this.blackScreenCanvasGroup.alpha = Mathf.Clamp(fadeTime, 0f, 1f);
				yield return null;
			}
			this.blackScreenCanvasGroup.alpha = 0f;
		}
		yield break;
	}

	private IEnumerator QuitGame()
	{
		if (this.gc.multiplayerMode && !this.gc.serverPlayer && (this.yesNoType == "QuitGame" || this.yesNoType == "QuitGameClient") && this.gc.loadComplete)
		{
			this.gc.loadLevel.ClientSaveQuit();
			yield return null;
		}
		Application.Quit();
		yield break;
	}

	public void ChangeUser()
	{
		this.previousUserName = this.gc.consoleFunctions.GetUserName();
		this.gc.consoleFunctions.ChangeUser();
	}

	public void ChangeUserMidGame(string previousName)
	{
		this.changingUserMidGame = true;
		this.previousUserName = previousName;
		if (!this.onMenu)
		{
			this.OpenMainMenu();
			if (!this.gc.multiplayerMode || !this.gc.mainGUI.justOpenedClosedMenuMult)
			{
				this.gc.StartCoroutine(this.gc.mainGUI.ClosingMenu());
			}
		}
		this.firstUserSelect.gameObject.SetActive(true);
		this.yesNoType = "UserNotFound";
		this.OpenYesNoScreen();
	}

	public void PressedDeleteSaveData()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.DeleteSaveData();
	}

	public void PressedCloseReadThis()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseReadThis();
	}

	public void PressedCloseFeedbackInfo()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseFeedbackInfo();
	}

	public void PressedCloseDailyRunScreen()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseDailyRunScreen();
	}

	public void PressedCloseGameStartMenu()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseGameStartMenu();
	}

	public void PressedCloseCreditsMenu()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseCreditsMenu();
	}

	public void PressedCloseCustomContentMenu()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseCustomContentMenu();
	}

	public void PressedCloseCampaignMenu()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseCampaignMenu();
	}

	public void PressedCloseChunkPackMenu()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseChunkPackMenu();
	}

	public void PressedCloseMultiplayerMenu()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseMultiplayerMenu();
	}

	public void PressedCloseMultiplayerHost()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseMultiplayerHost();
	}

	public void PressedCloseMultiplayerJoin()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseMultiplayerJoin();
	}

	public void PressedCloseMultiplayerLAN()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseMultiplayerLAN();
	}

	public void PressedCloseMultiplayerSettings()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseMultiplayerSettings();
	}

	public void PressedCloseSettings()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseSettings();
	}

	public void PressedCloseSettingsGraphics()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseSettingsGraphics();
	}

	public void PressedCloseSettingsAudio()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseSettingsAudio();
	}

	public void PressedCloseSettingsGameplay()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseSettingsGameplay();
	}

	public void PressedCloseSettingsLanguages()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseSettingsLanguages();
	}

	public void PressedCloseSettingsTwitch()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseSettingsTwitch();
	}

	public void PressedCloseControlSetup()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseControlSetup();
	}

	public void PressedResetDefaultsGraphics()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.ResetDefaultsGraphics();
	}

	public void PressedResetDefaultsAudio()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.ResetDefaultsAudio();
	}

	public void PressedResetDefaultsGameplay()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.ResetDefaultsGameplay();
	}

	public void PressedResetDefaultsTwitch()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.ResetDefaultsTwitch();
	}

	public void PressedResetDefaultsControlSetup()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.ResetDefaultsControlSetup();
	}

	public void PressedFeedbackButton()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.gc.demoMode)
		{
			this.gc.sessionDataBig.player1Controller = "Keyboard";
			this.gc.sessionDataBig.player2Controller = "Gamepad";
			this.PressedStartGame(1);
			return;
		}
		if (this.titleScreen && this.gc.xboxVersion)
		{
			this.ChangeUser();
			return;
		}
		this.OpenFeedbackForm();
	}

	public void PressedCloseFeedbackButton()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseFeedbackForm();
	}

	public void PressedSendFeedbackButton()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.feedbackForm.SubmitFeedback();
	}

	public void PressedSignUp()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.mailingList.SignUp();
	}

	public void PressedTwitchAccept()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		string text = GameObject.Find("TwitchNameField").GetComponent<InputField>().text;
		string text2 = GameObject.Find("TwitchChannelField").GetComponent<InputField>().text;
		if (text != "" && text2 != "")
		{
			this.CloseTwitchSignIn();
		}
	}

	public void PressedYesButton()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.gc.mainGUI.openedCharacterCreation)
		{
			if (this.gc.mainGUI.characterCreationScript.deletePrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.DoDelete();
				return;
			}
			if (this.gc.mainGUI.characterCreationScript.savePrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.DoSave();
				return;
			}
			if (this.gc.mainGUI.characterCreationScript.clearCharacterPrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.DoClearCharacter();
				return;
			}
			if (this.gc.mainGUI.characterCreationScript.cancelPrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.CloseFromCancelPrompt();
				return;
			}
		}
		else if (this.yesNoType == "EndGame")
		{
			this.CloseYesNoScreen();
			if (this.gc.playerAgent.dead && !this.gc.playerAgent.finishedLevel)
			{
				this.notificationType = "CantEndGame";
				this.OpenNotification();
				return;
			}
			this.CloseMainMenu();
			this.endedGame = true;
			this.gc.playerAgent.Suicide();
			return;
		}
		else
		{
			if (this.yesNoType == "QuitGame" || this.yesNoType == "QuitGameDemo" || this.yesNoType == "QuitGameNoSave" || this.yesNoType == "QuitGameClient")
			{
				base.StartCoroutine(this.QuitGame());
				return;
			}
			if (this.yesNoType == "RestartDemo")
			{
				this.gc.loadLevel.RestartGame(201);
				this.CloseYesNoScreen();
				this.CloseMainMenu();
				return;
			}
			if (this.yesNoType == "ResolutionRevert")
			{
				base.StopCoroutine(this.resolutionRevertCountdownCoroutine);
				this.yesNoScreen.transform.Find("CountdownText").GetComponent<Text>().text = "";
				this.dontRevertResolution = true;
				this.CloseYesNoScreen();
				base.StartCoroutine(this.CloseFirstGraphicsSelect2());
				return;
			}
			if (this.yesNoType == "PlayerLeave")
			{
				if (this.gc.playerControl.rewiredPlayer[0].GetButtonDown("UISubmit") || this.gc.playerControl.rewiredPlayer[0].GetButtonDown("MenuJJ"))
				{
					this.gc.playerAgent.mainGUI.arcadeGUIScript.TimedOut();
				}
				else if (this.gc.playerControl.rewiredPlayer[1].GetButtonDown("UISubmit") || this.gc.playerControl.rewiredPlayer[1].GetButtonDown("MenuJJ"))
				{
					this.gc.playerAgent2.mainGUI.arcadeGUIScript.TimedOut();
				}
				else if (this.gc.playerControl.rewiredPlayer[2].GetButtonDown("UISubmit") || this.gc.playerControl.rewiredPlayer[2].GetButtonDown("MenuJJ"))
				{
					this.gc.playerAgent3.mainGUI.arcadeGUIScript.TimedOut();
				}
				else if (this.gc.playerControl.rewiredPlayer[3].GetButtonDown("UISubmit") || this.gc.playerControl.rewiredPlayer[3].GetButtonDown("MenuJJ"))
				{
					this.gc.playerAgent4.mainGUI.arcadeGUIScript.TimedOut();
				}
				this.CloseYesNoScreen();
				this.CloseMainMenu();
				return;
			}
			if (this.yesNoType == "QuitToMainMenu" || this.yesNoType == "QuitToMainMenuDemo" || this.yesNoType == "QuitToMainMenuTutorial" || this.yesNoType == "QuitToMainMenuClient")
			{
				this.gc.loadLevel.QuitToMainMenu();
				return;
			}
			if (this.yesNoType == "SkipTutorialPrompt")
			{
				this.CloseYesNoScreen();
				this.CloseMainMenu();
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 0);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 1);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 2);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 3);
				if (this.gc.playerAgent.controllerType == "Keyboard")
				{
					this.gc.SetCursorVisible(true);
				}
				this.gc.loadLevel.RestartGame(0);
				return;
			}
			if (this.yesNoType == "SkipEndingPrompt")
			{
				this.CloseYesNoScreen();
				this.CloseMainMenu();
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 0);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 1);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 2);
				this.gc.playerControl.SetCantPressGameplayButtons("Menu", 0, 3);
				if (this.gc.playerAgent.controllerType == "Keyboard")
				{
					this.gc.SetCursorVisible(true);
				}
				this.gc.loadLevel.RestartGame(0);
				return;
			}
			if (this.yesNoType == "ControllerTypeWarning")
			{
				this.IncreaseControllerType();
				this.CloseYesNoScreen();
				return;
			}
			if (this.yesNoType == "ResetControlsWarning")
			{
				this.ResetControls();
				this.CloseYesNoScreen();
				return;
			}
			if (this.yesNoType == "ChangeControlsWarning")
			{
				if (this.gc.playerAgent.controllerType == "Keyboard")
				{
					this.gc.loadLevel.switchLevelMessage = "SwitchedToGamepad";
				}
				else
				{
					this.gc.loadLevel.switchLevelMessage = "SwitchedToKeyboard";
				}
				this.justChangedControllerType = true;
				this.IncreaseControllerType();
				this.gc.saveLoad.SaveTechSettings();
				this.CloseYesNoScreen();
				this.CloseMainMenu();
				this.gc.loadLevel.RestartGame(0);
				return;
			}
			if (this.yesNoType == "CantDoSplitScreen")
			{
				this.okWithNoSplitScreen = true;
				this.gc.sessionDataBig.splitScreenMode = "Full";
				this.gc.sessionDataBig.splitScreenModeFourPlayer = "Full";
				this.PressedStartGame(2);
				return;
			}
			if (this.yesNoType == "DeleteSaveDataWarning")
			{
				this.CloseYesNoScreen();
				this.yesNoType = "DeleteSaveDataWarning2";
				this.OpenYesNoScreen();
				return;
			}
			if (this.yesNoType == "DeleteSaveDataWarning2")
			{
				this.gc.unlocks.DeleteUnlockData();
				return;
			}
			if (this.yesNoType == "SaveSlotWarning")
			{
				this.gc.sessionDataBig.saveSlot = this.saveSlotSetting;
				if (!this.gc.debugMode)
				{
					this.gc.saveLoad.SaveTechSettings();
				}
				this.gc.unlocks.ResetStaticVars();
				this.gc.sessionDataBig.loaded = false;
				SessionDataBig.sessionDataBig = null;
				global::UnityEngine.Object.Destroy(this.gc.sessionDataBig.gameObject);
				global::UnityEngine.Object.Destroy(this.gc.sessionData.gameObject);
				this.gc.loadLevel.QuitToMainMenu("ChangeSaveSlot");
				return;
			}
			if (this.yesNoType == "UserNotFound")
			{
				this.CloseYesNoScreen();
				this.NoUserSelected();
				this.changingUserMidGame = false;
			}
		}
	}

	public void PressedNoButton()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.gc.mainGUI.openedCharacterCreation)
		{
			if (this.gc.mainGUI.characterCreationScript.deletePrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.CloseDeletePrompt();
				return;
			}
			if (this.gc.mainGUI.characterCreationScript.savePrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.CloseSavePrompt();
				return;
			}
			if (this.gc.mainGUI.characterCreationScript.workshopSubmitPrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.CloseWorkshopSubmitPrompt();
				return;
			}
			if (this.gc.mainGUI.characterCreationScript.clearCharacterPrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.CloseClearCharacterPrompt();
				return;
			}
			if (this.gc.mainGUI.characterCreationScript.cancelPrompt.gameObject.activeSelf)
			{
				this.gc.mainGUI.characterCreationScript.CloseCancelPrompt();
				return;
			}
		}
		else
		{
			if (this.yesNoType == "UserNotFound")
			{
				this.ChangeUser();
				return;
			}
			this.CloseYesNoScreen();
		}
	}

	public void PressedOKButton()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		if (this.gc.mainGUI.openedCharacterCreation)
		{
			this.gc.mainGUI.characterCreationScript.CloseNotification();
			return;
		}
		this.CloseNotification();
	}

	public void PressedNoThanksButton()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.CloseMultBetaNotification();
	}

	public void PressedWebsiteButton()
	{
		Application.OpenURL("http://streetsofrogue.com");
	}

	public void PressedDownloadButton()
	{
		Application.OpenURL("http://streetsofrogue.com/sordownloads.html");
	}

	public void PressedMailChimpButton()
	{
		Application.OpenURL("http://eepurl.com/cdJn_X");
	}

	public void PressedFacebookButton()
	{
		Application.OpenURL("http://facebook.com/streetsofrogue");
	}

	public void PressedTwitterButton()
	{
		Application.OpenURL("http://twitter.com/madguy90");
	}

	public void PressedDevlogButton()
	{
		Application.OpenURL("http://steamcommunity.com/games/512900/announcements/");
	}

	public void PressedWikiButton()
	{
		Application.OpenURL("http://streetsofrogue.gamepedia.com/Streets_of_Rogue_Wiki");
	}

	public void PressedDiscordButton()
	{
		Application.OpenURL("https://discord.gg/ucsAHt62eB");
	}

	public void PressedTroubleshootingButton()
	{
		Application.OpenURL("https://streetsofrogue.tumblr.com/troubleshooting");
	}

	public void PressedSteamButton()
	{
		Application.OpenURL("http://store.steampowered.com/app/512900/");
	}

	public void PressedForumsButton()
	{
		Application.OpenURL("http://steamcommunity.com/app/512900/discussions/");
	}

	public void PressedGetSoundtrackButton()
	{
		Application.OpenURL("http://craigbarnes.bandcamp.com/");
	}

	public void PressedGetBetaButton()
	{
		Application.OpenURL("http://streetsofrogue.com/sordownloadsbeta.html");
	}

	public void PressedTempNotificationButton()
	{
		Application.OpenURL("https://steamcommunity.com/app/512900/discussions/0/1696046342852778210/");
	}

	public void PressedOpenWorkshopButton()
	{
		Application.OpenURL("https://steamcommunity.com/app/512900/workshop/");
	}

	public void PressedDLCBannerButton()
	{
		if (this.gc.usingGDK)
		{
			Application.OpenURL("https://www.microsoft.com/store/productid/9p8sgx1v7nng");
			return;
		}
		Application.OpenURL("https://store.steampowered.com/app/1285810/Streets_of_Rogue_Character_Pack/");
	}

	public void PressedSequelBannerButton()
	{
		Application.OpenURL("https://store.steampowered.com/app/2165810/Streets_of_Rogue_2/");
	}

	public void PressedSurveyButton()
	{
		if (this.gc.sessionDataBig.gameLanguage == "russian")
		{
			Application.OpenURL("https://forms.gle/unSATh1hRyEczkidA");
			return;
		}
		if (this.gc.sessionDataBig.gameLanguage == "schinese")
		{
			Application.OpenURL("https://wj.qq.com/s2/12080711/e19a/");
			return;
		}
		Application.OpenURL("https://forms.gle/eRBC8CKx3MethMju6");
	}

	public void PressedNewsletterButton()
	{
		Application.OpenURL("https://tinybuild.us7.list-manage.com/subscribe?u=7c5ba06b8b6710be2a32d1afc&id=e02414faa4");
	}

	public void TextChangedHostName()
	{
		if (this.gc.linuxVersion)
		{
			GameObject.Find("HostNameField").GetComponent<InputField>().text = this.gc.linuxFixString(GameObject.Find("HostNameField").GetComponent<InputField>().text);
		}
		GameObject.Find("HostNameField").GetComponent<InputField>().text = this.gc.steamGog.RemoveBadCharactersFromName(GameObject.Find("HostNameField").GetComponent<InputField>().text);
	}

	public void TextChangedHostPlayerName()
	{
		if (this.gc.linuxVersion)
		{
			GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text = this.gc.linuxFixString(GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text);
		}
		GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text = this.gc.steamGog.RemoveBadCharactersFromName(GameObject.Find("HostPlayerNameField").GetComponent<InputField>().text);
	}

	public void TextChangedHostPassword()
	{
		if (this.gc.linuxVersion)
		{
			GameObject.Find("HostPasswordField").GetComponent<InputField>().text = this.gc.linuxFixString(GameObject.Find("HostPasswordField").GetComponent<InputField>().text);
		}
		GameObject.Find("HostPasswordField").GetComponent<InputField>().text = this.gc.steamGog.RemoveBadCharactersFromName(GameObject.Find("HostPasswordField").GetComponent<InputField>().text);
	}

	public void TextChangedLANPlayerName()
	{
		if (this.gc.linuxVersion)
		{
			GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text = this.gc.linuxFixString(GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text);
		}
		GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text = this.gc.steamGog.RemoveBadCharactersFromName(GameObject.Find("LANPlayerNameField").GetComponent<InputField>().text);
	}

	public void TextChangedPasswordEntry()
	{
		if (this.gc.linuxVersion)
		{
			GameObject.Find("PasswordEntryField").GetComponent<InputField>().text = this.gc.linuxFixString(GameObject.Find("PasswordEntryField").GetComponent<InputField>().text);
		}
		GameObject.Find("PasswordEntryField").GetComponent<InputField>().text = this.gc.steamGog.RemoveBadCharactersFromName(GameObject.Find("PasswordEntryField").GetComponent<InputField>().text);
	}

	public void TextChangedClientName()
	{
		if (this.gc.linuxVersion)
		{
			this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = this.gc.linuxFixString(this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text);
		}
		this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text = this.gc.steamGog.RemoveBadCharactersFromName(this.multiplayerJoinContent.transform.Find("ClientPlayerNameButton").transform.Find("ClientPlayerNameField").GetComponent<InputField>().text);
	}

	public void TextChangedCharacterName()
	{
		if (this.gc.linuxVersion)
		{
			GameObject.Find("CharacterNameField").GetComponent<InputField>().text = this.gc.linuxFixString(GameObject.Find("CharacterNameField").GetComponent<InputField>().text);
		}
		GameObject.Find("CharacterNameField").GetComponent<InputField>().text = this.gc.steamGog.RemoveBadCharactersFromName(GameObject.Find("CharacterNameField").GetComponent<InputField>().text);
	}

	public void TextChangedCharacterDescription()
	{
		if (this.gc.linuxVersion)
		{
			GameObject.Find("CharacterDescriptionField").GetComponent<InputField>().text = this.gc.linuxFixString(GameObject.Find("CharacterDescriptionField").GetComponent<InputField>().text);
		}
		GameObject.Find("CharacterDescriptionField").GetComponent<InputField>().text = this.gc.steamGog.RemoveBadCharactersFromName(GameObject.Find("CharacterDescriptionField").GetComponent<InputField>().text);
	}

	public void GamepadNavigation()
	{
		this.selectionBoxBrightness = Mathf.Sin(6f * this.timePassed) * 40f + this.selectionBoxBrightnessStart;
		this.timePassed += Time.unscaledDeltaTime;
		if (!this.gc.demoMode && (this.feedbackFormGo.activeSelf || this.accessingVirtualKeyboard || !this.logoMenu.finishedAnimation))
		{
			return;
		}
		if (this.controlMapper.isOpen || this.controlMapper2.isOpen)
		{
			this.controlMapperWasJustOpen = true;
			if (this.controlMapperCanvas.Find("Window") != null)
			{
				this.controlMapperWindowWasJustOpen = true;
			}
			else
			{
				this.controlMapperWindowWasJustOpen = false;
			}
			if (this.controlMapper2Canvas.Find("Window") != null)
			{
				this.controlMapper2WindowWasJustOpen = true;
			}
			else
			{
				this.controlMapper2WindowWasJustOpen = false;
			}
		}
		else
		{
			if (this.controlMapperWasJustOpen)
			{
				this.controlMapperJustClosed = true;
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
				if (!this.firstGraphicsSelect.activeSelf)
				{
					this.controlSetup.transform.Find("ControlSetup2").gameObject.SetActive(false);
				}
			}
			this.controlMapperWasJustOpen = false;
		}
		if (Input.GetKey("m") && Input.GetKey("l") && Input.GetKey("i"))
		{
			this.devCheat = true;
		}
		else
		{
			this.devCheat = false;
		}
		if (this.curScrollBar != null)
		{
			if (Input.GetAxis("Mouse ScrollWheel") < 0f)
			{
				if (this.multiplayerJoin.activeSelf || this.campaignMenu.activeSelf || this.chunkPackMenu.activeSelf)
				{
					this.curScrollBar.value = Mathf.Clamp01(this.curScrollBar.value - 30f / (((float)this.matchesGo.Count - 5f) * 30f));
				}
				else
				{
					this.curScrollBar.value = Mathf.Clamp01(this.curScrollBar.value - 40f / ((this.curNumChoices - 8f) * 40f));
				}
			}
			else if (Input.GetAxis("Mouse ScrollWheel") > 0f)
			{
				if (this.multiplayerJoin.activeSelf || this.campaignMenu.activeSelf || this.chunkPackMenu.activeSelf)
				{
					this.curScrollBar.value = Mathf.Clamp01(this.curScrollBar.value + 30f / (((float)this.matchesGo.Count - 5f) * 30f));
				}
				else
				{
					this.curScrollBar.value = Mathf.Clamp01(this.curScrollBar.value + 40f / ((this.curNumChoices - 8f) * 40f));
				}
			}
		}
		bool flag = false;
		if (this.gc.mainGUI.openedCharacterCreation && this.gc.mainGUI.characterCreationScript.agent != null && this.gc.mainGUI.characterCreationScript.agent.controllerType == "Gamepad")
		{
			flag = true;
		}
		if (this.gc.playerAgent.controllerType == "Gamepad" || flag)
		{
			if (!this.screenBlocker.activeSelf && !this.controlMapper.isOpen && !this.controlMapper2.isOpen && !this.controlMapperJustClosed && !this.genericJustClosed && !this.blackScreenCanvasGroup.blocksRaycasts)
			{
				int num = 0;
				if (this.gc.mainGUI.openedCharacterCreation)
				{
					num = this.gc.mainGUI.characterCreationScript.agent.isPlayer;
				}
				if (num == 0 || num == 1)
				{
					if (!this.blockSelect)
					{
						string text = this.gc.playerControl.analogNEWSDir[0];
						if (text == "N")
						{
							this.SelectUp();
						}
						else if (text == "S")
						{
							this.SelectDown();
						}
						else if (text == "E")
						{
							this.SelectRight();
						}
						else if (text == "W")
						{
							this.SelectLeft();
						}
					}
					else if (this.gc.playerControl.GetAnalogNEWS(1) == "None")
					{
						this.blockSelect = false;
					}
				}
				if (((this.gc.playerControl.rewiredPlayer[0].GetButtonDown("UISubmit") || this.gc.playerControl.rewiredPlayer[0].GetButtonDown("MenuJJ")) && (!this.gc.mainGUI.openedCharacterCreation || num == 0 || num == 1)) || (!this.titleScreen && (this.gc.playerControl.rewiredPlayer[1].GetButtonDown("UISubmit") || this.gc.playerControl.rewiredPlayer[1].GetButtonDown("MenuJJ")) && (!this.gc.mainGUI.openedCharacterCreation || num == 0 || num == 2)) || (!this.titleScreen && (this.gc.playerControl.rewiredPlayer[2].GetButtonDown("UISubmit") || this.gc.playerControl.rewiredPlayer[2].GetButtonDown("MenuJJ")) && (!this.gc.mainGUI.openedCharacterCreation || num == 0 || num == 3)) || (!this.titleScreen && (this.gc.playerControl.rewiredPlayer[3].GetButtonDown("UISubmit") || this.gc.playerControl.rewiredPlayer[3].GetButtonDown("MenuJJ")) && (!this.gc.mainGUI.openedCharacterCreation || num == 0 || num == 4)))
				{
					this.SelectButton();
				}
				if (this.gc.consoleVersion && this.titleScreen && !this.gc.dcContent && this.gc.playerControl.rewiredPlayer[0].GetButtonDown("UIExtra2") && this.curSelected != null && (this.curSelected.name == "ResumeGame" || this.curSelected.name == "StartNewGame" || this.curSelected.name == "SettingsButton" || this.curSelected.name == "ReadThisButton" || this.curSelected.name == "GiveFeedback" || this.curSelected.name == "Quit"))
				{
					Debug.Log("Pressed DLC Purchase");
					this.gc.consoleFunctions.BuyDLC();
				}
				if (num == 0 || num == 2)
				{
					if (!this.blockSelect2)
					{
						string text2 = this.gc.playerControl.analogNEWSDir[1];
						if (text2 == "N")
						{
							this.SelectUp();
						}
						else if (text2 == "S")
						{
							this.SelectDown();
						}
						else if (text2 == "E")
						{
							this.SelectRight();
						}
						else if (text2 == "W")
						{
							this.SelectLeft();
						}
					}
					else if (this.gc.playerControl.GetAnalogNEWS(2) == "None")
					{
						this.blockSelect2 = false;
					}
				}
				if (num == 0 || num == 3)
				{
					if (!this.blockSelect3)
					{
						string text3 = this.gc.playerControl.analogNEWSDir[2];
						if (text3 == "N")
						{
							this.SelectUp();
						}
						else if (text3 == "S")
						{
							this.SelectDown();
						}
						else if (text3 == "E")
						{
							this.SelectRight();
						}
						else if (text3 == "W")
						{
							this.SelectLeft();
						}
					}
					else if (this.gc.playerControl.GetAnalogNEWS(3) == "None")
					{
						this.blockSelect3 = false;
					}
				}
				if (num == 0 || num == 4)
				{
					if (!this.blockSelect4)
					{
						string text4 = this.gc.playerControl.analogNEWSDir[3];
						if (text4 == "N")
						{
							this.SelectUp();
						}
						else if (text4 == "S")
						{
							this.SelectDown();
						}
						else if (text4 == "E")
						{
							this.SelectRight();
						}
						else if (text4 == "W")
						{
							this.SelectLeft();
						}
					}
					else if (this.gc.playerControl.GetAnalogNEWS(4) == "None")
					{
						this.blockSelect4 = false;
					}
				}
			}
			if (this.prevSelected != this.curSelected && !this.controlMapper.isOpen && !this.controlMapper2.isOpen && this.curSelected != null)
			{
				this.MousedOverInstructionText(this.curSelected.name);
			}
			this.prevSelected = this.curSelected;
		}
		this.controlMapperJustClosed = false;
	}

	public void SelectDown()
	{
		string text = "";
		string text2 = "";
		if (this.curSelected.name != "DoneButtonCreditsMenu")
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		}
		if (this.curSelected.name.Contains("GameListing"))
		{
			int i = 0;
			while (i < this.matchHelpers.Count)
			{
				if (this.curSelected.gameObject == this.matchHelpers[i].gameObject)
				{
					if (i == this.matchHelpers.Count - 1)
					{
						text = "GoBackButtonMultiplayerJoin";
						text2 = "MultiplayerJoin";
						break;
					}
					this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
					this.curSelected = this.matchHelpers[i + 1].GetComponent<Selectable>();
					float num = (float)this.matchHelpers.Count;
					float num2 = 60f;
					float num3 = 5f;
					float num4 = (float)(i + 1);
					this.curScrollBar.value = Mathf.Clamp01(1f - num2 / ((num - num3) * num2) * (num4 - (num3 / 2f - 1f)));
					text = "GameListing";
					break;
				}
				else
				{
					i++;
				}
			}
		}
		if (this.curSelected.name.Contains("CampaignListing"))
		{
			int j = 0;
			while (j < this.campaignHelpers.Count)
			{
				if (this.curSelected.gameObject == this.campaignHelpers[j].gameObject)
				{
					if (j == this.campaignHelpers.Count - 1)
					{
						text = "GoBackCampaignMenu";
						text2 = "CampaignListings";
						break;
					}
					this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
					this.curSelected = this.campaignHelpers[j + 1].GetComponent<Selectable>();
					float num5 = (float)this.campaignHelpers.Count;
					float num6 = 60f;
					float num7 = 5f;
					float num8 = (float)(j + 1);
					this.curScrollBar.value = Mathf.Clamp01(1f - num6 / ((num5 - num7) * num6) * (num8 - (num7 / 2f - 1f)));
					text = "CampaignListing";
					break;
				}
				else
				{
					j++;
				}
			}
		}
		if (this.curSelected.name.Contains("ChunkPackListing"))
		{
			int k = 0;
			while (k < this.chunkPackHelpers.Count)
			{
				if (this.curSelected.gameObject == this.chunkPackHelpers[k].gameObject)
				{
					if (k == this.chunkPackHelpers.Count - 1)
					{
						if (this.customContentFromMultiplayer)
						{
							text = "ChunkPackModeButton";
						}
						else
						{
							text = "StartChunkPackGame";
						}
						text2 = "ChunkPackListings";
						break;
					}
					this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
					this.curSelected = this.chunkPackHelpers[k + 1].GetComponent<Selectable>();
					float num9 = (float)this.chunkPackHelpers.Count;
					float num10 = 60f;
					float num11 = 5f;
					float num12 = (float)(k + 1);
					this.curScrollBar.value = Mathf.Clamp01(1f - num10 / ((num9 - num11) * num10) * (num12 - (num11 / 2f - 1f)));
					text = "ChunkPackListing";
					break;
				}
				else
				{
					k++;
				}
			}
		}
		string name = this.curSelected.name;
		if (name != null)
		{
			uint num13 = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num13 <= 2129296824U)
			{
				if (num13 <= 970930779U)
				{
					if (num13 <= 552047016U)
					{
						if (num13 <= 275344288U)
						{
							if (num13 <= 174817312U)
							{
								if (num13 <= 97641758U)
								{
									if (num13 != 14086032U)
									{
										if (num13 == 97641758U)
										{
											if (name == "TrackpadModeButton")
											{
												text = "ButtonImagesG1Button";
												text2 = "ControlSetup";
											}
										}
									}
									else if (name == "ChunkPackModeButton")
									{
										text = "GoBackChunkPackMenu";
										text2 = "ChunkPackListings";
									}
								}
								else if (num13 != 104815668U)
								{
									if (num13 != 108336954U)
									{
										if (num13 == 174817312U)
										{
											if (name == "Speed")
											{
												text = "Strength";
												text2 = "CharacterCreationAttributes";
											}
										}
									}
									else if (name == "SoftwareCursorButton")
									{
										text = "ResetDefaultsButtonGraphics";
										text2 = "Graphics";
									}
								}
								else if (name == "PlayerNumButton")
								{
									text = "ControllerTypeButton";
									text2 = "ControlSetup";
								}
							}
							else if (num13 <= 211358184U)
							{
								if (num13 != 198460128U)
								{
									if (num13 != 200234906U)
									{
										if (num13 == 211358184U)
										{
											if (name == "ChangeSaveSlotButton")
											{
												text = "DeleteSaveDataButton";
												text2 = "Gameplay";
											}
										}
									}
									else if (name == "StartHostMatchButton")
									{
										text = "GoBackButtonMultiplayerHost";
										text2 = "MultiplayerHost";
									}
								}
								else if (name == "KeySelectDown")
								{
									text = "KeySelectLeft";
									text2 = "Gamepad";
								}
							}
							else if (num13 != 230025659U)
							{
								if (num13 != 256883013U)
								{
									if (num13 == 275344288U)
									{
										if (name == "GoBackButtonMultiplayerJoin")
										{
											if (this.gc.freeVersion)
											{
												text = "ClientPlayerNameButton";
											}
											else if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
											{
												text = "RegionButton";
											}
											else if (this.gc.switchVersion || this.forNow)
											{
												text = "FilterButton";
											}
											else if (this.gc.usingGalaxy)
											{
												text = "FilterButton";
											}
											else
											{
												text = "RegionButton";
											}
											text2 = "MultiplayerJoin";
										}
									}
								}
								else if (name == "PvpButton")
								{
									text = "EndLevelTimerButton";
									text2 = "Gameplay";
								}
							}
							else if (name == "HomeBaseButton")
							{
								text = "MultiplayerMenuButton";
								text2 = "GameStartMenu";
							}
						}
						else if (num13 <= 416569228U)
						{
							if (num13 <= 289142241U)
							{
								if (num13 != 282896777U)
								{
									if (num13 == 289142241U)
									{
										if (name == "ResetDefaultsButtonTwitch")
										{
											text = "DoneButtonTwitch";
											text2 = "Twitch";
										}
									}
								}
								else if (name == "GoBackCampaignMenu")
								{
									text = "CampaignBrowserTop";
									text2 = "CampaignListings";
								}
							}
							else if (num13 != 331057638U)
							{
								if (num13 != 341805292U)
								{
									if (num13 == 416569228U)
									{
										if (name == "LevelLANButton")
										{
											text = "StartLANHostButton";
											text2 = "MultiplayerLAN";
										}
									}
								}
								else if (name == "CameraSpeedKeyboardButton")
								{
									text = "CameraSpeedG1Button";
									text2 = "ControlSetup";
								}
							}
							else if (name == "DamageNumbersButton")
							{
								text = "ObjectGlowButton";
								text2 = "Gameplay";
							}
						}
						else if (num13 <= 485187839U)
						{
							if (num13 != 426317958U)
							{
								if (num13 != 431456459U)
								{
									if (num13 == 485187839U)
									{
										if (name == "LoadCampaignButton")
										{
											text = "LoadChunkPackButton";
											text2 = "CustomContentMenu";
										}
									}
								}
								else if (name == "CameraSpeedG3Button")
								{
									text = "VibrationG3Button";
									text2 = "ControlSetup";
								}
							}
							else if (name == "MultiplayerLANButton")
							{
								text = "MultCustomContentMenuButton";
								text2 = "MultiplayerMenu";
							}
						}
						else if (num13 != 518515303U)
						{
							if (num13 != 537642977U)
							{
								if (num13 == 552047016U)
								{
									if (name == "KeyAttack")
									{
										text = "KeyCancel";
										text2 = "Gamepad";
									}
								}
							}
							else if (name == "StartButton4")
							{
								text = "StartBackButton";
								text2 = "CharacterSelect";
							}
						}
						else if (name == "ObjectGlowButton")
						{
							text = "ShowPlayerIdentifierButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 <= 760492055U)
					{
						if (num13 <= 652791872U)
						{
							if (num13 <= 554420596U)
							{
								if (num13 != 553448567U)
								{
									if (num13 == 554420596U)
									{
										if (name == "StartButton3")
										{
											text = "StartButton4";
											text2 = "CharacterSelect";
										}
									}
								}
								else if (name == "LevelHostButton")
								{
									text = "StartHostMatchButton";
									text2 = "MultiplayerHost";
								}
							}
							else if (num13 != 571198215U)
							{
								if (num13 != 575292758U)
								{
									if (num13 == 652791872U)
									{
										if (name == "ButtonImagesG4Button")
										{
											text = "ResetDefaultsButtonControlSetup";
											text2 = "ControlSetup";
										}
									}
								}
								else if (name == "MultiplayerSettingsButton")
								{
									text = "GoBackButtonMultiplayerMenu";
									text2 = "MultiplayerMenu";
								}
							}
							else if (name == "StartButton2")
							{
								if (this.gc.freeVersion)
								{
									text = "StartBackButton";
								}
								else
								{
									text = "StartButton3";
								}
								text2 = "CharacterSelect";
							}
						}
						else if (num13 <= 717852999U)
						{
							if (num13 != 666998846U)
							{
								if (num13 != 716395086U)
								{
									if (num13 == 717852999U)
									{
										if (name == "MonitorNumButton")
										{
											if (this.firstGraphicsSelect.activeSelf)
											{
												text = "DoneButtonGraphics";
												text2 = "FirstGraphics";
											}
											else
											{
												text = "LightingButton";
												text2 = "Graphics";
											}
										}
									}
								}
								else if (name == "KeySelectRight")
								{
									text = "KeySelectNext";
									text2 = "Gamepad";
								}
							}
							else if (name == "ButtonImagesG2Button")
							{
								text = "CameraSpeedG3Button";
								text2 = "ControlSetup";
							}
						}
						else if (num13 != 724431748U)
						{
							if (num13 != 745975525U)
							{
								if (num13 == 760492055U)
								{
									if (name == "BloodButton")
									{
										if (this.gc.consoleVersion)
										{
											text = "FontSelectionButton";
										}
										else
										{
											text = "ProfanityFilterButton";
										}
										text2 = "Gameplay";
									}
								}
							}
							else if (name == "StartLANClientButton")
							{
								text = "GoBackButtonMultiplayerLAN";
								text2 = "MultiplayerLAN";
							}
						}
						else if (name == "QuickStartButton")
						{
							text = "HomeBaseButton";
							text2 = "GameStartMenu";
						}
					}
					else if (num13 <= 865888232U)
					{
						if (num13 <= 808211682U)
						{
							if (num13 != 781531799U)
							{
								if (num13 != 805508236U)
								{
									if (num13 == 808211682U)
									{
										if (name == "ShowPlayerIdentifierButton")
										{
											text = "ShowNPCIdentifierButton";
											text2 = "Gameplay";
										}
									}
								}
								else if (name == "FullScreenButton")
								{
									text = "MonitorNumButton";
									if (this.firstGraphicsSelect.activeSelf)
									{
										text2 = "FirstGraphics";
									}
									else
									{
										text2 = "Graphics";
									}
								}
							}
							else if (name == "GoBackButtonMultiplayerMenu")
							{
								text = "MultiplayerHostButton";
								text2 = "MultiplayerMenu";
							}
						}
						else if (num13 != 818053421U)
						{
							if (num13 != 828885775U)
							{
								if (num13 == 865888232U)
								{
									if (name == "DoneButtonGraphics")
									{
										if (this.firstGraphicsSelect.activeSelf)
										{
											text = "ControlBindingsButton";
											text2 = "FirstGraphics";
										}
										else
										{
											text = "ResolutionButton";
											text2 = "Graphics";
											this.curScrollBar.value = 1f;
										}
									}
								}
							}
							else if (name == "SkinColor")
							{
								text = "LegsColor";
								text2 = "CharacterCreationAppearance";
							}
						}
						else if (name == "StartButtonGameType")
						{
							text = "StartButtonGameType2";
							text2 = "GameTypeSelect";
						}
					}
					else if (num13 <= 903242110U)
					{
						if (num13 != 866762279U)
						{
							if (num13 != 867792711U)
							{
								if (num13 == 903242110U)
								{
									if (name == "MultCustomContentMenuButton")
									{
										text = "GoBackButtonMultiplayerMenu";
										text2 = "MultiplayerMenu";
									}
								}
							}
							else if (name == "RefreshGamesButton")
							{
								text = "GameBrowserTop";
								text2 = "MultiplayerJoin";
							}
						}
						else if (name == "KeyStats")
						{
							text = "DoneButtonControlSetup";
							text2 = "ControlSetup";
						}
					}
					else if (num13 != 904627170U)
					{
						if (num13 != 968434477U)
						{
							if (num13 == 970930779U)
							{
								if (name == "DoneButtonControlSetup")
								{
									if (this.gc.consoleVersion)
									{
										text = "ControlSetup3Button";
									}
									else
									{
										text = "ControllerTypeButton";
									}
									text2 = "ControlSetup";
									this.curScrollBar.value = 1f;
								}
							}
						}
						else if (name == "KeySelectNext")
						{
							text = "KeySelectPrev";
							text2 = "Gamepad";
						}
					}
					else if (name == "VibrationG4Button")
					{
						text = "ResetDefaultsButtonControlSetup";
						text2 = "ControlSetup";
					}
				}
				else if (num13 <= 1414124761U)
				{
					if (num13 <= 1123236197U)
					{
						if (num13 <= 998067293U)
						{
							if (num13 <= 975451603U)
							{
								if (num13 != 971800864U)
								{
									if (num13 == 975451603U)
									{
										if (name == "ButtonImagesG1Button")
										{
											text = "CameraSpeedKeyboardButton";
											text2 = "ControlSetup";
										}
									}
								}
								else if (name == "ClientPlayerNameButton")
								{
									if (this.gc.freeVersion)
									{
										text = "RegionButton";
									}
									else
									{
										text = "FilterButton";
									}
									text2 = "MultiplayerJoin";
								}
							}
							else if (num13 != 977956807U)
							{
								if (num13 != 981788974U)
								{
									if (num13 == 998067293U)
									{
										if (name == "LightingButton")
										{
											text = "VSyncButton";
											text2 = "Graphics";
										}
									}
								}
								else if (name == "GoBackButtonDailyRun")
								{
									text = "StartDailyRunButton";
									text2 = "DailyRun";
								}
							}
							else if (name == "DailyRunButton")
							{
								if (this.gc.consoleVersion || this.gc.demoMode)
								{
									text = "GoBackButtonGameStartMenu";
								}
								else
								{
									text = "CustomContentMenuButton";
								}
								text2 = "GameStartMenu";
							}
						}
						else if (num13 <= 1008259114U)
						{
							if (num13 != 1000499801U)
							{
								if (num13 != 1007895491U)
								{
									if (num13 == 1008259114U)
									{
										if (name == "EyesColor")
										{
											text = "StartingHeadPiece";
											text2 = "CharacterCreationAppearance";
										}
									}
								}
								else if (name == "ControlSetupButton")
								{
									if (this.gc.consoleVersion)
									{
										text = "AudioButton";
									}
									else
									{
										text = "GraphicsButton";
									}
									text2 = "Settings";
								}
							}
							else if (name == "HostPlayerNameButton")
							{
								text = "HostPasswordButton";
								text2 = "MultiplayerHost";
							}
						}
						else if (num13 != 1074483388U)
						{
							if (num13 != 1088421257U)
							{
								if (num13 == 1123236197U)
								{
									if (name == "ButtonImagesG3Button")
									{
										text = "CameraSpeedG4Button";
										text2 = "ControlSetup";
									}
								}
							}
							else if (name == "ProfanityFilterButton")
							{
								text = "AlienFXButton";
								text2 = "Gameplay";
							}
						}
						else if (name == "SettingsButton")
						{
							if (this.gc.chineseVersion)
							{
								text = "ReadThisButton";
							}
							else
							{
								text = "ReadThisButton";
							}
							text2 = "Home";
						}
					}
					else if (num13 <= 1186588721U)
					{
						if (num13 <= 1137421274U)
						{
							if (num13 != 1124194435U)
							{
								if (num13 == 1137421274U)
								{
									if (name == "TwitchRewardsButton")
									{
										text = "ResetDefaultsButtonTwitch";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "AutoAimButton")
							{
								text = "AutoSortInventoryButton";
								text2 = "Gameplay";
							}
						}
						else if (num13 != 1147545235U)
						{
							if (num13 != 1150364007U)
							{
								if (num13 == 1186588721U)
								{
									if (name == "FrenchButton")
									{
										text = "KoreanButton";
										text2 = "Languages";
									}
								}
							}
							else if (name == "AutoEquipWeaponsButton")
							{
								text = "PvpButton";
								text2 = "Gameplay";
							}
						}
						else if (name == "GoBackButtonMultiplayerLAN")
						{
							text = "LANPlayerNameButton";
							text2 = "MultiplayerLAN";
						}
					}
					else if (num13 <= 1341463199U)
					{
						if (num13 != 1262802929U)
						{
							if (num13 != 1297289354U)
							{
								if (num13 == 1341463199U)
								{
									if (name == "ResolutionButton")
									{
										text = "FullScreenButton";
										if (this.firstGraphicsSelect.activeSelf)
										{
											text2 = "FirstGraphics";
										}
										else
										{
											text2 = "Graphics";
										}
									}
								}
							}
							else if (name == "CameraSpeedG4Button")
							{
								text = "VibrationG4Button";
								text2 = "ControlSetup";
							}
						}
						else if (name == "KeyUseHealth")
						{
							text = "KeyInventory";
							text2 = "Gamepad";
						}
					}
					else if (num13 != 1375049447U)
					{
						if (num13 != 1396878979U)
						{
							if (num13 == 1414124761U)
							{
								if (name == "LANHostPortButton")
								{
									text = "LevelLANButton";
									text2 = "MultiplayerLAN";
								}
							}
						}
						else if (name == "TimerOnButton")
						{
							text = "MinimapButton";
							text2 = "Gameplay";
						}
					}
					else if (name == "StartChunkPackGame")
					{
						text = "ChunkPackModeButton";
						text2 = "ChunkPackListings";
					}
				}
				else if (num13 <= 1685348939U)
				{
					if (num13 <= 1547478332U)
					{
						if (num13 <= 1474587545U)
						{
							if (num13 != 1447535157U)
							{
								if (num13 == 1474587545U)
								{
									if (name == "KeySelectUp")
									{
										text = "KeySelectDown";
										text2 = "Gamepad";
									}
								}
							}
							else if (name == "KeySelectLeft")
							{
								text = "KeySelectRight";
								text2 = "Gamepad";
							}
						}
						else if (num13 != 1496202877U)
						{
							if (num13 != 1502851619U)
							{
								if (num13 == 1547478332U)
								{
									if (name == "GraphicsButton")
									{
										text = "AudioButton";
										text2 = "Settings";
									}
								}
							}
							else if (name == "EnglishButton")
							{
								text = "ChineseButton";
								text2 = "Languages";
							}
						}
						else if (name == "ControllerTypeButton")
						{
							text = "ControlSetup2Button";
							text2 = "ControlSetup";
						}
					}
					else if (num13 <= 1600691649U)
					{
						if (num13 != 1566879930U)
						{
							if (num13 != 1582156543U)
							{
								if (num13 == 1600691649U)
								{
									if (name == "KeySelectPrev")
									{
										text = "KeyMenuJ";
										text2 = "Gamepad";
									}
								}
							}
							else if (name == "FourPlayerCameraButton")
							{
								text = "DamageNumbersButton";
								text2 = "Gameplay";
							}
						}
						else if (name == "AlienFXButton")
						{
							text = "FontSelectionButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 != 1651908196U)
					{
						if (num13 != 1658594425U)
						{
							if (num13 == 1685348939U)
							{
								if (name == "TwitchOnButton")
								{
									text = "TwitchNameButton";
									text2 = "Twitch";
								}
							}
						}
						else if (name == "TwitchLevelFeelingsButton")
						{
							text = "TwitchRewardsButton";
							text2 = "Twitch";
						}
					}
					else if (name == "LevelEditorButton")
					{
						text = "GoBackButtonCustomContentMenu";
						text2 = "CustomContentMenu";
					}
				}
				else if (num13 <= 1911918438U)
				{
					if (num13 <= 1805754489U)
					{
						if (num13 != 1764697546U)
						{
							if (num13 != 1775436520U)
							{
								if (num13 == 1805754489U)
								{
									if (name == "DoneButtonAudio")
									{
										text = "MusicVolumeButton";
										text2 = "Audio";
									}
								}
							}
							else if (name == "ResumeGame")
							{
								if (this.gc.levelType == "HomeBase" || !this.gc.serverPlayer || this.gc.questNotification.gameIsOver || this.gc.finishedLevel || this.gc.levelEditing)
								{
									text = "SettingsButton";
								}
								else
								{
									text = "StartNewGame";
								}
								text2 = "Home";
							}
						}
						else if (name == "AutoSortInventoryButton")
						{
							text = "AutoEquipWeaponsButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 != 1814357638U)
					{
						if (num13 != 1827041476U)
						{
							if (num13 == 1911918438U)
							{
								if (name == "RussianButton")
								{
									text = "FrenchButton";
									text2 = "Languages";
								}
							}
						}
						else if (name == "Accuracy")
						{
							text = "Endurance";
							text2 = "CharacterCreationAttributes";
						}
					}
					else if (name == "LANPlayerNameButton")
					{
						text = "LANHostPortButton";
						text2 = "MultiplayerLAN";
					}
				}
				else if (num13 <= 2000630823U)
				{
					if (num13 != 1953463430U)
					{
						if (num13 != 1992677588U)
						{
							if (num13 == 2000630823U)
							{
								if (name == "FilterButton")
								{
									if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
									{
										text = "RefreshGamesButton";
									}
									else if (this.gc.usingGalaxy)
									{
										text = "MultFilterSpecific";
									}
									else
									{
										text = "RefreshGamesButton";
									}
									text2 = "MultiplayerJoin";
								}
							}
						}
						else if (name == "CustomContentMenuButton")
						{
							text = "GoBackButtonGameStartMenu";
							text2 = "GameStartMenu";
						}
					}
					else if (name == "VSyncButton")
					{
						text = "SoftwareCursorButton";
						text2 = "Graphics";
					}
				}
				else if (num13 != 2099745109U)
				{
					if (num13 != 2122534206U)
					{
						if (num13 == 2129296824U)
						{
							if (name == "ResetDefaultsButtonControlSetup")
							{
								text = "DoneButtonControlSetup";
								text2 = "ControlSetup";
							}
						}
					}
					else if (name == "FontSelectionButton")
					{
						text = "CoopCameraButton";
						text2 = "Gameplay";
					}
				}
				else if (name == "DoneButtonGameplay")
				{
					text = "ScreenShakeButton";
					text2 = "Gameplay";
					this.curScrollBar.value = 1f;
				}
			}
			else if (num13 <= 3248520825U)
			{
				if (num13 <= 2754621195U)
				{
					if (num13 <= 2532811085U)
					{
						if (num13 <= 2353891288U)
						{
							if (num13 <= 2250338118U)
							{
								if (num13 != 2249787657U)
								{
									if (num13 == 2250338118U)
									{
										if (name == "Endurance")
										{
											text = "Speed";
											text2 = "CharacterCreationAttributes";
										}
									}
								}
								else if (name == "TwitchChannelButton")
								{
									text = "TwitchOAuthButton";
									text2 = "Twitch";
								}
							}
							else if (num13 != 2303352797U)
							{
								if (num13 != 2317191019U)
								{
									if (num13 == 2353891288U)
									{
										if (name == "MultiplayerMenuButton")
										{
											text = "DailyRunButton";
											text2 = "GameStartMenu";
										}
									}
								}
								else if (name == "FanTranslationsOnButton")
								{
									text = "DoneButtonLanguages";
									text2 = "Languages";
								}
							}
							else if (name == "BodyType")
							{
								text = "BodyColor";
								text2 = "CharacterCreationAppearance";
							}
						}
						else if (num13 <= 2444304211U)
						{
							if (num13 != 2421891546U)
							{
								if (num13 != 2432929642U)
								{
									if (num13 == 2444304211U)
									{
										if (name == "LegsColor")
										{
											text = "EyesType";
											text2 = "CharacterCreationAppearance";
										}
									}
								}
								else if (name == "DoneButtonCreditsMenu")
								{
									this.curScrollBar.value = Mathf.Clamp01(this.curScrollBar.value - 40f / ((this.curNumChoices - 8f) * 40f));
								}
							}
							else if (name == "CharacterDescription")
							{
								text = "CharacterName";
								text2 = "CharacterCreationBasicDetails";
							}
						}
						else if (num13 != 2450603808U)
						{
							if (num13 != 2488327516U)
							{
								if (num13 == 2532811085U)
								{
									if (name == "TwitchOAuthButton")
									{
										text = "TwitchVoteDurationButton";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "Randomize")
							{
								text = "BodyType";
								text2 = "CharacterCreationAppearance";
							}
						}
						else if (name == "MinimapButton")
						{
							text = "AutoAimButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 <= 2608180732U)
					{
						if (num13 <= 2578947817U)
						{
							if (num13 != 2558937757U)
							{
								if (num13 == 2578947817U)
								{
									if (name == "LANClientAddressButton")
									{
										text = "LANClientPortButton";
										text2 = "MultiplayerLAN";
									}
								}
							}
							else if (name == "CameraSpeedG1Button")
							{
								text = "VibrationG1Button";
								text2 = "ControlSetup";
							}
						}
						else if (num13 != 2582955467U)
						{
							if (num13 != 2599024391U)
							{
								if (num13 == 2608180732U)
								{
									if (name == "ChineseButton")
									{
										text = "GermanButton";
										text2 = "Languages";
									}
								}
							}
							else if (name == "KeyQuests")
							{
								text = "KeyStats";
								text2 = "Gamepad";
							}
						}
						else if (name == "DailyRunLeaderboardsButton")
						{
							text = "GoBackButtonDailyRun";
							text2 = "DailyRun";
						}
					}
					else if (num13 <= 2680989747U)
					{
						if (num13 != 2609036161U)
						{
							if (num13 != 2632266888U)
							{
								if (num13 == 2680989747U)
								{
									if (name == "MultiplayerJoinButton")
									{
										if (this.gc.consoleVersion)
										{
											text = "GoBackButtonMultiplayerMenu";
										}
										else
										{
											text = "MultiplayerLANButton";
										}
										text2 = "MultiplayerMenu";
									}
								}
							}
							else if (name == "BodyColor")
							{
								text = "HairType";
								text2 = "CharacterCreationAppearance";
							}
						}
						else if (name == "GameplayButton")
						{
							text = "ControlSetupButton";
							text2 = "Settings";
						}
					}
					else if (num13 != 2725489893U)
					{
						if (num13 != 2727662140U)
						{
							if (num13 == 2754621195U)
							{
								if (name == "KeyMenuJ")
								{
									text = "DoneButtonControlSetup";
									text2 = "ControlSetup";
								}
							}
						}
						else if (name == "HairColor")
						{
							text = "FacialHair";
							text2 = "CharacterCreationAppearance";
						}
					}
					else if (name == "StartDailyRunButton")
					{
						text = "GoBackButtonDailyRun";
						text2 = "DailyRun";
					}
				}
				else if (num13 <= 3075642492U)
				{
					if (num13 <= 2837665157U)
					{
						if (num13 <= 2790108671U)
						{
							if (num13 != 2787958500U)
							{
								if (num13 == 2790108671U)
								{
									if (name == "TwitchTraitsButton")
									{
										text = "TwitchLevelFeelingsButton";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "CameraSpeedG2Button")
							{
								text = "VibrationG2Button";
								text2 = "ControlSetup";
							}
						}
						else if (num13 != 2810198358U)
						{
							if (num13 != 2815892364U)
							{
								if (num13 == 2837665157U)
								{
									if (name == "TwitchNameButton")
									{
										text = "TwitchChannelButton";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "StartBackButton")
							{
								text = "StartButton";
								text2 = "CharacterSelect";
							}
						}
						else if (name == "StartBackButtonGameType")
						{
							text = "StartButtonGameType";
							text2 = "GameTypeSelect";
						}
					}
					else if (num13 <= 2981884079U)
					{
						if (num13 != 2844366159U)
						{
							if (num13 != 2912455995U)
							{
								if (num13 == 2981884079U)
								{
									if (name == "StartingHeadPiece")
									{
										text = "Randomize";
										text2 = "CharacterCreationAppearance";
									}
								}
							}
							else if (name == "SlowMotionMenus1PButton")
							{
								text = "SlowMotionCinematic1PButton";
								text2 = "Gameplay";
							}
						}
						else if (name == "DeleteSaveDataButton")
						{
							text = "ResetDefaultsButtonGameplay";
							text2 = "Gameplay";
						}
					}
					else if (num13 != 3070309326U)
					{
						if (num13 != 3074110617U)
						{
							if (num13 == 3075642492U)
							{
								if (name == "LANClientPortButton")
								{
									text = "StartLANClientButton";
									text2 = "MultiplayerLAN";
								}
							}
						}
						else if (name == "ResumeHostMatchButton")
						{
							text = "GoBackButtonMultiplayerHost";
							text2 = "MultiplayerHost";
						}
					}
					else if (name == "KeyCancel")
					{
						text = "KeyInteract";
						text2 = "Gamepad";
					}
				}
				else if (num13 <= 3165801320U)
				{
					if (num13 <= 3134539590U)
					{
						if (num13 != 3077685259U)
						{
							if (num13 != 3114318773U)
							{
								if (num13 == 3134539590U)
								{
									if (name == "MusicVolumeButton")
									{
										text = "SFXVolumeButton";
										text2 = "Audio";
									}
								}
							}
							else if (name == "VibrationG1Button")
							{
								text = "CameraSpeedG2Button";
								text2 = "ControlSetup";
							}
						}
						else if (name == "GoBackChunkPackMenu")
						{
							text = "ChunkPackBrowserTop";
							text2 = "ChunkPackListings";
						}
					}
					else if (num13 != 3135588882U)
					{
						if (num13 != 3143236859U)
						{
							if (num13 == 3165801320U)
							{
								if (name == "DoneButtonSettings")
								{
									text = "GameplayButton";
									text2 = "Settings";
								}
							}
						}
						else if (name == "FreezeFrameButton")
						{
							if (this.gc.chineseVersion)
							{
								text = "ProfanityFilterButton";
							}
							else
							{
								text = "BloodButton";
							}
							text2 = "Gameplay";
						}
					}
					else if (name == "TwitchButton")
					{
						text = "LanguagesButton";
						text2 = "Settings";
					}
				}
				else if (num13 <= 3224708076U)
				{
					if (num13 != 3168857208U)
					{
						if (num13 != 3202019202U)
						{
							if (num13 == 3224708076U)
							{
								if (name == "LanguagesButton")
								{
									text = "DoneButtonSettings";
									text2 = "Settings";
								}
							}
						}
						else if (name == "ResetDefaultsButtonGameplay")
						{
							text = "DoneButtonGameplay";
							text2 = "Gameplay";
						}
					}
					else if (name == "DoneButtonLanguages")
					{
						text = "EnglishButton";
						text2 = "Languages";
						this.curScrollBar.value = 1f;
					}
				}
				else if (num13 != 3233988611U)
				{
					if (num13 != 3247783859U)
					{
						if (num13 == 3248520825U)
						{
							if (name == "FacialHair")
							{
								text = "SkinColor";
								text2 = "CharacterCreationAppearance";
							}
						}
					}
					else if (name == "GiveFeedback")
					{
						if (this.gc.consoleVersion)
						{
							if (this.titleScreen && this.gc.xboxVersion)
							{
								if ((this.titleScreen || this.gc.demoMode) && !this.canResumeSavedGame)
								{
									text = "StartNewGame";
								}
								else
								{
									text = "ResumeGame";
								}
							}
							else if ((this.titleScreen || this.gc.demoMode) && !this.canResumeSavedGame)
							{
								text = "StartNewGame";
							}
							else
							{
								text = "ResumeGame";
							}
						}
						else
						{
							text = "Quit";
						}
						text2 = "Home";
					}
				}
				else if (name == "SpanishButton")
				{
					text = "BrazilianButton";
					text2 = "Languages";
				}
			}
			else if (num13 <= 3712809021U)
			{
				if (num13 <= 3480861574U)
				{
					if (num13 <= 3368502698U)
					{
						if (num13 <= 3297344824U)
						{
							if (num13 != 3272233628U)
							{
								if (num13 == 3297344824U)
								{
									if (name == "KeyInventory")
									{
										text = "KeyQuests";
										text2 = "Gamepad";
									}
								}
							}
							else if (name == "ResetDefaultsButtonAudio")
							{
								text = "DoneButtonAudio";
								text2 = "Audio";
							}
						}
						else if (num13 != 3350451030U)
						{
							if (num13 != 3355756801U)
							{
								if (num13 == 3368502698U)
								{
									if (name == "DoneButtonTwitch")
									{
										text = "TwitchOnButton";
										text2 = "Twitch";
										this.curScrollBar.value = 1f;
									}
								}
							}
							else if (name == "MultiplayerHostButton")
							{
								text = "MultiplayerJoinButton";
								text2 = "MultiplayerMenu";
							}
						}
						else if (name == "Quit")
						{
							if ((this.titleScreen || this.gc.demoMode) && !this.canResumeSavedGame)
							{
								text = "StartNewGame";
							}
							else
							{
								text = "ResumeGame";
							}
							text2 = "Home";
						}
					}
					else if (num13 <= 3434380876U)
					{
						if (num13 != 3387553777U)
						{
							if (num13 != 3421893605U)
							{
								if (num13 == 3434380876U)
								{
									if (name == "ShowNPCIdentifierButton")
									{
										text = "TimerOnButton";
										text2 = "Gameplay";
									}
								}
							}
							else if (name == "ScreenShakeButton")
							{
								text = "FreezeFrameButton";
								text2 = "Gameplay";
							}
						}
						else if (name == "HairType")
						{
							text = "HairColor";
							text2 = "CharacterCreationAppearance";
						}
					}
					else if (num13 != 3435605269U)
					{
						if (num13 != 3456502248U)
						{
							if (num13 == 3480861574U)
							{
								if (name == "HostPasswordButton")
								{
									text = "PlayerLimitButton";
									text2 = "MultiplayerHost";
								}
							}
						}
						else if (name == "StartLANHostButton")
						{
							text = "LANClientAddressButton";
							text2 = "MultiplayerLAN";
						}
					}
					else if (name == "ReadThisButton")
					{
						if (this.gc.chineseVersion)
						{
							text = "Quit";
						}
						else if (this.gc.consoleVersion)
						{
							if (this.titleScreen && this.gc.xboxVersion)
							{
								text = "GiveFeedback";
							}
							else if ((this.titleScreen || this.gc.demoMode) && !this.canResumeSavedGame)
							{
								text = "StartNewGame";
							}
							else
							{
								text = "ResumeGame";
							}
						}
						else if (this.gc.demoMode)
						{
							text = "StartNewGame";
						}
						else
						{
							text = "GiveFeedback";
						}
						text2 = "Home";
					}
				}
				else if (num13 <= 3614746196U)
				{
					if (num13 <= 3538461367U)
					{
						if (num13 != 3492281833U)
						{
							if (num13 == 3538461367U)
							{
								if (name == "LoadChunkPackButton")
								{
									text = "LevelEditorButton";
									text2 = "CustomContentMenu";
								}
							}
						}
						else if (name == "BrazilianButton")
						{
							text = "RussianButton";
							text2 = "Languages";
						}
					}
					else if (num13 != 3569845686U)
					{
						if (num13 != 3596873279U)
						{
							if (num13 == 3614746196U)
							{
								if (name == "SoundWhenUnfocusedButton")
								{
									text = "ResetDefaultsButtonAudio";
									text2 = "Audio";
								}
							}
						}
						else if (name == "ResumeLANHostButton")
						{
							text = "LANClientAddressButton";
							text2 = "MultiplayerLAN";
						}
					}
					else if (name == "BorderlessWindowButton")
					{
						text = "ResetDefaultsButtonGraphics";
						text2 = "Graphics";
					}
				}
				else if (num13 <= 3695194284U)
				{
					if (num13 != 3646114723U)
					{
						if (num13 != 3662480336U)
						{
							if (num13 == 3695194284U)
							{
								if (name == "ControlSetup3Button")
								{
									if (this.gc.consoleVersion)
									{
										text = "CameraSpeedG1Button";
									}
									else
									{
										text = "TrackpadModeButton";
									}
									text2 = "ControlSetup";
								}
							}
						}
						else if (name == "Strength")
						{
							text = "Accuracy";
							text2 = "CharacterCreationAttributes";
						}
					}
					else if (name == "VibrationG3Button")
					{
						text = "CameraSpeedG4Button";
						text2 = "ControlSetup";
					}
				}
				else if (num13 != 3702818845U)
				{
					if (num13 != 3708622878U)
					{
						if (num13 == 3712809021U)
						{
							if (name == "EndLevelTimerButton")
							{
								text = "SlowMotionMenus1PButton";
								text2 = "Gameplay";
							}
						}
					}
					else if (name == "SFXVolumeButton")
					{
						if (this.gc.consoleVersion)
						{
							text = "ResetDefaultsButtonAudio";
						}
						else
						{
							text = "SoundWhenUnfocusedButton";
						}
						text2 = "Audio";
					}
				}
				else if (name == "MultFilterSpecific")
				{
					if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
					{
						text = "FilterButton";
					}
					else
					{
						text = "RefreshGamesButton";
					}
					text2 = "MultiplayerJoin";
				}
			}
			else if (num13 <= 4089097703U)
			{
				if (num13 <= 3844944978U)
				{
					if (num13 <= 3778102221U)
					{
						if (num13 != 3718440122U)
						{
							if (num13 == 3778102221U)
							{
								if (name == "StartButtonGameType2")
								{
									text = "StartBackButtonGameType";
									text2 = "GameTypeSelect";
								}
							}
						}
						else if (name == "TwitchVoteDurationButton")
						{
							text = "TwitchTraitsButton";
							text2 = "Twitch";
						}
					}
					else if (num13 != 3801575625U)
					{
						if (num13 != 3843694468U)
						{
							if (num13 == 3844944978U)
							{
								if (name == "KeyInteract")
								{
									text = "KeyUseHealth";
									text2 = "Gamepad";
								}
							}
						}
						else if (name == "ControlBindingsButton")
						{
							text = "ResolutionButton";
							text2 = "FirstGraphics";
						}
					}
					else if (name == "RegionButton")
					{
						if (this.gc.freeVersion)
						{
							text = "RefreshGamesButton";
						}
						else if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
						{
							text = "MultFilterSpecific";
						}
						else
						{
							text = "FilterButton";
						}
						text2 = "MultiplayerJoin";
					}
				}
				else if (num13 <= 3931490575U)
				{
					if (num13 != 3912850003U)
					{
						if (num13 != 3928422421U)
						{
							if (num13 == 3931490575U)
							{
								if (name == "StartButton")
								{
									text = "StartButton2";
									text2 = "CharacterSelect";
								}
							}
						}
						else if (name == "StartNewGame")
						{
							text = "SettingsButton";
							text2 = "Home";
						}
					}
					else if (name == "ControlSetup2Button")
					{
						text = "ControlSetup3Button";
						text2 = "ControlSetup";
					}
				}
				else if (num13 != 4030737619U)
				{
					if (num13 != 4054151883U)
					{
						if (num13 == 4089097703U)
						{
							if (name == "CoopCameraButton")
							{
								text = "FourPlayerCameraButton";
								text2 = "Gameplay";
							}
						}
					}
					else if (name == "PlayerLimitButton")
					{
						text = "LevelHostButton";
						text2 = "MultiplayerHost";
					}
				}
				else if (name == "EyesType")
				{
					text = "EyesColor";
					text2 = "CharacterCreationAppearance";
				}
			}
			else if (num13 <= 4181910110U)
			{
				if (num13 <= 4144230517U)
				{
					if (num13 != 4110731914U)
					{
						if (num13 != 4142599165U)
						{
							if (num13 == 4144230517U)
							{
								if (name == "KoreanButton")
								{
									if (this.gc.consoleVersion)
									{
										text = "DoneButtonLanguages";
									}
									else
									{
										text = "FanTranslationsOnButton";
									}
									text2 = "Languages";
								}
							}
						}
						else if (name == "GoBackButtonGameStartMenu")
						{
							text = "QuickStartButton";
							text2 = "GameStartMenu";
						}
					}
					else if (name == "ResetControlsButton")
					{
						if (this.gc.playerAgent.controllerType == "Gamepad")
						{
							text = "KeyAttack";
							text2 = "Gamepad";
						}
					}
				}
				else if (num13 != 4160062012U)
				{
					if (num13 != 4174049762U)
					{
						if (num13 == 4181910110U)
						{
							if (name == "SlowMotionCinematic1PButton")
							{
								if (this.gc.switchVersion)
								{
									text = "ResetDefaultsButtonGameplay";
								}
								else
								{
									text = "ChangeSaveSlotButton";
								}
								text2 = "Gameplay";
							}
						}
					}
					else if (name == "GoBackButtonMultiplayerHost")
					{
						text = "HostNameButton";
						text2 = "MultiplayerHost";
					}
				}
				else if (name == "VibrationG2Button")
				{
					text = "CameraSpeedG3Button";
					text2 = "ControlSetup";
				}
			}
			else if (num13 <= 4213885000U)
			{
				if (num13 != 4188644743U)
				{
					if (num13 != 4208722331U)
					{
						if (num13 == 4213885000U)
						{
							if (name == "HostNameButton")
							{
								text = "HostPlayerNameButton";
								text2 = "MultiplayerHost";
							}
						}
					}
					else if (name == "GermanButton")
					{
						text = "SpanishButton";
						text2 = "Languages";
					}
				}
				else if (name == "ResetDefaultsButtonGraphics")
				{
					text = "DoneButtonGraphics";
					text2 = "Graphics";
				}
			}
			else if (num13 != 4229168275U)
			{
				if (num13 != 4236958739U)
				{
					if (num13 == 4262354061U)
					{
						if (name == "AudioButton")
						{
							if (this.gc.chineseVersion)
							{
								text = "DoneButtonSettings";
							}
							else if (this.gc.consoleVersion)
							{
								text = "LanguagesButton";
							}
							else
							{
								text = "TwitchButton";
							}
							text2 = "Settings";
						}
					}
				}
				else if (name == "CharacterName")
				{
					text = "CharacterDescription";
					text2 = "CharacterCreationBasicDetails";
				}
			}
			else if (name == "GoBackButtonCustomContentMenu")
			{
				text = "LoadCampaignButton";
				text2 = "CustomContentMenu";
			}
		}
		if (text != "")
		{
			this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			if (text == "GameBrowserTop")
			{
				if (this.matchHelpers.Count == 0)
				{
					text = "GoBackButtonMultiplayerJoin";
				}
				else
				{
					this.curSelected = this.matchHelpers[0].GetComponent<Selectable>();
				}
				float num14 = (float)this.matchHelpers.Count;
				float num15 = 60f;
				float num16 = 5f;
				float num17 = 0f;
				this.curScrollBar.value = Mathf.Clamp01(1f - num15 / ((num14 - num16) * num15) * (num17 - (num16 / 2f - 1f)));
			}
			if (text == "CampaignBrowserTop")
			{
				if (this.campaignHelpers.Count == 0)
				{
					text = "GoBackCampaignMenu";
				}
				else
				{
					this.curSelected = this.campaignHelpers[0].GetComponent<Selectable>();
				}
				float num18 = (float)this.campaignHelpers.Count;
				float num19 = 60f;
				float num20 = 5f;
				float num21 = 0f;
				this.curScrollBar.value = Mathf.Clamp01(1f - num19 / ((num18 - num20) * num19) * (num21 - (num20 / 2f - 1f)));
			}
			if (text == "ChunkPackBrowserTop")
			{
				if (this.chunkPackHelpers.Count == 0)
				{
					if (this.customContentFromMultiplayer)
					{
						text = "GoBackChunkPackMenu";
					}
					else
					{
						text = "StartChunkPackGame";
					}
				}
				else
				{
					this.curSelected = this.chunkPackHelpers[0].GetComponent<Selectable>();
				}
				float num22 = (float)this.chunkPackHelpers.Count;
				float num23 = 60f;
				float num24 = 5f;
				float num25 = 0f;
				this.curScrollBar.value = Mathf.Clamp01(1f - num23 / ((num22 - num24) * num23) * (num25 - (num24 / 2f - 1f)));
			}
			if (text != "GameBrowserTop" && text != "CampaignBrowserTop" && text != "GameListing" && text != "CampaignListing" && text != "ChunkPackBrowserTop" && text != "ChunkPackListing")
			{
				if (text2 == "Home")
				{
					this.curSelected = base.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "GameStartMenu")
				{
					this.curSelected = this.gameStartMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "DailyRun")
				{
					this.curSelected = this.dailyRunScreenContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CreditsMenu")
				{
					this.curSelected = this.creditsMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CustomContentMenu")
				{
					this.curSelected = this.customContentMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CampaignMenu")
				{
					this.curSelected = this.campaignMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "ChunkPackMenu")
				{
					this.curSelected = this.chunkPackMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerMenu")
				{
					this.curSelected = this.multiplayerMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerHost")
				{
					this.curSelected = this.multiplayerHostContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerJoin")
				{
					this.curSelected = this.multiplayerJoinContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerLAN")
				{
					this.curSelected = this.multiplayerLANContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerSettings")
				{
					this.curSelected = this.multiplayerSettingsContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Settings")
				{
					this.curSelected = this.settingsContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "ControlSetup")
				{
					this.curSelected = this.controlSetupContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Gamepad")
				{
					this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Graphics")
				{
					this.curSelected = this.settingsGraphicsContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "FirstGraphics")
				{
					this.curSelected = this.firstGraphicsSelect.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Audio")
				{
					this.curSelected = this.settingsAudioContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Gameplay")
				{
					this.curSelected = this.settingsGameplayContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Languages")
				{
					this.curSelected = this.settingsLanguagesContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Twitch")
				{
					this.curSelected = this.settingsTwitchContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CharacterSelect")
				{
					this.curSelected = this.characterSelect.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "GameTypeSelect")
				{
					this.curSelected = this.gameTypeSelect.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CharacterCreationAppearance")
				{
					this.curSelected = this.gc.mainGUI.characterCreationScript.appearance.transform.Find(text).GetComponent<Selectable>();
					this.gc.mainGUI.characterCreationScript.curSelectedAppearance = this.curSelected;
				}
				else if (text2 == "CharacterCreationAttributes")
				{
					this.curSelected = this.gc.mainGUI.characterCreationScript.attributesMenu.transform.Find(text).GetComponent<Selectable>();
					this.gc.mainGUI.characterCreationScript.curSelectedAttributes = this.curSelected;
				}
				else if (text2 == "CharacterCreationBasicDetails")
				{
					this.curSelected = this.gc.mainGUI.characterCreationScript.basicDetails.transform.Find(text).GetComponent<Selectable>();
					this.gc.mainGUI.characterCreationScript.curSelectedBasicDetails = this.curSelected;
				}
				else if (text2 == "CampaignListings")
				{
					this.curSelected = this.campaignMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "ChunkPackListings")
				{
					this.curSelected = this.chunkPackMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				if (!this.gc.demoMode && text2 != "MultiplayerJoin" && text2 != "CampaignListings" && text2 != "ChunkPackListings" && this.curSelected.transform.position.y < this.scrollHelperS.position.y && this.curScrollBar != null)
				{
					this.curScrollBar.value = Mathf.Clamp01(this.curScrollBar.value - 40f / ((this.curNumChoices - 8f) * 40f));
				}
			}
		}
	}

	public void SelectUp()
	{
		string text = "";
		string text2 = "";
		if (this.curSelected.name != "DoneButtonCreditsMenu")
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		}
		if (this.curSelected.name.Contains("GameListing"))
		{
			int i = 0;
			while (i < this.matchHelpers.Count)
			{
				if (this.curSelected.gameObject == this.matchHelpers[i].gameObject)
				{
					if (i == 0)
					{
						text = "RefreshGamesButton";
						text2 = "MultiplayerJoin";
						break;
					}
					this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
					this.curSelected = this.matchHelpers[i - 1].GetComponent<Selectable>();
					text = "GameListing";
					float num = (float)this.matchHelpers.Count;
					float num2 = 60f;
					float num3 = 5f;
					float num4 = (float)(i + 1);
					this.curScrollBar.value = Mathf.Clamp01(1f - num2 / ((num - num3) * num2) * (num4 - (num3 / 2f + 1f)));
					break;
				}
				else
				{
					i++;
				}
			}
		}
		if (this.curSelected.name.Contains("CampaignListing"))
		{
			int j = 0;
			while (j < this.campaignHelpers.Count)
			{
				if (this.curSelected.gameObject == this.campaignHelpers[j].gameObject)
				{
					if (j == 0)
					{
						text = "GoBackCampaignMenu";
						text2 = "CampaignListings";
						break;
					}
					this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
					this.curSelected = this.campaignHelpers[j - 1].GetComponent<Selectable>();
					text = "CampaignListing";
					float num5 = (float)this.campaignHelpers.Count;
					float num6 = 60f;
					float num7 = 5f;
					float num8 = (float)(j + 1);
					this.curScrollBar.value = Mathf.Clamp01(1f - num6 / ((num5 - num7) * num6) * (num8 - (num7 / 2f + 1f)));
					break;
				}
				else
				{
					j++;
				}
			}
		}
		if (this.curSelected.name.Contains("ChunkPackListing"))
		{
			int k = 0;
			while (k < this.chunkPackHelpers.Count)
			{
				if (this.curSelected.gameObject == this.chunkPackHelpers[k].gameObject)
				{
					if (k == 0)
					{
						text = "GoBackChunkPackMenu";
						text2 = "ChunkPackListings";
						break;
					}
					this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
					this.curSelected = this.chunkPackHelpers[k - 1].GetComponent<Selectable>();
					text = "ChunkPackListing";
					float num9 = (float)this.chunkPackHelpers.Count;
					float num10 = 60f;
					float num11 = 5f;
					float num12 = (float)(k + 1);
					this.curScrollBar.value = Mathf.Clamp01(1f - num10 / ((num9 - num11) * num10) * (num12 - (num11 / 2f + 1f)));
					break;
				}
				else
				{
					k++;
				}
			}
		}
		string name = this.curSelected.name;
		if (name != null)
		{
			uint num13 = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num13 <= 2129296824U)
			{
				if (num13 <= 970930779U)
				{
					if (num13 <= 552047016U)
					{
						if (num13 <= 275344288U)
						{
							if (num13 <= 174817312U)
							{
								if (num13 <= 97641758U)
								{
									if (num13 != 14086032U)
									{
										if (num13 == 97641758U)
										{
											if (name == "TrackpadModeButton")
											{
												text = "ControlSetup3Button";
												text2 = "ControlSetup";
											}
										}
									}
									else if (name == "ChunkPackModeButton")
									{
										if (this.customContentFromMultiplayer)
										{
											text = "ChunkPackBrowserBottom";
										}
										else
										{
											text = "StartChunkPackGame";
										}
										text2 = "ChunkPackListings";
									}
								}
								else if (num13 != 104815668U)
								{
									if (num13 != 108336954U)
									{
										if (num13 == 174817312U)
										{
											if (name == "Speed")
											{
												text = "Endurance";
												text2 = "CharacterCreationAttributes";
											}
										}
									}
									else if (name == "SoftwareCursorButton")
									{
										text = "VSyncButton";
										text2 = "Graphics";
									}
								}
								else if (name == "PlayerNumButton")
								{
									if (this.gc.playerAgent.controllerType == "Gamepad")
									{
										text = "DoneButtonControlSetup";
										text2 = "ControlSetup";
									}
								}
							}
							else if (num13 <= 211358184U)
							{
								if (num13 != 198460128U)
								{
									if (num13 != 200234906U)
									{
										if (num13 == 211358184U)
										{
											if (name == "ChangeSaveSlotButton")
											{
												text = "SlowMotionCinematic1PButton";
												text2 = "Gameplay";
											}
										}
									}
									else if (name == "StartHostMatchButton")
									{
										text = "LevelHostButton";
										text2 = "MultiplayerHost";
									}
								}
								else if (name == "KeySelectDown")
								{
									text = "KeySelectUp";
									text2 = "Gamepad";
								}
							}
							else if (num13 != 230025659U)
							{
								if (num13 != 256883013U)
								{
									if (num13 == 275344288U)
									{
										if (name == "GoBackButtonMultiplayerJoin")
										{
											text = "GameBrowserBottom";
											text2 = "MultiplayerJoin";
										}
									}
								}
								else if (name == "PvpButton")
								{
									text = "AutoEquipWeaponsButton";
									text2 = "Gameplay";
								}
							}
							else if (name == "HomeBaseButton")
							{
								text = "QuickStartButton";
								text2 = "GameStartMenu";
							}
						}
						else if (num13 <= 416569228U)
						{
							if (num13 <= 289142241U)
							{
								if (num13 != 282896777U)
								{
									if (num13 == 289142241U)
									{
										if (name == "ResetDefaultsButtonTwitch")
										{
											text = "TwitchRewardsButton";
											text2 = "Twitch";
										}
									}
								}
								else if (name == "GoBackCampaignMenu")
								{
									text = "CampaignBrowserBottom";
									text2 = "CampaignListings";
								}
							}
							else if (num13 != 331057638U)
							{
								if (num13 != 341805292U)
								{
									if (num13 == 416569228U)
									{
										if (name == "LevelLANButton")
										{
											text = "LANHostPortButton";
											text2 = "MultiplayerLAN";
										}
									}
								}
								else if (name == "CameraSpeedKeyboardButton")
								{
									text = "ButtonImagesG1Button";
									text2 = "ControlSetup";
								}
							}
							else if (name == "DamageNumbersButton")
							{
								text = "FourPlayerCameraButton";
								text2 = "Gameplay";
							}
						}
						else if (num13 <= 485187839U)
						{
							if (num13 != 426317958U)
							{
								if (num13 != 431456459U)
								{
									if (num13 == 485187839U)
									{
										if (name == "LoadCampaignButton")
										{
											text = "GoBackButtonCustomContentMenu";
											text2 = "CustomContentMenu";
										}
									}
								}
								else if (name == "CameraSpeedG3Button")
								{
									text = "VibrationG2Button";
									text2 = "ControlSetup";
								}
							}
							else if (name == "MultiplayerLANButton")
							{
								text = "MultiplayerJoinButton";
								text2 = "MultiplayerMenu";
							}
						}
						else if (num13 != 518515303U)
						{
							if (num13 != 537642977U)
							{
								if (num13 == 552047016U)
								{
									if (name == "KeyAttack")
									{
										text = "ResetControlsButton";
										text2 = "ControlSetup";
									}
								}
							}
							else if (name == "StartButton4")
							{
								text = "StartButton3";
								text2 = "CharacterSelect";
							}
						}
						else if (name == "ObjectGlowButton")
						{
							text = "DamageNumbersButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 <= 760492055U)
					{
						if (num13 <= 652791872U)
						{
							if (num13 <= 554420596U)
							{
								if (num13 != 553448567U)
								{
									if (num13 == 554420596U)
									{
										if (name == "StartButton3")
										{
											text = "StartButton2";
											text2 = "CharacterSelect";
										}
									}
								}
								else if (name == "LevelHostButton")
								{
									text = "PlayerLimitButton";
									text2 = "MultiplayerHost";
								}
							}
							else if (num13 != 571198215U)
							{
								if (num13 != 575292758U)
								{
									if (num13 == 652791872U)
									{
										if (name == "ButtonImagesG4Button")
										{
											text = "VibrationG4Button";
											text2 = "ControlSetup";
										}
									}
								}
								else if (name == "MultiplayerSettingsButton")
								{
									text = "MultiplayerLANButton";
									text2 = "MultiplayerMenu";
								}
							}
							else if (name == "StartButton2")
							{
								text = "StartButton";
								text2 = "CharacterSelect";
							}
						}
						else if (num13 <= 717852999U)
						{
							if (num13 != 666998846U)
							{
								if (num13 != 716395086U)
								{
									if (num13 == 717852999U)
									{
										if (name == "MonitorNumButton")
										{
											text = "FullScreenButton";
											if (this.firstGraphicsSelect.activeSelf)
											{
												text2 = "FirstGraphics";
											}
											else
											{
												text2 = "Graphics";
											}
										}
									}
								}
								else if (name == "KeySelectRight")
								{
									text = "KeySelectLeft";
									text2 = "Gamepad";
								}
							}
							else if (name == "ButtonImagesG2Button")
							{
								text = "VibrationG2Button";
								text2 = "ControlSetup";
							}
						}
						else if (num13 != 724431748U)
						{
							if (num13 != 745975525U)
							{
								if (num13 == 760492055U)
								{
									if (name == "BloodButton")
									{
										text = "FreezeFrameButton";
										text2 = "Gameplay";
									}
								}
							}
							else if (name == "StartLANClientButton")
							{
								text = "LANClientPortButton";
								text2 = "MultiplayerLAN";
							}
						}
						else if (name == "QuickStartButton")
						{
							text = "GoBackButtonGameStartMenu";
							text2 = "GameStartMenu";
						}
					}
					else if (num13 <= 865888232U)
					{
						if (num13 <= 808211682U)
						{
							if (num13 != 781531799U)
							{
								if (num13 != 805508236U)
								{
									if (num13 == 808211682U)
									{
										if (name == "ShowPlayerIdentifierButton")
										{
											text = "ObjectGlowButton";
											text2 = "Gameplay";
										}
									}
								}
								else if (name == "FullScreenButton")
								{
									text = "ResolutionButton";
									if (this.firstGraphicsSelect.activeSelf)
									{
										text2 = "FirstGraphics";
									}
									else
									{
										text2 = "Graphics";
									}
								}
							}
							else if (name == "GoBackButtonMultiplayerMenu")
							{
								if (this.gc.consoleVersion)
								{
									text = "MultiplayerJoinButton";
								}
								else
								{
									text = "MultCustomContentMenuButton";
								}
								text2 = "MultiplayerMenu";
							}
						}
						else if (num13 != 818053421U)
						{
							if (num13 != 828885775U)
							{
								if (num13 == 865888232U)
								{
									if (name == "DoneButtonGraphics")
									{
										if (this.firstGraphicsSelect.activeSelf)
										{
											text2 = "FirstGraphics";
											text = "MonitorNumButton";
										}
										else
										{
											text = "ResetDefaultsButtonGraphics";
											text2 = "Graphics";
										}
									}
								}
							}
							else if (name == "SkinColor")
							{
								text = "FacialHair";
								text2 = "CharacterCreationAppearance";
							}
						}
						else if (name == "StartButtonGameType")
						{
							text = "StartBackButtonGameType";
							text2 = "GameTypeSelect";
						}
					}
					else if (num13 <= 903242110U)
					{
						if (num13 != 866762279U)
						{
							if (num13 != 867792711U)
							{
								if (num13 == 903242110U)
								{
									if (name == "MultCustomContentMenuButton")
									{
										text = "MultiplayerLANButton";
										text2 = "MultiplayerMenu";
									}
								}
							}
							else if (name == "RefreshGamesButton")
							{
								if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
								{
									text = "FilterButton";
								}
								else if (this.gc.usingGalaxy)
								{
									text = "MultFilterSpecific";
								}
								else
								{
									text = "FilterButton";
								}
								text2 = "MultiplayerJoin";
							}
						}
						else if (name == "KeyStats")
						{
							text = "KeyQuests";
							text2 = "Gamepad";
						}
					}
					else if (num13 != 904627170U)
					{
						if (num13 != 968434477U)
						{
							if (num13 == 970930779U)
							{
								if (name == "DoneButtonControlSetup")
								{
									text = "ResetDefaultsButtonControlSetup";
									text2 = "ControlSetup";
								}
							}
						}
						else if (name == "KeySelectNext")
						{
							text = "KeySelectRight";
							text2 = "Gamepad";
						}
					}
					else if (name == "VibrationG4Button")
					{
						text = "CameraSpeedG4Button";
						text2 = "ControlSetup";
					}
				}
				else if (num13 <= 1414124761U)
				{
					if (num13 <= 1123236197U)
					{
						if (num13 <= 998067293U)
						{
							if (num13 <= 975451603U)
							{
								if (num13 != 971800864U)
								{
									if (num13 == 975451603U)
									{
										if (name == "ButtonImagesG1Button")
										{
											text = "TrackpadModeButton";
											text2 = "ControlSetup";
										}
									}
								}
								else if (name == "ClientPlayerNameButton")
								{
									text = "GoBackButtonMultiplayerJoin";
									text2 = "MultiplayerJoin";
								}
							}
							else if (num13 != 977956807U)
							{
								if (num13 != 981788974U)
								{
									if (num13 == 998067293U)
									{
										if (name == "LightingButton")
										{
											text = "MonitorNumButton";
											text2 = "Graphics";
										}
									}
								}
								else if (name == "GoBackButtonDailyRun")
								{
									text = "StartDailyRunButton";
									text2 = "DailyRun";
								}
							}
							else if (name == "DailyRunButton")
							{
								text = "MultiplayerMenuButton";
								text2 = "GameStartMenu";
							}
						}
						else if (num13 <= 1008259114U)
						{
							if (num13 != 1000499801U)
							{
								if (num13 != 1007895491U)
								{
									if (num13 == 1008259114U)
									{
										if (name == "EyesColor")
										{
											text = "EyesType";
											text2 = "CharacterCreationAppearance";
										}
									}
								}
								else if (name == "ControlSetupButton")
								{
									text = "GameplayButton";
									text2 = "Settings";
								}
							}
							else if (name == "HostPlayerNameButton")
							{
								text = "HostNameButton";
								text2 = "MultiplayerHost";
							}
						}
						else if (num13 != 1074483388U)
						{
							if (num13 != 1088421257U)
							{
								if (num13 == 1123236197U)
								{
									if (name == "ButtonImagesG3Button")
									{
										text = "VibrationG3Button";
										text2 = "ControlSetup";
									}
								}
							}
							else if (name == "ProfanityFilterButton")
							{
								if (this.gc.chineseVersion)
								{
									text = "FreezeFrameButton";
								}
								else
								{
									text = "BloodButton";
								}
								text2 = "Gameplay";
							}
						}
						else if (name == "SettingsButton")
						{
							if (this.gc.levelType == "HomeBase" || !this.gc.serverPlayer || this.gc.questNotification.gameIsOver || this.gc.finishedLevel || this.gc.levelEditing)
							{
								text = "ResumeGame";
							}
							else
							{
								text = "StartNewGame";
							}
							text2 = "Home";
						}
					}
					else if (num13 <= 1186588721U)
					{
						if (num13 <= 1137421274U)
						{
							if (num13 != 1124194435U)
							{
								if (num13 == 1137421274U)
								{
									if (name == "TwitchRewardsButton")
									{
										text = "TwitchLevelFeelingsButton";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "AutoAimButton")
							{
								text = "MinimapButton";
								text2 = "Gameplay";
							}
						}
						else if (num13 != 1147545235U)
						{
							if (num13 != 1150364007U)
							{
								if (num13 == 1186588721U)
								{
									if (name == "FrenchButton")
									{
										text = "RussianButton";
										text2 = "Languages";
									}
								}
							}
							else if (name == "AutoEquipWeaponsButton")
							{
								text = "AutoSortInventoryButton";
								text2 = "Gameplay";
							}
						}
						else if (name == "GoBackButtonMultiplayerLAN")
						{
							text = "StartLANClientButton";
							text2 = "MultiplayerLAN";
						}
					}
					else if (num13 <= 1341463199U)
					{
						if (num13 != 1262802929U)
						{
							if (num13 != 1297289354U)
							{
								if (num13 == 1341463199U)
								{
									if (name == "ResolutionButton")
									{
										if (this.firstGraphicsSelect.activeSelf)
										{
											text = "ControlBindingsButton";
											text2 = "FirstGraphics";
										}
										else
										{
											text = "DoneButtonGraphics";
											text2 = "Graphics";
											this.curScrollBar.value = 0f;
										}
									}
								}
							}
							else if (name == "CameraSpeedG4Button")
							{
								text = "VibrationG3Button";
								text2 = "ControlSetup";
							}
						}
						else if (name == "KeyUseHealth")
						{
							text = "KeyInteract";
							text2 = "Gamepad";
						}
					}
					else if (num13 != 1375049447U)
					{
						if (num13 != 1396878979U)
						{
							if (num13 == 1414124761U)
							{
								if (name == "LANHostPortButton")
								{
									text = "LANPlayerNameButton";
									text2 = "MultiplayerLAN";
								}
							}
						}
						else if (name == "TimerOnButton")
						{
							text = "ShowNPCIdentifierButton";
							text2 = "Gameplay";
						}
					}
					else if (name == "StartChunkPackGame")
					{
						if (this.chunkPackHelpers.Count == 0)
						{
							text = "GoBackChunkPackMenu";
						}
						else
						{
							text = "ChunkPackBrowserBottom";
						}
						text2 = "ChunkPackListings";
					}
				}
				else if (num13 <= 1685348939U)
				{
					if (num13 <= 1547478332U)
					{
						if (num13 <= 1474587545U)
						{
							if (num13 != 1447535157U)
							{
								if (num13 == 1474587545U)
								{
									if (name == "KeySelectUp")
									{
										text = "ResetControlsButton";
										text2 = "ControlSetup";
									}
								}
							}
							else if (name == "KeySelectLeft")
							{
								text = "KeySelectDown";
								text2 = "Gamepad";
							}
						}
						else if (num13 != 1496202877U)
						{
							if (num13 != 1502851619U)
							{
								if (num13 == 1547478332U)
								{
									if (name == "GraphicsButton")
									{
										text = "ControlSetupButton";
										text2 = "Settings";
									}
								}
							}
							else if (name == "EnglishButton")
							{
								text = "DoneButtonLanguages";
								text2 = "Languages";
								this.curScrollBar.value = 0f;
							}
						}
						else if (name == "ControllerTypeButton")
						{
							text = "DoneButtonControlSetup";
							text2 = "ControlSetup";
							this.curScrollBar.value = 0f;
						}
					}
					else if (num13 <= 1600691649U)
					{
						if (num13 != 1566879930U)
						{
							if (num13 != 1582156543U)
							{
								if (num13 == 1600691649U)
								{
									if (name == "KeySelectPrev")
									{
										text = "KeySelectNext";
										text2 = "Gamepad";
									}
								}
							}
							else if (name == "FourPlayerCameraButton")
							{
								text = "CoopCameraButton";
								text2 = "Gameplay";
							}
						}
						else if (name == "AlienFXButton")
						{
							text = "ProfanityFilterButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 != 1651908196U)
					{
						if (num13 != 1658594425U)
						{
							if (num13 == 1685348939U)
							{
								if (name == "TwitchOnButton")
								{
									text = "DoneButtonTwitch";
									text2 = "Twitch";
									this.curScrollBar.value = 0f;
								}
							}
						}
						else if (name == "TwitchLevelFeelingsButton")
						{
							text = "TwitchTraitsButton";
							text2 = "Twitch";
						}
					}
					else if (name == "LevelEditorButton")
					{
						text = "LoadChunkPackButton";
						text2 = "CustomContentMenu";
					}
				}
				else if (num13 <= 1911918438U)
				{
					if (num13 <= 1805754489U)
					{
						if (num13 != 1764697546U)
						{
							if (num13 != 1775436520U)
							{
								if (num13 == 1805754489U)
								{
									if (name == "DoneButtonAudio")
									{
										text = "ResetDefaultsButtonAudio";
										text2 = "Audio";
									}
								}
							}
							else if (name == "ResumeGame")
							{
								if (this.gc.consoleVersion)
								{
									if (this.titleScreen && this.gc.xboxVersion)
									{
										text = "GiveFeedback";
									}
									else
									{
										text = "ReadThisButton";
									}
								}
								else
								{
									text = "Quit";
								}
								text2 = "Home";
							}
						}
						else if (name == "AutoSortInventoryButton")
						{
							text = "AutoAimButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 != 1814357638U)
					{
						if (num13 != 1827041476U)
						{
							if (num13 == 1911918438U)
							{
								if (name == "RussianButton")
								{
									text = "BrazilianButton";
									text2 = "Languages";
								}
							}
						}
						else if (name == "Accuracy")
						{
							text = "Strength";
							text2 = "CharacterCreationAttributes";
						}
					}
					else if (name == "LANPlayerNameButton")
					{
						text = "GoBackButtonMultiplayerLAN";
						text2 = "MultiplayerLAN";
					}
				}
				else if (num13 <= 2000630823U)
				{
					if (num13 != 1953463430U)
					{
						if (num13 != 1992677588U)
						{
							if (num13 == 2000630823U)
							{
								if (name == "FilterButton")
								{
									if (this.gc.freeVersion)
									{
										text = "ClientPlayerNameButton";
									}
									else if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
									{
										text = "MultFilterSpecific";
									}
									else if (this.gc.switchVersion || this.forNow)
									{
										text = "GoBackButtonMultiplayerJoin";
									}
									else if (this.gc.usingGalaxy)
									{
										text = "GoBackButtonMultiplayerJoin";
									}
									else
									{
										text = "RegionButton";
									}
									text2 = "MultiplayerJoin";
								}
							}
						}
						else if (name == "CustomContentMenuButton")
						{
							text = "DailyRunButton";
							text2 = "GameStartMenu";
						}
					}
					else if (name == "VSyncButton")
					{
						text = "LightingButton";
						text2 = "Graphics";
					}
				}
				else if (num13 != 2099745109U)
				{
					if (num13 != 2122534206U)
					{
						if (num13 == 2129296824U)
						{
							if (name == "ResetDefaultsButtonControlSetup")
							{
								text = "VibrationG4Button";
								text2 = "ControlSetup";
							}
						}
					}
					else if (name == "FontSelectionButton")
					{
						if (this.gc.chineseVersion)
						{
							if (this.gc.consoleVersion)
							{
								text = "FreezeFrameButton";
							}
							else
							{
								text = "AlienFXButton";
							}
						}
						else if (this.gc.consoleVersion)
						{
							text = "BloodButton";
						}
						else
						{
							text = "AlienFXButton";
						}
						text2 = "Gameplay";
					}
				}
				else if (name == "DoneButtonGameplay")
				{
					text = "ResetDefaultsButtonGameplay";
					text2 = "Gameplay";
				}
			}
			else if (num13 <= 3248520825U)
			{
				if (num13 <= 2754621195U)
				{
					if (num13 <= 2532811085U)
					{
						if (num13 <= 2353891288U)
						{
							if (num13 <= 2250338118U)
							{
								if (num13 != 2249787657U)
								{
									if (num13 == 2250338118U)
									{
										if (name == "Endurance")
										{
											text = "Accuracy";
											text2 = "CharacterCreationAttributes";
										}
									}
								}
								else if (name == "TwitchChannelButton")
								{
									text = "TwitchNameButton";
									text2 = "Twitch";
								}
							}
							else if (num13 != 2303352797U)
							{
								if (num13 != 2317191019U)
								{
									if (num13 == 2353891288U)
									{
										if (name == "MultiplayerMenuButton")
										{
											text = "HomeBaseButton";
											text2 = "GameStartMenu";
										}
									}
								}
								else if (name == "FanTranslationsOnButton")
								{
									text = "KoreanButton";
									text2 = "Languages";
								}
							}
							else if (name == "BodyType")
							{
								text = "Randomize";
								text2 = "CharacterCreationAppearance";
							}
						}
						else if (num13 <= 2444304211U)
						{
							if (num13 != 2421891546U)
							{
								if (num13 != 2432929642U)
								{
									if (num13 == 2444304211U)
									{
										if (name == "LegsColor")
										{
											text = "SkinColor";
											text2 = "CharacterCreationAppearance";
										}
									}
								}
								else if (name == "DoneButtonCreditsMenu")
								{
									this.curScrollBar.value = Mathf.Clamp01(this.curScrollBar.value + 40f / ((this.curNumChoices - 8f) * 40f));
								}
							}
							else if (name == "CharacterDescription")
							{
								text = "CharacterName";
								text2 = "CharacterCreationBasicDetails";
							}
						}
						else if (num13 != 2450603808U)
						{
							if (num13 != 2488327516U)
							{
								if (num13 == 2532811085U)
								{
									if (name == "TwitchOAuthButton")
									{
										text = "TwitchChannelButton";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "Randomize")
							{
								text = "StartingHeadPiece";
								text2 = "CharacterCreationAppearance";
							}
						}
						else if (name == "MinimapButton")
						{
							text = "TimerOnButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 <= 2608180732U)
					{
						if (num13 <= 2578947817U)
						{
							if (num13 != 2558937757U)
							{
								if (num13 == 2578947817U)
								{
									if (name == "LANClientAddressButton")
									{
										text = "StartLANHostButton";
										text2 = "MultiplayerLAN";
									}
								}
							}
							else if (name == "CameraSpeedG1Button")
							{
								if (this.gc.consoleVersion)
								{
									text = "ControlSetup3Button";
								}
								else
								{
									text = "CameraSpeedKeyboardButton";
								}
								text2 = "ControlSetup";
							}
						}
						else if (num13 != 2582955467U)
						{
							if (num13 != 2599024391U)
							{
								if (num13 == 2608180732U)
								{
									if (name == "ChineseButton")
									{
										text = "EnglishButton";
										text2 = "Languages";
									}
								}
							}
							else if (name == "KeyQuests")
							{
								text = "KeyInventory";
								text2 = "Gamepad";
							}
						}
						else if (name == "DailyRunLeaderboardsButton")
						{
							text = "StartDailyRunButton";
							text2 = "DailyRun";
						}
					}
					else if (num13 <= 2680989747U)
					{
						if (num13 != 2609036161U)
						{
							if (num13 != 2632266888U)
							{
								if (num13 == 2680989747U)
								{
									if (name == "MultiplayerJoinButton")
									{
										text = "MultiplayerHostButton";
										text2 = "MultiplayerMenu";
									}
								}
							}
							else if (name == "BodyColor")
							{
								text = "BodyType";
								text2 = "CharacterCreationAppearance";
							}
						}
						else if (name == "GameplayButton")
						{
							text = "DoneButtonSettings";
							text2 = "Settings";
						}
					}
					else if (num13 != 2725489893U)
					{
						if (num13 != 2727662140U)
						{
							if (num13 == 2754621195U)
							{
								if (name == "KeyMenuJ")
								{
									text = "KeySelectPrev";
									text2 = "Gamepad";
								}
							}
						}
						else if (name == "HairColor")
						{
							text = "HairType";
							text2 = "CharacterCreationAppearance";
						}
					}
					else if (name == "StartDailyRunButton")
					{
						text = "GoBackButtonDailyRun";
						text2 = "DailyRun";
					}
				}
				else if (num13 <= 3075642492U)
				{
					if (num13 <= 2837665157U)
					{
						if (num13 <= 2790108671U)
						{
							if (num13 != 2787958500U)
							{
								if (num13 == 2790108671U)
								{
									if (name == "TwitchTraitsButton")
									{
										text = "TwitchVoteDurationButton";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "CameraSpeedG2Button")
							{
								text = "VibrationG1Button";
								text2 = "ControlSetup";
							}
						}
						else if (num13 != 2810198358U)
						{
							if (num13 != 2815892364U)
							{
								if (num13 == 2837665157U)
								{
									if (name == "TwitchNameButton")
									{
										text = "TwitchOnButton";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "StartBackButton")
							{
								if (this.gc.freeVersion)
								{
									text = "StartButton2";
								}
								else
								{
									text = "StartButton4";
								}
								text2 = "CharacterSelect";
							}
						}
						else if (name == "StartBackButtonGameType")
						{
							text = "StartButtonGameType2";
							text2 = "GameTypeSelect";
						}
					}
					else if (num13 <= 2981884079U)
					{
						if (num13 != 2844366159U)
						{
							if (num13 != 2912455995U)
							{
								if (num13 == 2981884079U)
								{
									if (name == "StartingHeadPiece")
									{
										text = "EyesColor";
										text2 = "CharacterCreationAppearance";
									}
								}
							}
							else if (name == "SlowMotionMenus1PButton")
							{
								text = "EndLevelTimerButton";
								text2 = "Gameplay";
							}
						}
						else if (name == "DeleteSaveDataButton")
						{
							text = "ChangeSaveSlotButton";
							text2 = "Gameplay";
						}
					}
					else if (num13 != 3070309326U)
					{
						if (num13 != 3074110617U)
						{
							if (num13 == 3075642492U)
							{
								if (name == "LANClientPortButton")
								{
									text = "LANClientAddressButton";
									text2 = "MultiplayerLAN";
								}
							}
						}
						else if (name == "ResumeHostMatchButton")
						{
							text = "StartHostMatchButton";
							text2 = "MultiplayerHost";
						}
					}
					else if (name == "KeyCancel")
					{
						text = "KeyAttack";
						text2 = "Gamepad";
					}
				}
				else if (num13 <= 3165801320U)
				{
					if (num13 <= 3134539590U)
					{
						if (num13 != 3077685259U)
						{
							if (num13 != 3114318773U)
							{
								if (num13 == 3134539590U)
								{
									if (name == "MusicVolumeButton")
									{
										text = "DoneButtonAudio";
										text2 = "Audio";
									}
								}
							}
							else if (name == "VibrationG1Button")
							{
								text = "CameraSpeedG1Button";
								text2 = "ControlSetup";
							}
						}
						else if (name == "GoBackChunkPackMenu")
						{
							if (this.customContentFromMultiplayer)
							{
								text = "ChunkPackModeButton";
							}
							else
							{
								text = "ChunkPackModeButton";
							}
							text2 = "ChunkPackListings";
						}
					}
					else if (num13 != 3135588882U)
					{
						if (num13 != 3143236859U)
						{
							if (num13 == 3165801320U)
							{
								if (name == "DoneButtonSettings")
								{
									if (this.gc.chineseVersion)
									{
										text = "AudioButton";
									}
									else
									{
										text = "LanguagesButton";
									}
									text2 = "Settings";
								}
							}
						}
						else if (name == "FreezeFrameButton")
						{
							text = "ScreenShakeButton";
							text2 = "Gameplay";
						}
					}
					else if (name == "TwitchButton")
					{
						text = "AudioButton";
						text2 = "Settings";
					}
				}
				else if (num13 <= 3224708076U)
				{
					if (num13 != 3168857208U)
					{
						if (num13 != 3202019202U)
						{
							if (num13 == 3224708076U)
							{
								if (name == "LanguagesButton")
								{
									if (this.gc.consoleVersion)
									{
										text = "AudioButton";
									}
									else
									{
										text = "TwitchButton";
									}
									text2 = "Settings";
								}
							}
						}
						else if (name == "ResetDefaultsButtonGameplay")
						{
							if (this.gc.switchVersion)
							{
								text = "SlowMotionCinematic1PButton";
							}
							else
							{
								text = "DeleteSaveDataButton";
							}
							text2 = "Gameplay";
						}
					}
					else if (name == "DoneButtonLanguages")
					{
						if (this.gc.consoleVersion)
						{
							text = "KoreanButton";
						}
						else
						{
							text = "FanTranslationsOnButton";
						}
						text2 = "Languages";
					}
				}
				else if (num13 != 3233988611U)
				{
					if (num13 != 3247783859U)
					{
						if (num13 == 3248520825U)
						{
							if (name == "FacialHair")
							{
								text = "HairColor";
								text2 = "CharacterCreationAppearance";
							}
						}
					}
					else if (name == "GiveFeedback")
					{
						text = "ReadThisButton";
						text2 = "Home";
					}
				}
				else if (name == "SpanishButton")
				{
					text = "GermanButton";
					text2 = "Languages";
				}
			}
			else if (num13 <= 3712809021U)
			{
				if (num13 <= 3480861574U)
				{
					if (num13 <= 3368502698U)
					{
						if (num13 <= 3297344824U)
						{
							if (num13 != 3272233628U)
							{
								if (num13 == 3297344824U)
								{
									if (name == "KeyInventory")
									{
										text = "KeyUseHealth";
										text2 = "Gamepad";
									}
								}
							}
							else if (name == "ResetDefaultsButtonAudio")
							{
								if (this.gc.consoleVersion)
								{
									text = "SFXVolumeButton";
								}
								else
								{
									text = "SoundWhenUnfocusedButton";
								}
								text2 = "Audio";
							}
						}
						else if (num13 != 3350451030U)
						{
							if (num13 != 3355756801U)
							{
								if (num13 == 3368502698U)
								{
									if (name == "DoneButtonTwitch")
									{
										text = "ResetDefaultsButtonTwitch";
										text2 = "Twitch";
									}
								}
							}
							else if (name == "MultiplayerHostButton")
							{
								text = "GoBackButtonMultiplayerMenu";
								text2 = "MultiplayerMenu";
							}
						}
						else if (name == "Quit")
						{
							if (this.gc.chineseVersion)
							{
								text = "ReadThisButton";
							}
							else if (this.gc.consoleVersion)
							{
								text = "ReadThisButton";
							}
							else
							{
								text = "GiveFeedback";
							}
							text2 = "Home";
						}
					}
					else if (num13 <= 3434380876U)
					{
						if (num13 != 3387553777U)
						{
							if (num13 != 3421893605U)
							{
								if (num13 == 3434380876U)
								{
									if (name == "ShowNPCIdentifierButton")
									{
										text = "ShowPlayerIdentifierButton";
										text2 = "Gameplay";
									}
								}
							}
							else if (name == "ScreenShakeButton")
							{
								text = "DoneButtonGameplay";
								text2 = "Gameplay";
								this.curScrollBar.value = 0f;
							}
						}
						else if (name == "HairType")
						{
							text = "BodyColor";
							text2 = "CharacterCreationAppearance";
						}
					}
					else if (num13 != 3435605269U)
					{
						if (num13 != 3456502248U)
						{
							if (num13 == 3480861574U)
							{
								if (name == "HostPasswordButton")
								{
									text = "HostPlayerNameButton";
									text2 = "MultiplayerHost";
								}
							}
						}
						else if (name == "StartLANHostButton")
						{
							text = "LevelLANButton";
							text2 = "MultiplayerLAN";
						}
					}
					else if (name == "ReadThisButton")
					{
						text = "SettingsButton";
						text2 = "Home";
					}
				}
				else if (num13 <= 3614746196U)
				{
					if (num13 <= 3538461367U)
					{
						if (num13 != 3492281833U)
						{
							if (num13 == 3538461367U)
							{
								if (name == "LoadChunkPackButton")
								{
									text = "LoadCampaignButton";
									text2 = "CustomContentMenu";
								}
							}
						}
						else if (name == "BrazilianButton")
						{
							text = "SpanishButton";
							text2 = "Languages";
						}
					}
					else if (num13 != 3569845686U)
					{
						if (num13 != 3596873279U)
						{
							if (num13 == 3614746196U)
							{
								if (name == "SoundWhenUnfocusedButton")
								{
									text = "SFXVolumeButton";
									text2 = "Audio";
								}
							}
						}
						else if (name == "ResumeLANHostButton")
						{
							text = "StartLANHostButton";
							text2 = "MultiplayerLAN";
						}
					}
					else if (name == "BorderlessWindowButton")
					{
						text = "SoftwareCursorButton";
						text2 = "Graphics";
					}
				}
				else if (num13 <= 3695194284U)
				{
					if (num13 != 3646114723U)
					{
						if (num13 != 3662480336U)
						{
							if (num13 == 3695194284U)
							{
								if (name == "ControlSetup3Button")
								{
									if (this.gc.consoleVersion)
									{
										text = "DoneButtonControlSetup";
									}
									else
									{
										text = "ControlSetup2Button";
									}
									text2 = "ControlSetup";
									if (this.gc.consoleVersion)
									{
										this.curScrollBar.value = 0f;
									}
								}
							}
						}
						else if (name == "Strength")
						{
							text = "Speed";
							text2 = "CharacterCreationAttributes";
						}
					}
					else if (name == "VibrationG3Button")
					{
						text = "CameraSpeedG3Button";
						text2 = "ControlSetup";
					}
				}
				else if (num13 != 3702818845U)
				{
					if (num13 != 3708622878U)
					{
						if (num13 == 3712809021U)
						{
							if (name == "EndLevelTimerButton")
							{
								text = "PvpButton";
								text2 = "Gameplay";
							}
						}
					}
					else if (name == "SFXVolumeButton")
					{
						text = "MusicVolumeButton";
						text2 = "Audio";
					}
				}
				else if (name == "MultFilterSpecific")
				{
					if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
					{
						text = "RegionButton";
					}
					else
					{
						text = "FilterButton";
					}
					text2 = "MultiplayerJoin";
				}
			}
			else if (num13 <= 4089097703U)
			{
				if (num13 <= 3844944978U)
				{
					if (num13 <= 3778102221U)
					{
						if (num13 != 3718440122U)
						{
							if (num13 == 3778102221U)
							{
								if (name == "StartButtonGameType2")
								{
									text = "StartButtonGameType";
									text2 = "GameTypeSelect";
								}
							}
						}
						else if (name == "TwitchVoteDurationButton")
						{
							text = "TwitchOAuthButton";
							text2 = "Twitch";
						}
					}
					else if (num13 != 3801575625U)
					{
						if (num13 != 3843694468U)
						{
							if (num13 == 3844944978U)
							{
								if (name == "KeyInteract")
								{
									text = "KeyCancel";
									text2 = "Gamepad";
								}
							}
						}
						else if (name == "ControlBindingsButton")
						{
							text = "DoneButtonGraphics";
							text2 = "FirstGraphics";
						}
					}
					else if (name == "RegionButton")
					{
						if (this.gc.freeVersion)
						{
							text = "GoBackButtonMultiplayerJoin";
						}
						else if (this.gc.usingUWP || this.gc.usingGDK || this.gc.usingUNetMatchmaking)
						{
							text = "GoBackButtonMultiplayerJoin";
						}
						else
						{
							text = "GoBackButtonMultiplayerJoin";
						}
						text2 = "MultiplayerJoin";
					}
				}
				else if (num13 <= 3931490575U)
				{
					if (num13 != 3912850003U)
					{
						if (num13 != 3928422421U)
						{
							if (num13 == 3931490575U)
							{
								if (name == "StartButton")
								{
									text = "StartBackButton";
									text2 = "CharacterSelect";
								}
							}
						}
						else if (name == "StartNewGame")
						{
							if (this.titleScreen && !this.canResumeSavedGame)
							{
								if (this.gc.consoleVersion)
								{
									if (this.titleScreen && this.gc.xboxVersion)
									{
										text = "GiveFeedback";
									}
									else
									{
										text = "ReadThisButton";
									}
								}
								else
								{
									text = "Quit";
								}
							}
							else if (this.gc.demoMode)
							{
								text = "ReadThisButton";
							}
							else
							{
								text = "ResumeGame";
							}
							text2 = "Home";
						}
					}
					else if (name == "ControlSetup2Button")
					{
						text = "ControllerTypeButton";
						text2 = "ControlSetup";
					}
				}
				else if (num13 != 4030737619U)
				{
					if (num13 != 4054151883U)
					{
						if (num13 == 4089097703U)
						{
							if (name == "CoopCameraButton")
							{
								text = "FontSelectionButton";
								text2 = "Gameplay";
							}
						}
					}
					else if (name == "PlayerLimitButton")
					{
						text = "HostPasswordButton";
						text2 = "MultiplayerHost";
					}
				}
				else if (name == "EyesType")
				{
					text = "LegsColor";
					text2 = "CharacterCreationAppearance";
				}
			}
			else if (num13 <= 4181910110U)
			{
				if (num13 <= 4144230517U)
				{
					if (num13 != 4110731914U)
					{
						if (num13 != 4142599165U)
						{
							if (num13 == 4144230517U)
							{
								if (name == "KoreanButton")
								{
									text = "FrenchButton";
									text2 = "Languages";
								}
							}
						}
						else if (name == "GoBackButtonGameStartMenu")
						{
							if (this.gc.consoleVersion || this.gc.demoMode)
							{
								text = "DailyRunButton";
							}
							else
							{
								text = "CustomContentMenuButton";
							}
							text2 = "GameStartMenu";
						}
					}
					else if (name == "ResetControlsButton")
					{
						text = "ControllerTypeButton";
						text2 = "ControlSetup";
					}
				}
				else if (num13 != 4160062012U)
				{
					if (num13 != 4174049762U)
					{
						if (num13 == 4181910110U)
						{
							if (name == "SlowMotionCinematic1PButton")
							{
								text = "SlowMotionMenus1PButton";
								text2 = "Gameplay";
							}
						}
					}
					else if (name == "GoBackButtonMultiplayerHost")
					{
						text = "StartHostMatchButton";
						text2 = "MultiplayerHost";
					}
				}
				else if (name == "VibrationG2Button")
				{
					text = "CameraSpeedG2Button";
					text2 = "ControlSetup";
				}
			}
			else if (num13 <= 4213885000U)
			{
				if (num13 != 4188644743U)
				{
					if (num13 != 4208722331U)
					{
						if (num13 == 4213885000U)
						{
							if (name == "HostNameButton")
							{
								text = "GoBackButtonMultiplayerHost";
								text2 = "MultiplayerHost";
							}
						}
					}
					else if (name == "GermanButton")
					{
						text = "ChineseButton";
						text2 = "Languages";
					}
				}
				else if (name == "ResetDefaultsButtonGraphics")
				{
					text = "SoftwareCursorButton";
					text2 = "Graphics";
				}
			}
			else if (num13 != 4229168275U)
			{
				if (num13 != 4236958739U)
				{
					if (num13 == 4262354061U)
					{
						if (name == "AudioButton")
						{
							if (this.gc.consoleVersion)
							{
								text = "ControlSetupButton";
							}
							else
							{
								text = "GraphicsButton";
							}
							text2 = "Settings";
						}
					}
				}
				else if (name == "CharacterName")
				{
					text = "CharacterDescription";
					text2 = "CharacterCreationBasicDetails";
				}
			}
			else if (name == "GoBackButtonCustomContentMenu")
			{
				text = "LevelEditorButton";
				text2 = "CustomContentMenu";
			}
		}
		if (text != "")
		{
			this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			if (text == "GameBrowserBottom")
			{
				if (this.matchHelpers.Count == 0)
				{
					if (this.gc.freeVersion)
					{
						text = "RegionButton";
					}
					else
					{
						text = "RefreshGamesButton";
					}
				}
				else
				{
					this.curSelected = this.matchHelpers[this.matchHelpers.Count - 1].GetComponent<Selectable>();
				}
				float num14 = (float)this.matchHelpers.Count;
				float num15 = 60f;
				float num16 = 5f;
				float num17 = (float)(this.matchHelpers.Count - 1);
				this.curScrollBar.value = Mathf.Clamp01(1f - num15 / ((num14 - num16) * num15) * (num17 - (num16 / 2f - 1f)));
			}
			if (text == "CampaignBrowserBottom")
			{
				if (this.campaignHelpers.Count == 0)
				{
					text = "GoBackCampaignMenu";
				}
				else
				{
					this.curSelected = this.campaignHelpers[this.campaignHelpers.Count - 1].GetComponent<Selectable>();
				}
				float num18 = (float)this.campaignHelpers.Count;
				float num19 = 60f;
				float num20 = 5f;
				float num21 = (float)(this.campaignHelpers.Count - 1);
				this.curScrollBar.value = Mathf.Clamp01(1f - num19 / ((num18 - num20) * num19) * (num21 - (num20 / 2f - 1f)));
			}
			if (text == "ChunkPackBrowserBottom")
			{
				if (this.chunkPackHelpers.Count == 0)
				{
					text = "GoBackChunkPackMenu";
				}
				else
				{
					this.curSelected = this.chunkPackHelpers[this.chunkPackHelpers.Count - 1].GetComponent<Selectable>();
				}
				float num22 = (float)this.chunkPackHelpers.Count;
				float num23 = 60f;
				float num24 = 5f;
				float num25 = (float)(this.chunkPackHelpers.Count - 1);
				this.curScrollBar.value = Mathf.Clamp01(1f - num23 / ((num22 - num24) * num23) * (num25 - (num24 / 2f - 1f)));
			}
			if (text != "GameBrowserBottom" && text != "CampaignBrowserBottom" && text != "GameListing" && text != "CampaignListing" && text != "ChunkPackBrowserBottom" && text != "ChunkPackListing")
			{
				if (text2 == "Home")
				{
					this.curSelected = base.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "GameStartMenu")
				{
					this.curSelected = this.gameStartMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "DailyRun")
				{
					this.curSelected = this.dailyRunScreenContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CreditsMenu")
				{
					this.curSelected = this.creditsMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CustomContentMenu")
				{
					this.curSelected = this.customContentMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CampaignMenu")
				{
					this.curSelected = this.campaignMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "ChunkPackMenu")
				{
					this.curSelected = this.chunkPackMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerMenu")
				{
					this.curSelected = this.multiplayerMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerHost")
				{
					this.curSelected = this.multiplayerHostContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerJoin")
				{
					this.curSelected = this.multiplayerJoinContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerLAN")
				{
					this.curSelected = this.multiplayerLANContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "MultiplayerSettings")
				{
					this.curSelected = this.multiplayerSettingsContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Settings")
				{
					this.curSelected = this.settingsContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "ControlSetup")
				{
					this.curSelected = this.controlSetupContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Gamepad")
				{
					this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Graphics")
				{
					this.curSelected = this.settingsGraphicsContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "FirstGraphics")
				{
					this.curSelected = this.firstGraphicsSelect.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Audio")
				{
					this.curSelected = this.settingsAudioContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Gameplay")
				{
					this.curSelected = this.settingsGameplayContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Languages")
				{
					this.curSelected = this.settingsLanguagesContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "Twitch")
				{
					this.curSelected = this.settingsTwitchContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CharacterSelect")
				{
					this.curSelected = this.characterSelect.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "GameTypeSelect")
				{
					this.curSelected = this.gameTypeSelect.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "CharacterCreationAppearance")
				{
					this.curSelected = this.gc.mainGUI.characterCreationScript.appearance.transform.Find(text).GetComponent<Selectable>();
					this.gc.mainGUI.characterCreationScript.curSelectedAppearance = this.curSelected;
				}
				else if (text2 == "CharacterCreationAttributes")
				{
					this.curSelected = this.gc.mainGUI.characterCreationScript.attributesMenu.transform.Find(text).GetComponent<Selectable>();
					this.gc.mainGUI.characterCreationScript.curSelectedAttributes = this.curSelected;
				}
				else if (text2 == "CharacterCreationBasicDetails")
				{
					this.curSelected = this.gc.mainGUI.characterCreationScript.basicDetails.transform.Find(text).GetComponent<Selectable>();
					this.gc.mainGUI.characterCreationScript.curSelectedBasicDetails = this.curSelected;
				}
				else if (text2 == "CampaignListings")
				{
					this.curSelected = this.campaignMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				else if (text2 == "ChunkPackListings")
				{
					this.curSelected = this.chunkPackMenuContent.transform.Find(text).GetComponent<Selectable>();
				}
				if (!this.gc.demoMode && this.curSelected.transform.position.y > this.scrollHelperN.position.y && this.curScrollBar != null)
				{
					this.curScrollBar.value = Mathf.Clamp01(this.curScrollBar.value + 40f / ((this.curNumChoices - 8f) * 40f));
				}
			}
		}
	}

	public void SelectLeft()
	{
		string name = this.curSelected.name;
		if (name != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 1582156543U)
			{
				if (num <= 805508236U)
				{
					if (num <= 341805292U)
					{
						if (num <= 174817312U)
						{
							if (num <= 97641758U)
							{
								if (num != 14086032U)
								{
									if (num != 97641758U)
									{
										return;
									}
									if (!(name == "TrackpadModeButton"))
									{
										return;
									}
									this.PressedIncreaseTrackpadMode();
									return;
								}
								else
								{
									if (!(name == "ChunkPackModeButton"))
									{
										return;
									}
									this.PressedIncreaseChunkPackMode();
									return;
								}
							}
							else if (num != 104815668U)
							{
								if (num != 108336954U)
								{
									if (num != 174817312U)
									{
										return;
									}
									if (!(name == "Speed"))
									{
										return;
									}
									this.gc.mainGUI.characterCreationScript.DecreaseStat("Speed");
								}
								else
								{
									if (!(name == "SoftwareCursorButton"))
									{
										return;
									}
									this.PressedIncreaseSoftwareCursor();
									return;
								}
							}
							else
							{
								if (!(name == "PlayerNumButton"))
								{
									return;
								}
								this.PressedIncreasePlayerNum();
								this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
								return;
							}
						}
						else if (num <= 211358184U)
						{
							if (num != 198460128U)
							{
								if (num != 211358184U)
								{
									return;
								}
								if (!(name == "ChangeSaveSlotButton"))
								{
									return;
								}
								this.PressedDecreaseSaveSlot();
								return;
							}
							else
							{
								if (!(name == "KeySelectDown"))
								{
									return;
								}
								this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
								this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeyCancel").GetComponent<Selectable>();
								return;
							}
						}
						else if (num != 256883013U)
						{
							if (num != 331057638U)
							{
								if (num != 341805292U)
								{
									return;
								}
								if (!(name == "CameraSpeedKeyboardButton"))
								{
									return;
								}
								this.PressedDecreaseCameraSpeedKeyboard();
								return;
							}
							else
							{
								if (!(name == "DamageNumbersButton"))
								{
									return;
								}
								this.PressedDecreaseDamageNumbers();
								return;
							}
						}
						else
						{
							if (!(name == "PvpButton"))
							{
								return;
							}
							this.PressedIncreasePvp();
							return;
						}
					}
					else if (num <= 652791872U)
					{
						if (num <= 431456459U)
						{
							if (num != 416569228U)
							{
								if (num != 431456459U)
								{
									return;
								}
								if (!(name == "CameraSpeedG3Button"))
								{
									return;
								}
								this.PressedDecreaseCameraSpeedG3();
								return;
							}
							else
							{
								if (!(name == "LevelLANButton"))
								{
									return;
								}
								this.PressedDecreaseLevelLAN();
								return;
							}
						}
						else if (num != 518515303U)
						{
							if (num != 553448567U)
							{
								if (num != 652791872U)
								{
									return;
								}
								if (!(name == "ButtonImagesG4Button"))
								{
									return;
								}
								this.PressedDecreaseButtonImagesG4();
								return;
							}
							else
							{
								if (!(name == "LevelHostButton"))
								{
									return;
								}
								this.PressedDecreaseLevelHost();
								return;
							}
						}
						else
						{
							if (!(name == "ObjectGlowButton"))
							{
								return;
							}
							this.PressedDecreaseObjectGlow();
							return;
						}
					}
					else if (num <= 716395086U)
					{
						if (num != 666998846U)
						{
							if (num != 716395086U)
							{
								return;
							}
							if (!(name == "KeySelectRight"))
							{
								return;
							}
							this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
							this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeyUseHealth").GetComponent<Selectable>();
							return;
						}
						else
						{
							if (!(name == "ButtonImagesG2Button"))
							{
								return;
							}
							this.PressedDecreaseButtonImagesG2();
							return;
						}
					}
					else if (num != 717852999U)
					{
						if (num != 760492055U)
						{
							if (num != 805508236U)
							{
								return;
							}
							if (!(name == "FullScreenButton"))
							{
								return;
							}
							this.PressedDecreaseFullScreen();
							return;
						}
						else
						{
							if (!(name == "BloodButton"))
							{
								return;
							}
							this.PressedDecreaseBloodType();
							return;
						}
					}
					else
					{
						if (!(name == "MonitorNumButton"))
						{
							return;
						}
						this.PressedDecreaseMonitorNum();
						return;
					}
				}
				else if (num <= 1124194435U)
				{
					if (num <= 975451603U)
					{
						if (num <= 828885775U)
						{
							if (num != 808211682U)
							{
								if (num != 828885775U)
								{
									return;
								}
								if (!(name == "SkinColor"))
								{
									return;
								}
								this.gc.mainGUI.characterCreationScript.DecreaseAppearance("SkinColor");
								return;
							}
							else
							{
								if (!(name == "ShowPlayerIdentifierButton"))
								{
									return;
								}
								this.PressedIncreaseShowPlayerIdentifier();
								return;
							}
						}
						else if (num != 904627170U)
						{
							if (num != 968434477U)
							{
								if (num != 975451603U)
								{
									return;
								}
								if (!(name == "ButtonImagesG1Button"))
								{
									return;
								}
								this.PressedDecreaseButtonImagesG1();
								return;
							}
							else
							{
								if (!(name == "KeySelectNext"))
								{
									return;
								}
								this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
								this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeyInventory").GetComponent<Selectable>();
								return;
							}
						}
						else
						{
							if (!(name == "VibrationG4Button"))
							{
								return;
							}
							this.PressedDecreaseVibrationG4();
							return;
						}
					}
					else if (num <= 1008259114U)
					{
						if (num != 998067293U)
						{
							if (num != 1008259114U)
							{
								return;
							}
							if (!(name == "EyesColor"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.DecreaseAppearance("EyesColor");
							return;
						}
						else
						{
							if (!(name == "LightingButton"))
							{
								return;
							}
							this.PressedDecreaseLightingType();
							return;
						}
					}
					else if (num != 1088421257U)
					{
						if (num != 1123236197U)
						{
							if (num != 1124194435U)
							{
								return;
							}
							if (!(name == "AutoAimButton"))
							{
								return;
							}
							this.PressedIncreaseAutoAim();
							return;
						}
						else
						{
							if (!(name == "ButtonImagesG3Button"))
							{
								return;
							}
							this.PressedDecreaseButtonImagesG3();
							return;
						}
					}
					else
					{
						if (!(name == "ProfanityFilterButton"))
						{
							return;
						}
						this.PressedIncreaseProfanityFilter();
						return;
					}
				}
				else if (num <= 1341463199U)
				{
					if (num <= 1150364007U)
					{
						if (num != 1137421274U)
						{
							if (num != 1150364007U)
							{
								return;
							}
							if (!(name == "AutoEquipWeaponsButton"))
							{
								return;
							}
							this.PressedIncreaseAutoEquipWeapons();
							return;
						}
						else
						{
							if (!(name == "TwitchRewardsButton"))
							{
								return;
							}
							this.PressedIncreaseTwitchRewards();
							return;
						}
					}
					else if (num != 1198330850U)
					{
						if (num != 1297289354U)
						{
							if (num != 1341463199U)
							{
								return;
							}
							if (!(name == "ResolutionButton"))
							{
								return;
							}
							this.PressedDecreaseResolution();
							return;
						}
						else
						{
							if (!(name == "CameraSpeedG4Button"))
							{
								return;
							}
							this.PressedDecreaseCameraSpeedG4();
							return;
						}
					}
					else
					{
						if (!(name == "NoButton"))
						{
							return;
						}
						this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
						if (this.gc.mainGUI.openedCharacterCreation)
						{
							if (this.gc.mainGUI.characterCreationScript.deletePrompt.gameObject.activeSelf)
							{
								this.curSelected = this.gc.mainGUI.characterCreationScript.deletePrompt.Find("YesButton").GetComponent<Selectable>();
							}
							else if (this.gc.mainGUI.characterCreationScript.savePrompt.gameObject.activeSelf)
							{
								this.curSelected = this.gc.mainGUI.characterCreationScript.savePrompt.Find("YesButton").GetComponent<Selectable>();
							}
							else if (this.gc.mainGUI.characterCreationScript.clearCharacterPrompt.gameObject.activeSelf)
							{
								this.curSelected = this.gc.mainGUI.characterCreationScript.clearCharacterPrompt.Find("YesButton").GetComponent<Selectable>();
							}
							else if (this.gc.mainGUI.characterCreationScript.cancelPrompt.gameObject.activeSelf)
							{
								this.curSelected = this.gc.mainGUI.characterCreationScript.cancelPrompt.Find("YesButton").GetComponent<Selectable>();
							}
						}
						else
						{
							this.curSelected = this.yesNoScreen.transform.Find("YesButton").GetComponent<Selectable>();
						}
						this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
						return;
					}
				}
				else if (num <= 1474587545U)
				{
					if (num != 1396878979U)
					{
						if (num != 1447535157U)
						{
							if (num != 1474587545U)
							{
								return;
							}
							if (!(name == "KeySelectUp"))
							{
								return;
							}
							this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
							this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeyAttack").GetComponent<Selectable>();
							return;
						}
						else
						{
							if (!(name == "KeySelectLeft"))
							{
								return;
							}
							this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
							this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeyInteract").GetComponent<Selectable>();
							return;
						}
					}
					else
					{
						if (!(name == "TimerOnButton"))
						{
							return;
						}
						this.PressedIncreaseTimerOn();
						return;
					}
				}
				else if (num != 1496202877U)
				{
					if (num != 1566879930U)
					{
						if (num != 1582156543U)
						{
							return;
						}
						if (!(name == "FourPlayerCameraButton"))
						{
							return;
						}
						this.PressedDecrease4PlayerCamera();
						return;
					}
					else
					{
						if (!(name == "AlienFXButton"))
						{
							return;
						}
						this.PressedDecreaseAlienFX();
						return;
					}
				}
				else
				{
					if (!(name == "ControllerTypeButton"))
					{
						return;
					}
					this.PressedIncreaseControllerType();
					return;
				}
			}
			else if (num <= 2912455995U)
			{
				if (num <= 2303352797U)
				{
					if (num <= 1827041476U)
					{
						if (num <= 1658594425U)
						{
							if (num != 1600691649U)
							{
								if (num != 1658594425U)
								{
									return;
								}
								if (!(name == "TwitchLevelFeelingsButton"))
								{
									return;
								}
								this.PressedIncreaseTwitchLevelFeelings();
								return;
							}
							else
							{
								if (!(name == "KeySelectPrev"))
								{
									return;
								}
								this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
								this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeyQuests").GetComponent<Selectable>();
								return;
							}
						}
						else if (num != 1685348939U)
						{
							if (num != 1764697546U)
							{
								if (num != 1827041476U)
								{
									return;
								}
								if (!(name == "Accuracy"))
								{
									return;
								}
								this.gc.mainGUI.characterCreationScript.DecreaseStat("Accuracy");
								return;
							}
							else
							{
								if (!(name == "AutoSortInventoryButton"))
								{
									return;
								}
								this.PressedDecreaseAutoSortInventory();
								return;
							}
						}
						else
						{
							if (!(name == "TwitchOnButton"))
							{
								return;
							}
							this.PressedIncreaseTwitchOn();
							return;
						}
					}
					else if (num <= 2000630823U)
					{
						if (num != 1953463430U)
						{
							if (num != 2000630823U)
							{
								return;
							}
							if (!(name == "FilterButton"))
							{
								return;
							}
							this.PressedDecreaseFilter();
							return;
						}
						else
						{
							if (!(name == "VSyncButton"))
							{
								return;
							}
							this.PressedIncreaseVSync();
							return;
						}
					}
					else if (num != 2122534206U)
					{
						if (num != 2250338118U)
						{
							if (num != 2303352797U)
							{
								return;
							}
							if (!(name == "BodyType"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.DecreaseAppearance("BodyType");
							return;
						}
						else
						{
							if (!(name == "Endurance"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.DecreaseStat("Endurance");
							return;
						}
					}
					else
					{
						if (!(name == "FontSelectionButton"))
						{
							return;
						}
						this.PressedDecreaseFontSelection();
						return;
					}
				}
				else if (num <= 2558937757U)
				{
					if (num <= 2444304211U)
					{
						if (num != 2317191019U)
						{
							if (num != 2444304211U)
							{
								return;
							}
							if (!(name == "LegsColor"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.DecreaseAppearance("LegsColor");
							return;
						}
						else
						{
							if (!(name == "FanTranslationsOnButton"))
							{
								return;
							}
							this.PressedIncreaseFanTranslationsOn();
							return;
						}
					}
					else if (num != 2450603808U)
					{
						if (num != 2488327516U)
						{
							if (num != 2558937757U)
							{
								return;
							}
							if (!(name == "CameraSpeedG1Button"))
							{
								return;
							}
							this.PressedDecreaseCameraSpeedG1();
							return;
						}
						else
						{
							if (!(name == "Randomize"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.DecreaseAppearance("Randomize");
							return;
						}
					}
					else
					{
						if (!(name == "MinimapButton"))
						{
							return;
						}
						this.PressedDecreaseMinimap();
						return;
					}
				}
				else if (num <= 2754621195U)
				{
					if (num != 2632266888U)
					{
						if (num != 2727662140U)
						{
							if (num != 2754621195U)
							{
								return;
							}
							if (!(name == "KeyMenuJ"))
							{
								return;
							}
							this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
							this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeyStats").GetComponent<Selectable>();
							return;
						}
						else
						{
							if (!(name == "HairColor"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.DecreaseAppearance("HairColor");
							return;
						}
					}
					else
					{
						if (!(name == "BodyColor"))
						{
							return;
						}
						this.gc.mainGUI.characterCreationScript.DecreaseAppearance("BodyColor");
						return;
					}
				}
				else if (num != 2787958500U)
				{
					if (num != 2790108671U)
					{
						if (num != 2912455995U)
						{
							return;
						}
						if (!(name == "SlowMotionMenus1PButton"))
						{
							return;
						}
						this.PressedIncreaseSlowMotionMenus();
						return;
					}
					else
					{
						if (!(name == "TwitchTraitsButton"))
						{
							return;
						}
						this.PressedIncreaseTwitchTraits();
						return;
					}
				}
				else
				{
					if (!(name == "CameraSpeedG2Button"))
					{
						return;
					}
					this.PressedDecreaseCameraSpeedG2();
					return;
				}
			}
			else if (num <= 3646114723U)
			{
				if (num <= 3248520825U)
				{
					if (num <= 3114318773U)
					{
						if (num != 2981884079U)
						{
							if (num != 3114318773U)
							{
								return;
							}
							if (!(name == "VibrationG1Button"))
							{
								return;
							}
							this.PressedDecreaseVibrationG1();
							return;
						}
						else
						{
							if (!(name == "StartingHeadPiece"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.DecreaseAppearance("StartingHeadPiece");
							return;
						}
					}
					else if (num != 3134539590U)
					{
						if (num != 3143236859U)
						{
							if (num != 3248520825U)
							{
								return;
							}
							if (!(name == "FacialHair"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.DecreaseAppearance("FacialHair");
							return;
						}
						else
						{
							if (!(name == "FreezeFrameButton"))
							{
								return;
							}
							this.PressedDecreaseFreezeFrames();
							return;
						}
					}
					else
					{
						if (!(name == "MusicVolumeButton"))
						{
							return;
						}
						this.PressedDecreaseMusicVolume();
						return;
					}
				}
				else if (num <= 3421893605U)
				{
					if (num != 3387553777U)
					{
						if (num != 3421893605U)
						{
							return;
						}
						if (!(name == "ScreenShakeButton"))
						{
							return;
						}
						this.PressedDecreaseScreenShake();
						return;
					}
					else
					{
						if (!(name == "HairType"))
						{
							return;
						}
						this.gc.mainGUI.characterCreationScript.DecreaseAppearance("HairType");
						return;
					}
				}
				else if (num != 3434380876U)
				{
					if (num != 3614746196U)
					{
						if (num != 3646114723U)
						{
							return;
						}
						if (!(name == "VibrationG3Button"))
						{
							return;
						}
						this.PressedDecreaseVibrationG3();
						return;
					}
					else
					{
						if (!(name == "SoundWhenUnfocusedButton"))
						{
							return;
						}
						this.PressedIncreaseSoundWhenUnfocused();
						return;
					}
				}
				else
				{
					if (!(name == "ShowNPCIdentifierButton"))
					{
						return;
					}
					this.PressedIncreaseShowNPCIdentifier();
					return;
				}
			}
			else if (num <= 3718440122U)
			{
				if (num <= 3702818845U)
				{
					if (num != 3662480336U)
					{
						if (num != 3702818845U)
						{
							return;
						}
						if (!(name == "MultFilterSpecific"))
						{
							return;
						}
						if (!this.gc.usingUWP && !this.gc.usingGDK && !this.gc.usingUNetMatchmaking)
						{
							this.PressedIncreaseMultFilterSpecific();
							return;
						}
					}
					else
					{
						if (!(name == "Strength"))
						{
							return;
						}
						this.gc.mainGUI.characterCreationScript.DecreaseStat("Strength");
						return;
					}
				}
				else if (num != 3708622878U)
				{
					if (num != 3712809021U)
					{
						if (num != 3718440122U)
						{
							return;
						}
						if (!(name == "TwitchVoteDurationButton"))
						{
							return;
						}
						this.PressedDecreaseTwitchVoteDuration();
						return;
					}
					else
					{
						if (!(name == "EndLevelTimerButton"))
						{
							return;
						}
						this.PressedIncreaseEndLevelTimer();
						return;
					}
				}
				else
				{
					if (!(name == "SFXVolumeButton"))
					{
						return;
					}
					this.PressedDecreaseSFXVolume();
					return;
				}
			}
			else if (num <= 4054151883U)
			{
				if (num != 3801575625U)
				{
					if (num != 4030737619U)
					{
						if (num != 4054151883U)
						{
							return;
						}
						if (!(name == "PlayerLimitButton"))
						{
							return;
						}
						this.PressedDecreasePlayerLimit();
						return;
					}
					else
					{
						if (!(name == "EyesType"))
						{
							return;
						}
						this.gc.mainGUI.characterCreationScript.DecreaseAppearance("EyesType");
						return;
					}
				}
				else
				{
					if (!(name == "RegionButton"))
					{
						return;
					}
					this.PressedDecreaseRegion();
					return;
				}
			}
			else if (num != 4089097703U)
			{
				if (num != 4160062012U)
				{
					if (num != 4181910110U)
					{
						return;
					}
					if (!(name == "SlowMotionCinematic1PButton"))
					{
						return;
					}
					this.PressedIncreaseSlowMotionCinematic();
					return;
				}
				else
				{
					if (!(name == "VibrationG2Button"))
					{
						return;
					}
					this.PressedDecreaseVibrationG2();
					return;
				}
			}
			else
			{
				if (!(name == "CoopCameraButton"))
				{
					return;
				}
				this.PressedDecrease2PlayerCamera();
				return;
			}
		}
	}

	public void SelectRight()
	{
		string name = this.curSelected.name;
		if (name != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 1732638372U)
			{
				if (num <= 808211682U)
				{
					if (num <= 416569228U)
					{
						if (num <= 174817312U)
						{
							if (num <= 97641758U)
							{
								if (num != 14086032U)
								{
									if (num != 97641758U)
									{
										return;
									}
									if (!(name == "TrackpadModeButton"))
									{
										return;
									}
									this.PressedIncreaseTrackpadMode();
									return;
								}
								else
								{
									if (!(name == "ChunkPackModeButton"))
									{
										return;
									}
									this.PressedIncreaseChunkPackMode();
									return;
								}
							}
							else if (num != 104815668U)
							{
								if (num != 108336954U)
								{
									if (num != 174817312U)
									{
										return;
									}
									if (!(name == "Speed"))
									{
										return;
									}
									this.gc.mainGUI.characterCreationScript.IncreaseStat("Speed");
								}
								else
								{
									if (!(name == "SoftwareCursorButton"))
									{
										return;
									}
									this.PressedIncreaseSoftwareCursor();
									return;
								}
							}
							else
							{
								if (!(name == "PlayerNumButton"))
								{
									return;
								}
								this.PressedIncreasePlayerNum();
								this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
								return;
							}
						}
						else if (num <= 256883013U)
						{
							if (num != 211358184U)
							{
								if (num != 256883013U)
								{
									return;
								}
								if (!(name == "PvpButton"))
								{
									return;
								}
								this.PressedIncreasePvp();
								return;
							}
							else
							{
								if (!(name == "ChangeSaveSlotButton"))
								{
									return;
								}
								this.PressedIncreaseSaveSlot();
								return;
							}
						}
						else if (num != 331057638U)
						{
							if (num != 341805292U)
							{
								if (num != 416569228U)
								{
									return;
								}
								if (!(name == "LevelLANButton"))
								{
									return;
								}
								this.PressedIncreaseLevelLAN();
								return;
							}
							else
							{
								if (!(name == "CameraSpeedKeyboardButton"))
								{
									return;
								}
								this.PressedIncreaseCameraSpeedKeyboard();
								return;
							}
						}
						else
						{
							if (!(name == "DamageNumbersButton"))
							{
								return;
							}
							this.PressedIncreaseDamageNumbers();
							return;
						}
					}
					else if (num <= 652791872U)
					{
						if (num <= 518515303U)
						{
							if (num != 431456459U)
							{
								if (num != 518515303U)
								{
									return;
								}
								if (!(name == "ObjectGlowButton"))
								{
									return;
								}
								this.PressedIncreaseObjectGlow();
								return;
							}
							else
							{
								if (!(name == "CameraSpeedG3Button"))
								{
									return;
								}
								this.PressedIncreaseCameraSpeedG3();
								return;
							}
						}
						else if (num != 552047016U)
						{
							if (num != 553448567U)
							{
								if (num != 652791872U)
								{
									return;
								}
								if (!(name == "ButtonImagesG4Button"))
								{
									return;
								}
								this.PressedIncreaseButtonImagesG4();
								return;
							}
							else
							{
								if (!(name == "LevelHostButton"))
								{
									return;
								}
								this.PressedIncreaseLevelHost();
								return;
							}
						}
						else
						{
							if (!(name == "KeyAttack"))
							{
								return;
							}
							this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
							this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeySelectUp").GetComponent<Selectable>();
							return;
						}
					}
					else if (num <= 717852999U)
					{
						if (num != 666998846U)
						{
							if (num != 717852999U)
							{
								return;
							}
							if (!(name == "MonitorNumButton"))
							{
								return;
							}
							this.PressedIncreaseMonitorNum();
							return;
						}
						else
						{
							if (!(name == "ButtonImagesG2Button"))
							{
								return;
							}
							this.PressedIncreaseButtonImagesG2();
							return;
						}
					}
					else if (num != 760492055U)
					{
						if (num != 805508236U)
						{
							if (num != 808211682U)
							{
								return;
							}
							if (!(name == "ShowPlayerIdentifierButton"))
							{
								return;
							}
							this.PressedIncreaseShowPlayerIdentifier();
							return;
						}
						else
						{
							if (!(name == "FullScreenButton"))
							{
								return;
							}
							this.PressedIncreaseFullScreen();
							return;
						}
					}
					else
					{
						if (!(name == "BloodButton"))
						{
							return;
						}
						this.PressedIncreaseBloodType();
						return;
					}
				}
				else if (num <= 1137421274U)
				{
					if (num <= 998067293U)
					{
						if (num <= 866762279U)
						{
							if (num != 828885775U)
							{
								if (num != 866762279U)
								{
									return;
								}
								if (!(name == "KeyStats"))
								{
									return;
								}
								this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
								this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeyMenuJ").GetComponent<Selectable>();
								return;
							}
							else
							{
								if (!(name == "SkinColor"))
								{
									return;
								}
								this.gc.mainGUI.characterCreationScript.IncreaseAppearance("SkinColor");
								return;
							}
						}
						else if (num != 904627170U)
						{
							if (num != 975451603U)
							{
								if (num != 998067293U)
								{
									return;
								}
								if (!(name == "LightingButton"))
								{
									return;
								}
								this.PressedIncreaseLightingType();
								return;
							}
							else
							{
								if (!(name == "ButtonImagesG1Button"))
								{
									return;
								}
								this.PressedIncreaseButtonImagesG1();
								return;
							}
						}
						else
						{
							if (!(name == "VibrationG4Button"))
							{
								return;
							}
							this.PressedIncreaseVibrationG4();
							return;
						}
					}
					else if (num <= 1088421257U)
					{
						if (num != 1008259114U)
						{
							if (num != 1088421257U)
							{
								return;
							}
							if (!(name == "ProfanityFilterButton"))
							{
								return;
							}
							this.PressedIncreaseProfanityFilter();
							return;
						}
						else
						{
							if (!(name == "EyesColor"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.IncreaseAppearance("EyesColor");
							return;
						}
					}
					else if (num != 1123236197U)
					{
						if (num != 1124194435U)
						{
							if (num != 1137421274U)
							{
								return;
							}
							if (!(name == "TwitchRewardsButton"))
							{
								return;
							}
							this.PressedIncreaseTwitchRewards();
							return;
						}
						else
						{
							if (!(name == "AutoAimButton"))
							{
								return;
							}
							this.PressedIncreaseAutoAim();
							return;
						}
					}
					else
					{
						if (!(name == "ButtonImagesG3Button"))
						{
							return;
						}
						this.PressedIncreaseButtonImagesG3();
						return;
					}
				}
				else if (num <= 1396878979U)
				{
					if (num <= 1262802929U)
					{
						if (num != 1150364007U)
						{
							if (num != 1262802929U)
							{
								return;
							}
							if (!(name == "KeyUseHealth"))
							{
								return;
							}
							this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
							this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeySelectRight").GetComponent<Selectable>();
							return;
						}
						else
						{
							if (!(name == "AutoEquipWeaponsButton"))
							{
								return;
							}
							this.PressedIncreaseAutoEquipWeapons();
							return;
						}
					}
					else if (num != 1297289354U)
					{
						if (num != 1341463199U)
						{
							if (num != 1396878979U)
							{
								return;
							}
							if (!(name == "TimerOnButton"))
							{
								return;
							}
							this.PressedIncreaseTimerOn();
							return;
						}
						else
						{
							if (!(name == "ResolutionButton"))
							{
								return;
							}
							this.PressedIncreaseResolution();
							return;
						}
					}
					else
					{
						if (!(name == "CameraSpeedG4Button"))
						{
							return;
						}
						this.PressedIncreaseCameraSpeedG4();
						return;
					}
				}
				else if (num <= 1582156543U)
				{
					if (num != 1496202877U)
					{
						if (num != 1566879930U)
						{
							if (num != 1582156543U)
							{
								return;
							}
							if (!(name == "FourPlayerCameraButton"))
							{
								return;
							}
							this.PressedIncrease4PlayerCamera();
							return;
						}
						else
						{
							if (!(name == "AlienFXButton"))
							{
								return;
							}
							this.PressedIncreaseAlienFX();
							return;
						}
					}
					else
					{
						if (!(name == "ControllerTypeButton"))
						{
							return;
						}
						this.PressedIncreaseControllerType();
						return;
					}
				}
				else if (num != 1658594425U)
				{
					if (num != 1685348939U)
					{
						if (num != 1732638372U)
						{
							return;
						}
						if (!(name == "YesButton"))
						{
							return;
						}
						this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
						if (this.gc.mainGUI.openedCharacterCreation)
						{
							if (this.gc.mainGUI.characterCreationScript.deletePrompt.gameObject.activeSelf)
							{
								this.curSelected = this.gc.mainGUI.characterCreationScript.deletePrompt.Find("NoButton").GetComponent<Selectable>();
							}
							else if (this.gc.mainGUI.characterCreationScript.savePrompt.gameObject.activeSelf)
							{
								this.curSelected = this.gc.mainGUI.characterCreationScript.savePrompt.Find("NoButton").GetComponent<Selectable>();
							}
							else if (this.gc.mainGUI.characterCreationScript.clearCharacterPrompt.gameObject.activeSelf)
							{
								this.curSelected = this.gc.mainGUI.characterCreationScript.clearCharacterPrompt.Find("NoButton").GetComponent<Selectable>();
							}
							else if (this.gc.mainGUI.characterCreationScript.cancelPrompt.gameObject.activeSelf)
							{
								this.curSelected = this.gc.mainGUI.characterCreationScript.cancelPrompt.Find("NoButton").GetComponent<Selectable>();
							}
						}
						else
						{
							this.curSelected = this.yesNoScreen.transform.Find("NoButton").GetComponent<Selectable>();
						}
						this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
						return;
					}
					else
					{
						if (!(name == "TwitchOnButton"))
						{
							return;
						}
						this.PressedIncreaseTwitchOn();
						return;
					}
				}
				else
				{
					if (!(name == "TwitchLevelFeelingsButton"))
					{
						return;
					}
					this.PressedIncreaseTwitchLevelFeelings();
					return;
				}
			}
			else if (num <= 3114318773U)
			{
				if (num <= 2450603808U)
				{
					if (num <= 2122534206U)
					{
						if (num <= 1827041476U)
						{
							if (num != 1764697546U)
							{
								if (num != 1827041476U)
								{
									return;
								}
								if (!(name == "Accuracy"))
								{
									return;
								}
								this.gc.mainGUI.characterCreationScript.IncreaseStat("Accuracy");
								return;
							}
							else
							{
								if (!(name == "AutoSortInventoryButton"))
								{
									return;
								}
								this.PressedIncreaseAutoSortInventory();
								return;
							}
						}
						else if (num != 1953463430U)
						{
							if (num != 2000630823U)
							{
								if (num != 2122534206U)
								{
									return;
								}
								if (!(name == "FontSelectionButton"))
								{
									return;
								}
								this.PressedIncreaseFontSelection();
								return;
							}
							else
							{
								if (!(name == "FilterButton"))
								{
									return;
								}
								this.PressedIncreaseFilter();
								return;
							}
						}
						else
						{
							if (!(name == "VSyncButton"))
							{
								return;
							}
							this.PressedIncreaseVSync();
							return;
						}
					}
					else if (num <= 2303352797U)
					{
						if (num != 2250338118U)
						{
							if (num != 2303352797U)
							{
								return;
							}
							if (!(name == "BodyType"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.IncreaseAppearance("BodyType");
							return;
						}
						else
						{
							if (!(name == "Endurance"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.IncreaseStat("Endurance");
							return;
						}
					}
					else if (num != 2317191019U)
					{
						if (num != 2444304211U)
						{
							if (num != 2450603808U)
							{
								return;
							}
							if (!(name == "MinimapButton"))
							{
								return;
							}
							this.PressedIncreaseMinimap();
							return;
						}
						else
						{
							if (!(name == "LegsColor"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.IncreaseAppearance("LegsColor");
							return;
						}
					}
					else
					{
						if (!(name == "FanTranslationsOnButton"))
						{
							return;
						}
						this.PressedIncreaseFanTranslationsOn();
						return;
					}
				}
				else if (num <= 2727662140U)
				{
					if (num <= 2558937757U)
					{
						if (num != 2488327516U)
						{
							if (num != 2558937757U)
							{
								return;
							}
							if (!(name == "CameraSpeedG1Button"))
							{
								return;
							}
							this.PressedIncreaseCameraSpeedG1();
							return;
						}
						else
						{
							if (!(name == "Randomize"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.IncreaseAppearance("Randomize");
							return;
						}
					}
					else if (num != 2599024391U)
					{
						if (num != 2632266888U)
						{
							if (num != 2727662140U)
							{
								return;
							}
							if (!(name == "HairColor"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.IncreaseAppearance("HairColor");
							return;
						}
						else
						{
							if (!(name == "BodyColor"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.IncreaseAppearance("BodyColor");
							return;
						}
					}
					else
					{
						if (!(name == "KeyQuests"))
						{
							return;
						}
						this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
						this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeySelectPrev").GetComponent<Selectable>();
						return;
					}
				}
				else if (num <= 2912455995U)
				{
					if (num != 2787958500U)
					{
						if (num != 2790108671U)
						{
							if (num != 2912455995U)
							{
								return;
							}
							if (!(name == "SlowMotionMenus1PButton"))
							{
								return;
							}
							this.PressedIncreaseSlowMotionMenus();
							return;
						}
						else
						{
							if (!(name == "TwitchTraitsButton"))
							{
								return;
							}
							this.PressedIncreaseTwitchTraits();
							return;
						}
					}
					else
					{
						if (!(name == "CameraSpeedG2Button"))
						{
							return;
						}
						this.PressedIncreaseCameraSpeedG2();
						return;
					}
				}
				else if (num != 2981884079U)
				{
					if (num != 3070309326U)
					{
						if (num != 3114318773U)
						{
							return;
						}
						if (!(name == "VibrationG1Button"))
						{
							return;
						}
						this.PressedIncreaseVibrationG1();
						return;
					}
					else
					{
						if (!(name == "KeyCancel"))
						{
							return;
						}
						this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
						this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeySelectDown").GetComponent<Selectable>();
						return;
					}
				}
				else
				{
					if (!(name == "StartingHeadPiece"))
					{
						return;
					}
					this.gc.mainGUI.characterCreationScript.IncreaseAppearance("StartingHeadPiece");
					return;
				}
			}
			else if (num <= 3662480336U)
			{
				if (num <= 3387553777U)
				{
					if (num <= 3143236859U)
					{
						if (num != 3134539590U)
						{
							if (num != 3143236859U)
							{
								return;
							}
							if (!(name == "FreezeFrameButton"))
							{
								return;
							}
							this.PressedIncreaseFreezeFrame();
							return;
						}
						else
						{
							if (!(name == "MusicVolumeButton"))
							{
								return;
							}
							this.PressedIncreaseMusicVolume();
							return;
						}
					}
					else if (num != 3248520825U)
					{
						if (num != 3297344824U)
						{
							if (num != 3387553777U)
							{
								return;
							}
							if (!(name == "HairType"))
							{
								return;
							}
							this.gc.mainGUI.characterCreationScript.IncreaseAppearance("HairType");
							return;
						}
						else
						{
							if (!(name == "KeyInventory"))
							{
								return;
							}
							this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
							this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeySelectNext").GetComponent<Selectable>();
							return;
						}
					}
					else
					{
						if (!(name == "FacialHair"))
						{
							return;
						}
						this.gc.mainGUI.characterCreationScript.IncreaseAppearance("FacialHair");
						return;
					}
				}
				else if (num <= 3434380876U)
				{
					if (num != 3421893605U)
					{
						if (num != 3434380876U)
						{
							return;
						}
						if (!(name == "ShowNPCIdentifierButton"))
						{
							return;
						}
						this.PressedIncreaseShowNPCIdentifier();
						return;
					}
					else
					{
						if (!(name == "ScreenShakeButton"))
						{
							return;
						}
						this.PressedIncreaseScreenShake();
						return;
					}
				}
				else if (num != 3614746196U)
				{
					if (num != 3646114723U)
					{
						if (num != 3662480336U)
						{
							return;
						}
						if (!(name == "Strength"))
						{
							return;
						}
						this.gc.mainGUI.characterCreationScript.IncreaseStat("Strength");
						return;
					}
					else
					{
						if (!(name == "VibrationG3Button"))
						{
							return;
						}
						this.PressedIncreaseVibrationG3();
						return;
					}
				}
				else
				{
					if (!(name == "SoundWhenUnfocusedButton"))
					{
						return;
					}
					this.PressedIncreaseSoundWhenUnfocused();
					return;
				}
			}
			else if (num <= 3801575625U)
			{
				if (num <= 3708622878U)
				{
					if (num != 3702818845U)
					{
						if (num != 3708622878U)
						{
							return;
						}
						if (!(name == "SFXVolumeButton"))
						{
							return;
						}
						this.PressedIncreaseSFXVolume();
						return;
					}
					else
					{
						if (!(name == "MultFilterSpecific"))
						{
							return;
						}
						if (!this.gc.usingUWP && !this.gc.usingGDK && !this.gc.usingUNetMatchmaking)
						{
							this.PressedIncreaseMultFilterSpecific();
							return;
						}
					}
				}
				else if (num != 3712809021U)
				{
					if (num != 3718440122U)
					{
						if (num != 3801575625U)
						{
							return;
						}
						if (!(name == "RegionButton"))
						{
							return;
						}
						this.PressedIncreaseRegion();
						return;
					}
					else
					{
						if (!(name == "TwitchVoteDurationButton"))
						{
							return;
						}
						this.PressedIncreaseTwitchVoteDuration();
						return;
					}
				}
				else
				{
					if (!(name == "EndLevelTimerButton"))
					{
						return;
					}
					this.PressedIncreaseEndLevelTimer();
					return;
				}
			}
			else if (num <= 4054151883U)
			{
				if (num != 3844944978U)
				{
					if (num != 4030737619U)
					{
						if (num != 4054151883U)
						{
							return;
						}
						if (!(name == "PlayerLimitButton"))
						{
							return;
						}
						this.PressedIncreasePlayerLimit();
						return;
					}
					else
					{
						if (!(name == "EyesType"))
						{
							return;
						}
						this.gc.mainGUI.characterCreationScript.IncreaseAppearance("EyesType");
						return;
					}
				}
				else
				{
					if (!(name == "KeyInteract"))
					{
						return;
					}
					this.curSelected.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
					this.curSelected = this.controlSetupContent.transform.Find("GamepadControls").transform.Find("KeySelectLeft").GetComponent<Selectable>();
					return;
				}
			}
			else if (num != 4089097703U)
			{
				if (num != 4160062012U)
				{
					if (num != 4181910110U)
					{
						return;
					}
					if (!(name == "SlowMotionCinematic1PButton"))
					{
						return;
					}
					this.PressedIncreaseSlowMotionCinematic();
					return;
				}
				else
				{
					if (!(name == "VibrationG2Button"))
					{
						return;
					}
					this.PressedIncreaseVibrationG2();
					return;
				}
			}
			else
			{
				if (!(name == "CoopCameraButton"))
				{
					return;
				}
				this.PressedIncrease2PlayerCamera();
				return;
			}
		}
	}

	public void SelectButton()
	{
		if (this.curSelected == null)
		{
			return;
		}
		if (this.curSelected.name.Contains("GameListing"))
		{
			this.curSelected.GetComponent<MenuButtonHelper>().PressedJoinMatch();
			return;
		}
		if (this.curSelected.name.Contains("CampaignListing"))
		{
			this.curSelected.GetComponent<MenuButtonHelper>().PressedLoadCampaign();
			return;
		}
		if (this.curSelected.name.Contains("ChunkPackListing"))
		{
			this.curSelected.GetComponent<MenuButtonHelper>().PressedLoadChunkPack();
			return;
		}
		string name = this.curSelected.name;
		if (name != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 2421891546U)
			{
				if (num <= 981788974U)
				{
					if (num <= 571198215U)
					{
						if (num <= 289142241U)
						{
							if (num <= 230025659U)
							{
								if (num != 198460128U)
								{
									if (num != 200234906U)
									{
										if (num != 230025659U)
										{
											return;
										}
										if (!(name == "HomeBaseButton"))
										{
											return;
										}
										this.PressedHomeBase();
										return;
									}
									else
									{
										if (!(name == "StartHostMatchButton"))
										{
											return;
										}
										this.PressedStartHostMatch();
										return;
									}
								}
								else
								{
									if (!(name == "KeySelectDown"))
									{
										return;
									}
									this.PressedChangeKey("SelectDown");
									return;
								}
							}
							else if (num <= 275344288U)
							{
								if (num != 241159261U)
								{
									if (num != 275344288U)
									{
										return;
									}
									if (!(name == "GoBackButtonMultiplayerJoin"))
									{
										return;
									}
									this.PressedCloseMultiplayerJoin();
									return;
								}
								else
								{
									if (!(name == "GoBackButtonMultiplayerSettings"))
									{
										return;
									}
									this.PressedCloseMultiplayerSettings();
									return;
								}
							}
							else if (num != 282896777U)
							{
								if (num != 289142241U)
								{
									return;
								}
								if (!(name == "ResetDefaultsButtonTwitch"))
								{
									return;
								}
								this.PressedResetDefaultsTwitch();
								return;
							}
							else
							{
								if (!(name == "GoBackCampaignMenu"))
								{
									return;
								}
								this.PressedCloseCampaignMenu();
								return;
							}
						}
						else if (num <= 521190943U)
						{
							if (num != 426317958U)
							{
								if (num != 485187839U)
								{
									if (num != 521190943U)
									{
										return;
									}
									if (!(name == "OKButton"))
									{
										return;
									}
									this.PressedOKButton();
									return;
								}
								else
								{
									if (!(name == "LoadCampaignButton"))
									{
										return;
									}
									this.PressedLoadCampaign();
									return;
								}
							}
							else
							{
								if (!(name == "MultiplayerLANButton"))
								{
									return;
								}
								this.PressedMultiplayerLAN();
								return;
							}
						}
						else if (num <= 552047016U)
						{
							if (num != 537642977U)
							{
								if (num != 552047016U)
								{
									return;
								}
								if (!(name == "KeyAttack"))
								{
									return;
								}
								this.PressedChangeKey("Attack");
								return;
							}
							else
							{
								if (!(name == "StartButton4"))
								{
									return;
								}
								this.PressedStartGame(4);
								return;
							}
						}
						else if (num != 554420596U)
						{
							if (num != 571198215U)
							{
								return;
							}
							if (!(name == "StartButton2"))
							{
								return;
							}
							this.PressedStartGame(2);
							return;
						}
						else
						{
							if (!(name == "StartButton3"))
							{
								return;
							}
							this.PressedStartGame(3);
							return;
						}
					}
					else if (num <= 865888232U)
					{
						if (num <= 724431748U)
						{
							if (num != 575292758U)
							{
								if (num != 716395086U)
								{
									if (num != 724431748U)
									{
										return;
									}
									if (!(name == "QuickStartButton"))
									{
										return;
									}
									this.OpenCharSelect("QuickStart");
									return;
								}
								else
								{
									if (!(name == "KeySelectRight"))
									{
										return;
									}
									this.PressedChangeKey("SelectRight");
									return;
								}
							}
							else
							{
								if (!(name == "MultiplayerSettingsButton"))
								{
									return;
								}
								this.PressedMultiplayerSettings();
								return;
							}
						}
						else if (num <= 781531799U)
						{
							if (num != 745975525U)
							{
								if (num != 781531799U)
								{
									return;
								}
								if (!(name == "GoBackButtonMultiplayerMenu"))
								{
									return;
								}
								this.PressedCloseMultiplayerMenu();
								return;
							}
							else
							{
								if (!(name == "StartLANClientButton"))
								{
									return;
								}
								this.PressedStartLANClientButton();
								return;
							}
						}
						else if (num != 818053421U)
						{
							if (num != 865888232U)
							{
								return;
							}
							if (!(name == "DoneButtonGraphics"))
							{
								return;
							}
							if (this.firstGraphicsSelect.activeSelf)
							{
								this.CloseFirstGraphicsSelect();
								return;
							}
							this.PressedCloseSettingsGraphics();
							return;
						}
						else
						{
							if (!(name == "StartButtonGameType"))
							{
								return;
							}
							this.PressedGameTypeQuick();
							return;
						}
					}
					else if (num <= 968434477U)
					{
						if (num <= 867792711U)
						{
							if (num != 866762279U)
							{
								if (num != 867792711U)
								{
									return;
								}
								if (!(name == "RefreshGamesButton"))
								{
									return;
								}
								this.PressedRefreshMatches();
								return;
							}
							else
							{
								if (!(name == "KeyStats"))
								{
									return;
								}
								this.PressedChangeKey("Stats");
								return;
							}
						}
						else if (num != 903242110U)
						{
							if (num != 968434477U)
							{
								return;
							}
							if (!(name == "KeySelectNext"))
							{
								return;
							}
							this.PressedChangeKey("SelectNext");
							return;
						}
						else
						{
							if (!(name == "MultCustomContentMenuButton"))
							{
								return;
							}
							this.PressedCustomContentMenu();
							return;
						}
					}
					else if (num <= 971800864U)
					{
						if (num != 970930779U)
						{
							if (num != 971800864U)
							{
								return;
							}
							name == "ClientPlayerNameButton";
							return;
						}
						else
						{
							if (!(name == "DoneButtonControlSetup"))
							{
								return;
							}
							this.PressedCloseControlSetup();
							return;
						}
					}
					else if (num != 977956807U)
					{
						if (num != 981788974U)
						{
							return;
						}
						if (!(name == "GoBackButtonDailyRun"))
						{
							return;
						}
						this.PressedCloseDailyRunScreen();
						return;
					}
					else
					{
						if (!(name == "DailyRunButton"))
						{
							return;
						}
						this.PressedDailyRunScreen();
						return;
					}
				}
				else if (num <= 1502851619U)
				{
					if (num <= 1198330850U)
					{
						if (num <= 1061777420U)
						{
							if (num == 1000499801U)
							{
								name == "HostPlayerNameButton";
								return;
							}
							if (num != 1007895491U)
							{
								if (num != 1061777420U)
								{
									return;
								}
								if (!(name == "TwoPlayerStartButton"))
								{
									return;
								}
								this.PressedStartGame(2);
								return;
							}
							else
							{
								if (!(name == "ControlSetupButton"))
								{
									return;
								}
								this.PressedControlSetup();
								return;
							}
						}
						else if (num <= 1147545235U)
						{
							if (num != 1074483388U)
							{
								if (num != 1147545235U)
								{
									return;
								}
								if (!(name == "GoBackButtonMultiplayerLAN"))
								{
									return;
								}
								this.PressedCloseMultiplayerLAN();
								return;
							}
							else
							{
								if (!(name == "SettingsButton"))
								{
									return;
								}
								this.PressedSettings();
								return;
							}
						}
						else if (num != 1186588721U)
						{
							if (num != 1198330850U)
							{
								return;
							}
							if (!(name == "NoButton"))
							{
								return;
							}
							this.PressedNoButton();
							return;
						}
						else
						{
							if (!(name == "FrenchButton"))
							{
								return;
							}
							this.PressedChangeLanguage("french");
							return;
						}
					}
					else if (num <= 1375049447U)
					{
						if (num != 1262802929U)
						{
							if (num != 1269438845U)
							{
								if (num != 1375049447U)
								{
									return;
								}
								if (!(name == "StartChunkPackGame"))
								{
									return;
								}
								this.PressedStartChunkPackGame();
								return;
							}
							else
							{
								if (!(name == "CancelConnectingButton"))
								{
									return;
								}
								this.PressedCancelConnectingButton();
								return;
							}
						}
						else
						{
							if (!(name == "KeyUseHealth"))
							{
								return;
							}
							this.PressedChangeKey("UseHealth");
							return;
						}
					}
					else if (num <= 1447535157U)
					{
						if (num != 1414124761U)
						{
							if (num != 1447535157U)
							{
								return;
							}
							if (!(name == "KeySelectLeft"))
							{
								return;
							}
							this.PressedChangeKey("SelectLeft");
							return;
						}
						else
						{
							if (!(name == "LANHostPortButton"))
							{
								return;
							}
							this.virtualKeyboardType = "LANHostPortButton";
							this.AccessVirtualKeyboard();
							return;
						}
					}
					else if (num != 1474587545U)
					{
						if (num != 1502851619U)
						{
							return;
						}
						if (!(name == "EnglishButton"))
						{
							return;
						}
						this.PressedChangeLanguage("english");
						return;
					}
					else
					{
						if (!(name == "KeySelectUp"))
						{
							return;
						}
						this.PressedChangeKey("SelectUp");
						return;
					}
				}
				else if (num <= 1814357638U)
				{
					if (num <= 1651908196U)
					{
						if (num != 1547478332U)
						{
							if (num != 1600691649U)
							{
								if (num != 1651908196U)
								{
									return;
								}
								if (!(name == "LevelEditorButton"))
								{
									return;
								}
								this.PressedOpenLevelEditor();
								return;
							}
							else
							{
								if (!(name == "KeySelectPrev"))
								{
									return;
								}
								this.PressedChangeKey("SelectPrev");
								return;
							}
						}
						else
						{
							if (!(name == "GraphicsButton"))
							{
								return;
							}
							this.PressedSettingsGraphics();
							return;
						}
					}
					else if (num <= 1775436520U)
					{
						if (num != 1732638372U)
						{
							if (num != 1775436520U)
							{
								return;
							}
							if (!(name == "ResumeGame"))
							{
								return;
							}
							this.PressedReturnToGame();
							return;
						}
						else
						{
							if (!(name == "YesButton"))
							{
								return;
							}
							this.PressedYesButton();
							return;
						}
					}
					else if (num != 1805754489U)
					{
						if (num != 1814357638U)
						{
							return;
						}
						if (!(name == "LANPlayerNameButton"))
						{
							return;
						}
						this.virtualKeyboardType = "LANPlayerNameButton";
						this.AccessVirtualKeyboard();
						return;
					}
					else
					{
						if (!(name == "DoneButtonAudio"))
						{
							return;
						}
						this.PressedCloseSettingsAudio();
						return;
					}
				}
				else if (num <= 2129296824U)
				{
					if (num <= 1992677588U)
					{
						if (num != 1911918438U)
						{
							if (num != 1992677588U)
							{
								return;
							}
							if (!(name == "CustomContentMenuButton"))
							{
								return;
							}
							this.PressedCustomContentMenu();
							return;
						}
						else
						{
							if (!(name == "RussianButton"))
							{
								return;
							}
							this.PressedChangeLanguage("russian");
							return;
						}
					}
					else if (num != 2099745109U)
					{
						if (num != 2129296824U)
						{
							return;
						}
						if (!(name == "ResetDefaultsButtonControlSetup"))
						{
							return;
						}
						this.PressedResetDefaultsControlSetup();
						return;
					}
					else
					{
						if (!(name == "DoneButtonGameplay"))
						{
							return;
						}
						this.PressedCloseSettingsGameplay();
						return;
					}
				}
				else if (num <= 2353891288U)
				{
					if (num != 2249787657U)
					{
						if (num != 2353891288U)
						{
							return;
						}
						if (!(name == "MultiplayerMenuButton"))
						{
							return;
						}
						this.PressedMultiplayerMenu();
						return;
					}
					else
					{
						if (!(name == "TwitchChannelButton"))
						{
							return;
						}
						this.virtualKeyboardType = "TwitchChannelButton";
						this.AccessVirtualKeyboard();
						return;
					}
				}
				else if (num != 2353938724U)
				{
					if (num != 2421891546U)
					{
						return;
					}
					if (!(name == "CharacterDescription"))
					{
						return;
					}
					this.virtualKeyboardType = "CharacterDescription";
					this.AccessVirtualKeyboard();
					return;
				}
				else
				{
					if (!(name == "QuickStartExtraChunksButton"))
					{
						return;
					}
					this.PressedQuickStartCustom();
					return;
				}
			}
			else if (num <= 3297344824U)
			{
				if (num <= 2837665157U)
				{
					if (num <= 2608180732U)
					{
						if (num <= 2532811085U)
						{
							if (num != 2432929642U)
							{
								if (num != 2488327516U)
								{
									if (num != 2532811085U)
									{
										return;
									}
									if (!(name == "TwitchOAuthButton"))
									{
										return;
									}
									this.virtualKeyboardType = "TwitchOAuthButton";
									this.AccessVirtualKeyboard();
									return;
								}
								else
								{
									if (!(name == "Randomize"))
									{
										return;
									}
									if (!(this.gc.playerAgent.controllerType == "Gamepad"))
									{
										this.gc.mainGUI.characterCreationScript.RandomizeAppearance();
										return;
									}
									if (!this.gc.playerControl.rewiredPlayer[0].GetButtonDown("MenuJJ"))
									{
										this.gc.mainGUI.characterCreationScript.RandomizeAppearance();
										return;
									}
								}
							}
							else
							{
								if (!(name == "DoneButtonCreditsMenu"))
								{
									return;
								}
								this.PressedCloseCreditsMenu();
								return;
							}
						}
						else if (num <= 2582955467U)
						{
							if (num != 2578947817U)
							{
								if (num != 2582955467U)
								{
									return;
								}
								if (!(name == "DailyRunLeaderboardsButton"))
								{
									return;
								}
								this.PressedDailyRunLeaderboards();
								return;
							}
							else
							{
								if (!(name == "LANClientAddressButton"))
								{
									return;
								}
								this.virtualKeyboardType = "LANClientAddressButton";
								this.AccessVirtualKeyboard();
								return;
							}
						}
						else if (num != 2599024391U)
						{
							if (num != 2608180732U)
							{
								return;
							}
							if (!(name == "ChineseButton"))
							{
								return;
							}
							this.PressedChangeLanguage("schinese");
							return;
						}
						else
						{
							if (!(name == "KeyQuests"))
							{
								return;
							}
							this.PressedChangeKey("Quests");
							return;
						}
					}
					else if (num <= 2725489893U)
					{
						if (num != 2609036161U)
						{
							if (num != 2680989747U)
							{
								if (num != 2725489893U)
								{
									return;
								}
								if (!(name == "StartDailyRunButton"))
								{
									return;
								}
								this.PressedStartDailyRun();
								return;
							}
							else
							{
								if (!(name == "MultiplayerJoinButton"))
								{
									return;
								}
								this.PressedMultiplayerJoin();
								return;
							}
						}
						else
						{
							if (!(name == "GameplayButton"))
							{
								return;
							}
							this.PressedSettingsGameplay();
							return;
						}
					}
					else if (num <= 2810198358U)
					{
						if (num != 2754621195U)
						{
							if (num != 2810198358U)
							{
								return;
							}
							if (!(name == "StartBackButtonGameType"))
							{
								return;
							}
							this.PressedCloseGameTypeSelect();
							return;
						}
						else
						{
							if (!(name == "KeyMenuJ"))
							{
								return;
							}
							this.PressedChangeKey("MenuJ");
							return;
						}
					}
					else if (num != 2815892364U)
					{
						if (num != 2837665157U)
						{
							return;
						}
						if (!(name == "TwitchNameButton"))
						{
							return;
						}
						this.virtualKeyboardType = "TwitchNameButton";
						this.AccessVirtualKeyboard();
						return;
					}
					else
					{
						if (!(name == "StartBackButton"))
						{
							return;
						}
						this.PressedCloseCharSelect();
						return;
					}
				}
				else if (num <= 3165801320U)
				{
					if (num <= 3074110617U)
					{
						if (num != 2844366159U)
						{
							if (num != 3070309326U)
							{
								if (num != 3074110617U)
								{
									return;
								}
								if (!(name == "ResumeHostMatchButton"))
								{
									return;
								}
								this.PressedResumeHostMatch();
								return;
							}
							else
							{
								if (!(name == "KeyCancel"))
								{
									return;
								}
								this.PressedChangeKey("Cancel");
								return;
							}
						}
						else
						{
							if (!(name == "DeleteSaveDataButton"))
							{
								return;
							}
							this.PressedDeleteSaveData();
							return;
						}
					}
					else if (num <= 3077685259U)
					{
						if (num != 3075642492U)
						{
							if (num != 3077685259U)
							{
								return;
							}
							if (!(name == "GoBackChunkPackMenu"))
							{
								return;
							}
							this.PressedCloseChunkPackMenu();
						}
						else
						{
							if (!(name == "LANClientPortButton"))
							{
								return;
							}
							this.virtualKeyboardType = "LANClientPortButton";
							this.AccessVirtualKeyboard();
							return;
						}
					}
					else if (num != 3135588882U)
					{
						if (num != 3165801320U)
						{
							return;
						}
						if (!(name == "DoneButtonSettings"))
						{
							return;
						}
						this.PressedCloseSettings();
						return;
					}
					else
					{
						if (!(name == "TwitchButton"))
						{
							return;
						}
						this.PressedSettingsTwitch();
						return;
					}
				}
				else if (num <= 3233235761U)
				{
					if (num <= 3202019202U)
					{
						if (num != 3168857208U)
						{
							if (num != 3202019202U)
							{
								return;
							}
							if (!(name == "ResetDefaultsButtonGameplay"))
							{
								return;
							}
							this.PressedResetDefaultsGameplay();
							return;
						}
						else
						{
							if (!(name == "DoneButtonLanguages"))
							{
								return;
							}
							this.PressedCloseSettingsLanguages();
							return;
						}
					}
					else if (num != 3224708076U)
					{
						if (num != 3233235761U)
						{
							return;
						}
						if (!(name == "HomeBaseExtraChunksButton"))
						{
							return;
						}
						this.PressedHomeBaseCustom();
						return;
					}
					else
					{
						if (!(name == "LanguagesButton"))
						{
							return;
						}
						this.PressedSettingsLanguages();
						return;
					}
				}
				else if (num <= 3247783859U)
				{
					if (num != 3233988611U)
					{
						if (num != 3247783859U)
						{
							return;
						}
						if (!(name == "GiveFeedback"))
						{
							return;
						}
						this.PressedFeedbackButton();
						return;
					}
					else
					{
						if (!(name == "SpanishButton"))
						{
							return;
						}
						this.PressedChangeLanguage("spanish");
						return;
					}
				}
				else if (num != 3272233628U)
				{
					if (num != 3297344824U)
					{
						return;
					}
					if (!(name == "KeyInventory"))
					{
						return;
					}
					this.PressedChangeKey("Inventory");
					return;
				}
				else
				{
					if (!(name == "ResetDefaultsButtonAudio"))
					{
						return;
					}
					this.PressedResetDefaultsAudio();
					return;
				}
			}
			else if (num <= 3778102221U)
			{
				if (num <= 3480861574U)
				{
					if (num <= 3368502698U)
					{
						if (num != 3350451030U)
						{
							if (num != 3355756801U)
							{
								if (num != 3368502698U)
								{
									return;
								}
								if (!(name == "DoneButtonTwitch"))
								{
									return;
								}
								this.PressedCloseSettingsTwitch();
								return;
							}
							else
							{
								if (!(name == "MultiplayerHostButton"))
								{
									return;
								}
								this.PressedMultiplayerHost();
								return;
							}
						}
						else
						{
							if (!(name == "Quit"))
							{
								return;
							}
							this.PressedQuitGame();
							return;
						}
					}
					else if (num <= 3435605269U)
					{
						if (num != 3414829420U)
						{
							if (num != 3435605269U)
							{
								return;
							}
							if (!(name == "ReadThisButton"))
							{
								return;
							}
							this.PressedReadThis();
							return;
						}
						else
						{
							if (!(name == "SubmitPasswordButton"))
							{
								return;
							}
							this.PressedSubmitPasswordButtonA();
							return;
						}
					}
					else if (num != 3456502248U)
					{
						if (num != 3480861574U)
						{
							return;
						}
						if (!(name == "HostPasswordButton"))
						{
							return;
						}
						this.virtualKeyboardType = "HostPasswordButton";
						this.AccessVirtualKeyboard();
						return;
					}
					else
					{
						if (!(name == "StartLANHostButton"))
						{
							return;
						}
						this.PressedStartLANHostButton();
						return;
					}
				}
				else if (num <= 3596873279U)
				{
					if (num <= 3492281833U)
					{
						if (num != 3487933047U)
						{
							if (num != 3492281833U)
							{
								return;
							}
							if (!(name == "BrazilianButton"))
							{
								return;
							}
							this.PressedChangeLanguage("brazilian");
							return;
						}
						else
						{
							if (!(name == "NoThanksButton"))
							{
								return;
							}
							this.PressedNoThanksButton();
							return;
						}
					}
					else if (num != 3538461367U)
					{
						if (num != 3596873279U)
						{
							return;
						}
						if (!(name == "ResumeLANHostButton"))
						{
							return;
						}
						this.PressedResumeLANHostButton();
						return;
					}
					else
					{
						if (!(name == "LoadChunkPackButton"))
						{
							return;
						}
						this.PressedLoadChunkPack();
						return;
					}
				}
				else if (num <= 3695194284U)
				{
					if (num != 3664824927U)
					{
						if (num != 3695194284U)
						{
							return;
						}
						if (!(name == "ControlSetup3Button"))
						{
							return;
						}
						this.PressedControlSetup3();
						return;
					}
					else
					{
						if (!(name == "ReadThisCloseButton"))
						{
							return;
						}
						this.CloseReadThis();
						this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
						return;
					}
				}
				else if (num != 3702818845U)
				{
					if (num != 3778102221U)
					{
						return;
					}
					if (!(name == "StartButtonGameType2"))
					{
						return;
					}
					this.PressedGameTypeHomeBase();
					return;
				}
				else
				{
					if (!(name == "MultFilterSpecific"))
					{
						return;
					}
					this.virtualKeyboardType = "MultFilterSpecific";
					this.AccessVirtualKeyboard();
					return;
				}
			}
			else if (num <= 4142599165U)
			{
				if (num <= 3912850003U)
				{
					if (num != 3843694468U)
					{
						if (num != 3844944978U)
						{
							if (num != 3912850003U)
							{
								return;
							}
							if (!(name == "ControlSetup2Button"))
							{
								return;
							}
							this.PressedControlSetup2();
							return;
						}
						else
						{
							if (!(name == "KeyInteract"))
							{
								return;
							}
							this.PressedChangeKey("Interact");
							return;
						}
					}
					else
					{
						if (!(name == "ControlBindingsButton"))
						{
							return;
						}
						this.PressedControlBindings();
						return;
					}
				}
				else if (num <= 3931490575U)
				{
					if (num != 3928422421U)
					{
						if (num != 3931490575U)
						{
							return;
						}
						if (!(name == "StartButton"))
						{
							return;
						}
						this.PressedStartGame(1);
						return;
					}
					else
					{
						if (!(name == "StartNewGame"))
						{
							return;
						}
						this.PressedRestartGame();
						return;
					}
				}
				else if (num != 4110731914U)
				{
					if (num != 4142599165U)
					{
						return;
					}
					if (!(name == "GoBackButtonGameStartMenu"))
					{
						return;
					}
					this.PressedCloseGameStartMenu();
					return;
				}
				else
				{
					if (!(name == "ResetControlsButton"))
					{
						return;
					}
					this.PressedResetControls();
					return;
				}
			}
			else if (num <= 4208722331U)
			{
				if (num <= 4174049762U)
				{
					if (num != 4144230517U)
					{
						if (num != 4174049762U)
						{
							return;
						}
						if (!(name == "GoBackButtonMultiplayerHost"))
						{
							return;
						}
						this.PressedCloseMultiplayerHost();
						return;
					}
					else
					{
						if (!(name == "KoreanButton"))
						{
							return;
						}
						this.PressedChangeLanguage("koreana");
						return;
					}
				}
				else if (num != 4188644743U)
				{
					if (num != 4208722331U)
					{
						return;
					}
					if (!(name == "GermanButton"))
					{
						return;
					}
					this.PressedChangeLanguage("german");
					return;
				}
				else
				{
					if (!(name == "ResetDefaultsButtonGraphics"))
					{
						return;
					}
					this.PressedResetDefaultsGraphics();
					return;
				}
			}
			else if (num <= 4229168275U)
			{
				if (num != 4213885000U)
				{
					if (num != 4229168275U)
					{
						return;
					}
					if (!(name == "GoBackButtonCustomContentMenu"))
					{
						return;
					}
					this.PressedCloseCustomContentMenu();
					return;
				}
				else
				{
					if (!(name == "HostNameButton"))
					{
						return;
					}
					this.virtualKeyboardType = "HostNameButton";
					this.AccessVirtualKeyboard();
					return;
				}
			}
			else if (num != 4236958739U)
			{
				if (num != 4262354061U)
				{
					return;
				}
				if (!(name == "AudioButton"))
				{
					return;
				}
				this.PressedSettingsAudio();
				return;
			}
			else
			{
				if (!(name == "CharacterName"))
				{
					return;
				}
				this.virtualKeyboardType = "CharacterName";
				this.AccessVirtualKeyboard();
				return;
			}
		}
	}

	public void Cancel()
	{
	}

	private void Update()
	{
		this.GamepadNavigation();
	}
}
