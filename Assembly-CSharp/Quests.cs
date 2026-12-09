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
		if (this.oneQuest != string.Empty || this.gc.levelType == "Tutorial")
		{
			this.totalQuests = 1;
		}
		if (this.gc.challenges.Contains("Sandbox"))
		{
		}
		while (this.questTriesMain < this.questTriesTotal && this.settingUpQuests)
		{
			int num = 0;
			bool flag = false;
			while (num < 100 && !flag && this.settingUpQuests)
			{
				Agent agent = null;
				Agent agent2 = null;
				ObjectReal objectReal = null;
				ObjectReal objectReal2 = null;
				ObjectReal objectReal3 = null;
				string text = string.Empty;
				string text2 = string.Empty;
				bool flag2 = false;
				int num2 = 0;
				bool flag3 = false;
				if (this.numQuests == this.totalQuests - 1 && this.oneQuest == string.Empty && this.gc.levelType != "Tutorial")
				{
					flag3 = true;
					while (!flag2 && num2 < 100)
					{
						agent = this.gc.agentList[global::UnityEngine.Random.Range(0, this.gc.agentList.Count)];
						try
						{
							if (!this.CheckIfQuested(agent, null, "QuestGiver") && (agent.agentName == "Shopkeeper" || agent.agentName == "DrugDealer" || (agent.agentName == "Clerk" && agent.startingChunkRealDescription != "DeportationCenter") || agent.agentName == "Bartender"))
							{
								flag2 = true;
							}
							if (agent.startingChunkReal.giveQuest > 0)
							{
								flag2 = false;
							}
						}
						catch
						{
						}
						num2++;
					}
				}
				else
				{
					flag2 = true;
				}
				if (flag2)
				{
					bool flag4 = true;
					this.chosenChunk = null;
					if (this.gc.levelType == "Tutorial")
					{
						text = "Destroy";
						for (int i = 0; i < this.gc.objectRealList.Count; i++)
						{
							ObjectReal objectReal4 = this.gc.objectRealList[i];
							if (objectReal4.objectName == "Generator")
							{
								objectReal = objectReal4;
								break;
							}
						}
					}
					else if (flag4 && this.oneQuest == string.Empty)
					{
						if (agent != null)
						{
							agent.startingChunkReal.quested = true;
						}
						string text3 = string.Empty;
						bool flag5 = true;
						if (this.gc.customLevel && num < 10 && !this.gc.loadLevel.customLevel.randomizeQuests)
						{
							foreach (Chunk chunk in this.gc.loadLevel.levelChunks)
							{
								if (chunk.specificQuest != string.Empty && chunk.specificQuest != null && chunk.specificQuest != "None" && !chunk.quested && chunk.importantObjects.Count != 0)
								{
									this.chosenChunk = chunk;
									if (chunk.specificQuest != "Random")
									{
										text3 = chunk.specificQuest;
									}
									break;
								}
							}
						}
						if (this.gc.customLevel && this.chosenChunk == null && !this.gc.loadLevel.customLevel.randomizeQuests)
						{
							flag5 = false;
						}
						if (this.chosenChunk == null && flag5)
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
						if (this.chosenChunk == null && flag5)
						{
							int num3 = 0;
							foreach (Chunk chunk3 in this.gc.loadLevel.levelChunks)
							{
								if (!chunk3.quested && chunk3.importantObjects.Count != 0 && this.SpecialCasesCheck(chunk3) && chunk3.difficultyLevel > num3)
								{
									num3 = chunk3.difficultyLevel;
									this.chosenChunk = chunk3;
								}
							}
						}
						if (this.numQuests == 0)
						{
							bool flag6 = this.gc.percentChance(30);
							bool flag7 = this.gc.percentChance(10);
							for (int j = 0; j < this.gc.agentList.Count; j++)
							{
								Agent agent3 = this.gc.agentList[j];
								if (agent3.gang != 0 && !agent3.isBigQuestObject && ((agent3.agentName == "Musician" && flag6) || (agent3.agentName == "Mafia" && flag7) || (agent3.agentName == "Gangbanger" && flag7) || (agent3.agentName == "GangbangerB" && flag7)))
								{
									bool flag8 = true;
									for (int k = 0; k < this.gc.playerAgentList.Count; k++)
									{
										Agent agent4 = this.gc.playerAgentList[k];
										if ((agent3.agentName == "Mafia" || agent3.agentName == "Gangbanger" || agent3.agentName == "GangbangerB") && agent4.agentName == agent3.agentName)
										{
											flag8 = false;
										}
									}
									for (int l = 0; l < this.gc.agentList.Count; l++)
									{
										Agent agent5 = this.gc.agentList[l];
										if (agent5.gang == agent3.gang && agent5.isBigQuestObject)
										{
											flag8 = false;
										}
									}
									if (flag8)
									{
										agent2 = agent3;
										this.chosenChunk = null;
										text = "Kill";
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
											bool flag9 = false;
											for (int m = 0; m < this.gc.agentList.Count; m++)
											{
												if (this.gc.agentList[m].startingChunk == agent2.startingChunk && this.gc.agentList[m].prisoner > 0 && this.gc.agentList[m].prisoner != agent2.prisoner)
												{
													flag9 = true;
													break;
												}
											}
											if (flag9)
											{
												if (this.gc.levelFeeling != "Ooze")
												{
													text = this.gc.Choose<string>("Rescue", "Rescue", new string[] { "Rescue" });
												}
												agent2.potentialQuestTypes.Add("PrisonBreak");
												if (!list.Contains("PrisonBreak"))
												{
													list.Add("PrisonBreak");
													list.Add("PrisonBreak");
													list.Add("PrisonBreak");
												}
												bool flag10 = true;
												for (int n = 0; n < this.gc.playerAgentList.Count; n++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[n]) == "Hateful")
													{
														flag10 = false;
													}
													if (!agent2.relationships.RelForRescueQuestOkay(this.gc.playerAgentList[n]))
													{
														flag10 = false;
													}
													if (agent2.agentName == "Gorilla" && this.gc.playerAgentList[n].bigQuest == "Gorilla" && flag3)
													{
														flag10 = false;
													}
												}
												if (this.gc.multiplayerMode && this.gc.serverPlayer)
												{
													for (int num4 = 0; num4 < this.gc.networkManagerB.nextCharacter.Count; num4++)
													{
														if (!agent2.relationships.RelForRescueQuestOkayMult(this.gc.networkManagerB.nextCharacter[num4]))
														{
															flag10 = false;
														}
														if (agent2.agentName == "Gorilla" && this.gc.networkManagerB.nextCharacter[num4] == "Gorilla" && flag3)
														{
															flag10 = false;
														}
													}
												}
												if (agent2.zombified)
												{
													flag10 = false;
												}
												if (agent != null)
												{
													try
													{
														if (agent.relationships.GetRel(agent2) == "Hateful" || agent.relationships.GetRel(agent2) == "Annoyed")
														{
															flag10 = false;
														}
													}
													catch
													{
													}
													for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
													{
														Agent agent6 = this.gc.agentList[num5];
														if (agent6.startingChunk == agent.startingChunk && agent.startingChunk != 0 && (agent6.relationships.GetRel(agent2) == "Hateful" || agent6.relationships.GetRel(agent2) == "Annoyed"))
														{
															flag10 = false;
														}
													}
												}
												if (flag10 && this.gc.levelFeeling != "Ooze")
												{
													agent2.potentialQuestTypes.Add("Rescue");
													if (!list.Contains("Rescue"))
													{
														list.Add("Rescue");
													}
												}
												bool flag11 = true;
												for (int num6 = 0; num6 < this.gc.playerAgentList.Count; num6++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num6]) == "Aligned" || ((this.gc.playerAgentList[num6].statusEffects.hasStatusEffect("DontHitOwnKind") || agent2.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[num6].agentName == agent2.agentName))
													{
														flag11 = false;
													}
												}
												if (agent2.zombified)
												{
													flag11 = false;
												}
												if (flag11)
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
													text = this.gc.Choose<string>("Rescue", "Rescue", new string[] { "Rescue" });
												}
												bool flag12 = true;
												for (int num7 = 0; num7 < this.gc.playerAgentList.Count; num7++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num7]) == "Hateful")
													{
														flag12 = false;
													}
													if (!agent2.relationships.RelForRescueQuestOkay(this.gc.playerAgentList[num7]))
													{
														flag12 = false;
													}
													if (agent2.agentName == "Gorilla" && this.gc.playerAgentList[num7].bigQuest == "Gorilla" && flag3)
													{
														flag12 = false;
													}
												}
												if (this.gc.multiplayerMode && this.gc.serverPlayer)
												{
													for (int num8 = 0; num8 < this.gc.networkManagerB.nextCharacter.Count; num8++)
													{
														if (!agent2.relationships.RelForRescueQuestOkayMult(this.gc.networkManagerB.nextCharacter[num8]))
														{
															flag12 = false;
														}
														if (agent2.agentName == "Gorilla" && this.gc.networkManagerB.nextCharacter[num8] == "Gorilla" && flag3)
														{
															flag12 = false;
														}
													}
												}
												if (agent2.zombified)
												{
													flag12 = false;
												}
												if (agent != null)
												{
													try
													{
														if (agent.relationships.GetRel(agent2) == "Hateful" || agent.relationships.GetRel(agent2) == "Annoyed")
														{
															flag12 = false;
														}
													}
													catch
													{
													}
												}
												if (flag12 && this.gc.levelFeeling != "Ooze")
												{
													agent2.potentialQuestTypes.Add("Rescue");
													if (!list.Contains("Rescue"))
													{
														list.Add("Rescue");
														list.Add("Rescue");
													}
												}
												bool flag13 = true;
												for (int num9 = 0; num9 < this.gc.playerAgentList.Count; num9++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num9]) == "Aligned" || ((this.gc.playerAgentList[num9].statusEffects.hasStatusEffect("DontHitOwnKind") || agent2.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[num9].agentName == agent2.agentName))
													{
														flag13 = false;
													}
												}
												if (agent2.zombified)
												{
													flag13 = false;
												}
												if (flag13)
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
											text = "FreeSlave";
											agent2.potentialQuestTypes.Add("FreeSlave");
											if (!list.Contains("FreeSlave"))
											{
												list.Add("FreeSlave");
												list.Add("FreeSlave");
											}
										}
										else
										{
											bool flag14 = false;
											int num10 = 0;
											do
											{
												text = this.gc.Choose<string>("Kill", "KillAll", new string[] { "KillAll", "KillAndRetrieve" });
												bool flag15 = true;
												for (int num11 = 0; num11 < this.gc.playerAgentList.Count; num11++)
												{
													if (agent2.relationships.GetRel(this.gc.playerAgentList[num11]) == "Aligned" || ((this.gc.playerAgentList[num11].statusEffects.hasStatusEffect("DontHitOwnKind") || agent2.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[num11].agentName == agent2.agentName))
													{
														flag15 = false;
													}
												}
												if (agent2.zombified)
												{
													flag15 = false;
												}
												if (flag15)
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
													if (agent != null)
													{
													}
													flag14 = true;
												}
												if (agent2.ownerID != 0)
												{
													for (int num12 = 0; num12 < this.gc.agentList.Count; num12++)
													{
														Agent agent7 = this.gc.agentList[num12];
														if (agent2 != agent7 && agent2.startingChunk == agent7.startingChunk && agent2.ownerID == agent7.ownerID && agent2.agentName != "Bouncer" && agent2.agentName != "Guard" && agent2.agentName != "Guard2" && !agent2.ghost && agent7.agentName != "Bouncer" && agent7.agentName != "Guard" && agent7.agentName != "Guard2" && !agent7.ghost)
														{
															bool flag16 = true;
															for (int num13 = 0; num13 < this.gc.playerAgentList.Count; num13++)
															{
																if (agent2.relationships.GetRel(this.gc.playerAgentList[num13]) == "Aligned" || ((this.gc.playerAgentList[num13].statusEffects.hasStatusEffect("DontHitOwnKind") || agent2.statusEffects.hasStatusEffect("DontHitOwnKind")) && this.gc.playerAgentList[num13].agentName == agent2.agentName))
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
																flag14 = true;
															}
														}
													}
												}
												num10++;
											}
											while (!flag14 && num10 < 100);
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
													text = "DestroyAndRetrieve";
													objectReal.potentialQuestTypes.Add("DestroyAndRetrieve");
													if (!list.Contains("DestroyAndRetrieve"))
													{
														list.Add("DestroyAndRetrieve");
													}
												}
												else if (objectReal.chestReal && objectReal.canSpill)
												{
													text = "Retrieve";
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
											for (int num14 = 0; num14 < this.gc.objectRealList.Count; num14++)
											{
												ObjectReal objectReal5 = this.gc.objectRealList[num14];
												if (objectReal != objectReal5 && objectReal.startingChunk == objectReal5.startingChunk && objectReal.objectName == objectReal5.objectName)
												{
													text = "UseAll";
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
											bool flag17 = true;
											text = "Destroy";
											for (int num15 = 0; num15 < this.gc.playerAgentList.Count; num15++)
											{
												if ((objectReal.objectName == "Generator" || objectReal.objectName == "Generator2") && this.gc.playerAgentList[num15].bigQuest == "Soldier" && flag3)
												{
													flag17 = false;
												}
												if (objectReal.objectName == "PowerBox" && this.gc.playerAgentList[num15].bigQuest == "RobotPlayer" && flag3)
												{
													flag17 = false;
												}
											}
											if (this.gc.multiplayerMode && this.gc.serverPlayer)
											{
												for (int num16 = 0; num16 < this.gc.networkManagerB.nextCharacter.Count; num16++)
												{
													if ((objectReal.objectName == "Generator" || objectReal.objectName == "Generator2") && this.gc.networkManagerB.nextCharacter[num16] == "Soldier" && flag3)
													{
														flag17 = false;
													}
													if (objectReal.objectName == "PowerBox" && this.gc.networkManagerB.nextCharacter[num16] == "RobotPlayer" && flag3)
													{
														flag17 = false;
													}
												}
											}
											if (flag17)
											{
												objectReal.potentialQuestTypes.Add("Destroy");
												if (!list.Contains("Destroy"))
												{
													list.Add("Destroy");
												}
												for (int num17 = 0; num17 < this.gc.objectRealList.Count; num17++)
												{
													ObjectReal objectReal6 = this.gc.objectRealList[num17];
													if (objectReal != objectReal6 && objectReal.startingChunk == objectReal6.startingChunk && objectReal.objectName == objectReal6.objectName)
													{
														text = "DestroyAll";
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
							int num18 = 0;
							if (list.Count > 0)
							{
								bool flag18 = true;
								if (text3 != string.Empty && list.Contains(text3))
								{
									flag18 = false;
									text = text3;
								}
								if (flag18)
								{
									do
									{
										text = list[global::UnityEngine.Random.Range(0, list.Count)];
										num18++;
									}
									while (num18 < 30 && this.levelQuestTypes.Contains(text));
								}
								this.levelQuestTypes.Add(text);
								foreach (PlayfieldObject playfieldObject2 in this.chosenChunk.importantObjects)
								{
									if (playfieldObject2.potentialQuestTypes.Contains(text))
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
							}
							else
							{
								Debug.Log("Couldn't find potential quest within chunk: " + this.chosenChunk);
							}
						}
					}
					if (this.oneQuest != string.Empty)
					{
						if (this.oneQuest == "MayorQuest")
						{
							text = "MayorQuest";
							for (int num19 = 0; num19 < this.gc.agentList.Count; num19++)
							{
								if (this.gc.agentList[num19].agentName == "Mayor")
								{
									agent2 = this.gc.agentList[num19];
									this.chosenChunk = agent2.startingChunkReal;
									break;
								}
							}
						}
						else if (this.oneQuest == "FindBombs")
						{
							text = "FindBombs";
							int num20 = 0;
							foreach (Chunk chunk4 in this.gc.loadLevel.levelChunks)
							{
								if (chunk4.giveQuest > 0 && !chunk4.quested)
								{
									foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.chestDic)
									{
										ObjectReal value = keyValuePair.Value;
										if (value.startingChunkReal == chunk4 && value.canSpill && this.gc.tileInfo.IsIndoors(value.tr.position) && value.objectName != "WasteBasket")
										{
											if (num20 == 0)
											{
												objectReal = value;
											}
											else if (num20 == 1)
											{
												objectReal2 = value;
											}
											else if (num20 == 2)
											{
												objectReal3 = value;
											}
											num20++;
											chunk4.quested = true;
											break;
										}
									}
									if (num20 == 3)
									{
										break;
									}
								}
							}
							int num21 = 0;
							while (num20 < 3 && num21 < 5)
							{
								foreach (Chunk chunk5 in this.gc.loadLevel.levelChunks)
								{
									if (!chunk5.quested)
									{
										foreach (KeyValuePair<int, ObjectReal> keyValuePair2 in this.gc.chestDic)
										{
											ObjectReal value2 = keyValuePair2.Value;
											if (value2.startingChunkReal == chunk5 && value2.canSpill && this.gc.tileInfo.IsIndoors(value2.tr.position))
											{
												if (num20 == 0)
												{
													objectReal = value2;
												}
												else if (num20 == 1)
												{
													objectReal2 = value2;
												}
												else if (num20 == 2)
												{
													objectReal3 = value2;
												}
												num20++;
												chunk5.quested = true;
												break;
											}
										}
										if (num20 == 3)
										{
											break;
										}
									}
								}
								num21++;
							}
							num21 = 0;
							while (num20 < 3 && num21 < 5)
							{
								foreach (KeyValuePair<int, ObjectReal> keyValuePair3 in this.gc.chestDic)
								{
									ObjectReal value3 = keyValuePair3.Value;
									if (value3.canSpill && value3 != objectReal && value3 != objectReal2 && value3 != objectReal3)
									{
										if (num20 == 0)
										{
											objectReal = value3;
										}
										else if (num20 == 1)
										{
											objectReal2 = value3;
										}
										else if (num20 == 2)
										{
											objectReal3 = value3;
										}
										num20++;
										break;
									}
								}
								if (num20 == 3)
								{
									break;
								}
								num21++;
							}
						}
					}
					if (text == string.Empty)
					{
						text = "Kill";
					}
					if (agent != null)
					{
						text2 = this.setQuestInfo(agent.agentName, text);
					}
					switch (text)
					{
					case "Deliver":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "QuestEnder");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "Destroy":
						if (objectReal == null)
						{
							objectReal = this.FindObjectType(text2, agent, "Object");
						}
						if (objectReal != null)
						{
							this.SetupQuestType(text, agent, objectReal, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "DestroyAll":
						if (objectReal == null)
						{
							objectReal = this.FindObjectType(text2, agent, "Object");
						}
						if (objectReal != null)
						{
							this.SetupQuestType(text, agent, objectReal, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "DestroyAndRetrieve":
						if (objectReal == null)
						{
							objectReal = this.FindObjectType(text2, agent, "Object");
						}
						if (objectReal != null)
						{
							this.SetupQuestType(text, agent, objectReal, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "Escort":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType("Shopkeeper", agent, text2);
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "FindBombs":
						if (objectReal == null)
						{
							objectReal = this.FindObjectType(text2, agent, "Object");
						}
						if (objectReal != null)
						{
							this.SetupQuestType(text, agent, objectReal, objectReal2, objectReal3, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "FreeSlave":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Slave");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "GiveStatusEffect":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Enemy");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "Kill":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Enemy");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "KillAll":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Enemy");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "KillAndRetrieve":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Enemy");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "PlantItem":
						if (objectReal == null)
						{
							objectReal = this.FindObjectType(text2, agent, "Object");
						}
						if (objectReal != null)
						{
							this.SetupQuestType(text, agent, objectReal, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "PrisonBreak":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Prisoner");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "Rescue":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Prisoner");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "Retrieve":
						if (objectReal == null)
						{
							objectReal = this.FindRetrieveLocation(null, agent, "Enemy");
						}
						if (objectReal != null)
						{
							this.SetupQuestType(text, agent, objectReal, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "RetrieveDontKill":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Enemy");
						}
						if (agent2 != null)
						{
							objectReal = this.FindRetrieveDontKillLocation(null, agent, "Object", agent2);
							if (objectReal != null)
							{
								this.SetupQuestType(text, agent, objectReal, agent2, null, flag3);
								this.numQuests++;
								flag = true;
							}
						}
						break;
					case "RoughUp":
						if (agent2 == null)
						{
							agent2 = this.FindAgentType(text2, agent, "Enemy");
						}
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "UseObject":
						if (objectReal == null)
						{
							objectReal = this.FindObjectType(text2, agent, "Object");
						}
						if (objectReal != null)
						{
							this.SetupQuestType(text, agent, objectReal, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "UseAll":
						if (objectReal == null)
						{
							objectReal = this.FindObjectType(text2, agent, "Object");
						}
						if (objectReal != null)
						{
							this.SetupQuestType(text, agent, objectReal, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					case "MayorQuest":
						if (agent2 != null)
						{
							this.SetupQuestType(text, agent, agent2, null, null, flag3);
							this.numQuests++;
							flag = true;
						}
						break;
					}
					IL_26CD:
					num++;
					continue;
					goto IL_26CD;
				}
				Debug.Log("Couldn't find quest agent");
				this.settingUpQuests = false;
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

	public void SetupQuestType(string randQuestType, Agent questAgent, PlayfieldObject targetObject, PlayfieldObject targetObject2, PlayfieldObject targetObject3, bool agentQuest)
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
					}
				}
			}
		}
		InvItem invItem = new InvItem();
		switch (randQuestType)
		{
		case "Kill":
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
			}
			else
			{
				quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
			}
			if (targetObject.GetComponent<Agent>().gang != 0)
			{
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					if (this.gc.agentList[l].gang == targetObject.GetComponent<Agent>().gang)
					{
						this.gc.agentList[l].oma.mustBeGuilty = true;
					}
				}
			}
			break;
		case "KillAll":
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
			break;
		case "Retrieve":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
			quest.questTarget1.GetComponent<ObjectReal>().questChest = true;
			quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, null).invItemName;
			this.GetQuestStartingItems(quest);
			quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
			quest.questTargetName2 = quest.questTarget1.objectName;
			invItem.invItemName = quest.questTargetName1;
			invItem.SetupDetails(false);
			quest.targetItem = invItem;
			quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
			break;
		case "Deliver":
			quest.questEnder = targetObject.GetComponent<Agent>();
			this.GetQuestStartingItems(quest);
			quest.questTargetName1 = this.GetQuestStartingItems(quest).invItemName;
			quest.targetItemSprite = this.gr.itemDic[quest.questTargetName1];
			invItem.invItemName = quest.questTargetName1;
			invItem.SetupDetails(false);
			quest.targetItem = invItem;
			break;
		case "KillAndRetrieve":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<Agent>();
			targetObject.GetComponent<Agent>().wontFlee = true;
			quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, null).invItemName;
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
			}
			else
			{
				quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
			}
			break;
		case "RetrieveDontKill":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
			quest.questTarget1.GetComponent<ObjectReal>().questChest = true;
			quest.questTarget2 = targetObject2.GetComponent<Agent>();
			quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, null).invItemName;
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
			break;
		case "Destroy":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
			targetObject.GetComponent<ObjectReal>().attractAutoAim = true;
			this.GetQuestStartingItems(quest);
			quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
			quest.questTargetName2 = quest.questTarget1.objectName;
			quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
			quest.questTarget1.GetComponent<ObjectReal>().importantToClient = true;
			break;
		case "DestroyAll":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
			targetObject.GetComponent<ObjectReal>().attractAutoAim = true;
			this.GetQuestStartingItems(quest);
			quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
			quest.questTargetName2 = quest.questTarget1.objectName;
			quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
			quest.questTarget1.GetComponent<ObjectReal>().importantToClient = true;
			break;
		case "DestroyAndRetrieve":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
			quest.questTarget1.GetComponent<ObjectReal>().questChest = true;
			quest.questTargetName1 = this.GetQuestRetrieveItem(quest, targetObject, null).invItemName;
			this.GetQuestStartingItems(quest);
			quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
			quest.targetItemSprite = this.gr.itemDic[quest.questTargetName1];
			quest.questTargetName2 = quest.questTarget1.objectName;
			invItem.invItemName = quest.questTargetName1;
			invItem.SetupDetails(false);
			quest.targetItem = invItem;
			quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
			break;
		case "UseObject":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
			this.GetQuestStartingItems(quest);
			quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
			quest.questTargetName2 = quest.questTarget1.objectName;
			quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
			quest.questTarget1.GetComponent<ObjectReal>().importantToClient = true;
			break;
		case "UseAll":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
			this.GetQuestStartingItems(quest);
			quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
			quest.questTargetName2 = quest.questTarget1.objectName;
			quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
			quest.questTarget1.GetComponent<ObjectReal>().importantToClient = true;
			break;
		case "Rescue":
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
			for (int m = 0; m < this.gc.agentList.Count; m++)
			{
				Agent agent4 = this.gc.agentList[m];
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
			if (this.gc.percentChance(50))
			{
				quest.extraVar = 1;
			}
			break;
		}
		case "FreeSlave":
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
				Agent agent5 = this.gc.agentList[n];
				try
				{
					quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent5).secretHate = false;
					quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent5).mechHate = false;
				}
				catch
				{
				}
			}
			quest.ownerID = 255;
			break;
		}
		case "Escort":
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
			for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
			{
				Agent agent6 = this.gc.agentList[num2];
				try
				{
					quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent6).secretHate = false;
					quest.questTarget1.playfieldObjectAgent.relationships.GetRelationship(agent6).mechHate = false;
				}
				catch
				{
				}
			}
			break;
		}
		case "RoughUp":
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
			}
			else
			{
				quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
			}
			break;
		case "GiveStatusEffect":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<Agent>();
			quest.questTargetName1 = this.GetQuestStatusEffect(quest);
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
			}
			else
			{
				quest.ownerID = quest.questTarget1.GetComponent<Agent>().ownerID;
			}
			break;
		case "PlantItem":
			quest.questEnder = questAgent;
			quest.questTarget1 = targetObject.GetComponent<ObjectReal>();
			this.GetQuestStartingItems(quest);
			quest.targetObjectSprite = this.gr.objectDic[quest.questTarget1.objectName];
			quest.questTargetName2 = quest.questTarget1.objectName;
			quest.ownerID = quest.questTarget1.GetComponent<ObjectReal>().owner;
			break;
		case "PrisonBreak":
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
			break;
		case "FindBombs":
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
			break;
		case "MayorQuest":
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
			break;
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
		int num3;
		if (!agentQuest)
		{
			num3 = this.AddQuest(this.gc.playerAgent, quest);
		}
		else
		{
			num3 = 3;
		}
		if (num3 == -1)
		{
			Debug.LogError("Couldn't find quest slot");
		}
		quest.questSlot = this.questSheet.questSlot[num3];
		quest.questSlotNum = num3;
		if (quest.questGiver != null)
		{
			quest.questGiver.oma.questNum = num3;
		}
		if (quest.questEnder != null)
		{
			quest.questEnder.oma.questNum = num3;
		}
		if (quest.questTarget1 != null && (quest.questTarget1.playfieldObjectType == "Agent" || quest.questTarget1.playfieldObjectType == "ObjectReal"))
		{
			quest.questTarget1.questNum = num3;
		}
		if (quest.questTarget2 != null && (quest.questTarget2.playfieldObjectType == "Agent" || quest.questTarget2.playfieldObjectType == "ObjectReal"))
		{
			quest.questTarget2.questNum = num3;
		}
		if (quest.questTarget3 != null && (quest.questTarget3.playfieldObjectType == "Agent" || quest.questTarget3.playfieldObjectType == "ObjectReal"))
		{
			quest.questTarget3.questNum = num3;
		}
	}

	public void SetupQuestSheetSprites(Quest newQuest)
	{
		string questType = newQuest.questType;
		switch (questType)
		{
		case "Kill":
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			break;
		case "KillAll":
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			break;
		case "Retrieve":
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			break;
		case "Deliver":
			newQuest.targetItemSprite = this.gr.itemDic[newQuest.questTargetName1];
			break;
		case "KillAndRetrieve":
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			newQuest.targetItemSprite = this.gr.itemDic[newQuest.questTargetName1];
			break;
		case "RetrieveDontKill":
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTarget1.objectName];
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget2.objectName];
			}
			catch
			{
			}
			newQuest.targetItemSprite = this.gr.itemDic[newQuest.questTargetName1];
			break;
		case "Destroy":
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			break;
		case "DestroyAll":
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			break;
		case "DestroyAndRetrieve":
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			newQuest.targetItemSprite = this.gr.itemDic[newQuest.questTargetName1];
			break;
		case "UseObject":
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			break;
		case "UseAll":
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			break;
		case "Rescue":
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			break;
		case "FreeSlave":
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			break;
		case "Escort":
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
			}
			catch
			{
			}
			break;
		case "RoughUp":
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			break;
		case "GiveStatusEffect":
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			break;
		case "PlantItem":
			newQuest.targetObjectSprite = this.gr.objectDic[newQuest.questTargetName2];
			break;
		case "PrisonBreak":
			try
			{
				newQuest.targetAgentSprite = this.gr.bodyDic[newQuest.questTarget1.objectName];
			}
			catch
			{
			}
			break;
		case "MayorQuest":
			newQuest.targetObjectSprite = this.gr.itemDic["MayorHat"];
			break;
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
			if (newQuest.reward1.invItemName != "Money")
			{
			}
		}
		else
		{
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
	}

	public string GetQuestStatusEffect(Quest newQuest)
	{
		return "Enraged";
	}

	public InvItem GetLevelExitChallengeItem()
	{
		bool flag = false;
		string text = string.Empty;
		string text2 = string.Empty;
		if (this.questTriesTotal == 2)
		{
			if (!this.questItemsGiven.Contains("Money") && this.questTriesMain == 1)
			{
				text2 = this.gc.Choose<string>("Item", "Money", new string[0]);
			}
			else if (!this.questItemsGiven.Contains("TwitchMystery") && (this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchRewards)) && !this.gc.multiplayerMode)
			{
				text2 = "TwitchMystery";
			}
			else
			{
				text2 = "Item";
			}
		}
		else if (!this.questItemsGiven.Contains("Money"))
		{
			text2 = "Money";
		}
		else if (!this.questItemsGiven.Contains("TwitchMystery") && (this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchRewards)) && !this.gc.multiplayerMode)
		{
			text2 = "TwitchMystery";
		}
		else if (this.questTriesMain == 3 && !this.gc.freeVersion && !this.gc.demoMode && this.gc.unlocks.CanDoUnlocks() && this.gc.sessionDataBig.nuggets < 99)
		{
			text2 = "Nugget";
		}
		else
		{
			text2 = "Item";
		}
		if (this.gc.challenges.Contains("MoneyRewards"))
		{
			text2 = "Money";
		}
		if (text2 == "Item")
		{
			text = this.GetRewardItem(false);
		}
		else if (text2 == "TwitchMystery")
		{
			text = "TwitchMystery";
		}
		else if (text2 == "Nugget")
		{
			text = "Nugget";
		}
		else
		{
			text = "Money";
		}
		if (flag)
		{
		}
		if (this.questItemsGiven.Contains(text) && !this.gc.challenges.Contains("MoneyRewards"))
		{
			text = string.Empty;
		}
		if (text == null || !(text != string.Empty))
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = "BananaPeel";
			invItem.SetupDetails(false);
			invItem.invItemCount = invItem.rewardCount;
			return invItem;
		}
		if (text == "TwitchMystery")
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = text;
			invItem2.SetupDetails(false);
			invItem2.invItemCount = invItem2.rewardCount;
			this.questItemsGiven.Add(text);
			return invItem2;
		}
		if (text != "Money" && text != "Nugget")
		{
			InvItem invItem3 = new InvItem();
			invItem3.invItemName = text;
			invItem3.SetupDetails(false);
			invItem3.invItemCount = invItem3.rewardCount;
			this.questItemsGiven.Add(text);
			return invItem3;
		}
		if (text == "Nugget")
		{
			InvItem invItem4 = new InvItem();
			invItem4.invItemName = text;
			invItem4.SetupDetails(false);
			invItem4.invItemCount = 5;
			this.questItemsGiven.Add(text);
			return invItem4;
		}
		InvItem invItem5 = new InvItem();
		invItem5.invItemName = text;
		invItem5.SetupDetails(false);
		invItem5.invItemCount = global::UnityEngine.Random.Range(30, 70);
		invItem5.invItemCount = this.gc.playerAgent.inventory.MoneyAdjustForPlayers(invItem5.invItemCount);
		this.questItemsGiven.Add(text);
		return invItem5;
	}

	public bool ItemRemovedFromGame(string myItem)
	{
		if (this.gc.multiplayerMode)
		{
		}
		return false;
	}

	public string GetRewardItem(bool secondTry)
	{
		string text = string.Empty;
		int num = 0;
		while (num < 300 && (text == string.Empty || this.questItemsGiven.Contains(text) || (!this.gc.unlocks.IsUnlockedAndActive(text, "Item") && !this.gc.customCampaign && !this.gc.wasLevelEditing && !this.gc.sessionDataBig.dailyRun && !this.gc.challenges.Contains("SpeedRun2")) || this.ItemRemovedFromGame(text)))
		{
			string text2 = string.Empty;
			if (text2 == string.Empty || text2 == null)
			{
				text2 = "DefaultChallenge";
			}
			text = string.Empty;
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
					text = string.Empty;
				}
			}
			text = this.gc.playerAgent.inventory.SwapWeaponTypes(text);
			if (text != null && text != string.Empty)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].inventory.HasItem(text))
					{
						text = string.Empty;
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
					text = string.Empty;
				}
				else if ((invItem.itemType == "WeaponProjectile" || invItem.itemType == "WeaponMelee" || invItem.itemType == "WeaponThrown") && !invItem.Categories.Contains("NonViolent") && (flag || flag3))
				{
					text = string.Empty;
				}
				else if (invItem.itemType == "WeaponThrown" && (flag2 || flag3))
				{
					text = string.Empty;
				}
				else if ((this.gc.challenges.Contains("NoMelee") || flag3) && invItem.Categories.Contains("MeleeAccessory"))
				{
					text = string.Empty;
				}
				else if ((this.gc.challenges.Contains("NoGuns") || flag3) && invItem.Categories.Contains("GunAccessory"))
				{
					text = string.Empty;
				}
			}
			num++;
		}
		if ((text == null || text == string.Empty) && !secondTry)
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
						if (this.gc.serverPlayer || !agent2.dead)
						{
							if (agent2.questObjectMarker == null)
							{
								this.CreateQuestMarker(agent2, newQuest, "QuestTarget");
							}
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
						if (this.gc.serverPlayer || !objectReal5.destroyed)
						{
							if (objectReal5.questObjectMarker == null)
							{
								this.CreateQuestMarker(objectReal5, newQuest, "QuestTarget");
							}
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
			secondsPassed++;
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
				gameObject3.transform.SetParent(this.gc.minimap.transform);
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
			Debug.Log(string.Concat(new object[] { "CREATE: ", newQuest.questType, " - ", markerType, " - ", myObject }));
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
		switch (markerType)
		{
		case "QuestGiver":
			component.Networkgiver = true;
			myObject.questObjectMarker = component;
			break;
		case "QuestEnder":
			component.Networkender = true;
			myObject.questObjectMarker = component;
			break;
		case "QuestGiverAndEnder":
			component.Networkgiver = true;
			component.Networkender = true;
			myObject.questObjectMarker = component;
			break;
		case "QuestTarget":
			component.Networktarget = true;
			myObject.questObjectMarker = component;
			break;
		case "NonQuestObject":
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
			break;
		case "NonQuestAgent":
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
			break;
		case "HomeBaseMarker":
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
			break;
		}
		}
		if (this.gc.streamingWorld)
		{
			base.StartCoroutine(this.StartQuestMarkers(component, component2, component3, questMarkerText));
		}
		else if (this.gc.multiplayerMode && markerType != "NonQuestObject" && markerType != "NonQuestAgent" && this.gc.levelType != "HomeBase")
		{
			base.StartCoroutine(this.StartQuestMarkers(component, component2, component3, questMarkerText));
		}
	}

	private IEnumerator StartQuestMarkers(QuestMarker questMarker, QuestMarkerSmall questMarkerSmall, QuestMarkerSmall questMarkerSmall2, QuestMarkerText questMarkerText)
	{
		yield return null;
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
				agent.SetTraversable(string.Empty);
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
			for (int l = 0; l < this.questSheet.numQuestSlots; l++)
			{
				if (this.questSheet.questSlot[l].myQuest == null)
				{
					this.questSheet.questSlot[l].myQuest = myQuest;
					return l;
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
			agent.SetTraversable(string.Empty);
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
			if (invItem != null && (invItem.invItemName == null || invItem.invItemName == string.Empty))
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
		Debug.Log(string.Concat(new object[] { "Complete Quest: ", myQuest.questType, " - ", myQuest.questGiver, " - ", myAgent }));
		int num = 0;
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
				if (myQuest.questEnder.relationships.GetRel(myAgent) != "Aligned" && myQuest.questEnder.relationships.GetRel(myAgent) != "Loyal")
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
		if (num != -99)
		{
			try
			{
				if (myQuest.questType == "Retrieve" || myQuest.questType == "Deliver" || myQuest.questType == "KillAndRetrieve" || myQuest.questType == "RetrieveDontKill" || myQuest.questType == "DestroyAndRetrieve")
				{
					bool flag2 = false;
					bool flag3 = false;
					int num2 = 0;
					foreach (InvItem invItem in myAgent.inventory.InvItemList)
					{
						if (invItem.invItemName == myQuest.questTargetName1 && !flag2)
						{
							flag2 = true;
							myAgent.inventory.SubtractFromItemCount(num2, 1, false);
							myAgent.objectMult.DestroyInvItemByName(invItem);
						}
						if (invItem.invItemName == myQuest.questTargetName2 && !flag3)
						{
							flag3 = true;
							myAgent.inventory.SubtractFromItemCount(num2, 1, false);
							myAgent.objectMult.DestroyInvItemByName(invItem);
						}
						num2++;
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
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						foreach (InvItem invItem2 in this.gc.playerAgentList[j].inventory.InvItemList)
						{
							if (invItem2.invItemName == myQuest.questTargetName1)
							{
								this.gc.playerAgentList[j].inventory.DestroyItem(invItem2);
								this.gc.playerAgentList[j].objectMult.DestroyInvItemByName(invItem2);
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
					Agent agent = (Agent)myQuest.questTarget1;
					agent.relationships.LeaveParty(myAgent);
					agent.job = string.Empty;
					agent.jobCode = jobType.None;
					agent.jobBig = string.Empty;
					agent.jobBigCode = jobType.None;
					agent.SetFollowing(null);
					agent.SetEmployer(null);
					agent.SetTraversable(string.Empty);
					agent.prisonEscape = 0;
					agent.SetDefaultGoal("Idle");
					agent.startingPosition = agent.tr.position;
					agent.startingAngle = (int)agent.tr.eulerAngles.z;
					agent.settingNewHealth = true;
					if (!this.gc.challenges.Contains("HalfHealth"))
					{
						agent.halfEndurance = false;
					}
					agent.halfEndurancePlus = false;
					agent.halfEndurancePlus2 = false;
					agent.halfEndurancePlus3 = false;
					agent.SetEndurance(agent.enduranceStatMod);
					agent.StartCoroutine(agent.SetHealthDelay(agent.healthMax));
					agent.oma.rescuingForQuest = false;
					for (int k = 0; k < this.gc.playerAgentList.Count; k++)
					{
						agent.relationships.SetRel(this.gc.playerAgentList[k], "Neutral");
						agent.relationships.SetupRelationshipOriginal(this.gc.playerAgentList[k]);
						this.gc.playerAgentList[k].relationships.SetRel(agent, "Neutral");
						if (agent.relationships.GetRel(this.gc.playerAgentList[k]) != "Aligned" && agent.relationships.GetRel(this.gc.playerAgentList[k]) != "Loyal")
						{
							agent.relationships.SetRel(this.gc.playerAgentList[k], "Loyal");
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
					for (int l = 0; l < this.gc.playerAgentList.Count; l++)
					{
						if (!this.gc.playerAgentList[l].dead && !this.gc.playerAgentList[l].ghost)
						{
							list.Add(this.gc.playerAgentList[l]);
						}
					}
					if (list.Count > 0)
					{
						int num3 = global::UnityEngine.Random.RandomRange(0, list.Count);
						myAgent = list[num3];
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
					for (int m = 0; m < this.gc.playerAgentList.Count; m++)
					{
						if (this.gc.playerAgentList[m] != myAgent)
						{
							base.StartCoroutine(this.SkillPointsLate(this.gc.playerAgentList[m], myQuest, false));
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
			if (myQuest.chosenChunk == null)
			{
				if (myQuest.questType == "FindBombs")
				{
					myAgent.skillPoints.AddPoints("CompleteMissionFindBombs", 1);
				}
				else
				{
					myAgent.skillPoints.AddPoints("CompleteMission", 1);
				}
			}
			else if (fullPoints)
			{
				myAgent.skillPoints.AddPoints("CompleteMission", myQuest.chosenChunk.difficultyLevel);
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
				myAgent.skillPoints.AddPoints("CompleteMissionReduced", myQuest.chosenChunk.difficultyLevel);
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
			if (myQuest.wasAccepted)
			{
				foreach (ChooseQuestButton chooseQuestButton in this.gc.playerAgent.mainGUI.questSheetScript.chooseQuestButtonList)
				{
					if (chooseQuestButton.quest == myAgent.myQuests[0])
					{
						chooseQuestButton.PressedChoose();
					}
				}
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					foreach (ChooseQuestButton chooseQuestButton2 in this.gc.playerAgent2.mainGUI.questSheetScript.chooseQuestButtonList)
					{
						if (chooseQuestButton2.quest == myAgent.myQuests[0])
						{
							chooseQuestButton2.PressedChoose();
						}
					}
					if (this.gc.fourPlayerMode)
					{
						foreach (ChooseQuestButton chooseQuestButton3 in this.gc.playerAgent3.mainGUI.questSheetScript.chooseQuestButtonList)
						{
							if (chooseQuestButton3.quest == myAgent.myQuests[0])
							{
								chooseQuestButton3.PressedChoose();
							}
						}
						foreach (ChooseQuestButton chooseQuestButton4 in this.gc.playerAgent4.mainGUI.questSheetScript.chooseQuestButtonList)
						{
							if (chooseQuestButton4.quest == myAgent.myQuests[0])
							{
								chooseQuestButton4.PressedChoose();
							}
						}
					}
				}
			}
		}
		else
		{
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
		}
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
		foreach (Quest quest in this.mainQuestList)
		{
			if (quest.questGiver == null)
			{
				flag = false;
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
				break;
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
				break;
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
			}
			else if (questStatus == "Accepted")
			{
				if (myQuest.wasAccepted)
				{
					myQuest.questStatus = "Accepted";
					myQuest.questStatusCode = questStatusType.Accepted;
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
			switch (questType)
			{
			case "Kill":
			{
				Agent agent = (Agent)quest.questTarget1;
				if ((agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting) || agent.zombified)
				{
					this.SetQuestProgress(quest, "Completed");
					if (agent.lastHitByAgent != null)
					{
						for (int i = 0; i < this.gc.playerAgentList.Count; i++)
						{
							if (agent.lastHitByAgent == this.gc.playerAgentList[i])
							{
								quest.player = this.gc.playerAgentList[i];
							}
						}
					}
					if (quest.questGiver == null)
					{
						this.StartCompletedCoroutine(quest);
					}
				}
				break;
			}
			case "KillAll":
			{
				Agent agent = (Agent)quest.questTarget1;
				bool flag = false;
				int num2;
				if (agent.ownerID == 0)
				{
					num2 = agent.initialOwnerID;
				}
				else
				{
					num2 = agent.ownerID;
				}
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					Agent agent2 = this.gc.agentList[j];
					if (((!agent2.zombified && agent2.initialStartingChunk != 0 && agent2.initialOwnerID != 0 && quest.chunkTarget == agent2.initialStartingChunk && agent2.initialOwnerID == num2) || (!agent2.zombified && agent2.startingChunk != 0 && agent2.ownerID != 0 && quest.chunkTarget == agent2.startingChunk && agent2.ownerID == num2) || (agent2.zombified && agent2.initialStartingChunk != 0 && agent2.initialOwnerID != 0 && quest.chunkTarget == agent2.initialStartingChunk && agent2.initialOwnerID == num2) || (agent2.zombified && agent2.startingChunk != 0 && agent2.ownerID != 0 && quest.chunkTarget == agent2.startingChunk && agent2.ownerID == num2)) && agent2.agentName != "Bouncer" && agent2.agentName != "Guard" && agent2.agentName != "Guard2" && !agent2.ghost)
					{
						if ((agent2.dead && (!agent2.resurrect || agent2.zombified) && !agent2.teleporting) || agent2.zombified)
						{
							if (agent2.questTrigger == 0 && agent2.questObjectMarker != null)
							{
								agent2.questTrigger = 1;
								Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", agent2, " - ", quest.questType }));
								global::UnityEngine.Object.Destroy(agent2.questObjectMarker.gameObject);
							}
						}
						else
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					this.SetQuestProgress(quest, "Completed");
					this.doPlayerTally(quest);
					if (quest.questGiver == null)
					{
						this.StartCompletedCoroutine(quest);
					}
				}
				break;
			}
			case "Retrieve":
			{
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				if (!quest.createdLists)
				{
					for (int k = 0; k < this.gc.objectRealList.Count; k++)
					{
						if (this.gc.objectRealList[k] == objectReal)
						{
							quest.questObjectList.Add(this.gc.objectRealList[k]);
						}
					}
					quest.createdLists = true;
				}
				if (quest.triggerPoint == 0 && !quest.questObjectList.Contains(objectReal))
				{
					quest.triggerPoint = 1;
					for (int l = 0; l < this.gc.itemList.Count; l++)
					{
						Item item = this.gc.itemList[l];
						if (item.invItem.invItemName == quest.questTargetName1)
						{
							this.CreateQuestMarker(item, quest, "QuestTarget");
							break;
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
					bool flag2 = false;
					for (int m = 0; m < this.gc.playerAgentList.Count; m++)
					{
						if (this.gc.playerAgentList[m].inventory.HasItem(quest.questTargetName1))
						{
							this.SetQuestProgress(quest, "Completed");
							quest.tookRetrieveTarget = true;
							quest.player = this.gc.playerAgentList[m];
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
						for (int n = 0; n < this.gc.itemList.Count; n++)
						{
							Item item2 = this.gc.itemList[n];
							if (item2.invItem.invItemName == quest.questTargetName1 && item2.questObjectMarker == null)
							{
								this.CreateQuestMarker(item2, quest, "QuestTarget");
								break;
							}
						}
					}
				}
				break;
			}
			case "Deliver":
				if (quest.player.inventory.HasItem(quest.questTargetName1) && Vector2.Distance(quest.player.transform.position, quest.questEnder.transform.position) < this.loadLevel.halfChunkSize)
				{
					this.SetQuestProgress(quest, "Completed");
				}
				else
				{
					this.SetQuestProgress(quest, "Accepted");
					for (int num3 = 0; num3 < this.gc.itemList.Count; num3++)
					{
						Item item3 = this.gc.itemList[num3];
						if (item3.invItem.invItemName == quest.questTargetName1 && item3.questObjectMarker == null)
						{
							this.CreateQuestMarker(item3, quest, "QuestTarget");
							break;
						}
					}
				}
				break;
			case "KillAndRetrieve":
			{
				Agent agent = (Agent)quest.questTarget1;
				if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting && quest.triggerPoint == 0)
				{
					quest.triggerPoint = 1;
					bool flag3 = false;
					for (int num4 = 0; num4 < this.gc.itemList.Count; num4++)
					{
						Item item4 = this.gc.itemList[num4];
						if (item4.invItem.invItemName == quest.questTargetName1)
						{
							this.CreateQuestMarker(item4, quest, "QuestTarget");
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						bool flag4 = true;
						for (int num5 = 0; num5 < this.gc.playerAgentList.Count; num5++)
						{
							if (this.gc.playerAgentList[num5].inventory.HasItem(quest.questTargetName1))
							{
								flag4 = false;
								quest.triggerPoint = 0;
							}
						}
						if (flag4 && this.gc.multiplayerMode && quest.lostItemBuffer < 3f)
						{
							flag4 = false;
							quest.lostItemBuffer += Time.deltaTime;
							if (quest.lostItemBuffer > 3f)
							{
								flag4 = true;
							}
							else
							{
								quest.triggerPoint = 0;
							}
						}
						if (flag4)
						{
							this.SetQuestProgress(quest, "Failed", "FailLostItem");
							this.StartFailedCoroutine(quest);
						}
					}
					if (agent.questObjectMarker != null)
					{
						Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", agent, " - ", quest.questType }));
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
						bool flag5 = false;
						for (int num6 = 0; num6 < this.gc.playerAgentList.Count; num6++)
						{
							if (this.gc.playerAgentList[num6].inventory.HasItem(quest.questTargetName1))
							{
								this.SetQuestProgress(quest, "Completed");
								quest.tookRetrieveTarget = true;
								quest.player = this.gc.playerAgentList[num6];
								if (quest.questGiver == null)
								{
									this.StartCompletedCoroutine(quest);
								}
								flag5 = true;
								break;
							}
						}
						if (!flag5)
						{
							this.SetQuestProgress(quest, "Accepted");
							for (int num7 = 0; num7 < this.gc.itemList.Count; num7++)
							{
								Item item5 = this.gc.itemList[num7];
								if (item5.invItem.invItemName == quest.questTargetName1 && item5.questObjectMarker == null)
								{
									this.CreateQuestMarker(item5, quest, "QuestTarget");
									break;
								}
							}
						}
					}
				}
				break;
			}
			case "MayorQuest":
			{
				Agent agent = (Agent)quest.questTarget1;
				bool flag6 = false;
				if (agent.inventory.equippedArmorHead != null && agent.inventory.equippedArmorHead.invItemName == "MayorHat")
				{
					flag6 = true;
				}
				if ((agent.dead || !flag6) && (!agent.resurrect || agent.zombified) && !agent.teleporting && quest.triggerPoint == 0)
				{
					quest.triggerPoint = 1;
					bool flag7 = false;
					for (int num8 = 0; num8 < this.gc.itemList.Count; num8++)
					{
						Item item6 = this.gc.itemList[num8];
						if (item6.invItem.invItemName == quest.questTargetName1 && !this.gc.cinematic)
						{
							this.CreateQuestMarker(item6, quest, "QuestTarget");
							flag7 = true;
							break;
						}
					}
					if (!flag7)
					{
						bool flag8 = true;
						for (int num9 = 0; num9 < this.gc.playerAgentList.Count; num9++)
						{
							if (this.gc.playerAgentList[num9].inventory.HasItem(quest.questTargetName1))
							{
								flag8 = false;
							}
						}
						if (flag8 && this.gc.multiplayerMode && quest.lostItemBuffer < 3f)
						{
							flag8 = false;
							quest.lostItemBuffer += Time.deltaTime;
							if (quest.lostItemBuffer > 3f)
							{
								flag8 = true;
							}
							else if (agent.fellInHole)
							{
								quest.triggerPoint = 0;
							}
						}
						if (flag8)
						{
							this.SetQuestProgress(quest, "Failed", "FailLostItem");
							this.StartFailedCoroutine(quest);
						}
					}
					if (agent.questObjectMarker != null)
					{
						Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", agent, " - ", quest.questType }));
						global::UnityEngine.Object.Destroy(agent.questObjectMarker.gameObject);
					}
				}
				else if (this.gc.playerAgent.inventory.HasItem(quest.questTargetName1) && quest.triggerPoint < 2)
				{
					quest.triggerPoint = 2;
					ObjectReal objectReal2 = null;
					for (int num10 = 0; num10 < this.gc.objectRealList.Count; num10++)
					{
						if (this.gc.objectRealList[num10].objectName == "Podium")
						{
							objectReal2 = this.gc.objectRealList[num10];
							break;
						}
					}
					if (objectReal2 != null && !this.gc.cinematic)
					{
						this.CreateQuestMarker(objectReal2, quest, "QuestTarget");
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
						bool flag9 = false;
						for (int num11 = 0; num11 < this.gc.playerAgentList.Count; num11++)
						{
							if (this.gc.playerAgentList[num11].inventory.HasItem(quest.questTargetName1) && quest.triggerPoint < 2)
							{
								quest.triggerPoint = 2;
								ObjectReal objectReal3 = null;
								for (int num12 = 0; num12 < this.gc.objectRealList.Count; num12++)
								{
									if (this.gc.objectRealList[num12].objectName == "Podium")
									{
										objectReal3 = this.gc.objectRealList[num12];
										break;
									}
								}
								if (objectReal3 != null && !this.gc.cinematic)
								{
									this.CreateQuestMarker(objectReal3, quest, "QuestTarget");
								}
								if (this.gc.serverPlayer && this.gc.multiplayerMode)
								{
									this.gc.playerAgent.objectMult.CallRpcUpdateQuest("CreatePodium");
								}
								break;
							}
						}
						if (!flag9)
						{
							this.SetQuestProgress(quest, "Accepted");
							for (int num13 = 0; num13 < this.gc.itemList.Count; num13++)
							{
								Item item7 = this.gc.itemList[num13];
								if (item7.invItem.invItemName == quest.questTargetName1 && item7.questObjectMarker == null && !this.gc.cinematic)
								{
									this.CreateQuestMarker(item7, quest, "QuestTarget");
									break;
								}
							}
						}
					}
				}
				if (this.gc.ending.endingState != 0 && quest.triggerPoint != 3)
				{
					quest.triggerPoint = 3;
					ObjectReal objectReal4 = null;
					for (int num14 = 0; num14 < this.gc.objectRealList.Count; num14++)
					{
						if (this.gc.objectRealList[num14].objectName == "Podium")
						{
							objectReal4 = this.gc.objectRealList[num14];
							break;
						}
					}
					if (objectReal4 != null && objectReal4.questObjectMarker != null)
					{
						Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", objectReal4, " - ", quest.questType }));
						global::UnityEngine.Object.Destroy(objectReal4.questObjectMarker.gameObject);
					}
					if (this.gc.serverPlayer && this.gc.multiplayerMode)
					{
						this.gc.playerAgent.objectMult.CallRpcUpdateQuest("DestroyPodium");
					}
				}
				break;
			}
			case "RetrieveDontKill":
			{
				Agent agent = (Agent)quest.questTarget2;
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				if (quest.triggerPoint == 0 && !this.gc.objectRealList.Contains(objectReal))
				{
					quest.triggerPoint = 1;
					for (int num15 = 0; num15 < this.gc.itemList.Count; num15++)
					{
						Item item8 = this.gc.itemList[num15];
						if (item8.invItem.invItemName == quest.questTargetName1)
						{
							this.CreateQuestMarker(item8, quest, "QuestTarget");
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
						bool flag10 = false;
						for (int num16 = 0; num16 < this.gc.playerAgentList.Count; num16++)
						{
							if (this.gc.playerAgentList[num16].inventory.HasItem(quest.questTargetName1))
							{
								this.SetQuestProgress(quest, "Completed");
								quest.tookRetrieveTarget = true;
								quest.player = this.gc.playerAgentList[num16];
								flag10 = true;
								break;
							}
						}
						if (!flag10)
						{
							this.SetQuestProgress(quest, "Accepted");
							for (int num17 = 0; num17 < this.gc.itemList.Count; num17++)
							{
								Item item9 = this.gc.itemList[num17];
								if (item9.invItem.invItemName == quest.questTargetName1 && item9.questObjectMarker == null)
								{
									this.CreateQuestMarker(item9, quest, "QuestTarget");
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
				break;
			}
			case "Destroy":
			{
				if (!quest.createdLists)
				{
					for (int num18 = 0; num18 < this.gc.objectRealList.Count; num18++)
					{
						if (this.gc.objectRealList[num18] == quest.questTarget1)
						{
							quest.questObjectList.Add(this.gc.objectRealList[num18]);
						}
					}
					quest.createdLists = true;
				}
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				bool flag11 = false;
				int num19 = 0;
				if (num19 < quest.questObjectList.Count)
				{
					this.SetQuestProgress(quest, "Accepted");
					flag11 = true;
				}
				if (!flag11)
				{
					this.SetQuestProgress(quest, "Completed");
					if (objectReal.lastHitByAgent != null)
					{
						for (int num20 = 0; num20 < this.gc.playerAgentList.Count; num20++)
						{
							if (objectReal.lastHitByAgent == this.gc.playerAgentList[num20])
							{
								quest.player = this.gc.playerAgentList[num20];
							}
						}
					}
					if (quest.questGiver == null)
					{
						this.StartCompletedCoroutine(quest);
					}
				}
				break;
			}
			case "DestroyAll":
			{
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				if (!quest.createdLists)
				{
					for (int num21 = 0; num21 < this.gc.objectRealList.Count; num21++)
					{
						ObjectReal objectReal5 = this.gc.objectRealList[num21];
						if (quest.chunkTarget == objectReal5.startingChunk && objectReal5.objectName == objectReal.objectName && objectReal5.important)
						{
							quest.questObjectList.Add(this.gc.objectRealList[num21]);
						}
					}
					quest.createdLists = true;
				}
				bool flag = false;
				int num22 = 0;
				for (int num23 = 0; num23 < quest.questObjectList.Count; num23++)
				{
					num22++;
					flag = true;
				}
				if (flag)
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
				break;
			}
			case "DestroyAndRetrieve":
			{
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				if (!quest.createdLists)
				{
					for (int num24 = 0; num24 < this.gc.objectRealList.Count; num24++)
					{
						if (this.gc.objectRealList[num24].objectRealID == objectReal.objectRealID)
						{
							quest.questObjectList.Add(this.gc.objectRealList[num24]);
						}
					}
					quest.createdLists = true;
				}
				bool flag12 = false;
				for (int num25 = 0; num25 < quest.questObjectList.Count; num25++)
				{
					this.SetQuestProgress(quest, "Accepted");
					flag12 = true;
				}
				if (!flag12)
				{
					if (quest.triggerPoint == 0)
					{
						quest.triggerPoint = 1;
						for (int num26 = 0; num26 < this.gc.itemList.Count; num26++)
						{
							Item item10 = this.gc.itemList[num26];
							if (item10.invItem.invItemName == quest.questTargetName1)
							{
								this.CreateQuestMarker(item10, quest, "QuestTarget");
								break;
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
						bool flag13 = false;
						for (int num27 = 0; num27 < this.gc.playerAgentList.Count; num27++)
						{
							if (this.gc.playerAgentList[num27].inventory.HasItem(quest.questTargetName1))
							{
								this.SetQuestProgress(quest, "Completed");
								quest.tookRetrieveTarget = true;
								quest.player = this.gc.playerAgentList[num27];
								if (quest.questGiver == null)
								{
									this.StartCompletedCoroutine(quest);
								}
								flag13 = true;
								break;
							}
						}
						if (!flag13)
						{
							this.SetQuestProgress(quest, "Accepted");
							for (int num28 = 0; num28 < this.gc.itemList.Count; num28++)
							{
								Item item11 = this.gc.itemList[num28];
								if (item11.invItem.invItemName == quest.questTargetName1 && item11.questObjectMarker == null)
								{
									this.CreateQuestMarker(item11, quest, "QuestTarget");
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
					for (int num29 = 0; num29 < this.gc.playerAgentList.Count; num29++)
					{
						if (this.gc.playerAgentList[num29].inventory.HasItem(quest.questTargetName1))
						{
							this.SetQuestProgress(quest, "Completed");
							quest.tookRetrieveTarget = true;
							quest.player = this.gc.playerAgentList[num29];
							if (quest.questGiver == null)
							{
								this.StartCompletedCoroutine(quest);
							}
							break;
						}
					}
				}
				break;
			}
			case "UseObject":
			{
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				if (!quest.createdLists)
				{
					for (int num30 = 0; num30 < this.gc.objectRealList.Count; num30++)
					{
						if (this.gc.objectRealList[num30].objectRealID == objectReal.objectRealID)
						{
							quest.questObjectList.Add(this.gc.objectRealList[num30]);
						}
					}
					quest.createdLists = true;
				}
				for (int num31 = 0; num31 < quest.questObjectList.Count; num31++)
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
				break;
			}
			case "UseAll":
			{
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				if (!quest.createdLists)
				{
					for (int num32 = 0; num32 < this.gc.objectRealList.Count; num32++)
					{
						ObjectReal objectReal6 = this.gc.objectRealList[num32];
						if (quest.chunkTarget == objectReal6.startingChunk && objectReal6.objectName == objectReal.objectName)
						{
							quest.questObjectList.Add(this.gc.objectRealList[num32]);
						}
					}
					quest.createdLists = true;
				}
				bool flag = false;
				int num22 = 0;
				for (int num33 = 0; num33 < quest.questObjectList.Count; num33++)
				{
					ObjectReal objectReal7 = quest.questObjectList[num33];
					num22++;
					if (objectReal7.failedUseObject)
					{
						flag = true;
						quest.player = this.gc.playerAgent;
						this.SetQuestProgress(quest, "Failed", "FailTimeUp");
						this.StartFailedCoroutine(quest);
						break;
					}
					if (!objectReal7.usedObject)
					{
						flag = true;
					}
					else if (objectReal7.questTrigger == 0 && objectReal7.questObjectMarker != null)
					{
						objectReal7.questTrigger = 1;
						Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", objectReal7, " - ", quest.questType }));
						global::UnityEngine.Object.Destroy(objectReal7.questObjectMarker.gameObject);
					}
				}
				if (!flag)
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
				break;
			}
			case "FreeSlave":
			{
				Agent agent = (Agent)quest.questTarget1;
				bool flag14 = false;
				if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting)
				{
					this.SetQuestProgress(quest, "Failed", "FailKilledSlave");
					this.StartFailedCoroutine(quest);
				}
				else if (agent.slaveOwners.Count == 0)
				{
					this.SetQuestProgress(quest, "Completed");
					if (agent.formerSlaveOwner.isPlayer == 0)
					{
						if (agent.formerSlaveOwner.lastHitByAgent != null)
						{
							for (int num34 = 0; num34 < this.gc.playerAgentList.Count; num34++)
							{
								if (agent.formerSlaveOwner.lastHitByAgent == this.gc.playerAgentList[num34])
								{
									quest.player = this.gc.playerAgentList[num34];
								}
							}
						}
					}
					else
					{
						for (int num35 = 0; num35 < this.gc.playerAgentList.Count; num35++)
						{
							if (agent.formerSlaveOwner == this.gc.playerAgentList[num35])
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
				else
				{
					for (int num36 = 0; num36 < this.gc.playerAgentList.Count; num36++)
					{
						if (agent.relationships.GetRelCode(this.gc.playerAgentList[num36]) == relStatus.Hostile)
						{
							if (this.gc.playerAgentList[num36].statusEffects.recentlyPossessed)
							{
								agent.relationships.SetRel(this.gc.playerAgentList[num36], "Neutral");
								agent.relationships.SetRelHate(this.gc.playerAgentList[num36], 0);
								flag14 = true;
							}
							else
							{
								this.SetQuestProgress(quest, "Failed", "FailSlaveHatesYou");
								this.StartFailedCoroutine(quest);
							}
						}
						else
						{
							flag14 = true;
						}
					}
					if (!flag14)
					{
						this.SetQuestProgress(quest, "Failed", "FailSlaveHatesYou");
						this.StartFailedCoroutine(quest);
					}
				}
				break;
			}
			case "Rescue":
			{
				Agent agent = (Agent)quest.questTarget1;
				if (!quest.createdLists)
				{
					for (int num37 = 0; num37 < this.gc.agentList.Count; num37++)
					{
						Agent agent3 = this.gc.agentList[num37];
						if (agent3.startingChunk == agent.startingChunk && agent3.ownerID != 0)
						{
							quest.questAgentList.Add(this.gc.agentList[num37]);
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
					Agent agent4 = this.gc.playerAgent;
					if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
					{
						agent4 = this.gc.playerAgent;
					}
					else
					{
						bool flag15 = false;
						if (Door.freerAgent != null && Door.freerAgent.isPlayer > 0)
						{
							agent4 = Door.freerAgent;
							flag15 = true;
						}
						if (!flag15)
						{
							float num38 = 100000f;
							for (int num39 = 0; num39 < this.gc.playerAgentList.Count; num39++)
							{
								float num40 = Vector2.Distance(this.gc.playerAgentList[num39].tr.position, agent.tr.position);
								if (num40 < num38)
								{
									agent4 = this.gc.playerAgentList[num39];
									num38 = num40;
								}
							}
						}
					}
					if (agent4.isPlayer > 0)
					{
						quest.playerTally[agent4.isPlayer - 1]++;
					}
					quest.tookRetrieveTarget = true;
					agent.relationships.StartCoroutine(agent.relationships.RescueFollowFailSafe(agent4, quest));
					agent.relationships.JoinParty(agent4);
					agent.job = "Follow";
					agent.jobCode = jobType.Follow;
					agent.SetEmployer(agent4);
					agent.SetTraversable(string.Empty);
					agent.SetFollowing(agent4);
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
					if (agent.startingChunkReal.description == "PoliceStation" && (agent4.enforcer || agent4.aboveTheLaw))
					{
						for (int num41 = 0; num41 < quest.questAgentList.Count; num41++)
						{
							Agent agent5 = quest.questAgentList[num41];
							agent5.relationships.SetRel(agent, "Neutral");
							agent.relationships.SetRel(agent5, "Neutral");
						}
					}
				}
				if (agent.dead && (!agent.resurrect || agent.zombified) && !agent.teleporting && !agent.reachedExit)
				{
					this.SetQuestProgress(quest, "Failed", "FailKilledPrisoner");
					this.StartFailedCoroutine(quest);
				}
				bool flag14 = false;
				for (int num42 = 0; num42 < this.gc.playerAgentList.Count; num42++)
				{
					if (agent.relationships.GetRelCode(this.gc.playerAgentList[num42]) != relStatus.Hostile)
					{
						flag14 = true;
						break;
					}
					if (this.gc.playerAgentList[num42].statusEffects.recentlyPossessed)
					{
						agent.relationships.SetRel(this.gc.playerAgentList[num42], "Neutral");
						agent.relationships.SetRelHate(this.gc.playerAgentList[num42], 0);
						flag14 = true;
					}
				}
				if (!flag14)
				{
					this.SetQuestProgress(quest, "Failed", "FailPrisonerHatesYou");
					this.StartFailedCoroutine(quest);
				}
				break;
			}
			case "Escort":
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
					Agent agent6 = this.gc.playerAgent;
					if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
					{
						agent6 = this.gc.playerAgent;
					}
					else
					{
						agent6 = agent.employer;
					}
					if (agent6.isPlayer > 0)
					{
						quest.playerTally[agent6.isPlayer - 1]++;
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
				bool flag14 = false;
				for (int num43 = 0; num43 < this.gc.playerAgentList.Count; num43++)
				{
					if (agent.relationships.GetRelCode(this.gc.playerAgentList[num43]) != relStatus.Hostile)
					{
						flag14 = true;
						break;
					}
					if (this.gc.playerAgentList[num43].statusEffects.recentlyPossessed)
					{
						agent.relationships.SetRel(this.gc.playerAgentList[num43], "Neutral");
						agent.relationships.SetRelHate(this.gc.playerAgentList[num43], 0);
						flag14 = true;
					}
				}
				if (!flag14)
				{
					this.SetQuestProgress(quest, "Failed", "FailEscortHatesYou");
					this.StartFailedCoroutine(quest);
				}
				break;
			}
			case "RoughUp":
			{
				Agent agent = (Agent)quest.questTarget1;
				if (agent.brain.Goals.Count > 0 && agent.brain.Goals[0].goalName == "Flee")
				{
					quest.player = this.gc.playerAgent;
					if (agent.lastHitByAgent != null)
					{
						for (int num44 = 0; num44 < this.gc.playerAgentList.Count; num44++)
						{
							if (agent.lastHitByAgent == this.gc.playerAgentList[num44])
							{
								quest.player = this.gc.playerAgentList[num44];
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
				break;
			}
			case "GiveStatusEffect":
			{
				Agent agent = (Agent)quest.questTarget1;
				if (agent.statusEffects.hasStatusEffect(quest.questTargetName1))
				{
					this.SetQuestProgress(quest, "Completed");
					quest.player = this.gc.playerAgent;
					if (agent.lastHitByAgent != null)
					{
						for (int num45 = 0; num45 < this.gc.playerAgentList.Count; num45++)
						{
							if (agent.lastHitByAgent == this.gc.playerAgentList[num45])
							{
								quest.player = this.gc.playerAgentList[num45];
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
				break;
			}
			case "PlantItem":
			{
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				if (!quest.createdLists)
				{
					for (int num46 = 0; num46 < this.gc.objectRealList.Count; num46++)
					{
						if (this.gc.objectRealList[num46].objectRealID == objectReal.objectRealID)
						{
							quest.questObjectList.Add(this.gc.objectRealList[num46]);
						}
					}
					quest.createdLists = true;
				}
				bool flag16 = false;
				for (int num47 = 0; num47 < quest.questObjectList.Count; num47++)
				{
					flag16 = true;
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
				if (!flag16)
				{
					this.SetQuestProgress(quest, "Failed", "FailPlantLocationDestroyed");
					this.StartFailedCoroutine(quest);
				}
				break;
			}
			case "PrisonBreak":
			{
				if (!quest.createdLists)
				{
					for (int num48 = 0; num48 < this.gc.agentList.Count; num48++)
					{
						Agent agent7 = this.gc.agentList[num48];
						if (quest.chunkTarget == agent7.startingChunk && agent7.ownerID == 0)
						{
							quest.questAgentList.Add(this.gc.agentList[num48]);
						}
					}
					quest.createdLists = true;
				}
				bool flag = false;
				bool flag17 = false;
				for (int num49 = 0; num49 < quest.questAgentList.Count; num49++)
				{
					Agent agent8 = quest.questAgentList[num49];
					if (agent8.dead && !agent8.resurrect && !agent8.teleporting && agent8.questTrigger == 0 && (agent8.prisoner > 0 || agent8.prisonEscape > 0) && agent8.questObjectMarker != null)
					{
						agent8.questTrigger = 1;
						Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", agent8, " - ", quest.questType }));
						global::UnityEngine.Object.Destroy(agent8.questObjectMarker.gameObject);
						if (!agent8.dead)
						{
							agent8.SpawnNewMapMarker();
						}
					}
					if (!agent8.dead || agent8.resurrect || agent8.teleporting || agent8.prisoner <= 0)
					{
						if ((agent8.prisoner > 0 || agent8.prisonEscape > 0) && agent8.ownerID == 0)
						{
							flag17 = true;
						}
					}
					if (agent8.prisoner > 0 && (!agent8.dead || agent8.teleporting || agent8.resurrect) && agent8.ownerID == 0)
					{
						flag = true;
					}
					else if (agent8.questTrigger == 0 && (!agent8.dead || agent8.teleporting || agent8.resurrect))
					{
						agent8.questTrigger = 1;
						if (agent8.questObjectMarker != null)
						{
							Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", agent8, " - ", quest.questType }));
							global::UnityEngine.Object.Destroy(agent8.questObjectMarker.gameObject);
						}
						if (!agent8.dead)
						{
							agent8.SpawnNewMapMarker();
						}
						if (Door.freerAgent != null && Door.freerAgent.isPlayer > 0)
						{
							quest.playerTally[Door.freerAgent.isPlayer - 1]++;
						}
					}
				}
				if (!flag17)
				{
					this.SetQuestProgress(quest, "Failed", "FailKilledAllPrisoners");
					this.StartFailedCoroutine(quest);
				}
				else if (flag)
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
				break;
			}
			case "FindBombs":
			{
				ObjectReal objectReal = (ObjectReal)quest.questTarget1;
				ObjectReal objectReal8 = (ObjectReal)quest.questTarget2;
				ObjectReal objectReal9 = (ObjectReal)quest.questTarget3;
				if (!quest.createdLists)
				{
					quest.questObjectList.Add(objectReal);
					quest.questObjectList.Add(objectReal8);
					quest.questObjectList.Add(objectReal9);
					quest.createdLists = true;
				}
				int[] array = new int[10];
				bool flag18 = false;
				bool flag19 = false;
				bool flag20 = false;
				for (int num50 = 0; num50 < quest.questObjectList.Count; num50++)
				{
					ObjectReal objectReal10 = quest.questObjectList[num50];
					if (objectReal10.objectRealID == objectReal.objectRealID)
					{
						flag18 = true;
					}
					if (objectReal10.objectRealID == objectReal8.objectRealID)
					{
						flag19 = true;
					}
					if (objectReal10.objectRealID == objectReal9.objectRealID)
					{
						flag20 = true;
					}
				}
				if (quest.triggerPoint == 0 && objectReal != null && (!flag18 || !objectReal.objectInvDatabase.HasItem(quest.questTargetName1)))
				{
					quest.triggerPoint = 1;
					quest.targetItem.invItemCount--;
					if (flag18)
					{
						Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", objectReal, " - ", quest.questType }));
						global::UnityEngine.Object.Destroy(objectReal.questObjectMarker.gameObject);
						objectReal.usedObject = true;
					}
					for (int num51 = 0; num51 < this.gc.itemList.Count; num51++)
					{
						Item item12 = this.gc.itemList[num51];
						if (item12.invItem.invItemName == quest.questTargetName1)
						{
							this.CreateQuestMarker(item12, quest, "QuestTarget");
							break;
						}
					}
				}
				if (quest.triggerPoint2 == 0 && objectReal8 != null && (!flag19 || !objectReal8.objectInvDatabase.HasItem(quest.questTargetName2)))
				{
					quest.triggerPoint2 = 1;
					quest.targetItem.invItemCount--;
					if (flag19)
					{
						Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", objectReal, " - ", quest.questType }));
						global::UnityEngine.Object.Destroy(objectReal8.questObjectMarker.gameObject);
						objectReal8.usedObject = true;
					}
					for (int num52 = 0; num52 < this.gc.itemList.Count; num52++)
					{
						Item item13 = this.gc.itemList[num52];
						if (item13.invItem.invItemName == quest.questTargetName2)
						{
							this.CreateQuestMarker(item13, quest, "QuestTarget");
							break;
						}
					}
				}
				if (quest.triggerPoint3 == 0 && objectReal9 != null && (!flag20 || !objectReal9.objectInvDatabase.HasItem(quest.questTargetName3)))
				{
					quest.triggerPoint3 = 1;
					quest.targetItem.invItemCount--;
					if (flag20)
					{
						Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", objectReal9, " - ", quest.questType }));
						global::UnityEngine.Object.Destroy(objectReal9.questObjectMarker.gameObject);
						objectReal9.usedObject = true;
					}
					for (int num53 = 0; num53 < this.gc.itemList.Count; num53++)
					{
						Item item14 = this.gc.itemList[num53];
						if (item14.invItem.invItemName == quest.questTargetName3)
						{
							this.CreateQuestMarker(item14, quest, "QuestTarget");
							break;
						}
					}
				}
				bool flag21 = false;
				if (objectReal != null && objectReal.objectInvDatabase.HasItem(quest.questTargetName1))
				{
					flag21 = true;
				}
				if (!flag21)
				{
					if (objectReal8 != null && objectReal8.objectInvDatabase.HasItem(quest.questTargetName2))
					{
						flag21 = true;
					}
					if (!flag21)
					{
						if (objectReal9 != null && objectReal9.objectInvDatabase.HasItem(quest.questTargetName3))
						{
							flag21 = true;
						}
						if (!flag21)
						{
							for (int num54 = 0; num54 < this.gc.itemList.Count; num54++)
							{
								Item item15 = this.gc.itemList[num54];
								if (item15.itemName == quest.questTargetName1 || item15.itemName == quest.questTargetName2 || item15.itemName == quest.questTargetName3)
								{
									flag21 = true;
								}
							}
						}
					}
				}
				if (!flag21)
				{
					this.SetQuestProgress(quest, "Completed");
					quest.tookRetrieveTarget = true;
					int num55 = 0;
					for (int num56 = 0; num56 < this.gc.playerAgentList.Count; num56++)
					{
						if (array[num56] >= num55)
						{
							quest.player = this.gc.playerAgentList[num56];
							num55 = array[num56];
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
				break;
			}
			}
			IL_3AD5:
			if (!quest.hasQuestGiver)
			{
				continue;
			}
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
				continue;
			}
			continue;
			goto IL_3AD5;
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
			Debug.Log(string.Concat(new object[] { "StartFailedCoroutine ", quest, " - ", quest.questType }));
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
			else if (status == "Failed" && quest.failureReason != string.Empty && quest.failureReason != null)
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
		string text = string.Empty;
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
							switch (questType)
							{
							case "Deliver":
								text = "Shopkeeper";
								break;
							case "Destroy":
								text = "TrashCan";
								break;
							case "DestroyAndRetrieve":
								text = "TrashCan";
								break;
							case "Escort":
								text = "Shopkeeper";
								break;
							case "FreeSlave":
								text = "Slave";
								break;
							case "GiveStatusEffect":
								text = "Shopkeeper";
								break;
							case "Kill":
								text = this.gc.Choose<string>("Shopkeeper", "Hooligans", new string[0]);
								break;
							case "KillAndRetrieve":
								text = this.gc.Choose<string>("Shopkeeper", "Hooligans", new string[0]);
								break;
							case "PrisonBreak":
								text = "Shopkeeper";
								break;
							case "Rescue":
								text = "Prostitute";
								break;
							case "RetrieveDontKill":
								text = "Shopkeeper";
								break;
							case "RoughUp":
								text = "Hooligans";
								break;
							case "UseObject":
								text = "Computer";
								break;
							}
						}
					}
					else
						switch (questType)
						{
						case "Deliver":
							text = "GangbangerB";
							break;
						case "Destroy":
							text = "TrashCan";
							break;
						case "DestroyAndRetrieve":
							text = "TrashCan";
							break;
						case "Escort":
							text = "GangbangerB";
							break;
						case "FreeSlave":
							text = "Slave";
							break;
						case "GiveStatusEffect":
							text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", new string[0]);
							break;
						case "Kill":
							text = this.gc.Choose<string>("Gangbanger", "HooligansNoGangbangers", new string[] { "BusinessOwners" });
							break;
						case "KillAndRetrieve":
							text = this.gc.Choose<string>("Gangbanger", "HooligansNoGangbangers", new string[] { "BusinessOwners" });
							break;
						case "PrisonBreak":
							text = "GangbangerB";
							break;
						case "Rescue":
							text = "GangbangerB";
							break;
						case "RetrieveDontKill":
							text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", new string[0]);
							break;
						case "RoughUp":
							text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", new string[0]);
							break;
						case "UseObject":
							text = "Computer";
							break;
						}
				}
				else
					switch (questType)
					{
					case "Deliver":
						text = "Gangbanger";
						break;
					case "Destroy":
						text = "TrashCan";
						break;
					case "DestroyAndRetrieve":
						text = "TrashCan";
						break;
					case "Escort":
						text = "Gangbanger";
						break;
					case "FreeSlave":
						text = "Slave";
						break;
					case "GiveStatusEffect":
						text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", new string[0]);
						break;
					case "Kill":
						text = this.gc.Choose<string>("GangbangerB", "HooligansNoGangbangers", new string[] { "BusinessOwners" });
						break;
					case "KillAndRetrieve":
						text = this.gc.Choose<string>("GangbangerB", "HooligansNoGangbangers", new string[] { "BusinessOwners" });
						break;
					case "PrisonBreak":
						text = "Gangbanger";
						break;
					case "Rescue":
						text = "Gangbanger";
						break;
					case "RetrieveDontKill":
						text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", new string[0]);
						break;
					case "RoughUp":
						text = this.gc.Choose<string>("HooligansNoGangbangers", "BusinessOwners", new string[0]);
						break;
					case "UseObject":
						text = "Computer";
						break;
					}
			}
			else
				switch (questType)
				{
				case "Deliver":
					text = "Hooligans";
					break;
				case "Destroy":
					text = "TrashCan";
					break;
				case "DestroyAndRetrieve":
					text = "TrashCan";
					break;
				case "Escort":
					text = "Shopkeeper";
					break;
				case "FreeSlave":
					text = "Slave";
					break;
				case "GiveStatusEffect":
					text = "Shopkeeper";
					break;
				case "Kill":
					text = this.gc.Choose<string>("DrugDealer", "Shopkeeper", new string[] { "Hooligans" });
					break;
				case "KillAndRetrieve":
					text = this.gc.Choose<string>("DrugDealer", "Shopkeeper", new string[] { "Hooligans" });
					break;
				case "PrisonBreak":
					text = this.gc.Choose<string>("DrugDealer", "Slave", new string[0]);
					break;
				case "Rescue":
					text = this.gc.Choose<string>("Prostitute", "Slave", new string[0]);
					break;
				case "RetrieveDontKill":
					text = "Shopkeeper";
					break;
				case "RoughUp":
					text = "Hooligans";
					break;
				case "UseObject":
					text = "Computer";
					break;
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
		string text = string.Empty;
		if (myAgent != null)
		{
			text = myAgent.agentName;
			if (myAgent.statusEffects.customShapeShifter)
			{
			}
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
			if ((agent.localPlayer || this.gc.serverPlayer) && this.CanHaveBigQuest(agent))
			{
				string bigQuest = agent.bigQuest;
				switch (bigQuest)
				{
				case "Gangbanger":
					if (myObject.objectName == "GangbangerB")
					{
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
							for (int j = 0; j < this.gc.playerAgentList.Count; j++)
							{
								if (this.gc.playerAgentList[j].bigQuest == agent.bigQuest)
								{
									this.gc.playerAgentList[j].oma.NetworkbigQuestTarget1 = "x";
								}
							}
							return true;
						}
					}
					goto IL_211F;
				case "GangbangerB":
					if (myObject.objectName == "Gangbanger")
					{
						Agent agent3 = (Agent)myObject;
						if (agent3.isPlayer == 0 && !agent3.hasOptionalQuest)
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
					}
					goto IL_211F;
				case "MechPilot":
					if (myObject.objectName == "Gangbanger" || myObject.objectName == "GangbangerB" || myObject.objectName == "Mafia" || myObject.objectName == "DrugDealer" || myObject.objectName == "Cannibal" || myObject.objectName == "Slavemaster" || myObject.objectName == "Thief" || myObject.objectName == "Vampire")
					{
						Agent agent4 = (Agent)myObject;
						if (agent4.isPlayer == 0 && ((agent.localPlayer && !this.gc.loadCompleteReally) || (!agent.localPlayer && !agent4.warZoneAgent) || (agent.localPlayer && !this.gc.serverPlayer && myObject.isBigQuestObject) || agent4.mechPilotTarget) && agent4.rescueForQuest == null)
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
								agent4.mechPilotTarget = true;
								agent4.wontFlee = true;
								if (agent4.prisoner == 0)
								{
									if (agent4.agentInvDatabase.equippedWeapon.invItemName != "Fist")
									{
										agent4.agentInvDatabase.DestroyItem(agent4.agentInvDatabase.equippedWeapon);
									}
									agent4.inventory.DontPlayPickupSounds(true);
									agent4.inventory.AddRandWeapon();
									agent4.inventory.DontPlayPickupSounds(false);
								}
								bool flag = false;
								for (int l = 0; l < this.gc.playerAgentList.Count; l++)
								{
									if (this.gc.playerAgentList[l].bigQuest == "MechPilot" && this.gc.playerAgentList[l].localPlayer)
									{
										flag = true;
										break;
									}
								}
								bool flag2 = false;
								if (agent4.questObjectMarker == null)
								{
									flag2 = true;
								}
								else if (agent4.questObjectMarker.colorInvis)
								{
									flag2 = true;
								}
								if (flag2)
								{
									if (flag)
									{
										myObject.showBigQuestMarker = true;
										myObject.bigQuestMarkerAlwaysSeen = true;
										myObject.bigQuestMarkerMustBeDiscovered = true;
									}
									if (this.gc.multiplayerMode)
									{
										Debug.Log("MULT " + myObject);
										this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(myObject.objectNetID, "MechPilot", false);
									}
								}
								agent.oma.NetworkbigQuestTarget1 = "x";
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
					}
					goto IL_211F;
				case "Gorilla":
					if (myObject.objectName == "Gorilla")
					{
						Agent agent5 = (Agent)myObject;
						if (agent5.prisoner != 0 && agent5.isPlayer == 0 && !agent5.hasOptionalQuest)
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
								for (int n = 0; n < this.gc.playerAgentList.Count; n++)
								{
									if (this.gc.playerAgentList[n].bigQuest == agent.bigQuest)
									{
										this.gc.playerAgentList[n].oma.NetworkbigQuestTarget1 = "x";
									}
								}
							}
							return true;
						}
					}
					goto IL_211F;
				case "Thief":
					if (myObject.objectName == "ChestBasic" || myObject.objectName == "Safe")
					{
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
								for (int num2 = 0; num2 < this.gc.playerAgentList.Count; num2++)
								{
									if (this.gc.playerAgentList[num2].bigQuest == agent.bigQuest)
									{
										this.gc.playerAgentList[num2].oma.NetworkbigQuestTarget1 = "x";
									}
								}
							}
							agent.oma.NetworkbigQuestTarget1 = "x";
							return true;
						}
					}
					goto IL_211F;
				case "Athlete":
					if (agent.oma.bigQuestTarget1 == string.Empty && this.gc.serverPlayer)
					{
						List<string> list = new List<string>();
						List<int> list2 = new List<int>();
						for (int num3 = 0; num3 < this.gc.objectRealList.Count; num3++)
						{
							ObjectReal objectReal2 = this.gc.objectRealList[num3];
							if (objectReal2.breakForAthleteQuest && !objectReal2.hasOptionalQuest)
							{
								if (!list.Contains(objectReal2.objectName))
								{
									list.Add(objectReal2.objectName);
									list2.Add(1);
								}
								else
								{
									for (int num4 = 0; num4 < list.Count; num4++)
									{
										if (list[num4] == objectReal2.objectName)
										{
											int num;
											List<int> list3;
											(list3 = list2)[num = num4] = list3[num] + 1;
										}
									}
								}
							}
						}
						if (list.Count > 0)
						{
							global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
							bool flag3 = false;
							int num5 = 0;
							do
							{
								int num6 = global::UnityEngine.Random.Range(0, list.Count);
								agent.oma.NetworkbigQuestTarget1 = list[num6];
								if (list2[num6] >= 3 && list2[num6] <= 12)
								{
									flag3 = true;
								}
								num5++;
							}
							while (!flag3 && num5 < 100);
							if (!flag3)
							{
								num5 = 0;
								do
								{
									int num7 = global::UnityEngine.Random.Range(0, list.Count);
									agent.oma.NetworkbigQuestTarget1 = list[num7];
									if (list2[num7] >= 2 && list2[num7] <= 16)
									{
										flag3 = true;
									}
									num5++;
								}
								while (!flag3 && num5 < 100);
								if (!flag3)
								{
									num5 = 0;
									do
									{
										int num8 = global::UnityEngine.Random.Range(0, list.Count);
										agent.oma.NetworkbigQuestTarget1 = list[num8];
										if (list2[num8] >= 1)
										{
											flag3 = true;
										}
										num5++;
									}
									while (!flag3 && num5 < 100);
								}
							}
						}
					}
					if (myObject.objectName == agent.oma.bigQuestTarget1 && agent.oma.bigQuestTarget1 != string.Empty)
					{
						ObjectReal objectReal3 = (ObjectReal)myObject;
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
						Debug.Log("Jock Object: " + myObject);
						return true;
					}
					goto IL_211F;
				case "Soldier":
					if ((myObject.objectName == "Generator" || myObject.objectName == "Generator2") && !myObject.hasOptionalQuest)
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
						agent.oma.NetworkbigQuestTarget1 = "x";
						if (this.gc.serverPlayer && this.gc.multiplayerMode)
						{
							for (int num9 = 0; num9 < this.gc.playerAgentList.Count; num9++)
							{
								if (this.gc.playerAgentList[num9].bigQuest == agent.bigQuest)
								{
									this.gc.playerAgentList[num9].oma.NetworkbigQuestTarget1 = "x";
								}
							}
						}
						return true;
					}
					goto IL_211F;
				case "RobotPlayer":
					if (myObject.objectName == "PowerBox" && !myObject.hasOptionalQuest)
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
							for (int num10 = 0; num10 < this.gc.playerAgentList.Count; num10++)
							{
								if (this.gc.playerAgentList[num10].bigQuest == agent.bigQuest)
								{
									this.gc.playerAgentList[num10].oma.NetworkbigQuestTarget1 = "x";
								}
							}
						}
						return true;
					}
					goto IL_211F;
				case "Vampire":
				{
					List<Agent> list4 = new List<Agent>();
					bool flag4 = false;
					if (agent.oma.bigQuestTarget1 == string.Empty && this.gc.serverPlayer && !this.gc.loadLevel.setSecretWerewolf)
					{
						if (!this.gc.loadLevel.LevelContainsMayor())
						{
							for (int num11 = 0; num11 < this.gc.agentList.Count; num11++)
							{
								Agent agent6 = this.gc.agentList[num11];
								if (agent6.isPlayer == 0 && !agent6.dead && !agent6.objectAgent && !agent6.oma.rioter && !agent6.ghost && !agent6.inhuman && !agent6.beast && !agent6.zombified && !agent6.oma.hidden && !agent6.oma.secretWerewolf && agent6.agentName != "Assassin" && agent6.agentName != "Custom" && !agent6.arsonist && agent6.hasStartingChunkReal && agent6.agentName != "Vampire")
								{
									if (!agent6.QuestInvolvementFull())
									{
										list4.Add(agent6);
									}
								}
								else if (agent6.oma.secretWerewolf)
								{
									if (!this.bigQuestObjectList.Contains(agent6))
									{
										this.bigQuestObjectList.Add(agent6);
									}
									if (!agent.localPlayer)
									{
										agent6.noBigQuestMarker = true;
									}
									agent6.isBigQuestObject = true;
									agent6.bigQuestType = agent.bigQuest;
									agent6.noBigQuestMarker = true;
									flag4 = true;
								}
							}
							if (!flag4)
							{
								global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
								int num12 = global::UnityEngine.Random.Range(0, list4.Count);
								Agent agent7 = list4[num12];
								agent7.oma.secretWerewolf = true;
								agent.oma.NetworkbigQuestTarget1 = "x";
								if (!this.bigQuestObjectList.Contains(agent7))
								{
									this.bigQuestObjectList.Add(agent7);
								}
								if (!agent.localPlayer)
								{
									agent7.noBigQuestMarker = true;
								}
								agent7.isBigQuestObject = true;
								agent7.bigQuestType = agent.bigQuest;
								agent7.noBigQuestMarker = true;
								Debug.Log("Secret Werewolf: " + agent7);
							}
						}
						Debug.Log("Set Secret Werewolf");
						this.gc.loadLevel.setSecretWerewolf = true;
					}
					if (myObject.isAgent)
					{
						Agent agent8 = (Agent)myObject;
						if (agent8.oma.secretWerewolf)
						{
							return true;
						}
					}
					goto IL_211F;
				}
				case "Guard":
					if (myObject.isAgent)
					{
						Agent agent9 = (Agent)myObject;
						if (agent9.guardTargetKill)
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
							for (int num13 = 0; num13 < this.gc.playerAgentList.Count; num13++)
							{
								if (this.gc.playerAgentList[num13].bigQuest == agent.bigQuest)
								{
									this.gc.playerAgentList[num13].oma.NetworkbigQuestTarget1 = "x";
								}
							}
							return true;
						}
						List<Agent> list5 = new List<Agent>();
						List<int> list6 = new List<int>();
						bool flag5 = false;
						for (int num14 = 0; num14 < 3; num14++)
						{
							if (!flag5 && list5.Count == 0 && agent.oma.bigQuestTarget1 == string.Empty && this.gc.serverPlayer)
							{
								if (!this.gc.loadLevel.LevelContainsMayor() && (!(this.gc.levelFeeling == "WarZone") || this.gc.levelTheme != 2) && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "Ooze")
								{
									base.StartCoroutine(this.InitialGuardTargetCheck());
									for (int num15 = 0; num15 < this.gc.agentList.Count; num15++)
									{
										Agent agent10 = this.gc.agentList[num15];
										if (agent10.isPlayer == 0 && !agent10.dead && !agent10.objectAgent && !agent10.oma.rioter && !agent10.ghost && !agent10.inhuman && !agent10.beast && !agent10.zombified && !agent10.oma.hidden && !agent10.oma.guardTarget && agent10.agentName != "Assassin" && agent10.agentName != "Custom" && agent10.agentName != "Cannibal" && agent10.agentName != "Guard" && agent10.agentName != "Guard2" && agent10.agentName != "Bouncer" && !agent10.arsonist && !agent10.oma.secretWerewolf && agent10.hasStartingChunkReal && agent10.ownerID != 0 && (agent10.oma.modProtectsProperty == 0 || (agent10.oma.modProtectsProperty == 2 && num14 > 0)))
										{
											if (!agent10.QuestInvolvementFull())
											{
												bool flag6 = false;
												if (num14 == 0 || num14 == 1)
												{
													foreach (Quest quest in this.gc.quests.mainQuestList)
													{
														if (quest.chunkTarget == agent10.startingChunk || quest.chunkQuestGiver == agent10.startingChunk || quest.chunkQuestEnder == agent10.startingChunk)
														{
															flag6 = true;
															break;
														}
													}
												}
												if (!flag6)
												{
													list5.Add(agent10);
													if (!list6.Contains(agent10.startingChunk))
													{
														list6.Add(agent10.startingChunk);
													}
												}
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
												for (int num16 = 0; num16 < this.gc.playerAgentList.Count; num16++)
												{
													if (this.gc.playerAgentList[num16].bigQuest == "Guard" && this.gc.playerAgentList[num16].localPlayer)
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
													Debug.Log("MULT " + agent10);
													this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent10.objectNetID, "Guard", false);
												}
											}
											flag5 = true;
										}
										else if (agent10.guardTargetKill && this.gc.multiplayerMode)
										{
											Debug.Log("SETGUARD " + agent10);
											this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent10.objectNetID, "Guard", false);
										}
									}
									if (!flag5 && list6.Count > 0 && (list6.Count >= 3 || !this.guardTargetCheck || this.gc.levelTheme == 2) && (list6.Count >= 2 || !this.guardTargetCheck || this.gc.levelTheme != 2))
									{
										global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
										int num17 = global::UnityEngine.Random.Range(0, list5.Count);
										Agent agent11 = list5[num17];
										agent11.oma.guardTarget = true;
										agent.oma.NetworkbigQuestTarget1 = "x";
										agent11.isBigQuestObject = true;
										agent11.bigQuestType = agent.bigQuest;
										bool flag8 = false;
										for (int num18 = 0; num18 < this.gc.playerAgentList.Count; num18++)
										{
											if (this.gc.playerAgentList[num18].bigQuest == "Guard" && this.gc.playerAgentList[num18].localPlayer)
											{
												flag8 = true;
												break;
											}
										}
										if (flag8)
										{
											agent11.showBigQuestMarker = true;
											agent11.bigQuestMarkerAlwaysSeen = true;
											agent11.bigQuestMarkerMustBeDiscovered = true;
											agent11.SpawnNewMapMarker();
										}
										if (this.gc.serverPlayer)
										{
											agent11.agentInteractions.BecomeFriendlyWithAlliesAllInChunk(agent11, agent);
										}
										if (this.gc.multiplayerMode)
										{
											Debug.Log("MULT");
											this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent11.objectNetID, "Guard", false);
										}
										Debug.Log("Guard Target: " + agent11);
									}
								}
								Debug.Log("Set Guard Target");
							}
						}
						if (myObject.isAgent)
						{
							Agent agent12 = (Agent)myObject;
							if (agent12.oma.guardTarget)
							{
								return true;
							}
						}
					}
					goto IL_211F;
				case "Assassin":
					if (myObject.isAgent)
					{
						if (myObject.oma.assassinTarget)
						{
							Agent agent13 = (Agent)myObject;
							if (agent13.isPlayer == 0)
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
						}
						else if (myObject.oma.assassinTargetExtra)
						{
							Agent agent14 = (Agent)myObject;
							if (agent14.isPlayer == 0)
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
						}
					}
					goto IL_211F;
				case "Bouncer":
					if (myObject.isAgent && myObject.oma.bodyGuarded)
					{
						Agent agent15 = (Agent)myObject;
						if (agent15.isPlayer == 0)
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
							for (int num21 = 0; num21 < this.gc.playerAgentList.Count; num21++)
							{
								if (this.gc.playerAgentList[num21].bigQuest == agent.bigQuest)
								{
									this.gc.playerAgentList[num21].oma.NetworkbigQuestTarget1 = "x";
								}
							}
							return true;
						}
					}
					goto IL_211F;
				case "Courier":
					if (myObject.isAgent)
					{
						if (myObject.oma.hasCourierPackage)
						{
							Agent agent16 = (Agent)myObject;
							if (agent16.isPlayer == 0)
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
								for (int num22 = 0; num22 < this.gc.playerAgentList.Count; num22++)
								{
									if (this.gc.playerAgentList[num22].bigQuest == agent.bigQuest)
									{
										this.gc.playerAgentList[num22].oma.NetworkbigQuestTarget1 = "x";
									}
								}
								return true;
							}
						}
					}
					else if (myObject.objectName == "ATMMachine")
					{
						ATMMachine atmmachine = (ATMMachine)myObject;
						if (atmmachine.readyForDelivery)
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
					}
					goto IL_211F;
				case "Scientist":
					if (myObject.objectName == "Crate")
					{
						Crate crate = (Crate)myObject;
						if (crate.supplyCrate == "Scientist")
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
					}
					goto IL_211F;
				case "Firefighter":
				{
					List<Agent> list7 = new List<Agent>();
					bool flag9 = false;
					if (agent.oma.bigQuestTarget1 == string.Empty && this.gc.serverPlayer && !this.gc.loadLevel.setArsonist)
					{
						if (!this.gc.loadLevel.LevelContainsMayor())
						{
							for (int num23 = 0; num23 < this.gc.agentList.Count; num23++)
							{
								Agent agent17 = this.gc.agentList[num23];
								if (agent17.isPlayer == 0 && !agent17.dead && !agent17.objectAgent && !agent17.oma.rioter && !agent17.ghost && !agent17.inhuman && !agent17.beast && !agent17.zombified && !agent17.oma.hidden && !agent17.arsonist && !agent17.oma.secretWerewolf && agent17.ownerID == 0 && agent17.startingChunk == 0 && !agent17.enforcer && !agent17.upperCrusty && agent17.agentName != "Assassin" && agent17.agentName != "Custom")
								{
									if (!agent17.QuestInvolvementFull())
									{
										list7.Add(agent17);
									}
								}
								else if (agent17.arsonist)
								{
									if (!this.bigQuestObjectList.Contains(agent17))
									{
										this.bigQuestObjectList.Add(agent17);
									}
									if (!agent.localPlayer)
									{
										agent17.noBigQuestMarker = true;
									}
									agent17.isBigQuestObject = true;
									agent17.bigQuestType = agent.bigQuest;
									agent17.noBigQuestMarker = true;
									flag9 = true;
								}
							}
							if (!flag9)
							{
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
					if (myObject.isAgent)
					{
						Agent agent18 = (Agent)myObject;
						if (agent18.arsonist)
						{
							return true;
						}
					}
					goto IL_211F;
				}

					goto IL_211F;
				}
				if (agent.oma.bigQuestTarget1 == string.Empty)
				{
					agent.oma.NetworkbigQuestTarget1 = "x";
					return false;
				}
			}
			IL_211F:;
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
		bool flag = this.gc.challenges.Contains("QuickGame");
		string bigQuest = myPlayer.bigQuest;
		switch (bigQuest)
		{
		case "Gangbanger":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "GangbangerB":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "MechPilot":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Guard":
			if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestObjectCountTotal == 0)
			{
				return true;
			}
			break;
		case "Zombie":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Cop":
			if (myPlayer.oma.bigQuestObjectCount >= 10)
			{
				return true;
			}
			break;
		case "Doctor":
			if (myPlayer.oma.bigQuestObjectCount < 2)
			{
				return true;
			}
			break;
		case "Bouncer":
			if (!myPlayer.statusEffects.hasTrait("Bodyguard"))
			{
				return false;
			}
			if (myPlayer.oma.bigQuestObjectCount < 1)
			{
				return true;
			}
			break;
		case "Businessman":
			if (myPlayer.agentName == "Custom" && !myPlayer.statusEffects.hasTrait("Addict"))
			{
				return false;
			}
			if (myPlayer.oma.bigQuestObjectCount < 2)
			{
				return true;
			}
			break;
		case "Firefighter":
			if (myPlayer.oma.bigQuestObjectCount < 3)
			{
				return true;
			}
			break;
		case "ShapeShifter":
			if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
			{
				return true;
			}
			break;
		case "Hacker":
			if (myPlayer.oma.bigQuestObjectCount >= 1)
			{
				return true;
			}
			break;
		case "Werewolf":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Demolitionist":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Bartender":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Alien":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Gorilla":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Thief":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Wrestler":
			if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
			{
				return true;
			}
			break;
		case "Athlete":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Comedian":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Slavemaster":
			if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
			{
				return true;
			}
			break;
		case "Soldier":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "RobotPlayer":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Vampire":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Hobo":
			if (myPlayer.oma.bigQuestObjectCount >= 50)
			{
				return true;
			}
			break;
		case "Mafia":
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
			break;
		case "Courier":
			if (myPlayer.oma.bigQuestObjectCount >= 4)
			{
				return true;
			}
			break;
		case "Cannibal":
			if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
			{
				return true;
			}
			break;
		case "Shopkeeper":
			if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
			{
				return true;
			}
			break;
		case "Assassin":
			if (myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal)
			{
				return true;
			}
			break;
		case "Scientist":
			if ((myPlayer.oma.bigQuestObjectCount >= myPlayer.oma.bigQuestObjectCountTotal && myPlayer.oma.bigQuestObjectCountTotal != 0) || myPlayer.oma.bigQuestTarget1 == "x")
			{
				return true;
			}
			break;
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
		switch (bigQuest)
		{
		case "Gangbanger":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "GangbangerB":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "MechPilot":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Guard":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Zombie":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Cop":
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
			break;
		case "Doctor":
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
			break;
		case "Bouncer":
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
			break;
		case "Businessman":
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
			break;
		case "Firefighter":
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
			break;
		case "ShapeShifter":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Hacker":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Werewolf":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Demolitionist":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Bartender":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Alien":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Gorilla":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Thief":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Wrestler":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Athlete":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Comedian":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Slavemaster":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Soldier":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "RobotPlayer":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Vampire":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Hobo":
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
			break;
		case "Mafia":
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
			break;
		case "Courier":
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
			break;
		case "Cannibal":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Shopkeeper":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Assassin":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
		case "Scientist":
			if (this.standardThemeCheck(myPlayer) && this.CheckIfBigQuestCompleteFloor(myPlayer))
			{
				return true;
			}
			break;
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
		switch (bigQuest)
		{
		case "Gangbanger":
			return this.StandardRunCheck(myPlayer);
		case "GangbangerB":
			return this.StandardRunCheck(myPlayer);
		case "MechPilot":
			return this.StandardRunCheck(myPlayer);
		case "Guard":
			return this.StandardRunCheck(myPlayer);
		case "Zombie":
			return this.StandardRunCheck(myPlayer);
		case "Cop":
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
			break;
		case "Doctor":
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
			break;
		case "Bouncer":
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
			break;
		case "Businessman":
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
			break;
		case "Firefighter":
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
			break;
		case "ShapeShifter":
			return this.StandardRunCheck(myPlayer);
		case "Hacker":
			return this.StandardRunCheck(myPlayer);
		case "Werewolf":
			return this.StandardRunCheck(myPlayer);
		case "Demolitionist":
			return this.StandardRunCheck(myPlayer);
		case "Bartender":
			return this.StandardRunCheck(myPlayer);
		case "Alien":
			return this.StandardRunCheck(myPlayer);
		case "Gorilla":
			return this.StandardRunCheck(myPlayer);
		case "Thief":
			return this.StandardRunCheck(myPlayer);
		case "Wrestler":
			return this.StandardRunCheck(myPlayer);
		case "Athlete":
			return this.StandardRunCheck(myPlayer);
		case "Comedian":
			return this.StandardRunCheck(myPlayer);
		case "Slavemaster":
			return this.StandardRunCheck(myPlayer);
		case "Soldier":
			return this.StandardRunCheck(myPlayer);
		case "RobotPlayer":
			return this.StandardRunCheck(myPlayer);
		case "Vampire":
			return this.StandardRunCheck(myPlayer);
		case "Hobo":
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
			break;
		case "Mafia":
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
			break;
		case "Courier":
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
			break;
		case "Cannibal":
			return this.StandardRunCheck(myPlayer);
		case "Shopkeeper":
			return this.StandardRunCheck(myPlayer);
		case "Assassin":
			return this.StandardRunCheck(myPlayer);
		case "Scientist":
			return this.StandardRunCheck(myPlayer);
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
			string bigQuest = agent.bigQuest;
			switch (bigQuest)
			{
			case "Guard":
			{
				bool flag = false;
				bool flag2 = false;
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					if (this.gc.agentList[j].oma.guardTarget)
					{
						relStatus relCode = this.gc.agentList[j].relationships.GetRelCode(agent);
						if (this.gc.agentList[j].dead || relCode == relStatus.Hostile || relCode == relStatus.Annoyed)
						{
							bool flag3 = false;
							for (int k = 0; k < this.gc.agentList.Count; k++)
							{
								if (this.gc.agentList[k].guardTargetKill)
								{
									flag3 = true;
									break;
								}
							}
							if (!flag3)
							{
								if (this.gc.agentList[j].startingChunk != 0)
								{
									this.triedBigQuestChunks.Add(this.gc.agentList[j].startingChunk);
								}
								if (this.triedBigQuestChunks.Count == 0)
								{
									this.triedBigQuestChunks.Add(9999);
								}
								this.gc.agentList[j].oma.guardTarget = false;
								if (this.gc.agentList[j].nonQuestObjectMarker != null)
								{
									global::UnityEngine.Object.Destroy(this.gc.agentList[j].nonQuestObjectMarker.gameObject);
								}
								if (this.gc.multiplayerMode && this.gc.serverPlayer)
								{
									this.gc.playerAgent.objectMult.CallRpcDestroyQuestMarker(this.gc.agentList[j].objectNetID);
								}
								List<Agent> list = new List<Agent>();
								List<int> list2 = new List<int>();
								if (this.gc.serverPlayer)
								{
									if (!this.gc.loadLevel.LevelContainsMayor() && (!(this.gc.levelFeeling == "WarZone") || this.gc.levelTheme != 2) && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "Ooze")
									{
										for (int l = 0; l < this.gc.agentList.Count; l++)
										{
											Agent agent2 = this.gc.agentList[l];
											if (agent2.isPlayer == 0 && !agent2.dead && !agent2.objectAgent && !agent2.oma.rioter && !agent2.ghost && !agent2.inhuman && !agent2.beast && !agent2.zombified && !agent2.oma.hidden && !agent2.oma.guardTarget && agent2.agentName != "Assassin" && agent2.agentName != "Custom" && agent2.agentName != "Cannibal" && agent2.agentName != "Guard" && agent2.agentName != "Guard2" && agent2.agentName != "Bouncer" && !agent2.arsonist && !agent2.oma.secretWerewolf && agent2.hasStartingChunkReal && agent2.ownerID != 0 && (agent2.startingChunk != this.gc.agentList[j].startingChunk || agent2.startingChunk == 0) && (agent2.oma.modProtectsProperty == 0 || (agent2.oma.modProtectsProperty == 2 && i > 0)))
											{
												relStatus relCode2 = agent2.relationships.GetRelCode(agent);
												if (!agent2.QuestInvolvementFull() && relCode2 != relStatus.Annoyed && relCode2 != relStatus.Hostile && !this.triedBigQuestChunks.Contains(agent2.startingChunk))
												{
													list.Add(agent2);
													if (!list2.Contains(agent2.startingChunk))
													{
														list2.Add(agent2.startingChunk);
													}
												}
											}
										}
										if (list2.Count > 0 && (list2.Count >= 3 || !this.guardTargetCheck || this.gc.levelTheme == 2) && (list2.Count >= 2 || !this.guardTargetCheck || this.gc.levelTheme != 2))
										{
											global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
											int num2 = global::UnityEngine.Random.Range(0, list.Count);
											Agent agent3 = list[num2];
											agent3.oma.guardTarget = true;
											agent.oma.NetworkbigQuestTarget1 = "x";
											agent3.isBigQuestObject = true;
											agent3.bigQuestType = agent.bigQuest;
											bool flag4 = false;
											for (int m = 0; m < this.gc.playerAgentList.Count; m++)
											{
												if (this.gc.playerAgentList[m].bigQuest == "Guard" && this.gc.playerAgentList[m].localPlayer)
												{
													flag4 = true;
													break;
												}
											}
											if (flag4)
											{
												agent3.showBigQuestMarker = true;
												agent3.bigQuestMarkerAlwaysSeen = true;
												agent3.SpawnNewMapMarker();
											}
											if (this.gc.serverPlayer)
											{
												agent3.agentInteractions.BecomeFriendlyWithAlliesAllInChunk(agent3, agent);
											}
											if (this.gc.multiplayerMode)
											{
												Debug.Log("MULT");
												this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent3.objectNetID, "Guard", false);
											}
											for (int n = 0; n < this.gc.playerAgentList.Count; n++)
											{
												if (this.gc.playerAgentList[n].bigQuest == "Guard")
												{
													this.gc.spawnerMain.SpawnStatusText(this.gc.playerAgentList[n], "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
												}
											}
											Debug.Log("Guard Target: " + agent3);
										}
										else if (this.gc.loadCompleteReally && !this.guardTargetCheck)
										{
											Debug.Log("Guard Target Fail");
											for (int num3 = 0; num3 < this.gc.playerAgentList.Count; num3++)
											{
												if (this.gc.playerAgentList[num3].bigQuest == "Guard")
												{
													this.gc.spawnerMain.SpawnStatusText(this.gc.playerAgentList[num3], "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
													this.gc.playerAgentList[num3].oma.NetworkbigQuestTarget1 = string.Empty;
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
						flag = true;
					}
					else if (this.gc.agentList[j].guardTargetKill)
					{
						flag2 = true;
						break;
					}
				}
				if (flag && !flag2)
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
				else if (!flag && !flag2 && this.triedBigQuestChunks.Count > 0)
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
				break;
			}
			case "Zombie":
				if (this.gc.levelFeeling == "WarZone")
				{
					agent.bigQuestObjectCountTemp = 0;
					agent.bigQuestObjectCountTotalTemp = 0;
				}
				else
				{
					float num4 = 0f;
					float num5 = 0f;
					for (int num6 = 0; num6 < this.gc.agentList.Count; num6++)
					{
						Agent agent4 = this.gc.agentList[num6];
						if (agent4.oma.bigQuestObjectCountTotal == 0 && this.gc.loadLevel.startedSetupMore && agent4.isPlayer == 0 && (!agent4.dead || agent4.teleporting) && !agent4.objectAgent && !agent4.ghost && !agent4.inhuman && !agent4.zombified && !agent4.warZoneAgent)
						{
							num5 += 1f;
						}
						try
						{
							if (agent4.zombified && agent4.isPlayer == 0)
							{
								num4 += 1f;
							}
						}
						catch
						{
						}
					}
					agent.bigQuestObjectCountTemp = (int)num4;
					if (this.gc.loadCompleteEarly)
					{
						if (agent.oma.bigQuestObjectCountTotal == 0)
						{
							agent.bigQuestObjectCountTotalTemp = (int)(num5 * 0.25f);
						}
						else
						{
							agent.bigQuestObjectCountTotalTemp = agent.oma.bigQuestObjectCountTotal;
						}
					}
				}
				break;
			case "Cop":
				array[i] = true;
				break;
			case "Doctor":
				array[i] = true;
				break;
			case "Bouncer":
				array[i] = true;
				break;
			case "Businessman":
				array[i] = true;
				break;
			case "Firefighter":
				array[i] = true;
				break;
			case "ShapeShifter":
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
						int num7 = 0;
						int num8 = 0;
						for (int num9 = 0; num9 < this.gc.agentList.Count; num9++)
						{
							Agent agent5 = this.gc.agentList[num9];
							if (agent5.agentName == agent.oma.bigQuestTarget1)
							{
								if (agent5.isPlayer == 0 && (!agent5.dead || agent5.teleporting) && !agent5.objectAgent && !agent5.ghost && !agent5.inhuman && !agent5.hologram && !agent5.preventsMindControl && !agent5.shapeShifter && !agent5.oma.hidden && agent5.agentName != "Assassin" && agent5.agentName != "Custom" && !agent5.QuestInvolvementFull())
								{
									num7++;
								}
							}
							else if (agent5.agentName == agent.oma.bigQuestTarget2 && agent5.isPlayer == 0 && !agent5.dead && !agent5.objectAgent && !agent5.ghost && !agent5.inhuman && !agent5.hologram && !agent5.preventsMindControl && !agent5.shapeShifter && !agent5.oma.hidden && agent5.agentName != "Assassin" && agent5.agentName != "Custom" && agent5.questEnderQuest == null && agent5.questGiverQuest == null && agent5.rescueForQuest == null)
							{
								num8++;
							}
						}
						for (int num10 = 0; num10 < this.gc.playerAgentList.Count; num10++)
						{
							Agent agent6 = this.gc.playerAgentList[num10];
							if (agent6.agentName == agent.oma.bigQuestTarget1 && agent6.possessing)
							{
								num7++;
							}
							if (agent6.agentName == agent.oma.bigQuestTarget2 && agent6.possessing)
							{
								num8++;
							}
						}
						if (num7 == 0 && num8 == 0)
						{
							agent.oma.NetworkbigQuestTarget1 = string.Empty;
							agent.oma.NetworkbigQuestTarget2 = string.Empty;
							agent.oma.bigQuestObjectCountTotal = 255;
						}
						else if ((num7 == 0 || num8 == 0) && agent.oma.bigQuestObjectCountTotal != 0)
						{
							agent.setUpBigQuestDetails = false;
							agent.oma.NetworkbigQuestTarget1 = string.Empty;
							agent.oma.NetworkbigQuestTarget2 = string.Empty;
							agent.oma.bigQuestObjectCountTotal = 255;
							flag5 = true;
						}
					}
				}
				if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
				{
					agent.setUpBigQuestDetails = true;
					List<string> list3 = new List<string>();
					List<string> list4 = new List<string>();
					List<int> list5 = new List<int>();
					List<int> list6 = new List<int>();
					for (int num11 = 0; num11 < this.gc.agentList.Count; num11++)
					{
						Agent agent7 = this.gc.agentList[num11];
						if (agent7.isPlayer == 0 && (!agent7.dead || agent7.teleporting) && !agent7.objectAgent && !agent7.ghost && !agent7.inhuman && !agent7.hologram && !agent7.preventsMindControl && !agent7.shapeShifter && !agent7.oma.hidden && agent7.agentName != "Assassin" && agent7.agentName != "Custom")
						{
							if (!agent7.QuestInvolvementFull())
							{
								if (!list3.Contains(agent7.agentName))
								{
									list3.Add(agent7.agentName);
									list5.Add(1);
								}
								else
								{
									for (int num12 = 0; num12 < list3.Count; num12++)
									{
										if (list3[num12] == agent7.agentName)
										{
											int num;
											List<int> list7;
											(list7 = list5)[num = num12] = list7[num] + 1;
											break;
										}
									}
								}
							}
							if (agent7.questEnderQuest == null && agent7.questGiverQuest == null && agent7.rescueForQuest == null)
							{
								if (!list4.Contains(agent7.agentName))
								{
									list4.Add(agent7.agentName);
									list6.Add(1);
								}
								else
								{
									for (int num13 = 0; num13 < list4.Count; num13++)
									{
										if (list4[num13] == agent7.agentName)
										{
											List<int> list7;
											int num14;
											(list7 = list6)[num14 = num13] = list7[num14] + 1;
											break;
										}
									}
								}
							}
						}
					}
					bool flag6 = false;
					bool flag7 = false;
					int num15 = 0;
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
					do
					{
						if (list3.Count > 0)
						{
							int num16 = global::UnityEngine.Random.Range(0, list3.Count);
							agent.oma.NetworkbigQuestTarget1 = list3[num16];
							if (list5[num16] >= 3)
							{
								flag6 = true;
							}
						}
						num15++;
					}
					while (!flag6 && num15 < 100);
					if (!flag6)
					{
						num15 = 0;
						do
						{
							if (list3.Count > 0)
							{
								int num17 = global::UnityEngine.Random.Range(0, list3.Count);
								agent.oma.NetworkbigQuestTarget1 = list3[num17];
								if (list5[num17] >= 2)
								{
									flag6 = true;
								}
							}
							num15++;
						}
						while (!flag6 && num15 < 100);
						if (!flag6)
						{
							num15 = 0;
							do
							{
								if (list3.Count > 0)
								{
									int num18 = global::UnityEngine.Random.Range(0, list3.Count);
									agent.oma.NetworkbigQuestTarget1 = list3[num18];
									if (list5[num18] >= 1)
									{
										flag6 = true;
									}
								}
								num15++;
							}
							while (!flag6 && num15 < 100);
						}
					}
					num15 = 0;
					do
					{
						if (list4.Count > 0)
						{
							int num19 = global::UnityEngine.Random.Range(0, list4.Count);
							agent.oma.NetworkbigQuestTarget2 = list4[num19];
							if (list6[num19] >= 3 && agent.oma.bigQuestTarget1 != agent.oma.bigQuestTarget2)
							{
								flag7 = true;
							}
						}
						num15++;
					}
					while (!flag7 && num15 < 100);
					if (!flag7)
					{
						num15 = 0;
						do
						{
							if (list4.Count > 0)
							{
								int num20 = global::UnityEngine.Random.Range(0, list4.Count);
								agent.oma.NetworkbigQuestTarget2 = list4[num20];
								if (list6[num20] >= 2 && agent.oma.bigQuestTarget1 != agent.oma.bigQuestTarget2)
								{
									flag7 = true;
								}
							}
							num15++;
						}
						while (!flag7 && num15 < 100);
						if (!flag7)
						{
							num15 = 0;
							do
							{
								if (list4.Count > 0)
								{
									int num21 = global::UnityEngine.Random.Range(0, list4.Count);
									agent.oma.NetworkbigQuestTarget2 = list4[num21];
									if (list6[num21] >= 1 && agent.oma.bigQuestTarget1 != agent.oma.bigQuestTarget2)
									{
										flag7 = true;
									}
								}
								num15++;
							}
							while (!flag7 && num15 < 100);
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
					if (flag5 && agent.oma.bigQuestTarget1 != string.Empty && agent.oma.bigQuestTarget2 != string.Empty && agent.oma.bigQuestTarget1 != agent.oma.bigQuestTarget2)
					{
						this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
					}
				}
				break;
			}
			case "Hacker":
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
					bool flag8 = false;
					bool flag9 = false;
					agent.bigQuestObjectCountTotalTemp = 0;
					if (this.gc.loadCompleteEarly && !this.CheckIfBigQuestCompleteFloor(agent))
					{
						for (int num22 = 0; num22 < this.gc.objectRealListWithDestroyed.Count; num22++)
						{
							if (this.gc.objectRealListWithDestroyed[num22].objectName == "Computer")
							{
								flag9 = true;
								Computer computer = (Computer)this.gc.objectRealListWithDestroyed[num22];
								if (computer.installedMalware && agent.oma.bigQuestObjectCount == 0)
								{
									agent.oma.NetworkbigQuestObjectCount = 1;
								}
								agent.bigQuestObjectCountTotalTemp = 100;
								if (!this.gc.objectRealListWithDestroyed[num22].destroyed && this.gc.objectRealListWithDestroyed[num22].functional)
								{
									flag8 = true;
								}
							}
						}
					}
					if (this.CheckIfBigQuestCompleteFloor(agent))
					{
						agent.bigQuestObjectCountTotalTemp = 1;
					}
					else if (!flag8 && flag9)
					{
						agent.bigQuestObjectCountTotalTemp = 255;
					}
				}
				break;
			case "Werewolf":
				agent.bigQuestObjectCountTotalTemp = 5;
				array[i] = true;
				break;
			case "Demolitionist":
				agent.bigQuestObjectCountTotalTemp = 75;
				array[i] = true;
				break;
			case "Bartender":
				agent.bigQuestObjectCountTotalTemp = 5;
				array[i] = true;
				break;
			case "Alien":
			{
				int num23 = 0;
				for (int num24 = 0; num24 < this.gc.objectRealListWithDestroyed.Count; num24++)
				{
					ObjectReal objectReal = this.gc.objectRealListWithDestroyed[num24];
					if (objectReal.vendingMachine && objectReal.CollectedPart())
					{
						num23++;
					}
				}
				agent.bigQuestObjectCountTemp = num23;
				agent.bigQuestObjectCountTotalTemp = 3;
				break;
			}
			case "Wrestler":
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
						int num25 = 0;
						for (int num26 = 0; num26 < this.gc.agentList.Count; num26++)
						{
							Agent agent8 = this.gc.agentList[num26];
							if (agent8.agentName == agent.oma.bigQuestTarget1 && agent8.isPlayer == 0 && (!agent8.dead || agent8.teleporting) && !agent8.objectAgent && !agent8.ghost && !agent8.inhuman && !agent8.oma.rioter && !agent8.QuestInvolvementFull())
							{
								num25++;
							}
						}
						for (int num27 = 0; num27 < this.gc.playerAgentList.Count; num27++)
						{
							Agent agent9 = this.gc.playerAgentList[num27];
							if (agent9.agentName == agent.oma.bigQuestTarget1 && agent9.possessing)
							{
								num25++;
							}
						}
						if (num25 == 0 && agent.oma.bigQuestObjectCountTotal != 0)
						{
							agent.setUpBigQuestDetails = false;
							agent.oma.NetworkbigQuestTarget1 = string.Empty;
							agent.oma.bigQuestObjectCountTotal = 255;
							flag5 = true;
						}
					}
				}
				if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
				{
					agent.setUpBigQuestDetails = true;
					List<string> list8 = new List<string>();
					List<int> list9 = new List<int>();
					List<bool> list10 = new List<bool>();
					for (int num28 = 0; num28 < this.gc.agentList.Count; num28++)
					{
						Agent agent10 = this.gc.agentList[num28];
						if (agent10.isPlayer == 0 && (!agent10.dead || agent10.teleporting) && !agent10.objectAgent && !agent10.ghost && !agent10.cantChallengeToFight && agent10.oma.modProtectsProperty == 0 && agent10.inventory.equippedWeapon.weaponCode == weaponType.WeaponMelee && agent10.prisoner == 0 && !agent10.oma.rioter && (!agent10.enforcer || !(this.gc.levelFeeling == "Lockdown")) && (agent10.startingChunk != 0 || !(this.gc.levelFeeling == "Zombies")) && agent10.slaveOwners.Count == 0 && !agent10.oma.hidden && agent10.agentName != "Assassin" && agent10.agentName != "Custom" && !agent10.QuestInvolvementFull())
						{
							if (!list8.Contains(agent10.agentName))
							{
								list8.Add(agent10.agentName);
								list9.Add(1);
								list10.Add(agent10.canChallengeToFight);
							}
							else
							{
								for (int num29 = 0; num29 < list8.Count; num29++)
								{
									if (list8[num29] == agent10.agentName)
									{
										List<int> list7;
										int num30;
										(list7 = list9)[num30 = num29] = list7[num30] + 1;
										break;
									}
								}
							}
						}
					}
					List<string> list11 = new List<string>();
					List<int> list12 = new List<int>();
					bool flag10 = false;
					for (int num31 = 0; num31 < list8.Count; num31++)
					{
						string text = list8[num31];
						if (list10[num31])
						{
							list11.Add(list8[num31]);
							list12.Add(list9[num31]);
							flag10 = true;
						}
					}
					bool flag11 = false;
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
					if (flag10)
					{
						if (list11.Count > 0)
						{
							int num32 = global::UnityEngine.Random.Range(0, list11.Count);
							agent.oma.NetworkbigQuestTarget1 = list11[num32];
							flag11 = true;
						}
					}
					else
					{
						int num33 = 0;
						do
						{
							if (list8.Count > 0)
							{
								int num34 = global::UnityEngine.Random.Range(0, list8.Count);
								agent.oma.NetworkbigQuestTarget1 = list8[num34];
								if (list9[num34] >= 3)
								{
									flag11 = true;
								}
							}
							num33++;
						}
						while (!flag11 && num33 < 100);
						if (!flag11)
						{
							num33 = 0;
							do
							{
								if (list8.Count > 0)
								{
									int num35 = global::UnityEngine.Random.Range(0, list8.Count);
									agent.oma.NetworkbigQuestTarget1 = list8[num35];
									if (list9[num35] >= 2)
									{
										flag11 = true;
									}
								}
								num33++;
							}
							while (!flag11 && num33 < 100);
							if (!flag11)
							{
								num33 = 0;
								do
								{
									if (list8.Count > 0)
									{
										int num36 = global::UnityEngine.Random.Range(0, list8.Count);
										agent.oma.NetworkbigQuestTarget1 = list8[num36];
										if (list9[num36] >= 1)
										{
											flag11 = true;
										}
									}
									num33++;
								}
								while (!flag11 && num33 < 100);
							}
						}
					}
					if (!flag11)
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
					if (flag5 && agent.oma.bigQuestTarget1 != string.Empty)
					{
						this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
					}
				}
				break;
			}
			case "Comedian":
			{
				float num37 = 0f;
				float num38 = 0f;
				for (int num39 = 0; num39 < this.gc.agentList.Count; num39++)
				{
					Agent agent11 = this.gc.agentList[num39];
					if (agent11.oma.bigQuestObjectCountTotal == 0 && this.gc.loadLevel.startedSetupMore && agent11.isPlayer == 0 && (!agent11.dead || agent11.teleporting) && !agent11.objectAgent && !agent11.ghost && !agent11.inhuman && !agent11.zombified && !agent11.warZoneAgent && !agent11.oma.rioter)
					{
						num38 += 1f;
					}
					try
					{
						if (agent11.relationships.GetRelationship(agent).toldJoke != 0)
						{
							num37 += 1f;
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
					agent.bigQuestObjectCountTemp = (int)num37;
					if (agent.oma.bigQuestObjectCountTotal == 0)
					{
						agent.bigQuestObjectCountTotalTemp = (int)(num38 * 0.3f);
					}
					else
					{
						agent.bigQuestObjectCountTotalTemp = agent.oma.bigQuestObjectCountTotal;
					}
				}
				break;
			}
			case "Slavemaster":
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
						int num40 = 0;
						for (int num41 = 0; num41 < this.gc.agentList.Count; num41++)
						{
							Agent agent12 = this.gc.agentList[num41];
							if (agent12.agentName == agent.oma.bigQuestTarget1 && agent12.isPlayer == 0 && (!agent12.dead || agent12.teleporting) && !agent12.objectAgent && !agent12.ghost && !agent12.inhuman && !agent12.oma.hidden && agent12.agentName != "Assassin" && agent12.agentName != "Custom" && !agent12.QuestInvolvementFull())
							{
								num40++;
							}
						}
						for (int num42 = 0; num42 < this.gc.playerAgentList.Count; num42++)
						{
							Agent agent13 = this.gc.playerAgentList[num42];
							if (agent13.agentName == agent.oma.bigQuestTarget1 && agent13.possessing)
							{
								num40++;
							}
						}
						if (num40 == 0 && agent.oma.bigQuestObjectCount == 0)
						{
							agent.setUpBigQuestDetails = false;
							agent.oma.NetworkbigQuestTarget1 = string.Empty;
							agent.oma.bigQuestObjectCountTotal = 255;
							flag5 = true;
						}
					}
					List<Agent> list13 = new List<Agent>();
					for (int num43 = 0; num43 < this.gc.agentList.Count; num43++)
					{
						Agent agent14 = this.gc.agentList[num43];
						if (agent14.slaveOwners.Count > 0 && agent14.slaveOwners.Contains(agent) && agent14.agentName == agent.oma.bigQuestTarget1)
						{
							list13.Add(agent14);
						}
					}
					if (list13.Count >= 1 && agent.oma.bigQuestObjectCount == 0)
					{
						int num44 = 0;
						for (int num45 = 0; num45 < list13.Count; num45++)
						{
							Agent agent15 = list13[num45];
							if (!agent15.wantsToExit && Vector2.Distance(agent15.transform.position, this.gc.startingPoint.tr.position) < this.loadLevel.halfChunkSize)
							{
								num44++;
							}
							else if (!agent15.wantsToExit && Vector2.Distance(agent15.transform.position, this.gc.exitPoint.tr.position) < this.loadLevel.halfChunkSize)
							{
								num44++;
							}
						}
						if (num44 >= 1)
						{
							int num46 = 0;
							if (num46 < list13.Count)
							{
								Agent agent16 = list13[num46];
								agent16.wantsToExit = true;
								agent16.slaveWantsToExit = true;
							}
						}
					}
				}
				if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
				{
					agent.setUpBigQuestDetails = true;
					List<string> list14 = new List<string>();
					List<int> list15 = new List<int>();
					for (int num47 = 0; num47 < this.gc.agentList.Count; num47++)
					{
						Agent agent17 = this.gc.agentList[num47];
						if (agent17.isPlayer == 0 && (!agent17.dead || agent17.teleporting) && !agent17.objectAgent && !agent17.ghost && !agent17.inhuman && !agent17.oma.hidden && !agent17.zombified && agent17.slaveOwners.Count == 0 && agent17.agentName != "Slave" && agent17.agentName != "Assassin" && agent17.agentName != "Custom" && !agent17.QuestInvolvementFull())
						{
							if (!list14.Contains(agent17.agentName))
							{
								list14.Add(agent17.agentName);
								list15.Add(1);
							}
							else
							{
								for (int num48 = 0; num48 < list14.Count; num48++)
								{
									if (list14[num48] == agent17.agentName)
									{
										List<int> list7;
										int num49;
										(list7 = list15)[num49 = num48] = list7[num49] + 1;
										break;
									}
								}
							}
						}
					}
					bool flag12 = false;
					int num50 = 0;
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
					do
					{
						if (list14.Count > 0)
						{
							int num51 = global::UnityEngine.Random.Range(0, list14.Count);
							agent.oma.NetworkbigQuestTarget1 = list14[num51];
							if (list15[num51] >= 3)
							{
								flag12 = true;
							}
						}
						num50++;
					}
					while (!flag12 && num50 < 100);
					if (!flag12)
					{
						num50 = 0;
						do
						{
							if (list14.Count > 0)
							{
								int num52 = global::UnityEngine.Random.Range(0, list14.Count);
								agent.oma.NetworkbigQuestTarget1 = list14[num52];
								if (list15[num52] >= 2)
								{
									flag12 = true;
								}
							}
							num50++;
						}
						while (!flag12 && num50 < 100);
						if (!flag12)
						{
							num50 = 0;
							do
							{
								if (list14.Count > 0)
								{
									int num53 = global::UnityEngine.Random.Range(0, list14.Count);
									agent.oma.NetworkbigQuestTarget1 = list14[num53];
									if (list15[num53] >= 1)
									{
										flag12 = true;
									}
								}
								num50++;
							}
							while (!flag12 && num50 < 100);
						}
					}
					if (!flag12)
					{
						agent.oma.bigQuestObjectCountTotal = 255;
					}
					else
					{
						agent.oma.bigQuestObjectCountTotal = 1;
					}
					if (flag5 && agent.oma.bigQuestTarget1 != string.Empty)
					{
						this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
					}
				}
				break;
			}
			case "Hobo":
				array[i] = true;
				break;
			case "Mafia":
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
				for (int num54 = 0; num54 < this.gc.agentList.Count; num54++)
				{
					if (this.gc.agentList[num54].oma.shookDown)
					{
						agent.bigQuestObjectCountTemp++;
					}
				}
				break;
			}
			case "Courier":
			{
				array[i] = true;
				for (int num55 = 0; num55 < this.gc.agentList.Count; num55++)
				{
					Agent agent18 = this.gc.agentList[num55];
					if (agent18.oma.hasCourierPackage)
					{
						relStatus relCode3 = agent18.relationships.GetRelCode(agent);
						if (relCode3 == relStatus.Hostile || relCode3 == relStatus.Annoyed)
						{
							agent18.oma.hasCourierPackage = false;
							agent18.oma.previouslyHadCourierPackage = true;
							this.gc.quests.bigQuestObjectList.Remove(agent18);
							agent18.isBigQuestObject = false;
							agent18.oma.NetworkbigQuestTarget1 = "x";
							if (agent18.nonQuestObjectMarker != null)
							{
								agent18.nonQuestObjectMarker.DestroyMe();
							}
							agent18.MinimapDisplay();
							if (this.gc.multiplayerMode)
							{
								this.gc.playerAgent.objectMult.CallRpcRecreateQuestMarker(agent18.objectNetID);
							}
						}
					}
				}
				break;
			}
			case "Cannibal":
				array[i] = true;
				array2[i] = true;
				if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
				{
					agent.setUpBigQuestDetails = true;
					List<string> list16 = new List<string>();
					List<int> list17 = new List<int>();
					for (int num56 = 0; num56 < this.gc.agentList.Count; num56++)
					{
						Agent agent19 = this.gc.agentList[num56];
						if (agent19.isPlayer == 0 && (!agent19.dead || agent19.teleporting) && !agent19.objectAgent && !agent19.ghost && !agent19.zombified && !agent19.originalWerewolf && !agent19.oma.secretWerewolf && !agent19.inhuman && agent19.agentName != "Slave" && !agent19.cantCannibalize && !agent19.oma.hidden && agent19.agentName != "Assassin" && agent19.agentName != "Custom" && !agent19.QuestInvolvementFull())
						{
							if (!list16.Contains(agent19.agentName))
							{
								list16.Add(agent19.agentName);
								list17.Add(1);
							}
							else
							{
								for (int num57 = 0; num57 < list16.Count; num57++)
								{
									if (list16[num57] == agent19.agentName)
									{
										List<int> list7;
										int num58;
										(list7 = list17)[num58 = num57] = list7[num58] + 1;
										break;
									}
								}
							}
						}
					}
					bool flag13 = false;
					int num59 = 0;
					do
					{
						if (list16.Count > 0)
						{
							int num60 = global::UnityEngine.Random.Range(0, list16.Count);
							agent.oma.NetworkbigQuestTarget1 = list16[num60];
							if (list17[num60] >= 3 && list17[num60] <= 12)
							{
								flag13 = true;
							}
						}
						num59++;
					}
					while (!flag13 && num59 < 100);
					if (!flag13)
					{
						num59 = 0;
						do
						{
							if (list16.Count > 0)
							{
								int num61 = global::UnityEngine.Random.Range(0, list16.Count);
								agent.oma.NetworkbigQuestTarget1 = list16[num61];
								if (list17[num61] >= 2 && list17[num61] <= 16)
								{
									flag13 = true;
								}
							}
							num59++;
						}
						while (!flag13 && num59 < 100);
						if (!flag13)
						{
							num59 = 0;
							do
							{
								if (list16.Count > 0)
								{
									int num62 = global::UnityEngine.Random.Range(0, list16.Count);
									agent.oma.NetworkbigQuestTarget1 = list16[num62];
									if (list17[num62] >= 1)
									{
										flag13 = true;
									}
								}
								num59++;
							}
							while (!flag13 && num59 < 100);
						}
					}
					if (!flag13)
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
					bool flag14 = false;
					for (int num63 = 0; num63 < this.gc.agentList.Count; num63++)
					{
						Agent agent20 = this.gc.agentList[num63];
						if (agent20.agentName == agent.oma.bigQuestTarget1 && agent20.isPlayer == 0 && !agent20.disappeared && !agent20.zombified && !agent20.objectAgent && !agent20.ghost)
						{
							flag14 = true;
							break;
						}
					}
					if (!flag14 && agent.oma.bigQuestObjectCountTotal != 0 && agent.oma.bigQuestObjectCount == 0)
					{
						agent.oma.bigQuestObjectCountTotal = 255;
					}
				}
				break;
			case "Shopkeeper":
				array[i] = true;
				array2[i] = true;
				if (!agent.setUpBigQuestDetails && this.gc.loadCompleteEarly)
				{
					agent.setUpBigQuestDetails = true;
					List<string> list18 = new List<string>();
					List<int> list19 = new List<int>();
					for (int num64 = 0; num64 < this.gc.agentList.Count; num64++)
					{
						Agent agent21 = this.gc.agentList[num64];
						if (agent21.isPlayer == 0 && (!agent21.dead || agent21.teleporting) && !agent21.objectAgent && !agent21.ghost && !agent21.QuestInvolvementFull())
						{
							for (int num65 = 0; num65 < agent21.inventory.InvItemList.Count; num65++)
							{
								InvItem invItem = agent21.inventory.InvItemList[num65];
								if ((invItem.itemType == "Food" || invItem.itemType == "Consumable" || invItem.itemType == "Wearable" || invItem.itemType == "Tool" || invItem.itemType == "Combine" || invItem.itemType == "WeaponMelee" || invItem.itemType == "WeaponProjectile" || invItem.itemType == "WeaponThrown") && invItem.invItemName != "Key" && invItem.invItemName != "KeyCard" && invItem.invItemName != "SafeCombination" && invItem.invItemName != "SlaveHelmet" && invItem.invItemName != "Syringe" && !invItem.questItem && invItem.doSpill && (!this.gc.challenges.Contains("RocketLaunchers") || !(invItem.invItemName == "RocketLauncher")))
								{
									if (!list18.Contains(invItem.invItemName))
									{
										list18.Add(invItem.invItemName);
										list19.Add(1);
									}
									else
									{
										for (int num66 = 0; num66 < list18.Count; num66++)
										{
											if (list18[num66] == invItem.invItemName)
											{
												List<int> list7;
												int num67;
												(list7 = list19)[num67 = num66] = list7[num67] + 1;
												break;
											}
										}
									}
								}
							}
						}
					}
					for (int num68 = 0; num68 < this.gc.objectRealList.Count; num68++)
					{
						ObjectReal objectReal2 = this.gc.objectRealList[num68];
						if (!objectReal2.destroyed && objectReal2.chestReal)
						{
							for (int num69 = 0; num69 < objectReal2.objectInvDatabase.InvItemList.Count; num69++)
							{
								InvItem invItem2 = objectReal2.objectInvDatabase.InvItemList[num69];
								if ((invItem2.itemType == "Food" || invItem2.itemType == "Consumable" || invItem2.itemType == "Wearable" || invItem2.itemType == "Tool" || invItem2.itemType == "Combine" || invItem2.itemType == "WeaponMelee" || invItem2.itemType == "WeaponProjectile" || invItem2.itemType == "WeaponThrown") && invItem2.invItemName != "Key" && invItem2.invItemName != "KeyCard" && invItem2.invItemName != "SafeCombination" && !invItem2.questItem && (!this.gc.challenges.Contains("RocketLaunchers") || !(invItem2.invItemName == "RocketLauncher")))
								{
									if (!list18.Contains(invItem2.invItemName))
									{
										list18.Add(invItem2.invItemName);
										list19.Add(1);
									}
									else
									{
										for (int num70 = 0; num70 < list18.Count; num70++)
										{
											if (list18[num70] == invItem2.invItemName)
											{
												List<int> list7;
												int num71;
												(list7 = list19)[num71 = num70] = list7[num71] + 1;
												break;
											}
										}
									}
								}
							}
						}
					}
					bool flag15 = false;
					int num72 = 0;
					do
					{
						if (list18.Count > 0)
						{
							int num73 = global::UnityEngine.Random.Range(0, list18.Count);
							agent.oma.NetworkbigQuestTarget1 = list18[num73];
							if (list19[num73] >= 4)
							{
								flag15 = true;
							}
						}
						num72++;
					}
					while (!flag15 && num72 < 100);
					if (!flag15)
					{
						num72 = 0;
						do
						{
							if (list18.Count > 0)
							{
								int num74 = global::UnityEngine.Random.Range(0, list18.Count);
								agent.oma.NetworkbigQuestTarget1 = list18[num74];
								if (list19[num74] >= 2)
								{
									flag15 = true;
								}
							}
							num72++;
						}
						while (!flag15 && num72 < 100);
						if (!flag15)
						{
							num72 = 0;
							do
							{
								if (list18.Count > 0)
								{
									int num75 = global::UnityEngine.Random.Range(0, list18.Count);
									agent.oma.NetworkbigQuestTarget1 = list18[num75];
									if (list19[num75] >= 1)
									{
										flag15 = true;
									}
								}
								num72++;
							}
							while (!flag15 && num72 < 100);
						}
					}
					if (!flag15)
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
					bool flag16 = false;
					for (int num76 = 0; num76 < this.gc.itemList.Count; num76++)
					{
						Item item = this.gc.itemList[num76];
						if (item.invItem.invItemName == agent.oma.bigQuestTarget1)
						{
							flag16 = true;
							break;
						}
					}
					if (!flag16)
					{
						for (int num77 = 0; num77 < this.gc.objectRealList.Count; num77++)
						{
							ObjectReal objectReal3 = this.gc.objectRealList[num77];
							if (!objectReal3.destroyed && objectReal3.chestReal)
							{
								for (int num78 = 0; num78 < objectReal3.objectInvDatabase.InvItemList.Count; num78++)
								{
									InvItem invItem3 = objectReal3.objectInvDatabase.InvItemList[num78];
									if (invItem3.invItemName == agent.oma.bigQuestTarget1)
									{
										flag16 = true;
										break;
									}
								}
							}
							if (flag16)
							{
								break;
							}
						}
					}
					if (!flag16)
					{
						for (int num79 = 0; num79 < this.gc.agentList.Count; num79++)
						{
							Agent agent22 = this.gc.agentList[num79];
							if ((!agent22.dead || agent22.teleporting) && !agent22.objectAgent && !agent22.ghost)
							{
								for (int num80 = 0; num80 < agent22.inventory.InvItemList.Count; num80++)
								{
									InvItem invItem4 = agent22.inventory.InvItemList[num80];
									if (invItem4.invItemName == agent.oma.bigQuestTarget1)
									{
										flag16 = true;
										break;
									}
								}
								if (agent22.specialInvDatabase != null)
								{
									for (int num81 = 0; num81 < agent22.specialInvDatabase.InvItemList.Count; num81++)
									{
										InvItem invItem5 = agent22.specialInvDatabase.InvItemList[num81];
										if (invItem5.invItemName == agent.oma.bigQuestTarget1)
										{
											flag16 = true;
											break;
										}
									}
								}
							}
							if (flag16)
							{
								break;
							}
						}
					}
					for (int num82 = 0; num82 < this.gc.agentList.Count; num82++)
					{
						Agent agent23 = this.gc.agentList[num82];
						if (agent23.agentName == agent.oma.bigQuestTarget1 && agent23.isPlayer == 0 && !agent23.disappeared && !agent23.objectAgent && !agent23.ghost)
						{
							flag16 = true;
							break;
						}
					}
					if (!flag16 && agent.oma.bigQuestObjectCountTotal != 0 && agent.oma.bigQuestObjectCount == 0)
					{
						agent.oma.bigQuestObjectCountTotal = 255;
					}
				}
				break;
			case "Assassin":
				if (this.gc.loadCompleteEarly && !this.gc.loadCompleteReally && !this.createdAssassinTargets)
				{
					this.createdAssassinTargets = true;
					if (this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.levelFeeling != "Lockdown" && this.gc.levelFeeling != "WarZone" && !this.gc.loadLevel.LevelContainsMayor())
					{
						Debug.Log("Loading Big Quest Assassin Gang");
						int num83 = 1;
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + agent.isPlayer);
						for (int num84 = 0; num84 < num83; num84++)
						{
							Vector2 vector = Vector2.zero;
							int num85 = 0;
							do
							{
								vector = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								num85++;
							}
							while ((vector == Vector2.zero || Vector2.Distance(vector, this.gc.playerAgent.tr.position) < 10f) && num85 < 300);
							string text2 = this.gc.Choose<string>("Musician", "DrugDealer", new string[] { "Athlete", "Businessman", "Comedian", "Mafia", "UpperCruster", "Wrestler" });
							if (vector != Vector2.zero)
							{
								Agent agent24 = this.gc.spawnerMain.SpawnAgent(vector, null, text2);
								agent24.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
								agent24.SetDefaultGoal("WanderFar");
								agent24.oma.assassinTarget = true;
								agent24.noRandomPeopleAligned = true;
								if (!this.bigQuestObjectList.Contains(agent24))
								{
									this.bigQuestObjectList.Add(agent24);
								}
								agent24.isBigQuestObject = true;
								agent24.bigQuestType = "Assassin";
								agent24.showBigQuestMarker = true;
								agent24.bigQuestMarkerAlwaysSeen = true;
								agent24.mustSpillMoney = true;
								agent24.SpawnNewMapMarker();
								agent.bigQuestObjectCountTotalTemp++;
								vector = Vector2.zero;
								num85 = 0;
								do
								{
									vector = this.gc.tileInfo.FindLocationNearLocation(agent24.tr.position, null, 0.32f, 1.28f, true, true);
									num85++;
								}
								while (vector == Vector2.zero && num85 < 300);
								if (vector != Vector2.zero)
								{
									Agent.gangCount++;
									agent24.gang = Agent.gangCount;
									agent24.modLeashes = 0;
									int num86 = global::UnityEngine.Random.Range(3, 5);
									if ((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 9) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 6))
									{
										text2 = this.gc.Choose<string>("Guard", "Guard2", new string[] { "Mafia", "Athlete", "Cop" });
									}
									else
									{
										text2 = this.gc.Choose<string>("Guard", "Mafia", new string[] { "Athlete", "Cop" });
									}
									for (int num87 = 0; num87 < num86; num87++)
									{
										Agent agent25 = this.gc.spawnerMain.SpawnAgent(vector, null, text2);
										agent25.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
										agent25.SetDefaultGoal("WanderFar");
										agent25.gang = Agent.gangCount;
										agent25.modLeashes = 0;
										agent25.modVigilant = 0;
										agent25.specialWalkSpeed = agent24.speedMax;
										agent25.noRandomPeopleAligned = true;
										agent25.oma.mustBeGuilty = true;
										for (int num88 = 0; num88 < this.gc.agentList.Count; num88++)
										{
											Agent agent26 = this.gc.agentList[num88];
											if (agent26.gang == agent24.gang)
											{
												agent25.relationships.SetRelInitial(agent26, "Aligned");
												agent26.relationships.SetRelInitial(agent25, "Aligned");
												if (!agent26.gangMembers.Contains(agent25))
												{
													agent26.gangMembers.Add(agent25);
												}
												if (!agent25.gangMembers.Contains(agent26))
												{
													agent25.gangMembers.Add(agent26);
												}
											}
										}
									}
								}
							}
						}
					}
				}
				break;
			case "Scientist":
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
						int num89 = 0;
						for (int num90 = 0; num90 < this.gc.agentList.Count; num90++)
						{
							Agent agent27 = this.gc.agentList[num90];
							if (agent27.agentName == agent.oma.bigQuestTarget1 && agent27.isPlayer == 0 && (!agent27.dead || agent27.teleporting) && !agent27.objectAgent && !agent27.ghost && !agent27.inhuman && !agent27.oma.hidden && agent27.agentName != "Assassin" && agent27.agentName != "Custom" && !agent27.QuestInvolvementFull())
							{
								num89++;
							}
						}
						for (int num91 = 0; num91 < this.gc.playerAgentList.Count; num91++)
						{
							Agent agent28 = this.gc.playerAgentList[num91];
							if (agent28.agentName == agent.oma.bigQuestTarget1 && agent28.possessing)
							{
								num89++;
							}
						}
						if (num89 == 0 && agent.oma.bigQuestObjectCountTotal != 0)
						{
							agent.setUpBigQuestDetails = false;
							agent.oma.NetworkbigQuestTarget1 = string.Empty;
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
						int num92 = 0;
						do
						{
							vector2 = this.gc.tileInfo.FindRandLocationGeneral(2f);
							if (vector2 != Vector2.zero)
							{
								TileData tileData = this.gc.tileInfo.GetTileData(vector2);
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
							num92++;
						}
						while ((vector2 == Vector2.zero || Vector2.Distance(vector2, this.gc.playerAgent.tr.position) < 5f) && num92 < 100);
						if (vector2 == Vector2.zero)
						{
							num92 = 0;
							do
							{
								vector2 = this.gc.tileInfo.FindRandLocationNearWall(0.64f);
								if (vector2 != Vector2.zero)
								{
									TileData tileData2 = this.gc.tileInfo.GetTileData(vector2);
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
								num92++;
							}
							while ((vector2 == Vector2.zero || Vector2.Distance(vector2, this.gc.playerAgent.tr.position) < 2f) && num92 < 100);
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
					List<string> list20 = new List<string>();
					List<int> list21 = new List<int>();
					List<bool> list22 = new List<bool>();
					for (int num93 = 0; num93 < this.gc.agentList.Count; num93++)
					{
						Agent agent29 = this.gc.agentList[num93];
						if (agent29.isPlayer == 0 && (!agent29.dead || agent29.teleporting) && !agent29.objectAgent && !agent29.ghost && !agent29.preventStatusEffects && !agent29.inhuman && !agent29.oma.hidden && agent29.agentName != "Assassin" && agent29.agentName != "Custom" && !agent29.QuestInvolvementFull())
						{
							if (!list20.Contains(agent29.agentName))
							{
								list20.Add(agent29.agentName);
								list21.Add(1);
								list22.Add(agent29.canChallengeToFight);
							}
							else
							{
								for (int num94 = 0; num94 < list20.Count; num94++)
								{
									if (list20[num94] == agent29.agentName)
									{
										List<int> list7;
										int num95;
										(list7 = list21)[num95 = num94] = list7[num95] + 1;
										break;
									}
								}
							}
						}
					}
					List<string> list23 = new List<string>();
					List<int> list24 = new List<int>();
					bool flag17 = false;
					for (int num96 = 0; num96 < list20.Count; num96++)
					{
						string text3 = list20[num96];
						if (list22[num96])
						{
							list23.Add(list20[num96]);
							list24.Add(list21[num96]);
							flag17 = true;
						}
					}
					bool flag18 = false;
					if (flag17)
					{
						if (list23.Count > 0)
						{
							int num97 = global::UnityEngine.Random.Range(0, list23.Count);
							agent.oma.NetworkbigQuestTarget1 = list23[num97];
							flag18 = true;
						}
					}
					else
					{
						int num98 = 0;
						do
						{
							if (list20.Count > 0)
							{
								int num99 = global::UnityEngine.Random.Range(0, list20.Count);
								agent.oma.NetworkbigQuestTarget1 = list20[num99];
								if (list21[num99] >= 3)
								{
									flag18 = true;
								}
							}
							num98++;
						}
						while (!flag18 && num98 < 100);
						if (!flag18)
						{
							num98 = 0;
							do
							{
								if (list20.Count > 0)
								{
									int num100 = global::UnityEngine.Random.Range(0, list20.Count);
									agent.oma.NetworkbigQuestTarget1 = list20[num100];
									if (list21[num100] >= 2)
									{
										flag18 = true;
									}
								}
								num98++;
							}
							while (!flag18 && num98 < 100);
							if (!flag18)
							{
								num98 = 0;
								do
								{
									if (list20.Count > 0)
									{
										int num101 = global::UnityEngine.Random.Range(0, list20.Count);
										agent.oma.NetworkbigQuestTarget1 = list20[num101];
										if (list21[num101] >= 1)
										{
											flag18 = true;
										}
									}
									num98++;
								}
								while (!flag18 && num98 < 100);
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
					if (flag5 && agent.oma.bigQuestTarget1 != string.Empty)
					{
						this.gc.spawnerMain.SpawnStatusText(agent, "ItemPickupSlow", "BigQuestRequirementsChanged", "Interface");
					}
				}
				break;
			}
			}
		}
		for (int num102 = 0; num102 < this.bigQuestObjectList.Count; num102++)
		{
			PlayfieldObject playfieldObject = this.bigQuestObjectList[num102];
			string bigQuestType = playfieldObject.bigQuestType;
			switch (bigQuestType)
			{
			case "Gangbanger":
			{
				Agent agent30 = (Agent)playfieldObject;
				bool flag19 = false;
				if ((agent30.dead && (!agent30.resurrect || agent30.zombified) && !agent30.teleporting) || agent30.zombified)
				{
					flag19 = true;
				}
				for (int num104 = 0; num104 < this.gc.playerAgentList.Count; num104++)
				{
					Agent agent31 = this.gc.playerAgentList[num104];
					if (agent31.bigQuest == playfieldObject.bigQuestType)
					{
						agent31.bigQuestObjectCountTotalTemp++;
						if (flag19)
						{
							agent31.bigQuestObjectCountTemp++;
						}
					}
				}
				break;
			}
			case "GangbangerB":
			{
				Agent agent30 = (Agent)playfieldObject;
				bool flag19 = false;
				if ((agent30.dead && (!agent30.resurrect || agent30.zombified) && !agent30.teleporting) || agent30.zombified)
				{
					flag19 = true;
				}
				for (int num105 = 0; num105 < this.gc.playerAgentList.Count; num105++)
				{
					Agent agent32 = this.gc.playerAgentList[num105];
					if (agent32.bigQuest == playfieldObject.bigQuestType)
					{
						agent32.bigQuestObjectCountTotalTemp++;
						if (flag19)
						{
							agent32.bigQuestObjectCountTemp++;
						}
					}
				}
				break;
			}
			case "MechPilot":
			{
				Agent agent30 = (Agent)playfieldObject;
				bool flag19 = false;
				if ((agent30.dead && (!agent30.resurrect || agent30.zombified) && !agent30.teleporting) || agent30.zombified)
				{
					flag19 = true;
				}
				for (int num106 = 0; num106 < this.gc.playerAgentList.Count; num106++)
				{
					Agent agent33 = this.gc.playerAgentList[num106];
					if (agent33.bigQuest == playfieldObject.bigQuestType)
					{
						agent33.bigQuestObjectCountTotalTemp++;
						if (agent33.bigQuestObjectCountTotalTemp > 25)
						{
							agent33.bigQuestObjectCountTotalTemp = 25;
						}
						if (flag19)
						{
							agent33.bigQuestObjectCountTemp++;
						}
					}
				}
				break;
			}
			case "Guard":
			{
				Agent agent30 = (Agent)playfieldObject;
				bool flag19 = false;
				if ((agent30.dead && (!agent30.resurrect || agent30.zombified) && !agent30.teleporting) || agent30.zombified)
				{
					flag19 = true;
				}
				for (int num107 = 0; num107 < this.gc.playerAgentList.Count; num107++)
				{
					Agent agent34 = this.gc.playerAgentList[num107];
					if (agent34.bigQuest == playfieldObject.bigQuestType && flag19)
					{
						agent34.bigQuestObjectCountTemp++;
					}
				}
				break;
			}
			case "Gorilla":
			{
				Agent agent30 = (Agent)playfieldObject;
				bool flag19 = false;
				if ((agent30.prisoner == 0 || agent30.prisonEscape != 0 || agent30.dead || agent30.zombified) && agent30.ownerID == 0)
				{
					flag19 = true;
				}
				for (int num108 = 0; num108 < this.gc.playerAgentList.Count; num108++)
				{
					Agent agent35 = this.gc.playerAgentList[num108];
					if (agent35.bigQuest == playfieldObject.bigQuestType)
					{
						agent35.bigQuestObjectCountTotalTemp++;
						if (flag19)
						{
							agent35.bigQuestObjectCountTemp++;
							if (agent30.nonQuestObjectMarker != null)
							{
								Debug.Log(string.Concat(new object[] { "Destroy QuestMarker for: ", agent30, " - ", playfieldObject.bigQuestType }));
								global::UnityEngine.Object.Destroy(agent30.nonQuestObjectMarker.gameObject);
							}
							if (!agent30.removedBigQuestMarkerSpecial && this.gc.multiplayerMode)
							{
								agent30.removedBigQuestMarkerSpecial = true;
								this.gc.playerAgent.objectMult.CallRpcDestroyQuestMarker(agent30.objectNetID);
							}
						}
					}
				}
				break;
			}
			case "Thief":
			{
				ObjectReal objectReal4 = (ObjectReal)playfieldObject;
				bool flag19 = false;
				if (objectReal4.objectInvDatabase.isEmpty() || objectReal4.destroyed)
				{
					flag19 = true;
				}
				for (int num109 = 0; num109 < this.gc.playerAgentList.Count; num109++)
				{
					Agent agent36 = this.gc.playerAgentList[num109];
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
				break;
			}
			case "Athlete":
			{
				ObjectReal objectReal4 = (ObjectReal)playfieldObject;
				bool flag19 = false;
				if (objectReal4.destroyed)
				{
					flag19 = true;
				}
				for (int num110 = 0; num110 < this.gc.playerAgentList.Count; num110++)
				{
					Agent agent37 = this.gc.playerAgentList[num110];
					if (agent37.bigQuest == playfieldObject.bigQuestType && agent37.oma.bigQuestTarget1 == playfieldObject.objectName)
					{
						agent37.bigQuestObjectCountTotalTemp++;
						if (flag19)
						{
							agent37.bigQuestObjectCountTemp++;
						}
					}
				}
				break;
			}
			case "Soldier":
			{
				ObjectReal objectReal4 = (ObjectReal)playfieldObject;
				bool flag19 = false;
				if (objectReal4.destroyed)
				{
					flag19 = true;
				}
				for (int num111 = 0; num111 < this.gc.playerAgentList.Count; num111++)
				{
					Agent agent38 = this.gc.playerAgentList[num111];
					if (agent38.bigQuest == playfieldObject.bigQuestType)
					{
						agent38.bigQuestObjectCountTotalTemp++;
						if (flag19)
						{
							agent38.bigQuestObjectCountTemp++;
						}
					}
				}
				break;
			}
			case "RobotPlayer":
			{
				ObjectReal objectReal4 = (ObjectReal)playfieldObject;
				bool flag19 = false;
				if (!objectReal4.functional)
				{
					flag19 = true;
				}
				for (int num112 = 0; num112 < this.gc.playerAgentList.Count; num112++)
				{
					Agent agent39 = this.gc.playerAgentList[num112];
					if (agent39.bigQuest == playfieldObject.bigQuestType)
					{
						agent39.bigQuestObjectCountTotalTemp++;
						if (flag19)
						{
							agent39.bigQuestObjectCountTemp++;
						}
					}
				}
				break;
			}
			case "Vampire":
			{
				Agent agent30 = (Agent)playfieldObject;
				bool flag19 = false;
				if ((agent30.dead && (!agent30.resurrect || agent30.zombified) && !agent30.teleporting) || agent30.zombified)
				{
					flag19 = true;
				}
				for (int num113 = 0; num113 < this.gc.playerAgentList.Count; num113++)
				{
					Agent agent40 = this.gc.playerAgentList[num113];
					if (agent40.bigQuest == playfieldObject.bigQuestType)
					{
						agent40.bigQuestObjectCountTotalTemp++;
						if (flag19)
						{
							agent40.bigQuestObjectCountTemp++;
						}
					}
				}
				break;
			}
			case "Assassin":
			{
				Agent agent30 = (Agent)playfieldObject;
				bool flag19 = false;
				if ((agent30.dead && (!agent30.resurrect || agent30.zombified) && !agent30.teleporting) || agent30.zombified)
				{
					flag19 = true;
				}
				for (int num114 = 0; num114 < this.gc.playerAgentList.Count; num114++)
				{
					Agent agent41 = this.gc.playerAgentList[num114];
					if (agent41.bigQuest == playfieldObject.bigQuestType)
					{
						agent41.bigQuestObjectCountTotalTemp++;
						if (flag19)
						{
							agent41.bigQuestObjectCountTemp++;
						}
					}
				}
				break;
			}
			}
		}
		for (int num115 = 0; num115 < this.gc.playerAgentList.Count; num115++)
		{
			Agent agent42 = this.gc.playerAgentList[num115];
			if (!array[num115])
			{
				if (agent42.bigQuestObjectCountTemp != agent42.oma.bigQuestObjectCount)
				{
					agent42.oma.NetworkbigQuestObjectCount = agent42.bigQuestObjectCountTemp;
				}
			}
			if (!array2[num115])
			{
				if (agent42.bigQuestObjectCountTotalTemp != agent42.oma.bigQuestObjectCountTotal)
				{
					agent42.oma.bigQuestObjectCountTotal = agent42.bigQuestObjectCountTotalTemp;
				}
			}
			if (!agent42.completingBigQuestLevel && !agent42.failingBigQuestLevel)
			{
				if (!agent42.completedBigQuestLevel)
				{
					if (agent42.oma.bigQuestObjectCountTotal != 0)
					{
						if (this.CheckIfBigQuestCompleteFloor(agent42))
						{
							base.StartCoroutine(this.SpawnBigQuestCompletedText(agent42));
						}
					}
					else if (this.BigQuestBasedOnTotal(agent42) && this.CheckIfBigQuestCompleteFloor(agent42))
					{
						base.StartCoroutine(this.SpawnBigQuestCompletedText(agent42));
					}
				}
				else if (!this.CheckIfBigQuestCompleteFloor(agent42))
				{
					base.StartCoroutine(this.SpawnBigQuestFailedText(agent42));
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
				myPlayer.objectMult.SendChatAnnouncement("CompletedBigQuest", string.Empty, string.Empty);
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
			myPlayer.objectMult.SendChatAnnouncement("FailedBigQuest", string.Empty, string.Empty);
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
			switch (bigQuest)
			{
			case "Cop":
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
				break;
			case "Doctor":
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
				break;
			case "Bouncer":
				if (pointsType != null)
				{
					if (pointsType == "BodyguardKill")
					{
						num = 1;
					}
				}
				break;
			case "Businessman":
				if (pointsType != null)
				{
					if (pointsType == "Withdrawal")
					{
						num = 1;
					}
				}
				break;
			case "Firefighter":
				if (pointsType != null)
				{
					if (pointsType == "FireDestroy")
					{
						num = 1;
					}
				}
				break;
			case "ShapeShifter":
				if (pointsType != null)
				{
					if (pointsType == "Neutralize")
					{
						if (myAgent.agentName == myAgent.oma.bigQuestTarget1 && otherAgent.agentName == myAgent.oma.bigQuestTarget2)
						{
							num = 1;
						}
					}
				}
				break;
			case "Hacker":
				if (pointsType != null)
				{
					if (pointsType == "InstallMalware")
					{
						num = 1;
					}
				}
				break;
			case "Werewolf":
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
				break;
			case "Demolitionist":
				if (pointsType != null)
				{
					if (pointsType == "Destruction")
					{
						num = 1;
					}
				}
				break;
			case "Bartender":
				if (pointsType != null)
				{
					if (pointsType == "ServeDrink")
					{
						num = 1;
					}
				}
				break;
			case "Wrestler":
				if (pointsType != null)
				{
					if (pointsType == "Neutralize")
					{
						if (otherAgent.agentName == myAgent.oma.bigQuestTarget1 && otherAgent.challengedToFight == 2 && otherAgent.challengedToFightAgent == myAgent)
						{
							num = 1;
						}
					}
				}
				break;
			case "Slavemaster":
				if (pointsType != null)
				{
					if (pointsType == "DeliverSlave")
					{
						num = 1;
					}
				}
				break;
			case "Hobo":
				if (pointsType != null)
				{
					if (pointsType == "PutMoneyTowardHome")
					{
						num = 50;
					}
				}
				break;
			case "Courier":
				if (pointsType != null)
				{
					if (pointsType == "DeliverPackage")
					{
						num = 1;
					}
				}
				break;
			case "Cannibal":
				if (pointsType != null)
				{
					if (pointsType == "Cannibalize")
					{
						if (otherAgent.agentName == myAgent.oma.bigQuestTarget1)
						{
							num = 1;
						}
					}
				}
				break;
			case "Shopkeeper":
				if (pointsType != null)
				{
					if (pointsType == "SellItem")
					{
						num = 1;
					}
				}
				break;
			case "Scientist":
				if (pointsType != null)
				{
					if (pointsType == "Research")
					{
						num = 1;
					}
				}
				break;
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
