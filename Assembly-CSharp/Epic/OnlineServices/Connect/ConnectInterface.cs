using System;

namespace Epic.OnlineServices.Connect
{
	public sealed class ConnectInterface : Handle
	{
		public const int AddnotifyauthexpirationApiLatest = 1;

		public const int AddnotifyloginstatuschangedApiLatest = 1;

		public const int CopyidtokenApiLatest = 1;

		public const int CopyproductuserexternalaccountbyaccountidApiLatest = 1;

		public const int CopyproductuserexternalaccountbyaccounttypeApiLatest = 1;

		public const int CopyproductuserexternalaccountbyindexApiLatest = 1;

		public const int CopyproductuserinfoApiLatest = 1;

		public const int CreatedeviceidApiLatest = 1;

		public const int CreatedeviceidDevicemodelMaxLength = 64;

		public const int CreateuserApiLatest = 1;

		public const int CredentialsApiLatest = 1;

		public const int DeletedeviceidApiLatest = 1;

		public const int ExternalAccountIdMaxLength = 256;

		public const int ExternalaccountinfoApiLatest = 1;

		public const int GetexternalaccountmappingApiLatest = 1;

		public const int GetexternalaccountmappingsApiLatest = 1;

		public const int GetproductuserexternalaccountcountApiLatest = 1;

		public const int GetproductuseridmappingApiLatest = 1;

		public const int IdtokenApiLatest = 1;

		public const int LinkaccountApiLatest = 1;

		public const int LoginApiLatest = 2;

		public const int LogoutApiLatest = 1;

		public const int OnauthexpirationcallbackApiLatest = 1;

		public const int QueryexternalaccountmappingsApiLatest = 1;

		public const int QueryexternalaccountmappingsMaxAccountIds = 128;

		public const int QueryproductuseridmappingsApiLatest = 2;

		public const int TimeUndefined = -1;

		public const int TransferdeviceidaccountApiLatest = 1;

		public const int UnlinkaccountApiLatest = 1;

		public const int UserlogininfoApiLatest = 2;

		public const int UserlogininfoDisplaynameMaxLength = 32;

		public const int VerifyidtokenApiLatest = 1;

		public ConnectInterface()
		{
		}

		public ConnectInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyAuthExpiration(ref AddNotifyAuthExpirationOptions options, object clientData, OnAuthExpirationCallback notification)
		{
			AddNotifyAuthExpirationOptionsInternal addNotifyAuthExpirationOptionsInternal = default(AddNotifyAuthExpirationOptionsInternal);
			addNotifyAuthExpirationOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAuthExpirationCallbackInternal onAuthExpirationCallbackInternal = new OnAuthExpirationCallbackInternal(ConnectInterface.OnAuthExpirationCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notification, onAuthExpirationCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Connect_AddNotifyAuthExpiration(base.InnerHandle, ref addNotifyAuthExpirationOptionsInternal, zero, onAuthExpirationCallbackInternal);
			Helper.Dispose<AddNotifyAuthExpirationOptionsInternal>(ref addNotifyAuthExpirationOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLoginStatusChanged(ref AddNotifyLoginStatusChangedOptions options, object clientData, OnLoginStatusChangedCallback notification)
		{
			AddNotifyLoginStatusChangedOptionsInternal addNotifyLoginStatusChangedOptionsInternal = default(AddNotifyLoginStatusChangedOptionsInternal);
			addNotifyLoginStatusChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLoginStatusChangedCallbackInternal onLoginStatusChangedCallbackInternal = new OnLoginStatusChangedCallbackInternal(ConnectInterface.OnLoginStatusChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notification, onLoginStatusChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Connect_AddNotifyLoginStatusChanged(base.InnerHandle, ref addNotifyLoginStatusChangedOptionsInternal, zero, onLoginStatusChangedCallbackInternal);
			Helper.Dispose<AddNotifyLoginStatusChangedOptionsInternal>(ref addNotifyLoginStatusChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
		{
			CopyIdTokenOptionsInternal copyIdTokenOptionsInternal = default(CopyIdTokenOptionsInternal);
			copyIdTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Connect_CopyIdToken(base.InnerHandle, ref copyIdTokenOptionsInternal, ref zero);
			Helper.Dispose<CopyIdTokenOptionsInternal>(ref copyIdTokenOptionsInternal);
			Helper.Get<IdTokenInternal, IdToken>(zero, out outIdToken);
			if (outIdToken != null)
			{
				Bindings.EOS_Connect_IdToken_Release(zero);
			}
			return result;
		}

		public Result CopyProductUserExternalAccountByAccountId(ref CopyProductUserExternalAccountByAccountIdOptions options, out ExternalAccountInfo? outExternalAccountInfo)
		{
			CopyProductUserExternalAccountByAccountIdOptionsInternal copyProductUserExternalAccountByAccountIdOptionsInternal = default(CopyProductUserExternalAccountByAccountIdOptionsInternal);
			copyProductUserExternalAccountByAccountIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByAccountId(base.InnerHandle, ref copyProductUserExternalAccountByAccountIdOptionsInternal, ref zero);
			Helper.Dispose<CopyProductUserExternalAccountByAccountIdOptionsInternal>(ref copyProductUserExternalAccountByAccountIdOptionsInternal);
			Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(zero, out outExternalAccountInfo);
			if (outExternalAccountInfo != null)
			{
				Bindings.EOS_Connect_ExternalAccountInfo_Release(zero);
			}
			return result;
		}

		public Result CopyProductUserExternalAccountByAccountType(ref CopyProductUserExternalAccountByAccountTypeOptions options, out ExternalAccountInfo? outExternalAccountInfo)
		{
			CopyProductUserExternalAccountByAccountTypeOptionsInternal copyProductUserExternalAccountByAccountTypeOptionsInternal = default(CopyProductUserExternalAccountByAccountTypeOptionsInternal);
			copyProductUserExternalAccountByAccountTypeOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByAccountType(base.InnerHandle, ref copyProductUserExternalAccountByAccountTypeOptionsInternal, ref zero);
			Helper.Dispose<CopyProductUserExternalAccountByAccountTypeOptionsInternal>(ref copyProductUserExternalAccountByAccountTypeOptionsInternal);
			Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(zero, out outExternalAccountInfo);
			if (outExternalAccountInfo != null)
			{
				Bindings.EOS_Connect_ExternalAccountInfo_Release(zero);
			}
			return result;
		}

		public Result CopyProductUserExternalAccountByIndex(ref CopyProductUserExternalAccountByIndexOptions options, out ExternalAccountInfo? outExternalAccountInfo)
		{
			CopyProductUserExternalAccountByIndexOptionsInternal copyProductUserExternalAccountByIndexOptionsInternal = default(CopyProductUserExternalAccountByIndexOptionsInternal);
			copyProductUserExternalAccountByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByIndex(base.InnerHandle, ref copyProductUserExternalAccountByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyProductUserExternalAccountByIndexOptionsInternal>(ref copyProductUserExternalAccountByIndexOptionsInternal);
			Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(zero, out outExternalAccountInfo);
			if (outExternalAccountInfo != null)
			{
				Bindings.EOS_Connect_ExternalAccountInfo_Release(zero);
			}
			return result;
		}

		public Result CopyProductUserInfo(ref CopyProductUserInfoOptions options, out ExternalAccountInfo? outExternalAccountInfo)
		{
			CopyProductUserInfoOptionsInternal copyProductUserInfoOptionsInternal = default(CopyProductUserInfoOptionsInternal);
			copyProductUserInfoOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Connect_CopyProductUserInfo(base.InnerHandle, ref copyProductUserInfoOptionsInternal, ref zero);
			Helper.Dispose<CopyProductUserInfoOptionsInternal>(ref copyProductUserInfoOptionsInternal);
			Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(zero, out outExternalAccountInfo);
			if (outExternalAccountInfo != null)
			{
				Bindings.EOS_Connect_ExternalAccountInfo_Release(zero);
			}
			return result;
		}

		public void CreateDeviceId(ref CreateDeviceIdOptions options, object clientData, OnCreateDeviceIdCallback completionDelegate)
		{
			CreateDeviceIdOptionsInternal createDeviceIdOptionsInternal = default(CreateDeviceIdOptionsInternal);
			createDeviceIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnCreateDeviceIdCallbackInternal onCreateDeviceIdCallbackInternal = new OnCreateDeviceIdCallbackInternal(ConnectInterface.OnCreateDeviceIdCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onCreateDeviceIdCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_CreateDeviceId(base.InnerHandle, ref createDeviceIdOptionsInternal, zero, onCreateDeviceIdCallbackInternal);
			Helper.Dispose<CreateDeviceIdOptionsInternal>(ref createDeviceIdOptionsInternal);
		}

		public void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate)
		{
			CreateUserOptionsInternal createUserOptionsInternal = default(CreateUserOptionsInternal);
			createUserOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnCreateUserCallbackInternal onCreateUserCallbackInternal = new OnCreateUserCallbackInternal(ConnectInterface.OnCreateUserCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onCreateUserCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_CreateUser(base.InnerHandle, ref createUserOptionsInternal, zero, onCreateUserCallbackInternal);
			Helper.Dispose<CreateUserOptionsInternal>(ref createUserOptionsInternal);
		}

		public void DeleteDeviceId(ref DeleteDeviceIdOptions options, object clientData, OnDeleteDeviceIdCallback completionDelegate)
		{
			DeleteDeviceIdOptionsInternal deleteDeviceIdOptionsInternal = default(DeleteDeviceIdOptionsInternal);
			deleteDeviceIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDeleteDeviceIdCallbackInternal onDeleteDeviceIdCallbackInternal = new OnDeleteDeviceIdCallbackInternal(ConnectInterface.OnDeleteDeviceIdCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onDeleteDeviceIdCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_DeleteDeviceId(base.InnerHandle, ref deleteDeviceIdOptionsInternal, zero, onDeleteDeviceIdCallbackInternal);
			Helper.Dispose<DeleteDeviceIdOptionsInternal>(ref deleteDeviceIdOptionsInternal);
		}

		public ProductUserId GetExternalAccountMapping(ref GetExternalAccountMappingsOptions options)
		{
			GetExternalAccountMappingsOptionsInternal getExternalAccountMappingsOptionsInternal = default(GetExternalAccountMappingsOptionsInternal);
			getExternalAccountMappingsOptionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_Connect_GetExternalAccountMapping(base.InnerHandle, ref getExternalAccountMappingsOptionsInternal);
			Helper.Dispose<GetExternalAccountMappingsOptionsInternal>(ref getExternalAccountMappingsOptionsInternal);
			ProductUserId productUserId;
			Helper.Get<ProductUserId>(intPtr, out productUserId);
			return productUserId;
		}

		public ProductUserId GetLoggedInUserByIndex(int index)
		{
			ProductUserId productUserId;
			Helper.Get<ProductUserId>(Bindings.EOS_Connect_GetLoggedInUserByIndex(base.InnerHandle, index), out productUserId);
			return productUserId;
		}

		public int GetLoggedInUsersCount()
		{
			return Bindings.EOS_Connect_GetLoggedInUsersCount(base.InnerHandle);
		}

		public LoginStatus GetLoginStatus(ProductUserId localUserId)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(localUserId, ref zero);
			return Bindings.EOS_Connect_GetLoginStatus(base.InnerHandle, zero);
		}

		public uint GetProductUserExternalAccountCount(ref GetProductUserExternalAccountCountOptions options)
		{
			GetProductUserExternalAccountCountOptionsInternal getProductUserExternalAccountCountOptionsInternal = default(GetProductUserExternalAccountCountOptionsInternal);
			getProductUserExternalAccountCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Connect_GetProductUserExternalAccountCount(base.InnerHandle, ref getProductUserExternalAccountCountOptionsInternal);
			Helper.Dispose<GetProductUserExternalAccountCountOptionsInternal>(ref getProductUserExternalAccountCountOptionsInternal);
			return num;
		}

		public Result GetProductUserIdMapping(ref GetProductUserIdMappingOptions options, out Utf8String outBuffer)
		{
			GetProductUserIdMappingOptionsInternal getProductUserIdMappingOptionsInternal = default(GetProductUserIdMappingOptionsInternal);
			getProductUserIdMappingOptionsInternal.Set(ref options);
			int num = 257;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Connect_GetProductUserIdMapping(base.InnerHandle, ref getProductUserIdMappingOptionsInternal, intPtr, ref num);
			Helper.Dispose<GetProductUserIdMappingOptionsInternal>(ref getProductUserIdMappingOptionsInternal);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate)
		{
			LinkAccountOptionsInternal linkAccountOptionsInternal = default(LinkAccountOptionsInternal);
			linkAccountOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLinkAccountCallbackInternal onLinkAccountCallbackInternal = new OnLinkAccountCallbackInternal(ConnectInterface.OnLinkAccountCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLinkAccountCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_LinkAccount(base.InnerHandle, ref linkAccountOptionsInternal, zero, onLinkAccountCallbackInternal);
			Helper.Dispose<LinkAccountOptionsInternal>(ref linkAccountOptionsInternal);
		}

		public void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate)
		{
			LoginOptionsInternal loginOptionsInternal = default(LoginOptionsInternal);
			loginOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLoginCallbackInternal onLoginCallbackInternal = new OnLoginCallbackInternal(ConnectInterface.OnLoginCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLoginCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_Login(base.InnerHandle, ref loginOptionsInternal, zero, onLoginCallbackInternal);
			Helper.Dispose<LoginOptionsInternal>(ref loginOptionsInternal);
		}

		public void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate)
		{
			LogoutOptionsInternal logoutOptionsInternal = default(LogoutOptionsInternal);
			logoutOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLogoutCallbackInternal onLogoutCallbackInternal = new OnLogoutCallbackInternal(ConnectInterface.OnLogoutCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLogoutCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_Logout(base.InnerHandle, ref logoutOptionsInternal, zero, onLogoutCallbackInternal);
			Helper.Dispose<LogoutOptionsInternal>(ref logoutOptionsInternal);
		}

		public void QueryExternalAccountMappings(ref QueryExternalAccountMappingsOptions options, object clientData, OnQueryExternalAccountMappingsCallback completionDelegate)
		{
			QueryExternalAccountMappingsOptionsInternal queryExternalAccountMappingsOptionsInternal = default(QueryExternalAccountMappingsOptionsInternal);
			queryExternalAccountMappingsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryExternalAccountMappingsCallbackInternal onQueryExternalAccountMappingsCallbackInternal = new OnQueryExternalAccountMappingsCallbackInternal(ConnectInterface.OnQueryExternalAccountMappingsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryExternalAccountMappingsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_QueryExternalAccountMappings(base.InnerHandle, ref queryExternalAccountMappingsOptionsInternal, zero, onQueryExternalAccountMappingsCallbackInternal);
			Helper.Dispose<QueryExternalAccountMappingsOptionsInternal>(ref queryExternalAccountMappingsOptionsInternal);
		}

		public void QueryProductUserIdMappings(ref QueryProductUserIdMappingsOptions options, object clientData, OnQueryProductUserIdMappingsCallback completionDelegate)
		{
			QueryProductUserIdMappingsOptionsInternal queryProductUserIdMappingsOptionsInternal = default(QueryProductUserIdMappingsOptionsInternal);
			queryProductUserIdMappingsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryProductUserIdMappingsCallbackInternal onQueryProductUserIdMappingsCallbackInternal = new OnQueryProductUserIdMappingsCallbackInternal(ConnectInterface.OnQueryProductUserIdMappingsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryProductUserIdMappingsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_QueryProductUserIdMappings(base.InnerHandle, ref queryProductUserIdMappingsOptionsInternal, zero, onQueryProductUserIdMappingsCallbackInternal);
			Helper.Dispose<QueryProductUserIdMappingsOptionsInternal>(ref queryProductUserIdMappingsOptionsInternal);
		}

		public void RemoveNotifyAuthExpiration(ulong inId)
		{
			Bindings.EOS_Connect_RemoveNotifyAuthExpiration(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLoginStatusChanged(ulong inId)
		{
			Bindings.EOS_Connect_RemoveNotifyLoginStatusChanged(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void TransferDeviceIdAccount(ref TransferDeviceIdAccountOptions options, object clientData, OnTransferDeviceIdAccountCallback completionDelegate)
		{
			TransferDeviceIdAccountOptionsInternal transferDeviceIdAccountOptionsInternal = default(TransferDeviceIdAccountOptionsInternal);
			transferDeviceIdAccountOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnTransferDeviceIdAccountCallbackInternal onTransferDeviceIdAccountCallbackInternal = new OnTransferDeviceIdAccountCallbackInternal(ConnectInterface.OnTransferDeviceIdAccountCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onTransferDeviceIdAccountCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_TransferDeviceIdAccount(base.InnerHandle, ref transferDeviceIdAccountOptionsInternal, zero, onTransferDeviceIdAccountCallbackInternal);
			Helper.Dispose<TransferDeviceIdAccountOptionsInternal>(ref transferDeviceIdAccountOptionsInternal);
		}

		public void UnlinkAccount(ref UnlinkAccountOptions options, object clientData, OnUnlinkAccountCallback completionDelegate)
		{
			UnlinkAccountOptionsInternal unlinkAccountOptionsInternal = default(UnlinkAccountOptionsInternal);
			unlinkAccountOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUnlinkAccountCallbackInternal onUnlinkAccountCallbackInternal = new OnUnlinkAccountCallbackInternal(ConnectInterface.OnUnlinkAccountCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUnlinkAccountCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_UnlinkAccount(base.InnerHandle, ref unlinkAccountOptionsInternal, zero, onUnlinkAccountCallbackInternal);
			Helper.Dispose<UnlinkAccountOptionsInternal>(ref unlinkAccountOptionsInternal);
		}

		public void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate)
		{
			VerifyIdTokenOptionsInternal verifyIdTokenOptionsInternal = default(VerifyIdTokenOptionsInternal);
			verifyIdTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnVerifyIdTokenCallbackInternal onVerifyIdTokenCallbackInternal = new OnVerifyIdTokenCallbackInternal(ConnectInterface.OnVerifyIdTokenCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onVerifyIdTokenCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Connect_VerifyIdToken(base.InnerHandle, ref verifyIdTokenOptionsInternal, zero, onVerifyIdTokenCallbackInternal);
			Helper.Dispose<VerifyIdTokenOptionsInternal>(ref verifyIdTokenOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnAuthExpirationCallbackInternal))]
		internal static void OnAuthExpirationCallbackInternalImplementation(ref AuthExpirationCallbackInfoInternal data)
		{
			OnAuthExpirationCallback onAuthExpirationCallback;
			AuthExpirationCallbackInfo authExpirationCallbackInfo;
			if (Helper.TryGetCallback<AuthExpirationCallbackInfoInternal, OnAuthExpirationCallback, AuthExpirationCallbackInfo>(ref data, out onAuthExpirationCallback, out authExpirationCallbackInfo))
			{
				onAuthExpirationCallback(ref authExpirationCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnCreateDeviceIdCallbackInternal))]
		internal static void OnCreateDeviceIdCallbackInternalImplementation(ref CreateDeviceIdCallbackInfoInternal data)
		{
			OnCreateDeviceIdCallback onCreateDeviceIdCallback;
			CreateDeviceIdCallbackInfo createDeviceIdCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<CreateDeviceIdCallbackInfoInternal, OnCreateDeviceIdCallback, CreateDeviceIdCallbackInfo>(ref data, out onCreateDeviceIdCallback, out createDeviceIdCallbackInfo))
			{
				onCreateDeviceIdCallback(ref createDeviceIdCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnCreateUserCallbackInternal))]
		internal static void OnCreateUserCallbackInternalImplementation(ref CreateUserCallbackInfoInternal data)
		{
			OnCreateUserCallback onCreateUserCallback;
			CreateUserCallbackInfo createUserCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<CreateUserCallbackInfoInternal, OnCreateUserCallback, CreateUserCallbackInfo>(ref data, out onCreateUserCallback, out createUserCallbackInfo))
			{
				onCreateUserCallback(ref createUserCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnDeleteDeviceIdCallbackInternal))]
		internal static void OnDeleteDeviceIdCallbackInternalImplementation(ref DeleteDeviceIdCallbackInfoInternal data)
		{
			OnDeleteDeviceIdCallback onDeleteDeviceIdCallback;
			DeleteDeviceIdCallbackInfo deleteDeviceIdCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<DeleteDeviceIdCallbackInfoInternal, OnDeleteDeviceIdCallback, DeleteDeviceIdCallbackInfo>(ref data, out onDeleteDeviceIdCallback, out deleteDeviceIdCallbackInfo))
			{
				onDeleteDeviceIdCallback(ref deleteDeviceIdCallbackInfo);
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

		[MonoPInvokeCallback(typeof(OnQueryExternalAccountMappingsCallbackInternal))]
		internal static void OnQueryExternalAccountMappingsCallbackInternalImplementation(ref QueryExternalAccountMappingsCallbackInfoInternal data)
		{
			OnQueryExternalAccountMappingsCallback onQueryExternalAccountMappingsCallback;
			QueryExternalAccountMappingsCallbackInfo queryExternalAccountMappingsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryExternalAccountMappingsCallbackInfoInternal, OnQueryExternalAccountMappingsCallback, QueryExternalAccountMappingsCallbackInfo>(ref data, out onQueryExternalAccountMappingsCallback, out queryExternalAccountMappingsCallbackInfo))
			{
				onQueryExternalAccountMappingsCallback(ref queryExternalAccountMappingsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryProductUserIdMappingsCallbackInternal))]
		internal static void OnQueryProductUserIdMappingsCallbackInternalImplementation(ref QueryProductUserIdMappingsCallbackInfoInternal data)
		{
			OnQueryProductUserIdMappingsCallback onQueryProductUserIdMappingsCallback;
			QueryProductUserIdMappingsCallbackInfo queryProductUserIdMappingsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryProductUserIdMappingsCallbackInfoInternal, OnQueryProductUserIdMappingsCallback, QueryProductUserIdMappingsCallbackInfo>(ref data, out onQueryProductUserIdMappingsCallback, out queryProductUserIdMappingsCallbackInfo))
			{
				onQueryProductUserIdMappingsCallback(ref queryProductUserIdMappingsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnTransferDeviceIdAccountCallbackInternal))]
		internal static void OnTransferDeviceIdAccountCallbackInternalImplementation(ref TransferDeviceIdAccountCallbackInfoInternal data)
		{
			OnTransferDeviceIdAccountCallback onTransferDeviceIdAccountCallback;
			TransferDeviceIdAccountCallbackInfo transferDeviceIdAccountCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<TransferDeviceIdAccountCallbackInfoInternal, OnTransferDeviceIdAccountCallback, TransferDeviceIdAccountCallbackInfo>(ref data, out onTransferDeviceIdAccountCallback, out transferDeviceIdAccountCallbackInfo))
			{
				onTransferDeviceIdAccountCallback(ref transferDeviceIdAccountCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUnlinkAccountCallbackInternal))]
		internal static void OnUnlinkAccountCallbackInternalImplementation(ref UnlinkAccountCallbackInfoInternal data)
		{
			OnUnlinkAccountCallback onUnlinkAccountCallback;
			UnlinkAccountCallbackInfo unlinkAccountCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UnlinkAccountCallbackInfoInternal, OnUnlinkAccountCallback, UnlinkAccountCallbackInfo>(ref data, out onUnlinkAccountCallback, out unlinkAccountCallbackInfo))
			{
				onUnlinkAccountCallback(ref unlinkAccountCallbackInfo);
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
	}
}
