using System;

namespace Epic.OnlineServices.Lobby
{
	public sealed class LobbySearch : Handle
	{
		public const int LobbysearchCopysearchresultbyindexApiLatest = 1;

		public const int LobbysearchFindApiLatest = 1;

		public const int LobbysearchGetsearchresultcountApiLatest = 1;

		public const int LobbysearchRemoveparameterApiLatest = 1;

		public const int LobbysearchSetlobbyidApiLatest = 1;

		public const int LobbysearchSetmaxresultsApiLatest = 1;

		public const int LobbysearchSetparameterApiLatest = 1;

		public const int LobbysearchSettargetuseridApiLatest = 1;

		public LobbySearch()
		{
		}

		public LobbySearch(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopySearchResultByIndex(ref LobbySearchCopySearchResultByIndexOptions options, out LobbyDetails outLobbyDetailsHandle)
		{
			LobbySearchCopySearchResultByIndexOptionsInternal lobbySearchCopySearchResultByIndexOptionsInternal = default(LobbySearchCopySearchResultByIndexOptionsInternal);
			lobbySearchCopySearchResultByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_LobbySearch_CopySearchResultByIndex(base.InnerHandle, ref lobbySearchCopySearchResultByIndexOptionsInternal, ref zero);
			Helper.Dispose<LobbySearchCopySearchResultByIndexOptionsInternal>(ref lobbySearchCopySearchResultByIndexOptionsInternal);
			Helper.Get<LobbyDetails>(zero, out outLobbyDetailsHandle);
			return result;
		}

		public void Find(ref LobbySearchFindOptions options, object clientData, LobbySearchOnFindCallback completionDelegate)
		{
			LobbySearchFindOptionsInternal lobbySearchFindOptionsInternal = default(LobbySearchFindOptionsInternal);
			lobbySearchFindOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			LobbySearchOnFindCallbackInternal lobbySearchOnFindCallbackInternal = new LobbySearchOnFindCallbackInternal(LobbySearch.OnFindCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, lobbySearchOnFindCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_LobbySearch_Find(base.InnerHandle, ref lobbySearchFindOptionsInternal, zero, lobbySearchOnFindCallbackInternal);
			Helper.Dispose<LobbySearchFindOptionsInternal>(ref lobbySearchFindOptionsInternal);
		}

		public uint GetSearchResultCount(ref LobbySearchGetSearchResultCountOptions options)
		{
			LobbySearchGetSearchResultCountOptionsInternal lobbySearchGetSearchResultCountOptionsInternal = default(LobbySearchGetSearchResultCountOptionsInternal);
			lobbySearchGetSearchResultCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_LobbySearch_GetSearchResultCount(base.InnerHandle, ref lobbySearchGetSearchResultCountOptionsInternal);
			Helper.Dispose<LobbySearchGetSearchResultCountOptionsInternal>(ref lobbySearchGetSearchResultCountOptionsInternal);
			return num;
		}

		public void Release()
		{
			Bindings.EOS_LobbySearch_Release(base.InnerHandle);
		}

		public Result RemoveParameter(ref LobbySearchRemoveParameterOptions options)
		{
			LobbySearchRemoveParameterOptionsInternal lobbySearchRemoveParameterOptionsInternal = default(LobbySearchRemoveParameterOptionsInternal);
			lobbySearchRemoveParameterOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbySearch_RemoveParameter(base.InnerHandle, ref lobbySearchRemoveParameterOptionsInternal);
			Helper.Dispose<LobbySearchRemoveParameterOptionsInternal>(ref lobbySearchRemoveParameterOptionsInternal);
			return result;
		}

		public Result SetLobbyId(ref LobbySearchSetLobbyIdOptions options)
		{
			LobbySearchSetLobbyIdOptionsInternal lobbySearchSetLobbyIdOptionsInternal = default(LobbySearchSetLobbyIdOptionsInternal);
			lobbySearchSetLobbyIdOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbySearch_SetLobbyId(base.InnerHandle, ref lobbySearchSetLobbyIdOptionsInternal);
			Helper.Dispose<LobbySearchSetLobbyIdOptionsInternal>(ref lobbySearchSetLobbyIdOptionsInternal);
			return result;
		}

		public Result SetMaxResults(ref LobbySearchSetMaxResultsOptions options)
		{
			LobbySearchSetMaxResultsOptionsInternal lobbySearchSetMaxResultsOptionsInternal = default(LobbySearchSetMaxResultsOptionsInternal);
			lobbySearchSetMaxResultsOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbySearch_SetMaxResults(base.InnerHandle, ref lobbySearchSetMaxResultsOptionsInternal);
			Helper.Dispose<LobbySearchSetMaxResultsOptionsInternal>(ref lobbySearchSetMaxResultsOptionsInternal);
			return result;
		}

		public Result SetParameter(ref LobbySearchSetParameterOptions options)
		{
			LobbySearchSetParameterOptionsInternal lobbySearchSetParameterOptionsInternal = default(LobbySearchSetParameterOptionsInternal);
			lobbySearchSetParameterOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbySearch_SetParameter(base.InnerHandle, ref lobbySearchSetParameterOptionsInternal);
			Helper.Dispose<LobbySearchSetParameterOptionsInternal>(ref lobbySearchSetParameterOptionsInternal);
			return result;
		}

		public Result SetTargetUserId(ref LobbySearchSetTargetUserIdOptions options)
		{
			LobbySearchSetTargetUserIdOptionsInternal lobbySearchSetTargetUserIdOptionsInternal = default(LobbySearchSetTargetUserIdOptionsInternal);
			lobbySearchSetTargetUserIdOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbySearch_SetTargetUserId(base.InnerHandle, ref lobbySearchSetTargetUserIdOptionsInternal);
			Helper.Dispose<LobbySearchSetTargetUserIdOptionsInternal>(ref lobbySearchSetTargetUserIdOptionsInternal);
			return result;
		}

		[MonoPInvokeCallback(typeof(LobbySearchOnFindCallbackInternal))]
		internal static void OnFindCallbackInternalImplementation(ref LobbySearchFindCallbackInfoInternal data)
		{
			LobbySearchOnFindCallback lobbySearchOnFindCallback;
			LobbySearchFindCallbackInfo lobbySearchFindCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<LobbySearchFindCallbackInfoInternal, LobbySearchOnFindCallback, LobbySearchFindCallbackInfo>(ref data, out lobbySearchOnFindCallback, out lobbySearchFindCallbackInfo))
			{
				lobbySearchOnFindCallback(ref lobbySearchFindCallbackInfo);
			}
		}
	}
}
