using System;

namespace Epic.OnlineServices.Achievements
{
	public sealed class AchievementsInterface : Handle
	{
		public const int AchievementUnlocktimeUndefined = -1;

		public const int AddnotifyachievementsunlockedApiLatest = 1;

		public const int Addnotifyachievementsunlockedv2ApiLatest = 2;

		public const int Copyachievementdefinitionv2ByachievementidApiLatest = 2;

		public const int Copyachievementdefinitionv2ByindexApiLatest = 2;

		public const int CopydefinitionbyachievementidApiLatest = 1;

		public const int CopydefinitionbyindexApiLatest = 1;

		public const int Copydefinitionv2ByachievementidApiLatest = 2;

		public const int Copydefinitionv2ByindexApiLatest = 2;

		public const int CopyplayerachievementbyachievementidApiLatest = 2;

		public const int CopyplayerachievementbyindexApiLatest = 2;

		public const int CopyunlockedachievementbyachievementidApiLatest = 1;

		public const int CopyunlockedachievementbyindexApiLatest = 1;

		public const int DefinitionApiLatest = 1;

		public const int Definitionv2ApiLatest = 2;

		public const int GetachievementdefinitioncountApiLatest = 1;

		public const int GetplayerachievementcountApiLatest = 1;

		public const int GetunlockedachievementcountApiLatest = 1;

		public const int PlayerachievementApiLatest = 2;

		public const int PlayerstatinfoApiLatest = 1;

		public const int QuerydefinitionsApiLatest = 3;

		public const int QueryplayerachievementsApiLatest = 2;

		public const int StatthresholdApiLatest = 1;

		public const int StatthresholdsApiLatest = 1;

		public const int UnlockachievementsApiLatest = 1;

		public const int UnlockedachievementApiLatest = 1;

		public AchievementsInterface()
		{
		}

		public AchievementsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyAchievementsUnlocked(ref AddNotifyAchievementsUnlockedOptions options, object clientData, OnAchievementsUnlockedCallback notificationFn)
		{
			AddNotifyAchievementsUnlockedOptionsInternal addNotifyAchievementsUnlockedOptionsInternal = default(AddNotifyAchievementsUnlockedOptionsInternal);
			addNotifyAchievementsUnlockedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAchievementsUnlockedCallbackInternal onAchievementsUnlockedCallbackInternal = new OnAchievementsUnlockedCallbackInternal(AchievementsInterface.OnAchievementsUnlockedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onAchievementsUnlockedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Achievements_AddNotifyAchievementsUnlocked(base.InnerHandle, ref addNotifyAchievementsUnlockedOptionsInternal, zero, onAchievementsUnlockedCallbackInternal);
			Helper.Dispose<AddNotifyAchievementsUnlockedOptionsInternal>(ref addNotifyAchievementsUnlockedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyAchievementsUnlockedV2(ref AddNotifyAchievementsUnlockedV2Options options, object clientData, OnAchievementsUnlockedCallbackV2 notificationFn)
		{
			AddNotifyAchievementsUnlockedV2OptionsInternal addNotifyAchievementsUnlockedV2OptionsInternal = default(AddNotifyAchievementsUnlockedV2OptionsInternal);
			addNotifyAchievementsUnlockedV2OptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAchievementsUnlockedCallbackV2Internal onAchievementsUnlockedCallbackV2Internal = new OnAchievementsUnlockedCallbackV2Internal(AchievementsInterface.OnAchievementsUnlockedCallbackV2InternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onAchievementsUnlockedCallbackV2Internal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Achievements_AddNotifyAchievementsUnlockedV2(base.InnerHandle, ref addNotifyAchievementsUnlockedV2OptionsInternal, zero, onAchievementsUnlockedCallbackV2Internal);
			Helper.Dispose<AddNotifyAchievementsUnlockedV2OptionsInternal>(ref addNotifyAchievementsUnlockedV2OptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result CopyAchievementDefinitionByAchievementId(ref CopyAchievementDefinitionByAchievementIdOptions options, out Definition? outDefinition)
		{
			CopyAchievementDefinitionByAchievementIdOptionsInternal copyAchievementDefinitionByAchievementIdOptionsInternal = default(CopyAchievementDefinitionByAchievementIdOptionsInternal);
			copyAchievementDefinitionByAchievementIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionByAchievementId(base.InnerHandle, ref copyAchievementDefinitionByAchievementIdOptionsInternal, ref zero);
			Helper.Dispose<CopyAchievementDefinitionByAchievementIdOptionsInternal>(ref copyAchievementDefinitionByAchievementIdOptionsInternal);
			Helper.Get<DefinitionInternal, Definition>(zero, out outDefinition);
			if (outDefinition != null)
			{
				Bindings.EOS_Achievements_Definition_Release(zero);
			}
			return result;
		}

		public Result CopyAchievementDefinitionByIndex(ref CopyAchievementDefinitionByIndexOptions options, out Definition? outDefinition)
		{
			CopyAchievementDefinitionByIndexOptionsInternal copyAchievementDefinitionByIndexOptionsInternal = default(CopyAchievementDefinitionByIndexOptionsInternal);
			copyAchievementDefinitionByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionByIndex(base.InnerHandle, ref copyAchievementDefinitionByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyAchievementDefinitionByIndexOptionsInternal>(ref copyAchievementDefinitionByIndexOptionsInternal);
			Helper.Get<DefinitionInternal, Definition>(zero, out outDefinition);
			if (outDefinition != null)
			{
				Bindings.EOS_Achievements_Definition_Release(zero);
			}
			return result;
		}

		public Result CopyAchievementDefinitionV2ByAchievementId(ref CopyAchievementDefinitionV2ByAchievementIdOptions options, out DefinitionV2? outDefinition)
		{
			CopyAchievementDefinitionV2ByAchievementIdOptionsInternal copyAchievementDefinitionV2ByAchievementIdOptionsInternal = default(CopyAchievementDefinitionV2ByAchievementIdOptionsInternal);
			copyAchievementDefinitionV2ByAchievementIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionV2ByAchievementId(base.InnerHandle, ref copyAchievementDefinitionV2ByAchievementIdOptionsInternal, ref zero);
			Helper.Dispose<CopyAchievementDefinitionV2ByAchievementIdOptionsInternal>(ref copyAchievementDefinitionV2ByAchievementIdOptionsInternal);
			Helper.Get<DefinitionV2Internal, DefinitionV2>(zero, out outDefinition);
			if (outDefinition != null)
			{
				Bindings.EOS_Achievements_DefinitionV2_Release(zero);
			}
			return result;
		}

		public Result CopyAchievementDefinitionV2ByIndex(ref CopyAchievementDefinitionV2ByIndexOptions options, out DefinitionV2? outDefinition)
		{
			CopyAchievementDefinitionV2ByIndexOptionsInternal copyAchievementDefinitionV2ByIndexOptionsInternal = default(CopyAchievementDefinitionV2ByIndexOptionsInternal);
			copyAchievementDefinitionV2ByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionV2ByIndex(base.InnerHandle, ref copyAchievementDefinitionV2ByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyAchievementDefinitionV2ByIndexOptionsInternal>(ref copyAchievementDefinitionV2ByIndexOptionsInternal);
			Helper.Get<DefinitionV2Internal, DefinitionV2>(zero, out outDefinition);
			if (outDefinition != null)
			{
				Bindings.EOS_Achievements_DefinitionV2_Release(zero);
			}
			return result;
		}

		public Result CopyPlayerAchievementByAchievementId(ref CopyPlayerAchievementByAchievementIdOptions options, out PlayerAchievement? outAchievement)
		{
			CopyPlayerAchievementByAchievementIdOptionsInternal copyPlayerAchievementByAchievementIdOptionsInternal = default(CopyPlayerAchievementByAchievementIdOptionsInternal);
			copyPlayerAchievementByAchievementIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Achievements_CopyPlayerAchievementByAchievementId(base.InnerHandle, ref copyPlayerAchievementByAchievementIdOptionsInternal, ref zero);
			Helper.Dispose<CopyPlayerAchievementByAchievementIdOptionsInternal>(ref copyPlayerAchievementByAchievementIdOptionsInternal);
			Helper.Get<PlayerAchievementInternal, PlayerAchievement>(zero, out outAchievement);
			if (outAchievement != null)
			{
				Bindings.EOS_Achievements_PlayerAchievement_Release(zero);
			}
			return result;
		}

		public Result CopyPlayerAchievementByIndex(ref CopyPlayerAchievementByIndexOptions options, out PlayerAchievement? outAchievement)
		{
			CopyPlayerAchievementByIndexOptionsInternal copyPlayerAchievementByIndexOptionsInternal = default(CopyPlayerAchievementByIndexOptionsInternal);
			copyPlayerAchievementByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Achievements_CopyPlayerAchievementByIndex(base.InnerHandle, ref copyPlayerAchievementByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyPlayerAchievementByIndexOptionsInternal>(ref copyPlayerAchievementByIndexOptionsInternal);
			Helper.Get<PlayerAchievementInternal, PlayerAchievement>(zero, out outAchievement);
			if (outAchievement != null)
			{
				Bindings.EOS_Achievements_PlayerAchievement_Release(zero);
			}
			return result;
		}

		public Result CopyUnlockedAchievementByAchievementId(ref CopyUnlockedAchievementByAchievementIdOptions options, out UnlockedAchievement? outAchievement)
		{
			CopyUnlockedAchievementByAchievementIdOptionsInternal copyUnlockedAchievementByAchievementIdOptionsInternal = default(CopyUnlockedAchievementByAchievementIdOptionsInternal);
			copyUnlockedAchievementByAchievementIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Achievements_CopyUnlockedAchievementByAchievementId(base.InnerHandle, ref copyUnlockedAchievementByAchievementIdOptionsInternal, ref zero);
			Helper.Dispose<CopyUnlockedAchievementByAchievementIdOptionsInternal>(ref copyUnlockedAchievementByAchievementIdOptionsInternal);
			Helper.Get<UnlockedAchievementInternal, UnlockedAchievement>(zero, out outAchievement);
			if (outAchievement != null)
			{
				Bindings.EOS_Achievements_UnlockedAchievement_Release(zero);
			}
			return result;
		}

		public Result CopyUnlockedAchievementByIndex(ref CopyUnlockedAchievementByIndexOptions options, out UnlockedAchievement? outAchievement)
		{
			CopyUnlockedAchievementByIndexOptionsInternal copyUnlockedAchievementByIndexOptionsInternal = default(CopyUnlockedAchievementByIndexOptionsInternal);
			copyUnlockedAchievementByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Achievements_CopyUnlockedAchievementByIndex(base.InnerHandle, ref copyUnlockedAchievementByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyUnlockedAchievementByIndexOptionsInternal>(ref copyUnlockedAchievementByIndexOptionsInternal);
			Helper.Get<UnlockedAchievementInternal, UnlockedAchievement>(zero, out outAchievement);
			if (outAchievement != null)
			{
				Bindings.EOS_Achievements_UnlockedAchievement_Release(zero);
			}
			return result;
		}

		public uint GetAchievementDefinitionCount(ref GetAchievementDefinitionCountOptions options)
		{
			GetAchievementDefinitionCountOptionsInternal getAchievementDefinitionCountOptionsInternal = default(GetAchievementDefinitionCountOptionsInternal);
			getAchievementDefinitionCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Achievements_GetAchievementDefinitionCount(base.InnerHandle, ref getAchievementDefinitionCountOptionsInternal);
			Helper.Dispose<GetAchievementDefinitionCountOptionsInternal>(ref getAchievementDefinitionCountOptionsInternal);
			return num;
		}

		public uint GetPlayerAchievementCount(ref GetPlayerAchievementCountOptions options)
		{
			GetPlayerAchievementCountOptionsInternal getPlayerAchievementCountOptionsInternal = default(GetPlayerAchievementCountOptionsInternal);
			getPlayerAchievementCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Achievements_GetPlayerAchievementCount(base.InnerHandle, ref getPlayerAchievementCountOptionsInternal);
			Helper.Dispose<GetPlayerAchievementCountOptionsInternal>(ref getPlayerAchievementCountOptionsInternal);
			return num;
		}

		public uint GetUnlockedAchievementCount(ref GetUnlockedAchievementCountOptions options)
		{
			GetUnlockedAchievementCountOptionsInternal getUnlockedAchievementCountOptionsInternal = default(GetUnlockedAchievementCountOptionsInternal);
			getUnlockedAchievementCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Achievements_GetUnlockedAchievementCount(base.InnerHandle, ref getUnlockedAchievementCountOptionsInternal);
			Helper.Dispose<GetUnlockedAchievementCountOptionsInternal>(ref getUnlockedAchievementCountOptionsInternal);
			return num;
		}

		public void QueryDefinitions(ref QueryDefinitionsOptions options, object clientData, OnQueryDefinitionsCompleteCallback completionDelegate)
		{
			QueryDefinitionsOptionsInternal queryDefinitionsOptionsInternal = default(QueryDefinitionsOptionsInternal);
			queryDefinitionsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryDefinitionsCompleteCallbackInternal onQueryDefinitionsCompleteCallbackInternal = new OnQueryDefinitionsCompleteCallbackInternal(AchievementsInterface.OnQueryDefinitionsCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryDefinitionsCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Achievements_QueryDefinitions(base.InnerHandle, ref queryDefinitionsOptionsInternal, zero, onQueryDefinitionsCompleteCallbackInternal);
			Helper.Dispose<QueryDefinitionsOptionsInternal>(ref queryDefinitionsOptionsInternal);
		}

		public void QueryPlayerAchievements(ref QueryPlayerAchievementsOptions options, object clientData, OnQueryPlayerAchievementsCompleteCallback completionDelegate)
		{
			QueryPlayerAchievementsOptionsInternal queryPlayerAchievementsOptionsInternal = default(QueryPlayerAchievementsOptionsInternal);
			queryPlayerAchievementsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryPlayerAchievementsCompleteCallbackInternal onQueryPlayerAchievementsCompleteCallbackInternal = new OnQueryPlayerAchievementsCompleteCallbackInternal(AchievementsInterface.OnQueryPlayerAchievementsCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryPlayerAchievementsCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Achievements_QueryPlayerAchievements(base.InnerHandle, ref queryPlayerAchievementsOptionsInternal, zero, onQueryPlayerAchievementsCompleteCallbackInternal);
			Helper.Dispose<QueryPlayerAchievementsOptionsInternal>(ref queryPlayerAchievementsOptionsInternal);
		}

		public void RemoveNotifyAchievementsUnlocked(ulong inId)
		{
			Bindings.EOS_Achievements_RemoveNotifyAchievementsUnlocked(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void UnlockAchievements(ref UnlockAchievementsOptions options, object clientData, OnUnlockAchievementsCompleteCallback completionDelegate)
		{
			UnlockAchievementsOptionsInternal unlockAchievementsOptionsInternal = default(UnlockAchievementsOptionsInternal);
			unlockAchievementsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUnlockAchievementsCompleteCallbackInternal onUnlockAchievementsCompleteCallbackInternal = new OnUnlockAchievementsCompleteCallbackInternal(AchievementsInterface.OnUnlockAchievementsCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUnlockAchievementsCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Achievements_UnlockAchievements(base.InnerHandle, ref unlockAchievementsOptionsInternal, zero, onUnlockAchievementsCompleteCallbackInternal);
			Helper.Dispose<UnlockAchievementsOptionsInternal>(ref unlockAchievementsOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackInternal))]
		internal static void OnAchievementsUnlockedCallbackInternalImplementation(ref OnAchievementsUnlockedCallbackInfoInternal data)
		{
			OnAchievementsUnlockedCallback onAchievementsUnlockedCallback;
			OnAchievementsUnlockedCallbackInfo onAchievementsUnlockedCallbackInfo;
			if (Helper.TryGetCallback<OnAchievementsUnlockedCallbackInfoInternal, OnAchievementsUnlockedCallback, OnAchievementsUnlockedCallbackInfo>(ref data, out onAchievementsUnlockedCallback, out onAchievementsUnlockedCallbackInfo))
			{
				onAchievementsUnlockedCallback(ref onAchievementsUnlockedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackV2Internal))]
		internal static void OnAchievementsUnlockedCallbackV2InternalImplementation(ref OnAchievementsUnlockedCallbackV2InfoInternal data)
		{
			OnAchievementsUnlockedCallbackV2 onAchievementsUnlockedCallbackV;
			OnAchievementsUnlockedCallbackV2Info onAchievementsUnlockedCallbackV2Info;
			if (Helper.TryGetCallback<OnAchievementsUnlockedCallbackV2InfoInternal, OnAchievementsUnlockedCallbackV2, OnAchievementsUnlockedCallbackV2Info>(ref data, out onAchievementsUnlockedCallbackV, out onAchievementsUnlockedCallbackV2Info))
			{
				onAchievementsUnlockedCallbackV(ref onAchievementsUnlockedCallbackV2Info);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryDefinitionsCompleteCallbackInternal))]
		internal static void OnQueryDefinitionsCompleteCallbackInternalImplementation(ref OnQueryDefinitionsCompleteCallbackInfoInternal data)
		{
			OnQueryDefinitionsCompleteCallback onQueryDefinitionsCompleteCallback;
			OnQueryDefinitionsCompleteCallbackInfo onQueryDefinitionsCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryDefinitionsCompleteCallbackInfoInternal, OnQueryDefinitionsCompleteCallback, OnQueryDefinitionsCompleteCallbackInfo>(ref data, out onQueryDefinitionsCompleteCallback, out onQueryDefinitionsCompleteCallbackInfo))
			{
				onQueryDefinitionsCompleteCallback(ref onQueryDefinitionsCompleteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryPlayerAchievementsCompleteCallbackInternal))]
		internal static void OnQueryPlayerAchievementsCompleteCallbackInternalImplementation(ref OnQueryPlayerAchievementsCompleteCallbackInfoInternal data)
		{
			OnQueryPlayerAchievementsCompleteCallback onQueryPlayerAchievementsCompleteCallback;
			OnQueryPlayerAchievementsCompleteCallbackInfo onQueryPlayerAchievementsCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnQueryPlayerAchievementsCompleteCallbackInfoInternal, OnQueryPlayerAchievementsCompleteCallback, OnQueryPlayerAchievementsCompleteCallbackInfo>(ref data, out onQueryPlayerAchievementsCompleteCallback, out onQueryPlayerAchievementsCompleteCallbackInfo))
			{
				onQueryPlayerAchievementsCompleteCallback(ref onQueryPlayerAchievementsCompleteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUnlockAchievementsCompleteCallbackInternal))]
		internal static void OnUnlockAchievementsCompleteCallbackInternalImplementation(ref OnUnlockAchievementsCompleteCallbackInfoInternal data)
		{
			OnUnlockAchievementsCompleteCallback onUnlockAchievementsCompleteCallback;
			OnUnlockAchievementsCompleteCallbackInfo onUnlockAchievementsCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnUnlockAchievementsCompleteCallbackInfoInternal, OnUnlockAchievementsCompleteCallback, OnUnlockAchievementsCompleteCallbackInfo>(ref data, out onUnlockAchievementsCompleteCallback, out onUnlockAchievementsCompleteCallbackInfo))
			{
				onUnlockAchievementsCompleteCallback(ref onUnlockAchievementsCompleteCallbackInfo);
			}
		}
	}
}
