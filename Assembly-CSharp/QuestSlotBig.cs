using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Vectrosity;

public class QuestSlotBig : MonoBehaviour
{
	private GameController gc;

	public GameObject go;

	public Agent agent;

	public QuestSheet questSheet;

	public Image questBackground;

	public Text questTitle;

	public Text questDescription;

	public List<VectorLine> questLines = new List<VectorLine>();

	public Material lineMaterial;

	public Texture lineTexture;

	public CanvasGroup canvasGroup;

	public Text optionalText;

	public Image questColorIndicator;

	public Transform questColorIndicatorTr;

	public bool endlessMode;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.questSheet = base.transform.parent.GetComponent<QuestSheet>();
		this.questBackground = base.transform.Find("QuestBackground").GetComponent<Image>();
		this.questTitle = base.transform.Find("QuestTitle").GetComponent<Text>();
		this.questDescription = base.transform.Find("QuestDescription").GetComponent<Text>();
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.optionalText = base.transform.Find("OptionalText").GetComponent<Text>();
		this.questColorIndicator = base.transform.Find("QuestColorIndicator").GetComponent<Image>();
		this.questColorIndicatorTr = this.questColorIndicator.transform;
		if (!(this.gc.sessionDataBig.gameLanguage == "schinese"))
		{
			bool specialCharacterSizeFitting = this.gc.sessionDataBig.specialCharacterSizeFitting;
		}
	}

	public string GetLevelName()
	{
		switch (this.gc.levelTheme)
		{
		case 0:
			return this.gc.nameDB.GetName("Floor1Name", "Interface");
		case 1:
			return this.gc.nameDB.GetName("Floor2Name", "Interface");
		case 2:
			return this.gc.nameDB.GetName("Floor3Name", "Interface");
		case 3:
			return this.gc.nameDB.GetName("Floor4Name", "Interface");
		case 4:
			return this.gc.nameDB.GetName("Floor5Name", "Interface");
		default:
			return "";
		}
	}

	public void GetQuestInfo()
	{
		this.agent = this.questSheet.openedByPlayer;
		if (!this.gc.quests.CanHaveBigQuest(this.agent) || this.agent.bigQuest == "" || this.agent.bigQuest == null)
		{
			this.canvasGroup.alpha = 0f;
			return;
		}
		this.canvasGroup.alpha = 1f;
		if (this.questSheet.otherAgent != null)
		{
			this.canvasGroup.alpha = 0.25f;
		}
		if (this.gc.challenges.Contains("Endless"))
		{
			this.endlessMode = true;
		}
		else
		{
			this.endlessMode = false;
		}
		this.optionalText.text = this.gc.nameDB.GetName("BigQuest", "Interface") + " (" + this.gc.nameDB.GetName("Optional", "Interface") + ")";
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			switch (this.agent.isPlayer)
			{
			case 1:
			{
				Text text = this.optionalText;
				text.text = text.text + " <color=cyan>(" + this.gc.nameDB.GetName("P1", "Interface");
				break;
			}
			case 2:
			{
				Text text2 = this.optionalText;
				text2.text = text2.text + " <color=lime>(" + this.gc.nameDB.GetName("P2", "Interface");
				break;
			}
			case 3:
			{
				Text text3 = this.optionalText;
				text3.text = text3.text + " <color=magenta>(" + this.gc.nameDB.GetName("P3", "Interface");
				break;
			}
			case 4:
			{
				Text text4 = this.optionalText;
				text4.text = text4.text + " <color=yellow>(" + this.gc.nameDB.GetName("P4", "Interface");
				break;
			}
			}
			Text text5 = this.optionalText;
			text5.text += ")</color>";
		}
		this.questTitle.gameObject.SetActive(false);
		this.questTitle.text = this.gc.nameDB.GetName(this.agent.bigQuest + "_BQ", "Unlock");
		if (!this.gc.loadLevel.LevelContainsMayor())
		{
			this.questDescription.text = this.gc.nameDB.GetName("D2_" + this.agent.bigQuest + "_BQ", "Unlock") + "\n";
			Text text6 = this.questDescription;
			text6.text += "\n";
			bool flag = this.gc.challenges.Contains("QuickGame");
			int bigQuestObjectCount = this.agent.oma.bigQuestObjectCount;
			int bigQuestObjectCountTotal = this.agent.oma.bigQuestObjectCountTotal;
			try
			{
				string bigQuest = this.agent.bigQuest;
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
												this.DisplayBasicRunMessage();
												this.DisplayBasicThemeMessage();
												if (bigQuestObjectCountTotal == 0)
												{
													Text text7 = this.questDescription;
													text7.text = text7.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
													goto IL_4581;
												}
												Text text8;
												if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
												{
													text8 = this.questDescription;
													text8.text = string.Concat(new string[]
													{
														text8.text,
														"<color=lime>",
														this.gc.nameDB.GetName("Floor", "Interface"),
														": ",
														bigQuestObjectCount.ToString(),
														"/",
														bigQuestObjectCountTotal.ToString(),
														" ",
														this.gc.nameDB.GetName("PartsCollected", "Interface"),
														"</color>"
													});
													goto IL_4581;
												}
												text8 = this.questDescription;
												text8.text = string.Concat(new string[]
												{
													text8.text,
													this.gc.nameDB.GetName("Floor", "Interface"),
													": ",
													bigQuestObjectCount.ToString(),
													"/",
													bigQuestObjectCountTotal.ToString(),
													" ",
													this.gc.nameDB.GetName("PartsCollected", "Interface")
												});
												goto IL_4581;
											}
										}
									}
									else if (bigQuest == "Gangbanger")
									{
										this.DisplayBasicRunMessage();
										this.DisplayBasicThemeMessage();
										if (bigQuestObjectCountTotal == 0)
										{
											Text text9 = this.questDescription;
											text9.text = text9.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
											goto IL_4581;
										}
										Text text8;
										if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
										{
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												"<color=lime>",
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												"/",
												bigQuestObjectCountTotal.ToString(),
												" ",
												this.gc.nameDB.GetName("Neutralized", "Interface"),
												"</color>"
											});
											goto IL_4581;
										}
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Neutralized", "Interface")
										});
										goto IL_4581;
									}
								}
								else if (num != 106374267U)
								{
									if (num == 151230708U)
									{
										if (bigQuest == "Courier")
										{
											int num2;
											int num3;
											if (flag)
											{
												num2 = 40;
												num3 = 8;
											}
											else
											{
												num2 = 60;
												num3 = 12;
											}
											this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "Delivered", false, false);
											this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "Delivered", false, false);
											Text text8;
											if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
											{
												text8 = this.questDescription;
												text8.text = string.Concat(new string[]
												{
													text8.text,
													"<color=lime>",
													this.gc.nameDB.GetName("Floor", "Interface"),
													": ",
													bigQuestObjectCount.ToString(),
													"/4 ",
													this.gc.nameDB.GetName("Delivered", "Interface"),
													"</color>"
												});
												goto IL_4581;
											}
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												"/4 ",
												this.gc.nameDB.GetName("Delivered", "Interface")
											});
											goto IL_4581;
										}
									}
								}
								else if (bigQuest == "Shopkeeper")
								{
									Text text8;
									if (bigQuestObjectCountTotal == 255)
									{
										this.DisplayRunFail();
										this.DisplayThemeFail();
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=red>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("OutOfOptions", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									this.DisplayBasicRunMessage();
									this.DisplayBasicThemeMessage();
									if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("Sell", "Interface"),
											" ",
											this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Item"),
											"</color>"
										});
										goto IL_4581;
									}
									if (this.agent.oma.bigQuestTarget1 == "")
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=red>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("OutOfOptions", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("Sell", "Interface"),
										" <color=yellow>",
										this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Item"),
										"</color> "
									});
									goto IL_4581;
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
											this.DisplayBasicRunMessage();
											this.DisplayBasicThemeMessage();
											if (this.gc.challenges.Contains("ManyWerewolf"))
											{
												if (bigQuestObjectCountTotal == 0)
												{
													Text text10 = this.questDescription;
													text10.text = text10.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
													goto IL_4581;
												}
												Text text8;
												if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
												{
													text8 = this.questDescription;
													text8.text = string.Concat(new string[]
													{
														text8.text,
														"<color=lime>",
														this.gc.nameDB.GetName("Floor", "Interface"),
														": ",
														bigQuestObjectCount.ToString(),
														"/",
														bigQuestObjectCountTotal.ToString(),
														" ",
														this.gc.nameDB.GetName("StatsKilled", "Interface"),
														"</color>"
													});
													goto IL_4581;
												}
												text8 = this.questDescription;
												text8.text = string.Concat(new string[]
												{
													text8.text,
													this.gc.nameDB.GetName("Floor", "Interface"),
													": ",
													bigQuestObjectCount.ToString(),
													"/",
													bigQuestObjectCountTotal.ToString(),
													" ",
													this.gc.nameDB.GetName("StatsKilled", "Interface")
												});
												goto IL_4581;
											}
											else
											{
												if (bigQuestObjectCountTotal == 0)
												{
													Text text11 = this.questDescription;
													text11.text = text11.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
													goto IL_4581;
												}
												if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
												{
													Text text8 = this.questDescription;
													text8.text = string.Concat(new string[]
													{
														text8.text,
														"<color=lime>",
														this.gc.nameDB.GetName("Floor", "Interface"),
														": ",
														this.gc.nameDB.GetName("KilledWerewolf", "Interface"),
														"</color>"
													});
													goto IL_4581;
												}
												Text text12 = this.questDescription;
												text12.text = text12.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("KillWerewolf", "Interface");
												goto IL_4581;
											}
										}
									}
								}
								else if (bigQuest == "Gorilla")
								{
									this.DisplayBasicRunMessage();
									this.DisplayBasicThemeMessage();
									if (bigQuestObjectCountTotal == 0)
									{
										Text text13 = this.questDescription;
										text13.text = text13.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
										goto IL_4581;
									}
									Text text8;
									if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Freed", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										bigQuestObjectCount.ToString(),
										"/",
										bigQuestObjectCountTotal.ToString(),
										" ",
										this.gc.nameDB.GetName("Freed", "Interface")
									});
									goto IL_4581;
								}
							}
							else if (num != 523596165U)
							{
								if (num == 571505763U)
								{
									if (bigQuest == "Thief")
									{
										this.DisplayBasicRunMessage();
										this.DisplayBasicThemeMessage();
										if (bigQuestObjectCountTotal == 0)
										{
											Text text14 = this.questDescription;
											text14.text = text14.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
											goto IL_4581;
										}
										Text text8;
										if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
										{
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												"<color=lime>",
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												"/",
												bigQuestObjectCountTotal.ToString(),
												" ",
												this.gc.nameDB.GetName("Robbed", "Interface"),
												"</color>"
											});
											goto IL_4581;
										}
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Robbed", "Interface")
										});
										goto IL_4581;
									}
								}
							}
							else if (bigQuest == "Businessman")
							{
								Text text8;
								if (this.agent.agentName == "Custom" && !this.agent.statusEffects.hasTrait("Addict"))
								{
									this.DisplayBasicRunMessageIgnoreFloor();
									this.DisplayBasicThemeMessageIgnoreFloor();
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=red>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("QuestFailed", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								int num2;
								int num3;
								if (flag)
								{
									num2 = 15;
									num3 = 3;
								}
								else
								{
									num2 = 20;
									num3 = 4;
								}
								this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "Withdrawals", true, true);
								this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "Withdrawals", true, true);
								if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=lime>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										bigQuestObjectCount.ToString(),
										"/2 ",
										this.gc.nameDB.GetName("Withdrawals", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									"<color=red>",
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									bigQuestObjectCount.ToString(),
									"/2 ",
									this.gc.nameDB.GetName("Withdrawals", "Interface"),
									"</color>"
								});
								goto IL_4581;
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
											int num2;
											int num3;
											if (flag)
											{
												num2 = 28;
												if (this.gc.levelTheme == 2)
												{
													num3 = 4;
												}
												else
												{
													num3 = 6;
												}
											}
											else
											{
												num2 = 42;
												if (this.gc.levelTheme == 2)
												{
													num3 = 6;
												}
												else
												{
													num3 = 9;
												}
											}
											this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "ShakenDown", false, false);
											this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "ShakenDown", false, false);
											Text text8;
											if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
											{
												text8 = this.questDescription;
												text8.text = string.Concat(new string[]
												{
													text8.text,
													"<color=lime>",
													this.gc.nameDB.GetName("Floor", "Interface"),
													": ",
													bigQuestObjectCount.ToString(),
													"/",
													bigQuestObjectCountTotal.ToString(),
													" ",
													this.gc.nameDB.GetName("ShakenDown", "Interface"),
													"</color>"
												});
												goto IL_4581;
											}
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												"/",
												bigQuestObjectCountTotal.ToString(),
												" ",
												this.gc.nameDB.GetName("ShakenDown", "Interface")
											});
											goto IL_4581;
										}
									}
								}
								else if (bigQuest == "Hacker")
								{
									this.DisplayBasicRunMessage();
									this.DisplayBasicThemeMessage();
									if (bigQuestObjectCountTotal == 0)
									{
										Text text15 = this.questDescription;
										text15.text = text15.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
										goto IL_4581;
									}
									if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
									{
										Text text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("InstalledMalware", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									if (bigQuestObjectCountTotal == 255)
									{
										Text text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=red>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("NoComputersLeft", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									Text text16 = this.questDescription;
									text16.text = text16.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("InstallMalware", "Interface");
									goto IL_4581;
								}
							}
							else if (num != 1126405965U)
							{
								if (num == 1166091524U)
								{
									if (bigQuest == "Assassin")
									{
										this.DisplayBasicRunMessage();
										this.DisplayBasicThemeMessage();
										if (bigQuestObjectCountTotal == 0)
										{
											Text text17 = this.questDescription;
											text17.text = text17.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
											goto IL_4581;
										}
										Text text8;
										if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
										{
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												"<color=lime>",
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												"/",
												bigQuestObjectCountTotal.ToString(),
												" ",
												this.gc.nameDB.GetName("Neutralized", "Interface"),
												"</color>"
											});
											goto IL_4581;
										}
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Neutralized", "Interface")
										});
										goto IL_4581;
									}
								}
							}
							else if (bigQuest == "Demolitionist")
							{
								this.DisplayBasicRunMessage();
								this.DisplayBasicThemeMessage();
								Text text8;
								if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=lime>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										bigQuestObjectCount.ToString(),
										"/",
										bigQuestObjectCountTotal.ToString(),
										" ",
										this.gc.nameDB.GetName("Destroyed", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									bigQuestObjectCount.ToString(),
									"/",
									bigQuestObjectCountTotal.ToString(),
									" ",
									this.gc.nameDB.GetName("Destroyed", "Interface")
								});
								goto IL_4581;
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
										this.DisplayBasicRunMessage();
										this.DisplayBasicThemeMessage();
										if (bigQuestObjectCountTotal == 0)
										{
											Text text18 = this.questDescription;
											text18.text = text18.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
											goto IL_4581;
										}
										Text text8;
										if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
										{
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												"<color=lime>",
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												"/",
												bigQuestObjectCountTotal.ToString(),
												" ",
												this.gc.nameDB.GetName("Neutralized", "Interface"),
												"</color>"
											});
											goto IL_4581;
										}
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Neutralized", "Interface")
										});
										goto IL_4581;
									}
								}
							}
							else if (bigQuest == "Hobo")
							{
								int num2;
								int num3;
								if (flag)
								{
									num2 = 500;
									num3 = 100;
								}
								else
								{
									num2 = 750;
									num3 = 150;
								}
								this.DisplayDollarRunMessage(bigQuestObjectCount, num2, false, false);
								this.DisplayDollarThemeMessage(bigQuestObjectCount, num3, false, false);
								Text text8;
								if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=lime>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": $",
										bigQuestObjectCount.ToString(),
										"/$50</color>"
									});
									goto IL_4581;
								}
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									this.gc.nameDB.GetName("Floor", "Interface"),
									": $",
									bigQuestObjectCount.ToString(),
									"/$50"
								});
								goto IL_4581;
							}
						}
						else if (num != 1462935646U)
						{
							if (num == 1470281313U)
							{
								if (bigQuest == "ShapeShifter")
								{
									Text text8;
									if (bigQuestObjectCountTotal == 255)
									{
										this.DisplayRunFail();
										this.DisplayThemeFail();
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=red>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("OutOfOptions", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									this.DisplayBasicRunMessage();
									this.DisplayBasicThemeMessage();
									if (bigQuestObjectCountTotal == 0)
									{
										Text text19 = this.questDescription;
										text19.text = text19.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
										goto IL_4581;
									}
									if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("Kill", "Interface"),
											" ",
											this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget2, "Agent"),
											" ",
											this.gc.nameDB.GetName("With", "Interface"),
											" ",
											this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
											"</color>"
										});
										goto IL_4581;
									}
									if (this.agent.oma.bigQuestTarget1 == "")
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=red>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("OutOfOptions", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("Kill", "Interface"),
										" <color=yellow>",
										this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget2, "Agent"),
										"</color> ",
										this.gc.nameDB.GetName("With", "Interface"),
										" <color=yellow>",
										this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
										"</color>"
									});
									goto IL_4581;
								}
							}
						}
						else if (bigQuest == "RobotPlayer")
						{
							this.DisplayBasicRunMessage();
							this.DisplayBasicThemeMessage();
							if (bigQuestObjectCountTotal == 0)
							{
								Text text20 = this.questDescription;
								text20.text = text20.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
								goto IL_4581;
							}
							Text text8;
							if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
							{
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									"<color=lime>",
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									bigQuestObjectCount.ToString(),
									"/",
									bigQuestObjectCountTotal.ToString(),
									" ",
									this.gc.nameDB.GetName("Deactivated", "Interface"),
									"</color>"
								});
								goto IL_4581;
							}
							text8 = this.questDescription;
							text8.text = string.Concat(new string[]
							{
								text8.text,
								this.gc.nameDB.GetName("Floor", "Interface"),
								": ",
								bigQuestObjectCount.ToString(),
								"/",
								bigQuestObjectCountTotal.ToString(),
								" ",
								this.gc.nameDB.GetName("Deactivated", "Interface")
							});
							goto IL_4581;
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
											int num2;
											int num3;
											if (flag)
											{
												num2 = 100;
												num3 = 20;
											}
											else
											{
												num2 = 150;
												num3 = 30;
											}
											this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "CopPoints", false, false);
											this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "CopPoints", false, false);
											Text text8;
											if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
											{
												text8 = this.questDescription;
												text8.text = string.Concat(new string[]
												{
													text8.text,
													"<color=lime>",
													this.gc.nameDB.GetName("Floor", "Interface"),
													": ",
													bigQuestObjectCount.ToString(),
													"/10 ",
													this.gc.nameDB.GetName("CopPoints", "Interface"),
													"</color>"
												});
												goto IL_4581;
											}
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												"/10 ",
												this.gc.nameDB.GetName("CopPoints", "Interface")
											});
											goto IL_4581;
										}
									}
								}
								else if (bigQuest == "Athlete")
								{
									this.DisplayBasicRunMessage();
									this.DisplayBasicThemeMessage();
									if (bigQuestObjectCountTotal == 0)
									{
										Text text21 = this.questDescription;
										text21.text = text21.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
										goto IL_4581;
									}
									Text text8;
									if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("Destroy", "Interface"),
											" ",
											this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Object"),
											" ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											"\n</color>"
										});
										goto IL_4581;
									}
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("Destroy", "Interface"),
										" <color=yellow>",
										this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Object"),
										"</color> ",
										bigQuestObjectCount.ToString(),
										"/",
										bigQuestObjectCountTotal.ToString(),
										"\n"
									});
									goto IL_4581;
								}
							}
							else if (num != 1634587502U)
							{
								if (num == 1710937162U)
								{
									if (bigQuest == "MechPilot")
									{
										this.DisplayBasicRunMessage();
										this.DisplayBasicThemeMessage();
										if (bigQuestObjectCountTotal == 0)
										{
											Text text22 = this.questDescription;
											text22.text = text22.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
											goto IL_4581;
										}
										Text text8;
										if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
										{
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												"<color=lime>",
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												"/",
												bigQuestObjectCountTotal.ToString(),
												" ",
												this.gc.nameDB.GetName("Neutralized", "Interface"),
												"</color>"
											});
											goto IL_4581;
										}
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Neutralized", "Interface")
										});
										goto IL_4581;
									}
								}
							}
							else if (bigQuest == "Firefighter")
							{
								int num2;
								int num3;
								if (flag)
								{
									num2 = 30;
									num3 = 6;
								}
								else
								{
									num2 = 45;
									num3 = 9;
								}
								this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "ObjectsBurnt", true, true);
								this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "ObjectsBurnt", true, true);
								Text text8;
								if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=lime>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										bigQuestObjectCount.ToString(),
										"/3 ",
										this.gc.nameDB.GetName("ObjectsBurnt", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									"<color=red>",
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									bigQuestObjectCount.ToString(),
									"/3 ",
									this.gc.nameDB.GetName("ObjectsBurnt", "Interface"),
									"</color>"
								});
								goto IL_4581;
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
										this.DisplayBasicRunMessage();
										this.DisplayBasicThemeMessage();
										Text text8;
										if (!this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
										{
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												" / ",
												bigQuestObjectCountTotal.ToString(),
												" ",
												this.gc.nameDB.GetName("Entertained", "Interface")
											});
											goto IL_4581;
										}
										if (bigQuestObjectCountTotal == 0)
										{
											Text text23 = this.questDescription;
											text23.text = text23.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
											goto IL_4581;
										}
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											" / ",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Entertained", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
								}
							}
							else if (bigQuest == "Slavemaster")
							{
								Text text8;
								if (bigQuestObjectCountTotal == 255)
								{
									this.DisplayRunFail();
									this.DisplayThemeFail();
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=red>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("OutOfOptions", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								this.DisplayBasicRunMessage();
								this.DisplayBasicThemeMessage();
								if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=lime>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("Enslaved", "Interface"),
										" ",
										this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
										"</color>"
									});
									goto IL_4581;
								}
								if (this.agent.oma.bigQuestTarget1 == "")
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=red>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("OutOfOptions", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									this.gc.nameDB.GetName("Enslave", "Interface"),
									" <color=yellow>",
									this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
									"</color> ",
									this.gc.nameDB.GetName("EnslaveBringEntrance", "Interface")
								});
								goto IL_4581;
							}
						}
						else if (num != 2139093395U)
						{
							if (num == 2203525375U)
							{
								if (bigQuest == "Zombie")
								{
									this.DisplayBasicRunMessage();
									this.DisplayBasicThemeMessage();
									if (bigQuestObjectCountTotal == 0)
									{
										Text text24 = this.questDescription;
										text24.text = text24.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
										goto IL_4581;
									}
									Text text8;
									if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											" / ",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Zombified", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										bigQuestObjectCount.ToString(),
										" / ",
										bigQuestObjectCountTotal.ToString(),
										" ",
										this.gc.nameDB.GetName("Zombified", "Interface")
									});
									goto IL_4581;
								}
							}
						}
						else if (bigQuest == "Cannibal")
						{
							Text text8;
							if (bigQuestObjectCountTotal == 255)
							{
								this.DisplayRunFail();
								this.DisplayThemeFail();
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									"<color=red>",
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									this.gc.nameDB.GetName("OutOfOptions", "Interface"),
									"</color>"
								});
								goto IL_4581;
							}
							this.DisplayBasicRunMessage();
							this.DisplayBasicThemeMessage();
							if (bigQuestObjectCountTotal == 0)
							{
								Text text25 = this.questDescription;
								text25.text = text25.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
								goto IL_4581;
							}
							if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
							{
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									"<color=lime>",
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									this.gc.nameDB.GetName("CannibalEat", "Interface"),
									" ",
									this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
									"</color>"
								});
								goto IL_4581;
							}
							text8 = this.questDescription;
							text8.text = string.Concat(new string[]
							{
								text8.text,
								this.gc.nameDB.GetName("Floor", "Interface"),
								": ",
								this.gc.nameDB.GetName("CannibalEat", "Interface"),
								" <color=yellow>",
								this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
								"</color> "
							});
							goto IL_4581;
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
										int num2;
										int num3;
										if (flag)
										{
											num2 = 15;
											num3 = 3;
										}
										else
										{
											num2 = 20;
											num3 = 4;
										}
										this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "StatsKilled", true, true);
										this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "StatsKilled", true, true);
										Text text8;
										if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
										{
											text8 = this.questDescription;
											text8.text = string.Concat(new string[]
											{
												text8.text,
												"<color=lime>",
												this.gc.nameDB.GetName("Floor", "Interface"),
												": ",
												bigQuestObjectCount.ToString(),
												" ",
												this.gc.nameDB.GetName("StatsKilled", "Interface"),
												"</color>"
											});
											goto IL_4581;
										}
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=red>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											" ",
											this.gc.nameDB.GetName("StatsKilled", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
								}
							}
							else if (bigQuest == "Doctor")
							{
								int num2;
								int num3;
								if (flag)
								{
									num2 = 20;
									num3 = 4;
								}
								else
								{
									num2 = 30;
									num3 = 6;
								}
								this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "StatsKilled", true, true);
								this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "StatsKilled", true, true);
								Text text8;
								if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=lime>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										bigQuestObjectCount.ToString(),
										"/2 ",
										this.gc.nameDB.GetName("StatsKilled", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									"<color=red>",
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									bigQuestObjectCount.ToString(),
									"/2 ",
									this.gc.nameDB.GetName("StatsKilled", "Interface"),
									"</color>"
								});
								goto IL_4581;
							}
						}
						else if (num != 3007604652U)
						{
							if (num == 3045026972U)
							{
								if (bigQuest == "Werewolf")
								{
									this.DisplayBasicRunMessage();
									this.DisplayBasicThemeMessage();
									Text text8;
									if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Slain", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										bigQuestObjectCount.ToString(),
										"/",
										bigQuestObjectCountTotal.ToString(),
										" ",
										this.gc.nameDB.GetName("Slain", "Interface")
									});
									goto IL_4581;
								}
							}
						}
						else if (bigQuest == "Bartender")
						{
							this.DisplayBasicRunMessage();
							this.DisplayBasicThemeMessage();
							Text text8;
							if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
							{
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									"<color=lime>",
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									bigQuestObjectCount.ToString(),
									"/",
									bigQuestObjectCountTotal.ToString(),
									" ",
									this.gc.nameDB.GetName("DrinksServed", "Interface"),
									"</color>"
								});
								goto IL_4581;
							}
							text8 = this.questDescription;
							text8.text = string.Concat(new string[]
							{
								text8.text,
								this.gc.nameDB.GetName("Floor", "Interface"),
								": ",
								bigQuestObjectCount.ToString(),
								"/",
								bigQuestObjectCountTotal.ToString(),
								" ",
								this.gc.nameDB.GetName("DrinksServed", "Interface")
							});
							goto IL_4581;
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
									this.DisplayBasicRunMessage();
									this.DisplayBasicThemeMessage();
									if (bigQuestObjectCountTotal == 0)
									{
										Text text26 = this.questDescription;
										text26.text = text26.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
										goto IL_4581;
									}
									Text text8;
									if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=lime>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/",
											bigQuestObjectCountTotal.ToString(),
											" ",
											this.gc.nameDB.GetName("Neutralized", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									if (this.agent.oma.bigQuestTarget1 == "" || bigQuestObjectCountTotal == 88)
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											"<color=red>",
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											this.gc.nameDB.GetName("OutOfOptions", "Interface"),
											"</color>"
										});
										goto IL_4581;
									}
									if (bigQuestObjectCountTotal == 99)
									{
										text8 = this.questDescription;
										text8.text = string.Concat(new string[]
										{
											text8.text,
											this.gc.nameDB.GetName("Floor", "Interface"),
											": ",
											bigQuestObjectCount.ToString(),
											"/?? ",
											this.gc.nameDB.GetName("Neutralized", "Interface")
										});
										goto IL_4581;
									}
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										bigQuestObjectCount.ToString(),
										"/",
										bigQuestObjectCountTotal.ToString(),
										" ",
										this.gc.nameDB.GetName("Neutralized", "Interface")
									});
									goto IL_4581;
								}
							}
						}
						else if (bigQuest == "Soldier")
						{
							this.DisplayBasicRunMessage();
							this.DisplayBasicThemeMessage();
							if (bigQuestObjectCountTotal == 0)
							{
								Text text27 = this.questDescription;
								text27.text = text27.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
								goto IL_4581;
							}
							Text text8;
							if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
							{
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									"<color=lime>",
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									bigQuestObjectCount.ToString(),
									"/",
									bigQuestObjectCountTotal.ToString(),
									" ",
									this.gc.nameDB.GetName("Destroyed", "Interface"),
									"</color>"
								});
								goto IL_4581;
							}
							text8 = this.questDescription;
							text8.text = string.Concat(new string[]
							{
								text8.text,
								this.gc.nameDB.GetName("Floor", "Interface"),
								": ",
								bigQuestObjectCount.ToString(),
								"/",
								bigQuestObjectCountTotal.ToString(),
								" ",
								this.gc.nameDB.GetName("Destroyed", "Interface")
							});
							goto IL_4581;
						}
					}
					else if (num != 3705551377U)
					{
						if (num == 3843132479U)
						{
							if (bigQuest == "Wrestler")
							{
								Text text8;
								if (bigQuestObjectCountTotal == 255)
								{
									this.DisplayRunFail();
									this.DisplayThemeFail();
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=red>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("OutOfOptions", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								this.DisplayBasicRunMessage();
								this.DisplayBasicThemeMessage();
								if (bigQuestObjectCountTotal == 0)
								{
									Text text28 = this.questDescription;
									text28.text = text28.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
									goto IL_4581;
								}
								if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=lime>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("Defeat", "Interface"),
										" ",
										this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
										"</color>"
									});
									goto IL_4581;
								}
								if (this.agent.oma.bigQuestTarget1 == "")
								{
									text8 = this.questDescription;
									text8.text = string.Concat(new string[]
									{
										text8.text,
										"<color=red>",
										this.gc.nameDB.GetName("Floor", "Interface"),
										": ",
										this.gc.nameDB.GetName("OutOfOptions", "Interface"),
										"</color>"
									});
									goto IL_4581;
								}
								text8 = this.questDescription;
								text8.text = string.Concat(new string[]
								{
									text8.text,
									this.gc.nameDB.GetName("Floor", "Interface"),
									": ",
									this.gc.nameDB.GetName("Defeat", "Interface"),
									" <color=yellow>",
									this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
									"</color> "
								});
								goto IL_4581;
							}
						}
					}
					else if (bigQuest == "Scientist")
					{
						Text text8;
						if (bigQuestObjectCountTotal == 255)
						{
							this.DisplayRunFail();
							this.DisplayThemeFail();
							text8 = this.questDescription;
							text8.text = string.Concat(new string[]
							{
								text8.text,
								"<color=red>",
								this.gc.nameDB.GetName("Floor", "Interface"),
								": ",
								this.gc.nameDB.GetName("OutOfOptions", "Interface"),
								"</color>"
							});
							goto IL_4581;
						}
						this.DisplayBasicRunMessage();
						this.DisplayBasicThemeMessage();
						if (bigQuestObjectCountTotal == 0)
						{
							Text text29 = this.questDescription;
							text29.text = text29.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
							goto IL_4581;
						}
						if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
						{
							text8 = this.questDescription;
							text8.text = string.Concat(new string[]
							{
								text8.text,
								"<color=lime>",
								this.gc.nameDB.GetName("Floor", "Interface"),
								": ",
								this.gc.nameDB.GetName("Research", "Interface"),
								" ",
								this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
								" ",
								this.gc.nameDB.GetName("InfectedWith", "Interface"),
								" ",
								this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget2, "StatusEffect"),
								"</color>"
							});
							goto IL_4581;
						}
						if (this.agent.oma.bigQuestTarget1 == "")
						{
							text8 = this.questDescription;
							text8.text = string.Concat(new string[]
							{
								text8.text,
								"<color=red>",
								this.gc.nameDB.GetName("Floor", "Interface"),
								": ",
								this.gc.nameDB.GetName("OutOfOptions", "Interface"),
								"</color>"
							});
							goto IL_4581;
						}
						text8 = this.questDescription;
						text8.text = string.Concat(new string[]
						{
							text8.text,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Research", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
							"</color> ",
							this.gc.nameDB.GetName("InfectedWith", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget2, "StatusEffect"),
							"</color>"
						});
						goto IL_4581;
					}
				}
				this.questTitle.gameObject.SetActive(true);
				this.questTitle.text = "";
				this.questDescription.text = "";
				string text30 = "ComingSoon? ";
				Agent agent = this.agent;
				Debug.Log(text30 + ((agent != null) ? agent.ToString() : null) + " - " + this.agent.bigQuest);
				IL_4581:;
			}
			catch
			{
				Debug.LogError("Error getting BigQuest info");
			}
			return;
		}
		if (this.gc.sessionData.agentsCompletedBigQuest.Contains(this.agent.isPlayer))
		{
			this.questDescription.text = this.gc.nameDB.GetName("BigQuestCompletedEnd", "Interface");
			return;
		}
		this.questDescription.text = this.gc.nameDB.GetName("BigQuestFailedEnd", "Interface");
	}

	public void DisplayRunFail()
	{
		Text text;
		if (this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestWaitForNextGame" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestStartFromBeginning")
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=red>",
				this.gc.nameDB.GetName("CurrentRun", "Interface"),
				": ",
				this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
				"\n</color>"
			});
			return;
		}
		text = this.questDescription;
		text.text = string.Concat(new string[]
		{
			text.text,
			"<color=red>",
			this.gc.nameDB.GetName("CurrentRun", "Interface"),
			": ",
			this.gc.nameDB.GetName("QuestFailed", "Interface"),
			"\n</color>"
		});
	}

	public void DisplayThemeFail()
	{
		Text text;
		if (this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestWaitForNextArea")
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1], "Interface"),
				"\n</color>"
			});
			return;
		}
		text = this.questDescription;
		text.text = string.Concat(new string[]
		{
			text.text,
			"<color=red>",
			this.GetLevelName(),
			": ",
			this.gc.nameDB.GetName("QuestFailed", "Interface"),
			"\n</color>"
		});
	}

	public void DisplayBasicRunMessage()
	{
		if (!this.endlessMode)
		{
			Text text;
			if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
			{
				text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					"<color=lime>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestCompleted", "Interface"),
					"\n</color>"
				});
				return;
			}
			if (this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestFailed" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestWaitForNextGame" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestStartFromBeginning")
			{
				text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					"<color=red>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
					"\n</color>"
				});
				return;
			}
			if (this.agent.oma.bigQuestObjectCountTotal == 255)
			{
				text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					"<color=red>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestFailed", "Interface"),
					"\n</color>"
				});
				return;
			}
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				this.gc.nameDB.GetName("CurrentRun", "Interface"),
				": ",
				this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
				"\n"
			});
		}
	}

	public void DisplayBasicThemeMessage()
	{
		Text text;
		if (this.gc.quests.CheckIfBigQuestCompleteTheme(this.agent, false))
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=lime>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestCompleted", "Interface"),
				"\n</color>"
			});
			return;
		}
		if (this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestFailed" || this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestWaitForNextArea")
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1], "Interface"),
				"\n</color>"
			});
			return;
		}
		if (this.agent.oma.bigQuestObjectCountTotal == 255)
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestFailed", "Interface"),
				"\n</color>"
			});
			return;
		}
		text = this.questDescription;
		text.text = string.Concat(new string[]
		{
			text.text,
			this.GetLevelName(),
			": ",
			this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1], "Interface"),
			"\n"
		});
	}

	public void DisplayBasicRunMessageIgnoreFloor()
	{
		if (!this.endlessMode)
		{
			Text text;
			if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
			{
				text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					"<color=lime>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestCompleted", "Interface"),
					"</color>\n"
				});
				return;
			}
			if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, true))
			{
				text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestInProgress", "Interface"),
					"\n"
				});
				return;
			}
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=red>",
				this.gc.nameDB.GetName("CurrentRun", "Interface"),
				": ",
				this.gc.nameDB.GetName("QuestFailed", "Interface"),
				"\n</color>"
			});
		}
	}

	public void DisplayBasicThemeMessageIgnoreFloor()
	{
		Text text;
		if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=lime>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestCompleted", "Interface"),
				"</color>\n"
			});
			return;
		}
		if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, true))
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestInProgress", "Interface"),
				"\n"
			});
			return;
		}
		text = this.questDescription;
		text.text = string.Concat(new string[]
		{
			text.text,
			"<color=red>",
			this.GetLevelName(),
			": ",
			this.gc.nameDB.GetName("QuestFailed", "Interface"),
			"\n</color>"
		});
	}

	public void DisplayCounterRunMessage(int objectCount, int myTotal, string pointsType, bool useRed, bool useWaitForNextGame)
	{
		if (!this.endlessMode)
		{
			if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
			{
				Text text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					"<color=lime>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					(this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount).ToString(),
					"/",
					myTotal.ToString(),
					" ",
					this.gc.nameDB.GetName(pointsType, "Interface"),
					"</color>\n"
				});
				return;
			}
			if (useRed)
			{
				Text text;
				if (useWaitForNextGame && (this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestWaitForNextGame" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestStartFromBeginning"))
				{
					text = this.questDescription;
					text.text = string.Concat(new string[]
					{
						text.text,
						"<color=red>",
						this.gc.nameDB.GetName("CurrentRun", "Interface"),
						": ",
						this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
						"\n</color>"
					});
					return;
				}
				text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					"<color=red>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					(this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount).ToString(),
					"/",
					myTotal.ToString(),
					" ",
					this.gc.nameDB.GetName(pointsType, "Interface"),
					"</color>\n"
				});
				return;
			}
			else
			{
				Text text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					(this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount).ToString(),
					"/",
					myTotal.ToString(),
					" ",
					this.gc.nameDB.GetName(pointsType, "Interface"),
					"\n"
				});
			}
		}
	}

	public void DisplayCounterThemeMessage(int objectCount, int myTotal, string pointsType, bool useRed, bool useWaitForNextTheme)
	{
		Text text;
		if (this.gc.quests.CheckIfBigQuestCompleteTheme(this.agent, false))
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=lime>",
				this.GetLevelName(),
				": ",
				(this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount).ToString(),
				"/",
				myTotal.ToString(),
				" ",
				this.gc.nameDB.GetName(pointsType, "Interface"),
				"</color>\n"
			});
			return;
		}
		if (!useRed)
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				this.GetLevelName(),
				": ",
				(this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount).ToString(),
				"/",
				myTotal.ToString(),
				" ",
				this.gc.nameDB.GetName(pointsType, "Interface"),
				"\n"
			});
			return;
		}
		if (useWaitForNextTheme && this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestWaitForNextArea")
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestWaitForNextArea", "Interface"),
				"\n</color>"
			});
			return;
		}
		text = this.questDescription;
		text.text = string.Concat(new string[]
		{
			text.text,
			"<color=red>",
			this.GetLevelName(),
			": ",
			(this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount).ToString(),
			"/",
			myTotal.ToString(),
			" ",
			this.gc.nameDB.GetName(pointsType, "Interface"),
			"</color>\n"
		});
	}

	public void DisplayDollarRunMessage(int objectCount, int myTotal, bool useRed, bool useWaitForNextGame)
	{
		if (!this.endlessMode)
		{
			if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
			{
				Text text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					"<color=lime>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": $",
					(this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount).ToString(),
					"/$",
					myTotal.ToString(),
					"</color>\n"
				});
				return;
			}
			if (useRed)
			{
				Text text;
				if (useWaitForNextGame && (this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestWaitForNextGame" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestStartFromBeginning"))
				{
					text = this.questDescription;
					text.text = string.Concat(new string[]
					{
						text.text,
						"<color=red>",
						this.gc.nameDB.GetName("CurrentRun", "Interface"),
						": ",
						this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
						"\n</color>"
					});
					return;
				}
				text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					"<color=red>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": $",
					(this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount).ToString(),
					"/$",
					myTotal.ToString(),
					"</color>\n"
				});
				return;
			}
			else
			{
				Text text = this.questDescription;
				text.text = string.Concat(new string[]
				{
					text.text,
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": $",
					(this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount).ToString(),
					"/$",
					myTotal.ToString(),
					"\n"
				});
			}
		}
	}

	public void DisplayDollarThemeMessage(int objectCount, int myTotal, bool useRed, bool useWaitForNextTheme)
	{
		Text text;
		if (this.gc.quests.CheckIfBigQuestCompleteTheme(this.agent, false))
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=lime>",
				this.GetLevelName(),
				": $",
				(this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount).ToString(),
				"/$",
				myTotal.ToString(),
				"</color>\n"
			});
			return;
		}
		if (!useRed)
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				this.GetLevelName(),
				": $",
				(this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount).ToString(),
				"/$",
				myTotal.ToString(),
				"\n"
			});
			return;
		}
		if (useWaitForNextTheme && this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestWaitForNextArea")
		{
			text = this.questDescription;
			text.text = string.Concat(new string[]
			{
				text.text,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestWaitForNextArea", "Interface"),
				"\n</color>"
			});
			return;
		}
		text = this.questDescription;
		text.text = string.Concat(new string[]
		{
			text.text,
			"<color=red>",
			this.GetLevelName(),
			": $",
			(this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount).ToString(),
			"/$",
			myTotal.ToString(),
			"</color>\n"
		});
	}

	private void Update()
	{
	}
}
