using System;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatServer;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.CustomInvites;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.KWS;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.ProgressionSnapshot;
using Epic.OnlineServices.Reports;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAdmin;
using Epic.OnlineServices.Sanctions;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.Stats;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;

namespace Epic.OnlineServices.Platform
{
	public sealed class PlatformInterface : Handle
	{
		public const int AndroidInitializeoptionssysteminitializeoptionsApiLatest = 2;

		public static readonly Utf8String CheckforlauncherandrestartEnvVar = "EOS_LAUNCHED_BY_EPIC";

		public const int ClientcredentialsClientidMaxLength = 64;

		public const int ClientcredentialsClientsecretMaxLength = 64;

		public const int CountrycodeMaxBufferLen = 5;

		public const int CountrycodeMaxLength = 4;

		public const int GetdesktopcrossplaystatusApiLatest = 1;

		public const int InitializeApiLatest = 4;

		public const int InitializeThreadaffinityApiLatest = 3;

		public const int InitializeoptionsProductnameMaxLength = 64;

		public const int InitializeoptionsProductversionMaxLength = 64;

		public const int LocalecodeMaxBufferLen = 10;

		public const int LocalecodeMaxLength = 9;

		public const int OptionsApiLatest = 14;

		public const int OptionsDeploymentidMaxLength = 64;

		public const int OptionsEncryptionkeyLength = 64;

		public const int OptionsProductidMaxLength = 64;

		public const int OptionsSandboxidMaxLength = 64;

		public const int RtcoptionsApiLatest = 2;

		public const int WindowsRtcoptionsplatformspecificoptionsApiLatest = 1;

		public static Result Initialize(ref AndroidInitializeOptions options)
		{
			AndroidInitializeOptionsInternal androidInitializeOptionsInternal = default(AndroidInitializeOptionsInternal);
			androidInitializeOptionsInternal.Set(ref options);
			Result result = AndroidBindings.EOS_Initialize(ref androidInitializeOptionsInternal);
			Helper.Dispose<AndroidInitializeOptionsInternal>(ref androidInitializeOptionsInternal);
			return result;
		}

		public PlatformInterface()
		{
		}

		public PlatformInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CheckForLauncherAndRestart()
		{
			return Bindings.EOS_Platform_CheckForLauncherAndRestart(base.InnerHandle);
		}

		public static PlatformInterface Create(ref Options options)
		{
			OptionsInternal optionsInternal = default(OptionsInternal);
			optionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_Platform_Create(ref optionsInternal);
			Helper.Dispose<OptionsInternal>(ref optionsInternal);
			PlatformInterface platformInterface;
			Helper.Get<PlatformInterface>(intPtr, out platformInterface);
			return platformInterface;
		}

		public AchievementsInterface GetAchievementsInterface()
		{
			AchievementsInterface achievementsInterface;
			Helper.Get<AchievementsInterface>(Bindings.EOS_Platform_GetAchievementsInterface(base.InnerHandle), out achievementsInterface);
			return achievementsInterface;
		}

		public Result GetActiveCountryCode(EpicAccountId localUserId, out Utf8String outBuffer)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(localUserId, ref zero);
			int num = 5;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Platform_GetActiveCountryCode(base.InnerHandle, zero, intPtr, ref num);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result GetActiveLocaleCode(EpicAccountId localUserId, out Utf8String outBuffer)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(localUserId, ref zero);
			int num = 10;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Platform_GetActiveLocaleCode(base.InnerHandle, zero, intPtr, ref num);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public AntiCheatClientInterface GetAntiCheatClientInterface()
		{
			AntiCheatClientInterface antiCheatClientInterface;
			Helper.Get<AntiCheatClientInterface>(Bindings.EOS_Platform_GetAntiCheatClientInterface(base.InnerHandle), out antiCheatClientInterface);
			return antiCheatClientInterface;
		}

		public AntiCheatServerInterface GetAntiCheatServerInterface()
		{
			AntiCheatServerInterface antiCheatServerInterface;
			Helper.Get<AntiCheatServerInterface>(Bindings.EOS_Platform_GetAntiCheatServerInterface(base.InnerHandle), out antiCheatServerInterface);
			return antiCheatServerInterface;
		}

		public ApplicationStatus GetApplicationStatus()
		{
			return Bindings.EOS_Platform_GetApplicationStatus(base.InnerHandle);
		}

		public AuthInterface GetAuthInterface()
		{
			AuthInterface authInterface;
			Helper.Get<AuthInterface>(Bindings.EOS_Platform_GetAuthInterface(base.InnerHandle), out authInterface);
			return authInterface;
		}

		public ConnectInterface GetConnectInterface()
		{
			ConnectInterface connectInterface;
			Helper.Get<ConnectInterface>(Bindings.EOS_Platform_GetConnectInterface(base.InnerHandle), out connectInterface);
			return connectInterface;
		}

		public CustomInvitesInterface GetCustomInvitesInterface()
		{
			CustomInvitesInterface customInvitesInterface;
			Helper.Get<CustomInvitesInterface>(Bindings.EOS_Platform_GetCustomInvitesInterface(base.InnerHandle), out customInvitesInterface);
			return customInvitesInterface;
		}

		public Result GetDesktopCrossplayStatus(ref GetDesktopCrossplayStatusOptions options, out DesktopCrossplayStatusInfo outDesktopCrossplayStatusInfo)
		{
			GetDesktopCrossplayStatusOptionsInternal getDesktopCrossplayStatusOptionsInternal = default(GetDesktopCrossplayStatusOptionsInternal);
			getDesktopCrossplayStatusOptionsInternal.Set(ref options);
			DesktopCrossplayStatusInfoInternal @default = Helper.GetDefault<DesktopCrossplayStatusInfoInternal>();
			Result result = Bindings.EOS_Platform_GetDesktopCrossplayStatus(base.InnerHandle, ref getDesktopCrossplayStatusOptionsInternal, ref @default);
			Helper.Dispose<GetDesktopCrossplayStatusOptionsInternal>(ref getDesktopCrossplayStatusOptionsInternal);
			Helper.Get<DesktopCrossplayStatusInfoInternal, DesktopCrossplayStatusInfo>(ref @default, out outDesktopCrossplayStatusInfo);
			return result;
		}

		public EcomInterface GetEcomInterface()
		{
			EcomInterface ecomInterface;
			Helper.Get<EcomInterface>(Bindings.EOS_Platform_GetEcomInterface(base.InnerHandle), out ecomInterface);
			return ecomInterface;
		}

		public FriendsInterface GetFriendsInterface()
		{
			FriendsInterface friendsInterface;
			Helper.Get<FriendsInterface>(Bindings.EOS_Platform_GetFriendsInterface(base.InnerHandle), out friendsInterface);
			return friendsInterface;
		}

		public IntegratedPlatformInterface GetIntegratedPlatformInterface()
		{
			IntegratedPlatformInterface integratedPlatformInterface;
			Helper.Get<IntegratedPlatformInterface>(Bindings.EOS_Platform_GetIntegratedPlatformInterface(base.InnerHandle), out integratedPlatformInterface);
			return integratedPlatformInterface;
		}

		public KWSInterface GetKWSInterface()
		{
			KWSInterface kwsinterface;
			Helper.Get<KWSInterface>(Bindings.EOS_Platform_GetKWSInterface(base.InnerHandle), out kwsinterface);
			return kwsinterface;
		}

		public LeaderboardsInterface GetLeaderboardsInterface()
		{
			LeaderboardsInterface leaderboardsInterface;
			Helper.Get<LeaderboardsInterface>(Bindings.EOS_Platform_GetLeaderboardsInterface(base.InnerHandle), out leaderboardsInterface);
			return leaderboardsInterface;
		}

		public LobbyInterface GetLobbyInterface()
		{
			LobbyInterface lobbyInterface;
			Helper.Get<LobbyInterface>(Bindings.EOS_Platform_GetLobbyInterface(base.InnerHandle), out lobbyInterface);
			return lobbyInterface;
		}

		public MetricsInterface GetMetricsInterface()
		{
			MetricsInterface metricsInterface;
			Helper.Get<MetricsInterface>(Bindings.EOS_Platform_GetMetricsInterface(base.InnerHandle), out metricsInterface);
			return metricsInterface;
		}

		public ModsInterface GetModsInterface()
		{
			ModsInterface modsInterface;
			Helper.Get<ModsInterface>(Bindings.EOS_Platform_GetModsInterface(base.InnerHandle), out modsInterface);
			return modsInterface;
		}

		public NetworkStatus GetNetworkStatus()
		{
			return Bindings.EOS_Platform_GetNetworkStatus(base.InnerHandle);
		}

		public Result GetOverrideCountryCode(out Utf8String outBuffer)
		{
			int num = 5;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Platform_GetOverrideCountryCode(base.InnerHandle, intPtr, ref num);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result GetOverrideLocaleCode(out Utf8String outBuffer)
		{
			int num = 10;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Platform_GetOverrideLocaleCode(base.InnerHandle, intPtr, ref num);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public P2PInterface GetP2PInterface()
		{
			P2PInterface p2PInterface;
			Helper.Get<P2PInterface>(Bindings.EOS_Platform_GetP2PInterface(base.InnerHandle), out p2PInterface);
			return p2PInterface;
		}

		public PlayerDataStorageInterface GetPlayerDataStorageInterface()
		{
			PlayerDataStorageInterface playerDataStorageInterface;
			Helper.Get<PlayerDataStorageInterface>(Bindings.EOS_Platform_GetPlayerDataStorageInterface(base.InnerHandle), out playerDataStorageInterface);
			return playerDataStorageInterface;
		}

		public PresenceInterface GetPresenceInterface()
		{
			PresenceInterface presenceInterface;
			Helper.Get<PresenceInterface>(Bindings.EOS_Platform_GetPresenceInterface(base.InnerHandle), out presenceInterface);
			return presenceInterface;
		}

		public ProgressionSnapshotInterface GetProgressionSnapshotInterface()
		{
			ProgressionSnapshotInterface progressionSnapshotInterface;
			Helper.Get<ProgressionSnapshotInterface>(Bindings.EOS_Platform_GetProgressionSnapshotInterface(base.InnerHandle), out progressionSnapshotInterface);
			return progressionSnapshotInterface;
		}

		public RTCAdminInterface GetRTCAdminInterface()
		{
			RTCAdminInterface rtcadminInterface;
			Helper.Get<RTCAdminInterface>(Bindings.EOS_Platform_GetRTCAdminInterface(base.InnerHandle), out rtcadminInterface);
			return rtcadminInterface;
		}

		public RTCInterface GetRTCInterface()
		{
			RTCInterface rtcinterface;
			Helper.Get<RTCInterface>(Bindings.EOS_Platform_GetRTCInterface(base.InnerHandle), out rtcinterface);
			return rtcinterface;
		}

		public ReportsInterface GetReportsInterface()
		{
			ReportsInterface reportsInterface;
			Helper.Get<ReportsInterface>(Bindings.EOS_Platform_GetReportsInterface(base.InnerHandle), out reportsInterface);
			return reportsInterface;
		}

		public SanctionsInterface GetSanctionsInterface()
		{
			SanctionsInterface sanctionsInterface;
			Helper.Get<SanctionsInterface>(Bindings.EOS_Platform_GetSanctionsInterface(base.InnerHandle), out sanctionsInterface);
			return sanctionsInterface;
		}

		public SessionsInterface GetSessionsInterface()
		{
			SessionsInterface sessionsInterface;
			Helper.Get<SessionsInterface>(Bindings.EOS_Platform_GetSessionsInterface(base.InnerHandle), out sessionsInterface);
			return sessionsInterface;
		}

		public StatsInterface GetStatsInterface()
		{
			StatsInterface statsInterface;
			Helper.Get<StatsInterface>(Bindings.EOS_Platform_GetStatsInterface(base.InnerHandle), out statsInterface);
			return statsInterface;
		}

		public TitleStorageInterface GetTitleStorageInterface()
		{
			TitleStorageInterface titleStorageInterface;
			Helper.Get<TitleStorageInterface>(Bindings.EOS_Platform_GetTitleStorageInterface(base.InnerHandle), out titleStorageInterface);
			return titleStorageInterface;
		}

		public UIInterface GetUIInterface()
		{
			UIInterface uiinterface;
			Helper.Get<UIInterface>(Bindings.EOS_Platform_GetUIInterface(base.InnerHandle), out uiinterface);
			return uiinterface;
		}

		public UserInfoInterface GetUserInfoInterface()
		{
			UserInfoInterface userInfoInterface;
			Helper.Get<UserInfoInterface>(Bindings.EOS_Platform_GetUserInfoInterface(base.InnerHandle), out userInfoInterface);
			return userInfoInterface;
		}

		public static Result Initialize(ref InitializeOptions options)
		{
			InitializeOptionsInternal initializeOptionsInternal = default(InitializeOptionsInternal);
			initializeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_Initialize(ref initializeOptionsInternal);
			Helper.Dispose<InitializeOptionsInternal>(ref initializeOptionsInternal);
			return result;
		}

		public void Release()
		{
			Bindings.EOS_Platform_Release(base.InnerHandle);
		}

		public Result SetApplicationStatus(ApplicationStatus newStatus)
		{
			return Bindings.EOS_Platform_SetApplicationStatus(base.InnerHandle, newStatus);
		}

		public Result SetNetworkStatus(NetworkStatus newStatus)
		{
			return Bindings.EOS_Platform_SetNetworkStatus(base.InnerHandle, newStatus);
		}

		public Result SetOverrideCountryCode(Utf8String newCountryCode)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(newCountryCode, ref zero);
			Result result = Bindings.EOS_Platform_SetOverrideCountryCode(base.InnerHandle, zero);
			Helper.Dispose(ref zero);
			return result;
		}

		public Result SetOverrideLocaleCode(Utf8String newLocaleCode)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(newLocaleCode, ref zero);
			Result result = Bindings.EOS_Platform_SetOverrideLocaleCode(base.InnerHandle, zero);
			Helper.Dispose(ref zero);
			return result;
		}

		public static Result Shutdown()
		{
			return Bindings.EOS_Shutdown();
		}

		public void Tick()
		{
			Bindings.EOS_Platform_Tick(base.InnerHandle);
		}

		public static Utf8String ToString(ApplicationStatus applicationStatus)
		{
			Utf8String utf8String;
			Helper.Get(Bindings.EOS_EApplicationStatus_ToString(applicationStatus), out utf8String);
			return utf8String;
		}

		public static Utf8String ToString(NetworkStatus networkStatus)
		{
			Utf8String utf8String;
			Helper.Get(Bindings.EOS_ENetworkStatus_ToString(networkStatus), out utf8String);
			return utf8String;
		}

		public static PlatformInterface Create(ref WindowsOptions options)
		{
			WindowsOptionsInternal windowsOptionsInternal = default(WindowsOptionsInternal);
			windowsOptionsInternal.Set(ref options);
			IntPtr intPtr = WindowsBindings.EOS_Platform_Create(ref windowsOptionsInternal);
			Helper.Dispose<WindowsOptionsInternal>(ref windowsOptionsInternal);
			PlatformInterface platformInterface;
			Helper.Get<PlatformInterface>(intPtr, out platformInterface);
			return platformInterface;
		}
	}
}
