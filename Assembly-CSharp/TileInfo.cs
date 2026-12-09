using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class TileInfo : MonoBehaviour
{
	private GameController gc;

	public TileData[,] tileArray;

	public List<PrisonBroken> prisonsBroken = new List<PrisonBroken>();

	public LoadLevel loadLevel;

	public tk2dTileMap tilemapWalls;

	public tk2dTileMap tilemapWallTops;

	public tk2dTileMap tilemapFloors;

	public tk2dTileMap tilemapFloors2;

	public tk2dTileMap tilemapFloors3;

	public tk2dTileMap tilemapFloors4;

	public tk2dTileMap tilemapLiquid;

	public tk2dTileMap tilemapShadows;

	public tk2dTileMap tilemapOutsideW;

	public tk2dTileMap tilemapOutsideE;

	public tk2dTileMap tilemapOverlays;

	public TileLogic tileLogic;

	private bool dynamicWallTops = true;

	public Sprite LightObstacleNearDoor;

	public bool wallsDirtied;

	public int numWallsDirtied;

	private Collider2D[] hitsAlloc;

	private Collider2D[] hitsAlloc2;

	public List<Vector2> destroyedWalls = new List<Vector2>();

	public List<Vector2> lakeTiles = new List<Vector2>();

	public List<Vector2> changedLakeColorTiles = new List<Vector2>();

	public List<byte> changedLakeColor = new List<byte>();

	public List<Vector2> oilTiles = new List<Vector2>();

	public List<Vector2> waterTiles = new List<Vector2>();

	public List<Vector2> doorPositions = new List<Vector2>();

	public List<Vector2> windowPositionsNS = new List<Vector2>();

	public List<Vector2> windowPositionsEW = new List<Vector2>();

	public List<string> simpleObjects = new List<string>();

	public List<Vector2> simpleObjectPositions = new List<Vector2>();

	private List<TileData> conveyorBeltList = new List<TileData>();

	private int conveyorBeltPosition;

	private bool justSetWallTop;

	public List<string> doorLightObstacles;

	private int origX;

	private int origY;

	private bool justSettingUpWindow;

	public bool cantRegen;

	public List<int> lightsOffList;

	public float lakeN;

	public float lakeS;

	public float lakeE;

	public float lakeW;

	public int lakeNTile;

	public int lakeSTile;

	public int lakeETile;

	public int lakeWTile;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.loadLevel = base.GetComponent<LoadLevel>();
		this.tileArray = new TileData[this.loadLevel.levelSizeAxis * 16, this.loadLevel.levelSizeAxis * 16];
		for (int i = 0; i < this.loadLevel.levelSizeAxis * 16; i++)
		{
			for (int j = 0; j < this.loadLevel.levelSizeAxis * 16; j++)
			{
				this.tileArray[i, j] = new TileData();
			}
		}
		this.tilemapWalls = GameObject.Find("TileMapWalls").GetComponent<tk2dTileMap>();
		this.tilemapWallTops = GameObject.Find("TileMapWallTops").GetComponent<tk2dTileMap>();
		this.tilemapFloors = GameObject.Find("TileMapFloors").GetComponent<tk2dTileMap>();
		this.tilemapFloors2 = GameObject.Find("TileMapFloors2").GetComponent<tk2dTileMap>();
		this.tilemapFloors3 = GameObject.Find("TileMapFloors3").GetComponent<tk2dTileMap>();
		this.tilemapFloors4 = GameObject.Find("TileMapFloors4").GetComponent<tk2dTileMap>();
		this.tilemapLiquid = GameObject.Find("TileMapLiquid").GetComponent<tk2dTileMap>();
		this.tilemapShadows = GameObject.Find("TileMapShadows").GetComponent<tk2dTileMap>();
		this.tilemapOutsideW = GameObject.Find("TileMapOutsideW").GetComponent<tk2dTileMap>();
		this.tilemapOutsideE = GameObject.Find("TileMapOutsideE").GetComponent<tk2dTileMap>();
		this.tilemapOverlays = GameObject.Find("TileMapOverlays").GetComponent<tk2dTileMap>();
		this.tileLogic = this.gc.GetComponent<TileLogic>();
		this.hitsAlloc = new Collider2D[100];
		this.hitsAlloc2 = new Collider2D[100];
	}

	private void Start()
	{
		base.StartCoroutine(this.StartConveyorBelts());
	}

	public void SetupWallTiles()
	{
		for (int i = 1; i < this.loadLevel.levelSizeAxis * 16 - 1; i++)
		{
			for (int j = 1; j < this.loadLevel.levelSizeAxis * 16 - 1; j++)
			{
				if (this.WallExist(i, j))
				{
					this.SetupWallTile(i, j, string.Empty);
				}
				else if (this.tileArray[i, j].wallMaterial == "Door" || this.tileArray[i, j].wallMaterial == "Window")
				{
					this.SetupWallTile(i, j, string.Empty);
				}
				else if (this.tileArray[i, j].wallMaterial == "Bars" || this.tileArray[i, j].wallMaterial == "BarbedWire")
				{
					GameObject gameObject = null;
					if (this.tileArray[i, j].wallMaterial == "Bars")
					{
						gameObject = this.loadLevel.barsPrefab;
					}
					else if (this.tileArray[i, j].wallMaterial == "BarbedWire")
					{
						gameObject = this.loadLevel.barbedWirePrefab;
					}
					Vector2 vector = new Vector2(this.tilemapWalls.GetTilePosition(i, j).x + 0.32f, this.tilemapWalls.GetTilePosition(i, j).y + 0.32f);
					GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, base.transform.rotation);
					gameObject2.transform.parent = this.gc.wallsNest.transform;
					gameObject2.name = string.Concat(new object[] { "(", i, ".", j, ") ", gameObject.name });
					ObjectReal component = gameObject2.GetComponent<ObjectReal>();
					if (this.tileArray[i, j].wallMaterial.Contains("Bars"))
					{
						component.NetworkobjectName = "Bars";
					}
					else if (this.tileArray[i, j].wallMaterial.Contains("BarbedWire"))
					{
						component.NetworkobjectName = "BarbedWire";
					}
					component.Networkowner = this.tileArray[i, j].barsOwner;
					component.NetworkstartingChunk = this.tileArray[i, j].chunkID;
				}
			}
		}
	}

	public void SetupFloorTiles()
	{
		for (int i = 1; i < this.loadLevel.levelSizeAxis * 16 - 1; i++)
		{
			for (int j = 1; j < this.loadLevel.levelSizeAxis * 16 - 1; j++)
			{
				if (this.FloorExist(i, j, 0))
				{
					this.SetupFloorTile(i, j, 0);
				}
				if (this.FloorExist(i, j, 3))
				{
					this.SetupFloorTile(i, j, 3);
				}
				if (this.FloorExist(i, j, 4))
				{
					this.SetupFloorTile(i, j, 4);
				}
			}
		}
		this.SetupOrganicTiles();
	}

	public void SetupOrganicTiles()
	{
		for (int i = 0; i < 5; i++)
		{
			for (int j = 1; j < this.loadLevel.levelSizeAxis * 16 - 1; j++)
			{
				for (int k = 1; k < this.loadLevel.levelSizeAxis * 16 - 1; k++)
				{
					if (this.tileArray[j, k].organic)
					{
						int tile = this.tilemapFloors4.GetTile(j, k, 0);
						int floorMaterialOffset = this.tileArray[j, k].floorMaterialOffset4;
						if (tile == floorMaterialOffset)
						{
							this.tileArray[j, k].lake = false;
							this.tileArray[j, k].water = false;
							this.tileArray[j, k].ice = false;
							this.tileArray[j, k].organic = false;
							this.tilemapFloors4.SetTile(j, k, 0, -1);
						}
						if (tile == floorMaterialOffset + 1 || tile == floorMaterialOffset + 2 || tile == floorMaterialOffset + 4 || tile == floorMaterialOffset + 8)
						{
							this.tileArray[j, k].lake = false;
							this.tileArray[j, k].water = false;
							this.tileArray[j, k].ice = false;
							this.tileArray[j, k].organic = false;
							this.tilemapFloors4.SetTile(j, k, 0, -1);
							if (this.tileArray[j, k + 1].organic)
							{
								this.SetupFloorTile(j, k + 1, 4);
							}
							if (this.tileArray[j + 1, k + 1].organic)
							{
								this.SetupFloorTile(j + 1, k + 1, 4);
							}
							if (this.tileArray[j + 1, k].organic)
							{
								this.SetupFloorTile(j + 1, k, 4);
							}
							if (this.tileArray[j + 1, k - 1].organic)
							{
								this.SetupFloorTile(j + 1, k - 1, 4);
							}
							if (this.tileArray[j, k - 1].organic)
							{
								this.SetupFloorTile(j, k - 1, 4);
							}
							if (this.tileArray[j - 1, k - 1].organic)
							{
								this.SetupFloorTile(j - 1, k - 1, 4);
							}
							if (this.tileArray[j - 1, k].organic)
							{
								this.SetupFloorTile(j - 1, k, 4);
							}
							if (this.tileArray[j - 1, k + 1].organic)
							{
								this.SetupFloorTile(j - 1, k + 1, 4);
							}
						}
					}
				}
			}
		}
		for (int l = 1; l < this.loadLevel.levelSizeAxis * 16 - 1; l++)
		{
			for (int m = 1; m < this.loadLevel.levelSizeAxis * 16 - 1; m++)
			{
				if (!this.tileArray[l, m].organic && this.tileArray[l + 1, m].organic && this.tileArray[l, m - 1].organic && !this.tileArray[l - 1, m].organic && !this.tileArray[l, m + 1].organic && this.tileArray[l + 1, m - 1].organic)
				{
					int num = this.tileArray[l + 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num + 20);
					if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num + 13)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num + 15);
					}
					else if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num + 12)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num + 14);
					}
					if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num + 14)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num + 12)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num + 13);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l - 1, m].organic && this.tileArray[l, m - 1].organic && !this.tileArray[l + 1, m].organic && !this.tileArray[l, m + 1].organic && this.tileArray[l - 1, m - 1].organic)
				{
					int num = this.tileArray[l - 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num + 21);
					if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num + 7)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num + 15);
					}
					else if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num + 6)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num + 14);
					}
					if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num + 14)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num + 6)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num + 7);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l + 1, m].organic && this.tileArray[l, m + 1].organic && !this.tileArray[l - 1, m].organic && !this.tileArray[l, m - 1].organic && this.tileArray[l + 1, m + 1].organic)
				{
					int num = this.tileArray[l + 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num + 23);
					if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num + 13)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num + 15);
					}
					else if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num + 9)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num + 11);
					}
					if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num + 11)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num + 9)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num + 13);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l - 1, m].organic && this.tileArray[l, m + 1].organic && !this.tileArray[l + 1, m].organic && !this.tileArray[l, m - 1].organic && this.tileArray[l - 1, m + 1].organic)
				{
					int num = this.tileArray[l - 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num + 22);
					if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num + 7)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num + 15);
					}
					else if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num + 3)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num + 11);
					}
					if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num + 11)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num + 3)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num + 7);
					}
				}
			}
		}
	}

	public void SetupOrganicTiles2()
	{
		for (int i = 1; i < this.loadLevel.levelSizeAxis * 16 - 1; i++)
		{
			for (int j = 1; j < this.loadLevel.levelSizeAxis * 16 - 1; j++)
			{
				int tile = this.tilemapFloors4.GetTile(i, j, 0);
				int floorMaterialOffset = this.tileArray[i, j].floorMaterialOffset4;
				if (this.tileArray[i, j].organic && (tile == floorMaterialOffset + 1 || tile == floorMaterialOffset + 2 || tile == floorMaterialOffset + 4 || tile == floorMaterialOffset + 5 || tile == floorMaterialOffset + 8 || tile == floorMaterialOffset + 10))
				{
					if (this.tilemapFloors4.GetTile(i, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j + 1, 0) != -1 && this.tilemapFloors4.GetTile(i + 1, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j - 1, 0) == -1 && this.tilemapFloors4.GetTile(i - 1, j, 0) == -1)
					{
						this.tilemapFloors4.SetTile(i, j, 0, floorMaterialOffset + 9);
					}
					if (this.tilemapFloors4.GetTile(i, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j + 1, 0) != -1 && this.tilemapFloors4.GetTile(i + 1, j, 0) == -1 && this.tilemapFloors4.GetTile(i, j - 1, 0) == -1 && this.tilemapFloors4.GetTile(i - 1, j, 0) != -1)
					{
						this.tilemapFloors4.SetTile(i, j, 0, floorMaterialOffset + 3);
					}
					if (this.tilemapFloors4.GetTile(i, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j + 1, 0) == -1 && this.tilemapFloors4.GetTile(i + 1, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j - 1, 0) != -1 && this.tilemapFloors4.GetTile(i - 1, j, 0) == -1)
					{
						this.tilemapFloors4.SetTile(i, j, 0, floorMaterialOffset + 12);
					}
					if (this.tilemapFloors4.GetTile(i, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j + 1, 0) == -1 && this.tilemapFloors4.GetTile(i + 1, j, 0) == -1 && this.tilemapFloors4.GetTile(i, j - 1, 0) != -1 && this.tilemapFloors4.GetTile(i - 1, j, 0) != -1)
					{
						this.tilemapFloors4.SetTile(i, j, 0, floorMaterialOffset + 6);
					}
					if (this.tilemapFloors4.GetTile(i, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j + 1, 0) != -1 && this.tilemapFloors4.GetTile(i + 1, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j - 1, 0) != -1 && this.tilemapFloors4.GetTile(i - 1, j, 0) == -1)
					{
						this.tilemapFloors4.SetTile(i, j, 0, floorMaterialOffset + 13);
					}
					if (this.tilemapFloors4.GetTile(i, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j + 1, 0) != -1 && this.tilemapFloors4.GetTile(i + 1, j, 0) == -1 && this.tilemapFloors4.GetTile(i, j - 1, 0) != -1 && this.tilemapFloors4.GetTile(i - 1, j, 0) != -1)
					{
						this.tilemapFloors4.SetTile(i, j, 0, floorMaterialOffset + 7);
					}
					if (this.tilemapFloors4.GetTile(i, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j + 1, 0) != -1 && this.tilemapFloors4.GetTile(i + 1, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j - 1, 0) == -1 && this.tilemapFloors4.GetTile(i - 1, j, 0) != -1)
					{
						this.tilemapFloors4.SetTile(i, j, 0, floorMaterialOffset + 11);
					}
					if (this.tilemapFloors4.GetTile(i, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j + 1, 0) == -1 && this.tilemapFloors4.GetTile(i + 1, j, 0) != -1 && this.tilemapFloors4.GetTile(i, j - 1, 0) != -1 && this.tilemapFloors4.GetTile(i - 1, j, 0) != -1)
					{
						this.tilemapFloors4.SetTile(i, j, 0, floorMaterialOffset + 14);
					}
				}
			}
		}
		for (int k = 1; k < this.loadLevel.levelSizeAxis * 16 - 1; k++)
		{
			for (int l = 1; l < this.loadLevel.levelSizeAxis * 16 - 1; l++)
			{
				int tile2 = this.tilemapFloors4.GetTile(k, l, 0);
				int floorMaterialOffset2 = this.tileArray[k, l].floorMaterialOffset4;
				if (this.tileArray[k, l].organic)
				{
					if (tile2 == floorMaterialOffset2 + 5)
					{
						if (this.tilemapFloors4.GetTile(k, l, 0) != -1 && ((this.tilemapFloors4.GetTile(k + 1, l - 1, 0) >= floorMaterialOffset2 + 15 && this.tilemapFloors4.GetTile(k + 1, l - 1, 0) <= floorMaterialOffset2 + 19) || (this.tilemapFloors4.GetTile(k - 1, l - 1, 0) >= floorMaterialOffset2 + 15 && this.tilemapFloors4.GetTile(k - 1, l - 1, 0) <= floorMaterialOffset2 + 19)))
						{
							this.tilemapFloors4.SetTile(k, l, 0, floorMaterialOffset2 + 15);
						}
						if (this.tilemapFloors4.GetTile(k, l, 0) != -1 && ((this.tilemapFloors4.GetTile(k + 1, l + 1, 0) >= floorMaterialOffset2 + 15 && this.tilemapFloors4.GetTile(k + 1, l + 1, 0) <= floorMaterialOffset2 + 19) || (this.tilemapFloors4.GetTile(k - 1, l + 1, 0) >= floorMaterialOffset2 + 15 && this.tilemapFloors4.GetTile(k - 1, l + 1, 0) <= floorMaterialOffset2 + 19)))
						{
							this.tilemapFloors4.SetTile(k, l, 0, floorMaterialOffset2 + 15);
						}
					}
					if (tile2 == floorMaterialOffset2 + 10)
					{
						if (this.tilemapFloors4.GetTile(k, l, 0) != -1 && this.tilemapFloors4.GetTile(k + 1, l + 1, 0) >= floorMaterialOffset2 + 15 && this.tilemapFloors4.GetTile(k + 1, l + 1, 0) <= floorMaterialOffset2 + 19 && this.tilemapFloors4.GetTile(k + 1, l - 1, 0) >= floorMaterialOffset2 + 15 && this.tilemapFloors4.GetTile(k + 1, l - 1, 0) <= floorMaterialOffset2 + 19)
						{
							this.tilemapFloors4.SetTile(k, l, 0, floorMaterialOffset2 + 15);
						}
						if (this.tilemapFloors4.GetTile(k, l, 0) != -1 && this.tilemapFloors4.GetTile(k - 1, l + 1, 0) >= floorMaterialOffset2 + 15 && this.tilemapFloors4.GetTile(k - 1, l + 1, 0) <= floorMaterialOffset2 + 19 && this.tilemapFloors4.GetTile(k - 1, l - 1, 0) >= floorMaterialOffset2 + 15 && this.tilemapFloors4.GetTile(k - 1, l - 1, 0) <= floorMaterialOffset2 + 19)
						{
							this.tilemapFloors4.SetTile(k, l, 0, floorMaterialOffset2 + 15);
						}
					}
				}
			}
		}
	}

	public bool WallExist(int x, int y)
	{
		return this.WallExist(x, y, "None");
	}

	public bool WallExist(int x, int y, string type)
	{
		if (type == "None")
		{
			return this.tilemapWalls.GetTile(x, y, 0) != -1;
		}
		if (type == "SameType")
		{
			return this.tilemapWalls.GetTile(x, y, 0) != -1 && this.tileArray[x, y].wallMaterial == this.tileArray[this.origX, this.origY].wallMaterial;
		}
		if (type == "Shadow")
		{
			return this.tilemapWalls.GetTile(x, y, 0) != -1 || (this.tileArray[x, y].wallMaterial == "Door" || this.tileArray[x, y].wallMaterial == "Window");
		}
		return type == "ShadowOtherWall" && !(this.tileArray[x, y].wallMaterial == "Door") && !(this.tileArray[x, y].wallMaterial == "Window") && !(this.tileArray[x - 1, y].wallMaterial == "Door") && !(this.tileArray[x - 1, y].wallMaterial == "Window") && (this.tilemapWalls.GetTile(x, y, 0) != -1 && this.tileArray[x, y].wallMaterial != this.tileArray[this.origX, this.origY].wallMaterial);
	}

	public bool FloorExist(int x, int y)
	{
		return this.FloorExist(x, y, "None", 0);
	}

	public bool FloorExist(int x, int y, int layerNum)
	{
		return this.FloorExist(x, y, "None", layerNum);
	}

	public bool FloorExist(int x, int y, string type, int layerNum)
	{
		if (layerNum == 0)
		{
			return (type == "SameType" && this.tilemapFloors.GetTile(x, y, 0) != -1 && this.tileArray[x, y].floorMaterial == this.tileArray[this.origX, this.origY].floorMaterial) || (!(type == "SameType") && this.tilemapFloors.GetTile(x, y, 0) != -1);
		}
		if (layerNum == 3)
		{
			return (type == "SameType" && this.tilemapFloors3.GetTile(x, y, 0) != -1 && this.tileArray[x, y].floorMaterial3 == this.tileArray[this.origX, this.origY].floorMaterial3) || (!(type == "SameType") && this.tilemapFloors3.GetTile(x, y, 0) != -1);
		}
		return layerNum == 4 && ((type == "SameType" && this.tilemapFloors4.GetTile(x, y, 0) != -1 && this.tileArray[x, y].floorMaterial4 == this.tileArray[this.origX, this.origY].floorMaterial4 && this.tileArray[x, y].direction == this.tileArray[this.origX, this.origY].direction) || (!(type == "SameType") && this.tilemapFloors4.GetTile(x, y, 0) != -1));
	}

	public void setWall(int x, int y, int tileNum)
	{
		if (tileNum == 1)
		{
			this.tilemapWalls.SetTile(x, y, 0, tileNum + this.tileArray[x, y].wallMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("WallTiles", "RandomFloorsWalls")));
		}
		else if (tileNum > 3)
		{
			this.tilemapWalls.SetTile(x, y, 0, tileNum + 4);
		}
		else
		{
			this.tilemapWalls.SetTile(x, y, 0, tileNum + this.tileArray[x, y].wallMaterialOffset);
		}
		int wallTileBeforeOffset = this.tileArray[x, y].wallTileBeforeOffset;
		if (wallTileBeforeOffset == 13 || wallTileBeforeOffset == 14 || wallTileBeforeOffset == 15 || wallTileBeforeOffset == 22 || wallTileBeforeOffset == 23 || wallTileBeforeOffset == 26 || wallTileBeforeOffset == 27)
		{
			this.setWallTopSameY(x, y, -1);
		}
		this.tileArray[x, y].wallTileBeforeOffset = tileNum;
	}

	public void setFloor(int x, int y, int tileNum, int layerNum)
	{
		if (layerNum == 0)
		{
			if (this.tileArray[x, y].hole)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset);
				}
			}
			else if (this.tileArray[x, y].water)
			{
				this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset);
			}
			else if (this.tileArray[x, y].ice)
			{
				this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset);
			}
			else if (this.tileArray[x, y].conveyorBelt)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset);
				}
			}
			else if (tileNum == 1)
			{
				this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
			}
			else
			{
				this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset);
			}
			this.tileArray[x, y].floorTileBeforeOffset = tileNum;
		}
		if (layerNum == 3)
		{
			if (this.tileArray[x, y].hole)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3);
				}
			}
			else if (this.tileArray[x, y].water)
			{
				this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3);
			}
			else if (this.tileArray[x, y].ice)
			{
				this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3);
			}
			else if (this.tileArray[x, y].conveyorBelt)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3);
				}
			}
			else if (tileNum == 1)
			{
				this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
			}
			else
			{
				this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3);
			}
			this.tileArray[x, y].floorTileBeforeOffset3 = tileNum;
		}
		if (layerNum == 4)
		{
			if (this.tileArray[x, y].hole)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4);
				}
			}
			else if (this.tileArray[x, y].water)
			{
				if (tileNum == 15)
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("WaterTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4);
				}
			}
			else if (this.tileArray[x, y].ice)
			{
				if (tileNum == 15)
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("IceTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4);
				}
			}
			else if (this.tileArray[x, y].conveyorBelt)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4);
				}
			}
			else if (tileNum == 1)
			{
				this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
			}
			else
			{
				this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4);
			}
			this.tileArray[x, y].floorTileBeforeOffset4 = tileNum;
		}
	}

	private IEnumerator StartConveyorBelts()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		for (int i = 0; i < this.loadLevel.levelSizeAxis * 16; i++)
		{
			for (int j = 0; j < this.loadLevel.levelSizeAxis * 16; j++)
			{
				if (this.tileArray[i, j].conveyorBelt)
				{
					TileData tileData = this.tileArray[i, j];
					tileData.posX = i;
					tileData.posY = j;
					this.conveyorBeltList.Add(tileData);
				}
			}
		}
		if (this.conveyorBeltList.Count > 0)
		{
		}
		yield break;
	}

	public void SetConveyorBelt()
	{
		for (int i = 0; i < this.conveyorBeltList.Count; i++)
		{
			int posX = this.conveyorBeltList[i].posX;
			int posY = this.conveyorBeltList[i].posY;
			string direction = this.conveyorBeltList[i].direction;
			if (direction != null)
			{
				if (!(direction == "N"))
				{
					if (!(direction == "S"))
					{
						if (!(direction == "E"))
						{
							if (direction == "W")
							{
								this.tilemapFloors3.SetTile(posX, posY, 0, 616 + this.conveyorBeltPosition);
							}
						}
						else
						{
							this.tilemapFloors3.SetTile(posX, posY, 0, 623 - this.conveyorBeltPosition);
						}
					}
					else
					{
						this.tilemapFloors3.SetTile(posX, posY, 0, 615 - this.conveyorBeltPosition);
					}
				}
				else
				{
					this.tilemapFloors3.SetTile(posX, posY, 0, 608 + this.conveyorBeltPosition);
				}
			}
		}
		this.tilemapFloors3.Build();
		this.conveyorBeltPosition++;
		if (this.conveyorBeltPosition >= 8)
		{
			this.conveyorBeltPosition = 0;
		}
	}

	public void setShadow(int x, int y, int tileNum)
	{
		this.tilemapShadows.SetTile(x, y, 0, tileNum);
	}

	public void setWallTop(int x, int y, int tileNum)
	{
		if (!this.dynamicWallTops)
		{
			this.tilemapWallTops.SetTile(x, y, 0, tileNum + this.tileArray[x, y - 1].wallMaterialOffsetTop);
		}
		this.justSetWallTop = true;
		this.tileArray[x, y].wallTileBeforeOffsetTop = tileNum;
	}

	public void setWallTopSameY(int x, int y, int tileNum)
	{
		if (!this.dynamicWallTops)
		{
			this.tilemapWallTops.SetTile(x, y, 0, tileNum + this.tileArray[x, y].wallMaterialOffsetTop);
		}
		this.justSetWallTop = true;
	}

	public void setWallBorderN(int x, int y, string borderType)
	{
		if (this.dynamicWallTops)
		{
			int num = 1;
			switch (borderType)
			{
			case "None":
				this.tilemapWallTops.SetTile(x, y, num, -1);
				break;
			case "All":
				this.tilemapWallTops.SetTile(x, y, num, this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "M":
				this.tilemapWallTops.SetTile(x, y, num, 1 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "ME":
				this.tilemapWallTops.SetTile(x, y, num, 2 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "MW":
				this.tilemapWallTops.SetTile(x, y, num, 3 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "E":
				this.tilemapWallTops.SetTile(x, y, num, 4 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "W":
				this.tilemapWallTops.SetTile(x, y, num, 5 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "EW":
				this.tilemapWallTops.SetTile(x, y, num, 6 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			}
		}
	}

	public void setWallBorderS(int x, int y, string borderType)
	{
		if (this.dynamicWallTops)
		{
			int num = 2;
			switch (borderType)
			{
			case "None":
				this.tilemapWallTops.SetTile(x, y, num, -1);
				break;
			case "All":
				this.tilemapWallTops.SetTile(x, y, num, 7 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "M":
				this.tilemapWallTops.SetTile(x, y, num, 8 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "ME":
				this.tilemapWallTops.SetTile(x, y, num, 9 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "MW":
				this.tilemapWallTops.SetTile(x, y, num, 10 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "E":
				this.tilemapWallTops.SetTile(x, y, num, 11 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "W":
				this.tilemapWallTops.SetTile(x, y, num, 12 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case "EW":
				this.tilemapWallTops.SetTile(x, y, num, 13 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			}
		}
	}

	public void setWallBorderE(int x, int y, string borderType)
	{
		if (this.dynamicWallTops)
		{
			int num = 3;
			if (borderType != null)
			{
				if (!(borderType == "None"))
				{
					if (!(borderType == "MS"))
					{
						if (!(borderType == "MN"))
						{
							if (borderType == "MAll")
							{
								this.tilemapWallTops.SetTile(x, y, num, 14 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
							}
						}
						else
						{
							this.tilemapWallTops.SetTile(x, y, num, 15 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
						}
					}
					else
					{
						this.tilemapWallTops.SetTile(x, y, num, 16 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
					}
				}
				else
				{
					this.tilemapWallTops.SetTile(x, y, num, -1);
				}
			}
		}
	}

	public void setWallBorderW(int x, int y, string borderType)
	{
		if (this.dynamicWallTops)
		{
			int num = 4;
			if (borderType != null)
			{
				if (!(borderType == "None"))
				{
					if (!(borderType == "MS"))
					{
						if (!(borderType == "MN"))
						{
							if (borderType == "MAll")
							{
								this.tilemapWallTops.SetTile(x, y, num, 21 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
							}
						}
						else
						{
							this.tilemapWallTops.SetTile(x, y, num, 22 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
						}
					}
					else
					{
						this.tilemapWallTops.SetTile(x, y, num, 23 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
					}
				}
				else
				{
					this.tilemapWallTops.SetTile(x, y, num, -1);
				}
			}
		}
	}

	public void setWallBorderSideE(int x, int y, string borderType)
	{
		if (this.dynamicWallTops)
		{
			int num = 5;
			if (borderType != null)
			{
				if (!(borderType == "None"))
				{
					if (borderType == "S")
					{
						this.tilemapWallTops.SetTile(x, y, num, 29 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
					}
				}
				else
				{
					this.tilemapWallTops.SetTile(x, y, num, -1);
				}
			}
		}
	}

	public void setWallBorderSideW(int x, int y, string borderType)
	{
		if (this.dynamicWallTops)
		{
			int num = 6;
			if (borderType != null)
			{
				if (!(borderType == "None"))
				{
					if (borderType == "S")
					{
						this.tilemapWallTops.SetTile(x, y, num, 28 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
					}
				}
				else
				{
					this.tilemapWallTops.SetTile(x, y, num, -1);
				}
			}
		}
	}

	public void setWallOverN(int x, int y, string borderType)
	{
		if (this.dynamicWallTops)
		{
			int num = 7;
			if (borderType != null)
			{
				if (!(borderType == "None"))
				{
					if (!(borderType == "All"))
					{
						if (!(borderType == "M"))
						{
							if (!(borderType == "E"))
							{
								if (borderType == "W")
								{
									this.tilemapWallTops.SetTile(x, y, num, 38 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
								}
							}
							else
							{
								this.tilemapWallTops.SetTile(x, y, num, 37 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
							}
						}
						else
						{
							this.tilemapWallTops.SetTile(x, y, num, 36 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
						}
					}
					else
					{
						this.tilemapWallTops.SetTile(x, y, num, 35 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
					}
				}
				else
				{
					this.tilemapWallTops.SetTile(x, y, num, -1);
				}
			}
		}
	}

	public void setWallOverS(int x, int y, string borderType)
	{
		if (this.dynamicWallTops)
		{
			int num = 8;
			if (borderType != null)
			{
				if (!(borderType == "None"))
				{
					if (!(borderType == "All"))
					{
						if (!(borderType == "M"))
						{
							if (!(borderType == "E"))
							{
								if (borderType == "W")
								{
									this.tilemapWallTops.SetTile(x, y, num, 45 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
								}
							}
							else
							{
								this.tilemapWallTops.SetTile(x, y, num, 44 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
							}
						}
						else
						{
							this.tilemapWallTops.SetTile(x, y, num, 43 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
						}
					}
					else
					{
						this.tilemapWallTops.SetTile(x, y, num, 42 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
					}
				}
				else
				{
					this.tilemapWallTops.SetTile(x, y, num, -1);
				}
			}
		}
	}

	public void SetupFloorTile(int x, int y, int layerNum)
	{
		if (this.tileArray[x, y].organic && layerNum == 4)
		{
			int num = 0;
			if (this.tileArray[x, y + 1].organic)
			{
				num++;
			}
			if (this.tileArray[x - 1, y].organic)
			{
				num += 2;
			}
			if (this.tileArray[x, y - 1].organic)
			{
				num += 4;
			}
			if (this.tileArray[x + 1, y].organic)
			{
				num += 8;
			}
			this.setFloor(x, y, num, layerNum);
			return;
		}
		this.origX = x;
		this.origY = y;
		if (this.FloorExist(x + 1, y + 1, "SameType", layerNum) && this.FloorExist(x + 1, y, "SameType", layerNum) && this.FloorExist(x + 1, y - 1, "SameType", layerNum) && this.FloorExist(x, y - 1, "SameType", layerNum) && this.FloorExist(x - 1, y - 1, "SameType", layerNum) && this.FloorExist(x - 1, y, "SameType", layerNum) && this.FloorExist(x - 1, y + 1, "SameType", layerNum) && this.FloorExist(x, y + 1, "SameType", layerNum))
		{
			this.setFloor(x, y, 1, layerNum);
		}
		else if (!this.FloorExist(x + 1, y + 1, "SameType", layerNum) && !this.FloorExist(x + 1, y, "SameType", layerNum) && !this.FloorExist(x, y + 1, "SameType", layerNum))
		{
			this.setFloor(x, y, 10, layerNum);
		}
		else if (!this.FloorExist(x - 1, y, "SameType", layerNum) && !this.FloorExist(x - 1, y + 1, "SameType", layerNum) && !this.FloorExist(x, y + 1, "SameType", layerNum))
		{
			this.setFloor(x, y, 11, layerNum);
		}
		else if (!this.FloorExist(x + 1, y, "SameType", layerNum) && !this.FloorExist(x + 1, y - 1, "SameType", layerNum) && !this.FloorExist(x, y - 1, "SameType", layerNum))
		{
			this.setFloor(x, y, 12, layerNum);
		}
		else if (!this.FloorExist(x, y - 1, "SameType", layerNum) && !this.FloorExist(x - 1, y - 1, "SameType", layerNum) && !this.FloorExist(x - 1, y, "SameType", layerNum))
		{
			this.setFloor(x, y, 13, layerNum);
		}
		else if (!this.FloorExist(x + 1, y + 1, "SameType", layerNum) && this.FloorExist(x, y - 1, "SameType", layerNum) && this.FloorExist(x - 1, y, "SameType", layerNum) && this.FloorExist(x, y + 1, "SameType", layerNum) && this.FloorExist(x + 1, y, "SameType", layerNum))
		{
			this.setFloor(x, y, 6, layerNum);
		}
		else if (!this.FloorExist(x - 1, y + 1, "SameType", layerNum) && this.FloorExist(x, y - 1, "SameType", layerNum) && this.FloorExist(x - 1, y, "SameType", layerNum) && this.FloorExist(x, y + 1, "SameType", layerNum) && this.FloorExist(x + 1, y, "SameType", layerNum))
		{
			this.setFloor(x, y, 7, layerNum);
		}
		else if (!this.FloorExist(x + 1, y - 1, "SameType", layerNum) && this.FloorExist(x, y - 1, "SameType", layerNum) && this.FloorExist(x - 1, y, "SameType", layerNum) && this.FloorExist(x, y + 1, "SameType", layerNum) && this.FloorExist(x + 1, y, "SameType", layerNum))
		{
			this.setFloor(x, y, 8, layerNum);
		}
		else if (!this.FloorExist(x - 1, y - 1, "SameType", layerNum) && this.FloorExist(x, y - 1, "SameType", layerNum) && this.FloorExist(x - 1, y, "SameType", layerNum) && this.FloorExist(x, y + 1, "SameType", layerNum) && this.FloorExist(x + 1, y, "SameType", layerNum))
		{
			this.setFloor(x, y, 9, layerNum);
		}
		else if (!this.FloorExist(x, y + 1, "SameType", layerNum))
		{
			this.setFloor(x, y, 2, layerNum);
		}
		else if (!this.FloorExist(x, y - 1, "SameType", layerNum))
		{
			this.setFloor(x, y, 3, layerNum);
		}
		else if (!this.FloorExist(x + 1, y, "SameType", layerNum))
		{
			this.setFloor(x, y, 4, layerNum);
		}
		else if (!this.FloorExist(x - 1, y, "SameType", layerNum))
		{
			this.setFloor(x, y, 5, layerNum);
		}
	}

	public bool isWallFront(int x, int y)
	{
		int wallMaterialOffset = this.tileArray[x, y].wallMaterialOffset;
		int wallTileBeforeOffsetTop = this.tileArray[x, y + 1].wallTileBeforeOffsetTop;
		return (wallTileBeforeOffsetTop >= wallMaterialOffset && wallTileBeforeOffsetTop <= 19 + wallMaterialOffset) || wallTileBeforeOffsetTop == 36 + wallMaterialOffset || wallTileBeforeOffsetTop == 37 + wallMaterialOffset || wallTileBeforeOffsetTop == 40 + wallMaterialOffset || wallTileBeforeOffsetTop == 41 + wallMaterialOffset || wallTileBeforeOffsetTop == 42 + wallMaterialOffset || wallTileBeforeOffsetTop == 43 + wallMaterialOffset || (wallTileBeforeOffsetTop >= 45 + wallMaterialOffset && wallTileBeforeOffsetTop <= 61 + wallMaterialOffset);
	}

	public void SetWallNearFrontY(int x, int y)
	{
		int num = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)(y - 1) * 0.64f), this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.CompareTag("Wall"))
			{
				BoxCollider2D component = collider2D.GetComponent<BoxCollider2D>();
				if (component.size.y > 0f)
				{
					int num2 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, ((float)y - 2f) * 0.64f), this.hitsAlloc2);
					bool flag = false;
					for (int j = 0; j < num2; j++)
					{
						Collider2D collider2D2 = this.hitsAlloc2[j];
						if (collider2D2.CompareTag("Wall"))
						{
							flag = true;
						}
					}
					num2 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, ((float)y - 3f) * 0.64f), this.hitsAlloc2);
					bool flag2 = false;
					for (int k = 0; k < num2; k++)
					{
						Collider2D collider2D3 = this.hitsAlloc2[k];
						if (collider2D3.CompareTag("Wall"))
						{
							flag2 = true;
						}
					}
					if (y > 3)
					{
						if (this.tileArray[x, y - 2].wallMaterial == "Door")
						{
							flag = false;
						}
						if (this.tileArray[x, y - 3].wallMaterial == "Door")
						{
							flag2 = false;
						}
					}
					if (flag2 && flag)
					{
						component.size = new Vector2(component.size.x, 0.88f);
						component.offset = new Vector2(component.offset.x, 0.1f);
					}
					else if (!flag2 && flag)
					{
						component.size = new Vector2(component.size.x, 0.88f);
						component.offset = new Vector2(component.offset.x, 0.1f);
					}
					else if (flag2 && !flag)
					{
						component.size = new Vector2(component.size.x, 0.72f);
						component.offset = new Vector2(component.offset.x, 0.24f);
					}
					else if (!flag2 && !flag)
					{
						component.size = new Vector2(component.size.x, 0.72f);
						component.offset = new Vector2(component.offset.x, 0.24f);
					}
				}
				else if (component.size.y == 0.44f)
				{
					component.size = new Vector2(component.size.x, component.size.y + 0.2f);
					component.offset = new Vector2(component.offset.x, 0.2f);
				}
			}
		}
	}

	public void SetWallNearFrontY2(int x, int y, BoxCollider2D myBox)
	{
		int num = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)(y + 1) * 0.64f), this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.CompareTag("Wall"))
			{
				BoxCollider2D component = collider2D.GetComponent<BoxCollider2D>();
				if (component.size.y == 0.48f || component.size.y == 0.32f)
				{
					myBox.size = new Vector2(myBox.size.x, 0.8f);
					myBox.offset = new Vector2(myBox.offset.x, 0.18f);
				}
			}
		}
	}

	public void DetermineDoorLightObstacle(int x, int y, BoxCollider2D myBox)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (this.doorLightObstacles.Contains(x.ToString() + y.ToString()))
		{
			return;
		}
		this.doorLightObstacles.Add(x.ToString() + y.ToString());
		int num = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)(y + 1) * 0.64f), this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.CompareTag("Wall"))
			{
				flag = true;
			}
		}
		num = Physics2D.OverlapPointNonAlloc(new Vector2((float)(x + 1) * 0.64f, (float)y * 0.64f), this.hitsAlloc);
		for (int j = 0; j < num; j++)
		{
			Collider2D collider2D2 = this.hitsAlloc[j];
			if (collider2D2.CompareTag("Wall"))
			{
				flag2 = true;
			}
		}
		num = Physics2D.OverlapPointNonAlloc(new Vector2((float)(x - 1) * 0.64f, (float)y * 0.64f), this.hitsAlloc);
		for (int k = 0; k < num; k++)
		{
			Collider2D collider2D3 = this.hitsAlloc[k];
			if (collider2D3.CompareTag("Wall"))
			{
				flag3 = true;
			}
		}
		if (flag && !flag2 && !flag3)
		{
			num = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)y * 0.64f), this.hitsAlloc);
			for (int l = 0; l < num; l++)
			{
				Collider2D collider2D4 = this.hitsAlloc[l];
				if (collider2D4.CompareTag("Wall"))
				{
					try
					{
						SpriteRenderer component = collider2D4.transform.Find("LightObstacle").GetComponent<SpriteRenderer>();
						component.sprite = this.LightObstacleNearDoor;
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y - 0.16f, component.transform.position.z);
					}
					catch
					{
					}
				}
			}
		}
	}

	public void SetupWallTile(int x, int y, string setupType)
	{
		this.origX = x;
		this.origY = y;
		if (!(setupType == "change") || this.WallExist(x, y, "Shadow"))
		{
			if (!(this.tileArray[x, y].wallMaterial == "Door") && !(this.tileArray[x, y].wallMaterial == "Window"))
			{
				this.tileLogic.SetupWalls(x, y);
			}
			if (this.tileArray[x, y].isNearDoor > 0)
			{
				this.tileLogic.setupWallNearDoor(x, y, this.tileArray[x, y].isNearDoor);
			}
			this.tileLogic.SetupShadows(x, y);
			if (this.tileArray[x, y].wallMaterial == "Door" || this.tileArray[x, y].wallMaterial == "Window")
			{
				int num = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)y * 0.64f), this.hitsAlloc);
				for (int i = 0; i < num; i++)
				{
					Collider2D collider2D = this.hitsAlloc[i];
					if (collider2D.CompareTag("ObjectReal"))
					{
						if (collider2D.GetComponent<ObjectReal>().direction == "W")
						{
							this.setShadow(x, y, 26);
						}
						else if (collider2D.GetComponent<ObjectReal>().direction == "E")
						{
							this.setShadow(x, y, 26);
						}
					}
				}
			}
		}
		int wallMaterialOffset = this.tileArray[x, y].wallMaterialOffset;
		int tile = this.tilemapWalls.GetTile(x, y, 0);
		bool flag = false;
		if (y != 159 && this.tileArray[x, y + 1].wallTileBeforeOffsetTop == 29)
		{
			flag = true;
		}
		if (this.justSettingUpWindow)
		{
			return;
		}
		if ((tile <= 7 + wallMaterialOffset && tile >= wallMaterialOffset) || tile == 20 || tile == 21 || tile == 24 || tile == 25 || tile == 28)
		{
			if (this.tileArray[x, y].wallSide == "Front")
			{
				if (this.justSetWallTop)
				{
					int num2 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)y * 0.64f), this.hitsAlloc);
					for (int j = 0; j < num2; j++)
					{
						Collider2D collider2D2 = this.hitsAlloc[j];
						if (collider2D2.CompareTag("Wall"))
						{
							BoxCollider2D component = collider2D2.GetComponent<BoxCollider2D>();
							if (this.tileArray[x, y].isNearWindowS > 0)
							{
								component.size = new Vector2(0.4f, 0.48f);
								component.offset = new Vector2(0f, 0.32f);
							}
							this.SetWallNearFrontY(x, y);
						}
					}
				}
			}
			else
			{
				if (this.tileArray[x, y].wallSide == "Top")
				{
					int num3 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)y * 0.64f), this.hitsAlloc);
					for (int k = 0; k < num3; k++)
					{
						Collider2D collider2D3 = this.hitsAlloc[k];
						if (collider2D3.CompareTag("Wall"))
						{
							global::UnityEngine.Object.Destroy(collider2D3.gameObject);
						}
					}
				}
				GameObject gameObject = this.loadLevel.wallNormalFrontPrefab;
				if (this.tileArray[x, y].wallMaterial == string.Empty)
				{
					gameObject = this.loadLevel.wallNormalFrontPrefab;
				}
				else if (this.tileArray[x, y].wallMaterial == "Normal")
				{
					gameObject = this.loadLevel.wallNormalFrontPrefab;
				}
				else if (this.tileArray[x, y].wallMaterial == "Wood")
				{
					gameObject = this.loadLevel.wallWoodFrontPrefab;
				}
				else if (this.tileArray[x, y].wallMaterial == "Border")
				{
					gameObject = this.loadLevel.wallBorderFrontPrefab;
				}
				else if (this.tileArray[x, y].wallMaterial == "Steel")
				{
					gameObject = this.loadLevel.wallSteelFrontPrefab;
				}
				else if (this.tileArray[x, y].wallMaterial == "Glass")
				{
					gameObject = this.loadLevel.wallGlassFrontPrefab;
				}
				Vector2 vector = new Vector2(this.tilemapWalls.GetTilePosition(x, y).x + 0.32f, this.tilemapWalls.GetTilePosition(x, y).y + 0.32f);
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, base.transform.rotation);
				if (!this.gc.serverPlayer)
				{
					this.gc.wallsList.Add(gameObject2);
				}
				gameObject2.transform.parent = this.gc.wallsNest.transform;
				gameObject2.name = string.Concat(new object[] { "(", x, ".", y, ") ", gameObject.name });
				this.tileArray[x, y].wallSide = "Front";
				if (this.tileArray[x, y].wallMaterial == "Border" || this.tileArray[x, y].wallMaterial == "Steel")
				{
					gameObject2.layer = 9;
				}
				ColliderInfo colliderInfo = new ColliderInfo();
				colliderInfo.go = gameObject2.gameObject;
				colliderInfo.pos = gameObject2.transform.position;
				colliderInfo.collider = gameObject2.GetComponent<BoxCollider2D>();
				this.gc.collidersList.Add(colliderInfo);
				if (this.justSetWallTop)
				{
					BoxCollider2D component2 = gameObject2.GetComponent<BoxCollider2D>();
					if (this.tileArray[x, y].isNearWindowS > 0)
					{
						component2.size = new Vector2(0.4f, 0.48f);
						component2.offset = new Vector2(0f, 0.32f);
					}
					this.SetWallNearFrontY(x, y);
				}
			}
		}
		else if (!flag)
		{
			if (this.tilemapWalls.GetTile(x, y, 0) != -1)
			{
				if (this.tileArray[x, y].wallSide == "Top")
				{
					if (this.justSetWallTop)
					{
						int num4 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)y * 0.64f), this.hitsAlloc);
						for (int l = 0; l < num4; l++)
						{
							Collider2D collider2D4 = this.hitsAlloc[l];
							if (collider2D4.CompareTag("Wall"))
							{
								BoxCollider2D component3 = collider2D4.GetComponent<BoxCollider2D>();
								component3.size = new Vector2(0.64f, 0.72f);
								component3.offset = new Vector2(0f, 0.04f);
								this.SetWallNearFrontY2(x, y, component3);
								if (!this.gc.loadComplete)
								{
									this.DetermineDoorLightObstacle(x, y, component3);
								}
							}
						}
					}
				}
				else
				{
					if (this.tileArray[x, y].wallSide == "Front")
					{
						int num5 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)y * 0.64f), this.hitsAlloc);
						for (int m = 0; m < num5; m++)
						{
							Collider2D collider2D5 = this.hitsAlloc[m];
							if (collider2D5.CompareTag("Wall"))
							{
								global::UnityEngine.Object.Destroy(collider2D5.gameObject);
							}
						}
					}
					GameObject gameObject3 = this.loadLevel.wallNormalPrefab;
					if (this.tileArray[x, y].wallMaterial == string.Empty)
					{
						gameObject3 = this.loadLevel.wallNormalPrefab;
					}
					else if (this.tileArray[x, y].wallMaterial == "Normal")
					{
						gameObject3 = this.loadLevel.wallNormalPrefab;
					}
					else if (this.tileArray[x, y].wallMaterial == "Wood")
					{
						gameObject3 = this.loadLevel.wallWoodPrefab;
					}
					else if (this.tileArray[x, y].wallMaterial == "Border")
					{
						gameObject3 = this.loadLevel.wallBorderPrefab;
					}
					else if (this.tileArray[x, y].wallMaterial == "Steel")
					{
						gameObject3 = this.loadLevel.wallSteelPrefab;
					}
					else if (this.tileArray[x, y].wallMaterial == "Glass")
					{
						gameObject3 = this.loadLevel.wallGlassPrefab;
					}
					Vector2 vector2 = new Vector2(this.tilemapWalls.GetTilePosition(x, y).x + 0.32f, this.tilemapWalls.GetTilePosition(x, y).y + 0.32f);
					GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject3, vector2, base.transform.rotation);
					if (!this.gc.serverPlayer)
					{
						this.gc.wallsList.Add(gameObject4);
					}
					gameObject4.transform.parent = this.gc.wallsNest.transform;
					gameObject4.name = string.Concat(new object[] { "(", x, ".", y, ") ", gameObject3.name });
					this.tileArray[x, y].wallSide = "Top";
					if (this.tileArray[x, y].wallMaterial == "Border" || this.tileArray[x, y].wallMaterial == "Steel")
					{
						gameObject4.layer = 9;
					}
					ColliderInfo colliderInfo2 = new ColliderInfo();
					colliderInfo2.go = gameObject4.gameObject;
					colliderInfo2.pos = gameObject4.transform.position;
					colliderInfo2.collider = gameObject4.GetComponent<BoxCollider2D>();
					this.gc.collidersList.Add(colliderInfo2);
					if (this.justSetWallTop)
					{
						BoxCollider2D component4 = gameObject4.GetComponent<BoxCollider2D>();
						component4.size = new Vector2(0.64f, 0.72f);
						component4.offset = new Vector2(0f, 0.04f);
						this.SetWallNearFrontY2(x, y, component4);
					}
				}
			}
		}
		int num6 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)y * 0.64f + 0.08f), this.hitsAlloc);
		for (int n = 0; n < num6; n++)
		{
			Collider2D collider2D6 = this.hitsAlloc[n];
			if (collider2D6.CompareTag("Wall"))
			{
				this.SetWallSizeX(x, y, collider2D6.gameObject);
			}
		}
		int num7 = this.tileArray[x, y].wallTileBeforeOffset;
		if (!this.WallExist(x, y))
		{
			num7 = 0;
		}
		if (num7 == 13)
		{
			this.setWallTopSameY(x, y, 8);
		}
		else if (num7 == 14)
		{
			this.setWallTopSameY(x, y, 10);
		}
		else if (num7 == 15)
		{
			this.setWallTopSameY(x, y, 11);
		}
		else if (num7 == 22)
		{
			this.setWallTopSameY(x, y, 10);
		}
		else if (num7 == 23)
		{
			this.setWallTopSameY(x, y, 11);
		}
		else if (num7 == 26)
		{
			this.setWallTopSameY(x, y, 11);
		}
		else if (num7 == 27)
		{
			this.setWallTopSameY(x, y, 10);
		}
		this.justSetWallTop = false;
	}

	public void SetWallSizeX(int x, int y, GameObject myWall)
	{
		BoxCollider2D component = myWall.GetComponent<BoxCollider2D>();
		int wallTileBeforeOffset = this.tileArray[x, y].wallTileBeforeOffset;
		if (wallTileBeforeOffset == 1 || wallTileBeforeOffset == 5 || wallTileBeforeOffset == 24 || wallTileBeforeOffset == 25 || wallTileBeforeOffset == 28 || wallTileBeforeOffset == 29 || wallTileBeforeOffset == 30 || wallTileBeforeOffset == 31 || wallTileBeforeOffset == 32 || wallTileBeforeOffset == 33 || wallTileBeforeOffset == 34 || wallTileBeforeOffset == 35)
		{
			component.size = new Vector2(0.64f, component.size.y);
			component.offset = new Vector2(0f, component.offset.y);
		}
		else if (wallTileBeforeOffset == 0 || wallTileBeforeOffset == 4 || wallTileBeforeOffset == 9 || wallTileBeforeOffset == 10 || wallTileBeforeOffset == 11 || wallTileBeforeOffset == 13 || wallTileBeforeOffset == 14 || wallTileBeforeOffset == 15 || wallTileBeforeOffset == 26 || wallTileBeforeOffset == 27)
		{
			component.size = new Vector2(0.4f, component.size.y);
			component.offset = new Vector2(0f, component.offset.y);
		}
		else if (wallTileBeforeOffset == 2 || wallTileBeforeOffset == 6 || wallTileBeforeOffset == 18 || wallTileBeforeOffset == 21 || wallTileBeforeOffset == 22)
		{
			component.size = new Vector2(0.52f, component.size.y);
			component.offset = new Vector2(0.06f, component.offset.y);
		}
		else if (wallTileBeforeOffset == 3 || wallTileBeforeOffset == 7 || wallTileBeforeOffset == 19 || wallTileBeforeOffset == 20 || wallTileBeforeOffset == 23)
		{
			component.size = new Vector2(0.52f, component.size.y);
			component.offset = new Vector2(-0.06f, component.offset.y);
		}
	}

	public void DestroyDoorsWindowsNearWalls(float x, float y, Agent lastHitByAgent)
	{
		int num;
		int num2;
		this.tilemapWalls.GetTileAtPosition(new Vector2(x, y), out num, out num2);
		if (this.gc.loadComplete && this.tileArray[num, num2].isNearDoorGeneral)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "Door")
				{
					if (Vector2.Distance(this.gc.objectRealList[i].tr.position, new Vector2(x, y)) < 1.28f)
					{
						if (lastHitByAgent != null)
						{
							this.gc.objectRealList[i].lastHitByAgent = lastHitByAgent;
						}
						this.gc.objectRealList[i].DestroyMe();
						break;
					}
				}
				else if (this.gc.objectRealList[i].objectName == "Window")
				{
					if (Vector2.Distance(this.gc.objectRealList[i].tr.position, new Vector2(x, y)) < 1.28f)
					{
						Window window = (Window)this.gc.objectRealList[i];
						if (!window.broken)
						{
							window.SpawnShards(null);
						}
						if (lastHitByAgent != null)
						{
							this.gc.objectRealList[i].lastHitByAgent = lastHitByAgent;
						}
						window.SpecialWindowDestroy(null);
						break;
					}
				}
				else if (this.gc.objectRealList[i].attachedToWall)
				{
					if (this.gc.objectRealList[i].objectName == "Crusher")
					{
						Crusher crusher = (Crusher)this.gc.objectRealList[i];
						if (Vector2.Distance(crusher.originalPosition, new Vector2(x, y)) < 1.28f)
						{
							if (lastHitByAgent != null)
							{
								this.gc.objectRealList[i].lastHitByAgent = lastHitByAgent;
							}
							this.gc.objectRealList[i].DestroyMe();
							break;
						}
					}
					else if (Vector2.Distance(this.gc.objectRealList[i].tr.position, new Vector2(x, y)) < 1.28f)
					{
						if (lastHitByAgent != null)
						{
							this.gc.objectRealList[i].lastHitByAgent = lastHitByAgent;
						}
						this.gc.objectRealList[i].DestroyMe();
						break;
					}
				}
			}
		}
	}

	public void DestroyWallTileAtPosition(float x, float y, bool checkPrisonWallDown, Agent lastHitByAgent)
	{
		this.DestroyWallTileAtPosition(x, y, Vector3.zero, checkPrisonWallDown, lastHitByAgent, false);
	}

	public void DestroyWallTileAtPosition(float x, float y, bool checkPrisonWallDown, Agent lastHitByAgent, bool burntDown)
	{
		this.DestroyWallTileAtPosition(x, y, Vector3.zero, checkPrisonWallDown, lastHitByAgent, burntDown);
	}

	public void DestroyWallTileAtPosition(float x, float y, Vector3 objectPos, bool checkPrisonWallDown, Agent lastHitByAgent, bool burntDown)
	{
		float num = 0f;
		if (this.gc.loadComplete)
		{
			num = 0.12f;
		}
		int num2;
		int num3;
		this.tilemapWalls.GetTileAtPosition(new Vector2(x, y), out num2, out num3);
		int wallMaterialOffset = this.tileArray[num2, num3].wallMaterialOffset;
		if (this.gc.serverPlayer)
		{
			this.DestroyDoorsWindowsNearWalls(x, y, lastHitByAgent);
		}
		this.DestroyWallTile(num2, num3, checkPrisonWallDown);
		GameObject gameObject = this.IsOverlapping(new Vector2(x, y + num), "Wall");
		foreach (ColliderInfo colliderInfo in this.gc.collidersList)
		{
			if (colliderInfo.go == gameObject)
			{
				this.gc.collidersList.Remove(colliderInfo);
				break;
			}
		}
		if (this.tileArray[num2, num3].destroyedWall)
		{
			return;
		}
		this.tileArray[num2, num3].destroyedWall = true;
		if (this.gc.loadComplete)
		{
			this.gc.spawnerMain.SpawnParticleEffect("WallDestroyed", new Vector2(x, y), 0f);
		}
		if (gameObject != null && this.gc.loadComplete)
		{
			gameObject.GetComponent<GraphUpdateScene>().Apply();
		}
		global::UnityEngine.Object.Destroy(gameObject);
		if (this.gc.serverPlayer)
		{
			foreach (Fire fire in this.gc.firesList)
			{
				if (fire.burningObject == gameObject && !fire.destroying)
				{
					fire.timeLeft = 0f;
					fire.DestroyMe();
				}
			}
		}
		string text = string.Empty;
		if (wallMaterialOffset == 0 || wallMaterialOffset == 116 || wallMaterialOffset == 148 || wallMaterialOffset == 156 || wallMaterialOffset == 164)
		{
			text = "WallBrick";
		}
		else if (wallMaterialOffset == 36 || wallMaterialOffset == 130 || wallMaterialOffset == 172 || wallMaterialOffset == 180 || wallMaterialOffset == 188)
		{
			text = "WallWood";
		}
		else if (wallMaterialOffset == 108 || wallMaterialOffset == 138 || wallMaterialOffset == 196 || wallMaterialOffset == 204 || wallMaterialOffset == 212)
		{
			text = "WallSteel";
		}
		else if (wallMaterialOffset == 72 || wallMaterialOffset == 244 || wallMaterialOffset == 220 || wallMaterialOffset == 228 || wallMaterialOffset == 236)
		{
			text = "WallBorder";
		}
		else if (wallMaterialOffset == 252)
		{
			text = "WallCave";
		}
		else if (wallMaterialOffset == 268)
		{
			text = "WallGlass";
		}
		else if (wallMaterialOffset == 260)
		{
			text = "WallHedge";
		}
		bool flag = false;
		if (this.gc.loadComplete && gameObject != null)
		{
			objectPos = gameObject.transform.position;
			base.StartCoroutine(this.WallWreckage(objectPos, text, burntDown));
			flag = true;
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer)
				{
					bool flag2 = false;
					if (lastHitByAgent != null && !burntDown && lastHitByAgent.isPlayer > 0)
					{
						flag2 = true;
					}
					if (flag2)
					{
						lastHitByAgent.objectMult.DestroyWall(new Vector2(x, y), objectPos, burntDown);
					}
					else
					{
						this.gc.playerAgent.objectMult.DestroyWall(new Vector2(x, y), objectPos, burntDown);
					}
				}
				else
				{
					this.gc.playerAgent.objectMult.DestroyWall(new Vector2(x, y), objectPos, burntDown);
				}
			}
		}
		if (!this.gc.serverPlayer && objectPos != Vector3.zero && !flag)
		{
			base.StartCoroutine(this.WallWreckage(objectPos, text, burntDown));
		}
		if (this.gc.serverPlayer && this.gc.loadComplete)
		{
			this.destroyedWalls.Add(new Vector2(x, y));
		}
	}

	public IEnumerator WallWreckage(Vector3 otherPos, string wallType, bool burntDown)
	{
		yield return new WaitForSeconds(0.1f);
		string levelType = string.Empty;
		if (this.gc.levelTheme == 0)
		{
			levelType = string.Empty;
		}
		else if (this.gc.levelTheme == 1)
		{
			levelType = "Industrial";
		}
		InvItem wreckage = new InvItem();
		wreckage.invItemName = "Wreckage";
		wreckage.SetupDetails(false);
		wreckage.LoadItemSprite(wallType + levelType + "Wreckage1");
		Item thisWreckage = this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown);
		thisWreckage.wallType = wallType;
		yield return new WaitForSeconds(0.1f);
		wreckage.LoadItemSprite(wallType + levelType + "Wreckage2");
		thisWreckage = this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown);
		thisWreckage.wallType = wallType;
		yield return new WaitForSeconds(0.1f);
		wreckage.LoadItemSprite(wallType + levelType + "Wreckage3");
		thisWreckage = this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown);
		thisWreckage.wallType = wallType;
		yield break;
	}

	public void DestroyWallTile(int x, int y, bool checkPrisonWallDown)
	{
		this.tilemapWalls.SetTile(x, y, 0, -1);
		this.tilemapWallTops.SetTile(x, y + 1, 0, -1);
		if (this.dynamicWallTops)
		{
			this.tilemapWallTops.SetTile(x, y + 1, 1, -1);
			this.tilemapWallTops.SetTile(x, y + 1, 2, -1);
			this.tilemapWallTops.SetTile(x, y + 1, 3, -1);
			this.tilemapWallTops.SetTile(x, y + 1, 4, -1);
			this.tilemapWallTops.SetTile(x, y + 1, 5, -1);
			this.tilemapWallTops.SetTile(x, y + 1, 6, -1);
			this.tilemapWallTops.SetTile(x, y + 1, 7, -1);
			this.tilemapWallTops.SetTile(x, y + 1, 8, -1);
			this.tilemapWallTops.SetTile(x, y + 1, 9, -1);
		}
		this.tilemapShadows.SetTile(x + 1, y, 0, -1);
		this.tilemapShadows.SetTile(x, y + 1, 0, -1);
		this.tilemapShadows.SetTile(x + 1, y + 1, 0, -1);
		this.tileArray[x, y].wallSide = string.Empty;
		this.SetupWallTile(x + 1, y, "change");
		this.SetupWallTile(x - 1, y, "change");
		this.SetupWallTile(x, y + 1, "change");
		this.SetupWallTile(x, y - 1, "change");
		this.SetupWallTile(x + 1, y + 1, "change");
		this.SetupWallTile(x + 1, y - 1, "change");
		this.SetupWallTile(x - 1, y + 1, "change");
		this.SetupWallTile(x - 1, y - 1, "change");
		if (checkPrisonWallDown && this.gc.serverPlayer)
		{
			this.PrisonWallDownCheck(x, y);
		}
		if (this.gc.loadComplete)
		{
			this.tilemapWalls.Build();
			this.tilemapWallTops.Build();
			this.tilemapShadows.Build();
			this.gc.minimap.UpdateMiniMapTile(x, y);
		}
		this.DirtyWalls();
	}

	public string GetWallMaterial(float x, float y)
	{
		int num;
		int num2;
		this.tilemapWalls.GetTileAtPosition(new Vector2(x, y), out num, out num2);
		return this.tileArray[num, num2].wallMaterial;
	}

	public void ToggleDoorAtPosition(float x, float y, bool destroyed, bool open)
	{
		int num;
		int num2;
		this.tilemapWalls.GetTileAtPosition(new Vector2(x, y), out num, out num2);
		this.ToggleDoor(num, num2, destroyed, open);
	}

	public void ToggleDoor(int x, int y, bool destroyed, bool open)
	{
		if (!open && !destroyed)
		{
			this.tileArray[x, y].wallMaterial = "Door";
		}
		else if (destroyed)
		{
			this.tileArray[x, y].wallMaterial = string.Empty;
		}
		else
		{
			this.tileArray[x, y].wallMaterial = "DoorOpen";
		}
		if (destroyed)
		{
			this.tilemapShadows.SetTile(x, y, 0, -1);
			this.tilemapShadows.SetTile(x + 1, y, 0, -1);
			this.tilemapShadows.SetTile(x, y + 1, 0, -1);
			this.tilemapShadows.SetTile(x + 1, y + 1, 0, -1);
		}
		this.SetupWallTile(x, y, "change");
		this.SetupWallTile(x + 1, y, "change");
		this.SetupWallTile(x - 1, y, "change");
		this.SetupWallTile(x, y + 1, "change");
		this.SetupWallTile(x, y - 1, "change");
		this.SetupWallTile(x + 1, y + 1, "change");
		this.SetupWallTile(x + 1, y - 1, "change");
		this.SetupWallTile(x - 1, y + 1, "change");
		this.SetupWallTile(x - 1, y - 1, "change");
		if (!this.WallExist(x, y + 1, "Shadow") && !this.WallExist(x, y - 1, "Shadow"))
		{
			if (!this.WallExist(x + 1, y, "Shadow"))
			{
				this.setShadow(x + 1, y, -1);
				this.setShadow(x + 1, y + 1, -1);
			}
			if (!this.WallExist(x - 1, y, "Shadow"))
			{
				this.setShadow(x, y, -1);
				this.setShadow(x, y + 1, -1);
			}
		}
		else if (!this.WallExist(x + 1, y, "Shadow") && !this.WallExist(x - 1, y, "Shadow"))
		{
			if (!this.WallExist(x, y + 1, "Shadow"))
			{
				this.setShadow(x, y, -1);
				this.setShadow(x, y + 1, -1);
				this.setShadow(x + 1, y + 1, -1);
			}
			if (!this.WallExist(x, y - 1, "Shadow"))
			{
				this.setShadow(x + 1, y, -1);
				this.setShadow(x, y, -1);
			}
		}
		this.DestroyDoorAloneShadows(x, y);
		this.tilemapShadows.Build();
	}

	public void SetupWindowAtPosition(float x, float y, bool destroyed)
	{
		int num;
		int num2;
		this.tilemapWalls.GetTileAtPosition(new Vector2(x, y), out num, out num2);
		this.SetupWindow(num, num2, destroyed);
	}

	public void SetupWindow(int x, int y, bool destroyed)
	{
		if (!destroyed)
		{
			this.tileArray[x, y].wallMaterial = "Window";
		}
		else if (destroyed)
		{
			this.tileArray[x, y].wallMaterial = string.Empty;
		}
		if (destroyed)
		{
			this.tilemapShadows.SetTile(x, y, 0, -1);
			this.tilemapShadows.SetTile(x + 1, y, 0, -1);
			this.tilemapShadows.SetTile(x, y + 1, 0, -1);
			this.tilemapShadows.SetTile(x + 1, y + 1, 0, -1);
		}
		this.justSettingUpWindow = true;
		this.SetupWallTile(x, y, "change");
		this.SetupWallTile(x + 1, y, "change");
		this.SetupWallTile(x - 1, y, "change");
		this.SetupWallTile(x, y + 1, "change");
		this.SetupWallTile(x, y - 1, "change");
		this.SetupWallTile(x + 1, y + 1, "change");
		this.SetupWallTile(x + 1, y - 1, "change");
		this.SetupWallTile(x - 1, y + 1, "change");
		this.SetupWallTile(x - 1, y - 1, "change");
		this.justSettingUpWindow = false;
		if (!this.WallExist(x, y + 1, "Shadow") && !this.WallExist(x, y - 1, "Shadow"))
		{
			if (!this.WallExist(x + 1, y, "Shadow"))
			{
				this.setShadow(x + 1, y, -1);
				this.setShadow(x + 1, y + 1, -1);
			}
			if (!this.WallExist(x - 1, y, "Shadow"))
			{
				this.setShadow(x, y, -1);
				this.setShadow(x, y + 1, -1);
			}
		}
		else if (!this.WallExist(x + 1, y, "Shadow") && !this.WallExist(x - 1, y, "Shadow"))
		{
			if (!this.WallExist(x, y + 1, "Shadow"))
			{
				this.setShadow(x, y, -1);
				this.setShadow(x, y + 1, -1);
				this.setShadow(x + 1, y + 1, -1);
			}
			if (!this.WallExist(x, y - 1, "Shadow"))
			{
				this.setShadow(x + 1, y, -1);
				this.setShadow(x, y, -1);
			}
		}
		this.DestroyDoorAloneShadows(x, y);
		this.tilemapShadows.Build();
	}

	public void DestroyDoorAloneShadows(int x, int y)
	{
		if (!this.WallExist(x + 1, y, "Shadow") && !this.WallExist(x - 1, y, "Shadow") && !this.WallExist(x, y + 1, "Shadow") && !this.WallExist(x, y - 1, "Shadow"))
		{
			this.setShadow(x, y, -1);
			this.setShadow(x, y + 1, -1);
			this.setShadow(x + 1, y, -1);
			this.setShadow(x + 1, y + 1, -1);
		}
	}

	public void Regen()
	{
		GameObject.Find("A*").GetComponent<AstarPath>().Scan(null);
		this.cantRegen = false;
	}

	public void PrisonWallDownCheck(int x, int y)
	{
		bool flag = false;
		if ((this.WallExist(x + 1, y) || this.WallExist(x - 1, y)) && (this.WallExist(x, y + 1) || this.WallExist(x, y - 1)))
		{
			flag = true;
		}
		if (this.tileArray[x, y].prison > 0)
		{
			foreach (PrisonBroken prisonBroken in this.prisonsBroken)
			{
				if (prisonBroken.prisonID == this.tileArray[x, y].prison && prisonBroken.chunkID == this.tileArray[x, y].chunkID)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			PrisonBroken prisonBroken2 = new PrisonBroken();
			prisonBroken2.chunkID = this.tileArray[x, y].chunkID;
			prisonBroken2.prisonID = this.tileArray[x, y].prison;
			this.prisonsBroken.Add(prisonBroken2);
			foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
			{
				if (keyValuePair.Value.objectName == "Door")
				{
					Door door = (Door)keyValuePair.Value;
					if (door.locked && door.prisonDoor == this.tileArray[x, y].prison && door.startingChunk == this.tileArray[x, y].chunkID)
					{
						if (door.prisonObject > 0 && !door.prisonWallDown)
						{
							door.FreeFromPrison("Wall");
						}
						door.prisonWallDown = true;
					}
				}
			}
		}
	}

	public TileData GetTileData(Vector3 pos)
	{
		int num;
		int num2;
		this.gc.tileInfo.tilemapFloors.GetTileAtPosition(pos, out num, out num2);
		if (num < 0)
		{
			num = 0;
		}
		else if (num > 159)
		{
			num = 159;
		}
		if (num2 < 0)
		{
			num2 = 0;
		}
		else if (num2 > 159)
		{
			num2 = 159;
		}
		TileData tileData = this.gc.tileInfo.tileArray[num, num2];
		tileData.posX = num;
		tileData.posY = num2;
		return tileData;
	}

	public TileData GetTileDataAndNearWater(Agent myAgent)
	{
		int num;
		int num2;
		this.gc.tileInfo.tilemapFloors.GetTileAtPosition(myAgent.tr.position, out num, out num2);
		if (this.gc.tileInfo.tileArray[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else if (this.gc.tileInfo.tileArray[Mathf.Clamp(num + 1, 0, 159), Mathf.Clamp(num2 + 1, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else if (this.gc.tileInfo.tileArray[Mathf.Clamp(num + 1, 0, 159), Mathf.Clamp(num2 - 1, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else if (this.gc.tileInfo.tileArray[Mathf.Clamp(num + 1, 0, 159), Mathf.Clamp(num2, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else if (this.gc.tileInfo.tileArray[Mathf.Clamp(num - 1, 0, 159), Mathf.Clamp(num2 + 1, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else if (this.gc.tileInfo.tileArray[Mathf.Clamp(num - 1, 0, 159), Mathf.Clamp(num2 - 1, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else if (this.gc.tileInfo.tileArray[Mathf.Clamp(num - 1, 0, 159), Mathf.Clamp(num2, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else if (this.gc.tileInfo.tileArray[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2 + 1, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else if (this.gc.tileInfo.tileArray[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2 - 1, 0, 159)].water)
		{
			myAgent.nearWater = true;
		}
		else
		{
			myAgent.nearWater = false;
		}
		TileData tileData = this.gc.tileInfo.tileArray[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2, 0, 159)];
		tileData.posX = num;
		tileData.posY = num2;
		return tileData;
	}

	public TileData GetTileDataInt(int xPosition, int yPosition)
	{
		if (xPosition < 0)
		{
			xPosition = 0;
		}
		else if (xPosition > 159)
		{
			xPosition = 159;
		}
		if (yPosition < 0)
		{
			yPosition = 0;
		}
		else if (yPosition > 159)
		{
			yPosition = 159;
		}
		TileData tileData = this.gc.tileInfo.tileArray[xPosition, yPosition];
		tileData.posX = xPosition;
		tileData.posY = yPosition;
		return tileData;
	}

	public void RefreshPenalties(Vector3 nearPosition)
	{
		foreach (KeyValuePair<int, GameObject> keyValuePair in this.gc.floorPenaltiesDic)
		{
			GameObject value = keyValuePair.Value;
			if (Vector2.Distance(nearPosition, value.transform.position) < 10f)
			{
				value.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
				value.GetComponent<GraphUpdateScene>().Apply();
			}
		}
	}

	public void TurnOffLights(int chunkID)
	{
		for (int i = 0; i < this.gc.lightRealsList.Count; i++)
		{
			if (this.gc.lightRealsList[i].startingChunk == chunkID)
			{
				this.gc.lightRealsList[i].gameObject.SetActive(false);
			}
		}
		if (this.gc.serverPlayer && this.gc.multiplayerMode && this.gc.playerAgent != null)
		{
			this.gc.playerAgent.objectMult.CallRpcTurnOffLights(chunkID);
			this.lightsOffList.Add(chunkID);
		}
	}

	public bool IsIndoors(Vector3 pos)
	{
		return this.IsIndoors(pos, true);
	}

	public bool IsIndoors(Vector3 pos, bool includeClearFloors)
	{
		if (this.gc.levelShape == 2)
		{
			return true;
		}
		int num;
		int num2;
		this.gc.tileInfo.tilemapWalls.GetTileAtPosition(pos, out num, out num2);
		if (num < 0)
		{
			num = 0;
		}
		else if (num > 159)
		{
			num = 159;
		}
		if (num2 < 0)
		{
			num2 = 0;
		}
		else if (num2 > 159)
		{
			num2 = 159;
		}
		return this.tilemapFloors.GetTile(num, num2, 0) > 0 || (this.tileArray[num, num2].floorMaterial == "ClearFloor" && includeClearFloors);
	}

	public GameObject IsOverlapping(Vector2 pos, string myTag)
	{
		return this.IsOverlapping(pos, myTag, 0f);
	}

	public GameObject IsOverlapping(Vector2 pos, string myTag, float circleRadius)
	{
		int num;
		if (circleRadius == 0f)
		{
			num = Physics2D.OverlapPointNonAlloc(pos, this.hitsAlloc);
		}
		else
		{
			num = Physics2D.OverlapCircleNonAlloc(pos, circleRadius, this.hitsAlloc);
		}
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (myTag == "Anything")
			{
				if (collider2D.CompareTag("Wall") || collider2D.CompareTag("ObjectReal") || collider2D.CompareTag("ObjectRealSprite") || collider2D.CompareTag("Danger") || collider2D.CompareTag("Hole") || collider2D.CompareTag("ConveyorBelt") || collider2D.CompareTag("Water") || collider2D.CompareTag("ItemImage"))
				{
					return collider2D.gameObject;
				}
			}
			else if (collider2D.CompareTag(myTag))
			{
				return collider2D.gameObject;
			}
		}
		return null;
	}

	public GameObject IsOverlappingObject(Vector2 pos, string myTag, string objectName)
	{
		int num = Physics2D.OverlapPointNonAlloc(pos, this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.CompareTag(myTag) && (collider2D.GetComponent<PlayfieldObject>().objectName == objectName || objectName == "Any"))
			{
				return collider2D.gameObject;
			}
		}
		return null;
	}

	public GameObject IsOverlappingBlocker(Vector2 pos)
	{
		int num = Physics2D.OverlapPointNonAlloc(pos, this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.CompareTag("Wall"))
			{
				return collider2D.gameObject;
			}
			if (collider2D.CompareTag("ObjectReal"))
			{
				string objectName = collider2D.GetComponent<PlayfieldObject>().objectName;
				if (objectName == "Door" || objectName == "Window")
				{
					return collider2D.gameObject;
				}
			}
		}
		return null;
	}

	public bool IsOverlappingBattlingAgent(Vector2 pos)
	{
		int num = Physics2D.OverlapPointNonAlloc(pos, this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.CompareTag("Wall"))
			{
				return true;
			}
			if (collider2D.CompareTag("ObjectReal"))
			{
				return true;
			}
			if (collider2D.CompareTag("Hole"))
			{
				return true;
			}
		}
		return false;
	}

	public void DeterminePrivateProperty()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.objectMult.modProtectsProperty == 1 && agent.ownerID > 0)
			{
				for (int j = 0; j < this.loadLevel.levelSizeAxis * 16; j++)
				{
					for (int k = 0; k < this.loadLevel.levelSizeAxis * 16; k++)
					{
						if (this.tileArray[j, k].owner == agent.ownerID && this.tileArray[j, k].chunkID == agent.startingChunk)
						{
							this.tileArray[j, k].privateProperty = agent.ownerID;
							this.tilemapOverlays.SetTile(j, k, 0, 0);
							Vector2 vector = new Vector2((float)j * 0.64f, (float)k * 0.64f);
							if (this.IsOverlapping(vector, "FloorPenalty"))
							{
								GameObject gameObject = this.IsOverlapping(vector, "FloorPenalty");
								if (!list.Contains(gameObject))
								{
									gameObject.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
									gameObject.GetComponent<GraphUpdateScene>().Apply();
									list.Add(gameObject);
								}
							}
						}
					}
				}
			}
		}
		foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
		{
			if (keyValuePair.Value != null)
			{
				Vector3 vector2;
				if (keyValuePair.Value.direction == "W")
				{
					vector2 = new Vector3(keyValuePair.Value.tr.position.x - 0.02f, keyValuePair.Value.tr.position.y - 0.2f, keyValuePair.Value.tr.position.z);
				}
				else if (keyValuePair.Value.direction == "E")
				{
					vector2 = new Vector3(keyValuePair.Value.tr.position.x + 0.02f, keyValuePair.Value.tr.position.y - 0.2f, keyValuePair.Value.tr.position.z);
				}
				else if (keyValuePair.Value.direction == "N")
				{
					vector2 = new Vector3(keyValuePair.Value.tr.position.x, keyValuePair.Value.tr.position.y - 0.16f, keyValuePair.Value.tr.position.z);
				}
				else
				{
					vector2 = new Vector3(keyValuePair.Value.tr.position.x, keyValuePair.Value.tr.position.y - 0.2f, keyValuePair.Value.tr.position.z);
				}
				int num;
				int num2;
				this.tilemapFloors.GetTileAtPosition(vector2, out num, out num2);
				if (this.tileArray[num, num2].owner > 0 && keyValuePair.Value.owner == 0 && this.gc.levelType != "HomeBase")
				{
					keyValuePair.Value.Networkowner = this.tileArray[num, num2].owner;
				}
				if (keyValuePair.Value.objectName == "Door")
				{
					Door door = (Door)keyValuePair.Value;
					if (door.locked)
					{
						for (int l = 0; l < this.loadLevel.levelSizeAxis * 16; l++)
						{
							for (int m = 0; m < this.loadLevel.levelSizeAxis * 16; m++)
							{
								if (this.tileArray[l, m].owner == door.owner && this.tileArray[l, m].chunkID == door.startingChunk)
								{
									this.tileArray[l, m].privateProperty = door.owner;
									this.tilemapOverlays.SetTile(l, m, 0, 0);
								}
							}
						}
					}
				}
			}
		}
		foreach (KeyValuePair<int, Item> keyValuePair2 in this.gc.itemDic)
		{
			int num3;
			int num4;
			this.tilemapFloors.GetTileAtPosition(keyValuePair2.Value.tr.position, out num3, out num4);
			if (this.tileArray[num3, num4].owner > 0 && keyValuePair2.Value.startingOwner == 0 && keyValuePair2.Value.invItem.canHaveStartingOwner)
			{
				keyValuePair2.Value.startingOwner = this.tileArray[num3, num4].owner;
			}
		}
	}

	public void DeterminePrisons()
	{
		foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
		{
			if (keyValuePair.Value != null)
			{
				int num;
				int num2;
				this.tilemapFloors.GetTileAtPosition(keyValuePair.Value.tr.position, out num, out num2);
				if (keyValuePair.Value.objectName == "Door")
				{
					Door door = (Door)keyValuePair.Value;
					if (door.locked && this.tileArray[num, num2].prison > 0)
					{
						door.prisonDoor = this.tileArray[num, num2].prison;
						door.graphUpdateScene.setTag = 5;
						door.graphUpdateScene.Apply();
					}
				}
				if (this.tileArray[num, num2].prison > 0)
				{
					keyValuePair.Value.NetworkprisonObject = this.tileArray[num, num2].prison;
				}
			}
		}
		foreach (KeyValuePair<int, Item> keyValuePair2 in this.gc.itemDic)
		{
			int num3;
			int num4;
			this.tilemapFloors.GetTileAtPosition(keyValuePair2.Value.tr.position, out num3, out num4);
			if (this.tileArray[num3, num4].prison > 0)
			{
				keyValuePair2.Value.prisonObject = this.tileArray[num3, num4].prison;
			}
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent != null)
			{
				int num5;
				int num6;
				this.tilemapFloors.GetTileAtPosition(agent.tr.position, out num5, out num6);
				if (this.tileArray[num5, num6].prison > 0)
				{
					agent.prisoner = this.tileArray[num5, num6].prison;
				}
			}
		}
		for (int j = 0; j < this.loadLevel.levelSizeAxis * 16; j++)
		{
			for (int k = 0; k < this.loadLevel.levelSizeAxis * 16; k++)
			{
				if (this.tileArray[j, k].prison > 0)
				{
					this.tilemapOverlays.SetTile(j, k, 1, 0);
				}
			}
		}
	}

	public bool SafeToWalk(Agent myAgent, Vector3 myPos)
	{
		TileData tileData = this.GetTileData(myPos);
		bool flag = true;
		if (this.IsOverlapping(myPos, "ObjectReal") || this.IsOverlapping(myPos, "ObjectRealSprite") || this.IsOverlapping(myPos, "ItemImage") || this.IsOverlapping(myPos, "Wall") || this.IsOverlapping(myPos, "Danger") || this.IsOverlapping(myPos, "Hole") || this.IsOverlapping(myPos, "ConveyorBelt"))
		{
			flag = false;
		}
		else if (this.WallExist(tileData.posX, tileData.posY))
		{
			flag = false;
		}
		else if (tileData.owner > 0 && tileData.owner != myAgent.ownerID)
		{
			flag = false;
		}
		else if (tileData.owner > 0 && tileData.owner == myAgent.ownerID && tileData.chunkID != myAgent.startingChunk)
		{
			flag = false;
		}
		else if (tileData.prison > 0 && tileData.prison != myAgent.prisoner)
		{
			flag = false;
		}
		else if (tileData.prison > 0 && tileData.prison == myAgent.prisoner && tileData.chunkID != myAgent.startingChunk)
		{
			flag = false;
		}
		else if (tileData.hole)
		{
			flag = false;
		}
		else if (tileData.conveyorBelt)
		{
			flag = false;
		}
		else if (tileData.dangerousToWalk)
		{
			flag = false;
		}
		return flag;
	}

	public bool PossibleToWalk(Agent myAgent, Vector3 myPos)
	{
		TileData tileData = this.GetTileData(myPos);
		bool flag = true;
		if (this.IsOverlapping(myPos, "ObjectReal") || this.IsOverlapping(myPos, "ObjectRealSprite") || this.IsOverlapping(myPos, "Wall") || this.IsOverlapping(myPos, "Hole"))
		{
			flag = false;
		}
		else if (this.WallExist(tileData.posX, tileData.posY))
		{
			flag = false;
		}
		else if (tileData.prison > 0 && tileData.prison != myAgent.prisoner && !tileData.prisonOpened)
		{
			flag = false;
		}
		else if (tileData.prison > 0 && tileData.prison == myAgent.prisoner && tileData.chunkID != myAgent.startingChunk && !tileData.prisonOpened)
		{
			flag = false;
		}
		else if (tileData.hole)
		{
			flag = false;
		}
		return flag;
	}

	public Vector2 GetFleeLocation(Agent fleeingAgent, Vector3 dangerPosition)
	{
		fleeingAgent.finalDestObject = null;
		float num = 0f;
		float num2 = 0f;
		if (dangerPosition.x >= fleeingAgent.tr.position.x)
		{
			num = (float)((int)(global::UnityEngine.Random.Range(0.64f, dangerPosition.x) / 0.64f)) * 0.64f;
		}
		if (dangerPosition.x < fleeingAgent.tr.position.x)
		{
			num = (float)((int)(global::UnityEngine.Random.Range(fleeingAgent.tr.position.x, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f;
		}
		if (dangerPosition.y >= fleeingAgent.tr.position.y)
		{
			num2 = (float)((int)(global::UnityEngine.Random.Range(0.64f, dangerPosition.y) / 0.64f)) * 0.64f;
		}
		if (dangerPosition.y < fleeingAgent.tr.position.y)
		{
			num2 = (float)((int)(global::UnityEngine.Random.Range(fleeingAgent.tr.position.y, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f;
		}
		return new Vector2(num, num2);
	}

	public Vector2 FindRandLocation(Agent searcher)
	{
		return this.FindRandLocation(searcher, false);
	}

	public Vector2 FindRandLocation(Agent searcher, bool includeOwned)
	{
		searcher.finalDestObject = null;
		for (int i = 0; i < 50; i++)
		{
			float num = 1.28f;
			float num2 = this.gc.loadLevel.levelSizePixels - 1.28f;
			float num3 = 1.28f;
			float num4 = this.gc.loadLevel.levelSizePixels - 1.28f;
			if (this.gc.levelType == "HomeBase")
			{
				num = 42f;
				num2 = 69f;
				num3 = 39.5f;
				num4 = 67f;
			}
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num, num2) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num3, num4) / 0.64f)) * 0.64f);
			bool flag = false;
			TileData tileData = this.GetTileData(vector);
			GameObject gameObject = this.IsOverlapping(vector, "Danger");
			bool flag2 = false;
			if (gameObject != null && gameObject.GetComponent<Danger>().dangerType == "Minor")
			{
				flag2 = true;
			}
			if (flag2)
			{
			}
			if (this.IsOverlapping(vector, "ObjectReal") || this.IsOverlapping(vector, "ObjectRealSprite") || this.IsOverlapping(vector, "ItemImage") || this.IsOverlapping(vector, "Wall") || this.IsOverlapping(vector, "Danger") || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "Water") || this.IsOverlapping(vector, "ConveyorBelt"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY))
			{
				flag = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID == 0)
			{
				flag = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID != 0 && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner != searcher.ownerID)
			{
				flag = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner == searcher.ownerID && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.prison > 0 && tileData.prison != searcher.prisoner)
			{
				flag = true;
			}
			else if (tileData.prison > 0 && tileData.prison == searcher.prisoner && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag = true;
			}
			if (!flag)
			{
				return vector;
			}
		}
		return searcher.tr.position;
	}

	public Vector2 FindRandLocationGeneral()
	{
		return this.FindRandLocationGeneral(0f);
	}

	public Vector2 FindRandLocationGeneral(float awayFromObjectsRadius)
	{
		for (int i = 0; i < 50; i++)
		{
			float num = 1.28f;
			float num2 = this.gc.loadLevel.levelSizePixels - 1.28f;
			float num3 = 1.28f;
			float num4 = this.gc.loadLevel.levelSizePixels - 1.28f;
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num, num2) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num3, num4) / 0.64f)) * 0.64f);
			bool flag = false;
			TileData tileData = this.GetTileData(vector);
			GameObject gameObject = this.IsOverlapping(vector, "Danger");
			bool flag2 = false;
			if (gameObject != null && gameObject.GetComponent<Danger>().dangerType == "Minor")
			{
				flag2 = true;
			}
			if (flag2)
			{
			}
			if (awayFromObjectsRadius > 0f && (this.IsOverlapping(vector, "ObjectReal", awayFromObjectsRadius) || this.IsOverlapping(vector, "ObjectRealSprite", awayFromObjectsRadius) || this.IsOverlapping(vector, "ItemImage", awayFromObjectsRadius) || this.IsOverlapping(vector, "Wall", awayFromObjectsRadius) || this.IsOverlapping(vector, "Hole", awayFromObjectsRadius) || this.IsOverlapping(vector, "Water", awayFromObjectsRadius) || this.IsOverlapping(vector, "ConveyorBelt", awayFromObjectsRadius)))
			{
				flag = true;
			}
			if (this.IsOverlapping(vector, "ObjectReal") || this.IsOverlapping(vector, "ObjectRealSprite") || this.IsOverlapping(vector, "ItemImage") || this.IsOverlapping(vector, "Wall") || this.IsOverlapping(vector, "Danger") || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "Water") || this.IsOverlapping(vector, "ConveyorBelt"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY))
			{
				flag = true;
			}
			else if (tileData.owner > 0)
			{
				flag = true;
			}
			else if (tileData.prison > 0)
			{
				flag = true;
			}
			else if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.ice)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag = true;
			}
			if (!flag)
			{
				return vector;
			}
		}
		return Vector2.zero;
	}

	public Vector2 FindRandLocationNearWall(float awayFromObjectsRadius)
	{
		for (int i = 0; i < 50; i++)
		{
			float num = 1.28f;
			float num2 = this.gc.loadLevel.levelSizePixels - 1.28f;
			float num3 = 1.28f;
			float num4 = this.gc.loadLevel.levelSizePixels - 1.28f;
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num, num2) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num3, num4) / 0.64f)) * 0.64f);
			bool flag = false;
			TileData tileData = this.GetTileData(vector);
			GameObject gameObject = this.IsOverlapping(vector, "Danger");
			bool flag2 = false;
			if (gameObject != null && gameObject.GetComponent<Danger>().dangerType == "Minor")
			{
				flag2 = true;
			}
			if (flag2)
			{
			}
			if (awayFromObjectsRadius > 0f && (this.IsOverlapping(vector, "ObjectReal", awayFromObjectsRadius) || this.IsOverlapping(vector, "ObjectRealSprite", awayFromObjectsRadius) || this.IsOverlapping(vector, "ItemImage", awayFromObjectsRadius) || !this.IsOverlapping(vector, "Wall", awayFromObjectsRadius) || this.IsOverlapping(vector, "Hole", awayFromObjectsRadius) || this.IsOverlapping(vector, "Water", awayFromObjectsRadius) || this.IsOverlapping(vector, "ConveyorBelt", awayFromObjectsRadius)))
			{
				flag = true;
			}
			if (this.IsOverlapping(vector, "ObjectReal") || this.IsOverlapping(vector, "ObjectRealSprite") || this.IsOverlapping(vector, "ItemImage") || this.IsOverlapping(vector, "Wall") || this.IsOverlapping(vector, "Danger") || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "Water") || this.IsOverlapping(vector, "ConveyorBelt"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY))
			{
				flag = true;
			}
			else if (tileData.owner > 0)
			{
				flag = true;
			}
			else if (tileData.prison > 0)
			{
				flag = true;
			}
			else if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.ice)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag = true;
			}
			if (!flag)
			{
				return vector;
			}
		}
		return Vector2.zero;
	}

	public Vector2 FindLocationNearLocation(Vector2 pos, Agent myAgent, float rangeNear, float rangeFar, bool accountForObstacles, bool notInside)
	{
		for (int i = 0; i < 50; i++)
		{
			float num = global::UnityEngine.Random.Range(rangeNear, rangeFar);
			float num2 = global::UnityEngine.Random.Range(rangeNear, rangeFar);
			if (this.gc.percentChance(50))
			{
				num = -num;
			}
			if (this.gc.percentChance(50))
			{
				num2 = -num2;
			}
			bool flag = false;
			Vector2 vector = new Vector2(pos.x + num, pos.y + num2);
			TileData tileData = this.GetTileData(vector);
			if ((this.IsOverlapping(vector, "ObjectReal") || this.IsOverlapping(vector, "ObjectRealSprite") || this.IsOverlapping(vector, "ItemImage") || this.IsOverlapping(vector, "Wall") || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "Water") || this.IsOverlapping(vector, "ConveyorBelt")) && accountForObstacles)
			{
				flag = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY) && accountForObstacles)
			{
				flag = true;
			}
			else if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag = true;
			}
			else if (myAgent != null && accountForObstacles)
			{
				if (tileData.prison != myAgent.prisoner && !tileData.prisonOpened)
				{
					flag = true;
				}
				else if (!myAgent.movement.HasLOSPosition360IncludingObjects(vector))
				{
					flag = true;
				}
			}
			else if (!accountForObstacles && (this.GetWallMaterial(vector.x, vector.y) == "Border" || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "Water") || this.IsOverlapping(vector, "ConveyorBelt")))
			{
				flag = true;
			}
			if (notInside && this.IsIndoors(vector))
			{
				flag = true;
			}
			if (!flag)
			{
				return vector;
			}
		}
		return pos;
	}

	public Vector2 FindCuriousObjectLocation(PlayfieldObject myObject)
	{
		Vector2 vector = myObject.tr.position;
		if (myObject.observeLocation != Vector3.zero)
		{
			vector = myObject.observeLocation;
		}
		return vector;
	}

	public Vector2 FindSearchLocation(Agent searcher, Agent fugitive)
	{
		if (this.gc.levelFeeling == "HarmAtIntervals")
		{
			return this.FindWanderLocation(searcher);
		}
		searcher.finalDestObject = null;
		Relationship relationship = searcher.relationships.RelDic[fugitive.UID];
		float lastSawAngle = relationship.lastSawAngle;
		Vector2 vector = relationship.lastSawPosition;
		float num = 5.4f;
		float num2 = 10f;
		int num3 = 0;
		for (int i = 0; i < 50; i++)
		{
			float num4 = global::UnityEngine.Random.Range(num, num2);
			searcher.agentHelperTr.position = searcher.tr.position;
			searcher.agentHelperTr.eulerAngles = new Vector3(0f, 0f, lastSawAngle - 90f);
			searcher.agentHelperTr.Translate(Vector2.up * num4, Space.Self);
			Vector2 vector2 = new Vector2(searcher.agentHelperTr.position.x, searcher.agentHelperTr.position.y);
			bool flag = false;
			TileData tileData = this.GetTileData(vector2);
			if (this.IsOverlapping(vector2, "ObjectReal") || this.IsOverlapping(vector2, "ObjectRealSprite") || this.IsOverlapping(vector2, "ItemImage") || this.IsOverlapping(vector2, "Wall") || this.IsOverlapping(vector2, "Hole") || this.IsOverlapping(vector2, "Water") || this.IsOverlapping(vector2, "ConveyorBelt") || this.IsOverlapping(vector2, "Danger"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY))
			{
				flag = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID == 0)
			{
				flag = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID != 0 && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner != searcher.ownerID)
			{
				flag = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner == searcher.ownerID && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.prison > 0 && tileData.prison != searcher.prisoner)
			{
				flag = true;
			}
			else if (tileData.prison > 0 && tileData.prison == searcher.prisoner && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag = true;
			}
			else if (!searcher.movement.HasLOSPositionNormal(vector2))
			{
				if (num3 < 2)
				{
					num /= 1.4f;
					num2 /= 1.4f;
					num3++;
					flag = true;
				}
				else
				{
					vector2 = vector;
				}
			}
			if (!flag)
			{
				return vector2;
			}
		}
		return searcher.tr.position;
	}

	public Vector2 FindWanderLocation(Agent searcher)
	{
		return this.FindWanderLocation(searcher, false);
	}

	public Vector2 FindWanderLocation(Agent searcher, bool mustStayIndoors)
	{
		searcher.finalDestObject = null;
		bool flag = false;
		if (searcher.brain.Goals[0].SubGoals.Count > 0 && searcher.brain.Goals[0].SubGoals[0].goalName == "Search")
		{
			flag = true;
		}
		bool flag2 = false;
		if (this.gc.levelFeeling == "HarmAtIntervals" || mustStayIndoors)
		{
			flag2 = true;
		}
		for (int i = 0; i < 50; i++)
		{
			float num = Mathf.Clamp(searcher.startingPosition.x - 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num2 = Mathf.Clamp(searcher.startingPosition.x + 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num3 = Mathf.Clamp(searcher.startingPosition.y - 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num4 = Mathf.Clamp(searcher.startingPosition.y + 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num, num2) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num3, num4) / 0.64f)) * 0.64f);
			bool flag3 = false;
			TileData tileData = this.GetTileData(vector);
			GameObject gameObject = this.IsOverlapping(vector, "Danger");
			bool flag4 = false;
			if (gameObject != null && gameObject.GetComponent<Danger>().dangerType == "Minor")
			{
				flag4 = true;
			}
			if (this.IsOverlapping(vector, "ObjectReal") || this.IsOverlapping(vector, "ObjectRealSprite") || this.IsOverlapping(vector, "ItemImage") || this.IsOverlapping(vector, "Wall") || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "Water") || this.IsOverlapping(vector, "ConveyorBelt") || this.IsOverlapping(vector, "Danger"))
			{
				flag3 = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY))
			{
				flag3 = true;
			}
			else if (flag && flag4)
			{
				flag3 = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID == 0)
			{
				flag3 = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID != 0 && tileData.chunkID != searcher.startingChunk)
			{
				flag3 = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner != searcher.ownerID)
			{
				flag3 = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner == searcher.ownerID && tileData.chunkID != searcher.startingChunk)
			{
				flag3 = true;
			}
			else if (tileData.prison > 0 && tileData.prison != searcher.prisoner)
			{
				flag3 = true;
			}
			else if (tileData.prison > 0 && tileData.prison == searcher.prisoner && tileData.chunkID != searcher.startingChunk)
			{
				flag3 = true;
			}
			else if (searcher.movement.HasLOSPosition360(vector))
			{
				flag3 = true;
			}
			else if (tileData.hole)
			{
				flag3 = true;
			}
			else if (tileData.water)
			{
				flag3 = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag3 = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag3 = true;
			}
			if (flag2 && !this.IsIndoors(vector))
			{
				flag3 = true;
			}
			if (!flag3)
			{
				return vector;
			}
		}
		return searcher.tr.position;
	}

	public Vector2 FindWanderLocationCop(Agent searcher, bool canBeInView)
	{
		searcher.finalDestObject = null;
		for (int i = 0; i < 50; i++)
		{
			float num = Mathf.Clamp(searcher.startingPosition.x - 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num2 = Mathf.Clamp(searcher.startingPosition.x + 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num3 = Mathf.Clamp(searcher.startingPosition.y - 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num4 = Mathf.Clamp(searcher.startingPosition.y + 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num, num2) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num3, num4) / 0.64f)) * 0.64f);
			bool flag = false;
			TileData tileData = this.GetTileData(vector);
			GameObject gameObject = this.IsOverlapping(vector, "Danger");
			if (!(gameObject != null) || gameObject.GetComponent<Danger>().dangerType == "Minor")
			{
			}
			if (this.IsOverlapping(vector, "ObjectReal") || this.IsOverlapping(vector, "ObjectRealSprite") || this.IsOverlapping(vector, "ItemImage") || this.IsOverlapping(vector, "Wall") || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "Water") || this.IsOverlapping(vector, "ConveyorBelt") || this.IsOverlapping(vector, "Danger"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY))
			{
				flag = true;
			}
			else if (tileData.owner > 0)
			{
				flag = true;
			}
			else if (tileData.prison > 0)
			{
				flag = true;
			}
			else if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag = true;
			}
			else if (!canBeInView)
			{
				if (searcher.movement.HasLOSPosition360(vector))
				{
					flag = true;
				}
			}
			else if (canBeInView && Vector2.Distance(searcher.tr.position, vector) < 4f)
			{
				flag = true;
			}
			if (!flag)
			{
				return vector;
			}
		}
		if (!canBeInView)
		{
			return this.FindWanderLocationCop(searcher, true);
		}
		return searcher.tr.position;
	}

	public Vector2 FindFleeDangerLocation(Agent searcher, Danger dangerSource, bool runFar)
	{
		searcher.finalDestObject = null;
		Vector2 vector = Vector2.zero;
		if (runFar)
		{
			vector = searcher.tr.position;
		}
		for (int i = 0; i < 50; i++)
		{
			Vector2 vector2 = Vector2.zero;
			if (dangerSource != null)
			{
				if (!runFar)
				{
					vector2 = this.GetFleeLocation(searcher, dangerSource.tr.position);
				}
				else
				{
					vector2 = new Vector2((float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f);
				}
			}
			else
			{
				vector2 = new Vector2((float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f);
			}
			bool flag = false;
			TileData tileData = this.GetTileData(vector2);
			if (this.IsOverlapping(vector2, "ObjectReal") || this.IsOverlapping(vector2, "ObjectRealSprite") || this.IsOverlapping(vector2, "ItemImage") || this.IsOverlapping(vector2, "Wall") || this.IsOverlapping(vector2, "Hole") || this.IsOverlapping(vector2, "Water") || this.IsOverlapping(vector2, "ConveyorBelt") || this.IsOverlapping(vector2, "Danger"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY))
			{
				flag = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID == 0)
			{
				flag = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID != 0 && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner != searcher.ownerID)
			{
				flag = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner == searcher.ownerID && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.prison > 0 && tileData.prison != searcher.prisoner)
			{
				flag = true;
			}
			else if (tileData.prison > 0 && tileData.prison == searcher.prisoner && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (runFar && Vector2.Distance(searcher.tr.position, vector2) < 30f)
			{
				flag = true;
			}
			else if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag = true;
			}
			if (!flag)
			{
				if (Vector2.Distance(searcher.tr.position, vector2) < Vector2.Distance(searcher.tr.position, vector))
				{
					if (!runFar)
					{
						vector = vector2;
					}
				}
				else if (runFar)
				{
					vector = vector2;
				}
			}
		}
		if (vector == Vector2.zero)
		{
			return this.FindRandLocation(searcher);
		}
		return vector;
	}

	public Vector2 FindFleeAgentLocation(Agent searcher, PlayfieldObject pursuer)
	{
		searcher.finalDestObject = null;
		for (int i = 0; i < 50; i++)
		{
			Vector2 vector = Vector2.zero;
			vector = this.GetFleeLocation(searcher, pursuer.tr.position);
			bool flag = false;
			TileData tileData = this.GetTileData(vector);
			if (this.IsOverlapping(vector, "ObjectReal") || this.IsOverlapping(vector, "ObjectRealSprite") || this.IsOverlapping(vector, "ItemImage") || this.IsOverlapping(vector, "Wall") || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "ConveyorBelt") || this.IsOverlapping(vector, "Danger"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData.posX, tileData.posY))
			{
				flag = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID == 0)
			{
				flag = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID != 0 && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner != searcher.ownerID)
			{
				flag = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner == searcher.ownerID && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.prison > 0 && tileData.prison != searcher.prisoner)
			{
				flag = true;
			}
			else if (tileData.prison > 0 && tileData.prison == searcher.prisoner && tileData.chunkID != searcher.startingChunk)
			{
				flag = true;
			}
			else if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk)
			{
				flag = true;
			}
			else if (Vector2.Distance(pursuer.tr.position, vector) < 6f)
			{
				flag = true;
			}
			else if (Vector2.Distance(pursuer.tr.position, vector) < Vector2.Distance(pursuer.tr.position, searcher.tr.position))
			{
				flag = true;
			}
			if (!flag)
			{
				return vector;
			}
		}
		return this.FindRandLocation(searcher);
	}

	public void DirtyWalls()
	{
		this.DirtyWalls(0.1f);
	}

	public void DirtyWalls(float timeLength)
	{
		this.wallsDirtied = true;
		this.numWallsDirtied++;
		base.StartCoroutine(this.DirtyWalls2(timeLength));
	}

	public IEnumerator DirtyWalls2(float timeLength)
	{
		yield return new WaitForSeconds(timeLength);
		this.numWallsDirtied--;
		if (this.numWallsDirtied == 0)
		{
			this.wallsDirtied = false;
		}
		yield break;
	}

	public void CreateLake(Vector2 pos, int expandLevel, int expandLimit, string lakeType)
	{
		if (expandLevel >= expandLimit)
		{
			return;
		}
		if (lakeType == "Water" && this.GetTileData(pos).water && expandLevel != 0)
		{
			return;
		}
		if (lakeType == "Ice" && this.GetTileData(pos).ice && expandLevel != 0)
		{
			return;
		}
		if (this.GetTileData(pos).organic && expandLevel != 0)
		{
			return;
		}
		TileData tileData = this.GetTileData(pos);
		if (tileData.wallMaterial != string.Empty && !tileData.destroyedWall)
		{
			return;
		}
		for (int i = -2; i < 3; i++)
		{
			for (int j = -2; j < 3; j++)
			{
				if (this.tileArray[tileData.posX + i, tileData.posY + j].wallMaterial != string.Empty || (this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != "Water" && this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != "Ice" && this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != string.Empty))
				{
					return;
				}
			}
		}
		this.CreateLakeTile(new Vector2(pos.x, pos.y), lakeType);
		expandLevel++;
		if (expandLevel >= expandLimit)
		{
			return;
		}
		this.CreateLake(new Vector2(pos.x + 0.64f, pos.y), expandLevel, expandLimit, lakeType);
		this.CreateLake(new Vector2(pos.x, pos.y + 0.64f), expandLevel, expandLimit, lakeType);
		this.CreateLake(new Vector2(pos.x - 0.64f, pos.y), expandLevel, expandLimit, lakeType);
		this.CreateLake(new Vector2(pos.x, pos.y - 0.64f), expandLevel, expandLimit, lakeType);
		this.CreateLake(new Vector2(pos.x + 0.64f, pos.y + 0.64f), expandLevel, expandLimit, lakeType);
		this.CreateLake(new Vector2(pos.x - 0.64f, pos.y + 0.64f), expandLevel, expandLimit, lakeType);
		this.CreateLake(new Vector2(pos.x - 0.64f, pos.y - 0.64f), expandLevel, expandLimit, lakeType);
		this.CreateLake(new Vector2(pos.x + 0.64f, pos.y - 0.64f), expandLevel, expandLimit, lakeType);
	}

	public bool CreateLakeTile(Vector2 pos, string lakeType)
	{
		TileData tileData = this.GetTileData(pos);
		if (tileData.hole || tileData.conveyorBelt || (tileData.wallMaterial != string.Empty && !tileData.destroyedWall))
		{
			return false;
		}
		for (int i = -2; i < 3; i++)
		{
			for (int j = -2; j < 3; j++)
			{
				if (this.tileArray[tileData.posX + i, tileData.posY + j].wallMaterial != string.Empty || (this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != "Water" && this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != "Ice" && this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != string.Empty))
				{
					return false;
				}
			}
		}
		GameObject gameObject = this.IsOverlapping(pos, "ObjectRealSprite");
		if (gameObject != null)
		{
			return false;
		}
		if (lakeType == "Water" && tileData.water)
		{
			return false;
		}
		if (lakeType == "Ice" && tileData.ice)
		{
			return false;
		}
		if (tileData.organic)
		{
			return false;
		}
		if (lakeType == "Water")
		{
			tileData.water = true;
			this.tileArray[tileData.posX, tileData.posY].floorMaterialOffset4 = 688;
		}
		if (lakeType == "Ice")
		{
			tileData.ice = true;
			this.tileArray[tileData.posX, tileData.posY].floorMaterialOffset4 = 712;
		}
		tileData.organic = true;
		tileData.lake = true;
		this.tilemapFloors4.SetTile(tileData.posX, tileData.posY, 0, 1);
		if (pos.x > this.lakeE)
		{
			this.lakeE = pos.x;
			this.lakeETile = tileData.posX;
		}
		if (pos.x < this.lakeW)
		{
			this.lakeW = pos.x;
			this.lakeWTile = tileData.posX;
		}
		if (pos.y > this.lakeN)
		{
			this.lakeN = pos.y;
			this.lakeNTile = tileData.posY;
		}
		if (pos.y < this.lakeS)
		{
			this.lakeS = pos.y;
			this.lakeSTile = tileData.posY;
		}
		return true;
	}

	public void CreateBushCluster(Vector2 pos, int expandLevel)
	{
		int num = global::UnityEngine.Random.Range(1, 3);
		if (expandLevel > num)
		{
			return;
		}
		GameObject gameObject = this.IsOverlappingObject(pos, "ObjectReal", "Bush");
		if (gameObject != null && expandLevel != 0)
		{
			return;
		}
		TileData tileData = this.GetTileData(pos);
		if (tileData.wallMaterial != string.Empty && !tileData.destroyedWall)
		{
			return;
		}
		this.CreateBush(new Vector2(pos.x, pos.y));
		this.CreateBushCluster(new Vector2(pos.x + 0.64f, pos.y), expandLevel + 1);
		this.CreateBushCluster(new Vector2(pos.x, pos.y + 0.64f), expandLevel + 1);
		this.CreateBushCluster(new Vector2(pos.x - 0.64f, pos.y), expandLevel + 1);
		this.CreateBushCluster(new Vector2(pos.x, pos.y - 0.64f), expandLevel + 1);
		this.CreateBushCluster(new Vector2(pos.x + 0.64f, pos.y + 0.64f), expandLevel + 1);
		this.CreateBushCluster(new Vector2(pos.x - 0.64f, pos.y + 0.64f), expandLevel + 1);
		this.CreateBushCluster(new Vector2(pos.x - 0.64f, pos.y - 0.64f), expandLevel + 1);
		this.CreateBushCluster(new Vector2(pos.x + 0.64f, pos.y - 0.64f), expandLevel + 1);
	}

	public bool CreateBush(Vector2 pos)
	{
		TileData tileData = this.GetTileData(pos);
		if (tileData.hole || tileData.water || tileData.ice || tileData.conveyorBelt || (tileData.wallMaterial != string.Empty && !tileData.destroyedWall))
		{
			return false;
		}
		if (this.GetTileData(new Vector2(pos.x, pos.y + 1f)).lake || this.GetTileData(new Vector2(pos.x + 1f, pos.y + 1f)).lake || this.GetTileData(new Vector2(pos.x + 1f, pos.y)).lake || this.GetTileData(new Vector2(pos.x + 1f, pos.y - 1f)).lake || this.GetTileData(new Vector2(pos.x, pos.y - 1f)).lake || this.GetTileData(new Vector2(pos.x - 1f, pos.y - 1f)).lake || this.GetTileData(new Vector2(pos.x - 1f, pos.y)).lake || this.GetTileData(new Vector2(pos.x - 1f, pos.y + 1f)).lake)
		{
			return false;
		}
		GameObject gameObject = this.IsOverlapping(pos, "ObjectRealSprite");
		if (gameObject != null)
		{
			return false;
		}
		ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(pos, null, "Bush");
		return true;
	}

	public void ExpandLiquid(Vector2 pos, string liquidType, int expandLevel)
	{
		if (expandLevel > 4 || !this.gc.serverPlayer)
		{
			return;
		}
		if (liquidType == "Water" && !this.GetTileData(pos).spillWater)
		{
			this.SpillLiquid(new Vector2(pos.x, pos.y), liquidType, true);
			return;
		}
		if (liquidType == "Oil" && !this.GetTileData(pos).spillOil)
		{
			this.SpillLiquid(new Vector2(pos.x, pos.y), liquidType, true);
			return;
		}
		int num = global::UnityEngine.Random.Range(0, 4);
		Vector2 zero = Vector2.zero;
		if (num == 0)
		{
			zero = new Vector2(pos.x + 0.64f, pos.y);
		}
		else if (num == 4)
		{
			zero = new Vector2(pos.x + 0.64f, pos.y + 0.64f);
		}
		else if (num == 1)
		{
			zero = new Vector2(pos.x, pos.y + 0.64f);
		}
		else if (num == 5)
		{
			zero = new Vector2(pos.x - 0.64f, pos.y + 0.64f);
		}
		else if (num == 2)
		{
			zero = new Vector2(pos.x - 0.64f, pos.y);
		}
		else if (num == 6)
		{
			zero = new Vector2(pos.x - 0.64f, pos.y - 0.64f);
		}
		else if (num == 3)
		{
			zero = new Vector2(pos.x, pos.y - 0.64f);
		}
		else if (num == 7)
		{
			zero = new Vector2(pos.x + 0.64f, pos.y - 0.64f);
		}
		if (liquidType == "Water" && !this.GetTileData(zero).spillOil)
		{
			this.ExpandLiquid(zero, liquidType, expandLevel + 1);
		}
		else if (liquidType == "Oil")
		{
			this.ExpandLiquid(zero, liquidType, expandLevel + 1);
		}
		else
		{
			this.SpillLiquid(zero, liquidType, true);
		}
	}

	public void SpillLiquidLarge(Vector2 pos, string liquidType, bool sendToClients, int expandLevel)
	{
		int num = global::UnityEngine.Random.Range(2, 4);
		if (expandLevel > num || !this.gc.serverPlayer)
		{
			return;
		}
		if (liquidType == "Water" && this.GetTileData(pos).spillWater && expandLevel != 0)
		{
			return;
		}
		if (liquidType == "Oil" && this.GetTileData(pos).spillOil && expandLevel != 0)
		{
			return;
		}
		TileData tileData = this.GetTileData(pos);
		if (tileData.wallMaterial != string.Empty && !tileData.destroyedWall)
		{
			return;
		}
		this.SpillLiquid(new Vector2(pos.x, pos.y), liquidType, sendToClients);
		this.SpillLiquidLarge(new Vector2(pos.x + 0.64f, pos.y), liquidType, sendToClients, expandLevel + 1);
		this.SpillLiquidLarge(new Vector2(pos.x, pos.y + 0.64f), liquidType, sendToClients, expandLevel + 1);
		this.SpillLiquidLarge(new Vector2(pos.x - 0.64f, pos.y), liquidType, sendToClients, expandLevel + 1);
		this.SpillLiquidLarge(new Vector2(pos.x, pos.y - 0.64f), liquidType, sendToClients, expandLevel + 1);
		this.SpillLiquidLarge(new Vector2(pos.x + 0.64f, pos.y + 0.64f), liquidType, sendToClients, expandLevel + 1);
		this.SpillLiquidLarge(new Vector2(pos.x - 0.64f, pos.y + 0.64f), liquidType, sendToClients, expandLevel + 1);
		this.SpillLiquidLarge(new Vector2(pos.x - 0.64f, pos.y - 0.64f), liquidType, sendToClients, expandLevel + 1);
		this.SpillLiquidLarge(new Vector2(pos.x + 0.64f, pos.y - 0.64f), liquidType, sendToClients, expandLevel + 1);
	}

	public bool SpillLiquid(Vector2 pos, string liquidType, bool sendToClients)
	{
		TileData tileData = this.GetTileData(pos);
		if (tileData.hole || tileData.water || tileData.conveyorBelt || (tileData.wallMaterial != string.Empty && !tileData.destroyedWall))
		{
			return false;
		}
		GameObject gameObject = this.IsOverlapping(pos, "ObjectRealSprite");
		if (gameObject != null)
		{
			if (gameObject.transform.parent.GetComponent<ObjectReal>().objectName == "Door")
			{
				Door component = gameObject.transform.parent.GetComponent<Door>();
				if (!component.open && !component.destroyed)
				{
					return false;
				}
			}
			else if (gameObject.transform.parent.GetComponent<ObjectReal>().objectName == "Window" && !gameObject.transform.parent.GetComponent<Window>().hitWindowOnce)
			{
				return false;
			}
		}
		if (liquidType == "Water")
		{
			if (tileData.spillWater || tileData.spillOil)
			{
				return false;
			}
			tileData.spillWater = true;
			this.waterTiles.Add(new Vector2((float)tileData.posX, (float)tileData.posY));
			if (this.gc.multiplayerMode && sendToClients)
			{
				this.gc.playerAgent.objectMult.CallRpcSpillLiquid(pos, liquidType);
			}
		}
		else if (liquidType == "Oil")
		{
			if (tileData.spillOil)
			{
				return false;
			}
			if (tileData.spillWater)
			{
				tileData.spillWater = false;
			}
			tileData.spillOil = true;
			this.oilTiles.Add(new Vector2((float)tileData.posX, (float)tileData.posY));
			if (this.gc.multiplayerMode && sendToClients)
			{
				this.gc.playerAgent.objectMult.CallRpcSpillLiquid(pos, liquidType);
			}
		}
		this.UpdateLiquid(pos, liquidType);
		this.UpdateLiquid(new Vector3(pos.x, pos.y + 0.64f, 0f), liquidType);
		this.UpdateLiquid(new Vector3(pos.x, pos.y - 0.64f, 0f), liquidType);
		this.UpdateLiquid(new Vector3(pos.x + 0.64f, pos.y, 0f), liquidType);
		this.UpdateLiquid(new Vector3(pos.x - 0.64f, pos.y, 0f), liquidType);
		this.tilemapLiquid.Build();
		return true;
	}

	public void CleanUpLiquid(Vector2 pos, string liquidType)
	{
		TileData tileData = this.GetTileData(pos);
		if (liquidType == "Water")
		{
			tileData.spillWater = false;
			this.waterTiles.Remove(new Vector2((float)tileData.posX, (float)tileData.posY));
		}
		else if (liquidType == "Oil")
		{
			tileData.spillOil = false;
			tileData.groundFire = false;
			this.oilTiles.Remove(new Vector2((float)tileData.posX, (float)tileData.posY));
		}
		this.UpdateLiquid(pos, "None");
		Vector3 vector = new Vector3(pos.x, pos.y + 0.64f, 0f);
		TileData tileData2 = this.GetTileData(vector);
		if (this.GetTileData(vector).spillWater)
		{
			this.UpdateLiquid(vector, "Water");
		}
		else if (this.GetTileData(vector).spillOil)
		{
			this.UpdateLiquid(vector, "Oil");
		}
		Vector3 vector2 = new Vector3(pos.x, pos.y - 0.64f, 0f);
		TileData tileData3 = this.GetTileData(vector2);
		if (this.GetTileData(vector2).spillWater)
		{
			this.UpdateLiquid(vector2, "Water");
		}
		else if (this.GetTileData(vector2).spillOil)
		{
			this.UpdateLiquid(vector2, "Oil");
		}
		Vector3 vector3 = new Vector3(pos.x + 0.64f, pos.y, 0f);
		TileData tileData4 = this.GetTileData(vector3);
		if (this.GetTileData(vector3).spillWater)
		{
			this.UpdateLiquid(vector3, "Water");
		}
		else if (this.GetTileData(vector3).spillOil)
		{
			this.UpdateLiquid(vector3, "Oil");
		}
		Vector3 vector4 = new Vector3(pos.x - 0.64f, pos.y);
		TileData tileData5 = this.GetTileData(vector4);
		if (this.GetTileData(vector4).spillWater)
		{
			this.UpdateLiquid(vector4, "Water");
		}
		else if (this.GetTileData(vector4).spillOil)
		{
			this.UpdateLiquid(vector4, "Oil");
		}
		this.tilemapLiquid.Build();
	}

	public void UpdateLiquid(Vector2 pos, string liquidType)
	{
		TileData tileData = this.GetTileData(pos);
		TileData tileData2 = this.GetTileData(new Vector3(pos.x, pos.y + 0.64f, 0f));
		TileData tileData3 = this.GetTileData(new Vector3(pos.x, pos.y - 0.64f, 0f));
		TileData tileData4 = this.GetTileData(new Vector3(pos.x + 0.64f, pos.y, 0f));
		TileData tileData5 = this.GetTileData(new Vector3(pos.x - 0.64f, pos.y, 0f));
		if (liquidType == "None")
		{
			this.tilemapLiquid.ClearTile(tileData.posX, tileData.posY, 0);
		}
		else if ((liquidType == "Water" && tileData.spillWater) || (liquidType == "Oil" && tileData.spillWater))
		{
			int num = 576;
			if (tileData2.spillWater)
			{
				num++;
			}
			if (tileData5.spillWater)
			{
				num += 2;
			}
			if (tileData3.spillWater)
			{
				num += 4;
			}
			if (tileData4.spillWater)
			{
				num += 8;
			}
			this.tilemapLiquid.SetTile(tileData.posX, tileData.posY, 0, num);
		}
		if ((liquidType == "Oil" && tileData.spillOil) || (liquidType == "Water" && tileData.spillOil))
		{
			int num2 = 592;
			if (tileData2.spillOil)
			{
				num2++;
			}
			if (tileData5.spillOil)
			{
				num2 += 2;
			}
			if (tileData3.spillOil)
			{
				num2 += 4;
			}
			if (tileData4.spillOil)
			{
				num2 += 8;
			}
			this.tilemapLiquid.SetTile(tileData.posX, tileData.posY, 0, num2);
		}
	}

	public bool FireSpreadOil(TileData tileData, PlayfieldObject sourceObject)
	{
		if (tileData.spillOil && !tileData.groundFire)
		{
			tileData.groundFire = true;
			this.gc.spawnerMain.SpawnFire(sourceObject, new Vector3((float)tileData.posX * 0.64f, (float)tileData.posY * 0.64f, 0f), true);
			return true;
		}
		return false;
	}

	public void PlaceTracks()
	{
		List<int> list = new List<int>();
		list.Add(79);
		list.Add(80);
		list.Add(63);
		list.Add(64);
		list.Add(95);
		list.Add(96);
		list.Add(47);
		list.Add(48);
		list.Add(111);
		list.Add(112);
		list.Add(31);
		list.Add(32);
		list.Add(127);
		list.Add(128);
		list.Add(15);
		list.Add(16);
		list.Add(143);
		list.Add(144);
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			int num2 = global::UnityEngine.Random.Range(i, list.Count);
			list[i] = list[num2];
			list[num2] = num;
		}
		int num3 = 2;
		for (int j = 0; j < num3; j++)
		{
			int num4 = 0;
			bool flag = true;
			foreach (int num5 in list)
			{
				flag = true;
				int num6 = 0;
				for (int k = 0; k < 160; k++)
				{
					TileData tileData = this.tileArray[k, num5];
					if (tileData.wallMaterial != string.Empty && tileData.wallMaterial != "Border")
					{
						flag = false;
						break;
					}
					if (tileData.wallMaterial == "Border")
					{
						num6++;
					}
				}
				if (num6 >= 158)
				{
					flag = false;
				}
				if (flag)
				{
					num4 = num5;
					break;
				}
			}
			if (flag)
			{
				list.Remove(num4);
				list.Remove(num4 + 1);
				list.Remove(num4 - 1);
				if (this.gc.serverPlayer)
				{
					base.StartCoroutine(this.SpawnMineCart(num4));
				}
				base.StartCoroutine(this.SetTracksLate(num4));
				for (int l = 0; l < 160; l++)
				{
					int num7 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
					this.tilemapWalls.ClearTile(l, num4, 0);
					this.tileArray[l, num4].wallMaterialOffset = 0;
					this.tileArray[l, num4].wallMaterialOffsetTop = 0;
					this.tileArray[l, num4].wallMaterial = string.Empty;
					this.tileArray[l, num4].dangerousToWalk = true;
					this.tileArray[l, num4 + 1].dangerousToWalk = true;
					this.tileArray[l, num4 - 1].dangerousToWalk = true;
					this.tileArray[l, num4].tracks = true;
					this.tilemapOutsideE.SetTile(l, num4, 0, 669);
					this.tilemapOutsideW.SetTile(l, num4, 0, 669);
				}
			}
		}
	}

	private IEnumerator SetTracksLate(int verticalNum)
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		for (int i = 0; i < 160; i++)
		{
			this.tilemapFloors3.SetTile(i, verticalNum, 0, 669);
		}
		this.tilemapFloors3.Build();
		yield break;
	}

	private IEnumerator SpawnMineCart(int verticalNum)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		string myDir = this.gc.Choose<string>("E", "W", new string[0]);
		Vector3 startingPos = Vector3.zero;
		if (myDir == "E")
		{
			startingPos = new Vector2(-12.16f, (float)verticalNum * 0.64f);
		}
		else if (myDir == "W")
		{
			startingPos = new Vector2(114.56f, (float)verticalNum * 0.64f);
		}
		if (this.gc.levelTheme == 1)
		{
			ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(startingPos, null, "MineCart");
			MineCart mineCart = (MineCart)objectReal;
			mineCart.Networkdirection = myDir;
		}
		else if (this.gc.levelTheme == 3)
		{
			ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(startingPos, null, "Train");
			Train train = (Train)objectReal2;
			train.Networkdirection = myDir;
		}
		yield break;
	}

	public bool DestroyIfBetweenWalls(Vector2 pos)
	{
		int num = 0;
		int num2 = 0;
		this.tilemapWalls.GetTileAtPosition(new Vector2(pos.x, pos.y), out num, out num2);
		return num == 0 || num == this.gc.loadLevel.levelSizeAxis * 16 || num2 == 0 || num2 == this.gc.loadLevel.levelSizeAxis * 16 || (this.tileArray[num - 1, num2].wallMaterial != string.Empty && (this.tileArray[num + 1, num2].wallMaterial != string.Empty || this.tileArray[num + 1, num2 + 1].wallMaterial != string.Empty || this.tileArray[num + 1, num2 - 1].wallMaterial != string.Empty)) || (this.tileArray[num + 1, num2].wallMaterial != string.Empty && (this.tileArray[num - 1, num2].wallMaterial != string.Empty || this.tileArray[num - 1, num2 + 1].wallMaterial != string.Empty || this.tileArray[num - 1, num2 - 1].wallMaterial != string.Empty)) || (this.tileArray[num, num2 + 1].wallMaterial != string.Empty && (this.tileArray[num, num2 - 1].wallMaterial != string.Empty || this.tileArray[num + 1, num2 - 1].wallMaterial != string.Empty || this.tileArray[num - 1, num2 - 1].wallMaterial != string.Empty)) || (this.tileArray[num, num2 - 1].wallMaterial != string.Empty && (this.tileArray[num, num2 + 1].wallMaterial != string.Empty || this.tileArray[num + 1, num2 + 1].wallMaterial != string.Empty || this.tileArray[num - 1, num2 + 1].wallMaterial != string.Empty)) || (this.tileArray[num, num2 - 1].wallMaterial != string.Empty && this.tileArray[num, num2 + 1].wallMaterial != string.Empty);
	}
}
