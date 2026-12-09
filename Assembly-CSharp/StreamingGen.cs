using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StreamingGen : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	private float tileSize;

	private float halfTileSize;

	private float chunkSize;

	private float halfChunkSize;

	private WorldChunk[,] worldChunks;

	private MapChunk[,] mapChunkArray;

	private List<Chunk> levelChunks = new List<Chunk>();

	private List<GameObject> chunkList;

	private List<ChunkData> chunkListBasic;

	private List<ChunkData> chunkListBasicBackup;

	private List<GameObject> usedChunksThisLevel = new List<GameObject>();

	private List<ChunkData> usedChunksThisLevelBasic = new List<ChunkData>();

	private bool allChunksFilled;

	private int clientDifficulty;

	private int levelSizeMax;

	private int levelSizeAxis;

	private int levelSize;

	private int levelNorth;

	private int levelSouth;

	private int levelEast;

	private int levelWest;

	private bool squareMap;

	private bool placedDeportationCenter;

	private bool placedConfiscationCenter;

	public bool fillingMapChunks;

	public bool filledMapChunksTest;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.tileSize = 0.64f;
		this.halfTileSize = 0.32f;
		this.chunkSize = 10.24f;
		this.halfChunkSize = 5.12f;
	}

	public void CreateRegion()
	{
		int[,] array = new int[100, 100];
		for (int i = 0; i < 50; i++)
		{
			int num = global::UnityEngine.Random.Range(1, 99);
			int num2 = global::UnityEngine.Random.Range(1, 99);
			if (array[num, num2] == 1 || array[num + 1, num2] == 1 || array[num - 1, num2] == 1 || array[num, num2 + 1] == 1 || array[num, num2 - 1] == 1 || array[num + 1, num2 + 1] == 1 || array[num - 1, num2 - 1] == 1 || array[num + 1, num2 - 1] == 1 || array[num - 1, num2 + 1] == 1)
			{
				i--;
			}
			else
			{
				array[num, num2] = 1;
			}
		}
	}

	public void CreateTestTeleportMap()
	{
		this.filledMapChunksTest = true;
		this.CreateInitialMap("Building");
		this.FillMapChunks("Building");
	}

	public void CreateInitialMap(string mapType)
	{
		if (mapType == "Building")
		{
			global::UnityEngine.Random.InitState(1234);
		}
		this.allChunksFilled = false;
		this.levelSize = 0;
		this.levelNorth = 5;
		this.levelSouth = 5;
		this.levelEast = 5;
		this.levelWest = 5;
		this.levelSizeMax = 20;
		this.levelSizeAxis = 10;
		global::UnityEngine.Random.Range(3, 7);
		global::UnityEngine.Random.Range(3, 7);
		this.mapChunkArray = new MapChunk[this.levelSizeAxis, this.levelSizeAxis];
		for (int i = 0; i < this.levelSizeAxis; i++)
		{
			for (int j = 0; j < this.levelSizeAxis; j++)
			{
				this.mapChunkArray[i, j] = new MapChunk();
			}
		}
		this.mapChunkArray[5, 5].chunkID = 1;
		this.levelSize++;
		Debug.Log("LEVEL SIZE: " + this.levelSizeMax);
		int num = 0;
		while (this.levelSize < this.levelSizeMax)
		{
			int num2 = global::UnityEngine.Random.Range(1, 9);
			int num3 = global::UnityEngine.Random.Range(1, 9);
			string text = this.gc.Choose<string>("N", "S", new string[] { "E", "W" });
			if (this.PlaceChunk(text, num2, num3))
			{
				this.levelSize++;
				this.mapChunkArray[num2, num3];
			}
			num++;
		}
		if (this.levelNorth == 0)
		{
			this.levelNorth = 1;
		}
		if (this.levelSouth == 9)
		{
			this.levelSouth = 8;
		}
		bool flag = false;
		bool flag2 = false;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		for (int k = 1; k < this.levelSizeMax + 1; k++)
		{
			for (int l = 0; l < this.levelSizeAxis; l++)
			{
				for (int m = 0; m < this.levelSizeAxis; m++)
				{
					if (this.mapChunkArray[l, m].chunkID == k && this.gc.levelTheme != 3)
					{
						if (m == this.levelNorth && !flag2)
						{
							list3.Add(l);
							list4.Add(m);
						}
						else if (m == this.levelSouth && !flag)
						{
							list.Add(l);
							list2.Add(m);
						}
					}
				}
			}
		}
		int num4 = global::UnityEngine.Random.Range(0, list3.Count);
		this.mapChunkArray[list3[num4], list4[num4]].exitN = true;
		MapChunk mapChunk = this.mapChunkArray[list3[num4], list4[num4] - 1];
		mapChunk.chunkID = this.levelSize + 1;
		mapChunk.exitS = true;
		mapChunk.special = "LevelEnd";
		this.levelSize++;
		int num5 = global::UnityEngine.Random.Range(0, list.Count);
		this.mapChunkArray[list[num5], list2[num5]].exitS = true;
		MapChunk mapChunk2 = this.mapChunkArray[list[num5], list2[num5] + 1];
		mapChunk2.chunkID = this.levelSize + 1;
		mapChunk2.exitN = true;
		mapChunk2.special = "LevelStart";
		this.levelSize++;
	}

	public bool PlaceChunk(string chunkExit, int chunkX, int chunkY)
	{
		bool flag = true;
		if (chunkExit == "N" && chunkY == 1)
		{
			flag = false;
		}
		else if (chunkExit == "S" && chunkY == 8)
		{
			flag = false;
		}
		else if (chunkExit == "E" && chunkX == 8)
		{
			flag = false;
		}
		else if (chunkExit == "W" && chunkX == 1)
		{
			flag = false;
		}
		if (flag && this.mapChunkArray[chunkX, chunkY].chunkID != 0)
		{
			flag = true;
			if (chunkExit == "N" && this.mapChunkArray[chunkX, chunkY - 1].chunkID != 0)
			{
				flag = false;
			}
			else if (chunkExit == "S" && this.mapChunkArray[chunkX, chunkY + 1].chunkID != 0)
			{
				flag = false;
			}
			else if (chunkExit == "E" && this.mapChunkArray[chunkX + 1, chunkY].chunkID != 0)
			{
				flag = false;
			}
			else if (chunkExit == "W" && this.mapChunkArray[chunkX - 1, chunkY].chunkID != 0)
			{
				flag = false;
			}
			if (flag)
			{
				if (chunkExit == "N")
				{
					this.mapChunkArray[chunkX, chunkY].exitN = true;
					this.mapChunkArray[chunkX, chunkY - 1].chunkID = this.levelSize + 1;
					this.mapChunkArray[chunkX, chunkY - 1].exitS = true;
					if (chunkY - 1 < this.levelNorth)
					{
						this.levelNorth = chunkY - 1;
					}
					if (chunkX > this.levelEast && chunkX < 9)
					{
						this.levelEast = chunkX;
					}
					if (chunkX < this.levelWest && chunkX > 0)
					{
						this.levelWest = chunkX;
					}
				}
				else if (chunkExit == "S")
				{
					this.mapChunkArray[chunkX, chunkY].exitS = true;
					this.mapChunkArray[chunkX, chunkY + 1].chunkID = this.levelSize + 1;
					this.mapChunkArray[chunkX, chunkY + 1].exitN = true;
					if (chunkY + 1 > this.levelSouth)
					{
						this.levelSouth = chunkY + 1;
					}
					if (chunkX > this.levelEast && chunkX < 9)
					{
						this.levelEast = chunkX;
					}
					if (chunkX < this.levelWest && chunkX > 0)
					{
						this.levelWest = chunkX;
					}
				}
				else if (chunkExit == "E")
				{
					this.mapChunkArray[chunkX, chunkY].exitE = true;
					this.mapChunkArray[chunkX + 1, chunkY].chunkID = this.levelSize + 1;
					this.mapChunkArray[chunkX + 1, chunkY].exitW = true;
					if (chunkX + 1 > this.levelEast)
					{
						this.levelEast = chunkX + 1;
					}
					if (chunkY < this.levelNorth && chunkY > 0)
					{
						this.levelNorth = chunkY;
					}
					if (chunkY > this.levelSouth && chunkY < 9)
					{
						this.levelSouth = chunkY;
					}
				}
				else if (chunkExit == "W")
				{
					this.mapChunkArray[chunkX, chunkY].exitW = true;
					this.mapChunkArray[chunkX - 1, chunkY].chunkID = this.levelSize + 1;
					this.mapChunkArray[chunkX - 1, chunkY].exitE = true;
					if (chunkX - 1 < this.levelWest)
					{
						this.levelWest = chunkX - 1;
					}
					if (chunkY < this.levelNorth && chunkY > 0)
					{
						this.levelNorth = chunkY;
					}
					if (chunkY > this.levelSouth && chunkY < 9)
					{
						this.levelSouth = chunkY;
					}
				}
			}
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	public void FillMapChunks(string fillType)
	{
		this.fillingMapChunks = true;
		this.worldChunks = new WorldChunk[10, 10];
		for (int i = 0; i < 10; i++)
		{
			for (int j = 0; j < 10; j++)
			{
				this.worldChunks[i, j] = new WorldChunk();
			}
		}
		for (int k = 0; k < this.levelSizeAxis; k++)
		{
			for (int l = 0; l < this.levelSizeAxis; l++)
			{
				if (this.mapChunkArray[k, l].chunkID == 0)
				{
					this.mapChunkArray[k, l].filled = true;
				}
			}
		}
		base.StartCoroutine(this.FillMapChunks2(fillType));
	}

	private IEnumerator FillMapChunks2(string fillType)
	{
		while (this.gc.loadLevel.GetChunkListStreaming() == null)
		{
			yield return null;
		}
		this.chunkListBasic = this.gc.loadLevel.GetChunkListStreaming();
		this.chunkListBasicBackup = this.gc.loadLevel.GetChunkListStreamingBackup();
		Debug.LogError(string.Concat(new object[]
		{
			"A: ",
			Time.timeSinceLevelLoad,
			" - ",
			Time.realtimeSinceStartup
		}));
		int longChunks = 0;
		int hugeChunks = 0;
		int longTries = 0;
		int hugeTries = 0;
		int totalQuests = this.gc.quests.totalQuests;
		int triesCount = 0;
		float maxChunkTime = 0.02f;
		float num = Time.realtimeSinceStartup;
		global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum);
		while (!this.allChunksFilled)
		{
			int num2 = triesCount;
			triesCount = num2 + 1;
			this.allChunksFilled = true;
			for (int i = 0; i < this.levelSizeAxis; i++)
			{
				for (int j = 0; j < this.levelSizeAxis; j++)
				{
					MapChunk mapChunk = this.mapChunkArray[i, j];
					if (mapChunk.chunkID != 0 && !mapChunk.filled && (!this.gc.customLevel || this.gc.customRandomLevel || mapChunk.chunkMainTile))
					{
						this.allChunksFilled = false;
					}
				}
			}
			if (!this.allChunksFilled)
			{
				int num3 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				int num4 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				if (!this.mapChunkArray[num3, num4].filled)
				{
					MapChunk mapChunk2 = this.mapChunkArray[num3, num4];
					if (mapChunk2.chunkID != 0 && !mapChunk2.filled && (!this.gc.customLevel || this.gc.customRandomLevel || mapChunk2.chunkMainTile))
					{
						mapChunk2.filled = true;
						int num5 = 0;
						string text = "Normal";
						string text2 = "Normal";
						int num6 = 0;
						int num7 = 1;
						bool exitN = mapChunk2.exitN;
						bool exitS = mapChunk2.exitS;
						bool exitE = mapChunk2.exitE;
						bool exitW = mapChunk2.exitW;
						int num8 = 0;
						int num9 = 0;
						if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
						{
							if (mapChunk2.chunkShape == 5 || mapChunk2.chunkShape == 6)
							{
								num8 = 1;
								if (mapChunk2.chunkShape == 5)
								{
									if (mapChunk2.chunkRotate == 0)
									{
										num9 = 1;
									}
									else if (mapChunk2.chunkRotate == 1)
									{
										num9 = 2;
									}
								}
								else if (mapChunk2.chunkShape == 6)
								{
									num9 = 4;
								}
							}
						}
						else if (mapChunk2.special == "" && mapChunk2.functionType == "")
						{
							if ((hugeChunks == 0 || (this.gc.levelTheme == 3 && hugeChunks < 2) || (this.gc.levelTheme == 4 && hugeChunks < 4) || (this.gc.levelTheme == 5 && hugeChunks < 2)) && hugeTries < 50)
							{
								num8 = 1;
								num9 = 4;
								num2 = hugeTries;
								hugeTries = num2 + 1;
							}
							else if ((longChunks == 0 || (this.gc.levelTheme == 3 && longChunks < 2) || (this.gc.levelTheme == 4 && longChunks < 4) || (this.gc.levelTheme == 5 && longChunks < 2)) && longTries < 50)
							{
								num8 = 1;
								num9 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								num2 = longTries;
								longTries = num2 + 1;
							}
							else if (longChunks >= 3 && hugeChunks >= 2)
							{
								num8 = 0;
							}
							else
							{
								num8 = this.gc.Choose<int>(0, 0, new int[] { 0, 1 });
								if (longChunks < 3 && hugeChunks < 2)
								{
									num9 = this.gc.Choose<int>(0, 1, new int[] { 2, 3, 4 });
								}
								else if (longChunks < 3 && hugeChunks >= 2)
								{
									num9 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								}
								else if (longChunks >= 3 && hugeChunks < 2)
								{
									num9 = 4;
								}
							}
						}
						float num10 = 0f;
						float num11 = 0f;
						bool flag = false;
						if (num8 == 1 && ((num3 > 0 && num4 > 0 && num3 < this.levelSizeAxis - 1 && num4 < this.levelSizeAxis - 1 && mapChunk2.special == "") || mapChunk2.customLevelChunk || mapChunk2.randomTile))
						{
							if (num9 == 0)
							{
								MapChunk mapChunk3 = this.mapChunkArray[num3, num4 + 1];
								if ((mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num5 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = 0;
									}
									num7 = 1;
									num10 = 0f;
									num11 = -this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedS = true;
									mapChunk3.blockedN = true;
									num2 = longChunks;
									longChunks = num2 + 1;
									flag = true;
								}
							}
							else if (num9 == 1)
							{
								MapChunk mapChunk3 = this.mapChunkArray[num3, num4 - 1];
								if ((mapChunk2.exitN && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num5 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = 0;
									}
									num7 = 1;
									num10 = 0f;
									num11 = this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedN = true;
									mapChunk3.blockedS = true;
									num2 = longChunks;
									longChunks = num2 + 1;
									flag = true;
								}
							}
							else if (num9 == 2)
							{
								MapChunk mapChunk3 = this.mapChunkArray[num3 + 1, num4];
								if ((mapChunk2.exitE && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num5 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = 1;
									}
									num7 = 1;
									num10 = this.halfChunkSize;
									num11 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedE = true;
									mapChunk3.blockedW = true;
									num2 = longChunks;
									longChunks = num2 + 1;
									flag = true;
								}
							}
							else if (num9 == 3)
							{
								MapChunk mapChunk3 = this.mapChunkArray[num3 - 1, num4];
								if ((mapChunk2.exitW && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num5 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = 1;
									}
									num7 = 1;
									num10 = -this.halfChunkSize;
									num11 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedW = true;
									mapChunk3.blockedE = true;
									num2 = longChunks;
									longChunks = num2 + 1;
									flag = true;
								}
							}
							else if (num9 == 4)
							{
								MapChunk mapChunk3;
								MapChunk mapChunk4;
								MapChunk mapChunk5;
								if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									mapChunk3 = this.mapChunkArray[num3 + 1, num4];
									mapChunk4 = this.mapChunkArray[num3, num4 - 1];
									mapChunk5 = this.mapChunkArray[num3 + 1, num4 - 1];
								}
								else
								{
									mapChunk3 = this.mapChunkArray[num3 + 1, num4];
									mapChunk4 = this.mapChunkArray[num3, num4 + 1];
									mapChunk5 = this.mapChunkArray[num3 + 1, num4 + 1];
								}
								if ((mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == "" && mapChunk3.functionType == "" && mapChunk2.sector == mapChunk3.sector && !mapChunk4.filled && mapChunk4.special == "" && mapChunk4.functionType == "" && mapChunk2.sector == mapChunk4.sector && !mapChunk5.filled && mapChunk5.special == "" && mapChunk5.functionType == "" && mapChunk2.sector == mapChunk5.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									if (!mapChunk2.customLevelChunk)
									{
										bool randomTile = mapChunk2.randomTile;
									}
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									this.SetMultiChunkID(mapChunk4.chunkID, mapChunk2.chunkID);
									this.SetMultiChunkID(mapChunk5.chunkID, mapChunk2.chunkID);
									mapChunk3.filled = true;
									mapChunk3.chunkID = mapChunk2.chunkID;
									mapChunk4.filled = true;
									mapChunk4.chunkID = mapChunk2.chunkID;
									mapChunk5.filled = true;
									mapChunk5.chunkID = mapChunk2.chunkID;
									num5 = 6;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num6 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									num7 = 1;
									num10 = this.halfChunkSize;
									if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
									{
										num11 = this.halfChunkSize;
									}
									else
									{
										num11 = -this.halfChunkSize;
									}
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
										mapChunk4.exitN = true;
										mapChunk4.exitS = true;
										mapChunk4.exitE = true;
										mapChunk4.exitW = true;
										mapChunk5.exitN = true;
										mapChunk5.exitS = true;
										mapChunk5.exitE = true;
										mapChunk5.exitW = true;
									}
									else
									{
										mapChunk2.exitE = true;
										mapChunk2.exitS = true;
										mapChunk3.exitW = true;
										mapChunk3.exitS = true;
										mapChunk4.exitN = true;
										mapChunk4.exitE = true;
										mapChunk5.exitN = true;
										mapChunk5.exitW = true;
									}
									mapChunk2.blockedS = true;
									mapChunk2.blockedE = true;
									mapChunk3.blockedS = true;
									mapChunk3.blockedW = true;
									mapChunk4.blockedN = true;
									mapChunk4.blockedE = true;
									mapChunk5.blockedN = true;
									mapChunk5.blockedW = true;
									num2 = hugeChunks;
									hugeChunks = num2 + 1;
									flag = true;
								}
							}
							if (num7 == 0)
							{
								num8 = 0;
							}
							else if (this.gc.levelShape == 0)
							{
								mapChunk2.exitN = true;
								mapChunk2.exitS = true;
								mapChunk2.exitE = true;
								mapChunk2.exitW = true;
							}
						}
						if (!flag && num8 != 0)
						{
							mapChunk2.filled = false;
						}
						else
						{
							if (num8 == 0)
							{
								if (mapChunk2.customLevelChunk)
								{
									num5 = 0;
									text = mapChunk2.chunkDirX;
									text2 = mapChunk2.chunkDirY;
									num6 = mapChunk2.chunkRotate;
								}
								else if (exitN && exitS && exitE && exitW)
								{
									num5 = 0;
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
								}
								else if (!exitN && exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 1;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									if (num5 == 0)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 1;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Reverse";
									if (num5 == 0)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 1;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Reverse";
									num6 = 1;
									if (num5 == 0)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 1;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									num6 = 1;
									if (num5 == 0)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (!exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 2;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = 0;
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									num6 = 1;
									if (num5 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 2;
									}
									else if (this.squareMap)
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 0, new int[] { 2 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									if (num5 == 0)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
								}
								else if (!exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 3;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Normal";
									if (num5 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									else if (num5 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
								}
								else if (!exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 3;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Normal";
									if (num5 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									else if (num5 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
								}
								else if (exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 3;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Reverse";
									if (num5 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									else if (num5 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
								}
								else if (exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 3;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Reverse";
									if (num5 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
										num6 = this.gc.Choose<int>(0, 1, Array.Empty<int>());
									}
									else if (num5 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
								}
								else if (!exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 4;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									if (num5 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num5 == 2)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
									else if (num5 == 3)
									{
										if (text == "Normal")
										{
											mapChunk2.exitE = true;
										}
										else if (text == "Reverse")
										{
											mapChunk2.exitW = true;
										}
									}
								}
								else if (exitN && !exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 4;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Reverse";
									if (num5 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num5 == 2)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
									else if (num5 == 3)
									{
										if (text == "Normal")
										{
											mapChunk2.exitE = true;
										}
										else if (text == "Reverse")
										{
											mapChunk2.exitW = true;
										}
									}
								}
								else if (!exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 4;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Normal";
									num6 = 1;
									if (num5 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num5 == 2)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
									else if (num5 == 3)
									{
										if (text2 == "Normal")
										{
											mapChunk2.exitS = true;
										}
										else if (text2 == "Reverse")
										{
											mapChunk2.exitN = true;
										}
									}
								}
								else if (!exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num5 = 4;
									}
									else if (this.squareMap)
									{
										num5 = 0;
									}
									else
									{
										num5 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									text2 = "Reverse";
									num6 = 1;
									if (num5 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num5 == 2)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
									}
									else if (num5 == 3)
									{
										if (text2 == "Normal")
										{
											mapChunk2.exitS = true;
										}
										else if (text2 == "Reverse")
										{
											mapChunk2.exitN = true;
										}
									}
								}
							}
							if (mapChunk2.special == "LevelStart")
							{
								num5 = 10;
								mapChunk2.exitN = true;
								mapChunk2.exitS = false;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
								text2 = "Reverse";
								num6 = 0;
							}
							else if (mapChunk2.special == "LevelEnd")
							{
								num5 = 11;
								mapChunk2.exitN = false;
								mapChunk2.exitS = true;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", Array.Empty<string>());
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "Canal")
							{
								num5 = 12;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalBridge")
							{
								num5 = 13;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalEndE")
							{
								num5 = 14;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalEndW")
							{
								num5 = 15;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalCross")
							{
								num5 = 16;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalNS")
							{
								num5 = 17;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalEndN")
							{
								num5 = 18;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalEndS")
							{
								num5 = 19;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							else if (mapChunk2.special == "CanalBridgeNS")
							{
								num5 = 20;
								text = "Normal";
								text2 = "Normal";
								num6 = 0;
							}
							if (this.gc.levelTheme == 2)
							{
								if (num5 >= 1 && num5 <= 4)
								{
									num5 = 0;
								}
							}
							else if (this.gc.levelTheme == 3)
							{
								if (num4 < 9)
								{
									if (this.mapChunkArray[num3, num4 + 1].special.Contains("Canal") && this.mapChunkArray[num3, num4].special == "")
									{
										num5 = 0;
									}
								}
								else if (num4 > 0 && this.mapChunkArray[num3, num4 - 1].special.Contains("Canal") && this.mapChunkArray[num3, num4].special == "")
								{
									num5 = 0;
								}
								if (num3 < 9)
								{
									if (this.mapChunkArray[num3 + 1, num4].special.Contains("Canal") && this.mapChunkArray[num3, num4].special == "")
									{
										num5 = 0;
									}
								}
								else if (num3 > 0 && this.mapChunkArray[num3 - 1, num4].special.Contains("Canal") && this.mapChunkArray[num3, num4].special == "")
								{
									num5 = 0;
								}
							}
							else if (this.gc.levelTheme == 4)
							{
								if (num5 >= 1 && num5 <= 4)
								{
									num5 = 0;
								}
							}
							else if (this.gc.levelTheme == 5 && num5 >= 1 && num5 <= 4)
							{
								num5 = 0;
							}
							ChunkData chunkData = null;
							chunkData = this.chunkListBasic[0];
							bool flag2 = false;
							bool flag3 = false;
							Vector3 vector = new Vector2(this.chunkSize * (float)num3 - this.halfTileSize + this.halfChunkSize + num10, -this.chunkSize * (float)num4 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize + num11);
							int num12 = 0;
							bool flag4 = false;
							bool flag5 = false;
							while (!flag2)
							{
								List<ChunkData> list = this.chunkListBasic;
								if (num12 > 50 && this.gc.sessionDataBig.useOnlyChunkPackChunks)
								{
									list = this.chunkListBasicBackup;
								}
								if (mapChunk2.customLevelChunk)
								{
									bool flag6 = false;
									foreach (ChunkData chunkData2 in list)
									{
										if (chunkData2.chunkName == mapChunk2.chunkName)
										{
											chunkData = chunkData2;
											flag6 = true;
											break;
										}
									}
									if (!flag6)
									{
										foreach (ChunkData chunkData3 in this.gc.loadLevel.customLevel.chunkList)
										{
											if (chunkData3.chunkName == mapChunk2.chunkName)
											{
												chunkData = chunkData3;
												flag6 = true;
												break;
											}
										}
									}
									flag2 = true;
								}
								else if (this.gc.customLevel && !this.gc.customRandomLevel && !mapChunk2.customLevelChunk && !mapChunk2.randomTile)
								{
									flag2 = true;
									flag3 = true;
								}
								else
								{
									int num13 = global::UnityEngine.Random.Range(0, list.Count);
									ChunkData chunkData4 = list[num13];
									bool flag7 = false;
									if (this.gc.levelTheme == 4)
									{
										if (!this.placedDeportationCenter && !flag4 && !flag7)
										{
											flag4 = true;
											List<ChunkData> list2 = new List<ChunkData>();
											for (int k = 0; k < list.Count; k++)
											{
												if (list[k].description == "DeportationCenter" && num5 == list[k].shape)
												{
													list2.Add(list[k]);
												}
											}
											if (list2.Count > 0)
											{
												chunkData4 = list2[global::UnityEngine.Random.Range(0, list2.Count)];
												flag7 = true;
											}
										}
										if (!this.placedConfiscationCenter && !flag5 && !flag7)
										{
											flag5 = true;
											List<ChunkData> list3 = new List<ChunkData>();
											for (int l = 0; l < list.Count; l++)
											{
												if (list[l].description == "ConfiscationCenter" && num5 == list[l].shape)
												{
													list3.Add(list[l]);
												}
											}
											if (list3.Count > 0)
											{
												chunkData4 = list3[global::UnityEngine.Random.Range(0, list3.Count)];
												flag7 = true;
											}
										}
									}
									if (flag7)
									{
										flag2 = true;
									}
									else if (chunkData4 == null)
									{
										flag2 = false;
									}
									else if (num12 < 500 && chunkData4.shape == num5 && this.CanUseChunk(null, chunkData4, true, num13, num5, vector) && chunkData4.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									else if (num12 >= 500 && chunkData4.shape == num5 && this.CanUseChunk(null, chunkData4, false, num13, num5, vector) && chunkData4.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									if (flag2)
									{
										chunkData = chunkData4;
										if (!this.gc.sessionData.usedChunks.Contains(num13))
										{
											this.gc.sessionData.usedChunks.Add(num13);
										}
										this.usedChunksThisLevelBasic.Add(chunkData);
									}
									num12++;
								}
							}
							if (!flag3)
							{
								this.worldChunks[num3, num4].chunkName = chunkData.chunkName;
								this.worldChunks[num3, num4].chunkShape = chunkData.shape;
								if (text == "Normal")
								{
									this.worldChunks[num3, num4].chunkDirX = 0;
								}
								else
								{
									this.worldChunks[num3, num4].chunkDirX = 1;
								}
								if (text2 == "Normal")
								{
									this.worldChunks[num3, num4].chunkDirY = 0;
								}
								else
								{
									this.worldChunks[num3, num4].chunkDirY = 1;
								}
								this.worldChunks[num3, num4].chunkRotate = num6;
								this.worldChunks[num3, num4].chunkCorner = 0;
								if (num8 == 1)
								{
									if (num9 == 0)
									{
										this.worldChunks[num3, num4 + 1].chunkName = this.worldChunks[num3, num4].chunkName;
										this.worldChunks[num3, num4 + 1].chunkShape = this.worldChunks[num3, num4].chunkShape;
										this.worldChunks[num3, num4 + 1].chunkDirX = this.worldChunks[num3, num4].chunkDirX;
										this.worldChunks[num3, num4 + 1].chunkDirY = this.worldChunks[num3, num4].chunkDirY;
										this.worldChunks[num3, num4 + 1].chunkRotate = this.worldChunks[num3, num4].chunkRotate;
										this.worldChunks[num3, num4].chunkCorner = 1;
										this.worldChunks[num3, num4 + 1].chunkCorner = 0;
									}
									else if (num9 == 1)
									{
										this.worldChunks[num3, num4 - 1].chunkName = this.worldChunks[num3, num4].chunkName;
										this.worldChunks[num3, num4 - 1].chunkShape = this.worldChunks[num3, num4].chunkShape;
										this.worldChunks[num3, num4 - 1].chunkDirX = this.worldChunks[num3, num4].chunkDirX;
										this.worldChunks[num3, num4 - 1].chunkDirY = this.worldChunks[num3, num4].chunkDirY;
										this.worldChunks[num3, num4 - 1].chunkRotate = this.worldChunks[num3, num4].chunkRotate;
										this.worldChunks[num3, num4].chunkCorner = 0;
										this.worldChunks[num3, num4 - 1].chunkCorner = 1;
									}
									else if (num9 == 2)
									{
										this.worldChunks[num3 + 1, num4].chunkName = this.worldChunks[num3, num4].chunkName;
										this.worldChunks[num3 + 1, num4].chunkShape = this.worldChunks[num3, num4].chunkShape;
										this.worldChunks[num3 + 1, num4].chunkDirX = this.worldChunks[num3, num4].chunkDirX;
										this.worldChunks[num3 + 1, num4].chunkDirY = this.worldChunks[num3, num4].chunkDirY;
										this.worldChunks[num3 + 1, num4].chunkRotate = this.worldChunks[num3, num4].chunkRotate;
										this.worldChunks[num3, num4].chunkCorner = 0;
										this.worldChunks[num3 + 1, num4].chunkCorner = 1;
									}
									else if (num9 == 3)
									{
										this.worldChunks[num3 - 1, num4].chunkName = this.worldChunks[num3, num4].chunkName;
										this.worldChunks[num3 - 1, num4].chunkShape = this.worldChunks[num3, num4].chunkShape;
										this.worldChunks[num3 - 1, num4].chunkDirX = this.worldChunks[num3, num4].chunkDirX;
										this.worldChunks[num3 - 1, num4].chunkDirY = this.worldChunks[num3, num4].chunkDirY;
										this.worldChunks[num3 - 1, num4].chunkRotate = this.worldChunks[num3, num4].chunkRotate;
										this.worldChunks[num3, num4].chunkCorner = 1;
										this.worldChunks[num3 - 1, num4].chunkCorner = 0;
									}
									else if (num9 == 4)
									{
										this.worldChunks[num3 + 1, num4].chunkName = this.worldChunks[num3, num4].chunkName;
										this.worldChunks[num3, num4 + 1].chunkName = this.worldChunks[num3, num4].chunkName;
										this.worldChunks[num3 + 1, num4 + 1].chunkName = this.worldChunks[num3, num4].chunkName;
										this.worldChunks[num3 + 1, num4].chunkShape = this.worldChunks[num3, num4].chunkShape;
										this.worldChunks[num3, num4 + 1].chunkShape = this.worldChunks[num3, num4].chunkShape;
										this.worldChunks[num3 + 1, num4 + 1].chunkShape = this.worldChunks[num3, num4].chunkShape;
										this.worldChunks[num3 + 1, num4].chunkDirX = this.worldChunks[num3, num4].chunkDirX;
										this.worldChunks[num3, num4 + 1].chunkDirX = this.worldChunks[num3, num4].chunkDirX;
										this.worldChunks[num3 + 1, num4 + 1].chunkDirX = this.worldChunks[num3, num4].chunkDirX;
										this.worldChunks[num3 + 1, num4].chunkDirY = this.worldChunks[num3, num4].chunkDirY;
										this.worldChunks[num3, num4 + 1].chunkDirY = this.worldChunks[num3, num4].chunkDirY;
										this.worldChunks[num3 + 1, num4 + 1].chunkDirY = this.worldChunks[num3, num4].chunkDirY;
										this.worldChunks[num3 + 1, num4].chunkRotate = this.worldChunks[num3, num4].chunkRotate;
										this.worldChunks[num3, num4 + 1].chunkRotate = this.worldChunks[num3, num4].chunkRotate;
										this.worldChunks[num3 + 1, num4 + 1].chunkRotate = this.worldChunks[num3, num4].chunkRotate;
										this.worldChunks[num3, num4].chunkCorner = 2;
										this.worldChunks[num3 + 1, num4].chunkCorner = 3;
										this.worldChunks[num3, num4 + 1].chunkCorner = 0;
										this.worldChunks[num3 + 1, num4 + 1].chunkCorner = 1;
									}
								}
							}
						}
					}
				}
			}
			if (Time.realtimeSinceStartup - num > maxChunkTime)
			{
				yield return null;
				num = Time.realtimeSinceStartup;
			}
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + triesCount);
		}
		WorldChunk[,] array = new WorldChunk[10, 10];
		for (int m = 0; m < 10; m++)
		{
			for (int n = 0; n < 10; n++)
			{
				array[m, n] = this.worldChunks[m, 9 - n];
			}
		}
		Debug.LogError(string.Concat(new object[]
		{
			"B: ",
			Time.timeSinceLevelLoad,
			" - ",
			Time.realtimeSinceStartup
		}));
		for (int num14 = 0; num14 < 10; num14++)
		{
			for (int num15 = 0; num15 < 10; num15++)
			{
				if (array[num14, num15].chunkName != "" && array[num14, num15].chunkName != null)
				{
					if (fillType == "Main")
					{
						this.gc.streamingWorldController.worldChunks[num14 + 3, num15 + 3] = array[num14, num15];
					}
					else if (fillType == "Building")
					{
						this.gc.streamingWorldController.worldChunks[num14 + 99, num15 + 99] = array[num14, num15];
					}
				}
			}
		}
		this.fillingMapChunks = false;
		yield break;
	}

	public bool CanUseChunk(GameObject myChunkGo, ChunkData myChunkBasic, bool checkSessionData, int randChunkNum, int chunkShape, Vector3 myNewPos)
	{
		Chunk chunk = null;
		string text;
		if (this.gc.basicSpawns)
		{
			text = myChunkBasic.description;
		}
		else
		{
			chunk = myChunkGo.GetComponent<Chunk>();
			text = chunk.description;
		}
		int num = 0;
		if (checkSessionData && this.gc.sessionData.usedChunks.Contains(randChunkNum))
		{
			return false;
		}
		if (this.gc.basicSpawns)
		{
			using (List<ChunkData>.Enumerator enumerator = this.usedChunksThisLevelBasic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ChunkData chunkData = enumerator.Current;
					if (text == chunkData.description && checkSessionData)
					{
						num++;
					}
					if (text != "Generic" && text != "Lake" && myChunkBasic == chunkData)
					{
						return false;
					}
				}
				goto IL_013B;
			}
		}
		foreach (GameObject gameObject in this.usedChunksThisLevel)
		{
			Chunk component = gameObject.GetComponent<Chunk>();
			if (text == component.description && checkSessionData)
			{
				num++;
			}
			if (text != "Generic" && text != "Lake" && chunk == component)
			{
				return false;
			}
		}
		IL_013B:
		if (this.gc.levelTheme == 0 && text != "Generic")
		{
			if (text == "Island" || text == "Lake" || text == "Cabin" || text == "HedgeMaze" || text == "MilitaryOutpost" || text == "Cave" || text == "Greenhouse" || text == "Farm" || text == "Arena" || text == "DanceClub" || text == "MusicHall" || text == "Arcade" || text == "Hotel" || text == "IceRink" || text == "Mall" || text == "MovieTheater" || text == "TVStation" || text == "CityPark" || text == "Church" || text == "GatedCommunity" || text == "Mansion" || text == "Bathhouse" || text == "Zoo" || text == "PrivateClub" || text == "ConfiscationCenter" || text == "DeportationCenter" || text == "PoliceOutpost" || text == "HouseUptown" || text == "Pit" || text == "FireStation" || text == "PodiumPark" || text == "MayorOffice" || text == "MayorHouse" || text == "PoliceStation")
			{
				return false;
			}
			if (num >= 3 && (text == "Apartments" || text == "DrugDen" || text == "House" || text == "OfficeBuilding" || text == "Shack"))
			{
				return false;
			}
			if (num >= 2 && (text == "Armory" || text == "Bar" || text == "Casino" || text == "Lab"))
			{
				return false;
			}
			if (num >= 1 && (text == "Bank" || text == "Bathroom" || text == "Graveyard" || text == "Hideout" || text == "Hospital" || text == "PoliceStation" || text == "Prison" || text == "Shop" || text == "SlaveShop"))
			{
				return false;
			}
		}
		return true;
	}

	public void SetMultiChunkID(int chunkIDOld, int chunkIDNew)
	{
	}
}
