using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Steamworks;
using UnityEngine;

public class Unlocks : MonoBehaviour
{
	private GameController gc;

	public List<string> buildsToBeCleared = new List<string>();

	public int gangbangerUnlockAmount;

	public int gravestoneUnlockAmount;

	public int bartenderUnlockAmount;

	public int slavemasterUnlockAmount;

	public List<Unlock> tempUnlocks = new List<Unlock>();

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gangbangerUnlockAmount = 10;
		this.gravestoneUnlockAmount = 20;
		this.bartenderUnlockAmount = 10;
		this.slavemasterUnlockAmount = 4;
	}

	public void SetAchievement(string achievementName)
	{
		if (this.CanDoUnlocks() && SteamManager.Initialized)
		{
			SteamUserStats.SetAchievement(achievementName);
			SteamUserStats.StoreStats();
		}
	}

	public void ClearAchievement(string achievementName)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.ClearAchievement(achievementName);
			SteamUserStats.StoreStats();
		}
	}

	public void ClearAllAchievements()
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.ClearAchievement("CompleteAnyLevel");
			SteamUserStats.ClearAchievement("CompleteLevel1");
			SteamUserStats.ClearAchievement("CompleteLevel2");
			SteamUserStats.ClearAchievement("CompleteLevel3");
			SteamUserStats.ClearAchievement("CompleteLevel4");
			SteamUserStats.ClearAchievement("CompleteLevel5");
			SteamUserStats.ClearAchievement("Floor_Floor2");
			SteamUserStats.ClearAchievement("Floor_Floor3");
			SteamUserStats.ClearAchievement("Floor_Floor4");
			SteamUserStats.ClearAchievement("Floor_Floor5");
			SteamUserStats.ClearAchievement("CompleteTutorial");
			SteamUserStats.ClearAchievement("Agent_GangbangerB");
			SteamUserStats.ClearAchievement("Agent_Zombie");
			SteamUserStats.ClearAchievement("Agent_Comedian");
			SteamUserStats.ClearAchievement("Agent_Businessman");
			SteamUserStats.ClearAchievement("Agent_Shopkeeper");
			SteamUserStats.ClearAchievement("Agent_Assassin");
			SteamUserStats.ClearAchievement("Agent_Athlete");
			SteamUserStats.ClearAchievement("Agent_Bartender");
			SteamUserStats.ClearAchievement("Agent_Cop");
			SteamUserStats.ClearAchievement("Agent_Gorilla");
			SteamUserStats.ClearAchievement("Agent_Scientist");
			SteamUserStats.ClearAchievement("Agent_ShapeShifter");
			SteamUserStats.ClearAchievement("Agent_Vampire");
			SteamUserStats.ClearAchievement("Agent_Werewolf");
			SteamUserStats.ClearAchievement("Agent_Wrestler");
			SteamUserStats.ClearAchievement("Agent_Cannibal");
			SteamUserStats.ClearAchievement("Agent_Slavemaster");
			SteamUserStats.StoreStats();
		}
	}

	public void DoUnlock(string unlockName, string unlockType)
	{
		if (this.CanDoUnlocks())
		{
			foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
			{
				if (unlock.unlockName == unlockName && unlock.unlockType == unlockType && !unlock.unlocked)
				{
					unlock.unlocked = true;
					if (unlock.unlockType == "Agent" || unlock.unlockType == "Challenge" || unlock.unlockType == "Floor")
					{
						this.gc.mainGUI.questNotification.addTimeForNotifications++;
						base.StartCoroutine(this.gc.mainGUI.questNotification.Unlock(unlock.unlockType, unlock.unlockName));
					}
					if (unlock.unlockType == "Agent")
					{
						this.gc.mainGUI.characterSelectScript.UnlockAgent(unlockName);
						this.DoUnlockProgress("NewCharacterEveryLevel", "Challenge", 1);
						this.gc.sessionDataBig.ResetCharSelect();
					}
					if (unlockType == "Agent" || unlockType == "Floor")
					{
						this.SetAchievement(unlockType + "_" + unlockName);
					}
					else if (unlockType == "Extra")
					{
						this.SetAchievement(unlockName);
					}
					else if (unlockType == "Trait")
					{
						this.gc.sessionDataBig.newTraitQueue.Add(unlockName);
					}
					else if (unlockType == "Item")
					{
						this.gc.sessionDataBig.newRewardQueue.Add(unlockName);
					}
					break;
				}
			}
			this.SaveUnlockData();
		}
	}

	public void DoUnlockProgress(string unlockName, string unlockType, string progressItem)
	{
		this.DoUnlockProgress(unlockName, unlockType, progressItem, 0);
	}

	public void DoUnlockProgress(string unlockName, string unlockType, int progressCountAddition)
	{
		this.DoUnlockProgress(unlockName, unlockType, string.Empty, progressCountAddition);
	}

	public void DoUnlockProgress(string unlockName, string unlockType, string progressItem, int progressCountAddition)
	{
		if (this.CanDoUnlocks())
		{
			foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
			{
				if (unlock.unlockName == unlockName && unlock.unlockType == unlockType && !unlock.unlocked)
				{
					if (progressItem == string.Empty)
					{
						unlock.progressCount += progressCountAddition;
					}
					else if (!unlock.progressList.Contains(progressItem))
					{
						unlock.progressList.Add(progressItem);
					}
					if (this.UnlockProgressCompleted(unlock))
					{
						this.DoUnlock(unlockName, unlockType);
					}
					else
					{
						this.SaveUnlockData();
					}
				}
			}
		}
	}

	public bool CanDoUnlocks()
	{
		return (!this.gc.challenges.Contains("Sandbox") || !(this.gc.levelType != "HomeBase")) && (!this.gc.sessionDataBig.dailyRun || !(this.gc.sessionDataBig.lastDailyRun == this.gc.sessionDataBig.dailyRunSeed));
	}

	public bool IsUnlocked(string unlockName, string unlockType)
	{
		foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
		{
			if (unlock.unlockName == unlockName && unlock.unlockType == unlockType)
			{
				if (unlock.unlocked)
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public void SaveUnlockData()
	{
		if (this.gc.debugMode)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(Application.persistentDataPath + "/CloudData/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(Application.persistentDataPath + "/CloudData/");
			}
			if (!Directory.Exists(Application.persistentDataPath + "/CloudData/"))
			{
				Debug.LogError("Could not create directory");
			}
			else
			{
				this.gc = GameController.gameController;
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/Temp.dat");
				if (!File.Exists(Application.persistentDataPath + "/CloudData/GameUnlocks.dat"))
				{
					File.Create(Application.persistentDataPath + "/CloudData/GameUnlocks.dat");
				}
				UnlockSaveData unlockSaveData = new UnlockSaveData();
				unlockSaveData.unlocks = this.gc.sessionDataBig.unlocks;
				unlockSaveData.highScores = this.gc.sessionDataBig.highScores;
				unlockSaveData.totalDeaths = this.gc.sessionDataBig.totalDeaths;
				unlockSaveData.totalWins = this.gc.sessionDataBig.totalWins;
				unlockSaveData.nuggets = this.gc.sessionDataBig.nuggets;
				unlockSaveData.lastDailyRun = this.gc.sessionDataBig.lastDailyRun;
				unlockSaveData.finishedTutorial = this.gc.sessionDataBig.finishedTutorial;
				unlockSaveData.viewedReadThis = this.gc.sessionDataBig.viewedReadThis;
				unlockSaveData.currentVersion = this.gc.version;
				Debug.Log("SAVE UNLOCK DATA");
				binaryFormatter.Serialize(fileStream, unlockSaveData);
				fileStream.Close();
				File.Replace(Application.persistentDataPath + "/CloudData/Temp.dat", Application.persistentDataPath + "/CloudData/GameUnlocks.dat", Application.persistentDataPath + "/CloudData/BackupGameUnlocks.dat");
			}
		}
		catch
		{
			Debug.LogError("Couldn't save unlock data!");
		}
	}

	public void SetBuildsToBeCleared()
	{
		this.buildsToBeCleared.Add("IGF Alpha");
		this.buildsToBeCleared.Add("Alpha 2");
		this.buildsToBeCleared.Add("Alpha 3");
		this.buildsToBeCleared.Add("Alpha 4");
		this.buildsToBeCleared.Add("Alpha 5");
		this.buildsToBeCleared.Add("Alpha 6");
		this.buildsToBeCleared.Add("Alpha 7");
		this.buildsToBeCleared.Add("Alpha 8");
		this.buildsToBeCleared.Add("Alpha 9");
		this.buildsToBeCleared.Add("Alpha 10");
		this.buildsToBeCleared.Add("Alpha 11");
		this.buildsToBeCleared.Add("Alpha 12");
		this.buildsToBeCleared.Add("Alpha 13");
		this.buildsToBeCleared.Add("Alpha 14");
		this.buildsToBeCleared.Add("Alpha 14.9");
		this.buildsToBeCleared.Add("Alpha 14.91");
		this.buildsToBeCleared.Add("Alpha 15b1");
		this.buildsToBeCleared.Add("Alpha 15b2");
		this.buildsToBeCleared.Add("Alpha 15b3");
		this.buildsToBeCleared.Add("Alpha 15b4");
		this.buildsToBeCleared.Add("Alpha 15b5");
		this.buildsToBeCleared.Add("Alpha 15b6");
		this.buildsToBeCleared.Add("Alpha 15b7");
		this.buildsToBeCleared.Add("Alpha 15b8");
		this.buildsToBeCleared.Add("Alpha 15b9");
		this.buildsToBeCleared.Add("Alpha 15b10");
		this.buildsToBeCleared.Add("Alpha 15b11");
		this.buildsToBeCleared.Add("Alpha 15b12");
		this.buildsToBeCleared.Add("Alpha 15b13");
		this.buildsToBeCleared.Add("Alpha 15b14");
		this.buildsToBeCleared.Add("Alpha 15b15");
		this.buildsToBeCleared.Add("Free 16");
		this.buildsToBeCleared.Add("Free 19");
		this.buildsToBeCleared.Add("Free 28");
	}

	public void LoadUnlockData()
	{
		this.gc = GameController.gameController;
		if (File.Exists(Application.persistentDataPath + "/CloudData/GameUnlocks.dat"))
		{
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(Application.persistentDataPath + "/CloudData/GameUnlocks.dat", FileMode.Open);
				UnlockSaveData unlockSaveData = (UnlockSaveData)binaryFormatter.Deserialize(fileStream);
				this.tempUnlocks = unlockSaveData.unlocks;
				string currentVersion = unlockSaveData.currentVersion;
				if (currentVersion != this.gc.version && (this.buildsToBeCleared.Contains(currentVersion) || currentVersion == null))
				{
					this.tempUnlocks.Clear();
				}
				if (currentVersion != null)
				{
					this.gc.sessionDataBig.highScores = unlockSaveData.highScores;
					this.gc.sessionDataBig.totalDeaths = unlockSaveData.totalDeaths;
					this.gc.sessionDataBig.totalWins = unlockSaveData.totalWins;
					this.gc.sessionDataBig.nuggets = unlockSaveData.nuggets;
					this.gc.sessionDataBig.lastDailyRun = unlockSaveData.lastDailyRun;
					this.gc.sessionDataBig.finishedTutorial = unlockSaveData.finishedTutorial;
					this.gc.sessionDataBig.viewedReadThis = unlockSaveData.viewedReadThis;
					if (this.gc.sessionDataBig.nuggets > 50)
					{
						this.gc.sessionDataBig.nuggets = 50;
					}
				}
				fileStream.Close();
				this.LoadInitialUnlocks();
				if (currentVersion != this.gc.version)
				{
					this.SaveUnlockData();
				}
			}
			catch
			{
				Debug.LogError("Couldn't load unlock data!");
				this.LoadInitialUnlocks();
			}
		}
		else
		{
			try
			{
				BinaryFormatter binaryFormatter2 = new BinaryFormatter();
				FileStream fileStream2 = File.Create(Application.persistentDataPath + "/CloudData/GameUnlocks.dat");
				UnlockSaveData unlockSaveData2 = new UnlockSaveData();
				this.LoadInitialUnlocks();
				unlockSaveData2.unlocks = this.gc.sessionDataBig.unlocks;
				unlockSaveData2.highScores = this.gc.sessionDataBig.highScores;
				unlockSaveData2.totalDeaths = this.gc.sessionDataBig.totalDeaths;
				unlockSaveData2.totalWins = this.gc.sessionDataBig.totalWins;
				unlockSaveData2.nuggets = this.gc.sessionDataBig.nuggets;
				unlockSaveData2.lastDailyRun = this.gc.sessionDataBig.lastDailyRun;
				unlockSaveData2.finishedTutorial = this.gc.sessionDataBig.finishedTutorial;
				unlockSaveData2.viewedReadThis = this.gc.sessionDataBig.viewedReadThis;
				unlockSaveData2.currentVersion = this.gc.version;
				binaryFormatter2.Serialize(fileStream2, unlockSaveData2);
				fileStream2.Close();
				this.LoadUnlockData();
			}
			catch
			{
				Debug.LogError("Couldn't load unlock data!");
				this.LoadInitialUnlocks();
			}
		}
	}

	public void DeleteUnlockData()
	{
		File.Delete(Application.persistentDataPath + "/CloudData/GameUnlocks.dat");
		File.Delete(Application.persistentDataPath + "/CloudData/SavedGame.dat");
		this.gc.sessionDataBig.loaded = false;
		SessionDataBig.sessionDataBig = null;
		global::UnityEngine.Object.Destroy(this.gc.sessionDataBig.gameObject);
		global::UnityEngine.Object.Destroy(this.gc.sessionData.gameObject);
		this.gc.loadLevel.QuitToMainMenu(string.Empty);
	}

	public Unlock AddUnlock(string myName, string myType, bool isUnlocked)
	{
		return this.AddUnlock(myName, myType, isUnlocked, 0, 0, null);
	}

	public Unlock AddUnlock(Unlock myUnlock)
	{
		return this.AddUnlock(myUnlock.unlockName, myUnlock.unlockType, myUnlock.unlocked, myUnlock.cost, myUnlock.cost2, myUnlock);
	}

	public Unlock AddUnlock(string myName, string myType, bool isUnlocked, int myCost, int myCost2, Unlock createdUnlock)
	{
		bool flag = true;
		Unlock unlock = null;
		foreach (Unlock unlock2 in this.tempUnlocks)
		{
			if (unlock2.unlockName == myName && unlock2.unlockType == myType)
			{
				unlock2.agents.Clear();
				unlock2.prerequisites.Clear();
				unlock2.cancellations.Clear();
				unlock2.cost = myCost;
				unlock2.cost2 = myCost2;
				if (isUnlocked)
				{
					unlock2.unlocked = true;
				}
				unlock = unlock2;
				this.gc.sessionDataBig.unlocks.Add(unlock);
				flag = false;
			}
		}
		if (createdUnlock != null && flag)
		{
			unlock = createdUnlock;
			this.gc.sessionDataBig.unlocks.Add(unlock);
		}
		else if (flag)
		{
			unlock = new Unlock(myName, myType, isUnlocked, myCost, myCost2);
			this.gc.sessionDataBig.unlocks.Add(unlock);
		}
		return unlock;
	}

	public Unlock GetUnlock(string unlockName, string unlockType)
	{
		foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
		{
			if (unlock.unlockName == unlockName && unlock.unlockType == unlockType)
			{
				return unlock;
			}
		}
		return null;
	}

	public void AddNuggets(int numNuggets)
	{
		this.gc.sessionDataBig.nuggets += numNuggets;
		if (this.gc.sessionDataBig.nuggets > 50)
		{
			this.gc.sessionDataBig.nuggets = 50;
		}
		this.SaveUnlockData();
	}

	public void SubtractNuggets(int numNuggets)
	{
		this.gc.sessionDataBig.nuggets -= numNuggets;
		this.SaveUnlockData();
	}

	public void LoadInitialUnlocks()
	{
		this.gc = GameController.gameController;
		this.gc.sessionDataBig.unlocks.Clear();
		this.AddUnlock("CompleteTutorial", "Extra", false);
		this.AddUnlock("CompleteAnyLevel", "Extra", false);
		this.AddUnlock("CompleteLevel1", "Extra", false);
		this.AddUnlock("CompleteLevel2", "Extra", false);
		this.AddUnlock("CompleteLevel3", "Extra", false);
		this.AddUnlock("Floor1", "Floor", true);
		this.AddUnlock("Floor2", "Floor", false);
		this.AddUnlock("Floor3", "Floor", false);
		this.AddUnlock("Floor4", "Floor", false);
		this.AddUnlock("Floor5", "Floor", false);
		this.AddUnlock("ShootingGallery", "HomeBase", true);
		Unlock unlock = new Unlock("NoGuns", "Challenge", true);
		Unlock unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("RocketLaunchers");
		unlock = new Unlock("NoMelee", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("RocketLaunchers");
		unlock = new Unlock("LowHealth", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("RealisticMode");
		unlock = new Unlock("EveryoneHatesYou", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("TimeLimit", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("TimeLimit2");
		unlock2.cancellations.Add("TimeLimitQuestsGiveMoreTime");
		unlock = new Unlock("TimeLimit2", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("TimeLimit");
		unlock2.cancellations.Add("TimeLimitQuestsGiveMoreTime");
		unlock = new Unlock("TimeLimitQuestsGiveMoreTime", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("TimeLimit");
		unlock2.cancellations.Add("TimeLimit2");
		unlock = new Unlock("SpeedUp", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("NoLevelFeelings", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("LevelFeelingsEveryLevel");
		unlock = new Unlock("LevelFeelingsEveryLevel", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("NoLevelFeelings");
		unlock = new Unlock("NewCharacterEveryLevel", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("RocketLaunchers", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("NoMelee");
		unlock2.cancellations.Add("NoGuns");
		unlock = new Unlock("RogueVision", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("Endless", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("Sandbox", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("CreateAMutator", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		this.AddUnlock("Assassin", "Agent", false);
		this.AddUnlock("Athlete", "Agent", false);
		this.AddUnlock("Bartender", "Agent", false);
		this.AddUnlock("Businessman", "Agent", false);
		this.AddUnlock("Cannibal", "Agent", false);
		this.AddUnlock("Comedian", "Agent", false);
		this.AddUnlock("Cop", "Agent", false);
		this.AddUnlock("Doctor", "Agent", true);
		this.AddUnlock("Gangbanger", "Agent", true);
		this.AddUnlock("GangbangerB", "Agent", false);
		this.AddUnlock("Gorilla", "Agent", false);
		this.AddUnlock("Hacker", "Agent", true);
		this.AddUnlock("Hobo", "Agent", true);
		this.AddUnlock("Scientist", "Agent", false);
		this.AddUnlock("ShapeShifter", "Agent", false);
		this.AddUnlock("Shopkeeper", "Agent", false);
		this.AddUnlock("Slavemaster", "Agent", false);
		this.AddUnlock("Soldier", "Agent", true);
		this.AddUnlock("Thief", "Agent", true);
		this.AddUnlock("Vampire", "Agent", false);
		this.AddUnlock("Werewolf", "Agent", false);
		this.AddUnlock("Wrestler", "Agent", false);
		this.AddUnlock("Zombie", "Agent", false);
		this.AddUnlock("Actor_Q", "BigQuest", true);
		this.AddUnlock("Alien_Q", "BigQuest", true);
		this.AddUnlock("Artist_Q", "BigQuest", true);
		this.AddUnlock("Assassin_Q", "BigQuest", true);
		this.AddUnlock("Athlete_Q", "BigQuest", true);
		this.AddUnlock("Bartender_Q", "BigQuest", true);
		this.AddUnlock("Bouncer_Q", "BigQuest", true);
		this.AddUnlock("Businessman_Q", "BigQuest", true);
		this.AddUnlock("Cannibal_Q", "BigQuest", true);
		this.AddUnlock("Caveman_Q", "BigQuest", true);
		this.AddUnlock("Celebrity_Q", "BigQuest", true);
		this.AddUnlock("Comedian_Q", "BigQuest", true);
		this.AddUnlock("Cop_Q", "BigQuest", true);
		this.AddUnlock("Cop2_Q", "BigQuest", true);
		this.AddUnlock("Doctor_Q", "BigQuest", true);
		this.AddUnlock("DrugDealer_Q", "BigQuest", true);
		this.AddUnlock("Farmer_Q", "BigQuest", true);
		this.AddUnlock("Firefighter_Q", "BigQuest", true);
		this.AddUnlock("Gangbanger_Q", "BigQuest", true);
		this.AddUnlock("GangbangerB_Q", "BigQuest", true);
		this.AddUnlock("Ghost_Q", "BigQuest", true);
		this.AddUnlock("Gorilla_Q", "BigQuest", true);
		this.AddUnlock("Guard_Q", "BigQuest", true);
		this.AddUnlock("Hacker_Q", "BigQuest", true);
		this.AddUnlock("Hobo_Q", "BigQuest", true);
		this.AddUnlock("Janitor_Q", "BigQuest", true);
		this.AddUnlock("Judge_Q", "BigQuest", true);
		this.AddUnlock("Lawyer_Q", "BigQuest", true);
		this.AddUnlock("Magician_Q", "BigQuest", true);
		this.AddUnlock("Mortician_Q", "BigQuest", true);
		this.AddUnlock("Musician_Q", "BigQuest", true);
		this.AddUnlock("OfficeDrone_Q", "BigQuest", true);
		this.AddUnlock("Pastor_Q", "BigQuest", true);
		this.AddUnlock("Pimp_Q", "BigQuest", true);
		this.AddUnlock("Politician_Q", "BigQuest", true);
		this.AddUnlock("Prostitute_Q", "BigQuest", true);
		this.AddUnlock("Reporter_Q", "BigQuest", true);
		this.AddUnlock("ResistanceLeader_Q", "BigQuest", true);
		this.AddUnlock("Robot_Q", "BigQuest", true);
		this.AddUnlock("Scientist_Q", "BigQuest", true);
		this.AddUnlock("ShapeShifter_Q", "BigQuest", true);
		this.AddUnlock("Shopkeeper_Q", "BigQuest", true);
		this.AddUnlock("Slave_Q", "BigQuest", true);
		this.AddUnlock("Slavemaster_Q", "BigQuest", true);
		this.AddUnlock("Soldier_Q", "BigQuest", true);
		this.AddUnlock("Thief_Q", "BigQuest", true);
		this.AddUnlock("Vampire_Q", "BigQuest", true);
		this.AddUnlock("Werewolf_Q", "BigQuest", true);
		this.AddUnlock("Worker_Q", "BigQuest", true);
		this.AddUnlock("Wrestler_Q", "BigQuest", true);
		this.AddUnlock("Zombie_Q", "BigQuest", true);
		this.AddUnlock("Bite", "Ability", true);
		this.AddUnlock("Cannibalize", "Ability", true);
		this.AddUnlock("Charge", "Ability", true);
		this.AddUnlock("ChloroformHankie", "Ability", true);
		this.AddUnlock("Enslave", "Ability", true);
		this.AddUnlock("Handcuffs", "Ability", true);
		this.AddUnlock("InvisibleLimitedItem", "Ability", true);
		this.AddUnlock("Joke", "Ability", true);
		this.AddUnlock("Laptop", "Ability", true);
		this.AddUnlock("Lunge", "Ability", true);
		this.AddUnlock("StealingGlove", "Ability", true);
		this.AddUnlock("Toss", "Ability", true);
		this.AddUnlock("WerewolfTransform", "Ability", true);
		this.AddUnlock("ZombieSpit", "Ability", true);
		int num = 2;
		int num2 = 5;
		int num3 = 7;
		int num4 = 10;
		int num5 = 15;
		int num6 = 2;
		int num7 = 3;
		int num8 = 5;
		int num9 = 7;
		int num10 = 10;
		Unlock unlock3 = new Unlock("BloodyMess", "Trait", true);
		Unlock unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("MoreKnockingThroughWalls", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("DontHitAligned", "Trait", false, num);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("DontHitOwnKind", "Trait", false, num2);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("DontHitAligned");
		unlock3 = new Unlock("KnockbackLess", "Trait", false, num);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("IncreasedCritChance", "Trait", false, num);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("ChanceToSlowEnemies", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("IncreasedCritChance");
		unlock3 = new Unlock("FastWhenHealthLow", "Trait", false, num4);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("ChanceToSlowEnemies");
		unlock3 = new Unlock("MoreDamageWhenHealthLow", "Trait", false, num4);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("FastWhenHealthLow");
		unlock3 = new Unlock("Backstabber", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("FastMelee", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("ChanceToKnockWeapons", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("StrongFists", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("MeleeLastLonger", "Trait", false, num4);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("LongLunge", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("MeleeLastLonger");
		unlock3 = new Unlock("MeleeMobility", "Trait", false, num4);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("LongLunge");
		unlock3 = new Unlock("HardToShoot", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("BigBullets", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("OperateQuickly", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("DontTriggerFloorHazards", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("IgnoreLasers", "Trait", false, num);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("DontTriggerFloorHazards");
		unlock3 = new Unlock("HardToSeeFromDistance", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("NoOwnCheckOnBreak", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("NoStealPenalty", "Trait", false, num4);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("NoOwnCheckOnBreak");
		unlock3 = new Unlock("SleepKiller", "Trait", false, num5);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("GoodTrader", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("LowCostJobs", "Trait", false, num2);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("GoodTrader");
		unlock3 = new Unlock("FollowersExtraHealth", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("MedicalProfessional", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("RegenerateHealthWhenLow", "Trait", false, num5);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("MedicalProfessional");
		unlock3 = new Unlock("ScareEnemiesEasier", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("MoreFollowers", "Trait", false, num);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("StartWithFollowers", "Trait", false, num3);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("MoreFollowers");
		unlock3 = new Unlock("GenericAgentsAligned", "Trait", false, num4);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.prerequisites.Add("StartWithFollowers");
		unlock3 = new Unlock("IdentifyScience", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("StatusEffectsLonger", "Trait", false, num2);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("MapFilled", "Trait", true);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.notOnClient = true;
		unlock3 = new Unlock("MoreSkillPoints", "Trait", false, num5);
		unlock4 = this.AddUnlock(unlock3);
		this.AddUnlock("DidSomethingCool", "Achievement", false);
		this.AddUnlock("DidSomethingCool2", "Achievement", false);
		Unlock unlock5 = new Unlock("Shotgun", "Item", true, 0, num7);
		Unlock unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("MachineGun", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("RocketLauncher", "Item", false, num5, num10);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("MachineGun");
		unlock5 = new Unlock("Flamethrower", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("RocketLauncher");
		unlock5 = new Unlock("LeafBlower", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("ShrinkRay", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("LeafBlower");
		unlock5 = new Unlock("WaterPistol", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("ShrinkRay");
		unlock5 = new Unlock("Grenade", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("GrenadeEMP", "Item", false, num, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("GrenadeDizzy", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("LandMine", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("GrenadeEMP");
		unlock6.prerequisites.Add("GrenadeDizzy");
		unlock5 = new Unlock("ParalyzerTrap", "Item", false, num, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("BearTrap", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("ParalyzerTrap");
		unlock5 = new Unlock("DoorDetonator", "Item", true, 0, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("OilContainer", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("TimeBomb", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("DoorDetonator");
		unlock5 = new Unlock("Sword", "Item", true, 0, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Sledgehammer", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Sword");
		unlock5 = new Unlock("BraceletStrength", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Sledgehammer");
		unlock5 = new Unlock("MeleeDurabilityDoubler", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("HardHat", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("GasMask", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("BulletproofVest", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("ArmorDurabilityDoubler", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("MeleeDurabilityDoubler");
		unlock5 = new Unlock("Lockpick", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("HackingTool", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Silencer", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("AccuracyMod", "Item", false, num, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Silencer");
		unlock5 = new Unlock("IdentifyWand", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("CritterUpper", "Item", true, 0, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("ElectroPill", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Giantizer", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("ElectroPill");
		unlock5 = new Unlock("Shrinker", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Giantizer");
		unlock5 = new Unlock("KillerThrower", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("RagePoison", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Giantizer");
		unlock5 = new Unlock("CyanidePill", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("KillerThrower");
		unlock6.prerequisites.Add("RagePoison");
		unlock5 = new Unlock("Cologne", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("FourLeafClover", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("CubeOfLampey", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("AmmoStealer", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("AmmoProcessor", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("AmmoStealer");
		unlock5 = new Unlock("KillProfiterAmmo", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("AmmoProcessor");
		unlock6.prerequisites.Add("AmmoStealer");
		unlock5 = new Unlock("MiniFridge", "Item", true, 0, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("FoodProcessor", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("KillProfiterHealth", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("FoodProcessor");
		unlock5 = new Unlock("QuickEscapeTeleporter", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("ResurrectionShampoo", "Item", false, num5, num10);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("QuickEscapeTeleporter");
		unlock6.prerequisites.Add("KillProfiterHealth");
		unlock5 = new Unlock("CardboardBox", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("HologramItem", "Item", false, num, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("WindowCutter", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("HearingBlocker", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Blindenizer", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("HearingBlocker");
		unlock5 = new Unlock("WallBypasser", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("HologramItem");
		unlock5 = new Unlock("SafeBuster", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("WindowCutter");
		unlock5 = new Unlock("SlaveHelmetRemover", "Item", false, num, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("SkeletonKey", "Item", false, num4, num9);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("WallBypasser");
		unlock6.prerequisites.Add("WindowCutter");
		unlock5 = new Unlock("FreeItemVoucher", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("HiringVoucher", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("KillProfiter", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("HiringVoucher");
		unlock5 = new Unlock("Boombox", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Hypnotizer", "Item", false, num, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Hypnotizer2", "Item", false, num2, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Hypnotizer");
		unlock5 = new Unlock("Haterator", "Item", false, num3, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Hypnotizer2");
		unlock5 = new Unlock("FriendPhone", "Item", false, num5, num10);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Boombox");
		unlock5 = new Unlock("Cigarettes", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("CigaretteLighter", "Item", true, 0, num6);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Cocaine", "Item", true, 0, num7);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("TranquilizerGun", "Item", true, 0, num8);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Taser", "Item", true, 0, num8);
		unlock6 = this.AddUnlock(unlock5);
		GameController.gameController.sessionDataBig.extraUnlocks.Clear();
		GameController.gameController.sessionDataBig.agentUnlocks.Clear();
		GameController.gameController.sessionDataBig.homeBaseUnlocks.Clear();
		GameController.gameController.sessionDataBig.bigQuestUnlocks.Clear();
		GameController.gameController.sessionDataBig.challengeUnlocks.Clear();
		GameController.gameController.sessionDataBig.floorUnlocks.Clear();
		GameController.gameController.sessionDataBig.traitUnlocks.Clear();
		GameController.gameController.sessionDataBig.abilityUnlocks.Clear();
		GameController.gameController.sessionDataBig.itemUnlocks.Clear();
		GameController.gameController.sessionDataBig.loadoutUnlocks.Clear();
		GameController.gameController.sessionDataBig.achievementUnlocks.Clear();
		Unlock.extraCount = 0;
		Unlock.homeBaseCount = 0;
		Unlock.agentCount = 0;
		Unlock.bigQuestCount = 0;
		Unlock.challengeCount = 0;
		Unlock.floorCount = 0;
		Unlock.traitCount = 0;
		Unlock.abilityCount = 0;
		Unlock.itemCount = 0;
		Unlock.loadoutCount = 0;
		Unlock.achievementCount = 0;
		foreach (Unlock unlock7 in this.gc.sessionDataBig.unlocks)
		{
			string unlockType = unlock7.unlockType;
			switch (unlockType)
			{
			case "Extra":
				GameController.gameController.sessionDataBig.extraUnlocks.Add(unlock7);
				Unlock.extraCount++;
				break;
			case "HomeBase":
				GameController.gameController.sessionDataBig.homeBaseUnlocks.Add(unlock7);
				Unlock.homeBaseCount++;
				break;
			case "Agent":
				GameController.gameController.sessionDataBig.agentUnlocks.Add(unlock7);
				Unlock.agentCount++;
				break;
			case "BigQuest":
				GameController.gameController.sessionDataBig.bigQuestUnlocks.Add(unlock7);
				Unlock.bigQuestCount++;
				break;
			case "Challenge":
				GameController.gameController.sessionDataBig.challengeUnlocks.Add(unlock7);
				Unlock.challengeCount++;
				break;
			case "Floor":
				GameController.gameController.sessionDataBig.floorUnlocks.Add(unlock7);
				Unlock.floorCount++;
				break;
			case "Trait":
				GameController.gameController.sessionDataBig.traitUnlocks.Add(unlock7);
				Unlock.traitCount++;
				break;
			case "Ability":
				GameController.gameController.sessionDataBig.abilityUnlocks.Add(unlock7);
				Unlock.abilityCount++;
				break;
			case "Item":
				GameController.gameController.sessionDataBig.itemUnlocks.Add(unlock7);
				Unlock.itemCount++;
				break;
			case "Loadout":
				GameController.gameController.sessionDataBig.loadoutUnlocks.Add(unlock7);
				Unlock.loadoutCount++;
				break;
			case "Achievement":
				GameController.gameController.sessionDataBig.achievementUnlocks.Add(unlock7);
				Unlock.achievementCount++;
				break;
			}
		}
		if (SteamManager.Initialized)
		{
			foreach (Unlock unlock8 in this.gc.sessionDataBig.unlocks)
			{
				if (unlock8.unlocked)
				{
					if (unlock8.unlockType == "Agent" || unlock8.unlockType == "Floor")
					{
						this.SetAchievement(unlock8.unlockType + "_" + unlock8.unlockName);
					}
					else if (unlock8.unlockType == "Extra")
					{
						this.SetAchievement(unlock8.unlockName);
					}
				}
			}
		}
	}

	public bool UnlockProgressCompleted(Unlock myUnlock)
	{
		string unlockName = myUnlock.unlockName;
		switch (unlockName)
		{
		case "NewCharacterEveryLevel":
			if (myUnlock.progressCount >= 5)
			{
				return true;
			}
			break;
		case "Cop":
			if (myUnlock.progressCount >= 3)
			{
				return true;
			}
			break;
		case "Scientist":
			if (myUnlock.progressCount >= 5)
			{
				return true;
			}
			break;
		case "ShapeShifter":
			if (myUnlock.progressList.Count >= 5)
			{
				return true;
			}
			break;
		case "Shopkeeper":
			if (myUnlock.progressCount >= 1500)
			{
				return true;
			}
			break;
		case "Slavemaster":
			if (myUnlock.progressCount >= this.slavemasterUnlockAmount)
			{
				return true;
			}
			break;
		case "Floor2":
			if (myUnlock.progressList.Count >= 5)
			{
				return true;
			}
			break;
		case "Floor3":
			if (myUnlock.progressList.Count >= 5)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public string GetSpecialUnlockInfo(string unlockName, Unlock myUnlock)
	{
		string text = string.Empty;
		switch (unlockName)
		{
		case "Endless":
			text = this.gc.nameDB.GetName("CompleteGame", "Unlock");
			break;
		case "EveryoneHatesYou":
			text = this.gc.nameDB.GetName("MakeEveryoneHateYou", "Unlock");
			break;
		case "NewCharacterEveryLevel":
		{
			text = this.gc.nameDB.GetName("Unlock", "Unlock") + " " + this.gc.nameDB.GetName("Characters", "Unlock") + " x5";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\n\n<color=cyan>",
				this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
				"</color>\n",
				myUnlock.progressCount,
				" / 5"
			});
			break;
		}
		case "RocketLaunchers":
			text = this.gc.nameDB.GetName("CompleteGameWith", "Unlock") + ":\n" + this.gc.nameDB.GetName("NoMelee", "Unlock");
			break;
		case "TimeLimit2":
			text = this.gc.nameDB.GetName("CompleteGameWith", "Unlock") + ":\n" + this.gc.nameDB.GetName("TimeLimit", "Unlock");
			break;
		case "TimeLimitQuestsGiveMoreTime":
			text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + ":\n" + this.gc.nameDB.GetName("TimeLimit", "Unlock");
			break;
		case "Assassin":
			text = string.Concat(new string[]
			{
				this.gc.nameDB.GetName("CompleteAnyFloor", "Unlock"),
				"\n",
				this.gc.nameDB.GetName("WithoutKillingAnyone", "Unlock"),
				"\n",
				this.gc.nameDB.GetName("WithoutAlertingAnyone", "Unlock")
			});
			break;
		case "Athlete":
			text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + "\n" + this.gc.nameDB.GetName("StatsDestruction", "Interface") + " 75";
			break;
		case "Bartender":
			text = string.Concat(new object[]
			{
				this.gc.nameDB.GetName("Drink", "Unlock"),
				"\n",
				this.gc.nameDB.GetName("AlcoholicBeverages", "Unlock"),
				" x",
				this.bartenderUnlockAmount,
				"\n",
				this.gc.nameDB.GetName("InSingleGame", "Unlock")
			});
			break;
		case "Businessman":
			text = this.gc.nameDB.GetName("Find", "Unlock") + ":\n$500\n" + this.gc.nameDB.GetName("InSingleGame", "Unlock");
			break;
		case "Cannibal":
			text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + "\n20 " + this.gc.nameDB.GetName("StatsKilled", "Interface");
			break;
		case "Comedian":
			text = this.gc.nameDB.GetName("KillWithYourselfIncluded", "Unlock") + " " + this.gc.nameDB.GetName("BananaPeel", "Item");
			break;
		case "Cop":
		{
			text = this.gc.nameDB.GetName("Bribe", "Interface") + " " + this.gc.nameDB.GetName("Cop", "Agent") + " x3";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\n\n<color=cyan>",
				this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
				"</color>\n",
				myUnlock.progressCount,
				" / 3"
			});
			break;
		}
		case "GangbangerB":
			text = string.Concat(new object[]
			{
				this.gc.nameDB.GetName("Kill", "Interface"),
				"\n",
				this.gc.nameDB.GetName("Gangbanger", "Agent"),
				" x",
				this.gangbangerUnlockAmount,
				"\n",
				this.gc.nameDB.GetName("InSingleGame", "Unlock")
			});
			break;
		case "Gorilla":
			text = this.gc.nameDB.GetName("FreeFromCage", "Unlock");
			break;
		case "Scientist":
		{
			text = this.gc.nameDB.GetName("Poison", "Unlock") + "\n" + this.gc.nameDB.GetName("AirConditioner", "Object") + " x5";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\n\n<color=cyan>",
				this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
				"</color>\n",
				myUnlock.progressCount,
				" / 5"
			});
			break;
		}
		case "ShapeShifter":
		{
			text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + "\n5 " + this.gc.nameDB.GetName("Characters", "Unlock");
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\n\n<color=cyan>",
				this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
				"</color>\n",
				myUnlock.progressList.Count,
				" / 5"
			});
			for (int i = 0; i < myUnlock.progressList.Count; i++)
			{
				text = text + "\n" + this.gc.nameDB.GetName(myUnlock.progressList[i], "Agent");
			}
			break;
		}
		case "Shopkeeper":
		{
			text = this.gc.nameDB.GetName("Spend", "Unlock") + " $1500";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\n\n<color=cyan>",
				this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
				"</color>\n$",
				myUnlock.progressCount,
				" / $1500"
			});
			break;
		}
		case "Slavemaster":
		{
			text = string.Concat(new object[]
			{
				this.gc.nameDB.GetName("Purchase", "Unlock"),
				"\n",
				this.gc.nameDB.GetName("Slave", "Agent"),
				" x",
				this.slavemasterUnlockAmount
			});
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\n\n<color=cyan>",
				this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
				"</color>\n",
				myUnlock.progressCount,
				" / ",
				this.slavemasterUnlockAmount
			});
			break;
		}
		case "Vampire":
			text = string.Concat(new object[]
			{
				this.gc.nameDB.GetName("Destroy", "Unlock"),
				"\n",
				this.gc.nameDB.GetName("Gravestone", "Object"),
				" x",
				this.gravestoneUnlockAmount,
				"\n",
				this.gc.nameDB.GetName("InSingleGame", "Unlock")
			});
			break;
		case "Werewolf":
			text = this.gc.nameDB.GetName("D_KillGhost", "Unlock");
			break;
		case "Wrestler":
			text = this.gc.nameDB.GetName("CompleteFloor1", "Unlock") + "\n" + this.gc.nameDB.GetName("UsingOnlyFists", "Unlock");
			break;
		case "Zombie":
			text = this.gc.nameDB.GetName("CompleteFloor1With", "Unlock") + "\n" + this.gc.nameDB.GetName("Vampire", "Agent");
			break;
		case "Floor2":
		{
			text = this.gc.nameDB.GetName("CompleteFloor1With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("Characters", "Unlock");
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\n\n<color=cyan>",
				this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
				"</color>\n",
				myUnlock.progressList.Count,
				" / 5"
			});
			for (int j = 0; j < myUnlock.progressList.Count; j++)
			{
				text = text + "\n" + this.gc.nameDB.GetName(myUnlock.progressList[j], "Agent");
			}
			break;
		}
		case "Floor3":
		{
			text = this.gc.nameDB.GetName("CompleteFloor2With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("Characters", "Unlock");
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\n\n<color=cyan>",
				this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
				"</color>\n",
				myUnlock.progressList.Count,
				" / 5"
			});
			for (int k = 0; k < myUnlock.progressList.Count; k++)
			{
				text = text + "\n" + this.gc.nameDB.GetName(myUnlock.progressList[k], "Agent");
			}
			break;
		}
		case "Floor4":
			text = this.gc.nameDB.GetName("ComingSoon", "Interface");
			break;
		case "Floor5":
			text = this.gc.nameDB.GetName("ComingSoon", "Interface");
			break;
		}
		return text;
	}

	public void UnlockEverything()
	{
		if (this.gc.sessionDataBig.unlocks.Count == 0)
		{
			this.LoadInitialUnlocks();
		}
		foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
		{
			unlock.unlocked = true;
		}
	}
}
