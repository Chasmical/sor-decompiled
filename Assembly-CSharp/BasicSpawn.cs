using System;
using System.Collections.Generic;
using UnityEngine;

public class BasicSpawn : MonoBehaviour
{
	private GameController gc;

	public RandomSelection rnd;

	public GameObject chunkPrefab;

	public LoadLevel loadLevel;

	public BasicWall basicWall;

	public BasicFloor basicFloor;

	public BasicAgent basicAgent;

	public BasicObject basicObject;

	public BasicItem basicItem;

	public BasicLight basicLight;

	public BasicPatrolPoint basicPatrolPoint;

	public int questChunksCreated;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.basicWall = base.GetComponent<BasicWall>();
		this.basicFloor = base.GetComponent<BasicFloor>();
		this.basicAgent = base.GetComponent<BasicAgent>();
		this.basicObject = base.GetComponent<BasicObject>();
		this.basicItem = base.GetComponent<BasicItem>();
		this.basicLight = base.GetComponent<BasicLight>();
		this.basicPatrolPoint = base.GetComponent<BasicPatrolPoint>();
	}

	public void DetermineSpawnType(SpawnerBasic spawnerBasic)
	{
		bool flag = false;
		bool flag2 = true;
		List<SpawnerBasic> list = this.gc.spawnerBasicList;
		if (this.gc.streamingWorld)
		{
			list = this.gc.streamingWorldController.spawnersBasic;
		}
		if ((spawnerBasic.spawnChance2 != 0 || spawnerBasic.spawnChance3 != 0) && spawnerBasic.spawnChance == 0)
		{
			spawnerBasic.scenarioChunk = "ScenarioDifficulty";
		}
		if (spawnerBasic.scenarioYes == 0 && spawnerBasic.scenarioChunk != string.Empty)
		{
			string text;
			bool flag3;
			do
			{
				if (spawnerBasic.scenarioChunk == "Hideout")
				{
					Chunk startingChunkReal = spawnerBasic.startingChunkReal;
				}
				if (spawnerBasic.scenarioChunk == "ScenarioDifficulty")
				{
					Chunk startingChunkReal2 = spawnerBasic.startingChunkReal;
					int num = this.gc.sessionDataBig.curLevelEndless;
					if (this.gc.customLevel && this.gc.loadLevel.customLevel.levelDifficulty != 0)
					{
						num = this.gc.loadLevel.customLevel.levelDifficulty;
					}
					if (startingChunkReal2.giveQuest > 0)
					{
						this.questChunksCreated++;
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
						text = this.rnd.RandomSelect(string.Concat(new object[] { "ScenarioDifficultyLevel", num3, "Quest_", startingChunkReal2.giveQuest }), "Scenarios");
						if (text == "ScenarioDifficulty4" || text == "ScenarioDifficulty5")
						{
							text = "ScenarioDifficulty3";
						}
					}
					else if (this.gc.staticChunk != string.Empty && !this.gc.streamingWorld)
					{
						Debug.Log("Scenario Difficulty: " + this.gc.staticChunkDifficulty);
						text = "ScenarioDifficulty" + this.gc.staticChunkDifficulty;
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
						if (num5 == 0)
						{
							num5 = 1;
						}
						text = this.rnd.RandomSelect("ScenarioDifficultyLevel" + num5, "Scenarios");
						if (text == "ScenarioDifficulty4" || text == "ScenarioDifficulty5")
						{
							text = "ScenarioDifficulty3";
						}
					}
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent = this.gc.agentList[i];
						if (agent.startingChunk == spawnerBasic.startingChunk)
						{
							agent.scenarioChoice = text;
						}
					}
					for (int j = 0; j < this.gc.objectRealList.Count; j++)
					{
						ObjectReal objectReal = this.gc.objectRealList[j];
						if (objectReal.startingChunk == spawnerBasic.startingChunk)
						{
							objectReal.scenarioChoice = text;
						}
					}
					for (int k = 0; k < this.gc.itemList.Count; k++)
					{
						Item item = this.gc.itemList[k];
						if (item.startingChunk == spawnerBasic.startingChunk)
						{
							item.scenarioChoice = text;
						}
					}
					for (int l = 0; l < this.gc.patrolPointList.Count; l++)
					{
						PatrolPoint patrolPoint = this.gc.patrolPointList[l];
						if (patrolPoint.startingChunk == spawnerBasic.startingChunk)
						{
							patrolPoint.scenarioChoice = text;
						}
					}
					foreach (SpawnerBasic spawnerBasic2 in list)
					{
						if (spawnerBasic2.startingChunk == spawnerBasic.startingChunk && spawnerBasic2.scenarioChunk == string.Empty)
						{
							spawnerBasic2.scenarioChoice = text;
						}
					}
				}
				else
				{
					try
					{
						text = this.rnd.RandomSelect(spawnerBasic.scenarioChunk, "Scenarios");
					}
					catch
					{
						text = spawnerBasic.scenarioChunk;
					}
				}
				flag3 = true;
			}
			while (!flag3);
			if (this.gc.scenario != string.Empty)
			{
				text = this.gc.scenario;
			}
			foreach (SpawnerBasic spawnerBasic3 in list)
			{
				if ((spawnerBasic3.spawnChance2 != 0 || spawnerBasic3.spawnChance3 != 0) && spawnerBasic3.spawnChance == 0)
				{
					spawnerBasic3.scenarioChunk = "ScenarioDifficulty";
				}
				if (!spawnerBasic3.spawned && spawnerBasic3.scenarioYes == 0 && spawnerBasic3.startingChunk == spawnerBasic.startingChunk && spawnerBasic3.scenarioChunk == spawnerBasic.scenarioChunk)
				{
					if (spawnerBasic3.scenarioChoice == text || (spawnerBasic3.spawnChance2 != 0 && text == "ScenarioDifficulty2") || (spawnerBasic3.spawnChance3 != 0 && text == "ScenarioDifficulty3"))
					{
						spawnerBasic3.scenarioYes = 1;
						if (spawnerBasic3.spawnChance2 != 0 && text == "ScenarioDifficulty2")
						{
							spawnerBasic3.spawnChance = spawnerBasic3.spawnChance2;
						}
						if (spawnerBasic3.spawnChance3 != 0 && text == "ScenarioDifficulty3")
						{
							spawnerBasic3.spawnChance = spawnerBasic3.spawnChance3;
						}
					}
					else
					{
						spawnerBasic3.scenarioYes = 2;
					}
				}
			}
		}
		if (spawnerBasic.scenarioYes2 == 0 && spawnerBasic.scenarioScene != string.Empty)
		{
			bool flag4 = false;
			string text;
			do
			{
				try
				{
					text = this.rnd.RandomSelect(spawnerBasic.scenarioScene, "Scenarios");
				}
				catch
				{
					text = spawnerBasic.scenarioScene;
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
			foreach (SpawnerBasic spawnerBasic4 in list)
			{
				if (!spawnerBasic4.spawned && spawnerBasic4.scenarioYes2 == 0 && spawnerBasic4.scenarioScene == spawnerBasic.scenarioScene)
				{
					if (spawnerBasic4.scenarioChoice == text || (spawnerBasic4.spawnChance2 != 0 && text == "ScenarioDifficulty2") || (spawnerBasic4.spawnChance3 != 0 && text == "ScenarioDifficulty3"))
					{
						spawnerBasic4.scenarioYes2 = 1;
						if (spawnerBasic4.spawnChance2 != 0 && text == "ScenarioDifficulty2")
						{
							spawnerBasic4.spawnChance = spawnerBasic4.spawnChance2;
						}
						if (spawnerBasic4.spawnChance3 != 0 && text == "ScenarioDifficulty3")
						{
							spawnerBasic4.spawnChance = spawnerBasic4.spawnChance3;
						}
					}
					else
					{
						spawnerBasic4.scenarioYes2 = 2;
					}
				}
			}
		}
		int num6 = global::UnityEngine.Random.Range(0, 101);
		if (num6 <= spawnerBasic.spawnChance && spawnerBasic.allOrNothingYes != 2 && spawnerBasic.allOrNothingYes2 != 2 && spawnerBasic.scenarioYes != 2 && spawnerBasic.scenarioYes2 != 2)
		{
			flag = true;
		}
		if (num6 > spawnerBasic.spawnChance && (spawnerBasic.scenarioYes == 2 || spawnerBasic.scenarioYes2 == 2))
		{
			flag2 = false;
		}
		if ((spawnerBasic.allOrNothingYes == 1 || spawnerBasic.allOrNothingYes2 == 1) && spawnerBasic.allOrNothingYes != 2 && spawnerBasic.allOrNothingYes2 != 2 && spawnerBasic.scenarioYes != 2 && spawnerBasic.scenarioYes2 != 2)
		{
			flag = true;
		}
		if (spawnerBasic.spawnerName == "FakeObject")
		{
			flag = false;
			flag2 = false;
		}
		if (spawnerBasic.spawnerName == "ImportantObject")
		{
			Chunk startingChunkReal3 = spawnerBasic.startingChunkReal;
			if (!startingChunkReal3.chestAdded)
			{
				spawnerBasic.spawnerName = "ChestGood";
				startingChunkReal3.chestAdded = true;
			}
			else
			{
				spawnerBasic.spawnerName = "ImportantObjectNoChests";
			}
		}
		string text2 = string.Empty;
		if (spawnerBasic.spawnerName == "SpawnerAgent" || spawnerBasic.spawnerName == "SpawnerFloor" || spawnerBasic.spawnerName == "SpawnerItem" || spawnerBasic.spawnerName == "SpawnerObject" || spawnerBasic.spawnerName == "SpawnerPatrolPoint" || spawnerBasic.spawnerName == "SpawnerWall" || spawnerBasic.spawnerName == "SpawnerLight")
		{
			spawnerBasic.type = string.Empty;
		}
		else
		{
			spawnerBasic.type = spawnerBasic.spawnerName;
		}
		if (this.gc.levelTheme == 1)
		{
			if (spawnerBasic.spawnerName == "HideoutAgent" && spawnerBasic.startingChunkReal.description == "Hideout")
			{
				spawnerBasic.type = "HideoutAgentIndustrial";
			}
		}
		else if (this.gc.levelTheme == 2)
		{
			if (spawnerBasic.spawnerName == "ShadyInteriorLight")
			{
				Chunk startingChunkReal4 = spawnerBasic.startingChunkReal;
				if (startingChunkReal4.description == "Hideout" || startingChunkReal4.description == "Factory")
				{
					spawnerBasic.type = "ShadyInteriorLightLevel3";
				}
			}
		}
		else if ((this.gc.levelTheme == 4 || this.gc.levelTheme == 5) && spawnerBasic.spawnerName == "Bartender")
		{
			spawnerBasic.type = "Clerk";
		}
		if (spawnerBasic.type == "Kidnapped" && !this.gc.loadLevel.LevelContainsMayor())
		{
			for (int m = 0; m < 5; m++)
			{
				if (this.gc.sessionData.bigQuest[m] == "Gorilla")
				{
					spawnerBasic.type = "Gorilla";
					flag = true;
				}
			}
			if (spawnerBasic.type != "Gorilla")
			{
				for (int n = 0; n < this.gc.playerAgentList.Count; n++)
				{
					if (this.gc.playerAgentList[n].bigQuest == "Gorilla")
					{
						spawnerBasic.type = "Gorilla";
						flag = true;
					}
				}
			}
		}
		else if (spawnerBasic.type == "SlumsAgent")
		{
			Chunk startingChunkReal5 = spawnerBasic.startingChunkReal;
			if (this.gc.levelTheme == 3)
			{
				spawnerBasic.type = "DowntownAgent";
			}
			else if ((this.gc.levelTheme == 4 || this.gc.levelTheme == 5) && startingChunkReal5.description != "DeportationCenter" && startingChunkReal5.description != "Zoo")
			{
				spawnerBasic.type = "UptownAgent";
			}
		}
		else if (spawnerBasic.type == "DowntownAgent")
		{
			Chunk startingChunkReal6 = spawnerBasic.startingChunkReal;
			if (this.gc.levelTheme == 1)
			{
				spawnerBasic.type = "SlumsAgent";
			}
			else if (this.gc.levelTheme == 4 || this.gc.levelTheme == 5)
			{
				spawnerBasic.type = "UptownAgent";
			}
		}
		else if (spawnerBasic.type == "UptownAgent")
		{
			Chunk startingChunkReal7 = spawnerBasic.startingChunkReal;
			if (this.gc.levelTheme == 1)
			{
				spawnerBasic.type = "SlumsAgent";
			}
			else if (this.gc.levelTheme == 3)
			{
				spawnerBasic.type = "DowntownAgent";
			}
		}
		else if (spawnerBasic.type == "Hooligans" && (this.gc.levelTheme == 4 || this.gc.levelTheme == 5))
		{
			Chunk startingChunkReal8 = spawnerBasic.startingChunkReal;
			if (startingChunkReal8.description != "DeportationCenter" && startingChunkReal8.description != "Zoo" && startingChunkReal8.description != "PoliceStation")
			{
				spawnerBasic.type = "UptownAgent";
			}
		}
		if (flag)
		{
			bool flag5 = false;
			if (spawnerBasic.mustSpawn != string.Empty)
			{
				text2 = spawnerBasic.mustSpawn;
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
						if (spawnerBasic.type == "Cop2" || spawnerBasic.type == "Guard2")
						{
							text2 = spawnerBasic.type;
						}
						else if (spawnerBasic.type == "LawWorkers")
						{
							text2 = this.gc.Choose<string>("Cop", "Cop2", new string[0]);
						}
						else
						{
							text2 = this.rnd.RandomSelect(spawnerBasic.type, "Basic");
						}
					}
					catch
					{
						text2 = spawnerBasic.type;
					}
					flag6 = true;
					if (spawnerBasic.oneOfEachChunk != 0 || !(spawnerBasic.oneOfEachScene == string.Empty))
					{
						foreach (OneOfEachTracker oneOfEachTracker in this.loadLevel.oneOfEachList)
						{
							if (spawnerBasic.oneOfEachChunk != 0 && spawnerBasic.startingChunk == oneOfEachTracker.startingChunk && oneOfEachTracker.chunkOOE == spawnerBasic.oneOfEachChunk && oneOfEachTracker.ObjectName == text2)
							{
								flag6 = false;
							}
							else if (spawnerBasic.oneOfEachScene != string.Empty && oneOfEachTracker.sceneOOE == spawnerBasic.oneOfEachScene && oneOfEachTracker.ObjectName == text2)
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
				else if (spawnerBasic.oneOfEachChunk != 0 || spawnerBasic.oneOfEachScene != string.Empty)
				{
					OneOfEachTracker oneOfEachTracker2 = new OneOfEachTracker();
					oneOfEachTracker2.ObjectName = text2;
					oneOfEachTracker2.chunkOOE = spawnerBasic.oneOfEachChunk;
					oneOfEachTracker2.sceneOOE = spawnerBasic.oneOfEachScene;
					oneOfEachTracker2.startingChunk = spawnerBasic.startingChunk;
					this.loadLevel.oneOfEachList.Add(oneOfEachTracker2);
				}
			}
			if (spawnerBasic.allOrNothingChunk != 0 || spawnerBasic.allOrNothingYes != 0)
			{
				foreach (SpawnerBasic spawnerBasic5 in list)
				{
					if (!spawnerBasic5.spawned && spawnerBasic5.startingChunk == spawnerBasic.startingChunk && spawnerBasic5.allOrNothingChunk == spawnerBasic.allOrNothingChunk && spawnerBasic5.allOrNothingYes == 0)
					{
						spawnerBasic5.allOrNothingYes = 1;
					}
				}
			}
			if (!(spawnerBasic.allOrNothingScene == string.Empty) || spawnerBasic.allOrNothingYes2 != 0)
			{
				foreach (SpawnerBasic spawnerBasic6 in list)
				{
					if (!spawnerBasic6.spawned && spawnerBasic6.allOrNothingScene == spawnerBasic.allOrNothingScene && spawnerBasic6.allOrNothingYes2 == 0)
					{
						spawnerBasic6.allOrNothingYes2 = 1;
					}
				}
			}
			if (spawnerBasic.multipleInChunk == 0 && !flag5)
			{
				this.Spawn(spawnerBasic, text2);
			}
			else if (!flag5)
			{
				foreach (SpawnerBasic spawnerBasic7 in list)
				{
					if (!spawnerBasic7.spawned && spawnerBasic7.startingChunk == spawnerBasic.startingChunk && spawnerBasic7.spawnerID != spawnerBasic.spawnerID && spawnerBasic7.multipleInChunk == spawnerBasic.multipleInChunk && spawnerBasic7.spawnerType == spawnerBasic.spawnerType)
					{
						spawnerBasic7.mustSpawn = text2;
					}
				}
				this.Spawn(spawnerBasic, text2);
			}
			foreach (SpawnerBasic spawnerBasic8 in list)
			{
				if (!spawnerBasic8.spawned && spawnerBasic8.multipleInScene != string.Empty && spawnerBasic8.multipleInScene != "0" && spawnerBasic8.multipleInScene == spawnerBasic.multipleInScene && spawnerBasic8.spawnerType == spawnerBasic.spawnerType)
				{
					spawnerBasic8.mustSpawn = text2;
				}
			}
		}
		else if (flag2)
		{
			if (spawnerBasic.allOrNothingChunk != 0)
			{
				foreach (SpawnerBasic spawnerBasic9 in list)
				{
					if (!spawnerBasic9.spawned && spawnerBasic9.allOrNothingYes == 0 && spawnerBasic9.startingChunk == spawnerBasic.startingChunk && spawnerBasic9.allOrNothingChunk == spawnerBasic.allOrNothingChunk)
					{
						spawnerBasic9.allOrNothingYes = 2;
					}
				}
			}
			if (spawnerBasic.allOrNothingScene != string.Empty)
			{
				foreach (SpawnerBasic spawnerBasic10 in list)
				{
					if (!spawnerBasic10.spawned && spawnerBasic10.allOrNothingYes2 == 0 && spawnerBasic10.allOrNothingScene == spawnerBasic.allOrNothingScene)
					{
						spawnerBasic10.allOrNothingYes2 = 2;
					}
				}
			}
		}
	}

	public void Spawn(SpawnerBasic spawnerBasic, string spawnerName)
	{
		Vector2 vector = Vector2.zero;
		Vector2 vector2 = new Vector2(spawnerBasic.myScaleX, spawnerBasic.myScaleY);
		Chunk startingChunkReal = spawnerBasic.startingChunkReal;
		Vector2 vector3 = new Vector2(spawnerBasic.myPosX, spawnerBasic.myPosY) / 64f * 0.64f;
		if (spawnerBasic.levelEditorSpawner)
		{
		}
		if (startingChunkReal.chunkDirX == "Reverse" && !spawnerBasic.skipRotations)
		{
			vector3 = new Vector2(-vector3.x, vector3.y);
		}
		if (startingChunkReal.chunkDirY == "Reverse" && !spawnerBasic.skipRotations)
		{
			vector3 = new Vector2(vector3.x, -vector3.y);
		}
		if (startingChunkReal.chunkRotate == 1 && !spawnerBasic.skipRotations)
		{
			vector3 = new Vector2(-vector3.y, vector3.x);
			vector2 = new Vector2(vector2.y, vector2.x);
		}
		vector = new Vector2(spawnerBasic.startingChunkReal.transform.position.x, spawnerBasic.startingChunkReal.transform.position.y) + vector3;
		string spawnerType = spawnerBasic.spawnerType;
		switch (spawnerType)
		{
		case "Wall":
			this.basicWall.Spawn(spawnerBasic, spawnerName, vector, vector2);
			break;
		case "Floor":
			this.basicFloor.Spawn(spawnerBasic, spawnerName, vector, vector2);
			break;
		case "Agent":
			this.basicAgent.Spawn(spawnerBasic, spawnerName, vector, vector2);
			break;
		case "Object":
			this.basicObject.Spawn(spawnerBasic, spawnerName, vector, vector2);
			break;
		case "Item":
			this.basicItem.Spawn(spawnerBasic, spawnerName, vector, vector2);
			break;
		case "Light":
			this.basicLight.Spawn(spawnerBasic, spawnerName, vector, vector2);
			break;
		case "PatrolPoint":
			this.basicPatrolPoint.Spawn(spawnerBasic, spawnerName, vector, vector2);
			break;
		}
	}
}
