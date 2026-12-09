using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StatsScreen : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	private GameController gc;

	private Transform tr;

	public Agent agent;

	public Canvas canvas;

	public bool hasCanvas;

	public Text top;

	public Text killed;

	public Text knockedOut;

	public Text indirectlyKilled;

	public Text innocentsKilled;

	public Text angered;

	public Text damageTaken;

	public Text timeTaken;

	public Text destruction;

	public Text stoleItems;

	public Text floorNum;

	public Text totalDeaths;

	public Text deathMethod;

	public Text deathKiller;

	public Text electionScoreFloor;

	public Text electionScoreMain;

	public Text instructionText;

	public bool dontChangeStats;

	public bool gavePoints;

	public bool gaveHighScore;

	public bool firstTimeNormal;

	public bool firstTimeDeath;

	public float timeToNextStep;

	public bool dontGiveBonuses;

	public int currentLevelElectionScore;

	public Image backgroundImage;

	public Image panelEdges;

	public Scrollbar myScrollbar;

	public ScrollRect scrollRect;

	private RectTransform ContentRef;

	private RectTransform TransRef;

	private GameObject instructionTextFourPlayer;

	private Text instructionText1FourPlayer;

	private Image instructionTextImage1FourPlayer;

	public int previousKilled;

	public int previousKnockedOut;

	public int previousIndirectlyKilled;

	public int previousInnocentsKilled;

	public int previousAngered;

	public int previousDamageTaken;

	public float previousTimeTaken;

	public int previousDestruction;

	public int previousStoleItems;

	public int previousTotalDeaths;

	public bool wasShowingStats;

	public bool didSetNormalVals;

	public bool didSetFourPlayerVals;

	private float MinScroll = 177f;

	private float MaxScroll;

	private float ScrollSpeed;

	private Vector2 instructionTextOP;

	private Vector2 backgroundImageOS;

	private Vector2 backgroundImageOP;

	private Vector2 panelEdgesOS;

	private Vector2 panelEdgesOP;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.top = this.tr.Find("StatTop").GetComponent<Text>();
		this.canvas = base.GetComponent<Canvas>();
		this.killed = this.tr.Find("StatKilled").GetComponent<Text>();
		this.knockedOut = this.tr.Find("StatKnockedOut").GetComponent<Text>();
		this.innocentsKilled = this.tr.Find("StatInnocentsKilled").GetComponent<Text>();
		this.angered = this.tr.Find("StatAngered").GetComponent<Text>();
		this.damageTaken = this.tr.Find("StatDamageTaken").GetComponent<Text>();
		this.timeTaken = this.tr.Find("StatTimeTaken").GetComponent<Text>();
		this.destruction = this.tr.Find("StatDestruction").GetComponent<Text>();
		this.stoleItems = this.tr.Find("StatStoleItems").GetComponent<Text>();
		this.floorNum = this.tr.Find("StatFloorNum").GetComponent<Text>();
		this.totalDeaths = this.tr.Find("StatTotalDeaths").GetComponent<Text>();
		this.deathMethod = this.tr.Find("StatDeathMethod").GetComponent<Text>();
		this.deathKiller = this.tr.Find("StatDeathKiller").GetComponent<Text>();
		this.electionScoreFloor = this.tr.Find("StatElectionScoreFloor").GetComponent<Text>();
		this.electionScoreMain = this.tr.Find("StatElectionScoreMain").GetComponent<Text>();
		this.instructionText = this.tr.Find("InstructionText").GetComponent<Text>();
		this.backgroundImage = this.tr.Find("Image").GetComponent<Image>();
		this.panelEdges = this.tr.Find("PanelEdges").GetComponent<Image>();
		this.myScrollbar = base.transform.Find("ScrollbarStatsScreen").GetComponent<Scrollbar>();
		this.scrollRect = base.transform.Find("ScrollViewStatsScreen").GetComponent<ScrollRect>();
		this.firstTimeNormal = true;
		this.firstTimeDeath = true;
		this.instructionTextOP = this.instructionText.rectTransform.localPosition;
		this.backgroundImageOP = this.backgroundImage.GetComponent<RectTransform>().localPosition;
		this.panelEdgesOP = this.panelEdges.GetComponent<RectTransform>().localPosition;
		this.backgroundImageOS = this.backgroundImage.GetComponent<RectTransform>().sizeDelta;
		this.panelEdgesOS = this.panelEdges.GetComponent<RectTransform>().sizeDelta;
	}

	private void Start()
	{
		this.SetFourPlayerVals();
		if (this.gc.changeFont)
		{
			Text[] componentsInChildren = this.tr.GetComponentsInChildren<Text>(true);
			foreach (Text text in componentsInChildren)
			{
				this.gc.SetFont(text);
			}
		}
	}

	public void SetNormalVals()
	{
		if (!this.gc.fourPlayerMode && !this.didSetNormalVals)
		{
			this.didSetNormalVals = true;
			this.didSetFourPlayerVals = false;
			this.top.text = string.Empty;
			this.killed.text = string.Empty;
			this.knockedOut.text = string.Empty;
			this.innocentsKilled.text = string.Empty;
			this.angered.text = string.Empty;
			this.damageTaken.text = string.Empty;
			this.timeTaken.text = string.Empty;
			this.destruction.text = string.Empty;
			this.stoleItems.text = string.Empty;
			this.floorNum.text = string.Empty;
			this.totalDeaths.text = string.Empty;
			this.deathMethod.text = string.Empty;
			this.deathKiller.text = string.Empty;
			this.electionScoreFloor.text = string.Empty;
			this.electionScoreMain.text = string.Empty;
			this.myScrollbar.gameObject.SetActive(false);
			this.scrollRect.gameObject.SetActive(false);
			this.myScrollbar.enabled = false;
			this.top = this.tr.Find("StatTop").GetComponent<Text>();
			this.canvas = base.GetComponent<Canvas>();
			this.killed = this.tr.Find("StatKilled").GetComponent<Text>();
			this.knockedOut = this.tr.Find("StatKnockedOut").GetComponent<Text>();
			this.innocentsKilled = this.tr.Find("StatInnocentsKilled").GetComponent<Text>();
			this.angered = this.tr.Find("StatAngered").GetComponent<Text>();
			this.damageTaken = this.tr.Find("StatDamageTaken").GetComponent<Text>();
			this.timeTaken = this.tr.Find("StatTimeTaken").GetComponent<Text>();
			this.destruction = this.tr.Find("StatDestruction").GetComponent<Text>();
			this.stoleItems = this.tr.Find("StatStoleItems").GetComponent<Text>();
			this.floorNum = this.tr.Find("StatFloorNum").GetComponent<Text>();
			this.totalDeaths = this.tr.Find("StatTotalDeaths").GetComponent<Text>();
			this.deathMethod = this.tr.Find("StatDeathMethod").GetComponent<Text>();
			this.deathKiller = this.tr.Find("StatDeathKiller").GetComponent<Text>();
			this.electionScoreFloor = this.tr.Find("StatElectionScoreFloor").GetComponent<Text>();
			this.electionScoreMain = this.tr.Find("StatElectionScoreMain").GetComponent<Text>();
			this.backgroundImage.GetComponent<RectTransform>().sizeDelta = this.backgroundImageOS;
			this.panelEdges.GetComponent<RectTransform>().sizeDelta = this.panelEdgesOS;
			this.backgroundImage.GetComponent<RectTransform>().localPosition = this.backgroundImageOP;
			this.panelEdges.GetComponent<RectTransform>().localPosition = this.panelEdgesOP;
			this.instructionText.rectTransform.localPosition = this.instructionTextOP;
		}
	}

	public void SetFourPlayerVals()
	{
		if (this.gc.fourPlayerMode && !this.didSetFourPlayerVals)
		{
			this.didSetNormalVals = false;
			this.didSetFourPlayerVals = true;
			this.myScrollbar.gameObject.SetActive(true);
			this.scrollRect.gameObject.SetActive(true);
			Transform transform = this.tr.Find("ScrollViewStatsScreen").transform.Find("Content").transform;
			this.ContentRef = transform.GetComponent<RectTransform>();
			this.TransRef = this.myScrollbar.GetComponent<RectTransform>();
			this.ScrollSpeed = 100f;
			this.top.text = string.Empty;
			this.killed.text = string.Empty;
			this.knockedOut.text = string.Empty;
			this.innocentsKilled.text = string.Empty;
			this.angered.text = string.Empty;
			this.damageTaken.text = string.Empty;
			this.timeTaken.text = string.Empty;
			this.destruction.text = string.Empty;
			this.stoleItems.text = string.Empty;
			this.floorNum.text = string.Empty;
			this.totalDeaths.text = string.Empty;
			this.deathMethod.text = string.Empty;
			this.deathKiller.text = string.Empty;
			this.electionScoreFloor.text = string.Empty;
			this.electionScoreMain.text = string.Empty;
			this.top = transform.transform.Find("StatTop").GetComponent<Text>();
			this.killed = transform.transform.Find("StatKilled").GetComponent<Text>();
			this.knockedOut = transform.transform.Find("StatKnockedOut").GetComponent<Text>();
			this.innocentsKilled = transform.transform.Find("StatInnocentsKilled").GetComponent<Text>();
			this.angered = transform.transform.Find("StatAngered").GetComponent<Text>();
			this.damageTaken = transform.transform.Find("StatDamageTaken").GetComponent<Text>();
			this.timeTaken = transform.transform.Find("StatTimeTaken").GetComponent<Text>();
			this.destruction = transform.transform.Find("StatDestruction").GetComponent<Text>();
			this.stoleItems = transform.transform.Find("StatStoleItems").GetComponent<Text>();
			this.floorNum = transform.transform.Find("StatFloorNum").GetComponent<Text>();
			this.totalDeaths = transform.transform.Find("StatTotalDeaths").GetComponent<Text>();
			this.deathMethod = transform.transform.Find("StatDeathMethod").GetComponent<Text>();
			this.deathKiller = transform.transform.Find("StatDeathKiller").GetComponent<Text>();
			this.electionScoreFloor = transform.transform.Find("StatElectionScoreFloor").GetComponent<Text>();
			this.electionScoreMain = transform.transform.Find("StatElectionScoreMain").GetComponent<Text>();
			this.backgroundImage.GetComponent<RectTransform>().sizeDelta = new Vector2(376f, 432f);
			this.panelEdges.GetComponent<RectTransform>().sizeDelta = new Vector2(376f, 432f);
			this.backgroundImage.GetComponent<RectTransform>().localPosition = new Vector2(10f, 186f);
			this.panelEdges.GetComponent<RectTransform>().localPosition = new Vector2(10f, 186f);
			this.instructionText.rectTransform.localPosition = new Vector2(this.instructionTextOP.x, -80f);
		}
	}

	public void RevertValues()
	{
		this.firstTimeNormal = true;
		this.firstTimeDeath = true;
		this.dontChangeStats = false;
		this.gavePoints = false;
		this.gaveHighScore = false;
		this.timeToNextStep = 0f;
		this.dontGiveBonuses = false;
		this.previousKilled = 0;
		this.previousKnockedOut = 0;
		this.previousIndirectlyKilled = 0;
		this.previousInnocentsKilled = 0;
		this.previousAngered = 0;
		this.previousDamageTaken = 0;
		this.previousTimeTaken = 0f;
		this.previousDestruction = 0;
		this.previousStoleItems = 0;
		this.previousTotalDeaths = 0;
		this.wasShowingStats = false;
		this.instructionText.gameObject.SetActive(true);
		this.currentLevelElectionScore = 0;
	}

	public void DoStatsScreenUnlocks(int agentNum)
	{
		bool flag = this.gc.challenges.Contains("QuickGame");
		bool flag2 = false;
		bool flag3 = false;
		if (this.gc.quests.CanHaveBigQuest(this.agent))
		{
			if (this.gc.quests.BigQuestBasedOnTotal(this.agent))
			{
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent) && this.agent.health > 0f && (!(this.agent.bigQuest == "Firefighter") || this.agent.needArsonist > 1))
				{
					this.agent.skillPoints.AddPoints("BigQuestBonusFloor");
				}
				if (((!flag && (this.gc.sessionDataBig.curLevel == 3 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 9 || this.gc.sessionDataBig.curLevel == 12 || this.gc.sessionDataBig.curLevel == 15)) || (flag && (this.gc.sessionDataBig.curLevel == 2 || this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 10))) && this.gc.quests.CheckIfBigQuestCompleteTheme(this.agent, false))
				{
					flag2 = true;
				}
				if (((!flag && this.gc.sessionDataBig.curLevel == 15) || (flag && this.gc.sessionDataBig.curLevel == 10)) && this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false) && !this.gc.challenges.Contains("Endless"))
				{
					flag3 = true;
				}
			}
			else if (this.agent.oma.bigQuestObjectCountTotal != 0)
			{
				if (this.gc.quests.CheckIfBigQuestCompleteFloor(this.agent))
				{
					if (this.agent.health > 0f)
					{
						this.agent.skillPoints.AddPoints("BigQuestBonusFloor");
					}
					if (this.gc.quests.CheckIfBigQuestCompleteTheme(this.agent, false))
					{
						flag2 = true;
					}
					if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false) && !this.gc.challenges.Contains("Endless"))
					{
						flag3 = true;
					}
				}
				else
				{
					if (this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] != "QuestWaitForNextGame" && this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] != "QuestStartFromBeginning")
					{
						this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] = "QuestFailed";
					}
					if (this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] != "QuestWaitForNextArea")
					{
						this.gc.sessionData.bigQuestStatusTheme[this.agent.isPlayer - 1] = "QuestFailed";
					}
				}
			}
			else if (this.gc.quests.CheckIfBigQuestCompleteTheme(this.agent, false))
			{
				flag2 = true;
				if (this.gc.quests.CheckIfBigQuestCompleteRun(this.agent, false) && !this.gc.challenges.Contains("Endless"))
				{
					flag3 = true;
				}
			}
			if (flag2 && this.agent.health > 0f)
			{
				switch (this.gc.levelTheme)
				{
				case 0:
					this.agent.skillPoints.AddPoints("BigQuestBonusSlums");
					break;
				case 1:
					this.agent.skillPoints.AddPoints("BigQuestBonusIndustrial");
					break;
				case 2:
					this.agent.skillPoints.AddPoints("BigQuestBonusPark");
					break;
				case 3:
					this.agent.skillPoints.AddPoints("BigQuestBonusDowntown");
					break;
				case 4:
					this.agent.skillPoints.AddPoints("BigQuestBonusUptown");
					break;
				}
			}
			if (this.gc.sessionData.bigQuestCountGame != null)
			{
				this.gc.sessionData.bigQuestCountGame[this.agent.isPlayer - 1] += this.agent.oma.bigQuestObjectCount;
				this.gc.sessionData.bigQuestCountTheme[this.agent.isPlayer - 1] += this.agent.oma.bigQuestObjectCount;
			}
			if (flag3)
			{
				this.agent.finishedBigQuestRun = true;
				this.gc.sessionData.bigQuestStatusGame[this.agent.isPlayer - 1] = "QuestCompleted";
				if (!this.gc.customCampaign)
				{
					if (!this.gc.challenges.Contains("Sandbox") && !this.gc.unlocks.CharactersExceed())
					{
						this.gc.unlocks.DoUnlock(this.agent.bigQuest + "_BQ", "BigQuest");
						this.gc.unlocks.DoUnlock("CompleteAnyBigQuest", "Extra");
						base.StartCoroutine(this.gc.mainGUI.questNotification.Unlock("BigQuest", this.agent.bigQuest + "_BQ", this.agent));
					}
					this.agent.oma.superSpecialAbility = true;
					if (!this.gc.serverPlayer)
					{
						this.agent.objectMult.CallCmdBecomeSuperSpecial();
					}
					if (this.agent.agentName == "Cop")
					{
						this.agent.agentName = "Cop2";
						this.agent.inventory.defaultArmorHead.invItemName = "Cop2Hat";
					}
					else if (this.agent.agentName == "Guard")
					{
						this.agent.agentName = "Guard2";
					}
					else if (this.agent.agentName == "Hobo")
					{
						this.agent.agentName = "UpperCruster";
					}
					this.gc.sessionData.agentsCompletedBigQuest.Add(this.agent.isPlayer);
					if (this.agent.health > 0f)
					{
						this.agent.skillPoints.AddPoints("BigQuestBonusGame");
					}
				}
			}
		}
		if (this.agent.health > 0f)
		{
			bool flag4 = false;
			bool flag5 = false;
			if (!this.gc.stats.gunsUsed[agentNum])
			{
				this.agent.skillPoints.AddPoints("NoGuns");
			}
			if (!this.gc.stats.meleeUsed[agentNum] && !this.gc.stats.gunsUsed[agentNum])
			{
				this.agent.skillPoints.AddPoints("OnlyFists");
				flag5 = true;
			}
			if (this.gc.stats.destruction[agentNum] >= 30)
			{
				this.agent.skillPoints.AddPoints("Destruction");
			}
			if (this.gc.stats.destruction[agentNum] == 0)
			{
				this.agent.skillPoints.AddPoints("NoDestruction");
			}
			if (this.gc.stats.stoleItems[agentNum] >= 15)
			{
				this.agent.skillPoints.AddPoints("StoleLots");
			}
			if (this.gc.stats.angered[agentNum] == 0)
			{
				this.agent.skillPoints.AddPoints("NoAngerLevel");
			}
			if (this.gc.stats.killed[agentNum] == 0 && this.gc.stats.indirectlyKilled[agentNum] == 0)
			{
				this.agent.skillPoints.AddPoints("NoKillLevel");
				flag4 = true;
			}
			if (this.gc.stats.killed[agentNum] >= 20)
			{
				this.agent.skillPoints.AddPoints("Massacre");
			}
			if (this.gc.stats.knockedOut[agentNum] >= 20)
			{
				this.agent.skillPoints.AddPoints("ManySleeping");
			}
			if (this.gc.stats.damageTaken[agentNum] == 0)
			{
				this.agent.skillPoints.AddPoints("NoDamageTaken");
			}
			if (this.gc.stats.timeTaken[agentNum] < 120f)
			{
				this.agent.skillPoints.AddPoints("TimeBonus");
			}
			this.gc.unlocks.DoUnlock("CompleteAnyLevel", "Extra");
			if (!this.gc.challenges.Contains("NoSlums") && !this.gc.challenges.Contains("NoIndustrial") && !this.gc.challenges.Contains("NoPark") && !this.gc.challenges.Contains("NoDowntown") && !this.gc.challenges.Contains("NoUptown") && !this.gc.challenges.Contains("RandomLevelThemes") && !this.gc.challenges.Contains("QuickGame"))
			{
				if (this.gc.sessionDataBig.curLevelEndless == 3)
				{
					this.gc.unlocks.DoUnlock("CompleteLevel1", "Extra");
					this.gc.unlocks.DoUnlock("NoSlums", "Challenge");
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 6)
				{
					this.gc.unlocks.DoUnlock("CompleteLevel2", "Extra");
					this.gc.unlocks.DoUnlock("NoIndustrial", "Challenge");
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 9)
				{
					this.gc.unlocks.DoUnlock("CompleteLevel3", "Extra");
					this.gc.unlocks.DoUnlock("NoPark", "Challenge");
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 12)
				{
					this.gc.unlocks.DoUnlock("CompleteLevel4", "Extra");
					this.gc.unlocks.DoUnlock("NoDowntown", "Challenge");
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 11)
				{
					this.gc.unlocks.DoUnlock("MixedUpLevels", "Challenge");
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 13)
				{
					this.gc.unlocks.DoUnlock("QuickGame", "Challenge");
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 14)
				{
					this.gc.unlocks.DoUnlock("RandomLevelThemes", "Challenge");
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 15)
				{
					this.gc.unlocks.DoUnlock("CompleteLevel5", "Extra");
					this.gc.unlocks.DoUnlock("NoUptown", "Challenge");
				}
			}
			if (flag4 && this.gc.stats.hostiled[agentNum] == 0)
			{
				this.gc.unlocks.DoUnlock("Assassin", "Agent");
			}
			if (this.gc.stats.destruction[agentNum] >= 75)
			{
				this.gc.unlocks.DoUnlock("Athlete", "Agent");
			}
			if (this.gc.stats.killed[agentNum] >= 20)
			{
				this.gc.unlocks.DoUnlock("Cannibal", "Agent");
			}
			if (this.agent.agentName != "Custom")
			{
				this.gc.unlocks.DoUnlockProgress("ShapeShifter", "Agent", this.agent.agentName);
			}
			if (!this.gc.sessionData.charactersExceed)
			{
				string text = this.agent.agentName;
				if (text == "Custom")
				{
					text = this.agent.agentRealName;
				}
				if (!this.gc.challenges.Contains("NoSlums") && !this.gc.challenges.Contains("NoIndustrial") && !this.gc.challenges.Contains("NoPark") && !this.gc.challenges.Contains("NoDowntown") && !this.gc.challenges.Contains("NoUptown") && !this.gc.challenges.Contains("RandomLevelThemes"))
				{
					if (this.gc.sessionDataBig.curLevelEndless == 3 && !flag)
					{
						this.gc.unlocks.DoUnlockProgress("Floor2", "Floor", text);
					}
					else if (this.gc.sessionDataBig.curLevelEndless == 6 && !flag)
					{
						this.gc.unlocks.DoUnlockProgress("Floor3", "Floor", text);
					}
					else if (this.gc.sessionDataBig.curLevelEndless == 9 && !flag)
					{
						this.gc.unlocks.DoUnlockProgress("Floor4", "Floor", text);
					}
					else if (this.gc.sessionDataBig.curLevelEndless == 12 && !flag)
					{
						this.gc.unlocks.DoUnlockProgress("Floor5", "Floor", text);
					}
				}
			}
			if (this.gc.sessionDataBig.curLevelEndless == 15 && !flag && this.gc.challenges.Contains("TimeLimit"))
			{
				this.gc.unlocks.DoUnlock("TimeLimit2", "Challenge");
			}
			if (this.gc.challenges.Contains("TimeLimit"))
			{
				this.gc.unlocks.DoUnlock("TimeLimitQuestsGiveMoreTime", "Challenge");
			}
			if (flag5)
			{
				if (this.gc.sessionDataBig.curLevelEndless >= 1 && this.gc.sessionDataBig.curLevelEndless <= 3 && !flag)
				{
					this.gc.sessionData.usedOnlyFists[this.agent.isPlayer]++;
					if (this.gc.sessionData.usedOnlyFists[this.agent.isPlayer] == 3)
					{
						this.gc.unlocks.DoUnlock("Wrestler", "Agent");
					}
				}
				if (this.gc.sessionDataBig.curLevelEndless == 3 && !flag)
				{
					this.gc.sessionData.usedOnlyFists[this.agent.isPlayer] = 0;
				}
			}
			if (this.agent.agentName == "Vampire" && this.gc.sessionDataBig.curLevelEndless == 3 && !flag)
			{
				this.gc.unlocks.DoUnlock("Zombie", "Agent");
			}
			foreach (Agent agent in this.gc.playerAgentList)
			{
				bool flag6 = true;
				if (agent.localPlayer)
				{
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent2 = this.gc.agentList[i];
						if (agent2.isPlayer == 0 && !agent2.dead && this.agent.employer == null && !this.agent.objectAgent && agent2.relationships.GetRel(agent) != "Hateful")
						{
							flag6 = false;
							break;
						}
					}
				}
				if (flag6)
				{
					this.gc.unlocks.DoUnlock("EveryoneHatesYou", "Challenge");
					break;
				}
			}
		}
		this.GetElectionScore(agentNum, true);
		if (this.currentLevelElectionScore > 0)
		{
			this.gc.sessionData.electionScore[this.agent.isPlayer]++;
			if (!this.gc.challenges.Contains("QuickGame") && this.gc.sessionData.electionScore[this.agent.isPlayer] > 15)
			{
				this.gc.sessionData.electionScore[this.agent.isPlayer] = 15;
			}
			else if (this.gc.challenges.Contains("QuickGame") && this.gc.sessionData.electionScore[this.agent.isPlayer] > 10)
			{
				this.gc.sessionData.electionScore[this.agent.isPlayer] = 10;
			}
			this.agent.skillPoints.AddPoints("ElectabilityBonus");
		}
		else if (this.currentLevelElectionScore < 0)
		{
			try
			{
				this.gc.sessionData.electionScore[this.agent.isPlayer]--;
				if (!this.gc.challenges.Contains("QuickGame") && this.gc.sessionData.electionScore[this.agent.isPlayer] < -15)
				{
					this.gc.sessionData.electionScore[this.agent.isPlayer] = -15;
				}
				else if (this.gc.challenges.Contains("QuickGame") && this.gc.sessionData.electionScore[this.agent.isPlayer] < -10)
				{
					this.gc.sessionData.electionScore[this.agent.isPlayer] = -10;
				}
			}
			catch
			{
			}
		}
	}

	public void GetElectionScore(int agentNum, bool endOfLevel)
	{
		int num = -5;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		Agent agent = this.agent;
		if (this.agent.possessing)
		{
			if (this.agent.isPlayer == 1)
			{
				agent = this.gc.backupAgent1;
			}
			else if (this.agent.isPlayer == 2)
			{
				agent = this.gc.backupAgent2;
			}
			else if (this.agent.isPlayer == 3)
			{
				agent = this.gc.backupAgent3;
			}
			else if (this.agent.isPlayer == 4)
			{
				agent = this.gc.backupAgent4;
			}
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent2 = this.gc.agentList[i];
			if (agent2.isPlayer == 0 && !agent2.inhuman && agent2.prisoner == 0 && agent2.agentName != "ShapeShifter" && agent2.agentName != "Alien" && !agent2.ghost && !agent2.warZoneAgent && !agent2.objectAgent && agent2.npcFromPreviousLevel == 0)
			{
				Relationship relationship = agent2.relationships.GetRelationship(agent);
				relStatus relTypeCode = relationship.relTypeCode;
				relStatus initialRelTypeCode = relationship.initialRelTypeCode;
				int num15 = 0;
				if (!agent2.dead || agent2.reachedExit)
				{
					if (relTypeCode == relStatus.Friendly && initialRelTypeCode != relStatus.Friendly && !relationship.didCologne)
					{
						num15 = 1;
						num2++;
					}
					else if (relTypeCode == relStatus.Friendly && initialRelTypeCode == relStatus.Friendly)
					{
						if (num11 == 4)
						{
							num15 = 1;
							num5++;
							num11 = 0;
						}
						else
						{
							num11++;
						}
					}
					else if (relTypeCode == relStatus.Friendly && initialRelTypeCode != relStatus.Friendly && relationship.didCologne)
					{
						if (num12 == 6)
						{
							num15 = 1;
							num6++;
							num12 = 0;
						}
						else
						{
							num12++;
						}
					}
					else if (relTypeCode == relStatus.Loyal && initialRelTypeCode == relStatus.Loyal)
					{
						if (num13 == 3)
						{
							num15 = 1;
							num7++;
							num13 = 0;
						}
						else
						{
							num13++;
						}
					}
					else if (relTypeCode == relStatus.Aligned && initialRelTypeCode == relStatus.Aligned)
					{
						if (num14 == 2)
						{
							num15 = 1;
							num8++;
							num14 = 0;
						}
						else
						{
							num14++;
						}
					}
					else if ((relTypeCode == relStatus.Loyal || relTypeCode == relStatus.Aligned) && initialRelTypeCode != relStatus.Loyal && initialRelTypeCode != relStatus.Aligned)
					{
						num15 = 1;
						num2++;
					}
					else if ((relTypeCode == relStatus.Annoyed || relTypeCode == relStatus.Hostile) && initialRelTypeCode != relStatus.Annoyed && initialRelTypeCode != relStatus.Hostile)
					{
						num15 = -1;
						num3--;
					}
					if (num15 == 0 && agent2.agentName == this.agent.agentName && !this.agent.possessing)
					{
						if (agent2.agentName == "Zombie")
						{
							num15 = 1;
							num4++;
						}
						else if (num10 == 3)
						{
							num15 = 1;
							num4++;
							num10 = 0;
						}
						else
						{
							num10++;
						}
					}
					if (num15 == 0)
					{
						if (this.gc.multiplayerMode)
						{
							num15 += agent2.changeElectionPoints;
						}
						else if (this.agent.isPlayer == 1)
						{
							num15 += agent2.changeElectionPoints;
						}
						else if (this.agent.isPlayer == 2)
						{
							num15 += agent2.changeElectionPoints2;
						}
						else if (this.agent.isPlayer == 3)
						{
							num15 += agent2.changeElectionPoints3;
						}
						else if (this.agent.isPlayer == 4)
						{
							num15 += agent2.changeElectionPoints4;
						}
						num9 += num15;
					}
				}
				else if (agent2.dead && (initialRelTypeCode == relStatus.Annoyed || (initialRelTypeCode == relStatus.Hostile && !agent2.zombified && !agent2.oma.rioter)))
				{
					num15 = 1;
					num3++;
				}
				num += num15;
			}
		}
		int num16 = -this.gc.stats.destruction[agentNum] / 5;
		int num17 = -this.gc.stats.innocentsKilled[agentNum];
		if (this.agent.missionElectionBonus)
		{
		}
		if (this.agent.possessing)
		{
			num--;
		}
		this.currentLevelElectionScore = num;
		if (endOfLevel)
		{
			Debug.Log("Friend: " + num2);
			Debug.Log("Enemy: " + num3);
			Debug.Log("SameName: " + num4);
			Debug.Log("ChangedElection: " + num9);
			Debug.Log("Destruction: " + num16);
			Debug.Log("Innocents Killed: " + num17);
			Debug.Log("Election Score: " + num);
		}
	}

	public void ShowStats()
	{
		int isPlayer = this.agent.isPlayer;
		if (this.gc.fourPlayerMode)
		{
			if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
			{
				if (base.transform.parent.name == "MainGUI")
				{
					base.transform.localPosition = new Vector2(base.transform.localPosition.x, 120f);
				}
				else
				{
					base.transform.localPosition = new Vector2(base.transform.localPosition.x, 60f);
				}
			}
			else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
			{
				if (base.transform.parent.name == "MainGUI")
				{
					base.transform.localPosition = new Vector2(base.transform.localPosition.x, -404f);
				}
				else
				{
					base.transform.localPosition = new Vector2(base.transform.localPosition.x, 60f);
				}
			}
			if (this.gc.finishedLevel)
			{
				if (this.agent.isPlayer == 1 || this.agent.isPlayer == 3)
				{
					this.tr.localPosition = new Vector2(-720f, this.tr.localPosition.y);
				}
				else
				{
					this.tr.localPosition = new Vector2(694f, this.tr.localPosition.y);
				}
			}
			if (!this.wasShowingStats)
			{
				this.myScrollbar.value = 1f;
				if (this.agent.controllerTypeSpecific != "Keyboard")
				{
					this.instructionTextFourPlayer = base.transform.Find("InstructionTextFourPlayer").gameObject;
					this.instructionText1FourPlayer = base.transform.Find("InstructionTextFourPlayer").transform.Find("InstructionText1").GetComponent<Text>();
					this.instructionTextImage1FourPlayer = base.transform.Find("InstructionTextFourPlayer").transform.Find("InstructionTextImage1").GetComponent<Image>();
					this.instructionTextFourPlayer.SetActive(true);
					this.instructionText1FourPlayer.gameObject.SetActive(true);
					this.instructionTextImage1FourPlayer.gameObject.SetActive(true);
					this.instructionText1FourPlayer.text = this.gc.nameDB.GetName("CharacterSheetInstr", "Interface");
					if (base.transform.parent.name == "MainGUI")
					{
						this.instructionTextImage1FourPlayer.sprite = this.gc.playerControl.buttonAnalogL;
					}
					else
					{
						this.instructionTextImage1FourPlayer.sprite = this.gc.playerControl.buttonDPad;
					}
				}
			}
		}
		else if (this.myScrollbar != null)
		{
			this.myScrollbar.gameObject.SetActive(false);
			this.scrollRect.gameObject.SetActive(false);
			this.instructionTextFourPlayer = base.transform.Find("InstructionTextFourPlayer").gameObject;
			this.instructionText1FourPlayer = base.transform.Find("InstructionTextFourPlayer").transform.Find("InstructionText1").GetComponent<Text>();
			this.instructionTextImage1FourPlayer = base.transform.Find("InstructionTextFourPlayer").transform.Find("InstructionTextImage1").GetComponent<Image>();
			this.instructionTextFourPlayer.SetActive(false);
			this.instructionText1FourPlayer.gameObject.SetActive(false);
			this.instructionTextImage1FourPlayer.gameObject.SetActive(false);
		}
		string text = Mathf.Floor(this.gc.stats.timeTaken[isPlayer] / 60f).ToString("00");
		string text2 = Mathf.Floor(this.gc.stats.timeTaken[isPlayer] % 60f).ToString("00");
		string text3 = Mathf.Floor((this.gc.stats.timeTaken[isPlayer] + this.gc.sessionData.endStats[isPlayer].timeTaken) / 60f).ToString("00");
		string text4 = Mathf.Floor((this.gc.stats.timeTaken[isPlayer] + this.gc.sessionData.endStats[isPlayer].timeTaken) % 60f).ToString("00");
		if (this.gc.mainGUI.questNotification.deathSequenceBegan)
		{
			this.top.text = "<color=yellow>- " + this.gc.nameDB.GetName("StatsTop2", "Interface") + " - </color>";
			if (this.previousKilled != this.gc.stats.killed[isPlayer] || this.firstTimeDeath)
			{
				this.killed.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsKilled", "Interface"),
					": </color>",
					this.gc.stats.killed[isPlayer] + this.gc.sessionData.endStats[isPlayer].killed
				});
			}
			if (this.previousKnockedOut != this.gc.stats.knockedOut[isPlayer] || this.firstTimeDeath)
			{
				this.knockedOut.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsKnockedOut", "Interface"),
					": </color>",
					this.gc.stats.knockedOut[isPlayer] + this.gc.sessionData.endStats[isPlayer].knockedOut
				});
			}
			if (this.previousAngered != this.gc.stats.angered[isPlayer] || this.firstTimeDeath)
			{
				this.angered.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsAngered", "Interface"),
					": </color>",
					this.gc.stats.angered[isPlayer] + this.gc.sessionData.endStats[isPlayer].angered
				});
			}
			if (this.previousInnocentsKilled != this.gc.stats.innocentsKilled[isPlayer] || this.firstTimeDeath)
			{
				this.innocentsKilled.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsInnocentsKilled", "Interface"),
					": </color>",
					this.gc.stats.innocentsKilled[isPlayer] + this.gc.sessionData.endStats[isPlayer].innocentsKilled
				});
			}
			if (this.previousDamageTaken != this.gc.stats.damageTaken[isPlayer] || this.firstTimeDeath)
			{
				this.damageTaken.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsDamageTaken", "Interface"),
					": </color>",
					this.gc.stats.damageTaken[isPlayer] + this.gc.sessionData.endStats[isPlayer].damageTaken
				});
			}
			if (this.previousTimeTaken != this.gc.stats.timeTaken[isPlayer] || this.firstTimeDeath)
			{
				this.timeTaken.text = string.Concat(new string[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsTimeTaken", "Interface"),
					": </color>",
					text3,
					":",
					text4
				});
			}
			if (this.previousDestruction != this.gc.stats.destruction[isPlayer] || this.firstTimeDeath)
			{
				this.destruction.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsDestruction", "Interface"),
					": </color>",
					this.gc.stats.destruction[isPlayer] + this.gc.sessionData.endStats[isPlayer].destruction
				});
			}
			if (this.previousStoleItems != this.gc.stats.stoleItems[isPlayer] || this.firstTimeDeath)
			{
				this.stoleItems.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsStoleItems", "Interface"),
					": </color>",
					this.gc.stats.stoleItems[isPlayer] + this.gc.sessionData.endStats[isPlayer].stoleItems
				});
			}
			this.floorNum.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsFloor", "Interface") + ": </color>" + this.gc.floorName;
			if (this.previousTotalDeaths != this.gc.sessionDataBig.totalDeaths || this.firstTimeDeath)
			{
				this.totalDeaths.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsTotalDeaths", "Interface"),
					": </color>",
					this.gc.sessionDataBig.totalDeaths
				});
			}
			this.GetElectionScore(isPlayer, false);
			this.electionScoreFloor.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsElectionFloor", "Interface") + ": </color>";
			if (this.gc.loadLevel.LevelContainsMayor() || this.gc.levelType == "Tutorial")
			{
				Text text5 = this.electionScoreFloor;
				text5.text += "-";
			}
			else
			{
				if (this.currentLevelElectionScore > 0)
				{
					Text text6 = this.electionScoreFloor;
					text6.text += "<color=lime>+";
				}
				else if (this.currentLevelElectionScore < 0)
				{
					Text text7 = this.electionScoreFloor;
					text7.text += "<color=orange>";
				}
				else
				{
					Text text8 = this.electionScoreFloor;
					text8.text += "<color=white>+";
				}
				Text text9 = this.electionScoreFloor;
				text9.text = text9.text + this.currentLevelElectionScore + "</color>";
			}
			this.electionScoreMain.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsElectionMain", "Interface") + ": </color>";
			if (this.gc.levelType == "Tutorial")
			{
				Text text10 = this.electionScoreMain;
				text10.text += "-";
			}
			else
			{
				try
				{
					if (this.gc.sessionData.electionScore[this.agent.isPlayer] > 0)
					{
						Text text11 = this.electionScoreMain;
						text11.text += "<color=lime>+";
					}
					else if (this.gc.sessionData.electionScore[this.agent.isPlayer] < 0)
					{
						Text text12 = this.electionScoreMain;
						text12.text += "<color=orange>";
					}
					else
					{
						Text text13 = this.electionScoreMain;
						text13.text += "<color=white>+";
					}
					Text text14 = this.electionScoreMain;
					text14.text = text14.text + this.gc.sessionData.electionScore[this.agent.isPlayer] + "</color>";
				}
				catch
				{
					Text text15 = this.electionScoreMain;
					text15.text += "-";
				}
			}
			this.deathMethod.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsDeathMethod", "Interface") + ": </color>" + this.gc.nameDB.GetName("DeathMethod_" + this.agent.deathMethod, "Interface");
			if (this.deathMethod.text.Contains("E_"))
			{
				this.deathMethod.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsDeathMethod", "Interface") + ": </color>" + this.gc.nameDB.GetName(this.agent.deathMethodItem, "Item");
			}
			if (this.deathMethod.text.Contains("E_"))
			{
				this.deathMethod.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsDeathMethod", "Interface") + ": </color>" + this.gc.nameDB.GetName(this.agent.deathMethodObject, "Object");
			}
			if (this.deathMethod.text.Contains("E_"))
			{
				this.deathMethod.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsDeathMethod", "Interface") + ": </color>" + this.gc.nameDB.GetName(this.agent.deathMethod, "StatusEffect");
			}
			if (this.agent.deathKiller.Contains("Playerr") || this.agent.deathKiller == "Nature" || this.agent.deathKiller == "Self" || this.agent.deathKiller == string.Empty || this.agent.deathKiller.Contains("ObjectAgent"))
			{
				this.deathKiller.text = string.Empty;
			}
			this.deathKiller.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsDeathKiller", "Interface") + ": </color>" + this.gc.nameDB.GetName(this.agent.deathKiller, "Agent");
			if (this.deathKiller.text.Contains("E_"))
			{
				this.deathKiller.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsDeathKiller", "Interface") + ": </color>" + this.agent.deathKiller;
			}
			this.instructionText.text = string.Empty;
			if (!this.gaveHighScore)
			{
				this.gaveHighScore = true;
				bool flag = false;
				if (flag)
				{
					HighScore highScore = new HighScore();
					highScore.agentName = this.agent.agentName;
					highScore.finalFloor = this.gc.sessionDataBig.curLevel;
					highScore.finalFloorText = this.gc.floorName;
					highScore.skillLevel = this.gc.sessionData.skillLevel[this.agent.isPlayer];
					highScore.skillPoints = this.gc.sessionData.skillPoints[this.agent.isPlayer];
					highScore.timeTaken = this.gc.stats.timeTaken[isPlayer];
					highScore.timeTakenText = text3 + ":" + text4;
					highScore.deathMethod = this.agent.deathMethod;
					highScore.deathKiller = this.agent.deathKiller;
					this.gc.sessionDataBig.highScores.Add(highScore);
					this.gc.unlocks.SaveUnlockData(true);
				}
				Debug.Log(string.Concat(new object[]
				{
					"Player ",
					this.agent.isPlayer,
					" - deathMethod: ",
					this.agent.deathMethod,
					" - deathKiller: ",
					this.agent.deathKiller
				}));
				this.gc.analyticsFunctions.SendData("EndGame");
			}
			this.firstTimeDeath = false;
		}
		else
		{
			this.top.text = string.Concat(new string[]
			{
				"<color=yellow>",
				this.gc.nameDB.GetName("StatsTop", "Interface"),
				" | ",
				this.gc.nameDB.GetName("StatsTopB", "Interface"),
				"</color>"
			});
			if (this.previousKilled != this.gc.stats.killed[isPlayer] || this.firstTimeNormal)
			{
				this.killed.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsKilled", "Interface"),
					": </color>",
					this.gc.stats.killed[isPlayer],
					" | ",
					this.gc.stats.killed[isPlayer] + this.gc.sessionData.endStats[isPlayer].killed
				});
			}
			if (this.previousKnockedOut != this.gc.stats.knockedOut[isPlayer] || this.firstTimeNormal)
			{
				this.knockedOut.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsKnockedOut", "Interface"),
					": </color>",
					this.gc.stats.knockedOut[isPlayer],
					" | ",
					this.gc.stats.knockedOut[isPlayer] + this.gc.sessionData.endStats[isPlayer].knockedOut
				});
			}
			if (this.previousAngered != this.gc.stats.angered[isPlayer] || this.firstTimeNormal)
			{
				this.angered.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsAngered", "Interface"),
					": </color>",
					this.gc.stats.angered[isPlayer],
					" | ",
					this.gc.stats.angered[isPlayer] + this.gc.sessionData.endStats[isPlayer].angered
				});
			}
			if (this.previousInnocentsKilled != this.gc.stats.innocentsKilled[isPlayer] || this.firstTimeNormal)
			{
				this.innocentsKilled.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsInnocentsKilled", "Interface"),
					": </color>",
					this.gc.stats.innocentsKilled[isPlayer],
					" | ",
					this.gc.stats.innocentsKilled[isPlayer] + this.gc.sessionData.endStats[isPlayer].innocentsKilled
				});
			}
			if (this.previousDamageTaken != this.gc.stats.damageTaken[isPlayer] || this.firstTimeNormal)
			{
				this.damageTaken.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsDamageTaken", "Interface"),
					": </color>",
					this.gc.stats.damageTaken[isPlayer],
					" | ",
					this.gc.stats.damageTaken[isPlayer] + this.gc.sessionData.endStats[isPlayer].damageTaken
				});
			}
			if (this.previousTimeTaken != this.gc.stats.timeTaken[isPlayer] || this.firstTimeNormal)
			{
				this.timeTaken.text = string.Concat(new string[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsTimeTaken", "Interface"),
					": </color>",
					text,
					":",
					text2,
					" | ",
					text3,
					":",
					text4
				});
			}
			if (this.previousDestruction != this.gc.stats.destruction[isPlayer] || this.firstTimeNormal)
			{
				this.destruction.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsDestruction", "Interface"),
					": </color>",
					this.gc.stats.destruction[isPlayer],
					" | ",
					this.gc.stats.destruction[isPlayer] + this.gc.sessionData.endStats[isPlayer].destruction
				});
			}
			if (this.previousStoleItems != this.gc.stats.stoleItems[isPlayer] || this.firstTimeNormal)
			{
				this.stoleItems.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsStoleItems", "Interface"),
					": </color>",
					this.gc.stats.stoleItems[isPlayer],
					" | ",
					this.gc.stats.stoleItems[isPlayer] + this.gc.sessionData.endStats[isPlayer].stoleItems
				});
			}
			this.floorNum.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsFloor", "Interface") + ": </color>" + this.gc.floorName;
			if (this.previousTotalDeaths != this.gc.sessionDataBig.totalDeaths || this.firstTimeNormal)
			{
				this.totalDeaths.text = string.Concat(new object[]
				{
					"<color=cyan>",
					this.gc.nameDB.GetName("StatsTotalDeaths", "Interface"),
					": </color>",
					this.gc.sessionDataBig.totalDeaths
				});
			}
			if (!this.gc.finishedLevel)
			{
				this.GetElectionScore(isPlayer, false);
			}
			this.electionScoreFloor.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsElectionFloor", "Interface") + ": </color>";
			if (this.gc.loadLevel.LevelContainsMayor() || this.gc.levelType == "Tutorial")
			{
				Text text16 = this.electionScoreFloor;
				text16.text += "-";
			}
			else
			{
				if (this.currentLevelElectionScore > 0)
				{
					Text text17 = this.electionScoreFloor;
					text17.text += "<color=lime>+";
				}
				else if (this.currentLevelElectionScore < 0)
				{
					Text text18 = this.electionScoreFloor;
					text18.text += "<color=orange>";
				}
				else
				{
					Text text19 = this.electionScoreFloor;
					text19.text += "<color=white>+";
				}
				Text text20 = this.electionScoreFloor;
				text20.text = text20.text + this.currentLevelElectionScore + "</color>";
			}
			this.electionScoreMain.text = "<color=cyan>" + this.gc.nameDB.GetName("StatsElectionMain", "Interface") + ": </color>";
			if (this.gc.levelType == "Tutorial")
			{
				Text text21 = this.electionScoreMain;
				text21.text += "-";
			}
			else
			{
				try
				{
					if (this.gc.sessionData.electionScore[this.agent.isPlayer] > 0)
					{
						Text text22 = this.electionScoreMain;
						text22.text += "<color=lime>+";
					}
					else if (this.gc.sessionData.electionScore[this.agent.isPlayer] < 0)
					{
						Text text23 = this.electionScoreMain;
						text23.text += "<color=orange>";
					}
					else
					{
						Text text24 = this.electionScoreMain;
						text24.text += "<color=white>+";
					}
					Text text25 = this.electionScoreMain;
					text25.text = text25.text + this.gc.sessionData.electionScore[this.agent.isPlayer] + "</color>";
				}
				catch
				{
					Text text26 = this.electionScoreMain;
					text26.text += "-";
				}
			}
			this.deathMethod.text = string.Empty;
			this.deathKiller.text = string.Empty;
			if (this.gc.finishedLevel)
			{
				if (this.agent.controllerType == "Keyboard")
				{
					this.instructionText.text = string.Concat(new string[]
					{
						"<color=yellow>",
						this.gc.nameDB.GetName("StatsInstr1", "Interface"),
						" E ",
						this.gc.nameDB.GetName("StatsInstr2", "Interface"),
						"</color>"
					});
				}
				else if (this.gc.ps4Version)
				{
					this.instructionText.text = string.Concat(new string[]
					{
						"<color=yellow>",
						this.gc.nameDB.GetName("StatsInstr1", "Interface"),
						" X ",
						this.gc.nameDB.GetName("StatsInstr2", "Interface"),
						"</color>"
					});
				}
				else
				{
					this.instructionText.text = string.Concat(new string[]
					{
						"<color=yellow>",
						this.gc.nameDB.GetName("StatsInstr1", "Interface"),
						" A ",
						this.gc.nameDB.GetName("StatsInstr2", "Interface"),
						"</color>"
					});
				}
			}
			if (this.gc.finishedLevel && !this.gavePoints)
			{
				if (this.gc.customCampaign && this.gc.loadLevel.customCampaign.levelNameList.Count == this.gc.sessionDataBig.curLevelEndless && this.gc.ending.endingState == 0)
				{
					string name = this.gc.nameDB.GetName("CompletedCustomCampaign", "Interface");
					this.gc.mainGUI.ShowBigMessage(name, string.Empty, string.Empty, null);
					if (this.gc.multiplayerMode)
					{
						this.gc.mainGUI.bigMessageScript.instructionText1.text = this.gc.nameDB.GetName("PressEscMainMenu", "Interface");
					}
					this.gc.finishedCustomCampaign = true;
				}
				this.gavePoints = true;
				this.timeToNextStep = 0f;
				if (!this.dontGiveBonuses && !this.gc.arcadeMode && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign && !this.gc.wasLevelEditingChunk && !this.gc.wasLevelEditingLevel)
				{
					this.DoStatsScreenUnlocks(isPlayer);
				}
			}
			this.firstTimeNormal = false;
		}
		this.previousKilled = this.gc.stats.killed[isPlayer];
		this.previousKnockedOut = this.gc.stats.knockedOut[isPlayer];
		this.previousIndirectlyKilled = this.gc.stats.indirectlyKilled[isPlayer];
		this.previousInnocentsKilled = this.gc.stats.innocentsKilled[isPlayer];
		this.previousAngered = this.gc.stats.angered[isPlayer];
		this.previousDamageTaken = this.gc.stats.damageTaken[isPlayer];
		this.previousTimeTaken = this.gc.stats.timeTaken[isPlayer];
		this.previousDestruction = this.gc.stats.destruction[isPlayer];
		this.previousStoleItems = this.gc.stats.stoleItems[isPlayer];
		this.previousTotalDeaths = this.gc.sessionDataBig.totalDeaths;
	}

	public void Continue()
	{
		if (this.timeToNextStep >= 0.5f && this.instructionText.gameObject.activeSelf && this.gc.finishedLevel)
		{
			this.instructionText.gameObject.SetActive(false);
			if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				this.dontChangeStats = true;
				this.NextStep();
			}
			else if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				bool flag = true;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].mainGUI.statsScreenScript.instructionText.gameObject.activeSelf)
					{
						flag = false;
					}
				}
				if (flag)
				{
					this.dontChangeStats = true;
					this.NextStep();
				}
			}
		}
	}

	public void NextStep()
	{
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			if (this.gc.playerAgent.skillPoints.levelsGained > 0 && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
			{
				this.gc.mainGUI.HideStatsScreen();
				this.gc.mainGUI.ShowScrollingMenu("Traits", null, this.gc.playerAgent);
			}
			else if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(false) && (this.gc.sessionDataBig.twitchOn || this.gc.twitchMode) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.levelFeelingsScript.CanceledAllLevelFeelings() && this.gc.serverPlayer && this.gc.levelFeelingsScript.GetLevelFeeling() != string.Empty && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
			{
				this.gc.mainGUI.HideStatsScreen();
				this.gc.mainGUI.ShowScrollingMenu("LevelFeelings", null, this.gc.playerAgent);
			}
			else if (this.gc.serverPlayer)
			{
				if (this.gc.multiplayerMode)
				{
					this.agent.objectMult.CallRpcSendChatAnnouncement("ReadyForNextLevel", string.Empty, string.Empty, 0);
				}
				this.gc.loadLevel.StartCoroutine(this.gc.loadLevel.WaitForEveryoneToFinishLevel());
			}
			else if (!this.gc.serverPlayer)
			{
				this.agent.objectMult.CallCmdSendChatAnnouncement("ReadyForNextLevel", string.Empty, string.Empty, 0);
				this.gc.playerAgent.objectMult.CallCmdFinishLevelRealMult();
			}
		}
		else if (this.gc.coopMode)
		{
			this.gc.StartCoroutine(this.gc.mainGUI.statsScreenScript.FourPlayerExitCoroutine());
			this.gc.mainGUI.HideStatsScreen();
			this.gc.playerAgent2.mainGUI.HideStatsScreen();
			if (this.gc.playerAgent.skillPoints.levelsGained > 0 && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
			{
				this.gc.playerAgent.mainGUI.HideStatsScreen();
				this.gc.playerAgent.mainGUI.ShowScrollingMenuPersonal("Traits", null);
			}
			if (this.gc.playerAgent2.skillPoints.levelsGained > 0 && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
			{
				this.gc.playerAgent2.mainGUI.HideStatsScreen();
				this.gc.playerAgent2.mainGUI.ShowScrollingMenuPersonal("Traits", null);
			}
		}
		else if (this.gc.fourPlayerMode)
		{
			this.gc.StartCoroutine(this.gc.mainGUI.statsScreenScript.FourPlayerExitCoroutine());
			this.gc.mainGUI.HideStatsScreen();
			this.gc.playerAgent2.mainGUI.HideStatsScreen();
			this.gc.playerAgent3.mainGUI.HideStatsScreen();
			if (!this.gc.sessionDataBig.threePlayer)
			{
				this.gc.playerAgent4.mainGUI.HideStatsScreen();
			}
			if (this.gc.playerAgent.skillPoints.levelsGained > 0 && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
			{
				this.gc.playerAgent.mainGUI.HideStatsScreen();
				this.gc.playerAgent.mainGUI.ShowScrollingMenuPersonal("Traits", null);
			}
			if (this.gc.playerAgent2.skillPoints.levelsGained > 0 && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
			{
				this.gc.playerAgent2.mainGUI.HideStatsScreen();
				this.gc.playerAgent2.mainGUI.ShowScrollingMenuPersonal("Traits", null);
			}
			if (this.gc.playerAgent3.skillPoints.levelsGained > 0 && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
			{
				this.gc.playerAgent3.mainGUI.HideStatsScreen();
				this.gc.playerAgent3.mainGUI.ShowScrollingMenuPersonal("Traits", null);
			}
			if (!this.gc.sessionDataBig.threePlayer && this.gc.playerAgent4.skillPoints.levelsGained > 0 && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
			{
				this.gc.playerAgent4.mainGUI.HideStatsScreen();
				this.gc.playerAgent4.mainGUI.ShowScrollingMenuPersonal("Traits", null);
			}
		}
	}

	public IEnumerator FourPlayerExitCoroutine()
	{
		int totalLevelsGained = 0;
		bool onScrollingMenu = false;
		do
		{
			totalLevelsGained = 0;
			onScrollingMenu = false;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				totalLevelsGained += this.gc.playerAgentList[i].skillPoints.levelsGained;
				if (this.gc.playerAgentList[i].mainGUI.openedScrollingMenuPersonal)
				{
					onScrollingMenu = true;
				}
			}
			yield return null;
		}
		while (totalLevelsGained > 0 || onScrollingMenu);
		if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(false) && (this.gc.sessionDataBig.twitchOn || this.gc.twitchMode) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.levelFeelingsScript.CanceledAllLevelFeelings() && this.gc.serverPlayer && this.gc.levelFeelingsScript.GetLevelFeeling() != string.Empty && this.gc.ending.endingState == 0 && !this.gc.finishedCustomCampaign)
		{
			yield return new WaitForSeconds(0.5f);
			this.gc.mainGUI.HideStatsScreen();
			this.gc.mainGUI.ShowScrollingMenu("LevelFeelings", null, this.gc.playerAgent);
		}
		else
		{
			this.gc.loadLevel.StartCoroutine(this.gc.loadLevel.WaitForEveryoneToFinishLevel());
		}
		yield break;
	}

	public void OnScroll(PointerEventData eventData)
	{
		this.DoScroll(eventData.scrollDelta.y);
	}

	public void DoScroll(float scrollDelta)
	{
		try
		{
			this.MaxScroll = this.ContentRef.rect.height - this.TransRef.rect.height;
			if (this.myScrollbar.value > 0f || scrollDelta >= 0f)
			{
				this.ContentRef.anchoredPosition += new Vector2(0f, -scrollDelta * this.ScrollSpeed);
				if (this.ContentRef.anchoredPosition.y < this.MinScroll)
				{
					this.ContentRef.anchoredPosition = new Vector2(this.ContentRef.anchoredPosition.x, this.MinScroll);
				}
				else if (this.ContentRef.anchoredPosition.y > this.MaxScroll)
				{
					this.ContentRef.anchoredPosition = new Vector2(this.ContentRef.anchoredPosition.x, this.MaxScroll);
				}
			}
		}
		catch
		{
		}
	}

	private void Update()
	{
		if (!this.gc.loadComplete)
		{
			this.canvas = base.GetComponent<Canvas>();
			if (this.canvas == null)
			{
				this.hasCanvas = true;
				this.canvas = this.tr.parent.GetComponent<Canvas>();
			}
		}
		if (!this.canvas.enabled)
		{
			return;
		}
		if (!this.dontChangeStats && this.gc.gameEventsStarted && this.gc.loadComplete)
		{
			this.ShowStats();
			this.wasShowingStats = true;
		}
		else
		{
			this.wasShowingStats = false;
		}
		this.timeToNextStep += Time.deltaTime;
	}
}
