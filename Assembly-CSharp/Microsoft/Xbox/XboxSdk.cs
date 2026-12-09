using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using XGamingRuntime;

namespace Microsoft.Xbox
{
	public class XboxSdk : MonoBehaviour
	{
		public bool gameSaveInitialized;

		public string myGamerTag;

		public string curSaveFileContainer;

		[Header("You can find the value of the scid in your MicrosoftGame.config")]
		public string scid;

		public Text gamertagLabel;

		public bool signInOnStart = true;

		private static XboxSdk _xboxHelpers;

		private static bool _initialized;

		private XUserHandle _userHandle;

		private XblContextHandle _xblContextHandle;

		private XGameSaveProviderHandle _gameSaveProviderHandle;

		private XGameSaveContainerHandle _gameSaveContainerHandle1;

		private XGameSaveContainerHandle _gameSaveContainerHandle2;

		private XGameSaveContainerHandle _gameSaveContainerHandle3;

		private XGameSaveContainerHandle _gameSaveContainerHandle4;

		private XGameSaveContainerHandle _gameSaveContainerHandle5;

		private const string _GAME_SAVE_CONTAINER_NAME = "x_game_save_default_container";

		private const string _GAME_SAVE_BLOB_NAME = "x_game_save_default_blob";

		private int tempResX;

		private int tempResY;

		private bool tempFullScreen;

		private bool tempSetRes;

		private XStoreContext storeContext;

		public static XboxSdk Helpers
		{
			get
			{
				if (XboxSdk._xboxHelpers == null)
				{
					XboxSdk[] array = global::UnityEngine.Object.FindObjectsOfType<XboxSdk>();
					if (array.Length != 0)
					{
						XboxSdk._xboxHelpers = array[0];
						XboxSdk._xboxHelpers._Initialize();
					}
					else
					{
						XboxSdk._LogError("Error: Could not find Xbox prefab. Make sure you have added the Xbox prefab to your scene.");
					}
				}
				return XboxSdk._xboxHelpers;
			}
		}

		public event XboxSdk.OnGameSaveLoadedHandler OnGameSaveLoaded;

		public event XboxSdk.OnErrorHandler OnError;

		private void Start()
		{
			base.StartCoroutine(this.InitializeLate());
		}

		private IEnumerator InitializeLate()
		{
			this.tempResX = Screen.currentResolution.width;
			this.tempResY = Screen.currentResolution.height;
			this.tempFullScreen = Screen.fullScreen;
			Debug.Log(string.Concat(new string[]
			{
				"Res: ",
				this.tempResX.ToString(),
				", ",
				this.tempResY.ToString(),
				" - ",
				this.tempFullScreen.ToString()
			}));
			if (this.tempFullScreen)
			{
				this.tempSetRes = true;
				Screen.SetResolution(1366, 768, false);
			}
			yield return new WaitForSeconds(1f);
			this._Initialize();
			yield return null;
			yield break;
		}

		private void _Initialize()
		{
			if (XboxSdk._initialized)
			{
				return;
			}
			XboxSdk._initialized = true;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			if (!XboxSdk.Succeeded(SDK.XGameRuntimeInitialize(), "Initialize baming runtime"))
			{
				return;
			}
			if (this.signInOnStart)
			{
				this.SignIn();
			}
		}

		public void SignIn()
		{
			this.SignInImpl();
		}

		public void Save(byte[] data, string saveFileName, string saveFileContainer)
		{
			Debug.LogError("SAVE: " + saveFileName + " - " + saveFileContainer);
			this.SaveImpl(data, saveFileName, saveFileContainer);
		}

		public void LoadSaveData(string loadFileName, string loadFileContainer)
		{
			Debug.LogError("LOADSAVEDATA: " + loadFileName + " - " + loadFileContainer);
			this.LoadSaveDataImpl(loadFileName, loadFileContainer);
		}

		public void DeleteSaveData(string loadFileContainer)
		{
			this.DeleteContainerImpl(loadFileContainer);
		}

		public void DeleteIndividualSaveData(string deleteFileName, string deleteFileContainer)
		{
			this.DeleteIndividualSaveImpl(deleteFileName, deleteFileContainer);
		}

		public void GetContainerInfo(string loadFileContainer)
		{
			this.GetContainerInfoImpl(loadFileContainer);
		}

		public void UnlockAchievement(string achievementId)
		{
			this.UnlockAchievementImpl(achievementId);
		}

		public ulong GetUserID()
		{
			return this.GetUserIDImpl();
		}

		public void GetMuteList()
		{
			this.GetMuteListImpl();
		}

		public void CheckMultiplayerPrivilege(ulong steamID)
		{
			this.CheckMultiplayerPrivilegeImpl(steamID);
		}

		public void CheckCommunicationsPrivilege(ulong steamID)
		{
			this.CheckCommunicatePrivilegeImpl(steamID);
		}

		public void CheckForDLC()
		{
			this.CheckForDLCImpl();
		}

		public XGameSaveContainerHandle GetGameSaveContainerHandle(string myType)
		{
			if (myType == "LoadTechSettings" || myType == "TechSettings" || myType.Contains("LoadCharacter") || myType.Contains("Ch_") || myType.Contains("RewardConfigs") || myType.Contains("TraitConfigs") || myType.Contains("MutatorConfigs") || myType.Contains("RC_"))
			{
				return this._gameSaveContainerHandle1;
			}
			XGameSaveContainerHandle xgameSaveContainerHandle = null;
			switch (GameController.gameController.sessionDataBig.saveSlot)
			{
			case 0:
				xgameSaveContainerHandle = this._gameSaveContainerHandle1;
				break;
			case 1:
				xgameSaveContainerHandle = this._gameSaveContainerHandle1;
				break;
			case 2:
				xgameSaveContainerHandle = this._gameSaveContainerHandle2;
				break;
			case 3:
				xgameSaveContainerHandle = this._gameSaveContainerHandle3;
				break;
			case 4:
				xgameSaveContainerHandle = this._gameSaveContainerHandle4;
				break;
			case 5:
				xgameSaveContainerHandle = this._gameSaveContainerHandle5;
				break;
			}
			return xgameSaveContainerHandle;
		}

		private void SignInImpl()
		{
			Debug.Log("SignInImpl");
			SDK.XUserAddAsync(XUserAddOptions.AddDefaultUserAllowingUI, new XUserAddCompleted(this.AddUserComplete));
		}

		private void AddUserComplete(int hresult, XUserHandle userHandle)
		{
			if (this.tempSetRes)
			{
				Screen.SetResolution(this.tempResX, this.tempResY, this.tempFullScreen);
			}
			Debug.Log("AddUserComplete " + hresult.ToString() + " - " + ((userHandle != null) ? userHandle.ToString() : null));
			if (!XboxSdk.Succeeded(hresult, "Sign in."))
			{
				return;
			}
			this._userHandle = userHandle;
			this.CompletePostSignInInitialization();
		}

		private void CompletePostSignInInitialization()
		{
			Debug.LogError("CompletePostSignInInitialization");
			string empty = string.Empty;
			if (XboxSdk.Succeeded(SDK.XUserGetGamertag(this._userHandle, XUserGamertagComponent.UniqueModern, out empty), "Get gamertag."))
			{
				this.myGamerTag = empty;
			}
			if (XboxSdk.Succeeded(SDK.XBL.XblInitialize(this.scid), "Initialize Xbox Live"))
			{
				Debug.LogError("Initialized Xbox Live");
			}
			else
			{
				Debug.LogError("Failed to initialized Xbox Live");
			}
			if (XboxSdk.Succeeded(SDK.XBL.XblContextCreateHandle(this._userHandle, out this._xblContextHandle), "Create Xbox Live context"))
			{
				Debug.LogError("Initialized Xbox Live Context");
			}
			else
			{
				Debug.LogError("Failed to initialize Xbox Live Context");
			}
			this.InitializeGameSaves();
		}

		private void InitializeGameSaves()
		{
			Debug.LogError("InitializeGameSaves");
			SDK.XGameSaveInitializeProviderAsync(this._userHandle, this.scid, false, new XGameSaveInitializeProviderCompleted(this.XGameSaveInitializeCompleted));
		}

		private void XGameSaveInitializeCompleted(int hresult, XGameSaveProviderHandle gameSaveProviderHandle)
		{
			Debug.LogError("XGameSaveInitializeCompleted");
			if (!XboxSdk.Succeeded(hresult, "Initialize game save provider"))
			{
				Debug.LogError("SaveInitialize Failed");
				return;
			}
			this.gameSaveInitialized = true;
			this._gameSaveProviderHandle = gameSaveProviderHandle;
			XboxSdk.Succeeded(SDK.XGameSaveCreateContainer(this._gameSaveProviderHandle, "playerSlot_1", out this._gameSaveContainerHandle1), "Create container");
			XboxSdk.Succeeded(SDK.XGameSaveCreateContainer(this._gameSaveProviderHandle, "playerSlot_2", out this._gameSaveContainerHandle2), "Create container");
			XboxSdk.Succeeded(SDK.XGameSaveCreateContainer(this._gameSaveProviderHandle, "playerSlot_3", out this._gameSaveContainerHandle3), "Create container");
			XboxSdk.Succeeded(SDK.XGameSaveCreateContainer(this._gameSaveProviderHandle, "playerSlot_4", out this._gameSaveContainerHandle4), "Create container");
			XboxSdk.Succeeded(SDK.XGameSaveCreateContainer(this._gameSaveProviderHandle, "playerSlot_5", out this._gameSaveContainerHandle5), "Create container");
		}

		private void SaveImpl(byte[] data, string saveFileName, string saveFileContainer)
		{
			Debug.LogError("SaveImpl: " + saveFileName + " - " + saveFileContainer);
			this.curSaveFileContainer = saveFileContainer;
			XGameSaveUpdateHandle xgameSaveUpdateHandle;
			if (!XboxSdk.Succeeded(SDK.XGameSaveCreateUpdate(this.GetGameSaveContainerHandle(saveFileName), saveFileContainer, out xgameSaveUpdateHandle), "Update container"))
			{
				Debug.LogError("Failed Save");
				GameController.gameController.gdkFunctions.savingData = false;
				return;
			}
			if (!XboxSdk.Succeeded(SDK.XGameSaveSubmitBlobWrite(xgameSaveUpdateHandle, saveFileName, data), "Submit blob write"))
			{
				Debug.LogError("Failed Save Blob Write");
				GameController.gameController.gdkFunctions.savingData = false;
				return;
			}
			SDK.XGameSaveSubmitUpdateAsync(xgameSaveUpdateHandle, new XGameSaveSubmitUpdateCompleted(this.GameSaveSubmitUpdateCompleted));
		}

		private void GameSaveSubmitUpdateCompleted(int hresult)
		{
			Debug.LogError("GameSaveSubmitUpdateCompleted: " + hresult.ToString());
			GameController.gameController.gdkFunctions.savingData = false;
			XboxSdk.Succeeded(hresult, "Game save submit update complete");
		}

		private void LoadSaveDataImpl(string loadFileName, string loadFileContainer)
		{
			Debug.LogError("Attempt Load Data: " + loadFileName + " - " + loadFileContainer);
			SDK.XGameSaveReadBlobDataAsync(this.GetGameSaveContainerHandle(loadFileName), new string[] { loadFileName }, new XGameSaveReadBlobDataCompleted(this.GameSaveReadBlobDataCompleted));
		}

		private void DeleteContainerImpl(string loadFileContainer)
		{
			SDK.XGameSaveDeleteContainer(this._gameSaveProviderHandle, loadFileContainer);
			GameController.gameController.unlocks.PostDeleteData();
		}

		private void DeleteIndividualSaveImpl(string deleteFileName, string deleteFileContainer)
		{
			Debug.LogError("DeleteIndividualSaveImpl: " + deleteFileName + " - " + deleteFileContainer);
			this.curSaveFileContainer = deleteFileContainer;
			XGameSaveUpdateHandle xgameSaveUpdateHandle;
			if (!XboxSdk.Succeeded(SDK.XGameSaveCreateUpdate(this._gameSaveContainerHandle1, deleteFileContainer, out xgameSaveUpdateHandle), "Update container"))
			{
				Debug.LogError("Failed Delete Save");
				GameController.gameController.gdkFunctions.deletingData = false;
				return;
			}
			if (!XboxSdk.Succeeded(SDK.XGameSaveSubmitBlobDelete(xgameSaveUpdateHandle, deleteFileName), "Delete Individual Save"))
			{
				Debug.LogError("Failed Delete Save 2");
				GameController.gameController.gdkFunctions.deletingData = false;
				return;
			}
			SDK.XGameSaveSubmitUpdateAsync(xgameSaveUpdateHandle, new XGameSaveSubmitUpdateCompleted(this.DeleteSaveSubmitUpdateCompleted));
		}

		private void DeleteSaveSubmitUpdateCompleted(int hresult)
		{
			Debug.LogError("DeleteSaveSubmitUpdateCompleted: " + hresult.ToString());
			GameController.gameController.gdkFunctions.deletingData = false;
			XboxSdk.Succeeded(hresult, "Delete save submit update complete");
		}

		private void GetContainerInfoImpl(string loadFileContainer)
		{
			XGameSaveBlobInfo[] array;
			SDK.XGameSaveEnumerateBlobInfo(this.GetGameSaveContainerHandle(loadFileContainer), out array);
			Debug.LogError("LOADFILECONTAINER: " + loadFileContainer + " - " + array.Length.ToString());
			for (int i = 0; i < array.Length; i++)
			{
				GameController.gameController.gdkFunctions.fileNames.Add(array[i].Name);
			}
			GameController.gameController.gdkFunctions.gettingContainerInfo = false;
		}

		private void GetPrivilege()
		{
			XUserPrivilegeDenyReason xuserPrivilegeDenyReason = XUserPrivilegeDenyReason.None;
			bool flag;
			SDK.XUserCheckPrivilege(this._userHandle, XUserPrivilegeOptions.None, XUserPrivilege.Multiplayer, out flag, out xuserPrivilegeDenyReason);
			SDK.XUserCheckPrivilege(this._userHandle, XUserPrivilegeOptions.None, XUserPrivilege.Communications, out flag, out xuserPrivilegeDenyReason);
			SDK.XBL.XblPrivacyGetMuteListAsync(this._xblContextHandle, new XblPrivacyGetMuteListCompleted(this.GetMuteListCompleted));
			SDK.XStoreQueryEntitledProductsAsync(new XStoreContext(), XStoreProductKind.Durable, 1U, new XStoreQueryComplete(this.QueryEntitledProductsComplete));
		}

		public ulong GetUserIDImpl()
		{
			ulong num;
			SDK.XUserGetId(this._userHandle, out num);
			return num;
		}

		public bool GetMultiplayerPrivilegeImpl()
		{
			XUserPrivilegeDenyReason xuserPrivilegeDenyReason = XUserPrivilegeDenyReason.None;
			bool flag;
			SDK.XUserCheckPrivilege(this._userHandle, XUserPrivilegeOptions.None, XUserPrivilege.Multiplayer, out flag, out xuserPrivilegeDenyReason);
			return flag;
		}

		public bool HasCommunicationsPrivilegeImpl()
		{
			XUserPrivilegeDenyReason xuserPrivilegeDenyReason = XUserPrivilegeDenyReason.None;
			bool flag;
			SDK.XUserCheckPrivilege(this._userHandle, XUserPrivilegeOptions.None, XUserPrivilege.Communications, out flag, out xuserPrivilegeDenyReason);
			return flag;
		}

		public void GetMuteListImpl()
		{
			Debug.LogError("GetMuteListImpl");
			GameController.gameController.networkManagerB.muteList.Clear();
			SDK.XBL.XblPrivacyGetMuteListAsync(this._xblContextHandle, new XblPrivacyGetMuteListCompleted(this.GetMuteListCompleted));
			SDK.XBL.XblPrivacyGetAvoidListAsync(this._xblContextHandle, new XblPrivacyGetAvoidListCompleted(this.GetBlockListCompleted));
		}

		public void CheckMultiplayerPrivilegeImpl(ulong steamID)
		{
			Debug.LogError("CheckMultiplayerPrivilegeImpl STEAMID: " + steamID.ToString());
			SDK.XBL.XblPrivacyCheckPermissionAsync(this._xblContextHandle, XblPermission.PlayMultiplayer, steamID, new XblPrivacyCheckPermissionCompleted(this.CheckPlayMultiplayerCompleted));
			SDK.XBL.XblPrivacyCheckPermissionAsync(this._xblContextHandle, XblPermission.PlayMultiplayer, 2584878536129841UL, new XblPrivacyCheckPermissionCompleted(this.CheckPlayMultiplayerCompletedMajorNelson));
		}

		public void CheckCommunicatePrivilegeImpl(ulong steamID)
		{
			Debug.LogError("CheckCommunicatePrivilegeImpl STEAMID: " + steamID.ToString());
			GameController.gameController.gdkFunctions.gettingCommunicationsPrivilege = true;
			SDK.XBL.XblPrivacyCheckPermissionAsync(this._xblContextHandle, XblPermission.CommunicateUsingText, steamID, new XblPrivacyCheckPermissionCompleted(this.CheckCommunicateTextCompleted));
		}

		public void CheckForDLCImpl()
		{
			Debug.Log("CheckForDLCImpl");
			SDK.XStoreCreateContext(out this.storeContext);
			SDK.XStoreQueryEntitledProductsAsync(this.storeContext, XStoreProductKind.Consumable | XStoreProductKind.Durable | XStoreProductKind.Game | XStoreProductKind.Pass | XStoreProductKind.UnmanagedConsumable, 1U, new XStoreQueryComplete(this.QueryEntitledProductsComplete));
		}

		private void QueryEntitledProductForCurrentGameComplete(int hresult, XStoreQueryResult result)
		{
			Debug.Log("QueryEntitledProductForCurrentGameComplete " + hresult.ToString() + " - " + ((result != null) ? result.ToString() : null));
			if (result != null)
			{
				Debug.Log("Length: " + result.PageItems.Length.ToString());
				if (result.PageItems.Length != 0)
				{
					Debug.LogError(string.Concat(new string[]
					{
						result.PageItems[0].IsInUserCollection.ToString(),
						" - ",
						result.PageItems[0].Title,
						" - ",
						result.PageItems[0].Description
					}));
					GameController.gameController.dcContent = true;
					GameController.gameController.sessionDataBig.dcContent = true;
				}
			}
		}

		public void GetMuteListCompleted(int hresult, ulong[] xuids)
		{
			Debug.LogError("GetMuteListCompleted: " + hresult.ToString() + " - " + xuids.Length.ToString());
			if (GameController.gameController.gdkFunctions.gettingMuteList == 1)
			{
				GameController.gameController.gdkFunctions.gettingMuteList = 2;
			}
			else if (GameController.gameController.gdkFunctions.gettingMuteList == 2)
			{
				GameController.gameController.gdkFunctions.gettingMuteList = 0;
			}
			for (int i = 0; i < xuids.Length; i++)
			{
				GameController.gameController.networkManagerB.muteList.Add(xuids[i]);
				Debug.LogError("Muted: " + xuids[i].ToString());
			}
		}

		public void GetBlockListCompleted(int hresult, ulong[] xuids)
		{
			Debug.LogError("GetBlockListCompleted: " + hresult.ToString() + " - " + xuids.Length.ToString());
			if (GameController.gameController.gdkFunctions.gettingMuteList == 1)
			{
				GameController.gameController.gdkFunctions.gettingMuteList = 2;
			}
			else if (GameController.gameController.gdkFunctions.gettingMuteList == 2)
			{
				GameController.gameController.gdkFunctions.gettingMuteList = 0;
			}
			for (int i = 0; i < xuids.Length; i++)
			{
				GameController.gameController.networkManagerB.muteList.Add(xuids[i]);
				Debug.LogError("Muted2: " + xuids[i].ToString());
			}
		}

		public void CheckPlayMultiplayerCompleted(int hresult, XblPermissionCheckResult result)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"CheckPlayMultiplayerCompleted: ",
				hresult.ToString(),
				" - ",
				result.IsAllowed.ToString(),
				" - ",
				result.TargetXuid.ToString(),
				" - ",
				result.TargetUserType.ToString()
			}));
			if (GameController.gameController.gdkFunctions.gettingMultiplayerPrivilege == 1)
			{
				GameController.gameController.gdkFunctions.gettingMultiplayerPrivilege = 2;
			}
			else if (GameController.gameController.gdkFunctions.gettingMultiplayerPrivilege == 2)
			{
				GameController.gameController.gdkFunctions.gettingMultiplayerPrivilege = 0;
			}
			GameController.gameController.gdkFunctions.hasMultiplayerPrivilege = true;
			for (int i = 0; i < result.Reasons.Length; i++)
			{
				Debug.LogError("Reason: " + result.Reasons[i].Reason.ToString());
				if (result.Reasons[i].Reason.ToString() != "Unknown")
				{
					GameController.gameController.gdkFunctions.hasMultiplayerPrivilege = false;
				}
			}
		}

		public void CheckPlayMultiplayerCompletedMajorNelson(int hresult, XblPermissionCheckResult result)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"CheckPlayMultiplayerCompleted: ",
				hresult.ToString(),
				" - ",
				result.IsAllowed.ToString(),
				" - ",
				result.TargetXuid.ToString(),
				" - ",
				result.TargetUserType.ToString()
			}));
			if (GameController.gameController.gdkFunctions.gettingMultiplayerPrivilege == 1)
			{
				GameController.gameController.gdkFunctions.gettingMultiplayerPrivilege = 2;
			}
			else if (GameController.gameController.gdkFunctions.gettingMultiplayerPrivilege == 2)
			{
				GameController.gameController.gdkFunctions.gettingMultiplayerPrivilege = 0;
			}
			GameController.gameController.gdkFunctions.hasMultiplayerPrivilegeMajorNelson = true;
			for (int i = 0; i < result.Reasons.Length; i++)
			{
				Debug.LogError("Reason: " + result.Reasons[i].Reason.ToString());
				if (result.Reasons[i].Reason.ToString() != "Unknown")
				{
					GameController.gameController.gdkFunctions.hasMultiplayerPrivilegeMajorNelson = false;
				}
			}
		}

		public void CheckCommunicateTextCompleted(int hresult, XblPermissionCheckResult result)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"CheckCommunicateTextCompleted: ",
				hresult.ToString(),
				" - ",
				result.IsAllowed.ToString(),
				" - ",
				result.TargetXuid.ToString(),
				" - ",
				result.TargetUserType.ToString()
			}));
			GameController.gameController.gdkFunctions.hasCommunicationsPrivilege = true;
			for (int i = 0; i < result.Reasons.Length; i++)
			{
				Debug.LogError("Reason: " + result.Reasons[i].Reason.ToString());
				GameController.gameController.gdkFunctions.hasCommunicationsPrivilege = false;
			}
			GameController.gameController.gdkFunctions.gettingCommunicationsPrivilege = false;
		}

		private void QueryEntitledProductsComplete(int hresult, XStoreQueryResult result)
		{
			Debug.Log("QueryEntitledProductsComplete " + hresult.ToString() + " - " + ((result != null) ? result.ToString() : null));
			if (result != null)
			{
				Debug.Log("Length: " + result.PageItems.Length.ToString());
				if (result.PageItems.Length != 0)
				{
					Debug.Log("Found DLC: " + result.PageItems[0].Title);
					GameController.gameController.dcContent = true;
					GameController.gameController.sessionDataBig.dcContent = true;
				}
			}
			GameController.gameController.gdkFunctions.checkingForDLC = false;
		}

		private void QueryAddOnLicensesComplete(int hresult, XStoreAddonLicense[] licenses)
		{
			Debug.Log("QueryAddOnLicensesComplete " + hresult.ToString() + " - " + licenses.Length.ToString());
			if (licenses.Length != 0)
			{
				string[] array = new string[8];
				array[0] = "Found DLC: ";
				int num = 1;
				XStoreAddonLicense xstoreAddonLicense = licenses[0];
				array[num] = ((xstoreAddonLicense != null) ? xstoreAddonLicense.ToString() : null);
				array[2] = " - ";
				array[3] = licenses[0].ToString();
				array[4] = " - ";
				array[5] = licenses[0].IsActive.ToString();
				array[6] = " - ";
				array[7] = licenses[0].SkuStoreId;
				Debug.Log(string.Concat(array));
				GameController.gameController.dcContent = true;
				GameController.gameController.sessionDataBig.dcContent = true;
			}
			GameController.gameController.gdkFunctions.checkingForDLC = false;
		}

		private void GameSaveReadBlobDataCompleted(int hresult, XGameSaveBlob[] blobs)
		{
			Debug.LogError("GameSaveReadBlobDataCompleted: " + GameController.gameController.gdkFunctions.curLoadFileName);
			if (!XboxSdk.Succeeded(hresult, "Read Blob"))
			{
				GameController.gameController.gdkFunctions.OnGameSaveLoadFailed();
				return;
			}
			byte[] array = null;
			int num = 0;
			if (num < blobs.Length)
			{
				array = blobs[num].Data;
			}
			if (XboxSdk.Helpers.OnGameSaveLoaded != null)
			{
				XboxSdk.Helpers.OnGameSaveLoaded(XboxSdk.Helpers, array);
			}
		}

		private void UnlockAchievementImpl(string achievementId)
		{
			ulong num;
			if (!XboxSdk.Succeeded(SDK.XUserGetId(this._userHandle, out num), "Get Xbox user ID"))
			{
				return;
			}
			SDK.XBL.XblAchievementsUpdateAchievementAsync(this._xblContextHandle, num, achievementId, 100U, new SDK.XBL.XblAchievementsUpdateAchievementResult(this.UnlockAchievementComplete));
		}

		private void UnlockAchievementComplete(int hresult)
		{
			XboxSdk.Succeeded(hresult, "Unlock achievement");
		}

		private void Update()
		{
			SDK.XTaskQueueDispatch(0U);
		}

		protected static bool Succeeded(int hresult, string operationFriendlyName)
		{
			bool flag = false;
			if (hresult >= 0)
			{
				flag = true;
			}
			else
			{
				string text = hresult.ToString("X8");
				string text2 = operationFriendlyName + " failed.";
				XboxSdk._LogError(string.Format("{0} Error code: hr=0x{1}", text2, text));
				if (XboxSdk.Helpers.OnError != null)
				{
					XboxSdk.Helpers.OnError(XboxSdk.Helpers, text, text2);
				}
			}
			return flag;
		}

		private static void _LogError(string message)
		{
			Debug.Log(message);
		}

		public delegate void OnGameSaveLoadedHandler(object sender, byte[] data);

		public delegate void OnErrorHandler(object sender, string errorCode, string errorMessage);

		private class GameSaves
		{
		}
	}
}
