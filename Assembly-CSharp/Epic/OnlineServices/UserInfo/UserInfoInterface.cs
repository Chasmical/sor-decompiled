using System;

namespace Epic.OnlineServices.UserInfo
{
	public sealed class UserInfoInterface : Handle
	{
		public const int BestdisplaynameApiLatest = 1;

		public const int CopybestdisplaynameApiLatest = 1;

		public const int CopybestdisplaynamewithplatformApiLatest = 1;

		public const int CopyexternaluserinfobyaccountidApiLatest = 1;

		public const int CopyexternaluserinfobyaccounttypeApiLatest = 1;

		public const int CopyexternaluserinfobyindexApiLatest = 1;

		public const int CopyuserinfoApiLatest = 3;

		public const int ExternaluserinfoApiLatest = 2;

		public const int GetexternaluserinfocountApiLatest = 1;

		public const int GetlocalplatformtypeApiLatest = 1;

		public const int MaxDisplaynameCharacters = 16;

		public const int MaxDisplaynameUtf8Length = 64;

		public const int QueryuserinfoApiLatest = 1;

		public const int QueryuserinfobydisplaynameApiLatest = 1;

		public const int QueryuserinfobyexternalaccountApiLatest = 1;

		public UserInfoInterface()
		{
		}

		public UserInfoInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyBestDisplayName(ref CopyBestDisplayNameOptions options, out BestDisplayName? outBestDisplayName)
		{
			CopyBestDisplayNameOptionsInternal copyBestDisplayNameOptionsInternal = default(CopyBestDisplayNameOptionsInternal);
			copyBestDisplayNameOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_UserInfo_CopyBestDisplayName(base.InnerHandle, ref copyBestDisplayNameOptionsInternal, ref zero);
			Helper.Dispose<CopyBestDisplayNameOptionsInternal>(ref copyBestDisplayNameOptionsInternal);
			Helper.Get<BestDisplayNameInternal, BestDisplayName>(zero, out outBestDisplayName);
			if (outBestDisplayName != null)
			{
				Bindings.EOS_UserInfo_BestDisplayName_Release(zero);
			}
			return result;
		}

		public Result CopyBestDisplayNameWithPlatform(ref CopyBestDisplayNameWithPlatformOptions options, out BestDisplayName? outBestDisplayName)
		{
			CopyBestDisplayNameWithPlatformOptionsInternal copyBestDisplayNameWithPlatformOptionsInternal = default(CopyBestDisplayNameWithPlatformOptionsInternal);
			copyBestDisplayNameWithPlatformOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_UserInfo_CopyBestDisplayNameWithPlatform(base.InnerHandle, ref copyBestDisplayNameWithPlatformOptionsInternal, ref zero);
			Helper.Dispose<CopyBestDisplayNameWithPlatformOptionsInternal>(ref copyBestDisplayNameWithPlatformOptionsInternal);
			Helper.Get<BestDisplayNameInternal, BestDisplayName>(zero, out outBestDisplayName);
			if (outBestDisplayName != null)
			{
				Bindings.EOS_UserInfo_BestDisplayName_Release(zero);
			}
			return result;
		}

		public Result CopyExternalUserInfoByAccountId(ref CopyExternalUserInfoByAccountIdOptions options, out ExternalUserInfo? outExternalUserInfo)
		{
			CopyExternalUserInfoByAccountIdOptionsInternal copyExternalUserInfoByAccountIdOptionsInternal = default(CopyExternalUserInfoByAccountIdOptionsInternal);
			copyExternalUserInfoByAccountIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByAccountId(base.InnerHandle, ref copyExternalUserInfoByAccountIdOptionsInternal, ref zero);
			Helper.Dispose<CopyExternalUserInfoByAccountIdOptionsInternal>(ref copyExternalUserInfoByAccountIdOptionsInternal);
			Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(zero, out outExternalUserInfo);
			if (outExternalUserInfo != null)
			{
				Bindings.EOS_UserInfo_ExternalUserInfo_Release(zero);
			}
			return result;
		}

		public Result CopyExternalUserInfoByAccountType(ref CopyExternalUserInfoByAccountTypeOptions options, out ExternalUserInfo? outExternalUserInfo)
		{
			CopyExternalUserInfoByAccountTypeOptionsInternal copyExternalUserInfoByAccountTypeOptionsInternal = default(CopyExternalUserInfoByAccountTypeOptionsInternal);
			copyExternalUserInfoByAccountTypeOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByAccountType(base.InnerHandle, ref copyExternalUserInfoByAccountTypeOptionsInternal, ref zero);
			Helper.Dispose<CopyExternalUserInfoByAccountTypeOptionsInternal>(ref copyExternalUserInfoByAccountTypeOptionsInternal);
			Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(zero, out outExternalUserInfo);
			if (outExternalUserInfo != null)
			{
				Bindings.EOS_UserInfo_ExternalUserInfo_Release(zero);
			}
			return result;
		}

		public Result CopyExternalUserInfoByIndex(ref CopyExternalUserInfoByIndexOptions options, out ExternalUserInfo? outExternalUserInfo)
		{
			CopyExternalUserInfoByIndexOptionsInternal copyExternalUserInfoByIndexOptionsInternal = default(CopyExternalUserInfoByIndexOptionsInternal);
			copyExternalUserInfoByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByIndex(base.InnerHandle, ref copyExternalUserInfoByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyExternalUserInfoByIndexOptionsInternal>(ref copyExternalUserInfoByIndexOptionsInternal);
			Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(zero, out outExternalUserInfo);
			if (outExternalUserInfo != null)
			{
				Bindings.EOS_UserInfo_ExternalUserInfo_Release(zero);
			}
			return result;
		}

		public Result CopyUserInfo(ref CopyUserInfoOptions options, out UserInfoData? outUserInfo)
		{
			CopyUserInfoOptionsInternal copyUserInfoOptionsInternal = default(CopyUserInfoOptionsInternal);
			copyUserInfoOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_UserInfo_CopyUserInfo(base.InnerHandle, ref copyUserInfoOptionsInternal, ref zero);
			Helper.Dispose<CopyUserInfoOptionsInternal>(ref copyUserInfoOptionsInternal);
			Helper.Get<UserInfoDataInternal, UserInfoData>(zero, out outUserInfo);
			if (outUserInfo != null)
			{
				Bindings.EOS_UserInfo_Release(zero);
			}
			return result;
		}

		public uint GetExternalUserInfoCount(ref GetExternalUserInfoCountOptions options)
		{
			GetExternalUserInfoCountOptionsInternal getExternalUserInfoCountOptionsInternal = default(GetExternalUserInfoCountOptionsInternal);
			getExternalUserInfoCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_UserInfo_GetExternalUserInfoCount(base.InnerHandle, ref getExternalUserInfoCountOptionsInternal);
			Helper.Dispose<GetExternalUserInfoCountOptionsInternal>(ref getExternalUserInfoCountOptionsInternal);
			return num;
		}

		public uint GetLocalPlatformType(ref GetLocalPlatformTypeOptions options)
		{
			GetLocalPlatformTypeOptionsInternal getLocalPlatformTypeOptionsInternal = default(GetLocalPlatformTypeOptionsInternal);
			getLocalPlatformTypeOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_UserInfo_GetLocalPlatformType(base.InnerHandle, ref getLocalPlatformTypeOptionsInternal);
			Helper.Dispose<GetLocalPlatformTypeOptionsInternal>(ref getLocalPlatformTypeOptionsInternal);
			return num;
		}

		public void QueryUserInfo(ref QueryUserInfoOptions options, object clientData, OnQueryUserInfoCallback completionDelegate)
		{
			QueryUserInfoOptionsInternal queryUserInfoOptionsInternal = default(QueryUserInfoOptionsInternal);
			queryUserInfoOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryUserInfoCallbackInternal onQueryUserInfoCallbackInternal = new OnQueryUserInfoCallbackInternal(UserInfoInterface.OnQueryUserInfoCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryUserInfoCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_UserInfo_QueryUserInfo(base.InnerHandle, ref queryUserInfoOptionsInternal, zero, onQueryUserInfoCallbackInternal);
			Helper.Dispose<QueryUserInfoOptionsInternal>(ref queryUserInfoOptionsInternal);
		}

		public void QueryUserInfoByDisplayName(ref QueryUserInfoByDisplayNameOptions options, object clientData, OnQueryUserInfoByDisplayNameCallback completionDelegate)
		{
			QueryUserInfoByDisplayNameOptionsInternal queryUserInfoByDisplayNameOptionsInternal = default(QueryUserInfoByDisplayNameOptionsInternal);
			queryUserInfoByDisplayNameOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryUserInfoByDisplayNameCallbackInternal onQueryUserInfoByDisplayNameCallbackInternal = new OnQueryUserInfoByDisplayNameCallbackInternal(UserInfoInterface.OnQueryUserInfoByDisplayNameCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryUserInfoByDisplayNameCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_UserInfo_QueryUserInfoByDisplayName(base.InnerHandle, ref queryUserInfoByDisplayNameOptionsInternal, zero, onQueryUserInfoByDisplayNameCallbackInternal);
			Helper.Dispose<QueryUserInfoByDisplayNameOptionsInternal>(ref queryUserInfoByDisplayNameOptionsInternal);
		}

		public void QueryUserInfoByExternalAccount(ref QueryUserInfoByExternalAccountOptions options, object clientData, OnQueryUserInfoByExternalAccountCallback completionDelegate)
		{
			QueryUserInfoByExternalAccountOptionsInternal queryUserInfoByExternalAccountOptionsInternal = default(QueryUserInfoByExternalAccountOptionsInternal);
			queryUserInfoByExternalAccountOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryUserInfoByExternalAccountCallbackInternal onQueryUserInfoByExternalAccountCallbackInternal = new OnQueryUserInfoByExternalAccountCallbackInternal(UserInfoInterface.OnQueryUserInfoByExternalAccountCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryUserInfoByExternalAccountCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_UserInfo_QueryUserInfoByExternalAccount(base.InnerHandle, ref queryUserInfoByExternalAccountOptionsInternal, zero, onQueryUserInfoByExternalAccountCallbackInternal);
			Helper.Dispose<QueryUserInfoByExternalAccountOptionsInternal>(ref queryUserInfoByExternalAccountOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnQueryUserInfoByDisplayNameCallbackInternal))]
		internal static void OnQueryUserInfoByDisplayNameCallbackInternalImplementation(ref QueryUserInfoByDisplayNameCallbackInfoInternal data)
		{
			OnQueryUserInfoByDisplayNameCallback onQueryUserInfoByDisplayNameCallback;
			QueryUserInfoByDisplayNameCallbackInfo queryUserInfoByDisplayNameCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryUserInfoByDisplayNameCallbackInfoInternal, OnQueryUserInfoByDisplayNameCallback, QueryUserInfoByDisplayNameCallbackInfo>(ref data, out onQueryUserInfoByDisplayNameCallback, out queryUserInfoByDisplayNameCallbackInfo))
			{
				onQueryUserInfoByDisplayNameCallback(ref queryUserInfoByDisplayNameCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryUserInfoByExternalAccountCallbackInternal))]
		internal static void OnQueryUserInfoByExternalAccountCallbackInternalImplementation(ref QueryUserInfoByExternalAccountCallbackInfoInternal data)
		{
			OnQueryUserInfoByExternalAccountCallback onQueryUserInfoByExternalAccountCallback;
			QueryUserInfoByExternalAccountCallbackInfo queryUserInfoByExternalAccountCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryUserInfoByExternalAccountCallbackInfoInternal, OnQueryUserInfoByExternalAccountCallback, QueryUserInfoByExternalAccountCallbackInfo>(ref data, out onQueryUserInfoByExternalAccountCallback, out queryUserInfoByExternalAccountCallbackInfo))
			{
				onQueryUserInfoByExternalAccountCallback(ref queryUserInfoByExternalAccountCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryUserInfoCallbackInternal))]
		internal static void OnQueryUserInfoCallbackInternalImplementation(ref QueryUserInfoCallbackInfoInternal data)
		{
			OnQueryUserInfoCallback onQueryUserInfoCallback;
			QueryUserInfoCallbackInfo queryUserInfoCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryUserInfoCallbackInfoInternal, OnQueryUserInfoCallback, QueryUserInfoCallbackInfo>(ref data, out onQueryUserInfoCallback, out queryUserInfoCallbackInfo))
			{
				onQueryUserInfoCallback(ref queryUserInfoCallbackInfo);
			}
		}
	}
}
