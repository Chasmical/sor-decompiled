using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using UnityEngine;

public class Unlocks : MonoBehaviour
{
	private GameController gc;

	public List<string> buildsToBeCleared = new List<string>();

	public List<string> resetCertainAbilities = new List<string>();

	private bool doResetCertainAbilities;

	public bool retrievedUserStatsAndAchievementsGog;

	public int gangbangerUnlockAmount;

	public int gravestoneUnlockAmount;

	public int fireUnlockAmount;

	public int bartenderUnlockAmount;

	public int slavemasterUnlockAmount;

	public int werewolfUnlockAmount;

	public bool savingUnlockData;

	public List<Unlock> tempUnlocks = new List<Unlock>();

	private bool loadedInitialUnlocks;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gangbangerUnlockAmount = 10;
		this.gravestoneUnlockAmount = 20;
		this.fireUnlockAmount = 5;
		this.bartenderUnlockAmount = 10;
		this.slavemasterUnlockAmount = 4;
		this.werewolfUnlockAmount = 10;
	}

	public void ResetStaticVars()
	{
		Unlock.extraCount = 0;
		Unlock.homeBaseCount = 0;
		Unlock.agentCount = 0;
		Unlock.bigQuestCount = 0;
		Unlock.challengeCount = 0;
		Unlock.floorCount = 0;
		Unlock.traitCount = 0;
		Unlock.traitCountCharacterCreation = 0;
		Unlock.abilityCount = 0;
		Unlock.itemCount = 0;
		Unlock.itemCountCharacterCreation = 0;
		Unlock.itemCountFree = 0;
		Unlock.loadoutCount = 0;
		Unlock.achievementCount = 0;
	}

	public void SetAchievement(string achievementName)
	{
		if (this.CanDoUnlocks())
		{
			if (this.gc.consoleVersion)
			{
				this.gc.consoleFunctions.SetAchievement(achievementName);
			}
			else if (this.gc.steamGog.Initialized())
			{
				this.gc.steamGog.SetAchievement(achievementName);
				this.gc.steamGog.StoreStats();
			}
		}
	}

	public void ClearAchievement(string achievementName)
	{
		if (this.gc.consoleVersion)
		{
			this.gc.consoleFunctions.RemoveAchievement(achievementName);
		}
		else if (this.gc.sessionDataBig.usingSteam && this.gc.steamGog.Initialized())
		{
			this.gc.steamGog.ClearAchievement(achievementName);
			this.gc.steamGog.StoreStats();
		}
	}

	public void ClearAchievementLight(string achievementName)
	{
		if (this.gc.consoleVersion)
		{
			this.gc.consoleFunctions.RemoveAchievement(achievementName);
		}
		else if (this.gc.steamGog.Initialized())
		{
			this.gc.steamGog.ClearAchievement(achievementName);
		}
	}

	public void ClearAllAchievements()
	{
		this.ClearAchievementLight("CompleteAnyLevel");
		this.ClearAchievementLight("CompleteLevel1");
		this.ClearAchievementLight("CompleteLevel2");
		this.ClearAchievementLight("CompleteLevel3");
		this.ClearAchievementLight("CompleteLevel4");
		this.ClearAchievementLight("CompleteLevel5");
		this.ClearAchievementLight("CompleteLevel6");
		this.ClearAchievementLight("WinElection");
		this.ClearAchievementLight("KillMayor");
		this.ClearAchievementLight("NonViolentWin");
		this.ClearAchievementLight("BadEnding");
		this.ClearAchievementLight("CompleteAnyBigQuest");
		this.ClearAchievementLight("Floor_Floor2");
		this.ClearAchievementLight("Floor_Floor3");
		this.ClearAchievementLight("Floor_Floor4");
		this.ClearAchievementLight("Floor_Floor5");
		this.ClearAchievementLight("CompleteTutorial");
		this.ClearAchievementLight("Agent_GangbangerB");
		this.ClearAchievementLight("Agent_Zombie");
		this.ClearAchievementLight("Agent_Comedian");
		this.ClearAchievementLight("Agent_Businessman");
		this.ClearAchievementLight("Agent_Shopkeeper");
		this.ClearAchievementLight("Agent_Assassin");
		this.ClearAchievementLight("Agent_Athlete");
		this.ClearAchievementLight("Agent_Bartender");
		this.ClearAchievementLight("Agent_Cop");
		this.ClearAchievementLight("Agent_Gorilla");
		this.ClearAchievementLight("Agent_Scientist");
		this.ClearAchievementLight("Agent_ShapeShifter");
		this.ClearAchievementLight("Agent_Vampire");
		this.ClearAchievementLight("Agent_Werewolf");
		this.ClearAchievementLight("Agent_Wrestler");
		this.ClearAchievementLight("Agent_Cannibal");
		this.ClearAchievementLight("Agent_Slavemaster");
		this.ClearAchievementLight("Agent_Firefighter");
		this.ClearAchievementLight("Agent_Mafia");
		this.ClearAchievementLight("Agent_RobotPlayer");
		if (this.gc.dcContent)
		{
		}
		if (this.gc.releaseReady)
		{
			this.ClearAchievementLight("KilledKillerRobot");
			this.ClearAchievementLight("FoundAlien");
			this.ClearAchievementLight("RefrigeratorRun");
			this.ClearAchievementLight("KillVampireAsWerewolf");
			this.ClearAchievementLight("FallOffLevelEdge");
			this.ClearAchievementLight("CreateCustomCharacter");
			this.ClearAchievementLight("PutResurrectionInWater");
			this.ClearAchievementLight("HaveFourStatusEffects");
			this.ClearAchievementLight("EnslaveSlavemaster");
			this.ClearAchievementLight("WinArenaFight");
			this.ClearAchievementLight("KillEveryoneInLevel");
			this.ClearAchievementLight("AskNPCLeaveLevel");
			this.ClearAchievementLight("KillWithGravestone");
			this.ClearAchievementLight("GiveCyanideCocktail");
			this.ClearAchievementLight("ElectrocuteInWater");
		}
		if (!this.gc.consoleVersion)
		{
			if (this.gc.sessionDataBig.usingSteam && this.gc.steamGog.Initialized())
			{
				this.gc.steamGog.StoreStats();
			}
		}
	}

	public void SetPlayerStat(string statName, int statNum)
	{
		if (this.gc.consoleVersion)
		{
			this.gc.consoleFunctions.SetPlayerStat(statName, statNum);
		}
	}

	public void DoUnlockEarly(string unlockName, string unlockType)
	{
		if (this.gc.releaseReady)
		{
			this.DoUnlock(unlockName, unlockType);
		}
	}

	public void DoUnlockEarly2(string unlockName, string unlockType)
	{
		if (this.gc.dcContent)
		{
			this.DoUnlock(unlockName, unlockType);
		}
	}

	public void DoUnlockProgressEarly(string unlockName, string unlockType, int progressCountAddition)
	{
		if (this.gc.dcContent)
		{
			this.DoUnlockProgress(unlockName, unlockType, progressCountAddition);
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
					if ((unlock.unlockType == "Agent" || unlock.unlockType == "Challenge" || unlock.unlockType == "Floor") && this.gc.loadComplete)
					{
						this.gc.mainGUI.questNotification.addTimeForNotifications++;
						Debug.Log("QUEST NOTIFICATION UNLOCK " + unlockName + " - " + unlockType);
						base.StartCoroutine(this.gc.mainGUI.questNotification.Unlock(unlock.unlockType, unlock.unlockName, null));
					}
					if (unlock.unlockType == "Agent")
					{
						if (this.gc.loadComplete)
						{
							this.gc.mainGUI.characterSelectScript.UnlockAgent(unlockName);
						}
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
					if (this.gc.multiplayerMode)
					{
						this.SaveUnlockData();
					}
					else
					{
						this.SaveUnlockData(true);
					}
					break;
				}
			}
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
						this.SaveUnlockData(true);
					}
				}
			}
		}
	}

	public bool CharactersExceed()
	{
		if (this.gc.levelType != "HomeBase")
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].customCharacterData != null && this.gc.playerAgentList[i].customCharacterData.exceededPoints)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CanDoUnlocks()
	{
		return (!(this.gc.levelType != "HomeBase") || !this.CharactersExceed()) && !this.gc.freeVersion && !this.gc.demoMode && !this.gc.levelEditing && !this.gc.wasLevelEditing && !this.gc.customLevel && !this.gc.customRandomLevel && !this.gc.customCampaign && ((!this.gc.challenges.Contains("Sandbox") || !(this.gc.levelType != "HomeBase")) && (!this.gc.sessionDataBig.dailyRun || !(this.gc.sessionDataBig.lastDailyRun == this.gc.sessionDataBig.dailyRunSeed)));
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

	public bool IsUnlockedAndActive(string unlockName, string unlockType)
	{
		foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
		{
			if (unlock.unlockName == unlockName && unlock.unlockType == unlockType)
			{
				if (unlock.unlocked && !unlock.notActive)
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public bool HasUnlock(string unlockName, string unlockType)
	{
		foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
		{
			if (unlock.unlockName == unlockName && unlock.unlockType == unlockType)
			{
				return true;
			}
		}
		return false;
	}

	public bool isBigQuestCompleted(string agentName)
	{
		return this.IsUnlocked(agentName + "_BQ", "BigQuest");
	}

	public void SaveUnlockData()
	{
		this.SaveUnlockData(false);
	}

	public void SaveUnlockData(bool consoleCheck)
	{
		if (consoleCheck && this.gc.consoleVersion)
		{
			return;
		}
		if (!this.savingUnlockData && !this.gc.debugMode)
		{
			this.savingUnlockData = true;
			base.StartCoroutine(this.SaveUnlockData2());
		}
	}

	public IEnumerator SaveUnlockData2()
	{
		yield return new WaitForEndOfFrame();
		this.savingUnlockData = false;
		try
		{
			bool flag = true;
			string text = Application.persistentDataPath;
			if (!this.gc.consoleVersion || this.gc.fakeConsole)
			{
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/"))
					{
						Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/");
					}
				}
				if (!Directory.Exists(text + "/CloudData/"))
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/CloudData/");
				}
				if (!Directory.Exists(text + "/CloudData/"))
				{
					Debug.LogError("Could not create directory");
					flag = false;
				}
			}
			if (flag)
			{
				this.gc = GameController.gameController;
				UnlockSaveData unlockSaveData = new UnlockSaveData();
				unlockSaveData.unlocks = this.gc.sessionDataBig.unlocks;
				unlockSaveData.highScores = this.gc.sessionDataBig.highScores;
				unlockSaveData.customCharacterSlots = this.gc.sessionDataBig.customCharacterSlots;
				try
				{
					unlockSaveData.storedItem = this.gc.sessionDataBig.storedItem;
				}
				catch
				{
				}
				try
				{
					unlockSaveData.storedItem2 = this.gc.sessionDataBig.storedItem2;
					unlockSaveData.storedItem3 = this.gc.sessionDataBig.storedItem3;
					unlockSaveData.storedItem4 = this.gc.sessionDataBig.storedItem4;
					unlockSaveData.storedItem5 = this.gc.sessionDataBig.storedItem5;
				}
				catch
				{
				}
				unlockSaveData.totalDeaths = this.gc.sessionDataBig.totalDeaths;
				unlockSaveData.totalWins = this.gc.sessionDataBig.totalWins;
				try
				{
					unlockSaveData.totalGamesPlayed = this.gc.sessionDataBig.totalGamesPlayed;
				}
				catch
				{
				}
				unlockSaveData.nuggets = this.gc.sessionDataBig.nuggets;
				unlockSaveData.lastDailyRun = this.gc.sessionDataBig.lastDailyRun;
				unlockSaveData.finishedTutorial = this.gc.sessionDataBig.finishedTutorial;
				unlockSaveData.viewedReadThis = this.gc.sessionDataBig.viewedReadThis;
				unlockSaveData.currentVersion = this.gc.version;
				try
				{
					unlockSaveData.loadoutList = new List<Unlock>[30];
					for (int i = 0; i < this.gc.sessionDataBig.loadoutList.Length; i++)
					{
						unlockSaveData.loadoutList[i] = new List<Unlock>();
						if (this.gc.sessionDataBig.loadoutList[i] != null)
						{
							for (int j = 0; j < this.gc.sessionDataBig.loadoutList[i].Count; j++)
							{
								Unlock unlock = this.gc.sessionDataBig.loadoutList[i][j];
								unlockSaveData.loadoutList[i].Add(unlock);
							}
						}
					}
				}
				catch
				{
					Debug.LogError("LoadoutList Save Error");
				}
				if (this.gc.consoleVersion)
				{
					try
					{
						unlockSaveData.rewardConfigConsoleList = new List<string>[10];
						unlockSaveData.traitConfigConsoleList = new List<string>[10];
						unlockSaveData.mutatorConfigConsoleList = new List<string>[10];
						for (int k = 0; k < this.gc.sessionDataBig.rewardConfigConsoleList.Length; k++)
						{
							unlockSaveData.rewardConfigConsoleList[k] = new List<string>();
							if (this.gc.sessionDataBig.rewardConfigConsoleList[k] != null)
							{
								for (int l = 0; l < this.gc.sessionDataBig.rewardConfigConsoleList[k].Count; l++)
								{
									string text2 = this.gc.sessionDataBig.rewardConfigConsoleList[k][l];
									unlockSaveData.rewardConfigConsoleList[k].Add(text2);
								}
							}
						}
						for (int m = 0; m < this.gc.sessionDataBig.traitConfigConsoleList.Length; m++)
						{
							unlockSaveData.traitConfigConsoleList[m] = new List<string>();
							if (this.gc.sessionDataBig.traitConfigConsoleList[m] != null)
							{
								for (int n = 0; n < this.gc.sessionDataBig.traitConfigConsoleList[m].Count; n++)
								{
									string text3 = this.gc.sessionDataBig.traitConfigConsoleList[m][n];
									unlockSaveData.traitConfigConsoleList[m].Add(text3);
								}
							}
						}
						for (int num = 0; num < this.gc.sessionDataBig.mutatorConfigConsoleList.Length; num++)
						{
							unlockSaveData.mutatorConfigConsoleList[num] = new List<string>();
							if (this.gc.sessionDataBig.mutatorConfigConsoleList[num] != null)
							{
								for (int num2 = 0; num2 < this.gc.sessionDataBig.mutatorConfigConsoleList[num].Count; num2++)
								{
									string text4 = this.gc.sessionDataBig.mutatorConfigConsoleList[num][num2];
									unlockSaveData.mutatorConfigConsoleList[num].Add(text4);
								}
							}
						}
					}
					catch
					{
						Debug.LogError("ConfigList Save Error");
					}
				}
				Debug.Log("SAVE UNLOCK DATA");
				string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
				if (this.gc.consoleVersion && !this.gc.fakeConsole)
				{
					this.gc.consoleFunctions.SaveData(unlockSaveData, saveSlotText + "GameUnlocks");
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Create(text + "/CloudData/Temp.dat");
					if (!File.Exists(text + "/CloudData/" + saveSlotText + "GameUnlocks.dat"))
					{
						File.Create(text + "/CloudData/" + saveSlotText + "GameUnlocks.dat");
					}
					binaryFormatter.Serialize(fileStream, unlockSaveData);
					fileStream.Close();
					File.Replace(text + "/CloudData/Temp.dat", text + "/CloudData/" + saveSlotText + "GameUnlocks.dat", text + "/BackupData/" + saveSlotText + "BackupGameUnlocks.dat");
					base.StartCoroutine(this.BackupGameUnlocks(text, saveSlotText, unlockSaveData));
					this.gc.steamGog.CloudSave(text + "/CloudData/" + saveSlotText + "GameUnlocks.dat");
				}
			}
		}
		catch
		{
			Debug.LogError("Couldn't save unlock data!");
		}
		yield break;
	}

	private IEnumerator BackupGameUnlocks(string myDataPath, string saveSlot, UnlockSaveData data)
	{
		yield return new WaitForSeconds(1.5f);
		BinaryFormatter bf = new BinaryFormatter();
		FileStream file = File.Create(myDataPath + "/BackupData/Temp.dat");
		bf.Serialize(file, data);
		file.Close();
		File.Replace(myDataPath + "/BackupData/Temp.dat", myDataPath + "/BackupData/" + saveSlot + "BackupGameUnlocks.dat", myDataPath + "/BackupData/" + saveSlot + "BackupGameUnlocks2.dat");
		yield break;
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
		this.buildsToBeCleared.Add("Free 31");
		this.buildsToBeCleared.Add("Free 36");
		this.buildsToBeCleared.Add("Free 55");
		this.resetCertainAbilities.Add("Alpha 29");
		this.resetCertainAbilities.Add("Alpha 29b");
		this.resetCertainAbilities.Add("Alpha 29c");
		this.resetCertainAbilities.Add("Alpha 29d");
		this.resetCertainAbilities.Add("Alpha 29e");
		this.resetCertainAbilities.Add("Alpha 29f");
		this.resetCertainAbilities.Add("Alpha 29f1");
		this.resetCertainAbilities.Add("Alpha 29f2");
		this.resetCertainAbilities.Add("Alpha 29f3");
		this.resetCertainAbilities.Add("Alpha 29f4");
		this.resetCertainAbilities.Add("Alpha 29g");
		this.resetCertainAbilities.Add("Alpha 29g1");
		this.resetCertainAbilities.Add("Alpha 29g2");
		this.resetCertainAbilities.Add("Alpha 29g3");
		this.resetCertainAbilities.Add("Alpha 29g4");
	}

	public void LoadUnlockData(bool secondTry)
	{
		this.gc = GameController.gameController;
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		string text = "/CloudData/" + saveSlotText + "GameUnlocks.dat";
		if (secondTry)
		{
			text = "/BackupData/" + saveSlotText + "BackupGameUnlocks2.dat";
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.LoadData(saveSlotText + "GameUnlocks", "LoadUnlockData", secondTry);
		}
		else
		{
			string text2 = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
			{
				text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (File.Exists(text2 + text))
			{
				this.LoadUnlockData2(secondTry, true, null);
			}
			else
			{
				this.LoadUnlockData2(secondTry, false, null);
			}
		}
	}

	public void LoadUnlockData2(bool secondTry, bool foundFile, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		string text = "/CloudData/" + saveSlotText + "GameUnlocks.dat";
		if (secondTry)
		{
			text = "/BackupData/" + saveSlotText + "BackupGameUnlocks2.dat";
		}
		this.gc.sessionDataBig.loadedUnlockData = true;
		if (foundFile)
		{
			try
			{
				UnlockSaveData unlockSaveData = null;
				if (this.gc.consoleVersion && !this.gc.fakeConsole)
				{
					unlockSaveData = (UnlockSaveData)mySaveObject;
				}
				else
				{
					string text2 = Application.persistentDataPath;
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
					{
						text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text2 + text, FileMode.Open);
					unlockSaveData = (UnlockSaveData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
				this.tempUnlocks = unlockSaveData.unlocks;
				string currentVersion = unlockSaveData.currentVersion;
				if (currentVersion != this.gc.version && (this.buildsToBeCleared.Contains(currentVersion) || currentVersion == null))
				{
					this.tempUnlocks.Clear();
				}
				if (currentVersion != this.gc.version && this.resetCertainAbilities.Contains(currentVersion))
				{
					this.doResetCertainAbilities = true;
				}
				if (currentVersion != null)
				{
					this.gc.sessionDataBig.highScores = unlockSaveData.highScores;
					this.gc.sessionDataBig.customCharacterSlots = unlockSaveData.customCharacterSlots;
					if (this.gc.sessionDataBig.customCharacterSlots == null)
					{
						this.gc.sessionDataBig.customCharacterSlots = new List<string>();
						this.gc.sessionDataBig.customCharacterSlotsDetails = new List<SaveCharacterData>();
						for (int i = 0; i < 16; i++)
						{
							this.gc.sessionDataBig.customCharacterSlots.Add(string.Empty);
							this.gc.sessionDataBig.customCharacterSlotsDetails.Add(new SaveCharacterData());
						}
					}
					else if (this.gc.sessionDataBig.customCharacterSlots.Count == 8)
					{
						for (int j = 0; j < 8; j++)
						{
							this.gc.sessionDataBig.customCharacterSlots.Add(string.Empty);
							this.gc.sessionDataBig.customCharacterSlotsDetails.Add(new SaveCharacterData());
						}
					}
					try
					{
						this.gc.sessionDataBig.storedItem = unlockSaveData.storedItem;
					}
					catch
					{
					}
					try
					{
						this.gc.sessionDataBig.storedItem2 = unlockSaveData.storedItem2;
						this.gc.sessionDataBig.storedItem3 = unlockSaveData.storedItem3;
						this.gc.sessionDataBig.storedItem4 = unlockSaveData.storedItem4;
						this.gc.sessionDataBig.storedItem5 = unlockSaveData.storedItem5;
					}
					catch
					{
					}
					this.gc.sessionDataBig.totalDeaths = unlockSaveData.totalDeaths;
					this.gc.sessionDataBig.totalWins = unlockSaveData.totalWins;
					try
					{
						this.gc.sessionDataBig.totalGamesPlayed = unlockSaveData.totalGamesPlayed;
					}
					catch
					{
					}
					this.gc.sessionDataBig.nuggets = unlockSaveData.nuggets;
					this.gc.sessionDataBig.lastDailyRun = unlockSaveData.lastDailyRun;
					if (this.gc.specialShowVersion)
					{
						this.gc.sessionDataBig.finishedTutorial = true;
					}
					else
					{
						this.gc.sessionDataBig.finishedTutorial = unlockSaveData.finishedTutorial;
					}
					this.gc.sessionDataBig.viewedReadThis = unlockSaveData.viewedReadThis;
					try
					{
						for (int k = 0; k < unlockSaveData.loadoutList.Length; k++)
						{
							this.gc.sessionDataBig.loadoutList[k] = new List<Unlock>();
							if (unlockSaveData.loadoutList[k] != null)
							{
								for (int l = 0; l < unlockSaveData.loadoutList[k].Count; l++)
								{
									Unlock unlock = unlockSaveData.loadoutList[k][l];
									this.gc.sessionDataBig.loadoutList[k].Add(unlock);
								}
							}
						}
					}
					catch
					{
						Debug.LogError("LoadoutList Load Error");
					}
					if (this.gc.consoleVersion)
					{
						try
						{
							for (int m = 0; m < unlockSaveData.rewardConfigConsoleList.Length; m++)
							{
								this.gc.sessionDataBig.rewardConfigConsoleList[m] = new List<string>();
								if (unlockSaveData.rewardConfigConsoleList[m] != null)
								{
									for (int n = 0; n < unlockSaveData.rewardConfigConsoleList[m].Count; n++)
									{
										string text3 = unlockSaveData.rewardConfigConsoleList[m][n];
										this.gc.sessionDataBig.rewardConfigConsoleList[m].Add(text3);
									}
								}
							}
							for (int num = 0; num < unlockSaveData.traitConfigConsoleList.Length; num++)
							{
								this.gc.sessionDataBig.traitConfigConsoleList[num] = new List<string>();
								if (unlockSaveData.traitConfigConsoleList[num] != null)
								{
									for (int num2 = 0; num2 < unlockSaveData.traitConfigConsoleList[num].Count; num2++)
									{
										string text4 = unlockSaveData.traitConfigConsoleList[num][num2];
										this.gc.sessionDataBig.traitConfigConsoleList[num].Add(text4);
									}
								}
							}
							for (int num3 = 0; num3 < unlockSaveData.mutatorConfigConsoleList.Length; num3++)
							{
								this.gc.sessionDataBig.mutatorConfigConsoleList[num3] = new List<string>();
								if (unlockSaveData.mutatorConfigConsoleList[num3] != null)
								{
									for (int num4 = 0; num4 < unlockSaveData.mutatorConfigConsoleList[num3].Count; num4++)
									{
										string text5 = unlockSaveData.mutatorConfigConsoleList[num3][num4];
										this.gc.sessionDataBig.mutatorConfigConsoleList[num3].Add(text5);
									}
								}
							}
						}
						catch
						{
							Debug.LogError("ConfigList Load Error");
						}
					}
					if (this.gc.sessionDataBig.nuggets > 99)
					{
						this.gc.sessionDataBig.nuggets = 99;
					}
				}
				this.LoadInitialUnlocks();
				if (currentVersion != this.gc.version)
				{
					this.SaveUnlockData();
				}
			}
			catch
			{
				if (!secondTry && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load GameUnlocks, Trying Backup");
					this.LoadUnlockData(true);
				}
				else
				{
					Debug.LogError("Couldn't load unlock data!");
					this.LoadInitialUnlocks();
				}
			}
		}
		else if (!secondTry && (!this.gc.consoleVersion || this.gc.fakeConsole))
		{
			Debug.Log("Failed to Load GameUnlocks (File Not Found), Trying Backup");
			this.LoadUnlockData(true);
		}
		else
		{
			try
			{
				UnlockSaveData unlockSaveData2 = new UnlockSaveData();
				this.LoadInitialUnlocks();
				unlockSaveData2.unlocks = this.gc.sessionDataBig.unlocks;
				unlockSaveData2.highScores = this.gc.sessionDataBig.highScores;
				unlockSaveData2.customCharacterSlots = this.gc.sessionDataBig.customCharacterSlots;
				try
				{
					unlockSaveData2.storedItem = this.gc.sessionDataBig.storedItem;
				}
				catch
				{
				}
				try
				{
					unlockSaveData2.storedItem2 = this.gc.sessionDataBig.storedItem2;
					unlockSaveData2.storedItem3 = this.gc.sessionDataBig.storedItem3;
					unlockSaveData2.storedItem4 = this.gc.sessionDataBig.storedItem4;
					unlockSaveData2.storedItem5 = this.gc.sessionDataBig.storedItem5;
				}
				catch
				{
				}
				unlockSaveData2.totalDeaths = this.gc.sessionDataBig.totalDeaths;
				unlockSaveData2.totalWins = this.gc.sessionDataBig.totalWins;
				try
				{
					unlockSaveData2.totalGamesPlayed = this.gc.sessionDataBig.totalGamesPlayed;
				}
				catch
				{
				}
				unlockSaveData2.nuggets = this.gc.sessionDataBig.nuggets;
				unlockSaveData2.lastDailyRun = this.gc.sessionDataBig.lastDailyRun;
				unlockSaveData2.finishedTutorial = this.gc.sessionDataBig.finishedTutorial;
				unlockSaveData2.viewedReadThis = this.gc.sessionDataBig.viewedReadThis;
				unlockSaveData2.currentVersion = this.gc.version;
				try
				{
					unlockSaveData2.loadoutList = new List<Unlock>[30];
					for (int num5 = 0; num5 < this.gc.sessionDataBig.loadoutList.Length; num5++)
					{
						unlockSaveData2.loadoutList[num5] = new List<Unlock>();
						if (this.gc.sessionDataBig.loadoutList[num5] != null)
						{
							for (int num6 = 0; num6 < this.gc.sessionDataBig.loadoutList[num5].Count; num6++)
							{
								Unlock unlock2 = this.gc.sessionDataBig.loadoutList[num5][num6];
								unlockSaveData2.loadoutList[num5].Add(unlock2);
							}
						}
					}
				}
				catch
				{
					Debug.LogError("LoadoutList Save Error 2");
				}
				if (this.gc.consoleVersion)
				{
					try
					{
						unlockSaveData2.rewardConfigConsoleList = new List<string>[10];
						for (int num7 = 0; num7 < this.gc.sessionDataBig.rewardConfigConsoleList.Length; num7++)
						{
							unlockSaveData2.rewardConfigConsoleList[num7] = new List<string>();
							if (this.gc.sessionDataBig.rewardConfigConsoleList[num7] != null)
							{
								for (int num8 = 0; num8 < this.gc.sessionDataBig.rewardConfigConsoleList[num7].Count; num8++)
								{
									string text6 = this.gc.sessionDataBig.rewardConfigConsoleList[num7][num8];
									unlockSaveData2.rewardConfigConsoleList[num7].Add(text6);
								}
							}
						}
						unlockSaveData2.traitConfigConsoleList = new List<string>[10];
						for (int num9 = 0; num9 < this.gc.sessionDataBig.traitConfigConsoleList.Length; num9++)
						{
							unlockSaveData2.traitConfigConsoleList[num9] = new List<string>();
							if (this.gc.sessionDataBig.traitConfigConsoleList[num9] != null)
							{
								for (int num10 = 0; num10 < this.gc.sessionDataBig.traitConfigConsoleList[num9].Count; num10++)
								{
									string text7 = this.gc.sessionDataBig.traitConfigConsoleList[num9][num10];
									unlockSaveData2.traitConfigConsoleList[num9].Add(text7);
								}
							}
						}
						unlockSaveData2.mutatorConfigConsoleList = new List<string>[10];
						for (int num11 = 0; num11 < this.gc.sessionDataBig.mutatorConfigConsoleList.Length; num11++)
						{
							unlockSaveData2.mutatorConfigConsoleList[num11] = new List<string>();
							if (this.gc.sessionDataBig.mutatorConfigConsoleList[num11] != null)
							{
								for (int num12 = 0; num12 < this.gc.sessionDataBig.mutatorConfigConsoleList[num11].Count; num12++)
								{
									string text8 = this.gc.sessionDataBig.mutatorConfigConsoleList[num11][num12];
									unlockSaveData2.mutatorConfigConsoleList[num11].Add(text8);
								}
							}
						}
					}
					catch
					{
						Debug.LogError("ConfigList Save Error 2");
					}
				}
				if (this.gc.consoleVersion && !this.gc.fakeConsole)
				{
					this.gc.consoleFunctions.SaveData(unlockSaveData2, saveSlotText + "GameUnlocks");
				}
				else
				{
					string text9 = Application.persistentDataPath;
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
					{
						text9 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					}
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					FileStream fileStream2 = File.Create(text9 + "/CloudData/" + saveSlotText + "GameUnlocks.dat");
					binaryFormatter2.Serialize(fileStream2, unlockSaveData2);
					fileStream2.Close();
				}
				this.LoadUnlockData(false);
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
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.DeleteData(saveSlotText + "GameUnlocks");
		}
		else
		{
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			File.Delete(text + "/CloudData/" + saveSlotText + "GameUnlocks.dat");
			File.Delete(text + "/CloudData/" + saveSlotText + "SavedGame.dat");
			File.Delete(text + "/CloudData/" + saveSlotText + "SavedGameHost.dat");
			File.Delete(text + "/CloudData/" + saveSlotText + "SavedGameClient.dat");
			File.Delete(text + "/BackupData/" + saveSlotText + "BackupGameUnlocks.dat");
			File.Delete(text + "/BackupData/" + saveSlotText + "BackupGameUnlocks2.dat");
			File.Delete(text + "/BackupData/" + saveSlotText + "BackupSavedGame.dat");
			File.Delete(text + "/BackupData/" + saveSlotText + "BackupSavedGame2.dat");
			File.Delete(text + "/BackupData/" + saveSlotText + "BackupSavedGameHost.dat");
			File.Delete(text + "/BackupData/" + saveSlotText + "BackupSavedGameHost2.dat");
			File.Delete(text + "/BackupData/" + saveSlotText + "BackupSavedGameClient.dat");
			File.Delete(text + "/BackupData/" + saveSlotText + "BackupSavedGameClient2.dat");
		}
		this.ResetStaticVars();
		this.gc.sessionDataBig.loaded = false;
		SessionDataBig.sessionDataBig = null;
		global::UnityEngine.Object.Destroy(this.gc.sessionDataBig.gameObject);
		global::UnityEngine.Object.Destroy(this.gc.sessionData.gameObject);
		this.gc.loadLevel.QuitToMainMenu("DeleteUnlockData");
	}

	public Unlock AddUnlock(string myName, string myType, bool isUnlocked)
	{
		return this.AddUnlock(myName, myType, isUnlocked, 0, 0, 0, null);
	}

	public Unlock AddUnlock(Unlock myUnlock)
	{
		return this.AddUnlock(myUnlock.unlockName, myUnlock.unlockType, myUnlock.unlocked, myUnlock.cost, myUnlock.cost2, myUnlock.cost3, myUnlock);
	}

	public Unlock AddUnlock(string myName, string myType, bool isUnlocked, int myCost, int myCost2, int myCost3, Unlock createdUnlock)
	{
		bool flag = true;
		Unlock unlock = null;
		foreach (Unlock unlock2 in this.tempUnlocks)
		{
			if (unlock2.unlockName == myName && unlock2.unlockType == myType)
			{
				try
				{
					unlock2.categories.Clear();
					unlock2.specialAbilities.Clear();
					unlock2.leadingTraits.Clear();
					unlock2.leadingItems.Clear();
					unlock2.leadingBigQuests.Clear();
				}
				catch
				{
					unlock2.categories = new List<string>();
					unlock2.specialAbilities = new List<string>();
					unlock2.leadingTraits = new List<string>();
					unlock2.leadingItems = new List<string>();
					unlock2.leadingBigQuests = new List<string>();
				}
				unlock2.prerequisites.Clear();
				unlock2.cancellations.Clear();
				if (unlock2.recommendations != null)
				{
					unlock2.recommendations.Clear();
				}
				else
				{
					unlock2.recommendations = new List<string>();
				}
				unlock2.upgrade = string.Empty;
				unlock2.cost = myCost;
				unlock2.cost2 = myCost2;
				unlock2.cost3 = myCost3;
				if (unlock2.unlockType == "Ability" && this.doResetCertainAbilities && !isUnlocked)
				{
					unlock2.unlocked = false;
				}
				else if (isUnlocked)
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
			unlock = new Unlock(myName, myType, isUnlocked, myCost, myCost2, myCost3);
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
		if (this.gc.sessionDataBig.nuggets > 99)
		{
			this.gc.sessionDataBig.nuggets = 99;
		}
		this.gc.unlocks.SaveUnlockData(true);
	}

	public void SubtractNuggets(int numNuggets)
	{
		this.gc.sessionDataBig.nuggets -= numNuggets;
		this.gc.unlocks.SaveUnlockData(true);
	}

	public void LoadInitialUnlocks()
	{
		if (this.loadedInitialUnlocks)
		{
			return;
		}
		this.loadedInitialUnlocks = true;
		this.gc = GameController.gameController;
		this.gc.sessionDataBig.unlocks.Clear();
		this.AddUnlock("CompleteTutorial", "Extra", false);
		this.AddUnlock("CompleteAnyLevel", "Extra", false);
		this.AddUnlock("CompleteLevel1", "Extra", false);
		this.AddUnlock("CompleteLevel2", "Extra", false);
		this.AddUnlock("CompleteLevel3", "Extra", false);
		this.AddUnlock("CompleteLevel4", "Extra", false);
		this.AddUnlock("CompleteLevel5", "Extra", false);
		this.AddUnlock("CompleteLevel6", "Extra", false);
		this.AddUnlock("WinElection", "Extra", false);
		this.AddUnlock("KillMayor", "Extra", false);
		this.AddUnlock("NonViolentWin", "Extra", false);
		this.AddUnlock("BadEnding", "Extra", false);
		this.AddUnlock("CompleteAnyBigQuest", "Extra", false);
		this.AddUnlock("Floor1", "Floor", true);
		this.AddUnlock("Floor2", "Floor", false);
		this.AddUnlock("Floor3", "Floor", false);
		this.AddUnlock("Floor4", "Floor", false);
		this.AddUnlock("Floor5", "Floor", false);
		this.AddUnlock("KilledKillerRobot", "Extra", false);
		this.AddUnlock("FoundAlien", "Extra", false);
		this.AddUnlock("RefrigeratorRun", "Extra", false);
		this.AddUnlock("KillVampireAsWerewolf", "Extra", false);
		this.AddUnlock("FallOffLevelEdge", "Extra", false);
		this.AddUnlock("CreateCustomCharacter", "Extra", false);
		this.AddUnlock("PutResurrectionInWater", "Extra", false);
		this.AddUnlock("HaveFourStatusEffects", "Extra", false);
		this.AddUnlock("EnslaveSlavemaster", "Extra", false);
		this.AddUnlock("WinArenaFight", "Extra", false);
		this.AddUnlock("KillEveryoneInLevel", "Extra", false);
		this.AddUnlock("AskNPCLeaveLevel", "Extra", false);
		this.AddUnlock("KillWithGravestone", "Extra", false);
		this.AddUnlock("GiveCyanideCocktail", "Extra", false);
		this.AddUnlock("ElectrocuteInWater", "Extra", false);
		this.AddUnlock("ShootingGallery", "HomeBase", true);
		Unlock unlock = new Unlock("NoGuns", "Challenge", true);
		Unlock unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("RocketLaunchers");
		unlock2.cancellations.Add("InfiniteAmmo");
		unlock2.cancellations.Add("InfiniteAmmoNormalWeapons");
		unlock = new Unlock("NoMelee", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("InfiniteMeleeDurability");
		unlock = new Unlock("LowHealth", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("HalfHealth");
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
		unlock = new Unlock("SlowDown", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("NoLevelFeelings", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("LevelFeelingsEveryLevel");
		unlock = new Unlock("LevelFeelingsEveryLevel", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("NoLevelFeelings");
		unlock = new Unlock("NewCharacterEveryLevel", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("SuperSpecialCharacters");
		unlock = new Unlock("RocketLaunchers", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("NoMelee");
		unlock2.cancellations.Add("NoGuns");
		unlock = new Unlock("ZombieMutator", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("RogueVision", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("ExplodingBodies", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("NoCops", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("FullHealth", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("HalfHealth");
		unlock = new Unlock("HalfHealth", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("LowHealth");
		unlock2.cancellations.Add("FullHealth");
		unlock = new Unlock("InfiniteMeleeDurability", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("InfiniteAmmo", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("NoGuns");
		unlock2.cancellations.Add("InfiniteAmmoNormalWeapons");
		unlock = new Unlock("InfiniteAmmoNormalWeapons", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("NoGuns");
		unlock2.cancellations.Add("InfiniteAmmo");
		unlock = new Unlock("RandomMutators", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("RandomLevelThemes", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("MixedUpLevels", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("NoLimits", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock = new Unlock("QuickGame", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("ContinuesMode", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoSlums", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoIndustrial", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoPark", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoDowntown", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoUptown", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("Endless", "Challenge", false);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("Sandbox", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_HarmAtIntervals", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_DropBombs", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_Ooze", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_WarZone", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_StatusEffectChange", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_Zombies", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_FindBombs", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_Lockdown", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_Riot", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_Killer", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoD_Bounty", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("NoCustomCharacters", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.unavailable = true;
		unlock = new Unlock("SuperSpecialCharacters", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("NewCharacterEveryLevel");
		unlock2.unavailable = true;
		unlock = new Unlock("SpeedRun", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("SpeedRun2");
		unlock2.unavailable = true;
		unlock = new Unlock("SpeedRun2", "Challenge", true);
		unlock2 = this.AddUnlock(unlock);
		unlock2.cancellations.Add("SpeedRun");
		unlock2.unavailable = true;
		if (this.gc.releaseReady)
		{
			unlock = new Unlock("ZombiesWelcome", "Challenge", true);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("SupercopsReplaceCops", "Challenge", false);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("MoneyRewards", "Challenge", true);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("GorillaTown", "Challenge", false);
			unlock2 = this.AddUnlock(unlock);
			unlock2.unavailable = true;
			unlock = new Unlock("ManyWerewolf", "Challenge", false);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("HighCost", "Challenge", true);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("AssassinsEveryLevel", "Challenge", false);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("DoctorsMoreImportant", "Challenge", true);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("BigKnockbackForAll", "Challenge", true);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("NoCowards", "Challenge", true);
			unlock2 = this.AddUnlock(unlock);
			unlock = new Unlock("CannibalsDontAttack", "Challenge", true);
			unlock2 = this.AddUnlock(unlock);
		}
		Unlock unlock3 = new Unlock("Assassin", "Agent", false, 0, 0, 0);
		Unlock unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("InvisibleLimited");
		unlock3 = new Unlock("Athlete", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("Bartender", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("ServeDrinks");
		unlock4.recommendations.Add("DrinkMixer");
		unlock3 = new Unlock("Businessman", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Addict");
		unlock3 = new Unlock("Cannibal", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Cannibalize");
		unlock3 = new Unlock("Comedian", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Joke");
		unlock3 = new Unlock("Cop", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Handcuffs");
		unlock3 = new Unlock("Cop2", "Agent", true, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("Doctor", "Agent", true, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("ChloroformHankie");
		unlock4.recommendations.Add("TranquilizerGun");
		unlock3 = new Unlock("Gangbanger", "Agent", true, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("GangbangerB", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("Gorilla", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("Hacker", "Agent", true, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Laptop");
		unlock3 = new Unlock("Hobo", "Agent", true, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("UpperCruster", "Agent", true, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("Scientist", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("ShapeShifter", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Possess");
		unlock3 = new Unlock("Shopkeeper", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("PortableSellOMatic");
		unlock3 = new Unlock("Slavemaster", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Enslave");
		unlock3 = new Unlock("Soldier", "Agent", true, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("Thief", "Agent", true, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("Vampire", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("WerewolfAwareness");
		unlock3 = new Unlock("Werewolf", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("WerewolfTransform");
		unlock3 = new Unlock("Wrestler", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock3 = new Unlock("Zombie", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Zombify");
		unlock4.recommendations.Add("ZombieSpit");
		unlock3 = new Unlock("Firefighter", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("WaterCannon");
		unlock4.recommendations.Add("FireExtinguisher");
		unlock3 = new Unlock("Mafia", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		unlock4.recommendations.Add("Shakedowner");
		unlock3 = new Unlock("RobotPlayer", "Agent", false, 0, 0, 0);
		unlock4 = this.AddUnlock(unlock3);
		if (this.gc.dcContent)
		{
			unlock3 = new Unlock("Bouncer", "Agent", true, 0, 0, 0);
			unlock4 = this.AddUnlock(unlock3);
			unlock4.recommendations.Add("Bodyguard");
			unlock3 = new Unlock("Courier", "Agent", true, 0, 0, 0);
			unlock4 = this.AddUnlock(unlock3);
			unlock4.recommendations.Add("RollerSkates");
			unlock3 = new Unlock("Alien", "Agent", true, 0, 0, 0);
			unlock4 = this.AddUnlock(unlock3);
			unlock3 = new Unlock("Guard", "Agent", true, 0, 0, 0);
			unlock4 = this.AddUnlock(unlock3);
			unlock3 = new Unlock("Guard2", "Agent", true, 0, 0, 0);
			unlock4 = this.AddUnlock(unlock3);
			unlock3 = new Unlock("Demolitionist", "Agent", true, 0, 0, 0);
			unlock4 = this.AddUnlock(unlock3);
			unlock3 = new Unlock("MechPilot", "Agent", true, 0, 0, 0);
			unlock4 = this.AddUnlock(unlock3);
		}
		this.AddUnlock("Assassin_BQ", "BigQuest", false);
		this.AddUnlock("Athlete_BQ", "BigQuest", false);
		this.AddUnlock("Bartender_BQ", "BigQuest", false);
		this.AddUnlock("Businessman_BQ", "BigQuest", false);
		this.AddUnlock("Cannibal_BQ", "BigQuest", false);
		this.AddUnlock("Comedian_BQ", "BigQuest", false);
		this.AddUnlock("Cop_BQ", "BigQuest", false);
		this.AddUnlock("Cop2_BQ", "BigQuest", true);
		this.AddUnlock("Doctor_BQ", "BigQuest", false);
		this.AddUnlock("Gangbanger_BQ", "BigQuest", false);
		this.AddUnlock("GangbangerB_BQ", "BigQuest", false);
		this.AddUnlock("Gorilla_BQ", "BigQuest", false);
		this.AddUnlock("Hacker_BQ", "BigQuest", false);
		this.AddUnlock("Hobo_BQ", "BigQuest", false);
		this.AddUnlock("Scientist_BQ", "BigQuest", false);
		this.AddUnlock("ShapeShifter_BQ", "BigQuest", false);
		this.AddUnlock("Shopkeeper_BQ", "BigQuest", false);
		this.AddUnlock("Slavemaster_BQ", "BigQuest", false);
		this.AddUnlock("Soldier_BQ", "BigQuest", false);
		this.AddUnlock("Thief_BQ", "BigQuest", false);
		this.AddUnlock("Vampire_BQ", "BigQuest", false);
		this.AddUnlock("Werewolf_BQ", "BigQuest", false);
		this.AddUnlock("Wrestler_BQ", "BigQuest", false);
		this.AddUnlock("Zombie_BQ", "BigQuest", false);
		this.AddUnlock("Firefighter_BQ", "BigQuest", false);
		this.AddUnlock("Mafia_BQ", "BigQuest", false);
		this.AddUnlock("RobotPlayer_BQ", "BigQuest", false);
		if (this.gc.dcContent)
		{
			this.AddUnlock("Bouncer_BQ", "BigQuest", false);
			this.AddUnlock("Courier_BQ", "BigQuest", false);
			this.AddUnlock("Guard_BQ", "BigQuest", false);
			this.AddUnlock("Guard2_BQ", "BigQuest", true);
			this.AddUnlock("Demolitionist_BQ", "BigQuest", false);
			this.AddUnlock("MechPilot_BQ", "BigQuest", false);
			this.AddUnlock("Alien_BQ", "BigQuest", false);
		}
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
		int num11 = 2;
		int num12 = 3;
		int num13 = 5;
		int num14 = 7;
		int num15 = 10;
		int num16 = 12;
		int num17 = 16;
		int num18 = 20;
		int num19 = -1;
		int num20 = -2;
		int num21 = -3;
		int num22 = -4;
		int num23 = -5;
		int num24 = -6;
		int num25 = -8;
		int num26 = -10;
		int num27 = 1;
		int num28 = 2;
		int num29 = 3;
		int num30 = 4;
		int num31 = 5;
		int num32 = 10;
		Unlock unlock5 = new Unlock("Bite", "Ability", false, 0, 0, num15);
		Unlock unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Vampire");
		unlock6.cancellations.Add("CannibalizeRestoresHealth");
		unlock6.cancellations.Add("Electronic");
		unlock5 = new Unlock("Cannibalize", "Ability", false, 0, 0, num17);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Cannibal");
		unlock6.cancellations.Add("BloodRestoresHealth");
		unlock6.cancellations.Add("Bloodlust");
		unlock6.cancellations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock6.cancellations.Add("OilRestoresHealth");
		}
		unlock5 = new Unlock("Charge", "Ability", false, 0, 0, num13);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Athlete");
		unlock5 = new Unlock("WaterCannon", "Ability", false, 0, 0, num13);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Firefighter");
		unlock5 = new Unlock("ChloroformHankie", "Ability", true, 0, 0, num16);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("WerewolfTransform", "Ability", false, 0, 0, num18);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Werewolf");
		unlock5 = new Unlock("Possess", "Ability", false, 0, 0, num18);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("ShapeShifter");
		unlock5 = new Unlock("Enslave", "Ability", false, 0, 0, num15);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.recommendations.Add("Taser");
		unlock6.recommendations.Add("SlaveHelmetRemote");
		unlock6.prerequisites.Add("Slavemaster");
		unlock5 = new Unlock("Handcuffs", "Ability", false, 0, 0, num15);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Cop");
		unlock5 = new Unlock("InvisibleLimitedItem", "Ability", false, 0, 0, num14);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Assassin");
		unlock5 = new Unlock("Joke", "Ability", false, 0, 0, num14);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Comedian");
		unlock5 = new Unlock("Laptop", "Ability", true, 0, 0, num14);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.cancellations.Add("NoTechSkill");
		unlock5 = new Unlock("Lunge", "Ability", false, 0, 0, num13);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Gorilla");
		unlock5 = new Unlock("StealingGlove", "Ability", true, 0, 0, num13);
		unlock6 = this.AddUnlock(unlock5);
		unlock5 = new Unlock("Toss", "Ability", false, 0, 0, num13);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Wrestler");
		unlock6.cancellations.Add("Diminutive");
		unlock6.cancellations.Add("CantUseWeapons2");
		unlock5 = new Unlock("ZombieSpit", "Ability", false, 0, 0, num13);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("Zombie");
		unlock5 = new Unlock("PowerSap", "Ability", true, 0, 0, num13);
		unlock6 = this.AddUnlock(unlock5);
		unlock6.prerequisites.Add("RobotPlayer");
		unlock6.recommendations.Add("Rechargeable");
		unlock6.recommendations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock5 = new Unlock("Stomp", "Ability", true, 0, 0, num13);
			unlock6 = this.AddUnlock(unlock5);
			unlock6.prerequisites.Add("Bouncer");
			unlock5 = new Unlock("MechTransform", "Ability", true, 0, 0, num13);
			unlock6 = this.AddUnlock(unlock5);
			unlock6.recommendations.Add("OilContainer");
			unlock6.prerequisites.Add("MechPilot");
			unlock5 = new Unlock("MindControl", "Ability", true, 0, 0, num13);
			unlock6 = this.AddUnlock(unlock5);
			unlock6.prerequisites.Add("Alien");
		}
		Unlock unlock7 = new Unlock("MoreKnockingThroughWalls", "Trait", true, 0, 0, num11);
		Unlock unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.upgrade = "MoreKnockingThroughWalls2";
		unlock7 = new Unlock("MoreKnockingThroughWalls2", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		if (!this.gc.chineseVersion)
		{
			unlock7 = new Unlock("BloodyMess", "Trait", true, 0, 0, num11);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.cancellations.Add("CannibalizeRestoresHealth");
			unlock8.onlyInCharacterCreation = true;
		}
		unlock7 = new Unlock("DontHitAligned", "Trait", false, num, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("DontHitOwnKind", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("DontHitAligned");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("KnockbackLess", "Trait", false, num, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("KnockbackMore");
		unlock8.cancellations.Add("KnockbackLess2");
		unlock8.cancellations.Add("ResistBulletsTrait");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Movement");
		unlock7 = new Unlock("KnockbackLess2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Werewolf");
		unlock8.cancellations.Add("KnockbackMore");
		unlock8.cancellations.Add("KnockbackLess");
		unlock8.cancellations.Add("ResistBulletsTrait");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Movement");
		unlock7 = new Unlock("IncreasedCritChance", "Trait", false, num, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.upgrade = "IncreasedCritChance2";
		unlock7 = new Unlock("IncreasedCritChance2", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("ChanceToSlowEnemies", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("IncreasedCritChance");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.upgrade = "ChanceToSlowEnemies2";
		unlock7 = new Unlock("ChanceToSlowEnemies2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("IncreasedCritChance");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("FastWhenHealthLow", "Trait", false, num4, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("ChanceToSlowEnemies");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("RollerSkates");
			unlock8.cancellations.Add("BigCollider");
		}
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Movement");
		unlock8.upgrade = "FastWhenHealthLow2";
		unlock7 = new Unlock("FastWhenHealthLow2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("ChanceToSlowEnemies");
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Movement");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MoreDamageWhenHealthLow", "Trait", false, num4, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("FastWhenHealthLow");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.upgrade = "MoreDamageWhenHealthLow2";
		unlock7 = new Unlock("MoreDamageWhenHealthLow2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("FastWhenHealthLow");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("ChanceAttacksDoZeroDamage", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.unavailable = false;
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "ChanceAttacksDoZeroDamage2";
		unlock7 = new Unlock("ChanceAttacksDoZeroDamage2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("AttacksDamageAttacker", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("ChanceAttacksDoZeroDamage");
		unlock8.unavailable = false;
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "AttacksDamageAttacker2";
		unlock7 = new Unlock("AttacksDamageAttacker2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("Backstabber", "Trait", true, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("FastMelee", "Trait", true, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.unavailable = true;
		unlock8.removal = true;
		unlock7 = new Unlock("FastMelee2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("ChanceToKnockWeapons", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("KnockWeapons");
		unlock8.categories.Add("Melee");
		unlock8.upgrade = "KnockWeapons";
		unlock7 = new Unlock("StrongFists", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.upgrade = "StrongFists2";
		unlock7 = new Unlock("StrongFists2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MeleeLastLonger", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.upgrade = "MeleeLastLonger2";
		unlock7 = new Unlock("MeleeLastLonger2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("LongLunge", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MeleeLastLonger");
		unlock8.categories.Add("Melee");
		unlock8.upgrade = "LongLunge2";
		unlock7 = new Unlock("LongLunge2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MeleeLastLonger");
		unlock8.categories.Add("Melee");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MeleeMobility", "Trait", false, num4, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("LongLunge");
		unlock8.categories.Add("Melee");
		unlock8.upgrade = "MeleeMobility2";
		unlock7 = new Unlock("MeleeMobility2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("LongLunge");
		unlock8.categories.Add("Melee");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MeleeDestroysBullets", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.unavailable = true;
		unlock8.removal = true;
		unlock7 = new Unlock("CauseBiggerKnockback", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock7 = new Unlock("BlocksSometimesHit", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.upgrade = "BlocksSometimesHit2";
		unlock7 = new Unlock("BlocksSometimesHit2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MeleeHoldDeflectsBullets", "Trait", false, num4, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "MeleeHoldDeflectsBullets2";
		unlock8.unavailable = true;
		unlock8.removal = true;
		unlock7 = new Unlock("MeleeHoldDeflectsBullets2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MeleeDestroysWalls", "Trait", false, num5, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.upgrade = "MeleeDestroysWalls2";
		unlock7 = new Unlock("MeleeDestroysWalls2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("HardToShoot", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Movement");
		unlock8.upgrade = "HardToShoot2";
		unlock7 = new Unlock("HardToShoot2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Movement");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("FireproofSkin", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Firefighter");
		unlock8.categories.Add("Defense");
		unlock8.onlyInCharacterCreation = true;
		unlock8.upgrade = "FireproofSkin2";
		unlock7 = new Unlock("FireproofSkin2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Firefighter");
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("BigBullets", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Guns");
		unlock7 = new Unlock("ExplosionsDontDamageCauser", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Defense");
		unlock8.unavailable = false;
		unlock7 = new Unlock("ExplosionsBreakEverything", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("ExplosionsDontDamageCauser");
		unlock8.categories.Add("Guns");
		unlock8.unavailable = false;
		unlock7 = new Unlock("MoreAmmoInDroppedWeapons", "Trait", false, num4, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Trade");
		unlock8.unavailable = false;
		unlock8.upgrade = "MoreAmmoInDroppedWeapons2";
		unlock7 = new Unlock("MoreAmmoInDroppedWeapons2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Trade");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("ReloadWeaponsNewLevel", "Trait", false, num4, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MoreAmmoInDroppedWeapons");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Trade");
		unlock8.unavailable = false;
		unlock8.upgrade = "ReloadWeaponsNewLevel2";
		unlock7 = new Unlock("ReloadWeaponsNewLevel2", "Trait", false, num5, 0, num16);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MoreAmmoInDroppedWeapons");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Trade");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("BulletsCauseFire", "Trait", false, num4, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Guns");
		unlock8.unavailable = false;
		unlock7 = new Unlock("BulletsPassThroughObjects", "Trait", false, num5, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("BulletsDestroyOtherBullets");
		unlock8.categories.Add("Guns");
		unlock8.unavailable = false;
		unlock7 = new Unlock("BulletsDestroyOtherBullets", "Trait", false, num4, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Guns");
		unlock8.unavailable = false;
		unlock7 = new Unlock("OperateQuickly", "Trait", true, 0, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("OperateSlowly");
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("OperateSecretly", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("OperateQuickly");
		unlock8.categories.Add("Stealth");
		unlock8.unavailable = false;
		unlock7 = new Unlock("DontTriggerFloorHazards", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("IgnoreLasers", "Trait", false, num, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("DontTriggerFloorHazards");
		unlock8.categories.Add("Stealth");
		unlock8.unavailable = true;
		unlock8.replacing = "DontTriggerFloorHazards";
		unlock8.removal = true;
		unlock7 = new Unlock("HardToSeeFromDistance", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Stealth");
		unlock8.upgrade = "HardToSeeFromDistance2";
		unlock7 = new Unlock("HardToSeeFromDistance2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Stealth");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("NoOwnCheckOnBreak", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("NoStealPenalty", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("NoOwnCheckOnBreak");
		unlock8.categories.Add("Social");
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("SleepKiller", "Trait", false, num2, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Stealth");
		unlock8.unavailable = true;
		unlock8.removal = true;
		unlock7 = new Unlock("TeleportAnytime", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.unavailable = false;
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("CantTeleport");
		}
		unlock8.categories.Add("Movement");
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("HitObjectsNoNoise", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.unavailable = false;
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("ThiefToolsMayNotSubtract", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.unavailable = false;
		unlock8.categories.Add("Trade");
		unlock8.categories.Add("Stealth");
		unlock8.upgrade = "ThiefToolsMayNotSubtract2";
		unlock7 = new Unlock("ThiefToolsMayNotSubtract2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Trade");
		unlock8.categories.Add("Stealth");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("GoodTrader", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("BadTrader");
		unlock8.categories.Add("Trade");
		unlock8.upgrade = "GoodTrader2";
		unlock7 = new Unlock("GoodTrader2", "Trait", true, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("BadTrader");
		unlock8.categories.Add("Trade");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("LowCostJobs", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("GoodTrader");
		unlock8.cancellations.Add("NoFollowers");
		unlock8.categories.Add("Social");
		unlock8.upgrade = "LowCostJobs2";
		unlock7 = new Unlock("LowCostJobs2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("GoodTrader");
		unlock8.cancellations.Add("NoFollowers");
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("FollowersExtraHealth", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Social");
		unlock8.upgrade = "FollowersExtraHealth2";
		unlock7 = new Unlock("FollowersExtraHealth2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MedicalProfessional", "Trait", false, num3, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Trade");
		unlock7 = new Unlock("RegenerateHealthWhenLow", "Trait", false, num4, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MedicalProfessional");
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "RegenerateHealthWhenLow2";
		unlock7 = new Unlock("RegenerateHealthWhenLow2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MedicalProfessional");
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("RegenerateHealthFaster", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "RegenerateHealthFaster2";
		unlock8.unavailable = true;
		unlock8.removal = true;
		unlock7 = new Unlock("ScareEnemiesEasier", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Social");
		unlock8.upgrade = "ScareEnemiesEasier2";
		unlock7 = new Unlock("ScareEnemiesEasier2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MoreFollowers", "Trait", false, num, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("NoFollowers");
		unlock8.cancellations.Add("ZombieArmy");
		unlock8.categories.Add("Social");
		unlock8.upgrade = "ZombieArmy";
		unlock7 = new Unlock("ZombieArmy", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Zombie");
		unlock8.cancellations.Add("NoFollowers");
		unlock8.cancellations.Add("MoreFollowers");
		unlock8.onlyInCharacterCreation = true;
		unlock8.isUpgrade = true;
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("StartWithFollowers", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MoreFollowers");
		unlock8.categories.Add("Social");
		unlock8.upgrade = "StartWithFollowers2";
		unlock7 = new Unlock("StartWithFollowers2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MoreFollowers");
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("GenericAgentsAligned", "Trait", false, num4, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("StartWithFollowers");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.cancellations.Add("TheLaw");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("RandomPeopleAligned", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("GenericAgentsAligned");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.cancellations.Add("TheLaw");
		unlock8.categories.Add("Social");
		unlock8.upgrade = "RandomPeopleAligned2";
		unlock8.unavailable = false;
		unlock7 = new Unlock("RandomPeopleAligned2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("StartWithFollowers");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.cancellations.Add("TheLaw");
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MoreFollowersLessDamageToPlayer", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Social");
		unlock8.upgrade = "MoreFollowersLessDamageToPlayer2";
		unlock8.unavailable = false;
		unlock7 = new Unlock("MoreFollowersLessDamageToPlayer2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MoreFollowersCauseMoreDamage", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("MoreFollowersLessDamageToPlayer");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Social");
		unlock8.upgrade = "MoreFollowersCauseMoreDamage2";
		unlock8.unavailable = false;
		unlock7 = new Unlock("MoreFollowersCauseMoreDamage2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("AgentsFollowToNextLevel", "Trait", false, num, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Social");
		unlock8.unavailable = false;
		unlock7 = new Unlock("HealthItemsGiveFollowersExtraHealth", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("FollowersExtraHealth");
		unlock8.categories.Add("Social");
		unlock8.upgrade = "HealthItemsGiveFollowersExtraHealth2";
		unlock8.unavailable = false;
		unlock7 = new Unlock("HealthItemsGiveFollowersExtraHealth2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("CannibalsNeutral", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Social");
		unlock8.unavailable = false;
		unlock7 = new Unlock("MafiaAligned", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("CannibalsNeutral");
		unlock8.categories.Add("Social");
		unlock8.unavailable = false;
		unlock7 = new Unlock("IdentifyScience", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Trade");
		unlock7 = new Unlock("StatusEffectsLonger", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "StatusEffectsLonger2";
		unlock7 = new Unlock("StatusEffectsLonger2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("Shakedowner", "Trait", false, num5, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Mafia");
		unlock8.categories.Add("Social");
		unlock8.onlyInCharacterCreation = true;
		unlock8.upgrade = "Shakedowner2";
		unlock7 = new Unlock("Shakedowner2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Mafia");
		unlock8.categories.Add("Social");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("Mugger", "Trait", false, num5, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Mafia");
		unlock8.categories.Add("Social");
		unlock8.cancellations.Add("Suspicious");
		unlock8.onlyInCharacterCreation = true;
		unlock8.upgrade = "Mugger2";
		unlock7 = new Unlock("Mugger2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Mafia");
		unlock8.categories.Add("Social");
		unlock8.cancellations.Add("Suspicious");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MustPayCops", "Trait", false, 0, 0, num26);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Mafia");
		unlock8.categories.Add("Social");
		unlock8.categories.Add("Negative");
		unlock8.cancellations.Add("TheLaw");
		unlock8.cancellations.Add("Naked");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.cantLose = true;
		unlock8.cantSwap = true;
		unlock7 = new Unlock("Rechargeable", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("RobotPlayer");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Movement");
		unlock8.cancellations.Add("Addict");
		unlock8.recommendations.Add("PowerSap");
		unlock8.onlyInCharacterCreation = true;
		unlock8.upgrade = "Rechargeable2";
		unlock8.cantLose = true;
		unlock8.cantSwap = true;
		unlock7 = new Unlock("Rechargeable2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("RobotPlayer");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Movement");
		unlock8.cancellations.Add("Addict");
		unlock8.recommendations.Add("PowerSap");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock8.cantLose = true;
		unlock8.cantSwap = true;
		unlock7 = new Unlock("Electronic", "Trait", false, 0, 0, num21);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("RobotPlayer");
		unlock8.categories.Add("Defense");
		unlock8.recommendations.Add("PowerSap");
		unlock8.cancellations.Add("BloodRestoresHealth");
		unlock8.cancellations.Add("CannibalizeRestoresHealth");
		unlock8.cancellations.Add("BananaLover");
		unlock8.cancellations.Add("Bite");
		unlock8.cancellations.Add("Cannibalize");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("OilRestoresHealth");
		}
		unlock8.onlyInCharacterCreation = true;
		unlock8.cantLose = true;
		unlock8.cantSwap = true;
		unlock7 = new Unlock("MoreHealthFromPowerSap", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("PowerSap");
		unlock8.unavailable = true;
		unlock7 = new Unlock("MoreDamagePowerSap", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("PowerSap");
		unlock8.unavailable = true;
		if (this.gc.dcContent)
		{
			unlock7 = new Unlock("Bodyguard", "Trait", true, num3, 0, num24);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("Bouncer");
			unlock8.categories.Add("Negative");
			unlock8.categories.Add("Social");
			unlock8.categories.Add("Defense");
			unlock8.cancellations.Add("NoFollowers");
			unlock8.cantLose = true;
			unlock8.cantSwap = true;
			unlock7 = new Unlock("RollerSkates", "Trait", true, num3, 0, num15);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("Courier");
			unlock8.cancellations.Add("BigCollider");
			unlock8.cancellations.Add("FastWhenHealthLow");
			unlock8.categories.Add("Movement");
			unlock8.cantLose = true;
			unlock8.cantSwap = true;
			unlock8.upgrade = "RollerSkates2";
			unlock7 = new Unlock("RollerSkates2", "Trait", true, 0, 0, num16);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("Courier");
			unlock8.cancellations.Add("BigCollider");
			unlock8.categories.Add("Movement");
			unlock8.isUpgrade = true;
			unlock8.unavailable = true;
			unlock8.cantLose = true;
			unlock8.cantSwap = true;
			unlock7 = new Unlock("OwnersNotHostile", "Trait", true, num3, 0, num15);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("Guard");
			unlock8.cancellations.Add("EveryoneHatesZombie");
			unlock8.categories.Add("Social");
			unlock7 = new Unlock("OilRestoresHealth", "Trait", true, 0, 0, num22);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("MechPilot");
			unlock8.cancellations.Add("Cannibalize");
			unlock8.cancellations.Add("CannibalizeRestoresHealth");
			unlock8.cancellations.Add("BloodRestoresHealth");
			unlock8.cancellations.Add("Bite");
			unlock8.cancellations.Add("BananaLover");
			unlock8.cancellations.Add("Electronic");
			unlock8.recommendations.Add("OilContainer");
			unlock8.onlyInCharacterCreation = true;
			unlock8.categories.Add("Negative");
			unlock8.categories.Add("Defense");
			unlock8.cantLose = true;
			unlock8.cantSwap = true;
			unlock7 = new Unlock("BigCollider", "Trait", true, num3, 0, num24);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("MechPilot");
			unlock8.cancellations.Add("RollerSkates");
			unlock8.categories.Add("Negative");
			unlock8.categories.Add("Movement");
			unlock7 = new Unlock("CantTeleport", "Trait", true, num3, 0, num24);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("MechPilot");
			unlock8.cancellations.Add("TeleportAnytime");
			unlock8.categories.Add("Negative");
			unlock8.categories.Add("Movement");
			unlock7 = new Unlock("CantAttack", "Trait", true, num3, 0, num24);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("Alien");
			unlock8.cancellations.Add("CantUseGuns");
			unlock8.cancellations.Add("CantUseWeapons");
			unlock8.categories.Add("Negative");
			unlock8.categories.Add("Melee");
			unlock8.categories.Add("Guns");
			unlock7 = new Unlock("MechHateTrait", "Trait", true, 0, 0, num21);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.prerequisites.Add("MechPilot");
			unlock8.cancellations.Add("HatesCrepes");
			unlock8.cancellations.Add("HatesBlahds");
			unlock8.cancellations.Add("EveryoneHatesZombie");
			unlock8.onlyInCharacterCreation = true;
			unlock8.categories.Add("Negative");
			unlock8.categories.Add("Social");
			unlock7 = new Unlock("StompLessDamage", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("Stomp");
			unlock8.unavailable = true;
			unlock7 = new Unlock("StompDamagesAgents", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("Stomp");
			unlock8.unavailable = true;
			unlock7 = new Unlock("BiggerStompRadius", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("Stomp");
			unlock8.unavailable = true;
			unlock7 = new Unlock("MusicianTakesLessHealth", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.leadingTraits.Add("Bodyguard");
			unlock8.unavailable = true;
			unlock7 = new Unlock("MoreMoneyFromDeliveries", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.leadingBigQuests.Add("Courier");
			unlock8.unavailable = true;
			unlock7 = new Unlock("MoreTimeForDeliveries", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.leadingBigQuests.Add("Courier");
			unlock8.unavailable = true;
			unlock7 = new Unlock("LowerCostRemoteBombs", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.leadingItems.Add("RemoteBomb");
			unlock8.unavailable = true;
			unlock7 = new Unlock("BigRemoteBombExplosions", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.leadingItems.Add("RemoteBomb");
			unlock8.unavailable = true;
			unlock7 = new Unlock("NPCsDontNoticeRemoteBombs", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.leadingItems.Add("RemoteBomb");
			unlock8.unavailable = true;
			unlock7 = new Unlock("LaserMorePowerful", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("MechTransform");
			unlock8.unavailable = true;
			unlock7 = new Unlock("LaserGunChargesFaster", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("MechTransform");
			unlock8.unavailable = true;
			unlock7 = new Unlock("OilRestoresMoreHealth", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("MechTransform");
			unlock8.unavailable = true;
			unlock7 = new Unlock("BiggerMindControlRadius", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("MindControl");
			unlock8.unavailable = true;
			unlock7 = new Unlock("MindControlledDamageMore", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("MindControl");
			unlock8.unavailable = true;
			unlock7 = new Unlock("MindControlledResistDamage", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("MindControl");
			unlock8.unavailable = true;
			unlock7 = new Unlock("MindControlledWalkThroughWalls", "Trait", false, 0, 0, num13);
			unlock8 = this.AddUnlock(unlock7);
			unlock8.specialAbilities.Add("MindControl");
			unlock8.unavailable = true;
		}
		unlock7 = new Unlock("MapFilled", "Trait", true, 0, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock7 = new Unlock("MoreSkillPoints", "Trait", false, num4, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("MoreSkillPoints2");
		unlock8.upgrade = "MoreSkillPoints2";
		unlock7 = new Unlock("CantUseWeapons", "Trait", true, 0, 0, num22);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("CantUseGuns");
		unlock8.cancellations.Add("CantUseWeapons2");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("CantAttack");
		}
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock7 = new Unlock("HatesGorilla", "Trait", true, 0, 0, num20);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("HatesCrepes", "Trait", false, 0, 0, num21);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("GangbangerB");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("MechHateTrait");
		}
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("HatesBlahds", "Trait", true, 0, 0, num21);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("EveryoneHatesZombie");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("MechHateTrait");
		}
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("IncreaseStatEvery2Levels", "Trait", true, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.onlyInCharacterCreation = true;
		unlock7 = new Unlock("KnockbackMore", "Trait", true, 0, 0, num19);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("KnockbackLess");
		unlock8.cancellations.Add("KnockbackLess2");
		unlock8.cancellations.Add("ResistBulletsTrait");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Movement");
		unlock7 = new Unlock("MoreSkillPoints2", "Trait", true, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("MoreSkillPoints");
		unlock8.isUpgrade = true;
		unlock8.onlyInCharacterCreation = true;
		unlock7 = new Unlock("MoreTraitChoices", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.onlyInCharacterCreation = true;
		unlock8.upgrade = "MoreTraitChoices2";
		unlock7 = new Unlock("MoreTraitChoices2", "Trait", true, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.onlyInCharacterCreation = true;
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("Suspicious", "Trait", true, 0, 0, num21);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("Naked");
		unlock8.cancellations.Add("Unlikeable");
		unlock8.cancellations.Add("Likeable");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.cancellations.Add("Mugger");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("TechExpert", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.cancellations.Add("NoTechSkill");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("HonorAmongThieves", "Trait", true, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Social");
		unlock8.categories.Add("Stealth");
		unlock8.upgrade = "HonorAmongThieves2";
		unlock7 = new Unlock("HonorAmongThieves2", "Trait", true, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Social");
		unlock8.categories.Add("Stealth");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("BadTrader", "Trait", false, 0, 0, num20);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Athlete");
		unlock8.cancellations.Add("GoodTrader");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Trade");
		unlock7 = new Unlock("DestructionXP", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Athlete");
		unlock8.onlyInCharacterCreation = true;
		unlock7 = new Unlock("FireExtinguishXP", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Firefighter");
		unlock8.onlyInCharacterCreation = true;
		unlock7 = new Unlock("NoTechSkill", "Trait", false, 0, 0, num19);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Athlete");
		unlock8.cancellations.Add("TechExpert");
		unlock8.cancellations.Add("Laptop");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("Loud", "Trait", false, 0, 0, num20);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Athlete");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("ServeDrinks", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Bartender");
		unlock8.recommendations.Add("DrinkMixer");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("CanBorrowMoney", "Trait", false, 0, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Businessman");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Trade");
		unlock7 = new Unlock("ChanceFreeShopItem", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Trade");
		unlock8.upgrade = "ChanceFreeShopItem2";
		unlock8.unavailable = false;
		unlock7 = new Unlock("ChanceFreeShopItem2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Trade");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("MoneyAtLevelStart", "Trait", false, num3, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Trade");
		unlock8.upgrade = "MoneyAtLevelStart2";
		unlock8.unavailable = false;
		unlock7 = new Unlock("MoneyAtLevelStart2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Trade");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("VendorsDropShopItem", "Trait", false, num2, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("ChanceFreeShopItem");
		unlock8.categories.Add("Trade");
		unlock8.upgrade = "VendorsDropShopItem2";
		unlock8.unavailable = false;
		unlock7 = new Unlock("VendorsDropShopItem2", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.categories.Add("Trade");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("CannibalizeRestoresHealth", "Trait", false, 0, 0, num23);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Cannibal");
		unlock8.cancellations.Add("Bite");
		unlock8.cancellations.Add("BloodRestoresHealth");
		unlock8.cancellations.Add("BloodyMess");
		unlock8.cancellations.Add("BananaLover");
		unlock8.cancellations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("OilRestoresHealth");
		}
		unlock8.recommendations.Add("Cannibalize");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("NoFollowers", "Trait", false, 0, 0, num21);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Cannibal");
		unlock8.cancellations.Add("MoreFollowers");
		unlock8.cancellations.Add("ZombieArmy");
		unlock8.cancellations.Add("LowCostJobs");
		unlock8.cancellations.Add("Unlikeable");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("TheLaw", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Cop");
		unlock8.cancellations.Add("GenericAgentsAligned");
		unlock8.cancellations.Add("Naked");
		unlock8.cancellations.Add("RandomPeopleAligned");
		unlock8.cancellations.Add("MustPayCops");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("CantSpeakEnglish", "Trait", false, 0, 0, num22);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Gorilla");
		unlock8.cancellations.Add("Translator");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("CantUseGuns", "Trait", false, 0, 0, num21);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Gorilla");
		unlock8.cancellations.Add("CantUseWeapons");
		unlock8.cancellations.Add("CantUseWeapons2");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("CantAttack");
		}
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Guns");
		unlock7 = new Unlock("HatesScientist", "Trait", false, 0, 0, num20);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Gorilla");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("BananaLover", "Trait", false, 0, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Gorilla");
		unlock8.cancellations.Add("BloodRestoresHealth");
		unlock8.cancellations.Add("CannibalizeRestoresHealth");
		unlock8.cancellations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("OilRestoresHealth");
		}
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Trade");
		unlock8.upgrade = "BananaLover2";
		unlock7 = new Unlock("BananaLover2", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Gorilla");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Defense");
		unlock8.categories.Add("Trade");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("Naked", "Trait", false, 0, 0, num23);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("ShapeShifter");
		unlock8.cancellations.Add("Suspicious");
		unlock8.cancellations.Add("Unlikeable");
		unlock8.cancellations.Add("Likeable");
		unlock8.cancellations.Add("TheLaw");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.cancellations.Add("MustPayCops");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("Diminutive", "Trait", false, 0, 0, num22);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("ShapeShifter");
		unlock8.cancellations.Add("Toss");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Defense");
		unlock7 = new Unlock("ArtOfTheDeal", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Shopkeeper");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Trade");
		unlock7 = new Unlock("OperateSlowly", "Trait", false, 0, 0, num19);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Slavemaster");
		unlock8.cancellations.Add("OperateQuickly");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("BloodRestoresHealth", "Trait", false, 0, 0, num22);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Vampire");
		unlock8.cancellations.Add("Cannibalize");
		unlock8.cancellations.Add("CannibalizeRestoresHealth");
		unlock8.cancellations.Add("BananaLover");
		unlock8.cancellations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("OilRestoresHealth");
		}
		unlock8.recommendations.Add("Bite");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Defense");
		unlock7 = new Unlock("InvisibleToCameras", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Vampire");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Stealth");
		unlock7 = new Unlock("Bloodlust", "Trait", false, 0, 0, num17);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Werewolf");
		unlock8.cancellations.Add("Cannibalize");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "Bloodlust2";
		unlock7 = new Unlock("Bloodlust2", "Trait", false, 0, 0, num17);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Werewolf");
		unlock8.cancellations.Add("Cannibalize");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("CantUseWeapons2", "Trait", false, 0, 0, num23);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Werewolf");
		unlock8.cancellations.Add("Toss");
		unlock8.cancellations.Add("CantUseGuns");
		unlock8.cancellations.Add("CantUseWeapons");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Guns");
		unlock7 = new Unlock("ResistBulletsTrait", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Zombie");
		unlock8.cancellations.Add("KnockbackMore");
		unlock8.cancellations.Add("KnockbackLess");
		unlock8.cancellations.Add("KnockbackLess2");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "ResistBulletsTrait2";
		unlock7 = new Unlock("ResistBulletsTrait2", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Zombie");
		unlock8.cancellations.Add("KnockbackMore");
		unlock8.cancellations.Add("KnockbackLess");
		unlock8.cancellations.Add("KnockbackLess2");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("KnockWeapons", "Trait", false, 0, 0, num15);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Werewolf");
		unlock8.cancellations.Add("ChanceToKnockWeapons");
		unlock8.onlyInCharacterCreation = true;
		unlock8.isUpgrade = true;
		unlock8.categories.Add("Melee");
		unlock7 = new Unlock("Zombify", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Zombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("FleshFeast", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Zombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Defense");
		unlock8.upgrade = "FleshFeast2";
		unlock7 = new Unlock("FleshFeast2", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Zombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Melee");
		unlock8.categories.Add("Defense");
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("EveryoneHatesZombie", "Trait", false, 0, 0, num26);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Zombie");
		unlock8.cancellations.Add("GenericAgentsAligned");
		unlock8.cancellations.Add("HatesBlahds");
		unlock8.cancellations.Add("HatesCrepes");
		unlock8.cancellations.Add("HatesGorilla");
		unlock8.cancellations.Add("HatesScientist");
		unlock8.cancellations.Add("Naked");
		unlock8.cancellations.Add("Likeable");
		unlock8.cancellations.Add("Unlikeable");
		unlock8.cancellations.Add("Suspicious");
		unlock8.cancellations.Add("RandomPeopleSecretHate");
		unlock8.cancellations.Add("RandomPeopleAligned");
		unlock8.cancellations.Add("MustPayCops");
		if (this.gc.dcContent)
		{
			unlock8.cancellations.Add("OwnersNotHostile");
			unlock8.cancellations.Add("MechHateTrait");
		}
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("RandomPeopleSecretHate", "Trait", false, 0, 0, num25);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Slavemaster");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("Unlikeable", "Trait", false, 0, 0, num24);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Gorilla");
		unlock8.cancellations.Add("Likeable");
		unlock8.cancellations.Add("Suspicious");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.cancellations.Add("Naked");
		unlock8.cancellations.Add("NoFollowers");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("Likeable", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Bartender");
		unlock8.cancellations.Add("Unlikeable");
		unlock8.cancellations.Add("Naked");
		unlock8.cancellations.Add("Suspicious");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("FightsFires", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Firefighter");
		unlock8.cancellations.Add("Unlikeable");
		unlock8.cancellations.Add("Naked");
		unlock8.cancellations.Add("Suspicious");
		unlock8.cancellations.Add("EveryoneHatesZombie");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Social");
		unlock7 = new Unlock("Addict", "Trait", false, 0, 0, num23);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Businessman");
		unlock8.onlyInCharacterCreation = true;
		unlock8.categories.Add("Negative");
		unlock8.categories.Add("Defense");
		unlock8.cancellations.Add("Rechargeable");
		unlock8.cantLose = true;
		unlock8.cantSwap = true;
		unlock7 = new Unlock("WerewolfAwareness", "Trait", false, 0, 0, num11);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.prerequisites.Add("Vampire");
		unlock8.onlyInCharacterCreation = true;
		unlock8.cantLose = true;
		unlock8.cantSwap = true;
		unlock7 = new Unlock("BumpsDontEndCamouflage", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("InvisibleLimitedItem");
		unlock8.unavailable = true;
		unlock7 = new Unlock("FailedAttacksDontEndCamouflage", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("InvisibleLimitedItem");
		unlock8.unavailable = true;
		unlock7 = new Unlock("FasterCharge", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Charge");
		unlock8.unavailable = true;
		unlock7 = new Unlock("ChargeMorePowerful", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Charge");
		unlock8.unavailable = true;
		unlock7 = new Unlock("ChargeNoTrip", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Charge");
		unlock8.unavailable = true;
		unlock7 = new Unlock("ChargeNoHealthLoss", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Charge");
		unlock8.unavailable = true;
		unlock7 = new Unlock("CannibalizeFaster", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Cannibalize");
		unlock8.unavailable = true;
		unlock7 = new Unlock("CannibalizeMoreHealth", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Cannibalize");
		unlock8.unavailable = true;
		unlock7 = new Unlock("CannibalizeNoAnnoy", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Cannibalize");
		unlock8.unavailable = true;
		unlock7 = new Unlock("JokesNeverCauseHate", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Joke");
		unlock8.unavailable = true;
		unlock7 = new Unlock("JokesMoreSuccessful", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Joke");
		unlock8.upgrade = "JokesAlwaysSuccessful";
		unlock8.unavailable = true;
		unlock7 = new Unlock("JokesAlwaysSuccessful", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("LessArrestXPLoss", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Handcuffs");
		unlock8.upgrade = "NoArrestXPLoss";
		unlock8.unavailable = true;
		unlock7 = new Unlock("NoArrestXPLoss", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.isUpgrade = true;
		unlock8.unavailable = true;
		unlock7 = new Unlock("FasterLunge", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Lunge");
		unlock8.unavailable = true;
		unlock7 = new Unlock("HackImmediate", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Laptop");
		unlock8.unavailable = true;
		unlock7 = new Unlock("HackingMakesNoSound", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Laptop");
		unlock8.unavailable = true;
		unlock7 = new Unlock("HacksBlowUpObjects", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Laptop");
		unlock8.unavailable = true;
		unlock7 = new Unlock("PossessShorterCooldown", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Possess");
		unlock8.unavailable = true;
		unlock7 = new Unlock("NoDepossessHealthLoss", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Possess");
		unlock8.unavailable = true;
		unlock7 = new Unlock("NoPossessHate", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Possess");
		unlock8.unavailable = true;
		unlock7 = new Unlock("SlavesDontMutiny", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Enslave");
		unlock8.unavailable = true;
		unlock7 = new Unlock("BiggerSlaveHelmetExplosions", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Enslave");
		unlock8.unavailable = true;
		unlock7 = new Unlock("LegalEnslavement", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Enslave");
		unlock8.unavailable = true;
		unlock7 = new Unlock("AgentsDontSeePickpocket", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("StealingGlove");
		unlock8.unavailable = true;
		unlock7 = new Unlock("BiteFaster", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Bite");
		unlock8.unavailable = true;
		unlock7 = new Unlock("BiteGainMoreHealth", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Bite");
		unlock8.unavailable = true;
		unlock7 = new Unlock("BiteNoAnnoy", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Bite");
		unlock8.unavailable = true;
		unlock7 = new Unlock("BiteFullHealth", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("Bite");
		unlock8.unavailable = true;
		unlock7 = new Unlock("WerewolfLastLonger", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("WerewolfTransform");
		unlock8.unavailable = true;
		unlock7 = new Unlock("WerewolfShorterCooldown", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("WerewolfTransform");
		unlock8.unavailable = true;
		unlock7 = new Unlock("WerewolfNoDizzy", "Trait", false, 0, 0, num14);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("WerewolfTransform");
		unlock8.unavailable = true;
		unlock7 = new Unlock("FasterZombieSpitCharge", "Trait", false, 0, 0, num12);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("ZombieSpit");
		unlock8.unavailable = true;
		unlock7 = new Unlock("NoZombieSpitHealthLoss", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("ZombieSpit");
		unlock8.unavailable = true;
		unlock7 = new Unlock("NoChloroformCooldown", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("ChloroformHankie");
		unlock8.unavailable = true;
		unlock7 = new Unlock("ZombiesStronger", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("ZombieSpit");
		unlock8.leadingTraits.Add("Zombify");
		unlock8.unavailable = true;
		unlock7 = new Unlock("ZombiesFaster", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("ZombieSpit");
		unlock8.leadingTraits.Add("Zombify");
		unlock8.unavailable = true;
		unlock7 = new Unlock("StrongerWaterCannon", "Trait", false, 0, 0, num13);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.specialAbilities.Add("WaterCannon");
		unlock8.unavailable = true;
		unlock7 = new Unlock("EnduranceTrait", "Trait", false, 0, 0, 0);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.unavailable = true;
		unlock7 = new Unlock("SpeedTrait", "Trait", false, 0, 0, 0);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.unavailable = true;
		unlock7 = new Unlock("StrengthTrait", "Trait", false, 0, 0, 0);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.unavailable = true;
		unlock7 = new Unlock("AccuracyTrait", "Trait", false, 0, 0, 0);
		unlock8 = this.AddUnlock(unlock7);
		unlock8.unavailable = true;
		this.AddUnlock("DidSomethingCool", "Achievement", false);
		this.AddUnlock("DidSomethingCool2", "Achievement", false);
		Unlock unlock9 = new Unlock("Shotgun", "Item", true, 0, num7, num29);
		Unlock unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("MachineGun", "Item", false, num4, num9, num30);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Revolver", "Item", false, num4, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("MachineGun");
		unlock9 = new Unlock("RocketLauncher", "Item", false, num5, num10, num31);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("MachineGun");
		unlock9 = new Unlock("Flamethrower", "Item", false, num4, num9, num30);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("FireExtinguisher", "Item", false, num2, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("LeafBlower", "Item", false, num2, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("ShrinkRay", "Item", false, num3, num8, num30);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("LeafBlower");
		unlock9 = new Unlock("WaterPistol", "Item", false, num4, num9, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("ShrinkRay");
		unlock9 = new Unlock("Grenade", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("GrenadeEMP", "Item", false, num, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("GrenadeDizzy", "Item", false, num2, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("GrenadeWarp", "Item", false, num2, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("LandMine", "Item", false, num3, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("GrenadeEMP");
		unlock10.prerequisites.Add("GrenadeDizzy");
		unlock9 = new Unlock("MolotovCocktail", "Item", false, num3, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("GrenadeEMP");
		unlock10.prerequisites.Add("GrenadeDizzy");
		unlock9 = new Unlock("ParalyzerTrap", "Item", false, num, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("BearTrap", "Item", false, num3, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("ParalyzerTrap");
		unlock9 = new Unlock("DoorDetonator", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("OilContainer", "Item", false, num4, num9, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("TimeBomb", "Item", false, num4, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("DoorDetonator");
		unlock9 = new Unlock("ExplosiveStimulator", "Item", false, num4, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("TimeBomb");
		unlock9 = new Unlock("Fireworks", "Item", false, num4, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("TimeBomb");
		unlock9 = new Unlock("Sword", "Item", true, 0, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Sledgehammer", "Item", false, num3, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Sword");
		unlock9 = new Unlock("BraceletStrength", "Item", false, num4, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Sledgehammer");
		unlock9 = new Unlock("MeleeDurabilityDoubler", "Item", false, num2, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("HardHat", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("GasMask", "Item", false, num3, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("BulletproofVest", "Item", false, num4, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("ArmorDurabilityDoubler", "Item", false, num2, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("MeleeDurabilityDoubler");
		unlock9 = new Unlock("Lockpick", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("HackingTool", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Silencer", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("AccuracyMod", "Item", false, num, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Silencer");
		unlock9 = new Unlock("RateOfFireMod", "Item", false, num, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("AccuracyMod");
		unlock9 = new Unlock("AmmoCapacityMod", "Item", false, num2, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("AccuracyMod");
		unlock9 = new Unlock("IdentifyWand", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("CritterUpper", "Item", true, 0, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("ElectroPill", "Item", false, num2, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Giantizer", "Item", false, num3, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("ElectroPill");
		unlock9 = new Unlock("Shrinker", "Item", false, num3, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Giantizer");
		unlock9 = new Unlock("KillerThrower", "Item", false, num3, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("RagePoison", "Item", false, num3, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Giantizer");
		unlock9 = new Unlock("CyanidePill", "Item", false, num4, num9, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("KillerThrower");
		unlock10.prerequisites.Add("RagePoison");
		unlock9 = new Unlock("Cologne", "Item", false, num3, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Antidote", "Item", false, num4, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("FourLeafClover", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("CubeOfLampey", "Item", false, num3, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("AmmoStealer", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("AmmoProcessor", "Item", false, num3, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("AmmoStealer");
		unlock9 = new Unlock("KillProfiterAmmo", "Item", false, num4, num9, num30);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("AmmoProcessor");
		unlock10.prerequisites.Add("AmmoStealer");
		unlock9 = new Unlock("MiniFridge", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("FoodProcessor", "Item", false, num3, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("KillProfiterHealth", "Item", false, num4, num9, num31);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("FoodProcessor");
		unlock9 = new Unlock("QuickEscapeTeleporter", "Item", false, num2, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("ResurrectionShampoo", "Item", false, num5, num9, num30);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("QuickEscapeTeleporter");
		unlock10.prerequisites.Add("KillProfiterHealth");
		unlock9 = new Unlock("CardboardBox", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("HologramItem", "Item", false, num, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("WindowCutter", "Item", false, num2, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("HearingBlocker", "Item", false, num2, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Blindenizer", "Item", false, num3, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("HearingBlocker");
		unlock9 = new Unlock("MemoryEraser", "Item", false, num3, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Blindenizer");
		unlock9 = new Unlock("WallBypasser", "Item", false, num3, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("HologramItem");
		unlock9 = new Unlock("BodySwapper", "Item", false, num4, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("WallBypasser");
		unlock9 = new Unlock("SafeBuster", "Item", false, num3, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("WindowCutter");
		unlock9 = new Unlock("SlaveHelmetRemover", "Item", false, num, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("SkeletonKey", "Item", false, num4, num9, num30);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("WallBypasser");
		unlock10.prerequisites.Add("WindowCutter");
		unlock9 = new Unlock("FreeItemVoucher", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("HiringVoucher", "Item", false, num2, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("KillProfiter", "Item", false, num3, num8, num30);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("HiringVoucher");
		unlock9 = new Unlock("Boombox", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Hypnotizer", "Item", false, num, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Hypnotizer2", "Item", false, num2, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Hypnotizer");
		unlock9 = new Unlock("Haterator", "Item", false, num3, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Hypnotizer2");
		unlock9 = new Unlock("WalkieTalkie", "Item", false, num4, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Haterator");
		unlock9 = new Unlock("FriendPhone", "Item", false, num5, num9, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Boombox");
		unlock9 = new Unlock("Necronomicon", "Item", false, num4, num8, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("FriendPhone");
		unlock9 = new Unlock("BooUrn", "Item", false, num4, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Necronomicon");
		unlock9 = new Unlock("MonkeyBarrel", "Item", false, num4, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("FriendPhone");
		unlock9 = new Unlock("Money", "Item", true, num5, num10, num32);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("BaconCheeseburger", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("HamSandwich", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("Banana", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("Whiskey", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("Beer", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("Rock", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("Fud", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("BloodBag", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("Syringe", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.unavailable = true;
		unlock9 = new Unlock("Shuriken", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("FirstAidKit", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("CodPiece", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("SoldierHelmet", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("BaseballBat", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Wrench", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Axe", "Item", true, 0, num7, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Crowbar", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("Cigarettes", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("CigaretteLighter", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Cocaine", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Steroids", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Knife", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Pistol", "Item", true, 0, num7, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("PoliceBaton", "Item", true, 0, num6, num27);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("TranquilizerGun", "Item", true, 0, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Taser", "Item", true, 0, num8, num30);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("FreezeRay", "Item", true, 0, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("GhostBlaster", "Item", true, 0, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("SafeCrackingTool", "Item", true, 0, num8, num29);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("Translator", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.cancellations.Add("CantSpeakEnglish");
		unlock9 = new Unlock("FireproofSuit", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock9 = new Unlock("PortableSellOMatic", "Item", true, 0, num7, num28);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.freeItem = true;
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("DrinkMixer", "Item", false, 0, 0, num11);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Bartender");
		unlock10.recommendations.Add("ServeDrinks");
		unlock10.onlyInCharacterCreation = true;
		unlock9 = new Unlock("SlaveHelmetRemote", "Item", false, 0, 0, num11);
		unlock10 = this.AddUnlock(unlock9);
		unlock10.prerequisites.Add("Slavemaster");
		unlock10.recommendations.Add("Enslave");
		unlock10.recommendations.Add("Taser");
		unlock10.onlyInCharacterCreation = true;
		if (this.gc.dcContent)
		{
			unlock9 = new Unlock("BombMaker", "Item", true, num4, num9, num30);
			unlock10 = this.AddUnlock(unlock9);
			unlock10.prerequisites.Add("AmmoProcessor");
		}
		GameController.gameController.sessionDataBig.extraUnlocks.Clear();
		GameController.gameController.sessionDataBig.agentUnlocks.Clear();
		GameController.gameController.sessionDataBig.homeBaseUnlocks.Clear();
		GameController.gameController.sessionDataBig.bigQuestUnlocks.Clear();
		GameController.gameController.sessionDataBig.challengeUnlocks.Clear();
		GameController.gameController.sessionDataBig.floorUnlocks.Clear();
		GameController.gameController.sessionDataBig.traitUnlocks.Clear();
		GameController.gameController.sessionDataBig.traitUnlocksCharacterCreation.Clear();
		GameController.gameController.sessionDataBig.abilityUnlocks.Clear();
		GameController.gameController.sessionDataBig.itemUnlocks.Clear();
		GameController.gameController.sessionDataBig.freeItemUnlocks.Clear();
		GameController.gameController.sessionDataBig.itemUnlocksCharacterCreation.Clear();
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
		foreach (Unlock unlock11 in this.gc.sessionDataBig.unlocks)
		{
			string unlockType = unlock11.unlockType;
			switch (unlockType)
			{
			case "Extra":
				GameController.gameController.sessionDataBig.extraUnlocks.Add(unlock11);
				Unlock.extraCount++;
				break;
			case "HomeBase":
				GameController.gameController.sessionDataBig.homeBaseUnlocks.Add(unlock11);
				Unlock.homeBaseCount++;
				break;
			case "Agent":
				GameController.gameController.sessionDataBig.agentUnlocks.Add(unlock11);
				Unlock.agentCount++;
				break;
			case "BigQuest":
				GameController.gameController.sessionDataBig.bigQuestUnlocks.Add(unlock11);
				Unlock.bigQuestCount++;
				break;
			case "Challenge":
				GameController.gameController.sessionDataBig.challengeUnlocks.Add(unlock11);
				Unlock.challengeCount++;
				break;
			case "Floor":
				GameController.gameController.sessionDataBig.floorUnlocks.Add(unlock11);
				Unlock.floorCount++;
				break;
			case "Trait":
				if (!unlock11.unavailable)
				{
					if (unlock11.onlyInCharacterCreation)
					{
						GameController.gameController.sessionDataBig.traitUnlocksCharacterCreation.Add(unlock11);
						Unlock.traitCountCharacterCreation++;
					}
					else
					{
						GameController.gameController.sessionDataBig.traitUnlocks.Add(unlock11);
						GameController.gameController.sessionDataBig.traitUnlocksCharacterCreation.Add(unlock11);
						Unlock.traitCount++;
						Unlock.traitCountCharacterCreation++;
					}
				}
				break;
			case "Ability":
				GameController.gameController.sessionDataBig.abilityUnlocks.Add(unlock11);
				Unlock.abilityCount++;
				break;
			case "Item":
				if (unlock11.unavailable && unlock11.freeItem)
				{
					GameController.gameController.sessionDataBig.freeItemUnlocks.Add(unlock11);
					Unlock.itemCountFree++;
				}
				else if (unlock11.onlyInCharacterCreation && unlock11.freeItem)
				{
					GameController.gameController.sessionDataBig.freeItemUnlocks.Add(unlock11);
					GameController.gameController.sessionDataBig.itemUnlocksCharacterCreation.Add(unlock11);
					Unlock.itemCountFree++;
					Unlock.itemCountCharacterCreation++;
				}
				else if (unlock11.onlyInCharacterCreation)
				{
					GameController.gameController.sessionDataBig.itemUnlocksCharacterCreation.Add(unlock11);
					Unlock.itemCountCharacterCreation++;
				}
				else
				{
					GameController.gameController.sessionDataBig.itemUnlocks.Add(unlock11);
					GameController.gameController.sessionDataBig.itemUnlocksCharacterCreation.Add(unlock11);
					GameController.gameController.sessionDataBig.freeItemUnlocks.Add(unlock11);
					Unlock.itemCount++;
					Unlock.itemCountCharacterCreation++;
					Unlock.itemCountFree++;
				}
				break;
			case "Loadout":
				GameController.gameController.sessionDataBig.loadoutUnlocks.Add(unlock11);
				Unlock.loadoutCount++;
				break;
			case "Achievement":
				GameController.gameController.sessionDataBig.achievementUnlocks.Add(unlock11);
				Unlock.achievementCount++;
				break;
			}
		}
		if (this.gc.consoleVersion)
		{
			this.SetInitialAchievements();
		}
		else if (!this.gc.debugMode)
		{
			if (this.gc.steamGog.Initialized())
			{
				this.SetInitialAchievements();
			}
			else
			{
				base.StartCoroutine(this.WaitToSetInitialAchievements());
			}
		}
	}

	private IEnumerator WaitToSetInitialAchievements()
	{
		while (!this.gc.steamGog.Initialized())
		{
			yield return new WaitForSeconds(0.1f);
		}
		this.SetInitialAchievements();
		yield break;
	}

	public void SetInitialAchievements()
	{
		if (this.gc.usingGog)
		{
			this.gc.steamGog.RequestUserStatsAndAchievements();
			base.StartCoroutine(this.WaitForAchievementRequest());
		}
		else
		{
			this.SetInitialAchievements2();
		}
	}

	private IEnumerator WaitForAchievementRequest()
	{
		while (!this.retrievedUserStatsAndAchievementsGog)
		{
			yield return new WaitForSeconds(0.1f);
		}
		this.SetInitialAchievements2();
		yield break;
	}

	public void SetInitialAchievements2()
	{
		foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
		{
			if (unlock.unlocked)
			{
				if (unlock.unlockType == "Agent" || unlock.unlockType == "Floor")
				{
					if (unlock.unlockName != "Cop2" && unlock.unlockName != "Doctor" && unlock.unlockName != "Gangbanger" && unlock.unlockName != "Hacker" && unlock.unlockName != "Hobo" && unlock.unlockName != "UpperCruster" && unlock.unlockName != "Soldier" && unlock.unlockName != "Thief" && unlock.unlockName != "Floor1" && unlock.unlockName != "Guard2")
					{
						this.SetAchievement(unlock.unlockType + "_" + unlock.unlockName);
					}
				}
				else if (unlock.unlockType == "Extra")
				{
					this.SetAchievement(unlock.unlockName);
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
		case "ManyWerewolf":
			if (myUnlock.progressCount >= this.werewolfUnlockAmount)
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
		case "Bouncer":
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
		case "Floor4":
			if (myUnlock.progressList.Count >= 5)
			{
				return true;
			}
			break;
		case "Floor5":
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
		case "RandomLevelThemes":
			text = this.gc.nameDB.GetName("CompleteLevel", "Unlock") + " " + this.gc.nameDB.GetName("Floor", "Interface") + " 5-2";
			break;
		case "MixedUpLevels":
			text = this.gc.nameDB.GetName("CompleteLevel", "Unlock") + " " + this.gc.nameDB.GetName("Floor", "Interface") + " 4-2";
			break;
		case "QuickGame":
			text = this.gc.nameDB.GetName("CompleteLevel", "Unlock") + " " + this.gc.nameDB.GetName("Floor", "Interface") + " 5-1";
			break;
		case "GorillaTown":
			text = this.gc.nameDB.GetName("CompleteGameWith", "Unlock") + ":\n" + this.gc.nameDB.GetName("Gorilla", "Agent");
			break;
		case "ManyWerewolf":
		{
			text = string.Concat(new object[]
			{
				this.gc.nameDB.GetName("Kill", "Interface"),
				"\n",
				this.gc.nameDB.GetName("Werewolf", "Agent"),
				" x",
				this.werewolfUnlockAmount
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
				this.werewolfUnlockAmount
			});
			break;
		}
		case "AssassinsEveryLevel":
			text = this.gc.nameDB.GetName("Kill", "Interface") + " " + this.gc.nameDB.GetName("Assassin", "Agent");
			break;
		case "SupercopsReplaceCops":
			text = this.gc.nameDB.GetName("UseObject", "Interface") + " " + this.gc.nameDB.GetName("AlarmButton", "Object");
			break;
		case "NoSlums":
			text = this.gc.nameDB.GetName("CompleteFloor1", "Unlock");
			break;
		case "NoIndustrial":
			text = this.gc.nameDB.GetName("CompleteFloor2", "Unlock");
			break;
		case "NoPark":
			text = this.gc.nameDB.GetName("CompleteFloor3", "Unlock");
			break;
		case "NoDowntown":
			text = this.gc.nameDB.GetName("CompleteFloor4", "Unlock");
			break;
		case "NoUptown":
			text = this.gc.nameDB.GetName("CompleteFloor5", "Unlock");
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
		case "Firefighter":
			text = string.Concat(new object[]
			{
				this.gc.nameDB.GetName("Extinguish", "Unlock"),
				"\n",
				this.gc.nameDB.GetName("Fire", "Object"),
				" x",
				this.fireUnlockAmount,
				"\n",
				this.gc.nameDB.GetName("WithFireExtinguisher", "Interface"),
				"\n",
				this.gc.nameDB.GetName("InSingleGame", "Unlock")
			});
			break;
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
		case "Mafia":
			text = this.gc.nameDB.GetName("HireMafiaElection", "Unlock");
			break;
		case "RobotPlayer":
			text = string.Concat(new string[]
			{
				this.gc.nameDB.GetName("VerbHackingTool", "Interface"),
				" ",
				this.gc.nameDB.GetName("CopBot", "Agent"),
				"/",
				this.gc.nameDB.GetName("Robot", "Agent")
			});
			break;
		case "Bouncer":
		{
			text = this.gc.nameDB.GetName("Bribe", "Interface") + "\n" + this.gc.nameDB.GetName("Bouncer", "Agent") + " x5";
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
			text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonCustomCharacters", "Unlock");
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
			text = this.gc.nameDB.GetName("CompleteFloor1With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonOverpoweredCharacters", "Unlock");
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
				string text3 = this.gc.nameDB.GetName(myUnlock.progressList[j], "Agent");
				if (text3.Contains("E_"))
				{
					text3 = myUnlock.progressList[j];
				}
				text = text + "\n" + text3;
			}
			break;
		}
		case "Floor3":
		{
			text = this.gc.nameDB.GetName("CompleteFloor2With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonOverpoweredCharacters", "Unlock");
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
				string text4 = this.gc.nameDB.GetName(myUnlock.progressList[k], "Agent");
				if (text4.Contains("E_"))
				{
					text4 = myUnlock.progressList[k];
				}
				text = text + "\n" + text4;
			}
			break;
		}
		case "Floor4":
		{
			text = this.gc.nameDB.GetName("CompleteFloor3With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonOverpoweredCharacters", "Unlock");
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
			for (int l = 0; l < myUnlock.progressList.Count; l++)
			{
				string text5 = this.gc.nameDB.GetName(myUnlock.progressList[l], "Agent");
				if (text5.Contains("E_"))
				{
					text5 = myUnlock.progressList[l];
				}
				text = text + "\n" + text5;
			}
			break;
		}
		case "Floor5":
		{
			text = this.gc.nameDB.GetName("CompleteFloor4With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonOverpoweredCharacters", "Unlock");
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
			for (int m = 0; m < myUnlock.progressList.Count; m++)
			{
				string text6 = this.gc.nameDB.GetName(myUnlock.progressList[m], "Agent");
				if (text6.Contains("E_"))
				{
					text6 = myUnlock.progressList[m];
				}
				text = text + "\n" + text6;
			}
			break;
		}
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

	public string GetChallengeName(string unlockName)
	{
		this.gc = GameController.gameController;
		if (unlockName.Contains("NoD_"))
		{
			string text = Regex.Replace(unlockName, "NoD_", string.Empty);
			return this.gc.nameDB.GetName("Remove", "Interface") + " - " + this.gc.nameDB.GetName("LevelFeeling" + text + "_Name", "Interface");
		}
		return this.gc.nameDB.GetName(unlockName, "Unlock");
	}
}
