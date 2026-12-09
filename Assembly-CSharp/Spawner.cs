using System;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
	public GameController gc;

	public GameResources gr;

	public RandomSelection rnd;

	public LoadLevel loadLevel;

	public TileInfo tileInfo;

	protected tk2dTileMap tilemapWalls;

	protected tk2dTileMap tilemapFloors;

	protected tk2dTileMap tilemapFloors2;

	protected tk2dTileMap tilemapFloors3;

	protected tk2dTileMap tilemapFloors4;

	protected tk2dTileMap tilemapLiquid;

	protected tk2dTileMap tilemapShadows;

	protected tk2dTileMap tilemapOutsideW;

	protected tk2dTileMap tilemapOutsideE;

	public GameObject itemPrefab;

	public GameObject objectRealPrefab;

	public GameObject bulletPrefab;

	public GameObject interactionHelperPrefab;

	public static int questChunksCreated;

	public string spawnerType;

	public bool skipRotations;

	public bool destroyed;

	public string mustSpawn = string.Empty;

	public int spawnerID;

	protected string spawnerName;

	public bool spawned;

	public int allOrNothingYes;

	public int allOrNothingYes2;

	public int scenarioYes;

	public int scenarioYes2;

	public int startingChunk;

	public string type;

	public string scenarioChunk = string.Empty;

	public string _______________;

	public int spawnChance;

	public bool important;

	public int ownerID;

	public int ownedByID;

	public int extraVar;

	public int multipleInChunk;

	public string multipleInScene = string.Empty;

	public int oneOfEachChunk;

	public string oneOfEachScene = string.Empty;

	public int allOrNothingChunk;

	public string allOrNothingScene = string.Empty;

	public string scenarioScene = string.Empty;

	public string scenarioChoice = string.Empty;

	protected virtual void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
		this.tilemapFloors = this.tileInfo.tilemapFloors;
		this.tilemapFloors2 = this.tileInfo.tilemapFloors2;
		this.tilemapFloors3 = this.tileInfo.tilemapFloors3;
		this.tilemapFloors4 = this.tileInfo.tilemapFloors4;
		this.tilemapLiquid = this.tileInfo.tilemapLiquid;
		this.tilemapOutsideW = this.tileInfo.tilemapOutsideW;
		this.tilemapOutsideE = this.tileInfo.tilemapOutsideE;
		this.tilemapShadows = this.tileInfo.tilemapShadows;
		this.spawnerID = this.gc.spawnerCount++;
		this.gc.spawnerDic.Add(this.spawnerID, this);
		this.gc.loadLevel.spawners.Add(base.gameObject);
	}

	private void Start()
	{
	}

	public virtual void spawn()
	{
	}

	public virtual void spawn(string name)
	{
	}

	public virtual void spawn(string name, int count)
	{
	}

	public void DetermineSpawnType()
	{
		bool flag = false;
		bool flag2 = true;
		if (this.scenarioYes == 0 && this.scenarioChunk != string.Empty)
		{
			bool flag3 = false;
			string text;
			do
			{
				if (this.scenarioChunk == "Hideout")
				{
					Chunk component = base.transform.parent.transform.parent.GetComponent<Chunk>();
				}
				if (this.scenarioChunk == "ScenarioDifficulty")
				{
					Chunk component2 = base.transform.parent.transform.parent.GetComponent<Chunk>();
					if (component2.giveQuest > 0)
					{
						Spawner.questChunksCreated++;
						int num = 0;
						if (this.gc.debugMode && this.gc.sessionDataBig.curLevelEndless <= 3 && this.gc.levelTheme > 0)
						{
							num = this.gc.levelTheme * 3;
						}
						int num2;
						if (this.gc.serverPlayer)
						{
							num2 = this.gc.sessionDataBig.curLevelEndless + num + this.gc.loadLevel.FindExtraPlayers();
							if (num2 > 10)
							{
								num2 = 10;
							}
							this.gc.loadLevel.clientDifficulty = num2;
						}
						else
						{
							num2 = this.gc.loadLevel.clientDifficulty;
						}
						text = this.rnd.RandomSelect(string.Concat(new object[] { "ScenarioDifficultyLevel", num2, "Quest_", component2.giveQuest }), "Scenarios");
						if (text == "ScenarioDifficulty4" || text == "ScenarioDifficulty5")
						{
							text = "ScenarioDifficulty3";
						}
					}
					else if (this.gc.staticChunk != string.Empty)
					{
						Debug.Log("Scenario Difficulty: " + this.gc.staticChunkDifficulty);
						text = "ScenarioDifficulty" + this.gc.staticChunkDifficulty;
					}
					else
					{
						int num3 = 0;
						if (this.gc.debugMode && this.gc.sessionDataBig.curLevelEndless <= 3 && this.gc.levelTheme > 0)
						{
							num3 = this.gc.levelTheme * 3;
						}
						int num4;
						if (this.gc.serverPlayer)
						{
							num4 = this.gc.sessionDataBig.curLevelEndless + num3 + this.gc.loadLevel.FindExtraPlayers();
							if (num4 > 10)
							{
								num4 = 10;
							}
							this.gc.loadLevel.clientDifficulty = num4;
						}
						else
						{
							num4 = this.gc.loadLevel.clientDifficulty;
						}
						text = this.rnd.RandomSelect("ScenarioDifficultyLevel" + num4, "Scenarios");
						if (text == "ScenarioDifficulty4" || text == "ScenarioDifficulty5")
						{
							text = "ScenarioDifficulty3";
						}
					}
					foreach (KeyValuePair<int, PlayfieldObject> keyValuePair in this.gc.playfieldObjectDic)
					{
						PlayfieldObject value = keyValuePair.Value;
						if (value.startingChunk == this.startingChunk)
						{
							value.scenarioChoice = text;
						}
					}
					foreach (KeyValuePair<int, Spawner> keyValuePair2 in this.gc.spawnerDic)
					{
						Spawner value2 = keyValuePair2.Value;
						if (value2.startingChunk == this.startingChunk && value2.scenarioChunk == string.Empty)
						{
							value2.scenarioChoice = text;
						}
					}
				}
				else
				{
					try
					{
						text = this.rnd.RandomSelect(this.scenarioChunk, "Scenarios");
					}
					catch
					{
						text = this.scenarioChunk;
					}
				}
				if (base.transform.parent.transform.parent.transform.Find(text))
				{
					flag3 = true;
				}
			}
			while (!flag3);
			if (this.gc.scenario != string.Empty)
			{
				text = this.gc.scenario;
			}
			foreach (KeyValuePair<int, Spawner> keyValuePair3 in this.gc.spawnerDic)
			{
				Spawner value3 = keyValuePair3.Value;
				if (!value3.spawned && value3.scenarioYes == 0 && value3.startingChunk == this.startingChunk && value3.scenarioChunk == this.scenarioChunk)
				{
					if (value3.scenarioChoice == text)
					{
						value3.scenarioYes = 1;
					}
					else
					{
						value3.scenarioYes = 2;
					}
				}
			}
		}
		if (this.scenarioYes2 == 0 && this.scenarioScene != string.Empty)
		{
			bool flag4 = false;
			string text;
			do
			{
				try
				{
					text = this.rnd.RandomSelect(this.scenarioScene, "Scenarios");
				}
				catch
				{
					text = this.scenarioScene;
				}
				if (base.transform.parent.transform.parent.transform.Find(text))
				{
					flag4 = true;
				}
			}
			while (!flag4);
			if (this.gc.scenario != string.Empty)
			{
				text = this.gc.scenario;
			}
			foreach (KeyValuePair<int, Spawner> keyValuePair4 in this.gc.spawnerDic)
			{
				Spawner value4 = keyValuePair4.Value;
				if (!value4.spawned && value4.scenarioYes2 == 0 && value4.scenarioScene == this.scenarioScene)
				{
					if (value4.scenarioChoice == text)
					{
						value4.scenarioYes2 = 1;
					}
					else
					{
						value4.scenarioYes2 = 2;
					}
				}
			}
		}
		int num5 = global::UnityEngine.Random.Range(0, 101);
		if (num5 <= this.spawnChance && this.allOrNothingYes != 2 && this.allOrNothingYes2 != 2 && this.scenarioYes != 2 && this.scenarioYes2 != 2)
		{
			flag = true;
		}
		if (num5 > this.spawnChance && (this.scenarioYes == 2 || this.scenarioYes2 == 2))
		{
			flag2 = false;
		}
		if ((this.allOrNothingYes == 1 || this.allOrNothingYes2 == 1) && this.allOrNothingYes != 2 && this.allOrNothingYes2 != 2 && this.scenarioYes != 2 && this.scenarioYes2 != 2)
		{
			flag = true;
		}
		if (base.name == "FakeObject")
		{
			flag = false;
			flag2 = false;
		}
		if (base.name == "ImportantObject")
		{
			Chunk component3 = base.transform.parent.GetComponent<Chunk>();
			if (!component3.chestAdded)
			{
				base.name = "ChestGood";
				component3.chestAdded = true;
			}
			else
			{
				base.name = "ImportantObjectNoChests";
			}
		}
		string text2 = string.Empty;
		if (base.name == "SpawnerAgent" || base.name == "SpawnerFloor" || base.name == "SpawnerItem" || base.name == "SpawnerObject" || base.name == "SpawnerPatrolPoint" || base.name == "SpawnerWall" || base.name == "SpawnerLight")
		{
			this.type = string.Empty;
		}
		else
		{
			this.type = base.name;
		}
		if (this.gc.levelTheme == 1)
		{
			if (base.name == "HideoutAgent" && base.transform.parent.transform.parent.GetComponent<Chunk>().description == "Hideout")
			{
				this.type = "HideoutAgentIndustrial";
			}
		}
		else if (this.gc.levelTheme == 2)
		{
			if (base.name == "ShadyInteriorLight")
			{
				Chunk component4 = base.transform.parent.GetComponent<Chunk>();
				if (component4.description == "Hideout" || component4.description == "Factory")
				{
					this.type = "ShadyInteriorLightLevel3";
				}
			}
		}
		else if ((this.gc.levelTheme == 4 || this.gc.levelTheme == 5) && base.name == "Bartender")
		{
			this.type = "Clerk";
		}
		if (this.type == "Kidnapped")
		{
			for (int i = 0; i < 5; i++)
			{
				if (this.gc.sessionData.agentName[i] == "Gorilla")
				{
					this.type = "Gorilla";
				}
			}
		}
		else if (this.type == "SlumsAgent")
		{
			Chunk chunk = base.transform.parent.GetComponent<Chunk>();
			if (chunk == null)
			{
				chunk = base.transform.parent.transform.parent.GetComponent<Chunk>();
			}
			if (this.gc.levelTheme == 3)
			{
				this.type = "DowntownAgent";
			}
			else if ((this.gc.levelTheme == 4 || this.gc.levelTheme == 5) && chunk.description != "DeportationCenter" && chunk.description != "Zoo")
			{
				this.type = "UptownAgent";
			}
		}
		else if (this.type == "DowntownAgent")
		{
			Chunk chunk2 = base.transform.parent.GetComponent<Chunk>();
			if (chunk2 == null)
			{
				chunk2 = base.transform.parent.transform.parent.GetComponent<Chunk>();
			}
			if (this.gc.levelTheme == 1)
			{
				this.type = "SlumsAgent";
			}
			else if (this.gc.levelTheme == 4 || this.gc.levelTheme == 5)
			{
				this.type = "UptownAgent";
			}
		}
		else if (this.type == "UptownAgent")
		{
			Chunk chunk3 = base.transform.parent.GetComponent<Chunk>();
			if (chunk3 == null)
			{
				chunk3 = base.transform.parent.transform.parent.GetComponent<Chunk>();
			}
			if (this.gc.levelTheme == 1)
			{
				this.type = "SlumsAgent";
			}
			else if (this.gc.levelTheme == 3)
			{
				this.type = "DowntownAgent";
			}
		}
		else if (this.type == "Hooligans" && (this.gc.levelTheme == 4 || this.gc.levelTheme == 5))
		{
			Chunk chunk4 = base.transform.parent.GetComponent<Chunk>();
			if (chunk4 == null)
			{
				chunk4 = base.transform.parent.transform.parent.GetComponent<Chunk>();
			}
			if (chunk4.description != "DeportationCenter" && chunk4.description != "Zoo" && chunk4.description != "PoliceStation")
			{
				this.type = "UptownAgent";
			}
		}
		if (flag)
		{
			bool flag5 = false;
			if (this.mustSpawn != string.Empty)
			{
				text2 = this.mustSpawn;
			}
			else
			{
				bool flag6 = false;
				int num6 = 100;
				int num7 = 0;
				while (!flag6 && num7 < num6)
				{
					try
					{
						text2 = this.rnd.RandomSelect(this.type, "Basic");
					}
					catch
					{
						text2 = this.type;
					}
					flag6 = true;
					if (this.oneOfEachChunk != 0 || !(this.oneOfEachScene == string.Empty))
					{
						foreach (OneOfEachTracker oneOfEachTracker in this.loadLevel.oneOfEachList)
						{
							if (this.oneOfEachChunk != 0 && this.startingChunk == oneOfEachTracker.startingChunk && oneOfEachTracker.chunkOOE == this.oneOfEachChunk && oneOfEachTracker.ObjectName == text2)
							{
								flag6 = false;
							}
							else if (this.oneOfEachScene != string.Empty && oneOfEachTracker.sceneOOE == this.oneOfEachScene && oneOfEachTracker.ObjectName == text2)
							{
								flag6 = false;
							}
						}
					}
					num7++;
				}
				if (num7 == num6)
				{
					flag5 = true;
				}
				else if (this.oneOfEachChunk != 0 || this.oneOfEachScene != string.Empty)
				{
					OneOfEachTracker oneOfEachTracker2 = new OneOfEachTracker();
					oneOfEachTracker2.ObjectName = text2;
					oneOfEachTracker2.chunkOOE = this.oneOfEachChunk;
					oneOfEachTracker2.sceneOOE = this.oneOfEachScene;
					oneOfEachTracker2.startingChunk = this.startingChunk;
					this.loadLevel.oneOfEachList.Add(oneOfEachTracker2);
				}
			}
			if (this.allOrNothingChunk != 0 || this.allOrNothingYes != 0)
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair5 in this.gc.spawnerDic)
				{
					Spawner value5 = keyValuePair5.Value;
					if (!value5.spawned && value5.startingChunk == this.startingChunk && value5.allOrNothingChunk == this.allOrNothingChunk && value5.allOrNothingYes == 0)
					{
						value5.allOrNothingYes = 1;
					}
				}
			}
			if (!(this.allOrNothingScene == string.Empty) || this.allOrNothingYes2 != 0)
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair6 in this.gc.spawnerDic)
				{
					Spawner value6 = keyValuePair6.Value;
					if (!value6.spawned && value6.allOrNothingScene == this.allOrNothingScene && value6.allOrNothingYes2 == 0)
					{
						value6.allOrNothingYes2 = 1;
					}
				}
			}
			if (this.multipleInChunk == 0 && !flag5)
			{
				this.spawn(text2);
			}
			else if (!flag5)
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair7 in this.gc.spawnerDic)
				{
					Spawner value7 = keyValuePair7.Value;
					if (!value7.spawned && value7.startingChunk == this.startingChunk && value7.spawnerID != this.spawnerID && value7.multipleInChunk == this.multipleInChunk && value7.spawnerType == this.spawnerType)
					{
						value7.mustSpawn = text2;
					}
				}
				this.spawn(text2);
			}
			foreach (KeyValuePair<int, Spawner> keyValuePair8 in this.gc.spawnerDic)
			{
				Spawner value8 = keyValuePair8.Value;
				if (!value8.spawned && value8.multipleInScene != string.Empty && value8.multipleInScene != "0" && value8.multipleInScene == this.multipleInScene && value8.spawnerType == this.spawnerType)
				{
					value8.mustSpawn = text2;
				}
			}
		}
		else if (flag2)
		{
			if (this.allOrNothingChunk != 0)
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair9 in this.gc.spawnerDic)
				{
					Spawner value9 = keyValuePair9.Value;
					if (!value9.spawned && value9.allOrNothingYes == 0 && value9.startingChunk == this.startingChunk && value9.allOrNothingChunk == this.allOrNothingChunk)
					{
						value9.allOrNothingYes = 2;
					}
				}
			}
			if (this.allOrNothingScene != string.Empty)
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair10 in this.gc.spawnerDic)
				{
					Spawner value10 = keyValuePair10.Value;
					if (!value10.spawned && value10.allOrNothingYes2 == 0 && value10.allOrNothingScene == this.allOrNothingScene)
					{
						value10.allOrNothingYes2 = 2;
					}
				}
			}
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}
}
