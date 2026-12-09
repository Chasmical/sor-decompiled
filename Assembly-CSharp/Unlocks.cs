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
				return;
			}
			if (this.gc.steamGog.Initialized())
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
			return;
		}
		if (this.gc.sessionDataBig.usingSteam && this.gc.steamGog.Initialized())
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
			return;
		}
		if (this.gc.steamGog.Initialized())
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
		bool dcContent = this.gc.dcContent;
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
		if (!this.gc.consoleVersion && this.gc.sessionDataBig.usingSteam && this.gc.steamGog.Initialized())
		{
			this.gc.steamGog.StoreStats();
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
				if (unlock.unlockName == unlockName && unlock.unlockType == unlockType)
				{
					if (!unlock.unlocked)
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
						if (unlockType == "Trait")
						{
							this.gc.sessionDataBig.newTraitQueue.Add(unlockName);
						}
						else if (unlockType == "Item")
						{
							this.gc.sessionDataBig.newRewardQueue.Add(unlockName);
						}
						if (this.gc.consoleVersion)
						{
							if (unlockType == "Agent" || unlockType == "Floor")
							{
								this.SetAchievement(unlockType + "_" + unlockName);
							}
							else if (unlockType == "Extra")
							{
								this.SetAchievement(unlockName);
							}
						}
						if (this.gc.multiplayerMode)
						{
							this.SaveUnlockData();
						}
						else
						{
							this.SaveUnlockData(true);
						}
					}
					if (this.gc.consoleVersion)
					{
						break;
					}
					if (unlockType == "Agent" || unlockType == "Floor")
					{
						this.SetAchievement(unlockType + "_" + unlockName);
						break;
					}
					if (unlockType == "Extra")
					{
						this.SetAchievement(unlockName);
						break;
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
		this.DoUnlockProgress(unlockName, unlockType, "", progressCountAddition);
	}

	public void DoUnlockProgress(string unlockName, string unlockType, string progressItem, int progressCountAddition)
	{
		if (this.CanDoUnlocks())
		{
			foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
			{
				if (unlock.unlockName == unlockName && unlock.unlockType == unlockType && !unlock.unlocked)
				{
					if (progressItem == "")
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
		if (unlockName == "Bouncer" || unlockName == "Courier" || unlockName == "Alien" || unlockName == "Guard" || unlockName == "Guard2" || unlockName == "Demolitionist" || unlockName == "MechPilot")
		{
			return true;
		}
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
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/"))
					{
						Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/");
					}
				}
				if (!Directory.Exists(text + "/CloudData/"))
				{
					Directory.CreateDirectory(text + "/CloudData/");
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
				else if (this.gc.usingUWP)
				{
					this.gc.uwpFunctions.SaveData(unlockSaveData, saveSlotText + "GameUnlocks");
				}
				else
				{
					if (this.gc.usingUWP)
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Create(text + "/CloudData/" + saveSlotText + "GameUnlocks.dat");
						binaryFormatter.Serialize(fileStream, unlockSaveData);
						fileStream.Close();
					}
					else
					{
						BinaryFormatter binaryFormatter2 = new BinaryFormatter();
						FileStream fileStream2 = File.Create(text + "/CloudData/Temp.dat");
						if (!File.Exists(text + "/CloudData/" + saveSlotText + "GameUnlocks.dat"))
						{
							File.Create(text + "/CloudData/" + saveSlotText + "GameUnlocks.dat");
						}
						binaryFormatter2.Serialize(fileStream2, unlockSaveData);
						fileStream2.Close();
						File.Replace(text + "/CloudData/Temp.dat", text + "/CloudData/" + saveSlotText + "GameUnlocks.dat", text + "/BackupData/" + saveSlotText + "BackupGameUnlocks.dat");
						if (this.gc.usingGDK)
						{
							this.gc.gdkFunctions.SaveData(unlockSaveData, saveSlotText + "GameUnlocks", binaryFormatter2);
						}
					}
					base.StartCoroutine(this.BackupGameUnlocks(text, saveSlotText, unlockSaveData));
					this.gc.steamGog.CloudSave(text + "/CloudData/" + saveSlotText + "GameUnlocks.dat");
				}
			}
			yield break;
		}
		catch
		{
			Debug.LogError("Couldn't save unlock data!");
			yield break;
		}
		yield break;
	}

	private IEnumerator BackupGameUnlocks(string myDataPath, string saveSlot, UnlockSaveData data)
	{
		yield return new WaitForSeconds(1.5f);
		if (this.gc.usingUWP)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Create(myDataPath + "/BackupData/" + saveSlot + "BackupGameUnlocks.dat");
			binaryFormatter.Serialize(fileStream, data);
			fileStream.Close();
		}
		else
		{
			BinaryFormatter binaryFormatter2 = new BinaryFormatter();
			FileStream fileStream2 = File.Create(myDataPath + "/BackupData/Temp.dat");
			binaryFormatter2.Serialize(fileStream2, data);
			fileStream2.Close();
			File.Replace(myDataPath + "/BackupData/Temp.dat", myDataPath + "/BackupData/" + saveSlot + "BackupGameUnlocks.dat", myDataPath + "/BackupData/" + saveSlot + "BackupGameUnlocks2.dat");
		}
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
			return;
		}
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.LoadData(saveSlotText + "GameUnlocks", "LoadUnlockData", secondTry);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.LoadData(saveSlotText + "GameUnlocks", "LoadUnlockData", secondTry);
			return;
		}
		string text2 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (File.Exists(text2 + text))
		{
			this.LoadUnlockData2(secondTry, true, null);
			return;
		}
		this.LoadUnlockData2(secondTry, false, null);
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
			FileStream fileStream = null;
			try
			{
				UnlockSaveData unlockSaveData = null;
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					unlockSaveData = (UnlockSaveData)mySaveObject;
				}
				else
				{
					string text2 = Application.persistentDataPath;
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
					{
						text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text2 + text, FileMode.Open);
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
							this.gc.sessionDataBig.customCharacterSlots.Add("");
							this.gc.sessionDataBig.customCharacterSlotsDetails.Add(new SaveCharacterData());
						}
					}
					else if (this.gc.sessionDataBig.customCharacterSlots.Count == 8)
					{
						for (int j = 0; j < 8; j++)
						{
							this.gc.sessionDataBig.customCharacterSlots.Add("");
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
				return;
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load GameUnlocks, Trying Backup");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.CopyToCorrupted(text, "GameUnlocks.dat", saveSlotText);
					this.LoadUnlockData(true);
				}
				else
				{
					Debug.LogError("Couldn't load unlock data!");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.CopyToCorrupted(text, "BackupGameUnlocks2.dat", saveSlotText);
					this.LoadInitialUnlocks();
				}
				return;
			}
		}
		if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
		{
			Debug.Log("Failed to Load GameUnlocks (File Not Found), Trying Backup");
			this.LoadUnlockData(true);
			return;
		}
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
			else if (this.gc.usingUWP)
			{
				this.gc.uwpFunctions.SaveData(unlockSaveData2, saveSlotText + "GameUnlocks");
			}
			else
			{
				string text9 = Application.persistentDataPath;
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text9 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				BinaryFormatter binaryFormatter2 = new BinaryFormatter();
				FileStream fileStream2 = File.Create(text9 + "/CloudData/" + saveSlotText + "GameUnlocks.dat");
				binaryFormatter2.Serialize(fileStream2, unlockSaveData2);
				fileStream2.Close();
				if (this.gc.usingGDK)
				{
					this.gc.gdkFunctions.SaveData(unlockSaveData2, saveSlotText + "GameUnlocks", binaryFormatter2);
				}
			}
			this.LoadUnlockData(false);
		}
		catch
		{
			Debug.LogError("Couldn't load unlock data!");
			this.LoadInitialUnlocks();
		}
	}

	public void CopyToCorrupted(string myFileName, string myFileNameOnly, string saveSlot)
	{
		try
		{
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text + "/Corrupted/"))
			{
				Directory.CreateDirectory(text + "/Corrupted/");
			}
			if (File.Exists(text + "/Corrupted/" + saveSlot + myFileNameOnly))
			{
				if (!this.gc.usingUWP)
				{
					File.Replace(text + myFileName, text + "/Corrupted/" + saveSlot + myFileNameOnly, string.Concat(new string[] { text, "/Corrupted/", saveSlot, "2-", myFileNameOnly }));
				}
			}
			else if (!this.gc.usingUWP)
			{
				File.Copy(text + myFileName, text + "/Corrupted/" + saveSlot + myFileNameOnly);
			}
		}
		catch
		{
			Debug.LogError(string.Concat(new string[] { "Failed to copy to Corrupted folder: ", myFileName, " - ", myFileNameOnly, " - ", saveSlot }));
		}
	}

	public void DeleteUnlockData()
	{
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.DeleteData(saveSlotText + "GameUnlocks");
		}
		else if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.DeleteData();
		}
		else if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.DeleteData();
		}
		else
		{
			string text = Application.persistentDataPath;
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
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
		this.PostDeleteData();
	}

	public void PostDeleteData()
	{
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
				unlock2.upgrade = "";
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
		this.AddUnlock(unlock).cancellations.Add("InfiniteMeleeDurability");
		unlock = new Unlock("LowHealth", "Challenge", true);
		this.AddUnlock(unlock).cancellations.Add("HalfHealth");
		unlock = new Unlock("EveryoneHatesYou", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("TimeLimit", "Challenge", true);
		Unlock unlock3 = this.AddUnlock(unlock);
		unlock3.cancellations.Add("TimeLimit2");
		unlock3.cancellations.Add("TimeLimitQuestsGiveMoreTime");
		unlock = new Unlock("TimeLimit2", "Challenge", false);
		Unlock unlock4 = this.AddUnlock(unlock);
		unlock4.cancellations.Add("TimeLimit");
		unlock4.cancellations.Add("TimeLimitQuestsGiveMoreTime");
		unlock = new Unlock("TimeLimitQuestsGiveMoreTime", "Challenge", false);
		Unlock unlock5 = this.AddUnlock(unlock);
		unlock5.cancellations.Add("TimeLimit");
		unlock5.cancellations.Add("TimeLimit2");
		unlock = new Unlock("SpeedUp", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("SlowDown", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("NoLevelFeelings", "Challenge", true);
		this.AddUnlock(unlock).cancellations.Add("LevelFeelingsEveryLevel");
		unlock = new Unlock("LevelFeelingsEveryLevel", "Challenge", true);
		this.AddUnlock(unlock).cancellations.Add("NoLevelFeelings");
		unlock = new Unlock("NewCharacterEveryLevel", "Challenge", false);
		this.AddUnlock(unlock).cancellations.Add("SuperSpecialCharacters");
		unlock = new Unlock("RocketLaunchers", "Challenge", false);
		Unlock unlock6 = this.AddUnlock(unlock);
		unlock6.cancellations.Add("NoMelee");
		unlock6.cancellations.Add("NoGuns");
		unlock = new Unlock("ZombieMutator", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("RogueVision", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("ExplodingBodies", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("NoCops", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("FullHealth", "Challenge", true);
		this.AddUnlock(unlock).cancellations.Add("HalfHealth");
		unlock = new Unlock("HalfHealth", "Challenge", true);
		Unlock unlock7 = this.AddUnlock(unlock);
		unlock7.cancellations.Add("LowHealth");
		unlock7.cancellations.Add("FullHealth");
		unlock = new Unlock("InfiniteMeleeDurability", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("InfiniteAmmo", "Challenge", true);
		Unlock unlock8 = this.AddUnlock(unlock);
		unlock8.cancellations.Add("NoGuns");
		unlock8.cancellations.Add("InfiniteAmmoNormalWeapons");
		unlock = new Unlock("InfiniteAmmoNormalWeapons", "Challenge", true);
		Unlock unlock9 = this.AddUnlock(unlock);
		unlock9.cancellations.Add("NoGuns");
		unlock9.cancellations.Add("InfiniteAmmo");
		unlock = new Unlock("RandomMutators", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("RandomLevelThemes", "Challenge", false);
		this.AddUnlock(unlock);
		unlock = new Unlock("MixedUpLevels", "Challenge", false);
		this.AddUnlock(unlock);
		unlock = new Unlock("NoLimits", "Challenge", true);
		this.AddUnlock(unlock);
		unlock = new Unlock("QuickGame", "Challenge", false);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("ContinuesMode", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoSlums", "Challenge", false);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoIndustrial", "Challenge", false);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoPark", "Challenge", false);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoDowntown", "Challenge", false);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoUptown", "Challenge", false);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("Endless", "Challenge", false);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("Sandbox", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_HarmAtIntervals", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_DropBombs", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_Ooze", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_WarZone", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_StatusEffectChange", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_Zombies", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_FindBombs", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_Lockdown", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_Riot", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_Killer", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoD_Bounty", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("NoCustomCharacters", "Challenge", true);
		this.AddUnlock(unlock).unavailable = true;
		unlock = new Unlock("SuperSpecialCharacters", "Challenge", true);
		Unlock unlock10 = this.AddUnlock(unlock);
		unlock10.cancellations.Add("NewCharacterEveryLevel");
		unlock10.unavailable = true;
		unlock = new Unlock("SpeedRun", "Challenge", true);
		Unlock unlock11 = this.AddUnlock(unlock);
		unlock11.cancellations.Add("SpeedRun2");
		unlock11.unavailable = true;
		unlock = new Unlock("SpeedRun2", "Challenge", true);
		Unlock unlock12 = this.AddUnlock(unlock);
		unlock12.cancellations.Add("SpeedRun");
		unlock12.unavailable = true;
		if (this.gc.releaseReady)
		{
			unlock = new Unlock("ZombiesWelcome", "Challenge", true);
			this.AddUnlock(unlock);
			unlock = new Unlock("SupercopsReplaceCops", "Challenge", false);
			this.AddUnlock(unlock);
			unlock = new Unlock("MoneyRewards", "Challenge", true);
			this.AddUnlock(unlock);
			unlock = new Unlock("GorillaTown", "Challenge", false);
			this.AddUnlock(unlock).unavailable = true;
			unlock = new Unlock("ManyWerewolf", "Challenge", false);
			this.AddUnlock(unlock);
			unlock = new Unlock("HighCost", "Challenge", true);
			this.AddUnlock(unlock);
			unlock = new Unlock("AssassinsEveryLevel", "Challenge", false);
			this.AddUnlock(unlock);
			unlock = new Unlock("DoctorsMoreImportant", "Challenge", true);
			this.AddUnlock(unlock);
			unlock = new Unlock("BigKnockbackForAll", "Challenge", true);
			this.AddUnlock(unlock);
			unlock = new Unlock("NoCowards", "Challenge", true);
			this.AddUnlock(unlock);
			unlock = new Unlock("CannibalsDontAttack", "Challenge", true);
			this.AddUnlock(unlock);
		}
		Unlock unlock13 = new Unlock("Assassin", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("InvisibleLimited");
		unlock13 = new Unlock("Athlete", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("Bartender", "Agent", false, 0, 0, 0);
		Unlock unlock14 = this.AddUnlock(unlock13);
		unlock14.recommendations.Add("ServeDrinks");
		unlock14.recommendations.Add("DrinkMixer");
		unlock13 = new Unlock("Businessman", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("Addict");
		unlock13 = new Unlock("Cannibal", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("Cannibalize");
		unlock13 = new Unlock("Comedian", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("Joke");
		unlock13 = new Unlock("Cop", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("Handcuffs");
		unlock13 = new Unlock("Cop2", "Agent", true, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("Doctor", "Agent", true, 0, 0, 0);
		Unlock unlock15 = this.AddUnlock(unlock13);
		unlock15.recommendations.Add("ChloroformHankie");
		unlock15.recommendations.Add("TranquilizerGun");
		unlock13 = new Unlock("Gangbanger", "Agent", true, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("GangbangerB", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("Gorilla", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("Hacker", "Agent", true, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("Laptop");
		unlock13 = new Unlock("Hobo", "Agent", true, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("UpperCruster", "Agent", true, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("Scientist", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("ShapeShifter", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("Possess");
		unlock13 = new Unlock("Shopkeeper", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("PortableSellOMatic");
		unlock13 = new Unlock("Slavemaster", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("Enslave");
		unlock13 = new Unlock("Soldier", "Agent", true, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("Thief", "Agent", true, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("Vampire", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("WerewolfAwareness");
		unlock13 = new Unlock("Werewolf", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("WerewolfTransform");
		unlock13 = new Unlock("Wrestler", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13);
		unlock13 = new Unlock("Zombie", "Agent", false, 0, 0, 0);
		Unlock unlock16 = this.AddUnlock(unlock13);
		unlock16.recommendations.Add("Zombify");
		unlock16.recommendations.Add("ZombieSpit");
		unlock13 = new Unlock("Firefighter", "Agent", false, 0, 0, 0);
		Unlock unlock17 = this.AddUnlock(unlock13);
		unlock17.recommendations.Add("WaterCannon");
		unlock17.recommendations.Add("FireExtinguisher");
		unlock13 = new Unlock("Mafia", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13).recommendations.Add("Shakedowner");
		unlock13 = new Unlock("RobotPlayer", "Agent", false, 0, 0, 0);
		this.AddUnlock(unlock13);
		if (this.gc.dcContent)
		{
			unlock13 = new Unlock("Bouncer", "Agent", true, 0, 0, 0);
			Unlock unlock18 = this.AddUnlock(unlock13);
			unlock18.recommendations.Add("Bodyguard");
			unlock18.dcUnlock = true;
			unlock13 = new Unlock("Courier", "Agent", true, 0, 0, 0);
			Unlock unlock19 = this.AddUnlock(unlock13);
			unlock19.recommendations.Add("RollerSkates");
			unlock19.dcUnlock = true;
			unlock13 = new Unlock("Alien", "Agent", true, 0, 0, 0);
			this.AddUnlock(unlock13).dcUnlock = true;
			unlock13 = new Unlock("Guard", "Agent", true, 0, 0, 0);
			this.AddUnlock(unlock13).dcUnlock = true;
			unlock13 = new Unlock("Guard2", "Agent", true, 0, 0, 0);
			this.AddUnlock(unlock13).dcUnlock = true;
			unlock13 = new Unlock("Demolitionist", "Agent", true, 0, 0, 0);
			this.AddUnlock(unlock13).dcUnlock = true;
			unlock13 = new Unlock("MechPilot", "Agent", true, 0, 0, 0);
			this.AddUnlock(unlock13).dcUnlock = true;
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
			Unlock unlock20 = new Unlock("Bouncer_BQ", "BigQuest", false);
			this.AddUnlock(unlock20).dcUnlock = true;
			unlock20 = new Unlock("Courier_BQ", "BigQuest", false);
			this.AddUnlock(unlock20).dcUnlock = true;
			unlock20 = new Unlock("Guard_BQ", "BigQuest", false);
			this.AddUnlock(unlock20).dcUnlock = true;
			unlock20 = new Unlock("Guard2_BQ", "BigQuest", true);
			this.AddUnlock(unlock20).dcUnlock = true;
			unlock20 = new Unlock("Demolitionist_BQ", "BigQuest", false);
			this.AddUnlock(unlock20).dcUnlock = true;
			unlock20 = new Unlock("MechPilot_BQ", "BigQuest", false);
			this.AddUnlock(unlock20).dcUnlock = true;
			unlock20 = new Unlock("Alien_BQ", "BigQuest", false);
			this.AddUnlock(unlock20).dcUnlock = true;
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
		int num26 = -9;
		int num27 = -10;
		int num28 = 1;
		int num29 = 2;
		int num30 = 3;
		int num31 = 4;
		int num32 = 5;
		Unlock unlock21 = new Unlock("Bite", "Ability", false, 0, 0, num15);
		Unlock unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Vampire");
		unlock22.cancellations.Add("CannibalizeRestoresHealth");
		unlock22.cancellations.Add("Electronic");
		unlock21 = new Unlock("Cannibalize", "Ability", false, 0, 0, num17);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Cannibal");
		unlock22.cancellations.Add("BloodRestoresHealth");
		unlock22.cancellations.Add("Electronic");
		unlock22.cancellations.Add("BloodyMess");
		if (this.gc.dcContent)
		{
			unlock22.cancellations.Add("OilRestoresHealth");
		}
		unlock21 = new Unlock("Charge", "Ability", false, 0, 0, num13);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Athlete");
		if (this.gc.dcContent)
		{
			unlock22.cancellations.Add("RollerSkates");
		}
		unlock21 = new Unlock("WaterCannon", "Ability", false, 0, 0, num13);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Firefighter");
		unlock21 = new Unlock("ChloroformHankie", "Ability", true, 0, 0, num16);
		unlock22 = this.AddUnlock(unlock21);
		unlock21 = new Unlock("WerewolfTransform", "Ability", false, 0, 0, num18);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Werewolf");
		unlock21 = new Unlock("Possess", "Ability", false, 0, 0, num18);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("ShapeShifter");
		unlock21 = new Unlock("Enslave", "Ability", false, 0, 0, num15);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.recommendations.Add("Taser");
		unlock22.recommendations.Add("SlaveHelmetRemote");
		unlock22.prerequisites.Add("Slavemaster");
		unlock21 = new Unlock("Handcuffs", "Ability", false, 0, 0, num15);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Cop");
		unlock21 = new Unlock("InvisibleLimitedItem", "Ability", false, 0, 0, num14);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Assassin");
		unlock21 = new Unlock("Joke", "Ability", false, 0, 0, num14);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Comedian");
		unlock21 = new Unlock("Laptop", "Ability", true, 0, 0, num14);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.cancellations.Add("NoTechSkill");
		unlock21 = new Unlock("Lunge", "Ability", false, 0, 0, num13);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Gorilla");
		unlock21 = new Unlock("StealingGlove", "Ability", true, 0, 0, num13);
		unlock22 = this.AddUnlock(unlock21);
		unlock21 = new Unlock("Toss", "Ability", false, 0, 0, num13);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Wrestler");
		unlock22.cancellations.Add("Diminutive");
		unlock22.cancellations.Add("CantUseWeapons2");
		if (this.gc.dcContent)
		{
			unlock22.cancellations.Add("AttacksOneDamage");
		}
		unlock21 = new Unlock("ZombieSpit", "Ability", false, 0, 0, num13);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("Zombie");
		unlock21 = new Unlock("PowerSap", "Ability", true, 0, 0, num13);
		unlock22 = this.AddUnlock(unlock21);
		unlock22.prerequisites.Add("RobotPlayer");
		unlock22.recommendations.Add("Rechargeable");
		unlock22.recommendations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock21 = new Unlock("Stomp", "Ability", true, 0, 0, num14);
			unlock22 = this.AddUnlock(unlock21);
			unlock22.prerequisites.Add("Bouncer");
			unlock22.dcUnlock = true;
			unlock21 = new Unlock("MechTransform", "Ability", true, 0, 0, num17);
			unlock22 = this.AddUnlock(unlock21);
			unlock22.recommendations.Add("OilContainer");
			unlock22.prerequisites.Add("MechPilot");
			unlock22.dcUnlock = true;
			unlock21 = new Unlock("MindControl", "Ability", true, 0, 0, num18);
			unlock22 = this.AddUnlock(unlock21);
			unlock22.prerequisites.Add("Alien");
			unlock22.dcUnlock = true;
		}
		Unlock unlock23 = new Unlock("MoreKnockingThroughWalls", "Trait", true, 0, 0, num11);
		Unlock unlock24 = this.AddUnlock(unlock23);
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("AttacksOneDamage");
		}
		unlock24.categories.Add("Melee");
		unlock24.upgrade = "MoreKnockingThroughWalls2";
		unlock23 = new Unlock("MoreKnockingThroughWalls2", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("AttacksOneDamage");
		}
		unlock24.categories.Add("Melee");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		if (!this.gc.chineseVersion)
		{
			unlock23 = new Unlock("BloodyMess", "Trait", true, 0, 0, num11);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.cancellations.Add("Cannibalize");
			unlock24.cancellations.Add("CannibalizeRestoresHealth");
			unlock24.onlyInCharacterCreation = true;
		}
		unlock23 = new Unlock("DontHitAligned", "Trait", false, num, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("DontHitOwnKind", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("DontHitAligned");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("KnockbackLess", "Trait", false, num, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("KnockbackMore");
		unlock24.cancellations.Add("KnockbackLess2");
		unlock24.cancellations.Add("ResistBulletsTrait");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Movement");
		unlock23 = new Unlock("KnockbackLess2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Werewolf");
		unlock24.cancellations.Add("KnockbackMore");
		unlock24.cancellations.Add("KnockbackLess");
		unlock24.cancellations.Add("ResistBulletsTrait");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Movement");
		unlock23 = new Unlock("IncreasedCritChance", "Trait", false, num, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.upgrade = "IncreasedCritChance2";
		unlock23 = new Unlock("IncreasedCritChance2", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("ChanceToSlowEnemies", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("IncreasedCritChance");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.upgrade = "ChanceToSlowEnemies2";
		unlock23 = new Unlock("ChanceToSlowEnemies2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("IncreasedCritChance");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("FastWhenHealthLow", "Trait", false, num4, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("ChanceToSlowEnemies");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("RollerSkates");
			unlock24.cancellations.Add("BigCollider");
		}
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Movement");
		unlock24.upgrade = "FastWhenHealthLow2";
		unlock23 = new Unlock("FastWhenHealthLow2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("ChanceToSlowEnemies");
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Movement");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MoreDamageWhenHealthLow", "Trait", false, num4, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("FastWhenHealthLow");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.upgrade = "MoreDamageWhenHealthLow2";
		unlock23 = new Unlock("MoreDamageWhenHealthLow2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("FastWhenHealthLow");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("ChanceAttacksDoZeroDamage", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.unavailable = false;
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "ChanceAttacksDoZeroDamage2";
		unlock23 = new Unlock("ChanceAttacksDoZeroDamage2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("AttacksDamageAttacker", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("ChanceAttacksDoZeroDamage");
		unlock24.unavailable = false;
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "AttacksDamageAttacker2";
		unlock23 = new Unlock("AttacksDamageAttacker2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("Backstabber", "Trait", true, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("FastMelee", "Trait", true, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.unavailable = true;
		unlock24.removal = true;
		unlock23 = new Unlock("FastMelee2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock24.removal = true;
		unlock23 = new Unlock("ChanceToKnockWeapons", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("KnockWeapons");
		unlock24.categories.Add("Melee");
		unlock24.upgrade = "KnockWeapons";
		unlock23 = new Unlock("StrongFists", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("AttacksOneDamage");
		unlock24.categories.Add("Melee");
		unlock24.upgrade = "StrongFists2";
		unlock23 = new Unlock("StrongFists2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("AttacksOneDamage");
		unlock24.categories.Add("Melee");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MeleeLastLonger", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.upgrade = "MeleeLastLonger2";
		unlock23 = new Unlock("MeleeLastLonger2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("LongLunge", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MeleeLastLonger");
		unlock24.categories.Add("Melee");
		unlock24.upgrade = "LongLunge2";
		unlock23 = new Unlock("LongLunge2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MeleeLastLonger");
		unlock24.categories.Add("Melee");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MeleeMobility", "Trait", false, num4, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("LongLunge");
		unlock24.categories.Add("Melee");
		unlock24.upgrade = "MeleeMobility2";
		unlock23 = new Unlock("MeleeMobility2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("LongLunge");
		unlock24.categories.Add("Melee");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MeleeDestroysBullets", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.unavailable = true;
		unlock24.removal = true;
		unlock23 = new Unlock("CauseBiggerKnockback", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("AttacksOneDamage");
		}
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock23 = new Unlock("BlocksSometimesHit", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.upgrade = "BlocksSometimesHit2";
		unlock23 = new Unlock("BlocksSometimesHit2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MeleeHoldDeflectsBullets", "Trait", false, num4, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "MeleeHoldDeflectsBullets2";
		unlock24.unavailable = true;
		unlock24.removal = true;
		unlock23 = new Unlock("MeleeHoldDeflectsBullets2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock24.removal = true;
		unlock23 = new Unlock("MeleeDestroysWalls", "Trait", false, num5, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.upgrade = "MeleeDestroysWalls2";
		unlock23 = new Unlock("MeleeDestroysWalls2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("HardToShoot", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Movement");
		unlock24.upgrade = "HardToShoot2";
		unlock23 = new Unlock("HardToShoot2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Movement");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("FireproofSkin", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Firefighter");
		unlock24.categories.Add("Defense");
		unlock24.onlyInCharacterCreation = true;
		unlock24.upgrade = "FireproofSkin2";
		unlock23 = new Unlock("FireproofSkin2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Firefighter");
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("BigBullets", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Guns");
		unlock23 = new Unlock("ExplosionsDontDamageCauser", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Defense");
		unlock24.unavailable = false;
		unlock23 = new Unlock("ExplosionsBreakEverything", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("ExplosionsDontDamageCauser");
		unlock24.categories.Add("Guns");
		unlock24.unavailable = false;
		unlock23 = new Unlock("MoreAmmoInDroppedWeapons", "Trait", false, num4, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Trade");
		unlock24.unavailable = false;
		unlock24.upgrade = "MoreAmmoInDroppedWeapons2";
		unlock23 = new Unlock("MoreAmmoInDroppedWeapons2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Trade");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("ReloadWeaponsNewLevel", "Trait", false, num4, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MoreAmmoInDroppedWeapons");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Trade");
		unlock24.unavailable = false;
		unlock24.upgrade = "ReloadWeaponsNewLevel2";
		unlock23 = new Unlock("ReloadWeaponsNewLevel2", "Trait", false, num5, 0, num16);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MoreAmmoInDroppedWeapons");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Trade");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("BulletsCauseFire", "Trait", false, num4, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Guns");
		unlock24.unavailable = false;
		unlock23 = new Unlock("BulletsPassThroughObjects", "Trait", false, num5, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("BulletsDestroyOtherBullets");
		unlock24.categories.Add("Guns");
		unlock24.unavailable = false;
		unlock23 = new Unlock("BulletsDestroyOtherBullets", "Trait", false, num4, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Guns");
		unlock24.unavailable = false;
		unlock23 = new Unlock("OperateQuickly", "Trait", true, 0, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("OperateSlowly");
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("OperateSecretly", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("OperateQuickly");
		unlock24.categories.Add("Stealth");
		unlock24.unavailable = false;
		unlock23 = new Unlock("DontTriggerFloorHazards", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("IgnoreLasers", "Trait", false, num, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("DontTriggerFloorHazards");
		unlock24.categories.Add("Stealth");
		unlock24.unavailable = true;
		unlock24.replacing = "DontTriggerFloorHazards";
		unlock24.removal = true;
		unlock23 = new Unlock("HardToSeeFromDistance", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Stealth");
		unlock24.upgrade = "HardToSeeFromDistance2";
		unlock23 = new Unlock("HardToSeeFromDistance2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Stealth");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("NoOwnCheckOnBreak", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("NoStealPenalty", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("NoOwnCheckOnBreak");
		unlock24.categories.Add("Social");
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("SleepKiller", "Trait", false, num2, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Stealth");
		unlock24.unavailable = true;
		unlock24.removal = true;
		unlock23 = new Unlock("TeleportAnytime", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.unavailable = false;
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("CantTeleport");
		}
		unlock24.categories.Add("Movement");
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("HitObjectsNoNoise", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.unavailable = false;
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("ThiefToolsMayNotSubtract", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.unavailable = false;
		unlock24.categories.Add("Trade");
		unlock24.categories.Add("Stealth");
		unlock24.upgrade = "ThiefToolsMayNotSubtract2";
		unlock23 = new Unlock("ThiefToolsMayNotSubtract2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Trade");
		unlock24.categories.Add("Stealth");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("GoodTrader", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("BadTrader");
		unlock24.categories.Add("Trade");
		unlock24.upgrade = "GoodTrader2";
		unlock23 = new Unlock("GoodTrader2", "Trait", true, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("BadTrader");
		unlock24.categories.Add("Trade");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("LowCostJobs", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("GoodTrader");
		unlock24.cancellations.Add("NoFollowers");
		unlock24.categories.Add("Social");
		unlock24.upgrade = "LowCostJobs2";
		unlock23 = new Unlock("LowCostJobs2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("GoodTrader");
		unlock24.cancellations.Add("NoFollowers");
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("FollowersExtraHealth", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Social");
		unlock24.upgrade = "FollowersExtraHealth2";
		unlock23 = new Unlock("FollowersExtraHealth2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MedicalProfessional", "Trait", false, num3, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Trade");
		unlock23 = new Unlock("RegenerateHealthWhenLow", "Trait", false, num4, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MedicalProfessional");
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "RegenerateHealthWhenLow2";
		unlock23 = new Unlock("RegenerateHealthWhenLow2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MedicalProfessional");
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("RegenerateHealthFaster", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "RegenerateHealthFaster2";
		unlock24.unavailable = true;
		unlock24.removal = true;
		unlock23 = new Unlock("ScareEnemiesEasier", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Social");
		unlock24.upgrade = "ScareEnemiesEasier2";
		unlock23 = new Unlock("ScareEnemiesEasier2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MoreFollowers", "Trait", false, num, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("NoFollowers");
		unlock24.cancellations.Add("ZombieArmy");
		unlock24.categories.Add("Social");
		unlock24.upgrade = "ZombieArmy";
		unlock23 = new Unlock("ZombieArmy", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Zombie");
		unlock24.cancellations.Add("NoFollowers");
		unlock24.cancellations.Add("MoreFollowers");
		unlock24.onlyInCharacterCreation = true;
		unlock24.isUpgrade = true;
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("StartWithFollowers", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MoreFollowers");
		unlock24.categories.Add("Social");
		unlock24.upgrade = "StartWithFollowers2";
		unlock23 = new Unlock("StartWithFollowers2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MoreFollowers");
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("GenericAgentsAligned", "Trait", false, num4, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("StartWithFollowers");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.cancellations.Add("TheLaw");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("RandomPeopleAligned", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("GenericAgentsAligned");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.cancellations.Add("TheLaw");
		unlock24.categories.Add("Social");
		unlock24.upgrade = "RandomPeopleAligned2";
		unlock24.unavailable = false;
		unlock23 = new Unlock("RandomPeopleAligned2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("StartWithFollowers");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.cancellations.Add("TheLaw");
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MoreFollowersLessDamageToPlayer", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Social");
		unlock24.upgrade = "MoreFollowersLessDamageToPlayer2";
		unlock24.unavailable = false;
		unlock23 = new Unlock("MoreFollowersLessDamageToPlayer2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MoreFollowersCauseMoreDamage", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("MoreFollowersLessDamageToPlayer");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Social");
		unlock24.upgrade = "MoreFollowersCauseMoreDamage2";
		unlock24.unavailable = false;
		unlock23 = new Unlock("MoreFollowersCauseMoreDamage2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("AgentsFollowToNextLevel", "Trait", false, num, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Social");
		unlock24.unavailable = false;
		unlock23 = new Unlock("HealthItemsGiveFollowersExtraHealth", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("FollowersExtraHealth");
		unlock24.categories.Add("Social");
		unlock24.upgrade = "HealthItemsGiveFollowersExtraHealth2";
		unlock24.unavailable = false;
		unlock23 = new Unlock("HealthItemsGiveFollowersExtraHealth2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("CannibalsNeutral", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Social");
		unlock24.unavailable = false;
		unlock23 = new Unlock("MafiaAligned", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("CannibalsNeutral");
		unlock24.categories.Add("Social");
		unlock24.unavailable = false;
		unlock23 = new Unlock("IdentifyScience", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Trade");
		unlock23 = new Unlock("StatusEffectsLonger", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "StatusEffectsLonger2";
		unlock23 = new Unlock("StatusEffectsLonger2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("Shakedowner", "Trait", false, num5, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Mafia");
		unlock24.categories.Add("Social");
		unlock24.onlyInCharacterCreation = true;
		unlock24.upgrade = "Shakedowner2";
		unlock23 = new Unlock("Shakedowner2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Mafia");
		unlock24.categories.Add("Social");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("Mugger", "Trait", false, num5, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Mafia");
		unlock24.categories.Add("Social");
		unlock24.cancellations.Add("Suspicious");
		unlock24.onlyInCharacterCreation = true;
		unlock24.upgrade = "Mugger2";
		unlock23 = new Unlock("Mugger2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Mafia");
		unlock24.categories.Add("Social");
		unlock24.cancellations.Add("Suspicious");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MustPayCops", "Trait", false, 0, 0, num27);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Mafia");
		unlock24.categories.Add("Social");
		unlock24.categories.Add("Negative");
		unlock24.cancellations.Add("TheLaw");
		unlock24.cancellations.Add("Naked");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.cantLose = true;
		unlock24.cantSwap = true;
		unlock23 = new Unlock("Rechargeable", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("RobotPlayer");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Movement");
		unlock24.cancellations.Add("Addict");
		unlock24.recommendations.Add("PowerSap");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.upgrade = "Rechargeable2";
		unlock24.cantLose = true;
		unlock24.cantSwap = true;
		unlock23 = new Unlock("Rechargeable2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("RobotPlayer");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Movement");
		unlock24.cancellations.Add("Addict");
		unlock24.recommendations.Add("PowerSap");
		unlock24.removeInMech = true;
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock24.cantLose = true;
		unlock24.cantSwap = true;
		unlock23 = new Unlock("Electronic", "Trait", false, 0, 0, num21);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("RobotPlayer");
		unlock24.categories.Add("Defense");
		unlock24.recommendations.Add("PowerSap");
		unlock24.cancellations.Add("BloodRestoresHealth");
		unlock24.cancellations.Add("CannibalizeRestoresHealth");
		unlock24.cancellations.Add("BananaLover");
		unlock24.cancellations.Add("Bite");
		unlock24.cancellations.Add("Cannibalize");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("OilRestoresHealth");
		}
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.cantLose = true;
		unlock24.cantSwap = true;
		unlock23 = new Unlock("MoreHealthFromPowerSap", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("PowerSap");
		unlock24.unavailable = true;
		unlock23 = new Unlock("MoreDamagePowerSap", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("PowerSap");
		unlock24.unavailable = true;
		if (this.gc.dcContent)
		{
			unlock23 = new Unlock("Bodyguard", "Trait", true, 0, 0, num26);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.prerequisites.Add("Bouncer");
			unlock24.categories.Add("Negative");
			unlock24.categories.Add("Social");
			unlock24.categories.Add("Defense");
			unlock24.cancellations.Add("NoFollowers");
			unlock24.cantLose = true;
			unlock24.cantSwap = true;
			unlock24.onlyInCharacterCreation = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("RollerSkates", "Trait", true, 0, 0, num15);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.prerequisites.Add("Courier");
			unlock24.cancellations.Add("BigCollider");
			unlock24.cancellations.Add("FastWhenHealthLow");
			unlock24.cancellations.Add("Charge");
			unlock24.categories.Add("Movement");
			unlock24.cantLose = true;
			unlock24.cantSwap = true;
			unlock24.onlyInCharacterCreation = true;
			unlock24.removeInMech = true;
			unlock24.upgrade = "RollerSkates2";
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("RollerSkates2", "Trait", true, 0, 0, num16);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.prerequisites.Add("Courier");
			unlock24.cancellations.Add("BigCollider");
			unlock24.categories.Add("Movement");
			unlock24.isUpgrade = true;
			unlock24.unavailable = true;
			unlock24.cantLose = true;
			unlock24.cantSwap = true;
			unlock24.onlyInCharacterCreation = true;
			unlock24.removeInMech = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("OwnersNotHostile", "Trait", true, 0, 0, num14);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.prerequisites.Add("Guard");
			unlock24.cancellations.Add("EveryoneHatesZombie");
			unlock24.categories.Add("Social");
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("OilRestoresHealth", "Trait", true, 0, 0, num22);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.prerequisites.Add("MechPilot");
			unlock24.cancellations.Add("Cannibalize");
			unlock24.cancellations.Add("CannibalizeRestoresHealth");
			unlock24.cancellations.Add("BloodRestoresHealth");
			unlock24.cancellations.Add("Bite");
			unlock24.cancellations.Add("BananaLover");
			unlock24.cancellations.Add("Electronic");
			unlock24.recommendations.Add("OilContainer");
			unlock24.onlyInCharacterCreation = true;
			unlock24.categories.Add("Negative");
			unlock24.categories.Add("Defense");
			unlock24.cantLose = true;
			unlock24.cantSwap = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("BigCollider", "Trait", true, 0, 0, num24);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.prerequisites.Add("MechPilot");
			unlock24.cancellations.Add("RollerSkates");
			unlock24.categories.Add("Negative");
			unlock24.categories.Add("Movement");
			unlock24.onlyInCharacterCreation = true;
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("CantTeleport", "Trait", true, 0, 0, num24);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.cancellations.Add("TeleportAnytime");
			unlock24.categories.Add("Negative");
			unlock24.categories.Add("Movement");
			unlock24.onlyInCharacterCreation = true;
			unlock23 = new Unlock("AttacksOneDamage", "Trait", true, 0, 0, num25);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.prerequisites.Add("Alien");
			unlock24.cancellations.Add("CantUseGuns");
			unlock24.cancellations.Add("CantUseWeapons");
			unlock24.cancellations.Add("CantUseWeapons2");
			unlock24.cancellations.Add("StrongFists");
			unlock24.cancellations.Add("Toss");
			unlock24.cancellations.Add("MoreKnockingThroughWalls");
			unlock24.cancellations.Add("CauseBiggerKnockback");
			unlock24.categories.Add("Negative");
			unlock24.categories.Add("Melee");
			unlock24.categories.Add("Guns");
			unlock24.cantLose = true;
			unlock24.cantSwap = true;
			unlock24.onlyInCharacterCreation = true;
			unlock24.removeInMech = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("MechHateTrait", "Trait", true, 0, 0, num23);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.prerequisites.Add("MechPilot");
			unlock24.cancellations.Add("HatesCrepes");
			unlock24.cancellations.Add("HatesBlahds");
			unlock24.cancellations.Add("EveryoneHatesZombie");
			unlock24.onlyInCharacterCreation = true;
			unlock24.categories.Add("Negative");
			unlock24.categories.Add("Social");
			unlock24.cantLose = true;
			unlock24.cantSwap = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("StompLessDamage", "Trait", false, 0, 0, num13);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("Stomp");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("StompDamagesAgents", "Trait", false, 0, 0, num14);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("Stomp");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("BiggerStompRadius", "Trait", false, 0, 0, num12);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("Stomp");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("MusicianTakesLessHealth", "Trait", false, 0, 0, num13);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.leadingTraits.Add("Bodyguard");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("MoreMoneyFromDeliveries", "Trait", false, 0, 0, num13);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.leadingBigQuests.Add("Courier");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("MoreTimeForDeliveries", "Trait", false, 0, 0, num14);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.leadingBigQuests.Add("Courier");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("LowerCostRemoteBombs", "Trait", false, 0, 0, num14);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.leadingItems.Add("RemoteBomb");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("BigRemoteBombExplosions", "Trait", false, 0, 0, num15);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.leadingItems.Add("RemoteBomb");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("NPCsDontNoticeRemoteBombs", "Trait", false, 0, 0, num14);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.leadingItems.Add("RemoteBomb");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("LaserMorePowerful", "Trait", false, 0, 0, num15);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("MechTransform");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("LaserGunChargesFaster", "Trait", false, 0, 0, num14);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("MechTransform");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("OilRestoresMoreHealth", "Trait", false, 0, 0, num14);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("MechTransform");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("BiggerMindControlRadius", "Trait", false, 0, 0, num12);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("MindControl");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("MindControlledDamageMore", "Trait", false, 0, 0, num13);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("MindControl");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("MindControlledResistDamage", "Trait", false, 0, 0, num13);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("MindControl");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
			unlock23 = new Unlock("MindControlledWalkThroughWalls", "Trait", false, 0, 0, num15);
			unlock24 = this.AddUnlock(unlock23);
			unlock24.specialAbilities.Add("MindControl");
			unlock24.unavailable = true;
			unlock24.dcUnlock = true;
		}
		unlock23 = new Unlock("MapFilled", "Trait", true, 0, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock23 = new Unlock("MoreSkillPoints", "Trait", false, num4, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("MoreSkillPoints2");
		unlock24.upgrade = "MoreSkillPoints2";
		unlock23 = new Unlock("CantUseWeapons", "Trait", true, 0, 0, num22);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("CantUseGuns");
		unlock24.cancellations.Add("CantUseWeapons2");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("AttacksOneDamage");
		}
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock23 = new Unlock("HatesGorilla", "Trait", true, 0, 0, num20);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("HatesCrepes", "Trait", false, 0, 0, num21);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("GangbangerB");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("MechHateTrait");
		}
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("HatesBlahds", "Trait", true, 0, 0, num21);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("EveryoneHatesZombie");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("MechHateTrait");
		}
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("IncreaseStatEvery2Levels", "Trait", true, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.onlyInCharacterCreation = true;
		unlock23 = new Unlock("KnockbackMore", "Trait", true, 0, 0, num19);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("KnockbackLess");
		unlock24.cancellations.Add("KnockbackLess2");
		unlock24.cancellations.Add("ResistBulletsTrait");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Movement");
		unlock23 = new Unlock("MoreSkillPoints2", "Trait", true, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("MoreSkillPoints");
		unlock24.isUpgrade = true;
		unlock24.onlyInCharacterCreation = true;
		unlock23 = new Unlock("MoreTraitChoices", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.onlyInCharacterCreation = true;
		unlock24.upgrade = "MoreTraitChoices2";
		unlock23 = new Unlock("MoreTraitChoices2", "Trait", true, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.onlyInCharacterCreation = true;
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("Suspicious", "Trait", true, 0, 0, num21);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("Naked");
		unlock24.cancellations.Add("Unlikeable");
		unlock24.cancellations.Add("Likeable");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.cancellations.Add("Mugger");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("TechExpert", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.cancellations.Add("NoTechSkill");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("HonorAmongThieves", "Trait", true, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Social");
		unlock24.categories.Add("Stealth");
		unlock24.upgrade = "HonorAmongThieves2";
		unlock23 = new Unlock("HonorAmongThieves2", "Trait", true, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Social");
		unlock24.categories.Add("Stealth");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("BadTrader", "Trait", false, 0, 0, num20);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Athlete");
		unlock24.cancellations.Add("GoodTrader");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Trade");
		unlock23 = new Unlock("DestructionXP", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Athlete");
		unlock24.onlyInCharacterCreation = true;
		unlock23 = new Unlock("FireExtinguishXP", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Firefighter");
		unlock24.onlyInCharacterCreation = true;
		unlock23 = new Unlock("NoTechSkill", "Trait", false, 0, 0, num19);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Athlete");
		unlock24.cancellations.Add("TechExpert");
		unlock24.cancellations.Add("Laptop");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("Loud", "Trait", false, 0, 0, num20);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Athlete");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("ServeDrinks", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Bartender");
		unlock24.recommendations.Add("DrinkMixer");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("CanBorrowMoney", "Trait", false, 0, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Businessman");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Trade");
		unlock23 = new Unlock("ChanceFreeShopItem", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Trade");
		unlock24.upgrade = "ChanceFreeShopItem2";
		unlock24.unavailable = false;
		unlock23 = new Unlock("ChanceFreeShopItem2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Trade");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("MoneyAtLevelStart", "Trait", false, num3, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Trade");
		unlock24.upgrade = "MoneyAtLevelStart2";
		unlock24.unavailable = false;
		unlock23 = new Unlock("MoneyAtLevelStart2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Trade");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("VendorsDropShopItem", "Trait", false, num2, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("ChanceFreeShopItem");
		unlock24.categories.Add("Trade");
		unlock24.upgrade = "VendorsDropShopItem2";
		unlock24.unavailable = false;
		unlock23 = new Unlock("VendorsDropShopItem2", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.categories.Add("Trade");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("CannibalizeRestoresHealth", "Trait", false, 0, 0, num23);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Cannibal");
		unlock24.cancellations.Add("Bite");
		unlock24.cancellations.Add("BloodRestoresHealth");
		unlock24.cancellations.Add("BloodyMess");
		unlock24.cancellations.Add("BananaLover");
		unlock24.cancellations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("OilRestoresHealth");
		}
		unlock24.recommendations.Add("Cannibalize");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("NoFollowers", "Trait", false, 0, 0, num21);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Cannibal");
		unlock24.cancellations.Add("Bodyguard");
		unlock24.cancellations.Add("MoreFollowers");
		unlock24.cancellations.Add("ZombieArmy");
		unlock24.cancellations.Add("LowCostJobs");
		unlock24.cancellations.Add("Unlikeable");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("TheLaw", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Cop");
		unlock24.cancellations.Add("GenericAgentsAligned");
		unlock24.cancellations.Add("Naked");
		unlock24.cancellations.Add("RandomPeopleAligned");
		unlock24.cancellations.Add("MustPayCops");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("CantSpeakEnglish", "Trait", false, 0, 0, num22);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Gorilla");
		unlock24.cancellations.Add("Translator");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("CantUseGuns", "Trait", false, 0, 0, num21);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Gorilla");
		unlock24.cancellations.Add("CantUseWeapons");
		unlock24.cancellations.Add("CantUseWeapons2");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("AttacksOneDamage");
		}
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Guns");
		unlock23 = new Unlock("HatesScientist", "Trait", false, 0, 0, num20);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Gorilla");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("BananaLover", "Trait", false, 0, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Gorilla");
		unlock24.cancellations.Add("BloodRestoresHealth");
		unlock24.cancellations.Add("CannibalizeRestoresHealth");
		unlock24.cancellations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("OilRestoresHealth");
		}
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Trade");
		unlock24.upgrade = "BananaLover2";
		unlock23 = new Unlock("BananaLover2", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Gorilla");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Defense");
		unlock24.categories.Add("Trade");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("Naked", "Trait", false, 0, 0, num23);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("ShapeShifter");
		unlock24.cancellations.Add("Suspicious");
		unlock24.cancellations.Add("Unlikeable");
		unlock24.cancellations.Add("Likeable");
		unlock24.cancellations.Add("TheLaw");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.cancellations.Add("MustPayCops");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("Diminutive", "Trait", false, 0, 0, num22);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("ShapeShifter");
		unlock24.cancellations.Add("Toss");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Defense");
		unlock23 = new Unlock("ArtOfTheDeal", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Shopkeeper");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Trade");
		unlock23 = new Unlock("OperateSlowly", "Trait", false, 0, 0, num19);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Slavemaster");
		unlock24.cancellations.Add("OperateQuickly");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("BloodRestoresHealth", "Trait", false, 0, 0, num22);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Vampire");
		unlock24.cancellations.Add("Cannibalize");
		unlock24.cancellations.Add("CannibalizeRestoresHealth");
		unlock24.cancellations.Add("BananaLover");
		unlock24.cancellations.Add("Electronic");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("OilRestoresHealth");
		}
		unlock24.recommendations.Add("Bite");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Defense");
		unlock23 = new Unlock("InvisibleToCameras", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Vampire");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Stealth");
		unlock23 = new Unlock("Bloodlust", "Trait", false, 0, 0, num17);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Werewolf");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "Bloodlust2";
		unlock23 = new Unlock("Bloodlust2", "Trait", false, 0, 0, num17);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Werewolf");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("CantUseWeapons2", "Trait", false, 0, 0, num23);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Werewolf");
		unlock24.cancellations.Add("Toss");
		unlock24.cancellations.Add("CantUseGuns");
		unlock24.cancellations.Add("CantUseWeapons");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("AttacksOneDamage");
		}
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Guns");
		unlock23 = new Unlock("ResistBulletsTrait", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Zombie");
		unlock24.cancellations.Add("KnockbackMore");
		unlock24.cancellations.Add("KnockbackLess");
		unlock24.cancellations.Add("KnockbackLess2");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "ResistBulletsTrait2";
		unlock23 = new Unlock("ResistBulletsTrait2", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Zombie");
		unlock24.cancellations.Add("KnockbackMore");
		unlock24.cancellations.Add("KnockbackLess");
		unlock24.cancellations.Add("KnockbackLess2");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("KnockWeapons", "Trait", false, 0, 0, num15);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Werewolf");
		unlock24.cancellations.Add("ChanceToKnockWeapons");
		unlock24.onlyInCharacterCreation = true;
		unlock24.isUpgrade = true;
		unlock24.categories.Add("Melee");
		unlock23 = new Unlock("Zombify", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Zombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("FleshFeast", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Zombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Defense");
		unlock24.upgrade = "FleshFeast2";
		unlock23 = new Unlock("FleshFeast2", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Zombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.removeInMech = true;
		unlock24.categories.Add("Melee");
		unlock24.categories.Add("Defense");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("EveryoneHatesZombie", "Trait", false, 0, 0, num27);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Zombie");
		unlock24.cancellations.Add("GenericAgentsAligned");
		unlock24.cancellations.Add("HatesBlahds");
		unlock24.cancellations.Add("HatesCrepes");
		unlock24.cancellations.Add("HatesGorilla");
		unlock24.cancellations.Add("HatesScientist");
		unlock24.cancellations.Add("Naked");
		unlock24.cancellations.Add("Likeable");
		unlock24.cancellations.Add("Unlikeable");
		unlock24.cancellations.Add("Suspicious");
		unlock24.cancellations.Add("RandomPeopleSecretHate");
		unlock24.cancellations.Add("RandomPeopleAligned");
		unlock24.cancellations.Add("MustPayCops");
		if (this.gc.dcContent)
		{
			unlock24.cancellations.Add("OwnersNotHostile");
			unlock24.cancellations.Add("MechHateTrait");
		}
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("RandomPeopleSecretHate", "Trait", false, 0, 0, num25);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Slavemaster");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("Unlikeable", "Trait", false, 0, 0, num24);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Gorilla");
		unlock24.cancellations.Add("Likeable");
		unlock24.cancellations.Add("Suspicious");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.cancellations.Add("Naked");
		unlock24.cancellations.Add("NoFollowers");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("Likeable", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Bartender");
		unlock24.cancellations.Add("Unlikeable");
		unlock24.cancellations.Add("Naked");
		unlock24.cancellations.Add("Suspicious");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("FightsFires", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Firefighter");
		unlock24.cancellations.Add("Unlikeable");
		unlock24.cancellations.Add("Naked");
		unlock24.cancellations.Add("Suspicious");
		unlock24.cancellations.Add("EveryoneHatesZombie");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Social");
		unlock23 = new Unlock("Addict", "Trait", false, 0, 0, num23);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Businessman");
		unlock24.onlyInCharacterCreation = true;
		unlock24.categories.Add("Negative");
		unlock24.categories.Add("Defense");
		unlock24.cancellations.Add("Rechargeable");
		unlock24.cantLose = true;
		unlock24.cantSwap = true;
		unlock23 = new Unlock("WerewolfAwareness", "Trait", false, 0, 0, num11);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.prerequisites.Add("Vampire");
		unlock24.onlyInCharacterCreation = true;
		unlock24.cantLose = true;
		unlock24.cantSwap = true;
		unlock23 = new Unlock("BumpsDontEndCamouflage", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("InvisibleLimitedItem");
		unlock24.unavailable = true;
		unlock23 = new Unlock("FailedAttacksDontEndCamouflage", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("InvisibleLimitedItem");
		unlock24.unavailable = true;
		unlock23 = new Unlock("FasterCharge", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Charge");
		unlock24.unavailable = true;
		unlock23 = new Unlock("ChargeMorePowerful", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Charge");
		unlock24.unavailable = true;
		unlock23 = new Unlock("ChargeNoTrip", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Charge");
		unlock24.unavailable = true;
		unlock23 = new Unlock("ChargeNoHealthLoss", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Charge");
		unlock24.unavailable = true;
		unlock23 = new Unlock("CannibalizeFaster", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Cannibalize");
		unlock24.unavailable = true;
		unlock23 = new Unlock("CannibalizeMoreHealth", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Cannibalize");
		unlock24.unavailable = true;
		unlock23 = new Unlock("CannibalizeNoAnnoy", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Cannibalize");
		unlock24.unavailable = true;
		unlock23 = new Unlock("JokesNeverCauseHate", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Joke");
		unlock24.unavailable = true;
		unlock23 = new Unlock("JokesMoreSuccessful", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Joke");
		unlock24.upgrade = "JokesAlwaysSuccessful";
		unlock24.unavailable = true;
		unlock23 = new Unlock("JokesAlwaysSuccessful", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Joke");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("LessArrestXPLoss", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Handcuffs");
		unlock24.upgrade = "NoArrestXPLoss";
		unlock24.unavailable = true;
		unlock23 = new Unlock("NoArrestXPLoss", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Handcuffs");
		unlock24.isUpgrade = true;
		unlock24.unavailable = true;
		unlock23 = new Unlock("FasterLunge", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Lunge");
		unlock24.unavailable = true;
		unlock23 = new Unlock("HackImmediate", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Laptop");
		unlock24.unavailable = true;
		unlock23 = new Unlock("HackingMakesNoSound", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Laptop");
		unlock24.unavailable = true;
		unlock23 = new Unlock("HacksBlowUpObjects", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Laptop");
		unlock24.unavailable = true;
		unlock23 = new Unlock("PossessShorterCooldown", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Possess");
		unlock24.unavailable = true;
		unlock23 = new Unlock("NoDepossessHealthLoss", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Possess");
		unlock24.unavailable = true;
		unlock23 = new Unlock("NoPossessHate", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Possess");
		unlock24.unavailable = true;
		unlock23 = new Unlock("SlavesDontMutiny", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Enslave");
		unlock24.unavailable = true;
		unlock23 = new Unlock("BiggerSlaveHelmetExplosions", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Enslave");
		unlock24.unavailable = true;
		unlock23 = new Unlock("LegalEnslavement", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Enslave");
		unlock24.unavailable = true;
		unlock23 = new Unlock("AgentsDontSeePickpocket", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("StealingGlove");
		unlock24.unavailable = true;
		unlock23 = new Unlock("BiteFaster", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Bite");
		unlock24.unavailable = true;
		unlock23 = new Unlock("BiteGainMoreHealth", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Bite");
		unlock24.unavailable = true;
		unlock23 = new Unlock("BiteNoAnnoy", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Bite");
		unlock24.unavailable = true;
		unlock23 = new Unlock("BiteFullHealth", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("Bite");
		unlock24.unavailable = true;
		unlock23 = new Unlock("WerewolfLastLonger", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("WerewolfTransform");
		unlock24.unavailable = true;
		unlock23 = new Unlock("WerewolfShorterCooldown", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("WerewolfTransform");
		unlock24.unavailable = true;
		unlock23 = new Unlock("WerewolfNoDizzy", "Trait", false, 0, 0, num14);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("WerewolfTransform");
		unlock24.unavailable = true;
		unlock23 = new Unlock("FasterZombieSpitCharge", "Trait", false, 0, 0, num12);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("ZombieSpit");
		unlock24.unavailable = true;
		unlock23 = new Unlock("NoZombieSpitHealthLoss", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("ZombieSpit");
		unlock24.unavailable = true;
		unlock23 = new Unlock("NoChloroformCooldown", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("ChloroformHankie");
		unlock24.unavailable = true;
		unlock23 = new Unlock("ZombiesStronger", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("ZombieSpit");
		unlock24.leadingTraits.Add("Zombify");
		unlock24.unavailable = true;
		unlock23 = new Unlock("ZombiesFaster", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("ZombieSpit");
		unlock24.leadingTraits.Add("Zombify");
		unlock24.unavailable = true;
		unlock23 = new Unlock("StrongerWaterCannon", "Trait", false, 0, 0, num13);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.specialAbilities.Add("WaterCannon");
		unlock24.unavailable = true;
		unlock23 = new Unlock("EnduranceTrait", "Trait", false, 0, 0, 0);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.unavailable = true;
		unlock23 = new Unlock("SpeedTrait", "Trait", false, 0, 0, 0);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.unavailable = true;
		unlock23 = new Unlock("StrengthTrait", "Trait", false, 0, 0, 0);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.unavailable = true;
		unlock23 = new Unlock("AccuracyTrait", "Trait", false, 0, 0, 0);
		unlock24 = this.AddUnlock(unlock23);
		unlock24.unavailable = true;
		this.AddUnlock("DidSomethingCool", "Achievement", false);
		this.AddUnlock("DidSomethingCool2", "Achievement", false);
		Unlock unlock25 = new Unlock("Shotgun", "Item", true, 0, num7, num30);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("MachineGun", "Item", false, num4, num9, num31);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Revolver", "Item", false, num4, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("MachineGun");
		unlock25 = new Unlock("RocketLauncher", "Item", false, num5, num10, num32);
		this.AddUnlock(unlock25).prerequisites.Add("MachineGun");
		unlock25 = new Unlock("Flamethrower", "Item", false, num4, num9, num31);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("FireExtinguisher", "Item", false, num2, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("LeafBlower", "Item", false, num2, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("ShrinkRay", "Item", false, num3, num8, num31);
		this.AddUnlock(unlock25).prerequisites.Add("LeafBlower");
		unlock25 = new Unlock("WaterPistol", "Item", false, num4, num9, num30);
		this.AddUnlock(unlock25).prerequisites.Add("ShrinkRay");
		unlock25 = new Unlock("Grenade", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("GrenadeEMP", "Item", false, num, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("GrenadeDizzy", "Item", false, num2, num7, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("GrenadeWarp", "Item", false, num2, num7, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("LandMine", "Item", false, num3, num8, num29);
		Unlock unlock26 = this.AddUnlock(unlock25);
		unlock26.prerequisites.Add("GrenadeEMP");
		unlock26.prerequisites.Add("GrenadeDizzy");
		unlock25 = new Unlock("MolotovCocktail", "Item", false, num3, num6, num28);
		Unlock unlock27 = this.AddUnlock(unlock25);
		unlock27.prerequisites.Add("GrenadeEMP");
		unlock27.prerequisites.Add("GrenadeDizzy");
		unlock25 = new Unlock("ParalyzerTrap", "Item", false, num, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("BearTrap", "Item", false, num3, num7, num29);
		this.AddUnlock(unlock25).prerequisites.Add("ParalyzerTrap");
		unlock25 = new Unlock("DoorDetonator", "Item", true, 0, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("OilContainer", "Item", false, num4, num9, num30);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("TimeBomb", "Item", false, num4, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("DoorDetonator");
		unlock25 = new Unlock("ExplosiveStimulator", "Item", false, num4, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("TimeBomb");
		unlock25 = new Unlock("Fireworks", "Item", false, num4, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("TimeBomb");
		unlock25 = new Unlock("Sword", "Item", true, 0, num7, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Sledgehammer", "Item", false, num3, num8, num29);
		this.AddUnlock(unlock25).prerequisites.Add("Sword");
		unlock25 = new Unlock("BraceletStrength", "Item", false, num4, num8, num29);
		this.AddUnlock(unlock25).prerequisites.Add("Sledgehammer");
		unlock25 = new Unlock("MeleeDurabilityDoubler", "Item", false, num2, num7, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("HardHat", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("GasMask", "Item", false, num3, num8, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("BulletproofVest", "Item", false, num4, num8, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("ArmorDurabilityDoubler", "Item", false, num2, num7, num28);
		this.AddUnlock(unlock25).prerequisites.Add("MeleeDurabilityDoubler");
		unlock25 = new Unlock("Lockpick", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("HackingTool", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Silencer", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("AccuracyMod", "Item", false, num, num6, num28);
		this.AddUnlock(unlock25).prerequisites.Add("Silencer");
		unlock25 = new Unlock("RateOfFireMod", "Item", false, num, num6, num28);
		this.AddUnlock(unlock25).prerequisites.Add("AccuracyMod");
		unlock25 = new Unlock("AmmoCapacityMod", "Item", false, num2, num6, num28);
		this.AddUnlock(unlock25).prerequisites.Add("AccuracyMod");
		unlock25 = new Unlock("IdentifyWand", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("CritterUpper", "Item", true, 0, num7, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("ElectroPill", "Item", false, num2, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Giantizer", "Item", false, num3, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("ElectroPill");
		unlock25 = new Unlock("Shrinker", "Item", false, num3, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("Giantizer");
		unlock25 = new Unlock("KillerThrower", "Item", false, num3, num8, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("RagePoison", "Item", false, num3, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("Giantizer");
		unlock25 = new Unlock("CyanidePill", "Item", false, num4, num9, num30);
		Unlock unlock28 = this.AddUnlock(unlock25);
		unlock28.prerequisites.Add("KillerThrower");
		unlock28.prerequisites.Add("RagePoison");
		unlock25 = new Unlock("Cologne", "Item", false, num3, num8, num30);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Antidote", "Item", false, num4, num8, num30);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("FourLeafClover", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("CubeOfLampey", "Item", false, num3, num8, num30);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("AmmoStealer", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("AmmoProcessor", "Item", false, num3, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("AmmoStealer");
		unlock25 = new Unlock("KillProfiterAmmo", "Item", false, num4, num9, num31);
		Unlock unlock29 = this.AddUnlock(unlock25);
		unlock29.prerequisites.Add("AmmoProcessor");
		unlock29.prerequisites.Add("AmmoStealer");
		unlock25 = new Unlock("MiniFridge", "Item", true, 0, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("FoodProcessor", "Item", false, num3, num8, num30);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("KillProfiterHealth", "Item", false, num4, num9, num32);
		this.AddUnlock(unlock25).prerequisites.Add("FoodProcessor");
		unlock25 = new Unlock("QuickEscapeTeleporter", "Item", false, num2, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("ResurrectionShampoo", "Item", false, num5, num9, num31);
		Unlock unlock30 = this.AddUnlock(unlock25);
		unlock30.prerequisites.Add("QuickEscapeTeleporter");
		unlock30.prerequisites.Add("KillProfiterHealth");
		unlock25 = new Unlock("CardboardBox", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("HologramItem", "Item", false, num, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("WindowCutter", "Item", false, num2, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("HearingBlocker", "Item", false, num2, num7, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Blindenizer", "Item", false, num3, num7, num28);
		this.AddUnlock(unlock25).prerequisites.Add("HearingBlocker");
		unlock25 = new Unlock("MemoryEraser", "Item", false, num3, num7, num29);
		this.AddUnlock(unlock25).prerequisites.Add("Blindenizer");
		unlock25 = new Unlock("WallBypasser", "Item", false, num3, num8, num29);
		this.AddUnlock(unlock25).prerequisites.Add("HologramItem");
		unlock25 = new Unlock("BodySwapper", "Item", false, num4, num8, num29);
		this.AddUnlock(unlock25).prerequisites.Add("WallBypasser");
		unlock25 = new Unlock("SafeBuster", "Item", false, num3, num7, num29);
		this.AddUnlock(unlock25).prerequisites.Add("WindowCutter");
		unlock25 = new Unlock("SlaveHelmetRemover", "Item", false, num, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("SkeletonKey", "Item", true, num4, num9, num31);
		Unlock unlock31 = this.AddUnlock(unlock25);
		unlock31.onlyInCharacterCreation = true;
		unlock31.prerequisites.Add("WallBypasser");
		unlock31.prerequisites.Add("WindowCutter");
		unlock25 = new Unlock("FreeItemVoucher", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("HiringVoucher", "Item", false, num2, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("KillProfiter", "Item", false, num3, num8, num31);
		this.AddUnlock(unlock25).prerequisites.Add("HiringVoucher");
		unlock25 = new Unlock("Boombox", "Item", true, 0, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Hypnotizer", "Item", false, num, num6, num28);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Hypnotizer2", "Item", false, num2, num7, num29);
		this.AddUnlock(unlock25).prerequisites.Add("Hypnotizer");
		unlock25 = new Unlock("Haterator", "Item", false, num3, num7, num29);
		this.AddUnlock(unlock25).prerequisites.Add("Hypnotizer2");
		unlock25 = new Unlock("WalkieTalkie", "Item", false, num4, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("Haterator");
		unlock25 = new Unlock("FriendPhone", "Item", false, num5, num9, num30);
		this.AddUnlock(unlock25).prerequisites.Add("Boombox");
		unlock25 = new Unlock("Necronomicon", "Item", false, num4, num8, num29);
		this.AddUnlock(unlock25).prerequisites.Add("FriendPhone");
		unlock25 = new Unlock("BooUrn", "Item", false, num4, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("Necronomicon");
		unlock25 = new Unlock("MonkeyBarrel", "Item", false, num4, num8, num30);
		this.AddUnlock(unlock25).prerequisites.Add("FriendPhone");
		unlock25 = new Unlock("FreezeRay", "Item", true, 0, num8, num30);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("GhostBlaster", "Item", true, 0, num8, num30);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Shuriken", "Item", true, 0, num7, num29);
		this.AddUnlock(unlock25);
		unlock25 = new Unlock("Money", "Item", true, num5, num10, num32);
		this.AddUnlock(unlock25).onlyInCharacterCreation = true;
		unlock25 = new Unlock("BaconCheeseburger", "Item", true, 0, num6, num28);
		Unlock unlock32 = this.AddUnlock(unlock25);
		unlock32.freeItem = true;
		unlock32.onlyInCharacterCreation = true;
		unlock25 = new Unlock("HamSandwich", "Item", true, 0, num6, num28);
		Unlock unlock33 = this.AddUnlock(unlock25);
		unlock33.freeItem = true;
		unlock33.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Banana", "Item", true, 0, num6, num28);
		Unlock unlock34 = this.AddUnlock(unlock25);
		unlock34.freeItem = true;
		unlock34.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Whiskey", "Item", true, 0, num6, num28);
		Unlock unlock35 = this.AddUnlock(unlock25);
		unlock35.freeItem = true;
		unlock35.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Beer", "Item", true, 0, num6, num28);
		Unlock unlock36 = this.AddUnlock(unlock25);
		unlock36.freeItem = true;
		unlock36.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Rock", "Item", true, 0, num6, num28);
		Unlock unlock37 = this.AddUnlock(unlock25);
		unlock37.freeItem = true;
		unlock37.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Fud", "Item", true, 0, num6, num28);
		Unlock unlock38 = this.AddUnlock(unlock25);
		unlock38.freeItem = true;
		unlock38.onlyInCharacterCreation = true;
		unlock25 = new Unlock("BloodBag", "Item", true, 0, num6, num28);
		Unlock unlock39 = this.AddUnlock(unlock25);
		unlock39.freeItem = true;
		unlock39.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Syringe", "Item", true, 0, num6, num28);
		Unlock unlock40 = this.AddUnlock(unlock25);
		unlock40.freeItem = true;
		unlock40.unavailable = true;
		unlock25 = new Unlock("FirstAidKit", "Item", true, 0, num7, num29);
		Unlock unlock41 = this.AddUnlock(unlock25);
		unlock41.freeItem = true;
		unlock41.onlyInCharacterCreation = true;
		unlock25 = new Unlock("CodPiece", "Item", true, 0, num6, num28);
		Unlock unlock42 = this.AddUnlock(unlock25);
		unlock42.freeItem = true;
		unlock42.onlyInCharacterCreation = true;
		unlock25 = new Unlock("SoldierHelmet", "Item", true, 0, num7, num29);
		Unlock unlock43 = this.AddUnlock(unlock25);
		unlock43.freeItem = true;
		unlock43.onlyInCharacterCreation = true;
		unlock25 = new Unlock("BaseballBat", "Item", true, 0, num6, num28);
		Unlock unlock44 = this.AddUnlock(unlock25);
		unlock44.freeItem = true;
		unlock44.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Wrench", "Item", true, 0, num6, num28);
		Unlock unlock45 = this.AddUnlock(unlock25);
		unlock45.freeItem = true;
		unlock45.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Axe", "Item", true, 0, num7, num28);
		Unlock unlock46 = this.AddUnlock(unlock25);
		unlock46.freeItem = true;
		unlock46.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Crowbar", "Item", true, 0, num6, num28);
		Unlock unlock47 = this.AddUnlock(unlock25);
		unlock47.freeItem = true;
		unlock47.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Cigarettes", "Item", true, 0, num6, num28);
		Unlock unlock48 = this.AddUnlock(unlock25);
		unlock48.freeItem = true;
		unlock48.onlyInCharacterCreation = true;
		unlock25 = new Unlock("CigaretteLighter", "Item", true, 0, num6, num28);
		Unlock unlock49 = this.AddUnlock(unlock25);
		unlock49.freeItem = true;
		unlock49.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Cocaine", "Item", true, 0, num7, num29);
		Unlock unlock50 = this.AddUnlock(unlock25);
		unlock50.freeItem = true;
		unlock50.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Steroids", "Item", true, 0, num7, num29);
		Unlock unlock51 = this.AddUnlock(unlock25);
		unlock51.freeItem = true;
		unlock51.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Knife", "Item", true, 0, num6, num28);
		Unlock unlock52 = this.AddUnlock(unlock25);
		unlock52.freeItem = true;
		unlock52.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Pistol", "Item", true, 0, num7, num30);
		Unlock unlock53 = this.AddUnlock(unlock25);
		unlock53.freeItem = true;
		unlock53.onlyInCharacterCreation = true;
		unlock25 = new Unlock("PoliceBaton", "Item", true, 0, num6, num28);
		Unlock unlock54 = this.AddUnlock(unlock25);
		unlock54.freeItem = true;
		unlock54.onlyInCharacterCreation = true;
		unlock25 = new Unlock("TranquilizerGun", "Item", true, 0, num8, num30);
		Unlock unlock55 = this.AddUnlock(unlock25);
		unlock55.freeItem = true;
		unlock55.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Taser", "Item", true, 0, num8, num31);
		Unlock unlock56 = this.AddUnlock(unlock25);
		unlock56.freeItem = true;
		unlock56.onlyInCharacterCreation = true;
		unlock25 = new Unlock("SafeCrackingTool", "Item", true, 0, num8, num30);
		Unlock unlock57 = this.AddUnlock(unlock25);
		unlock57.freeItem = true;
		unlock57.onlyInCharacterCreation = true;
		unlock25 = new Unlock("Translator", "Item", true, 0, num7, num29);
		Unlock unlock58 = this.AddUnlock(unlock25);
		unlock58.freeItem = true;
		unlock58.onlyInCharacterCreation = true;
		unlock58.cancellations.Add("CantSpeakEnglish");
		unlock25 = new Unlock("FireproofSuit", "Item", true, 0, num7, num29);
		Unlock unlock59 = this.AddUnlock(unlock25);
		unlock59.freeItem = true;
		unlock59.onlyInCharacterCreation = true;
		unlock25 = new Unlock("PortableSellOMatic", "Item", true, 0, num7, num29);
		Unlock unlock60 = this.AddUnlock(unlock25);
		unlock60.freeItem = true;
		unlock60.onlyInCharacterCreation = true;
		unlock25 = new Unlock("RemoteBomb", "Item", true, 0, num7, num29);
		Unlock unlock61 = this.AddUnlock(unlock25);
		unlock61.freeItem = true;
		unlock61.unavailable = true;
		unlock25 = new Unlock("DrinkMixer", "Item", false, 0, 0, num11);
		Unlock unlock62 = this.AddUnlock(unlock25);
		unlock62.prerequisites.Add("Bartender");
		unlock62.recommendations.Add("ServeDrinks");
		unlock62.onlyInCharacterCreation = true;
		unlock25 = new Unlock("SlaveHelmetRemote", "Item", false, 0, 0, num11);
		Unlock unlock63 = this.AddUnlock(unlock25);
		unlock63.prerequisites.Add("Slavemaster");
		unlock63.recommendations.Add("Enslave");
		unlock63.recommendations.Add("Taser");
		unlock63.onlyInCharacterCreation = true;
		if (this.gc.dcContent)
		{
			unlock25 = new Unlock("BombMaker", "Item", true, 0, num9, num31);
			Unlock unlock64 = this.AddUnlock(unlock25);
			unlock64.onlyInCharacterCreation = true;
			unlock64.freeItem = true;
			unlock64.dcUnlock = true;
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
		foreach (Unlock unlock65 in this.gc.sessionDataBig.unlocks)
		{
			string unlockType = unlock65.unlockType;
			if (unlockType != null)
			{
				uint num33 = <PrivateImplementationDetails>.ComputeStringHash(unlockType);
				if (num33 <= 1587810493U)
				{
					if (num33 <= 336748875U)
					{
						if (num33 != 18927096U)
						{
							if (num33 == 336748875U)
							{
								if (unlockType == "Trait")
								{
									if (!unlock65.unavailable)
									{
										if (unlock65.onlyInCharacterCreation)
										{
											GameController.gameController.sessionDataBig.traitUnlocksCharacterCreation.Add(unlock65);
											Unlock.traitCountCharacterCreation++;
										}
										else
										{
											GameController.gameController.sessionDataBig.traitUnlocks.Add(unlock65);
											GameController.gameController.sessionDataBig.traitUnlocksCharacterCreation.Add(unlock65);
											Unlock.traitCount++;
											Unlock.traitCountCharacterCreation++;
										}
									}
								}
							}
						}
						else if (unlockType == "Achievement")
						{
							GameController.gameController.sessionDataBig.achievementUnlocks.Add(unlock65);
							Unlock.achievementCount++;
						}
					}
					else if (num33 != 526680070U)
					{
						if (num33 != 1429762865U)
						{
							if (num33 == 1587810493U)
							{
								if (unlockType == "Floor")
								{
									GameController.gameController.sessionDataBig.floorUnlocks.Add(unlock65);
									Unlock.floorCount++;
								}
							}
						}
						else if (unlockType == "BigQuest")
						{
							GameController.gameController.sessionDataBig.bigQuestUnlocks.Add(unlock65);
							Unlock.bigQuestCount++;
						}
					}
					else if (unlockType == "Item")
					{
						if (unlock65.unavailable && unlock65.freeItem)
						{
							GameController.gameController.sessionDataBig.freeItemUnlocks.Add(unlock65);
							Unlock.itemCountFree++;
						}
						else if (unlock65.onlyInCharacterCreation && unlock65.freeItem)
						{
							GameController.gameController.sessionDataBig.freeItemUnlocks.Add(unlock65);
							GameController.gameController.sessionDataBig.itemUnlocksCharacterCreation.Add(unlock65);
							Unlock.itemCountFree++;
							Unlock.itemCountCharacterCreation++;
						}
						else if (unlock65.onlyInCharacterCreation)
						{
							GameController.gameController.sessionDataBig.itemUnlocksCharacterCreation.Add(unlock65);
							Unlock.itemCountCharacterCreation++;
						}
						else
						{
							GameController.gameController.sessionDataBig.itemUnlocks.Add(unlock65);
							GameController.gameController.sessionDataBig.itemUnlocksCharacterCreation.Add(unlock65);
							GameController.gameController.sessionDataBig.freeItemUnlocks.Add(unlock65);
							Unlock.itemCount++;
							Unlock.itemCountCharacterCreation++;
							Unlock.itemCountFree++;
						}
					}
				}
				else if (num33 <= 2813166302U)
				{
					if (num33 != 2097585289U)
					{
						if (num33 != 2161010707U)
						{
							if (num33 == 2813166302U)
							{
								if (unlockType == "Challenge")
								{
									GameController.gameController.sessionDataBig.challengeUnlocks.Add(unlock65);
									Unlock.challengeCount++;
								}
							}
						}
						else if (unlockType == "HomeBase")
						{
							GameController.gameController.sessionDataBig.homeBaseUnlocks.Add(unlock65);
							Unlock.homeBaseCount++;
						}
					}
					else if (unlockType == "Extra")
					{
						GameController.gameController.sessionDataBig.extraUnlocks.Add(unlock65);
						Unlock.extraCount++;
					}
				}
				else if (num33 != 3766013955U)
				{
					if (num33 != 4121228870U)
					{
						if (num33 == 4287879473U)
						{
							if (unlockType == "Ability")
							{
								GameController.gameController.sessionDataBig.abilityUnlocks.Add(unlock65);
								Unlock.abilityCount++;
							}
						}
					}
					else if (unlockType == "Agent")
					{
						GameController.gameController.sessionDataBig.agentUnlocks.Add(unlock65);
						Unlock.agentCount++;
					}
				}
				else if (unlockType == "Loadout")
				{
					GameController.gameController.sessionDataBig.loadoutUnlocks.Add(unlock65);
					Unlock.loadoutCount++;
				}
			}
		}
		if (this.gc.consoleVersion)
		{
			this.SetInitialAchievements();
			return;
		}
		if (!this.gc.debugMode)
		{
			if (this.gc.steamGog.Initialized())
			{
				this.SetInitialAchievements();
				return;
			}
			base.StartCoroutine(this.WaitToSetInitialAchievements());
		}
	}

	private IEnumerator WaitToSetInitialAchievements()
	{
		while (!this.gc.steamGog.Initialized())
		{
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.1f);
		this.SetInitialAchievements();
		yield break;
	}

	public void SetInitialAchievements()
	{
		if (this.gc.usingGog)
		{
			this.gc.steamGog.RequestUserStatsAndAchievements();
			base.StartCoroutine(this.WaitForAchievementRequest());
			return;
		}
		this.SetInitialAchievements2();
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
		if (!this.gc.usingGDK)
		{
			foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
			{
				if (unlock.unlocked)
				{
					if (unlock.unlockType == "Agent" || unlock.unlockType == "Floor")
					{
						if (unlock.unlockName != "Cop2" && unlock.unlockName != "Doctor" && unlock.unlockName != "Gangbanger" && unlock.unlockName != "Hacker" && unlock.unlockName != "Hobo" && unlock.unlockName != "UpperCruster" && unlock.unlockName != "Soldier" && unlock.unlockName != "Thief" && unlock.unlockName != "Floor1" && unlock.unlockName != "Guard2" && unlock.unlockName != "Bouncer" && unlock.unlockName != "Courier" && unlock.unlockName != "Guard" && unlock.unlockName != "Demolitionist" && unlock.unlockName != "MechPilot" && unlock.unlockName != "Alien")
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
	}

	public bool UnlockProgressCompleted(Unlock myUnlock)
	{
		string unlockName = myUnlock.unlockName;
		if (unlockName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(unlockName);
			if (num <= 1714463558U)
			{
				if (num <= 743710059U)
				{
					if (num != 106374267U)
					{
						if (num != 137816935U)
						{
							if (num == 743710059U)
							{
								if (unlockName == "ManyWerewolf")
								{
									if (myUnlock.progressCount >= this.werewolfUnlockAmount)
									{
										return true;
									}
								}
							}
						}
						else if (unlockName == "NewCharacterEveryLevel")
						{
							if (myUnlock.progressCount >= 5)
							{
								return true;
							}
						}
					}
					else if (unlockName == "Shopkeeper")
					{
						if (myUnlock.progressCount >= 1500)
						{
							return true;
						}
					}
				}
				else if (num != 1470281313U)
				{
					if (num != 1628995317U)
					{
						if (num == 1714463558U)
						{
							if (unlockName == "Slavemaster")
							{
								if (myUnlock.progressCount >= this.slavemasterUnlockAmount)
								{
									return true;
								}
							}
						}
					}
					else if (unlockName == "Cop")
					{
						if (myUnlock.progressCount >= 3)
						{
							return true;
						}
					}
				}
				else if (unlockName == "ShapeShifter")
				{
					if (myUnlock.progressList.Count >= 5)
					{
						return true;
					}
				}
			}
			else if (num <= 2319847306U)
			{
				if (num != 2219181592U)
				{
					if (num != 2235959211U)
					{
						if (num == 2319847306U)
						{
							if (unlockName == "Floor3")
							{
								if (myUnlock.progressList.Count >= 5)
								{
									return true;
								}
							}
						}
					}
					else if (unlockName == "Floor4")
					{
						if (myUnlock.progressList.Count >= 5)
						{
							return true;
						}
					}
				}
				else if (unlockName == "Floor5")
				{
					if (myUnlock.progressList.Count >= 5)
					{
						return true;
					}
				}
			}
			else if (num != 2336624925U)
			{
				if (num != 2714643965U)
				{
					if (num == 3705551377U)
					{
						if (unlockName == "Scientist")
						{
							if (myUnlock.progressCount >= 5)
							{
								return true;
							}
						}
					}
				}
				else if (unlockName == "Bouncer")
				{
					if (myUnlock.progressCount >= 5)
					{
						return true;
					}
				}
			}
			else if (unlockName == "Floor2")
			{
				if (myUnlock.progressList.Count >= 5)
				{
					return true;
				}
			}
		}
		return false;
	}

	public string GetSpecialUnlockInfo(string unlockName, Unlock myUnlock)
	{
		string text = "";
		if (unlockName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(unlockName);
			if (num <= 1980392342U)
			{
				if (num <= 799226801U)
				{
					if (num <= 233330213U)
					{
						if (num <= 137816935U)
						{
							if (num != 106374267U)
							{
								if (num == 137816935U)
								{
									if (unlockName == "NewCharacterEveryLevel")
									{
										text = this.gc.nameDB.GetName("Unlock", "Unlock") + " " + this.gc.nameDB.GetName("Characters", "Unlock") + " x5";
										text = string.Concat(new string[]
										{
											text,
											"\n\n<color=cyan>",
											this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
											"</color>\n",
											myUnlock.progressCount.ToString(),
											" / 5"
										});
									}
								}
							}
							else if (unlockName == "Shopkeeper")
							{
								text = this.gc.nameDB.GetName("Spend", "Unlock") + " $1500";
								text = string.Concat(new string[]
								{
									text,
									"\n\n<color=cyan>",
									this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
									"</color>\n$",
									myUnlock.progressCount.ToString(),
									" / $1500"
								});
							}
						}
						else if (num != 210446469U)
						{
							if (num != 216481489U)
							{
								if (num == 233330213U)
								{
									if (unlockName == "GorillaTown")
									{
										text = this.gc.nameDB.GetName("CompleteGameWith", "Unlock") + ":\n" + this.gc.nameDB.GetName("Gorilla", "Agent");
									}
								}
							}
							else if (unlockName == "TimeLimitQuestsGiveMoreTime")
							{
								text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + ":\n" + this.gc.nameDB.GetName("TimeLimit", "Unlock");
							}
						}
						else if (unlockName == "Gorilla")
						{
							text = this.gc.nameDB.GetName("FreeFromCage", "Unlock");
						}
					}
					else if (num <= 441495033U)
					{
						if (num != 346169229U)
						{
							if (num == 441495033U)
							{
								if (unlockName == "NoIndustrial")
								{
									text = this.gc.nameDB.GetName("CompleteFloor2", "Unlock");
								}
							}
						}
						else if (unlockName == "Vampire")
						{
							text = string.Concat(new string[]
							{
								this.gc.nameDB.GetName("Destroy", "Unlock"),
								"\n",
								this.gc.nameDB.GetName("Gravestone", "Object"),
								" x",
								this.gravestoneUnlockAmount.ToString(),
								"\n",
								this.gc.nameDB.GetName("InSingleGame", "Unlock")
							});
						}
					}
					else if (num != 523596165U)
					{
						if (num != 743710059U)
						{
							if (num == 799226801U)
							{
								if (unlockName == "Mafia")
								{
									text = this.gc.nameDB.GetName("HireMafiaElection", "Unlock");
								}
							}
						}
						else if (unlockName == "ManyWerewolf")
						{
							text = string.Concat(new string[]
							{
								this.gc.nameDB.GetName("Kill", "Interface"),
								"\n",
								this.gc.nameDB.GetName("Werewolf", "Agent"),
								" x",
								this.werewolfUnlockAmount.ToString()
							});
							text = string.Concat(new string[]
							{
								text,
								"\n\n<color=cyan>",
								this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
								"</color>\n",
								myUnlock.progressCount.ToString(),
								" / ",
								this.werewolfUnlockAmount.ToString()
							});
						}
					}
					else if (unlockName == "Businessman")
					{
						text = this.gc.nameDB.GetName("Find", "Unlock") + ":\n$500\n" + this.gc.nameDB.GetName("InSingleGame", "Unlock");
					}
				}
				else if (num <= 1470281313U)
				{
					if (num <= 1166091524U)
					{
						if (num != 1025381404U)
						{
							if (num == 1166091524U)
							{
								if (unlockName == "Assassin")
								{
									text = string.Concat(new string[]
									{
										this.gc.nameDB.GetName("CompleteAnyFloor", "Unlock"),
										"\n",
										this.gc.nameDB.GetName("WithoutKillingAnyone", "Unlock"),
										"\n",
										this.gc.nameDB.GetName("WithoutAlertingAnyone", "Unlock")
									});
								}
							}
						}
						else if (unlockName == "NoSlums")
						{
							text = this.gc.nameDB.GetName("CompleteFloor1", "Unlock");
						}
					}
					else if (num != 1449583599U)
					{
						if (num != 1462935646U)
						{
							if (num == 1470281313U)
							{
								if (unlockName == "ShapeShifter")
								{
									text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonCustomCharacters", "Unlock");
									text = string.Concat(new string[]
									{
										text,
										"\n\n<color=cyan>",
										this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
										"</color>\n",
										myUnlock.progressList.Count.ToString(),
										" / 5"
									});
									for (int i = 0; i < myUnlock.progressList.Count; i++)
									{
										text = text + "\n" + this.gc.nameDB.GetName(myUnlock.progressList[i], "Agent");
									}
								}
							}
						}
						else if (unlockName == "RobotPlayer")
						{
							text = string.Concat(new string[]
							{
								this.gc.nameDB.GetName("VerbHackingTool", "Interface"),
								" ",
								this.gc.nameDB.GetName("CopBot", "Agent"),
								"/",
								this.gc.nameDB.GetName("Robot", "Agent")
							});
						}
					}
					else if (unlockName == "GangbangerB")
					{
						text = string.Concat(new string[]
						{
							this.gc.nameDB.GetName("Kill", "Interface"),
							"\n",
							this.gc.nameDB.GetName("Gangbanger", "Agent"),
							" x",
							this.gangbangerUnlockAmount.ToString(),
							"\n",
							this.gc.nameDB.GetName("InSingleGame", "Unlock")
						});
					}
				}
				else if (num <= 1634587502U)
				{
					if (num != 1516942752U)
					{
						if (num != 1628995317U)
						{
							if (num == 1634587502U)
							{
								if (unlockName == "Firefighter")
								{
									text = string.Concat(new string[]
									{
										this.gc.nameDB.GetName("Extinguish", "Unlock"),
										"\n",
										this.gc.nameDB.GetName("Fire", "Object"),
										" x",
										this.fireUnlockAmount.ToString(),
										"\n",
										this.gc.nameDB.GetName("WithFireExtinguisher", "Interface"),
										"\n",
										this.gc.nameDB.GetName("InSingleGame", "Unlock")
									});
								}
							}
						}
						else if (unlockName == "Cop")
						{
							text = this.gc.nameDB.GetName("Bribe", "Interface") + " " + this.gc.nameDB.GetName("Cop", "Agent") + " x3";
							text = string.Concat(new string[]
							{
								text,
								"\n\n<color=cyan>",
								this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
								"</color>\n",
								myUnlock.progressCount.ToString(),
								" / 3"
							});
						}
					}
					else if (unlockName == "Athlete")
					{
						text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + "\n" + this.gc.nameDB.GetName("StatsDestruction", "Interface") + " 75";
					}
				}
				else if (num != 1672343610U)
				{
					if (num != 1714463558U)
					{
						if (num == 1980392342U)
						{
							if (unlockName == "QuickGame")
							{
								text = this.gc.nameDB.GetName("CompleteLevel", "Unlock") + " " + this.gc.nameDB.GetName("Floor", "Interface") + " 5-1";
							}
						}
					}
					else if (unlockName == "Slavemaster")
					{
						text = string.Concat(new string[]
						{
							this.gc.nameDB.GetName("Purchase", "Unlock"),
							"\n",
							this.gc.nameDB.GetName("Slave", "Agent"),
							" x",
							this.slavemasterUnlockAmount.ToString()
						});
						text = string.Concat(new string[]
						{
							text,
							"\n\n<color=cyan>",
							this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
							"</color>\n",
							myUnlock.progressCount.ToString(),
							" / ",
							this.slavemasterUnlockAmount.ToString()
						});
					}
				}
				else if (unlockName == "NoDowntown")
				{
					text = this.gc.nameDB.GetName("CompleteFloor4", "Unlock");
				}
			}
			else if (num <= 2729080202U)
			{
				if (num <= 2219181592U)
				{
					if (num <= 2033043096U)
					{
						if (num != 1990038965U)
						{
							if (num == 2033043096U)
							{
								if (unlockName == "EveryoneHatesYou")
								{
									text = this.gc.nameDB.GetName("MakeEveryoneHateYou", "Unlock");
								}
							}
						}
						else if (unlockName == "Comedian")
						{
							text = this.gc.nameDB.GetName("KillWithYourselfIncluded", "Unlock") + " " + this.gc.nameDB.GetName("BananaPeel", "Item");
						}
					}
					else if (num != 2139093395U)
					{
						if (num != 2203525375U)
						{
							if (num == 2219181592U)
							{
								if (unlockName == "Floor5")
								{
									text = this.gc.nameDB.GetName("CompleteFloor4With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonOverpoweredCharacters", "Unlock");
									text = string.Concat(new string[]
									{
										text,
										"\n\n<color=cyan>",
										this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
										"</color>\n",
										myUnlock.progressList.Count.ToString(),
										" / 5"
									});
									for (int j = 0; j < myUnlock.progressList.Count; j++)
									{
										string text2 = this.gc.nameDB.GetName(myUnlock.progressList[j], "Agent");
										if (text2.Contains("E_"))
										{
											text2 = myUnlock.progressList[j];
										}
										text = text + "\n" + text2;
									}
								}
							}
						}
						else if (unlockName == "Zombie")
						{
							text = this.gc.nameDB.GetName("CompleteFloor1With", "Unlock") + "\n" + this.gc.nameDB.GetName("Vampire", "Agent");
						}
					}
					else if (unlockName == "Cannibal")
					{
						text = this.gc.nameDB.GetName("CompleteAnyFloorWith", "Unlock") + "\n20 " + this.gc.nameDB.GetName("StatsKilled", "Interface");
					}
				}
				else if (num <= 2262297938U)
				{
					if (num != 2235959211U)
					{
						if (num == 2262297938U)
						{
							if (unlockName == "SupercopsReplaceCops")
							{
								text = this.gc.nameDB.GetName("UseObject", "Interface") + " " + this.gc.nameDB.GetName("AlarmButton", "Object");
							}
						}
					}
					else if (unlockName == "Floor4")
					{
						text = this.gc.nameDB.GetName("CompleteFloor3With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonOverpoweredCharacters", "Unlock");
						text = string.Concat(new string[]
						{
							text,
							"\n\n<color=cyan>",
							this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
							"</color>\n",
							myUnlock.progressList.Count.ToString(),
							" / 5"
						});
						for (int k = 0; k < myUnlock.progressList.Count; k++)
						{
							string text3 = this.gc.nameDB.GetName(myUnlock.progressList[k], "Agent");
							if (text3.Contains("E_"))
							{
								text3 = myUnlock.progressList[k];
							}
							text = text + "\n" + text3;
						}
					}
				}
				else if (num != 2319847306U)
				{
					if (num != 2336624925U)
					{
						if (num == 2729080202U)
						{
							if (unlockName == "MixedUpLevels")
							{
								text = this.gc.nameDB.GetName("CompleteLevel", "Unlock") + " " + this.gc.nameDB.GetName("Floor", "Interface") + " 4-2";
							}
						}
					}
					else if (unlockName == "Floor2")
					{
						text = this.gc.nameDB.GetName("CompleteFloor1With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonOverpoweredCharacters", "Unlock");
						text = string.Concat(new string[]
						{
							text,
							"\n\n<color=cyan>",
							this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
							"</color>\n",
							myUnlock.progressList.Count.ToString(),
							" / 5"
						});
						for (int l = 0; l < myUnlock.progressList.Count; l++)
						{
							string text4 = this.gc.nameDB.GetName(myUnlock.progressList[l], "Agent");
							if (text4.Contains("E_"))
							{
								text4 = myUnlock.progressList[l];
							}
							text = text + "\n" + text4;
						}
					}
				}
				else if (unlockName == "Floor3")
				{
					text = this.gc.nameDB.GetName("CompleteFloor2With", "Unlock") + "\n5 " + this.gc.nameDB.GetName("NonOverpoweredCharacters", "Unlock");
					text = string.Concat(new string[]
					{
						text,
						"\n\n<color=cyan>",
						this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
						"</color>\n",
						myUnlock.progressList.Count.ToString(),
						" / 5"
					});
					for (int m = 0; m < myUnlock.progressList.Count; m++)
					{
						string text5 = this.gc.nameDB.GetName(myUnlock.progressList[m], "Agent");
						if (text5.Contains("E_"))
						{
							text5 = myUnlock.progressList[m];
						}
						text = text + "\n" + text5;
					}
				}
			}
			else if (num <= 3407857074U)
			{
				if (num <= 3007604652U)
				{
					if (num != 2829085718U)
					{
						if (num == 3007604652U)
						{
							if (unlockName == "Bartender")
							{
								text = string.Concat(new string[]
								{
									this.gc.nameDB.GetName("Drink", "Unlock"),
									"\n",
									this.gc.nameDB.GetName("AlcoholicBeverages", "Unlock"),
									" x",
									this.bartenderUnlockAmount.ToString(),
									"\n",
									this.gc.nameDB.GetName("InSingleGame", "Unlock")
								});
							}
						}
					}
					else if (unlockName == "RocketLaunchers")
					{
						text = this.gc.nameDB.GetName("CompleteGameWith", "Unlock") + ":\n" + this.gc.nameDB.GetName("NoMelee", "Unlock");
					}
				}
				else if (num != 3045026972U)
				{
					if (num != 3298577811U)
					{
						if (num == 3407857074U)
						{
							if (unlockName == "NoPark")
							{
								text = this.gc.nameDB.GetName("CompleteFloor3", "Unlock");
							}
						}
					}
					else if (unlockName == "NoUptown")
					{
						text = this.gc.nameDB.GetName("CompleteFloor5", "Unlock");
					}
				}
				else if (unlockName == "Werewolf")
				{
					text = this.gc.nameDB.GetName("D_KillGhost", "Unlock");
				}
			}
			else if (num <= 3769732970U)
			{
				if (num != 3587562866U)
				{
					if (num != 3705551377U)
					{
						if (num == 3769732970U)
						{
							if (unlockName == "AssassinsEveryLevel")
							{
								text = this.gc.nameDB.GetName("Kill", "Interface") + " " + this.gc.nameDB.GetName("Assassin", "Agent");
							}
						}
					}
					else if (unlockName == "Scientist")
					{
						text = this.gc.nameDB.GetName("Poison", "Unlock") + "\n" + this.gc.nameDB.GetName("AirConditioner", "Object") + " x5";
						text = string.Concat(new string[]
						{
							text,
							"\n\n<color=cyan>",
							this.gc.nameDB.GetName("CurrentProgress", "Unlock"),
							"</color>\n",
							myUnlock.progressCount.ToString(),
							" / 5"
						});
					}
				}
				else if (unlockName == "RandomLevelThemes")
				{
					text = this.gc.nameDB.GetName("CompleteLevel", "Unlock") + " " + this.gc.nameDB.GetName("Floor", "Interface") + " 5-2";
				}
			}
			else if (num != 3843132479U)
			{
				if (num != 4016642879U)
				{
					if (num == 4107960627U)
					{
						if (unlockName == "Endless")
						{
							text = this.gc.nameDB.GetName("CompleteGame", "Unlock");
						}
					}
				}
				else if (unlockName == "TimeLimit2")
				{
					text = this.gc.nameDB.GetName("CompleteGameWith", "Unlock") + ":\n" + this.gc.nameDB.GetName("TimeLimit", "Unlock");
				}
			}
			else if (unlockName == "Wrestler")
			{
				text = this.gc.nameDB.GetName("CompleteFloor1", "Unlock") + "\n" + this.gc.nameDB.GetName("UsingOnlyFists", "Unlock");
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
			string text = Regex.Replace(unlockName, "NoD_", "");
			return this.gc.nameDB.GetName("Remove", "Interface") + " - " + this.gc.nameDB.GetName("LevelFeeling" + text + "_Name", "Interface");
		}
		return this.gc.nameDB.GetName(unlockName, "Unlock");
	}
}
