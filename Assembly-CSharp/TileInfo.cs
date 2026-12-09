using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class TileInfo : MonoBehaviour
{
	private GameController gc;

	public TileData[,] tileArray;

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

	public Sprite LightObstacleNormal;

	public Sprite LightObstacleNearDoor;

	public bool wallsDirtied;

	public int numWallsDirtied;

	private Collider2D[] hitsAlloc;

	private Collider2D[] hitsAlloc2;

	public List<PrisonBroken> prisonsBroken = new List<PrisonBroken>();

	public List<Vector2> destroyedWalls = new List<Vector2>();

	public List<Vector2> lakeTiles = new List<Vector2>();

	public List<Vector2> lakeLightLocations = new List<Vector2>();

	public List<Vector2> changedLakeColorTiles = new List<Vector2>();

	public List<byte> changedLakeColor = new List<byte>();

	public List<Vector2> oilTiles = new List<Vector2>();

	public List<Vector2> waterTiles = new List<Vector2>();

	public List<Vector2> oozeTiles = new List<Vector2>();

	public List<Vector2> doorPositions = new List<Vector2>();

	public List<Vector2> windowPositionsNS = new List<Vector2>();

	public List<Vector2> windowPositionsEW = new List<Vector2>();

	public List<string> simpleObjects = new List<string>();

	public List<Vector2> simpleObjectPositions = new List<Vector2>();

	public List<TileData> conveyorBeltList = new List<TileData>();

	public List<string> doorLightObstacles;

	public List<OozeEdge> oozeEdges = new List<OozeEdge>();

	public List<Vector2> bushShakingPositions = new List<Vector2>();

	public int conveyorBeltPosition;

	public bool noLightColliders;

	public bool justSetWallTop;

	public int oozeMinimapCount;

	public bool settingDoorFirstTime;

	public List<Vector2> wallSizes = new List<Vector2>();

	public int origX;

	public int origY;

	public bool destroyingWallRpc;

	public bool endOfFrameBuild;

	public bool endOfFrameBuild2;

	public List<TileData> endOfFrameSetupTiles = new List<TileData>();

	public List<Vector2> minimapUpdates = new List<Vector2>();

	public bool justSettingUpWindow;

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

	public List<Vector2> minimapOozeUpdates = new List<Vector2>();

	public List<int> lockdownZones = new List<int>();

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
		this.tileLogic = this.gc.scriptObject.GetComponent<TileLogic>();
		this.hitsAlloc = new Collider2D[100];
		this.hitsAlloc2 = new Collider2D[100];
		if (this.gc.lightingType != "Full")
		{
			this.noLightColliders = true;
		}
	}

	private void Start()
	{
		base.StartCoroutine(this.StartConveyorBelts());
	}

	public void SetupWallTiles()
	{
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		for (int i = 1; i < num; i++)
		{
			for (int j = 1; j < num; j++)
			{
				if (this.WallExist(i, j))
				{
					this.SetupWallTile(i, j, false);
				}
				else
				{
					wallMaterialType wallMaterial = this.tileArray[i, j].wallMaterial;
					if (wallMaterial == wallMaterialType.Door || wallMaterial == wallMaterialType.Window)
					{
						this.SetupWallTile(i, j, false);
					}
					else if (wallMaterial == wallMaterialType.Bars || wallMaterial == wallMaterialType.BarbedWire)
					{
						GameObject gameObject = null;
						if (wallMaterial == wallMaterialType.Bars)
						{
							gameObject = this.loadLevel.barsPrefab;
						}
						else if (wallMaterial == wallMaterialType.BarbedWire)
						{
							gameObject = this.loadLevel.barbedWirePrefab;
						}
						Vector2 vector = this.tilemapWalls.GetTilePosition(i, j);
						Vector2 vector2 = new Vector2(vector.x + 0.32f, vector.y + 0.32f);
						GameObject gameObject2 = null;
						if (this.gc.objectPools)
						{
							if (wallMaterial == wallMaterialType.Bars)
							{
								gameObject2 = this.gc.poolsScene.SpawnObjectReal("Bars", gameObject, vector2);
							}
							else if (wallMaterial == wallMaterialType.BarbedWire)
							{
								gameObject2 = this.gc.poolsScene.SpawnObjectReal("BarbedWire", gameObject, vector2);
							}
							gameObject2.transform.SetParent(this.gc.wallsNest.transform);
						}
						else
						{
							gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector2, Quaternion.identity, this.gc.wallsNest.transform);
						}
						gameObject2.name = string.Concat(new object[] { "(", i, ".", j, ") ", gameObject.name });
						ObjectReal component = gameObject2.GetComponent<ObjectReal>();
						if (wallMaterial == wallMaterialType.Bars)
						{
							component.objectName = "Bars";
						}
						else if (wallMaterial == wallMaterialType.BarbedWire)
						{
							component.objectName = "BarbedWire";
						}
						component.owner = this.tileArray[i, j].barsOwner;
						if (this.gc.staticChunk != string.Empty)
						{
							component.startingChunk = (this.tileArray[i, j].chunkID = 1);
						}
						else
						{
							component.startingChunk = this.tileArray[i, j].chunkID;
						}
					}
				}
			}
		}
	}

	public void SetupFloorTiles()
	{
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		for (int i = 1; i < num; i++)
		{
			for (int j = 1; j < num; j++)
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
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		for (int i = 0; i < 5; i++)
		{
			for (int j = 1; j < num; j++)
			{
				for (int k = 1; k < num; k++)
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
		for (int l = 1; l < num; l++)
		{
			for (int m = 1; m < num; m++)
			{
				if (!this.tileArray[l, m].organic && this.tileArray[l + 1, m].organic && this.tileArray[l, m - 1].organic && !this.tileArray[l - 1, m].organic && !this.tileArray[l, m + 1].organic && this.tileArray[l + 1, m - 1].organic)
				{
					int num2 = this.tileArray[l + 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num2 + 20);
					if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num2 + 13)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num2 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num2 + 12)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num2 + 14);
					}
					if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num2 + 14)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num2 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num2 + 12)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num2 + 13);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l - 1, m].organic && this.tileArray[l, m - 1].organic && !this.tileArray[l + 1, m].organic && !this.tileArray[l, m + 1].organic && this.tileArray[l - 1, m - 1].organic)
				{
					int num2 = this.tileArray[l - 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num2 + 21);
					if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num2 + 7)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num2 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num2 + 6)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num2 + 14);
					}
					if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num2 + 14)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num2 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num2 + 6)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num2 + 7);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l + 1, m].organic && this.tileArray[l, m + 1].organic && !this.tileArray[l - 1, m].organic && !this.tileArray[l, m - 1].organic && this.tileArray[l + 1, m + 1].organic)
				{
					int num2 = this.tileArray[l + 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num2 + 23);
					if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num2 + 13)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num2 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num2 + 9)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num2 + 11);
					}
					if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num2 + 11)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num2 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num2 + 9)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num2 + 13);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l - 1, m].organic && this.tileArray[l, m + 1].organic && !this.tileArray[l + 1, m].organic && !this.tileArray[l, m - 1].organic && this.tileArray[l - 1, m + 1].organic)
				{
					int num2 = this.tileArray[l - 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num2 + 22);
					if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num2 + 7)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num2 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num2 + 3)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num2 + 11);
					}
					if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num2 + 11)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num2 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num2 + 3)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num2 + 7);
					}
				}
			}
		}
	}

	public void SetupOrganicTiles2()
	{
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		for (int i = 1; i < num; i++)
		{
			for (int j = 1; j < num; j++)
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
		for (int k = 1; k < num; k++)
		{
			for (int l = 1; l < num; l++)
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

	public bool WallExist(TileData myTileData)
	{
		return myTileData.wallMaterial != wallMaterialType.None;
	}

	public bool WallExist(int x, int y)
	{
		return this.WallExist(x, y, tileExistType.None);
	}

	public bool WallExist(int x, int y, tileExistType type)
	{
		if (type == tileExistType.None)
		{
			return this.tilemapWalls.GetTile(x, y, 0) != -1;
		}
		if (type == tileExistType.SameType)
		{
			return this.tilemapWalls.GetTile(x, y, 0) != -1 && this.tileArray[x, y].wallMaterial == this.tileArray[this.origX, this.origY].wallMaterial;
		}
		if (type == tileExistType.Shadow)
		{
			if (this.tilemapWalls.GetTile(x, y, 0) != -1)
			{
				return true;
			}
			TileData tileData = this.tileArray[x, y];
			return tileData.wallMaterial == wallMaterialType.Door || tileData.wallMaterial == wallMaterialType.Window;
		}
		else
		{
			if (type != tileExistType.ShadowOtherWall)
			{
				return false;
			}
			TileData tileData2 = this.tileArray[x, y];
			if (tileData2.wallMaterial == wallMaterialType.Door || tileData2.wallMaterial == wallMaterialType.Window)
			{
				return false;
			}
			TileData tileData3 = this.tileArray[x - 1, y];
			return tileData3.wallMaterial != wallMaterialType.Door && tileData3.wallMaterial != wallMaterialType.Window && (this.tilemapWalls.GetTile(x, y, 0) != -1 && tileData2.wallMaterial != this.tileArray[this.origX, this.origY].wallMaterial);
		}
	}

	public bool FloorExist(int x, int y)
	{
		return this.FloorExist(x, y, tileExistType.None, 0);
	}

	public bool FloorExist(int x, int y, int layerNum)
	{
		return this.FloorExist(x, y, tileExistType.None, layerNum);
	}

	public bool FloorExist(int x, int y, tileExistType type, int layerNum)
	{
		if (layerNum == 0)
		{
			return (type == tileExistType.SameType && this.tilemapFloors.GetTile(x, y, 0) != -1 && this.tileArray[x, y].floorMaterial == this.tileArray[this.origX, this.origY].floorMaterial) || (type != tileExistType.SameType && this.tilemapFloors.GetTile(x, y, 0) != -1);
		}
		if (layerNum == 3)
		{
			return (type == tileExistType.SameType && this.tilemapFloors3.GetTile(x, y, 0) != -1 && this.tileArray[x, y].floorMaterial3 == this.tileArray[this.origX, this.origY].floorMaterial3) || (type != tileExistType.SameType && this.tilemapFloors3.GetTile(x, y, 0) != -1);
		}
		if (layerNum == 4)
		{
			TileData tileData = this.tileArray[x, y];
			TileData tileData2 = this.tileArray[this.origX, this.origY];
			return (type == tileExistType.SameType && this.tilemapFloors4.GetTile(x, y, 0) != -1 && tileData.floorMaterial4 == tileData2.floorMaterial4 && tileData.direction == tileData2.direction) || (type != tileExistType.SameType && this.tilemapFloors4.GetTile(x, y, 0) != -1);
		}
		return false;
	}

	public void setWall(int x, int y, int tileNum)
	{
		TileData tileData = this.tileArray[x, y];
		if (tileNum == 1)
		{
			this.tilemapWalls.SetTile(x, y, 0, tileNum + tileData.wallMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("WallTiles", "RandomFloorsWalls")));
		}
		else if (tileNum > 3)
		{
			this.tilemapWalls.SetTile(x, y, 0, tileNum + 4);
		}
		else
		{
			this.tilemapWalls.SetTile(x, y, 0, tileNum + tileData.wallMaterialOffset);
		}
		int wallTileBeforeOffset = this.tileArray[x, y].wallTileBeforeOffset;
		if (wallTileBeforeOffset == 13 || wallTileBeforeOffset == 14 || wallTileBeforeOffset == 15 || wallTileBeforeOffset == 22 || wallTileBeforeOffset == 23 || wallTileBeforeOffset == 26 || wallTileBeforeOffset == 27)
		{
			this.setWallTopSameY(x, y, -1);
		}
		tileData.wallTileBeforeOffset = tileNum;
	}

	public void setFloor(int x, int y, int tileNum, int layerNum)
	{
		if (layerNum == 0)
		{
			TileData tileData = this.tileArray[x, y];
			if (tileData.hole)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + tileData.floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + tileData.floorMaterialOffset);
				}
			}
			else if (tileData.water)
			{
				if (tileNum == 1)
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + tileData.floorMaterialOffset);
				}
			}
			else if (tileData.ice && tileData.floorMaterial != floorMaterialType.IceRink)
			{
				this.tilemapFloors.SetTile(x, y, 0, tileNum + tileData.floorMaterialOffset);
			}
			else if (tileData.conveyorBelt)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + tileData.floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors.SetTile(x, y, 0, tileNum + tileData.floorMaterialOffset);
				}
			}
			else if (tileNum == 1)
			{
				this.tilemapFloors.SetTile(x, y, 0, tileNum + tileData.floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
			}
			else
			{
				this.tilemapFloors.SetTile(x, y, 0, tileNum + tileData.floorMaterialOffset);
			}
			tileData.floorTileBeforeOffset = tileNum;
		}
		if (layerNum == 3)
		{
			TileData tileData2 = this.tileArray[x, y];
			if (tileData2.hole)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + tileData2.floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + tileData2.floorMaterialOffset3);
				}
			}
			else if (this.tileArray[x, y].water)
			{
				this.tilemapFloors3.SetTile(x, y, 0, tileNum + tileData2.floorMaterialOffset3);
			}
			else if (tileData2.ice && tileData2.floorMaterial3 != floorMaterialType.IceRink)
			{
				if (tileNum == 1)
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + tileData2.floorMaterialOffset3);
				}
			}
			else if (this.tileArray[x, y].conveyorBelt)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + tileData2.floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors3.SetTile(x, y, 0, tileNum + tileData2.floorMaterialOffset3);
				}
			}
			else if (tileNum == 1)
			{
				this.tilemapFloors3.SetTile(x, y, 0, tileNum + tileData2.floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
			}
			else
			{
				this.tilemapFloors3.SetTile(x, y, 0, tileNum + tileData2.floorMaterialOffset3);
			}
			tileData2.floorTileBeforeOffset3 = tileNum;
		}
		if (layerNum == 4)
		{
			TileData tileData3 = this.tileArray[x, y];
			if (tileData3.hole)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4);
				}
			}
			else if (tileData3.water)
			{
				if (tileData3.floorMaterial4 == floorMaterialType.Pool)
				{
					if (tileNum == 1)
					{
						this.tilemapFloors4.SetTile(x, y, 0, tileNum + this.tileArray[x, y].floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
					}
					else
					{
						this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4);
					}
				}
				else if (tileNum == 15)
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("WaterTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4);
				}
			}
			else if (tileData3.ice && tileData3.floorMaterial4 != floorMaterialType.IceRink)
			{
				if (tileNum == 15)
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("IceTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4);
				}
			}
			else if (tileData3.conveyorBelt)
			{
				if (tileNum == 2)
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
				}
				else
				{
					this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4);
				}
			}
			else if (tileNum == 1)
			{
				this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
			}
			else
			{
				this.tilemapFloors4.SetTile(x, y, 0, tileNum + tileData3.floorMaterialOffset4);
			}
			tileData3.floorTileBeforeOffset4 = tileNum;
		}
	}

	private IEnumerator StartConveyorBelts()
	{
		int tilesLength = this.loadLevel.levelSizeAxis * 16 - 1;
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		for (int i = 0; i < tilesLength; i++)
		{
			for (int j = 0; j < tilesLength; j++)
			{
				TileData tileData = this.tileArray[i, j];
				if (tileData.conveyorBelt)
				{
					TileData tileData2 = tileData;
					tileData2.posX = i;
					tileData2.posY = j;
					this.conveyorBeltList.Add(tileData2);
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

	public void setWallBorderN(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = 1;
			switch (myType)
			{
			case borderType.None:
				this.tilemapWallTops.SetTile(x, y, num, -1);
				break;
			case borderType.All:
				this.tilemapWallTops.SetTile(x, y, num, this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.M:
				this.tilemapWallTops.SetTile(x, y, num, 1 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.ME:
				this.tilemapWallTops.SetTile(x, y, num, 2 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.MW:
				this.tilemapWallTops.SetTile(x, y, num, 3 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.EW:
				this.tilemapWallTops.SetTile(x, y, num, 6 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.E:
				this.tilemapWallTops.SetTile(x, y, num, 4 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.W:
				this.tilemapWallTops.SetTile(x, y, num, 5 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			}
		}
	}

	public void setWallBorderS(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = 2;
			switch (myType)
			{
			case borderType.None:
				this.tilemapWallTops.SetTile(x, y, num, -1);
				break;
			case borderType.All:
				this.tilemapWallTops.SetTile(x, y, num, 7 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.M:
				this.tilemapWallTops.SetTile(x, y, num, 8 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.ME:
				this.tilemapWallTops.SetTile(x, y, num, 9 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.MW:
				this.tilemapWallTops.SetTile(x, y, num, 10 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.EW:
				this.tilemapWallTops.SetTile(x, y, num, 13 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.E:
				this.tilemapWallTops.SetTile(x, y, num, 11 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.W:
				this.tilemapWallTops.SetTile(x, y, num, 12 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			}
		}
	}

	public void setWallBorderE(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = 3;
			switch (myType)
			{
			case borderType.MS:
				this.tilemapWallTops.SetTile(x, y, num, 16 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.MN:
				this.tilemapWallTops.SetTile(x, y, num, 15 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.MAll:
				this.tilemapWallTops.SetTile(x, y, num, 14 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			default:
				if (myType == borderType.None)
				{
					this.tilemapWallTops.SetTile(x, y, num, -1);
				}
				break;
			}
		}
	}

	public void setWallBorderW(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = 4;
			switch (myType)
			{
			case borderType.MS:
				this.tilemapWallTops.SetTile(x, y, num, 23 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.MN:
				this.tilemapWallTops.SetTile(x, y, num, 22 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.MAll:
				this.tilemapWallTops.SetTile(x, y, num, 21 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			default:
				if (myType == borderType.None)
				{
					this.tilemapWallTops.SetTile(x, y, num, -1);
				}
				break;
			}
		}
	}

	public void setWallBorderSideE(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = 5;
			if (myType != borderType.None)
			{
				if (myType == borderType.S)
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

	public void setWallBorderSideW(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = 6;
			if (myType != borderType.None)
			{
				if (myType == borderType.S)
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

	public void setWallOverN(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = 7;
			switch (myType)
			{
			case borderType.None:
				this.tilemapWallTops.SetTile(x, y, num, -1);
				break;
			case borderType.All:
				this.tilemapWallTops.SetTile(x, y, num, 35 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.M:
				this.tilemapWallTops.SetTile(x, y, num, 36 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.E:
				this.tilemapWallTops.SetTile(x, y, num, 37 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.W:
				this.tilemapWallTops.SetTile(x, y, num, 38 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			}
		}
	}

	public void setWallOverS(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = 8;
			switch (myType)
			{
			case borderType.None:
				this.tilemapWallTops.SetTile(x, y, num, -1);
				break;
			case borderType.All:
				this.tilemapWallTops.SetTile(x, y, num, 42 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.M:
				this.tilemapWallTops.SetTile(x, y, num, 43 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.E:
				this.tilemapWallTops.SetTile(x, y, num, 44 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
			case borderType.W:
				this.tilemapWallTops.SetTile(x, y, num, 45 + this.tileArray[x, y - 1].wallMaterialOffsetTop);
				break;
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
		if (this.FloorExist(x + 1, y + 1, tileExistType.SameType, layerNum) && this.FloorExist(x + 1, y, tileExistType.SameType, layerNum) && this.FloorExist(x + 1, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x - 1, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x - 1, y, tileExistType.SameType, layerNum) && this.FloorExist(x - 1, y + 1, tileExistType.SameType, layerNum) && this.FloorExist(x, y + 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 1, layerNum);
		}
		else if (!this.FloorExist(x + 1, y + 1, tileExistType.SameType, layerNum) && !this.FloorExist(x + 1, y, tileExistType.SameType, layerNum) && !this.FloorExist(x, y + 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 10, layerNum);
		}
		else if (!this.FloorExist(x - 1, y, tileExistType.SameType, layerNum) && !this.FloorExist(x - 1, y + 1, tileExistType.SameType, layerNum) && !this.FloorExist(x, y + 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 11, layerNum);
		}
		else if (!this.FloorExist(x + 1, y, tileExistType.SameType, layerNum) && !this.FloorExist(x + 1, y - 1, tileExistType.SameType, layerNum) && !this.FloorExist(x, y - 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 12, layerNum);
		}
		else if (!this.FloorExist(x, y - 1, tileExistType.SameType, layerNum) && !this.FloorExist(x - 1, y - 1, tileExistType.SameType, layerNum) && !this.FloorExist(x - 1, y, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 13, layerNum);
		}
		else if (!this.FloorExist(x + 1, y + 1, tileExistType.SameType, layerNum) && this.FloorExist(x, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x - 1, y, tileExistType.SameType, layerNum) && this.FloorExist(x, y + 1, tileExistType.SameType, layerNum) && this.FloorExist(x + 1, y, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 6, layerNum);
		}
		else if (!this.FloorExist(x - 1, y + 1, tileExistType.SameType, layerNum) && this.FloorExist(x, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x - 1, y, tileExistType.SameType, layerNum) && this.FloorExist(x, y + 1, tileExistType.SameType, layerNum) && this.FloorExist(x + 1, y, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 7, layerNum);
		}
		else if (!this.FloorExist(x + 1, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x - 1, y, tileExistType.SameType, layerNum) && this.FloorExist(x, y + 1, tileExistType.SameType, layerNum) && this.FloorExist(x + 1, y, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 8, layerNum);
		}
		else if (!this.FloorExist(x - 1, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x, y - 1, tileExistType.SameType, layerNum) && this.FloorExist(x - 1, y, tileExistType.SameType, layerNum) && this.FloorExist(x, y + 1, tileExistType.SameType, layerNum) && this.FloorExist(x + 1, y, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 9, layerNum);
		}
		else if (!this.FloorExist(x, y + 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 2, layerNum);
		}
		else if (!this.FloorExist(x, y - 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 3, layerNum);
		}
		else if (!this.FloorExist(x + 1, y, tileExistType.SameType, layerNum))
		{
			this.setFloor(x, y, 4, layerNum);
		}
		else if (!this.FloorExist(x - 1, y, tileExistType.SameType, layerNum))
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
		TileData tileData = this.tileArray[x, Mathf.Clamp(y - 1, 0, 999)];
		if (this.WallExist(tileData) && tileData.wallSize.x != 0f)
		{
			Vector2 wallSize = tileData.wallSize;
			Vector2 wallOffset = tileData.wallOffset;
			TileData tileData2 = this.tileArray[x, Mathf.Clamp(y - 2, 0, 999)];
			bool flag = false;
			if (this.WallExist(tileData2) && tileData2.wallSize.x != 0f)
			{
				flag = true;
			}
			tileData2 = this.tileArray[x, Mathf.Clamp(y - 3, 0, 999)];
			bool flag2 = false;
			if (this.WallExist(tileData2) && tileData2.wallSize.x != 0f)
			{
				flag2 = true;
			}
			if (y > 3)
			{
				if (this.tileArray[x, Mathf.Clamp(y - 2, 0, 999)].wallMaterial == wallMaterialType.Door)
				{
					flag = false;
				}
				if (this.tileArray[x, Mathf.Clamp(y - 3, 0, 999)].wallMaterial == wallMaterialType.Door)
				{
					flag2 = false;
				}
			}
			if (flag2 && flag)
			{
				wallSize = new Vector2(wallSize.x, 0.88f);
				wallOffset = new Vector2(wallOffset.x, 0.1f);
			}
			else if (!flag2 && flag)
			{
				wallSize = new Vector2(wallSize.x, 0.88f);
				wallOffset = new Vector2(wallOffset.x, 0.1f);
			}
			else if (flag2 && !flag)
			{
				wallSize = new Vector2(wallSize.x, 0.72f);
				wallOffset = new Vector2(wallOffset.x, 0.24f);
			}
			else if (!flag2 && !flag)
			{
				wallSize = new Vector2(wallSize.x, 0.72f);
				wallOffset = new Vector2(wallOffset.x, 0.24f);
			}
			else if (wallSize.y == 0.44f)
			{
				wallSize = new Vector2(wallSize.x, wallSize.y + 0.2f);
				wallOffset = new Vector2(wallOffset.x, 0.2f);
			}
			tileData.wallSize = wallSize;
			tileData.wallOffset = wallOffset;
		}
	}

	public void SetWallNearFrontY2(int x, int y)
	{
		TileData tileData = this.tileArray[x, Mathf.Clamp(y + 1, 0, 160)];
		TileData tileData2 = this.tileArray[x, y];
		if (this.WallExist(tileData) && tileData.wallSize.x != 0f)
		{
			Vector2 wallSize = tileData.wallSize;
			Vector2 wallOffset = tileData.wallOffset;
			Vector2 wallSize2 = tileData2.wallSize;
			Vector2 wallOffset2 = tileData2.wallOffset;
			if (wallSize.y == 0.48f || wallSize.y == 0.32f)
			{
				wallSize2 = new Vector2(wallSize2.x, 0.8f);
				wallOffset2 = new Vector2(wallOffset2.x, 0.18f);
			}
			tileData2.wallSize = wallSize2;
			tileData2.wallOffset = wallOffset2;
		}
	}

	public void DetermineDoorLightObstacle(int x, int y)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (this.doorLightObstacles.Contains(x.ToString() + y.ToString()) && !this.settingDoorFirstTime)
		{
			return;
		}
		if (!this.settingDoorFirstTime)
		{
			this.doorLightObstacles.Add(x.ToString() + y.ToString());
		}
		int num = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)(y + 1) * 0.64f), this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.CompareTag("Wall"))
			{
				flag = true;
			}
		}
		if (this.GetTileData(new Vector3((float)x * 0.64f, (float)(y + 1) * 0.64f, 0f)).wallMaterial != wallMaterialType.None)
		{
			flag = true;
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
		if (this.GetTileData(new Vector2((float)(x + 1) * 0.64f, (float)y * 0.64f)).wallMaterial != wallMaterialType.None)
		{
			flag2 = true;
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
		if (this.GetTileData(new Vector2((float)(x - 1) * 0.64f, (float)y * 0.64f)).wallMaterial != wallMaterialType.None)
		{
			flag3 = true;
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
						component.transform.localPosition = new Vector3(component.transform.localPosition.x, 0.4f, component.transform.localPosition.z);
						component.gameObject.SetActive(false);
						component.gameObject.SetActive(true);
					}
					catch
					{
					}
				}
			}
		}
	}

	public void SetupWallTile(int x, int y, bool doChange)
	{
		this.origX = x;
		this.origY = y;
		TileData tileData = this.tileArray[x, y];
		if (doChange && this.endOfFrameBuild && !this.endOfFrameSetupTiles.Contains(tileData))
		{
			this.endOfFrameSetupTiles.Add(tileData);
		}
		if (!doChange || this.WallExist(x, y, tileExistType.Shadow))
		{
			wallMaterialType wallMaterial = tileData.wallMaterial;
			if (wallMaterial != wallMaterialType.Door && wallMaterial != wallMaterialType.Window)
			{
				this.tileLogic.SetupWalls(x, y);
			}
			if (tileData.isNearDoor > 0)
			{
				this.tileLogic.setupWallNearDoor(x, y, tileData.isNearDoor);
			}
			this.tileLogic.SetupShadows(x, y);
			if (wallMaterial == wallMaterialType.Door || wallMaterial == wallMaterialType.Window)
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
		int wallMaterialOffset = tileData.wallMaterialOffset;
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
			if (tileData.wallSide == wallSideType.Front)
			{
				if (this.justSetWallTop)
				{
					TileData tileData2 = this.tileArray[x, y];
					if (this.WallExist(tileData2) && tileData2.wallSize.x != 0f)
					{
						Vector2 wallSize = tileData2.wallSize;
						Vector2 wallOffset = tileData2.wallOffset;
						if (tileData.isNearWindowS > 0)
						{
							wallSize = new Vector2(0.4f, 0.48f);
							wallOffset = new Vector2(0f, 0.32f);
						}
						tileData2.wallSize = wallSize;
						tileData2.wallOffset = wallOffset;
						this.SetWallNearFrontY(x, y);
					}
				}
			}
			else
			{
				if (tileData.wallSide == wallSideType.Top)
				{
					TileData tileData3 = this.tileArray[x, y];
					if (this.WallExist(tileData3) && tileData3.wallSize.x != 0f)
					{
						tileData3.wallSize = Vector2.zero;
						tileData3.wallOffset = Vector2.zero;
					}
				}
				GameObject gameObject = this.loadLevel.wallNormalFrontPrefab;
				if (this.noLightColliders)
				{
					gameObject = this.loadLevel.wallNormalNoLightPrefab;
					if (tileData.wallMaterial == wallMaterialType.None)
					{
						gameObject = this.loadLevel.wallNormalFrontNoLightPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Normal)
					{
						gameObject = this.loadLevel.wallNormalFrontNoLightPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Wood)
					{
						gameObject = this.loadLevel.wallWoodFrontNoLightPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Border)
					{
						gameObject = this.loadLevel.wallBorderFrontNoLightPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Steel)
					{
						gameObject = this.loadLevel.wallSteelFrontNoLightPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Glass)
					{
						gameObject = this.loadLevel.wallGlassFrontNoLightPrefab;
					}
				}
				else if (tileData.wallMaterial == wallMaterialType.None)
				{
					gameObject = this.loadLevel.wallNormalFrontPrefab;
				}
				else if (tileData.wallMaterial == wallMaterialType.Normal)
				{
					gameObject = this.loadLevel.wallNormalFrontPrefab;
				}
				else if (tileData.wallMaterial == wallMaterialType.Wood)
				{
					gameObject = this.loadLevel.wallWoodFrontPrefab;
				}
				else if (tileData.wallMaterial == wallMaterialType.Border)
				{
					gameObject = this.loadLevel.wallBorderFrontPrefab;
				}
				else if (tileData.wallMaterial == wallMaterialType.Steel)
				{
					gameObject = this.loadLevel.wallSteelFrontPrefab;
				}
				else if (tileData.wallMaterial == wallMaterialType.Glass)
				{
					gameObject = this.loadLevel.wallGlassFrontPrefab;
				}
				Vector3 tilePosition = this.tilemapWalls.GetTilePosition(x, y);
				Vector2 vector = new Vector2(tilePosition.x + 0.32f, tilePosition.y + 0.32f);
				tileData.wallSize = new Vector2(0.641f, 0.44f);
				tileData.wallOffset = new Vector2(0f, 0.1f);
				tileData.posX = x;
				tileData.posY = y;
				tileData.wallSide = wallSideType.Front;
				if (this.justSetWallTop)
				{
					TileData tileData4 = this.tileArray[x, y];
					Vector2 wallSize2 = tileData4.wallSize;
					Vector2 wallOffset2 = tileData4.wallOffset;
					if (tileData.isNearWindowS > 0)
					{
						wallSize2 = new Vector2(0.4f, 0.48f);
						wallOffset2 = new Vector2(0f, 0.32f);
					}
					tileData4.wallSize = wallSize2;
					tileData4.wallOffset = wallOffset2;
					this.SetWallNearFrontY(x, y);
				}
			}
		}
		else if (!flag)
		{
			if (this.tilemapWalls.GetTile(x, y, 0) != -1)
			{
				if (tileData.wallSide == wallSideType.Top)
				{
					if (this.justSetWallTop)
					{
						TileData tileData5 = this.tileArray[x, y];
						int num2 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f, (float)y * 0.64f), this.hitsAlloc);
						if (this.WallExist(tileData5) && tileData5.wallSize.x != 0f)
						{
							Vector2 wallSize3 = tileData5.wallSize;
							Vector2 wallOffset3 = tileData5.wallOffset;
							wallSize3 = new Vector2(0.641f, 0.72f);
							wallOffset3 = new Vector2(0f, 0.04f);
							tileData5.wallSize = wallSize3;
							tileData5.wallOffset = wallOffset3;
							this.SetWallNearFrontY2(x, y);
							if (!this.gc.loadComplete || this.settingDoorFirstTime)
							{
								this.DetermineDoorLightObstacle(x, y);
							}
						}
					}
				}
				else
				{
					if (tileData.wallSide == wallSideType.Front)
					{
						TileData tileData6 = this.tileArray[x, y];
						if (this.WallExist(tileData6) && tileData6.wallSize.x != 0f)
						{
							tileData6.wallSize = Vector2.zero;
							tileData6.wallOffset = Vector2.zero;
						}
					}
					GameObject gameObject2 = this.loadLevel.wallNormalPrefab;
					if (this.noLightColliders)
					{
						gameObject2 = this.loadLevel.wallNormalNoLightPrefab;
						if (tileData.wallMaterial == wallMaterialType.None)
						{
							gameObject2 = this.loadLevel.wallNormalNoLightPrefab;
						}
						else if (tileData.wallMaterial == wallMaterialType.Normal)
						{
							gameObject2 = this.loadLevel.wallNormalNoLightPrefab;
						}
						else if (tileData.wallMaterial == wallMaterialType.Wood)
						{
							gameObject2 = this.loadLevel.wallWoodNoLightPrefab;
						}
						else if (tileData.wallMaterial == wallMaterialType.Border)
						{
							gameObject2 = this.loadLevel.wallBorderNoLightPrefab;
						}
						else if (tileData.wallMaterial == wallMaterialType.Steel)
						{
							gameObject2 = this.loadLevel.wallSteelNoLightPrefab;
						}
						else if (tileData.wallMaterial == wallMaterialType.Glass)
						{
							gameObject2 = this.loadLevel.wallGlassNoLightPrefab;
						}
					}
					else if (tileData.wallMaterial == wallMaterialType.None)
					{
						gameObject2 = this.loadLevel.wallNormalPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Normal)
					{
						gameObject2 = this.loadLevel.wallNormalPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Wood)
					{
						gameObject2 = this.loadLevel.wallWoodPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Border)
					{
						gameObject2 = this.loadLevel.wallBorderPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Steel)
					{
						gameObject2 = this.loadLevel.wallSteelPrefab;
					}
					else if (tileData.wallMaterial == wallMaterialType.Glass)
					{
						gameObject2 = this.loadLevel.wallGlassPrefab;
					}
					Vector2 vector2 = this.tilemapWalls.GetTilePosition(x, y);
					Vector2 vector3 = new Vector2(vector2.x + 0.32f, vector2.y + 0.32f);
					tileData.wallSize = new Vector2(0.641f, 0.64f);
					tileData.wallOffset = Vector2.zero;
					tileData.posX = x;
					tileData.posY = y;
					tileData.wallSide = wallSideType.Top;
					if (this.justSetWallTop)
					{
						TileData tileData7 = this.tileArray[x, y];
						Vector2 wallSize4 = tileData7.wallSize;
						Vector2 wallOffset4 = tileData7.wallOffset;
						wallSize4 = new Vector2(0.641f, 0.72f);
						wallOffset4 = new Vector2(0f, 0.04f);
						tileData7.wallSize = wallSize4;
						tileData7.wallOffset = wallOffset4;
						this.SetWallNearFrontY2(x, y);
					}
				}
			}
		}
		TileData tileData8 = this.tileArray[x, y];
		if (this.WallExist(tileData8) && tileData8.wallSize.x != 0f)
		{
			this.SetWallSizeX(x, y);
		}
		int num3 = this.tileArray[x, y].wallTileBeforeOffset;
		if (!this.WallExist(x, y))
		{
			num3 = 0;
		}
		if (num3 == 13)
		{
			this.setWallTopSameY(x, y, 8);
		}
		else if (num3 == 14)
		{
			this.setWallTopSameY(x, y, 10);
		}
		else if (num3 == 15)
		{
			this.setWallTopSameY(x, y, 11);
		}
		else if (num3 == 22)
		{
			this.setWallTopSameY(x, y, 10);
		}
		else if (num3 == 23)
		{
			this.setWallTopSameY(x, y, 11);
		}
		else if (num3 == 26)
		{
			this.setWallTopSameY(x, y, 11);
		}
		else if (num3 == 27)
		{
			this.setWallTopSameY(x, y, 10);
		}
		this.justSetWallTop = false;
	}

	public void SetWallSizeX(int x, int y)
	{
		int wallTileBeforeOffset = this.tileArray[x, y].wallTileBeforeOffset;
		TileData tileData = this.tileArray[x, y];
		TileData tileData2 = this.tileArray[Mathf.Clamp(x + 1, 0, 159), y];
		TileData tileData3 = this.tileArray[Mathf.Clamp(x - 1, 0, 159), y];
		bool flag = tileData2.wallMaterial == wallMaterialType.Door || tileData2.wallMaterial == wallMaterialType.Window;
		bool flag2 = tileData3.wallMaterial == wallMaterialType.Door || tileData3.wallMaterial == wallMaterialType.Window;
		Vector2 wallSize = tileData.wallSize;
		Vector2 wallOffset = tileData.wallOffset;
		if (wallTileBeforeOffset == 1 || (wallTileBeforeOffset == 2 && flag2) || (wallTileBeforeOffset == 3 && flag) || wallTileBeforeOffset == 5 || wallTileBeforeOffset == 24 || wallTileBeforeOffset == 25 || wallTileBeforeOffset == 28 || wallTileBeforeOffset == 29 || wallTileBeforeOffset == 30 || wallTileBeforeOffset == 31 || wallTileBeforeOffset == 32 || wallTileBeforeOffset == 33 || wallTileBeforeOffset == 34 || wallTileBeforeOffset == 35)
		{
			wallSize = new Vector2(0.641f, wallSize.y);
			wallOffset = new Vector2(0f, wallOffset.y);
			tileData.wallSize = wallSize;
			tileData.wallOffset = wallOffset;
		}
		else if (wallTileBeforeOffset == 0 || wallTileBeforeOffset == 4 || wallTileBeforeOffset == 9 || wallTileBeforeOffset == 10 || wallTileBeforeOffset == 11 || wallTileBeforeOffset == 13 || wallTileBeforeOffset == 14 || wallTileBeforeOffset == 15 || wallTileBeforeOffset == 26 || wallTileBeforeOffset == 27)
		{
			wallSize = new Vector2(0.4f, wallSize.y);
			wallOffset = new Vector2(0f, wallOffset.y);
			tileData.wallSize = wallSize;
			tileData.wallOffset = wallOffset;
		}
		else if (wallTileBeforeOffset == 2 || wallTileBeforeOffset == 6 || wallTileBeforeOffset == 18 || wallTileBeforeOffset == 21 || wallTileBeforeOffset == 22)
		{
			wallSize = new Vector2(0.52f, wallSize.y);
			wallOffset = new Vector2(0.06f, wallOffset.y);
			tileData.wallSize = wallSize;
			tileData.wallOffset = wallOffset;
		}
		else if (wallTileBeforeOffset == 3 || wallTileBeforeOffset == 7 || wallTileBeforeOffset == 19 || wallTileBeforeOffset == 20 || wallTileBeforeOffset == 23)
		{
			wallSize = new Vector2(0.52f, wallSize.y);
			wallOffset = new Vector2(-0.06f, wallOffset.y);
			tileData.wallSize = wallSize;
			tileData.wallOffset = wallOffset;
		}
	}

	public void DestroyDoorsWindowsNearWalls(float x, float y, Agent lastHitByAgent)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		if (this.gc.loadComplete && this.tileArray[num, num2].isNearDoorGeneral)
		{
			List<ObjectReal> objectRealList = this.gc.objectRealList;
			for (int i = 0; i < objectRealList.Count; i++)
			{
				ObjectReal objectReal = objectRealList[i];
				if (objectReal.objectName == "Door")
				{
					if (Vector2.Distance(objectReal.curPosition, new Vector2(x, y)) < 1.28f)
					{
						if (lastHitByAgent != null)
						{
							objectReal.lastHitByAgent = lastHitByAgent;
						}
						objectReal.DestroyMe();
						break;
					}
				}
				else if (objectReal.objectName == "Window" && Vector2.Distance(objectReal.curPosition, new Vector2(x, y)) < 1.28f)
				{
					Window window = (Window)objectReal;
					if (!window.broken)
					{
						window.SpawnShards(null);
					}
					if (lastHitByAgent != null)
					{
						objectReal.lastHitByAgent = lastHitByAgent;
					}
					if (!window.specialDestroying)
					{
						window.SpecialWindowDestroy(null);
					}
					break;
				}
			}
		}
		if (this.gc.loadComplete && this.tileArray[num, num2].isNearAttachedObject)
		{
			List<ObjectReal> objectRealListWithDestroyed = this.gc.objectRealListWithDestroyed;
			for (int j = 0; j < objectRealListWithDestroyed.Count; j++)
			{
				ObjectReal objectReal2 = objectRealListWithDestroyed[j];
				if (objectReal2.attachedToWall && !objectReal2.destroyed && !objectReal2.destroying)
				{
					if (objectReal2.objectName == "Crusher")
					{
						Crusher crusher = (Crusher)objectReal2;
						if (Vector2.Distance(crusher.originalPosition, new Vector2(x, y)) < 1.28f)
						{
							if (lastHitByAgent != null)
							{
								objectReal2.lastHitByAgent = lastHitByAgent;
							}
							objectReal2.DestroyMe();
						}
					}
					else if (Vector2.Distance(objectReal2.curPosition, new Vector2(x, y)) < 1.28f)
					{
						if (lastHitByAgent != null)
						{
							objectReal2.lastHitByAgent = lastHitByAgent;
						}
						objectReal2.DestroyMe();
					}
				}
			}
		}
	}

	public void DestroyWallTileAtPosition(float x, float y, bool checkPrisonWallDown, Agent lastHitByAgent)
	{
		this.DestroyWallTileAtPosition(x, y, Vector3.zero, checkPrisonWallDown, lastHitByAgent, false, false, false, null);
	}

	public void DestroyWallTileAtPosition(float x, float y, bool checkPrisonWallDown, Agent lastHitByAgent, bool burntDown)
	{
		this.DestroyWallTileAtPosition(x, y, Vector3.zero, checkPrisonWallDown, lastHitByAgent, burntDown, false, false, null);
	}

	public void DestroyWallTileAtPosition(float x, float y, Vector3 objectPos, bool checkPrisonWallDown, Agent lastHitByAgent, bool burntDown, bool makeNoise, bool cameFromOtherPlayer, Agent agentBody)
	{
		float num = 0f;
		if (this.gc.loadComplete)
		{
			num = 0.12f;
		}
		int num2 = (int)((x + 0.32f) / 0.64f);
		int num3 = (int)((y + 0.32f) / 0.64f);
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
		TileData tileData = this.tileArray[num2, num3];
		if (tileData.arenaFloor && this.gc.loadComplete)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.startingChunk == tileData.chunkID && objectReal.objectName == "EventTriggerFloor")
				{
					EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
					eventTriggerFloor.MakeNonFunctional(null);
					eventTriggerFloor.wallsBroken = true;
				}
			}
		}
		if (tileData.destroyedWall)
		{
			return;
		}
		tileData.destroyedWall = true;
		if (this.gc.loadComplete)
		{
			this.gc.spawnerMain.SpawnParticleEffect("WallDestroyed", new Vector2(x, y), 0f);
		}
		if (gameObject != null && this.gc.loadComplete)
		{
			gameObject.GetComponent<GraphUpdateScene>().Apply();
		}
		if (gameObject != null)
		{
			gameObject.SetActive(false);
		}
		if (this.gc.serverPlayer)
		{
			for (int j = 0; j < this.gc.firesList.Count; j++)
			{
				Fire fire = this.gc.firesList[j];
				if ((fire.burningObject == gameObject || (fire.curTileData.posX == tileData.posX && fire.curTileData.posY == tileData.posY)) && !fire.destroying)
				{
					fire.timeLeft = 0f;
					fire.DestroyMe();
				}
			}
		}
		string text = string.Empty;
		if (wallMaterialOffset == 0 || wallMaterialOffset == 116 || wallMaterialOffset == 148 || wallMaterialOffset == 156 || wallMaterialOffset == 164 || wallMaterialOffset == 292)
		{
			text = "WallBrick";
		}
		else if (wallMaterialOffset == 36 || wallMaterialOffset == 130 || wallMaterialOffset == 172 || wallMaterialOffset == 180 || wallMaterialOffset == 188 || wallMaterialOffset == 276)
		{
			text = "WallWood";
		}
		else if (wallMaterialOffset == 108 || wallMaterialOffset == 138 || wallMaterialOffset == 196 || wallMaterialOffset == 204 || wallMaterialOffset == 212 || wallMaterialOffset == 284)
		{
			text = "WallSteel";
		}
		else if (wallMaterialOffset == 72 || wallMaterialOffset == 244 || wallMaterialOffset == 220 || wallMaterialOffset == 228 || wallMaterialOffset == 236 || wallMaterialOffset == 300)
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
					this.gc.playerAgent.objectMult.DestroyWall(new Vector2(x, y), objectPos, burntDown, makeNoise, agentBody);
				}
				else
				{
					this.gc.playerAgent.objectMult.DestroyWall(new Vector2(x, y), objectPos, burntDown, makeNoise, agentBody);
				}
			}
		}
		else if (this.gc.loadComplete && gameObject == null && this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.DestroyWall(new Vector2(x, y), Vector3.zero, burntDown, makeNoise, agentBody);
			}
			else
			{
				this.gc.playerAgent.objectMult.DestroyWall(new Vector2(x, y), Vector3.zero, burntDown, makeNoise, agentBody);
			}
		}
		if (this.gc.loadComplete)
		{
			if (this.gc.multiplayerMode && makeNoise && cameFromOtherPlayer && agentBody != null)
			{
				this.gc.audioHandler.Play(agentBody, "WallDestroy");
				if (text == "WallGlass")
				{
					this.gc.audioHandler.Play(agentBody, "WallDestroyGlass");
				}
			}
			if (this.gc.serverPlayer && this.gc.levelFeeling == "Ooze")
			{
				if (this.GetTileData(new Vector3(x + 0.64f, y)).spillOoze)
				{
					OozeEdge oozeEdge = new OozeEdge();
					oozeEdge.oozeEdgePosition = new Vector2(x + 0.64f, y);
					oozeEdge.oozeEdgeTime = 0;
					oozeEdge.oozeEdgeTimeLimit = global::UnityEngine.Random.Range(8, 15);
					this.oozeEdges.Add(oozeEdge);
				}
				if (this.GetTileData(new Vector3(x - 0.64f, y)).spillOoze)
				{
					OozeEdge oozeEdge2 = new OozeEdge();
					oozeEdge2.oozeEdgePosition = new Vector2(x - 0.64f, y);
					oozeEdge2.oozeEdgeTime = 0;
					oozeEdge2.oozeEdgeTimeLimit = global::UnityEngine.Random.Range(8, 15);
					this.oozeEdges.Add(oozeEdge2);
				}
				if (this.GetTileData(new Vector3(x, y + 0.64f)).spillOoze)
				{
					OozeEdge oozeEdge3 = new OozeEdge();
					oozeEdge3.oozeEdgePosition = new Vector2(x, y + 0.64f);
					oozeEdge3.oozeEdgeTime = 0;
					oozeEdge3.oozeEdgeTimeLimit = global::UnityEngine.Random.Range(8, 15);
					this.oozeEdges.Add(oozeEdge3);
				}
				if (this.GetTileData(new Vector3(x, y - 0.64f)).spillOoze)
				{
					OozeEdge oozeEdge4 = new OozeEdge();
					oozeEdge4.oozeEdgePosition = new Vector2(x, y - 0.64f);
					oozeEdge4.oozeEdgeTime = 0;
					oozeEdge4.oozeEdgeTimeLimit = global::UnityEngine.Random.Range(8, 15);
					this.oozeEdges.Add(oozeEdge4);
				}
			}
		}
		if (objectPos != Vector3.zero && !flag)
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
		if (this.gc.loadCompleteEarly)
		{
			string levelType = string.Empty;
			if (wallType == "WallCave" || wallType == "WallGlass" || wallType == "WallHedge")
			{
				levelType = string.Empty;
			}
			else if (this.gc.levelTheme == 0)
			{
				levelType = string.Empty;
			}
			else if (this.gc.levelTheme == 1)
			{
				levelType = "Industrial";
			}
			else if (this.gc.levelTheme == 2)
			{
				levelType = "Outdoor";
			}
			else if (this.gc.levelTheme == 3)
			{
				levelType = "Downtown";
			}
			else if (this.gc.levelTheme == 4)
			{
				levelType = "Uptown";
			}
			else if (this.gc.levelTheme == 5)
			{
				levelType = "Mayor";
			}
			InvItem wreckage = new InvItem();
			wreckage.invItemName = "Wreckage";
			wreckage.SetupDetails(false);
			wreckage.LoadItemSprite(wallType + levelType + "Wreckage1");
			Item thisWreckage = this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown);
			thisWreckage.wallType = wallType;
			yield return new WaitForSeconds(0.1f);
			if (this.gc.loadCompleteEarly)
			{
				wreckage.LoadItemSprite(wallType + levelType + "Wreckage2");
				thisWreckage = this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown);
				thisWreckage.wallType = wallType;
				yield return new WaitForSeconds(0.1f);
				if (this.gc.loadCompleteEarly)
				{
					wreckage.LoadItemSprite(wallType + levelType + "Wreckage3");
					thisWreckage = this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown);
					thisWreckage.wallType = wallType;
				}
			}
		}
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
		this.tileArray[x, y].wallSide = wallSideType.None;
		if (this.gc.loadLevel.setupInitialWalls)
		{
			this.minimapUpdates.Add(new Vector2((float)x, (float)y));
			if (!this.endOfFrameBuild)
			{
				this.endOfFrameBuild = true;
				base.StartCoroutine(this.BuildAtEndOfFrame(x, y));
			}
			if (!this.endOfFrameBuild2)
			{
				this.endOfFrameBuild2 = true;
				base.StartCoroutine(this.BuildAtEndOfFrame2(x, y));
			}
		}
		this.SetupWallTile(x + 1, y, true);
		this.SetupWallTile(x - 1, y, true);
		this.SetupWallTile(x, y + 1, true);
		this.SetupWallTile(x, y - 1, true);
		this.SetupWallTile(x + 1, y + 1, true);
		this.SetupWallTile(x + 1, y - 1, true);
		this.SetupWallTile(x - 1, y + 1, true);
		this.SetupWallTile(x - 1, y - 1, true);
		if (checkPrisonWallDown && this.gc.serverPlayer)
		{
			this.PrisonWallDownCheck(x, y);
		}
		this.DirtyWalls();
	}

	public void BuildWallObject(TileData myTileData)
	{
		if (myTileData.wallMaterial != wallMaterialType.None && myTileData.wallSize.x != 0f && !myTileData.destroyedWall)
		{
			if (myTileData.wallCollider == null)
			{
				Vector3 tilePosition = this.gc.tileInfo.tilemapWalls.GetTilePosition(myTileData.posX, myTileData.posY);
				Vector2 vector = new Vector2(tilePosition.x + 0.32f, tilePosition.y + 0.32f);
				bool flag = false;
				if (myTileData.wallSide == wallSideType.Front)
				{
					flag = true;
				}
				GameObject gameObject = this.gc.poolsScene.SpawnWall(flag, myTileData.wallMaterial, vector, myTileData);
				this.gc.wallsList.Add(gameObject);
				myTileData.wallCollider = gameObject.GetComponent<BoxCollider2D>();
				ColliderInfo colliderInfo = new ColliderInfo();
				colliderInfo.go = gameObject;
				colliderInfo.pos = vector;
				colliderInfo.collider = myTileData.wallCollider;
				this.gc.collidersList.Add(colliderInfo);
			}
			if (myTileData.wallOffset != myTileData.wallCollider.offset)
			{
				myTileData.wallCollider.offset = myTileData.wallOffset;
			}
		}
	}

	private IEnumerator BuildAtEndOfFrame(int x, int y)
	{
		yield return new WaitForEndOfFrame();
		for (int i = 0; i < this.endOfFrameSetupTiles.Count; i++)
		{
			this.BuildWallObject(this.endOfFrameSetupTiles[i]);
		}
		this.endOfFrameSetupTiles.Clear();
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			this.gc.objectRealList[j].particleStoppingPoint = Vector3.zero;
			if (this.gc.objectRealList[j].needsParticleStoppingPoint && this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				if (this.gc.objectRealList[j].objectName == "FireSpewer")
				{
					this.gc.objectRealList[j].GetComponent<FireSpewer>().particleStoppingPointFireSpewer = Vector3.zero;
				}
				else if (this.gc.objectRealList[j].objectName == "FireHydrant")
				{
					this.gc.objectRealList[j].GetComponent<FireHydrant>().particleStoppingPointFireHydrant = Vector3.zero;
				}
			}
		}
		this.endOfFrameBuild = false;
		yield break;
	}

	private IEnumerator BuildAtEndOfFrame2(int x, int y)
	{
		yield return null;
		yield return null;
		yield return new WaitForEndOfFrame();
		this.tilemapWalls.Build();
		this.tilemapWallTops.Build();
		this.tilemapShadows.Build();
		if (this.minimapUpdates.Count > 0)
		{
			for (int i = 0; i < this.minimapUpdates.Count; i++)
			{
				this.gc.minimap.UpdateMiniMapTileLight((int)this.minimapUpdates[i].x, (int)this.minimapUpdates[i].y);
			}
			this.gc.minimap.ApplyMinimapTexture();
			this.minimapUpdates.Clear();
		}
		this.endOfFrameBuild2 = false;
		yield break;
	}

	public wallMaterialType GetWallMaterial(float x, float y)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		return this.tileArray[num, num2].wallMaterial;
	}

	public void ToggleDoorAtPosition(float x, float y, bool destroyed, bool open)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		this.ToggleDoor(num, num2, destroyed, open);
	}

	public void ToggleDoor(int x, int y, bool destroyed, bool open)
	{
		TileData tileData = this.tileArray[x, y];
		if (!open && !destroyed)
		{
			tileData.wallMaterial = wallMaterialType.Door;
		}
		else if (destroyed)
		{
			tileData.wallMaterial = wallMaterialType.None;
		}
		else
		{
			tileData.wallMaterial = wallMaterialType.DoorOpen;
		}
		if (destroyed)
		{
			this.tilemapShadows.SetTile(x, y, 0, -1);
			this.tilemapShadows.SetTile(x + 1, y, 0, -1);
			this.tilemapShadows.SetTile(x, y + 1, 0, -1);
			this.tilemapShadows.SetTile(x + 1, y + 1, 0, -1);
		}
		this.SetupWallTile(x, y, true);
		this.SetupWallTile(x + 1, y, true);
		this.SetupWallTile(x - 1, y, true);
		this.SetupWallTile(x, y + 1, true);
		this.SetupWallTile(x, y - 1, true);
		this.SetupWallTile(x + 1, y + 1, true);
		this.SetupWallTile(x + 1, y - 1, true);
		this.SetupWallTile(x - 1, y + 1, true);
		this.SetupWallTile(x - 1, y - 1, true);
		if (!this.WallExist(x, y + 1, tileExistType.Shadow) && !this.WallExist(x, y - 1, tileExistType.Shadow))
		{
			if (!this.WallExist(x + 1, y, tileExistType.Shadow))
			{
				this.setShadow(x + 1, y, -1);
				this.setShadow(x + 1, y + 1, -1);
			}
			if (!this.WallExist(x - 1, y, tileExistType.Shadow))
			{
				this.setShadow(x, y, -1);
				this.setShadow(x, y + 1, -1);
			}
		}
		else if (!this.WallExist(x + 1, y, tileExistType.Shadow) && !this.WallExist(x - 1, y, tileExistType.Shadow))
		{
			if (!this.WallExist(x, y + 1, tileExistType.Shadow))
			{
				this.setShadow(x, y, -1);
				this.setShadow(x, y + 1, -1);
				this.setShadow(x + 1, y + 1, -1);
			}
			if (!this.WallExist(x, y - 1, tileExistType.Shadow))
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
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		this.SetupWindow(num, num2, destroyed);
		this.SetupWallTile(num, num2 - 1, true);
	}

	public void SetupWindow(int x, int y, bool destroyed)
	{
		TileData tileData = this.tileArray[x, y];
		if (!destroyed)
		{
			tileData.wallMaterial = wallMaterialType.Window;
		}
		else if (destroyed)
		{
			tileData.wallMaterial = wallMaterialType.None;
		}
		if (destroyed)
		{
			this.tilemapShadows.SetTile(x, y, 0, -1);
			this.tilemapShadows.SetTile(x + 1, y, 0, -1);
			this.tilemapShadows.SetTile(x, y + 1, 0, -1);
			this.tilemapShadows.SetTile(x + 1, y + 1, 0, -1);
		}
		this.justSettingUpWindow = true;
		this.SetupWallTile(x, y, true);
		this.SetupWallTile(x + 1, y, true);
		this.SetupWallTile(x - 1, y, true);
		this.SetupWallTile(x, y + 1, true);
		this.SetupWallTile(x, y - 1, true);
		this.SetupWallTile(x + 1, y + 1, true);
		this.SetupWallTile(x + 1, y - 1, true);
		this.SetupWallTile(x - 1, y + 1, true);
		this.SetupWallTile(x - 1, y - 1, true);
		this.justSettingUpWindow = false;
		if (!this.WallExist(x, y + 1, tileExistType.Shadow) && !this.WallExist(x, y - 1, tileExistType.Shadow))
		{
			if (!this.WallExist(x + 1, y, tileExistType.Shadow))
			{
				this.setShadow(x + 1, y, -1);
				this.setShadow(x + 1, y + 1, -1);
			}
			if (!this.WallExist(x - 1, y, tileExistType.Shadow))
			{
				this.setShadow(x, y, -1);
				this.setShadow(x, y + 1, -1);
			}
		}
		else if (!this.WallExist(x + 1, y, tileExistType.Shadow) && !this.WallExist(x - 1, y, tileExistType.Shadow))
		{
			if (!this.WallExist(x, y + 1, tileExistType.Shadow))
			{
				this.setShadow(x, y, -1);
				this.setShadow(x, y + 1, -1);
				this.setShadow(x + 1, y + 1, -1);
			}
			if (!this.WallExist(x, y - 1, tileExistType.Shadow))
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
		if (!this.WallExist(x + 1, y, tileExistType.Shadow) && !this.WallExist(x - 1, y, tileExistType.Shadow) && !this.WallExist(x, y + 1, tileExistType.Shadow) && !this.WallExist(x, y - 1, tileExistType.Shadow))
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
		TileData tileData = this.tileArray[x, y];
		if ((this.WallExist(x + 1, y) || this.WallExist(x - 1, y)) && (this.WallExist(x, y + 1) || this.WallExist(x, y - 1)))
		{
			flag = true;
		}
		if (tileData.prison > 0)
		{
			foreach (PrisonBroken prisonBroken in this.prisonsBroken)
			{
				if (prisonBroken.prisonID == tileData.prison && prisonBroken.chunkID == tileData.chunkID)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			PrisonBroken prisonBroken2 = new PrisonBroken();
			prisonBroken2.chunkID = tileData.chunkID;
			prisonBroken2.prisonID = tileData.prison;
			this.prisonsBroken.Add(prisonBroken2);
			List<ObjectReal> objectRealList = this.gc.objectRealList;
			for (int i = 0; i < objectRealList.Count; i++)
			{
				ObjectReal objectReal = objectRealList[i];
				if (objectReal.objectName == "Door")
				{
					Door door = (Door)objectReal;
					if (door.locked && door.prisonDoor == tileData.prison && door.startingChunk == tileData.chunkID)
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
		int num = (int)((pos.x + 0.32f) / 0.64f);
		int num2 = (int)((pos.y + 0.32f) / 0.64f);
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

	public TileData GetTileDataAndNearWater(Agent myAgent, Vector2 agentPos)
	{
		int num = (int)((agentPos.x + 0.32f) / 0.64f);
		int num2 = (int)((agentPos.y + 0.32f) / 0.64f);
		TileData tileData;
		if ((this.gc.levelTheme == 0 || this.gc.levelTheme == 1) && !this.gc.loadLevel.hasLakes && !this.gc.customLevel && !this.gc.sessionDataBig.useCustomLevelChunks && !this.gc.wasLevelEditingChunk)
		{
			myAgent.nearWater = false;
			tileData = this.gc.tileInfo.tileArray[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2, 0, 159)];
			tileData.posX = num;
			tileData.posY = num2;
		}
		else if (num > 0 && num < 159 && num2 > 0 && num2 < 159)
		{
			if (this.gc.tileInfo.tileArray[num, num2].water || this.gc.tileInfo.tileArray[num + 1, num2 + 1].water || this.gc.tileInfo.tileArray[num + 1, num2 - 1].water || this.gc.tileInfo.tileArray[num + 1, num2].water || this.gc.tileInfo.tileArray[num - 1, num2 + 1].water || this.gc.tileInfo.tileArray[num - 1, num2 - 1].water || this.gc.tileInfo.tileArray[num - 1, num2].water || this.gc.tileInfo.tileArray[num, num2 + 1].water || this.gc.tileInfo.tileArray[num, num2 - 1].water)
			{
				myAgent.nearWater = true;
			}
			else
			{
				myAgent.nearWater = false;
			}
			tileData = this.gc.tileInfo.tileArray[num, num2];
			tileData.posX = num;
			tileData.posY = num2;
		}
		else
		{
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
			tileData = this.gc.tileInfo.tileArray[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2, 0, 159)];
			tileData.posX = num;
			tileData.posY = num2;
		}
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
		foreach (GameObject gameObject in this.gc.floorPenaltiesList)
		{
			if (Vector2.Distance(nearPosition, gameObject.transform.position) < 10f)
			{
				gameObject.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
				gameObject.GetComponent<GraphUpdateScene>().Apply();
			}
		}
	}

	public void TurnOffLights(int chunkID, bool onlyIndoors)
	{
		for (int i = 0; i < this.gc.lightRealsList.Count; i++)
		{
			if (this.gc.lightRealsList[i].startingChunk == chunkID && (!onlyIndoors || this.gc.tileInfo.IsIndoors(this.gc.lightRealsList[i].tr.position)))
			{
				this.gc.lightRealsList[i].gameObject.SetActive(false);
			}
		}
		if (this.gc.serverPlayer && this.gc.multiplayerMode && this.gc.playerAgent != null)
		{
			this.gc.playerAgent.objectMult.CallRpcTurnOffLights(chunkID, onlyIndoors);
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
		int num = (int)((pos.x + 0.32f) / 0.64f);
		int num2 = (int)((pos.y + 0.32f) / 0.64f);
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
		floorMaterialType floorMaterial = this.tileArray[num, num2].floorMaterial;
		floorMaterialType floorMaterial2 = this.tileArray[num, num2].floorMaterial3;
		return (floorMaterial2 != floorMaterialType.None && floorMaterial2 != floorMaterialType.Canal && floorMaterial2 != floorMaterialType.Pool && floorMaterial2 != floorMaterialType.CityParkFloor && floorMaterial2 != floorMaterialType.DirtFloor) || (floorMaterial != floorMaterialType.Canal && floorMaterial != floorMaterialType.Pool && floorMaterial != floorMaterialType.CityParkFloor && floorMaterial != floorMaterialType.DirtFloor && (this.tilemapFloors.GetTile(num, num2, 0) > 0 || (floorMaterial == floorMaterialType.ClearFloor && includeClearFloors)));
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
			else if (myTag == "PossibleToWalk")
			{
				if (collider2D.CompareTag("Wall") || collider2D.CompareTag("ObjectReal") || collider2D.CompareTag("ObjectRealSprite") || collider2D.CompareTag("Hole"))
				{
					return collider2D.gameObject;
				}
			}
			else if (myTag == "SafeToWalk")
			{
				if (collider2D.CompareTag("Wall") || collider2D.CompareTag("ObjectReal") || collider2D.CompareTag("ObjectRealSprite") || collider2D.CompareTag("Danger") || collider2D.CompareTag("Hole") || collider2D.CompareTag("ConveyorBelt") || collider2D.CompareTag("ItemImage"))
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
			if (collider2D.CompareTag(myTag))
			{
				try
				{
					if (collider2D.GetComponent<PlayfieldObject>().objectName == objectName || objectName == "Any")
					{
						return collider2D.gameObject;
					}
				}
				catch
				{
				}
			}
		}
		return null;
	}

	public GameObject IsOverlappingObjectSprite(Vector2 pos, string myTag, string objectName)
	{
		int num = Physics2D.OverlapPointNonAlloc(pos, this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.CompareTag(myTag) && (collider2D.GetComponent<ObjectSprite>().playFieldObject.objectName == objectName || objectName == "Any"))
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
			if (agent.oma.modProtectsProperty == 1 && agent.ownerID > 0)
			{
				int num = this.loadLevel.levelSizeAxis * 16 - 1;
				for (int j = 0; j < num; j++)
				{
					for (int k = 0; k < num; k++)
					{
						TileData tileData = this.tileArray[j, k];
						if (tileData.owner == agent.ownerID && tileData.chunkID == agent.startingChunk)
						{
							tileData.privateProperty = agent.ownerID;
							tileData.privateProperty2 = agent.ownerID;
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
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int l = 0; l < objectRealList.Count; l++)
		{
			ObjectReal objectReal = objectRealList[l];
			if (objectReal != null)
			{
				Vector3 vector2;
				if (objectReal.direction == "W")
				{
					vector2 = new Vector3(objectReal.tr.position.x - 0.02f, objectReal.tr.position.y - 0.2f, objectReal.tr.position.z);
				}
				else if (objectReal.direction == "E")
				{
					vector2 = new Vector3(objectReal.tr.position.x + 0.02f, objectReal.tr.position.y - 0.2f, objectReal.tr.position.z);
				}
				else if (objectReal.direction == "N")
				{
					vector2 = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y - 0.16f, objectReal.tr.position.z);
				}
				else
				{
					vector2 = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y - 0.2f, objectReal.tr.position.z);
				}
				int num2 = (int)((vector2.x + 0.32f) / 0.64f);
				int num3 = (int)((vector2.y + 0.32f) / 0.64f);
				TileData tileData2 = this.tileArray[num2, num3];
				if (tileData2.owner > 0 && objectReal.owner == 0 && this.gc.levelType != "HomeBase")
				{
					objectReal.owner = tileData2.owner;
				}
				if (objectReal.objectName == "Door")
				{
					Door door = (Door)objectReal;
					if (door.locked)
					{
						int num4 = this.loadLevel.levelSizeAxis * 16 - 1;
						for (int m = 0; m < num4; m++)
						{
							for (int n = 0; n < num4; n++)
							{
								TileData tileData3 = this.tileArray[m, n];
								if (tileData3.owner == door.owner && tileData3.chunkID == door.startingChunk)
								{
									tileData3.privateProperty = door.owner;
									this.tilemapOverlays.SetTile(m, n, 0, 0);
								}
							}
						}
					}
				}
			}
		}
		List<Item> itemList = this.gc.itemList;
		for (int num5 = 0; num5 < itemList.Count; num5++)
		{
			Item item = itemList[num5];
			Vector2 vector3 = item.tr.position;
			int num6 = (int)((vector3.x + 0.32f) / 0.64f);
			int num7 = (int)((vector3.y + 0.32f) / 0.64f);
			TileData tileData4 = this.tileArray[num6, num7];
			if (tileData4.owner > 0 && item.startingOwner == 0 && item.invItem.canHaveStartingOwner)
			{
				item.startingOwner = tileData4.owner;
			}
		}
	}

	public void DeterminePrisons()
	{
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int i = 0; i < objectRealList.Count; i++)
		{
			ObjectReal objectReal = objectRealList[i];
			if (objectReal != null)
			{
				Vector2 vector = objectReal.tr.position;
				int num = (int)((vector.x + 0.32f) / 0.64f);
				int num2 = (int)((vector.y + 0.32f) / 0.64f);
				TileData tileData = this.tileArray[num, num2];
				if (objectReal.objectName == "Door")
				{
					Door door = (Door)objectReal;
					if (door.locked)
					{
						if (tileData.prison == 0)
						{
							num = (int)(vector.x / 0.64f);
							num2 = (int)(vector.y / 0.64f);
							tileData = this.tileArray[num, num2];
							if (tileData.prison > 0)
							{
								Debug.LogError("Error Set Prison on Second Try: " + door);
							}
						}
						if (tileData.prison > 0)
						{
							door.prisonDoor = tileData.prison;
							door.graphUpdateScene.setTag = 5;
							door.graphUpdateScene.Apply();
						}
					}
				}
				if (tileData.prison > 0)
				{
					if (objectReal.objectName == "Door")
					{
						Debug.Log(string.Concat(new object[] { "Set Door Prison: ", objectReal, " - ", tileData.prison }));
					}
					objectReal.prisonObject = tileData.prison;
				}
			}
		}
		List<Item> itemList = this.gc.itemList;
		for (int j = 0; j < itemList.Count; j++)
		{
			Item item = itemList[j];
			Vector2 vector2 = item.tr.position;
			int num3 = (int)((vector2.x + 0.32f) / 0.64f);
			int num4 = (int)((vector2.y + 0.32f) / 0.64f);
			TileData tileData2 = this.tileArray[num3, num4];
			if (tileData2.prison > 0)
			{
				item.prisonObject = tileData2.prison;
			}
		}
		for (int k = 0; k < this.gc.agentList.Count; k++)
		{
			Agent agent = this.gc.agentList[k];
			if (agent != null)
			{
				Vector2 vector3 = agent.tr.position;
				int num5 = (int)((vector3.x + 0.32f) / 0.64f);
				int num6 = (int)((vector3.y + 0.32f) / 0.64f);
				TileData tileData3 = this.tileArray[num5, num6];
				if (tileData3.prison > 0)
				{
					Debug.Log(string.Concat(new object[] { "Set Agent Prisoner: ", agent, " - ", tileData3.prison }));
					agent.prisoner = tileData3.prison;
				}
			}
		}
		for (int l = 0; l < this.loadLevel.levelSizeAxis * 16; l++)
		{
			for (int m = 0; m < this.loadLevel.levelSizeAxis * 16; m++)
			{
				if (this.tileArray[l, m].prison > 0)
				{
					this.tilemapOverlays.SetTile(l, m, 1, 0);
				}
			}
		}
	}

	public bool DifferentLockdownZones(TileData tileData1, TileData tileData2)
	{
		return tileData1.lockdownZone != tileData2.lockdownZone && this.gc.lockdown;
	}

	public bool SafeToWalk(Agent myAgent, Vector3 myPos)
	{
		TileData tileData = this.GetTileData(myPos);
		bool flag = true;
		if (tileData.hole)
		{
			flag = false;
		}
		else if (tileData.conveyorBelt)
		{
			flag = false;
		}
		else if (tileData.dangerousToWalk && (!tileData.spillOoze || !myAgent.preventStatusEffects))
		{
			flag = false;
		}
		else if (tileData.solidObject)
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
		else if (tileData.owner != 0 && tileData.owner != 88 && myAgent.haunted)
		{
			flag = false;
		}
		else if (this.DifferentLockdownZones(tileData, myAgent.curTileData))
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
		else if (this.WallExist(tileData))
		{
			flag = false;
		}
		else if (this.IsOverlapping(myPos, "SafeToWalk"))
		{
			flag = false;
		}
		return flag;
	}

	public bool PossibleToWalk(Agent myAgent, Vector3 myPos)
	{
		TileData tileData = this.GetTileData(myPos);
		bool flag = true;
		if (tileData.prison > 0 && tileData.prison != myAgent.prisoner && !tileData.prisonOpened)
		{
			flag = false;
		}
		else if (tileData.prison > 0 && tileData.prison == myAgent.prisoner && tileData.chunkID != myAgent.startingChunk && !tileData.prisonOpened)
		{
			flag = false;
		}
		else if (this.DifferentLockdownZones(tileData, myAgent.curTileData))
		{
			flag = false;
		}
		else if (tileData.hole || tileData.tracks || tileData.conveyorBelt)
		{
			flag = false;
		}
		else if (this.WallExist(tileData) && !tileData.destroyedWall)
		{
			flag = false;
		}
		else if (this.IsOverlapping(myPos, "PossibleToWalk") && !tileData.notRealObject)
		{
			flag = false;
		}
		return flag;
	}

	public Vector2 GetFleeLocation(Agent fleeingAgent, Vector3 dangerPosition, bool fleeAnywhere)
	{
		fleeingAgent.SetFinalDestObject(null);
		float num = 0f;
		float num2 = 0f;
		if (fleeAnywhere)
		{
			num = (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f;
			num2 = (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f;
		}
		else
		{
			if (dangerPosition.x >= fleeingAgent.curPosition.x)
			{
				num = (float)((int)(global::UnityEngine.Random.Range(0.64f, dangerPosition.x) / 0.64f)) * 0.64f;
			}
			if (dangerPosition.x < fleeingAgent.curPosition.x)
			{
				num = (float)((int)(global::UnityEngine.Random.Range(fleeingAgent.curPosition.x, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f;
			}
			if (dangerPosition.y >= fleeingAgent.curPosition.y)
			{
				num2 = (float)((int)(global::UnityEngine.Random.Range(0.64f, dangerPosition.y) / 0.64f)) * 0.64f;
			}
			if (dangerPosition.y < fleeingAgent.curPosition.y)
			{
				num2 = (float)((int)(global::UnityEngine.Random.Range(fleeingAgent.curPosition.y, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f;
			}
		}
		return new Vector2(num, num2);
	}

	public Vector2 FindRandLocation(Agent searcher)
	{
		return this.FindRandLocation(searcher, false, false);
	}

	public Vector2 FindRandLocation(Agent searcher, bool includeOwned)
	{
		return this.FindRandLocation(searcher, includeOwned, false);
	}

	public Vector2 FindRandLocation(Agent searcher, bool includeOwned, bool canDoDifferentLockdownZones)
	{
		searcher.SetFinalDestObject(null);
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
			if (tileData.hole)
			{
				flag = true;
			}
			else if (tileData.water)
			{
				flag = true;
			}
			else if (tileData.spillOil)
			{
				flag = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag = true;
			}
			else if (tileData.dangerousToWalk && (!tileData.spillOoze || !searcher.preventStatusEffects))
			{
				flag = true;
			}
			else if (tileData.solidObject)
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
			else if (tileData.owner != 0 && tileData.owner != 88 && searcher.haunted)
			{
				flag = true;
			}
			else if (this.DifferentLockdownZones(tileData, searcher.curTileData) && !canDoDifferentLockdownZones)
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
			else if (this.WallExist(tileData))
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector, "Anything", 0.32f))
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector, "Danger2"))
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
			if (tileData.owner > 0)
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
			else if (tileData.solidObject)
			{
				flag = true;
			}
			else if (this.WallExist(tileData))
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector, "Anything"))
			{
				flag = true;
			}
			if (!flag && awayFromObjectsRadius > 0f && this.IsOverlapping(vector, "SafeToWalk", awayFromObjectsRadius))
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
			if (awayFromObjectsRadius > 0f && (this.IsOverlapping(vector, "ObjectReal", awayFromObjectsRadius) || this.IsOverlapping(vector, "ObjectRealSprite", awayFromObjectsRadius) || this.IsOverlapping(vector, "ItemImage", awayFromObjectsRadius) || this.IsOverlapping(vector, "Hole", awayFromObjectsRadius) || this.IsOverlapping(vector, "Water", awayFromObjectsRadius) || this.IsOverlapping(vector, "ConveyorBelt", awayFromObjectsRadius) || !this.IsOverlapping(vector, "Wall", awayFromObjectsRadius)))
			{
				flag = true;
			}
			if (tileData.owner > 0)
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
			else if (tileData.solidObject)
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector, "Anything"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData))
			{
				flag = true;
			}
			if (!flag && !this.IsOverlapping(vector, "Wall", awayFromObjectsRadius).name.Contains("Border"))
			{
				return vector;
			}
		}
		return Vector2.zero;
	}

	public Vector2 FindLocationNearLocation(Vector2 pos, Agent myAgent, float rangeNear, float rangeFar, bool accountForObstacles, bool notInside)
	{
		return this.FindLocationNearLocation(pos, myAgent, rangeNear, rangeFar, accountForObstacles, notInside, false, false);
	}

	public Vector2 FindLocationNearLocation(Vector2 pos, Agent myAgent, float rangeNear, float rangeFar, bool accountForObstacles, bool notInside, bool dontCareAboutDanger)
	{
		return this.FindLocationNearLocation(pos, myAgent, rangeNear, rangeFar, accountForObstacles, notInside, dontCareAboutDanger, false);
	}

	public Vector2 FindLocationNearLocation(Vector2 pos, Agent myAgent, float rangeNear, float rangeFar, bool accountForObstacles, bool notInside, bool dontCareAboutDanger, bool teleporting)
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
			if (tileData.hole)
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
			else if (tileData.dangerousToWalk && !dontCareAboutDanger && !tileData.spillOoze)
			{
				flag = true;
			}
			else if (tileData.solidObject)
			{
				flag = true;
			}
			else if (this.WallExist(tileData) && accountForObstacles)
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector, "Anything") && accountForObstacles)
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector, "Danger2") && accountForObstacles)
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
			else if (!accountForObstacles)
			{
				if (this.GetWallMaterial(vector.x, vector.y) == wallMaterialType.Border || this.IsOverlapping(vector, "Hole") || this.IsOverlapping(vector, "Water") || this.IsOverlapping(vector, "ConveyorBelt"))
				{
					flag = true;
				}
			}
			else if (teleporting && accountForObstacles && this.IsOverlapping(vector, "Anything", 0.32f))
			{
				flag = true;
			}
			if (notInside && (this.IsIndoors(vector) || tileData.owner == 55 || (tileData.floorMaterial == floorMaterialType.ClearFloor && tileData.owner != 0)))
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
		Vector2 vector = myObject.curPosition;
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
			return this.FindWanderLocation(searcher, false);
		}
		searcher.SetFinalDestObject(null);
		Relationship relationship = searcher.relationships.GetRelationship(fugitive);
		float lastSawAngle = relationship.lastSawAngle;
		Vector2 vector = relationship.lastSawPosition;
		float num = 5.4f;
		float num2 = 10f;
		int num3 = 0;
		for (int i = 0; i < 50; i++)
		{
			float num4 = global::UnityEngine.Random.Range(num, num2);
			searcher.agentHelperTr.position = searcher.curPosition;
			searcher.agentHelperTr.eulerAngles = new Vector3(0f, 0f, lastSawAngle - 90f);
			searcher.agentHelperTr.Translate(Vector2.up * num4, Space.Self);
			Vector2 vector2 = searcher.agentHelperTr.position;
			Vector2 vector3 = new Vector2(vector2.x, vector2.y);
			bool flag = false;
			TileData tileData = this.GetTileData(vector3);
			if (tileData.hole)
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
			else if (tileData.dangerousToWalk && (!tileData.spillOoze || !searcher.preventStatusEffects))
			{
				flag = true;
			}
			else if (tileData.solidObject)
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
			else if (tileData.owner != 0 && tileData.owner != 88 && searcher.haunted)
			{
				flag = true;
			}
			else if (this.DifferentLockdownZones(tileData, searcher.curTileData))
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
			else if (this.WallExist(tileData))
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector3, "Anything"))
			{
				flag = true;
			}
			else if (!searcher.movement.HasLOSPositionNormal(vector3))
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
					vector3 = vector;
				}
			}
			if (!flag)
			{
				return vector3;
			}
		}
		return searcher.tr.position;
	}

	public Vector2 FindWanderLocation(Agent searcher, bool wanderInOwnedProperty)
	{
		return this.FindWanderLocation(searcher, false, false, wanderInOwnedProperty, Vector2.zero);
	}

	public Vector2 FindWanderLocation(Agent searcher, bool wanderInOwnedProperty, Vector2 customPosition)
	{
		return this.FindWanderLocation(searcher, false, false, wanderInOwnedProperty, customPosition);
	}

	public Vector2 FindWanderLocation(Agent searcher, bool mustStayIndoors, bool mustBeOutdoors, bool wanderInOwnedProperty)
	{
		return this.FindWanderLocation(searcher, mustStayIndoors, mustBeOutdoors, wanderInOwnedProperty, Vector2.zero);
	}

	public Vector2 FindWanderLocation(Agent searcher, bool mustStayIndoors, bool wanderInOwnedProperty)
	{
		return this.FindWanderLocation(searcher, mustStayIndoors, false, wanderInOwnedProperty, Vector2.zero);
	}

	public Vector2 FindWanderLocation(Agent searcher, bool mustStayIndoors, bool wanderInOwnedProperty, Vector2 customPosition)
	{
		return this.FindWanderLocation(searcher, mustStayIndoors, false, wanderInOwnedProperty, customPosition);
	}

	public Vector2 FindWanderLocation(Agent searcher, bool mustStayIndoors, bool mustBeOutdoors, bool wanderInOwnedProperty, Vector2 customPosition)
	{
		searcher.SetFinalDestObject(null);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (searcher.brain.Goals[0].SubGoals.Count > 0 && searcher.brain.Goals[0].SubGoals[0].goalName == "Search")
		{
			flag = true;
		}
		if (searcher.mostRecentGoalCode == goalType.IceSkate)
		{
			flag2 = true;
		}
		else if (searcher.mostRecentGoalCode == goalType.Swim)
		{
			flag3 = true;
		}
		bool flag4 = false;
		if (this.gc.levelFeeling == "HarmAtIntervals" || mustStayIndoors)
		{
			flag4 = true;
		}
		Vector2 vector = searcher.startingPosition;
		if (customPosition != Vector2.zero)
		{
			vector = customPosition;
		}
		if (searcher.startingChunk == 0)
		{
			vector = searcher.tr.position;
		}
		for (int i = 0; i < 50; i++)
		{
			int num = 0;
			if (i > 10)
			{
				num = 1;
			}
			if (i > 20)
			{
				num = 2;
			}
			if (i > 30)
			{
				num = 3;
			}
			if (i > 40)
			{
				num = 4;
			}
			float num2 = Mathf.Clamp(vector.x - 5.4f + (float)num, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num3 = Mathf.Clamp(vector.x + 5.4f + (float)num, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num4 = Mathf.Clamp(vector.y - 5.4f + (float)num, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num5 = Mathf.Clamp(vector.y + 5.4f + (float)num, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			Vector2 vector2 = new Vector2((float)((int)(global::UnityEngine.Random.Range(num2, num3) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num4, num5) / 0.64f)) * 0.64f);
			bool flag5 = false;
			TileData tileData = this.GetTileData(vector2);
			if (tileData.hole)
			{
				flag5 = true;
			}
			else if (!flag3 && tileData.water)
			{
				flag5 = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag5 = true;
			}
			else if (tileData.dangerousToWalk && (!tileData.spillOoze || !searcher.preventStatusEffects))
			{
				flag5 = true;
			}
			else if (tileData.solidObject)
			{
				flag5 = true;
			}
			else if (flag2 && !tileData.ice)
			{
				flag5 = true;
			}
			else if (flag3 && (!tileData.water || tileData.waterEdge || tileData.waterRealID != searcher.swimWaterID))
			{
				flag5 = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID == 0)
			{
				flag5 = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID != 0 && tileData.chunkID != searcher.startingChunk)
			{
				flag5 = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner != searcher.ownerID && !wanderInOwnedProperty)
			{
				flag5 = true;
			}
			else if (tileData.chunkID != searcher.startingChunk && wanderInOwnedProperty)
			{
				flag5 = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner == searcher.ownerID && tileData.chunkID != searcher.startingChunk)
			{
				flag5 = true;
			}
			else if (tileData.owner != 0 && tileData.owner != 88 && searcher.haunted)
			{
				flag5 = true;
			}
			else if (this.DifferentLockdownZones(tileData, searcher.curTileData))
			{
				flag5 = true;
			}
			else if (tileData.prison > 0 && tileData.prison != searcher.prisoner)
			{
				flag5 = true;
			}
			else if (tileData.prison > 0 && tileData.prison == searcher.prisoner && tileData.chunkID != searcher.startingChunk)
			{
				flag5 = true;
			}
			else if (this.WallExist(tileData))
			{
				flag5 = true;
			}
			else if (this.IsOverlapping(vector2, "Anything") && !flag3)
			{
				flag5 = true;
			}
			else if (flag)
			{
				GameObject gameObject = this.IsOverlapping(vector2, "Danger");
				if (gameObject != null && gameObject.GetComponent<Danger>().dangerType == "Minor")
				{
					flag5 = true;
				}
			}
			if (!flag5 && !flag2 && !flag3 && !searcher.retreatedIndoors && searcher.movement.HasLOSPosition360(vector2))
			{
				flag5 = true;
			}
			if (flag4 && !this.IsIndoors(vector2))
			{
				flag5 = true;
			}
			if (mustBeOutdoors && this.IsIndoors(vector2))
			{
				flag5 = true;
			}
			if (!flag5)
			{
				return vector2;
			}
		}
		return searcher.tr.position;
	}

	public Vector2 FindWanderLocationCop(Agent searcher, bool canBeInView)
	{
		searcher.SetFinalDestObject(null);
		for (int i = 0; i < 50; i++)
		{
			float num = Mathf.Clamp(searcher.startingPosition.x - 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num2 = Mathf.Clamp(searcher.startingPosition.x + 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num3 = Mathf.Clamp(searcher.startingPosition.y - 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num4 = Mathf.Clamp(searcher.startingPosition.y + 5.4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num, num2) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num3, num4) / 0.64f)) * 0.64f);
			bool flag = false;
			TileData tileData = this.GetTileData(vector);
			if (tileData.spillOoze && !searcher.preventStatusEffects)
			{
				searcher.RetreatIndoors();
				if (searcher.retreatedIndoors)
				{
					return searcher.curPosition;
				}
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
			else if (tileData.dangerousToWalk && (!tileData.spillOoze || !searcher.preventStatusEffects))
			{
				flag = true;
			}
			else if (tileData.solidObject)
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
			else if (this.DifferentLockdownZones(tileData, searcher.curTileData))
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector, "Anything"))
			{
				flag = true;
			}
			else if (this.WallExist(tileData))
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
			else if (canBeInView && Vector2.Distance(searcher.curPosition, vector) < 4f)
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
		return searcher.curPosition;
	}

	public Vector2 FindFleeDangerLocation(Agent searcher, Danger dangerSource, bool runFar)
	{
		searcher.SetFinalDestObject(null);
		Vector2 vector = Vector2.zero;
		if (runFar)
		{
			vector = searcher.curPosition;
		}
		bool flag = false;
		Vector2 vector2 = Vector2.zero;
		float num = 0f;
		if (dangerSource != null)
		{
			flag = true;
			vector2 = dangerSource.tr.position;
			num = dangerSource.dangerRadius / 2f;
			if (dangerSource.dangerType != "ReallyMinor")
			{
				num = 10f;
			}
			if (dangerSource.dangerSizeCode == dangerSizeType.Spooked)
			{
				num = 30f;
			}
		}
		for (int i = 0; i < 50; i++)
		{
			Vector2 vector3 = Vector2.zero;
			if (flag)
			{
				if (!runFar)
				{
					if (i < 20)
					{
						vector3 = this.GetFleeLocation(searcher, vector2, false);
					}
					else
					{
						vector3 = this.GetFleeLocation(searcher, vector2, true);
					}
				}
				else
				{
					vector3 = new Vector2((float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f);
				}
			}
			else
			{
				vector3 = new Vector2((float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f);
			}
			bool flag2 = false;
			TileData tileData = this.GetTileData(vector3);
			if (tileData.hole)
			{
				flag2 = true;
			}
			else if (tileData.water)
			{
				flag2 = true;
			}
			else if (tileData.conveyorBelt)
			{
				flag2 = true;
			}
			else if (tileData.dangerousToWalk && (!tileData.spillOoze || !searcher.preventStatusEffects))
			{
				flag2 = true;
			}
			else if (tileData.solidObject)
			{
				flag2 = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID == 0)
			{
				flag2 = true;
			}
			else if (tileData.owner == 88 && searcher.ownerID != 0 && tileData.chunkID != searcher.startingChunk)
			{
				flag2 = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner != searcher.ownerID)
			{
				flag2 = true;
			}
			else if (tileData.owner > 0 && tileData.owner != 88 && tileData.owner == searcher.ownerID && tileData.chunkID != searcher.startingChunk)
			{
				flag2 = true;
			}
			else if (tileData.owner != 0 && tileData.owner != 88 && searcher.haunted)
			{
				flag2 = true;
			}
			else if (this.DifferentLockdownZones(tileData, searcher.curTileData))
			{
				flag2 = true;
			}
			else if (tileData.prison > 0 && tileData.prison != searcher.prisoner)
			{
				flag2 = true;
			}
			else if (tileData.prison > 0 && tileData.prison == searcher.prisoner && tileData.chunkID != searcher.startingChunk)
			{
				flag2 = true;
			}
			else if (this.WallExist(tileData))
			{
				flag2 = true;
			}
			else if (this.IsOverlapping(vector3, "Anything"))
			{
				flag2 = true;
			}
			else if (runFar && Vector2.Distance(searcher.curPosition, vector3) < 30f)
			{
				flag2 = true;
			}
			if (!flag2)
			{
				bool flag3 = true;
				if (flag && !dangerSource.usingBox)
				{
					float num2 = Vector2.Distance(vector3, vector2);
					flag3 = num2 > num;
				}
				if (flag3)
				{
					if (Vector2.Distance(searcher.curPosition, vector3) < Vector2.Distance(searcher.curPosition, vector))
					{
						if (!runFar)
						{
							vector = vector3;
						}
					}
					else if (runFar)
					{
						vector = vector3;
					}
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
		searcher.SetFinalDestObject(null);
		for (int i = 0; i < 50; i++)
		{
			Vector2 vector = Vector2.zero;
			if (i < 20)
			{
				vector = this.GetFleeLocation(searcher, pursuer.curPosition, false);
			}
			else
			{
				vector = this.GetFleeLocation(searcher, pursuer.curPosition, true);
			}
			bool flag = false;
			TileData tileData = this.GetTileData(vector);
			if (tileData.hole)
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
			else if (tileData.dangerousToWalk && (!tileData.spillOoze || !searcher.preventStatusEffects))
			{
				flag = true;
			}
			else if (tileData.solidObject)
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
			else if (tileData.owner != 0 && tileData.owner != 88 && searcher.haunted)
			{
				flag = true;
			}
			else if (this.DifferentLockdownZones(tileData, searcher.curTileData))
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
			else if (this.WallExist(tileData))
			{
				flag = true;
			}
			else if (this.IsOverlapping(vector, "Anything"))
			{
				flag = true;
			}
			else
			{
				float num = Vector2.Distance(pursuer.curPosition, vector);
				if (num < 6f)
				{
					flag = true;
				}
				else if (num < Vector2.Distance(pursuer.curPosition, searcher.curPosition))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return vector;
			}
		}
		return this.FindRandLocation(searcher);
	}

	public Vector2 FindSafeIndoorChunk(Agent searcher, int thisTry)
	{
		for (int i = 0; i < 100; i++)
		{
			float num;
			float num2;
			float num3;
			float num4;
			if (thisTry == 0 && searcher.hasStartingChunkReal)
			{
				num = Mathf.Clamp(searcher.startingChunkReal.transform.position.x - 4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
				num2 = Mathf.Clamp(searcher.startingChunkReal.transform.position.x + 4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
				num3 = Mathf.Clamp(searcher.startingChunkReal.transform.position.y - 4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
				num4 = Mathf.Clamp(searcher.startingChunkReal.transform.position.y + 4f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			}
			else if (thisTry == 1)
			{
				num = Mathf.Clamp(searcher.startingPosition.x - 20f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
				num2 = Mathf.Clamp(searcher.startingPosition.x + 20f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
				num3 = Mathf.Clamp(searcher.startingPosition.y - 20f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
				num4 = Mathf.Clamp(searcher.startingPosition.y + 20f, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			}
			else
			{
				num = 1.28f;
				num2 = this.gc.loadLevel.levelSizePixels - 1.28f;
				num3 = 1.28f;
				num4 = this.gc.loadLevel.levelSizePixels - 1.28f;
			}
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num, num2) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num3, num4) / 0.64f)) * 0.64f);
			bool flag = false;
			TileData tileData = this.GetTileData(vector);
			Agent agent = null;
			if (this.IsIndoors(vector, false) && !this.DifferentLockdownZones(tileData, searcher.curTileData))
			{
				int num5 = 0;
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					Agent agent2 = this.gc.agentList[j];
					if (agent2.startingChunk == tileData.chunkID && agent2.ownerID != 0 && !agent2.dead)
					{
						if (agent2.oma.modProtectsProperty == 0 || thisTry >= 3)
						{
							flag = true;
							agent = agent2;
							break;
						}
						relStatus relCode = agent2.relationships.GetRelCode(searcher);
						if (relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Friendly)
						{
							flag = true;
							agent = agent2;
							break;
						}
						num5++;
					}
				}
				if (num5 == 0)
				{
					for (int k = 0; k < this.gc.loadLevel.levelChunks.Count; k++)
					{
						Chunk chunk = this.gc.loadLevel.levelChunks[k];
						if (chunk.chunkID == tileData.chunkID)
						{
							return chunk.transform.position;
						}
					}
				}
			}
			if (flag)
			{
				return agent.startingPosition;
			}
		}
		return Vector2.zero;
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

	public void DetermineSwimInfo()
	{
		for (int i = 1; i < 159; i++)
		{
			for (int j = 1; j < 159; j++)
			{
				if (this.tileArray[i, j].water && (!this.tileArray[i + 1, j].water || !this.tileArray[i - 1, j].water || !this.tileArray[i, j + 1].water || !this.tileArray[i, j - 1].water))
				{
					this.tileArray[i, j].waterEdge = true;
				}
			}
		}
		for (int k = 0; k < this.gc.agentList.Count; k++)
		{
			Agent agent = this.gc.agentList[k];
			if (agent.defaultGoalCode == goalType.Swim)
			{
				Water waterReal = this.gc.tileInfo.GetTileData(agent.tr.position).waterReal;
				if (waterReal != null)
				{
					agent.swimWater = waterReal;
					agent.swimWaterID = waterReal.UID;
				}
				else
				{
					Water water = null;
					float num = 9999f;
					for (int l = 0; l < this.gc.watersList.Count; l++)
					{
						Water water2 = this.gc.watersList[l];
						float num2 = Vector2.Distance(agent.tr.position, water2.tr.position);
						if (num2 < num)
						{
							water = water2;
							num = num2;
						}
					}
					if (water != null)
					{
						agent.swimWater = water;
						agent.swimWaterID = water.UID;
					}
					else
					{
						Debug.LogError(agent + " - NO WATER");
					}
				}
			}
		}
	}

	public bool WaterNearby(Vector3 myPos)
	{
		return this.gc.levelTheme >= 2 && (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y + 0.64f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y + 0.64f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y - 0.64f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y - 0.64f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).water);
	}

	public bool WaterNearby2(Vector3 myPos)
	{
		return this.gc.levelTheme >= 2 && (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 1.28f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 1.28f, myPos.y + 1.28f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 1.28f, myPos.y + 1.28f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 1.28f, myPos.y)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 1.28f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 1.28f, myPos.y - 1.28f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 1.28f, myPos.y - 1.28f)).water || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 1.28f, myPos.y)).water);
	}

	public bool IceNearby(Vector3 myPos)
	{
		return this.gc.levelTheme >= 2 && (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).ice || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y + 0.64f)).ice || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y + 0.64f)).ice || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).ice || this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).ice || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y - 0.64f)).ice || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y - 0.64f)).ice || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).ice);
	}

	public bool BridgeNearby(Vector3 myPos)
	{
		return this.gc.levelTheme == 3 && (this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).bridge || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y + 0.64f)).bridge || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y + 0.64f)).bridge || this.gc.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).bridge || this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).bridge || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y - 0.64f)).bridge || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y - 0.64f)).bridge || this.gc.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).bridge);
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
		if (tileData.wallMaterial != wallMaterialType.None && !tileData.destroyedWall)
		{
			return;
		}
		for (int i = -2; i < 3; i++)
		{
			for (int j = -2; j < 3; j++)
			{
				if (this.tileArray[tileData.posX + i, tileData.posY + j].wallMaterial != wallMaterialType.None || (this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != floorMaterialType.Water && this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != floorMaterialType.Ice && this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != floorMaterialType.None))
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
		if (tileData.hole || tileData.conveyorBelt || tileData.tracks || tileData.lockdownWall || (tileData.wallMaterial != wallMaterialType.None && !tileData.destroyedWall))
		{
			return false;
		}
		for (int i = -2; i < 3; i++)
		{
			for (int j = -2; j < 3; j++)
			{
				if (this.tileArray[tileData.posX + i, tileData.posY + j].wallMaterial != wallMaterialType.None || (this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != floorMaterialType.Water && this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != floorMaterialType.Ice && this.tileArray[tileData.posX + i, tileData.posY + j].floorMaterial != floorMaterialType.None))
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
		global::UnityEngine.Random.InitState((int)(pos.x * 10f) + (int)(pos.y * 10f) + expandLevel);
		int num = global::UnityEngine.Random.Range(1, 3);
		if (expandLevel > num)
		{
			return;
		}
		TileData tileData = this.GetTileData(pos);
		GameObject gameObject = this.IsOverlappingObject(pos, "ObjectReal", "Bush");
		if ((gameObject != null || tileData.bush) && expandLevel != 0)
		{
			return;
		}
		if (tileData.wallMaterial != wallMaterialType.None && !tileData.destroyedWall)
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
		if (tileData.hole || tileData.water || tileData.ice || tileData.conveyorBelt || (tileData.wallMaterial != wallMaterialType.None && !tileData.destroyedWall))
		{
			return false;
		}
		if (this.GetTileData(new Vector2(pos.x, pos.y + 1f)).lake || this.GetTileData(new Vector2(pos.x + 1f, pos.y + 1f)).lake || this.GetTileData(new Vector2(pos.x + 1f, pos.y)).lake || this.GetTileData(new Vector2(pos.x + 1f, pos.y - 1f)).lake || this.GetTileData(new Vector2(pos.x, pos.y - 1f)).lake || this.GetTileData(new Vector2(pos.x - 1f, pos.y - 1f)).lake || this.GetTileData(new Vector2(pos.x - 1f, pos.y)).lake || this.GetTileData(new Vector2(pos.x - 1f, pos.y + 1f)).lake || this.IsIndoors(pos))
		{
			return false;
		}
		GameObject gameObject = this.IsOverlapping(pos, "ObjectRealSprite");
		if (gameObject != null || tileData.bush)
		{
			return false;
		}
		ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(pos, null, "Bush");
		tileData.bush = true;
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
		TileData tileData = this.GetTileData(zero);
		if (liquidType == "Water" && !tileData.spillOil && !tileData.spillOoze)
		{
			this.ExpandLiquid(zero, liquidType, expandLevel + 1);
		}
		else if (liquidType == "Oil" && !tileData.spillOoze)
		{
			this.ExpandLiquid(zero, liquidType, expandLevel + 1);
		}
		else
		{
			this.SpillLiquid(zero, liquidType, true);
		}
	}

	public void SpillLiquidLarge(Vector2 pos, string liquidType, bool sendToClients, int expandLevel, bool canSpillIndoors)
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
		if ((tileData.wallMaterial != wallMaterialType.None && !tileData.destroyedWall) || (this.IsIndoors(pos) && !canSpillIndoors))
		{
			return;
		}
		this.SpillLiquid(new Vector2(pos.x, pos.y), liquidType, sendToClients);
		this.SpillLiquidLarge(new Vector2(pos.x + 0.64f, pos.y), liquidType, sendToClients, expandLevel + 1, canSpillIndoors);
		this.SpillLiquidLarge(new Vector2(pos.x, pos.y + 0.64f), liquidType, sendToClients, expandLevel + 1, canSpillIndoors);
		this.SpillLiquidLarge(new Vector2(pos.x - 0.64f, pos.y), liquidType, sendToClients, expandLevel + 1, canSpillIndoors);
		this.SpillLiquidLarge(new Vector2(pos.x, pos.y - 0.64f), liquidType, sendToClients, expandLevel + 1, canSpillIndoors);
		this.SpillLiquidLarge(new Vector2(pos.x + 0.64f, pos.y + 0.64f), liquidType, sendToClients, expandLevel + 1, canSpillIndoors);
		this.SpillLiquidLarge(new Vector2(pos.x - 0.64f, pos.y + 0.64f), liquidType, sendToClients, expandLevel + 1, canSpillIndoors);
		this.SpillLiquidLarge(new Vector2(pos.x - 0.64f, pos.y - 0.64f), liquidType, sendToClients, expandLevel + 1, canSpillIndoors);
		this.SpillLiquidLarge(new Vector2(pos.x + 0.64f, pos.y - 0.64f), liquidType, sendToClients, expandLevel + 1, canSpillIndoors);
	}

	public bool SpillLiquid(Vector2 pos, string liquidType, bool sendToClients)
	{
		TileData tileData = this.GetTileData(pos);
		if (tileData.hole || tileData.water || tileData.conveyorBelt || (tileData.wallMaterial != wallMaterialType.None && !tileData.destroyedWall))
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
			if (tileData.spillWater || tileData.spillOil || tileData.spillOoze)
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
			if (tileData.spillOil || tileData.spillOoze)
			{
				return false;
			}
			if (tileData.spillWater)
			{
				tileData.spillWater = false;
				this.waterTiles.Remove(new Vector2((float)tileData.posX, (float)tileData.posY));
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
		else if (liquidType == "Ooze" && tileData.spillOoze)
		{
			int num = 1304;
			if (tileData2.spillOoze)
			{
				num++;
			}
			if (tileData5.spillOoze)
			{
				num += 2;
			}
			if (tileData3.spillOoze)
			{
				num += 4;
			}
			if (tileData4.spillOoze)
			{
				num += 8;
			}
			this.tilemapLiquid.SetTile(tileData.posX, tileData.posY, 0, num);
		}
		else if ((liquidType == "Water" && tileData.spillWater) || (liquidType == "Oil" && tileData.spillWater) || (liquidType == "Ooze" && tileData.spillWater))
		{
			int num2 = 576;
			if (tileData2.spillWater)
			{
				num2++;
			}
			if (tileData5.spillWater)
			{
				num2 += 2;
			}
			if (tileData3.spillWater)
			{
				num2 += 4;
			}
			if (tileData4.spillWater)
			{
				num2 += 8;
			}
			this.tilemapLiquid.SetTile(tileData.posX, tileData.posY, 0, num2);
		}
		if ((liquidType == "Oil" && tileData.spillOil) || (liquidType == "Water" && tileData.spillOil) || (liquidType == "Ooze" && tileData.spillOil))
		{
			int num3 = 592;
			if (tileData2.spillOil)
			{
				num3++;
			}
			if (tileData5.spillOil)
			{
				num3 += 2;
			}
			if (tileData3.spillOil)
			{
				num3 += 4;
			}
			if (tileData4.spillOil)
			{
				num3 += 8;
			}
			this.tilemapLiquid.SetTile(tileData.posX, tileData.posY, 0, num3);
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

	public void ExpandOoze()
	{
		List<Vector2> list = new List<Vector2>();
		List<Vector2> list2 = new List<Vector2>();
		List<Vector2> list3 = new List<Vector2>();
		if (this.oozeEdges.Count == 0)
		{
			return;
		}
		Vector2 oozeEdgePosition = this.oozeEdges[global::UnityEngine.Random.Range(0, this.oozeEdges.Count)].oozeEdgePosition;
		list.Add(oozeEdgePosition);
		for (int i = 0; i < this.oozeEdges.Count; i++)
		{
			this.oozeEdges[i].oozeEdgeTime++;
			if (this.oozeEdges[i].oozeEdgeTime >= this.oozeEdges[i].oozeEdgeTimeLimit)
			{
				list.Add(this.oozeEdges[i].oozeEdgePosition);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			Vector2 vector = list[j];
			Vector2 vector2 = new Vector2(vector.x + 0.64f, vector.y);
			if (this.SpillOoze(vector2))
			{
				list2.Add(vector2);
			}
			vector2 = new Vector2(vector.x - 0.64f, vector.y);
			if (this.SpillOoze(vector2))
			{
				list2.Add(vector2);
			}
			vector2 = new Vector2(vector.x, vector.y + 0.64f);
			if (this.SpillOoze(vector2))
			{
				list2.Add(vector2);
			}
			vector2 = new Vector2(vector.x, vector.y - 0.64f);
			if (this.SpillOoze(vector2))
			{
				list2.Add(vector2);
			}
			list3.Add(vector);
		}
		for (int k = 0; k < list2.Count; k++)
		{
			OozeEdge oozeEdge = new OozeEdge();
			oozeEdge.oozeEdgePosition = list2[k];
			oozeEdge.oozeEdgeTime = 0;
			oozeEdge.oozeEdgeTimeLimit = global::UnityEngine.Random.Range(8, 15);
			this.oozeEdges.Add(oozeEdge);
		}
		for (int l = 0; l < list3.Count; l++)
		{
			for (int m = 0; m < this.oozeEdges.Count; m++)
			{
				if (list3[l] == this.oozeEdges[m].oozeEdgePosition)
				{
					this.oozeEdges.Remove(this.oozeEdges[m]);
					break;
				}
			}
		}
		for (int n = 0; n < this.gc.agentList.Count; n++)
		{
			Agent agent = this.gc.agentList[n];
			if (agent.mostRecentGoalCode == goalType.WanderFar && !agent.dead && this.GetTileData(agent.wanderFarDest).spillOoze)
			{
				this.DoWandererRepathSpecific(agent);
			}
		}
		this.tilemapLiquid.Build();
	}

	public bool SpillOoze(Vector2 pos)
	{
		TileData tileData = this.GetTileData(pos);
		if (tileData.hole || tileData.water || tileData.conveyorBelt || (tileData.wallMaterial != wallMaterialType.None && !tileData.destroyedWall && !tileData.lockdownWall && tileData.wallMaterial != wallMaterialType.Bars && tileData.wallMaterial != wallMaterialType.BarbedWire))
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
		if (tileData.spillOoze)
		{
			return false;
		}
		if ((tileData.floorMaterial != floorMaterialType.None && tileData.floorMaterial != floorMaterialType.ClearFloor && tileData.floorMaterial != floorMaterialType.CityParkFloor && tileData.floorMaterial != floorMaterialType.DirtFloor) || (tileData.floorMaterial3 != floorMaterialType.None && tileData.floorMaterial3 != floorMaterialType.ClearFloor && tileData.floorMaterial3 != floorMaterialType.CityParkFloor && tileData.floorMaterial3 != floorMaterialType.DirtFloor) || (tileData.floorMaterial4 != floorMaterialType.None && tileData.floorMaterial != floorMaterialType.ClearFloor && tileData.floorMaterial4 != floorMaterialType.CityParkFloor && tileData.floorMaterial4 != floorMaterialType.DirtFloor))
		{
			return false;
		}
		if (tileData.spillWater)
		{
			tileData.spillWater = false;
			this.waterTiles.Remove(new Vector2((float)tileData.posX, (float)tileData.posY));
		}
		if (tileData.spillOil)
		{
			tileData.spillOil = false;
			this.oilTiles.Remove(new Vector2((float)tileData.posX, (float)tileData.posY));
		}
		tileData.spillOoze = true;
		tileData.dangerousToWalk = true;
		this.oozeTiles.Add(new Vector2((float)tileData.posX, (float)tileData.posY));
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallRpcSpillOoze(pos);
		}
		this.UpdateLiquid(pos, "Ooze");
		this.UpdateLiquid(new Vector3(pos.x, pos.y + 0.64f, 0f), "Ooze");
		this.UpdateLiquid(new Vector3(pos.x, pos.y - 0.64f, 0f), "Ooze");
		this.UpdateLiquid(new Vector3(pos.x + 0.64f, pos.y, 0f), "Ooze");
		this.UpdateLiquid(new Vector3(pos.x - 0.64f, pos.y, 0f), "Ooze");
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (!agent.brain.active && agent.curTileData.posX == tileData.posX && agent.curTileData.posY == tileData.posY)
				{
					agent.brainUpdate.activeNextUpdate = true;
				}
			}
		}
		if (!this.gc.serverPlayer)
		{
			this.tilemapLiquid.Build();
		}
		this.minimapOozeUpdates.Add(new Vector2((float)tileData.posX, (float)tileData.posY));
		this.oozeMinimapCount++;
		if (this.oozeMinimapCount >= 20)
		{
			for (int j = 0; j < this.minimapOozeUpdates.Count; j++)
			{
				this.gc.minimap.UpdateMiniMapTileOozeLight((int)this.minimapOozeUpdates[j].x, (int)this.minimapOozeUpdates[j].y);
			}
			this.gc.minimap.ApplyMinimapTexture();
			this.minimapOozeUpdates.Clear();
			this.oozeMinimapCount = 0;
		}
		return true;
	}

	public void DoWandererRepath()
	{
		base.StartCoroutine(this.DoWandererRepath2());
	}

	private IEnumerator DoWandererRepath2()
	{
		this.gc.wanderersNeedRepath = true;
		yield return new WaitForSeconds(0.4f);
		this.gc.wanderersNeedRepath = false;
		yield break;
	}

	public void DoWandererRepathSpecific(Agent myAgent)
	{
		myAgent.wanderRepath = true;
	}

	private IEnumerator DoWandererRepathSpecific2(Agent myAgent)
	{
		myAgent.wanderRepath = true;
		yield return new WaitForSeconds(0.4f);
		myAgent.wanderRepath = false;
		yield break;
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
		int num4 = 0;
		bool flag = true;
		List<int> list2 = new List<int>();
		if (this.gc.customLevel)
		{
			num3 = 0;
			flag = false;
			if (this.gc.loadLevel.customLevel.levelFeatures.Contains("Tracks"))
			{
				num3 = 2;
				flag = true;
			}
			for (int j = 0; j < this.gc.loadLevel.customLevel.levelFeatures.Count; j++)
			{
				if (this.gc.loadLevel.customLevel.levelFeatures[j].Contains("Tracks") && this.gc.loadLevel.customLevel.levelFeatures[j] != "Tracks")
				{
					string text = this.gc.loadLevel.customLevel.levelFeatures[j];
					switch (text)
					{
					case "Tracks1":
						list2.Add(16);
						break;
					case "Tracks2":
						list2.Add(32);
						break;
					case "Tracks3":
						list2.Add(48);
						break;
					case "Tracks4":
						list2.Add(64);
						break;
					case "Tracks5":
						list2.Add(80);
						break;
					case "Tracks6":
						list2.Add(96);
						break;
					case "Tracks7":
						list2.Add(112);
						break;
					case "Tracks8":
						list2.Add(128);
						break;
					case "Tracks9":
						list2.Add(144);
						break;
					}
					num3++;
					if (num3 > 9)
					{
						num3 = 9;
					}
					num4++;
				}
			}
		}
		for (int k = 0; k < num3; k++)
		{
			int num6 = 0;
			bool flag2 = true;
			foreach (int num7 in list)
			{
				if (k > num4 - 1 && flag)
				{
					flag2 = true;
					int num8 = 0;
					for (int l = 0; l < 160; l++)
					{
						TileData tileData = this.tileArray[l, num7];
						if (tileData.wallMaterial != wallMaterialType.None && tileData.wallMaterial != wallMaterialType.Border)
						{
							flag2 = false;
							break;
						}
						if (tileData.wallMaterial == wallMaterialType.Border)
						{
							num8++;
						}
					}
					if (num8 >= 158)
					{
						flag2 = false;
					}
					if (flag2)
					{
						num6 = num7;
						break;
					}
				}
				else if (list2.Contains(num7))
				{
					flag2 = true;
					num6 = num7;
					break;
				}
			}
			if (flag2)
			{
				list.Remove(num6);
				list.Remove(num6 + 1);
				list.Remove(num6 - 1);
				if (this.gc.serverPlayer)
				{
					base.StartCoroutine(this.SpawnMineCart(num6));
				}
				base.StartCoroutine(this.SetTracksLate(num6));
				for (int m = 0; m < 160; m++)
				{
					int num9 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
					this.tilemapWalls.ClearTile(m, num6, 0);
					this.tileArray[m, num6].wallMaterialOffset = 0;
					this.tileArray[m, num6].wallMaterialOffsetTop = 0;
					this.tileArray[m, num6].wallMaterial = wallMaterialType.None;
					this.tileArray[m, num6].dangerousToWalk = true;
					this.tileArray[m, num6 + 1].dangerousToWalk = true;
					this.tileArray[m, num6 - 1].dangerousToWalk = true;
					this.tileArray[m, num6].tracks = true;
					this.tilemapOutsideE.SetTile(m, num6, 0, 669);
					this.tilemapOutsideW.SetTile(m, num6, 0, 669);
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

	public void PlaceLockdownWalls()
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
		List<int> list2 = new List<int>();
		list2.Add(79);
		list2.Add(80);
		list2.Add(63);
		list2.Add(64);
		list2.Add(95);
		list2.Add(96);
		list2.Add(47);
		list2.Add(48);
		list2.Add(111);
		list2.Add(112);
		list2.Add(31);
		list2.Add(32);
		list2.Add(127);
		list2.Add(128);
		list2.Add(15);
		list2.Add(16);
		list2.Add(143);
		list2.Add(144);
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		list3.Add(0);
		list3.Add(159);
		list4.Add(0);
		list4.Add(159);
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			int num2 = global::UnityEngine.Random.Range(i, list.Count);
			list[i] = list[num2];
			list[num2] = num;
		}
		for (int j = 0; j < list2.Count; j++)
		{
			int num3 = list2[j];
			int num4 = global::UnityEngine.Random.Range(j, list2.Count);
			list2[j] = list2[num4];
			list2[num4] = num3;
		}
		int num5 = 4;
		int num6 = 0;
		for (int k = 0; k < num5; k++)
		{
			int num7 = 0;
			bool flag = true;
			foreach (int num8 in list)
			{
				flag = true;
				int num9 = 0;
				for (int l = 0; l < 160; l++)
				{
					TileData tileData = this.tileArray[l, num8];
					if (tileData.wallMaterial != wallMaterialType.None && tileData.wallMaterial != wallMaterialType.Border && tileData.wallMaterial != wallMaterialType.LockdownWall)
					{
						flag = false;
						break;
					}
					if (tileData.wallMaterial == wallMaterialType.Border)
					{
						num9++;
					}
					if (tileData.floorMaterial != floorMaterialType.None && l > 0 && l < 159)
					{
						flag = false;
						break;
					}
				}
				if (num9 >= 158)
				{
					flag = false;
				}
				if (flag)
				{
					num7 = num8;
					break;
				}
			}
			if (num7 == 0 || num7 == 159)
			{
				flag = false;
			}
			if (flag)
			{
				num6++;
				list.Remove(num7);
				list.Remove(num7 + 1);
				list.Remove(num7 - 1);
				list.Remove(num7 + 15);
				list.Remove(num7 + 16);
				list.Remove(num7 + 17);
				list.Remove(num7 - 15);
				list.Remove(num7 - 16);
				list.Remove(num7 - 17);
				int num10 = 0;
				for (int m = 16; m < 144; m++)
				{
					TileData tileData2 = this.tileArray[m, num7];
					TileData tileData3 = this.tileArray[m, num7 + 1];
					TileData tileData4 = this.tileArray[m, num7 - 1];
					if (tileData2.wallMaterial != wallMaterialType.Border && tileData3.wallMaterial != wallMaterialType.Border && tileData4.wallMaterial != wallMaterialType.Border && (tileData2.wallMaterial == wallMaterialType.None || tileData2.wallMaterial == wallMaterialType.Bars || tileData2.wallMaterial == wallMaterialType.BarbedWire) && (tileData3.wallMaterial == wallMaterialType.None || tileData3.wallMaterial == wallMaterialType.Bars || tileData3.wallMaterial == wallMaterialType.BarbedWire) && (tileData4.wallMaterial == wallMaterialType.None || tileData4.wallMaterial == wallMaterialType.Bars || tileData4.wallMaterial == wallMaterialType.BarbedWire) && tileData2.floorMaterial == floorMaterialType.None && tileData2.floorMaterial3 == floorMaterialType.None && tileData2.floorMaterial4 == floorMaterialType.None && !tileData2.tracks)
					{
						this.tileArray[m, num7].dangerousToWalk = true;
						this.tileArray[m, num7 + 1].dangerousToWalk = true;
						this.tileArray[m, num7 - 1].dangerousToWalk = true;
						int num11 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
						this.tilemapWalls.ClearTile(m, num7, 0);
						this.tileArray[m, num7].wallMaterialOffset = 0;
						this.tileArray[m, num7].wallMaterialOffsetTop = 0;
						this.tileArray[m, num7].wallMaterial = wallMaterialType.LockdownWall;
						this.tileArray[m, num7].lockdownWall = true;
						ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(new Vector3((float)m * 0.64f, (float)num7 * 0.64f), null, "LockdownWall");
						objectReal.direction = "N";
						num10++;
					}
				}
				if (num10 == 0)
				{
					k--;
				}
				else
				{
					base.StartCoroutine(this.SetLockdownWallsLate(num7, true));
					list3.Add(num7);
				}
			}
		}
		num5 = 4;
		for (int n = 0; n < num5; n++)
		{
			int num12 = 0;
			bool flag2 = true;
			foreach (int num13 in list2)
			{
				flag2 = true;
				int num14 = 0;
				for (int num15 = 0; num15 < 160; num15++)
				{
					TileData tileData5 = this.tileArray[num13, num15];
					if (tileData5.wallMaterial != wallMaterialType.None && tileData5.wallMaterial != wallMaterialType.Border && tileData5.wallMaterial != wallMaterialType.LockdownWall)
					{
						flag2 = false;
						break;
					}
					if (tileData5.wallMaterial == wallMaterialType.Border)
					{
						num14++;
					}
					if (tileData5.floorMaterial != floorMaterialType.None && num15 > 0 && num15 < 159)
					{
						flag2 = false;
						break;
					}
				}
				if (num14 >= 158)
				{
					flag2 = false;
				}
				if (flag2)
				{
					num12 = num13;
					break;
				}
			}
			if (num12 == 0 || num12 == 159)
			{
				flag2 = false;
			}
			if (flag2)
			{
				list2.Remove(num12);
				list2.Remove(num12 + 1);
				list2.Remove(num12 - 1);
				list2.Remove(num12 + 15);
				list2.Remove(num12 + 16);
				list2.Remove(num12 + 17);
				list2.Remove(num12 - 15);
				list2.Remove(num12 - 16);
				list2.Remove(num12 - 17);
				int num16 = 0;
				for (int num17 = 16; num17 < 144; num17++)
				{
					TileData tileData6 = this.tileArray[num12, num17];
					TileData tileData7 = this.tileArray[num12 + 1, num17];
					TileData tileData8 = this.tileArray[num12 - 1, num17];
					if (tileData6.wallMaterial != wallMaterialType.Border && tileData7.wallMaterial != wallMaterialType.Border && tileData8.wallMaterial != wallMaterialType.Border && (tileData6.wallMaterial == wallMaterialType.None || tileData6.wallMaterial == wallMaterialType.Bars || tileData6.wallMaterial == wallMaterialType.BarbedWire) && (tileData7.wallMaterial == wallMaterialType.None || tileData7.wallMaterial == wallMaterialType.Bars || tileData7.wallMaterial == wallMaterialType.BarbedWire) && (tileData8.wallMaterial == wallMaterialType.None || tileData8.wallMaterial == wallMaterialType.Bars || tileData8.wallMaterial == wallMaterialType.BarbedWire) && tileData6.floorMaterial == floorMaterialType.None && tileData6.floorMaterial3 == floorMaterialType.None && tileData6.floorMaterial4 == floorMaterialType.None && !tileData6.tracks)
					{
						this.tileArray[num12, num17].dangerousToWalk = true;
						this.tileArray[num12 + 1, num17].dangerousToWalk = true;
						this.tileArray[num12 - 1, num17].dangerousToWalk = true;
						int num18 = int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
						this.tilemapWalls.ClearTile(num12, num17, 0);
						this.tileArray[num12, num17].wallMaterialOffset = 0;
						this.tileArray[num12, num17].wallMaterialOffsetTop = 0;
						this.tileArray[num12, num17].wallMaterial = wallMaterialType.LockdownWall;
						this.tileArray[num12, num17].lockdownWall = true;
						ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(new Vector3((float)num12 * 0.64f, (float)num17 * 0.64f), null, "LockdownWall");
						objectReal2.direction = "E";
						num16++;
					}
				}
				if (num16 == 0)
				{
					n--;
				}
				else
				{
					base.StartCoroutine(this.SetLockdownWallsLate(num12, false));
					list4.Add(num12);
				}
			}
		}
		list3.Sort();
		list4.Sort();
		for (int num19 = 0; num19 < 160; num19++)
		{
			for (int num20 = 0; num20 < 160; num20++)
			{
				int num21 = 0;
				for (int num22 = 0; num22 < list3.Count - 1; num22++)
				{
					for (int num23 = 0; num23 < list4.Count - 1; num23++)
					{
						num21++;
						if (num20 > list3[num22] && num20 <= list3[num22 + 1] && num19 > list4[num23] && num19 <= list4[num23 + 1])
						{
							this.tileArray[num19, num20].lockdownZone = num21;
							if (!this.lockdownZones.Contains(num21))
							{
								this.lockdownZones.Add(num21);
							}
						}
					}
				}
			}
		}
	}

	private IEnumerator SetLockdownWallsLate(int lineNum, bool vertical)
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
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
		bool addMineCart = false;
		bool addTrain = false;
		if (this.gc.levelTheme <= 2)
		{
			addMineCart = true;
		}
		else if (this.gc.levelTheme >= 3)
		{
			addTrain = true;
		}
		if (this.gc.challenges.Contains("MixedUpLevels"))
		{
			addMineCart = false;
			addTrain = false;
			if (this.gc.percentChance(50))
			{
				addMineCart = true;
			}
			else
			{
				addTrain = true;
			}
		}
		if (addMineCart)
		{
			ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(startingPos, null, "MineCart", myDir);
			MineCart mineCart = (MineCart)objectReal;
			this.gc.spawnerMain.SpawnDanger(objectReal, "Tracks", "TrackSize");
		}
		else if (addTrain)
		{
			ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(startingPos, null, "Train", myDir);
			Train train = (Train)objectReal2;
			this.gc.spawnerMain.SpawnDanger(objectReal2, "Tracks", "TrackSize");
		}
		yield break;
	}

	public bool DestroyIfBetweenWalls(Vector2 pos)
	{
		int num = (int)((pos.x + 0.32f) / 0.64f);
		int num2 = (int)((pos.y + 0.32f) / 0.64f);
		return num == 0 || num == this.gc.loadLevel.levelSizeAxis * 16 || num2 == 0 || num2 == this.gc.loadLevel.levelSizeAxis * 16 || (this.tileArray[num - 1, num2].wallMaterial != wallMaterialType.None && (this.tileArray[num + 1, num2].wallMaterial != wallMaterialType.None || this.tileArray[num + 1, num2 + 1].wallMaterial != wallMaterialType.None || this.tileArray[num + 1, num2 - 1].wallMaterial != wallMaterialType.None)) || (this.tileArray[num + 1, num2].wallMaterial != wallMaterialType.None && (this.tileArray[num - 1, num2].wallMaterial != wallMaterialType.None || this.tileArray[num - 1, num2 + 1].wallMaterial != wallMaterialType.None || this.tileArray[num - 1, num2 - 1].wallMaterial != wallMaterialType.None)) || (this.tileArray[num, num2 + 1].wallMaterial != wallMaterialType.None && (this.tileArray[num, num2 - 1].wallMaterial != wallMaterialType.None || this.tileArray[num + 1, num2 - 1].wallMaterial != wallMaterialType.None || this.tileArray[num - 1, num2 - 1].wallMaterial != wallMaterialType.None)) || (this.tileArray[num, num2 - 1].wallMaterial != wallMaterialType.None && (this.tileArray[num, num2 + 1].wallMaterial != wallMaterialType.None || this.tileArray[num + 1, num2 + 1].wallMaterial != wallMaterialType.None || this.tileArray[num - 1, num2 + 1].wallMaterial != wallMaterialType.None)) || (this.tileArray[num, num2 - 1].wallMaterial != wallMaterialType.None && this.tileArray[num, num2 + 1].wallMaterial != wallMaterialType.None);
	}
}
