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

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.tileSize = 0.64f;
		this.halfTileSize = 0.32f;
		this.chunkSize = 10.24f;
		this.halfChunkSize = 5.12f;
		this.worldChunks = new WorldChunk[10, 10];
		for (int i = 0; i < 10; i++)
		{
			for (int j = 0; j < 10; j++)
			{
				this.worldChunks[i, j] = new WorldChunk();
			}
		}
	}

	public void CreateInitialMap()
	{
		this.allChunksFilled = false;
		this.levelSize = 0;
		this.levelNorth = 5;
		this.levelSouth = 5;
		this.levelEast = 5;
		this.levelWest = 5;
		this.levelSizeMax = 20;
		this.levelSizeAxis = 10;
		int num = global::UnityEngine.Random.Range(3, 7);
		int num2 = global::UnityEngine.Random.Range(3, 7);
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
		int num3 = 0;
		while (this.levelSize < this.levelSizeMax)
		{
			int num4 = global::UnityEngine.Random.Range(1, 9);
			int num5 = global::UnityEngine.Random.Range(1, 9);
			string text = this.gc.Choose<string>("N", "S", new string[] { "E", "W" });
			if (this.PlaceChunk(text, num4, num5))
			{
				this.levelSize++;
				MapChunk mapChunk = this.mapChunkArray[num4, num5];
			}
			num3++;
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
					MapChunk mapChunk2 = this.mapChunkArray[l, m];
					if (mapChunk2.chunkID == k && this.gc.levelTheme != 3)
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
		int num6 = global::UnityEngine.Random.Range(0, list3.Count);
		MapChunk mapChunk3 = this.mapChunkArray[list3[num6], list4[num6]];
		mapChunk3.exitN = true;
		MapChunk mapChunk4 = this.mapChunkArray[list3[num6], list4[num6] - 1];
		mapChunk4.chunkID = this.levelSize + 1;
		mapChunk4.exitS = true;
		mapChunk4.special = "LevelEnd";
		this.levelSize++;
		int num7 = global::UnityEngine.Random.Range(0, list.Count);
		MapChunk mapChunk5 = this.mapChunkArray[list[num7], list2[num7]];
		mapChunk5.exitS = true;
		MapChunk mapChunk6 = this.mapChunkArray[list[num7], list2[num7] + 1];
		mapChunk6.chunkID = this.levelSize + 1;
		mapChunk6.exitN = true;
		mapChunk6.special = "LevelStart";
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

	public void FillMapChunks()
	{
		for (int i = 0; i < this.levelSizeAxis; i++)
		{
			for (int j = 0; j < this.levelSizeAxis; j++)
			{
				if (this.mapChunkArray[i, j].chunkID == 0)
				{
					this.mapChunkArray[i, j].filled = true;
				}
			}
		}
		base.StartCoroutine(this.FillMapChunks2());
	}

	private IEnumerator FillMapChunks2()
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
		int maxQuests = this.gc.quests.totalQuests;
		int triesCount = 0;
		float maxChunkTime = 0.02f;
		float chunkStartTime = Time.realtimeSinceStartup;
		global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum);
		while (!this.allChunksFilled)
		{
			triesCount++;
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
				int num = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				int num2 = global::UnityEngine.Random.Range(0, this.levelSizeAxis);
				if (!this.mapChunkArray[num, num2].filled)
				{
					MapChunk mapChunk2 = this.mapChunkArray[num, num2];
					if (mapChunk2.chunkID != 0 && !mapChunk2.filled && (!this.gc.customLevel || this.gc.customRandomLevel || mapChunk2.chunkMainTile))
					{
						mapChunk2.filled = true;
						int num3 = 0;
						string text = "Normal";
						string text2 = "Normal";
						int num4 = 0;
						int num5 = 1;
						bool exitN = mapChunk2.exitN;
						bool exitS = mapChunk2.exitS;
						bool exitE = mapChunk2.exitE;
						bool exitW = mapChunk2.exitW;
						int num6 = 0;
						int num7 = 0;
						if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
						{
							if (mapChunk2.chunkShape == 5 || mapChunk2.chunkShape == 6)
							{
								num6 = 1;
								if (mapChunk2.chunkShape == 5)
								{
									if (mapChunk2.chunkRotate == 0)
									{
										num7 = 1;
									}
									else if (mapChunk2.chunkRotate == 1)
									{
										num7 = 2;
									}
								}
								else if (mapChunk2.chunkShape == 6)
								{
									num7 = 4;
								}
							}
						}
						else if (mapChunk2.special == string.Empty && mapChunk2.functionType == string.Empty)
						{
							if ((hugeChunks == 0 || (this.gc.levelTheme == 3 && hugeChunks < 2) || (this.gc.levelTheme == 4 && hugeChunks < 4) || (this.gc.levelTheme == 5 && hugeChunks < 2)) && hugeTries < 50)
							{
								num6 = 1;
								num7 = 4;
								hugeTries++;
							}
							else if ((longChunks == 0 || (this.gc.levelTheme == 3 && longChunks < 2) || (this.gc.levelTheme == 4 && longChunks < 4) || (this.gc.levelTheme == 5 && longChunks < 2)) && longTries < 50)
							{
								num6 = 1;
								num7 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								longTries++;
							}
							else if (longChunks >= 3 && hugeChunks >= 2)
							{
								num6 = 0;
							}
							else
							{
								num6 = this.gc.Choose<int>(0, 0, new int[] { 0, 1 });
								if (longChunks < 3 && hugeChunks < 2)
								{
									num7 = this.gc.Choose<int>(0, 1, new int[] { 2, 3, 4 });
								}
								else if (longChunks < 3 && hugeChunks >= 2)
								{
									num7 = this.gc.Choose<int>(0, 1, new int[] { 2, 3 });
								}
								else if (longChunks >= 3 && hugeChunks < 2)
								{
									num7 = 4;
								}
							}
						}
						float num8 = 0f;
						float num9 = 0f;
						bool flag = false;
						if (num6 == 1 && ((num > 0 && num2 > 0 && num < this.levelSizeAxis - 1 && num2 < this.levelSizeAxis - 1 && mapChunk2.special == string.Empty) || mapChunk2.customLevelChunk || mapChunk2.randomTile))
						{
							if (num7 == 0)
							{
								MapChunk mapChunk3 = this.mapChunkArray[num, num2 + 1];
								if ((mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									int num10 = num2 + 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num3 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = 0;
									}
									num5 = 1;
									num8 = 0f;
									num9 = -this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedS = true;
									mapChunk3.blockedN = true;
									longChunks++;
									flag = true;
								}
							}
							else if (num7 == 1)
							{
								MapChunk mapChunk3 = this.mapChunkArray[num, num2 - 1];
								if ((mapChunk2.exitN && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									int num10 = num2 - 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num3 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = 0;
									}
									num5 = 1;
									num8 = 0f;
									num9 = this.halfChunkSize;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedN = true;
									mapChunk3.blockedS = true;
									longChunks++;
									flag = true;
								}
							}
							else if (num7 == 2)
							{
								MapChunk mapChunk3 = this.mapChunkArray[num + 1, num2];
								if ((mapChunk2.exitE && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									int num11 = num + 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num3 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = 1;
									}
									num5 = 1;
									num8 = this.halfChunkSize;
									num9 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedE = true;
									mapChunk3.blockedW = true;
									longChunks++;
									flag = true;
								}
							}
							else if (num7 == 3)
							{
								MapChunk mapChunk3 = this.mapChunkArray[num - 1, num2];
								if ((mapChunk2.exitW && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									int num11 = num - 1;
									mapChunk3.filled = true;
									this.SetMultiChunkID(mapChunk3.chunkID, mapChunk2.chunkID);
									mapChunk3.chunkID = mapChunk2.chunkID;
									num3 = 5;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = 1;
									}
									num5 = 1;
									num8 = -this.halfChunkSize;
									num9 = 0f;
									if (this.gc.levelShape == 0)
									{
										mapChunk3.exitN = true;
										mapChunk3.exitS = true;
										mapChunk3.exitE = true;
										mapChunk3.exitW = true;
									}
									mapChunk2.blockedW = true;
									mapChunk3.blockedE = true;
									longChunks++;
									flag = true;
								}
							}
							else if (num7 == 4)
							{
								MapChunk mapChunk3;
								MapChunk mapChunk4;
								MapChunk mapChunk5;
								if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									mapChunk3 = this.mapChunkArray[num + 1, num2];
									mapChunk4 = this.mapChunkArray[num, num2 - 1];
									mapChunk5 = this.mapChunkArray[num + 1, num2 - 1];
								}
								else
								{
									mapChunk3 = this.mapChunkArray[num + 1, num2];
									mapChunk4 = this.mapChunkArray[num, num2 + 1];
									mapChunk5 = this.mapChunkArray[num + 1, num2 + 1];
								}
								if ((mapChunk2.exitS && !mapChunk3.filled && mapChunk3.special == string.Empty && mapChunk3.functionType == string.Empty && mapChunk2.sector == mapChunk3.sector && !mapChunk4.filled && mapChunk4.special == string.Empty && mapChunk4.functionType == string.Empty && mapChunk2.sector == mapChunk4.sector && !mapChunk5.filled && mapChunk5.special == string.Empty && mapChunk5.functionType == string.Empty && mapChunk2.sector == mapChunk5.sector) || mapChunk2.customLevelChunk || mapChunk2.randomTile)
								{
									if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
									{
										int num11 = num + 1;
										int num12 = num2 - 1;
										int num13 = num + 1;
										int num14 = num2 - 1;
									}
									else
									{
										int num11 = num + 1;
										int num12 = num2 + 1;
										int num13 = num + 1;
										int num14 = num2 + 1;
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
									num3 = 6;
									if (mapChunk2.customLevelChunk)
									{
										text = mapChunk2.chunkDirX;
										text2 = mapChunk2.chunkDirY;
										num4 = mapChunk2.chunkRotate;
									}
									else
									{
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									num5 = 1;
									num8 = this.halfChunkSize;
									if (mapChunk2.customLevelChunk || mapChunk2.randomTile)
									{
										num9 = this.halfChunkSize;
									}
									else
									{
										num9 = -this.halfChunkSize;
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
									hugeChunks++;
									flag = true;
								}
							}
							if (num5 == 0)
							{
								num6 = 0;
							}
							else if (this.gc.levelShape == 0)
							{
								mapChunk2.exitN = true;
								mapChunk2.exitS = true;
								mapChunk2.exitE = true;
								mapChunk2.exitW = true;
							}
						}
						if (!flag && num6 != 0)
						{
							mapChunk2.filled = false;
						}
						else
						{
							if (num6 == 0)
							{
								if (mapChunk2.customLevelChunk)
								{
									num3 = 0;
									text = mapChunk2.chunkDirX;
									text2 = mapChunk2.chunkDirY;
									num4 = mapChunk2.chunkRotate;
								}
								else if (exitN && exitS && exitE && exitW)
								{
									num3 = 0;
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									num4 = this.gc.Choose<int>(0, 1, new int[0]);
								}
								else if (!exitN && exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 1;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									if (num3 == 0)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 1;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									if (num3 == 0)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 1;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									num4 = 1;
									if (num3 == 0)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 1;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num4 = 1;
									if (num3 == 0)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (!exitN && !exitS && exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 2;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = 0;
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num4 = 1;
									if (num3 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 2;
									}
									else if (this.squareMap)
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 1 });
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 0, new int[] { 2 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									if (num3 == 0)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
								}
								else if (!exitN && exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 3;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Normal";
									if (num3 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num3 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (!exitN && exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 3;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Normal";
									if (num3 == 0)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num3 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (exitN && !exitS && exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 3;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Normal";
									text2 = "Reverse";
									if (num3 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num3 == 1)
									{
										mapChunk2.exitW = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (exitN && !exitS && !exitE && exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 3;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(0, 1, new int[] { 3, 3 });
									}
									text = "Reverse";
									text2 = "Reverse";
									if (num3 == 0)
									{
										mapChunk2.exitS = true;
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
										num4 = this.gc.Choose<int>(0, 1, new int[0]);
									}
									else if (num3 == 1)
									{
										mapChunk2.exitE = true;
										text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
								}
								else if (!exitN && exitS && !exitE && !exitW)
								{
									if (this.gc.levelShape == 2)
									{
										num3 = 4;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									if (num3 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num3 == 2)
									{
										mapChunk2.exitN = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num3 == 3)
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
										num3 = 4;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									if (num3 == 1)
									{
										mapChunk2.exitE = true;
										mapChunk2.exitW = true;
									}
									else if (num3 == 2)
									{
										mapChunk2.exitS = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num3 == 3)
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
										num3 = 4;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Normal";
									num4 = 1;
									if (num3 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num3 == 2)
									{
										mapChunk2.exitW = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num3 == 3)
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
										num3 = 4;
									}
									else if (this.squareMap)
									{
										num3 = 0;
									}
									else
									{
										num3 = this.gc.Choose<int>(1, 2, new int[] { 2, 3, 4, 4 });
									}
									text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									text2 = "Reverse";
									num4 = 1;
									if (num3 == 1)
									{
										mapChunk2.exitN = true;
										mapChunk2.exitS = true;
									}
									else if (num3 == 2)
									{
										mapChunk2.exitE = true;
										text2 = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
									}
									else if (num3 == 3)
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
								num3 = 10;
								mapChunk2.exitN = true;
								mapChunk2.exitS = false;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
								text2 = "Reverse";
								num4 = 0;
							}
							else if (mapChunk2.special == "LevelEnd")
							{
								num3 = 11;
								mapChunk2.exitN = false;
								mapChunk2.exitS = true;
								mapChunk2.exitE = false;
								mapChunk2.exitW = false;
								text = this.gc.Choose<string>("Normal", "Reverse", new string[0]);
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "Canal")
							{
								num3 = 12;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalBridge")
							{
								num3 = 13;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalEndE")
							{
								num3 = 14;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalEndW")
							{
								num3 = 15;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalCross")
							{
								num3 = 16;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalNS")
							{
								num3 = 17;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalEndN")
							{
								num3 = 18;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalEndS")
							{
								num3 = 19;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							else if (mapChunk2.special == "CanalBridgeNS")
							{
								num3 = 20;
								text = "Normal";
								text2 = "Normal";
								num4 = 0;
							}
							if (this.gc.levelTheme == 2)
							{
								if (num3 >= 1 && num3 <= 4)
								{
									num3 = 0;
								}
							}
							else if (this.gc.levelTheme == 3)
							{
								if (num2 < 9)
								{
									if (this.mapChunkArray[num, num2 + 1].special.Contains("Canal") && this.mapChunkArray[num, num2].special == string.Empty)
									{
										num3 = 0;
									}
								}
								else if (num2 > 0 && this.mapChunkArray[num, num2 - 1].special.Contains("Canal") && this.mapChunkArray[num, num2].special == string.Empty)
								{
									num3 = 0;
								}
								if (num < 9)
								{
									if (this.mapChunkArray[num + 1, num2].special.Contains("Canal") && this.mapChunkArray[num, num2].special == string.Empty)
									{
										num3 = 0;
									}
								}
								else if (num > 0 && this.mapChunkArray[num - 1, num2].special.Contains("Canal") && this.mapChunkArray[num, num2].special == string.Empty)
								{
									num3 = 0;
								}
							}
							else if (this.gc.levelTheme == 4)
							{
								if (num3 >= 1 && num3 <= 4)
								{
									num3 = 0;
								}
							}
							else if (this.gc.levelTheme == 5 && num3 >= 1 && num3 <= 4)
							{
								num3 = 0;
							}
							ChunkData chunkData = null;
							chunkData = this.chunkListBasic[0];
							bool flag2 = false;
							bool flag3 = false;
							Vector3 vector = new Vector2(this.chunkSize * (float)num - this.halfTileSize + this.halfChunkSize + num8, -this.chunkSize * (float)num2 + 102.4f + this.halfTileSize - this.halfChunkSize - this.tileSize + num9);
							int num15 = 0;
							bool flag4 = false;
							bool flag5 = false;
							while (!flag2)
							{
								List<ChunkData> list = this.chunkListBasic;
								if (num15 > 50 && this.gc.sessionDataBig.useOnlyChunkPackChunks)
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
									int num16 = global::UnityEngine.Random.Range(0, list.Count);
									ChunkData chunkData4 = list[num16];
									bool flag7 = false;
									if (this.gc.levelTheme == 4)
									{
										if (!this.placedDeportationCenter && !flag4 && !flag7)
										{
											flag4 = true;
											List<ChunkData> list2 = new List<ChunkData>();
											for (int k = 0; k < list.Count; k++)
											{
												if (list[k].description == "DeportationCenter" && num3 == list[k].shape)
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
												if (list[l].description == "ConfiscationCenter" && num3 == list[l].shape)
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
									else if (num15 < 500 && chunkData4.shape == num3 && this.CanUseChunk(null, chunkData4, true, num16, num3, vector) && chunkData4.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									else if (num15 >= 500 && chunkData4.shape == num3 && this.CanUseChunk(null, chunkData4, false, num16, num3, vector) && chunkData4.functionType == mapChunk2.functionType)
									{
										flag2 = true;
									}
									if (flag2)
									{
										chunkData = chunkData4;
										if (!this.gc.sessionData.usedChunks.Contains(num16))
										{
											this.gc.sessionData.usedChunks.Add(num16);
										}
										this.usedChunksThisLevelBasic.Add(chunkData);
									}
									num15++;
								}
							}
							if (!flag3)
							{
								this.worldChunks[num, num2].chunkName = chunkData.chunkName;
								this.worldChunks[num, num2].chunkShape = chunkData.shape;
								if (text == "Normal")
								{
									this.worldChunks[num, num2].chunkDirX = 0;
								}
								else
								{
									this.worldChunks[num, num2].chunkDirX = 1;
								}
								if (text2 == "Normal")
								{
									this.worldChunks[num, num2].chunkDirY = 0;
								}
								else
								{
									this.worldChunks[num, num2].chunkDirY = 1;
								}
								this.worldChunks[num, num2].chunkRotate = num4;
								this.worldChunks[num, num2].chunkCorner = 0;
								if (num6 == 1)
								{
									if (num7 == 0)
									{
										this.worldChunks[num, num2 + 1].chunkName = this.worldChunks[num, num2].chunkName;
										this.worldChunks[num, num2 + 1].chunkShape = this.worldChunks[num, num2].chunkShape;
										this.worldChunks[num, num2 + 1].chunkDirX = this.worldChunks[num, num2].chunkDirX;
										this.worldChunks[num, num2 + 1].chunkDirY = this.worldChunks[num, num2].chunkDirY;
										this.worldChunks[num, num2 + 1].chunkRotate = this.worldChunks[num, num2].chunkRotate;
										this.worldChunks[num, num2].chunkCorner = 1;
										this.worldChunks[num, num2 + 1].chunkCorner = 0;
									}
									else if (num7 == 1)
									{
										this.worldChunks[num, num2 - 1].chunkName = this.worldChunks[num, num2].chunkName;
										this.worldChunks[num, num2 - 1].chunkShape = this.worldChunks[num, num2].chunkShape;
										this.worldChunks[num, num2 - 1].chunkDirX = this.worldChunks[num, num2].chunkDirX;
										this.worldChunks[num, num2 - 1].chunkDirY = this.worldChunks[num, num2].chunkDirY;
										this.worldChunks[num, num2 - 1].chunkRotate = this.worldChunks[num, num2].chunkRotate;
										this.worldChunks[num, num2].chunkCorner = 0;
										this.worldChunks[num, num2 - 1].chunkCorner = 1;
									}
									else if (num7 == 2)
									{
										this.worldChunks[num + 1, num2].chunkName = this.worldChunks[num, num2].chunkName;
										this.worldChunks[num + 1, num2].chunkShape = this.worldChunks[num, num2].chunkShape;
										this.worldChunks[num + 1, num2].chunkDirX = this.worldChunks[num, num2].chunkDirX;
										this.worldChunks[num + 1, num2].chunkDirY = this.worldChunks[num, num2].chunkDirY;
										this.worldChunks[num + 1, num2].chunkRotate = this.worldChunks[num, num2].chunkRotate;
										this.worldChunks[num, num2].chunkCorner = 0;
										this.worldChunks[num + 1, num2].chunkCorner = 1;
									}
									else if (num7 == 3)
									{
										this.worldChunks[num - 1, num2].chunkName = this.worldChunks[num, num2].chunkName;
										this.worldChunks[num - 1, num2].chunkShape = this.worldChunks[num, num2].chunkShape;
										this.worldChunks[num - 1, num2].chunkDirX = this.worldChunks[num, num2].chunkDirX;
										this.worldChunks[num - 1, num2].chunkDirY = this.worldChunks[num, num2].chunkDirY;
										this.worldChunks[num - 1, num2].chunkRotate = this.worldChunks[num, num2].chunkRotate;
										this.worldChunks[num, num2].chunkCorner = 1;
										this.worldChunks[num - 1, num2].chunkCorner = 0;
									}
									else if (num7 == 4)
									{
										this.worldChunks[num + 1, num2].chunkName = this.worldChunks[num, num2].chunkName;
										this.worldChunks[num, num2 + 1].chunkName = this.worldChunks[num, num2].chunkName;
										this.worldChunks[num + 1, num2 + 1].chunkName = this.worldChunks[num, num2].chunkName;
										this.worldChunks[num + 1, num2].chunkShape = this.worldChunks[num, num2].chunkShape;
										this.worldChunks[num, num2 + 1].chunkShape = this.worldChunks[num, num2].chunkShape;
										this.worldChunks[num + 1, num2 + 1].chunkShape = this.worldChunks[num, num2].chunkShape;
										this.worldChunks[num + 1, num2].chunkDirX = this.worldChunks[num, num2].chunkDirX;
										this.worldChunks[num, num2 + 1].chunkDirX = this.worldChunks[num, num2].chunkDirX;
										this.worldChunks[num + 1, num2 + 1].chunkDirX = this.worldChunks[num, num2].chunkDirX;
										this.worldChunks[num + 1, num2].chunkDirY = this.worldChunks[num, num2].chunkDirY;
										this.worldChunks[num, num2 + 1].chunkDirY = this.worldChunks[num, num2].chunkDirY;
										this.worldChunks[num + 1, num2 + 1].chunkDirY = this.worldChunks[num, num2].chunkDirY;
										this.worldChunks[num + 1, num2].chunkRotate = this.worldChunks[num, num2].chunkRotate;
										this.worldChunks[num, num2 + 1].chunkRotate = this.worldChunks[num, num2].chunkRotate;
										this.worldChunks[num + 1, num2 + 1].chunkRotate = this.worldChunks[num, num2].chunkRotate;
										this.worldChunks[num, num2].chunkCorner = 2;
										this.worldChunks[num + 1, num2].chunkCorner = 3;
										this.worldChunks[num, num2 + 1].chunkCorner = 0;
										this.worldChunks[num + 1, num2 + 1].chunkCorner = 1;
									}
								}
							}
						}
					}
				}
			}
			if (Time.realtimeSinceStartup - chunkStartTime > maxChunkTime)
			{
				yield return null;
				chunkStartTime = Time.realtimeSinceStartup;
			}
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + triesCount);
		}
		WorldChunk[,] worldChunks2 = new WorldChunk[10, 10];
		for (int m = 0; m < 10; m++)
		{
			for (int n = 0; n < 10; n++)
			{
				worldChunks2[m, n] = this.worldChunks[m, 9 - n];
			}
		}
		Debug.LogError(string.Concat(new object[]
		{
			"B: ",
			Time.timeSinceLevelLoad,
			" - ",
			Time.realtimeSinceStartup
		}));
		for (int num17 = 0; num17 < 10; num17++)
		{
			for (int num18 = 0; num18 < 10; num18++)
			{
				if (worldChunks2[num17, num18].chunkName != string.Empty && worldChunks2[num17, num18].chunkName != null)
				{
					this.gc.streamingWorldController.worldChunks[num17 + 3, num18 + 3] = worldChunks2[num17, num18];
				}
			}
		}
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
			foreach (ChunkData chunkData in this.usedChunksThisLevelBasic)
			{
				if (text == chunkData.description && checkSessionData)
				{
					num++;
				}
				if (text != "Generic" && text != "Lake" && myChunkBasic == chunkData)
				{
					return false;
				}
			}
		}
		else
		{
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
		}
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
