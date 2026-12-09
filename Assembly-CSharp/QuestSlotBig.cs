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
		if (this.gc.levelTheme == 5)
		{
			if (this.gc.sessionData.bigQuestsCompleted.Contains(this.agent.bigQuest))
			{
				this.questDescription.text = this.gc.nameDB.GetName("BQC_" + this.agent.bigQuest, "Unlock");
			}
			else
			{
				this.questDescription.text = this.gc.nameDB.GetName("BigQuestFailedEnd", "Interface");
			}
			return;
		}
		this.questDescription.text = this.gc.nameDB.GetName("D2_" + this.agent.bigQuest + "_BQ", "Unlock") + "\n";
		Text text6 = this.questDescription;
		text6.text += "\n";
		bool flag = this.gc.challenges.Contains("QuickGame");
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
				goto IL_34E3;
			case "GangbangerB":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text11 = this.questDescription;
					text11.text = text11.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text12 = this.questDescription;
					string text9 = text12.text;
					text12.text = string.Concat(new object[]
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
					Text text13 = this.questDescription;
					string text9 = text13.text;
					text13.text = string.Concat(new object[]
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
				goto IL_34E3;
			case "Zombie":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text14 = this.questDescription;
					string text9 = text14.text;
					text14.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						" / ",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Zombified", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text15 = this.questDescription;
					string text9 = text15.text;
					text15.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						" / ",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Zombified", "Interface")
					});
				}
				goto IL_34E3;
			case "Cop":
				if ((!flag && this.gc.sessionDataBig.curLevel >= 13) || (flag && this.gc.sessionDataBig.curLevel >= 9))
				{
					this.DisplayBasicRunMessageIgnoreFloor();
					this.DisplayBasicThemeMessageIgnoreFloor();
					if (!this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, true))
					{
						Text text16 = this.questDescription;
						string text9 = text16.text;
						text16.text = string.Concat(new string[]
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
						Text text17 = this.questDescription;
						string text9 = text17.text;
						text17.text = string.Concat(new string[]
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
						Text text18 = this.questDescription;
						text18.text = text18.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("GetPromotedBySupercop", "Interface");
					}
				}
				else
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
					if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text19 = this.questDescription;
						string text9 = text19.text;
						text19.text = string.Concat(new object[]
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
						Text text20 = this.questDescription;
						string text9 = text20.text;
						text20.text = string.Concat(new object[]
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
				goto IL_34E3;
			case "Doctor":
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
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text21 = this.questDescription;
					string text9 = text21.text;
					text21.text = string.Concat(new object[]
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
					Text text22 = this.questDescription;
					string text9 = text22.text;
					text22.text = string.Concat(new object[]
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
				goto IL_34E3;
			}
			case "Businessman":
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
				this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "Withdrawals", true, true);
				this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "Withdrawals", true, true);
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text23 = this.questDescription;
					string text9 = text23.text;
					text23.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/2 ",
						this.gc.nameDB.GetName("Withdrawals", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text24 = this.questDescription;
					string text9 = text24.text;
					text24.text = string.Concat(new object[]
					{
						text9,
						"<color=red>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/2 ",
						this.gc.nameDB.GetName("Withdrawals", "Interface"),
						"</color>"
					});
				}
				goto IL_34E3;
			}
			case "ShapeShifter":
				if (bigQuestObjectCountTotal == 999)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text25 = this.questDescription;
					string text9 = text25.text;
					text25.text = string.Concat(new string[]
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
					if (bigQuestObjectCountTotal == 0)
					{
						Text text26 = this.questDescription;
						text26.text = text26.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text27 = this.questDescription;
						string text9 = text27.text;
						text27.text = string.Concat(new string[]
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
							"</color>"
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
				goto IL_34E3;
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
				goto IL_34E3;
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
				goto IL_34E3;
			case "Bartender":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text36 = this.questDescription;
					string text9 = text36.text;
					text36.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("DrinksServed", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text37 = this.questDescription;
					string text9 = text37.text;
					text37.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("DrinksServed", "Interface"),
						string.Empty
					});
				}
				goto IL_34E3;
			case "Gorilla":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text38 = this.questDescription;
					text38.text = text38.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text39 = this.questDescription;
					string text9 = text39.text;
					text39.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Freed", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text40 = this.questDescription;
					string text9 = text40.text;
					text40.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Freed", "Interface")
					});
				}
				goto IL_34E3;
			case "Thief":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text41 = this.questDescription;
					text41.text = text41.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text42 = this.questDescription;
					string text9 = text42.text;
					text42.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Robbed", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text43 = this.questDescription;
					string text9 = text43.text;
					text43.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Robbed", "Interface")
					});
				}
				goto IL_34E3;
			case "Wrestler":
				if (bigQuestObjectCountTotal == 999)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text44 = this.questDescription;
					string text9 = text44.text;
					text44.text = string.Concat(new string[]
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
					if (bigQuestObjectCountTotal == 0)
					{
						Text text45 = this.questDescription;
						text45.text = text45.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text46 = this.questDescription;
						string text9 = text46.text;
						text46.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Defeat", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							"</color>"
						});
					}
					else if (this.agent.objectMultExtraVars.bigQuestTarget1 == string.Empty)
					{
						Text text47 = this.questDescription;
						string text9 = text47.text;
						text47.text = string.Concat(new string[]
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
						Text text48 = this.questDescription;
						string text9 = text48.text;
						text48.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Defeat", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							"</color> "
						});
					}
				}
				goto IL_34E3;
			case "Athlete":
			{
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				for (int i = 0; i < this.gc.objectRealListWithDestroyed.Count; i++)
				{
					ObjectReal objectReal = this.gc.objectRealListWithDestroyed[i];
					if (objectReal.objectName == this.agent.objectMultExtraVars.bigQuestTarget1)
					{
						num4++;
						if (objectReal.destroyed)
						{
							num5++;
						}
					}
					if (objectReal.objectName == this.agent.objectMultExtraVars.bigQuestTarget2)
					{
						num6++;
						if (objectReal.destroyed)
						{
							num7++;
						}
					}
				}
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text49 = this.questDescription;
					text49.text = text49.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text50 = this.questDescription;
					string text9 = text50.text;
					text50.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("Destroy", "Interface"),
						" ",
						this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Object"),
						" ",
						num5,
						"/",
						num4,
						"\n</color>"
					});
				}
				else
				{
					Text text51 = this.questDescription;
					string text9 = text51.text;
					text51.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("Destroy", "Interface"),
						" <color=yellow>",
						this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Object"),
						"</color> ",
						num5,
						"/",
						num4,
						"\n"
					});
				}
				goto IL_34E3;
			}
			case "Comedian":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text52 = this.questDescription;
					string text9 = text52.text;
					text52.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						" / ",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Entertained", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text53 = this.questDescription;
					string text9 = text53.text;
					text53.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						" / ",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Entertained", "Interface")
					});
				}
				goto IL_34E3;
			case "Slavemaster":
				if (bigQuestObjectCountTotal == 999)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text54 = this.questDescription;
					string text9 = text54.text;
					text54.text = string.Concat(new string[]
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
						Text text55 = this.questDescription;
						string text9 = text55.text;
						text55.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Enslaved", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							"</color>"
						});
					}
					else if (this.agent.objectMultExtraVars.bigQuestTarget1 == string.Empty)
					{
						Text text56 = this.questDescription;
						string text9 = text56.text;
						text56.text = string.Concat(new string[]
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
						Text text57 = this.questDescription;
						string text9 = text57.text;
						text57.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Enslave", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							"</color> "
						});
					}
				}
				goto IL_34E3;
			case "Soldier":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text58 = this.questDescription;
					text58.text = text58.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text59 = this.questDescription;
					string text9 = text59.text;
					text59.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Destroyed", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text60 = this.questDescription;
					string text9 = text60.text;
					text60.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Destroyed", "Interface")
					});
				}
				goto IL_34E3;
			case "Vampire":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.challenges.Contains("ManyWerewolf"))
				{
					if (bigQuestObjectCountTotal == 0)
					{
						Text text61 = this.questDescription;
						text61.text = text61.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text62 = this.questDescription;
						string text9 = text62.text;
						text62.text = string.Concat(new object[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							bigQuestObjectCount,
							"/",
							bigQuestObjectCountTotal,
							" ",
							this.gc.nameDB.GetName("StatsKilled", "Interface"),
							"</color>"
						});
					}
					else
					{
						Text text63 = this.questDescription;
						string text9 = text63.text;
						text63.text = string.Concat(new object[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							bigQuestObjectCount,
							"/",
							bigQuestObjectCountTotal,
							" ",
							this.gc.nameDB.GetName("StatsKilled", "Interface")
						});
					}
				}
				else if (bigQuestObjectCountTotal == 0)
				{
					Text text64 = this.questDescription;
					text64.text = text64.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text65 = this.questDescription;
					string text9 = text65.text;
					text65.text = string.Concat(new string[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("KilledWerewolf", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text66 = this.questDescription;
					text66.text = text66.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("KillWerewolf", "Interface");
				}
				goto IL_34E3;
			case "Hobo":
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
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text67 = this.questDescription;
					string text9 = text67.text;
					text67.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": $",
						bigQuestObjectCount,
						"/$50</color>"
					});
				}
				else
				{
					Text text68 = this.questDescription;
					string text9 = text68.text;
					text68.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": $",
						bigQuestObjectCount,
						"/$50"
					});
				}
				goto IL_34E3;
			}
			case "Cannibal":
				if (bigQuestObjectCountTotal == 999)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text69 = this.questDescription;
					string text9 = text69.text;
					text69.text = string.Concat(new string[]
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
					if (bigQuestObjectCountTotal == 0)
					{
						Text text70 = this.questDescription;
						text70.text = text70.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text71 = this.questDescription;
						string text9 = text71.text;
						text71.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("CannibalEat", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							"</color>"
						});
					}
					else
					{
						Text text72 = this.questDescription;
						string text9 = text72.text;
						text72.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("CannibalEat", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							"</color> "
						});
					}
				}
				goto IL_34E3;
			case "Shopkeeper":
				if (bigQuestObjectCountTotal == 999)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text73 = this.questDescription;
					string text9 = text73.text;
					text73.text = string.Concat(new string[]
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
						Text text74 = this.questDescription;
						string text9 = text74.text;
						text74.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Sell", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Item"),
							"</color>"
						});
					}
					else if (this.agent.objectMultExtraVars.bigQuestTarget1 == string.Empty)
					{
						Text text75 = this.questDescription;
						string text9 = text75.text;
						text75.text = string.Concat(new string[]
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
						Text text76 = this.questDescription;
						string text9 = text76.text;
						text76.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Sell", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Item"),
							"</color> "
						});
					}
				}
				goto IL_34E3;
			case "Assassin":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text77 = this.questDescription;
					text77.text = text77.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text78 = this.questDescription;
					string text9 = text78.text;
					text78.text = string.Concat(new object[]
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
					Text text79 = this.questDescription;
					string text9 = text79.text;
					text79.text = string.Concat(new object[]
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
				goto IL_34E3;
			case "Scientist":
				if (bigQuestObjectCountTotal == 999)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text80 = this.questDescription;
					string text9 = text80.text;
					text80.text = string.Concat(new string[]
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
					if (bigQuestObjectCountTotal == 0)
					{
						Text text81 = this.questDescription;
						text81.text = text81.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text82 = this.questDescription;
						string text9 = text82.text;
						text82.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Research", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							" ",
							this.gc.nameDB.GetName("InfectedWith", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget2, "StatusEffect"),
							"</color>"
						});
					}
					else if (this.agent.objectMultExtraVars.bigQuestTarget1 == string.Empty)
					{
						Text text83 = this.questDescription;
						string text9 = text83.text;
						text83.text = string.Concat(new string[]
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
						Text text84 = this.questDescription;
						string text9 = text84.text;
						text84.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Research", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget1, "Agent"),
							"</color> ",
							this.gc.nameDB.GetName("InfectedWith", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.objectMultExtraVars.bigQuestTarget2, "StatusEffect"),
							"</color>"
						});
					}
				}
				goto IL_34E3;
			}
			this.questTitle.gameObject.SetActive(true);
			this.questTitle.text = "(" + this.gc.nameDB.GetName("ComingSoon", "Interface") + ")";
			this.questDescription.text = string.Empty;
			IL_34E3:;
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

	public void DisplayDollarRunMessage(int objectCount, int myTotal, bool useRed, bool useWaitForNextGame)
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
					": $",
					this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount,
					"/$",
					myTotal,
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
						": $",
						this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount,
						"/$",
						myTotal,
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
					": $",
					this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] + objectCount,
					"/$",
					myTotal,
					"\n"
				});
			}
		}
	}

	public void DisplayDollarThemeMessage(int objectCount, int myTotal, bool useRed, bool useWaitForNextTheme)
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
				": $",
				this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount,
				"/$",
				myTotal,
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
					": $",
					this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount,
					"/$",
					myTotal,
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
				": $",
				this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] + objectCount,
				"/$",
				myTotal,
				"\n"
			});
		}
	}

	private void Update()
	{
	}
}
