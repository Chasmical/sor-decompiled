using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.UI;

public class Quests : MonoBehaviour
{
	private GameController gc;

	public GameResources gr;

	public RandomSelection rnd;

	public TileInfo tileInfo;

	public LoadLevel loadLevel;

	public GameObject questMarkerPrefab;

	public GameObject questMarkerSmallPrefab;

	public GameObject questMarkerTextPrefab;

	public GameObject chooseQuestButtonPrefab;

	public List<Quest> mainQuestList = new List<Quest>();

	public List<Quest> unchangingQuestList = new List<Quest>();

	public List<string> questItemsGiven = new List<string>();

	public List<string> questRetrieveItemsGiven = new List<string>();

	public List<string> levelQuestTypes = new List<string>();

	public List<PlayfieldObject> bigQuestObjectList = new List<PlayfieldObject>();

	public List<Coroutine> questCoroutineList = new List<Coroutine>();

	public List<int> triedBigQuestChunks = new List<int>();

	public List<Agent> streamingQuestAgentList = new List<Agent>();

	public List<QuestLight> mainQuestListLight = new List<QuestLight>();

	public bool settingUpQuests;

	public int questTriesMain;

	public int numQuests;

	public bool floorComplete;

	public bool secretWerewolfAssigned;

	public bool guardTargetAssigned;

	public int numGuardSequence;

	public bool createdAssassinTargets;

	public bool guardTargetCheck;

	public QuestSheet questSheet;

	public int questTriesTotal;

	public int totalQuests;

	public string oneQuest;

	private bool realStarted;

	private Chunk chosenChunk;

	public Quest twitchQuest;

	public bool determinedIfCanHaveBigQuests;

	public bool canHaveBigQuestsAllPlayers;

	private int[] bigQuestUpdateTimer = new int[10];

	private void Awake()
	{
		this.questTriesTotal = 4;
		this.totalQuests = 4;
	}

	private void Start()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
	}

	public void RealStart()
	{
		this.realStarted = true;
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.questSheet = this.gc.mainGUI.questSheetScript;
	}

	public QuestLight ConvertToQuestLight(Quest myQuest)
	{
		QuestLight questLight = new QuestLight();
		questLight.questType = myQuest.questType;
		questLight.questFlavor = myQuest.questFlavor;
		questLight.questText = myQuest.questText;
		questLight.hasQuestGiver = myQuest.hasQuestGiver;
		questLight.hasQuestEnder = myQuest.hasQuestEnder;
		if (myQuest.targetItem != null)
		{
			questLight.targetItem = this.gc.saveGame.GetItemLight(myQuest.targetItem);
		}
		questLight.questTargetName1 = myQuest.questTargetName1;
		questLight.questTargetName2 = myQuest.questTargetName2;
		questLight.questTargetName3 = myQuest.questTargetName3;
		if (myQuest.reward1 != null)
		{
			questLight.reward1 = this.gc.saveGame.GetItemLight(myQuest.reward1);
		}
		if (myQuest.reward2 != null)
		{
			questLight.reward2 = this.gc.saveGame.GetItemLight(myQuest.reward2);
		}
		if (myQuest.startingItem1 != null)
		{
			questLight.startingItem1 = this.gc.saveGame.GetItemLight(myQuest.startingItem1);
		}
		if (myQuest.startingItem2 != null)
		{
			questLight.startingItem2 = this.gc.saveGame.GetItemLight(myQuest.startingItem2);
		}
		questLight.chunkQuestGiver = myQuest.chunkQuestGiver;
		questLight.chunkQuestEnder = myQuest.chunkQuestEnder;
		questLight.chunkTarget = myQuest.chunkTarget;
		questLight.totalTargets = myQuest.totalTargets;
		questLight.targetIDName = myQuest.targetIDName;
		questLight.tookRetrieveTarget = myQuest.tookRetrieveTarget;
		questLight.questStatus = myQuest.questStatus;
		questLight.questStatusCode = myQuest.questStatusCode;
		questLight.wasAccepted = myQuest.wasAccepted;
		questLight.failureReason = myQuest.failureReason;
		questLight.questSlotNum = myQuest.questSlotNum;
		questLight.playerTally = myQuest.playerTally;
		questLight.itemsDestroyed = myQuest.itemsDestroyed;
		questLight.chosenChunkID = myQuest.chosenChunkID;
		questLight.ownerID = myQuest.ownerID;
		questLight.ownerIDs = new int[myQuest.ownerIDs.Count];
		for (int i = 0; i < myQuest.ownerIDs.Count; i++)
		{
			questLight.ownerIDs[i] = myQuest.ownerIDs[i];
		}
		questLight.discovered = myQuest.discovered;
		questLight.setTeleportOnce = myQuest.setTeleportOnce;
		questLight.killedOnQuest = myQuest.killedOnQuest;
		questLight.angeredOnQuest = myQuest.angeredOnQuest;
		questLight.boughtItem = myQuest.boughtItem;
		questLight.questNum = myQuest.questNum;
		questLight.extraVar = myQuest.extraVar;
		if (myQuest.questGiver != null)
		{
			questLight.questGiverID = myQuest.questGiver.streamingChunkObjectID;
			questLight.questGiverName = myQuest.questGiver.agentName;
			questLight.questGiverPosX = myQuest.questGiver.tr.position.x;
			questLight.questGiverPosY = myQuest.questGiver.tr.position.y;
		}
		if (myQuest.questEnder != null)
		{
			questLight.questEnderID = myQuest.questEnder.streamingChunkObjectID;
			questLight.questEnderName = myQuest.questEnder.agentName;
			questLight.questEnderPosX = myQuest.questEnder.tr.position.x;
			questLight.questEnderPosY = myQuest.questEnder.tr.position.y;
		}
		if (myQuest.player != null)
		{
			questLight.playerID = myQuest.player.isPlayer;
		}
		questLight.questTargetDestroyed = new bool[3];
		questLight.questTargetDead = new bool[3];
		questLight.questTargetZombified = new bool[3];
		if (myQuest.questTarget1 != null && myQuest.questTarget1.gameObject.activeSelf)
		{
			questLight.questTarget1ID = myQuest.questTarget1.streamingChunkObjectID;
			if (myQuest.questTarget1.isAgent)
			{
				questLight.questTarget1Type = "Agent";
				questLight.questTargetDead[0] = myQuest.questTarget1.GetComponent<Agent>().dead;
				questLight.questTargetZombified[0] = myQuest.questTarget1.GetComponent<Agent>().zombified;
			}
			else if (myQuest.questTarget1.isObjectReal)
			{
				questLight.questTarget1Type = "Object";
				questLight.questTargetDestroyed[0] = myQuest.questTarget1.GetComponent<ObjectReal>().destroying;
			}
			else if (myQuest.questTarget1.isItem)
			{
				questLight.questTarget1Type = "Item";
			}
			questLight.questTarget1NameReal = myQuest.questTarget1.objectName;
			questLight.questTarget1PosX = this.gc.streamingWorldController.SetWorldActualPos(myQuest.questTarget1.tr.position.x);
			questLight.questTarget1PosY = this.gc.streamingWorldController.SetWorldActualPos(myQuest.questTarget1.tr.position.y);
		}
		if (myQuest.questTarget2 != null && myQuest.questTarget2.gameObject.activeSelf)
		{
			questLight.questTarget2ID = myQuest.questTarget2.streamingChunkObjectID;
			if (myQuest.questTarget2.isAgent)
			{
				questLight.questTarget2Type = "Agent";
				questLight.questTargetDead[1] = myQuest.questTarget2.GetComponent<Agent>().dead;
				questLight.questTargetZombified[1] = myQuest.questTarget2.GetComponent<Agent>().zombified;
			}
			else if (myQuest.questTarget2.isObjectReal)
			{
				questLight.questTarget2Type = "Object";
				questLight.questTargetDestroyed[1] = myQuest.questTarget2.GetComponent<ObjectReal>().destroying;
			}
			else if (myQuest.questTarget2.isItem)
			{
				questLight.questTarget2Type = "Item";
			}
			questLight.questTarget2NameReal = myQuest.questTarget2.objectName;
			questLight.questTarget2PosX = this.gc.streamingWorldController.SetWorldActualPos(myQuest.questTarget2.tr.position.x);
			questLight.questTarget2PosY = this.gc.streamingWorldController.SetWorldActualPos(myQuest.questTarget2.tr.position.y);
		}
		if (myQuest.questTarget3 != null && myQuest.questTarget3.gameObject.activeSelf)
		{
			questLight.questTarget3ID = myQuest.questTarget3.streamingChunkObjectID;
			if (myQuest.questTarget3.isAgent)
			{
				questLight.questTarget3Type = "Agent";
				questLight.questTargetDead[2] = myQuest.questTarget3.GetComponent<Agent>().dead;
				questLight.questTargetZombified[2] = myQuest.questTarget3.GetComponent<Agent>().zombified;
			}
			else if (myQuest.questTarget3.isObjectReal)
			{
				questLight.questTarget3Type = "Object";
				questLight.questTargetDestroyed[2] = myQuest.questTarget3.GetComponent<ObjectReal>().destroying;
			}
			else if (myQuest.questTarget3.isItem)
			{
				questLight.questTarget3Type = "Item";
			}
			questLight.questTarget3NameReal = myQuest.questTarget3.objectName;
			questLight.questTarget3PosX = this.gc.streamingWorldController.SetWorldActualPos(myQuest.questTarget3.tr.position.x);
			questLight.questTarget3PosY = this.gc.streamingWorldController.SetWorldActualPos(myQuest.questTarget3.tr.position.y);
		}
		return questLight;
	}

	public Quest ConvertToQuest(QuestLight myQuestLight, Quest quest)
	{
		quest.questType = myQuestLight.questType;
		quest.questFlavor = myQuestLight.questFlavor;
		quest.questText = myQuestLight.questText;
		quest.hasQuestGiver = myQuestLight.hasQuestGiver;
		quest.hasQuestEnder = myQuestLight.hasQuestEnder;
		if (myQuestLight.targetItem != null)
		{
			quest.targetItem = this.gc.saveGame.GetItem(myQuestLight.targetItem);
		}
		quest.questTargetName1 = myQuestLight.questTargetName1;
		quest.questTargetName2 = myQuestLight.questTargetName2;
		quest.questTargetName3 = myQuestLight.questTargetName3;
		if (myQuestLight.reward1 != null)
		{
			quest.reward1 = this.gc.saveGame.GetItem(myQuestLight.reward1);
		}
		if (myQuestLight.reward2 != null)
		{
			quest.reward2 = this.gc.saveGame.GetItem(myQuestLight.reward2);
		}
		if (myQuestLight.startingItem1 != null)
		{
			quest.startingItem1 = this.gc.saveGame.GetItem(myQuestLight.startingItem1);
		}
		if (myQuestLight.startingItem2 != null)
		{
			quest.startingItem2 = this.gc.saveGame.GetItem(myQuestLight.startingItem2);
		}
		quest.chunkQuestGiver = myQuestLight.chunkQuestGiver;
		quest.chunkQuestEnder = myQuestLight.chunkQuestEnder;
		quest.chunkTarget = myQuestLight.chunkTarget;
		quest.totalTargets = myQuestLight.totalTargets;
		quest.targetIDName = myQuestLight.targetIDName;
		quest.tookRetrieveTarget = myQuestLight.tookRetrieveTarget;
		quest.questStatus = myQuestLight.questStatus;
		quest.questStatusCode = myQuestLight.questStatusCode;
		quest.wasAccepted = myQuestLight.wasAccepted;
		quest.failureReason = myQuestLight.failureReason;
		quest.questSlotNum = myQuestLight.questSlotNum;
		quest.playerTally = myQuestLight.playerTally;
		quest.itemsDestroyed = myQuestLight.itemsDestroyed;
		quest.chosenChunkID = myQuestLight.chosenChunkID;
		quest.ownerID = myQuestLight.ownerID;
		quest.ownerIDs.Clear();
		for (int i = 0; i < myQuestLight.ownerIDs.Length; i++)
		{
			quest.ownerIDs.Add(myQuestLight.ownerIDs[i]);
		}
		quest.discovered = myQuestLight.discovered;
		quest.setTeleportOnce = myQuestLight.setTeleportOnce;
		quest.killedOnQuest = myQuestLight.killedOnQuest;
		quest.angeredOnQuest = myQuestLight.angeredOnQuest;
		quest.boughtItem = myQuestLight.boughtItem;
		quest.questNum = myQuestLight.questNum;
		quest.extraVar = myQuestLight.extraVar;
		return quest;
	}

	public void setupQuests()
	{
		this.settingUpQuests = true;
		this.questItemsGiven.Remove("Money");
		this.questItemsGiven.Remove("TwitchMystery");
		this.questItemsGiven.Remove("Nugget");
		if (this.gc.loadLevel.LevelContainsMayor())
		{
			this.oneQuest = "MayorQuest";
		}
		if (this.oneQuest != "" || this.gc.levelType == "Tutorial" || this.gc.streamingWorld)
		{
			this.totalQuests = 1;
		}
		this.gc.challenges.Contains("Sandbox");
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum);
			if (this.mainQuestListLight.Count > 0)
			{
				Debug.LogError("ALREADY HAVE QUESTS");
				for (int i = 0; i < this.mainQuestListLight.Count; i++)
				{
					Agent agent = null;
					Agent agent2 = null;
					ObjectReal objectReal = null;
					ObjectReal objectReal2 = null;
					ObjectReal objectReal3 = null;
					QuestLight questLight = this.mainQuestListLight[i];
					if (questLight.questGiverID != 0)
					{
						Agent agent3 = null;
						for (int j = 0; j < this.gc.agentList.Count; j++)
						{
							Agent agent4 = this.gc.agentList[j];
							if (agent4.streamingChunkObjectID == questLight.questGiverID)
							{
								agent3 = agent4;
							}
						}
						if (agent3 == null)
						{
							agent3 = this.gc.spawnerMain.SpawnAgent(new Vector2(questLight.questGiverPosX, questLight.questGiverPosY), null, questLight.questGiverName);
							agent3.fakeStreaming = true;
							agent3.streamingChunkObjectID = questLight.questGiverID;
						}
						agent = agent3;
					}
					if (questLight.questEnderID != 0)
					{
						Agent agent5 = null;
						for (int k = 0; k < this.gc.agentList.Count; k++)
						{
							Agent agent6 = this.gc.agentList[k];
							if (agent6.streamingChunkObjectID == questLight.questEnderID)
							{
								agent5 = agent6;
							}
						}
						if (agent5 == null)
						{
							agent5 = this.gc.spawnerMain.SpawnAgent(new Vector2(questLight.questEnderPosX, questLight.questEnderPosY), null, questLight.questEnderName);
							agent5.fakeStreaming = true;
							agent5.streamingChunkObjectID = questLight.questEnderID;
						}
					}
					int playerID = questLight.playerID;
					for (int l = 0; l < 3; l++)
					{
						int num = 0;
						string text = "";
						string text2 = "";
						bool flag = false;
						bool flag2 = false;
						bool flag3 = false;
						Vector2 vector = Vector2.zero;
						if (l == 0)
						{
							num = questLight.questTarget1ID;
							text = questLight.questTarget1Type;
							text2 = questLight.questTarget1NameReal;
							vector = this.gc.streamingWorldController.GetWorldActualPos(new Vector2(questLight.questTarget1PosX, questLight.questTarget1PosY));
							flag = questLight.questTargetDestroyed[0];
							flag2 = questLight.questTargetDead[0];
							flag3 = questLight.questTargetZombified[0];
						}
						else if (l == 1)
						{
							num = questLight.questTarget2ID;
							text = questLight.questTarget2Type;
							text2 = questLight.questTarget2NameReal;
							vector = this.gc.streamingWorldController.GetWorldActualPos(new Vector2(questLight.questTarget2PosX, questLight.questTarget2PosY));
							flag = questLight.questTargetDestroyed[1];
							flag2 = questLight.questTargetDead[1];
							flag3 = questLight.questTargetZombified[1];
						}
						else if (l == 2)
						{
							num = questLight.questTarget3ID;
							text = questLight.questTarget3Type;
							text2 = questLight.questTarget3NameReal;
							vector = this.gc.streamingWorldController.GetWorldActualPos(new Vector2(questLight.questTarget3PosX, questLight.questTarget3PosY));
							flag = questLight.questTargetDestroyed[2];
							flag2 = questLight.questTargetDead[2];
							flag3 = questLight.questTargetZombified[2];
						}
						if (num != 0)
						{
							if (text == "Agent")
							{
								Agent agent7 = null;
								Debug.LogError("ID: " + questLight.questTarget1ID.ToString());
								for (int m = 0; m < this.gc.agentList.Count; m++)
								{
									Agent agent8 = this.gc.agentList[m];
									if (agent8.streamingChunkObjectID == num)
									{
										agent7 = agent8;
										Debug.LogError("FOUND AGENT");
									}
								}
								if (agent7 == null)
								{
									agent7 = this.gc.spawnerMain.SpawnAgent(vector, null, text2);
									agent7.fakeStreaming = true;
									agent7.streamingChunkObjectID = num;
									agent7.dead = flag2;
									agent7.zombified = flag3;
								}
								agent2 = agent7;
							}
							else if (text == "Object")
							{
								ObjectReal objectReal4 = null;
								for (int n = 0; n < this.gc.objectRealListWithDestroyed.Count; n++)
								{
									ObjectReal objectReal5 = this.gc.objectRealListWithDestroyed[n];
									if (objectReal5.streamingChunkObjectID == num)
									{
										objectReal4 = objectReal5;
										Debug.LogError("FOUND OBJECT");
									}
								}
								if (objectReal4 == null)
								{
									objectReal4 = this.gc.spawnerMain.spawnObjectReal(vector, null, text2);
									objectReal4.fakeStreaming = true;
									objectReal4.streamingChunkObjectID = num;
									objectReal4.destroying = flag;
									objectReal4.destroyed = flag;
								}
								if (l == 0)
								{
									objectReal = objectReal4;
								}
								else if (l == 1)
								{
									objectReal2 = objectReal4;
								}
								else if (l == 2)
								{
									objectReal3 = objectReal4;
								}
							}
							else if (text == "Item")
							{
								Item item = null;
								for (int num2 = 0; num2 < this.gc.itemList.Count; num2++)
								{
									Item item2 = this.gc.itemList[num2];
									if (item2.streamingChunkObjectID == num)
									{
										item = item2;
										Debug.LogError("FOUND ITEM");
									}
								}
								if (item == null)
								{
									string text3 = "SPAWN QUEST ITEM: ";
									Vector2 vector2 = vector;
									Debug.LogError(text3 + vector2.ToString() + " - " + text2);
									InvItem invItem = new InvItem();
									invItem.invItemName = text2;
									invItem.questItem = true;
									invItem.invItemCount = 1;
									invItem.SetupDetails(false);
									item = this.gc.spawnerMain.SpawnItem(vector, invItem, false);
									item.streamingChunkObjectID = num;
								}
							}
						}
					}
					base.StartCoroutine(this.SetupQuestTypeLate("Kill", agent, agent, null, null, true, questLight, i));
				}
				return;
			}
		}
		while (this.questTriesMain < this.questTriesTotal && this.settingUpQuests)
		{
			int num3 = 0;
			bool flag4 = false;
			while (num3 < 100 && !flag4 && this.settingUpQuests)
			{
				Agent agent9 = null;
				Agent agent2 = null;
				ObjectReal objectReal = null;
				ObjectReal objectReal2 = null;
				ObjectReal objectReal3 = null;
				string text4 = "";
				string text5 = "";
				bool flag5 = false;
				int num4 = 0;
				bool flag6 = false;
				if (this.numQuests == this.totalQuests - 1 && this.oneQuest == "" && this.gc.levelType != "Tutorial")
				{
					flag6 = true;
					while (!flag5)
					{
						if (num4 >= 100)
						{
							break;
						}
						agent9 = this.gc.agentList[global::UnityEngine.Random.Range(0, this.gc.agentList.Count)];
						try
						{
							if (!this.CheckIfQuested(agent9, null, "QuestGiver") && (agent9.agentName == "Shopkeeper" || agent9.agentName == "DrugDealer" || (agent9.agentName == "Clerk" && agent9.startingChunkRealDescription != "DeportationCenter") || agent9.agentName == "Bartender"))
							{
								flag5 = true;
							}
							if (agent9.startingChunkReal.giveQuest > 0)
							{
								flag5 = false;
							}
						}
						catch
						{
						}
						num4++;
					}
				}
				else
				{
					flag5 = true;
				}
				if (flag5)
				{
					if (this.gc.streamingWorld)
					{
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + num3);
					}
					bool flag7 = true;
					this.chosenChunk = null;
					if (this.gc.levelType == "Tutorial")
					{
						text4 = "Destroy";
						for (int num5 = 0; num5 < this.gc.objectRealList.Count; num5++)
						{
							ObjectReal objectReal6 = this.gc.objectRealList[num5];
							if (objectReal6.objectName == "Generator")
							{
								objectReal = objectReal6;
								break;
							}
						}
					}
					else if (flag7 && this.oneQuest == "")
					{
						if (agent9 != null)
						{
							agent9.startingChunkReal.quested = true;
						}
						string text6 = "";
						bool flag8 = true;
						if (this.gc.customLevel && num3 < 10 && !this.gc.loadLevel.customLevel.randomizeQuests)
						{
							foreach (Chunk chunk in this.gc.loadLevel.levelChunks)
							{
								if (chunk.specificQuest != "" && chunk.specificQuest != null && chunk.specificQuest != "None" && !chunk.quested && chunk.importantObjects.Count != 0)
								{
									this.chosenChunk = chunk;
									if (chunk.specificQuest != "Random")
									{
										text6 = chunk.specificQuest;
										break;
									}
									break;
								}
							}
						}
						if (this.gc.customLevel && this.chosenChunk == null && !this.gc.loadLevel.customLevel.randomizeQuests)
						{
							flag8 = false;
						}
						if (this.chosenChunk == null && flag8)
						{
							foreach (Chunk chunk2 in this.gc.loadLevel.levelChunks)
							{
								if (chunk2.giveQuest > 0 && !chunk2.quested && chunk2.importantObjects.Count != 0 && this.SpecialCasesCheck(chunk2))
								{
									this.chosenChunk = chunk2;
									break;
								}
							}
						}
						if (this.chosenChunk == null && flag8)
						{
							int num6 = 0;
							foreach (Chunk chunk3 in this.gc.loadLevel.levelChunks)
							{
								if (!chunk3.quested && chunk3.importantObjects.Count != 0 && this.SpecialCasesCheck(chunk3) && chunk3.difficultyLevel > num6)
								{
									num6 = chunk3.difficultyLevel;
									this.chosenChunk = chunk3;
								}
							}
						}
						if (this.numQuests == 0)
						{
							bool flag9 = this.gc.percentChance(30);
							bool flag10 = this.gc.percentChance(10);
							for (int num7 = 0; num7 < this.gc.agentList.Count; num7++)
							{
								Agent agent10 = this.gc.agentList[num7];
								if (agent10.gang != 0 && !agent10.isBigQuestObject && ((agent10.agentName == "Musician" && flag9) || (agent10.agentName == "Mafia" && flag10) || (agent10.agentName == "Gangbanger" && flag10) || (agent10.agentName == "GangbangerB" && flag10)))
								{
									bool flag11 = true;
									for (int num8 = 0; num8 < this.gc.playerAgentList.Count; num8++)
									{
										Agent agent11 = this.gc.playerAgentList[num8];
										if ((agent10.agentName == "Mafia" || agent10.agentName == "Gangbanger" || agent10.agentName == "GangbangerB") && agent11.agentName == agent10.agentName)
										{
											flag11 = false;
										}
									}
									for (int num9 = 0; num9 < this.gc.agentList.Count; num9++)
									{
										Agent agent12 = this.gc.agentList[num9];
										if (agent12.gang == agent10.gang && agent12.isBigQuestObject)
										{
											flag11 = false;
										}
									}
									if (flag11)
									{
										agent2 = agent10;
										this.chosenChunk = null;
										text4 = "Kill";
										break;
									}
								}
							}
						}
						if (this.chosenChunk != null)
						{
							this.chosenChunk.quested = true;
							List<string> list = new List<string>();
							foreach (PlayfieldObject playfieldObject in this.chosenChunk.importantObjects)
							{
								if (playfieldObject.playfieldObjectType == "Agent")
								{
									agent2 = (Agent)playfieldObject;
									if (!this.isAlignedInChunk(agent2))
									{
										if (agent2.prisoner > 0 && agent2.ownerID == 0)
										{
											bool flag12 = false;
											for (int num10 = 0; num10 < this.gc.agentList.Count; num10++)
											{
												if (this.gc.agentList[num10].startingChunk == agent2.startingChunk && this.gc.agentList[num10].prisoner > 0 && this.gc.agentList[num10].prisoner != agent2.prisoner)
												{
													flag12 = true;
													break;
												}
											}
											if (flag12)
											{
												if (this.gc.levelFeeling != "Ooze")
												{
													text4 = this.gc.Choose<string>("Rescue", "Rescue", new string[] { "Rescue" });
												}
												agent2.potentialQuestTypes.Add("PrisonBreak");
												if (!list.Contains("PrisonBreak"))
												{
													list.Add("PrisonBreak");
													list.Add("PrisonBreak");
													list.Add("PrisonBreak");
												}
												bool flag13 = true;
												for (int num11 = 0; num11 < this.gc.playerAgentList.Count; num11++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num11]) == "Hateful")
													{
														flag13 = false;
													}
													if (!agent2.relationships.RelForRescueQuestOkay(this.gc.playerAgentList[num11]))
													{
														flag13 = false;
													}
													if (agent2.agentName == "Gorilla" && this.gc.playerAgentList[num11].bigQuest == "Gorilla" && flag6)
													{
														flag13 = false;
													}
												}
												if (this.gc.multiplayerMode && this.gc.serverPlayer)
												{
													for (int num12 = 0; num12 < this.gc.networkManagerB.nextCharacter.Count; num12++)
													{
														if (!agent2.relationships.RelForRescueQuestOkayMult(this.gc.networkManagerB.nextCharacter[num12]))
														{
															flag13 = false;
														}
														if (agent2.agentName == "Gorilla" && this.gc.networkManagerB.nextCharacter[num12] == "Gorilla" && flag6)
														{
															flag13 = false;
														}
													}
												}
												if (agent2.zombified)
												{
													flag13 = false;
												}
												if (agent9 != null)
												{
													try
													{
														if (agent9.relationships.GetRel(agent2) == "Hateful" || agent9.relationships.GetRel(agent2) == "Annoyed")
														{
															flag13 = false;
														}
													}
													catch
													{
													}
													for (int num13 = 0; num13 < this.gc.agentList.Count; num13++)
													{
														Agent agent13 = this.gc.agentList[num13];
														if (agent13.startingChunk == agent9.startingChunk && agent9.startingChunk != 0 && (agent13.relationships.GetRel(agent2) == "Hateful" || agent13.relationships.GetRel(agent2) == "Annoyed"))
														{
															flag13 = false;
														}
													}
												}
												if (flag13 && this.gc.levelFeeling != "Ooze")
												{
													agent2.potentialQuestTypes.Add("Rescue");
													if (!list.Contains("Rescue"))
													{
														list.Add("Rescue");
													}
												}
												bool flag14 = true;
												for (int num14 = 0; num14 < this.gc.playerAgentList.Count; num14++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num14]) == "Aligned" || ((this.gc.playerAgentList[num14].statusEffects.hasStatusEffect("DontHitOwnKind") || agent2.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[num14].agentName == agent2.agentName))
													{
														flag14 = false;
													}
												}
												if (agent2.zombified)
												{
													flag14 = false;
												}
												if (flag14)
												{
													agent2.potentialQuestTypes.Add("Kill");
													if (!list.Contains("Kill"))
													{
														list.Add("Kill");
													}
												}
											}
											else
											{
												if (this.gc.levelFeeling != "Ooze")
												{
													text4 = this.gc.Choose<string>("Rescue", "Rescue", new string[] { "Rescue" });
												}
												bool flag15 = true;
												for (int num15 = 0; num15 < this.gc.playerAgentList.Count; num15++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num15]) == "Hateful")
													{
														flag15 = false;
													}
													if (!agent2.relationships.RelForRescueQuestOkay(this.gc.playerAgentList[num15]))
													{
														flag15 = false;
													}
													if (agent2.agentName == "Gorilla" && this.gc.playerAgentList[num15].bigQuest == "Gorilla" && flag6)
													{
														flag15 = false;
													}
												}
												if (this.gc.multiplayerMode && this.gc.serverPlayer)
												{
													for (int num16 = 0; num16 < this.gc.networkManagerB.nextCharacter.Count; num16++)
													{
														if (!agent2.relationships.RelForRescueQuestOkayMult(this.gc.networkManagerB.nextCharacter[num16]))
														{
															flag15 = false;
														}
														if (agent2.agentName == "Gorilla" && this.gc.networkManagerB.nextCharacter[num16] == "Gorilla" && flag6)
														{
															flag15 = false;
														}
													}
												}
												if (agent2.zombified)
												{
													flag15 = false;
												}
												if (agent9 != null)
												{
													try
													{
														if (agent9.relationships.GetRel(agent2) == "Hateful" || agent9.relationships.GetRel(agent2) == "Annoyed")
														{
															flag15 = false;
														}
													}
													catch
													{
													}
												}
												if (flag15 && this.gc.levelFeeling != "Ooze")
												{
													agent2.potentialQuestTypes.Add("Rescue");
													if (!list.Contains("Rescue"))
													{
														list.Add("Rescue");
														list.Add("Rescue");
													}
												}
												bool flag16 = true;
												for (int num17 = 0; num17 < this.gc.playerAgentList.Count; num17++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num17]) == "Aligned" || ((this.gc.playerAgentList[num17].statusEffects.hasStatusEffect("DontHitOwnKind") || agent2.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[num17].agentName == agent2.agentName))
													{
														flag16 = false;
													}
												}
												if (agent2.zombified)
												{
													flag16 = false;
												}
												if (flag16)
												{
													agent2.potentialQuestTypes.Add("Kill");
													if (!list.Contains("Kill"))
													{
														list.Add("Kill");
													}
												}
											}
										}
										else if (agent2.agentName == "Slave" && agent2.slaveOwners.Count != 0)
										{
											text4 = "FreeSlave";
											agent2.potentialQuestTypes.Add("FreeSlave");
											if (!list.Contains("FreeSlave"))
											{
												list.Add("FreeSlave");
												list.Add("FreeSlave");
											}
										}
										else
										{
											bool flag17 = false;
											int num18 = 0;
											do
											{
												text4 = this.gc.Choose<string>("Kill", "KillAll", new string[] { "KillAll", "KillAndRetrieve" });
												bool flag18 = true;
												for (int num19 = 0; num19 < this.gc.playerAgentList.Count; num19++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num19]) == "Aligned" || ((this.gc.playerAgentList[num19].statusEffects.hasStatusEffect("DontHitOwnKind") || agent2.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[num19].agentName == agent2.agentName))
													{
														flag18 = false;
													}
												}
												if (agent2.zombified)
												{
													flag18 = false;
												}
												if (flag18)
												{
													agent2.potentialQuestTypes.Add("Kill");
													if (!list.Contains("Kill"))
													{
														list.Add("Kill");
													}
													agent2.potentialQuestTypes.Add("KillAndRetrieve");
													if (!list.Contains("KillAndRetrieve"))
													{
														list.Add("KillAndRetrieve");
													}
													agent9 != null;
													flag17 = true;
												}
												if (agent2.ownerID != 0)
												{
													for (int num20 = 0; num20 < this.gc.agentList.Count; num20++)
													{
														Agent agent14 = this.gc.agentList[num20];
														if (agent2 != agent14 && agent2.startingChunk == agent14.startingChunk && agent2.ownerID == agent14.ownerID && agent2.agentName != "Bouncer" && agent2.agentName != "Guard" && agent2.agentName != "Guard2" && !agent2.ghost && agent14.agentName != "Bouncer" && agent14.agentName != "Guard" && agent14.agentName != "Guard2" && !agent14.ghost)
														{
															bool flag19 = true;
															for (int num21 = 0; num21 < this.gc.playerAgentList.Count; num21++)
															{
																if (agent2.relationships.GetRel(this.gc.playerAgentList[num21]) == "Aligned" || ((this.gc.playerAgentList[num21].statusEffects.hasStatusEffect("DontHitOwnKind") || agent2.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[num21].agentName == agent2.agentName))
																{
																	flag19 = false;
																}
															}
															if (agent2.zombified)
															{
																flag19 = false;
															}
															if (flag19)
															{
																agent2.potentialQuestTypes.Add("KillAll");
																if (!list.Contains("KillAll"))
																{
																	list.Add("KillAll");
																	if ((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 9) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 6))
																	{
																		list.Add("KillAll");
																	}
																	if ((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 12) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 8))
																	{
																		list.Add("KillAll");
																	}
																}
																flag17 = true;
															}
														}
													}
												}
												num18++;
												if (flag17)
												{
													break;
												}
											}
											while (num18 < 100);
										}
									}
								}
								else if (playfieldObject.playfieldObjectType == "ObjectReal")
								{
									objectReal = (ObjectReal)playfieldObject;
									if (!this.isAlignedInChunk(objectReal))
									{
										if (objectReal.GetComponent<InvDatabase>() != null)
										{
											if (!objectReal.plantable)
											{
												if (objectReal.destroyableForQuest)
												{
													text4 = "DestroyAndRetrieve";
													objectReal.potentialQuestTypes.Add("DestroyAndRetrieve");
													if (!list.Contains("DestroyAndRetrieve"))
													{
														list.Add("DestroyAndRetrieve");
													}
												}
												else if (objectReal.chestReal && objectReal.canSpill)
												{
													text4 = "Retrieve";
													objectReal.potentialQuestTypes.Add("Retrieve");
													if (!list.Contains("Retrieve"))
													{
														list.Add("Retrieve");
													}
												}
											}
										}
										else if (objectReal.usable)
										{
											for (int num22 = 0; num22 < this.gc.objectRealList.Count; num22++)
											{
												ObjectReal objectReal7 = this.gc.objectRealList[num22];
												if (objectReal != objectReal7 && objectReal.startingChunk == objectReal7.startingChunk && objectReal.objectName == objectReal7.objectName)
												{
													text4 = "UseAll";
													objectReal.potentialQuestTypes.Add("UseAll");
													if (!list.Contains("UseAll"))
													{
														list.Add("UseAll");
														list.Add("UseAll");
													}
												}
											}
										}
										else if (!objectReal.OnFloor && (!objectReal.bulletsCanPass || !objectReal.meleeCanPass) && !objectReal.cantBeDestroyed && objectReal.damageAccumulates)
										{
											bool flag20 = true;
											text4 = "Destroy";
											for (int num23 = 0; num23 < this.gc.playerAgentList.Count; num23++)
											{
												if ((objectReal.objectName == "Generator" || objectReal.objectName == "Generator2") && this.gc.playerAgentList[num23].bigQuest == "Soldier" && flag6)
												{
													flag20 = false;
												}
												if (objectReal.objectName == "PowerBox" && this.gc.playerAgentList[num23].bigQuest == "RobotPlayer" && flag6)
												{
													flag20 = false;
												}
											}
											if (this.gc.multiplayerMode && this.gc.serverPlayer)
											{
												for (int num24 = 0; num24 < this.gc.networkManagerB.nextCharacter.Count; num24++)
												{
													if ((objectReal.objectName == "Generator" || objectReal.objectName == "Generator2") && this.gc.networkManagerB.nextCharacter[num24] == "Soldier" && flag6)
													{
														flag20 = false;
													}
													if (objectReal.objectName == "PowerBox" && this.gc.networkManagerB.nextCharacter[num24] == "RobotPlayer" && flag6)
													{
														flag20 = false;
													}
												}
											}
											if (flag20)
											{
												objectReal.potentialQuestTypes.Add("Destroy");
												if (!list.Contains("Destroy"))
												{
													list.Add("Destroy");
												}
												for (int num25 = 0; num25 < this.gc.objectRealList.Count; num25++)
												{
													ObjectReal objectReal8 = this.gc.objectRealList[num25];
													if (objectReal != objectReal8 && objectReal.startingChunk == objectReal8.startingChunk && objectReal.objectName == objectReal8.objectName)
													{
														text4 = "DestroyAll";
														objectReal.potentialQuestTypes.Add("DestroyAll");
														if (!list.Contains("DestroyAll"))
														{
															list.Add("DestroyAll");
															list.Add("DestroyAll");
														}
													}
												}
											}
										}
									}
								}
							}
							agent2 = null;
							objectReal = null;
							int num26 = 0;
							if (list.Count > 0)
							{
								bool flag21 = true;
								if (text6 != "" && list.Contains(text6))
								{
									flag21 = false;
									text4 = text6;
								}
								if (flag21)
								{
									do
									{
										text4 = list[global::UnityEngine.Random.Range(0, list.Count)];
										num26++;
									}
									while (num26 < 30 && this.levelQuestTypes.Contains(text4));
								}
								this.levelQuestTypes.Add(text4);
								using (List<PlayfieldObject>.Enumerator enumerator2 = this.chosenChunk.importantObjects.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										PlayfieldObject playfieldObject2 = enumerator2.Current;
										if (playfieldObject2.potentialQuestTypes.Contains(text4))
										{
											if (playfieldObject2.playfieldObjectType == "Agent")
											{
												agent2 = (Agent)playfieldObject2;
												break;
											}
											if (playfieldObject2.playfieldObjectType == "ObjectReal")
											{
												objectReal = (ObjectReal)playfieldObject2;
												break;
											}
										}
									}
									goto IL_1E99;
								}
							}
							string text7 = "Couldn't find potential quest within chunk: ";
							Chunk chunk4 = this.chosenChunk;
							Debug.Log(text7 + ((chunk4 != null) ? chunk4.ToString() : null));
						}
					}
					IL_1E99:
					if (this.oneQuest != "")
					{
						if (this.oneQuest == "MayorQuest")
						{
							text4 = "MayorQuest";
							for (int num27 = 0; num27 < this.gc.agentList.Count; num27++)
							{
								if (this.gc.agentList[num27].agentName == "Mayor")
								{
									agent2 = this.gc.agentList[num27];
									this.chosenChunk = agent2.startingChunkReal;
									break;
								}
							}
						}
						else if (this.oneQuest == "FindBombs")
						{
							text4 = "FindBombs";
							int num28 = 0;
							foreach (Chunk chunk5 in this.gc.loadLevel.levelChunks)
							{
								if (chunk5.giveQuest > 0 && !chunk5.quested)
								{
									foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.chestDic)
									{
										ObjectReal value = keyValuePair.Value;
										if (value.startingChunkReal == chunk5 && value.canSpill && this.gc.tileInfo.IsIndoors(value.tr.position) && value.objectName != "WasteBasket")
										{
											if (num28 == 0)
											{
												objectReal = value;
											}
											else if (num28 == 1)
											{
												objectReal2 = value;
											}
											else if (num28 == 2)
											{
												objectReal3 = value;
											}
											num28++;
											chunk5.quested = true;
											break;
										}
									}
									if (num28 == 3)
									{
										break;
									}
								}
							}
							int num29 = 0;
							while (num28 < 3 && num29 < 5)
							{
								foreach (Chunk chunk6 in this.gc.loadLevel.levelChunks)
								{
									if (!chunk6.quested)
									{
										foreach (KeyValuePair<int, ObjectReal> keyValuePair2 in this.gc.chestDic)
										{
											ObjectReal value2 = keyValuePair2.Value;
											if (value2.startingChunkReal == chunk6 && value2.canSpill && this.gc.tileInfo.IsIndoors(value2.tr.position))
											{
												if (num28 == 0)
												{
													objectReal = value2;
												}
												else if (num28 == 1)
												{
													objectReal2 = value2;
												}
												else if (num28 == 2)
												{
													objectReal3 = value2;
												}
												num28++;
												chunk6.quested = true;
												break;
											}
										}
										if (num28 == 3)
										{
											break;
										}
									}
								}
								num29++;
							}
							num29 = 0;
							while (num28 < 3 && num29 < 5)
							{
								foreach (KeyValuePair<int, ObjectReal> keyValuePair3 in this.gc.chestDic)
								{
									ObjectReal value3 = keyValuePair3.Value;
									if (value3.canSpill && value3 != objectReal && value3 != objectReal2 && value3 != objectReal3)
									{
										if (num28 == 0)
										{
											objectReal = value3;
										}
										else if (num28 == 1)
										{
											objectReal2 = value3;
										}
										else if (num28 == 2)
										{
											objectReal3 = value3;
										}
										num28++;
										break;
									}
								}
								if (num28 == 3)
								{
									break;
								}
								num29++;
							}
						}
					}
					if (text4 == "")
					{
						text4 = "Kill";
					}
					if (agent9 != null)
					{
						text5 = this.setQuestInfo(agent9.agentName, text4);
					}
					if (this.gc.streamingWorld)
					{
						text4 = "Kill";
					}
					if (text4 != null)
					{
						uint num30 = <PrivateImplementationDetails>.ComputeStringHash(text4);
						if (num30 <= 1230354862U)
						{
							if (num30 <= 740927535U)
							{
								if (num30 <= 321077238U)
								{
									if (num30 != 24605961U)
									{
										if (num30 == 321077238U)
										{
											if (text4 == "DestroyAndRetrieve")
											{
												if (objectReal == null)
												{
													objectReal = this.FindObjectType(text5, agent9, "Object");
												}
												if (objectReal != null)
												{
													this.SetupQuestType(text4, agent9, objectReal, null, null, flag6);
													this.numQuests++;
													flag4 = true;
												}
											}
										}
									}
									else if (text4 == "PlantItem")
									{
										if (objectReal == null)
										{
											objectReal = this.FindObjectType(text5, agent9, "Object");
										}
										if (objectReal != null)
										{
											this.SetupQuestType(text4, agent9, objectReal, null, null, flag6);
											this.numQuests++;
											flag4 = true;
										}
									}
								}
								else if (num30 != 637477804U)
								{
									if (num30 != 737074361U)
									{
										if (num30 == 740927535U)
										{
											if (text4 == "UseAll")
											{
												if (objectReal == null)
												{
													objectReal = this.FindObjectType(text5, agent9, "Object");
												}
												if (objectReal != null)
												{
													this.SetupQuestType(text4, agent9, objectReal, null, null, flag6);
													this.numQuests++;
													flag4 = true;
												}
											}
										}
									}
									else if (text4 == "Kill")
									{
										if (agent2 == null)
										{
											agent2 = this.FindAgentType(text5, agent9, "Enemy");
										}
										if (agent2 != null)
										{
											this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
											this.numQuests++;
											flag4 = true;
										}
									}
								}
								else if (text4 == "Rescue")
								{
									if (agent2 == null)
									{
										agent2 = this.FindAgentType(text5, agent9, "Prisoner");
									}
									if (agent2 != null)
									{
										this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
										this.numQuests++;
										flag4 = true;
									}
								}
							}
							else if (num30 <= 778721476U)
							{
								if (num30 != 748805737U)
								{
									if (num30 == 778721476U)
									{
										if (text4 == "DestroyAll")
										{
											if (objectReal == null)
											{
												objectReal = this.FindObjectType(text5, agent9, "Object");
											}
											if (objectReal != null)
											{
												this.SetupQuestType(text4, agent9, objectReal, null, null, flag6);
												this.numQuests++;
												flag4 = true;
											}
										}
									}
								}
								else if (text4 == "Retrieve")
								{
									if (objectReal == null)
									{
										objectReal = this.FindRetrieveLocation(null, agent9, "Object");
									}
									if (objectReal != null)
									{
										this.SetupQuestType(text4, agent9, objectReal, null, null, flag6);
										this.numQuests++;
										flag4 = true;
									}
								}
							}
							else if (num30 != 915147270U)
							{
								if (num30 != 1172247267U)
								{
									if (num30 == 1230354862U)
									{
										if (text4 == "Deliver")
										{
											if (agent2 == null)
											{
												agent2 = this.FindAgentType(text5, agent9, "QuestEnder");
											}
											if (agent2 != null)
											{
												this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
												this.numQuests++;
												flag4 = true;
											}
										}
									}
								}
								else if (text4 == "RoughUp")
								{
									if (agent2 == null)
									{
										agent2 = this.FindAgentType(text5, agent9, "Enemy");
									}
									if (agent2 != null)
									{
										this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
										this.numQuests++;
										flag4 = true;
									}
								}
							}
							else if (text4 == "RetrieveDontKill")
							{
								if (agent2 == null)
								{
									agent2 = this.FindAgentType(text5, agent9, "Enemy");
								}
								if (agent2 != null)
								{
									objectReal = this.FindRetrieveDontKillLocation(null, agent9, "Object", agent2);
									if (objectReal != null)
									{
										this.SetupQuestType(text4, agent9, objectReal, agent2, null, flag6);
										this.numQuests++;
										flag4 = true;
									}
								}
							}
						}
						else if (num30 <= 2624426747U)
						{
							if (num30 <= 1593263083U)
							{
								if (num30 != 1299621093U)
								{
									if (num30 == 1593263083U)
									{
										if (text4 == "MayorQuest")
										{
											if (agent2 != null)
											{
												this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
												this.numQuests++;
												flag4 = true;
											}
										}
									}
								}
								else if (text4 == "Destroy")
								{
									if (objectReal == null)
									{
										objectReal = this.FindObjectType(text5, agent9, "Object");
									}
									if (objectReal != null)
									{
										this.SetupQuestType(text4, agent9, objectReal, null, null, flag6);
										this.numQuests++;
										flag4 = true;
									}
								}
							}
							else if (num30 != 1758578471U)
							{
								if (num30 != 1968442976U)
								{
									if (num30 == 2624426747U)
									{
										if (text4 == "GiveStatusEffect")
										{
											if (agent2 == null)
											{
												agent2 = this.FindAgentType(text5, agent9, "Enemy");
											}
											if (agent2 != null)
											{
												this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
												this.numQuests++;
												flag4 = true;
											}
										}
									}
								}
								else if (text4 == "KillAll")
								{
									if (agent2 == null)
									{
										agent2 = this.FindAgentType(text5, agent9, "Enemy");
									}
									if (agent2 != null)
									{
										this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
										this.numQuests++;
										flag4 = true;
									}
								}
							}
							else if (text4 == "FindBombs")
							{
								if (objectReal == null)
								{
									objectReal = this.FindObjectType(text5, agent9, "Object");
								}
								if (objectReal != null)
								{
									this.SetupQuestType(text4, agent9, objectReal, objectReal2, objectReal3, flag6);
									this.numQuests++;
									flag4 = true;
								}
							}
						}
						else if (num30 <= 3558474965U)
						{
							if (num30 != 3145842578U)
							{
								if (num30 == 3558474965U)
								{
									if (text4 == "Escort")
									{
										if (agent2 == null)
										{
											agent2 = this.FindAgentType("Shopkeeper", agent9, text5);
										}
										if (agent2 != null)
										{
											this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
											this.numQuests++;
											flag4 = true;
										}
									}
								}
							}
							else if (text4 == "FreeSlave")
							{
								if (agent2 == null)
								{
									agent2 = this.FindAgentType(text5, agent9, "Slave");
								}
								if (agent2 != null)
								{
									this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
									this.numQuests++;
									flag4 = true;
								}
							}
						}
						else if (num30 != 3858897898U)
						{
							if (num30 != 3859108611U)
							{
								if (num30 == 3907636557U)
								{
									if (text4 == "PrisonBreak")
									{
										if (agent2 == null)
										{
											agent2 = this.FindAgentType(text5, agent9, "Prisoner");
										}
										if (agent2 != null)
										{
											this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
											this.numQuests++;
											flag4 = true;
										}
									}
								}
							}
							else if (text4 == "UseObject")
							{
								if (objectReal == null)
								{
									objectReal = this.FindObjectType(text5, agent9, "Object");
								}
								if (objectReal != null)
								{
									this.SetupQuestType(text4, agent9, objectReal, null, null, flag6);
									this.numQuests++;
									flag4 = true;
								}
							}
						}
						else if (text4 == "KillAndRetrieve")
						{
							if (agent2 == null)
							{
								agent2 = this.FindAgentType(text5, agent9, "Enemy");
							}
							if (agent2 != null)
							{
								this.SetupQuestType(text4, agent9, agent2, null, null, flag6);
								this.numQuests++;
								flag4 = true;
							}
						}
					}
					num3++;
				}
				else
				{
					Debug.Log("Couldn't find quest agent");
					this.settingUpQuests = false;
				}
			}
			this.questTriesMain++;
			if (this.numQuests >= this.totalQuests)
			{
				this.settingUpQuests = false;
				Debug.Log("Set up all quests");
			}
		}
		if (this.questTriesMain == this.questTriesTotal && this.settingUpQuests)
		{
			this.settingUpQuests = false;
			Debug.Log("Couldn't set up all quests");
		}
	}

	public bool SpecialCasesCheck(Chunk myChunk)
	{
		if (myChunk.description == "PoliceStation")
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].enforcer)
				{
					return false;
				}
			}
		}
		if (myChunk.description == "MilitaryOutpost")
		{
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				if (this.gc.playerAgentList[j].agentName == "Soldier")
				{
					return false;
				}
			}
		}
		return true;
	}

	private IEnumerator SetupQuestTypeLate(string randQuestType, Agent questAgent, PlayfieldObject targetObject, PlayfieldObject targetObject2, PlayfieldObject targetObject3, bool agentQuest, QuestLight myQuestLight, int questNum)
	{
		yield return null;
		this.SetupQuestType(randQuestType, questAgent, targetObject, targetObject2, targetObject3, agentQuest, myQuestLight.questTargetName1, myQuestLight.questTargetName2, myQuestLight.questTargetName3);
		this.ConvertToQuest(myQuestLight, this.mainQuestList[questNum]);
		yield break;
	}

	public void SetupQuestType(string randQuestType, Agent questAgent, PlayfieldObject targetObject, PlayfieldObject targetObject2, PlayfieldObject targetObject3, bool agentQuest)
	{
		this.SetupQuestType(randQuestType, questAgent, targetObject, targetObject2, targetObject3, agentQuest, "", "", "");
	}

	public void SetupQuestType(string randQuestType, Agent questAgent, PlayfieldObject targetObject, PlayfieldObject targetObject2, PlayfieldObject targetObject3, bool agentQuest, string questTargetName1, string questTargetName2, string questTargetName3)
	{
		Quest quest = new Quest();
		this.mainQuestList.Add(quest);
		this.unchangingQuestList.Add(quest);
		quest.player = this.gc.playerAgent;
		quest.questType = randQuestType;
		quest.questFlavor = randQuestType;
		quest.questText = "QT" + randQuestType;
		quest.questGiver = questAgent;
		if (questAgent != null)
		{
			quest.hasQuestGiver = true;
		}
		quest.chosenChunk = this.chosenChunk;
		if (this.chosenChunk != null)
		{
			quest.chosenChunkID = this.chosenChunk.chunkID;
			this.chosenChunk.finalQuest = quest;
		}
		quest.killedOnQuest = new bool[10];
		quest.angeredOnQuest = new bool[10];
		quest.playerTally = new int[10];
		quest.itemsDestroyed = new int[10];
		if (questAgent != null)
		{
			questAgent.questGiverQuest = quest;
			questAgent.hasQuestGiverQuest = true;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (questAgent.relationships.GetRel(agent) == "Annoyed")
				{
					questAgent.relationships.SetStrikes(agent, 0);
					questAgent.relationships.SetRel(agent, "Neutral");
				}
			}
		}
		if (quest.questGiver != null)
		{
			quest.questGiver.oma.modProtectsProperty = 0;
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent2 = this.gc.agentList[j];
				if (agent2.startingChunk == quest.questGiver.startingChunk && agent2.ownerID == quest.questGiver.ownerID)
				{
					agent2.oma.modProtectsProperty = 0;
				}
				if (quest.questGiver.relationships.GetRel(agent2) == "Annoyed" && (agent2.isPlayer != 0 || agent2.hasEmployer))
				{
					quest.questGiver.relationships.SetRel(agent2, "Neutral");
				}
				if (agent2.startingChunk == quest.questGiver.startingChunk)
				{
					agent2.hasSecretHate = false;
					agent2.choseSecretHate = true;
					agent2.cannotSecretHate = true;
					agent2.choseRandomAligned = true;
					for (int k = 0; k < this.gc.agentList.Count; k++)
					{
						Agent agent3 = this.gc.agentList[k];
						try
						{
							agent2.relationships.GetRelationship(agent3).secretHate = false;
							agent2.relationships.GetRelationship(agent3).mechHate = false;
						}
						catch
						{
						}
						try
						{
							if (agent2.ownerID == quest.questGiver.ownerID && agent2.relationships.GetRel(agent3) == "Annoyed" && (agent3.isPlayer != 0 || agent3.hasEmployer))
							{
								agent2.relationships.SetRel(agent3, "Neutral");
							}
						}
						catch
						{
						}
					}
				}
			}
		}
		InvItem invItem = new InvItem();
		if (randQuestType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(randQuestType);
			if (num <= 1230354862U)
			{
				if (num <= 740927535U)
				{
					if (num <= 321077238U)
					{
						if (num != 24605961U)
						{
							if (num == 321077238U)
							{
								if (randQuestType == "DestroyAndRetrieve")
								{
									quest.questEnder = questAgent;
									quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
									quest.questTarget1.GetComponent<ObjectReal>().questChest = true;
									if (questTargetName1 != "")
									{
										quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, questTargetName1).invItemName;
									}
									else
									{
										quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, null).invItemName;
									}
									this.GetQuestStartingItems(quest);
									quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
									quest.targetItemSprite = this.gr.itemDic[quest.questTargetName1];
									if (questTargetName2 != "")
									{
										quest.questTargetName2 = questTargetName2;
									}
									else
									{
										quest.questTargetName2 = quest.questTarget1.objectName;
									}
									invItem.invItemName = quest.questTargetName1;
									invItem.SetupDetails(false);
									quest.targetItem = invItem;
									quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
									quest.ownerIDs.Add(quest.questTarget1.GetComponent<ObjectReal>().owner);
								}
							}
						}
						else if (randQuestType == "PlantItem")
						{
							quest.questEnder = questAgent;
							quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
							this.GetQuestStartingItems(quest);
							quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
							if (questTargetName2 != "")
							{
								quest.questTargetName2 = questTargetName2;
							}
							else
							{
								quest.questTargetName2 = quest.questTarget1.objectName;
							}
							quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
							quest.ownerIDs.Add(quest.questTarget1.GetComponent<ObjectReal>().owner);
						}
					}
					else if (num != 637477804U)
					{
						if (num != 737074361U)
						{
							if (num == 740927535U)
							{
								if (randQuestType == "UseAll")
								{
									quest.questEnder = questAgent;
									quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
									this.GetQuestStartingItems(quest);
									quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
									if (questTargetName2 != "")
									{
										quest.questTargetName2 = questTargetName2;
									}
									else
									{
										quest.questTargetName2 = quest.questTarget1.objectName;
									}
									quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
									for (int l = 0; l < this.gc.objectRealList.Count; l++)
									{
										ObjectReal objectReal = this.gc.objectRealList[l];
										if (quest.questTarget1.startingChunk == objectReal.startingChunk && objectReal.objectName == quest.questTarget1.objectName)
										{
											quest.ownerIDs.Add(objectReal.owner);
										}
									}
									quest.questTarget1.GetComponent<ObjectReal>().importantToClient = true;
								}
							}
						}
						else if (randQuestType == "Kill")
						{
							quest.questEnder = questAgent;
							quest.questTarget1 = targetObject.GetComponent<Agent>();
							targetObject.GetComponent<Agent>().wontFlee = true;
							this.GetQuestStartingItems(quest);
							try
							{
								quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
							}
							catch
							{
							}
							if (targetObject.GetComponent<Agent>().prisoner != 0)
							{
								quest.ownerID = 255;
								quest.ownerIDs.Add(255);
								TileData tileData = this.gc.tileInfo.GetTileData(quest.questTarget1.tr.position);
								if (tileData != null && tileData.owner != 0)
								{
									quest.ownerIDs.Add(tileData.owner);
								}
							}
							else
							{
								quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
								quest.ownerIDs.Add(quest.questTarget1.GetComponent<Agent>().ownerID);
							}
							if (targetObject.GetComponent<Agent>().gang != 0)
							{
								for (int m = 0; m < this.gc.agentList.Count; m++)
								{
									if (this.gc.agentList[m].gang == targetObject.GetComponent<Agent>().gang)
									{
										this.gc.agentList[m].oma.mustBeGuilty = true;
									}
								}
							}
						}
					}
					else if (randQuestType == "Rescue")
					{
						quest.questEnder = questAgent;
						quest.questTarget1 = targetObject.GetComponent<Agent>();
						this.GetQuestStartingItems(quest);
						if (questAgent != null)
						{
							questAgent.relationships.SetRel((Agent)quest.questTarget1, "Aligned");
							quest.questTarget1.GetComponent<Agent>().relationships.SetRel(questAgent, "Aligned");
						}
						try
						{
							quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
						}
						catch
						{
						}
						quest.questTarget1.playfieldObjectAgent.hasSecretHate = false;
						quest.questTarget1.playfieldObjectAgent.choseSecretHate = true;
						quest.questTarget1.playfieldObjectAgent.cannotSecretHate = true;
						quest.questTarget1.playfieldObjectAgent.choseRandomAligned = true;
						for (int n = 0; n < this.gc.agentList.Count; n++)
						{
							Agent agent4 = this.gc.agentList[n];
							try
							{
								quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent4).secretHate = false;
								quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent4).mechHate = false;
							}
							catch
							{
							}
						}
						quest.ownerID = 255;
						quest.ownerIDs.Add(255);
						TileData tileData = this.gc.tileInfo.GetTileData(quest.questTarget1.tr.position);
						if (tileData != null && tileData.owner != 0)
						{
							quest.ownerIDs.Add(tileData.owner);
						}
						if (this.gc.percentChance(50))
						{
							quest.extraVar = 1;
						}
					}
				}
				else if (num <= 778721476U)
				{
					if (num != 748805737U)
					{
						if (num == 778721476U)
						{
							if (randQuestType == "DestroyAll")
							{
								quest.questEnder = questAgent;
								quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
								targetObject.GetComponent<ObjectReal>().attractAutoAim = true;
								this.GetQuestStartingItems(quest);
								quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
								if (questTargetName2 != "")
								{
									quest.questTargetName2 = questTargetName2;
								}
								else
								{
									quest.questTargetName2 = quest.questTarget1.objectName;
								}
								quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
								for (int num2 = 0; num2 < this.gc.objectRealList.Count; num2++)
								{
									ObjectReal objectReal2 = this.gc.objectRealList[num2];
									if (quest.questTarget1.startingChunk == objectReal2.startingChunk && objectReal2.objectName == quest.questTarget1.objectName)
									{
										quest.ownerIDs.Add(objectReal2.owner);
									}
								}
								quest.questTarget1.GetComponent<ObjectReal>().importantToClient = true;
							}
						}
					}
					else if (randQuestType == "Retrieve")
					{
						quest.questEnder = questAgent;
						quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
						quest.questTarget1.GetComponent<ObjectReal>().questChest = true;
						if (questTargetName1 != "")
						{
							quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, questTargetName1).invItemName;
						}
						else
						{
							quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, null).invItemName;
						}
						this.GetQuestStartingItems(quest);
						quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
						if (questTargetName2 != "")
						{
							quest.questTargetName2 = questTargetName2;
						}
						else
						{
							quest.questTargetName2 = quest.questTarget1.objectName;
						}
						invItem.invItemName = quest.questTargetName1;
						invItem.SetupDetails(false);
						quest.targetItem = invItem;
						quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
						quest.ownerIDs.Add(quest.questTarget1.GetComponent<ObjectReal>().owner);
					}
				}
				else if (num != 915147270U)
				{
					if (num != 1172247267U)
					{
						if (num == 1230354862U)
						{
							if (randQuestType == "Deliver")
							{
								quest.questEnder = targetObject.GetComponent<Agent>();
								this.GetQuestStartingItems(quest);
								if (questTargetName1 != "")
								{
									quest.questTargetName1 = questTargetName1;
								}
								else
								{
									quest.questTargetName1 = this.GetQuestStartingItems(quest).invItemName;
								}
								quest.targetItemSprite = this.gr.itemDic[quest.questTargetName1];
								invItem.invItemName = quest.questTargetName1;
								invItem.SetupDetails(false);
								quest.targetItem = invItem;
							}
						}
					}
					else if (randQuestType == "RoughUp")
					{
						quest.questEnder = questAgent;
						quest.questTarget1 = targetObject.GetComponent<Agent>();
						this.GetQuestStartingItems(quest);
						try
						{
							quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
						}
						catch
						{
						}
						if (targetObject.GetComponent<Agent>().prisoner != 0)
						{
							quest.ownerID = 255;
							quest.ownerIDs.Add(255);
							TileData tileData = this.gc.tileInfo.GetTileData(quest.questTarget1.tr.position);
							if (tileData != null && tileData.owner != 0)
							{
								quest.ownerIDs.Add(tileData.owner);
							}
						}
						else
						{
							quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
							quest.ownerIDs.Add(quest.questTarget1.GetComponent<Agent>().ownerID);
						}
					}
				}
				else if (randQuestType == "RetrieveDontKill")
				{
					quest.questEnder = questAgent;
					quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
					quest.questTarget1.GetComponent<ObjectReal>().questChest = true;
					quest.questTarget2 = targetObject2.GetComponent<Agent>();
					if (questTargetName1 != "")
					{
						quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, questTargetName1).invItemName;
					}
					else
					{
						quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, null).invItemName;
					}
					this.GetQuestStartingItems(quest);
					quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
					try
					{
						quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget2.objectName];
					}
					catch
					{
					}
					quest.targetItemSprite = this.gr.itemDic[quest.questTargetName1];
					invItem.invItemName = quest.questTargetName1;
					invItem.SetupDetails(false);
					quest.targetItem = invItem;
					quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
					quest.ownerIDs.Add(quest.questTarget1.GetComponent<ObjectReal>().owner);
				}
			}
			else if (num <= 2624426747U)
			{
				if (num <= 1593263083U)
				{
					if (num != 1299621093U)
					{
						if (num == 1593263083U)
						{
							if (randQuestType == "MayorQuest")
							{
								quest.questEnder = questAgent;
								quest.questTarget1 = targetObject.GetComponent<Agent>();
								quest.questTargetName1 = "MayorHat";
								quest.targetObjectSprite = this.gr.objectDic["Podium"];
								this.GetQuestStartingItems(quest);
								invItem.invItemName = "MayorHat";
								invItem.SetupDetails(false);
								invItem.invItemCount = 1;
								quest.targetItem = invItem;
								quest.discovered = true;
								quest.ownerID = 255;
								quest.ownerIDs.Add(255);
							}
						}
					}
					else if (randQuestType == "Destroy")
					{
						quest.questEnder = questAgent;
						quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
						targetObject.GetComponent<ObjectReal>().attractAutoAim = true;
						this.GetQuestStartingItems(quest);
						quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
						if (questTargetName2 != "")
						{
							quest.questTargetName2 = questTargetName2;
						}
						else
						{
							quest.questTargetName2 = quest.questTarget1.objectName;
						}
						quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
						quest.ownerIDs.Add(quest.questTarget1.GetComponent<ObjectReal>().owner);
						quest.questTarget1.GetComponent<ObjectReal>().importantToClient = true;
					}
				}
				else if (num != 1758578471U)
				{
					if (num != 1968442976U)
					{
						if (num == 2624426747U)
						{
							if (randQuestType == "GiveStatusEffect")
							{
								quest.questEnder = questAgent;
								quest.questTarget1 = targetObject.GetComponent<Agent>();
								if (questTargetName1 != "")
								{
									quest.questTargetName1 = questTargetName1;
								}
								else
								{
									quest.questTargetName1 = this.GetQuestStatusEffect(quest);
								}
								this.GetQuestStartingItems(quest);
								try
								{
									quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
								}
								catch
								{
								}
								if (targetObject.GetComponent<Agent>().prisoner != 0)
								{
									quest.ownerID = 255;
									quest.ownerIDs.Add(255);
									TileData tileData = this.gc.tileInfo.GetTileData(quest.questTarget1.tr.position);
									if (tileData != null && tileData.owner != 0)
									{
										quest.ownerIDs.Add(tileData.owner);
									}
								}
								else
								{
									quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
									quest.ownerIDs.Add(quest.questTarget1.GetComponent<Agent>().ownerID);
								}
							}
						}
					}
					else if (randQuestType == "KillAll")
					{
						quest.questEnder = questAgent;
						quest.questTarget1 = targetObject.GetComponent<Agent>();
						this.GetQuestStartingItems(quest);
						try
						{
							quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
						}
						catch
						{
						}
						quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
						quest.ownerIDs.Add(quest.questTarget1.GetComponent<Agent>().ownerID);
					}
				}
				else if (randQuestType == "FindBombs")
				{
					quest.questEnder = questAgent;
					quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
					quest.questTarget1.GetComponent<ObjectReal>().questChest = true;
					quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, "BigBomb").invItemName;
					quest.questTarget2 = targetObject2.GetComponent<ObjectReal>();
					quest.questTarget2.GetComponent<ObjectReal>().questChest = true;
					quest.questTargetName2 = this.GetQuestRetrieveItem(quest, targetObject2, "BigBomb").invItemName;
					quest.questTarget3 = targetObject3.GetComponent<ObjectReal>();
					quest.questTarget3.GetComponent<ObjectReal>().questChest = true;
					quest.questTargetName3 = this.GetQuestRetrieveItem(quest, targetObject3, "BigBomb").invItemName;
					this.GetQuestStartingItems(quest);
					invItem.invItemName = "BigBomb";
					invItem.SetupDetails(false);
					invItem.invItemCount = 3;
					quest.targetItem = invItem;
					quest.discovered = true;
					quest.questTarget1.startingChunkReal.finalQuest = quest;
					quest.questTarget2.startingChunkReal.finalQuest = quest;
					quest.questTarget3.startingChunkReal.finalQuest = quest;
					quest.ownerID = 255;
					quest.ownerIDs.Add(255);
				}
			}
			else if (num <= 3558474965U)
			{
				if (num != 3145842578U)
				{
					if (num == 3558474965U)
					{
						if (randQuestType == "Escort")
						{
							quest.questEnder = targetObject.GetComponent<Agent>();
							quest.questTarget1 = questAgent;
							this.GetQuestStartingItems(quest);
							if (questAgent != null)
							{
								questAgent.relationships.SetRel((Agent)quest.questTarget1, "Aligned");
								quest.questTarget1.GetComponent<Agent>().relationships.SetRel(questAgent, "Aligned");
							}
							try
							{
								quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
							}
							catch
							{
							}
							try
							{
								quest.targetAgent2Sprite = this.gr.bodyDic[quest.questEnder.objectName];
							}
							catch
							{
							}
							quest.questTarget1.playfieldObjectAgent.hasSecretHate = false;
							quest.questTarget1.playfieldObjectAgent.choseSecretHate = true;
							quest.questTarget1.playfieldObjectAgent.cannotSecretHate = true;
							quest.questTarget1.playfieldObjectAgent.choseRandomAligned = true;
							for (int num3 = 0; num3 < this.gc.agentList.Count; num3++)
							{
								Agent agent5 = this.gc.agentList[num3];
								try
								{
									quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent5).secretHate = false;
									quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent5).mechHate = false;
								}
								catch
								{
								}
							}
						}
					}
				}
				else if (randQuestType == "FreeSlave")
				{
					quest.questEnder = questAgent;
					quest.questTarget1 = targetObject.GetComponent<Agent>();
					this.GetQuestStartingItems(quest);
					if (questAgent != null)
					{
						questAgent.relationships.SetRel((Agent)quest.questTarget1, "Aligned");
						quest.questTarget1.GetComponent<Agent>().relationships.SetRel(questAgent, "Aligned");
					}
					try
					{
						quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
					}
					catch
					{
					}
					quest.questTarget1.playfieldObjectAgent.hasSecretHate = false;
					quest.questTarget1.playfieldObjectAgent.choseSecretHate = true;
					quest.questTarget1.playfieldObjectAgent.cannotSecretHate = true;
					quest.questTarget1.playfieldObjectAgent.choseRandomAligned = true;
					for (int num4 = 0; num4 < this.gc.agentList.Count; num4++)
					{
						Agent agent6 = this.gc.agentList[num4];
						try
						{
							quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent6).secretHate = false;
							quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent6).mechHate = false;
						}
						catch
						{
						}
					}
					quest.ownerID = 255;
					quest.ownerIDs.Add(255);
					if (quest.questTarget1.playfieldObjectAgent != null && quest.questTarget1.playfieldObjectAgent.slaveOwners.Count > 0)
					{
						Agent agent7 = quest.questTarget1.playfieldObjectAgent.slaveOwners[0];
						if (quest.questTarget1.playfieldObjectAgent.slaveOwners[0].ownerID != 0)
						{
							quest.ownerIDs.Add(quest.questTarget1.playfieldObjectAgent.slaveOwners[0].ownerID);
						}
					}
				}
			}
			else if (num != 3858897898U)
			{
				if (num != 3859108611U)
				{
					if (num == 3907636557U)
					{
						if (randQuestType == "PrisonBreak")
						{
							quest.questEnder = questAgent;
							quest.questTarget1 = targetObject.GetComponent<Agent>();
							this.GetQuestStartingItems(quest);
							try
							{
								quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
							}
							catch
							{
							}
							quest.ownerID = 255;
							quest.ownerIDs.Add(255);
							TileData tileData = this.gc.tileInfo.GetTileData(quest.questTarget1.tr.position);
							if (tileData != null && tileData.owner != 0)
							{
								quest.ownerIDs.Add(tileData.owner);
							}
						}
					}
				}
				else if (randQuestType == "UseObject")
				{
					quest.questEnder = questAgent;
					quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
					this.GetQuestStartingItems(quest);
					quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
					if (questTargetName2 != "")
					{
						quest.questTargetName2 = questTargetName2;
					}
					else
					{
						quest.questTargetName2 = quest.questTarget1.objectName;
					}
					quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
					quest.ownerIDs.Add(quest.questTarget1.GetComponent<ObjectReal>().owner);
					quest.questTarget1.GetComponent<ObjectReal>().importantToClient = true;
				}
			}
			else if (randQuestType == "KillAndRetrieve")
			{
				quest.questEnder = questAgent;
				quest.questTarget1 = targetObject.GetComponent<Agent>();
				targetObject.GetComponent<Agent>().wontFlee = true;
				if (questTargetName1 != "")
				{
					quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, questTargetName1).invItemName;
				}
				else
				{
					quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, null).invItemName;
				}
				this.GetQuestStartingItems(quest);
				try
				{
					quest.targetAgentSprite = this.gr.bodyDic[quest.questTarget1.objectName];
				}
				catch
				{
				}
				quest.targetItemSprite = this.gr.itemDic[quest.questTargetName1];
				invItem.invItemName = quest.questTargetName1;
				invItem.SetupDetails(false);
				quest.targetItem = invItem;
				if (targetObject.GetComponent<Agent>().prisoner != 0)
				{
					quest.ownerID = 255;
					quest.ownerIDs.Add(255);
					TileData tileData = this.gc.tileInfo.GetTileData(quest.questTarget1.tr.position);
					if (tileData != null && tileData.owner != 0)
					{
						quest.ownerIDs.Add(tileData.owner);
					}
				}
				else
				{
					quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
					quest.ownerIDs.Add(quest.questTarget1.GetComponent<Agent>().ownerID);
				}
			}
		}
		if (quest.questEnder != null)
		{
			quest.hasQuestEnder = true;
		}
		if (quest.questTarget1 != null && quest.questGiver != null)
		{
			quest.questTarget1.hasOptionalQuest = true;
		}
		if (quest.questTarget2 != null && quest.questGiver != null)
		{
			quest.questTarget2.hasOptionalQuest = true;
		}
		if (quest.questTarget3 != null && quest.questGiver != null)
		{
			quest.questTarget3.hasOptionalQuest = true;
		}
		if (questAgent != null)
		{
			quest.questEnder.questEnderQuest = quest;
			quest.questEnder.hasQuestEnderQuest = true;
			quest.chunkQuestGiver = quest.questGiver.startingChunk;
			quest.chunkQuestEnder = quest.questEnder.startingChunk;
		}
		if (quest.questTarget1 != null)
		{
			quest.chunkTarget = quest.questTarget1.startingChunk;
			quest.targetIDName = quest.questTarget1.objectName;
		}
		if (quest.questTarget2 != null)
		{
			quest.chunkTarget = quest.questTarget2.startingChunk;
			quest.targetIDName = quest.questTarget2.objectName;
		}
		if (this.gc.levelType != "Tutorial")
		{
			this.GetQuestRewards(quest);
		}
		this.SetupQuestMarkers(quest);
		Debug.Log("Set up quest");
		int num5;
		if (!agentQuest)
		{
			num5 = this.AddQuest(this.gc.playerAgent, quest);
		}
		else
		{
			num5 = 3;
		}
		if (num5 == -1)
		{
			Debug.LogError("Couldn't find quest slot");
		}
		quest.questSlot = this.questSheet.questSlot[num5];
		quest.questSlotNum = num5;
		if (quest.questGiver != null)
		{
			quest.questGiver.oma.questNum = num5;
		}
		if (quest.questEnder != null)
		{
			quest.questEnder.oma.questNum = num5;
		}
		if (quest.questTarget1 != null && (quest.questTarget1.playfieldObjectType == "Agent" || quest.questTarget1.playfieldObjectType == "ObjectReal"))
		{
			quest.questTarget1.questNum = num5;
		}
		if (quest.questTarget2 != null && (quest.questTarget2.playfieldObjectType == "Agent" || quest.questTarget2.playfieldObjectType == "ObjectReal"))
		{
			quest.questTarget2.questNum = num5;
		}
		if (quest.questTarget3 != null && (quest.questTarget3.playfieldObjectType == "Agent" || quest.questTarget3.playfieldObjectType == "ObjectReal"))
		{
			quest.questTarget3.questNum = num5;
		}
	}

	public void SetupQuestSheetSprites(Quest newQuest)
	{
		string questType = newQuest.questType;
		if (questType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(questType);
			if (num > 1230354862U)
			{
				if (num <= 2624426747U)
				{
					if (num <= 1593263083U)
					{
						if (num != 1299621093U)
						{
							if (num != 1593263083U)
							{
								return;
							}
							if (!(questType == "MayorQuest"))
							{
								return;
							}
						}
						else
						{
							if (!(questType == "Destroy"))
							{
								return;
							}
							newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
							return;
						}
					}
					else
					{
						if (num == 1758578471U)
						{
							questType == "FindBombs";
							return;
						}
						if (num != 1968442976U)
						{
							if (num != 2624426747U)
							{
								return;
							}
							if (!(questType == "GiveStatusEffect"))
							{
								return;
							}
							goto IL_0541;
						}
						else
						{
							if (!(questType == "KillAll"))
							{
								return;
							}
							goto IL_02AA;
						}
					}
				}
				else if (num <= 3558474965U)
				{
					if (num != 3145842578U)
					{
						if (num != 3558474965U)
						{
							return;
						}
						if (!(questType == "Escort"))
						{
							return;
						}
						goto IL_04C0;
					}
					else
					{
						if (!(questType == "FreeSlave"))
						{
							return;
						}
						goto IL_0493;
					}
				}
				else if (num != 3858897898U)
				{
					if (num != 3859108611U)
					{
						if (num != 3907636557U)
						{
							return;
						}
						if (!(questType == "PrisonBreak"))
						{
							return;
						}
						try
						{
							newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
							return;
						}
						catch
						{
							return;
						}
					}
					else
					{
						if (!(questType == "UseObject"))
						{
							return;
						}
						newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
						return;
					}
				}
				else
				{
					if (!(questType == "KillAndRetrieve"))
					{
						return;
					}
					try
					{
						newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
					}
					catch
					{
					}
					newQuest.targetItemSprite = this.gr.itemDic[newQuest.questTargetName1];
					return;
				}
				newQuest.targetObjectSprite = this.gr.itemDic["MayorHat"];
				return;
			}
			if (num <= 740927535U)
			{
				if (num <= 321077238U)
				{
					if (num != 24605961U)
					{
						if (num != 321077238U)
						{
							return;
						}
						if (!(questType == "DestroyAndRetrieve"))
						{
							return;
						}
						newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
						newQuest.targetItemSprite = this.gr.itemDic[newQuest.questTargetName1];
						return;
					}
					else
					{
						if (!(questType == "PlantItem"))
						{
							return;
						}
						goto IL_0568;
					}
				}
				else if (num != 637477804U)
				{
					if (num != 737074361U)
					{
						if (num != 740927535U)
						{
							return;
						}
						if (!(questType == "UseAll"))
						{
							return;
						}
						newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
						return;
					}
					else
					{
						if (!(questType == "Kill"))
						{
							return;
						}
						try
						{
							newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
							return;
						}
						catch
						{
							return;
						}
					}
				}
				else
				{
					if (!(questType == "Rescue"))
					{
						return;
					}
					try
					{
						newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
						return;
					}
					catch
					{
						return;
					}
					goto IL_0493;
				}
			}
			else if (num <= 778721476U)
			{
				if (num != 748805737U)
				{
					if (num != 778721476U)
					{
						return;
					}
					if (!(questType == "DestroyAll"))
					{
						return;
					}
					newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
					return;
				}
				else
				{
					if (!(questType == "Retrieve"))
					{
						return;
					}
					goto IL_02D7;
				}
			}
			else if (num != 915147270U)
			{
				if (num != 1172247267U)
				{
					if (num != 1230354862U)
					{
						return;
					}
					if (!(questType == "Deliver"))
					{
						return;
					}
					newQuest.targetItemSprite = this.gr.itemDic[newQuest.questTargetName1];
					return;
				}
				else
				{
					if (!(questType == "RoughUp"))
					{
						return;
					}
					goto IL_0514;
				}
			}
			else
			{
				if (!(questType == "RetrieveDontKill"))
				{
					return;
				}
				newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTarget1.objectName];
				try
				{
					newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget2.objectName];
				}
				catch
				{
				}
				newQuest.targetItemSprite = this.gr.itemDic[newQuest.questTargetName1];
				return;
			}
			IL_02AA:
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
				return;
			}
			catch
			{
				return;
			}
			IL_02D7:
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			return;
			IL_0493:
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
				return;
			}
			catch
			{
				return;
			}
			IL_04C0:
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			try
			{
				newQuest.targetAgent2Sprite = this.gr.bodyDic[newQuest.questEnder.objectName];
				return;
			}
			catch
			{
				return;
			}
			IL_0514:
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
				return;
			}
			catch
			{
				return;
			}
			IL_0541:
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
				return;
			}
			catch
			{
				return;
			}
			IL_0568:
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			return;
		}
	}

	public Agent FindAgentType(string questTargetName, Agent questAgent, string agentType)
	{
		for (int i = 0; i < 1; i++)
		{
			string text;
			try
			{
				text = this.rnd.RandomSelect(questTargetName, "Agents");
			}
			catch
			{
				text = questTargetName;
			}
			List<Agent> list = new List<Agent>();
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				if (this.gc.agentList[j].agentName == text)
				{
					list.Add(this.gc.agentList[j]);
				}
			}
			if (list.Count > 0)
			{
				int num = global::UnityEngine.Random.Range(0, list.Count);
				Agent agent = list[num];
				if (!this.CheckIfQuested(agent, questAgent, agentType))
				{
					return agent;
				}
			}
		}
		return null;
	}

	public ObjectReal FindObjectType(string questTargetName, Agent questAgent, string objectType)
	{
		for (int i = 0; i < 30; i++)
		{
			string text;
			try
			{
				text = this.rnd.RandomSelect(questTargetName, "Objects");
			}
			catch
			{
				text = questTargetName;
			}
			List<ObjectReal> list = new List<ObjectReal>();
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				ObjectReal objectReal = this.gc.objectRealList[j];
				if (objectReal.objectName == text)
				{
					list.Add(objectReal);
				}
			}
			if (list.Count > 0)
			{
				int num = global::UnityEngine.Random.Range(0, list.Count);
				ObjectReal objectReal2 = list[num];
				if (!this.CheckIfQuested(objectReal2, questAgent, objectType) && this.IsChunkDangerous(objectReal2))
				{
					return objectReal2;
				}
			}
		}
		Debug.Log("Couldn't FindObjectType " + questTargetName + ", " + objectType);
		return null;
	}

	public ObjectReal FindRetrieveLocation(string questTargetName, Agent questAgent, string objectType)
	{
		int num = 0;
		while (num < 30 && this.gc.chestDic.Count > 0)
		{
			int num2 = global::UnityEngine.Random.Range(0, this.gc.chestDic.Count);
			ObjectReal objectReal = this.gc.chestDic[num2];
			if (!this.CheckIfQuested(objectReal, questAgent, objectType) && this.IsChunkDangerous(objectReal))
			{
				return objectReal;
			}
			num++;
		}
		return null;
	}

	public ObjectReal FindRetrieveDontKillLocation(string questTargetName, Agent questAgent, string objectType, Agent questAgent2)
	{
		ObjectReal objectReal = new ObjectReal();
		int num = 0;
		while (num < 30 && this.gc.chestDic.Count > 0)
		{
			int num2 = global::UnityEngine.Random.Range(0, this.gc.chestDic.Count);
			objectReal = this.gc.chestDic[num2];
			if (objectReal.startingChunk == questAgent2.startingChunk)
			{
				if (questAgent2.oma.modProtectsProperty == 0)
				{
					return objectReal;
				}
				if (questAgent2.oma.modProtectsProperty > 0 && objectReal.owner > 0)
				{
					return objectReal;
				}
			}
			num++;
		}
		return null;
	}

	public bool isAlignedInChunk(PlayfieldObject myTarget)
	{
		Agent agent = null;
		ObjectReal objectReal = null;
		if (myTarget.playfieldObjectType == "Agent")
		{
			agent = (Agent)myTarget;
		}
		else
		{
			objectReal = (ObjectReal)myTarget;
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent2 = this.gc.agentList[i];
			if (agent != null)
			{
				if (agent.startingChunk == agent2.startingChunk && agent.ownerID == agent2.ownerID)
				{
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						if (agent2.relationships.GetRel(this.gc.playerAgentList[j]) == "Aligned" || ((this.gc.playerAgentList[j].statusEffects.hasStatusEffect("DontHitOwnKind") || agent.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[j].agentName == agent.agentName))
						{
							return true;
						}
					}
				}
			}
			else if (objectReal != null && objectReal.startingChunk == agent2.startingChunk && objectReal.owner == agent2.ownerID)
			{
				for (int k = 0; k < this.gc.playerAgentList.Count; k++)
				{
					if (agent2.relationships.GetRel(this.gc.playerAgentList[k]) == "Aligned")
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool IsChunkDangerous(PlayfieldObject myObject)
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			string rel = agent.relationships.GetRel(this.gc.playerAgent);
			if (agent.startingChunk == myObject.startingChunk)
			{
				TileData tileData = this.gc.tileInfo.GetTileData(myObject.transform.position);
				if (agent.oma.modProtectsProperty == 0 && rel == "Hateful")
				{
					return true;
				}
				if (agent.oma.modProtectsProperty == 1 && tileData.owner > 0 && rel != "Aligned" && rel != "Loyal" && rel != "Friendly" && rel != "Submissive")
				{
					return true;
				}
				if (agent.oma.modProtectsProperty == 2 && tileData.owner > 0 && rel != "Aligned" && rel != "Loyal" && rel != "Friendly" && rel != "Submissive")
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIfQuested(PlayfieldObject object1, PlayfieldObject object2, string questerType)
	{
		if (!object1.CompareTag("Agent") && !object1.CompareTag("Item") && object1.startingChunk == object2.startingChunk)
		{
			return true;
		}
		if (object1.CompareTag("Agent"))
		{
			Agent agent = null;
			Agent agent2 = null;
			try
			{
				agent = object1.GetComponent<Agent>();
			}
			catch
			{
			}
			try
			{
				agent2 = object2.GetComponent<Agent>();
			}
			catch
			{
			}
			if (agent != null && agent.isPlayer > 0)
			{
				return true;
			}
			if (agent2 != null && agent2.isPlayer > 0)
			{
				return true;
			}
			if (agent2 != null && agent.startingChunk == agent2.startingChunk)
			{
				return true;
			}
			if (agent2 == agent)
			{
				return true;
			}
			string rel = agent.relationships.GetRel(this.gc.playerAgent);
			Relationship relationship = agent.relationships.GetRelationship(this.gc.playerAgent);
			if (agent.oma.modProtectsProperty == 1 && rel != "Aligned" && rel != "Loyal" && rel != "Friendly" && rel != "Submissive" && rel != "Hateful" && (questerType == "QuestGiver" || questerType == "QuestEnder" || questerType == "OTHER FRIENDLIES"))
			{
				return true;
			}
			if (agent.oma.modProtectsProperty == 1 && rel == "Annoyed" && (questerType == "QuestGiver" || questerType == "QuestEnder" || questerType == "OTHER FRIENDLIES"))
			{
				return true;
			}
			if (rel == "Hateful" && (questerType == "QuestGiver" || questerType == "QuestEnder" || questerType == "OTHER FRIENDLIES"))
			{
				return true;
			}
			if ((relationship.secretHate || relationship.mechHate) && (questerType == "QuestGiver" || questerType == "QuestEnder" || questerType == "OTHER FRIENDLIES"))
			{
				return true;
			}
			if (questerType == "Prisoner" && agent.prisoner == 0)
			{
				return true;
			}
			if (questerType == "Slave" && agent.slaveOwners.Count == 0)
			{
				return true;
			}
			if ((questerType == "QuestGiver" || questerType == "QuestEnder") && agent.prisoner != 0)
			{
				return true;
			}
			if (agent.oma.hidden)
			{
				return true;
			}
		}
		foreach (Quest quest in this.mainQuestList)
		{
			if (quest.chunkQuestGiver == object1.startingChunk)
			{
				return true;
			}
			if (quest.chunkQuestEnder == object1.startingChunk)
			{
				return true;
			}
			if (quest.chunkTarget == object1.startingChunk)
			{
				return true;
			}
			if (quest.questTarget1 == object1)
			{
				return true;
			}
			if (quest.questTarget2 == object1)
			{
				return true;
			}
			if (quest.questType == "PrisonBreak" && quest.chunkTarget == object1.startingChunk && quest.targetIDName == object1.objectName)
			{
				return true;
			}
		}
		return false;
	}

	public InvItem GetQuestStartingItems(Quest newQuest)
	{
		InvItem invItem = null;
		if (newQuest.questType == "GiveStatusEffect")
		{
			invItem = new InvItem();
			invItem.invItemName = "RagePoison";
			invItem.invItemCount = 1;
			invItem.SetupDetails(false);
			newQuest.startingItem1 = invItem;
		}
		else if (newQuest.questType == "PlantItem")
		{
			invItem = new InvItem();
			bool flag;
			do
			{
				flag = false;
				invItem.invItemName = this.rnd.RandomSelect("QuestRetrieveItem", "Items");
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].inventory.HasItem(invItem.invItemName))
					{
						flag = true;
					}
				}
			}
			while (this.questRetrieveItemsGiven.Contains(invItem.invItemName) || flag);
			invItem.invItemCount = 1;
			invItem.SetupDetails(false);
			newQuest.startingItem1 = invItem;
		}
		return invItem;
	}

	public InvItem GetQuestRetrieveItem(Quest newQuest, PlayfieldObject targetObject, string specificItem)
	{
		InvItem invItem = new InvItem();
		if (specificItem == null)
		{
			bool flag;
			do
			{
				flag = false;
				invItem.invItemName = this.rnd.RandomSelect("QuestRetrieveItem", "Items");
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].inventory.HasItem(invItem.invItemName))
					{
						flag = true;
					}
				}
			}
			while (this.questRetrieveItemsGiven.Contains(invItem.invItemName) || flag);
		}
		else
		{
			invItem.invItemName = specificItem;
		}
		invItem.invItemCount = 1;
		invItem.SetupDetails(false);
		this.questRetrieveItemsGiven.Add(invItem.invItemName);
		if (targetObject.CompareTag("ObjectReal"))
		{
			if (!targetObject.objectInvDatabase.InvItemList.Contains(null))
			{
				targetObject.objectInvDatabase.InvItemList[0] = new InvItem();
			}
			targetObject.objectInvDatabase.AddItem(invItem);
			targetObject.objectInvDatabase.InvItemList[0].stealable = true;
		}
		else if (targetObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)targetObject;
			agent.inventory.AddItem(invItem);
			agent.oma.hasQuestItem = true;
		}
		return invItem;
	}

	public void GetQuestRewards(Quest newQuest)
	{
		InvItem levelExitChallengeItem = this.GetLevelExitChallengeItem();
		if (levelExitChallengeItem != null)
		{
			newQuest.reward1 = levelExitChallengeItem;
			newQuest.reward1Sprite = this.gr.itemDic[newQuest.reward1.invItemName];
			newQuest.reward1.invItemName != "Money";
			return;
		}
		InvItem invItem = new InvItem();
		invItem.invItemName = "BananaPeel";
		invItem.SetupDetails(false);
		newQuest.reward1 = invItem;
		newQuest.reward1Sprite = this.gr.itemDic[newQuest.reward1.invItemName];
		InvItem invItem2 = new InvItem();
		invItem2.invItemName = "Money";
		invItem2.invItemCount = 4;
		invItem2.SetupDetails(false);
		newQuest.reward2 = invItem2;
		newQuest.reward2Sprite = this.gr.itemDic[newQuest.reward2.invItemName];
	}

	public string GetQuestStatusEffect(Quest newQuest)
	{
		return "Enraged";
	}

	public InvItem GetLevelExitChallengeItem()
	{
		string text;
		if (this.questTriesTotal == 2)
		{
			if (!this.questItemsGiven.Contains("Money") && this.questTriesMain == 1)
			{
				text = this.gc.Choose<string>("Item", "Money", Array.Empty<string>());
			}
			else if (!this.questItemsGiven.Contains("TwitchMystery") && (this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchRewards)) && !this.gc.multiplayerMode)
			{
				text = "TwitchMystery";
			}
			else
			{
				text = "Item";
			}
		}
		else if (!this.questItemsGiven.Contains("Money"))
		{
			text = "Money";
		}
		else if (!this.questItemsGiven.Contains("TwitchMystery") && (this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchRewards)) && !this.gc.multiplayerMode)
		{
			text = "TwitchMystery";
		}
		else if (this.questTriesMain == 3 && !this.gc.freeVersion && !this.gc.demoMode && this.gc.unlocks.CanDoUnlocks() && this.gc.sessionDataBig.nuggets < 99)
		{
			text = "Nugget";
		}
		else
		{
			text = "Item";
		}
		if (this.gc.challenges.Contains("MoneyRewards"))
		{
			text = "Money";
		}
		string text2;
		if (text == "Item")
		{
			text2 = this.GetRewardItem(false);
		}
		else if (text == "TwitchMystery")
		{
			text2 = "TwitchMystery";
		}
		else if (text == "Nugget")
		{
			text2 = "Nugget";
		}
		else
		{
			text2 = "Money";
		}
		if (this.questItemsGiven.Contains(text2) && !this.gc.challenges.Contains("MoneyRewards"))
		{
			text2 = "";
		}
		if (text2 == null || !(text2 != ""))
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = "BananaPeel";
			invItem.SetupDetails(false);
			invItem.invItemCount = invItem.rewardCount;
			return invItem;
		}
		if (text2 == "TwitchMystery")
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = text2;
			invItem2.SetupDetails(false);
			invItem2.invItemCount = invItem2.rewardCount;
			this.questItemsGiven.Add(text2);
			return invItem2;
		}
		if (text2 != "Money" && text2 != "Nugget")
		{
			InvItem invItem3 = new InvItem();
			invItem3.invItemName = text2;
			invItem3.SetupDetails(false);
			invItem3.invItemCount = invItem3.rewardCount;
			this.questItemsGiven.Add(text2);
			return invItem3;
		}
		if (text2 == "Nugget")
		{
			InvItem invItem4 = new InvItem();
			invItem4.invItemName = text2;
			invItem4.SetupDetails(false);
			invItem4.invItemCount = 5;
			this.questItemsGiven.Add(text2);
			return invItem4;
		}
		InvItem invItem5 = new InvItem();
		invItem5.invItemName = text2;
		invItem5.SetupDetails(false);
		invItem5.invItemCount = global::UnityEngine.Random.Range(30, 70);
		invItem5.invItemCount = this.gc.playerAgent.inventory.MoneyAdjustForPlayers(invItem5.invItemCount);
		this.questItemsGiven.Add(text2);
		return invItem5;
	}

	public bool ItemRemovedFromGame(string myItem)
	{
		bool multiplayerMode = this.gc.multiplayerMode;
		return false;
	}

	public string GetRewardItem(bool secondTry)
	{
		string text = "";
		int num = 0;
		while (num < 300 && (text == "" || this.questItemsGiven.Contains(text) || (!this.gc.unlocks.IsUnlockedAndActive(text, "Item") && !this.gc.customCampaign && !this.gc.wasLevelEditing && !this.gc.sessionDataBig.dailyRun && !this.gc.challenges.Contains("SpeedRun2")) || this.ItemRemovedFromGame(text)))
		{
			string text2 = "";
			if (text2 == "" || text2 == null)
			{
				text2 = "DefaultChallenge";
			}
			text = "";
			if (this.gc.sessionDataBig.newRewardQueue.Count > 0)
			{
				text = this.gc.sessionDataBig.newRewardQueue[0];
				this.gc.sessionDataBig.newRewardQueue.RemoveAt(0);
			}
			else
			{
				try
				{
					text = this.rnd.RandomSelect(text2, "Items");
				}
				catch
				{
					text = "";
				}
			}
			text = this.gc.playerAgent.inventory.SwapWeaponTypes(text);
			if (text != null && text != "")
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].inventory.HasItem(text))
					{
						text = "";
					}
				}
				InvItem invItem = new InvItem();
				invItem.invItemName = text;
				invItem.SetupDetails(false);
				bool flag = true;
				bool flag2 = true;
				bool flag3 = true;
				bool flag4 = true;
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					if (!this.gc.playerAgentList[j].statusEffects.hasTrait("CantUseWeapons"))
					{
						flag = false;
					}
					if (!this.gc.playerAgentList[j].statusEffects.hasTrait("CantUseWeapons2"))
					{
						flag2 = false;
					}
					if (!this.gc.playerAgentList[j].statusEffects.hasTrait("CantAttack") || this.gc.playerAgentList[j].statusEffects.hasSpecialAbility("MindControl"))
					{
						flag3 = false;
					}
					if (!this.gc.playerAgentList[j].statusEffects.hasTrait("AttacksOneDamage") || this.gc.playerAgentList[j].statusEffects.hasSpecialAbility("MindControl"))
					{
						flag3 = false;
					}
					if (!this.gc.playerAgentList[j].statusEffects.hasTrait("CantUseGuns"))
					{
						flag4 = false;
					}
				}
				if (invItem.itemType == "WeaponProjectile" && (flag4 || flag3))
				{
					text = "";
				}
				else if ((invItem.itemType == "WeaponProjectile" || invItem.itemType == "WeaponMelee" || invItem.itemType == "WeaponThrown") && !invItem.Categories.Contains("NonViolent") && (flag || flag3))
				{
					text = "";
				}
				else if (invItem.itemType == "WeaponThrown" && (flag2 || flag3))
				{
					text = "";
				}
				else if ((flag3 || flag) && invItem.Categories.Contains("Bomb"))
				{
					text = "";
				}
				else if ((this.gc.challenges.Contains("NoMelee") || flag3) && invItem.Categories.Contains("MeleeAccessory"))
				{
					text = "";
				}
				else if ((this.gc.challenges.Contains("NoGuns") || flag3) && invItem.Categories.Contains("GunAccessory"))
				{
					text = "";
				}
				else if ((this.gc.challenges.Contains("InfiniteAmmo") || this.gc.challenges.Contains("InfiniteAmmoNormalWeapons")) && (invItem.invItemName == "AmmoStealer" || invItem.invItemName == "AmmoProcessor" || invItem.invItemName == "KillProfiterAmmo" || invItem.invItemName == "AmmoCapacityMod"))
				{
					text = "";
				}
			}
			num++;
		}
		if ((text == null || text == "") && !secondTry)
		{
			this.questItemsGiven.Clear();
			return this.GetRewardItem(true);
		}
		return text;
	}

	public void SetupQuestMarkers(Quest newQuest)
	{
		if (!this.gc.serverPlayer && (newQuest.questStatus == "Done" || newQuest.setupQuestMarkers))
		{
			return;
		}
		newQuest.setupQuestMarkers = true;
		if (newQuest.questGiver == newQuest.questEnder && newQuest.questGiver != null)
		{
			this.CreateQuestMarker(newQuest.questGiver, newQuest, "QuestGiverAndEnder");
		}
		else if (newQuest.questGiver != null)
		{
			this.CreateQuestMarker(newQuest.questGiver, newQuest, "QuestGiver");
			this.CreateQuestMarker(newQuest.questEnder, newQuest, "QuestEnder");
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (!this.gc.serverPlayer)
		{
			if (newQuest.questTarget1 != null && newQuest.questTarget1.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)newQuest.questTarget1;
				if (agent != null && agent.dead && !agent.resurrect && !agent.teleporting)
				{
					flag = true;
				}
			}
			if (newQuest.questTarget2 != null && newQuest.questTarget2.playfieldObjectType == "Agent")
			{
				Agent agent2 = (Agent)newQuest.questTarget2;
				if (agent2 != null && agent2.dead && !agent2.resurrect && !agent2.teleporting)
				{
					flag2 = true;
				}
			}
			if (newQuest.questTarget3 != null && newQuest.questTarget3.playfieldObjectType == "Agent")
			{
				Agent agent3 = (Agent)newQuest.questTarget3;
				if (agent3 != null && agent3.dead && !agent3.resurrect && !agent3.teleporting)
				{
					flag3 = true;
				}
			}
			if (newQuest.questTarget1 != null && newQuest.questTarget1.playfieldObjectType == "ObjectReal")
			{
				ObjectReal objectReal = (ObjectReal)newQuest.questTarget1;
				if (objectReal != null && (objectReal.destroyed || objectReal.usedObject))
				{
					flag = true;
				}
			}
			if (newQuest.questTarget2 != null && newQuest.questTarget2.playfieldObjectType == "ObjectReal")
			{
				ObjectReal objectReal2 = (ObjectReal)newQuest.questTarget2;
				if (objectReal2 != null && (objectReal2.destroyed || objectReal2.usedObject))
				{
					flag2 = true;
				}
			}
			if (newQuest.questTarget3 != null && newQuest.questTarget3.playfieldObjectType == "ObjectReal")
			{
				ObjectReal objectReal3 = (ObjectReal)newQuest.questTarget3;
				if (objectReal3 != null && (objectReal3.destroyed || objectReal3.usedObject))
				{
					flag3 = true;
				}
			}
		}
		if (newQuest.questTarget1 != null && !flag)
		{
			this.CreateQuestMarker(newQuest.questTarget1, newQuest, "QuestTarget");
		}
		if (newQuest.questTarget2 != null && !flag2)
		{
			this.CreateQuestMarker(newQuest.questTarget2, newQuest, "QuestTarget");
		}
		if (newQuest.questTarget3 != null && !flag3)
		{
			this.CreateQuestMarker(newQuest.questTarget3, newQuest, "QuestTarget");
		}
		base.StartCoroutine(this.SetupQuestMarkers2(newQuest, flag));
	}

	private IEnumerator SetupQuestMarkers2(Quest newQuest, bool cantCreateOnClient1)
	{
		int secondsPassed = 0;
		List<PlayfieldObject> dealtWithObjects = new List<PlayfieldObject>();
		do
		{
			if (!this.gc.serverPlayer)
			{
				if ((newQuest.questType == "Retrieve" || newQuest.questType == "KillAndRetrieve" || newQuest.questType == "FindBombs" || newQuest.questType == "DestroyAndRetrieve" || newQuest.questType == "MayorQuest") && cantCreateOnClient1)
				{
					foreach (KeyValuePair<int, Item> keyValuePair in this.gc.itemDic)
					{
						Item value = keyValuePair.Value;
						if (value.invItem.invItemName == newQuest.questTargetName1 && !this.gc.cinematic)
						{
							if (!dealtWithObjects.Contains(value))
							{
								this.CreateQuestMarker(value, newQuest, "QuestTarget");
								dealtWithObjects.Add(value);
								break;
							}
							break;
						}
					}
				}
				if (newQuest.questType == "MayorQuest" && newQuest.triggerPoint == 2)
				{
					ObjectReal objectReal = null;
					for (int i = 0; i < this.gc.objectRealList.Count; i++)
					{
						if (this.gc.objectRealList[i].objectName == "Podium")
						{
							objectReal = this.gc.objectRealList[i];
							break;
						}
					}
					if (objectReal != null && !dealtWithObjects.Contains(objectReal))
					{
						this.CreateQuestMarker(objectReal, newQuest, "QuestTarget");
						dealtWithObjects.Add(objectReal);
					}
				}
			}
			if (newQuest.questType == "KillAll")
			{
				Agent agent = (Agent)newQuest.questTarget1;
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					Agent agent2 = this.gc.agentList[j];
					if (newQuest.chunkTarget == agent2.startingChunk && agent2.ownerID == agent.ownerID && agent2.agentName != "Bouncer" && agent2.agentName != "Guard" && agent2.agentName != "Guard2" && !agent2.ghost && !dealtWithObjects.Contains(agent2))
					{
						if ((this.gc.serverPlayer || !agent2.dead) && agent2.questObjectMarker == null)
						{
							this.CreateQuestMarker(agent2, newQuest, "QuestTarget");
						}
						agent2.wontFlee = true;
						dealtWithObjects.Add(agent2);
					}
				}
			}
			if (newQuest.questType == "FreeSlave")
			{
				for (int k = 0; k < this.gc.agentList.Count; k++)
				{
					Agent agent3 = this.gc.agentList[k];
					if (newQuest.chunkTarget == agent3.startingChunk && agent3.agentName == "Slavemaster" && !dealtWithObjects.Contains(agent3))
					{
						agent3.wontFlee = true;
						dealtWithObjects.Add(agent3);
					}
				}
			}
			if (newQuest.questType == "UseAll")
			{
				ObjectReal objectReal2 = (ObjectReal)newQuest.questTarget1;
				for (int l = 0; l < this.gc.objectRealList.Count; l++)
				{
					ObjectReal objectReal3 = this.gc.objectRealList[l];
					if (newQuest.chunkTarget == objectReal3.startingChunk && objectReal3.objectName == objectReal2.objectName && !dealtWithObjects.Contains(objectReal3))
					{
						if (objectReal3.questObjectMarker == null)
						{
							this.CreateQuestMarker(objectReal3, newQuest, "QuestTarget");
						}
						objectReal3.importantToClient = true;
						newQuest.totalTargets++;
						dealtWithObjects.Add(objectReal3);
					}
				}
			}
			if (newQuest.questType == "DestroyAll")
			{
				ObjectReal objectReal4 = (ObjectReal)newQuest.questTarget1;
				for (int m = 0; m < this.gc.objectRealList.Count; m++)
				{
					ObjectReal objectReal5 = this.gc.objectRealList[m];
					if (newQuest.chunkTarget == objectReal5.startingChunk && objectReal5.objectName == objectReal4.objectName && !dealtWithObjects.Contains(objectReal5))
					{
						if ((this.gc.serverPlayer || !objectReal5.destroyed) && objectReal5.questObjectMarker == null)
						{
							this.CreateQuestMarker(objectReal5, newQuest, "QuestTarget");
						}
						objectReal5.importantToClient = true;
						newQuest.totalTargets++;
						dealtWithObjects.Add(objectReal5);
					}
				}
			}
			if (newQuest.questType == "PrisonBreak")
			{
				for (int n = 0; n < this.gc.agentList.Count; n++)
				{
					Agent agent4 = this.gc.agentList[n];
					if (newQuest.chunkTarget == agent4.startingChunk && agent4.prisoner > 0 && agent4.ownerID == 0 && !dealtWithObjects.Contains(agent4))
					{
						if (agent4.questObjectMarker == null)
						{
							this.CreateQuestMarker(agent4, newQuest, "QuestTarget");
						}
						dealtWithObjects.Add(agent4);
					}
				}
			}
			yield return new WaitForSeconds(1f);
			int num = secondsPassed;
			secondsPassed = num + 1;
		}
		while (secondsPassed < 10 && !this.gc.serverPlayer);
		yield break;
	}

	public void CreateQuestMarker(PlayfieldObject myObject, Quest newQuest, string markerType)
	{
		this.CreateQuestMarker(myObject, newQuest, markerType, null);
	}

	public void CreateQuestMarker(PlayfieldObject myObject, Quest newQuest, string markerType, string homeBaseMarkerType)
	{
		Vector3 vector = new Vector3(0f, 0f, 0f);
		GameObject gameObject;
		if (this.gc.streamingWorld)
		{
			if (this.gc.streamingWorldController.questMarkerIterator >= this.gc.streamingWorldController.questMarkerCount)
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerPrefab, vector, Quaternion.Euler(0f, 0f, 0f), myObject.transform);
				this.gc.streamingWorldController.questMarkerList.Add(gameObject);
				this.gc.streamingWorldController.questMarkerCount++;
			}
			this.gc.streamingWorldController.questMarkerList[this.gc.streamingWorldController.questMarkerIterator].SetActive(true);
			gameObject = this.gc.streamingWorldController.questMarkerList[this.gc.streamingWorldController.questMarkerIterator];
			gameObject.GetComponent<QuestMarker>().isDestroyStreaming = false;
			if (gameObject.transform.position != vector || vector == Vector3.zero)
			{
				gameObject.transform.position = vector;
				gameObject.transform.SetParent(myObject.transform);
			}
			this.gc.streamingWorldController.questMarkerIterator++;
		}
		else
		{
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerPrefab, vector, Quaternion.Euler(0f, 0f, 0f), myObject.transform);
		}
		if (newQuest != null)
		{
			gameObject.name = markerType + " (" + newQuest.questType + ")";
		}
		else if (myObject.isBigQuestObject && !myObject.noBigQuestMarker)
		{
			gameObject.name = "BigQuestTarget (" + myObject.objectName + ")";
		}
		else
		{
			gameObject.name = markerType + " (" + myObject.objectName + ")";
		}
		QuestMarker component = gameObject.GetComponent<QuestMarker>();
		component.quest = newQuest;
		Vector3 vector2 = new Vector3(0f, 0f, 0f);
		GameObject gameObject2;
		GameObject gameObject3;
		if (this.gc.streamingWorld)
		{
			if (this.gc.streamingWorldController.questMarkerSmallIterator >= this.gc.streamingWorldController.questMarkerSmallCount)
			{
				gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerSmallPrefab, vector2, Quaternion.Euler(0f, 0f, 0f), this.gc.minimap.transform);
				this.gc.streamingWorldController.questMarkerSmallList.Add(gameObject2);
				this.gc.streamingWorldController.questMarkerSmallCount++;
			}
			this.gc.streamingWorldController.questMarkerSmallList[this.gc.streamingWorldController.questMarkerSmallIterator].SetActive(true);
			gameObject2 = this.gc.streamingWorldController.questMarkerSmallList[this.gc.streamingWorldController.questMarkerSmallIterator];
			if (gameObject2.transform.position != vector2 || vector2 == Vector3.zero)
			{
				gameObject2.transform.position = vector2;
				gameObject2.transform.SetParent(this.gc.minimap.transform);
			}
			this.gc.streamingWorldController.questMarkerSmallIterator++;
			if (this.gc.streamingWorldController.questMarkerSmallIterator >= this.gc.streamingWorldController.questMarkerSmallCount)
			{
				gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerSmallPrefab, vector2, Quaternion.Euler(0f, 0f, 0f), this.gc.minimapBig.transform);
				this.gc.streamingWorldController.questMarkerSmallList.Add(gameObject3);
				this.gc.streamingWorldController.questMarkerSmallCount++;
			}
			this.gc.streamingWorldController.questMarkerSmallList[this.gc.streamingWorldController.questMarkerSmallIterator].SetActive(true);
			gameObject3 = this.gc.streamingWorldController.questMarkerSmallList[this.gc.streamingWorldController.questMarkerSmallIterator];
			if (gameObject3.transform.position != vector2 || vector2 == Vector3.zero)
			{
				gameObject3.transform.position = vector2;
				gameObject3.transform.SetParent(this.gc.minimapBig.transform);
			}
			this.gc.streamingWorldController.questMarkerSmallIterator++;
		}
		else
		{
			gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerSmallPrefab, vector2, Quaternion.Euler(0f, 0f, 0f), this.gc.minimap.transform);
			gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerSmallPrefab, vector2, Quaternion.Euler(0f, 0f, 0f), this.gc.minimapBig.transform);
		}
		gameObject2.GetComponent<CircleCollider2D>().enabled = false;
		if (newQuest != null)
		{
			gameObject2.name = markerType + " (" + newQuest.questType + ")";
			gameObject3.name = markerType + " (" + newQuest.questType + ")";
		}
		else if (myObject.isBigQuestObject && !myObject.noBigQuestMarker)
		{
			gameObject2.name = "BigQuestTarget (" + myObject.objectName + ")";
			gameObject3.name = "BigQuestTarget (" + myObject.objectName + ")";
		}
		else
		{
			gameObject2.name = markerType + " (" + myObject.objectName + ")";
			gameObject3.name = markerType + " (" + myObject.objectName + ")";
		}
		gameObject2.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject3.transform.localScale = new Vector3(1f, 1f, 1f);
		QuestMarkerSmall component2 = gameObject2.GetComponent<QuestMarkerSmall>();
		QuestMarkerSmall component3 = gameObject3.GetComponent<QuestMarkerSmall>();
		component2.NetworkminimapBig = false;
		component3.NetworkminimapBig = true;
		component2.quest = newQuest;
		component3.quest = newQuest;
		float num = 1.5f;
		if (markerType == "NonQuestObject" || markerType == "NonQuestAgent")
		{
			num = 1f;
		}
		component3.transform.localScale = new Vector3(num, num, 1f);
		QuestMarkerText questMarkerText = null;
		if (newQuest != null)
		{
			Debug.Log(string.Concat(new string[]
			{
				"CREATE: ",
				newQuest.questType,
				" - ",
				markerType,
				" - ",
				(myObject != null) ? myObject.ToString() : null
			}));
		}
		if (markerType == "QuestTarget")
		{
			GameObject gameObject4;
			if (this.gc.streamingWorld)
			{
				if (this.gc.streamingWorldController.questMarkerTextIterator >= this.gc.streamingWorldController.questMarkerTextCount)
				{
					gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerTextPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
					this.gc.streamingWorldController.questMarkerTextList.Add(gameObject4);
					this.gc.streamingWorldController.questMarkerTextCount++;
				}
				this.gc.streamingWorldController.questMarkerTextList[this.gc.streamingWorldController.questMarkerTextIterator].SetActive(true);
				gameObject4 = this.gc.streamingWorldController.questMarkerTextList[this.gc.streamingWorldController.questMarkerTextIterator];
				if (gameObject4.transform.position != vector || vector == Vector3.zero)
				{
					gameObject4.transform.position = vector;
					gameObject4.transform.SetParent(this.gc.worldSpaceGUI.questMarkerTextNest.transform);
				}
				this.gc.streamingWorldController.questMarkerTextIterator++;
			}
			else
			{
				gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerTextPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
			}
			gameObject4.name = markerType + " (" + newQuest.questType + ")";
			questMarkerText = gameObject4.GetComponent<QuestMarkerText>();
			questMarkerText.playfieldObject = myObject;
			questMarkerText.quest = newQuest;
			questMarkerText.questMarker = component;
			component.questMarkerText = questMarkerText;
			questMarkerText.canvasGroup.alpha = 0f;
			if ((newQuest.questType == "Kill" || newQuest.questType == "KillAll" || newQuest.questType == "KillAndRetrieve" || newQuest.questType == "MayorQuest") && myObject.playfieldObjectType == "Agent" && myObject.GetComponent<Agent>().questGiverQuest == null && myObject.GetComponent<Agent>().questEnderQuest == null)
			{
				Agent component4 = myObject.GetComponent<Agent>();
				component4.killForQuest = newQuest;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].zombified)
					{
						this.gc.playerAgentList[i].relationships.SetupZombieReaction("Hateful", component4);
					}
				}
				component4.isQuestObject = true;
			}
			if ((newQuest.questType == "Rescue" || newQuest.questType == "FreeSlave") && myObject.playfieldObjectType == "Agent" && myObject.GetComponent<Agent>().questGiverQuest == null && myObject.GetComponent<Agent>().questEnderQuest == null)
			{
				myObject.GetComponent<Agent>().rescueForQuest = newQuest;
				myObject.GetComponent<Agent>().oma.rescuingForQuest = true;
				myObject.isQuestObject = true;
			}
			if (newQuest.questType == "PrisonBreak")
			{
				myObject.isQuestObject = true;
			}
			if (newQuest.questType == "Destroy" || newQuest.questType == "DestroyAll")
			{
				myObject.GetComponent<ObjectReal>().destroyForQuest = newQuest;
				myObject.isQuestObject = true;
			}
			if (newQuest.questType == "DestroyAndRetrieve" && myObject.playfieldObjectType == "ObjectReal")
			{
				myObject.GetComponent<ObjectReal>().useForQuest = newQuest;
				myObject.isQuestObject = true;
			}
			if (newQuest.questType == "Retrieve" && myObject.playfieldObjectType == "ObjectReal")
			{
				myObject.GetComponent<ObjectReal>().useForQuest = newQuest;
				myObject.isQuestObject = true;
			}
			if (newQuest.questType == "UseObject" || newQuest.questType == "UseAll")
			{
				myObject.GetComponent<ObjectReal>().useForQuest = newQuest;
				myObject.isQuestObject = true;
			}
			if (newQuest.questType == "PlantItem")
			{
				myObject.GetComponent<ObjectReal>().useForQuest = newQuest;
				myObject.isQuestObject = true;
			}
			if (newQuest.questType == "FindBombs" && !this.gc.loadComplete)
			{
				myObject.GetComponent<ObjectReal>().useForQuest = newQuest;
				myObject.isQuestObject = true;
			}
			newQuest.lineQuestMarkers.Add(component);
			if (myObject.objectName == "Podium")
			{
				newQuest.chosenChunkID = myObject.startingChunk;
				for (int j = 0; j < this.gc.loadLevel.levelChunks.Count; j++)
				{
					if (this.gc.loadLevel.levelChunks[j].chunkID == newQuest.chosenChunkID)
					{
						newQuest.chosenChunk = this.gc.loadLevel.levelChunks[j];
					}
				}
			}
		}
		component.questMarkerSmall = component2;
		component.questMarkerSmall2 = component3;
		component2.questMarker = component;
		component3.questMarker = component;
		component.smallImage = gameObject2.GetComponent<Image>();
		component.smallImage2 = gameObject3.GetComponent<Image>();
		if (myObject.playfieldObjectType == "Agent")
		{
			Agent agent = (Agent)myObject;
			component2.NetworkmarkerName = agent.agentRealName;
			component3.NetworkmarkerName = agent.agentRealName;
		}
		else if (myObject.playfieldObjectType == "ObjectReal")
		{
			ObjectReal objectReal = (ObjectReal)myObject;
			if (objectReal.objectName == "EventTriggerFloor")
			{
				EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
				component2.NetworkmarkerName = this.gc.nameDB.GetName(eventTriggerFloor.triggerType, "Object");
				component3.NetworkmarkerName = this.gc.nameDB.GetName(eventTriggerFloor.triggerType, "Object");
			}
			else
			{
				component2.NetworkmarkerName = objectReal.objectRealRealName;
				component3.NetworkmarkerName = objectReal.objectRealRealName;
			}
		}
		else if (myObject.playfieldObjectType == "Item")
		{
			Item item = (Item)myObject;
			component2.NetworkmarkerName = item.invItem.invItemRealName;
			component3.NetworkmarkerName = item.invItem.invItemRealName;
		}
		if (markerType != "NonQuestObject" && myObject.nonQuestObjectMarker != null)
		{
			global::UnityEngine.Object.Destroy(myObject.nonQuestObjectMarker);
		}
		if (markerType != "NonQuestAgent" && myObject.nonQuestObjectMarker != null)
		{
			global::UnityEngine.Object.Destroy(myObject.nonQuestObjectMarker);
		}
		if (markerType != null)
		{
			uint num2 = <PrivateImplementationDetails>.ComputeStringHash(markerType);
			if (num2 <= 1182628541U)
			{
				if (num2 != 405455729U)
				{
					if (num2 != 464062123U)
					{
						if (num2 == 1182628541U)
						{
							if (markerType == "NonQuestObject")
							{
								component.NetworknonQuestObject = true;
								myObject.nonQuestObjectMarker = component;
								if (myObject.isBigQuestObject && !myObject.noBigQuestMarker)
								{
									component2.bigQuest = myObject.bigQuestType;
									component3.bigQuest = myObject.bigQuestType;
									component2.isBigQuest = true;
									component3.isBigQuest = true;
									GameObject gameObject4;
									if (this.gc.streamingWorld)
									{
										if (this.gc.streamingWorldController.questMarkerTextIterator >= this.gc.streamingWorldController.questMarkerTextCount)
										{
											gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerTextPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
											this.gc.streamingWorldController.questMarkerTextList.Add(gameObject4);
											this.gc.streamingWorldController.questMarkerTextCount++;
										}
										this.gc.streamingWorldController.questMarkerTextList[this.gc.streamingWorldController.questMarkerTextIterator].SetActive(true);
										gameObject4 = this.gc.streamingWorldController.questMarkerTextList[this.gc.streamingWorldController.questMarkerTextIterator];
										if (gameObject4.transform.position != vector || vector == Vector3.zero)
										{
											gameObject4.transform.position = vector;
											gameObject4.transform.SetParent(this.gc.worldSpaceGUI.questMarkerTextNest.transform);
										}
										this.gc.streamingWorldController.questMarkerTextIterator++;
									}
									else
									{
										gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerTextPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
									}
									gameObject4.name = "BigQuestTarget (" + homeBaseMarkerType + ")";
									questMarkerText = gameObject4.GetComponent<QuestMarkerText>();
									questMarkerText.playfieldObject = myObject;
									questMarkerText.isBigQuest = true;
									questMarkerText.questMarker = component;
									component.questMarkerText = questMarkerText;
									questMarkerText.bigQuestType = myObject.bigQuestType;
								}
							}
						}
					}
					else if (markerType == "NonQuestAgent")
					{
						component.NetworknonQuestAgent = true;
						myObject.nonQuestObjectMarker = component;
						if (myObject.isBigQuestObject && !myObject.noBigQuestMarker)
						{
							component2.bigQuest = myObject.bigQuestType;
							component3.bigQuest = myObject.bigQuestType;
							component2.isBigQuest = true;
							component3.isBigQuest = true;
							GameObject gameObject4;
							if (this.gc.streamingWorld)
							{
								if (this.gc.streamingWorldController.questMarkerTextIterator >= this.gc.streamingWorldController.questMarkerTextCount)
								{
									gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerTextPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
									this.gc.streamingWorldController.questMarkerTextList.Add(gameObject4);
									this.gc.streamingWorldController.questMarkerTextCount++;
								}
								this.gc.streamingWorldController.questMarkerTextList[this.gc.streamingWorldController.questMarkerTextIterator].SetActive(true);
								gameObject4 = this.gc.streamingWorldController.questMarkerTextList[this.gc.streamingWorldController.questMarkerTextIterator];
								if (gameObject4.transform.position != vector || vector == Vector3.zero)
								{
									gameObject4.transform.position = vector;
									gameObject4.transform.SetParent(this.gc.worldSpaceGUI.questMarkerTextNest.transform);
								}
								this.gc.streamingWorldController.questMarkerTextIterator++;
							}
							else
							{
								gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerTextPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
							}
							gameObject4.name = "BigQuestTarget (" + homeBaseMarkerType + ")";
							questMarkerText = gameObject4.GetComponent<QuestMarkerText>();
							questMarkerText.playfieldObject = myObject;
							questMarkerText.isBigQuest = true;
							questMarkerText.questMarker = component;
							component.questMarkerText = questMarkerText;
							questMarkerText.bigQuestType = myObject.bigQuestType;
						}
					}
				}
				else if (markerType == "HomeBaseMarker")
				{
					component.isHomeBaseMarker = true;
					component.NetworkhomeBaseMarkerType = homeBaseMarkerType;
					myObject.homeBaseMarker = component;
					GameObject gameObject4;
					if (this.gc.streamingWorld)
					{
						if (this.gc.streamingWorldController.questMarkerTextIterator >= this.gc.streamingWorldController.questMarkerTextCount)
						{
							gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerTextPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
							this.gc.streamingWorldController.questMarkerTextList.Add(gameObject4);
							this.gc.streamingWorldController.questMarkerTextCount++;
						}
						this.gc.streamingWorldController.questMarkerTextList[this.gc.streamingWorldController.questMarkerTextIterator].SetActive(true);
						gameObject4 = this.gc.streamingWorldController.questMarkerTextList[this.gc.streamingWorldController.questMarkerTextIterator];
						if (gameObject4.transform.position != vector || vector == Vector3.zero)
						{
							gameObject4.transform.position = vector;
							gameObject4.transform.SetParent(this.gc.worldSpaceGUI.questMarkerTextNest.transform);
						}
						this.gc.streamingWorldController.questMarkerTextIterator++;
					}
					else
					{
						gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.questMarkerTextPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.worldSpaceGUI.questMarkerTextNest.transform);
					}
					gameObject4.name = markerType + " (" + homeBaseMarkerType + ")";
					questMarkerText = gameObject4.GetComponent<QuestMarkerText>();
					questMarkerText.playfieldObject = myObject;
					questMarkerText.questMarker = component;
					component.questMarkerText = questMarkerText;
				}
			}
			else if (num2 <= 1587939936U)
			{
				if (num2 != 1319104679U)
				{
					if (num2 == 1587939936U)
					{
						if (markerType == "QuestTarget")
						{
							component.Networktarget = true;
							myObject.questObjectMarker = component;
						}
					}
				}
				else if (markerType == "QuestGiverAndEnder")
				{
					component.Networkgiver = true;
					component.Networkender = true;
					myObject.questObjectMarker = component;
				}
			}
			else if (num2 != 3363807170U)
			{
				if (num2 == 4207278453U)
				{
					if (markerType == "QuestEnder")
					{
						component.Networkender = true;
						myObject.questObjectMarker = component;
					}
				}
			}
			else if (markerType == "QuestGiver")
			{
				component.Networkgiver = true;
				myObject.questObjectMarker = component;
			}
		}
		if (this.gc.streamingWorld)
		{
			base.StartCoroutine(this.StartQuestMarkers(component, component2, component3, questMarkerText));
			return;
		}
		if (this.gc.multiplayerMode && markerType != "NonQuestObject" && markerType != "NonQuestAgent" && this.gc.levelType != "HomeBase")
		{
			base.StartCoroutine(this.StartQuestMarkers(component, component2, component3, questMarkerText));
		}
	}

	private IEnumerator StartQuestMarkers(QuestMarker questMarker, QuestMarkerSmall questMarkerSmall, QuestMarkerSmall questMarkerSmall2, QuestMarkerText questMarkerText)
	{
		yield return null;
		if (this.gc.streamingWorld)
		{
			if (!(questMarker != null))
			{
				yield break;
			}
			if (!questMarker.gameObject.activeSelf)
			{
				yield break;
			}
		}
		if (!questMarker.reallyStarted)
		{
			questMarker.StartReal();
		}
		if (!questMarkerSmall.reallyStarted)
		{
			questMarkerSmall.StartReal();
		}
		if (!questMarkerSmall2.reallyStarted)
		{
			questMarkerSmall2.StartReal();
		}
		if (questMarkerText != null && !questMarkerText.reallyStarted)
		{
			questMarkerText.StartReal();
		}
		yield break;
	}

	public int AddQuest(Agent myAgent, Quest myQuest)
	{
		int num = 0;
		int num2 = 0;
		foreach (InvItem invItem in myAgent.inventory.InvItemList)
		{
			if (invItem != null && invItem.invItemName == null)
			{
				num++;
			}
		}
		if (myQuest.startingItem1 != null && (!myQuest.startingItem1.stackable || !myAgent.inventory.HasItem(myQuest.startingItem1.invItemName)))
		{
			num2++;
		}
		if (myQuest.startingItem2 != null && (!myQuest.startingItem2.stackable || !myAgent.inventory.HasItem(myQuest.startingItem2.invItemName)))
		{
			num2++;
		}
		if (num2 > num)
		{
			myAgent.inventory.PlayerFullResponse(myAgent);
		}
		else
		{
			myAgent.myQuests.Add(myQuest);
			myQuest.questStatus = "Accepted";
			myQuest.questStatusCode = questStatusType.Accepted;
			myQuest.wasAccepted = true;
			this.gc.audioHandler.Play(myAgent, "QuestAccept");
			myQuest.player = myAgent;
			myAgent.mainGUI.HideQuestSheet();
			if (myQuest.questGiver != null)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					this.gc.playerAgentList[i].SetTeleportQuest(myQuest);
				}
			}
			if (myQuest.startingItem1 != null)
			{
				myAgent.inventory.AddItem(myQuest.startingItem1);
			}
			if (myQuest.startingItem2 != null)
			{
				myAgent.inventory.AddItem(myQuest.startingItem2);
			}
			if (myQuest.questType == "Escort")
			{
				Agent agent = (Agent)myQuest.questTarget1;
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					if (agent.relationships.GetRel(this.gc.playerAgentList[j]) != "Aligned")
					{
						agent.relationships.SetRel(this.gc.playerAgentList[j], "Loyal");
						this.gc.playerAgentList[j].relationships.SetRel(agent, "Loyal");
					}
				}
				agent.relationships.JoinParty(myQuest.player);
				agent.job = "Follow";
				agent.jobCode = jobType.Follow;
				agent.SetEmployer(myQuest.player);
				agent.SetTraversable("");
				agent.SetFollowing(myQuest.player);
				agent.prisonEscape = 0;
			}
			if (myQuest.questType == "Rescue" || myQuest.questType == "FreeSlave")
			{
				Agent agent2 = (Agent)myQuest.questTarget1;
				for (int k = 0; k < this.gc.playerAgentList.Count; k++)
				{
					if (agent2.relationships.GetRel(this.gc.playerAgentList[k]) != "Aligned")
					{
						agent2.relationships.SetRel(this.gc.playerAgentList[k], "Loyal");
						this.gc.playerAgentList[k].relationships.SetRel(agent2, "Loyal");
						if (myQuest.questType == "FreeSlave")
						{
							for (int l = 0; l < this.gc.agentList.Count; l++)
							{
								Agent agent3 = this.gc.agentList[l];
								if (agent3.startingChunk == agent2.startingChunk && agent3.agentName == "Slave" && agent3 != agent2)
								{
									agent3.relationships.SetRel(this.gc.playerAgentList[k], "Loyal");
									this.gc.playerAgentList[k].relationships.SetRel(agent3, "Loyal");
								}
							}
						}
					}
				}
			}
			for (int m = 0; m < this.questSheet.numQuestSlots; m++)
			{
				if (this.questSheet.questSlot[m].myQuest == null)
				{
					this.questSheet.questSlot[m].myQuest = myQuest;
					return m;
				}
			}
		}
		return -1;
	}

	public void AddQuestLight(Agent myAgent, Quest myQuest)
	{
		myAgent.myQuests.Add(myQuest);
		myQuest.questStatus = "Accepted";
		myQuest.questStatusCode = questStatusType.Accepted;
		myQuest.wasAccepted = true;
		myQuest.player = myAgent;
		if (myQuest.questGiver != null)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].SetTeleportQuest(myQuest);
			}
		}
		if (myQuest.questType == "Escort")
		{
			Agent agent = (Agent)myQuest.questTarget1;
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				if (agent.relationships.GetRel(this.gc.playerAgentList[j]) != "Aligned")
				{
					agent.relationships.SetRel(this.gc.playerAgentList[j], "Loyal");
					this.gc.playerAgentList[j].relationships.SetRel(agent, "Loyal");
				}
			}
			agent.relationships.JoinParty(myQuest.player);
			agent.job = "Follow";
			agent.jobCode = jobType.Follow;
			agent.SetEmployer(myQuest.player);
			agent.SetTraversable("");
			agent.SetFollowing(myQuest.player);
			agent.prisonEscape = 0;
		}
		if (myQuest.questType == "Rescue" || myQuest.questType == "FreeSlave")
		{
			Agent agent2 = (Agent)myQuest.questTarget1;
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				if (agent2.relationships.GetRel(this.gc.playerAgentList[k]) != "Aligned")
				{
					agent2.relationships.SetRel(this.gc.playerAgentList[k], "Loyal");
					this.gc.playerAgentList[k].relationships.SetRel(agent2, "Loyal");
				}
			}
		}
	}

	public bool AgentHasSpaceForReward(Agent myAgent, Quest myQuest)
	{
		if (myQuest.reward1 == null)
		{
			return true;
		}
		if (myQuest.reward1.invItemName == "Nugget")
		{
			return true;
		}
		int num = 0;
		int num2 = 0;
		if (myAgent == null)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (myQuest.player == this.gc.playerAgentList[i])
				{
					myAgent = this.gc.playerAgentList[i];
				}
			}
		}
		if (myAgent == null)
		{
			myAgent = this.gc.playerAgent;
			myQuest.player = myAgent;
		}
		if ((myQuest.questType == "Retrieve" || myQuest.questType == "Deliver" || myQuest.questType == "KillAndRetrieve" || myQuest.questType == "RetrieveDontKill" || myQuest.questType == "DestroyAndRetrieve") && myAgent.inventory.tempSlot.invItemName != myQuest.questTargetName1)
		{
			num++;
		}
		foreach (InvItem invItem in myAgent.inventory.InvItemList)
		{
			if (invItem != null && (invItem.invItemName == null || invItem.invItemName == ""))
			{
				num++;
			}
		}
		if (myQuest.reward1 != null && (!myQuest.reward1.stackable || !myAgent.inventory.HasItem(myQuest.reward1.invItemName)))
		{
			num2++;
		}
		if (myQuest.reward2 != null && (!myQuest.reward2.stackable || !myAgent.inventory.HasItem(myQuest.reward2.invItemName)))
		{
			num2++;
		}
		return num2 <= num;
	}

	public void CompleteQuest(Agent myAgent, Quest myQuest)
	{
		string[] array = new string[6];
		array[0] = "Complete Quest: ";
		array[1] = myQuest.questType;
		array[2] = " - ";
		int num = 3;
		Agent questGiver = myQuest.questGiver;
		array[num] = ((questGiver != null) ? questGiver.ToString() : null);
		array[4] = " - ";
		int num2 = 5;
		Agent agent = myAgent;
		array[num2] = ((agent != null) ? agent.ToString() : null);
		Debug.Log(string.Concat(array));
		int num3 = 0;
		try
		{
			if (myAgent == null)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (myQuest.player == this.gc.playerAgentList[i])
					{
						myAgent = this.gc.playerAgentList[i];
					}
				}
			}
			if (myAgent != null && myQuest.questEnder != null)
			{
				if (myQuest.questEnder.relationships.GetRel(myAgent) != "Aligned" && myQuest.questEnder.relationships.GetRel(myAgent) != "Loyal" && myQuest.questEnder.relationships.GetRel(myAgent) != "Submissive" && myQuest.questEnder.relationships.GetRel(myAgent) != "Friendly")
				{
					myQuest.questEnder.relationships.SetRel(myAgent, "Friendly");
				}
				myQuest.questEnder.agentInteractions.BecomeFriendlyWithAlliesAllInChunk(myQuest.questEnder, myAgent);
			}
		}
		catch
		{
			Debug.LogError("Complete Quest Error 1");
		}
		bool flag = this.AgentHasSpaceForReward(myAgent, myQuest);
		if (num3 != -99)
		{
			try
			{
				if (myQuest.questType == "Retrieve" || myQuest.questType == "Deliver" || myQuest.questType == "KillAndRetrieve" || myQuest.questType == "RetrieveDontKill" || myQuest.questType == "DestroyAndRetrieve")
				{
					bool flag2 = false;
					bool flag3 = false;
					int num4 = 0;
					for (int j = 0; j < myAgent.inventory.InvItemList.Count; j++)
					{
						InvItem invItem = myAgent.inventory.InvItemList[j];
						if (invItem.invItemName == myQuest.questTargetName1 && !flag2)
						{
							flag2 = true;
							myAgent.inventory.SubtractFromItemCount(num4, 1, false);
							myAgent.objectMult.DestroyInvItemByName(invItem);
						}
						if (invItem.invItemName == myQuest.questTargetName2 && !flag3)
						{
							flag3 = true;
							myAgent.inventory.SubtractFromItemCount(num4, 1, false);
							myAgent.objectMult.DestroyInvItemByName(invItem);
						}
						num4++;
					}
				}
			}
			catch
			{
				Debug.LogError("Complete Quest Error 2");
			}
			try
			{
				if (myQuest.questType == "FindBombs")
				{
					for (int k = 0; k < this.gc.playerAgentList.Count; k++)
					{
						for (int l = 0; l < this.gc.playerAgentList[k].inventory.InvItemList.Count; l++)
						{
							InvItem invItem2 = this.gc.playerAgentList[k].inventory.InvItemList[l];
							if (invItem2.invItemName == myQuest.questTargetName1)
							{
								this.gc.playerAgentList[k].inventory.DestroyItem(invItem2);
								this.gc.playerAgentList[k].objectMult.DestroyInvItemByName(invItem2);
							}
						}
					}
					this.gc.clock.StopClock();
					this.gc.audioHandler.Stop(this.gc.playerAgent, "ExplodeGiant");
					this.gc.levelFeelingsScript.EndLevelFeeling();
				}
			}
			catch
			{
				Debug.LogError("Complete Quest Error 3");
			}
			try
			{
				if (myQuest.questType == "Rescue" || myQuest.questType == "Escort")
				{
					Agent agent2 = (Agent)myQuest.questTarget1;
					agent2.relationships.LeaveParty(myAgent);
					agent2.job = "";
					agent2.jobCode = jobType.None;
					agent2.jobBig = "";
					agent2.jobBigCode = jobType.None;
					agent2.SetFollowing(null);
					agent2.SetEmployer(null);
					agent2.SetTraversable("");
					agent2.prisonEscape = 0;
					agent2.SetDefaultGoal("Idle");
					agent2.startingPosition = agent2.tr.position;
					agent2.startingAngle = (int)agent2.tr.eulerAngles.z;
					agent2.settingNewHealth = true;
					if (!this.gc.challenges.Contains("HalfHealth"))
					{
						agent2.halfEndurance = false;
					}
					agent2.halfEndurancePlus = false;
					agent2.halfEndurancePlus2 = false;
					agent2.halfEndurancePlus3 = false;
					agent2.SetEndurance(agent2.enduranceStatMod);
					agent2.StartCoroutine(agent2.SetHealthDelay(agent2.healthMax));
					agent2.oma.rescuingForQuest = false;
					for (int m = 0; m < this.gc.playerAgentList.Count; m++)
					{
						agent2.relationships.SetRel(this.gc.playerAgentList[m], "Neutral");
						agent2.relationships.SetupRelationshipOriginal(this.gc.playerAgentList[m]);
						this.gc.playerAgentList[m].relationships.SetRel(agent2, "Neutral");
						if (agent2.relationships.GetRel(this.gc.playerAgentList[m]) != "Aligned" && agent2.relationships.GetRel(this.gc.playerAgentList[m]) != "Loyal")
						{
							agent2.relationships.SetRel(this.gc.playerAgentList[m], "Loyal");
						}
					}
				}
			}
			catch
			{
				Debug.LogError("Complete Quest Error 4");
			}
			try
			{
				if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && (myAgent.dead || myAgent.ghost))
				{
					List<Agent> list = new List<Agent>();
					for (int n = 0; n < this.gc.playerAgentList.Count; n++)
					{
						if (!this.gc.playerAgentList[n].dead && !this.gc.playerAgentList[n].ghost)
						{
							list.Add(this.gc.playerAgentList[n]);
						}
					}
					if (list.Count > 0)
					{
						int num5 = global::UnityEngine.Random.RandomRange(0, list.Count);
						myAgent = list[num5];
					}
				}
			}
			catch
			{
				Debug.LogError("Complete Quest Error 5");
			}
			try
			{
				if (myQuest.reward1 != null)
				{
					if (myQuest.reward1.invItemName != "TwitchMystery")
					{
						myAgent.inventory.DontPlayPickupSounds(true);
						if (!flag)
						{
							if (myQuest.reward1 != null)
							{
								myAgent.inventory.DropNewItem(myQuest.reward1);
							}
							if (myQuest.reward2 != null)
							{
								myAgent.inventory.DropNewItem(myQuest.reward2);
							}
						}
						else
						{
							if (myQuest.reward1 != null)
							{
								myAgent.inventory.AddItem(myQuest.reward1.invItemName, myQuest.reward1.invItemCount);
							}
							if (myQuest.reward2 != null)
							{
								myAgent.inventory.AddItem(myQuest.reward2.invItemName, myQuest.reward2.invItemCount);
							}
						}
						myAgent.inventory.DontPlayPickupSounds(false);
					}
					else if ((this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchRewards)) && !this.gc.multiplayerMode)
					{
						base.StartCoroutine(this.GetTwitchReward(myAgent, myQuest));
					}
				}
			}
			catch
			{
				Debug.LogError("Complete Quest Error 6");
			}
			try
			{
				if (myQuest.hasQuestGiver)
				{
					myAgent.missionElectionBonus = true;
					if (this.gc.serverPlayer && !myAgent.localPlayer)
					{
						myAgent.objectMult.CallRpcGiveMissionElectionBonus();
					}
				}
				base.StartCoroutine(this.SkillPointsLate(myAgent, myQuest, true));
				if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
				{
					for (int num6 = 0; num6 < this.gc.playerAgentList.Count; num6++)
					{
						if (this.gc.playerAgentList[num6] != myAgent)
						{
							base.StartCoroutine(this.SkillPointsLate(this.gc.playerAgentList[num6], myQuest, false));
						}
					}
				}
			}
			catch
			{
				Debug.LogError("Complete Quest Error 7");
			}
			base.StartCoroutine(this.gc.mainGUI.questNotification.MissionComplete(myQuest.reward1, myQuest.reward2, myAgent, myQuest));
			try
			{
				if (this.gc.challenges.Contains("TimeLimitQuestsGiveMoreTime"))
				{
					this.gc.clock.AddMoreTime(60, true, myAgent);
				}
				myQuest.questStatus = "Done";
				myQuest.questStatusCode = questStatusType.Done;
				this.RemoveQuest(myAgent, myQuest);
				if (myQuest.questGiver != null)
				{
					myQuest.questGiver.questGiverQuest = null;
					myQuest.questEnder.questEnderQuest = null;
					myQuest.questGiver.hasQuestGiverQuest = false;
					myQuest.questGiver.hasQuestEnderQuest = false;
				}
				if (!this.gc.multiplayerMode)
				{
					this.gc.playerAgent.mainGUI.HideQuestSheet();
				}
			}
			catch
			{
				Debug.LogError("Complete Quest Error 8");
			}
		}
	}

	public IEnumerator GetTwitchReward(Agent myAgent, Quest myQuest)
	{
		yield return new WaitForSeconds(0.4f);
		if (!this.gc.mainGUI.questNotification.gameIsOver)
		{
			this.twitchQuest = myQuest;
			this.gc.mainGUI.ShowScrollingMenu("Rewards", null, myAgent);
		}
		yield break;
	}

	public IEnumerator SkillPointsLate(Agent myAgent, Quest myQuest, bool fullPoints)
	{
		yield return new WaitForSeconds(0.1f);
		if (!this.gc.levelTransitioning)
		{
			if (myQuest.chosenChunk == null && myQuest.questType == "FindBombs")
			{
				if (myQuest.questType == "FindBombs")
				{
					myAgent.skillPoints.AddPoints("CompleteMissionFindBombs", 1);
				}
			}
			else if (fullPoints)
			{
				if (myQuest.chosenChunk != null)
				{
					myAgent.skillPoints.AddPoints("CompleteMission", myQuest.chosenChunk.difficultyLevel);
				}
				else
				{
					myAgent.skillPoints.AddPoints("CompleteMission", 2);
				}
				bool flag = true;
				bool flag2 = true;
				for (int i = 0; i < 10; i++)
				{
					if (myQuest.angeredOnQuest[i])
					{
						flag = false;
					}
					if (myQuest.killedOnQuest[i])
					{
						flag2 = false;
					}
				}
				if (flag)
				{
					myAgent.skillPoints.AddPoints("NotAlertedBonus");
				}
				if (flag2)
				{
					myAgent.skillPoints.AddPoints("NoKillBonus");
				}
			}
			else if (myAgent.health != 0f)
			{
				if (myQuest.chosenChunk != null)
				{
					myAgent.skillPoints.AddPoints("CompleteMissionReduced", myQuest.chosenChunk.difficultyLevel);
				}
				else
				{
					myAgent.skillPoints.AddPoints("CompleteMissionReduced", 2);
				}
			}
		}
		yield break;
	}

	public void RemoveQuest(Agent myAgent, Quest myQuest)
	{
		if (myQuest.questStatus == "Failed")
		{
			if (myAgent != null)
			{
				myAgent.myQuests.Remove(myQuest);
			}
			this.mainQuestList.Remove(myQuest);
		}
		else if (myQuest.questStatus == "Done")
		{
			if (myAgent != null)
			{
				myAgent.myQuests.Remove(myQuest);
			}
			this.mainQuestList.Remove(myQuest);
		}
		else
		{
			myQuest.questStatus = "NotAccepted";
			myQuest.questStatusCode = questStatusType.NotAccepted;
			myQuest.chooseQuestButton = null;
			myQuest.chooseQuestButton2 = null;
			if (myAgent != null)
			{
				myAgent.myQuests.Remove(myQuest);
			}
			myQuest.player = null;
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			this.gc.playerAgentList[i].ResetTeleportQuest();
		}
		int num = 0;
		if (myAgent != null)
		{
			num = myAgent.myQuests.Count;
		}
		if (num > 0)
		{
			if (!myQuest.wasAccepted)
			{
				goto IL_034C;
			}
			foreach (ChooseQuestButton chooseQuestButton in this.gc.playerAgent.mainGUI.questSheetScript.chooseQuestButtonList)
			{
				if (chooseQuestButton.quest == myAgent.myQuests[0])
				{
					chooseQuestButton.PressedChoose();
				}
			}
			if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				goto IL_034C;
			}
			foreach (ChooseQuestButton chooseQuestButton2 in this.gc.playerAgent2.mainGUI.questSheetScript.chooseQuestButtonList)
			{
				if (chooseQuestButton2.quest == myAgent.myQuests[0])
				{
					chooseQuestButton2.PressedChoose();
				}
			}
			if (!this.gc.fourPlayerMode)
			{
				goto IL_034C;
			}
			foreach (ChooseQuestButton chooseQuestButton3 in this.gc.playerAgent3.mainGUI.questSheetScript.chooseQuestButtonList)
			{
				if (chooseQuestButton3.quest == myAgent.myQuests[0])
				{
					chooseQuestButton3.PressedChoose();
				}
			}
			using (List<ChooseQuestButton>.Enumerator enumerator = this.gc.playerAgent4.mainGUI.questSheetScript.chooseQuestButtonList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ChooseQuestButton chooseQuestButton4 = enumerator.Current;
					if (chooseQuestButton4.quest == myAgent.myQuests[0])
					{
						chooseQuestButton4.PressedChoose();
					}
				}
				goto IL_034C;
			}
		}
		this.gc.playerAgent.mainGUI.questSheetScript.myQuest = null;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.playerAgent2.mainGUI.questSheetScript.myQuest = null;
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.mainGUI.questSheetScript.myQuest = null;
				this.gc.playerAgent4.mainGUI.questSheetScript.myQuest = null;
			}
		}
		IL_034C:
		int num2 = 0;
		foreach (ChooseQuestButton chooseQuestButton5 in this.gc.playerAgent.mainGUI.questSheetScript.chooseQuestButtonList)
		{
			if (chooseQuestButton5.quest == myQuest)
			{
				global::UnityEngine.Object.Destroy(chooseQuestButton5.gameObject);
				if (myAgent != null)
				{
					myAgent.mainGUI.questSheetScript.chooseQuestButtonList.Remove(chooseQuestButton5);
				}
				for (int j = num2; j < this.gc.playerAgent.mainGUI.questSheetScript.chooseQuestButtonList.Count; j++)
				{
					ChooseQuestButton chooseQuestButton6 = this.gc.playerAgent.mainGUI.questSheetScript.chooseQuestButtonList[j];
					chooseQuestButton6.transform.localPosition = new Vector3(chooseQuestButton6.transform.localPosition.x, chooseQuestButton6.transform.localPosition.y + 32f, chooseQuestButton6.transform.localPosition.z);
				}
				break;
			}
			num2++;
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				Agent agent = this.gc.playerAgentList[k];
				if (agent.isPlayer != 1)
				{
					foreach (ChooseQuestButton chooseQuestButton7 in agent.mainGUI.questSheetScript.chooseQuestButtonList)
					{
						if (chooseQuestButton7.quest == myQuest)
						{
							global::UnityEngine.Object.Destroy(chooseQuestButton7.gameObject);
							agent.mainGUI.questSheetScript.chooseQuestButtonList.Remove(chooseQuestButton7);
							for (int l = num2; l < agent.mainGUI.questSheetScript.chooseQuestButtonList.Count; l++)
							{
								ChooseQuestButton chooseQuestButton8 = agent.mainGUI.questSheetScript.chooseQuestButtonList[l];
								chooseQuestButton8.transform.localPosition = new Vector3(chooseQuestButton8.transform.localPosition.x, chooseQuestButton8.transform.localPosition.y + 32f, chooseQuestButton8.transform.localPosition.z);
							}
							break;
						}
						num2++;
					}
				}
			}
		}
		bool flag = true;
		using (List<Quest>.Enumerator enumerator2 = this.mainQuestList.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				if (enumerator2.Current.questGiver == null)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			this.floorComplete = true;
			if (this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.CallRpcFloorComplete();
			}
		}
		if (!this.gc.multiplayerMode && myQuest.wasAccepted)
		{
			this.gc.playerAgent.mainGUI.HideQuestSheet();
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.mainGUI.HideQuestSheet();
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.mainGUI.HideQuestSheet();
					this.gc.playerAgent4.mainGUI.HideQuestSheet();
				}
			}
		}
	}

	public void RemoveObjectFromQuestLists(ObjectReal myObject)
	{
		for (int i = 0; i < this.mainQuestList.Count; i++)
		{
			if (this.mainQuestList[i].questObjectList.Contains(myObject))
			{
				this.mainQuestList[i].questObjectList.Remove(myObject);
				return;
			}
		}
	}

	public void RemoveAgentFromQuestLists(Agent myAgent)
	{
		for (int i = 0; i < this.mainQuestList.Count; i++)
		{
			if (this.mainQuestList[i].questAgentList.Contains(myAgent))
			{
				this.mainQuestList[i].questAgentList.Remove(myAgent);
				return;
			}
		}
	}

	public questStatusType GetQuestStatusCode(string myQuestStatus)
	{
		if (myQuestStatus != null)
		{
			if (myQuestStatus == "NotAccepted")
			{
				return questStatusType.NotAccepted;
			}
			if (myQuestStatus == "Accepted")
			{
				return questStatusType.Accepted;
			}
			if (myQuestStatus == "Done")
			{
				return questStatusType.Done;
			}
			if (myQuestStatus == "Failed")
			{
				return questStatusType.Failed;
			}
			if (myQuestStatus == "Completed")
			{
				return questStatusType.Completed;
			}
		}
		return questStatusType.NotAccepted;
	}

	public void SetQuestProgress(Quest myQuest, string questStatus)
	{
		this.SetQuestProgress(myQuest, questStatus, null);
	}

	public void SetQuestProgress(Quest myQuest, string questStatus, string extraDetails)
	{
		if (!this.gc.questNotification.gameIsOver)
		{
			if (questStatus == "Failed")
			{
				myQuest.questStatus = "Failed";
				myQuest.questStatusCode = questStatusType.Failed;
				myQuest.failureReason = extraDetails;
				this.gc.audioHandler.Play(myQuest.player, "QuestFail");
				Debug.Log("QUESTFAIL: " + myQuest.questType + " - " + extraDetails);
				return;
			}
			if (questStatus == "Accepted")
			{
				if (myQuest.wasAccepted)
				{
					myQuest.questStatus = "Accepted";
					myQuest.questStatusCode = questStatusType.Accepted;
					return;
				}
			}
			else if (myQuest.questStatus != "NotAccepted")
			{
				myQuest.questStatus = questStatus;
				myQuest.questStatusCode = this.GetQuestStatusCode(questStatus);
				if (questStatus == "Completed" && myQuest.questGiver != null && !myQuest.setTeleportOnce)
				{
					myQuest.setTeleportOnce = true;
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						this.gc.playerAgentList[i].SetTeleportQuest(myQuest);
					}
				}
			}
		}
	}

	public void doPlayerTally(Quest quest)
	{
		if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
		{
			int num = 0;
			bool flag = false;
			for (int i = 0; i < 10; i++)
			{
				if (quest.playerTally[i] > num)
				{
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						if (this.gc.playerAgentList[j].isPlayer == i + 1)
						{
							quest.player = this.gc.playerAgentList[j];
						}
					}
					num = quest.playerTally[i];
					flag = true;
				}
			}
			if (!flag)
			{
				quest.player = this.gc.playerAgent;
				List<Agent> list = new List<Agent>();
				for (int k = 0; k < this.gc.playerAgentList.Count; k++)
				{
					if ((!this.gc.playerAgentList[k].dead || this.gc.playerAgentList[k].fakeDead) && !this.gc.playerAgentList[k].ghost)
					{
						list.Add(this.gc.playerAgentList[k]);
					}
				}
				if (list.Count > 0)
				{
					int num2 = global::UnityEngine.Random.Range(0, list.Count);
					quest.player = list[num2];
				}
			}
		}
	}

	public void QuestUpdate()
	{
		foreach (Quest quest in this.mainQuestList)
		{
			string questType = quest.questType;
			if (questType != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(questType);
				if (num <= 1230354862U)
				{
					if (num <= 740927535U)
					{
						if (num <= 321077238U)
						{
							if (num != 24605961U)
							{
								if (num == 321077238U)
								{
									if (questType == "DestroyAndRetrieve")
									{
										ObjectReal objectReal = (ObjectReal)quest.questTarget1;
										if (!quest.createdLists)
										{
											for (int i = 0; i < this.gc.objectRealList.Count; i++)
											{
												if (this.gc.objectRealList[i].objectRealID == objectReal.objectRealID)
												{
													quest.questObjectList.Add(this.gc.objectRealList[i]);
												}
											}
											quest.createdLists = true;
										}
										bool flag = false;
										for (int j = 0; j < quest.questObjectList.Count; j++)
										{
											this.SetQuestProgress(quest, "Accepted");
											flag = true;
										}
										if (!flag)
										{
											if (quest.triggerPoint == 0)
											{
												quest.triggerPoint = 1;
												int k = 0;
												while (k < this.gc.itemList.Count)
												{
													Item item = this.gc.itemList[k];
													if (item.invItem.invItemName == quest.questTargetName1)
													{
														this.CreateQuestMarker(item, quest, "QuestTarget");
														if (!this.gc.streamingWorld)
														{
															break;
														}
														quest.questTarget2 = item;
														if (objectReal != null && objectReal.questObjectMarker != null)
														{
															string text = "Destroy QuestMarker for: ";
															ObjectReal objectReal2 = objectReal;
															Debug.Log(text + ((objectReal2 != null) ? objectReal2.ToString() : null) + " - " + quest.questType);
															global::UnityEngine.Object.Destroy(objectReal.questObjectMarker.gameObject);
															break;
														}
														break;
													}
													else
													{
														k++;
													}
												}
											}
											else if (this.gc.playerAgent.inventory.HasItem(quest.questTargetName1))
											{
												this.SetQuestProgress(quest, "Completed");
												quest.tookRetrieveTarget = true;
												quest.player = this.gc.playerAgent;
												if (quest.questGiver == null)
												{
													this.StartCompletedCoroutine(quest);
												}
											}
											else if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
											{
												this.SetQuestProgress(quest, "Accepted");
											}
											else if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
											{
												bool flag2 = false;
												for (int l = 0; l < this.gc.playerAgentList.Count; l++)
												{
													if (this.gc.playerAgentList[l].inventory.HasItem(quest.questTargetName1))
													{
														this.SetQuestProgress(quest, "Completed");
														quest.tookRetrieveTarget = true;
														quest.player = this.gc.playerAgentList[l];
														if (quest.questGiver == null)
														{
															this.StartCompletedCoroutine(quest);
														}
														flag2 = true;
														break;
													}
												}
												if (!flag2)
												{
													this.SetQuestProgress(quest, "Accepted");
													for (int m = 0; m < this.gc.itemList.Count; m++)
													{
														Item item2 = this.gc.itemList[m];
														if (item2.invItem.invItemName == quest.questTargetName1 && item2.questObjectMarker == null)
														{
															this.CreateQuestMarker(item2, quest, "QuestTarget");
															break;
														}
													}
												}
											}
										}
										else if (this.gc.playerAgent.inventory.HasItem(quest.questTargetName1))
										{
											this.SetQuestProgress(quest, "Completed");
											quest.tookRetrieveTarget = true;
											quest.player = this.gc.playerAgent;
											if (quest.questGiver == null)
											{
												this.StartCompletedCoroutine(quest);
											}
										}
										else if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
										{
											int n = 0;
											while (n < this.gc.playerAgentList.Count)
											{
												if (this.gc.playerAgentList[n].inventory.HasItem(quest.questTargetName1))
												{
													this.SetQuestProgress(quest, "Completed");
													quest.tookRetrieveTarget = true;
													quest.player = this.gc.playerAgentList[n];
													if (quest.questGiver == null)
													{
														this.StartCompletedCoroutine(quest);
														break;
													}
													break;
												}
												else
												{
													n++;
												}
											}
										}
									}
								}
							}
							else if (questType == "PlantItem")
							{
								ObjectReal objectReal = (ObjectReal)quest.questTarget1;
								if (!quest.createdLists)
								{
									for (int num2 = 0; num2 < this.gc.objectRealList.Count; num2++)
									{
										if (this.gc.objectRealList[num2].objectRealID == objectReal.objectRealID)
										{
											quest.questObjectList.Add(this.gc.objectRealList[num2]);
										}
									}
									quest.createdLists = true;
								}
								bool flag3 = false;
								for (int num3 = 0; num3 < quest.questObjectList.Count; num3++)
								{
									flag3 = true;
									if (!objectReal.usedObject)
									{
										this.SetQuestProgress(quest, "Completed");
										quest.player = objectReal.usedQuestObject;
										if (quest.questGiver == null)
										{
											this.StartCompletedCoroutine(quest);
										}
									}
									else
									{
										this.SetQuestProgress(quest, "Accepted");
									}
								}
								if (!flag3)
								{
									this.SetQuestProgress(quest, "Failed", "FailPlantLocationDestroyed");
									this.StartFailedCoroutine(quest);
								}
							}
						}
						else if (num != 637477804U)
						{
							if (num != 737074361U)
							{
								if (num == 740927535U)
								{
									if (questType == "UseAll")
									{
										ObjectReal objectReal = (ObjectReal)quest.questTarget1;
										if (!quest.createdLists)
										{
											for (int num4 = 0; num4 < this.gc.objectRealList.Count; num4++)
											{
												ObjectReal objectReal3 = this.gc.objectRealList[num4];
												if (quest.chunkTarget == objectReal3.startingChunk && objectReal3.objectName == objectReal.objectName)
												{
													quest.questObjectList.Add(this.gc.objectRealList[num4]);
												}
											}
											quest.createdLists = true;
										}
										bool flag4 = false;
										int num5 = 0;
										for (int num6 = 0; num6 < quest.questObjectList.Count; num6++)
										{
											ObjectReal objectReal4 = quest.questObjectList[num6];
											num5++;
											if (objectReal4.failedUseObject)
											{
												flag4 = true;
												quest.player = this.gc.playerAgent;
												this.SetQuestProgress(quest, "Failed", "FailTimeUp");
												this.StartFailedCoroutine(quest);
												break;
											}
											if (!objectReal4.usedObject)
											{
												flag4 = true;
											}
											else if (objectReal4.questTrigger == 0 && objectReal4.questObjectMarker != null)
											{
												objectReal4.questTrigger = 1;
												string text2 = "Destroy QuestMarker for: ";
												ObjectReal objectReal5 = objectReal4;
												Debug.Log(text2 + ((objectReal5 != null) ? objectReal5.ToString() : null) + " - " + quest.questType);
												global::UnityEngine.Object.Destroy(objectReal4.questObjectMarker.gameObject);
											}
										}
										if (!flag4)
										{
											this.SetQuestProgress(quest, "Completed");
											this.doPlayerTally(quest);
											this.gc.tileInfo.TurnOffLights(quest.chosenChunk.chunkID, true);
											if (quest.questGiver == null)
											{
												this.StartCompletedCoroutine(quest);
											}
										}
										else if (quest.questStatusCode != questStatusType.Failed)
										{
											this.SetQuestProgress(quest, "Accepted");
										}
									}
								}
							}
							else if (questType == "Kill")
							{
								Agent agent = (Agent)quest.questTarget1;
								if ((agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting) || agent.zombified)
								{
									this.SetQuestProgress(quest, "Completed");
									if (agent.lastHitByAgent != null)
									{
										for (int num7 = 0; num7 < this.gc.playerAgentList.Count; num7++)
										{
											if (agent.lastHitByAgent == this.gc.playerAgentList[num7])
											{
												quest.player = this.gc.playerAgentList[num7];
											}
										}
									}
									if (quest.questGiver == null)
									{
										this.StartCompletedCoroutine(quest);
									}
								}
							}
						}
						else if (questType == "Rescue")
						{
							Agent agent = (Agent)quest.questTarget1;
							if (!quest.createdLists)
							{
								for (int num8 = 0; num8 < this.gc.agentList.Count; num8++)
								{
									Agent agent2 = this.gc.agentList[num8];
									if (agent2.startingChunk == agent.startingChunk && agent2.ownerID != 0)
									{
										quest.questAgentList.Add(this.gc.agentList[num8]);
									}
								}
								quest.createdLists = true;
							}
							if (quest.questGiver != null)
							{
								if (Vector2.Distance(agent.transform.position, quest.questEnder.transform.position) < this.loadLevel.halfChunkSize && agent.prisoner == quest.questEnder.prisoner)
								{
									this.SetQuestProgress(quest, "Completed");
									this.doPlayerTally(quest);
									if (quest.questGiver == null)
									{
										this.StartCompletedCoroutine(quest);
									}
								}
								else
								{
									this.SetQuestProgress(quest, "Accepted");
								}
							}
							else if (!agent.wantsToExit)
							{
								if (quest.extraVar == 0)
								{
									if (Vector2.Distance(agent.transform.position, this.gc.startingPoint.tr.position) < this.loadLevel.halfChunkSize)
									{
										agent.wantsToExit = true;
									}
								}
								else if (Vector2.Distance(agent.transform.position, this.gc.exitPoint.tr.position) < this.loadLevel.halfChunkSize)
								{
									agent.wantsToExit = true;
								}
							}
							else if (agent.reachedExit)
							{
								this.SetQuestProgress(quest, "Completed");
								this.doPlayerTally(quest);
								if (quest.questGiver == null)
								{
									this.StartCompletedCoroutine(quest);
								}
							}
							else
							{
								this.SetQuestProgress(quest, "Accepted");
							}
							if (agent.prisoner == 0 && !quest.tookRetrieveTarget && quest.questStatusCode == questStatusType.Accepted)
							{
								Agent agent3 = this.gc.playerAgent;
								if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
								{
									agent3 = this.gc.playerAgent;
								}
								else
								{
									bool flag5 = false;
									if (Door.freerAgent != null && Door.freerAgent.isPlayer > 0)
									{
										agent3 = Door.freerAgent;
										flag5 = true;
									}
									if (!flag5)
									{
										float num9 = 100000f;
										for (int num10 = 0; num10 < this.gc.playerAgentList.Count; num10++)
										{
											float num11 = Vector2.Distance(this.gc.playerAgentList[num10].tr.position, agent.tr.position);
											if (num11 < num9)
											{
												agent3 = this.gc.playerAgentList[num10];
												num9 = num11;
											}
										}
									}
								}
								if (agent3.isPlayer > 0)
								{
									quest.playerTally[agent3.isPlayer - 1]++;
								}
								quest.tookRetrieveTarget = true;
								agent.relationships.StartCoroutine(agent.relationships.RescueFollowFailSafe(agent3, quest));
								agent.relationships.JoinParty(agent3);
								agent.job = "Follow";
								agent.jobCode = jobType.Follow;
								agent.SetEmployer(agent3);
								agent.SetTraversable("");
								agent.SetFollowing(agent3);
								if (quest.questGiver == null)
								{
									if (quest.extraVar == 0)
									{
										agent.SayDialogue("RescueStart", true);
									}
									else
									{
										agent.SayDialogue("RescueStart2", true);
									}
								}
								else
								{
									agent.SayDialogue("RescueToAgent", true);
								}
								if (quest.questGiver == null)
								{
									if (quest.extraVar == 0)
									{
										this.CreateQuestMarker(this.gc.elevatorDown, quest, "QuestTarget");
									}
									else
									{
										this.CreateQuestMarker(this.gc.elevatorUp, quest, "QuestTarget");
									}
								}
								else
								{
									this.CreateQuestMarker(quest.questGiver, quest, "QuestTarget");
								}
								if (quest.questGiver == null)
								{
									if (quest.extraVar == 0)
									{
										agent.questObjectMarker.questMarkerText.SetText("RescueMarker2");
									}
									else
									{
										agent.questObjectMarker.questMarkerText.SetText("RescueMarker4");
									}
								}
								else
								{
									agent.questObjectMarker.questMarkerText.SetText("RescueMarker3");
								}
								if (agent.startingChunkReal.description == "PoliceStation" && (agent3.enforcer || agent3.aboveTheLaw))
								{
									for (int num12 = 0; num12 < quest.questAgentList.Count; num12++)
									{
										Agent agent4 = quest.questAgentList[num12];
										agent4.relationships.SetRel(agent, "Neutral");
										agent.relationships.SetRel(agent4, "Neutral");
									}
								}
							}
							if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting && !agent.reachedExit)
							{
								this.SetQuestProgress(quest, "Failed", "FailKilledPrisoner");
								this.StartFailedCoroutine(quest);
							}
							bool flag6 = false;
							for (int num13 = 0; num13 < this.gc.playerAgentList.Count; num13++)
							{
								if (agent.relationships.GetRelCode(this.gc.playerAgentList[num13]) != relStatus.Hostile)
								{
									flag6 = true;
									break;
								}
								if (this.gc.playerAgentList[num13].statusEffects.recentlyPossessed)
								{
									agent.relationships.SetRel(this.gc.playerAgentList[num13], "Neutral");
									agent.relationships.SetRelHate(this.gc.playerAgentList[num13], 0);
									flag6 = true;
								}
							}
							if (!flag6)
							{
								this.SetQuestProgress(quest, "Failed", "FailPrisonerHatesYou");
								this.StartFailedCoroutine(quest);
							}
						}
					}
					else if (num <= 778721476U)
					{
						if (num != 748805737U)
						{
							if (num == 778721476U)
							{
								if (questType == "DestroyAll")
								{
									ObjectReal objectReal = (ObjectReal)quest.questTarget1;
									if (!quest.createdLists)
									{
										for (int num14 = 0; num14 < this.gc.objectRealList.Count; num14++)
										{
											ObjectReal objectReal6 = this.gc.objectRealList[num14];
											if (quest.chunkTarget == objectReal6.startingChunk && objectReal6.objectName == objectReal.objectName && objectReal6.important)
											{
												quest.questObjectList.Add(this.gc.objectRealList[num14]);
											}
										}
										quest.createdLists = true;
									}
									bool flag4 = false;
									int num5 = 0;
									for (int num15 = 0; num15 < quest.questObjectList.Count; num15++)
									{
										num5++;
										flag4 = true;
									}
									if (flag4)
									{
										this.SetQuestProgress(quest, "Accepted");
									}
									else
									{
										this.SetQuestProgress(quest, "Completed");
										this.doPlayerTally(quest);
										if (quest.questGiver == null)
										{
											this.StartCompletedCoroutine(quest);
										}
									}
								}
							}
						}
						else if (questType == "Retrieve")
						{
							ObjectReal objectReal = (ObjectReal)quest.questTarget1;
							if (!quest.createdLists)
							{
								for (int num16 = 0; num16 < this.gc.objectRealList.Count; num16++)
								{
									if (this.gc.objectRealList[num16] == objectReal)
									{
										quest.questObjectList.Add(this.gc.objectRealList[num16]);
									}
								}
								quest.createdLists = true;
							}
							if (quest.triggerPoint == 0 && !quest.questObjectList.Contains(objectReal))
							{
								quest.triggerPoint = 1;
								int num17 = 0;
								while (num17 < this.gc.itemList.Count)
								{
									Item item3 = this.gc.itemList[num17];
									if (item3.invItem.invItemName == quest.questTargetName1)
									{
										this.CreateQuestMarker(item3, quest, "QuestTarget");
										if (!this.gc.streamingWorld)
										{
											break;
										}
										quest.questTarget2 = item3;
										if (objectReal != null && objectReal.questObjectMarker != null)
										{
											string text3 = "Destroy QuestMarker for: ";
											ObjectReal objectReal7 = objectReal;
											Debug.Log(text3 + ((objectReal7 != null) ? objectReal7.ToString() : null) + " - " + quest.questType);
											global::UnityEngine.Object.Destroy(objectReal.questObjectMarker.gameObject);
											break;
										}
										break;
									}
									else
									{
										num17++;
									}
								}
							}
							if (this.gc.playerAgent.inventory.HasItem(quest.questTargetName1))
							{
								this.SetQuestProgress(quest, "Completed");
								quest.tookRetrieveTarget = true;
								quest.player = this.gc.playerAgent;
								if (quest.questGiver == null)
								{
									this.StartCompletedCoroutine(quest);
								}
							}
							else if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
							{
								this.SetQuestProgress(quest, "Accepted");
							}
							else if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
							{
								bool flag7 = false;
								for (int num18 = 0; num18 < this.gc.playerAgentList.Count; num18++)
								{
									if (this.gc.playerAgentList[num18].inventory.HasItem(quest.questTargetName1))
									{
										this.SetQuestProgress(quest, "Completed");
										quest.tookRetrieveTarget = true;
										quest.player = this.gc.playerAgentList[num18];
										if (quest.questGiver == null)
										{
											this.StartCompletedCoroutine(quest);
										}
										flag7 = true;
										break;
									}
								}
								if (!flag7)
								{
									this.SetQuestProgress(quest, "Accepted");
									for (int num19 = 0; num19 < this.gc.itemList.Count; num19++)
									{
										Item item4 = this.gc.itemList[num19];
										if (item4.invItem.invItemName == quest.questTargetName1 && item4.questObjectMarker == null)
										{
											this.CreateQuestMarker(item4, quest, "QuestTarget");
											break;
										}
									}
								}
							}
						}
					}
					else if (num != 915147270U)
					{
						if (num != 1172247267U)
						{
							if (num == 1230354862U)
							{
								if (questType == "Deliver")
								{
									if (quest.player.inventory.HasItem(quest.questTargetName1) && Vector2.Distance(quest.player.transform.position, quest.questEnder.transform.position) < this.loadLevel.halfChunkSize)
									{
										this.SetQuestProgress(quest, "Completed");
									}
									else
									{
										this.SetQuestProgress(quest, "Accepted");
										for (int num20 = 0; num20 < this.gc.itemList.Count; num20++)
										{
											Item item5 = this.gc.itemList[num20];
											if (item5.invItem.invItemName == quest.questTargetName1 && item5.questObjectMarker == null)
											{
												this.CreateQuestMarker(item5, quest, "QuestTarget");
												break;
											}
										}
									}
								}
							}
						}
						else if (questType == "RoughUp")
						{
							Agent agent = (Agent)quest.questTarget1;
							if (agent.brain.Goals.Count > 0 && agent.brain.Goals[0].goalName == "Flee")
							{
								quest.player = this.gc.playerAgent;
								if (agent.lastHitByAgent != null)
								{
									for (int num21 = 0; num21 < this.gc.playerAgentList.Count; num21++)
									{
										if (agent.lastHitByAgent == this.gc.playerAgentList[num21])
										{
											quest.player = this.gc.playerAgentList[num21];
										}
									}
								}
								this.SetQuestProgress(quest, "Completed");
							}
							if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting)
							{
								this.SetQuestProgress(quest, "Failed");
								this.StartFailedCoroutine(quest);
							}
						}
					}
					else if (questType == "RetrieveDontKill")
					{
						Agent agent = (Agent)quest.questTarget2;
						ObjectReal objectReal = (ObjectReal)quest.questTarget1;
						if (quest.triggerPoint == 0 && !this.gc.objectRealList.Contains(objectReal))
						{
							quest.triggerPoint = 1;
							for (int num22 = 0; num22 < this.gc.itemList.Count; num22++)
							{
								Item item6 = this.gc.itemList[num22];
								if (item6.invItem.invItemName == quest.questTargetName1)
								{
									this.CreateQuestMarker(item6, quest, "QuestTarget");
									break;
								}
							}
						}
						if (!agent.dead || agent.teleporting || (agent.resurrect && !agent.zombified))
						{
							if (this.gc.playerAgent.inventory.HasItem(quest.questTargetName1))
							{
								this.SetQuestProgress(quest, "Completed");
								quest.tookRetrieveTarget = true;
								quest.player = this.gc.playerAgent;
							}
							else if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
							{
								this.SetQuestProgress(quest, "Accepted");
							}
							else if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
							{
								bool flag8 = false;
								for (int num23 = 0; num23 < this.gc.playerAgentList.Count; num23++)
								{
									if (this.gc.playerAgentList[num23].inventory.HasItem(quest.questTargetName1))
									{
										this.SetQuestProgress(quest, "Completed");
										quest.tookRetrieveTarget = true;
										quest.player = this.gc.playerAgentList[num23];
										flag8 = true;
										break;
									}
								}
								if (!flag8)
								{
									this.SetQuestProgress(quest, "Accepted");
									for (int num24 = 0; num24 < this.gc.itemList.Count; num24++)
									{
										Item item7 = this.gc.itemList[num24];
										if (item7.invItem.invItemName == quest.questTargetName1 && item7.questObjectMarker == null)
										{
											this.CreateQuestMarker(item7, quest, "QuestTarget");
											break;
										}
									}
								}
							}
						}
						else
						{
							this.SetQuestProgress(quest, "Failed");
							this.StartFailedCoroutine(quest);
						}
					}
				}
				else if (num <= 2624426747U)
				{
					if (num <= 1593263083U)
					{
						if (num != 1299621093U)
						{
							if (num == 1593263083U)
							{
								if (questType == "MayorQuest")
								{
									Agent agent = (Agent)quest.questTarget1;
									bool flag9 = false;
									if (agent.inventory.equippedArmorHead != null && agent.inventory.equippedArmorHead.invItemName == "MayorHat")
									{
										flag9 = true;
									}
									if ((agent.dead || !flag9) && (!agent.resurrect || agent.zombified) && !agent.teleporting && quest.triggerPoint == 0)
									{
										quest.triggerPoint = 1;
										bool flag10 = false;
										for (int num25 = 0; num25 < this.gc.itemList.Count; num25++)
										{
											Item item8 = this.gc.itemList[num25];
											if (item8.invItem.invItemName == quest.questTargetName1 && !this.gc.cinematic)
											{
												this.CreateQuestMarker(item8, quest, "QuestTarget");
												flag10 = true;
												break;
											}
										}
										if (!flag10)
										{
											bool flag11 = true;
											for (int num26 = 0; num26 < this.gc.playerAgentList.Count; num26++)
											{
												if (this.gc.playerAgentList[num26].inventory.HasItem(quest.questTargetName1))
												{
													flag11 = false;
												}
											}
											if (flag11 && this.gc.multiplayerMode && quest.lostItemBuffer < 3f)
											{
												flag11 = false;
												quest.lostItemBuffer += Time.deltaTime;
												if (quest.lostItemBuffer > 3f)
												{
													flag11 = true;
												}
												else if (agent.fellInHole)
												{
													quest.triggerPoint = 0;
												}
											}
											if (flag11)
											{
												this.SetQuestProgress(quest, "Failed", "FailLostItem");
												this.StartFailedCoroutine(quest);
											}
										}
										if (agent.questObjectMarker != null)
										{
											string text4 = "Destroy QuestMarker for: ";
											Agent agent5 = agent;
											Debug.Log(text4 + ((agent5 != null) ? agent5.ToString() : null) + " - " + quest.questType);
											global::UnityEngine.Object.Destroy(agent.questObjectMarker.gameObject);
										}
									}
									else if (this.gc.playerAgent.inventory.HasItem(quest.questTargetName1) && quest.triggerPoint < 2)
									{
										quest.triggerPoint = 2;
										ObjectReal objectReal8 = null;
										for (int num27 = 0; num27 < this.gc.objectRealList.Count; num27++)
										{
											if (this.gc.objectRealList[num27].objectName == "Podium")
											{
												objectReal8 = this.gc.objectRealList[num27];
												break;
											}
										}
										if (objectReal8 != null && !this.gc.cinematic)
										{
											this.CreateQuestMarker(objectReal8, quest, "QuestTarget");
										}
										if (this.gc.serverPlayer && this.gc.multiplayerMode)
										{
											this.gc.playerAgent.objectMult.CallRpcUpdateQuest("CreatePodium");
										}
									}
									else if (quest.questStatusCode != questStatusType.Failed)
									{
										if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
										{
											this.SetQuestProgress(quest, "Accepted");
										}
										else if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
										{
											bool flag12 = false;
											int num28 = 0;
											while (num28 < this.gc.playerAgentList.Count)
											{
												if (this.gc.playerAgentList[num28].inventory.HasItem(quest.questTargetName1) && quest.triggerPoint < 2)
												{
													quest.triggerPoint = 2;
													ObjectReal objectReal9 = null;
													for (int num29 = 0; num29 < this.gc.objectRealList.Count; num29++)
													{
														if (this.gc.objectRealList[num29].objectName == "Podium")
														{
															objectReal9 = this.gc.objectRealList[num29];
															break;
														}
													}
													if (objectReal9 != null && !this.gc.cinematic)
													{
														this.CreateQuestMarker(objectReal9, quest, "QuestTarget");
													}
													if (this.gc.serverPlayer && this.gc.multiplayerMode)
													{
														this.gc.playerAgent.objectMult.CallRpcUpdateQuest("CreatePodium");
														break;
													}
													break;
												}
												else
												{
													num28++;
												}
											}
											if (!flag12)
											{
												this.SetQuestProgress(quest, "Accepted");
												for (int num30 = 0; num30 < this.gc.itemList.Count; num30++)
												{
													Item item9 = this.gc.itemList[num30];
													if (item9.invItem.invItemName == quest.questTargetName1 && item9.questObjectMarker == null && !this.gc.cinematic)
													{
														this.CreateQuestMarker(item9, quest, "QuestTarget");
														break;
													}
												}
											}
										}
									}
									if (this.gc.ending.endingState != 0 && quest.triggerPoint != 3)
									{
										quest.triggerPoint = 3;
										ObjectReal objectReal10 = null;
										for (int num31 = 0; num31 < this.gc.objectRealList.Count; num31++)
										{
											if (this.gc.objectRealList[num31].objectName == "Podium")
											{
												objectReal10 = this.gc.objectRealList[num31];
												break;
											}
										}
										if (objectReal10 != null && objectReal10.questObjectMarker != null)
										{
											string text5 = "Destroy QuestMarker for: ";
											ObjectReal objectReal11 = objectReal10;
											Debug.Log(text5 + ((objectReal11 != null) ? objectReal11.ToString() : null) + " - " + quest.questType);
											global::UnityEngine.Object.Destroy(objectReal10.questObjectMarker.gameObject);
										}
										if (this.gc.serverPlayer && this.gc.multiplayerMode)
										{
											this.gc.playerAgent.objectMult.CallRpcUpdateQuest("DestroyPodium");
										}
									}
								}
							}
						}
						else if (questType == "Destroy")
						{
							if (!quest.createdLists)
							{
								for (int num32 = 0; num32 < this.gc.objectRealList.Count; num32++)
								{
									if (this.gc.objectRealList[num32] == quest.questTarget1)
									{
										quest.questObjectList.Add(this.gc.objectRealList[num32]);
									}
								}
								quest.createdLists = true;
							}
							ObjectReal objectReal = (ObjectReal)quest.questTarget1;
							bool flag13 = false;
							int num33 = 0;
							if (num33 < quest.questObjectList.Count)
							{
								this.SetQuestProgress(quest, "Accepted");
								flag13 = true;
							}
							if (!flag13)
							{
								this.SetQuestProgress(quest, "Completed");
								if (objectReal.lastHitByAgent != null)
								{
									for (int num34 = 0; num34 < this.gc.playerAgentList.Count; num34++)
									{
										if (objectReal.lastHitByAgent == this.gc.playerAgentList[num34])
										{
											quest.player = this.gc.playerAgentList[num34];
										}
									}
								}
								if (quest.questGiver == null)
								{
									this.StartCompletedCoroutine(quest);
								}
							}
						}
					}
					else if (num != 1758578471U)
					{
						if (num != 1968442976U)
						{
							if (num == 2624426747U)
							{
								if (questType == "GiveStatusEffect")
								{
									Agent agent = (Agent)quest.questTarget1;
									if (agent.statusEffects.hasStatusEffect(quest.questTargetName1))
									{
										this.SetQuestProgress(quest, "Completed");
										quest.player = this.gc.playerAgent;
										if (agent.lastHitByAgent != null)
										{
											for (int num35 = 0; num35 < this.gc.playerAgentList.Count; num35++)
											{
												if (agent.lastHitByAgent == this.gc.playerAgentList[num35])
												{
													quest.player = this.gc.playerAgentList[num35];
												}
											}
										}
										if (quest.questGiver == null)
										{
											this.StartCompletedCoroutine(quest);
										}
									}
									if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting && quest.questStatusCode != questStatusType.Completed)
									{
										this.SetQuestProgress(quest, "Failed");
										this.StartFailedCoroutine(quest);
									}
								}
							}
						}
						else if (questType == "KillAll")
						{
							Agent agent = (Agent)quest.questTarget1;
							bool flag4 = false;
							int num36;
							if (agent.ownerID == 0)
							{
								num36 = agent.initialOwnerID;
							}
							else
							{
								num36 = agent.ownerID;
							}
							for (int num37 = 0; num37 < this.gc.agentList.Count; num37++)
							{
								Agent agent6 = this.gc.agentList[num37];
								if (((!agent6.zombified && agent6.initialStartingChunk != 0 && agent6.initialOwnerID != 0 && quest.chunkTarget == agent6.initialStartingChunk && agent6.initialOwnerID == num36) || (!agent6.zombified && agent6.startingChunk != 0 && agent6.ownerID != 0 && quest.chunkTarget == agent6.startingChunk && agent6.ownerID == num36) || (agent6.zombified && agent6.initialStartingChunk != 0 && agent6.initialOwnerID != 0 && quest.chunkTarget == agent6.initialStartingChunk && agent6.initialOwnerID == num36) || (agent6.zombified && agent6.startingChunk != 0 && agent6.ownerID != 0 && quest.chunkTarget == agent6.startingChunk && agent6.ownerID == num36)) && agent6.agentName != "Bouncer" && agent6.agentName != "Guard" && agent6.agentName != "Guard2" && !agent6.ghost)
								{
									if ((agent6.dead && (!agent6.resurrect || agent6.zombified) && !agent6.teleporting) || agent6.zombified)
									{
										if (agent6.questTrigger == 0 && agent6.questObjectMarker != null)
										{
											agent6.questTrigger = 1;
											string text6 = "Destroy QuestMarker for: ";
											Agent agent7 = agent6;
											Debug.Log(text6 + ((agent7 != null) ? agent7.ToString() : null) + " - " + quest.questType);
											global::UnityEngine.Object.Destroy(agent6.questObjectMarker.gameObject);
										}
									}
									else
									{
										flag4 = true;
									}
								}
							}
							if (!flag4)
							{
								this.SetQuestProgress(quest, "Completed");
								this.doPlayerTally(quest);
								if (quest.questGiver == null)
								{
									this.StartCompletedCoroutine(quest);
								}
							}
						}
					}
					else if (questType == "FindBombs")
					{
						ObjectReal objectReal = (ObjectReal)quest.questTarget1;
						ObjectReal objectReal12 = (ObjectReal)quest.questTarget2;
						ObjectReal objectReal13 = (ObjectReal)quest.questTarget3;
						if (!quest.createdLists)
						{
							quest.questObjectList.Add(objectReal);
							quest.questObjectList.Add(objectReal12);
							quest.questObjectList.Add(objectReal13);
							quest.createdLists = true;
						}
						int[] array = new int[10];
						bool flag14 = false;
						bool flag15 = false;
						bool flag16 = false;
						for (int num38 = 0; num38 < quest.questObjectList.Count; num38++)
						{
							ObjectReal objectReal14 = quest.questObjectList[num38];
							if (objectReal14.objectRealID == objectReal.objectRealID)
							{
								flag14 = true;
							}
							if (objectReal14.objectRealID == objectReal12.objectRealID)
							{
								flag15 = true;
							}
							if (objectReal14.objectRealID == objectReal13.objectRealID)
							{
								flag16 = true;
							}
						}
						if (quest.triggerPoint == 0 && objectReal != null && (!flag14 || !objectReal.objectInvDatabase.HasItem(quest.questTargetName1)))
						{
							quest.triggerPoint = 1;
							quest.targetItem.invItemCount--;
							if (flag14)
							{
								string text7 = "Destroy QuestMarker for: ";
								ObjectReal objectReal15 = objectReal;
								Debug.Log(text7 + ((objectReal15 != null) ? objectReal15.ToString() : null) + " - " + quest.questType);
								global::UnityEngine.Object.Destroy(objectReal.questObjectMarker.gameObject);
								objectReal.usedObject = true;
							}
							for (int num39 = 0; num39 < this.gc.itemList.Count; num39++)
							{
								Item item10 = this.gc.itemList[num39];
								if (item10.invItem.invItemName == quest.questTargetName1)
								{
									this.CreateQuestMarker(item10, quest, "QuestTarget");
									break;
								}
							}
						}
						if (quest.triggerPoint2 == 0 && objectReal12 != null && (!flag15 || !objectReal12.objectInvDatabase.HasItem(quest.questTargetName2)))
						{
							quest.triggerPoint2 = 1;
							quest.targetItem.invItemCount--;
							if (flag15)
							{
								string text8 = "Destroy QuestMarker for: ";
								ObjectReal objectReal16 = objectReal;
								Debug.Log(text8 + ((objectReal16 != null) ? objectReal16.ToString() : null) + " - " + quest.questType);
								global::UnityEngine.Object.Destroy(objectReal12.questObjectMarker.gameObject);
								objectReal12.usedObject = true;
							}
							for (int num40 = 0; num40 < this.gc.itemList.Count; num40++)
							{
								Item item11 = this.gc.itemList[num40];
								if (item11.invItem.invItemName == quest.questTargetName2)
								{
									this.CreateQuestMarker(item11, quest, "QuestTarget");
									break;
								}
							}
						}
						if (quest.triggerPoint3 == 0 && objectReal13 != null && (!flag16 || !objectReal13.objectInvDatabase.HasItem(quest.questTargetName3)))
						{
							quest.triggerPoint3 = 1;
							quest.targetItem.invItemCount--;
							if (flag16)
							{
								string text9 = "Destroy QuestMarker for: ";
								ObjectReal objectReal17 = objectReal13;
								Debug.Log(text9 + ((objectReal17 != null) ? objectReal17.ToString() : null) + " - " + quest.questType);
								global::UnityEngine.Object.Destroy(objectReal13.questObjectMarker.gameObject);
								objectReal13.usedObject = true;
							}
							for (int num41 = 0; num41 < this.gc.itemList.Count; num41++)
							{
								Item item12 = this.gc.itemList[num41];
								if (item12.invItem.invItemName == quest.questTargetName3)
								{
									this.CreateQuestMarker(item12, quest, "QuestTarget");
									break;
								}
							}
						}
						bool flag17 = false;
						if (objectReal != null && objectReal.objectInvDatabase.HasItem(quest.questTargetName1))
						{
							flag17 = true;
						}
						if (!flag17)
						{
							if (objectReal12 != null && objectReal12.objectInvDatabase.HasItem(quest.questTargetName2))
							{
								flag17 = true;
							}
							if (!flag17)
							{
								if (objectReal13 != null && objectReal13.objectInvDatabase.HasItem(quest.questTargetName3))
								{
									flag17 = true;
								}
								if (!flag17)
								{
									for (int num42 = 0; num42 < this.gc.itemList.Count; num42++)
									{
										Item item13 = this.gc.itemList[num42];
										if (item13.itemName == quest.questTargetName1 || item13.itemName == quest.questTargetName2 || item13.itemName == quest.questTargetName3)
										{
											flag17 = true;
										}
									}
								}
							}
						}
						if (!flag17)
						{
							this.SetQuestProgress(quest, "Completed");
							quest.tookRetrieveTarget = true;
							int num43 = 0;
							for (int num44 = 0; num44 < this.gc.playerAgentList.Count; num44++)
							{
								if (array[num44] >= num43)
								{
									quest.player = this.gc.playerAgentList[num44];
									num43 = array[num44];
								}
							}
							if (quest.questGiver == null)
							{
								this.StartCompletedCoroutine(quest);
							}
						}
						else
						{
							this.SetQuestProgress(quest, "Accepted");
						}
					}
				}
				else if (num <= 3558474965U)
				{
					if (num != 3145842578U)
					{
						if (num == 3558474965U)
						{
							if (questType == "Escort")
							{
								Agent agent = (Agent)quest.questTarget1;
								if (quest.questGiver != null)
								{
									if (Vector2.Distance(agent.transform.position, quest.questEnder.transform.position) < this.loadLevel.halfChunkSize && agent.prisoner == quest.questEnder.prisoner)
									{
										this.SetQuestProgress(quest, "Completed");
										this.doPlayerTally(quest);
										if (quest.questGiver == null)
										{
											this.StartCompletedCoroutine(quest);
										}
									}
									else
									{
										this.SetQuestProgress(quest, "Accepted");
									}
								}
								else if (!agent.wantsToExit)
								{
									if (quest.extraVar == 0)
									{
										if (Vector2.Distance(agent.transform.position, this.gc.startingPoint.tr.position) < this.loadLevel.halfChunkSize)
										{
											agent.wantsToExit = true;
										}
									}
									else if (Vector2.Distance(agent.transform.position, this.gc.exitPoint.tr.position) < this.loadLevel.halfChunkSize)
									{
										agent.wantsToExit = true;
									}
								}
								else if (agent.reachedExit)
								{
									this.SetQuestProgress(quest, "Completed");
									this.doPlayerTally(quest);
									if (quest.questGiver == null)
									{
										this.StartCompletedCoroutine(quest);
									}
								}
								else
								{
									this.SetQuestProgress(quest, "Accepted");
								}
								if (agent.hasEmployer && !quest.tookRetrieveTarget && quest.questStatusCode == questStatusType.Accepted)
								{
									Agent agent8 = this.gc.playerAgent;
									if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
									{
										agent8 = this.gc.playerAgent;
									}
									else
									{
										agent8 = agent.employer;
									}
									if (agent8.isPlayer > 0)
									{
										quest.playerTally[agent8.isPlayer - 1]++;
									}
									quest.tookRetrieveTarget = true;
									if (quest.questGiver == null)
									{
										if (quest.extraVar == 0)
										{
											agent.SayDialogue("RescueStart", true);
										}
										else
										{
											agent.SayDialogue("RescueStart2", true);
										}
									}
									else
									{
										agent.SayDialogue("RescueToAgent", true);
									}
									if (quest.questGiver == null)
									{
										if (quest.extraVar == 0)
										{
											this.CreateQuestMarker(this.gc.elevatorDown, quest, "QuestTarget");
										}
										else
										{
											this.CreateQuestMarker(this.gc.elevatorUp, quest, "QuestTarget");
										}
									}
									else
									{
										this.CreateQuestMarker(quest.questGiver, quest, "QuestTarget");
									}
									if (quest.questGiver == null)
									{
										if (quest.extraVar == 0)
										{
											agent.questObjectMarker.questMarkerText.SetText("RescueMarker2");
										}
										else
										{
											agent.questObjectMarker.questMarkerText.SetText("RescueMarker4");
										}
									}
									else
									{
										agent.questObjectMarker.questMarkerText.SetText("RescueMarker3");
									}
								}
								if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting && !agent.reachedExit)
								{
									this.SetQuestProgress(quest, "Failed", "FailKilledEscort");
									this.StartFailedCoroutine(quest);
								}
								bool flag6 = false;
								for (int num45 = 0; num45 < this.gc.playerAgentList.Count; num45++)
								{
									if (agent.relationships.GetRelCode(this.gc.playerAgentList[num45]) != relStatus.Hostile)
									{
										flag6 = true;
										break;
									}
									if (this.gc.playerAgentList[num45].statusEffects.recentlyPossessed)
									{
										agent.relationships.SetRel(this.gc.playerAgentList[num45], "Neutral");
										agent.relationships.SetRelHate(this.gc.playerAgentList[num45], 0);
										flag6 = true;
									}
								}
								if (!flag6)
								{
									this.SetQuestProgress(quest, "Failed", "FailEscortHatesYou");
									this.StartFailedCoroutine(quest);
								}
							}
						}
					}
					else if (questType == "FreeSlave")
					{
						Agent agent = (Agent)quest.questTarget1;
						bool flag6 = false;
						if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting)
						{
							this.SetQuestProgress(quest, "Failed", "FailKilledSlave");
							this.StartFailedCoroutine(quest);
						}
						else if (agent.slaveOwners.Count == 0 && agent.hasFormerSlaveOwner)
						{
							this.SetQuestProgress(quest, "Completed");
							if (agent.formerSlaveOwner.isPlayer == 0)
							{
								if (agent.formerSlaveOwner.lastHitByAgent != null)
								{
									for (int num46 = 0; num46 < this.gc.playerAgentList.Count; num46++)
									{
										if (agent.formerSlaveOwner.lastHitByAgent == this.gc.playerAgentList[num46])
										{
											quest.player = this.gc.playerAgentList[num46];
										}
									}
								}
							}
							else
							{
								for (int num47 = 0; num47 < this.gc.playerAgentList.Count; num47++)
								{
									if (agent.formerSlaveOwner == this.gc.playerAgentList[num47])
									{
										quest.player = this.gc.playerAgentList[num47];
									}
								}
							}
							if (quest.questGiver == null)
							{
								this.StartCompletedCoroutine(quest);
							}
						}
						else
						{
							for (int num48 = 0; num48 < this.gc.playerAgentList.Count; num48++)
							{
								if (agent.relationships.GetRelCode(this.gc.playerAgentList[num48]) == relStatus.Hostile)
								{
									if (this.gc.playerAgentList[num48].statusEffects.recentlyPossessed)
									{
										agent.relationships.SetRel(this.gc.playerAgentList[num48], "Neutral");
										agent.relationships.SetRelHate(this.gc.playerAgentList[num48], 0);
										flag6 = true;
									}
									else
									{
										this.SetQuestProgress(quest, "Failed", "FailSlaveHatesYou");
										this.StartFailedCoroutine(quest);
									}
								}
								else
								{
									flag6 = true;
								}
							}
							if (!flag6)
							{
								this.SetQuestProgress(quest, "Failed", "FailSlaveHatesYou");
								this.StartFailedCoroutine(quest);
							}
						}
					}
				}
				else if (num != 3858897898U)
				{
					if (num != 3859108611U)
					{
						if (num == 3907636557U)
						{
							if (questType == "PrisonBreak")
							{
								if (!quest.createdLists)
								{
									for (int num49 = 0; num49 < this.gc.agentList.Count; num49++)
									{
										Agent agent9 = this.gc.agentList[num49];
										if (quest.chunkTarget == agent9.startingChunk && agent9.ownerID == 0)
										{
											quest.questAgentList.Add(this.gc.agentList[num49]);
										}
									}
									quest.createdLists = true;
								}
								bool flag4 = false;
								bool flag18 = false;
								for (int num50 = 0; num50 < quest.questAgentList.Count; num50++)
								{
									Agent agent10 = quest.questAgentList[num50];
									if (agent10.dead && !agent10.resurrect && !agent10.teleporting && agent10.questTrigger == 0 && (agent10.prisoner > 0 || agent10.prisonEscape > 0) && agent10.questObjectMarker != null)
									{
										agent10.questTrigger = 1;
										string text10 = "Destroy QuestMarker for: ";
										Agent agent11 = agent10;
										Debug.Log(text10 + ((agent11 != null) ? agent11.ToString() : null) + " - " + quest.questType);
										global::UnityEngine.Object.Destroy(agent10.questObjectMarker.gameObject);
										if (!agent10.dead)
										{
											agent10.SpawnNewMapMarker();
										}
									}
									if ((!agent10.dead || agent10.resurrect || agent10.teleporting || agent10.prisoner <= 0) && (agent10.prisoner > 0 || agent10.prisonEscape > 0) && agent10.ownerID == 0)
									{
										flag18 = true;
									}
									if (agent10.prisoner > 0 && (!agent10.dead || agent10.teleporting || agent10.resurrect) && agent10.ownerID == 0)
									{
										flag4 = true;
									}
									else if (agent10.questTrigger == 0 && (!agent10.dead || agent10.teleporting || agent10.resurrect))
									{
										agent10.questTrigger = 1;
										if (agent10.questObjectMarker != null)
										{
											string text11 = "Destroy QuestMarker for: ";
											Agent agent12 = agent10;
											Debug.Log(text11 + ((agent12 != null) ? agent12.ToString() : null) + " - " + quest.questType);
											global::UnityEngine.Object.Destroy(agent10.questObjectMarker.gameObject);
										}
										if (!agent10.dead)
										{
											agent10.SpawnNewMapMarker();
										}
										if (Door.freerAgent != null && Door.freerAgent.isPlayer > 0)
										{
											quest.playerTally[Door.freerAgent.isPlayer - 1]++;
										}
									}
								}
								if (!flag18)
								{
									this.SetQuestProgress(quest, "Failed", "FailKilledAllPrisoners");
									this.StartFailedCoroutine(quest);
								}
								else if (flag4)
								{
									this.SetQuestProgress(quest, "Accepted");
								}
								else
								{
									this.doPlayerTally(quest);
									this.SetQuestProgress(quest, "Completed");
									if (quest.questGiver == null)
									{
										this.StartCompletedCoroutine(quest);
									}
								}
							}
						}
					}
					else if (questType == "UseObject")
					{
						ObjectReal objectReal = (ObjectReal)quest.questTarget1;
						if (!quest.createdLists)
						{
							for (int num51 = 0; num51 < this.gc.objectRealList.Count; num51++)
							{
								if (this.gc.objectRealList[num51].objectRealID == objectReal.objectRealID)
								{
									quest.questObjectList.Add(this.gc.objectRealList[num51]);
								}
							}
							quest.createdLists = true;
						}
						for (int num52 = 0; num52 < quest.questObjectList.Count; num52++)
						{
							if (!objectReal.usedObject)
							{
								this.SetQuestProgress(quest, "Completed");
								quest.player = objectReal.usedQuestObject;
								if (quest.questGiver == null)
								{
									this.StartCompletedCoroutine(quest);
								}
							}
							else
							{
								this.SetQuestProgress(quest, "Accepted");
							}
						}
					}
				}
				else if (questType == "KillAndRetrieve")
				{
					Agent agent = (Agent)quest.questTarget1;
					if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting && quest.triggerPoint == 0)
					{
						quest.triggerPoint = 1;
						bool flag19 = false;
						for (int num53 = 0; num53 < this.gc.itemList.Count; num53++)
						{
							Item item14 = this.gc.itemList[num53];
							if (item14.invItem.invItemName == quest.questTargetName1)
							{
								this.CreateQuestMarker(item14, quest, "QuestTarget");
								flag19 = true;
								break;
							}
						}
						if (!flag19)
						{
							bool flag20 = true;
							for (int num54 = 0; num54 < this.gc.playerAgentList.Count; num54++)
							{
								if (this.gc.playerAgentList[num54].inventory.HasItem(quest.questTargetName1))
								{
									flag20 = false;
									quest.triggerPoint = 0;
								}
							}
							if (flag20 && this.gc.multiplayerMode && quest.lostItemBuffer < 3f)
							{
								flag20 = false;
								quest.lostItemBuffer += Time.deltaTime;
								if (quest.lostItemBuffer > 3f)
								{
									flag20 = true;
								}
								else
								{
									quest.triggerPoint = 0;
								}
							}
							if (flag20)
							{
								this.SetQuestProgress(quest, "Failed", "FailLostItem");
								this.StartFailedCoroutine(quest);
							}
						}
						if (agent.questObjectMarker != null)
						{
							string text12 = "Destroy QuestMarker for: ";
							Agent agent13 = agent;
							Debug.Log(text12 + ((agent13 != null) ? agent13.ToString() : null) + " - " + quest.questType);
							global::UnityEngine.Object.Destroy(agent.questObjectMarker.gameObject);
						}
					}
					else if (this.gc.playerAgent.inventory.HasItem(quest.questTargetName1))
					{
						this.SetQuestProgress(quest, "Completed");
						quest.tookRetrieveTarget = true;
						quest.player = this.gc.playerAgent;
						if (quest.questGiver == null)
						{
							this.StartCompletedCoroutine(quest);
						}
					}
					else if (quest.questStatusCode != questStatusType.Failed)
					{
						if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
						{
							this.SetQuestProgress(quest, "Accepted");
						}
						else if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
						{
							bool flag21 = false;
							for (int num55 = 0; num55 < this.gc.playerAgentList.Count; num55++)
							{
								if (this.gc.playerAgentList[num55].inventory.HasItem(quest.questTargetName1))
								{
									this.SetQuestProgress(quest, "Completed");
									quest.tookRetrieveTarget = true;
									quest.player = this.gc.playerAgentList[num55];
									if (quest.questGiver == null)
									{
										this.StartCompletedCoroutine(quest);
									}
									flag21 = true;
									break;
								}
							}
							if (!flag21)
							{
								this.SetQuestProgress(quest, "Accepted");
								for (int num56 = 0; num56 < this.gc.itemList.Count; num56++)
								{
									Item item15 = this.gc.itemList[num56];
									if (item15.invItem.invItemName == quest.questTargetName1 && item15.questObjectMarker == null)
									{
										this.CreateQuestMarker(item15, quest, "QuestTarget");
										break;
									}
								}
							}
						}
					}
				}
			}
			if (quest.hasQuestGiver)
			{
				if (quest.questEnder.dead && (!quest.questEnder.resurrect || quest.questEnder.zombified) && !quest.questEnder.teleporting)
				{
					this.SetQuestProgress(quest, "Failed", "FailKilledQuestGiver");
					this.StartFailedCoroutine(quest);
				}
				if (quest.questGiver.dead && (!quest.questGiver.resurrect || quest.questGiver.zombified) && !quest.questGiver.teleporting && quest.questStatusCode == questStatusType.NotAccepted)
				{
					this.SetQuestProgress(quest, "Failed", "FailKilledQuestGiver");
					this.StartFailedCoroutine(quest);
				}
				List<Agent> playerAgentList = this.gc.playerAgentList;
				bool flag22 = false;
				for (int num57 = 0; num57 < playerAgentList.Count; num57++)
				{
					Relationship relationship = quest.questGiver.relationships.RelList2[playerAgentList[num57].agentID];
					if (relationship.relTypeCode != relStatus.Hostile && (relationship.relTypeCode != relStatus.Annoyed || relationship.relStrikes <= 1))
					{
						flag22 = true;
						break;
					}
					if (playerAgentList[num57].statusEffects.recentlyPossessed)
					{
						quest.questGiver.relationships.SetRel(playerAgentList[num57], "Neutral");
						quest.questGiver.relationships.SetRelHate(playerAgentList[num57], 0);
						flag22 = true;
					}
				}
				if (!flag22)
				{
					this.SetQuestProgress(quest, "Failed", "FailQuestGiverHatesYou");
					this.StartFailedCoroutine(quest);
				}
			}
		}
	}

	public void StartCompletedCoroutine(Quest quest)
	{
		base.StartCoroutine(this.QuestUpdateBig(quest, "Completed"));
	}

	public void StartFailedCoroutine(Quest quest)
	{
		if (quest != null)
		{
			Debug.Log("StartFailedCoroutine " + ((quest != null) ? quest.ToString() : null) + " - " + quest.questType);
		}
		base.StartCoroutine(this.QuestUpdateBig(quest, "Failed"));
	}

	public IEnumerator QuestUpdateBig(Quest quest, string status)
	{
		yield return null;
		if (!this.gc.mainGUI.questNotification.gameIsOver && this.mainQuestList.Contains(quest) && !this.gc.loadLevel.restartingGame && this.gc.levelType != "HomeBase")
		{
			if (status == "Completed")
			{
				this.CompleteQuest(quest.player, quest);
			}
			else if (status == "Failed" && quest.failureReason != "" && quest.failureReason != null)
			{
				if (quest.wasAccepted)
				{
					if (this.gc.loadLevel.LevelContainsMayor())
					{
						this.gc.ending.enabled = true;
						this.gc.ending.StartCinematics2(this.gc.playerAgent);
					}
					else
					{
						base.StartCoroutine(this.gc.mainGUI.questNotification.MissionFailed(quest.failureReason, quest));
					}
				}
				this.RemoveQuest(quest.player, quest);
			}
		}
		yield break;
	}

	public string setQuestInfo(string agentName, string questType)
	{
		string text = "";
		if (agentName != null)
		{
			if (!(agentName == "DrugDealer"))
			{
				if (!(agentName == "Gangbanger"))
				{
					if (!(agentName == "GangbangerB"))
					{
						if (agentName == "Shopkeeper")
						{
							if (questType != null)
							{
								uint num = <PrivateImplementationDetails>.ComputeStringHash(questType);
								if (num <= 1230354862U)
								{
									if (num <= 737074361U)
									{
										if (num != 321077238U)
										{
											if (num != 637477804U)
											{
												if (num == 737074361U)
												{
													if (questType == "Kill")
													{
														text = this.gc.Choose<string>("Shopkeeper", "Hooligans", Array.Empty<string>());
													}
												}
											}
											else if (questType == "Rescue")
											{
												text = "Prostitute";
											}
										}
										else if (questType == "DestroyAndRetrieve")
										{
											text = "TrashCan";
										}
									}
									else if (num != 915147270U)
									{
										if (num != 1172247267U)
										{
											if (num == 1230354862U)
											{
												if (questType == "Deliver")
												{
													text = "Shopkeeper";
												}
											}
										}
										else if (questType == "RoughUp")
										{
											text = "Hooligans";
										}
									}
									else if (questType == "RetrieveDontKill")
									{
										text = "Shopkeeper";
									}
								}
								else if (num <= 3145842578U)
								{
									if (num != 1299621093U)
									{
										if (num != 2624426747U)
										{
											if (num == 3145842578U)
											{
												if (questType == "FreeSlave")
												{
													text = "Slave";
												}
											}
										}
										else if (questType == "GiveStatusEffect")
										{
											text = "Shopkeeper";
										}
									}
									else if (questType == "Destroy")
									{
										text = "TrashCan";
									}
								}
								else if (num <= 3858897898U)
								{
									if (num != 3558474965U)
									{
										if (num == 3858897898U)
										{
											if (questType == "KillAndRetrieve")
											{
												text = this.gc.Choose<string>("Shopkeeper", "Hooligans", Array.Empty<string>());
											}
										}
									}
									else if (questType == "Escort")
									{
										text = "Shopkeeper";
									}
								}
								else if (num != 3859108611U)
								{
									if (num == 3907636557U)
									{
										if (questType == "PrisonBreak")
										{
											text = "Shopkeeper";
										}
									}
								}
								else if (questType == "UseObject")
								{
									text = "Computer";
								}
							}
						}
					}
					else if (questType != null)
					{
						uint num = <PrivateImplementationDetails>.ComputeStringHash(questType);
						if (num <= 1230354862U)
						{
							if (num <= 737074361U)
							{
								if (num != 321077238U)
								{
									if (num != 637477804U)
									{
										if (num == 737074361U)
										{
											if (questType == "Kill")
											{
												text = this.gc.Choose<string>("Gangbanger", "HooligansNoGangbangers", new string[] { "BusinessOwners" });
											}
										}
									}
									else if (questType == "Rescue")
									{
										text = "GangbangerB";
									}
								}
								else if (questType == "DestroyAndRetrieve")
								{
									text = "TrashCan";
								}
							}
							else if (num != 915147270U)
							{
								if (num != 1172247267U)
								{
									if (num == 1230354862U)
									{
										if (questType == "Deliver")
										{
											text = "GangbangerB";
										}
									}
								}
								else if (questType == "RoughUp")
								{
									text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", Array.Empty<string>());
								}
							}
							else if (questType == "RetrieveDontKill")
							{
								text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", Array.Empty<string>());
							}
						}
						else if (num <= 3145842578U)
						{
							if (num != 1299621093U)
							{
								if (num != 2624426747U)
								{
									if (num == 3145842578U)
									{
										if (questType == "FreeSlave")
										{
											text = "Slave";
										}
									}
								}
								else if (questType == "GiveStatusEffect")
								{
									text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", Array.Empty<string>());
								}
							}
							else if (questType == "Destroy")
							{
								text = "TrashCan";
							}
						}
						else if (num <= 3858897898U)
						{
							if (num != 3558474965U)
							{
								if (num == 3858897898U)
								{
									if (questType == "KillAndRetrieve")
									{
										text = this.gc.Choose<string>("Gangbanger", "HooligansNoGangbangers", new string[] { "BusinessOwners" });
									}
								}
							}
							else if (questType == "Escort")
							{
								text = "GangbangerB";
							}
						}
						else if (num != 3859108611U)
						{
							if (num == 3907636557U)
							{
								if (questType == "PrisonBreak")
								{
									text = "GangbangerB";
								}
							}
						}
						else if (questType == "UseObject")
						{
							text = "Computer";
						}
					}
				}
				else if (questType != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(questType);
					if (num <= 1230354862U)
					{
						if (num <= 737074361U)
						{
							if (num != 321077238U)
							{
								if (num != 637477804U)
								{
									if (num == 737074361U)
									{
										if (questType == "Kill")
										{
											text = this.gc.Choose<string>("GangbangerB", "HooligansNoGangbangers", new string[] { "BusinessOwners" });
										}
									}
								}
								else if (questType == "Rescue")
								{
									text = "Gangbanger";
								}
							}
							else if (questType == "DestroyAndRetrieve")
							{
								text = "TrashCan";
							}
						}
						else if (num != 915147270U)
						{
							if (num != 1172247267U)
							{
								if (num == 1230354862U)
								{
									if (questType == "Deliver")
									{
										text = "Gangbanger";
									}
								}
							}
							else if (questType == "RoughUp")
							{
								text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", Array.Empty<string>());
							}
						}
						else if (questType == "RetrieveDontKill")
						{
							text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", Array.Empty<string>());
						}
					}
					else if (num <= 3145842578U)
					{
						if (num != 1299621093U)
						{
							if (num != 2624426747U)
							{
								if (num == 3145842578U)
								{
									if (questType == "FreeSlave")
									{
										text = "Slave";
									}
								}
							}
							else if (questType == "GiveStatusEffect")
							{
								text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", Array.Empty<string>());
							}
						}
						else if (questType == "Destroy")
						{
							text = "TrashCan";
						}
					}
					else if (num <= 3858897898U)
					{
						if (num != 3558474965U)
						{
							if (num == 3858897898U)
							{
								if (questType == "KillAndRetrieve")
								{
									text = this.gc.Choose<string>("GangbangerB", "HooligansNoGangbangers", new string[] { "BusinessOwners" });
								}
							}
						}
						else if (questType == "Escort")
						{
							text = "Gangbanger";
						}
					}
					else if (num != 3859108611U)
					{
						if (num == 3907636557U)
						{
							if (questType == "PrisonBreak")
							{
								text = "Gangbanger";
							}
						}
					}
					else if (questType == "UseObject")
					{
						text = "Computer";
					}
				}
			}
			else if (questType != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(questType);
				if (num <= 1230354862U)
				{
					if (num <= 737074361U)
					{
						if (num != 321077238U)
						{
							if (num != 637477804U)
							{
								if (num == 737074361U)
								{
									if (questType == "Kill")
									{
										text = this.gc.Choose<string>("DrugDealer", "Shopkeeper", new string[] { "Hooligans" });
									}
								}
							}
							else if (questType == "Rescue")
							{
								text = this.gc.Choose<string>("Prostitute", "Slave", Array.Empty<string>());
							}
						}
						else if (questType == "DestroyAndRetrieve")
						{
							text = "TrashCan";
						}
					}
					else if (num != 915147270U)
					{
						if (num != 1172247267U)
						{
							if (num == 1230354862U)
							{
								if (questType == "Deliver")
								{
									text = "Hooligans";
								}
							}
						}
						else if (questType == "RoughUp")
						{
							text = "Hooligans";
						}
					}
					else if (questType == "RetrieveDontKill")
					{
						text = "Shopkeeper";
					}
				}
				else if (num <= 3145842578U)
				{
					if (num != 1299621093U)
					{
						if (num != 2624426747U)
						{
							if (num == 3145842578U)
							{
								if (questType == "FreeSlave")
								{
									text = "Slave";
								}
							}
						}
						else if (questType == "GiveStatusEffect")
						{
							text = "Shopkeeper";
						}
					}
					else if (questType == "Destroy")
					{
						text = "TrashCan";
					}
				}
				else if (num <= 3858897898U)
				{
					if (num != 3558474965U)
					{
						if (num == 3858897898U)
						{
							if (questType == "KillAndRetrieve")
							{
								text = this.gc.Choose<string>("DrugDealer", "Shopkeeper", new string[] { "Hooligans" });
							}
						}
					}
					else if (questType == "Escort")
					{
						text = "Shopkeeper";
					}
				}
				else if (num != 3859108611U)
				{
					if (num == 3907636557U)
					{
						if (questType == "PrisonBreak")
						{
							text = this.gc.Choose<string>("DrugDealer", "Slave", Array.Empty<string>());
						}
					}
				}
				else if (questType == "UseObject")
				{
					text = "Computer";
				}
			}
		}
		if (text != null)
		{
			return text;
		}
		Debug.Log("SetQuestInfo failed on " + agentName + ", " + questType);
		return null;
	}

	public bool CanHaveBigQuest(Agent myAgent)
	{
		if (myAgent != null)
		{
			string agentName = myAgent.agentName;
			bool customShapeShifter = myAgent.statusEffects.customShapeShifter;
		}
		return !this.gc.arcadeMode && !this.gc.demoMode && !this.gc.freeVersion && !this.gc.challenges.Contains("NewCharacterEveryLevel") && !(this.gc.levelType == "HomeBase") && !(this.gc.levelType == "Tutorial") && !this.gc.loadLevel.LevelContainsMayor();
	}

	private IEnumerator InitialGuardTargetCheck()
	{
		this.guardTargetCheck = true;
		yield return new WaitForSeconds(0.2f);
		this.guardTargetCheck = false;
		yield break;
	}

	public bool CheckIfBigQuestObject(PlayfieldObject myObject)
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if ((agent.localPlayer || this.gc.serverPlayer) && (this.CanHaveBigQuest(agent) || agent.bigQuest == "Bouncer"))
			{
				string bigQuest = agent.bigQuest;
				if (bigQuest != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(bigQuest);
					if (num <= 1462935646U)
					{
						if (num <= 346169229U)
						{
							if (num <= 151230708U)
							{
								if (num != 91979255U)
								{
									if (num == 151230708U)
									{
										if (bigQuest == "Courier")
										{
											if (myObject.isAgent)
											{
												if (myObject.oma.hasCourierPackage && ((Agent)myObject).isPlayer == 0)
												{
													if (!this.bigQuestObjectList.Contains(myObject))
													{
														this.bigQuestObjectList.Add(myObject);
													}
													if (!agent.localPlayer)
													{
														myObject.noBigQuestMarker = true;
													}
													myObject.isBigQuestObject = true;
													myObject.bigQuestType = agent.bigQuest;
													myObject.showBigQuestMarker = true;
													myObject.bigQuestMarkerAlwaysSeen = true;
													agent.oma.NetworkbigQuestTarget1 = "x";
													for (int j = 0; j < this.gc.playerAgentList.Count; j++)
													{
														if (this.gc.playerAgentList[j].bigQuest == agent.bigQuest)
														{
															this.gc.playerAgentList[j].oma.NetworkbigQuestTarget1 = "x";
														}
													}
													return true;
												}
												goto IL_20AB;
											}
											else
											{
												if (myObject.objectName == "ATMMachine" && ((ATMMachine)myObject).readyForDelivery)
												{
													if (!this.bigQuestObjectList.Contains(myObject))
													{
														this.bigQuestObjectList.Add(myObject);
													}
													if (!agent.localPlayer)
													{
														myObject.noBigQuestMarker = true;
													}
													myObject.isBigQuestObject = true;
													myObject.showBigQuestMarker = true;
													myObject.bigQuestMarkerAlwaysSeen = true;
													myObject.bigQuestType = agent.bigQuest;
													return true;
												}
												goto IL_20AB;
											}
										}
									}
								}
								else if (bigQuest == "Gangbanger")
								{
									if (!(myObject.objectName == "GangbangerB"))
									{
										goto IL_20AB;
									}
									Agent agent2 = (Agent)myObject;
									if (agent2.isPlayer == 0 && !agent2.hasOptionalQuest)
									{
										if (!this.bigQuestObjectList.Contains(myObject))
										{
											this.bigQuestObjectList.Add(myObject);
										}
										if (!agent.localPlayer)
										{
											myObject.noBigQuestMarker = true;
										}
										myObject.isBigQuestObject = true;
										myObject.bigQuestType = agent.bigQuest;
										agent.oma.NetworkbigQuestTarget1 = "x";
										for (int k = 0; k < this.gc.playerAgentList.Count; k++)
										{
											if (this.gc.playerAgentList[k].bigQuest == agent.bigQuest)
											{
												this.gc.playerAgentList[k].oma.NetworkbigQuestTarget1 = "x";
											}
										}
										return true;
									}
									goto IL_20AB;
								}
							}
							else if (num != 210446469U)
							{
								if (num == 346169229U)
								{
									if (bigQuest == "Vampire")
									{
										List<Agent> list = new List<Agent>();
										bool flag = false;
										if (agent.oma.bigQuestTarget1 == "" && this.gc.serverPlayer && !this.gc.loadLevel.setSecretWerewolf)
										{
											if (!this.gc.loadLevel.LevelContainsMayor())
											{
												for (int l = 0; l < this.gc.agentList.Count; l++)
												{
													Agent agent3 = this.gc.agentList[l];
													if (agent3.isPlayer == 0 && !agent3.dead && !agent3.objectAgent && !agent3.oma.rioter && !agent3.ghost && !agent3.inhuman && !agent3.beast && !agent3.zombified && !agent3.oma.hidden && !agent3.oma.secretWerewolf && agent3.agentName != "Assassin" && agent3.agentName != "Custom" && !agent3.arsonist && !agent3.mechEmpty && !agent3.mechFilled && agent3.hasStartingChunkReal && agent3.agentName != "Vampire")
													{
														if (!agent3.QuestInvolvementFull())
														{
															list.Add(agent3);
														}
													}
													else if (agent3.oma.secretWerewolf)
													{
														if (!this.bigQuestObjectList.Contains(agent3))
														{
															this.bigQuestObjectList.Add(agent3);
														}
														if (!agent.localPlayer)
														{
															agent3.noBigQuestMarker = true;
														}
														agent3.isBigQuestObject = true;
														agent3.bigQuestType = agent.bigQuest;
														agent3.noBigQuestMarker = true;
														flag = true;
													}
												}
												if (!flag)
												{
													global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
													int num2 = global::UnityEngine.Random.Range(0, list.Count);
													Agent agent4 = list[num2];
													agent4.oma.secretWerewolf = true;
													agent.oma.NetworkbigQuestTarget1 = "x";
													if (!this.bigQuestObjectList.Contains(agent4))
													{
														this.bigQuestObjectList.Add(agent4);
													}
													if (!agent.localPlayer)
													{
														agent4.noBigQuestMarker = true;
													}
													agent4.isBigQuestObject = true;
													agent4.bigQuestType = agent.bigQuest;
													agent4.noBigQuestMarker = true;
													string text = "Secret Werewolf: ";
													Agent agent5 = agent4;
													Debug.Log(text + ((agent5 != null) ? agent5.ToString() : null));
												}
											}
											Debug.Log("Set Secret Werewolf");
											this.gc.loadLevel.setSecretWerewolf = true;
										}
										if (myObject.isAgent && ((Agent)myObject).oma.secretWerewolf)
										{
											return true;
										}
										goto IL_20AB;
									}
								}
							}
							else if (bigQuest == "Gorilla")
							{
								if (!(myObject.objectName == "Gorilla"))
								{
									goto IL_20AB;
								}
								Agent agent6 = (Agent)myObject;
								if (agent6.prisoner != 0 && agent6.isPlayer == 0 && !agent6.hasOptionalQuest)
								{
									if (!this.bigQuestObjectList.Contains(myObject))
									{
										this.bigQuestObjectList.Add(myObject);
									}
									if (!agent.localPlayer)
									{
										myObject.noBigQuestMarker = true;
									}
									myObject.isBigQuestObject = true;
									myObject.bigQuestType = agent.bigQuest;
									agent.oma.NetworkbigQuestTarget1 = "x";
									if (this.gc.serverPlayer && this.gc.multiplayerMode)
									{
										for (int m = 0; m < this.gc.playerAgentList.Count; m++)
										{
											if (this.gc.playerAgentList[m].bigQuest == agent.bigQuest)
											{
												this.gc.playerAgentList[m].oma.NetworkbigQuestTarget1 = "x";
											}
										}
									}
									return true;
								}
								goto IL_20AB;
							}
						}
						else if (num <= 1166091524U)
						{
							if (num != 571505763U)
							{
								if (num == 1166091524U)
								{
									if (bigQuest == "Assassin")
									{
										if (!myObject.isAgent)
										{
											goto IL_20AB;
										}
										if (myObject.oma.assassinTarget)
										{
											if (((Agent)myObject).isPlayer == 0)
											{
												if (!this.bigQuestObjectList.Contains(myObject))
												{
													this.bigQuestObjectList.Add(myObject);
												}
												if (!agent.localPlayer)
												{
													myObject.noBigQuestMarker = true;
												}
												myObject.isBigQuestObject = true;
												myObject.bigQuestType = agent.bigQuest;
												myObject.showBigQuestMarker = true;
												myObject.bigQuestMarkerAlwaysSeen = true;
												agent.oma.NetworkbigQuestTarget1 = "x";
												for (int n = 0; n < this.gc.playerAgentList.Count; n++)
												{
													if (this.gc.playerAgentList[n].bigQuest == agent.bigQuest)
													{
														this.gc.playerAgentList[n].oma.NetworkbigQuestTarget1 = "x";
													}
												}
												return true;
											}
											goto IL_20AB;
										}
										else
										{
											if (myObject.oma.assassinTargetExtra && ((Agent)myObject).isPlayer == 0)
											{
												if (!this.bigQuestObjectList.Contains(myObject))
												{
													this.bigQuestObjectList.Add(myObject);
												}
												if (!agent.localPlayer)
												{
													myObject.noBigQuestMarker = true;
												}
												myObject.isBigQuestObject = true;
												myObject.bigQuestType = agent.bigQuest;
												myObject.showBigQuestMarker = true;
												myObject.bigQuestMarkerAlwaysSeen = true;
												agent.oma.NetworkbigQuestTarget1 = "x";
												for (int num3 = 0; num3 < this.gc.playerAgentList.Count; num3++)
												{
													if (this.gc.playerAgentList[num3].bigQuest == agent.bigQuest)
													{
														this.gc.playerAgentList[num3].oma.NetworkbigQuestTarget1 = "x";
													}
												}
												return true;
											}
											goto IL_20AB;
										}
									}
								}
							}
							else if (bigQuest == "Thief")
							{
								if (!(myObject.objectName == "ChestBasic") && !(myObject.objectName == "Safe"))
								{
									goto IL_20AB;
								}
								ObjectReal objectReal = (ObjectReal)myObject;
								if (!myObject.hasOptionalQuest)
								{
									if (!this.bigQuestObjectList.Contains(myObject))
									{
										this.bigQuestObjectList.Add(myObject);
									}
									if (!agent.localPlayer)
									{
										myObject.noBigQuestMarker = true;
									}
									myObject.isBigQuestObject = true;
									myObject.bigQuestType = agent.bigQuest;
									if (this.gc.serverPlayer && this.gc.multiplayerMode)
									{
										for (int num4 = 0; num4 < this.gc.playerAgentList.Count; num4++)
										{
											if (this.gc.playerAgentList[num4].bigQuest == agent.bigQuest)
											{
												this.gc.playerAgentList[num4].oma.NetworkbigQuestTarget1 = "x";
											}
										}
									}
									agent.oma.NetworkbigQuestTarget1 = "x";
									return true;
								}
								goto IL_20AB;
							}
						}
						else if (num != 1449583599U)
						{
							if (num == 1462935646U)
							{
								if (bigQuest == "RobotPlayer")
								{
									if (myObject.objectName == "PowerBox" && !myObject.hasOptionalQuest)
									{
										ObjectReal objectReal2 = (ObjectReal)myObject;
										if (!this.bigQuestObjectList.Contains(myObject))
										{
											this.bigQuestObjectList.Add(myObject);
										}
										if (!agent.localPlayer)
										{
											myObject.noBigQuestMarker = true;
										}
										myObject.isBigQuestObject = true;
										myObject.bigQuestType = agent.bigQuest;
										agent.oma.NetworkbigQuestTarget1 = "x";
										if (this.gc.serverPlayer && this.gc.multiplayerMode)
										{
											for (int num5 = 0; num5 < this.gc.playerAgentList.Count; num5++)
											{
												if (this.gc.playerAgentList[num5].bigQuest == agent.bigQuest)
												{
													this.gc.playerAgentList[num5].oma.NetworkbigQuestTarget1 = "x";
												}
											}
										}
										return true;
									}
									goto IL_20AB;
								}
							}
						}
						else if (bigQuest == "GangbangerB")
						{
							if (!(myObject.objectName == "Gangbanger"))
							{
								goto IL_20AB;
							}
							Agent agent7 = (Agent)myObject;
							if (agent7.isPlayer == 0 && !agent7.hasOptionalQuest)
							{
								if (!this.bigQuestObjectList.Contains(myObject))
								{
									this.bigQuestObjectList.Add(myObject);
								}
								if (!agent.localPlayer)
								{
									myObject.noBigQuestMarker = true;
								}
								myObject.isBigQuestObject = true;
								myObject.bigQuestType = agent.bigQuest;
								agent.oma.NetworkbigQuestTarget1 = "x";
								for (int num6 = 0; num6 < this.gc.playerAgentList.Count; num6++)
								{
									if (this.gc.playerAgentList[num6].bigQuest == agent.bigQuest)
									{
										this.gc.playerAgentList[num6].oma.NetworkbigQuestTarget1 = "x";
									}
								}
								return true;
							}
							goto IL_20AB;
						}
					}
					else if (num <= 2166136261U)
					{
						if (num <= 1634587502U)
						{
							if (num != 1516942752U)
							{
								if (num == 1634587502U)
								{
									if (bigQuest == "Firefighter")
									{
										List<Agent> list2 = new List<Agent>();
										if (agent.oma.bigQuestTarget1 == "" && this.gc.serverPlayer && !this.gc.loadLevel.setArsonist)
										{
											if (!this.gc.loadLevel.LevelContainsMayor())
											{
												for (int num7 = 0; num7 < this.gc.agentList.Count; num7++)
												{
													Agent agent8 = this.gc.agentList[num7];
													if (agent8.isPlayer == 0 && !agent8.dead && !agent8.objectAgent && !agent8.oma.rioter && !agent8.ghost && !agent8.inhuman && !agent8.beast && !agent8.zombified && !agent8.oma.hidden && !agent8.arsonist && !agent8.oma.secretWerewolf && !agent8.mechEmpty && agent8.ownerID == 0 && agent8.startingChunk == 0 && !agent8.enforcer && !agent8.upperCrusty && agent8.agentName != "Assassin" && agent8.agentName != "Custom")
													{
														if (!agent8.QuestInvolvementFull())
														{
															list2.Add(agent8);
														}
													}
													else if (agent8.arsonist)
													{
														if (!this.bigQuestObjectList.Contains(agent8))
														{
															this.bigQuestObjectList.Add(agent8);
														}
														if (!agent.localPlayer)
														{
															agent8.noBigQuestMarker = true;
														}
														agent8.isBigQuestObject = true;
														agent8.bigQuestType = agent.bigQuest;
														agent8.noBigQuestMarker = true;
													}
												}
											}
											if (!this.gc.loadLevel.LevelContainsMayor())
											{
												global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
												agent.needArsonist = 1;
												agent.arsonistAppearance = (float)global::UnityEngine.Random.Range(20, 75);
											}
											this.gc.loadLevel.setArsonist = true;
										}
										if (myObject.isAgent && ((Agent)myObject).arsonist)
										{
											return true;
										}
										goto IL_20AB;
									}
								}
							}
							else if (bigQuest == "Athlete")
							{
								if (agent.oma.bigQuestTarget1 == "" && this.gc.serverPlayer)
								{
									List<string> list3 = new List<string>();
									List<int> list4 = new List<int>();
									for (int num8 = 0; num8 < this.gc.objectRealList.Count; num8++)
									{
										ObjectReal objectReal3 = this.gc.objectRealList[num8];
										if (objectReal3.breakForAthleteQuest && !objectReal3.hasOptionalQuest)
										{
											if (!list3.Contains(objectReal3.objectName))
											{
												list3.Add(objectReal3.objectName);
												list4.Add(1);
											}
											else
											{
												for (int num9 = 0; num9 < list3.Count; num9++)
												{
													if (list3[num9] == objectReal3.objectName)
													{
														List<int> list5 = list4;
														int num10 = num9;
														int num11 = list5[num10];
														list5[num10] = num11 + 1;
													}
												}
											}
										}
									}
									if (list3.Count > 0)
									{
										global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
										bool flag2 = false;
										int num12 = 0;
										do
										{
											int num13 = global::UnityEngine.Random.Range(0, list3.Count);
											agent.oma.NetworkbigQuestTarget1 = list3[num13];
											if (list4[num13] >= 3 && list4[num13] <= 12)
											{
												flag2 = true;
											}
											num12++;
										}
										while (!flag2 && num12 < 100);
										if (!flag2)
										{
											num12 = 0;
											do
											{
												int num14 = global::UnityEngine.Random.Range(0, list3.Count);
												agent.oma.NetworkbigQuestTarget1 = list3[num14];
												if (list4[num14] >= 2 && list4[num14] <= 16)
												{
													flag2 = true;
												}
												num12++;
											}
											while (!flag2 && num12 < 100);
											if (!flag2)
											{
												num12 = 0;
												do
												{
													int num15 = global::UnityEngine.Random.Range(0, list3.Count);
													agent.oma.NetworkbigQuestTarget1 = list3[num15];
													if (list4[num15] >= 1)
													{
														flag2 = true;
													}
													num12++;
												}
												while (!flag2 && num12 < 100);
											}
										}
									}
								}
								if (myObject.objectName == agent.oma.bigQuestTarget1 && agent.oma.bigQuestTarget1 != "")
								{
									ObjectReal objectReal4 = (ObjectReal)myObject;
									if (!this.bigQuestObjectList.Contains(myObject))
									{
										this.bigQuestObjectList.Add(myObject);
									}
									if (!agent.localPlayer)
									{
										myObject.noBigQuestMarker = true;
									}
									myObject.isBigQuestObject = true;
									myObject.bigQuestType = agent.bigQuest;
									Debug.Log("Jock Object: " + ((myObject != null) ? myObject.ToString() : null));
									return true;
								}
								goto IL_20AB;
							}
						}
						else if (num != 1710937162U)
						{
							if (num == 2166136261U)
							{
								if (bigQuest != null)
								{
									if (bigQuest.Length == 0)
									{
										goto IL_20AB;
									}
								}
							}
						}
						else if (bigQuest == "MechPilot")
						{
							if (!(myObject.objectName == "Gangbanger") && !(myObject.objectName == "GangbangerB") && !(myObject.objectName == "Mafia") && !(myObject.objectName == "DrugDealer") && !(myObject.objectName == "Cannibal") && !(myObject.objectName == "Slavemaster") && !(myObject.objectName == "Thief") && !(myObject.objectName == "Vampire"))
							{
								goto IL_20AB;
							}
							Agent agent9 = (Agent)myObject;
							if (agent9.isPlayer == 0 && ((agent.localPlayer && !this.gc.loadCompleteReally) || (!agent.localPlayer && !agent9.warZoneAgent) || (agent.localPlayer && !this.gc.serverPlayer && myObject.isBigQuestObject) || agent9.mechPilotTarget) && agent9.rescueForQuest == null)
							{
								if (this.gc.serverPlayer)
								{
									if (!this.bigQuestObjectList.Contains(myObject))
									{
										this.bigQuestObjectList.Add(myObject);
									}
									if (!agent.localPlayer)
									{
										myObject.noBigQuestMarker = true;
									}
									myObject.isBigQuestObject = true;
									myObject.bigQuestType = agent.bigQuest;
									agent9.mechPilotTarget = true;
									agent9.wontFlee = true;
									if (agent9.prisoner == 0)
									{
										if (agent9.agentInvDatabase.equippedWeapon.invItemName != "Fist")
										{
											agent9.agentInvDatabase.DestroyItem(agent9.agentInvDatabase.equippedWeapon);
										}
										agent9.inventory.DontPlayPickupSounds(true);
										agent9.inventory.AddRandWeapon();
										agent9.inventory.DontPlayPickupSounds(false);
									}
									bool flag3 = false;
									for (int num16 = 0; num16 < this.gc.playerAgentList.Count; num16++)
									{
										if (this.gc.playerAgentList[num16].bigQuest == "MechPilot" && this.gc.playerAgentList[num16].localPlayer)
										{
											flag3 = true;
											break;
										}
									}
									bool flag4 = false;
									if (agent9.questObjectMarker == null)
									{
										flag4 = true;
									}
									else if (agent9.questObjectMarker.colorInvis)
									{
										flag4 = true;
									}
									if (flag4)
									{
										if (flag3)
										{
											myObject.showBigQuestMarker = true;
											myObject.bigQuestMarkerAlwaysSeen = true;
											myObject.bigQuestMarkerMustBeDiscovered = true;
										}
										if (this.gc.multiplayerMode)
										{
											Debug.Log("MULT " + ((myObject != null) ? myObject.ToString() : null));
											this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(myObject.objectNetID, "MechPilot", false);
										}
									}
									agent.oma.NetworkbigQuestTarget1 = "x";
									for (int num17 = 0; num17 < this.gc.playerAgentList.Count; num17++)
									{
										if (this.gc.playerAgentList[num17].bigQuest == agent.bigQuest)
										{
											this.gc.playerAgentList[num17].oma.NetworkbigQuestTarget1 = "x";
										}
									}
								}
								return true;
							}
							goto IL_20AB;
						}
					}
					else if (num <= 3447164501U)
					{
						if (num != 2714643965U)
						{
							if (num == 3447164501U)
							{
								if (bigQuest == "Soldier")
								{
									if ((myObject.objectName == "Generator" || myObject.objectName == "Generator2") && !myObject.hasOptionalQuest)
									{
										ObjectReal objectReal5 = (ObjectReal)myObject;
										if (!this.bigQuestObjectList.Contains(myObject))
										{
											this.bigQuestObjectList.Add(myObject);
										}
										if (!agent.localPlayer)
										{
											myObject.noBigQuestMarker = true;
										}
										myObject.isBigQuestObject = true;
										myObject.bigQuestType = agent.bigQuest;
										agent.oma.NetworkbigQuestTarget1 = "x";
										if (this.gc.serverPlayer && this.gc.multiplayerMode)
										{
											for (int num18 = 0; num18 < this.gc.playerAgentList.Count; num18++)
											{
												if (this.gc.playerAgentList[num18].bigQuest == agent.bigQuest)
												{
													this.gc.playerAgentList[num18].oma.NetworkbigQuestTarget1 = "x";
												}
											}
										}
										return true;
									}
									goto IL_20AB;
								}
							}
						}
						else if (bigQuest == "Bouncer")
						{
							if (myObject.isAgent && myObject.oma.bodyGuarded && ((Agent)myObject).isPlayer == 0)
							{
								if (!this.bigQuestObjectList.Contains(myObject))
								{
									this.bigQuestObjectList.Add(myObject);
								}
								if (!agent.localPlayer)
								{
									myObject.noBigQuestMarker = true;
								}
								myObject.isBigQuestObject = true;
								myObject.bigQuestType = agent.bigQuest;
								myObject.showBigQuestMarker = true;
								myObject.bigQuestMarkerAlwaysSeen = true;
								agent.oma.NetworkbigQuestTarget1 = "x";
								for (int num19 = 0; num19 < this.gc.playerAgentList.Count; num19++)
								{
									if (this.gc.playerAgentList[num19].bigQuest == agent.bigQuest)
									{
										this.gc.playerAgentList[num19].oma.NetworkbigQuestTarget1 = "x";
									}
								}
								return true;
							}
							goto IL_20AB;
						}
					}
					else if (num != 3515770382U)
					{
						if (num == 3705551377U)
						{
							if (bigQuest == "Scientist")
							{
								if (myObject.objectName == "Crate" && ((Crate)myObject).supplyCrate == "Scientist")
								{
									if (!this.bigQuestObjectList.Contains(myObject))
									{
										this.bigQuestObjectList.Add(myObject);
									}
									if (!agent.localPlayer)
									{
										myObject.noBigQuestMarker = true;
									}
									myObject.isBigQuestObject = true;
									myObject.bigQuestType = agent.bigQuest;
									return true;
								}
								goto IL_20AB;
							}
						}
					}
					else if (bigQuest == "Guard")
					{
						if (!myObject.isAgent)
						{
							goto IL_20AB;
						}
						if (((Agent)myObject).guardTargetKill)
						{
							if (!this.bigQuestObjectList.Contains(myObject))
							{
								this.bigQuestObjectList.Add(myObject);
							}
							if (!agent.localPlayer)
							{
								myObject.noBigQuestMarker = true;
							}
							myObject.isBigQuestObject = true;
							myObject.bigQuestType = agent.bigQuest;
							myObject.showBigQuestMarker = true;
							myObject.bigQuestMarkerAlwaysSeen = true;
							agent.oma.NetworkbigQuestTarget1 = "x";
							for (int num20 = 0; num20 < this.gc.playerAgentList.Count; num20++)
							{
								if (this.gc.playerAgentList[num20].bigQuest == agent.bigQuest)
								{
									this.gc.playerAgentList[num20].oma.NetworkbigQuestTarget1 = "x";
								}
							}
							return true;
						}
						List<Agent> list6 = new List<Agent>();
						List<int> list7 = new List<int>();
						bool flag5 = false;
						for (int num21 = 0; num21 < 3; num21++)
						{
							if (!flag5 && list6.Count == 0 && agent.oma.bigQuestTarget1 == "" && this.gc.serverPlayer)
							{
								if (!this.gc.loadLevel.LevelContainsMayor() && (!(this.gc.levelFeeling == "WarZone") || this.gc.levelTheme != 2) && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "Ooze")
								{
									base.StartCoroutine(this.InitialGuardTargetCheck());
									for (int num22 = 0; num22 < this.gc.agentList.Count; num22++)
									{
										Agent agent10 = this.gc.agentList[num22];
										if (agent10.isPlayer == 0 && !agent10.dead && !agent10.objectAgent && !agent10.oma.rioter && !agent10.ghost && !agent10.inhuman && !agent10.beast && !agent10.zombified && !agent10.oma.hidden && !agent10.oma.guardTarget && !agent10.mechEmpty && agent10.agentName != "Assassin" && agent10.agentName != "Custom" && agent10.agentName != "Cannibal" && agent10.agentName != "Guard" && agent10.agentName != "Guard2" && agent10.agentName != "Bouncer" && !agent10.arsonist && !agent10.oma.secretWerewolf && agent10.hasStartingChunkReal && agent10.startingChunkRealDescription != "SlaveShop" && agent10.ownerID != 0 && (agent10.oma.modProtectsProperty == 0 || (agent10.oma.modProtectsProperty == 2 && num21 > 0)))
										{
											if (!agent10.QuestInvolvementFull())
											{
												bool flag6 = false;
												if (num21 == 0 || num21 == 1)
												{
													using (List<Quest>.Enumerator enumerator = this.gc.quests.mainQuestList.GetEnumerator())
													{
														while (enumerator.MoveNext())
														{
															Quest quest = enumerator.Current;
															if (quest.chunkTarget == agent10.startingChunk || quest.chunkQuestGiver == agent10.startingChunk || quest.chunkQuestEnder == agent10.startingChunk)
															{
																flag6 = true;
																break;
															}
														}
														goto IL_15DF;
													}
													goto IL_157A;
												}
												goto IL_157A;
												IL_15DF:
												if (flag6)
												{
													goto IL_1783;
												}
												list6.Add(agent10);
												if (!list7.Contains(agent10.startingChunk))
												{
													list7.Add(agent10.startingChunk);
													goto IL_1783;
												}
												goto IL_1783;
												IL_157A:
												if (num21 == 2)
												{
													foreach (Quest quest2 in this.gc.quests.mainQuestList)
													{
														if (quest2.chunkQuestGiver == agent10.startingChunk || quest2.chunkQuestEnder == agent10.startingChunk)
														{
															flag6 = true;
															break;
														}
													}
													goto IL_15DF;
												}
												goto IL_15DF;
											}
										}
										else if (agent10.oma.guardTarget)
										{
											if (!agent10.spawnedBigQuestMarkerRecently)
											{
												agent.oma.NetworkbigQuestTarget1 = "x";
												agent10.isBigQuestObject = true;
												agent10.bigQuestType = agent.bigQuest;
												bool flag7 = false;
												for (int num23 = 0; num23 < this.gc.playerAgentList.Count; num23++)
												{
													if (this.gc.playerAgentList[num23].bigQuest == "Guard" && this.gc.playerAgentList[num23].localPlayer)
													{
														flag7 = true;
														break;
													}
												}
												if (flag7)
												{
													agent10.showBigQuestMarker = true;
													agent10.bigQuestMarkerAlwaysSeen = true;
													agent10.bigQuestMarkerMustBeDiscovered = true;
													agent10.SpawnNewMapMarker();
												}
												if (this.gc.multiplayerMode)
												{
													string text2 = "MULT ";
													Agent agent11 = agent10;
													Debug.Log(text2 + ((agent11 != null) ? agent11.ToString() : null));
													this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent10.objectNetID, "Guard", false);
												}
											}
											flag5 = true;
										}
										else if (agent10.guardTargetKill && this.gc.multiplayerMode)
										{
											string text3 = "SETGUARD ";
											Agent agent12 = agent10;
											Debug.Log(text3 + ((agent12 != null) ? agent12.ToString() : null));
											this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent10.objectNetID, "Guard", false);
										}
										IL_1783:;
									}
									if (!flag5 && list7.Count > 0 && (list7.Count >= 3 || !this.guardTargetCheck || this.gc.levelTheme == 2) && (list7.Count >= 2 || !this.guardTargetCheck || this.gc.levelTheme != 2))
									{
										global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
										int num24 = global::UnityEngine.Random.Range(0, list6.Count);
										Agent agent13 = list6[num24];
										agent13.oma.guardTarget = true;
										agent.oma.NetworkbigQuestTarget1 = "x";
										agent13.isBigQuestObject = true;
										agent13.bigQuestType = agent.bigQuest;
										bool flag8 = false;
										for (int num25 = 0; num25 < this.gc.playerAgentList.Count; num25++)
										{
											if (this.gc.playerAgentList[num25].bigQuest == "Guard" && this.gc.playerAgentList[num25].localPlayer)
											{
												flag8 = true;
												break;
											}
										}
										if (flag8)
										{
											agent13.showBigQuestMarker = true;
											agent13.bigQuestMarkerAlwaysSeen = true;
											agent13.bigQuestMarkerMustBeDiscovered = true;
											agent13.SpawnNewMapMarker();
										}
										if (this.gc.serverPlayer)
										{
											agent13.agentInteractions.BecomeFriendlyWithAlliesAllInChunk(agent13, agent);
										}
										if (this.gc.multiplayerMode)
										{
											Debug.Log("MULT");
											this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent13.objectNetID, "Guard", false);
										}
										string text4 = "Guard Target: ";
										Agent agent14 = agent13;
										Debug.Log(text4 + ((agent14 != null) ? agent14.ToString() : null));
									}
								}
								Debug.Log("Set Guard Target");
							}
						}
						if (myObject.isAgent && ((Agent)myObject).oma.guardTarget)
						{
							return true;
						}
						goto IL_20AB;
					}
				}
				if (agent.oma.bigQuestTarget1 == "")
				{
					agent.oma.NetworkbigQuestTarget1 = "x";
					return false;
				}
			}
			IL_20AB:;
		}
		return false;
	}

	public bool CheckIfBigQuestFinishedElevator(Agent myPlayer)
	{
		if (myPlayer.bigQuest == "Doctor" || myPlayer.bigQuest == "Businessman" || myPlayer.bigQuest == "Firefighter" || myPlayer.bigQuest == "Bouncer")
		{
			return true;
		}
		if (myPlayer.oma.bigQuestObjectCountTotal == 0 && (myPlayer.bigQuest == "Gangbanger" || myPlayer.bigQuest == "GangbangerB" || myPlayer.bigQuest == "Hacker" || myPlayer.bigQuest == "Gorilla" || myPlayer.bigQuest == "Thief" || myPlayer.bigQuest == "Athlete" || myPlayer.bigQuest == "Soldier" || myPlayer.bigQuest == "Vampire" || myPlayer.bigQuest == "Cannibal" || myPlayer.bigQuest == "Assassin" || myPlayer.bigQuest == "Comedian" || myPlayer.bigQuest == "Zombie" || myPlayer.bigQuest == "RobotPlayer" || myPlayer.bigQuest == "Guard" || myPlayer.bigQuest == "MechPilot"))
		{
			return true;
		}
		if ((myPlayer.bigQuest == "Wrestler" || myPlayer.bigQuest == "ShapeShifter" || myPlayer.bigQuest == "Cannibal" || myPlayer.bigQuest == "Slavemaster" || myPlayer.bigQuest == "Shopkeeper" || myPlayer.bigQuest == "Scientist") && myPlayer.oma.bigQuestTarget1 == "x")
		{
			return true;
		}
		if (this.CanHaveBigQuest(myPlayer))
		{
			if (this.BigQuestBasedOnTotal(myPlayer))
			{
				if (this.CheckIfBigQuestCompleteFloor(myPlayer))
				{
					return true;
				}
			}
			else if (myPlayer.oma.bigQuestObjectCountTotal != 0 && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIfBigQuestCompleteFloor(Agent myPlayer)
	{
		this.gc.challenges.Contains("QuickGame");
		string bigQuest = myPlayer.bigQuest;
		if (bigQuest != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(bigQuest);
			if (num <= 1470281313U)
			{
				if (num <= 571505763U)
				{
					if (num <= 151230708U)
					{
						if (num <= 99373740U)
						{
							if (num != 91979255U)
							{
								if (num == 99373740U)
								{
									if (bigQuest == "Alien")
									{
										if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
										{
											return true;
										}
									}
								}
							}
							else if (bigQuest == "Gangbanger")
							{
								if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
								{
									return true;
								}
							}
						}
						else if (num != 106374267U)
						{
							if (num == 151230708U)
							{
								if (bigQuest == "Courier")
								{
									if (myPlayer.oma.bigQuestObjectCount >= 4)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Shopkeeper")
						{
							if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
							{
								return true;
							}
						}
					}
					else if (num <= 346169229U)
					{
						if (num != 210446469U)
						{
							if (num == 346169229U)
							{
								if (bigQuest == "Vampire")
								{
									if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Gorilla")
						{
							if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
							{
								return true;
							}
						}
					}
					else if (num != 523596165U)
					{
						if (num == 571505763U)
						{
							if (bigQuest == "Thief")
							{
								if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Businessman")
					{
						if (myPlayer.agentName == "Custom" && !myPlayer.statusEffects.hasTrait("Addict"))
						{
							return false;
						}
						if (myPlayer.oma.bigQuestObjectCount < 2)
						{
							return true;
						}
					}
				}
				else if (num <= 1166091524U)
				{
					if (num <= 799226801U)
					{
						if (num != 648649119U)
						{
							if (num == 799226801U)
							{
								if (bigQuest == "Mafia")
								{
									if (this.gc.levelTheme == 2)
									{
										if (myPlayer.oma.bigQuestObjectCount >= 2)
										{
											return true;
										}
									}
									else if (myPlayer.oma.bigQuestObjectCount >= 3)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Hacker")
						{
							if (myPlayer.oma.bigQuestObjectCount >= 1)
							{
								return true;
							}
						}
					}
					else if (num != 1126405965U)
					{
						if (num == 1166091524U)
						{
							if (bigQuest == "Assassin")
							{
								if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Demolitionist")
					{
						if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
						{
							return true;
						}
					}
				}
				else if (num <= 1449583599U)
				{
					if (num != 1224854243U)
					{
						if (num == 1449583599U)
						{
							if (bigQuest == "GangbangerB")
							{
								if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Hobo")
					{
						if (myPlayer.oma.bigQuestObjectCount >= 50)
						{
							return true;
						}
					}
				}
				else if (num != 1462935646U)
				{
					if (num == 1470281313U)
					{
						if (bigQuest == "ShapeShifter")
						{
							if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
							{
								return true;
							}
						}
					}
				}
				else if (bigQuest == "RobotPlayer")
				{
					if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
					{
						return true;
					}
				}
			}
			else if (num <= 2203525375U)
			{
				if (num <= 1710937162U)
				{
					if (num <= 1628995317U)
					{
						if (num != 1516942752U)
						{
							if (num == 1628995317U)
							{
								if (bigQuest == "Cop")
								{
									if (myPlayer.oma.bigQuestObjectCount >= 10)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Athlete")
						{
							if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
							{
								return true;
							}
						}
					}
					else if (num != 1634587502U)
					{
						if (num == 1710937162U)
						{
							if (bigQuest == "MechPilot")
							{
								if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Firefighter")
					{
						if (myPlayer.oma.bigQuestObjectCount < 3)
						{
							return true;
						}
					}
				}
				else if (num <= 1990038965U)
				{
					if (num != 1714463558U)
					{
						if (num == 1990038965U)
						{
							if (bigQuest == "Comedian")
							{
								if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Slavemaster")
					{
						if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
						{
							return true;
						}
					}
				}
				else if (num != 2139093395U)
				{
					if (num == 2203525375U)
					{
						if (bigQuest == "Zombie")
						{
							if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
							{
								return true;
							}
						}
					}
				}
				else if (bigQuest == "Cannibal")
				{
					if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
					{
						return true;
					}
				}
			}
			else if (num <= 3045026972U)
			{
				if (num <= 2714643965U)
				{
					if (num != 2445658930U)
					{
						if (num == 2714643965U)
						{
							if (bigQuest == "Bouncer")
							{
								if (!myPlayer.statusEffects.hasTrait("Bodyguard"))
								{
									return false;
								}
								if (myPlayer.oma.bigQuestObjectCount < 1)
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Doctor")
					{
						if (myPlayer.oma.bigQuestObjectCount < 2)
						{
							return true;
						}
					}
				}
				else if (num != 3007604652U)
				{
					if (num == 3045026972U)
					{
						if (bigQuest == "Werewolf")
						{
							if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
							{
								return true;
							}
						}
					}
				}
				else if (bigQuest == "Bartender")
				{
					if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
					{
						return true;
					}
				}
			}
			else if (num <= 3515770382U)
			{
				if (num != 3447164501U)
				{
					if (num == 3515770382U)
					{
						if (bigQuest == "Guard")
						{
							if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestObjectCountTotal == 0)
							{
								return true;
							}
						}
					}
				}
				else if (bigQuest == "Soldier")
				{
					if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
					{
						return true;
					}
				}
			}
			else if (num != 3705551377U)
			{
				if (num == 3843132479U)
				{
					if (bigQuest == "Wrestler")
					{
						if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
						{
							return true;
						}
					}
				}
			}
			else if (bigQuest == "Scientist")
			{
				if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool standardThemeCheck(Agent myPlayer)
	{
		bool flag = this.gc.challenges.Contains("QuickGame");
		return ((!flag && (this.gc.sessionDataBig.curLevel == 3 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 9 || this.gc.sessionDataBig.curLevel == 12 || this.gc.sessionDataBig.curLevel == 15)) || (flag && (this.gc.sessionDataBig.curLevel == 2 || this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 10))) && !(this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] == "QuestFailed") && !(this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] == "QuestWaitForNextArea");
	}

	public bool CheckIfBigQuestCompleteTheme(Agent myPlayer, bool ignoreFloor)
	{
		bool flag = this.gc.challenges.Contains("QuickGame");
		string bigQuest = myPlayer.bigQuest;
		if (bigQuest != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(bigQuest);
			if (num <= 1470281313U)
			{
				if (num <= 571505763U)
				{
					if (num <= 151230708U)
					{
						if (num <= 99373740U)
						{
							if (num != 91979255U)
							{
								if (num == 99373740U)
								{
									if (bigQuest == "Alien")
									{
										if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
										{
											return true;
										}
									}
								}
							}
							else if (bigQuest == "Gangbanger")
							{
								if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
								{
									return true;
								}
							}
						}
						else if (num != 106374267U)
						{
							if (num == 151230708U)
							{
								if (bigQuest == "Courier")
								{
									if (flag)
									{
										if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 8)
										{
											return true;
										}
									}
									else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 12)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Shopkeeper")
						{
							if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
							{
								return true;
							}
						}
					}
					else if (num <= 346169229U)
					{
						if (num != 210446469U)
						{
							if (num == 346169229U)
							{
								if (bigQuest == "Vampire")
								{
									if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Gorilla")
						{
							if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
							{
								return true;
							}
						}
					}
					else if (num != 523596165U)
					{
						if (num == 571505763U)
						{
							if (bigQuest == "Thief")
							{
								if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Businessman")
					{
						if (myPlayer.agentName == "Custom" && !myPlayer.statusEffects.hasTrait("Addict"))
						{
							return false;
						}
						if (flag)
						{
							if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] < 3 && this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] != "QuestWaitForNextArea")
							{
								return true;
							}
						}
						else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] < 4 && this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] != "QuestWaitForNextArea")
						{
							return true;
						}
					}
				}
				else if (num <= 1166091524U)
				{
					if (num <= 799226801U)
					{
						if (num != 648649119U)
						{
							if (num == 799226801U)
							{
								if (bigQuest == "Mafia")
								{
									if (flag)
									{
										if (this.gc.levelTheme == 2)
										{
											if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 4)
											{
												return true;
											}
										}
										else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 6)
										{
											return true;
										}
									}
									else if (this.gc.levelTheme == 2)
									{
										if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 6)
										{
											return true;
										}
									}
									else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 9)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Hacker")
						{
							if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
							{
								return true;
							}
						}
					}
					else if (num != 1126405965U)
					{
						if (num == 1166091524U)
						{
							if (bigQuest == "Assassin")
							{
								if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Demolitionist")
					{
						if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
						{
							return true;
						}
					}
				}
				else if (num <= 1449583599U)
				{
					if (num != 1224854243U)
					{
						if (num == 1449583599U)
						{
							if (bigQuest == "GangbangerB")
							{
								if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Hobo")
					{
						if (flag)
						{
							if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 100)
							{
								return true;
							}
						}
						else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 150)
						{
							return true;
						}
					}
				}
				else if (num != 1462935646U)
				{
					if (num == 1470281313U)
					{
						if (bigQuest == "ShapeShifter")
						{
							if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
							{
								return true;
							}
						}
					}
				}
				else if (bigQuest == "RobotPlayer")
				{
					if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
					{
						return true;
					}
				}
			}
			else if (num <= 2203525375U)
			{
				if (num <= 1710937162U)
				{
					if (num <= 1628995317U)
					{
						if (num != 1516942752U)
						{
							if (num == 1628995317U)
							{
								if (bigQuest == "Cop")
								{
									if (flag)
									{
										if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 20)
										{
											return true;
										}
									}
									else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] >= 30)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Athlete")
						{
							if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
							{
								return true;
							}
						}
					}
					else if (num != 1634587502U)
					{
						if (num == 1710937162U)
						{
							if (bigQuest == "MechPilot")
							{
								if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Firefighter")
					{
						if (flag)
						{
							if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] < 6 && this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] != "QuestWaitForNextArea")
							{
								return true;
							}
						}
						else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] < 9 && this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] != "QuestWaitForNextArea")
						{
							return true;
						}
					}
				}
				else if (num <= 1990038965U)
				{
					if (num != 1714463558U)
					{
						if (num == 1990038965U)
						{
							if (bigQuest == "Comedian")
							{
								if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Slavemaster")
					{
						if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
						{
							return true;
						}
					}
				}
				else if (num != 2139093395U)
				{
					if (num == 2203525375U)
					{
						if (bigQuest == "Zombie")
						{
							if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
							{
								return true;
							}
						}
					}
				}
				else if (bigQuest == "Cannibal")
				{
					if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
					{
						return true;
					}
				}
			}
			else if (num <= 3045026972U)
			{
				if (num <= 2714643965U)
				{
					if (num != 2445658930U)
					{
						if (num == 2714643965U)
						{
							if (bigQuest == "Bouncer")
							{
								if (!myPlayer.statusEffects.hasTrait("Bodyguard"))
								{
									return false;
								}
								if (flag)
								{
									if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] < 3 && this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] != "QuestWaitForNextArea")
									{
										return true;
									}
								}
								else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] < 4 && this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] != "QuestWaitForNextArea")
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Doctor")
					{
						if (flag)
						{
							if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] < 4 && this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] != "QuestWaitForNextArea")
							{
								return true;
							}
						}
						else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountTheme[myPlayer.isPlayer - 1] < 6 && this.gc.sessionData.bigQuestStatusTheme[myPlayer.isPlayer - 1] != "QuestWaitForNextArea")
						{
							return true;
						}
					}
				}
				else if (num != 3007604652U)
				{
					if (num == 3045026972U)
					{
						if (bigQuest == "Werewolf")
						{
							if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
							{
								return true;
							}
						}
					}
				}
				else if (bigQuest == "Bartender")
				{
					if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
					{
						return true;
					}
				}
			}
			else if (num <= 3515770382U)
			{
				if (num != 3447164501U)
				{
					if (num == 3515770382U)
					{
						if (bigQuest == "Guard")
						{
							if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
							{
								return true;
							}
						}
					}
				}
				else if (bigQuest == "Soldier")
				{
					if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
					{
						return true;
					}
				}
			}
			else if (num != 3705551377U)
			{
				if (num == 3843132479U)
				{
					if (bigQuest == "Wrestler")
					{
						if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
						{
							return true;
						}
					}
				}
			}
			else if (bigQuest == "Scientist")
			{
				if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool StandardRunCheck(Agent myPlayer)
	{
		bool flag = this.gc.challenges.Contains("QuickGame");
		return ((this.gc.sessionDataBig.curLevel == 15 && !flag) || (this.gc.sessionDataBig.curLevel == 10 && flag)) && this.CheckIfBigQuestCompleteFloor(myPlayer) && !(this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] == "QuestFailed") && !(this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] == "QuestWaitForNextGame") && !(this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] == "QuestStartFromBeginning");
	}

	public bool FinalFloorsRunCheck(Agent myPlayer)
	{
		return !(this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] == "QuestFailed") && !(this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] == "QuestWaitForNextGame") && !(this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] == "QuestStartFromBeginning");
	}

	public bool CheckIfBigQuestCompleteRun(Agent myPlayer, bool ignoreFloor)
	{
		if (this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] == "QuestCompleted")
		{
			return true;
		}
		bool flag = this.gc.challenges.Contains("QuickGame");
		string bigQuest = myPlayer.bigQuest;
		if (bigQuest != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(bigQuest);
			if (num <= 1470281313U)
			{
				if (num <= 571505763U)
				{
					if (num <= 151230708U)
					{
						if (num <= 99373740U)
						{
							if (num != 91979255U)
							{
								if (num == 99373740U)
								{
									if (bigQuest == "Alien")
									{
										return this.StandardRunCheck(myPlayer);
									}
								}
							}
							else if (bigQuest == "Gangbanger")
							{
								return this.StandardRunCheck(myPlayer);
							}
						}
						else if (num != 106374267U)
						{
							if (num == 151230708U)
							{
								if (bigQuest == "Courier")
								{
									if (flag)
									{
										if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] >= 40)
										{
											return true;
										}
									}
									else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] >= 60)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Shopkeeper")
						{
							return this.StandardRunCheck(myPlayer);
						}
					}
					else if (num <= 346169229U)
					{
						if (num != 210446469U)
						{
							if (num == 346169229U)
							{
								if (bigQuest == "Vampire")
								{
									return this.StandardRunCheck(myPlayer);
								}
							}
						}
						else if (bigQuest == "Gorilla")
						{
							return this.StandardRunCheck(myPlayer);
						}
					}
					else if (num != 523596165U)
					{
						if (num == 571505763U)
						{
							if (bigQuest == "Thief")
							{
								return this.StandardRunCheck(myPlayer);
							}
						}
					}
					else if (bigQuest == "Businessman")
					{
						if (myPlayer.agentName == "Custom" && !myPlayer.statusEffects.hasTrait("Addict"))
						{
							return false;
						}
						if (flag)
						{
							if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] < 15 && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestStartFromBeginning")
							{
								return true;
							}
						}
						else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] < 20 && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestStartFromBeginning")
						{
							return true;
						}
					}
				}
				else if (num <= 1166091524U)
				{
					if (num <= 799226801U)
					{
						if (num != 648649119U)
						{
							if (num == 799226801U)
							{
								if (bigQuest == "Mafia")
								{
									if (flag)
									{
										if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] >= 28)
										{
											return true;
										}
									}
									else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] >= 42)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Hacker")
						{
							return this.StandardRunCheck(myPlayer);
						}
					}
					else if (num != 1126405965U)
					{
						if (num == 1166091524U)
						{
							if (bigQuest == "Assassin")
							{
								return this.StandardRunCheck(myPlayer);
							}
						}
					}
					else if (bigQuest == "Demolitionist")
					{
						return this.StandardRunCheck(myPlayer);
					}
				}
				else if (num <= 1449583599U)
				{
					if (num != 1224854243U)
					{
						if (num == 1449583599U)
						{
							if (bigQuest == "GangbangerB")
							{
								return this.StandardRunCheck(myPlayer);
							}
						}
					}
					else if (bigQuest == "Hobo")
					{
						if (flag)
						{
							if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] >= 500)
							{
								return true;
							}
						}
						else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] >= 750)
						{
							return true;
						}
					}
				}
				else if (num != 1462935646U)
				{
					if (num == 1470281313U)
					{
						if (bigQuest == "ShapeShifter")
						{
							return this.StandardRunCheck(myPlayer);
						}
					}
				}
				else if (bigQuest == "RobotPlayer")
				{
					return this.StandardRunCheck(myPlayer);
				}
			}
			else if (num <= 2203525375U)
			{
				if (num <= 1710937162U)
				{
					if (num <= 1628995317U)
					{
						if (num != 1516942752U)
						{
							if (num == 1628995317U)
							{
								if (bigQuest == "Cop")
								{
									if (flag)
									{
										if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] >= 100)
										{
											return true;
										}
									}
									else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] >= 150)
									{
										return true;
									}
								}
							}
						}
						else if (bigQuest == "Athlete")
						{
							return this.StandardRunCheck(myPlayer);
						}
					}
					else if (num != 1634587502U)
					{
						if (num == 1710937162U)
						{
							if (bigQuest == "MechPilot")
							{
								return this.StandardRunCheck(myPlayer);
							}
						}
					}
					else if (bigQuest == "Firefighter")
					{
						if (flag)
						{
							if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] < 30 && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestStartFromBeginning")
							{
								return true;
							}
						}
						else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] < 45 && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestStartFromBeginning")
						{
							return true;
						}
					}
				}
				else if (num <= 1990038965U)
				{
					if (num != 1714463558U)
					{
						if (num == 1990038965U)
						{
							if (bigQuest == "Comedian")
							{
								return this.StandardRunCheck(myPlayer);
							}
						}
					}
					else if (bigQuest == "Slavemaster")
					{
						return this.StandardRunCheck(myPlayer);
					}
				}
				else if (num != 2139093395U)
				{
					if (num == 2203525375U)
					{
						if (bigQuest == "Zombie")
						{
							return this.StandardRunCheck(myPlayer);
						}
					}
				}
				else if (bigQuest == "Cannibal")
				{
					return this.StandardRunCheck(myPlayer);
				}
			}
			else if (num <= 3045026972U)
			{
				if (num <= 2714643965U)
				{
					if (num != 2445658930U)
					{
						if (num == 2714643965U)
						{
							if (bigQuest == "Bouncer")
							{
								if (!myPlayer.statusEffects.hasTrait("Bodyguard"))
								{
									return false;
								}
								if (flag)
								{
									if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] < 15 && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestStartFromBeginning")
									{
										return true;
									}
								}
								else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] < 20 && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestStartFromBeginning")
								{
									return true;
								}
							}
						}
					}
					else if (bigQuest == "Doctor")
					{
						if (flag)
						{
							if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] < 20 && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestStartFromBeginning")
							{
								return true;
							}
						}
						else if (myPlayer.oma.bigQuestObjectCount + this.gc.sessionData.bigQuestCountGame[myPlayer.isPlayer - 1] < 30 && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[myPlayer.isPlayer - 1] != "QuestStartFromBeginning")
						{
							return true;
						}
					}
				}
				else if (num != 3007604652U)
				{
					if (num == 3045026972U)
					{
						if (bigQuest == "Werewolf")
						{
							return this.StandardRunCheck(myPlayer);
						}
					}
				}
				else if (bigQuest == "Bartender")
				{
					return this.StandardRunCheck(myPlayer);
				}
			}
			else if (num <= 3515770382U)
			{
				if (num != 3447164501U)
				{
					if (num == 3515770382U)
					{
						if (bigQuest == "Guard")
						{
							return this.StandardRunCheck(myPlayer);
						}
					}
				}
				else if (bigQuest == "Soldier")
				{
					return this.StandardRunCheck(myPlayer);
				}
			}
			else if (num != 3705551377U)
			{
				if (num == 3843132479U)
				{
					if (bigQuest == "Wrestler")
					{
						return this.StandardRunCheck(myPlayer);
					}
				}
			}
			else if (bigQuest == "Scientist")
			{
				return this.StandardRunCheck(myPlayer);
			}
		}
		return false;
	}

	public void BigQuestUpdate()
	{
		if (this.gc.loadCompleteEarly)
		{
			if (!this.determinedIfCanHaveBigQuests)
			{
				this.canHaveBigQuestsAllPlayers = this.CanHaveBigQuest(null);
				this.determinedIfCanHaveBigQuests = true;
				if (!this.canHaveBigQuestsAllPlayers)
				{
					return;
				}
			}
			else if (!this.canHaveBigQuestsAllPlayers)
			{
				return;
			}
		}
		bool[] array = new bool[this.gc.playerAgentList.Count];
		bool[] array2 = new bool[this.gc.playerAgentList.Count];
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			agent.bigQuestObjectCountTemp = 0;
			agent.bigQuestObjectCountTotalTemp = 0;
			string text = agent.bigQuest;
			if (text != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 1470281313U)
				{
					if (num <= 571505763U)
					{
						if (num <= 151230708U)
						{
							if (num <= 99373740U)
							{
								if (num != 91979255U)
								{
									if (num == 99373740U)
									{
										if (text == "Alien")
										{
											int num2 = 0;
											for (int j = 0; j < this.gc.objectRealListWithDestroyed.Count; j++)
											{
												ObjectReal objectReal = this.gc.objectRealListWithDestroyed[j];
												if (objectReal.vendingMachine && objectReal.CollectedPart())
												{
													num2++;
												}
											}
											agent.bigQuestObjectCountTemp = num2;
											agent.bigQuestObjectCountTotalTemp = 3;
										}
									}
								}
								else if (!(text == "Gangbanger"))
								{
								}
							}
							else if (num != 106374267U)
							{
								if (num == 151230708U)
								{
									if (text == "Courier")
									{
										array[i] = true;
										for (int k = 0; k < this.gc.agentList.Count; k++)
										{
											Agent agent2 = this.gc.agentList[k];
											if (agent2.oma.hasCourierPackage)
											{
												relStatus relCode = agent2.relationships.GetRelCode(agent);
												if (relCode == relStatus.Hostile || relCode == relStatus.Annoyed)
												{
													agent2.oma.hasCourierPackage = false;
													agent2.oma.previouslyHadCourierPackage = true;
													this.gc.quests.bigQuestObjectList.Remove(agent2);
													agent2.isBigQuestObject = false;
													agent2.oma.NetworkbigQuestTarget1 = "x";
													if (agent2.nonQuestObjectMarker != null)
													{
														agent2.nonQuestObjectMarker.DestroyMe();
													}
													agent2.MinimapDisplay();
													if (this.gc.multiplayerMode)
													{
														this.gc.playerAgent.objectMult.CallRpcRecreateQuestMarker(agent2.objectNetID);
													}
												}
											}
										}
									}
								}
							}
							else if (text == "Shopkeeper")
							{
								array[i] = true;
								array2[i] = true;
								if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
								{
									agent.setUpBigQuestDetails = true;
									List<string> list = new List<string>();
									List<int> list2 = new List<int>();
									for (int l = 0; l < this.gc.agentList.Count; l++)
									{
										Agent agent3 = this.gc.agentList[l];
										if (agent3.isPlayer == 0 && (!agent3.dead || agent3.teleporting) && !agent3.objectAgent && !agent3.ghost && !agent3.QuestInvolvementFull())
										{
											for (int m = 0; m < agent3.inventory.InvItemList.Count; m++)
											{
												InvItem invItem = agent3.inventory.InvItemList[m];
												if ((invItem.itemType == "Food" || invItem.itemType == "Consumable" || invItem.itemType == "Wearable" || invItem.itemType == "Tool" || invItem.itemType == "Combine" || invItem.itemType == "WeaponMelee" || invItem.itemType == "WeaponProjectile" || invItem.itemType == "WeaponThrown") && invItem.invItemName != "Key" && invItem.invItemName != "KeyCard" && invItem.invItemName != "SafeCombination" && invItem.invItemName != "SlaveHelmet" && invItem.invItemName != "Syringe" && !invItem.questItem && invItem.doSpill && (!this.gc.challenges.Contains("RocketLaunchers") || !(invItem.invItemName == "RocketLauncher")))
												{
													if (!list.Contains(invItem.invItemName))
													{
														list.Add(invItem.invItemName);
														list2.Add(1);
													}
													else
													{
														for (int n = 0; n < list.Count; n++)
														{
															if (list[n] == invItem.invItemName)
															{
																List<int> list3 = list2;
																int num3 = n;
																int num4 = list3[num3];
																list3[num3] = num4 + 1;
																break;
															}
														}
													}
												}
											}
										}
									}
									for (int num5 = 0; num5 < this.gc.objectRealList.Count; num5++)
									{
										ObjectReal objectReal2 = this.gc.objectRealList[num5];
										if (!objectReal2.destroyed && objectReal2.chestReal)
										{
											for (int num6 = 0; num6 < objectReal2.objectInvDatabase.InvItemList.Count; num6++)
											{
												InvItem invItem2 = objectReal2.objectInvDatabase.InvItemList[num6];
												if ((invItem2.itemType == "Food" || invItem2.itemType == "Consumable" || invItem2.itemType == "Wearable" || invItem2.itemType == "Tool" || invItem2.itemType == "Combine" || invItem2.itemType == "WeaponMelee" || invItem2.itemType == "WeaponProjectile" || invItem2.itemType == "WeaponThrown") && invItem2.invItemName != "Key" && invItem2.invItemName != "KeyCard" && invItem2.invItemName != "SafeCombination" && !invItem2.questItem && (!this.gc.challenges.Contains("RocketLaunchers") || !(invItem2.invItemName == "RocketLauncher")))
												{
													if (!list.Contains(invItem2.invItemName))
													{
														list.Add(invItem2.invItemName);
														list2.Add(1);
													}
													else
													{
														for (int num7 = 0; num7 < list.Count; num7++)
														{
															if (list[num7] == invItem2.invItemName)
															{
																List<int> list4 = list2;
																int num4 = num7;
																int num3 = list4[num4];
																list4[num4] = num3 + 1;
																break;
															}
														}
													}
												}
											}
										}
									}
									bool flag = false;
									int num8 = 0;
									do
									{
										if (list.Count > 0)
										{
											int num9 = global::UnityEngine.Random.Range(0, list.Count);
											agent.oma.NetworkbigQuestTarget1 = list[num9];
											if (list2[num9] >= 4)
											{
												flag = true;
											}
										}
										num8++;
									}
									while (!flag && num8 < 100);
									if (!flag)
									{
										num8 = 0;
										do
										{
											if (list.Count > 0)
											{
												int num10 = global::UnityEngine.Random.Range(0, list.Count);
												agent.oma.NetworkbigQuestTarget1 = list[num10];
												if (list2[num10] >= 2)
												{
													flag = true;
												}
											}
											num8++;
										}
										while (!flag && num8 < 100);
										if (!flag)
										{
											num8 = 0;
											do
											{
												if (list.Count > 0)
												{
													int num11 = global::UnityEngine.Random.Range(0, list.Count);
													agent.oma.NetworkbigQuestTarget1 = list[num11];
													if (list2[num11] >= 1)
													{
														flag = true;
													}
												}
												num8++;
											}
											while (!flag && num8 < 100);
										}
									}
									if (!flag)
									{
										agent.oma.bigQuestObjectCountTotal = 255;
									}
									else
									{
										agent.oma.bigQuestObjectCountTotal = 1;
									}
								}
								this.bigQuestUpdateTimer[i]++;
								if (this.bigQuestUpdateTimer[i] >= 30)
								{
									this.bigQuestUpdateTimer[i] = 0;
									bool flag2 = false;
									for (int num12 = 0; num12 < this.gc.itemList.Count; num12++)
									{
										if (this.gc.itemList[num12].invItem.invItemName == agent.oma.bigQuestTarget1)
										{
											flag2 = true;
											break;
										}
									}
									if (!flag2)
									{
										for (int num13 = 0; num13 < this.gc.objectRealList.Count; num13++)
										{
											ObjectReal objectReal3 = this.gc.objectRealList[num13];
											if (!objectReal3.destroyed && objectReal3.chestReal)
											{
												for (int num14 = 0; num14 < objectReal3.objectInvDatabase.InvItemList.Count; num14++)
												{
													if (objectReal3.objectInvDatabase.InvItemList[num14].invItemName == agent.oma.bigQuestTarget1)
													{
														flag2 = true;
														break;
													}
												}
											}
											if (flag2)
											{
												break;
											}
										}
									}
									if (!flag2)
									{
										for (int num15 = 0; num15 < this.gc.agentList.Count; num15++)
										{
											Agent agent4 = this.gc.agentList[num15];
											if ((!agent4.dead || agent4.teleporting) && !agent4.objectAgent && !agent4.ghost)
											{
												for (int num16 = 0; num16 < agent4.inventory.InvItemList.Count; num16++)
												{
													if (agent4.inventory.InvItemList[num16].invItemName == agent.oma.bigQuestTarget1)
													{
														flag2 = true;
														break;
													}
												}
												if (agent4.specialInvDatabase != null)
												{
													for (int num17 = 0; num17 < agent4.specialInvDatabase.InvItemList.Count; num17++)
													{
														if (agent4.specialInvDatabase.InvItemList[num17].invItemName == agent.oma.bigQuestTarget1)
														{
															flag2 = true;
															break;
														}
													}
												}
											}
											if (flag2)
											{
												break;
											}
										}
									}
									for (int num18 = 0; num18 < this.gc.agentList.Count; num18++)
									{
										Agent agent5 = this.gc.agentList[num18];
										if (agent5.agentName == agent.oma.bigQuestTarget1 && agent5.isPlayer == 0 && !agent5.disappeared && !agent5.objectAgent && !agent5.ghost)
										{
											flag2 = true;
											break;
										}
									}
									if (!flag2 && agent.oma.bigQuestObjectCountTotal != 0 && agent.oma.bigQuestObjectCount == 0)
									{
										agent.oma.bigQuestObjectCountTotal = 255;
									}
								}
							}
						}
						else if (num <= 346169229U)
						{
							if (num != 210446469U)
							{
								if (num == 346169229U)
								{
									if (!(text == "Vampire"))
									{
									}
								}
							}
							else if (!(text == "Gorilla"))
							{
							}
						}
						else if (num != 523596165U)
						{
							if (num == 571505763U)
							{
								if (!(text == "Thief"))
								{
								}
							}
						}
						else if (text == "Businessman")
						{
							array[i] = true;
						}
					}
					else if (num <= 1166091524U)
					{
						if (num <= 799226801U)
						{
							if (num != 648649119U)
							{
								if (num == 799226801U)
								{
									if (text == "Mafia")
									{
										if (this.gc.levelTheme == 2)
										{
											agent.bigQuestObjectCountTotalTemp = 2;
										}
										else
										{
											agent.bigQuestObjectCountTotalTemp = 3;
										}
										agent.bigQuestObjectCountTemp = 0;
										for (int num19 = 0; num19 < this.gc.agentList.Count; num19++)
										{
											if (this.gc.agentList[num19].oma.shookDown)
											{
												agent.bigQuestObjectCountTemp++;
											}
										}
									}
								}
							}
							else if (text == "Hacker")
							{
								if (agent.oma.bigQuestObjectCountTotal == 255 || agent.oma.bigQuestObjectCountTotal == 0)
								{
									agent.bigQuestObjectCountTotalTemp = agent.oma.bigQuestObjectCountTotal;
								}
								else
								{
									agent.bigQuestObjectCountTotalTemp = 100;
								}
								array[i] = true;
								this.bigQuestUpdateTimer[i]++;
								if (this.bigQuestUpdateTimer[i] >= 10)
								{
									this.bigQuestUpdateTimer[i] = 0;
									bool flag3 = false;
									bool flag4 = false;
									agent.bigQuestObjectCountTotalTemp = 0;
									if (this.gc.loadCompleteEarly && !this.CheckIfBigQuestCompleteFloor(agent))
									{
										for (int num20 = 0; num20 < this.gc.objectRealListWithDestroyed.Count; num20++)
										{
											if (this.gc.objectRealListWithDestroyed[num20].objectName == "Computer")
											{
												flag4 = true;
												if (((Computer)this.gc.objectRealListWithDestroyed[num20]).installedMalware && agent.oma.bigQuestObjectCount == 0)
												{
													agent.oma.NetworkbigQuestObjectCount = 1;
												}
												agent.bigQuestObjectCountTotalTemp = 100;
												if (!this.gc.objectRealListWithDestroyed[num20].destroyed && this.gc.objectRealListWithDestroyed[num20].functional)
												{
													flag3 = true;
												}
											}
										}
									}
									if (this.CheckIfBigQuestCompleteFloor(agent))
									{
										agent.bigQuestObjectCountTotalTemp = 1;
									}
									else if (!flag3 && flag4)
									{
										agent.bigQuestObjectCountTotalTemp = 255;
									}
								}
							}
						}
						else if (num != 1126405965U)
						{
							if (num == 1166091524U)
							{
								if (text == "Assassin")
								{
									if (this.gc.loadCompleteEarly && !this.gc.loadCompleteReally && !this.createdAssassinTargets)
									{
										this.createdAssassinTargets = true;
										if (this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone" && !this.gc.loadLevel.LevelContainsMayor())
										{
											Debug.Log("Loading Big Quest Assassin Gang");
											int num21 = 1;
											global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
											for (int num22 = 0; num22 < num21; num22++)
											{
												Vector2 vector = Vector2.zero;
												int num23 = 0;
												do
												{
													vector = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
													num23++;
												}
												while ((vector == Vector2.zero || Vector2.Distance(vector, this.gc.playerAgent.tr.position) < 10f) && num23 < 300);
												string text2 = this.gc.Choose<string>("Musician", "DrugDealer", new string[] { "Athlete", "Businessman", "Comedian", "Mafia", "UpperCruster", "Wrestler" });
												if (vector != Vector2.zero)
												{
													Agent agent6 = this.gc.spawnerMain.SpawnAgent(vector, null, text2);
													agent6.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
													agent6.SetDefaultGoal("WanderFar");
													agent6.oma.assassinTarget = true;
													agent6.noRandomPeopleAligned = true;
													if (!this.bigQuestObjectList.Contains(agent6))
													{
														this.bigQuestObjectList.Add(agent6);
													}
													agent6.isBigQuestObject = true;
													agent6.bigQuestType = "Assassin";
													agent6.showBigQuestMarker = true;
													agent6.bigQuestMarkerAlwaysSeen = true;
													agent6.mustSpillMoney = true;
													agent6.SpawnNewMapMarker();
													agent.bigQuestObjectCountTotalTemp++;
													vector = Vector2.zero;
													num23 = 0;
													do
													{
														vector = this.gc.tileInfo.FindLocationNearLocation(agent6.tr.position, null, 0.32f, 1.28f, true, true);
														num23++;
													}
													while (vector == Vector2.zero && num23 < 300);
													if (vector != Vector2.zero)
													{
														Agent.gangCount++;
														agent6.gang = Agent.gangCount;
														agent6.modLeashes = 0;
														int num24 = global::UnityEngine.Random.Range(3, 5);
														if ((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 9) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 6))
														{
															text2 = this.gc.Choose<string>("Guard", "Guard2", new string[] { "Mafia", "Athlete", "Cop" });
														}
														else
														{
															text2 = this.gc.Choose<string>("Guard", "Mafia", new string[] { "Athlete", "Cop" });
														}
														for (int num25 = 0; num25 < num24; num25++)
														{
															Agent agent7 = this.gc.spawnerMain.SpawnAgent(vector, null, text2);
															agent7.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
															agent7.SetDefaultGoal("WanderFar");
															agent7.gang = Agent.gangCount;
															agent7.modLeashes = 0;
															agent7.modVigilant = 0;
															agent7.specialWalkSpeed = agent6.speedMax;
															agent7.noRandomPeopleAligned = true;
															agent7.oma.mustBeGuilty = true;
															for (int num26 = 0; num26 < this.gc.agentList.Count; num26++)
															{
																Agent agent8 = this.gc.agentList[num26];
																if (agent8.gang == agent6.gang)
																{
																	agent7.relationships.SetRelInitial(agent8, "Aligned");
																	agent8.relationships.SetRelInitial(agent7, "Aligned");
																	if (!agent8.gangMembers.Contains(agent7))
																	{
																		agent8.gangMembers.Add(agent7);
																	}
																	if (!agent7.gangMembers.Contains(agent8))
																	{
																		agent7.gangMembers.Add(agent8);
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
						else if (text == "Demolitionist")
						{
							agent.bigQuestObjectCountTotalTemp = 75;
							array[i] = true;
						}
					}
					else if (num <= 1449583599U)
					{
						if (num != 1224854243U)
						{
							if (num == 1449583599U)
							{
								if (!(text == "GangbangerB"))
								{
								}
							}
						}
						else if (text == "Hobo")
						{
							array[i] = true;
						}
					}
					else if (num != 1462935646U)
					{
						if (num == 1470281313U)
						{
							if (text == "ShapeShifter")
							{
								array[i] = true;
								array2[i] = true;
								this.bigQuestUpdateTimer[i]++;
								bool flag5 = false;
								if (this.bigQuestUpdateTimer[i] >= 10)
								{
									this.bigQuestUpdateTimer[i] = 0;
									if (agent.setUpBigQuestDetails && this.gc.loadCompleteEarly && !this.CheckIfBigQuestCompleteFloor(agent))
									{
										int num27 = 0;
										int num28 = 0;
										for (int num29 = 0; num29 < this.gc.agentList.Count; num29++)
										{
											Agent agent9 = this.gc.agentList[num29];
											if (agent9.agentName == agent.oma.bigQuestTarget1)
											{
												if (agent9.isPlayer == 0 && (!agent9.dead || agent9.teleporting) && !agent9.objectAgent && !agent9.ghost && !agent9.inhuman && !agent9.hologram && !agent9.mechEmpty && !agent9.preventsMindControl && !agent9.shapeShifter && !agent9.oma.hidden && agent9.agentName != "Assassin" && agent9.agentName != "Custom" && !agent9.QuestInvolvementFull())
												{
													num27++;
												}
											}
											else if (agent9.agentName == agent.oma.bigQuestTarget2 && agent9.isPlayer == 0 && !agent9.dead && !agent9.objectAgent && !agent9.ghost && !agent9.inhuman && !agent9.hologram && !agent9.mechEmpty && !agent9.preventsMindControl && !agent9.shapeShifter && !agent9.oma.hidden && agent9.agentName != "Assassin" && agent9.agentName != "Custom" && agent9.questEnderQuest == null && agent9.questGiverQuest == null && agent9.rescueForQuest == null)
											{
												num28++;
											}
										}
										for (int num30 = 0; num30 < this.gc.playerAgentList.Count; num30++)
										{
											Agent agent10 = this.gc.playerAgentList[num30];
											if (agent10.agentName == agent.oma.bigQuestTarget1 && agent10.possessing)
											{
												num27++;
											}
											if (agent10.agentName == agent.oma.bigQuestTarget2 && agent10.possessing)
											{
												num28++;
											}
										}
										if (num27 == 0 && num28 == 0)
										{
											agent.oma.NetworkbigQuestTarget1 = "";
											agent.oma.NetworkbigQuestTarget2 = "";
											agent.oma.bigQuestObjectCountTotal = 255;
										}
										else if ((num27 == 0 || num28 == 0) && agent.oma.bigQuestObjectCountTotal != 0)
										{
											agent.setUpBigQuestDetails = false;
											agent.oma.NetworkbigQuestTarget1 = "";
											agent.oma.NetworkbigQuestTarget2 = "";
											agent.oma.bigQuestObjectCountTotal = 255;
											flag5 = true;
										}
									}
								}
								if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
								{
									agent.setUpBigQuestDetails = true;
									List<string> list5 = new List<string>();
									List<string> list6 = new List<string>();
									List<int> list7 = new List<int>();
									List<int> list8 = new List<int>();
									for (int num31 = 0; num31 < this.gc.agentList.Count; num31++)
									{
										Agent agent11 = this.gc.agentList[num31];
										if (agent11.isPlayer == 0 && (!agent11.dead || agent11.teleporting) && !agent11.objectAgent && !agent11.ghost && !agent11.inhuman && !agent11.mechEmpty && !agent11.hologram && !agent11.preventsMindControl && !agent11.shapeShifter && !agent11.oma.hidden && agent11.agentName != "Assassin" && agent11.agentName != "Custom")
										{
											if (!agent11.QuestInvolvementFull())
											{
												if (!list5.Contains(agent11.agentName))
												{
													list5.Add(agent11.agentName);
													list7.Add(1);
												}
												else
												{
													for (int num32 = 0; num32 < list5.Count; num32++)
													{
														if (list5[num32] == agent11.agentName)
														{
															List<int> list9 = list7;
															int num4 = num32;
															int num3 = list9[num4];
															list9[num4] = num3 + 1;
															break;
														}
													}
												}
											}
											if (agent11.questEnderQuest == null && agent11.questGiverQuest == null && agent11.rescueForQuest == null)
											{
												if (!list6.Contains(agent11.agentName))
												{
													list6.Add(agent11.agentName);
													list8.Add(1);
												}
												else
												{
													for (int num33 = 0; num33 < list6.Count; num33++)
													{
														if (list6[num33] == agent11.agentName)
														{
															List<int> list10 = list8;
															int num3 = num33;
															int num4 = list10[num3];
															list10[num3] = num4 + 1;
															break;
														}
													}
												}
											}
										}
									}
									bool flag6 = false;
									bool flag7 = false;
									int num34 = 0;
									global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
									do
									{
										if (list5.Count > 0)
										{
											int num35 = global::UnityEngine.Random.Range(0, list5.Count);
											agent.oma.NetworkbigQuestTarget1 = list5[num35];
											if (list7[num35] >= 3)
											{
												flag6 = true;
											}
										}
										num34++;
									}
									while (!flag6 && num34 < 100);
									if (!flag6)
									{
										num34 = 0;
										do
										{
											if (list5.Count > 0)
											{
												int num36 = global::UnityEngine.Random.Range(0, list5.Count);
												agent.oma.NetworkbigQuestTarget1 = list5[num36];
												if (list7[num36] >= 2)
												{
													flag6 = true;
												}
											}
											num34++;
										}
										while (!flag6 && num34 < 100);
										if (!flag6)
										{
											num34 = 0;
											do
											{
												if (list5.Count > 0)
												{
													int num37 = global::UnityEngine.Random.Range(0, list5.Count);
													agent.oma.NetworkbigQuestTarget1 = list5[num37];
													if (list7[num37] >= 1)
													{
														flag6 = true;
													}
												}
												num34++;
											}
											while (!flag6 && num34 < 100);
										}
									}
									num34 = 0;
									do
									{
										if (list6.Count > 0)
										{
											int num38 = global::UnityEngine.Random.Range(0, list6.Count);
											agent.oma.NetworkbigQuestTarget2 = list6[num38];
											if (list8[num38] >= 3 && agent.oma.bigQuestTarget1 != agent.oma.bigQuestTarget2)
											{
												flag7 = true;
											}
										}
										num34++;
									}
									while (!flag7 && num34 < 100);
									if (!flag7)
									{
										num34 = 0;
										do
										{
											if (list6.Count > 0)
											{
												int num39 = global::UnityEngine.Random.Range(0, list6.Count);
												agent.oma.NetworkbigQuestTarget2 = list6[num39];
												if (list8[num39] >= 2 && agent.oma.bigQuestTarget1 != agent.oma.bigQuestTarget2)
												{
													flag7 = true;
												}
											}
											num34++;
										}
										while (!flag7 && num34 < 100);
										if (!flag7)
										{
											num34 = 0;
											do
											{
												if (list6.Count > 0)
												{
													int num40 = global::UnityEngine.Random.Range(0, list6.Count);
													agent.oma.NetworkbigQuestTarget2 = list6[num40];
													if (list8[num40] >= 1 && agent.oma.bigQuestTarget1 != agent.oma.bigQuestTarget2)
													{
														flag7 = true;
													}
												}
												num34++;
											}
											while (!flag7 && num34 < 100);
										}
									}
									if (!flag6 || !flag7)
									{
										if (this.gc.loadCompleteReally)
										{
											agent.oma.bigQuestObjectCountTotal = 255;
										}
										else
										{
											agent.oma.bigQuestObjectCountTotal = 0;
										}
									}
									else
									{
										agent.oma.bigQuestObjectCountTotal = 1;
									}
									if (flag5 && agent.oma.bigQuestTarget1 != "" && agent.oma.bigQuestTarget2 != "" && agent.oma.bigQuestTarget1 != agent.oma.bigQuestTarget2)
									{
										this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
									}
								}
							}
						}
					}
					else if (!(text == "RobotPlayer"))
					{
					}
				}
				else if (num <= 2203525375U)
				{
					if (num <= 1710937162U)
					{
						if (num <= 1628995317U)
						{
							if (num != 1516942752U)
							{
								if (num == 1628995317U)
								{
									if (text == "Cop")
									{
										array[i] = true;
									}
								}
							}
							else if (!(text == "Athlete"))
							{
							}
						}
						else if (num != 1634587502U)
						{
							if (num == 1710937162U)
							{
								if (!(text == "MechPilot"))
								{
								}
							}
						}
						else if (text == "Firefighter")
						{
							array[i] = true;
						}
					}
					else if (num <= 1990038965U)
					{
						if (num != 1714463558U)
						{
							if (num == 1990038965U)
							{
								if (text == "Comedian")
								{
									float num41 = 0f;
									float num42 = 0f;
									for (int num43 = 0; num43 < this.gc.agentList.Count; num43++)
									{
										Agent agent12 = this.gc.agentList[num43];
										if (agent12.oma.bigQuestObjectCountTotal == 0 && this.gc.loadLevel.startedSetupMore && agent12.isPlayer == 0 && (!agent12.dead || agent12.teleporting) && !agent12.objectAgent && !agent12.ghost && !agent12.inhuman && !agent12.zombified && !agent12.warZoneAgent && !agent12.oma.rioter && !agent12.mechEmpty)
										{
											num42 += 1f;
										}
										try
										{
											if (agent12.relationships.GetRelationship(agent).toldJoke != 0)
											{
												num41 += 1f;
											}
										}
										catch
										{
										}
									}
									if (this.gc.levelFeeling == "Lockdown")
									{
										agent.bigQuestObjectCountTemp = 0;
										agent.bigQuestObjectCountTotalTemp = 0;
									}
									else
									{
										agent.bigQuestObjectCountTemp = (int)num41;
										if (agent.oma.bigQuestObjectCountTotal == 0)
										{
											agent.bigQuestObjectCountTotalTemp = (int)(num42 * 0.3f);
										}
										else
										{
											agent.bigQuestObjectCountTotalTemp = agent.oma.bigQuestObjectCountTotal;
										}
									}
								}
							}
						}
						else if (text == "Slavemaster")
						{
							array[i] = true;
							array2[i] = true;
							this.bigQuestUpdateTimer[i]++;
							bool flag5 = false;
							if (this.bigQuestUpdateTimer[i] >= 10)
							{
								this.bigQuestUpdateTimer[i] = 0;
								if (agent.setUpBigQuestDetails && this.gc.loadCompleteEarly && !this.CheckIfBigQuestCompleteFloor(agent))
								{
									int num44 = 0;
									for (int num45 = 0; num45 < this.gc.agentList.Count; num45++)
									{
										Agent agent13 = this.gc.agentList[num45];
										if (agent13.agentName == agent.oma.bigQuestTarget1 && agent13.isPlayer == 0 && (!agent13.dead || agent13.teleporting) && !agent13.objectAgent && !agent13.ghost && !agent13.inhuman && !agent13.mechEmpty && !agent13.oma.hidden && agent13.agentName != "Assassin" && agent13.agentName != "Custom" && !agent13.QuestInvolvementFull())
										{
											num44++;
										}
									}
									for (int num46 = 0; num46 < this.gc.playerAgentList.Count; num46++)
									{
										Agent agent14 = this.gc.playerAgentList[num46];
										if (agent14.agentName == agent.oma.bigQuestTarget1 && agent14.possessing)
										{
											num44++;
										}
									}
									if (num44 == 0 && agent.oma.bigQuestObjectCount == 0)
									{
										agent.setUpBigQuestDetails = false;
										agent.oma.NetworkbigQuestTarget1 = "";
										agent.oma.bigQuestObjectCountTotal = 255;
										flag5 = true;
									}
								}
								List<Agent> list11 = new List<Agent>();
								for (int num47 = 0; num47 < this.gc.agentList.Count; num47++)
								{
									Agent agent15 = this.gc.agentList[num47];
									if (agent15.slaveOwners.Count > 0 && agent15.slaveOwners.Contains(agent) && agent15.agentName == agent.oma.bigQuestTarget1)
									{
										list11.Add(agent15);
									}
								}
								if (list11.Count >= 1 && agent.oma.bigQuestObjectCount == 0)
								{
									int num48 = 0;
									for (int num49 = 0; num49 < list11.Count; num49++)
									{
										Agent agent16 = list11[num49];
										if (!agent16.wantsToExit && Vector2.Distance(agent16.transform.position, this.gc.startingPoint.tr.position) < this.loadLevel.halfChunkSize)
										{
											num48++;
										}
										else if (!agent16.wantsToExit && Vector2.Distance(agent16.transform.position, this.gc.exitPoint.tr.position) < this.loadLevel.halfChunkSize)
										{
											num48++;
										}
									}
									if (num48 >= 1)
									{
										int num50 = 0;
										if (num50 < list11.Count)
										{
											Agent agent17 = list11[num50];
											agent17.wantsToExit = true;
											agent17.slaveWantsToExit = true;
										}
									}
								}
							}
							if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
							{
								agent.setUpBigQuestDetails = true;
								List<string> list12 = new List<string>();
								List<int> list13 = new List<int>();
								for (int num51 = 0; num51 < this.gc.agentList.Count; num51++)
								{
									Agent agent18 = this.gc.agentList[num51];
									if (agent18.isPlayer == 0 && (!agent18.dead || agent18.teleporting) && !agent18.objectAgent && !agent18.ghost && !agent18.inhuman && !agent18.mechEmpty && !agent18.oma.hidden && !agent18.zombified && agent18.slaveOwners.Count == 0 && agent18.agentName != "Slave" && agent18.agentName != "Assassin" && agent18.agentName != "Custom" && !agent18.QuestInvolvementFull())
									{
										if (!list12.Contains(agent18.agentName))
										{
											list12.Add(agent18.agentName);
											list13.Add(1);
										}
										else
										{
											for (int num52 = 0; num52 < list12.Count; num52++)
											{
												if (list12[num52] == agent18.agentName)
												{
													List<int> list14 = list13;
													int num3 = num52;
													int num4 = list14[num3];
													list14[num3] = num4 + 1;
													break;
												}
											}
										}
									}
								}
								bool flag8 = false;
								int num53 = 0;
								global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
								do
								{
									if (list12.Count > 0)
									{
										int num54 = global::UnityEngine.Random.Range(0, list12.Count);
										agent.oma.NetworkbigQuestTarget1 = list12[num54];
										if (list13[num54] >= 3)
										{
											flag8 = true;
										}
									}
									num53++;
								}
								while (!flag8 && num53 < 100);
								if (!flag8)
								{
									num53 = 0;
									do
									{
										if (list12.Count > 0)
										{
											int num55 = global::UnityEngine.Random.Range(0, list12.Count);
											agent.oma.NetworkbigQuestTarget1 = list12[num55];
											if (list13[num55] >= 2)
											{
												flag8 = true;
											}
										}
										num53++;
									}
									while (!flag8 && num53 < 100);
									if (!flag8)
									{
										num53 = 0;
										do
										{
											if (list12.Count > 0)
											{
												int num56 = global::UnityEngine.Random.Range(0, list12.Count);
												agent.oma.NetworkbigQuestTarget1 = list12[num56];
												if (list13[num56] >= 1)
												{
													flag8 = true;
												}
											}
											num53++;
										}
										while (!flag8 && num53 < 100);
									}
								}
								if (!flag8)
								{
									agent.oma.bigQuestObjectCountTotal = 255;
								}
								else
								{
									agent.oma.bigQuestObjectCountTotal = 1;
								}
								if (flag5 && agent.oma.bigQuestTarget1 != "")
								{
									this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
								}
							}
						}
					}
					else if (num != 2139093395U)
					{
						if (num == 2203525375U)
						{
							if (text == "Zombie")
							{
								if (this.gc.levelFeeling == "WarZone")
								{
									agent.bigQuestObjectCountTemp = 0;
									agent.bigQuestObjectCountTotalTemp = 0;
								}
								else
								{
									float num57 = 0f;
									float num58 = 0f;
									for (int num59 = 0; num59 < this.gc.agentList.Count; num59++)
									{
										Agent agent19 = this.gc.agentList[num59];
										if (agent19.oma.bigQuestObjectCountTotal == 0 && this.gc.loadLevel.startedSetupMore && agent19.isPlayer == 0 && (!agent19.dead || agent19.teleporting) && !agent19.objectAgent && !agent19.ghost && !agent19.inhuman && !agent19.zombified && !agent19.warZoneAgent && !agent19.mechEmpty)
										{
											num58 += 1f;
										}
										try
										{
											if (agent19.zombified && agent19.isPlayer == 0)
											{
												num57 += 1f;
											}
										}
										catch
										{
										}
									}
									agent.bigQuestObjectCountTemp = (int)num57;
									if (this.gc.loadCompleteEarly)
									{
										if (agent.oma.bigQuestObjectCountTotal == 0)
										{
											agent.bigQuestObjectCountTotalTemp = (int)(num58 * 0.25f);
										}
										else
										{
											agent.bigQuestObjectCountTotalTemp = agent.oma.bigQuestObjectCountTotal;
										}
									}
								}
							}
						}
					}
					else if (text == "Cannibal")
					{
						array[i] = true;
						array2[i] = true;
						if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
						{
							agent.setUpBigQuestDetails = true;
							List<string> list15 = new List<string>();
							List<int> list16 = new List<int>();
							for (int num60 = 0; num60 < this.gc.agentList.Count; num60++)
							{
								Agent agent20 = this.gc.agentList[num60];
								if (agent20.isPlayer == 0 && (!agent20.dead || agent20.teleporting) && !agent20.objectAgent && !agent20.ghost && !agent20.zombified && !agent20.originalWerewolf && !agent20.oma.secretWerewolf && !agent20.inhuman && !agent20.mechEmpty && !agent20.mechFilled && agent20.agentName != "Slave" && !agent20.cantCannibalize && !agent20.oma.hidden && agent20.agentName != "Assassin" && agent20.agentName != "Werewolf" && agent20.agentName != "Custom" && !agent20.QuestInvolvementFull())
								{
									if (!list15.Contains(agent20.agentName))
									{
										list15.Add(agent20.agentName);
										list16.Add(1);
									}
									else
									{
										for (int num61 = 0; num61 < list15.Count; num61++)
										{
											if (list15[num61] == agent20.agentName)
											{
												List<int> list17 = list16;
												int num4 = num61;
												int num3 = list17[num4];
												list17[num4] = num3 + 1;
												break;
											}
										}
									}
								}
							}
							bool flag9 = false;
							int num62 = 0;
							do
							{
								if (list15.Count > 0)
								{
									int num63 = global::UnityEngine.Random.Range(0, list15.Count);
									agent.oma.NetworkbigQuestTarget1 = list15[num63];
									if (list16[num63] >= 3 && list16[num63] <= 12)
									{
										flag9 = true;
									}
								}
								num62++;
							}
							while (!flag9 && num62 < 100);
							if (!flag9)
							{
								num62 = 0;
								do
								{
									if (list15.Count > 0)
									{
										int num64 = global::UnityEngine.Random.Range(0, list15.Count);
										agent.oma.NetworkbigQuestTarget1 = list15[num64];
										if (list16[num64] >= 2 && list16[num64] <= 16)
										{
											flag9 = true;
										}
									}
									num62++;
								}
								while (!flag9 && num62 < 100);
								if (!flag9)
								{
									num62 = 0;
									do
									{
										if (list15.Count > 0)
										{
											int num65 = global::UnityEngine.Random.Range(0, list15.Count);
											agent.oma.NetworkbigQuestTarget1 = list15[num65];
											if (list16[num65] >= 1)
											{
												flag9 = true;
											}
										}
										num62++;
									}
									while (!flag9 && num62 < 100);
								}
							}
							if (!flag9)
							{
								agent.oma.bigQuestObjectCountTotal = 255;
							}
							else
							{
								agent.oma.bigQuestObjectCountTotal = 1;
							}
							if (this.gc.levelFeeling == "Zombies")
							{
								agent.oma.NetworkbigQuestTarget1 = "x";
								agent.oma.NetworkbigQuestObjectCount = 0;
								agent.oma.bigQuestObjectCountTotal = 0;
							}
						}
						this.bigQuestUpdateTimer[i]++;
						if (this.bigQuestUpdateTimer[i] >= 10)
						{
							this.bigQuestUpdateTimer[i] = 0;
							bool flag10 = false;
							for (int num66 = 0; num66 < this.gc.agentList.Count; num66++)
							{
								Agent agent21 = this.gc.agentList[num66];
								if (agent21.agentName == agent.oma.bigQuestTarget1 && agent21.isPlayer == 0 && !agent21.disappeared && !agent21.zombified && !agent21.objectAgent && !agent21.ghost)
								{
									flag10 = true;
									break;
								}
							}
							if (!flag10 && agent.oma.bigQuestObjectCountTotal != 0 && agent.oma.bigQuestObjectCount == 0)
							{
								agent.oma.bigQuestObjectCountTotal = 255;
							}
						}
					}
				}
				else if (num <= 3045026972U)
				{
					if (num <= 2714643965U)
					{
						if (num != 2445658930U)
						{
							if (num == 2714643965U)
							{
								if (text == "Bouncer")
								{
									array[i] = true;
								}
							}
						}
						else if (text == "Doctor")
						{
							array[i] = true;
						}
					}
					else if (num != 3007604652U)
					{
						if (num == 3045026972U)
						{
							if (text == "Werewolf")
							{
								agent.bigQuestObjectCountTotalTemp = 5;
								array[i] = true;
							}
						}
					}
					else if (text == "Bartender")
					{
						agent.bigQuestObjectCountTotalTemp = 5;
						array[i] = true;
					}
				}
				else if (num <= 3515770382U)
				{
					if (num != 3447164501U)
					{
						if (num == 3515770382U)
						{
							if (text == "Guard")
							{
								bool flag11 = false;
								bool flag12 = false;
								for (int num67 = 0; num67 < this.gc.agentList.Count; num67++)
								{
									if (this.gc.agentList[num67].oma.guardTarget)
									{
										relStatus relCode2 = this.gc.agentList[num67].relationships.GetRelCode(agent);
										if (this.gc.agentList[num67].dead || relCode2 == relStatus.Hostile || relCode2 == relStatus.Annoyed)
										{
											bool flag13 = false;
											for (int num68 = 0; num68 < this.gc.agentList.Count; num68++)
											{
												if (this.gc.agentList[num68].guardTargetKill)
												{
													flag13 = true;
													break;
												}
											}
											if (!flag13)
											{
												if (this.gc.agentList[num67].startingChunk != 0)
												{
													this.triedBigQuestChunks.Add(this.gc.agentList[num67].startingChunk);
												}
												if (this.triedBigQuestChunks.Count == 0)
												{
													this.triedBigQuestChunks.Add(9999);
												}
												this.gc.agentList[num67].oma.guardTarget = false;
												if (this.gc.agentList[num67].nonQuestObjectMarker != null)
												{
													global::UnityEngine.Object.Destroy(this.gc.agentList[num67].nonQuestObjectMarker.gameObject);
												}
												if (this.gc.multiplayerMode && this.gc.serverPlayer)
												{
													this.gc.playerAgent.objectMult.CallRpcDestroyQuestMarker(this.gc.agentList[num67].objectNetID);
												}
												List<Agent> list18 = new List<Agent>();
												List<int> list19 = new List<int>();
												if (this.gc.serverPlayer)
												{
													if (!this.gc.loadLevel.LevelContainsMayor() && (!(this.gc.levelFeeling == "WarZone") || this.gc.levelTheme != 2) && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "Ooze")
													{
														for (int num69 = 0; num69 < this.gc.agentList.Count; num69++)
														{
															Agent agent22 = this.gc.agentList[num69];
															if (agent22.isPlayer == 0 && !agent22.dead && !agent22.objectAgent && !agent22.oma.rioter && !agent22.ghost && !agent22.inhuman && !agent22.beast && !agent22.zombified && !agent22.mechEmpty && !agent22.oma.hidden && !agent22.oma.guardTarget && agent22.agentName != "Assassin" && agent22.agentName != "Custom" && agent22.agentName != "Cannibal" && agent22.agentName != "Guard" && agent22.agentName != "Guard2" && agent22.agentName != "Bouncer" && !agent22.arsonist && !agent22.oma.secretWerewolf && agent22.hasStartingChunkReal && agent22.ownerID != 0 && (agent22.startingChunk != this.gc.agentList[num67].startingChunk || agent22.startingChunk == 0) && (agent22.oma.modProtectsProperty == 0 || (agent22.oma.modProtectsProperty == 2 && i > 0)))
															{
																relStatus relCode3 = agent22.relationships.GetRelCode(agent);
																if (!agent22.QuestInvolvementFull() && relCode3 != relStatus.Annoyed && relCode3 != relStatus.Hostile && !this.triedBigQuestChunks.Contains(agent22.startingChunk))
																{
																	list18.Add(agent22);
																	if (!list19.Contains(agent22.startingChunk))
																	{
																		list19.Add(agent22.startingChunk);
																	}
																}
															}
														}
														if (list19.Count > 0 && (list19.Count >= 3 || !this.guardTargetCheck || this.gc.levelTheme == 2) && (list19.Count >= 2 || !this.guardTargetCheck || this.gc.levelTheme != 2))
														{
															global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
															int num70 = global::UnityEngine.Random.Range(0, list18.Count);
															Agent agent23 = list18[num70];
															agent23.oma.guardTarget = true;
															agent.oma.NetworkbigQuestTarget1 = "x";
															agent23.isBigQuestObject = true;
															agent23.bigQuestType = agent.bigQuest;
															bool flag14 = false;
															for (int num71 = 0; num71 < this.gc.playerAgentList.Count; num71++)
															{
																if (this.gc.playerAgentList[num71].bigQuest == "Guard" && this.gc.playerAgentList[num71].localPlayer)
																{
																	flag14 = true;
																	break;
																}
															}
															if (flag14)
															{
																agent23.showBigQuestMarker = true;
																agent23.bigQuestMarkerAlwaysSeen = true;
																agent23.SpawnNewMapMarker();
															}
															if (this.gc.serverPlayer)
															{
																agent23.agentInteractions.BecomeFriendlyWithAlliesAllInChunk(agent23, agent);
															}
															if (this.gc.multiplayerMode)
															{
																Debug.Log("MULT");
																this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent23.objectNetID, "Guard", false);
															}
															for (int num72 = 0; num72 < this.gc.playerAgentList.Count; num72++)
															{
																if (this.gc.playerAgentList[num72].bigQuest == "Guard")
																{
																	this.gc.spawnerMain.SpawnStatusText(this.gc.playerAgentList[num72], "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
																}
															}
															string text3 = "Guard Target: ";
															Agent agent24 = agent23;
															Debug.Log(text3 + ((agent24 != null) ? agent24.ToString() : null));
														}
														else if (this.gc.loadCompleteReally && !this.guardTargetCheck)
														{
															Debug.Log("Guard Target Fail");
															for (int num73 = 0; num73 < this.gc.playerAgentList.Count; num73++)
															{
																if (this.gc.playerAgentList[num73].bigQuest == "Guard")
																{
																	this.gc.spawnerMain.SpawnStatusText(this.gc.playerAgentList[num73], "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
																	this.gc.playerAgentList[num73].oma.NetworkbigQuestTarget1 = "";
																	if (agent.oma.bigQuestObjectCountTotal > 0)
																	{
																		agent.bigQuestObjectCountTotalTemp = 88;
																		agent.oma.bigQuestObjectCountTotal = 88;
																	}
																}
															}
														}
													}
													Debug.Log("Set Guard Target");
												}
											}
										}
										flag11 = true;
									}
									else if (this.gc.agentList[num67].guardTargetKill)
									{
										flag12 = true;
										break;
									}
								}
								if (flag11 && !flag12)
								{
									if (this.numGuardSequence != 0)
									{
										agent.bigQuestObjectCountTotalTemp = this.numGuardSequence;
									}
									else
									{
										agent.bigQuestObjectCountTemp = 0;
										agent.bigQuestObjectCountTotalTemp = 99;
									}
								}
								else if (!flag11 && !flag12 && this.triedBigQuestChunks.Count > 0)
								{
									agent.bigQuestObjectCountTotalTemp = this.numGuardSequence;
								}
								else if (this.numGuardSequence != 0)
								{
									agent.bigQuestObjectCountTotalTemp = this.numGuardSequence;
								}
								if (agent.oma.bigQuestObjectCountTotal == 88)
								{
									agent.bigQuestObjectCountTotalTemp = 88;
								}
							}
						}
					}
					else if (!(text == "Soldier"))
					{
					}
				}
				else if (num != 3705551377U)
				{
					if (num == 3843132479U)
					{
						if (text == "Wrestler")
						{
							array[i] = true;
							array2[i] = true;
							this.bigQuestUpdateTimer[i]++;
							bool flag5 = false;
							if (this.bigQuestUpdateTimer[i] >= 10)
							{
								this.bigQuestUpdateTimer[i] = 0;
								if (agent.setUpBigQuestDetails && this.gc.loadCompleteEarly && !this.CheckIfBigQuestCompleteFloor(agent))
								{
									int num74 = 0;
									for (int num75 = 0; num75 < this.gc.agentList.Count; num75++)
									{
										Agent agent25 = this.gc.agentList[num75];
										if (agent25.agentName == agent.oma.bigQuestTarget1 && agent25.isPlayer == 0 && (!agent25.dead || agent25.teleporting) && !agent25.objectAgent && !agent25.ghost && !agent25.inhuman && !agent25.mechEmpty && !agent25.oma.rioter && !agent25.QuestInvolvementFull())
										{
											num74++;
										}
									}
									for (int num76 = 0; num76 < this.gc.playerAgentList.Count; num76++)
									{
										Agent agent26 = this.gc.playerAgentList[num76];
										if (agent26.agentName == agent.oma.bigQuestTarget1 && agent26.possessing)
										{
											num74++;
										}
									}
									if (num74 == 0 && agent.oma.bigQuestObjectCountTotal != 0)
									{
										agent.setUpBigQuestDetails = false;
										agent.oma.NetworkbigQuestTarget1 = "";
										agent.oma.bigQuestObjectCountTotal = 255;
										flag5 = true;
									}
								}
							}
							if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
							{
								agent.setUpBigQuestDetails = true;
								List<string> list20 = new List<string>();
								List<int> list21 = new List<int>();
								List<bool> list22 = new List<bool>();
								for (int num77 = 0; num77 < this.gc.agentList.Count; num77++)
								{
									Agent agent27 = this.gc.agentList[num77];
									if (agent27.isPlayer == 0 && (!agent27.dead || agent27.teleporting) && !agent27.objectAgent && !agent27.ghost && !agent27.cantChallengeToFight && agent27.oma.modProtectsProperty == 0 && agent27.inventory.equippedWeapon.weaponCode == weaponType.WeaponMelee && agent27.prisoner == 0 && !agent27.oma.rioter && (!agent27.enforcer || !(this.gc.levelFeeling == "Lockdown")) && (agent27.startingChunk != 0 || !(this.gc.levelFeeling == "Zombies")) && agent27.slaveOwners.Count == 0 && !agent27.oma.hidden && agent27.agentName != "Assassin" && agent27.agentName != "Custom" && !agent27.QuestInvolvementFull())
									{
										if (!list20.Contains(agent27.agentName))
										{
											list20.Add(agent27.agentName);
											list21.Add(1);
											list22.Add(agent27.canChallengeToFight);
										}
										else
										{
											for (int num78 = 0; num78 < list20.Count; num78++)
											{
												if (list20[num78] == agent27.agentName)
												{
													List<int> list23 = list21;
													int num4 = num78;
													int num3 = list23[num4];
													list23[num4] = num3 + 1;
													break;
												}
											}
										}
									}
								}
								List<string> list24 = new List<string>();
								List<int> list25 = new List<int>();
								bool flag15 = false;
								for (int num79 = 0; num79 < list20.Count; num79++)
								{
									string text4 = list20[num79];
									if (list22[num79])
									{
										list24.Add(list20[num79]);
										list25.Add(list21[num79]);
										flag15 = true;
									}
								}
								bool flag16 = false;
								global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
								if (flag15)
								{
									if (list24.Count > 0)
									{
										int num80 = global::UnityEngine.Random.Range(0, list24.Count);
										agent.oma.NetworkbigQuestTarget1 = list24[num80];
										flag16 = true;
									}
								}
								else
								{
									int num81 = 0;
									do
									{
										if (list20.Count > 0)
										{
											int num82 = global::UnityEngine.Random.Range(0, list20.Count);
											agent.oma.NetworkbigQuestTarget1 = list20[num82];
											if (list21[num82] >= 3)
											{
												flag16 = true;
											}
										}
										num81++;
									}
									while (!flag16 && num81 < 100);
									if (!flag16)
									{
										num81 = 0;
										do
										{
											if (list20.Count > 0)
											{
												int num83 = global::UnityEngine.Random.Range(0, list20.Count);
												agent.oma.NetworkbigQuestTarget1 = list20[num83];
												if (list21[num83] >= 2)
												{
													flag16 = true;
												}
											}
											num81++;
										}
										while (!flag16 && num81 < 100);
										if (!flag16)
										{
											num81 = 0;
											do
											{
												if (list20.Count > 0)
												{
													int num84 = global::UnityEngine.Random.Range(0, list20.Count);
													agent.oma.NetworkbigQuestTarget1 = list20[num84];
													if (list21[num84] >= 1)
													{
														flag16 = true;
													}
												}
												num81++;
											}
											while (!flag16 && num81 < 100);
										}
									}
								}
								if (!flag16)
								{
									if (this.gc.loadCompleteReally)
									{
										agent.oma.bigQuestObjectCountTotal = 255;
									}
									else
									{
										agent.oma.bigQuestObjectCountTotal = 0;
									}
								}
								else
								{
									agent.oma.bigQuestObjectCountTotal = 1;
								}
								if (flag5 && agent.oma.bigQuestTarget1 != "")
								{
									this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
								}
							}
						}
					}
				}
				else if (text == "Scientist")
				{
					array[i] = true;
					array2[i] = true;
					this.bigQuestUpdateTimer[i]++;
					bool flag5 = false;
					if (this.bigQuestUpdateTimer[i] >= 10)
					{
						this.bigQuestUpdateTimer[i] = 0;
						if (agent.setUpBigQuestDetails && this.gc.loadCompleteEarly && !this.CheckIfBigQuestCompleteFloor(agent))
						{
							int num85 = 0;
							for (int num86 = 0; num86 < this.gc.agentList.Count; num86++)
							{
								Agent agent28 = this.gc.agentList[num86];
								if (agent28.agentName == agent.oma.bigQuestTarget1 && agent28.isPlayer == 0 && (!agent28.dead || agent28.teleporting) && !agent28.objectAgent && !agent28.ghost && !agent28.inhuman && !agent28.mechEmpty && !agent28.mechFilled && !agent28.oma.hidden && agent28.agentName != "Assassin" && agent28.agentName != "Custom" && !agent28.QuestInvolvementFull())
								{
									num85++;
								}
							}
							for (int num87 = 0; num87 < this.gc.playerAgentList.Count; num87++)
							{
								Agent agent29 = this.gc.playerAgentList[num87];
								if (agent29.agentName == agent.oma.bigQuestTarget1 && agent29.possessing)
								{
									num85++;
								}
							}
							if (num85 == 0 && agent.oma.bigQuestObjectCountTotal != 0)
							{
								agent.setUpBigQuestDetails = false;
								agent.oma.NetworkbigQuestTarget1 = "";
								agent.oma.bigQuestObjectCountTotal = 255;
								flag5 = true;
							}
						}
					}
					if (this.gc.loadLevel.LevelContainsMayor())
					{
						agent.setUpBigQuestDetails = true;
					}
					else if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
					{
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
						if (!flag5)
						{
							Vector2 vector2 = Vector2.zero;
							int num88 = 0;
							do
							{
								vector2 = this.gc.tileInfo.FindRandLocationGeneral(2f);
								if (vector2 != Vector2.zero)
								{
									this.gc.tileInfo.GetTileData(vector2);
								}
								if (vector2 != Vector2.zero)
								{
									if (this.gc.tileInfo.WaterNearby(vector2))
									{
										vector2 = Vector2.zero;
									}
									if (this.gc.tileInfo.IceNearby(vector2))
									{
										vector2 = Vector2.zero;
									}
									if (this.gc.tileInfo.BridgeNearby(vector2))
									{
										vector2 = Vector2.zero;
									}
								}
								num88++;
							}
							while ((vector2 == Vector2.zero || Vector2.Distance(vector2, this.gc.playerAgent.tr.position) < 5f) && num88 < 100);
							if (vector2 == Vector2.zero)
							{
								num88 = 0;
								do
								{
									vector2 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
									if (vector2 != Vector2.zero)
									{
										this.gc.tileInfo.GetTileData(vector2);
										if (this.gc.tileInfo.GetTileData(new Vector2(vector2.x, vector2.y + 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector2.x + 0.64f, vector2.y)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector2.x, vector2.y - 0.64f)).owner == 0 && this.gc.tileInfo.GetTileData(new Vector2(vector2.x - 0.64f, vector2.y)).owner == 0)
										{
											vector2 = Vector2.zero;
										}
										if (!this.gc.tileInfo.IsOverlapping(new Vector2(vector2.x, vector2.y + 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector2.x, vector2.y - 0.64f), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector2.x + 0.64f, vector2.y), "Wall") && !this.gc.tileInfo.IsOverlapping(new Vector2(vector2.x - 0.64f, vector2.y), "Wall"))
										{
											vector2 = Vector2.zero;
										}
										if (this.gc.tileInfo.IsOverlapping(vector2, "ObjectRealSprite", 0.64f))
										{
											vector2 = Vector2.zero;
										}
										if (this.gc.tileInfo.DestroyIfBetweenWalls(vector2))
										{
											vector2 = Vector2.zero;
										}
									}
									num88++;
								}
								while ((vector2 == Vector2.zero || Vector2.Distance(vector2, this.gc.playerAgent.tr.position) < 2f) && num88 < 100);
								if (vector2 == Vector2.zero)
								{
									num88 = 0;
									do
									{
										vector2 = this.gc.tileInfo.FindRandLocationGeneral();
										if (vector2 != Vector2.zero)
										{
											this.gc.tileInfo.GetTileData(vector2);
										}
										if (vector2 != Vector2.zero)
										{
											if (this.gc.tileInfo.WaterNearby(vector2))
											{
												vector2 = Vector2.zero;
											}
											if (this.gc.tileInfo.IceNearby(vector2))
											{
												vector2 = Vector2.zero;
											}
											if (this.gc.tileInfo.BridgeNearby(vector2))
											{
												vector2 = Vector2.zero;
											}
										}
										num88++;
									}
									while ((vector2 == Vector2.zero || Vector2.Distance(vector2, this.gc.playerAgent.tr.position) < 5f) && num88 < 100);
								}
								if (vector2 != Vector2.zero)
								{
									Crate component = this.gc.spawnerMain.spawnObjectReal(vector2, null, "Crate").GetComponent<Crate>();
									if (this.gc.tileInfo.GetTileData(new Vector2(vector2.x, vector2.y + 0.64f)).owner != 0)
									{
										component.direction = "S";
									}
									else if (this.gc.tileInfo.GetTileData(new Vector2(vector2.x, vector2.y - 0.64f)).owner != 0)
									{
										component.direction = "N";
									}
									else if (this.gc.tileInfo.GetTileData(new Vector2(vector2.x + 0.64f, vector2.y)).owner != 0)
									{
										component.direction = "W";
									}
									else if (this.gc.tileInfo.GetTileData(new Vector2(vector2.x - 0.64f, vector2.y)).owner != 0)
									{
										component.direction = "E";
									}
									component.ShiftTowardWalls(component.direction);
									component.supplyCrate = "Scientist";
									component.scientistForBigQuest = agent;
									component.AddSuppliesLate();
									component.GetComponent<GraphUpdateScene>().Apply();
									if (this.gc.loadCompleteReally)
									{
										this.gc.spawnerMain.SpawnParticleEffect("Spawn", component.tr.position, 0f);
										this.gc.audioHandler.Play(component, "Spawn");
									}
								}
							}
							else
							{
								Crate component2 = this.gc.spawnerMain.spawnObjectReal(vector2, null, "Crate").GetComponent<Crate>();
								component2.supplyCrate = "Scientist";
								component2.scientistForBigQuest = agent;
								component2.AddSuppliesLate();
								component2.GetComponent<GraphUpdateScene>().Apply();
								if (this.gc.loadCompleteReally)
								{
									this.gc.spawnerMain.SpawnParticleEffect("Spawn", component2.tr.position, 0f);
									this.gc.audioHandler.Play(component2, "Spawn");
								}
							}
						}
						agent.setUpBigQuestDetails = true;
						List<string> list26 = new List<string>();
						List<int> list27 = new List<int>();
						List<bool> list28 = new List<bool>();
						for (int num89 = 0; num89 < this.gc.agentList.Count; num89++)
						{
							Agent agent30 = this.gc.agentList[num89];
							if (agent30.isPlayer == 0 && (!agent30.dead || agent30.teleporting) && !agent30.objectAgent && !agent30.ghost && !agent30.preventStatusEffects && !agent30.inhuman && !agent30.mechEmpty && !agent30.oma.hidden && agent30.agentName != "Assassin" && agent30.agentName != "Custom" && !agent30.QuestInvolvementFull())
							{
								if (!list26.Contains(agent30.agentName))
								{
									list26.Add(agent30.agentName);
									list27.Add(1);
									list28.Add(agent30.canChallengeToFight);
								}
								else
								{
									for (int num90 = 0; num90 < list26.Count; num90++)
									{
										if (list26[num90] == agent30.agentName)
										{
											List<int> list29 = list27;
											int num3 = num90;
											int num4 = list29[num3];
											list29[num3] = num4 + 1;
											break;
										}
									}
								}
							}
						}
						List<string> list30 = new List<string>();
						List<int> list31 = new List<int>();
						bool flag17 = false;
						for (int num91 = 0; num91 < list26.Count; num91++)
						{
							string text5 = list26[num91];
							if (list28[num91])
							{
								list30.Add(list26[num91]);
								list31.Add(list27[num91]);
								flag17 = true;
							}
						}
						bool flag18 = false;
						if (flag17)
						{
							if (list30.Count > 0)
							{
								int num92 = global::UnityEngine.Random.Range(0, list30.Count);
								agent.oma.NetworkbigQuestTarget1 = list30[num92];
								flag18 = true;
							}
						}
						else
						{
							int num93 = 0;
							do
							{
								if (list26.Count > 0)
								{
									int num94 = global::UnityEngine.Random.Range(0, list26.Count);
									agent.oma.NetworkbigQuestTarget1 = list26[num94];
									if (list27[num94] >= 3)
									{
										flag18 = true;
									}
								}
								num93++;
							}
							while (!flag18 && num93 < 100);
							if (!flag18)
							{
								num93 = 0;
								do
								{
									if (list26.Count > 0)
									{
										int num95 = global::UnityEngine.Random.Range(0, list26.Count);
										agent.oma.NetworkbigQuestTarget1 = list26[num95];
										if (list27[num95] >= 2)
										{
											flag18 = true;
										}
									}
									num93++;
								}
								while (!flag18 && num93 < 100);
								if (!flag18)
								{
									num93 = 0;
									do
									{
										if (list26.Count > 0)
										{
											int num96 = global::UnityEngine.Random.Range(0, list26.Count);
											agent.oma.NetworkbigQuestTarget1 = list26[num96];
											if (list27[num96] >= 1)
											{
												flag18 = true;
											}
										}
										num93++;
									}
									while (!flag18 && num93 < 100);
								}
							}
						}
						if (!flag18)
						{
							if (this.gc.loadCompleteReally)
							{
								agent.oma.bigQuestObjectCountTotal = 255;
							}
							else
							{
								agent.oma.bigQuestObjectCountTotal = 0;
							}
						}
						else
						{
							agent.oma.bigQuestObjectCountTotal = 1;
						}
						if (flag5 && agent.oma.bigQuestTarget1 != "")
						{
							this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
						}
					}
				}
			}
		}
		for (int num97 = 0; num97 < this.bigQuestObjectList.Count; num97++)
		{
			PlayfieldObject playfieldObject = this.bigQuestObjectList[num97];
			string text = playfieldObject.bigQuestType;
			if (text != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 1166091524U)
				{
					if (num <= 210446469U)
					{
						if (num != 91979255U)
						{
							if (num == 210446469U)
							{
								if (text == "Gorilla")
								{
									Agent agent31 = (Agent)playfieldObject;
									bool flag19 = false;
									if ((agent31.prisoner == 0 || agent31.prisonEscape != 0 || agent31.dead || agent31.zombified) && agent31.ownerID == 0)
									{
										flag19 = true;
									}
									for (int num98 = 0; num98 < this.gc.playerAgentList.Count; num98++)
									{
										Agent agent32 = this.gc.playerAgentList[num98];
										if (agent32.bigQuest == playfieldObject.bigQuestType)
										{
											agent32.bigQuestObjectCountTotalTemp++;
											if (flag19)
											{
												agent32.bigQuestObjectCountTemp++;
												if (agent31.nonQuestObjectMarker != null)
												{
													string text6 = "Destroy QuestMarker for: ";
													Agent agent33 = agent31;
													Debug.Log(text6 + ((agent33 != null) ? agent33.ToString() : null) + " - " + playfieldObject.bigQuestType);
													global::UnityEngine.Object.Destroy(agent31.nonQuestObjectMarker.gameObject);
												}
												if (!agent31.removedBigQuestMarkerSpecial && this.gc.multiplayerMode)
												{
													agent31.removedBigQuestMarkerSpecial = true;
													this.gc.playerAgent.objectMult.CallRpcDestroyQuestMarker(agent31.objectNetID);
												}
											}
										}
									}
								}
							}
						}
						else if (text == "Gangbanger")
						{
							Agent agent31 = (Agent)playfieldObject;
							bool flag19 = false;
							if ((agent31.dead && (!agent31.resurrect || agent31.zombified) && !agent31.teleporting) || agent31.zombified)
							{
								flag19 = true;
							}
							for (int num99 = 0; num99 < this.gc.playerAgentList.Count; num99++)
							{
								Agent agent34 = this.gc.playerAgentList[num99];
								if (agent34.bigQuest == playfieldObject.bigQuestType)
								{
									agent34.bigQuestObjectCountTotalTemp++;
									if (flag19)
									{
										agent34.bigQuestObjectCountTemp++;
									}
								}
							}
						}
					}
					else if (num != 346169229U)
					{
						if (num != 571505763U)
						{
							if (num == 1166091524U)
							{
								if (text == "Assassin")
								{
									Agent agent31 = (Agent)playfieldObject;
									bool flag19 = false;
									if ((agent31.dead && (!agent31.resurrect || agent31.zombified) && !agent31.teleporting) || agent31.zombified)
									{
										flag19 = true;
									}
									for (int num100 = 0; num100 < this.gc.playerAgentList.Count; num100++)
									{
										Agent agent35 = this.gc.playerAgentList[num100];
										if (agent35.bigQuest == playfieldObject.bigQuestType)
										{
											agent35.bigQuestObjectCountTotalTemp++;
											if (flag19)
											{
												agent35.bigQuestObjectCountTemp++;
											}
										}
									}
								}
							}
						}
						else if (text == "Thief")
						{
							ObjectReal objectReal4 = (ObjectReal)playfieldObject;
							bool flag19 = false;
							if (objectReal4.objectInvDatabase.isEmpty() || objectReal4.destroyed)
							{
								flag19 = true;
							}
							for (int num101 = 0; num101 < this.gc.playerAgentList.Count; num101++)
							{
								Agent agent36 = this.gc.playerAgentList[num101];
								if (agent36.bigQuest == playfieldObject.bigQuestType)
								{
									agent36.bigQuestObjectCountTotalTemp++;
									if (flag19)
									{
										agent36.bigQuestObjectCountTemp++;
									}
									if (agent36.bigQuestObjectCountTotalTemp >= 3)
									{
										agent36.bigQuestObjectCountTotalTemp = 3;
									}
								}
							}
						}
					}
					else if (text == "Vampire")
					{
						Agent agent31 = (Agent)playfieldObject;
						bool flag19 = false;
						if ((agent31.dead && (!agent31.resurrect || agent31.zombified) && !agent31.teleporting) || agent31.zombified)
						{
							flag19 = true;
						}
						for (int num102 = 0; num102 < this.gc.playerAgentList.Count; num102++)
						{
							Agent agent37 = this.gc.playerAgentList[num102];
							if (agent37.bigQuest == playfieldObject.bigQuestType)
							{
								agent37.bigQuestObjectCountTotalTemp++;
								if (flag19)
								{
									agent37.bigQuestObjectCountTemp++;
								}
							}
						}
					}
				}
				else if (num <= 1516942752U)
				{
					if (num != 1449583599U)
					{
						if (num != 1462935646U)
						{
							if (num == 1516942752U)
							{
								if (text == "Athlete")
								{
									ObjectReal objectReal4 = (ObjectReal)playfieldObject;
									bool flag19 = false;
									if (objectReal4.destroyed)
									{
										flag19 = true;
									}
									for (int num103 = 0; num103 < this.gc.playerAgentList.Count; num103++)
									{
										Agent agent38 = this.gc.playerAgentList[num103];
										if (agent38.bigQuest == playfieldObject.bigQuestType && agent38.oma.bigQuestTarget1 == playfieldObject.objectName)
										{
											agent38.bigQuestObjectCountTotalTemp++;
											if (flag19)
											{
												agent38.bigQuestObjectCountTemp++;
											}
										}
									}
								}
							}
						}
						else if (text == "RobotPlayer")
						{
							ObjectReal objectReal4 = (ObjectReal)playfieldObject;
							bool flag19 = false;
							if (!objectReal4.functional)
							{
								flag19 = true;
							}
							for (int num104 = 0; num104 < this.gc.playerAgentList.Count; num104++)
							{
								Agent agent39 = this.gc.playerAgentList[num104];
								if (agent39.bigQuest == playfieldObject.bigQuestType)
								{
									agent39.bigQuestObjectCountTotalTemp++;
									if (flag19)
									{
										agent39.bigQuestObjectCountTemp++;
									}
								}
							}
						}
					}
					else if (text == "GangbangerB")
					{
						Agent agent31 = (Agent)playfieldObject;
						bool flag19 = false;
						if ((agent31.dead && (!agent31.resurrect || agent31.zombified) && !agent31.teleporting) || agent31.zombified)
						{
							flag19 = true;
						}
						for (int num105 = 0; num105 < this.gc.playerAgentList.Count; num105++)
						{
							Agent agent40 = this.gc.playerAgentList[num105];
							if (agent40.bigQuest == playfieldObject.bigQuestType)
							{
								agent40.bigQuestObjectCountTotalTemp++;
								if (flag19)
								{
									agent40.bigQuestObjectCountTemp++;
								}
							}
						}
					}
				}
				else if (num != 1710937162U)
				{
					if (num != 3447164501U)
					{
						if (num == 3515770382U)
						{
							if (text == "Guard")
							{
								Agent agent31 = (Agent)playfieldObject;
								bool flag19 = false;
								if ((agent31.dead && (!agent31.resurrect || agent31.zombified) && !agent31.teleporting) || agent31.zombified)
								{
									flag19 = true;
								}
								for (int num106 = 0; num106 < this.gc.playerAgentList.Count; num106++)
								{
									Agent agent41 = this.gc.playerAgentList[num106];
									if (agent41.bigQuest == playfieldObject.bigQuestType && flag19)
									{
										agent41.bigQuestObjectCountTemp++;
									}
								}
							}
						}
					}
					else if (text == "Soldier")
					{
						ObjectReal objectReal4 = (ObjectReal)playfieldObject;
						bool flag19 = false;
						if (objectReal4.destroyed)
						{
							flag19 = true;
						}
						for (int num107 = 0; num107 < this.gc.playerAgentList.Count; num107++)
						{
							Agent agent42 = this.gc.playerAgentList[num107];
							if (agent42.bigQuest == playfieldObject.bigQuestType)
							{
								agent42.bigQuestObjectCountTotalTemp++;
								if (flag19)
								{
									agent42.bigQuestObjectCountTemp++;
								}
							}
						}
					}
				}
				else if (text == "MechPilot")
				{
					Agent agent31 = (Agent)playfieldObject;
					bool flag19 = false;
					if ((agent31.dead && (!agent31.resurrect || agent31.zombified) && !agent31.teleporting) || agent31.zombified)
					{
						flag19 = true;
					}
					for (int num108 = 0; num108 < this.gc.playerAgentList.Count; num108++)
					{
						Agent agent43 = this.gc.playerAgentList[num108];
						if (agent43.bigQuest == playfieldObject.bigQuestType)
						{
							agent43.bigQuestObjectCountTotalTemp++;
							if (agent43.bigQuestObjectCountTotalTemp > 25)
							{
								agent43.bigQuestObjectCountTotalTemp = 25;
							}
							if (flag19)
							{
								agent43.bigQuestObjectCountTemp++;
							}
						}
					}
				}
			}
		}
		for (int num109 = 0; num109 < this.gc.playerAgentList.Count; num109++)
		{
			Agent agent44 = this.gc.playerAgentList[num109];
			if (!array[num109] && agent44.bigQuestObjectCountTemp != agent44.oma.bigQuestObjectCount)
			{
				agent44.oma.NetworkbigQuestObjectCount = agent44.bigQuestObjectCountTemp;
			}
			if (!array2[num109] && agent44.bigQuestObjectCountTotalTemp != agent44.oma.bigQuestObjectCountTotal)
			{
				agent44.oma.bigQuestObjectCountTotal = agent44.bigQuestObjectCountTotalTemp;
			}
			if (!agent44.completingBigQuestLevel && !agent44.failingBigQuestLevel)
			{
				if (!agent44.completedBigQuestLevel)
				{
					if (agent44.oma.bigQuestObjectCountTotal != 0)
					{
						if (this.CheckIfBigQuestCompleteFloor(agent44))
						{
							base.StartCoroutine(this.SpawnBigQuestCompletedText(agent44));
						}
					}
					else if (this.BigQuestBasedOnTotal(agent44) && this.CheckIfBigQuestCompleteFloor(agent44))
					{
						base.StartCoroutine(this.SpawnBigQuestCompletedText(agent44));
					}
				}
				else if (!this.CheckIfBigQuestCompleteFloor(agent44))
				{
					base.StartCoroutine(this.SpawnBigQuestFailedText(agent44));
				}
			}
		}
	}

	private IEnumerator SpawnBigQuestCompletedText(Agent myPlayer)
	{
		myPlayer.completingBigQuestLevel = true;
		yield return new WaitForSeconds(0.5f);
		if (myPlayer.completingBigQuestLevel)
		{
			this.SpawnBigQuestCompletedText2(myPlayer, false);
		}
		yield break;
	}

	public void SpawnBigQuestCompletedText2(Agent myPlayer, bool slower)
	{
		if (this.CheckIfBigQuestCompleteFloor(myPlayer))
		{
			if (myPlayer.bigQuest != "Doctor" && myPlayer.bigQuest != "Businessman" && myPlayer.bigQuest != "Firefighter" && myPlayer.bigQuest != "Bouncer" && (myPlayer.localPlayer || (myPlayer.readyToEnterLevel && !myPlayer.justSpawnedMult)) && !myPlayer.finishedLevel)
			{
				myPlayer.objectMult.SendChatAnnouncement("CompletedBigQuest", "", "");
				if (slower)
				{
					this.gc.spawnerMain.SpawnStatusText(myPlayer, "BigQuestCompletedSlower", "BigQuest", "Interface");
				}
				else
				{
					this.gc.spawnerMain.SpawnStatusText(myPlayer, "BigQuestCompleted", "BigQuest", "Interface");
				}
				if (myPlayer.bigQuest == "Guard")
				{
					int num = 0;
					Agent agent = null;
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent2 = this.gc.agentList[i];
						if (agent2.oma.guardTarget)
						{
							agent = agent2;
							for (int j = 0; j < this.gc.agentList.Count; j++)
							{
								Agent agent3 = this.gc.agentList[j];
								if (agent3.startingChunk == agent2.startingChunk && agent3.ownerID == agent2.ownerID && (!agent3.dead || agent3.teleporting || agent3.resurrect) && !agent3.zombified && agent3.ownerID != 0)
								{
									num++;
								}
							}
							break;
						}
					}
					int num2 = num * 50;
					if (num2 > 0)
					{
						InvItem invItem = new InvItem();
						invItem.invItemName = "Money";
						invItem.invItemCount = num2;
						invItem.SetupDetails(false);
						myPlayer.inventory.AddItem(invItem);
						invItem.ShowPickingUpText(myPlayer);
						relStatus relCode = agent.relationships.GetRelCode(myPlayer);
						if (!agent.dead)
						{
							if (relCode != relStatus.Hostile && relCode != relStatus.Annoyed)
							{
								agent.SayDialogue("ThanksForGuarding");
							}
							if (this.gc.serverPlayer && this.gc.multiplayerMode)
							{
								this.gc.playerAgent.objectMult.CallRpcDestroyQuestMarker(agent.objectNetID);
							}
							global::UnityEngine.Object.Destroy(agent.nonQuestObjectMarker);
						}
					}
				}
			}
			myPlayer.completedBigQuestLevel = true;
		}
		myPlayer.completingBigQuestLevel = false;
	}

	private IEnumerator SpawnBigQuestFailedText(Agent myPlayer)
	{
		myPlayer.failingBigQuestLevel = true;
		yield return new WaitForSeconds(0.5f);
		if (myPlayer.failingBigQuestLevel)
		{
			myPlayer.objectMult.SendChatAnnouncement("FailedBigQuest", "", "");
			this.SpawnBigQuestFailedText2(myPlayer, false);
		}
		yield break;
	}

	public void SpawnBigQuestFailedText2(Agent myPlayer, bool slower)
	{
		if (!this.CheckIfBigQuestCompleteFloor(myPlayer))
		{
			if ((myPlayer.localPlayer || (myPlayer.readyToEnterLevel && !myPlayer.justSpawnedMult)) && !myPlayer.finishedLevel)
			{
				if (slower)
				{
					this.gc.spawnerMain.SpawnStatusText(myPlayer, "BigQuestFailedSlower", "BigQuest", "Interface");
				}
				else
				{
					this.gc.spawnerMain.SpawnStatusText(myPlayer, "BigQuestFailed", "BigQuest", "Interface");
				}
			}
			myPlayer.completedBigQuestLevel = false;
		}
		myPlayer.failingBigQuestLevel = false;
	}

	public void AddBigQuestPoints(Agent myAgent, string pointsType)
	{
		this.AddBigQuestPoints(myAgent, null, null, pointsType);
	}

	public void AddBigQuestPoints(Agent myAgent, Agent otherAgent, string pointsType)
	{
		this.AddBigQuestPoints(myAgent, otherAgent, null, pointsType);
	}

	public void AddBigQuestPoints(Agent myAgent, InvItem myItem, string pointsType)
	{
		this.AddBigQuestPoints(myAgent, null, myItem, pointsType);
	}

	public void AddBigQuestPoints(Agent myAgent, Agent otherAgent, InvItem myItem, string pointsType)
	{
		if (myAgent.isPlayer != 0 && this.gc.serverPlayer)
		{
			int num = 0;
			string bigQuest = myAgent.bigQuest;
			if (bigQuest != null)
			{
				uint num2 = <PrivateImplementationDetails>.ComputeStringHash(bigQuest);
				if (num2 <= 1628995317U)
				{
					if (num2 <= 648649119U)
					{
						if (num2 <= 151230708U)
						{
							if (num2 != 106374267U)
							{
								if (num2 == 151230708U)
								{
									if (bigQuest == "Courier")
									{
										if (pointsType != null && pointsType == "DeliverPackage")
										{
											num = 1;
										}
									}
								}
							}
							else if (bigQuest == "Shopkeeper")
							{
								if (pointsType != null && pointsType == "SellItem")
								{
									num = 1;
								}
							}
						}
						else if (num2 != 523596165U)
						{
							if (num2 == 648649119U)
							{
								if (bigQuest == "Hacker")
								{
									if (pointsType != null && pointsType == "InstallMalware")
									{
										num = 1;
									}
								}
							}
						}
						else if (bigQuest == "Businessman")
						{
							if (pointsType != null && pointsType == "Withdrawal")
							{
								num = 1;
							}
						}
					}
					else if (num2 <= 1126405965U)
					{
						if (num2 != 799226801U)
						{
							if (num2 == 1126405965U)
							{
								if (bigQuest == "Demolitionist")
								{
									if (pointsType != null && pointsType == "Destruction")
									{
										num = 1;
									}
								}
							}
						}
						else if (!(bigQuest == "Mafia"))
						{
						}
					}
					else if (num2 != 1224854243U)
					{
						if (num2 != 1470281313U)
						{
							if (num2 == 1628995317U)
							{
								if (bigQuest == "Cop")
								{
									if (pointsType != null)
									{
										if (!(pointsType == "KillInnocent"))
										{
											if (!(pointsType == "KillGuilty"))
											{
												if (!(pointsType == "ArrestInnocent"))
												{
													if (pointsType == "ArrestGuilty")
													{
														num = 2;
													}
												}
												else if (myAgent.statusEffects.hasTrait("NoArrestXPLoss"))
												{
													num = 0;
												}
												else if (myAgent.statusEffects.hasTrait("LessArrestXPLoss"))
												{
													num = 0;
												}
												else
												{
													num = -1;
												}
											}
											else
											{
												num = 1;
											}
										}
										else if (myAgent.statusEffects.hasTrait("NoArrestXPLoss"))
										{
											num = 0;
										}
										else if (myAgent.statusEffects.hasTrait("LessArrestXPLoss"))
										{
											num = -1;
										}
										else
										{
											num = -2;
										}
									}
								}
							}
						}
						else if (bigQuest == "ShapeShifter")
						{
							if (pointsType != null && pointsType == "Neutralize" && myAgent.agentName == myAgent.oma.bigQuestTarget1 && otherAgent.agentName == myAgent.oma.bigQuestTarget2)
							{
								num = 1;
							}
						}
					}
					else if (bigQuest == "Hobo")
					{
						if (pointsType != null && pointsType == "PutMoneyTowardHome")
						{
							num = 50;
						}
					}
				}
				else if (num2 <= 2445658930U)
				{
					if (num2 <= 1714463558U)
					{
						if (num2 != 1634587502U)
						{
							if (num2 == 1714463558U)
							{
								if (bigQuest == "Slavemaster")
								{
									if (pointsType != null && pointsType == "DeliverSlave")
									{
										num = 1;
									}
								}
							}
						}
						else if (bigQuest == "Firefighter")
						{
							if (pointsType != null && pointsType == "FireDestroy")
							{
								num = 1;
							}
						}
					}
					else if (num2 != 2139093395U)
					{
						if (num2 == 2445658930U)
						{
							if (bigQuest == "Doctor")
							{
								if (pointsType != null)
								{
									if (!(pointsType == "Dead"))
									{
										if (pointsType == "Alive")
										{
											num = -1;
										}
									}
									else if (!otherAgent.inhuman && !otherAgent.zombified)
									{
										num = 1;
									}
								}
							}
						}
					}
					else if (bigQuest == "Cannibal")
					{
						if (pointsType != null && pointsType == "Cannibalize" && otherAgent.agentName == myAgent.oma.bigQuestTarget1)
						{
							num = 1;
						}
					}
				}
				else if (num2 <= 3007604652U)
				{
					if (num2 != 2714643965U)
					{
						if (num2 == 3007604652U)
						{
							if (bigQuest == "Bartender")
							{
								if (pointsType != null && pointsType == "ServeDrink")
								{
									num = 1;
								}
							}
						}
					}
					else if (bigQuest == "Bouncer")
					{
						if (pointsType != null && pointsType == "BodyguardKill")
						{
							num = 1;
						}
					}
				}
				else if (num2 != 3045026972U)
				{
					if (num2 != 3705551377U)
					{
						if (num2 == 3843132479U)
						{
							if (bigQuest == "Wrestler")
							{
								if (pointsType != null && pointsType == "Neutralize" && otherAgent.agentName == myAgent.oma.bigQuestTarget1 && otherAgent.challengedToFight == 2 && otherAgent.challengedToFightAgent == myAgent)
								{
									num = 1;
								}
							}
						}
					}
					else if (bigQuest == "Scientist")
					{
						if (pointsType != null && pointsType == "Research")
						{
							num = 1;
						}
					}
				}
				else if (bigQuest == "Werewolf")
				{
					if (pointsType != null)
					{
						if (!(pointsType == "BloodlustKill"))
						{
							if (pointsType == "BloodlustRevert")
							{
								if (myAgent.oma.bigQuestObjectCount < myAgent.oma.bigQuestObjectCountTotal)
								{
									myAgent.oma.NetworkbigQuestObjectCount = 0;
								}
							}
						}
						else if (myAgent.transforming && myAgent.oma.bigQuestObjectCount < myAgent.oma.bigQuestObjectCountTotal)
						{
							num = 1;
						}
					}
				}
			}
			ObjectMultAgent oma = myAgent.oma;
			oma.NetworkbigQuestObjectCount = oma.bigQuestObjectCount + num;
		}
	}

	public bool BigQuestBasedOnTotal(Agent myAgent)
	{
		return myAgent.bigQuest == "Cop" || myAgent.bigQuest == "Doctor" || myAgent.bigQuest == "Hobo" || myAgent.bigQuest == "Businessman" || myAgent.bigQuest == "Firefighter" || myAgent.bigQuest == "Mafia" || myAgent.bigQuest == "Bouncer" || myAgent.bigQuest == "Courier";
	}

	private void Update()
	{
		if (this.gc.serverPlayer && !this.gc.loadLevel.restartingGame && !this.gc.levelTransitioning && !this.gc.levelEditing)
		{
			if (this.gc.loadComplete)
			{
				this.QuestUpdate();
			}
			if (this.gc.sessionDataBig.curLevel >= 1)
			{
				this.BigQuestUpdate();
			}
			if (this.gc.multiplayerMode)
			{
				for (int i = 0; i < this.unchangingQuestList.Count; i++)
				{
					Quest quest = this.unchangingQuestList[i];
					if (quest.questStatusCode != quest.previousQuestStatusCode)
					{
						quest.previousQuestStatus = quest.questStatus;
						quest.previousQuestStatusCode = quest.questStatusCode;
						if (i == 0)
						{
							this.gc.playerAgent.oma.questStatus1 = this.gc.playerAgent.oma.convertQuestStatusToInt(quest.questStatus);
						}
						else if (i == 1)
						{
							this.gc.playerAgent.oma.questStatus2 = this.gc.playerAgent.oma.convertQuestStatusToInt(quest.questStatus);
						}
						else if (i == 2)
						{
							this.gc.playerAgent.oma.questStatus3 = this.gc.playerAgent.oma.convertQuestStatusToInt(quest.questStatus);
						}
						else if (i == 3)
						{
							this.gc.playerAgent.oma.questStatus4 = this.gc.playerAgent.oma.convertQuestStatusToInt(quest.questStatus);
						}
					}
				}
			}
		}
	}
}
