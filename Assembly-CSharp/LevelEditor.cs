using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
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

	public List<LevelEditorTile> chunkTiles = new List<LevelEditorTile>();

	public List<ChunkData> chunkDataLevelList = new List<ChunkData>();

	public List<string> curLevelFeatures = new List<string>();

	public List<string> curLevelMutators = new List<string>();

	public string curLevelDisaster;

	public string curLevelMusic;

	public int curLevelTheme;

	public List<string> curLevelNameList = new List<string>();

	public List<LevelData> curLevelList = new List<LevelData>();

	public List<string> curCampaignMutatorList = new List<string>();

	public string curCampaignCharacter;

	public List<SaveCharacterData> customCharacterList = new List<SaveCharacterData>();

	public SaveCharacterData curCustomCharacterData;

	public int curStackNum;

	public string testingCharacter;

	public SaveCharacterData testingCustomCharacterData;

	public string chunkName;

	public int chunkShape;

	public string chunkDescription;

	public int chunkShapelevelMode;

	public ChunkData loadedChunkData;

	public int chunkIDCount;

	public bool holdingLeftMouse;

	public bool holdingRightMouse;

	public bool deselecting;

	public string mode;

	public string currentInterface;

	public string currentLayer;

	public bool showingOneLayer;

	public bool loadingPrefab;

	public string scrollingMenuType;

	public bool levelMode;

	public bool campaignMode;

	private GameObject objectTypeButtons;

	private GameObject wallsButton;

	private GameObject floorsButton;

	private GameObject floors2Button;

	private GameObject floors3Button;

	private GameObject objectsButton;

	private GameObject agentsButton;

	private GameObject lightsButton;

	private GameObject patrolPointsButton;

	private GameObject chunksButton;

	private GameObject levelEditorInterfaces;

	private GameObject wallInterface;

	private GameObject floorInterface;

	private GameObject objectInterface;

	private GameObject agentInterface;

	private GameObject lightInterface;

	private GameObject patrolPointInterface;

	private GameObject chunkInterface;

	private GameObject chunkEditingButtons;

	private GameObject levelEditingButtons;

	private GameObject campaignEditingButtons;

	private GameObject chunkSelectionBox;

	private GameObject initialSelection;

	private InputField chunkShapeField;

	private InputField chunkDescriptionField;

	private InputField chunkNameField;

	public GameObject loadMenu;

	public Scrollbar scrollBarLoad;

	public List<ButtonData> buttonsDataLoad = new List<ButtonData>();

	public GameObject contentLoad;

	public ScrollerController scrollerControllerLoad;

	public Text detailsTextTitleLoad;

	public Text detailsTextDescriptionLoad;

	public Image detailsTextImageLoad;

	private Text modeText;

	private Text interfaceTypeText;

	private Text lightingButtonText;

	private Text staticChunkDifficultyText;

	public float loadScrollbarPos;

	public float loadPrefabScrollbarPos;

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

	private InputField tileNameObject;

	private InputField spawnChanceObject;

	private InputField importantObject;

	private InputField ownedByIDObject;

	private InputField extraVarObject;

	private InputField directionObject;

	private InputField oneOfEachSceneObject;

	private InputField tileNameAgent;

	private InputField spawnChanceAgent;

	private InputField spawnChance2Agent;

	private InputField spawnChance3Agent;

	private InputField importantAgent;

	private InputField ownerIDAgent;

	private InputField extraVarAgent;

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

	private InputField tileNameChunk;

	private InputField rotationChunk;

	private InputField directionXChunk;

	private InputField directionYChunk;

	private Text chunkShapeText;

	public ChunkLoadBasic chunkLoadBasic;

	public bool overInterface;

	private LevelEditorMenus levelEditorMenus;

	private float numButtonsLoad;

	public int previousMouseTileX;

	public int previousMouseTileY;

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
			this.tilemapBackground = this.levelEditorTileMaps.transform.Find("LevelEditorBackgroundTiles").GetComponent<tk2dTileMap>();
			this.tilemapFloor = this.levelEditorTileMaps.transform.Find("LevelEditorFloorTiles").GetComponent<tk2dTileMap>();
			this.tilemapFloor2 = this.levelEditorTileMaps.transform.Find("LevelEditorFloor2Tiles").GetComponent<tk2dTileMap>();
			this.tilemapFloor3 = this.levelEditorTileMaps.transform.Find("LevelEditorFloor3Tiles").GetComponent<tk2dTileMap>();
			this.tilemapWall = this.levelEditorTileMaps.transform.Find("LevelEditorWallTiles").GetComponent<tk2dTileMap>();
			this.tilemapPatrolPoint = this.levelEditorTileMaps.transform.Find("LevelEditorPatrolPointTiles").GetComponent<tk2dTileMap>();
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
			this.tilemapLightRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorLightTiles Render Data").gameObject;
			this.tilemapObjectRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorObjectTiles Render Data").gameObject;
			this.tilemapAgentRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorAgentTiles Render Data").gameObject;
			this.tilemapDividerRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorDividerTiles Render Data").gameObject;
			this.tilemapSelectionBoxRenderData = this.levelEditorTileMaps.transform.Find("LevelEditorSelectionBoxTiles Render Data").gameObject;
			this.objectTypeButtons = base.transform.Find("ObjectTypeButtons").gameObject;
			this.chunkEditingButtons = this.objectTypeButtons.transform.Find("ChunkEditingButtons").gameObject;
			this.levelEditingButtons = this.objectTypeButtons.transform.Find("LevelEditingButtons").gameObject;
			this.campaignEditingButtons = this.objectTypeButtons.transform.Find("CampaignEditingButtons").gameObject;
			this.wallsButton = this.chunkEditingButtons.transform.Find("WallsButton").gameObject;
			this.floorsButton = this.chunkEditingButtons.transform.Find("FloorsButton").gameObject;
			this.floors2Button = this.chunkEditingButtons.transform.Find("Floors2Button").gameObject;
			this.floors3Button = this.chunkEditingButtons.transform.Find("Floors3Button").gameObject;
			this.objectsButton = this.chunkEditingButtons.transform.Find("ObjectsButton").gameObject;
			this.agentsButton = this.chunkEditingButtons.transform.Find("AgentsButton").gameObject;
			this.lightsButton = this.chunkEditingButtons.transform.Find("LightsButton").gameObject;
			this.patrolPointsButton = this.chunkEditingButtons.transform.Find("PatrolPointsButton").gameObject;
			this.chunksButton = this.objectTypeButtons.transform.Find("ChunksButton").gameObject;
			this.levelEditorInterfaces = base.transform.Find("LevelEditorInterfaces").gameObject;
			this.wallInterface = this.levelEditorInterfaces.transform.Find("LevelEditorWallInterface").gameObject;
			this.floorInterface = this.levelEditorInterfaces.transform.Find("LevelEditorFloorInterface").gameObject;
			this.objectInterface = this.levelEditorInterfaces.transform.Find("LevelEditorObjectInterface").gameObject;
			this.agentInterface = this.levelEditorInterfaces.transform.Find("LevelEditorAgentInterface").gameObject;
			this.lightInterface = this.levelEditorInterfaces.transform.Find("LevelEditorLightInterface").gameObject;
			this.patrolPointInterface = this.levelEditorInterfaces.transform.Find("LevelEditorPatrolPointInterface").gameObject;
			this.chunkInterface = this.levelEditorInterfaces.transform.Find("LevelEditorChunkInterface").gameObject;
			this.chunkSelectionBox = base.transform.Find("ChunkSelectionBox").gameObject;
			this.chunkSelectionBox.SetActive(true);
			this.modeText = base.transform.Find("OtherText").transform.Find("ModeText").GetComponent<Text>();
			this.interfaceTypeText = base.transform.Find("OtherText").transform.Find("InterfaceTypeText").GetComponent<Text>();
			this.lightingButtonText = base.transform.Find("OtherText").transform.Find("LightingButton").transform.Find("Text").GetComponent<Text>();
			this.staticChunkDifficultyText = base.transform.Find("OtherText").transform.Find("StaticChunkDifficultyButton").transform.Find("Text").GetComponent<Text>();
			this.initialSelection = base.transform.Find("InitialSelection").gameObject;
			this.chunkShapeField = this.initialSelection.transform.Find("ChunkShape").GetComponent<InputField>();
			this.chunkDescriptionField = base.transform.Find("OtherText").transform.Find("ChunkDescription").GetComponent<InputField>();
			this.chunkNameField = base.transform.Find("OtherText").transform.Find("ChunkName").GetComponent<InputField>();
			this.inputFieldList.Add(this.chunkDescriptionField);
			this.inputFieldList.Add(this.chunkNameField);
			this.loadMenu = base.transform.Find("LevelEditorLoadChunk").gameObject;
			this.scrollBarLoad = this.loadMenu.transform.Find("Scrollbar").GetComponent<Scrollbar>();
			this.contentLoad = this.loadMenu.transform.Find("ScrollView").transform.Find("Content").gameObject;
			this.scrollerControllerLoad = this.loadMenu.transform.Find("ScrollerController").GetComponent<ScrollerController>();
			this.detailsTextTitleLoad = this.loadMenu.transform.Find("Details").transform.Find("DetailsTitle").GetComponent<Text>();
			this.detailsTextDescriptionLoad = this.loadMenu.transform.Find("Details").transform.Find("DetailsText").GetComponent<Text>();
			this.detailsTextImageLoad = this.loadMenu.transform.Find("Details").transform.Find("DetailsImage").GetComponent<Image>();
			this.detailsTextTitleLoad.text = string.Empty;
			this.detailsTextDescriptionLoad.text = string.Empty;
			this.detailsTextImageLoad.enabled = false;
			this.scrollerControllerLoad.menuType = "LevelEditorLoad";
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
			this.inputFieldList.Add(this.tileNameFloor);
			this.inputFieldList.Add(this.spawnChanceFloor);
			this.inputFieldList.Add(this.ownedByIDFloor);
			this.inputFieldList.Add(this.extraVarFloor);
			this.inputFieldList.Add(this.multipleInChunkFloor);
			this.inputFieldList.Add(this.prisonFloor);
			this.inputFieldList.Add(this.layerFloor);
			this.tileNameObject = this.objectInterface.transform.Find("TileNameObject").GetComponent<InputField>();
			this.spawnChanceObject = this.objectInterface.transform.Find("SpawnChanceObject").GetComponent<InputField>();
			this.importantObject = this.objectInterface.transform.Find("ImportantObject").GetComponent<InputField>();
			this.ownedByIDObject = this.objectInterface.transform.Find("OwnedByIDObject").GetComponent<InputField>();
			this.extraVarObject = this.objectInterface.transform.Find("ExtraVarObject").GetComponent<InputField>();
			this.directionObject = this.objectInterface.transform.Find("DirectionObject").GetComponent<InputField>();
			this.oneOfEachSceneObject = this.objectInterface.transform.Find("OneOfEachSceneObject").GetComponent<InputField>();
			this.inputFieldList.Add(this.tileNameObject);
			this.inputFieldList.Add(this.spawnChanceObject);
			this.inputFieldList.Add(this.importantObject);
			this.inputFieldList.Add(this.ownedByIDObject);
			this.inputFieldList.Add(this.extraVarObject);
			this.inputFieldList.Add(this.directionObject);
			this.inputFieldList.Add(this.oneOfEachSceneObject);
			this.tileNameAgent = this.agentInterface.transform.Find("TileNameAgent").GetComponent<InputField>();
			this.spawnChanceAgent = this.agentInterface.transform.Find("SpawnChanceAgent").GetComponent<InputField>();
			this.spawnChance2Agent = this.agentInterface.transform.Find("SpawnChance2Agent").GetComponent<InputField>();
			this.spawnChance3Agent = this.agentInterface.transform.Find("SpawnChance3Agent").GetComponent<InputField>();
			this.importantAgent = this.agentInterface.transform.Find("ImportantAgent").GetComponent<InputField>();
			this.ownerIDAgent = this.agentInterface.transform.Find("OwnerIDAgent").GetComponent<InputField>();
			this.extraVarAgent = this.agentInterface.transform.Find("ExtraVarAgent").GetComponent<InputField>();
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
			this.tileNameChunk = this.chunkInterface.transform.Find("TileNameChunk").GetComponent<InputField>();
			this.rotationChunk = this.chunkInterface.transform.Find("RotationChunk").GetComponent<InputField>();
			this.directionXChunk = this.chunkInterface.transform.Find("DirectionXChunk").GetComponent<InputField>();
			this.directionYChunk = this.chunkInterface.transform.Find("DirectionYChunk").GetComponent<InputField>();
			this.chunkShapeText = this.chunkInterface.transform.Find("ChunkShapeText").GetComponent<Text>();
			this.inputFieldList.Add(this.tileNameChunk);
			this.inputFieldList.Add(this.rotationChunk);
			this.inputFieldList.Add(this.directionXChunk);
			this.inputFieldList.Add(this.directionYChunk);
			this.chunkLoadBasic = GameObject.Find("ChunkLoadBasic").GetComponent<ChunkLoadBasic>();
			this.loadScrollbarPos = 1f;
			this.loadPrefabScrollbarPos = 1f;
			this.gc.usingMyDocuments = false;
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
		this.chunkTiles.Clear();
		this.CreateTileLayer("Walls");
		this.CreateTileLayer("Floors");
		this.CreateTileLayer("Floors2");
		this.CreateTileLayer("Floors3");
		this.CreateTileLayer("Objects");
		this.CreateTileLayer("Agents");
		this.CreateTileLayer("Lights");
		this.CreateTileLayer("PatrolPoints");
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
		this.UpdateInterface(true);
	}

	public void OnPointerEnter(PointerEventData data)
	{
		this.overInterface = true;
	}

	public void OnPointerExit(PointerEventData data)
	{
		this.overInterface = false;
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
		if (tileLayerName == "Objects" || tileLayerName == "Agents")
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
			levelEditorTile.multipleInChunk = 0;
			levelEditorTile.prison = 0;
			levelEditorTile.floorLayer = 0;
			levelEditorTile.protectsProperty = 0;
			levelEditorTile.patrolNum = 0;
			levelEditorTile.pointNum = 0;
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
					Debug.LogError("ERR: " + levelEditorTile.tileType);
				}
			}
		}
		int spriteIdByName = this.interfaceSprites.GetSpriteIdByName("SelectionBoxBlackSmall");
		int spriteIdByName2 = this.floorSprites.GetSpriteIdByName("FloorTile-Large/0");
		int spriteIdByName3 = this.floorSprites.GetSpriteIdByName("GreyTile/0");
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
				this.tilemapWall.ClearTile(i, j, 0);
				this.tilemapPatrolPoint.ClearTile(i, j, 0);
				this.tilemapLight.ClearTile(i, j, 0);
				this.tilemapObject.ClearTile(i, j, 0);
				this.tilemapAgent.ClearTile(i, j, 0);
				this.tilemapSelectionBox.ClearTile(i, j, 0);
			}
		}
		this.chunkDataLevelList.Clear();
		this.tilemapBackground.Build();
		this.tilemapFloor.Build();
		this.tilemapFloor2.Build();
		this.tilemapFloor3.Build();
		this.tilemapWall.Build();
		this.tilemapPatrolPoint.Build();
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
		if (this.levelMode)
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
		this.modeText.text = "Select";
	}

	public void EnterDrawMode()
	{
		this.ClearSelections(false);
		this.mode = "Draw";
		this.modeText.text = "Draw";
	}

	public void ClearSelections(bool setDefaults)
	{
		while (this.selectedTiles.Count > 0)
		{
			this.DeselectTile(this.selectedTiles[0], false);
		}
		this.UpdateInterface(setDefaults);
	}

	public void DeactivateInterfaces()
	{
		this.wallInterface.SetActive(false);
		this.floorInterface.SetActive(false);
		this.objectInterface.SetActive(false);
		this.agentInterface.SetActive(false);
		this.lightInterface.SetActive(false);
		this.patrolPointInterface.SetActive(false);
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
		this.chunksButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.chunkSelectionBox.SetActive(false);
	}

	public void PressedWallsButton()
	{
		this.currentInterface = "Walls";
		this.interfaceTypeText.text = "Walls";
		this.currentLayer = "Walls";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.wallInterface.SetActive(true);
		this.wallsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloorsButton()
	{
		this.currentInterface = "Floors";
		this.interfaceTypeText.text = "Floors";
		this.currentLayer = "Floors";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.floorsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloors2Button()
	{
		this.currentInterface = "Floors";
		this.interfaceTypeText.text = "Floors";
		this.currentLayer = "Floors2";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.floors2Button.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloors3Button()
	{
		this.currentInterface = "Floors";
		this.interfaceTypeText.text = "Floors";
		this.currentLayer = "Floors3";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.floors3Button.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedObjectsButton()
	{
		this.currentInterface = "Objects";
		this.interfaceTypeText.text = "Objects";
		this.currentLayer = "Objects";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.objectInterface.SetActive(true);
		this.objectsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedAgentsButton()
	{
		this.currentInterface = "Agents";
		this.interfaceTypeText.text = "Agents";
		this.currentLayer = "Agents";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.agentInterface.SetActive(true);
		this.agentsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedLightsButton()
	{
		this.currentInterface = "Lights";
		this.interfaceTypeText.text = "Lights";
		this.currentLayer = "Lights";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.lightInterface.SetActive(true);
		this.lightsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedPatrolPointsButton()
	{
		this.currentInterface = "PatrolPoints";
		this.interfaceTypeText.text = "PatrolPoints";
		this.currentLayer = "PatrolPoints";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.patrolPointInterface.SetActive(true);
		this.patrolPointsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedChunksButton()
	{
		if (this.levelMode || this.campaignMode)
		{
			this.levelMode = false;
			this.campaignMode = false;
			this.CreateTiles();
			this.chunkEditingButtons.SetActive(true);
			this.levelEditingButtons.SetActive(false);
			this.campaignEditingButtons.SetActive(false);
			this.loadMenu.gameObject.SetActive(false);
			this.chunkNameField.text = string.Empty;
		}
	}

	public void PressedLevelsButton()
	{
		if (!this.levelMode)
		{
			this.chunkShape = 0;
			this.levelMode = true;
			this.campaignMode = false;
			this.CreateTiles();
			this.chunkEditingButtons.SetActive(false);
			this.levelEditingButtons.SetActive(true);
			this.campaignEditingButtons.SetActive(false);
			this.loadMenu.gameObject.SetActive(false);
			this.chunkNameField.text = string.Empty;
			this.currentInterface = "Level";
			this.interfaceTypeText.text = "Level";
			this.currentLayer = "Level";
			this.curLevelFeatures.Clear();
			this.curLevelMutators.Clear();
			this.curLevelDisaster = string.Empty;
			this.curLevelMusic = string.Empty;
			this.curLevelTheme = 0;
			this.loadedChunkData = null;
			this.DeactivateInterfaces();
			this.ClearSelections(true);
			this.chunkInterface.SetActive(true);
			this.chunksButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
		}
	}

	public void PressedCampaignsButton()
	{
		if (!this.campaignMode)
		{
			this.campaignMode = true;
			this.levelMode = false;
			this.chunkEditingButtons.SetActive(false);
			this.levelEditingButtons.SetActive(false);
			this.campaignEditingButtons.SetActive(true);
			this.loadMenu.gameObject.SetActive(false);
			this.chunkNameField.text = string.Empty;
			this.curLevelNameList.Clear();
			for (int i = 0; i < 100; i++)
			{
				this.curLevelNameList.Add("None");
			}
			this.curLevelList.Clear();
			this.DeactivateInterfaces();
			this.ClearSelections(true);
		}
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
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num19 = 0;
		int num20 = 0;
		int num21 = 0;
		string text5 = string.Empty;
		string text6 = string.Empty;
		string text7 = string.Empty;
		string text8 = string.Empty;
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
		this.tilemapSelectionBox.Build();
		if (this.selectedTiles.Count == 0)
		{
			if (!setDefaults)
			{
				return;
			}
			string text32 = this.currentInterface;
			switch (text32)
			{
			case "Walls":
				text5 = string.Empty;
				text6 = "100";
				text9 = "0";
				text11 = "0";
				text13 = "0";
				break;
			case "Floors":
				text5 = string.Empty;
				text6 = "100";
				text9 = "0";
				text11 = "0";
				text13 = "0";
				text14 = "0";
				text15 = "0";
				break;
			case "Objects":
				text5 = string.Empty;
				text6 = "100";
				text12 = "0";
				text9 = "0";
				text11 = "0";
				text19 = string.Empty;
				text20 = string.Empty;
				break;
			case "Agents":
				text5 = string.Empty;
				text6 = "100";
				text7 = "0";
				text8 = "0";
				text12 = "0";
				text10 = "0";
				text11 = "0";
				text21 = string.Empty;
				text16 = "0";
				text17 = "0";
				text20 = string.Empty;
				text27 = string.Empty;
				text28 = string.Empty;
				break;
			case "Lights":
				text5 = string.Empty;
				text6 = "100";
				text22 = "0";
				text23 = "0";
				text24 = "0";
				text25 = "0";
				text26 = "0";
				break;
			case "PatrolPoints":
				text5 = "PatrolPoint";
				text6 = "100";
				text17 = "0";
				text18 = "0";
				break;
			case "Level":
				text5 = string.Empty;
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
					num8 = levelEditorTile.multipleInChunk;
					num9 = levelEditorTile.prison;
					num10 = levelEditorTile.floorLayer;
					num11 = levelEditorTile.protectsProperty;
					num12 = levelEditorTile.patrolNum;
					num13 = levelEditorTile.pointNum;
					text2 = levelEditorTile.oneOfEachScene;
					text3 = levelEditorTile.direction;
					text4 = levelEditorTile.defaultGoal;
					num14 = levelEditorTile.lightSize;
					num15 = levelEditorTile.lightSizeMedX;
					num16 = levelEditorTile.lightSizeMedY;
					num17 = levelEditorTile.onlyFull;
					num18 = levelEditorTile.onlyMed;
					num19 = levelEditorTile.rotation;
					num20 = levelEditorTile.directionX;
					num21 = levelEditorTile.directionY;
					string text33 = this.currentInterface;
					switch (text33)
					{
					case "Walls":
						text5 = text;
						text6 = num.ToString();
						text9 = num5.ToString();
						text11 = num7.ToString();
						text13 = num8.ToString();
						break;
					case "Floors":
						text5 = text;
						text6 = num.ToString();
						text9 = num5.ToString();
						text11 = num7.ToString();
						text13 = num8.ToString();
						text14 = num9.ToString();
						text15 = num10.ToString();
						break;
					case "Objects":
						text5 = text;
						text6 = num.ToString();
						text12 = text12.ToString();
						text9 = num5.ToString();
						text11 = num7.ToString();
						text19 = text2;
						text20 = text3;
						break;
					case "Agents":
						text5 = text;
						text6 = num.ToString();
						text7 = num2.ToString();
						text8 = num3.ToString();
						text12 = text12.ToString();
						text10 = num6.ToString();
						text11 = num7.ToString();
						text21 = text4;
						text16 = num11.ToString();
						text17 = num12.ToString();
						text20 = text3;
						break;
					case "Lights":
						text5 = text;
						text6 = num.ToString();
						text22 = num14.ToString();
						text23 = num15.ToString();
						text24 = num16.ToString();
						text25 = num17.ToString();
						text26 = num18.ToString();
						break;
					case "PatrolPoints":
						text5 = text;
						text6 = num.ToString();
						text17 = num12.ToString();
						text18 = num13.ToString();
						break;
					case "Level":
						text5 = text;
						text29 = num19.ToString();
						text30 = num20.ToString();
						text31 = num21.ToString();
						break;
					}
				}
				else
				{
					if (levelEditorTile.tileName != text)
					{
						text5 = string.Empty;
					}
					if (levelEditorTile.spawnChance != num)
					{
						text6 = string.Empty;
					}
					if (levelEditorTile.spawnChance2 != num2)
					{
						text7 = string.Empty;
					}
					if (levelEditorTile.spawnChance3 != num3)
					{
						text8 = string.Empty;
					}
					if (levelEditorTile.important != num4)
					{
						text12 = string.Empty;
					}
					if (levelEditorTile.ownedByID != num5)
					{
						text9 = string.Empty;
					}
					if (levelEditorTile.ownerID != num6)
					{
						text10 = string.Empty;
					}
					if (levelEditorTile.extraVar != num7)
					{
						text11 = string.Empty;
					}
					if (levelEditorTile.multipleInChunk != num8)
					{
						text13 = string.Empty;
					}
					if (levelEditorTile.prison != num9)
					{
						text14 = string.Empty;
					}
					if (levelEditorTile.floorLayer != num10)
					{
						text15 = string.Empty;
					}
					if (levelEditorTile.protectsProperty != num11)
					{
						text16 = string.Empty;
					}
					if (levelEditorTile.patrolNum != num12)
					{
						text17 = string.Empty;
					}
					if (levelEditorTile.pointNum != num13)
					{
						text18 = string.Empty;
					}
					if (levelEditorTile.oneOfEachScene != text2)
					{
						text19 = string.Empty;
					}
					if (levelEditorTile.direction != text3)
					{
						text20 = string.Empty;
					}
					if (levelEditorTile.defaultGoal != text4)
					{
						text21 = string.Empty;
					}
					if (levelEditorTile.lightSize != num14)
					{
						text22 = string.Empty;
					}
					if (levelEditorTile.lightSizeMedX != num15)
					{
						text23 = string.Empty;
					}
					if (levelEditorTile.lightSizeMedY != num16)
					{
						text24 = string.Empty;
					}
					if (levelEditorTile.onlyFull != num17)
					{
						text25 = string.Empty;
					}
					if (levelEditorTile.onlyMed != num18)
					{
						text26 = string.Empty;
					}
					if (levelEditorTile.rotation != num19)
					{
						text29 = string.Empty;
					}
					if (levelEditorTile.directionX != num20)
					{
						text30 = string.Empty;
					}
					if (levelEditorTile.directionY != num21)
					{
						text31 = string.Empty;
					}
					if (levelEditorTile.scenarioChunk != empty)
					{
						text27 = string.Empty;
					}
					if (levelEditorTile.scenarioChoice != empty2)
					{
						text28 = string.Empty;
					}
				}
			}
		}
		string text34 = this.currentInterface;
		switch (text34)
		{
		case "Walls":
			this.tileNameWall.text = text5;
			this.spawnChanceWall.text = text6;
			this.ownedByIDWall.text = text9;
			this.extraVarWall.text = text11;
			this.multipleInChunkWall.text = text13;
			break;
		case "Floors":
			this.tileNameFloor.text = text5;
			this.spawnChanceFloor.text = text6;
			this.ownedByIDFloor.text = text9;
			this.extraVarFloor.text = text11;
			this.multipleInChunkFloor.text = text13;
			this.prisonFloor.text = text14;
			this.layerFloor.text = text15;
			break;
		case "Objects":
			this.tileNameObject.text = text5;
			this.spawnChanceObject.text = text6;
			this.importantObject.text = text12;
			this.ownedByIDObject.text = text9;
			this.extraVarObject.text = text11;
			this.oneOfEachSceneObject.text = text19;
			this.directionObject.text = text20;
			break;
		case "Agents":
			this.tileNameAgent.text = text5;
			this.spawnChanceAgent.text = text6;
			this.spawnChance2Agent.text = text7;
			this.spawnChance3Agent.text = text8;
			this.importantAgent.text = text12;
			this.ownerIDAgent.text = text10;
			this.extraVarAgent.text = text11;
			this.defaultGoalAgent.text = text21;
			this.protectsPropertyAgent.text = text16;
			this.patrolNumAgent.text = text17;
			this.directionAgent.text = text20;
			break;
		case "Lights":
			this.tileNameLight.text = text5;
			this.spawnChanceLight.text = text6;
			this.lightSizeLight.text = text22;
			this.lightSizeMedXLight.text = text23;
			this.lightSizeMedYLight.text = text24;
			this.onlyFullLight.text = text25;
			this.onlyMedLight.text = text26;
			break;
		case "PatrolPoints":
			this.tileNamePatrolPoint.text = text5;
			this.spawnChancePatrolPoint.text = text6;
			this.patrolNumPatrolPoint.text = text17;
			this.pointNumPatrolPoint.text = text18;
			break;
		case "Level":
			this.tileNameChunk.text = text5;
			this.rotationChunk.text = text6;
			this.directionXChunk.text = text17;
			this.directionYChunk.text = text18;
			break;
		}
	}

	public void SetChunkName()
	{
		this.chunkName = this.chunkNameField.text;
	}

	public void SetChunkDescription()
	{
		this.chunkDescription = this.chunkDescriptionField.text;
	}

	public void SetTileName()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = this.currentInterface;
		switch (text3)
		{
		case "Walls":
			text2 = this.tileNameWall.text;
			break;
		case "Floors":
			text2 = this.tileNameFloor.text;
			break;
		case "Objects":
			text2 = this.tileNameObject.text;
			break;
		case "Agents":
			text2 = this.tileNameAgent.text;
			break;
		case "Lights":
			text2 = this.tileNameLight.text;
			break;
		case "PatrolPoints":
			text2 = this.tileNamePatrolPoint.text;
			break;
		case "Level":
			text2 = this.tileNameChunk.text;
			break;
		}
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
		if (levelEditorTile != null)
		{
			levelEditorTile.tileMap.Build();
		}
	}

	public void SetSpawnChance()
	{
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
						if (!(text2 == "Agents"))
						{
							if (!(text2 == "Lights"))
							{
								if (text2 == "PatrolPoints")
								{
									text = this.spawnChancePatrolPoint.text;
								}
							}
							else
							{
								text = this.spawnChanceLight.text;
							}
						}
						else
						{
							text = this.spawnChanceAgent.text;
						}
					}
					else
					{
						text = this.spawnChanceObject.text;
					}
				}
				else
				{
					text = this.spawnChanceFloor.text;
				}
			}
			else
			{
				text = this.spawnChanceWall.text;
			}
		}
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.spawnChance = num;
			}
		}
	}

	public void SetSpawnChance2()
	{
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.spawnChance2 = num;
			}
		}
	}

	public void SetSpawnChance3()
	{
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.spawnChance3 = num;
			}
		}
	}

	public void SetOwnedByID()
	{
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (!(text2 == "Walls"))
			{
				if (!(text2 == "Floors"))
				{
					if (text2 == "Objects")
					{
						text = this.ownedByIDObject.text;
					}
				}
				else
				{
					text = this.ownedByIDFloor.text;
				}
			}
			else
			{
				text = this.ownedByIDWall.text;
			}
		}
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.ownedByID = num;
			}
		}
	}

	public void SetOwnerID()
	{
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.ownerID = num;
			}
		}
	}

	public void SetExtraVar()
	{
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.extraVar = num;
			}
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
				if (text3 == "Agents")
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
				levelEditorTile.direction = text;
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
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (!(text2 == "Walls"))
			{
				if (text2 == "Floors")
				{
					text = this.multipleInChunkFloor.text;
				}
			}
			else
			{
				text = this.multipleInChunkWall.text;
			}
		}
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.multipleInChunk = num;
			}
		}
	}

	public void SetPrison()
	{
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.prison = num;
			}
		}
	}

	public void SetFloorLayer()
	{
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.floorLayer = num;
			}
		}
	}

	public void SetPatrolNum()
	{
		string text = string.Empty;
		string text2 = this.currentInterface;
		if (text2 != null)
		{
			if (!(text2 == "PatrolPoints"))
			{
				if (text2 == "Agents")
				{
					text = this.patrolNumAgent.text;
				}
			}
			else
			{
				text = this.patrolNumPatrolPoint.text;
			}
		}
		if (text != string.Empty)
		{
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.patrolNum = num;
			}
		}
	}

	public void SetPointNum()
	{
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.pointNum = num;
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.lightSize = num;
			}
		}
	}

	public void SetLightSizeMedX()
	{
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
			int num = int.Parse(text);
			foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
			{
				levelEditorTile.lightSizeMedX = num;
			}
		}
	}

	public void SetLightSizeMedY()
	{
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
			int num = int.Parse(text);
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

	public bool CompareTiles(LevelEditorTile tile1, LevelEditorTile tile2)
	{
		return tile1.tileFilled == tile2.tileFilled && tile1.tileType == tile2.tileType && tile1.tileName == tile2.tileName && tile1.spawnChance == tile2.spawnChance && tile1.spawnChance2 == tile2.spawnChance2 && tile1.spawnChance3 == tile2.spawnChance3 && tile1.important == tile2.important && tile1.ownedByID == tile2.ownedByID && tile1.ownerID == tile2.ownerID && tile1.extraVar == tile2.extraVar && tile1.multipleInChunk == tile2.multipleInChunk && tile1.prison == tile2.prison && tile1.floorLayer == tile2.floorLayer && tile1.protectsProperty == tile2.protectsProperty && tile1.patrolNum == tile2.patrolNum && tile1.pointNum == tile2.pointNum && tile1.oneOfEachScene == tile2.oneOfEachScene && tile1.direction == tile2.direction && tile1.defaultGoal == tile2.defaultGoal && tile1.lightSize == tile2.lightSize && tile1.lightSizeMedX == tile2.lightSizeMedX && tile1.lightSizeMedY == tile2.lightSizeMedY && tile1.onlyFull == tile2.onlyFull && tile1.onlyMed == tile2.onlyMed && tile1.rotation == tile2.rotation && tile1.directionX == tile2.directionX && tile1.directionY == tile2.directionY && tile1.scenarioChunk == tile2.scenarioChunk && tile1.scenarioChoice == tile2.scenarioChoice;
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
					Debug.LogError("Couldn't load chunks data!");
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
					Debug.LogError("MODIFIED: " + chunkData.chunkName);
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
						Debug.LogError("MODIFIED2: " + chunkData.chunkName);
						break;
					}
				}
			}
			if (!flag)
			{
				this.chunkLoadBasic.chunkListBasic2.Add(chunkData);
				Debug.LogError("ADDED: " + chunkData.chunkName);
			}
		}
	}

	public void PressedSave()
	{
		if (this.campaignMode)
		{
			this.SaveCampaign(true);
		}
		else if (this.levelMode)
		{
			this.SaveLevel(true);
		}
		else
		{
			this.SaveChunkData(true);
		}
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
		foreach (string text in this.curLevelNameList)
		{
			if (text != string.Empty && text != "None")
			{
				list.Add(text);
			}
		}
		campaignData.levelNameList = list;
		campaignData.levelList = this.curLevelList;
		campaignData.mutatorList = this.curCampaignMutatorList;
		campaignData.character = this.curCampaignCharacter;
		campaignData.customCharacterData = this.curCustomCharacterData;
		if (saveToFile)
		{
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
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
			bool flag = false;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream;
			if (!File.Exists(text2 + "/Campaigns/" + campaignData.campaignName + ".dat"))
			{
				flag = true;
				fileStream = File.Create(text2 + "/Campaigns/" + campaignData.campaignName + ".dat");
			}
			else
			{
				fileStream = File.Create(text2 + "/Campaigns/Temp.dat");
			}
			binaryFormatter.Serialize(fileStream, campaignData);
			fileStream.Close();
			if (!flag)
			{
				File.Replace(text2 + "/Campaigns/Temp.dat", text2 + "/Campaigns/" + campaignData.campaignName + ".dat", text2 + "/Campaigns/Backup" + campaignData.campaignName + ".dat");
			}
		}
		else
		{
			this.gc.loadLevel.customCampaign = campaignData;
		}
	}

	public void SaveLevel(bool saveToFile)
	{
		Debug.LogError("CHUNKS:");
		for (int i = 0; i < this.chunkDataLevelList.Count; i++)
		{
			Debug.LogError(this.chunkDataLevelList[i].chunkName);
		}
		for (int j = 0; j < this.chunkTiles.Count; j++)
		{
			if (this.chunkTiles[j].tileFilled)
			{
				Debug.LogError(string.Concat(new object[]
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
		if (levelData.levelName == string.Empty)
		{
			levelData.levelName = "TestData";
		}
		List<LevelEditorTileChunk> list = new List<LevelEditorTileChunk>();
		foreach (LevelEditorTile levelEditorTile in this.chunkTiles)
		{
			list.Add(new LevelEditorTileChunk
			{
				tileName = levelEditorTile.tileName,
				chunkID = levelEditorTile.chunkID,
				rotation = levelEditorTile.rotation,
				directionX = levelEditorTile.directionX,
				directionY = levelEditorTile.directionY,
				chunkMainTile = levelEditorTile.chunkMainTile,
				chunkShape = levelEditorTile.chunkShape,
				posX = levelEditorTile.posX,
				posY = levelEditorTile.posY,
				tileFilled = levelEditorTile.tileFilled
			});
		}
		levelData.chunkTiles = list;
		levelData.chunkList = this.chunkDataLevelList;
		levelData.levelFeatures = this.curLevelFeatures;
		levelData.levelMutators = this.curLevelMutators;
		levelData.levelDisaster = this.curLevelDisaster;
		levelData.levelMusic = this.curLevelMusic;
		levelData.levelTheme = this.curLevelTheme;
		if (saveToFile)
		{
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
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
			bool flag = false;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream;
			if (!File.Exists(text + "/Levels/" + levelData.levelName + ".dat"))
			{
				flag = true;
				fileStream = File.Create(text + "/Levels/" + levelData.levelName + ".dat");
			}
			else
			{
				fileStream = File.Create(text + "/Levels/Temp.dat");
			}
			binaryFormatter.Serialize(fileStream, levelData);
			fileStream.Close();
			if (!flag)
			{
				File.Replace(text + "/Levels/Temp.dat", text + "/Levels/" + levelData.levelName + ".dat", text + "/Levels/Backup" + levelData.levelName + ".dat");
			}
		}
		else
		{
			this.gc.loadLevel.customLevel = levelData;
		}
	}

	public void SaveChunkData(bool saveToFile)
	{
		ChunkData chunkData = new ChunkData();
		chunkData.chunkName = this.chunkName;
		if (this.chunkName == string.Empty)
		{
			chunkData.chunkName = "TestData";
		}
		chunkData.shape = this.chunkShape;
		chunkData.description = this.chunkDescription;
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
			while (flag && num12 < 100)
			{
				bool flag2 = false;
				LevelEditorTile levelEditorTile2 = null;
				float num13 = 0f;
				foreach (LevelEditorTile levelEditorTile3 in list)
				{
					if (!flag2 && levelEditorTile3.groupNum == 0 && levelEditorTile3.tileName != string.Empty && levelEditorTile3.tileFilled)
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
			if (levelEditorTile7.tileType != "Walls" && levelEditorTile7.tileType != "Floors" && levelEditorTile7.tileName != string.Empty && levelEditorTile7.tileFilled)
			{
				SpawnerBasic spawnerBasic2 = new SpawnerBasic();
				spawnerBasic2 = this.FillSpawner(spawnerBasic2, levelEditorTile7);
				spawnerBasic2.myPosX = (spawnerBasic2.simplePosX + (float)num6 + (float)(num8 * 2)) * 64f / 2f - (float)num4;
				spawnerBasic2.myPosY = (spawnerBasic2.simplePosY + (float)num7 + (float)(num9 * 2)) * 64f / 2f - (float)num5;
				chunkData.spawnerList.Add(spawnerBasic2);
			}
		}
		if (!saveToFile)
		{
			bool flag4 = false;
			for (int m = 0; m < this.chunkLoadBasic.chunkListBasic2.Count; m++)
			{
				if (this.chunkLoadBasic.chunkListBasic2[m].chunkName == chunkData.chunkName)
				{
					this.chunkLoadBasic.chunkListBasic2[m] = chunkData;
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
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			Debug.LogError(string.Concat(new object[]
			{
				"HERE1 ",
				text,
				"/Chunks/ - ",
				this.gc.serverPlayer,
				" - ",
				chunkData.spawnerList.Count
			}));
			if (!Directory.Exists(text + "/Chunks/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
			}
			if (!Directory.Exists(text + "/Chunks/"))
			{
				Debug.LogError("Could not create directory");
				return;
			}
			bool flag5 = false;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream;
			if (!File.Exists(text + "/Chunks/" + chunkData.chunkName + ".dat"))
			{
				flag5 = true;
				fileStream = File.Create(text + "/Chunks/" + chunkData.chunkName + ".dat");
			}
			else
			{
				fileStream = File.Create(text + "/Chunks/Temp.dat");
			}
			binaryFormatter.Serialize(fileStream, chunkData);
			fileStream.Close();
			if (!flag5)
			{
				File.Replace(text + "/Chunks/Temp.dat", text + "/Chunks/" + chunkData.chunkName + ".dat", text + "/Chunks/Backup" + chunkData.chunkName + ".dat");
			}
		}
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
		mySpawner.multipleInChunk = myTile.multipleInChunk;
		mySpawner.prison = myTile.prison;
		mySpawner.floorLayer = myTile.floorLayer;
		mySpawner.protectsProperty = myTile.protectsProperty;
		mySpawner.patrolNum = myTile.patrolNum;
		mySpawner.pointNum = myTile.pointNum;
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
		if (tileType != null)
		{
			if (!(tileType == "Walls"))
			{
				if (!(tileType == "Floors"))
				{
					if (!(tileType == "Objects"))
					{
						if (!(tileType == "Agents"))
						{
							if (!(tileType == "Lights"))
							{
								if (tileType == "PatrolPoints")
								{
									mySpawner.spawnerType = "PatrolPoint";
								}
							}
							else
							{
								mySpawner.spawnerType = "Light";
							}
						}
						else
						{
							mySpawner.spawnerType = "Agent";
						}
					}
					else
					{
						mySpawner.spawnerType = "Object";
					}
				}
				else
				{
					mySpawner.spawnerType = "Floor";
				}
			}
			else
			{
				mySpawner.spawnerType = "Wall";
			}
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
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].chunkName == myChunkName)
			{
				this.LoadChunkData(list[i], 0, 0, true);
				break;
			}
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
		else
		{
			this.scrollingMenuType = "LoadFile";
			this.CreateLoadList();
		}
	}

	public void PressedLoadPrefab()
	{
		this.loadingPrefab = true;
		if (!this.levelMode && !this.campaignMode)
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
		this.OpenLoadLeveListCampaign();
	}

	public void PressedLoadCampaigns()
	{
		this.scrollingMenuType = "LoadCampaigns";
		this.OpenLoadCampaign();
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

	public void PressedLoadCharactersTesting()
	{
		this.scrollingMenuType = "LoadCharactersTesting";
		this.CreateCharacterList();
	}

	public void PressedCancelLoad()
	{
		this.loadMenu.gameObject.SetActive(false);
	}

	public void PressedExtraLoad()
	{
		string text = this.scrollingMenuType;
		if (text != null)
		{
			if (text == "LoadLevelFeatures")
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
			}
		}
	}

	public void PressedScrollingMenuButton(ButtonHelper myButtonHelper)
	{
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
			this.tileNameObject.text = myButtonHelper.myText.text;
			this.loadMenu.gameObject.SetActive(false);
			break;
		case "LoadAgent":
			this.tileNameAgent.text = myButtonHelper.myText.text;
			this.loadMenu.gameObject.SetActive(false);
			break;
		case "LoadWall":
			this.tileNameWall.text = myButtonHelper.myText.text;
			this.loadMenu.gameObject.SetActive(false);
			break;
		case "LoadFloor":
			this.tileNameFloor.text = myButtonHelper.myText.text;
			this.loadMenu.gameObject.SetActive(false);
			break;
		case "LoadLight":
			this.tileNameLight.text = myButtonHelper.myText.text;
			this.loadMenu.gameObject.SetActive(false);
			break;
		case "LoadChunksPrefab":
		{
			this.tileNameChunk.text = myButtonHelper.myText.text;
			List<ChunkData> list = new List<ChunkData>();
			foreach (ChunkData chunkData in this.chunkLoadBasic.chunkListBasic)
			{
				list.Add(chunkData);
			}
			foreach (ChunkData chunkData2 in this.chunkLoadBasic.chunkListBasic2)
			{
				list.Add(chunkData2);
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].chunkName == myButtonHelper.myText.text)
				{
					this.chunkShapelevelMode = list[i].shape;
					this.chunkShapeText.text = "Shape: " + list[i].shape.ToString();
					this.loadedChunkData = list[i];
					break;
				}
			}
			this.loadMenu.gameObject.SetActive(false);
			break;
		}
		case "LoadChunksFile":
		{
			this.tileNameChunk.text = myButtonHelper.myText.text;
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (File.Exists(text2 + "/Chunks/" + myButtonHelper.myText.text + ".dat"))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(text2 + "/Chunks/" + myButtonHelper.myText.text + ".dat", FileMode.Open);
				ChunkData chunkData3 = (ChunkData)binaryFormatter.Deserialize(fileStream);
				this.chunkShapelevelMode = chunkData3.shape;
				this.chunkShapeText.text = "Shape: " + chunkData3.shape.ToString();
				this.loadedChunkData = chunkData3;
				fileStream.Close();
			}
			this.loadMenu.gameObject.SetActive(false);
			break;
		}
		case "LoadLevels":
			this.PressedLoadLevelButton(myButtonHelper);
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
				foreach (string text3 in this.curLevelNameList)
				{
					if (text3 == this.curLevelNameList[this.curStackNum])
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
			if (myButtonHelper.scrollingButtonType != "None")
			{
				this.LoadLevelData(myButtonHelper.scrollingButtonType, true);
			}
			this.curLevelNameList[this.curStackNum] = myButtonHelper.scrollingButtonType;
			this.scrollingMenuType = "LoadCampaignStack";
			this.CreateCampaignStack();
			break;
		case "LoadCampaigns":
			this.PressedLoadCampaignButton(myButtonHelper);
			break;
		case "LoadLevelFeatures":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState = default(SpriteState);
				spriteState.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState;
				this.curLevelFeatures.Add(myButtonHelper.myText.text);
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
				this.curLevelFeatures.Remove(myButtonHelper.myText.text);
				ButtonData buttonData2 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData2.scrollingHighlighted = false;
			}
			break;
		case "LoadLevelThemes":
		{
			string text4 = myButtonHelper.myText.text;
			if (text4 != null)
			{
				if (!(text4 == "Slums"))
				{
					if (!(text4 == "Industrial"))
					{
						if (!(text4 == "Park"))
						{
							if (!(text4 == "Downtown"))
							{
								if (!(text4 == "Uptown"))
								{
									if (text4 == "MayorVillage")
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
			this.loadMenu.gameObject.SetActive(false);
			break;
		}
		case "LoadDisasters":
			this.curLevelDisaster = myButtonHelper.myText.text;
			this.loadMenu.gameObject.SetActive(false);
			break;
		case "LoadMusic":
			this.curLevelMusic = myButtonHelper.myText.text;
			this.loadMenu.gameObject.SetActive(false);
			break;
		case "LoadMutatorsLevel":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState3 = default(SpriteState);
				spriteState3.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState3;
				this.curLevelMutators.Add(myButtonHelper.myText.text);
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
				this.curLevelMutators.Remove(myButtonHelper.myText.text);
				ButtonData buttonData4 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData4.scrollingHighlighted = false;
			}
			break;
		case "LoadMutatorsCampaign":
			if (!myButtonHelper.scrollingHighlighted)
			{
				myButtonHelper.scrollingHighlighted = true;
				SpriteState spriteState5 = default(SpriteState);
				spriteState5.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
				myButtonHelper.button.spriteState = spriteState5;
				this.curCampaignMutatorList.Add(myButtonHelper.myText.text);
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
				this.curCampaignMutatorList.Remove(myButtonHelper.myText.text);
				ButtonData buttonData6 = this.buttonsDataLoad[myButtonHelper.scrollingButtonNum];
				buttonData6.scrollingHighlighted = false;
			}
			break;
		case "LoadCharactersCampaign":
		{
			this.curCampaignCharacter = myButtonHelper.myText.text;
			this.curCustomCharacterData = null;
			for (int j = 0; j < this.customCharacterList.Count; j++)
			{
				if (this.customCharacterList[j].characterName == this.curCampaignCharacter)
				{
					this.curCustomCharacterData = this.customCharacterList[j];
				}
			}
			this.loadMenu.gameObject.SetActive(false);
			break;
		}
		case "LoadCharactersTesting":
		{
			this.testingCharacter = myButtonHelper.myText.text;
			this.testingCustomCharacterData = null;
			for (int k = 0; k < this.customCharacterList.Count; k++)
			{
				if (this.customCharacterList[k].characterName == this.testingCharacter)
				{
					this.testingCustomCharacterData = this.customCharacterList[k];
				}
			}
			this.loadMenu.gameObject.SetActive(false);
			break;
		}
		}
		this.scrollerControllerLoad.myScroller.RefreshActiveCellViews();
	}

	public void ShowDetails(ButtonHelper myButtonHelper)
	{
		string text = this.scrollingMenuType;
		switch (text)
		{
		case "LoadFile":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			break;
		case "LoadPrefab":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			break;
		case "LoadObject":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Object");
			if (this.detailsTextTitleLoad.text.Contains("E_"))
			{
				this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
				this.detailsTextImageLoad.enabled = false;
				this.detailsTextDescriptionLoad.text = "Contains: \n";
				try
				{
					foreach (RandomElement randomElement in this.gc.rnd.randomListTableStatic[this.detailsTextTitleLoad.text].elementList)
					{
						Text text2 = this.detailsTextDescriptionLoad;
						text2.text = text2.text + randomElement.rName + "\n";
					}
				}
				catch
				{
					this.detailsTextDescriptionLoad.text = string.Empty;
				}
			}
			else
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
				try
				{
					this.detailsTextImageLoad.enabled = true;
					this.detailsTextImageLoad.sprite = this.gc.gameResources.objectDic[myButtonHelper.myText.text];
				}
				catch
				{
					this.detailsTextImageLoad.enabled = false;
				}
			}
			break;
		case "LoadAgent":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Agent");
			if (this.detailsTextTitleLoad.text.Contains("E_"))
			{
				this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
				this.detailsTextImageLoad.enabled = false;
				this.detailsTextDescriptionLoad.text = "Contains: \n";
				try
				{
					foreach (RandomElement randomElement2 in this.gc.rnd.randomListTableStatic[this.detailsTextTitleLoad.text].elementList)
					{
						Text text3 = this.detailsTextDescriptionLoad;
						text3.text = text3.text + randomElement2.rName + "\n";
					}
				}
				catch
				{
					this.detailsTextDescriptionLoad.text = string.Empty;
				}
			}
			else
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
				try
				{
					this.detailsTextImageLoad.enabled = true;
					this.detailsTextImageLoad.sprite = this.gc.gameResources.bodyDic[myButtonHelper.myText.text + "S"];
				}
				catch
				{
					this.detailsTextImageLoad.enabled = false;
				}
			}
			break;
		case "LoadWall":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = "Contains: \n";
			try
			{
				foreach (RandomElement randomElement3 in this.gc.rnd.randomListTableStatic[this.detailsTextTitleLoad.text].elementList)
				{
					Text text4 = this.detailsTextDescriptionLoad;
					text4.text = text4.text + randomElement3.rName + "\n";
				}
			}
			catch
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadFloor":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = "Contains: \n";
			try
			{
				foreach (RandomElement randomElement4 in this.gc.rnd.randomListTableStatic[this.detailsTextTitleLoad.text].elementList)
				{
					Text text5 = this.detailsTextDescriptionLoad;
					text5.text = text5.text + randomElement4.rName + "\n";
				}
			}
			catch
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadLight":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = "Contains: \n";
			try
			{
				foreach (RandomElement randomElement5 in this.gc.rnd.randomListTableStatic[this.detailsTextTitleLoad.text].elementList)
				{
					Text text6 = this.detailsTextDescriptionLoad;
					text6.text = text6.text + randomElement5.rName + "\n";
				}
			}
			catch
			{
				this.detailsTextDescriptionLoad.text = string.Empty;
			}
			break;
		case "LoadLevels":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			break;
		case "LoadLevelListCampaign":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextImageLoad.enabled = false;
			break;
		case "LoadCampaigns":
			this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			this.detailsTextDescriptionLoad.text = myButtonHelper.campaignData.campaignDescription;
			this.detailsTextImageLoad.enabled = false;
			break;
		case "LoadLevelFeatures":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Agent");
			if (this.detailsTextTitleLoad.text.Contains("E_"))
			{
				this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Object");
			}
			if (this.detailsTextTitleLoad.text.Contains("E_"))
			{
				this.detailsTextTitleLoad.text = myButtonHelper.myText.text;
			}
			break;
		case "LoadLevelThemes":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Interface");
			break;
		case "LoadDisasters":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Interface");
			break;
		case "LoadMusic":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Interface");
			break;
		case "LoadMutatorsLevel":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Unlock");
			break;
		case "LoadMutatorsCampaign":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Unlock");
			break;
		case "LoadCharactersCampaign":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Description");
			break;
		case "LoadCharactersTesting":
			this.detailsTextTitleLoad.text = this.gc.nameDB.GetName(myButtonHelper.myText.text, "Description");
			break;
		}
	}

	public void PressedChunkButton(ButtonHelper myButtonHelper)
	{
		this.ClearSelections(false);
		this.chunkShape = myButtonHelper.chunkData.shape;
		this.CreateTiles();
		if (this.loadingPrefab)
		{
			this.LoadFromPrefab(myButtonHelper.chunkData.chunkName);
			this.loadPrefabScrollbarPos = this.scrollBarLoad.value;
		}
		else
		{
			this.LoadData(myButtonHelper.chunkData.chunkName);
			this.loadScrollbarPos = this.scrollBarLoad.value;
		}
		this.loadMenu.gameObject.SetActive(false);
	}

	public void PressedLoadLevelButton(ButtonHelper myButtonHelper)
	{
		this.CreateTiles();
		this.LoadLevelData(myButtonHelper.levelData.levelName, false);
		this.loadPrefabScrollbarPos = this.scrollBarLoad.value;
		this.loadMenu.gameObject.SetActive(false);
	}

	public void PressedLoadCampaignButton(ButtonHelper myButtonHelper)
	{
		this.LoadCampaignData(myButtonHelper.campaignData.campaignName);
		this.loadPrefabScrollbarPos = this.scrollBarLoad.value;
		this.loadMenu.gameObject.SetActive(false);
	}

	public void CreateLoadList()
	{
		this.loadMenu.gameObject.SetActive(true);
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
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
					Debug.LogError("Couldn't load chunks data!");
				}
			}
			num++;
		}
		this.OpenLoadExtra(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateLoadListPrefab()
	{
		this.loadMenu.gameObject.SetActive(true);
		List<ChunkData> list = new List<ChunkData>();
		foreach (ChunkData chunkData in this.chunkLoadBasic.chunkListBasic)
		{
			list.Add(chunkData);
		}
		foreach (ChunkData chunkData2 in this.chunkLoadBasic.chunkListBasic2)
		{
			list.Add(chunkData2);
		}
		this.numButtonsLoad = (float)list.Count;
		this.OpenLoadExtra(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	private IEnumerator SetScrollBarPlacement()
	{
		yield return null;
		if (this.loadingPrefab)
		{
			this.scrollBarLoad.value = this.loadPrefabScrollbarPos;
		}
		else
		{
			this.scrollBarLoad.value = this.loadScrollbarPos;
		}
		yield break;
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
		for (int i = 0; i < dataList.Count; i++)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			this.buttonsDataLoad.Add(buttonData2);
			num2 -= 46f;
			string empty = string.Empty;
			empty = dataList[i].chunkName;
			buttonData2.scrollingButtonType = empty;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.chunkData = dataList[i];
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void OpenLoadCampaign()
	{
		this.loadMenu.gameObject.SetActive(true);
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Campaigns/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Campaigns/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Campaigns/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<CampaignData> list = new List<CampaignData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = files[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(text + "/Campaigns/" + text2))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text + "/Campaigns/" + text2, FileMode.Open);
					list.Add((CampaignData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load campaign data!");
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
			this.buttonsDataLoad.Add(buttonData2);
			num3 -= 46f;
			string text3 = string.Empty;
			text3 = list[i].campaignName;
			buttonData2.scrollingButtonType = text3;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.campaignData = list[i];
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void OpenLoadLevel()
	{
		this.loadMenu.gameObject.SetActive(true);
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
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
					Debug.LogError("Couldn't load level data!");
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
			this.buttonsDataLoad.Add(buttonData3);
			num3 -= 46f;
			string text4 = string.Empty;
			text4 = list[i].levelName;
			buttonData3.scrollingButtonType = text4;
			buttonData3.buttonText = buttonData3.scrollingButtonType;
			buttonData3.scrollingHighlighted = false;
			buttonData3.scrollingHighlighted2 = false;
			buttonData3.scrollingHighlighted3 = false;
			buttonData3.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData3.interactable = true;
			buttonData3.levelData = list[i];
			if (this.scrollingMenuType == "LoadLevelListCampaign" && this.curLevelNameList[this.curStackNum] == buttonData3.buttonText)
			{
				buttonData3.scrollingHighlighted = true;
				buttonData3.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
			}
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void OpenLoadLeveListCampaign()
	{
		this.loadMenu.gameObject.SetActive(true);
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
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
		Debug.LogError("BUTTONS: " + this.numButtonsLoad);
		List<LevelData> list = new List<LevelData>();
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
			this.buttonsDataLoad.Add(buttonData2);
			num2 -= 46f;
			string text2 = string.Empty;
			text2 = list[i].levelName;
			buttonData2.scrollingButtonType = text2;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.levelData = list[i];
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
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (File.Exists(text + "/Chunks/" + myFileName + ".dat"))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(text + "/Chunks/" + myFileName + ".dat", FileMode.Open);
			ChunkData chunkData = (ChunkData)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
			this.LoadChunkData(chunkData, 0, 0, true);
		}
	}

	public void LoadLevelData(string myFileName, bool lightLoad)
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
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
				this.chunkTiles.Clear();
				foreach (LevelEditorTileChunk levelEditorTileChunk in levelData.chunkTiles)
				{
					LevelEditorTile levelEditorTile = new LevelEditorTile();
					levelEditorTile.tileName = levelEditorTileChunk.tileName;
					levelEditorTile.chunkID = levelEditorTileChunk.chunkID;
					levelEditorTile.rotation = levelEditorTileChunk.rotation;
					levelEditorTile.directionX = levelEditorTileChunk.directionX;
					levelEditorTile.directionY = levelEditorTileChunk.directionY;
					levelEditorTile.chunkMainTile = levelEditorTileChunk.chunkMainTile;
					levelEditorTile.chunkShape = levelEditorTileChunk.chunkShape;
					levelEditorTile.posX = levelEditorTileChunk.posX;
					levelEditorTile.posY = levelEditorTileChunk.posY;
					levelEditorTile.tileFilled = levelEditorTileChunk.tileFilled;
					this.chunkTiles.Add(levelEditorTile);
				}
				this.chunkDataLevelList = levelData.chunkList;
				this.curLevelFeatures = levelData.levelFeatures;
				this.curLevelMutators = levelData.levelMutators;
				this.curLevelDisaster = levelData.levelDisaster;
				this.curLevelMusic = levelData.levelMusic;
				this.curLevelTheme = levelData.levelTheme;
				foreach (LevelEditorTile levelEditorTile2 in this.chunkTiles)
				{
					foreach (ChunkData chunkData in this.chunkDataLevelList)
					{
						if (chunkData.chunkName == levelEditorTile2.tileName && levelEditorTile2.chunkMainTile)
						{
							Debug.LogError(string.Concat(new object[] { "LOADDD: ", chunkData.chunkName, " - ", levelEditorTile2.posX, " - ", levelEditorTile2.posY }));
							this.LoadChunkData(chunkData, (int)levelEditorTile2.posX, (int)levelEditorTile2.posY, false);
						}
					}
				}
				this.BuildAllTiles();
			}
		}
	}

	public void LoadCampaignData(string myFileName)
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (File.Exists(text + "/Campaigns/" + myFileName + ".dat"))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(text + "/Campaigns/" + myFileName + ".dat", FileMode.Open);
			CampaignData campaignData = (CampaignData)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
			this.chunkNameField.text = campaignData.campaignName;
			this.curLevelNameList = campaignData.levelNameList;
			while (this.curLevelNameList.Count < 100)
			{
				this.curLevelNameList.Add("None");
			}
			this.curLevelList = campaignData.levelList;
			this.curCampaignMutatorList = campaignData.mutatorList;
			this.curCampaignCharacter = campaignData.character;
			this.curCustomCharacterData = campaignData.customCharacterData;
		}
	}

	public void ClearTileRanges(int xPos, int yPos, int myShape, int myRotation)
	{
		this.ClearTileRange(this.wallTiles, false, xPos, yPos, myShape, myRotation);
		this.ClearTileRange(this.floorTiles, false, xPos, yPos, myShape, myRotation);
		this.ClearTileRange(this.floorTiles2, false, xPos, yPos, myShape, myRotation);
		this.ClearTileRange(this.floorTiles3, false, xPos, yPos, myShape, myRotation);
		this.ClearTileRange(this.objectTiles, true, xPos, yPos, myShape, myRotation);
		this.ClearTileRange(this.agentTiles, true, xPos, yPos, myShape, myRotation);
		this.ClearTileRange(this.lightTiles, true, xPos, yPos, myShape, myRotation);
		this.ClearTileRange(this.patrolPointTiles, true, xPos, yPos, myShape, myRotation);
	}

	public void ClearTileRange(List<LevelEditorTile> tileList, bool inBetweenTiles, int xPos, int yPos, int myShape, int myRotation)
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
		for (int i = 0; i < tileList.Count; i++)
		{
			LevelEditorTile levelEditorTile = tileList[i];
			if (levelEditorTile.posX >= (float)num && levelEditorTile.posX <= (float)num2 && levelEditorTile.posY >= (float)num3 && levelEditorTile.posY <= (float)num4 && levelEditorTile.tileType != "Level")
			{
				levelEditorTile.tileFilled = false;
				levelEditorTile.tileName = string.Empty;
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

	public void BuildAllTiles()
	{
		this.tilemapFloor.Build();
		this.tilemapFloor2.Build();
		this.tilemapFloor3.Build();
		this.tilemapWall.Build();
		this.tilemapPatrolPoint.Build();
		this.tilemapLight.Build();
		this.tilemapObject.Build();
		this.tilemapAgent.Build();
		this.tilemapSelectionBox.Build();
		this.UpdateInterface(false);
	}

	public void LoadChunkData(ChunkData data, int xPos, int yPos, bool doBuildAll)
	{
		this.chunkName = data.chunkName;
		this.chunkShape = data.shape;
		this.chunkDescription = data.description;
		if (!this.levelMode && !this.campaignMode)
		{
			this.chunkNameField.text = this.chunkName;
			this.chunkDescriptionField.text = this.chunkDescription;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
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
		List<int> list = new List<int>();
		foreach (SpawnerBasic spawnerBasic in data.spawnerList)
		{
			if (spawnerBasic.spawnerType == "Floor" && spawnerBasic.floorLayer == 0 && (spawnerBasic.spawnerName == "Disposal" || spawnerBasic.spawnerName == "ConveyorBelt" || spawnerBasic.spawnerName == "Hole" || spawnerBasic.spawnerName == "Water" || spawnerBasic.spawnerName == "Pool"))
			{
				spawnerBasic.floorLayer = 1;
			}
		}
		foreach (SpawnerBasic spawnerBasic2 in data.spawnerList)
		{
			if (spawnerBasic2.spawnerType == "Floor" && spawnerBasic2.floorLayer != 0 && !list.Contains(spawnerBasic2.floorLayer))
			{
				list.Add(spawnerBasic2.floorLayer);
			}
		}
		this.ClearTileRanges(xPos, yPos, data.shape, num);
		foreach (SpawnerBasic spawnerBasic3 in data.spawnerList)
		{
			List<LevelEditorTile> list2 = new List<LevelEditorTile>();
			string spawnerType = spawnerBasic3.spawnerType;
			if (spawnerType != null)
			{
				if (!(spawnerType == "Wall"))
				{
					if (!(spawnerType == "Floor"))
					{
						if (!(spawnerType == "Object"))
						{
							if (!(spawnerType == "Agent"))
							{
								if (!(spawnerType == "Light"))
								{
									if (spawnerType == "PatrolPoint")
									{
										list2 = this.patrolPointTiles;
									}
								}
								else
								{
									list2 = this.lightTiles;
								}
							}
							else
							{
								list2 = this.agentTiles;
							}
						}
						else
						{
							list2 = this.objectTiles;
						}
					}
					else
					{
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
					}
				}
				else
				{
					list2 = this.wallTiles;
				}
			}
			int num4 = 480;
			int num5 = 15;
			int num6 = 0;
			int num7 = 0;
			int num8 = 480;
			int num9 = 15;
			int num10 = 0;
			int num11 = 0;
			if (this.chunkShape == 5)
			{
				num8 *= 2;
				num9 *= 2;
				num10 = -1;
				num11 = 1;
			}
			else if (this.chunkShape == 6)
			{
				num4 *= 2;
				num5 *= 2;
				num6 = -1;
				num7 = 1;
				num8 *= 2;
				num9 *= 2;
				num10 = -1;
				num11 = 1;
			}
			if (spawnerBasic3.spawnerType == "Wall" || spawnerBasic3.spawnerType == "Floor")
			{
				bool flag = true;
				bool flag2 = true;
				if (flag2)
				{
					spawnerBasic3.simplePosX = (spawnerBasic3.myPosX + (float)num4) / (float)(num4 * 2) * (float)num5 + (float)num7;
					spawnerBasic3.simplePosY = (spawnerBasic3.myPosY + (float)num8) / (float)(num8 * 2) * (float)num9 + (float)num11;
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
							if (this.chunkShape < 5)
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
							if (this.chunkShape < 5)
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
							if (this.chunkShape < 5)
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
							if (this.chunkShape < 5)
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
				for (int i = spawnerBasic3.leftPos; i <= spawnerBasic3.rightPos; i++)
				{
					for (int j = spawnerBasic3.topPos; j <= spawnerBasic3.bottomPos; j++)
					{
						for (int k = 0; k < list2.Count; k++)
						{
							if (list2[k].posX == (float)i && list2[k].posY == (float)j)
							{
								list2[k] = this.FillTile(list2[k], spawnerBasic3);
								break;
							}
						}
					}
				}
			}
			else if (spawnerBasic3.spawnerName != string.Empty && spawnerBasic3.spawnerName != "FakeObject")
			{
				bool flag3 = true;
				if (flag3)
				{
					spawnerBasic3.simplePosX = Mathf.Round((spawnerBasic3.myPosX + (float)num4) / (float)(num4 * 2) * (float)num5 * 2f + (float)num6 + (float)(num7 * 2));
					spawnerBasic3.simplePosY = Mathf.Round((spawnerBasic3.myPosY + (float)num8) / (float)(num8 * 2) * (float)num9 * 2f + (float)num10 + (float)(num11 * 2));
				}
				if (this.levelMode)
				{
					float simplePosX = spawnerBasic3.simplePosX;
					float simplePosY = spawnerBasic3.simplePosY;
					if (num2 == 1)
					{
						if (this.chunkShape < 5)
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
						if (this.chunkShape < 5)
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
						if (this.chunkShape < 5)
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
				for (int l = 0; l < list2.Count; l++)
				{
					if (list2[l].posX == spawnerBasic3.simplePosX && list2[l].posY == spawnerBasic3.simplePosY)
					{
						list2[l] = this.FillTile(list2[l], spawnerBasic3);
						break;
					}
				}
			}
		}
		if (this.levelMode)
		{
		}
		if (doBuildAll)
		{
			this.BuildAllTiles();
		}
	}

	public LevelEditorTile FillTile(LevelEditorTile myTile, SpawnerBasic mySpawner)
	{
		myTile.tileName = mySpawner.spawnerName;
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
		myTile.extraVar = mySpawner.extraVar;
		myTile.multipleInChunk = mySpawner.multipleInChunk;
		myTile.prison = mySpawner.prison;
		myTile.floorLayer = mySpawner.floorLayer;
		myTile.protectsProperty = mySpawner.protectsProperty;
		myTile.patrolNum = mySpawner.patrolNum;
		myTile.pointNum = mySpawner.pointNum;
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
		string spawnerType = mySpawner.spawnerType;
		if (spawnerType != null)
		{
			if (!(spawnerType == "Walls"))
			{
				if (!(spawnerType == "Floors"))
				{
					if (!(spawnerType == "Objects"))
					{
						if (!(spawnerType == "Agents"))
						{
							if (!(spawnerType == "Lights"))
							{
								if (spawnerType == "PatrolPoints")
								{
									myTile.tileType = "PatrolPoint";
								}
							}
							else
							{
								myTile.tileType = "Light";
							}
						}
						else
						{
							myTile.tileType = "Agent";
						}
					}
					else
					{
						myTile.tileType = "Object";
					}
				}
				else
				{
					myTile.tileType = "Floor";
				}
			}
			else
			{
				myTile.tileType = "Wall";
			}
		}
		myTile.tileFilled = true;
		this.SetTileImage(myTile);
		return myTile;
	}

	public void PressedInitialSelectionOKButton()
	{
		this.initialSelection.gameObject.SetActive(false);
		try
		{
			this.chunkShape = int.Parse(this.chunkShapeField.text);
		}
		catch
		{
			this.chunkShape = 0;
		}
		this.CreateTiles();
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
		this.tilemapLightRenderData.SetActive(true);
		this.tilemapObjectRenderData.SetActive(true);
		this.tilemapAgentRenderData.SetActive(true);
	}

	public void ScrollN()
	{
		if (this.gc.playerAgent.tr.position.y < 100f)
		{
			this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y + 0.1f * (1f + (1f - this.gc.cameraScript.zoomLevel) * 8f), this.gc.playerAgent.tr.position.z);
		}
	}

	public void ScrollS()
	{
		if (this.gc.playerAgent.tr.position.y > 0f)
		{
			this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y - 0.1f * (1f + (1f - this.gc.cameraScript.zoomLevel) * 8f), this.gc.playerAgent.tr.position.z);
		}
	}

	public void ScrollE()
	{
		if (this.gc.playerAgent.tr.position.x < 100f)
		{
			this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x + 0.1f * (1f + (1f - this.gc.cameraScript.zoomLevel) * 8f), this.gc.playerAgent.tr.position.y, this.gc.playerAgent.tr.position.z);
		}
	}

	public void ScrollW()
	{
		if (this.gc.playerAgent.tr.position.x > 0f)
		{
			this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x - 0.1f * (1f + (1f - this.gc.cameraScript.zoomLevel) * 8f), this.gc.playerAgent.tr.position.y, this.gc.playerAgent.tr.position.z);
		}
	}

	public void ZoomOut()
	{
		this.gc.cameraScript.zoomLevel -= 0.1f;
		if (this.gc.cameraScript.zoomLevel < 0.1f)
		{
			this.gc.cameraScript.zoomLevel = 0.1f;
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
		if (this.campaignMode)
		{
			this.gc.levelEditing = false;
			this.gc.wasLevelEditingCampaign = true;
			this.gc.customLevel = true;
			this.gc.customCampaign = true;
			this.gc.staticChunk = string.Empty;
			this.SaveCampaign(false);
		}
		else if (this.levelMode)
		{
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
			if (this.chunkName == string.Empty)
			{
				return;
			}
			this.gc.levelEditing = false;
			this.gc.wasLevelEditingChunk = true;
			this.gc.staticChunk = this.chunkName;
			this.gc.customLevel = false;
			this.gc.customCampaign = false;
			this.gc.loadLevel.customLevel = null;
			this.gc.loadLevel.customCampaign = null;
			this.SaveChunkData(false);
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
		this.gc.playerAgent.go.SetActive(true);
		this.gc.mainGUI.toolbar.SetActive(true);
		this.gc.nonClickableGUI.GetComponent<CanvasGroup>().alpha = 1f;
		this.tilemapBackgroundRenderData.SetActive(false);
		this.tilemapFloorRenderData.SetActive(false);
		this.tilemapFloor2RenderData.SetActive(false);
		this.tilemapFloor3RenderData.SetActive(false);
		this.tilemapWallRenderData.SetActive(false);
		this.tilemapPatrolPointRenderData.SetActive(false);
		this.tilemapLightRenderData.SetActive(false);
		this.tilemapObjectRenderData.SetActive(false);
		this.tilemapAgentRenderData.SetActive(false);
		this.tilemapDividerRenderData.SetActive(false);
		this.tilemapSelectionBoxRenderData.SetActive(false);
		this.gc.loadLevel.LoadChunkListBasic();
		this.gc.cameraScript.lightingSystem.enabled = true;
		this.gc.loadLevel.RestartGame(1);
		base.gameObject.SetActive(false);
	}

	public void ReturnToLevelEditor()
	{
		this.gc.levelEditing = true;
		this.gc.wasLevelEditingChunk = false;
		this.gc.wasLevelEditingLevel = false;
		this.gc.wasLevelEditingCampaign = false;
		this.gc.staticChunk = "TestChunk";
		this.tilemapBackgroundRenderData.SetActive(true);
		this.tilemapFloorRenderData.SetActive(true);
		this.tilemapFloor2RenderData.SetActive(true);
		this.tilemapFloor3RenderData.SetActive(true);
		this.tilemapWallRenderData.SetActive(true);
		this.tilemapPatrolPointRenderData.SetActive(true);
		this.tilemapLightRenderData.SetActive(true);
		this.tilemapObjectRenderData.SetActive(true);
		this.tilemapAgentRenderData.SetActive(true);
		this.tilemapDividerRenderData.SetActive(true);
		this.tilemapSelectionBoxRenderData.SetActive(true);
		this.gc.loadLevel.RestartGame(1);
		base.gameObject.SetActive(true);
	}

	public void PressedLightingButton()
	{
		if (this.gc.lightingType == "Full")
		{
			this.gc.lightingType = "Med";
			this.lightingButtonText.text = "Med Light";
		}
		else
		{
			this.gc.lightingType = "Full";
			this.lightingButtonText.text = "Full Light";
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
		this.staticChunkDifficultyText.text = "Difficulty: " + this.gc.staticChunkDifficulty;
	}

	public void PressedMouseButton(int buttonNum)
	{
		LevelEditorTile tile = this.GetTile();
		if (tile != null)
		{
			if (buttonNum == 0)
			{
				if (this.mode == "Select" && this.selectedTiles.Contains(tile))
				{
					this.deselecting = true;
				}
				else
				{
					this.deselecting = false;
				}
				if (this.mode == "Select" && Input.GetKey(KeyCode.LeftControl))
				{
					this.SelectAll(tile);
				}
				else
				{
					this.LeftClickAction(tile);
					this.holdingLeftMouse = true;
				}
			}
			else if (buttonNum == 1)
			{
				this.RightClickAction(tile);
				this.holdingRightMouse = true;
			}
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
	}

	public void EnteredTile()
	{
		LevelEditorTile tile = this.GetTile();
		if (!this.levelMode && !this.campaignMode)
		{
			if (this.holdingLeftMouse)
			{
				this.LeftClickAction(tile);
			}
			else if (this.holdingRightMouse)
			{
				this.RightClickAction(tile);
			}
		}
	}

	public LevelEditorTile GetTile()
	{
		LevelEditorTile levelEditorTile = null;
		Vector3 vector = this.gc.cameraScript.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition);
		int num = 0;
		int num2 = 0;
		if (this.currentLayer == "Walls" || this.currentLayer == "Floors" || this.currentLayer == "Floors2" || this.currentLayer == "Floors3")
		{
			num = (int)Mathf.Clamp((vector.x + 0.32f) / 0.64f, 0f, 159f);
			num2 = (int)Mathf.Clamp((vector.y + 0.32f) / 0.64f, 0f, 159f);
			if (!this.overInterface)
			{
				this.chunkSelectionBox.SetActive(true);
				this.chunkSelectionBox.transform.localScale = new Vector2(2f, 2f);
				this.chunkSelectionBox.transform.position = new Vector2((float)num * 0.64f, (float)num2 * 0.64f);
			}
		}
		else if (this.currentLayer != "Level")
		{
			num = (int)Mathf.Clamp((vector.x + 0.16f) / 0.32f, 0f, 318f);
			num2 = (int)Mathf.Clamp((vector.y + 0.16f) / 0.32f, 0f, 318f);
			if (!this.overInterface)
			{
				this.chunkSelectionBox.SetActive(true);
				this.chunkSelectionBox.transform.localScale = new Vector2(2f, 2f);
				this.chunkSelectionBox.transform.position = new Vector2((float)num * 0.32f, (float)num2 * 0.32f);
			}
		}
		else
		{
			int num3 = this.chunkShapelevelMode;
			int num4 = 0;
			if (this.rotationChunk.text != string.Empty)
			{
				num4 = int.Parse(this.rotationChunk.text);
			}
			if (num3 < 5)
			{
				num = (int)Mathf.Clamp((vector.x + 0.32f) / 0.64f / 16f, 0f, 9f);
				num2 = (int)Mathf.Clamp((vector.y + 0.32f) / 0.64f / 16f, 0f, 9f);
			}
			else if (num3 == 5)
			{
				if (num4 == 0)
				{
					num = (int)Mathf.Clamp((vector.x + 0.32f) / 0.64f / 16f, 0f, 9f);
					num2 = (int)Mathf.Clamp((vector.y + 0.32f) / 0.64f / 16f, 0f, 8f);
				}
				else
				{
					num = (int)Mathf.Clamp((vector.x + 0.32f) / 0.64f / 16f, 0f, 8f);
					num2 = (int)Mathf.Clamp((vector.y + 0.32f) / 0.64f / 16f, 0f, 9f);
				}
			}
			else if (num3 == 6)
			{
				num = (int)Mathf.Clamp((vector.x + 0.32f) / 0.64f / 16f, 0f, 8f);
				num2 = (int)Mathf.Clamp((vector.y + 0.32f) / 0.64f / 16f, 0f, 8f);
			}
			if (!this.overInterface)
			{
				this.chunkSelectionBox.SetActive(true);
				if (num3 < 5)
				{
					this.chunkSelectionBox.transform.localScale = new Vector2(32f, 32f);
					this.chunkSelectionBox.transform.position = new Vector2(5f + (float)num * 10.2f, 5f + (float)num2 * 10.2f);
				}
				else if (num3 == 5)
				{
					if (num4 == 0)
					{
						this.chunkSelectionBox.transform.localScale = new Vector2(32f, 64f);
						this.chunkSelectionBox.transform.position = new Vector2(5f + (float)num * 10.2f, 10.2f + (float)num2 * 10.2f);
					}
					else
					{
						this.chunkSelectionBox.transform.localScale = new Vector2(64f, 32f);
						this.chunkSelectionBox.transform.position = new Vector2(10.2f + (float)num * 10.2f, 5f + (float)num2 * 10.2f);
					}
				}
				else if (num3 == 6)
				{
					this.chunkSelectionBox.transform.localScale = new Vector2(64f, 64f);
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
		if (this.overInterface)
		{
			return;
		}
		if (myTile == null)
		{
			return;
		}
		if (this.campaignMode)
		{
			return;
		}
		if (this.mode == "Draw")
		{
			if (!myTile.tileFilled || this.levelMode)
			{
				if (this.levelMode)
				{
					if (this.loadedChunkData != null)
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
							if (this.loadedChunkData.shape == 5)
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
											Debug.LogError(string.Concat(new object[]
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
											Debug.LogError(string.Concat(new object[]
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
							else if (this.loadedChunkData.shape == 6)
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
										Debug.LogError(string.Concat(new object[]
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
										this.ClearTileRanges((int)this.chunkTiles[l].posX, (int)this.chunkTiles[l].posY, this.chunkTiles[l].chunkShape, this.chunkTiles[l].rotation);
										Debug.LogError(string.Concat(new object[]
										{
											"CLEAR MAIN: ",
											this.chunkTiles[l].posX,
											", ",
											this.chunkTiles[l].posY,
											" - Rotation: ",
											this.chunkTiles[l].rotation
										}));
										int num4 = 0;
										for (int m = 0; m < this.chunkDataLevelList.Count; m++)
										{
											if (this.chunkDataLevelList[m].chunkName == this.chunkTiles[l].tileName)
											{
												num4++;
											}
										}
										if (num4 <= 1)
										{
											for (int n = 0; n < this.chunkDataLevelList.Count; n++)
											{
												if (this.chunkDataLevelList[n].chunkName == this.chunkTiles[l].tileName)
												{
													this.chunkDataLevelList.RemoveAt(n);
												}
											}
										}
									}
									else
									{
										Debug.LogError(string.Concat(new object[]
										{
											"CLEAR EXTRA: ",
											this.chunkTiles[l].posX,
											", ",
											this.chunkTiles[l].posY
										}));
									}
									this.chunkTiles[l].chunkID = 0;
									this.chunkTiles[l].chunkShape = 0;
									this.chunkTiles[l].tileName = string.Empty;
									this.chunkTiles[l].tileFilled = false;
								}
							}
							myTile.chunkMainTile = true;
							myTile.chunkShape = this.loadedChunkData.shape;
							this.chunkIDCount++;
							for (int num5 = 0; num5 < list.Count; num5++)
							{
								list[num5].tileFilled = true;
								list[num5].tileName = this.loadedChunkData.chunkName;
								list[num5].chunkID = this.chunkIDCount;
								list[num5].rotation = num;
								list[num5].directionX = num2;
								list[num5].directionY = num3;
								Debug.LogError(string.Concat(new object[]
								{
									"FILLED: ",
									list[num5].posX,
									" - ",
									list[num5].posY
								}));
							}
							bool flag2 = true;
							for (int num6 = 0; num6 < this.chunkDataLevelList.Count; num6++)
							{
								if (this.chunkDataLevelList[num6].chunkName == this.loadedChunkData.chunkName)
								{
									flag2 = false;
									break;
								}
							}
							if (flag2)
							{
								this.chunkDataLevelList.Add(this.loadedChunkData);
							}
							Debug.LogError(string.Concat(new object[] { "Placing at: ", myTile.posX, ", ", myTile.posY }));
							this.LoadChunkData(this.loadedChunkData, (int)myTile.posX, (int)myTile.posY, true);
						}
					}
				}
				else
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
					this.SetImportant();
					this.SetDirection();
					this.SetOneOfEachScene();
					this.SetMultipleInChunk();
					this.SetPrison();
					this.SetFloorLayer();
					this.SetPatrolNum();
					this.SetPointNum();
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
		else if (this.mode == "Select" && !this.levelMode && !this.campaignMode)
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
		if (this.campaignMode)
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
					Debug.LogError("RIGHT-CLICK  TILE: " + myTile.chunkID);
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
								this.ClearTileRanges((int)this.chunkTiles[i].posX, (int)this.chunkTiles[i].posY, this.chunkTiles[i].chunkShape, this.chunkTiles[i].rotation);
								Debug.LogError(string.Concat(new object[]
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
								Debug.LogError(string.Concat(new object[]
								{
									"CLEAR EXTRA: ",
									this.chunkTiles[i].posX,
									", ",
									this.chunkTiles[i].posY
								}));
							}
							this.chunkTiles[i].chunkID = 0;
							this.chunkTiles[i].chunkShape = 0;
							this.chunkTiles[i].tileName = string.Empty;
							this.chunkTiles[i].tileFilled = false;
							flag = true;
						}
					}
					if (flag)
					{
						int num = 0;
						for (int j = 0; j < this.chunkDataLevelList.Count; j++)
						{
							if (this.chunkDataLevelList[j].chunkName == tileName)
							{
								num++;
							}
						}
						if (num <= 1)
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

	public void SelectTile(LevelEditorTile myTile, bool doInterfaceUpdate)
	{
		if (myTile.tileFilled)
		{
			this.selectedTiles.Add(myTile);
			int num = (int)myTile.posX;
			int num2 = (int)myTile.posY;
			if (myTile.tileType == "Walls" || myTile.tileType == "Floors")
			{
				num *= 2;
				num2 *= 2;
			}
			this.tilemapSelectionBox.SetTile(num, num2, 0, this.interfaceSprites.GetSpriteIdByName("SelectionBoxSmall"));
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
			this.tilemapSelectionBox.ClearTile(num, num2, 0);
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
			if (!(tileType == "Walls"))
			{
				if (!(tileType == "Floors"))
				{
					if (!(tileType == "Objects"))
					{
						if (!(tileType == "Agents"))
						{
							if (!(tileType == "Lights"))
							{
								if (tileType == "PatrolPoints")
								{
									tk2dSpriteCollectionData tk2dSpriteCollectionData = this.interfaceSprites;
									text = "PlayerIdentifier1";
								}
							}
							else
							{
								tk2dSpriteCollectionData tk2dSpriteCollectionData = this.interfaceSprites;
								text = "PlayerPosition4";
							}
						}
						else
						{
							tk2dSpriteCollectionData tk2dSpriteCollectionData = this.agentSprites;
							text = myTile.tileName + "S";
							if (myTile.spriteCollectionData.GetSpriteIdByName(text) == 0)
							{
								text = "G_ResistanceLeaderS";
							}
							string tileName = myTile.tileName;
							switch (tileName)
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
						}
					}
					else
					{
						tk2dSpriteCollectionData tk2dSpriteCollectionData = this.objectSprites;
						text = myTile.tileName;
						string tileName2 = myTile.tileName;
						switch (tileName2)
						{
						case "VendingMachine":
							text = "CloneMachine";
							break;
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
						}
						if (myTile.spriteCollectionData.GetSpriteIdByName(text) == 0 && text != "Safe")
						{
							text = "TrashCan-Old";
						}
					}
				}
				else
				{
					tk2dSpriteCollectionData tk2dSpriteCollectionData = this.floorSprites;
					string tileName3 = myTile.tileName;
					switch (tileName3)
					{
					case "Normal":
						text = "T_WoodFloor/1";
						goto IL_0677;
					case "SpawnerFloor":
						text = "T_WoodFloor/1";
						goto IL_0677;
					case "MetalFloor":
						text = "T_MetalFloor/1";
						goto IL_0677;
					case "GreyTile":
						goto IL_0677;
					case "OfficeFloor":
						text = "T_OfficeFloor2/1";
						goto IL_0677;
					case "CasinoFloor":
						text = "T_OfficeFloor/1";
						goto IL_0677;
					case "HideoutFloor":
						text = "T_HideoutFloor/1";
						goto IL_0677;
					case "BankFloor":
						text = "T_HideoutFloor/1";
						goto IL_0677;
					case "HospitalFloor":
						text = "T_Hospital_Floor/1";
						goto IL_0677;
					case "ArmoryFloor":
						text = "T_HideoutFloor/1";
						goto IL_0677;
					case "PoliceStationFloor":
						text = "T_HideoutFloor/1";
						goto IL_0677;
					case "FactoryFloor":
						text = "T_Factory_Floor/1";
						goto IL_0677;
					case "DrugDenFloor":
						text = "T_DrugDen_Floor/1";
						goto IL_0677;
					case "PrisonFloor":
						text = "T_Prison_Floor/1";
						goto IL_0677;
					case "WoodSlats":
						text = "WoodSlats/1";
						goto IL_0677;
					case "Bridge":
						goto IL_0677;
					case "Hole":
						text = "T_Hole1/2";
						goto IL_0677;
					case "FlamePit":
						text = "T_Industrial/2";
						goto IL_0677;
					case "ConveyorBelt":
						text = "T_ConveyorBelt/1";
						goto IL_0677;
					case "Water":
						text = "T_Lake/16";
						goto IL_0677;
					case "Ice":
						text = "T_IceLake/15";
						goto IL_0677;
					case "ArenaFloor":
						text = "T_DirtyTiles/1";
						goto IL_0677;
					case "ClearFloor":
						text = "T_Muted/0";
						goto IL_0677;
					case "ClearFloor2":
						text = "T_Police_Floor/1";
						goto IL_0677;
					case "Rug":
						text = "T_RedRug/1";
						goto IL_0677;

						text = "GreyTile/1";
						goto IL_0677;
					}
					text = "T_" + myTile.tileName + "/1";
					if (myTile.spriteCollectionData.GetSpriteIdByName(text) == 0)
					{
						text = "GreyTile/1";
					}
					IL_0677:;
				}
			}
			else
			{
				tk2dSpriteCollectionData tk2dSpriteCollectionData = this.wallSprites;
				string tileName4 = myTile.tileName;
				switch (tileName4)
				{
				case "WallNormal":
					text = "WallTileMap1-Alt-Large-Desat/1";
					goto IL_0310;
				case "WallsNormal":
					text = "WallTileMap1-Alt-Large-Desat/1";
					goto IL_0310;
				case "Normal":
					text = "WallTileMap1-Alt-Large-Desat/1";
					goto IL_0310;
				case "WallWood":
					text = "NewWallsWood/1";
					goto IL_0310;
				case "WallsWood":
					text = "NewWallsWood/1";
					goto IL_0310;
				case "Wood":
					text = "NewWallsWood/1";
					goto IL_0310;
				case "WallSteel":
					text = "WallTilesSteel/1";
					goto IL_0310;
				case "WallsSteel":
					text = "WallTilesSteel/1";
					goto IL_0310;
				case "Steel":
					text = "WallTilesSteel/1";
					goto IL_0310;
				case "WallBorder":
					text = "NewWallsBorder/1";
					goto IL_0310;
				case "WallsBorder":
					text = "NewWallsBorder/1";
					goto IL_0310;
				case "Border":
					text = "NewWallsBorder/1";
					goto IL_0310;
				case "WallGlass":
					text = "WallsGlass/1";
					goto IL_0310;
				case "WallsGlass":
					text = "WallsGlass/1";
					goto IL_0310;
				case "Glass":
					text = "WallsGlass/1";
					goto IL_0310;
				case "Hedge":
					text = "WallsHedge/1";
					goto IL_0310;
				case "WallsWeak":
					text = "NewWallsWood/0";
					goto IL_0310;
				case "WallsStrong":
					text = "WallTilesSteel/0";
					goto IL_0310;
				case "Bars":
					text = "BarsEW";
					goto IL_0310;
				case "BarbedWire":
					text = "BarbedWireEW";
					goto IL_0310;
				}
				text = "WallsNormalDowntown/0";
				IL_0310:;
			}
		}
		myTile.tileMap.SetTile((int)myTile.posX, (int)myTile.posY, 0, myTile.spriteCollectionData.GetSpriteIdByName(text));
	}

	private void FixedUpdate()
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		if (this.loadMenu.activeSelf || this.initialSelection.activeSelf)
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
		if (num != this.previousMouseTileX || num2 != this.previousMouseTileY)
		{
			this.previousMouseTileX = num;
			this.previousMouseTileY = num2;
			this.EnteredTile();
		}
	}

	private void Update()
	{
		if (!this.gc.loadCompleteReally)
		{
			return;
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
		}
		if (!this.loadMenu.activeSelf && !this.initialSelection.activeSelf)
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
			if (Input.GetKeyDown(KeyCode.Space) && !this.InputFieldFocused())
			{
				this.SwitchDrawSelect();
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
			if (Input.GetAxis("Mouse ScrollWheel") < 0f || Input.GetKeyDown(KeyCode.Z))
			{
				if (!this.InputFieldFocused() && !this.loadMenu.gameObject.activeSelf)
				{
					this.ZoomOut();
				}
				else if (this.loadMenu.gameObject.activeSelf)
				{
					this.scrollBarLoad.value -= 46f / ((this.numButtonsLoad + 1f - 16f) * 46f) * 2f;
				}
			}
			if (Input.GetAxis("Mouse ScrollWheel") > 0f || Input.GetKeyDown(KeyCode.X))
			{
				if (!this.InputFieldFocused() && !this.loadMenu.gameObject.activeSelf)
				{
					this.ZoomIn();
				}
				else if (this.loadMenu.gameObject.activeSelf)
				{
					this.scrollBarLoad.value += 46f / ((this.numButtonsLoad + 1f - 16f) * 46f) * 2f;
				}
			}
		}
	}

	public void CreateAgentList()
	{
		List<string> list = new List<string>();
		list.Add("BlueCollars");
		list.Add("BusinessOwners");
		list.Add("Creatures");
		list.Add("Entertainers");
		list.Add("Fighters");
		list.Add("GangbangerType");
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
		list.Add("Alien");
		list.Add("Assassin");
		list.Add("Athlete");
		list.Add("Bartender");
		list.Add("Bouncer");
		list.Add("Businessman");
		list.Add("ButlerBot");
		list.Add("Cannibal");
		list.Add("Clerk");
		list.Add("Comedian");
		list.Add("Cop");
		list.Add("Cop2");
		list.Add("CopBot");
		list.Add("Doctor");
		list.Add("DrugDealer");
		list.Add("Firefighter");
		list.Add("Gangbanger");
		list.Add("GangbangerB");
		list.Add("Ghost");
		list.Add("Gorilla");
		list.Add("Guard");
		list.Add("Guard2");
		list.Add("Hacker");
		list.Add("Hobo");
		list.Add("Mafia");
		list.Add("Mayor");
		list.Add("Musician");
		list.Add("OfficeDrone");
		list.Add("ResistanceLeader");
		list.Add("Robot");
		list.Add("Scientist");
		list.Add("ShapeShifter");
		list.Add("Shopkeeper");
		list.Add("Slave");
		list.Add("Slavemaster");
		list.Add("Soldier");
		list.Add("Thief");
		list.Add("UpperCruster");
		list.Add("Vampire");
		list.Add("Werewolf");
		list.Add("WerewolfB");
		list.Add("Worker");
		list.Add("Wrestler");
		list.Add("Zombie");
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateObjectList()
	{
		List<string> list = new List<string>();
		list.Add("ChestGood");
		list.Add("ImportantObject");
		list.Add("ImportantObjectNoChests");
		list.Add("VendingMachine");
		list.Add("AirConditioner");
		list.Add("AlarmButton");
		list.Add("Altar");
		list.Add("AmmoDispenser");
		list.Add("ArcadeGame");
		list.Add("ATMMachine");
		list.Add("AugmentationBooth");
		list.Add("Barbecue");
		list.Add("BarStool");
		list.Add("Bathtub");
		list.Add("Bed");
		list.Add("Boulder");
		list.Add("BoulderSmall");
		list.Add("Bush");
		list.Add("CapsuleMachine");
		list.Add("Chair");
		list.Add("ChestBasic");
		list.Add("CloneMachine");
		list.Add("Computer");
		list.Add("Counter");
		list.Add("Crate");
		list.Add("Desk");
		list.Add("Door");
		list.Add("Elevator");
		list.Add("EventTriggerFloor");
		list.Add("ExplodingBarrel");
		list.Add("FireHydrant");
		list.Add("Fireplace");
		list.Add("FireSpewer");
		list.Add("FlameGrate");
		list.Add("FlamingBarrel");
		list.Add("GasVent");
		list.Add("Generator");
		list.Add("Generator2");
		list.Add("Gravestone");
		list.Add("Jukebox");
		list.Add("KillerPlant");
		list.Add("Lamp");
		list.Add("LaserEmitter");
		list.Add("LoadoutMachine");
		list.Add("Manhole");
		list.Add("Mine");
		list.Add("MovieScreen");
		list.Add("PawnShopMachine");
		list.Add("Plant");
		list.Add("Podium");
		list.Add("PoliceBox");
		list.Add("PoolTable");
		list.Add("PowerBox");
		list.Add("Refrigerator");
		list.Add("Safe");
		list.Add("SatelliteDish");
		list.Add("SecurityCam");
		list.Add("Shelf");
		list.Add("Sign");
		list.Add("SlimeBarrel");
		list.Add("SlimePuddle");
		list.Add("SlotMachine");
		list.Add("Speaker");
		list.Add("Stove");
		list.Add("SwitchBasic");
		list.Add("SwitchFloor");
		list.Add("Table");
		list.Add("TableBig");
		list.Add("Television");
		list.Add("Toilet");
		list.Add("TrashCan");
		list.Add("Tree");
		list.Add("Tube");
		list.Add("Turntables");
		list.Add("Turret");
		list.Add("VendorCart");
		list.Add("WasteBasket");
		list.Add("WaterPump");
		list.Add("Well");
		list.Add("Window");
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void OpenObjectLoad(List<string> dataList)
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
		for (int i = 0; i < dataList.Count; i++)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.agent = this.gc.playerAgent;
			this.buttonsDataLoad.Add(buttonData2);
			num2 -= 46f;
			string text = string.Empty;
			text = dataList[i];
			buttonData2.scrollingButtonType = text;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.gc.mainGUI.characterCreationScript.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.scrollingButtonNum = i;
			buttonData2.scrollingHighlighted = false;
			string text2 = this.scrollingMenuType;
			switch (text2)
			{
			case "LoadMutatorsLevel":
				if (this.curLevelMutators.Contains(buttonData2.buttonText))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadMutatorsCampaign":
				if (this.curCampaignMutatorList.Contains(buttonData2.buttonText))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadCharactersCampaign":
				if (this.curCampaignCharacter == buttonData2.buttonText || (this.curCampaignCharacter == string.Empty && buttonData2.buttonText == "PlayerChooses"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadCharactersTesting":
				if (this.testingCharacter == buttonData2.buttonText || (this.testingCharacter == string.Empty && buttonData2.buttonText == "None"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadDisasters":
				if (this.curLevelDisaster == buttonData2.buttonText || (this.curLevelDisaster == string.Empty && buttonData2.buttonText == "None"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadMusic":
				if (this.curLevelMusic == buttonData2.buttonText || (this.curLevelMusic == string.Empty && buttonData2.buttonText == "None"))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadLevelFeatures":
				if (this.curLevelFeatures.Contains(buttonData2.buttonText))
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			case "LoadLevelThemes":
			{
				string text3 = string.Empty;
				switch (this.curLevelTheme)
				{
				case 0:
					text3 = "Slums";
					break;
				case 1:
					text3 = "Industrial";
					break;
				case 2:
					text3 = "Park";
					break;
				case 3:
					text3 = "Downtown";
					break;
				case 4:
					text3 = "Uptown";
					break;
				case 5:
					text3 = "MayorVillage";
					break;
				}
				if (text3 == buttonData2.buttonText)
				{
					buttonData2.scrollingHighlighted = true;
					buttonData2.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButtonSelected;
				}
				break;
			}
			}
		}
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
	}

	public void CreateWallList()
	{
		List<string> list = new List<string>();
		list.Add("WallsNormal");
		list.Add("WallsWeak");
		list.Add("WallsStrong");
		list.Add("WallsHideout");
		list.Add("Normal");
		list.Add("Border");
		list.Add("Wood");
		list.Add("Steel");
		list.Add("Cave");
		list.Add("Hedge");
		list.Add("Glass");
		list.Add("Bars");
		list.Add("BarbedWire");
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateFloorList()
	{
		List<string> list = new List<string>();
		list.Add("Rug");
		list.Add("Disposal");
		list.Add("Normal");
		list.Add("MetalFloor");
		list.Add("GreyTile");
		list.Add("PurpleRug");
		list.Add("BlueRug");
		list.Add("DarkBlueRug");
		list.Add("GreenRug");
		list.Add("RedRug");
		list.Add("BathroomTile");
		list.Add("Checkerboard");
		list.Add("Checkerboard2");
		list.Add("OfficeFloor");
		list.Add("CasinoFloor");
		list.Add("HideoutFloor");
		list.Add("BankFloor");
		list.Add("HospitalFloor");
		list.Add("ArmoryFloor");
		list.Add("PoliceStationFloor");
		list.Add("FactoryFloor");
		list.Add("DrugDenFloor");
		list.Add("PrisonFloor");
		list.Add("CaveFloor");
		list.Add("DirtFloor");
		list.Add("Bathhouse");
		list.Add("DanceFloor");
		list.Add("Gym");
		list.Add("Mall");
		list.Add("Posh");
		list.Add("WoodClean");
		list.Add("WoodSlats");
		list.Add("IceRink");
		list.Add("Pool");
		list.Add("Canal");
		list.Add("CityParkFloor");
		list.Add("CleanTiles");
		list.Add("DirtyTiles");
		list.Add("DanceFloorRaised");
		list.Add("CleanTilesRaised");
		list.Add("SmallTiles");
		list.Add("ElectronicPlates");
		list.Add("SolidPlates");
		list.Add("Facility");
		list.Add("MetalPlates");
		list.Add("Muted");
		list.Add("Hole");
		list.Add("FlamePit");
		list.Add("ConveyorBelt");
		list.Add("Water");
		list.Add("Ice");
		list.Add("ArenaFloor");
		list.Add("BrickIndoor");
		list.Add("ClearFloor");
		list.Add("ClearFloor2");
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateLightList()
	{
		List<string> list = new List<string>();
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
		list.Add("DefaultLight");
		list.Add("RedLight");
		list.Add("WhiteLight");
		list.Add("PinkLight");
		list.Add("PinkWhiteLight");
		list.Add("BlueLight");
		list.Add("PurpleLight");
		list.Add("CyanLight");
		list.Add("GreenLight");
		list.Add("CyanGreenLight");
		list.Add("LabLight");
		list.Add("HomeLight");
		list.Add("KitchenLight");
		list.Add("OfficeLight");
		list.Add("HospitalLight");
		list.Add("BankLight");
		list.Add("GraveyardLight");
		list.Add("FarmLight");
		list.Add("PoolLight");
		list.Add("ZooLight");
		list.Add("PrivateClubLight");
		list.Add("LightBlueLight");
		list.Add("FireStationLight");
		list.Add("ArenaRingLight");
		list.Add("LakeLight");
		list.Add("MallLight");
		list.Add("TVStationLight");
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateLevelFeatureList()
	{
		List<string> list = new List<string>();
		list.Add("Tracks");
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
		list.Add("Mayor");
		list.Add("Hobo");
		list.Add("Musician");
		list.Add("Cop");
		list.Add("CopBot");
		list.Add("Gangbanger");
		list.Add("Mafia");
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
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
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateDisasterList()
	{
		List<string> list = new List<string>();
		list.Add("None");
		foreach (RandomElement randomElement in this.gc.randomSelection.randomListTableStatic["LevelFeelings"].elementList)
		{
			list.Add(randomElement.rName);
		}
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateMusicList()
	{
		List<string> list = new List<string>();
		list.Add("None");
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
		this.loadMenu.gameObject.SetActive(true);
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
		this.loadMenu.gameObject.SetActive(true);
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
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateCharacterList()
	{
		List<string> list = new List<string>();
		if (this.scrollingMenuType == "LoadCharactersTesting")
		{
			list.Add("None");
		}
		else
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
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/CloudData/Characters/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/CloudData/Characters/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/CloudData/Characters/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		List<SaveCharacterData> list2 = new List<SaveCharacterData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = files[num].Name.ToString();
			if (!text2.Contains("Backup") && File.Exists(text + "/CloudData/Characters/" + text2))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text + "/CloudData/Characters/" + text2, FileMode.Open);
					list2.Add((SaveCharacterData)binaryFormatter.Deserialize(fileStream));
					fileStream.Close();
				}
				catch
				{
					Debug.LogError("Couldn't load chunks data!");
				}
			}
			num++;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2[i].characterName);
		}
		this.customCharacterList = list2;
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)list.Count;
		this.OpenObjectLoad(list);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}

	public void CreateCampaignStack()
	{
		this.loadMenu.gameObject.SetActive(true);
		this.numButtonsLoad = (float)this.curLevelNameList.Count;
		this.OpenObjectLoad(this.curLevelNameList);
		base.StartCoroutine(this.SetScrollBarPlacement());
	}
}
