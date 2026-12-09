using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class TileInfo : MonoBehaviour
{
	private GameController gc;

	public TileData[,] tileArray;

	public TileData[,] tileArrayOriginal;

	public TileData[,] tempTileData;

	public LoadLevel loadLevel;

	public tk2dTileMap tilemapWalls;

	public tk2dTileMap tilemapWallsOriginal;

	public tk2dTileMap tilemapWallTops;

	public tk2dTileMap tilemapFloors;

	public tk2dTileMap tilemapFloors2;

	public tk2dTileMap tilemapFloors2Original;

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

	public StreamingTileArray curStreamingTileArray;

	public StreamingTileArray lastStreamingTileArray;

	private StreamingTileArray lastStreamingTileArray2;

	private StreamingTileArray lastStreamingTileArray3;

	public TileData[,] curMyTileArray;

	public TileData[,] curMyTileArrayShadowSpecial;

	private bool curNoArray;

	public tk2dTileMap edgeMapsWallTops;

	public tk2dTileMap curMyTilemapWalls;

	public StreamingTileArray curMyStreamingTileArray;

	private bool fewerWallExistStreamChecks;

	public bool testStuf;

	public bool fewerWallTopStreamChecks;

	public TileData[,] curTileArrayUnreachable;

	public List<Vector2> wallSizes = new List<Vector2>();

	public int origX;

	public int origY;

	private TileData[,] myTileArrayOrig;

	public List<StreamingTilemaps> endOfFrameSetupFloorTilemaps = new List<StreamingTilemaps>();

	private bool playerBuildingFloor;

	public bool destroyingWallRpc;

	public bool clearingDoorWindowWalls;

	public bool endOfFrameBuild;

	public bool endOfFrameBuild2;

	public bool buildNow;

	public bool buildNow2;

	public List<TileData> endOfFrameSetupTiles = new List<TileData>();

	public List<StreamingTileArray> endOfFrameSetupTileArrays = new List<StreamingTileArray>();

	private int myCount;

	private int myCount2;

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
		this.tempTileData = new TileData[32, 32];
		for (int k = 0; k < 32; k++)
		{
			for (int l = 0; l < 32; l++)
			{
				this.tempTileData[k, l] = new TileData();
			}
		}
		this.tileArrayOriginal = this.tileArray;
		this.tilemapWalls = GameObject.Find("TileMapWalls").GetComponent<tk2dTileMap>();
		this.tilemapWallsOriginal = GameObject.Find("TileMapWalls").GetComponent<tk2dTileMap>();
		this.tilemapWallTops = GameObject.Find("TileMapWallTops").GetComponent<tk2dTileMap>();
		this.tilemapFloors = GameObject.Find("TileMapFloors").GetComponent<tk2dTileMap>();
		this.tilemapFloors2 = GameObject.Find("TileMapFloors2").GetComponent<tk2dTileMap>();
		this.tilemapFloors2Original = GameObject.Find("TileMapFloors2").GetComponent<tk2dTileMap>();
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

	public void RevertTileData(TileData myTileData)
	{
		myTileData.chunkID = 0;
		myTileData.privateProperty = 0;
		myTileData.privateProperty2 = 0;
		myTileData.prison = 0;
		myTileData.prisonOpened = false;
		myTileData.hole = false;
		myTileData.solidObject = false;
		myTileData.notRealObject = false;
		myTileData.conveyorBelt = false;
		myTileData.tracks = false;
		myTileData.bush = false;
		myTileData.lockdownWall = false;
		myTileData.lockdownWallJustWentUp = false;
		myTileData.dangerousToWalk = false;
		myTileData.water = false;
		myTileData.waterEdge = false;
		myTileData.ice = false;
		myTileData.organic = false;
		myTileData.lake = false;
		myTileData.arenaFloor = false;
		myTileData.incinerator = false;
		myTileData.futureHole = false;
		myTileData.poisonWaterFake = false;
		myTileData.bridge = false;
		myTileData.panicRoom = false;
		myTileData.poisonWaterType.Clear();
		myTileData.waterReal = null;
		myTileData.waterRealID = 0;
		myTileData.direction = "";
		myTileData.owner = 0;
		myTileData.barsOwner = 0;
		myTileData.wallMaterial = wallMaterialType.None;
		myTileData.wallMaterialOriginal = wallMaterialType.None;
		myTileData.wallTileBeforeOffset = 0;
		myTileData.wallTileBeforeOffsetTop = -1;
		myTileData.wallMaterialOffset = 0;
		myTileData.wallMaterialOffsetTop = 0;
		myTileData.wallSide = wallSideType.None;
		myTileData.floorMaterial = floorMaterialType.None;
		myTileData.floorMaterial3 = floorMaterialType.None;
		myTileData.floorMaterial4 = floorMaterialType.None;
		myTileData.floorTileBeforeOffset = 0;
		myTileData.floorTileBeforeOffset3 = 0;
		myTileData.floorTileBeforeOffset4 = 0;
		myTileData.floorMaterialOffset = 0;
		myTileData.floorMaterialOffset3 = 0;
		myTileData.floorMaterialOffset4 = 0;
		myTileData.wallFrontVariation = false;
		myTileData.isNearDoor = 0;
		myTileData.isNearDoorGeneral = false;
		myTileData.isNearAttachedObject = false;
		myTileData.isNearWindowS = 0;
		myTileData.posX = 0;
		myTileData.posY = 0;
		myTileData.destroyedWall = false;
		myTileData.destroyedWindow = false;
		myTileData.spillWater = false;
		myTileData.spillOil = false;
		myTileData.spillOoze = false;
		myTileData.groundFire = false;
		myTileData.lockdownZone = 0;
		myTileData.wallSize = Vector2.zero;
		myTileData.wallOffset = Vector2.zero;
		myTileData.wallCollider = null;
		myTileData.wallColliderUnreachable = null;
	}

	public void SetupWallTiles(bool singleChunk, StreamingTileArray tempLastStreamingTileArray)
	{
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		int num2 = 1;
		if (singleChunk)
		{
			num2 = 0;
			num = 16;
		}
		for (int i = num2; i < num; i++)
		{
			for (int j = num2; j < num; j++)
			{
				this.tileArray[i, j].posX = i;
				this.tileArray[i, j].posY = j;
			}
		}
		for (int k = num2; k < num; k++)
		{
			for (int l = num2; l < num; l++)
			{
				if (this.gc.streamingWorld)
				{
					this.lastStreamingTileArray = tempLastStreamingTileArray;
				}
				if (this.WallExist(k, l))
				{
					this.SetupWallTile(k, l, false);
				}
				else
				{
					wallMaterialType wallMaterial = this.tileArray[k, l].wallMaterial;
					if (wallMaterial == wallMaterialType.Door || wallMaterial == wallMaterialType.Window)
					{
						this.SetupWallTile(k, l, false);
					}
					else if (wallMaterial == wallMaterialType.Bars || wallMaterial == wallMaterialType.BarbedWire)
					{
						if (this.gc.streamingWorld)
						{
							if (wallMaterial == wallMaterialType.Bars)
							{
								this.gc.streamingWorldController.curBarsList.Add(new Vector2((float)k, (float)l));
								this.gc.streamingWorldController.barsList.Add(new Vector2((float)k, (float)l));
							}
							else if (wallMaterial == wallMaterialType.BarbedWire)
							{
								this.gc.streamingWorldController.curBarbedWireList.Add(new Vector2((float)k, (float)l));
								this.gc.streamingWorldController.barbedWireList.Add(new Vector2((float)k, (float)l));
							}
						}
						else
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
							Vector2 vector = this.tilemapWalls.GetTilePosition(k, l);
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
							gameObject2.name = string.Concat(new string[]
							{
								"(",
								k.ToString(),
								".",
								l.ToString(),
								") ",
								gameObject.name
							});
							ObjectReal component = gameObject2.GetComponent<ObjectReal>();
							if (wallMaterial == wallMaterialType.Bars)
							{
								component.objectName = "Bars";
							}
							else if (wallMaterial == wallMaterialType.BarbedWire)
							{
								component.objectName = "BarbedWire";
							}
							component.owner = this.tileArray[k, l].barsOwner;
							if (this.gc.staticChunk != "")
							{
								component.startingChunk = (this.tileArray[k, l].chunkID = 1);
							}
							else
							{
								component.startingChunk = this.tileArray[k, l].chunkID;
							}
						}
					}
				}
			}
		}
	}

	public void SetupFloorTiles(bool singleChunk, StreamingTileArray tempLastStreamingTileArray)
	{
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		int num2 = 1;
		if (singleChunk)
		{
			num2 = 0;
			num = 16;
		}
		for (int i = num2; i < num; i++)
		{
			for (int j = num2; j < num; j++)
			{
				if (this.gc.streamingWorld)
				{
					this.lastStreamingTileArray = tempLastStreamingTileArray;
				}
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
		if (!this.gc.streamingWorld)
		{
			this.SetupOrganicTiles(singleChunk);
		}
	}

	public void SetupOrganicTiles(bool singleChunk)
	{
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		int num2 = 1;
		if (singleChunk)
		{
			num2 = 0;
			num = 16;
		}
		for (int i = 0; i < 5; i++)
		{
			for (int j = num2; j < num; j++)
			{
				for (int k = num2; k < num; k++)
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
					int num3 = this.tileArray[l + 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num3 + 20);
					if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num3 + 13)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num3 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num3 + 12)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num3 + 14);
					}
					if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num3 + 14)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num3 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num3 + 12)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num3 + 13);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l - 1, m].organic && this.tileArray[l, m - 1].organic && !this.tileArray[l + 1, m].organic && !this.tileArray[l, m + 1].organic && this.tileArray[l - 1, m - 1].organic)
				{
					int num3 = this.tileArray[l - 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num3 + 21);
					if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num3 + 7)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num3 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num3 + 6)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num3 + 14);
					}
					if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num3 + 14)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num3 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m - 1, 0) == num3 + 6)
					{
						this.tilemapFloors4.SetTile(l, m - 1, 0, num3 + 7);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l + 1, m].organic && this.tileArray[l, m + 1].organic && !this.tileArray[l - 1, m].organic && !this.tileArray[l, m - 1].organic && this.tileArray[l + 1, m + 1].organic)
				{
					int num3 = this.tileArray[l + 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num3 + 23);
					if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num3 + 13)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num3 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l + 1, m, 0) == num3 + 9)
					{
						this.tilemapFloors4.SetTile(l + 1, m, 0, num3 + 11);
					}
					if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num3 + 11)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num3 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num3 + 9)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num3 + 13);
					}
				}
				if (!this.tileArray[l, m].organic && this.tileArray[l - 1, m].organic && this.tileArray[l, m + 1].organic && !this.tileArray[l + 1, m].organic && !this.tileArray[l, m - 1].organic && this.tileArray[l - 1, m + 1].organic)
				{
					int num3 = this.tileArray[l - 1, m].floorMaterialOffset4;
					this.tilemapFloors4.SetTile(l, m, 0, num3 + 22);
					if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num3 + 7)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num3 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l - 1, m, 0) == num3 + 3)
					{
						this.tilemapFloors4.SetTile(l - 1, m, 0, num3 + 11);
					}
					if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num3 + 11)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num3 + 15);
					}
					else if (this.tilemapFloors4.GetTile(l, m + 1, 0) == num3 + 3)
					{
						this.tilemapFloors4.SetTile(l, m + 1, 0, num3 + 7);
					}
				}
			}
		}
	}

	public void SetupOrganicTiles2(bool singleChunk)
	{
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		int num2 = 1;
		if (singleChunk)
		{
			num2 = 0;
			num = 16;
		}
		for (int i = num2; i < num; i++)
		{
			for (int j = num2; j < num; j++)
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

	public int CorrectTile(int num)
	{
		if (num >= 0)
		{
			while (num >= 16)
			{
				num -= 16;
			}
			if (num < 0)
			{
				num += 16;
			}
		}
		else
		{
			while (num <= 0)
			{
				num += 16;
			}
			if (num == 16)
			{
				num = 0;
			}
		}
		return num;
	}

	public int CorrectTile32(int num)
	{
		if (num >= 0)
		{
			while (num >= 32)
			{
				num -= 32;
			}
			if (num < 0)
			{
				num += 32;
			}
		}
		else
		{
			while (num <= 0)
			{
				num += 32;
			}
			if (num == 32)
			{
				num = 0;
			}
		}
		return num;
	}

	public int CorrectTile2(int num)
	{
		if (num >= 0)
		{
			while (num > 16)
			{
				num -= 16;
			}
			if (num < 0)
			{
				num += 16;
			}
		}
		else
		{
			while (num <= 0)
			{
				num += 16;
			}
		}
		return num;
	}

	public tk2dTileMap GetTilemap(int x, int y)
	{
		int num = 0;
		int num2 = 0;
		while (x >= 16)
		{
			x -= 16;
			num++;
		}
		if (x < 0)
		{
			x += 16;
			num--;
		}
		while (y >= 16)
		{
			y -= 16;
			num2++;
		}
		if (y < 0)
		{
			y += 16;
			num2--;
		}
		num2++;
		for (int i = 0; i < this.gc.streamingWorldController.tilemaps.Count; i++)
		{
			StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.tilemaps[i];
			if (streamingTilemaps.pos.x == (float)num && streamingTilemaps.pos.y == (float)num2)
			{
				return streamingTilemaps.tilemapWalls;
			}
		}
		return this.tilemapWallsOriginal;
	}

	public TileData[,] GetTileArray(int x, int y)
	{
		this.curStreamingTileArray = null;
		int num = 0;
		int num2 = 0;
		if (x >= -1)
		{
			while (x >= 16)
			{
				x -= 16;
				num++;
			}
			if (x < 0)
			{
				x += 16;
				num--;
			}
		}
		else
		{
			while (x < -16)
			{
				x += 16;
				num--;
			}
			num--;
		}
		if (y >= -1)
		{
			while (y >= 16)
			{
				y -= 16;
				num2++;
			}
			if (y < 0)
			{
				y += 16;
				num2--;
			}
		}
		else
		{
			while (y < -16)
			{
				y += 16;
				num2--;
			}
			num2--;
		}
		for (int i = 0; i < this.gc.streamingWorldController.tileArrays.Count; i++)
		{
			StreamingTileArray streamingTileArray = this.gc.streamingWorldController.tileArrays[i];
			if (streamingTileArray.pos.x == (float)num && streamingTileArray.pos.y == (float)num2)
			{
				this.curStreamingTileArray = streamingTileArray;
				this.lastStreamingTileArray = streamingTileArray;
				return streamingTileArray.tileArray;
			}
		}
		return this.tileArrayOriginal;
	}

	public void GetEdgeMaps(int x, int y, StreamingTilemaps myStreamingTilemaps, StreamingTileArray myStreamingTileArray)
	{
		this.GetEdgeMaps(x, y, myStreamingTilemaps, myStreamingTileArray, false);
	}

	public void GetEdgeMaps(int x, int y, StreamingTilemaps myStreamingTilemaps, StreamingTileArray myStreamingTileArray, bool setEdgeMapsWallTops)
	{
		this.curMyStreamingTileArray = myStreamingTileArray;
		this.curMyTileArray = myStreamingTileArray.tileArray;
		this.curMyTileArrayShadowSpecial = myStreamingTileArray.tileArray;
		this.curMyTilemapWalls = myStreamingTileArray.streamingTileMaps.tilemapWalls;
		this.curNoArray = true;
		bool flag = false;
		if (x < 0 && y < 0)
		{
			if (!myStreamingTilemaps.hasTilemapsSW)
			{
				return;
			}
			this.tilemapWalls = myStreamingTilemaps.tilemapsSW.tilemapWalls;
			this.curMyTilemapWalls = myStreamingTilemaps.tilemapsSW.tilemapWalls;
			if (setEdgeMapsWallTops)
			{
				this.edgeMapsWallTops = myStreamingTilemaps.tilemapsSW.tilemapWallTops;
			}
			if (myStreamingTileArray.hasTileArraySW)
			{
				this.curMyTileArray = myStreamingTileArray.tileArraySW.tileArray;
				this.curMyStreamingTileArray = myStreamingTileArray.tileArraySW;
			}
			flag = true;
		}
		else if (x < 0 && y > 15)
		{
			if (!myStreamingTilemaps.hasTilemapsNW)
			{
				return;
			}
			this.tilemapWalls = myStreamingTilemaps.tilemapsNW.tilemapWalls;
			this.curMyTilemapWalls = myStreamingTilemaps.tilemapsNW.tilemapWalls;
			if (setEdgeMapsWallTops)
			{
				this.edgeMapsWallTops = myStreamingTilemaps.tilemapsNW.tilemapWallTops;
			}
			if (myStreamingTileArray.hasTileArrayNW)
			{
				this.curMyTileArray = myStreamingTileArray.tileArrayNW.tileArray;
				this.curMyStreamingTileArray = myStreamingTileArray.tileArrayNW;
			}
			flag = true;
		}
		else if (x > 15 && y < 0)
		{
			if (!myStreamingTilemaps.hasTilemapsSE)
			{
				return;
			}
			this.tilemapWalls = myStreamingTilemaps.tilemapsSE.tilemapWalls;
			this.curMyTilemapWalls = myStreamingTilemaps.tilemapsSE.tilemapWalls;
			if (setEdgeMapsWallTops)
			{
				this.edgeMapsWallTops = myStreamingTilemaps.tilemapsSE.tilemapWallTops;
			}
			if (myStreamingTileArray.hasTileArraySE)
			{
				this.curMyTileArray = myStreamingTileArray.tileArraySE.tileArray;
				this.curMyStreamingTileArray = myStreamingTileArray.tileArraySE;
			}
			flag = true;
		}
		else if (x > 15 && y > 15)
		{
			if (!myStreamingTilemaps.hasTilemapsNE)
			{
				return;
			}
			this.tilemapWalls = myStreamingTilemaps.tilemapsNE.tilemapWalls;
			this.curMyTilemapWalls = myStreamingTilemaps.tilemapsNE.tilemapWalls;
			if (setEdgeMapsWallTops)
			{
				this.edgeMapsWallTops = myStreamingTilemaps.tilemapsNE.tilemapWallTops;
			}
			if (myStreamingTileArray.hasTileArrayNE)
			{
				this.curMyTileArray = myStreamingTileArray.tileArrayNE.tileArray;
				this.curMyStreamingTileArray = myStreamingTileArray.tileArrayNE;
			}
			flag = true;
		}
		else if (x < 0)
		{
			if (!myStreamingTilemaps.hasTilemapsW)
			{
				return;
			}
			this.tilemapWalls = myStreamingTilemaps.tilemapsW.tilemapWalls;
			this.curMyTilemapWalls = myStreamingTilemaps.tilemapsW.tilemapWalls;
			if (setEdgeMapsWallTops)
			{
				this.edgeMapsWallTops = myStreamingTilemaps.tilemapsW.tilemapWallTops;
			}
			if (myStreamingTileArray.hasTileArrayW)
			{
				this.curMyTileArray = myStreamingTileArray.tileArrayW.tileArray;
				this.curMyStreamingTileArray = myStreamingTileArray.tileArrayW;
			}
		}
		else if (x > 15)
		{
			if (!myStreamingTilemaps.hasTilemapsE)
			{
				return;
			}
			this.tilemapWalls = myStreamingTilemaps.tilemapsE.tilemapWalls;
			this.curMyTilemapWalls = myStreamingTilemaps.tilemapsE.tilemapWalls;
			if (setEdgeMapsWallTops)
			{
				this.edgeMapsWallTops = myStreamingTilemaps.tilemapsE.tilemapWallTops;
			}
			if (myStreamingTileArray.hasTileArrayE)
			{
				this.curMyTileArray = myStreamingTileArray.tileArrayE.tileArray;
				this.curMyStreamingTileArray = myStreamingTileArray.tileArrayE;
			}
		}
		else if (x == 0 && y > -1 && y < 16 && myStreamingTileArray.hasTileArrayW)
		{
			this.curMyTileArrayShadowSpecial = myStreamingTileArray.tileArrayW.tileArray;
		}
		if (!flag)
		{
			if (y < 0)
			{
				if (!myStreamingTilemaps.hasTilemapsS)
				{
					return;
				}
				this.tilemapWalls = myStreamingTilemaps.tilemapsS.tilemapWalls;
				this.curMyTilemapWalls = myStreamingTilemaps.tilemapsS.tilemapWalls;
				if (setEdgeMapsWallTops)
				{
					this.edgeMapsWallTops = myStreamingTilemaps.tilemapsS.tilemapWallTops;
				}
				if (myStreamingTileArray.hasTileArrayS)
				{
					this.curMyTileArray = myStreamingTileArray.tileArrayS.tileArray;
					this.curMyStreamingTileArray = myStreamingTileArray.tileArrayS;
				}
			}
			else if (y > 15)
			{
				if (!myStreamingTilemaps.hasTilemapsN)
				{
					return;
				}
				this.tilemapWalls = myStreamingTilemaps.tilemapsN.tilemapWalls;
				this.curMyTilemapWalls = myStreamingTilemaps.tilemapsN.tilemapWalls;
				if (setEdgeMapsWallTops)
				{
					this.edgeMapsWallTops = myStreamingTilemaps.tilemapsN.tilemapWallTops;
				}
				if (myStreamingTileArray.hasTileArrayN)
				{
					this.curMyTileArray = myStreamingTileArray.tileArrayN.tileArray;
					this.curMyStreamingTileArray = myStreamingTileArray.tileArrayN;
				}
			}
		}
		this.curNoArray = false;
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
		int num = x;
		int num2 = y;
		TileData[,] array = this.tileArray;
		TileData[,] array2 = this.tileArray;
		tk2dTileMap tk2dTileMap = this.tilemapWalls;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			try
			{
				if (!this.fewerWallExistStreamChecks)
				{
					StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
					StreamingTileArray streamingTileArray = streamingTilemaps.streamingTileArray;
					if (this.curStreamingTileArray != null)
					{
						streamingTileArray = this.curStreamingTileArray;
						streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
					}
					else if (this.lastStreamingTileArray2 != null)
					{
						streamingTileArray = this.lastStreamingTileArray2;
						streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
					}
					else if (this.lastStreamingTileArray != null)
					{
						streamingTileArray = this.lastStreamingTileArray;
						streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
					}
					tk2dTileMap = streamingTilemaps.tilemapWalls;
					num = this.CorrectTile(x);
					num2 = this.CorrectTile(y);
					this.GetEdgeMaps(x, y, streamingTilemaps, streamingTileArray);
					if (this.curNoArray)
					{
						return false;
					}
				}
				array = this.curMyTileArray;
				array2 = this.curMyTileArrayShadowSpecial;
				tk2dTileMap = this.curMyTilemapWalls;
				if (this.myTileArrayOrig == null)
				{
					this.myTileArrayOrig = this.tileArray;
				}
				goto IL_012B;
			}
			catch
			{
				goto IL_012B;
			}
		}
		this.myTileArrayOrig = this.tileArray;
		IL_012B:
		if (type == tileExistType.None)
		{
			return tk2dTileMap.GetTile(num, num2, 0) != -1;
		}
		if (type == tileExistType.SameType)
		{
			try
			{
				if (tk2dTileMap.GetTile(num, num2, 0) != -1 && array[num, num2].wallMaterial == this.myTileArrayOrig[this.origX, this.origY].wallMaterial)
				{
					return true;
				}
				return false;
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Streaming ERR WallExist 1: ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					num.ToString(),
					", ",
					num2.ToString(),
					" - ",
					this.origX.ToString(),
					", ",
					this.origY.ToString(),
					" - ",
					this.lastStreamingTileArray2.chunkID.ToString()
				}));
				return false;
			}
		}
		if (type == tileExistType.Shadow)
		{
			try
			{
				if (tk2dTileMap.GetTile(num, num2, 0) != -1)
				{
					return true;
				}
				TileData tileData = array[num, num2];
				if (tileData.wallMaterial == wallMaterialType.Door || tileData.wallMaterial == wallMaterialType.Window)
				{
					return true;
				}
				return false;
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Streaming ERR WallExist 2: ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					num.ToString(),
					", ",
					num2.ToString(),
					" - ",
					this.origX.ToString(),
					", ",
					this.origY.ToString()
				}));
				return false;
			}
		}
		if (type == tileExistType.ShadowOtherWall)
		{
			try
			{
				TileData tileData2 = array[num, num2];
				if (tileData2.wallMaterial == wallMaterialType.Door || tileData2.wallMaterial == wallMaterialType.Window)
				{
					return false;
				}
				TileData tileData3 = array2[num - 1, num2];
				if (tileData3.wallMaterial == wallMaterialType.Door || tileData3.wallMaterial == wallMaterialType.Window)
				{
					return false;
				}
				if (tk2dTileMap.GetTile(x, y, 0) != -1 && tileData2.wallMaterial != this.myTileArrayOrig[this.origX, this.origY].wallMaterial)
				{
					return true;
				}
				return false;
			}
			catch
			{
			}
		}
		return false;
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
		int num = x;
		int num2 = y;
		TileData[,] array = this.tileArray;
		this.myTileArrayOrig = this.tileArray;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			try
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				this.tilemapFloors = streamingTilemaps.tilemapFloors;
				this.tilemapFloors2 = streamingTilemaps.tilemapFloors2;
				this.tilemapFloors3 = streamingTilemaps.tilemapFloors3;
				this.tilemapFloors4 = streamingTilemaps.tilemapFloors4;
				this.myTileArrayOrig = streamingTilemaps.streamingTileArray.tileArray;
				num = this.CorrectTile(x);
				num2 = this.CorrectTile(y);
				this.GetEdgeMaps(x, y, streamingTilemaps, streamingTilemaps.streamingTileArray);
				if (this.curNoArray)
				{
					return false;
				}
				this.tilemapFloors = this.curMyStreamingTileArray.streamingTileMaps.tilemapFloors;
				this.tilemapFloors2 = this.curMyStreamingTileArray.streamingTileMaps.tilemapFloors2;
				this.tilemapFloors3 = this.curMyStreamingTileArray.streamingTileMaps.tilemapFloors3;
				this.tilemapFloors4 = this.curMyStreamingTileArray.streamingTileMaps.tilemapFloors4;
				array = this.curMyTileArray;
			}
			catch
			{
			}
		}
		if (layerNum == 0)
		{
			return (type == tileExistType.SameType && this.tilemapFloors.GetTile(num, num2, 0) != -1 && array[num, num2].floorMaterial == this.myTileArrayOrig[this.origX, this.origY].floorMaterial) || (type != tileExistType.SameType && this.tilemapFloors.GetTile(num, num2, 0) != -1);
		}
		if (layerNum == 3)
		{
			return (type == tileExistType.SameType && this.tilemapFloors3.GetTile(num, num2, 0) != -1 && array[num, num2].floorMaterial3 == this.myTileArrayOrig[this.origX, this.origY].floorMaterial3) || (type != tileExistType.SameType && this.tilemapFloors3.GetTile(num, num2, 0) != -1);
		}
		if (layerNum == 4)
		{
			TileData tileData = array[num, num2];
			TileData tileData2 = this.myTileArrayOrig[this.origX, this.origY];
			return (type == tileExistType.SameType && this.tilemapFloors4.GetTile(num, num2, 0) != -1 && tileData.floorMaterial4 == tileData2.floorMaterial4 && tileData.direction == tileData2.direction) || (type != tileExistType.SameType && this.tilemapFloors4.GetTile(num, num2, 0) != -1);
		}
		return false;
	}

	public void setWall(int x, int y, int tileNum)
	{
		int num = x;
		int num2 = y;
		TileData tileData = this.tileArray[x, y];
		TileData[,] array = this.tileArray;
		tk2dTileMap tk2dTileMap = this.tilemapWalls;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
			if (this.curStreamingTileArray != null)
			{
				streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray != null)
			{
				streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
			}
			tk2dTileMap = streamingTilemaps.tilemapWalls;
			num = this.CorrectTile(x);
			num2 = this.CorrectTile(y);
			this.GetEdgeMaps(x, y, streamingTilemaps, streamingTilemaps.streamingTileArray, true);
			array = this.curMyTileArray;
			tileData = array[num, num2];
		}
		if (tileNum == 1)
		{
			if (this.gc.streamingWorld)
			{
				tk2dTileMap.SetTile(num, num2, 0, tileNum + tileData.wallMaterialOffset + this.gc.Choose<int>(0, 3, new int[] { 4, 5, 6 }));
			}
			else
			{
				tk2dTileMap.SetTile(num, num2, 0, tileNum + tileData.wallMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("WallTiles", "RandomFloorsWalls")));
			}
		}
		else if (tileNum > 3)
		{
			tk2dTileMap.SetTile(num, num2, 0, tileNum + 4);
		}
		else
		{
			tk2dTileMap.SetTile(num, num2, 0, tileNum + tileData.wallMaterialOffset);
		}
		int wallTileBeforeOffset = array[x, y].wallTileBeforeOffset;
		if (wallTileBeforeOffset == 13 || wallTileBeforeOffset == 14 || wallTileBeforeOffset == 15 || wallTileBeforeOffset == 22 || wallTileBeforeOffset == 23 || wallTileBeforeOffset == 26 || wallTileBeforeOffset == 27)
		{
			this.setWallTopSameY(x, y, -1);
		}
		tileData.wallTileBeforeOffset = tileNum;
	}

	public void setFloor(int x, int y, int tileNum, int layerNum)
	{
		int num = x;
		int num2 = y;
		TileData[,] array = this.tileArray;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
			if (this.curStreamingTileArray != null)
			{
				streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray != null)
			{
				streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
			}
			this.tilemapFloors = streamingTilemaps.tilemapFloors;
			this.tilemapFloors2 = streamingTilemaps.tilemapFloors2;
			this.tilemapFloors3 = streamingTilemaps.tilemapFloors3;
			this.tilemapFloors4 = streamingTilemaps.tilemapFloors4;
			num = this.CorrectTile(x);
			num2 = this.CorrectTile(y);
			this.GetEdgeMaps(x, y, streamingTilemaps, streamingTilemaps.streamingTileArray, true);
			array = this.curMyTileArray;
			if (this.playerBuildingFloor && !this.endOfFrameSetupFloorTilemaps.Contains(streamingTilemaps))
			{
				this.endOfFrameSetupFloorTilemaps.Add(streamingTilemaps);
			}
		}
		if (layerNum == 0)
		{
			TileData tileData = array[x, y];
			if (tileData.hole)
			{
				if (tileNum == 2)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset + this.gc.Choose<int>(0, 14, new int[] { 15, 16, 17 }));
					}
					else
					{
						this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset);
				}
			}
			else if (tileData.water)
			{
				if (tileNum == 1)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors.SetTile(num, num2, 0, tileNum + array[x, y].floorMaterialOffset + this.gc.Choose<int>(0, 15, new int[] { 16, 17, 18 }));
					}
					else
					{
						this.tilemapFloors.SetTile(num, num2, 0, tileNum + array[x, y].floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset);
				}
			}
			else if (tileData.ice && tileData.floorMaterial != floorMaterialType.IceRink)
			{
				this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset);
			}
			else if (tileData.conveyorBelt)
			{
				if (tileNum == 2)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset + this.gc.Choose<int>(0, 14, new int[] { 15, 16, 17 }));
					}
					else
					{
						this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset);
				}
			}
			else if (tileNum == 1)
			{
				if (this.gc.streamingWorld)
				{
					this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset + this.gc.Choose<int>(0, 15, new int[] { 16, 17, 18 }));
				}
				else
				{
					this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
				}
			}
			else
			{
				this.tilemapFloors.SetTile(num, num2, 0, tileNum + tileData.floorMaterialOffset);
			}
			tileData.floorTileBeforeOffset = tileNum;
		}
		if (layerNum == 3)
		{
			TileData tileData2 = array[x, y];
			if (tileData2.hole)
			{
				if (tileNum == 2)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3 + this.gc.Choose<int>(0, 14, new int[] { 15, 16, 17 }));
					}
					else
					{
						this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3);
				}
			}
			else if (array[x, y].water)
			{
				this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3);
			}
			else if (tileData2.ice && tileData2.floorMaterial3 != floorMaterialType.IceRink)
			{
				if (tileNum == 1)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors3.SetTile(num, num2, 0, tileNum + array[x, y].floorMaterialOffset3 + this.gc.Choose<int>(0, 15, new int[] { 16, 17, 18 }));
					}
					else
					{
						this.tilemapFloors3.SetTile(num, num2, 0, tileNum + array[x, y].floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3);
				}
			}
			else if (array[x, y].conveyorBelt)
			{
				if (tileNum == 2)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3 + this.gc.Choose<int>(0, 14, new int[] { 15, 16, 17 }));
					}
					else
					{
						this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3);
				}
			}
			else if (tileNum == 1)
			{
				if (this.gc.streamingWorld)
				{
					this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3 + this.gc.Choose<int>(0, 15, new int[] { 16, 17, 18 }));
				}
				else
				{
					this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
				}
			}
			else
			{
				this.tilemapFloors3.SetTile(num, num2, 0, tileNum + tileData2.floorMaterialOffset3);
			}
			tileData2.floorTileBeforeOffset3 = tileNum;
		}
		if (layerNum == 4)
		{
			TileData tileData3 = array[x, y];
			if (tileData3.hole)
			{
				if (tileNum == 2)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + this.gc.Choose<int>(0, 14, new int[] { 15, 16, 17 }));
					}
					else
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4);
				}
			}
			else if (tileData3.water)
			{
				if (tileData3.floorMaterial4 == floorMaterialType.Pool)
				{
					if (tileNum == 1)
					{
						if (this.gc.streamingWorld)
						{
							this.tilemapFloors4.SetTile(num, num2, 0, tileNum + array[x, y].floorMaterialOffset4 + this.gc.Choose<int>(0, 15, new int[] { 16, 17, 18 }));
						}
						else
						{
							this.tilemapFloors4.SetTile(num, num2, 0, tileNum + array[x, y].floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
						}
					}
					else
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4);
					}
				}
				else if (tileNum == 15)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + this.gc.Choose<int>(0, 1, new int[] { 2, 3, 4 }));
					}
					else
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("WaterTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4);
				}
			}
			else if (tileData3.ice && tileData3.floorMaterial4 != floorMaterialType.IceRink)
			{
				if (tileNum == 15)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + this.gc.Choose<int>(0, 1, new int[] { 2, 3, 4 }));
					}
					else
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("IceTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4);
				}
			}
			else if (tileData3.conveyorBelt)
			{
				if (tileNum == 2)
				{
					if (this.gc.streamingWorld)
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + this.gc.Choose<int>(0, 14, new int[] { 15, 16, 17 }));
					}
					else
					{
						this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("HoleTiles", "RandomFloorsWalls")));
					}
				}
				else
				{
					this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4);
				}
			}
			else if (tileNum == 1)
			{
				if (this.gc.streamingWorld)
				{
					this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + this.gc.Choose<int>(0, 15, new int[] { 16, 17, 18 }));
				}
				else
				{
					this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4 + int.Parse(this.gc.rnd.RandomSelect("FloorTiles", "RandomFloorsWalls")));
				}
			}
			else
			{
				this.tilemapFloors4.SetTile(num, num2, 0, tileNum + tileData3.floorMaterialOffset4);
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
		int count = this.conveyorBeltList.Count;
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
		tk2dTileMap tk2dTileMap = this.tilemapShadows;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
			tk2dTileMap = this.gc.streamingWorldController.curStreamingTilemaps.tilemapShadows;
			if (this.curStreamingTileArray != null)
			{
				streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				tk2dTileMap = this.curStreamingTileArray.streamingTileMaps.tilemapShadows;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				tk2dTileMap = this.lastStreamingTileArray2.streamingTileMaps.tilemapShadows;
			}
			else if (this.lastStreamingTileArray != null)
			{
				streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				tk2dTileMap = this.lastStreamingTileArray.streamingTileMaps.tilemapShadows;
			}
			x = this.CorrectTile2(x);
			y = this.CorrectTile2(y);
			x++;
			y++;
			if (x == 17 && y == 17)
			{
				if (streamingTilemaps.hasTilemapsNE)
				{
					x = 1;
					y = 1;
					streamingTilemaps = streamingTilemaps.tilemapsNE;
					tk2dTileMap = streamingTilemaps.tilemapShadows;
				}
				else
				{
					tileNum = -1;
				}
			}
			else if (x == 0 && y == 0)
			{
				if (streamingTilemaps.hasTilemapsSW)
				{
					x = 16;
					y = 16;
					streamingTilemaps = streamingTilemaps.tilemapsSW;
					tk2dTileMap = streamingTilemaps.tilemapShadows;
				}
				else
				{
					tileNum = -1;
				}
			}
			else if (x == 17 && y == 0)
			{
				if (streamingTilemaps.hasTilemapsSE)
				{
					x = 1;
					y = 16;
					streamingTilemaps = streamingTilemaps.tilemapsSE;
					tk2dTileMap = streamingTilemaps.tilemapShadows;
				}
				else
				{
					tileNum = -1;
				}
			}
			else if (x == 0 && y == 17)
			{
				if (streamingTilemaps.hasTilemapsNW)
				{
					x = 16;
					y = 1;
					streamingTilemaps = streamingTilemaps.tilemapsNW;
					tk2dTileMap = streamingTilemaps.tilemapShadows;
				}
				else
				{
					tileNum = -1;
				}
			}
			else if (x == 17)
			{
				if (streamingTilemaps.hasTilemapsE)
				{
					x = 1;
					streamingTilemaps = streamingTilemaps.tilemapsE;
					tk2dTileMap = streamingTilemaps.tilemapShadows;
				}
				else
				{
					tileNum = -1;
				}
			}
			else if (x == 0)
			{
				if (streamingTilemaps.hasTilemapsW)
				{
					x = 16;
					streamingTilemaps = streamingTilemaps.tilemapsW;
					tk2dTileMap = streamingTilemaps.tilemapShadows;
				}
				else
				{
					tileNum = -1;
				}
			}
			else if (y == 17)
			{
				if (streamingTilemaps.hasTilemapsN)
				{
					y = 1;
					streamingTilemaps = streamingTilemaps.tilemapsN;
					tk2dTileMap = streamingTilemaps.tilemapShadows;
				}
				else
				{
					tileNum = -1;
				}
			}
			else if (y == 0)
			{
				if (streamingTilemaps.hasTilemapsS)
				{
					y = 16;
					streamingTilemaps = streamingTilemaps.tilemapsS;
					tk2dTileMap = streamingTilemaps.tilemapShadows;
				}
				else
				{
					tileNum = -1;
				}
			}
		}
		tk2dTileMap.SetTile(x, y, 0, tileNum);
	}

	public void setWallTop(int x, int y, int tileNum)
	{
		int num = x;
		int num2 = y;
		int num3 = x;
		int num4 = y;
		TileData tileData = null;
		TileData[,] array = this.tileArray;
		this.justSetWallTop = true;
		tk2dTileMap tk2dTileMap = this.tilemapWallTops;
		try
		{
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				tk2dTileMap tk2dTileMap2 = this.gc.streamingWorldController.curStreamingTilemaps.tilemapWallTops;
				if (this.curStreamingTileArray != null)
				{
					tk2dTileMap tk2dTileMap3 = this.curStreamingTileArray.streamingTileMaps.tilemapWallTops;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					tk2dTileMap tk2dTileMap4 = this.lastStreamingTileArray2.streamingTileMaps.tilemapWallTops;
				}
				else if (this.lastStreamingTileArray != null)
				{
					tk2dTileMap tk2dTileMap5 = this.lastStreamingTileArray.streamingTileMaps.tilemapWallTops;
				}
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
				num3 = x;
				num4 = y;
				num3 = this.CorrectTile(num3);
				num4 = this.CorrectTile(num4);
				try
				{
					tileData = this.tileArray[x, y];
				}
				catch
				{
				}
				if (this.fewerWallTopStreamChecks)
				{
					goto IL_01AE;
				}
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				StreamingTileArray streamingTileArray = streamingTilemaps.streamingTileArray;
				if (this.curStreamingTileArray != null)
				{
					streamingTileArray = this.curStreamingTileArray;
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTileArray = this.lastStreamingTileArray2;
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTileArray = this.lastStreamingTileArray;
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				this.GetEdgeMaps(x + 1, y - 1, streamingTilemaps, streamingTileArray);
				if (this.curNoArray)
				{
					return;
				}
				array = this.curMyTileArray;
				try
				{
					tileData = array[num3, num4];
					goto IL_01AE;
				}
				catch
				{
					return;
				}
			}
			tileData = this.tileArray[num, num2];
			IL_01AE:
			if (!this.dynamicWallTops)
			{
				this.tilemapWallTops.SetTile(num, num2, 0, tileNum + this.tileArray[x, y - 1].wallMaterialOffsetTop);
			}
			tileData.wallTileBeforeOffsetTop = tileNum;
			this.curTileArrayUnreachable = array;
		}
		catch
		{
			Debug.LogError(string.Concat(new string[]
			{
				"Streaming ERR setWallTop: ",
				x.ToString(),
				", ",
				y.ToString(),
				" - ",
				num3.ToString(),
				", ",
				num4.ToString(),
				" - ",
				tileNum.ToString()
			}));
		}
	}

	public void setWallTopSameY(int x, int y, int tileNum)
	{
		int num = x;
		int num2 = y;
		this.justSetWallTop = true;
		tk2dTileMap tk2dTileMap = this.tilemapWallTops;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			tk2dTileMap = this.gc.streamingWorldController.curStreamingTilemaps.tilemapWallTops;
			if (this.curStreamingTileArray != null)
			{
				tk2dTileMap = this.curStreamingTileArray.streamingTileMaps.tilemapWallTops;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				tk2dTileMap = this.lastStreamingTileArray2.streamingTileMaps.tilemapWallTops;
			}
			else if (this.lastStreamingTileArray != null)
			{
				tk2dTileMap = this.lastStreamingTileArray.streamingTileMaps.tilemapWallTops;
			}
			num++;
			num2--;
			num = this.CorrectTile2(num);
			num2 = this.CorrectTile2(num2);
		}
		if (!this.dynamicWallTops)
		{
			tk2dTileMap.SetTile(num, num2, 0, tileNum + this.tileArray[x, y].wallMaterialOffsetTop);
		}
	}

	public void setWallBorderN(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = x;
			int num2 = y;
			tk2dTileMap tk2dTileMap = this.tilemapWallTops;
			TileData[,] array = this.tileArray;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				tk2dTileMap = streamingTilemaps.tilemapWallTops;
				array = streamingTilemaps.streamingTileArray.tileArray;
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
			}
			try
			{
				int num3 = 1;
				switch (myType)
				{
				case borderType.None:
					if (tk2dTileMap.GetTile(num, num2, num3) != -1)
					{
						tk2dTileMap.SetTile(num, num2, num3, -1);
					}
					break;
				case borderType.All:
					tk2dTileMap.SetTile(num, num2, num3, array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.M:
					tk2dTileMap.SetTile(num, num2, num3, 1 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.ME:
					tk2dTileMap.SetTile(num, num2, num3, 2 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.MW:
					tk2dTileMap.SetTile(num, num2, num3, 3 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.EW:
					tk2dTileMap.SetTile(num, num2, num3, 6 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.E:
					tk2dTileMap.SetTile(num, num2, num3, 4 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.W:
					tk2dTileMap.SetTile(num, num2, num3, 5 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"setWallBorderN Fail ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					myType.ToString()
				}));
			}
		}
	}

	public void setWallBorderS(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = x;
			int num2 = y;
			tk2dTileMap tk2dTileMap = this.tilemapWallTops;
			TileData[,] array = this.tileArray;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				tk2dTileMap = streamingTilemaps.tilemapWallTops;
				array = streamingTilemaps.streamingTileArray.tileArray;
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
			}
			try
			{
				int num3 = 2;
				switch (myType)
				{
				case borderType.None:
					if (tk2dTileMap.GetTile(num, num2, num3) != -1)
					{
						tk2dTileMap.SetTile(num, num2, num3, -1);
					}
					break;
				case borderType.All:
					tk2dTileMap.SetTile(num, num2, num3, 7 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.M:
					tk2dTileMap.SetTile(num, num2, num3, 8 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.ME:
					tk2dTileMap.SetTile(num, num2, num3, 9 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.MW:
					tk2dTileMap.SetTile(num, num2, num3, 10 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.EW:
					tk2dTileMap.SetTile(num, num2, num3, 13 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.E:
					tk2dTileMap.SetTile(num, num2, num3, 11 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.W:
					tk2dTileMap.SetTile(num, num2, num3, 12 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"setWallBorderS Fail ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					myType.ToString()
				}));
			}
		}
	}

	public void setWallBorderE(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = x;
			int num2 = y;
			tk2dTileMap tk2dTileMap = this.tilemapWallTops;
			TileData[,] array = this.tileArray;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				tk2dTileMap = streamingTilemaps.tilemapWallTops;
				array = streamingTilemaps.streamingTileArray.tileArray;
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
			}
			try
			{
				int num3 = 3;
				if (myType != borderType.None)
				{
					switch (myType)
					{
					case borderType.MS:
						tk2dTileMap.SetTile(num, num2, num3, 16 + array[x, y - 1].wallMaterialOffsetTop);
						break;
					case borderType.MN:
						tk2dTileMap.SetTile(num, num2, num3, 15 + array[x, y - 1].wallMaterialOffsetTop);
						break;
					case borderType.MAll:
						tk2dTileMap.SetTile(num, num2, num3, 14 + array[x, y - 1].wallMaterialOffsetTop);
						break;
					}
				}
				else if (tk2dTileMap.GetTile(num, num2, num3) != -1)
				{
					tk2dTileMap.SetTile(num, num2, num3, -1);
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"setWallBorderE Fail ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					myType.ToString()
				}));
			}
		}
	}

	public void setWallBorderW(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = x;
			int num2 = y;
			tk2dTileMap tk2dTileMap = this.tilemapWallTops;
			TileData[,] array = this.tileArray;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				tk2dTileMap = streamingTilemaps.tilemapWallTops;
				array = streamingTilemaps.streamingTileArray.tileArray;
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
			}
			try
			{
				int num3 = 4;
				if (myType != borderType.None)
				{
					switch (myType)
					{
					case borderType.MS:
						tk2dTileMap.SetTile(num, num2, num3, 23 + array[x, y - 1].wallMaterialOffsetTop);
						break;
					case borderType.MN:
						tk2dTileMap.SetTile(num, num2, num3, 22 + array[x, y - 1].wallMaterialOffsetTop);
						break;
					case borderType.MAll:
						tk2dTileMap.SetTile(num, num2, num3, 21 + array[x, y - 1].wallMaterialOffsetTop);
						break;
					}
				}
				else if (tk2dTileMap.GetTile(num, num2, num3) != -1)
				{
					tk2dTileMap.SetTile(num, num2, num3, -1);
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"setWallBorderW Fail ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					myType.ToString()
				}));
			}
		}
	}

	public void setWallBorderSideE(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = x;
			int num2 = y;
			tk2dTileMap tk2dTileMap = this.tilemapWallTops;
			TileData[,] array = this.tileArray;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				tk2dTileMap = streamingTilemaps.tilemapWallTops;
				array = streamingTilemaps.streamingTileArray.tileArray;
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
			}
			try
			{
				int num3 = 5;
				if (myType != borderType.None)
				{
					if (myType == borderType.S)
					{
						tk2dTileMap.SetTile(num, num2, num3, 29 + array[x, y - 1].wallMaterialOffsetTop);
					}
				}
				else if (tk2dTileMap.GetTile(num, num2, num3) != -1)
				{
					tk2dTileMap.SetTile(num, num2, num3, -1);
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"setWallBorderSideE Fail ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					myType.ToString()
				}));
			}
		}
	}

	public void setWallBorderSideW(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = x;
			int num2 = y;
			tk2dTileMap tk2dTileMap = this.tilemapWallTops;
			TileData[,] array = this.tileArray;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				tk2dTileMap = streamingTilemaps.tilemapWallTops;
				array = streamingTilemaps.streamingTileArray.tileArray;
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
			}
			try
			{
				int num3 = 6;
				if (myType != borderType.None)
				{
					if (myType == borderType.S)
					{
						tk2dTileMap.SetTile(num, num2, num3, 28 + array[x, y - 1].wallMaterialOffsetTop);
					}
				}
				else if (tk2dTileMap.GetTile(num, num2, num3) != -1)
				{
					tk2dTileMap.SetTile(num, num2, num3, -1);
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"setWallBorderSideW Fail ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					myType.ToString()
				}));
			}
		}
	}

	public void setWallOverN(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = x;
			int num2 = y;
			tk2dTileMap tk2dTileMap = this.tilemapWallTops;
			TileData[,] array = this.tileArray;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				tk2dTileMap = streamingTilemaps.tilemapWallTops;
				array = streamingTilemaps.streamingTileArray.tileArray;
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
			}
			try
			{
				int num3 = 7;
				switch (myType)
				{
				case borderType.None:
					if (tk2dTileMap.GetTile(num, num2, num3) != -1)
					{
						tk2dTileMap.SetTile(num, num2, num3, -1);
					}
					break;
				case borderType.All:
					tk2dTileMap.SetTile(num, num2, num3, 35 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.M:
					tk2dTileMap.SetTile(num, num2, num3, 36 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.E:
					tk2dTileMap.SetTile(num, num2, num3, 37 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.W:
					tk2dTileMap.SetTile(num, num2, num3, 38 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"setWallOverN Fail ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					myType.ToString()
				}));
			}
		}
	}

	public void setWallOverS(int x, int y, borderType myType)
	{
		if (this.dynamicWallTops)
		{
			int num = x;
			int num2 = y;
			tk2dTileMap tk2dTileMap = this.tilemapWallTops;
			TileData[,] array = this.tileArray;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				tk2dTileMap = streamingTilemaps.tilemapWallTops;
				array = streamingTilemaps.streamingTileArray.tileArray;
				num++;
				num2--;
				num = this.CorrectTile2(num);
				num2 = this.CorrectTile2(num2);
			}
			try
			{
				int num3 = 8;
				switch (myType)
				{
				case borderType.None:
					if (tk2dTileMap.GetTile(num, num2, num3) != -1)
					{
						tk2dTileMap.SetTile(num, num2, num3, -1);
					}
					break;
				case borderType.All:
					tk2dTileMap.SetTile(num, num2, num3, 42 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.M:
					tk2dTileMap.SetTile(num, num2, num3, 43 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.E:
					tk2dTileMap.SetTile(num, num2, num3, 44 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				case borderType.W:
					tk2dTileMap.SetTile(num, num2, num3, 45 + array[x, y - 1].wallMaterialOffsetTop);
					break;
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new string[]
				{
					"setWallBorderS Fail ",
					x.ToString(),
					", ",
					y.ToString(),
					" - ",
					myType.ToString()
				}));
			}
		}
	}

	public void SetupFloorTile(int x, int y, int layerNum)
	{
		int num = x;
		int num2 = y;
		TileData[,] array = this.tileArray;
		if (this.gc.streamingWorld && this.lastStreamingTileArray != null)
		{
			array = this.lastStreamingTileArray.tileArray;
			num = this.CorrectTile(x);
			num2 = this.CorrectTile(y);
			this.GetEdgeMaps(x, y, this.lastStreamingTileArray.streamingTileMaps, this.lastStreamingTileArray);
			if (this.curNoArray)
			{
				return;
			}
			array = this.curMyTileArray;
			this.myTileArrayOrig = this.curMyTileArray;
			this.lastStreamingTileArray2 = this.curMyStreamingTileArray;
		}
		if (array[num, num2].organic && layerNum == 4)
		{
			int num3 = 0;
			if (array[num, num2 + 1].organic)
			{
				num3++;
			}
			if (array[num - 1, num2].organic)
			{
				num3 += 2;
			}
			if (array[num, num2 - 1].organic)
			{
				num3 += 4;
			}
			if (array[num + 1, num2].organic)
			{
				num3 += 8;
			}
			this.setFloor(num, num2, num3, layerNum);
			this.lastStreamingTileArray2 = null;
			return;
		}
		this.origX = num;
		this.origY = num2;
		if (this.FloorExist(num + 1, num2 + 1, tileExistType.SameType, layerNum) && this.FloorExist(num + 1, num2, tileExistType.SameType, layerNum) && this.FloorExist(num + 1, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num - 1, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num - 1, num2, tileExistType.SameType, layerNum) && this.FloorExist(num - 1, num2 + 1, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 + 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 1, layerNum);
		}
		else if (!this.FloorExist(num + 1, num2 + 1, tileExistType.SameType, layerNum) && !this.FloorExist(num + 1, num2, tileExistType.SameType, layerNum) && !this.FloorExist(num, num2 + 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 10, layerNum);
		}
		else if (!this.FloorExist(num - 1, num2, tileExistType.SameType, layerNum) && !this.FloorExist(num - 1, num2 + 1, tileExistType.SameType, layerNum) && !this.FloorExist(num, num2 + 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 11, layerNum);
		}
		else if (!this.FloorExist(num + 1, num2, tileExistType.SameType, layerNum) && !this.FloorExist(num + 1, num2 - 1, tileExistType.SameType, layerNum) && !this.FloorExist(num, num2 - 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 12, layerNum);
		}
		else if (!this.FloorExist(num, num2 - 1, tileExistType.SameType, layerNum) && !this.FloorExist(num - 1, num2 - 1, tileExistType.SameType, layerNum) && !this.FloorExist(num - 1, num2, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 13, layerNum);
		}
		else if (!this.FloorExist(num + 1, num2 + 1, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num - 1, num2, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 + 1, tileExistType.SameType, layerNum) && this.FloorExist(num + 1, num2, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 6, layerNum);
		}
		else if (!this.FloorExist(num - 1, num2 + 1, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num - 1, num2, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 + 1, tileExistType.SameType, layerNum) && this.FloorExist(num + 1, num2, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 7, layerNum);
		}
		else if (!this.FloorExist(num + 1, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num - 1, num2, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 + 1, tileExistType.SameType, layerNum) && this.FloorExist(num + 1, num2, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 8, layerNum);
		}
		else if (!this.FloorExist(num - 1, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 - 1, tileExistType.SameType, layerNum) && this.FloorExist(num - 1, num2, tileExistType.SameType, layerNum) && this.FloorExist(num, num2 + 1, tileExistType.SameType, layerNum) && this.FloorExist(num + 1, num2, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 9, layerNum);
		}
		else if (!this.FloorExist(num, num2 + 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 2, layerNum);
		}
		else if (!this.FloorExist(num, num2 - 1, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 3, layerNum);
		}
		else if (!this.FloorExist(num + 1, num2, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 4, layerNum);
		}
		else if (!this.FloorExist(num - 1, num2, tileExistType.SameType, layerNum))
		{
			this.setFloor(num, num2, 5, layerNum);
		}
		this.lastStreamingTileArray2 = null;
	}

	public bool isWallFront(int x, int y)
	{
		int wallMaterialOffset = this.tileArray[x, y].wallMaterialOffset;
		int wallTileBeforeOffsetTop = this.tileArray[x, y + 1].wallTileBeforeOffsetTop;
		return (wallTileBeforeOffsetTop >= wallMaterialOffset && wallTileBeforeOffsetTop <= 19 + wallMaterialOffset) || wallTileBeforeOffsetTop == 36 + wallMaterialOffset || wallTileBeforeOffsetTop == 37 + wallMaterialOffset || wallTileBeforeOffsetTop == 40 + wallMaterialOffset || wallTileBeforeOffsetTop == 41 + wallMaterialOffset || wallTileBeforeOffsetTop == 42 + wallMaterialOffset || wallTileBeforeOffsetTop == 43 + wallMaterialOffset || (wallTileBeforeOffsetTop >= 45 + wallMaterialOffset && wallTileBeforeOffsetTop <= 61 + wallMaterialOffset);
	}

	public void SetWallNearFrontY(int x, int y)
	{
		TileData[,] array = this.tileArray;
		TileData tileData;
		if (this.gc.streamingWorld)
		{
			StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
			StreamingTileArray streamingTileArray = streamingTilemaps.streamingTileArray;
			if (this.curStreamingTileArray != null)
			{
				streamingTileArray = this.curStreamingTileArray;
				streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				streamingTileArray = this.lastStreamingTileArray2;
				streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray != null)
			{
				streamingTileArray = this.lastStreamingTileArray;
				streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
			}
			this.GetEdgeMaps(x, y - 1, streamingTilemaps, streamingTileArray);
			array = this.curMyTileArray;
			if (this.curNoArray)
			{
				return;
			}
			if (y - 1 == -1)
			{
				tileData = this.curMyTileArray[x, 15];
			}
			else
			{
				tileData = this.curMyTileArray[x, y - 1];
			}
		}
		else
		{
			tileData = array[x, Mathf.Clamp(y - 1, 0, 999)];
		}
		this.fewerWallExistStreamChecks = true;
		if (this.WallExist(tileData) && tileData.wallSize.x != 0f)
		{
			Vector2 wallSize = tileData.wallSize;
			Vector2 wallOffset = tileData.wallOffset;
			TileData tileData2 = null;
			TileData[,] array2 = this.tileArray;
			if (this.gc.streamingWorld)
			{
				StreamingTilemaps streamingTilemaps2 = this.gc.streamingWorldController.curStreamingTilemaps;
				StreamingTileArray streamingTileArray2 = streamingTilemaps2.streamingTileArray;
				if (this.curStreamingTileArray != null)
				{
					streamingTileArray2 = this.curStreamingTileArray;
					streamingTilemaps2 = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTileArray2 = this.lastStreamingTileArray2;
					streamingTilemaps2 = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTileArray2 = this.lastStreamingTileArray;
					streamingTilemaps2 = this.lastStreamingTileArray.streamingTileMaps;
				}
				this.GetEdgeMaps(x, y - 2, streamingTilemaps2, streamingTileArray2);
				array2 = this.curMyTileArray;
				if (!this.curNoArray)
				{
					if (y - 2 == -1)
					{
						tileData2 = this.curMyTileArray[x, 15];
					}
					else if (y - 2 == -2)
					{
						tileData2 = this.curMyTileArray[x, 14];
					}
					else
					{
						tileData2 = this.curMyTileArray[x, y - 2];
					}
				}
			}
			else
			{
				tileData2 = array2[x, Mathf.Clamp(y - 2, 0, 999)];
			}
			bool flag = false;
			if (!this.curNoArray && this.WallExist(tileData2) && tileData2.wallSize.x != 0f)
			{
				flag = true;
			}
			if (this.gc.streamingWorld)
			{
				StreamingTilemaps streamingTilemaps3 = this.gc.streamingWorldController.curStreamingTilemaps;
				StreamingTileArray streamingTileArray3 = streamingTilemaps3.streamingTileArray;
				if (this.curStreamingTileArray != null)
				{
					streamingTileArray3 = this.curStreamingTileArray;
					streamingTilemaps3 = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTileArray3 = this.lastStreamingTileArray2;
					streamingTilemaps3 = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTileArray3 = this.lastStreamingTileArray;
					streamingTilemaps3 = this.lastStreamingTileArray.streamingTileMaps;
				}
				this.GetEdgeMaps(x, y - 3, streamingTilemaps3, streamingTileArray3);
				if (!this.curNoArray)
				{
					if (y - 3 == -1)
					{
						tileData2 = this.curMyTileArray[x, 15];
					}
					else if (y - 3 == -2)
					{
						tileData2 = this.curMyTileArray[x, 14];
					}
					else if (y - 3 == -3)
					{
						tileData2 = this.curMyTileArray[x, 13];
					}
					else
					{
						tileData2 = this.curMyTileArray[x, y - 3];
					}
				}
			}
			else
			{
				tileData2 = array2[x, Mathf.Clamp(y - 3, 0, 999)];
			}
			bool flag2 = false;
			if (!this.curNoArray && this.WallExist(tileData2) && tileData2.wallSize.x != 0f)
			{
				flag2 = true;
			}
			if (y > 3)
			{
				if (array2[x, Mathf.Clamp(y - 2, 0, 999)].wallMaterial == wallMaterialType.Door)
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
			if (this.gc.streamingWorld)
			{
				try
				{
					if (tileData.wallSize != tileData.wallCollider.size)
					{
						this.gc.poolsScene.ChangeWallSize(tileData.wallCollider, wallSize, wallOffset);
					}
				}
				catch
				{
				}
			}
		}
		this.fewerWallExistStreamChecks = false;
	}

	public void SetWallNearFrontY2(int x, int y)
	{
		TileData[,] array = this.tileArray;
		TileData tileData;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
			StreamingTileArray streamingTileArray = streamingTilemaps.streamingTileArray;
			if (this.curStreamingTileArray != null)
			{
				streamingTileArray = this.curStreamingTileArray;
				streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				streamingTileArray = this.lastStreamingTileArray2;
				streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray != null)
			{
				streamingTileArray = this.lastStreamingTileArray;
				streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
			}
			this.GetEdgeMaps(x, y + 1, streamingTilemaps, streamingTileArray);
			if (this.curNoArray)
			{
				return;
			}
			array = this.curMyTileArray;
			if (y + 1 == 16)
			{
				tileData = array[x, 0];
			}
			else
			{
				tileData = array[x, y + 1];
			}
		}
		else
		{
			tileData = this.tileArray[x, Mathf.Clamp(y + 1, 0, 160)];
		}
		TileData tileData2 = array[x, y];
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

	public void DetermineDoorLightObstacle(ObjectReal myObjectReal)
	{
		int num = (int)((myObjectReal.tr.position.x + 0.32f) / 0.64f);
		int num2 = (int)((myObjectReal.tr.position.y + 0.32f) / 0.64f);
		if (myObjectReal.tr.position.x < 0f)
		{
			num--;
		}
		if (myObjectReal.tr.position.y < 0f)
		{
			num2--;
		}
		this.GetTileArray(num, num2);
		num = this.CorrectTile(num);
		num2 = this.CorrectTile(num2);
		this.GetEdgeMaps(num, num2, this.curStreamingTileArray.streamingTileMaps, this.curStreamingTileArray);
		StreamingTileArray streamingTileArray = this.curMyStreamingTileArray;
		this.DetermineDoorLightObstacle(num, num2 - 1, streamingTileArray);
	}

	public void DetermineDoorLightObstacle(int x, int y, StreamingTileArray myTileArray)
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
		float num = 0f;
		float num2 = 0f;
		if (this.gc.streamingWorld)
		{
			num = myTileArray.pos.x * 10.24f;
			num2 = myTileArray.pos.y * 10.24f;
		}
		int num3 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f + num, (float)(y + 1) * 0.64f + num2), this.hitsAlloc);
		for (int i = 0; i < num3; i++)
		{
			if (this.hitsAlloc[i].CompareTag("Wall"))
			{
				flag = true;
			}
		}
		if (this.GetTileData(new Vector3((float)x * 0.64f + num, (float)(y + 1) * 0.64f + num2, 0f)).wallMaterial != wallMaterialType.None)
		{
			flag = true;
		}
		num3 = Physics2D.OverlapPointNonAlloc(new Vector2((float)(x + 1) * 0.64f + num, (float)y * 0.64f + num2), this.hitsAlloc);
		for (int j = 0; j < num3; j++)
		{
			if (this.hitsAlloc[j].CompareTag("Wall"))
			{
				flag2 = true;
			}
		}
		if (this.GetTileData(new Vector2((float)(x + 1) * 0.64f + num, (float)y * 0.64f + num2)).wallMaterial != wallMaterialType.None)
		{
			flag2 = true;
		}
		num3 = Physics2D.OverlapPointNonAlloc(new Vector2((float)(x - 1) * 0.64f + num, (float)y * 0.64f + num2), this.hitsAlloc);
		for (int k = 0; k < num3; k++)
		{
			if (this.hitsAlloc[k].CompareTag("Wall"))
			{
				flag3 = true;
			}
		}
		if (this.GetTileData(new Vector2((float)(x - 1) * 0.64f + num, (float)y * 0.64f + num2)).wallMaterial != wallMaterialType.None)
		{
			flag3 = true;
		}
		if (flag && !flag2 && !flag3)
		{
			num3 = Physics2D.OverlapPointNonAlloc(new Vector2((float)x * 0.64f + num, (float)y * 0.64f + num2), this.hitsAlloc);
			for (int l = 0; l < num3; l++)
			{
				Collider2D collider2D = this.hitsAlloc[l];
				if (collider2D.CompareTag("Wall"))
				{
					try
					{
						SpriteRenderer component = collider2D.transform.Find("LightObstacle").GetComponent<SpriteRenderer>();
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
		int num = x;
		int num2 = y;
		TileData[,] array = this.tileArray;
		this.myTileArrayOrig = this.tileArray;
		TileData[,] array2 = this.tileArray;
		TileData[,] array3 = this.tileArray;
		TileData tileData = null;
		StreamingTileArray streamingTileArray = null;
		StreamingTileArray streamingTileArray2 = null;
		bool flag = false;
		if (this.gc.streamingWorld)
		{
			StreamingTileArray streamingTileArray3 = this.gc.streamingWorldController.curStreamingTilemaps.streamingTileArray;
			if (this.lastStreamingTileArray != null)
			{
				array = this.lastStreamingTileArray.tileArray;
				this.myTileArrayOrig = this.lastStreamingTileArray.tileArray;
				TileData[,] array4 = this.lastStreamingTileArray.tileArray;
				TileData[,] array5 = this.lastStreamingTileArray.tileArray;
				num = this.CorrectTile(x);
				num2 = this.CorrectTile(y);
				this.GetEdgeMaps(x, y, this.lastStreamingTileArray.streamingTileMaps, this.lastStreamingTileArray);
				if (this.curNoArray)
				{
					return;
				}
				array = this.curMyTileArray;
				this.myTileArrayOrig = this.curMyTileArray;
				streamingTileArray2 = this.curMyStreamingTileArray;
				this.origX = num;
				this.origY = num2;
			}
		}
		for (int i = 0; i < this.gc.streamingWorldController.tileArrays.Count; i++)
		{
			if (this.gc.streamingWorldController.tileArrays[i].tileArray == array)
			{
				this.lastStreamingTileArray2 = this.gc.streamingWorldController.tileArrays[i];
				bool streamingWorld = this.gc.streamingWorld;
			}
		}
		TileData tileData2 = array[num, num2];
		if (doChange && (this.endOfFrameBuild || this.buildNow))
		{
			if (!this.endOfFrameSetupTiles.Contains(tileData2))
			{
				this.endOfFrameSetupTiles.Add(tileData2);
			}
			if (this.gc.streamingWorld)
			{
				if (this.lastStreamingTileArray != null && !this.endOfFrameSetupTileArrays.Contains(this.lastStreamingTileArray))
				{
					this.endOfFrameSetupTileArrays.Add(this.lastStreamingTileArray);
				}
				if (this.lastStreamingTileArray2 != null && !this.endOfFrameSetupTileArrays.Contains(this.lastStreamingTileArray2))
				{
					this.endOfFrameSetupTileArrays.Add(this.lastStreamingTileArray2);
				}
				if (this.lastStreamingTileArray3 != null && !this.endOfFrameSetupTileArrays.Contains(this.lastStreamingTileArray3))
				{
					this.endOfFrameSetupTileArrays.Add(this.lastStreamingTileArray3);
				}
			}
		}
		if (this.gc.streamingWorld)
		{
			streamingTileArray = this.curStreamingTileArray;
			this.curStreamingTileArray = this.curMyStreamingTileArray;
			array = this.curStreamingTileArray.tileArray;
		}
		if (!doChange || this.WallExist(num, num2, tileExistType.Shadow))
		{
			wallMaterialType wallMaterial = tileData2.wallMaterial;
			if (wallMaterial != wallMaterialType.Door && wallMaterial != wallMaterialType.Window)
			{
				this.tileLogic.SetupWalls(num, num2);
			}
			if (tileData2.isNearDoor > 0)
			{
				this.tileLogic.setupWallNearDoor(num, num2, tileData2.isNearDoor);
			}
			this.tileArray = array;
			this.tileLogic.SetupShadows(num, num2);
			if (wallMaterial == wallMaterialType.Door || wallMaterial == wallMaterialType.Window)
			{
				float num3 = 0f;
				float num4 = 0f;
				if (this.gc.streamingWorld)
				{
					num3 = this.curMyStreamingTileArray.pos.x * 10.24f;
					num4 = this.curMyStreamingTileArray.pos.y * 10.24f;
				}
				int num5 = Physics2D.OverlapPointNonAlloc(new Vector2((float)num * 0.64f + num3, (float)num2 * 0.64f + num4), this.hitsAlloc);
				for (int j = 0; j < num5; j++)
				{
					Collider2D collider2D = this.hitsAlloc[j];
					if (collider2D.CompareTag("ObjectReal"))
					{
						if (collider2D.GetComponent<ObjectReal>().direction == "W")
						{
							this.setShadow(num, num2, 26);
						}
						else if (collider2D.GetComponent<ObjectReal>().direction == "E")
						{
							this.setShadow(num, num2, 26);
						}
					}
				}
			}
		}
		if (this.gc.streamingWorld)
		{
			this.curStreamingTileArray = streamingTileArray;
			array = this.myTileArrayOrig;
		}
		int wallMaterialOffset = tileData2.wallMaterialOffset;
		bool flag2 = false;
		bool flag3 = false;
		tk2dTileMap tk2dTileMap = this.tilemapWalls;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			if (this.lastStreamingTileArray != null)
			{
				array = this.lastStreamingTileArray.tileArray;
			}
			else
			{
				array = this.gc.streamingWorldController.curStreamingTilemaps.streamingTileArray.tileArray;
			}
			StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
			StreamingTileArray streamingTileArray4 = streamingTilemaps.streamingTileArray;
			if (this.curStreamingTileArray != null)
			{
				streamingTileArray4 = this.curStreamingTileArray;
				streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray3 != null)
			{
				streamingTileArray4 = this.lastStreamingTileArray3;
				streamingTilemaps = this.lastStreamingTileArray3.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				streamingTileArray4 = this.lastStreamingTileArray2;
				streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray != null)
			{
				streamingTileArray4 = this.lastStreamingTileArray;
				streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
			}
			num = this.CorrectTile(x);
			num2 = this.CorrectTile(y);
			this.GetEdgeMaps(x, y, streamingTilemaps, streamingTileArray4);
			if (!this.curNoArray)
			{
				array = this.curMyTileArray;
			}
			tk2dTileMap = this.curMyStreamingTileArray.streamingTileMaps.tilemapWalls;
			this.GetEdgeMaps(x, y + 1, streamingTilemaps, streamingTileArray4);
			if (!this.curNoArray)
			{
				try
				{
					if (num2 + 1 == 16)
					{
						tileData = this.curTileArrayUnreachable[num, 0];
					}
					else
					{
						tileData = this.curTileArrayUnreachable[num, num2 + 1];
					}
					goto IL_0564;
				}
				catch
				{
					tileData = array[x, y + 1];
					goto IL_0564;
				}
			}
			flag = true;
			IL_0564:
			flag3 = streamingTilemaps.chunk.streamingLoaded2;
		}
		else if (y != 159)
		{
			tileData = array[x, y + 1];
		}
		int tile = tk2dTileMap.GetTile(num, num2, 0);
		if (!this.gc.streamingWorld)
		{
			flag3 = true;
		}
		if ((y != 159 || this.gc.streamingWorld) && !flag && tileData.wallTileBeforeOffsetTop == 29 && x != -1 && y != -1)
		{
			flag2 = true;
			try
			{
				this.myTileArrayOrig[x, y];
			}
			catch
			{
				flag2 = false;
			}
		}
		if (this.justSettingUpWindow)
		{
			return;
		}
		if ((tile <= 7 + wallMaterialOffset && tile >= wallMaterialOffset) || tile == 20 || tile == 21 || tile == 24 || tile == 25 || tile == 28)
		{
			if (tileData2.wallSide == wallSideType.Front)
			{
				if (this.justSetWallTop)
				{
					TileData tileData3 = array[num, num2];
					if (this.WallExist(tileData3) && tileData3.wallSize.x != 0f)
					{
						Vector2 wallSize = tileData3.wallSize;
						Vector2 wallOffset = tileData3.wallOffset;
						if (tileData2.isNearWindowS > 0)
						{
							wallSize = new Vector2(0.4f, 0.48f);
							wallOffset = new Vector2(0f, 0.32f);
						}
						tileData3.wallSize = wallSize;
						tileData3.wallOffset = wallOffset;
						if (this.gc.streamingWorld)
						{
							try
							{
								if (tileData3.wallSize != tileData3.wallCollider.size)
								{
									this.gc.poolsScene.ChangeWallSize(tileData3.wallCollider, wallSize, wallOffset);
								}
							}
							catch
							{
							}
						}
						this.SetWallNearFrontY(num, num2);
					}
				}
			}
			else
			{
				if (tileData2.wallSide == wallSideType.Top)
				{
					TileData tileData4 = array[num, num2];
					if (this.WallExist(tileData4) && tileData4.wallSize.x != 0f)
					{
						tileData4.wallSize = Vector2.zero;
						tileData4.wallOffset = Vector2.zero;
					}
				}
				GameObject wallNormalFrontPrefab = this.loadLevel.wallNormalFrontPrefab;
				if (this.noLightColliders)
				{
					GameObject wallNormalNoLightPrefab = this.loadLevel.wallNormalNoLightPrefab;
					if (tileData2.wallMaterial == wallMaterialType.None)
					{
						GameObject wallNormalFrontNoLightPrefab = this.loadLevel.wallNormalFrontNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Normal)
					{
						GameObject wallNormalFrontNoLightPrefab2 = this.loadLevel.wallNormalFrontNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Wood)
					{
						GameObject wallWoodFrontNoLightPrefab = this.loadLevel.wallWoodFrontNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Border)
					{
						GameObject wallBorderFrontNoLightPrefab = this.loadLevel.wallBorderFrontNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Steel)
					{
						GameObject wallSteelFrontNoLightPrefab = this.loadLevel.wallSteelFrontNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Glass)
					{
						GameObject wallGlassFrontNoLightPrefab = this.loadLevel.wallGlassFrontNoLightPrefab;
					}
				}
				else if (tileData2.wallMaterial == wallMaterialType.None)
				{
					GameObject wallNormalFrontPrefab2 = this.loadLevel.wallNormalFrontPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Normal)
				{
					GameObject wallNormalFrontPrefab3 = this.loadLevel.wallNormalFrontPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Wood)
				{
					GameObject wallWoodFrontPrefab = this.loadLevel.wallWoodFrontPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Border)
				{
					GameObject wallBorderFrontPrefab = this.loadLevel.wallBorderFrontPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Steel)
				{
					GameObject wallSteelFrontPrefab = this.loadLevel.wallSteelFrontPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Glass)
				{
					GameObject wallGlassFrontPrefab = this.loadLevel.wallGlassFrontPrefab;
				}
				Vector3 tilePosition = tk2dTileMap.GetTilePosition(num, num2);
				new Vector2(tilePosition.x + 0.32f, tilePosition.y + 0.32f);
				tileData2.wallSize = new Vector2(0.641f, 0.44f);
				tileData2.wallOffset = new Vector2(0f, 0.1f);
				tileData2.posX = num;
				tileData2.posY = num2;
				tileData2.wallSide = wallSideType.Front;
				if (this.justSetWallTop)
				{
					TileData tileData5 = array[num, num2];
					Vector2 wallSize2 = tileData5.wallSize;
					Vector2 wallOffset2 = tileData5.wallOffset;
					if (tileData2.isNearWindowS > 0)
					{
						wallSize2 = new Vector2(0.4f, 0.48f);
						wallOffset2 = new Vector2(0f, 0.32f);
					}
					tileData5.wallSize = wallSize2;
					tileData5.wallOffset = wallOffset2;
					if (this.gc.streamingWorld)
					{
						try
						{
							if (tileData5.wallSize != tileData5.wallCollider.size)
							{
								this.gc.poolsScene.ChangeWallSize(tileData5.wallCollider, wallSize2, wallOffset2);
							}
						}
						catch
						{
						}
					}
					this.SetWallNearFrontY(num, num2);
				}
			}
		}
		else if (flag2)
		{
			if (this.gc.streamingWorld)
			{
				TileData tileData6 = this.myTileArrayOrig[x, y];
				if (tileData6.wallCollider != null)
				{
					for (int k = 0; k < this.gc.streamingWorldController.chunksLoaded.Count; k++)
					{
						if (this.gc.streamingWorldController.chunksLoaded[k].chunkID == tileData2.chunkID)
						{
							this.gc.streamingWorldController.chunksLoaded[k].wallsListReal.Remove(tileData6.wallCollider.gameObject);
						}
					}
					this.gc.poolsScene.ResetWall(tileData6.wallCollider.gameObject, tileData6);
					tileData6.wallColliderUnreachable = tileData6.wallCollider;
					tileData6.wallCollider = null;
				}
			}
		}
		else if (tk2dTileMap.GetTile(num, num2, 0) != -1)
		{
			if (tileData2.wallSide == wallSideType.Top)
			{
				if (this.justSetWallTop)
				{
					TileData tileData7 = array[num, num2];
					float num6 = 0f;
					float num7 = 0f;
					if (this.gc.streamingWorld)
					{
						num6 = this.curMyStreamingTileArray.pos.x * 10.24f;
						num7 = this.curMyStreamingTileArray.pos.y * 10.24f;
					}
					Physics2D.OverlapPointNonAlloc(new Vector2((float)num * 0.64f + num6, (float)num2 * 0.64f + num7), this.hitsAlloc);
					if (this.WallExist(tileData7) && tileData7.wallSize.x != 0f)
					{
						Vector2 wallSize3 = tileData7.wallSize;
						Vector2 wallOffset3 = tileData7.wallOffset;
						wallSize3 = new Vector2(0.641f, 0.72f);
						wallOffset3 = new Vector2(0f, 0.04f);
						tileData7.wallSize = wallSize3;
						tileData7.wallOffset = wallOffset3;
						if (this.gc.streamingWorld)
						{
							try
							{
								if (this.gc.streamingWorld && tileData7.wallColliderUnreachable != null)
								{
									tileData7.wallColliderUnreachable.gameObject.SetActive(true);
									tileData7.wallColliderUnreachable = null;
								}
								if (tileData7.wallSize != tileData7.wallCollider.size)
								{
									this.gc.poolsScene.ChangeWallSize(tileData7.wallCollider, wallSize3, wallOffset3);
								}
							}
							catch
							{
							}
						}
						this.SetWallNearFrontY2(num, num2);
						if (!this.gc.loadComplete || !flag3 || this.settingDoorFirstTime)
						{
							this.DetermineDoorLightObstacle(this.origX, this.origY, streamingTileArray2);
						}
					}
				}
			}
			else
			{
				if (tileData2.wallSide == wallSideType.Front)
				{
					TileData tileData8 = array[num, num2];
					if (this.WallExist(tileData8) && tileData8.wallSize.x != 0f)
					{
						tileData8.wallSize = Vector2.zero;
						tileData8.wallOffset = Vector2.zero;
					}
				}
				GameObject wallNormalPrefab = this.loadLevel.wallNormalPrefab;
				if (this.noLightColliders)
				{
					GameObject wallNormalNoLightPrefab2 = this.loadLevel.wallNormalNoLightPrefab;
					if (tileData2.wallMaterial == wallMaterialType.None)
					{
						GameObject wallNormalNoLightPrefab3 = this.loadLevel.wallNormalNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Normal)
					{
						GameObject wallNormalNoLightPrefab4 = this.loadLevel.wallNormalNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Wood)
					{
						GameObject wallWoodNoLightPrefab = this.loadLevel.wallWoodNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Border)
					{
						GameObject wallBorderNoLightPrefab = this.loadLevel.wallBorderNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Steel)
					{
						GameObject wallSteelNoLightPrefab = this.loadLevel.wallSteelNoLightPrefab;
					}
					else if (tileData2.wallMaterial == wallMaterialType.Glass)
					{
						GameObject wallGlassNoLightPrefab = this.loadLevel.wallGlassNoLightPrefab;
					}
				}
				else if (tileData2.wallMaterial == wallMaterialType.None)
				{
					GameObject wallNormalPrefab2 = this.loadLevel.wallNormalPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Normal)
				{
					GameObject wallNormalPrefab3 = this.loadLevel.wallNormalPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Wood)
				{
					GameObject wallWoodPrefab = this.loadLevel.wallWoodPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Border)
				{
					GameObject wallBorderPrefab = this.loadLevel.wallBorderPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Steel)
				{
					GameObject wallSteelPrefab = this.loadLevel.wallSteelPrefab;
				}
				else if (tileData2.wallMaterial == wallMaterialType.Glass)
				{
					GameObject wallGlassPrefab = this.loadLevel.wallGlassPrefab;
				}
				Vector2 vector = tk2dTileMap.GetTilePosition(num, num2);
				new Vector2(vector.x + 0.32f, vector.y + 0.32f);
				tileData2.wallSize = new Vector2(0.641f, 0.64f);
				tileData2.wallOffset = Vector2.zero;
				tileData2.posX = num;
				tileData2.posY = num2;
				tileData2.wallSide = wallSideType.Top;
				if (this.justSetWallTop)
				{
					TileData tileData9 = array[num, num2];
					Vector2 wallSize4 = tileData9.wallSize;
					Vector2 wallOffset4 = tileData9.wallOffset;
					wallSize4 = new Vector2(0.641f, 0.72f);
					wallOffset4 = new Vector2(0f, 0.04f);
					tileData9.wallSize = wallSize4;
					tileData9.wallOffset = wallOffset4;
					if (this.gc.streamingWorld)
					{
						try
						{
							if (tileData9.wallSize != tileData9.wallCollider.size)
							{
								this.gc.poolsScene.ChangeWallSize(tileData9.wallCollider, wallSize4, wallOffset4);
							}
						}
						catch
						{
						}
					}
					this.SetWallNearFrontY2(num, num2);
				}
			}
		}
		TileData tileData10 = array[num, num2];
		if (this.WallExist(tileData10) && tileData10.wallSize.x != 0f)
		{
			this.SetWallSizeX(num, num2, array);
		}
		int num8 = array[num, num2].wallTileBeforeOffset;
		if (!this.WallExist(num, num2))
		{
			num8 = 0;
		}
		if (num8 == 13)
		{
			this.setWallTopSameY(num, num2, 8);
		}
		else if (num8 == 14)
		{
			this.setWallTopSameY(num, num2, 10);
		}
		else if (num8 == 15)
		{
			this.setWallTopSameY(num, num2, 11);
		}
		else if (num8 == 22)
		{
			this.setWallTopSameY(num, num2, 10);
		}
		else if (num8 == 23)
		{
			this.setWallTopSameY(num, num2, 11);
		}
		else if (num8 == 26)
		{
			this.setWallTopSameY(num, num2, 11);
		}
		else if (num8 == 27)
		{
			this.setWallTopSameY(num, num2, 10);
		}
		this.lastStreamingTileArray2 = null;
		this.justSetWallTop = false;
	}

	public void SetWallSizeX(int x, int y, TileData[,] myTileArray)
	{
		try
		{
			int wallTileBeforeOffset = myTileArray[x, y].wallTileBeforeOffset;
			TileData tileData = myTileArray[x, y];
			TileData tileData2 = null;
			TileData tileData3 = null;
			bool flag = true;
			bool flag2 = true;
			if (this.gc.streamingWorld && this.gc.loadComplete)
			{
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				StreamingTileArray streamingTileArray = streamingTilemaps.streamingTileArray;
				if (this.curStreamingTileArray != null)
				{
					streamingTileArray = this.curStreamingTileArray;
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTileArray = this.lastStreamingTileArray2;
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTileArray = this.lastStreamingTileArray;
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				this.GetEdgeMaps(x + 1, y, streamingTilemaps, streamingTileArray);
				if (!this.curNoArray)
				{
					if (x + 1 == 16)
					{
						tileData2 = this.curMyTileArray[0, y];
					}
					else
					{
						tileData2 = this.curMyTileArray[x + 1, y];
					}
				}
				else
				{
					flag = false;
				}
				streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				streamingTileArray = streamingTilemaps.streamingTileArray;
				this.GetEdgeMaps(x - 1, y, streamingTilemaps, streamingTileArray);
				if (!this.curNoArray)
				{
					if (x - 1 == -1)
					{
						tileData3 = this.curMyTileArray[15, y];
					}
					else
					{
						tileData3 = this.curMyTileArray[x - 1, y];
					}
				}
				else
				{
					flag2 = false;
				}
			}
			else
			{
				tileData2 = this.tileArray[Mathf.Clamp(x + 1, 0, 159), y];
				tileData3 = this.tileArray[Mathf.Clamp(x - 1, 0, 159), y];
			}
			bool flag3 = false;
			bool flag4 = false;
			if (flag)
			{
				flag3 = tileData2.wallMaterial == wallMaterialType.Door || tileData2.wallMaterial == wallMaterialType.Window;
			}
			if (flag2)
			{
				flag4 = tileData3.wallMaterial == wallMaterialType.Door || tileData3.wallMaterial == wallMaterialType.Window;
			}
			Vector2 wallSize = tileData.wallSize;
			Vector2 wallOffset = tileData.wallOffset;
			if (wallTileBeforeOffset == 1 || (wallTileBeforeOffset == 2 && flag4) || (wallTileBeforeOffset == 3 && flag3) || wallTileBeforeOffset == 5 || wallTileBeforeOffset == 24 || wallTileBeforeOffset == 25 || wallTileBeforeOffset == 28 || wallTileBeforeOffset == 29 || wallTileBeforeOffset == 30 || wallTileBeforeOffset == 31 || wallTileBeforeOffset == 32 || wallTileBeforeOffset == 33 || wallTileBeforeOffset == 34 || wallTileBeforeOffset == 35)
			{
				wallSize = new Vector2(0.641f, wallSize.y);
				wallOffset = new Vector2(0f, wallOffset.y);
				tileData.wallSize = wallSize;
				tileData.wallOffset = wallOffset;
				if (this.gc.streamingWorld && tileData.wallCollider != null && tileData.wallSize != tileData.wallCollider.size)
				{
					this.gc.poolsScene.ChangeWallSize(tileData.wallCollider, wallSize, wallOffset);
				}
			}
			else if (wallTileBeforeOffset == 0 || wallTileBeforeOffset == 4 || wallTileBeforeOffset == 9 || wallTileBeforeOffset == 10 || wallTileBeforeOffset == 11 || wallTileBeforeOffset == 13 || wallTileBeforeOffset == 14 || wallTileBeforeOffset == 15 || wallTileBeforeOffset == 26 || wallTileBeforeOffset == 27)
			{
				wallSize = new Vector2(0.4f, wallSize.y);
				wallOffset = new Vector2(0f, wallOffset.y);
				tileData.wallSize = wallSize;
				tileData.wallOffset = wallOffset;
				if (this.gc.streamingWorld && tileData.wallCollider != null && tileData.wallSize != tileData.wallCollider.size)
				{
					this.gc.poolsScene.ChangeWallSize(tileData.wallCollider, wallSize, wallOffset);
				}
			}
			else if (wallTileBeforeOffset == 2 || wallTileBeforeOffset == 6 || wallTileBeforeOffset == 18 || wallTileBeforeOffset == 21 || wallTileBeforeOffset == 22)
			{
				wallSize = new Vector2(0.52f, wallSize.y);
				wallOffset = new Vector2(0.06f, wallOffset.y);
				tileData.wallSize = wallSize;
				tileData.wallOffset = wallOffset;
				if (this.gc.streamingWorld && tileData.wallCollider != null && tileData.wallSize != tileData.wallCollider.size)
				{
					this.gc.poolsScene.ChangeWallSize(tileData.wallCollider, wallSize, wallOffset);
				}
			}
			else if (wallTileBeforeOffset == 3 || wallTileBeforeOffset == 7 || wallTileBeforeOffset == 19 || wallTileBeforeOffset == 20 || wallTileBeforeOffset == 23)
			{
				wallSize = new Vector2(0.52f, wallSize.y);
				wallOffset = new Vector2(-0.06f, wallOffset.y);
				tileData.wallSize = wallSize;
				tileData.wallOffset = wallOffset;
				if (this.gc.streamingWorld && tileData.wallCollider != null && tileData.wallSize != tileData.wallCollider.size)
				{
					this.gc.poolsScene.ChangeWallSize(tileData.wallCollider, wallSize, wallOffset);
				}
			}
		}
		catch
		{
			Debug.LogError("Streaming ERR: SetWallSizeX");
		}
	}

	public void DestroyDoorsWindowsNearWalls(float x, float y, Agent lastHitByAgent)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		TileData[,] array = this.tileArray;
		bool flag;
		if (this.gc.streamingWorld)
		{
			if (x < 0f)
			{
				num--;
			}
			if (y < 0f)
			{
				num2--;
			}
			array = this.GetTileArray(num, num2);
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
			flag = this.curStreamingTileArray.chunk.streamingLoaded2;
			this.curStreamingTileArray = null;
		}
		else
		{
			flag = true;
		}
		if (this.gc.loadComplete && flag && array[num, num2].isNearDoorGeneral)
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
						break;
					}
					break;
				}
			}
		}
		if (this.gc.loadComplete && flag && array[num, num2].isNearAttachedObject)
		{
			List<ObjectReal> objectRealListWithDestroyed = this.gc.objectRealListWithDestroyed;
			for (int j = 0; j < objectRealListWithDestroyed.Count; j++)
			{
				ObjectReal objectReal2 = objectRealListWithDestroyed[j];
				if (objectReal2.attachedToWall && !objectReal2.destroyed && !objectReal2.destroying)
				{
					if (objectReal2.objectName == "Crusher")
					{
						if (Vector2.Distance(((Crusher)objectReal2).originalPosition, new Vector2(x, y)) < 1.28f)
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

	public void BuildFloorTileAtPosition(float x, float y, floorMaterialType floorMaterial)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		TileData[,] array = this.tileArray;
		tk2dTileMap tk2dTileMap = this.tilemapFloors;
		if (this.gc.streamingWorld)
		{
			if (x < 0f)
			{
				num--;
			}
			if (y < 0f)
			{
				num2--;
			}
			array = this.GetTileArray(num, num2);
			tk2dTileMap = this.lastStreamingTileArray.streamingTileMaps.tilemapFloors;
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
			this.curStreamingTileArray = null;
		}
		TileData tileData = this.gc.tileInfo.GetTileData(new Vector2(x, y));
		if (floorMaterial == floorMaterialType.Normal)
		{
			tk2dTileMap.SetTile(num, num2, 0, 1);
			array[num, num2].floorMaterialOffset = 110;
		}
		tileData.floorMaterial = floorMaterial;
		this.tileArray = array;
		this.playerBuildingFloor = true;
		this.SetupFloorTile(num, num2, 0);
		this.SetupFloorTile(num + 1, num2 + 1, 0);
		this.SetupFloorTile(num + 1, num2, 0);
		this.SetupFloorTile(num + 1, num2 - 1, 0);
		this.SetupFloorTile(num, num2 + 1, 0);
		this.SetupFloorTile(num, num2 - 1, 0);
		this.SetupFloorTile(num - 1, num2 + 1, 0);
		this.SetupFloorTile(num - 1, num2, 0);
		this.SetupFloorTile(num - 1, num2 - 1, 0);
		this.playerBuildingFloor = false;
		if (this.gc.streamingWorld)
		{
			for (int i = 0; i < this.endOfFrameSetupFloorTilemaps.Count; i++)
			{
				this.endOfFrameSetupFloorTilemaps[i].tilemapFloors.Build();
			}
		}
		else
		{
			tk2dTileMap.Build();
		}
		if (this.gc.streamingWorld)
		{
			this.gc.saveLoadStreaming.UpdateTileFloor(x, y, num, num2, false, floorMaterial);
		}
		this.endOfFrameSetupFloorTilemaps.Clear();
	}

	public void DestroyFloorTileAtPosition(float x, float y)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		TileData[,] array = this.tileArray;
		tk2dTileMap tk2dTileMap = this.tilemapFloors;
		if (this.gc.streamingWorld)
		{
			if (x < 0f)
			{
				num--;
			}
			if (y < 0f)
			{
				num2--;
			}
			array = this.GetTileArray(num, num2);
			tk2dTileMap = this.lastStreamingTileArray.streamingTileMaps.tilemapFloors;
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
			this.curStreamingTileArray = null;
		}
		TileData tileData = this.GetTileData(new Vector2(x, y));
		this.tilemapFloors.SetTile(tileData.posX, tileData.posY, 0, 0);
		this.tileArray[tileData.posX, tileData.posY].floorMaterialOffset = 0;
		tileData.floorMaterial = floorMaterialType.None;
		this.tileArray = array;
		this.playerBuildingFloor = true;
		this.SetupFloorTile(num, num2, 0);
		this.SetupFloorTile(num + 1, num2 + 1, 0);
		this.SetupFloorTile(num + 1, num2, 0);
		this.SetupFloorTile(num + 1, num2 - 1, 0);
		this.SetupFloorTile(num, num2 + 1, 0);
		this.SetupFloorTile(num, num2 - 1, 0);
		this.SetupFloorTile(num - 1, num2 + 1, 0);
		this.SetupFloorTile(num - 1, num2, 0);
		this.SetupFloorTile(num - 1, num2 - 1, 0);
		this.playerBuildingFloor = false;
		if (this.gc.streamingWorld)
		{
			for (int i = 0; i < this.endOfFrameSetupFloorTilemaps.Count; i++)
			{
				this.endOfFrameSetupFloorTilemaps[i].tilemapFloors.Build();
			}
		}
		else
		{
			tk2dTileMap.Build();
		}
		if (this.gc.streamingWorld)
		{
			this.gc.saveLoadStreaming.UpdateTileFloor(x, y, num, num2, true, floorMaterialType.None);
		}
		this.endOfFrameSetupFloorTilemaps.Clear();
	}

	public void BuildWallTileAtPosition(float x, float y, wallMaterialType wallMaterial)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		TileData[,] array = this.tileArray;
		tk2dTileMap tk2dTileMap = this.tilemapWalls;
		tk2dTileMap tk2dTileMap2 = this.tilemapWallTops;
		tk2dTileMap tk2dTileMap3 = this.tilemapShadows;
		if (this.gc.streamingWorld)
		{
			if (x < 0f)
			{
				num--;
			}
			if (y < 0f)
			{
				num2--;
			}
			this.GetTileArray(num, num2);
			tk2dTileMap = this.lastStreamingTileArray.streamingTileMaps.tilemapWalls;
			tk2dTileMap tk2dTileMap4 = this.lastStreamingTileArray.streamingTileMaps.tilemapWallTops;
			tk2dTileMap tk2dTileMap5 = this.lastStreamingTileArray.streamingTileMaps.tilemapShadows;
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
			this.curStreamingTileArray = null;
		}
		TileData tileData = this.GetTileData(new Vector2(x, y));
		if (wallMaterial == wallMaterialType.Normal)
		{
			tk2dTileMap.SetTile(tileData.posX, tileData.posY, 0, 0);
			tileData.wallMaterialOffset = 0;
			tileData.wallMaterialOffsetTop = 0;
		}
		tileData.wallMaterial = wallMaterial;
		this.buildNow = true;
		this.buildNow2 = true;
		this.SetupWallTile(num, num2, true);
		this.SetupWallTile(num + 1, num2, true);
		this.SetupWallTile(num - 1, num2, true);
		this.SetupWallTile(num, num2 + 1, true);
		this.SetupWallTile(num, num2 - 1, true);
		this.SetupWallTile(num + 1, num2 + 1, true);
		this.SetupWallTile(num + 1, num2 - 1, true);
		this.SetupWallTile(num - 1, num2 + 1, true);
		this.SetupWallTile(num - 1, num2 - 1, true);
		base.StartCoroutine(this.BuildAtEndOfFrame());
		base.StartCoroutine(this.BuildAtEndOfFrame2());
		if (this.gc.streamingWorld)
		{
			this.gc.saveLoadStreaming.UpdateTileWall(x, y, num, num2, false, wallMaterial);
		}
	}

	public void DestroyWallTileAtPosition(float x, float y, bool checkPrisonWallDown, Agent lastHitByAgent)
	{
		this.DestroyWallTileAtPosition(x, y, Vector3.zero, checkPrisonWallDown, lastHitByAgent, false, false, false, null, false);
	}

	public void DestroyWallTileAtPosition(float x, float y, bool checkPrisonWallDown, Agent lastHitByAgent, bool burntDown)
	{
		this.DestroyWallTileAtPosition(x, y, Vector3.zero, checkPrisonWallDown, lastHitByAgent, burntDown, false, false, null, false);
	}

	public void DestroyWallTileAtPosition(float x, float y, Vector3 objectPos, bool checkPrisonWallDown, Agent lastHitByAgent, bool burntDown, bool makeNoise, bool cameFromOtherPlayer, Agent agentBody, bool buildMode)
	{
		float num = 0f;
		int num2 = (int)((x + 0.32f) / 0.64f);
		int num3 = (int)((y + 0.32f) / 0.64f);
		TileData[,] array = this.tileArray;
		tk2dTileMap tk2dTileMap = this.tilemapWalls;
		tk2dTileMap tk2dTileMap2 = this.tilemapWallTops;
		tk2dTileMap tk2dTileMap3 = this.tilemapShadows;
		bool flag = false;
		if (this.gc.streamingWorld)
		{
			if (x < 0f)
			{
				num2--;
			}
			if (y < 0f)
			{
				num3--;
			}
			array = this.GetTileArray(num2, num3);
			this.lastStreamingTileArray3 = this.curStreamingTileArray;
			tk2dTileMap = this.lastStreamingTileArray.streamingTileMaps.tilemapWalls;
			tk2dTileMap2 = this.lastStreamingTileArray.streamingTileMaps.tilemapWallTops;
			tk2dTileMap3 = this.lastStreamingTileArray3.streamingTileMaps.tilemapShadows;
			num2 = this.CorrectTile(num2);
			num3 = this.CorrectTile(num3);
			flag = this.curStreamingTileArray.chunk.streamingLoaded2;
			this.curStreamingTileArray = null;
		}
		else
		{
			flag = true;
		}
		if (this.gc.loadComplete && flag)
		{
			num = 0.12f;
		}
		int wallMaterialOffset = array[num2, num3].wallMaterialOffset;
		if (this.gc.serverPlayer)
		{
			this.DestroyDoorsWindowsNearWalls(x, y, lastHitByAgent);
		}
		this.DestroyWallTile(num2, num3, checkPrisonWallDown, tk2dTileMap, tk2dTileMap2, tk2dTileMap3, array);
		GameObject gameObject = this.IsOverlapping(new Vector2(x, y + num), "Wall");
		foreach (ColliderInfo colliderInfo in this.gc.collidersList)
		{
			if (colliderInfo.go == gameObject)
			{
				this.gc.collidersList.Remove(colliderInfo);
				break;
			}
		}
		if (this.gc.streamingWorld && !this.clearingDoorWindowWalls)
		{
			this.gc.saveLoadStreaming.UpdateTileWall(x, y, num2, num3, true, wallMaterialType.None);
		}
		TileData tileData = array[num2, num3];
		if (tileData.arenaFloor && this.gc.loadComplete && flag && !this.clearingDoorWindowWalls && !buildMode)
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
			this.lastStreamingTileArray3 = null;
			return;
		}
		tileData.destroyedWall = true;
		if (this.gc.loadComplete && flag && !this.clearingDoorWindowWalls && !buildMode)
		{
			this.gc.spawnerMain.SpawnParticleEffect("WallDestroyed", new Vector2(x, y), 0f);
		}
		if (gameObject != null && this.gc.loadComplete && flag)
		{
			gameObject.GetComponent<GraphUpdateScene>().Apply();
		}
		if (gameObject != null)
		{
			if (this.gc.streamingWorld)
			{
				base.StartCoroutine(this.ResetWallLate(gameObject, tileData));
			}
			else
			{
				gameObject.SetActive(false);
			}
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
		string text = "";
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
		bool flag2 = false;
		if (this.gc.loadComplete && flag && !this.clearingDoorWindowWalls && gameObject != null && !buildMode)
		{
			objectPos = gameObject.transform.position;
			base.StartCoroutine(this.WallWreckage(objectPos, text, burntDown));
			flag2 = true;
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
		else if (this.gc.loadComplete && flag && !this.clearingDoorWindowWalls && gameObject == null && this.gc.multiplayerMode && !buildMode)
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
		if (this.gc.loadComplete && flag && !this.clearingDoorWindowWalls && !buildMode)
		{
			if (this.gc.multiplayerMode && (makeNoise && cameFromOtherPlayer) && agentBody != null)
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
		if (objectPos != Vector3.zero && !flag2 && flag && !this.clearingDoorWindowWalls && !buildMode)
		{
			base.StartCoroutine(this.WallWreckage(objectPos, text, burntDown));
		}
		if (this.gc.serverPlayer && this.gc.loadComplete && flag && !this.clearingDoorWindowWalls && !buildMode)
		{
			this.destroyedWalls.Add(new Vector2(x, y));
		}
		this.lastStreamingTileArray3 = null;
	}

	public IEnumerator ResetWallLate(GameObject myWall, TileData tileData)
	{
		tileData.wallJustDestroyed = true;
		myWall.SetActive(false);
		tileData.wallCollider = null;
		yield return null;
		if (!myWall.activeSelf)
		{
			for (int i = 0; i < this.gc.streamingWorldController.chunksLoaded.Count; i++)
			{
				if (this.gc.streamingWorldController.chunksLoaded[i].chunkID == tileData.chunkID)
				{
					this.gc.streamingWorldController.chunksLoaded[i].wallsListReal.Remove(myWall);
				}
			}
			this.gc.poolsScene.ResetWall(myWall, tileData);
		}
		tileData.wallJustDestroyed = false;
		yield break;
	}

	public IEnumerator WallWreckage(Vector3 otherPos, string wallType, bool burntDown)
	{
		yield return new WaitForSeconds(0.1f);
		if (this.gc.loadCompleteEarly)
		{
			string levelType = "";
			if (wallType == "WallCave" || wallType == "WallGlass" || wallType == "WallHedge")
			{
				levelType = "";
			}
			else if (this.gc.levelTheme == 0)
			{
				levelType = "";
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
			this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown).wallType = wallType;
			yield return new WaitForSeconds(0.1f);
			if (this.gc.loadCompleteEarly)
			{
				wreckage.LoadItemSprite(wallType + levelType + "Wreckage2");
				this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown).wallType = wallType;
				yield return new WaitForSeconds(0.1f);
				if (this.gc.loadCompleteEarly)
				{
					wreckage.LoadItemSprite(wallType + levelType + "Wreckage3");
					this.gc.spawnerMain.SpawnWreckage(otherPos, wreckage, null, null, burntDown).wallType = wallType;
				}
			}
			levelType = null;
			wreckage = null;
		}
		yield break;
	}

	public void DestroyWallTile(int x, int y, bool checkPrisonWallDown, tk2dTileMap myTilemapWalls, tk2dTileMap myTilemapWallTops, tk2dTileMap myTilemapShadows, TileData[,] myTileArray)
	{
		int num = x;
		int num2 = y;
		int num3 = x;
		int num4 = y;
		if (this.gc.streamingWorld)
		{
			num++;
			num2--;
			num3++;
			num4++;
		}
		if (myTilemapWalls.GetTile(x, y, 0) != -1)
		{
			myTilemapWalls.SetTile(x, y, 0, -1);
		}
		if (myTilemapWallTops.GetTile(num, num2 + 1, 0) != -1)
		{
			myTilemapWallTops.SetTile(num, num2 + 1, 0, -1);
		}
		if (this.dynamicWallTops)
		{
			if (myTilemapWallTops.GetTile(num, num2 + 1, 1) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 1, -1);
			}
			if (myTilemapWallTops.GetTile(num, num2 + 1, 2) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 2, -1);
			}
			if (myTilemapWallTops.GetTile(num, num2 + 1, 3) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 3, -1);
			}
			if (myTilemapWallTops.GetTile(num, num2 + 1, 4) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 4, -1);
			}
			if (myTilemapWallTops.GetTile(num, num2 + 1, 5) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 5, -1);
			}
			if (myTilemapWallTops.GetTile(num, num2 + 1, 6) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 6, -1);
			}
			if (myTilemapWallTops.GetTile(num, num2 + 1, 7) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 7, -1);
			}
			if (myTilemapWallTops.GetTile(num, num2 + 1, 8) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 8, -1);
			}
			if (myTilemapWallTops.GetTile(num, num2 + 1, 9) != -1)
			{
				myTilemapWallTops.SetTile(num, num2 + 1, 9, -1);
			}
		}
		if (this.gc.streamingWorld)
		{
			bool flag = true;
			if (num3 + 1 == 17 && num4 + 1 == 17)
			{
				if (this.lastStreamingTileArray3.hasTileArrayNE)
				{
					if (this.lastStreamingTileArray3.hasTileArrayE)
					{
						this.lastStreamingTileArray3.tileArrayE.streamingTileMaps.tilemapShadows.SetTile(1, num4, 0, -1);
					}
					if (this.lastStreamingTileArray3.hasTileArrayN)
					{
						this.lastStreamingTileArray3.tileArrayN.streamingTileMaps.tilemapShadows.SetTile(num3, 1, 0, -1);
					}
					this.lastStreamingTileArray3.tileArrayNE.streamingTileMaps.tilemapShadows.SetTile(1, 1, 0, -1);
					flag = false;
				}
			}
			else if (num3 + 1 == 17)
			{
				if (this.lastStreamingTileArray3.hasTileArrayE)
				{
					this.lastStreamingTileArray3.tileArrayE.streamingTileMaps.tilemapShadows.SetTile(1, num4, 0, -1);
					myTilemapShadows.SetTile(num3, num4 + 1, 0, -1);
					this.lastStreamingTileArray3.tileArrayE.streamingTileMaps.tilemapShadows.SetTile(1, num4 + 1, 0, -1);
					flag = false;
				}
			}
			else if (num4 + 1 == 17 && this.lastStreamingTileArray3.hasTileArrayN)
			{
				myTilemapShadows.SetTile(num3 + 1, num4, 0, -1);
				this.lastStreamingTileArray3.tileArrayN.streamingTileMaps.tilemapShadows.SetTile(num3, 1, 0, -1);
				this.lastStreamingTileArray3.tileArrayN.streamingTileMaps.tilemapShadows.SetTile(num3 + 1, 1, 0, -1);
				flag = false;
			}
			if (flag)
			{
				myTilemapShadows.SetTile(num3 + 1, num4, 0, -1);
				myTilemapShadows.SetTile(num3, num4 + 1, 0, -1);
				myTilemapShadows.SetTile(num3 + 1, num4 + 1, 0, -1);
			}
		}
		else
		{
			myTilemapShadows.SetTile(num3 + 1, num4, 0, -1);
			myTilemapShadows.SetTile(num3, num4 + 1, 0, -1);
			myTilemapShadows.SetTile(num3 + 1, num4 + 1, 0, -1);
		}
		myTileArray[x, y].wallSide = wallSideType.None;
		if (this.gc.loadLevel.setupInitialWalls)
		{
			this.minimapUpdates.Add(new Vector2((float)x, (float)y));
			if (!this.endOfFrameBuild)
			{
				this.endOfFrameBuild = true;
				base.StartCoroutine(this.BuildAtEndOfFrame());
			}
			if (!this.endOfFrameBuild2)
			{
				this.endOfFrameBuild2 = true;
				base.StartCoroutine(this.BuildAtEndOfFrame2());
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

	public GameObject BuildWallObject(TileData myTileData, StreamingTileArray myStreamingTileArray, bool buildingStreamingChunk)
	{
		GameObject gameObject = null;
		if (myTileData.wallMaterial != wallMaterialType.None && myTileData.wallSize.x != 0f && !myTileData.destroyedWall)
		{
			if (myTileData.wallCollider == null)
			{
				Vector3 vector = this.tilemapWalls.GetTilePosition(myTileData.posX, myTileData.posY);
				if (this.gc.streamingWorld)
				{
					vector = myStreamingTileArray.streamingTileMaps.tilemapWalls.GetTilePosition(myTileData.posX, myTileData.posY);
				}
				Vector2 vector2 = new Vector2(vector.x + 0.32f, vector.y + 0.32f);
				bool flag = false;
				if (myTileData.wallSide == wallSideType.Front)
				{
					flag = true;
				}
				gameObject = this.gc.poolsScene.SpawnWall(flag, myTileData.wallMaterial, vector2, myTileData, -1, -1, buildingStreamingChunk);
				this.gc.wallsList.Add(gameObject);
				myTileData.wallCollider = gameObject.GetComponent<BoxCollider2D>();
				ColliderInfo colliderInfo = new ColliderInfo();
				colliderInfo.go = gameObject;
				colliderInfo.pos = vector2;
				colliderInfo.collider = myTileData.wallCollider;
				this.gc.collidersList.Add(colliderInfo);
				if (this.gc.streamingWorld)
				{
					myStreamingTileArray.chunk.wallsListReal.Add(gameObject);
				}
			}
			if (this.gc.streamingWorld && myTileData.wallSize != myTileData.wallCollider.size)
			{
				this.gc.poolsScene.ChangeWallSize(myTileData.wallCollider, myTileData.wallSize, Vector2.zero);
			}
			if (myTileData.wallOffset != myTileData.wallCollider.offset)
			{
				if (this.gc.streamingWorld)
				{
					this.gc.poolsScene.ChangeWallSize(myTileData.wallCollider, Vector2.zero, myTileData.wallOffset);
				}
				else
				{
					myTileData.wallCollider.offset = myTileData.wallOffset;
				}
			}
		}
		return gameObject;
	}

	public IEnumerator BuildAtEndOfFrame()
	{
		StreamingTileArray myStreamingTileArray = this.lastStreamingTileArray;
		if (!this.buildNow)
		{
			yield return new WaitForEndOfFrame();
		}
		bool flag = false;
		int i = 0;
		while (i < this.endOfFrameSetupTiles.Count)
		{
			if (this.gc.streamingWorld)
			{
				try
				{
					for (int j = 0; j < this.gc.streamingWorldController.tileArrays.Count; j++)
					{
						if (this.buildNow)
						{
							if (this.endOfFrameSetupTiles[i].chunkID == this.gc.streamingWorldController.tileArrays[j].chunkID && (float)this.endOfFrameSetupTiles[i].posX == this.gc.streamingWorldController.tileArrays[j].pos.x && (float)this.endOfFrameSetupTiles[i].posY == this.gc.streamingWorldController.tileArrays[j].pos.y)
							{
								myStreamingTileArray = this.gc.streamingWorldController.tileArrays[j];
								break;
							}
						}
						else if (this.endOfFrameSetupTiles[i].chunkID == this.gc.streamingWorldController.tileArrays[j].chunkID)
						{
							myStreamingTileArray = this.gc.streamingWorldController.tileArrays[j];
							break;
						}
					}
					this.BuildWallObject(this.endOfFrameSetupTiles[i], myStreamingTileArray, false);
					goto IL_01FC;
				}
				catch
				{
					Debug.LogError("BuildAtEndOfFrame Error: " + myStreamingTileArray.chunkID.ToString());
					flag = true;
					goto IL_01FC;
				}
				goto IL_01E7;
			}
			goto IL_01E7;
			IL_01FC:
			i++;
			continue;
			IL_01E7:
			this.BuildWallObject(this.endOfFrameSetupTiles[i], null, false);
			goto IL_01FC;
		}
		this.endOfFrameSetupTiles.Clear();
		if (!flag)
		{
			for (int k = 0; k < this.gc.objectRealList.Count; k++)
			{
				this.gc.objectRealList[k].particleStoppingPoint = Vector3.zero;
				if (this.gc.objectRealList[k].needsParticleStoppingPoint && this.gc.serverPlayer && this.gc.multiplayerMode)
				{
					if (this.gc.objectRealList[k].objectName == "FireSpewer")
					{
						this.gc.objectRealList[k].GetComponent<FireSpewer>().particleStoppingPointFireSpewer = Vector3.zero;
					}
					else if (this.gc.objectRealList[k].objectName == "FireHydrant")
					{
						this.gc.objectRealList[k].GetComponent<FireHydrant>().particleStoppingPointFireHydrant = Vector3.zero;
					}
				}
			}
		}
		this.RefreshBlockedFromPathingAgents();
		if (!this.buildNow)
		{
			this.endOfFrameBuild = false;
		}
		this.buildNow = false;
		yield break;
	}

	private IEnumerator BuildAtEndOfFrame2()
	{
		StreamingTileArray myStreamingTileArray = this.lastStreamingTileArray;
		if (!this.buildNow2)
		{
			yield return null;
		}
		if (!this.buildNow2)
		{
			yield return null;
		}
		yield return new WaitForEndOfFrame();
		tk2dTileMap tk2dTileMap = this.tilemapWalls;
		tk2dTileMap tk2dTileMap2 = this.tilemapWallTops;
		tk2dTileMap tk2dTileMap3 = this.tilemapShadows;
		bool flag = false;
		if (this.gc.streamingWorld)
		{
			try
			{
				tk2dTileMap = myStreamingTileArray.streamingTileMaps.tilemapWalls;
				tk2dTileMap2 = myStreamingTileArray.streamingTileMaps.tilemapWallTops;
				tk2dTileMap3 = myStreamingTileArray.streamingTileMaps.tilemapShadows;
			}
			catch
			{
				Debug.LogError("BuildAtEndOfFrame2 Error: " + myStreamingTileArray.chunkID.ToString());
				flag = true;
			}
		}
		if (!flag)
		{
			if (this.gc.streamingWorld)
			{
				for (int i = 0; i < this.endOfFrameSetupTileArrays.Count; i++)
				{
					try
					{
						this.endOfFrameSetupTileArrays[i].streamingTileMaps.tilemapWalls.Build();
						this.endOfFrameSetupTileArrays[i].streamingTileMaps.tilemapWallTops.Build();
						this.endOfFrameSetupTileArrays[i].streamingTileMaps.tilemapShadows.Build();
					}
					catch
					{
					}
				}
			}
			else
			{
				tk2dTileMap.Build();
				tk2dTileMap2.Build();
				tk2dTileMap3.Build();
			}
			if (this.minimapUpdates.Count > 0)
			{
				for (int j = 0; j < this.minimapUpdates.Count; j++)
				{
					this.gc.minimap.UpdateMiniMapTileLight((int)this.minimapUpdates[j].x, (int)this.minimapUpdates[j].y);
				}
				this.gc.minimap.ApplyMinimapTexture();
				this.minimapUpdates.Clear();
			}
		}
		this.RefreshBlockedFromPathingAgents();
		this.endOfFrameSetupTileArrays.Clear();
		this.endOfFrameBuild2 = false;
		this.buildNow2 = false;
		yield break;
	}

	public wallMaterialType GetWallMaterial(float x, float y)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		TileData[,] array = this.tileArray;
		if (this.gc.streamingWorld)
		{
			if (x < 0f)
			{
				num--;
			}
			if (y < 0f)
			{
				num2--;
			}
			array = this.GetTileArray(num, num2);
			this.curStreamingTileArray = null;
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
		}
		return array[num, num2].wallMaterial;
	}

	public void ToggleDoorAtPosition(float x, float y, bool destroyed, bool open)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		if (this.gc.streamingWorld)
		{
			if (x < 0f)
			{
				num--;
			}
			if (y < 0f)
			{
				num2--;
			}
			this.GetTileArray(num, num2);
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
		}
		this.ToggleDoor(num, num2, destroyed, open);
		this.curStreamingTileArray = null;
	}

	public void ToggleDoor(int x, int y, bool destroyed, bool open)
	{
		TileData[,] array = this.tileArray;
		tk2dTileMap tk2dTileMap = this.tilemapShadows;
		StreamingTileArray streamingTileArray = null;
		if (this.gc.streamingWorld)
		{
			array = this.curStreamingTileArray.tileArray;
			tk2dTileMap = this.curStreamingTileArray.streamingTileMaps.tilemapShadows;
			streamingTileArray = this.curStreamingTileArray;
		}
		TileData tileData = array[x, y];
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
			int num = 0;
			if (this.gc.streamingWorld)
			{
				num = 1;
			}
			tk2dTileMap.SetTile(x + num, y + num, 0, -1);
			tk2dTileMap.SetTile(x + 1 + num, y + num, 0, -1);
			tk2dTileMap.SetTile(x + num, y + 1 + num, 0, -1);
			tk2dTileMap.SetTile(x + 1 + num, y + 1 + num, 0, -1);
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
		tk2dTileMap.Build();
		if (this.gc.streamingWorld)
		{
			if (x == 15 || x == 0)
			{
				this.GetEdgeMaps(16, 8, streamingTileArray.streamingTileMaps, streamingTileArray);
				if (this.curMyStreamingTileArray.streamingTileMaps.tilemapShadows != tk2dTileMap)
				{
					this.curMyStreamingTileArray.streamingTileMaps.tilemapShadows.Build();
				}
				this.GetEdgeMaps(-1, 8, streamingTileArray.streamingTileMaps, streamingTileArray);
				if (this.curMyStreamingTileArray.streamingTileMaps.tilemapShadows != tk2dTileMap)
				{
					this.curMyStreamingTileArray.streamingTileMaps.tilemapShadows.Build();
				}
			}
			if (y == 15 || y == 0)
			{
				this.GetEdgeMaps(8, 16, streamingTileArray.streamingTileMaps, streamingTileArray);
				if (this.curMyStreamingTileArray.streamingTileMaps.tilemapShadows != tk2dTileMap)
				{
					this.curMyStreamingTileArray.streamingTileMaps.tilemapShadows.Build();
				}
				this.GetEdgeMaps(8, -1, streamingTileArray.streamingTileMaps, streamingTileArray);
				if (this.curMyStreamingTileArray.streamingTileMaps.tilemapShadows != tk2dTileMap)
				{
					this.curMyStreamingTileArray.streamingTileMaps.tilemapShadows.Build();
				}
			}
		}
	}

	public void SetupWindowAtPosition(float x, float y, bool destroyed)
	{
		int num = (int)((x + 0.32f) / 0.64f);
		int num2 = (int)((y + 0.32f) / 0.64f);
		if (this.gc.streamingWorld)
		{
			if (x < 0f)
			{
				num--;
			}
			if (y < 0f)
			{
				num2--;
			}
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
		}
		this.SetupWindow(num, num2, destroyed);
		this.SetupWallTile(num, num2 - 1, true);
	}

	public void SetupWindow(int x, int y, bool destroyed)
	{
		TileData[,] array = this.tileArray;
		tk2dTileMap tk2dTileMap = this.tilemapShadows;
		if (this.gc.streamingWorld)
		{
			array = this.GetTileArray(x, y);
			x = this.CorrectTile(x);
			y = this.CorrectTile(y);
			tk2dTileMap = this.gc.streamingWorldController.curStreamingTilemaps.tilemapShadows;
			if (this.curStreamingTileArray != null)
			{
				tk2dTileMap = this.curStreamingTileArray.streamingTileMaps.tilemapShadows;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				tk2dTileMap = this.lastStreamingTileArray2.streamingTileMaps.tilemapShadows;
			}
			else if (this.lastStreamingTileArray != null)
			{
				tk2dTileMap = this.lastStreamingTileArray.streamingTileMaps.tilemapShadows;
			}
			this.curStreamingTileArray = null;
		}
		TileData tileData = array[x, y];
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
			int num = 0;
			if (this.gc.streamingWorld)
			{
				num = 1;
			}
			tk2dTileMap.SetTile(x + num, y + num, 0, -1);
			tk2dTileMap.SetTile(x + 1 + num, y + num, 0, -1);
			tk2dTileMap.SetTile(x + num, y + 1 + num, 0, -1);
			tk2dTileMap.SetTile(x + 1 + num, y + 1 + num, 0, -1);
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
		tk2dTileMap.Build();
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
		TileData[,] array = this.tileArray;
		if (this.gc.streamingWorld)
		{
			if (pos.x < 0f)
			{
				num--;
			}
			if (pos.y < 0f)
			{
				num2--;
			}
			array = this.GetTileArray(num, num2);
			this.curStreamingTileArray = null;
			if (array.Length == 25600)
			{
				try
				{
					array = this.gc.streamingWorldController.curStreamingTilemaps.streamingTileArray.tileArray;
				}
				catch
				{
				}
			}
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
		}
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
		TileData tileData = array[num, num2];
		tileData.posX = num;
		tileData.posY = num2;
		return tileData;
	}

	public TileData GetTileData32(Vector3 pos)
	{
		int num = (int)((pos.x + 0.32f) / 0.64f);
		int num2 = (int)((pos.y + 0.32f) / 0.64f);
		TileData[,] array = this.tileArray;
		int num3 = 0;
		if (this.gc.streamingWorld)
		{
			if (pos.x < 0f)
			{
				num--;
			}
			if (pos.y < 0f)
			{
				num2--;
			}
			Array array2 = this.GetTileArray(num, num2);
			if (this.curStreamingTileArray != null)
			{
				num3 = this.curStreamingTileArray.chunkID;
			}
			this.curStreamingTileArray = null;
			if (array2.Length == 25600)
			{
				try
				{
					TileData[,] array3 = this.gc.streamingWorldController.curStreamingTilemaps.streamingTileArray.tileArray;
				}
				catch
				{
				}
			}
			num = (int)((pos.x + 0.32f) / 0.32f);
			num2 = (int)((pos.y + 0.32f) / 0.32f);
			num = this.CorrectTile32(num);
			num2 = this.CorrectTile32(num2);
		}
		TileData tileData = this.tempTileData[num, num2];
		tileData.posX = num;
		tileData.posY = num2;
		tileData.chunkID = num3;
		return tileData;
	}

	public TileData GetTileDataAndNearWater(Agent myAgent, Vector2 agentPos)
	{
		int num = (int)((agentPos.x + 0.32f) / 0.64f);
		int num2 = (int)((agentPos.y + 0.32f) / 0.64f);
		TileData[,] array = this.tileArray;
		if (this.gc.streamingWorld)
		{
			if (agentPos.x < 0f)
			{
				num--;
			}
			if (agentPos.y < 0f)
			{
				num2--;
			}
			array = this.GetTileArray(num, num2);
			this.curStreamingTileArray = null;
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
		}
		TileData tileData;
		if ((this.gc.levelTheme == 0 || this.gc.levelTheme == 1) && !this.gc.loadLevel.hasLakes && !this.gc.customLevel && !this.gc.sessionDataBig.useCustomLevelChunks && !this.gc.wasLevelEditingChunk)
		{
			myAgent.nearWater = false;
			tileData = array[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2, 0, 159)];
			tileData.posX = num;
			tileData.posY = num2;
		}
		else if (num > 0 && num < 159 && num2 > 0 && num2 < 159)
		{
			if (array[num, num2].water || array[num + 1, num2 + 1].water || array[num + 1, num2 - 1].water || array[num + 1, num2].water || array[num - 1, num2 + 1].water || array[num - 1, num2 - 1].water || array[num - 1, num2].water || array[num, num2 + 1].water || array[num, num2 - 1].water)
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
			if (array[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else if (array[Mathf.Clamp(num + 1, 0, 159), Mathf.Clamp(num2 + 1, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else if (array[Mathf.Clamp(num + 1, 0, 159), Mathf.Clamp(num2 - 1, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else if (array[Mathf.Clamp(num + 1, 0, 159), Mathf.Clamp(num2, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else if (array[Mathf.Clamp(num - 1, 0, 159), Mathf.Clamp(num2 + 1, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else if (array[Mathf.Clamp(num - 1, 0, 159), Mathf.Clamp(num2 - 1, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else if (array[Mathf.Clamp(num - 1, 0, 159), Mathf.Clamp(num2, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else if (array[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2 + 1, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else if (array[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2 - 1, 0, 159)].water)
			{
				myAgent.nearWater = true;
			}
			else
			{
				myAgent.nearWater = false;
			}
			tileData = array[Mathf.Clamp(num, 0, 159), Mathf.Clamp(num2, 0, 159)];
			tileData.posX = num;
			tileData.posY = num2;
		}
		return tileData;
	}

	public TileData GetTileDataInt(int xPosition, int yPosition)
	{
		TileData[,] array = this.tileArray;
		if (this.gc.streamingWorld)
		{
			array = this.GetTileArray(xPosition, yPosition);
			this.curStreamingTileArray = null;
			xPosition = this.CorrectTile(xPosition);
			yPosition = this.CorrectTile(yPosition);
		}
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
		TileData tileData = array[xPosition, yPosition];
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
		TileData[,] array = this.tileArray;
		if (this.gc.streamingWorld && this.gc.loadComplete)
		{
			try
			{
				if (pos.x < 0f)
				{
					num--;
				}
				if (pos.y < 0f)
				{
					num2--;
				}
				this.GetTileData(pos);
				StreamingTilemaps streamingTilemaps = this.gc.streamingWorldController.curStreamingTilemaps;
				if (this.curStreamingTileArray != null)
				{
					streamingTilemaps = this.curStreamingTileArray.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray2 != null)
				{
					streamingTilemaps = this.lastStreamingTileArray2.streamingTileMaps;
				}
				else if (this.lastStreamingTileArray != null)
				{
					streamingTilemaps = this.lastStreamingTileArray.streamingTileMaps;
				}
				this.tilemapFloors = streamingTilemaps.tilemapFloors;
				this.tilemapFloors2 = streamingTilemaps.tilemapFloors2;
				this.tilemapFloors3 = streamingTilemaps.tilemapFloors3;
				this.tilemapFloors4 = streamingTilemaps.tilemapFloors4;
				this.GetEdgeMaps(num, num2, streamingTilemaps, streamingTilemaps.streamingTileArray);
				array = this.curMyTileArray;
				num = this.CorrectTile(num);
				num2 = this.CorrectTile(num2);
			}
			catch
			{
			}
		}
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
		floorMaterialType floorMaterial = array[num, num2].floorMaterial;
		floorMaterialType floorMaterial2 = array[num, num2].floorMaterial3;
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

	public GameObject IsOverlappingObjectMouseBox(Vector2 pos)
	{
		int num = Physics2D.OverlapPointNonAlloc(pos, this.hitsAlloc);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = this.hitsAlloc[i];
			if (collider2D.name == "MouseBox")
			{
				return collider2D.GetComponent<ObjectMouseBox>().objectReal.go;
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

	public void DeterminePrivateProperty(int chunkID)
	{
		List<GameObject> list = new List<GameObject>();
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		TileData[,] array = this.tileArray;
		int num2 = 1;
		int num3 = 0;
		int num4 = 0;
		StreamingTileArray streamingTileArray = null;
		if (this.gc.streamingWorld)
		{
			num = 16;
			for (int i = 0; i < this.gc.streamingWorldController.tileArrays.Count; i++)
			{
				streamingTileArray = this.gc.streamingWorldController.tileArrays[i];
				if (streamingTileArray.chunkID == chunkID)
				{
					Chunk chunk = streamingTileArray.chunk;
					array = streamingTileArray.tileArray;
					if (chunk.shape == 5)
					{
						num2 = 2;
					}
					else if (chunk.shape == 6)
					{
						num2 = 4;
					}
					num3 = chunk.shape;
					num4 = chunk.chunkRotate;
					break;
				}
			}
		}
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			Agent agent = this.gc.agentList[j];
			if ((agent.startingChunk == chunkID || chunkID == 0) && agent.oma.modProtectsProperty == 1 && agent.ownerID > 0)
			{
				for (int k = 0; k < num2; k++)
				{
					if (this.gc.streamingWorld)
					{
						if (num3 == 5)
						{
							if (k == 1)
							{
								if (num4 == 0)
								{
									array = streamingTileArray.tileArrayN.tileArray;
								}
								else
								{
									array = streamingTileArray.tileArrayE.tileArray;
								}
							}
							else
							{
								array = streamingTileArray.tileArray;
							}
						}
						else if (num3 == 6)
						{
							if (k == 1)
							{
								array = streamingTileArray.tileArrayE.tileArray;
							}
							else if (k == 2)
							{
								array = streamingTileArray.tileArrayN.tileArray;
							}
							else if (k == 3)
							{
								array = streamingTileArray.tileArrayNE.tileArray;
							}
							else
							{
								array = streamingTileArray.tileArray;
							}
						}
						else
						{
							array = streamingTileArray.tileArray;
						}
					}
					for (int l = 0; l < num; l++)
					{
						for (int m = 0; m < num; m++)
						{
							TileData tileData = array[l, m];
							if (tileData.owner == agent.ownerID && tileData.chunkID == agent.startingChunk)
							{
								tileData.privateProperty = agent.ownerID;
								tileData.privateProperty2 = agent.ownerID;
								this.tilemapOverlays.SetTile(l, m, 0, 0);
								Vector2 vector = new Vector2((float)l * 0.64f, (float)m * 0.64f);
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
		}
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int n = 0; n < objectRealList.Count; n++)
		{
			ObjectReal objectReal = objectRealList[n];
			if (objectReal != null && (objectReal.startingChunk == chunkID || chunkID == 0))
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
				int num5 = (int)((vector2.x + 0.32f) / 0.64f);
				int num6 = (int)((vector2.y + 0.32f) / 0.64f);
				if (this.gc.streamingWorld)
				{
					if (vector2.x < 0f)
					{
						num5--;
					}
					if (vector2.y < 0f)
					{
						num6--;
					}
				}
				TileData tileData2;
				if (!this.gc.streamingWorld)
				{
					tileData2 = this.tileArray[num5, num6];
				}
				else
				{
					tileData2 = this.GetTileData(objectReal.tr.position);
				}
				if (tileData2.owner > 0 && objectReal.owner == 0 && this.gc.levelType != "HomeBase")
				{
					objectReal.owner = tileData2.owner;
				}
				if (objectReal.objectName == "Door")
				{
					Door door = (Door)objectReal;
					if (door.locked)
					{
						for (int num7 = 0; num7 < num2; num7++)
						{
							if (this.gc.streamingWorld)
							{
								if (num3 == 5)
								{
									if (num7 == 1)
									{
										if (num4 == 0)
										{
											array = streamingTileArray.tileArrayN.tileArray;
										}
										else
										{
											array = streamingTileArray.tileArrayE.tileArray;
										}
									}
									else
									{
										array = streamingTileArray.tileArray;
									}
								}
								else if (num3 == 6)
								{
									if (num7 == 1)
									{
										array = streamingTileArray.tileArrayE.tileArray;
									}
									else if (num7 == 2)
									{
										array = streamingTileArray.tileArrayN.tileArray;
									}
									else if (num7 == 3)
									{
										array = streamingTileArray.tileArrayNE.tileArray;
									}
									else
									{
										array = streamingTileArray.tileArray;
									}
								}
								else
								{
									array = streamingTileArray.tileArray;
								}
							}
							for (int num8 = 0; num8 < num; num8++)
							{
								for (int num9 = 0; num9 < num; num9++)
								{
									TileData tileData3 = array[num8, num9];
									if (tileData3.owner == door.owner && tileData3.chunkID == door.startingChunk)
									{
										tileData3.privateProperty = door.owner;
										this.tilemapOverlays.SetTile(num8, num9, 0, 0);
									}
								}
							}
						}
					}
				}
			}
		}
		List<Item> itemList = this.gc.itemList;
		for (int num10 = 0; num10 < itemList.Count; num10++)
		{
			Item item = itemList[num10];
			if (item.startingChunk == chunkID || chunkID == 0)
			{
				Vector2 vector3 = item.tr.position;
				int num11 = (int)((vector3.x + 0.32f) / 0.64f);
				int num12 = (int)((vector3.y + 0.32f) / 0.64f);
				if (this.gc.streamingWorld)
				{
					if (vector3.x < 0f)
					{
						num11--;
					}
					if (vector3.y < 0f)
					{
						num12--;
					}
				}
				TileData tileData4;
				if (!this.gc.streamingWorld)
				{
					tileData4 = this.tileArray[num11, num12];
				}
				else
				{
					tileData4 = this.GetTileData(item.tr.position);
				}
				if (tileData4.owner > 0 && item.startingOwner == 0 && item.invItem.canHaveStartingOwner)
				{
					item.startingOwner = tileData4.owner;
				}
			}
		}
	}

	public void DeterminePrisons(int chunkID)
	{
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		int num = this.loadLevel.levelSizeAxis * 16 - 1;
		TileData[,] array = this.tileArray;
		int num2 = 1;
		int num3 = 0;
		int num4 = 0;
		StreamingTileArray streamingTileArray = null;
		if (this.gc.streamingWorld)
		{
			num = 16;
			for (int i = 0; i < this.gc.streamingWorldController.tileArrays.Count; i++)
			{
				streamingTileArray = this.gc.streamingWorldController.tileArrays[i];
				if (streamingTileArray.chunkID == chunkID)
				{
					Chunk chunk = streamingTileArray.chunk;
					array = streamingTileArray.tileArray;
					if (chunk.shape == 5)
					{
						num2 = 2;
					}
					else if (chunk.shape == 6)
					{
						num2 = 4;
					}
					num3 = chunk.shape;
					num4 = chunk.chunkRotate;
					break;
				}
			}
		}
		for (int j = 0; j < objectRealList.Count; j++)
		{
			ObjectReal objectReal = objectRealList[j];
			if (objectReal != null && (objectReal.startingChunk == chunkID || chunkID == 0))
			{
				Vector2 vector = objectReal.tr.position;
				int num5 = (int)((vector.x + 0.32f) / 0.64f);
				int num6 = (int)((vector.y + 0.32f) / 0.64f);
				if (this.gc.streamingWorld)
				{
					if (vector.x < 0f)
					{
						num5--;
					}
					if (vector.y < 0f)
					{
						num6--;
					}
				}
				TileData tileData;
				if (!this.gc.streamingWorld)
				{
					tileData = array[num5, num6];
				}
				else
				{
					tileData = this.GetTileData(objectReal.tr.position);
				}
				if (objectReal.objectName == "Door")
				{
					Door door = (Door)objectReal;
					if (door.locked)
					{
						if (tileData.prison == 0)
						{
							num5 = (int)(vector.x / 0.64f);
							num6 = (int)(vector.y / 0.64f);
							if (!this.gc.streamingWorld)
							{
								tileData = array[num5, num6];
							}
							else
							{
								tileData = this.GetTileData(objectReal.tr.position);
							}
							if (tileData.prison > 0)
							{
								string text = "Error Set Prison on Second Try: ";
								Door door2 = door;
								Debug.LogError(text + ((door2 != null) ? door2.ToString() : null));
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
						string text2 = "Set Door Prison: ";
						ObjectReal objectReal2 = objectReal;
						Debug.Log(text2 + ((objectReal2 != null) ? objectReal2.ToString() : null) + " - " + tileData.prison.ToString());
					}
					objectReal.prisonObject = tileData.prison;
				}
			}
		}
		List<Item> itemList = this.gc.itemList;
		for (int k = 0; k < itemList.Count; k++)
		{
			Item item = itemList[k];
			if (item.startingChunk == chunkID || chunkID == 0)
			{
				Vector2 vector2 = item.tr.position;
				int num7 = (int)((vector2.x + 0.32f) / 0.64f);
				int num8 = (int)((vector2.y + 0.32f) / 0.64f);
				if (this.gc.streamingWorld)
				{
					if (vector2.x < 0f)
					{
						num7--;
					}
					if (vector2.y < 0f)
					{
						num8--;
					}
				}
				TileData tileData2;
				if (!this.gc.streamingWorld)
				{
					tileData2 = array[num7, num8];
				}
				else
				{
					tileData2 = this.GetTileData(item.tr.position);
				}
				if (tileData2.prison > 0)
				{
					item.prisonObject = tileData2.prison;
				}
			}
		}
		for (int l = 0; l < this.gc.agentList.Count; l++)
		{
			Agent agent = this.gc.agentList[l];
			if (agent != null && (agent.startingChunk == chunkID || chunkID == 0))
			{
				Vector2 vector3 = agent.tr.position;
				int num9 = (int)((vector3.x + 0.32f) / 0.64f);
				int num10 = (int)((vector3.y + 0.32f) / 0.64f);
				if (this.gc.streamingWorld)
				{
					if (vector3.x < 0f)
					{
						num9--;
					}
					if (vector3.y < 0f)
					{
						num10--;
					}
				}
				TileData tileData3;
				if (!this.gc.streamingWorld)
				{
					tileData3 = array[num9, num10];
				}
				else
				{
					tileData3 = this.GetTileData(agent.tr.position);
				}
				if (tileData3.prison > 0)
				{
					string text3 = "Set Agent Prisoner: ";
					Agent agent2 = agent;
					Debug.Log(text3 + ((agent2 != null) ? agent2.ToString() : null) + " - " + tileData3.prison.ToString());
					agent.prisoner = tileData3.prison;
				}
			}
		}
		for (int m = 0; m < num2; m++)
		{
			if (this.gc.streamingWorld)
			{
				if (num3 == 5)
				{
					if (m == 1)
					{
						if (num4 == 0)
						{
							array = streamingTileArray.tileArrayN.tileArray;
						}
						else
						{
							array = streamingTileArray.tileArrayE.tileArray;
						}
					}
					else
					{
						array = streamingTileArray.tileArray;
					}
				}
				else if (num3 == 6)
				{
					if (m == 1)
					{
						array = streamingTileArray.tileArrayE.tileArray;
					}
					else if (m == 2)
					{
						array = streamingTileArray.tileArrayN.tileArray;
					}
					else if (m == 3)
					{
						array = streamingTileArray.tileArrayNE.tileArray;
					}
					else
					{
						array = streamingTileArray.tileArray;
					}
				}
				else
				{
					array = streamingTileArray.tileArray;
				}
			}
			for (int n = 0; n < num; n++)
			{
				for (int num11 = 0; num11 < num; num11++)
				{
					if (array[n, num11].prison > 0)
					{
						this.tilemapOverlays.SetTile(n, num11, 1, 0);
					}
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
		else if (!tileData.notRealObject)
		{
			GameObject gameObject = this.IsOverlapping(myPos, "PossibleToWalk");
			if (gameObject != null)
			{
				ObjectSprite component = gameObject.GetComponent<ObjectSprite>();
				if (component != null)
				{
					if (component.objectReal != null)
					{
						if (!component.objectReal.OnFloorCanCommandWalk)
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	public Vector2 StreamingBoundariesTest(float xSearchLeft, float xSearchRight, float xSearchDown, float xSearchUp)
	{
		Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(xSearchLeft, xSearchRight) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(xSearchDown, xSearchUp) / 0.64f)) * 0.64f);
		for (int i = 0; i < this.gc.streamingWorldController.chunksLoaded.Count; i++)
		{
			Chunk chunk = this.gc.streamingWorldController.chunksLoaded[i];
			if (chunk.streamingLoaded2)
			{
				Vector2 vector2 = new Vector2(chunk.transform.position.x - 0.64f, chunk.transform.position.y - 0.64f);
				float num;
				float num2;
				float num3;
				float num4;
				if (chunk.shape == 5)
				{
					if (chunk.chunkRotate == 0)
					{
						num = vector2.x - this.gc.loadLevel.halfChunkSize;
						num2 = vector2.x + this.gc.loadLevel.halfChunkSize;
						num3 = vector2.y - this.gc.loadLevel.chunkSize;
						num4 = vector2.y + this.gc.loadLevel.chunkSize;
					}
					else
					{
						num = vector2.x - this.gc.loadLevel.chunkSize;
						num2 = vector2.x + this.gc.loadLevel.chunkSize;
						num3 = vector2.y - this.gc.loadLevel.halfChunkSize;
						num4 = vector2.y + this.gc.loadLevel.halfChunkSize;
					}
				}
				else if (chunk.shape == 6)
				{
					num = vector2.x - this.gc.loadLevel.chunkSize;
					num2 = vector2.x + this.gc.loadLevel.chunkSize;
					num3 = vector2.y - this.gc.loadLevel.chunkSize;
					num4 = vector2.y + this.gc.loadLevel.chunkSize;
				}
				else
				{
					num = vector2.x - this.gc.loadLevel.halfChunkSize;
					num2 = vector2.x + this.gc.loadLevel.halfChunkSize;
					num3 = vector2.y - this.gc.loadLevel.halfChunkSize;
					num4 = vector2.y + this.gc.loadLevel.halfChunkSize;
				}
				if (vector.x > num && vector.x < num2 && vector.y > num3 && vector.y < num4)
				{
					return vector;
				}
			}
		}
		return Vector2.zero;
	}

	public Vector2 GetFleeLocation(Agent fleeingAgent, Vector3 dangerPosition, bool fleeAnywhere)
	{
		fleeingAgent.SetFinalDestObject(null);
		float num = 0f;
		float num2 = 0f;
		if (fleeAnywhere)
		{
			if (this.gc.streamingWorld)
			{
				float num3 = 60f;
				float num4 = fleeingAgent.startingPosition.x - num3;
				float num5 = fleeingAgent.startingPosition.x + num3;
				float num6 = fleeingAgent.startingPosition.y - num3;
				float num7 = fleeingAgent.startingPosition.y + num3;
				Vector2 vector = this.StreamingBoundariesTest(num4, num5, num6, num7);
				num = vector.x;
				num2 = vector.y;
			}
			else
			{
				num = (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f;
				num2 = (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f;
			}
		}
		else if (this.gc.streamingWorld)
		{
			float num8 = 60f;
			float num9 = 0f;
			float num10 = 0f;
			float num11 = 0f;
			float num12 = 0f;
			if (dangerPosition.x >= fleeingAgent.curPosition.x)
			{
				num9 = fleeingAgent.curPosition.x - num8;
				num10 = fleeingAgent.curPosition.x;
			}
			if (dangerPosition.x < fleeingAgent.curPosition.x)
			{
				num9 = fleeingAgent.curPosition.x;
				num10 = fleeingAgent.curPosition.x + num8;
			}
			if (dangerPosition.y >= fleeingAgent.curPosition.y)
			{
				num11 = fleeingAgent.curPosition.y - num8;
				num12 = fleeingAgent.curPosition.y;
			}
			if (dangerPosition.y < fleeingAgent.curPosition.y)
			{
				num11 = fleeingAgent.curPosition.y;
				num12 = fleeingAgent.curPosition.y + num8;
			}
			Vector2 vector2 = this.StreamingBoundariesTest(num9, num10, num11, num12);
			num = vector2.x;
			num2 = vector2.y;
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
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (this.gc.streamingWorld)
		{
			float num5 = 60f;
			num = searcher.startingPosition.x - num5;
			num2 = searcher.startingPosition.x + num5;
			num3 = searcher.startingPosition.y - num5;
			num4 = searcher.startingPosition.y + num5;
		}
		for (int i = 0; i < 50; i++)
		{
			Vector2 vector = Vector2.zero;
			bool flag = false;
			if (this.gc.streamingWorld)
			{
				vector = this.StreamingBoundariesTest(num, num2, num3, num4);
				if (vector != Vector2.zero)
				{
					flag = true;
				}
			}
			else
			{
				float num6 = 1.28f;
				float num7 = this.gc.loadLevel.levelSizePixels - 1.28f;
				float num8 = 1.28f;
				float num9 = this.gc.loadLevel.levelSizePixels - 1.28f;
				if (this.gc.levelType == "HomeBase")
				{
					num6 = 42f;
					num7 = 69f;
					num8 = 39.5f;
					num9 = 67f;
				}
				vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num6, num7) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num8, num9) / 0.64f)) * 0.64f);
			}
			TileData tileData = this.GetTileData(vector);
			if (!flag)
			{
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

	public Vector2 FindRandLocationWithinChunk(Vector2 chunkPos, int chunkShape, int chunkRotate)
	{
		return this.FindRandLocationWithinChunk(chunkPos, chunkShape, 0);
	}

	public Vector2 FindRandLocationWithinChunk(Vector2 chunkPos, int chunkShape, int chunkRotate, float awayFromObjectsRadius)
	{
		chunkPos = new Vector2(chunkPos.x - 0.64f, chunkPos.y - 0.64f);
		float num = awayFromObjectsRadius / 2f;
		float num2 = this.gc.loadLevel.halfChunkSize - num;
		float num3 = this.gc.loadLevel.halfChunkSize - num;
		if (chunkShape == 5)
		{
			if (chunkRotate == 0)
			{
				num2 = this.gc.loadLevel.halfChunkSize - num;
				num3 = this.gc.loadLevel.chunkSize - num;
			}
			else if (chunkRotate == 1)
			{
				num2 = this.gc.loadLevel.chunkSize - num;
				num3 = this.gc.loadLevel.halfChunkSize - num;
			}
		}
		else if (chunkShape == 6)
		{
			num2 = this.gc.loadLevel.chunkSize - num;
			num3 = this.gc.loadLevel.chunkSize - num;
		}
		float num4 = chunkPos.x - num2;
		float num5 = chunkPos.x + num2;
		float num6 = chunkPos.y - num3;
		float num7 = chunkPos.y + num3;
		for (int i = 0; i < 50; i++)
		{
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num4, num5) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num6, num7) / 0.64f)) * 0.64f);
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

	public Vector2 FindRandLocationNearWallWithinChunk(Vector2 chunkPos, int chunkShape, int chunkRotate, float awayFromObjectsRadius)
	{
		chunkPos = new Vector2(chunkPos.x - 0.64f, chunkPos.y - 0.64f);
		float num = awayFromObjectsRadius / 2f;
		float num2 = this.gc.loadLevel.halfChunkSize - num;
		float num3 = this.gc.loadLevel.halfChunkSize - num;
		if (chunkShape == 5)
		{
			if (chunkRotate == 0)
			{
				num2 = this.gc.loadLevel.halfChunkSize - num;
				num3 = this.gc.loadLevel.chunkSize - num;
			}
			else if (chunkRotate == 1)
			{
				num2 = this.gc.loadLevel.chunkSize - num;
				num3 = this.gc.loadLevel.halfChunkSize - num;
			}
		}
		else if (chunkShape == 6)
		{
			num2 = this.gc.loadLevel.chunkSize - num;
			num3 = this.gc.loadLevel.chunkSize - num;
		}
		float num4 = chunkPos.x - num2;
		float num5 = chunkPos.x + num2;
		float num6 = chunkPos.y - num3;
		float num7 = chunkPos.y + num3;
		for (int i = 0; i < 50; i++)
		{
			Vector2 vector = new Vector2((float)((int)(global::UnityEngine.Random.Range(num4, num5) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(num6, num7) / 0.64f)) * 0.64f);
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
		return this.FindLocationNearLocation(pos, myAgent, rangeNear, rangeFar, accountForObstacles, notInside, false, false, false);
	}

	public Vector2 FindLocationNearLocation(Vector2 pos, Agent myAgent, float rangeNear, float rangeFar, bool accountForObstacles, bool notInside, bool dontCareAboutDanger)
	{
		return this.FindLocationNearLocation(pos, myAgent, rangeNear, rangeFar, accountForObstacles, notInside, dontCareAboutDanger, false, false);
	}

	public Vector2 FindLocationNearLocation(Vector2 pos, Agent myAgent, float rangeNear, float rangeFar, bool accountForObstacles, bool notInside, bool dontCareAboutDanger, bool teleporting)
	{
		return this.FindLocationNearLocation(pos, myAgent, rangeNear, rangeFar, accountForObstacles, notInside, dontCareAboutDanger, teleporting, false);
	}

	public Vector2 FindLocationNearLocation(Vector2 pos, Agent myAgent, float rangeNear, float rangeFar, bool accountForObstacles, bool notInside, bool dontCareAboutDanger, bool teleporting, bool accountForWalls)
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
			else if (this.WallExist(tileData) && (accountForObstacles || accountForWalls))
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
				else if (!myAgent.movement.HasLOSPosition360IncludingObjects(vector) && myAgent.doorStuck == 0)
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
		if (this.gc.levelFeeling == "HarmAtIntervals" && !searcher.ghost)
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
		if ((this.gc.levelFeeling == "HarmAtIntervals" && !searcher.ghost) || mustStayIndoors)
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
			float num2 = Mathf.Clamp(vector.x - 5.4f - (float)num, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num3 = Mathf.Clamp(vector.x + 5.4f + (float)num, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
			float num4 = Mathf.Clamp(vector.y - 5.4f - (float)num, 1.28f, this.gc.loadLevel.levelSizePixels - 1.28f);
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
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		if (this.gc.streamingWorld)
		{
			float num6 = 60f;
			num2 = searcher.startingPosition.x - num6;
			num3 = searcher.startingPosition.x + num6;
			num4 = searcher.startingPosition.y - num6;
			num5 = searcher.startingPosition.y + num6;
		}
		for (int i = 0; i < 50; i++)
		{
			Vector2 vector3 = Vector2.zero;
			bool flag2 = false;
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
				else if (this.gc.streamingWorld)
				{
					vector3 = this.StreamingBoundariesTest(num2, num3, num4, num5);
					if (vector3 != Vector2.zero)
					{
						flag2 = true;
					}
				}
				else
				{
					vector3 = new Vector2((float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f);
				}
			}
			else if (this.gc.streamingWorld)
			{
				if (this.gc.streamingWorld)
				{
					vector3 = this.StreamingBoundariesTest(num2, num3, num4, num5);
					if (vector3 != Vector2.zero)
					{
						flag2 = true;
					}
				}
			}
			else
			{
				vector3 = new Vector2((float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f, (float)((int)(global::UnityEngine.Random.Range(0.64f, this.gc.loadLevel.levelSizePixels - 0.64f) / 0.64f)) * 0.64f);
			}
			if (this.gc.streamingWorld && vector3 == Vector2.zero)
			{
				flag2 = true;
			}
			TileData tileData = this.GetTileData(vector3);
			if (!flag2)
			{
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
			}
			if (!flag2)
			{
				bool flag3 = true;
				if (flag && !dangerSource.usingBox)
				{
					flag3 = Vector2.Distance(vector3, vector2) > num;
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
		int num = 1;
		int num2 = 159;
		if (this.gc.streamingWorld)
		{
			num = 0;
			num2 = 16;
		}
		for (int i = num; i < num2; i++)
		{
			for (int j = num; j < num2; j++)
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
					float num3 = 9999f;
					for (int l = 0; l < this.gc.watersList.Count; l++)
					{
						Water water2 = this.gc.watersList[l];
						float num4 = Vector2.Distance(agent.tr.position, water2.tr.position);
						if (num4 < num3)
						{
							water = water2;
							num3 = num4;
						}
					}
					if (water != null)
					{
						agent.swimWater = water;
						agent.swimWaterID = water.UID;
					}
					else
					{
						Agent agent2 = agent;
						Debug.LogError(((agent2 != null) ? agent2.ToString() : null) + " - NO WATER");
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
		if (this.IsOverlapping(pos, "ObjectRealSprite") != null)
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
		if ((this.IsOverlappingObject(pos, "ObjectReal", "Bush") != null || tileData.bush) && expandLevel != 0)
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
		if (this.IsOverlapping(pos, "ObjectRealSprite") != null || tileData.bush)
		{
			return false;
		}
		this.gc.spawnerMain.spawnObjectReal(pos, null, "Bush");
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
			return;
		}
		if (liquidType == "Oil" && !tileData.spillOoze)
		{
			this.ExpandLiquid(zero, liquidType, expandLevel + 1);
			return;
		}
		this.SpillLiquid(zero, liquidType, true);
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
		bool flag;
		try
		{
			TileData tileData = this.GetTileData(pos);
			if (tileData.hole || tileData.water || tileData.conveyorBelt || (tileData.wallMaterial != wallMaterialType.None && !tileData.destroyedWall))
			{
				flag = false;
			}
			else
			{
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
				flag = true;
			}
		}
		catch
		{
			string[] array = new string[6];
			array[0] = "SpillLiquid Error: ";
			int num = 1;
			Vector2 vector = pos;
			array[num] = vector.ToString();
			array[2] = " - ";
			array[3] = liquidType;
			array[4] = " - ";
			array[5] = sendToClients.ToString();
			Debug.LogError(string.Concat(array));
			flag = false;
		}
		return flag;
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
		this.GetTileData(vector);
		if (this.GetTileData(vector).spillWater)
		{
			this.UpdateLiquid(vector, "Water");
		}
		else if (this.GetTileData(vector).spillOil)
		{
			this.UpdateLiquid(vector, "Oil");
		}
		Vector3 vector2 = new Vector3(pos.x, pos.y - 0.64f, 0f);
		this.GetTileData(vector2);
		if (this.GetTileData(vector2).spillWater)
		{
			this.UpdateLiquid(vector2, "Water");
		}
		else if (this.GetTileData(vector2).spillOil)
		{
			this.UpdateLiquid(vector2, "Oil");
		}
		Vector3 vector3 = new Vector3(pos.x + 0.64f, pos.y, 0f);
		this.GetTileData(vector3);
		if (this.GetTileData(vector3).spillWater)
		{
			this.UpdateLiquid(vector3, "Water");
		}
		else if (this.GetTileData(vector3).spillOil)
		{
			this.UpdateLiquid(vector3, "Oil");
		}
		Vector3 vector4 = new Vector3(pos.x - 0.64f, pos.y);
		this.GetTileData(vector4);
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
					if (text != null)
					{
						uint num5 = <PrivateImplementationDetails>.ComputeStringHash(text);
						if (num5 <= 2702573803U)
						{
							if (num5 <= 2635463327U)
							{
								if (num5 != 2618685708U)
								{
									if (num5 == 2635463327U)
									{
										if (text == "Tracks8")
										{
											list2.Add(128);
										}
									}
								}
								else if (text == "Tracks9")
								{
									list2.Add(144);
								}
							}
							else if (num5 != 2685796184U)
							{
								if (num5 == 2702573803U)
								{
									if (text == "Tracks4")
									{
										list2.Add(64);
									}
								}
							}
							else if (text == "Tracks5")
							{
								list2.Add(80);
							}
						}
						else if (num5 <= 2736129041U)
						{
							if (num5 != 2719351422U)
							{
								if (num5 == 2736129041U)
								{
									if (text == "Tracks6")
									{
										list2.Add(96);
									}
								}
							}
							else if (text == "Tracks7")
							{
								list2.Add(112);
							}
						}
						else if (num5 != 2752906660U)
						{
							if (num5 != 2786461898U)
							{
								if (num5 == 2803239517U)
								{
									if (text == "Tracks2")
									{
										list2.Add(32);
									}
								}
							}
							else if (text == "Tracks3")
							{
								list2.Add(48);
							}
						}
						else if (text == "Tracks1")
						{
							list2.Add(16);
						}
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
					int.Parse(this.gc.rnd.RandomSelect("FloorTilesIndustrial", "RandomFloorsWalls"));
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
						int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
						this.tilemapWalls.ClearTile(m, num7, 0);
						this.tileArray[m, num7].wallMaterialOffset = 0;
						this.tileArray[m, num7].wallMaterialOffsetTop = 0;
						this.tileArray[m, num7].wallMaterial = wallMaterialType.LockdownWall;
						this.tileArray[m, num7].lockdownWall = true;
						this.gc.spawnerMain.spawnObjectReal(new Vector3((float)m * 0.64f, (float)num7 * 0.64f), null, "LockdownWall").direction = "N";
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
			int num11 = 0;
			bool flag2 = true;
			foreach (int num12 in list2)
			{
				flag2 = true;
				int num13 = 0;
				for (int num14 = 0; num14 < 160; num14++)
				{
					TileData tileData5 = this.tileArray[num12, num14];
					if (tileData5.wallMaterial != wallMaterialType.None && tileData5.wallMaterial != wallMaterialType.Border && tileData5.wallMaterial != wallMaterialType.LockdownWall)
					{
						flag2 = false;
						break;
					}
					if (tileData5.wallMaterial == wallMaterialType.Border)
					{
						num13++;
					}
					if (tileData5.floorMaterial != floorMaterialType.None && num14 > 0 && num14 < 159)
					{
						flag2 = false;
						break;
					}
				}
				if (num13 >= 158)
				{
					flag2 = false;
				}
				if (flag2)
				{
					num11 = num12;
					break;
				}
			}
			if (num11 == 0 || num11 == 159)
			{
				flag2 = false;
			}
			if (flag2)
			{
				list2.Remove(num11);
				list2.Remove(num11 + 1);
				list2.Remove(num11 - 1);
				list2.Remove(num11 + 15);
				list2.Remove(num11 + 16);
				list2.Remove(num11 + 17);
				list2.Remove(num11 - 15);
				list2.Remove(num11 - 16);
				list2.Remove(num11 - 17);
				int num15 = 0;
				for (int num16 = 16; num16 < 144; num16++)
				{
					TileData tileData6 = this.tileArray[num11, num16];
					TileData tileData7 = this.tileArray[num11 + 1, num16];
					TileData tileData8 = this.tileArray[num11 - 1, num16];
					if (tileData6.wallMaterial != wallMaterialType.Border && tileData7.wallMaterial != wallMaterialType.Border && tileData8.wallMaterial != wallMaterialType.Border && (tileData6.wallMaterial == wallMaterialType.None || tileData6.wallMaterial == wallMaterialType.Bars || tileData6.wallMaterial == wallMaterialType.BarbedWire) && (tileData7.wallMaterial == wallMaterialType.None || tileData7.wallMaterial == wallMaterialType.Bars || tileData7.wallMaterial == wallMaterialType.BarbedWire) && (tileData8.wallMaterial == wallMaterialType.None || tileData8.wallMaterial == wallMaterialType.Bars || tileData8.wallMaterial == wallMaterialType.BarbedWire) && tileData6.floorMaterial == floorMaterialType.None && tileData6.floorMaterial3 == floorMaterialType.None && tileData6.floorMaterial4 == floorMaterialType.None && !tileData6.tracks)
					{
						this.tileArray[num11, num16].dangerousToWalk = true;
						this.tileArray[num11 + 1, num16].dangerousToWalk = true;
						this.tileArray[num11 - 1, num16].dangerousToWalk = true;
						int.Parse(this.gc.rnd.RandomSelect("FloorTilesWealthy", "RandomFloorsWalls"));
						this.tilemapWalls.ClearTile(num11, num16, 0);
						this.tileArray[num11, num16].wallMaterialOffset = 0;
						this.tileArray[num11, num16].wallMaterialOffsetTop = 0;
						this.tileArray[num11, num16].wallMaterial = wallMaterialType.LockdownWall;
						this.tileArray[num11, num16].lockdownWall = true;
						this.gc.spawnerMain.spawnObjectReal(new Vector3((float)num11 * 0.64f, (float)num16 * 0.64f), null, "LockdownWall").direction = "E";
						num15++;
					}
				}
				if (num15 == 0)
				{
					n--;
				}
				else
				{
					base.StartCoroutine(this.SetLockdownWallsLate(num11, false));
					list4.Add(num11);
				}
			}
		}
		list3.Sort();
		list4.Sort();
		for (int num17 = 0; num17 < 160; num17++)
		{
			for (int num18 = 0; num18 < 160; num18++)
			{
				int num19 = 0;
				for (int num20 = 0; num20 < list3.Count - 1; num20++)
				{
					for (int num21 = 0; num21 < list4.Count - 1; num21++)
					{
						num19++;
						if (num18 > list3[num20] && num18 <= list3[num20 + 1] && num17 > list4[num21] && num17 <= list4[num21 + 1])
						{
							this.tileArray[num17, num18].lockdownZone = num19;
							if (!this.lockdownZones.Contains(num19))
							{
								this.lockdownZones.Add(num19);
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
		string text = this.gc.Choose<string>("E", "W", Array.Empty<string>());
		Vector3 vector = Vector3.zero;
		if (text == "E")
		{
			vector = new Vector2(-12.16f, (float)verticalNum * 0.64f);
		}
		else if (text == "W")
		{
			vector = new Vector2(114.56f, (float)verticalNum * 0.64f);
		}
		bool flag = false;
		bool flag2 = false;
		if (this.gc.levelTheme <= 2)
		{
			flag = true;
		}
		else if (this.gc.levelTheme >= 3)
		{
			flag2 = true;
		}
		if (this.gc.challenges.Contains("MixedUpLevels"))
		{
			flag = false;
			flag2 = false;
			if (this.gc.percentChance(50))
			{
				flag = true;
			}
			else
			{
				flag2 = true;
			}
		}
		if (flag)
		{
			ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(vector, null, "MineCart", text);
			MineCart mineCart = (MineCart)objectReal;
			this.gc.spawnerMain.SpawnDanger(objectReal, "Tracks", "TrackSize");
		}
		else if (flag2)
		{
			ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(vector, null, "Train", text);
			Train train = (Train)objectReal2;
			this.gc.spawnerMain.SpawnDanger(objectReal2, "Tracks", "TrackSize");
		}
		yield break;
	}

	public void RefreshBlockedFromPathingAgents()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.checkBlockedFromPathing)
			{
				agent.checkBlockedFromPathing = false;
				for (int j = 0; j < agent.relationships.RelList.Count; j++)
				{
					agent.relationships.RelList[j].blockedFromPathing = false;
				}
			}
		}
	}

	public bool DestroyIfBetweenWalls(Vector2 pos)
	{
		int num = (int)((pos.x + 0.32f) / 0.64f);
		int num2 = (int)((pos.y + 0.32f) / 0.64f);
		if (this.gc.streamingWorld)
		{
			if (pos.x < 0f)
			{
				num--;
			}
			if (pos.y < 0f)
			{
				num2--;
			}
		}
		int num3 = num + 1;
		int num4 = num - 1;
		int num5 = num2 + 1;
		int num6 = num2 - 1;
		int num7 = num + 1;
		int num8 = num - 1;
		int num9 = num + 1;
		int num10 = num - 1;
		int num11 = num2 + 1;
		int num12 = num2 + 1;
		int num13 = num2 - 1;
		int num14 = num2 - 1;
		TileData[,] array = this.tileArray;
		TileData[,] array2 = this.tileArray;
		TileData[,] array3 = this.tileArray;
		TileData[,] array4 = this.tileArray;
		TileData[,] array5 = this.tileArray;
		TileData[,] array6 = this.tileArray;
		TileData[,] array7 = this.tileArray;
		TileData[,] array8 = this.tileArray;
		TileData[,] array9 = this.tileArray;
		if (this.gc.streamingWorld)
		{
			StreamingTileArray streamingTileArray = this.gc.streamingWorldController.curStreamingTilemaps.streamingTileArray;
			if (this.curStreamingTileArray != null)
			{
				streamingTileArray = this.curStreamingTileArray;
				StreamingTilemaps streamingTileMaps = this.curStreamingTileArray.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray2 != null)
			{
				streamingTileArray = this.lastStreamingTileArray2;
				StreamingTilemaps streamingTileMaps2 = this.lastStreamingTileArray2.streamingTileMaps;
			}
			else if (this.lastStreamingTileArray != null)
			{
				streamingTileArray = this.lastStreamingTileArray;
				StreamingTilemaps streamingTileMaps3 = this.lastStreamingTileArray.streamingTileMaps;
			}
			TileData[,] array10 = this.GetTileArray(num, num2);
			this.curStreamingTileArray = null;
			num = this.CorrectTile(num);
			num2 = this.CorrectTile(num2);
			num3 = num + 1;
			num4 = num - 1;
			num5 = num2 + 1;
			num6 = num2 - 1;
			num7 = num + 1;
			num8 = num - 1;
			num9 = num + 1;
			num10 = num - 1;
			num11 = num2 + 1;
			num12 = num2 + 1;
			num13 = num2 - 1;
			num14 = num2 - 1;
			array2 = array10;
			array3 = array10;
			array4 = array10;
			array5 = array10;
			array6 = array10;
			array7 = array10;
			array8 = array10;
			array9 = array10;
			if (num3 == 16 && num5 == 16)
			{
				num7 = 0;
				num11 = 0;
				if (streamingTileArray.hasTileArrayNE)
				{
					array6 = streamingTileArray.tileArrayNE.tileArray;
				}
			}
			else if (num4 == -1 && num5 == 16)
			{
				num8 = 15;
				num12 = 0;
				if (streamingTileArray.hasTileArrayNW)
				{
					array7 = streamingTileArray.tileArrayNW.tileArray;
				}
			}
			else if (num3 == 16 && num5 == -1)
			{
				num9 = 0;
				num13 = 15;
				if (streamingTileArray.hasTileArraySE)
				{
					array8 = streamingTileArray.tileArraySE.tileArray;
				}
			}
			else if (num4 == -1 && num5 == -1)
			{
				num8 = 15;
				num12 = 15;
				if (streamingTileArray.hasTileArraySW)
				{
					array9 = streamingTileArray.tileArraySW.tileArray;
				}
			}
			else
			{
				if (num3 == 16)
				{
					num3 = 0;
					if (streamingTileArray.hasTileArrayE)
					{
						array2 = streamingTileArray.tileArrayE.tileArray;
					}
				}
				else if (num4 == -1)
				{
					num4 = 15;
					if (streamingTileArray.hasTileArrayW)
					{
						array3 = streamingTileArray.tileArrayW.tileArray;
					}
				}
				if (num5 == 16)
				{
					num5 = 0;
					if (streamingTileArray.hasTileArrayN)
					{
						array4 = streamingTileArray.tileArrayN.tileArray;
					}
				}
				else if (num6 == -1)
				{
					num6 = 15;
					if (streamingTileArray.hasTileArrayS)
					{
						array5 = streamingTileArray.tileArrayS.tileArray;
					}
				}
			}
		}
		if (num == 0 || num == this.gc.loadLevel.levelSizeAxis * 16 || num2 == 0 || num2 == this.gc.loadLevel.levelSizeAxis * 16)
		{
			return true;
		}
		try
		{
			if (array3[num4, num2].wallMaterial != wallMaterialType.None && (array2[num3, num2].wallMaterial != wallMaterialType.None || array6[num7, num11].wallMaterial != wallMaterialType.None || array8[num9, num13].wallMaterial != wallMaterialType.None))
			{
				return true;
			}
			if (array2[num3, num2].wallMaterial != wallMaterialType.None && (array3[num4, num2].wallMaterial != wallMaterialType.None || array7[num8, num12].wallMaterial != wallMaterialType.None || array9[num10, num14].wallMaterial != wallMaterialType.None))
			{
				return true;
			}
			if (array4[num, num5].wallMaterial != wallMaterialType.None && (array5[num, num6].wallMaterial != wallMaterialType.None || array8[num9, num13].wallMaterial != wallMaterialType.None || array9[num10, num14].wallMaterial != wallMaterialType.None))
			{
				return true;
			}
			if (array5[num, num6].wallMaterial != wallMaterialType.None && (array4[num, num5].wallMaterial != wallMaterialType.None || array6[num7, num11].wallMaterial != wallMaterialType.None || array7[num8, num12].wallMaterial != wallMaterialType.None))
			{
				return true;
			}
			if (array5[num, num6].wallMaterial != wallMaterialType.None && array4[num, num5].wallMaterial != wallMaterialType.None)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}
}
