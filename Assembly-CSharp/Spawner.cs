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

	public string mustSpawn = "";

	public int spawnerID;

	protected string spawnerName;

	public bool spawned;

	public int allOrNothingYes;

	public int allOrNothingYes2;

	public int scenarioYes;

	public int scenarioYes2;

	public int startingChunk;

	public string type;

	public string scenarioChunk = "";

	public string _______________;

	public int spawnChance;

	public bool important;

	public int ownerID;

	public int ownedByID;

	public int extraVar;

	public string extraVarString;

	public string extraVarString2;

	public string extraVarString3;

	public string extraVarString4;

	public int multipleInChunk;

	public string multipleInScene = "";

	public int oneOfEachChunk;

	public string oneOfEachScene = "";

	public int allOrNothingChunk;

	public string allOrNothingScene = "";

	public string scenarioScene = "";

	public string scenarioChoice = "";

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
		GameController gameController = this.gc;
		int spawnerCount = gameController.spawnerCount;
		gameController.spawnerCount = spawnerCount + 1;
		this.spawnerID = spawnerCount;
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
		if (this.scenarioYes == 0 && this.scenarioChunk != "")
		{
			bool flag3 = false;
			string text;
			for (;;)
			{
				if (this.scenarioChunk == "Hideout")
				{
					base.transform.parent.transform.parent.GetComponent<Chunk>();
				}
				if (this.scenarioChunk == "ScenarioDifficulty")
				{
					Chunk component = base.transform.parent.transform.parent.GetComponent<Chunk>();
					int num = this.gc.sessionDataBig.curLevelEndless;
					if (this.gc.customLevel && this.gc.loadLevel.customLevel.levelDifficulty != 0)
					{
						num = this.gc.loadLevel.customLevel.levelDifficulty;
					}
					if (component.giveQuest > 0)
					{
						Spawner.questChunksCreated++;
						int num2 = 0;
						if (this.gc.debugMode && num <= 3 && this.gc.levelTheme > 0)
						{
							num2 = this.gc.levelTheme * 3;
						}
						int num3;
						if (this.gc.serverPlayer)
						{
							num3 = num + num2 + this.gc.loadLevel.FindExtraPlayers();
							if (num3 > 10)
							{
								num3 = 10;
							}
							this.gc.loadLevel.clientDifficulty = num3;
						}
						else
						{
							num3 = this.gc.loadLevel.clientDifficulty;
						}
						text = this.rnd.RandomSelect("ScenarioDifficultyLevel" + num3.ToString() + "Quest_" + component.giveQuest.ToString(), "Scenarios");
						if (text == "ScenarioDifficulty4" || text == "ScenarioDifficulty5")
						{
							text = "ScenarioDifficulty3";
						}
					}
					else if (this.gc.staticChunk != "")
					{
						Debug.Log("Scenario Difficulty: " + this.gc.staticChunkDifficulty.ToString());
						text = "ScenarioDifficulty" + this.gc.staticChunkDifficulty.ToString();
					}
					else
					{
						int num4 = 0;
						if (this.gc.debugMode && num <= 3 && this.gc.levelTheme > 0)
						{
							num4 = this.gc.levelTheme * 3;
						}
						int num5;
						if (this.gc.serverPlayer)
						{
							num5 = num + num4 + this.gc.loadLevel.FindExtraPlayers();
							if (num5 > 10)
							{
								num5 = 10;
							}
							this.gc.loadLevel.clientDifficulty = num5;
						}
						else
						{
							num5 = this.gc.loadLevel.clientDifficulty;
						}
						text = this.rnd.RandomSelect("ScenarioDifficultyLevel" + num5.ToString(), "Scenarios");
						if (text == "ScenarioDifficulty4" || text == "ScenarioDifficulty5")
						{
							text = "ScenarioDifficulty3";
						}
					}
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent = this.gc.agentList[i];
						if (agent.startingChunk == this.startingChunk)
						{
							agent.scenarioChoice = text;
						}
					}
					for (int j = 0; j < this.gc.objectRealList.Count; j++)
					{
						ObjectReal objectReal = this.gc.objectRealList[j];
						if (objectReal.startingChunk == this.startingChunk)
						{
							objectReal.scenarioChoice = text;
						}
					}
					for (int k = 0; k < this.gc.itemList.Count; k++)
					{
						Item item = this.gc.itemList[k];
						if (item.startingChunk == this.startingChunk)
						{
							item.scenarioChoice = text;
						}
					}
					for (int l = 0; l < this.gc.patrolPointList.Count; l++)
					{
						PatrolPoint patrolPoint = this.gc.patrolPointList[l];
						if (patrolPoint.startingChunk == this.startingChunk)
						{
							patrolPoint.scenarioChoice = text;
						}
					}
					using (Dictionary<int, Spawner>.Enumerator enumerator = this.gc.spawnerDic.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, Spawner> keyValuePair = enumerator.Current;
							Spawner value = keyValuePair.Value;
							if (value.startingChunk == this.startingChunk && value.scenarioChunk == "")
							{
								value.scenarioChoice = text;
							}
						}
						goto IL_04A7;
					}
					goto IL_0483;
				}
				goto IL_0483;
				IL_04A7:
				if (base.transform.parent.transform.parent.transform.Find(text))
				{
					flag3 = true;
				}
				if (flag3)
				{
					break;
				}
				continue;
				IL_0483:
				try
				{
					text = this.rnd.RandomSelect(this.scenarioChunk, "Scenarios");
				}
				catch
				{
					text = this.scenarioChunk;
				}
				goto IL_04A7;
			}
			if (this.gc.scenario != "")
			{
				text = this.gc.scenario;
			}
			foreach (KeyValuePair<int, Spawner> keyValuePair2 in this.gc.spawnerDic)
			{
				Spawner value2 = keyValuePair2.Value;
				if (!value2.spawned && value2.scenarioYes == 0 && value2.startingChunk == this.startingChunk && value2.scenarioChunk == this.scenarioChunk)
				{
					if (value2.scenarioChoice == text)
					{
						value2.scenarioYes = 1;
					}
					else
					{
						value2.scenarioYes = 2;
					}
				}
			}
		}
		if (this.scenarioYes2 == 0 && this.scenarioScene != "")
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
			if (this.gc.scenario != "")
			{
				text = this.gc.scenario;
			}
			foreach (KeyValuePair<int, Spawner> keyValuePair3 in this.gc.spawnerDic)
			{
				Spawner value3 = keyValuePair3.Value;
				if (!value3.spawned && value3.scenarioYes2 == 0 && value3.scenarioScene == this.scenarioScene)
				{
					if (value3.scenarioChoice == text)
					{
						value3.scenarioYes2 = 1;
					}
					else
					{
						value3.scenarioYes2 = 2;
					}
				}
			}
		}
		int num6 = global::UnityEngine.Random.Range(0, 101);
		if (num6 <= this.spawnChance && this.allOrNothingYes != 2 && this.allOrNothingYes2 != 2 && this.scenarioYes != 2 && this.scenarioYes2 != 2)
		{
			flag = true;
		}
		if (num6 > this.spawnChance && (this.scenarioYes == 2 || this.scenarioYes2 == 2))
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
			Chunk component2 = base.transform.parent.GetComponent<Chunk>();
			if (!component2.chestAdded)
			{
				base.name = "ChestGood";
				component2.chestAdded = true;
			}
			else
			{
				base.name = "ImportantObjectNoChests";
			}
		}
		string text2 = "";
		if (base.name == "SpawnerAgent" || base.name == "SpawnerFloor" || base.name == "SpawnerItem" || base.name == "SpawnerObject" || base.name == "SpawnerPatrolPoint" || base.name == "SpawnerWall" || base.name == "SpawnerLight")
		{
			this.type = "";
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
				Chunk component3 = base.transform.parent.GetComponent<Chunk>();
				if (component3.description == "Hideout" || component3.description == "Factory")
				{
					this.type = "ShadyInteriorLightLevel3";
				}
			}
		}
		else if (this.gc.levelTheme == 4 && base.name == "Bartender")
		{
			this.type = "Clerk";
		}
		if (this.type == "Kidnapped" && !this.gc.loadLevel.LevelContainsMayor())
		{
			for (int m = 0; m < 5; m++)
			{
				if (this.gc.sessionData.bigQuest[m] == "Gorilla")
				{
					this.type = "Gorilla";
					flag = true;
				}
			}
			if (this.type != "Gorilla")
			{
				for (int n = 0; n < this.gc.playerAgentList.Count; n++)
				{
					if (this.gc.playerAgentList[n].bigQuest == "Gorilla")
					{
						this.type = "Gorilla";
						flag = true;
					}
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
			if (base.transform.parent.GetComponent<Chunk>() == null)
			{
				base.transform.parent.transform.parent.GetComponent<Chunk>();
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
			if (base.transform.parent.GetComponent<Chunk>() == null)
			{
				base.transform.parent.transform.parent.GetComponent<Chunk>();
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
			Chunk chunk2 = base.transform.parent.GetComponent<Chunk>();
			if (chunk2 == null)
			{
				chunk2 = base.transform.parent.transform.parent.GetComponent<Chunk>();
			}
			if (chunk2.description != "DeportationCenter" && chunk2.description != "Zoo" && chunk2.description != "PoliceStation")
			{
				this.type = "UptownAgent";
			}
		}
		if (flag)
		{
			bool flag5 = false;
			if (this.mustSpawn != "")
			{
				text2 = this.mustSpawn;
			}
			else
			{
				bool flag6 = false;
				int num7 = 100;
				int num8 = 0;
				while (!flag6 && num8 < num7)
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
					if (this.oneOfEachChunk != 0 || !(this.oneOfEachScene == ""))
					{
						foreach (OneOfEachTracker oneOfEachTracker in this.loadLevel.oneOfEachList)
						{
							if (this.oneOfEachChunk != 0 && this.startingChunk == oneOfEachTracker.startingChunk && oneOfEachTracker.chunkOOE == this.oneOfEachChunk && oneOfEachTracker.ObjectName == text2)
							{
								flag6 = false;
							}
							else if (this.oneOfEachScene != "" && oneOfEachTracker.sceneOOE == this.oneOfEachScene && oneOfEachTracker.ObjectName == text2)
							{
								flag6 = false;
							}
						}
					}
					num8++;
				}
				if (num8 == num7)
				{
					flag5 = true;
				}
				else if (this.oneOfEachChunk != 0 || this.oneOfEachScene != "")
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
				foreach (KeyValuePair<int, Spawner> keyValuePair4 in this.gc.spawnerDic)
				{
					Spawner value4 = keyValuePair4.Value;
					if (!value4.spawned && value4.startingChunk == this.startingChunk && value4.allOrNothingChunk == this.allOrNothingChunk && value4.allOrNothingYes == 0)
					{
						value4.allOrNothingYes = 1;
					}
				}
			}
			if (!(this.allOrNothingScene == "") || this.allOrNothingYes2 != 0)
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair5 in this.gc.spawnerDic)
				{
					Spawner value5 = keyValuePair5.Value;
					if (!value5.spawned && value5.allOrNothingScene == this.allOrNothingScene && value5.allOrNothingYes2 == 0)
					{
						value5.allOrNothingYes2 = 1;
					}
				}
			}
			if (this.multipleInChunk == 0 && !flag5)
			{
				this.spawn(text2);
			}
			else if (!flag5)
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair6 in this.gc.spawnerDic)
				{
					Spawner value6 = keyValuePair6.Value;
					if (!value6.spawned && value6.startingChunk == this.startingChunk && value6.spawnerID != this.spawnerID && value6.multipleInChunk == this.multipleInChunk && value6.spawnerType == this.spawnerType)
					{
						value6.mustSpawn = text2;
					}
				}
				this.spawn(text2);
			}
			using (Dictionary<int, Spawner>.Enumerator enumerator = this.gc.spawnerDic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, Spawner> keyValuePair7 = enumerator.Current;
					Spawner value7 = keyValuePair7.Value;
					if (!value7.spawned && value7.multipleInScene != "" && value7.multipleInScene != "0" && value7.multipleInScene == this.multipleInScene && value7.spawnerType == this.spawnerType)
					{
						value7.mustSpawn = text2;
					}
				}
				goto IL_1194;
			}
		}
		if (flag2)
		{
			if (this.allOrNothingChunk != 0)
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair8 in this.gc.spawnerDic)
				{
					Spawner value8 = keyValuePair8.Value;
					if (!value8.spawned && value8.allOrNothingYes == 0 && value8.startingChunk == this.startingChunk && value8.allOrNothingChunk == this.allOrNothingChunk)
					{
						value8.allOrNothingYes = 2;
					}
				}
			}
			if (this.allOrNothingScene != "")
			{
				foreach (KeyValuePair<int, Spawner> keyValuePair9 in this.gc.spawnerDic)
				{
					Spawner value9 = keyValuePair9.Value;
					if (!value9.spawned && value9.allOrNothingYes2 == 0 && value9.allOrNothingScene == this.allOrNothingScene)
					{
						value9.allOrNothingYes2 = 2;
					}
				}
			}
		}
		IL_1194:
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	private void Update()
	{
	}
}
