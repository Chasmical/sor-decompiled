using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class ActiveSession : Handle
	{
		public const int ActivesessionCopyinfoApiLatest = 1;

		public const int ActivesessionGetregisteredplayerbyindexApiLatest = 1;

		public const int ActivesessionGetregisteredplayercountApiLatest = 1;

		public const int ActivesessionInfoApiLatest = 1;

		public ActiveSession()
		{
		}

		public ActiveSession(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyInfo(ref ActiveSessionCopyInfoOptions options, out ActiveSessionInfo? outActiveSessionInfo)
		{
			ActiveSessionCopyInfoOptionsInternal activeSessionCopyInfoOptionsInternal = default(ActiveSessionCopyInfoOptionsInternal);
			activeSessionCopyInfoOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_ActiveSession_CopyInfo(base.InnerHandle, ref activeSessionCopyInfoOptionsInternal, ref zero);
			Helper.Dispose<ActiveSessionCopyInfoOptionsInternal>(ref activeSessionCopyInfoOptionsInternal);
			Helper.Get<ActiveSessionInfoInternal, ActiveSessionInfo>(zero, out outActiveSessionInfo);
			if (outActiveSessionInfo != null)
			{
				Bindings.EOS_ActiveSession_Info_Release(zero);
			}
			return result;
		}

		public ProductUserId GetRegisteredPlayerByIndex(ref ActiveSessionGetRegisteredPlayerByIndexOptions options)
		{
			ActiveSessionGetRegisteredPlayerByIndexOptionsInternal activeSessionGetRegisteredPlayerByIndexOptionsInternal = default(ActiveSessionGetRegisteredPlayerByIndexOptionsInternal);
			activeSessionGetRegisteredPlayerByIndexOptionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_ActiveSession_GetRegisteredPlayerByIndex(base.InnerHandle, ref activeSessionGetRegisteredPlayerByIndexOptionsInternal);
			Helper.Dispose<ActiveSessionGetRegisteredPlayerByIndexOptionsInternal>(ref activeSessionGetRegisteredPlayerByIndexOptionsInternal);
			ProductUserId productUserId;
			Helper.Get<ProductUserId>(intPtr, out productUserId);
			return productUserId;
		}

		public uint GetRegisteredPlayerCount(ref ActiveSessionGetRegisteredPlayerCountOptions options)
		{
			ActiveSessionGetRegisteredPlayerCountOptionsInternal activeSessionGetRegisteredPlayerCountOptionsInternal = default(ActiveSessionGetRegisteredPlayerCountOptionsInternal);
			activeSessionGetRegisteredPlayerCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_ActiveSession_GetRegisteredPlayerCount(base.InnerHandle, ref activeSessionGetRegisteredPlayerCountOptionsInternal);
			Helper.Dispose<ActiveSessionGetRegisteredPlayerCountOptionsInternal>(ref activeSessionGetRegisteredPlayerCountOptionsInternal);
			return num;
		}

		public void Release()
		{
			Bindings.EOS_ActiveSession_Release(base.InnerHandle);
		}
	}
}
