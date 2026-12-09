using System;

namespace Epic.OnlineServices.Friends
{
	public sealed class FriendsInterface : Handle
	{
		public const int AcceptinviteApiLatest = 1;

		public const int AddnotifyblockedusersupdateApiLatest = 1;

		public const int AddnotifyfriendsupdateApiLatest = 1;

		public const int GetblockeduseratindexApiLatest = 1;

		public const int GetblockeduserscountApiLatest = 1;

		public const int GetfriendatindexApiLatest = 1;

		public const int GetfriendscountApiLatest = 1;

		public const int GetstatusApiLatest = 1;

		public const int QueryfriendsApiLatest = 1;

		public const int RejectinviteApiLatest = 1;

		public const int SendinviteApiLatest = 1;

		public FriendsInterface()
		{
		}

		public FriendsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public void AcceptInvite(ref AcceptInviteOptions options, object clientData, OnAcceptInviteCallback completionDelegate)
		{
			AcceptInviteOptionsInternal acceptInviteOptionsInternal = default(AcceptInviteOptionsInternal);
			acceptInviteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAcceptInviteCallbackInternal onAcceptInviteCallbackInternal = new OnAcceptInviteCallbackInternal(FriendsInterface.OnAcceptInviteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onAcceptInviteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Friends_AcceptInvite(base.InnerHandle, ref acceptInviteOptionsInternal, zero, onAcceptInviteCallbackInternal);
			Helper.Dispose<AcceptInviteOptionsInternal>(ref acceptInviteOptionsInternal);
		}

		public ulong AddNotifyBlockedUsersUpdate(ref AddNotifyBlockedUsersUpdateOptions options, object clientData, OnBlockedUsersUpdateCallback blockedUsersUpdateHandler)
		{
			AddNotifyBlockedUsersUpdateOptionsInternal addNotifyBlockedUsersUpdateOptionsInternal = default(AddNotifyBlockedUsersUpdateOptionsInternal);
			addNotifyBlockedUsersUpdateOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnBlockedUsersUpdateCallbackInternal onBlockedUsersUpdateCallbackInternal = new OnBlockedUsersUpdateCallbackInternal(FriendsInterface.OnBlockedUsersUpdateCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, blockedUsersUpdateHandler, onBlockedUsersUpdateCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Friends_AddNotifyBlockedUsersUpdate(base.InnerHandle, ref addNotifyBlockedUsersUpdateOptionsInternal, zero, onBlockedUsersUpdateCallbackInternal);
			Helper.Dispose<AddNotifyBlockedUsersUpdateOptionsInternal>(ref addNotifyBlockedUsersUpdateOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyFriendsUpdate(ref AddNotifyFriendsUpdateOptions options, object clientData, OnFriendsUpdateCallback friendsUpdateHandler)
		{
			AddNotifyFriendsUpdateOptionsInternal addNotifyFriendsUpdateOptionsInternal = default(AddNotifyFriendsUpdateOptionsInternal);
			addNotifyFriendsUpdateOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnFriendsUpdateCallbackInternal onFriendsUpdateCallbackInternal = new OnFriendsUpdateCallbackInternal(FriendsInterface.OnFriendsUpdateCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, friendsUpdateHandler, onFriendsUpdateCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Friends_AddNotifyFriendsUpdate(base.InnerHandle, ref addNotifyFriendsUpdateOptionsInternal, zero, onFriendsUpdateCallbackInternal);
			Helper.Dispose<AddNotifyFriendsUpdateOptionsInternal>(ref addNotifyFriendsUpdateOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public EpicAccountId GetBlockedUserAtIndex(ref GetBlockedUserAtIndexOptions options)
		{
			GetBlockedUserAtIndexOptionsInternal getBlockedUserAtIndexOptionsInternal = default(GetBlockedUserAtIndexOptionsInternal);
			getBlockedUserAtIndexOptionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_Friends_GetBlockedUserAtIndex(base.InnerHandle, ref getBlockedUserAtIndexOptionsInternal);
			Helper.Dispose<GetBlockedUserAtIndexOptionsInternal>(ref getBlockedUserAtIndexOptionsInternal);
			EpicAccountId epicAccountId;
			Helper.Get<EpicAccountId>(intPtr, out epicAccountId);
			return epicAccountId;
		}

		public int GetBlockedUsersCount(ref GetBlockedUsersCountOptions options)
		{
			GetBlockedUsersCountOptionsInternal getBlockedUsersCountOptionsInternal = default(GetBlockedUsersCountOptionsInternal);
			getBlockedUsersCountOptionsInternal.Set(ref options);
			int num = Bindings.EOS_Friends_GetBlockedUsersCount(base.InnerHandle, ref getBlockedUsersCountOptionsInternal);
			Helper.Dispose<GetBlockedUsersCountOptionsInternal>(ref getBlockedUsersCountOptionsInternal);
			return num;
		}

		public EpicAccountId GetFriendAtIndex(ref GetFriendAtIndexOptions options)
		{
			GetFriendAtIndexOptionsInternal getFriendAtIndexOptionsInternal = default(GetFriendAtIndexOptionsInternal);
			getFriendAtIndexOptionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_Friends_GetFriendAtIndex(base.InnerHandle, ref getFriendAtIndexOptionsInternal);
			Helper.Dispose<GetFriendAtIndexOptionsInternal>(ref getFriendAtIndexOptionsInternal);
			EpicAccountId epicAccountId;
			Helper.Get<EpicAccountId>(intPtr, out epicAccountId);
			return epicAccountId;
		}

		public int GetFriendsCount(ref GetFriendsCountOptions options)
		{
			GetFriendsCountOptionsInternal getFriendsCountOptionsInternal = default(GetFriendsCountOptionsInternal);
			getFriendsCountOptionsInternal.Set(ref options);
			int num = Bindings.EOS_Friends_GetFriendsCount(base.InnerHandle, ref getFriendsCountOptionsInternal);
			Helper.Dispose<GetFriendsCountOptionsInternal>(ref getFriendsCountOptionsInternal);
			return num;
		}

		public FriendsStatus GetStatus(ref GetStatusOptions options)
		{
			GetStatusOptionsInternal getStatusOptionsInternal = default(GetStatusOptionsInternal);
			getStatusOptionsInternal.Set(ref options);
			FriendsStatus friendsStatus = Bindings.EOS_Friends_GetStatus(base.InnerHandle, ref getStatusOptionsInternal);
			Helper.Dispose<GetStatusOptionsInternal>(ref getStatusOptionsInternal);
			return friendsStatus;
		}

		public void QueryFriends(ref QueryFriendsOptions options, object clientData, OnQueryFriendsCallback completionDelegate)
		{
			QueryFriendsOptionsInternal queryFriendsOptionsInternal = default(QueryFriendsOptionsInternal);
			queryFriendsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryFriendsCallbackInternal onQueryFriendsCallbackInternal = new OnQueryFriendsCallbackInternal(FriendsInterface.OnQueryFriendsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryFriendsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Friends_QueryFriends(base.InnerHandle, ref queryFriendsOptionsInternal, zero, onQueryFriendsCallbackInternal);
			Helper.Dispose<QueryFriendsOptionsInternal>(ref queryFriendsOptionsInternal);
		}

		public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
		{
			RejectInviteOptionsInternal rejectInviteOptionsInternal = default(RejectInviteOptionsInternal);
			rejectInviteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRejectInviteCallbackInternal onRejectInviteCallbackInternal = new OnRejectInviteCallbackInternal(FriendsInterface.OnRejectInviteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onRejectInviteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Friends_RejectInvite(base.InnerHandle, ref rejectInviteOptionsInternal, zero, onRejectInviteCallbackInternal);
			Helper.Dispose<RejectInviteOptionsInternal>(ref rejectInviteOptionsInternal);
		}

		public void RemoveNotifyBlockedUsersUpdate(ulong notificationId)
		{
			Bindings.EOS_Friends_RemoveNotifyBlockedUsersUpdate(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void RemoveNotifyFriendsUpdate(ulong notificationId)
		{
			Bindings.EOS_Friends_RemoveNotifyFriendsUpdate(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
		{
			SendInviteOptionsInternal sendInviteOptionsInternal = default(SendInviteOptionsInternal);
			sendInviteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendInviteCallbackInternal onSendInviteCallbackInternal = new OnSendInviteCallbackInternal(FriendsInterface.OnSendInviteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSendInviteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Friends_SendInvite(base.InnerHandle, ref sendInviteOptionsInternal, zero, onSendInviteCallbackInternal);
			Helper.Dispose<SendInviteOptionsInternal>(ref sendInviteOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnAcceptInviteCallbackInternal))]
		internal static void OnAcceptInviteCallbackInternalImplementation(ref AcceptInviteCallbackInfoInternal data)
		{
			OnAcceptInviteCallback onAcceptInviteCallback;
			AcceptInviteCallbackInfo acceptInviteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<AcceptInviteCallbackInfoInternal, OnAcceptInviteCallback, AcceptInviteCallbackInfo>(ref data, out onAcceptInviteCallback, out acceptInviteCallbackInfo))
			{
				onAcceptInviteCallback(ref acceptInviteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnBlockedUsersUpdateCallbackInternal))]
		internal static void OnBlockedUsersUpdateCallbackInternalImplementation(ref OnBlockedUsersUpdateInfoInternal data)
		{
			OnBlockedUsersUpdateCallback onBlockedUsersUpdateCallback;
			OnBlockedUsersUpdateInfo onBlockedUsersUpdateInfo;
			if (Helper.TryGetCallback<OnBlockedUsersUpdateInfoInternal, OnBlockedUsersUpdateCallback, OnBlockedUsersUpdateInfo>(ref data, out onBlockedUsersUpdateCallback, out onBlockedUsersUpdateInfo))
			{
				onBlockedUsersUpdateCallback(ref onBlockedUsersUpdateInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnFriendsUpdateCallbackInternal))]
		internal static void OnFriendsUpdateCallbackInternalImplementation(ref OnFriendsUpdateInfoInternal data)
		{
			OnFriendsUpdateCallback onFriendsUpdateCallback;
			OnFriendsUpdateInfo onFriendsUpdateInfo;
			if (Helper.TryGetCallback<OnFriendsUpdateInfoInternal, OnFriendsUpdateCallback, OnFriendsUpdateInfo>(ref data, out onFriendsUpdateCallback, out onFriendsUpdateInfo))
			{
				onFriendsUpdateCallback(ref onFriendsUpdateInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryFriendsCallbackInternal))]
		internal static void OnQueryFriendsCallbackInternalImplementation(ref QueryFriendsCallbackInfoInternal data)
		{
			OnQueryFriendsCallback onQueryFriendsCallback;
			QueryFriendsCallbackInfo queryFriendsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryFriendsCallbackInfoInternal, OnQueryFriendsCallback, QueryFriendsCallbackInfo>(ref data, out onQueryFriendsCallback, out queryFriendsCallbackInfo))
			{
				onQueryFriendsCallback(ref queryFriendsCallbackInfo);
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
	}
}
