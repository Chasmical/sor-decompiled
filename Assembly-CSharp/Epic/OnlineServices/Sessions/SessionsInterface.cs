using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class SessionsInterface : Handle
	{
		public const int AddnotifyjoinsessionacceptedApiLatest = 1;

		public const int AddnotifyleavesessionrequestedApiLatest = 1;

		public const int AddnotifysendsessionnativeinviterequestedApiLatest = 1;

		public const int AddnotifysessioninviteacceptedApiLatest = 1;

		public const int AddnotifysessioninvitereceivedApiLatest = 1;

		public const int AddnotifysessioninviterejectedApiLatest = 1;

		public const int AttributedataApiLatest = 1;

		public const int CopyactivesessionhandleApiLatest = 1;

		public const int CopysessionhandlebyinviteidApiLatest = 1;

		public const int CopysessionhandlebyuieventidApiLatest = 1;

		public const int CopysessionhandleforpresenceApiLatest = 1;

		public const int CreatesessionmodificationApiLatest = 5;

		public const int CreatesessionsearchApiLatest = 1;

		public const int DestroysessionApiLatest = 1;

		public const int DumpsessionstateApiLatest = 1;

		public const int EndsessionApiLatest = 1;

		public const int GetinvitecountApiLatest = 1;

		public const int GetinviteidbyindexApiLatest = 1;

		public const int InviteidMaxLength = 64;

		public const int IsuserinsessionApiLatest = 1;

		public const int JoinsessionApiLatest = 2;

		public const int MaxSearchResults = 200;

		public const int Maxregisteredplayers = 1000;

		public const int QueryinvitesApiLatest = 1;

		public const int RegisterplayersApiLatest = 3;

		public const int RejectinviteApiLatest = 1;

		public static readonly Utf8String SearchBucketId = "bucket";

		public static readonly Utf8String SearchEmptyServersOnly = "emptyonly";

		public static readonly Utf8String SearchMinslotsavailable = "minslotsavailable";

		public static readonly Utf8String SearchNonemptyServersOnly = "nonemptyonly";

		public const int SendinviteApiLatest = 1;

		public const int SessionattributeApiLatest = 1;

		public const int SessionattributedataApiLatest = 1;

		public const int StartsessionApiLatest = 1;

		public const int UnregisterplayersApiLatest = 2;

		public const int UpdatesessionApiLatest = 1;

		public const int UpdatesessionmodificationApiLatest = 1;

		public SessionsInterface()
		{
		}

		public SessionsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyJoinSessionAccepted(ref AddNotifyJoinSessionAcceptedOptions options, object clientData, OnJoinSessionAcceptedCallback notificationFn)
		{
			AddNotifyJoinSessionAcceptedOptionsInternal addNotifyJoinSessionAcceptedOptionsInternal = default(AddNotifyJoinSessionAcceptedOptionsInternal);
			addNotifyJoinSessionAcceptedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnJoinSessionAcceptedCallbackInternal onJoinSessionAcceptedCallbackInternal = new OnJoinSessionAcceptedCallbackInternal(SessionsInterface.OnJoinSessionAcceptedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onJoinSessionAcceptedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Sessions_AddNotifyJoinSessionAccepted(base.InnerHandle, ref addNotifyJoinSessionAcceptedOptionsInternal, zero, onJoinSessionAcceptedCallbackInternal);
			Helper.Dispose<AddNotifyJoinSessionAcceptedOptionsInternal>(ref addNotifyJoinSessionAcceptedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLeaveSessionRequested(ref AddNotifyLeaveSessionRequestedOptions options, object clientData, OnLeaveSessionRequestedCallback notificationFn)
		{
			AddNotifyLeaveSessionRequestedOptionsInternal addNotifyLeaveSessionRequestedOptionsInternal = default(AddNotifyLeaveSessionRequestedOptionsInternal);
			addNotifyLeaveSessionRequestedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLeaveSessionRequestedCallbackInternal onLeaveSessionRequestedCallbackInternal = new OnLeaveSessionRequestedCallbackInternal(SessionsInterface.OnLeaveSessionRequestedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onLeaveSessionRequestedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Sessions_AddNotifyLeaveSessionRequested(base.InnerHandle, ref addNotifyLeaveSessionRequestedOptionsInternal, zero, onLeaveSessionRequestedCallbackInternal);
			Helper.Dispose<AddNotifyLeaveSessionRequestedOptionsInternal>(ref addNotifyLeaveSessionRequestedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifySendSessionNativeInviteRequested(ref AddNotifySendSessionNativeInviteRequestedOptions options, object clientData, OnSendSessionNativeInviteRequestedCallback notificationFn)
		{
			AddNotifySendSessionNativeInviteRequestedOptionsInternal addNotifySendSessionNativeInviteRequestedOptionsInternal = default(AddNotifySendSessionNativeInviteRequestedOptionsInternal);
			addNotifySendSessionNativeInviteRequestedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendSessionNativeInviteRequestedCallbackInternal onSendSessionNativeInviteRequestedCallbackInternal = new OnSendSessionNativeInviteRequestedCallbackInternal(SessionsInterface.OnSendSessionNativeInviteRequestedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onSendSessionNativeInviteRequestedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Sessions_AddNotifySendSessionNativeInviteRequested(base.InnerHandle, ref addNotifySendSessionNativeInviteRequestedOptionsInternal, zero, onSendSessionNativeInviteRequestedCallbackInternal);
			Helper.Dispose<AddNotifySendSessionNativeInviteRequestedOptionsInternal>(ref addNotifySendSessionNativeInviteRequestedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifySessionInviteAccepted(ref AddNotifySessionInviteAcceptedOptions options, object clientData, OnSessionInviteAcceptedCallback notificationFn)
		{
			AddNotifySessionInviteAcceptedOptionsInternal addNotifySessionInviteAcceptedOptionsInternal = default(AddNotifySessionInviteAcceptedOptionsInternal);
			addNotifySessionInviteAcceptedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSessionInviteAcceptedCallbackInternal onSessionInviteAcceptedCallbackInternal = new OnSessionInviteAcceptedCallbackInternal(SessionsInterface.OnSessionInviteAcceptedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onSessionInviteAcceptedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Sessions_AddNotifySessionInviteAccepted(base.InnerHandle, ref addNotifySessionInviteAcceptedOptionsInternal, zero, onSessionInviteAcceptedCallbackInternal);
			Helper.Dispose<AddNotifySessionInviteAcceptedOptionsInternal>(ref addNotifySessionInviteAcceptedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifySessionInviteReceived(ref AddNotifySessionInviteReceivedOptions options, object clientData, OnSessionInviteReceivedCallback notificationFn)
		{
			AddNotifySessionInviteReceivedOptionsInternal addNotifySessionInviteReceivedOptionsInternal = default(AddNotifySessionInviteReceivedOptionsInternal);
			addNotifySessionInviteReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSessionInviteReceivedCallbackInternal onSessionInviteReceivedCallbackInternal = new OnSessionInviteReceivedCallbackInternal(SessionsInterface.OnSessionInviteReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onSessionInviteReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Sessions_AddNotifySessionInviteReceived(base.InnerHandle, ref addNotifySessionInviteReceivedOptionsInternal, zero, onSessionInviteReceivedCallbackInternal);
			Helper.Dispose<AddNotifySessionInviteReceivedOptionsInternal>(ref addNotifySessionInviteReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifySessionInviteRejected(ref AddNotifySessionInviteRejectedOptions options, object clientData, OnSessionInviteRejectedCallback notificationFn)
		{
			AddNotifySessionInviteRejectedOptionsInternal addNotifySessionInviteRejectedOptionsInternal = default(AddNotifySessionInviteRejectedOptionsInternal);
			addNotifySessionInviteRejectedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSessionInviteRejectedCallbackInternal onSessionInviteRejectedCallbackInternal = new OnSessionInviteRejectedCallbackInternal(SessionsInterface.OnSessionInviteRejectedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onSessionInviteRejectedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Sessions_AddNotifySessionInviteRejected(base.InnerHandle, ref addNotifySessionInviteRejectedOptionsInternal, zero, onSessionInviteRejectedCallbackInternal);
			Helper.Dispose<AddNotifySessionInviteRejectedOptionsInternal>(ref addNotifySessionInviteRejectedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result CopyActiveSessionHandle(ref CopyActiveSessionHandleOptions options, out ActiveSession outSessionHandle)
		{
			CopyActiveSessionHandleOptionsInternal copyActiveSessionHandleOptionsInternal = default(CopyActiveSessionHandleOptionsInternal);
			copyActiveSessionHandleOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Sessions_CopyActiveSessionHandle(base.InnerHandle, ref copyActiveSessionHandleOptionsInternal, ref zero);
			Helper.Dispose<CopyActiveSessionHandleOptionsInternal>(ref copyActiveSessionHandleOptionsInternal);
			Helper.Get<ActiveSession>(zero, out outSessionHandle);
			return result;
		}

		public Result CopySessionHandleByInviteId(ref CopySessionHandleByInviteIdOptions options, out SessionDetails outSessionHandle)
		{
			CopySessionHandleByInviteIdOptionsInternal copySessionHandleByInviteIdOptionsInternal = default(CopySessionHandleByInviteIdOptionsInternal);
			copySessionHandleByInviteIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Sessions_CopySessionHandleByInviteId(base.InnerHandle, ref copySessionHandleByInviteIdOptionsInternal, ref zero);
			Helper.Dispose<CopySessionHandleByInviteIdOptionsInternal>(ref copySessionHandleByInviteIdOptionsInternal);
			Helper.Get<SessionDetails>(zero, out outSessionHandle);
			return result;
		}

		public Result CopySessionHandleByUiEventId(ref CopySessionHandleByUiEventIdOptions options, out SessionDetails outSessionHandle)
		{
			CopySessionHandleByUiEventIdOptionsInternal copySessionHandleByUiEventIdOptionsInternal = default(CopySessionHandleByUiEventIdOptionsInternal);
			copySessionHandleByUiEventIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Sessions_CopySessionHandleByUiEventId(base.InnerHandle, ref copySessionHandleByUiEventIdOptionsInternal, ref zero);
			Helper.Dispose<CopySessionHandleByUiEventIdOptionsInternal>(ref copySessionHandleByUiEventIdOptionsInternal);
			Helper.Get<SessionDetails>(zero, out outSessionHandle);
			return result;
		}

		public Result CopySessionHandleForPresence(ref CopySessionHandleForPresenceOptions options, out SessionDetails outSessionHandle)
		{
			CopySessionHandleForPresenceOptionsInternal copySessionHandleForPresenceOptionsInternal = default(CopySessionHandleForPresenceOptionsInternal);
			copySessionHandleForPresenceOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Sessions_CopySessionHandleForPresence(base.InnerHandle, ref copySessionHandleForPresenceOptionsInternal, ref zero);
			Helper.Dispose<CopySessionHandleForPresenceOptionsInternal>(ref copySessionHandleForPresenceOptionsInternal);
			Helper.Get<SessionDetails>(zero, out outSessionHandle);
			return result;
		}

		public Result CreateSessionModification(ref CreateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
		{
			CreateSessionModificationOptionsInternal createSessionModificationOptionsInternal = default(CreateSessionModificationOptionsInternal);
			createSessionModificationOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Sessions_CreateSessionModification(base.InnerHandle, ref createSessionModificationOptionsInternal, ref zero);
			Helper.Dispose<CreateSessionModificationOptionsInternal>(ref createSessionModificationOptionsInternal);
			Helper.Get<SessionModification>(zero, out outSessionModificationHandle);
			return result;
		}

		public Result CreateSessionSearch(ref CreateSessionSearchOptions options, out SessionSearch outSessionSearchHandle)
		{
			CreateSessionSearchOptionsInternal createSessionSearchOptionsInternal = default(CreateSessionSearchOptionsInternal);
			createSessionSearchOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Sessions_CreateSessionSearch(base.InnerHandle, ref createSessionSearchOptionsInternal, ref zero);
			Helper.Dispose<CreateSessionSearchOptionsInternal>(ref createSessionSearchOptionsInternal);
			Helper.Get<SessionSearch>(zero, out outSessionSearchHandle);
			return result;
		}

		public void DestroySession(ref DestroySessionOptions options, object clientData, OnDestroySessionCallback completionDelegate)
		{
			DestroySessionOptionsInternal destroySessionOptionsInternal = default(DestroySessionOptionsInternal);
			destroySessionOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDestroySessionCallbackInternal onDestroySessionCallbackInternal = new OnDestroySessionCallbackInternal(SessionsInterface.OnDestroySessionCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onDestroySessionCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_DestroySession(base.InnerHandle, ref destroySessionOptionsInternal, zero, onDestroySessionCallbackInternal);
			Helper.Dispose<DestroySessionOptionsInternal>(ref destroySessionOptionsInternal);
		}

		public Result DumpSessionState(ref DumpSessionStateOptions options)
		{
			DumpSessionStateOptionsInternal dumpSessionStateOptionsInternal = default(DumpSessionStateOptionsInternal);
			dumpSessionStateOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_Sessions_DumpSessionState(base.InnerHandle, ref dumpSessionStateOptionsInternal);
			Helper.Dispose<DumpSessionStateOptionsInternal>(ref dumpSessionStateOptionsInternal);
			return result;
		}

		public void EndSession(ref EndSessionOptions options, object clientData, OnEndSessionCallback completionDelegate)
		{
			EndSessionOptionsInternal endSessionOptionsInternal = default(EndSessionOptionsInternal);
			endSessionOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnEndSessionCallbackInternal onEndSessionCallbackInternal = new OnEndSessionCallbackInternal(SessionsInterface.OnEndSessionCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onEndSessionCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_EndSession(base.InnerHandle, ref endSessionOptionsInternal, zero, onEndSessionCallbackInternal);
			Helper.Dispose<EndSessionOptionsInternal>(ref endSessionOptionsInternal);
		}

		public uint GetInviteCount(ref GetInviteCountOptions options)
		{
			GetInviteCountOptionsInternal getInviteCountOptionsInternal = default(GetInviteCountOptionsInternal);
			getInviteCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Sessions_GetInviteCount(base.InnerHandle, ref getInviteCountOptionsInternal);
			Helper.Dispose<GetInviteCountOptionsInternal>(ref getInviteCountOptionsInternal);
			return num;
		}

		public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
		{
			GetInviteIdByIndexOptionsInternal getInviteIdByIndexOptionsInternal = default(GetInviteIdByIndexOptionsInternal);
			getInviteIdByIndexOptionsInternal.Set(ref options);
			int num = 65;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Sessions_GetInviteIdByIndex(base.InnerHandle, ref getInviteIdByIndexOptionsInternal, intPtr, ref num);
			Helper.Dispose<GetInviteIdByIndexOptionsInternal>(ref getInviteIdByIndexOptionsInternal);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result IsUserInSession(ref IsUserInSessionOptions options)
		{
			IsUserInSessionOptionsInternal isUserInSessionOptionsInternal = default(IsUserInSessionOptionsInternal);
			isUserInSessionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_Sessions_IsUserInSession(base.InnerHandle, ref isUserInSessionOptionsInternal);
			Helper.Dispose<IsUserInSessionOptionsInternal>(ref isUserInSessionOptionsInternal);
			return result;
		}

		public void JoinSession(ref JoinSessionOptions options, object clientData, OnJoinSessionCallback completionDelegate)
		{
			JoinSessionOptionsInternal joinSessionOptionsInternal = default(JoinSessionOptionsInternal);
			joinSessionOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnJoinSessionCallbackInternal onJoinSessionCallbackInternal = new OnJoinSessionCallbackInternal(SessionsInterface.OnJoinSessionCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onJoinSessionCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_JoinSession(base.InnerHandle, ref joinSessionOptionsInternal, zero, onJoinSessionCallbackInternal);
			Helper.Dispose<JoinSessionOptionsInternal>(ref joinSessionOptionsInternal);
		}

		public void QueryInvites(ref QueryInvitesOptions options, object clientData, OnQueryInvitesCallback completionDelegate)
		{
			QueryInvitesOptionsInternal queryInvitesOptionsInternal = default(QueryInvitesOptionsInternal);
			queryInvitesOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryInvitesCallbackInternal onQueryInvitesCallbackInternal = new OnQueryInvitesCallbackInternal(SessionsInterface.OnQueryInvitesCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryInvitesCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_QueryInvites(base.InnerHandle, ref queryInvitesOptionsInternal, zero, onQueryInvitesCallbackInternal);
			Helper.Dispose<QueryInvitesOptionsInternal>(ref queryInvitesOptionsInternal);
		}

		public void RegisterPlayers(ref RegisterPlayersOptions options, object clientData, OnRegisterPlayersCallback completionDelegate)
		{
			RegisterPlayersOptionsInternal registerPlayersOptionsInternal = default(RegisterPlayersOptionsInternal);
			registerPlayersOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRegisterPlayersCallbackInternal onRegisterPlayersCallbackInternal = new OnRegisterPlayersCallbackInternal(SessionsInterface.OnRegisterPlayersCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onRegisterPlayersCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_RegisterPlayers(base.InnerHandle, ref registerPlayersOptionsInternal, zero, onRegisterPlayersCallbackInternal);
			Helper.Dispose<RegisterPlayersOptionsInternal>(ref registerPlayersOptionsInternal);
		}

		public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
		{
			RejectInviteOptionsInternal rejectInviteOptionsInternal = default(RejectInviteOptionsInternal);
			rejectInviteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRejectInviteCallbackInternal onRejectInviteCallbackInternal = new OnRejectInviteCallbackInternal(SessionsInterface.OnRejectInviteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onRejectInviteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_RejectInvite(base.InnerHandle, ref rejectInviteOptionsInternal, zero, onRejectInviteCallbackInternal);
			Helper.Dispose<RejectInviteOptionsInternal>(ref rejectInviteOptionsInternal);
		}

		public void RemoveNotifyJoinSessionAccepted(ulong inId)
		{
			Bindings.EOS_Sessions_RemoveNotifyJoinSessionAccepted(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLeaveSessionRequested(ulong inId)
		{
			Bindings.EOS_Sessions_RemoveNotifyLeaveSessionRequested(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifySendSessionNativeInviteRequested(ulong inId)
		{
			Bindings.EOS_Sessions_RemoveNotifySendSessionNativeInviteRequested(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifySessionInviteAccepted(ulong inId)
		{
			Bindings.EOS_Sessions_RemoveNotifySessionInviteAccepted(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifySessionInviteReceived(ulong inId)
		{
			Bindings.EOS_Sessions_RemoveNotifySessionInviteReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifySessionInviteRejected(ulong inId)
		{
			Bindings.EOS_Sessions_RemoveNotifySessionInviteRejected(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
		{
			SendInviteOptionsInternal sendInviteOptionsInternal = default(SendInviteOptionsInternal);
			sendInviteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendInviteCallbackInternal onSendInviteCallbackInternal = new OnSendInviteCallbackInternal(SessionsInterface.OnSendInviteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSendInviteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_SendInvite(base.InnerHandle, ref sendInviteOptionsInternal, zero, onSendInviteCallbackInternal);
			Helper.Dispose<SendInviteOptionsInternal>(ref sendInviteOptionsInternal);
		}

		public void StartSession(ref StartSessionOptions options, object clientData, OnStartSessionCallback completionDelegate)
		{
			StartSessionOptionsInternal startSessionOptionsInternal = default(StartSessionOptionsInternal);
			startSessionOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnStartSessionCallbackInternal onStartSessionCallbackInternal = new OnStartSessionCallbackInternal(SessionsInterface.OnStartSessionCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onStartSessionCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_StartSession(base.InnerHandle, ref startSessionOptionsInternal, zero, onStartSessionCallbackInternal);
			Helper.Dispose<StartSessionOptionsInternal>(ref startSessionOptionsInternal);
		}

		public void UnregisterPlayers(ref UnregisterPlayersOptions options, object clientData, OnUnregisterPlayersCallback completionDelegate)
		{
			UnregisterPlayersOptionsInternal unregisterPlayersOptionsInternal = default(UnregisterPlayersOptionsInternal);
			unregisterPlayersOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUnregisterPlayersCallbackInternal onUnregisterPlayersCallbackInternal = new OnUnregisterPlayersCallbackInternal(SessionsInterface.OnUnregisterPlayersCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUnregisterPlayersCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_UnregisterPlayers(base.InnerHandle, ref unregisterPlayersOptionsInternal, zero, onUnregisterPlayersCallbackInternal);
			Helper.Dispose<UnregisterPlayersOptionsInternal>(ref unregisterPlayersOptionsInternal);
		}

		public void UpdateSession(ref UpdateSessionOptions options, object clientData, OnUpdateSessionCallback completionDelegate)
		{
			UpdateSessionOptionsInternal updateSessionOptionsInternal = default(UpdateSessionOptionsInternal);
			updateSessionOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateSessionCallbackInternal onUpdateSessionCallbackInternal = new OnUpdateSessionCallbackInternal(SessionsInterface.OnUpdateSessionCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateSessionCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sessions_UpdateSession(base.InnerHandle, ref updateSessionOptionsInternal, zero, onUpdateSessionCallbackInternal);
			Helper.Dispose<UpdateSessionOptionsInternal>(ref updateSessionOptionsInternal);
		}

		public Result UpdateSessionModification(ref UpdateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
		{
			UpdateSessionModificationOptionsInternal updateSessionModificationOptionsInternal = default(UpdateSessionModificationOptionsInternal);
			updateSessionModificationOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Sessions_UpdateSessionModification(base.InnerHandle, ref updateSessionModificationOptionsInternal, ref zero);
			Helper.Dispose<UpdateSessionModificationOptionsInternal>(ref updateSessionModificationOptionsInternal);
			Helper.Get<SessionModification>(zero, out outSessionModificationHandle);
			return result;
		}

		[MonoPInvokeCallback(typeof(OnDestroySessionCallbackInternal))]
		internal static void OnDestroySessionCallbackInternalImplementation(ref DestroySessionCallbackInfoInternal data)
		{
			OnDestroySessionCallback onDestroySessionCallback;
			DestroySessionCallbackInfo destroySessionCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<DestroySessionCallbackInfoInternal, OnDestroySessionCallback, DestroySessionCallbackInfo>(ref data, out onDestroySessionCallback, out destroySessionCallbackInfo))
			{
				onDestroySessionCallback(ref destroySessionCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnEndSessionCallbackInternal))]
		internal static void OnEndSessionCallbackInternalImplementation(ref EndSessionCallbackInfoInternal data)
		{
			OnEndSessionCallback onEndSessionCallback;
			EndSessionCallbackInfo endSessionCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<EndSessionCallbackInfoInternal, OnEndSessionCallback, EndSessionCallbackInfo>(ref data, out onEndSessionCallback, out endSessionCallbackInfo))
			{
				onEndSessionCallback(ref endSessionCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinSessionAcceptedCallbackInternal))]
		internal static void OnJoinSessionAcceptedCallbackInternalImplementation(ref JoinSessionAcceptedCallbackInfoInternal data)
		{
			OnJoinSessionAcceptedCallback onJoinSessionAcceptedCallback;
			JoinSessionAcceptedCallbackInfo joinSessionAcceptedCallbackInfo;
			if (Helper.TryGetCallback<JoinSessionAcceptedCallbackInfoInternal, OnJoinSessionAcceptedCallback, JoinSessionAcceptedCallbackInfo>(ref data, out onJoinSessionAcceptedCallback, out joinSessionAcceptedCallbackInfo))
			{
				onJoinSessionAcceptedCallback(ref joinSessionAcceptedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinSessionCallbackInternal))]
		internal static void OnJoinSessionCallbackInternalImplementation(ref JoinSessionCallbackInfoInternal data)
		{
			OnJoinSessionCallback onJoinSessionCallback;
			JoinSessionCallbackInfo joinSessionCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<JoinSessionCallbackInfoInternal, OnJoinSessionCallback, JoinSessionCallbackInfo>(ref data, out onJoinSessionCallback, out joinSessionCallbackInfo))
			{
				onJoinSessionCallback(ref joinSessionCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveSessionRequestedCallbackInternal))]
		internal static void OnLeaveSessionRequestedCallbackInternalImplementation(ref LeaveSessionRequestedCallbackInfoInternal data)
		{
			OnLeaveSessionRequestedCallback onLeaveSessionRequestedCallback;
			LeaveSessionRequestedCallbackInfo leaveSessionRequestedCallbackInfo;
			if (Helper.TryGetCallback<LeaveSessionRequestedCallbackInfoInternal, OnLeaveSessionRequestedCallback, LeaveSessionRequestedCallbackInfo>(ref data, out onLeaveSessionRequestedCallback, out leaveSessionRequestedCallbackInfo))
			{
				onLeaveSessionRequestedCallback(ref leaveSessionRequestedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryInvitesCallbackInternal))]
		internal static void OnQueryInvitesCallbackInternalImplementation(ref QueryInvitesCallbackInfoInternal data)
		{
			OnQueryInvitesCallback onQueryInvitesCallback;
			QueryInvitesCallbackInfo queryInvitesCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryInvitesCallbackInfoInternal, OnQueryInvitesCallback, QueryInvitesCallbackInfo>(ref data, out onQueryInvitesCallback, out queryInvitesCallbackInfo))
			{
				onQueryInvitesCallback(ref queryInvitesCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRegisterPlayersCallbackInternal))]
		internal static void OnRegisterPlayersCallbackInternalImplementation(ref RegisterPlayersCallbackInfoInternal data)
		{
			OnRegisterPlayersCallback onRegisterPlayersCallback;
			RegisterPlayersCallbackInfo registerPlayersCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<RegisterPlayersCallbackInfoInternal, OnRegisterPlayersCallback, RegisterPlayersCallbackInfo>(ref data, out onRegisterPlayersCallback, out registerPlayersCallbackInfo))
			{
				onRegisterPlayersCallback(ref registerPlayersCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRejectInviteCallbackInternal))]
		internal static void OnRejectInviteCallbackInternalImplementation(ref RejectInviteCallbackInfoInternal data)
		{
			OnRejectInviteCallback onRejectInviteCallback;
			RejectInviteCallbackInfo rejectInviteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<RejectInviteCallbackInfoInternal, OnRejectInviteCallback, RejectInviteCallbackInfo>(ref data, out onRejectInviteCallback, out rejectInviteCallbackInfo))
			{
				onRejectInviteCallback(ref rejectInviteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSendInviteCallbackInternal))]
		internal static void OnSendInviteCallbackInternalImplementation(ref SendInviteCallbackInfoInternal data)
		{
			OnSendInviteCallback onSendInviteCallback;
			SendInviteCallbackInfo sendInviteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<SendInviteCallbackInfoInternal, OnSendInviteCallback, SendInviteCallbackInfo>(ref data, out onSendInviteCallback, out sendInviteCallbackInfo))
			{
				onSendInviteCallback(ref sendInviteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSendSessionNativeInviteRequestedCallbackInternal))]
		internal static void OnSendSessionNativeInviteRequestedCallbackInternalImplementation(ref SendSessionNativeInviteRequestedCallbackInfoInternal data)
		{
			OnSendSessionNativeInviteRequestedCallback onSendSessionNativeInviteRequestedCallback;
			SendSessionNativeInviteRequestedCallbackInfo sendSessionNativeInviteRequestedCallbackInfo;
			if (Helper.TryGetCallback<SendSessionNativeInviteRequestedCallbackInfoInternal, OnSendSessionNativeInviteRequestedCallback, SendSessionNativeInviteRequestedCallbackInfo>(ref data, out onSendSessionNativeInviteRequestedCallback, out sendSessionNativeInviteRequestedCallbackInfo))
			{
				onSendSessionNativeInviteRequestedCallback(ref sendSessionNativeInviteRequestedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSessionInviteAcceptedCallbackInternal))]
		internal static void OnSessionInviteAcceptedCallbackInternalImplementation(ref SessionInviteAcceptedCallbackInfoInternal data)
		{
			OnSessionInviteAcceptedCallback onSessionInviteAcceptedCallback;
			SessionInviteAcceptedCallbackInfo sessionInviteAcceptedCallbackInfo;
			if (Helper.TryGetCallback<SessionInviteAcceptedCallbackInfoInternal, OnSessionInviteAcceptedCallback, SessionInviteAcceptedCallbackInfo>(ref data, out onSessionInviteAcceptedCallback, out sessionInviteAcceptedCallbackInfo))
			{
				onSessionInviteAcceptedCallback(ref sessionInviteAcceptedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSessionInviteReceivedCallbackInternal))]
		internal static void OnSessionInviteReceivedCallbackInternalImplementation(ref SessionInviteReceivedCallbackInfoInternal data)
		{
			OnSessionInviteReceivedCallback onSessionInviteReceivedCallback;
			SessionInviteReceivedCallbackInfo sessionInviteReceivedCallbackInfo;
			if (Helper.TryGetCallback<SessionInviteReceivedCallbackInfoInternal, OnSessionInviteReceivedCallback, SessionInviteReceivedCallbackInfo>(ref data, out onSessionInviteReceivedCallback, out sessionInviteReceivedCallbackInfo))
			{
				onSessionInviteReceivedCallback(ref sessionInviteReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSessionInviteRejectedCallbackInternal))]
		internal static void OnSessionInviteRejectedCallbackInternalImplementation(ref SessionInviteRejectedCallbackInfoInternal data)
		{
			OnSessionInviteRejectedCallback onSessionInviteRejectedCallback;
			SessionInviteRejectedCallbackInfo sessionInviteRejectedCallbackInfo;
			if (Helper.TryGetCallback<SessionInviteRejectedCallbackInfoInternal, OnSessionInviteRejectedCallback, SessionInviteRejectedCallbackInfo>(ref data, out onSessionInviteRejectedCallback, out sessionInviteRejectedCallbackInfo))
			{
				onSessionInviteRejectedCallback(ref sessionInviteRejectedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnStartSessionCallbackInternal))]
		internal static void OnStartSessionCallbackInternalImplementation(ref StartSessionCallbackInfoInternal data)
		{
			OnStartSessionCallback onStartSessionCallback;
			StartSessionCallbackInfo startSessionCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<StartSessionCallbackInfoInternal, OnStartSessionCallback, StartSessionCallbackInfo>(ref data, out onStartSessionCallback, out startSessionCallbackInfo))
			{
				onStartSessionCallback(ref startSessionCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUnregisterPlayersCallbackInternal))]
		internal static void OnUnregisterPlayersCallbackInternalImplementation(ref UnregisterPlayersCallbackInfoInternal data)
		{
			OnUnregisterPlayersCallback onUnregisterPlayersCallback;
			UnregisterPlayersCallbackInfo unregisterPlayersCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UnregisterPlayersCallbackInfoInternal, OnUnregisterPlayersCallback, UnregisterPlayersCallbackInfo>(ref data, out onUnregisterPlayersCallback, out unregisterPlayersCallbackInfo))
			{
				onUnregisterPlayersCallback(ref unregisterPlayersCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateSessionCallbackInternal))]
		internal static void OnUpdateSessionCallbackInternalImplementation(ref UpdateSessionCallbackInfoInternal data)
		{
			OnUpdateSessionCallback onUpdateSessionCallback;
			UpdateSessionCallbackInfo updateSessionCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateSessionCallbackInfoInternal, OnUpdateSessionCallback, UpdateSessionCallbackInfo>(ref data, out onUpdateSessionCallback, out updateSessionCallbackInfo))
			{
				onUpdateSessionCallback(ref updateSessionCallbackInfo);
			}
		}
	}
}
