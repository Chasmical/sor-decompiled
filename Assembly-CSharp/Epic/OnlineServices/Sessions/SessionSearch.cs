using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class SessionSearch : Handle
	{
		public const int SessionsearchCopysearchresultbyindexApiLatest = 1;

		public const int SessionsearchFindApiLatest = 2;

		public const int SessionsearchGetsearchresultcountApiLatest = 1;

		public const int SessionsearchRemoveparameterApiLatest = 1;

		public const int SessionsearchSetmaxsearchresultsApiLatest = 1;

		public const int SessionsearchSetparameterApiLatest = 1;

		public const int SessionsearchSetsessionidApiLatest = 1;

		public const int SessionsearchSettargetuseridApiLatest = 1;

		public SessionSearch()
		{
		}

		public SessionSearch(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopySearchResultByIndex(ref SessionSearchCopySearchResultByIndexOptions options, out SessionDetails outSessionHandle)
		{
			SessionSearchCopySearchResultByIndexOptionsInternal sessionSearchCopySearchResultByIndexOptionsInternal = default(SessionSearchCopySearchResultByIndexOptionsInternal);
			sessionSearchCopySearchResultByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_SessionSearch_CopySearchResultByIndex(base.InnerHandle, ref sessionSearchCopySearchResultByIndexOptionsInternal, ref zero);
			Helper.Dispose<SessionSearchCopySearchResultByIndexOptionsInternal>(ref sessionSearchCopySearchResultByIndexOptionsInternal);
			Helper.Get<SessionDetails>(zero, out outSessionHandle);
			return result;
		}

		public void Find(ref SessionSearchFindOptions options, object clientData, SessionSearchOnFindCallback completionDelegate)
		{
			SessionSearchFindOptionsInternal sessionSearchFindOptionsInternal = default(SessionSearchFindOptionsInternal);
			sessionSearchFindOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			SessionSearchOnFindCallbackInternal sessionSearchOnFindCallbackInternal = new SessionSearchOnFindCallbackInternal(SessionSearch.OnFindCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, sessionSearchOnFindCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_SessionSearch_Find(base.InnerHandle, ref sessionSearchFindOptionsInternal, zero, sessionSearchOnFindCallbackInternal);
			Helper.Dispose<SessionSearchFindOptionsInternal>(ref sessionSearchFindOptionsInternal);
		}

		public uint GetSearchResultCount(ref SessionSearchGetSearchResultCountOptions options)
		{
			SessionSearchGetSearchResultCountOptionsInternal sessionSearchGetSearchResultCountOptionsInternal = default(SessionSearchGetSearchResultCountOptionsInternal);
			sessionSearchGetSearchResultCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_SessionSearch_GetSearchResultCount(base.InnerHandle, ref sessionSearchGetSearchResultCountOptionsInternal);
			Helper.Dispose<SessionSearchGetSearchResultCountOptionsInternal>(ref sessionSearchGetSearchResultCountOptionsInternal);
			return num;
		}

		public void Release()
		{
			Bindings.EOS_SessionSearch_Release(base.InnerHandle);
		}

		public Result RemoveParameter(ref SessionSearchRemoveParameterOptions options)
		{
			SessionSearchRemoveParameterOptionsInternal sessionSearchRemoveParameterOptionsInternal = default(SessionSearchRemoveParameterOptionsInternal);
			sessionSearchRemoveParameterOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionSearch_RemoveParameter(base.InnerHandle, ref sessionSearchRemoveParameterOptionsInternal);
			Helper.Dispose<SessionSearchRemoveParameterOptionsInternal>(ref sessionSearchRemoveParameterOptionsInternal);
			return result;
		}

		public Result SetMaxResults(ref SessionSearchSetMaxResultsOptions options)
		{
			SessionSearchSetMaxResultsOptionsInternal sessionSearchSetMaxResultsOptionsInternal = default(SessionSearchSetMaxResultsOptionsInternal);
			sessionSearchSetMaxResultsOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionSearch_SetMaxResults(base.InnerHandle, ref sessionSearchSetMaxResultsOptionsInternal);
			Helper.Dispose<SessionSearchSetMaxResultsOptionsInternal>(ref sessionSearchSetMaxResultsOptionsInternal);
			return result;
		}

		public Result SetParameter(ref SessionSearchSetParameterOptions options)
		{
			SessionSearchSetParameterOptionsInternal sessionSearchSetParameterOptionsInternal = default(SessionSearchSetParameterOptionsInternal);
			sessionSearchSetParameterOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionSearch_SetParameter(base.InnerHandle, ref sessionSearchSetParameterOptionsInternal);
			Helper.Dispose<SessionSearchSetParameterOptionsInternal>(ref sessionSearchSetParameterOptionsInternal);
			return result;
		}

		public Result SetSessionId(ref SessionSearchSetSessionIdOptions options)
		{
			SessionSearchSetSessionIdOptionsInternal sessionSearchSetSessionIdOptionsInternal = default(SessionSearchSetSessionIdOptionsInternal);
			sessionSearchSetSessionIdOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionSearch_SetSessionId(base.InnerHandle, ref sessionSearchSetSessionIdOptionsInternal);
			Helper.Dispose<SessionSearchSetSessionIdOptionsInternal>(ref sessionSearchSetSessionIdOptionsInternal);
			return result;
		}

		public Result SetTargetUserId(ref SessionSearchSetTargetUserIdOptions options)
		{
			SessionSearchSetTargetUserIdOptionsInternal sessionSearchSetTargetUserIdOptionsInternal = default(SessionSearchSetTargetUserIdOptionsInternal);
			sessionSearchSetTargetUserIdOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionSearch_SetTargetUserId(base.InnerHandle, ref sessionSearchSetTargetUserIdOptionsInternal);
			Helper.Dispose<SessionSearchSetTargetUserIdOptionsInternal>(ref sessionSearchSetTargetUserIdOptionsInternal);
			return result;
		}

		[MonoPInvokeCallback(typeof(SessionSearchOnFindCallbackInternal))]
		internal static void OnFindCallbackInternalImplementation(ref SessionSearchFindCallbackInfoInternal data)
		{
			SessionSearchOnFindCallback sessionSearchOnFindCallback;
			SessionSearchFindCallbackInfo sessionSearchFindCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<SessionSearchFindCallbackInfoInternal, SessionSearchOnFindCallback, SessionSearchFindCallbackInfo>(ref data, out sessionSearchOnFindCallback, out sessionSearchFindCallbackInfo))
			{
				sessionSearchOnFindCallback(ref sessionSearchFindCallbackInfo);
			}
		}
	}
}
