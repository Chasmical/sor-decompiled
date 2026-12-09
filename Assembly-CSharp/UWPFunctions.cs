using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Xbox.Services.ConnectedStorage;
using UnityEngine;

public class UWPFunctions : MonoBehaviour
{
	private GameController gc;

	public bool initializing;

	public bool loadingData;

	public int loadingMultipleData;

	public bool savingData;

	public bool gettingContainerInfo;

	private int playerNumber;

	public List<string> fileNames = new List<string>();

	public List<string> fileNamesMultiple = new List<string>();

	public List<object> fileObjectsMultiple = new List<object>();

	private string curLoadFileName;

	private string curPurposeName;

	private bool curSecondTry;

	private int curExtraNum;

	private string curExtraString;

	private Dictionary<string, string> achievementList = new Dictionary<string, string>();

	public void RealAwake()
	{
		this.gc = GameController.gameController;
	}

	public void SaveData(object saveData, string saveFileName)
	{
		this.SaveData(saveData, saveFileName, string.Empty);
	}

	public void SaveData(object saveData, string saveFileName, string saveFileContainer)
	{
		Debug.Log("SaveDataInitial: " + saveFileName + " - " + saveFileContainer);
		this.savingData = true;
		this.SaveDataUWP(saveData, saveFileName, saveFileContainer);
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, 0, string.Empty, string.Empty);
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry, int myExtraNum)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, myExtraNum, string.Empty, string.Empty);
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry, string myExtraString)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, 0, myExtraString, string.Empty);
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry, int extraNum, string myExtraString)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, extraNum, myExtraString, string.Empty);
	}

	public void LoadData(string loadFileName, string purposeName, bool secondTry, int extraNum, string extraString, string loadFileContainer)
	{
		Debug.Log("LoadDataInitial: " + loadFileName);
		base.StartCoroutine(this.LoadDataWaitForSignIn(loadFileName, purposeName, secondTry, extraNum, extraString, loadFileContainer));
	}

	private IEnumerator LoadDataWaitForSignIn(string loadFileName, string purposeName, bool secondTry, int extraNum, string extraString, string loadFileContainer)
	{
		yield return null;
		yield break;
	}

	public void LoadMultipleData(string loadedFileName, string loadedFileContainer)
	{
		base.StartCoroutine(this.LoadMultipleDataWaitForSignIn(loadedFileName, loadedFileContainer));
	}

	private IEnumerator LoadMultipleDataWaitForSignIn(string loadFileName, string loadFileContainer)
	{
		yield return null;
		yield break;
	}

	public object ConvertBytesToObject(byte[] blobLoadResult)
	{
		MemoryStream memoryStream = new MemoryStream(blobLoadResult);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		return binaryFormatter.Deserialize(memoryStream);
	}

	public void LoadDataCompleted(object o, string loadedFileName, string purposeName, bool secondTry, int extraNum, string extraString)
	{
		this.gc.saveLoad.ConsoleDataLoadCompleted(o, loadedFileName, purposeName, secondTry, extraNum, extraString);
	}

	public void LoadDataFailed(string loadedFileName, string purposeName, bool secondTry, int extraNum, string extraString)
	{
		this.gc.saveLoad.ConsoleDataLoadFailed(loadedFileName, purposeName, secondTry, extraNum, extraString);
	}

	public void DeleteData()
	{
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		this.DeleteDataUWP(saveSlotText);
	}

	public void SetAchievement(string achievementName)
	{
		if (!this.achievementList.ContainsKey(achievementName))
		{
			return;
		}
		string achievementId = this.GetAchievementId(achievementName);
	}

	public void ClearAchievement(string achievementName)
	{
	}

	public void CheckDLC()
	{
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

	private void OnDestroy()
	{
	}

	public void InitializeSaveSystem()
	{
	}

	public void SaveDataUWP(object saveData, string saveFileName, string saveFileContainer)
	{
	}

	public void LoadDataUWP(string loadedFileName, string loadedFileContainer)
	{
	}

	public void LoadMultipleDataUWP(string loadedFileName, string loadedFileContainer)
	{
	}

	public void DeleteDataUWP(string saveSlot)
	{
	}

	public void DeleteIndividualDataUWP(string myData)
	{
	}

	public void GetContainerInfo()
	{
	}

	private void LogSaveContainerInfoList(List<StorageContainerInfo> list)
	{
	}
}
