using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Xbox;
using UnityEngine;

public class GDKFunctions : MonoBehaviour
{
	private GameController gc;

	public XboxSdk xboxSdk;

	public bool initializing;

	public bool loadingData;

	public int loadingMultipleData;

	public bool savingData;

	public bool deletingData;

	public bool gettingContainerInfo;

	private int playerNumber;

	public List<string> fileNames = new List<string>();

	public List<string> fileNamesMultiple = new List<string>();

	public List<object> fileObjectsMultiple = new List<object>();

	public string curLoadFileName;

	public string curPurposeName;

	public bool curSecondTry;

	public int curExtraNum;

	public string curExtraString;

	private bool didEstablish;

	public int gettingMuteList;

	public int gettingMultiplayerPrivilege;

	public bool gettingCommunicationsPrivilege;

	public bool checkingForDLC;

	public bool hasMultiplayerPrivilege;

	public bool hasMultiplayerPrivilegeMajorNelson;

	public bool hasCommunicationsPrivilege;

	private Dictionary<string, string> achievementList = new Dictionary<string, string>();

	public void RealAwake()
	{
		this.gc = GameController.gameController;
		if (this.gc.usingGDK && !this.didEstablish)
		{
			this.xboxSdk = base.GetComponent<XboxSdk>();
			this.FillAchievementList();
			this.didEstablish = true;
		}
	}

	public void SignInGDK()
	{
		this.xboxSdk = base.GetComponent<XboxSdk>();
	}

	public string GetSaveSlot(string myType)
	{
		int num;
		if (myType == "LoadTechSettings" || myType == "TechSettings" || myType.Contains("LoadCharacter") || myType.Contains("Ch_") || myType.Contains("RewardConfigs") || myType.Contains("TraitConfigs") || myType.Contains("MutatorConfigs") || myType.Contains("RC_"))
		{
			num = 1;
		}
		else if (this.gc.sessionDataBig.saveSlot == 0)
		{
			num = 1;
		}
		else
		{
			num = this.gc.sessionDataBig.saveSlot;
		}
		return "playerSlot_" + num.ToString();
	}

	public void SaveData(object saveData, string saveFileName, BinaryFormatter bf)
	{
		int num;
		if (saveFileName == "TechSettings" || saveFileName.Contains("Ch_") || saveFileName.Contains("RC_"))
		{
			num = 1;
		}
		else if (this.gc.sessionDataBig.saveSlot == 0)
		{
			num = 1;
		}
		else
		{
			num = this.gc.sessionDataBig.saveSlot;
		}
		Debug.Log("SaveDataInitial1: " + saveFileName + " - " + num.ToString());
		this.SaveData(saveData, saveFileName, this.GetSaveSlot(saveFileName), bf);
	}

	public void SaveData(object saveData, string saveFileName, string saveFileContainer, BinaryFormatter bf)
	{
		Debug.Log("SaveDataInitial2: " + saveFileName + " - " + saveFileContainer);
		this.savingData = true;
		this.SaveDataGDK(saveData, saveFileName, saveFileContainer, bf);
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, 0, "", this.GetSaveSlot(myPurposeName));
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry, int myExtraNum)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, myExtraNum, "", this.GetSaveSlot(myPurposeName));
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry, string myExtraString)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, 0, myExtraString, this.GetSaveSlot(myPurposeName));
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry, int extraNum, string myExtraString)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, extraNum, myExtraString, this.GetSaveSlot(myPurposeName));
	}

	public void LoadData(string loadFileName, string purposeName, bool secondTry, int extraNum, string extraString, string loadFileContainer)
	{
		Debug.Log("LoadDataInitial: " + loadFileName);
		base.StartCoroutine(this.LoadDataWaitForSignIn(loadFileName, purposeName, secondTry, extraNum, extraString, loadFileContainer));
	}

	private IEnumerator LoadDataWaitForSignIn(string loadFileName, string purposeName, bool secondTry, int extraNum, string extraString, string loadFileContainer)
	{
		Debug.LogError(string.Concat(new string[]
		{
			"EH: ",
			loadFileName,
			" - ",
			purposeName,
			" - ",
			this.gc.steamGog.LoggedOn().ToString(),
			" - ",
			this.xboxSdk.gameSaveInitialized.ToString(),
			" - ",
			this.loadingData.ToString(),
			" - ",
			this.savingData.ToString(),
			" - ",
			this.gc.saveLoad.loadedTechSettings.ToString()
		}));
		while (!this.gc.steamGog.LoggedOn())
		{
			yield return null;
		}
		while (!this.xboxSdk.gameSaveInitialized)
		{
			yield return null;
		}
		while (this.loadingData || this.savingData || this.deletingData || this.loadingMultipleData != 0)
		{
			yield return null;
		}
		this.loadingData = true;
		this.curLoadFileName = loadFileName;
		this.curPurposeName = purposeName;
		this.curSecondTry = secondTry;
		this.curExtraNum = extraNum;
		this.curExtraString = extraString;
		Debug.Log("LoadDataWaitForSignIn: " + loadFileName + " - " + loadFileContainer);
		this.LoadDataGDK(loadFileName, loadFileContainer);
		yield return null;
		yield break;
	}

	public void LoadMultipleData(string loadedFileName, string purposeName, string loadedFileContainer)
	{
		base.StartCoroutine(this.LoadMultipleDataWaitForSignIn(loadedFileName, purposeName, loadedFileContainer));
	}

	private IEnumerator LoadMultipleDataWaitForSignIn(string loadFileName, string purposeName, string loadFileContainer)
	{
		while (!this.gc.steamGog.LoggedOn())
		{
			yield return null;
		}
		while (!this.xboxSdk.gameSaveInitialized)
		{
			yield return null;
		}
		while (this.loadingData || this.savingData || this.deletingData)
		{
			yield return null;
		}
		this.loadingData = true;
		this.curLoadFileName = loadFileName;
		this.curPurposeName = purposeName;
		Debug.Log("LoadMultipleDataWaitForSignIn: " + loadFileName + " - " + loadFileContainer);
		this.LoadDataGDK(loadFileName, loadFileContainer);
		yield return null;
		yield break;
	}

	public void GetContainerInfo()
	{
		string text = "playerSlot_1";
		this.gettingContainerInfo = true;
		this.xboxSdk.GetContainerInfo(text);
	}

	public void DeleteData()
	{
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		this.DeleteDataGDK(saveSlotText);
	}

	public void SetAchievement(string achievementName)
	{
		if (!this.achievementList.ContainsKey(achievementName))
		{
			return;
		}
		string achievementId = this.GetAchievementId(achievementName);
		XboxSdk.Helpers.UnlockAchievement(achievementId);
	}

	public string GetAchievementId(string achievementName)
	{
		return this.achievementList[achievementName];
	}

	private void FillAchievementList()
	{
		Debug.LogError("FillAchievementList");
		this.achievementList.Add("CompleteTutorial", "1");
		this.achievementList.Add("CompleteAnyLevel", "2");
		this.achievementList.Add("CompleteLevel1", "3");
		this.achievementList.Add("CompleteLevel2", "4");
		this.achievementList.Add("CompleteLevel3", "5");
		this.achievementList.Add("CompleteLevel4", "6");
		this.achievementList.Add("CompleteLevel5", "7");
		this.achievementList.Add("Floor_Floor2", "8");
		this.achievementList.Add("Floor_Floor3", "9");
		this.achievementList.Add("Floor_Floor4", "10");
		this.achievementList.Add("Floor_Floor5", "11");
		this.achievementList.Add("Agent_GangbangerB", "12");
		this.achievementList.Add("Agent_Comedian", "13");
		this.achievementList.Add("Agent_Businessman", "14");
		this.achievementList.Add("Agent_Shopkeeper", "15");
		this.achievementList.Add("Agent_Assassin", "16");
		this.achievementList.Add("Agent_Athlete", "17");
		this.achievementList.Add("Agent_Bartender", "18");
		this.achievementList.Add("Agent_Cop", "19");
		this.achievementList.Add("Agent_Gorilla", "20");
		this.achievementList.Add("Agent_Scientist", "21");
		this.achievementList.Add("Agent_ShapeShifter", "22");
		this.achievementList.Add("Agent_Vampire", "23");
		this.achievementList.Add("Agent_Werewolf", "24");
		this.achievementList.Add("Agent_Wrestler", "25");
		this.achievementList.Add("Agent_Cannibal", "26");
		this.achievementList.Add("Agent_Slavemaster", "27");
		this.achievementList.Add("Agent_Zombie", "28");
		this.achievementList.Add("Agent_Firefighter", "29");
		this.achievementList.Add("KilledKillerRobot", "30");
		this.achievementList.Add("FoundAlien", "31");
		this.achievementList.Add("RefrigeratorRun", "32");
		this.achievementList.Add("KillVampireAsWerewolf", "33");
		this.achievementList.Add("FallOffLevelEdge", "34");
		this.achievementList.Add("CreateCustomCharacter", "35");
		this.achievementList.Add("PutResurrectionInWater", "36");
		this.achievementList.Add("HaveFourStatusEffects", "37");
		this.achievementList.Add("EnslaveSlavemaster", "38");
		this.achievementList.Add("WinArenaFight", "39");
		this.achievementList.Add("KillEveryoneInLevel", "40");
		this.achievementList.Add("AskNPCLeaveLevel", "41");
		this.achievementList.Add("ElectrocuteInWater", "42");
		this.achievementList.Add("KillWithGravestone", "43");
		this.achievementList.Add("GiveCyanideCocktail", "44");
		this.achievementList.Add("CompleteLevel6", "45");
		this.achievementList.Add("WinElection", "46");
		this.achievementList.Add("KillMayor", "47");
		this.achievementList.Add("NonViolentWin", "48");
		this.achievementList.Add("BadEnding", "49");
		this.achievementList.Add("CompleteAnyBigQuest", "50");
	}

	public void SaveDataGDK(object saveData, string saveFileName, string saveFileContainer, BinaryFormatter bf)
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			bf.Serialize(memoryStream, saveData);
			XboxSdk.Helpers.Save(memoryStream.ToArray(), saveFileName, saveFileContainer);
			Debug.LogError("Saved GDK Data: " + saveFileName);
		}
	}

	public void LoadDataGDK(string loadFileName, string loadFileContainer)
	{
		Debug.LogError("LoadDataGDK: " + loadFileName + " - " + loadFileContainer);
		XboxSdk.Helpers.OnGameSaveLoaded += this.OnGameSaveLoaded;
		XboxSdk.Helpers.LoadSaveData(loadFileName, loadFileContainer);
	}

	private void OnGameSaveLoaded(object sender, byte[] saveData)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		this.loadingData = false;
		using (MemoryStream memoryStream = new MemoryStream(saveData))
		{
			object obj = binaryFormatter.Deserialize(memoryStream);
			if (this.loadingMultipleData > 0)
			{
				if (this.fileNamesMultiple.Contains(this.curLoadFileName))
				{
					return;
				}
				this.fileNamesMultiple.Add(this.curLoadFileName);
				this.fileObjectsMultiple.Add(obj);
				this.loadingMultipleData--;
			}
			Debug.LogError(string.Concat(new string[]
			{
				"Loaded GDK Data: ",
				this.curLoadFileName,
				" - ",
				this.curPurposeName,
				" - ",
				this.curSecondTry.ToString(),
				" - ",
				this.curExtraNum.ToString(),
				" - ",
				this.curExtraString,
				" - ",
				this.loadingMultipleData.ToString()
			}));
			this.gc.saveLoad.ConsoleDataLoadCompleted(obj, this.curLoadFileName, this.curPurposeName, this.curSecondTry, this.curExtraNum, this.curExtraString);
		}
	}

	public void OnGameSaveLoadFailed()
	{
		Debug.LogError(string.Concat(new string[]
		{
			"Load GDK Data Failed: ",
			this.curLoadFileName,
			" - ",
			this.curPurposeName,
			" - ",
			this.curSecondTry.ToString(),
			" - ",
			this.curExtraNum.ToString(),
			" - ",
			this.curExtraString
		}));
		this.loadingData = false;
		this.gc.saveLoad.ConsoleDataLoadFailed(this.curLoadFileName, this.curPurposeName, this.curSecondTry, this.curExtraNum, this.curExtraString);
	}

	public void DeleteDataGDK(string saveSlot)
	{
		this.xboxSdk.DeleteSaveData(saveSlot);
	}

	public void DeleteIndividualDataGDK(string deleteFileName, string deleteFileContainer)
	{
		Debug.Log("DeleteDataIndividual: " + deleteFileName + " - " + deleteFileContainer);
		this.deletingData = true;
		this.xboxSdk.DeleteIndividualSaveData(deleteFileName, deleteFileContainer);
	}

	public void CheckMultiplayerPrivilege(ulong steamID)
	{
		if (this.gettingMultiplayerPrivilege == 0)
		{
			this.gettingMultiplayerPrivilege = 1;
			this.xboxSdk.CheckMultiplayerPrivilege(steamID);
		}
	}

	public void CheckCommunicationsPrivilege(ulong steamID)
	{
		if (!this.gettingCommunicationsPrivilege)
		{
			this.xboxSdk.CheckCommunicationsPrivilege(steamID);
		}
	}

	public ulong GetUserID()
	{
		return this.xboxSdk.GetUserID();
	}

	public void GetMuteList()
	{
		this.gettingMuteList = 1;
		this.xboxSdk.GetMuteList();
	}

	public void CheckForDLC()
	{
		this.checkingForDLC = true;
		this.xboxSdk.CheckForDLC();
	}
}
