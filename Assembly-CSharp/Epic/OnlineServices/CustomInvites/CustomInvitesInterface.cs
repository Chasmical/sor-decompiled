using System;

namespace Epic.OnlineServices.CustomInvites
{
	public sealed class CustomInvitesInterface : Handle
	{
		public const int AcceptrequesttojoinApiLatest = 1;

		public const int AddnotifycustominviteacceptedApiLatest = 1;

		public const int AddnotifycustominvitereceivedApiLatest = 1;

		public const int AddnotifycustominviterejectedApiLatest = 1;

		public const int AddnotifyrequesttojoinacceptedApiLatest = 1;

		public const int AddnotifyrequesttojoinreceivedApiLatest = 1;

		public const int AddnotifyrequesttojoinrejectedApiLatest = 1;

		public const int AddnotifyrequesttojoinresponsereceivedApiLatest = 1;

		public const int AddnotifysendcustomnativeinviterequestedApiLatest = 1;

		public const int FinalizeinviteApiLatest = 1;

		public const int MaxPayloadLength = 500;

		public const int RejectrequesttojoinApiLatest = 1;

		public const int SendcustominviteApiLatest = 1;

		public const int SendrequesttojoinApiLatest = 1;

		public const int SetcustominviteApiLatest = 1;

		public CustomInvitesInterface()
		{
		}

		public CustomInvitesInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public void AcceptRequestToJoin(ref AcceptRequestToJoinOptions options, object clientData, OnAcceptRequestToJoinCallback completionDelegate)
		{
			AcceptRequestToJoinOptionsInternal acceptRequestToJoinOptionsInternal = default(AcceptRequestToJoinOptionsInternal);
			acceptRequestToJoinOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnAcceptRequestToJoinCallbackInternal onAcceptRequestToJoinCallbackInternal = new OnAcceptRequestToJoinCallbackInternal(CustomInvitesInterface.OnAcceptRequestToJoinCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onAcceptRequestToJoinCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_CustomInvites_AcceptRequestToJoin(base.InnerHandle, ref acceptRequestToJoinOptionsInternal, zero, onAcceptRequestToJoinCallbackInternal);
			Helper.Dispose<AcceptRequestToJoinOptionsInternal>(ref acceptRequestToJoinOptionsInternal);
		}

		public ulong AddNotifyCustomInviteAccepted(ref AddNotifyCustomInviteAcceptedOptions options, object clientData, OnCustomInviteAcceptedCallback notificationFn)
		{
			AddNotifyCustomInviteAcceptedOptionsInternal addNotifyCustomInviteAcceptedOptionsInternal = default(AddNotifyCustomInviteAcceptedOptionsInternal);
			addNotifyCustomInviteAcceptedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnCustomInviteAcceptedCallbackInternal onCustomInviteAcceptedCallbackInternal = new OnCustomInviteAcceptedCallbackInternal(CustomInvitesInterface.OnCustomInviteAcceptedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onCustomInviteAcceptedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_CustomInvites_AddNotifyCustomInviteAccepted(base.InnerHandle, ref addNotifyCustomInviteAcceptedOptionsInternal, zero, onCustomInviteAcceptedCallbackInternal);
			Helper.Dispose<AddNotifyCustomInviteAcceptedOptionsInternal>(ref addNotifyCustomInviteAcceptedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyCustomInviteReceived(ref AddNotifyCustomInviteReceivedOptions options, object clientData, OnCustomInviteReceivedCallback notificationFn)
		{
			AddNotifyCustomInviteReceivedOptionsInternal addNotifyCustomInviteReceivedOptionsInternal = default(AddNotifyCustomInviteReceivedOptionsInternal);
			addNotifyCustomInviteReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnCustomInviteReceivedCallbackInternal onCustomInviteReceivedCallbackInternal = new OnCustomInviteReceivedCallbackInternal(CustomInvitesInterface.OnCustomInviteReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onCustomInviteReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_CustomInvites_AddNotifyCustomInviteReceived(base.InnerHandle, ref addNotifyCustomInviteReceivedOptionsInternal, zero, onCustomInviteReceivedCallbackInternal);
			Helper.Dispose<AddNotifyCustomInviteReceivedOptionsInternal>(ref addNotifyCustomInviteReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyCustomInviteRejected(ref AddNotifyCustomInviteRejectedOptions options, object clientData, OnCustomInviteRejectedCallback notificationFn)
		{
			AddNotifyCustomInviteRejectedOptionsInternal addNotifyCustomInviteRejectedOptionsInternal = default(AddNotifyCustomInviteRejectedOptionsInternal);
			addNotifyCustomInviteRejectedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnCustomInviteRejectedCallbackInternal onCustomInviteRejectedCallbackInternal = new OnCustomInviteRejectedCallbackInternal(CustomInvitesInterface.OnCustomInviteRejectedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onCustomInviteRejectedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_CustomInvites_AddNotifyCustomInviteRejected(base.InnerHandle, ref addNotifyCustomInviteRejectedOptionsInternal, zero, onCustomInviteRejectedCallbackInternal);
			Helper.Dispose<AddNotifyCustomInviteRejectedOptionsInternal>(ref addNotifyCustomInviteRejectedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyRequestToJoinAccepted(ref AddNotifyRequestToJoinAcceptedOptions options, object clientData, OnRequestToJoinAcceptedCallback notificationFn)
		{
			AddNotifyRequestToJoinAcceptedOptionsInternal addNotifyRequestToJoinAcceptedOptionsInternal = default(AddNotifyRequestToJoinAcceptedOptionsInternal);
			addNotifyRequestToJoinAcceptedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRequestToJoinAcceptedCallbackInternal onRequestToJoinAcceptedCallbackInternal = new OnRequestToJoinAcceptedCallbackInternal(CustomInvitesInterface.OnRequestToJoinAcceptedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onRequestToJoinAcceptedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinAccepted(base.InnerHandle, ref addNotifyRequestToJoinAcceptedOptionsInternal, zero, onRequestToJoinAcceptedCallbackInternal);
			Helper.Dispose<AddNotifyRequestToJoinAcceptedOptionsInternal>(ref addNotifyRequestToJoinAcceptedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyRequestToJoinReceived(ref AddNotifyRequestToJoinReceivedOptions options, object clientData, OnRequestToJoinReceivedCallback notificationFn)
		{
			AddNotifyRequestToJoinReceivedOptionsInternal addNotifyRequestToJoinReceivedOptionsInternal = default(AddNotifyRequestToJoinReceivedOptionsInternal);
			addNotifyRequestToJoinReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRequestToJoinReceivedCallbackInternal onRequestToJoinReceivedCallbackInternal = new OnRequestToJoinReceivedCallbackInternal(CustomInvitesInterface.OnRequestToJoinReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onRequestToJoinReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinReceived(base.InnerHandle, ref addNotifyRequestToJoinReceivedOptionsInternal, zero, onRequestToJoinReceivedCallbackInternal);
			Helper.Dispose<AddNotifyRequestToJoinReceivedOptionsInternal>(ref addNotifyRequestToJoinReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyRequestToJoinRejected(ref AddNotifyRequestToJoinRejectedOptions options, object clientData, OnRequestToJoinRejectedCallback notificationFn)
		{
			AddNotifyRequestToJoinRejectedOptionsInternal addNotifyRequestToJoinRejectedOptionsInternal = default(AddNotifyRequestToJoinRejectedOptionsInternal);
			addNotifyRequestToJoinRejectedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRequestToJoinRejectedCallbackInternal onRequestToJoinRejectedCallbackInternal = new OnRequestToJoinRejectedCallbackInternal(CustomInvitesInterface.OnRequestToJoinRejectedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onRequestToJoinRejectedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinRejected(base.InnerHandle, ref addNotifyRequestToJoinRejectedOptionsInternal, zero, onRequestToJoinRejectedCallbackInternal);
			Helper.Dispose<AddNotifyRequestToJoinRejectedOptionsInternal>(ref addNotifyRequestToJoinRejectedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifyRequestToJoinResponseReceived(ref AddNotifyRequestToJoinResponseReceivedOptions options, object clientData, OnRequestToJoinResponseReceivedCallback notificationFn)
		{
			AddNotifyRequestToJoinResponseReceivedOptionsInternal addNotifyRequestToJoinResponseReceivedOptionsInternal = default(AddNotifyRequestToJoinResponseReceivedOptionsInternal);
			addNotifyRequestToJoinResponseReceivedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRequestToJoinResponseReceivedCallbackInternal onRequestToJoinResponseReceivedCallbackInternal = new OnRequestToJoinResponseReceivedCallbackInternal(CustomInvitesInterface.OnRequestToJoinResponseReceivedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onRequestToJoinResponseReceivedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinResponseReceived(base.InnerHandle, ref addNotifyRequestToJoinResponseReceivedOptionsInternal, zero, onRequestToJoinResponseReceivedCallbackInternal);
			Helper.Dispose<AddNotifyRequestToJoinResponseReceivedOptionsInternal>(ref addNotifyRequestToJoinResponseReceivedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public ulong AddNotifySendCustomNativeInviteRequested(ref AddNotifySendCustomNativeInviteRequestedOptions options, object clientData, OnSendCustomNativeInviteRequestedCallback notificationFn)
		{
			AddNotifySendCustomNativeInviteRequestedOptionsInternal addNotifySendCustomNativeInviteRequestedOptionsInternal = default(AddNotifySendCustomNativeInviteRequestedOptionsInternal);
			addNotifySendCustomNativeInviteRequestedOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendCustomNativeInviteRequestedCallbackInternal onSendCustomNativeInviteRequestedCallbackInternal = new OnSendCustomNativeInviteRequestedCallbackInternal(CustomInvitesInterface.OnSendCustomNativeInviteRequestedCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, notificationFn, onSendCustomNativeInviteRequestedCallbackInternal, Array.Empty<Delegate>());
			ulong num = Bindings.EOS_CustomInvites_AddNotifySendCustomNativeInviteRequested(base.InnerHandle, ref addNotifySendCustomNativeInviteRequestedOptionsInternal, zero, onSendCustomNativeInviteRequestedCallbackInternal);
			Helper.Dispose<AddNotifySendCustomNativeInviteRequestedOptionsInternal>(ref addNotifySendCustomNativeInviteRequestedOptionsInternal);
			Helper.AssignNotificationIdToCallback(zero, num);
			return num;
		}

		public Result FinalizeInvite(ref FinalizeInviteOptions options)
		{
			FinalizeInviteOptionsInternal finalizeInviteOptionsInternal = default(FinalizeInviteOptionsInternal);
			finalizeInviteOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_CustomInvites_FinalizeInvite(base.InnerHandle, ref finalizeInviteOptionsInternal);
			Helper.Dispose<FinalizeInviteOptionsInternal>(ref finalizeInviteOptionsInternal);
			return result;
		}

		public void RejectRequestToJoin(ref RejectRequestToJoinOptions options, object clientData, OnRejectRequestToJoinCallback completionDelegate)
		{
			RejectRequestToJoinOptionsInternal rejectRequestToJoinOptionsInternal = default(RejectRequestToJoinOptionsInternal);
			rejectRequestToJoinOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRejectRequestToJoinCallbackInternal onRejectRequestToJoinCallbackInternal = new OnRejectRequestToJoinCallbackInternal(CustomInvitesInterface.OnRejectRequestToJoinCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onRejectRequestToJoinCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_CustomInvites_RejectRequestToJoin(base.InnerHandle, ref rejectRequestToJoinOptionsInternal, zero, onRejectRequestToJoinCallbackInternal);
			Helper.Dispose<RejectRequestToJoinOptionsInternal>(ref rejectRequestToJoinOptionsInternal);
		}

		public void RemoveNotifyCustomInviteAccepted(ulong inId)
		{
			Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteAccepted(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyCustomInviteReceived(ulong inId)
		{
			Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyCustomInviteRejected(ulong inId)
		{
			Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteRejected(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyRequestToJoinAccepted(ulong inId)
		{
			Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinAccepted(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyRequestToJoinReceived(ulong inId)
		{
			Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyRequestToJoinRejected(ulong inId)
		{
			Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinRejected(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifyRequestToJoinResponseReceived(ulong inId)
		{
			Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinResponseReceived(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void RemoveNotifySendCustomNativeInviteRequested(ulong inId)
		{
			Bindings.EOS_CustomInvites_RemoveNotifySendCustomNativeInviteRequested(base.InnerHandle, inId);
			Helper.RemoveCallbackByNotificationId(inId);
		}

		public void SendCustomInvite(ref SendCustomInviteOptions options, object clientData, OnSendCustomInviteCallback completionDelegate)
		{
			SendCustomInviteOptionsInternal sendCustomInviteOptionsInternal = default(SendCustomInviteOptionsInternal);
			sendCustomInviteOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendCustomInviteCallbackInternal onSendCustomInviteCallbackInternal = new OnSendCustomInviteCallbackInternal(CustomInvitesInterface.OnSendCustomInviteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSendCustomInviteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_CustomInvites_SendCustomInvite(base.InnerHandle, ref sendCustomInviteOptionsInternal, zero, onSendCustomInviteCallbackInternal);
			Helper.Dispose<SendCustomInviteOptionsInternal>(ref sendCustomInviteOptionsInternal);
		}

		public void SendRequestToJoin(ref SendRequestToJoinOptions options, object clientData, OnSendRequestToJoinCallback completionDelegate)
		{
			SendRequestToJoinOptionsInternal sendRequestToJoinOptionsInternal = default(SendRequestToJoinOptionsInternal);
			sendRequestToJoinOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendRequestToJoinCallbackInternal onSendRequestToJoinCallbackInternal = new OnSendRequestToJoinCallbackInternal(CustomInvitesInterface.OnSendRequestToJoinCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSendRequestToJoinCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_CustomInvites_SendRequestToJoin(base.InnerHandle, ref sendRequestToJoinOptionsInternal, zero, onSendRequestToJoinCallbackInternal);
			Helper.Dispose<SendRequestToJoinOptionsInternal>(ref sendRequestToJoinOptionsInternal);
		}

		public Result SetCustomInvite(ref SetCustomInviteOptions options)
		{
			SetCustomInviteOptionsInternal setCustomInviteOptionsInternal = default(SetCustomInviteOptionsInternal);
			setCustomInviteOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_CustomInvites_SetCustomInvite(base.InnerHandle, ref setCustomInviteOptionsInternal);
			Helper.Dispose<SetCustomInviteOptionsInternal>(ref setCustomInviteOptionsInternal);
			return result;
		}

		[MonoPInvokeCallback(typeof(OnAcceptRequestToJoinCallbackInternal))]
		internal static void OnAcceptRequestToJoinCallbackInternalImplementation(ref AcceptRequestToJoinCallbackInfoInternal data)
		{
			OnAcceptRequestToJoinCallback onAcceptRequestToJoinCallback;
			AcceptRequestToJoinCallbackInfo acceptRequestToJoinCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<AcceptRequestToJoinCallbackInfoInternal, OnAcceptRequestToJoinCallback, AcceptRequestToJoinCallbackInfo>(ref data, out onAcceptRequestToJoinCallback, out acceptRequestToJoinCallbackInfo))
			{
				onAcceptRequestToJoinCallback(ref acceptRequestToJoinCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnCustomInviteAcceptedCallbackInternal))]
		internal static void OnCustomInviteAcceptedCallbackInternalImplementation(ref OnCustomInviteAcceptedCallbackInfoInternal data)
		{
			OnCustomInviteAcceptedCallback onCustomInviteAcceptedCallback;
			OnCustomInviteAcceptedCallbackInfo onCustomInviteAcceptedCallbackInfo;
			if (Helper.TryGetCallback<OnCustomInviteAcceptedCallbackInfoInternal, OnCustomInviteAcceptedCallback, OnCustomInviteAcceptedCallbackInfo>(ref data, out onCustomInviteAcceptedCallback, out onCustomInviteAcceptedCallbackInfo))
			{
				onCustomInviteAcceptedCallback(ref onCustomInviteAcceptedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnCustomInviteReceivedCallbackInternal))]
		internal static void OnCustomInviteReceivedCallbackInternalImplementation(ref OnCustomInviteReceivedCallbackInfoInternal data)
		{
			OnCustomInviteReceivedCallback onCustomInviteReceivedCallback;
			OnCustomInviteReceivedCallbackInfo onCustomInviteReceivedCallbackInfo;
			if (Helper.TryGetCallback<OnCustomInviteReceivedCallbackInfoInternal, OnCustomInviteReceivedCallback, OnCustomInviteReceivedCallbackInfo>(ref data, out onCustomInviteReceivedCallback, out onCustomInviteReceivedCallbackInfo))
			{
				onCustomInviteReceivedCallback(ref onCustomInviteReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnCustomInviteRejectedCallbackInternal))]
		internal static void OnCustomInviteRejectedCallbackInternalImplementation(ref CustomInviteRejectedCallbackInfoInternal data)
		{
			OnCustomInviteRejectedCallback onCustomInviteRejectedCallback;
			CustomInviteRejectedCallbackInfo customInviteRejectedCallbackInfo;
			if (Helper.TryGetCallback<CustomInviteRejectedCallbackInfoInternal, OnCustomInviteRejectedCallback, CustomInviteRejectedCallbackInfo>(ref data, out onCustomInviteRejectedCallback, out customInviteRejectedCallbackInfo))
			{
				onCustomInviteRejectedCallback(ref customInviteRejectedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRejectRequestToJoinCallbackInternal))]
		internal static void OnRejectRequestToJoinCallbackInternalImplementation(ref RejectRequestToJoinCallbackInfoInternal data)
		{
			OnRejectRequestToJoinCallback onRejectRequestToJoinCallback;
			RejectRequestToJoinCallbackInfo rejectRequestToJoinCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<RejectRequestToJoinCallbackInfoInternal, OnRejectRequestToJoinCallback, RejectRequestToJoinCallbackInfo>(ref data, out onRejectRequestToJoinCallback, out rejectRequestToJoinCallbackInfo))
			{
				onRejectRequestToJoinCallback(ref rejectRequestToJoinCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestToJoinAcceptedCallbackInternal))]
		internal static void OnRequestToJoinAcceptedCallbackInternalImplementation(ref OnRequestToJoinAcceptedCallbackInfoInternal data)
		{
			OnRequestToJoinAcceptedCallback onRequestToJoinAcceptedCallback;
			OnRequestToJoinAcceptedCallbackInfo onRequestToJoinAcceptedCallbackInfo;
			if (Helper.TryGetCallback<OnRequestToJoinAcceptedCallbackInfoInternal, OnRequestToJoinAcceptedCallback, OnRequestToJoinAcceptedCallbackInfo>(ref data, out onRequestToJoinAcceptedCallback, out onRequestToJoinAcceptedCallbackInfo))
			{
				onRequestToJoinAcceptedCallback(ref onRequestToJoinAcceptedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestToJoinReceivedCallbackInternal))]
		internal static void OnRequestToJoinReceivedCallbackInternalImplementation(ref RequestToJoinReceivedCallbackInfoInternal data)
		{
			OnRequestToJoinReceivedCallback onRequestToJoinReceivedCallback;
			RequestToJoinReceivedCallbackInfo requestToJoinReceivedCallbackInfo;
			if (Helper.TryGetCallback<RequestToJoinReceivedCallbackInfoInternal, OnRequestToJoinReceivedCallback, RequestToJoinReceivedCallbackInfo>(ref data, out onRequestToJoinReceivedCallback, out requestToJoinReceivedCallbackInfo))
			{
				onRequestToJoinReceivedCallback(ref requestToJoinReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestToJoinRejectedCallbackInternal))]
		internal static void OnRequestToJoinRejectedCallbackInternalImplementation(ref OnRequestToJoinRejectedCallbackInfoInternal data)
		{
			OnRequestToJoinRejectedCallback onRequestToJoinRejectedCallback;
			OnRequestToJoinRejectedCallbackInfo onRequestToJoinRejectedCallbackInfo;
			if (Helper.TryGetCallback<OnRequestToJoinRejectedCallbackInfoInternal, OnRequestToJoinRejectedCallback, OnRequestToJoinRejectedCallbackInfo>(ref data, out onRequestToJoinRejectedCallback, out onRequestToJoinRejectedCallbackInfo))
			{
				onRequestToJoinRejectedCallback(ref onRequestToJoinRejectedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestToJoinResponseReceivedCallbackInternal))]
		internal static void OnRequestToJoinResponseReceivedCallbackInternalImplementation(ref RequestToJoinResponseReceivedCallbackInfoInternal data)
		{
			OnRequestToJoinResponseReceivedCallback onRequestToJoinResponseReceivedCallback;
			RequestToJoinResponseReceivedCallbackInfo requestToJoinResponseReceivedCallbackInfo;
			if (Helper.TryGetCallback<RequestToJoinResponseReceivedCallbackInfoInternal, OnRequestToJoinResponseReceivedCallback, RequestToJoinResponseReceivedCallbackInfo>(ref data, out onRequestToJoinResponseReceivedCallback, out requestToJoinResponseReceivedCallbackInfo))
			{
				onRequestToJoinResponseReceivedCallback(ref requestToJoinResponseReceivedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSendCustomInviteCallbackInternal))]
		internal static void OnSendCustomInviteCallbackInternalImplementation(ref SendCustomInviteCallbackInfoInternal data)
		{
			OnSendCustomInviteCallback onSendCustomInviteCallback;
			SendCustomInviteCallbackInfo sendCustomInviteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<SendCustomInviteCallbackInfoInternal, OnSendCustomInviteCallback, SendCustomInviteCallbackInfo>(ref data, out onSendCustomInviteCallback, out sendCustomInviteCallbackInfo))
			{
				onSendCustomInviteCallback(ref sendCustomInviteCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSendCustomNativeInviteRequestedCallbackInternal))]
		internal static void OnSendCustomNativeInviteRequestedCallbackInternalImplementation(ref SendCustomNativeInviteRequestedCallbackInfoInternal data)
		{
			OnSendCustomNativeInviteRequestedCallback onSendCustomNativeInviteRequestedCallback;
			SendCustomNativeInviteRequestedCallbackInfo sendCustomNativeInviteRequestedCallbackInfo;
			if (Helper.TryGetCallback<SendCustomNativeInviteRequestedCallbackInfoInternal, OnSendCustomNativeInviteRequestedCallback, SendCustomNativeInviteRequestedCallbackInfo>(ref data, out onSendCustomNativeInviteRequestedCallback, out sendCustomNativeInviteRequestedCallbackInfo))
			{
				onSendCustomNativeInviteRequestedCallback(ref sendCustomNativeInviteRequestedCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSendRequestToJoinCallbackInternal))]
		internal static void OnSendRequestToJoinCallbackInternalImplementation(ref SendRequestToJoinCallbackInfoInternal data)
		{
			OnSendRequestToJoinCallback onSendRequestToJoinCallback;
			SendRequestToJoinCallbackInfo sendRequestToJoinCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<SendRequestToJoinCallbackInfoInternal, OnSendRequestToJoinCallback, SendRequestToJoinCallbackInfo>(ref data, out onSendRequestToJoinCallback, out sendRequestToJoinCallbackInfo))
			{
				onSendRequestToJoinCallback(ref sendRequestToJoinCallbackInfo);
			}
		}
	}
}
