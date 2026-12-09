using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelEditorTileOld : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	private GameController gc;

	private GameResources gr;

	public Image icon;

	private Image selectionBox;

	public Image selectionIcon;

	private Text text1;

	private Text text2;

	private LevelEditor levelEditor;

	public bool tileFilled;

	public string tileType;

	public string tileTypeSpecific;

	public float posX;

	public float posY;

	public int totalNum;

	public string tileName;

	public int spawnChance;

	public int important;

	public int ownedByID;

	public int ownerID;

	public int extraVar;

	public int multipleInChunk;

	public int prison;

	public int floorLayer;

	public int protectsProperty;

	public int patrolNum;

	public int pointNum;

	public string oneOfEachScene;

	public string direction;

	public string defaultGoal;

	public int lightSize;

	public int lightSizeMedX;

	public int lightSizeMedY;

	public int onlyFull;

	public int onlyMed;

	public string scenarioChunk;

	public string scenarioChoice;

	public int groupNum;

	public Sprite clear;

	public Sprite genericObject;

	public Sprite bottomBox;

	public Sprite wallNormal;

	public Sprite wallWood;

	public Sprite wallSteel;

	public Sprite wallBorder;

	public Sprite wallGlass;

	public Sprite wallHedge;

	public Sprite wallBars;

	public Sprite wallBarbedWire;

	public Sprite floorBathhouse;

	public Sprite floorBathroomTile;

	public Sprite floorBlueRug;

	public Sprite floorDarkBlueRug;

	public Sprite floorRedRug;

	public Sprite floorGreenRug;

	public Sprite floorPurpleRug;

	public Sprite floorBrickIndoor;

	public Sprite floorCanal;

	public Sprite floorCave;

	public Sprite floorCheckerboard;

	public Sprite floorCheckerboard2;

	public Sprite floorCityPark;

	public Sprite floorCleanTiles;

	public Sprite floorConveyorBelt;

	public Sprite floorConveyorBeltMall;

	public Sprite floorDanceFloor;

	public Sprite floorDirt;

	public Sprite floorDirtyTiles;

	public Sprite floorDrugDen;

	public Sprite floorElectronicPlates;

	public Sprite floorFacility;

	public Sprite floorFactory;

	public Sprite floorGym;

	public Sprite floorHideout;

	public Sprite floorHole;

	public Sprite floorHospital;

	public Sprite floorIceRink;

	public Sprite floorMall;

	public Sprite floorMetal;

	public Sprite floorMetalPlates;

	public Sprite floorMuted;

	public Sprite floorOffice;

	public Sprite floorOffice2;

	public Sprite floorPool;

	public Sprite floorPosh;

	public Sprite floorPrison;

	public Sprite floorSmallTiles;

	public Sprite floorSolidPlates;

	public Sprite floorWood;

	public Sprite floorWoodClean;

	public Sprite floorWoodSlats;

	public Sprite floorBridge;

	public Sprite floorFlamePit;

	public Sprite floorWater;

	public Sprite floorIce;

	public Sprite floorClear;

	public Sprite floorClear2;

	public Sprite lightSprite;

	public Sprite patrolPointSprite;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.icon = base.GetComponent<Image>();
		this.levelEditor = this.gc.levelEditor;
	}

	public void OnPointerDown(PointerEventData data)
	{
		LevelEditorTile tile = this.GetTile();
		if (data.button == PointerEventData.InputButton.Left)
		{
			if (this.levelEditor.mode == "Select" && this.levelEditor.selectedTiles.Contains(tile))
			{
				this.levelEditor.deselecting = true;
			}
			else
			{
				this.levelEditor.deselecting = false;
			}
			if (this.levelEditor.mode == "Select" && Input.GetKey(KeyCode.LeftControl))
			{
				this.levelEditor.SelectAll(tile);
			}
			else
			{
				this.levelEditor.holdingLeftMouse = true;
			}
		}
		else if (data.button == PointerEventData.InputButton.Right)
		{
			this.levelEditor.holdingRightMouse = true;
		}
	}

	public void OnPointerUp(PointerEventData data)
	{
		if (data.button == PointerEventData.InputButton.Left)
		{
			this.levelEditor.holdingLeftMouse = false;
		}
		else if (data.button == PointerEventData.InputButton.Right)
		{
			this.levelEditor.holdingRightMouse = false;
		}
	}

	public void OnPointerEnter(PointerEventData data)
	{
		LevelEditorTile tile = this.GetTile();
		if (!this.levelEditor.holdingLeftMouse)
		{
			if (this.levelEditor.holdingRightMouse)
			{
			}
		}
	}

	public void OnPointerExit(PointerEventData data)
	{
	}

	public LevelEditorTile GetTile()
	{
		LevelEditorTile levelEditorTile = null;
		string currentLayer = this.levelEditor.currentLayer;
		switch (currentLayer)
		{
		case "Walls":
			levelEditorTile = this.levelEditor.wallTiles[this.totalNum];
			break;
		case "Floors":
			levelEditorTile = this.levelEditor.floorTiles[this.totalNum];
			break;
		case "Floors2":
			levelEditorTile = this.levelEditor.floorTiles2[this.totalNum];
			break;
		case "Floors3":
			levelEditorTile = this.levelEditor.floorTiles3[this.totalNum];
			break;
		case "Objects":
			levelEditorTile = this.levelEditor.objectTiles[this.totalNum];
			break;
		case "Agents":
			levelEditorTile = this.levelEditor.agentTiles[this.totalNum];
			break;
		case "Lights":
			levelEditorTile = this.levelEditor.lightTiles[this.totalNum];
			break;
		case "PatrolPoints":
			levelEditorTile = this.levelEditor.patrolPointTiles[this.totalNum];
			break;
		}
		return levelEditorTile;
	}

	public void LeftClickAction()
	{
		if (this.levelEditor.mode == "Draw")
		{
			if (!this.tileFilled)
			{
				this.tileFilled = true;
				base.gameObject.SetActive(true);
				this.levelEditor.SetTileName();
				this.levelEditor.SetSpawnChance();
				this.levelEditor.SetOwnedByID();
				this.levelEditor.SetOwnerID();
				this.levelEditor.SetExtraVar();
				this.levelEditor.SetImportant();
				this.levelEditor.SetDirection();
				this.levelEditor.SetOneOfEachScene();
				this.levelEditor.SetMultipleInChunk();
				this.levelEditor.SetPrison();
				this.levelEditor.SetFloorLayer();
				this.levelEditor.SetPatrolNum();
				this.levelEditor.SetPointNum();
				this.levelEditor.SetDefaultGoal();
				this.levelEditor.SetProtectsProperty();
				this.levelEditor.SetLightSize();
				this.levelEditor.SetLightSizeMedX();
				this.levelEditor.SetLightSizeMedY();
				this.levelEditor.SetOnlyFull();
				this.levelEditor.SetOnlyMed();
				this.levelEditor.SetScenarioChunk();
				this.levelEditor.SetScenarioChoice();
			}
		}
		else if (this.levelEditor.mode == "Select")
		{
		}
	}

	public void RightClickAction()
	{
		LevelEditorTile tile = this.GetTile();
		if (this.levelEditor.mode == "Draw")
		{
			if (this.tileFilled)
			{
				this.tileFilled = false;
				if (this.tileTypeSpecific != "Floors")
				{
					base.gameObject.SetActive(false);
					this.icon.sprite = this.clear;
				}
				else
				{
					this.icon.sprite = this.bottomBox;
				}
			}
		}
		else if (this.levelEditor.mode == "Select")
		{
			this.levelEditor.ClearSelections(false);
		}
	}

	public void SelectTile(bool doInterfaceUpdate)
	{
		if (this.tileFilled)
		{
			this.selectionIcon.gameObject.SetActive(true);
			if (doInterfaceUpdate)
			{
				this.levelEditor.UpdateInterface(false);
			}
		}
	}

	public void DeselectTile(bool doInterfaceUpdate)
	{
		if (this.tileFilled)
		{
			this.selectionIcon.gameObject.SetActive(false);
			if (doInterfaceUpdate)
			{
				this.levelEditor.UpdateInterface(false);
			}
		}
	}

	public void SetTileImage()
	{
		string text = this.tileType;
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
									this.icon.sprite = this.patrolPointSprite;
								}
							}
							else
							{
								this.icon.sprite = this.lightSprite;
							}
						}
						else
						{
							try
							{
								this.icon.sprite = this.gr.bodyDic[this.tileName + "S"];
							}
							catch
							{
								this.icon.sprite = this.genericObject;
							}
						}
					}
					else
					{
						try
						{
							this.icon.sprite = this.gr.objectDic[this.tileName];
						}
						catch
						{
							this.icon.sprite = this.genericObject;
						}
					}
				}
				else
				{
					string text2 = this.tileName;
					switch (text2)
					{
					case "Normal":
						this.icon.sprite = this.floorWood;
						goto IL_0B5A;
					case "SpawnerFloor":
						this.icon.sprite = this.floorWood;
						goto IL_0B5A;
					case "MetalFloor":
						this.icon.sprite = this.floorMetal;
						goto IL_0B5A;
					case "GreyTile":
						goto IL_0B5A;
					case "PurpleRug":
						this.icon.sprite = this.floorPurpleRug;
						goto IL_0B5A;
					case "BlueRug":
						this.icon.sprite = this.floorBlueRug;
						goto IL_0B5A;
					case "DarkBlueRug":
						this.icon.sprite = this.floorDarkBlueRug;
						goto IL_0B5A;
					case "GreenRug":
						this.icon.sprite = this.floorGreenRug;
						goto IL_0B5A;
					case "RedRug":
						this.icon.sprite = this.floorRedRug;
						goto IL_0B5A;
					case "BathroomTile":
						this.icon.sprite = this.floorBathroomTile;
						goto IL_0B5A;
					case "Checkerboard":
						this.icon.sprite = this.floorCheckerboard;
						goto IL_0B5A;
					case "Checkerboard2":
						this.icon.sprite = this.floorCheckerboard2;
						goto IL_0B5A;
					case "OfficeFloor":
						this.icon.sprite = this.floorOffice2;
						goto IL_0B5A;
					case "CasinoFloor":
						this.icon.sprite = this.floorOffice;
						goto IL_0B5A;
					case "HideoutFloor":
						this.icon.sprite = this.floorHideout;
						goto IL_0B5A;
					case "BankFloor":
						this.icon.sprite = this.floorHideout;
						goto IL_0B5A;
					case "HospitalFloor":
						this.icon.sprite = this.floorHospital;
						goto IL_0B5A;
					case "ArmoryFloor":
						this.icon.sprite = this.floorHideout;
						goto IL_0B5A;
					case "PoliceStationFloor":
						this.icon.sprite = this.floorHideout;
						goto IL_0B5A;
					case "FactoryFloor":
						this.icon.sprite = this.floorFactory;
						goto IL_0B5A;
					case "DrugDenFloor":
						this.icon.sprite = this.floorDrugDen;
						goto IL_0B5A;
					case "PrisonFloor":
						this.icon.sprite = this.floorPrison;
						goto IL_0B5A;
					case "CaveFloor":
						this.icon.sprite = this.floorCave;
						goto IL_0B5A;
					case "DirtFloor":
						this.icon.sprite = this.floorDirt;
						goto IL_0B5A;
					case "Bathhouse":
						this.icon.sprite = this.floorBathhouse;
						goto IL_0B5A;
					case "DanceFloor":
						this.icon.sprite = this.floorDanceFloor;
						goto IL_0B5A;
					case "Gym":
						this.icon.sprite = this.floorGym;
						goto IL_0B5A;
					case "Mall":
						this.icon.sprite = this.floorMall;
						goto IL_0B5A;
					case "Posh":
						this.icon.sprite = this.floorPosh;
						goto IL_0B5A;
					case "WoodClean":
						this.icon.sprite = this.floorWoodClean;
						goto IL_0B5A;
					case "WoodSlats":
						this.icon.sprite = this.floorWoodSlats;
						goto IL_0B5A;
					case "Bridge":
						this.icon.sprite = this.floorBridge;
						goto IL_0B5A;
					case "IceRink":
						this.icon.sprite = this.floorIceRink;
						goto IL_0B5A;
					case "Pool":
						this.icon.sprite = this.floorPool;
						goto IL_0B5A;
					case "Canal":
						this.icon.sprite = this.floorCanal;
						goto IL_0B5A;
					case "CityParkFloor":
						this.icon.sprite = this.floorCityPark;
						goto IL_0B5A;
					case "CleanTiles":
						this.icon.sprite = this.floorCleanTiles;
						goto IL_0B5A;
					case "DirtyTiles":
						this.icon.sprite = this.floorDirtyTiles;
						goto IL_0B5A;
					case "DanceFloorRaised":
						this.icon.sprite = this.floorDanceFloor;
						goto IL_0B5A;
					case "CleanTilesRaised":
						this.icon.sprite = this.floorCleanTiles;
						goto IL_0B5A;
					case "SmallTiles":
						this.icon.sprite = this.floorSmallTiles;
						goto IL_0B5A;
					case "ElectronicPlates":
						this.icon.sprite = this.floorElectronicPlates;
						goto IL_0B5A;
					case "SolidPlates":
						this.icon.sprite = this.floorSolidPlates;
						goto IL_0B5A;
					case "Facility":
						this.icon.sprite = this.floorFacility;
						goto IL_0B5A;
					case "MetalPlates":
						this.icon.sprite = this.floorMetalPlates;
						goto IL_0B5A;
					case "Muted":
						this.icon.sprite = this.floorMuted;
						goto IL_0B5A;
					case "Hole":
						this.icon.sprite = this.floorHole;
						goto IL_0B5A;
					case "FlamePit":
						this.icon.sprite = this.floorFlamePit;
						goto IL_0B5A;
					case "ConveyorBelt":
						this.icon.sprite = this.floorConveyorBelt;
						goto IL_0B5A;
					case "Water":
						this.icon.sprite = this.floorWater;
						goto IL_0B5A;
					case "Ice":
						this.icon.sprite = this.floorIce;
						goto IL_0B5A;
					case "ArenaFloor":
						goto IL_0B5A;
					case "BrickIndoor":
						this.icon.sprite = this.floorBrickIndoor;
						goto IL_0B5A;
					case "ClearFloor":
						this.icon.sprite = this.floorClear;
						goto IL_0B5A;
					case "ClearFloor2":
						this.icon.sprite = this.floorClear2;
						goto IL_0B5A;
					}
					this.icon.sprite = this.genericObject;
					IL_0B5A:;
				}
			}
			else
			{
				string text3 = this.tileName;
				switch (text3)
				{
				case "WallNormal":
					this.icon.sprite = this.wallNormal;
					goto IL_02C0;
				case "WallsNormal":
					this.icon.sprite = this.wallNormal;
					goto IL_02C0;
				case "WallWood":
					this.icon.sprite = this.wallWood;
					goto IL_02C0;
				case "WallsWood":
					this.icon.sprite = this.wallWood;
					goto IL_02C0;
				case "WallSteel":
					this.icon.sprite = this.wallSteel;
					goto IL_02C0;
				case "WallsSteel":
					this.icon.sprite = this.wallSteel;
					goto IL_02C0;
				case "WallBorder":
					this.icon.sprite = this.wallBorder;
					goto IL_02C0;
				case "WallsBorder":
					this.icon.sprite = this.wallBorder;
					goto IL_02C0;
				case "WallGlass":
					this.icon.sprite = this.wallGlass;
					goto IL_02C0;
				case "WallsGlass":
					this.icon.sprite = this.wallGlass;
					goto IL_02C0;
				case "Hedge":
					this.icon.sprite = this.wallHedge;
					goto IL_02C0;
				case "Bars":
					this.icon.sprite = this.wallBars;
					goto IL_02C0;
				case "BarbedWire":
					this.icon.sprite = this.wallBarbedWire;
					goto IL_02C0;
				}
				this.icon.sprite = this.genericObject;
				IL_02C0:;
			}
		}
	}
}
