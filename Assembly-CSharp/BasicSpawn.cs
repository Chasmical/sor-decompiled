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

	public void DetermineSpawnType(SpawnerBasic spawnerBasic, Chunk startingChunkReal)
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
		if (spawnerBasic.scenarioYes == 0 && spawnerBasic.scenarioChunk != "")
		{
			string text;
			for (;;)
			{
				spawnerBasic.scenarioChunk == "Hideout";
				if (spawnerBasic.scenarioChunk == "ScenarioDifficulty")
				{
					int num = this.gc.sessionDataBig.curLevelEndless;
					if (this.gc.customLevel && this.gc.loadLevel.customLevel.levelDifficulty != 0)
					{
						num = this.gc.loadLevel.customLevel.levelDifficulty;
					}
					if (startingChunkReal.giveQuest > 0)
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
						text = this.rnd.RandomSelect("ScenarioDifficultyLevel" + num3.ToString() + "Quest_" + startingChunkReal.giveQuest.ToString(), "Scenarios");
						if (text == "ScenarioDifficulty4" || text == "ScenarioDifficulty5")
						{
							text = "ScenarioDifficulty3";
						}
					}
					else if (this.gc.staticChunk != "" && !this.gc.streamingWorld)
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
						if (num5 == 0)
						{
							num5 = 1;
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
					using (List<SpawnerBasic>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SpawnerBasic spawnerBasic2 = enumerator.Current;
							if (spawnerBasic2.startingChunk == spawnerBasic.startingChunk && spawnerBasic2.scenarioChunk == "")
							{
								spawnerBasic2.scenarioChoice = text;
							}
						}
						goto IL_04C2;
					}
					goto IL_049E;
				}
				goto IL_049E;
				IL_04C2:
				bool flag3 = true;
				if (flag3)
				{
					break;
				}
				continue;
				IL_049E:
				try
				{
					text = this.rnd.RandomSelect(spawnerBasic.scenarioChunk, "Scenarios");
				}
				catch
				{
					text = spawnerBasic.scenarioChunk;
				}
				goto IL_04C2;
			}
			if (this.gc.scenario != "")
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
		if (spawnerBasic.scenarioYes2 == 0 && spawnerBasic.scenarioScene != "")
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
			if (this.gc.scenario != "")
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
			if (!startingChunkReal.chestAdded)
			{
				spawnerBasic.spawnerName = "ChestGood";
				startingChunkReal.chestAdded = true;
			}
			else
			{
				spawnerBasic.spawnerName = "ImportantObjectNoChests";
			}
		}
		string text2 = "";
		if (spawnerBasic.spawnerName == "SpawnerAgent" || spawnerBasic.spawnerName == "SpawnerFloor" || spawnerBasic.spawnerName == "SpawnerItem" || spawnerBasic.spawnerName == "SpawnerObject" || spawnerBasic.spawnerName == "SpawnerPatrolPoint" || spawnerBasic.spawnerName == "SpawnerWall" || spawnerBasic.spawnerName == "SpawnerLight")
		{
			spawnerBasic.type = "";
		}
		else
		{
			spawnerBasic.type = spawnerBasic.spawnerName;
		}
		if (this.gc.levelTheme == 1)
		{
			if (spawnerBasic.spawnerName == "HideoutAgent" && startingChunkReal.description == "Hideout")
			{
				spawnerBasic.type = "HideoutAgentIndustrial";
			}
		}
		else if (this.gc.levelTheme == 2)
		{
			if (spawnerBasic.spawnerName == "ShadyInteriorLight" && (startingChunkReal.description == "Hideout" || startingChunkReal.description == "Factory"))
			{
				spawnerBasic.type = "ShadyInteriorLightLevel3";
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
			if (this.gc.levelTheme == 3)
			{
				spawnerBasic.type = "DowntownAgent";
			}
			else if ((this.gc.levelTheme == 4 || this.gc.levelTheme == 5) && startingChunkReal.description != "DeportationCenter" && startingChunkReal.description != "Zoo")
			{
				spawnerBasic.type = "UptownAgent";
			}
		}
		else if (spawnerBasic.type == "DowntownAgent")
		{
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
			if (this.gc.levelTheme == 1)
			{
				spawnerBasic.type = "SlumsAgent";
			}
			else if (this.gc.levelTheme == 3)
			{
				spawnerBasic.type = "DowntownAgent";
			}
		}
		else if (spawnerBasic.type == "Hooligans" && (this.gc.levelTheme == 4 || this.gc.levelTheme == 5) && startingChunkReal.description != "DeportationCenter" && startingChunkReal.description != "Zoo" && startingChunkReal.description != "PoliceStation")
		{
			spawnerBasic.type = "UptownAgent";
		}
		if (flag)
		{
			bool flag5 = false;
			if (spawnerBasic.mustSpawn != "")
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
							text2 = this.gc.Choose<string>("Cop", "Cop2", Array.Empty<string>());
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
					if (spawnerBasic.oneOfEachChunk != 0 || (!(spawnerBasic.oneOfEachScene == "") && !this.gc.streamingWorld))
					{
						foreach (OneOfEachTracker oneOfEachTracker in this.loadLevel.oneOfEachList)
						{
							if (spawnerBasic.oneOfEachChunk != 0 && spawnerBasic.startingChunk == oneOfEachTracker.startingChunk && oneOfEachTracker.chunkOOE == spawnerBasic.oneOfEachChunk && oneOfEachTracker.ObjectName == text2)
							{
								flag6 = false;
							}
							else if (spawnerBasic.oneOfEachScene != "" && oneOfEachTracker.sceneOOE == spawnerBasic.oneOfEachScene && oneOfEachTracker.ObjectName == text2 && !this.gc.streamingWorld)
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
				else if (spawnerBasic.oneOfEachChunk != 0 || (spawnerBasic.oneOfEachScene != "" && !this.gc.streamingWorld))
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
			if (!(spawnerBasic.allOrNothingScene == "") || spawnerBasic.allOrNothingYes2 != 0)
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
				this.Spawn(spawnerBasic, text2, startingChunkReal);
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
				this.Spawn(spawnerBasic, text2, startingChunkReal);
			}
			using (List<SpawnerBasic>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SpawnerBasic spawnerBasic8 = enumerator.Current;
					if (!spawnerBasic8.spawned && spawnerBasic8.multipleInScene != "" && spawnerBasic8.multipleInScene != "0" && spawnerBasic8.multipleInScene == spawnerBasic.multipleInScene && spawnerBasic8.spawnerType == spawnerBasic.spawnerType)
					{
						spawnerBasic8.mustSpawn = text2;
					}
				}
				return;
			}
		}
		if (flag2)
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
			if (spawnerBasic.allOrNothingScene != "")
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

	public void Spawn(SpawnerBasic spawnerBasic, string spawnerName, Chunk startingChunkReal)
	{
		Vector2 vector = Vector2.zero;
		Vector2 vector2 = new Vector2(spawnerBasic.myScaleX, spawnerBasic.myScaleY);
		Vector2 vector3 = new Vector2(spawnerBasic.myPosX, spawnerBasic.myPosY) / 64f * 0.64f;
		bool levelEditorSpawner = spawnerBasic.levelEditorSpawner;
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
		vector = new Vector2(startingChunkReal.transform.position.x, startingChunkReal.transform.position.y) + vector3;
		string spawnerType = spawnerBasic.spawnerType;
		if (spawnerType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(spawnerType);
			if (num <= 701293109U)
			{
				if (num != 47067171U)
				{
					if (num != 526680070U)
					{
						if (num != 701293109U)
						{
							return;
						}
						if (!(spawnerType == "Wall"))
						{
							return;
						}
						this.basicWall.Spawn(spawnerBasic, spawnerName, vector, vector2, startingChunkReal);
						return;
					}
					else
					{
						if (!(spawnerType == "Item"))
						{
							return;
						}
						this.basicItem.Spawn(spawnerBasic, spawnerName, vector, vector2, startingChunkReal);
						return;
					}
				}
				else
				{
					if (!(spawnerType == "PatrolPoint"))
					{
						return;
					}
					this.basicPatrolPoint.Spawn(spawnerBasic, spawnerName, vector, vector2, startingChunkReal);
				}
			}
			else if (num <= 2329082063U)
			{
				if (num != 1587810493U)
				{
					if (num != 2329082063U)
					{
						return;
					}
					if (!(spawnerType == "Light"))
					{
						return;
					}
					this.basicLight.Spawn(spawnerBasic, spawnerName, vector, vector2, startingChunkReal);
					return;
				}
				else
				{
					if (!(spawnerType == "Floor"))
					{
						return;
					}
					this.basicFloor.Spawn(spawnerBasic, spawnerName, vector, vector2, startingChunkReal);
					return;
				}
			}
			else if (num != 3851314394U)
			{
				if (num != 4121228870U)
				{
					return;
				}
				if (!(spawnerType == "Agent"))
				{
					return;
				}
				this.basicAgent.Spawn(spawnerBasic, spawnerName, vector, vector2, startingChunkReal);
				return;
			}
			else
			{
				if (!(spawnerType == "Object"))
				{
					return;
				}
				this.basicObject.Spawn(spawnerBasic, spawnerName, vector, vector2, startingChunkReal);
				return;
			}
		}
	}
}
