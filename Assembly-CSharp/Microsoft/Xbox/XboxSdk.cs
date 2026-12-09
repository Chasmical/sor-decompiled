using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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

		private const string _GAME_SAVE_CONTAINER_NAME = "x_game_save_default_container";

		private const string _GAME_SAVE_BLOB_NAME = "x_game_save_default_blob";

		private int tempResX;

		private int tempResY;

		private bool tempFullScreen;

		private bool tempSetRes;

		public static XboxSdk Helpers
		{
			get
			{
				if (XboxSdk._xboxHelpers == null)
				{
					XboxSdk[] array = Object.FindObjectsOfType<XboxSdk>();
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
			Object.DontDestroyOnLoad(base.gameObject);
		}

		public void SignIn()
		{
		}

		public void Save(byte[] data, string saveFileName, string saveFileContainer)
		{
			Debug.LogError("SAVE: " + saveFileName + " - " + saveFileContainer);
		}

		public void LoadSaveData(string loadFileName, string loadFileContainer)
		{
			Debug.LogError("LOADSAVEDATA: " + loadFileName + " - " + loadFileContainer);
		}

		public void DeleteSaveData(string loadFileContainer)
		{
		}

		public void DeleteIndividualSaveData(string deleteFileName, string deleteFileContainer)
		{
		}

		public void GetContainerInfo(string loadFileContainer)
		{
		}

		public void UnlockAchievement(string achievementId)
		{
		}

		public ulong GetUserID()
		{
			return 0UL;
		}

		public void GetMuteList()
		{
		}

		public void CheckMultiplayerPrivilege(ulong steamID)
		{
		}

		public void CheckCommunicationsPrivilege(ulong steamID)
		{
		}

		public void CheckForDLC()
		{
		}

		private void Update()
		{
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
