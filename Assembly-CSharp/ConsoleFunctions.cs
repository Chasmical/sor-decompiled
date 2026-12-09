using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking.Match;
using UnityEngine.Networking.Types;

public class ConsoleFunctions : MonoBehaviour
{
	private GameController gc;

	public bool consoleInitialized;

	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public void RealAwake()
	{
		this.gc = GameController.gameController;
	}

	public void InitializeConsole()
	{
	}

	public void InitializeConsoleCompleted()
	{
		GameObject.Find("StartScreen").GetComponent<StartScreen>().SetConsoleInitialized();
	}

	public bool AccessVirtualKeyboard(string interfaceName, uint maxCharacterCount, string currentText)
	{
		return false;
	}

	public void DismissVirtualKeyboard()
	{
		bool flag = false;
		string empty = string.Empty;
		this.gc.menuGUI.DismissVirtualKeyboard(flag, empty);
	}

	public void SaveData(object saveData, string saveFileName)
	{
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, 0, string.Empty);
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry, int myExtraNum)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, myExtraNum, string.Empty);
	}

	public void LoadData(string myBlobName, string myPurposeName, bool secondTry, string myExtraString)
	{
		this.LoadData(myBlobName, myPurposeName, secondTry, 0, myExtraString);
	}

	public void LoadData(string loadFileName, string purposeName, bool secondTry, int extraNum, string extraString)
	{
	}

	public void LoadDataCompleted(object o, string loadedFileName, string purposeName, bool secondTry, int extraNum, string extraString)
	{
		this.gc.saveLoad.ConsoleDataLoadCompleted(o, loadedFileName, purposeName, secondTry, extraNum, extraString);
	}

	public void LoadDataFailed(string loadedFileName, string purposeName, bool secondTry, int extraNum, string extraString)
	{
		this.gc.saveLoad.ConsoleDataLoadFailed(loadedFileName, purposeName, secondTry, extraNum, extraString);
	}

	public void LoadAllCharacters()
	{
	}

	public void LoadAllCharactersCompleted(List<object> objectList)
	{
		this.gc.mainGUI.characterCreationScript.ConsoleCharacterDirectoryLoadCompleted(objectList);
	}

	public void DeleteData(string deleteFileName)
	{
	}

	public void ChangeUser()
	{
	}

	public void ChangeUserCompleted()
	{
		this.gc.menuGUI.ChangedUser();
	}

	public void ChangeUserMidGame()
	{
		string empty = string.Empty;
		this.gc.menuGUI.ChangeUserMidGame(empty);
	}

	public string GetUserName()
	{
		return string.Empty;
	}

	public string GetLanguage()
	{
		return "english";
	}

	public void GamepadDisconnected()
	{
		this.gc.menuGUI.ControllerDisconnected();
	}

	public void SetAchievement(string achievementName)
	{
	}

	public void RemoveAchievement(string achievementName)
	{
	}

	public void SetPlayerStat(string statName, int statNum)
	{
	}

	public bool CanPlayOnline()
	{
		return false;
	}

	public void InitializeMultiplayer()
	{
		this.gc.networkManagerExtra.connectDirectly = false;
		this.gc.networkManagerExtra.connectPunchthrough = false;
		this.gc.networkManagerExtra.connectRelay = false;
		this.gc.networkManagerExtra.autoConnectToFacilitator = false;
		this.gc.networkManagerExtra.useUnityMatchmaking = false;
	}

	public void StartHost(string matchName, int matchSize, string matchPassword)
	{
	}

	public void MatchCreated(bool success, string extendedInfo, MatchInfo myMatchInfo)
	{
		this.gc.networkManagerExtra.OnMatchCreate(success, extendedInfo, myMatchInfo);
	}

	public void StartClient(string myPublicIP, string myInternalIP, ulong myGuid, NetworkID myMatchID, string externalIPv6, string localIPv6, string myPassword)
	{
	}

	public void MatchJoined(bool success, string extendedInfo, MatchInfo myMatchInfo)
	{
		this.gc.networkManagerExtra.OnMatchJoined(success, extendedInfo, myMatchInfo);
	}

	public void CreateLobby(int savedMatchSize)
	{
	}

	public void LobbyCreated()
	{
		this.gc.networkManagerExtra.CreatedLobby();
	}

	public void SetLobbyData(string myKey, string myVal)
	{
	}

	public void LeaveLobby()
	{
	}

	public void UnregisterLobby()
	{
	}

	public void RequestLobbyList(string regionSetting)
	{
	}

	public void GotLobbyList()
	{
	}

	public string GetLobbyData(int matchID, string dataType)
	{
		return string.Empty;
	}

	public int LobbyHasFriends(int matchID)
	{
		return 0;
	}

	public void CheckIfInvitedToMatch()
	{
	}

	public void AcceptedMatchInvite()
	{
		this.gc.loadLevel.QuitToMainMenu("InvitedToMatch");
	}

	public void BuyDLC()
	{
	}
}
