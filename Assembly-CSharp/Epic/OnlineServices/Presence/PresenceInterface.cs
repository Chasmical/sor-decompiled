using System;

namespace Epic.OnlineServices.Presence
{
	public sealed class PresenceInterface : Handle
	{
		public const int AddnotifyjoingameacceptedApiLatest = 2;

		public const int AddnotifyonpresencechangedApiLatest = 1;

		public const int CopypresenceApiLatest = 3;

		public const int CreatepresencemodificationApiLatest = 1;

		public const int DataMaxKeyLength = 64;

		public const int DataMaxKeys = 32;

		public const int DataMaxValueLength = 255;

		public const int DatarecordApiLatest = 1;

		public const int DeletedataApiLatest = 1;

		public const int GetjoininfoApiLatest = 1;

		public const int HaspresenceApiLatest = 1;

		public const int InfoApiLatest = 3;

		public static readonly Utf8String KeyPlatformPresence = "EOS_PlatformPresence";

		public const int QuerypresenceApiLatest = 1;

		public const int RichTextMaxValueLength = 255;

		public const int SetdataApiLatest = 1;

		public const int SetpresenceApiLatest = 1;

		public const int SetrawrichtextApiLatest = 1;

		public const int SetstatusApiLatest = 1;

		public PresenceInterface()
		{
		}

		public PresenceInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public ulong AddNotifyJoinGameAccepted(ref AddNotifyJoinGameAcceptedOptions options, object clientData, OnJoinGameAcceptedCallback notificationFn)
		{
			AddNotifyJoinGameAcceptedOptionsInternal addNotifyJoinGameAcceptedOptionsInternal = default(AddNotifyJoinGameAcceptedOptionsInternal);
			addNotifyJoinGameAcceptedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnJoinGameAcceptedCallbackInternal onJoinGameAcceptedCallbackInternal = new OnJoinGameAcceptedCallbackInternal(PresenceInterface.OnJoinGameAcceptedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onJoinGameAcceptedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Presence_AddNotifyJoinGameAccepted(base.InnerHandle, ref addNotifyJoinGameAcceptedOptionsInternal, zero, onJoinGameAcceptedCallbackInternal);
			Helper.Dispose<AddNotifyJoinGameAcceptedOptionsInternal>(ref addNotifyJoinGameAcceptedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyOnPresenceChanged(ref AddNotifyOnPresenceChangedOptions options, object clientData, OnPresenceChangedCallback notificationHandler)
		{
			AddNotifyOnPresenceChangedOptionsInternal addNotifyOnPresenceChangedOptionsInternal = default(AddNotifyOnPresenceChangedOptionsInternal);
			addNotifyOnPresenceChangedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnPresenceChangedCallbackInternal onPresenceChangedCallbackInternal = new OnPresenceChangedCallbackInternal(PresenceInterface.OnPresenceChangedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationHandler, onPresenceChangedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_Presence_AddNotifyOnPresenceChanged(base.InnerHandle, ref addNotifyOnPresenceChangedOptionsInternal, zero, onPresenceChangedCallbackInternal);
			Helper.Dispose<AddNotifyOnPresenceChangedOptionsInternal>(ref addNotifyOnPresenceChangedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result CopyPresence(ref CopyPresenceOptions options, out Info? outPresence)
		{
			CopyPresenceOptionsInternal copyPresenceOptionsInternal = default(CopyPresenceOptionsInternal);
			copyPresenceOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Presence_CopyPresence(base.InnerHandle, ref copyPresenceOptionsInternal, ref zero);
			Helper.Dispose<CopyPresenceOptionsInternal>(ref copyPresenceOptionsInternal);
			Helper.Get<InfoInternal, Info>(zero, out outPresence);
			if (outPresence != null)
			{
				Bindings.EOS_Presence_Info_Release(zero);
			}
			return result;
		}

		public Result CreatePresenceModification(ref CreatePresenceModificationOptions options, out PresenceModification outPresenceModificationHandle)
		{
			CreatePresenceModificationOptionsInternal createPresenceModificationOptionsInternal = default(CreatePresenceModificationOptionsInternal);
			createPresenceModificationOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Presence_CreatePresenceModification(base.InnerHandle, ref createPresenceModificationOptionsInternal, ref zero);
			Helper.Dispose<CreatePresenceModificationOptionsInternal>(ref createPresenceModificationOptionsInternal);
			Helper.Get<PresenceModification>(zero, out outPresenceModificationHandle);
			return result;
		}

		public Result GetJoinInfo(ref GetJoinInfoOptions options, out Utf8String outBuffer)
		{
			GetJoinInfoOptionsInternal getJoinInfoOptionsInternal = default(GetJoinInfoOptionsInternal);
			getJoinInfoOptionsInternal.Set(ref options);
			int num = 256;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Presence_GetJoinInfo(base.InnerHandle, ref getJoinInfoOptionsInternal, intPtr, ref num);
			Helper.Dispose<GetJoinInfoOptionsInternal>(ref getJoinInfoOptionsInternal);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public bool HasPresence(ref HasPresenceOptions options)
		{
			HasPresenceOptionsInternal hasPresenceOptionsInternal = default(HasPresenceOptionsInternal);
			hasPresenceOptionsInternal.Set(ref options);
			int num = Bindings.EOS_Presence_HasPresence(base.InnerHandle, ref hasPresenceOptionsInternal);
			Helper.Dispose<HasPresenceOptionsInternal>(ref hasPresenceOptionsInternal);
			bool flag;
			Helper.Get(num, out flag);
			return flag;
		}

		public void QueryPresence(ref QueryPresenceOptions options, object clientData, OnQueryPresenceCompleteCallback completionDelegate)
		{
			QueryPresenceOptionsInternal queryPresenceOptionsInternal = default(QueryPresenceOptionsInternal);
			queryPresenceOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryPresenceCompleteCallbackInternal onQueryPresenceCompleteCallbackInternal = new OnQueryPresenceCompleteCallbackInternal(PresenceInterface.OnQueryPresenceCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryPresenceCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Presence_QueryPresence(base.InnerHandle, ref queryPresenceOptionsInternal, zero, onQueryPresenceCompleteCallbackInternal);
			Helper.Dispose<QueryPresenceOptionsInternal>(ref queryPresenceOptionsInternal);
		}

		public void RemoveNotifyJoinGameAccepted(ulong inId)
		{
			Bindings.EOS_Presence_RemoveNotifyJoinGameAccepted(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyOnPresenceChanged(ulong notificationId)
		{
			Bindings.EOS_Presence_RemoveNotifyOnPresenceChanged(base.InnerHandle, notificationId);
			Helper.RemoveCallbackByNotificationId(notificationId);
		}

		public void SetPresence(ref SetPresenceOptions options, object clientData, SetPresenceCompleteCallback completionDelegate)
		{
			SetPresenceOptionsInternal setPresenceOptionsInternal = default(SetPresenceOptionsInternal);
			setPresenceOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			SetPresenceCompleteCallbackInternal setPresenceCompleteCallbackInternal = new SetPresenceCompleteCallbackInternal(PresenceInterface.SetPresenceCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, setPresenceCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Presence_SetPresence(base.InnerHandle, ref setPresenceOptionsInternal, zero, setPresenceCompleteCallbackInternal);
			Helper.Dispose<SetPresenceOptionsInternal>(ref setPresenceOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnJoinGameAcceptedCallbackInternal))]
		internal static void OnJoinGameAcceptedCallbackInternalImplementation(ref JoinGameAcceptedCallbackInfoInternal data)
		{
			OnJoinGameAcceptedCallback onJoinGameAcceptedCallback;
			JoinGameAcceptedCallbackInfo joinGameAcceptedCallbackInfo;
			if (Helper.TryGetCallback<JoinGameAcceptedCallbackInfoInternal, OnJoinGameAcceptedCallback, JoinGameAcceptedCallbackInfo>(ref data, out onJoinGameAcceptedCallback, out joinGameAcceptedCallbackInfo))
			{
				onJoinGameAcceptedCallback(ref joinGameAcceptedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnPresenceChangedCallbackInternal))]
		internal static void OnPresenceChangedCallbackInternalImplementation(ref PresenceChangedCallbackInfoInternal data)
		{
			OnPresenceChangedCallback onPresenceChangedCallback;
			PresenceChangedCallbackInfo presenceChangedCallbackInfo;
			if (Helper.TryGetCallback<PresenceChangedCallbackInfoInternal, OnPresenceChangedCallback, PresenceChangedCallbackInfo>(ref data, out onPresenceChangedCallback, out presenceChangedCallbackInfo))
			{
				onPresenceChangedCallback(ref presenceChangedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryPresenceCompleteCallbackInternal))]
		internal static void OnQueryPresenceCompleteCallbackInternalImplementation(ref QueryPresenceCallbackInfoInternal data)
		{
			OnQueryPresenceCompleteCallback onQueryPresenceCompleteCallback;
			QueryPresenceCallbackInfo queryPresenceCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryPresenceCallbackInfoInternal, OnQueryPresenceCompleteCallback, QueryPresenceCallbackInfo>(ref data, out onQueryPresenceCompleteCallback, out queryPresenceCallbackInfo))
			{
				onQueryPresenceCompleteCallback(ref queryPresenceCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(SetPresenceCompleteCallbackInternal))]
		internal static void SetPresenceCompleteCallbackInternalImplementation(ref SetPresenceCallbackInfoInternal data)
		{
			SetPresenceCompleteCallback setPresenceCompleteCallback;
			SetPresenceCallbackInfo setPresenceCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<SetPresenceCallbackInfoInternal, SetPresenceCompleteCallback, SetPresenceCallbackInfo>(ref data, out setPresenceCompleteCallback, out setPresenceCallbackInfo))
			{
				setPresenceCompleteCallback(ref setPresenceCallbackInfo);
			}
		}
	}
}
