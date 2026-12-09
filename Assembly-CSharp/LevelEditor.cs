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

	public string chunkName;

	public int chunkShape;

	public string chunkDescription;

	public bool holdingLeftMouse;

	public bool holdingRightMouse;

	public bool deselecting;

	public string mode;

	public string currentInterface;

	public string currentLayer;

	public bool showingOneLayer;

	public bool loadingPrefab;

	private GameObject objectTypeButtons;

	private GameObject wallsButton;

	private GameObject floorsButton;

	private GameObject floors2Button;

	private GameObject floors3Button;

	private GameObject objectsButton;

	private GameObject agentsButton;

	private GameObject lightsButton;

	private GameObject patrolPointsButton;

	private GameObject levelEditorInterfaces;

	private GameObject wallInterface;

	private GameObject floorInterface;

	private GameObject objectInterface;

	private GameObject agentInterface;

	private GameObject lightInterface;

	private GameObject patrolPointInterface;

	private GameObject initialSelection;

	private InputField chunkShapeField;

	private InputField chunkDescriptionField;

	private InputField chunkNameField;

	public GameObject loadMenu;

	public Scrollbar scrollBarLoad;

	public List<ButtonData> buttonsDataLoad = new List<ButtonData>();

	public GameObject contentLoad;

	public ScrollerController scrollerControllerLoad;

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

	public ChunkLoadBasic chunkLoadBasic;

	public bool overInterface;

	private float numButtonsLoad;

	public int previousMouseTileX;

	public int previousMouseTileY;

	private void Awake()
	{
		this.gc = GameController.gameController;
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
			this.wallsButton = this.objectTypeButtons.transform.Find("WallsButton").gameObject;
			this.floorsButton = this.objectTypeButtons.transform.Find("FloorsButton").gameObject;
			this.floors2Button = this.objectTypeButtons.transform.Find("Floors2Button").gameObject;
			this.floors3Button = this.objectTypeButtons.transform.Find("Floors3Button").gameObject;
			this.objectsButton = this.objectTypeButtons.transform.Find("ObjectsButton").gameObject;
			this.agentsButton = this.objectTypeButtons.transform.Find("AgentsButton").gameObject;
			this.lightsButton = this.objectTypeButtons.transform.Find("LightsButton").gameObject;
			this.patrolPointsButton = this.objectTypeButtons.transform.Find("PatrolPointsButton").gameObject;
			this.levelEditorInterfaces = base.transform.Find("LevelEditorInterfaces").gameObject;
			this.wallInterface = this.levelEditorInterfaces.transform.Find("LevelEditorWallInterface").gameObject;
			this.floorInterface = this.levelEditorInterfaces.transform.Find("LevelEditorFloorInterface").gameObject;
			this.objectInterface = this.levelEditorInterfaces.transform.Find("LevelEditorObjectInterface").gameObject;
			this.agentInterface = this.levelEditorInterfaces.transform.Find("LevelEditorAgentInterface").gameObject;
			this.lightInterface = this.levelEditorInterfaces.transform.Find("LevelEditorLightInterface").gameObject;
			this.patrolPointInterface = this.levelEditorInterfaces.transform.Find("LevelEditorPatrolPointInterface").gameObject;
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
		this.CreateTileLayer("Walls");
		this.CreateTileLayer("Floors");
		this.CreateTileLayer("Floors2");
		this.CreateTileLayer("Floors3");
		this.CreateTileLayer("Objects");
		this.CreateTileLayer("Agents");
		this.CreateTileLayer("Lights");
		this.CreateTileLayer("PatrolPoints");
		this.ClearAllTiles();
		this.ShowAllLayers();
		this.EnterSelectMode();
		this.PressedWallsButton();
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
		int num3 = -128;
		int num4 = 0;
		int num5 = 80;
		GameObject gameObject = this.levelEditorTile;
		if (tileLayerName != "Walls" && tileLayerName != "Floors" && tileLayerName != "Floors2" && tileLayerName != "Floors3")
		{
			num = 32;
			num2 = 32;
			num5 = 40;
			if (this.chunkShape == 5)
			{
				num2 = 64;
			}
			else if (this.chunkShape == 6)
			{
				num = 64;
				num2 = 64;
			}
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
			levelEditorTile.scenarioChunk = string.Empty;
			levelEditorTile.scenarioChoice = string.Empty;
			levelEditorTile.spawnDifficulty1 = false;
			if (levelEditorTile.tileFilled)
			{
				levelEditorTile.tileFilled = false;
				levelEditorTile.tileMap.ClearTile((int)levelEditorTile.posX, (int)levelEditorTile.posY, 0);
				this.SetTileImage(levelEditorTile);
			}
		}
		int spriteIdByName = this.interfaceSprites.GetSpriteIdByName("SelectionBoxBlackSmall");
		int spriteIdByName2 = this.floorSprites.GetSpriteIdByName("FloorTile-Large/0");
		int spriteIdByName3 = this.floorSprites.GetSpriteIdByName("GreyTile/0");
		int num = 16;
		int num2 = 16;
		if (this.chunkShape == 5)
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
		if (this.mode == "Draw")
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
		Color blue = Color.blue;
		this.wallsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.floorsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.floors2Button.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.floors3Button.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.objectsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.agentsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.lightsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
		this.patrolPointsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = blue;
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
		this.tilemapSelectionBox.Build();
		if (this.selectedTiles.Count == 0)
		{
			if (!setDefaults)
			{
				return;
			}
			string text29 = this.currentInterface;
			if (text29 != null)
			{
				if (!(text29 == "Walls"))
				{
					if (!(text29 == "Floors"))
					{
						if (!(text29 == "Objects"))
						{
							if (!(text29 == "Agents"))
							{
								if (!(text29 == "Lights"))
								{
									if (text29 == "PatrolPoints")
									{
										text5 = "PatrolPoint";
										text6 = "100";
										text17 = "0";
										text18 = "0";
									}
								}
								else
								{
									text5 = string.Empty;
									text6 = "100";
									text22 = "0";
									text23 = "0";
									text24 = "0";
									text25 = "0";
									text26 = "0";
								}
							}
							else
							{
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
							}
						}
						else
						{
							text5 = string.Empty;
							text6 = "100";
							text12 = "0";
							text9 = "0";
							text11 = "0";
							text19 = string.Empty;
							text20 = string.Empty;
						}
					}
					else
					{
						text5 = string.Empty;
						text6 = "100";
						text9 = "0";
						text11 = "0";
						text13 = "0";
						text14 = "0";
						text15 = "0";
					}
				}
				else
				{
					text5 = string.Empty;
					text6 = "100";
					text9 = "0";
					text11 = "0";
					text13 = "0";
				}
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
					string text30 = this.currentInterface;
					if (text30 != null)
					{
						if (!(text30 == "Walls"))
						{
							if (!(text30 == "Floors"))
							{
								if (!(text30 == "Objects"))
								{
									if (!(text30 == "Agents"))
									{
										if (!(text30 == "Lights"))
										{
											if (text30 == "PatrolPoints")
											{
												text5 = text;
												text6 = num.ToString();
												text17 = num12.ToString();
												text18 = num13.ToString();
											}
										}
										else
										{
											text5 = text;
											text6 = num.ToString();
											text22 = num14.ToString();
											text23 = num15.ToString();
											text24 = num16.ToString();
											text25 = num17.ToString();
											text26 = num18.ToString();
										}
									}
									else
									{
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
									}
								}
								else
								{
									text5 = text;
									text6 = num.ToString();
									text12 = text12.ToString();
									text9 = num5.ToString();
									text11 = num7.ToString();
									text19 = text2;
									text20 = text3;
								}
							}
							else
							{
								text5 = text;
								text6 = num.ToString();
								text9 = num5.ToString();
								text11 = num7.ToString();
								text13 = num8.ToString();
								text14 = num9.ToString();
								text15 = num10.ToString();
							}
						}
						else
						{
							text5 = text;
							text6 = num.ToString();
							text9 = num5.ToString();
							text11 = num7.ToString();
							text13 = num8.ToString();
						}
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
		string text31 = this.currentInterface;
		if (text31 != null)
		{
			if (!(text31 == "Walls"))
			{
				if (!(text31 == "Floors"))
				{
					if (!(text31 == "Objects"))
					{
						if (!(text31 == "Agents"))
						{
							if (!(text31 == "Lights"))
							{
								if (text31 == "PatrolPoints")
								{
									this.tileNamePatrolPoint.text = text5;
									this.spawnChancePatrolPoint.text = text6;
									this.patrolNumPatrolPoint.text = text17;
									this.pointNumPatrolPoint.text = text18;
								}
							}
							else
							{
								this.tileNameLight.text = text5;
								this.spawnChanceLight.text = text6;
								this.lightSizeLight.text = text22;
								this.lightSizeMedXLight.text = text23;
								this.lightSizeMedYLight.text = text24;
								this.onlyFullLight.text = text25;
								this.onlyMedLight.text = text26;
							}
						}
						else
						{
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
						}
					}
					else
					{
						this.tileNameObject.text = text5;
						this.spawnChanceObject.text = text6;
						this.importantObject.text = text12;
						this.ownedByIDObject.text = text9;
						this.extraVarObject.text = text11;
						this.oneOfEachSceneObject.text = text19;
						this.directionObject.text = text20;
					}
				}
				else
				{
					this.tileNameFloor.text = text5;
					this.spawnChanceFloor.text = text6;
					this.ownedByIDFloor.text = text9;
					this.extraVarFloor.text = text11;
					this.multipleInChunkFloor.text = text13;
					this.prisonFloor.text = text14;
					this.layerFloor.text = text15;
				}
			}
			else
			{
				this.tileNameWall.text = text5;
				this.spawnChanceWall.text = text6;
				this.ownedByIDWall.text = text9;
				this.extraVarWall.text = text11;
				this.multipleInChunkWall.text = text13;
			}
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
		if (text3 != null)
		{
			if (!(text3 == "Walls"))
			{
				if (!(text3 == "Floors"))
				{
					if (!(text3 == "Objects"))
					{
						if (!(text3 == "Agents"))
						{
							if (!(text3 == "Lights"))
							{
								if (text3 == "PatrolPoints")
								{
									text2 = this.tileNamePatrolPoint.text;
								}
							}
							else
							{
								text2 = this.tileNameLight.text;
							}
						}
						else
						{
							text2 = this.tileNameAgent.text;
						}
					}
					else
					{
						text2 = this.tileNameObject.text;
					}
				}
				else
				{
					text2 = this.tileNameFloor.text;
				}
			}
			else
			{
				text2 = this.tileNameWall.text;
			}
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

	public bool CompareTiles(LevelEditorTile tile1, LevelEditorTile tile2)
	{
		return tile1.tileFilled == tile2.tileFilled && tile1.tileType == tile2.tileType && tile1.tileName == tile2.tileName && tile1.spawnChance == tile2.spawnChance && tile1.spawnChance2 == tile2.spawnChance2 && tile1.spawnChance3 == tile2.spawnChance3 && tile1.important == tile2.important && tile1.ownedByID == tile2.ownedByID && tile1.ownerID == tile2.ownerID && tile1.extraVar == tile2.extraVar && tile1.multipleInChunk == tile2.multipleInChunk && tile1.prison == tile2.prison && tile1.floorLayer == tile2.floorLayer && tile1.protectsProperty == tile2.protectsProperty && tile1.patrolNum == tile2.patrolNum && tile1.pointNum == tile2.pointNum && tile1.oneOfEachScene == tile2.oneOfEachScene && tile1.direction == tile2.direction && tile1.defaultGoal == tile2.defaultGoal && tile1.lightSize == tile2.lightSize && tile1.lightSizeMedX == tile2.lightSizeMedX && tile1.lightSizeMedY == tile2.lightSizeMedY && tile1.onlyFull == tile2.onlyFull && tile1.onlyMed == tile2.onlyMed && tile1.scenarioChunk == tile2.scenarioChunk && tile1.scenarioChoice == tile2.scenarioChoice;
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
		this.SaveData(true);
	}

	public void SaveData(bool saveToFile)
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
				this.LoadChunkData(list[i]);
				break;
			}
		}
	}

	public void PressedLoad()
	{
		this.loadingPrefab = false;
		this.CreateLoadList();
	}

	public void PressedLoadPrefab()
	{
		this.loadingPrefab = true;
		this.CreateLoadListPrefab();
	}

	public void PressedCancelLoad()
	{
		this.loadMenu.gameObject.SetActive(false);
	}

	public void PressedChunkButton(ButtonHelper myButtonHelper)
	{
		this.chunkShape = myButtonHelper.chunkData.shape;
		Debug.LogError("CHUNK SHAPE: " + this.chunkShape);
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
			this.LoadChunkData(chunkData);
		}
	}

	public void LoadChunkData(ChunkData data)
	{
		this.chunkName = data.chunkName;
		this.chunkShape = data.shape;
		this.chunkDescription = data.description;
		this.chunkNameField.text = this.chunkName;
		this.chunkDescriptionField.text = this.chunkDescription;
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
			int num = 480;
			int num2 = 15;
			int num3 = 0;
			int num4 = 0;
			int num5 = 480;
			int num6 = 15;
			int num7 = 0;
			int num8 = 0;
			if (this.chunkShape == 5)
			{
				num5 *= 2;
				num6 *= 2;
				num7 = -1;
				num8 = 1;
			}
			else if (this.chunkShape == 6)
			{
				num *= 2;
				num2 *= 2;
				num3 = -1;
				num4 = 1;
				num5 *= 2;
				num6 *= 2;
				num7 = -1;
				num8 = 1;
			}
			if (spawnerBasic3.spawnerType == "Wall" || spawnerBasic3.spawnerType == "Floor")
			{
				bool flag = true;
				bool flag2 = true;
				if (flag2)
				{
					spawnerBasic3.simplePosX = (spawnerBasic3.myPosX + (float)num) / (float)(num * 2) * (float)num2 + (float)num4;
					spawnerBasic3.simplePosY = (spawnerBasic3.myPosY + (float)num5) / (float)(num5 * 2) * (float)num6 + (float)num8;
				}
				if (flag)
				{
					spawnerBasic3.leftPos = (int)(spawnerBasic3.simplePosX - spawnerBasic3.myScaleX / 2f + 0.5f);
					spawnerBasic3.rightPos = (int)(spawnerBasic3.simplePosX + spawnerBasic3.myScaleX / 2f - 0.5f);
					spawnerBasic3.topPos = (int)(spawnerBasic3.simplePosY - spawnerBasic3.myScaleY / 2f + 0.5f);
					spawnerBasic3.bottomPos = (int)(spawnerBasic3.simplePosY + spawnerBasic3.myScaleY / 2f - 0.5f);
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
					spawnerBasic3.simplePosX = Mathf.Round((spawnerBasic3.myPosX + (float)num) / (float)(num * 2) * (float)num2 * 2f + (float)num3 + (float)(num4 * 2));
					spawnerBasic3.simplePosY = Mathf.Round((spawnerBasic3.myPosY + (float)num5) / (float)(num5 * 2) * (float)num6 * 2f + (float)num7 + (float)(num8 * 2));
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
		this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y + 0.1f, this.gc.playerAgent.tr.position.z);
	}

	public void ScrollS()
	{
		this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y - 0.1f, this.gc.playerAgent.tr.position.z);
	}

	public void ScrollE()
	{
		this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x + 0.1f, this.gc.playerAgent.tr.position.y, this.gc.playerAgent.tr.position.z);
	}

	public void ScrollW()
	{
		this.gc.playerAgent.tr.position = new Vector3(this.gc.playerAgent.tr.position.x - 0.1f, this.gc.playerAgent.tr.position.y, this.gc.playerAgent.tr.position.z);
	}

	public void ZoomOut()
	{
		this.gc.cameraScript.zoomLevel -= 0.1f;
	}

	public void ZoomIn()
	{
		this.gc.cameraScript.zoomLevel += 0.1f;
	}

	public void PressedPlayButton()
	{
		this.gc.levelEditing = false;
		this.gc.wasLevelEditing = true;
		this.gc.staticChunk = this.chunkName;
		this.SaveData(false);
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
		this.gc.wasLevelEditing = false;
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
		if (this.holdingLeftMouse)
		{
			this.LeftClickAction(tile);
		}
		else if (this.holdingRightMouse)
		{
			this.RightClickAction(tile);
		}
	}

	public LevelEditorTile GetTile()
	{
		LevelEditorTile levelEditorTile = null;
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
		if (this.mode == "Draw")
		{
			if (!myTile.tileFilled)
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
		else if (this.mode == "Select")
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
		if (this.mode == "Draw")
		{
			if (myTile.tileFilled)
			{
				myTile.tileFilled = false;
				myTile.tileMap.ClearTile((int)myTile.posX, (int)myTile.posY, 0);
			}
			myTile.tileMap.Build();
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
