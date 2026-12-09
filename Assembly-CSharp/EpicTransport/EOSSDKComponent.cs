using System;
using Epic.OnlineServices;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Logging;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;
using UnityEngine;

namespace EpicTransport
{
	[DefaultExecutionOrder(-32000)]
	public class EOSSDKComponent : MonoBehaviour
	{
		[SerializeField]
		private EosApiKey apiKeys;

		[Header("User Login")]
		public bool authInterfaceLogin;

		public LoginCredentialType authInterfaceCredentialType = LoginCredentialType.AccountPortal;

		public uint devAuthToolPort = 7878U;

		public string devAuthToolCredentialName = "";

		public ExternalCredentialType connectInterfaceCredentialType = ExternalCredentialType.DeviceidAccessToken;

		public string deviceModel = "PC Windows 64bit";

		[SerializeField]
		private string displayName = "User";

		[Header("Misc")]
		public LogLevel epicLoggerLevel = LogLevel.Error;

		[SerializeField]
		private bool collectPlayerMetrics = true;

		public bool checkForEpicLauncherAndRestart;

		public bool delayedInitialization;

		public float platformTickIntervalInSeconds;

		private float platformTickTimer;

		public uint tickBudgetInMilliseconds;

		private ulong authExpirationHandle;

		private string authInterfaceLoginCredentialId;

		private string authInterfaceCredentialToken;

		private string connectInterfaceCredentialToken;

		private PlatformInterface EOS;

		protected EpicAccountId localUserAccountId;

		protected string localUserAccountIdString;

		protected ProductUserId localUserProductId;

		protected string localUserProductIdString;

		protected bool initialized;

		protected bool isConnecting;

		protected static EOSSDKComponent instance;

		public static string DisplayName
		{
			get
			{
				return EOSSDKComponent.Instance.displayName;
			}
			set
			{
				EOSSDKComponent.Instance.displayName = value;
			}
		}

		public static bool CollectPlayerMetrics
		{
			get
			{
				return EOSSDKComponent.Instance.collectPlayerMetrics;
			}
		}

		public static void SetAuthInterfaceLoginCredentialId(string credentialId)
		{
			EOSSDKComponent.Instance.authInterfaceLoginCredentialId = credentialId;
		}

		public static void SetAuthInterfaceCredentialToken(string credentialToken)
		{
			EOSSDKComponent.Instance.authInterfaceCredentialToken = credentialToken;
		}

		public static void SetConnectInterfaceCredentialToken(string credentialToken)
		{
			EOSSDKComponent.Instance.connectInterfaceCredentialToken = credentialToken;
		}

		public static AchievementsInterface GetAchievementsInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetAchievementsInterface();
		}

		public static AuthInterface GetAuthInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetAuthInterface();
		}

		public static ConnectInterface GetConnectInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetConnectInterface();
		}

		public static EcomInterface GetEcomInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetEcomInterface();
		}

		public static FriendsInterface GetFriendsInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetFriendsInterface();
		}

		public static LeaderboardsInterface GetLeaderboardsInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetLeaderboardsInterface();
		}

		public static LobbyInterface GetLobbyInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetLobbyInterface();
		}

		public static MetricsInterface GetMetricsInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetMetricsInterface();
		}

		public static ModsInterface GetModsInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetModsInterface();
		}

		public static P2PInterface GetP2PInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetP2PInterface();
		}

		public static PlayerDataStorageInterface GetPlayerDataStorageInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetPlayerDataStorageInterface();
		}

		public static PresenceInterface GetPresenceInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetPresenceInterface();
		}

		public static SessionsInterface GetSessionsInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetSessionsInterface();
		}

		public static TitleStorageInterface GetTitleStorageInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetTitleStorageInterface();
		}

		public static UIInterface GetUIInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetUIInterface();
		}

		public static UserInfoInterface GetUserInfoInterface()
		{
			return EOSSDKComponent.Instance.EOS.GetUserInfoInterface();
		}

		public static EpicAccountId LocalUserAccountId
		{
			get
			{
				return EOSSDKComponent.Instance.localUserAccountId;
			}
		}

		public static string LocalUserAccountIdString
		{
			get
			{
				return EOSSDKComponent.Instance.localUserAccountIdString;
			}
		}

		public static ProductUserId LocalUserProductId
		{
			get
			{
				return EOSSDKComponent.Instance.localUserProductId;
			}
		}

		public static string LocalUserProductIdString
		{
			get
			{
				return EOSSDKComponent.Instance.localUserProductIdString;
			}
		}

		public static bool Initialized
		{
			get
			{
				return EOSSDKComponent.Instance.initialized;
			}
		}

		public static bool IsConnecting
		{
			get
			{
				return EOSSDKComponent.Instance.isConnecting;
			}
		}

		public static void ResetConnection()
		{
			EOSSDKComponent.Instance.isConnecting = false;
			EOSSDKComponent.Instance.initialized = false;
		}

		public static EOSSDKComponent Instance
		{
			get
			{
				if (EOSSDKComponent.instance == null)
				{
					return new GameObject("EOSSDKComponent").AddComponent<EOSSDKComponent>();
				}
				return EOSSDKComponent.instance;
			}
		}

		public static void Tick()
		{
			EOSSDKComponent.instance.platformTickTimer -= Time.deltaTime;
			EOSSDKComponent.instance.EOS.Tick();
		}

		private void Awake()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				AndroidJavaObject @static = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
				new AndroidJavaClass("com.epicgames.mobile.eossdk.LibraryLoader").CallStatic("load", Array.Empty<object>());
				new AndroidJavaClass("com.epicgames.mobile.eossdk.EOSSDK").CallStatic("init", new object[] { @static });
			}
			if (EOSSDKComponent.instance != null)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			EOSSDKComponent.instance = this;
			Object.DontDestroyOnLoad(EOSSDKComponent.instance);
			if (!this.delayedInitialization)
			{
				EOSSDKComponent.Initialize();
			}
		}

		protected void InitializeImplementation()
		{
			this.isConnecting = true;
			InitializeOptions initializeOptions = new InitializeOptions
			{
				ProductName = this.apiKeys.epicProductName,
				ProductVersion = this.apiKeys.epicProductVersion
			};
			Result result = PlatformInterface.Initialize(ref initializeOptions);
			bool flag = Application.isEditor && result == Result.AlreadyConfigured;
			if (result != Result.Success && !flag)
			{
				throw new Exception("Failed to initialize platform: " + result.ToString());
			}
			LoggingInterface.SetLogLevel(LogCategory.AllCategories, this.epicLoggerLevel);
			LoggingInterface.SetCallback(delegate(ref LogMessage message)
			{
				if (message.Message == "DeviceId access credentials already exist for the current user profile on the local device.")
				{
					return;
				}
				Logger.EpicDebugLog(message);
			});
			Options options = new Options
			{
				ProductId = this.apiKeys.epicProductId,
				SandboxId = this.apiKeys.epicSandboxId,
				DeploymentId = this.apiKeys.epicDeploymentId,
				ClientCredentials = new ClientCredentials
				{
					ClientId = this.apiKeys.epicClientId,
					ClientSecret = this.apiKeys.epicClientSecret
				},
				TickBudgetInMilliseconds = this.tickBudgetInMilliseconds
			};
			this.EOS = PlatformInterface.Create(ref options);
			if (this.EOS == null)
			{
				throw new Exception("Failed to create platform");
			}
			if (this.checkForEpicLauncherAndRestart)
			{
				Result result2 = this.EOS.CheckForLauncherAndRestart();
				if (result2 != Result.NoChange)
				{
					if (result2 == Result.UnexpectedError)
					{
						Debug.LogError("Unexpected Error while checking if app was started through epic launcher");
					}
					Application.Quit();
				}
			}
			if (this.authInterfaceLogin)
			{
				if (this.authInterfaceCredentialType == LoginCredentialType.Developer)
				{
					this.authInterfaceLoginCredentialId = "localhost:" + this.devAuthToolPort.ToString();
					this.authInterfaceCredentialToken = this.devAuthToolCredentialName;
				}
				Epic.OnlineServices.Auth.LoginOptions loginOptions = new Epic.OnlineServices.Auth.LoginOptions
				{
					Credentials = new Epic.OnlineServices.Auth.Credentials?(new Epic.OnlineServices.Auth.Credentials
					{
						Type = this.authInterfaceCredentialType,
						Id = this.authInterfaceLoginCredentialId,
						Token = this.authInterfaceCredentialToken
					}),
					ScopeFlags = (AuthScopeFlags.BasicProfile | AuthScopeFlags.FriendsList | AuthScopeFlags.Presence)
				};
				this.EOS.GetAuthInterface().Login(ref loginOptions, null, new Epic.OnlineServices.Auth.OnLoginCallback(this.OnAuthInterfaceLogin));
				return;
			}
			if (this.connectInterfaceCredentialType == ExternalCredentialType.DeviceidAccessToken)
			{
				CreateDeviceIdOptions createDeviceIdOptions = default(CreateDeviceIdOptions);
				createDeviceIdOptions.DeviceModel = this.deviceModel;
				this.EOS.GetConnectInterface().CreateDeviceId(ref createDeviceIdOptions, null, new OnCreateDeviceIdCallback(this.OnCreateDeviceId));
				return;
			}
			this.ConnectInterfaceLogin();
		}

		public static void Initialize()
		{
			if (EOSSDKComponent.Instance.initialized || EOSSDKComponent.Instance.isConnecting)
			{
				return;
			}
			EOSSDKComponent.Instance.InitializeImplementation();
		}

		private void OnAuthInterfaceLogin(ref Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
		{
			if (loginCallbackInfo.ResultCode == Result.Success)
			{
				Debug.Log("Auth Interface Login succeeded");
				Utf8String utf8String;
				if (loginCallbackInfo.LocalUserId.ToString(out utf8String) == Result.Success)
				{
					Debug.Log("EOS User ID:" + utf8String);
					this.localUserAccountIdString = utf8String;
					this.localUserAccountId = loginCallbackInfo.LocalUserId;
				}
				this.ConnectInterfaceLogin();
				return;
			}
			if (Common.IsOperationComplete(loginCallbackInfo.ResultCode))
			{
				Debug.Log("Login returned " + loginCallbackInfo.ResultCode.ToString());
			}
		}

		private void OnCreateDeviceId(ref CreateDeviceIdCallbackInfo createDeviceIdCallbackInfo)
		{
			if (createDeviceIdCallbackInfo.ResultCode == Result.Success || createDeviceIdCallbackInfo.ResultCode == Result.DuplicateNotAllowed)
			{
				this.ConnectInterfaceLogin();
				return;
			}
			if (Common.IsOperationComplete(createDeviceIdCallbackInfo.ResultCode))
			{
				Debug.Log("Device ID creation returned " + createDeviceIdCallbackInfo.ResultCode.ToString());
			}
		}

		private void ConnectInterfaceLogin()
		{
			Epic.OnlineServices.Connect.LoginOptions loginOptions = default(Epic.OnlineServices.Connect.LoginOptions);
			if (this.connectInterfaceCredentialType == ExternalCredentialType.Epic)
			{
				CopyUserAuthTokenOptions copyUserAuthTokenOptions = default(CopyUserAuthTokenOptions);
				Token? token;
				if (this.EOS.GetAuthInterface().CopyUserAuthToken(ref copyUserAuthTokenOptions, this.localUserAccountId, out token) == Result.Success)
				{
					this.connectInterfaceCredentialToken = ((token != null) ? token.GetValueOrDefault().AccessToken : null);
				}
				else
				{
					Debug.LogError("Failed to retrieve User Auth Token");
				}
			}
			else if (this.connectInterfaceCredentialType == ExternalCredentialType.DeviceidAccessToken)
			{
				loginOptions.UserLoginInfo = new UserLoginInfo?(new UserLoginInfo
				{
					DisplayName = this.displayName
				});
			}
			loginOptions.Credentials = new Epic.OnlineServices.Connect.Credentials?(new Epic.OnlineServices.Connect.Credentials
			{
				Type = this.connectInterfaceCredentialType,
				Token = this.connectInterfaceCredentialToken
			});
			this.EOS.GetConnectInterface().Login(ref loginOptions, null, new Epic.OnlineServices.Connect.OnLoginCallback(this.OnConnectInterfaceLogin));
		}

		private void OnConnectInterfaceLogin(ref Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
		{
			if (loginCallbackInfo.ResultCode == Result.Success)
			{
				Debug.Log("Connect Interface Login succeeded");
				Utf8String utf8String;
				if (loginCallbackInfo.LocalUserId.ToString(out utf8String) == Result.Success)
				{
					Debug.Log("EOS User Product ID:" + utf8String);
					this.localUserProductIdString = utf8String;
					this.localUserProductId = loginCallbackInfo.LocalUserId;
				}
				this.initialized = true;
				this.isConnecting = false;
				AddNotifyAuthExpirationOptions addNotifyAuthExpirationOptions = default(AddNotifyAuthExpirationOptions);
				this.authExpirationHandle = this.EOS.GetConnectInterface().AddNotifyAuthExpiration(ref addNotifyAuthExpirationOptions, null, new OnAuthExpirationCallback(this.OnAuthExpiration));
				return;
			}
			if (Common.IsOperationComplete(loginCallbackInfo.ResultCode))
			{
				Debug.Log("Login returned " + loginCallbackInfo.ResultCode.ToString() + "\nRetrying...");
				CreateUserOptions createUserOptions = new CreateUserOptions
				{
					ContinuanceToken = loginCallbackInfo.ContinuanceToken
				};
				this.EOS.GetConnectInterface().CreateUser(ref createUserOptions, null, delegate(ref CreateUserCallbackInfo cb)
				{
					if (cb.ResultCode != Result.Success)
					{
						Debug.Log(cb.ResultCode);
						return;
					}
					this.localUserProductId = cb.LocalUserId;
					this.ConnectInterfaceLogin();
				});
			}
		}

		private void OnAuthExpiration(ref AuthExpirationCallbackInfo authExpirationCallbackInfo)
		{
			Debug.Log("AuthExpiration callback");
			this.EOS.GetConnectInterface().RemoveNotifyAuthExpiration(this.authExpirationHandle);
			this.ConnectInterfaceLogin();
		}

		private void LateUpdate()
		{
			if (this.EOS != null)
			{
				this.platformTickTimer += Time.deltaTime;
				if (this.platformTickTimer >= this.platformTickIntervalInSeconds)
				{
					this.platformTickTimer = 0f;
					this.EOS.Tick();
				}
			}
		}

		private void OnApplicationQuit()
		{
			if (this.EOS != null)
			{
				this.EOS.Release();
				this.EOS = null;
				PlatformInterface.Shutdown();
			}
		}
	}
}
