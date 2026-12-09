using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Galaxy.Api;
using Steamworks;
using UnityEngine;

public class SteamGog : MonoBehaviour
{
	public GameController gc;

	private string lobbyListKeyFilter;

	private string lobbyListValueFilter;

	protected Callback<ItemInstalled_t> Callback_ItemInstalled;

	private CallResult<CreateItemResult_t> Callresult_createItemResult;

	private CallResult<SubmitItemUpdateResult_t> Callresult_submitItemUpdateResult;

	public PublishedFileId_t myFileId;

	private UGCUpdateHandle_t ugcUpdateHandle;

	public bool startedWorkshopHandlers;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public bool Initialized()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			return !(GalaxyManager.Instance == null) && GalaxyManager.Instance.GalaxyFullyInitialized && GalaxyInstance.User().SignedIn();
		}
		if (this.gc.usingUWP || this.gc.usingGDK)
		{
			return true;
		}
		try
		{
			return SteamManager.Initialized;
		}
		catch
		{
		}
		return false;
	}

	public bool DlcInstalled(string dlcType)
	{
		if (dlcType == "CharacterPack")
		{
			if (this.Initialized())
			{
				Debug.Log("Loading DLC");
				if (this.gc.usingGalaxy && this.gc.usingGog)
				{
					Debug.Log("Attempting to load DLC by checking GoG");
					try
					{
						if (GalaxyInstance.Apps().IsDlcInstalled(1138017190UL))
						{
							Debug.Log("Loaded Character Pack DLC (GoG)");
							return true;
						}
					}
					catch (GalaxyInstance.Error error)
					{
						Debug.LogError(string.Concat(new object[] { "Error: Failed to check for DLC - ", dlcType, " - ", error }));
					}
				}
				if (this.gc.usingUWP)
				{
					Debug.Log("Attempting to load DLC by checking UWP");
				}
				else if (this.gc.usingGDK)
				{
					Debug.Log("Attempting to load DLC by checking GDK");
				}
				if (this.gc.sessionDataBig.usingSteamReal)
				{
					Debug.Log("Attempting to load DLC by checking Steam");
					if (SteamApps.BIsDlcInstalled((AppId_t)1285810U))
					{
						Debug.Log("Loaded Character Pack DLC (Steam)");
						return true;
					}
				}
			}
			bool flag = File.Exists(Path.GetFullPath(".") + "/Character Pack/CharacterPack.dat");
			Debug.Log("Checking folder for DLC: " + Path.GetFullPath(".") + "/Character Pack/: " + flag.ToString());
			if (flag)
			{
				Debug.Log("Loaded Character Pack DLC (Folder)");
				return true;
			}
			if (this.gc.macVersion)
			{
				flag = File.Exists(Path.GetFullPath(".") + "/StreetsOfRogueMac.app/Character Pack/CharacterPack.dat");
				Debug.Log("Checking folder for DLC (Mac Special Folder 1): " + Path.GetFullPath(".") + "/StreetsOfRogueMac.app/Character Pack/: " + flag.ToString());
				if (flag)
				{
					Debug.Log("Loaded Character Pack DLC (Folder)");
					return true;
				}
				flag = File.Exists(Path.GetFullPath(".") + "/Streets of Rogue.app/Character Pack/CharacterPack.dat");
				Debug.Log("Checking folder for DLC (Mac Special Folder 2): " + Path.GetFullPath(".") + "/Streets of Rogue.app/Character Pack/: " + flag.ToString());
				if (flag)
				{
					Debug.Log("Loaded Character Pack DLC (Folder)");
					return true;
				}
			}
			Debug.Log("Character Pack DLC not found");
		}
		return false;
	}

	public bool LoggedOn()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			return !(GalaxyManager.Instance == null) && GalaxyManager.Instance.GalaxyFullyInitialized && GalaxyInstance.User().IsLoggedOn();
		}
		if (!this.gc.usingUWP)
		{
			if (!this.gc.usingGDK)
			{
				try
				{
					return SteamManager.Initialized;
				}
				catch
				{
				}
				return false;
			}
			if (this.gc.gdkFunctions.xboxSdk != null && this.gc.gdkFunctions.xboxSdk.myGamerTag != "" && this.gc.gdkFunctions.xboxSdk.myGamerTag != null)
			{
				return true;
			}
		}
		return false;
	}

	public string GetPersonaName()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				return GalaxyInstance.Friends().GetPersonaName();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("GetPersonaName Error: " + error);
			}
		}
		if (!this.gc.usingUWP)
		{
			if (this.gc.usingGDK)
			{
				if (this.gc.gdkFunctions.xboxSdk != null)
				{
					return this.gc.gdkFunctions.xboxSdk.myGamerTag;
				}
			}
			else if (this.gc.sessionDataBig.usingSteam)
			{
				return SteamFriends.GetPersonaName();
			}
		}
		return "";
	}

	public void CreateLobby(int maxMembers)
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				GalaxyInstance.Matchmaking().CreateLobby(LobbyType.LOBBY_TYPE_PUBLIC, (uint)maxMembers, true, LobbyTopologyType.LOBBY_TOPOLOGY_TYPE_STAR);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogWarning("CreateLobby Error: " + error);
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, maxMembers);
		}
	}

	public void SetLobbyData(ulong id, string key, string val)
	{
		if (this.gc.usingGalaxy)
		{
			if (id != 0UL)
			{
				try
				{
					GalaxyInstance.Matchmaking().SetLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id), key, val);
				}
				catch (GalaxyInstance.Error error)
				{
					Debug.LogError(string.Concat(new object[] { "SetLobbyData Error: ", id, " - ", key, " - ", val, " - ", error }));
				}
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.SetLobbyData((CSteamID)id, key, val);
		}
	}

	public string GetLobbyData(ulong id, string key)
	{
		if (this.gc.usingGalaxy && !this.gc.usingUWP && !this.gc.usingUWPFake && !this.gc.usingUNetMatchmaking)
		{
			try
			{
				return GalaxyInstance.Matchmaking().GetLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id), key);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "GetLobbyData Error: ", id, " - ", key, " - ", error }));
			}
			return "";
		}
		if (this.gc.sessionDataBig.usingSteam && !this.gc.usingGDK)
		{
			try
			{
				return SteamMatchmaking.GetLobbyData((CSteamID)id, key);
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "GetLobbyData Error 2: ", id, " - ", key }));
			}
		}
		return "";
	}

	public ulong GetLobbyByIndex(int indexNum)
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				return GalaxyInstance.Matchmaking().GetLobbyByIndex((uint)indexNum).GetRealID();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "GetLobbyDataByIndex Error: ", indexNum, " - ", error }));
			}
			return 0UL;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamMatchmaking.GetLobbyByIndex(indexNum).m_SteamID;
		}
		return 0UL;
	}

	public ulong RequestLobbyData(ulong id)
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				GalaxyInstance.Matchmaking().RequestLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id));
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "RequestLobbyData Error: ", id, " - ", error }));
			}
			return 0UL;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.RequestLobbyData((CSteamID)id);
		}
		return 0UL;
	}

	public void LeaveLobby(ulong id)
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				GalaxyInstance.Matchmaking().LeaveLobby(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id));
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "LeaveLobby Error: ", id, " - ", error }));
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.LeaveLobby((CSteamID)id);
		}
	}

	public void AddRequestLobbyListStringFilter(string key, string val)
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				this.lobbyListKeyFilter = key;
				this.lobbyListValueFilter = val;
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "AddRequestLobbyListStringFilter Error: ", key, " - ", val, " - ", error }));
			}
			return;
		}
	}

	public void RequestLobbyList()
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				GalaxyInstance.Matchmaking().AddRequestLobbyListResultCountFilter(250U);
				if (this.lobbyListKeyFilter != "" && this.lobbyListKeyFilter != null && this.lobbyListValueFilter != "" && this.lobbyListValueFilter != null)
				{
					GalaxyInstance.Matchmaking().AddRequestLobbyListStringFilter(this.lobbyListKeyFilter, this.lobbyListValueFilter, LobbyComparisonType.LOBBY_COMPARISON_TYPE_EQUAL);
				}
				GalaxyInstance.Matchmaking().RequestLobbyList();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("RequestLobbyList Error: " + error);
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.RequestLobbyList();
		}
	}

	public string GetCurrentGameLanguage()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				return GalaxyInstance.Apps().GetCurrentGameLanguage();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("GetCurrentGameLanguage Error: " + error);
			}
			return "";
		}
		if (this.gc.usingUWP || this.gc.usingGDK)
		{
			return "";
		}
		if (!this.gc.consoleVersion)
		{
			return SteamApps.GetCurrentGameLanguage();
		}
		return "";
	}

	public ulong GetID()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				return GalaxyInstance.User().GetGalaxyID().GetRealID();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("GetID Error: " + error);
			}
			return 0UL;
		}
		if (!this.gc.usingUWP)
		{
			if (this.gc.usingGDK)
			{
				try
				{
					return this.gc.gdkFunctions.GetUserID();
				}
				catch
				{
					Debug.LogError("Failed to GetID 2");
					goto IL_00A8;
				}
			}
			if (this.gc.sessionDataBig.usingSteam)
			{
				try
				{
					return SteamUser.GetSteamID().m_SteamID;
				}
				catch
				{
					Debug.LogError("Failed to GetID 3");
				}
			}
		}
		IL_00A8:
		return 0UL;
	}

	public void SetAchievement(string achievementName)
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				GalaxyInstance.Stats().SetAchievement(achievementName);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "Error: Failed to set achievement - ", achievementName, " - ", error }));
			}
			return;
		}
		if (!this.gc.usingUWP)
		{
			if (this.gc.usingGDK)
			{
				this.gc.gdkFunctions.SetAchievement(achievementName);
				return;
			}
			if (this.gc.sessionDataBig.usingSteam)
			{
				SteamUserStats.SetAchievement(achievementName);
			}
		}
	}

	public void ClearAchievement(string achievementName)
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				GalaxyInstance.Stats().ClearAchievement(achievementName);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "Error: Failed to clear achievement - ", achievementName, " - ", error }));
			}
			return;
		}
		if (!this.gc.usingUWP && !this.gc.usingGDK && this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.ClearAchievement(achievementName);
		}
	}

	public void StoreStats()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				GalaxyInstance.Stats().StoreStatsAndAchievements();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("Error: Failed to store stats - " + error);
			}
			return;
		}
		if (!this.gc.usingUWP && !this.gc.usingGDK && this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.StoreStats();
		}
	}

	public void RequestUserStatsAndAchievements()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				GalaxyInstance.Stats().RequestUserStatsAndAchievements();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("RequestUserStatsAndAchievements Error: " + error);
			}
		}
	}

	public int GetPingWith(ulong id)
	{
		int num = -1;
		try
		{
			num = GalaxyInstance.Networking().GetPingWith(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id));
		}
		catch (GalaxyInstance.Error error)
		{
			Debug.LogError("GetPingWith Error: " + error);
		}
		return num;
	}

	public void ShowOverlayInviteDialog()
	{
		try
		{
			string text = "lobby_" + this.gc.networkManagerB.myLobby.ToString();
			GalaxyInstance.Friends().ShowOverlayInviteDialog(text);
		}
		catch (GalaxyInstance.Error error)
		{
			Debug.LogError("ShowOverlayInviteDialog Error: " + error);
		}
	}

	public void CloudSave(string absoluteInputPath)
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			if (!File.Exists(absoluteInputPath))
			{
				Debug.Log("File " + absoluteInputPath + " does not exist");
				return;
			}
			string fileName = Path.GetFileName(absoluteInputPath);
			byte[] array = File.ReadAllBytes(absoluteInputPath);
			try
			{
				Debug.Log("Writing file " + absoluteInputPath + " to local storage.");
				GalaxyInstance.Storage().FileWrite(fileName, array, (uint)array.Length);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogWarning(string.Concat(new object[] { "Could not write file ", absoluteInputPath, " to local storage for reason: ", error }));
			}
		}
	}

	public void OnEnable()
	{
		if (!this.gc.usingUWP && !this.gc.usingGDK)
		{
			this.Callback_ItemInstalled = Callback<ItemInstalled_t>.Create(new Callback<ItemInstalled_t>.DispatchDelegate(this.OnItemInstalled));
			this.Callresult_createItemResult = CallResult<CreateItemResult_t>.Create(new CallResult<CreateItemResult_t>.APIDispatchDelegate(this.OnCreateItemResult));
			this.Callresult_submitItemUpdateResult = CallResult<SubmitItemUpdateResult_t>.Create(new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(this.OnSubmitItemUpdateResult));
		}
	}

	public void CreateItem()
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam)
		{
			if (!this.startedWorkshopHandlers)
			{
				this.startedWorkshopHandlers = true;
			}
			AppId_t appId_t = default(AppId_t);
			appId_t.m_AppId = 512900U;
			Debug.LogError("CREATEITEM");
			SteamAPICall_t steamAPICall_t = SteamUGC.CreateItem(appId_t, EWorkshopFileType.k_EWorkshopFileTypeFirst);
			this.Callresult_createItemResult.Set(steamAPICall_t, null);
			return;
		}
		if (this.gc.levelEditing)
		{
			this.gc.levelEditor.WorkshopFail("NotLoggedIntoSteam");
			return;
		}
		this.gc.mainGUI.characterCreationScript.WorkshopFail("NotLoggedIntoSteam");
	}

	private void OnCreateItemResult(CreateItemResult_t result, bool bIOFailure)
	{
		if (result.m_eResult == EResult.k_EResultOK)
		{
			Debug.LogError("Item created -- SUCCESS!");
			this.myFileId = result.m_nPublishedFileId;
			if (result.m_bUserNeedsToAcceptWorkshopLegalAgreement)
			{
				Debug.LogError("m_bUserNeedsToAcceptWorkshopLegalAgreement FALSE");
				if (this.gc.levelEditing)
				{
					this.gc.levelEditor.WorkshopFail("NeedWorkshopAgreeTos");
					return;
				}
				this.gc.mainGUI.characterCreationScript.WorkshopFail("NeedWorkshopAgreeTos");
				return;
			}
			else
			{
				Debug.LogError("m_bUserNeedsToAcceptWorkshopLegalAgreement TRUE");
				if (this.gc.levelEditing)
				{
					this.gc.levelEditor.curPublishedFileID = this.myFileId;
					if (this.gc.levelEditor.campaignMode)
					{
						this.gc.levelEditor.SaveCampaign(true);
					}
					else if (this.gc.levelEditor.chunkPacksMode)
					{
						this.gc.levelEditor.SaveChunkPack(true);
					}
					this.gc.levelEditor.SubmitWorkshopContent2();
					return;
				}
				this.gc.mainGUI.characterCreationScript.curPublishedFileID = this.myFileId;
				this.gc.mainGUI.characterCreationScript.SaveCharacter();
				this.gc.mainGUI.characterSelectScript.AddCustomCharacter(this.gc.mainGUI.characterCreationScript.slotNumber);
				this.gc.mainGUI.characterCreationScript.SubmitWorkshopContent2();
				return;
			}
		}
		else
		{
			Debug.LogError("Item created -- failure ...");
			if (this.gc.levelEditing)
			{
				this.gc.levelEditor.WorkshopFail("GenericWorkshopFail");
				return;
			}
			this.gc.mainGUI.characterCreationScript.WorkshopFail("GenericWorkshopFail");
			return;
		}
	}

	public void StartItemUpdate()
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam)
		{
			if (this.myFileId != PublishedFileId_t.Invalid)
			{
				this.ugcUpdateHandle = SteamUGC.StartItemUpdate(new AppId_t
				{
					m_AppId = 512900U
				}, this.myFileId);
				if (this.gc.levelEditing)
				{
					this.gc.levelEditor.SubmitWorkshopContent3();
					return;
				}
				this.gc.mainGUI.characterCreationScript.SubmitWorkshopContent3();
				return;
			}
			else
			{
				if (this.gc.levelEditing)
				{
					this.gc.levelEditor.WorkshopFail("GenericWorkshopFail");
					return;
				}
				this.gc.mainGUI.characterCreationScript.WorkshopFail("GenericWorkshopFail");
				return;
			}
		}
		else
		{
			if (this.gc.levelEditing)
			{
				this.gc.levelEditor.WorkshopFail("NotLoggedIntoSteam");
				return;
			}
			this.gc.mainGUI.characterCreationScript.WorkshopFail("NotLoggedIntoSteam");
			return;
		}
	}

	public void SubmitItemUpdate()
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			SteamAPICall_t steamAPICall_t = SteamUGC.SubmitItemUpdate(this.ugcUpdateHandle, "");
			this.Callresult_submitItemUpdateResult.Set(steamAPICall_t, null);
		}
	}

	private void OnSubmitItemUpdateResult(SubmitItemUpdateResult_t result, bool bIOFailure)
	{
		if (result.m_eResult == EResult.k_EResultOK)
		{
			Debug.LogError("Item submitted -- SUCCESS!");
			if (this.gc.levelEditing)
			{
				this.gc.levelEditor.FinishedWorkshopSubmit();
				return;
			}
			this.gc.mainGUI.characterCreationScript.FinishedWorkshopSubmit();
			return;
		}
		else
		{
			Debug.LogError("Item submitted -- failure ...");
			if (this.gc.levelEditing)
			{
				this.gc.levelEditor.WorkshopFail("GenericWorkshopFail");
				return;
			}
			this.gc.mainGUI.characterCreationScript.WorkshopFail("GenericWorkshopFail");
			return;
		}
	}

	public void GetItemUpdateProgress()
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			ulong num = 0UL;
			ulong num2 = 0UL;
			SteamUGC.GetItemUpdateProgress(this.ugcUpdateHandle, out num, out num2);
		}
	}

	public void SetItemTitle(string myTitle)
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			SteamUGC.SetItemTitle(this.ugcUpdateHandle, myTitle);
		}
	}

	public void SetItemDescription(string myDescription)
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			SteamUGC.SetItemDescription(this.ugcUpdateHandle, myDescription);
		}
	}

	public void SetItemUpdateLanguage(string myLanguage)
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			SteamUGC.SetItemUpdateLanguage(this.ugcUpdateHandle, myLanguage);
		}
	}

	public void SetItemTags(string myTag)
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			List<string> list = new List<string>();
			list.Add(myTag);
			SteamUGC.SetItemTags(this.ugcUpdateHandle, list);
		}
	}

	public void SetItemContent(string myFolder)
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			SteamUGC.SetItemContent(this.ugcUpdateHandle, myFolder);
		}
	}

	public void SetItemPreview(string myPreviewFile)
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			SteamUGC.SetItemPreview(this.ugcUpdateHandle, myPreviewFile);
		}
	}

	public void SetItemPreviewVideo(string myPreviewVideo)
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam && this.myFileId != PublishedFileId_t.Invalid && this.ugcUpdateHandle.m_UGCUpdateHandle != 0UL)
		{
			SteamUGC.AddItemPreviewVideo(this.ugcUpdateHandle, myPreviewVideo);
		}
	}

	public void OpenWorkshopItemPage()
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam)
		{
			SteamFriends.ActivateGameOverlayToWebPage("steam://url/CommunityFilePage/" + this.myFileId);
		}
	}

	public void CopyWorkshopItems()
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteamReal)
		{
			try
			{
				uint numSubscribedItems = SteamUGC.GetNumSubscribedItems();
				PublishedFileId_t[] array = new PublishedFileId_t[numSubscribedItems];
				SteamUGC.GetSubscribedItems(array, numSubscribedItems);
				Debug.Log("Got Workshop Items: " + numSubscribedItems);
				string text = Application.persistentDataPath;
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP && !this.gc.usingGDK)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				foreach (PublishedFileId_t publishedFileId_t in array)
				{
					Debug.Log(string.Concat(new object[]
					{
						"Workshop File Info: ",
						publishedFileId_t.m_PublishedFileId,
						" - ",
						SteamUGC.GetItemState(publishedFileId_t)
					}));
					ulong num;
					string text2;
					uint num2;
					SteamUGC.GetItemInstallInfo(publishedFileId_t, out num, out text2, 1024U, out num2);
					Debug.Log(string.Concat(new object[] { "Workshop File Info 2: ", num, " - ", text2, " - ", num2 }));
					FileInfo[] files = new DirectoryInfo(text2).GetFiles();
					FileInfo fileInfo = null;
					if (files.Length != 0)
					{
						string text3 = "";
						string text4 = "/CampaignDownloads/";
						foreach (FileInfo fileInfo2 in files)
						{
							if (fileInfo2.Name.Contains(".dat"))
							{
								text3 = fileInfo2.Name;
								BinaryFormatter binaryFormatter = new BinaryFormatter();
								FileStream fileStream = fileInfo2.OpenRead();
								try
								{
									CampaignData campaignData = (CampaignData)binaryFormatter.Deserialize(fileStream);
								}
								catch
								{
									try
									{
										fileStream = fileInfo2.OpenRead();
										text4 = "/ChunkPackDownloads/";
										try
										{
											ChunkPackData chunkPackData = (ChunkPackData)binaryFormatter.Deserialize(fileStream);
										}
										catch
										{
											fileStream = fileInfo2.OpenRead();
											text4 = "/CloudData/Characters/";
											SaveCharacterData saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
										}
									}
									catch
									{
										text4 = "";
									}
								}
								fileInfo = fileInfo2;
								fileStream.Close();
								break;
							}
						}
						if (text4 == "")
						{
							Debug.LogError("Couldn't figure out file type");
						}
						else if (text3 == "")
						{
							Debug.LogError("Couldn't find .dat file");
						}
						else
						{
							text3 = fileInfo.Name.Replace(".dat", "");
							if (!Directory.Exists(text + text4))
							{
								Directory.CreateDirectory(text + text4);
							}
							string text5 = text + text4 + text3 + "/";
							if (!Directory.Exists(text5))
							{
								Directory.CreateDirectory(text5);
							}
							foreach (FileInfo fileInfo3 in files)
							{
								bool flag = false;
								try
								{
									flag = File.GetLastWriteTime(text2 + "/" + fileInfo3.Name) == File.GetLastWriteTime(text5 + fileInfo3.Name);
								}
								catch
								{
								}
								if (!flag)
								{
									File.Copy(text2 + "/" + fileInfo3.Name, text5 + fileInfo3.Name, true);
									Debug.Log(string.Concat(new string[] { "Copied ", text2, "/", fileInfo3.Name, " to ", text5, fileInfo3.Name }));
									Debug.Log(File.GetLastWriteTime(text2 + "/" + fileInfo3.Name) + " - " + File.GetLastWriteTime(text5 + fileInfo3.Name));
								}
								else
								{
									Debug.Log(string.Concat(new string[] { "Files Match: ", text2, "/", fileInfo3.Name, " and ", text5, fileInfo3.Name }));
								}
							}
						}
					}
				}
				this.gc.sessionDataBig.copiedWorkshopItems = true;
			}
			catch
			{
				Debug.LogError("Error: Couldn't Copy Workshop Items");
			}
		}
	}

	private void OnItemInstalled(ItemInstalled_t pCallback)
	{
		Debug.Log(string.Concat(new object[] { "OnItemInstalled: ", pCallback.m_unAppID, " - ", pCallback.m_nPublishedFileId }));
	}
}
