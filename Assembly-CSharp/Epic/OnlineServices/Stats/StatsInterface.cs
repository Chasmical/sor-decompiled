using System;

namespace Epic.OnlineServices.Stats
{
	public sealed class StatsInterface : Handle
	{
		public const int CopystatbyindexApiLatest = 1;

		public const int CopystatbynameApiLatest = 1;

		public const int GetstatcountApiLatest = 1;

		public const int GetstatscountApiLatest = 1;

		public const int IngestdataApiLatest = 1;

		public const int IngeststatApiLatest = 3;

		public const int MaxIngestStats = 3000;

		public const int MaxQueryStats = 1000;

		public const int QuerystatsApiLatest = 3;

		public const int StatApiLatest = 1;

		public const int TimeUndefined = -1;

		public StatsInterface()
		{
		}

		public StatsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyStatByIndex(ref CopyStatByIndexOptions options, out Stat? outStat)
		{
			CopyStatByIndexOptionsInternal copyStatByIndexOptionsInternal = default(CopyStatByIndexOptionsInternal);
			copyStatByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Stats_CopyStatByIndex(base.InnerHandle, ref copyStatByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyStatByIndexOptionsInternal>(ref copyStatByIndexOptionsInternal);
			Helper.Get<StatInternal, Stat>(zero, out outStat);
			if (outStat != null)
			{
				Bindings.EOS_Stats_Stat_Release(zero);
			}
			return result;
		}

		public Result CopyStatByName(ref CopyStatByNameOptions options, out Stat? outStat)
		{
			CopyStatByNameOptionsInternal copyStatByNameOptionsInternal = default(CopyStatByNameOptionsInternal);
			copyStatByNameOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Stats_CopyStatByName(base.InnerHandle, ref copyStatByNameOptionsInternal, ref zero);
			Helper.Dispose<CopyStatByNameOptionsInternal>(ref copyStatByNameOptionsInternal);
			Helper.Get<StatInternal, Stat>(zero, out outStat);
			if (outStat != null)
			{
				Bindings.EOS_Stats_Stat_Release(zero);
			}
			return result;
		}

		public uint GetStatsCount(ref GetStatCountOptions options)
		{
			GetStatCountOptionsInternal getStatCountOptionsInternal = default(GetStatCountOptionsInternal);
			getStatCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Stats_GetStatsCount(base.InnerHandle, ref getStatCountOptionsInternal);
			Helper.Dispose<GetStatCountOptionsInternal>(ref getStatCountOptionsInternal);
			return num;
		}

		public void IngestStat(ref IngestStatOptions options, object clientData, OnIngestStatCompleteCallback completionDelegate)
		{
			IngestStatOptionsInternal ingestStatOptionsInternal = default(IngestStatOptionsInternal);
			ingestStatOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnIngestStatCompleteCallbackInternal onIngestStatCompleteCallbackInternal = new OnIngestStatCompleteCallbackInternal(StatsInterface.OnIngestStatCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onIngestStatCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Stats_IngestStat(base.InnerHandle, ref ingestStatOptionsInternal, zero, onIngestStatCompleteCallbackInternal);
			Helper.Dispose<IngestStatOptionsInternal>(ref ingestStatOptionsInternal);
		}

		public void QueryStats(ref QueryStatsOptions options, object clientData, OnQueryStatsCompleteCallback completionDelegate)
		{
			QueryStatsOptionsInternal queryStatsOptionsInternal = default(QueryStatsOptionsInternal);
			queryStatsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryStatsCompleteCallbackInternal onQueryStatsCompleteCallbackInternal = new OnQueryStatsCompleteCallbackInternal(StatsInterface.OnQueryStatsCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryStatsCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Stats_QueryStats(base.InnerHandle, ref queryStatsOptionsInternal, zero, onQueryStatsCompleteCallbackInternal);
			Helper.Dispose<QueryStatsOptionsInternal>(ref queryStatsOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnIngestStatCompleteCallbackInternal))]
		internal static void OnIngestStatCompleteCallbackInternalImplementation(ref IngestStatCompleteCallbackInfoInternal data)
		{
			OnIngestStatCompleteCallback onIngestStatCompleteCallback;
			IngestStatCompleteCallbackInfo ingestStatCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<IngestStatCompleteCallbackInfoInternal, OnIngestStatCompleteCallback, IngestStatCompleteCallbackInfo>(ref data, out onIngestStatCompleteCallback, out ingestStatCompleteCallbackInfo))
			{
				onIngestStatCompleteCallback(ref ingestStatCompleteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryStatsCompleteCallbackInternal))]
		internal static void OnQueryStatsCompleteCallbackInternalImplementation(ref OnQueryStatsCompleteCallbackInfoInternal data)
		{
			OnQueryStatsCompleteCallback onQueryStatsCompleteCallback;
			OnQueryStatsCompleteCallbackInfo onQueryStatsCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryStatsCompleteCallbackInfoInternal, OnQueryStatsCompleteCallback, OnQueryStatsCompleteCallbackInfo>(ref data, out onQueryStatsCompleteCallback, out onQueryStatsCompleteCallbackInfo))
			{
				onQueryStatsCompleteCallback(ref onQueryStatsCompleteCallbackInfo);
			}
		}
	}
}
