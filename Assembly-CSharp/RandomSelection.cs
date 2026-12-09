using System;
using System.Collections.Generic;
using UnityEngine;

public class RandomSelection : MonoBehaviour
{
	public GameController gc;

	public Dictionary<string, RandomList> randomListTable = new Dictionary<string, RandomList>();

	public Dictionary<string, RandomList> randomListTableStatic = new Dictionary<string, RandomList>();

	public bool setupRandomness;

	public int tier1Standard;

	public int tier2Standard;

	public int tier3Standard;

	public int emptyStandard2;

	public int emptyStandard3;

	public bool loadedRandomnessEarly;

	public bool loadedRandomness;

	public bool dontAddToStatic;

	private void Awake()
	{
		this.gc = GameObject.Find("GameController").GetComponent<GameController>();
		this.tier1Standard = 10;
		this.tier2Standard = 7;
		this.tier3Standard = 3;
		this.emptyStandard2 = 5;
		this.emptyStandard3 = 8;
	}

	public void LoadRandomnessEarly()
	{
		this.loadedRandomnessEarly = true;
		RandomFloorsWalls randomFloorsWalls = new RandomFloorsWalls();
		RandomScenarios randomScenarios = new RandomScenarios();
		RandomWalls randomWalls = new RandomWalls();
		randomFloorsWalls.fillFloorsWalls();
		randomScenarios.fillScenarios();
		randomWalls.fillWalls();
		this.fillObjects();
	}

	public void LoadRandomness()
	{
		this.loadedRandomness = true;
		if (this.gc.sessionData.gotData && !this.gc.multiplayerMode && this.gc.sessionData.randomListTable.Count != 0)
		{
			this.randomListTable = this.gc.sessionData.randomListTable;
			this.randomListTableStatic = this.gc.sessionData.randomListTableStatic;
		}
		else if (!this.setupRandomness)
		{
			if (this.gc.sessionData.gotData && this.gc.multiplayerMode && this.gc.sessionData.randomListTable.Count != 0)
			{
				this.randomListTable = this.gc.sessionData.randomListTable;
				this.randomListTableStatic = this.gc.sessionData.randomListTableStatic;
				this.dontAddToStatic = true;
			}
			RandomItems randomItems = new RandomItems();
			RandomObjectItems randomObjectItems = new RandomObjectItems();
			RandomAgentItems randomAgentItems = new RandomAgentItems();
			RandomAgentWeapons randomAgentWeapons = new RandomAgentWeapons();
			RandomAgents randomAgents = new RandomAgents();
			RandomObjects randomObjects = new RandomObjects();
			RandomQuests randomQuests = new RandomQuests();
			RandomSkinHair randomSkinHair = new RandomSkinHair();
			RandomLights randomLights = new RandomLights();
			RandomOther randomOther = new RandomOther();
			randomItems.fillItems();
			randomObjectItems.fillObjectItems();
			randomAgentItems.fillAgentItems();
			randomAgentWeapons.fillAgentWeapons();
			randomAgents.fillAgents();
			randomObjects.fillObjects();
			randomQuests.fillQuests();
			randomSkinHair.fillSkinHair();
			randomLights.fillLights();
			randomOther.fillOther();
			this.setupRandomness = true;
		}
	}

	private void Start()
	{
	}

	public string RandomSelect(string rName, string rCategory)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		RandomList randomList = this.randomListTable[rName];
		if (rCategory != "Items" && randomList.rCategory == "Items" && randomList.rObjectType != "Item")
		{
			text = rName;
		}
		else
		{
			bool flag = false;
			if (this.gc.streamingWorld && (rCategory == "RandomFloorsWalls" || rCategory == "Basic"))
			{
				flag = true;
			}
			if (flag)
			{
				int num = global::UnityEngine.Random.Range(0, randomList.elementList.Count);
				text = randomList.elementList[num].rName;
				text2 = randomList.elementList[num].rName;
				try
				{
					text = this.RandomSelect(text2, rCategory);
				}
				catch
				{
				}
			}
			else
			{
				text = randomList.elementList[0].rName;
				text2 = randomList.elementList[0].rName;
				randomList.elementList.RemoveAt(0);
				if (randomList.elementList.Count == 0)
				{
					foreach (RandomElement randomElement in randomList.elementListDefinition)
					{
						for (int i = 0; i < randomElement.rChance; i++)
						{
							randomList.elementList.Insert(global::UnityEngine.Random.Range(0, randomList.elementList.Count + 1), randomElement);
						}
					}
				}
				try
				{
					text = this.RandomSelect(text2, rCategory);
				}
				catch
				{
				}
			}
		}
		if (text2 == string.Empty)
		{
			text = rName;
		}
		return text;
	}

	public RandomList CreateRandomList(string rName, string rCategory, string rObjectType)
	{
		RandomList randomList = new RandomList();
		RandomList randomList2 = new RandomList();
		if (!this.gc.multiplayerMode || !this.gc.sessionData.gotData || this.gc.sessionData.randomListTable.Count == 0 || !(rCategory != "RandomFloorWall") || !(rCategory != "Scenarios") || !(rCategory != "Walls") || !(rCategory != "Basic"))
		{
			this.randomListTable.Add(rName, randomList);
			if (!this.randomListTableStatic.ContainsKey(rName))
			{
				this.randomListTableStatic.Add(rName, randomList2);
			}
		}
		randomList.rName = rName;
		randomList.rCategory = rCategory;
		randomList.rObjectType = rObjectType;
		randomList2.rName = rName;
		randomList2.rCategory = rCategory;
		randomList2.rObjectType = rObjectType;
		return randomList;
	}

	public RandomElement CreateRandomElement(RandomList rList, string rName, int rChance)
	{
		RandomElement randomElement = new RandomElement();
		randomElement.rName = rName;
		randomElement.rChance = rChance;
		if (!rList.elementListDefinition.Contains(randomElement))
		{
			rList.elementListDefinition.Add(randomElement);
		}
		for (int i = 0; i < rChance; i++)
		{
			rList.elementList.Insert(global::UnityEngine.Random.Range(0, rList.elementList.Count + 1), randomElement);
		}
		if (!this.dontAddToStatic)
		{
			RandomList randomList = this.gc.rnd.randomListTableStatic[rList.rName];
			randomList.elementList.Add(randomElement);
		}
		return randomElement;
	}

	public void fillObjects()
	{
		RandomList randomList = this.CreateRandomList("Test", "Basic", "Object");
		this.CreateRandomElement(randomList, "TrashCan", 30);
		this.CreateRandomElement(randomList, "Computer", 30);
		randomList = this.CreateRandomList(string.Empty, "Basic", "Object");
		this.CreateRandomElement(randomList, "Normal", 30);
	}
}
