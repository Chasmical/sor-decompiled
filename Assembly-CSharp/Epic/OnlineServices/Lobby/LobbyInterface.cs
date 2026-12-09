using System;

namespace Epic.OnlineServices.Lobby
{
	public sealed class LobbyInterface : Handle
	{
		public const int AddnotifyjoinlobbyacceptedApiLatest = 1;

		public const int AddnotifyleavelobbyrequestedApiLatest = 1;

		public const int AddnotifylobbyinviteacceptedApiLatest = 1;

		public const int AddnotifylobbyinvitereceivedApiLatest = 1;

		public const int AddnotifylobbyinviterejectedApiLatest = 1;

		public const int AddnotifylobbymemberstatusreceivedApiLatest = 1;

		public const int AddnotifylobbymemberupdatereceivedApiLatest = 1;

		public const int AddnotifylobbyupdatereceivedApiLatest = 1;

		public const int AddnotifyrtcroomconnectionchangedApiLatest = 2;

		public const int AddnotifysendlobbynativeinviterequestedApiLatest = 1;

		public const int AttributeApiLatest = 1;

		public const int AttributedataApiLatest = 1;

		public const int CopylobbydetailshandleApiLatest = 1;

		public const int CopylobbydetailshandlebyinviteidApiLatest = 1;

		public const int CopylobbydetailshandlebyuieventidApiLatest = 1;

		public const int CreatelobbyApiLatest = 10;

		public const int CreatelobbysearchApiLatest = 1;

		public const int DestroylobbyApiLatest = 1;

		public const int GetconnectstringApiLatest = 1;

		public const int GetconnectstringBufferSize = 256;

		public const int GetinvitecountApiLatest = 1;

		public const int GetinviteidbyindexApiLatest = 1;

		public const int GetrtcroomnameApiLatest = 1;

		public const int HardmutememberApiLatest = 1;

		public const int InviteidMaxLength = 64;

		public const int IsrtcroomconnectedApiLatest = 1;

		public const int JoinlobbyApiLatest = 5;

		public const int JoinlobbybyidApiLatest = 3;

		public const int JoinrtcroomApiLatest = 1;

		public const int KickmemberApiLatest = 1;

		public const int LeavelobbyApiLatest = 1;

		public const int LeavertcroomApiLatest = 1;

		public const int LocalrtcoptionsApiLatest = 1;

		public const int MaxLobbies = 16;

		public const int MaxLobbyMembers = 64;

		public const int MaxLobbyidoverrideLength = 60;

		public const int MaxSearchResults = 200;

		public const int MinLobbyidoverrideLength = 4;

		public const int ParseconnectstringApiLatest = 1;

		public const int ParseconnectstringBufferSize = 256;

		public const int PromotememberApiLatest = 1;

		public const int QueryinvitesApiLatest = 1;

		public const int RejectinviteApiLatest = 1;

		public static readonly Utf8String SearchBucketId = "bucket";

		public static readonly Utf8String SearchMincurrentmembers = "mincurrentmembers";

		public static readonly Utf8String SearchMinslotsavailable = "minslotsavailable";

		public const int SendinviteApiLatest = 1;

		public const int UpdatelobbyApiLatest = 1;

		public const int UpdatelobbymodificationApiLatest = 1;

		public LobbyInterface()
		{
		}

		public LobbyInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyJoinLobbyAccepted(ref AddNotifyJoinLobbyAcceptedOptions options, object clientData, OnJoinLobbyAcceptedCallback notificationFn)
		{
			AddNotifyJoinLobbyAcceptedOptionsInternal addNotifyJoinLobbyAcceptedOptionsInternal = default(AddNotifyJoinLobbyAcceptedOptionsInternal);
			addNotifyJoinLobbyAcceptedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnJoinLobbyAcceptedCallbackInternal onJoinLobbyAcceptedCallbackInternal = new OnJoinLobbyAcceptedCallbackInternal(LobbyInterface.OnJoinLobbyAcceptedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onJoinLobbyAcceptedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyJoinLobbyAccepted(base.InnerHandle, ref addNotifyJoinLobbyAcceptedOptionsInternal, zero, onJoinLobbyAcceptedCallbackInternal);
			Helper.Dispose<AddNotifyJoinLobbyAcceptedOptionsInternal>(ref addNotifyJoinLobbyAcceptedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLeaveLobbyRequested(ref AddNotifyLeaveLobbyRequestedOptions options, object clientData, OnLeaveLobbyRequestedCallback notificationFn)
		{
			AddNotifyLeaveLobbyRequestedOptionsInternal addNotifyLeaveLobbyRequestedOptionsInternal = default(AddNotifyLeaveLobbyRequestedOptionsInternal);
			addNotifyLeaveLobbyRequestedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLeaveLobbyRequestedCallbackInternal onLeaveLobbyRequestedCallbackInternal = new OnLeaveLobbyRequestedCallbackInternal(LobbyInterface.OnLeaveLobbyRequestedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onLeaveLobbyRequestedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyLeaveLobbyRequested(base.InnerHandle, ref addNotifyLeaveLobbyRequestedOptionsInternal, zero, onLeaveLobbyRequestedCallbackInternal);
			Helper.Dispose<AddNotifyLeaveLobbyRequestedOptionsInternal>(ref addNotifyLeaveLobbyRequestedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLobbyInviteAccepted(ref AddNotifyLobbyInviteAcceptedOptions options, object clientData, OnLobbyInviteAcceptedCallback notificationFn)
		{
			AddNotifyLobbyInviteAcceptedOptionsInternal addNotifyLobbyInviteAcceptedOptionsInternal = default(AddNotifyLobbyInviteAcceptedOptionsInternal);
			addNotifyLobbyInviteAcceptedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLobbyInviteAcceptedCallbackInternal onLobbyInviteAcceptedCallbackInternal = new OnLobbyInviteAcceptedCallbackInternal(LobbyInterface.OnLobbyInviteAcceptedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onLobbyInviteAcceptedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyLobbyInviteAccepted(base.InnerHandle, ref addNotifyLobbyInviteAcceptedOptionsInternal, zero, onLobbyInviteAcceptedCallbackInternal);
			Helper.Dispose<AddNotifyLobbyInviteAcceptedOptionsInternal>(ref addNotifyLobbyInviteAcceptedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLobbyInviteReceived(ref AddNotifyLobbyInviteReceivedOptions options, object clientData, OnLobbyInviteReceivedCallback notificationFn)
		{
			AddNotifyLobbyInviteReceivedOptionsInternal addNotifyLobbyInviteReceivedOptionsInternal = default(AddNotifyLobbyInviteReceivedOptionsInternal);
			addNotifyLobbyInviteReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLobbyInviteReceivedCallbackInternal onLobbyInviteReceivedCallbackInternal = new OnLobbyInviteReceivedCallbackInternal(LobbyInterface.OnLobbyInviteReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onLobbyInviteReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyLobbyInviteReceived(base.InnerHandle, ref addNotifyLobbyInviteReceivedOptionsInternal, zero, onLobbyInviteReceivedCallbackInternal);
			Helper.Dispose<AddNotifyLobbyInviteReceivedOptionsInternal>(ref addNotifyLobbyInviteReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLobbyInviteRejected(ref AddNotifyLobbyInviteRejectedOptions options, object clientData, OnLobbyInviteRejectedCallback notificationFn)
		{
			AddNotifyLobbyInviteRejectedOptionsInternal addNotifyLobbyInviteRejectedOptionsInternal = default(AddNotifyLobbyInviteRejectedOptionsInternal);
			addNotifyLobbyInviteRejectedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLobbyInviteRejectedCallbackInternal onLobbyInviteRejectedCallbackInternal = new OnLobbyInviteRejectedCallbackInternal(LobbyInterface.OnLobbyInviteRejectedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onLobbyInviteRejectedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyLobbyInviteRejected(base.InnerHandle, ref addNotifyLobbyInviteRejectedOptionsInternal, zero, onLobbyInviteRejectedCallbackInternal);
			Helper.Dispose<AddNotifyLobbyInviteRejectedOptionsInternal>(ref addNotifyLobbyInviteRejectedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLobbyMemberStatusReceived(ref AddNotifyLobbyMemberStatusReceivedOptions options, object clientData, OnLobbyMemberStatusReceivedCallback notificationFn)
		{
			AddNotifyLobbyMemberStatusReceivedOptionsInternal addNotifyLobbyMemberStatusReceivedOptionsInternal = default(AddNotifyLobbyMemberStatusReceivedOptionsInternal);
			addNotifyLobbyMemberStatusReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLobbyMemberStatusReceivedCallbackInternal onLobbyMemberStatusReceivedCallbackInternal = new OnLobbyMemberStatusReceivedCallbackInternal(LobbyInterface.OnLobbyMemberStatusReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onLobbyMemberStatusReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyLobbyMemberStatusReceived(base.InnerHandle, ref addNotifyLobbyMemberStatusReceivedOptionsInternal, zero, onLobbyMemberStatusReceivedCallbackInternal);
			Helper.Dispose<AddNotifyLobbyMemberStatusReceivedOptionsInternal>(ref addNotifyLobbyMemberStatusReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLobbyMemberUpdateReceived(ref AddNotifyLobbyMemberUpdateReceivedOptions options, object clientData, OnLobbyMemberUpdateReceivedCallback notificationFn)
		{
			AddNotifyLobbyMemberUpdateReceivedOptionsInternal addNotifyLobbyMemberUpdateReceivedOptionsInternal = default(AddNotifyLobbyMemberUpdateReceivedOptionsInternal);
			addNotifyLobbyMemberUpdateReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLobbyMemberUpdateReceivedCallbackInternal onLobbyMemberUpdateReceivedCallbackInternal = new OnLobbyMemberUpdateReceivedCallbackInternal(LobbyInterface.OnLobbyMemberUpdateReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onLobbyMemberUpdateReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyLobbyMemberUpdateReceived(base.InnerHandle, ref addNotifyLobbyMemberUpdateReceivedOptionsInternal, zero, onLobbyMemberUpdateReceivedCallbackInternal);
			Helper.Dispose<AddNotifyLobbyMemberUpdateReceivedOptionsInternal>(ref addNotifyLobbyMemberUpdateReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyLobbyUpdateReceived(ref AddNotifyLobbyUpdateReceivedOptions options, object clientData, OnLobbyUpdateReceivedCallback notificationFn)
		{
			AddNotifyLobbyUpdateReceivedOptionsInternal addNotifyLobbyUpdateReceivedOptionsInternal = default(AddNotifyLobbyUpdateReceivedOptionsInternal);
			addNotifyLobbyUpdateReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLobbyUpdateReceivedCallbackInternal onLobbyUpdateReceivedCallbackInternal = new OnLobbyUpdateReceivedCallbackInternal(LobbyInterface.OnLobbyUpdateReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onLobbyUpdateReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyLobbyUpdateReceived(base.InnerHandle, ref addNotifyLobbyUpdateReceivedOptionsInternal, zero, onLobbyUpdateReceivedCallbackInternal);
			Helper.Dispose<AddNotifyLobbyUpdateReceivedOptionsInternal>(ref addNotifyLobbyUpdateReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyRTCRoomConnectionChanged(ref AddNotifyRTCRoomConnectionChangedOptions options, object clientData, OnRTCRoomConnectionChangedCallback notificationFn)
		{
			AddNotifyRTCRoomConnectionChangedOptionsInternal addNotifyRTCRoomConnectionChangedOptionsInternal = default(AddNotifyRTCRoomConnectionChangedOptionsInternal);
			addNotifyRTCRoomConnectionChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRTCRoomConnectionChangedCallbackInternal onRTCRoomConnectionChangedCallbackInternal = new OnRTCRoomConnectionChangedCallbackInternal(LobbyInterface.OnRTCRoomConnectionChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onRTCRoomConnectionChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifyRTCRoomConnectionChanged(base.InnerHandle, ref addNotifyRTCRoomConnectionChangedOptionsInternal, zero, onRTCRoomConnectionChangedCallbackInternal);
			Helper.Dispose<AddNotifyRTCRoomConnectionChangedOptionsInternal>(ref addNotifyRTCRoomConnectionChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifySendLobbyNativeInviteRequested(ref AddNotifySendLobbyNativeInviteRequestedOptions options, object clientData, OnSendLobbyNativeInviteRequestedCallback notificationFn)
		{
			AddNotifySendLobbyNativeInviteRequestedOptionsInternal addNotifySendLobbyNativeInviteRequestedOptionsInternal = default(AddNotifySendLobbyNativeInviteRequestedOptionsInternal);
			addNotifySendLobbyNativeInviteRequestedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendLobbyNativeInviteRequestedCallbackInternal onSendLobbyNativeInviteRequestedCallbackInternal = new OnSendLobbyNativeInviteRequestedCallbackInternal(LobbyInterface.OnSendLobbyNativeInviteRequestedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onSendLobbyNativeInviteRequestedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Lobby_AddNotifySendLobbyNativeInviteRequested(base.InnerHandle, ref addNotifySendLobbyNativeInviteRequestedOptionsInternal, zero, onSendLobbyNativeInviteRequestedCallbackInternal);
			Helper.Dispose<AddNotifySendLobbyNativeInviteRequestedOptionsInternal>(ref addNotifySendLobbyNativeInviteRequestedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result CopyLobbyDetailsHandle(ref CopyLobbyDetailsHandleOptions options, out LobbyDetails outLobbyDetailsHandle)
		{
			CopyLobbyDetailsHandleOptionsInternal copyLobbyDetailsHandleOptionsInternal = default(CopyLobbyDetailsHandleOptionsInternal);
			copyLobbyDetailsHandleOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandle(base.InnerHandle, ref copyLobbyDetailsHandleOptionsInternal, ref zero);
			Helper.Dispose<CopyLobbyDetailsHandleOptionsInternal>(ref copyLobbyDetailsHandleOptionsInternal);
			Helper.Get<LobbyDetails>(zero, out outLobbyDetailsHandle);
			return result;
		}

		public Result CopyLobbyDetailsHandleByInviteId(ref CopyLobbyDetailsHandleByInviteIdOptions options, out LobbyDetails outLobbyDetailsHandle)
		{
			CopyLobbyDetailsHandleByInviteIdOptionsInternal copyLobbyDetailsHandleByInviteIdOptionsInternal = default(CopyLobbyDetailsHandleByInviteIdOptionsInternal);
			copyLobbyDetailsHandleByInviteIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandleByInviteId(base.InnerHandle, ref copyLobbyDetailsHandleByInviteIdOptionsInternal, ref zero);
			Helper.Dispose<CopyLobbyDetailsHandleByInviteIdOptionsInternal>(ref copyLobbyDetailsHandleByInviteIdOptionsInternal);
			Helper.Get<LobbyDetails>(zero, out outLobbyDetailsHandle);
			return result;
		}

		public Result CopyLobbyDetailsHandleByUiEventId(ref CopyLobbyDetailsHandleByUiEventIdOptions options, out LobbyDetails outLobbyDetailsHandle)
		{
			CopyLobbyDetailsHandleByUiEventIdOptionsInternal copyLobbyDetailsHandleByUiEventIdOptionsInternal = default(CopyLobbyDetailsHandleByUiEventIdOptionsInternal);
			copyLobbyDetailsHandleByUiEventIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandleByUiEventId(base.InnerHandle, ref copyLobbyDetailsHandleByUiEventIdOptionsInternal, ref zero);
			Helper.Dispose<CopyLobbyDetailsHandleByUiEventIdOptionsInternal>(ref copyLobbyDetailsHandleByUiEventIdOptionsInternal);
			Helper.Get<LobbyDetails>(zero, out outLobbyDetailsHandle);
			return result;
		}

		public void CreateLobby(ref CreateLobbyOptions options, object clientData, OnCreateLobbyCallback completionDelegate)
		{
			CreateLobbyOptionsInternal createLobbyOptionsInternal = default(CreateLobbyOptionsInternal);
			createLobbyOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnCreateLobbyCallbackInternal onCreateLobbyCallbackInternal = new OnCreateLobbyCallbackInternal(LobbyInterface.OnCreateLobbyCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onCreateLobbyCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_CreateLobby(base.InnerHandle, ref createLobbyOptionsInternal, zero, onCreateLobbyCallbackInternal);
			Helper.Dispose<CreateLobbyOptionsInternal>(ref createLobbyOptionsInternal);
		}

		public Result CreateLobbySearch(ref CreateLobbySearchOptions options, out LobbySearch outLobbySearchHandle)
		{
			CreateLobbySearchOptionsInternal createLobbySearchOptionsInternal = default(CreateLobbySearchOptionsInternal);
			createLobbySearchOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Lobby_CreateLobbySearch(base.InnerHandle, ref createLobbySearchOptionsInternal, ref zero);
			Helper.Dispose<CreateLobbySearchOptionsInternal>(ref createLobbySearchOptionsInternal);
			Helper.Get<LobbySearch>(zero, out outLobbySearchHandle);
			return result;
		}

		public void DestroyLobby(ref DestroyLobbyOptions options, object clientData, OnDestroyLobbyCallback completionDelegate)
		{
			DestroyLobbyOptionsInternal destroyLobbyOptionsInternal = default(DestroyLobbyOptionsInternal);
			destroyLobbyOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDestroyLobbyCallbackInternal onDestroyLobbyCallbackInternal = new OnDestroyLobbyCallbackInternal(LobbyInterface.OnDestroyLobbyCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onDestroyLobbyCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_DestroyLobby(base.InnerHandle, ref destroyLobbyOptionsInternal, zero, onDestroyLobbyCallbackInternal);
			Helper.Dispose<DestroyLobbyOptionsInternal>(ref destroyLobbyOptionsInternal);
		}

		public Result GetConnectString(ref GetConnectStringOptions options, out Utf8String outBuffer)
		{
			GetConnectStringOptionsInternal getConnectStringOptionsInternal = default(GetConnectStringOptionsInternal);
			getConnectStringOptionsInternal.Set(ref options);
			uint num = 256U;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Lobby_GetConnectString(base.InnerHandle, ref getConnectStringOptionsInternal, intPtr, ref num);
			Helper.Dispose<GetConnectStringOptionsInternal>(ref getConnectStringOptionsInternal);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public uint GetInviteCount(ref GetInviteCountOptions options)
		{
			GetInviteCountOptionsInternal getInviteCountOptionsInternal = default(GetInviteCountOptionsInternal);
			getInviteCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Lobby_GetInviteCount(base.InnerHandle, ref getInviteCountOptionsInternal);
			Helper.Dispose<GetInviteCountOptionsInternal>(ref getInviteCountOptionsInternal);
			return num;
		}

		public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
		{
			GetInviteIdByIndexOptionsInternal getInviteIdByIndexOptionsInternal = default(GetInviteIdByIndexOptionsInternal);
			getInviteIdByIndexOptionsInternal.Set(ref options);
			int num = 65;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Lobby_GetInviteIdByIndex(base.InnerHandle, ref getInviteIdByIndexOptionsInternal, intPtr, ref num);
			Helper.Dispose<GetInviteIdByIndexOptionsInternal>(ref getInviteIdByIndexOptionsInternal);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result GetRTCRoomName(ref GetRTCRoomNameOptions options, out Utf8String outBuffer)
		{
			GetRTCRoomNameOptionsInternal getRTCRoomNameOptionsInternal = default(GetRTCRoomNameOptionsInternal);
			getRTCRoomNameOptionsInternal.Set(ref options);
			uint num = 256U;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Lobby_GetRTCRoomName(base.InnerHandle, ref getRTCRoomNameOptionsInternal, intPtr, ref num);
			Helper.Dispose<GetRTCRoomNameOptionsInternal>(ref getRTCRoomNameOptionsInternal);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public void HardMuteMember(ref HardMuteMemberOptions options, object clientData, OnHardMuteMemberCallback completionDelegate)
		{
			HardMuteMemberOptionsInternal hardMuteMemberOptionsInternal = default(HardMuteMemberOptionsInternal);
			hardMuteMemberOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnHardMuteMemberCallbackInternal onHardMuteMemberCallbackInternal = new OnHardMuteMemberCallbackInternal(LobbyInterface.OnHardMuteMemberCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onHardMuteMemberCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_HardMuteMember(base.InnerHandle, ref hardMuteMemberOptionsInternal, zero, onHardMuteMemberCallbackInternal);
			Helper.Dispose<HardMuteMemberOptionsInternal>(ref hardMuteMemberOptionsInternal);
		}

		public Result IsRTCRoomConnected(ref IsRTCRoomConnectedOptions options, out bool bOutIsConnected)
		{
			IsRTCRoomConnectedOptionsInternal isRTCRoomConnectedOptionsInternal = default(IsRTCRoomConnectedOptionsInternal);
			isRTCRoomConnectedOptionsInternal.Set(ref options);
			int num = 0;
			Result result = Bindings.EOS_Lobby_IsRTCRoomConnected(base.InnerHandle, ref isRTCRoomConnectedOptionsInternal, ref num);
			Helper.Dispose<IsRTCRoomConnectedOptionsInternal>(ref isRTCRoomConnectedOptionsInternal);
			Helper.Get(num, out bOutIsConnected);
			return result;
		}

		public void JoinLobby(ref JoinLobbyOptions options, object clientData, OnJoinLobbyCallback completionDelegate)
		{
			JoinLobbyOptionsInternal joinLobbyOptionsInternal = default(JoinLobbyOptionsInternal);
			joinLobbyOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnJoinLobbyCallbackInternal onJoinLobbyCallbackInternal = new OnJoinLobbyCallbackInternal(LobbyInterface.OnJoinLobbyCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onJoinLobbyCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_JoinLobby(base.InnerHandle, ref joinLobbyOptionsInternal, zero, onJoinLobbyCallbackInternal);
			Helper.Dispose<JoinLobbyOptionsInternal>(ref joinLobbyOptionsInternal);
		}

		public void JoinLobbyById(ref JoinLobbyByIdOptions options, object clientData, OnJoinLobbyByIdCallback completionDelegate)
		{
			JoinLobbyByIdOptionsInternal joinLobbyByIdOptionsInternal = default(JoinLobbyByIdOptionsInternal);
			joinLobbyByIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnJoinLobbyByIdCallbackInternal onJoinLobbyByIdCallbackInternal = new OnJoinLobbyByIdCallbackInternal(LobbyInterface.OnJoinLobbyByIdCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onJoinLobbyByIdCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_JoinLobbyById(base.InnerHandle, ref joinLobbyByIdOptionsInternal, zero, onJoinLobbyByIdCallbackInternal);
			Helper.Dispose<JoinLobbyByIdOptionsInternal>(ref joinLobbyByIdOptionsInternal);
		}

		public void JoinRTCRoom(ref JoinRTCRoomOptions options, object clientData, OnJoinRTCRoomCallback completionDelegate)
		{
			JoinRTCRoomOptionsInternal joinRTCRoomOptionsInternal = default(JoinRTCRoomOptionsInternal);
			joinRTCRoomOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnJoinRTCRoomCallbackInternal onJoinRTCRoomCallbackInternal = new OnJoinRTCRoomCallbackInternal(LobbyInterface.OnJoinRTCRoomCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onJoinRTCRoomCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_JoinRTCRoom(base.InnerHandle, ref joinRTCRoomOptionsInternal, zero, onJoinRTCRoomCallbackInternal);
			Helper.Dispose<JoinRTCRoomOptionsInternal>(ref joinRTCRoomOptionsInternal);
		}

		public void KickMember(ref KickMemberOptions options, object clientData, OnKickMemberCallback completionDelegate)
		{
			KickMemberOptionsInternal kickMemberOptionsInternal = default(KickMemberOptionsInternal);
			kickMemberOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnKickMemberCallbackInternal onKickMemberCallbackInternal = new OnKickMemberCallbackInternal(LobbyInterface.OnKickMemberCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onKickMemberCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_KickMember(base.InnerHandle, ref kickMemberOptionsInternal, zero, onKickMemberCallbackInternal);
			Helper.Dispose<KickMemberOptionsInternal>(ref kickMemberOptionsInternal);
		}

		public void LeaveLobby(ref LeaveLobbyOptions options, object clientData, OnLeaveLobbyCallback completionDelegate)
		{
			LeaveLobbyOptionsInternal leaveLobbyOptionsInternal = default(LeaveLobbyOptionsInternal);
			leaveLobbyOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLeaveLobbyCallbackInternal onLeaveLobbyCallbackInternal = new OnLeaveLobbyCallbackInternal(LobbyInterface.OnLeaveLobbyCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLeaveLobbyCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_LeaveLobby(base.InnerHandle, ref leaveLobbyOptionsInternal, zero, onLeaveLobbyCallbackInternal);
			Helper.Dispose<LeaveLobbyOptionsInternal>(ref leaveLobbyOptionsInternal);
		}

		public void LeaveRTCRoom(ref LeaveRTCRoomOptions options, object clientData, OnLeaveRTCRoomCallback completionDelegate)
		{
			LeaveRTCRoomOptionsInternal leaveRTCRoomOptionsInternal = default(LeaveRTCRoomOptionsInternal);
			leaveRTCRoomOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnLeaveRTCRoomCallbackInternal onLeaveRTCRoomCallbackInternal = new OnLeaveRTCRoomCallbackInternal(LobbyInterface.OnLeaveRTCRoomCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onLeaveRTCRoomCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_LeaveRTCRoom(base.InnerHandle, ref leaveRTCRoomOptionsInternal, zero, onLeaveRTCRoomCallbackInternal);
			Helper.Dispose<LeaveRTCRoomOptionsInternal>(ref leaveRTCRoomOptionsInternal);
		}

		public Result ParseConnectString(ref ParseConnectStringOptions options, out Utf8String outBuffer)
		{
			ParseConnectStringOptionsInternal parseConnectStringOptionsInternal = default(ParseConnectStringOptionsInternal);
			parseConnectStringOptionsInternal.Set(ref options);
			uint num = 256U;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Lobby_ParseConnectString(base.InnerHandle, ref parseConnectStringOptionsInternal, intPtr, ref num);
			Helper.Dispose<ParseConnectStringOptionsInternal>(ref parseConnectStringOptionsInternal);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public void PromoteMember(ref PromoteMemberOptions options, object clientData, OnPromoteMemberCallback completionDelegate)
		{
			PromoteMemberOptionsInternal promoteMemberOptionsInternal = default(PromoteMemberOptionsInternal);
			promoteMemberOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnPromoteMemberCallbackInternal onPromoteMemberCallbackInternal = new OnPromoteMemberCallbackInternal(LobbyInterface.OnPromoteMemberCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onPromoteMemberCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_PromoteMember(base.InnerHandle, ref promoteMemberOptionsInternal, zero, onPromoteMemberCallbackInternal);
			Helper.Dispose<PromoteMemberOptionsInternal>(ref promoteMemberOptionsInternal);
		}

		public void QueryInvites(ref QueryInvitesOptions options, object clientData, OnQueryInvitesCallback completionDelegate)
		{
			QueryInvitesOptionsInternal queryInvitesOptionsInternal = default(QueryInvitesOptionsInternal);
			queryInvitesOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryInvitesCallbackInternal onQueryInvitesCallbackInternal = new OnQueryInvitesCallbackInternal(LobbyInterface.OnQueryInvitesCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryInvitesCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_QueryInvites(base.InnerHandle, ref queryInvitesOptionsInternal, zero, onQueryInvitesCallbackInternal);
			Helper.Dispose<QueryInvitesOptionsInternal>(ref queryInvitesOptionsInternal);
		}

		public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
		{
			RejectInviteOptionsInternal rejectInviteOptionsInternal = default(RejectInviteOptionsInternal);
			rejectInviteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRejectInviteCallbackInternal onRejectInviteCallbackInternal = new OnRejectInviteCallbackInternal(LobbyInterface.OnRejectInviteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onRejectInviteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_RejectInvite(base.InnerHandle, ref rejectInviteOptionsInternal, zero, onRejectInviteCallbackInternal);
			Helper.Dispose<RejectInviteOptionsInternal>(ref rejectInviteOptionsInternal);
		}

		public void RemoveNotifyJoinLobbyAccepted(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyJoinLobbyAccepted(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLeaveLobbyRequested(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyLeaveLobbyRequested(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLobbyInviteAccepted(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyLobbyInviteAccepted(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLobbyInviteReceived(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyLobbyInviteReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLobbyInviteRejected(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyLobbyInviteRejected(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLobbyMemberStatusReceived(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyLobbyMemberStatusReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLobbyMemberUpdateReceived(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyLobbyMemberUpdateReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyLobbyUpdateReceived(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyLobbyUpdateReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyRTCRoomConnectionChanged(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifyRTCRoomConnectionChanged(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifySendLobbyNativeInviteRequested(ulong inId)
		{
			Bindings.EOS_Lobby_RemoveNotifySendLobbyNativeInviteRequested(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
		{
			SendInviteOptionsInternal sendInviteOptionsInternal = default(SendInviteOptionsInternal);
			sendInviteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendInviteCallbackInternal onSendInviteCallbackInternal = new OnSendInviteCallbackInternal(LobbyInterface.OnSendInviteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSendInviteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_SendInvite(base.InnerHandle, ref sendInviteOptionsInternal, zero, onSendInviteCallbackInternal);
			Helper.Dispose<SendInviteOptionsInternal>(ref sendInviteOptionsInternal);
		}

		public void UpdateLobby(ref UpdateLobbyOptions options, object clientData, OnUpdateLobbyCallback completionDelegate)
		{
			UpdateLobbyOptionsInternal updateLobbyOptionsInternal = default(UpdateLobbyOptionsInternal);
			updateLobbyOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateLobbyCallbackInternal onUpdateLobbyCallbackInternal = new OnUpdateLobbyCallbackInternal(LobbyInterface.OnUpdateLobbyCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateLobbyCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Lobby_UpdateLobby(base.InnerHandle, ref updateLobbyOptionsInternal, zero, onUpdateLobbyCallbackInternal);
			Helper.Dispose<UpdateLobbyOptionsInternal>(ref updateLobbyOptionsInternal);
		}

		public Result UpdateLobbyModification(ref UpdateLobbyModificationOptions options, out LobbyModification outLobbyModificationHandle)
		{
			UpdateLobbyModificationOptionsInternal updateLobbyModificationOptionsInternal = default(UpdateLobbyModificationOptionsInternal);
			updateLobbyModificationOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Lobby_UpdateLobbyModification(base.InnerHandle, ref updateLobbyModificationOptionsInternal, ref zero);
			Helper.Dispose<UpdateLobbyModificationOptionsInternal>(ref updateLobbyModificationOptionsInternal);
			Helper.Get<LobbyModification>(zero, out outLobbyModificationHandle);
			return result;
		}

		[MonoPInvokeCallback(typeof(OnCreateLobbyCallbackInternal))]
		internal static void OnCreateLobbyCallbackInternalImplementation(ref CreateLobbyCallbackInfoInternal data)
		{
			OnCreateLobbyCallback onCreateLobbyCallback;
			CreateLobbyCallbackInfo createLobbyCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<CreateLobbyCallbackInfoInternal, OnCreateLobbyCallback, CreateLobbyCallbackInfo>(ref data, out onCreateLobbyCallback, out createLobbyCallbackInfo))
			{
				onCreateLobbyCallback(ref createLobbyCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnDestroyLobbyCallbackInternal))]
		internal static void OnDestroyLobbyCallbackInternalImplementation(ref DestroyLobbyCallbackInfoInternal data)
		{
			OnDestroyLobbyCallback onDestroyLobbyCallback;
			DestroyLobbyCallbackInfo destroyLobbyCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<DestroyLobbyCallbackInfoInternal, OnDestroyLobbyCallback, DestroyLobbyCallbackInfo>(ref data, out onDestroyLobbyCallback, out destroyLobbyCallbackInfo))
			{
				onDestroyLobbyCallback(ref destroyLobbyCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnHardMuteMemberCallbackInternal))]
		internal static void OnHardMuteMemberCallbackInternalImplementation(ref HardMuteMemberCallbackInfoInternal data)
		{
			OnHardMuteMemberCallback onHardMuteMemberCallback;
			HardMuteMemberCallbackInfo hardMuteMemberCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<HardMuteMemberCallbackInfoInternal, OnHardMuteMemberCallback, HardMuteMemberCallbackInfo>(ref data, out onHardMuteMemberCallback, out hardMuteMemberCallbackInfo))
			{
				onHardMuteMemberCallback(ref hardMuteMemberCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinLobbyAcceptedCallbackInternal))]
		internal static void OnJoinLobbyAcceptedCallbackInternalImplementation(ref JoinLobbyAcceptedCallbackInfoInternal data)
		{
			OnJoinLobbyAcceptedCallback onJoinLobbyAcceptedCallback;
			JoinLobbyAcceptedCallbackInfo joinLobbyAcceptedCallbackInfo;
			if (Helper.TryGetCallback<JoinLobbyAcceptedCallbackInfoInternal, OnJoinLobbyAcceptedCallback, JoinLobbyAcceptedCallbackInfo>(ref data, out onJoinLobbyAcceptedCallback, out joinLobbyAcceptedCallbackInfo))
			{
				onJoinLobbyAcceptedCallback(ref joinLobbyAcceptedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinLobbyByIdCallbackInternal))]
		internal static void OnJoinLobbyByIdCallbackInternalImplementation(ref JoinLobbyByIdCallbackInfoInternal data)
		{
			OnJoinLobbyByIdCallback onJoinLobbyByIdCallback;
			JoinLobbyByIdCallbackInfo joinLobbyByIdCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<JoinLobbyByIdCallbackInfoInternal, OnJoinLobbyByIdCallback, JoinLobbyByIdCallbackInfo>(ref data, out onJoinLobbyByIdCallback, out joinLobbyByIdCallbackInfo))
			{
				onJoinLobbyByIdCallback(ref joinLobbyByIdCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinLobbyCallbackInternal))]
		internal static void OnJoinLobbyCallbackInternalImplementation(ref JoinLobbyCallbackInfoInternal data)
		{
			OnJoinLobbyCallback onJoinLobbyCallback;
			JoinLobbyCallbackInfo joinLobbyCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<JoinLobbyCallbackInfoInternal, OnJoinLobbyCallback, JoinLobbyCallbackInfo>(ref data, out onJoinLobbyCallback, out joinLobbyCallbackInfo))
			{
				onJoinLobbyCallback(ref joinLobbyCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinRTCRoomCallbackInternal))]
		internal static void OnJoinRTCRoomCallbackInternalImplementation(ref JoinRTCRoomCallbackInfoInternal data)
		{
			OnJoinRTCRoomCallback onJoinRTCRoomCallback;
			JoinRTCRoomCallbackInfo joinRTCRoomCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<JoinRTCRoomCallbackInfoInternal, OnJoinRTCRoomCallback, JoinRTCRoomCallbackInfo>(ref data, out onJoinRTCRoomCallback, out joinRTCRoomCallbackInfo))
			{
				onJoinRTCRoomCallback(ref joinRTCRoomCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnKickMemberCallbackInternal))]
		internal static void OnKickMemberCallbackInternalImplementation(ref KickMemberCallbackInfoInternal data)
		{
			OnKickMemberCallback onKickMemberCallback;
			KickMemberCallbackInfo kickMemberCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<KickMemberCallbackInfoInternal, OnKickMemberCallback, KickMemberCallbackInfo>(ref data, out onKickMemberCallback, out kickMemberCallbackInfo))
			{
				onKickMemberCallback(ref kickMemberCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveLobbyCallbackInternal))]
		internal static void OnLeaveLobbyCallbackInternalImplementation(ref LeaveLobbyCallbackInfoInternal data)
		{
			OnLeaveLobbyCallback onLeaveLobbyCallback;
			LeaveLobbyCallbackInfo leaveLobbyCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<LeaveLobbyCallbackInfoInternal, OnLeaveLobbyCallback, LeaveLobbyCallbackInfo>(ref data, out onLeaveLobbyCallback, out leaveLobbyCallbackInfo))
			{
				onLeaveLobbyCallback(ref leaveLobbyCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveLobbyRequestedCallbackInternal))]
		internal static void OnLeaveLobbyRequestedCallbackInternalImplementation(ref LeaveLobbyRequestedCallbackInfoInternal data)
		{
			OnLeaveLobbyRequestedCallback onLeaveLobbyRequestedCallback;
			LeaveLobbyRequestedCallbackInfo leaveLobbyRequestedCallbackInfo;
			if (Helper.TryGetCallback<LeaveLobbyRequestedCallbackInfoInternal, OnLeaveLobbyRequestedCallback, LeaveLobbyRequestedCallbackInfo>(ref data, out onLeaveLobbyRequestedCallback, out leaveLobbyRequestedCallbackInfo))
			{
				onLeaveLobbyRequestedCallback(ref leaveLobbyRequestedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveRTCRoomCallbackInternal))]
		internal static void OnLeaveRTCRoomCallbackInternalImplementation(ref LeaveRTCRoomCallbackInfoInternal data)
		{
			OnLeaveRTCRoomCallback onLeaveRTCRoomCallback;
			LeaveRTCRoomCallbackInfo leaveRTCRoomCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<LeaveRTCRoomCallbackInfoInternal, OnLeaveRTCRoomCallback, LeaveRTCRoomCallbackInfo>(ref data, out onLeaveRTCRoomCallback, out leaveRTCRoomCallbackInfo))
			{
				onLeaveRTCRoomCallback(ref leaveRTCRoomCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyInviteAcceptedCallbackInternal))]
		internal static void OnLobbyInviteAcceptedCallbackInternalImplementation(ref LobbyInviteAcceptedCallbackInfoInternal data)
		{
			OnLobbyInviteAcceptedCallback onLobbyInviteAcceptedCallback;
			LobbyInviteAcceptedCallbackInfo lobbyInviteAcceptedCallbackInfo;
			if (Helper.TryGetCallback<LobbyInviteAcceptedCallbackInfoInternal, OnLobbyInviteAcceptedCallback, LobbyInviteAcceptedCallbackInfo>(ref data, out onLobbyInviteAcceptedCallback, out lobbyInviteAcceptedCallbackInfo))
			{
				onLobbyInviteAcceptedCallback(ref lobbyInviteAcceptedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyInviteReceivedCallbackInternal))]
		internal static void OnLobbyInviteReceivedCallbackInternalImplementation(ref LobbyInviteReceivedCallbackInfoInternal data)
		{
			OnLobbyInviteReceivedCallback onLobbyInviteReceivedCallback;
			LobbyInviteReceivedCallbackInfo lobbyInviteReceivedCallbackInfo;
			if (Helper.TryGetCallback<LobbyInviteReceivedCallbackInfoInternal, OnLobbyInviteReceivedCallback, LobbyInviteReceivedCallbackInfo>(ref data, out onLobbyInviteReceivedCallback, out lobbyInviteReceivedCallbackInfo))
			{
				onLobbyInviteReceivedCallback(ref lobbyInviteReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyInviteRejectedCallbackInternal))]
		internal static void OnLobbyInviteRejectedCallbackInternalImplementation(ref LobbyInviteRejectedCallbackInfoInternal data)
		{
			OnLobbyInviteRejectedCallback onLobbyInviteRejectedCallback;
			LobbyInviteRejectedCallbackInfo lobbyInviteRejectedCallbackInfo;
			if (Helper.TryGetCallback<LobbyInviteRejectedCallbackInfoInternal, OnLobbyInviteRejectedCallback, LobbyInviteRejectedCallbackInfo>(ref data, out onLobbyInviteRejectedCallback, out lobbyInviteRejectedCallbackInfo))
			{
				onLobbyInviteRejectedCallback(ref lobbyInviteRejectedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyMemberStatusReceivedCallbackInternal))]
		internal static void OnLobbyMemberStatusReceivedCallbackInternalImplementation(ref LobbyMemberStatusReceivedCallbackInfoInternal data)
		{
			OnLobbyMemberStatusReceivedCallback onLobbyMemberStatusReceivedCallback;
			LobbyMemberStatusReceivedCallbackInfo lobbyMemberStatusReceivedCallbackInfo;
			if (Helper.TryGetCallback<LobbyMemberStatusReceivedCallbackInfoInternal, OnLobbyMemberStatusReceivedCallback, LobbyMemberStatusReceivedCallbackInfo>(ref data, out onLobbyMemberStatusReceivedCallback, out lobbyMemberStatusReceivedCallbackInfo))
			{
				onLobbyMemberStatusReceivedCallback(ref lobbyMemberStatusReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyMemberUpdateReceivedCallbackInternal))]
		internal static void OnLobbyMemberUpdateReceivedCallbackInternalImplementation(ref LobbyMemberUpdateReceivedCallbackInfoInternal data)
		{
			OnLobbyMemberUpdateReceivedCallback onLobbyMemberUpdateReceivedCallback;
			LobbyMemberUpdateReceivedCallbackInfo lobbyMemberUpdateReceivedCallbackInfo;
			if (Helper.TryGetCallback<LobbyMemberUpdateReceivedCallbackInfoInternal, OnLobbyMemberUpdateReceivedCallback, LobbyMemberUpdateReceivedCallbackInfo>(ref data, out onLobbyMemberUpdateReceivedCallback, out lobbyMemberUpdateReceivedCallbackInfo))
			{
				onLobbyMemberUpdateReceivedCallback(ref lobbyMemberUpdateReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyUpdateReceivedCallbackInternal))]
		internal static void OnLobbyUpdateReceivedCallbackInternalImplementation(ref LobbyUpdateReceivedCallbackInfoInternal data)
		{
			OnLobbyUpdateReceivedCallback onLobbyUpdateReceivedCallback;
			LobbyUpdateReceivedCallbackInfo lobbyUpdateReceivedCallbackInfo;
			if (Helper.TryGetCallback<LobbyUpdateReceivedCallbackInfoInternal, OnLobbyUpdateReceivedCallback, LobbyUpdateReceivedCallbackInfo>(ref data, out onLobbyUpdateReceivedCallback, out lobbyUpdateReceivedCallbackInfo))
			{
				onLobbyUpdateReceivedCallback(ref lobbyUpdateReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnPromoteMemberCallbackInternal))]
		internal static void OnPromoteMemberCallbackInternalImplementation(ref PromoteMemberCallbackInfoInternal data)
		{
			OnPromoteMemberCallback onPromoteMemberCallback;
			PromoteMemberCallbackInfo promoteMemberCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<PromoteMemberCallbackInfoInternal, OnPromoteMemberCallback, PromoteMemberCallbackInfo>(ref data, out onPromoteMemberCallback, out promoteMemberCallbackInfo))
			{
				onPromoteMemberCallback(ref promoteMemberCallbackInfo);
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

		[MonoPInvokeCallback(typeof(OnRTCRoomConnectionChangedCallbackInternal))]
		internal static void OnRTCRoomConnectionChangedCallbackInternalImplementation(ref RTCRoomConnectionChangedCallbackInfoInternal data)
		{
			OnRTCRoomConnectionChangedCallback onRTCRoomConnectionChangedCallback;
			RTCRoomConnectionChangedCallbackInfo rtcroomConnectionChangedCallbackInfo;
			if (Helper.TryGetCallback<RTCRoomConnectionChangedCallbackInfoInternal, OnRTCRoomConnectionChangedCallback, RTCRoomConnectionChangedCallbackInfo>(ref data, out onRTCRoomConnectionChangedCallback, out rtcroomConnectionChangedCallbackInfo))
			{
				onRTCRoomConnectionChangedCallback(ref rtcroomConnectionChangedCallbackInfo);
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

		[MonoPInvokeCallback(typeof(OnSendLobbyNativeInviteRequestedCallbackInternal))]
		internal static void OnSendLobbyNativeInviteRequestedCallbackInternalImplementation(ref SendLobbyNativeInviteRequestedCallbackInfoInternal data)
		{
			OnSendLobbyNativeInviteRequestedCallback onSendLobbyNativeInviteRequestedCallback;
			SendLobbyNativeInviteRequestedCallbackInfo sendLobbyNativeInviteRequestedCallbackInfo;
			if (Helper.TryGetCallback<SendLobbyNativeInviteRequestedCallbackInfoInternal, OnSendLobbyNativeInviteRequestedCallback, SendLobbyNativeInviteRequestedCallbackInfo>(ref data, out onSendLobbyNativeInviteRequestedCallback, out sendLobbyNativeInviteRequestedCallbackInfo))
			{
				onSendLobbyNativeInviteRequestedCallback(ref sendLobbyNativeInviteRequestedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateLobbyCallbackInternal))]
		internal static void OnUpdateLobbyCallbackInternalImplementation(ref UpdateLobbyCallbackInfoInternal data)
		{
			OnUpdateLobbyCallback onUpdateLobbyCallback;
			UpdateLobbyCallbackInfo updateLobbyCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateLobbyCallbackInfoInternal, OnUpdateLobbyCallback, UpdateLobbyCallbackInfo>(ref data, out onUpdateLobbyCallback, out updateLobbyCallbackInfo))
			{
				onUpdateLobbyCallback(ref updateLobbyCallbackInfo);
			}
		}
	}
}
