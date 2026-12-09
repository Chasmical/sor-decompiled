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
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			this.questDescription.resizeTextForBestFit = false;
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
			return string.Empty;
		}
	}

	public void GetQuestInfo()
	{
		this.agent = this.questSheet.openedByPlayer;
		if (!this.gc.quests.CanHaveBigQuest(this.agent) || this.agent.bigQuest == string.Empty || this.agent.bigQuest == null)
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
		if (this.gc.loadLevel.LevelContainsMayor())
		{
			if (this.gc.sessionData.agentsCompletedBigQuest.Contains(this.agent.isPlayer))
			{
				this.questDescription.text = this.gc.nameDB.GetName("BigQuestCompletedEnd", "Interface");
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
		int bigQuestObjectCount = this.agent.oma.bigQuestObjectCount;
		int bigQuestObjectCountTotal = this.agent.oma.bigQuestObjectCountTotal;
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
				goto IL_4327;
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
				goto IL_4327;
			case "MechPilot":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text14 = this.questDescription;
					text14.text = text14.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text15 = this.questDescription;
					string text9 = text15.text;
					text15.text = string.Concat(new object[]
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
					Text text16 = this.questDescription;
					string text9 = text16.text;
					text16.text = string.Concat(new object[]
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
				goto IL_4327;
			case "Guard":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text17 = this.questDescription;
					text17.text = text17.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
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
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Neutralized", "Interface"),
						"</color>"
					});
				}
				else if (this.agent.oma.bigQuestTarget1 == string.Empty)
				{
					Text text19 = this.questDescription;
					string text9 = text19.text;
					text19.text = string.Concat(new string[]
					{
						text9,
						"<color=red>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("OutOfOptions", "Interface"),
						"</color>"
					});
				}
				else if (bigQuestObjectCountTotal == 99)
				{
					Text text20 = this.questDescription;
					string text9 = text20.text;
					text20.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/?? ",
						this.gc.nameDB.GetName("Neutralized", "Interface")
					});
				}
				else
				{
					Text text21 = this.questDescription;
					string text9 = text21.text;
					text21.text = string.Concat(new object[]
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
				goto IL_4327;
			case "Zombie":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text22 = this.questDescription;
					text22.text = text22.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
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
						" / ",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Zombified", "Interface"),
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
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						" / ",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Zombified", "Interface")
					});
				}
				goto IL_4327;
			case "Cop":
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
					Text text25 = this.questDescription;
					string text9 = text25.text;
					text25.text = string.Concat(new object[]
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
					Text text26 = this.questDescription;
					string text9 = text26.text;
					text26.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/10 ",
						this.gc.nameDB.GetName("CopPoints", "Interface")
					});
				}
				goto IL_4327;
			}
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
					Text text27 = this.questDescription;
					string text9 = text27.text;
					text27.text = string.Concat(new object[]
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
					Text text28 = this.questDescription;
					string text9 = text28.text;
					text28.text = string.Concat(new object[]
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
				goto IL_4327;
			}
			case "Bouncer":
			{
				int num2;
				int num3;
				if (flag)
				{
					num2 = 10;
					num3 = 2;
				}
				else
				{
					num2 = 15;
					num3 = 3;
				}
				this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "StatsKilled", true, true);
				this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "StatsKilled", true, true);
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text29 = this.questDescription;
					string text9 = text29.text;
					text29.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						" ",
						this.gc.nameDB.GetName("StatsKilled", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text30 = this.questDescription;
					string text9 = text30.text;
					text30.text = string.Concat(new object[]
					{
						text9,
						"<color=red>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						" ",
						this.gc.nameDB.GetName("StatsKilled", "Interface"),
						"</color>"
					});
				}
				goto IL_4327;
			}
			case "Businessman":
				if (this.agent.agentName == "Custom" && !this.agent.statusEffects.hasTrait("Addict"))
				{
					this.DisplayBasicRunMessageIgnoreFloor();
					this.DisplayBasicThemeMessageIgnoreFloor();
					Text text31 = this.questDescription;
					string text9 = text31.text;
					text31.text = string.Concat(new string[]
					{
						text9,
						"<color=red>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("QuestFailed", "Interface"),
						"</color>"
					});
				}
				else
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
					this.DisplayCounterRunMessage(bigQuestObjectCount, num2, "Withdrawals", true, true);
					this.DisplayCounterThemeMessage(bigQuestObjectCount, num3, "Withdrawals", true, true);
					if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text32 = this.questDescription;
						string text9 = text32.text;
						text32.text = string.Concat(new object[]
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
						Text text33 = this.questDescription;
						string text9 = text33.text;
						text33.text = string.Concat(new object[]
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
				}
				goto IL_4327;
			case "Firefighter":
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
						"/3 ",
						this.gc.nameDB.GetName("ObjectsBurnt", "Interface"),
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
						"<color=red>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/3 ",
						this.gc.nameDB.GetName("ObjectsBurnt", "Interface"),
						"</color>"
					});
				}
				goto IL_4327;
			}
			case "ShapeShifter":
				if (bigQuestObjectCountTotal == 255)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text36 = this.questDescription;
					string text9 = text36.text;
					text36.text = string.Concat(new string[]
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
						Text text37 = this.questDescription;
						text37.text = text37.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text38 = this.questDescription;
						string text9 = text38.text;
						text38.text = string.Concat(new string[]
						{
							text9,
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
					}
					else if (this.agent.oma.bigQuestTarget1 == string.Empty)
					{
						Text text39 = this.questDescription;
						string text9 = text39.text;
						text39.text = string.Concat(new string[]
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
						Text text40 = this.questDescription;
						string text9 = text40.text;
						text40.text = string.Concat(new string[]
						{
							text9,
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
					}
				}
				goto IL_4327;
			case "Hacker":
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
					text42.text = string.Concat(new string[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("InstalledMalware", "Interface"),
						"</color>"
					});
				}
				else if (bigQuestObjectCountTotal == 255)
				{
					Text text43 = this.questDescription;
					string text9 = text43.text;
					text43.text = string.Concat(new string[]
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
					Text text44 = this.questDescription;
					text44.text = text44.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("InstallMalware", "Interface");
				}
				goto IL_4327;
			case "Werewolf":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text45 = this.questDescription;
					string text9 = text45.text;
					text45.text = string.Concat(new object[]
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
					Text text46 = this.questDescription;
					string text9 = text46.text;
					text46.text = string.Concat(new object[]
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
				goto IL_4327;
			case "Demolitionist":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text47 = this.questDescription;
					string text9 = text47.text;
					text47.text = string.Concat(new object[]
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
					Text text48 = this.questDescription;
					string text9 = text48.text;
					text48.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Destroyed", "Interface"),
						string.Empty
					});
				}
				goto IL_4327;
			case "Bartender":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text49 = this.questDescription;
					string text9 = text49.text;
					text49.text = string.Concat(new object[]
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
					Text text50 = this.questDescription;
					string text9 = text50.text;
					text50.text = string.Concat(new object[]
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
				goto IL_4327;
			case "Gorilla":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text51 = this.questDescription;
					text51.text = text51.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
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
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Freed", "Interface"),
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
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Freed", "Interface")
					});
				}
				goto IL_4327;
			case "Thief":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text54 = this.questDescription;
					text54.text = text54.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text55 = this.questDescription;
					string text9 = text55.text;
					text55.text = string.Concat(new object[]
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
					Text text56 = this.questDescription;
					string text9 = text56.text;
					text56.text = string.Concat(new object[]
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
				goto IL_4327;
			case "Wrestler":
				if (bigQuestObjectCountTotal == 255)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text57 = this.questDescription;
					string text9 = text57.text;
					text57.text = string.Concat(new string[]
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
						Text text58 = this.questDescription;
						text58.text = text58.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text59 = this.questDescription;
						string text9 = text59.text;
						text59.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Defeat", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
							"</color>"
						});
					}
					else if (this.agent.oma.bigQuestTarget1 == string.Empty)
					{
						Text text60 = this.questDescription;
						string text9 = text60.text;
						text60.text = string.Concat(new string[]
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
						Text text61 = this.questDescription;
						string text9 = text61.text;
						text61.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Defeat", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
							"</color> "
						});
					}
				}
				goto IL_4327;
			case "Athlete":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text62 = this.questDescription;
					text62.text = text62.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text63 = this.questDescription;
					string text9 = text63.text;
					text63.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("Destroy", "Interface"),
						" ",
						this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Object"),
						" ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						"\n</color>"
					});
				}
				else
				{
					Text text64 = this.questDescription;
					string text9 = text64.text;
					text64.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						this.gc.nameDB.GetName("Destroy", "Interface"),
						" <color=yellow>",
						this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Object"),
						"</color> ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						"\n"
					});
				}
				goto IL_4327;
			case "Comedian":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					if (bigQuestObjectCountTotal == 0)
					{
						Text text65 = this.questDescription;
						text65.text = text65.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else
					{
						Text text66 = this.questDescription;
						string text9 = text66.text;
						text66.text = string.Concat(new object[]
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
				}
				else
				{
					Text text67 = this.questDescription;
					string text9 = text67.text;
					text67.text = string.Concat(new object[]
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
				goto IL_4327;
			case "Slavemaster":
				if (bigQuestObjectCountTotal == 255)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text68 = this.questDescription;
					string text9 = text68.text;
					text68.text = string.Concat(new string[]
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
						Text text69 = this.questDescription;
						string text9 = text69.text;
						text69.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Enslaved", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
							"</color>"
						});
					}
					else if (this.agent.oma.bigQuestTarget1 == string.Empty)
					{
						Text text70 = this.questDescription;
						string text9 = text70.text;
						text70.text = string.Concat(new string[]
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
						Text text71 = this.questDescription;
						string text9 = text71.text;
						text71.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Enslave", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
							"</color> ",
							this.gc.nameDB.GetName("EnslaveBringEntrance", "Interface")
						});
					}
				}
				goto IL_4327;
			case "Soldier":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text72 = this.questDescription;
					text72.text = text72.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text73 = this.questDescription;
					string text9 = text73.text;
					text73.text = string.Concat(new object[]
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
					Text text74 = this.questDescription;
					string text9 = text74.text;
					text74.text = string.Concat(new object[]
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
				goto IL_4327;
			case "Alien":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text75 = this.questDescription;
					text75.text = text75.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text76 = this.questDescription;
					string text9 = text76.text;
					text76.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("PartsCollected", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text77 = this.questDescription;
					string text9 = text77.text;
					text77.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("PartsCollected", "Interface")
					});
				}
				goto IL_4327;
			case "RobotPlayer":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text78 = this.questDescription;
					text78.text = text78.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text79 = this.questDescription;
					string text9 = text79.text;
					text79.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Deactivated", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text80 = this.questDescription;
					string text9 = text80.text;
					text80.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("Deactivated", "Interface")
					});
				}
				goto IL_4327;
			case "Vampire":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (this.gc.challenges.Contains("ManyWerewolf"))
				{
					if (bigQuestObjectCountTotal == 0)
					{
						Text text81 = this.questDescription;
						text81.text = text81.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text82 = this.questDescription;
						string text9 = text82.text;
						text82.text = string.Concat(new object[]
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
						Text text83 = this.questDescription;
						string text9 = text83.text;
						text83.text = string.Concat(new object[]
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
					Text text84 = this.questDescription;
					text84.text = text84.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text85 = this.questDescription;
					string text9 = text85.text;
					text85.text = string.Concat(new string[]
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
					Text text86 = this.questDescription;
					text86.text = text86.text + this.gc.nameDB.GetName("Floor", "Interface") + ": " + this.gc.nameDB.GetName("KillWerewolf", "Interface");
				}
				goto IL_4327;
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
					Text text87 = this.questDescription;
					string text9 = text87.text;
					text87.text = string.Concat(new object[]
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
					Text text88 = this.questDescription;
					string text9 = text88.text;
					text88.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": $",
						bigQuestObjectCount,
						"/$50"
					});
				}
				goto IL_4327;
			}
			case "Mafia":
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
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text89 = this.questDescription;
					string text9 = text89.text;
					text89.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("ShakenDown", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text90 = this.questDescription;
					string text9 = text90.text;
					text90.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/",
						bigQuestObjectCountTotal,
						" ",
						this.gc.nameDB.GetName("ShakenDown", "Interface")
					});
				}
				goto IL_4327;
			}
			case "Courier":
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
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text91 = this.questDescription;
					string text9 = text91.text;
					text91.text = string.Concat(new object[]
					{
						text9,
						"<color=lime>",
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/4 ",
						this.gc.nameDB.GetName("Delivered", "Interface"),
						"</color>"
					});
				}
				else
				{
					Text text92 = this.questDescription;
					string text9 = text92.text;
					text92.text = string.Concat(new object[]
					{
						text9,
						this.gc.nameDB.GetName("Floor", "Interface"),
						": ",
						bigQuestObjectCount,
						"/4 ",
						this.gc.nameDB.GetName("Delivered", "Interface")
					});
				}
				goto IL_4327;
			}
			case "Cannibal":
				if (bigQuestObjectCountTotal == 255)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text93 = this.questDescription;
					string text9 = text93.text;
					text93.text = string.Concat(new string[]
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
						Text text94 = this.questDescription;
						text94.text = text94.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text95 = this.questDescription;
						string text9 = text95.text;
						text95.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("CannibalEat", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
							"</color>"
						});
					}
					else
					{
						Text text96 = this.questDescription;
						string text9 = text96.text;
						text96.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("CannibalEat", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Agent"),
							"</color> "
						});
					}
				}
				goto IL_4327;
			case "Shopkeeper":
				if (bigQuestObjectCountTotal == 255)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text97 = this.questDescription;
					string text9 = text97.text;
					text97.text = string.Concat(new string[]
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
						Text text98 = this.questDescription;
						string text9 = text98.text;
						text98.text = string.Concat(new string[]
						{
							text9,
							"<color=lime>",
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Sell", "Interface"),
							" ",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Item"),
							"</color>"
						});
					}
					else if (this.agent.oma.bigQuestTarget1 == string.Empty)
					{
						Text text99 = this.questDescription;
						string text9 = text99.text;
						text99.text = string.Concat(new string[]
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
						Text text100 = this.questDescription;
						string text9 = text100.text;
						text100.text = string.Concat(new string[]
						{
							text9,
							this.gc.nameDB.GetName("Floor", "Interface"),
							": ",
							this.gc.nameDB.GetName("Sell", "Interface"),
							" <color=yellow>",
							this.gc.nameDB.GetName(this.agent.oma.bigQuestTarget1, "Item"),
							"</color> "
						});
					}
				}
				goto IL_4327;
			case "Assassin":
				this.DisplayBasicRunMessage();
				this.DisplayBasicThemeMessage();
				if (bigQuestObjectCountTotal == 0)
				{
					Text text101 = this.questDescription;
					text101.text = text101.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
				}
				else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					Text text102 = this.questDescription;
					string text9 = text102.text;
					text102.text = string.Concat(new object[]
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
					Text text103 = this.questDescription;
					string text9 = text103.text;
					text103.text = string.Concat(new object[]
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
				goto IL_4327;
			case "Scientist":
				if (bigQuestObjectCountTotal == 255)
				{
					this.DisplayRunFail();
					this.DisplayThemeFail();
					Text text104 = this.questDescription;
					string text9 = text104.text;
					text104.text = string.Concat(new string[]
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
						Text text105 = this.questDescription;
						text105.text = text105.text + "<color=lime>" + this.gc.nameDB.GetName("FloorClear2", "Interface") + "</color>";
					}
					else if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
					{
						Text text106 = this.questDescription;
						string text9 = text106.text;
						text106.text = string.Concat(new string[]
						{
							text9,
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
					}
					else if (this.agent.oma.bigQuestTarget1 == string.Empty)
					{
						Text text107 = this.questDescription;
						string text9 = text107.text;
						text107.text = string.Concat(new string[]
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
						Text text108 = this.questDescription;
						string text9 = text108.text;
						text108.text = string.Concat(new string[]
						{
							text9,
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
					}
				}
				goto IL_4327;
			}
			this.questTitle.gameObject.SetActive(true);
			this.questTitle.text = string.Empty;
			this.questDescription.text = string.Empty;
			Debug.Log(string.Concat(new object[]
			{
				"ComingSoon? ",
				this.agent,
				" - ",
				this.agent.bigQuest
			}));
			IL_4327:;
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
			else if (this.agent.oma.bigQuestObjectCountTotal == 255)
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
		else if (this.agent.oma.bigQuestObjectCountTotal == 255)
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
