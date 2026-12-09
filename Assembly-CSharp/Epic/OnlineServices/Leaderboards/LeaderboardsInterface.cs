using System;

namespace Epic.OnlineServices.Leaderboards
{
	public sealed class LeaderboardsInterface : Handle
	{
		public const int CopyleaderboarddefinitionbyindexApiLatest = 1;

		public const int CopyleaderboarddefinitionbyleaderboardidApiLatest = 1;

		public const int CopyleaderboardrecordbyindexApiLatest = 2;

		public const int CopyleaderboardrecordbyuseridApiLatest = 2;

		public const int CopyleaderboarduserscorebyindexApiLatest = 1;

		public const int CopyleaderboarduserscorebyuseridApiLatest = 1;

		public const int DefinitionApiLatest = 1;

		public const int GetleaderboarddefinitioncountApiLatest = 1;

		public const int GetleaderboardrecordcountApiLatest = 1;

		public const int GetleaderboarduserscorecountApiLatest = 1;

		public const int LeaderboardrecordApiLatest = 2;

		public const int LeaderboarduserscoreApiLatest = 1;

		public const int QueryleaderboarddefinitionsApiLatest = 2;

		public const int QueryleaderboardranksApiLatest = 2;

		public const int QueryleaderboarduserscoresApiLatest = 2;

		public const int TimeUndefined = -1;

		public const int UserscoresquerystatinfoApiLatest = 1;

		public LeaderboardsInterface()
		{
		}

		public LeaderboardsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyLeaderboardDefinitionByIndex(ref CopyLeaderboardDefinitionByIndexOptions options, out Definition? outLeaderboardDefinition)
		{
			CopyLeaderboardDefinitionByIndexOptionsInternal copyLeaderboardDefinitionByIndexOptionsInternal = default(CopyLeaderboardDefinitionByIndexOptionsInternal);
			copyLeaderboardDefinitionByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardDefinitionByIndex(base.InnerHandle, ref copyLeaderboardDefinitionByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyLeaderboardDefinitionByIndexOptionsInternal>(ref copyLeaderboardDefinitionByIndexOptionsInternal);
			Helper.Get<DefinitionInternal, Definition>(zero, out outLeaderboardDefinition);
			if (outLeaderboardDefinition != null)
			{
				Bindings.EOS_Leaderboards_Definition_Release(zero);
			}
			return result;
		}

		public Result CopyLeaderboardDefinitionByLeaderboardId(ref CopyLeaderboardDefinitionByLeaderboardIdOptions options, out Definition? outLeaderboardDefinition)
		{
			CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal copyLeaderboardDefinitionByLeaderboardIdOptionsInternal = default(CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal);
			copyLeaderboardDefinitionByLeaderboardIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardDefinitionByLeaderboardId(base.InnerHandle, ref copyLeaderboardDefinitionByLeaderboardIdOptionsInternal, ref zero);
			Helper.Dispose<CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal>(ref copyLeaderboardDefinitionByLeaderboardIdOptionsInternal);
			Helper.Get<DefinitionInternal, Definition>(zero, out outLeaderboardDefinition);
			if (outLeaderboardDefinition != null)
			{
				Bindings.EOS_Leaderboards_Definition_Release(zero);
			}
			return result;
		}

		public Result CopyLeaderboardRecordByIndex(ref CopyLeaderboardRecordByIndexOptions options, out LeaderboardRecord? outLeaderboardRecord)
		{
			CopyLeaderboardRecordByIndexOptionsInternal copyLeaderboardRecordByIndexOptionsInternal = default(CopyLeaderboardRecordByIndexOptionsInternal);
			copyLeaderboardRecordByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardRecordByIndex(base.InnerHandle, ref copyLeaderboardRecordByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyLeaderboardRecordByIndexOptionsInternal>(ref copyLeaderboardRecordByIndexOptionsInternal);
			Helper.Get<LeaderboardRecordInternal, LeaderboardRecord>(zero, out outLeaderboardRecord);
			if (outLeaderboardRecord != null)
			{
				Bindings.EOS_Leaderboards_LeaderboardRecord_Release(zero);
			}
			return result;
		}

		public Result CopyLeaderboardRecordByUserId(ref CopyLeaderboardRecordByUserIdOptions options, out LeaderboardRecord? outLeaderboardRecord)
		{
			CopyLeaderboardRecordByUserIdOptionsInternal copyLeaderboardRecordByUserIdOptionsInternal = default(CopyLeaderboardRecordByUserIdOptionsInternal);
			copyLeaderboardRecordByUserIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardRecordByUserId(base.InnerHandle, ref copyLeaderboardRecordByUserIdOptionsInternal, ref zero);
			Helper.Dispose<CopyLeaderboardRecordByUserIdOptionsInternal>(ref copyLeaderboardRecordByUserIdOptionsInternal);
			Helper.Get<LeaderboardRecordInternal, LeaderboardRecord>(zero, out outLeaderboardRecord);
			if (outLeaderboardRecord != null)
			{
				Bindings.EOS_Leaderboards_LeaderboardRecord_Release(zero);
			}
			return result;
		}

		public Result CopyLeaderboardUserScoreByIndex(ref CopyLeaderboardUserScoreByIndexOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
		{
			CopyLeaderboardUserScoreByIndexOptionsInternal copyLeaderboardUserScoreByIndexOptionsInternal = default(CopyLeaderboardUserScoreByIndexOptionsInternal);
			copyLeaderboardUserScoreByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardUserScoreByIndex(base.InnerHandle, ref copyLeaderboardUserScoreByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyLeaderboardUserScoreByIndexOptionsInternal>(ref copyLeaderboardUserScoreByIndexOptionsInternal);
			Helper.Get<LeaderboardUserScoreInternal, LeaderboardUserScore>(zero, out outLeaderboardUserScore);
			if (outLeaderboardUserScore != null)
			{
				Bindings.EOS_Leaderboards_LeaderboardUserScore_Release(zero);
			}
			return result;
		}

		public Result CopyLeaderboardUserScoreByUserId(ref CopyLeaderboardUserScoreByUserIdOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
		{
			CopyLeaderboardUserScoreByUserIdOptionsInternal copyLeaderboardUserScoreByUserIdOptionsInternal = default(CopyLeaderboardUserScoreByUserIdOptionsInternal);
			copyLeaderboardUserScoreByUserIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardUserScoreByUserId(base.InnerHandle, ref copyLeaderboardUserScoreByUserIdOptionsInternal, ref zero);
			Helper.Dispose<CopyLeaderboardUserScoreByUserIdOptionsInternal>(ref copyLeaderboardUserScoreByUserIdOptionsInternal);
			Helper.Get<LeaderboardUserScoreInternal, LeaderboardUserScore>(zero, out outLeaderboardUserScore);
			if (outLeaderboardUserScore != null)
			{
				Bindings.EOS_Leaderboards_LeaderboardUserScore_Release(zero);
			}
			return result;
		}

		public uint GetLeaderboardDefinitionCount(ref GetLeaderboardDefinitionCountOptions options)
		{
			GetLeaderboardDefinitionCountOptionsInternal getLeaderboardDefinitionCountOptionsInternal = default(GetLeaderboardDefinitionCountOptionsInternal);
			getLeaderboardDefinitionCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Leaderboards_GetLeaderboardDefinitionCount(base.InnerHandle, ref getLeaderboardDefinitionCountOptionsInternal);
			Helper.Dispose<GetLeaderboardDefinitionCountOptionsInternal>(ref getLeaderboardDefinitionCountOptionsInternal);
			return num;
		}

		public uint GetLeaderboardRecordCount(ref GetLeaderboardRecordCountOptions options)
		{
			GetLeaderboardRecordCountOptionsInternal getLeaderboardRecordCountOptionsInternal = default(GetLeaderboardRecordCountOptionsInternal);
			getLeaderboardRecordCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Leaderboards_GetLeaderboardRecordCount(base.InnerHandle, ref getLeaderboardRecordCountOptionsInternal);
			Helper.Dispose<GetLeaderboardRecordCountOptionsInternal>(ref getLeaderboardRecordCountOptionsInternal);
			return num;
		}

		public uint GetLeaderboardUserScoreCount(ref GetLeaderboardUserScoreCountOptions options)
		{
			GetLeaderboardUserScoreCountOptionsInternal getLeaderboardUserScoreCountOptionsInternal = default(GetLeaderboardUserScoreCountOptionsInternal);
			getLeaderboardUserScoreCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Leaderboards_GetLeaderboardUserScoreCount(base.InnerHandle, ref getLeaderboardUserScoreCountOptionsInternal);
			Helper.Dispose<GetLeaderboardUserScoreCountOptionsInternal>(ref getLeaderboardUserScoreCountOptionsInternal);
			return num;
		}

		public void QueryLeaderboardDefinitions(ref QueryLeaderboardDefinitionsOptions options, object clientData, OnQueryLeaderboardDefinitionsCompleteCallback completionDelegate)
		{
			QueryLeaderboardDefinitionsOptionsInternal queryLeaderboardDefinitionsOptionsInternal = default(QueryLeaderboardDefinitionsOptionsInternal);
			queryLeaderboardDefinitionsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryLeaderboardDefinitionsCompleteCallbackInternal onQueryLeaderboardDefinitionsCompleteCallbackInternal = new OnQueryLeaderboardDefinitionsCompleteCallbackInternal(LeaderboardsInterface.OnQueryLeaderboardDefinitionsCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryLeaderboardDefinitionsCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Leaderboards_QueryLeaderboardDefinitions(base.InnerHandle, ref queryLeaderboardDefinitionsOptionsInternal, zero, onQueryLeaderboardDefinitionsCompleteCallbackInternal);
			Helper.Dispose<QueryLeaderboardDefinitionsOptionsInternal>(ref queryLeaderboardDefinitionsOptionsInternal);
		}

		public void QueryLeaderboardRanks(ref QueryLeaderboardRanksOptions options, object clientData, OnQueryLeaderboardRanksCompleteCallback completionDelegate)
		{
			QueryLeaderboardRanksOptionsInternal queryLeaderboardRanksOptionsInternal = default(QueryLeaderboardRanksOptionsInternal);
			queryLeaderboardRanksOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryLeaderboardRanksCompleteCallbackInternal onQueryLeaderboardRanksCompleteCallbackInternal = new OnQueryLeaderboardRanksCompleteCallbackInternal(LeaderboardsInterface.OnQueryLeaderboardRanksCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryLeaderboardRanksCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Leaderboards_QueryLeaderboardRanks(base.InnerHandle, ref queryLeaderboardRanksOptionsInternal, zero, onQueryLeaderboardRanksCompleteCallbackInternal);
			Helper.Dispose<QueryLeaderboardRanksOptionsInternal>(ref queryLeaderboardRanksOptionsInternal);
		}

		public void QueryLeaderboardUserScores(ref QueryLeaderboardUserScoresOptions options, object clientData, OnQueryLeaderboardUserScoresCompleteCallback completionDelegate)
		{
			QueryLeaderboardUserScoresOptionsInternal queryLeaderboardUserScoresOptionsInternal = default(QueryLeaderboardUserScoresOptionsInternal);
			queryLeaderboardUserScoresOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryLeaderboardUserScoresCompleteCallbackInternal onQueryLeaderboardUserScoresCompleteCallbackInternal = new OnQueryLeaderboardUserScoresCompleteCallbackInternal(LeaderboardsInterface.OnQueryLeaderboardUserScoresCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryLeaderboardUserScoresCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Leaderboards_QueryLeaderboardUserScores(base.InnerHandle, ref queryLeaderboardUserScoresOptionsInternal, zero, onQueryLeaderboardUserScoresCompleteCallbackInternal);
			Helper.Dispose<QueryLeaderboardUserScoresOptionsInternal>(ref queryLeaderboardUserScoresOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnQueryLeaderboardDefinitionsCompleteCallbackInternal))]
		internal static void OnQueryLeaderboardDefinitionsCompleteCallbackInternalImplementation(ref OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal data)
		{
			OnQueryLeaderboardDefinitionsCompleteCallback onQueryLeaderboardDefinitionsCompleteCallback;
			OnQueryLeaderboardDefinitionsCompleteCallbackInfo onQueryLeaderboardDefinitionsCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal, OnQueryLeaderboardDefinitionsCompleteCallback, OnQueryLeaderboardDefinitionsCompleteCallbackInfo>(ref data, out onQueryLeaderboardDefinitionsCompleteCallback, out onQueryLeaderboardDefinitionsCompleteCallbackInfo))
			{
				onQueryLeaderboardDefinitionsCompleteCallback(ref onQueryLeaderboardDefinitionsCompleteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryLeaderboardRanksCompleteCallbackInternal))]
		internal static void OnQueryLeaderboardRanksCompleteCallbackInternalImplementation(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data)
		{
			OnQueryLeaderboardRanksCompleteCallback onQueryLeaderboardRanksCompleteCallback;
			OnQueryLeaderboardRanksCompleteCallbackInfo onQueryLeaderboardRanksCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryLeaderboardRanksCompleteCallbackInfoInternal, OnQueryLeaderboardRanksCompleteCallback, OnQueryLeaderboardRanksCompleteCallbackInfo>(ref data, out onQueryLeaderboardRanksCompleteCallback, out onQueryLeaderboardRanksCompleteCallbackInfo))
			{
				onQueryLeaderboardRanksCompleteCallback(ref onQueryLeaderboardRanksCompleteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryLeaderboardUserScoresCompleteCallbackInternal))]
		internal static void OnQueryLeaderboardUserScoresCompleteCallbackInternalImplementation(ref OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal data)
		{
			OnQueryLeaderboardUserScoresCompleteCallback onQueryLeaderboardUserScoresCompleteCallback;
			OnQueryLeaderboardUserScoresCompleteCallbackInfo onQueryLeaderboardUserScoresCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal, OnQueryLeaderboardUserScoresCompleteCallback, OnQueryLeaderboardUserScoresCompleteCallbackInfo>(ref data, out onQueryLeaderboardUserScoresCompleteCallback, out onQueryLeaderboardUserScoresCompleteCallbackInfo))
			{
				onQueryLeaderboardUserScoresCompleteCallback(ref onQueryLeaderboardUserScoresCompleteCallbackInfo);
			}
		}
	}
}
