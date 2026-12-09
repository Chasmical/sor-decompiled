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
			return string.Empty;
		}
	}

	public void GetQuestInfo()
	{
		this.agent = this.questSheet.openedByPlayer;
		if (!this.gc.quests.CanHaveBigQuest(this.agent.agentName))
		{
			this.canvasGroup.alpha = 0f;
			return;
		}
		this.canvasGroup.alpha = 1f;
		if (this.questSheet.otherAgent != null)
		{
			this.canvasGroup.alpha = 0.25f;
		}
		if (this.gc.challenges.Contains("Endless") || this.gc.challenges.Contains("Sandbox"))
		{
			this.endlessMode = true;
		}
		else
		{
			this.endlessMode = false;
		}
		this.optionalText.text = this.gc.nameDB.GetName("BigQuest", "Interface") + " (" + this.gc.nameDB.GetName("Optional", "Interface") + ") (BETA!)";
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
		this.questDescription.text = this.gc.nameDB.GetName("D2_" + this.agent.bigQuest + "_BQ", "Unlock") + "\n";
		Text text6 = this.questDescription;
		text6.text += "\n";
		int bigQuestObjectCount = this.agent.objectMultExtraVars.bigQuestObjectCount;
		int bigQuestObjectCountTotal = this.agent.objectMultExtraVars.bigQuestObjectCountTotal;
		try
		{
			string bigQuest = this.agent.bigQuest;
			switch (bigQuest)
			{
			case "Gangbanger":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text7 = this.questDescription;
					text7.text = text7.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text8 = this.questDescription;
					string text9 = text8.text;
					text8.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Neutralized", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text10 = this.questDescription;
					string text9 = text10.text;
					text10.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Neutralized", "Interface")
					});
				}
				goto IL_14F1;
			case "Zombie":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text11 = this.questDescription;
					string text9 = text11.text;
					text11.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"% ",
						this.gc.nameDB.GetName("Zombified", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text12 = this.questDescription;
					string text9 = text12.text;
					text12.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"% ",
						this.gc.nameDB.GetName("Zombified", "Interface")
					});
				}
				goto IL_14F1;
			case "Cop":
				if (this.gc.sessionDataBig.curLevel >= 13)
				{
					this.DisplayBasicRunMessageIgnoreFloor();
					this.DisplayBasicThemeMessageIgnoreFloor();
					if (!this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, true))
					{
						Text text13 = this.questDescription;
						string text9 = text13.text;
						text13.text = string.Concat(new string[]
						{
							text9,
							"<color=red>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("GetPromotedBySupercop", "Interface"),
							"</color>"
						});
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text14 = this.questDescription;
						string text9 = text14.text;
						text14.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("GetPromotedBySupercop", "Interface"),
							"</color>"
						});
					}
					else
					{
						Text text15 = this.questDescription;
						text15.text = text15.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("GetPromotedBySupercop", "Interface");
					}
				}
				else
				{
					this.DisplayCounterRunMessage(bigQuestObjectCount, 150, "CopPoints", false, false);
					this.DisplayCounterThemeMessage(bigQuestObjectCount, 30, "CopPoints", false, false);
					if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text16 = this.questDescription;
						string text9 = text16.text;
						text16.text = string.Concat(new object[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							bigQuestObjectCount,
							"/10 ",
							this.gc.nameDB.GetName("CopPoints", "Interface"),
							"</color>"
						});
					}
					else
					{
						Text text17 = this.questDescription;
						string text9 = text17.text;
						text17.text = string.Concat(new object[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							bigQuestObjectCount,
							"/10 ",
							this.gc.nameDB.GetName("CopPoints", "Interface")
						});
					}
				}
				goto IL_14F1;
			case "Doctor":
				this.DisplayCounterRunMessage(bigQuestObjectCount, 30, "StatsKilled", true, true);
				this.DisplayCounterThemeMessage(bigQuestObjectCount, 6, "StatsKilled", true, true);
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text18 = this.questDescription;
					string text9 = text18.text;
					text18.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/2 ",
						this.gc.nameDB.GetName("StatsKilled", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text19 = this.questDescription;
					string text9 = text19.text;
					text19.text = string.Concat(new object[]
					{
						text9,
						"<color=red>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/2 ",
						this.gc.nameDB.GetName("StatsKilled", "Interface"),
						"</color>"
					});
				}
				goto IL_14F1;
			case "Businessman":
				if (this.gc.sessionDataBig.curLevel >= 13)
				{
					this.DisplayBasicRunMessageIgnoreFloor();
					this.DisplayBasicThemeMessageIgnoreFloor();
					if (!this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, true))
					{
						Text text20 = this.questDescription;
						string text9 = text20.text;
						text20.text = string.Concat(new string[]
						{
							text9,
							"<color=red>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("GetCuredByDoctorAddiction", "Interface"),
							"</color>"
						});
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text21 = this.questDescription;
						string text9 = text21.text;
						text21.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("GetCuredByDoctorAddiction", "Interface"),
							"</color>"
						});
					}
					else
					{
						Text text22 = this.questDescription;
						text22.text = text22.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("GetCuredByDoctorAddiction", "Interface");
					}
				}
				else
				{
					this.DisplayBasicRunMessage();
					this.DisplayBasicThemeMessage();
					if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text23 = this.questDescription;
						string text9 = text23.text;
						text23.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Funded", "Interface"),
							"</color>"
						});
					}
					else if (bigQuestObjectCountTotal == 999)
					{
						Text text24 = this.questDescription;
						string text9 = text24.text;
						text24.text = string.Concat(new string[]
						{
							text9,
							"<color=red>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("NoWayToFund", "Interface"),
							"</color>"
						});
					}
					else
					{
						Text text25 = this.questDescription;
						text25.text = text25.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("NotFunded", "Interface");
					}
				}
				goto IL_14F1;
			case "ShapeShifter":
				if (bigQuestObjectCountTotal == 999)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text26 = this.questDescription;
					string text9 = text26.text;
					text26.text = string.Concat(new string[]
					{
						text9,
						"<color=red>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("OutOfOptions", "Interface"),
						"</color>"
					});
				}
				else
				{
					this.DisplayBasicRunMessage();
					this.DisplayBasicThemeMessage();
					if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text27 = this.questDescription;
						string text9 = text27.text;
						text27.text = string.Concat(new object[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Kill", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget2, "Agent"),
							" ",
							this.gc.nameDB.GetName("With", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							" (",
							bigQuestObjectCount,
							"/",
							bigQuestObjectCountTotal,
							")</color>"
						});
					}
					else if (this.agent.objectMultExtraVars.bigQuestTarget1 == string.Empty)
					{
						Text text28 = this.questDescription;
						string text9 = text28.text;
						text28.text = string.Concat(new string[]
						{
							text9,
							"<color=red>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("OutOfOptions", "Interface"),
							"</color>"
						});
					}
					else
					{
						Text text29 = this.questDescription;
						string text9 = text29.text;
						text29.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Kill", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget2, "Agent"),
							"</color> ",
							this.gc.nameDB.GetName("With", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							"</color>"
						});
					}
				}
				goto IL_14F1;
			case "Hacker":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text30 = this.questDescription;
					text30.text = text30.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text31 = this.questDescription;
					string text9 = text31.text;
					text31.text = string.Concat(new string[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("InstalledMalware", "Interface"),
						"</color>"
					});
				}
				else if (bigQuestObjectCountTotal == 999)
				{
					Text text32 = this.questDescription;
					string text9 = text32.text;
					text32.text = string.Concat(new string[]
					{
						text9,
						"<color=red>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("NoComputersLeft", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text33 = this.questDescription;
					text33.text = text33.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("InstallMalware", "Interface");
				}
				goto IL_14F1;
			case "Werewolf":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text34 = this.questDescription;
					string text9 = text34.text;
					text34.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Slain", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text35 = this.questDescription;
					string text9 = text35.text;
					text35.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Slain", "Interface"),
						string.Empty
					});
				}
				goto IL_14F1;
			}
			this.questTitle.gameObject.SetActive(true);
			this.questTitle.text = "(" + this.gc.nameDB.GetName("ComingSoon", "Interface") + ")";
			this.questDescription.text = string.Empty;
			IL_14F1:;
		}
		catch
		{
			Debug.LogError("Error getting BigQuest info");
		}
	}

	public void DisplayRunFail()
	{
		if (this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestWaitForNextGame" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestStartFromBeginning")
		{
			Text text = this.questDescription;
			string text2 = text.text;
			text.text = string.Concat(new string[]
			{
				text2,
				"<color=red>",
				this.gc.nameDB.GetName("CurrentRun", "Interface"),
				": ",
				this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
				"\n</color>"
			});
		}
		else
		{
			Text text3 = this.questDescription;
			string text2 = text3.text;
			text3.text = string.Concat(new string[]
			{
				text2,
				"<color=red>",
				this.gc.nameDB.GetName("CurrentRun", "Interface"),
				": ",
				this.gc.nameDB.GetName("QuestFailed", "Interface"),
				"\n</color>"
			});
		}
	}

	public void DisplayThemeFail()
	{
		if (this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestWaitForNextArea")
		{
			Text text = this.questDescription;
			string text2 = text.text;
			text.text = string.Concat(new string[]
			{
				text2,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1], "Interface"),
				"\n</color>"
			});
		}
		else
		{
			Text text3 = this.questDescription;
			string text2 = text3.text;
			text3.text = string.Concat(new string[]
			{
				text2,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestFailed", "Interface"),
				"\n</color>"
			});
		}
	}

	public void DisplayBasicRunMessage()
	{
		if (!this.endlessMode)
		{
			if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
			{
				Text text = this.questDescription;
				string text2 = text.text;
				text.text = string.Concat(new string[]
				{
					text2,
					"<color=lime>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestCompleted", "Interface"),
					"\n</color>"
				});
			}
			else if (this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestFailed" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestWaitForNextGame" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestStartFromBeginning")
			{
				Text text3 = this.questDescription;
				string text2 = text3.text;
				text3.text = string.Concat(new string[]
				{
					text2,
					"<color=red>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
					"\n</color>"
				});
			}
			else if (this.agent.objectMultExtraVars.bigQuestObjectCountTotal == 999)
			{
				Text text4 = this.questDescription;
				string text2 = text4.text;
				text4.text = string.Concat(new string[]
				{
					text2,
					"<color=red>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestFailed", "Interface"),
					"\n</color>"
				});
			}
			else
			{
				Text text5 = this.questDescription;
				string text2 = text5.text;
				text5.text = string.Concat(new string[]
				{
					text2,
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
					"\n"
				});
			}
		}
	}

	public void DisplayBasicThemeMessage()
	{
		if (this.gc.quests.CheckIfBigQuestCompleteTheme(this.agent, false))
		{
			Text text = this.questDescription;
			string text2 = text.text;
			text.text = string.Concat(new string[]
			{
				text2,
				"<color=lime>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestCompleted", "Interface"),
				"\n</color>"
			});
		}
		else if (this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestFailed" || this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestWaitForNextArea")
		{
			Text text3 = this.questDescription;
			string text2 = text3.text;
			text3.text = string.Concat(new string[]
			{
				text2,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1], "Interface"),
				"\n</color>"
			});
		}
		else if (this.agent.objectMultExtraVars.bigQuestObjectCountTotal == 999)
		{
			Text text4 = this.questDescription;
			string text2 = text4.text;
			text4.text = string.Concat(new string[]
			{
				text2,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestFailed", "Interface"),
				"\n</color>"
			});
		}
		else
		{
			Text text5 = this.questDescription;
			string text2 = text5.text;
			text5.text = string.Concat(new string[]
			{
				text2,
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1], "Interface"),
				"\n"
			});
		}
	}

	public void DisplayBasicRunMessageIgnoreFloor()
	{
		if (!this.endlessMode)
		{
			if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
			{
				Text text = this.questDescription;
				string text2 = text.text;
				text.text = string.Concat(new string[]
				{
					text2,
					"<color=lime>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestCompleted", "Interface"),
					"</color>\n"
				});
			}
			else if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, true))
			{
				Text text3 = this.questDescription;
				string text2 = text3.text;
				text3.text = string.Concat(new string[]
				{
					text2,
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestInProgress", "Interface"),
					"\n"
				});
			}
			else
			{
				Text text4 = this.questDescription;
				string text2 = text4.text;
				text4.text = string.Concat(new string[]
				{
					text2,
					"<color=red>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.nameDB.GetName("QuestFailed", "Interface"),
					"\n</color>"
				});
			}
		}
	}

	public void DisplayBasicThemeMessageIgnoreFloor()
	{
		if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
		{
			Text text = this.questDescription;
			string text2 = text.text;
			text.text = string.Concat(new string[]
			{
				text2,
				"<color=lime>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestCompleted", "Interface"),
				"</color>\n"
			});
		}
		else if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, true))
		{
			Text text3 = this.questDescription;
			string text2 = text3.text;
			text3.text = string.Concat(new string[]
			{
				text2,
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestInProgress", "Interface"),
				"\n"
			});
		}
		else
		{
			Text text4 = this.questDescription;
			string text2 = text4.text;
			text4.text = string.Concat(new string[]
			{
				text2,
				"<color=red>",
				this.GetLevelName(),
				": ",
				this.gc.nameDB.GetName("QuestFailed", "Interface"),
				"\n</color>"
			});
		}
	}

	public void DisplayCounterRunMessage(int objectCount, int myTotal, string pointsType, bool useRed, bool useWaitForNextGame)
	{
		if (!this.endlessMode)
		{
			if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false))
			{
				Text text = this.questDescription;
				string text2 = text.text;
				text.text = string.Concat(new object[]
				{
					text2,
					"<color=lime>",
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount,
					"/",
					myTotal,
					" ",
					this.gc.nameDB.GetName(pointsType, "Interface"),
					"</color>\n"
				});
			}
			else if (useRed)
			{
				if (useWaitForNextGame && (this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestWaitForNextGame" || this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] == "QuestStartFromBeginning"))
				{
					Text text3 = this.questDescription;
					string text2 = text3.text;
					text3.text = string.Concat(new string[]
					{
						text2,
						"<color=red>",
						this.gc.nameDB.GetName("CurrentRun", "Interface"),
						": ",
						this.gc.nameDB.GetName(this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1], "Interface"),
						"\n</color>"
					});
				}
				else
				{
					Text text4 = this.questDescription;
					string text2 = text4.text;
					text4.text = string.Concat(new object[]
					{
						text2,
						"<color=red>",
						this.gc.nameDB.GetName("CurrentRun", "Interface"),
						": ",
						this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount,
						"/",
						myTotal,
						" ",
						this.gc.nameDB.GetName(pointsType, "Interface"),
						"</color>\n"
					});
				}
			}
			else
			{
				Text text5 = this.questDescription;
				string text2 = text5.text;
				text5.text = string.Concat(new object[]
				{
					text2,
					this.gc.nameDB.GetName("CurrentRun", "Interface"),
					": ",
					this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount,
					"/",
					myTotal,
					" ",
					this.gc.nameDB.GetName(pointsType, "Interface"),
					"\n"
				});
			}
		}
	}

	public void DisplayCounterThemeMessage(int objectCount, int myTotal, string pointsType, bool useRed, bool useWaitForNextTheme)
	{
		if (this.gc.quests.CheckIfBigQuestCompleteTheme(this.agent, false))
		{
			Text text = this.questDescription;
			string text2 = text.text;
			text.text = string.Concat(new object[]
			{
				text2,
				"<color=lime>",
				this.GetLevelName(),
				": ",
				this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount,
				"/",
				myTotal,
				" ",
				this.gc.nameDB.GetName(pointsType, "Interface"),
				"</color>\n"
			});
		}
		else if (useRed)
		{
			if (useWaitForNextTheme && this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] == "QuestWaitForNextArea")
			{
				Text text3 = this.questDescription;
				string text2 = text3.text;
				text3.text = string.Concat(new string[]
				{
					text2,
					"<color=red>",
					this.GetLevelName(),
					": ",
					this.gc.nameDB.GetName("QuestWaitForNextArea", "Interface"),
					"\n</color>"
				});
			}
			else
			{
				Text text4 = this.questDescription;
				string text2 = text4.text;
				text4.text = string.Concat(new object[]
				{
					text2,
					"<color=red>",
					this.GetLevelName(),
					": ",
					this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount,
					"/",
					myTotal,
					" ",
					this.gc.nameDB.GetName(pointsType, "Interface"),
					"</color>\n"
				});
			}
		}
		else
		{
			Text text5 = this.questDescription;
			string text2 = text5.text;
			text5.text = string.Concat(new object[]
			{
				text2,
				this.GetLevelName(),
				": ",
				this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount,
				"/",
				myTotal,
				" ",
				this.gc.nameDB.GetName(pointsType, "Interface"),
				"\n"
			});
		}
	}

	private void Update()
	{
	}
}
