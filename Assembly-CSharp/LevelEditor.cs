using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelEditor : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IEventSystemHandler
{
	private GameController gc;

	public GameObject levelEditorTile;

	public GameObject levelEditorTileAgentObject;

	public GameObject levelEditorTileFloorBottom;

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

	public bool holdingLeftMouse;

	public bool holdingRightMouse;

	public bool deselecting;

	public string mode;

	public string currentInterface;

	public bool showingOneLayer;

	private GameObject tileLayers;

	private GameObject wallTilesLayer;

	private GameObject floorTilesLayer;

	private GameObject floorTiles2Layer;

	private GameObject floorTiles3Layer;

	private GameObject objectTilesLayer;

	private GameObject agentTilesLayer;

	private GameObject lightTilesLayer;

	private GameObject patrolPointTilesLayer;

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

	private Text modeText;

	private Text interfaceTypeText;

	private Text drawSelectButtonText;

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

	private InputField importantAgent;

	private InputField ownerIDAgent;

	private InputField extraVarAgent;

	private InputField defaultGoalAgent;

	private InputField protectsPropertyAgent;

	private InputField patrolNumAgent;

	private InputField directionAgent;

	private InputField tileNameLight;

	private InputField spawnChanceLight;

	private InputField tileNamePatrolPoint;

	private InputField spawnChancePatrolPoint;

	private InputField patrolNumPatrolPoint;

	private InputField pointNumPatrolPoint;

	private void Awake()
	{
		this.gc = GameController.gameController;
		if (this.gc.levelEditing)
		{
			this.tileLayers = base.transform.Find("LevelEditorTiles").gameObject;
			this.wallTilesLayer = this.tileLayers.transform.Find("LevelEditorWallTiles").gameObject;
			this.floorTilesLayer = this.tileLayers.transform.Find("LevelEditorFloorTiles").gameObject;
			this.floorTiles2Layer = this.tileLayers.transform.Find("LevelEditorFloorTiles2").gameObject;
			this.floorTiles3Layer = this.tileLayers.transform.Find("LevelEditorFloorTiles3").gameObject;
			this.objectTilesLayer = this.tileLayers.transform.Find("LevelEditorObjectTiles").gameObject;
			this.agentTilesLayer = this.tileLayers.transform.Find("LevelEditorAgentTiles").gameObject;
			this.lightTilesLayer = this.tileLayers.transform.Find("LevelEditorLightTiles").gameObject;
			this.patrolPointTilesLayer = this.tileLayers.transform.Find("LevelEditorPatrolPointTiles").gameObject;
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
			this.drawSelectButtonText = base.transform.Find("OtherText").transform.Find("DrawSelectButton").transform.Find("Text").GetComponent<Text>();
			this.tileNameWall = this.wallInterface.transform.Find("TileNameWall").GetComponent<InputField>();
			this.spawnChanceWall = this.wallInterface.transform.Find("SpawnChanceWall").GetComponent<InputField>();
			this.ownedByIDWall = this.wallInterface.transform.Find("OwnedByIDWall").GetComponent<InputField>();
			this.extraVarWall = this.wallInterface.transform.Find("ExtraVarWall").GetComponent<InputField>();
			this.multipleInChunkWall = this.wallInterface.transform.Find("MultipleInChunkWall").GetComponent<InputField>();
			this.tileNameFloor = this.floorInterface.transform.Find("TileNameFloor").GetComponent<InputField>();
			this.spawnChanceFloor = this.floorInterface.transform.Find("SpawnChanceFloor").GetComponent<InputField>();
			this.ownedByIDFloor = this.floorInterface.transform.Find("OwnedByIDFloor").GetComponent<InputField>();
			this.extraVarFloor = this.floorInterface.transform.Find("ExtraVarFloor").GetComponent<InputField>();
			this.multipleInChunkFloor = this.floorInterface.transform.Find("MultipleInChunkFloor").GetComponent<InputField>();
			this.prisonFloor = this.floorInterface.transform.Find("PrisonFloor").GetComponent<InputField>();
			this.layerFloor = this.floorInterface.transform.Find("LayerFloor").GetComponent<InputField>();
			this.tileNameObject = this.objectInterface.transform.Find("TileNameObject").GetComponent<InputField>();
			this.spawnChanceObject = this.objectInterface.transform.Find("SpawnChanceObject").GetComponent<InputField>();
			this.importantObject = this.objectInterface.transform.Find("ImportantObject").GetComponent<InputField>();
			this.ownedByIDObject = this.objectInterface.transform.Find("OwnedByIDObject").GetComponent<InputField>();
			this.extraVarObject = this.objectInterface.transform.Find("ExtraVarObject").GetComponent<InputField>();
			this.directionObject = this.objectInterface.transform.Find("DirectionObject").GetComponent<InputField>();
			this.oneOfEachSceneObject = this.objectInterface.transform.Find("OneOfEachSceneObject").GetComponent<InputField>();
			this.tileNameAgent = this.agentInterface.transform.Find("TileNameAgent").GetComponent<InputField>();
			this.spawnChanceAgent = this.agentInterface.transform.Find("SpawnChanceAgent").GetComponent<InputField>();
			this.importantAgent = this.agentInterface.transform.Find("ImportantAgent").GetComponent<InputField>();
			this.ownerIDAgent = this.agentInterface.transform.Find("OwnerIDAgent").GetComponent<InputField>();
			this.extraVarAgent = this.agentInterface.transform.Find("ExtraVarAgent").GetComponent<InputField>();
			this.defaultGoalAgent = this.agentInterface.transform.Find("DefaultGoalAgent").GetComponent<InputField>();
			this.protectsPropertyAgent = this.agentInterface.transform.Find("ProtectsPropertyAgent").GetComponent<InputField>();
			this.patrolNumAgent = this.agentInterface.transform.Find("PatrolNumAgent").GetComponent<InputField>();
			this.directionAgent = this.agentInterface.transform.Find("DirectionAgent").GetComponent<InputField>();
			this.tileNameLight = this.lightInterface.transform.Find("TileNameLight").GetComponent<InputField>();
			this.spawnChanceLight = this.lightInterface.transform.Find("SpawnChanceLight").GetComponent<InputField>();
			this.tileNamePatrolPoint = this.patrolPointInterface.transform.Find("TileNamePatrolPoint").GetComponent<InputField>();
			this.spawnChancePatrolPoint = this.patrolPointInterface.transform.Find("SpawnChancePatrolPoint").GetComponent<InputField>();
			this.patrolNumPatrolPoint = this.patrolPointInterface.transform.Find("PatrolNumPatrolPoint").GetComponent<InputField>();
			this.pointNumPatrolPoint = this.patrolPointInterface.transform.Find("PointNumPatrolPoint").GetComponent<InputField>();
			this.CreateTileLayer("Walls");
			this.CreateTileLayer("Floors");
			this.CreateTileLayer("Floors2");
			this.CreateTileLayer("Floors3");
			this.CreateTileLayer("Objects");
			this.CreateTileLayer("Agents");
			this.CreateTileLayer("Lights");
			this.CreateTileLayer("PatrolPoints");
			this.ShowAllLayers();
			this.EnterDrawMode();
			this.PressedWallsButton();
			this.UpdateInterface(true);
		}
	}

	public void CreateTileLayer(string tileLayerName)
	{
		int num = 16;
		int num2 = 16;
		int num3 = -128;
		int num4 = 0;
		int num5 = 80;
		GameObject gameObject = this.levelEditorTile;
		Transform transform = null;
		if (tileLayerName == "Objects" || tileLayerName == "Agents")
		{
			num = 32;
			num2 = 32;
			num5 = 40;
			gameObject = this.levelEditorTileAgentObject;
		}
		else if (tileLayerName == "Floors")
		{
			gameObject = this.levelEditorTileFloorBottom;
		}
		switch (tileLayerName)
		{
		case "Walls":
			transform = this.wallTilesLayer.transform;
			break;
		case "Floors":
			transform = this.floorTilesLayer.transform;
			break;
		case "Floors2":
			transform = this.floorTiles2Layer.transform;
			break;
		case "Floors3":
			transform = this.floorTiles3Layer.transform;
			break;
		case "Objects":
			transform = this.objectTilesLayer.transform;
			break;
		case "Agents":
			transform = this.agentTilesLayer.transform;
			break;
		case "Lights":
			transform = this.lightTilesLayer.transform;
			break;
		case "PatrolPoints":
			transform = this.patrolPointTilesLayer.transform;
			break;
		}
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, transform);
				LevelEditorTile component = gameObject2.GetComponent<LevelEditorTile>();
				this.levelEditorTiles.Add(component);
				component.name = string.Concat(new object[]
				{
					"LevelEditor",
					tileLayerName,
					"Tile (",
					i + 1,
					".",
					j + 1,
					")"
				});
				string text = tileLayerName;
				switch (tileLayerName)
				{
				case "Walls":
					this.wallTiles.Add(component);
					break;
				case "Floors":
					this.floorTiles.Add(component);
					break;
				case "Floors2":
					this.floorTiles2.Add(component);
					text = "Floors";
					break;
				case "Floors3":
					this.floorTiles3.Add(component);
					text = "Floors";
					break;
				case "Objects":
					this.objectTiles.Add(component);
					break;
				case "Agents":
					this.agentTiles.Add(component);
					break;
				case "Lights":
					this.lightTiles.Add(component);
					break;
				case "PatrolPoints":
					this.patrolPointTiles.Add(component);
					break;
				}
				component.tileType = text;
				gameObject2.GetComponent<RectTransform>().localPosition = new Vector3((float)num3, (float)num4, 0f);
				num3 += num5;
				if (j == num - 1)
				{
					num3 = -128;
					num4 -= num5;
				}
			}
		}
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
		this.drawSelectButtonText.text = "Select";
		this.modeText.text = "Select";
	}

	public void EnterDrawMode()
	{
		this.ClearSelections(false);
		this.mode = "Draw";
		this.drawSelectButtonText.text = "Draw";
		this.modeText.text = "Draw";
	}

	public void ClearSelections(bool setDefaults)
	{
		while (this.selectedTiles.Count > 0)
		{
			this.selectedTiles[0].DeselectTile(false);
		}
		this.UpdateInterface(setDefaults);
	}

	public void CheckLayerWallTiles()
	{
		if (this.wallTilesLayer.activeSelf)
		{
			this.wallTilesLayer.SetActive(false);
		}
		else
		{
			this.wallTilesLayer.SetActive(true);
		}
	}

	public void DeactivateInterfaces()
	{
		this.wallInterface.SetActive(false);
		this.floorInterface.SetActive(false);
		this.objectInterface.SetActive(false);
		this.agentInterface.SetActive(false);
		this.lightInterface.SetActive(false);
		this.patrolPointInterface.SetActive(false);
		this.wallTilesLayer.GetComponent<CanvasGroup>().interactable = false;
		this.floorTilesLayer.GetComponent<CanvasGroup>().interactable = false;
		this.floorTiles2Layer.GetComponent<CanvasGroup>().interactable = false;
		this.floorTiles3Layer.GetComponent<CanvasGroup>().interactable = false;
		this.objectTilesLayer.GetComponent<CanvasGroup>().interactable = false;
		this.agentTilesLayer.GetComponent<CanvasGroup>().interactable = false;
		this.lightTilesLayer.GetComponent<CanvasGroup>().interactable = false;
		this.patrolPointTilesLayer.GetComponent<CanvasGroup>().interactable = false;
		this.wallTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = false;
		this.floorTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = false;
		this.floorTiles2Layer.GetComponent<CanvasGroup>().blocksRaycasts = false;
		this.floorTiles3Layer.GetComponent<CanvasGroup>().blocksRaycasts = false;
		this.objectTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = false;
		this.agentTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = false;
		this.lightTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = false;
		this.patrolPointTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = false;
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
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.wallInterface.SetActive(true);
		this.wallTilesLayer.GetComponent<CanvasGroup>().interactable = true;
		this.wallTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.wallsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloorsButton()
	{
		this.currentInterface = "Floors";
		this.interfaceTypeText.text = "Floors";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.floorTilesLayer.GetComponent<CanvasGroup>().interactable = true;
		this.floorTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.floorsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloors2Button()
	{
		this.currentInterface = "Floors";
		this.interfaceTypeText.text = "Floors";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.floorTiles2Layer.GetComponent<CanvasGroup>().interactable = true;
		this.floorTiles2Layer.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.floors2Button.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedFloors3Button()
	{
		this.currentInterface = "Floors";
		this.interfaceTypeText.text = "Floors";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.floorInterface.SetActive(true);
		this.floorTiles3Layer.GetComponent<CanvasGroup>().interactable = true;
		this.floorTiles3Layer.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.floors3Button.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedObjectsButton()
	{
		this.currentInterface = "Objects";
		this.interfaceTypeText.text = "Objects";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.objectInterface.SetActive(true);
		this.objectTilesLayer.GetComponent<CanvasGroup>().interactable = true;
		this.objectTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.objectsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedAgentsButton()
	{
		this.currentInterface = "Agents";
		this.interfaceTypeText.text = "Agents";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.agentInterface.SetActive(true);
		this.agentTilesLayer.GetComponent<CanvasGroup>().interactable = true;
		this.agentTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.agentsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedLightsButton()
	{
		this.currentInterface = "Lights";
		this.interfaceTypeText.text = "Lights";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.lightInterface.SetActive(true);
		this.lightTilesLayer.GetComponent<CanvasGroup>().interactable = true;
		this.lightTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.lightsButton.transform.Find("ButtonEdges").GetComponent<Image>().color = Color.white;
	}

	public void PressedPatrolPointsButton()
	{
		this.currentInterface = "PatrolPoints";
		this.interfaceTypeText.text = "PatrolPoints";
		this.DeactivateInterfaces();
		this.ClearSelections(true);
		this.patrolPointInterface.SetActive(true);
		this.patrolPointTilesLayer.GetComponent<CanvasGroup>().interactable = true;
		this.patrolPointTilesLayer.GetComponent<CanvasGroup>().blocksRaycasts = true;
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
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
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
		if (this.selectedTiles.Count == 0)
		{
			if (!setDefaults)
			{
				return;
			}
			string text20 = this.currentInterface;
			if (text20 != null)
			{
				if (!(text20 == "Walls"))
				{
					if (!(text20 == "Floors"))
					{
						if (!(text20 == "Objects"))
						{
							if (!(text20 == "Agents"))
							{
								if (!(text20 == "Lights"))
								{
									if (text20 == "PatrolPoints")
									{
										text5 = string.Empty;
										text6 = "100";
										text15 = "0";
										text16 = "0";
									}
								}
								else
								{
									text5 = string.Empty;
									text6 = "100";
								}
							}
							else
							{
								text5 = string.Empty;
								text6 = "100";
								text10 = "0";
								text8 = "0";
								text9 = "0";
								text19 = string.Empty;
								text14 = "0";
								text15 = "0";
								text18 = string.Empty;
							}
						}
						else
						{
							text5 = string.Empty;
							text6 = "100";
							text10 = "0";
							text7 = "0";
							text9 = "0";
							text17 = string.Empty;
							text18 = string.Empty;
						}
					}
					else
					{
						text5 = string.Empty;
						text6 = "100";
						text7 = "0";
						text9 = "0";
						text11 = "0";
						text12 = "0";
						text13 = "0";
					}
				}
				else
				{
					text5 = string.Empty;
					text6 = "100";
					text7 = "0";
					text9 = "0";
					text11 = "0";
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
					num2 = levelEditorTile.important;
					num3 = levelEditorTile.ownedByID;
					num4 = levelEditorTile.ownerID;
					num5 = levelEditorTile.extraVar;
					num6 = levelEditorTile.multipleInChunk;
					num7 = levelEditorTile.prison;
					num8 = levelEditorTile.layer;
					num9 = levelEditorTile.protectsProperty;
					num10 = levelEditorTile.patrolNum;
					num11 = levelEditorTile.pointNum;
					text2 = levelEditorTile.oneOfEachScene;
					text3 = levelEditorTile.direction;
					text4 = levelEditorTile.defaultGoal;
					string text21 = this.currentInterface;
					if (text21 != null)
					{
						if (!(text21 == "Walls"))
						{
							if (!(text21 == "Floors"))
							{
								if (!(text21 == "Objects"))
								{
									if (!(text21 == "Agents"))
									{
										if (!(text21 == "Lights"))
										{
											if (text21 == "PatrolPoints")
											{
												text5 = text;
												text6 = num.ToString();
												text15 = num10.ToString();
												text16 = num11.ToString();
											}
										}
										else
										{
											text5 = text;
											text6 = num.ToString();
										}
									}
									else
									{
										text5 = text;
										text6 = num.ToString();
										text10 = text10.ToString();
										text8 = num4.ToString();
										text9 = num5.ToString();
										text19 = text4;
										text14 = num9.ToString();
										text15 = num10.ToString();
										text18 = text3;
									}
								}
								else
								{
									text5 = text;
									text6 = num.ToString();
									text10 = text10.ToString();
									text7 = num3.ToString();
									text9 = num5.ToString();
									text17 = text2;
									text18 = text3;
								}
							}
							else
							{
								text5 = text;
								text6 = num.ToString();
								text7 = num3.ToString();
								text9 = num5.ToString();
								text11 = num6.ToString();
								text12 = num7.ToString();
								text13 = num8.ToString();
							}
						}
						else
						{
							text5 = text;
							text6 = num.ToString();
							text7 = num3.ToString();
							text9 = num5.ToString();
							text11 = num6.ToString();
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
					if (levelEditorTile.important != num2)
					{
						text10 = string.Empty;
					}
					if (levelEditorTile.ownedByID != num3)
					{
						text7 = string.Empty;
					}
					if (levelEditorTile.ownerID != num4)
					{
						text8 = string.Empty;
					}
					if (levelEditorTile.extraVar != num5)
					{
						text9 = string.Empty;
					}
					if (levelEditorTile.multipleInChunk != num6)
					{
						text11 = string.Empty;
					}
					if (levelEditorTile.prison != num7)
					{
						text12 = string.Empty;
					}
					if (levelEditorTile.layer != num8)
					{
						text13 = string.Empty;
					}
					if (levelEditorTile.protectsProperty != num9)
					{
						text14 = string.Empty;
					}
					if (levelEditorTile.patrolNum != num10)
					{
						text15 = string.Empty;
					}
					if (levelEditorTile.pointNum != num11)
					{
						text16 = string.Empty;
					}
					if (levelEditorTile.oneOfEachScene != text2)
					{
						text17 = string.Empty;
					}
					if (levelEditorTile.direction != text3)
					{
						text18 = string.Empty;
					}
					if (levelEditorTile.defaultGoal != text4)
					{
						text19 = string.Empty;
					}
				}
			}
		}
		string text22 = this.currentInterface;
		if (text22 != null)
		{
			if (!(text22 == "Walls"))
			{
				if (!(text22 == "Floors"))
				{
					if (!(text22 == "Objects"))
					{
						if (!(text22 == "Agents"))
						{
							if (!(text22 == "Lights"))
							{
								if (text22 == "PatrolPoints")
								{
									this.tileNamePatrolPoint.text = text5;
									this.spawnChancePatrolPoint.text = text6;
									this.patrolNumPatrolPoint.text = text15;
									this.pointNumPatrolPoint.text = text16;
								}
							}
							else
							{
								this.tileNameLight.text = text5;
								this.spawnChanceLight.text = text6;
							}
						}
						else
						{
							this.tileNameAgent.text = text5;
							this.spawnChanceAgent.text = text6;
							this.importantAgent.text = text10;
							this.ownerIDAgent.text = text8;
							this.extraVarAgent.text = text9;
							this.defaultGoalAgent.text = text19;
							this.protectsPropertyAgent.text = text14;
							this.patrolNumAgent.text = text15;
							this.directionObject.text = text18;
						}
					}
					else
					{
						this.tileNameObject.text = text5;
						this.spawnChanceObject.text = text6;
						this.importantObject.text = text10;
						this.ownedByIDObject.text = text7;
						this.extraVarObject.text = text9;
						this.oneOfEachSceneObject.text = text17;
						this.directionObject.text = text18;
					}
				}
				else
				{
					this.tileNameFloor.text = text5;
					this.spawnChanceFloor.text = text6;
					this.ownedByIDFloor.text = text7;
					this.extraVarFloor.text = text9;
					this.multipleInChunkFloor.text = text11;
					this.prisonFloor.text = text12;
					this.layerFloor.text = text13;
				}
			}
			else
			{
				this.tileNameWall.text = text5;
				this.spawnChanceWall.text = text6;
				this.ownedByIDWall.text = text7;
				this.extraVarWall.text = text9;
				this.multipleInChunkWall.text = text11;
			}
		}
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
		foreach (LevelEditorTile levelEditorTile in this.selectedTiles)
		{
			if (text2 != string.Empty)
			{
				levelEditorTile.tileName = text;
			}
			levelEditorTile.SetTileImage();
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

	public void SetLayer()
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
				levelEditorTile.layer = num;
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

	public void PressedSave()
	{
		foreach (LevelEditorTile levelEditorTile in this.levelEditorTiles)
		{
			SpawnerBasic spawnerBasic = new SpawnerBasic();
			if (levelEditorTile.tileName != string.Empty)
			{
				spawnerBasic.spawnChance = levelEditorTile.spawnChance;
				if (levelEditorTile.important == 1)
				{
					spawnerBasic.important = true;
				}
				else
				{
					spawnerBasic.important = false;
				}
				spawnerBasic.ownerID = levelEditorTile.ownerID;
				spawnerBasic.ownedByID = levelEditorTile.ownedByID;
				spawnerBasic.extraVar = levelEditorTile.extraVar;
				spawnerBasic.multipleInChunk = levelEditorTile.multipleInChunk;
				spawnerBasic.oneOfEachScene = levelEditorTile.oneOfEachScene;
				string tileType = levelEditorTile.tileType;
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
											spawnerBasic.spawnerType = "PatrolPoint";
										}
									}
									else
									{
										spawnerBasic.spawnerType = "Light";
									}
								}
								else
								{
									spawnerBasic.spawnerType = "Agent";
								}
							}
							else
							{
								spawnerBasic.spawnerType = "Object";
							}
						}
						else
						{
							spawnerBasic.spawnerType = "Floor";
						}
					}
					else
					{
						spawnerBasic.spawnerType = "Wall";
					}
				}
			}
		}
	}

	public void PressedLoad()
	{
	}

	public void SelectAll(LevelEditorTile selectedTile)
	{
		List<LevelEditorTile> list = null;
		string text = this.currentInterface;
		if (text != null)
		{
			if (!(text == "Walls"))
			{
				if (!(text == "Floors"))
				{
					if (!(text == "Objects"))
					{
						if (!(text == "Agents"))
						{
							if (!(text == "Lights"))
							{
								if (text == "PatrolPoints")
								{
									list = this.patrolPointTiles;
								}
							}
							else
							{
								list = this.lightTiles;
							}
						}
						else
						{
							list = this.agentTiles;
						}
					}
					else
					{
						list = this.objectTiles;
					}
				}
				else if (this.floorTilesLayer.GetComponent<CanvasGroup>().interactable)
				{
					list = this.floorTiles;
				}
				else if (this.floorTiles2Layer.GetComponent<CanvasGroup>().interactable)
				{
					list = this.floorTiles2;
				}
				else if (this.floorTiles3Layer.GetComponent<CanvasGroup>().interactable)
				{
					list = this.floorTiles3;
				}
			}
			else
			{
				list = this.wallTiles;
			}
		}
		foreach (LevelEditorTile levelEditorTile in list)
		{
			if (levelEditorTile.tileName == selectedTile.tileName)
			{
				if (!this.selectedTiles.Contains(levelEditorTile) && !this.deselecting)
				{
					levelEditorTile.SelectTile(false);
				}
				else if (this.deselecting)
				{
					levelEditorTile.DeselectTile(false);
				}
			}
		}
		this.UpdateInterface(false);
	}

	public void ShowOneLayer()
	{
		this.showingOneLayer = true;
		this.wallTilesLayer.GetComponent<CanvasGroup>().alpha = 0f;
		this.floorTilesLayer.GetComponent<CanvasGroup>().alpha = 0f;
		this.floorTiles2Layer.GetComponent<CanvasGroup>().alpha = 0f;
		this.floorTiles3Layer.GetComponent<CanvasGroup>().alpha = 0f;
		this.objectTilesLayer.GetComponent<CanvasGroup>().alpha = 0f;
		this.agentTilesLayer.GetComponent<CanvasGroup>().alpha = 0f;
		this.lightTilesLayer.GetComponent<CanvasGroup>().alpha = 0f;
		this.patrolPointTilesLayer.GetComponent<CanvasGroup>().alpha = 0f;
		string text = this.currentInterface;
		if (text != null)
		{
			if (!(text == "Walls"))
			{
				if (!(text == "Floors"))
				{
					if (!(text == "Objects"))
					{
						if (!(text == "Agents"))
						{
							if (!(text == "Lights"))
							{
								if (text == "PatrolPoints")
								{
									this.lightTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
								}
							}
							else
							{
								this.lightTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
							}
						}
						else
						{
							this.agentTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
						}
					}
					else
					{
						this.objectTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
					}
				}
				else if (this.floorTilesLayer.GetComponent<CanvasGroup>().interactable)
				{
					this.floorTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
				}
				else if (this.floorTiles2Layer.GetComponent<CanvasGroup>().interactable)
				{
					this.floorTiles2Layer.GetComponent<CanvasGroup>().alpha = 1f;
				}
				else if (this.floorTiles3Layer.GetComponent<CanvasGroup>().interactable)
				{
					this.floorTiles3Layer.GetComponent<CanvasGroup>().alpha = 1f;
				}
			}
			else
			{
				this.wallTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
			}
		}
	}

	public void ShowAllLayers()
	{
		this.showingOneLayer = false;
		this.wallTilesLayer.GetComponent<CanvasGroup>().alpha = 0.5f;
		this.floorTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
		this.floorTiles2Layer.GetComponent<CanvasGroup>().alpha = 0.5f;
		this.floorTiles3Layer.GetComponent<CanvasGroup>().alpha = 0.5f;
		this.objectTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
		this.agentTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
		this.lightTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
		this.patrolPointTilesLayer.GetComponent<CanvasGroup>().alpha = 1f;
	}

	public void ScrollN()
	{
		this.tileLayers.transform.localPosition = new Vector2(this.tileLayers.transform.localPosition.x, this.tileLayers.transform.localPosition.y + 200f);
	}

	public void ScrollS()
	{
		this.tileLayers.transform.localPosition = new Vector2(this.tileLayers.transform.localPosition.x, this.tileLayers.transform.localPosition.y - 200f);
	}

	public void ScrollE()
	{
		this.tileLayers.transform.localPosition = new Vector2(this.tileLayers.transform.localPosition.x + 200f, this.tileLayers.transform.localPosition.y);
	}

	public void ScrollW()
	{
		this.tileLayers.transform.localPosition = new Vector2(this.tileLayers.transform.localPosition.x - 200f, this.tileLayers.transform.localPosition.y);
	}

	public void ZoomOut()
	{
		this.tileLayers.transform.localScale = new Vector3(this.tileLayers.transform.localScale.x + 0.3f, this.tileLayers.transform.localScale.y + 0.3f, 1f);
	}

	public void ZoomIn()
	{
		this.tileLayers.transform.localScale = new Vector3(this.tileLayers.transform.localScale.x - 0.3f, this.tileLayers.transform.localScale.y - 0.3f, 1f);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			this.SwitchDrawSelect();
		}
		if (!this.showingOneLayer)
		{
			if (Input.GetKey(KeyCode.LeftShift))
			{
				this.ShowOneLayer();
			}
		}
		else if (!Input.GetKey(KeyCode.LeftShift))
		{
			this.ShowAllLayers();
		}
		if (Input.GetKeyDown(KeyCode.A))
		{
			this.ScrollW();
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			this.ScrollE();
		}
		if (Input.GetKeyDown(KeyCode.W))
		{
			this.ScrollN();
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			this.ScrollS();
		}
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			this.ZoomOut();
		}
		if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			this.ZoomIn();
		}
	}
}
