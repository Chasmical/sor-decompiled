using System;

namespace Epic.OnlineServices.UI
{
	public sealed class UIInterface : Handle
	{
		public const int AcknowledgecorrelationidApiLatest = 1;

		public const int AcknowledgeeventidApiLatest = 1;

		public const int AddnotifydisplaysettingsupdatedApiLatest = 1;

		public const int AddnotifymemorymonitorApiLatest = 1;

		public const int AddnotifymemorymonitoroptionsApiLatest = 1;

		public const int EventidInvalid = 0;

		public const int GetfriendsexclusiveinputApiLatest = 1;

		public const int GetfriendsvisibleApiLatest = 1;

		public const int GettogglefriendsbuttonApiLatest = 1;

		public const int GettogglefriendskeyApiLatest = 1;

		public const int HidefriendsApiLatest = 1;

		public const int IssocialoverlaypausedApiLatest = 1;

		public const int MemorymonitorcallbackinfoApiLatest = 1;

		public const int PausesocialoverlayApiLatest = 1;

		public const int PrepresentApiLatest = 1;

		public const int RectApiLatest = 1;

		public const int ReportinputstateApiLatest = 2;

		public const int SetdisplaypreferenceApiLatest = 1;

		public const int SettogglefriendsbuttonApiLatest = 1;

		public const int SettogglefriendskeyApiLatest = 1;

		public const int ShowblockplayerApiLatest = 1;

		public const int ShowfriendsApiLatest = 1;

		public const int ShownativeprofileApiLatest = 1;

		public const int ShowreportplayerApiLatest = 1;

		public UIInterface()
		{
		}

		public UIInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result AcknowledgeEventId(ref AcknowledgeEventIdOptions options)
		{
			AcknowledgeEventIdOptionsInternal acknowledgeEventIdOptionsInternal = default(AcknowledgeEventIdOptionsInternal);
			acknowledgeEventIdOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_UI_AcknowledgeEventId(base.InnerHandle, ref acknowledgeEventIdOptionsInternal);
			Helper.Dispose<AcknowledgeEventIdOptionsInternal>(ref acknowledgeEventIdOptionsInternal);
			return result;
		}

		public ulong AddNotifyDisplaySettingsUpdated(ref AddNotifyDisplaySettingsUpdatedOptions options, object clientData, OnDisplaySettingsUpdatedCallback notificationFn)
		{
			AddNotifyDisplaySettingsUpdatedOptionsInternal addNotifyDisplaySettingsUpdatedOptionsInternal = default(AddNotifyDisplaySettingsUpdatedOptionsInternal);
			addNotifyDisplaySettingsUpdatedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDisplaySettingsUpdatedCallbackInternal onDisplaySettingsUpdatedCallbackInternal = new OnDisplaySettingsUpdatedCallbackInternal(UIInterface.OnDisplaySettingsUpdatedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onDisplaySettingsUpdatedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_UI_AddNotifyDisplaySettingsUpdated(base.InnerHandle, ref addNotifyDisplaySettingsUpdatedOptionsInternal, zero, onDisplaySettingsUpdatedCallbackInternal);
			Helper.Dispose<AddNotifyDisplaySettingsUpdatedOptionsInternal>(ref addNotifyDisplaySettingsUpdatedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyMemoryMonitor(ref AddNotifyMemoryMonitorOptions options, object clientData, OnMemoryMonitorCallback notificationFn)
		{
			AddNotifyMemoryMonitorOptionsInternal addNotifyMemoryMonitorOptionsInternal = default(AddNotifyMemoryMonitorOptionsInternal);
			addNotifyMemoryMonitorOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnMemoryMonitorCallbackInternal onMemoryMonitorCallbackInternal = new OnMemoryMonitorCallbackInternal(UIInterface.OnMemoryMonitorCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onMemoryMonitorCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_UI_AddNotifyMemoryMonitor(base.InnerHandle, ref addNotifyMemoryMonitorOptionsInternal, zero, onMemoryMonitorCallbackInternal);
			Helper.Dispose<AddNotifyMemoryMonitorOptionsInternal>(ref addNotifyMemoryMonitorOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public bool GetFriendsExclusiveInput(ref GetFriendsExclusiveInputOptions options)
		{
			GetFriendsExclusiveInputOptionsInternal getFriendsExclusiveInputOptionsInternal = default(GetFriendsExclusiveInputOptionsInternal);
			getFriendsExclusiveInputOptionsInternal.Set(ref options);
			int num = Bindings.EOS_UI_GetFriendsExclusiveInput(base.InnerHandle, ref getFriendsExclusiveInputOptionsInternal);
			Helper.Dispose<GetFriendsExclusiveInputOptionsInternal>(ref getFriendsExclusiveInputOptionsInternal);
			bool flag;
			Helper.Get(num, out flag);
			return flag;
		}

		public bool GetFriendsVisible(ref GetFriendsVisibleOptions options)
		{
			GetFriendsVisibleOptionsInternal getFriendsVisibleOptionsInternal = default(GetFriendsVisibleOptionsInternal);
			getFriendsVisibleOptionsInternal.Set(ref options);
			int num = Bindings.EOS_UI_GetFriendsVisible(base.InnerHandle, ref getFriendsVisibleOptionsInternal);
			Helper.Dispose<GetFriendsVisibleOptionsInternal>(ref getFriendsVisibleOptionsInternal);
			bool flag;
			Helper.Get(num, out flag);
			return flag;
		}

		public NotificationLocation GetNotificationLocationPreference()
		{
			return Bindings.EOS_UI_GetNotificationLocationPreference(base.InnerHandle);
		}

		public InputStateButtonFlags GetToggleFriendsButton(ref GetToggleFriendsButtonOptions options)
		{
			GetToggleFriendsButtonOptionsInternal getToggleFriendsButtonOptionsInternal = default(GetToggleFriendsButtonOptionsInternal);
			getToggleFriendsButtonOptionsInternal.Set(ref options);
			InputStateButtonFlags inputStateButtonFlags = Bindings.EOS_UI_GetToggleFriendsButton(base.InnerHandle, ref getToggleFriendsButtonOptionsInternal);
			Helper.Dispose<GetToggleFriendsButtonOptionsInternal>(ref getToggleFriendsButtonOptionsInternal);
			return inputStateButtonFlags;
		}

		public KeyCombination GetToggleFriendsKey(ref GetToggleFriendsKeyOptions options)
		{
			GetToggleFriendsKeyOptionsInternal getToggleFriendsKeyOptionsInternal = default(GetToggleFriendsKeyOptionsInternal);
			getToggleFriendsKeyOptionsInternal.Set(ref options);
			KeyCombination keyCombination = Bindings.EOS_UI_GetToggleFriendsKey(base.InnerHandle, ref getToggleFriendsKeyOptionsInternal);
			Helper.Dispose<GetToggleFriendsKeyOptionsInternal>(ref getToggleFriendsKeyOptionsInternal);
			return keyCombination;
		}

		public void HideFriends(ref HideFriendsOptions options, object clientData, OnHideFriendsCallback completionDelegate)
		{
			HideFriendsOptionsInternal hideFriendsOptionsInternal = default(HideFriendsOptionsInternal);
			hideFriendsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnHideFriendsCallbackInternal onHideFriendsCallbackInternal = new OnHideFriendsCallbackInternal(UIInterface.OnHideFriendsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onHideFriendsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_UI_HideFriends(base.InnerHandle, ref hideFriendsOptionsInternal, zero, onHideFriendsCallbackInternal);
			Helper.Dispose<HideFriendsOptionsInternal>(ref hideFriendsOptionsInternal);
		}

		public bool IsSocialOverlayPaused(ref IsSocialOverlayPausedOptions options)
		{
			IsSocialOverlayPausedOptionsInternal isSocialOverlayPausedOptionsInternal = default(IsSocialOverlayPausedOptionsInternal);
			isSocialOverlayPausedOptionsInternal.Set(ref options);
			int num = Bindings.EOS_UI_IsSocialOverlayPaused(base.InnerHandle, ref isSocialOverlayPausedOptionsInternal);
			Helper.Dispose<IsSocialOverlayPausedOptionsInternal>(ref isSocialOverlayPausedOptionsInternal);
			bool flag;
			Helper.Get(num, out flag);
			return flag;
		}

		public bool IsValidButtonCombination(InputStateButtonFlags buttonCombination)
		{
			bool flag;
			Helper.Get(Bindings.EOS_UI_IsValidButtonCombination(base.InnerHandle, buttonCombination), out flag);
			return flag;
		}

		public bool IsValidKeyCombination(KeyCombination keyCombination)
		{
			bool flag;
			Helper.Get(Bindings.EOS_UI_IsValidKeyCombination(base.InnerHandle, keyCombination), out flag);
			return flag;
		}

		public Result PauseSocialOverlay(ref PauseSocialOverlayOptions options)
		{
			PauseSocialOverlayOptionsInternal pauseSocialOverlayOptionsInternal = default(PauseSocialOverlayOptionsInternal);
			pauseSocialOverlayOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_UI_PauseSocialOverlay(base.InnerHandle, ref pauseSocialOverlayOptionsInternal);
			Helper.Dispose<PauseSocialOverlayOptionsInternal>(ref pauseSocialOverlayOptionsInternal);
			return result;
		}

		public Result PrePresent(ref PrePresentOptions options)
		{
			PrePresentOptionsInternal prePresentOptionsInternal = default(PrePresentOptionsInternal);
			prePresentOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_UI_PrePresent(base.InnerHandle, ref prePresentOptionsInternal);
			Helper.Dispose<PrePresentOptionsInternal>(ref prePresentOptionsInternal);
			return result;
		}

		public void RemoveNotifyDisplaySettingsUpdated(ulong id)
		{
			Bindings.EOS_UI_RemoveNotifyDisplaySettingsUpdated(base.InnerHandle, id);
			Helper.RemoveCallbackByNotificationId(id);
		}

		public void RemoveNotifyMemoryMonitor(ulong id)
		{
			Bindings.EOS_UI_RemoveNotifyMemoryMonitor(base.InnerHandle, id);
			Helper.RemoveCallbackByNotificationId(id);
		}

		public Result ReportInputState(ref ReportInputStateOptions options)
		{
			ReportInputStateOptionsInternal reportInputStateOptionsInternal = default(ReportInputStateOptionsInternal);
			reportInputStateOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_UI_ReportInputState(base.InnerHandle, ref reportInputStateOptionsInternal);
			Helper.Dispose<ReportInputStateOptionsInternal>(ref reportInputStateOptionsInternal);
			return result;
		}

		public Result SetDisplayPreference(ref SetDisplayPreferenceOptions options)
		{
			SetDisplayPreferenceOptionsInternal setDisplayPreferenceOptionsInternal = default(SetDisplayPreferenceOptionsInternal);
			setDisplayPreferenceOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_UI_SetDisplayPreference(base.InnerHandle, ref setDisplayPreferenceOptionsInternal);
			Helper.Dispose<SetDisplayPreferenceOptionsInternal>(ref setDisplayPreferenceOptionsInternal);
			return result;
		}

		public Result SetToggleFriendsButton(ref SetToggleFriendsButtonOptions options)
		{
			SetToggleFriendsButtonOptionsInternal setToggleFriendsButtonOptionsInternal = default(SetToggleFriendsButtonOptionsInternal);
			setToggleFriendsButtonOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_UI_SetToggleFriendsButton(base.InnerHandle, ref setToggleFriendsButtonOptionsInternal);
			Helper.Dispose<SetToggleFriendsButtonOptionsInternal>(ref setToggleFriendsButtonOptionsInternal);
			return result;
		}

		public Result SetToggleFriendsKey(ref SetToggleFriendsKeyOptions options)
		{
			SetToggleFriendsKeyOptionsInternal setToggleFriendsKeyOptionsInternal = default(SetToggleFriendsKeyOptionsInternal);
			setToggleFriendsKeyOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_UI_SetToggleFriendsKey(base.InnerHandle, ref setToggleFriendsKeyOptionsInternal);
			Helper.Dispose<SetToggleFriendsKeyOptionsInternal>(ref setToggleFriendsKeyOptionsInternal);
			return result;
		}

		public void ShowBlockPlayer(ref ShowBlockPlayerOptions options, object clientData, OnShowBlockPlayerCallback completionDelegate)
		{
			ShowBlockPlayerOptionsInternal showBlockPlayerOptionsInternal = default(ShowBlockPlayerOptionsInternal);
			showBlockPlayerOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnShowBlockPlayerCallbackInternal onShowBlockPlayerCallbackInternal = new OnShowBlockPlayerCallbackInternal(UIInterface.OnShowBlockPlayerCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onShowBlockPlayerCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_UI_ShowBlockPlayer(base.InnerHandle, ref showBlockPlayerOptionsInternal, zero, onShowBlockPlayerCallbackInternal);
			Helper.Dispose<ShowBlockPlayerOptionsInternal>(ref showBlockPlayerOptionsInternal);
		}

		public void ShowFriends(ref ShowFriendsOptions options, object clientData, OnShowFriendsCallback completionDelegate)
		{
			ShowFriendsOptionsInternal showFriendsOptionsInternal = default(ShowFriendsOptionsInternal);
			showFriendsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnShowFriendsCallbackInternal onShowFriendsCallbackInternal = new OnShowFriendsCallbackInternal(UIInterface.OnShowFriendsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onShowFriendsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_UI_ShowFriends(base.InnerHandle, ref showFriendsOptionsInternal, zero, onShowFriendsCallbackInternal);
			Helper.Dispose<ShowFriendsOptionsInternal>(ref showFriendsOptionsInternal);
		}

		public void ShowNativeProfile(ref ShowNativeProfileOptions options, object clientData, OnShowNativeProfileCallback completionDelegate)
		{
			ShowNativeProfileOptionsInternal showNativeProfileOptionsInternal = default(ShowNativeProfileOptionsInternal);
			showNativeProfileOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnShowNativeProfileCallbackInternal onShowNativeProfileCallbackInternal = new OnShowNativeProfileCallbackInternal(UIInterface.OnShowNativeProfileCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onShowNativeProfileCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_UI_ShowNativeProfile(base.InnerHandle, ref showNativeProfileOptionsInternal, zero, onShowNativeProfileCallbackInternal);
			Helper.Dispose<ShowNativeProfileOptionsInternal>(ref showNativeProfileOptionsInternal);
		}

		public void ShowReportPlayer(ref ShowReportPlayerOptions options, object clientData, OnShowReportPlayerCallback completionDelegate)
		{
			ShowReportPlayerOptionsInternal showReportPlayerOptionsInternal = default(ShowReportPlayerOptionsInternal);
			showReportPlayerOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnShowReportPlayerCallbackInternal onShowReportPlayerCallbackInternal = new OnShowReportPlayerCallbackInternal(UIInterface.OnShowReportPlayerCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onShowReportPlayerCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_UI_ShowReportPlayer(base.InnerHandle, ref showReportPlayerOptionsInternal, zero, onShowReportPlayerCallbackInternal);
			Helper.Dispose<ShowReportPlayerOptionsInternal>(ref showReportPlayerOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnDisplaySettingsUpdatedCallbackInternal))]
		internal static void OnDisplaySettingsUpdatedCallbackInternalImplementation(ref OnDisplaySettingsUpdatedCallbackInfoInternal data)
		{
			OnDisplaySettingsUpdatedCallback onDisplaySettingsUpdatedCallback;
			OnDisplaySettingsUpdatedCallbackInfo onDisplaySettingsUpdatedCallbackInfo;
			if (Helper.TryGetCallback<OnDisplaySettingsUpdatedCallbackInfoInternal, OnDisplaySettingsUpdatedCallback, OnDisplaySettingsUpdatedCallbackInfo>(ref data, out onDisplaySettingsUpdatedCallback, out onDisplaySettingsUpdatedCallbackInfo))
			{
				onDisplaySettingsUpdatedCallback(ref onDisplaySettingsUpdatedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnHideFriendsCallbackInternal))]
		internal static void OnHideFriendsCallbackInternalImplementation(ref HideFriendsCallbackInfoInternal data)
		{
			OnHideFriendsCallback onHideFriendsCallback;
			HideFriendsCallbackInfo hideFriendsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<HideFriendsCallbackInfoInternal, OnHideFriendsCallback, HideFriendsCallbackInfo>(ref data, out onHideFriendsCallback, out hideFriendsCallbackInfo))
			{
				onHideFriendsCallback(ref hideFriendsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnMemoryMonitorCallbackInternal))]
		internal static void OnMemoryMonitorCallbackInternalImplementation(ref MemoryMonitorCallbackInfoInternal data)
		{
			OnMemoryMonitorCallback onMemoryMonitorCallback;
			MemoryMonitorCallbackInfo memoryMonitorCallbackInfo;
			if (Helper.TryGetCallback<MemoryMonitorCallbackInfoInternal, OnMemoryMonitorCallback, MemoryMonitorCallbackInfo>(ref data, out onMemoryMonitorCallback, out memoryMonitorCallbackInfo))
			{
				onMemoryMonitorCallback(ref memoryMonitorCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnShowBlockPlayerCallbackInternal))]
		internal static void OnShowBlockPlayerCallbackInternalImplementation(ref OnShowBlockPlayerCallbackInfoInternal data)
		{
			OnShowBlockPlayerCallback onShowBlockPlayerCallback;
			OnShowBlockPlayerCallbackInfo onShowBlockPlayerCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnShowBlockPlayerCallbackInfoInternal, OnShowBlockPlayerCallback, OnShowBlockPlayerCallbackInfo>(ref data, out onShowBlockPlayerCallback, out onShowBlockPlayerCallbackInfo))
			{
				onShowBlockPlayerCallback(ref onShowBlockPlayerCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnShowFriendsCallbackInternal))]
		internal static void OnShowFriendsCallbackInternalImplementation(ref ShowFriendsCallbackInfoInternal data)
		{
			OnShowFriendsCallback onShowFriendsCallback;
			ShowFriendsCallbackInfo showFriendsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<ShowFriendsCallbackInfoInternal, OnShowFriendsCallback, ShowFriendsCallbackInfo>(ref data, out onShowFriendsCallback, out showFriendsCallbackInfo))
			{
				onShowFriendsCallback(ref showFriendsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnShowNativeProfileCallbackInternal))]
		internal static void OnShowNativeProfileCallbackInternalImplementation(ref ShowNativeProfileCallbackInfoInternal data)
		{
			OnShowNativeProfileCallback onShowNativeProfileCallback;
			ShowNativeProfileCallbackInfo showNativeProfileCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<ShowNativeProfileCallbackInfoInternal, OnShowNativeProfileCallback, ShowNativeProfileCallbackInfo>(ref data, out onShowNativeProfileCallback, out showNativeProfileCallbackInfo))
			{
				onShowNativeProfileCallback(ref showNativeProfileCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnShowReportPlayerCallbackInternal))]
		internal static void OnShowReportPlayerCallbackInternalImplementation(ref OnShowReportPlayerCallbackInfoInternal data)
		{
			OnShowReportPlayerCallback onShowReportPlayerCallback;
			OnShowReportPlayerCallbackInfo onShowReportPlayerCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<OnShowReportPlayerCallbackInfoInternal, OnShowReportPlayerCallback, OnShowReportPlayerCallbackInfo>(ref data, out onShowReportPlayerCallback, out onShowReportPlayerCallbackInfo))
			{
				onShowReportPlayerCallback(ref onShowReportPlayerCallbackInfo);
			}
		}
	}
}
