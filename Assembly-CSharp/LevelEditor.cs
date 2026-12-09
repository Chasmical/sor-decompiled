using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using Steamworks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelEditor : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	private GameController gc;

	public GameObject levelEditorTileMaps;

	public GameObject levelEditorTileMapsPrefab;

	public GameObject levelEditorTile;

	public GameObject levelEditorTileAgentObject;

	public GameObject levelEditorTileFloorBottom;

	public GameObject levelEditorTileFull;

	public GameObject levelEditorTileSimple;

	public tk2dSpriteCollectionData objectSprites;

	public tk2dSpriteCollectionData itemSprites;

	public tk2dSpriteCollectionData floorSprites;

	public tk2dSpriteCollectionData wallSprites;

	public tk2dSpriteCollectionData agentSprites;

	public tk2dSpriteCollectionData interfaceSprites;

	public tk2dTileMap tilemapBackground;

	public tk2dTileMap tilemapFloor;

	public tk2dTileMap tilemapFloor2;

	public tk2dTileMap tilemapFloor3;

	public tk2dTileMap tilemapWall;

	public tk2dTileMap tilemapPatrolPoint;

	public tk2dTileMap tilemapItem;

	public tk2dTileMap tilemapLight;

	public tk2dTileMap tilemapObject;

	public tk2dTileMap tilemapAgent;

	public tk2dTileMap tilemapDivider;

	public tk2dTileMap tilemapSelectionBox;

	public GameObject tilemapBackgroundRenderData;

	public GameObject tilemapFloorRenderData;

	public GameObject tilemapFloor2RenderData;

	public GameObject tilemapFloor3RenderData;

	public GameObject tilemapWallRenderData;

	public GameObject tilemapPatrolPointRenderData;

	public GameObject tilemapItemRenderData;

	public GameObject tilemapLightRenderData;

	public GameObject tilemapObjectRenderData;

	public GameObject tilemapAgentRenderData;

	public GameObject tilemapDividerRenderData;

	public GameObject tilemapSelectionBoxRenderData;

	public List<LevelEditorTile> levelEditorTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> selectedTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> wallTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> floorTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> floorTiles2 = new List<LevelEditorTile>();

	public List<LevelEditorTile> floorTiles3 = new List<LevelEditorTile>();

	public List<LevelEditorTile> objectTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> agentTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> lightTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> patrolPointTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> itemTiles = new List<LevelEditorTile>();

	public List<LevelEditorTile> chunkTiles = new List<LevelEditorTile>();

	public List<ChunkData> chunkDataLevelList = new List<ChunkData>();

	public List<ChunkData> curChunkPackList = new List<ChunkData>();

	public List<string> curLevelFeatures = new List<string>();

	public List<string> curLevelMutators = new List<string>();

	public string curLevelDisaster;

	public string curLevelMusic;

	public string tempLevelMusic;

	public int curLevelDifficulty;

	public bool curRandomizeLevelContent;

	public bool curRandomizeQuests;

	public bool curAllowTeleport;

	public int curLevelTheme;

	public List<string> curLevelNameList = new List<string>();

	public List<LevelData> curLevelList = new List<LevelData>();

	public List<ChunkPackData> curChunkPackToCampaignList = new List<ChunkPackData>();

	public List<string> curCampaignMutatorList = new List<string>();

	public string curCampaignCharacter;

	public string curCampaignCharacter2;

	public string curCampaignCharacter3;

	public string curCampaignCharacter4;

	public List<SaveCharacterData> customCharacterList = new List<SaveCharacterData>();

	public SaveCharacterData curCustomCharacterData;

	public SaveCharacterData curCustomCharacterData2;

	public SaveCharacterData curCustomCharacterData3;

	public SaveCharacterData curCustomCharacterData4;

	public PublishedFileId_t curPublishedFileID;

	public string curPublishedFileName;

	public int curStackNum;

	public int curVersionNum;

	public bool curUseOnlyChunkPacks;

	public string testingCharacter;

	public SaveCharacterData testingCustomCharacterData;

	public string chunkName;

	public string levelTitle;

	public int chunkShape;

	public string chunkDescription;

	public int chunkShapelevelMode;

	public ChunkData loadedChunkData;

	public int chunkIDCount;

	public bool holdingLeftMouse;

	public bool holdingRightMouse;

	public bool usingSquare;

	public bool deselecting;

	public bool clickedOverInterface;

	public string mode;

	public string currentInterface;

	public string currentLayer;

	public bool showingOneLayer;

	public bool loadingPrefab;

	public string scrollingMenuType;

	public bool levelMode;

	public bool campaignMode;

	public bool chunkPacksMode;

	private GameObject fileButtons;

	private GameObject playSettingsButtons;

	private GameObject modeButtons;

	private GameObject objectTypeButtons;

	private GameObject wallsButton;

	private GameObject floorsButton;

	private GameObject floors2Button;

	private GameObject floors3Button;

	private GameObject objectsButton;

	private GameObject agentsButton;

	private GameObject lightsButton;

	private GameObject patrolPointsButton;

	private GameObject itemsButton;

	private GameObject chunksButton;

	private GameObject levelsButton;

	private GameObject campaignsButton;

	private GameObject chunkPacksButton;

	private GameObject campaignBackground;

	private GameObject chunkPackBackground;

	private GameObject levelEditorInterfaces;

	private GameObject wallInterface;

	private GameObject floorInterface;

	private GameObject objectInterface;

	private GameObject agentInterface;

	private GameObject lightInterface;

	private GameObject patrolPointInterface;

	private GameObject itemInterface;

	private GameObject chunkInterface;

	private GameObject chunkEditingButtons;

	private GameObject levelEditingButtons;

	private GameObject campaignEditingButtons;

	private GameObject chunkPackEditingButtons;

	private GameObject chunkSelectionBox;

	private GameObject chunkSelectionBox2;

	public GameObject questSelectionBox;

	private List<GameObject> questSelectionBoxes;

	private RectTransform squareSelect;

	private RectTransform squareSelect2;

	private GameObject initialSelection;

	private InputField chunkShapeField;

	private InputField chunkDescriptionField;

	private InputField chunkSpecialTypeField;

	private InputField chunkNameField;

	private InputField levelTitleField;

	private GameObject notification;

	private Text notificationText;

	private GameObject longDescription;

	private Text longDescriptionText;

	public string curLongDescriptionText;

	private GameObject helpScreen;

	private Text helpScreenText;

	private GameObject helpButtonChunk;

	private GameObject yesNoSelection;

	private GameObject extraBackground;

	private string yesNoType;

	private string yesNoInfo;

	private ButtonHelper yesNoButtonHelper;

	private bool recentYesNoChoice;

	private GameObject workshopSubmission;

	private GameObject workshopSubmissionOverlay;

	public GameObject loadMenu;

	public Scrollbar scrollBarLoad;

	public Scrollbar scrollBarHelp;

	public List<ButtonData> buttonsDataLoad = new List<ButtonData>();

	public GameObject contentLoad;

	public ScrollerController scrollerControllerLoad;

	public Text detailsTextTitleLoad;

	public Text detailsTextDescriptionLoad;

	public Image detailsTextImageLoad;

	public Image detailsTextImageColor;

	public GameObject chunkPreviewImage;

	public GameObject chunkPreviewImageEditor;

	public GameObject loadMenuCancelButton;

	public GameObject loadMenuExtraButton;

	public Text loadInstructions;

	public GameObject loadingBlocker;

	private Text modeText;

	private GameObject drawSelectButton;

	private Text interfaceTypeText;

	private Text lightingButtonText;

	private Text staticChunkDifficultyText;

	private Button lightingButton;

	private Button levelThemeChunkButton;

	private Button staticChunkDifficultyButton;

	private Button helpScreenButtonPlay;

	private GameObject loadPrefabButton;

	private GameObject loadDownloadsButton;

	private GameObject playButton;

	private GameObject playSettingsButton;

	public List<float> loadScrollbarPosAll;

	public List<InputField> inputFieldList = new List<InputField>();

	private InputField tileNameWall;

	private InputField spawnChanceWall;

	private InputField ownedByIDWall;

	private InputField extraVarWall;

	private InputField multipleInChunkWall;

	private InputField tileNameFloor;

	private InputField spawnChanceFloor;

	private InputField ownedByIDFloor;

	private InputField extraVarFloor;

	private InputField multipleInChunkFloor;

	private InputField prisonFloor;

	private InputField layerFloor;

	private InputField directionFloor;

	private InputField tileNameObject;

	private InputField spawnChanceObject;

	private InputField importantObject;

	private InputField ownedByIDObject;

	private InputField extraVarObject;

	private InputField extraVarStringObject;

	private InputField extraVarString2Object;

	private InputField extraVarString3Object;

	private InputField directionObject;

	private InputField oneOfEachSceneObject;

	private InputField tileNameAgent;

	private InputField spawnChanceAgent;

	private InputField spawnChance2Agent;

	private InputField spawnChance3Agent;

	private InputField importantAgent;

	private InputField ownerIDAgent;

	private InputField extraVarAgent;

	private InputField extraVarStringAgent;

	private InputField extraVarString2Agent;

	private InputField extraVarString3Agent;

	private InputField extraVarString4Agent;

	private InputField defaultGoalAgent;

	private InputField protectsPropertyAgent;

	private InputField patrolNumAgent;

	private InputField directionAgent;

	private InputField scenarioChunkAgent;

	private InputField scenarioChoiceAgent;

	private InputField tileNameLight;

	private InputField spawnChanceLight;

	private InputField lightSizeLight;

	private InputField lightSizeMedXLight;

	private InputField lightSizeMedYLight;

	private InputField onlyFullLight;

	private InputField onlyMedLight;

	private InputField tileNamePatrolPoint;

	private InputField spawnChancePatrolPoint;

	private InputField patrolNumPatrolPoint;

	private InputField pointNumPatrolPoint;

	private InputField tileNameItem;

	private InputField spawnChanceItem;

	private InputField ownedByIDItem;

	private InputField objectCountItem;

	private InputField tileNameChunk;

	private InputField tileNameChunkSelect;

	private InputField rotationChunk;

	private InputField directionXChunk;

	private InputField directionYChunk;

	private InputField specificQuestChunk;

	private Text chunkShapeText;

	public ChunkLoadBasic chunkLoadBasic;

	public bool overInterface;

	private LevelEditorMenus levelEditorMenus;

	private bool placingStartTiles;

	private bool autoToggling;

	private float numButtonsLoad;

	private string workshopTitle;

	private string workshopDescription;

	private bool submittingWorkshopContent;

	private string curNotificationType;

	private Vector3 squareSelectStart;

	private Vector3 squareSelectEnd;

	public int previousMouseTileX;

	public int previousMouseTileY;

	public float previousMousePosX;

	public float previousMousePosY;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.levelEditorMenus = base.GetComponent<LevelEditorMenus>();
	}

	private void Start()
	{
		if (this.gc.levelEditing)
		{
			if (GameObject.Find("LevelEditorTileMaps"))
			{
				this.levelEditorTileMaps = GameObject.Find("LevelEditorTileMaps");
			}
			else
			{
				this.levelEditorTileMaps = global::UnityEngine.Object.Instantiate<GameObject>(this.levelEditorTileMapsPrefab);
			}
			this.levelEditorTileMaps.gameObject.SetActive(true);
			this.curCustomCharacterData = null;
			this.curCustomCharacterData2 = null;
			this.curCustomCharacterData3 = null;
			this.curCustomCharacterData4 = null;
			this.curPublishedFileID = PublishedFileId_t.Invalid;
			this.curPublishedFileName = string.Empty;
			this.testingCustomCharacterData = null;
			this.loadingBlocker = base.transform.Find("LoadingBlocker").gameObject;
			this.loadingBlocker.SetActive(true);
			this.tilemapBackground = this.levelEditorTileMaps.transform.Find("LevelEditorBackgroundTiles").GetComponent<tk2dTileMap>();
			this.tilemapFloor = this.levelEditorTileMaps.transform.Find("LevelEditorFloorTiles").GetComponent<tk2dTileMap>();
			this.tilemapFloor2 = this.levelEditorTileMaps.transform.Find("LevelEditorFloor2Tiles").GetComponent<tk2dTileMap>();
			this.tilemapFloor3 = this.levelEditorTileMaps.transform.Find("LevelEditorFloor3Tiles").GetComponent<tk2dTileMap>();
			this.tilemapWall = this.levelEditorTileMaps.transform.Find("LevelEditorWallTiles").GetComponent<tk2dTileMap>();
			this.tilemapPatrolPoint = this.levelEditorTileMaps.transform.Find("LevelEditorPatrolPointTiles").GetComponent<tk2dTileMap>();
			this.tilemapItem = this.levelEditorTileMaps.transform.Find("LevelEditorItemTiles").GetComponent<tk2dTileMap>();
			this.tilemapLight = this.levelEditorTileMaps.transform.Find("LevelEditorLightTiles").GetComponent<tk2dTileMap>();
			this.tilemapObject = this.levelEditorTileMaps.transform.Find("LevelEditorObjectTiles").GetComponent<tk2dTileMap>();
			this.tilemapAgent = this.levelEditorTileMaps.transform.Find("LevelEditorAgentTiles").GetComponent<tk2dTileMap>();
			this.tilemapDivider = this.levelEditorTileMaps.transform.Find("LevelEditorDividerTiles").GetComponent<tk2dTileMap>();
			this.tilemapSelectionBox = this.levelEditorTileMaps.transform.Find("LevelEditorSelectionBoxTiles").GetComponent<tk2dTileMap>();
			this.tilemapBackgroundRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorBackgroundTiles Render Data").gameObject;
			this.tilemapFloorRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorFloorTiles Render Data").gameObject;
			this.tilemapFloor2RenderData = this.levelEditorTileMaps.transform.Find("LevelEditorFloor2Tiles Render Data").gameObject;
			this.tilemapFloor3RenderData = this.levelEditorTileMaps.transform.Find("LevelEditorFloor3Tiles Render Data").gameObject;
			this.tilemapWallRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorWallTiles Render Data").gameObject;
			this.tilemapPatrolPointRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorPatrolPointTiles Render Data").gameObject;
			this.tilemapItemRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorItemTiles Render Data").gameObject;
			this.tilemapLightRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorLightTiles Render Data").gameObject;
			this.tilemapObjectRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorObjectTiles Render Data").gameObject;
			this.tilemapAgentRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorAgentTiles Render Data").gameObject;
			this.tilemapDividerRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorDividerTiles Render Data").gameObject;
			this.tilemapSelectionBoxRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorSelectionBoxTiles Render Data").gameObject;
			this.fileButtons = base.transform.Find("OtherText").transform.Find("FileButtons").gameObject;
			this.playSettingsButtons = base.transform.Find("OtherText").transform.Find("PlaySettingsButtons").gameObject;
			this.modeButtons = base.transform.Find("ObjectTypeButtons").transform.Find("ModeButtons").gameObject;
			this.objectTypeButtons = base.transform.Find("ObjectTypeButtons").gameObject;
			this.chunkEditingButtons = this.objectTypeButtons.transform.Find("ChunkEditingButtons").gameObject;
			this.levelEditingButtons = this.objectTypeButtons.transform.Find("LevelEditingButtons").gameObject;
			this.campaignEditingButtons = this.objectTypeButtons.transform.Find("CampaignEditingButtons").gameObject;
			this.chunkPackEditingButtons = this.objectTypeButtons.transform.Find("ChunkPackEditingButtons").gameObject;
			this.wallsButton = this.chunkEditingButtons.transform.Find("WallsButton").gameObject;
			this.floorsButton = this.chunkEditingButtons.transform.Find("FloorsButton").gameObject;
			this.floors2Button = this.chunkEditingButtons.transform.Find("Floors2Button").gameObject;
			this.floors3Button = this.chunkEditingButtons.transform.Find("Floors3Button").gameObject;
			this.objectsButton = this.chunkEditingButtons.transform.Find("ObjectsButton").gameObject;
			this.agentsButton = this.chunkEditingButtons.transform.Find("AgentsButton").gameObject;
			this.lightsButton = this.chunkEditingButtons.transform.Find("LightsButton").gameObject;
			this.patrolPointsButton = this.chunkEditingButtons.transform.Find("PatrolPointsButton").gameObject;
			this.itemsButton = this.chunkEditingButtons.transform.Find("ItemsButton").gameObject;
			this.chunksButton = this.objectTypeButtons.transform.Find("ModeButtons").transform.Find("ChunksButton").gameObject;
			this.levelsButton = this.objectTypeButtons.transform.Find("ModeButtons").transform.Find("LevelsButton").gameObject;
			this.campaignsButton = this.objectTypeButtons.transform.Find("ModeButtons").transform.Find("CampaignsButton").gameObject;
			this.chunkPacksButton = this.objectTypeButtons.transform.Find("ModeButtons").transform.Find("ChunkPacksButton").gameObject;
			this.campaignBackground = this.objectTypeButtons.transform.Find("CampaignBackground").gameObject;
			this.chunkPackBackground = this.objectTypeButtons.transform.Find("ChunkPackBackground").gameObject;
			if (this.gc.usingUWP && !this.gc.usingUWPFake)
			{
				this.campaignEditingButtons.transform.Find("CampaignWorkshopSubmit").gameObject.SetActive(false);
				this.chunkPackEditingButtons.transform.Find("ChunkPackWorkshopSubmit").gameObject.SetActive(false);
			}
			this.levelEditorInterfaces = base.transform.Find("LevelEditorInterfaces").gameObject;
			this.wallInterface = this.levelEditorInterfaces.transform.Find("LevelEditorWallInterface").gameObject;
			this.floorInterface = this.levelEditorInterfaces.transform.Find("LevelEditorFloorInterface").gameObject;
			this.objectInterface = this.levelEditorInterfaces.transform.Find("LevelEditorObjectInterface").gameObject;
			this.agentInterface = this.levelEditorInterfaces.transform.Find("LevelEditorAgentInterface").gameObject;
			this.lightInterface = this.levelEditorInterfaces.transform.Find("LevelEditorLightInterface").gameObject;
			this.patrolPointInterface = this.levelEditorInterfaces.transform.Find("LevelEditorPatrolPointInterface").gameObject;
			this.itemInterface = this.levelEditorInterfaces.transform.Find("LevelEditorItemInterface").gameObject;
			this.chunkInterface = this.levelEditorInterfaces.transform.Find("LevelEditorChunkInterface").gameObject;
			this.chunkSelectionBox = base.transform.Find("ChunkSelectionBox").gameObject;
			this.chunkSelectionBox.SetActive(true);
			this.chunkSelectionBox2 = base.transform.Find("ChunkSelectionBox2").gameObject;
			this.chunkSelectionBox2.SetActive(true);
			this.chunkSelectionBox.transform.SetParent(this.gc.worldSpaceGUI.transform);
			this.chunkSelectionBox2.transform.SetParent(this.gc.worldSpaceGUI.transform);
			this.questSelectionBoxes = new List<GameObject>();
			this.squareSelect = GameObject.Find("OverlayGUI").transform.Find("SquareSelect").GetComponent<RectTransform>();
			this.squareSelect2 = GameObject.Find("OverlayGUI").transform.Find("SquareSelect2").GetComponent<RectTransform>();
			this.modeText = base.transform.Find("OtherText").transform.Find("ModeText").GetComponent<Text>();
			this.drawSelectButton = base.transform.Find("OtherText").transform.Find("DrawSelectButton").gameObject;
			this.interfaceTypeText = base.transform.Find("OtherText").transform.Find("InterfaceTypeText").GetComponent<Text>();
			this.interfaceTypeText.text = this.gc.nameDB.GetName("CampaignMode", "Interface");
			this.helpScreenButtonPlay = base.transform.Find("OtherText").transform.Find("PlaySettingsButtons").transform.Find("HelpScreenButtonPlay").GetComponent<Button>();
			this.lightingButton = base.transform.Find("OtherText").transform.Find("PlaySettingsButtons").transform.Find("LightingButton").GetComponent<Button>();
			this.lightingButtonText = base.transform.Find("OtherText").transform.Find("PlaySettingsButtons").transform.Find("LightingButton").transform.Find("Text").GetComponent<Text>();
			this.levelThemeChunkButton = base.transform.Find("OtherText").transform.Find("PlaySettingsButtons").transform.Find("LevelThemeChunkButton").GetComponent<Button>();
			this.loadPrefabButton = base.transform.Find("OtherText").transform.Find("FileButtons").transform.Find("LoadPrefabButton").gameObject;
			this.staticChunkDifficultyButton = base.transform.Find("OtherText").transform.Find("PlaySettingsButtons").transform.Find("StaticChunkDifficultyButton").GetComponent<Button>();
			this.loadDownloadsButton = base.transform.Find("OtherText").transform.Find("FileButtons").transform.Find("LoadDownloadsButton").gameObject;
			if (this.gc.usingUWP || this.gc.usingUWPFake)
			{
				this.loadDownloadsButton.gameObject.SetActive(false);
			}
			this.staticChunkDifficultyText = base.transform.Find("OtherText").transform.Find("PlaySettingsButtons").transform.Find("StaticChunkDifficultyButton").transform.Find("Text").GetComponent<Text>();
			this.playButton = base.transform.Find("OtherText").transform.Find("PlayButton").gameObject;
			this.playSettingsButton = base.transform.Find("OtherText").transform.Find("PlaySettingsButton").gameObject;
			this.helpButtonChunk = base.transform.Find("OtherText").transform.Find("HelpScreenButton").gameObject;
			this.initialSelection = base.transform.Find("InitialSelection").gameObject;
			this.chunkShapeField = this.initialSelection.transform.Find("ChunkShape").GetComponent<InputField>();
			this.chunkDescriptionField = base.transform.Find("OtherText").transform.Find("ChunkDescription").GetComponent<InputField>();
			this.chunkSpecialTypeField = base.transform.Find("OtherText").transform.Find("ChunkSpecialType").GetComponent<InputField>();
			this.chunkNameField = base.transform.Find("OtherText").transform.Find("ChunkName").GetComponent<InputField>();
			this.inputFieldList.Add(this.chunkDescriptionField);
			this.inputFieldList.Add(this.chunkSpecialTypeField);
			this.inputFieldList.Add(this.chunkNameField);
			this.levelTitleField = base.transform.Find("ObjectTypeButtons").transform.Find("LevelEditingButtons").transform.Find("LevelTitle").GetComponent<InputField>();
			this.inputFieldList.Add(this.levelTitleField);
			this.yesNoSelection = base.transform.Find("YesNoLevelEditor").gameObject;
			this.extraBackground = base.transform.Find("ExtraBackground").gameObject;
			this.notification = base.transform.Find("NotificationLevelEditor").gameObject;
			this.notificationText = this.notification.transform.Find("NotificationText").GetComponent<Text>();
			this.helpScreen = base.transform.Find("HelpScreenLevelEditor").gameObject;
			this.helpScreenText = this.helpScreen.transform.Find("ScrollView").transform.Find("HelpScreenText").GetComponent<Text>();
			this.scrollBarHelp = this.helpScreen.transform.Find("Scrollbar").GetComponent<Scrollbar>();
			this.longDescription = base.transform.Find("LongDescriptionLevelEditor").gameObject;
			this.longDescriptionText = this.longDescription.transform.Find("LongDescriptionText").GetComponent<Text>();
			this.workshopSubmission = base.transform.Find("WorkshopSubmission").gameObject;
			this.workshopSubmissionOverlay = base.transform.Find("WorkshopSubmissionOverlay").gameObject;
			this.loadMenu = base.transform.Find("LevelEditorLoadChunk").gameObject;
			this.scrollBarLoad = this.loadMenu.transform.Find("Scrollbar").GetComponent<Scrollbar>();
			this.contentLoad = this.loadMenu.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.scrollerControllerLoad = this.loadMenu.transform.Find("ScrollerController").GetComponent<ScrollerController>();
			this.detailsTextTitleLoad = this.loadMenu.transform.Find("Details").transform.Find("DetailsTitle").GetComponent<Text>();
			this.detailsTextDescriptionLoad = this.loadMenu.transform.Find("Details").transform.Find("DetailsText").GetComponent<Text>();
			this.detailsTextImageLoad = this.loadMenu.transform.Find("Details").transform.Find("DetailsImage").GetComponent<Image>();
			this.detailsTextImageColor = this.loadMenu.transform.Find("Details").transform.Find("ColorImage").GetComponent<Image>();
			this.chunkPreviewImage = this.loadMenu.transform.Find("ChunkPreviewImage").gameObject;
			this.detailsTextTitleLoad.text = string.Empty;
			this.detailsTextDescriptionLoad.text = string.Empty;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(false);
			this.scrollerControllerLoad.menuType = "LevelEditorLoad";
			this.loadMenuCancelButton = this.loadMenu.transform.Find("LoadChunkCancelButton").gameObject;
			this.loadMenuExtraButton = this.loadMenu.transform.Find("LoadChunkExtraButton").gameObject;
			this.loadInstructions = this.loadMenu.transform.Find("LevelEditorLoadInstructions").GetComponent<Text>();
			this.tileNameWall = this.wallInterface.transform.Find("TileNameWall").GetComponent<InputField>();
			this.spawnChanceWall = this.wallInterface.transform.Find("SpawnChanceWall").GetComponent<InputField>();
			this.ownedByIDWall = this.wallInterface.transform.Find("OwnedByIDWall").GetComponent<InputField>();
			this.extraVarWall = this.wallInterface.transform.Find("ExtraVarWall").GetComponent<InputField>();
			this.multipleInChunkWall = this.wallInterface.transform.Find("MultipleInChunkWall").GetComponent<InputField>();
			this.inputFieldList.Add(this.tileNameWall);
			this.inputFieldList.Add(this.spawnChanceWall);
			this.inputFieldList.Add(this.ownedByIDWall);
			this.inputFieldList.Add(this.extraVarWall);
			this.inputFieldList.Add(this.multipleInChunkWall);
			this.tileNameFloor = this.floorInterface.transform.Find("TileNameFloor").GetComponent<InputField>();
			this.spawnChanceFloor = this.floorInterface.transform.Find("SpawnChanceFloor").GetComponent<InputField>();
			this.ownedByIDFloor = this.floorInterface.transform.Find("OwnedByIDFloor").GetComponent<InputField>();
			this.extraVarFloor = this.floorInterface.transform.Find("ExtraVarFloor").GetComponent<InputField>();
			this.multipleInChunkFloor = this.floorInterface.transform.Find("MultipleInChunkFloor").GetComponent<InputField>();
			this.prisonFloor = this.floorInterface.transform.Find("PrisonFloor").GetComponent<InputField>();
			this.layerFloor = this.floorInterface.transform.Find("LayerFloor").GetComponent<InputField>();
			this.directionFloor = this.floorInterface.transform.Find("DirectionFloor").GetComponent<InputField>();
			this.inputFieldList.Add(this.tileNameFloor);
			this.inputFieldList.Add(this.spawnChanceFloor);
			this.inputFieldList.Add(this.ownedByIDFloor);
			this.inputFieldList.Add(this.extraVarFloor);
			this.inputFieldList.Add(this.multipleInChunkFloor);
			this.inputFieldList.Add(this.prisonFloor);
			this.inputFieldList.Add(this.layerFloor);
			this.inputFieldList.Add(this.directionFloor);
			this.tileNameObject = this.objectInterface.transform.Find("TileNameObject").GetComponent<InputField>();
			this.spawnChanceObject = this.objectInterface.transform.Find("SpawnChanceObject").GetComponent<InputField>();
			this.importantObject = this.objectInterface.transform.Find("ImportantObject").GetComponent<InputField>();
			this.ownedByIDObject = this.objectInterface.transform.Find("OwnedByIDObject").GetComponent<InputField>();
			this.extraVarObject = this.objectInterface.transform.Find("ExtraVarObject").GetComponent<InputField>();
			this.extraVarStringObject = this.objectInterface.transform.Find("ExtraVarStringObject").GetComponent<InputField>();
			this.extraVarString2Object = this.objectInterface.transform.Find("ExtraVarString2Object").GetComponent<InputField>();
			this.extraVarString3Object = this.objectInterface.transform.Find("ExtraVarString3Object").GetComponent<InputField>();
			this.directionObject = this.objectInterface.transform.Find("DirectionObject").GetComponent<InputField>();
			this.oneOfEachSceneObject = this.objectInterface.transform.Find("OneOfEachSceneObject").GetComponent<InputField>();
			this.inputFieldList.Add(this.tileNameObject);
			this.inputFieldList.Add(this.spawnChanceObject);
			this.inputFieldList.Add(this.importantObject);
			this.inputFieldList.Add(this.ownedByIDObject);
			this.inputFieldList.Add(this.extraVarObject);
			this.inputFieldList.Add(this.extraVarStringObject);
			this.inputFieldList.Add(this.extraVarString2Object);
			this.inputFieldList.Add(this.extraVarString3Object);
			this.inputFieldList.Add(this.directionObject);
			this.inputFieldList.Add(this.oneOfEachSceneObject);
			this.tileNameAgent = this.agentInterface.transform.Find("TileNameAgent").GetComponent<InputField>();
			this.spawnChanceAgent = this.agentInterface.transform.Find("SpawnChanceAgent").GetComponent<InputField>();
			this.spawnChance2Agent = this.agentInterface.transform.Find("SpawnChance2Agent").GetComponent<InputField>();
			this.spawnChance3Agent = this.agentInterface.transform.Find("SpawnChance3Agent").GetComponent<InputField>();
			this.importantAgent = this.agentInterface.transform.Find("ImportantAgent").GetComponent<InputField>();
			this.ownerIDAgent = this.agentInterface.transform.Find("OwnerIDAgent").GetComponent<InputField>();
			this.extraVarAgent = this.agentInterface.transform.Find("ExtraVarAgent").GetComponent<InputField>();
			this.extraVarStringAgent = this.agentInterface.transform.Find("ItemsAgent").GetComponent<InputField>();
			this.extraVarString2Agent = this.agentInterface.transform.Find("ItemsAgent2").GetComponent<InputField>();
			this.extraVarString3Agent = this.agentInterface.transform.Find("ItemsAgent3").GetComponent<InputField>();
			this.extraVarString4Agent = this.agentInterface.transform.Find("TalkAgent").GetComponent<InputField>();
			this.defaultGoalAgent = this.agentInterface.transform.Find("DefaultGoalAgent").GetComponent<InputField>();
			this.protectsPropertyAgent = this.agentInterface.transform.Find("ProtectsPropertyAgent").GetComponent<InputField>();
			this.patrolNumAgent = this.agentInterface.transform.Find("PatrolNumAgent").GetComponent<InputField>();
			this.directionAgent = this.agentInterface.transform.Find("DirectionAgent").GetComponent<InputField>();
			this.scenarioChunkAgent = this.agentInterface.transform.Find("ScenarioChunkAgent").GetComponent<InputField>();
			this.scenarioChoiceAgent = this.agentInterface.transform.Find("ScenarioChoiceAgent").GetComponent<InputField>();
			this.inputFieldList.Add(this.tileNameAgent);
			this.inputFieldList.Add(this.spawnChanceAgent);
			this.inputFieldList.Add(this.spawnChance2Agent);
			this.inputFieldList.Add(this.spawnChance3Agent);
			this.inputFieldList.Add(this.importantAgent);
			this.inputFieldList.Add(this.ownerIDAgent);
			this.inputFieldList.Add(this.extraVarAgent);
			this.inputFieldList.Add(this.extraVarStringAgent);
			this.inputFieldList.Add(this.extraVarString2Agent);
			this.inputFieldList.Add(this.extraVarString3Agent);
			this.inputFieldList.Add(this.extraVarString4Agent);
			this.inputFieldList.Add(this.defaultGoalAgent);
			this.inputFieldList.Add(this.protectsPropertyAgent);
			this.inputFieldList.Add(this.patrolNumAgent);
			this.inputFieldList.Add(this.directionAgent);
			this.inputFieldList.Add(this.scenarioChunkAgent);
			this.inputFieldList.Add(this.scenarioChoiceAgent);
			this.tileNameLight = this.lightInterface.transform.Find("TileNameLight").GetComponent<InputField>();
			this.spawnChanceLight = this.lightInterface.transform.Find("SpawnChanceLight").GetComponent<InputField>();
			this.lightSizeLight = this.lightInterface.transform.Find("LightSizeLight").GetComponent<InputField>();
			this.lightSizeMedXLight = this.lightInterface.transform.Find("LightSizeMedXLight").GetComponent<InputField>();
			this.lightSizeMedYLight = this.lightInterface.transform.Find("LightSizeMedYLight").GetComponent<InputField>();
			this.onlyFullLight = this.lightInterface.transform.Find("OnlyFullLight").GetComponent<InputField>();
			this.onlyMedLight = this.lightInterface.transform.Find("OnlyMedLight").GetComponent<InputField>();
			this.inputFieldList.Add(this.tileNameLight);
			this.inputFieldList.Add(this.spawnChanceLight);
			this.inputFieldList.Add(this.lightSizeLight);
			this.inputFieldList.Add(this.lightSizeMedXLight);
			this.inputFieldList.Add(this.lightSizeMedYLight);
			this.inputFieldList.Add(this.onlyFullLight);
			this.inputFieldList.Add(this.onlyMedLight);
			this.tileNamePatrolPoint = this.patrolPointInterface.transform.Find("TileNamePatrolPoint").GetComponent<InputField>();
			this.spawnChancePatrolPoint = this.patrolPointInterface.transform.Find("SpawnChancePatrolPoint").GetComponent<InputField>();
			this.patrolNumPatrolPoint = this.patrolPointInterface.transform.Find("PatrolNumPatrolPoint").GetComponent<InputField>();
			this.pointNumPatrolPoint = this.patrolPointInterface.transform.Find("PointNumPatrolPoint").GetComponent<InputField>();
			this.inputFieldList.Add(this.tileNamePatrolPoint);
			this.inputFieldList.Add(this.spawnChancePatrolPoint);
			this.inputFieldList.Add(this.patrolNumPatrolPoint);
			this.inputFieldList.Add(this.pointNumPatrolPoint);
			this.tileNameItem = this.itemInterface.transform.Find("TileNameItem").GetComponent<InputField>();
			this.spawnChanceItem = this.itemInterface.transform.Find("SpawnChanceItem").GetComponent<InputField>();
			this.ownedByIDItem = this.itemInterface.transform.Find("OwnedByIDItem").GetComponent<InputField>();
			this.objectCountItem = this.itemInterface.transform.Find("ObjectCountItem").GetComponent<InputField>();
			this.inputFieldList.Add(this.tileNameItem);
			this.inputFieldList.Add(this.spawnChanceItem);
			this.inputFieldList.Add(this.ownedByIDItem);
			this.inputFieldList.Add(this.objectCountItem);
			this.tileNameChunk = this.chunkInterface.transform.Find("TileNameChunk").GetComponent<InputField>();
			this.tileNameChunkSelect = this.chunkInterface.transform.Find("TileNameChunkSelect").GetComponent<InputField>();
			this.rotationChunk = this.chunkInterface.transform.Find("RotationChunk").GetComponent<InputField>();
			this.directionXChunk = this.chunkInterface.transform.Find("DirectionXChunk").GetComponent<InputField>();
			this.directionYChunk = this.chunkInterface.transform.Find("DirectionYChunk").GetComponent<InputField>();
			this.specificQuestChunk = this.chunkInterface.transform.Find("QuestChunk").GetComponent<InputField>();
			this.chunkShapeText = this.chunkInterface.transform.Find("ChunkShapeText").GetComponent<Text>();
			this.chunkPreviewImageEditor = this.chunkInterface.transform.Find("ChunkPreviewImage").gameObject;
			this.inputFieldList.Add(this.tileNameChunk);
			this.inputFieldList.Add(this.tileNameChunkSelect);
			this.inputFieldList.Add(this.rotationChunk);
			this.inputFieldList.Add(this.directionXChunk);
			this.inputFieldList.Add(this.directionYChunk);
			this.inputFieldList.Add(this.specificQuestChunk);
			this.chunkLoadBasic = GameObject.Find("ChunkLoadBasic").GetComponent<ChunkLoadBasic>();
			this.loadScrollbarPosAll = new List<float>();
			for (int i = 0; i < 100; i++)
			{
				this.loadScrollbarPosAll.Add(1f);
			}
			this.testingCharacter = "Hobo";
			Text[] componentsInChildren = base.transform.GetComponentsInChildren<Text>(true);
			foreach (Text text in componentsInChildren)
			{
				if (text.text != "-" && text.text != string.Empty)
				{
					text.text = this.gc.nameDB.GetName(text.text, "Interface");
				}
			}
			this.staticChunkDifficultyText.text = this.gc.nameDB.GetName("Difficulty", "Interface") + ": " + this.gc.staticChunkDifficulty;
			this.lightingButtonText.text = this.gc.nameDB.GetName("Lighting", "Interface") + ": ";
			Text text2 = this.lightingButtonText;
			text2.text += this.gc.nameDB.GetName("Full", "Interface");
			this.PressedCampaignsButton2();
		}
	}

	public void CreateTiles()
	{
		this.wallTiles.Clear();
		this.floorTiles.Clear();
		this.floorTiles2.Clear();
		this.floorTiles3.Clear();
		this.objectTiles.Clear();
		this.agentTiles.Clear();
		this.lightTiles.Clear();
		this.patrolPointTiles.Clear();
		this.itemTiles.Clear();
		this.chunkTiles.Clear();
		this.CreateTileLayer("Walls");
		this.CreateTileLayer("Floors");
		this.CreateTileLayer("Floors2");
		this.CreateTileLayer("Floors3");
		this.CreateTileLayer("Objects");
		this.CreateTileLayer("Agents");
		this.CreateTileLayer("Lights");
		this.CreateTileLayer("PatrolPoints");
		this.CreateTileLayer("Items");
		this.CreateTileLayer("Level");
		this.ClearAllTiles();
		this.ShowAllLayers();
		if (!this.levelMode)
		{
			this.EnterSelectMode();
			this.PressedWallsButton();
		}
		else if (this.levelMode)
		{
			this.EnterDrawMode();
		}
		else if (this.campaignMode || this.chunkPacksMode)
		{
			this.EnterSelectMode();
		}
		this.UpdateInterface(true);
	}

	public void OnPointerEnter(PointerEventData data)
	{
		this.overInterface = true;
		this.chunkSelectionBox.SetActive(false);
	}

	public void OnPointerExit(PointerEventData data)
	{
		this.overInterface = false;
		if (!this.levelMode)
		{
			if (this.levelMode || this.campaignMode || this.chunkPacksMode)
			{
				return;
			}
		}
		try
		{
			this.GetTile();
		}
		catch
		{
		}
	}

	public bool InputFieldFocused()
	{
		for (int i = 0; i < this.inputFieldList.Count; i++)
		{
			if (this.inputFieldList[i].isFocused)
			{
				return true;
			}
		}
		return false;
	}

	public void CreateTileLayer(string tileLayerName)
	{
		int num = 16;
		int num2 = 16;
		if (this.levelMode)
		{
			num = 160;
			num2 = 160;
		}
		int num3 = -128;
		int num4 = 0;
		int num5 = 80;
		GameObject gameObject = this.levelEditorTile;
		if (tileLayerName != "Walls" && tileLayerName != "Floors" && tileLayerName != "Floors2" && tileLayerName != "Floors3" && tileLayerName != "Level")
		{
			num = 32;
			num2 = 32;
			num5 = 40;
			if (this.levelMode)
			{
				num = 320;
				num2 = 320;
			}
			else if (this.chunkShape == 5)
			{
				num2 = 64;
			}
			else if (this.chunkShape == 6)
			{
				num = 64;
				num2 = 64;
			}
		}
		else if (tileLayerName == "Level")
		{
			num = 10;
			num2 = 10;
		}
		else if (this.levelMode)
		{
			num = 160;
			num2 = 160;
		}
		else if (this.chunkShape == 5)
		{
			num2 = 32;
		}
		else if (this.chunkShape == 6)
		{
			num = 32;
			num2 = 32;
		}
		if (tileLayerName == "Objects" || tileLayerName == "Agents" || tileLayerName == "Items")
		{
			gameObject = this.levelEditorTileAgentObject;
		}
		else if (tileLayerName == "Floors")
		{
			gameObject = this.levelEditorTileFloorBottom;
		}
		gameObject = this.levelEditorTileFull;
		int num6 = 0;
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				LevelEditorTile levelEditorTile = new LevelEditorTile();
				this.levelEditorTiles.Add(levelEditorTile);
				string text = tileLayerName;
				switch (tileLayerName)
				{
				case "Walls":
					this.wallTiles.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapWall;
					levelEditorTile.spriteCollectionData = this.wallSprites;
					break;
				case "Floors":
					this.floorTiles.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapFloor;
					levelEditorTile.spriteCollectionData = this.floorSprites;
					break;
				case "Floors2":
					this.floorTiles2.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapFloor2;
					levelEditorTile.spriteCollectionData = this.floorSprites;
					text = "Floors";
					break;
				case "Floors3":
					this.floorTiles3.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapFloor3;
					levelEditorTile.spriteCollectionData = this.floorSprites;
					text = "Floors";
					break;
				case "Objects":
					this.objectTiles.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapObject;
					levelEditorTile.spriteCollectionData = this.objectSprites;
					break;
				case "Agents":
					this.agentTiles.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapAgent;
					levelEditorTile.spriteCollectionData = this.agentSprites;
					break;
				case "Lights":
					this.lightTiles.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapLight;
					levelEditorTile.spriteCollectionData = this.interfaceSprites;
					break;
				case "PatrolPoints":
					this.patrolPointTiles.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapPatrolPoint;
					levelEditorTile.spriteCollectionData = this.interfaceSprites;
					break;
				case "Items":
					this.itemTiles.Add(levelEditorTile);
					levelEditorTile.tileMap = this.tilemapItem;
					levelEditorTile.spriteCollectionData = this.itemSprites;
					break;
				case "Level":
					this.chunkTiles.Add(levelEditorTile);
					break;
				}
				levelEditorTile.tileType = text;
				levelEditorTile.tileTypeSpecific = tileLayerName;
				levelEditorTile.totalNum = num6;
				levelEditorTile.posX = (float)j;
				levelEditorTile.posY = (float)i;
				num3 += num5;
				if (j == num - 1)
				{
					num3 = -128;
					num4 -= num5;
				}
				if (tileLayerName != "Floors")
				{
				}
				num6++;
			}
		}
	}

	public void ClearAllTiles()
	{
		foreach (LevelEditorTile levelEditorTile in this.levelEditorTiles)
		{
			levelEditorTile.tileName = string.Empty;
			levelEditorTile.spawnChance = 0;
			levelEditorTile.spawnChance2 = 0;
			levelEditorTile.spawnChance3 = 0;
			levelEditorTile.important = 0;
			levelEditorTile.ownerID = 0;
			levelEditorTile.ownedByID = 0;
			levelEditorTile.extraVar = 0;
			levelEditorTile.extraVarString = string.Empty;
			levelEditorTile.extraVarString2 = string.Empty;
			levelEditorTile.extraVarString3 = string.Empty;
			levelEditorTile.extraVarString4 = string.Empty;
			levelEditorTile.multipleInChunk = 0;
			levelEditorTile.prison = 0;
			levelEditorTile.floorLayer = 0;
			levelEditorTile.protectsProperty = 0;
			levelEditorTile.patrolNum = 0;
			levelEditorTile.pointNum = 0;
			levelEditorTile.objectCount = 0;
			levelEditorTile.oneOfEachScene = string.Empty;
			levelEditorTile.direction = string.Empty;
			levelEditorTile.defaultGoal = string.Empty;
			levelEditorTile.lightSize = 0;
			levelEditorTile.lightSizeMedX = 0;
			levelEditorTile.lightSizeMedY = 0;
			levelEditorTile.onlyFull = 0;
			levelEditorTile.onlyMed = 0;
			levelEditorTile.rotation = 0;
			levelEditorTile.directionX = 0;
			levelEditorTile.directionY = 0;
			levelEditorTile.specificQuest = string.Empty;
			levelEditorTile.scenarioChunk = string.Empty;
			levelEditorTile.scenarioChoice = string.Empty;
			levelEditorTile.spawnDifficulty1 = false;
			if (levelEditorTile.tileFilled)
			{
				levelEditorTile.tileFilled = false;
				try
				{
					levelEditorTile.tileMap.ClearTile((int)levelEditorTile.posX, (int)levelEditorTile.posY, 0);
					this.SetTileImage(levelEditorTile);
				}
				catch
				{
					Debug.Log("ERR: " + levelEditorTile.tileType);
				}
			}
		}
		this.ClearQuests();
		int spriteIdByName = this.interfaceSprites.GetSpriteIdByName("SelectionBoxBlackSmall");
		int spriteIdByName2 = this.floorSprites.GetSpriteIdByName("Extras/3");
		int spriteIdByName3 = this.floorSprites.GetSpriteIdByName("GreyTile/0");
		int spriteIdByName4 = this.wallSprites.GetSpriteIdByName("NewWallsBorder/1");
		int num = 16;
		int num2 = 16;
		if (this.levelMode)
		{
			num = 160;
			num2 = 160;
		}
		else if (this.chunkShape == 5)
		{
			num2 = 32;
		}
		else if (this.chunkShape == 6)
		{
			num = 32;
			num2 = 32;
		}
		for (int i = 0; i < 160; i++)
		{
			for (int j = 0; j < 160; j++)
			{
				if (i >= num || j >= num2)
				{
					this.tilemapBackground.SetTile(i, j, 0, spriteIdByName3);
					this.tilemapDivider.ClearTile(i, j, 0);
				}
				else
				{
					this.tilemapBackground.SetTile(i, j, 0, spriteIdByName2);
					this.tilemapDivider.SetTile(i, j, 0, spriteIdByName);
				}
				this.tilemapFloor.ClearTile(i, j, 0);
				this.tilemapFloor2.ClearTile(i, j, 0);
				this.tilemapFloor3.ClearTile(i, j, 0);
				if (this.levelMode)
				{
					this.tilemapWall.SetTile(i, j, 0, spriteIdByName4);
				}
				else
				{
					this.tilemapWall.ClearTile(i, j, 0);
				}
			}
		}
		for (int k = 0; k < 320; k++)
		{
			for (int l = 0; l < 320; l++)
			{
				this.tilemapPatrolPoint.ClearTile(k, l, 0);
				this.tilemapItem.ClearTile(k, l, 0);
				this.tilemapLight.ClearTile(k, l, 0);
				this.tilemapObject.ClearTile(k, l, 0);
				this.tilemapAgent.ClearTile(k, l, 0);
				this.tilemapSelectionBox.ClearTile(k, l, 0);
			}
		}
		this.chunkDataLevelList.Clear();
		this.tilemapBackground.Build();
		this.tilemapFloor.Build();
		this.tilemapFloor2.Build();
		this.tilemapFloor3.Build();
		this.tilemapWall.Build();
		this.tilemapPatrolPoint.Build();
		this.tilemapItem.Build();
		this.tilemapLight.Build();
		this.tilemapObject.Build();
		this.tilemapAgent.Build();
		this.tilemapDivider.Build();
		this.tilemapSelectionBox.Build();
	}

	public void OnPointerDown(PointerEventData data)
	{
		if (data.button == PointerEventData.InputButton.Left)
		{
			this.deselecting = false;
			if (!(this.mode == "Select") || !Input.GetKey(KeyCode.LeftControl))
			{
				this.holdingLeftMouse = true;
			}
		}
		else if (data.button == PointerEventData.InputButton.Right)
		{
			this.holdingRightMouse = true;
			if (this.mode == "Select")
			{
				this.ClearSelections(false);
			}
		}
	}

	public void OnPointerUp(PointerEventData data)
	{
		if (data.button == PointerEventData.InputButton.Left)
		{
			this.holdingLeftMouse = false;
		}
		else if (data.button == PointerEventData.InputButton.Right)
		{
			this.holdingRightMouse = false;
		}
	}

	public void SwitchDrawSelect()
	{
		if (this.campaignMode || this.chunkPacksMode)
		{
			if (this.mode != "Draw")
			{
				this.EnterDrawMode();
			}
		}
		else if (this.mode == "Draw")
		{
			this.EnterSelectMode();
		}
		else
		{
			this.EnterDrawMode();
		}
	}

	public void EnterSelectMode()
	{
		this.mode = "Select";
		if (!this.campaignMode && !this.chunkPacksMode)
		{
			this.modeText.text = this.gc.nameDB.GetName("SelectMode", "Interface");
		}
		else
		{
			this.modeText.text = string.Empty;
		}
		if (this.levelMode)
		{
			this.GetTile();
			this.tileNameChunkSelect.gameObject.SetActive(true);
			this.specificQuestChunk.gameObject.SetActive(true);
			this.tileNameChunk.gameObject.SetActive(false);
			this.directionXChunk.gameObject.SetActive(false);
			this.directionYChunk.gameObject.SetActive(false);
			this.rotationChunk.gameObject.SetActive(false);
			this.chunkPreviewImageEditor.gameObject.SetActive(false);
		}
	}

	public void EnterDrawMode()
	{
		this.ClearSelections(false);
		this.mode = "Draw";
		if (!this.campaignMode && !this.chunkPacksMode)
		{
			this.modeText.text = this.gc.nameDB.GetName("DrawMode", "Interface");
		}
		else
		{
			this.modeText.text = string.Empty;
		}
		if (this.levelMode)
		{
			this.GetTile();
			this.tileNameChunkSelect.gameObject.SetActive(false);
			this.specificQuestChunk.gameObject.SetActive(false);
			this.tileNameChunk.gameObject.SetActive(true);
			this.directionXChunk.gameObject.SetActive(true);
			this.directionYChunk.gameObject.SetActive(true);
			this.rotationChunk.gameObject.SetActive(true);
			this.FillChunkPreviewWindow(this.loadedChunkData, true);
		}
	}

	public void ClearSelections(bool setDefaults)
	{
		while (this.selectedTiles.Count > 0)
		{
			this.DeselectTile(this.selectedTiles[0], false);
		}
		this.UpdateInterface(setDefaults);
	}

	public void DeleteSelections()
	{
		tk2dTileMap tk2dTileMap = null;
		while (this.selectedTiles.Count > 0)
		{
			LevelEditorTile levelEditorTile = this.selectedTiles[0];
			this.DeselectTile(levelEditorTile, false);
			levelEditorTile.tileFilled = false;
			if (!this.levelMode)
			{
				tk2dTileMap = levelEditorTile.tileMap;
				levelEditorTile.tileMap.ClearTile((int)levelEditorTile.posX, (int)levelEditorTile.posY, 0);
			}
			else
			{
				this.ClearTileLevelMode(levelEditorTile);
			}
		}
		if (tk2dTileMap != null)
		{
			tk2dTileMap.Build();
		}
		this.UpdateInterface(false);
	}

	public void DeactivateInterfaces()
	{
		this.wallInterface.SetActive(false);
		this.floorInterface.SetActive(false);
		this.objectInterface.SetActive(false);
		this.agentInterface.SetActive(false);
		this.lightInterface.SetActive(false);
		this.patrolPointInterface.SetActive(false);
		this.itemInterface.SetActive(false);
		this.chunkInterface.SetActive(false);
		Color blue = Color.blue;
		this.wallsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.floorsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.floors2Button.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.floors3Button.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.objectsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.agentsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.lightsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.patrolPointsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.itemsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.chunkSelectionBox.SetActive(false);
		this.chunkSelectionBox2.SetActive(false);
	}

	public void PressedFileButton()
	{
		if (!this.fileButtons.activeSelf)
		{
			this.fileButtons.SetActive(true);
			this.HidePlaySettingsButtons();
			this.HideModeButtons();
		}
		else
		{
			this.HideFileButtons();
		}
	}

	public void HideFileButtons()
	{
		this.fileButtons.SetActive(false);
	}

	public void PressedPlaySettingsButton()
	{
		if (!this.playSettingsButtons.activeSelf)
		{
			this.playSettingsButtons.SetActive(true);
			this.HideFileButtons();
			this.HideModeButtons();
		}
		else
		{
			this.HidePlaySettingsButtons();
		}
	}

	public void HidePlaySettingsButtons()
	{
		this.playSettingsButtons.SetActive(false);
	}

	public void PressedModeButton()
	{
		if (!this.modeButtons.activeSelf)
		{
			this.modeButtons.SetActive(true);
			this.HideFileButtons();
			this.HidePlaySettingsButtons();
		}
		else
		{
			this.HideModeButtons();
		}
	}

	public void HideModeButtons()
	{
		this.modeButtons.SetActive(false);
	}

	public void HideTopMenus()
	{
		this.HideFileButtons();
		this.HidePlaySettingsButtons();
		this.HideModeButtons();
	}

	public void PressedWallsButton()
	{
		this.currentInterface = "Walls";
		this.currentLayer = "Walls";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.wallInterface.SetActive(true);
		this.wallsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloorsButton()
	{
		this.currentInterface = "Floors";
		this.currentLayer = "Floors";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.ownedByIDFloor.gameObject.SetActive(true);
		this.floorsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloors2Button()
	{
		this.currentInterface = "Floors";
		this.currentLayer = "Floors2";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.ownedByIDFloor.gameObject.SetActive(false);
		this.floors2Button.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloors3Button()
	{
		this.currentInterface = "Floors";
		this.currentLayer = "Floors3";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.ownedByIDFloor.gameObject.SetActive(false);
		this.floors3Button.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedObjectsButton()
	{
		this.currentInterface = "Objects";
		this.currentLayer = "Objects";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.objectInterface.SetActive(true);
		this.objectsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedAgentsButton()
	{
		this.currentInterface = "Agents";
		this.currentLayer = "Agents";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.agentInterface.SetActive(true);
		this.agentsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedLightsButton()
	{
		this.currentInterface = "Lights";
		this.currentLayer = "Lights";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.lightInterface.SetActive(true);
		this.lightsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedPatrolPointsButton()
	{
		this.currentInterface = "PatrolPoints";
		this.currentLayer = "PatrolPoints";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.patrolPointInterface.SetActive(true);
		this.patrolPointsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedItemsButton()
	{
		this.currentInterface = "Items";
		this.currentLayer = "Items";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.itemInterface.SetActive(true);
		this.itemsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedChunksButton()
	{
		if (this.levelMode || this.campaignMode || this.chunkPacksMode)
		{
			this.OpenYesNoSelection("Chunks");
		}
	}

	public void PressedChunksButton2()
	{
		this.levelMode = false;
		this.campaignMode = false;
		this.chunkPacksMode = false;
		this.ClearSelections(false);
		this.CreateTiles();
		this.HideTopMenus();
		this.chunkEditingButtons.SetActive(true);
		this.levelEditingButtons.SetActive(false);
		this.campaignEditingButtons.SetActive(false);
		this.chunkPackEditingButtons.SetActive(false);
		this.DeactivateLoadMenu();
		this.chunkSelectionBox.transform.localScale = new Vector2(16f, 16f);
		this.chunkSelectionBox.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 0.64f);
		this.chunkSelectionBox2.transform.localScale = new Vector2(16f, 16f);
		this.chunkSelectionBox2.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 0.64f);
		this.chunkName = string.Empty;
		this.chunkNameField.text = string.Empty;
		this.levelTitle = string.Empty;
		this.levelTitleField.text = string.Empty;
		this.chunkDescription = string.Empty;
		this.chunkDescriptionField.text = "None";
		this.SetNameText(this.chunkDescriptionField, "None", "Interface");
		this.chunkSpecialTypeField.text = "0";
		this.SetNameText(this.chunkSpecialTypeField, "0", "Interface");
		this.curLongDescriptionText = string.Empty;
		this.interfaceTypeText.text = this.gc.nameDB.GetName("ChunkMode", "Interface");
		this.drawSelectButton.SetActive(true);
		this.chunkDescriptionField.gameObject.SetActive(true);
		this.chunkSpecialTypeField.gameObject.SetActive(true);
		this.helpButtonChunk.SetActive(true);
		this.SetInitialCameraPos();
		this.playButton.SetActive(true);
		this.playSettingsButton.SetActive(true);
		this.loadPrefabButton.gameObject.SetActive(true);
		this.loadDownloadsButton.gameObject.SetActive(false);
		this.campaignBackground.SetActive(false);
		this.chunkPackBackground.SetActive(false);
		this.levelThemeChunkButton.gameObject.SetActive(true);
		this.staticChunkDifficultyButton.gameObject.SetActive(true);
		this.lightingButton.transform.localPosition = new Vector3(-154.5f, 930.7f, 0f);
		this.helpScreenButtonPlay.transform.localPosition = new Vector3(-154.5f, 890.7f, 0f);
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/CloudData/Characters/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/CloudData/Characters/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/CloudData/Characters/");
		DirectoryInfo[] directories = directoryInfo2.GetDirectories();
		this.numButtonsLoad = (float)directories.Length;
		List<SaveCharacterData> list = new List<SaveCharacterData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = directories[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(string.Concat(new string[] { text, "/CloudData/Characters/", text2, "/", text2, ".dat" })))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(string.Concat(new string[] { text, "/CloudData/Characters/", text2, "/", text2, ".dat" }), FileMode.Open);
					list.Add((SaveCharacterData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load chunks data: " + text2);
				}
			}
			num++;
		}
		for (int i = 0; i < list.Count; i++)
		{
			bool flag = true;
			for (int j = 0; j < this.customCharacterList.Count; j++)
			{
				if (this.customCharacterList[j].characterName == list[i].characterName)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				this.customCharacterList.Add(list[i]);
			}
		}
	}

	public void PressedLevelsButton()
	{
		if (!this.levelMode)
		{
			this.OpenYesNoSelection("Levels");
		}
	}

	public void PressedLevelsButton2()
	{
		this.chunkShape = 0;
		this.chunkShapelevelMode = 0;
		this.levelMode = true;
		this.campaignMode = false;
		this.chunkPacksMode = false;
		this.ClearSelections(false);
		this.CreateTiles();
		this.HideTopMenus();
		this.chunkEditingButtons.SetActive(false);
		this.levelEditingButtons.SetActive(true);
		this.campaignEditingButtons.SetActive(false);
		this.chunkPackEditingButtons.SetActive(false);
		this.DeactivateLoadMenu();
		this.chunkSelectionBox.transform.localScale = new Vector2(16f, 16f);
		this.chunkSelectionBox.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 0.64f);
		this.chunkSelectionBox2.transform.localScale = new Vector2(16f, 16f);
		this.chunkSelectionBox2.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 0.64f);
		this.chunkName = string.Empty;
		this.chunkNameField.text = string.Empty;
		this.levelTitle = string.Empty;
		this.levelTitleField.text = string.Empty;
		this.chunkDescription = string.Empty;
		this.chunkDescriptionField.text = string.Empty;
		this.SetNameText(this.chunkDescriptionField, string.Empty, "Object");
		this.chunkSpecialTypeField.text = "0";
		this.SetNameText(this.chunkSpecialTypeField, "0", "Interface");
		this.tileNameChunkSelect.text = string.Empty;
		this.specificQuestChunk.text = "None";
		this.SetNameText(this.specificQuestChunk, "None", "Interface");
		this.SetNameText(this.tileNameChunkSelect, string.Empty, "Interface");
		this.tileNameChunk.text = string.Empty;
		this.SetNameText(this.tileNameChunk, string.Empty, "Interface");
		this.rotationChunk.text = "0";
		this.FillChunkPreviewWindow(null, true);
		this.SetCheckbox(this.rotationChunk, "0");
		this.directionXChunk.text = "0";
		this.SetCheckbox(this.directionXChunk, "0");
		this.directionYChunk.text = "0";
		this.SetCheckbox(this.directionYChunk, "0");
		this.chunkDescriptionField.gameObject.SetActive(false);
		this.chunkSpecialTypeField.gameObject.SetActive(false);
		this.helpButtonChunk.SetActive(false);
		this.currentInterface = "Level";
		this.interfaceTypeText.text = this.gc.nameDB.GetName("LevelMode", "Interface");
		this.drawSelectButton.SetActive(true);
		this.currentLayer = "Level";
		this.curLevelFeatures.Clear();
		this.curLevelMutators.Clear();
		this.curLevelDisaster = string.Empty;
		this.curLevelMusic = "None";
		this.curLevelDifficulty = 0;
		this.curRandomizeLevelContent = false;
		this.curRandomizeQuests = false;
		this.curAllowTeleport = false;
		this.curLevelTheme = 0;
		this.loadedChunkData = null;
		this.chunkIDCount = 0;
		this.gc.playerAgent.tr.position = new Vector3(86.26f, 54.44f, this.gc.playerAgent.tr.position.z);
		this.gc.cameraScript.zoomLevel = 0.1f;
		this.DeactivateInterfaces();
		this.playButton.SetActive(true);
		this.playSettingsButton.SetActive(true);
		this.loadPrefabButton.gameObject.SetActive(false);
		this.loadDownloadsButton.gameObject.SetActive(false);
		this.chunkInterface.SetActive(true);
		this.campaignBackground.SetActive(false);
		this.chunkPackBackground.SetActive(false);
		this.levelThemeChunkButton.gameObject.SetActive(false);
		this.staticChunkDifficultyButton.gameObject.SetActive(false);
		this.lightingButton.transform.localPosition = new Vector3(-154.5f, 1010.7f, 0f);
		this.helpScreenButtonPlay.transform.localPosition = new Vector3(-154.5f, 970.7f, 0f);
		this.placingStartTiles = true;
		LevelEditorTile levelEditorTile = null;
		for (int i = 0; i < this.chunkTiles.Count; i++)
		{
			if (this.chunkTiles[i].posX == 4f && this.chunkTiles[i].posY == 1f)
			{
				levelEditorTile = this.chunkTiles[i];
				break;
			}
		}
		foreach (ChunkData chunkData in this.chunkLoadBasic.chunkListBasic)
		{
			if (chunkData.shape == 10)
			{
				this.loadedChunkData = chunkData;
				this.tileNameChunk.text = this.loadedChunkData.chunkName;
			}
		}
		this.directionYChunk.text = "1";
		this.LeftClickAction(levelEditorTile);
		for (int j = 0; j < this.chunkTiles.Count; j++)
		{
			if (this.chunkTiles[j].posX == 4f && this.chunkTiles[j].posY == 8f)
			{
				levelEditorTile = this.chunkTiles[j];
				break;
			}
		}
		foreach (ChunkData chunkData2 in this.chunkLoadBasic.chunkListBasic)
		{
			if (chunkData2.shape == 11)
			{
				this.loadedChunkData = chunkData2;
				this.tileNameChunk.text = this.loadedChunkData.chunkName;
			}
		}
		this.directionYChunk.text = "0";
		this.LeftClickAction(levelEditorTile);
		this.loadedChunkData = null;
		this.tileNameChunk.text = string.Empty;
		this.placingStartTiles = false;
	}

	public void PressedCampaignsButton()
	{
		if (!this.campaignMode)
		{
			this.OpenYesNoSelection("Campaigns");
		}
	}

	public void PressedCampaignsButton2()
	{
		this.campaignMode = true;
		this.levelMode = false;
		this.chunkPacksMode = false;
		this.ClearSelections(false);
		this.HideTopMenus();
		this.chunkEditingButtons.SetActive(false);
		this.levelEditingButtons.SetActive(false);
		this.campaignEditingButtons.SetActive(true);
		this.chunkPackEditingButtons.SetActive(false);
		this.DeactivateLoadMenu();
		this.chunkName = string.Empty;
		this.chunkNameField.text = string.Empty;
		this.levelTitle = string.Empty;
		this.levelTitleField.text = string.Empty;
		this.chunkDescription = string.Empty;
		this.chunkDescriptionField.text = string.Empty;
		this.SetNameText(this.chunkDescriptionField, string.Empty, "Object");
		this.chunkSpecialTypeField.text = "0";
		this.SetNameText(this.chunkSpecialTypeField, "0", "Interface");
		this.modeText.text = string.Empty;
		this.curUseOnlyChunkPacks = false;
		this.chunkDescriptionField.gameObject.SetActive(false);
		this.chunkSpecialTypeField.gameObject.SetActive(false);
		this.helpButtonChunk.SetActive(false);
		this.interfaceTypeText.text = this.gc.nameDB.GetName("CampaignMode", "Interface");
		this.drawSelectButton.SetActive(false);
		this.curLevelNameList.Clear();
		for (int i = 0; i < 100; i++)
		{
			this.curLevelNameList.Add("None");
		}
		this.curLevelList.Clear();
		this.curChunkPackToCampaignList.Clear();
		this.curCampaignMutatorList.Clear();
		this.curCampaignCharacter = string.Empty;
		this.curCampaignCharacter2 = string.Empty;
		this.curCampaignCharacter3 = string.Empty;
		this.curCampaignCharacter4 = string.Empty;
		this.curPublishedFileID = PublishedFileId_t.Invalid;
		this.curPublishedFileName = string.Empty;
		this.curVersionNum = 0;
		this.DeactivateInterfaces();
		this.playButton.SetActive(true);
		this.playSettingsButton.SetActive(true);
		this.loadPrefabButton.gameObject.SetActive(false);
		if (!this.gc.usingUWP && !this.gc.usingUWPFake)
		{
			this.loadDownloadsButton.gameObject.SetActive(true);
		}
		this.campaignBackground.SetActive(true);
		this.chunkPackBackground.SetActive(false);
		this.levelThemeChunkButton.gameObject.SetActive(false);
		this.staticChunkDifficultyButton.gameObject.SetActive(false);
		this.lightingButton.transform.localPosition = new Vector3(-154.5f, 1010.7f, 0f);
		this.helpScreenButtonPlay.transform.localPosition = new Vector3(-154.5f, 970.7f, 0f);
	}

	public void PressedChunkPacksButton()
	{
		if (!this.chunkPacksMode)
		{
			this.OpenYesNoSelection("ChunkPacks");
		}
	}

	public void PressedChunkPacksButton2()
	{
		this.campaignMode = false;
		this.levelMode = false;
		this.chunkPacksMode = true;
		this.ClearSelections(false);
		this.HideTopMenus();
		this.chunkEditingButtons.SetActive(false);
		this.levelEditingButtons.SetActive(false);
		this.campaignEditingButtons.SetActive(false);
		this.chunkPackEditingButtons.SetActive(true);
		this.DeactivateLoadMenu();
		this.chunkName = string.Empty;
		this.chunkNameField.text = string.Empty;
		this.levelTitle = string.Empty;
		this.levelTitleField.text = string.Empty;
		this.chunkDescription = string.Empty;
		this.chunkDescriptionField.text = string.Empty;
		this.SetNameText(this.chunkDescriptionField, string.Empty, "Object");
		this.chunkSpecialTypeField.text = "0";
		this.SetNameText(this.chunkSpecialTypeField, "0", "Interface");
		this.modeText.text = string.Empty;
		this.chunkDescriptionField.gameObject.SetActive(false);
		this.chunkSpecialTypeField.gameObject.SetActive(false);
		this.helpButtonChunk.SetActive(false);
		this.interfaceTypeText.text = this.gc.nameDB.GetName("ChunkPackMode", "Interface");
		this.drawSelectButton.SetActive(false);
		this.curChunkPackList.Clear();
		this.curPublishedFileID = PublishedFileId_t.Invalid;
		this.curPublishedFileName = string.Empty;
		this.curVersionNum = 0;
		this.DeactivateInterfaces();
		this.playButton.SetActive(false);
		this.playSettingsButton.SetActive(false);
		this.loadPrefabButton.gameObject.SetActive(false);
		if (!this.gc.usingUWP && !this.gc.usingUWPFake)
		{
			this.loadDownloadsButton.gameObject.SetActive(true);
		}
		this.campaignBackground.SetActive(false);
		this.chunkPackBackground.SetActive(true);
		this.levelThemeChunkButton.gameObject.SetActive(false);
		this.staticChunkDifficultyButton.gameObject.SetActive(false);
		this.lightingButton.transform.localPosition = new Vector3(-154.5f, 1010.7f, 0f);
		this.helpScreenButtonPlay.transform.localPosition = new Vector3(-154.5f, 970.7f, 0f);
	}

	public void PressedRefreshChunksInLevels()
	{
		this.OpenYesNoSelection("RefreshChunksInLevelsYesNo");
	}

	public void RefreshChunksInLevels()
	{
		if (this.CheckCanSave())
		{
			ChunkData chunkData = this.SaveChunkData(false, false);
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text + "/Levels/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Levels/");
			}
			if (!Directory.Exists(text + "/Levels/"))
			{
				Debug.LogError("Could not create directory");
				return;
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Levels/");
			FileInfo[] files = directoryInfo2.GetFiles();
			this.numButtonsLoad = (float)files.Length;
			List<LevelData> list = new List<LevelData>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<LevelData> list4 = new List<LevelData>();
			int num = 0;
			while ((float)num < this.numButtonsLoad)
			{
				string text2 = files[num].Name.ToString();
				if (!text2.Contains("Backup") && File.Exists(text + "/Levels/" + text2))
				{
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Open(text + "/Levels/" + text2, FileMode.Open);
						LevelData levelData = (LevelData)binaryFormatter.Deserialize(fileStream);
						for (int i = 0; i < levelData.chunkList.Count; i++)
						{
							if (levelData.chunkList[i].chunkName == this.chunkNameField.text)
							{
								list2.Add(text + "/Levels/" + text2);
								list4.Add(levelData);
								break;
							}
						}
						fileStream.Close();
					}
					catch
					{
						Debug.LogError("Couldn't load level data: " + text2);
					}
				}
				num++;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				try
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					FileStream fileStream2 = File.Create(list2[j]);
					for (int k = 0; k < list4[j].chunkList.Count; k++)
					{
						if (list4[j].chunkList[k].chunkName == this.chunkNameField.text)
						{
							list4[j].chunkList[k] = chunkData;
						}
					}
					binaryFormatter2.Serialize(fileStream2, list4[j]);
					fileStream2.Close();
					Debug.Log("SET: " + list4[j].levelName);
					if (!list3.Contains(list4[j].levelName))
					{
						list3.Add(list4[j].levelName);
					}
				}
				catch
				{
					Debug.LogError("Couldn't refresh: " + list2[j]);
				}
			}
			string text3 = string.Empty;
			text3 += "\n";
			for (int l = 0; l < list3.Count; l++)
			{
				string text4 = list3[l];
				text3 = text3 + text4 + ".dat";
				if (l != list3.Count - 1)
				{
					text3 += ", ";
				}
			}
			this.OpenNotification("RefreshedChunksInLevels", text3);
		}
	}

	public void PressedRefreshChunksInCampaigns()
	{
		this.OpenYesNoSelection("RefreshChunksInCampaignsYesNo");
	}

	public void RefreshChunksInCampaigns()
	{
		if (this.CheckCanSave())
		{
			ChunkData chunkData = this.SaveChunkData(false, false);
			List<CampaignData> list = new List<CampaignData>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<CampaignData> list4 = new List<CampaignData>();
			string text = "/Campaigns/";
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text2 + text))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text2 + text);
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text2 + text);
			DirectoryInfo[] directories = directoryInfo2.GetDirectories();
			this.numButtonsLoad = (float)directories.Length;
			List<string> list5 = new List<string>();
			int num = 0;
			while ((float)num < this.numButtonsLoad)
			{
				string text3 = directories[num].Name.ToString();
				if (!text3.Contains("Backup") && Directory.Exists(text2 + text + text3) && File.Exists(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" })))
				{
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Open(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" }), FileMode.Open);
						CampaignData campaignData = (CampaignData)binaryFormatter.Deserialize(fileStream);
						for (int i = 0; i < campaignData.levelList.Count; i++)
						{
							LevelData levelData = campaignData.levelList[i];
							for (int j = 0; j < levelData.chunkList.Count; j++)
							{
								if (levelData.chunkList[j].chunkName == this.chunkNameField.text)
								{
									list2.Add(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" }));
									list4.Add(campaignData);
									break;
								}
							}
						}
						fileStream.Close();
						list5.Add(text3);
					}
					catch
					{
						Debug.LogError("Couldn't load campaign data: " + text3);
					}
				}
				num++;
			}
			for (int k = 0; k < list2.Count; k++)
			{
				try
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					Debug.LogError(list2[k]);
					FileStream fileStream2 = File.Create(list2[k]);
					for (int l = 0; l < list4[k].levelList.Count; l++)
					{
						LevelData levelData2 = list4[k].levelList[l];
						for (int m = 0; m < levelData2.chunkList.Count; m++)
						{
							if (levelData2.chunkList[m].chunkName == this.chunkNameField.text)
							{
								levelData2.chunkList[m] = chunkData;
							}
						}
					}
					binaryFormatter2.Serialize(fileStream2, list4[k]);
					fileStream2.Close();
					Debug.Log("SET: " + list4[k].campaignName);
					if (!list3.Contains(list4[k].campaignName))
					{
						list3.Add(list4[k].campaignName);
					}
				}
				catch
				{
					Debug.LogError("Couldn't refresh: " + list2[k]);
				}
			}
			string text4 = string.Empty;
			text4 += "\n";
			for (int n = 0; n < list3.Count; n++)
			{
				string text5 = list3[n];
				text4 = text4 + text5 + ".dat";
				if (n != list3.Count - 1)
				{
					text4 += ", ";
				}
			}
			this.OpenNotification("RefreshedChunksInCampaigns", text4);
		}
	}

	public void PressedRefreshChunksInChunkPacks()
	{
		this.OpenYesNoSelection("RefreshChunksInChunkPacksYesNo");
	}

	public void RefreshChunksInChunkPacks()
	{
		if (this.CheckCanSave())
		{
			ChunkData chunkData = this.SaveChunkData(false, false);
			List<ChunkPackData> list = new List<ChunkPackData>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<ChunkPackData> list4 = new List<ChunkPackData>();
			string text = "/ChunkPacks/";
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text2 + text))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text2 + text);
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text2 + text);
			DirectoryInfo[] directories = directoryInfo2.GetDirectories();
			this.numButtonsLoad = (float)directories.Length;
			List<string> list5 = new List<string>();
			int num = 0;
			while ((float)num < this.numButtonsLoad)
			{
				string text3 = directories[num].Name.ToString();
				if (!text3.Contains("Backup") && Directory.Exists(text2 + text + text3) && File.Exists(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" })))
				{
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Open(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" }), FileMode.Open);
						ChunkPackData chunkPackData = (ChunkPackData)binaryFormatter.Deserialize(fileStream);
						for (int i = 0; i < chunkPackData.chunkList.Count; i++)
						{
							if (chunkPackData.chunkList[i].chunkName == this.chunkNameField.text)
							{
								list2.Add(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" }));
								list4.Add(chunkPackData);
								break;
							}
						}
						fileStream.Close();
						list5.Add(text3);
					}
					catch
					{
						Debug.LogError("Couldn't load chunk pack data: " + text3);
					}
				}
				num++;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				try
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					Debug.LogError(list2[j]);
					FileStream fileStream2 = File.Create(list2[j]);
					for (int k = 0; k < list4[j].chunkList.Count; k++)
					{
						if (list4[j].chunkList[k].chunkName == this.chunkNameField.text)
						{
							list4[j].chunkList[k] = chunkData;
						}
					}
					binaryFormatter2.Serialize(fileStream2, list4[j]);
					fileStream2.Close();
					Debug.Log("SET: " + list4[j].chunkPackName);
					if (!list3.Contains(list4[j].chunkPackName))
					{
						list3.Add(list4[j].chunkPackName);
					}
				}
				catch
				{
					Debug.LogError("Couldn't refresh: " + list2[j]);
				}
			}
			string text4 = string.Empty;
			text4 += "\n";
			for (int l = 0; l < list3.Count; l++)
			{
				string text5 = list3[l];
				text4 = text4 + text5 + ".dat";
				if (l != list3.Count - 1)
				{
					text4 += ", ";
				}
			}
			this.OpenNotification("RefreshedChunksInChunkPacks", text4);
		}
	}

	public void PressedRefreshLevelsInCampaigns()
	{
		this.OpenYesNoSelection("RefreshLevelsInCampaignsYesNo");
	}

	public void RefreshLevelsInCampaigns()
	{
		if (this.CheckCanSave())
		{
			LevelData levelData = this.SaveLevel(false);
			List<CampaignData> list = new List<CampaignData>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<CampaignData> list4 = new List<CampaignData>();
			string text = "/Campaigns/";
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text2 + text))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text2 + text);
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text2 + text);
			DirectoryInfo[] directories = directoryInfo2.GetDirectories();
			this.numButtonsLoad = (float)directories.Length;
			List<string> list5 = new List<string>();
			int num = 0;
			while ((float)num < this.numButtonsLoad)
			{
				string text3 = directories[num].Name.ToString();
				if (!text3.Contains("Backup") && Directory.Exists(text2 + text + text3) && File.Exists(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" })))
				{
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Open(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" }), FileMode.Open);
						CampaignData campaignData = (CampaignData)binaryFormatter.Deserialize(fileStream);
						for (int i = 0; i < campaignData.levelList.Count; i++)
						{
							if (campaignData.levelList[i].levelName == this.chunkNameField.text)
							{
								list2.Add(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" }));
								list4.Add(campaignData);
								break;
							}
						}
						fileStream.Close();
						list5.Add(text3);
					}
					catch
					{
						Debug.LogError("Couldn't load campaign data: " + text3);
					}
				}
				num++;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				try
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					Debug.LogError(list2[j]);
					FileStream fileStream2 = File.Create(list2[j]);
					for (int k = 0; k < list4[j].levelList.Count; k++)
					{
						if (list4[j].levelList[k].levelName == this.chunkNameField.text)
						{
							list4[j].levelList[k] = levelData;
						}
					}
					binaryFormatter2.Serialize(fileStream2, list4[j]);
					fileStream2.Close();
					Debug.Log("SET: " + list4[j].campaignName);
					if (!list3.Contains(list4[j].campaignName))
					{
						list3.Add(list4[j].campaignName);
					}
				}
				catch
				{
					Debug.LogError("Couldn't refresh: " + list2[j]);
				}
			}
			string text4 = string.Empty;
			text4 += "\n";
			for (int l = 0; l < list3.Count; l++)
			{
				string text5 = list3[l];
				text4 = text4 + text5 + ".dat";
				if (l != list3.Count - 1)
				{
					text4 += ", ";
				}
			}
			this.OpenNotification("RefreshedLevelsInCampaigns", text4);
		}
	}

	public void PressedRefreshChunkPacksInCampaigns()
	{
		this.OpenYesNoSelection("RefreshChunkPacksInCampaignsYesNo");
	}

	public void RefreshChunkPacksInCampaigns()
	{
		if (this.CheckCanSave())
		{
			ChunkPackData chunkPackData = this.SaveChunkPack(false);
			List<CampaignData> list = new List<CampaignData>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<CampaignData> list4 = new List<CampaignData>();
			string text = "/Campaigns/";
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text2 + text))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text2 + text);
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text2 + text);
			DirectoryInfo[] directories = directoryInfo2.GetDirectories();
			this.numButtonsLoad = (float)directories.Length;
			List<string> list5 = new List<string>();
			int num = 0;
			while ((float)num < this.numButtonsLoad)
			{
				string text3 = directories[num].Name.ToString();
				if (!text3.Contains("Backup") && Directory.Exists(text2 + text + text3) && File.Exists(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" })))
				{
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Open(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" }), FileMode.Open);
						CampaignData campaignData = (CampaignData)binaryFormatter.Deserialize(fileStream);
						for (int i = 0; i < campaignData.chunkPackToCampaignList.Count; i++)
						{
							if (campaignData.chunkPackToCampaignList[i].chunkPackName == this.chunkNameField.text)
							{
								list2.Add(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" }));
								list4.Add(campaignData);
								break;
							}
						}
						fileStream.Close();
						list5.Add(text3);
					}
					catch
					{
						Debug.LogError("Couldn't load campaign data: " + text3);
					}
				}
				num++;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				try
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					Debug.LogError(list2[j]);
					FileStream fileStream2 = File.Create(list2[j]);
					for (int k = 0; k < list4[j].chunkPackToCampaignList.Count; k++)
					{
						if (list4[j].chunkPackToCampaignList[k].chunkPackName == this.chunkNameField.text)
						{
							list4[j].chunkPackToCampaignList[k] = chunkPackData;
						}
					}
					binaryFormatter2.Serialize(fileStream2, list4[j]);
					fileStream2.Close();
					Debug.Log("SET: " + list4[j].campaignName);
					if (!list3.Contains(list4[j].campaignName))
					{
						list3.Add(list4[j].campaignName);
					}
				}
				catch
				{
					Debug.LogError("Couldn't refresh: " + list2[j]);
				}
			}
			string text4 = string.Empty;
			text4 += "\n";
			for (int l = 0; l < list3.Count; l++)
			{
				string text5 = list3[l];
				text4 = text4 + text5 + ".dat";
				if (l != list3.Count - 1)
				{
					text4 += ", ";
				}
			}
			this.OpenNotification("RefreshedChunkPacksInCampaigns", text4);
		}
	}

	public void PressedRefreshChunks()
	{
		this.OpenYesNoSelection("RefreshChunksYesNo");
	}

	public void PressedRefreshChunksPack()
	{
		this.OpenYesNoSelection("RefreshChunksPackYesNo");
	}

	public void RefreshChunks()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Chunks/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<ChunkData> list = new List<ChunkData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = files[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(text + "/Chunks/" + text2))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text + "/Chunks/" + text2, FileMode.Open);
					list.Add((ChunkData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load chunk data: " + text2);
				}
			}
			num++;
		}
		List<string> list2 = new List<string>();
		for (int i = 0; i < this.chunkDataLevelList.Count; i++)
		{
			foreach (ChunkData chunkData in list)
			{
				if (this.chunkDataLevelList[i].chunkName == chunkData.chunkName)
				{
					this.chunkDataLevelList[i] = chunkData;
					Debug.Log("SET: " + this.chunkDataLevelList[i].chunkName);
					if (!list2.Contains(this.chunkDataLevelList[i].chunkName))
					{
						list2.Add(this.chunkDataLevelList[i].chunkName);
					}
				}
			}
		}
		foreach (LevelEditorTile levelEditorTile in this.chunkTiles)
		{
			if (!(levelEditorTile.tileName == "Empty11") && !(levelEditorTile.tileName == "Randomized11") && !(levelEditorTile.tileName == "Empty12") && !(levelEditorTile.tileName == "Randomized12") && !(levelEditorTile.tileName == "Empty22") && !(levelEditorTile.tileName == "Randomized22"))
			{
				bool flag = false;
				for (int j = 0; j < this.chunkLoadBasic.chunkListBasic.Count; j++)
				{
					if (this.chunkLoadBasic.chunkListBasic[j].chunkName == levelEditorTile.tileName && levelEditorTile.chunkMainTile)
					{
						this.LoadChunkData(this.chunkLoadBasic.chunkListBasic[j], (int)levelEditorTile.posX, (int)levelEditorTile.posY, false, levelEditorTile);
						Debug.Log("REFRESHED: " + levelEditorTile.tileName);
						flag = true;
					}
				}
				if (!flag)
				{
					for (int k = 0; k < this.chunkLoadBasic.chunkListBasic2.Count; k++)
					{
						if (this.chunkLoadBasic.chunkListBasic2[k].chunkName == levelEditorTile.tileName && levelEditorTile.chunkMainTile)
						{
							this.LoadChunkData(this.chunkLoadBasic.chunkListBasic2[k], (int)levelEditorTile.posX, (int)levelEditorTile.posY, false, levelEditorTile);
							flag = true;
						}
					}
				}
				if (!flag)
				{
					foreach (ChunkData chunkData2 in this.chunkDataLevelList)
					{
						if (chunkData2.chunkName == levelEditorTile.tileName && levelEditorTile.chunkMainTile)
						{
							Debug.Log(string.Concat(new object[] { "REFRESHED: ", chunkData2.chunkName, " - ", levelEditorTile.posX, " - ", levelEditorTile.posY }));
							this.LoadChunkData(chunkData2, (int)levelEditorTile.posX, (int)levelEditorTile.posY, false, levelEditorTile);
						}
					}
				}
			}
		}
		this.BuildAllTiles();
		string text3 = string.Empty;
		text3 += "\n";
		for (int l = 0; l < list2.Count; l++)
		{
			string text4 = list2[l];
			text3 = text3 + text4 + ".dat";
			if (l != list2.Count - 1)
			{
				text3 += ", ";
			}
		}
		this.OpenNotification("RefreshedChunks", text3);
	}

	public void RefreshChunksPack()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Chunks/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<ChunkData> list = new List<ChunkData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = files[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(text + "/Chunks/" + text2))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text + "/Chunks/" + text2, FileMode.Open);
					list.Add((ChunkData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load chunk data: " + text2);
				}
			}
			num++;
		}
		List<string> list2 = new List<string>();
		for (int i = 0; i < this.curChunkPackList.Count; i++)
		{
			foreach (ChunkData chunkData in list)
			{
				if (this.curChunkPackList[i].chunkName == chunkData.chunkName)
				{
					this.curChunkPackList[i] = chunkData;
					Debug.Log("SET: " + this.curChunkPackList[i].chunkName);
					if (!list2.Contains(this.curChunkPackList[i].chunkName))
					{
						list2.Add(this.curChunkPackList[i].chunkName);
					}
				}
			}
		}
		string text3 = string.Empty;
		text3 += "\n";
		for (int j = 0; j < list2.Count; j++)
		{
			string text4 = list2[j];
			text3 = text3 + text4 + ".dat";
			if (j != list2.Count - 1)
			{
				text3 += ", ";
			}
		}
		this.OpenNotification("RefreshedChunks", text3);
	}

	public void PressedRefreshLevels()
	{
		this.OpenYesNoSelection("RefreshLevelsYesNo");
	}

	public void RefreshLevels()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Levels/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Levels/");
		}
		if (!Directory.Exists(text + "/Levels/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Levels/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<LevelData> list = new List<LevelData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = files[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(text + "/Levels/" + text2))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text + "/Levels/" + text2, FileMode.Open);
					list.Add((LevelData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load level data: " + text2);
				}
			}
			num++;
		}
		List<string> list2 = new List<string>();
		for (int i = 0; i < this.curLevelList.Count; i++)
		{
			foreach (LevelData levelData in list)
			{
				if (this.curLevelList[i].levelName == levelData.levelName)
				{
					this.curLevelList[i] = levelData;
					Debug.Log("SET: " + this.curLevelList[i].levelName);
					if (!list2.Contains(this.curLevelList[i].levelName))
					{
						list2.Add(this.curLevelList[i].levelName);
					}
				}
			}
		}
		string text3 = string.Empty;
		text3 += "\n";
		for (int j = 0; j < list2.Count; j++)
		{
			string text4 = list2[j];
			text3 = text3 + text4 + ".dat";
			if (j != list2.Count - 1)
			{
				text3 += ", ";
			}
		}
		this.OpenNotification("RefreshedLevels", text3);
	}

	public void PressedRefreshChunkPacks()
	{
		this.OpenYesNoSelection("RefreshChunkPacksYesNo");
	}

	public void RefreshChunkPacks()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/ChunkPacks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/ChunkPacks/");
		}
		if (!Directory.Exists(text + "/ChunkPacks/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/ChunkPacks/");
		DirectoryInfo[] directories = directoryInfo2.GetDirectories();
		this.numButtonsLoad = (float)directories.Length;
		List<ChunkPackData> list = new List<ChunkPackData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = directories[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(string.Concat(new string[] { text, "/ChunkPacks/", text2, "/", text2, ".dat" })))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(string.Concat(new string[] { text, "/ChunkPacks/", text2, "/", text2, ".dat" }), FileMode.Open);
					list.Add((ChunkPackData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load chunk pack data: " + text2);
				}
			}
			num++;
		}
		List<string> list2 = new List<string>();
		for (int i = 0; i < this.curChunkPackToCampaignList.Count; i++)
		{
			foreach (ChunkPackData chunkPackData in list)
			{
				if (this.curChunkPackToCampaignList[i].chunkPackName == chunkPackData.chunkPackName)
				{
					this.curChunkPackToCampaignList[i] = chunkPackData;
					Debug.Log("SET: " + this.curChunkPackToCampaignList[i].chunkPackName);
					if (!list2.Contains(this.curChunkPackToCampaignList[i].chunkPackName))
					{
						list2.Add(this.curChunkPackToCampaignList[i].chunkPackName);
					}
				}
			}
		}
		string text3 = string.Empty;
		text3 += "\n";
		for (int j = 0; j < list2.Count; j++)
		{
			string text4 = list2[j];
			text3 = text3 + text4 + ".dat";
			if (j != list2.Count - 1)
			{
				text3 += ", ";
			}
		}
		this.OpenNotification("RefreshedChunkPacks", text3);
	}

	public void PressedRefreshCustomCharacters()
	{
		this.OpenYesNoSelection("RefreshCustomCharactersYesNo");
	}

	public void RefreshCustomCharacters()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/CloudData/Characters/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/CloudData/Characters/");
		}
		if (!Directory.Exists(text + "/CloudData/Characters/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/CloudData/Characters/");
		DirectoryInfo[] directories = directoryInfo2.GetDirectories();
		this.numButtonsLoad = (float)directories.Length;
		List<SaveCharacterData> list = new List<SaveCharacterData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = directories[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(string.Concat(new string[] { text, "/CloudData/Characters/", text2, "/", text2, ".dat" })))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(string.Concat(new string[] { text, "/CloudData/Characters/", text2, "/", text2, ".dat" }), FileMode.Open);
					list.Add((SaveCharacterData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load custom character data: " + text2);
				}
			}
			num++;
		}
		List<string> list2 = new List<string>();
		for (int i = 0; i < 4; i++)
		{
			foreach (SaveCharacterData saveCharacterData in list)
			{
				string text3 = string.Empty;
				switch (i)
				{
				case 0:
					if (this.curCustomCharacterData != null)
					{
						text3 = this.curCustomCharacterData.characterName;
					}
					break;
				case 1:
					if (this.curCustomCharacterData2 != null)
					{
						text3 = this.curCustomCharacterData2.characterName;
					}
					break;
				case 2:
					if (this.curCustomCharacterData3 != null)
					{
						text3 = this.curCustomCharacterData3.characterName;
					}
					break;
				case 3:
					if (this.curCustomCharacterData4 != null)
					{
						text3 = this.curCustomCharacterData4.characterName;
					}
					break;
				}
				if (text3 == saveCharacterData.characterName && text3 != string.Empty && text3 != null)
				{
					switch (i)
					{
					case 0:
						this.curCustomCharacterData = saveCharacterData;
						break;
					case 1:
						this.curCustomCharacterData2 = saveCharacterData;
						break;
					case 2:
						this.curCustomCharacterData3 = saveCharacterData;
						break;
					case 3:
						this.curCustomCharacterData4 = saveCharacterData;
						break;
					}
					Debug.Log("SET: " + text3);
					if (!list2.Contains(text3))
					{
						list2.Add(text3);
					}
				}
			}
		}
		string text4 = string.Empty;
		text4 += "\n";
		for (int j = 0; j < list2.Count; j++)
		{
			string text5 = list2[j];
			text4 = text4 + text5 + ".dat";
			if (j != list2.Count - 1)
			{
				text4 += ", ";
			}
		}
		this.OpenNotification("RefreshedCustomCharacters", text4);
	}

	public void PressedExtractChunks()
	{
		this.OpenYesNoSelection("ExtractChunksYesNo");
	}

	public void ExtractChunks()
	{
		List<ChunkData> list = this.chunkDataLevelList;
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		base.StartCoroutine(this.ExtractChunks2(list, text));
	}

	public void PressedExtractChunksPack()
	{
		this.OpenYesNoSelection("ExtractChunksPackYesNo");
	}

	public void ExtractChunksPack()
	{
		List<ChunkData> list = this.curChunkPackList;
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		base.StartCoroutine(this.ExtractChunks2(list, text));
	}

	private IEnumerator ExtractChunks2(List<ChunkData> myChunkList, string myDataPath)
	{
		this.extraBackground.SetActive(true);
		yield return null;
		List<string> extractedFiles = new List<string>();
		bool refusedExtract = false;
		foreach (ChunkData myChunk in myChunkList)
		{
			if (!this.ChunkNameUsed(myChunk.chunkName))
			{
				BinaryFormatter bf = new BinaryFormatter();
				FileStream file = null;
				bool doProceed = true;
				if (!File.Exists(myDataPath + "/Chunks/" + myChunk.chunkName + ".dat"))
				{
					file = File.Create(myDataPath + "/Chunks/" + myChunk.chunkName + ".dat");
				}
				else
				{
					this.extraBackground.SetActive(false);
					this.OpenYesNoSelection("OverwriteFile", myChunk.chunkName);
					while (this.yesNoSelection.activeSelf)
					{
						yield return null;
					}
					this.extraBackground.SetActive(true);
					if (this.recentYesNoChoice)
					{
						file = File.Create(myDataPath + "/Chunks/" + myChunk.chunkName + ".dat");
					}
					else
					{
						refusedExtract = true;
						doProceed = false;
					}
					yield return null;
				}
				if (doProceed)
				{
					bf.Serialize(file, myChunk);
					file.Close();
					extractedFiles.Add(myChunk.chunkName);
				}
			}
		}
		this.extraBackground.SetActive(false);
		if (extractedFiles.Count == 0)
		{
			if (refusedExtract)
			{
				this.OpenNotification("ExtractedNoChunks");
			}
			else
			{
				this.OpenNotification("NoChunksToExtract");
			}
		}
		else
		{
			string text = string.Empty;
			text += "\n";
			for (int i = 0; i < extractedFiles.Count; i++)
			{
				string text2 = extractedFiles[i];
				text = text + text2 + ".dat";
				if (i != extractedFiles.Count - 1)
				{
					text += ", ";
				}
			}
			this.OpenNotification("ExtractedChunks", text);
		}
		yield break;
	}

	public void PressedExtractLevels()
	{
		this.OpenYesNoSelection("ExtractLevelsYesNo");
	}

	public void ExtractLevels()
	{
		List<LevelData> list = this.curLevelList;
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Levels/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Levels/");
		}
		if (!Directory.Exists(text + "/Levels/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		base.StartCoroutine(this.ExtractLevels2(list, text));
	}

	private IEnumerator ExtractLevels2(List<LevelData> myLevelList, string myDataPath)
	{
		this.extraBackground.SetActive(true);
		yield return null;
		List<string> extractedFiles = new List<string>();
		bool refusedExtract = false;
		foreach (LevelData myLevel in myLevelList)
		{
			if (!this.LevelNameUsed(myLevel.levelName))
			{
				BinaryFormatter bf = new BinaryFormatter();
				FileStream file = null;
				bool doProceed = true;
				if (!File.Exists(myDataPath + "/Levels/" + myLevel.levelName + ".dat"))
				{
					file = File.Create(myDataPath + "/Levels/" + myLevel.levelName + ".dat");
				}
				else
				{
					this.extraBackground.SetActive(false);
					this.OpenYesNoSelection("OverwriteFile", myLevel.levelName);
					while (this.yesNoSelection.activeSelf)
					{
						yield return null;
					}
					this.extraBackground.SetActive(true);
					if (this.recentYesNoChoice)
					{
						file = File.Create(myDataPath + "/Levels/" + myLevel.levelName + ".dat");
					}
					else
					{
						refusedExtract = true;
						doProceed = false;
					}
					yield return null;
				}
				if (doProceed)
				{
					bf.Serialize(file, myLevel);
					file.Close();
					extractedFiles.Add(myLevel.levelName);
				}
			}
		}
		this.extraBackground.SetActive(false);
		if (extractedFiles.Count == 0)
		{
			if (refusedExtract)
			{
				this.OpenNotification("ExtractedNoLevels");
			}
			else
			{
				this.OpenNotification("NoLevelsToExtract");
			}
		}
		else
		{
			string text = string.Empty;
			text += "\n";
			for (int i = 0; i < extractedFiles.Count; i++)
			{
				string text2 = extractedFiles[i];
				text = text + text2 + ".dat";
				if (i != extractedFiles.Count - 1)
				{
					text += ", ";
				}
			}
			this.OpenNotification("ExtractedLevels", text);
		}
		yield break;
	}

	public void PressedExtractChunkPacks()
	{
		this.OpenYesNoSelection("ExtractChunkPacksYesNo");
	}

	public void ExtractChunkPacks()
	{
		List<ChunkPackData> list = this.curChunkPackToCampaignList;
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/ChunkPacks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/ChunkPacks/");
		}
		if (!Directory.Exists(text + "/ChunkPacks/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		base.StartCoroutine(this.ExtractChunkPacks2(list, text));
	}

	private IEnumerator ExtractChunkPacks2(List<ChunkPackData> myChunkPackList, string myDataPath)
	{
		this.extraBackground.SetActive(true);
		yield return null;
		List<string> extractedFiles = new List<string>();
		bool refusedExtract = false;
		foreach (ChunkPackData myChunkPack in myChunkPackList)
		{
			BinaryFormatter bf = new BinaryFormatter();
			FileStream file = null;
			bool doProceed = true;
			if (!File.Exists(string.Concat(new string[] { myDataPath, "/ChunkPacks/", myChunkPack.chunkPackName, "/", myChunkPack.chunkPackName, ".dat" })))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(myDataPath + "/ChunkPacks/" + myChunkPack.chunkPackName + "/");
				file = File.Create(string.Concat(new string[] { myDataPath, "/ChunkPacks/", myChunkPack.chunkPackName, "/", myChunkPack.chunkPackName, ".dat" }));
			}
			else
			{
				this.extraBackground.SetActive(false);
				this.OpenYesNoSelection("OverwriteFile", myChunkPack.chunkPackName);
				while (this.yesNoSelection.activeSelf)
				{
					yield return null;
				}
				this.extraBackground.SetActive(true);
				if (this.recentYesNoChoice)
				{
					file = File.Create(string.Concat(new string[] { myDataPath, "/ChunkPacks/", myChunkPack.chunkPackName, "/", myChunkPack.chunkPackName, ".dat" }));
				}
				else
				{
					refusedExtract = true;
					doProceed = false;
				}
				yield return null;
			}
			if (doProceed)
			{
				bf.Serialize(file, myChunkPack);
				file.Close();
				extractedFiles.Add(myChunkPack.chunkPackName);
			}
		}
		this.extraBackground.SetActive(false);
		if (extractedFiles.Count == 0)
		{
			if (refusedExtract)
			{
				this.OpenNotification("ExtractedNoChunkPacks");
			}
			else
			{
				this.OpenNotification("NoChunkPacksToExtract");
			}
		}
		else
		{
			string text = string.Empty;
			text += "\n";
			for (int i = 0; i < extractedFiles.Count; i++)
			{
				string text2 = extractedFiles[i];
				text = text + text2 + ".dat";
				if (i != extractedFiles.Count - 1)
				{
					text += ", ";
				}
			}
			this.OpenNotification("ExtractedChunkPacks", text);
		}
		yield break;
	}

	public void PressedExtractCustomCharacters()
	{
		this.OpenYesNoSelection("ExtractCustomCharactersYesNo");
	}

	public void ExtractCustomCharacters()
	{
		List<SaveCharacterData> list = new List<SaveCharacterData>();
		if (this.curCustomCharacterData != null)
		{
			list.Add(this.curCustomCharacterData);
		}
		if (this.curCustomCharacterData2 != null)
		{
			list.Add(this.curCustomCharacterData2);
		}
		if (this.curCustomCharacterData3 != null)
		{
			list.Add(this.curCustomCharacterData3);
		}
		if (this.curCustomCharacterData4 != null)
		{
			list.Add(this.curCustomCharacterData4);
		}
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/CloudData/Characters/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/CloudData/Characters/");
		}
		if (!Directory.Exists(text + "/CloudData/Characters/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		base.StartCoroutine(this.ExtractCustomCharacters2(list, text));
	}

	private IEnumerator ExtractCustomCharacters2(List<SaveCharacterData> myCustomCharacterList, string myDataPath)
	{
		this.extraBackground.SetActive(true);
		yield return null;
		List<string> extractedFiles = new List<string>();
		bool refusedExtract = false;
		foreach (SaveCharacterData myCustomCharacter in myCustomCharacterList)
		{
			BinaryFormatter bf = new BinaryFormatter();
			FileStream file = null;
			bool doProceed = true;
			if (!File.Exists(string.Concat(new string[] { myDataPath, "/CloudData/Characters/", myCustomCharacter.characterName, "/", myCustomCharacter.characterName, ".dat" })))
			{
				file = File.Create(string.Concat(new string[] { myDataPath, "/CloudData/Characters/", myCustomCharacter.characterName, "/", myCustomCharacter.characterName, ".dat" }));
			}
			else
			{
				this.extraBackground.SetActive(false);
				this.OpenYesNoSelection("OverwriteFile", myCustomCharacter.characterName);
				while (this.yesNoSelection.activeSelf)
				{
					yield return null;
				}
				this.extraBackground.SetActive(true);
				if (this.recentYesNoChoice)
				{
					file = File.Create(string.Concat(new string[] { myDataPath, "/CloudData/Characters/", myCustomCharacter.characterName, "/", myCustomCharacter.characterName, ".dat" }));
				}
				else
				{
					refusedExtract = true;
					doProceed = false;
				}
				yield return null;
			}
			if (doProceed)
			{
				bf.Serialize(file, myCustomCharacter);
				file.Close();
				extractedFiles.Add(myCustomCharacter.characterName);
			}
		}
		this.extraBackground.SetActive(false);
		if (extractedFiles.Count == 0)
		{
			if (refusedExtract)
			{
				this.OpenNotification("ExtractedNoCustomCharacters");
			}
			else
			{
				this.OpenNotification("NoCustomCharactersToExtract");
			}
		}
		else
		{
			string text = string.Empty;
			text += "\n";
			for (int i = 0; i < extractedFiles.Count; i++)
			{
				string text2 = extractedFiles[i];
				text = text + text2 + ".dat";
				if (i != extractedFiles.Count - 1)
				{
					text += ", ";
				}
			}
			this.OpenNotification("ExtractedCustomCharacters", text);
		}
		yield break;
	}

	public bool ChunkNameUsed(string myChunkName)
	{
		for (int i = 0; i < this.chunkLoadBasic.chunkListBasic.Count; i++)
		{
			if (this.chunkLoadBasic.chunkListBasic[i].chunkName == myChunkName)
			{
				return true;
			}
		}
		for (int j = 0; j < this.chunkLoadBasic.chunkListBasic2.Count; j++)
		{
			if (this.chunkLoadBasic.chunkListBasic2[j].chunkName == myChunkName)
			{
				return true;
			}
		}
		return false;
	}

	public bool LevelNameUsed(string myLevelName)
	{
		return myLevelName == "None" || myLevelName == "Random";
	}

	public void UpdateInterface(bool setDefaults)
	{
		bool flag = false;
		string text = string.Empty;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		string text5 = string.Empty;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		string text6 = string.Empty;
		string text7 = string.Empty;
		string text8 = string.Empty;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num20 = 0;
		int num21 = 0;
		int num22 = 0;
		string text9 = string.Empty;
		string text10 = string.Empty;
		string text11 = string.Empty;
		string text12 = string.Empty;
		string text13 = string.Empty;
		string text14 = string.Empty;
		string text15 = string.Empty;
		string text16 = string.Empty;
		string text17 = string.Empty;
		string text18 = string.Empty;
		string text19 = string.Empty;
		string text20 = string.Empty;
		string text21 = string.Empty;
		string text22 = string.Empty;
		string text23 = string.Empty;
		string text24 = string.Empty;
		string text25 = string.Empty;
		string text26 = string.Empty;
		string text27 = string.Empty;
		string text28 = string.Empty;
		string text29 = string.Empty;
		string text30 = string.Empty;
		string text31 = string.Empty;
		string text32 = string.Empty;
		string text33 = string.Empty;
		string text34 = string.Empty;
		string text35 = string.Empty;
		string text36 = string.Empty;
		string text37 = string.Empty;
		string text38 = string.Empty;
		string text39 = string.Empty;
		string text40 = string.Empty;
		string text41 = string.Empty;
		string text42 = string.Empty;
		this.tilemapSelectionBox.Build();
		if (this.selectedTiles.Count == 0)
		{
			if (!setDefaults)
			{
				return;
			}
			string text43 = this.currentInterface;
			switch (text43)
			{
			case "Walls":
				text10 = string.Empty;
				text11 = "100";
				text14 = "0";
				text16 = "0";
				text22 = "0";
				break;
			case "Floors":
				text10 = string.Empty;
				text11 = "100";
				text14 = "1";
				text16 = "0";
				text22 = "0";
				text23 = "0";
				if (this.currentLayer == "Floors2")
				{
					text24 = "1";
				}
				else if (this.currentLayer == "Floors3")
				{
					text24 = "2";
				}
				else
				{
					text24 = "0";
				}
				text30 = string.Empty;
				break;
			case "Objects":
				text10 = string.Empty;
				text11 = "100";
				text21 = "0";
				text14 = "0";
				text16 = "0";
				text17 = string.Empty;
				text18 = string.Empty;
				text19 = string.Empty;
				text29 = string.Empty;
				text30 = string.Empty;
				break;
			case "Agents":
				text10 = string.Empty;
				text11 = "100";
				text12 = "0";
				text13 = "0";
				text21 = "0";
				text15 = "0";
				text16 = "0";
				text17 = string.Empty;
				text18 = string.Empty;
				text19 = string.Empty;
				text20 = string.Empty;
				text31 = string.Empty;
				text25 = "0";
				text26 = "0";
				text30 = string.Empty;
				text37 = string.Empty;
				text38 = string.Empty;
				break;
			case "Lights":
				text10 = string.Empty;
				text11 = "100";
				text32 = "2";
				text33 = "0";
				text34 = "0";
				text35 = "0";
				text36 = "0";
				break;
			case "PatrolPoints":
				text10 = string.Empty;
				text11 = "100";
				text26 = "1";
				text27 = "1";
				break;
			case "Items":
				text10 = string.Empty;
				text11 = "100";
				text14 = "0";
				text28 = "1";
				break;
			case "Level":
				text10 = string.Empty;
				text39 = "0";
				text40 = "0";
				text41 = "0";
				text42 = string.Empty;
				break;
			}
		}
		else
		{
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				if (!flag)
				{
					flag = true;
					text = levelEditorTile.tileName;
					num = levelEditorTile.spawnChance;
					num2 = levelEditorTile.spawnChance2;
					num3 = levelEditorTile.spawnChance3;
					num4 = levelEditorTile.important;
					num5 = levelEditorTile.ownedByID;
					num6 = levelEditorTile.ownerID;
					num7 = levelEditorTile.extraVar;
					text2 = levelEditorTile.extraVarString;
					text3 = levelEditorTile.extraVarString2;
					text4 = levelEditorTile.extraVarString3;
					text5 = levelEditorTile.extraVarString4;
					num8 = levelEditorTile.multipleInChunk;
					num9 = levelEditorTile.prison;
					num10 = levelEditorTile.floorLayer;
					num11 = levelEditorTile.protectsProperty;
					num12 = levelEditorTile.patrolNum;
					num13 = levelEditorTile.pointNum;
					num14 = levelEditorTile.objectCount;
					text6 = levelEditorTile.oneOfEachScene;
					text7 = levelEditorTile.direction;
					text8 = levelEditorTile.defaultGoal;
					num15 = levelEditorTile.lightSize;
					num16 = levelEditorTile.lightSizeMedX;
					num17 = levelEditorTile.lightSizeMedY;
					num18 = levelEditorTile.onlyFull;
					num19 = levelEditorTile.onlyMed;
					num20 = levelEditorTile.rotation;
					num21 = levelEditorTile.directionX;
					num22 = levelEditorTile.directionY;
					text9 = levelEditorTile.specificQuest;
					string text44 = this.currentInterface;
					switch (text44)
					{
					case "Walls":
						text10 = text;
						text11 = num.ToString();
						text14 = num5.ToString();
						text16 = num7.ToString();
						text22 = num8.ToString();
						break;
					case "Floors":
						text10 = text;
						text11 = num.ToString();
						text14 = num5.ToString();
						if (text14 == "0")
						{
							text14 = "1";
						}
						text16 = num7.ToString();
						text22 = num8.ToString();
						text23 = num9.ToString();
						text24 = num10.ToString();
						text30 = text7;
						break;
					case "Objects":
						text10 = text;
						text11 = num.ToString();
						text21 = num4.ToString();
						text14 = num5.ToString();
						text16 = num7.ToString();
						try
						{
							text17 = text2.ToString();
							text18 = text3.ToString();
							text19 = text4.ToString();
						}
						catch
						{
						}
						text29 = text6;
						text30 = text7;
						break;
					case "Agents":
						text10 = text;
						text11 = num.ToString();
						text12 = num2.ToString();
						text13 = num3.ToString();
						text21 = num4.ToString();
						text15 = num6.ToString();
						text16 = num7.ToString();
						try
						{
							text17 = text2.ToString();
							text18 = text3.ToString();
							text19 = text4.ToString();
							text20 = text5.ToString();
						}
						catch
						{
						}
						text31 = text8;
						text25 = num11.ToString();
						text26 = num12.ToString();
						text30 = text7;
						break;
					case "Lights":
						text10 = text;
						text11 = num.ToString();
						text32 = num15.ToString();
						if (text32 == "0")
						{
							text32 = "2";
						}
						text33 = num16.ToString();
						text34 = num17.ToString();
						text35 = num18.ToString();
						text36 = num19.ToString();
						break;
					case "PatrolPoints":
						text10 = text;
						text11 = num.ToString();
						text26 = num12.ToString();
						text27 = num13.ToString();
						break;
					case "Items":
						text10 = text;
						text11 = num.ToString();
						text14 = num5.ToString();
						text28 = num14.ToString();
						break;
					case "Level":
						text10 = text;
						text39 = num20.ToString();
						text40 = num21.ToString();
						text41 = num22.ToString();
						text42 = text9;
						break;
					}
				}
				else
				{
					if (levelEditorTile.tileName != text)
					{
						text10 = string.Empty;
					}
					if (levelEditorTile.spawnChance != num)
					{
						text11 = string.Empty;
					}
					if (levelEditorTile.spawnChance2 != num2)
					{
						text12 = string.Empty;
					}
					if (levelEditorTile.spawnChance3 != num3)
					{
						text13 = string.Empty;
					}
					if (levelEditorTile.important != num4)
					{
						text21 = string.Empty;
					}
					if (levelEditorTile.ownedByID != num5)
					{
						text14 = string.Empty;
					}
					if (levelEditorTile.ownerID != num6)
					{
						text15 = string.Empty;
					}
					if (levelEditorTile.extraVar != num7)
					{
						text16 = string.Empty;
					}
					if (levelEditorTile.extraVarString != text2)
					{
						text17 = string.Empty;
					}
					if (levelEditorTile.extraVarString2 != text3)
					{
						text18 = string.Empty;
					}
					if (levelEditorTile.extraVarString3 != text4)
					{
						text19 = string.Empty;
					}
					if (levelEditorTile.extraVarString4 != text5)
					{
						text20 = string.Empty;
					}
					if (levelEditorTile.multipleInChunk != num8)
					{
						text22 = string.Empty;
					}
					if (levelEditorTile.prison != num9)
					{
						text23 = string.Empty;
					}
					if (levelEditorTile.floorLayer != num10)
					{
						text24 = string.Empty;
					}
					if (levelEditorTile.protectsProperty != num11)
					{
						text25 = string.Empty;
					}
					if (levelEditorTile.patrolNum != num12)
					{
						text26 = string.Empty;
					}
					if (levelEditorTile.pointNum != num13)
					{
						text27 = string.Empty;
					}
					if (levelEditorTile.objectCount != num14)
					{
						text28 = string.Empty;
					}
					if (levelEditorTile.oneOfEachScene != text6)
					{
						text29 = string.Empty;
					}
					if (levelEditorTile.direction != text7)
					{
						text30 = string.Empty;
					}
					if (levelEditorTile.defaultGoal != text8)
					{
						text31 = string.Empty;
					}
					if (levelEditorTile.lightSize != num15)
					{
						text32 = string.Empty;
					}
					if (levelEditorTile.lightSizeMedX != num16)
					{
						text33 = string.Empty;
					}
					if (levelEditorTile.lightSizeMedY != num17)
					{
						text34 = string.Empty;
					}
					if (levelEditorTile.onlyFull != num18)
					{
						text35 = string.Empty;
					}
					if (levelEditorTile.onlyMed != num19)
					{
						text36 = string.Empty;
					}
					if (levelEditorTile.rotation != num20)
					{
						text39 = string.Empty;
					}
					if (levelEditorTile.directionX != num21)
					{
						text40 = string.Empty;
					}
					if (levelEditorTile.directionY != num22)
					{
						text41 = string.Empty;
					}
					if (levelEditorTile.specificQuest != text9)
					{
						text42 = string.Empty;
					}
					if (levelEditorTile.scenarioChunk != empty)
					{
						text37 = string.Empty;
					}
					if (levelEditorTile.scenarioChoice != empty2)
					{
						text38 = string.Empty;
					}
				}
			}
		}
		string text45 = this.currentInterface;
		switch (text45)
		{
		case "Walls":
			this.tileNameWall.text = text10;
			this.SetNameText(this.tileNameWall, text10, "Object");
			this.spawnChanceWall.text = text11;
			this.ownedByIDWall.text = text14;
			this.extraVarWall.text = text16;
			this.SetCheckbox(this.extraVarWall, text16);
			this.multipleInChunkWall.text = text22;
			break;
		case "Floors":
			this.tileNameFloor.text = text10;
			this.SetNameText(this.tileNameFloor, text10, "Object");
			this.spawnChanceFloor.text = text11;
			this.ownedByIDFloor.text = text14;
			this.extraVarFloor.text = text16;
			this.multipleInChunkFloor.text = text22;
			this.prisonFloor.text = text23;
			this.layerFloor.text = text24;
			this.directionFloor.text = text30;
			this.SetNameText(this.directionFloor, text30, "Interface");
			if (text10 == "ConveyorBelt")
			{
				this.directionFloor.gameObject.SetActive(true);
				this.SetNameText(this.directionFloor, text30, "Interface");
			}
			else
			{
				this.directionFloor.gameObject.SetActive(false);
			}
			break;
		case "Objects":
			this.tileNameObject.text = text10;
			this.SetNameText(this.tileNameObject, text10, "Object");
			this.spawnChanceObject.text = text11;
			this.importantObject.text = text21;
			this.SetCheckbox(this.importantObject, text21);
			this.ownedByIDObject.text = text14;
			this.extraVarObject.text = text16;
			if (text10 == "Door" || text10 == "FlameGrate" || text10 == "LaserEmitter" || text10 == "Elevator")
			{
				this.extraVarObject.gameObject.SetActive(true);
				this.SetNameText(this.extraVarObject, text16, "Interface");
				this.extraVarStringObject.gameObject.SetActive(false);
				this.extraVarString2Object.gameObject.SetActive(false);
				this.extraVarString3Object.gameObject.SetActive(false);
			}
			else if (text10 == "ChestBasic" || text10 == "Safe")
			{
				this.extraVarObject.gameObject.SetActive(false);
				this.extraVarStringObject.gameObject.SetActive(true);
				this.extraVarString2Object.gameObject.SetActive(true);
				this.extraVarString3Object.gameObject.SetActive(true);
				this.SetNameText(this.extraVarStringObject, text17, "Item");
				this.SetNameText(this.extraVarString2Object, text18, "Item");
				this.SetNameText(this.extraVarString3Object, text19, "Item");
			}
			else if (text10 == "Sign")
			{
				this.extraVarObject.gameObject.SetActive(false);
				this.extraVarStringObject.gameObject.SetActive(true);
				this.extraVarStringObject.text = text2;
				this.curLongDescriptionText = text17;
				if (text17 == string.Empty)
				{
					this.extraVarStringObject.transform.Find("NameText").GetComponent<Text>().text = string.Empty;
				}
				else
				{
					this.extraVarStringObject.transform.Find("NameText").GetComponent<Text>().text = this.gc.nameDB.GetName("HasText", "Interface");
				}
				this.extraVarString2Object.gameObject.SetActive(false);
				this.extraVarString3Object.gameObject.SetActive(false);
			}
			else
			{
				this.extraVarObject.gameObject.SetActive(false);
				this.extraVarStringObject.gameObject.SetActive(false);
				this.extraVarString2Object.gameObject.SetActive(false);
				this.extraVarString3Object.gameObject.SetActive(false);
			}
			this.oneOfEachSceneObject.text = text29;
			this.directionObject.text = text30;
			this.SetNameText(this.directionObject, text30, "Interface");
			break;
		case "Agents":
			this.tileNameAgent.text = text10;
			this.SetNameText(this.tileNameAgent, text10, "Agent");
			this.spawnChanceAgent.text = text11;
			this.spawnChance2Agent.text = text12;
			this.spawnChance3Agent.text = text13;
			this.importantAgent.text = text21;
			this.SetCheckbox(this.importantAgent, text21);
			this.ownerIDAgent.text = text15;
			this.extraVarAgent.text = text16;
			this.extraVarStringAgent.text = text2;
			this.extraVarString2Agent.text = text3;
			this.extraVarString3Agent.text = text4;
			this.extraVarString4Agent.text = text5;
			this.SetNameText(this.extraVarStringAgent, text17, "Item");
			this.SetNameText(this.extraVarString2Agent, text18, "Item");
			this.SetNameText(this.extraVarString3Agent, text19, "Item");
			try
			{
				this.curLongDescriptionText = text20;
				if (text20 == string.Empty)
				{
					this.extraVarString4Agent.transform.Find("NameText").GetComponent<Text>().text = string.Empty;
				}
				else
				{
					this.extraVarString4Agent.transform.Find("NameText").GetComponent<Text>().text = this.gc.nameDB.GetName("HasText", "Interface");
				}
			}
			catch
			{
			}
			this.defaultGoalAgent.text = text31;
			this.SetNameText(this.defaultGoalAgent, text31, "Interface");
			this.protectsPropertyAgent.text = text25;
			this.SetNameText(this.protectsPropertyAgent, text25, "Interface");
			this.patrolNumAgent.text = text26;
			this.directionAgent.text = text30;
			this.SetNameText(this.directionAgent, text30, "Interface");
			break;
		case "Lights":
			this.tileNameLight.text = text10;
			this.SetNameText(this.tileNameLight, text10, "Object");
			this.spawnChanceLight.text = text11;
			this.lightSizeLight.text = text32;
			this.lightSizeMedXLight.text = text33;
			this.lightSizeMedYLight.text = text34;
			this.onlyFullLight.text = text35;
			this.SetCheckbox(this.onlyFullLight, text35);
			this.onlyMedLight.text = text36;
			this.SetCheckbox(this.onlyMedLight, text36);
			break;
		case "PatrolPoints":
			this.tileNamePatrolPoint.text = text10;
			this.spawnChancePatrolPoint.text = text11;
			this.patrolNumPatrolPoint.text = text26;
			this.pointNumPatrolPoint.text = text27;
			break;
		case "Items":
			this.tileNameItem.text = text10;
			this.SetNameText(this.tileNameItem, text10, "Item");
			this.spawnChanceItem.text = text11;
			this.ownedByIDItem.text = text14;
			this.objectCountItem.text = text28;
			break;
		case "Level":
		{
			ChunkData chunkData = null;
			for (int i = 0; i < this.chunkDataLevelList.Count; i++)
			{
				if (this.chunkDataLevelList[i].chunkName == this.selectedTiles[0].tileName)
				{
					chunkData = this.chunkDataLevelList[i];
				}
			}
			if (chunkData == null)
			{
				this.tileNameChunkSelect.text = string.Empty;
				this.specificQuestChunk.text = "None";
				this.SetNameText(this.specificQuestChunk, "None", "Interface");
				string text46 = string.Empty;
				if (text10 != string.Empty && text10 != null)
				{
					text46 = this.gc.nameDB.GetName(text10, "Object");
				}
				if (text46.Contains("E_"))
				{
					text46 = text10;
				}
				this.SetNameText(this.tileNameChunkSelect, text46, "Interface");
				this.tileNameChunk.text = text10;
				this.SetNameText(this.tileNameChunk, text10, "Interface");
				this.rotationChunk.text = text39;
				this.SetCheckbox(this.rotationChunk, text39);
				this.directionXChunk.text = text40;
				this.SetCheckbox(this.directionXChunk, text40);
				this.directionYChunk.text = text41;
				this.SetCheckbox(this.directionYChunk, text41);
				if (text9 == string.Empty)
				{
					text42 = "None";
				}
				this.specificQuestChunk.text = text42;
				this.SetNameText(this.specificQuestChunk, text42, "Interface");
			}
			else
			{
				bool flag2 = false;
				for (int j = 0; j < this.chunkLoadBasic.chunkListBasic.Count; j++)
				{
					if (this.chunkLoadBasic.chunkListBasic[j].chunkName == chunkData.chunkName)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					for (int k = 0; k < this.chunkLoadBasic.chunkListBasic2.Count; k++)
					{
						if (this.chunkLoadBasic.chunkListBasic2[k].chunkName == chunkData.chunkName)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					this.SetNameText(this.tileNameChunkSelect, chunkData.chunkName, "Interface");
				}
				else
				{
					int num24 = 0;
					List<ChunkData> list = new List<ChunkData>();
					for (int l = 0; l < this.chunkLoadBasic.chunkListBasic.Count; l++)
					{
						list.Add(this.chunkLoadBasic.chunkListBasic[l]);
					}
					for (int m = 0; m < this.chunkLoadBasic.chunkListBasic2.Count; m++)
					{
						list.Add(this.chunkLoadBasic.chunkListBasic2[m]);
					}
					for (int n = 0; n < list.Count; n++)
					{
						if (list[n].description == chunkData.description && list[n].shape == chunkData.shape)
						{
							num24++;
							if (list[n].chunkName == chunkData.chunkName)
							{
								break;
							}
						}
					}
					string text47 = this.gc.nameDB.GetName(chunkData.description, "Object") + "_";
					if (chunkData.shape != 5 && chunkData.shape != 6)
					{
						if (chunkData.shape > 0)
						{
							text47 = text47 + "1x1 (" + this.gc.nameDB.GetName("ChunkType" + chunkData.shape, "Interface") + ")_";
						}
						else
						{
							text47 += "1x1_";
						}
					}
					else if (chunkData.shape == 5)
					{
						text47 += "1x2_";
					}
					else if (chunkData.shape == 6)
					{
						text47 += "2x2_";
					}
					text47 += num24;
					if (chunkData.shape == 10)
					{
						text47 = this.gc.nameDB.GetName("LevelStart", "Interface");
					}
					else if (chunkData.shape == 11)
					{
						text47 = this.gc.nameDB.GetName("LevelEnd", "Interface");
					}
					this.tileNameChunkSelect.text = this.selectedTiles[0].tileName;
					this.SetNameText(this.tileNameChunkSelect, text47, "Interface");
				}
				this.specificQuestChunk.text = this.selectedTiles[0].specificQuest;
				string text48 = this.selectedTiles[0].specificQuest;
				if (text48 == string.Empty)
				{
					text48 = "None";
				}
				this.SetNameText(this.specificQuestChunk, text48, "Interface");
			}
			break;
		}
		}
	}

	public void CheckedCheckbox(string checkboxType)
	{
		if (this.autoToggling)
		{
			return;
		}
		InputField inputField = null;
		switch (checkboxType)
		{
		case "ExtraVarWall":
			inputField = this.extraVarWall;
			break;
		case "ImportantAgent":
			inputField = this.importantAgent;
			break;
		case "ImportantObject":
			inputField = this.importantObject;
			break;
		case "OnlyMedLight":
			inputField = this.onlyMedLight;
			break;
		case "OnlyFullLight":
			inputField = this.onlyFullLight;
			break;
		case "Rotation":
			inputField = this.rotationChunk;
			break;
		case "DirectionX":
			inputField = this.directionXChunk;
			break;
		case "DirectionY":
			inputField = this.directionYChunk;
			break;
		}
		Toggle component = inputField.transform.Find("Checkbox").GetComponent<Toggle>();
		if (component.isOn)
		{
			inputField.text = "1";
		}
		else
		{
			inputField.text = "0";
		}
		component.transform.Find("CheckedBox2").gameObject.SetActive(false);
		if (this.levelMode)
		{
			this.FillChunkPreviewWindow(this.loadedChunkData, true);
		}
	}

	public void SetCheckbox(InputField originalField, string tileNameText)
	{
		Toggle component = originalField.transform.Find("Checkbox").GetComponent<Toggle>();
		this.autoToggling = true;
		if (tileNameText == "1")
		{
			component.isOn = true;
		}
		else
		{
			component.isOn = false;
		}
		this.autoToggling = false;
		if (tileNameText == string.Empty)
		{
			component.transform.Find("CheckedBox2").gameObject.SetActive(true);
		}
		else
		{
			component.transform.Find("CheckedBox2").gameObject.SetActive(false);
		}
	}

	public void SetNameText(InputField originalField, string tileNameText, string textType)
	{
		string text = this.gc.nameDB.GetName(tileNameText, textType);
		if (originalField.name == "ProtectsPropertyAgent")
		{
			if (tileNameText != null)
			{
				if (tileNameText == "0")
				{
					text = this.gc.nameDB.GetName("NoButton", "Interface");
					goto IL_00CE;
				}
				if (tileNameText == "1")
				{
					text = this.gc.nameDB.GetName("Hateful", "Interface");
					goto IL_00CE;
				}
				if (tileNameText == "2")
				{
					text = this.gc.nameDB.GetName("Annoyed", "Interface");
					goto IL_00CE;
				}
			}
			text = string.Empty;
			IL_00CE:;
		}
		else if (originalField.name == "DirectionAgent" || originalField.name == "DirectionObject" || originalField.name == "DirectionFloor")
		{
			if (tileNameText != null)
			{
				if (tileNameText == "N")
				{
					text = this.gc.nameDB.GetName("North", "Interface");
					goto IL_025B;
				}
				if (tileNameText == "S")
				{
					text = this.gc.nameDB.GetName("South", "Interface");
					goto IL_025B;
				}
				if (tileNameText == "E")
				{
					text = this.gc.nameDB.GetName("East", "Interface");
					goto IL_025B;
				}
				if (tileNameText == "W")
				{
					text = this.gc.nameDB.GetName("West", "Interface");
					goto IL_025B;
				}
				if (tileNameText == "None")
				{
					text = this.gc.nameDB.GetName("None", "Interface");
					if (this.selectedTiles.Count > 1)
					{
						text = string.Empty;
					}
					goto IL_025B;
				}
			}
			text = this.gc.nameDB.GetName("None", "Interface");
			if (this.selectedTiles.Count > 1)
			{
				text = string.Empty;
			}
			IL_025B:;
		}
		else if (originalField.name == "TileNameChunk" || originalField.name == "TileNameChunkSelect")
		{
			text = tileNameText;
		}
		else if (originalField.name == "ChunkSpecialType")
		{
			text = this.gc.nameDB.GetName("ChunkType" + tileNameText, "Interface");
		}
		else if (originalField.name == "DefaultGoalAgent")
		{
			if (tileNameText == "None" || tileNameText == string.Empty)
			{
				text = this.gc.nameDB.GetName("GameChooses", "Interface");
			}
		}
		else if (originalField.name == "ExtraVarObject")
		{
			string text2 = this.tileNameObject.text;
			if (text2 != null)
			{
				if (!(text2 == "Door"))
				{
					if (!(text2 == "FlameGrate"))
					{
						if (!(text2 == "LaserEmitter"))
						{
							if (text2 == "Elevator")
							{
								if (tileNameText != null)
								{
									if (tileNameText == "0")
									{
										text = this.gc.nameDB.GetName("LevelStart", "Interface");
										goto IL_0789;
									}
									if (tileNameText == "1")
									{
										text = this.gc.nameDB.GetName("LevelEnd", "Interface");
										goto IL_0789;
									}
								}
								text = "-";
								IL_0789:;
							}
						}
						else
						{
							if (tileNameText != null)
							{
								if (tileNameText == "0")
								{
									text = this.gc.nameDB.GetName("Normal", "Interface");
									goto IL_070E;
								}
								if (tileNameText == "1")
								{
									text = this.gc.nameDB.GetName("WeaponDetector", "Interface");
									goto IL_070E;
								}
								if (tileNameText == "2")
								{
									text = this.gc.nameDB.GetName("Explosive", "Interface");
									goto IL_070E;
								}
								if (tileNameText == "3")
								{
									text = this.gc.nameDB.GetName("Alarm", "Interface");
									goto IL_070E;
								}
							}
							text = "-";
							IL_070E:;
						}
					}
					else
					{
						if (tileNameText != null)
						{
							if (tileNameText == "0")
							{
								text = this.gc.nameDB.GetName("Intermittent", "Interface");
								goto IL_0633;
							}
							if (tileNameText == "1")
							{
								text = this.gc.nameDB.GetName("Constant", "Interface");
								goto IL_0633;
							}
						}
						text = "-";
						IL_0633:;
					}
				}
				else
				{
					switch (tileNameText)
					{
					case "0":
						text = this.gc.nameDB.GetName("Normal", "Interface");
						goto IL_05B8;
					case "1":
						text = this.gc.nameDB.GetName("LockedMaterialRandom", "Interface");
						goto IL_05B8;
					case "8":
						text = this.gc.nameDB.GetName("LockedNormal", "Interface");
						goto IL_05B8;
					case "7":
						text = this.gc.nameDB.GetName("LockedSteel", "Interface");
						goto IL_05B8;
					case "2":
						text = this.gc.nameDB.GetName("DoorNoEntry", "Interface");
						goto IL_05B8;
					case "3":
						text = this.gc.nameDB.GetName("LockDetonatorNoRandom", "Interface");
						goto IL_05B8;
					case "4":
						text = this.gc.nameDB.GetName("DetonatorRandom", "Interface");
						goto IL_05B8;
					case "5":
						text = this.gc.nameDB.GetName("LockDetonator", "Interface");
						goto IL_05B8;
					case "9":
						text = this.gc.nameDB.GetName("Arena", "Interface");
						goto IL_05B8;
					case "10":
						text = this.gc.nameDB.GetName("PanicRoom", "Interface");
						goto IL_05B8;
					}
					text = "-";
					IL_05B8:;
				}
			}
		}
		if (text.Contains("E_"))
		{
			text = tileNameText;
		}
		originalField.transform.Find("NameText").GetComponent<Text>().text = text;
	}

	public void SetChunkName()
	{
		this.chunkName = this.chunkNameField.text;
	}

	public void SetLevelTitle()
	{
		this.levelTitle = this.levelTitleField.text;
	}

	public void SetChunkDescription()
	{
		this.chunkDescription = this.chunkDescriptionField.text;
	}

	public string GetTileName()
	{
		string text = string.Empty;
		string text2 = this.currentInterface;
		switch (text2)
		{
		case "Walls":
			text = this.tileNameWall.text;
			break;
		case "Floors":
			text = this.tileNameFloor.text;
			break;
		case "Objects":
			text = this.tileNameObject.text;
			break;
		case "Agents":
			text = this.tileNameAgent.text;
			break;
		case "Lights":
			text = this.tileNameLight.text;
			break;
		case "PatrolPoints":
			text = this.tileNamePatrolPoint.text;
			break;
		case "Items":
			text = this.tileNameItem.text;
			break;
		case "Level":
			text = this.tileNameChunkSelect.text;
			break;
		}
		return text;
	}

	public void SetTileName()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		text2 = this.GetTileName();
		text = text2;
		LevelEditorTile levelEditorTile = null;
		foreach (LevelEditorTile levelEditorTile2 in this.selectedTiles)
		{
			if (text2 != string.Empty)
			{
				levelEditorTile2.tileName = text;
			}
			this.SetTileImage(levelEditorTile2);
			levelEditorTile = levelEditorTile2;
		}
		if (levelEditorTile != null && !this.levelMode && !this.usingSquare)
		{
			levelEditorTile.tileMap.Build();
		}
	}

	public void SetSpawnChance()
	{
		int num = 0;
		string text = string.Empty;
		InputField inputField = null;
		string text2 = this.currentInterface;
		switch (text2)
		{
		case "Walls":
			inputField = this.spawnChanceWall;
			text = this.spawnChanceWall.text;
			break;
		case "Floors":
			inputField = this.spawnChanceFloor;
			text = this.spawnChanceFloor.text;
			break;
		case "Objects":
			inputField = this.spawnChanceObject;
			text = this.spawnChanceObject.text;
			break;
		case "Agents":
			inputField = this.spawnChanceAgent;
			text = this.spawnChanceAgent.text;
			break;
		case "Lights":
			inputField = this.spawnChanceLight;
			text = this.spawnChanceLight.text;
			break;
		case "PatrolPoints":
			inputField = this.spawnChancePatrolPoint;
			text = this.spawnChancePatrolPoint.text;
			break;
		case "Items":
			inputField = this.spawnChanceItem;
			text = this.spawnChanceItem.text;
			break;
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				inputField.text = "0";
			}
			else if (num > 100)
			{
				num = 100;
				inputField.text = "100";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.spawnChance = num;
			}
		}
	}

	public void SetSpawnChance2()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Agents")
			{
				text = this.spawnChance2Agent.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				this.spawnChance2Agent.text = "0";
			}
			else if (num > 100)
			{
				num = 100;
				this.spawnChance2Agent.text = "100";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.spawnChance2 = num;
			}
		}
	}

	public void SetSpawnChance3()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Agents")
			{
				text = this.spawnChance3Agent.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				this.spawnChance3Agent.text = "0";
			}
			else if (num > 100)
			{
				num = 100;
				this.spawnChance3Agent.text = "100";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.spawnChance3 = num;
			}
		}
	}

	public void SetOwnedByID()
	{
		int num = 0;
		string text = string.Empty;
		InputField inputField = null;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (!(text2 == "Walls"))
			{
				if (!(text2 == "Floors"))
				{
					if (!(text2 == "Objects"))
					{
						if (text2 == "Items")
						{
							inputField = this.ownedByIDItem;
							text = this.ownedByIDItem.text;
						}
					}
					else
					{
						inputField = this.ownedByIDObject;
						text = this.ownedByIDObject.text;
					}
				}
				else
				{
					inputField = this.ownedByIDFloor;
					text = this.ownedByIDFloor.text;
				}
			}
			else
			{
				inputField = this.ownedByIDWall;
				text = this.ownedByIDWall.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (this.currentInterface == "Floors")
			{
				if (num < 1)
				{
					num = 1;
					inputField.text = "1";
				}
			}
			else if (num < 0)
			{
				num = 0;
				inputField.text = "0";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.ownedByID = num;
			}
		}
	}

	public void SetOwnerID()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Agents")
			{
				text = this.ownerIDAgent.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				this.ownerIDAgent.text = "0";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.ownerID = num;
			}
		}
	}

	public void SetExtraVar()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (!(text2 == "Walls"))
			{
				if (!(text2 == "Floors"))
				{
					if (!(text2 == "Objects"))
					{
						if (text2 == "Agents")
						{
							text = this.extraVarAgent.text;
						}
					}
					else
					{
						text = this.extraVarObject.text;
					}
				}
				else
				{
					text = this.extraVarFloor.text;
				}
			}
			else
			{
				text = this.extraVarWall.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.extraVar = num;
			}
		}
	}

	public void SetExtraVarString()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (text2 == "None" && this.currentInterface == "Objects")
		{
			text2 = string.Empty;
		}
		else if (text2 == "Randomized" && this.currentInterface == "Agents")
		{
			text2 = string.Empty;
		}
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (!(text3 == "Objects"))
			{
				if (text3 == "Agents")
				{
					text2 = this.extraVarStringAgent.text;
				}
			}
			else
			{
				text2 = this.extraVarStringObject.text;
			}
		}
		text = text2;
		foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
		{
			levelEditorTile.extraVarString = text;
		}
	}

	public void SetExtraVarString2()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (text2 == "None" && this.currentInterface == "Objects")
		{
			text2 = string.Empty;
		}
		else if (text2 == "Randomized" && this.currentInterface == "Agents")
		{
			text2 = string.Empty;
		}
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (!(text3 == "Objects"))
			{
				if (text3 == "Agents")
				{
					text2 = this.extraVarString2Agent.text;
				}
			}
			else
			{
				text2 = this.extraVarString2Object.text;
			}
		}
		text = text2;
		foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
		{
			levelEditorTile.extraVarString2 = text;
		}
	}

	public void SetExtraVarString3()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (text2 == "None" && this.currentInterface == "Objects")
		{
			text2 = string.Empty;
		}
		else if (text2 == "Randomized" && this.currentInterface == "Agents")
		{
			text2 = string.Empty;
		}
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (!(text3 == "Objects"))
			{
				if (text3 == "Agents")
				{
					text2 = this.extraVarString3Agent.text;
				}
			}
			else
			{
				text2 = this.extraVarString3Object.text;
			}
		}
		text = text2;
		foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
		{
			levelEditorTile.extraVarString3 = text;
		}
	}

	public void SetExtraVarString4()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (text2 == "Randomized" && this.currentInterface == "Agents")
		{
			text2 = string.Empty;
		}
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (text3 == "Agents")
			{
				text2 = this.extraVarString4Agent.text;
			}
		}
		text = text2;
		foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
		{
			levelEditorTile.extraVarString4 = text;
		}
	}

	public void SetImportant()
	{
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (!(text2 == "Objects"))
			{
				if (text2 == "Agents")
				{
					text = this.importantAgent.text;
				}
			}
			else
			{
				text = this.importantObject.text;
			}
		}
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.important = num;
			}
		}
	}

	public void SetDirection()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (!(text3 == "Objects"))
			{
				if (!(text3 == "Agents"))
				{
					if (text3 == "Floors")
					{
						text2 = this.directionFloor.text;
					}
				}
				else
				{
					text2 = this.directionAgent.text;
				}
			}
			else
			{
				text2 = this.directionObject.text;
			}
		}
		if (text2 != string.Empty)
		{
			text = text2;
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				if (text == "None")
				{
					levelEditorTile.direction = string.Empty;
				}
				else
				{
					levelEditorTile.direction = text;
				}
			}
		}
	}

	public void SetOneOfEachScene()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (text3 == "Objects")
			{
				text2 = this.oneOfEachSceneObject.text;
			}
		}
		if (text2 != string.Empty)
		{
			text = text2;
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.oneOfEachScene = text;
			}
		}
	}

	public void SetMultipleInChunk()
	{
		int num = 0;
		string text = string.Empty;
		InputField inputField = null;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (!(text2 == "Walls"))
			{
				if (text2 == "Floors")
				{
					inputField = this.multipleInChunkFloor;
					text = this.multipleInChunkFloor.text;
				}
			}
			else
			{
				inputField = this.multipleInChunkWall;
				text = this.multipleInChunkWall.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				inputField.text = "0";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.multipleInChunk = num;
			}
		}
	}

	public void SetPrison()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Floors")
			{
				text = this.prisonFloor.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				this.prisonFloor.text = "0";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.prison = num;
			}
		}
	}

	public void SetFloorLayer()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Floors")
			{
				text = this.layerFloor.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				this.layerFloor.text = "0";
			}
			else if (num > 2)
			{
				num = 2;
				this.layerFloor.text = "2";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.floorLayer = num;
			}
		}
	}

	public void SetPatrolNum()
	{
		int num = 0;
		string text = string.Empty;
		InputField inputField = null;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (!(text2 == "PatrolPoints"))
			{
				if (text2 == "Agents")
				{
					inputField = this.patrolNumAgent;
					text = this.patrolNumAgent.text;
				}
			}
			else
			{
				inputField = this.patrolNumPatrolPoint;
				text = this.patrolNumPatrolPoint.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (this.currentInterface == "Agents")
			{
				if (num < 0)
				{
					num = 0;
					inputField.text = "0";
				}
			}
			else if (num < 1)
			{
				num = 1;
				inputField.text = "1";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.patrolNum = num;
			}
		}
	}

	public void SetPointNum()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "PatrolPoints")
			{
				text = this.pointNumPatrolPoint.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 1)
			{
				num = 1;
				this.pointNumPatrolPoint.text = "1";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.pointNum = num;
			}
		}
	}

	public void SetObjectCountNum()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Items")
			{
				text = this.objectCountItem.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 1)
			{
				num = 1;
				this.objectCountItem.text = "1";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.objectCount = num;
			}
		}
	}

	public void SetDefaultGoal()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (text3 == "Agents")
			{
				text2 = this.defaultGoalAgent.text;
			}
		}
		if (text2 != string.Empty)
		{
			text = text2;
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.defaultGoal = text;
			}
		}
	}

	public void SetProtectsProperty()
	{
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Agents")
			{
				text = this.protectsPropertyAgent.text;
			}
		}
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.protectsProperty = num;
			}
		}
	}

	public void SetLightSize()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Lights")
			{
				text = this.lightSizeLight.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 1)
			{
				num = 1;
				this.lightSizeLight.text = "1";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.lightSize = num;
			}
		}
	}

	public void SetLightSizeMedX()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Lights")
			{
				text = this.lightSizeMedXLight.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				this.lightSizeMedXLight.text = "0";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.lightSizeMedX = num;
			}
		}
	}

	public void SetLightSizeMedY()
	{
		int num = 0;
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Lights")
			{
				text = this.lightSizeMedYLight.text;
			}
		}
		if (text != string.Empty)
		{
			try
			{
				num = int.Parse(text);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
				this.lightSizeMedYLight.text = "0";
			}
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.lightSizeMedY = num;
			}
		}
	}

	public void SetOnlyFull()
	{
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Lights")
			{
				text = this.onlyFullLight.text;
			}
		}
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.onlyFull = num;
			}
		}
	}

	public void SetOnlyMed()
	{
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (text2 == "Lights")
			{
				text = this.onlyMedLight.text;
			}
		}
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.onlyMed = num;
			}
		}
	}

	public void SetScenarioChunk()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (text3 == "Agents")
			{
				text2 = this.scenarioChunkAgent.text;
			}
		}
		if (text2 != string.Empty)
		{
			text = text2;
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.scenarioChunk = text;
			}
		}
	}

	public void SetScenarioChoice()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = this.currentInterface;
		if (text3 != null)
		{
			if (text3 == "Agents")
			{
				text2 = this.scenarioChoiceAgent.text;
			}
		}
		if (text2 != string.Empty)
		{
			text = text2;
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.scenarioChoice = text;
			}
		}
	}

	public void SetRotation()
	{
		string text = this.rotationChunk.text;
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
			}
		}
	}

	public void SetDirectionX()
	{
		string text = this.directionXChunk.text;
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
			}
		}
	}

	public void SetDirectionY()
	{
		string text = this.directionYChunk.text;
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
			}
		}
	}

	public void SetQuest()
	{
		string text = string.Empty;
		string text2 = this.specificQuestChunk.text;
		text = text2;
		if (text == "None")
		{
			text = string.Empty;
		}
		foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
		{
			levelEditorTile.specificQuest = text;
		}
		this.ClearQuests();
		this.SetQuests();
	}

	public void ClearQuest(LevelEditorTile myTile)
	{
		myTile.specificQuest = string.Empty;
		this.ClearQuests();
		this.SetQuests();
	}

	public void SetQuests()
	{
		foreach (LevelEditorTile levelEditorTile in this.chunkTiles)
		{
			if (levelEditorTile.specificQuest != string.Empty)
			{
				int num = (int)levelEditorTile.posX;
				int num2 = (int)levelEditorTile.posY;
				int num3 = levelEditorTile.chunkShape;
				int rotation = levelEditorTile.rotation;
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.questSelectionBox, this.gc.worldSpaceGUI.transform);
				this.questSelectionBoxes.Add(gameObject);
				if (num3 != 5 && num3 != 6)
				{
					gameObject.transform.localScale = new Vector2(16f, 16f);
					gameObject.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 0.64f);
					gameObject.transform.position = new Vector2(5f + (float)num * 10.2f, 5f + (float)num2 * 10.2f);
				}
				else if (num3 == 5)
				{
					if (rotation == 0)
					{
						gameObject.transform.localScale = new Vector2(16f, 16f);
						gameObject.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 1.28f);
						gameObject.transform.position = new Vector2(5f + (float)num * 10.2f, 10.2f + (float)num2 * 10.2f);
					}
					else
					{
						gameObject.transform.localScale = new Vector2(16f, 16f);
						gameObject.GetComponent<SpriteRenderer>().size = new Vector2(1.28f, 0.64f);
						gameObject.transform.position = new Vector2(10.2f + (float)num * 10.2f, 5f + (float)num2 * 10.2f);
					}
				}
				else if (num3 == 6)
				{
					gameObject.transform.localScale = new Vector2(16f, 16f);
					gameObject.GetComponent<SpriteRenderer>().size = new Vector2(1.28f, 1.28f);
					gameObject.transform.position = new Vector2(10.2f + (float)num * 10.2f, 10.2f + (float)num2 * 10.2f);
				}
			}
		}
	}

	public void ClearQuests()
	{
		foreach (GameObject gameObject in this.questSelectionBoxes)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.questSelectionBoxes.Clear();
	}

	public bool CompareTiles(LevelEditorTile tile1, LevelEditorTile tile2)
	{
		return tile1.tileFilled == tile2.tileFilled && tile1.tileType == tile2.tileType && tile1.tileName == tile2.tileName && tile1.spawnChance == tile2.spawnChance && tile1.spawnChance2 == tile2.spawnChance2 && tile1.spawnChance3 == tile2.spawnChance3 && tile1.important == tile2.important && tile1.ownedByID == tile2.ownedByID && tile1.ownerID == tile2.ownerID && tile1.extraVar == tile2.extraVar && tile1.extraVarString == tile2.extraVarString && tile1.extraVarString2 == tile2.extraVarString2 && tile1.extraVarString3 == tile2.extraVarString3 && tile1.extraVarString4 == tile2.extraVarString4 && tile1.multipleInChunk == tile2.multipleInChunk && tile1.prison == tile2.prison && tile1.floorLayer == tile2.floorLayer && tile1.protectsProperty == tile2.protectsProperty && tile1.patrolNum == tile2.patrolNum && tile1.pointNum == tile2.pointNum && tile1.objectCount == tile2.objectCount && tile1.oneOfEachScene == tile2.oneOfEachScene && tile1.direction == tile2.direction && tile1.defaultGoal == tile2.defaultGoal && tile1.lightSize == tile2.lightSize && tile1.lightSizeMedX == tile2.lightSizeMedX && tile1.lightSizeMedY == tile2.lightSizeMedY && tile1.onlyFull == tile2.onlyFull && tile1.onlyMed == tile2.onlyMed && tile1.rotation == tile2.rotation && tile1.directionX == tile2.directionX && tile1.directionY == tile2.directionY && tile1.specificQuest == tile2.specificQuest && tile1.scenarioChunk == tile2.scenarioChunk && tile1.scenarioChoice == tile2.scenarioChoice;
	}

	public void SaveFilesToPrefab()
	{
		this.chunkLoadBasic = GameObject.Find("ChunkLoadBasic").GetComponent<ChunkLoadBasic>();
		string persistentDataPath = Application.persistentDataPath;
		if (!Directory.Exists(persistentDataPath + "/Chunks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(persistentDataPath + "/Chunks/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(persistentDataPath + "/Chunks/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<ChunkData> list = new List<ChunkData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text = files[num].Name.ToString();
			if (!text.Contains("Backup") && File.Exists(persistentDataPath + "/Chunks/" + text))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(persistentDataPath + "/Chunks/" + text, FileMode.Open);
					list.Add((ChunkData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load chunks data: " + text);
				}
			}
			num++;
		}
		for (int i = 0; i < list.Count; i++)
		{
			ChunkData chunkData = list[i];
			bool flag = false;
			for (int j = 0; j < this.chunkLoadBasic.chunkListBasic.Count; j++)
			{
				ChunkData chunkData2 = this.chunkLoadBasic.chunkListBasic[j];
				if (chunkData.chunkName == chunkData2.chunkName)
				{
					this.chunkLoadBasic.chunkListBasic[j] = chunkData;
					flag = true;
					Debug.Log("MODIFIED: " + chunkData.chunkName);
					break;
				}
			}
			if (!flag)
			{
				for (int k = 0; k < this.chunkLoadBasic.chunkListBasic2.Count; k++)
				{
					ChunkData chunkData3 = this.chunkLoadBasic.chunkListBasic2[k];
					if (chunkData.chunkName == chunkData3.chunkName)
					{
						this.chunkLoadBasic.chunkListBasic2[k] = chunkData;
						flag = true;
						Debug.Log("MODIFIED2: " + chunkData.chunkName);
						break;
					}
				}
			}
			if (!flag)
			{
				for (int l = 0; l < this.chunkLoadBasic.chunkListBasicTemp.Count; l++)
				{
					ChunkData chunkData4 = this.chunkLoadBasic.chunkListBasicTemp[l];
					if (chunkData.chunkName == chunkData4.chunkName)
					{
						this.chunkLoadBasic.chunkListBasicTemp[l] = chunkData;
						flag = true;
						Debug.Log("MODIFIED3: " + chunkData.chunkName);
						break;
					}
				}
			}
			if (!flag)
			{
				this.chunkLoadBasic.chunkListBasic2.Add(chunkData);
				Debug.Log("ADDED: " + chunkData.chunkName);
			}
		}
	}

	public bool CheckCanSave()
	{
		if (!this.levelMode && !this.campaignMode && !this.chunkPacksMode)
		{
			if (this.ChunkNameUsed(this.chunkNameField.text))
			{
				this.OpenNotification("FileNameCantBeUsed");
				return false;
			}
		}
		else if (this.levelMode && this.LevelNameUsed(this.chunkNameField.text))
		{
			this.OpenNotification("FileNameCantBeUsed");
			return false;
		}
		if (this.chunkNameField.text == string.Empty || this.chunkNameField.text == null)
		{
			this.OpenNotification("NeedFileName");
		}
		else if (this.campaignMode && !this.CanSaveCampaign())
		{
			this.OpenNotification("NeedCampaignLevel");
		}
		else if (this.levelMode && !this.CanSaveLevel())
		{
			this.OpenNotification("NeedElevator");
		}
		else
		{
			if (!this.chunkPacksMode || this.CanSaveChunkPack())
			{
				return true;
			}
			this.OpenNotification("NeedChunk");
		}
		return false;
	}

	public void PressedSave()
	{
		if (this.CheckCanSave())
		{
			this.OpenYesNoSelection("Save");
		}
	}

	public void PressedSave2()
	{
		if (this.campaignMode)
		{
			this.SaveCampaign(true);
		}
		else if (this.levelMode)
		{
			this.SaveLevel(true);
		}
		else if (this.chunkPacksMode)
		{
			this.SaveChunkPack(true);
		}
		else
		{
			this.SaveChunkData(true, false);
		}
	}

	public bool CanSaveCampaign()
	{
		bool flag = false;
		foreach (string text in this.curLevelNameList)
		{
			if (text != string.Empty && text != "None")
			{
				flag = true;
				break;
			}
		}
		return flag;
	}

	public bool CanSaveLevel()
	{
		if (this.curRandomizeLevelContent)
		{
			return true;
		}
		for (int i = 0; i < this.objectTiles.Count; i++)
		{
			if (this.objectTiles[i].tileFilled && this.objectTiles[i].tileName == "Elevator" && this.objectTiles[i].extraVar == 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanSaveChunkPack()
	{
		return this.curChunkPackList.Count != 0;
	}

	public void SaveCampaign(bool saveToFile)
	{
		CampaignData campaignData = new CampaignData();
		campaignData.campaignName = this.chunkNameField.text;
		if (campaignData.campaignName == string.Empty)
		{
			campaignData.campaignName = "TestDataCampaign";
		}
		campaignData.campaignDescription = string.Empty;
		campaignData.numLevels = 0;
		List<string> list = new List<string>();
		bool flag = false;
		foreach (string text in this.curLevelNameList)
		{
			if (text != string.Empty && text != "None")
			{
				list.Add(text);
			}
			if (text == "Random" && !flag)
			{
				flag = true;
				bool flag2 = true;
				foreach (LevelData levelData in this.curLevelList)
				{
					if (levelData.levelName == "Random")
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					LevelData levelData2 = new LevelData();
					levelData2.levelName = "Random";
					this.curLevelList.Add(levelData2);
				}
			}
		}
		campaignData.levelNameList = list;
		campaignData.levelList = this.curLevelList;
		try
		{
			campaignData.chunkPackToCampaignList = this.curChunkPackToCampaignList;
		}
		catch
		{
		}
		campaignData.mutatorList = this.curCampaignMutatorList;
		campaignData.character = this.curCampaignCharacter;
		campaignData.character2 = this.curCampaignCharacter2;
		campaignData.character3 = this.curCampaignCharacter3;
		campaignData.character4 = this.curCampaignCharacter4;
		campaignData.customCharacterData = this.curCustomCharacterData;
		campaignData.customCharacterData2 = this.curCustomCharacterData2;
		campaignData.customCharacterData3 = this.curCustomCharacterData3;
		campaignData.customCharacterData4 = this.curCustomCharacterData4;
		campaignData.publishedFileID = this.curPublishedFileID;
		campaignData.publishedFileName = this.curPublishedFileName;
		try
		{
			campaignData.useOnlyChunkPacks = this.curUseOnlyChunkPacks;
		}
		catch
		{
		}
		if (saveToFile)
		{
			this.curVersionNum++;
			campaignData.versionNum = this.curVersionNum;
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text2 + "/Campaigns/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text2 + "/Campaigns/");
			}
			if (!Directory.Exists(text2 + "/Campaigns/"))
			{
				Debug.LogError("Could not create directory");
				return;
			}
			if (!Directory.Exists(text2 + "/Campaigns/" + campaignData.campaignName + "/"))
			{
				DirectoryInfo directoryInfo2 = Directory.CreateDirectory(text2 + "/Campaigns/" + campaignData.campaignName + "/");
				if (!Directory.Exists(text2 + "/Campaigns/" + campaignData.campaignName + "/"))
				{
					Debug.LogError("Could not create directory");
					return;
				}
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream;
			if (!File.Exists(string.Concat(new string[] { text2, "/Campaigns/", campaignData.campaignName, "/", campaignData.campaignName, ".dat" })))
			{
				fileStream = File.Create(string.Concat(new string[] { text2, "/Campaigns/", campaignData.campaignName, "/", campaignData.campaignName, ".dat" }));
			}
			else
			{
				fileStream = File.Create(string.Concat(new string[] { text2, "/Campaigns/", campaignData.campaignName, "/", campaignData.campaignName, ".dat" }));
			}
			binaryFormatter.Serialize(fileStream, campaignData);
			fileStream.Close();
		}
		else
		{
			this.gc.loadLevel.customCampaign = campaignData;
		}
	}

	public LevelData SaveLevel(bool saveToFile)
	{
		Debug.Log("CHUNKS:");
		for (int i = 0; i < this.chunkDataLevelList.Count; i++)
		{
			Debug.Log(this.chunkDataLevelList[i].chunkName);
		}
		for (int j = 0; j < this.chunkTiles.Count; j++)
		{
			if (this.chunkTiles[j].tileFilled)
			{
				Debug.Log(string.Concat(new object[]
				{
					"SAVE FILLED: ",
					this.chunkTiles[j].posX,
					" - ",
					this.chunkTiles[j].posY,
					" - ",
					this.chunkTiles[j].directionX
				}));
			}
		}
		LevelData levelData = new LevelData();
		levelData.levelName = this.chunkNameField.text;
		levelData.levelTitle = this.levelTitleField.text;
		if (levelData.levelName == string.Empty)
		{
			levelData.levelName = "TestData";
		}
		List<LevelEditorTileChunk> list = new List<LevelEditorTileChunk>();
		foreach (LevelEditorTile levelEditorTile in this.chunkTiles)
		{
			LevelEditorTileChunk levelEditorTileChunk = new LevelEditorTileChunk();
			levelEditorTileChunk.tileName = levelEditorTile.tileName;
			levelEditorTileChunk.chunkID = levelEditorTile.chunkID;
			levelEditorTileChunk.rotation = levelEditorTile.rotation;
			levelEditorTileChunk.directionX = levelEditorTile.directionX;
			levelEditorTileChunk.directionY = levelEditorTile.directionY;
			levelEditorTileChunk.specificQuest = levelEditorTile.specificQuest;
			levelEditorTileChunk.chunkMainTile = levelEditorTile.chunkMainTile;
			levelEditorTileChunk.chunkShape = levelEditorTile.chunkShape;
			try
			{
				levelEditorTileChunk.description = levelEditorTile.description;
			}
			catch
			{
			}
			levelEditorTileChunk.posX = levelEditorTile.posX;
			levelEditorTileChunk.posY = levelEditorTile.posY;
			levelEditorTileChunk.tileFilled = levelEditorTile.tileFilled;
			list.Add(levelEditorTileChunk);
		}
		levelData.chunkTiles = list;
		List<ChunkData> list2 = new List<ChunkData>();
		for (int k = 0; k < this.chunkDataLevelList.Count; k++)
		{
			if (!this.ChunkNameUsed(this.chunkDataLevelList[k].chunkName))
			{
				list2.Add(this.chunkDataLevelList[k]);
			}
		}
		levelData.chunkList = list2;
		levelData.levelFeatures = this.curLevelFeatures;
		levelData.levelMutators = this.curLevelMutators;
		levelData.levelDisaster = this.curLevelDisaster;
		if (this.curLevelMusic == string.Empty)
		{
			this.curLevelMusic = "None";
		}
		levelData.levelDifficulty = this.curLevelDifficulty;
		levelData.randomizeLevelContent = this.curRandomizeLevelContent;
		levelData.randomizeQuests = this.curRandomizeQuests;
		levelData.allowTeleport = this.curAllowTeleport;
		levelData.levelMusic = this.curLevelMusic;
		levelData.levelTheme = this.curLevelTheme;
		if (saveToFile)
		{
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text + "/Levels/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Levels/");
			}
			if (!Directory.Exists(text + "/Levels/"))
			{
				Debug.LogError("Could not create directory");
				return null;
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream;
			if (!File.Exists(text + "/Levels/" + levelData.levelName + ".dat"))
			{
				fileStream = File.Create(text + "/Levels/" + levelData.levelName + ".dat");
			}
			else
			{
				fileStream = File.Create(text + "/Levels/" + levelData.levelName + ".dat");
			}
			binaryFormatter.Serialize(fileStream, levelData);
			fileStream.Close();
		}
		else
		{
			this.gc.loadLevel.customLevel = levelData;
		}
		return levelData;
	}

	public ChunkData SaveChunkData(bool saveToFile, bool saveToPrefab)
	{
		ChunkData chunkData = new ChunkData();
		chunkData.chunkName = this.chunkName;
		if (this.chunkName == string.Empty)
		{
			chunkData.chunkName = "TestData";
		}
		chunkData.shape = this.chunkShape;
		chunkData.description = this.chunkDescription;
		chunkData.userCreated = true;
		chunkData.functionType = string.Empty;
		int num = 16;
		int num2 = 16;
		int num3 = 16;
		int num4 = 480;
		int num5 = 480;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		if (this.chunkShape == 5)
		{
			num = 16;
			num2 = 32;
			num3 = 16;
			num5 *= 2;
			num7 = 1;
			num9 = -1;
		}
		else if (this.chunkShape == 6)
		{
			num = 32;
			num2 = 32;
			num3 = 32;
			num4 *= 2;
			num5 *= 2;
			num6 = 1;
			num7 = 1;
			num8 = -1;
			num9 = -1;
		}
		int num10 = num * num2;
		foreach (LevelEditorTile levelEditorTile in this.levelEditorTiles)
		{
			levelEditorTile.groupNum = 0;
		}
		for (int i = 0; i < 4; i++)
		{
			List<LevelEditorTile> list = new List<LevelEditorTile>();
			switch (i)
			{
			case 0:
				list = this.wallTiles;
				break;
			case 1:
				list = this.floorTiles;
				break;
			case 2:
				list = this.floorTiles2;
				break;
			case 3:
				list = this.floorTiles3;
				break;
			}
			int num11 = 0;
			bool flag = true;
			int num12 = 0;
			while (flag && num12 < 500)
			{
				bool flag2 = false;
				LevelEditorTile levelEditorTile2 = null;
				float num13 = 0f;
				foreach (LevelEditorTile levelEditorTile3 in list)
				{
					if (!flag2 && levelEditorTile3.groupNum == 0 && (levelEditorTile3.tileName != string.Empty || levelEditorTile3.tileType == "PatrolPoints") && levelEditorTile3.tileFilled)
					{
						levelEditorTile2 = levelEditorTile3;
						num13 = levelEditorTile3.posX;
						flag2 = true;
						num11++;
						levelEditorTile3.groupNum = num11;
						break;
					}
				}
				if (flag2)
				{
					int num14 = 1;
					int num15 = 1;
					int num16 = 0;
					for (int j = levelEditorTile2.totalNum + 1; j < num10; j++)
					{
						LevelEditorTile levelEditorTile4 = list[j];
						if (levelEditorTile4.posY != levelEditorTile2.posY || levelEditorTile4.groupNum != 0)
						{
							num16 = j;
							break;
						}
						if (!this.CompareTiles(levelEditorTile4, levelEditorTile2))
						{
							num16 = j;
							break;
						}
						levelEditorTile4.groupNum = num11;
						num14++;
						num13 += 1f;
					}
					int num17 = levelEditorTile2.totalNum;
					int num18 = num16;
					float num19 = levelEditorTile2.posY;
					bool flag3 = true;
					int num20 = 0;
					while (flag3 && num20 < 100)
					{
						num17 += num3;
						num18 += num3;
						if (num17 < num10)
						{
							for (int k = num17; k < num18; k++)
							{
								LevelEditorTile levelEditorTile5 = list[k];
								if (!this.CompareTiles(levelEditorTile5, levelEditorTile2) || levelEditorTile5.groupNum != 0)
								{
									flag3 = false;
									break;
								}
							}
						}
						else
						{
							flag3 = false;
						}
						if (flag3)
						{
							for (int l = num17; l < num18; l++)
							{
								LevelEditorTile levelEditorTile6 = list[l];
								levelEditorTile6.groupNum = num11;
							}
							num15++;
							num19 += 1f;
						}
						num20++;
					}
					SpawnerBasic spawnerBasic = new SpawnerBasic();
					spawnerBasic = this.FillSpawner(spawnerBasic, levelEditorTile2);
					spawnerBasic.simplePosX = (levelEditorTile2.posX + num13) / 2f;
					spawnerBasic.simplePosY = (levelEditorTile2.posY + num19) / 2f;
					spawnerBasic.myPosX = spawnerBasic.simplePosX * 64f - (float)num4 + (float)num8;
					spawnerBasic.myPosY = spawnerBasic.simplePosY * 64f - (float)num5 + (float)num9;
					spawnerBasic.myScaleX = (float)num14;
					spawnerBasic.myScaleY = (float)num15;
					spawnerBasic.leftPos = (int)levelEditorTile2.posX;
					spawnerBasic.rightPos = (int)num13;
					spawnerBasic.topPos = (int)levelEditorTile2.posY;
					spawnerBasic.bottomPos = (int)num19;
					chunkData.spawnerList.Add(spawnerBasic);
				}
				else
				{
					flag = false;
				}
				num12++;
			}
		}
		foreach (LevelEditorTile levelEditorTile7 in this.levelEditorTiles)
		{
			if (levelEditorTile7.tileType != "Walls" && levelEditorTile7.tileType != "Floors" && (levelEditorTile7.tileName != string.Empty || levelEditorTile7.tileType == "PatrolPoints") && levelEditorTile7.tileFilled)
			{
				SpawnerBasic spawnerBasic2 = new SpawnerBasic();
				spawnerBasic2 = this.FillSpawner(spawnerBasic2, levelEditorTile7);
				spawnerBasic2.myPosX = (spawnerBasic2.simplePosX + (float)num6 + (float)(num8 * 2)) * 64f / 2f - (float)num4;
				spawnerBasic2.myPosY = (spawnerBasic2.simplePosY + (float)num7 + (float)(num9 * 2)) * 64f / 2f - (float)num5;
				chunkData.spawnerList.Add(spawnerBasic2);
			}
		}
		for (int m = 0; m < this.customCharacterList.Count; m++)
		{
			for (int n = 0; n < chunkData.spawnerList.Count; n++)
			{
				if (this.customCharacterList[m].characterName == chunkData.spawnerList[n].spawnerName)
				{
					chunkData.customCharacterList.Add(this.customCharacterList[m]);
				}
			}
		}
		if (!saveToFile)
		{
			if (saveToPrefab)
			{
				bool flag4 = false;
				for (int num21 = 0; num21 < this.chunkLoadBasic.chunkListBasic2.Count; num21++)
				{
					if (this.chunkLoadBasic.chunkListBasic2[num21].chunkName == chunkData.chunkName)
					{
						this.chunkLoadBasic.chunkListBasic2[num21] = chunkData;
						flag4 = true;
						break;
					}
				}
				if (!flag4)
				{
					this.chunkLoadBasic.chunkListBasic2.Add(chunkData);
				}
			}
			else
			{
				bool flag5 = false;
				for (int num22 = 0; num22 < this.chunkLoadBasic.chunkListBasicTemp.Count; num22++)
				{
					if (this.chunkLoadBasic.chunkListBasicTemp[num22].chunkName == chunkData.chunkName)
					{
						this.chunkLoadBasic.chunkListBasicTemp[num22] = chunkData;
						flag5 = true;
						break;
					}
				}
				if (!flag5)
				{
					this.chunkLoadBasic.chunkListBasicTemp.Add(chunkData);
				}
			}
		}
		else
		{
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text + "/Chunks/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
			}
			if (!Directory.Exists(text + "/Chunks/"))
			{
				Debug.LogError("Could not create directory");
				return null;
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream;
			if (!File.Exists(text + "/Chunks/" + chunkData.chunkName + ".dat"))
			{
				fileStream = File.Create(text + "/Chunks/" + chunkData.chunkName + ".dat");
			}
			else
			{
				fileStream = File.Create(text + "/Chunks/" + chunkData.chunkName + ".dat");
			}
			binaryFormatter.Serialize(fileStream, chunkData);
			fileStream.Close();
		}
		return chunkData;
	}

	public ChunkPackData SaveChunkPack(bool saveToFile)
	{
		ChunkPackData chunkPackData = new ChunkPackData();
		chunkPackData.chunkPackName = this.chunkNameField.text;
		if (chunkPackData.chunkPackName == string.Empty)
		{
			chunkPackData.chunkPackName = "TestDataChunkPack";
		}
		chunkPackData.chunkPackDescription = string.Empty;
		chunkPackData.chunkList = this.curChunkPackList;
		chunkPackData.publishedFileID = this.curPublishedFileID;
		chunkPackData.publishedFileName = this.curPublishedFileName;
		this.curVersionNum++;
		chunkPackData.versionNum = this.curVersionNum;
		if (saveToFile)
		{
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text + "/ChunkPacks/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/ChunkPacks/");
			}
			if (!Directory.Exists(text + "/ChunkPacks/"))
			{
				Debug.LogError("Could not create directory");
				return null;
			}
			if (!Directory.Exists(text + "/ChunkPacks/" + chunkPackData.chunkPackName + "/"))
			{
				DirectoryInfo directoryInfo2 = Directory.CreateDirectory(text + "/ChunkPacks/" + chunkPackData.chunkPackName + "/");
				if (!Directory.Exists(text + "/ChunkPacks/" + chunkPackData.chunkPackName + "/"))
				{
					Debug.LogError("Could not create directory");
					return null;
				}
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream;
			if (!File.Exists(string.Concat(new string[] { text, "/ChunkPacks/", chunkPackData.chunkPackName, "/", chunkPackData.chunkPackName, ".dat" })))
			{
				fileStream = File.Create(string.Concat(new string[] { text, "/ChunkPacks/", chunkPackData.chunkPackName, "/", chunkPackData.chunkPackName, ".dat" }));
			}
			else
			{
				fileStream = File.Create(string.Concat(new string[] { text, "/ChunkPacks/", chunkPackData.chunkPackName, "/", chunkPackData.chunkPackName, ".dat" }));
			}
			binaryFormatter.Serialize(fileStream, chunkPackData);
			fileStream.Close();
		}
		return chunkPackData;
	}

	public SpawnerBasic FillSpawner(SpawnerBasic mySpawner, LevelEditorTile myTile)
	{
		mySpawner.spawnerName = myTile.tileName;
		mySpawner.levelEditorSpawner = true;
		mySpawner.totalNum = myTile.totalNum;
		mySpawner.simplePosX = myTile.posX;
		mySpawner.simplePosY = myTile.posY;
		mySpawner.myScaleX = 1f;
		mySpawner.myScaleY = 1f;
		mySpawner.spawnChance = myTile.spawnChance;
		mySpawner.spawnChance2 = myTile.spawnChance2;
		mySpawner.spawnChance3 = myTile.spawnChance3;
		if (myTile.important == 1)
		{
			mySpawner.important = true;
		}
		else
		{
			mySpawner.important = false;
		}
		mySpawner.ownerID = myTile.ownerID;
		mySpawner.ownedByID = myTile.ownedByID;
		mySpawner.extraVar = myTile.extraVar;
		try
		{
			mySpawner.extraVarString = myTile.extraVarString;
			mySpawner.extraVarString2 = myTile.extraVarString2;
			mySpawner.extraVarString3 = myTile.extraVarString3;
			mySpawner.extraVarString4 = myTile.extraVarString4;
		}
		catch
		{
		}
		mySpawner.multipleInChunk = myTile.multipleInChunk;
		mySpawner.prison = myTile.prison;
		mySpawner.floorLayer = myTile.floorLayer;
		mySpawner.protectsProperty = myTile.protectsProperty;
		mySpawner.patrolNum = myTile.patrolNum;
		mySpawner.pointNum = myTile.pointNum;
		try
		{
			mySpawner.itemCount = myTile.objectCount;
		}
		catch
		{
		}
		mySpawner.oneOfEachScene = myTile.oneOfEachScene;
		mySpawner.direction = myTile.direction;
		mySpawner.defaultGoal = myTile.defaultGoal;
		mySpawner.lightSize = myTile.lightSize;
		mySpawner.lightSizeMedX = myTile.lightSizeMedX;
		mySpawner.lightSizeMedY = myTile.lightSizeMedY;
		if (myTile.onlyFull == 1)
		{
			mySpawner.onlyFull = true;
		}
		else
		{
			mySpawner.onlyFull = false;
		}
		if (myTile.onlyMed == 1)
		{
			mySpawner.onlyMed = true;
		}
		else
		{
			mySpawner.onlyMed = false;
		}
		string tileType = myTile.tileType;
		switch (tileType)
		{
		case "Walls":
			mySpawner.spawnerType = "Wall";
			break;
		case "Floors":
			mySpawner.spawnerType = "Floor";
			break;
		case "Objects":
			mySpawner.spawnerType = "Object";
			break;
		case "Agents":
			mySpawner.spawnerType = "Agent";
			break;
		case "Lights":
			mySpawner.spawnerType = "Light";
			break;
		case "PatrolPoints":
			mySpawner.spawnerType = "PatrolPoint";
			break;
		case "Items":
			mySpawner.spawnerType = "Item";
			break;
		}
		return mySpawner;
	}

	public void LoadFromPrefab(string myChunkName)
	{
		List<ChunkData> list = new List<ChunkData>();
		foreach (ChunkData chunkData in this.chunkLoadBasic.chunkListBasic)
		{
			list.Add(chunkData);
		}
		foreach (ChunkData chunkData2 in this.chunkLoadBasic.chunkListBasic2)
		{
			list.Add(chunkData2);
		}
		foreach (ChunkData chunkData3 in this.chunkLoadBasic.chunkListBasicTemp)
		{
			list.Add(chunkData3);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].chunkName == myChunkName)
			{
				this.LoadChunkData(list[i], 0, 0, true, null);
				this.SetInitialCameraPos();
				break;
			}
		}
	}

	public void PressedNewButton()
	{
		this.loadingPrefab = false;
		if (this.campaignMode)
		{
			this.OpenYesNoSelection("NewCampaign");
		}
		else if (this.levelMode)
		{
			this.OpenYesNoSelection("NewLevel");
		}
		else if (this.chunkPacksMode)
		{
			this.OpenYesNoSelection("NewChunkPack");
		}
		else
		{
			this.OpenYesNoSelection("NewChunk");
		}
	}

	public void PressedLoad()
	{
		this.loadingPrefab = false;
		if (this.campaignMode)
		{
			this.scrollingMenuType = "LoadCampaigns";
			this.OpenLoadCampaign();
		}
		else if (this.levelMode)
		{
			this.scrollingMenuType = "LoadLevels";
			this.OpenLoadLevel();
		}
		else if (this.chunkPacksMode)
		{
			this.scrollingMenuType = "LoadChunkPacks";
			this.OpenLoadChunkPack();
		}
		else
		{
			this.scrollingMenuType = "LoadFile";
			this.CreateLoadList();
		}
	}

	public void PressedLoadPrefab()
	{
		this.loadingPrefab = true;
		if (!this.levelMode && !this.campaignMode && !this.chunkPacksMode)
		{
			this.scrollingMenuType = "LoadPrefab";
			this.CreateLoadListPrefab();
		}
	}

	public void PressedLoadObjects()
	{
		this.scrollingMenuType = "LoadObject";
		this.CreateObjectList();
	}

	public void PressedLoadAgents()
	{
		this.scrollingMenuType = "LoadAgent";
		this.CreateAgentList();
	}

	public void PressedLoadItems()
	{
		this.scrollingMenuType = "LoadItem";
		this.CreateItemList();
	}

	public void PressedLoadWalls()
	{
		this.scrollingMenuType = "LoadWall";
		this.CreateWallList();
	}

	public void PressedLoadFloors()
	{
		this.scrollingMenuType = "LoadFloor";
		this.CreateFloorList();
	}

	public void PressedLoadLights()
	{
		this.scrollingMenuType = "LoadLight";
		this.CreateLightList();
	}

	public void PressedLoadChunksPrefab()
	{
		this.scrollingMenuType = "LoadChunksPrefab";
		this.CreateLoadListPrefab();
	}

	public void PressedLoadChunksFile()
	{
		this.scrollingMenuType = "LoadChunksFile";
		this.CreateLoadList();
	}

	public void PressedLoadLevels()
	{
		this.scrollingMenuType = "LoadLevels";
		this.OpenLoadLevel();
	}

	public void PressedLoadCampaignStack()
	{
		this.scrollingMenuType = "LoadCampaignStack";
		this.CreateCampaignStack();
	}

	public void PressedLoadLevelListCampaign()
	{
		this.scrollingMenuType = "LoadLevelListCampaign";
		this.OpenLoadLevelListCampaign();
	}

	public void PressedLoadChunkPackChunks()
	{
		this.scrollingMenuType = "LoadChunkPackChunks";
		this.CreateLoadList();
	}

	public void PressedLoadCampaigns()
	{
		this.scrollingMenuType = "LoadCampaigns";
		this.OpenLoadCampaign();
	}

	public void PressedLoadDownloads()
	{
		if (this.campaignMode)
		{
			this.scrollingMenuType = "LoadCampaignDownloads";
			this.OpenLoadCampaign();
		}
		else
		{
			this.scrollingMenuType = "LoadChunkPackDownloads";
			this.OpenLoadChunkPack();
		}
	}

	public void PressedLoadChunkPackDownloads()
	{
		this.scrollingMenuType = "LoadChunkPackDownloads";
		this.OpenLoadChunkPack();
	}

	public void PressedLoadLevelFeatures()
	{
		this.scrollingMenuType = "LoadLevelFeatures";
		this.CreateLevelFeatureList();
	}

	public void PressedLoadLevelThemes()
	{
		this.scrollingMenuType = "LoadLevelThemes";
		this.CreateLevelThemeList();
	}

	public void PressedLoadLevelThemesChunk()
	{
		this.scrollingMenuType = "LoadLevelThemesChunk";
		this.CreateLevelThemeList();
	}

	public void PressedLoadDisasters()
	{
		this.scrollingMenuType = "LoadDisasters";
		this.CreateDisasterList();
	}

	public void PressedLoadMusic()
	{
		this.scrollingMenuType = "LoadMusic";
		this.CreateMusicList();
	}

	public void PressedLoadDifficulty()
	{
		this.scrollingMenuType = "LoadDifficulty";
		this.CreateDifficultyList();
	}

	public void PressedLoadQuests()
	{
		this.scrollingMenuType = "LoadQuests";
		this.CreateQuestList();
	}

	public void PressedRandomizeLevelContentList()
	{
		this.scrollingMenuType = "LoadRandomizeLevelContent";
		this.CreateRandomizeLevelContentList();
	}

	public void PressedRandomizeQuests()
	{
		this.scrollingMenuType = "LoadRandomizeQuests";
		this.CreateRandomizeQuestsList();
	}

	public void PressedAllowTeleport()
	{
		this.scrollingMenuType = "LoadAllowTeleport";
		this.CreateAllowTeleportList();
	}

	public void PressedUseOnlyChunkPacks()
	{
		this.scrollingMenuType = "LoadUseOnlyChunkPacks";
		this.CreateUseOnlyChunkPacksList();
	}

	public void PressedLoadMutatorsLevel()
	{
		this.scrollingMenuType = "LoadMutatorsLevel";
		this.CreateMutatorListLevel();
	}

	public void PressedLoadMutatorsCampaign()
	{
		this.scrollingMenuType = "LoadMutatorsCampaign";
		this.CreateMutatorListCampaign();
	}

	public void PressedLoadCharactersCampaign()
	{
		this.scrollingMenuType = "LoadCharactersCampaign";
		this.CreateCharacterList();
	}

	public void PressedLoadCharactersCampaign2()
	{
		this.scrollingMenuType = "LoadCharactersCampaign2";
		this.CreateCharacterList();
	}

	public void PressedLoadCharactersCampaign3()
	{
		this.scrollingMenuType = "LoadCharactersCampaign3";
		this.CreateCharacterList();
	}

	public void PressedLoadCharactersCampaign4()
	{
		this.scrollingMenuType = "LoadCharactersCampaign4";
		this.CreateCharacterList();
	}

	public void PressedLoadCharactersTesting()
	{
		this.scrollingMenuType = "LoadCharactersTesting";
		this.CreateCharacterList();
	}

	public void PressedLoadGoalList()
	{
		this.scrollingMenuType = "LoadGoal";
		this.CreateGoalList();
	}

	public void PressedLoadDirectionList()
	{
		this.scrollingMenuType = "LoadDirection";
		this.CreateDirectionList();
	}

	public void PressedLoadExtraVarList()
	{
		string text = this.tileNameObject.text;
		if (text != null)
		{
			if (!(text == "Door"))
			{
				if (!(text == "FlameGrate"))
				{
					if (!(text == "LaserEmitter"))
					{
						if (text == "Elevator")
						{
							this.scrollingMenuType = "LoadExtraVarsElevator";
							this.CreateExtraVarsElevatorList();
						}
					}
					else
					{
						this.scrollingMenuType = "LoadExtraVarsLaserEmitter";
						this.CreateExtraVarsLaserEmitterList();
					}
				}
				else
				{
					this.scrollingMenuType = "LoadExtraVarsFlameGrate";
					this.CreateExtraVarsFlameGrateList();
				}
			}
			else
			{
				this.scrollingMenuType = "LoadExtraVarsDoor";
				this.CreateExtraVarsDoorList();
			}
		}
	}

	public void PressedLoadExtraVarStringList()
	{
		string text = this.currentInterface;
		if (text != null)
		{
			if (!(text == "Objects"))
			{
				if (text == "Agents")
				{
					this.scrollingMenuType = "LoadExtraVarsStringAgentItems";
					this.CreateExtraVarsStringChestList();
				}
			}
			else
			{
				string text2 = this.tileNameObject.text;
				if (text2 != null)
				{
					if (!(text2 == "ChestBasic"))
					{
						if (!(text2 == "Safe"))
						{
							if (text2 == "Sign")
							{
								this.OpenLongDescription("Sign");
							}
						}
						else
						{
							this.scrollingMenuType = "LoadExtraVarsStringChest";
							this.CreateExtraVarsStringChestList();
						}
					}
					else
					{
						this.scrollingMenuType = "LoadExtraVarsStringChest";
						this.CreateExtraVarsStringChestList();
					}
				}
			}
		}
	}

	public void PressedLoadExtraVarString2List()
	{
		string text = this.currentInterface;
		if (text != null)
		{
			if (!(text == "Objects"))
			{
				if (text == "Agents")
				{
					this.scrollingMenuType = "LoadExtraVarsStringAgentItems2";
					this.CreateExtraVarsStringChestList();
				}
			}
			else
			{
				string text2 = this.tileNameObject.text;
				if (text2 != null)
				{
					if (!(text2 == "ChestBasic"))
					{
						if (text2 == "Safe")
						{
							this.scrollingMenuType = "LoadExtraVarsString2Chest";
							this.CreateExtraVarsStringChestList();
						}
					}
					else
					{
						this.scrollingMenuType = "LoadExtraVarsString2Chest";
						this.CreateExtraVarsStringChestList();
					}
				}
			}
		}
	}

	public void PressedLoadExtraVarString3List()
	{
		string text = this.currentInterface;
		if (text != null)
		{
			if (!(text == "Objects"))
			{
				if (text == "Agents")
				{
					this.scrollingMenuType = "LoadExtraVarsStringAgentItems3";
					this.CreateExtraVarsStringChestList();
				}
			}
			else
			{
				string text2 = this.tileNameObject.text;
				if (text2 != null)
				{
					if (!(text2 == "ChestBasic"))
					{
						if (text2 == "Safe")
						{
							this.scrollingMenuType = "LoadExtraVarsString3Chest";
							this.CreateExtraVarsStringChestList();
						}
					}
					else
					{
						this.scrollingMenuType = "LoadExtraVarsString3Chest";
						this.CreateExtraVarsStringChestList();
					}
				}
			}
		}
	}

	public void PressedLoadExtraVarString4List()
	{
		this.OpenLongDescription("AgentTalk");
	}

	public void PressedLoadProtectsProperty()
	{
		this.scrollingMenuType = "LoadProtectsProperty";
		this.CreateProtectsPropertyList();
	}

	public void PressedChunkDescriptionButton()
	{
		this.scrollingMenuType = "LoadChunkDescription";
		this.CreateChunkDescriptionList();
	}

	public void PressedChunkSpecialTypeButton()
	{
		if (this.chunkShape == 5 || this.chunkShape == 6)
		{
			this.OpenNotification("SpecialChunksMustBe11");
		}
		else
		{
			this.scrollingMenuType = "LoadChunkSpecialType";
			this.CreateChunkSpecialTypeList();
		}
	}

	public void PressedCancelLoad()
	{
		if (this.scrollingMenuType == "LoadLevelListCampaign")
		{
			this.PressedLoadCampaignStack();
		}
		else
		{
			this.DeactivateLoadMenu();
		}
	}

	public void PressedLoadChunkPacksToCampaign()
	{
		this.scrollingMenuType = "LoadChunkPacksToCampaign";
		this.OpenLoadChunkPack();
	}

	public void PressedExtraLoad()
	{
		string text = this.scrollingMenuType;
		switch (text)
		{
		case "LoadCampaigns":
			this.PressedNewButton();
			break;
		case "LoadCampaignDownloads":
			this.PressedNewButton();
			break;
		case "LoadLevels":
			this.PressedNewButton();
			break;
		case "LoadFile":
			this.PressedNewButton();
			break;
		case "LoadPrefab":
			this.PressedNewButton();
			break;
		case "LoadLevelFeatures":
		{
			List<string> list = new List<string>();
			switch (this.curLevelTheme)
			{
			case 0:
				list = this.CreateLevelFeatureListSlums();
				break;
			case 1:
				list = this.CreateLevelFeatureListIndustrial();
				break;
			case 2:
				list = this.CreateLevelFeatureListPark();
				break;
			case 3:
				list = this.CreateLevelFeatureListDowntown();
				break;
			case 4:
				list = this.CreateLevelFeatureListUptown();
				break;
			case 5:
				list = this.CreateLevelFeatureListMayorVillage();
				break;
			}
			this.curLevelFeatures.Clear();
			foreach (ButtonData buttonData in this.buttonsDataLoad)
			{
				buttonData.scrollingHighlighted = false;
			}
			foreach (ButtonData buttonData2 in this.buttonsDataLoad)
			{
				foreach (string text2 in list)
				{
					if (buttonData2.scrollingButtonType == text2)
					{
						buttonData2.scrollingHighlighted = true;
						buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
						this.curLevelFeatures.Add(text2);
					}
				}
			}
			this.scrollerControllerLoad.RefreshMenuData(true);
			this.scrollerControllerLoad.myScroller.RefreshActiveCellViews();
			break;
		}
		case "LoadMusic":
			if (this.curLevelMusic != "None")
			{
				this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic[this.curLevelMusic];
				this.gc.audioHandler.MusicPlay();
			}
			break;
		case "LoadChunkPackChunks":
			this.curChunkPackList.Clear();
			foreach (ButtonData buttonData3 in this.buttonsDataLoad)
			{
				buttonData3.scrollingHighlighted = false;
			}
			foreach (ButtonData buttonData4 in this.buttonsDataLoad)
			{
				buttonData4.scrollingHighlighted = true;
				buttonData4.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				this.curChunkPackList.Add(buttonData4.chunkData);
			}
			this.scrollerControllerLoad.RefreshMenuData(true);
			this.scrollerControllerLoad.myScroller.RefreshActiveCellViews();
			break;
		}
	}

	public void PressedScrollingMenuButton(ButtonHelper myButtonHelper)
	{
		if (myButtonHelper.scrollingButtonType.Contains("-----"))
		{
			return;
		}
		string text = this.scrollingMenuType;
		switch (text)
		{
		case "LoadFile":
			this.PressedChunkButton(myButtonHelper);
			break;
		case "LoadPrefab":
			this.PressedChunkButton(myButtonHelper);
			break;
		case "LoadObject":
			this.tileNameObject.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.tileNameObject, myButtonHelper.scrollingButtonType, "Object");
			this.extraVarObject.text = "0";
			if (myButtonHelper.scrollingButtonType != "Sign")
			{
				this.extraVarStringObject.text = string.Empty;
			}
			this.extraVarString2Object.text = string.Empty;
			this.extraVarString3Object.text = string.Empty;
			if (myButtonHelper.scrollingButtonType == "Door" || myButtonHelper.scrollingButtonType == "FlameGrate" || myButtonHelper.scrollingButtonType == "LaserEmitter" || myButtonHelper.scrollingButtonType == "Elevator")
			{
				this.extraVarObject.gameObject.SetActive(true);
				this.SetNameText(this.extraVarObject, this.extraVarObject.text, "Interface");
				this.extraVarStringObject.gameObject.SetActive(false);
				this.extraVarString2Object.gameObject.SetActive(false);
				this.extraVarString3Object.gameObject.SetActive(false);
			}
			else if (myButtonHelper.scrollingButtonType == "ChestBasic" || myButtonHelper.scrollingButtonType == "Safe")
			{
				this.extraVarObject.gameObject.SetActive(false);
				this.extraVarStringObject.gameObject.SetActive(true);
				this.SetNameText(this.extraVarStringObject, this.extraVarStringObject.text, "Item");
				this.extraVarString2Object.gameObject.SetActive(true);
				this.SetNameText(this.extraVarString2Object, this.extraVarString2Object.text, "Item");
				this.extraVarString3Object.gameObject.SetActive(true);
				this.SetNameText(this.extraVarString3Object, this.extraVarString3Object.text, "Item");
			}
			else if (myButtonHelper.scrollingButtonType == "Sign")
			{
				this.extraVarObject.gameObject.SetActive(false);
				this.extraVarStringObject.gameObject.SetActive(true);
				this.SetNameText(this.extraVarStringObject, this.extraVarStringObject.text, "Interface");
				this.extraVarString2Object.gameObject.SetActive(false);
				this.extraVarString3Object.gameObject.SetActive(false);
			}
			else
			{
				this.extraVarObject.gameObject.SetActive(false);
				this.extraVarStringObject.gameObject.SetActive(false);
				this.extraVarString2Object.gameObject.SetActive(false);
				this.extraVarString3Object.gameObject.SetActive(false);
			}
			this.DeactivateLoadMenu();
			break;
		case "LoadAgent":
			this.tileNameAgent.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.tileNameAgent, myButtonHelper.scrollingButtonType, "Agent");
			this.DeactivateLoadMenu();
			break;
		case "LoadItem":
			this.tileNameItem.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.tileNameItem, myButtonHelper.scrollingButtonType, "Item");
			this.DeactivateLoadMenu();
			break;
		case "LoadWall":
			this.tileNameWall.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.tileNameWall, myButtonHelper.scrollingButtonType, "Object");
			this.DeactivateLoadMenu();
			break;
		case "LoadFloor":
			this.tileNameFloor.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.tileNameFloor, myButtonHelper.scrollingButtonType, "Object");
			this.DeactivateLoadMenu();
			if (myButtonHelper.scrollingButtonType == "ConveyorBelt")
			{
				this.directionFloor.gameObject.SetActive(true);
				this.directionFloor.text = string.Empty;
				this.SetNameText(this.directionFloor, this.directionFloor.text, "Interface");
			}
			else
			{
				this.directionFloor.gameObject.SetActive(false);
			}
			break;
		case "LoadLight":
			this.tileNameLight.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.tileNameLight, myButtonHelper.scrollingButtonType, "Object");
			this.DeactivateLoadMenu();
			break;
		case "LoadGoal":
			this.defaultGoalAgent.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.defaultGoalAgent, myButtonHelper.scrollingButtonType, "Interface");
			this.DeactivateLoadMenu();
			break;
		case "LoadDirection":
			if (this.currentInterface == "Objects")
			{
				string scrollingButtonType = myButtonHelper.scrollingButtonType;
				if (scrollingButtonType != null)
				{
					if (scrollingButtonType == "North")
					{
						this.directionObject.text = "N";
						goto IL_0955;
					}
					if (scrollingButtonType == "South")
					{
						this.directionObject.text = "S";
						goto IL_0955;
					}
					if (scrollingButtonType == "East")
					{
						this.directionObject.text = "E";
						goto IL_0955;
					}
					if (scrollingButtonType == "West")
					{
						this.directionObject.text = "W";
						goto IL_0955;
					}
					if (scrollingButtonType == string.Empty)
					{
						this.directionObject.text = "None";
						goto IL_0955;
					}
					if (scrollingButtonType == "None")
					{
						this.directionObject.text = "None";
						goto IL_0955;
					}
				}
				this.directionObject.text = string.Empty;
				IL_0955:
				this.SetNameText(this.directionObject, this.directionObject.text, "Interface");
				this.DeactivateLoadMenu();
			}
			else if (this.currentInterface == "Floors")
			{
				string scrollingButtonType2 = myButtonHelper.scrollingButtonType;
				if (scrollingButtonType2 != null)
				{
					if (scrollingButtonType2 == "North")
					{
						this.directionFloor.text = "N";
						goto IL_0A9E;
					}
					if (scrollingButtonType2 == "South")
					{
						this.directionFloor.text = "S";
						goto IL_0A9E;
					}
					if (scrollingButtonType2 == "East")
					{
						this.directionFloor.text = "E";
						goto IL_0A9E;
					}
					if (scrollingButtonType2 == "West")
					{
						this.directionFloor.text = "W";
						goto IL_0A9E;
					}
					if (scrollingButtonType2 == string.Empty)
					{
						this.directionFloor.text = "None";
						goto IL_0A9E;
					}
					if (scrollingButtonType2 == "None")
					{
						this.directionFloor.text = "None";
						goto IL_0A9E;
					}
				}
				this.directionFloor.text = string.Empty;
				IL_0A9E:
				this.SetNameText(this.directionFloor, this.directionFloor.text, "Interface");
				this.DeactivateLoadMenu();
			}
			else
			{
				string scrollingButtonType3 = myButtonHelper.scrollingButtonType;
				if (scrollingButtonType3 != null)
				{
					if (scrollingButtonType3 == "North")
					{
						this.directionAgent.text = "N";
						goto IL_0BD2;
					}
					if (scrollingButtonType3 == "South")
					{
						this.directionAgent.text = "S";
						goto IL_0BD2;
					}
					if (scrollingButtonType3 == "East")
					{
						this.directionAgent.text = "E";
						goto IL_0BD2;
					}
					if (scrollingButtonType3 == "West")
					{
						this.directionAgent.text = "W";
						goto IL_0BD2;
					}
					if (scrollingButtonType3 == string.Empty)
					{
						this.directionAgent.text = "None";
						goto IL_0BD2;
					}
					if (scrollingButtonType3 == "None")
					{
						this.directionAgent.text = "None";
						goto IL_0BD2;
					}
				}
				this.directionAgent.text = string.Empty;
				IL_0BD2:
				this.SetNameText(this.directionAgent, this.directionAgent.text, "Interface");
				this.DeactivateLoadMenu();
			}
			break;
		case "LoadExtraVarsDoor":
		{
			string scrollingButtonType4 = myButtonHelper.scrollingButtonType;
			switch (scrollingButtonType4)
			{
			case "Normal":
				this.extraVarObject.text = "0";
				goto IL_0DCA;
			case "LockedMaterialRandom":
				this.extraVarObject.text = "1";
				goto IL_0DCA;
			case "LockedNormal":
				this.extraVarObject.text = "8";
				goto IL_0DCA;
			case "LockedSteel":
				this.extraVarObject.text = "7";
				goto IL_0DCA;
			case "DoorNoEntry":
				this.extraVarObject.text = "2";
				goto IL_0DCA;
			case "LockDetonatorNoRandom":
				this.extraVarObject.text = "3";
				goto IL_0DCA;
			case "DetonatorRandom":
				this.extraVarObject.text = "4";
				goto IL_0DCA;
			case "LockDetonator":
				this.extraVarObject.text = "5";
				goto IL_0DCA;
			case "Arena":
				this.extraVarObject.text = "9";
				goto IL_0DCA;
			case "PanicRoom":
				this.extraVarObject.text = "10";
				goto IL_0DCA;
			}
			this.extraVarObject.text = "0";
			IL_0DCA:
			this.SetNameText(this.extraVarObject, this.extraVarObject.text, "Interface");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsFlameGrate":
		{
			string scrollingButtonType5 = myButtonHelper.scrollingButtonType;
			if (scrollingButtonType5 != null)
			{
				if (scrollingButtonType5 == "Intermittent")
				{
					this.extraVarObject.text = "0";
					goto IL_0E66;
				}
				if (scrollingButtonType5 == "Constant")
				{
					this.extraVarObject.text = "1";
					goto IL_0E66;
				}
			}
			this.extraVarObject.text = "0";
			IL_0E66:
			this.SetNameText(this.extraVarObject, this.extraVarObject.text, "Interface");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsLaserEmitter":
		{
			string scrollingButtonType6 = myButtonHelper.scrollingButtonType;
			if (scrollingButtonType6 != null)
			{
				if (scrollingButtonType6 == "Normal")
				{
					this.extraVarObject.text = "0";
					goto IL_0F4E;
				}
				if (scrollingButtonType6 == "WeaponDetector")
				{
					this.extraVarObject.text = "1";
					goto IL_0F4E;
				}
				if (scrollingButtonType6 == "Explosive")
				{
					this.extraVarObject.text = "2";
					goto IL_0F4E;
				}
				if (scrollingButtonType6 == "Alarm")
				{
					this.extraVarObject.text = "3";
					goto IL_0F4E;
				}
			}
			this.extraVarObject.text = "0";
			IL_0F4E:
			this.SetNameText(this.extraVarObject, this.extraVarObject.text, "Interface");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsElevator":
		{
			string scrollingButtonType7 = myButtonHelper.scrollingButtonType;
			if (scrollingButtonType7 != null)
			{
				if (scrollingButtonType7 == "LevelStart")
				{
					this.extraVarObject.text = "0";
					goto IL_0FEA;
				}
				if (scrollingButtonType7 == "LevelEnd")
				{
					this.extraVarObject.text = "1";
					goto IL_0FEA;
				}
			}
			this.extraVarObject.text = "0";
			IL_0FEA:
			this.SetNameText(this.extraVarObject, this.extraVarObject.text, "Interface");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsStringChest":
		{
			string text2 = myButtonHelper.scrollingButtonType;
			if (text2 == "None")
			{
				text2 = string.Empty;
			}
			this.extraVarStringObject.text = text2;
			this.SetNameText(this.extraVarStringObject, this.extraVarStringObject.text, "Item");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsString2Chest":
		{
			string text2 = myButtonHelper.scrollingButtonType;
			if (text2 == "None")
			{
				text2 = string.Empty;
			}
			this.extraVarString2Object.text = text2;
			this.SetNameText(this.extraVarString2Object, this.extraVarString2Object.text, "Item");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsString3Chest":
		{
			string text2 = myButtonHelper.scrollingButtonType;
			if (text2 == "None")
			{
				text2 = string.Empty;
			}
			this.extraVarString3Object.text = text2;
			this.SetNameText(this.extraVarString3Object, this.extraVarString3Object.text, "Item");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsStringAgentItems":
		{
			string text2 = myButtonHelper.scrollingButtonType;
			if (text2 == "Randomized")
			{
				text2 = string.Empty;
			}
			this.extraVarStringAgent.text = text2;
			this.SetNameText(this.extraVarStringAgent, this.extraVarStringAgent.text, "Item");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsStringAgentItems2":
		{
			string text2 = myButtonHelper.scrollingButtonType;
			if (text2 == "Randomized")
			{
				text2 = string.Empty;
			}
			this.extraVarString2Agent.text = text2;
			this.SetNameText(this.extraVarString2Agent, this.extraVarString2Agent.text, "Item");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadExtraVarsStringAgentItems3":
		{
			string text2 = myButtonHelper.scrollingButtonType;
			if (text2 == "Randomized")
			{
				text2 = string.Empty;
			}
			this.extraVarString3Agent.text = text2;
			this.SetNameText(this.extraVarString3Agent, this.extraVarString3Agent.text, "Item");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadProtectsProperty":
		{
			string scrollingButtonType8 = myButtonHelper.scrollingButtonType;
			if (scrollingButtonType8 != null)
			{
				if (scrollingButtonType8 == "None")
				{
					this.protectsPropertyAgent.text = "0";
					goto IL_12A4;
				}
				if (scrollingButtonType8 == "Hostile")
				{
					this.protectsPropertyAgent.text = "1";
					goto IL_12A4;
				}
				if (scrollingButtonType8 == "Annoyed")
				{
					this.protectsPropertyAgent.text = "2";
					goto IL_12A4;
				}
			}
			this.protectsPropertyAgent.text = "0";
			IL_12A4:
			this.SetNameText(this.protectsPropertyAgent, this.protectsPropertyAgent.text, "Interface");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadChunksPrefab":
		{
			this.tileNameChunk.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.tileNameChunk, myButtonHelper.myText.text, "Interface");
			List<ChunkData> list = new List<ChunkData>();
			foreach (ChunkData chunkData in this.chunkLoadBasic.chunkListBasic)
			{
				list.Add(chunkData);
			}
			foreach (ChunkData chunkData2 in this.chunkLoadBasic.chunkListBasic2)
			{
				list.Add(chunkData2);
			}
			foreach (ChunkData chunkData3 in this.chunkLoadBasic.chunkListBasicTemp)
			{
				list.Add(chunkData3);
			}
			if (this.tileNameChunk.text == "Empty11" || this.tileNameChunk.text == "Randomized11")
			{
				this.chunkShapelevelMode = 0;
				this.loadedChunkData = null;
				this.chunkPreviewImageEditor.gameObject.SetActive(false);
			}
			else if (this.tileNameChunk.text == "Empty12" || this.tileNameChunk.text == "Randomized12")
			{
				this.chunkShapelevelMode = 5;
				this.loadedChunkData = null;
				this.chunkPreviewImageEditor.gameObject.SetActive(false);
			}
			else if (this.tileNameChunk.text == "Empty22" || this.tileNameChunk.text == "Randomized22")
			{
				this.chunkShapelevelMode = 6;
				this.loadedChunkData = null;
				this.chunkPreviewImageEditor.gameObject.SetActive(false);
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].chunkName == myButtonHelper.scrollingButtonType)
					{
						this.chunkShapelevelMode = list[i].shape;
						this.loadedChunkData = list[i];
						if (this.levelMode)
						{
							this.FillChunkPreviewWindow(list[i], true);
						}
						break;
					}
				}
				this.chunkPreviewImageEditor.gameObject.SetActive(true);
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadChunksFile":
		{
			this.tileNameChunk.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.tileNameChunk, myButtonHelper.myText.text, "Interface");
			string text3 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text3 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!File.Exists(text3 + "/Chunks/" + myButtonHelper.scrollingButtonType + ".dat"))
			{
				text3 = text3.Replace("_", " ");
				if (!File.Exists(text3 + "/Chunks/" + myButtonHelper.scrollingButtonType + ".dat"))
				{
					text3 = text3.Replace(" ", "_");
				}
			}
			if (File.Exists(text3 + "/Chunks/" + myButtonHelper.scrollingButtonType + ".dat"))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(text3 + "/Chunks/" + myButtonHelper.scrollingButtonType + ".dat", FileMode.Open);
				ChunkData chunkData4 = (ChunkData)binaryFormatter.Deserialize(fileStream);
				this.chunkShapelevelMode = chunkData4.shape;
				this.loadedChunkData = chunkData4;
				if (this.levelMode)
				{
					this.FillChunkPreviewWindow(chunkData4, true);
				}
				fileStream.Close();
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadLevels":
			this.OpenYesNoSelection("LoadLevels", myButtonHelper);
			break;
		case "LoadCampaignStack":
			this.scrollingMenuType = "LoadLevelListCampaign";
			this.curStackNum = myButtonHelper.scrollingButtonNum;
			this.OpenLoadLevel();
			break;
		case "LoadLevelListCampaign":
			if (myButtonHelper.scrollingButtonType == "None" || (myButtonHelper.scrollingButtonType != this.curLevelNameList[this.curStackNum] && this.curLevelNameList[this.curStackNum] != "None"))
			{
				int num2 = 0;
				foreach (string text4 in this.curLevelNameList)
				{
					if (text4 == this.curLevelNameList[this.curStackNum])
					{
						num2++;
					}
				}
				if (num2 <= 1)
				{
					foreach (LevelData levelData in this.curLevelList)
					{
						if (levelData.levelName == this.curLevelNameList[this.curStackNum])
						{
							this.curLevelList.Remove(levelData);
							break;
						}
					}
				}
			}
			if (myButtonHelper.scrollingButtonType != "None" && myButtonHelper.scrollingButtonType != "Random")
			{
				LevelData levelData2 = this.LoadFileLevel(myButtonHelper.scrollingButtonType);
				this.LoadLevelData(levelData2.levelName, true);
			}
			this.curLevelNameList[this.curStackNum] = myButtonHelper.scrollingButtonType;
			this.scrollingMenuType = "LoadCampaignStack";
			this.CreateCampaignStack();
			break;
		case "LoadCampaigns":
			this.OpenYesNoSelection("LoadCampaigns", myButtonHelper);
			break;
		case "LoadCampaignDownloads":
			this.OpenYesNoSelection("LoadCampaignDownloads", myButtonHelper);
			break;
		case "LoadChunkPacks":
			this.OpenYesNoSelection("LoadChunkPacks", myButtonHelper);
			break;
		case "LoadChunkPackDownloads":
			this.OpenYesNoSelection("LoadChunkPackDownloads", myButtonHelper);
			break;
		case "LoadChunkPacksToCampaign":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState = default(SpriteState);
				spriteState.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState;
				ChunkPackData chunkPackData = this.gc.menuGUI.LoadFileChunkPack(myButtonHelper.scrollingButtonType, false);
				this.LoadChunkPack(chunkPackData.chunkPackName, true);
				ButtonData buttonData = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData.scrollingHighlighted = true;
				buttonData.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
			}
			else
			{
				myButtonHelper.scrollingHighlighted = false;
				SpriteState spriteState2 = default(SpriteState);
				spriteState2.highlightedSprite = myButtonHelper.solidObjectButton;
				myButtonHelper.button.spriteState = spriteState2;
				for (int j = 0; j < this.curChunkPackToCampaignList.Count; j++)
				{
					if (this.curChunkPackToCampaignList[j].chunkPackName == myButtonHelper.scrollingButtonType)
					{
						this.curChunkPackToCampaignList.Remove(this.curChunkPackToCampaignList[j]);
						break;
					}
				}
				ButtonData buttonData2 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData2.scrollingHighlighted = false;
			}
			break;
		case "LoadChunkPackChunks":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState3 = default(SpriteState);
				spriteState3.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState3;
				this.curChunkPackList.Add(myButtonHelper.chunkData);
				ButtonData buttonData3 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData3.scrollingHighlighted = true;
				buttonData3.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
			}
			else
			{
				myButtonHelper.scrollingHighlighted = false;
				SpriteState spriteState4 = default(SpriteState);
				spriteState4.highlightedSprite = myButtonHelper.solidObjectButton;
				myButtonHelper.button.spriteState = spriteState4;
				for (int k = 0; k < this.curChunkPackList.Count; k++)
				{
					if (this.curChunkPackList[k].chunkName == myButtonHelper.chunkData.chunkName)
					{
						this.curChunkPackList.Remove(this.curChunkPackList[k]);
						break;
					}
				}
				this.curChunkPackList.Remove(myButtonHelper.chunkData);
				ButtonData buttonData4 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData4.scrollingHighlighted = false;
			}
			break;
		case "LoadLevelFeatures":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState5 = default(SpriteState);
				spriteState5.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState5;
				this.curLevelFeatures.Add(myButtonHelper.scrollingButtonType);
				ButtonData buttonData5 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData5.scrollingHighlighted = true;
				buttonData5.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
			}
			else
			{
				myButtonHelper.scrollingHighlighted = false;
				SpriteState spriteState6 = default(SpriteState);
				spriteState6.highlightedSprite = myButtonHelper.solidObjectButton;
				myButtonHelper.button.spriteState = spriteState6;
				this.curLevelFeatures.Remove(myButtonHelper.scrollingButtonType);
				ButtonData buttonData6 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData6.scrollingHighlighted = false;
			}
			break;
		case "LoadLevelThemes":
		{
			string scrollingButtonType9 = myButtonHelper.scrollingButtonType;
			if (scrollingButtonType9 != null)
			{
				if (!(scrollingButtonType9 == "Slums"))
				{
					if (!(scrollingButtonType9 == "Industrial"))
					{
						if (!(scrollingButtonType9 == "Park"))
						{
							if (!(scrollingButtonType9 == "Downtown"))
							{
								if (!(scrollingButtonType9 == "Uptown"))
								{
									if (scrollingButtonType9 == "MayorVillage")
									{
										this.curLevelTheme = 5;
									}
								}
								else
								{
									this.curLevelTheme = 4;
								}
							}
							else
							{
								this.curLevelTheme = 3;
							}
						}
						else
						{
							this.curLevelTheme = 2;
						}
					}
					else
					{
						this.curLevelTheme = 1;
					}
				}
				else
				{
					this.curLevelTheme = 0;
				}
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadLevelThemesChunk":
		{
			string scrollingButtonType10 = myButtonHelper.scrollingButtonType;
			if (scrollingButtonType10 != null)
			{
				if (!(scrollingButtonType10 == "Slums"))
				{
					if (!(scrollingButtonType10 == "Industrial"))
					{
						if (!(scrollingButtonType10 == "Park"))
						{
							if (!(scrollingButtonType10 == "Downtown"))
							{
								if (!(scrollingButtonType10 == "Uptown"))
								{
									if (scrollingButtonType10 == "MayorVillage")
									{
										this.curLevelTheme = 5;
									}
								}
								else
								{
									this.curLevelTheme = 4;
								}
							}
							else
							{
								this.curLevelTheme = 3;
							}
						}
						else
						{
							this.curLevelTheme = 2;
						}
					}
					else
					{
						this.curLevelTheme = 1;
					}
				}
				else
				{
					this.curLevelTheme = 0;
				}
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadDisasters":
			this.curLevelDisaster = myButtonHelper.scrollingButtonType;
			this.DeactivateLoadMenu();
			break;
		case "LoadMusic":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState7 = default(SpriteState);
				spriteState7.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState7;
				ButtonData buttonData7 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData7.scrollingHighlighted = true;
				buttonData7.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				this.curLevelMusic = myButtonHelper.scrollingButtonType;
				this.DeactivateLoadMenu();
				this.CreateMusicList();
			}
			else
			{
				myButtonHelper.scrollingHighlighted = false;
				SpriteState spriteState8 = default(SpriteState);
				spriteState8.highlightedSprite = myButtonHelper.solidObjectButton;
				myButtonHelper.button.spriteState = spriteState8;
				ButtonData buttonData8 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData8.scrollingHighlighted = false;
				this.curLevelMusic = "None";
				this.gc.audioHandler.MusicStop();
			}
			break;
		case "LoadDifficulty":
			if (myButtonHelper.scrollingButtonType.Contains("Difficulty"))
			{
				string text5 = myButtonHelper.scrollingButtonType.Replace("Difficulty", string.Empty);
				this.curLevelDifficulty = int.Parse(text5);
			}
			else
			{
				this.curLevelDifficulty = 0;
			}
			this.DeactivateLoadMenu();
			break;
		case "LoadRandomizeLevelContent":
			if (myButtonHelper.scrollingButtonType == "YesButton")
			{
				this.curRandomizeLevelContent = true;
			}
			else
			{
				this.curRandomizeLevelContent = false;
			}
			this.DeactivateLoadMenu();
			break;
		case "LoadRandomizeQuests":
			if (myButtonHelper.scrollingButtonType == "YesButton")
			{
				this.curRandomizeQuests = true;
			}
			else
			{
				this.curRandomizeQuests = false;
			}
			this.DeactivateLoadMenu();
			break;
		case "LoadAllowTeleport":
			if (myButtonHelper.scrollingButtonType == "YesButton")
			{
				this.curAllowTeleport = false;
			}
			else
			{
				this.curAllowTeleport = true;
			}
			this.DeactivateLoadMenu();
			break;
		case "LoadUseOnlyChunkPacks":
			if (myButtonHelper.scrollingButtonType == "YesButton")
			{
				this.curUseOnlyChunkPacks = true;
			}
			else
			{
				this.curUseOnlyChunkPacks = false;
			}
			this.DeactivateLoadMenu();
			break;
		case "LoadMutatorsLevel":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState9 = default(SpriteState);
				spriteState9.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState9;
				this.curLevelMutators.Add(myButtonHelper.scrollingButtonType);
				ButtonData buttonData9 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData9.scrollingHighlighted = true;
				buttonData9.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
			}
			else
			{
				myButtonHelper.scrollingHighlighted = false;
				SpriteState spriteState10 = default(SpriteState);
				spriteState10.highlightedSprite = myButtonHelper.solidObjectButton;
				myButtonHelper.button.spriteState = spriteState10;
				this.curLevelMutators.Remove(myButtonHelper.scrollingButtonType);
				ButtonData buttonData10 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData10.scrollingHighlighted = false;
			}
			break;
		case "LoadMutatorsCampaign":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState11 = default(SpriteState);
				spriteState11.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState11;
				this.curCampaignMutatorList.Add(myButtonHelper.scrollingButtonType);
				ButtonData buttonData11 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData11.scrollingHighlighted = true;
				buttonData11.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
			}
			else
			{
				myButtonHelper.scrollingHighlighted = false;
				SpriteState spriteState12 = default(SpriteState);
				spriteState12.highlightedSprite = myButtonHelper.solidObjectButton;
				myButtonHelper.button.spriteState = spriteState12;
				this.curCampaignMutatorList.Remove(myButtonHelper.scrollingButtonType);
				ButtonData buttonData12 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData12.scrollingHighlighted = false;
			}
			break;
		case "LoadCharactersCampaign":
		{
			this.curCampaignCharacter = myButtonHelper.scrollingButtonType;
			this.curCustomCharacterData = null;
			for (int l = 0; l < this.customCharacterList.Count; l++)
			{
				if (this.customCharacterList[l].characterName == this.curCampaignCharacter)
				{
					this.curCustomCharacterData = this.customCharacterList[l];
				}
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadCharactersCampaign2":
		{
			this.curCampaignCharacter2 = myButtonHelper.scrollingButtonType;
			this.curCustomCharacterData2 = null;
			for (int m = 0; m < this.customCharacterList.Count; m++)
			{
				if (this.customCharacterList[m].characterName == this.curCampaignCharacter2)
				{
					this.curCustomCharacterData2 = this.customCharacterList[m];
				}
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadCharactersCampaign3":
		{
			this.curCampaignCharacter3 = myButtonHelper.scrollingButtonType;
			this.curCustomCharacterData3 = null;
			for (int n = 0; n < this.customCharacterList.Count; n++)
			{
				if (this.customCharacterList[n].characterName == this.curCampaignCharacter3)
				{
					this.curCustomCharacterData3 = this.customCharacterList[n];
				}
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadCharactersCampaign4":
		{
			this.curCampaignCharacter4 = myButtonHelper.scrollingButtonType;
			this.curCustomCharacterData4 = null;
			for (int num3 = 0; num3 < this.customCharacterList.Count; num3++)
			{
				if (this.customCharacterList[num3].characterName == this.curCampaignCharacter4)
				{
					this.curCustomCharacterData4 = this.customCharacterList[num3];
				}
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadCharactersTesting":
		{
			this.testingCharacter = myButtonHelper.scrollingButtonType;
			this.testingCustomCharacterData = null;
			for (int num4 = 0; num4 < this.customCharacterList.Count; num4++)
			{
				if (this.customCharacterList[num4].characterName == this.testingCharacter)
				{
					this.testingCustomCharacterData = this.customCharacterList[num4];
				}
			}
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadChunkDescription":
			this.chunkDescriptionField.text = myButtonHelper.scrollingButtonType;
			if (myButtonHelper.scrollingButtonType == "None")
			{
				this.SetNameText(this.chunkDescriptionField, myButtonHelper.scrollingButtonType, "Interface");
			}
			else
			{
				this.SetNameText(this.chunkDescriptionField, myButtonHelper.scrollingButtonType, "Object");
			}
			this.DeactivateLoadMenu();
			break;
		case "LoadChunkSpecialType":
		{
			int num5 = 0;
			if (myButtonHelper.scrollingButtonType != "None")
			{
				string text6 = myButtonHelper.scrollingButtonType.Replace("ChunkType", string.Empty);
				num5 = int.Parse(text6);
			}
			this.chunkShape = num5;
			this.chunkSpecialTypeField.text = this.chunkShape.ToString();
			this.SetNameText(this.chunkSpecialTypeField, this.chunkShape.ToString(), "Interface");
			this.DeactivateLoadMenu();
			break;
		}
		case "LoadQuests":
			this.specificQuestChunk.text = myButtonHelper.scrollingButtonType;
			this.SetNameText(this.specificQuestChunk, myButtonHelper.scrollingButtonType, "Interface");
			this.DeactivateLoadMenu();
			break;
		}
		this.scrollerControllerLoad.myScroller.RefreshActiveCellViews();
	}

	public void ShowDetails(ButtonHelper myButtonHelper)
	{
		if (myButtonHelper.scrollingButtonType.Contains("-----"))
		{
			this.detailsTextTitleLoad.text = string.Empty;
			this.detailsTextDescriptionLoad.text = string.Empty;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(false);
			return;
		}
		string text = this.scrollingMenuType;
		switch (text)
		{
		case "LoadFile":
		{
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(true);
			string text2 = this.gc.nameDB.GetName(myButtonHelper.chunkData.description, "Object");
			if (text2.Contains("E_"))
			{
				text2 = myButtonHelper.chunkData.description;
			}
			this.detailsTextDescriptionLoad.text = text2 + "\n";
			if (myButtonHelper.chunkData.shape != 5 && myButtonHelper.chunkData.shape != 6)
			{
				if (myButtonHelper.chunkData.shape > 0)
				{
					Text text3 = this.detailsTextDescriptionLoad;
					text3.text = text3.text + "1x1\n" + this.gc.nameDB.GetName("ChunkType" + myButtonHelper.chunkData.shape, "Interface");
				}
				else
				{
					Text text4 = this.detailsTextDescriptionLoad;
					text4.text += "1x1";
				}
			}
			else if (myButtonHelper.chunkData.shape == 5)
			{
				Text text5 = this.detailsTextDescriptionLoad;
				text5.text += "1x2";
			}
			else if (myButtonHelper.chunkData.shape == 6)
			{
				Text text6 = this.detailsTextDescriptionLoad;
				text6.text += "2x2";
			}
			this.FillChunkPreviewWindow(myButtonHelper.chunkData, false);
			break;
		}
		case "LoadChunksFile":
		{
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(true);
			string text2 = this.gc.nameDB.GetName(myButtonHelper.chunkData.description, "Object");
			if (text2.Contains("E_"))
			{
				text2 = myButtonHelper.chunkData.description;
			}
			this.detailsTextDescriptionLoad.text = text2 + "\n";
			if (myButtonHelper.chunkData.shape != 5 && myButtonHelper.chunkData.shape != 6)
			{
				if (myButtonHelper.chunkData.shape > 0)
				{
					Text text7 = this.detailsTextDescriptionLoad;
					text7.text = text7.text + "1x1\n" + this.gc.nameDB.GetName("ChunkType" + myButtonHelper.chunkData.shape, "Interface");
				}
				else
				{
					Text text8 = this.detailsTextDescriptionLoad;
					text8.text += "1x1";
				}
			}
			else if (myButtonHelper.chunkData.shape == 5)
			{
				Text text9 = this.detailsTextDescriptionLoad;
				text9.text += "1x2";
			}
			else if (myButtonHelper.chunkData.shape == 6)
			{
				Text text10 = this.detailsTextDescriptionLoad;
				text10.text += "2x2";
			}
			this.FillChunkPreviewWindow(myButtonHelper.chunkData, false);
			break;
		}
		case "LoadChunkPacks":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadChunkPackDownloads":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadChunkPacksToCampaign":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadChunkPackChunks":
		{
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(true);
			string text2 = this.gc.nameDB.GetName(myButtonHelper.chunkData.description, "Object");
			if (text2.Contains("E_"))
			{
				text2 = myButtonHelper.chunkData.description;
			}
			this.detailsTextDescriptionLoad.text = text2 + "\n";
			if (myButtonHelper.chunkData.shape != 5 && myButtonHelper.chunkData.shape != 6)
			{
				if (myButtonHelper.chunkData.shape > 0)
				{
					Text text11 = this.detailsTextDescriptionLoad;
					text11.text = text11.text + "1x1\n" + this.gc.nameDB.GetName("ChunkType" + myButtonHelper.chunkData.shape, "Interface");
				}
				else
				{
					Text text12 = this.detailsTextDescriptionLoad;
					text12.text += "1x1";
				}
			}
			else if (myButtonHelper.chunkData.shape == 5)
			{
				Text text13 = this.detailsTextDescriptionLoad;
				text13.text += "1x2";
			}
			else if (myButtonHelper.chunkData.shape == 6)
			{
				Text text14 = this.detailsTextDescriptionLoad;
				text14.text += "2x2";
			}
			this.FillChunkPreviewWindow(myButtonHelper.chunkData, false);
			break;
		}
		case "LoadPrefab":
		{
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(true);
			string text2 = this.gc.nameDB.GetName(myButtonHelper.chunkData.description, "Object");
			if (text2.Contains("E_"))
			{
				text2 = myButtonHelper.chunkData.description;
			}
			this.detailsTextDescriptionLoad.text = text2 + "\n";
			if (myButtonHelper.chunkData.shape != 5 && myButtonHelper.chunkData.shape != 6)
			{
				if (myButtonHelper.chunkData.shape > 0)
				{
					Text text15 = this.detailsTextDescriptionLoad;
					text15.text = text15.text + "1x1\n" + this.gc.nameDB.GetName("ChunkType" + myButtonHelper.chunkData.shape, "Interface");
				}
				else
				{
					Text text16 = this.detailsTextDescriptionLoad;
					text16.text += "1x1";
				}
			}
			else if (myButtonHelper.chunkData.shape == 5)
			{
				Text text17 = this.detailsTextDescriptionLoad;
				text17.text += "1x2";
			}
			else if (myButtonHelper.chunkData.shape == 6)
			{
				Text text18 = this.detailsTextDescriptionLoad;
				text18.text += "2x2";
			}
			this.FillChunkPreviewWindow(myButtonHelper.chunkData, false);
			break;
		}
		case "LoadChunksPrefab":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(true);
			if (myButtonHelper.scrollingButtonType.Contains("Empty"))
			{
				this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("Help_Empty", "Interface");
			}
			else if (myButtonHelper.scrollingButtonType.Contains("Randomized"))
			{
				this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("Help_Randomized", "Interface");
			}
			else
			{
				try
				{
					string text2 = this.gc.nameDB.GetName(myButtonHelper.chunkData.description, "Object");
					if (text2.Contains("E_"))
					{
						text2 = myButtonHelper.chunkData.description;
					}
					this.detailsTextDescriptionLoad.text = text2 + "\n";
					if (myButtonHelper.chunkData.shape != 5 && myButtonHelper.chunkData.shape != 6)
					{
						if (myButtonHelper.chunkData.shape > 0)
						{
							Text text19 = this.detailsTextDescriptionLoad;
							text19.text = text19.text + "1x1\n" + this.gc.nameDB.GetName("ChunkType" + myButtonHelper.chunkData.shape, "Interface");
						}
						else
						{
							Text text20 = this.detailsTextDescriptionLoad;
							text20.text += "1x1";
						}
					}
					else if (myButtonHelper.chunkData.shape == 5)
					{
						Text text21 = this.detailsTextDescriptionLoad;
						text21.text += "1x2";
					}
					else if (myButtonHelper.chunkData.shape == 6)
					{
						Text text22 = this.detailsTextDescriptionLoad;
						text22.text += "2x2";
					}
				}
				catch
				{
					this.detailsTextDescriptionLoad.text = string.Empty;
				}
			}
			this.FillChunkPreviewWindow(myButtonHelper.chunkData, false);
			break;
		case "LoadObject":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			try
			{
				if (this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList.Count > 0)
				{
					this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
					this.detailsTextImageLoad.enabled = false;
					this.detailsTextImageColor.enabled = false;
					this.chunkPreviewImage.SetActive(false);
					this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("Randomizes", "Interface") + ": \n";
					try
					{
						foreach (RandomElement randomElement in this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList)
						{
							string text23 = this.gc.nameDB.GetName(randomElement.rName, "Object");
							if (text23.Contains("E_"))
							{
								text23 = randomElement.rName;
							}
							Text text24 = this.detailsTextDescriptionLoad;
							text24.text = text24.text + text23 + "\n";
						}
					}
					catch
					{
						this.detailsTextDescriptionLoad.text = string.Empty;
					}
				}
			}
			catch
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
				try
				{
					this.detailsTextImageLoad.enabled = true;
					this.detailsTextImageLoad.sprite = this.gc.gameResources.objectDic[myButtonHelper.scrollingButtonType];
				}
				catch
				{
					this.detailsTextImageLoad.enabled = false;
				}
			}
			break;
		case "LoadAgent":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			try
			{
				bool flag = true;
				for (int i = 0; i < this.buttonsDataLoad.Count; i++)
				{
					if (this.buttonsDataLoad[i].scrollingButtonType == myButtonHelper.scrollingButtonType)
					{
						break;
					}
					if (this.buttonsDataLoad[i].scrollingButtonType == "------------------------")
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					if (this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList.Count > 0)
					{
						this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
						this.detailsTextImageLoad.enabled = false;
						this.detailsTextImageColor.enabled = false;
						this.chunkPreviewImage.SetActive(false);
						this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("Randomizes", "Interface") + ": \n";
						try
						{
							foreach (RandomElement randomElement2 in this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList)
							{
								string text25 = this.gc.nameDB.GetName(randomElement2.rName, "Agent");
								if (text25.Contains("E_"))
								{
									text25 = randomElement2.rName;
								}
								Text text26 = this.detailsTextDescriptionLoad;
								text26.text = text26.text + text25 + "\n";
							}
						}
						catch
						{
							this.detailsTextDescriptionLoad.text = string.Empty;
						}
					}
				}
				else
				{
					this.detailsTextDescriptionLoad.text = string.Empty;
					try
					{
						this.detailsTextImageLoad.enabled = true;
						this.detailsTextImageLoad.sprite = this.gc.gameResources.bodyDic[myButtonHelper.scrollingButtonType + "S"];
					}
					catch
					{
						try
						{
							bool flag2 = false;
							for (int j = 0; j < this.customCharacterList.Count; j++)
							{
								if (this.customCharacterList[j].characterName == myButtonHelper.scrollingButtonType)
								{
									this.detailsTextImageLoad.sprite = this.gc.gameResources.bodyDic[this.customCharacterList[j].bodyType + "S"];
									flag2 = true;
									break;
								}
							}
							if (!flag2)
							{
								this.detailsTextImageLoad.enabled = false;
							}
						}
						catch
						{
							this.detailsTextImageLoad.enabled = false;
						}
					}
				}
			}
			catch
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
				try
				{
					this.detailsTextImageLoad.enabled = true;
					this.detailsTextImageLoad.sprite = this.gc.gameResources.bodyDic[myButtonHelper.scrollingButtonType + "S"];
				}
				catch
				{
					this.detailsTextImageLoad.enabled = false;
				}
			}
			break;
		case "LoadItem":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = true;
			try
			{
				this.detailsTextImageLoad.sprite = this.gc.gameResources.itemDic[myButtonHelper.scrollingButtonType];
			}
			catch
			{
				this.detailsTextImageLoad.enabled = false;
			}
			this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName(myButtonHelper.scrollingButtonType, "Description");
			if (this.detailsTextDescriptionLoad.text.Contains("E_"))
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadWall":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			try
			{
				if (this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList.Count > 0)
				{
					this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
					this.detailsTextImageLoad.enabled = false;
					this.detailsTextImageColor.enabled = false;
					this.chunkPreviewImage.SetActive(false);
					this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("Randomizes", "Interface") + ": \n";
					try
					{
						foreach (RandomElement randomElement3 in this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList)
						{
							string text27 = this.gc.nameDB.GetName(randomElement3.rName, "Object");
							if (text27.Contains("E_"))
							{
								text27 = randomElement3.rName;
							}
							Text text28 = this.detailsTextDescriptionLoad;
							text28.text = text28.text + text27 + "\n";
						}
					}
					catch
					{
						this.detailsTextDescriptionLoad.text = string.Empty;
					}
				}
			}
			catch
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
				try
				{
					this.detailsTextImageLoad.enabled = true;
					this.detailsTextImageLoad.sprite = this.gc.gameResources.wallDic[myButtonHelper.scrollingButtonType];
				}
				catch
				{
					try
					{
						this.detailsTextImageLoad.enabled = true;
						this.detailsTextImageLoad.sprite = this.gc.gameResources.objectDic[myButtonHelper.scrollingButtonType];
					}
					catch
					{
						this.detailsTextImageLoad.enabled = false;
					}
				}
			}
			break;
		case "LoadFloor":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			try
			{
				if (this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList.Count > 0)
				{
					this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
					this.detailsTextImageLoad.enabled = false;
					this.detailsTextImageColor.enabled = false;
					this.chunkPreviewImage.SetActive(false);
					this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("Randomizes", "Interface") + ": \n";
					try
					{
						foreach (RandomElement randomElement4 in this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList)
						{
							string text29 = this.gc.nameDB.GetName(randomElement4.rName, "Object");
							if (text29.Contains("E_"))
							{
								text29 = randomElement4.rName;
							}
							Text text30 = this.detailsTextDescriptionLoad;
							text30.text = text30.text + text29 + "\n";
						}
					}
					catch
					{
						this.detailsTextDescriptionLoad.text = string.Empty;
					}
				}
			}
			catch
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
				try
				{
					this.detailsTextImageLoad.enabled = true;
					this.detailsTextImageLoad.sprite = this.gc.gameResources.floorDic[myButtonHelper.scrollingButtonType];
				}
				catch
				{
					try
					{
						this.detailsTextImageLoad.enabled = true;
						this.detailsTextImageLoad.sprite = this.gc.gameResources.objectDic[myButtonHelper.scrollingButtonType];
					}
					catch
					{
						this.detailsTextImageLoad.enabled = false;
					}
				}
			}
			break;
		case "LoadLight":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			try
			{
				if (this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList.Count > 0)
				{
					this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
					this.detailsTextImageLoad.enabled = false;
					this.detailsTextImageColor.enabled = false;
					this.chunkPreviewImage.SetActive(false);
					this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("Randomizes", "Interface") + ": \n";
					try
					{
						foreach (RandomElement randomElement5 in this.gc.rnd.randomListTableStatic[myButtonHelper.scrollingButtonType].elementList)
						{
							string text31 = this.gc.nameDB.GetName(randomElement5.rName, "Object");
							if (text31.Contains("E_"))
							{
								text31 = randomElement5.rName;
							}
							Text text32 = this.detailsTextDescriptionLoad;
							text32.text = text32.text + text31 + "\n";
						}
					}
					catch
					{
						this.detailsTextDescriptionLoad.text = string.Empty;
					}
				}
			}
			catch
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
				try
				{
					this.detailsTextImageLoad.enabled = false;
					this.chunkPreviewImage.SetActive(false);
					this.detailsTextImageColor.enabled = true;
					this.detailsTextImageColor.color = this.gc.spawnerMain.GetLightColor(myButtonHelper.scrollingButtonType);
				}
				catch
				{
					this.detailsTextImageLoad.enabled = false;
					this.detailsTextImageColor.enabled = false;
					this.chunkPreviewImage.SetActive(false);
				}
			}
			break;
		case "LoadGoal":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadDirection":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadExtraVarsDoor":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadExtraVarsFlameGrate":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadExtraVarsLaserEmitter":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadExtraVarsElevator":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadExtraVarsStringChest":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = true;
			try
			{
				this.detailsTextImageLoad.sprite = this.gc.gameResources.itemDic[myButtonHelper.scrollingButtonType];
			}
			catch
			{
				this.detailsTextImageLoad.enabled = false;
			}
			this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName(myButtonHelper.scrollingButtonType, "Description");
			if (this.detailsTextDescriptionLoad.text.Contains("E_"))
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadExtraVarsString2Chest":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = true;
			try
			{
				this.detailsTextImageLoad.sprite = this.gc.gameResources.itemDic[myButtonHelper.scrollingButtonType];
			}
			catch
			{
				this.detailsTextImageLoad.enabled = false;
			}
			this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName(myButtonHelper.scrollingButtonType, "Description");
			if (this.detailsTextDescriptionLoad.text.Contains("E_"))
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadExtraVarsString3Chest":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = true;
			try
			{
				this.detailsTextImageLoad.sprite = this.gc.gameResources.itemDic[myButtonHelper.scrollingButtonType];
			}
			catch
			{
				this.detailsTextImageLoad.enabled = false;
			}
			this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName(myButtonHelper.scrollingButtonType, "Description");
			if (this.detailsTextDescriptionLoad.text.Contains("E_"))
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadExtraVarsStringAgentItems":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = true;
			try
			{
				this.detailsTextImageLoad.sprite = this.gc.gameResources.itemDic[myButtonHelper.scrollingButtonType];
			}
			catch
			{
				this.detailsTextImageLoad.enabled = false;
			}
			this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName(myButtonHelper.scrollingButtonType, "Description");
			if (this.detailsTextDescriptionLoad.text.Contains("E_"))
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadExtraVarsStringAgentItems2":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = true;
			try
			{
				this.detailsTextImageLoad.sprite = this.gc.gameResources.itemDic[myButtonHelper.scrollingButtonType];
			}
			catch
			{
				this.detailsTextImageLoad.enabled = false;
			}
			this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName(myButtonHelper.scrollingButtonType, "Description");
			if (this.detailsTextDescriptionLoad.text.Contains("E_"))
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadExtraVarsStringAgentItems3":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = true;
			try
			{
				this.detailsTextImageLoad.sprite = this.gc.gameResources.itemDic[myButtonHelper.scrollingButtonType];
			}
			catch
			{
				this.detailsTextImageLoad.enabled = false;
			}
			this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName(myButtonHelper.scrollingButtonType, "Description");
			if (this.detailsTextDescriptionLoad.text.Contains("E_"))
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadProtectsProperty":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			break;
		case "LoadLevels":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(false);
			break;
		case "LoadLevelListCampaign":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(false);
			break;
		case "LoadCampaigns":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(false);
			break;
		case "LoadCampaignDownloads":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = string.Empty;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextImageColor.enabled = false;
			this.chunkPreviewImage.SetActive(false);
			break;
		case "LoadLevelFeatures":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadLevelThemes":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadLevelThemesChunk":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadDisasters":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			if (myButtonHelper.scrollingButtonType == "None")
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			else
			{
				this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("LevelFeeling" + myButtonHelper.scrollingButtonType + "_Desc", "Description");
			}
			break;
		case "LoadMusic":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.tempLevelMusic = myButtonHelper.scrollingButtonType;
			break;
		case "LoadDifficulty":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadRandomizeLevelContent":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadRandomizeQuests":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadAllowTeleport":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadUseOnlyChunkPacks":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadMutatorsLevel":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("D_" + myButtonHelper.scrollingButtonType, "Unlock");
			break;
		case "LoadMutatorsCampaign":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			if (myButtonHelper.scrollingButtonType.Contains("NoD_"))
			{
				this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("NoDisasterDescription", "Unlock");
			}
			else
			{
				this.detailsTextDescriptionLoad.text = this.gc.nameDB.GetName("D_" + myButtonHelper.scrollingButtonType, "Unlock");
			}
			break;
		case "LoadCharactersCampaign":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadCharactersCampaign2":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadCharactersCampaign3":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadCharactersCampaign4":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadCharactersTesting":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadChunkDescription":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadChunkSpecialType":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		case "LoadQuests":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			break;
		}
	}

	public void PressedChunkButton(ButtonHelper myButtonHelper)
	{
		if (this.loadingPrefab)
		{
			if (this.initialSelection.activeSelf)
			{
				this.LoadChunkFromPrefab(myButtonHelper.chunkData.chunkName, myButtonHelper);
				this.initialSelection.SetActive(false);
			}
			else
			{
				this.OpenYesNoSelection("LoadChunkFromPrefab", myButtonHelper.chunkData.chunkName, myButtonHelper);
			}
		}
		else if (this.initialSelection.activeSelf)
		{
			this.LoadChunkFromFile(myButtonHelper.chunkData.chunkName, myButtonHelper);
			this.initialSelection.SetActive(false);
		}
		else
		{
			this.OpenYesNoSelection("LoadChunkFromFile", myButtonHelper.chunkData.chunkName, myButtonHelper);
		}
	}

	public void LoadChunkFromPrefab(string chunkName, ButtonHelper myButtonHelper)
	{
		this.ClearSelections(false);
		this.chunkShape = myButtonHelper.chunkData.shape;
		this.chunkSpecialTypeField.text = this.chunkShape.ToString();
		this.SetNameText(this.chunkSpecialTypeField, this.chunkShape.ToString(), "Interface");
		this.CreateTiles();
		this.LoadFromPrefab(chunkName);
		this.DeactivateLoadMenu();
	}

	public void LoadChunkFromFile(string chunkName, ButtonHelper myButtonHelper)
	{
		this.ClearSelections(false);
		this.chunkShape = myButtonHelper.chunkData.shape;
		this.chunkSpecialTypeField.text = this.chunkShape.ToString();
		this.SetNameText(this.chunkSpecialTypeField, this.chunkShape.ToString(), "Interface");
		this.CreateTiles();
		this.LoadData(chunkName);
		this.DeactivateLoadMenu();
	}

	public void PressedLoadLevelButton(ButtonHelper myButtonHelper)
	{
		this.CreateTiles();
		LevelData levelData = this.LoadFileLevel(myButtonHelper.scrollingButtonType);
		this.LoadLevelData(levelData.levelName, false);
		this.DeactivateLoadMenu();
	}

	public void PressedLoadCampaignButton(ButtonHelper myButtonHelper)
	{
		bool flag = false;
		if (this.scrollingMenuType == "LoadCampaignDownloads")
		{
			flag = true;
		}
		CampaignData campaignData = this.gc.menuGUI.LoadFileCampaign(myButtonHelper.scrollingButtonType, flag);
		this.LoadCampaignData(campaignData.campaignName);
		this.DeactivateLoadMenu();
	}

	public void PressedLoadChunkPackButton(ButtonHelper myButtonHelper)
	{
		bool flag = false;
		if (this.scrollingMenuType == "LoadChunkPackDownloads")
		{
			flag = true;
		}
		ChunkPackData chunkPackData = this.gc.menuGUI.LoadFileChunkPack(myButtonHelper.scrollingButtonType, flag);
		this.LoadChunkPack(chunkPackData.chunkPackName, false);
		this.DeactivateLoadMenu();
	}

	public void CreateLoadList()
	{
		this.ActivateLoadMenu();
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Chunks/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<ChunkData> list = new List<ChunkData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = files[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(text + "/Chunks/" + text2))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text + "/Chunks/" + text2, FileMode.Open);
					list.Add((ChunkData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load chunks data: " + text2);
				}
			}
			num++;
		}
		this.OpenLoadExtra(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateLoadListPrefab()
	{
		this.ActivateLoadMenu();
		List<ChunkData> list = new List<ChunkData>();
		foreach (ChunkData chunkData in this.chunkLoadBasic.chunkListBasic)
		{
			if (chunkData.description != "Lake" && chunkData.description != "Island")
			{
				list.Add(chunkData);
			}
		}
		foreach (ChunkData chunkData2 in this.chunkLoadBasic.chunkListBasic2)
		{
			list.Add(chunkData2);
		}
		this.numButtonsLoad = (float)list.Count;
		this.OpenLoadExtra(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public int GetScrollBarNum()
	{
		int num = -1;
		string text = this.scrollingMenuType;
		switch (text)
		{
		case "LoadCampaigns":
			num = 0;
			break;
		case "LoadLevels":
			num = 1;
			break;
		case "LoadFile":
			num = 2;
			break;
		case "LoadPrefab":
			num = 3;
			break;
		case "LoadObject":
			num = 4;
			break;
		case "LoadAgent":
			num = 5;
			break;
		case "LoadWall":
			num = 6;
			break;
		case "LoadFloor":
			num = 7;
			break;
		case "LoadLight":
			num = 8;
			break;
		case "LoadChunksPrefab":
			num = 9;
			break;
		case "LoadChunksFile":
			num = 10;
			break;
		case "LoadCampaignStack":
			num = 11;
			break;
		case "LoadLevelListCampaign":
			num = 12;
			break;
		case "LoadLevelFeatures":
			num = 13;
			break;
		case "LoadLevelThemes":
			num = 14;
			break;
		case "LoadLevelThemesChunk":
			num = 15;
			break;
		case "LoadDisasters":
			num = 16;
			break;
		case "LoadMusic":
			num = 17;
			break;
		case "LoadDifficulty":
			num = 18;
			break;
		case "LoadRandomizeLevelContent":
			num = 19;
			break;
		case "LoadMutatorsLevel":
			num = 20;
			break;
		case "LoadMutatorsCampaign":
			num = 21;
			break;
		case "LoadCharactersCampaign":
			num = 22;
			break;
		case "LoadCharactersCampaign2":
			num = 23;
			break;
		case "LoadCharactersCampaign3":
			num = 24;
			break;
		case "LoadCharactersCampaign4":
			num = 25;
			break;
		case "LoadCharactersTesting":
			num = 26;
			break;
		case "LoadGoal":
			num = 27;
			break;
		case "LoadDirection":
			num = 28;
			break;
		case "LoadProtectsProperty":
			num = 29;
			break;
		case "LoadChunkDescription":
			num = 30;
			break;
		case "LoadChunkSpecialType":
			num = 31;
			break;
		case "LoadQuests":
			num = 32;
			break;
		case "LoadChunkPacks":
			num = 33;
			break;
		case "LoadChunkPackChunks":
			num = 34;
			break;
		case "LoadRandomizeQuests":
			num = 35;
			break;
		case "LoadCampaignDownloads":
			num = 36;
			break;
		case "LoadChunkPackDownloads":
			num = 37;
			break;
		case "LoadExtraVarsDoor":
			num = 38;
			break;
		case "LoadExtraVarsFlameGrate":
			num = 39;
			break;
		case "LoadExtraVarsLaserEmitter":
			num = 40;
			break;
		case "LoadExtraVarsElevator":
			num = 41;
			break;
		case "LoadAllowTeleport":
			num = 42;
			break;
		case "LoadExtraVarsStringChest":
			num = 43;
			break;
		case "LoadExtraVarsString2Chest":
			num = 44;
			break;
		case "LoadExtraVarsString3Chest":
			num = 45;
			break;
		case "LoadExtraVarsStringAgentItems":
			num = 46;
			break;
		case "LoadExtraVarsStringAgentItems2":
			num = 47;
			break;
		case "LoadExtraVarsStringAgentItems3":
			num = 48;
			break;
		case "LoadChunkPacksToCampaign":
			num = 49;
			break;
		case "LoadUseOnlyChunkPacks":
			num = 50;
			break;
		case "LoadItem":
			num = 51;
			break;
		}
		return num;
	}

	private IEnumerator SetScrollBarPlacement()
	{
		yield return null;
		int scrollBarNum = this.GetScrollBarNum();
		if (scrollBarNum == -1)
		{
			this.scrollBarLoad.value = 1f;
		}
		else
		{
			this.scrollBarLoad.value = this.loadScrollbarPosAll[scrollBarNum];
		}
		yield break;
	}

	private LevelData LoadFileLevel(string fileName)
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Levels/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Levels/");
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(text + "/Levels/" + fileName + ".dat", FileMode.Open);
		LevelData levelData = (LevelData)binaryFormatter.Deserialize(fileStream);
		fileStream.Close();
		return levelData;
	}

	public void OpenLoadChunkPack()
	{
		this.ActivateLoadMenu();
		string text = "/ChunkPacks/";
		if (this.scrollingMenuType == "LoadChunkPackDownloads")
		{
			text = "/ChunkPackDownloads/";
		}
		string text2 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text2 + text))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text2 + text);
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text2 + text);
		DirectoryInfo[] directories = directoryInfo2.GetDirectories();
		this.numButtonsLoad = (float)directories.Length;
		List<string> list = new List<string>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text3 = directories[num].Name.ToString();
			if (!text3.Contains("Backup") && Directory.Exists(text2 + text + text3) && File.Exists(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" })))
			{
				try
				{
					list.Add(text3);
				}
				catch
				{
					Debug.LogError("Couldn't load chunk pack data: " + text3);
				}
			}
			num++;
		}
		base.StartCoroutine(this.SetScrollBarPlacement());
		if (list.Count <= 16)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			if (buttonData != null)
			{
				buttonData.isActive = false;
			}
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsDataLoad.Clear();
		float num2 = (float)(list.Count * 46);
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, num2);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num3 = -23f;
		for (int i = 0; i < list.Count; i++)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			buttonData2.resizeTextForBestFit = true;
			this.buttonsDataLoad.Add(buttonData2);
			num3 -= 46f;
			string text4 = string.Empty;
			text4 = list[i];
			buttonData2.scrollingButtonType = text4;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			if (this.scrollingMenuType == "LoadChunkPacksToCampaign")
			{
				for (int j = 0; j < this.curChunkPackToCampaignList.Count; j++)
				{
					if (this.curChunkPackToCampaignList[j].chunkPackName == buttonData2.scrollingButtonType)
					{
						buttonData2.scrollingHighlighted = true;
						buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
						break;
					}
				}
			}
		}
		for (int k = 0; k < this.buttonsDataLoad.Count; k++)
		{
			this.buttonsDataLoad[k].scrollingButtonNum = k;
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void OpenLoadExtra(List<ChunkData> dataList)
	{
		if (dataList.Count <= 16)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			if (buttonData != null)
			{
				buttonData.isActive = false;
			}
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsDataLoad.Clear();
		float num = (float)(dataList.Count * 46);
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, num);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num2 = -23f;
		List<ButtonData> list = new List<ButtonData>();
		string text = string.Empty;
		if (this.levelMode && this.scrollingMenuType == "LoadChunksPrefab")
		{
			ButtonData buttonData2;
			for (int i = 0; i < 6; i++)
			{
				buttonData2 = new ButtonData();
				buttonData2.isActive = true;
				buttonData2.agent = this.gc.playerAgent;
				buttonData2.resizeTextForBestFit = true;
				this.buttonsDataLoad.Add(buttonData2);
				num2 -= 46f;
				switch (i)
				{
				case 0:
					text = "Empty11";
					break;
				case 1:
					text = "Empty12";
					break;
				case 2:
					text = "Empty22";
					break;
				case 3:
					text = "Randomized11";
					break;
				case 4:
					text = "Randomized12";
					break;
				case 5:
					text = "Randomized22";
					break;
				}
				buttonData2.scrollingButtonType = text;
				buttonData2.buttonText = this.gc.nameDB.GetName(text, "Object");
				buttonData2.scrollingHighlighted = false;
				buttonData2.scrollingHighlighted2 = false;
				buttonData2.scrollingHighlighted3 = false;
				buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
				buttonData2.interactable = true;
				buttonData2.chunkData = null;
			}
			buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			buttonData2.resizeTextForBestFit = true;
			list.Add(buttonData2);
			num2 -= 46f;
			text = "------------------------";
			buttonData2.scrollingButtonType = text;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.chunkData = null;
		}
		for (int j = 0; j < dataList.Count; j++)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			buttonData2.resizeTextForBestFit = true;
			list.Add(buttonData2);
			num2 -= 46f;
			text = dataList[j].chunkName;
			buttonData2.scrollingButtonType = text;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.chunkData = dataList[j];
			if (this.scrollingMenuType == "LoadChunksPrefab" || this.scrollingMenuType == "LoadPrefab")
			{
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.chunkData.description, "Object") + "_";
				if (buttonData2.chunkData.shape != 5 && buttonData2.chunkData.shape != 6)
				{
					if (buttonData2.chunkData.shape > 0)
					{
						ButtonData buttonData3 = buttonData2;
						buttonData3.buttonText = buttonData3.buttonText + "1x1 (" + this.gc.nameDB.GetName("ChunkType" + buttonData2.chunkData.shape, "Interface") + ")_";
					}
					else
					{
						ButtonData buttonData4 = buttonData2;
						buttonData4.buttonText += "1x1_";
					}
				}
				else if (buttonData2.chunkData.shape == 5)
				{
					ButtonData buttonData5 = buttonData2;
					buttonData5.buttonText += "1x2_";
				}
				else if (buttonData2.chunkData.shape == 6)
				{
					ButtonData buttonData6 = buttonData2;
					buttonData6.buttonText += "2x2_";
				}
				int num3 = 0;
				for (int k = 0; k < list.Count; k++)
				{
					if (list[k].scrollingButtonType != "------------------------" && buttonData2.chunkData.description == list[k].chunkData.description && buttonData2.chunkData.shape == list[k].chunkData.shape)
					{
						num3++;
					}
				}
				ButtonData buttonData7 = buttonData2;
				buttonData7.buttonText += num3;
				if (buttonData2.chunkData.shape == 10)
				{
					buttonData2.buttonText = this.gc.nameDB.GetName("LevelStart", "Interface");
				}
				else if (buttonData2.chunkData.shape == 11)
				{
					buttonData2.buttonText = this.gc.nameDB.GetName("LevelEnd", "Interface");
				}
			}
			else
			{
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Object");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
			}
			if (this.chunkPacksMode)
			{
				foreach (ChunkData chunkData in this.curChunkPackList)
				{
					if (chunkData.chunkName == buttonData2.scrollingButtonType)
					{
						buttonData2.scrollingHighlighted = true;
						buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
						break;
					}
				}
			}
		}
		this.buttonsDataLoad.Sort();
		list.Sort();
		this.buttonsDataLoad.AddRange(list);
		for (int l = 0; l < this.buttonsDataLoad.Count; l++)
		{
			this.buttonsDataLoad[l].scrollingButtonNum = l;
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void OpenLoadCampaign()
	{
		this.ActivateLoadMenu();
		string text = "/Campaigns/";
		if (this.scrollingMenuType == "LoadCampaignDownloads")
		{
			text = "/CampaignDownloads/";
		}
		string text2 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text2 + text))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text2 + text);
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text2 + text);
		DirectoryInfo[] directories = directoryInfo2.GetDirectories();
		this.numButtonsLoad = (float)directories.Length;
		List<string> list = new List<string>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text3 = directories[num].Name.ToString();
			if (!text3.Contains("Backup") && Directory.Exists(text2 + text + text3) && File.Exists(string.Concat(new string[] { text2, text, text3, "/", text3, ".dat" })))
			{
				try
				{
					list.Add(text3);
				}
				catch
				{
					Debug.LogError("Couldn't load campaign data: " + text3);
				}
			}
			num++;
		}
		base.StartCoroutine(this.SetScrollBarPlacement());
		if (list.Count <= 16)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			if (buttonData != null)
			{
				buttonData.isActive = false;
			}
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsDataLoad.Clear();
		float num2 = (float)(list.Count * 46);
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, num2);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num3 = -23f;
		for (int i = 0; i < list.Count; i++)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			buttonData2.resizeTextForBestFit = true;
			this.buttonsDataLoad.Add(buttonData2);
			num3 -= 46f;
			string text4 = string.Empty;
			text4 = list[i];
			buttonData2.scrollingButtonType = text4;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
		}
		for (int j = 0; j < this.buttonsDataLoad.Count; j++)
		{
			this.buttonsDataLoad[j].scrollingButtonNum = j;
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void OpenLoadLevel()
	{
		this.ActivateLoadMenu();
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Levels/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Levels/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Levels/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<string> list = new List<string>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = files[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(text + "/Levels/" + text2))
			{
				try
				{
					list.Add(text2.Replace(".dat", string.Empty));
				}
				catch
				{
					Debug.LogError("Couldn't load level data: " + text2);
				}
			}
			num++;
		}
		base.StartCoroutine(this.SetScrollBarPlacement());
		if (list.Count <= 16)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			if (buttonData != null)
			{
				buttonData.isActive = false;
			}
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsDataLoad.Clear();
		float num2 = (float)(list.Count * 46);
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, num2);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num3 = -23f;
		if (this.scrollingMenuType == "LoadLevelListCampaign")
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			buttonData2.resizeTextForBestFit = true;
			this.buttonsDataLoad.Add(buttonData2);
			num3 -= 46f;
			string text3 = string.Empty;
			text3 = "None";
			buttonData2.scrollingButtonType = text3;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.levelData = null;
			if (this.curLevelNameList[this.curStackNum] == buttonData2.buttonText)
			{
				buttonData2.scrollingHighlighted = true;
				buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			ButtonData buttonData3 = new ButtonData();
			buttonData3.isActive = true;
			buttonData3.agent = this.gc.playerAgent;
			buttonData3.resizeTextForBestFit = true;
			this.buttonsDataLoad.Add(buttonData3);
			num3 -= 46f;
			string text4 = string.Empty;
			text4 = list[i];
			buttonData3.scrollingButtonType = text4;
			buttonData3.buttonText = buttonData3.scrollingButtonType;
			buttonData3.scrollingHighlighted = false;
			buttonData3.scrollingHighlighted2 = false;
			buttonData3.scrollingHighlighted3 = false;
			buttonData3.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData3.interactable = true;
			if (this.scrollingMenuType == "LoadLevelListCampaign" && this.curLevelNameList[this.curStackNum] == buttonData3.buttonText)
			{
				buttonData3.scrollingHighlighted = true;
				buttonData3.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
			}
		}
		for (int j = 0; j < this.buttonsDataLoad.Count; j++)
		{
			this.buttonsDataLoad[j].scrollingButtonNum = j;
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void OpenLoadLevelListCampaign()
	{
		this.ActivateLoadMenu();
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Levels/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Levels/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Levels/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<string> list = new List<string>();
		base.StartCoroutine(this.SetScrollBarPlacement());
		if (list.Count <= 16)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			if (buttonData != null)
			{
				buttonData.isActive = false;
			}
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsDataLoad.Clear();
		float num = (float)(list.Count * 46);
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, num);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num2 = -23f;
		for (int i = 0; i < list.Count; i++)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			buttonData2.resizeTextForBestFit = true;
			this.buttonsDataLoad.Add(buttonData2);
			num2 -= 46f;
			string text2 = string.Empty;
			text2 = list[i];
			buttonData2.scrollingButtonType = text2;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
		}
		for (int j = 0; j < this.buttonsDataLoad.Count; j++)
		{
			this.buttonsDataLoad[j].scrollingButtonNum = j;
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public IEnumerator MakeButtonsVisible2()
	{
		yield return null;
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			buttonData.canvasGroupAlpha = 1;
		}
		int posLoad = this.scrollerControllerLoad.myScroller.StartCellViewIndex;
		this.scrollBarLoad.value = 1f;
		yield break;
	}

	public void LoadData(string myFileName)
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!File.Exists(text + "/Chunks/" + myFileName + ".dat"))
		{
			myFileName = myFileName.Replace("_", " ");
			if (!File.Exists(text + "/Chunks/" + myFileName + ".dat"))
			{
				myFileName = myFileName.Replace(" ", "_");
			}
		}
		if (File.Exists(text + "/Chunks/" + myFileName + ".dat"))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(text + "/Chunks/" + myFileName + ".dat", FileMode.Open);
			ChunkData chunkData = (ChunkData)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
			this.LoadChunkData(chunkData, 0, 0, true, null);
			this.SetInitialCameraPos();
		}
	}

	public void LoadLevelData(string myFileName, bool lightLoad)
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!File.Exists(text + "/Levels/" + myFileName + ".dat"))
		{
			myFileName = myFileName.Replace("_", " ");
			if (!File.Exists(text + "/Levels/" + myFileName + ".dat"))
			{
				myFileName = myFileName.Replace(" ", "_");
			}
		}
		if (File.Exists(text + "/Levels/" + myFileName + ".dat"))
		{
			LevelData levelData = null;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(text + "/Levels/" + myFileName + ".dat", FileMode.Open);
			levelData = (LevelData)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
			if (lightLoad)
			{
				bool flag = true;
				foreach (LevelData levelData2 in this.curLevelList)
				{
					if (levelData2.levelName == levelData.levelName)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					this.curLevelList.Add(levelData);
				}
			}
			else
			{
				this.chunkNameField.text = levelData.levelName;
				try
				{
					this.levelTitleField.text = levelData.levelTitle;
				}
				catch
				{
				}
				this.chunkTiles.Clear();
				foreach (LevelEditorTileChunk levelEditorTileChunk in levelData.chunkTiles)
				{
					LevelEditorTile levelEditorTile = new LevelEditorTile();
					levelEditorTile.tileName = levelEditorTileChunk.tileName;
					levelEditorTile.chunkID = levelEditorTileChunk.chunkID;
					levelEditorTile.rotation = levelEditorTileChunk.rotation;
					levelEditorTile.directionX = levelEditorTileChunk.directionX;
					levelEditorTile.directionY = levelEditorTileChunk.directionY;
					levelEditorTile.specificQuest = levelEditorTileChunk.specificQuest;
					levelEditorTile.chunkMainTile = levelEditorTileChunk.chunkMainTile;
					try
					{
						levelEditorTile.chunkShape = levelEditorTileChunk.chunkShape;
					}
					catch
					{
					}
					levelEditorTile.description = levelEditorTileChunk.description;
					levelEditorTile.posX = levelEditorTileChunk.posX;
					levelEditorTile.posY = levelEditorTileChunk.posY;
					levelEditorTile.tileFilled = levelEditorTileChunk.tileFilled;
					this.chunkTiles.Add(levelEditorTile);
				}
				this.SetQuests();
				this.chunkDataLevelList = levelData.chunkList;
				this.curLevelFeatures = levelData.levelFeatures;
				this.curLevelMutators = levelData.levelMutators;
				this.curLevelDisaster = levelData.levelDisaster;
				this.curLevelMusic = levelData.levelMusic;
				this.curLevelDifficulty = levelData.levelDifficulty;
				this.curRandomizeLevelContent = levelData.randomizeLevelContent;
				this.curRandomizeQuests = levelData.randomizeQuests;
				try
				{
					this.curAllowTeleport = levelData.allowTeleport;
				}
				catch
				{
				}
				this.curLevelTheme = levelData.levelTheme;
				this.chunkIDCount = 0;
				foreach (LevelEditorTile levelEditorTile2 in this.chunkTiles)
				{
					if (levelEditorTile2.tileName == "Empty11" || levelEditorTile2.tileName == "Randomized11" || levelEditorTile2.tileName == "Empty12" || levelEditorTile2.tileName == "Randomized12" || levelEditorTile2.tileName == "Empty22" || levelEditorTile2.tileName == "Randomized22")
					{
						Debug.Log(string.Concat(new object[] { "LOAD: ", levelEditorTile2.tileName, " - ", levelEditorTile2.posX, " - ", levelEditorTile2.posY }));
						this.CreateRandomizedChunk(levelEditorTile2.tileName, levelEditorTile2.chunkShape, (int)levelEditorTile2.posX, (int)levelEditorTile2.posY, false);
					}
					else
					{
						bool flag2 = false;
						for (int i = 0; i < this.chunkLoadBasic.chunkListBasic.Count; i++)
						{
							if (this.chunkLoadBasic.chunkListBasic[i].chunkName == levelEditorTile2.tileName && levelEditorTile2.chunkMainTile)
							{
								this.LoadChunkData(this.chunkLoadBasic.chunkListBasic[i], (int)levelEditorTile2.posX, (int)levelEditorTile2.posY, false, levelEditorTile2);
								flag2 = true;
								bool flag3 = true;
								if (flag3)
								{
									this.chunkDataLevelList.Add(this.chunkLoadBasic.chunkListBasic[i]);
								}
								break;
							}
						}
						if (!flag2)
						{
							for (int j = 0; j < this.chunkLoadBasic.chunkListBasic2.Count; j++)
							{
								if (this.chunkLoadBasic.chunkListBasic2[j].chunkName == levelEditorTile2.tileName && levelEditorTile2.chunkMainTile)
								{
									this.LoadChunkData(this.chunkLoadBasic.chunkListBasic2[j], (int)levelEditorTile2.posX, (int)levelEditorTile2.posY, false, levelEditorTile2);
									flag2 = true;
									bool flag4 = true;
									if (flag4)
									{
										this.chunkDataLevelList.Add(this.chunkLoadBasic.chunkListBasic2[j]);
									}
									break;
								}
							}
						}
						if (!flag2)
						{
							foreach (ChunkData chunkData in this.chunkDataLevelList)
							{
								if (chunkData.chunkName == levelEditorTile2.tileName && levelEditorTile2.chunkMainTile)
								{
									Debug.Log(string.Concat(new object[] { "LOAD: ", chunkData.chunkName, " - ", levelEditorTile2.posX, " - ", levelEditorTile2.posY }));
									this.chunkShapelevelMode = 0;
									this.loadedChunkData = null;
									this.tileNameChunk.text = string.Empty;
									this.LoadChunkData(chunkData, (int)levelEditorTile2.posX, (int)levelEditorTile2.posY, false, levelEditorTile2);
									break;
								}
							}
						}
					}
				}
				foreach (LevelEditorTile levelEditorTile3 in this.chunkTiles)
				{
					if (levelEditorTile3.chunkID > this.chunkIDCount)
					{
						this.chunkIDCount = levelEditorTile3.chunkID;
					}
				}
				Debug.Log("CHUNKIDCOUNT: " + this.chunkIDCount);
				this.BuildAllTiles();
			}
		}
	}

	public void LoadCampaignData(string myFileName)
	{
		string text = Application.persistentDataPath;
		string text2 = "/Campaigns/";
		bool flag = false;
		if (this.scrollingMenuType == "LoadCampaignDownloads")
		{
			text2 = "/CampaignDownloads/";
			flag = true;
		}
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!File.Exists(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" })))
		{
			myFileName = myFileName.Replace("_", " ");
			if (!File.Exists(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" })))
			{
				myFileName = myFileName.Replace(" ", "_");
			}
		}
		if (File.Exists(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" })))
		{
			CampaignData campaignData = null;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" }), FileMode.Open);
			campaignData = (CampaignData)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
			this.chunkNameField.text = campaignData.campaignName;
			this.curLevelNameList = campaignData.levelNameList;
			while (this.curLevelNameList.Count < 100)
			{
				this.curLevelNameList.Add("None");
			}
			this.curLevelList = campaignData.levelList;
			try
			{
				this.curChunkPackToCampaignList = campaignData.chunkPackToCampaignList;
			}
			catch
			{
			}
			if (this.curChunkPackToCampaignList == null)
			{
				this.curChunkPackToCampaignList = new List<ChunkPackData>();
			}
			this.curCampaignMutatorList = campaignData.mutatorList;
			this.curCampaignCharacter = campaignData.character;
			this.curCampaignCharacter2 = campaignData.character2;
			this.curCampaignCharacter3 = campaignData.character3;
			this.curCampaignCharacter4 = campaignData.character4;
			this.curCustomCharacterData = campaignData.customCharacterData;
			this.curCustomCharacterData2 = campaignData.customCharacterData2;
			this.curCustomCharacterData3 = campaignData.customCharacterData3;
			this.curCustomCharacterData4 = campaignData.customCharacterData4;
			try
			{
				this.curUseOnlyChunkPacks = campaignData.useOnlyChunkPacks;
			}
			catch
			{
			}
			if (flag)
			{
				this.curPublishedFileID = PublishedFileId_t.Invalid;
				this.curPublishedFileName = string.Empty;
			}
			else
			{
				this.curPublishedFileID = campaignData.publishedFileID;
				this.curPublishedFileName = campaignData.publishedFileName;
			}
			this.curVersionNum = campaignData.versionNum;
		}
	}

	public void LoadChunkPack(string myFileName, bool lightLoad)
	{
		string text = Application.persistentDataPath;
		string text2 = "/ChunkPacks/";
		bool flag = false;
		if (this.scrollingMenuType == "LoadChunkPackDownloads")
		{
			text2 = "/ChunkPackDownloads/";
			flag = true;
		}
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!File.Exists(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" })))
		{
			myFileName = myFileName.Replace("_", " ");
			if (!File.Exists(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" })))
			{
				myFileName = myFileName.Replace(" ", "_");
			}
		}
		Debug.Log(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" }));
		if (File.Exists(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" })))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(string.Concat(new string[] { text, text2, myFileName, "/", myFileName, ".dat" }), FileMode.Open);
			ChunkPackData chunkPackData = (ChunkPackData)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
			if (lightLoad)
			{
				this.curChunkPackToCampaignList.Add(chunkPackData);
			}
			else
			{
				this.chunkNameField.text = chunkPackData.chunkPackName;
				this.curChunkPackList = chunkPackData.chunkList;
				this.curVersionNum = chunkPackData.versionNum;
				if (flag)
				{
					this.curPublishedFileID = PublishedFileId_t.Invalid;
					this.curPublishedFileName = string.Empty;
				}
				else
				{
					this.curPublishedFileID = chunkPackData.publishedFileID;
					this.curPublishedFileName = chunkPackData.publishedFileName;
				}
			}
		}
	}

	public void ClearTileRanges(int xPos, int yPos, int myShape, int myRotation, bool reallyClearing)
	{
		this.ClearTileRange(this.wallTiles, false, xPos, yPos, myShape, myRotation, reallyClearing);
		this.ClearTileRange(this.floorTiles, false, xPos, yPos, myShape, myRotation, reallyClearing);
		this.ClearTileRange(this.floorTiles2, false, xPos, yPos, myShape, myRotation, reallyClearing);
		this.ClearTileRange(this.floorTiles3, false, xPos, yPos, myShape, myRotation, reallyClearing);
		this.ClearTileRange(this.objectTiles, true, xPos, yPos, myShape, myRotation, reallyClearing);
		this.ClearTileRange(this.agentTiles, true, xPos, yPos, myShape, myRotation, reallyClearing);
		this.ClearTileRange(this.lightTiles, true, xPos, yPos, myShape, myRotation, reallyClearing);
		this.ClearTileRange(this.patrolPointTiles, true, xPos, yPos, myShape, myRotation, reallyClearing);
		this.ClearTileRange(this.itemTiles, true, xPos, yPos, myShape, myRotation, reallyClearing);
	}

	public void ClearTileRange(List<LevelEditorTile> tileList, bool inBetweenTiles, int xPos, int yPos, int myShape, int myRotation, bool reallyClearing)
	{
		int num = 0;
		int num2 = 15;
		int num3 = 0;
		int num4 = 15;
		if (myShape == 5)
		{
			if (myRotation == 0)
			{
				num4 = 31;
			}
			else
			{
				num2 = 31;
			}
		}
		else if (myShape == 6)
		{
			num2 = 31;
			num4 = 31;
		}
		num += 16 * xPos;
		num2 += 16 * xPos;
		num3 += 16 * yPos;
		num4 += 16 * yPos;
		if (inBetweenTiles)
		{
			num *= 2;
			num2 *= 2;
			num3 *= 2;
			num4 *= 2;
		}
		int spriteIdByName = this.wallSprites.GetSpriteIdByName("NewWallsBorder/1");
		for (int i = 0; i < tileList.Count; i++)
		{
			LevelEditorTile levelEditorTile = tileList[i];
			if (levelEditorTile.posX >= (float)num && levelEditorTile.posX <= (float)num2 && levelEditorTile.posY >= (float)num3 && levelEditorTile.posY <= (float)num4 && levelEditorTile.tileType != "Level")
			{
				levelEditorTile.tileFilled = false;
				levelEditorTile.tileName = string.Empty;
				if (levelEditorTile.tileType == "Walls" && reallyClearing)
				{
					try
					{
						levelEditorTile.tileMap.SetTile((int)levelEditorTile.posX, (int)levelEditorTile.posY, 0, spriteIdByName);
					}
					catch
					{
					}
				}
				else
				{
					try
					{
						levelEditorTile.tileMap.ClearTile((int)levelEditorTile.posX, (int)levelEditorTile.posY, 0);
					}
					catch
					{
					}
				}
			}
		}
	}

	public void BuildAllTiles()
	{
		this.tilemapFloor.Build();
		this.tilemapFloor2.Build();
		this.tilemapFloor3.Build();
		this.tilemapWall.Build();
		this.tilemapPatrolPoint.Build();
		this.tilemapItem.Build();
		this.tilemapLight.Build();
		this.tilemapObject.Build();
		this.tilemapAgent.Build();
		this.tilemapSelectionBox.Build();
		this.UpdateInterface(false);
	}

	public void FillChunkPreviewWindow(ChunkData chunkData, bool editorPreview)
	{
		if (chunkData == null)
		{
			if (editorPreview)
			{
				this.chunkPreviewImageEditor.SetActive(false);
			}
			else
			{
				this.chunkPreviewImage.SetActive(false);
			}
		}
		else
		{
			if (editorPreview)
			{
				this.chunkPreviewImageEditor.SetActive(true);
			}
			int num = 16;
			int num2 = 16;
			if (chunkData.shape == 5)
			{
				num = 32;
				num2 = 32;
			}
			else if (chunkData.shape == 6)
			{
				num = 32;
				num2 = 32;
			}
			Texture2D texture2D = new Texture2D(num, num2);
			texture2D.filterMode = FilterMode.Point;
			Color black = Color.black;
			Color gray = Color.gray;
			int num3 = 480;
			int num4 = 15;
			int num5 = 0;
			int num6 = 480;
			int num7 = 15;
			int num8 = 0;
			if (chunkData.shape == 5)
			{
				num6 *= 2;
				num7 *= 2;
				num8 = 1;
			}
			else if (chunkData.shape == 6)
			{
				num3 *= 2;
				num4 *= 2;
				num5 = 1;
				num6 *= 2;
				num7 *= 2;
				num8 = 1;
			}
			int num9 = 0;
			if (chunkData.shape == 5)
			{
				num9 = 8;
			}
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			string empty = string.Empty;
			if (this.rotationChunk.text != string.Empty)
			{
				num10 = int.Parse(this.rotationChunk.text);
			}
			if (this.directionXChunk.text != string.Empty)
			{
				num11 = int.Parse(this.directionXChunk.text);
			}
			if (this.directionYChunk.text != string.Empty)
			{
				num12 = int.Parse(this.directionYChunk.text);
			}
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					texture2D.SetPixel(i, j, gray);
				}
			}
			foreach (SpawnerBasic spawnerBasic in chunkData.spawnerList)
			{
				if (spawnerBasic.spawnerType == "Wall")
				{
					spawnerBasic.simplePosX = (spawnerBasic.myPosX + (float)num3) / (float)(num3 * 2) * (float)num4 + (float)num5;
					spawnerBasic.simplePosY = (spawnerBasic.myPosY + (float)num6) / (float)(num6 * 2) * (float)num7 + (float)num8;
					spawnerBasic.leftPos = (int)(spawnerBasic.simplePosX - spawnerBasic.myScaleX / 2f + 0.5f);
					spawnerBasic.rightPos = (int)(spawnerBasic.simplePosX + spawnerBasic.myScaleX / 2f - 0.5f);
					spawnerBasic.topPos = (int)(spawnerBasic.simplePosY - spawnerBasic.myScaleY / 2f + 0.5f);
					spawnerBasic.bottomPos = (int)(spawnerBasic.simplePosY + spawnerBasic.myScaleY / 2f - 0.5f);
					if (editorPreview)
					{
						if (num11 == 1)
						{
							if (chunkData.shape != 5 && chunkData.shape != 6)
							{
								spawnerBasic.leftPos = 15 - spawnerBasic.leftPos;
								spawnerBasic.rightPos = 15 - spawnerBasic.rightPos;
							}
							else if (chunkData.shape == 5)
							{
								spawnerBasic.leftPos = 15 - spawnerBasic.leftPos;
								spawnerBasic.rightPos = 15 - spawnerBasic.rightPos;
							}
							else if (chunkData.shape == 6)
							{
								spawnerBasic.leftPos = 31 - spawnerBasic.leftPos;
								spawnerBasic.rightPos = 31 - spawnerBasic.rightPos;
							}
						}
						if (num12 == 1)
						{
							if (chunkData.shape != 5 && chunkData.shape != 6)
							{
								spawnerBasic.topPos = 15 - spawnerBasic.topPos;
								spawnerBasic.bottomPos = 15 - spawnerBasic.bottomPos;
							}
							else if (chunkData.shape == 5)
							{
								spawnerBasic.topPos = 31 - spawnerBasic.topPos;
								spawnerBasic.bottomPos = 31 - spawnerBasic.bottomPos;
							}
							else if (chunkData.shape == 6)
							{
								spawnerBasic.topPos = 31 - spawnerBasic.topPos;
								spawnerBasic.bottomPos = 31 - spawnerBasic.bottomPos;
							}
						}
						if (num10 == 1)
						{
							int leftPos = spawnerBasic.leftPos;
							if (chunkData.shape != 5 && chunkData.shape != 6)
							{
								spawnerBasic.leftPos = 15 - spawnerBasic.topPos;
							}
							else if (chunkData.shape == 5)
							{
								spawnerBasic.leftPos = 31 - spawnerBasic.topPos - 8;
							}
							else if (chunkData.shape == 6)
							{
								spawnerBasic.leftPos = 31 - spawnerBasic.topPos;
							}
							spawnerBasic.topPos = leftPos;
							int rightPos = spawnerBasic.rightPos;
							if (chunkData.shape != 5 && chunkData.shape != 6)
							{
								spawnerBasic.rightPos = 15 - spawnerBasic.bottomPos;
							}
							else if (chunkData.shape == 5)
							{
								spawnerBasic.rightPos = 31 - spawnerBasic.bottomPos - 8;
							}
							else if (chunkData.shape == 6)
							{
								spawnerBasic.rightPos = 31 - spawnerBasic.bottomPos;
							}
							spawnerBasic.bottomPos = rightPos;
						}
						if (spawnerBasic.leftPos > spawnerBasic.rightPos)
						{
							int leftPos2 = spawnerBasic.leftPos;
							spawnerBasic.leftPos = spawnerBasic.rightPos;
							spawnerBasic.rightPos = leftPos2;
						}
						if (spawnerBasic.topPos > spawnerBasic.bottomPos)
						{
							int topPos = spawnerBasic.topPos;
							spawnerBasic.topPos = spawnerBasic.bottomPos;
							spawnerBasic.bottomPos = topPos;
						}
						if (num10 == 1 && chunkData.shape == 5)
						{
							spawnerBasic.topPos += 8;
							spawnerBasic.bottomPos += 8;
						}
					}
					for (int k = spawnerBasic.leftPos; k <= spawnerBasic.rightPos; k++)
					{
						for (int l = spawnerBasic.topPos; l <= spawnerBasic.bottomPos; l++)
						{
							texture2D.SetPixel(k + num9, l, black);
						}
					}
				}
			}
			texture2D.Apply();
			Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)num, (float)num2), new Vector2(0f, 0f), 0.1f);
			if (editorPreview)
			{
				this.chunkPreviewImageEditor.transform.Find("ChunkPreviewImageMap").GetComponent<Image>().sprite = sprite;
			}
			else
			{
				this.chunkPreviewImage.transform.Find("ChunkPreviewImageMap").GetComponent<Image>().sprite = sprite;
			}
		}
	}

	public void LoadChunkData(ChunkData data, int xPos, int yPos, bool doBuildAll, LevelEditorTile myTile)
	{
		this.chunkName = data.chunkName;
		this.chunkShape = data.shape;
		this.chunkSpecialTypeField.text = this.chunkShape.ToString();
		this.SetNameText(this.chunkSpecialTypeField, this.chunkShape.ToString(), "Interface");
		this.chunkDescription = data.description;
		if (!this.levelMode && !this.campaignMode && !this.chunkPacksMode)
		{
			this.chunkNameField.text = this.chunkName;
			this.chunkDescriptionField.text = this.chunkDescription;
			this.SetNameText(this.chunkDescriptionField, this.chunkDescription, "Object");
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string text = string.Empty;
		if (myTile != null)
		{
			num = myTile.rotation;
			num2 = myTile.directionX;
			num3 = myTile.directionY;
			text = myTile.specificQuest;
		}
		else
		{
			if (this.rotationChunk.text != string.Empty)
			{
				num = int.Parse(this.rotationChunk.text);
			}
			if (this.directionXChunk.text != string.Empty)
			{
				num2 = int.Parse(this.directionXChunk.text);
			}
			if (this.directionYChunk.text != string.Empty)
			{
				num3 = int.Parse(this.directionYChunk.text);
			}
			if (this.specificQuestChunk.text != string.Empty)
			{
				text = this.specificQuestChunk.text;
			}
		}
		List<int> list = new List<int>();
		for (int i = 0; i < data.spawnerList.Count; i++)
		{
			SpawnerBasic spawnerBasic = data.spawnerList[i];
			if (spawnerBasic.spawnerType == "Floor" && spawnerBasic.floorLayer == 0 && (spawnerBasic.spawnerName == "Disposal" || spawnerBasic.spawnerName == "ConveyorBelt" || spawnerBasic.spawnerName == "Hole" || spawnerBasic.spawnerName == "Water" || spawnerBasic.spawnerName == "Pool"))
			{
				spawnerBasic.floorLayer = 1;
			}
		}
		for (int j = 0; j < data.spawnerList.Count; j++)
		{
			SpawnerBasic spawnerBasic2 = data.spawnerList[j];
			if (spawnerBasic2.spawnerType == "Floor" && spawnerBasic2.floorLayer != 0 && !list.Contains(spawnerBasic2.floorLayer))
			{
				list.Add(spawnerBasic2.floorLayer);
			}
		}
		this.ClearTileRanges(xPos, yPos, data.shape, num, false);
		for (int k = 0; k < data.spawnerList.Count; k++)
		{
			SpawnerBasic spawnerBasic3 = data.spawnerList[k];
			List<LevelEditorTile> list2 = new List<LevelEditorTile>();
			string spawnerType = spawnerBasic3.spawnerType;
			switch (spawnerType)
			{
			case "Wall":
				list2 = this.wallTiles;
				break;
			case "Floor":
				if (spawnerBasic3.floorLayer == 0)
				{
					list2 = this.floorTiles;
				}
				if (list.Count > 0 && spawnerBasic3.floorLayer == list[0])
				{
					list2 = this.floorTiles2;
				}
				if (list.Count > 1 && spawnerBasic3.floorLayer != 0 && spawnerBasic3.floorLayer != list[0])
				{
					list2 = this.floorTiles3;
				}
				break;
			case "Object":
				list2 = this.objectTiles;
				break;
			case "Agent":
				list2 = this.agentTiles;
				break;
			case "Light":
				list2 = this.lightTiles;
				break;
			case "PatrolPoint":
				list2 = this.patrolPointTiles;
				break;
			case "Item":
				list2 = this.itemTiles;
				break;
			}
			int num5 = 480;
			int num6 = 15;
			int num7 = 0;
			int num8 = 0;
			int num9 = 480;
			int num10 = 15;
			int num11 = 0;
			int num12 = 0;
			if (this.chunkShape == 5)
			{
				num9 *= 2;
				num10 *= 2;
				num11 = -1;
				num12 = 1;
			}
			else if (this.chunkShape == 6)
			{
				num5 *= 2;
				num6 *= 2;
				num7 = -1;
				num8 = 1;
				num9 *= 2;
				num10 *= 2;
				num11 = -1;
				num12 = 1;
			}
			if (spawnerBasic3.spawnerType == "Wall" || spawnerBasic3.spawnerType == "Floor")
			{
				bool flag = true;
				bool flag2 = true;
				if (flag2)
				{
					spawnerBasic3.simplePosX = (spawnerBasic3.myPosX + (float)num5) / (float)(num5 * 2) * (float)num6 + (float)num8;
					spawnerBasic3.simplePosY = (spawnerBasic3.myPosY + (float)num9) / (float)(num9 * 2) * (float)num10 + (float)num12;
				}
				if (flag)
				{
					spawnerBasic3.leftPos = (int)(spawnerBasic3.simplePosX - spawnerBasic3.myScaleX / 2f + 0.5f);
					spawnerBasic3.rightPos = (int)(spawnerBasic3.simplePosX + spawnerBasic3.myScaleX / 2f - 0.5f);
					spawnerBasic3.topPos = (int)(spawnerBasic3.simplePosY - spawnerBasic3.myScaleY / 2f + 0.5f);
					spawnerBasic3.bottomPos = (int)(spawnerBasic3.simplePosY + spawnerBasic3.myScaleY / 2f - 0.5f);
					if (this.levelMode)
					{
						if (num2 == 1)
						{
							if (this.chunkShape != 5 && this.chunkShape != 6)
							{
								spawnerBasic3.leftPos = 15 - spawnerBasic3.leftPos;
								spawnerBasic3.rightPos = 15 - spawnerBasic3.rightPos;
							}
							else if (this.chunkShape == 5)
							{
								spawnerBasic3.leftPos = 15 - spawnerBasic3.leftPos;
								spawnerBasic3.rightPos = 15 - spawnerBasic3.rightPos;
							}
							else if (this.chunkShape == 6)
							{
								spawnerBasic3.leftPos = 31 - spawnerBasic3.leftPos;
								spawnerBasic3.rightPos = 31 - spawnerBasic3.rightPos;
							}
						}
						if (num3 == 1)
						{
							if (this.chunkShape != 5 && this.chunkShape != 6)
							{
								spawnerBasic3.topPos = 15 - spawnerBasic3.topPos;
								spawnerBasic3.bottomPos = 15 - spawnerBasic3.bottomPos;
							}
							else if (this.chunkShape == 5)
							{
								spawnerBasic3.topPos = 31 - spawnerBasic3.topPos;
								spawnerBasic3.bottomPos = 31 - spawnerBasic3.bottomPos;
							}
							else if (this.chunkShape == 6)
							{
								spawnerBasic3.topPos = 31 - spawnerBasic3.topPos;
								spawnerBasic3.bottomPos = 31 - spawnerBasic3.bottomPos;
							}
						}
						if (num == 1)
						{
							int leftPos = spawnerBasic3.leftPos;
							if (this.chunkShape != 5 && this.chunkShape != 6)
							{
								spawnerBasic3.leftPos = 15 - spawnerBasic3.topPos;
							}
							else if (this.chunkShape == 5)
							{
								spawnerBasic3.leftPos = 31 - spawnerBasic3.topPos;
							}
							else if (this.chunkShape == 6)
							{
								spawnerBasic3.leftPos = 31 - spawnerBasic3.topPos;
							}
							spawnerBasic3.topPos = leftPos;
							int rightPos = spawnerBasic3.rightPos;
							if (this.chunkShape != 5 && this.chunkShape != 6)
							{
								spawnerBasic3.rightPos = 15 - spawnerBasic3.bottomPos;
							}
							else if (this.chunkShape == 5)
							{
								spawnerBasic3.rightPos = 31 - spawnerBasic3.bottomPos;
							}
							else if (this.chunkShape == 6)
							{
								spawnerBasic3.rightPos = 31 - spawnerBasic3.bottomPos;
							}
							spawnerBasic3.bottomPos = rightPos;
						}
						if (spawnerBasic3.leftPos > spawnerBasic3.rightPos)
						{
							int leftPos2 = spawnerBasic3.leftPos;
							spawnerBasic3.leftPos = spawnerBasic3.rightPos;
							spawnerBasic3.rightPos = leftPos2;
						}
						if (spawnerBasic3.topPos > spawnerBasic3.bottomPos)
						{
							int topPos = spawnerBasic3.topPos;
							spawnerBasic3.topPos = spawnerBasic3.bottomPos;
							spawnerBasic3.bottomPos = topPos;
						}
						spawnerBasic3.leftPos += 16 * xPos;
						spawnerBasic3.rightPos += 16 * xPos;
						spawnerBasic3.topPos += 16 * yPos;
						spawnerBasic3.bottomPos += 16 * yPos;
					}
				}
				int num13 = 16;
				if (this.levelMode)
				{
					num13 = 160;
				}
				else if (this.chunkShape == 6)
				{
					num13 = 32;
				}
				for (int l = spawnerBasic3.leftPos; l <= spawnerBasic3.rightPos; l++)
				{
					for (int m = spawnerBasic3.topPos; m <= spawnerBasic3.bottomPos; m++)
					{
						int num14 = Mathf.Clamp(l + m * num13, 0, list2.Count - 1);
						list2[num14] = this.FillTile(list2[num14], spawnerBasic3);
					}
				}
			}
			else if ((spawnerBasic3.spawnerName != string.Empty || spawnerBasic3.spawnerType == "PatrolPoint") && spawnerBasic3.spawnerName != "FakeObject")
			{
				bool flag3 = true;
				if (flag3)
				{
					spawnerBasic3.simplePosX = Mathf.Round((spawnerBasic3.myPosX + (float)num5) / (float)(num5 * 2) * (float)num6 * 2f + (float)num7 + (float)(num8 * 2));
					spawnerBasic3.simplePosY = Mathf.Round((spawnerBasic3.myPosY + (float)num9) / (float)(num9 * 2) * (float)num10 * 2f + (float)num11 + (float)(num12 * 2));
				}
				if (this.levelMode)
				{
					float simplePosX = spawnerBasic3.simplePosX;
					float simplePosY = spawnerBasic3.simplePosY;
					if (num2 == 1)
					{
						if (this.chunkShape != 5 && this.chunkShape != 6)
						{
							spawnerBasic3.simplePosX = 30f - spawnerBasic3.simplePosX;
						}
						else if (this.chunkShape == 5)
						{
							spawnerBasic3.simplePosX = 30f - spawnerBasic3.simplePosX;
						}
						else if (this.chunkShape == 6)
						{
							spawnerBasic3.simplePosX = 62f - spawnerBasic3.simplePosX;
						}
					}
					if (num3 == 1)
					{
						if (this.chunkShape != 5 && this.chunkShape != 6)
						{
							spawnerBasic3.simplePosY = 30f - spawnerBasic3.simplePosY;
						}
						else if (this.chunkShape == 5)
						{
							spawnerBasic3.simplePosY = 62f - spawnerBasic3.simplePosY;
						}
						else if (this.chunkShape == 6)
						{
							spawnerBasic3.simplePosY = 62f - spawnerBasic3.simplePosY;
						}
					}
					if (num == 1)
					{
						float simplePosX2 = spawnerBasic3.simplePosX;
						if (this.chunkShape != 5 && this.chunkShape != 6)
						{
							spawnerBasic3.simplePosX = 30f - spawnerBasic3.simplePosY;
						}
						else if (this.chunkShape == 5)
						{
							spawnerBasic3.simplePosX = 62f - spawnerBasic3.simplePosY;
						}
						else if (this.chunkShape == 6)
						{
							spawnerBasic3.simplePosX = 62f - spawnerBasic3.simplePosY;
						}
						spawnerBasic3.simplePosY = simplePosX2;
					}
					spawnerBasic3.simplePosX += (float)(32 * xPos);
					spawnerBasic3.simplePosY += (float)(32 * yPos);
				}
				int num15 = 32;
				if (this.levelMode)
				{
					num15 = 320;
				}
				else if (this.chunkShape == 6)
				{
					num15 = 64;
				}
				list2[(int)spawnerBasic3.simplePosX + (int)spawnerBasic3.simplePosY * num15] = this.FillTile(list2[(int)spawnerBasic3.simplePosX + (int)spawnerBasic3.simplePosY * num15], spawnerBasic3);
			}
		}
		if (this.levelMode)
		{
		}
		if (doBuildAll)
		{
			this.BuildAllTiles();
		}
		if (data.customCharacterList != null)
		{
			for (int n = 0; n < data.customCharacterList.Count; n++)
			{
				bool flag4 = true;
				for (int num16 = 0; num16 < this.customCharacterList.Count; num16++)
				{
					if (this.customCharacterList[num16].characterName == data.customCharacterList[n].characterName)
					{
						flag4 = false;
						break;
					}
				}
				if (flag4)
				{
					this.customCharacterList.Add(data.customCharacterList[n]);
				}
			}
		}
	}

	public void CreateRandomizedChunk(string myName, int myShape, int xPos, int yPos, bool doBuildAll)
	{
		this.chunkName = myName;
		this.chunkShape = myShape;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string text = string.Empty;
		if (this.rotationChunk.text != string.Empty)
		{
			num = int.Parse(this.rotationChunk.text);
		}
		if (this.directionXChunk.text != string.Empty)
		{
			num2 = int.Parse(this.directionXChunk.text);
		}
		if (this.directionYChunk.text != string.Empty)
		{
			num3 = int.Parse(this.directionYChunk.text);
		}
		if (this.specificQuestChunk.text != string.Empty)
		{
			text = this.specificQuestChunk.text;
		}
		List<int> list = new List<int>();
		this.ClearTileRanges(xPos, yPos, myShape, num, false);
		int num4 = 480;
		int num5 = 15;
		int num6 = 480;
		int num7 = 15;
		if (this.chunkShape == 5)
		{
			num6 *= 2;
			num7 *= 2;
		}
		else if (this.chunkShape == 6)
		{
			num4 *= 2;
			num5 *= 2;
			num6 *= 2;
			num7 *= 2;
		}
		int num8 = 0;
		int num9 = 15;
		int num10 = 0;
		int num11 = 15;
		if (this.chunkShape == 5)
		{
			num11 = 31;
		}
		else if (this.chunkShape == 6)
		{
			num9 = 31;
			num11 = 31;
		}
		if (num2 == 1)
		{
			if (this.chunkShape != 5 && this.chunkShape != 6)
			{
				num8 = 15 - num8;
				num9 = 15 - num9;
			}
			else if (this.chunkShape == 5)
			{
				num8 = 15 - num8;
				num9 = 15 - num9;
			}
			else if (this.chunkShape == 6)
			{
				num8 = 31 - num8;
				num9 = 31 - num9;
			}
		}
		if (num3 == 1)
		{
			if (this.chunkShape != 5 && this.chunkShape != 6)
			{
				num10 = 15 - num10;
				num11 = 15 - num11;
			}
			else if (this.chunkShape == 5)
			{
				num10 = 31 - num10;
				num11 = 31 - num11;
			}
			else if (this.chunkShape == 6)
			{
				num10 = 31 - num10;
				num11 = 31 - num11;
			}
		}
		if (num == 1)
		{
			int num12 = num8;
			if (this.chunkShape != 5 && this.chunkShape != 6)
			{
				num8 = 15 - num10;
			}
			else if (this.chunkShape == 5)
			{
				num8 = 31 - num10;
			}
			else if (this.chunkShape == 6)
			{
				num8 = 31 - num10;
			}
			num10 = num12;
			int num13 = num9;
			if (this.chunkShape != 5 && this.chunkShape != 6)
			{
				num9 = 15 - num11;
			}
			else if (this.chunkShape == 5)
			{
				num9 = 31 - num11;
			}
			else if (this.chunkShape == 6)
			{
				num9 = 31 - num11;
			}
			num11 = num13;
		}
		if (num8 > num9)
		{
			int num14 = num8;
			num8 = num9;
			num9 = num14;
		}
		if (num10 > num11)
		{
			int num15 = num10;
			num10 = num11;
			num11 = num15;
		}
		num8 += 16 * xPos;
		num9 += 16 * xPos;
		num10 += 16 * yPos;
		num11 += 16 * yPos;
		for (int i = num8; i <= num9; i++)
		{
			for (int j = num10; j <= num11; j++)
			{
				for (int k = 0; k < this.floorTiles.Count; k++)
				{
					if (this.floorTiles[k].posX == (float)i && this.floorTiles[k].posY == (float)j)
					{
						SpawnerBasic spawnerBasic = new SpawnerBasic();
						if (myName.Contains("Empty"))
						{
							if (i == num8 || i == num9 || j == num10 || j == num11)
							{
								spawnerBasic.spawnerName = "RedRug";
							}
							else
							{
								spawnerBasic.spawnerName = "GreenRug";
							}
						}
						else if (i == num8 || i == num9 || j == num10 || j == num11)
						{
							spawnerBasic.spawnerName = "DarkBlueRug";
						}
						else
						{
							spawnerBasic.spawnerName = "PurpleRug";
						}
						this.floorTiles[k] = this.FillTile(this.floorTiles[k], spawnerBasic);
						break;
					}
				}
			}
		}
		if (doBuildAll)
		{
			this.BuildAllTiles();
		}
	}

	public LevelEditorTile FillTile(LevelEditorTile myTile, SpawnerBasic mySpawner)
	{
		myTile.tileName = mySpawner.spawnerName;
		myTile.extraVar = mySpawner.extraVar;
		try
		{
			myTile.extraVarString = mySpawner.extraVarString;
			myTile.extraVarString2 = mySpawner.extraVarString2;
			myTile.extraVarString3 = mySpawner.extraVarString3;
			myTile.extraVarString4 = mySpawner.extraVarString4;
		}
		catch
		{
		}
		if (!this.levelMode)
		{
			myTile.spawnChance = mySpawner.spawnChance;
			if (myTile.spawnChance2 == 0)
			{
				myTile.spawnChance2 = mySpawner.spawnChance2;
			}
			if (myTile.spawnChance3 == 0)
			{
				myTile.spawnChance3 = mySpawner.spawnChance3;
			}
			if (mySpawner.important)
			{
				myTile.important = 1;
			}
			else
			{
				myTile.important = 0;
			}
			myTile.ownerID = mySpawner.ownerID;
			myTile.ownedByID = mySpawner.ownedByID;
			myTile.multipleInChunk = mySpawner.multipleInChunk;
			myTile.prison = mySpawner.prison;
			myTile.floorLayer = mySpawner.floorLayer;
			myTile.protectsProperty = mySpawner.protectsProperty;
			myTile.patrolNum = mySpawner.patrolNum;
			myTile.pointNum = mySpawner.pointNum;
			try
			{
				myTile.objectCount = mySpawner.itemCount;
			}
			catch
			{
			}
			myTile.oneOfEachScene = mySpawner.oneOfEachScene;
			myTile.direction = mySpawner.direction;
			myTile.defaultGoal = mySpawner.defaultGoal;
			myTile.lightSize = mySpawner.lightSize;
			myTile.lightSizeMedX = mySpawner.lightSizeMedX;
			myTile.lightSizeMedY = mySpawner.lightSizeMedY;
			if (mySpawner.onlyFull)
			{
				myTile.onlyFull = 1;
			}
			else
			{
				myTile.onlyFull = 0;
			}
			if (mySpawner.onlyMed)
			{
				myTile.onlyMed = 1;
			}
			else
			{
				myTile.onlyMed = 0;
			}
			if (mySpawner.scenarioChoice == "ScenarioDifficulty1")
			{
				myTile.spawnDifficulty1 = true;
				myTile.spawnChance = mySpawner.spawnChance;
			}
			if (mySpawner.scenarioChoice == "ScenarioDifficulty2" && mySpawner.spawnChance2 == 0)
			{
				myTile.spawnChance2 = myTile.spawnChance;
				if (!myTile.spawnDifficulty1)
				{
					myTile.spawnChance = 0;
				}
			}
			if (mySpawner.scenarioChoice == "ScenarioDifficulty3" && mySpawner.spawnChance3 == 0)
			{
				myTile.spawnChance3 = myTile.spawnChance;
				if (!myTile.spawnDifficulty1)
				{
					myTile.spawnChance = 0;
				}
			}
			myTile.scenarioChoice = mySpawner.scenarioChoice;
		}
		string spawnerType = mySpawner.spawnerType;
		switch (spawnerType)
		{
		case "Walls":
			myTile.tileType = "Wall";
			break;
		case "Floors":
			myTile.tileType = "Floor";
			break;
		case "Objects":
			myTile.tileType = "Object";
			break;
		case "Agents":
			myTile.tileType = "Agent";
			break;
		case "Lights":
			myTile.tileType = "Light";
			break;
		case "PatrolPoints":
			myTile.tileType = "PatrolPoint";
			break;
		case "Items":
			myTile.tileType = "Item";
			break;
		}
		myTile.tileFilled = true;
		this.SetTileImage(myTile);
		return myTile;
	}

	public void OpenWorkshopSubmission()
	{
		if (!this.gc.usingGog && !this.gc.usingUWP && this.gc.sessionDataBig.usingSteam)
		{
			if (this.CheckCanSave())
			{
				this.workshopSubmission.SetActive(true);
				Toggle component = this.workshopSubmission.transform.Find("WorkshopPublishAsNew").transform.Find("Checkbox").GetComponent<Toggle>();
				this.workshopSubmission.transform.Find("WorkshopContentName").GetComponent<InputField>().text = this.curPublishedFileName;
				string name = this.gc.nameDB.GetName("WorkshopContentImage", "Interface");
				string text = Application.persistentDataPath;
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				string text2 = text + "/Campaigns/" + this.chunkNameField.text + "/";
				if (this.chunkPacksMode)
				{
					text2 = text + "/ChunkPacks/" + this.chunkNameField.text + "/";
				}
				this.workshopSubmission.transform.Find("WorkshopContentImage").transform.Find("Text").GetComponent<Text>().text = name + "\n" + text2;
				if (this.curPublishedFileID == PublishedFileId_t.Invalid)
				{
					component.isOn = true;
					component.interactable = false;
				}
				else
				{
					component.isOn = false;
					component.interactable = true;
				}
			}
		}
		else
		{
			this.OpenNotification("NotLoggedIntoSteam");
		}
	}

	public void CloseWorkshopSubmission()
	{
		this.workshopSubmission.SetActive(false);
	}

	public void PressSubmitWorkshopContent()
	{
		this.OpenYesNoSelection("SubmitWorkshopContent");
	}

	public void PressSubmitWorkshopTosButton()
	{
		Application.OpenURL("http://steamcommunity.com/sharedfiles/workshoplegalagreement");
	}

	public void SubmitWorkshopContent()
	{
		this.workshopTitle = this.workshopSubmission.transform.Find("WorkshopContentName").GetComponent<InputField>().text;
		this.workshopDescription = this.workshopSubmission.transform.Find("WorkshopContentDescription").GetComponent<InputField>().text;
		bool isOn = this.workshopSubmission.transform.Find("WorkshopPublishAsNew").transform.Find("Checkbox").GetComponent<Toggle>().isOn;
		if (this.workshopTitle == string.Empty || this.workshopTitle == null)
		{
			this.OpenNotification("NeedWorkshopContentName");
			return;
		}
		this.curPublishedFileName = this.workshopTitle;
		base.StartCoroutine(this.SubmitWorkshopContentWait());
		if (this.curPublishedFileID == PublishedFileId_t.Invalid || isOn)
		{
			Debug.Log("CREATE NEW ITEM ID");
			this.gc.steamGog.CreateItem();
		}
		else
		{
			Debug.Log("HAS EXISTING ITEM ID");
			this.gc.steamGog.myFileId = this.curPublishedFileID;
			if (this.campaignMode)
			{
				this.SaveCampaign(true);
			}
			else if (this.chunkPacksMode)
			{
				this.SaveChunkPack(true);
			}
			this.SubmitWorkshopContent2();
		}
	}

	private IEnumerator SubmitWorkshopContentWait()
	{
		this.submittingWorkshopContent = true;
		this.workshopSubmissionOverlay.SetActive(true);
		while (this.submittingWorkshopContent)
		{
			yield return null;
		}
		this.workshopSubmissionOverlay.SetActive(false);
		yield break;
	}

	public void SubmitWorkshopContent2()
	{
		this.gc.steamGog.StartItemUpdate();
	}

	public void SubmitWorkshopContent3()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text2 = text + "/Campaigns/" + this.chunkNameField.text + "/";
		if (this.chunkPacksMode)
		{
			text2 = text + "/ChunkPacks/" + this.chunkNameField.text + "/";
		}
		this.gc.steamGog.SetItemTitle(this.workshopTitle);
		DirectoryInfo directoryInfo = new DirectoryInfo(text2);
		FileInfo[] files = directoryInfo.GetFiles();
		float num = (float)files.Length;
		List<ChunkData> list = new List<ChunkData>();
		int num2 = 0;
		while ((float)num2 < num)
		{
			string text3 = files[num2].Name.ToString();
			string extension = files[num2].Extension;
			if (extension.ToLower() == ".png" || extension.ToLower() == ".jpg" || extension.ToLower() == ".gif")
			{
				Debug.Log("Set Preview Image: " + text2 + text3);
				this.gc.steamGog.SetItemPreview(text2 + text3);
				break;
			}
			num2++;
		}
		this.gc.steamGog.SetItemContent(text2);
		if (this.campaignMode)
		{
			this.gc.steamGog.SetItemTags("Campaign");
		}
		else if (this.chunkPacksMode)
		{
			this.gc.steamGog.SetItemTags("Chunk Pack");
		}
		this.gc.steamGog.SubmitItemUpdate();
	}

	public void FinishedWorkshopSubmit()
	{
		this.OpenNotification("WorkshopSucceed");
		this.submittingWorkshopContent = false;
		this.CloseWorkshopSubmission();
		this.gc.steamGog.OpenWorkshopItemPage();
	}

	public void WorkshopFail(string failReason)
	{
		this.OpenNotification(failReason);
		this.submittingWorkshopContent = false;
	}

	public void OpenHelpScreen(string helpScreenType)
	{
		this.HideTopMenus();
		this.helpScreen.SetActive(true);
		this.helpScreenText.text = string.Empty;
		if (helpScreenType == "Play")
		{
			this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Play", "Interface") + "</color>";
			Text text = this.helpScreenText;
			string text2 = text.text;
			text.text = string.Concat(new string[]
			{
				text2,
				"\n\n<color=yellow>",
				this.gc.nameDB.GetName("Character", "Interface"),
				":</color> ",
				this.gc.nameDB.GetName("Help_Character", "Interface")
			});
			Text text3 = this.helpScreenText;
			text2 = text3.text;
			text3.text = string.Concat(new string[]
			{
				text2,
				"\n\n<color=yellow>",
				this.gc.nameDB.GetName("LightingButton", "Interface"),
				":</color> ",
				this.gc.nameDB.GetName("Help_Lighting", "Interface")
			});
			Text text4 = this.helpScreenText;
			text2 = text4.text;
			text4.text = string.Concat(new string[]
			{
				text2,
				"\n\n<color=yellow>",
				this.gc.nameDB.GetName("Difficulty", "Interface"),
				":</color> ",
				this.gc.nameDB.GetName("Help_Difficulty", "Interface")
			});
		}
		else if (helpScreenType == "Mode")
		{
			if (this.levelMode)
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Levels", "Interface") + "</color>";
				Text text5 = this.helpScreenText;
				text5.text = text5.text + "\n\n<color=yellow>A, S, D, W:</color> " + this.gc.nameDB.GetName("Help_ASDW", "Interface");
				Text text6 = this.helpScreenText;
				string text2 = text6.text;
				text6.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("StartingMouseWheel", "Interface"),
					", Z, X:</color> ",
					this.gc.nameDB.GetName("Help_Zoom", "Interface")
				});
				Text text7 = this.helpScreenText;
				text2 = text7.text;
				text7.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("CharacterSelectInstr9", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Space", "Interface")
				});
				Text text8 = this.helpScreenText;
				text2 = text8.text;
				text8.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("LeftClickTo", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_LeftClickLevels", "Interface")
				});
				Text text9 = this.helpScreenText;
				text2 = text9.text;
				text9.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("RightClickTo", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_RightClickLevels", "Interface")
				});
				Text text10 = this.helpScreenText;
				text2 = text10.text;
				text10.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Rotation", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Rotation", "Interface")
				});
				Text text11 = this.helpScreenText;
				text2 = text11.text;
				text11.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Direction", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_DirectionXY", "Interface")
				});
			}
			else if (this.campaignMode)
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Campaigns", "Interface") + "</color>";
				Text text12 = this.helpScreenText;
				text12.text = text12.text + "\n\n" + this.gc.nameDB.GetName("LoadCampaignButton_Instr", "Interface");
				if (!this.gc.usingUWP && !this.gc.usingUWPFake)
				{
					Text text13 = this.helpScreenText;
					text13.text = text13.text + "\n\n" + this.gc.nameDB.GetName("Help_Campaigns1", "Interface");
				}
			}
			else if (this.chunkPacksMode)
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("ChunkPacks", "Interface") + "</color>";
				Text text14 = this.helpScreenText;
				text14.text = text14.text + "\n\n" + this.gc.nameDB.GetName("LoadChunkPackButton_Instr", "Interface");
				Text text15 = this.helpScreenText;
				text15.text = text15.text + "\n\n" + this.gc.nameDB.GetName("Help_ChunkPacks1", "Interface");
				Text text16 = this.helpScreenText;
				text16.text = text16.text + "\n\n" + this.gc.nameDB.GetName("Help_ChunkPacks2", "Interface");
				if (!this.gc.usingUWP && !this.gc.usingUWPFake)
				{
					Text text17 = this.helpScreenText;
					text17.text = text17.text + "\n\n" + this.gc.nameDB.GetName("Help_ChunkPacks3", "Interface");
				}
			}
			else
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Chunks", "Interface") + "</color>";
				Text text18 = this.helpScreenText;
				text18.text = text18.text + "\n\n<color=yellow>A, S, D, W:</color> " + this.gc.nameDB.GetName("Help_ASDW", "Interface");
				Text text19 = this.helpScreenText;
				string text2 = text19.text;
				text19.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("StartingMouseWheel", "Interface"),
					", Z, X:</color> ",
					this.gc.nameDB.GetName("Help_Zoom", "Interface")
				});
				Text text20 = this.helpScreenText;
				text2 = text20.text;
				text20.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("CharacterSelectInstr9", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Space", "Interface")
				});
				Text text21 = this.helpScreenText;
				text2 = text21.text;
				text21.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("LeftClickTo", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_LeftClick", "Interface")
				});
				Text text22 = this.helpScreenText;
				text2 = text22.text;
				text22.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("RightClickTo", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_RightClick", "Interface")
				});
				Text text23 = this.helpScreenText;
				text2 = text23.text;
				text23.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Shift", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Shift", "Interface")
				});
				Text text24 = this.helpScreenText;
				text2 = text24.text;
				text24.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Ctrl", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Ctrl", "Interface")
				});
				Text text25 = this.helpScreenText;
				text25.text = text25.text + "\n\n<color=cyan>" + this.gc.nameDB.GetName("Help_Tips", "Interface") + ":</color>";
				Text text26 = this.helpScreenText;
				text26.text = text26.text + "\n\n" + this.gc.nameDB.GetName("Help_ChunkTip2", "Interface");
				Text text27 = this.helpScreenText;
				text27.text = text27.text + "\n\n" + this.gc.nameDB.GetName("Help_ChunkTip3", "Interface");
			}
		}
		else
		{
			string text28 = this.currentInterface;
			switch (text28)
			{
			case "Walls":
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Walls", "Interface") + "</color>";
				Text text29 = this.helpScreenText;
				string text2 = text29.text;
				text29.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("SpawnChance", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_SpawnChance", "Interface")
				});
				Text text30 = this.helpScreenText;
				text2 = text30.text;
				text30.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("OwnedByID", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_OwnedByID", "Interface")
				});
				Text text31 = this.helpScreenText;
				text2 = text31.text;
				text31.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("WallSpawnSometimes", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_WallSpawnSometimes", "Interface")
				});
				Text text32 = this.helpScreenText;
				text2 = text32.text;
				text32.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("MultipleInChunk", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_MultipleInChunkID", "Interface")
				});
				break;
			}
			case "Floors":
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Floors", "Interface") + "</color>";
				Text text33 = this.helpScreenText;
				string text2 = text33.text;
				text33.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("SpawnChance", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_SpawnChance", "Interface")
				});
				Text text34 = this.helpScreenText;
				text2 = text34.text;
				text34.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("OwnedByID", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_OwnedByID", "Interface")
				});
				Text text35 = this.helpScreenText;
				text2 = text35.text;
				text35.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("MultipleInChunk", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_MultipleInChunkID", "Interface")
				});
				Text text36 = this.helpScreenText;
				text2 = text36.text;
				text36.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("PrisonID", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_PrisonID", "Interface")
				});
				Text text37 = this.helpScreenText;
				text2 = text37.text;
				text37.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Layer", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Layer", "Interface")
				});
				Text text38 = this.helpScreenText;
				text38.text = text38.text + "\n\n<color=cyan>" + this.gc.nameDB.GetName("Help_Tips", "Interface") + ":</color>";
				Text text39 = this.helpScreenText;
				text39.text = text39.text + "\n\n" + this.gc.nameDB.GetName("Help_FloorTip1", "Interface");
				Text text40 = this.helpScreenText;
				text40.text = text40.text + "\n\n" + this.gc.nameDB.GetName("Help_FloorTip2", "Interface");
				break;
			}
			case "Objects":
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Objects", "Interface") + "</color>";
				Text text41 = this.helpScreenText;
				string text2 = text41.text;
				text41.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("SpawnChance", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_SpawnChance", "Interface")
				});
				Text text42 = this.helpScreenText;
				text2 = text42.text;
				text42.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Important", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Important", "Interface")
				});
				Text text43 = this.helpScreenText;
				text2 = text43.text;
				text43.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("OwnedByID", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_OwnedByID", "Interface")
				});
				Text text44 = this.helpScreenText;
				text2 = text44.text;
				text44.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Direction", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Direction", "Interface")
				});
				Text text45 = this.helpScreenText;
				text45.text = text45.text + "\n\n<color=cyan>" + this.gc.nameDB.GetName("Help_Tips", "Interface") + ":</color>";
				Text text46 = this.helpScreenText;
				text46.text = text46.text + "\n\n" + this.gc.nameDB.GetName("Help_ObjectTip1", "Interface");
				Text text47 = this.helpScreenText;
				text47.text = text47.text + "\n\n" + this.gc.nameDB.GetName("Help_ObjectTip2", "Interface");
				break;
			}
			case "Agents":
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("NPCs", "Interface") + "</color>";
				Text text48 = this.helpScreenText;
				string text2 = text48.text;
				text48.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("SpawnChance", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_SpawnChanceAgent", "Interface")
				});
				Text text49 = this.helpScreenText;
				text2 = text49.text;
				text49.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Important", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Important", "Interface")
				});
				Text text50 = this.helpScreenText;
				text2 = text50.text;
				text50.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("OwnerID", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_OwnerID", "Interface")
				});
				Text text51 = this.helpScreenText;
				text2 = text51.text;
				text51.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("DefaultGoal", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_DefaultGoal", "Interface")
				});
				Text text52 = this.helpScreenText;
				text2 = text52.text;
				text52.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("ProtectsProperty", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_ProtectsProperty", "Interface")
				});
				Text text53 = this.helpScreenText;
				text2 = text53.text;
				text53.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("TalkAgent", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_TalkAgent", "Interface")
				});
				Text text54 = this.helpScreenText;
				text2 = text54.text;
				text54.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("Direction", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_Direction", "Interface")
				});
				break;
			}
			case "Lights":
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Lights", "Interface") + "</color>";
				Text text55 = this.helpScreenText;
				string text2 = text55.text;
				text55.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("SpawnChance", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_SpawnChance", "Interface")
				});
				Text text56 = this.helpScreenText;
				text2 = text56.text;
				text56.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("LightSize", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_LightSize", "Interface")
				});
				Text text57 = this.helpScreenText;
				text2 = text57.text;
				text57.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("LightSizeMedX", "Interface"),
					", ",
					this.gc.nameDB.GetName("LightSizeMedY", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_LightSizeXY", "Interface")
				});
				Text text58 = this.helpScreenText;
				text2 = text58.text;
				text58.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("OnlyFull", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_OnlyFull", "Interface")
				});
				Text text59 = this.helpScreenText;
				text2 = text59.text;
				text59.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("OnlyMed", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_OnlyMed", "Interface")
				});
				break;
			}
			case "PatrolPoints":
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("PatrolPoints", "Interface") + "</color>";
				Text text60 = this.helpScreenText;
				string text2 = text60.text;
				text60.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("SpawnChance", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_SpawnChance", "Interface")
				});
				Text text61 = this.helpScreenText;
				text2 = text61.text;
				text61.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("PatrolNum", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_PatrolID2", "Interface")
				});
				Text text62 = this.helpScreenText;
				text2 = text62.text;
				text62.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("PointNum", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_PatrolPoint", "Interface")
				});
				break;
			}
			case "Items":
			{
				this.helpScreenText.text = "<color=cyan>" + this.gc.nameDB.GetName("Items", "Interface") + "</color>";
				Text text63 = this.helpScreenText;
				string text2 = text63.text;
				text63.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("SpawnChance", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_SpawnChance", "Interface")
				});
				Text text64 = this.helpScreenText;
				text2 = text64.text;
				text64.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("OwnedByID", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_OwnedByID", "Interface")
				});
				Text text65 = this.helpScreenText;
				text2 = text65.text;
				text65.text = string.Concat(new string[]
				{
					text2,
					"\n\n<color=yellow>",
					this.gc.nameDB.GetName("ItemCount", "Interface"),
					":</color> ",
					this.gc.nameDB.GetName("Help_ItemCount", "Interface")
				});
				break;
			}
			}
		}
		this.scrollBarHelp.value = 1f;
	}

	public void CloseHelpScreen()
	{
		this.helpScreen.SetActive(false);
	}

	public void PressedLongDescriptionOK()
	{
		this.CloseLongDescription();
	}

	public void OpenLongDescription(string descriptionType)
	{
		if (this.currentInterface == "Agents")
		{
			this.longDescription.transform.Find("LongDescriptionField").GetComponent<InputField>().text = this.extraVarString4Agent.text;
		}
		else
		{
			this.longDescription.transform.Find("LongDescriptionField").GetComponent<InputField>().text = this.extraVarStringObject.text;
		}
		this.longDescription.SetActive(true);
	}

	public void CloseLongDescription()
	{
		string text = this.longDescription.transform.Find("LongDescriptionField").GetComponent<InputField>().text;
		if (this.currentInterface == "Agents")
		{
			this.extraVarString4Agent.text = text;
			if (this.extraVarString4Agent.text == string.Empty)
			{
				this.extraVarString4Agent.transform.Find("NameText").GetComponent<Text>().text = string.Empty;
			}
			else
			{
				this.extraVarString4Agent.transform.Find("NameText").GetComponent<Text>().text = this.gc.nameDB.GetName("HasText", "Interface");
			}
		}
		else
		{
			this.extraVarStringObject.text = text;
			if (this.extraVarStringObject.text == string.Empty)
			{
				this.extraVarStringObject.transform.Find("NameText").GetComponent<Text>().text = string.Empty;
			}
			else
			{
				this.extraVarStringObject.transform.Find("NameText").GetComponent<Text>().text = this.gc.nameDB.GetName("HasText", "Interface");
			}
		}
		this.longDescription.SetActive(false);
	}

	public void OpenNotification(string notificationType)
	{
		this.OpenNotification(notificationType, string.Empty);
	}

	public void OpenNotification(string notificationType, string myInfo)
	{
		this.notification.SetActive(true);
		this.notificationText.text = this.gc.nameDB.GetName(notificationType, "Interface");
		switch (notificationType)
		{
		case "ExtractedChunks":
		{
			Text text = this.notificationText;
			text.text += myInfo;
			break;
		}
		case "ExtractedLevels":
		{
			Text text2 = this.notificationText;
			text2.text += myInfo;
			break;
		}
		case "ExtractedCustomCharacters":
		{
			Text text3 = this.notificationText;
			text3.text += myInfo;
			break;
		}
		case "RefreshedChunks":
		{
			Text text4 = this.notificationText;
			text4.text += myInfo;
			break;
		}
		case "RefreshedLevels":
		{
			Text text5 = this.notificationText;
			text5.text += myInfo;
			break;
		}
		case "RefreshedChunkPacks":
		{
			Text text6 = this.notificationText;
			text6.text += myInfo;
			break;
		}
		case "RefreshedChunksInLevels":
		{
			Text text7 = this.notificationText;
			text7.text += myInfo;
			break;
		}
		case "RefreshedChunksInCampaigns":
		{
			Text text8 = this.notificationText;
			text8.text += myInfo;
			break;
		}
		case "RefreshedChunksInChunkPacks":
		{
			Text text9 = this.notificationText;
			text9.text += myInfo;
			break;
		}
		case "RefreshedLevelsInCampaigns":
		{
			Text text10 = this.notificationText;
			text10.text += myInfo;
			break;
		}
		case "RefreshedChunkPacksInCampaigns":
		{
			Text text11 = this.notificationText;
			text11.text += myInfo;
			break;
		}
		case "RefreshedCustomCharacters":
		{
			Text text12 = this.notificationText;
			text12.text += myInfo;
			break;
		}
		case "NeedElevator":
		{
			Text text13 = this.notificationText;
			text13.text = text13.text + " " + this.gc.nameDB.GetName("LevelStart", "Interface");
			break;
		}
		}
		this.curNotificationType = notificationType;
		this.HideTopMenus();
	}

	public void PressedNotificationOK()
	{
		this.CloseNotification();
		if (this.curNotificationType == "RefreshedChunks" || this.curNotificationType == "RefreshedLevels" || this.curNotificationType == "RefreshedChunkPacks" || this.curNotificationType == "RefreshedCustomCharacters")
		{
			this.PressedSave();
		}
	}

	public void CloseNotification()
	{
		this.notification.SetActive(false);
	}

	public void OpenYesNoSelection(string myType)
	{
		this.OpenYesNoSelection(myType, string.Empty, null);
	}

	public void OpenYesNoSelection(string myType, string myInfo)
	{
		this.OpenYesNoSelection(myType, myInfo, null);
	}

	public void OpenYesNoSelection(string myType, ButtonHelper buttonHelper)
	{
		this.OpenYesNoSelection(myType, string.Empty, buttonHelper);
	}

	public void OpenYesNoSelection(string myType, string myInfo, ButtonHelper myButtonHelper)
	{
		Text component = this.yesNoSelection.transform.Find("YesNoText").GetComponent<Text>();
		component.text = this.gc.nameDB.GetName("AreYouSure", "Interface");
		bool flag = false;
		Text component2 = this.yesNoSelection.transform.Find("YesNoWarningText").GetComponent<Text>();
		if (myType == "Save")
		{
			component.text = this.gc.nameDB.GetName("AreYouSureSave", "Interface") + " " + this.chunkNameField.text + ".dat";
			Text text = component;
			text.text = text.text + "\n" + this.gc.nameDB.GetName("Help_LoadFile", "Interface");
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (this.levelMode)
			{
				Text text3 = component;
				text3.text = text3.text + "\n" + text2 + "/Levels/";
			}
			else if (this.campaignMode)
			{
				string text4 = "/Campaigns/";
				Text text5 = component;
				text5.text = text5.text + "\n" + text2 + text4;
			}
			else if (this.chunkPacksMode)
			{
				string text6 = "/ChunkPacks/";
				Text text7 = component;
				text7.text = text7.text + "\n" + text2 + text6;
			}
			else
			{
				Text text8 = component;
				text8.text = text8.text + "\n" + text2 + "/Chunks/";
				for (int i = 0; i < this.wallTiles.Count; i++)
				{
					if (this.wallTiles[i].tileFilled)
					{
						int num = 15;
						int num2 = 15;
						if (this.chunkShape == 5)
						{
							num2 = 31;
						}
						if (this.chunkShape == 6)
						{
							num = 31;
							num2 = 31;
						}
						if (this.wallTiles[i].posX == 0f || this.wallTiles[i].posY == 0f || this.wallTiles[i].posX == (float)num || this.wallTiles[i].posY == (float)num2)
						{
							flag = true;
							component2.text = this.gc.nameDB.GetName("ChunkEdgeWarning", "Interface");
							break;
						}
					}
				}
			}
		}
		else if (myType == "OverwriteFile")
		{
			component.text = this.gc.nameDB.GetName(myType, "Interface");
			Text text9 = component;
			text9.text = text9.text + "\n" + myInfo + ".dat";
		}
		else if (myType == "ExtractChunksYesNo")
		{
			component.text = this.gc.nameDB.GetName(myType, "Interface") + " ";
			string text10 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text10 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			Text text11 = component;
			text11.text = text11.text + "\n" + text10 + "/Chunks/";
		}
		else if (myType == "ExtractLevelsYesNo")
		{
			component.text = this.gc.nameDB.GetName(myType, "Interface") + " ";
			string text12 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text12 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			Text text13 = component;
			text13.text = text13.text + "\n" + text12 + "/Levels/";
		}
		else if (myType == "ExtractChunkPacksYesNo")
		{
			component.text = this.gc.nameDB.GetName(myType, "Interface") + " ";
			string text14 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text14 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			Text text15 = component;
			text15.text = text15.text + "\n" + text14 + "/ChunkPacks/";
		}
		else if (myType == "ExtractCustomCharactersYesNo")
		{
			component.text = this.gc.nameDB.GetName(myType, "Interface") + " ";
			string text16 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text16 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			Text text17 = component;
			text17.text = text17.text + "\n" + text16 + "/CloudData/Characters/";
		}
		else if (myType == "ExtractChunksPackYesNo")
		{
			component.text = this.gc.nameDB.GetName(myType, "Interface") + " ";
			string text18 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text18 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			Text text19 = component;
			text19.text = text19.text + "\n" + text18 + "/ChunkPacks/";
		}
		else if (myType == "RefreshChunksYesNo" || myType == "RefreshLevelsYesNo" || myType == "RefreshCustomCharactersYesNo" || myType == "RefreshChunksPackYesNo" || myType == "RefreshChunksInLevelsYesNo" || myType == "RefreshChunksInCampaignsYesNo" || myType == "RefreshChunksInChunkPacksYesNo" || myType == "RefreshLevelsInCampaignsYesNo" || myType == "RefreshChunkPacksInCampaignsYesNo" || myType == "RefreshChunkPacksYesNo")
		{
			component.text = this.gc.nameDB.GetName(myType, "Interface");
		}
		else if (myType == "SubmitWorkshopContent")
		{
			Text text20 = component;
			text20.text = text20.text + "\n\n" + this.gc.nameDB.GetName("SubmitWorkshopContentWarning1", "Interface");
			if (this.curPublishedFileID != PublishedFileId_t.Invalid && this.workshopSubmission.transform.Find("WorkshopPublishAsNew").transform.Find("Checkbox").GetComponent<Toggle>().isOn)
			{
				Text text21 = component;
				text21.text = text21.text + "\n\n" + this.gc.nameDB.GetName("SubmitWorkshopContentWarning2", "Interface");
			}
		}
		if (flag)
		{
			component2.gameObject.SetActive(true);
		}
		else
		{
			component2.gameObject.SetActive(false);
		}
		this.yesNoType = myType;
		this.yesNoInfo = myInfo;
		this.yesNoButtonHelper = myButtonHelper;
		this.HideTopMenus();
		this.yesNoSelection.SetActive(true);
	}

	public void PressedYesButton()
	{
		string text = this.yesNoType;
		switch (text)
		{
		case "Save":
			this.PressedSave2();
			break;
		case "Chunks":
			this.PressedChunksButton2();
			this.initialSelection.SetActive(true);
			break;
		case "Levels":
			this.PressedLevelsButton2();
			break;
		case "Campaigns":
			this.PressedCampaignsButton2();
			break;
		case "ChunkPacks":
			this.PressedChunkPacksButton2();
			break;
		case "LoadChunkPacks":
			this.PressedLoadChunkPackButton(this.yesNoButtonHelper);
			break;
		case "LoadChunkPackDownloads":
			this.PressedLoadChunkPackButton(this.yesNoButtonHelper);
			break;
		case "LoadChunkPacksToCampaign":
			this.PressedLoadChunkPackButton(this.yesNoButtonHelper);
			break;
		case "LoadChunkFromPrefab":
			this.LoadChunkFromPrefab(this.yesNoInfo, this.yesNoButtonHelper);
			break;
		case "LoadChunkFromFile":
			this.LoadChunkFromFile(this.yesNoInfo, this.yesNoButtonHelper);
			break;
		case "LoadLevels":
			this.PressedLoadLevelButton(this.yesNoButtonHelper);
			break;
		case "LoadCampaigns":
			this.PressedLoadCampaignButton(this.yesNoButtonHelper);
			break;
		case "LoadCampaignDownloads":
			this.PressedLoadCampaignButton(this.yesNoButtonHelper);
			break;
		case "NewChunk":
			this.initialSelection.SetActive(true);
			this.DeactivateLoadMenu();
			break;
		case "NewLevel":
			this.PressedLevelsButton2();
			this.DeactivateLoadMenu();
			break;
		case "NewChunkPack":
			this.PressedChunkPacksButton2();
			this.DeactivateLoadMenu();
			break;
		case "NewCampaign":
			this.PressedCampaignsButton2();
			this.DeactivateLoadMenu();
			break;
		case "OverwriteFile":
			this.extraBackground.SetActive(true);
			break;
		case "ExtractChunksYesNo":
			this.ExtractChunks();
			break;
		case "ExtractChunksPackYesNo":
			this.ExtractChunksPack();
			break;
		case "ExtractLevelsYesNo":
			this.ExtractLevels();
			break;
		case "ExtractChunkPacksYesNo":
			this.ExtractChunkPacks();
			break;
		case "ExtractCustomCharactersYesNo":
			this.ExtractCustomCharacters();
			break;
		case "RefreshChunksYesNo":
			this.RefreshChunks();
			break;
		case "RefreshChunksInLevelsYesNo":
			this.RefreshChunksInLevels();
			break;
		case "RefreshChunksInCampaignsYesNo":
			this.RefreshChunksInCampaigns();
			break;
		case "RefreshLevelsInCampaignsYesNo":
			this.RefreshLevelsInCampaigns();
			break;
		case "RefreshChunkPacksInCampaignsYesNo":
			this.RefreshChunkPacksInCampaigns();
			break;
		case "RefreshChunksInChunkPacksYesNo":
			this.RefreshChunksInChunkPacks();
			break;
		case "RefreshChunksPackYesNo":
			this.RefreshChunksPack();
			break;
		case "RefreshLevelsYesNo":
			this.RefreshLevels();
			break;
		case "RefreshChunkPacksYesNo":
			this.RefreshChunkPacks();
			break;
		case "RefreshCustomCharactersYesNo":
			this.RefreshCustomCharacters();
			break;
		case "SubmitWorkshopContent":
			this.SubmitWorkshopContent();
			break;
		}
		this.recentYesNoChoice = true;
		this.yesNoSelection.SetActive(false);
	}

	public void PressedNoButton()
	{
		string text = this.yesNoType;
		if (text != null)
		{
			if (text == "OverwriteFile")
			{
				this.extraBackground.SetActive(true);
			}
		}
		this.recentYesNoChoice = false;
		this.yesNoSelection.SetActive(false);
	}

	public void PressedInitialSelectionOKButton(string myShape)
	{
		this.initialSelection.SetActive(false);
		this.ClearSelections(false);
		this.chunkName = string.Empty;
		this.chunkNameField.text = string.Empty;
		this.chunkDescription = string.Empty;
		this.chunkDescriptionField.text = "None";
		this.SetNameText(this.chunkDescriptionField, "None", "Interface");
		this.chunkSpecialTypeField.text = "0";
		this.SetNameText(this.chunkSpecialTypeField, "0", "Interface");
		try
		{
			this.chunkShape = int.Parse(myShape);
			this.chunkSpecialTypeField.text = this.chunkShape.ToString();
		}
		catch
		{
			this.chunkShape = 0;
			this.chunkSpecialTypeField.text = this.chunkShape.ToString();
		}
		this.SetNameText(this.chunkSpecialTypeField, this.chunkShape.ToString(), "Interface");
		this.CreateTiles();
		this.SetInitialCameraPos();
	}

	public void SelectAll(LevelEditorTile selectedTile)
	{
		List<LevelEditorTile> list = null;
		string text = this.currentLayer;
		switch (text)
		{
		case "Walls":
			list = this.wallTiles;
			break;
		case "Floors":
			list = this.floorTiles;
			break;
		case "Floors2":
			list = this.floorTiles2;
			break;
		case "Floors3":
			list = this.floorTiles3;
			break;
		case "Objects":
			list = this.objectTiles;
			break;
		case "Agents":
			list = this.agentTiles;
			break;
		case "Lights":
			list = this.lightTiles;
			break;
		case "PatrolPoints":
			list = this.patrolPointTiles;
			break;
		case "Items":
			list = this.itemTiles;
			break;
		case "Level":
			list = this.chunkTiles;
			break;
		}
		foreach (LevelEditorTile levelEditorTile in list)
		{
			if (levelEditorTile.tileName == selectedTile.tileName)
			{
				if (!this.selectedTiles.Contains(levelEditorTile) && !this.deselecting)
				{
					this.SelectTile(levelEditorTile, false);
				}
				else if (this.deselecting)
				{
					this.DeselectTile(levelEditorTile, false);
				}
			}
		}
		this.UpdateInterface(false);
	}

	public void ShowOneLayer()
	{
		this.showingOneLayer = true;
		this.tilemapFloorRenderData.SetActive(false);
		this.tilemapFloor2RenderData.SetActive(false);
		this.tilemapFloor3RenderData.SetActive(false);
		this.tilemapWallRenderData.SetActive(false);
		this.tilemapPatrolPointRenderData.SetActive(false);
		this.tilemapItemRenderData.SetActive(false);
		this.tilemapLightRenderData.SetActive(false);
		this.tilemapObjectRenderData.SetActive(false);
		this.tilemapAgentRenderData.SetActive(false);
		string text = this.currentLayer;
		switch (text)
		{
		case "Walls":
			this.tilemapWallRenderData.SetActive(true);
			break;
		case "Floors":
			this.tilemapFloorRenderData.SetActive(true);
			break;
		case "Floors2":
			this.tilemapFloor2RenderData.SetActive(true);
			break;
		case "Floors3":
			this.tilemapFloor3RenderData.SetActive(true);
			break;
		case "Objects":
			this.tilemapObjectRenderData.SetActive(true);
			break;
		case "Agents":
			this.tilemapAgentRenderData.SetActive(true);
			break;
		case "Lights":
			this.tilemapLightRenderData.SetActive(true);
			break;
		case "PatrolPoints":
			this.tilemapPatrolPointRenderData.SetActive(true);
			break;
		case "Items":
			this.tilemapItemRenderData.SetActive(true);
			break;
		}
	}

	public void ShowAllLayers()
	{
		this.showingOneLayer = false;
		this.tilemapFloorRenderData.SetActive(true);
		this.tilemapFloor2RenderData.SetActive(true);
		this.tilemapFloor3RenderData.SetActive(true);
		this.tilemapWallRenderData.SetActive(true);
		this.tilemapPatrolPointRenderData.SetActive(true);
		this.tilemapItemRenderData.SetActive(true);
		this.tilemapLightRenderData.SetActive(true);
		this.tilemapObjectRenderData.SetActive(true);
		this.tilemapAgentRenderData.SetActive(true);
	}

	public void ScrollN()
	{
		int num = 100;
		if (!this.levelMode)
		{
			if (this.chunkShape != 5 && this.chunkShape != 6)
			{
				num = 10;
			}
			else if (this.chunkShape == 5)
			{
				num = 20;
			}
			else if (this.chunkShape == 6)
			{
				num = 20;
			}
		}
		if (this.gc.playerAgent.tr.position.y < (float)num)
		{
			this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y + 0.1f * (2f + (1f - this.gc.cameraScript.zoomLevel) * 6f), this.gc.playerAgent.tr.position.z);
		}
	}

	public void ScrollS()
	{
		if (this.gc.playerAgent.tr.position.y > 0f)
		{
			this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y - 0.1f * (2f + (1f - this.gc.cameraScript.zoomLevel) * 6f), this.gc.playerAgent.tr.position.z);
		}
	}

	public void ScrollE()
	{
		int num = 115;
		if (!this.levelMode)
		{
			if (this.chunkShape != 5 && this.chunkShape != 6)
			{
				num = 15;
			}
			else if (this.chunkShape == 5)
			{
				num = 15;
			}
			else if (this.chunkShape == 6)
			{
				num = 25;
			}
		}
		if (this.gc.playerAgent.tr.position.x < (float)num)
		{
			this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x + 0.1f * (2f + (1f - this.gc.cameraScript.zoomLevel) * 6f), this.gc.playerAgent.tr.position.y, this.gc.playerAgent.tr.position.z);
		}
	}

	public void ScrollW()
	{
		if (this.gc.playerAgent.tr.position.x > 0f)
		{
			this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x - 0.1f * (2f + (1f - this.gc.cameraScript.zoomLevel) * 6f), this.gc.playerAgent.tr.position.y, this.gc.playerAgent.tr.position.z);
		}
	}

	public void ZoomOut()
	{
		this.gc.cameraScript.zoomLevel -= 0.1f;
		if (this.gc.cameraScript.zoomLevel < 0.1f && this.levelMode)
		{
			this.gc.cameraScript.zoomLevel = 0.1f;
		}
		else if (this.gc.cameraScript.zoomLevel < 0.4f && !this.levelMode)
		{
			this.gc.cameraScript.zoomLevel = 0.4f;
		}
	}

	public void ZoomIn()
	{
		this.gc.cameraScript.zoomLevel += 0.1f;
		if (this.gc.cameraScript.zoomLevel > 1f)
		{
			this.gc.cameraScript.zoomLevel = 1f;
		}
	}

	public void PressedPlayButton()
	{
		this.gc.loadLevel.chunkPacks.Clear();
		this.gc.sessionDataBig.useOnlyChunkPackChunks = false;
		this.gc.sessionDataBig.useCustomLevelChunks = false;
		if (this.campaignMode)
		{
			if (!this.CanSaveCampaign())
			{
				this.OpenNotification("NeedCampaignLevel");
				return;
			}
			this.gc.levelEditing = false;
			this.gc.wasLevelEditingCampaign = true;
			this.gc.customLevel = true;
			this.gc.customCampaign = true;
			this.gc.staticChunk = string.Empty;
			this.SaveCampaign(false);
			for (int i = 0; i < this.curChunkPackToCampaignList.Count; i++)
			{
				this.gc.loadLevel.chunkPacks.Add(this.curChunkPackToCampaignList[i]);
			}
			this.gc.sessionDataBig.useOnlyChunkPackChunks = this.curUseOnlyChunkPacks;
			if (this.curChunkPackToCampaignList.Count > 0)
			{
				this.gc.sessionDataBig.useCustomLevelChunks = true;
			}
		}
		else if (this.levelMode)
		{
			if (!this.CanSaveLevel())
			{
				this.OpenNotification("NeedElevator");
				return;
			}
			this.gc.levelEditing = false;
			this.gc.wasLevelEditingLevel = true;
			this.gc.customLevel = true;
			this.gc.customCampaign = false;
			this.gc.staticChunk = string.Empty;
			this.gc.loadLevel.customCampaign = null;
			this.SaveLevel(false);
		}
		else
		{
			if (this.chunkPacksMode)
			{
				return;
			}
			if (this.chunkName == string.Empty)
			{
				this.chunkName = "Testing";
			}
			this.gc.levelEditing = false;
			this.gc.wasLevelEditingChunk = true;
			this.gc.staticChunk = this.chunkName;
			this.gc.customLevel = false;
			this.gc.customCampaign = false;
			this.gc.loadLevel.customLevel = null;
			this.gc.loadLevel.customCampaign = null;
			this.SaveChunkData(false, false);
		}
		if (this.testingCustomCharacterData != null)
		{
			this.gc.sessionDataBig.newCharacter = "Custom";
			this.gc.sessionDataBig.customData1 = this.testingCustomCharacterData;
		}
		else if (this.testingCharacter == "None")
		{
			this.gc.sessionDataBig.newCharacter = string.Empty;
		}
		else
		{
			this.gc.sessionDataBig.newCharacter = this.testingCharacter;
		}
		this.gc.wasLevelEditing = true;
		this.gc.playerAgent.go.SetActive(true);
		this.gc.mainGUI.toolbar.SetActive(true);
		this.gc.nonClickableGUI.GetComponent<CanvasGroup>().alpha = 1f;
		this.tilemapBackgroundRenderData.SetActive(false);
		this.tilemapFloorRenderData.SetActive(false);
		this.tilemapFloor2RenderData.SetActive(false);
		this.tilemapFloor3RenderData.SetActive(false);
		this.tilemapWallRenderData.SetActive(false);
		this.tilemapPatrolPointRenderData.SetActive(false);
		this.tilemapItemRenderData.SetActive(false);
		this.tilemapLightRenderData.SetActive(false);
		this.tilemapObjectRenderData.SetActive(false);
		this.tilemapAgentRenderData.SetActive(false);
		this.tilemapDividerRenderData.SetActive(false);
		this.tilemapSelectionBoxRenderData.SetActive(false);
		this.chunkSelectionBox.GetComponent<SpriteRenderer>().color = Color.clear;
		this.chunkSelectionBox2.GetComponent<SpriteRenderer>().color = Color.clear;
		this.HideTopMenus();
		this.gc.loadLevel.LoadChunkListBasic();
		this.gc.cameraScript.lightingSystem.enabled = true;
		this.loadingBlocker.SetActive(true);
		this.holdingLeftMouse = false;
		this.clickedOverInterface = false;
		this.usingSquare = false;
		this.holdingRightMouse = false;
		for (int j = 0; j < this.questSelectionBoxes.Count; j++)
		{
			this.questSelectionBoxes[j].SetActive(false);
		}
		this.gc.loadLevel.RestartGame(1);
		base.gameObject.SetActive(false);
	}

	public void ReturnToLevelEditor()
	{
		this.gc.levelEditing = true;
		this.gc.wasLevelEditingChunk = false;
		this.gc.wasLevelEditingLevel = false;
		this.gc.wasLevelEditingCampaign = false;
		this.gc.wasLevelEditing = false;
		this.gc.staticChunk = "TestChunk";
		try
		{
			global::UnityEngine.Object.Destroy(this.gc.chunksNest.transform.Find("ChunkStatic").gameObject);
		}
		catch
		{
		}
		this.tilemapBackgroundRenderData.SetActive(true);
		this.tilemapFloorRenderData.SetActive(true);
		this.tilemapFloor2RenderData.SetActive(true);
		this.tilemapFloor3RenderData.SetActive(true);
		this.tilemapWallRenderData.SetActive(true);
		this.tilemapPatrolPointRenderData.SetActive(true);
		this.tilemapItemRenderData.SetActive(true);
		this.tilemapLightRenderData.SetActive(true);
		this.tilemapObjectRenderData.SetActive(true);
		this.tilemapAgentRenderData.SetActive(true);
		this.tilemapDividerRenderData.SetActive(true);
		this.tilemapSelectionBoxRenderData.SetActive(true);
		this.chunkSelectionBox.GetComponent<SpriteRenderer>().color = Color.white;
		this.chunkSelectionBox2.GetComponent<SpriteRenderer>().color = Color.white;
		this.loadingBlocker.SetActive(true);
		for (int i = 0; i < this.questSelectionBoxes.Count; i++)
		{
			this.questSelectionBoxes[i].SetActive(true);
		}
		this.chunkLoadBasic.chunkListBasicTemp.Clear();
		this.gc.loadLevel.RestartGame(1);
		base.gameObject.SetActive(true);
	}

	public void SetInitialCameraPos()
	{
		if (this.chunkShape == 0)
		{
			this.gc.playerAgent.tr.position = new Vector3(9.08f, 5.02f, this.gc.playerAgent.tr.position.z);
			this.gc.cameraScript.zoomLevel = 0.8f;
		}
		else if (this.chunkShape == 5)
		{
			this.gc.playerAgent.tr.position = new Vector3(11.12f, 10.06f, this.gc.playerAgent.tr.position.z);
			this.gc.cameraScript.zoomLevel = 0.4f;
		}
		else if (this.chunkShape == 6)
		{
			this.gc.playerAgent.tr.position = new Vector3(20.12f, 10.06f, this.gc.playerAgent.tr.position.z);
			this.gc.cameraScript.zoomLevel = 0.4f;
		}
	}

	public void PositionCamera()
	{
		if (this.levelMode)
		{
			this.gc.playerAgent.tr.position = new Vector3(86.26f, 54.44f, this.gc.playerAgent.tr.position.z);
			this.gc.cameraScript.zoomLevel = 0.1f;
		}
		else
		{
			this.SetInitialCameraPos();
		}
	}

	public void PressedLightingButton()
	{
		this.lightingButtonText.text = this.gc.nameDB.GetName("Lighting", "Interface") + ": ";
		if (this.gc.lightingType == "Full")
		{
			this.gc.lightingType = "Med";
			Text text = this.lightingButtonText;
			text.text += this.gc.nameDB.GetName("Medium", "Interface");
		}
		else
		{
			this.gc.lightingType = "Full";
			Text text2 = this.lightingButtonText;
			text2.text += this.gc.nameDB.GetName("Full", "Interface");
		}
	}

	public void PressedStaticChunkDifficultyButton()
	{
		if (this.gc.staticChunkDifficulty == 1)
		{
			this.gc.staticChunkDifficulty = 2;
		}
		else if (this.gc.staticChunkDifficulty == 2)
		{
			this.gc.staticChunkDifficulty = 3;
		}
		else if (this.gc.staticChunkDifficulty == 3)
		{
			this.gc.staticChunkDifficulty = 1;
		}
		this.staticChunkDifficultyText.text = this.gc.nameDB.GetName("Difficulty", "Interface") + ": " + this.gc.staticChunkDifficulty;
	}

	public void PressedMouseButton(int buttonNum)
	{
		if (this.gc.menuGUI.genericJustClosed || this.gc.mainGUI.justOpenedClosedMenuMult || this.gc.menuGUI.onMenu)
		{
			return;
		}
		if (this.overInterface)
		{
			this.clickedOverInterface = true;
		}
		if ((this.currentInterface == "Walls" || this.currentInterface == "Floors" || this.mode == "Select") && (!(this.mode == "Select") || buttonNum != 1) && !this.levelMode && !this.campaignMode && !this.chunkPacksMode)
		{
			this.squareSelectStart = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			return;
		}
		LevelEditorTile levelEditorTile = this.GetTile();
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		if (vector.x < -0.64f || vector.y < -0.64f)
		{
			this.chunkSelectionBox.SetActive(false);
			levelEditorTile = null;
		}
		if (levelEditorTile != null || (this.mode == "Select" && buttonNum == 1))
		{
			if (this.levelMode && (!(this.mode == "Draw") || buttonNum != 0))
			{
				for (int i = 0; i < this.chunkTiles.Count; i++)
				{
					if (this.chunkTiles[i].chunkMainTile && this.chunkTiles[i].chunkID == levelEditorTile.chunkID)
					{
						levelEditorTile = this.chunkTiles[i];
						break;
					}
				}
			}
			if (buttonNum == 0)
			{
				if (this.mode == "Select" && this.selectedTiles.Contains(levelEditorTile))
				{
					this.deselecting = true;
				}
				else
				{
					this.deselecting = false;
				}
				if (this.mode == "Select" && Input.GetKey(KeyCode.LeftControl))
				{
					this.SelectAll(levelEditorTile);
				}
				else
				{
					this.LeftClickAction(levelEditorTile);
					this.holdingLeftMouse = true;
				}
			}
			else if (buttonNum == 1)
			{
				this.RightClickAction(levelEditorTile);
				this.holdingRightMouse = true;
			}
			if (!this.overInterface || buttonNum == 1)
			{
				this.HideTopMenus();
			}
		}
	}

	public void HeldMouseButton(int buttonNum)
	{
		if ((this.currentInterface == "Walls" || this.currentInterface == "Floors" || this.mode == "Select") && (!(this.mode == "Select") || buttonNum != 1) && !this.clickedOverInterface && !this.levelMode && !this.campaignMode && !this.chunkPacksMode)
		{
			RectTransform rectTransform = this.squareSelect;
			if (this.mode != "Select")
			{
				rectTransform = this.squareSelect2;
			}
			if (!rectTransform.gameObject.activeInHierarchy)
			{
				rectTransform.gameObject.SetActive(true);
			}
			this.squareSelectEnd = Input.mousePosition;
			Vector3 vector = Camera.main.WorldToScreenPoint(this.squareSelectStart);
			vector.z = 0f;
			Vector3 vector2 = (vector + this.squareSelectEnd) / 2f;
			rectTransform.position = vector2;
			float num = Mathf.Abs(vector.x - this.squareSelectEnd.x);
			float num2 = Mathf.Abs(vector.y - this.squareSelectEnd.y);
			rectTransform.sizeDelta = new Vector2(num, num2);
			return;
		}
	}

	public void ReleasedMouseButton(int buttonNum)
	{
		if (buttonNum == 0)
		{
			this.holdingLeftMouse = false;
		}
		else if (buttonNum == 1)
		{
			this.holdingRightMouse = false;
		}
		if ((this.currentInterface == "Walls" || this.currentInterface == "Floors" || this.mode == "Select") && (!(this.mode == "Select") || buttonNum != 1) && !this.clickedOverInterface && !this.levelMode && !this.campaignMode && !this.chunkPacksMode)
		{
			if (this.mode == "Select")
			{
				this.squareSelect.gameObject.SetActive(false);
			}
			else
			{
				this.squareSelect2.gameObject.SetActive(false);
			}
			TileData tileData = this.gc.tileInfo.GetTileData(this.squareSelectStart);
			TileData tileData2 = this.gc.tileInfo.GetTileData(Camera.main.ScreenToWorldPoint(Input.mousePosition));
			int num = tileData.posX;
			int num2 = tileData2.posX;
			if (this.squareSelectStart.x < -0.32f)
			{
				num = -1;
			}
			if (Camera.main.ScreenToWorldPoint(Input.mousePosition).x < -0.32f)
			{
				num2 = -1;
			}
			if (tileData.posX >= tileData2.posX)
			{
				num = tileData2.posX;
				num2 = tileData.posX;
				if (this.squareSelectStart.x < -0.32f)
				{
					num2 = -1;
				}
				if (Camera.main.ScreenToWorldPoint(Input.mousePosition).x < -0.32f)
				{
					num = -1;
				}
			}
			int num3 = tileData.posY;
			int num4 = tileData2.posY;
			if (this.squareSelectStart.y < -0.32f)
			{
				num3 = -1;
			}
			if (Camera.main.ScreenToWorldPoint(Input.mousePosition).y < -0.32f)
			{
				num4 = -1;
			}
			if (tileData.posY >= tileData2.posY)
			{
				num3 = tileData2.posY;
				num4 = tileData.posY;
				if (this.squareSelectStart.y < -0.32f)
				{
					num4 = -1;
				}
				if (Camera.main.ScreenToWorldPoint(Input.mousePosition).y < -0.32f)
				{
					num3 = -1;
				}
			}
			if (num == num2 && num3 == num4)
			{
				LevelEditorTile tile = this.GetTile();
				if (this.mode == "Select" && Input.GetKey(KeyCode.LeftControl))
				{
					this.SelectAll(tile);
				}
				else
				{
					this.LeftClickAction(tile);
				}
			}
			if (this.currentInterface != "Walls" && this.currentInterface != "Floors")
			{
				num *= 2;
				num3 *= 2;
				num2 *= 2;
				num4 *= 2;
				num2++;
				num4++;
			}
			List<TileData> list = new List<TileData>();
			List<Vector2> list2 = new List<Vector2>();
			for (int i = num; i <= num2; i++)
			{
				for (int j = num3; j <= num4; j++)
				{
					try
					{
						list.Add(this.gc.tileInfo.tileArray[i, j]);
						list2.Add(new Vector2((float)i, (float)j));
					}
					catch
					{
					}
				}
			}
			this.usingSquare = true;
			tk2dTileMap tk2dTileMap = null;
			string text = this.currentLayer;
			switch (text)
			{
			case "Walls":
				tk2dTileMap = this.tilemapWall;
				break;
			case "Floors":
				tk2dTileMap = this.tilemapFloor;
				break;
			case "Floors2":
				tk2dTileMap = this.tilemapFloor2;
				break;
			case "Floors3":
				tk2dTileMap = this.tilemapFloor3;
				break;
			case "Objects":
				tk2dTileMap = this.tilemapObject;
				break;
			case "Agents":
				tk2dTileMap = this.tilemapAgent;
				break;
			case "Lights":
				tk2dTileMap = this.tilemapLight;
				break;
			case "PatrolPoints":
				tk2dTileMap = this.tilemapPatrolPoint;
				break;
			case "Items":
				tk2dTileMap = this.tilemapItem;
				break;
			}
			for (int k = 0; k < list2.Count; k++)
			{
				Vector3 tilePosition = tk2dTileMap.GetTilePosition((int)list2[k].x, (int)list2[k].y);
				tilePosition = new Vector3(tilePosition.x + 0.1f, tilePosition.y + 0.1f);
				LevelEditorTile tile2 = this.GetTile(tilePosition, true);
				if (buttonNum == 0)
				{
					this.LeftClickAction(tile2);
				}
				else if (buttonNum == 1)
				{
					this.RightClickAction(tile2);
				}
			}
			tk2dTileMap.Build();
			this.usingSquare = false;
		}
		this.clickedOverInterface = false;
	}

	public void EnteredTile()
	{
		LevelEditorTile levelEditorTile = this.GetTile();
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		if (vector.x < -0.64f || vector.y < -0.64f)
		{
			this.chunkSelectionBox.SetActive(false);
			levelEditorTile = null;
		}
		if (!this.levelMode && !this.campaignMode && !this.chunkPacksMode && levelEditorTile != null)
		{
			if (this.holdingLeftMouse)
			{
				if (this.currentInterface == "Walls" || this.currentInterface == "Floors" || this.mode == "Select")
				{
					this.LeftClickAction(levelEditorTile);
				}
			}
			else if (this.holdingRightMouse)
			{
				this.RightClickAction(levelEditorTile);
			}
		}
	}

	public void SelectTileLevelModeGraphics(LevelEditorTile myTile)
	{
		if (!myTile.chunkMainTile)
		{
			foreach (LevelEditorTile levelEditorTile in this.chunkTiles)
			{
				if (levelEditorTile.chunkID == myTile.chunkID)
				{
					myTile = levelEditorTile;
					break;
				}
			}
		}
		int num = myTile.chunkShape;
		int num2 = 0;
		if (this.rotationChunk.text != string.Empty)
		{
			num2 = myTile.rotation;
		}
		int num3 = (int)myTile.posX;
		int num4 = (int)myTile.posY;
		this.chunkSelectionBox2.SetActive(true);
		if (num != 5 && num != 6)
		{
			this.chunkSelectionBox2.transform.localScale = new Vector2(16f, 16f);
			this.chunkSelectionBox2.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 0.64f);
			this.chunkSelectionBox2.transform.position = new Vector2(5f + (float)num3 * 10.2f, 5f + (float)num4 * 10.2f);
		}
		else if (num == 5)
		{
			if (num2 == 0)
			{
				this.chunkSelectionBox2.transform.localScale = new Vector2(16f, 16f);
				this.chunkSelectionBox2.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 1.28f);
				this.chunkSelectionBox2.transform.position = new Vector2(5f + (float)num3 * 10.2f, 10.2f + (float)num4 * 10.2f);
			}
			else
			{
				this.chunkSelectionBox2.transform.localScale = new Vector2(16f, 16f);
				this.chunkSelectionBox2.GetComponent<SpriteRenderer>().size = new Vector2(1.28f, 0.64f);
				this.chunkSelectionBox2.transform.position = new Vector2(10.2f + (float)num3 * 10.2f, 5f + (float)num4 * 10.2f);
			}
		}
		else if (num == 6)
		{
			this.chunkSelectionBox2.transform.localScale = new Vector2(16f, 16f);
			this.chunkSelectionBox2.GetComponent<SpriteRenderer>().size = new Vector2(1.28f, 1.28f);
			this.chunkSelectionBox2.transform.position = new Vector2(10.2f + (float)num3 * 10.2f, 10.2f + (float)num4 * 10.2f);
		}
	}

	public LevelEditorTile GetTile()
	{
		return this.GetTile(new Vector3(-1f, -1f, -1f), false);
	}

	public LevelEditorTile GetTile(Vector3 mousePos, bool hasPos)
	{
		LevelEditorTile levelEditorTile = null;
		if (!hasPos)
		{
			mousePos = this.gc.cameraScript.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition);
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (this.currentLayer == "Walls" || this.currentLayer == "Floors" || this.currentLayer == "Floors2" || this.currentLayer == "Floors3")
		{
			if (this.chunkShape != 5 && this.chunkShape != 6)
			{
				num3 = 15;
				num4 = 15;
			}
			else if (this.chunkShape == 5)
			{
				num3 = 15;
				num4 = 31;
			}
			else if (this.chunkShape == 6)
			{
				num3 = 31;
				num4 = 31;
			}
			num = (int)((mousePos.x + 0.32f) / 0.64f);
			num2 = (int)((mousePos.y + 0.32f) / 0.64f);
			if (num < 0 || num > num3 || num2 < 0 || num2 > num4)
			{
				this.chunkSelectionBox.SetActive(false);
				return null;
			}
			if (!this.overInterface && !this.usingSquare)
			{
				this.chunkSelectionBox.SetActive(true);
				this.chunkSelectionBox.transform.localScale = new Vector2(1f, 1f);
				this.chunkSelectionBox.transform.position = new Vector2((float)num * 0.64f, (float)num2 * 0.64f);
			}
		}
		else if (this.currentLayer != "Level")
		{
			if (this.chunkShape != 5 && this.chunkShape != 6)
			{
				num3 = 30;
				num4 = 30;
			}
			else if (this.chunkShape == 5)
			{
				num3 = 30;
				num4 = 62;
			}
			else if (this.chunkShape == 6)
			{
				num3 = 62;
				num4 = 62;
			}
			num = (int)((mousePos.x + 0.16f) / 0.32f);
			num2 = (int)((mousePos.y + 0.16f) / 0.32f);
			if (num < 0 || num > num3 || num2 < 0 || num2 > num4)
			{
				this.chunkSelectionBox.SetActive(false);
				return null;
			}
			if (!this.overInterface && !this.usingSquare)
			{
				this.chunkSelectionBox.SetActive(true);
				this.chunkSelectionBox.transform.localScale = new Vector2(1f, 1f);
				this.chunkSelectionBox.transform.position = new Vector2((float)num * 0.32f, (float)num2 * 0.32f);
			}
		}
		else
		{
			num3 = 9;
			num4 = 9;
			int num5 = this.chunkShapelevelMode;
			int num6 = 0;
			if (this.rotationChunk.text != string.Empty)
			{
				num6 = int.Parse(this.rotationChunk.text);
			}
			if ((num5 != 5 && num5 != 6) || this.mode == "Select")
			{
				num = (int)((mousePos.x + 0.32f) / 0.64f / 16f);
				num2 = (int)((mousePos.y + 0.32f) / 0.64f / 16f);
				if (num < 0 || num > num3 || num2 < 0 || num2 > num4)
				{
					this.chunkSelectionBox.SetActive(false);
					return null;
				}
			}
			else if (num5 == 5)
			{
				if (num6 == 0)
				{
					num = (int)((mousePos.x + 0.32f) / 0.64f / 16f);
					num2 = (int)((mousePos.y + 0.32f) / 0.64f / 16f);
					if (num < 0 || num > num3 || num2 < 0 || num2 > num4 - 1)
					{
						this.chunkSelectionBox.SetActive(false);
						return null;
					}
				}
				else
				{
					num = (int)((mousePos.x + 0.32f) / 0.64f / 16f);
					num2 = (int)((mousePos.y + 0.32f) / 0.64f / 16f);
					if (num < 0 || num > num3 - 1 || num2 < 0 || num2 > num4)
					{
						this.chunkSelectionBox.SetActive(false);
						return null;
					}
				}
			}
			else if (num5 == 6)
			{
				num = (int)((mousePos.x + 0.32f) / 0.64f / 16f);
				num2 = (int)((mousePos.y + 0.32f) / 0.64f / 16f);
				if (num < 0 || num > num3 - 1 || num2 < 0 || num2 > num4 - 1)
				{
					this.chunkSelectionBox.SetActive(false);
					return null;
				}
			}
			if (!this.overInterface && !this.usingSquare)
			{
				this.chunkSelectionBox.SetActive(true);
				if ((num5 != 5 && num5 != 6) || this.mode == "Select")
				{
					this.chunkSelectionBox.transform.localScale = new Vector2(16f, 16f);
					this.chunkSelectionBox.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 0.64f);
					this.chunkSelectionBox.transform.position = new Vector2(5f + (float)num * 10.2f, 5f + (float)num2 * 10.2f);
				}
				else if (num5 == 5)
				{
					if (num6 == 0)
					{
						this.chunkSelectionBox.transform.localScale = new Vector2(16f, 16f);
						this.chunkSelectionBox.GetComponent<SpriteRenderer>().size = new Vector2(0.64f, 1.28f);
						this.chunkSelectionBox.transform.position = new Vector2(5f + (float)num * 10.2f, 10.2f + (float)num2 * 10.2f);
					}
					else
					{
						this.chunkSelectionBox.transform.localScale = new Vector2(16f, 16f);
						this.chunkSelectionBox.GetComponent<SpriteRenderer>().size = new Vector2(1.28f, 0.64f);
						this.chunkSelectionBox.transform.position = new Vector2(10.2f + (float)num * 10.2f, 5f + (float)num2 * 10.2f);
					}
				}
				else if (num5 == 6)
				{
					this.chunkSelectionBox.transform.localScale = new Vector2(16f, 16f);
					this.chunkSelectionBox.GetComponent<SpriteRenderer>().size = new Vector2(1.28f, 1.28f);
					this.chunkSelectionBox.transform.position = new Vector2(10.2f + (float)num * 10.2f, 10.2f + (float)num2 * 10.2f);
				}
			}
		}
		List<LevelEditorTile> list = new List<LevelEditorTile>();
		string text = this.currentLayer;
		switch (text)
		{
		case "Walls":
			list = this.wallTiles;
			break;
		case "Floors":
			list = this.floorTiles;
			break;
		case "Floors2":
			list = this.floorTiles2;
			break;
		case "Floors3":
			list = this.floorTiles3;
			break;
		case "Objects":
			list = this.objectTiles;
			break;
		case "Agents":
			list = this.agentTiles;
			break;
		case "Lights":
			list = this.lightTiles;
			break;
		case "PatrolPoints":
			list = this.patrolPointTiles;
			break;
		case "Items":
			list = this.itemTiles;
			break;
		case "Level":
			list = this.chunkTiles;
			break;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].posX == (float)num && list[i].posY == (float)num2)
			{
				levelEditorTile = list[i];
				break;
			}
		}
		return levelEditorTile;
	}

	public void LeftClickAction(LevelEditorTile myTile)
	{
		if (this.overInterface && !this.placingStartTiles)
		{
			return;
		}
		if (myTile == null)
		{
			return;
		}
		if (this.campaignMode || this.chunkPacksMode)
		{
			return;
		}
		if (this.mode == "Draw")
		{
			if (!myTile.tileFilled || this.levelMode || this.currentInterface == "Walls" || this.currentInterface == "Floors")
			{
				if (this.levelMode)
				{
					if (this.loadedChunkData != null || this.tileNameChunk.text == "Randomized11" || this.tileNameChunk.text == "Empty11" || this.tileNameChunk.text == "Randomized12" || this.tileNameChunk.text == "Empty12" || this.tileNameChunk.text == "Randomized22" || this.tileNameChunk.text == "Empty22")
					{
						bool flag = false;
						if (myTile.posX >= 0f && myTile.posX < 10f)
						{
							flag = true;
						}
						if (flag)
						{
							List<LevelEditorTile> list = new List<LevelEditorTile>();
							List<int> list2 = new List<int>();
							list.Add(myTile);
							if (myTile.chunkID != 0 && myTile.tileFilled)
							{
								list2.Add(myTile.chunkID);
							}
							int num = 0;
							int num2 = 0;
							int num3 = 0;
							string text = string.Empty;
							if (this.rotationChunk.text != string.Empty)
							{
								num = int.Parse(this.rotationChunk.text);
							}
							if (this.directionXChunk.text != string.Empty)
							{
								num2 = int.Parse(this.directionXChunk.text);
							}
							if (this.directionYChunk.text != string.Empty)
							{
								num3 = int.Parse(this.directionYChunk.text);
							}
							if (this.specificQuestChunk.text != string.Empty)
							{
								text = this.specificQuestChunk.text;
							}
							if (this.chunkShapelevelMode == 5)
							{
								if (num == 1)
								{
									for (int i = 0; i < this.chunkTiles.Count; i++)
									{
										if (this.chunkTiles[i].posX == myTile.posX + 1f && this.chunkTiles[i].posY == myTile.posY)
										{
											list.Add(this.chunkTiles[i]);
											if (this.chunkTiles[i].chunkID != 0 && !list2.Contains(this.chunkTiles[i].chunkID) && this.chunkTiles[i].tileFilled)
											{
												list2.Add(this.chunkTiles[i].chunkID);
											}
											Debug.Log(string.Concat(new object[]
											{
												"FILL: ",
												this.chunkTiles[i].posX,
												", ",
												this.chunkTiles[i].posY
											}));
										}
									}
								}
								else
								{
									for (int j = 0; j < this.chunkTiles.Count; j++)
									{
										if (this.chunkTiles[j].posX == myTile.posX && this.chunkTiles[j].posY == myTile.posY + 1f)
										{
											list.Add(this.chunkTiles[j]);
											if (this.chunkTiles[j].chunkID != 0 && !list2.Contains(this.chunkTiles[j].chunkID) && this.chunkTiles[j].tileFilled)
											{
												list2.Add(this.chunkTiles[j].chunkID);
											}
											Debug.Log(string.Concat(new object[]
											{
												"FILL: ",
												this.chunkTiles[j].posX,
												", ",
												this.chunkTiles[j].posY
											}));
										}
									}
								}
							}
							else if (this.chunkShapelevelMode == 6)
							{
								for (int k = 0; k < this.chunkTiles.Count; k++)
								{
									if ((this.chunkTiles[k].posX == myTile.posX + 1f && this.chunkTiles[k].posY == myTile.posY) || (this.chunkTiles[k].posX == myTile.posX && this.chunkTiles[k].posY == myTile.posY + 1f) || (this.chunkTiles[k].posX == myTile.posX + 1f && this.chunkTiles[k].posY == myTile.posY + 1f))
									{
										list.Add(this.chunkTiles[k]);
										if (this.chunkTiles[k].chunkID != 0 && !list2.Contains(this.chunkTiles[k].chunkID) && this.chunkTiles[k].tileFilled)
										{
											list2.Add(this.chunkTiles[k].chunkID);
										}
										Debug.Log(string.Concat(new object[]
										{
											"FILL: ",
											this.chunkTiles[k].posX,
											", ",
											this.chunkTiles[k].posY
										}));
									}
								}
							}
							for (int l = 0; l < this.chunkTiles.Count; l++)
							{
								if (list2.Contains(this.chunkTiles[l].chunkID))
								{
									if (this.chunkTiles[l].chunkMainTile)
									{
										this.chunkTiles[l].chunkMainTile = false;
										this.ClearTileRanges((int)this.chunkTiles[l].posX, (int)this.chunkTiles[l].posY, this.chunkTiles[l].chunkShape, this.chunkTiles[l].rotation, true);
										Debug.Log(string.Concat(new object[]
										{
											"CLEAR MAIN: ",
											this.chunkTiles[l].posX,
											", ",
											this.chunkTiles[l].posY,
											" - Rotation: ",
											this.chunkTiles[l].rotation
										}));
									}
									else
									{
										Debug.Log(string.Concat(new object[]
										{
											"CLEAR EXTRA: ",
											this.chunkTiles[l].posX,
											", ",
											this.chunkTiles[l].posY
										}));
									}
									this.chunkTiles[l].chunkID = 0;
									this.chunkTiles[l].chunkShape = 0;
									this.chunkTiles[l].description = string.Empty;
									this.chunkTiles[l].tileName = string.Empty;
									this.ClearQuest(this.chunkTiles[l]);
									this.chunkTiles[l].tileFilled = false;
								}
							}
							bool flag2;
							do
							{
								flag2 = false;
								for (int m = 0; m < this.chunkDataLevelList.Count; m++)
								{
									bool flag3 = false;
									if (this.loadedChunkData != null && this.chunkDataLevelList[m].chunkName != this.loadedChunkData.chunkName)
									{
										flag3 = true;
									}
									if (flag3)
									{
										int num4 = 0;
										for (int n = 0; n < this.chunkTiles.Count; n++)
										{
											if (this.chunkTiles[n].tileName == this.chunkDataLevelList[m].chunkName)
											{
												num4++;
												break;
											}
										}
										if (num4 == 0)
										{
											this.chunkDataLevelList.RemoveAt(m);
											flag2 = true;
											break;
										}
									}
								}
							}
							while (flag2);
							myTile.chunkMainTile = true;
							myTile.chunkShape = this.chunkShapelevelMode;
							this.chunkIDCount++;
							for (int num5 = 0; num5 < list.Count; num5++)
							{
								list[num5].tileFilled = true;
								list[num5].tileName = this.tileNameChunk.text;
								list[num5].chunkID = this.chunkIDCount;
								list[num5].rotation = num;
								list[num5].directionX = num2;
								list[num5].directionY = num3;
								this.ClearQuest(list[num5]);
								Debug.Log(string.Concat(new object[]
								{
									"FILLED: ",
									list[num5].posX,
									" - ",
									list[num5].posY
								}));
							}
							bool flag4 = true;
							Debug.Log(string.Concat(new object[] { "Placing at: ", myTile.posX, ", ", myTile.posY }));
							if (this.tileNameChunk.text == "Randomized11" || this.tileNameChunk.text == "Empty11" || this.tileNameChunk.text == "Randomized12" || this.tileNameChunk.text == "Empty12" || this.tileNameChunk.text == "Randomized22" || this.tileNameChunk.text == "Empty22")
							{
								Debug.Log("PLACING: " + this.tileNameChunk.text);
								this.CreateRandomizedChunk(this.tileNameChunk.text, this.chunkShapelevelMode, (int)myTile.posX, (int)myTile.posY, true);
							}
							else
							{
								for (int num6 = 0; num6 < this.chunkDataLevelList.Count; num6++)
								{
									if (this.chunkDataLevelList[num6].chunkName == this.loadedChunkData.chunkName)
									{
										flag4 = false;
										break;
									}
								}
								if (flag4)
								{
									this.chunkDataLevelList.Add(this.loadedChunkData);
								}
								this.LoadChunkData(this.loadedChunkData, (int)myTile.posX, (int)myTile.posY, true, null);
							}
						}
					}
				}
				else if (this.GetTileName() != string.Empty || this.currentLayer == "PatrolPoints")
				{
					myTile.tileFilled = true;
					this.selectedTiles.Add(myTile);
					this.SetTileName();
					this.SetSpawnChance();
					this.SetSpawnChance2();
					this.SetSpawnChance3();
					this.SetOwnedByID();
					this.SetOwnerID();
					this.SetExtraVar();
					this.SetExtraVarString();
					this.SetExtraVarString2();
					this.SetExtraVarString3();
					this.SetExtraVarString4();
					this.SetImportant();
					this.SetDirection();
					this.SetOneOfEachScene();
					this.SetMultipleInChunk();
					this.SetPrison();
					this.SetFloorLayer();
					this.SetPatrolNum();
					this.SetPointNum();
					this.SetObjectCountNum();
					this.SetDefaultGoal();
					this.SetProtectsProperty();
					this.SetLightSize();
					this.SetLightSizeMedX();
					this.SetLightSizeMedY();
					this.SetOnlyFull();
					this.SetOnlyMed();
					this.selectedTiles.Remove(myTile);
				}
			}
		}
		else if (this.mode == "Select" && !this.campaignMode && !this.chunkPacksMode && (!this.usingSquare || !(this.mode != "Select")))
		{
			if (!this.selectedTiles.Contains(myTile) && !this.deselecting)
			{
				this.SelectTile(myTile, true);
			}
			else if (this.deselecting)
			{
				this.DeselectTile(myTile, true);
			}
		}
	}

	public void RightClickAction(LevelEditorTile myTile)
	{
		if (this.overInterface)
		{
			return;
		}
		if (this.mode == "Select")
		{
			this.ClearSelections(false);
		}
		if (myTile == null)
		{
			return;
		}
		if (this.campaignMode || this.chunkPacksMode)
		{
			return;
		}
		if (this.mode == "Draw")
		{
			if (myTile.tileFilled)
			{
				myTile.tileFilled = false;
				if (this.levelMode)
				{
					this.ClearTileLevelMode(myTile);
				}
				else
				{
					myTile.tileMap.ClearTile((int)myTile.posX, (int)myTile.posY, 0);
				}
			}
			if (!this.levelMode)
			{
				myTile.tileMap.Build();
			}
		}
	}

	public void ClearTileLevelMode(LevelEditorTile myTile)
	{
		Debug.Log("RIGHT-CLICK  TILE: " + myTile.chunkID);
		int chunkID = myTile.chunkID;
		string tileName = myTile.tileName;
		bool flag = false;
		for (int i = 0; i < this.chunkTiles.Count; i++)
		{
			if (this.chunkTiles[i].chunkID == chunkID)
			{
				if (this.chunkTiles[i].chunkMainTile)
				{
					this.chunkTiles[i].chunkMainTile = false;
					this.ClearTileRanges((int)this.chunkTiles[i].posX, (int)this.chunkTiles[i].posY, this.chunkTiles[i].chunkShape, this.chunkTiles[i].rotation, true);
					Debug.Log(string.Concat(new object[]
					{
						"CLEAR MAIN: ",
						this.chunkTiles[i].posX,
						", ",
						this.chunkTiles[i].posY,
						" - Rotation: ",
						this.chunkTiles[i].rotation
					}));
				}
				else
				{
					Debug.Log(string.Concat(new object[]
					{
						"CLEAR EXTRA: ",
						this.chunkTiles[i].posX,
						", ",
						this.chunkTiles[i].posY
					}));
				}
				this.chunkTiles[i].chunkID = 0;
				this.chunkTiles[i].chunkShape = 0;
				this.chunkTiles[i].description = string.Empty;
				this.chunkTiles[i].tileName = string.Empty;
				this.chunkTiles[i].tileFilled = false;
				this.ClearQuest(this.chunkTiles[i]);
				flag = true;
			}
		}
		if (flag)
		{
			int num = 0;
			for (int j = 0; j < this.chunkTiles.Count; j++)
			{
				if (this.chunkTiles[j].tileName == tileName && this.chunkTiles[j].chunkMainTile)
				{
					num++;
				}
			}
			if (num <= 0)
			{
				for (int k = 0; k < this.chunkDataLevelList.Count; k++)
				{
					if (this.chunkDataLevelList[k].chunkName == tileName)
					{
						this.chunkDataLevelList.RemoveAt(k);
					}
				}
			}
			this.BuildAllTiles();
		}
	}

	public void SelectTile(LevelEditorTile myTile, bool doInterfaceUpdate)
	{
		if (myTile.tileFilled)
		{
			if (this.levelMode)
			{
				this.ClearSelections(false);
			}
			this.selectedTiles.Add(myTile);
			int num = (int)myTile.posX;
			int num2 = (int)myTile.posY;
			if (myTile.tileType == "Walls" || myTile.tileType == "Floors")
			{
				num *= 2;
				num2 *= 2;
			}
			if (this.levelMode)
			{
				this.SelectTileLevelModeGraphics(myTile);
			}
			else
			{
				this.tilemapSelectionBox.SetTile(num, num2, 0, this.interfaceSprites.GetSpriteIdByName("SelectionBoxSmall"));
			}
			if (doInterfaceUpdate)
			{
				this.UpdateInterface(false);
			}
		}
	}

	public void DeselectTile(LevelEditorTile myTile, bool doInterfaceUpdate)
	{
		if (myTile.tileFilled)
		{
			this.selectedTiles.Remove(myTile);
			int num = (int)myTile.posX;
			int num2 = (int)myTile.posY;
			if (myTile.tileType == "Walls" || myTile.tileType == "Floors")
			{
				num *= 2;
				num2 *= 2;
			}
			if (this.levelMode)
			{
				this.chunkSelectionBox2.SetActive(false);
				this.tileNameChunkSelect.text = string.Empty;
				this.SetNameText(this.tileNameChunkSelect, string.Empty, "Interface");
				this.specificQuestChunk.text = "None";
				this.SetNameText(this.specificQuestChunk, "None", "Interface");
			}
			else
			{
				this.tilemapSelectionBox.ClearTile(num, num2, 0);
			}
			if (doInterfaceUpdate)
			{
				this.UpdateInterface(false);
			}
		}
	}

	public void SetTileImage(LevelEditorTile myTile)
	{
		string text = string.Empty;
		string tileType = myTile.tileType;
		if (tileType != null)
		{
			if (LevelEditor.<>f__switch$map57 == null)
			{
				LevelEditor.<>f__switch$map57 = new Dictionary<string, int>(8)
				{
					{ "Walls", 0 },
					{ "Floors", 1 },
					{ "Objects", 2 },
					{ "Agents", 3 },
					{ "Lights", 4 },
					{ "PatrolPoints", 5 },
					{ "Items", 6 },
					{ "Level", 7 }
				};
			}
			int num;
			if (LevelEditor.<>f__switch$map57.TryGetValue(tileType, out num))
			{
				switch (num)
				{
				case 0:
				{
					tk2dSpriteCollectionData tk2dSpriteCollectionData = this.wallSprites;
					string tileName = myTile.tileName;
					switch (tileName)
					{
					case "WallNormal":
						text = "WallTileMap1-Alt-Large-Desat/1";
						goto IL_0389;
					case "WallsNormal":
						text = "Extras/2";
						goto IL_0389;
					case "Normal":
						text = "WallTileMap1-Alt-Large-Desat/1";
						goto IL_0389;
					case "WallWood":
						text = "NewWallsWood/1";
						goto IL_0389;
					case "WallsWood":
						text = "NewWallsWood/1";
						goto IL_0389;
					case "Wood":
						text = "NewWallsWood/1";
						goto IL_0389;
					case "WallSteel":
						text = "WallTilesSteel/1";
						goto IL_0389;
					case "WallsSteel":
						text = "WallTilesSteel/1";
						goto IL_0389;
					case "Steel":
						text = "WallTilesSteel/1";
						goto IL_0389;
					case "WallBorder":
						text = "NewWallsBorder/1";
						goto IL_0389;
					case "WallsBorder":
						text = "NewWallsBorder/1";
						goto IL_0389;
					case "Border":
						text = "NewWallsBorder/1";
						goto IL_0389;
					case "WallGlass":
						text = "WallsGlass/1";
						goto IL_0389;
					case "WallsGlass":
						text = "WallsGlass/1";
						goto IL_0389;
					case "Glass":
						text = "WallsGlass/1";
						goto IL_0389;
					case "Hedge":
						text = "WallsHedge/1";
						goto IL_0389;
					case "Cave":
						text = "WallsCave/1";
						goto IL_0389;
					case "WallsWeak":
						text = "Extras/3";
						goto IL_0389;
					case "WallsStrong":
						text = "Extras/4";
						goto IL_0389;
					case "WallsHideout":
						text = "Extras/2";
						goto IL_0389;
					case "Bars":
						text = "Extras/1";
						goto IL_0389;
					case "BarbedWire":
						text = "Extras/0";
						goto IL_0389;
					}
					text = "WallsNormalDowntown/0";
					IL_0389:
					break;
				}
				case 1:
				{
					tk2dSpriteCollectionData tk2dSpriteCollectionData = this.floorSprites;
					string tileName2 = myTile.tileName;
					switch (tileName2)
					{
					case "Normal":
						text = "T_WoodFloor/1";
						goto IL_06F0;
					case "SpawnerFloor":
						text = "T_WoodFloor/1";
						goto IL_06F0;
					case "MetalFloor":
						text = "T_MetalFloor/1";
						goto IL_06F0;
					case "GreyTile":
						goto IL_06F0;
					case "OfficeFloor":
						text = "T_OfficeFloor2/1";
						goto IL_06F0;
					case "CasinoFloor":
						text = "T_OfficeFloor/1";
						goto IL_06F0;
					case "HideoutFloor":
						text = "T_HideoutFloor/1";
						goto IL_06F0;
					case "BankFloor":
						text = "T_HideoutFloor/1";
						goto IL_06F0;
					case "HospitalFloor":
						text = "T_Hospital_Floor/1";
						goto IL_06F0;
					case "ArmoryFloor":
						text = "T_HideoutFloor/1";
						goto IL_06F0;
					case "PoliceStationFloor":
						text = "T_HideoutFloor/1";
						goto IL_06F0;
					case "FactoryFloor":
						text = "T_Factory_Floor/1";
						goto IL_06F0;
					case "DrugDenFloor":
						text = "T_DrugDen_Floor/1";
						goto IL_06F0;
					case "PrisonFloor":
						text = "T_Prison_Floor/1";
						goto IL_06F0;
					case "WoodSlats":
						text = "WoodSlats/1";
						goto IL_06F0;
					case "Bridge":
						goto IL_06F0;
					case "Hole":
						text = "T_Hole1/2";
						goto IL_06F0;
					case "FlamePit":
						text = "T_Industrial/2";
						goto IL_06F0;
					case "ConveyorBelt":
						text = "T_ConveyorBelt/1";
						goto IL_06F0;
					case "Water":
						text = "T_Lake/16";
						goto IL_06F0;
					case "Ice":
						text = "T_IceLake/15";
						goto IL_06F0;
					case "ArenaFloor":
						text = "Extras/2";
						goto IL_06F0;
					case "ClearFloor":
						text = "Extras/2";
						goto IL_06F0;
					case "ClearFloor2":
						text = "Extras/2";
						goto IL_06F0;
					case "Rug":
						text = "Extras/0";
						goto IL_06F0;
					case "Disposal":
						text = "Extras/1";
						goto IL_06F0;

						text = "GreyTile/1";
						goto IL_06F0;
					}
					text = "T_" + myTile.tileName + "/1";
					if (myTile.spriteCollectionData.GetSpriteIdByName(text) == 0)
					{
						text = "GreyTile/1";
					}
					IL_06F0:
					break;
				}
				case 2:
				{
					tk2dSpriteCollectionData tk2dSpriteCollectionData = this.objectSprites;
					text = myTile.tileName;
					string tileName3 = myTile.tileName;
					switch (tileName3)
					{
					case "Counter":
						text = "CounterEW";
						break;
					case "LaserEmitter":
						text = "LaserEmitterS";
						break;
					case "Window":
						text = "Window2";
						break;
					case "Bars":
						text = "BarsEW";
						break;
					case "BarbedWire":
						text = "BarbedWireEW";
						break;
					case "MovieScreen":
						text = "MovieScreenEW";
						break;
					case "SwitchFloor":
						text = "SwitchFloorEditor";
						break;
					case "EventTriggerFloor":
						text = "SwitchFloorEditor";
						break;
					}
					if (myTile.spriteCollectionData.GetSpriteIdByName(text) == 0 && text != "Safe")
					{
						text = "TrashCan-Old";
					}
					break;
				}
				case 3:
				{
					tk2dSpriteCollectionData tk2dSpriteCollectionData = this.agentSprites;
					text = myTile.tileName + "S";
					if (myTile.spriteCollectionData.GetSpriteIdByName(text) == 0)
					{
						text = "G_ResistanceLeaderS";
						for (int i = 0; i < this.customCharacterList.Count; i++)
						{
							if (this.customCharacterList[i].characterName == myTile.tileName)
							{
								text = this.customCharacterList[i].bodyType + "S";
								break;
							}
						}
					}
					string tileName4 = myTile.tileName;
					switch (tileName4)
					{
					case "SlumsAgent":
						text = "HoboS";
						break;
					case "IndustrialAgent":
						text = "HoboS";
						break;
					case "ParkAgent":
						text = "HoboS";
						break;
					case "DowntownAgent":
						text = "HoboS";
						break;
					case "UptownAgent":
						text = "HoboS";
						break;
					case "Hooligans":
						text = "GangbangerS";
						break;
					case "HooligansNoGangbangers":
						text = "ThiefS";
						break;
					case "GuardType":
						text = "GuardS";
						break;
					case "ParkHomeAgent":
						text = "HoboS";
						break;
					case "UptownHomeAgent":
						text = "UpperCrusterS";
						break;
					case "CaveAgent":
						text = "GorillaS";
						break;
					case "Kidnapped":
						text = "HackerS";
						break;
					case "HideoutAgent":
						text = "ThiefS";
						break;
					case "LabSpecimens":
						text = "GorillaS";
						break;
					case "CopB":
						text = "Cop2";
						break;
					}
					break;
				}
				case 4:
				{
					tk2dSpriteCollectionData tk2dSpriteCollectionData = this.interfaceSprites;
					text = "PlayerPosition4";
					break;
				}
				case 5:
				{
					tk2dSpriteCollectionData tk2dSpriteCollectionData = this.interfaceSprites;
					text = "PlayerIdentifier1";
					break;
				}
				case 6:
				{
					tk2dSpriteCollectionData tk2dSpriteCollectionData = this.itemSprites;
					text = myTile.tileName;
					break;
				}
				case 7:
					return;
				case 8:
					return;
				default:
					return;
				}
				myTile.tileMap.SetTile((int)myTile.posX, (int)myTile.posY, 0, myTile.spriteCollectionData.GetSpriteIdByName(text));
				return;
			}
		}
	}

	private void FixedUpdate()
	{
		if (!this.gc.loadCompleteReally || this.gc.loadLevel.restartingGame)
		{
			return;
		}
		if (this.loadMenu.activeSelf || this.helpScreen.activeSelf || this.initialSelection.activeSelf || this.workshopSubmission.activeSelf || this.gc.menuGUI.onMenu || this.longDescription.activeSelf)
		{
			return;
		}
		if (Input.GetKey(KeyCode.A) && !this.InputFieldFocused())
		{
			this.ScrollW();
		}
		if (Input.GetKey(KeyCode.D) && !this.InputFieldFocused())
		{
			this.ScrollE();
		}
		if (Input.GetKey(KeyCode.W) && !this.InputFieldFocused())
		{
			this.ScrollN();
		}
		if (Input.GetKey(KeyCode.S) && !this.InputFieldFocused())
		{
			this.ScrollS();
		}
		Vector3 vector = this.gc.cameraScript.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition);
		int num;
		int num2;
		if (this.currentLayer == "Walls" || this.currentLayer == "Floors" || this.currentLayer == "Floors2" || this.currentLayer == "Floors3")
		{
			num = (int)((vector.x + 0.32f) / 0.64f);
			num2 = (int)((vector.y + 0.32f) / 0.64f);
		}
		else
		{
			num = (int)((vector.x + 0.16f) / 0.32f);
			num2 = (int)((vector.y + 0.16f) / 0.32f);
		}
		if (num != this.previousMouseTileX || num2 != this.previousMouseTileY || (vector.x >= -0.64f && this.previousMousePosX < -0.64f) || (vector.y >= -0.64f && this.previousMousePosY < -0.64f))
		{
			this.previousMouseTileX = num;
			this.previousMouseTileY = num2;
			this.previousMousePosX = vector.x;
			this.previousMousePosY = vector.y;
			this.EnteredTile();
		}
	}

	private void Update()
	{
		if (!this.gc.loadCompleteReally || this.gc.loadLevel.restartingGame)
		{
			if (!this.loadingBlocker.activeSelf)
			{
				this.loadingBlocker.SetActive(true);
			}
			return;
		}
		if (this.loadingBlocker.activeSelf)
		{
			this.loadingBlocker.SetActive(false);
		}
		if (this.gc.playerAgent.go.activeSelf)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 1, 0);
			this.gc.playerAgent.go.SetActive(false);
			this.gc.mainGUI.toolbar.SetActive(false);
			this.gc.nonClickableGUI.GetComponent<CanvasGroup>().alpha = 0f;
			this.gc.mainGUI.invInterface.HideCursorText();
			this.gc.cameraScript.lightingSystem.enabled = false;
			this.holdingLeftMouse = false;
			this.clickedOverInterface = false;
			this.usingSquare = false;
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (this.loadMenu.activeSelf)
			{
				this.PressedCancelLoad();
			}
			else if (this.notification.activeSelf)
			{
				this.CloseNotification();
			}
			else if (this.longDescription.activeSelf)
			{
				this.CloseLongDescription();
			}
			else if (this.yesNoSelection.activeSelf)
			{
				this.PressedNoButton();
			}
			else if (this.helpScreen.activeSelf)
			{
				this.CloseHelpScreen();
			}
			else if (this.workshopSubmission.activeSelf && !this.workshopSubmissionOverlay.activeSelf)
			{
				this.CloseWorkshopSubmission();
			}
			else if (!this.gc.playerAgent.mainGUI.invInterface.justClosedMainMenu && !this.gc.mainGUI.menuGUI.gameObject.activeSelf && !this.workshopSubmissionOverlay.activeSelf)
			{
				this.gc.mainGUI.ShowMainMenu();
			}
		}
		if (!this.loadMenu.activeSelf && !this.initialSelection.activeSelf && !this.workshopSubmission.activeSelf && !this.gc.menuGUI.onMenu && !this.longDescription.activeSelf)
		{
			if (Input.GetMouseButtonDown(0) && !this.InputFieldFocused())
			{
				this.PressedMouseButton(0);
			}
			if (Input.GetMouseButtonDown(1) && !this.InputFieldFocused())
			{
				this.PressedMouseButton(1);
			}
			if (Input.GetMouseButtonUp(0))
			{
				this.ReleasedMouseButton(0);
			}
			if (Input.GetMouseButtonUp(1))
			{
				this.ReleasedMouseButton(1);
			}
			if (Input.GetMouseButton(0))
			{
				this.HeldMouseButton(0);
			}
			if (Input.GetMouseButton(1))
			{
				this.HeldMouseButton(1);
			}
			if (Input.GetKeyDown(KeyCode.Space) && !this.InputFieldFocused())
			{
				this.SwitchDrawSelect();
			}
			if (Input.GetKeyDown(KeyCode.Delete) && !this.campaignMode && !this.chunkPacksMode && !this.InputFieldFocused())
			{
				this.DeleteSelections();
			}
			if (!this.showingOneLayer)
			{
				if (Input.GetKey(KeyCode.LeftShift) && !this.InputFieldFocused())
				{
					this.ShowOneLayer();
				}
			}
			else if (!Input.GetKey(KeyCode.LeftShift))
			{
				this.ShowAllLayers();
			}
		}
		if (!this.initialSelection.activeSelf)
		{
			if ((Input.GetAxis("Mouse ScrollWheel") < 0f || Input.GetKeyDown(KeyCode.Z)) && !this.InputFieldFocused() && !this.loadMenu.gameObject.activeSelf && !this.helpScreen.gameObject.activeSelf)
			{
				this.ZoomOut();
			}
			if ((Input.GetAxis("Mouse ScrollWheel") > 0f || Input.GetKeyDown(KeyCode.X)) && !this.InputFieldFocused() && !this.loadMenu.gameObject.activeSelf && !this.helpScreen.gameObject.activeSelf)
			{
				this.ZoomIn();
			}
		}
		if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			if (this.loadMenu.gameObject.activeSelf)
			{
				this.scrollBarLoad.value -= 46f / ((this.numButtonsLoad + 1f - 16f) * 46f) * 2f;
			}
			else if (this.helpScreen.gameObject.activeSelf)
			{
				this.scrollBarHelp.value -= 0.2f;
			}
		}
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			if (this.loadMenu.gameObject.activeSelf)
			{
				this.scrollBarLoad.value += 46f / ((this.numButtonsLoad + 1f - 16f) * 46f) * 2f;
			}
			else if (this.helpScreen.gameObject.activeSelf)
			{
				this.scrollBarHelp.value += 0.2f;
			}
		}
	}

	public void CreateAgentList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		list.Add("BlueCollars");
		list.Add("BusinessOwners");
		list.Add("Creatures");
		list.Add("Entertainers");
		list.Add("Fighters");
		list.Add("GangbangerType");
		list.Add("GuardType");
		list.Add("SlumsAgent");
		list.Add("ParkAgent");
		list.Add("ParkHomeAgent");
		list.Add("UptownHomeAgent");
		list.Add("CaveAgent");
		list.Add("DowntownAgent");
		list.Add("UptownAgent");
		list.Add("HideoutAgent");
		list.Add("HideoutAgentIndustrial");
		list.Add("Hooligans");
		list.Add("HooligansNoGangbangers");
		list.Add("LawWorkers");
		list.Add("LabSpecimens");
		list.Add("WhiteCollars");
		list.Add("Kidnapped");
		list.Add("ArenaBattler");
		list2.Add("------------------------");
		list2.Add("Alien");
		list2.Add("Assassin");
		list2.Add("Athlete");
		list2.Add("Bartender");
		list2.Add("Bouncer");
		list2.Add("Businessman");
		list2.Add("Cannibal");
		list2.Add("Clerk");
		list2.Add("Comedian");
		list2.Add("Cop");
		list2.Add("Cop2");
		list2.Add("CopBot");
		list2.Add("RobotPlayer");
		list2.Add("Doctor");
		list2.Add("DrugDealer");
		list2.Add("Firefighter");
		list2.Add("Gangbanger");
		list2.Add("GangbangerB");
		list2.Add("Ghost");
		list2.Add("Gorilla");
		list2.Add("Guard");
		list2.Add("Guard2");
		list2.Add("Hacker");
		list2.Add("Hobo");
		list2.Add("Mafia");
		list2.Add("Mayor");
		list2.Add("Musician");
		list2.Add("OfficeDrone");
		list2.Add("ResistanceLeader");
		list2.Add("Robot");
		list2.Add("Scientist");
		list2.Add("ShapeShifter");
		list2.Add("Shopkeeper");
		list2.Add("Slave");
		list2.Add("Slavemaster");
		list2.Add("Soldier");
		list2.Add("Thief");
		list2.Add("UpperCruster");
		list2.Add("Vampire");
		list2.Add("WerewolfB");
		list2.Add("Worker");
		list2.Add("Wrestler");
		list2.Add("Zombie");
		if (this.gc.dcContent)
		{
			list2.Add("Courier");
			list2.Add("Demolitionist");
			list2.Add("MechPilot");
		}
		list3.Add("------------------------");
		for (int i = 0; i < this.customCharacterList.Count; i++)
		{
			list3.Add(this.customCharacterList[i].characterName);
		}
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count + list3.Count);
		this.OpenObjectLoad(list, list2, list3);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateItemList()
	{
		List<string> list = new List<string>();
		foreach (Unlock unlock in this.gc.sessionDataBig.freeItemUnlocks)
		{
			list.Add(unlock.unlockName);
		}
		list.Add("Money");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateObjectList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("ChestGood");
		list.Add("ImportantObject");
		list.Add("ImportantObjectNoChests");
		list.Add("VendingMachine");
		list2.Add("------------------------");
		list2.Add("AirConditioner");
		list2.Add("AlarmButton");
		list2.Add("Altar");
		list2.Add("AmmoDispenser");
		list2.Add("ArcadeGame");
		list2.Add("ATMMachine");
		list2.Add("AugmentationBooth");
		list2.Add("Barbecue");
		list2.Add("BarStool");
		list2.Add("Bathtub");
		list2.Add("Bed");
		list2.Add("Boulder");
		list2.Add("BoulderSmall");
		list2.Add("Bush");
		list2.Add("CapsuleMachine");
		list2.Add("Chair");
		list2.Add("Chair2");
		list2.Add("ChestBasic");
		list2.Add("CloneMachine");
		list2.Add("Computer");
		list2.Add("Counter");
		list2.Add("Crate");
		list2.Add("Desk");
		list2.Add("Door");
		list2.Add("Elevator");
		list2.Add("EventTriggerFloor");
		list2.Add("ExplodingBarrel");
		list2.Add("FireHydrant");
		list2.Add("Fireplace");
		list2.Add("FireSpewer");
		list2.Add("FlameGrate");
		list2.Add("FlamingBarrel");
		list2.Add("GasVent");
		list2.Add("Generator");
		list2.Add("Generator2");
		list2.Add("Gravestone");
		list2.Add("Jukebox");
		list2.Add("KillerPlant");
		list2.Add("Lamp");
		list2.Add("LaserEmitter");
		list2.Add("LoadoutMachine");
		list2.Add("Manhole");
		list2.Add("Mine");
		list2.Add("MovieScreen");
		list2.Add("PawnShopMachine");
		list2.Add("Plant");
		list2.Add("Podium");
		list2.Add("PoliceBox");
		list2.Add("PoolTable");
		list2.Add("PowerBox");
		list2.Add("Refrigerator");
		list2.Add("Safe");
		list2.Add("SatelliteDish");
		list2.Add("SecurityCam");
		list2.Add("Shelf");
		list2.Add("Sign");
		list2.Add("SlimeBarrel");
		list2.Add("SlimePuddle");
		list2.Add("SlotMachine");
		list2.Add("Speaker");
		list2.Add("Stove");
		list2.Add("SwitchBasic");
		list2.Add("SwitchFloor");
		list2.Add("Table");
		list2.Add("TableBig");
		list2.Add("Television");
		list2.Add("Toilet");
		list2.Add("TrashCan");
		list2.Add("Tree");
		list2.Add("Tube");
		list2.Add("Turntables");
		list2.Add("Turret");
		list2.Add("VendorCart");
		list2.Add("WaterPump");
		list2.Add("Well");
		list2.Add("Window");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void ActivateLoadMenu()
	{
		this.detailsTextTitleLoad.text = string.Empty;
		this.detailsTextDescriptionLoad.text = string.Empty;
		this.detailsTextImageLoad.enabled = false;
		this.detailsTextImageColor.enabled = false;
		this.chunkPreviewImage.SetActive(false);
		this.HideTopMenus();
		if (this.scrollingMenuType == "LoadLevelFeatures" || this.scrollingMenuType == "LoadCampaigns" || this.scrollingMenuType == "LoadCampaignDownloads" || this.scrollingMenuType == "LoadLevels" || this.scrollingMenuType == "LoadFile" || this.scrollingMenuType == "LoadPrefab" || this.scrollingMenuType == "LoadMusic" || this.scrollingMenuType == "LoadChunkPackChunks")
		{
			if (this.scrollingMenuType == "LoadLevelFeatures")
			{
				this.loadMenuExtraButton.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("DistrictDefaults", "Interface");
				this.loadMenuExtraButton.SetActive(true);
			}
			else if (this.scrollingMenuType == "LoadMusic")
			{
				this.loadMenuExtraButton.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Play", "Interface");
				this.loadMenuExtraButton.SetActive(true);
			}
			else if (this.scrollingMenuType == "LoadChunkPackChunks")
			{
				this.loadMenuExtraButton.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("SelectAll", "Interface");
				this.loadMenuExtraButton.SetActive(true);
			}
			else
			{
				this.loadMenuExtraButton.SetActive(false);
			}
		}
		else
		{
			this.loadMenuExtraButton.SetActive(false);
		}
		if (this.scrollingMenuType == "LoadLevelFeatures" || this.scrollingMenuType == "LoadMutatorsLevel" || this.scrollingMenuType == "LoadMutatorsCampaign" || this.scrollingMenuType == "LoadCampaignStack" || this.scrollingMenuType == "LoadMusic" || this.scrollingMenuType == "LoadChunkPackChunks" || this.scrollingMenuType == "LoadChunkPacksToCampaign")
		{
			this.loadMenuCancelButton.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Done", "Interface");
		}
		else
		{
			this.loadMenuCancelButton.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Cancel", "Interface");
		}
		this.loadInstructions.text = string.Empty;
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text2 = this.scrollingMenuType;
		switch (text2)
		{
		case "LoadCampaigns":
		{
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadFile", "Interface");
			Text text3 = this.loadInstructions;
			text3.text = text3.text + "\n" + text + "/Campaigns/";
			break;
		}
		case "LoadCampaignDownloads":
		{
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadFileDownloads", "Interface");
			Text text4 = this.loadInstructions;
			text4.text = text4.text + "\n" + text + "/CampaignDownloads/";
			break;
		}
		case "LoadLevels":
		{
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadFile", "Interface");
			Text text5 = this.loadInstructions;
			text5.text = text5.text + "\n" + text + "/Levels/";
			break;
		}
		case "LoadFile":
		{
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadFile", "Interface");
			Text text6 = this.loadInstructions;
			text6.text = text6.text + "\n" + text + "/Chunks/";
			break;
		}
		case "LoadPrefab":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadPrefab", "Interface");
			break;
		case "LoadChunksFile":
		{
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadFile", "Interface");
			Text text7 = this.loadInstructions;
			text7.text = text7.text + "\n" + text + "/Chunks/";
			break;
		}
		case "LoadChunkPacks":
		{
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadFile", "Interface");
			Text text8 = this.loadInstructions;
			text8.text = text8.text + "\n" + text + "/ChunkPacks/";
			break;
		}
		case "LoadChunkPackDownloads":
		{
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadFileDownloads", "Interface");
			Text text9 = this.loadInstructions;
			text9.text = text9.text + "\n" + text + "/ChunkPackDownloads/";
			break;
		}
		case "LoadChunkPacksToCampaign":
		{
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadFile", "Interface");
			Text text10 = this.loadInstructions;
			text10.text = text10.text + "\n" + text + "/ChunkPacks/";
			break;
		}
		case "LoadChunksPrefab":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadPrefab", "Interface");
			break;
		case "LoadLevelFeatures":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadLevelFeatures", "Interface");
			break;
		case "LoadChunkDescription":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadChunkDescription", "Interface");
			break;
		case "LoadChunkSpecialType":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadChunkSpecialType", "Interface");
			break;
		case "LoadQuests":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadQuests", "Interface");
			break;
		case "LoadCampaignStack":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadCampaignStack", "Interface");
			break;
		case "LoadDifficulty":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadDifficulty", "Interface");
			break;
		case "LoadRandomizeLevelContent":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_RandomizeLevelContent", "Interface");
			break;
		case "LoadRandomizeQuests":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_RandomizeQuests", "Interface");
			break;
		case "LoadAllowTeleport":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_AllowTeleport", "Interface");
			break;
		case "LoadUseOnlyChunkPacks":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_UseOnlyChunkPacks", "Interface");
			break;
		case "LoadChunkPackChunks":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadChunkPackChunks", "Interface");
			break;
		case "LoadLevelThemes":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadLevelThemes", "Interface");
			break;
		case "LoadDisasters":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadDisasters", "Interface");
			break;
		case "LoadMutatorsLevel":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadMutatorsLevel", "Interface");
			break;
		case "LoadMutatorsCampaign":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadMutatorsCampaign", "Interface");
			break;
		case "LoadMusic":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadMusic", "Interface");
			break;
		case "LoadCharactersCampaign":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadCharactersCampaign", "Interface");
			break;
		case "LoadCharactersCampaign2":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadCharactersCampaign", "Interface");
			break;
		case "LoadCharactersCampaign3":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadCharactersCampaign", "Interface");
			break;
		case "LoadCharactersCampaign4":
			this.loadInstructions.text = this.gc.nameDB.GetName("Help_LoadCharactersCampaign", "Interface");
			break;
		}
		this.loadMenu.gameObject.SetActive(true);
	}

	public void DeactivateLoadMenu()
	{
		int scrollBarNum = this.GetScrollBarNum();
		if (scrollBarNum != -1)
		{
			this.loadScrollbarPosAll[scrollBarNum] = this.scrollBarLoad.value;
		}
		this.gc.audioHandler.MusicStop();
		this.loadMenu.gameObject.SetActive(false);
	}

	public void OpenObjectLoad(List<string> dataList)
	{
		this.OpenObjectLoad(dataList, new List<string>(), new List<string>());
	}

	public void OpenObjectLoad(List<string> dataList, List<string> dataList2)
	{
		this.OpenObjectLoad(dataList, dataList2, new List<string>());
	}

	public void OpenObjectLoad(List<string> dataList, List<string> dataList2, List<string> dataList3)
	{
		if (dataList.Count + dataList2.Count + dataList3.Count <= 16)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			if (buttonData != null)
			{
				buttonData.isActive = false;
			}
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsDataLoad.Clear();
		List<ButtonData> list = new List<ButtonData>();
		List<ButtonData> list2 = new List<ButtonData>();
		float num = (float)((dataList.Count + dataList2.Count + dataList3.Count) * 46);
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, num);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num2 = -23f;
		for (int i = 0; i < dataList.Count + dataList2.Count + dataList3.Count; i++)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			buttonData2.resizeTextForBestFit = true;
			num2 -= 46f;
			string text = string.Empty;
			if (i >= dataList.Count + dataList2.Count)
			{
				text = dataList3[i - dataList.Count - dataList2.Count];
				list2.Add(buttonData2);
			}
			else if (i >= dataList.Count)
			{
				text = dataList2[i - dataList.Count];
				list.Add(buttonData2);
			}
			else
			{
				text = dataList[i];
				this.buttonsDataLoad.Add(buttonData2);
			}
			buttonData2.scrollingButtonType = text;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.scrollingHighlighted = false;
			string text2 = this.scrollingMenuType;
			switch (text2)
			{
			case "LoadWall":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Object");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadFloor":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Object");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadAgent":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Agent");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadItem":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Item");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadObject":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Object");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadLight":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Object");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadGoal":
				if (buttonData2.scrollingButtonType == "None")
				{
					buttonData2.buttonText = this.gc.nameDB.GetName("GameChooses", "Interface");
				}
				else
				{
					buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				}
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadDirection":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsDoor":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsFlameGrate":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsLaserEmitter":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsElevator":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsStringChest":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Item");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsString2Chest":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Item");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsString3Chest":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Item");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsStringAgentItems":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Item");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsStringAgentItems2":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Item");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadExtraVarsStringAgentItems3":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Item");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadProtectsProperty":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			case "LoadMutatorsLevel":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Unlock");
				if (this.curLevelMutators.Contains(buttonData2.scrollingButtonType))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadMutatorsCampaign":
				if (buttonData2.scrollingButtonType.Contains("NoD_"))
				{
					string text3 = Regex.Replace(buttonData2.scrollingButtonType, "NoD_", string.Empty);
					buttonData2.buttonText = this.gc.nameDB.GetName("Remove", "Interface") + " - " + this.gc.nameDB.GetName("LevelFeeling" + text3 + "_Name", "Interface");
				}
				else
				{
					buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Unlock");
				}
				if (this.curCampaignMutatorList.Contains(buttonData2.scrollingButtonType))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadCharactersCampaign":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Agent");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				if (this.curCampaignCharacter == buttonData2.scrollingButtonType || (this.curCampaignCharacter == string.Empty && buttonData2.scrollingButtonType == "PlayerChooses"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadCharactersCampaign2":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Agent");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				if (this.curCampaignCharacter2 == buttonData2.scrollingButtonType || (this.curCampaignCharacter2 == string.Empty && buttonData2.scrollingButtonType == "PlayerChooses"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadCharactersCampaign3":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Agent");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				if (this.curCampaignCharacter3 == buttonData2.scrollingButtonType || (this.curCampaignCharacter3 == string.Empty && buttonData2.scrollingButtonType == "PlayerChooses"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadCharactersCampaign4":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Agent");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				if (this.curCampaignCharacter4 == buttonData2.scrollingButtonType || (this.curCampaignCharacter4 == string.Empty && buttonData2.scrollingButtonType == "PlayerChooses"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadCharactersTesting":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Agent");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				if (this.testingCharacter == buttonData2.scrollingButtonType || (this.testingCharacter == string.Empty && buttonData2.scrollingButtonType == "None"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadDisasters":
				if (buttonData2.scrollingButtonType == "None")
				{
					buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				}
				else
				{
					buttonData2.buttonText = this.gc.nameDB.GetName("LevelFeeling" + buttonData2.scrollingButtonType + "_Name", "Interface");
				}
				if (this.curLevelDisaster == buttonData2.scrollingButtonType || (this.curLevelDisaster == string.Empty && buttonData2.scrollingButtonType == "None"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadMusic":
				switch (i)
				{
				case 0:
					buttonData2.buttonText = this.gc.nameDB.GetName("HomeBase", "Interface");
					break;
				case 1:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor1Name", "Interface") + " 1";
					break;
				case 2:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor1Name", "Interface") + " 2";
					break;
				case 3:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor1Name", "Interface") + " 3";
					break;
				case 4:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor2Name", "Interface") + " 1";
					break;
				case 5:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor2Name", "Interface") + " 2";
					break;
				case 6:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor2Name", "Interface") + " 3";
					break;
				case 7:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor3Name", "Interface") + " 1";
					break;
				case 8:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor3Name", "Interface") + " 2";
					break;
				case 9:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor3Name", "Interface") + " 3";
					break;
				case 10:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor4Name", "Interface") + " 1";
					break;
				case 11:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor4Name", "Interface") + " 2";
					break;
				case 12:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor4Name", "Interface") + " 3";
					break;
				case 13:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor5Name", "Interface") + " 1";
					break;
				case 14:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor5Name", "Interface") + " 2";
					break;
				case 15:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor5Name", "Interface") + " 3";
					break;
				case 16:
					buttonData2.buttonText = this.gc.nameDB.GetName("Floor6Name", "Interface");
					break;
				}
				if (this.curLevelMusic == buttonData2.scrollingButtonType || (this.curLevelMusic == string.Empty && buttonData2.scrollingButtonType == "None"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadDifficulty":
			{
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				int num4 = 0;
				if (buttonData2.scrollingButtonType != "Automatic")
				{
					string text4 = buttonData2.scrollingButtonType.Replace("Difficulty", string.Empty);
					num4 = int.Parse(text4);
					buttonData2.buttonText = this.gc.nameDB.GetName("Difficulty", "Interface") + " " + num4;
				}
				if (this.curLevelDifficulty == num4 || (this.curLevelDifficulty == 0 && buttonData2.scrollingButtonType == "Automatic"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			}
			case "LoadRandomizeLevelContent":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if ((this.curRandomizeLevelContent && buttonData2.scrollingButtonType == "YesButton") || (!this.curRandomizeLevelContent && buttonData2.scrollingButtonType == "NoButton"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadRandomizeQuests":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if ((this.curRandomizeQuests && buttonData2.scrollingButtonType == "YesButton") || (!this.curRandomizeQuests && buttonData2.scrollingButtonType == "NoButton"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadAllowTeleport":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if ((!this.curAllowTeleport && buttonData2.scrollingButtonType == "YesButton") || (this.curAllowTeleport && buttonData2.scrollingButtonType == "NoButton"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadUseOnlyChunkPacks":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if ((this.curUseOnlyChunkPacks && buttonData2.scrollingButtonType == "YesButton") || (!this.curUseOnlyChunkPacks && buttonData2.scrollingButtonType == "NoButton"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadLevelFeatures":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Object");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Agent");
					if (buttonData2.buttonText.Contains("E_"))
					{
						buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Item");
						if (buttonData2.buttonText.Contains("E_"))
						{
							buttonData2.buttonText = buttonData2.scrollingButtonType;
						}
					}
				}
				if (this.curLevelFeatures.Contains(buttonData2.scrollingButtonType))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadLevelThemes":
			{
				string text5 = string.Empty;
				int num5 = 0;
				string scrollingButtonType = buttonData2.scrollingButtonType;
				if (scrollingButtonType != null)
				{
					if (!(scrollingButtonType == "Slums"))
					{
						if (!(scrollingButtonType == "Industrial"))
						{
							if (!(scrollingButtonType == "Park"))
							{
								if (!(scrollingButtonType == "Downtown"))
								{
									if (!(scrollingButtonType == "Uptown"))
									{
										if (scrollingButtonType == "MayorVillage")
										{
											text5 = this.gc.nameDB.GetName("Floor6Name", "Interface");
											num5 = 5;
										}
									}
									else
									{
										text5 = this.gc.nameDB.GetName("Floor5Name", "Interface");
										num5 = 4;
									}
								}
								else
								{
									text5 = this.gc.nameDB.GetName("Floor4Name", "Interface");
									num5 = 3;
								}
							}
							else
							{
								text5 = this.gc.nameDB.GetName("Floor3Name", "Interface");
								num5 = 2;
							}
						}
						else
						{
							text5 = this.gc.nameDB.GetName("Floor2Name", "Interface");
							num5 = 1;
						}
					}
					else
					{
						text5 = this.gc.nameDB.GetName("Floor1Name", "Interface");
						num5 = 0;
					}
				}
				if (this.curLevelTheme == num5)
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				buttonData2.buttonText = text5;
				break;
			}
			case "LoadLevelThemesChunk":
			{
				string text5 = string.Empty;
				int num5 = 0;
				string scrollingButtonType2 = buttonData2.scrollingButtonType;
				if (scrollingButtonType2 != null)
				{
					if (!(scrollingButtonType2 == "Slums"))
					{
						if (!(scrollingButtonType2 == "Industrial"))
						{
							if (!(scrollingButtonType2 == "Park"))
							{
								if (!(scrollingButtonType2 == "Downtown"))
								{
									if (!(scrollingButtonType2 == "Uptown"))
									{
										if (scrollingButtonType2 == "MayorVillage")
										{
											text5 = this.gc.nameDB.GetName("Floor6Name", "Interface");
											num5 = 5;
										}
									}
									else
									{
										text5 = this.gc.nameDB.GetName("Floor5Name", "Interface");
										num5 = 4;
									}
								}
								else
								{
									text5 = this.gc.nameDB.GetName("Floor4Name", "Interface");
									num5 = 3;
								}
							}
							else
							{
								text5 = this.gc.nameDB.GetName("Floor3Name", "Interface");
								num5 = 2;
							}
						}
						else
						{
							text5 = this.gc.nameDB.GetName("Floor2Name", "Interface");
							num5 = 1;
						}
					}
					else
					{
						text5 = this.gc.nameDB.GetName("Floor1Name", "Interface");
						num5 = 0;
					}
				}
				if (this.curLevelTheme == num5)
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				buttonData2.buttonText = text5;
				break;
			}
			case "LoadChunkDescription":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Object");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
					if (buttonData2.buttonText.Contains("E_"))
					{
						buttonData2.buttonText = buttonData2.scrollingButtonType;
					}
				}
				break;
			case "LoadChunkSpecialType":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				if ("ChunkType" + this.chunkSpecialTypeField.text == buttonData2.scrollingButtonType || (this.chunkSpecialTypeField.text == "0" && buttonData2.scrollingButtonType == "None"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadQuests":
				buttonData2.buttonText = this.gc.nameDB.GetName(buttonData2.scrollingButtonType, "Interface");
				if (buttonData2.buttonText.Contains("E_"))
				{
					buttonData2.buttonText = buttonData2.scrollingButtonType;
				}
				break;
			}
		}
		if (this.scrollingMenuType != "LoadLevelThemes" && this.scrollingMenuType != "LoadLevelThemesChunk" && this.scrollingMenuType != "LoadMusic" && this.scrollingMenuType != "LoadDifficulty" && this.scrollingMenuType != "LoadCampaignStack" && this.scrollingMenuType != "LoadDirection" && this.scrollingMenuType != "LoadProtectsProperty" && this.scrollingMenuType != "LoadRandomizeLevelContent" && this.scrollingMenuType != "LoadRandomizeQuests" && this.scrollingMenuType != "LoadExtraVarsDoor" && this.scrollingMenuType != "LoadExtraVarsLaserEmitter" && this.scrollingMenuType != "LoadExtraVarsElevator" && this.scrollingMenuType != "LoadExtraVarsFlameGrate" && this.scrollingMenuType != "LoadAllowTeleport" && this.scrollingMenuType != "LoadUseOnlyChunkPacks")
		{
			this.buttonsDataLoad.Sort();
			list.Sort();
			this.buttonsDataLoad.AddRange(list);
			this.buttonsDataLoad.AddRange(list2);
		}
		for (int j = 0; j < this.buttonsDataLoad.Count; j++)
		{
			this.buttonsDataLoad[j].scrollingButtonNum = j;
			if (this.buttonsDataLoad[j].scrollingButtonType == "PlayerChooses")
			{
				this.buttonsDataLoad[j].buttonText = this.buttonsDataLoad[j].buttonText.Replace("- ", string.Empty);
			}
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void CreateWallList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("WallsNormal");
		list.Add("WallsWeak");
		list.Add("WallsStrong");
		list.Add("WallsHideout");
		list2.Add("------------------------");
		list2.Add("Normal");
		list2.Add("Border");
		list2.Add("Wood");
		list2.Add("Steel");
		list2.Add("Cave");
		list2.Add("Hedge");
		list2.Add("Glass");
		list2.Add("Bars");
		list2.Add("BarbedWire");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateFloorList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("Rug");
		list.Add("Disposal");
		list2.Add("------------------------");
		list2.Add("Normal");
		list2.Add("MetalFloor");
		list2.Add("PurpleRug");
		list2.Add("BlueRug");
		list2.Add("DarkBlueRug");
		list2.Add("GreenRug");
		list2.Add("RedRug");
		list2.Add("BathroomTile");
		list2.Add("Checkerboard");
		list2.Add("Checkerboard2");
		list2.Add("OfficeFloor");
		list2.Add("CasinoFloor");
		list2.Add("HideoutFloor");
		list2.Add("BankFloor");
		list2.Add("HospitalFloor");
		list2.Add("ArmoryFloor");
		list2.Add("PoliceStationFloor");
		list2.Add("FactoryFloor");
		list2.Add("DrugDenFloor");
		list2.Add("PrisonFloor");
		list2.Add("CaveFloor");
		list2.Add("DirtFloor");
		list2.Add("Bathhouse");
		list2.Add("DanceFloor");
		list2.Add("Gym");
		list2.Add("Mall");
		list2.Add("Posh");
		list2.Add("WoodClean");
		list2.Add("WoodSlats");
		list2.Add("IceRink");
		list2.Add("Pool");
		list2.Add("Canal");
		list2.Add("CityParkFloor");
		list2.Add("CleanTiles");
		list2.Add("DirtyTiles");
		list2.Add("DanceFloorRaised");
		list2.Add("CleanTilesRaised");
		list2.Add("SmallTiles");
		list2.Add("ElectronicPlates");
		list2.Add("SolidPlates");
		list2.Add("Facility");
		list2.Add("MetalPlates");
		list2.Add("Muted");
		list2.Add("Hole");
		list2.Add("FlamePit");
		list2.Add("ConveyorBelt");
		list2.Add("Water");
		list2.Add("Ice");
		list2.Add("ArenaFloor");
		list2.Add("BrickIndoor");
		list2.Add("ClearFloor");
		list2.Add("ClearFloor2");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateLightList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("BarLight");
		list.Add("BarMoodLight");
		list.Add("DanceFloorLight");
		list.Add("CasinoLight");
		list.Add("ShadyInteriorLight");
		list.Add("ShadyInteriorLightLevel3");
		list.Add("HomeLightVaried");
		list.Add("PrisonLight");
		list.Add("ArenaLight");
		list.Add("PoliceStationLight");
		list.Add("CaveLight");
		list.Add("MilitaryOutpostLight");
		list2.Add("------------------------");
		list2.Add("DefaultLight");
		list2.Add("RedLight");
		list2.Add("WhiteLight");
		list2.Add("PinkLight");
		list2.Add("PinkWhiteLight");
		list2.Add("BlueLight");
		list2.Add("PurpleLight");
		list2.Add("CyanLight");
		list2.Add("GreenLight");
		list2.Add("CyanGreenLight");
		list2.Add("LabLight");
		list2.Add("HomeLight");
		list2.Add("KitchenLight");
		list2.Add("OfficeLight");
		list2.Add("HospitalLight");
		list2.Add("BankLight");
		list2.Add("GraveyardLight");
		list2.Add("FarmLight");
		list2.Add("PoolLight");
		list2.Add("ZooLight");
		list2.Add("PrivateClubLight");
		list2.Add("LightBlueLight");
		list2.Add("FireStationLight");
		list2.Add("ArenaRingLight");
		list2.Add("LakeLight");
		list2.Add("MallLight");
		list2.Add("TVStationLight");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateLevelFeatureList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("Tracks");
		list.Add("Tracks1");
		list.Add("Tracks2");
		list.Add("Tracks3");
		list.Add("Tracks4");
		list.Add("Tracks5");
		list.Add("Tracks6");
		list.Add("Tracks7");
		list.Add("Tracks8");
		list.Add("Tracks9");
		list.Add("FlameGrate");
		list.Add("LockdownWall");
		list.Add("Lake");
		list.Add("PowerBox");
		list.Add("SlimeBarrel");
		list.Add("OilSpill");
		list.Add("VendingMachine");
		list.Add("TrashCan");
		list.Add("VendorCart");
		list.Add("PoliceBox");
		list.Add("AlarmButton");
		list.Add("Manhole");
		list.Add("FireHydrant");
		list.Add("ExplodingSlimeBarrel");
		list.Add("FlamingBarrel");
		list.Add("Barbecue");
		list.Add("Tree");
		list.Add("Boulder");
		list.Add("Bush");
		list.Add("Mine");
		list.Add("BearTrap");
		list.Add("Lamp");
		list2.Add("------------------------");
		list2.Add("Mayor");
		list2.Add("Hobo");
		list2.Add("Musician");
		list2.Add("Cop");
		list2.Add("CopBot");
		list2.Add("Gangbanger");
		list2.Add("Mafia");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public List<string> CreateLevelFeatureListSlums()
	{
		return new List<string> { "PowerBox", "VendingMachine", "TrashCan", "FireHydrant", "FlamingBarrel", "Lamp", "Hobo", "Cop", "Gangbanger" };
	}

	public List<string> CreateLevelFeatureListIndustrial()
	{
		return new List<string>
		{
			"Tracks", "FlameGrate", "PowerBox", "OilSpill", "VendingMachine", "TrashCan", "FireHydrant", "ExplodingSlimeBarrel", "FlamingBarrel", "Lamp",
			"Hobo", "Cop", "Gangbanger"
		};
	}

	public List<string> CreateLevelFeatureListPark()
	{
		return new List<string>
		{
			"Lake", "SlimeBarrel", "VendingMachine", "TrashCan", "VendorCart", "FlamingBarrel", "Barbecue", "Tree", "Boulder", "Bush",
			"Mine", "BearTrap", "Lamp", "Hobo", "Gangbanger"
		};
	}

	public List<string> CreateLevelFeatureListDowntown()
	{
		return new List<string>
		{
			"Tracks", "PowerBox", "VendingMachine", "TrashCan", "PoliceBox", "AlarmButton", "Manhole", "FireHydrant", "Lamp", "Hobo",
			"Cop", "Gangbanger", "Mafia"
		};
	}

	public List<string> CreateLevelFeatureListUptown()
	{
		return new List<string>
		{
			"LockdownWall", "PowerBox", "VendingMachine", "TrashCan", "PoliceBox", "AlarmButton", "FireHydrant", "Lamp", "Hobo", "Cop",
			"CopBot"
		};
	}

	public List<string> CreateLevelFeatureListMayorVillage()
	{
		return new List<string> { "PowerBox", "VendingMachine", "TrashCan", "FireHydrant", "Lamp", "Mayor", "Hobo", "Cop" };
	}

	public void CreateLevelThemeList()
	{
		List<string> list = new List<string>();
		list.Add("Slums");
		list.Add("Industrial");
		list.Add("Park");
		list.Add("Downtown");
		list.Add("Uptown");
		list.Add("MayorVillage");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateDisasterList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("None");
		foreach (RandomElement randomElement in this.gc.randomSelection.randomListTableStatic["LevelFeelings"].elementList)
		{
			list2.Add(randomElement.rName);
		}
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateMusicList()
	{
		List<string> list = new List<string>();
		list.Add("Home_Base_v2");
		list.Add("Level1_1");
		list.Add("Level1_2");
		list.Add("Level1_3");
		list.Add("Level2_1");
		list.Add("Level2_2");
		list.Add("Level2_3");
		list.Add("Level3_1");
		list.Add("Level3_2");
		list.Add("Level3_3");
		list.Add("Level4_1");
		list.Add("Level4_2");
		list.Add("Level4_3");
		list.Add("Level5_1");
		list.Add("Level5_2");
		list.Add("Level5_3");
		list.Add("Level6");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateMutatorListLevel()
	{
		List<string> list = new List<string>();
		list.Add("NoGuns");
		list.Add("NoMelee");
		list.Add("RocketLaunchers");
		list.Add("InfiniteAmmo");
		list.Add("InfiniteAmmoNormalWeapons");
		list.Add("InfiniteMeleeDurability");
		list.Add("LowHealth");
		list.Add("HalfHealth");
		list.Add("FullHealth");
		list.Add("EveryoneHatesYou");
		list.Add("SpeedUp");
		list.Add("SlowDown");
		list.Add("ZombieMutator");
		list.Add("RogueVision");
		list.Add("ExplodingBodies");
		list.Add("NoCops");
		list.Add("MixedUpLevels");
		list.Add("SupercopsReplaceCops");
		list.Add("MoneyRewards");
		list.Add("ManyWerewolf");
		list.Add("HighCost");
		list.Add("AssassinsEveryLevel");
		list.Add("DoctorsMoreImportant");
		list.Add("BigKnockbackForAll");
		list.Add("NoCowards");
		list.Add("CannibalsDontAttack");
		list.Add("TimeLimit");
		list.Add("TimeLimit2");
		list.Add("TimeLimitQuestsGiveMoreTime");
		list.Add("GorillaTown");
		list.Add("NoLimits");
		list.Add("ZombiesWelcome");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateMutatorListCampaign()
	{
		List<string> list = new List<string>();
		foreach (Unlock unlock in this.gc.sessionDataBig.challengeUnlocks)
		{
			list.Add(unlock.unlockName);
		}
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateCharacterList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (!(this.scrollingMenuType == "LoadCharactersTesting"))
		{
			list.Add("PlayerChooses");
		}
		list.Add("Hobo");
		list.Add("Soldier");
		list.Add("Gangbanger");
		list.Add("Thief");
		list.Add("Shopkeeper");
		list.Add("GangbangerB");
		list.Add("Bartender");
		list.Add("Hacker");
		list.Add("Doctor");
		list.Add("Scientist");
		list.Add("Gorilla");
		list.Add("Cop");
		list.Add("Vampire");
		list.Add("Wrestler");
		list.Add("Assassin");
		list.Add("Comedian");
		list.Add("Athlete");
		list.Add("ShapeShifter");
		list.Add("Businessman");
		list.Add("Werewolf");
		list.Add("Cannibal");
		list.Add("Slavemaster");
		list.Add("Zombie");
		list.Add("Firefighter");
		list.Add("Mafia");
		list.Add("RobotPlayer");
		if (this.gc.dcContent)
		{
			list.Add("Guard");
			list.Add("Bouncer");
			list.Add("Alien");
			list.Add("Courier");
			list.Add("MechPilot");
			list.Add("Demolitionist");
		}
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/CloudData/Characters/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/CloudData/Characters/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/CloudData/Characters/");
		DirectoryInfo[] directories = directoryInfo2.GetDirectories();
		this.numButtonsLoad = (float)directories.Length;
		List<SaveCharacterData> list3 = new List<SaveCharacterData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = directories[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(string.Concat(new string[] { text, "/CloudData/Characters/", text2, "/", text2, ".dat" })))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(string.Concat(new string[] { text, "/CloudData/Characters/", text2, "/", text2, ".dat" }), FileMode.Open);
					list3.Add((SaveCharacterData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load chunks data: " + text2);
				}
			}
			num++;
		}
		if (list3.Count > 0)
		{
			list2.Add("------------------------");
		}
		for (int i = 0; i < list3.Count; i++)
		{
			list2.Add(list3[i].characterName);
		}
		this.customCharacterList = list3;
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateGoalList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("None");
		list2.Add("Idle");
		list2.Add("Guard");
		list2.Add("Patrol");
		list2.Add("Dance");
		list2.Add("IceSkate");
		list2.Add("Swim");
		list2.Add("ListenToJokeNPC");
		list2.Add("Joke");
		list2.Add("Sit");
		list2.Add("Sleep");
		list2.Add("CuriousObject");
		list2.Add("Wander");
		list2.Add("WanderInOwnedProperty");
		list2.Add("WanderFar");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateDirectionList()
	{
		List<string> list = new List<string>();
		list.Add("None");
		list.Add("North");
		list.Add("South");
		list.Add("East");
		list.Add("West");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateExtraVarsDoorList()
	{
		List<string> list = new List<string>();
		list.Add("Normal");
		list.Add("LockedMaterialRandom");
		list.Add("LockedNormal");
		list.Add("LockedSteel");
		list.Add("DoorNoEntry");
		list.Add("LockDetonatorNoRandom");
		list.Add("DetonatorRandom");
		list.Add("LockDetonator");
		list.Add("Arena");
		list.Add("PanicRoom");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateExtraVarsFlameGrateList()
	{
		List<string> list = new List<string>();
		list.Add("Intermittent");
		list.Add("Constant");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateExtraVarsLaserEmitterList()
	{
		List<string> list = new List<string>();
		list.Add("Normal");
		list.Add("WeaponDetector");
		list.Add("Explosive");
		list.Add("Alarm");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateExtraVarsElevatorList()
	{
		List<string> list = new List<string>();
		list.Add("LevelStart");
		list.Add("LevelEnd");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateExtraVarsStringChestList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("None");
		if (this.currentInterface == "Agents")
		{
			list.Add("Randomized");
		}
		foreach (Unlock unlock in this.gc.sessionDataBig.freeItemUnlocks)
		{
			list2.Add(unlock.unlockName);
		}
		list2.Add("Money");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateProtectsPropertyList()
	{
		List<string> list = new List<string>();
		list.Add("No");
		list.Add("Hostile");
		list.Add("Annoyed");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateChunkDescriptionList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("None");
		list2.Add("Cabin");
		list2.Add("HedgeMaze");
		list2.Add("MilitaryOutpost");
		list2.Add("Cave");
		list2.Add("Greenhouse");
		list2.Add("Farm");
		list2.Add("Arena");
		list2.Add("DanceClub");
		list2.Add("MusicHall");
		list2.Add("Arcade");
		list2.Add("Hotel");
		list2.Add("IceRink");
		list2.Add("Mall");
		list2.Add("MovieTheater");
		list2.Add("TVStation");
		list2.Add("CityPark");
		list2.Add("Church");
		list2.Add("GatedCommunity");
		list2.Add("Mansion");
		list2.Add("Bathhouse");
		list2.Add("Zoo");
		list2.Add("PrivateClub");
		list2.Add("ConfiscationCenter");
		list2.Add("DeportationCenter");
		list2.Add("PoliceOutpost");
		list2.Add("HouseUptown");
		list2.Add("Pit");
		list2.Add("FireStation");
		list2.Add("PodiumPark");
		list2.Add("MayorOffice");
		list2.Add("MayorHouse");
		list2.Add("Apartments");
		list2.Add("DrugDen");
		list2.Add("House");
		list2.Add("OfficeBuilding");
		list2.Add("Shack");
		list2.Add("Armory");
		list2.Add("Bar");
		list2.Add("Casino");
		list2.Add("Lab");
		list2.Add("Bank");
		list2.Add("Bathroom");
		list2.Add("Graveyard");
		list2.Add("Hideout");
		list2.Add("Hospital");
		list2.Add("PoliceStation");
		list2.Add("Prison");
		list2.Add("Shop");
		list2.Add("SlaveShop");
		list2.Add("Generic");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateChunkSpecialTypeList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("None");
		list2.Add("ChunkType1");
		list2.Add("ChunkType2");
		list2.Add("ChunkType3");
		list2.Add("ChunkType4");
		list2.Add("ChunkType10");
		list2.Add("ChunkType11");
		list2.Add("ChunkType12");
		list2.Add("ChunkType13");
		list2.Add("ChunkType14");
		list2.Add("ChunkType15");
		list2.Add("ChunkType16");
		list2.Add("ChunkType17");
		list2.Add("ChunkType18");
		list2.Add("ChunkType19");
		list2.Add("ChunkType20");
		list2.Add("ChunkType21");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateDifficultyList()
	{
		List<string> list = new List<string>();
		list.Add("Automatic");
		list.Add("Difficulty1");
		list.Add("Difficulty2");
		list.Add("Difficulty3");
		list.Add("Difficulty4");
		list.Add("Difficulty5");
		list.Add("Difficulty6");
		list.Add("Difficulty7");
		list.Add("Difficulty8");
		list.Add("Difficulty9");
		list.Add("Difficulty10");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateQuestList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add("None");
		list.Add("Random");
		list2.Add("Destroy");
		list2.Add("DestroyAll");
		list2.Add("DestroyAndRetrieve");
		list2.Add("FreeSlave");
		list2.Add("Kill");
		list2.Add("KillAll");
		list2.Add("KillAndRetrieve");
		list2.Add("PrisonBreak");
		list2.Add("Rescue");
		list2.Add("Retrieve");
		list2.Add("UseAll");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)(list.Count + list2.Count);
		this.OpenObjectLoad(list, list2);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateRandomizeLevelContentList()
	{
		List<string> list = new List<string>();
		list.Add("NoButton");
		list.Add("YesButton");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateRandomizeQuestsList()
	{
		List<string> list = new List<string>();
		list.Add("NoButton");
		list.Add("YesButton");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateAllowTeleportList()
	{
		List<string> list = new List<string>();
		list.Add("NoButton");
		list.Add("YesButton");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateUseOnlyChunkPacksList()
	{
		List<string> list = new List<string>();
		list.Add("NoButton");
		list.Add("YesButton");
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateCampaignStack()
	{
		this.ActivateLoadMenu();
		this.numButtonsLoad = (float)this.curLevelNameList.Count;
		this.OpenObjectLoad(this.curLevelNameList);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}
}
