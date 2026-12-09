using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XGamingRuntime;

namespace Microsoft.Xbox
{
	public class Gdk : MonoBehaviour
	{
		[Header("You can find the value of the scid in your MicrosoftGame.config")]
		public string scid;

		public Text gamertagLabel;

		public bool signInOnStart = true;

		private static Gdk _xboxHelpers;

		private static bool _initialized;

		private static Dictionary<int, string> _hresultToFriendlyErrorLookup;

		private XStoreContext _storeContext;

		private XUserHandle _userHandle;

		private XblContextHandle _xblContextHandle;

		private XGameSaveWrapper _gameSaveHelper;

		private List<XStoreProduct> _associatedProducts;

		private GetAssociatedProductsCallback _queryAssociatedProductsCallback;

		private bool _pendingGetAssociatedProductsRequest;

		private const XStoreProductKind _addOnProducts = XStoreProductKind.Durable;

		private const int _100PercentAchievementProgress = 100;

		private const string _GameSaveContainerName = "x_game_save_default_container";

		private const string _GameSaveBlobName = "x_game_save_default_blob";

		private const int _MaxAssociatedProductsToRetrieve = 25;

		public static Gdk Helpers
		{
			get
			{
				if (Gdk._xboxHelpers == null)
				{
					Gdk[] array = global::UnityEngine.Object.FindObjectsOfType<Gdk>();
					if (array.Length != 0)
					{
						Gdk._xboxHelpers = array[0];
						Gdk._xboxHelpers._Initialize();
					}
					else
					{
						Gdk._LogError("Error: Could not find Xbox prefab. Make sure you have added the Xbox prefab to your scene.");
					}
				}
				return Gdk._xboxHelpers;
			}
		}

		public event Gdk.OnGameSaveLoadedHandler OnGameSaveLoaded;

		public event Gdk.OnErrorHandler OnError;

		private void Start()
		{
			this._Initialize();
		}

		private void _Initialize()
		{
			if (Gdk._initialized)
			{
				return;
			}
			Gdk._initialized = true;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			if (!Gdk.Succeeded(SDK.XGameRuntimeInitialize(), "Initialize gaming runtime"))
			{
				return;
			}
			if (Gdk.Succeeded(SDK.XStoreCreateContext(out this._storeContext), "Create store context"))
			{
				SDK.XStoreQueryGameAndDlcPackageUpdatesAsync(this._storeContext, new SDK.XStoreQueryGameAndDlcPackageUpdatesCompleted(this.HandleQueryForUpdatesComplete));
			}
			this._gameSaveHelper = new XGameSaveWrapper();
			Gdk._hresultToFriendlyErrorLookup = new Dictionary<int, string>();
			this.InitializeHresultToFriendlyErrorLookup();
			if (this.signInOnStart)
			{
				this.SignIn();
			}
		}

		private void InitializeHresultToFriendlyErrorLookup()
		{
			Gdk._hresultToFriendlyErrorLookup.Add(-2143330041, "IAP_UNEXPECTED: Does the player you are signed in as have a license for the game? You can get one by downloading your game from the store and purchasing it first. If you can't find your game in the store, have you published it in Partner Center?");
		}

		public void SignIn()
		{
			this.SignInImpl();
		}

		public void Save(byte[] data)
		{
			this._gameSaveHelper.Save("x_game_save_default_container", "x_game_save_default_blob", data, new XGameSaveWrapper.SaveCallback(this.GameSaveSaveCompleted));
		}

		public void LoadSaveData()
		{
			this._gameSaveHelper.Load("x_game_save_default_container", "x_game_save_default_blob", new XGameSaveWrapper.LoadCallback(this.GameSaveLoadCompleted));
		}

		public void UnlockAchievement(string achievementId)
		{
			this.UnlockAchievementImpl(achievementId);
		}

		private void SignInImpl()
		{
			SDK.XUserAddAsync(XUserAddOptions.AddDefaultUserAllowingUI, new XUserAddCompleted(this.AddUserComplete));
		}

		private void AddUserComplete(int hresult, XUserHandle userHandle)
		{
			if (!Gdk.Succeeded(hresult, "Sign in."))
			{
				return;
			}
			this._userHandle = userHandle;
			this.CompletePostSignInInitialization();
		}

		private void CompletePostSignInInitialization()
		{
			string empty = string.Empty;
			if (this.gamertagLabel != null && Gdk.Succeeded(SDK.XUserGetGamertag(this._userHandle, XUserGamertagComponent.UniqueModern, out empty), "Get gamertag."))
			{
				this.gamertagLabel.text = empty;
			}
			Gdk.Succeeded(SDK.XBL.XblInitialize(this.scid), "Initialize Xbox Live");
			Gdk.Succeeded(SDK.XBL.XblContextCreateHandle(this._userHandle, out this._xblContextHandle), "Create Xbox Live context");
			this.InitializeGameSaves();
		}

		private void InitializeGameSaves()
		{
			this._gameSaveHelper.InitializeAsync(this._userHandle, this.scid, new XGameSaveWrapper.InitializeCallback(this.XGameSaveInitializeCompleted));
		}

		private void XGameSaveInitializeCompleted(int hresult)
		{
			Gdk.Succeeded(hresult, "Initialize game save provider");
		}

		private void GameSaveSaveCompleted(int hresult)
		{
			Gdk.Succeeded(hresult, "Game save submit update complete");
		}

		private void GameSaveLoadCompleted(int hresult, byte[] savedData)
		{
			if (!Gdk.Succeeded(hresult, "Loaded Blob"))
			{
				return;
			}
			if (Gdk.Helpers.OnGameSaveLoaded != null)
			{
				Gdk.Helpers.OnGameSaveLoaded(Gdk.Helpers, new GameSaveLoadedArgs(savedData));
			}
		}

		private void UnlockAchievementImpl(string achievementId)
		{
			ulong num;
			if (!Gdk.Succeeded(SDK.XUserGetId(this._userHandle, out num), "Get Xbox user ID"))
			{
				return;
			}
			SDK.XBL.XblAchievementsUpdateAchievementAsync(this._xblContextHandle, num, achievementId, 100U, new SDK.XBL.XblAchievementsUpdateAchievementResult(this.UnlockAchievementComplete));
		}

		private void UnlockAchievementComplete(int hresult)
		{
			Gdk.Succeeded(hresult, "Unlock achievement");
		}

		private void ProcessAssociatedProductsResults(int hresult, XStoreQueryResult result)
		{
			if (Gdk.Succeeded(hresult, "GetAssociatedProductsAsync callback"))
			{
				this._associatedProducts.AddRange(result.PageItems);
				if (result.HasMorePages)
				{
					SDK.XStoreQueryAssociatedProductsAsync(this._storeContext, XStoreProductKind.Durable, 25U, new XStoreQueryComplete(this.ProcessAssociatedProductsResults));
					return;
				}
				if (this._queryAssociatedProductsCallback != null)
				{
					this._queryAssociatedProductsCallback(hresult, this._associatedProducts);
					return;
				}
			}
			else if (this._queryAssociatedProductsCallback != null)
			{
				this._queryAssociatedProductsCallback(hresult, this._associatedProducts);
			}
		}

		public void GetAssociatedProductsAsync(GetAssociatedProductsCallback callback)
		{
			if (callback == null)
			{
				Gdk._LogError("Callback cannot be null.");
			}
			this._associatedProducts = new List<XStoreProduct>();
			this._queryAssociatedProductsCallback = callback;
			SDK.XStoreCreateContext(out this._storeContext);
			SDK.XStoreQueryAssociatedProductsAsync(this._storeContext, XStoreProductKind.Durable, 25U, new XStoreQueryComplete(this.ProcessAssociatedProductsResults));
		}

		public void ShowPurchaseUIAsync(XStoreProduct storeProduct, ShowPurchaseUICallback callback)
		{
			SDK.XStoreShowPurchaseUIAsync(this._storeContext, storeProduct.StoreId, null, null, delegate(int hresult)
			{
				callback(hresult, storeProduct);
			});
		}

		private void HandleQueryForUpdatesComplete(int hresult, XStorePackageUpdate[] packageUpdates)
		{
			List<string> list = new List<string>();
			if (hresult >= 0 && packageUpdates != null && packageUpdates.Length != 0)
			{
				foreach (XStorePackageUpdate xstorePackageUpdate in packageUpdates)
				{
					list.Add(xstorePackageUpdate.PackageIdentifier);
				}
				SDK.XStoreDownloadAndInstallPackageUpdatesAsync(this._storeContext, list.ToArray(), new SDK.XStoreDownloadAndInstallPackageUpdatesCompleted(this.DownloadFinishedCallback));
			}
		}

		private void DownloadFinishedCallback(int hresult)
		{
			Gdk.Succeeded(hresult, "DownloadAndInstallPackageUpdates callback");
		}

		private void Update()
		{
			SDK.XTaskQueueDispatch(0U);
		}

		protected static bool Succeeded(int hresult, string operationFriendlyName)
		{
			bool flag = false;
			if (HR.SUCCEEDED(hresult))
			{
				flag = true;
			}
			else
			{
				string text = hresult.ToString("X8");
				string text2 = string.Empty;
				if (Gdk._hresultToFriendlyErrorLookup.ContainsKey(hresult))
				{
					text2 = Gdk._hresultToFriendlyErrorLookup[hresult];
				}
				else
				{
					text2 = operationFriendlyName + " failed.";
				}
				Gdk._LogError(string.Format("{0} Error code: hr=0x{1}", text2, text));
				if (Gdk.Helpers.OnError != null)
				{
					Gdk.Helpers.OnError(Gdk.Helpers, new ErrorEventArgs(text, text2));
				}
			}
			return flag;
		}

		private static void _LogError(string message)
		{
			Debug.Log(message);
		}

		public delegate void OnGameSaveLoadedHandler(object sender, GameSaveLoadedArgs e);

		public delegate void OnErrorHandler(object sender, ErrorEventArgs e);
	}
}
