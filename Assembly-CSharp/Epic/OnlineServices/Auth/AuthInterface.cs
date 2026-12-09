using System;

namespace Epic.OnlineServices.Auth
{
	public sealed class AuthInterface : Handle
	{
		public const int AccountfeaturerestrictedinfoApiLatest = 1;

		public const int AddnotifyloginstatuschangedApiLatest = 1;

		public const int CopyidtokenApiLatest = 1;

		public const int CopyuserauthtokenApiLatest = 1;

		public const int CredentialsApiLatest = 4;

		public const int DeletepersistentauthApiLatest = 2;

		public const int IdtokenApiLatest = 1;

		public const int LinkaccountApiLatest = 1;

		public const int LoginApiLatest = 3;

		public const int LogoutApiLatest = 1;

		public const int PingrantinfoApiLatest = 2;

		public const int QueryidtokenApiLatest = 1;

		public const int TokenApiLatest = 2;

		public const int VerifyidtokenApiLatest = 1;

		public const int VerifyuserauthApiLatest = 1;

		public const int IosCredentialssystemauthcredentialsoptionsApiLatest = 2;

		public AuthInterface()
		{
		}

		public AuthInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyLoginStatusChanged(ref AddNotifyLoginStatusChangedOptions options, object clientData, OnLoginStatusChangedCallback notification)
		{
			AddNotifyLoginStatusChangedOptionsInternal addNotifyLoginStatusChangedOptionsInternal = default(AddNotifyLoginStatusChangedOptionsInternal);
			addNotifyLoginStatusChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLoginStatusChangedCallbackInternal onLoginStatusChangedCallbackInternal = new OnLoginStatusChangedCallbackInternal(AuthInterface.OnLoginStatusChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notification, onLoginStatusChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Auth_AddNotifyLoginStatusChanged(base.InnerHandle, ref addNotifyLoginStatusChangedOptionsInternal, zero, onLoginStatusChangedCallbackInternal);
			Helper.Dispose<AddNotifyLoginStatusChangedOptionsInternal>(ref addNotifyLoginStatusChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
		{
			CopyIdTokenOptionsInternal copyIdTokenOptionsInternal = default(CopyIdTokenOptionsInternal);
			copyIdTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Auth_CopyIdToken(base.InnerHandle, ref copyIdTokenOptionsInternal, ref zero);
			Helper.Dispose<CopyIdTokenOptionsInternal>(ref copyIdTokenOptionsInternal);
			Helper.Get<IdTokenInternal, IdToken>(zero, out outIdToken);
			if (outIdToken != null)
			{
				Bindings.EOS_Auth_IdToken_Release(zero);
			}
			return result;
		}

		public Result CopyUserAuthToken(ref CopyUserAuthTokenOptions options, EpicAccountId localUserId, out Token? outUserAuthToken)
		{
			CopyUserAuthTokenOptionsInternal copyUserAuthTokenOptionsInternal = default(CopyUserAuthTokenOptionsInternal);
			copyUserAuthTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Helper.Set(localUserId, ref zero);
			IntPtr zero2 = IntPtr.Zero;
			Result result = Bindings.EOS_Auth_CopyUserAuthToken(base.InnerHandle, ref copyUserAuthTokenOptionsInternal, zero, ref zero2);
			Helper.Dispose<CopyUserAuthTokenOptionsInternal>(ref copyUserAuthTokenOptionsInternal);
			Helper.Get<TokenInternal, Token>(zero2, out outUserAuthToken);
			if (outUserAuthToken != null)
			{
				Bindings.EOS_Auth_Token_Release(zero2);
			}
			return result;
		}

		public void DeletePersistentAuth(ref DeletePersistentAuthOptions options, object clientData, OnDeletePersistentAuthCallback completionDelegate)
		{
			DeletePersistentAuthOptionsInternal deletePersistentAuthOptionsInternal = default(DeletePersistentAuthOptionsInternal);
			deletePersistentAuthOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDeletePersistentAuthCallbackInternal onDeletePersistentAuthCallbackInternal = new OnDeletePersistentAuthCallbackInternal(AuthInterface.OnDeletePersistentAuthCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onDeletePersistentAuthCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Auth_DeletePersistentAuth(base.InnerHandle, ref deletePersistentAuthOptionsInternal, zero, onDeletePersistentAuthCallbackInternal);
			Helper.Dispose<DeletePersistentAuthOptionsInternal>(ref deletePersistentAuthOptionsInternal);
		}

		public EpicAccountId GetLoggedInAccountByIndex(int index)
		{
			EpicAccountId epicAccountId;
			Helper.Get<EpicAccountId>(Bindings.EOS_Auth_GetLoggedInAccountByIndex(base.InnerHandle, index), out epicAccountId);
			return epicAccountId;
		}

		public int GetLoggedInAccountsCount()
		{
			return Bindings.EOS_Auth_GetLoggedInAccountsCount(base.InnerHandle);
		}

		public LoginStatus GetLoginStatus(EpicAccountId localUserId)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(localUserId, ref zero);
			return Bindings.EOS_Auth_GetLoginStatus(base.InnerHandle, zero);
		}

		public EpicAccountId GetMergedAccountByIndex(EpicAccountId localUserId, uint index)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(localUserId, ref zero);
			EpicAccountId epicAccountId;
			Helper.Get<EpicAccountId>(Bindings.EOS_Auth_GetMergedAccountByIndex(base.InnerHandle, zero, index), out epicAccountId);
			return epicAccountId;
		}

		public uint GetMergedAccountsCount(EpicAccountId localUserId)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(localUserId, ref zero);
			return Bindings.EOS_Auth_GetMergedAccountsCount(base.InnerHandle, zero);
		}

		public Result GetSelectedAccountId(EpicAccountId localUserId, out EpicAccountId outSelectedAccountId)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(localUserId, ref zero);
			IntPtr zero2 = IntPtr.Zero;
			Result result = Bindings.EOS_Auth_GetSelectedAccountId(base.InnerHandle, zero, ref zero2);
			Helper.Get<EpicAccountId>(zero2, out outSelectedAccountId);
			return result;
		}

		public void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate)
		{
			LinkAccountOptionsInternal linkAccountOptionsInternal = default(LinkAccountOptionsInternal);
			linkAccountOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLinkAccountCallbackInternal onLinkAccountCallbackInternal = new OnLinkAccountCallbackInternal(AuthInterface.OnLinkAccountCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLinkAccountCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Auth_LinkAccount(base.InnerHandle, ref linkAccountOptionsInternal, zero, onLinkAccountCallbackInternal);
			Helper.Dispose<LinkAccountOptionsInternal>(ref linkAccountOptionsInternal);
		}

		public void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate)
		{
			LoginOptionsInternal loginOptionsInternal = default(LoginOptionsInternal);
			loginOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLoginCallbackInternal onLoginCallbackInternal = new OnLoginCallbackInternal(AuthInterface.OnLoginCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLoginCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Auth_Login(base.InnerHandle, ref loginOptionsInternal, zero, onLoginCallbackInternal);
			Helper.Dispose<LoginOptionsInternal>(ref loginOptionsInternal);
		}

		public void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate)
		{
			LogoutOptionsInternal logoutOptionsInternal = default(LogoutOptionsInternal);
			logoutOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLogoutCallbackInternal onLogoutCallbackInternal = new OnLogoutCallbackInternal(AuthInterface.OnLogoutCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLogoutCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Auth_Logout(base.InnerHandle, ref logoutOptionsInternal, zero, onLogoutCallbackInternal);
			Helper.Dispose<LogoutOptionsInternal>(ref logoutOptionsInternal);
		}

		public void QueryIdToken(ref QueryIdTokenOptions options, object clientData, OnQueryIdTokenCallback completionDelegate)
		{
			QueryIdTokenOptionsInternal queryIdTokenOptionsInternal = default(QueryIdTokenOptionsInternal);
			queryIdTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryIdTokenCallbackInternal onQueryIdTokenCallbackInternal = new OnQueryIdTokenCallbackInternal(AuthInterface.OnQueryIdTokenCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryIdTokenCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Auth_QueryIdToken(base.InnerHandle, ref queryIdTokenOptionsInternal, zero, onQueryIdTokenCallbackInternal);
			Helper.Dispose<QueryIdTokenOptionsInternal>(ref queryIdTokenOptionsInternal);
		}

		public void RemoveNotifyLoginStatusChanged(ulong inId)
		{
			Bindings.EOS_Auth_RemoveNotifyLoginStatusChanged(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate)
		{
			VerifyIdTokenOptionsInternal verifyIdTokenOptionsInternal = default(VerifyIdTokenOptionsInternal);
			verifyIdTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnVerifyIdTokenCallbackInternal onVerifyIdTokenCallbackInternal = new OnVerifyIdTokenCallbackInternal(AuthInterface.OnVerifyIdTokenCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onVerifyIdTokenCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Auth_VerifyIdToken(base.InnerHandle, ref verifyIdTokenOptionsInternal, zero, onVerifyIdTokenCallbackInternal);
			Helper.Dispose<VerifyIdTokenOptionsInternal>(ref verifyIdTokenOptionsInternal);
		}

		public void VerifyUserAuth(ref VerifyUserAuthOptions options, object clientData, OnVerifyUserAuthCallback completionDelegate)
		{
			VerifyUserAuthOptionsInternal verifyUserAuthOptionsInternal = default(VerifyUserAuthOptionsInternal);
			verifyUserAuthOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnVerifyUserAuthCallbackInternal onVerifyUserAuthCallbackInternal = new OnVerifyUserAuthCallbackInternal(AuthInterface.OnVerifyUserAuthCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onVerifyUserAuthCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Auth_VerifyUserAuth(base.InnerHandle, ref verifyUserAuthOptionsInternal, zero, onVerifyUserAuthCallbackInternal);
			Helper.Dispose<VerifyUserAuthOptionsInternal>(ref verifyUserAuthOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnDeletePersistentAuthCallbackInternal))]
		internal static void OnDeletePersistentAuthCallbackInternalImplementation(ref DeletePersistentAuthCallbackInfoInternal data)
		{
			OnDeletePersistentAuthCallback onDeletePersistentAuthCallback;
			DeletePersistentAuthCallbackInfo deletePersistentAuthCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<DeletePersistentAuthCallbackInfoInternal, OnDeletePersistentAuthCallback, DeletePersistentAuthCallbackInfo>(ref data, out onDeletePersistentAuthCallback, out deletePersistentAuthCallbackInfo))
			{
				onDeletePersistentAuthCallback(ref deletePersistentAuthCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLinkAccountCallbackInternal))]
		internal static void OnLinkAccountCallbackInternalImplementation(ref LinkAccountCallbackInfoInternal data)
		{
			OnLinkAccountCallback onLinkAccountCallback;
			LinkAccountCallbackInfo linkAccountCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<LinkAccountCallbackInfoInternal, OnLinkAccountCallback, LinkAccountCallbackInfo>(ref data, out onLinkAccountCallback, out linkAccountCallbackInfo))
			{
				onLinkAccountCallback(ref linkAccountCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLoginCallbackInternal))]
		internal static void OnLoginCallbackInternalImplementation(ref LoginCallbackInfoInternal data)
		{
			OnLoginCallback onLoginCallback;
			LoginCallbackInfo loginCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<LoginCallbackInfoInternal, OnLoginCallback, LoginCallbackInfo>(ref data, out onLoginCallback, out loginCallbackInfo))
			{
				onLoginCallback(ref loginCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLoginStatusChangedCallbackInternal))]
		internal static void OnLoginStatusChangedCallbackInternalImplementation(ref LoginStatusChangedCallbackInfoInternal data)
		{
			OnLoginStatusChangedCallback onLoginStatusChangedCallback;
			LoginStatusChangedCallbackInfo loginStatusChangedCallbackInfo;
			if (Helper.TryGetCallback<LoginStatusChangedCallbackInfoInternal, OnLoginStatusChangedCallback, LoginStatusChangedCallbackInfo>(ref data, out onLoginStatusChangedCallback, out loginStatusChangedCallbackInfo))
			{
				onLoginStatusChangedCallback(ref loginStatusChangedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLogoutCallbackInternal))]
		internal static void OnLogoutCallbackInternalImplementation(ref LogoutCallbackInfoInternal data)
		{
			OnLogoutCallback onLogoutCallback;
			LogoutCallbackInfo logoutCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<LogoutCallbackInfoInternal, OnLogoutCallback, LogoutCallbackInfo>(ref data, out onLogoutCallback, out logoutCallbackInfo))
			{
				onLogoutCallback(ref logoutCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryIdTokenCallbackInternal))]
		internal static void OnQueryIdTokenCallbackInternalImplementation(ref QueryIdTokenCallbackInfoInternal data)
		{
			OnQueryIdTokenCallback onQueryIdTokenCallback;
			QueryIdTokenCallbackInfo queryIdTokenCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryIdTokenCallbackInfoInternal, OnQueryIdTokenCallback, QueryIdTokenCallbackInfo>(ref data, out onQueryIdTokenCallback, out queryIdTokenCallbackInfo))
			{
				onQueryIdTokenCallback(ref queryIdTokenCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnVerifyIdTokenCallbackInternal))]
		internal static void OnVerifyIdTokenCallbackInternalImplementation(ref VerifyIdTokenCallbackInfoInternal data)
		{
			OnVerifyIdTokenCallback onVerifyIdTokenCallback;
			VerifyIdTokenCallbackInfo verifyIdTokenCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<VerifyIdTokenCallbackInfoInternal, OnVerifyIdTokenCallback, VerifyIdTokenCallbackInfo>(ref data, out onVerifyIdTokenCallback, out verifyIdTokenCallbackInfo))
			{
				onVerifyIdTokenCallback(ref verifyIdTokenCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnVerifyUserAuthCallbackInternal))]
		internal static void OnVerifyUserAuthCallbackInternalImplementation(ref VerifyUserAuthCallbackInfoInternal data)
		{
			OnVerifyUserAuthCallback onVerifyUserAuthCallback;
			VerifyUserAuthCallbackInfo verifyUserAuthCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<VerifyUserAuthCallbackInfoInternal, OnVerifyUserAuthCallback, VerifyUserAuthCallbackInfo>(ref data, out onVerifyUserAuthCallback, out verifyUserAuthCallbackInfo))
			{
				onVerifyUserAuthCallback(ref verifyUserAuthCallbackInfo);
			}
		}

		public void Login(ref IOSLoginOptions options, object clientData, OnLoginCallback completionDelegate)
		{
			IOSLoginOptionsInternal iosloginOptionsInternal = default(IOSLoginOptionsInternal);
			iosloginOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLoginCallbackInternal onLoginCallbackInternal = new OnLoginCallbackInternal(AuthInterface.OnLoginCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLoginCallbackInternal, Array.Empty<Delegate>());
			IOSBindings.EOS_Auth_Login(base.InnerHandle, ref iosloginOptionsInternal, zero, onLoginCallbackInternal);
			Helper.Dispose<IOSLoginOptionsInternal>(ref iosloginOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(IOSCreateBackgroundSnapshotViewInternal))]
		internal static IntPtr IOSCreateBackgroundSnapshotViewInternalImplementation(IntPtr context)
		{
			IOSCreateBackgroundSnapshotView ioscreateBackgroundSnapshotView;
			if (Helper.TryGetStaticCallback<IOSCreateBackgroundSnapshotView>("IOSCreateBackgroundSnapshotViewInternalImplementation", out ioscreateBackgroundSnapshotView))
			{
				return ioscreateBackgroundSnapshotView(context);
			}
			return Helper.GetDefault<IntPtr>();
		}
	}
}
