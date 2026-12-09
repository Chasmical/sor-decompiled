using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Crosstales.BWF.Model;
using EpicTransport;
using Google2u;
using Light2D;
using Mirror;
using Rewired.UI.ControlMapper;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
	public static GameController gameController;

	private PermanentStarter permanentStarter;

	public string version;

	public string versionConsole;

	public string versionDate;

	public bool debugMode;

	public bool debugControls;

	public bool showDebugInfo;

	public bool screenshotMode;

	public bool betaBranch;

	public bool alphasMode;

	public bool freeVersion;

	public bool consoleVersion;

	public bool fakeConsole;

	public bool switchVersion;

	public bool xboxVersion;

	public bool ps4Version;

	public bool chineseVersion;

	public bool useKCPTransport;

	public bool useKCPTransportSim;

	public bool demoMode;

	public bool twitchMode;

	public bool arcadeMode;

	public bool multiplayerLogs;

	public bool translationFiles;

	public bool showFPS;

	public bool unlockAtStart;

	public bool multiplayerMode;

	public bool coopMode;

	public bool fourPlayerMode;

	public bool player1Joy;

	public bool startInHomeBase;

	public int levelTheme;

	public string staticChunk;

	public string scenario;

	public int seedNum;

	public string seedString;

	public string lightingType = "Full";

	public int levelShape;

	public string levelFeeling;

	public string testAddTrait;

	public bool noSceneChangeReturn;

	public bool testMe2;

	public bool levelEditing;

	public bool usingGog;

	public bool usingGDK;

	public bool usingUWP;

	public bool usingUWPFake;

	public bool usingSteamDeck;

	public bool dcContent;

	public bool streamingWorld;

	public int __________________;

	public List<Agent> playerAgentList = new List<Agent>();

	public string levelType;

	public int staticChunkDifficulty;

	public float musicVolume;

	public float SFXVolume;

	public bool musicOn;

	public bool SFXOn;

	public string originalLevelFeeling;

	public bool noSceneChanges;

	public bool noSceneChangeMainMenu;

	public bool usingGalaxy;

	public bool usingUNetMatchmaking;

	public bool usingEosMatchmaking;

	public bool logoAnimationOn;

	public bool loadPoolsScene;

	public bool objectPools;

	public bool agentPools;

	public bool releaseReady;

	public bool dcContentReady;

	public bool basicSpawns;

	public bool testMe;

	public bool oneTimeVersion;

	public bool specialShowVersion;

	public bool player2Joy;

	public bool scaledDown;

	public bool holeLevel;

	public bool allChunks;

	public bool activePooling;

	public bool allowLevelEditor;

	public bool usingMyDocuments;

	public bool wasLevelEditing;

	public bool wasLevelEditingCampaign;

	public bool wasLevelEditingLevel;

	public bool wasLevelEditingChunk;

	public bool pixelPerfectCanvases;

	public bool outOfFocus;

	public bool didSetSoundEffectVol;

	public int originalLevelTheme;

	public bool usingCustomCampaignCharacters;

	public MainGUI mainGUIPrefab;

	public WorldSpaceGUI worldSpaceGUIPrefab;

	public NonClickableGUI nonClickableGUIPrefab;

	public GameObject chunkLeashPrefab;

	public NetworkManager networkManagerPrefab;

	public NetworkManager networkManagerUWPPrefab;

	public NetworkManager networkManagerKCPPrefab;

	public NetworkManager networkManagerKCPSimPrefab;

	public GameResources gameResourcesPrefab;

	public GalaxyManager galaxyManagerPrefab;

	public AudioHandler audioHandlerPrefab;

	public ChunkLoad chunkLoadPrefab;

	public ChunkLoadBasic chunkLoadBasicPrefab;

	public ConsoleFunctions consoleFunctionsPrefab;

	public XboxFunctions xboxFunctionsPrefab;

	public PS4Functions ps4FunctionsPrefab;

	public LevelEditor levelEditorPrefab;

	public AstarPath astarPathPrefab;

	public AstarPath astarPathStreamingPrefab;

	public GameObject xboxLiveServicesPrefab;

	public GameObject gdkHelperPrefab;

	public Movie moviePrefab;

	public ControlMapper controlMapper;

	public LanguageData controlMapperEnglish;

	public LanguageData controlMapperSpanish;

	public LanguageData controlMapperChinese;

	public LanguageData controlMapperGerman;

	public LanguageData controlMapperBrazilian;

	public LanguageData controlMapperFrench;

	public LanguageData controlMapperRussian;

	public LanguageData controlMapperKorean;

	public Font munroFont;

	public Font altFont;

	public Font joystixFont;

	public Font aansaFont;

	public Font accentFont;

	public Font russianFont;

	public Font polishFont;

	public Font editundoFont;

	public Font munroExpandedFont;

	public bool macVersion;

	public bool linuxVersion;

	public GameObject scriptObject;

	public RandomSelection rnd;

	public float timeSinceLoad;

	public bool customLevel;

	public bool customCampaign;

	public bool customRandomLevel;

	public bool cinematic;

	public bool pvp;

	public static int testGlobal;

	public int testGlobal2;

	public bool loadComplete;

	public bool loadCompleteEarly;

	public bool loadCompleteReally;

	public bool finishedLevel;

	public bool splitScreen;

	public bool levelEnded;

	public Agent ghostPlayer;

	public Agent finishedLevelPlayer;

	public bool finishedCustomCampaign;

	public List<Agent> backupAgent0 = new List<Agent>();

	public Agent backupAgent1;

	public Agent backupAgent2;

	public Agent backupAgent3;

	public Agent backupAgent4;

	public string splitScreenMode = "FullAndSplit";

	public string splitScreenModeFourPlayer = "Full";

	public string dataFolder;

	public bool screenShakeDisabled;

	public bool screenShakeHalved;

	public bool freezeFramesDisabled;

	public bool damageNumbersDisabled;

	public bool objectGlowDisabled;

	public bool autoSortInventory = true;

	public bool bloodEnabled = true;

	public bool soundWhenUnfocused;

	public bool gameEventsStarted;

	public bool clientLevelChange;

	public bool canalHoles;

	public bool pauseOnMenus;

	public int mainGUICount;

	public int worldSpaceGUICount;

	public int nonClickableGUICount;

	public int UIDCount;

	public int playfieldObjectCount;

	public int agentCount;

	public int bulletCount;

	public int itemCount;

	public int noiseCount;

	public int invItemCount;

	public int objectRealCount;

	public int chestCount;

	public int spawnerCount;

	public int floorPenaltiesCount;

	public int lightRealCount;

	public bool waitingForHostToSelect;

	public bool justFinishedTutorial;

	public bool tutorialSeeDoctor;

	public bool clientControlling;

	public bool justCameFromHomeBase;

	public int loadedPlayerColor;

	public bool clientRestoringCharacter;

	public bool clientRestoringCharacterFail;

	public bool loadedClientData;

	public Agent playerAgent;

	public Agent playerAgent2;

	public Agent playerAgent3;

	public Agent playerAgent4;

	public Agent dummyAgent;

	public List<GameObject> wallsList = new List<GameObject>();

	public Dictionary<int, PlayfieldObject> playfieldObjectDic = new Dictionary<int, PlayfieldObject>();

	public Dictionary<int, Agent> agentDic = new Dictionary<int, Agent>();

	public Dictionary<int, Agent> agentDicWithBackups = new Dictionary<int, Agent>();

	public List<Agent> agentList = new List<Agent>();

	public List<Agent> agentListWithBackups = new List<Agent>();

	public List<Agent> activeBrainAgentList = new List<Agent>();

	public List<Agent> agentFixedUpdateList = new List<Agent>();

	public List<int> activeBrainAgentListIDs = new List<int>();

	public List<Agent> lastSawAgentList = new List<Agent>();

	public List<Agent> deadAgentList = new List<Agent>();

	public List<Agent> butlerBotList = new List<Agent>();

	public Dictionary<int, Bullet> bulletDic = new Dictionary<int, Bullet>();

	public List<Bullet> bulletList = new List<Bullet>();

	public List<ParticleEffect> particleEffectsList = new List<ParticleEffect>();

	public List<Explosion> explosionList = new List<Explosion>();

	public List<Gas> gasesList = new List<Gas>();

	public Dictionary<int, Item> itemDic = new Dictionary<int, Item>();

	public List<Item> itemList = new List<Item>();

	public List<Item> wreckageList = new List<Item>();

	public List<GameObject> wreckageList2 = new List<GameObject>();

	public List<Item> moneyList = new List<Item>();

	public List<Item> weaponList = new List<Item>();

	public List<PlayfieldObject> objectModifyEnvironmentList = new List<PlayfieldObject>();

	public Dictionary<int, Noise> noiseDic = new Dictionary<int, Noise>();

	public List<Noise> noiseList = new List<Noise>();

	public List<QuestMarker> questMarkerList = new List<QuestMarker>();

	public List<QuestMarkerSmall> questMarkerSmallList = new List<QuestMarkerSmall>();

	public List<WeaponSelectImage> weaponSelectImageList = new List<WeaponSelectImage>();

	public Dictionary<int, InvItem> invItemDic = new Dictionary<int, InvItem>();

	public List<ObjectReal> objectRealList = new List<ObjectReal>();

	public List<ObjectReal> objectRealListActive = new List<ObjectReal>();

	public List<ObjectReal> objectRealListAnimator = new List<ObjectReal>();

	public List<ObjectReal> objectRealListAnimatedSprite = new List<ObjectReal>();

	public List<ObjectReal> objectRealListUpdate = new List<ObjectReal>();

	public List<ObjectReal> objectRealListLateUpdate = new List<ObjectReal>();

	public List<ObjectReal> objectRealListWithDestroyed = new List<ObjectReal>();

	public Dictionary<int, ObjectReal> chestDic = new Dictionary<int, ObjectReal>();

	public List<ObjectReal> objectRealListTemp = new List<ObjectReal>();

	public List<ObjectReal> chestList = new List<ObjectReal>();

	public List<global::Window> windowList = new List<global::Window>();

	public List<PatrolPoint> patrolPointList = new List<PatrolPoint>();

	public List<Hole> holeList = new List<Hole>();

	public List<ConveyorBelt> conveyorBeltList = new List<ConveyorBelt>();

	public List<LockdownWall> lockdownWallList = new List<LockdownWall>();

	public List<FactoryItem> factoryItemList = new List<FactoryItem>();

	public List<ObjectSprite> extraObjectSprites = new List<ObjectSprite>();

	public Dictionary<int, Spawner> spawnerDic = new Dictionary<int, Spawner>();

	public List<SpawnerBasic> spawnerBasicList = new List<SpawnerBasic>();

	public List<GameObject> floorPenaltiesList = new List<GameObject>();

	public List<GameObject> ownerPropertyList = new List<GameObject>();

	public List<ColliderInfo> collidersList = new List<ColliderInfo>();

	public List<LightReal> lightRealsList = new List<LightReal>();

	public List<LightReal> lightRealsAmbientList = new List<LightReal>();

	public List<PlayfieldObject> importantObjectList = new List<PlayfieldObject>();

	public List<Danger> dangerList = new List<Danger>();

	public List<Danger> dangerListNoCollider = new List<Danger>();

	public List<SoundHelper> soundHelperList = new List<SoundHelper>();

	public List<Fire> firesList = new List<Fire>();

	public List<Water> watersList = new List<Water>();

	public List<BombFalling> bombsFallingList = new List<BombFalling>();

	public List<GameObject> floorDecalsList = new List<GameObject>();

	public List<ObjectInfo> objectInfoList = new List<ObjectInfo>();

	public List<ObjectInfo> objectInfoListAll = new List<ObjectInfo>();

	public List<StatusText> statusTextList = new List<StatusText>();

	public List<ButtonHelper> buttonHelpersList = new List<ButtonHelper>();

	public List<MenuButtonHelper> menuButtonHelpersList = new List<MenuButtonHelper>();

	public List<GameObject> lightObstacles = new List<GameObject>();

	public List<Vector2> lightObstaclePositions = new List<Vector2>();

	public List<GameObject> lightSprites = new List<GameObject>();

	public List<Vector2> lightSpritePositions = new List<Vector2>();

	public List<string> syringesIdentified = new List<string>();

	public List<SyringeReference> syringeReferences = new List<SyringeReference>();

	public List<string> syringeColorsAvailable = new List<string>();

	public ConsoleFunctions consoleFunctions;

	public string floorName;

	public string floorNameNum;

	public List<string> challenges = new List<string>();

	public List<string> originalChallenges = new List<string>();

	public NetworkManagerUWP networkManagerUWP;

	public NetworkManagerB networkManagerB;

	public RandomSelection randomSelection;

	public PlayerControl playerControl;

	public LoadLevel loadLevel;

	public ChunkLoad chunkLoad;

	public ChunkLoadBasic chunkLoadBasic;

	public ReadChunks readChunks;

	public BasicSpawn basicSpawn;

	public BasicWall basicWall;

	public BasicFloor basicFloor;

	public BasicAgent basicAgent;

	public BasicObject basicObject;

	public BasicItem basicItem;

	public BasicLight basicLight;

	public BasicPatrolPoint basicPatrolPoint;

	public TileInfo tileInfo;

	public Quests quests;

	public SpawnerMain spawnerMain;

	public AudioHandler audioHandler;

	public AudioSource musicPlayer;

	public GameResources gameResources;

	public LevelTransition levelTransition;

	public MouseCursorSet mouseCursorSet;

	public FPSCounter fpsCounter;

	public Timer timer;

	public QuestNotification questNotification;

	public SaveLoad saveLoad;

	public SaveGame saveGame;

	public SaveLoadStreaming saveLoadStreaming;

	public UWPFunctions uwpFunctions;

	public GDKFunctions gdkFunctions;

	public SaveConfigs saveConfigs;

	public SessionData sessionData;

	public SessionDataBig sessionDataBig;

	public Unlocks unlocks;

	public PoolsScene poolsScene;

	public BuildMode buildMode;

	public Stats stats;

	public DialogueBox dialogueBox;

	public Cinematics cinematics;

	public Tutorial tutorial;

	public Ending ending;

	public AlienFX alienFX;

	public ObjectVars objectVars;

	public Updater updater;

	public MultFailSafes multFailSafes;

	public AnalyticsFunctions analyticsFunctions;

	public Movie movie;

	public StreamingWorld streamingWorldController;

	public StreamingGen streamingGen;

	public PathStreaming pathStreaming;

	public LevelFeelings levelFeelingsScript;

	public TwitchFunctions twitchFunctions;

	public CameraScript cameraScript;

	public GameObject cameraContainer;

	public CameraScript cameraScriptS1;

	public GameObject cameraContainerS1;

	public CameraScript cameraScriptS2;

	public GameObject cameraContainerS2;

	public CameraScript cameraScriptS3;

	public GameObject cameraContainerS3;

	public CameraScript cameraScriptS4;

	public GameObject cameraContainerS4;

	public MainGUI mainGUI;

	public MainGUI mainGUI2;

	public MainGUI mainGUI3;

	public MainGUI mainGUI4;

	public MenuGUI menuGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public WorldSpaceGUI worldSpaceGUI2;

	public WorldSpaceGUI worldSpaceGUI3;

	public WorldSpaceGUI worldSpaceGUI4;

	public Transform worldSpaceGUIMainTr;

	public Transform worldSpaceGUIP1Tr;

	public Transform worldSpaceGUIP2Tr;

	public Transform worldSpaceGUIP3Tr;

	public Transform worldSpaceGUIP4Tr;

	public Transform worldSpaceGUIAltTr;

	public NonClickableGUI nonClickableGUI;

	public NonClickableGUI nonClickableGUI2;

	public NonClickableGUI nonClickableGUI3;

	public NonClickableGUI nonClickableGUI4;

	public NonClickableGUI nuggetDisplay;

	public ProTip proTip;

	public Minimap minimap;

	public Minimap minimapBig;

	public Transform coopMinimapSpot;

	public Clock clock;

	public Text versionText;

	public Text versionText2;

	public Text dailyRunText;

	public StartingPoint startingPoint;

	public ExitPoint exitPoint;

	public Elevator elevatorUp;

	public Elevator elevatorDown;

	public NameDB nameDB;

	public AgentNameDB AgentNames;

	public ItemNameDB ItemNames;

	public ObjectNameDB ObjectNames;

	public StatusEffectNameDB StatusEffectNames;

	public InterfaceNameDB InterfaceNames;

	public DialogueNameDB DialogueNames;

	public DescriptionNameDB DescriptionNames;

	public UnlockNameDB UnlockNames;

	public GameObject invButton;

	public GameObject characterButton;

	public GameObject questButton;

	public Multiplayer multiplayer;

	public Chatlog chatLog;

	public LevelEditor levelEditor;

	public SteamGog steamGog;

	public GameObject weaponSelectionGO;

	public GameObject weaponSelectionGO2;

	public GameObject weaponSelectionGO3;

	public GameObject weaponSelectionGO4;

	public GameObject objectButtonsGO;

	public GameObject objectButtonsGO2;

	public GameObject objectButtonsGO3;

	public GameObject objectButtonsGO4;

	public GameObject objectNameDisplayGO;

	public GameObject objectNameDisplayGO2;

	public GameObject objectNameDisplayGO3;

	public GameObject objectNameDisplayGO4;

	public Transform ambientTr;

	public bool serverPlayer;

	public Agent hostPlayer;

	public bool changeFont;

	public bool hideCursor;

	public bool levelHasGlassWall;

	public bool lockdown;

	public bool policeLockdown;

	public bool wanderersNeedRepath;

	public bool justEndedLockdown;

	public string xID;

	public GameObject edgeColliders;

	public bool stopThreeDSounds;

	public bool levelTransitioning;

	public bool levelJustTransitioned;

	public bool offlineGameStarting;

	public bool mustDoSceneChange;

	public bool didWaitForRealStart;

	public bool didSetD;

	public bool spawnedDummyAndBackupAgents;

	public bool gettingInvitedToGame;

	public bool noCameraSwitch;

	public GameObject agentsNest;

	public GameObject itemsNest;

	public GameObject wreckageNest;

	public GameObject objectRealsNest;

	public GameObject patrolPointsNest;

	public GameObject bulletsNest;

	public GameObject explosionsNest;

	public GameObject firesNest;

	public GameObject gasesNest;

	public GameObject bombsFallingNest;

	public GameObject noisesNest;

	public GameObject lightsNest;

	public GameObject particleEffectsNest;

	public GameObject spawnersNest;

	public GameObject soundHelpersNest;

	public GameObject wallsNest;

	public GameObject holesNest;

	public GameObject chunksNest;

	public GameObject dangersNest;

	public GameObject floorPenaltiesNest;

	public GameObject objectInfoNestP1;

	public GameObject objectInfoNestP2;

	public GameObject objectInfoNestP3;

	public GameObject objectInfoNestP4;

	public GameObject questMarkerNest;

	public GameObject agentHealthBarNest;

	public GameObject operatingBarNest;

	public GameObject playerIndicatorNest;

	public Shader normalShader;

	public Shader unlitShader;

	public Shader litShader;

	public Shader lightUpShader;

	public Color32 normalColor;

	public Color32 darkerColor;

	public Color32 lightUpColor;

	public Color32 brightColor;

	public Color32 flashColor;

	public Color32 burntColor;

	public Color32 frozenColor;

	public ManagerMask bwfMask;

	public string[] bwfSources;

	public bool clearDataBuild;

	protected Callback<GameLobbyJoinRequested_t> gameLobbyJoinRequested;

	protected Callback<LobbyDataUpdate_t> Callback_lobbyInfo;

	public bool returningToMainMenu;

	public bool waitingForSaveLoad;

	private Agent tempPlayerAgent;

	public bool awakenedObjects;

	private bool doLoadUnlockData;

	private bool doLoadUnlockDataDebug;

	private CSteamID inviteLobby;

	private ulong inviteLobbyGalaxy;

	public List<Agent> recentlyHitAgents = new List<Agent>();

	private Coroutine cameraSwitchCoroutine;

	public float selectedTimeScale = 1f;

	public float mainTimeScale = 1f;

	public float secondaryTimeScale = -1f;

	public float prevTimeScale;

	public float freezeFrame = -1f;

	public bool justEndedFreezeFrame;

	public PlayfieldObject GetPlayfieldObject(int id)
	{
		return this.playfieldObjectDic[id];
	}

	public Agent GetAgent(int id)
	{
		return (Agent)this.playfieldObjectDic[id];
	}

	public Bullet GetBullet(int id)
	{
		return (Bullet)this.playfieldObjectDic[id];
	}

	public Item GetItem(int id)
	{
		return (Item)this.playfieldObjectDic[id];
	}

	public ObjectReal GetObjectReal(int id)
	{
		return (ObjectReal)this.playfieldObjectDic[id];
	}

	public Spawner GetSpawner(int id)
	{
		return this.spawnerDic[id];
	}

	private void Awake()
	{
		Debug.Log("------- LOADED SCENE -------");
		Debug.Log(this.version);
		GameController.gameController = this;
		this.scriptObject = GameObject.Find("ScriptObject");
		this.permanentStarter = PermanentStarter.permanentStarter;
		if (GameObject.Find("GameResources") == null)
		{
			Debug.Log("Instantiate GameResources");
			this.gameResources = Object.Instantiate<GameResources>(this.gameResourcesPrefab);
			this.gameResources.name = "GameResources";
			this.gameResources.RealAwake();
			this.gameResources.SetupDics();
		}
		else
		{
			this.gameResources = GameResources.gameResources;
			this.gameResources.RealAwake();
			this.gameResources.SetupDics();
		}
		this.streamingWorldController = this.scriptObject.GetComponent<StreamingWorld>();
		this.streamingGen = this.scriptObject.GetComponent<StreamingGen>();
		if (!this.streamingWorld)
		{
			this.streamingWorldController.enabled = false;
			this.streamingGen.enabled = false;
		}
		if (this.basicSpawns || this.levelEditing)
		{
			if (GameObject.Find("ChunkLoadBasic") == null)
			{
				Debug.Log("Instantiate ChunkLoadBasic");
				this.chunkLoadBasic = Object.Instantiate<ChunkLoadBasic>(this.chunkLoadBasicPrefab);
				this.chunkLoadBasic.name = "ChunkLoadBasic";
				this.chunkLoadBasic.RealAwake();
			}
			else
			{
				this.chunkLoadBasic = GameObject.Find("ChunkLoadBasic").GetComponent<ChunkLoadBasic>();
				this.chunkLoadBasic.RealAwake();
			}
			if (this.levelEditing)
			{
				this.debugMode = true;
				this.debugControls = true;
			}
		}
		if (this.arcadeMode)
		{
			this.demoMode = true;
			this.alphasMode = true;
			this.fourPlayerMode = true;
			this.unlockAtStart = true;
			this.noSceneChangeMainMenu = false;
		}
		if (GameObject.Find("ChunkLoad") == null)
		{
			Debug.Log("Instantiate ChunkLoad");
			this.chunkLoad = Object.Instantiate<ChunkLoad>(this.chunkLoadPrefab);
			this.chunkLoad.name = "ChunkLoad";
			this.chunkLoad.RealAwake();
		}
		else
		{
			this.chunkLoad = GameObject.Find("ChunkLoad").GetComponent<ChunkLoad>();
			this.chunkLoad.RealAwake();
		}
		if (GameObject.Find("AudioHandler") == null)
		{
			Debug.Log("Instantiate AudioHandler");
			this.audioHandler = Object.Instantiate<AudioHandler>(this.audioHandlerPrefab);
			this.audioHandler.name = "AudioHandler";
			this.soundHelpersNest = GameObject.Find("SoundHelpers");
			this.audioHandler.RealAwake();
			this.audioHandler.SetupDics();
		}
		else
		{
			this.audioHandler = GameObject.Find("AudioHandler").GetComponent<AudioHandler>();
			this.soundHelpersNest = GameObject.Find("SoundHelpers");
			this.audioHandler.RealAwake();
			this.audioHandler.SetupDics();
		}
		this.gameResources.gc = this;
		if (this.basicSpawns)
		{
			this.readChunks = this.chunkLoadBasic.GetComponent<ReadChunks>();
			this.basicSpawn = this.chunkLoadBasic.GetComponent<BasicSpawn>();
			this.basicWall = this.chunkLoadBasic.GetComponent<BasicWall>();
			this.basicFloor = this.chunkLoadBasic.GetComponent<BasicFloor>();
			this.basicAgent = this.chunkLoadBasic.GetComponent<BasicAgent>();
			this.basicObject = this.chunkLoadBasic.GetComponent<BasicObject>();
			this.basicItem = this.chunkLoadBasic.GetComponent<BasicItem>();
			this.basicLight = this.chunkLoadBasic.GetComponent<BasicLight>();
			this.basicPatrolPoint = this.chunkLoadBasic.GetComponent<BasicPatrolPoint>();
		}
		if (this.streamingWorld)
		{
			Object.Instantiate<AstarPath>(this.astarPathStreamingPrefab).name = "A*";
		}
		else
		{
			Object.Instantiate<AstarPath>(this.astarPathPrefab).name = "A*";
		}
		if (!this.useKCPTransport && !this.useKCPTransportSim && !this.consoleVersion)
		{
			this.usingEosMatchmaking = true;
		}
		this.updater = this.scriptObject.GetComponent<Updater>();
		this.levelTransition = this.scriptObject.GetComponent<LevelTransition>();
		this.sessionData = GameObject.Find("SessionData").GetComponent<SessionData>();
		this.sessionDataBig = GameObject.Find("SessionDataBig").GetComponent<SessionDataBig>();
		this.versionText = GameObject.Find("VersionText").GetComponent<Text>();
		this.versionText2 = GameObject.Find("VersionText2").GetComponent<Text>();
		this.uwpFunctions = this.scriptObject.GetComponent<UWPFunctions>();
		this.sessionDataBig.usingSteam = true;
		if (this.freeVersion || this.demoMode || this.debugMode || this.consoleVersion || this.usingUWP || this.usingUWPFake || this.usingGDK)
		{
			this.sessionDataBig.usingSteam = false;
		}
		if (this.sessionDataBig.levelEditing)
		{
			this.levelEditing = true;
		}
		if (this.specialShowVersion)
		{
			this.sessionDataBig.finishedTutorial = true;
		}
		if (this.consoleVersion || this.debugMode)
		{
			this.usingGalaxy = false;
		}
		else if (this.usingGDK)
		{
			this.usingGalaxy = false;
			GameObject gameObject = GameObject.Find("GdkHelper");
			Debug.LogError("LOOKING FOR GDKFUNCTIONS");
			if (gameObject != null)
			{
				this.gdkFunctions = gameObject.GetComponent<GDKFunctions>();
				Debug.LogError("FOUND GDKFUNCTIONS");
			}
			else
			{
				this.gdkFunctions = Object.Instantiate<GameObject>(this.gdkHelperPrefab).GetComponent<GDKFunctions>();
				this.gdkFunctions.gameObject.name = "GdkHelper";
			}
		}
		else if (SteamManager.Initialized || this.sessionDataBig.usingSteamReal)
		{
			this.sessionDataBig.usingSteamReal = true;
			Debug.Log("Using Steam");
			if (SteamUtils.IsSteamRunningOnSteamDeck())
			{
				this.usingSteamDeck = true;
				Debug.Log("Using Steam Deck");
			}
		}
		else
		{
			Debug.Log("Using Galaxy");
			this.usingGog = true;
		}
		if (this.usingUWP)
		{
			this.uwpFunctions.RealAwake();
		}
		else if (this.usingGDK)
		{
			this.gdkFunctions.RealAwake();
		}
		if (this.usingGalaxy && !this.sessionDataBig.spawnedGalaxyManager)
		{
			Object.Instantiate<GalaxyManager>(this.galaxyManagerPrefab);
			this.sessionDataBig.spawnedGalaxyManager = true;
		}
		if (this.freeVersion)
		{
			this.dataFolder = "Streets of Rogue Free Version";
		}
		else if (this.arcadeMode)
		{
			this.dataFolder = "Streets of Rogue Arcade Edition";
		}
		else
		{
			this.dataFolder = "Streets of Rogue";
		}
		if (this.sessionDataBig.challenges.Count != 0)
		{
			string text = "Mutators: ";
			for (int i = 0; i < this.sessionDataBig.challenges.Count; i++)
			{
				text += this.sessionDataBig.challenges[i];
				if (i < this.sessionDataBig.challenges.Count - 1)
				{
					text += ", ";
				}
			}
			Debug.Log(text);
		}
		if (this.sessionDataBig.multCampaignData != null && (this.sessionDataBig.multCampaignData.campaignName == "" || this.sessionDataBig.multCampaignData.campaignName == null))
		{
			this.sessionDataBig.multCampaignData = null;
		}
		if (this.sessionDataBig.multChunkPackData != null)
		{
			for (int j = 0; j < this.sessionDataBig.multChunkPackData.Count; j++)
			{
				if (this.sessionDataBig.multChunkPackData[j] != null && (this.sessionDataBig.multChunkPackData[j].chunkPackName == "" || this.sessionDataBig.multChunkPackData[j].chunkPackName == null))
				{
					this.sessionDataBig.multChunkPackData[j] = null;
				}
			}
		}
		if (!this.debugMode)
		{
			this.coopMode = false;
			this.multiplayerMode = false;
			if (!this.demoMode)
			{
				this.fourPlayerMode = false;
			}
			this.player1Joy = false;
			this.startInHomeBase = false;
		}
		else
		{
			if (this.multiplayerMode)
			{
				this.coopMode = false;
				this.fourPlayerMode = false;
			}
			if (this.coopMode)
			{
				this.fourPlayerMode = false;
			}
		}
		this.SetCursorLocked(false);
		this.versionText.gameObject.SetActive(false);
		if (this.consoleVersion)
		{
			if (GameObject.Find("ConsoleFunctions") == null)
			{
				Debug.Log("Instantiate ConsoleFunctions");
				this.consoleFunctions = Object.Instantiate<ConsoleFunctions>(this.consoleFunctionsPrefab);
				this.consoleFunctions.name = "ConsoleFunctions";
			}
			else
			{
				this.consoleFunctions = GameObject.Find("ConsoleFunctions").GetComponent<ConsoleFunctions>();
			}
			this.consoleFunctions.RealAwake();
			this.versionText.gameObject.SetActive(false);
			this.testMe = true;
			Cursor.visible = false;
		}
		if (this.debugMode && this.consoleVersion)
		{
			this.player1Joy = true;
		}
		if (this.debugMode)
		{
			this.originalLevelTheme = this.levelTheme;
		}
		this.rnd = this.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.scriptObject.GetComponent<LoadLevel>();
		this.saveLoad = this.scriptObject.GetComponent<SaveLoad>();
		this.saveGame = this.scriptObject.GetComponent<SaveGame>();
		this.saveLoadStreaming = this.scriptObject.GetComponent<SaveLoadStreaming>();
		this.saveConfigs = this.scriptObject.GetComponent<SaveConfigs>();
		this.unlocks = this.scriptObject.GetComponent<Unlocks>();
		this.buildMode = this.scriptObject.GetComponent<BuildMode>();
		this.nameDB = this.scriptObject.GetComponent<NameDB>();
		this.spawnerMain = this.scriptObject.GetComponent<SpawnerMain>();
		this.playerControl = this.scriptObject.GetComponent<PlayerControl>();
		this.challenges = this.sessionDataBig.challenges;
		this.originalChallenges = this.sessionDataBig.originalChallenges;
		this.randomSelection = this.scriptObject.GetComponent<RandomSelection>();
		this.steamGog = this.scriptObject.GetComponent<SteamGog>();
		this.steamGog.gc = this;
		this.chunkLoad.gc = this;
		this.audioHandler.gc = this;
		this.tileInfo = this.scriptObject.GetComponent<TileInfo>();
		this.quests = this.scriptObject.GetComponent<Quests>();
		this.musicPlayer = this.scriptObject.GetComponent<AudioSource>();
		this.mouseCursorSet = this.scriptObject.GetComponent<MouseCursorSet>();
		this.mouseCursorSet.SetupCursors();
		this.mainGUI = GameObject.Find("MainGUI").GetComponent<MainGUI>();
		this.mainGUI.faderReal = this.mainGUI.transform.Find("Fader").GetComponent<Fader>();
		this.fpsCounter = this.mainGUI.transform.Find("FPSCounter").GetComponent<FPSCounter>();
		this.ambientTr = GameObject.Find("Ambient").transform;
		if (this.streamingWorld)
		{
			this.ambientTr.localScale = new Vector3(1000000f, 1000000f, 1f);
		}
		this.timer = this.mainGUI.transform.Find("Timer").GetComponent<Timer>();
		this.questNotification = GameObject.Find("QuestNotification").GetComponent<QuestNotification>();
		this.stats = this.scriptObject.GetComponent<Stats>();
		this.cinematics = this.scriptObject.GetComponent<Cinematics>();
		this.tutorial = this.scriptObject.GetComponent<Tutorial>();
		this.ending = this.scriptObject.GetComponent<Ending>();
		this.objectVars = this.scriptObject.GetComponent<ObjectVars>();
		this.alienFX = this.scriptObject.GetComponent<AlienFX>();
		this.multFailSafes = this.scriptObject.GetComponent<MultFailSafes>();
		this.pathStreaming = this.scriptObject.GetComponent<PathStreaming>();
		this.dialogueBox = GameObject.Find("DialogueBox").GetComponent<DialogueBox>();
		this.analyticsFunctions = this.scriptObject.GetComponent<AnalyticsFunctions>();
		if (this.demoMode)
		{
			this.movie = Object.Instantiate<Movie>(this.moviePrefab).GetComponent<Movie>();
		}
		this.levelFeelingsScript = this.scriptObject.GetComponent<LevelFeelings>();
		this.twitchFunctions = this.scriptObject.GetComponent<TwitchFunctions>();
		this.cameraContainer = GameObject.Find("CameraContainer");
		this.cameraScript = this.cameraContainer.transform.GetChild(0).GetComponent<CameraScript>();
		this.cameraContainerS1 = GameObject.Find("CameraContainerS1");
		this.cameraScriptS1 = this.cameraContainerS1.transform.GetChild(0).GetComponent<CameraScript>();
		this.cameraContainerS2 = GameObject.Find("CameraContainerS2");
		this.cameraScriptS2 = this.cameraContainerS2.transform.GetChild(0).GetComponent<CameraScript>();
		this.cameraContainerS3 = GameObject.Find("CameraContainerS3");
		this.cameraScriptS3 = this.cameraContainerS3.transform.GetChild(0).GetComponent<CameraScript>();
		this.cameraContainerS4 = GameObject.Find("CameraContainerS4");
		this.cameraScriptS4 = this.cameraContainerS4.transform.GetChild(0).GetComponent<CameraScript>();
		this.worldSpaceGUI = GameObject.Find("WorldSpaceGUI").GetComponent<WorldSpaceGUI>();
		this.nonClickableGUI = GameObject.Find("NonClickableGUI").GetComponent<NonClickableGUI>();
		if (this.demoMode)
		{
			this.menuGUI = this.mainGUI.transform.Find("DemoMenu").GetComponent<MenuGUI>();
		}
		else
		{
			this.menuGUI = this.mainGUI.transform.Find("MainMenu").GetComponent<MenuGUI>();
		}
		try
		{
			this.mainGUI2 = GameObject.Find("MainGUI2").GetComponent<MainGUI>();
			this.nonClickableGUI2 = GameObject.Find("NonClickableGUI2").GetComponent<NonClickableGUI>();
			this.worldSpaceGUI2 = GameObject.Find("WorldSpaceGUI2").GetComponent<WorldSpaceGUI>();
		}
		catch
		{
		}
		try
		{
			this.mainGUI2 = GameObject.Find("MainGUI2").GetComponent<MainGUI>();
			this.nonClickableGUI2 = GameObject.Find("NonClickableGUI2").GetComponent<NonClickableGUI>();
			this.worldSpaceGUI2 = GameObject.Find("WorldSpaceGUI2").GetComponent<WorldSpaceGUI>();
			this.mainGUI3 = GameObject.Find("MainGUI3").GetComponent<MainGUI>();
			this.nonClickableGUI3 = GameObject.Find("NonClickableGUI3").GetComponent<NonClickableGUI>();
			this.worldSpaceGUI3 = GameObject.Find("WorldSpaceGUI3").GetComponent<WorldSpaceGUI>();
			this.mainGUI4 = GameObject.Find("MainGUI4").GetComponent<MainGUI>();
			this.nonClickableGUI4 = GameObject.Find("NonClickableGUI4").GetComponent<NonClickableGUI>();
			this.worldSpaceGUI4 = GameObject.Find("WorldSpaceGUI4").GetComponent<WorldSpaceGUI>();
		}
		catch
		{
		}
		if (!this.consoleVersion)
		{
			this.pixelPerfectCanvases = true;
		}
		if (!this.pixelPerfectCanvases)
		{
			this.mainGUI.GetComponent<Canvas>().pixelPerfect = false;
			if (this.mainGUI2 != null)
			{
				this.mainGUI2.GetComponent<Canvas>().pixelPerfect = false;
			}
			if (this.mainGUI3 != null)
			{
				this.mainGUI3.GetComponent<Canvas>().pixelPerfect = false;
			}
			if (this.mainGUI4 != null)
			{
				this.mainGUI4.GetComponent<Canvas>().pixelPerfect = false;
			}
			this.nonClickableGUI.GetComponent<Canvas>().pixelPerfect = false;
			if (this.nonClickableGUI2 != null)
			{
				this.nonClickableGUI2.GetComponent<Canvas>().pixelPerfect = false;
			}
			if (this.nonClickableGUI3 != null)
			{
				this.nonClickableGUI3.GetComponent<Canvas>().pixelPerfect = false;
			}
			if (this.nonClickableGUI4 != null)
			{
				this.nonClickableGUI4.GetComponent<Canvas>().pixelPerfect = false;
			}
		}
		this.worldSpaceGUIMainTr = GameObject.Find("WorldSpaceGUIMain").transform;
		this.worldSpaceGUIP1Tr = GameObject.Find("WorldSpaceGUIP1").transform;
		this.worldSpaceGUIP2Tr = GameObject.Find("WorldSpaceGUIP2").transform;
		this.worldSpaceGUIP3Tr = GameObject.Find("WorldSpaceGUIP3").transform;
		this.worldSpaceGUIP4Tr = GameObject.Find("WorldSpaceGUIP4").transform;
		this.worldSpaceGUIAltTr = GameObject.Find("WorldSpaceGUIAlt").transform;
		this.nuggetDisplay = GameObject.Find("NuggetDisplay").GetComponent<NonClickableGUI>();
		this.proTip = GameObject.Find("ProTip").GetComponent<ProTip>();
		this.minimap = GameObject.Find("Minimap").GetComponent<Minimap>();
		this.coopMinimapSpot = GameObject.Find("CoopMinimapSpot").transform;
		this.minimapBig = GameObject.Find("MinimapBig").GetComponent<Minimap>();
		this.clock = GameObject.Find("Clock").GetComponent<Clock>();
		this.dailyRunText = GameObject.Find("DailyRunText").GetComponent<Text>();
		GameObject gameObject2 = GameObject.Find("Google2uDatabase").gameObject;
		this.AgentNames = gameObject2.GetComponent<AgentNameDB>();
		this.ItemNames = gameObject2.GetComponent<ItemNameDB>();
		this.ObjectNames = gameObject2.GetComponent<ObjectNameDB>();
		this.StatusEffectNames = gameObject2.GetComponent<StatusEffectNameDB>();
		this.InterfaceNames = gameObject2.GetComponent<InterfaceNameDB>();
		this.DialogueNames = gameObject2.GetComponent<DialogueNameDB>();
		this.DescriptionNames = gameObject2.GetComponent<DescriptionNameDB>();
		this.UnlockNames = gameObject2.GetComponent<UnlockNameDB>();
		this.chatLog = this.mainGUI.transform.Find("Chatlog").GetComponent<Chatlog>();
		if (this.levelEditing)
		{
			if (this.mainGUI.transform.Find("LevelEditor"))
			{
				this.levelEditor = this.mainGUI.transform.Find("LevelEditor").GetComponent<LevelEditor>();
			}
			else
			{
				this.levelEditor = Object.Instantiate<LevelEditor>(this.levelEditorPrefab, this.mainGUI.transform).GetComponent<LevelEditor>();
			}
			this.staticChunk = "TestChunk";
		}
		else
		{
			try
			{
				this.mainGUI.transform.Find("LevelEditor").gameObject.SetActive(false);
			}
			catch
			{
			}
			try
			{
				GameObject.Find("LevelEditorTileMaps").gameObject.SetActive(false);
			}
			catch
			{
			}
		}
		this.agentsNest = GameObject.Find("Agents");
		this.itemsNest = GameObject.Find("Items");
		this.wreckageNest = GameObject.Find("Wreckages");
		this.objectRealsNest = GameObject.Find("ObjectReals");
		this.patrolPointsNest = GameObject.Find("PatrolPoints");
		this.bulletsNest = GameObject.Find("Bullets");
		this.explosionsNest = GameObject.Find("Explosions");
		this.firesNest = GameObject.Find("Fires");
		this.gasesNest = GameObject.Find("Gases");
		this.bombsFallingNest = GameObject.Find("BombsFalling");
		this.noisesNest = GameObject.Find("Noises");
		this.lightsNest = GameObject.Find("Lights");
		this.particleEffectsNest = GameObject.Find("ParticleEffects");
		this.spawnersNest = GameObject.Find("Spawners");
		this.wallsNest = GameObject.Find("Walls");
		this.holesNest = GameObject.Find("Holes");
		this.dangersNest = GameObject.Find("Dangers");
		this.chunksNest = GameObject.Find("Chunks");
		this.floorPenaltiesNest = GameObject.Find("FloorPenalties");
		this.edgeColliders = GameObject.Find("EdgeColliders");
		this.edgeColliders.SetActive(false);
		this.objectInfoNestP1 = this.worldSpaceGUIP1Tr.transform.Find("Scaler").transform.Find("ObjectInfoNest").gameObject;
		this.objectInfoNestP2 = this.worldSpaceGUIP2Tr.transform.Find("Scaler").transform.Find("ObjectInfoNest").gameObject;
		this.objectInfoNestP3 = this.worldSpaceGUIP3Tr.transform.Find("Scaler").transform.Find("ObjectInfoNest").gameObject;
		this.objectInfoNestP4 = this.worldSpaceGUIP4Tr.transform.Find("Scaler").transform.Find("ObjectInfoNest").gameObject;
		this.weaponSelectionGO = this.worldSpaceGUI.transform.Find("Scaler").transform.Find("WeaponSelection").gameObject;
		this.weaponSelectionGO2 = this.worldSpaceGUI2.transform.Find("Scaler").transform.Find("WeaponSelection").gameObject;
		this.weaponSelectionGO3 = this.worldSpaceGUI3.transform.Find("Scaler").transform.Find("WeaponSelection").gameObject;
		this.weaponSelectionGO4 = this.worldSpaceGUI4.transform.Find("Scaler").transform.Find("WeaponSelection").gameObject;
		this.objectButtonsGO = this.worldSpaceGUI.transform.Find("Scaler").transform.Find("ObjectButtons").gameObject;
		this.objectButtonsGO2 = this.worldSpaceGUI2.transform.Find("Scaler").transform.Find("ObjectButtons").gameObject;
		this.objectButtonsGO3 = this.worldSpaceGUI3.transform.Find("Scaler").transform.Find("ObjectButtons").gameObject;
		this.objectButtonsGO4 = this.worldSpaceGUI4.transform.Find("Scaler").transform.Find("ObjectButtons").gameObject;
		this.objectNameDisplayGO = this.worldSpaceGUI.transform.Find("Scaler").transform.Find("ObjectNameDisplay").gameObject;
		this.objectNameDisplayGO2 = this.worldSpaceGUI2.transform.Find("Scaler").transform.Find("ObjectNameDisplay").gameObject;
		this.objectNameDisplayGO3 = this.worldSpaceGUI3.transform.Find("Scaler").transform.Find("ObjectNameDisplay").gameObject;
		this.objectNameDisplayGO4 = this.worldSpaceGUI4.transform.Find("Scaler").transform.Find("ObjectNameDisplay").gameObject;
		this.questMarkerNest = GameObject.Find("QuestMarkerNest");
		this.agentHealthBarNest = GameObject.Find("AgentHealthBarNest");
		this.operatingBarNest = GameObject.Find("WorldSpaceGUIMain").transform.Find("Scaler").transform.Find("OperatingBarNest").gameObject;
		this.playerIndicatorNest = GameObject.Find("PlayerIndicatorNest");
		this.UIDCount = 16;
		this.playfieldObjectCount = 16;
		this.agentCount = 16;
		if (this.debugMode)
		{
			this.originalLevelFeeling = this.levelFeeling;
		}
		if (this.sessionDataBig.cheatMode)
		{
			this.debugControls = true;
		}
		this.nameDB.RealAwake();
		this.ChangeFontProtip();
		if (this.sessionDataBig.dcContent)
		{
			this.dcContent = true;
		}
		if (!this.sessionDataBig.loaded && !this.debugMode && !this.levelEditing && !this.wasLevelEditing)
		{
			if (this.usingMyDocuments && (!this.consoleVersion || this.fakeConsole))
			{
				string text2 = "/" + this.dataFolder + "/";
				string persistentDataPath = Application.persistentDataPath;
				string text3 = "";
				if (!this.usingUWP)
				{
					text3 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
				}
				if (this.macVersion || this.linuxVersion || this.usingUWP)
				{
					if (!this.usingUWP)
					{
						Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.dataFolder;
					}
					text3 = Application.persistentDataPath;
					text2 = "/";
				}
				if (!Directory.Exists(text3 + text2))
				{
					try
					{
						Directory.CreateDirectory(text3 + text2);
					}
					catch
					{
						Debug.LogError("Couldn't Create Streets of Rogue directory");
					}
				}
				if (!Directory.Exists(text3 + text2 + "BackupData/") && !Directory.Exists(text3 + text2 + "CloudData/"))
				{
					try
					{
						Directory.CreateDirectory(text3 + text2 + "CloudData/");
					}
					catch
					{
						Debug.LogError("Couldn't Create CloudData directory");
					}
				}
				if (!Directory.Exists(text3 + text2 + "BackupData/"))
				{
					try
					{
						Directory.CreateDirectory(text3 + text2 + "BackupData/");
					}
					catch
					{
						Debug.LogError("Couldn't Create BackupData directory");
					}
				}
				if (!Directory.Exists(text3 + text2 + "CloudData/Characters/"))
				{
					if (Directory.Exists(text3 + text2 + "/Characters/"))
					{
						Directory.Move(text3 + text2 + "/Characters/", text3 + text2 + "/CloudData/Characters/");
					}
					else
					{
						Directory.CreateDirectory(text3 + text2 + "CloudData/Characters/");
					}
				}
				if (!Directory.Exists(text3 + text2 + "CloudData/RewardConfigs/"))
				{
					Directory.CreateDirectory(text3 + text2 + "CloudData/RewardConfigs/");
				}
				if (!Directory.Exists(text3 + text2 + "CloudData/TraitConfigs/"))
				{
					Directory.CreateDirectory(text3 + text2 + "CloudData/TraitConfigs/");
				}
				if (!Directory.Exists(text3 + text2 + "CloudData/MutatorConfigs/"))
				{
					Directory.CreateDirectory(text3 + text2 + "CloudData/MutatorConfigs/");
				}
				string text4 = Application.persistentDataPath;
				if (this.usingMyDocuments && !this.macVersion && !this.linuxVersion && !this.usingUWP)
				{
					text4 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.dataFolder;
				}
				FileInfo[] files = new DirectoryInfo(text4 + "/CloudData/Characters/").GetFiles();
				int num = files.Length;
				for (int k = 0; k < num; k++)
				{
					string text5 = files[k].Name.ToString();
					if (text5.Contains(".dat"))
					{
						string text6 = text5.Replace(".dat", "");
						if (!Directory.Exists(text4 + "/CloudData/Characters/" + text6 + "/"))
						{
							Directory.CreateDirectory(text4 + "/CloudData/Characters/" + text6 + "/");
							if (!this.usingUWP)
							{
								File.Copy(text4 + "/CloudData/Characters/" + text5, string.Concat(new string[] { text4, "/CloudData/Characters/", text6, "/", text5 }));
							}
						}
					}
				}
			}
			this.saveLoad.SetBuildsToBeCleared();
			this.unlocks.SetBuildsToBeCleared();
			this.saveLoad.LoadTechSettings(false);
			this.saveLoad.LoadSettings(false);
			this.doLoadUnlockData = true;
			if (this.sessionDataBig.usingSteamReal)
			{
				this.steamGog.CopyWorkshopItems();
			}
		}
		else if (!this.sessionDataBig.loaded && this.debugMode)
		{
			this.doLoadUnlockDataDebug = true;
		}
		base.StartCoroutine(this.Awake2());
	}

	public void ReturnToMainMenu()
	{
		this.awakenedObjects = false;
		if (!this.sessionData.gotData && !this.debugMode && !this.sessionDataBig.startedGame && !this.levelEditing && !this.wasLevelEditing)
		{
			GameObject.Find("NetworkManager") == null;
			this.CreateMainPlayerAgent();
			this.mainGUI.menuGUI = this.menuGUI;
			this.mainGUI.invInterface = this.mainGUI.transform.Find("Inventory").GetComponent<InvInterface>();
			this.playerControl.RealAwake();
			this.playerControl.RealStart();
			this.playerControl.StartCoroutine(this.playerControl.analogNEWSUpdate(0));
			base.StartCoroutine(this.NewStuff3());
			this.saveGame.IsValid(false, false);
			this.saveGame.IsValid(true, false);
			this.saveGame.IsValid(true, true);
		}
		this.loadLevel.StopAllCoroutines();
		this.mainGUI.doingInitialCharacterSelect = false;
		this.mainGUI.justClosedCharacterSelect = false;
		this.mainGUI.toolbar.GetComponent<CanvasGroup>().alpha = 1f;
		this.chatLog.ResetChatlog();
		this.playerControl.analogNewsUpdating1 = false;
		this.playerControl.analogNewsUpdating2 = false;
		this.playerControl.analogNewsUpdating3 = false;
		this.playerControl.analogNewsUpdating4 = false;
		this.mainGUI.toolbar.SetActive(true);
		if (this.mainGUI2.toolbar != null)
		{
			this.mainGUI2.toolbar.SetActive(true);
		}
		this.minimap.playerMarker2.gameObject.SetActive(false);
		this.minimap.playerMarker3.gameObject.SetActive(false);
		this.minimap.playerMarker4.gameObject.SetActive(false);
		this.minimapBig.playerMarker2.gameObject.SetActive(false);
		this.minimapBig.playerMarker3.gameObject.SetActive(false);
		this.minimapBig.playerMarker4.gameObject.SetActive(false);
		this.splitScreen = false;
		this.cameraScript.originalHealthBarPos1 = Vector3.zero;
		this.cameraScript.originalBuffDisplayPos1 = Vector3.zero;
		this.cameraScript.gameObject.SetActive(true);
		this.cameraScriptS1.gameObject.SetActive(false);
		this.cameraScriptS2.gameObject.SetActive(false);
		this.cameraScriptS3.gameObject.SetActive(false);
		this.cameraScriptS4.gameObject.SetActive(false);
		this.cameraScript.dividerImage.enabled = false;
		this.cameraScript.dividerImage2.enabled = false;
		this.cameraScript.player4Blocker.enabled = false;
		this.cameraScript.GetComponent<LightingSystem>().enabled = false;
		this.cameraScript.GetComponent<LightingSystem>().enabled = true;
		try
		{
			this.nonClickableGUI2.GetComponent<CanvasGroup>().alpha = 1f;
		}
		catch
		{
		}
		try
		{
			this.mainGUI2.toolbar.GetComponent<CanvasGroup>().alpha = 1f;
		}
		catch
		{
		}
		try
		{
			this.coopMinimapSpot.GetComponent<CanvasGroup>().alpha = 1f;
		}
		catch
		{
		}
		try
		{
			this.nonClickableGUI3.GetComponent<CanvasGroup>().alpha = 1f;
		}
		catch
		{
		}
		try
		{
			this.mainGUI3.toolbar.GetComponent<CanvasGroup>().alpha = 1f;
		}
		catch
		{
		}
		try
		{
			this.nonClickableGUI4.GetComponent<CanvasGroup>().alpha = 1f;
		}
		catch
		{
		}
		try
		{
			this.mainGUI4.toolbar.GetComponent<CanvasGroup>().alpha = 1f;
		}
		catch
		{
		}
		Debug.Log("GC Network Manager Setup");
		if (NetworkManagerUWP.networkManagerUWP == null)
		{
			GameObject gameObject = GameObject.Find("NetworkManager");
			if (gameObject != null)
			{
				this.networkManagerUWP = gameObject.GetComponent<NetworkManagerUWP>();
				this.networkManagerB = this.networkManagerUWP.GetComponent<NetworkManagerB>();
			}
		}
		else
		{
			this.networkManagerUWP = NetworkManagerUWP.networkManagerUWP;
			this.networkManagerB = this.networkManagerUWP.GetComponent<NetworkManagerB>();
		}
		if (this.networkManagerUWP != null)
		{
			this.networkManagerUWP.StartNewLevel();
		}
		this.menuGUI.transform.Find("BlackScreen").GetComponent<CanvasGroup>().alpha = 0f;
		this.menuGUI.transform.Find("BlackScreen").GetComponent<CanvasGroup>().blocksRaycasts = false;
		base.StartCoroutine(this.WaitForRealStart());
		this.RealStart();
		this.menuGUI.transform.Find("SettingsButton").GetComponent<MenuButtonHelper>().SetupText();
		this.menuGUI.transform.Find("ReadThisButton").GetComponent<MenuButtonHelper>().SetupText();
		this.menuGUI.StopAllCoroutines();
	}

	private IEnumerator Awake2()
	{
		yield return null;
		if (!this.sessionDataBig.loaded && !this.debugMode && (this.consoleVersion || this.usingUWP || this.usingGDK) && !this.levelEditing && !this.wasLevelEditing)
		{
			while (!this.saveLoad.loadedSettings || !this.saveLoad.loadedTechSettings)
			{
				yield return null;
			}
		}
		if (this.consoleVersion || this.usingUWP || this.usingGDK)
		{
			yield return null;
		}
		this.saveLoad.loadedSettings = false;
		this.saveLoad.loadedTechSettings = false;
		if (!this.sessionDataBig.loaded && !this.consoleVersion)
		{
			if (this.usingGDK)
			{
				this.gdkFunctions.CheckForDLC();
				while (this.gdkFunctions.checkingForDLC)
				{
					yield return null;
				}
				if (this.dcContent)
				{
					CharacterSelect component = GameObject.Find("CharacterSelectMenu").GetComponent<CharacterSelect>();
					if (component.awoken && !component.slotAgentTypes.Contains("Bouncer"))
					{
						component.AddDLCCharactersSeparate();
					}
				}
			}
			else if (this.steamGog.DlcInstalled("CharacterPack"))
			{
				this.dcContent = true;
				this.sessionDataBig.dcContent = true;
			}
		}
		this.sessionDataBig.RealAwake();
		this.sessionData.RealAwake();
		if (this.usingGog && this.menuGUI.firstStartup)
		{
			int waitTime = 0;
			while (!this.steamGog.Initialized() && waitTime < 50)
			{
				int num = waitTime;
				waitTime = num + 1;
				yield return new WaitForSeconds(0.1f);
			}
		}
		if (this.doLoadUnlockData && !this.debugMode)
		{
			this.unlocks.LoadUnlockData(false);
			if (this.freeVersion || this.demoMode || this.unlockAtStart)
			{
				this.unlocks.UnlockEverything();
			}
		}
		else if (this.debugMode && this.doLoadUnlockDataDebug)
		{
			this.unlocks.LoadInitialUnlocks();
			this.unlocks.UnlockEverything();
		}
		if (!this.sessionDataBig.loaded && !this.debugMode)
		{
			if (!this.consoleVersion && !this.usingUWP)
			{
				if (!this.usingGDK)
				{
					goto IL_02F7;
				}
			}
			while (!this.sessionDataBig.loadedUnlockData && this.doLoadUnlockData)
			{
				yield return null;
			}
		}
		IL_02F7:
		this.Awake3();
		yield break;
	}

	private void Awake3()
	{
		if (this.chineseVersion)
		{
			this.sessionDataBig.gameLanguage = "schinese";
		}
		else if (this.menuGUI.firstStartup)
		{
			if (this.consoleVersion)
			{
				this.sessionDataBig.gameLanguage = this.consoleFunctions.GetLanguage();
				if (this.sessionDataBig.gameLanguage == "" || this.sessionDataBig.gameLanguage == null)
				{
					this.sessionDataBig.gameLanguage = "english";
				}
			}
			else if (this.steamGog.Initialized())
			{
				this.sessionDataBig.gameLanguage = this.steamGog.GetCurrentGameLanguage();
				if (this.sessionDataBig.gameLanguage != "english" && this.sessionDataBig.gameLanguage != "schinese" && this.sessionDataBig.gameLanguage != "german" && this.sessionDataBig.gameLanguage != "spanish" && this.sessionDataBig.gameLanguage != "brazilian" && this.sessionDataBig.gameLanguage != "russian" && this.sessionDataBig.gameLanguage != "french" && this.sessionDataBig.gameLanguage != "koreana")
				{
					this.sessionDataBig.gameLanguage = "english";
				}
			}
			else
			{
				this.sessionDataBig.gameLanguage = "english";
			}
		}
		if (this.sessionDataBig.newLanguageNextLevel)
		{
			this.sessionDataBig.newLanguageNextLevel = false;
			this.sessionDataBig.loadedDialogue = false;
			this.sessionDataBig.dialogueTypes.Clear();
		}
		if (this.sessionDataBig.nextLevelType != "")
		{
			this.levelType = this.sessionDataBig.nextLevelType;
			if (this.sessionDataBig.nextLevelType != "Attract")
			{
				this.sessionDataBig.nextLevelType = "";
			}
		}
		this.SetControllersAndLighting();
		this.ChangeFont();
		if (!this.consoleVersion)
		{
			this.bwfMask = ManagerMask.BadWord;
			this.bwfSources = new string[1];
			string gameLanguage = this.sessionDataBig.gameLanguage;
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
								this.bwfSources[0] = "portuguese";
								goto IL_03F5;
							}
						}
					}
					else if (gameLanguage == "russian")
					{
						this.bwfSources[0] = "russian";
						goto IL_03F5;
					}
				}
				else if (num != 599131013U)
				{
					if (num == 2499415067U)
					{
						if (gameLanguage == "english")
						{
							this.bwfSources[0] = "english";
							goto IL_03F5;
						}
					}
				}
				else if (gameLanguage == "french")
				{
					this.bwfSources[0] = "french";
					goto IL_03F5;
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
							this.bwfSources = new string[0];
							goto IL_03F5;
						}
					}
				}
				else if (gameLanguage == "schinese")
				{
					this.bwfSources = new string[0];
					goto IL_03F5;
				}
			}
			else if (num != 3405445907U)
			{
				if (num == 3719199419U)
				{
					if (gameLanguage == "spanish")
					{
						this.bwfSources[0] = "spanish";
						goto IL_03F5;
					}
				}
			}
			else if (gameLanguage == "german")
			{
				this.bwfSources[0] = "german";
				goto IL_03F5;
			}
			this.bwfSources[0] = "english";
		}
		IL_03F5:
		if (!this.debugMode)
		{
			this.multiplayerMode = this.sessionDataBig.multiplayerMode;
			this.musicOn = this.sessionDataBig.musicOn;
			this.musicVolume = (float)this.sessionDataBig.musicVolume;
			this.SFXVolume = (float)this.sessionDataBig.SFXVolume;
			if (!this.sessionDataBig.loaded)
			{
				this.musicOn = true;
				this.sessionDataBig.musicOn = true;
			}
			this.screenShakeDisabled = this.sessionDataBig.screenShakeDisabled;
			this.screenShakeHalved = this.sessionDataBig.screenShakeHalved;
			this.freezeFramesDisabled = this.sessionDataBig.freezeFramesDisabled;
			this.damageNumbersDisabled = this.sessionDataBig.damageNumbersDisabled;
			this.objectGlowDisabled = this.sessionDataBig.objectGlowDisabled;
			this.autoSortInventory = this.sessionDataBig.autoSortInventory;
			if (this.chineseVersion)
			{
				this.bloodEnabled = false;
			}
			else
			{
				this.bloodEnabled = this.sessionDataBig.bloodEnabled;
			}
			this.soundWhenUnfocused = this.sessionDataBig.soundWhenUnfocused;
			if (this.cameraScript.GetComponent<Camera>().aspect < 1.7f || this.cameraScript.GetComponent<Camera>().aspect > 1.8f)
			{
				this.splitScreenMode = "Full";
				this.splitScreenModeFourPlayer = "Full";
			}
			else
			{
				this.splitScreenMode = this.sessionDataBig.splitScreenMode;
				this.splitScreenModeFourPlayer = this.sessionDataBig.splitScreenModeFourPlayer;
			}
			if (this.sessionDataBig.vSyncEnabled)
			{
				QualitySettings.vSyncCount = 1;
			}
			else
			{
				QualitySettings.vSyncCount = 0;
			}
		}
		this.didSetSoundEffectVol = true;
		if (this.debugMode)
		{
			QualitySettings.vSyncCount = 0;
			this.freezeFramesDisabled = true;
		}
		else if (this.consoleVersion)
		{
			QualitySettings.vSyncCount = 1;
		}
		if (this.multiplayerMode && this.debugMode)
		{
			Debug.Log("Instantiate NetworkManager (GameController)");
			this.InstantiateNetworkManager();
		}
		if (!this.sessionData.gotData && !this.debugMode && !this.sessionDataBig.startedGame && !this.levelEditing && !this.wasLevelEditing)
		{
			GameObject.Find("NetworkManager") == null;
			this.menuGUI.titleScreen = true;
			this.CreateMainPlayerAgent();
			this.mainGUI.menuGUI = this.menuGUI;
			this.mainGUI.invInterface = this.mainGUI.transform.Find("Inventory").GetComponent<InvInterface>();
			this.playerControl.RealAwake();
			this.playerControl.RealStart();
			this.playerControl.StartCoroutine(this.playerControl.analogNEWSUpdate(0));
			base.StartCoroutine(this.NewStuff2());
			this.saveGame.IsValid(false, false);
			this.saveGame.IsValid(true, false);
			this.saveGame.IsValid(true, true);
		}
		Debug.Log("GC Network Manager Setup");
		if (NetworkManagerUWP.networkManagerUWP == null)
		{
			GameObject gameObject = GameObject.Find("NetworkManager");
			if (gameObject != null)
			{
				this.networkManagerUWP = gameObject.GetComponent<NetworkManagerUWP>();
				this.networkManagerB = this.networkManagerUWP.GetComponent<NetworkManagerB>();
			}
		}
		else
		{
			this.networkManagerUWP = NetworkManagerUWP.networkManagerUWP;
			this.networkManagerB = this.networkManagerUWP.GetComponent<NetworkManagerB>();
		}
		if ((this.fourPlayerMode || GameController.gameController.sessionDataBig.fourPlayerMode) && (this.debugMode || this.sessionDataBig.restoringGame || (this.levelType == "HomeBase" && !this.sessionDataBig.mustSelectCharacter && !this.alphasMode && !this.demoMode)))
		{
			this.sessionData.fourPlayerActive[0] = true;
			this.sessionData.fourPlayerActive[1] = true;
			this.sessionData.fourPlayerActive[2] = true;
			if (!this.sessionDataBig.threePlayer)
			{
				this.sessionData.fourPlayerActive[3] = true;
			}
		}
		if (this.networkManagerUWP != null)
		{
			this.networkManagerUWP.StartNewLevel();
		}
		bool flag = false;
		if (!this.consoleVersion)
		{
			this.allowLevelEditor = true;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			if (!this.sessionDataBig.didInitialInvite)
			{
				this.sessionDataBig.didInitialInvite = true;
				for (int i = 0; i < commandLineArgs.Length; i++)
				{
					if (commandLineArgs[i].Contains("connect_lobby"))
					{
						try
						{
							this.InstantiateNetworkManager();
							try
							{
								EOSSDKComponent.Initialize();
							}
							catch
							{
								Debug.LogError("Couldn't initialize EOSSDKComponent");
							}
							this.JoinLobbyAtStart(commandLineArgs[i + 1]);
							break;
						}
						catch
						{
							break;
						}
					}
					if (commandLineArgs[i].Contains("lobby_"))
					{
						try
						{
							this.InstantiateNetworkManager();
							try
							{
								EOSSDKComponent.Initialize();
							}
							catch
							{
								Debug.LogError("Couldn't initialize EOSSDKComponent");
							}
							this.JoinLobbyAtStartGalaxy(commandLineArgs[i]);
							break;
						}
						catch
						{
							break;
						}
					}
				}
			}
			for (int j = 0; j < commandLineArgs.Length; j++)
			{
				if (commandLineArgs[j].Contains("+demoAllMusic"))
				{
					this.sessionDataBig.demoAllMusic = true;
				}
				if (commandLineArgs[j].Contains("screen-fullscreen"))
				{
					try
					{
						Debug.Log("screen-fullscreen " + commandLineArgs[j + 1]);
						if (commandLineArgs[j + 1] == "1")
						{
							flag = true;
							for (int k = 0; k < Screen.resolutions.Length; k++)
							{
								if (Screen.currentResolution.width == Screen.resolutions[j].width && Screen.currentResolution.height == Screen.resolutions[j].height)
								{
									this.sessionDataBig.resNum = j;
								}
							}
							this.sessionDataBig.fullScreen = true;
							Debug.Log("ResNum: " + this.sessionDataBig.resNum.ToString());
							Debug.Log(Screen.resolutions[this.sessionDataBig.resNum].width.ToString() + " - " + Screen.resolutions[this.sessionDataBig.resNum].height.ToString());
							this.saveLoad.SaveTechSettings();
							break;
						}
						if (commandLineArgs[j + 1] == "0")
						{
							flag = true;
							for (int l = 0; l < Screen.resolutions.Length; l++)
							{
								if (Screen.currentResolution.width == Screen.resolutions[j].width && Screen.currentResolution.height == Screen.resolutions[j].height)
								{
									this.sessionDataBig.resNum = j;
								}
							}
							this.sessionDataBig.fullScreen = false;
							Debug.Log("ResNum: " + this.sessionDataBig.resNum.ToString());
							Debug.Log(Screen.resolutions[this.sessionDataBig.resNum].width.ToString() + " - " + Screen.resolutions[this.sessionDataBig.resNum].height.ToString());
							this.saveLoad.SaveTechSettings();
							break;
						}
					}
					catch
					{
					}
				}
				if (this.usingEosMatchmaking && commandLineArgs[j].Contains("acct2"))
				{
					GameObject.Find("EOS").GetComponent<EOSSDKComponent>().devAuthToolCredentialName = "MattAcct2";
				}
			}
		}
		else if (this.consoleVersion && !this.sessionDataBig.didInitialInvite)
		{
			this.sessionDataBig.didInitialInvite = true;
			this.consoleFunctions.CheckIfInvitedToMatch();
		}
		bool flag2 = this.usingEosMatchmaking;
		if (this.sessionDataBig.usingSteam && !this.usingUWP && !this.usingUWPFake && !this.usingGDK && !this.usingUNetMatchmaking)
		{
			this.gameLobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(new Callback<GameLobbyJoinRequested_t>.DispatchDelegate(this.OnGameLobbyJoinRequested));
			this.Callback_lobbyInfo = Callback<LobbyDataUpdate_t>.Create(new Callback<LobbyDataUpdate_t>.DispatchDelegate(this.OnGetLobbyInfo));
		}
		if (!flag)
		{
			this.menuGUI.SetResolutionAspect();
		}
		this.nameDB.RealAwake();
		this.nameDB.setupNameDB = true;
		this.menuGUI.RealAwake();
		if (!this.dcContent && !this.freeVersion)
		{
			Transform transform = this.menuGUI.transform.Find("FollowButtons").transform.Find("DLCBannerButton").transform;
			Text component = transform.Find("Text").GetComponent<Text>();
			Image component2 = transform.Find("DLCGamepadButton").GetComponent<Image>();
			transform.gameObject.SetActive(true);
			if (this.consoleVersion)
			{
				transform.transform.localPosition = new Vector2(transform.transform.localPosition.x, -72f);
				component.text = this.nameDB.GetName("TooltipBuyJoy", "Interface");
				if (this.sessionDataBig.gameLanguage != "english")
				{
					component.transform.localPosition = new Vector2(component.transform.localPosition.x, -74f);
				}
				component2.sprite = this.playerControl.buttonY;
				ColorBlock colors = transform.GetComponent<Button>().colors;
				colors.normalColor = Color.white;
				transform.GetComponent<Button>().colors = colors;
			}
			else
			{
				component.gameObject.SetActive(false);
				component2.gameObject.SetActive(false);
			}
		}
		Transform transform2 = this.menuGUI.transform.Find("FollowButtons").transform.Find("SequelBannerButton").transform;
		Transform transform3 = this.menuGUI.transform.Find("FollowButtons").transform.Find("SurveyButton").transform;
		Transform transform4 = this.menuGUI.transform.Find("FollowButtons").transform.Find("NewsletterButton").transform;
		if (this.usingGDK || this.consoleVersion)
		{
			transform2.gameObject.SetActive(false);
			transform3.gameObject.SetActive(false);
		}
		else if (this.freeVersion)
		{
			transform2.transform.localPosition = new Vector3(transform2.transform.localPosition.x, 124f, transform2.transform.localPosition.z);
			transform3.gameObject.SetActive(false);
			transform4.gameObject.SetActive(false);
		}
		else if (!this.dcContent)
		{
			transform2.transform.localPosition = new Vector3(transform2.transform.localPosition.x, 164f, transform2.transform.localPosition.z);
			transform3.transform.localPosition = new Vector3(transform2.transform.localPosition.x - 48f, 111f, transform2.transform.localPosition.z);
			transform4.transform.localPosition = new Vector3(transform2.transform.localPosition.x + 48f, 111f, transform2.transform.localPosition.z);
		}
		if (this.multiplayerMode)
		{
			base.StartCoroutine(this.WaitForRealStart());
			this.RealStart();
			return;
		}
		this.serverPlayer = true;
		base.StartCoroutine(this.WaitForRealStart());
		this.RealStart();
	}

	public void CreateMainPlayerAgent()
	{
		if (this.tempPlayerAgent == null)
		{
			this.playerAgent = Object.Instantiate<GameObject>(this.spawnerMain.agentPrefab).GetComponent<Agent>();
			this.playerAgent.dirtyObject = true;
			this.playerAgent.name = "TempPlayerAgent";
			this.tempPlayerAgent = this.playerAgent;
			this.agentList.Remove(this.playerAgent);
			this.playfieldObjectDic.Remove(this.playerAgent.UID);
			this.agentDic.Remove(this.playerAgent.agentID);
			this.agentListWithBackups.Remove(this.playerAgent);
			this.agentDicWithBackups.Remove(this.playerAgent.agentID);
			this.playerAgent.tr = this.playerAgent.GetComponent<Transform>();
			this.playerAgent.gameObject.SetActive(false);
			this.playerAgent.mainGUI = this.mainGUI;
			this.playerAgent.inventory = this.playerAgent.GetComponent<InvDatabase>();
			this.playerAgent.worldSpaceGUI = this.worldSpaceGUI;
			return;
		}
		this.playerAgent = this.tempPlayerAgent;
	}

	private IEnumerator NewStuff2()
	{
		yield return null;
		while (this.menuGUI.offlineSaveValid == 0 || this.menuGUI.onlineHostSaveValid == 0 || this.menuGUI.onlineClientSaveValid == 0)
		{
			yield return null;
		}
		this.menuGUI.OpenMainMenu();
		yield break;
	}

	private IEnumerator NewStuff3()
	{
		yield return null;
		while (this.menuGUI.offlineSaveValid == 0 || this.menuGUI.onlineHostSaveValid == 0 || this.menuGUI.onlineClientSaveValid == 0)
		{
			yield return null;
		}
		this.menuGUI.OpenMainMenu();
		this.menuGUI.CloseYesNoScreen();
		yield break;
	}

	public NetworkManagerUWP InstantiateNetworkManager()
	{
		if (!this.consoleVersion)
		{
			GameObject gameObject;
			if (this.useKCPTransport)
			{
				gameObject = Object.Instantiate<NetworkManager>(this.networkManagerKCPPrefab).gameObject;
			}
			else if (this.useKCPTransportSim)
			{
				gameObject = Object.Instantiate<NetworkManager>(this.networkManagerKCPSimPrefab).gameObject;
			}
			else
			{
				gameObject = Object.Instantiate<NetworkManager>(this.networkManagerUWPPrefab).gameObject;
			}
			gameObject.name = "NetworkManager";
			gameObject.GetComponent<NetworkManagerUWP>().RealAwake();
			return gameObject.GetComponent<NetworkManagerUWP>();
		}
		return null;
	}

	public void SetControllersAndLighting()
	{
		if (this.consoleVersion)
		{
			this.sessionDataBig.player1Controller = "Gamepad";
		}
		if (!this.sessionData.gotData && !this.debugMode && !this.levelEditing && !this.sessionDataBig.startedGame)
		{
			this.player1Joy = true;
			this.player2Joy = true;
		}
		if (this.levelType == "Attract")
		{
			this.player1Joy = true;
			this.player2Joy = true;
		}
		else if (this.sessionDataBig.startedGame)
		{
			if (this.sessionDataBig.coopMode)
			{
				this.coopMode = true;
			}
			else
			{
				this.coopMode = false;
			}
			if (this.sessionDataBig.fourPlayerMode)
			{
				this.fourPlayerMode = true;
			}
			else
			{
				this.fourPlayerMode = false;
			}
			if (this.sessionDataBig.player1Controller == "Keyboard")
			{
				this.player1Joy = false;
			}
			else
			{
				this.player1Joy = true;
			}
			if (this.sessionDataBig.player2Controller == "Keyboard")
			{
				this.player2Joy = false;
			}
			else
			{
				this.player2Joy = true;
			}
		}
		if (this.levelEditing)
		{
			this.player1Joy = false;
		}
		if (this.consoleVersion)
		{
			this.lightingType = "Med";
		}
		else if (this.sessionDataBig.lightingType == "Med")
		{
			this.lightingType = "Med";
		}
		else if (this.sessionDataBig.lightingType == "None")
		{
			this.lightingType = "None";
		}
		else if (!this.debugMode)
		{
			this.lightingType = "Full";
		}
		if (this.levelEditing)
		{
			this.lightingType = "Full";
		}
	}

	public IEnumerator WaitForRealStart()
	{
		if (this.didWaitForRealStart)
		{
			Debug.LogError("ERROR: Already did WaitForRealStart");
		}
		else
		{
			this.didWaitForRealStart = true;
			Debug.Log("WaitForRealStart");
			if (this.multiplayerMode && this.debugMode)
			{
				this.menuGUI.SetResolution(640, 480, FullScreenMode.Windowed);
			}
			yield return new WaitForSeconds(0.1f);
			Debug.Log("WaitForRealStart 2");
			this.permanentStarter = PermanentStarter.permanentStarter;
			this.permanentStarter != null;
			this.poolsScene = GameObject.Find("ObjectPool2").GetComponent<PoolsScene>();
			if (this.loadPoolsScene)
			{
				while (!this.poolsScene.poolLoaded)
				{
					yield return null;
				}
			}
			Debug.Log("WaitForRealStart 3 " + this.sessionDataBig.startedGame.ToString());
			if (!this.multiplayerMode && (this.sessionDataBig.startedGame || this.debugMode || this.levelEditing || this.wasLevelEditing))
			{
				GameObject gameObject = Object.Instantiate<GameObject>(this.spawnerMain.agentPrefab, new Vector3(7f, 1f, 0f), Quaternion.Euler(0f, 0f, 270f));
				gameObject.GetComponent<Agent>().dirtyObject = true;
				gameObject.GetComponent<Agent>().agentName = "Playerr";
				this.CreateMultPlayerAgent(gameObject, 1);
			}
		}
		yield break;
	}

	public Agent AddMultPlayerDetails(GameObject myMultPlayerAgent, int playerNum)
	{
		Agent component = myMultPlayerAgent.GetComponent<Agent>();
		if (playerNum == 1)
		{
			component.name = "Playerr";
			if (this.sessionDataBig.customData1 != null && this.multiplayerMode)
			{
				component.customCharacterData = this.sessionDataBig.customData1;
			}
		}
		else if (playerNum == 2 && (this.coopMode || this.fourPlayerMode))
		{
			component.name = "Playerr2";
		}
		else if (playerNum == 3 && this.fourPlayerMode)
		{
			component.name = "Playerr3";
		}
		else if (playerNum == 4 && this.fourPlayerMode)
		{
			component.name = "Playerr4";
		}
		else if (this.multiplayerMode)
		{
			component.name = "PlayerrX";
		}
		if (this.serverPlayer || component.playerUniqueNum != 0 || component.name == "Playerr" || component.name == "Playerr2")
		{
			component.isPlayer = playerNum;
			component.updateNetworkVisibilityPlayer = true;
		}
		else
		{
			component.isPlayer = 0;
		}
		component.stopTime = true;
		if (this.serverPlayer || component.name == "Playerr" || component.name == "Playerr2")
		{
			this.playerAgentList.Add(component);
		}
		return component;
	}

	public void CreateMultPlayerAgent(GameObject myMultPlayerAgent, int playerNum)
	{
		Debug.Log("CreateMultPlayerAgent " + ((myMultPlayerAgent != null) ? myMultPlayerAgent.ToString() : null) + " - " + playerNum.ToString());
		this.loadLevel.creatingMultPlayerAgent = true;
		Agent agent = this.AddMultPlayerDetails(myMultPlayerAgent, playerNum);
		if (playerNum < 3)
		{
			this.playerAgent = agent;
			this.playerAgent.localPlayer = true;
			this.playerAgent.controllerTypeSpecific = "Keyboard";
			if (!this.player1Joy)
			{
				this.playerAgent.controllerTypeSpecific = "Keyboard";
			}
			else
			{
				this.playerAgent.controllerTypeSpecific = "Xbox";
			}
		}
		if (this.coopMode || this.fourPlayerMode)
		{
			GameObject gameObject = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, this.playerAgent.transform.position, Quaternion.Euler(0f, 0f, 270f));
			Agent agent2 = this.AddMultPlayerDetails(gameObject, 2);
			agent2.dirtyObject = true;
			this.playerAgent2 = agent2;
			this.playerAgent2.localPlayer = true;
			this.playerAgent2.controllerTypeSpecific = "Xbox";
			if (!this.player2Joy)
			{
				this.playerAgent2.controllerTypeSpecific = "Keyboard";
			}
			else
			{
				this.playerAgent2.controllerTypeSpecific = "Xbox";
			}
		}
		if (this.fourPlayerMode)
		{
			GameObject gameObject2 = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, this.playerAgent.transform.position, Quaternion.Euler(0f, 0f, 270f));
			Agent agent3 = this.AddMultPlayerDetails(gameObject2, 3);
			agent3.dirtyObject = true;
			this.playerAgent3 = agent3;
			this.playerAgent3.localPlayer = true;
			this.playerAgent3.controllerTypeSpecific = "Xbox";
			GameObject gameObject3 = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, this.playerAgent.transform.position, Quaternion.Euler(0f, 0f, 270f));
			Agent agent4 = this.AddMultPlayerDetails(gameObject3, 4);
			agent4.dirtyObject = true;
			this.playerAgent4 = agent4;
			this.playerAgent4.localPlayer = true;
			this.playerAgent4.controllerTypeSpecific = "Xbox";
		}
		Debug.Log("37%");
		this.proTip.IncreaseLoadAmount();
		if (playerNum == 1)
		{
			if (this.sessionDataBig.nextLevelType != "" && this.sessionDataBig.nextLevelType != "Attract")
			{
				this.levelType = this.sessionDataBig.nextLevelType;
				if (this.sessionDataBig.nextLevelType != "Attract")
				{
					this.sessionDataBig.nextLevelType = "";
				}
			}
			this.RealAwake();
			this.AwakenObjects();
		}
	}

	public void AwakenObjects()
	{
		Debug.Log("AwakenObjects");
		this.gameEventsStarted = true;
		this.playerAgent.healthBar = this.nonClickableGUI.GetComponentInChildren<HealthBar>();
		this.playerAgent.skillBar = this.nonClickableGUI.GetComponentInChildren<SkillBar>();
		this.playerAgent.statusEffects.myStatusEffectDisplay = this.nonClickableGUI.transform.Find("StatusEffectDisplay").GetComponentInChildren<StatusEffectDisplay>();
		this.playerAgent.statusEffects.myTraitDisplay = this.nonClickableGUI.transform.Find("TraitDisplay").GetComponent<StatusEffectDisplay>();
		if (this.coopMode || this.fourPlayerMode)
		{
			this.playerAgent2.healthBar = this.nonClickableGUI2.GetComponentInChildren<HealthBar>();
			this.playerAgent2.skillBar = this.nonClickableGUI2.GetComponentInChildren<SkillBar>();
			this.playerAgent2.statusEffects.myStatusEffectDisplay = this.nonClickableGUI2.transform.Find("StatusEffectDisplay").GetComponentInChildren<StatusEffectDisplay>();
			this.playerAgent2.statusEffects.myTraitDisplay = this.nonClickableGUI2.transform.Find("TraitDisplay").GetComponent<StatusEffectDisplay>();
			if (this.fourPlayerMode)
			{
				this.playerAgent3.healthBar = this.nonClickableGUI3.GetComponentInChildren<HealthBar>();
				this.playerAgent3.skillBar = this.nonClickableGUI3.GetComponentInChildren<SkillBar>();
				this.playerAgent3.statusEffects.myStatusEffectDisplay = this.nonClickableGUI3.transform.Find("StatusEffectDisplay").GetComponentInChildren<StatusEffectDisplay>();
				this.playerAgent3.statusEffects.myTraitDisplay = this.nonClickableGUI3.transform.Find("TraitDisplay").GetComponent<StatusEffectDisplay>();
				this.playerAgent4.healthBar = this.nonClickableGUI4.GetComponentInChildren<HealthBar>();
				this.playerAgent4.skillBar = this.nonClickableGUI4.GetComponentInChildren<SkillBar>();
				this.playerAgent4.statusEffects.myStatusEffectDisplay = this.nonClickableGUI4.transform.Find("StatusEffectDisplay").GetComponentInChildren<StatusEffectDisplay>();
				this.playerAgent4.statusEffects.myTraitDisplay = this.nonClickableGUI4.transform.Find("TraitDisplay").GetComponent<StatusEffectDisplay>();
			}
		}
		if (!this.awakenedObjects)
		{
			this.awakenedObjects = true;
			this.cameraScript.RealAwake();
			this.cameraScript.RealStart();
			if (this.coopMode)
			{
				this.cameraScriptS1.RealAwake();
				this.cameraScriptS1.RealStart();
				this.cameraScriptS2.RealAwake();
				this.cameraScriptS2.RealStart();
			}
			else if (this.fourPlayerMode)
			{
				this.cameraScriptS1.RealAwake();
				this.cameraScriptS1.RealStart();
				this.cameraScriptS2.RealAwake();
				this.cameraScriptS2.RealStart();
				this.cameraScriptS3.RealAwake();
				this.cameraScriptS3.RealStart();
				this.cameraScriptS4.RealAwake();
				this.cameraScriptS4.RealStart();
			}
			this.playerControl.RealAwake();
			if (this.coopMode)
			{
				this.mainGUI2.RealAwake();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.RealAwake();
				this.mainGUI3.RealAwake();
				this.mainGUI4.RealAwake();
			}
			this.mainGUI.RealAwake();
			if (this.coopMode)
			{
				this.worldSpaceGUI2.RealAwake();
			}
			if (this.fourPlayerMode)
			{
				this.worldSpaceGUI2.RealAwake();
				this.worldSpaceGUI3.RealAwake();
				this.worldSpaceGUI4.RealAwake();
			}
			this.worldSpaceGUI.RealAwake();
			if (this.coopMode)
			{
				this.mainGUI2.invInterface.RealAwake();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.invInterface.RealAwake();
				this.mainGUI3.invInterface.RealAwake();
				this.mainGUI4.invInterface.RealAwake();
			}
			this.mainGUI.invInterface.RealAwake();
			this.playerControl.RealStart();
			if (this.coopMode)
			{
				this.mainGUI2.RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.RealStart();
				this.mainGUI3.RealStart();
				this.mainGUI4.RealStart();
			}
			this.mainGUI.RealStart();
			if (this.coopMode)
			{
				this.worldSpaceGUI2.RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.worldSpaceGUI2.RealStart();
				this.worldSpaceGUI3.RealStart();
				this.worldSpaceGUI4.RealStart();
			}
			this.worldSpaceGUI.RealStart();
			this.quests.RealStart();
			if (this.coopMode || this.fourPlayerMode)
			{
				this.playerAgent2.healthBar.RealAwake();
				this.playerAgent2.healthBar.RealStart();
				this.playerAgent2.skillBar.RealAwake();
				this.playerAgent2.skillBar.RealStart();
				if (this.fourPlayerMode)
				{
					this.playerAgent3.healthBar.RealAwake();
					this.playerAgent3.healthBar.RealStart();
					this.playerAgent3.skillBar.RealAwake();
					this.playerAgent3.skillBar.RealStart();
					this.playerAgent4.healthBar.RealAwake();
					this.playerAgent4.healthBar.RealStart();
					this.playerAgent4.skillBar.RealAwake();
					this.playerAgent4.skillBar.RealStart();
				}
			}
			this.playerAgent.healthBar.RealAwake();
			this.playerAgent.healthBar.RealStart();
			this.playerAgent.skillBar.RealAwake();
			this.playerAgent.skillBar.RealStart();
			if (this.coopMode)
			{
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStart();
				this.nonClickableGUI3.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStart();
				this.nonClickableGUI4.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStart();
			}
			this.nonClickableGUI.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStart();
			GameObject.Find("MoneySlot").GetComponent<MoneySlot>().RealStart();
			if (this.coopMode)
			{
				this.mainGUI2.characterSheetScript.RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.characterSheetScript.RealStart();
				this.mainGUI3.characterSheetScript.RealStart();
				this.mainGUI4.characterSheetScript.RealStart();
			}
			this.mainGUI.characterSheetScript.RealStart();
			if (this.coopMode)
			{
				this.mainGUI2.bigImageScript.RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.bigImageScript.RealStart();
				this.mainGUI3.bigImageScript.RealStart();
				this.mainGUI4.bigImageScript.RealStart();
			}
			this.mainGUI.bigImageScript.RealStart();
			this.mainGUI.setSeedScript.RealStart();
			this.mainGUI.bigMessageScript.RealStart();
			this.mainGUI.creditsListScript.RealStart();
			if (this.fourPlayerMode)
			{
				this.mainGUI.arcadeGUIScript.RealStart();
				this.mainGUI2.arcadeGUIScript.RealStart();
				this.mainGUI3.arcadeGUIScript.RealStart();
				this.mainGUI4.arcadeGUIScript.RealStart();
			}
			if (this.coopMode)
			{
				this.playerAgent2.statusEffects.myStatusEffectDisplay.RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.playerAgent2.statusEffects.myStatusEffectDisplay.RealStart();
				this.playerAgent3.statusEffects.myStatusEffectDisplay.RealStart();
				this.playerAgent4.statusEffects.myStatusEffectDisplay.RealStart();
			}
			this.playerAgent.statusEffects.myStatusEffectDisplay.RealStart();
			if (this.coopMode)
			{
				this.playerAgent2.statusEffects.myTraitDisplay.RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.playerAgent2.statusEffects.myTraitDisplay.RealStart();
				this.playerAgent3.statusEffects.myTraitDisplay.RealStart();
				this.playerAgent4.statusEffects.myTraitDisplay.RealStart();
			}
			this.playerAgent.statusEffects.myTraitDisplay.RealStart();
			if (this.coopMode)
			{
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().RealStart();
				this.nonClickableGUI3.GetComponentInChildren<BuffDisplay>().RealStart();
				this.nonClickableGUI4.GetComponentInChildren<BuffDisplay>().RealStart();
			}
			this.nonClickableGUI.GetComponentInChildren<BuffDisplay>().RealStart();
			if (this.coopMode)
			{
				this.playerAgent2.mainGUI.characterSelectScript.RealStart();
			}
			if (this.fourPlayerMode)
			{
				this.playerAgent2.mainGUI.characterSelectScript.RealStart();
				this.playerAgent3.mainGUI.characterSelectScript.RealStart();
				this.playerAgent4.mainGUI.characterSelectScript.RealStart();
			}
			this.playerAgent.mainGUI.characterSelectScript.RealStart();
			if (this.fourPlayerMode)
			{
				this.playerAgent.mainGUI.statsScreenScript.SetFourPlayerVals();
				this.playerAgent2.mainGUI.statsScreenScript.SetFourPlayerVals();
				this.playerAgent3.mainGUI.statsScreenScript.SetFourPlayerVals();
				this.playerAgent4.mainGUI.statsScreenScript.SetFourPlayerVals();
			}
			else
			{
				this.playerAgent.mainGUI.statsScreenScript.SetNormalVals();
				if (this.coopMode)
				{
					this.playerAgent2.mainGUI.statsScreenScript.SetNormalVals();
				}
			}
			if (this.basicSpawns)
			{
				this.readChunks.GetInfo();
				this.basicSpawn.GetInfo();
				this.basicWall.GetInfo();
				this.basicFloor.GetInfo();
				this.basicAgent.GetInfo();
				this.basicObject.GetInfo();
				this.basicItem.GetInfo();
				this.basicLight.GetInfo();
				this.basicPatrolPoint.GetInfo();
			}
			this.minimap.SetMinimapPosition();
			this.minimap.SetupPlayerMarkers();
			this.minimapBig.SetupPlayerMarkers();
			if (this.sessionDataBig.restoringGame)
			{
				this.minimap.SetPlayerMarkersActiveSinglePlayer();
				this.minimapBig.SetPlayerMarkersActiveSinglePlayer();
			}
		}
		else
		{
			this.levelFeelingsScript.RealAwakeB();
			this.cameraScript.RealAwakeB();
			if (this.coopMode)
			{
				this.cameraScriptS1.RealAwakeB();
				this.cameraScriptS2.RealAwakeB();
			}
			else if (this.fourPlayerMode)
			{
				this.cameraScriptS1.RealAwakeB();
				this.cameraScriptS2.RealAwakeB();
				this.cameraScriptS3.RealAwakeB();
				this.cameraScriptS4.RealAwakeB();
			}
			this.playerControl.RealAwakeB();
			if (this.coopMode)
			{
				this.mainGUI2.RealAwakeB();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.RealAwakeB();
				this.mainGUI3.RealAwakeB();
				this.mainGUI4.RealAwakeB();
			}
			this.mainGUI.RealAwakeB();
			if (this.coopMode)
			{
				this.worldSpaceGUI2.RealAwakeB();
			}
			if (this.fourPlayerMode)
			{
				this.worldSpaceGUI2.RealAwakeB();
				this.worldSpaceGUI3.RealAwakeB();
				this.worldSpaceGUI4.RealAwakeB();
			}
			this.worldSpaceGUI.RealAwakeB();
			if (this.coopMode)
			{
				this.mainGUI2.invInterface.RealAwakeB();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.invInterface.RealAwakeB();
				this.mainGUI3.invInterface.RealAwakeB();
				this.mainGUI4.invInterface.RealAwakeB();
			}
			this.mainGUI.invInterface.RealAwakeB();
			this.playerControl.RealStart();
			if (this.coopMode)
			{
				this.mainGUI2.RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.RealStartB();
				this.mainGUI3.RealStartB();
				this.mainGUI4.RealStartB();
			}
			this.mainGUI.RealStartB();
			if (this.coopMode)
			{
				this.worldSpaceGUI2.RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.worldSpaceGUI2.RealStartB();
				this.worldSpaceGUI3.RealStartB();
				this.worldSpaceGUI4.RealStartB();
			}
			this.worldSpaceGUI.RealStartB();
			if (this.coopMode)
			{
				this.nonClickableGUI2.RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.nonClickableGUI2.RealStartB();
				this.nonClickableGUI3.RealStartB();
				this.nonClickableGUI4.RealStartB();
			}
			this.nonClickableGUI.RealStartB();
			if (this.coopMode || this.fourPlayerMode)
			{
				this.playerAgent2.healthBar.agent = this.playerAgent2;
				this.playerAgent2.healthBar.RealAwakeB();
				this.playerAgent2.healthBar.RealStartB();
				this.playerAgent2.skillBar.agent = this.playerAgent2;
				this.playerAgent2.skillBar.RealAwakeB();
				this.playerAgent2.skillBar.RealStartB();
				if (this.fourPlayerMode)
				{
					this.playerAgent3.healthBar.agent = this.playerAgent3;
					this.playerAgent3.healthBar.RealAwakeB();
					this.playerAgent3.healthBar.RealStartB();
					this.playerAgent3.skillBar.agent = this.playerAgent3;
					this.playerAgent3.skillBar.RealAwakeB();
					this.playerAgent3.skillBar.RealStartB();
					this.playerAgent4.healthBar.agent = this.playerAgent4;
					this.playerAgent4.healthBar.RealAwakeB();
					this.playerAgent4.healthBar.RealStartB();
					this.playerAgent4.skillBar.agent = this.playerAgent4;
					this.playerAgent4.skillBar.RealAwakeB();
					this.playerAgent4.skillBar.RealStartB();
				}
			}
			this.playerAgent.healthBar.agent = this.playerAgent;
			this.playerAgent.healthBar.RealAwakeB();
			this.playerAgent.healthBar.RealStartB();
			this.playerAgent.skillBar.agent = this.playerAgent;
			this.playerAgent.skillBar.RealAwakeB();
			this.playerAgent.skillBar.RealStartB();
			if (this.coopMode)
			{
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().agent = this.playerAgent2;
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().agent = this.playerAgent2;
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStartB();
				this.nonClickableGUI3.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().agent = this.playerAgent3;
				this.nonClickableGUI3.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStartB();
				this.nonClickableGUI4.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().agent = this.playerAgent4;
				this.nonClickableGUI4.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStartB();
			}
			this.nonClickableGUI.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().agent = this.playerAgent;
			this.nonClickableGUI.GetComponentInChildren<BuffDisplay>().transform.Find("MoneySlot").GetComponent<MoneySlot>().RealStartB();
			if (this.coopMode)
			{
				this.mainGUI2.characterSheetScript.RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.characterSheetScript.RealStartB();
				this.mainGUI3.characterSheetScript.RealStartB();
				this.mainGUI4.characterSheetScript.RealStartB();
			}
			this.mainGUI.characterSheetScript.RealStartB();
			if (this.coopMode)
			{
				this.mainGUI2.bigImageScript.RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI2.bigImageScript.RealStartB();
				this.mainGUI3.bigImageScript.RealStartB();
				this.mainGUI4.bigImageScript.RealStartB();
			}
			this.mainGUI.bigImageScript.RealStartB();
			this.mainGUI.setSeedScript.RealStartB();
			this.mainGUI.bigMessageScript.RealStartB();
			this.mainGUI.creditsListScript.RealStartB();
			if (this.fourPlayerMode)
			{
				this.mainGUI.arcadeGUIScript.RealStart();
				this.mainGUI2.arcadeGUIScript.RealStart();
				this.mainGUI3.arcadeGUIScript.RealStart();
				this.mainGUI4.arcadeGUIScript.RealStart();
			}
			if (this.coopMode)
			{
				this.playerAgent2.statusEffects.myStatusEffectDisplay.RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.playerAgent2.statusEffects.myStatusEffectDisplay.RealStartB();
				this.playerAgent3.statusEffects.myStatusEffectDisplay.RealStartB();
				this.playerAgent4.statusEffects.myStatusEffectDisplay.RealStartB();
			}
			this.playerAgent.statusEffects.myStatusEffectDisplay.RealStartB();
			if (this.coopMode)
			{
				this.playerAgent2.statusEffects.myTraitDisplay.RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.playerAgent2.statusEffects.myTraitDisplay.RealStartB();
				this.playerAgent3.statusEffects.myTraitDisplay.RealStartB();
				this.playerAgent4.statusEffects.myTraitDisplay.RealStartB();
			}
			this.playerAgent.statusEffects.myTraitDisplay.RealStartB();
			if (this.coopMode)
			{
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().agent = this.playerAgent2;
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().agent = this.playerAgent2;
				this.nonClickableGUI2.GetComponentInChildren<BuffDisplay>().RealStartB();
				this.nonClickableGUI3.GetComponentInChildren<BuffDisplay>().agent = this.playerAgent3;
				this.nonClickableGUI3.GetComponentInChildren<BuffDisplay>().RealStartB();
				this.nonClickableGUI4.GetComponentInChildren<BuffDisplay>().agent = this.playerAgent4;
				this.nonClickableGUI4.GetComponentInChildren<BuffDisplay>().RealStartB();
			}
			this.nonClickableGUI.GetComponentInChildren<BuffDisplay>().agent = this.playerAgent;
			this.nonClickableGUI.GetComponentInChildren<BuffDisplay>().RealStartB();
			if (this.coopMode)
			{
				this.playerAgent2.mainGUI.characterSelectScript.RealStartB();
			}
			if (this.fourPlayerMode)
			{
				this.playerAgent2.mainGUI.characterSelectScript.RealStartB();
				this.playerAgent3.mainGUI.characterSelectScript.RealStartB();
				this.playerAgent4.mainGUI.characterSelectScript.RealStartB();
			}
			this.playerAgent.mainGUI.characterSelectScript.RealStartB();
			if (this.fourPlayerMode)
			{
				this.playerAgent.mainGUI.statsScreenScript.SetFourPlayerVals();
				this.playerAgent2.mainGUI.statsScreenScript.SetFourPlayerVals();
				this.playerAgent3.mainGUI.statsScreenScript.SetFourPlayerVals();
				this.playerAgent4.mainGUI.statsScreenScript.SetFourPlayerVals();
			}
			else
			{
				this.playerAgent.mainGUI.statsScreenScript.SetNormalVals();
				if (this.coopMode)
				{
					this.playerAgent2.mainGUI.statsScreenScript.SetNormalVals();
				}
			}
			this.mainGUI.questSheetScript.StartRealB();
			this.stats.RealStart();
			for (int i = 0; i < this.mainGUI.invInterface.Slots.Count; i++)
			{
				this.mainGUI.invInterface.Slots[i].RealStartB();
				if (this.coopMode || this.fourPlayerMode)
				{
					this.mainGUI2.invInterface.Slots[i].RealStartB();
				}
				if (this.fourPlayerMode)
				{
					this.mainGUI3.invInterface.Slots[i].RealStartB();
					this.mainGUI4.invInterface.Slots[i].RealStartB();
				}
			}
			for (int j = 0; j < this.buttonHelpersList.Count; j++)
			{
				try
				{
					this.buttonHelpersList[j].RealStartB();
				}
				catch
				{
				}
			}
			for (int k = 0; k < this.mainGUI.questSheetScript.questSlot.Length; k++)
			{
				QuestSlot questSlot = this.mainGUI.questSheetScript.questSlot[k];
				questSlot.RealStartB();
				for (int l = 0; l < questSlot.invSlots.Count; l++)
				{
					questSlot.invSlots[l].RealStartB();
				}
			}
			this.minimap.SetMinimapPosition();
			this.minimap.SetupPlayerMarkers();
			this.minimapBig.SetupPlayerMarkers();
		}
		if (!this.agentPools || !this.spawnedDummyAndBackupAgents)
		{
			this.SpawnDummyAndBackupAgents();
			this.spawnedDummyAndBackupAgents = true;
		}
		int num = 1;
		this.dummyAgent.agentID = num++;
		this.dummyAgent.UID = num;
		this.backupAgent1.agentID = num++;
		this.backupAgent1.UID = num;
		this.backupAgent2.agentID = num++;
		this.backupAgent2.UID = num;
		this.backupAgent3.agentID = num++;
		this.backupAgent3.UID = num;
		this.backupAgent4.agentID = num++;
		this.backupAgent4.UID = num;
		for (int m = 0; m < 10; m++)
		{
			this.backupAgent0[m].agentID = num++;
			this.backupAgent0[m].UID = num;
		}
		this.agentCount = 32;
		if (this.serverPlayer)
		{
			this.loadLevel.loadStuff();
			return;
		}
		base.StartCoroutine(this.loadLevel.loadStuffWait());
	}

	public void RealAwake()
	{
		Debug.Log("GC RealAwake");
		if (this.scaledDown)
		{
			this.playerAgent.transform.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		this.playerAgent.target = GameObject.Find("Target1").GetComponent<Target>();
		this.playerAgent.targetImage = GameObject.Find("TargetImage1").GetComponent<TargetImage>();
		this.playerAgent.targetImageThrow = GameObject.Find("TargetImageThrow1").GetComponent<TargetImage>();
		this.playerAgent.targetImage.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
		this.playerAgent.targetImage.agent = this.playerAgent;
		this.playerAgent.targetImageThrow.agent = this.playerAgent;
		if (this.coopMode || this.fourPlayerMode)
		{
			this.playerAgent.targetImageThrow.spr.SetSprite("TargetP1");
		}
		if (this.coopMode || this.fourPlayerMode)
		{
			if (this.playerAgent2.controllerTypeSpecific != "Keyboard")
			{
				this.playerAgent2.target = GameObject.Find("Target2").GetComponent<Target>();
				this.playerAgent2.targetImage = GameObject.Find("TargetImage2").GetComponent<TargetImage>();
				this.playerAgent2.targetImageThrow = GameObject.Find("TargetImageThrow2").GetComponent<TargetImage>();
				this.playerAgent2.targetImage.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
				this.playerAgent2.targetImage.agent = this.playerAgent2;
				this.playerAgent2.targetImageThrow.agent = this.playerAgent2;
				this.playerAgent2.targetImageThrow.spr.SetSprite("TargetP2");
			}
			if (this.fourPlayerMode)
			{
				if (this.playerAgent3.controllerTypeSpecific != "Keyboard")
				{
					this.playerAgent3.target = GameObject.Find("Target3").GetComponent<Target>();
					this.playerAgent3.targetImage = GameObject.Find("TargetImage3").GetComponent<TargetImage>();
					this.playerAgent3.targetImageThrow = GameObject.Find("TargetImageThrow3").GetComponent<TargetImage>();
					this.playerAgent3.targetImage.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
					this.playerAgent3.targetImage.agent = this.playerAgent3;
					this.playerAgent3.targetImageThrow.agent = this.playerAgent3;
					this.playerAgent3.targetImageThrow.spr.SetSprite("TargetP3");
				}
				if (this.playerAgent4.controllerTypeSpecific != "Keyboard")
				{
					this.playerAgent4.target = GameObject.Find("Target4").GetComponent<Target>();
					this.playerAgent4.targetImage = GameObject.Find("TargetImage4").GetComponent<TargetImage>();
					this.playerAgent4.targetImageThrow = GameObject.Find("TargetImageThrow4").GetComponent<TargetImage>();
					if (!this.sessionDataBig.threePlayer)
					{
						this.playerAgent4.targetImage.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
					}
					this.playerAgent4.targetImage.agent = this.playerAgent4;
					this.playerAgent4.targetImageThrow.agent = this.playerAgent4;
					this.playerAgent4.targetImageThrow.spr.SetSprite("TargetP4");
				}
			}
		}
		if (this.lightingType == "Full" || this.lightingType == "Med")
		{
			RenderSettings.ambientLight = new Color32(58, 58, 58, byte.MaxValue);
		}
		else
		{
			RenderSettings.ambientLight = new Color32(79, 79, 79, byte.MaxValue);
		}
		this.normalShader = Shader.Find("tk2d/BlendVertexColor");
		this.litShader = Shader.Find("tk2d/LitBlendVertexColor");
		this.lightUpShader = Shader.Find("tk2d/BlendAdditiveVertexColor");
		this.normalColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.darkerColor = new Color32(170, 170, 170, byte.MaxValue);
		this.lightUpColor = new Color32(82, 75, 50, byte.MaxValue);
		this.brightColor = new Color32(25, 25, 25, byte.MaxValue);
		this.flashColor = new Color32(254, 254, 254, 254);
		this.burntColor = new Color32(64, 64, 64, byte.MaxValue);
		this.frozenColor = new Color32(0, 150, byte.MaxValue, byte.MaxValue);
		this.playerAgent.worldSpaceGUI = this.worldSpaceGUI;
		this.worldSpaceGUI.agent = this.playerAgent;
		if (this.coopMode || this.fourPlayerMode)
		{
			this.worldSpaceGUI2.gameObject.SetActive(true);
			this.worldSpaceGUIP2Tr.gameObject.SetActive(true);
			this.playerAgent2.worldSpaceGUI = this.worldSpaceGUI2;
			this.worldSpaceGUI2.agent = this.playerAgent2;
			foreach (object obj in this.worldSpaceGUI2.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.name == "TalkTextNest" || transform.name == "StatusEffectTextNest")
				{
					Object.Destroy(transform.gameObject);
				}
			}
			if (this.coopMode)
			{
				this.worldSpaceGUIP3Tr.gameObject.SetActive(false);
				this.worldSpaceGUIP4Tr.gameObject.SetActive(false);
			}
			if (!this.fourPlayerMode)
			{
				goto IL_0832;
			}
			this.worldSpaceGUI3.gameObject.SetActive(true);
			this.worldSpaceGUIP3Tr.gameObject.SetActive(true);
			this.playerAgent3.worldSpaceGUI = this.worldSpaceGUI3;
			this.worldSpaceGUI3.agent = this.playerAgent3;
			foreach (object obj2 in this.worldSpaceGUI3.transform)
			{
				Transform transform2 = (Transform)obj2;
				if (transform2.name == "TalkTextNest" || transform2.name == "StatusEffectTextNest")
				{
					Object.Destroy(transform2.gameObject);
				}
			}
			this.worldSpaceGUI4.gameObject.SetActive(true);
			this.worldSpaceGUIP4Tr.gameObject.SetActive(true);
			this.playerAgent4.worldSpaceGUI = this.worldSpaceGUI4;
			this.worldSpaceGUI4.agent = this.playerAgent4;
			using (IEnumerator enumerator = this.worldSpaceGUI4.transform.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj3 = enumerator.Current;
					Transform transform3 = (Transform)obj3;
					if (transform3.name == "TalkTextNest" || transform3.name == "StatusEffectTextNest")
					{
						Object.Destroy(transform3.gameObject);
					}
				}
				goto IL_0832;
			}
		}
		if (this.fourPlayerMode)
		{
			try
			{
				this.worldSpaceGUI2.gameObject.SetActive(false);
				this.worldSpaceGUI3.gameObject.SetActive(false);
				this.worldSpaceGUI4.gameObject.SetActive(false);
				this.worldSpaceGUIP2Tr.gameObject.SetActive(false);
				this.worldSpaceGUIP3Tr.gameObject.SetActive(false);
				this.worldSpaceGUIP4Tr.gameObject.SetActive(false);
				goto IL_0832;
			}
			catch
			{
				goto IL_0832;
			}
		}
		try
		{
			this.worldSpaceGUI2.gameObject.SetActive(false);
			this.worldSpaceGUI3.gameObject.SetActive(false);
			this.worldSpaceGUI4.gameObject.SetActive(false);
			this.worldSpaceGUIP2Tr.gameObject.SetActive(false);
			this.worldSpaceGUIP3Tr.gameObject.SetActive(false);
			this.worldSpaceGUIP4Tr.gameObject.SetActive(false);
		}
		catch
		{
		}
		IL_0832:
		this.nonClickableGUI.agent = this.playerAgent;
		if (this.coopMode || this.fourPlayerMode)
		{
			this.nonClickableGUI2.gameObject.SetActive(true);
			this.nonClickableGUI2.agent = this.playerAgent2;
			foreach (object obj4 in this.nonClickableGUI2.transform)
			{
				Transform transform4 = (Transform)obj4;
				if (transform4.name == "Minimap" || transform4.name == "MinimapBig")
				{
					Object.Destroy(transform4.gameObject);
				}
			}
			if (this.fourPlayerMode)
			{
				this.nonClickableGUI3.gameObject.SetActive(true);
				this.nonClickableGUI3.agent = this.playerAgent3;
				foreach (object obj5 in this.nonClickableGUI3.transform)
				{
					Transform transform5 = (Transform)obj5;
					if (transform5.name == "Minimap" || transform5.name == "MinimapBig")
					{
						Object.Destroy(transform5.gameObject);
					}
				}
				this.nonClickableGUI4.gameObject.SetActive(true);
				this.nonClickableGUI4.agent = this.playerAgent4;
				using (IEnumerator enumerator = this.nonClickableGUI4.transform.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj6 = enumerator.Current;
						Transform transform6 = (Transform)obj6;
						if (transform6.name == "Minimap" || transform6.name == "MinimapBig")
						{
							Object.Destroy(transform6.gameObject);
						}
					}
					goto IL_0AAE;
				}
			}
			this.nonClickableGUI3.gameObject.SetActive(false);
			this.nonClickableGUI4.gameObject.SetActive(false);
		}
		else
		{
			if (this.fourPlayerMode)
			{
				try
				{
					this.nonClickableGUI2.gameObject.SetActive(false);
					this.nonClickableGUI3.gameObject.SetActive(false);
					this.nonClickableGUI4.gameObject.SetActive(false);
					goto IL_0AAE;
				}
				catch
				{
					goto IL_0AAE;
				}
			}
			try
			{
				this.nonClickableGUI2.gameObject.SetActive(false);
				this.nonClickableGUI3.gameObject.SetActive(false);
				this.nonClickableGUI4.gameObject.SetActive(false);
			}
			catch
			{
			}
		}
		IL_0AAE:
		if (this.arcadeMode)
		{
			if (this.sessionDataBig.curLevel == 0 || this.sessionDataBig.curLevel == 201)
			{
				this.nonClickableGUI.GetComponent<Canvas>().enabled = false;
				this.nonClickableGUI2.GetComponent<Canvas>().enabled = false;
				this.nonClickableGUI3.GetComponent<Canvas>().enabled = false;
				this.nonClickableGUI4.GetComponent<Canvas>().enabled = false;
			}
			this.mainGUI.transform.Find("TitleTextBottom").gameObject.SetActive(true);
		}
		this.playerAgent.mainGUI = this.mainGUI;
		this.mainGUI.agent = this.playerAgent;
		if (this.coopMode || this.fourPlayerMode)
		{
			this.mainGUI.gameObject.SetActive(true);
			try
			{
				this.mainGUI2 = GameObject.Find("MainGUI2").GetComponent<MainGUI>();
			}
			catch
			{
			}
			this.mainGUI2.gameObject.SetActive(true);
			this.mainGUI2.agent = this.playerAgent2;
			this.playerAgent2.mainGUI = this.mainGUI2;
			foreach (object obj7 in this.mainGUI2.transform)
			{
				Transform transform7 = (Transform)obj7;
				if (transform7.name == "Fader" || transform7.name == "MainMenu" || transform7.name == "DemoMenu" || transform7.name == "FPSCounter" || transform7.name == "Timer" || transform7.name == "FeedbackButton" || transform7.name == "VersionText" || transform7.name == "VersionText2" || transform7.name == "Divider" || transform7.name == "Curtains")
				{
					Object.Destroy(transform7.gameObject);
				}
			}
			if (this.fourPlayerMode)
			{
				this.mainGUI3.gameObject.SetActive(true);
				this.mainGUI3.agent = this.playerAgent3;
				this.playerAgent3.mainGUI = this.mainGUI3;
				foreach (object obj8 in this.mainGUI3.transform)
				{
					Transform transform8 = (Transform)obj8;
					if (transform8.name == "Fader" || transform8.name == "MainMenu" || transform8.name == "DemoMenu" || transform8.name == "FPSCounter" || transform8.name == "Timer" || transform8.name == "FeedbackButton" || transform8.name == "VersionText" || transform8.name == "VersionText2" || transform8.name == "Divider" || transform8.name == "Curtains")
					{
						Object.Destroy(transform8.gameObject);
					}
				}
				this.mainGUI4.gameObject.SetActive(true);
				this.mainGUI4.agent = this.playerAgent4;
				this.playerAgent4.mainGUI = this.mainGUI4;
				foreach (object obj9 in this.mainGUI4.transform)
				{
					Transform transform9 = (Transform)obj9;
					if (transform9.name == "Fader" || transform9.name == "MainMenu" || transform9.name == "DemoMenu" || transform9.name == "FPSCounter" || transform9.name == "Timer" || transform9.name == "FeedbackButton" || transform9.name == "VersionText" || transform9.name == "VersionText2" || transform9.name == "Divider" || transform9.name == "Curtains")
					{
						Object.Destroy(transform9.gameObject);
					}
				}
				this.menuGUI.SetResolutionAspect();
				return;
			}
		}
		else
		{
			if (this.fourPlayerMode)
			{
				try
				{
					this.mainGUI2.startedMainGUICoroutines = false;
					this.mainGUI3.startedMainGUICoroutines = false;
					this.mainGUI4.startedMainGUICoroutines = false;
					this.mainGUI2.gameObject.SetActive(false);
					this.mainGUI3.gameObject.SetActive(false);
					this.mainGUI4.gameObject.SetActive(false);
					return;
				}
				catch
				{
					return;
				}
			}
			try
			{
				this.mainGUI2.startedMainGUICoroutines = false;
				this.mainGUI2.gameObject.SetActive(false);
			}
			catch
			{
			}
		}
	}

	public void ChangeLanguage(string myLanguage)
	{
		this.sessionDataBig.newLanguageNextLevel = true;
		this.sessionDataBig.gameLanguage = myLanguage;
	}

	public void ChangeFontProtip()
	{
		if (this.sessionDataBig.gameLanguage == "brazilian" || this.sessionDataBig.gameLanguage == "spanish" || this.sessionDataBig.gameLanguage == "french" || this.sessionDataBig.gameLanguage == "russian" || this.sessionDataBig.gameLanguage == "german" || this.sessionDataBig.fanTranslationsOn)
		{
			this.changeFont = true;
			this.SetFont(this.proTip.transform.GetChild(0).transform.GetChild(0).GetComponent<Text>());
			this.SetFont(this.proTip.transform.GetChild(0).Find("ProTipEscText").GetComponent<Text>());
			this.SetFont(this.proTip.transform.GetChild(0).Find("ProTipEscTextJ").GetComponent<Text>());
			return;
		}
		if (this.sessionDataBig.gameLanguage == "schinese" || this.sessionDataBig.gameLanguage == "koreana")
		{
			this.proTip.transform.GetChild(0).transform.GetChild(0).GetComponent<Text>().font = this.munroFont;
			this.proTip.transform.GetChild(0).Find("ProTipEscText").GetComponent<Text>()
				.font = this.munroFont;
			this.proTip.transform.GetChild(0).Find("ProTipEscTextJ").GetComponent<Text>()
				.font = this.munroFont;
		}
	}

	public void ChangeFont()
	{
		this.ChangeFontProtip();
		if (this.sessionDataBig.gameLanguage == "brazilian" || this.sessionDataBig.gameLanguage == "spanish" || this.sessionDataBig.gameLanguage == "french" || this.sessionDataBig.gameLanguage == "russian" || this.sessionDataBig.gameLanguage == "german" || this.sessionDataBig.gameLanguage == "schinese" || this.sessionDataBig.gameLanguage == "koreana" || this.sessionDataBig.fanTranslationsOn || this.sessionDataBig.fontSelection == "AlternateFont")
		{
			this.changeFont = true;
			foreach (Text text in this.mainGUI.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text);
			}
			foreach (Text text2 in this.worldSpaceGUI.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text2);
			}
			foreach (Text text3 in this.nonClickableGUI.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text3);
			}
			foreach (Text text4 in this.mainGUI2.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text4);
			}
			foreach (Text text5 in this.worldSpaceGUI2.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text5);
			}
			foreach (Text text6 in this.nonClickableGUI2.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text6);
			}
			foreach (Text text7 in this.mainGUI3.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text7);
			}
			foreach (Text text8 in this.worldSpaceGUI3.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text8);
			}
			foreach (Text text9 in this.nonClickableGUI3.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text9);
			}
			foreach (Text text10 in this.mainGUI4.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text10);
			}
			foreach (Text text11 in this.worldSpaceGUI4.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text11);
			}
			foreach (Text text12 in this.nonClickableGUI4.transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text12);
			}
			foreach (Text text13 in GameObject.Find("WorldSpaceGUIZoom").transform.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text13);
			}
			foreach (Text text14 in this.worldSpaceGUIP1Tr.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text14);
			}
			foreach (Text text15 in this.worldSpaceGUIP2Tr.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text15);
			}
			foreach (Text text16 in this.worldSpaceGUIP3Tr.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text16);
			}
			foreach (Text text17 in this.worldSpaceGUIP4Tr.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text17);
			}
			foreach (Text text18 in this.worldSpaceGUIAltTr.GetComponentsInChildren<Text>(true))
			{
				this.SetFont(text18);
			}
		}
	}

	public void SetFont(Text myText)
	{
		if (!(this.sessionDataBig.gameLanguage == "russian"))
		{
			if (this.sessionDataBig.gameLanguage == "koreana" || this.sessionDataBig.gameLanguage == "schinese")
			{
				if (this.consoleVersion)
				{
					myText.font = this.munroFont;
					return;
				}
			}
			else if (this.sessionDataBig.usePolishCharacters)
			{
				if (this.sessionDataBig.fontSelection == "AlternateFont")
				{
					myText.font = this.altFont;
					return;
				}
				myText.font = this.munroExpandedFont;
				return;
			}
			else
			{
				if (this.sessionDataBig.fontSelection == "AlternateFont")
				{
					myText.font = this.altFont;
					return;
				}
				myText.font = this.munroExpandedFont;
			}
			return;
		}
		if (this.sessionDataBig.fontSelection == "AlternateFont")
		{
			myText.font = this.altFont;
			return;
		}
		myText.font = this.russianFont;
	}

	public string linuxFixString(string originalString)
	{
		return originalString.Replace("İ", "").Replace("į", "").Replace("Ĳ", "")
			.Replace("ı", "")
			.Replace("Ĵ", "")
			.Replace("Ě", "")
			.Replace("ě", "")
			.Replace("Ĝ", "")
			.Replace("ĝ", "")
			.Replace("Ğ", "")
			.Replace("ğ", "")
			.Replace("Ġ", "")
			.Replace("ġ", "")
			.Replace("Ģ", "")
			.Replace("ģ", "")
			.Replace("Ĥ", "")
			.Replace("ĥ", "")
			.Replace("Ę", "")
			.Replace("ę", "")
			.Replace("ĕ", "")
			.Replace("Ĭ", "")
			.Replace("&Euml;", "")
			.Replace("Ķ", "");
	}

	public void SetVersionText()
	{
		if (this.version.Contains("special") || this.consoleVersion)
		{
			this.versionText.gameObject.SetActive(false);
			this.versionText2.gameObject.SetActive(false);
			return;
		}
		if (this.demoMode)
		{
			this.versionText.gameObject.SetActive(false);
			this.versionText2.gameObject.SetActive(false);
			return;
		}
		this.versionText.gameObject.SetActive(false);
		this.versionText2.gameObject.SetActive(true);
		if (this.version == "Alpha E3")
		{
			this.versionText2.text = "Streets of Rogue";
			return;
		}
		if (this.consoleVersion)
		{
			this.versionText2.text = this.versionConsole;
			return;
		}
		this.versionText2.text = this.version;
	}

	public void SetDailyRunText()
	{
		if (this.version.Contains("special"))
		{
			return;
		}
		this.dailyRunText.text = "";
		if (!this.demoMode)
		{
			if (this.menuGUI.mutatorList == null)
			{
				this.menuGUI.mutatorList = this.menuGUI.transform.Find("MutatorList").GetComponent<Text>();
			}
			this.menuGUI.mutatorList.text = "";
		}
		if ((this.sessionDataBig.startedGame || this.wasLevelEditingLevel || this.wasLevelEditingCampaign) && !this.demoMode)
		{
			this.dailyRunText.gameObject.SetActive(true);
			this.dailyRunText.GetComponent<Canvas>().sortingOrder = 15;
			int num = 0;
			if (this.sessionDataBig.dailyRun)
			{
				this.dailyRunText.text = this.nameDB.GetName("DailyRunButton", "Interface") + " " + GameController.gameController.sessionDataBig.dailyRunDate;
				if (this.sessionDataBig.challenges.Count > 0)
				{
					Text text = this.dailyRunText;
					text.text += " - ";
				}
			}
			if (this.sessionDataBig.userSetSeed != "" && this.sessionDataBig.userSetSeed != null)
			{
				Text text2 = this.dailyRunText;
				text2.text = text2.text + this.nameDB.GetName("Seed", "Interface") + ": " + this.sessionDataBig.userSetSeed;
				if (this.sessionData.charactersExceed)
				{
					Text text3 = this.dailyRunText;
					text3.text += ", ";
				}
				num++;
			}
			if (this.sessionData.charactersExceed && !this.usingCustomCampaignCharacters)
			{
				Text text4 = this.dailyRunText;
				text4.text += this.nameDB.GetName("CharacterExceeded", "Interface");
				num++;
			}
			if (this.sessionDataBig.challenges.Count > 0)
			{
				foreach (string text5 in this.sessionDataBig.challenges)
				{
					string challengeName = this.unlocks.GetChallengeName(text5);
					if (num == 0)
					{
						Text text6 = this.dailyRunText;
						text6.text += challengeName;
					}
					else if (num == 1)
					{
						Text text7 = this.dailyRunText;
						text7.text = text7.text + ", " + challengeName;
					}
					else if (num == 2)
					{
						Text text8 = this.dailyRunText;
						text8.text = text8.text + ", " + challengeName;
					}
					else if (num == 3)
					{
						Text text9 = this.dailyRunText;
						text9.text += "...";
					}
					num++;
				}
			}
			this.menuGUI.mutatorList.text = "";
			if (this.sessionDataBig.userSetSeed != "" && this.sessionDataBig.userSetSeed != null)
			{
				Text text10 = this.menuGUI.mutatorList;
				text10.text = string.Concat(new string[]
				{
					text10.text,
					this.nameDB.GetName("Seed", "Interface"),
					": ",
					this.sessionDataBig.userSetSeed,
					"\n"
				});
			}
			else if (this.levelType != "HomeBase" && this.levelType != "Tutorial")
			{
				Text text10 = this.menuGUI.mutatorList;
				text10.text = string.Concat(new string[]
				{
					text10.text,
					this.nameDB.GetName("Seed", "Interface"),
					": ",
					this.loadLevel.randomSeedLetter,
					"\n"
				});
			}
			if (this.sessionData.charactersExceed && !this.usingCustomCampaignCharacters)
			{
				Text mutatorList = this.menuGUI.mutatorList;
				mutatorList.text = mutatorList.text + this.nameDB.GetName("CharacterExceeded", "Interface") + "\n";
			}
			for (int i = 0; i < this.sessionDataBig.challenges.Count; i++)
			{
				Text mutatorList2 = this.menuGUI.mutatorList;
				mutatorList2.text = mutatorList2.text + this.unlocks.GetChallengeName(this.sessionDataBig.challenges[i]) + "\n";
			}
			Text mutatorList3 = this.menuGUI.mutatorList;
			mutatorList3.text += "\n";
		}
	}

	private void RealStart()
	{
		this.sessionData = SessionData.sessionData;
		this.sessionDataBig = SessionDataBig.sessionDataBig;
		this.SetVersionText();
		this.SetDailyRunText();
		this.mainGUI.characterSelectScript = GameObject.Find("CharacterSelectMenu").GetComponent<CharacterSelect>();
		this.mainGUI.characterSelectScript.RealAwake();
		this.mainGUI.characterSelectScript.LoadCharacters();
	}

	public void SpawnDummyAndBackupAgents()
	{
		Agent component = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, new Vector3(500f, 500f, 0f), Quaternion.Euler(0f, 0f, 90f)).GetComponent<Agent>();
		component.dirtyObject = true;
		component.name = "DummyAgent";
		int num = 10;
		for (int i = 0; i < num; i++)
		{
			Agent component2 = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, new Vector3(512f, 500f, 0f), Quaternion.Euler(0f, 0f, 90f)).GetComponent<Agent>();
			component2.dirtyObject = true;
			this.backupAgent0.Add(component2);
			component2.name = "BackupAgent0_" + i.ToString();
			component2.SetupSpecialInvDatabase();
			component2.isBackup = true;
			component2.availableBackupAgent = true;
		}
		GameObject gameObject = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, new Vector3(503f, 500f, 0f), Quaternion.Euler(0f, 0f, 90f));
		this.backupAgent1 = gameObject.GetComponent<Agent>();
		this.backupAgent1.dirtyObject = true;
		this.backupAgent1.name = "BackupAgent1";
		this.backupAgent1.SetupSpecialInvDatabase();
		this.backupAgent1.isBackup = true;
		GameObject gameObject2 = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, new Vector3(506f, 500f, 0f), Quaternion.Euler(0f, 0f, 90f));
		this.backupAgent2 = gameObject2.GetComponent<Agent>();
		this.backupAgent2.dirtyObject = true;
		this.backupAgent2.name = "BackupAgent2";
		this.backupAgent2.SetupSpecialInvDatabase();
		this.backupAgent2.isBackup = true;
		GameObject gameObject3 = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, new Vector3(509f, 500f, 0f), Quaternion.Euler(0f, 0f, 90f));
		this.backupAgent3 = gameObject3.GetComponent<Agent>();
		this.backupAgent3.dirtyObject = true;
		this.backupAgent3.name = "BackupAgent3";
		this.backupAgent3.SetupSpecialInvDatabase();
		this.backupAgent3.isBackup = true;
		GameObject gameObject4 = Object.Instantiate<GameObject>(this.scriptObject.GetComponent<SpawnerMain>().agentPrefab, new Vector3(512f, 500f, 0f), Quaternion.Euler(0f, 0f, 90f));
		this.backupAgent4 = gameObject4.GetComponent<Agent>();
		this.backupAgent4.dirtyObject = true;
		this.backupAgent4.name = "BackupAgent4";
		this.backupAgent4.SetupSpecialInvDatabase();
		this.backupAgent4.isBackup = true;
		this.dummyAgent = component;
		component.isDummy = true;
		this.agentDic.Remove(component.agentID);
		this.agentList.Remove(component);
		this.agentDicWithBackups.Remove(component.agentID);
		this.agentListWithBackups.Remove(component);
		this.playfieldObjectDic.Remove(component.UID);
		for (int j = 0; j < this.backupAgent0.Count; j++)
		{
			this.agentDic.Remove(this.backupAgent0[j].agentID);
			this.agentList.Remove(this.backupAgent0[j]);
			this.playfieldObjectDic.Remove(this.backupAgent0[j].UID);
		}
		this.agentDic.Remove(this.backupAgent1.agentID);
		this.agentList.Remove(this.backupAgent1);
		this.playfieldObjectDic.Remove(this.backupAgent1.UID);
		this.agentDic.Remove(this.backupAgent2.agentID);
		this.agentList.Remove(this.backupAgent2);
		this.playfieldObjectDic.Remove(this.backupAgent2.UID);
		this.agentDic.Remove(this.backupAgent3.agentID);
		this.agentList.Remove(this.backupAgent3);
		this.playfieldObjectDic.Remove(this.backupAgent3.UID);
		this.agentDic.Remove(this.backupAgent4.agentID);
		this.agentList.Remove(this.backupAgent4);
		this.playfieldObjectDic.Remove(this.backupAgent4.UID);
		List<Agent> list = new List<Agent>();
		list.Add(component);
		for (int k = 0; k < this.backupAgent0.Count; k++)
		{
			list.Add(this.backupAgent0[k]);
		}
		list.Add(this.backupAgent1);
		list.Add(this.backupAgent2);
		list.Add(this.backupAgent3);
		list.Add(this.backupAgent4);
		for (int l = 0; l < list.Count; l++)
		{
			Agent agent = list[l];
			if (l == 0)
			{
				agent.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
				agent.wallDestroyDetector.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
				agent.agentCollider.enabled = false;
				agent.EnableHitboxes(false);
				agent.agentItemCollider.enabled = false;
				agent.dangerDetector.enabled = false;
				agent.wallDestroyDetectorCollider.enabled = false;
				agent.wallDestroyDetector.mySmallerDetectorCollider.enabled = false;
				agent.rb.simulated = false;
				agent.agentColliderNormalRb.simulated = false;
				agent.agentColliderDeadRb.simulated = false;
				agent.agentItemColliderRb.simulated = false;
				agent.wallDestroyDetector.rb.simulated = false;
				agent.SimulateMouseboxesRb(false);
				agent.agentSpriteAnimator.enabled = false;
				agent.gun.gunAnim.enabled = false;
				agent.gun.gunContainerAnim.enabled = false;
				agent.melee.meleeContainerAnim.enabled = false;
				agent.agentHitboxScript.headAnim.enabled = false;
				agent.agentHitboxScript.bodyAnim.enabled = false;
				agent.agentHitboxScript.armsAnim.enabled = false;
				agent.agentHitboxScript.legsAnim.enabled = false;
				agent.agentHitboxScript.wholeBodyAnim.enabled = false;
			}
			else
			{
				agent.gameObject.SetActive(false);
			}
		}
	}

	private void OnGameLobbyJoinRequested(GameLobbyJoinRequested_t pCallback)
	{
		Debug.Log("OnGameLobbyJoinRequested");
		this.inviteLobby = pCallback.m_steamIDLobby;
		SteamMatchmaking.RequestLobbyData(this.inviteLobby);
	}

	private void JoinLobbyAtStart(string myLobbyString)
	{
		Debug.Log("JoinLobbyAtStart: " + myLobbyString);
		base.StartCoroutine(this.JoinLobbyAtStart2(myLobbyString));
	}

	private IEnumerator JoinLobbyAtStart2(string myLobbyString)
	{
		while (!this.menuGUI.onMenu)
		{
			yield return null;
		}
		Debug.Log("JoinLobbyAtStart2: " + myLobbyString);
		ulong num = ulong.Parse(myLobbyString);
		this.inviteLobby = (CSteamID)num;
		SteamMatchmaking.RequestLobbyData(this.inviteLobby);
		yield break;
	}

	private void OnGetLobbyInfo(LobbyDataUpdate_t result)
	{
		if (this.inviteLobby != CSteamID.Nil)
		{
			this.gettingInvitedToGame = true;
			this.sessionDataBig.inviteLobby = this.inviteLobby.m_SteamID;
			string lobbyData = this.steamGog.GetLobbyData(this.sessionDataBig.inviteLobby, "password");
			string lobbyData2 = this.steamGog.GetLobbyData(this.sessionDataBig.inviteLobby, "version");
			Debug.Log("Pass: " + lobbyData);
			Debug.Log("Version: " + lobbyData2);
			this.loadLevel.QuitToMainMenu("InvitedToMatch");
			this.gettingInvitedToGame = false;
		}
	}

	private void JoinLobbyAtStartGalaxy(string myLobbyString)
	{
		myLobbyString = myLobbyString.Remove(0, 6);
		Debug.Log("JoinLobbyAtStartGalaxy: " + myLobbyString);
		base.StartCoroutine(this.JoinLobbyAtStartGalaxy2(myLobbyString));
	}

	private IEnumerator JoinLobbyAtStartGalaxy2(string myLobbyString)
	{
		while (!this.menuGUI.onMenu)
		{
			yield return null;
		}
		Debug.Log("JoinLobbyAtStartGalaxy2: " + myLobbyString);
		ulong num = ulong.Parse(myLobbyString);
		this.inviteLobbyGalaxy = num;
		int num2;
		for (int i = 0; i < 2; i = num2 + 1)
		{
			yield return null;
			num2 = i;
		}
		if (this.usingGog)
		{
			int i = 0;
			while (!this.steamGog.Initialized() && i < 50)
			{
				num2 = i;
				i = num2 + 1;
				yield return new WaitForSeconds(0.1f);
			}
		}
		this.gettingInvitedToGame = true;
		this.sessionDataBig.inviteLobby = this.inviteLobbyGalaxy;
		this.loadLevel.QuitToMainMenu("InvitedToMatchGalaxy");
		this.gettingInvitedToGame = false;
		yield break;
	}

	public T Choose<T>(T a, T b, params T[] p)
	{
		int num = Random.Range(0, p.Length + 2);
		if (num == 0)
		{
			return a;
		}
		if (num == 1)
		{
			return b;
		}
		return p[num - 2];
	}

	public bool percentChance(int myChance)
	{
		return Random.Range(0, 100) < myChance;
	}

	public float FindZPosition(float yPosition)
	{
		return yPosition / 10000f;
	}

	public int FindScenarioDifficulty(PlayfieldObject myObject)
	{
		string scenarioChoice = myObject.scenarioChoice;
		if (scenarioChoice == "ScenarioDifficulty1")
		{
			return 1;
		}
		if (scenarioChoice == "ScenarioDifficulty2")
		{
			return 2;
		}
		if (scenarioChoice == "ScenarioDifficulty3")
		{
			return 3;
		}
		if (scenarioChoice == "ScenarioDifficulty4")
		{
			return 4;
		}
		if (scenarioChoice == "ScenarioDifficulty5")
		{
			return 5;
		}
		if (scenarioChoice == "ScenarioDifficulty6")
		{
			return 5;
		}
		if (this.debugMode)
		{
			if (this.levelTheme == 0)
			{
				return 1;
			}
			if (this.levelTheme == 1)
			{
				return 2;
			}
			if (this.levelTheme == 2)
			{
				return 3;
			}
			if (this.levelTheme == 3)
			{
				return 4;
			}
			if (this.levelTheme == 4)
			{
				return 5;
			}
			if (this.levelTheme == 5)
			{
				return 5;
			}
			return 1;
		}
		else
		{
			int num = this.sessionDataBig.curLevelEndless;
			bool flag = false;
			if (this.customLevel && this.loadLevel.customLevel.levelDifficulty != 0)
			{
				num = this.loadLevel.customLevel.levelDifficulty;
				flag = true;
			}
			if (this.challenges.Contains("QuickGame") || flag)
			{
				if (num <= 2)
				{
					return 1;
				}
				if (num >= 3 && num <= 4)
				{
					return 2;
				}
				if (num >= 5 && num <= 6)
				{
					return 3;
				}
				if (num >= 7 && num <= 8)
				{
					return 4;
				}
				if (num >= 9)
				{
					return 5;
				}
				return 1;
			}
			else
			{
				if (num <= 3)
				{
					return 1;
				}
				if (num >= 4 && num <= 6)
				{
					return 2;
				}
				if (num >= 7 && num <= 9)
				{
					return 3;
				}
				if (num >= 10 && num <= 12)
				{
					return 4;
				}
				if (num >= 13)
				{
					return 5;
				}
				return 1;
			}
		}
	}

	public void findFloorName()
	{
		if (this.levelType == "Tutorial")
		{
			this.floorName = this.nameDB.GetName("Tutorial", "Interface");
		}
		if (this.levelType == "HomeBase")
		{
			this.floorNameNum = "0";
			this.floorName = this.nameDB.GetName("HomeBase", "Interface");
			return;
		}
		bool flag = this.sessionDataBig.challenges.Contains("QuickGame");
		switch (this.sessionDataBig.curLevel)
		{
		case 1:
			if (flag)
			{
				this.floorNameNum = "1-1";
				this.floorName = this.nameDB.GetName("Floor1Name", "Interface") + " 1";
			}
			else
			{
				this.floorNameNum = "1-1";
				this.floorName = this.nameDB.GetName("Floor1Name", "Interface") + " 1";
			}
			break;
		case 2:
			if (this.oneTimeVersion)
			{
				this.floorNameNum = "3-1";
				this.floorName = this.nameDB.GetName("Floor3Name", "Interface") + " 1";
			}
			else if (flag)
			{
				this.floorNameNum = "1-2";
				this.floorName = this.nameDB.GetName("Floor1Name", "Interface") + " 2";
			}
			else
			{
				this.floorNameNum = "1-2";
				this.floorName = this.nameDB.GetName("Floor1Name", "Interface") + " 2";
			}
			break;
		case 3:
			if (this.oneTimeVersion)
			{
				this.floorNameNum = "4-1";
				this.floorName = this.nameDB.GetName("Floor4Name", "Interface") + " 1";
			}
			else if (flag)
			{
				this.floorNameNum = "2-1";
				this.floorName = this.nameDB.GetName("Floor2Name", "Interface") + " 1";
			}
			else
			{
				this.floorNameNum = "1-3";
				this.floorName = this.nameDB.GetName("Floor1Name", "Interface") + " 3";
			}
			break;
		case 4:
			if (flag)
			{
				this.floorNameNum = "2-2";
				this.floorName = this.nameDB.GetName("Floor2Name", "Interface") + " 2";
			}
			else
			{
				this.floorNameNum = "2-1";
				this.floorName = this.nameDB.GetName("Floor2Name", "Interface") + " 1";
			}
			break;
		case 5:
			if (flag)
			{
				this.floorNameNum = "3-1";
				this.floorName = this.nameDB.GetName("Floor3Name", "Interface") + " 1";
			}
			else
			{
				this.floorNameNum = "2-2";
				this.floorName = this.nameDB.GetName("Floor2Name", "Interface") + " 2";
			}
			break;
		case 6:
			if (flag)
			{
				this.floorNameNum = "3-2";
				this.floorName = this.nameDB.GetName("Floor3Name", "Interface") + " 2";
			}
			else
			{
				this.floorNameNum = "2-3";
				this.floorName = this.nameDB.GetName("Floor2Name", "Interface") + " 3";
			}
			break;
		case 7:
			if (flag)
			{
				this.floorNameNum = "4-1";
				this.floorName = this.nameDB.GetName("Floor4Name", "Interface") + " 1";
			}
			else
			{
				this.floorNameNum = "3-1";
				this.floorName = this.nameDB.GetName("Floor3Name", "Interface") + " 1";
			}
			break;
		case 8:
			if (flag)
			{
				this.floorNameNum = "4-2";
				this.floorName = this.nameDB.GetName("Floor4Name", "Interface") + " 2";
			}
			else
			{
				this.floorNameNum = "3-2";
				this.floorName = this.nameDB.GetName("Floor3Name", "Interface") + " 2";
			}
			break;
		case 9:
			if (flag)
			{
				this.floorNameNum = "5-1";
				this.floorName = this.nameDB.GetName("Floor5Name", "Interface") + " 1";
			}
			else
			{
				this.floorNameNum = "3-3";
				this.floorName = this.nameDB.GetName("Floor3Name", "Interface") + " 3";
			}
			break;
		case 10:
			if (flag)
			{
				this.floorNameNum = "5-2";
				this.floorName = this.nameDB.GetName("Floor5Name", "Interface") + " 2";
			}
			else
			{
				this.floorNameNum = "4-1";
				this.floorName = this.nameDB.GetName("Floor4Name", "Interface") + " 1";
			}
			break;
		case 11:
			if (flag)
			{
				this.floorNameNum = "6";
				this.floorName = this.nameDB.GetName("Floor6Name", "Interface");
			}
			else
			{
				this.floorNameNum = "4-2";
				this.floorName = this.nameDB.GetName("Floor4Name", "Interface") + " 2";
			}
			break;
		case 12:
			this.floorNameNum = "4-3";
			this.floorName = this.nameDB.GetName("Floor4Name", "Interface") + " 3";
			break;
		case 13:
			this.floorNameNum = "5-1";
			this.floorName = this.nameDB.GetName("Floor5Name", "Interface") + " 1";
			break;
		case 14:
			this.floorNameNum = "5-2";
			this.floorName = this.nameDB.GetName("Floor5Name", "Interface") + " 2";
			break;
		case 15:
			this.floorNameNum = "5-3";
			this.floorName = this.nameDB.GetName("Floor5Name", "Interface") + " 3";
			break;
		case 16:
			this.floorNameNum = "6";
			this.floorName = this.nameDB.GetName("Floor6Name", "Interface");
			break;
		}
		if (this.customCampaign || this.customLevel)
		{
			this.floorNameNum = this.sessionDataBig.curLevelEndless.ToString();
		}
		if (!this.sessionDataBig.challenges.Contains("NoSlums") && !this.sessionDataBig.challenges.Contains("NoIndustrial") && !this.sessionDataBig.challenges.Contains("NoPark") && !this.sessionDataBig.challenges.Contains("NoDowntown") && !this.sessionDataBig.challenges.Contains("NoUptown") && !this.sessionDataBig.challenges.Contains("RandomLevelThemes") && !this.customCampaign && !this.customLevel)
		{
			if (this.debugMode || this.sessionDataBig.challenges.Contains("Endless"))
			{
				this.floorName = this.floorName + " (" + this.sessionDataBig.curLevelEndless.ToString() + ")";
			}
			return;
		}
		bool flag2 = this.customLevel;
		if (this.loadLevel.customLevel == null)
		{
			this.floorName = this.floorName + " (" + this.sessionDataBig.curLevelEndless.ToString() + ")";
			return;
		}
		if (this.loadLevel.customLevel.levelTitle != "")
		{
			this.floorName = this.loadLevel.customLevel.levelTitle;
			return;
		}
		this.floorName = this.nameDB.GetName("Floor", "Interface") + " " + this.floorNameNum;
	}

	public void OwnCheckPosition(Agent otherAgent, Vector2 myPosition, int strikes)
	{
		if (!this.serverPlayer)
		{
			otherAgent.objectMult.OwnCheckPosition(myPosition, strikes);
			return;
		}
		if (otherAgent != null && !otherAgent.inventory.HasItem("PropertyDeed"))
		{
			TileData tileData = this.tileInfo.GetTileData(myPosition);
			int owner = tileData.owner;
			int chunkID = tileData.chunkID;
			for (int i = 0; i < this.agentList.Count; i++)
			{
				if (this.agentList[i].agentID != otherAgent.agentID && !this.agentList[i].dead && this.agentList[i].isPlayer == 0)
				{
					this.agentList[i].relationships.OwnCheckPosition(otherAgent, myPosition, owner, chunkID, strikes);
				}
			}
		}
	}

	public void OwnCheck(Agent otherAgent, GameObject affectedGameObject, string ownCheckType, int strikes)
	{
		this.OwnCheck(otherAgent, affectedGameObject, ownCheckType, strikes, null);
	}

	public void OwnCheck(Agent otherAgent, GameObject affectedGameObject, string ownCheckType, int strikes, Fire fire)
	{
		if (!this.serverPlayer)
		{
			otherAgent.objectMult.OwnCheck(affectedGameObject, ownCheckType, strikes, fire);
			return;
		}
		string tag = affectedGameObject.tag;
		int num = 0;
		if (!(tag == "ObjectReal"))
		{
			if (!(tag == "ObjectRealSprite"))
			{
				if (!(tag == "Item"))
				{
					if (!(tag == "Wall"))
					{
						if (!(tag == "Agent"))
						{
							if (tag == "AgentSprite")
							{
								num = 6;
							}
						}
						else
						{
							num = 5;
						}
					}
					else
					{
						num = 4;
					}
				}
				else
				{
					num = 3;
				}
			}
			else
			{
				num = 2;
			}
		}
		else
		{
			num = 1;
		}
		bool flag = affectedGameObject.name.Contains("ExtraSprite");
		if (!otherAgent.inventory.hasPropertyDeed)
		{
			for (int i = 0; i < this.activeBrainAgentList.Count; i++)
			{
				Agent agent = this.activeBrainAgentList[i];
				if (agent.agentID != otherAgent.agentID && !agent.dead && agent.isPlayer == 0)
				{
					agent.relationships.OwnCheck(otherAgent, affectedGameObject, num, ownCheckType, flag, strikes, fire);
				}
			}
		}
	}

	public void EnforcerAlert(Agent criminal, float noiseDist, Vector2 noisePos, int numStrikes)
	{
		for (int i = 0; i < this.activeBrainAgentList.Count; i++)
		{
			Agent agent = this.activeBrainAgentList[i];
			if (agent.enforcer && agent.brain.active && !agent.dead && agent.agentID != criminal.agentID)
			{
				agent.relationships.EnforcerAlert(criminal, noiseDist, noisePos, numStrikes, null);
			}
		}
	}

	public void EnforcerAlertAttack(Agent criminal, Agent victim, float noiseDist)
	{
		this.EnforcerAlertAttack(criminal, victim, noiseDist, Vector2.zero);
	}

	public void EnforcerAlertAttack(Agent criminal, Agent victim, float noiseDist, Vector2 noisePos)
	{
		if (victim.dead && !victim.justDied2 && !criminal.hasBitingAgent)
		{
			return;
		}
		if (victim.zombified || victim.noEnforcerAlert)
		{
			return;
		}
		if ((criminal.UID == victim.challengedToFightAgentID && victim.challengedToFight == 2) || (victim.UID == criminal.challengedToFightAgentID && criminal.challengedToFight == 2))
		{
			return;
		}
		if (criminal.isPlayer <= 0 || victim.isPlayer <= 0)
		{
			for (int i = 0; i < this.activeBrainAgentList.Count; i++)
			{
				Agent agent = this.activeBrainAgentList[i];
				if (agent.enforcer && agent.brain.active && !agent.dead && agent != criminal && agent != victim)
				{
					agent.relationships.EnforcerAlert(criminal, noiseDist, noisePos, 0, victim);
				}
			}
		}
	}

	public bool SpecialDate(string dateType)
	{
		DateTime dateTime = DateTime.UtcNow.ToUniversalTime();
		return dateType == "HalloweenWeek" && dateTime.Month == 10 && dateTime.Day >= 23;
	}

	public void ChangeStockPrice(string changeType)
	{
		if (changeType == "Positive")
		{
			this.sessionData.currentStockPrice += 0.15f;
			return;
		}
		if (changeType == "Negative")
		{
			this.sessionData.currentStockPrice -= 0.05f;
			return;
		}
		if (changeType == "Negative2")
		{
			this.sessionData.currentStockPrice -= 0.15f;
			return;
		}
		if (!(changeType == "Random"))
		{
			return;
		}
		this.sessionData.currentStockPrice += this.Choose<float>(0.05f, 0.1f, new float[] { 0.1f, 0.15f });
	}

	public void SetMainStockPrice()
	{
		this.sessionData.stockPrice = (float)Math.Round((double)this.sessionData.currentStockPrice, 1);
	}

	public int FindStockMoney(int myMoney)
	{
		return (int)(this.sessionData.stockPrice * 100f / 100f * (float)myMoney);
	}

	public IEnumerator FireAgentCollisionTimer(Agent myAgent)
	{
		yield return new WaitForSeconds(0.05f);
		Fire.AgentCollisions.Remove(myAgent);
		yield break;
	}

	public IEnumerator RecentlyHitAgent(Agent myAgent, float timeAmount)
	{
		this.recentlyHitAgents.Add(myAgent);
		yield return new WaitForSeconds(timeAmount);
		this.recentlyHitAgents.Remove(myAgent);
		yield break;
	}

	public void ScreenShake(float time, float offset, Vector2 myPos, Agent myAgent)
	{
		if (this.splitScreen)
		{
			if (myAgent != null)
			{
				if (myAgent == this.playerAgent)
				{
					this.cameraScriptS1.StartScreenShake(time, offset);
					return;
				}
				if (myAgent == this.playerAgent2)
				{
					this.cameraScriptS2.StartScreenShake(time, offset);
					return;
				}
				if (myAgent == this.playerAgent3)
				{
					this.cameraScriptS3.StartScreenShake(time, offset);
					return;
				}
				if (myAgent == this.playerAgent4)
				{
					this.cameraScriptS4.StartScreenShake(time, offset);
					return;
				}
			}
			else if (myPos != Vector2.zero)
			{
				if (Vector2.Distance(this.playerAgent.tr.position, myPos) < 13.44f)
				{
					this.cameraScriptS1.StartScreenShake(time, offset);
				}
				if (Vector2.Distance(this.playerAgent2.tr.position, myPos) < 13.44f)
				{
					this.cameraScriptS2.StartScreenShake(time, offset);
				}
				if (this.fourPlayerMode)
				{
					if (Vector2.Distance(this.playerAgent3.tr.position, myPos) < 13.44f)
					{
						this.cameraScriptS3.StartScreenShake(time, offset);
					}
					if (!this.sessionDataBig.threePlayer && Vector2.Distance(this.playerAgent4.tr.position, myPos) < 13.44f)
					{
						this.cameraScriptS4.StartScreenShake(time, offset);
						return;
					}
				}
			}
		}
		else if (myPos == Vector2.zero || Vector2.Distance(this.playerAgent.tr.position, myPos) < 13.44f)
		{
			this.cameraScript.StartScreenShake(time, offset);
		}
	}

	public void ScreenBump(float bumpTimeTotal, int bumpOffset, Agent myAgent)
	{
		if (this.splitScreen)
		{
			if (myAgent == this.playerAgent)
			{
				this.cameraScriptS1.StartScreenBump(bumpTimeTotal, bumpOffset, myAgent);
				return;
			}
			if (myAgent == this.playerAgent2)
			{
				this.cameraScriptS2.StartScreenBump(bumpTimeTotal, bumpOffset, myAgent);
				return;
			}
			if (myAgent == this.playerAgent3)
			{
				this.cameraScriptS3.StartScreenBump(bumpTimeTotal, bumpOffset, myAgent);
				return;
			}
			if (myAgent == this.playerAgent4)
			{
				this.cameraScriptS4.StartScreenBump(bumpTimeTotal, bumpOffset, myAgent);
				return;
			}
		}
		else
		{
			this.cameraScript.StartScreenBump(bumpTimeTotal, bumpOffset, myAgent);
		}
	}

	public void CameraSwitch()
	{
		try
		{
			base.StopCoroutine(this.cameraSwitchCoroutine);
		}
		catch
		{
		}
		this.cameraSwitchCoroutine = base.StartCoroutine(this.CameraSwitch2());
	}

	private IEnumerator CameraSwitch2()
	{
		this.noCameraSwitch = true;
		yield return new WaitForSeconds(4f);
		this.noCameraSwitch = false;
		yield break;
	}

	public void SetTimeScale()
	{
		if (!this.screenshotMode)
		{
			if (this.justEndedFreezeFrame)
			{
				this.justEndedFreezeFrame = false;
			}
			if (this.mainTimeScale != 0f && this.secondaryTimeScale != -1f)
			{
				Time.timeScale = this.secondaryTimeScale;
			}
			else
			{
				Time.timeScale = this.mainTimeScale;
			}
			if (Time.timeScale != this.prevTimeScale)
			{
				foreach (SoundHelper soundHelper in this.soundHelperList)
				{
					if (Time.timeScale > 0f && !soundHelper.noSlowdown && !soundHelper.twoDSound)
					{
						float num = Mathf.Clamp(Time.timeScale, 0f, 1f);
						if (Time.timeScale >= 0.8f)
						{
							num = 1f;
						}
						soundHelper.audioSource.pitch = soundHelper.originalPitch * num;
					}
				}
				if (Time.timeScale >= 1f)
				{
					Time.fixedDeltaTime = 0.01666667f;
				}
				else if (Time.timeScale > 0f)
				{
					Time.fixedDeltaTime = 0.01f;
				}
			}
			if (this.freezeFrame != -1f && !this.freezeFramesDisabled)
			{
				if (!this.freezeFramesDisabled)
				{
					Time.timeScale = 0f;
				}
				this.freezeFrame -= Time.unscaledDeltaTime * 60f;
				if (this.freezeFrame < -1f)
				{
					this.freezeFrame = -1f;
					this.justEndedFreezeFrame = true;
				}
			}
			else if (Time.timeScale == 0f)
			{
				this.playerControl.StopVibration();
			}
			if (this.freezeFramesDisabled)
			{
				this.freezeFrame = -1f;
			}
			this.prevTimeScale = Time.timeScale;
		}
	}

	public void SetTimeScaleZero()
	{
		this.mainTimeScale = 0f;
	}

	public void FreezeFrames(int numFrames)
	{
		this.freezeFrame = (float)numFrames;
		this.audioHandler.AccountForFreezeFrames(numFrames);
	}

	public IEnumerator SetSecondaryTimeScale(float amount, float myTime)
	{
		if (!this.mainGUI.openedCharacterSelect)
		{
			if (this.secondaryTimeScale == -1f)
			{
				this.secondaryTimeScale = amount;
				yield return new WaitForSeconds(myTime);
				this.secondaryTimeScale = -1f;
			}
			else
			{
				yield return null;
			}
		}
		yield break;
	}

	public GameObject GetObjectFromNetID(uint netID)
	{
		if (netID == 0U)
		{
			Debug.LogError("GetObjectFromNetID ZERO");
		}
		NetworkIdentity networkIdentity = null;
		if (this.serverPlayer)
		{
			try
			{
				networkIdentity = NetworkServer.spawned[netID];
				goto IL_003A;
			}
			catch
			{
				goto IL_003A;
			}
		}
		try
		{
			networkIdentity = NetworkClient.spawned[netID];
		}
		catch
		{
		}
		IL_003A:
		if (networkIdentity != null)
		{
			return networkIdentity.gameObject;
		}
		return null;
	}

	public void SetCursorVisible(bool isVisible)
	{
		if (!this.consoleVersion)
		{
			Cursor.visible = isVisible;
		}
	}

	public void SetCursorLocked(bool isLocked)
	{
		if (!this.consoleVersion)
		{
			if (isLocked && !this.debugControls)
			{
				Cursor.lockState = CursorLockMode.Confined;
				return;
			}
			Cursor.lockState = CursorLockMode.None;
		}
	}

	private void SetD()
	{
		if (!this.consoleVersion)
		{
			this.didSetD = true;
			Debug.Log("DidSetD");
		}
	}

	public void SetDTest()
	{
		if (!this.consoleVersion)
		{
			this.networkManagerUWP.SetDRunningTest();
		}
	}

	public void InitializeXbox()
	{
	}

	public static void InitializePS4()
	{
	}

	private void LateUpdate()
	{
		this.SetTimeScale();
	}

	private void Update()
	{
		if (this.loadComplete)
		{
			this.timeSinceLoad += Time.deltaTime;
		}
	}
}
